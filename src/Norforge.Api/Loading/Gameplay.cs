using System.Diagnostics;
using System.Reflection;

namespace Norforge.Api.Loading;

/// <summary>
/// Whether a mod changed how the game plays. All of the API that can do so calls <see cref="Change"/>: from then on, until the
/// game is started again, no achievement is earned.
/// </summary>
internal static class Gameplay
{
    /// <summary>The first mod that did; null: none.</summary>
    public static string? ChangedBy { get; private set; }

    public static void Change()
    {
        if (ChangedBy == null)
            FindWho();
    }

    // Once only: it is slow
    private static void FindWho()
    {
        Assembly own = typeof(Gameplay).Assembly;
        Assembly? mod = new StackTrace().GetFrames().Select(f => f.GetMethod()?.Module.Assembly)
            .FirstOrDefault(a => a != null && a != own && a.GetReferencedAssemblies().Any(r => r.Name == own.GetName().Name));
        ChangedBy = mod?.GetName().Name ?? "A mod";
        ModLog.Write(ChangedBy, "it changes how the game plays: no achievements until the game is started again");
    }
}
