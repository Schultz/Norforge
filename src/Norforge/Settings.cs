using System.Text.Json;

namespace Norforge;

/// <summary>What the player chose, in settings.json of their folder: also changed by the launcher, which is built with this file.</summary>
internal sealed class Settings
{
    private const string FileName = "settings.json";
    private static readonly JsonSerializerOptions s_json = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    /// <summary>The picture as wide as the window, up to 21:9; else the console's.</summary>
    public bool Widescreen { get; set; } = true;
    /// <summary>In widescreen, enemies move and shots go on as far as is seen; else only near the console's own screen.</summary>
    public bool WideGame { get; set; } = true;

    /// <summary>Four times as many pixels, with smooth edges.</summary>
    public bool Hd { get; set; } = true;

    public bool Fullscreen { get; set; }
    /// <summary>0 to 100.</summary>
    public int Volume { get; set; } = 100;
    /// <summary>The mods not to run, by the names of their folders.</summary>
    public List<string> ModsOff { get; set; } = [];

    /// <summary>Norforge's own.</summary>
    public bool Achievements { get; set; } = true;
    /// <summary>When the player is signed in there.</summary>
    public bool RetroAchievements { get; set; } = true;

    /// <summary>The keys and controller buttons that are not as they come: see <see cref="Controls"/>.</summary>
    public Dictionary<string, string> Keys { get; set; } = [];
    public Dictionary<string, string> Pad { get; set; } = [];

    /// <param name="folder">The current one, for the game.</param>
    public static Settings Load(string folder = "")
    {
        string file = Path.Combine(folder, FileName);
        try
        {
            if (File.Exists(file))
            {
                Settings read = JsonSerializer.Deserialize<Settings>(File.ReadAllText(file), s_json) ?? new();
                read.ModsOff ??= [];
                read.Keys ??= [];
                read.Pad ??= [];
                read.Volume = Math.Clamp(read.Volume, 0, 100);
                return read;
            }
        }
        catch (Exception e) when (e is JsonException or IOException)
        {
            Console.Error.WriteLine($"{Path.GetFullPath(file)} cannot be read: {e.Message}");
        }
        return new();
    }

    public void Save(string folder = "") => File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(this, s_json));
}
