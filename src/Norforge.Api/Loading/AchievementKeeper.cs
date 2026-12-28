namespace Norforge.Api.Loading;

/// <summary>Keeps what the mods' achievements come to, in the player's profile.</summary>
internal interface IAchievementKeeper
{
    void Reach(Mod mod, ModAchievement achievement, int count);
    bool HasEarned(Mod mod, ModAchievement achievement);
    int Best(Mod mod, ModAchievement achievement);
}
