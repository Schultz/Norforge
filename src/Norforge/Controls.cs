namespace Norforge;

/// <summary>Something a key or a controller's button does. The names are MonoGame's (Keys, Buttons); empty: none.</summary>
internal sealed record Control(string Name, string Key, string Pad);

/// <summary>What can be chosen, and what it is when the player chose nothing. The launcher is built with this file too.</summary>
internal static class Controls
{
    /// <summary>The first twelve in the SNES's order, from bit 0.</summary>
    public static readonly Control[] All =
    [
        new("B", "Z", "A"), new("Y", "A", "X"), new("Select", "RightShift", "Back"), new("Start", "Enter", "Start"),
        new("Up", "Up", "DPadUp"), new("Down", "Down", "DPadDown"), new("Left", "Left", "DPadLeft"), new("Right", "Right", "DPadRight"),
        new("A", "X", "B"), new("X", "S", "Y"), new("L", "C", "LeftShoulder"), new("R", "V", "RightShoulder"),
        new("FastForward", "Tab", ""), new("Widescreen", "F4", ""), new("Hd", "F5", ""), new("FullScreen", "F11", ""), new("Achievements", "F6", ""),
        new("Screenshot", "F12", ""), new("Report", "F8", ""),
    ];

    /// <summary>The keys that MonoGame sees on every system, but those that belong to the system.</summary>
    private static readonly HashSet<string> s_keys =
    [
        "", "Back", "Tab", "Enter", "Space", "Delete", "Insert", "Home", "End", "PageUp", "PageDown", "Up", "Down", "Left", "Right", "CapsLock",
        "LeftShift", "RightShift", "LeftControl", "RightControl", "LeftAlt", "RightAlt", "Pause", "Scroll", "NumLock", "Apps",
        "OemQuotes", "OemComma", "OemMinus", "OemPeriod", "OemQuestion", "OemSemicolon", "OemPlus", "OemOpenBrackets", "OemPipe", "OemCloseBrackets", "OemTilde", "OemBackslash",
        "Divide", "Multiply", "Subtract", "Add", "Decimal",
        .. Enumerable.Range('A', 26).Select(c => ((char)c).ToString()), .. Enumerable.Range(0, 10).SelectMany(i => (string[])[$"D{i}", $"NumPad{i}"]), .. Enumerable.Range(1, 24).Select(i => $"F{i}"),
    ];
    private static readonly HashSet<string> s_pad =
        ["", "A", "B", "X", "Y", "LeftShoulder", "RightShoulder", "LeftTrigger", "RightTrigger", "Back", "Start", "LeftStick", "RightStick", "DPadUp", "DPadDown", "DPadLeft", "DPadRight", "BigButton"];

    public static bool CanBe(string value, bool pad) => (pad ? s_pad : s_keys).Contains(value);

    public static string Get(Settings settings, Control control, bool pad) =>
        (pad ? settings.Pad : settings.Keys).GetValueOrDefault(control.Name) is { } chosen && CanBe(chosen, pad) ? chosen : pad ? control.Pad : control.Key;

    /// <summary>What had it before gets this one's in exchange: nothing is done twice by one key, nor loses its own unseen.</summary>
    public static void Set(Settings settings, Control control, bool pad, string value)
    {
        string before = Get(settings, control, pad);
        if (value.Length > 0)
            foreach (Control other in All)
                if (other != control && Get(settings, other, pad) == value)
                    Keep(settings, other, pad, before);
        Keep(settings, control, pad, value);
    }

    // Only what is not as it comes: the rest follows a later Norforge
    private static void Keep(Settings settings, Control control, bool pad, string value)
    {
        Dictionary<string, string> chosen = pad ? settings.Pad : settings.Keys;
        if (value == (pad ? control.Pad : control.Key))
            chosen.Remove(control.Name);
        else
            chosen[control.Name] = value;
    }
}
