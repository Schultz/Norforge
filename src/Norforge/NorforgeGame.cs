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
    private readonly byte[] _pixels = new byte[256 * Ppu.Height * 4];
    private readonly byte[] _sound = new byte[SamplesPerFrame * 4];

    private SpriteBatch _batch = null!;
    private PictureLayers _picture = null!;
    private DynamicSoundEffectInstance? _speaker;
    private KeyboardState _keysBefore;
    private readonly string? _rom;
    private readonly bool _mods;
    private SnesConsole? _console;   // null: no data yet

    /// <summary>The picture asked for (--shot) could not be made.</summary>
    public bool Failed { get; private set; }

    public NorforgeGame(string? rom, bool mods, string? shot, int shotFrames)
    {
        _rom = rom;
        _mods = mods;
        _shot = shot;
        _shotFrames = shotFrames;
        _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 256 * 4, PreferredBackBufferHeight = Ppu.Height * 4 };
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
        _picture = new PictureLayers(GraphicsDevice, _batch);
        Start(_rom);
        if (_shot != null)
            TakeShot(_shot);
    }

    /// <param name="rom">Only needed when the game's data was not made yet.</param>
    private void Start(string? rom)
    {
        if (PlayerAssets.Get(rom, out string problem) is not { } assets)
        {
            Console.Error.WriteLine(problem);
            Window.Title = $"Norforge: {problem}";
            return;
        }
        // The mods beside the program, and the player's own: before the game starts, so that they can change its data
        Api.Assets.Current = assets;
        if (_mods)
            ModLoader.LoadAll([Path.Combine(AppContext.BaseDirectory, "Mods"), Path.GetFullPath("Mods")], Environment.CurrentDirectory);
        _console = new SnesConsole(assets, Path.Combine("saves", "sm.srm"));
        _console.Ppu.SetOutput(_pixels, 256 * 4);
        _console.Ppu.Layers = _picture.LayerOfPixels;
        Window.Title = "Norforge";
        if (_shot != null)
            return;
        try
        {
            _speaker = new DynamicSoundEffectInstance(44100, AudioChannels.Stereo);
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
        foreach (Api.ModKey key in ModLoader.Keys)
            if (IsActive && Enum.TryParse(key.Key, true, out Keys pressed) && Pressed(keys, pressed))
                Safely(key);
        if (_console != null)
        {
            int buttons = IsActive ? Buttons(keys) : 0;
            for (int i = IsActive && keys.IsKeyDown(Keys.Tab) ? 8 : 1; i > 0; i--)
                RunFrame(_console, buttons);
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

    protected override void Draw(GameTime gameTime)
    {
        if (_console != null)
            _picture.Prepare(_pixels, Place(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height));
        GraphicsDevice.Clear(Color.Black);
        if (_console != null)
            _picture.Draw(Place(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height));
        base.Draw(gameTime);
    }

    // The largest whole size, in the middle
    private static Rectangle Place(int width, int height)
    {
        int scale = Math.Max(1, Math.Min(width / 256, height / Ppu.Height));
        return new Rectangle((width - 256 * scale) / 2, (height - Ppu.Height * scale) / 2, 256 * scale, Ppu.Height * scale);
    }

    // --shot: the frames as fast as they go with no button, the last one through the same drawing, to a file
    private void TakeShot(string file)
    {
        Failed = _console == null;
        if (_console != null)
        {
            for (int i = 0; i < _shotFrames; i++)
                RunFrame(_console, 0);
            using var target = new RenderTarget2D(GraphicsDevice, 1024, Ppu.Height * 4);
            _picture.Prepare(_pixels, target.Bounds);
            GraphicsDevice.SetRenderTarget(target);
            _picture.Draw(target.Bounds);
            GraphicsDevice.SetRenderTarget(null);
            using var stream = File.Create(file);
            target.SaveAsPng(stream, target.Width, target.Height);
        }
        Exit();
    }
}
