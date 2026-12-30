namespace Norforge.Launcher.Model;

/// <summary>
/// The picture in one choice, by what costs time to draw: Fast, Balanced (the lights), Beautiful (the lights and HD). It is not kept:
/// it is told from the settings, so one changed by hand makes it the player's own by itself. Widescreen is a taste, and costs little: not of it.
/// </summary>
internal static class PictureQuality
{
    private const string Lights = "DynamicLights";
    private static readonly (string Name, bool Lights, bool Hd)[] s_all = [("fast", false, false), ("balanced", true, false), ("beautiful", true, true)];

    /// <summary>Null: none of them.</summary>
    public static string? Of(Profile profile)
    {
        bool hd = profile.Settings.Hd, lights = ModShelf.IsOn(profile, Lights) && !ModShelf.IsSwitchedOff(profile, Lights);
        return Array.Find(s_all, q => q.Lights == lights && q.Hd == hd).Name;
    }

    public static void Choose(Profile profile, string? name)
    {
        var chosen = Array.Find(s_all, q => q.Name == name);
        if (chosen.Name == null)
            throw new Refusal($"There is no picture quality '{name}'.");
        ModShelf.Turn(profile, Lights, chosen.Lights);
        if (chosen.Lights)
            ModShelf.SwitchOn(profile, Lights);   // they may have been put out with the key, in the game
        Settings settings = profile.Settings;
        settings.Hd = chosen.Hd;
        settings.Save(profile.Folder);
    }
}
