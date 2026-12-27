using System.Text.Json;

namespace Norforge;

/// <summary>What the player chose, in settings.json of their folder.</summary>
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

    public static Settings Load()
    {
        try
        {
            if (File.Exists(FileName))
                return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FileName), s_json) ?? new();
        }
        catch (JsonException e)
        {
            Console.Error.WriteLine($"{Path.GetFullPath(FileName)} cannot be read: {e.Message}");
        }
        return new();
    }

    public void Save() => File.WriteAllText(FileName, JsonSerializer.Serialize(this, s_json));
}
