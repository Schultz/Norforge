namespace Norforge.Achievements;

public enum AchievementGroup { Story, Bosses, Items, Collection, Skills, Challenges, Secrets }

/// <summary>One of Norforge's own: what it is, and how the game's memory says that it is done.</summary>
/// <param name="Id">Written in the players' files: never changed.</param>
public sealed record GameAchievement(string Id, AchievementGroup Group, string Title, string Description)
{
    /// <summary>For one that is a count; else 1.</summary>
    public int Goal { get; init; } = 1;
    /// <summary>How far the game being played is; done at <see cref="Goal"/>.</summary>
    internal Func<GameWatch, int> Measure { get; init; } = _ => 0;

    /// <summary>Not told before it is earned.</summary>
    public bool Hidden => Group == AchievementGroup.Secrets;
}
