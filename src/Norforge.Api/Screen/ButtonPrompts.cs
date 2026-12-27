using Norforge.Snes;
using Norforge.SuperMetroid;

namespace Norforge.Api;

/// <summary>A button of the player's controller, by its name on an Xbox one: A is the lowest of the four, B the one at the right.</summary>
public enum PadButton
{
    None, A, B, X, Y, LeftShoulder, RightShoulder, LeftTrigger, RightTrigger, Back, Start, LeftStick, RightStick,
    DPadUp, DPadDown, DPadLeft, DPadRight, BigButton,
}

/// <summary>A place where the game shows a button, in the screen's pixels.</summary>
/// <param name="Button">The console's, that the game means.</param>
/// <param name="Opacity">Less than 1 while the screen fades.</param>
public readonly record struct ButtonPrompt(Buttons Button, float X, float Y, float Width, float Height, float Opacity)
{
    /// <summary>What the player presses for it, as they set it in the launcher.</summary>
    public PadButton Pad => Game.Prompts.PadOf(Button);
}

/// <summary>
/// Where the game shows the player a button: when an item is found, in the pause screen, and in the page that sets the buttons.
/// </summary>
public sealed unsafe class ButtonPrompts
{
    private const ushort MessageBlank = 0x284e, PageBlank = 0xf;
    private const int MessageMap = 0x59a0, MessageY = 134;   // where the game puts a message in the picture chip's memory
    private const int StartTile = 0x96;

    private readonly List<ButtonPrompt> _shown = [];
    private readonly List<(int At, ushort Was)> _changed = [];
    internal readonly Dictionary<Buttons, PadButton> Pads = [];

    internal ButtonPrompts() { }

    /// <summary>In the picture of this frame.</summary>
    public IReadOnlyList<ButtonPrompt> Shown => _shown;

    /// <summary>Those that the game leaves out of its picture, for a mod to draw them in its own way. The game itself is not changed.</summary>
    public Buttons Hidden { get; set; }

    public PadButton PadOf(Buttons button) => Pads.GetValueOrDefault(button);

    /// <summary>Looks for them in what is about to be drawn, and takes those of <see cref="Hidden"/> out of it.</summary>
    internal void BeforePicture(Ppu ppu)
    {
        _shown.Clear();
        if (ppu.ForcedBlank || ppu.Brightness == 0)
            return;
        float opacity = ppu.Brightness / 15f;
        if (Ram.message_box_index != 0)
            Message(ppu, opacity);
        else if (Ram.game_state is >= 14 and <= 16)
            PauseScreen(ppu, opacity);
        else if (Ram.game_state == 2)
            ButtonsPage(ppu, opacity);
    }

    /// <summary>All as it was: the game never sees the difference.</summary>
    internal void AfterPicture(Ppu ppu)
    {
        for (int i = _changed.Count - 1; i >= 0; i--)
            ppu.Vram[_changed[i].At] = _changed[i].Was;
        _changed.Clear();
        // Where the 256 columns are in a wider picture is only known once it is made
        for (int i = 0; i < _shown.Count; i++)
            _shown[i] = _shown[i] with { X = _shown[i].X + View.Origin };
    }

    private void Message(Ppu ppu, float opacity)
    {
        (int Column, Buttons Button) at = Ram.message_box_index switch
        {
            2 or 3 or 19 => (21, OfAction(Ram.button_config_shoot_x)),   // missiles, super missiles, bombs
            4 or 5 => (22, OfAction(Ram.button_config_shoot_x)),   // power bombs, grapple beam
            6 => (22, OfAction(Ram.button_config_run_b)),   // X-ray
            13 => (16, OfAction(Ram.button_config_run_b)),   // speed booster
            _ => (0, Buttons.None),
        };
        // The box opens from its middle: not before the line is in it
        bool open = 124 + (Ram.message_box_animation_y_radius >> 8) > MessageY + 8 && (short)Ram.message_box_animation_y_radius > 0;
        if (at.Button != Buttons.None && open && Add(ppu, at.Button, at.Column * 8, MessageY, 8, 8, opacity))
            Change(ppu, MessageMap + 4 * 32 + at.Column, MessageBlank);
    }

    private void PauseScreen(Ppu ppu, float opacity)
    {
        int map = (Ram.reg_BG2SC & 0xfc) << 8, tiles = (Ram.reg_BG12NBA >> 4) << 12;
        if ((ppu.Vram[map + 25 * 32 + 17 & 0x7fff] & 0x3ff) != StartTile)
            return;
        // L and R are plates, that what is drawn covers; START is on a plain ground, that takes its place
        Add(ppu, Buttons.L, 11, 203, 25, 9, opacity);
        Add(ppu, Buttons.R, 220, 203, 25, 9, opacity);
        if (!Add(ppu, Buttons.Start, 129, 200, 30, 14, opacity))
            return;
        int ground = Pixel(ppu, tiles + StartTile * 16, 0, 1);
        foreach (int tile in (ReadOnlySpan<int>)[0x96, 0x97, 0xa5, 0xa6, 0xa7, 0xa8])
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    if ((tile < 0xa0 ? y > 0 : y < 7) && (tile != 0xa5 || x > 0) && (tile != 0xa8 || x < 7))
                        SetPixel(ppu, tiles + tile * 16, x, y, ground);
    }

    private void ButtonsPage(Ppu ppu, float opacity)
    {
        const int Actions = 7;
        ReadOnlySpan<Buttons> choices = [Buttons.X, Buttons.A, Buttons.B, Buttons.Select, Buttons.Y, Buttons.L, Buttons.R];
        int map = (Ram.reg_BG1SC & 0xfc) << 8;
        for (int action = 0; action < Actions; action++)
        {
            int cell = Rtl.RomWord(0x82, 0xf639 + action * 2) / 2, top = cell / 32 * 8 - 1 - (short)Ram.reg_BG1VOFS;
            for (int i = 0; i < choices.Length; i++)
            {
                // Three tiles by two; the round ones leave the last empty
                int block = Rtl.RomWord(0x82, 0xf647 + i * 2);
                bool there = true;
                for (int t = 0; t < 6 && there; t++)
                    there = (ppu.Vram[map + cell + t % 3 + t / 3 * 32 & 0x7fff] & 0xc3ff) == (Rtl.RomWord(0x82, block + t * 2) & 0xc3ff);
                if (!there)
                    continue;
                if (top is > -16 and < Ppu.Height && Add(ppu, choices[i], cell % 32 * 8, top, choices[i] is Buttons.Select or Buttons.L or Buttons.R ? 24 : 16, 16, opacity))
                    for (int t = 0; t < 6; t++)
                        Change(ppu, map + cell + t % 3 + t / 3 * 32 & 0x7fff, PageBlank);
                break;
            }
        }
    }

    /// <summary>True: it is to be left out.</summary>
    private bool Add(Ppu ppu, Buttons button, int x, int y, int width, int height, float opacity)
    {
        _shown.Add(new(button, x, y, width, height, opacity));
        return (Hidden & button) != 0;
    }

    /// <summary>The button that the game has for an action: its bits are from the other end.</summary>
    private static Buttons OfAction(int bits)
    {
        for (int i = 0; i < 12; i++)
            if ((bits & 0x8000 >> i) != 0)
                return (Buttons)(1 << i);
        return Buttons.None;
    }

    private void Change(Ppu ppu, int at, ushort value)
    {
        _changed.Add((at, ppu.Vram[at]));
        ppu.Vram[at] = value;
    }

    // Of a tile of 16 colors: four words apart hold two bits each
    private static int Pixel(Ppu ppu, int tile, int x, int y)
    {
        int low = ppu.Vram[tile + y & 0x7fff], high = ppu.Vram[tile + 8 + y & 0x7fff], bit = 7 - x;
        return low >> bit & 1 | (low >> bit + 8 & 1) << 1 | (high >> bit & 1) << 2 | (high >> bit + 8 & 1) << 3;
    }

    private void SetPixel(Ppu ppu, int tile, int x, int y, int color)
    {
        int bit = 7 - x, mask = ~(0x101 << bit);
        int low = tile + y & 0x7fff, high = tile + 8 + y & 0x7fff;
        Change(ppu, low, (ushort)(ppu.Vram[low] & mask | (color & 1) << bit | (color >> 1 & 1) << bit + 8));
        Change(ppu, high, (ushort)(ppu.Vram[high] & mask | (color >> 2 & 1) << bit | (color >> 3 & 1) << bit + 8));
    }
}
