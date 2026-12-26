namespace Norforge;

/// <summary>The game's data in the player's folder (the current one): made the first time from their ROM, then read.</summary>
internal static class PlayerAssets
{
    // Where the ROM was, never a copy of it: a later Norforge that makes other data finds it there by itself, if it still is
    private const string RomNote = "rom.txt";

    /// <param name="rom">Null: the one used before, if the data must be made again.</param>
    /// <param name="problem">What to tell the player when the result is null.</param>
    public static GameAssets? Get(string? rom, out string problem)
    {
        problem = "";
        if (GameAssets.Problem(GameAssets.FileName) is not { } why)
            return GameAssets.Load(GameAssets.FileName);
        if (rom == null && File.Exists(RomNote))
            rom = File.ReadAllText(RomNote).Trim();
        if (rom == null)
        {
            problem = "drop your Super Metroid ROM here (needed once)";
            return null;
        }
        if (RomFile.Problem(rom) is { } wrong)
        {
            problem = $"{wrong}. Drop another here";
            return null;
        }
        Console.WriteLine($"Making {Path.GetFullPath(GameAssets.FileName)} from the ROM: {why}");
        GameAssets assets = AssetBuilder.Build(rom);
        assets.Save(GameAssets.FileName);
        File.WriteAllText(RomNote, rom);
        return assets;
    }
}
