using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>
/// The game's functions, under sm's names. Those in Banks/ are translated from sm's C by tools/Translate: to change one,
/// change the tool's config.json, or write it by hand in a class of its own.
/// </summary>
public static unsafe partial class GameCode
{
    internal static void APU_UploadBank(uint address) => Machine.UploadToApu(address);  // 0x808028

    internal static void DebugGameOverMenu() => throw new NotSupportedException("The debug game over menu is not in sm");

    /// <summary>Called through a table of functions with a result, which this has not: the C leaves it to chance.</summary>
    private static byte HandleMiscSamusPalette_NoResult()
    {
        HandleMiscSamusPalette();
        return 0;
    }

    /// <summary>A Bang's three parts. sm runs the ROM's own code here.</summary>
    private static void CallBang(uint address)
    {
        switch (address)
        {
            case 0xA3BB2B: Bang_Func_1(); break;
            case 0xA3BB4A: Bang_Func_2(); break;
            case 0xA3BB66: Bang_Func_3(); break;
            default: throw new InvalidOperationException($"A Bang's function is {address:X6}");
        }
    }

    /// <summary>
    /// For mods: where a shot would leave Samus, from her middle, and which way (0 up, clockwise to 4 down when she faces
    /// right; 5 down to 9 up when left). As in InitProjectilePositionDirection. Null: her pose cannot shoot.
    /// </summary>
    internal static (int X, int Y, int Direction)? Muzzle()
    {
        SamusPoseParams* pose = kPoseParams + samus_pose;
        int direction = pose->direction_shots_fired;
        if (direction == 16)
            direction = kPoseParams[samus_last_different_pose].direction_shots_fired;
        if (direction > 9)
            return null;
        bool runs = samus_pose is kPose_75_FaceL_Moonwalk_AimUL or kPose_76_FaceR_Moonwalk_AimUR || samus_movement_type == 1;
        int x = runs ? kProjectileOriginOffsets4_X[direction] : kProjectileOriginOffsets3_X[direction];
        int y = runs ? kProjectileOriginOffsets4_Y[direction] : kProjectileOriginOffsets3_Y[direction];
        return (x, y - (sbyte)pose->y_offset_to_gfx, direction);
    }

    // ---- Written by hand elsewhere: sm's names for them ----
    internal static ushort NextRandom() => GameLoop.NextRandom();
    internal static byte WaitForNMI_Async() => Bit(Nmi.WaitForNMI_Async());
    internal static void EnableNMI() => Nmi.EnableNMI();
    internal static void LoadMirrorOfExploredMapTiles() => SaveFile.LoadExploredMap();
    internal static void HandleFadeOut() => Screen.FadeOut();
    internal static void HandleFadeIn() => Screen.FadeIn();
    internal static void QueueMode7Transfers(byte bank, ushort list) => Nmi.QueueMode7Transfers(bank, list);
    internal static void NMI_ProcessVramWriteQueue() => Nmi.ProcessVramWriteQueue();
    internal static byte HasQueuedMusic() => Bit(Sound.HasQueuedMusic);
    internal static void HandleMusicQueue() => Sound.HandleMusicQueue();
    internal static void QueueMusic_Delayed8(ushort entry) => Sound.QueueMusic_Delayed8(entry);
    internal static void QueueMusic_DelayedY(ushort entry, ushort delay) => Sound.QueueMusic(entry, delay);
    internal static void QueueSfx1_Max6(ushort sound) => Sound.QueueSfx1_Max6((byte)sound);
    internal static void QueueSfx2_Max6(ushort sound) => Sound.QueueSfx2_Max6((byte)sound);
    internal static void QueueSfx3_Max6(ushort sound) => Sound.QueueSfx3_Max6((byte)sound);
    internal static void ReadJoypadInputs() => Joypad.ReadJoypadInputs();
    internal static void DecompressToMem(uint source, byte* to) => Decompress.ToMem(source, to);
    internal static void SaveToSram(ushort slot) => SaveFile.SaveToSram(slot);
    internal static byte LoadFromSram(ushort slot) => Bit(SaveFile.LoadFromSram(slot));
    internal static void UnpackMapFromSave() => SaveFile.UnpackMapFromSave();
    internal static void PackMapToSave() => SaveFile.PackMapToSave();
    internal static void ClearOamExt() => Sprites.ClearOamExt();
    internal static void ClearUnusedOam() => Sprites.ClearUnusedOam();
    internal static void DrawSpritemap(byte bank, ushort map, ushort x, ushort y, ushort chr) => Sprites.DrawSpritemap(bank, map, x, y, chr);
    internal static void DrawSpritemapOffScreen(ushort map, ushort x, ushort y, ushort chr) => Sprites.DrawSpritemapOffScreen(map, x, y, chr);
    internal static void DrawMenuSpritemap(ushort id, ushort x, ushort y, ushort chr) => Menu.DrawSprite(id, x, y, chr);
    internal static void MapVramForMenu() => Menu.MapVram();
    internal static void LoadInitialMenuTiles() => Menu.LoadTiles();
    internal static void LoadFileSelectPalettes() => Menu.LoadPalettes();
    internal static void ClearMenuTilemap() => Menu.ClearPage();
    internal static void LoadMenuTilemap(ushort at, ushort text) => Menu.Text(at, text);
    internal static void DrawMenuSelectionMissile() => Menu.DrawMissile();
    internal static void EnableHdmaObjects() => Hdma.EnableHdmaObjects();
    internal static void DisableHdmaObjects() => Hdma.DisableHdmaObjects();
    internal static void WaitUntilEndOfVblankAndClearHdma() => Hdma.Clear();
    internal static void EnablePaletteFx() => PaletteFx.Enable();
    internal static void DisablePaletteFx() => PaletteFx.Disable();
    internal static void ClearPaletteFXObjects() => PaletteFx.ClearObjects();
    internal static void SpawnPalfxObject(ushort id) => PaletteFx.Spawn(id);
    internal static void PaletteFxHandler() => PaletteFx.Handle();
    internal static byte Bit(bool value) => value ? (byte)1 : (byte)0;
}
