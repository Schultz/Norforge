using System.Runtime.InteropServices;
using Norforge.Snes;
using static Norforge.SuperMetroid.Ram;

namespace Norforge.SuperMetroid;

/// <summary>The console with the game in it, all of it C#: its memories, registers, picture and sound. One a process.</summary>
public sealed unsafe class SnesConsole : IMachine, Dma.IBus
{
    public const int SaveSize = 0x2000;
    private const int RamSize = 0x20000, Lines = 262, Margin = 0x20000;

    private readonly byte* _ram, _save, _rom;
    private readonly GameAssets _assets;
    private readonly string? _saveFile;
    private readonly Dma _dma;
    private int _workAddress;   // of registers 0x2180 to 0x2183
    private int _buttons, _factor = 0xff, _product = 0xfe01, _dividend = 0xffff, _quotient = 0x101;
    private int _irqLine = 0x1ff;
    private bool _irqEnabled, _inVblank;

    public Ppu Ppu { get; } = new();
    public SoundQueue Sound { get; } = new();
    public Span<byte> Memory => new(_ram, RamSize);
    public Span<byte> Save => new(_save, SaveSize);

    /// <summary>Around the drawing of each picture, for what shall be seen otherwise: the second puts all back.</summary>
    public Action<Ppu>? BeforePicture { get; set; }
    public Action<Ppu>? AfterPicture { get; set; }

    /// <param name="saveFile">Read now, and written when the game saves; null: neither.</param>
    public SnesConsole(GameAssets assets, string? saveFile)
    {
        _dma = new Dma(this);
        // Zeros on both sides: with Samus outside of a room, the game looks for blocks up to 64 KB past the end
        _ram = (byte*)NativeMemory.AllocZeroed(Margin + RamSize + Margin) + Margin;
        _save = (byte*)NativeMemory.AllocZeroed(SaveSize);
        byte[] banks = assets.MakeImage();
        _rom = (byte*)NativeMemory.AllocZeroed((nuint)(Margin + banks.Length + Margin)) + Margin;   // for what a patch gets wrong
        banks.CopyTo(new Span<byte>(_rom, banks.Length));
        _assets = assets;
        _saveFile = saveFile;
        if (saveFile != null && File.Exists(saveFile) && File.ReadAllBytes(saveFile) is { Length: SaveSize } save)
            save.CopyTo(Save);
        Rtl.Attach(_ram, _save, _rom, this);
        Rtl.Assets = assets;
        SharedCode.Begin(assets.Patch != null ? banks : []);
        coroutine_state_0 = 1;   // begins with the reset
    }

    /// <summary>Left with right, up with down: no controller can, but the recorded runs of tools/TasCheck do.</summary>
    public bool BothWays { get; init; }

    /// <param name="buttons">B Y Select Start Up Down Left Right A X L R, from bit 0.</param>
    public void RunFrame(int buttons)
    {
        if (!BothWays)
        {
            if ((buttons & 0x30) == 0x30) buttons ^= 0x30;
            if ((buttons & 0xc0) == 0xc0) buttons ^= 0xc0;
        }
        _buttons = buttons;
        bug_fix_counter = 1;
        GameLoop.RunOneFrame();
        BeforePicture?.Invoke(Ppu);
        DrawPicture();
        AfterPicture?.Invoke(Ppu);
        if (game_state == 0xffff)
            coroutine_state_0 = 3;   // a soft reset
        Sound.EndFrame(Uploading);
    }

    /// <summary>The sound of the frame.</summary>
    public void RenderAudio(Span<short> buffer) => Sound.Render(buffer, Uploading);

    private bool Uploading => *(ushort*)(_ram + 0x617) != 0;

    private void DrawPicture()
    {
        _inVblank = false;
        View.Prepare(Ppu);
        _dma.BeginPicture();
        for (int line = 0; line < Lines && !_inVblank; line++)
        {
            if (line == (Ppu.Overscan ? 240 : 225))
            {
                Ppu.Vblank();
                _inVblank = true;
            }
            else
            {
                Ppu.RunLine(line);
                _dma.EndLine();
            }
            if (_irqEnabled && line == _irqLine)
                GameCode.Vector_IRQ();
        }
    }

    // ---- The memory, as the processor sees it ----

    public byte Read(int address)
    {
        int bank = address >> 16 & 0xff;
        address &= 0xffff;
        if (bank is 0x7e or 0x7f)
            return _ram[(bank & 1) << 16 | address];
        if ((bank & 0x7f) < 0x40 && address < 0x8000)
            return address switch
            {
                < 0x2000 => _ram[address],
                >= 0x2100 and < 0x2200 => ReadChip((byte)address),
                >= 0x4200 and < 0x4220 => ReadRegister(address),
                >= 0x4300 and < 0x4380 => _dma.Read(address),
                _ => 0,
            };
        if ((bank & 0x7f) >= 0x70 && address < 0x8000)
            return _save[address & SaveSize - 1];
        return _rom[(bank & 0x7f) << 15 | address & 0x7fff];
    }

    public void Write(int address, byte value)
    {
        int bank = address >> 16 & 0xff;
        address &= 0xffff;
        if (bank is 0x7e or 0x7f)
            _ram[(bank & 1) << 16 | address] = value;
        else if ((bank & 0x7f) < 0x40)
        {
            switch (address)
            {
                case < 0x2000: _ram[address] = value; break;
                case >= 0x2100 and < 0x2200: WriteChip((byte)address, value); break;
                case >= 0x4200 and < 0x4220: WriteRegister(address, value); break;
                case >= 0x4300 and < 0x4380: _dma.Write(address, value); break;
            }
        }
        else if ((bank & 0x7f) >= 0x70 && address < 0x8000)
            _save[address & SaveSize - 1] = value;
    }

    public byte ReadChip(byte register) => register switch
    {
        < 0x40 => Ppu.Read(register),
        0x80 => _ram[NextWorkAddress()],
        _ => 0,
    };

    public void WriteChip(byte register, byte value)
    {
        switch (register)
        {
            case < 0x40: Ppu.Write(register, value); break;
            case < 0x80: WriteApu(register & 3, value); break;
            case 0x80: _ram[NextWorkAddress()] = value; break;
            case 0x81: _workAddress = _workAddress & 0x1ff00 | value; break;
            case 0x82: _workAddress = _workAddress & 0x100ff | value << 8; break;
            case 0x83: _workAddress = _workAddress & 0x0ffff | (value & 1) << 16; break;
        }
    }

    private int NextWorkAddress()
    {
        int at = _workAddress;
        _workAddress = at + 1 & RamSize - 1;
        return at;
    }

    private byte ReadRegister(int register) => (byte)(register switch
    {
        0x4210 => 2 | (_inVblank ? 0x80 : 0),
        0x4212 => _inVblank ? 0x80 : 0,
        0x4214 => _quotient,
        0x4215 => _quotient >> 8,
        0x4216 => _product,
        0x4217 => _product >> 8,
        0x4218 => Controller,
        0x4219 => Controller >> 8,
        _ => 0,
    });

    // The first button in the highest bit
    private int Controller
    {
        get
        {
            int bits = 0;
            for (int i = 0; i < 16; i++)
                bits = bits << 1 | _buttons >> i & 1;
            return bits;
        }
    }

    private void WriteRegister(int register, byte value)
    {
        switch (register)
        {
            case 0x4200: _irqEnabled = (value & 0x20) != 0; break;
            case 0x4202: _factor = value; break;
            case 0x4203: _product = _factor * value; break;
            case 0x4204: _dividend = _dividend & 0xff00 | value; break;
            case 0x4205: _dividend = _dividend & 0xff | value << 8; break;
            case 0x4206:
                _quotient = value == 0 ? 0xffff : _dividend / value;
                _product = value == 0 ? _dividend : _dividend % value;   // the rest
                break;
            case 0x4209: _irqLine = _irqLine & 0x100 | value; break;
            case 0x420a: _irqLine = _irqLine & 0xff | (value & 1) << 8; break;
            case 0x420b: _dma.Start(value); break;
            case 0x420c: _dma.EnableHdma(value); break;
        }
    }

    // ---- What the game's code asks for ----

    public void WriteReg(ushort reg, byte value) => Write(reg, value);
    public byte ReadReg(ushort reg) => Read(reg);

    public void WriteApu(int port, byte value)
    {
        if (!Uploading)
            Sound.Write(port, value);
    }

    public void UploadToApu(uint address)
    {
        if (_assets.SoundBlock(address) is not { } block)
        {
            if (_assets.Patch != null)
                return;   // music that could not be read: silence
            throw new InvalidDataException($"There is no sound at {address:X6}");
        }
        fixed (byte* data = block)
            Sound.Upload(data);
    }

    /// <summary>The old file is kept beside the new one, which is whole before it takes its place.</summary>
    public void WriteSaveFile()
    {
        if (_saveFile == null)
            return;
        bool again = SaveFile.WroteAhead;
        SaveFile.WroteAhead = false;
        File.WriteAllBytes(_saveFile + ".new", Save.ToArray());
        if (again)
            File.Move(_saveFile + ".new", _saveFile, true);
        else if (File.Exists(_saveFile))
            File.Replace(_saveFile + ".new", _saveFile, _saveFile + ".bak");
        else
            File.Move(_saveFile + ".new", _saveFile);
    }
}
