using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Norforge.Launcher.Model;
using Norforge.Launcher.Shell;
using Photino.NET;

namespace Norforge.Launcher;

/// <summary>NorforgeLauncher [--data folder] [--game Norforge.exe] [--page file.html: the page as it would be, without a window] [--devport n] [--achievements-host http://127.0.0.1:port]</summary>
internal static partial class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        string? Option(string name) => Array.IndexOf(args, name) is >= 0 and var i && i + 1 < args.Length ? args[i + 1] : null;
        try
        {
            Folders.Set(Option("--data"), Option("--game"));
            PlayerAccount.Host = Option("--achievements-host");
            ProfileStore.Load();
            if (Option("--page") is { } file)
                WritePage(file);
            else
                Show(Option("--devport"));
            return 0;
        }
        catch (Exception e)
        {
            Log(e);
            return 1;
        }
    }

    private static void Show(string? devPort)
    {
        PhotinoWindow window = new PhotinoWindow()
            .SetLogVerbosity(0)
            .SetTitle("Norforge")
            .SetIconFile(Path.Combine(AppContext.BaseDirectory, "Icon.ico"))
            .SetUseOsDefaultSize(false)
            .SetSize(1180, 760)
            .SetMinSize(900, 620)
            .Center()
            .SetContextMenuEnabled(false)
            .SetDevToolsEnabled(devPort != null)
            .SetTemporaryFilesPath(Path.Combine(Folders.Own, "webview"));
        if (devPort != null)   // for the tests, which look at the page from outside, and not in the way
            window.SetBrowserControlInitParameters($"--remote-debugging-port={devPort}").SetMinimized(true);
        var bridge = new Bridge(
            message => window.Invoke(() => window.SendWebMessage(message)),
            (title, kind, patterns) =>
            {
                string? chosen = null;
                window.Invoke(() => chosen = window.ShowOpenFile(title, null, false, [(kind, patterns)])?.FirstOrDefault());
                return string.IsNullOrEmpty(chosen) ? null : chosen;
            });
        window.RegisterWebMessageReceivedHandler((_, message) => bridge.Receive(message));
        window.RegisterWindowCreatedHandler((_, _) =>
        {
            int dark = 1;
            if (OperatingSystem.IsWindows())
                _ = DwmSetWindowAttribute(window.WindowHandle, 20, ref dark, sizeof(int));   // the title bar
        });
        window.LoadRawString(Page());
        window.WaitForClose();
    }

    private static string Page() => Text("index.html").Replace("/*app.css*/", Text("app.css")).Replace("/*app.js*/", Text("app.js")).Replace("/*pad.js*/", Text("pad.js"));

    private static void WritePage(string file)
    {
        if (GameData.Ready)
            ModShelf.Refresh();
        string state = JsonSerializer.Serialize(new Bridge(_ => { }, (_, _, _) => null).State(), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        string picture = GameData.Picture() is { } png ? $"data:image/png;base64,{Convert.ToBase64String(png)}" : "";
        File.WriteAllText(file, Page().Replace("/*shown*/", $"window.shown = {{ state: {state}, picture: '{picture}', achievements: {JsonSerializer.Serialize(Bridge.Achievements(), new JsonSerializerOptions(JsonSerializerDefaults.Web))} }};"));
    }

    private static string Text(string name)
    {
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }

    public static void Log(Exception e)
    {
        try
        {
            File.AppendAllText(Path.Combine(Folders.Own, "launcher.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {e}{Environment.NewLine}");
        }
        catch (Exception) { }   // there is nobody left to tell
    }

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
