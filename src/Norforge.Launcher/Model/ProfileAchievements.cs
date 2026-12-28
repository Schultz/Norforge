using Norforge.Achievements;

namespace Norforge.Launcher.Model;

/// <summary>Norforge's own achievements, as a profile has them: also before it was ever played.</summary>
internal static class ProfileAchievements
{
    public static object List(Profile profile)
    {
        var book = new AchievementBook(profile.Folder, false);
        return new
        {
            all = GameSet.All.Select(a =>
            {
                DateTime? earned = book.When(a.Id);
                bool told = earned != null || !a.Hidden;
                return new { group = a.Group.ToString(), title = told ? a.Title : null, description = told ? a.Description : null, a.Goal, best = book.Best(a), earned };
            }),
            pictures = Enum.GetValues<AchievementGroup>().ToDictionary(g => g.ToString(), g => "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(GameSet.PictureOf(g)))),
        };
    }

    /// <summary>For the list of the profiles.</summary>
    public static object Count(Profile profile) => new { earned = new AchievementBook(profile.Folder, false).Earned, all = GameSet.All.Count };
}
