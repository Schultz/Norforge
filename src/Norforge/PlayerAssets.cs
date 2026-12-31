using System.Text.Json;
using System.Text.Json.Serialization;

namespace Norforge;

/// <summary>
/// The game's data in the player's folder: made the first time from their ROM, then read. The launcher, built with this
/// file too, makes it in the same way. A profile with patches has data of its own, made from that one, in its Patch folder.
/// </summary>
internal static class PlayerAssets
{
    // Where the ROM was, never a copy of it: a later Norforge that makes other data finds it there by itself, if it still is
    private const string RomNote = "rom.txt";

    /// <summary>In a profile's folder: the patches, as the player gave them, their order, and the data made with them.</summary>
    public const string PatchFolder = "Patch";
    private const string PatchList = "patches.json";

    /// <param name="File">Its name in the folder.</param>
    /// <param name="About">What it does by itself, known when it was put there.</param>
    public sealed record PatchEntry(string File, bool On, PatchInfo? About = null)
    {
        [JsonIgnore] public string Name => Path.GetFileNameWithoutExtension(File);
    }

    /// <summary>In their order: where two change the same, the later one's is played. A file that no list has is on, after the others.</summary>
    public static List<PatchEntry> PatchesOf(string profile)
    {
        string folder = Path.Combine(profile, PatchFolder), list = Path.Combine(folder, PatchList);
        if (!Directory.Exists(folder))
            return [];
        var there = Directory.GetFiles(folder).Select(f => Path.GetFileName(f)!).Where(f => RomPatch.Kinds.Contains(Path.GetExtension(f).ToLowerInvariant())).Order(StringComparer.Ordinal).ToList();
        List<PatchEntry> all = [];
        try
        {
            if (File.Exists(list))
                all = (JsonSerializer.Deserialize<List<PatchEntry>>(File.ReadAllText(list), s_json) ?? []).Where(p => there.Remove(p.File)).ToList();
        }
        catch (JsonException) { }   // as without it
        return [.. all, .. there.Select(f => new PatchEntry(f, true))];
    }

    public static void SavePatches(string profile, IEnumerable<PatchEntry> patches) =>
        File.WriteAllText(Path.Combine(profile, PatchFolder, PatchList), JsonSerializer.Serialize(patches, s_json));
    private static readonly JsonSerializerOptions s_json = new() { WriteIndented = true };

    /// <summary>Those that are on, to be put on the game.</summary>
    public static List<PatchFile> Read(string profile, IEnumerable<PatchEntry> patches) =>
        [.. patches.Where(p => p.On).Select(p => new PatchFile(p.Name, File.ReadAllBytes(Path.Combine(profile, PatchFolder, p.File))))];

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
        List<PatchFile> patches = Read(profile, PatchesOf(profile));
        if (patches.Count == 0)
            return GameAssets.Load(file);
        if ((GameAssets.Problem(patched) ?? (GameAssets.StampOf(patched) == PatchedGame.Stamp(patches) ? null : "it is of other patches")) is { } why)
        {
            Console.WriteLine($"Making {patched} with the patches: {why}");
            try
            {
                PatchedGame.Make(GameAssets.Load(file), patches).Save(patched);
            }
            catch (InvalidDataException e)
            {
                problem = $"the patches cannot be put on the game: {e.Message}";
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
