using Norforge.Achievements;
using Norforge.Api;
using Norforge.Api.Loading;
using Norforge.SuperMetroid;
using Game = Norforge.Api.Game;

namespace Norforge;

/// <summary>A part of the list in the game: a group of Norforge's own, a mod's, or RetroAchievements'.</summary>
internal sealed record AchievementSection(string Name, List<AchievementLine> Lines);
internal sealed record AchievementLine(string Title, string Text, Func<Picture?> Picture, DateTime? Earned, string Progress, float Part);

/// <summary>
/// The achievements while the game is played: Norforge's own and the mods', kept in the profile, and RetroAchievements' for who
/// has an account there. Only the last are over once a mod changed how the game plays, until the game is started again.
/// </summary>
internal sealed class PlayerAchievements : IAchievementKeeper, IDisposable
{
    private readonly string _player;
    private readonly Settings _settings;
    private readonly Notices _notices;
    private readonly Dictionary<string, Picture?> _pictures = [];
    private readonly AchievementBook? _book;
    private GameWatch? _watch;
    private RetroPlay? _retro;

    /// <summary>Before the mods are loaded: they may ask what was earned.</summary>
    /// <param name="player">Their folder; the profile's is the current one.</param>
    public PlayerAchievements(string player, Settings settings, Notices notices)
    {
        (_player, _settings, _notices) = (player, settings, notices);
        if (!settings.Achievements)
            return;
        try
        {
            _book = new AchievementBook("", true);
            ModContext.Keeper = this;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Not begun anew: what is there would be lost
            Console.Error.WriteLine($"Achievements: {e.Message}");
            notices.Say("Achievements are off", $"{AchievementBook.FileName} of this profile cannot be read.");
        }
    }

    public void Begin(SnesConsole console, GameAssets assets, string? host)
    {
        if (_book != null)
            _watch = new GameWatch(_book, Earned);
        if (!_settings.RetroAchievements || Account.Load(_player) == null)
            return;
        if (assets.Patch is { } patch)
            _notices.Say("RetroAchievements is off", $"{patch.Name} changes the game.");
        else if (Gameplay.ChangedBy is { } mod)
            _notices.Say("RetroAchievements is off", $"{mod} changes how the game plays.");
        else
            _retro = RetroPlay.Start(_player, console, assets.RomHash, _notices, host);
    }

    /// <summary>Norforge's own are earned in this profile.</summary>
    public bool On => _book != null;
    /// <summary>There is nothing more to wait for.</summary>
    public bool Settled => _retro is not { Settled: false };

    /// <summary>After each frame of the game, and what the mods did in it.</summary>
    public void Frame()
    {
        _watch?.Frame();
        if (_retro is not { Stopped: false })
            return;
        if (Gameplay.ChangedBy is { } mod)
        {
            _retro.Stop();
            _notices.Say("RetroAchievements is off", $"{mod} changes how the game plays. Until the game is started again.");
        }
        else
            _retro.Frame();
    }

    /// <summary>Once for each update, whether the game goes on or not.</summary>
    public void Pump() => _retro?.Pump();

    private void Earned(IReadOnlyList<GameAchievement> all, bool fromSave)
    {
        if (fromSave)
            _notices.Say(new Notice(all.Count == 1 ? "1 achievement earned before" : $"{all.Count} achievements earned before", "By what this save had already done.", () => Read(GameSet.PictureOf(all[0].Group))));
        else
            foreach (GameAchievement a in all)
                _notices.Say(new Notice(a.Title, a.Description, () => Read(GameSet.PictureOf(a.Group)), true));
        if (_book!.Earned == GameSet.All.Count)
            _notices.Say(new Notice("All achievements earned", "There is nothing more to prove on Zebes.", () => Read(GameSet.PictureOf(AchievementGroup.Challenges)), true));
        foreach (GameAchievement a in all)
            Game.Events.AchievementEarned.Raise(new(a.Id, a.Title, a.Description, false));
    }

    // ---- The mods'

    private static string IdOf(Mod mod, ModAchievement a) => $"{mod.Id}.{a.Id}";

    public void Reach(Mod mod, ModAchievement a, int count)
    {
        if (!_book!.Reached(IdOf(mod, a), a.Goal, count))
            return;
        _book.Save();
        _notices.Say(new Notice(a.Title, a.Description, () => PictureOf(mod, a), true));
        Game.Events.AchievementEarned.Raise(new(IdOf(mod, a), a.Title, a.Description, false));
    }

    public bool HasEarned(Mod mod, ModAchievement a) => _book!.Has(IdOf(mod, a));
    public int Best(Mod mod, ModAchievement a) => _book!.Best(IdOf(mod, a), a.Goal);

    private Picture? PictureOf(Mod mod, ModAchievement a) =>
        (a.Picture == null ? null : Read(Path.Combine(mod.Context.Folder, a.Picture))) ?? Read(GameSet.ModPicture);

    private Picture? Read(string file)
    {
        if (_pictures.TryGetValue(file, out Picture? picture))
            return picture;
        try
        {
            picture = Picture.FromFile(file);
        }
        catch (Exception e) when (e is IOException or ArgumentException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Achievements: {file}: {e.Message}");
        }
        return _pictures[file] = picture;
    }

    // ---- The list

    /// <summary>As it is now.</summary>
    public List<AchievementSection> List()
    {
        var sections = new List<AchievementSection>();
        foreach (var group in GameSet.All.GroupBy(a => a.Group).OrderBy(g => g.Key))
            sections.Add(new(group.Key.ToString(), [.. group.Select(a => Line(a.Id, a.Title, a.Description, a.Goal, a.Hidden, () => Read(GameSet.PictureOf(a.Group))))]));
        foreach (Mod mod in ModLoader.Loaded)
            if (mod.Context.Achievements is { Length: > 0 } all)
                sections.Add(new(mod.Name, [.. all.Select(a => Line(IdOf(mod, a), a.Title, a.Description, a.Goal, a.Hidden, () => PictureOf(mod, a)))]));
        if (_retro?.All is { Count: > 0 } retro)
            sections.Add(new("RetroAchievements", [.. retro.OrderByDescending(a => a.Earned != null).Select(a =>
                new AchievementLine(a.Title, a.Description, () => _retro.PictureOf(a), a.Earned?.LocalDateTime, a.Earned == null ? a.Progress : "", a.Percent / 100))]));
        return sections;
    }

    private AchievementLine Line(string id, string title, string text, int goal, bool hidden, Func<Picture?> picture)
    {
        DateTime? earned = _book?.When(id);
        int best = _book?.Best(id, goal) ?? 0;
        return hidden && earned == null ? new("Secret", "Shown once you earn it.", picture, null, "", 0)
            : new(title, text, picture, earned, goal > 1 && earned == null ? $"{best} of {goal}" : "", (float)best / goal);
    }

    public void Dispose()
    {
        ModContext.Keeper = null;
        _book?.Save();   // the counts
        _retro?.Dispose();
    }
}
