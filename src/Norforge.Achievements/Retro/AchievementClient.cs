using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Norforge.Achievements;

/// <param name="Progress">"3/10", or empty.</param>
/// <param name="Earned">When; null: not yet.</param>
public sealed record AchievementInfo(uint Id, string Title, string Description, int Points, string Progress, float Percent, float Rarity, DateTimeOffset? Earned,
    string Badge, string BadgeUrl, string BadgeLockedUrl);

public enum Happening { Earned, AllEarned, ProgressShown, ProgressHidden, ChallengeShown, ChallengeHidden, Refused, Disconnected, Reconnected }

public sealed record SignedIn(string Name, string DisplayName, string Token, int Points);

/// <summary>RetroAchievements said no, or was not there.</summary>
/// <param name="SignInAgain">What is kept of the account is no longer good.</param>
public sealed record Problem(string Message, bool SignInAgain);

/// <summary>
/// RetroAchievements' rc_client. Always in their casual mode, the one they allow to a game such as this. All is called, and
/// calls back, on the thread that owns it: only the requests are made elsewhere, and their answers wait for <see cref="Pump"/>.
/// </summary>
public sealed unsafe partial class AchievementClient : IDisposable
{
    /// <summary>Reads the console's memory as RetroAchievements numbers it, and says how many bytes there were.</summary>
    public delegate int MemoryReader(uint address, Span<byte> into);

    private sealed record Answer(nint Callback, nint Data, byte[] Body, int Status);

    private static readonly TimeSpan s_longest = TimeSpan.FromSeconds(30);

    private readonly MemoryReader _read;
    private readonly HttpClient _http;
    private readonly ConcurrentQueue<Answer> _answers = new();
    private readonly CancellationTokenSource _closed = new();
    private readonly GCHandle _self;
    private readonly bool _local;
    private nint _client;
    private int _waiting;

    /// <summary>What happens while playing. The text is for <see cref="Happening.Refused"/>.</summary>
    public event Action<Happening, AchievementInfo?, string>? Happened;

    /// <summary>False: Norforge was built without their library.</summary>
    public static bool Available { get; } = NativeLibrary.TryLoad("rcheevos", typeof(AchievementClient).Assembly, null, out _);

    /// <param name="host">For the checks: "http://127.0.0.1:port" in the place of RetroAchievements. No other place is taken.</param>
    public AchievementClient(MemoryReader read, string? host = null)
    {
        _read = read;
        _client = Native.rc_client_create(&OnRead, &OnCall);
        // First of all: a game such as this may not be in hardcore
        Native.rc_client_set_hardcore_enabled(_client, 0);
        _self = GCHandle.Alloc(this);
        Native.rc_client_set_userdata(_client, GCHandle.ToIntPtr(_self));
        Native.rc_client_set_event_handler(_client, &OnEvent);
        if (host != null)
        {
            if (!new Uri(host).IsLoopback)
                throw new ArgumentException("Only a server on this computer can take RetroAchievements' place", nameof(host));
            _local = true;
            Native.rc_client_set_host(_client, host);
        }
        _http = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(10) }) { Timeout = s_longest };
        _http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent());
    }

    /// <summary>Requests not answered yet, or whose answer waits for <see cref="Pump"/>.</summary>
    public int Waiting => _waiting;

    public bool Hardcore => Native.rc_client_get_hardcore_enabled(_client) != 0;

    // "Norforge/0.1.0 (Windows 10.0) rcheevos/12.5": the same for every request
    private string UserAgent()
    {
        byte* clause = stackalloc byte[64];
        Native.rc_client_get_user_agent_clause(_client, clause, 64);
        string system = OperatingSystem.IsWindows() ? "Windows" : OperatingSystem.IsMacOS() ? "macOS" : "Linux";
        return $"Norforge/{Assembly.GetExecutingAssembly().GetName().Version!.ToString(3)} ({system} {Environment.OSVersion.Version.ToString(2)}) {Text(clause)}";
    }

    public void SignIn(string name, string token, Action<SignedIn?, Problem?> done) =>
        Native.rc_client_begin_login_with_token(_client, name, token, &OnDone, Later(problem => done(problem == null ? User() : null, problem)));

    /// <summary>The password is sent once and kept nowhere: what comes back has the token to be used from then on.</summary>
    public void SignInWithPassword(string name, string password, Action<SignedIn?, Problem?> done) =>
        Native.rc_client_begin_login_with_password(_client, name, password, &OnDone, Later(problem => done(problem == null ? User() : null, problem)));

    /// <param name="hash">Of the ROM that the game's data was made from.</param>
    public void LoadGame(string hash, Action<Problem?> done) => Native.rc_client_begin_load_game(_client, hash, &OnDone, Later(done));

    /// <summary>After each frame of the game.</summary>
    public void DoFrame() => Native.rc_client_do_frame(_client);

    /// <summary>Gives the library the answers that came, and lets it do what does not wait for a frame.</summary>
    public void Pump()
    {
        while (_client != 0 && _answers.TryDequeue(out Answer? answer))
        {
            _waiting--;
            // (with a zero at the end, for a text)
            fixed (byte* body = answer.Body)
            {
                var response = new Native.Response { Body = body, Length = (nuint)answer.Body.Length - 1, Status = answer.Status };
                ((delegate* unmanaged[Cdecl]<Native.Response*, nint, void>)answer.Callback)(&response, answer.Data);
            }
        }
        if (_client != 0)
            Native.rc_client_idle(_client);
    }

    public List<AchievementInfo> All()
    {
        const int Core = 1, ByState = 0;
        var all = new List<AchievementInfo>();
        Native.AchievementList* list = Native.rc_client_create_achievement_list(_client, Core, ByState);
        if (list == null)
            return all;
        for (uint i = 0; i < list->Count; i++)
            for (uint j = 0; j < list->Buckets[i].Count; j++)
                all.Add(Info(list->Buckets[i].Achievements[j]));
        Native.rc_client_destroy_achievement_list(list);
        return all;
    }

    public void Dispose()
    {
        if (_client == 0)
            return;
        _closed.Cancel();
        nint client = _client;
        _client = 0;
        Native.rc_client_destroy(client);
        _self.Free();
        _http.Dispose();
    }

    private SignedIn? User()
    {
        Native.User* user = Native.rc_client_get_user_info(_client);
        return user == null ? null : new(Text(user->Name), Text(user->DisplayName), Text(user->Token), (int)user->CasualScore);
    }

    private static AchievementInfo Info(Native.Achievement* a) => new(a->Id, Text(a->Title), Text(a->Description), (int)a->Points, Text(a->Progress), a->Percent, a->Rarity,
        a->Unlocked != 0 ? DateTimeOffset.FromUnixTimeSeconds(a->UnlockTime) : null, Text(a->Badge), Text(a->BadgeUrl), Text(a->BadgeLockedUrl));

    private static string Text(byte* text) => Marshal.PtrToStringUTF8((nint)text) ?? "";

    // ---- What the library calls. Nothing may be thrown through it

    private static AchievementClient? Of(nint client) =>
        Native.rc_client_get_userdata(client) is var data && data != 0 ? (AchievementClient?)GCHandle.FromIntPtr(data).Target : null;

    private static nint Later(Action<Problem?> done) => GCHandle.ToIntPtr(GCHandle.Alloc(done));

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static uint OnRead(uint address, byte* into, uint count, nint client)
    {
        try
        {
            return (uint)(Of(client)?._read(address, new Span<byte>(into, (int)count)) ?? 0);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnCall(Native.Request* request, nint callback, nint data, nint client)
    {
        // It is freed after this: all is copied
        if (Of(client) is not { } self)
            return;
        self._waiting++;
        string url = Text(request->Url), post = Text(request->PostData), kind = Text(request->ContentType);
        _ = Task.Run(() => self.Send(url, post, kind, callback, data));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnDone(int result, byte* message, nint client, nint data)
    {
        GCHandle handle = GCHandle.FromIntPtr(data);
        var done = (Action<Problem?>)handle.Target!;
        handle.Free();
        try
        {
            done(result == Native.Ok ? null : new(Text(message) is { Length: > 0 } text ? text : $"error {result}",
                result is Native.InvalidCredentials or Native.ExpiredToken or Native.AccessDenied));
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Achievements: {e}");
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnEvent(Native.Event* what, nint client)
    {
        try
        {
            Happening? happening = what->Kind switch
            {
                Native.EventKind.Earned => Happening.Earned,
                Native.EventKind.GameCompleted => Happening.AllEarned,
                Native.EventKind.ProgressShown or Native.EventKind.ProgressChanged => Happening.ProgressShown,
                Native.EventKind.ProgressHidden => Happening.ProgressHidden,
                Native.EventKind.ChallengeShown => Happening.ChallengeShown,
                Native.EventKind.ChallengeHidden => Happening.ChallengeHidden,
                Native.EventKind.ServerError => Happening.Refused,
                Native.EventKind.Disconnected => Happening.Disconnected,
                Native.EventKind.Reconnected => Happening.Reconnected,
                _ => null,   // leaderboards are for hardcore
            };
            if (happening is { } h)
                Of(client)?.Happened?.Invoke(h, what->Achievement != null ? Info(what->Achievement) : null, what->Error != null ? Text(what->Error->Message) : "");
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Achievements: {e}");
        }
    }
}
