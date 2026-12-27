using System.Diagnostics;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace Norforge.Launcher.Model;

/// <param name="Folder">Its name: what a profile's options turn off.</param>
/// <param name="Problem">Why it cannot run; null: it can.</param>
internal sealed record InstalledMod(string Folder, string Path, string? Id, string? Name, string? Version, string? Author, string? Description, string[] Needs, string? Problem)
{
    /// <summary>It came with the game.</summary>
    public bool OfTheGame => Path.StartsWith(Folders.GameMods, StringComparison.OrdinalIgnoreCase);
}

/// <summary>The mods, for every profile: those beside the game and those the player added, in Mods/ of their folder.</summary>
internal static class ModShelf
{
    private const long MostBytes = 512L << 20;
    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web);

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
