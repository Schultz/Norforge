using System.IO.Compression;

namespace Norforge.Launcher.Model;

/// <summary>A fan's patch on a profile's game, one at most: its file, and the game's data made with it, in the profile's Patch folder.</summary>
internal static class Patches
{
    public sealed record Found(string Name, string Kind, byte[] Data);

    private const int Largest = 8 << 20, Most = 24;
    private static readonly Dictionary<string, (DateTime Written, PatchInfo? Info)> s_known = [];

    /// <summary>What it does; null: the profile has none. The game itself makes its data again after an update that needs it.</summary>
    public static PatchInfo? Of(Profile profile)
    {
        if (PlayerAssets.PatchOf(profile.Folder) is not { } patch)
            return null;
        string file = PlayerAssets.PatchedFile(profile.Folder);
        DateTime written = File.GetLastWriteTimeUtc(file);
        if (!s_known.TryGetValue(file, out var known) || known.Written != written)
            s_known[file] = known = (written, GameAssets.Problem(file) == null ? GameAssets.PatchOf(file) : null);
        return known.Info ?? new(Path.GetFileNameWithoutExtension(patch), [], 0, 0, 0, 0, 0);
    }

    /// <summary>The patches in a file: itself, or those in a .zip. None: it is something else.</summary>
    public static List<Found> In(string name, byte[] data)
    {
        if (RomPatch.Is(data))
            return data.Length <= Largest ? [New(name, data)] : throw new Refusal("That patch is too large for a Super Metroid one.");
        var found = new List<Found>();
        if (!Path.GetExtension(name).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            return found;
        try
        {
            using var zip = new ZipArchive(new MemoryStream(data));
            foreach (ZipArchiveEntry entry in zip.Entries.Where(e => IsPatchName(e.Name) && e.Length <= Largest).Take(Most))
            {
                byte[] patch = new byte[entry.Length];   // never more than it said
                using (Stream from = entry.Open())
                    from.ReadExactly(patch);
                if (RomPatch.Is(patch))
                    found.Add(New(entry.Name, patch));
            }
        }
        catch (Exception e) when (e is InvalidDataException or EndOfStreamException)
        {
            throw new Refusal("That .zip is damaged. Download it again.");
        }
        // The same name twice, as an .ips and a .bps or in two folders: told apart
        for (int i = 0; i < found.Count; i++)
            if (found.FindIndex(f => f.Name == found[i].Name) < i)
                found[i] = found[i] with { Name = $"{found[i].Name} ({i + 1})" };
        return found;
    }

    public static bool IsPatchName(string name) => RomPatch.Kinds.Contains(Path.GetExtension(name).ToLowerInvariant());

    private static Found New(string name, byte[] data)
    {
        string shown = string.Concat(Path.GetFileNameWithoutExtension(name).Replace('_', ' ').Split(Path.GetInvalidFileNameChars())).Trim(' ', '.');
        return new(shown.Length == 0 ? "Patch" : shown.Length > 80 ? shown[..80].TrimEnd(' ', '.') : shown, data[0] switch { (byte)'U' => ".ups", (byte)'B' => ".bps", _ => ".ips" }, data);
    }

    /// <summary>In the place of the one that was there, which is kept with what was deleted. The saves stay, and are backed up.</summary>
    /// <param name="fresh">On a new profile, with the options of this one.</param>
    public static void Put(Profile profile, Found patch, bool fresh)
    {
        if (!fresh)
            RunningGame.MustNotPlay(profile);
        GameAssets made;
        try
        {
            made = PatchedGame.Make(GameData.Load(), patch.Data, patch.Name);
        }
        catch (InvalidDataException e)
        {
            throw new Refusal(e.Message);
        }
        if (fresh)
        {
            Settings settings = profile.Settings;
            profile = ProfileStore.Make(patch.Name[..Math.Min(patch.Name.Length, 40)]);
            settings.Save(profile.Folder);
            ProfileStore.Choose(profile);
        }
        string folder = Path.Combine(profile.Folder, PlayerAssets.PatchFolder), making = folder + ".new";
        if (Directory.Exists(making))
            Directory.Delete(making, true);   // left by one that was stopped
        Directory.CreateDirectory(making);
        File.WriteAllBytes(Path.Combine(making, patch.Name + patch.Kind), patch.Data);
        made.Save(Path.Combine(making, GameAssets.FileName));
        Backups.Make(profile);
        if (Directory.Exists(folder))
            Folders.Delete(folder);
        Directory.Move(making, folder);
    }

    public static void Remove(Profile profile)
    {
        RunningGame.MustNotPlay(profile);
        if (PlayerAssets.PatchOf(profile.Folder) == null)
            throw new Refusal("There is no patch on this profile.");
        Backups.Make(profile);
        Folders.Delete(Path.Combine(profile.Folder, PlayerAssets.PatchFolder));
    }
}
