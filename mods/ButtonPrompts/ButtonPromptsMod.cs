using Norforge.Api;

/// <summary>Where the game shows a button of the SNES's, the one of the player's own controller, as they set it in the launcher.</summary>
public sealed class ButtonPromptsMod : Mod
{
    private const string Style = "style", Xbox = "Xbox", PlayStation = "PlayStation";

    private readonly Dictionary<(string Style, PadButton Button), Picture> _icons = [];
    private string _style = Xbox;

    public override string Id => "ButtonPrompts";
    public override string Name => "Button prompts";
    public override Version Version => new(1, 0, 0);
    public override string Author => "Norforge";
    public override string Description => "Messages, the pause screen and the button settings show your controller's buttons, not the SNES's. F3 changes between Xbox and PlayStation.";
    public override ModOption[] Options => [new(Style, "Icons", Xbox, PlayStation)];

    public override void Load(ModContext ctx)
    {
        _style = ctx.Choice(Style);
        foreach (string style in (string[])[Xbox, PlayStation])
            foreach (PadButton button in Enum.GetValues<PadButton>())
                if (Path.Combine(ctx.Folder, "icons", style, button + ".png") is var file && File.Exists(file))
                    _icons[(style, button)] = Picture.FromFile(file);

        // One with no button on the controller stays as the game shows it
        foreach (Buttons button in Enum.GetValues<Buttons>())
            if (_icons.ContainsKey((_style, Game.Prompts.PadOf(button))))
                Game.Prompts.Hidden |= button;

        ctx.AddKey("F3", "Xbox or PlayStation buttons", () => ctx.Settings.Set(Style, _style = _style == Xbox ? PlayStation : Xbox));
        Game.Events.Drawing.Subscribe(Draw);
    }

    private void Draw(ScreenPictures screen)
    {
        foreach (ButtonPrompt prompt in Game.Prompts.Shown)
        {
            if (!_icons.TryGetValue((_style, prompt.Pad), out Picture? icon))
                continue;
            // The game's letters are small: a little larger than they are. All icons are squares, the wide ones too
            float size = prompt.Height < 12 ? prompt.Height + 5 : prompt.Height + 1;
            // In the page that sets the buttons: one under the other, though L and R are wider there
            float middle = prompt.X + (prompt.Height >= 16 ? prompt.Height : prompt.Width) / 2;
            screen.Draw(icon, middle - size / 2, prompt.Y + (prompt.Height - size) / 2, size, size, prompt.Opacity);
        }
    }
}
