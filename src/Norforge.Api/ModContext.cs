using System.Text.Json;
using System.Text.Json.Nodes;
using Norforge.Api.Loading;

namespace Norforge.Api;

/// <summary>What the game gives a mod for itself: its folder, a log, settings, keys.</summary>
public sealed class ModContext
{
    private readonly Mod _mod;
    internal readonly List<ModKey> Keys = [];
    internal readonly ModAchievement[] Achievements;

    /// <summary>Null: the player turned achievements off, or there is no game.</summary>
    internal static IAchievementKeeper? Keeper { get; set; }

    internal ModContext(Mod mod, string folder, string dataFolder)
    {
        _mod = mod;
        Folder = folder;
        Achievements = mod.Achievements;
        Settings = new ModSettings(Path.Combine(dataFolder, mod.Id, "settings.json"), LogWarning);
    }

    /// <summary>The mod's own folder, with its library and what came with it.</summary>
    public string Folder { get; }

    /// <summary>Kept between plays, in the player's folder.</summary>
    public ModSettings Settings { get; }

    /// <summary>Which of a <see cref="Mod.Options"/>' choices the player made.</summary>
    public string Choice(string option)
    {
        ModOption of = _mod.Options.FirstOrDefault(o => o.Name == option) ?? throw new ArgumentException($"The mod has no option {option}", nameof(option));
        string chosen = Settings.Get(option, of.Choices[0]);
        return of.Choices.Contains(chosen) ? chosen : of.Choices[0];
    }

    /// <summary>One of <see cref="Mod.Achievements"/> is earned: the player is told, once ever. Calling it again does nothing.</summary>
    public void Earn(string achievement) => Keeper?.Reach(_mod, Of(achievement), Of(achievement).Goal);

    /// <summary>How far the player is with one that has a <see cref="ModAchievement.Goal"/>: earned when it is reached. The most is kept.</summary>
    public void SetProgress(string achievement, int count) => Keeper?.Reach(_mod, Of(achievement), count);

    /// <summary>The most that was reached in this profile; 0 while the player has achievements turned off.</summary>
    public int Progress(string achievement) => Keeper?.Best(_mod, Of(achievement)) ?? 0;
    public bool HasEarned(string achievement) => Keeper?.HasEarned(_mod, Of(achievement)) ?? false;

    private ModAchievement Of(string achievement) =>
        Achievements.FirstOrDefault(a => a.Id == achievement) ?? throw new ArgumentException($"The mod has no achievement {achievement}", nameof(achievement));

    /// <summary>Writes a line in mods.log, under the mod's id.</summary>
    public void Log(string message) => ModLog.Write(_mod.Id, message);
    public void LogWarning(string message) => ModLog.Write(_mod.Id, $"warning: {message}");
    public void LogError(string message, Exception? exception = null) =>
        ModLog.Write(_mod.Id, $"error: {message}{(exception == null ? "" : $"\n{exception}")}");

    /// <summary>
    /// A key of the keyboard that does something of the mod's. <paramref name="key"/> is its name in MonoGame ("F2", "L",
    /// "D1" for 1). The game's own (F11, Tab, Enter, the arrows...) still do what they do.
    /// </summary>
    public void AddKey(string key, string description, Action pressed) => Keys.Add(new ModKey(_mod, key, description, pressed));
}

internal sealed record ModKey(Mod Mod, string Key, string Description, Action Pressed);

/// <summary>
/// Named values in a JSON file that the player can edit. Asking for one that is not there writes its default in the file,
/// so the file lists all there is to set.
/// </summary>
public sealed class ModSettings
{
    private static readonly JsonSerializerOptions s_options = new() { WriteIndented = true, IncludeFields = true };
    private readonly string _file;
    private readonly JsonObject _values = [];

    internal ModSettings(string file, Action<string> warn)
    {
        _file = file;
        if (!File.Exists(file))
            return;
        try
        {
            _values = JsonNode.Parse(File.ReadAllText(file)) as JsonObject ?? throw new JsonException("not an object");
        }
        catch (JsonException e)
        {
            // The player's own typing: kept beside, not lost
            File.Copy(file, file + ".wrong", true);
            warn($"{file} cannot be read ({e.Message}): the defaults are used, and the file is kept as {Path.GetFileName(file)}.wrong");
        }
    }

    /// <summary>The value, or <paramref name="value"/> where there is none or not one of this kind.</summary>
    public T Get<T>(string name, T value)
    {
        if (_values[name] is { } node)
        {
            try
            {
                if (node.Deserialize<T>(s_options) is { } found)
                    return found;
            }
            catch (JsonException) { }
            return value;
        }
        Set(name, value);
        return value;
    }

    public void Set<T>(string name, T value)
    {
        _values[name] = JsonSerializer.SerializeToNode(value, s_options);
        Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        File.WriteAllText(_file, _values.ToJsonString(s_options));
    }
}
