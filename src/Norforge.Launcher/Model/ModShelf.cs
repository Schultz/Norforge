using System.Diagnostics;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Norforge.Launcher.Model;

/// <param name="Folder">Its name: what a profile's options turn off.</param>
/// <param name="Problem">Why it cannot run; null: it can.</param>
internal sealed record InstalledMod(string Folder, string Path, string? Id, string? Name, string? Version, string? Author, string? Description, string[] Needs, string? Problem,
    InstalledModOption[] Options, InstalledAchievement[] Achievements)
{
    /// <summary>It came with the game.</summary>
    public bool OfTheGame => Path.StartsWith(Folders.GameMods, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Something of a mod's that the player chooses; the first choice until then.</summary>
internal sealed record InstalledModOption(string Name, string Title, string[] Choices);

/// <summary>One that can be earned with a mod.</summary>
/// <param name="Picture">In its folder; null: none of its own.</param>
internal sealed record InstalledAchievement(string Id, string Title, string Description, int Goal, bool Hidden, string? Picture);

/// <summary>The mods, for every profile: those beside the game and those the player added, in Mods/ of their folder.</summary>
internal static class ModShelf
{
    private const long MostBytes = 512L << 20;
    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web), s_indented = new() { WriteIndented = true };

    public static IReadOnlyList<InstalledMod> All { get; private set; } = [];

    /// <summary>Asks the game, in a process of its own: a mod's code never runs in the launcher.</summary>
    public static void Refresh()
    {
        string list = System.IO.Path.Combine(Folders.Own, $"mods-{Environment.ProcessId}.json");
        var start = new ProcessStartInfo(Folders.Game, ["--data", Folders.Player, "--profile", ProfileStore.Chosen.Folder, "--list-mods", list])
            { UseShellExecute = false, CreateNoWindow = true };
        try
        {
            using Process game = Process.Start(start)!;
            if (!game.WaitForExit(20000))
            {
                game.Kill(true);
                throw new Refusal("The game did not say which mods there are.");
            }
            All = File.Exists(list) ? JsonSerializer.Deserialize<InstalledMod[]>(File.ReadAllText(list), s_json)! : throw new Refusal("The game could not say which mods there are.");
        }
        finally
        {
            File.Delete(list);
        }
    }

    /// <summary>Puts a mod from a .zip in Mods/. An older one of the same name goes to the deleted things.</summary>
    /// <returns>Its folder's name.</returns>
    public static string Install(string file)
    {
        string work = Folders.Free(System.IO.Path.Combine(Folders.Own, "installing"));
        try
        {
            try
            {
                using ZipArchive zip = ZipFile.OpenRead(file);
                if (zip.Entries.Sum(e => e.Length) > MostBytes)
                    throw new Refusal("That mod is larger than 512 MB.");
                zip.ExtractToDirectory(work);   // refuses a path that leads out of it
            }
            catch (Exception e) when (e is InvalidDataException or IOException)
            {
                throw new Refusal($"{System.IO.Path.GetFileName(file)} is not a .zip that can be read.");
            }
            string[] mods = [.. Directory.GetFiles(work, "*.dll", SearchOption.AllDirectories).Where(UsesTheApi)];
            if (mods.Length != 1)
                throw new Refusal(mods.Length == 0 ? "There is no Norforge mod in that file." : "There are several mods in that file: add them one at a time.");
            string name = System.IO.Path.GetFileNameWithoutExtension(mods[0]), to = System.IO.Path.Combine(Folders.Mods, name);
            if (Directory.Exists(System.IO.Path.Combine(Folders.GameMods, name)))
                throw new Refusal($"{name} comes with the game.");
            Directory.CreateDirectory(Folders.Mods);
            if (Directory.Exists(to))
                Folders.Delete(to);
            Directory.Move(System.IO.Path.GetDirectoryName(mods[0])!, to);
            return name;
        }
        finally
        {
            if (Directory.Exists(work))
                Directory.Delete(work, true);
        }
    }

    public static void Remove(string folder)
    {
        InstalledMod mod = Get(folder);
        if (mod.OfTheGame)
            throw new Refusal($"{mod.Name} comes with the game: turn it off instead.");
        Folders.Delete(mod.Path);
    }

    public static void Turn(Profile profile, string folder, bool on)
    {
        folder = Get(folder).Folder;
        Settings settings = profile.Settings;
        settings.ModsOff.RemoveAll(f => string.Equals(f, folder, StringComparison.OrdinalIgnoreCase));
        if (!on)
            settings.ModsOff.Add(folder);
        settings.Save(profile.Folder);
    }

    public static bool IsOn(Profile profile, string folder) => !profile.Settings.ModsOff.Contains(folder, StringComparer.OrdinalIgnoreCase);

    /// <summary>By the mod's own key, in the game: "on" in its settings.</summary>
    public static bool IsSwitchedOff(Profile profile, string folder) =>
        All.FirstOrDefault(m => string.Equals(m.Folder, folder, StringComparison.OrdinalIgnoreCase)) is { Id: not null } mod
        && Settings(profile, mod)["on"] is JsonValue value && value.TryGetValue(out bool on) && !on;

    public static void SwitchOn(Profile profile, string folder)
    {
        if (IsSwitchedOff(profile, folder))
            Keep(profile, Get(folder), "on", true);
    }

    /// <summary>In the mod's own settings, which a profile has in its folder. What else is there stays.</summary>
    public static void Choose(Profile profile, string folder, string option, string value)
    {
        InstalledMod mod = Get(folder);
        if (mod.Options.FirstOrDefault(o => o.Name == option)?.Choices.Contains(value) != true)
            throw new Refusal("That cannot be chosen for this mod.");
        Keep(profile, mod, option, value);
    }

    private static void Keep(Profile profile, InstalledMod mod, string name, JsonNode value)
    {
        JsonObject settings = Settings(profile, mod);
        settings[name] = value;
        string file = SettingsFile(profile, mod);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
        File.WriteAllText(file, settings.ToJsonString(s_indented));
    }

    public static string Chosen(Profile profile, InstalledMod mod, InstalledModOption option) =>
        Settings(profile, mod)[option.Name] is JsonValue value && value.TryGetValue(out string? chosen) && option.Choices.Contains(chosen) ? chosen : option.Choices[0];

    private static string SettingsFile(Profile profile, InstalledMod mod) => System.IO.Path.Combine(profile.Folder, "ModSettings", mod.Id!, "settings.json");

    private static JsonObject Settings(Profile profile, InstalledMod mod)
    {
        try
        {
            return File.Exists(SettingsFile(profile, mod)) && JsonNode.Parse(File.ReadAllText(SettingsFile(profile, mod))) is JsonObject settings ? settings : [];
        }
        catch (JsonException)
        {
            return [];   // the game says so in its log, and keeps the file beside
        }
    }

    private static InstalledMod Get(string folder) =>
        All.FirstOrDefault(m => string.Equals(m.Folder, folder, StringComparison.OrdinalIgnoreCase)) ?? throw new Refusal("That mod is not there any more.");

    // Read as data: nothing of it runs
    private static bool UsesTheApi(string library)
    {
        if (System.IO.Path.GetFileName(library).StartsWith("Norforge.", StringComparison.OrdinalIgnoreCase))
            return false;
        try
        {
            using var file = new PEReader(File.OpenRead(library));
            if (!file.HasMetadata)
                return false;
            MetadataReader reader = file.GetMetadataReader();
            return reader.AssemblyReferences.Any(r => reader.GetString(reader.GetAssemblyReference(r).Name) == "Norforge.Api");
        }
        catch (BadImageFormatException)
        {
            return false;
        }
    }
}
