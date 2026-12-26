using System.Runtime.InteropServices;
using Norforge.Snes;

namespace Norforge.Reference;

/// <summary>Whose code plays the game.</summary>
public enum ReferenceMode
{
    /// <summary>The ROM's own code and sm's C, compared after every frame.</summary>
    Both = 0,
    /// <summary>sm's C alone.</summary>
    C = 1,
    /// <summary>The ROM's own code alone, emulated; without its music.</summary>
    Rom = 2,
    /// <summary>The C# code, with sm's C for what is not ported yet.</summary>
    CSharp = 3,
    /// <summary>The same, and sm's C plays each frame too, from the same state: <see cref="CMachine.Difference"/>.</summary>
    CSharpAndC = 4,
}

/// <summary>The sm C code (native/smref_api.c). It keeps its state in globals: one game a process.</summary>
public static unsafe partial class ReferenceEngine
{
    private const string Dll = "smref";
    public const int PixelsPitch = 256 * 4;

    [LibraryImport(Dll, StringMarshalling = StringMarshalling.Utf8)] private static partial int smref_init(string romPath, int mode);
    [LibraryImport(Dll)] private static partial void smref_run_frame(int inputs);
    [LibraryImport(Dll)] private static partial void smref_render_audio(short* buffer, int samples);
    [LibraryImport(Dll)] private static partial uint* smref_log(out int count);
    [LibraryImport(Dll)] private static partial void smref_log_clear();
    [LibraryImport(Dll)] private static partial byte* smref_ram();
    [LibraryImport(Dll)] private static partial byte* smref_pixels();
    [LibraryImport(Dll)] private static partial ushort* smref_vram();
    [LibraryImport(Dll)] private static partial ushort* smref_cgram();
    [LibraryImport(Dll)] private static partial ushort* smref_oam();
    [LibraryImport(Dll)] private static partial byte* smref_high_oam();
    [LibraryImport(Dll)] private static partial int smref_mismatch();
    [LibraryImport(Dll)] private static partial void smref_ppu_init();
    [LibraryImport(Dll)] private static partial void smref_ppu_write(int adr, int val);
    [LibraryImport(Dll)] private static partial void smref_ppu_read(int adr);
    [LibraryImport(Dll)] private static partial void smref_ppu_line(int line);
    [LibraryImport(Dll)] private static partial void smref_ppu_vblank();

    [LibraryImport(Dll)] private static partial void smref_watch();
    [LibraryImport(Dll)] private static partial int smref_in_c();
    [LibraryImport(Dll)] private static partial byte* smref_where();

    [LibraryImport(Dll)] private static partial byte* smref_scratch();
    [LibraryImport(Dll)] private static partial int* smref_amount();
    [LibraryImport(Dll)] private static partial int smref_call_c(int function, ulong* a, ulong* result, ushort* spawn, void* kept);
    [LibraryImport(Dll)] private static partial void smref_call_end(int compare, void* kept);
    [LibraryImport(Dll)] private static partial int smref_call_size();

    /// <summary>For tools/SmDiff: one function of the game in the C, then in C# from the same state (native/smref_functions.c).</summary>
    public static class Calls
    {
        /// <summary>0x12000 bytes for what arguments point to.</summary>
        public static byte* Scratch => smref_scratch();
        private static readonly void* Kept = NativeMemory.AllocZeroed((nuint)smref_call_size());
        public static int* Amount => smref_amount();
        /// <summary>0, or 1: it crashed, 2: it did not end.</summary>
        public static int InC(int function, ulong* a, out ulong result, ushort* spawn)
        {
            ulong r = 0;
            int how = smref_call_c(function, a, &r, spawn, Kept);
            result = r;
            return how;
        }
        /// <summary>Puts the state back. What the C# did otherwise, if asked.</summary>
        public static string End(bool compare)
        {
            smref_call_end(compare ? 1 : 0, Kept);
            return compare ? CMachine.Difference : "";
        }
    }

    /// <summary>For a test: a crash of the C on this thread ends the program and says where it was.</summary>
    public static void Watch() => smref_watch();
    /// <summary>Where the C is, or "C#", called from another thread.</summary>
    public static string Where() => smref_in_c() != 0 ? Marshal.PtrToStringUTF8((nint)smref_where())! : "C#";

    /// <summary>Loads the ROM. Saves go to "saves" in the current directory.</summary>
    public static void Start(string romPath, ReferenceMode mode)
    {
        bool csharp = mode is ReferenceMode.CSharp or ReferenceMode.CSharpAndC;
        if (smref_init(romPath, (int)(csharp ? ReferenceMode.C : mode)) != 0)
            throw new InvalidOperationException($"sm could not load {romPath}");
        if (csharp)
            CMachine.TakeOver(mode == ReferenceMode.CSharpAndC);
    }

    public static void RunFrame(int inputs)
    {
        smref_run_frame(inputs);
        CMachine.ThrowPending();
    }

    /// <summary>Changes the game's memory between two frames, for the checks.</summary>
    public static void Poke(int address, byte value) => smref_ram()[address] = value;

    /// <summary>The frame's sound: 44100 Hz, left and right in turn, 735 of each.</summary>
    public static void RenderAudio(Span<short> buffer)
    {
        fixed (short* p = buffer)
            smref_render_audio(p, buffer.Length / 2);
    }

    /// <summary>Plays what the C did to its PPU since the last call on <paramref name="ppu"/>, which draws the frame.</summary>
    public static void Replay(Ppu ppu)
    {
        uint* log = smref_log(out int count);
        foreach (uint e in new ReadOnlySpan<uint>(log, count))
        {
            switch (e >> 16)
            {
                case 0: ppu.Write((byte)(e >> 8), (byte)e); break;
                case 1: ppu.Read((byte)(e >> 8)); break;
                case 2: ppu.RunLine((byte)e); break;
                case 3: ppu.Vblank(); break;
            }
        }
        smref_log_clear();
    }

    [LibraryImport(Dll)] private static partial byte* smref_sound_ram();
    [LibraryImport(Dll)] private static partial byte* smref_sound_registers();
    public static ReadOnlySpan<byte> SoundMemory => new(smref_sound_ram(), 0x10000);
    public static ReadOnlySpan<byte> SoundRegisters => new(smref_sound_registers(), 0x80);
    public static ReadOnlySpan<byte> Save => new(CMachine.Save, 0x2000);
    public static ReadOnlySpan<byte> Ram => new(smref_ram(), 0x20000);
    public static ReadOnlySpan<byte> Pixels => new(smref_pixels(), PixelsPitch * Ppu.Height);

    /// <summary>The C and the ROM's own code disagreed in the last 300 frames (<see cref="ReferenceMode.Both"/>).</summary>
    public static bool Mismatch => smref_mismatch() != 0;

    /// <summary>What differs between the C's PPU and this one after a <see cref="Replay"/>; null: nothing.</summary>
    public static string? Compare(Ppu ppu, ReadOnlySpan<byte> pixels)
    {
        return First("video memory", new ReadOnlySpan<ushort>(smref_vram(), 0x8000), ppu.Vram)
            ?? First("colors", new ReadOnlySpan<ushort>(smref_cgram(), 0x100), ppu.Cgram)
            ?? First("sprites", new ReadOnlySpan<ushort>(smref_oam(), 0x100), ppu.Oam)
            ?? First("sprites' high bits", new ReadOnlySpan<byte>(smref_high_oam(), 0x20), ppu.HighOam)
            ?? First("picture (byte of 1024 a line)", Pixels, pixels[..Pixels.Length]);
    }

    public static string? First<T>(string what, ReadOnlySpan<T> c, ReadOnlySpan<T> ours) where T : unmanaged, IEquatable<T>
    {
        int i = c.CommonPrefixLength(ours);
        return i == c.Length ? null : $"{what} at {i}: C {c[i]:x}, C# {ours[i]:x}";
    }

    /// <summary>The C's PPU alone, no ROM and no game: for tools/SmDiff.</summary>
    public static class PpuOnly
    {
        public static void Init() => smref_ppu_init();
        public static void Write(int adr, int val) => smref_ppu_write(adr, val);
        public static void Read(int adr) => smref_ppu_read(adr);
        public static void Line(int line) => smref_ppu_line(line);
        public static void Vblank() => smref_ppu_vblank();
    }
}
