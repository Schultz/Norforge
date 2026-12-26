using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Norforge.SuperMetroid;

namespace Norforge.Reference;

/// <summary>
/// The C# game code in the C's place: it works on the C's memory and console.
/// </summary>
public static unsafe partial class CMachine
{
    private const string Dll = "smref";
    [LibraryImport(Dll)] private static partial void smref_set_logic(delegate* unmanaged<void> logic, int compare);
    [LibraryImport(Dll)] private static partial byte* smref_difference();
    [LibraryImport(Dll)] private static partial byte* smref_ram();
    [LibraryImport(Dll)] private static partial byte* smref_sram();
    [LibraryImport(Dll)] private static partial byte* smref_rom();
    [LibraryImport(Dll)] private static partial void smref_write_reg(int reg, int value);
    [LibraryImport(Dll)] private static partial int smref_read_reg(int reg);
    [LibraryImport(Dll)] private static partial void smref_apu_write(int port, int value);
    [LibraryImport(Dll)] private static partial void smref_apu_upload(uint address);
    [LibraryImport(Dll)] private static partial void smref_write_sram();

    internal static byte* Save => smref_sram();

    private static ExceptionDispatchInfo? s_exception;

    /// <param name="compare">The C plays each frame first, from the same state: see <see cref="Difference"/>.</param>
    internal static void TakeOver(bool compare)
    {
        Rtl.Attach(smref_ram(), smref_sram(), smref_rom(), new Console());
        smref_set_logic(&Frame, compare ? 1 : 0);
    }

    /// <summary>What the C# did otherwise than the C in the last frame, when comparing; empty: nothing.</summary>
    public static string Difference => Marshal.PtrToStringUTF8((nint)smref_difference())!;

    [UnmanagedCallersOnly]
    private static void Frame()
    {
        // An exception must not go through the C: it waits until the C has returned
        try { GameLoop.RunOneFrame(); }
        catch (Exception e) { s_exception = ExceptionDispatchInfo.Capture(e); }
    }

    internal static void ThrowPending() => s_exception?.Throw();

    private sealed class Console : IMachine
    {
        public void WriteReg(ushort reg, byte value) => smref_write_reg(reg, value);
        public byte ReadReg(ushort reg) => (byte)smref_read_reg(reg);
        public void WriteApu(int port, byte value) => smref_apu_write(port, value);
        public void UploadToApu(uint address) => smref_apu_upload(address);
        public void WriteSaveFile() => smref_write_sram();
    }
}
