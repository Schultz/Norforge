using System.Runtime.InteropServices;
using Norforge;
using Norforge.Api;
using Norforge.Snes;
using Norforge.SuperMetroid;

namespace PlayMcp;

/// <summary>The game, one frame after another, with what was seen and heard of it.</summary>
internal sealed class Session
{
    public const int SamplesPerFrame = 735;

    private readonly SnesConsole _console;
    private readonly byte[] _pixels = new byte[View.MaxWidth * Ppu.Height * 4];
    private readonly short[] _sound = new short[SamplesPerFrame * 2];
    private readonly Dictionary<string, (Moment Moment, int[] Pressed, byte[]? Began, bool Altered, bool Wide)> _kept = [];
    private readonly List<int> _pressed = [];   // since the power was turned on
    private readonly List<short> _heard = [];
    private Smoother? _smoother;

    public string Folder { get; }
    public int Frame { get; private set; }
    /// <summary>Something was changed by hand since the start: the buttons do not lead here again.</summary>
    public bool Altered { get; private set; }
    public bool Wide => View.Width > 256;
    public IEnumerable<string> Kept => _kept.Keys;
    public IReadOnlyList<int> Pressed => _pressed;
    public Span<byte> Memory => _console.Memory;
    /// <summary>The save memory when the power came on; null: empty.</summary>
    public byte[]? Began { get; private set; }
    public byte[] SaveMemory => _console.Save.ToArray();

    public Session(GameAssets assets, string folder)
    {
        Folder = folder;
        _console = new SnesConsole(assets, null);
        SetView(false);
        Keep("power on");
    }

    public void SetView(bool wide) => SetWidth(wide ? RecordedRun.Wide : 256);

    private void SetWidth(int width)
    {
        View.Width = width;
        Array.Clear(_pixels);
        _console.Ppu.SetOutput(_pixels, View.Width * 4);
        _console.Ppu.ChipSprites = width == 256;
        _smoother = null;
    }

    public void PowerOn(byte[]? save)
    {
        GoBack("power on");
        save?.CopyTo(_console.Save);
        Began = save;
        _heard.Clear();
    }

    public void RunFrame(int buttons)
    {
        _pressed.Add(buttons);
        Frame++;
        _console.RunFrame(buttons);
        _console.RenderAudio(_sound);
        _heard.AddRange(_sound);
        if (_heard.Count > 60 * 60 * 5 * _sound.Length)   // the last minutes
            _heard.RemoveRange(0, 60 * 60 * _sound.Length);
    }

    public string Sum => RecordedRun.SumOf(_console);

    /// <summary>From the power on.</summary>
    public void Play(RecordedRun run, int most)
    {
        View.WidensGame = run.WidensGame;
        SetView(false);
        foreach (var (buttons, frames, width) in run.Parts)
        {
            if (Math.Max(width, 256) != View.Width)
            {
                Altered |= Frame > 0;   // save_run knows one view only
                SetWidth(Math.Max(width, 256));
            }
            for (int i = 0; i < frames && Frame < most; i++)
                RunFrame(buttons);
        }
        Altered |= View.Width is not (256 or RecordedRun.Wide) || !run.WidensGame;
    }

    public void Keep(string name) => _kept[name] = (new Moment(_console), [.. _pressed], Began, Altered, Wide);

    public void GoBack(string name)
    {
        if (!_kept.TryGetValue(name, out var kept))
            throw new Refusal($"Nothing is kept as {name}. There is: {string.Join(", ", Kept)}");
        bool wide = Wide;
        kept.Moment.GoBack();
        SetView(wide);
        Altered = kept.Altered || kept.Wide != wide && kept.Pressed.Length > 0;   // what is awake goes by the view
        Began = kept.Began;
        Frame = kept.Pressed.Length;
        _pressed.Clear();
        _pressed.AddRange(kept.Pressed);
    }

    /// <summary>The console's memory, by hand.</summary>
    public void Poke(int address, int value, int bytes = 2)
    {
        for (int i = 0; i < bytes; i++)
            Memory[address + i] = (byte)(value >> i * 8);
        Altered = true;
    }

    public int Word(int address) => Memory[address] | Memory[address + 1] << 8;

    // ---- What is seen

    public (uint[] Pixels, int Width) Picture(bool hd)
    {
        int width = View.Width;
        var picture = new uint[width * Ppu.Height];
        var from = MemoryMarshal.Cast<byte, uint>(_pixels.AsSpan());
        for (int i = 0; i < picture.Length; i++)
            picture[i] = 0xff000000 | from[i] & 0xff00 | from[i] >> 16 & 0xff | (from[i] & 0xff) << 16;
        if (!hd)
            return (picture, width);
        _smoother ??= new Smoother(width, Ppu.Height);
        _smoother.Look(picture);
        var large = new uint[picture.Length * Smoother.Scale * Smoother.Scale];
        _smoother.Draw(picture, large);
        return (large, width * Smoother.Scale);
    }

    /// <summary>The same moment seen in another way: its last frame drawn again.</summary>
    public (uint[] Pixels, int Width) Picture(bool wide, bool hd)
    {
        if (wide == Wide)
            return Picture(hd);
        // A frame further, then back: the game itself has not moved on
        var now = new Moment(_console);
        byte[] shown = [.. _pixels];
        SetView(wide);
        _console.RunFrame(_pressed.Count > 0 ? _pressed[^1] : 0);
        var picture = Picture(hd);
        now.GoBack();
        SetView(!wide);
        shown.CopyTo(_pixels, 0);
        return picture;
    }

    // ---- What is heard

    /// <summary>A WAV of the last seconds.</summary>
    public string WriteSound(int seconds)
    {
        int count = Math.Min(_heard.Count, seconds * 60 * _sound.Length);
        short[] all = [.. _heard.Skip(_heard.Count - count)];
        Directory.CreateDirectory(Folder);
        string file = Path.Combine(Folder, $"sound-{Frame}.wav");
        using var to = new BinaryWriter(File.Create(file));
        to.Write("RIFF"u8);
        to.Write(36 + all.Length * 2);
        to.Write("WAVEfmt "u8);
        to.Write(16);
        to.Write((short)1);
        to.Write((short)2);
        to.Write(44100);
        to.Write(44100 * 4);
        to.Write((short)4);
        to.Write((short)16);
        to.Write("data"u8);
        to.Write(all.Length * 2);
        to.Write(MemoryMarshal.AsBytes(all.AsSpan()));
        return file;
    }

    /// <summary>How loud each of the last seconds was, 0 to 100, and how many samples were at the end of what a sample can be.</summary>
    public (int[] Loudness, int Clipped) Heard(int seconds)
    {
        int second = 60 * _sound.Length, count = Math.Min(_heard.Count / second, seconds);
        var loud = new int[count];
        int clipped = 0, start = _heard.Count - count * second;
        for (int i = 0; i < count; i++)
        {
            double sum = 0;
            for (int j = 0; j < second; j++)
            {
                int v = _heard[start + i * second + j];
                sum += (double)v * v;
                if (v is short.MaxValue or short.MinValue)
                    clipped++;
            }
            loud[i] = (int)Math.Round(Math.Sqrt(sum / second) / 327.68);
        }
        return (loud, clipped);
    }

    public string WritePicture(byte[] png, string name)
    {
        Directory.CreateDirectory(Folder);
        string file = Path.Combine(Folder, name);
        File.WriteAllBytes(file, png);
        return file;
    }
}
