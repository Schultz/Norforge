namespace Norforge.Api.Loading;

/// <summary>mods.log in the player's folder, begun again each time; also on the console.</summary>
internal static class ModLog
{
    private static StreamWriter? s_file;
    private static string? s_path;

    public static void Open(string folder)
    {
        s_file?.Dispose();
        try
        {
            Directory.CreateDirectory(folder);
            s_file = new StreamWriter(s_path = Path.GetFullPath(Path.Combine(folder, "mods.log"))) { AutoFlush = true };
        }
        catch (IOException e)   // another game has it open
        {
            s_file = null;
            Console.Error.WriteLine($"No mods.log: {e.Message}");
        }
    }

    /// <summary>All of it so far.</summary>
    public static string Read()
    {
        if (s_file == null)
            return "";
        using var text = new StreamReader(new FileStream(s_path!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
        return text.ReadToEnd();
    }

    public static void Write(string who, string text)
    {
        string line = $"[{DateTime.Now:HH:mm:ss}] {who}: {text}";
        Console.WriteLine(line);
        s_file?.WriteLine(line);
    }
}
