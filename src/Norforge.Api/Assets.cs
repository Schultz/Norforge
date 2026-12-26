using Norforge.SuperMetroid;

namespace Norforge.Api;

/// <summary>
/// The game's data as it was taken from the ROM, by name: "levels/91F8-0", "tilesets/00/tiles", "backgrounds/...",
/// "scenes/...", "sound/05", "banks/8F". <c>Norforge --export folder</c> writes them all, with pictures of the rooms and tiles.
/// </summary>
public sealed class Assets
{
    internal Assets() { }

    private static GameAssets All => Current ?? Rtl.Assets ?? throw new InvalidOperationException("The game's data is not loaded yet");
    internal static GameAssets? Current;

    public IEnumerable<string> Names => All.Names;
    public byte[] Get(string name) => (byte[])All.Get(name).Clone();

    /// <summary>
    /// Puts another in its place, of any size the game has room for: seen when the game next loads it. The banks (tables that the
    /// game reads by address) keep their size, and are to be replaced in <see cref="Mod.Load"/>: later has no effect.
    /// </summary>
    public void Replace(string name, byte[] data) => All.Replace(name, (byte[])data.Clone());
}
