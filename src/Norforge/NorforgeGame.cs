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
    private readonly FullScreen _fullScreen;
    private readonly string? _shot;
    private readonly int _shotFrames;
    private readonly string? _shotRun;
    private readonly byte[] _pixels = new byte[View.MaxWidth * Ppu.Height * 4];
    private readonly Settings _settings = Settings.Load();
    private readonly byte[] _sound = new byte[SamplesPerFrame * 4];

    private SpriteBatch _batch = null!;
    private PictureTextures _textures = null!;
    private PictureLayers? _picture;   // made with the game, and again for another width or HD
    private int _pictureWidth;
    private bool _pictureHd;
    private DynamicSoundEffectInstance? _speaker;
    private readonly PlayerInput _input;
    private readonly string? _rom;
    private readonly string _data;
    private readonly string[] _modFolders;
    private readonly string? _achievementsHost;
    private Notices _notices = null!;
    private Pen _pen = null!;
    private PlayerAchievements? _achievements;
    private AchievementsScreen? _list;   // open: the game waits
    private bool _letGo;   // what closed it is still held: not for the game
    private readonly int? _shotList;
    private SnesConsole? _console;   // null: no data yet
    private RecordedRun _run = new();   // all of it since the start, for a report
    private bool _wantsPicture, _wantsReport;   // at the next drawing
    private Task<Notice>? _writing;   // a file, and what to say then

    /// <summary>The picture asked for (--shot) could not be made.</summary>
    public bool Failed { get; private set; }

    public NorforgeGame(string data, string? rom, string[] modFolders, (int Width, int Height)? size, string? shot, int shotFrames, string? shotRun, int? shotList, string? achievementsHost)
    {
        _shotList = shotList;
        _achievementsHost = achievementsHost;
        _rom = rom;
        _data = data;
        _modFolders = modFolders;
        _shot = shot;
        _shotFrames = shotFrames;
        _shotRun = shotRun;
        var (width, height) = size ?? (_settings.Widescreen ? 398 * 4 : 256 * 4, Ppu.Height * 4);
        _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = width, PreferredBackBufferHeight = height };
        _fullScreen = new FullScreen(_graphics, Window);
        _input = new PlayerInput(_settings);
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

    protected override void Initialize()
    {
        if (_settings.Fullscreen && _shot == null)
            _fullScreen.Start();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _batch = new SpriteBatch(GraphicsDevice);
        _textures = new PictureTextures(GraphicsDevice);
        _notices = new Notices(GraphicsDevice, _batch, _pen = new Pen(GraphicsDevice, _batch, _textures), _settings.Volume);
        Start(_rom);
        if (_shot != null)
            TakeShot(_shot);
    }

    /// <param name="rom">Only needed when the game's data was not made yet.</param>
    private void Start(string? rom)
    {
        if (PlayerAssets.Get(_data, Environment.CurrentDirectory, rom, out string problem) is not { } assets)
        {
            Console.Error.WriteLine(problem);
            Window.Title = $"Norforge: {problem}";
            return;
        }
        // The mods beside the program, and the player's own: before the game starts, so that they can change its data
        Api.Assets.Current = assets;
        foreach (Control control in Controls.All)
            if (Enum.TryParse(control.Name, out Api.Buttons button) && Enum.TryParse(Controls.Get(_settings, control, true), out Api.PadButton pad))
                Api.Game.Prompts.Pads[button] = pad;
        if (_shotRun == null)   // a run is nobody's play: it earns nothing
            _achievements = new PlayerAchievements(_data, _settings, _notices);
        if (_modFolders.Length > 0)
            ModLoader.LoadAll(_modFolders, Environment.CurrentDirectory, _settings.ModsOff);
        _console = new SnesConsole(assets, _shotRun == null ? Path.Combine("saves", "sm.srm") : null);   // a run has its own save, and leaves the player's
        _console.BeforePicture = Api.Game.Prompts.BeforePicture;
        _console.AfterPicture = Api.Game.Prompts.AfterPicture;
        _run = new RecordedRun { Save = _console.Save.ToArray(), WidensGame = View.WidensGame, Patched = assets.Patch == null ? null : assets.RomHash };
        ChoosePicture(_console, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight - _fullScreen.RowsBelow);
        Window.Title = "Norforge";
        _achievements?.Begin(_console, assets, _achievementsHost);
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
        _input.Read();
        _achievements?.Pump();
        if (_input.Pressed("FullScreen"))
            _fullScreen.Toggle();
        if (_writing is { IsCompleted: true })
        {
            _notices.Say(_writing.Result);
            _writing = null;
        }
        if (_console != null && _writing == null)
        {
            _wantsPicture |= _input.Pressed("Screenshot");
            _wantsReport |= _input.Pressed("Report");
        }
        bool widescreen = _input.Pressed("Widescreen"), hd = _input.Pressed("Hd");
        if (widescreen || hd)
        {
            _settings.Widescreen ^= widescreen;
            _settings.Hd ^= hd;
            _settings.Save();
        }
        if (_list != null)
        {
            UseList(_list);
            base.Update(gameTime);
            return;
        }
        if (_console != null && _input.Pressed("Achievements"))
        {
            _list = new AchievementsScreen(GraphicsDevice, _batch, _pen, _achievements!);
            _speaker?.Pause();
        }
        foreach (Api.ModKey key in ModLoader.Keys)
            if (IsActive && Enum.TryParse(key.Key, true, out Keys pressed) && _input.Pressed(pressed))
                Safely(key);
        if (_console != null && _list == null)
        {
            ChoosePicture(_console, Seen.Width, Seen.Height);
            int buttons = IsActive ? _input.Snes() : 0;
            _letGo &= buttons != 0;
            if (_letGo)
                buttons = 0;
            for (int i = IsActive && _input.FastForward ? 8 : 1; i > 0; i--)
            {
                _console.Ppu.Fine = i == 1 ? _picture!.Fine : null;   // only for the frame that is shown
                RunFrame(_console, buttons);
            }
        }
        base.Update(gameTime);
    }

    private void UseList(AchievementsScreen list)
    {
        if (_console != null)
            ChoosePicture(_console, Seen.Width, Seen.Height);
        if (!IsActive)
            return;
        var (x, y) = _input.Steps();
        list.Move(x, y);
        if (_input.Pressed("Achievements") || _input.Pressed(Keys.Escape) || _input.Pressed("A") || _input.Pressed("B"))
        {
            _list = null;
            _letGo = true;
            _speaker?.Resume();
        }
    }

    private static void Safely(Api.ModKey key)
    {
        try
        {
            Gameplay.Running = key.Pressed;
            key.Pressed();
        }
        catch (Exception e)
        {
            key.Mod.Context.LogError($"the key {key.Key} failed", e);
        }
    }

    private void RunFrame(SnesConsole console, int buttons)
    {
        if (_shotRun == null)
            _run.Add(buttons, View.Width);
        console.RunFrame(ModHost.BeginFrame(buttons));
        ModHost.EndFrame();
        _achievements?.Frame();
        console.RenderAudio(MemoryMarshal.Cast<byte, short>(_sound.AsSpan()));
        if (_speaker is { PendingBufferCount: < 6 })   // more: the game runs ahead (Tab), its sound is let go
            _speaker.SubmitBuffer(_sound);
    }

    /// <summary>As wide as the window's shape asks for: between frames, so that the next one is all of that width.</summary>
    private void ChoosePicture(SnesConsole console, int windowWidth, int windowHeight)
    {
        if (windowWidth <= 0 || windowHeight <= 0)
            return;   // minimized
        ChoosePicture(console, _settings.Widescreen ? (int)Math.Round((double)Ppu.Height * windowWidth / windowHeight / 2) * 2 : 256);
    }

    private void ChoosePicture(SnesConsole console, int pictureWidth)
    {
        View.Width = pictureWidth;
        if (_picture != null && _pictureWidth == View.Width && _pictureHd == _settings.Hd)
            return;
        _picture?.Dispose();
        _pictureWidth = View.Width;
        _pictureHd = _settings.Hd;
        _picture = new PictureLayers(GraphicsDevice, _batch, _textures, _pictureWidth, _pictureHd);
        Array.Clear(_pixels);
        console.Ppu.SetOutput(_pixels, _pictureWidth * 4);
        console.Ppu.Layers = _picture.LayerOfPixels;
        console.Ppu.Fine = _picture.Fine;
        console.Ppu.FineShown = _picture.FineShown;
        // The console leaves sprites out when a line has too many, in turns: they blink
        console.Ppu.ChipSprites = !_settings.Hd && !_settings.Widescreen;
    }

    /// <summary>The part of the window that is on the screen.</summary>
    private Viewport Seen => new(0, 0, GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight - _fullScreen.RowsBelow);

    protected override void Draw(GameTime gameTime)
    {
        if (_picture != null)
            _picture.Prepare(_pixels, Place(Seen.Width, Seen.Height));
        if (_picture != null && (_wantsPicture || _wantsReport) && _writing == null)
            KeepPicture();
        GraphicsDevice.Clear(Color.Black);
        GraphicsDevice.Viewport = Seen;   // for all that is drawn from here on
        if (_picture != null)
            _picture.Draw(Place(Seen.Width, Seen.Height));
        _list?.Draw(CloseKey);
        _notices.Draw();
        base.Draw(gameTime);
    }

    // What is seen, without the black beside it; the files are written while the game goes on
    private void KeepPicture()
    {
        var (width, height) = (Seen.Width, Seen.Height);
        Rectangle place = Place(width, height);
        if (_list == null)
            (width, height, place) = (place.Width, place.Height, new Rectangle(0, 0, place.Width, place.Height));
        uint[] pixels = Drawn(width, height, place, _list, false);
        if (_wantsReport)
        {
            var (run, about, log) = Told(null);
            _writing = Task.Run(() => Written("Report saved", "To send it, find it in the launcher: About, Open reports.", () => Report.Write(run, about, log, () => Png.Pack(pixels, width))));
        }
        else
            _writing = Task.Run(() => Written("Screenshot saved", "", () => File.WriteAllBytes(Report.FreeName("Screenshots", ".png"), Png.Pack(pixels, width))));
        _wantsReport = _wantsPicture = false;
    }

    private static Notice Written(string title, string text, Action write)
    {
        try
        {
            write();
            return new(title, text);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new("The file could not be saved", e.Message);
        }
    }

    // A copy: the game goes on with its own
    private (RecordedRun Run, string About, string Log) Told(Exception? stoppedOn)
    {
        var run = new RecordedRun { Save = _run.Save, WidensGame = _run.WidensGame, End = stoppedOn == null ? RecordedRun.SumOf(_console!) : null };
        run.Parts.AddRange(_run.Parts);
        return (run, Report.About(run, _settings, GraphicsAdapter.DefaultAdapter.Description, $"{Window.ClientBounds.Width} x {Window.ClientBounds.Height - _fullScreen.RowsBelow}", stoppedOn), ModLog.Read());
    }

    /// <summary>Leaves a report of what stops the game. Always false.</summary>
    public bool ReportCrash(Exception e)
    {
        if (_console == null || _shot != null)
            return false;
        try
        {
            var (run, about, log) = Told(e);
            Console.Error.WriteLine($"A report of this: {Report.Write(run, about, log, null)}");
        }
        catch (Exception other)
        {
            Console.Error.WriteLine($"No report of this: {other.Message}");
        }
        return false;
    }

    private uint[] Drawn(int width, int height, Rectangle place, AchievementsScreen? list, bool notices)
    {
        using var target = new RenderTarget2D(GraphicsDevice, width, height);
        GraphicsDevice.SetRenderTarget(target);
        GraphicsDevice.Clear(Color.Black);
        _picture!.Draw(place);
        list?.Draw(CloseKey);
        if (notices)
            _notices.Draw(true);
        GraphicsDevice.SetRenderTarget(null);
        var pixels = new uint[width * height];
        target.GetData(pixels);
        return pixels;
    }

    private string CloseKey => Controls.Get(_settings, Controls.All.First(c => c.Name == "Achievements"), false) is { Length: > 0 } key ? key : "Escape";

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

    protected override void UnloadContent()
    {
        _writing?.Wait();
        _achievements?.Dispose();
        _achievements = null;
        _notices.Dispose();
        _pen.Dispose();
        base.UnloadContent();
    }

    // --shot: the frames as fast as they go with no button, or a run's, the last one through the same drawing, to a file
    private void TakeShot(string file)
    {
        Failed = _console == null;
        if (_console != null)
        {
            // Signed in first, for the achievements to be in it
            for (int i = 0; i < 500 && _achievements is { Settled: false }; i++)
            {
                _achievements.Pump();
                Thread.Sleep(20);
            }
            RecordedRun run = new();
            if (_shotRun != null)
            {
                run = RecordedRun.Read(_shotRun);
                if (!run.IsFor(Rtl.Assets!))
                    throw new InvalidDataException(run.Patched == null ? "The run is of the original game, and this profile has a patch" : "The run is of a game with a patch: play it with a profile that has it (--profile). A report's about.txt has its name");
                run.Save?.CopyTo(_console.Save);
                // One of the console's picture is seen wide, but the game stays the console's
                View.WidensGame = run.WidensGame && run.Parts.Any(p => p.Width != 0);
            }
            else
                run.Parts.Add(new(0, _shotFrames, 0));
            foreach (var (buttons, frames, width) in run.Parts)
            {
                if (width != 0)
                    ChoosePicture(_console, width);
                for (int i = 0; i < frames; i++)
                {
                    RunFrame(_console, buttons);
                    _achievements?.Pump();
                }
            }
            if (run.End != null)
                Console.WriteLine(run.End == RecordedRun.SumOf(_console) ? "The run ended as when it was made" : "The run did not end as when it was made: another version, or a mod that changes the game");
            var (across, down) = (_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            Rectangle place = Place(across, down);
            _picture!.Prepare(_pixels, place);
            AchievementsScreen? list = _shotList == null ? null : new AchievementsScreen(GraphicsDevice, _batch, _pen, _achievements!);
            list?.Choose(_shotList!.Value);
            File.WriteAllBytes(file, Png.Pack(Drawn(across, down, place, list, true), across));
        }
        Exit();
    }
}
