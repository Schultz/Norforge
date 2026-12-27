using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Norforge.Api.Loading;
using Norforge.Snes;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>
/// The window. Each update runs one frame of the game on the <see cref="SnesConsole"/>, whose <see cref="Ppu"/> draws it.
/// </summary>
public sealed class NorforgeGame : Game
{
    private const int SamplesPerFrame = 735;   // 44100 Hz at 60 frames a second

    private readonly GraphicsDeviceManager _graphics;
    private readonly string? _shot;
    private readonly int _shotFrames;
    private readonly byte[] _pixels = new byte[View.MaxWidth * Ppu.Height * 4];
    private readonly Settings _settings = Settings.Load();
    private readonly byte[] _sound = new byte[SamplesPerFrame * 4];

    private SpriteBatch _batch = null!;
    private PictureLayers? _picture;   // made with the game, and again for another width or HD
    private int _pictureWidth;
    private bool _pictureHd;
    private DynamicSoundEffectInstance? _speaker;
    private KeyboardState _keysBefore;
    private readonly string? _rom;
    private readonly string _data;
    private readonly string[] _modFolders;
    private SnesConsole? _console;   // null: no data yet

    /// <summary>The picture asked for (--shot) could not be made.</summary>
    public bool Failed { get; private set; }

    public NorforgeGame(string data, string? rom, string[] modFolders, (int Width, int Height)? size, string? shot, int shotFrames)
    {
        _rom = rom;
        _data = data;
        _modFolders = modFolders;
        _shot = shot;
        _shotFrames = shotFrames;
        var (width, height) = size ?? (_settings.Widescreen ? 398 * 4 : 256 * 4, Ppu.Height * 4);
        _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = width, PreferredBackBufferHeight = height };
        if (_settings.Fullscreen && shot == null)
        {
            // Of the desktop: the screen keeps its own size
            _graphics.HardwareModeSwitch = false;
            _graphics.IsFullScreen = true;
        }
        View.WidensGame = _settings.WideGame;
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1 / 60.0);
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        Window.FileDrop += (_, e) =>
        {
            if (_console == null && e.Files.Length > 0)
                Start(e.Files[0]);
        };
    }

    protected override void LoadContent()
    {
        _batch = new SpriteBatch(GraphicsDevice);
        Start(_rom);
        if (_shot != null)
            TakeShot(_shot);
    }

    /// <param name="rom">Only needed when the game's data was not made yet.</param>
    private void Start(string? rom)
    {
        if (PlayerAssets.Get(_data, rom, out string problem) is not { } assets)
        {
            Console.Error.WriteLine(problem);
            Window.Title = $"Norforge: {problem}";
            return;
        }
        // The mods beside the program, and the player's own: before the game starts, so that they can change its data
        Api.Assets.Current = assets;
        if (_modFolders.Length > 0)
            ModLoader.LoadAll(_modFolders, Environment.CurrentDirectory, _settings.ModsOff);
        _console = new SnesConsole(assets, Path.Combine("saves", "sm.srm"));
        ChoosePicture(_console, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
        Window.Title = "Norforge";
        if (_shot != null)
            return;
        try
        {
            _speaker = new DynamicSoundEffectInstance(44100, AudioChannels.Stereo);
            _speaker.Volume = _settings.Volume / 100f;
            _speaker.Play();
        }
        catch (NoAudioHardwareException e)
        {
            Console.Error.WriteLine($"No sound: {e.Message}");
        }
    }

    protected override void Update(GameTime gameTime)
    {
        var keys = Keyboard.GetState();
        if (Pressed(keys, Keys.F11))
            _graphics.ToggleFullScreen();
        if (Pressed(keys, Keys.F4) || Pressed(keys, Keys.F5))
        {
            _settings.Widescreen ^= Pressed(keys, Keys.F4);
            _settings.Hd ^= Pressed(keys, Keys.F5);
            _settings.Save();
        }
        foreach (Api.ModKey key in ModLoader.Keys)
            if (IsActive && Enum.TryParse(key.Key, true, out Keys pressed) && Pressed(keys, pressed))
                Safely(key);
        if (_console != null)
        {
            ChoosePicture(_console, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            int buttons = IsActive ? Buttons(keys) : 0;
            for (int i = IsActive && keys.IsKeyDown(Keys.Tab) ? 8 : 1; i > 0; i--)
            {
                _console.Ppu.Fine = i == 1 ? _picture!.Fine : null;   // only for the frame that is shown
                RunFrame(_console, buttons);
            }
        }
        _keysBefore = keys;
        base.Update(gameTime);
    }

    private static void Safely(Api.ModKey key)
    {
        try
        {
            key.Pressed();
        }
        catch (Exception e)
        {
            key.Mod.Context.LogError($"the key {key.Key} failed", e);
        }
    }

    private bool Pressed(KeyboardState keys, Keys key) => keys.IsKeyDown(key) && !_keysBefore.IsKeyDown(key);

    private void RunFrame(SnesConsole console, int buttons)
    {
        console.RunFrame(ModHost.BeginFrame(buttons));
        ModHost.EndFrame();
        console.RenderAudio(MemoryMarshal.Cast<byte, short>(_sound.AsSpan()));
        if (_speaker is { PendingBufferCount: < 6 })   // more: the game runs ahead (Tab), its sound is let go
            _speaker.SubmitBuffer(_sound);
    }

    // The SNES's order from bit 0: B Y Select Start Up Down Left Right A X L R. The keys are sm's own.
    private static int Buttons(KeyboardState keys)
    {
        var pad = GamePad.GetState(PlayerIndex.One);
        var stick = pad.ThumbSticks.Left;
        ReadOnlySpan<bool> down =
        [
            keys.IsKeyDown(Keys.Z) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.A),
            keys.IsKeyDown(Keys.A) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.X),
            keys.IsKeyDown(Keys.RightShift) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Back),
            keys.IsKeyDown(Keys.Enter) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Start),
            keys.IsKeyDown(Keys.Up) || pad.DPad.Up == ButtonState.Pressed || stick.Y > 0.5f,
            keys.IsKeyDown(Keys.Down) || pad.DPad.Down == ButtonState.Pressed || stick.Y < -0.5f,
            keys.IsKeyDown(Keys.Left) || pad.DPad.Left == ButtonState.Pressed || stick.X < -0.5f,
            keys.IsKeyDown(Keys.Right) || pad.DPad.Right == ButtonState.Pressed || stick.X > 0.5f,
            keys.IsKeyDown(Keys.X) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.B),
            keys.IsKeyDown(Keys.S) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Y),
            keys.IsKeyDown(Keys.C) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.LeftShoulder),
            keys.IsKeyDown(Keys.V) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.RightShoulder),
        ];
        int buttons = 0;
        for (int i = 0; i < down.Length; i++)
            if (down[i])
                buttons |= 1 << i;
        return buttons;
    }

    /// <summary>As wide as the window's shape asks for: between frames, so that the next one is all of that width.</summary>
    private void ChoosePicture(SnesConsole console, int windowWidth, int windowHeight)
    {
        if (windowWidth <= 0 || windowHeight <= 0)
            return;   // minimized
        View.Width = _settings.Widescreen ? (int)Math.Round((double)Ppu.Height * windowWidth / windowHeight / 2) * 2 : 256;
        if (_picture != null && _pictureWidth == View.Width && _pictureHd == _settings.Hd)
            return;
        _picture?.Dispose();
        _pictureWidth = View.Width;
        _pictureHd = _settings.Hd;
        _picture = new PictureLayers(GraphicsDevice, _batch, _pictureWidth, _pictureHd);
        Array.Clear(_pixels);
        console.Ppu.SetOutput(_pixels, _pictureWidth * 4);
        console.Ppu.Layers = _picture.LayerOfPixels;
        console.Ppu.Fine = _picture.Fine;
        console.Ppu.FineShown = _picture.FineShown;
        // The console leaves sprites out when a line has too many, in turns: they blink
        console.Ppu.ChipSprites = !_settings.Hd && !_settings.Widescreen;
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_picture != null)
            _picture.Prepare(_pixels, Place(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height));
        GraphicsDevice.Clear(Color.Black);
        if (_picture != null)
            _picture.Draw(Place(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height));
        base.Draw(gameTime);
    }

    // As large as the window has room for, in the middle
    private Rectangle Place(int width, int height)
    {
        double scale = Math.Min((double)width / _pictureWidth, (double)height / Ppu.Height);
        int w = (int)Math.Round(_pictureWidth * scale), h = (int)Math.Round(Ppu.Height * scale);
        // The width is even: a pixel or two may be missing
        if (width - w is > 0 and < 8 && _settings.Widescreen)
            w = width;
        return new Rectangle((width - w) / 2, (height - h) / 2, w, h);
    }

    // --shot: the frames as fast as they go with no button, the last one through the same drawing, to a file
    private void TakeShot(string file)
    {
        Failed = _console == null;
        if (_console != null)
        {
            for (int i = 0; i < _shotFrames; i++)
                RunFrame(_console, 0);
            using var target = new RenderTarget2D(GraphicsDevice, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            Rectangle place = Place(target.Width, target.Height);
            _picture!.Prepare(_pixels, place);
            GraphicsDevice.SetRenderTarget(target);
            GraphicsDevice.Clear(Color.Black);
            _picture.Draw(place);
            GraphicsDevice.SetRenderTarget(null);
            using var stream = File.Create(file);
            target.SaveAsPng(stream, target.Width, target.Height);
        }
        Exit();
    }
}
