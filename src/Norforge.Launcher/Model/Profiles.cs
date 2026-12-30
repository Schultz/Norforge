using System.Text.Json;
using Norforge.Achievements;

namespace Norforge.Launcher.Model;

/// <summary>One way to play: its own saves, options, and mods turned on. A folder that the game is given (--profile).</summary>
internal sealed class Profile
{
    public required string Id { get; init; }
    public string Name { get; set; } = "";
    public DateTime? LastPlayed { get; set; }
    public long SecondsPlayed { get; set; }

    public string Folder => Path.Combine(Folders.Profiles, Id);
    public string SaveFile => Path.Combine(Folder, "saves", "sm.srm");
    public Settings Settings => Settings.Load(Folder);
}

/// <summary>The profiles, in Profiles/ of the player's folder, and which one is chosen.</summary>
internal static class ProfileStore
{
    private sealed record Kept(string Name, DateTime? LastPlayed, long SecondsPlayed);
    private sealed record State(string? Chosen);

    private static readonly JsonSerializerOptions s_json = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private static readonly List<Profile> s_all = [];

    public static IReadOnlyList<Profile> All => s_all;
    public static Profile Chosen { get; private set; } = null!;

    private static string StateFile => Path.Combine(Folders.Own, "launcher.json");

    public static void Load()
    {
        s_all.Clear();
        foreach (string folder in Directory.GetDirectories(Folders.Profiles))
        {
            Kept? kept = Read<Kept>(Path.Combine(folder, "profile.json"));
            string id = Path.GetFileName(folder);
            s_all.Add(new Profile { Id = id, Name = kept?.Name ?? id, LastPlayed = kept?.LastPlayed, SecondsPlayed = kept?.SecondsPlayed ?? 0 });
        }
        if (s_all.Count == 0)
            First();
        s_all.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
        string? chosen = Read<State>(StateFile)?.Chosen;
        Chosen = s_all.Find(p => p.Id == chosen) ?? s_all[0];
    }

    // What was played before there were profiles goes on in the first one. Copied: the game started alone still has its own
    private static void First()
    {
        Profile first = Make("My game");
        foreach (string name in (string[])["saves", "ModSettings"])
            if (Directory.Exists(Path.Combine(Folders.Player, name)))
                Folders.Copy(Path.Combine(Folders.Player, name), Path.Combine(first.Folder, name));
        foreach (string name in (string[])["settings.json", AchievementBook.FileName])
            if (File.Exists(Path.Combine(Folders.Player, name)))
                File.Copy(Path.Combine(Folders.Player, name), Path.Combine(first.Folder, name));
    }

    public static Profile Get(string? id) => s_all.Find(p => p.Id == id) ?? throw new Refusal("That profile is not there any more.");

    public static void Choose(Profile profile)
    {
        Chosen = profile;
        File.WriteAllText(StateFile, JsonSerializer.Serialize(new State(profile.Id), s_json));
    }

    public static Profile Make(string name)
    {
        name = Named(name);
        string id = string.Concat(name.Where(c => char.IsAsciiLetterOrDigit(c) || c is ' ' or '-' or '_')).Trim();
        if (id.Length == 0)
            id = "Profile";
        var profile = new Profile { Id = Path.GetFileName(Folders.Free(Path.Combine(Folders.Profiles, id))), Name = name };
        Directory.CreateDirectory(Path.Combine(profile.Folder, "saves"));
        Save(profile);
        s_all.Add(profile);
        return profile;
    }

    public static Profile Duplicate(Profile from)
    {
        Profile copy = Make($"{from.Name} copy"[..Math.Min(from.Name.Length + 5, 40)]);
        foreach (string part in (string[])["saves", "ModSettings", PlayerAssets.PatchFolder])
            if (Directory.Exists(Path.Combine(from.Folder, part)))
                Folders.Copy(Path.Combine(from.Folder, part), Path.Combine(copy.Folder, part));
        if (File.Exists(Path.Combine(from.Folder, AchievementBook.FileName)))
            File.Copy(Path.Combine(from.Folder, AchievementBook.FileName), Path.Combine(copy.Folder, AchievementBook.FileName));
        from.Settings.Save(copy.Folder);
        return copy;
    }

    public static void Rename(Profile profile, string name)
    {
        profile.Name = Named(name);
        Save(profile);
    }

    public static void Delete(Profile profile)
    {
        if (s_all.Count == 1)
            throw new Refusal("This is the only profile: make another one first.");
        Folders.Delete(profile.Folder);
        s_all.Remove(profile);
        if (Chosen == profile)
            Choose(s_all[0]);
    }

    public static void Save(Profile profile) => File.WriteAllText(Path.Combine(profile.Folder, "profile.json"),
        JsonSerializer.Serialize(new Kept(profile.Name, profile.LastPlayed, profile.SecondsPlayed), s_json));

    private static string Named(string? name) =>
        name?.Trim() is { Length: > 0 and <= 40 } good ? good : throw new Refusal("A profile's name has 1 to 40 letters.");

    private static T? Read<T>(string file) where T : class
    {
        try
        {
            return File.Exists(file) ? JsonSerializer.Deserialize<T>(File.ReadAllText(file), s_json) : null;
        }
        catch (Exception e) when (e is JsonException or IOException)
        {
            return null;
        }
    }
}
