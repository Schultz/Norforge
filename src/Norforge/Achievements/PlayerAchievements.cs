using System.Diagnostics;
using Norforge.Achievements;
using Norforge.Api;
using Norforge.Api.Loading;
using Norforge.SuperMetroid;
using Game = Norforge.Api.Game;

namespace Norforge;

/// <summary>
/// The achievements while the game is played: signs in with the account that the launcher kept, has RetroAchievements' library
/// look at the console's memory after each frame, and tells the player. Over for good once a mod changed how the game plays.
/// </summary>
internal sealed class PlayerAchievements : IDisposable
{
    private const int WorkMemory = 0x20000;   // in RetroAchievements' numbers the save memory comes right after it
    private static readonly TimeSpan s_again = TimeSpan.FromSeconds(60), s_lastWait = TimeSpan.FromSeconds(3);

    private readonly string _player, _romHash;
    private readonly Notices _notices;
    private readonly AchievementClient _client;
    private readonly Dictionary<string, Picture?> _badges = [];
    private Account _account;
    private long _tryAt;
    private bool _toldOffline, _over, _loaded;

    /// <summary>The game was found, and is looked at.</summary>
    public bool Ready { get; private set; }
    /// <summary>There is nothing more to wait for.</summary>
    public bool Settled { get; private set; }

    /// <summary>Null: not signed in, or not wanted, or they cannot be earned; the player is told when it is not their choice.</summary>
    public static PlayerAchievements? Start(string player, Settings settings, SnesConsole console, string romHash, Notices notices, string? host)
    {
        if (!settings.Achievements || Account.Load(player) is not { } account)
            return null;
        if (Gameplay.ChangedBy is { } mod)
        {
            notices.Say("Achievements are off", $"{mod} changes how the game plays.");
            return null;
        }
        if (!AchievementClient.Available)
        {
            notices.Say("Achievements are off", "This Norforge was built without RetroAchievements' library.");
            return null;
        }
        return new(player, account, console, romHash, notices, host);
    }

    private PlayerAchievements(string player, Account account, SnesConsole console, string romHash, Notices notices, string? host)
    {
        (_player, _account, _romHash, _notices) = (player, account, romHash, notices);
        _client = new AchievementClient((address, into) => Read(console, address, into), host);
        _client.Happened += OnHappened;
        SignIn();
    }

    private static int Read(SnesConsole console, uint address, Span<byte> into)
    {
        Span<byte> memory = console.Memory;
        if (address >= WorkMemory)
        {
            address -= WorkMemory;
            memory = console.Save;
        }
        if (address >= memory.Length)
            return 0;
        int count = Math.Min(into.Length, memory.Length - (int)address);
        memory.Slice((int)address, count).CopyTo(into);
        return count;
    }

    /// <summary>After each frame of the game, and what the mods did in it.</summary>
    public void Frame()
    {
        if (_over)
            return;
        if (Gameplay.ChangedBy is { } mod)
        {
            _over = true;
            Ready = false;
            _notices.HideAllTried();
            _notices.Say("Achievements are off", $"{mod} changes how the game plays. Until the game is started again.");
            return;
        }
        if (Ready)
            _client.DoFrame();
    }

    /// <summary>Once for each update, whether the game goes on or not.</summary>
    public void Pump()
    {
        _client.Pump();   // when over too: what was earned before may still have to be sent
        if (_tryAt != 0 && !_over && Stopwatch.GetTimestamp() > _tryAt)
            SignIn();
    }

    private void SignIn()
    {
        _tryAt = 0;
        _client.SignIn(_account.Name, _account.Token, (user, problem) =>
        {
            if (problem != null)
            {
                Failed(problem);
                return;
            }
            if (user is { Token.Length: > 0 } && user.Token != _account.Token)   // a new one, for the next time
                (_account = _account with { Token = user.Token }).Save(_player);
            _client.LoadGame(_romHash, Loaded);
        });
    }

    private void Loaded(Problem? problem)
    {
        if (problem != null)
        {
            Failed(problem);
            return;
        }
        List<AchievementInfo> all = _client.All();
        Ready = !_over;
        _loaded = true;
        Settled = true;
        Keep(all);
        string text = all.Count == 0 ? "RetroAchievements has none for this game." : $"{all.Count(a => a.Earned != null)} of {all.Count} achievements earned";
        if (!_over)
            _notices.Say($"Signed in as {_account.DisplayName}", text);
        _ = GetBadges(all);
    }

    private void Failed(Problem problem)
    {
        Settled = true;
        if (problem.SignInAgain)
            _notices.Say("Achievements are off", "RetroAchievements did not accept the sign-in. Sign in again in the launcher.");
        else
        {
            if (!_toldOffline)
                _notices.Say("No achievements for now", $"{problem.Message}. Norforge tries again every minute.");
            _toldOffline = true;
            _tryAt = Stopwatch.GetTimestamp() + (long)(s_again.TotalSeconds * Stopwatch.Frequency);
        }
    }

    private void OnHappened(Happening what, AchievementInfo? of, string text)
    {
        switch (what)
        {
            case Happening.Earned when of != null:
                _notices.Say(new Notice(of.Title, $"{of.Description} ({of.Points} {(of.Points == 1 ? "point" : "points")})", () => Badge(of, true), true));
                Keep(_client.All());
                Game.Events.AchievementEarned.Raise(new(of.Id, of.Title, of.Description, of.Points));
                break;
            case Happening.AllEarned:
                _notices.Say(new Notice("All achievements earned", $"{_account.DisplayName} has completed Super Metroid.", null, true));
                break;
            case Happening.ProgressShown when of != null: _notices.ShowProgress(of.Progress, () => Badge(of, false)); break;
            case Happening.ChallengeShown when of != null: _notices.ShowTried(of.Id, () => Badge(of, true)); break;
            case Happening.ChallengeHidden when of != null: _notices.HideTried(of.Id); break;
            case Happening.Refused: _notices.Say("RetroAchievements refused it", text); break;
            case Happening.Disconnected: _notices.Say("RetroAchievements cannot be reached", "Keep the game open: what you earned is sent when it can be."); break;
            case Happening.Reconnected: _notices.Say("RetroAchievements is back", "All that you earned was sent."); break;
        }
    }

    // For the launcher
    private void Keep(List<AchievementInfo> all)
    {
        try
        {
            new AchievementShelf(_account.Name, DateTime.Now, all).Save(_player);
        }
        catch (IOException e)
        {
            Console.Error.WriteLine($"Achievements: {e.Message}");
        }
    }

    private Picture? Badge(AchievementInfo of, bool earned)
    {
        if (AchievementShelf.BadgeFile(_player, of, earned) is not { } file)
            return null;
        if (_badges.TryGetValue(file, out Picture? picture))
            return picture;
        if (!File.Exists(file))
            return null;
        try
        {
            picture = Picture.FromFile(file);
        }
        catch (Exception e) when (e is IOException or ArgumentException) { }
        return _badges[file] = picture;
    }

    // One after the other, the first time only
    private async Task GetBadges(List<AchievementInfo> all)
    {
        try
        {
            foreach (AchievementInfo of in all)
                foreach (bool earned in (bool[])[true, false])
                {
                    if (AchievementShelf.BadgeFile(_player, of, earned) is not { } file || File.Exists(file))
                        continue;
                    if (await _client.Download(earned ? of.BadgeUrl : of.BadgeLockedUrl).ConfigureAwait(false) is not { Length: > 0 } png)
                        continue;
                    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                    await File.WriteAllBytesAsync(file + ".new", png).ConfigureAwait(false);
                    File.Move(file + ".new", file, true);
                }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Achievements: {e.Message}");
        }
    }

    /// <summary>What was just earned is on its way: a moment for it.</summary>
    public void Dispose()
    {
        var time = Stopwatch.StartNew();
        while (_loaded && _client.Waiting > 0 && time.Elapsed < s_lastWait)
        {
            _client.Pump();
            Thread.Sleep(10);
        }
        _client.Dispose();
    }
}
