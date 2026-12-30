namespace Norforge;

/// <summary>
/// The game's data in the player's folder: made the first time from their ROM, then read. The launcher, built with this
/// file too, makes it in the same way. A profile with a patch has data of its own, made from that one, in its Patch folder.
/// </summary>
internal static class PlayerAssets
{
    // Where the ROM was, never a copy of it: a later Norforge that makes other data finds it there by itself, if it still is
    private const string RomNote = "rom.txt";

    /// <summary>In a profile's folder: the patch, as the player gave it, and the data made with it.</summary>
    public const string PatchFolder = "Patch";

    /// <summary>The patch's file; null: the profile has none.</summary>
    public static string? PatchOf(string profile)
    {
        string folder = Path.Combine(profile, PatchFolder);
        return Directory.Exists(folder) ? Directory.GetFiles(folder).FirstOrDefault(f => RomPatch.Kinds.Contains(Path.GetExtension(f).ToLowerInvariant())) : null;
    }

    public static string PatchedFile(string profile) => Path.Combine(profile, PatchFolder, GameAssets.FileName);

    /// <param name="folder">The player's.</param>
    /// <param name="profile">The one that is played: the same folder if there are none.</param>
    /// <param name="rom">Null: the one used before, if the data must be made again.</param>
    /// <param name="problem">What to tell the player when the result is null.</param>
    public static GameAssets? Get(string folder, string profile, string? rom, out string problem)
    {
        if (!Ready(folder, rom, out problem))
            return null;
        string file = Path.Combine(folder, GameAssets.FileName), patched = PatchedFile(profile);
        if (PatchOf(profile) is not { } patch)
            return GameAssets.Load(file);
        if (GameAssets.Problem(patched) is { } why)
        {
            Console.WriteLine($"Making {patched} with the patch: {why}");
            try
            {
                PatchedGame.Make(GameAssets.Load(file), File.ReadAllBytes(patch), Path.GetFileNameWithoutExtension(patch)).Save(patched);
            }
            catch (InvalidDataException e)
            {
                problem = $"the patch cannot be put on the game: {e.Message}";
                return null;
            }
        }
        return GameAssets.Load(patched);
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
