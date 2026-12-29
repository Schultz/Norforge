using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Norforge.Launcher.Model;

/// <summary>
/// A newer Norforge put in the place of this one. The address (UpdateAddress in Release.props; empty: nothing is ever asked) has the
/// SHA256SUMS.txt and the .zip that tools/package.ps1 makes: the list says which version there is and what its file must be.
/// The new one is downloaded beside the program, checked, started once to see that it runs here, and only then are the files changed one
/// for the other: those that files.txt names, never one that the player put there. If anything fails, all is as before.
/// Only for a copy made by tools/package.ps1: a build of the source has no files.txt.
/// </summary>
internal static partial class Updates
{
    public const string FileList = "files.txt";
    private const string Launcher = "Launcher/NorforgeLauncher.exe", Unchanged = " Nothing was changed.";
    private const int MostList = 64 << 10;
    private const long MostZip = 600L << 20, MostUnpacked = 2L << 30;

    private static readonly HttpClient s_http = MakeClient();
    private static string s_address = "", s_program = "";
    private static CancellationTokenSource? s_stop;

    public static Version Current { get; } = Three(Assembly.GetExecutingAssembly().GetName().Version!);
    /// <summary>The newest there is, when it is newer than this one.</summary>
    public static Version? Newer { get; private set; }
    /// <summary>Null: not yet; false: the address did not answer.</summary>
    public static bool? Looked { get; private set; }
    /// <summary>This copy can be updated, and knows where from.</summary>
    public static bool Possible => s_address.Length > 0 && File.Exists(Path.Combine(s_program, FileList));

    private static string Work => Path.Combine(s_program, ".update");
    private static string Done => Path.Combine(Work, "done");

    /// <param name="address">Null: the setting's.</param>
    /// <param name="program">The folder of Norforge.exe; null: this launcher's.</param>
    public static void Set(string? address, string? program = null)
    {
        address ??= Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == "UpdateAddress").Value ?? "";
        s_address = address.Length == 0 || address.EndsWith('/') ? address : address + "/";
        s_program = Path.TrimEndingDirectorySeparator(Path.GetFullPath(program ?? Path.Combine(AppContext.BaseDirectory, "..")));
        Newer = null;
        Looked = null;
    }

    // ---- Looking for it

    /// <summary>When the launcher starts: whatever happens, nobody is disturbed.</summary>
    public static void LookQuietly()
    {
        try
        {
            Look();
        }
        catch (Refusal) { }
    }

    public static void Look()
    {
        if (!Possible)
            throw new Refusal("This Norforge does not look for updates.");
        (Version Version, string Sum)? last;
        try
        {
            last = Last(CancellationToken.None);
        }
        catch (Exception e) when (IsOfTheWay(e))
        {
            Looked = false;
            throw new Refusal("Could not look for updates. Try again later.");
        }
        Newer = last?.Version > Current ? last.Value.Version : null;
        Looked = true;
    }

    // The newest in the address's list, with its SHA-256
    private static (Version Version, string Sum)? Last(CancellationToken stop)
    {
        using var late = CancellationTokenSource.CreateLinkedTokenSource(stop);
        late.CancelAfter(TimeSpan.FromSeconds(20));
        using HttpResponseMessage answer = Get("SHA256SUMS.txt", MostList, late.Token);
        using Stream body = answer.Content.ReadAsStream(late.Token);
        using var list = new MemoryStream();
        Copy(body, list, MostList, late.Token);
        (Version Version, string Sum)? last = null;
        foreach (Match line in ListLine().Matches(System.Text.Encoding.UTF8.GetString(list.ToArray())))
            if (Version.TryParse(line.Groups[2].Value, out Version? version) && (last == null || version > last.Value.Version))
                last = (version, line.Groups[1].Value);
        return last;
    }

    [GeneratedRegex(@"^([0-9A-Fa-f]{64}) [ *]Norforge-(\d{1,5}\.\d{1,5}\.\d{1,5})-win-x64\.zip\r?$", RegexOptions.Multiline)]
    private static partial Regex ListLine();

    // ---- Putting it in place

    /// <summary>The newest in the place of this one, and started: this launcher has to close then.</summary>
    /// <param name="progress">Of the download, from 0 to 1.</param>
    /// <param name="arguments">Those of this launcher, for the next one.</param>
    public static void Install(Action<double> progress, IEnumerable<string> arguments)
    {
        if (!Possible)
            throw new Refusal("This Norforge cannot update itself.");
        using var stop = new CancellationTokenSource();
        s_stop = stop;
        string failed = "Norforge's folder cannot be written to.";
        try
        {
            MustBeClosed();
            Clean();
            Directory.CreateDirectory(Work);
            File.Delete(Done);
            failed = "The new version could not be downloaded. Try again later.";
            (Version version, string sum) = Last(stop.Token) ?? throw new Refusal("There is no version to download." + Unchanged);
            if (version <= Current)
                throw new Refusal("This is the newest version.");
            string name = $"Norforge-{version}-win-x64.zip", zip = Path.Combine(Work, name), made = Path.Combine(Work, "new");
            if (!string.Equals(Download(name, zip, progress, stop.Token), sum, StringComparison.OrdinalIgnoreCase))
                throw new Refusal("The file received is not the right one. Try again later." + Unchanged);

            failed = "The new version could not be unpacked. The disk may be full.";
            using (ZipArchive files = ZipFile.OpenRead(zip))
            {
                if (files.Entries.Sum(e => e.Length) > MostUnpacked)
                    throw new InvalidDataException("Too large");
                files.ExtractToDirectory(made);   // refuses a path that leads out of it
            }
            string from = Path.Combine(made, "Norforge");
            if (!File.Exists(Path.Combine(from, FileList)) || !Runs(Path.Combine(from, Launcher), version))
                throw new Refusal("The new version does not start on this computer." + Unchanged);

            stop.Token.ThrowIfCancellationRequested();
            MustBeClosed();   // opened in the meantime
            failed = "The new version could not be put in place. Another program may be using Norforge's files.";
            Swap(from, s_program, Folders.Free(Path.Combine(Work, "old")));
            File.WriteAllText(Done, "");
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            throw new Refusal("The update was cancelled." + Unchanged);
        }
        catch (Exception e) when (IsOfTheWay(e))
        {
            Program.Log(e);
            throw new Refusal(failed + Unchanged);
        }
        finally
        {
            s_stop = null;
            if (!File.Exists(Done))
                Clean();
        }

        try
        {
            string launcher = Path.Combine(s_program, Launcher);
            Process.Start(new ProcessStartInfo(launcher, [.. arguments, "--updated", $"{Environment.ProcessId}"]) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(launcher) })?.Dispose();
        }
        catch (System.ComponentModel.Win32Exception e)
        {
            Program.Log(e);
            throw new Refusal("The new version is installed, but did not start. Close the launcher, then open it again.");
        }
    }

    /// <summary>A download under way is given up. From any thread.</summary>
    public static void Cancel()
    {
        try
        {
            s_stop?.Cancel();
        }
        catch (ObjectDisposedException) { }   // just over
    }

    // What a network or a disk does: not a fault of the launcher's
    private static bool IsOfTheWay(Exception e) => e is HttpRequestException or IOException or UnauthorizedAccessException or InvalidDataException or OperationCanceledException;

    private static void MustBeClosed()
    {
        string folder = s_program + Path.DirectorySeparatorChar;
        foreach (string name in new[] { "Norforge", "NorforgeLauncher" })
            foreach (Process process in Process.GetProcessesByName(name))
                using (process)
                    if (process.Id != Environment.ProcessId && FileOf(process)?.StartsWith(folder, StringComparison.OrdinalIgnoreCase) == true)
                        throw new Refusal(name == "Norforge" ? "Close the game first." : "Close the other launcher first.");
    }

    private static string? FileOf(Process process)
    {
        try
        {
            return process.MainModule?.FileName;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return null;   // another user's, or over
        }
    }

    // It says its version and ends, from where it was unpacked
    private static bool Runs(string launcher, Version version)
    {
        try
        {
            using Process process = Process.Start(new ProcessStartInfo(launcher, ["--version"]) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })!;
            Task<string> said = process.StandardOutput.ReadToEndAsync();
            if (process.WaitForExit(30000))
                return said.Wait(2000) && said.Result.Trim() == version.ToString();
            process.Kill(true);
            process.WaitForExit(5000);
        }
        catch (System.ComponentModel.Win32Exception) { }   // no program, or not for this computer
        return false;
    }

    /// <summary>The files of a version changed for those of another, by moving them on the same disk. When one cannot be, all go back.</summary>
    /// <param name="old">Where those of before go.</param>
    private static void Swap(string from, string to, string old)
    {
        string[] had = Listed(to), come = [.. Directory.GetFiles(from, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(from, f))];
        var moved = new List<(string From, string To)>();
        void Move(string a, string b)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(b)!);
            File.Move(a, b);   // of one that runs too: Windows lets it change its name
            moved.Add((a, b));
        }
        try
        {
            foreach (string name in come)
            {
                if (File.Exists(Path.Combine(to, name)))
                    Move(Path.Combine(to, name), Path.Combine(old, name));
                Move(Path.Combine(from, name), Path.Combine(to, name));
            }
            foreach (string name in had.Except(come, StringComparer.OrdinalIgnoreCase))
                if (File.Exists(Path.Combine(to, name)))
                    Move(Path.Combine(to, name), Path.Combine(old, name));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            bool all = true;
            foreach (var (a, b) in Enumerable.Reverse(moved))
                all &= Back(b, a);
            if (all)
                throw;
            Program.Log(e);
            throw new Refusal($"The new version could not be put in place, nor all of this one put back. Its files are in {old}.");
        }

        // One of the player's that had the name of a new file is theirs still
        foreach (string name in come.Except(had, StringComparer.OrdinalIgnoreCase).Where(n => File.Exists(Path.Combine(old, n))))
        {
            string kept = Path.Combine(Folders.Deleted, $"{DateTime.Now:yyyy-MM-dd HH.mm.ss} update", name);
            Directory.CreateDirectory(Path.GetDirectoryName(kept)!);
            File.Copy(Path.Combine(old, name), kept, true);
        }
        foreach (string folder in had.Select(n => Path.GetDirectoryName(n)!).Where(f => f.Length > 0).Distinct().OrderByDescending(f => f.Length).Select(f => Path.Combine(to, f)))
            if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                Directory.Delete(folder);
    }

    private static bool Back(string from, string to)
    {
        for (int i = 0; i < 10; i++)
        {
            try
            {
                File.Move(from, to);
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Thread.Sleep(100);
            }
        }
        return false;
    }

    // What came with the version that is in a folder
    private static string[] Listed(string folder) =>
        [.. File.ReadAllLines(Path.Combine(folder, FileList)).Where(n => n.Length > 0).Select(n => Path.GetFullPath(Path.Combine(folder, n)))
            .Where(f => f.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)).Select(f => Path.GetRelativePath(folder, f))];

    // ---- After it

    /// <summary>When the launcher starts: the one before is waited for, then what an update left goes.</summary>
    /// <param name="before">The launcher that made the update; null: there was none.</param>
    public static void AfterStart(string? before)
    {
        if (int.TryParse(before, out int id))
            try
            {
                using Process launcher = Process.GetProcessById(id);
                if (launcher.ProcessName == "NorforgeLauncher")
                    launcher.WaitForExit(15000);   // it holds the web view's files
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { }   // closed already
        if (Directory.Exists(Work))
            Task.Run(() =>
            {
                try
                {
                    MustBeClosed();   // another launcher may be at it
                    Clean();
                }
                catch (Refusal) { }
            });
    }

    // Files that could not be put back stay: they are all there is of this version
    private static void Clean()
    {
        if (!Directory.Exists(Work))
            return;
        try
        {
            bool done = File.Exists(Done);
            foreach (string folder in Directory.GetDirectories(Work))
                if (done || !Path.GetFileName(folder).StartsWith("old") || !Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Any())
                    Directory.Delete(folder, true);
            foreach (string file in Directory.GetFiles(Work).OrderBy(f => f == Done))
                File.Delete(file);
            if (!Directory.EnumerateFileSystemEntries(Work).Any())
                Directory.Delete(Work);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }   // the next time
    }

    // ---- The network

    private static HttpClient MakeClient()
    {
        // https never leads to http: .NET does not follow that
        var http = new HttpClient(new SocketsHttpHandler { ConnectTimeout = TimeSpan.FromSeconds(10), MaxAutomaticRedirections = 5, UseCookies = false }) { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(new ProductHeaderValue("NorforgeLauncher")));
        return http;
    }

    private static HttpResponseMessage Get(string name, long most, CancellationToken stop)
    {
        if (!Uri.TryCreate(s_address + name, UriKind.Absolute, out Uri? address) || address.Scheme != Uri.UriSchemeHttps && !(address.Scheme == Uri.UriSchemeHttp && address.Host == "127.0.0.1"))
            throw new HttpRequestException($"Not an https address: {s_address}");
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        HttpResponseMessage answer = s_http.Send(request, HttpCompletionOption.ResponseHeadersRead, stop);
        try
        {
            answer.EnsureSuccessStatusCode();
            return answer.Content.Headers.ContentLength > most ? throw new InvalidDataException($"{name} is too large") : answer;
        }
        catch (Exception)
        {
            answer.Dispose();
            throw;
        }
    }

    /// <returns>Its SHA-256.</returns>
    private static string Download(string name, string to, Action<double> progress, CancellationToken stop)
    {
        // Slow is all right, silent for half a minute is not
        using var silent = CancellationTokenSource.CreateLinkedTokenSource(stop);
        silent.CancelAfter(TimeSpan.FromSeconds(30));
        using HttpResponseMessage answer = Get(name, MostZip, silent.Token);
        using Stream body = answer.Content.ReadAsStream(silent.Token);
        using FileStream file = File.Create(to);
        using var sum = SHA256.Create();
        using (var summed = new CryptoStream(file, sum, CryptoStreamMode.Write, true))
            Copy(body, summed, MostZip, silent.Token, got =>
            {
                silent.CancelAfter(TimeSpan.FromSeconds(30));
                if (answer.Content.Headers.ContentLength is > 0 and { } all)
                    progress(Math.Min(1, (double)got / all));
            });
        return Convert.ToHexString(sum.Hash!);
    }

    private static void Copy(Stream from, Stream to, long most, CancellationToken stop, Action<long>? told = null)
    {
        byte[] some = new byte[1 << 16];
        long all = 0;
        // (asynchronous: a read that waits for ever can be given up)
        while (from.ReadAsync(some, stop).AsTask().GetAwaiter().GetResult() is > 0 and var n)
        {
            if ((all += n) > most)
                throw new InvalidDataException("Too large");
            to.Write(some, 0, n);
            told?.Invoke(all);
        }
    }

    private static Version Three(Version v) => new(v.Major, v.Minor, v.Build);
}
