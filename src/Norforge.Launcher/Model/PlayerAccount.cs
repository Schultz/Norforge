using System.Diagnostics;
using Norforge.Achievements;

namespace Norforge.Launcher.Model;

/// <summary>The player's RetroAchievements account: signed in here, used by the game.</summary>
internal static class PlayerAccount
{
    private static readonly TimeSpan s_longest = TimeSpan.FromSeconds(40);

    /// <summary>For the checks: see <see cref="AchievementClient"/>.</summary>
    public static string? Host { get; set; }

    public static string? Name => Account.Load(Folders.Player)?.DisplayName;

    /// <summary>The password goes to RetroAchievements and nowhere else: what is kept is the token that they give for it.</summary>
    public static void SignIn(string name, string password)
    {
        if (name.Length == 0 || password.Length == 0)
            throw new Refusal("Both the name and the password are needed.");
        if (!AchievementClient.Available)
            throw new Refusal("This Norforge was built without RetroAchievements' library.");
        SignedIn? user = null;
        Problem? problem = null;
        bool over = false;
        using var client = new AchievementClient((_, _) => 0, Host);
        client.SignInWithPassword(name, password, (u, p) => (user, problem, over) = (u, p, true));
        for (var time = Stopwatch.StartNew(); !over && time.Elapsed < s_longest; Thread.Sleep(15))
            client.Pump();
        if (user == null)
            throw new Refusal(problem?.Message ?? "RetroAchievements did not answer.");
        new Account(user.Name, user.DisplayName, user.Token).Save(Folders.Player);
    }

    public static void SignOut() => Account.Forget(Folders.Player);

    /// <summary>As the game last had them, with their pictures; null: it was not played since the player signed in.</summary>
    public static object? List()
    {
        if (AchievementShelf.Load(Folders.Player) is not { } shelf)
            return null;
        return new
        {
            shelf.When,
            all = shelf.All.Select(a => new { a.Id, a.Title, a.Description, a.Points, a.Progress, a.Percent, a.Rarity, a.Earned, picture = Picture(a) }),
        };
    }

    private static string? Picture(AchievementInfo of) =>
        AchievementShelf.BadgeFile(Folders.Player, of, of.Earned != null) is { } file && File.Exists(file) ? "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(file)) : null;
}
