using System.Runtime.InteropServices;
using Norforge.Snes;
using Norforge.SuperMetroid;

namespace Norforge.Launcher.Model;

/// <summary>The game's data, made from the player's ROM, and a picture of the game made from it for the launcher's page.</summary>
internal static class GameData
{
    private static readonly Lock s_making = new();
    private static string File => Path.Combine(Folders.Player, GameAssets.FileName);
    private static string PictureFile => Path.Combine(Folders.Own, "cover.png");

    public static bool Ready => GameAssets.Problem(File) == null;

    /// <summary>Made again from where the ROM was, after an update that needs it.</summary>
    public static bool MakeAgain()
    {
        lock (s_making)
            return PlayerAssets.Ready(Folders.Player, null, out _);
    }

    /// <param name="stays">False: a copy, soon removed.</param>
    public static void Make(string rom, bool stays)
    {
        lock (s_making)
            if (!PlayerAssets.Ready(Folders.Player, rom, out _, stays))
                throw new Refusal(RomFile.Problem(rom) ?? "The game's data could not be made.");
    }

    /// <summary>The original game's, for a patch to be put on.</summary>
    public static GameAssets Load() => Ready ? GameAssets.Load(File) : throw new Refusal("A patch changes your own copy of the game. Give the launcher your Super Metroid ROM first, then the patch.");

    /// <summary>A moment of the game's own demo, in the rain, in HD: played here, seen by nobody. Kept.</summary>
    public static byte[]? Picture()
    {
        if (System.IO.File.Exists(PictureFile))
            return System.IO.File.ReadAllBytes(PictureFile);
        if (!Ready)
            return null;
        const int Width = 398, Frames = 3500;
        var console = new SnesConsole(GameAssets.Load(File), null);
        byte[] pixels = new byte[Width * Ppu.Height * 4];
        View.Width = Width;
        console.Ppu.ChipSprites = false;
        console.Ppu.SetOutput(pixels, Width * 4);
        for (int i = 0; i < Frames; i++)
            console.RunFrame(0);
        // From below the energy and the map
        const int Top = 32, Rows = Ppu.Height - Top;
        uint[] picture = MemoryMarshal.Cast<byte, uint>(pixels.AsSpan(Top * Width * 4)).ToArray(), large = new uint[picture.Length * Smoother.Scale * Smoother.Scale];
        for (int i = 0; i < picture.Length; i++)
            picture[i] = 0xff000000 | picture[i] & 0xff00 | picture[i] >> 16 & 0xff | (picture[i] & 0xff) << 16;
        var smoother = new Smoother(Width, Rows);
        smoother.Look(picture);
        smoother.Draw(picture, large);
        byte[] png = Png.Pack(large, Width * Smoother.Scale);
        System.IO.File.WriteAllBytes(PictureFile, png);
        return png;
    }
}
