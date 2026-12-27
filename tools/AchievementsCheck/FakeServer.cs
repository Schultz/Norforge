using System.Net;
using System.Text.Json;
using System.Web;

/// <summary>As much of RetroAchievements as rc_client asks for, on this computer: one player, one game with a few achievements.</summary>
internal sealed class FakeServer : IDisposable
{
    public const string Name = "Tester", Password = "right & proper", Token = "TOKEN123", Hash = "21f3e98df4780ee1c667b84e57d88675";

    // Of the game: on the title (state 1) for 400 frames; in the demo, playing (state 42); a count of frames; one that is had already
    public static readonly (int Id, string Title, string Text, int Points, string When)[] Achievements =
    [
        (11, "Looking at the Title", "Wait on the title screen for a while", 5, "0xH000998=1.400."),
        (12, "Sit Back and Watch", "See the first demo begin", 10, "0xH000998=42"),
        (13, "A Matter of Time", "Reach three", 25, "M:0xH000010=1.3."),
        (14, "Been There", "Earned long ago", 3, "0xH000020=9"),
        (15, "From the Save", "The first byte of the save memory", 4, "0xH020000=7"),
    ];

    private static readonly byte[] s_badge = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAEAAAABAAQMAAACQp+OdAAAABlBMVEX/yDIbXowSoXJzAAAAkklEQVR42rXRMW6DABBE0ccKyXThBuYovpl9hByJo1CmxJILLCEmBSlcUJJpdqQv7c5qmthV/sE8uz/z/YZk5ZoUKzPFDy+KiY1iJEjgnhIYlQ2mzxMrzMoCy2GMGdZDNMF24svDPo5QD+0h6qBTWug/UcGgNHAjeSApbjQUw74tWfhKipYeSR6SSDJfkjRn1/0L39U4TB1gUg8AAAAASUVORK5CYII=");

    private readonly HttpListener _listener = new();
    public readonly string Address;
    /// <summary>What was asked, with its parameters.</summary>
    public readonly List<(string What, Dictionary<string, string> Parameters, string Agent)> Asked = [];
    public bool Fails { get; set; }
    public bool TokenIsOld { get; set; }

    public FakeServer(int port)
    {
        Address = $"http://127.0.0.1:{port}";
        _listener.Prefixes.Add(Address + "/");
        _listener.Start();
        _ = Task.Run(Serve);
    }

    public List<(string What, Dictionary<string, string> Parameters, string Agent)> Of(string what)
    {
        lock (Asked)
            return [.. Asked.Where(a => a.What == what)];
    }

    private async Task Serve()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception)
            {
                return;
            }
            try
            {
                Answer(context);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"server: {e.Message}");
            }
            context.Response.Close();
        }
    }

    private void Answer(HttpListenerContext context)
    {
        string path = context.Request.Url!.AbsolutePath, agent = context.Request.UserAgent ?? "";
        if (path == "/control")
        {
            Fails = context.Request.QueryString["fails"] == "1";
            return;
        }
        if (path.StartsWith("/Badge"))
        {
            lock (Asked)
                Asked.Add(("badge", new() { ["path"] = path }, agent));
            context.Response.OutputStream.Write(s_badge);
            return;
        }
        using var reader = new StreamReader(context.Request.InputStream);
        var given = HttpUtility.ParseQueryString(context.Request.Url.Query + "&" + reader.ReadToEnd());
        var parameters = given.AllKeys.Where(k => k != null).ToDictionary(k => k!, k => given[k]!);
        string what = parameters.GetValueOrDefault("r", "?");
        lock (Asked)
            Asked.Add((what, parameters, agent));
        if (Fails)
        {
            context.Response.StatusCode = 503;
            return;
        }
        bool known = what == "login2" && parameters.TryGetValue("p", out string? password) ? password == Password
            : parameters.GetValueOrDefault("t") == Token && !TokenIsOld;
        if (parameters.GetValueOrDefault("u") != Name || !known)
        {
            context.Response.StatusCode = 401;
            Write(new { Success = false, Error = what == "login2" && !TokenIsOld ? "Invalid user/password combination." : "The access token has expired. Please log in again.",
                Code = TokenIsOld ? "expired_token" : "invalid_credentials", Status = 401 });
            return;
        }
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Write(what switch
        {
            "login2" => new { Success = true, User = "Tester", AvatarUrl = Address + "/UserPic/x.png", Token, Score = 100, SoftcoreScore = 42, Messages = 0, Permissions = 1, AccountType = "Registered" },
            "achievementsets" => parameters.GetValueOrDefault("m") != Hash ? new { Success = false, Error = "Unknown game" } : new
            {
                Success = true, GameId = 77, Title = "Super Metroid", ConsoleId = 3, ImageIconUrl = Address + "/Images/1.png", RichPresencePatch = "",
                Sets = new[]
                {
                    new
                    {
                        AchievementSetId = 5, GameId = 77, Title = (string?)null, Type = "core", ImageIconUrl = Address + "/Images/1.png",
                        Achievements = Achievements.Select(a => new
                        {
                            ID = a.Id, a.Title, Description = a.Text, Flags = 3, a.Points, MemAddr = a.When, Author = "x", BadgeName = $"0{a.Id}", Created = 1700000000, Modified = 1700000000,
                            Rarity = 50.5, RarityHardcore = 20.1, Type = (string?)null, BadgeURL = $"{Address}/Badge/0{a.Id}.png", BadgeLockedURL = $"{Address}/Badge/0{a.Id}_lock.png",
                        }),
                        Leaderboards = new[] { new { ID = 1, Title = "Fast", Description = "x", Mem = "STA:0xH000010=1::CAN:0=1::SUB:0xH000010=2::VAL:0xH000011", Format = "VALUE", LowerIsBetter = false, Hidden = false } },
                    },
                },
            },
            "startsession" => new { Success = true, Unlocks = new[] { new { ID = 14, When = now - 86400 } }, HardcoreUnlocks = Array.Empty<object>(), ServerNow = now },
            "awardachievement" => new { Success = true, Score = 100, SoftcoreScore = 50, AchievementID = int.Parse(parameters["a"]), AchievementsRemaining = 3 },
            _ => new { Success = true },
        });

        void Write(object body)
        {
            context.Response.ContentType = "application/json";
            context.Response.OutputStream.Write(JsonSerializer.SerializeToUtf8Bytes(body));
        }
    }

    public void Dispose() => _listener.Close();
}
