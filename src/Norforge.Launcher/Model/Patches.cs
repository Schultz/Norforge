using System.IO.Compression;

namespace Norforge.Launcher.Model;

/// <summary>Fans' patches on a profile's game, in an order, each on or off: their files, and the game's data made with those that are on, in the profile's Patch folder.</summary>
internal static class Patches
{
    public sealed record Found(string Name, string Kind, byte[] Data);

    /// <param name="Name">Of its file, so that no two of a profile are the same.</param>
    /// <param name="About">Null: not known, for one that the player put there by hand.</param>
    /// <param name="Over">What it takes from those before it.</param>
    public sealed record Shown(string Name, bool On, PatchInfo? About, PatchClash[] Over);

    private const int Largest = 8 << 20, Most = 24, MostTogether = 16;
    private static readonly Dictionary<string, (DateTime Written, PatchInfo? Info)> s_known = [];

    /// <summary>What those that are on do together; null: the original game is played. The game itself makes its data again after an update that needs it.</summary>
    public static PatchInfo? Of(Profile profile)
    {
        string[] on = [.. PlayerAssets.PatchesOf(profile.Folder).Where(p => p.On).Select(p => p.Name)];
        if (on.Length == 0)
            return null;
        string file = PlayerAssets.PatchedFile(profile.Folder);
        DateTime written = File.GetLastWriteTimeUtc(file);
        if (!s_known.TryGetValue(file, out var known) || known.Written != written)
            s_known[file] = known = (written, GameAssets.Problem(file) == null ? GameAssets.PatchOf(file) : null);
        return known.Info ?? new(string.Join(" + ", on), [], 0, 0, 0, 0, 0);
    }

    public static List<Shown> All(Profile profile)
    {
        PatchLayer[] layers = Of(profile)?.Layers ?? [];
        return [.. PlayerAssets.PatchesOf(profile.Folder).Select(p => p.On && Array.Find(layers, l => l.Alone.Name == p.Name) is { } its
            ? new Shown(p.Name, true, its.Alone, its.Over) : new Shown(p.Name, p.On, p.About, []))];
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

    /// <summary>After those that are there; in the place of one with the same name, which is kept with what was deleted. The saves stay, and are backed up.</summary>
    /// <param name="fresh">On a new profile, with the options of this one.</param>
    public static void Put(Profile profile, Found patch, bool fresh)
    {
        if (!fresh)
            RunningGame.MustNotPlay(profile);
        List<PlayerAssets.PatchEntry> all = fresh ? [] : PlayerAssets.PatchesOf(profile.Folder);
        var its = new PlayerAssets.PatchEntry(patch.Name + patch.Kind, true);
        int old = all.FindIndex(p => p.Name.Equals(patch.Name, StringComparison.OrdinalIgnoreCase));
        string? replaced = old < 0 ? null : FileOf(profile, all[old]);
        if (old >= 0)
            all[old] = its;
        else if (all.Count == MostTogether)
            throw new Refusal($"A profile has {MostTogether} patches at most.");
        else
            all.Add(its);
        GameAssets made = Make(profile, all, patch);
        if (fresh)
        {
            Settings settings = profile.Settings;
            profile = ProfileStore.Make(patch.Name[..Math.Min(patch.Name.Length, 40)]);
            settings.Save(profile.Folder);
            ProfileStore.Choose(profile);
        }
        Backups.Make(profile);
        if (replaced != null)
            Folders.Delete(replaced);
        Directory.CreateDirectory(Path.Combine(profile.Folder, PlayerAssets.PatchFolder));
        File.WriteAllBytes(FileOf(profile, its), patch.Data);
        Keep(profile, all, made);
    }

    public static void Turn(Profile profile, string name, bool on) => Change(profile, name, (all, at) => all[at] = all[at] with { On = on });

    /// <param name="by">-1: before the one above it.</param>
    public static void Move(Profile profile, string name, int by) => Change(profile, name, (all, at) =>
    {
        PlayerAssets.PatchEntry its = all[at];
        all.RemoveAt(at);
        all.Insert(Math.Clamp(at + by, 0, all.Count), its);
    });

    public static void Remove(Profile profile, string name)
    {
        string? file = null;
        Change(profile, name, (all, at) =>
        {
            file = FileOf(profile, all[at]);
            all.RemoveAt(at);
        }, () => Folders.Delete(file!));
        if (PlayerAssets.PatchesOf(profile.Folder).Count == 0)
            Directory.Delete(Path.Combine(profile.Folder, PlayerAssets.PatchFolder), true);   // its data went before, and only the list is left
    }

    private static void Change(Profile profile, string name, Action<List<PlayerAssets.PatchEntry>, int> how, Action? then = null)
    {
        RunningGame.MustNotPlay(profile);
        List<PlayerAssets.PatchEntry> all = PlayerAssets.PatchesOf(profile.Folder);
        int at = all.FindIndex(p => p.Name == name);
        if (at < 0)
            throw new Refusal("That patch is not there any more.");
        // What is known of it stays, for when it is off
        foreach (Shown shown in All(profile))
            all[all.FindIndex(p => p.Name == shown.Name)] = all.Find(p => p.Name == shown.Name)! with { About = shown.About };
        string before = Playing(all);
        how(all, at);
        if (Playing(all) == before)
        {
            then?.Invoke();
            PlayerAssets.SavePatches(profile.Folder, all);
            return;
        }
        GameAssets? made = all.Exists(p => p.On) ? Make(profile, all, null) : null;
        Backups.Make(profile);
        then?.Invoke();
        Keep(profile, all, made);

        static string Playing(List<PlayerAssets.PatchEntry> all) => string.Join('\n', all.Where(p => p.On).Select(p => p.File));
    }

    private static string FileOf(Profile profile, PlayerAssets.PatchEntry patch) => Path.Combine(profile.Folder, PlayerAssets.PatchFolder, patch.File);

    /// <param name="added">The one whose file is not there yet.</param>
    private static GameAssets Make(Profile profile, List<PlayerAssets.PatchEntry> all, Found? added)
    {
        try
        {
            return PatchedGame.Make(GameData.Load(), [.. all.Where(p => p.On).Select(p =>
                new PatchFile(p.Name, added != null && p.File == added.Name + added.Kind ? added.Data : File.ReadAllBytes(FileOf(profile, p))))]);
        }
        catch (InvalidDataException e)
        {
            throw new Refusal(e.Message);
        }
    }

    /// <summary>The list last: if this is stopped, the game sees that the data is of other patches, and makes it again.</summary>
    private static void Keep(Profile profile, List<PlayerAssets.PatchEntry> all, GameAssets? made)
    {
        string file = PlayerAssets.PatchedFile(profile.Folder);
        if (made != null)
            made.Save(file);
        else
            File.Delete(file);
        s_known.Remove(file);
        PatchLayer[] layers = made?.Patch?.Layers ?? [];
        PlayerAssets.SavePatches(profile.Folder, all.Select(p => p.On && Array.Find(layers, l => l.Alone.Name == p.Name) is { } its ? p with { About = its.Alone } : p));
    }
}
