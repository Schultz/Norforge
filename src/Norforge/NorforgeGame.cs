using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Norforge.Reference;
using Norforge.Snes;

namespace Norforge;

/// <summary>
/// The window. Each update runs one frame of the game (for now sm's C, <see cref="ReferenceEngine"/>) and plays what it
/// did to the picture chip on the C# <see cref="Ppu"/>, which draws it.
/// </summary>
public sealed class NorforgeGame : Game
{
    private const string RomNote = "rom.txt";
    private const int SamplesPerFrame = 735;   // 44100 Hz at 60 frames a second

    private readonly GraphicsDeviceManager _graphics;
    private readonly ReferenceMode _mode;
    private readonly string? _shot;
    private readonly int _shotFrames;
    private readonly Ppu _ppu = new();
    private readonly byte[] _pixels = new byte[256 * Ppu.Height * 4];
    private readonly byte[] _sound = new byte[SamplesPerFrame * 4];

    private SpriteBatch _batch = null!;
    private Texture2D _picture = null!;
    private DynamicSoundEffectInstance? _speaker;
    private KeyboardState _keysBefore;
    private string? _rom;
    private bool _playing, _showC;

    /// <summary>The picture asked for (--shot) could not be made.</summary>
    public bool Failed { get; private set; }

    public NorforgeGame(string? rom, ReferenceMode mode, string? shot, int shotFrames)
    {
        _rom = rom;
        _mode = mode;
        _shot = shot;
        _shotFrames = shotFrames;
        _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 256 * 4, PreferredBackBufferHeight = Ppu.Height * 4 };
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1 / 60.0);
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        Window.FileDrop += (_, e) =>
        {
            if (!_playing && e.Files.Length > 0)
                Start(e.Files[0]);
        };
    }

    protected override void LoadContent()
    {
        _batch = new SpriteBatch(GraphicsDevice);
        _picture = new Texture2D(GraphicsDevice, 256, Ppu.Height);
        _ppu.SetOutput(_pixels, 256 * 4);
        Window.Title = "Norforge: drop your Super Metroid ROM here";
        if (_rom == null && File.Exists(RomNote))
            _rom = File.ReadAllText(RomNote).Trim();
        if (_rom != null)
            Start(_rom);
        if (_shot != null)
            TakeShot(_shot);
    }

    private void Start(string rom)
    {
        if (RomFile.Problem(rom) is { } problem)
        {
            Console.Error.WriteLine(problem);
            Window.Title = $"Norforge: {problem}. Drop another here";
            return;
        }
        ReferenceEngine.Start(rom, _mode);
        File.WriteAllText(RomNote, rom);
        _playing = true;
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
        if (Pressed(keys, Keys.F1))
            _showC = !_showC;
        if (Pressed(keys, Keys.F11))
            _graphics.ToggleFullScreen();
        if (_playing)
        {
            int buttons = IsActive ? Buttons(keys) : 0;
            for (int i = IsActive && keys.IsKeyDown(Keys.Tab) ? 8 : 1; i > 0; i--)
                RunFrame(buttons);
            Window.Title = "Norforge" + (_showC ? " (sm's own picture: F1)" : "")
                                      + (ReferenceEngine.Mismatch ? " (sm's C and the ROM disagree: see the console)" : "");
        }
        _keysBefore = keys;
        base.Update(gameTime);
    }

    private bool Pressed(KeyboardState keys, Keys key) => keys.IsKeyDown(key) && !_keysBefore.IsKeyDown(key);

    private void RunFrame(int buttons)
    {
        ReferenceEngine.RunFrame(buttons);
        ReferenceEngine.Replay(_ppu);
        ReferenceEngine.RenderAudio(MemoryMarshal.Cast<byte, short>(_sound.AsSpan()));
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
        GraphicsDevice.Clear(Color.Black);
        if (_playing)
            DrawPicture(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
        base.Draw(gameTime);
    }

    private void DrawPicture(int width, int height)
    {
        // The chip's blue-first pixels to MonoGame's red-first ones, opaque
        var from = MemoryMarshal.Cast<byte, uint>(_showC ? ReferenceEngine.Pixels : _pixels);
        var to = new uint[from.Length];
        for (int i = 0; i < to.Length; i++)
            to[i] = 0xff000000 | from[i] & 0xff00 | from[i] >> 16 & 0xff | (from[i] & 0xff) << 16;
        _picture.SetData(to);

        int scale = Math.Max(1, Math.Min(width / 256, height / Ppu.Height));
        var place = new Rectangle((width - 256 * scale) / 2, (height - Ppu.Height * scale) / 2, 256 * scale, Ppu.Height * scale);
        _batch.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.Opaque);
        _batch.Draw(_picture, place, Color.White);
        _batch.End();
    }

    // --shot: the frames as fast as they go with no button, the last one through the same drawing, to a file
    private void TakeShot(string file)
    {
        Failed = !_playing;
        if (_playing)
        {
            for (int i = 0; i < _shotFrames; i++)
                RunFrame(0);
            using var target = new RenderTarget2D(GraphicsDevice, 512, Ppu.Height * 2);
            GraphicsDevice.SetRenderTarget(target);
            DrawPicture(target.Width, target.Height);
            GraphicsDevice.SetRenderTarget(null);
            using var stream = File.Create(file);
            target.SaveAsPng(stream, target.Width, target.Height);
        }
        Exit();
    }
}
