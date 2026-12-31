using System.Diagnostics;
using System.Text.Json;
using Norforge.Achievements;
using Norforge.Launcher.Model;

namespace Norforge.Launcher.Shell;

/// <summary>
/// Between the page and the program. The page asks { id, do, ... } and is answered { id, ok, error, state }; what changes
/// by itself is sent as { state }, { problem } or { progress }. Every answer has the whole state: the page only draws it.
/// </summary>
internal sealed class Bridge(Action<string> send, Func<string, string, string[], string?> openFile)
{
    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web);
    private readonly SemaphoreSlim _oneByOne = new(1);
    private bool _busy, _over;
    /// <summary>What a file is, when the page must ask the player before anything is done with it: "mod" or "patch", and the patches in it.</summary>
    private (string What, string[] Patches)? _is;
    private static List<Patches.Found> s_found = [];   // in the last file; one of them is asked for by its name

    /// <summary>The launcher's own, for the one that an update starts.</summary>
    public string[] Arguments { get; init; } = [];
    /// <summary>An update has just started this launcher.</summary>
    public bool Updated { get; init; }
    /// <summary>Closes the window: another launcher has taken its place.</summary>
    public Action Close { get; init; } = () => { };

    /// <summary>From the window's thread, which must not wait.</summary>
    public void Receive(string message) => Task.Run(async () =>
    {
        if (message.Contains("\"do\":\"cancelUpdate\""))   // does not wait for the update to be over (in a text of the player's, the quotes have a \\)
            Updates.Cancel();
        await _oneByOne.WaitAsync();
        try
        {
            Answer(message);
        }
        finally
        {
            _oneByOne.Release();
        }
    });

    private void Answer(string message)
    {
        int id = 0;
        string? error = null, picture = null;
        object? achievements = null;
        _is = null;
        try
        {
            using JsonDocument json = JsonDocument.Parse(message);
            JsonElement asked = json.RootElement;
            id = asked.GetProperty("id").GetInt32();
            if (asked.GetProperty("do").GetString() == "picture")
                picture = GameData.Picture() is { } png ? "data:image/png;base64," + Convert.ToBase64String(png) : null;
            else if (asked.GetProperty("do").GetString() == "achievements")
                achievements = Achievements();
            else
                Do(asked.GetProperty("do").GetString(), asked);
        }
        catch (Refusal e)
        {
            error = e.Message;
        }
        catch (Exception e)
        {
            Program.Log(e);
            error = $"That did not work: {e.Message}";
        }
        _busy = false;
        send(JsonSerializer.Serialize(new { id, ok = error == null, error, picture, achievements, what = _is?.What, patches = _is?.Patches, state = State() }, s_json));
        if (_over)
            Close();
    }

    private void Do(string? what, JsonElement asked)
    {
        string? Text(string name) => asked.TryGetProperty(name, out JsonElement value) ? value.GetString() : null;
        Profile Asked() => ProfileStore.Get(Text("profile"));
        switch (what)
        {
            case "start":   // the page is there
                if (!GameData.Ready)
                    GameData.MakeAgain();
                if (Updates.Possible)
                    Task.Run(() =>
                    {
                        Updates.LookQuietly();
                        send(JsonSerializer.Serialize(new { state = State() }, s_json));
                    });
                ModShelf.Refresh();
                break;
            case "play":
                RunningGame.Start(ProfileStore.Chosen, problem =>
                {
                    send(JsonSerializer.Serialize(new { state = State(), problem }, s_json));
                });
                break;

            case "chooseRom":
                if (openFile("Your Super Metroid ROM", "Super Nintendo ROM", ["*.sfc", "*.smc"]) is { } rom)
                {
                    Working();
                    GameData.Make(rom, true);
                }
                break;
            case "chooseMod":
                if (openFile("A mod", "Norforge mod", ["*.zip"]) is { } mod)
                    Install(mod);
                break;
            case "choosePatch":
                if (openFile("A patch for Super Metroid", "Patch", ["*.ips", "*.ups", "*.bps", "*.zip"]) is { } patch)
                    LookAt(Path.GetFileName(patch), File.ReadAllBytes(patch));
                break;
            case "patch":   // one of those the page was told of
                Working();
                Patches.Put(ProfileStore.Chosen, s_found.Find(p => p.Name == Text("name")) ?? throw new Refusal("Choose the patch's file again."), asked.GetProperty("fresh").GetBoolean());
                s_found = [];
                break;
            case "removePatch":
                Working();
                Patches.Remove(ProfileStore.Chosen, Text("name") ?? "");
                break;
            case "turnPatch":
                Working();
                Patches.Turn(ProfileStore.Chosen, Text("name") ?? "", asked.GetProperty("on").GetBoolean());
                break;
            case "movePatch":
                Working();
                Patches.Move(ProfileStore.Chosen, Text("name") ?? "", asked.GetProperty("by").GetInt32());
                break;
            case "drop":
                Dropped(Text("name") ?? "", asked.GetProperty("data").GetBytesFromBase64(), asked.TryGetProperty("sure", out JsonElement sure) && sure.GetBoolean());
                break;

            case "choose": ProfileStore.Choose(Asked()); break;
            case "newProfile": ProfileStore.Choose(ProfileStore.Make(Text("name") ?? "")); break;
            case "duplicate": ProfileStore.Choose(ProfileStore.Duplicate(Asked())); break;
            case "rename": ProfileStore.Rename(Asked(), Text("name") ?? ""); break;
            case "deleteProfile":
                RunningGame.MustNotPlay(Asked());
                ProfileStore.Delete(Asked());
                break;
            case "backup":
                if (!Backups.Make(ProfileStore.Chosen))
                    throw new Refusal("There is nothing new to back up.");
                break;
            case "bringBack":
                RunningGame.MustNotPlay(ProfileStore.Chosen);
                Backups.BringBack(ProfileStore.Chosen, Text("name") ?? "");
                break;

            case "mod": ModShelf.Turn(ProfileStore.Chosen, Text("folder") ?? "", asked.GetProperty("on").GetBoolean()); break;
            case "modOption":
                RunningGame.MustNotPlay(ProfileStore.Chosen);   // it writes them too
                ModShelf.Choose(ProfileStore.Chosen, Text("folder") ?? "", Text("name") ?? "", Text("value") ?? "");
                break;
            case "removeMod":
                ModShelf.Remove(Text("folder") ?? "");
                ModShelf.Refresh();
                break;
            case "quality":
                RunningGame.MustNotPlay(ProfileStore.Chosen);   // it writes them too
                PictureQuality.Choose(ProfileStore.Chosen, Text("value"));
                break;
            case "option": SetOption(ProfileStore.Chosen, Text("name"), asked.GetProperty("value")); break;

            case "control": SetControl(ProfileStore.Chosen, Text("name"), asked.GetProperty("pad").GetBoolean(), Text("value") ?? ""); break;
            case "resetControls":
                Settings settings = ProfileStore.Chosen.Settings;
                settings.Keys.Clear();
                settings.Pad.Clear();
                settings.Save(ProfileStore.Chosen.Folder);
                break;

            case "signIn": PlayerAccount.SignIn((Text("name") ?? "").Trim(), Text("password") ?? ""); break;
            case "signOut": PlayerAccount.SignOut(); break;

            case "lookForUpdate": Updates.Look(); break;
            case "update":
                RunningGame.MustNotPlay();
                int told = -1;
                Updates.Install(part =>
                {
                    if ((int)(part * 100) is var now && now != told)
                        send(JsonSerializer.Serialize(new { progress = told = now }, s_json));
                }, Arguments);
                _over = true;
                break;
            case "cancelUpdate": break;   // done as it came

            case "retroAchievements": Process.Start(new ProcessStartInfo("https://retroachievements.org") { UseShellExecute = true })?.Dispose(); break;
            case "open":
                Open(Text("what") switch
                {
                    "profile" => ProfileStore.Chosen.Folder,
                    "reports" => Path.Combine(ProfileStore.Chosen.Folder, "Reports"),
                    "screenshots" => Path.Combine(ProfileStore.Chosen.Folder, "Screenshots"),
                    "mods" => Folders.Mods,
                    "deleted" => Folders.Deleted,
                    _ => Folders.Player,
                });
                break;
            default: throw new Refusal($"The launcher does not know '{what}'.");
        }
    }

    private static void SetOption(Profile profile, string? name, JsonElement value)
    {
        Settings settings = profile.Settings;
        switch (name)
        {
            case "widescreen": settings.Widescreen = value.GetBoolean(); break;
            case "wideGame": settings.WideGame = value.GetBoolean(); break;
            case "hd": settings.Hd = value.GetBoolean(); break;
            case "fullscreen": settings.Fullscreen = value.GetBoolean(); break;
            case "achievements": settings.Achievements = value.GetBoolean(); break;
            case "retroAchievements": settings.RetroAchievements = value.GetBoolean(); break;
            case "volume": settings.Volume = Math.Clamp(value.GetInt32(), 0, 100); break;
            default: throw new Refusal($"There is no option '{name}'.");
        }
        settings.Save(profile.Folder);
    }

    private static void SetControl(Profile profile, string? name, bool pad, string value)
    {
        Control control = Array.Find(Controls.All, c => c.Name == name) ?? throw new Refusal($"There is no control '{name}'.");
        if (!Controls.CanBe(value, pad))
            throw new Refusal("The game cannot use that one.");
        Settings settings = profile.Settings;
        Controls.Set(settings, control, pad, value);
        settings.Save(profile.Folder);
    }

    private void LookAt(string name, byte[] data)
    {
        GameData.Load();   // refused here, without the ROM
        s_found = Patches.In(name, data);
        if (s_found.Count == 0)
            throw new Refusal($"There is no patch (.ips, .ups or .bps) in {name}. If it is a .rar or a .7z, unpack it first.");
        _is = ("patch", [.. s_found.Select(p => p.Name)]);
    }

    // The page has a dropped file's bytes, not its place
    /// <param name="sure">The player said yes to a mod.</param>
    private void Dropped(string name, byte[] data, bool sure)
    {
        if (Patches.IsPatchName(name) || Patches.In(name, data).Count > 0)
        {
            LookAt(name, data);
            return;
        }
        if (!sure && Path.GetExtension(name).Equals(".zip", StringComparison.OrdinalIgnoreCase))
        {
            _is = ("mod", []);
            return;
        }
        string folder = Path.Combine(Folders.Own, "dropped"), file = Path.Combine(folder, Path.GetFileName(name));
        if (name.Length == 0 || name.AsSpan().ContainsAny(Path.GetInvalidFileNameChars()))
            throw new Refusal("That file's name cannot be used.");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(file, data);
        try
        {
            if (Path.GetExtension(file).ToLowerInvariant() is ".sfc" or ".smc")
            {
                if (GameData.Ready)
                    throw new Refusal("The game's data is already made: the ROM is not needed any more.");
                Working();
                GameData.Make(file, false);
            }
            else if (Path.GetExtension(file).Equals(".zip", StringComparison.OrdinalIgnoreCase))
                Install(file);
            else
                throw new Refusal($"{name} is not a ROM (.sfc, .smc), a patch (.ips, .ups, .bps) or a mod (.zip).");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    private static void Install(string file)
    {
        ModShelf.Install(file);
        ModShelf.Refresh();
    }

    private void Working()
    {
        _busy = true;
        send(JsonSerializer.Serialize(new { state = State() }, s_json));
    }

    private static void Open(string folder)
    {
        Directory.CreateDirectory(folder);
        Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true })?.Dispose();
    }

    /// <summary>Of the profile chosen, and what RetroAchievements has for the player.</summary>
    public static object Achievements() => new { own = ProfileAchievements.List(ProfileStore.Chosen), retro = PlayerAccount.List() };

    /// <summary>All that the page shows.</summary>
    public object State()
    {
        Profile chosen = ProfileStore.Chosen;
        Settings settings = chosen.Settings;
        return new
        {
            version = Updates.Current.ToString(),
            updated = Updated,
            update = Updates.Possible ? new { newer = Updates.Newer?.ToString(), Updates.Looked } : null,
            busy = _busy,
            ready = GameData.Ready,
            playing = RunningGame.Profile?.Id,
            chosen = chosen.Id,
            profiles = ProfileStore.All.Select(p => new { p.Id, p.Name, p.LastPlayed, p.SecondsPlayed, saves = SaveSlots.Read(p.SaveFile), achievements = ProfileAchievements.Count(p), patch = Patches.Of(p)?.Name }),
            patch = About(Patches.Of(chosen)),
            patches = Patches.All(chosen).Select(p => new { p.Name, p.On, about = About(p.About), over = p.Over.Select(o => new { o.Name, parts = o.Parts.Select(c => c.ToString()) }) }),
            backups = Backups.Of(chosen),
            options = new { settings.Widescreen, settings.WideGame, settings.Hd, settings.Fullscreen, settings.Volume, settings.Achievements, settings.RetroAchievements },
            quality = PictureQuality.Of(chosen),
            controls = Controls.All.Select(c => new { c.Name, key = Controls.Get(settings, c, false), pad = Controls.Get(settings, c, true) }),
            mods = ModShelf.All.Select(m => new { m.Folder, m.Id, m.Name, m.Version, m.Author, m.Description, m.Needs, m.Problem, m.OfTheGame, options = m.Options.Select(o => new { o.Name, o.Title, o.Choices, value = ModShelf.Chosen(chosen, m, o) }), on = ModShelf.IsOn(chosen, m.Folder) }),
            retro = new { user = PlayerAccount.Name, possible = AchievementClient.Available },
            folder = Folders.Player,
        };

        static object? About(PatchInfo? its) => its == null ? null
            : new { its.Name, changed = its.Changed.Select(c => c.ToString()), its.Rooms, its.RoomsChanged, its.RoomsNew, its.RoomsLacking, its.Program };
    }
}
