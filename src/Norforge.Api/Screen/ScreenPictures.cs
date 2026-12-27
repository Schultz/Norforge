namespace Norforge.Api;

/// <summary>A picture of the mod's own, from a PNG file, to be drawn with <see cref="ScreenPictures"/>. Make it once.</summary>
public sealed class Picture
{
    internal readonly byte[] Png;

    private Picture(byte[] png) => Png = png;

    public static Picture FromFile(string file) => FromPng(File.ReadAllBytes(file));
    public static Picture FromPng(byte[] png) => png is [0x89, (byte)'P', (byte)'N', (byte)'G', ..]
        ? new((byte[])png.Clone()) : throw new ArgumentException("This is not a PNG picture", nameof(png));
}

internal readonly record struct ScreenPicture(Picture Picture, float X, float Y, float Width, float Height, float Opacity);

/// <summary>
/// What mods draw over the game's picture, set anew each frame in <see cref="GameEvents.Drawing"/>. Places are in the screen's
/// pixels, from its top left corner: <see cref="Game.ScreenWidth"/> by 224. It is drawn as fine as the window is.
/// </summary>
public sealed class ScreenPictures
{
    internal readonly List<ScreenPicture> All = [];

    internal ScreenPictures() { }

    /// <param name="opacity">1: whole, 0: not seen.</param>
    public void Draw(Picture picture, float x, float y, float width, float height, float opacity = 1) =>
        All.Add(new(picture, x, y, width, height, Math.Clamp(opacity, 0, 1)));
}
