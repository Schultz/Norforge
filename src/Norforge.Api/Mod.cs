using System.Text.RegularExpressions;

namespace Norforge.Api;

/// <summary>
/// Base class of every mod. A mod is a C# class library in a folder of its own under Mods/; the game makes one of each
/// class that derives from this one, and calls its <see cref="Load"/> once, before the first frame.
/// <code>
/// public sealed class MyMod : Mod
/// {
///     public override string Id => "MyMod";
///     public override string Name => "My first mod";
///     public override Version Version => new(1, 0, 0);
///     public override string Author => "Me";
///     public override string Description => "Says when Samus is hurt.";
///     public override void Load(ModContext ctx) => Game.Events.SamusHurt.Subscribe(e => ctx.Log($"Ouch: {e.Amount}"));
/// }
/// </code>
/// </summary>
public abstract partial class Mod
{
    /// <summary>Letters, digits and '_', starting with a letter; unique. Its settings are kept under it: never change it.</summary>
    public abstract string Id { get; }
    /// <summary>The name shown to the player.</summary>
    public abstract string Name { get; }
    public abstract Version Version { get; }
    public abstract string Author { get; }
    /// <summary>One or two sentences.</summary>
    public abstract string Description { get; }

    /// <summary>The mods this one needs, loaded before it: "OtherMod", or "OtherMod>=1.2" for the oldest that will do.</summary>
    public virtual string[] Dependencies => [];

    /// <summary>What the player chooses for it in the launcher, each from a few choices: read with <see cref="ModContext.Choice"/>.</summary>
    public virtual ModOption[] Options => [];

    /// <summary>What the player can earn with it. Earning them never needs an account, and is not turned off by what mods change.</summary>
    public virtual ModAchievement[] Achievements => [];

    /// <summary>Its folder, log, settings and keys; set before <see cref="Load"/>.</summary>
    public ModContext Context { get; internal set; } = null!;

    /// <summary>Called once at start: subscribe to <see cref="Game.Events"/> here.</summary>
    public abstract void Load(ModContext context);

    /// <summary>Called when the game closes.</summary>
    public virtual void Unload() { }

    internal static bool IsValidId(string? id) => id != null && IdPattern().IsMatch(id);

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]{0,63}$")]
    private static partial Regex IdPattern();
}

/// <param name="Name">Its name in the mod's settings: never change it.</param>
/// <param name="Title">What the player reads.</param>
/// <param name="Choices">The first is what it is before the player chooses.</param>
public sealed record ModOption(string Name, string Title, params string[] Choices);

/// <summary>The modding API of this build of the game.</summary>
public static class ModApi
{
    public static Version Version { get; } = Short(typeof(ModApi).Assembly.GetName().Version!);

    /// <summary>The version a mod's library was built with; null: it does not use the API.</summary>
    internal static Version? BuiltWith(System.Reflection.Assembly mod) =>
        mod.GetReferencedAssemblies().FirstOrDefault(r => r.Name == typeof(ModApi).Assembly.GetName().Name)?.Version is { } v ? Short(v) : null;

    /// <summary>Why a mod built with this version cannot run here; null: it can.</summary>
    internal static string? WhyNot(Version? built) =>
        built == null ? "it was not built with Norforge's modding API"
        : built.Major > Version.Major || built.Major == Version.Major && built.Minor > Version.Minor
            ? $"it was made for a newer Norforge (modding API {built}, this game has {Version})"
        : built.Major < Version.Major ? $"it was made for an older Norforge (modding API {built}, this game has {Version})"
        : null;

    private static Version Short(Version v) => new(v.Major, v.Minor);
}
