using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Norforge.Api;
using Norforge.Api.Loading;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>
/// What is needed to see a fault again, in one .zip that the player sends or not: all the buttons since the game started, with the save it began with
/// (<see cref="RecordedRun"/>), the picture, the mods and their log. Nothing of the ROM, no account, and not where the player's files are.
/// </summary>
internal static class Report
{
    public const string Folder = "Reports";

    /// <param name="picture">A .png; null: none could be made.</param>
    /// <returns>The file.</returns>
    public static string Write(RecordedRun run, string about, string log, Func<byte[]>? picture)
    {
        string file = FreeName(Folder, ".zip"), making = file + ".new";
        using (ZipArchive zip = ZipFile.Open(making, ZipArchiveMode.Create))
        {
            Text("about.txt", about);
            Text("mods.log", log);
            using (var to = new StreamWriter(zip.CreateEntry("fault.run").Open()))
                run.Write(to);
            if (run.Save != null)
                Bytes("fault.srm", run.Save);
            if (picture != null)
                Bytes("picture.png", picture());

            void Text(string name, string text) => Bytes(name, Encoding.UTF8.GetBytes(WithoutPlayer(text)));
            void Bytes(string name, byte[] data)
            {
                using Stream to = zip.CreateEntry(name).Open();
                to.Write(data);
            }
        }
        File.Move(making, file);
        return file;
    }

    /// <summary>In the current folder, the player's: by the time, and a number if there is one of that second.</summary>
    public static string FreeName(string folder, string kind)
    {
        Directory.CreateDirectory(folder);
        string name = Path.GetFullPath(Path.Combine(folder, DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss", System.Globalization.CultureInfo.InvariantCulture))), free = name + kind;
        for (int i = 2; File.Exists(free); i++)
            free = $"{name} ({i}){kind}";
        return free;
    }

    // Their folder has their name in it
    private static string WithoutPlayer(string text)
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return home.Length < 4 ? text : text.Replace(home, "~", StringComparison.OrdinalIgnoreCase).Replace(home.Replace('\\', '/'), "~", StringComparison.OrdinalIgnoreCase);
    }

    public static string About(RecordedRun run, Settings settings, string graphics, string window, Exception? stoppedOn)
    {
        var text = new StringBuilder();
        text.Append($"Norforge {typeof(Report).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}\n");
        text.Append($"{RuntimeInformation.OSDescription}, {RuntimeInformation.ProcessArchitecture}, {Environment.ProcessorCount} processors, {graphics}\n");
        text.Append($"Window {window}, widescreen {OnOff(settings.Widescreen)}, HD {OnOff(settings.Hd)}, enemies in the wide picture {OnOff(settings.WideGame)}\n");
        text.Append($"Mods: {(ModLoader.Loaded.Count == 0 ? "none" : string.Join(", ", ModLoader.Loaded.Select(m => $"{m.Id} {m.Version}")))}\n");
        if (Rtl.Assets?.Patch is { } patch)
            text.Append($"Patch: {patch.Name} (the ROM it makes: MD5 {Rtl.Assets.RomHash}). The run needs it too\n");
        if (Gameplay.ChangedBy is { } mod)
            text.Append($"{mod} changed how the game plays: the run needs it too\n");
        text.Append($"{run.Frames} frames since the start, {TimeSpan.FromSeconds(run.Frames / 60):hh\\:mm\\:ss}\n");
        text.Append($"{Game.Step}, room {Game.Room.Id:X4} ({Game.Room.Area}), Samus at {Game.Samus.X}, {Game.Samus.Y}, energy {Game.Samus.Health}\n");
        text.Append($"Items: {Game.Samus.Items}\nBeams: {Game.Samus.Beams}\n");
        if (stoppedOn != null)
            text.Append($"\nThe game stopped on this error:\n{stoppedOn}\n");
        text.Append("\nTo see it: Norforge --run <this .zip> --shot picture.png --size 1280x720, or play_run of tools/PlayMcp\n");
        return text.ToString();
        static string OnOff(bool on) => on ? "on" : "off";
    }
}
