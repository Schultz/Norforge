using System.Diagnostics;

namespace Norforge.Launcher.Model;

/// <summary>The game while it is played from here: one at a time.</summary>
internal static class RunningGame
{
    private static readonly Lock s_lock = new();
    private static Process? s_game;

    public static Profile? Profile { get; private set; }

    /// <param name="ended">Called when it is over, from another thread; with what it said if it stopped on an error.</param>
    public static void Start(Profile profile, Action<string?> ended)
    {
        lock (s_lock)
        {
            if (s_game != null)
                throw new Refusal("The game is already running.");
            if (!File.Exists(Folders.Game))
                throw new Refusal($"The game is not where it should be: {Folders.Game}");
            if (!GameData.Ready)
                throw new Refusal("The game needs your ROM first.");
            Backups.Make(profile);
            var said = new Queue<string>();
            string[] host = PlayerAccount.Host is { } h ? ["--achievements-host", h] : [];
            var start = new ProcessStartInfo(Folders.Game, ["--data", Folders.Player, "--profile", profile.Folder, .. host])
                { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true };
            var game = new Process { StartInfo = start, EnableRaisingEvents = true };
            game.OutputDataReceived += (_, _) => { };
            game.ErrorDataReceived += (_, e) =>
            {
                lock (said)
                {
                    if (e.Data != null)
                        said.Enqueue(e.Data);
                    if (said.Count > 40)
                        said.Dequeue();
                }
            };
            game.Start();
            game.BeginErrorReadLine();
            game.BeginOutputReadLine();
            s_game = game;
            Profile = profile;
            profile.LastPlayed = DateTime.Now;
            ProfileStore.Save(profile);
            var time = Stopwatch.StartNew();
            _ = Task.Run(() =>
            {
                game.WaitForExit();
                int code = game.ExitCode;
                game.Dispose();
                lock (s_lock)
                {
                    s_game = null;
                    Profile = null;
                }
                profile.SecondsPlayed += (long)time.Elapsed.TotalSeconds;
                if (Directory.Exists(profile.Folder))
                    ProfileStore.Save(profile);
                lock (said)
                    ended(code == 0 ? null : said.Count > 0 ? string.Join('\n', said) : $"The game stopped with the code {code}.");
            });
        }
    }

    /// <summary>The files of a profile that is played are the game's.</summary>
    public static void MustNotPlay(Profile profile)
    {
        if (Profile == profile)
            MustNotPlay();
    }

    public static void MustNotPlay()
    {
        if (Profile != null)
            throw new Refusal("Close the game first.");
    }
}
