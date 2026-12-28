using Norforge.Achievements;
using Norforge.Api;
using Norforge.Api.Loading;
using Norforge.SuperMetroid;
using Game = Norforge.Api.Game;

namespace Norforge;

/// <summary>
/// The achievements while the game is played: Norforge's own, kept in the profile, and RetroAchievements' for who has an account
/// there. Both are over once a mod changed how the game plays, until the game is started again.
/// </summary>
internal sealed class PlayerAchievements : IDisposable
{
    private readonly Notices _notices;
    private readonly Dictionary<AchievementGroup, Picture> _pictures = [];
    private readonly AchievementBook? _book;
    private readonly GameWatch? _watch;
    private readonly RetroPlay? _retro;
    private bool _over;

    /// <param name="player">Their folder; the profile's is the current one.</param>
    public PlayerAchievements(string player, Settings settings, SnesConsole console, string romHash, Notices notices, string? host)
    {
        _notices = notices;
        if (StopIfChanged(settings.Achievements || settings.RetroAchievements && Account.Load(player) != null, ""))
            return;
        if (settings.Achievements)
        {
            try
            {
                _book = new AchievementBook("", true);
                _watch = new GameWatch(_book, Earned);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Not begun anew: what is there would be lost
                Console.Error.WriteLine($"Achievements: {e.Message}");
                notices.Say("Achievements are off", $"{AchievementBook.FileName} of this profile cannot be read.");
            }
        }
        if (settings.RetroAchievements)
            _retro = RetroPlay.Start(player, console, romHash, notices, host);
    }

    /// <summary>There is nothing more to wait for.</summary>
    public bool Settled => _retro is not { Settled: false };

    /// <summary>After each frame of the game, and what the mods did in it.</summary>
    public void Frame()
    {
        if (_over || StopIfChanged(_watch != null || _retro != null, " Until the game is started again."))
            return;
        _watch?.Frame();
        _retro?.Frame();
    }

    /// <summary>Once for each update, whether the game goes on or not.</summary>
    public void Pump() => _retro?.Pump();

    private bool StopIfChanged(bool wanted, string more)
    {
        if (Gameplay.ChangedBy is not { } mod)
            return false;
        _over = true;
        _retro?.Stop();
        if (wanted)
            _notices.Say("Achievements are off", $"{mod} changes how the game plays.{more}");
        return true;
    }

    private void Earned(IReadOnlyList<GameAchievement> all, bool fromSave)
    {
        if (fromSave)
            _notices.Say(new Notice(all.Count == 1 ? "1 achievement earned before" : $"{all.Count} achievements earned before", "By what this save had already done.", () => Picture(all[0].Group)));
        else
            foreach (GameAchievement a in all)
                _notices.Say(new Notice(a.Title, a.Description, () => Picture(a.Group), true));
        if (_book!.Earned == GameSet.All.Count)
            _notices.Say(new Notice("All achievements earned", "There is nothing more to prove on Zebes.", () => Picture(AchievementGroup.Challenges), true));
        foreach (GameAchievement a in all)
            Game.Events.AchievementEarned.Raise(new(a.Id, a.Title, a.Description, false));
    }

    private Picture? Picture(AchievementGroup group)
    {
        if (!_pictures.TryGetValue(group, out Picture? picture))
            _pictures[group] = picture = Api.Picture.FromFile(GameSet.PictureOf(group));
        return picture;
    }

    public void Dispose()
    {
        _book?.Save();   // the counts
        _retro?.Dispose();
    }
}
