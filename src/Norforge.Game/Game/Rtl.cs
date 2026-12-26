using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Norforge.SuperMetroid;

/// <summary>What the game's code does to the console.</summary>
public interface IMachine
{
    void WriteReg(ushort reg, byte value);
    byte ReadReg(ushort reg);
    /// <summary>One of the four ports to the sound chip.</summary>
    void WriteApu(int port, byte value);
    /// <summary>Gives the sound chip a block of music or sounds from the ROM.</summary>
    void UploadToApu(uint address);
    void WriteSaveFile();
}

/// <summary>The functions not ported yet, still sm's C. Each goes when it is ported.</summary>
public unsafe interface IUnported
{
    bool GameState(int state);
    void LayerBlending();
    void PalFxPreInstr(uint ea, ushort k);
    (ushort K, ushort J) PalFxInstr(uint ea, ushort k, ushort j);
    void PalFxInit(uint ea, ushort k, ushort j);
    void HdmaPreInstr(uint ea, ushort k);
    byte* HdmaInstr(uint ea, ushort k, byte* p);

    // Samus, as the intro's scenes use them
    void SamusInitialize();
    void LoadBeam();
    /// <summary>What goes with samus_pose, which was changed.</summary>
    void SamusStartPose();
    void SamusStartAnimation();
    void SamusReadButtons();
    void SamusMove();
    void SamusDraw();
    void SamusDrawShots();
    void KillProjectile(ushort k);
}

/// <summary>The console's memories and helpers, for the game's code: all of it works on these, as the original did.</summary>
public static unsafe class Rtl
{
    public static byte* g_ram, g_sram, g_rom;
    public static IMachine Machine = null!;
    public static IUnported Unported = null!;

    public static void Attach(byte* ram, byte* sram, byte* rom, IMachine machine, IUnported unported)
    {
        g_ram = ram;
        g_sram = sram;
        g_rom = rom;
        Machine = machine;
        Unported = unported;
    }

    public static void WriteReg(int reg, int value) => Machine.WriteReg((ushort)reg, (byte)value);
    public static void WriteRegWord(int reg, int value)
    {
        WriteReg(reg, value);
        WriteReg(reg + 1, value >> 8);
    }
    /// <summary>Writes a register and the game's copy of it.</summary>
    public static void WriteReg(int reg, ref byte copy, byte value)
    {
        WriteReg(reg, value);
        copy = value;
    }
    public static ushort ReadRegWord(int reg)
    {
        int low = Machine.ReadReg((ushort)reg);
        return (ushort)(low | Machine.ReadReg((ushort)(reg + 1)) << 8);
    }

    public static byte* RomPtr(uint address) => g_rom + ((address >> 16 << 15 | address & 0x7fff) & 0x3fffff);
    public static byte* RomPtr(int bank, ushort address) => RomPtr((uint)bank << 16 | address);
    /// <summary>To add a 16-bit address of the bank to.</summary>
    public static byte* RomBankBase(int bank) => RomPtr((uint)bank << 16 | 0x8000) - 0x8000;
    public static ushort Word(byte* p) => Unsafe.ReadUnaligned<ushort>(p);
    public static ushort RomWord(int bank, int address) => Word(RomPtr(bank, (ushort)address));

    /// <summary>The 16-bit address of a place in memory.</summary>
    public static ushort Addr16(void* p) => (ushort)((byte*)p - g_ram);

    public static ref byte Lo(ref ushort value) => ref Unsafe.As<ushort, byte>(ref value);
    public static ref byte Hi(ref ushort value) => ref Unsafe.Add(ref Unsafe.As<ushort, byte>(ref value), 1);
    /// <summary>A ROM address without its bank.</summary>
    public static ushort Low(uint address) => (ushort)address;
    public static bool Sign8(int value) => (value & 0x80) != 0;
    public static bool Sign16(int value) => (value & 0x8000) != 0;
    public static ushort Swap16(int value) => (ushort)(value << 8 | value >> 8 & 0xff);

    /// <summary>Adds to a number of 32 bits in two halves.</summary>
    public static void AddToHiLo(ref ushort high, ref ushort low, ushort addHigh, ushort addLow)
    {
        uint sum = ((uint)high << 16 | low) + ((uint)addHigh << 16 | addLow);
        low = (ushort)sum;
        high = (ushort)(sum >> 16);
    }

    public static void AddToHiLo(ref ushort high, ref ushort low, int add) => AddToHiLo(ref high, ref low, (ushort)(add >> 16), (ushort)add);

    public static void Clear(int at, int size) => new Span<byte>(g_ram + at, size).Clear();
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct LongPtr
{
    public ushort addr;
    public byte bank;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OamEnt
{
    public byte xcoord, ycoord;
    /// <summary>The tile, and in the high byte the palette, priority and flips.</summary>
    public ushort charnum_flags;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct VramWriteEntry
{
    public ushort size;
    public LongPtr src;
    public ushort vram_dst;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct VramReadQueueEnt
{
    public ushort vram_target, dma_parameters;
    public LongPtr src;
    public ushort size;
}

[Flags]
public enum Button : ushort
{
    R = 0x10, L = 0x20, X = 0x40, A = 0x80, Right = 0x100, Left = 0x200, Down = 0x400, Up = 0x800,
    Start = 0x1000, Select = 0x2000, Y = 0x4000, B = 0x8000,
}
