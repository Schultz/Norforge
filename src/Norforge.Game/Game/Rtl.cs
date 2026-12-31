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

/// <summary>The console's memories and helpers, for the game's code: all of it works on these, as the original did.</summary>
public static unsafe class Rtl
{
    public static byte* g_ram, g_sram, g_rom;
    public static IMachine Machine = null!;
    /// <summary>Null when sm's C lends its memory (tools/SmDiff): everything is read packed, as in the ROM.</summary>
    public static GameAssets? Assets;

    public static void Attach(byte* ram, byte* sram, byte* rom, IMachine machine)
    {
        g_ram = ram;
        g_sram = sram;
        g_rom = rom;
        Machine = machine;
        foreach (var (at, table, size) in s_tables)
            Copy((void*)table, RomPtr(at), size);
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
    /// <summary>Which function of a table. A patch's data can ask for one that only its own program has: the first is taken then.</summary>
    public static int Within(int i, int count) =>
        (uint)i < (uint)count ? i : Assets?.Patch != null ? 0 : throw new IndexOutOfRangeException($"There is no function {i} in a table of {count}");
    /// <summary>
    /// A number in the game's program, by its instruction's address. A patch that changes the number, and nothing else there, has its own:
    /// <see cref="GameAssets.Numbers"/>.
    /// </summary>
    /// <param name="usual">The original's.</param>
    public static ushort Code(uint at, ushort usual) => Assets?.Numbers is { } its && its.TryGetValue(at, out ushort number) ? number : usual;
    public static byte Code8(uint at, byte usual) => (byte)Code(at, usual);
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

    public static void AddToHiLo(ushort* high, ushort* low, uint add) => AddToHiLo(ref *high, ref *low, (int)add);

    // ---- What the translated code (Banks/) uses in place of C's own ways ----

    public static bool Sign32(int value) => value < 0;
    /// <summary>The address of a variable. Only for the console's memory, tables and structures in it, which never move.</summary>
    public static T* Ptr<T>(ref T variable) where T : unmanaged => (T*)Unsafe.AsPointer(ref variable);
    public static byte* RomPtrWithBank(byte bank, ushort address) => RomPtr(bank, address);
    public static byte* RomPtr_RAM(ushort address) => g_ram + address;
    public static byte ReadReg(int reg) => Machine.ReadReg((ushort)reg);
    public static void RtlApuWrite(uint port, byte value) => Machine.WriteApu((int)(port & 3), value);
    public static void RtlWriteSram() => Machine.WriteSaveFile();
    /// <summary>Unpacked tiles straight to the picture chip's memory; false: they are not among the assets.</summary>
    public static bool UnpackedToVram(uint source, ushort to)
    {
        if (Assets?.Unpacked(source) is not { } ready)
            return false;
        for (int i = 0; i < ready.Length; i++)
            WriteReg(Reg.VMDATAL + (to + i & 1), ready[i]);
        return true;
    }
    public static uint Load24(LongPtr* p) => (uint)(p->bank << 16 | p->addr);
    public static void mov24(LongPtr* p, uint value)
    {
        p->addr = (ushort)value;
        p->bank = (byte)(value >> 16);
    }
    public static ushort Mult8x8(byte a, byte b) => (ushort)(a * b);
    public static ushort SnesDivide(ushort a, byte b) => (ushort)(b == 0 ? 0xffff : a / b);
    public static ushort SnesModulus(ushort a, byte b) => (ushort)(b == 0 ? a : a % b);
    /// <summary>sm's mark for what the original can never reach.</summary>
    public static bool Unreachable()
    {
        g_ram[0x1ffff] = 1;
        return false;
    }
    public static void Copy(void* to, void* from, int size) => Buffer.MemoryCopy(from, to, size, size);
    public static void Fill(void* at, byte value, int size) => new Span<byte>(at, size).Fill(value);
    public static int Compare(byte* a, byte* b, int size) => new Span<byte>(a, size).SequenceCompareTo(new Span<byte>(b, size));
    public static byte* Text(string text)
    {
        if (!s_texts.TryGetValue(text, out nint p))
            s_texts[text] = p = Marshal.StringToCoTaskMemUTF8(text);
        return (byte*)p;
    }
    private static readonly Dictionary<string, nint> s_texts = [];

    /// <summary>A table with an address, never freed. count: at least so many entries, the rest 0.</summary>
    /// <param name="at">Where the ROM has these values: read from there, as a patch or a mod may have changed them. 0: not known.</param>
    public static ConstTable<T> Table<T>(ReadOnlySpan<T> values, int count = 0, uint at = 0) where T : unmanaged
    {
        count = Math.Max(count, values.Length);
        var table = (T*)NativeMemory.AllocZeroed((nuint)count, (nuint)sizeof(T));
        values.CopyTo(new Span<T>(table, count));
        if (at != 0)
        {
            s_tables.Add((at, (nint)table, values.Length * sizeof(T)));
            if (g_rom != null)
                Copy(table, RomPtr(at), values.Length * sizeof(T));
        }
        return new(table, count);
    }
    private static readonly List<(uint At, nint Table, int Size)> s_tables = [];
    public static ConstTable<T> Table<T>(int count) where T : unmanaged => Table<T>([], count);

    /// <summary>C's comma: does the first ones in order, and is the last.</summary>
    public static T After<TFirst, T>(TFirst first, T value) => value;
    public static PairU16 MakePairU16(ushort k, ushort j) => new() { k = k, j = j };
    public static int Do(delegate*<void> f) { f(); return 0; }
    public static int Do(delegate*<ushort, void> f, ushort k) { f(k); return 0; }

    public static void Clear(int at, int size) => new Span<byte>(g_ram + at, size).Clear();
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct LongPtr
{
    public ushort addr;
    public byte bank;
}

[StructLayout(LayoutKind.Explicit, Size = 4)]
public struct OamEnt
{
    [FieldOffset(0)] public byte xcoord;
    [FieldOffset(1)] public byte ycoord;
    [FieldOffset(2)] public byte charnum;
    /// <summary>The palette, priority and flips.</summary>
    [FieldOffset(3)] public byte flags;
    [FieldOffset(2)] public ushort charnum_flags;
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

/// <summary>A table of the game's. Past its end there is 0: sm's C reads whatever is next to it.</summary>
public readonly unsafe struct ConstTable<T>(T* at, int count) where T : unmanaged
{
    public ref T this[long i]
    {
        get
        {
            if ((ulong)i < (ulong)count)
                return ref at[i];
            ConstTables.PastAnEnd = true;
            *s_nothing = default;
            return ref *s_nothing;
        }
    }
    /// <summary>Two bytes of it, by their place in bytes.</summary>
    public byte* Bytes(long i)
    {
        if (i >= 0 && i + 2 <= (long)count * sizeof(T))
            return (byte*)at + i;
        ConstTables.PastAnEnd = true;
        *s_nothing = default;
        return (byte*)s_nothing;
    }
    private static readonly T* s_nothing = (T*)NativeMemory.AllocZeroed((nuint)sizeof(T) + 8);
    public static implicit operator T*(ConstTable<T> table) => table.At;
    public T* At => at;
}

public static class ConstTables
{
    /// <summary>For tools/SmDiff: something was read past the end of a table.</summary>
    public static bool PastAnEnd { get; set; }
}
