using Norforge.Api.Loading;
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
    public void Replace(string name, byte[] data)
    {
        Gameplay.Change();
        All.Replace(name, (byte[])data.Clone());
    }

    /// <summary>
    /// The same for what is only seen or heard (tilesets/, backgrounds/, scenes/, sound/), with as many bytes as before: achievements
    /// can still be earned.
    /// </summary>
    public void ReplaceArt(string name, byte[] data)
    {
        if (!(name.StartsWith("tilesets/") || name.StartsWith("backgrounds/") || name.StartsWith("scenes/") || name.StartsWith("sound/")))
            throw new ArgumentException($"{name} is not only seen or heard: use Replace", nameof(name));
        if (All.Get(name).Length is var length && data.Length != length)
            throw new ArgumentException($"{name} must stay {length} bytes long: or else use Replace", nameof(data));
        All.Replace(name, (byte[])data.Clone());
    }
}
