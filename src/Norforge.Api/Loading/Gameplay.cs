namespace Norforge.Api.Loading;

/// <summary>
/// Whether a mod changed how the game plays. All of the API that can do so calls <see cref="Change"/>: from then on, until the
/// game is started again, no achievement is earned.
/// </summary>
internal static class Gameplay
{
    /// <summary>The first mod that did; null: none.</summary>
    public static string? ChangedBy { get; private set; }

    /// <summary>The mods' code that is called now, or was last.</summary>
    public static Delegate? Running { get; set; }

    public static void Change()
    {
        if (ChangedBy != null)
            return;
        ChangedBy = Running is { } code ? ModLoader.OwnerOf(code) : "A mod";
        ModLog.Write(ChangedBy, "it changes how the game plays: no achievements until the game is started again");
    }
}
