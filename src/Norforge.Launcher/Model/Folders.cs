namespace Norforge.Launcher.Model;

/// <summary>Where everything is. The player's folder is the game's own.</summary>
internal static class Folders
{
    /// <summary>The player's: the game's data, Mods, Profiles, Launcher.</summary>
    public static string Player { get; private set; } = "";
    /// <summary>The game's program.</summary>
    public static string Game { get; private set; } = "";

    public static string Mods => Path.Combine(Player, "Mods");
    public static string Profiles => Path.Combine(Player, "Profiles");
    /// <summary>The launcher's own: its state, its picture, what was deleted.</summary>
    public static string Own => Path.Combine(Player, "Launcher");
    public static string Deleted => Path.Combine(Own, "deleted");
    /// <summary>The mods that came with the game.</summary>
    public static string GameMods => Path.Combine(Path.GetDirectoryName(Game)!, "Mods");

    public static void Set(string? player, string? game)
    {
        Player = Path.GetFullPath(player ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Norforge"));
        Game = Path.GetFullPath(game ?? Path.Combine(AppContext.BaseDirectory, "..", OperatingSystem.IsWindows() ? "Norforge.exe" : "Norforge"));
        Directory.CreateDirectory(Own);
        Directory.CreateDirectory(Profiles);
    }

    /// <summary>Out of the way, never lost by a click.</summary>
    public static void Delete(string its)
    {
        Directory.CreateDirectory(Deleted);
        Directory.Move(its, Free(Path.Combine(Deleted, $"{DateTime.Now:yyyy-MM-dd HH.mm.ss} {Path.GetFileName(its)}")));   // a file too
    }

    /// <summary>The path, or with a number after it if there is something.</summary>
    public static string Free(string path)
    {
        string free = path;
        for (int i = 2; Path.Exists(free); i++)
            free = $"{path} ({i})";
        return free;
    }

    public static void Copy(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (string file in Directory.GetFiles(from))
            File.Copy(file, Path.Combine(to, Path.GetFileName(file)), true);
        foreach (string folder in Directory.GetDirectories(from))
            Copy(folder, Path.Combine(to, Path.GetFileName(folder)));
    }
}

/// <summary>Something the player can do nothing wrong about, or can put right: shown to them as it is.</summary>
internal sealed class Refusal(string message) : Exception(message);
