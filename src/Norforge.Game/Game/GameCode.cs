using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>
/// The game's functions, under sm's names. Those in Banks/ are translated from sm's C by tools/Translate: to change one,
/// change the tool's config.json, or write it by hand in a class of its own.
/// </summary>
public static unsafe partial class GameCode
{
    private static void APU_UploadBank(uint address) => Machine.UploadToApu(address);  // 0x808028

    private static void DebugGameOverMenu() => throw new NotSupportedException("The debug game over menu is not in sm");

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

    // ---- Written by hand elsewhere: sm's names for them ----
    private static ushort NextRandom() => GameLoop.NextRandom();
    private static byte WaitForNMI_Async() => Bit(Nmi.WaitForNMI_Async());
    private static void EnableNMI() => Nmi.EnableNMI();
    private static void LoadMirrorOfExploredMapTiles() => SaveFile.LoadExploredMap();
    private static void HandleFadeOut() => Screen.FadeOut();
    private static void HandleFadeIn() => Screen.FadeIn();
    private static void QueueMode7Transfers(byte bank, ushort list) => Nmi.QueueMode7Transfers(bank, list);
    private static void NMI_ProcessVramWriteQueue() => Nmi.ProcessVramWriteQueue();
    private static byte HasQueuedMusic() => Bit(Sound.HasQueuedMusic);
    private static void HandleMusicQueue() => Sound.HandleMusicQueue();
    private static void QueueMusic_Delayed8(ushort entry) => Sound.QueueMusic_Delayed8(entry);
    private static void QueueMusic_DelayedY(ushort entry, ushort delay) => Sound.QueueMusic(entry, delay);
    private static void QueueSfx1_Max6(ushort sound) => Sound.QueueSfx1_Max6((byte)sound);
    private static void QueueSfx2_Max6(ushort sound) => Sound.QueueSfx2_Max6((byte)sound);
    private static void QueueSfx3_Max6(ushort sound) => Sound.QueueSfx3_Max6((byte)sound);
    private static void ReadJoypadInputs() => Joypad.ReadJoypadInputs();
    private static void DecompressToMem(uint source, byte* to) => Decompress.ToMem(source, to);
    private static void SaveToSram(ushort slot) => SaveFile.SaveToSram(slot);
    private static byte LoadFromSram(ushort slot) => Bit(SaveFile.LoadFromSram(slot));
    private static void UnpackMapFromSave() => SaveFile.UnpackMapFromSave();
    private static void PackMapToSave() => SaveFile.PackMapToSave();
    private static void ClearOamExt() => Sprites.ClearOamExt();
    private static void ClearUnusedOam() => Sprites.ClearUnusedOam();
    private static void DrawSpritemap(byte bank, ushort map, ushort x, ushort y, ushort chr) => Sprites.DrawSpritemap(bank, map, x, y, chr);
    private static void DrawSpritemapOffScreen(ushort map, ushort x, ushort y, ushort chr) => Sprites.DrawSpritemapOffScreen(map, x, y, chr);
    private static void DrawMenuSpritemap(ushort id, ushort x, ushort y, ushort chr) => Menu.DrawSprite(id, x, y, chr);
    private static void MapVramForMenu() => Menu.MapVram();
    private static void LoadInitialMenuTiles() => Menu.LoadTiles();
    private static void LoadFileSelectPalettes() => Menu.LoadPalettes();
    private static void ClearMenuTilemap() => Menu.ClearPage();
    private static void LoadMenuTilemap(ushort at, ushort text) => Menu.Text(at, text);
    private static void DrawMenuSelectionMissile() => Menu.DrawMissile();
    private static void EnableHdmaObjects() => Hdma.EnableHdmaObjects();
    private static void DisableHdmaObjects() => Hdma.DisableHdmaObjects();
    private static void WaitUntilEndOfVblankAndClearHdma() => Hdma.Clear();
    private static void EnablePaletteFx() => PaletteFx.Enable();
    private static void DisablePaletteFx() => PaletteFx.Disable();
    private static void ClearPaletteFXObjects() => PaletteFx.ClearObjects();
    private static void SpawnPalfxObject(ushort id) => PaletteFx.Spawn(id);
    private static void PaletteFxHandler() => PaletteFx.Handle();
    private static byte Bit(bool value) => value ? (byte)1 : (byte)0;
}
