using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Norforge.SuperMetroid;

namespace Norforge.Reference;

/// <summary>
/// The C# game code in the C's place: it works on the C's memory and console, and calls the C for what is not ported.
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
    [LibraryImport(Dll)] private static partial int smref_c_game_state(int state);
    [LibraryImport(Dll)] private static partial void smref_c_layer_blending();
    [LibraryImport(Dll)] private static partial void smref_c_cinematic_function(uint ea);
    [LibraryImport(Dll)] private static partial int smref_c_cinematic_spr_instr(uint ea, int k, int j);
    [LibraryImport(Dll)] private static partial void smref_c_cinematic_spr_pre_instr(uint ea, int j);
    [LibraryImport(Dll)] private static partial void smref_c_cinematic_sprite_setup(uint ea, int j);
    [LibraryImport(Dll)] private static partial void smref_c_mode7_object_init(uint ea, int j);
    [LibraryImport(Dll)] private static partial int smref_c_mode7_instr(uint ea, int k, int j);
    [LibraryImport(Dll)] private static partial void smref_c_mode7_pre_instr(uint ea, int k);
    [LibraryImport(Dll)] private static partial void smref_c_palfx_pre_instr(uint ea, int k);
    [LibraryImport(Dll)] private static partial uint smref_c_palfx_instr(uint ea, int k, int j);
    [LibraryImport(Dll)] private static partial void smref_c_palfx_init(uint ea, int k, int j);
    [LibraryImport(Dll)] private static partial void smref_c_hdma_pre_instr(uint ea, int k);
    [LibraryImport(Dll)] private static partial byte* smref_c_hdma_instr(uint ea, int k, byte* j);

    private static ExceptionDispatchInfo? s_exception;

    /// <summary>How often the C# called the C, by what it called and the game state it was in.</summary>
    public static readonly Dictionary<(int State, string What, uint Address), int> CallsToC = [];

    /// <param name="compare">The C plays each frame first, from the same state: see <see cref="Difference"/>.</param>
    internal static void TakeOver(bool compare)
    {
        Rtl.Attach(smref_ram(), smref_sram(), smref_rom(), new Console(), new Rest());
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

    private sealed class Rest : IUnported
    {
        private static void Count(string what, uint address = 0) =>
            CollectionsMarshal.GetValueRefOrAddDefault(CallsToC, (Ram.game_state, what, address), out _)++;

        public bool GameState(int state) { Count("game state"); return smref_c_game_state(state) != 0; }
        public void LayerBlending() { Count("layer blending"); smref_c_layer_blending(); }
        public void CinematicFunction(uint ea) { Count("cinematic function", ea); smref_c_cinematic_function(ea); }
        public ushort CinematicSprInstr(uint ea, ushort k, ushort j) { Count("cinematic sprite", ea); return (ushort)smref_c_cinematic_spr_instr(ea, k, j); }
        public void CinematicSprPreInstr(uint ea, ushort j) { Count("cinematic sprite", ea); smref_c_cinematic_spr_pre_instr(ea, j); }
        public void CinematicSpriteSetup(uint ea, ushort j) { Count("cinematic sprite", ea); smref_c_cinematic_sprite_setup(ea, j); }
        public void Mode7ObjectInit(uint ea, ushort j) { Count("mode 7 object", ea); smref_c_mode7_object_init(ea, j); }
        public ushort Mode7Instr(uint ea, ushort k, ushort j) { Count("mode 7 object", ea); return (ushort)smref_c_mode7_instr(ea, k, j); }
        public void Mode7PreInstr(uint ea, ushort k) { Count("mode 7 object", ea); smref_c_mode7_pre_instr(ea, k); }
        public void PalFxPreInstr(uint ea, ushort k) { Count("palette effect", ea); smref_c_palfx_pre_instr(ea, k); }
        public (ushort K, ushort J) PalFxInstr(uint ea, ushort k, ushort j)
        {
            Count("palette effect", ea);
            uint r = smref_c_palfx_instr(ea, k, j);
            return ((ushort)(r >> 16), (ushort)r);
        }
        public void PalFxInit(uint ea, ushort k, ushort j) { Count("palette effect", ea); smref_c_palfx_init(ea, k, j); }
        public void HdmaPreInstr(uint ea, ushort k) { Count("HDMA effect", ea); smref_c_hdma_pre_instr(ea, k); }
        public byte* HdmaInstr(uint ea, ushort k, byte* p) { Count("HDMA effect", ea); return smref_c_hdma_instr(ea, k, p); }
    }
}
