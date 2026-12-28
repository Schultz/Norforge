using System.Text.RegularExpressions;

namespace Norforge.Api;

/// <summary>
/// An achievement of a mod's, in <see cref="Mod.Achievements"/>: listed with Norforge's own in the launcher and in the game, and
/// kept in the player's profile. The mod says when it is earned: <see cref="ModContext.Earn"/>, <see cref="ModContext.SetProgress"/>.
/// </summary>
/// <param name="Id">Letters, digits and '_', starting with a letter; its own in the mod. It is kept under it: never change it.</param>
public sealed partial record ModAchievement(string Id, string Title, string Description)
{
    /// <summary>For one that is a count: earned once <see cref="ModContext.SetProgress"/> reaches it.</summary>
    public int Goal { get; init; } = 1;
    /// <summary>What it is, is not told before it is earned.</summary>
    public bool Hidden { get; init; }
    /// <summary>A PNG in the mod's folder, square: "pictures/first.png". Null: the one for all mods.</summary>
    public string? Picture { get; init; }

    /// <summary>What is wrong with a mod's; null: nothing.</summary>
    internal static string? ProblemOf(IReadOnlyList<ModAchievement> all)
    {
        foreach (ModAchievement a in all)
            if (!Mod.IsValidId(a.Id))
                return $"the id of its achievement '{a.Id}' must be letters, digits and '_', starting with a letter";
            else if (a.Goal < 1)
                return $"the goal of its achievement {a.Id} must be 1 or more";
            else if (a.Picture is { } picture && (Path.IsPathRooted(picture) || picture.Split('/', '\\').Contains("..")))
                return $"the picture of its achievement {a.Id} must be in its folder";
        return all.GroupBy(a => a.Id).FirstOrDefault(g => g.Count() > 1) is { } twice ? $"it has two achievements {twice.Key}" : null;
    }
}
