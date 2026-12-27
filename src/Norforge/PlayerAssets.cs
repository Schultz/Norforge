namespace Norforge;

/// <summary>
/// The game's data in the player's folder: made the first time from their ROM, then read. The launcher, built with this
/// file too, makes it in the same way.
/// </summary>
internal static class PlayerAssets
{
    // Where the ROM was, never a copy of it: a later Norforge that makes other data finds it there by itself, if it still is
    private const string RomNote = "rom.txt";

    /// <param name="folder">The player's.</param>
    /// <param name="rom">Null: the one used before, if the data must be made again.</param>
    /// <param name="problem">What to tell the player when the result is null.</param>
    public static GameAssets? Get(string folder, string? rom, out string problem)
    {
        string file = Path.Combine(folder, GameAssets.FileName);
        return Ready(folder, rom, out problem) ? GameAssets.Load(file) : null;
    }

    /// <summary>Makes the data if it must be.</summary>
    /// <param name="note">The ROM will still be there later.</param>
    public static bool Ready(string folder, string? rom, out string problem, bool note = true)
    {
        problem = "";
        string file = Path.Combine(folder, GameAssets.FileName), noteFile = Path.Combine(folder, RomNote);
        if (GameAssets.Problem(file) is not { } why)
            return true;
        if (rom == null && File.Exists(noteFile))
            rom = File.ReadAllText(noteFile).Trim();
        if (rom == null)
        {
            problem = "drop your Super Metroid ROM here (needed once)";
            return false;
        }
        if (RomFile.Problem(rom) is { } wrong)
        {
            problem = $"{wrong}. Drop another here";
            return false;
        }
        Console.WriteLine($"Making {Path.GetFullPath(file)} from the ROM: {why}");
        AssetBuilder.Build(rom).Save(file);
        if (note)
            File.WriteAllText(noteFile, rom);
        return true;
    }
}
