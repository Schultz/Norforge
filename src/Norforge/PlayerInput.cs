using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Norforge;

/// <summary>The keyboard and the first controller, as the player set them (<see cref="Controls"/>).</summary>
internal sealed class PlayerInput(Settings settings)
{
    private const float StickMoves = 0.5f;

    private readonly (Keys Key, Buttons Pad)[] _of =
        [.. Controls.All.Select(c => (Named<Keys>(Controls.Get(settings, c, false)), Named<Buttons>(Controls.Get(settings, c, true))))];
    private KeyboardState _keys, _keysBefore;
    private GamePadState _pad, _padBefore;

    /// <summary>Once for each update.</summary>
    public void Read()
    {
        (_keysBefore, _padBefore) = (_keys, _pad);
        (_keys, _pad) = (Keyboard.GetState(), GamePad.GetState(PlayerIndex.One));
    }

    public bool FastForward => IsDown("FastForward");

    /// <summary>Down now, and not at the update before.</summary>
    public bool Pressed(string control)
    {
        var (key, pad) = _of[Array.FindIndex(Controls.All, c => c.Name == control)];
        return Pressed(key) || pad != Buttons.None && _pad.IsButtonDown(pad) && !_padBefore.IsButtonDown(pad);
    }

    public bool Pressed(Keys key) => key != Keys.None && _keys.IsKeyDown(key) && !_keysBefore.IsKeyDown(key);

    /// <summary>In the SNES's order from bit 0: B Y Select Start Up Down Left Right A X L R. The left stick moves too.</summary>
    public int Snes()
    {
        int buttons = 0;
        for (int i = 0; i < 12; i++)
            if (IsDown(i))
                buttons |= 1 << i;
        Vector2 stick = _pad.ThumbSticks.Left;
        if (stick.Y > StickMoves) buttons |= 0x10;
        if (stick.Y < -StickMoves) buttons |= 0x20;
        if (stick.X < -StickMoves) buttons |= 0x40;
        if (stick.X > StickMoves) buttons |= 0x80;
        return buttons;
    }

    private bool IsDown(string control) => IsDown(Array.FindIndex(Controls.All, c => c.Name == control));

    private bool IsDown(int i)
    {
        var (key, pad) = _of[i];
        return key != Keys.None && _keys.IsKeyDown(key) || pad != Buttons.None && _pad.IsButtonDown(pad);
    }

    private static T Named<T>(string name) where T : struct, Enum => Enum.TryParse(name, out T value) ? value : default;
}
