using Norforge.Achievements;

namespace Norforge.Launcher.Model;

/// <summary>Norforge's own achievements and those of the mods that are on, as a profile has them: also before it was ever played.</summary>
internal static class ProfileAchievements
{
    private const long LargestPicture = 1 << 20;

    public static object List(Profile profile)
    {
        var book = new AchievementBook(profile.Folder, false);
        var own = GameSet.All.GroupBy(a => a.Group).OrderBy(g => g.Key).Select(group => new
        {
            name = group.Key.ToString(), mod = false, picture = Picture(GameSet.PictureOf(group.Key)),
            all = group.Select(a => One(book, a.Id, a.Title, a.Description, a.Goal, a.Hidden, null)),
        });
        string? modPicture = Picture(GameSet.ModPicture);
        var mods = On(profile).Select(m => new
        {
            name = m.Name ?? m.Folder, mod = true, picture = modPicture,
            all = m.Achievements.Select(a => One(book, $"{m.Id}.{a.Id}", a.Title, a.Description, a.Goal, a.Hidden, a.Picture == null ? null : Picture(Path.Combine(m.Path, a.Picture)))),
        });
        return own.Concat(mods);
    }

    /// <summary>For the list of the profiles.</summary>
    public static object Count(Profile profile)
    {
        var book = new AchievementBook(profile.Folder, false);
        string[] mods = [.. On(profile).SelectMany(m => m.Achievements.Select(a => $"{m.Id}.{a.Id}"))];
        return new { earned = book.Earned + mods.Count(book.Has), all = GameSet.All.Count + mods.Length };
    }

    private static IEnumerable<InstalledMod> On(Profile profile)
    {
        List<string> off = profile.Settings.ModsOff;
        return ModShelf.All.Where(m => m.Achievements.Length > 0 && m.Problem == null && !off.Contains(m.Folder, StringComparer.OrdinalIgnoreCase));
    }

    private static object One(AchievementBook book, string id, string title, string description, int goal, bool hidden, string? picture)
    {
        DateTime? earned = book.When(id);
        bool told = earned != null || !hidden;
        return new { title = told ? title : null, description = told ? description : null, goal, best = told ? book.Best(id, goal) : 0, earned, picture, told };
    }

    private static string? Picture(string file)
    {
        try
        {
            return new FileInfo(file) is { Exists: true, Length: < LargestPicture } ? "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(file)) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
