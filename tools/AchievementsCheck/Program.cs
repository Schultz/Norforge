using System.Diagnostics;
using Norforge.Achievements;

// Norforge's own achievements on a memory made up; then RetroAchievements' library, account and requests, against a server of its
// own: RetroAchievements is never asked anything.
//   AchievementsCheck              all the checks. Exit code: 0 all right, 1 not
//   AchievementsCheck serve port   only the server, for Norforge --achievements-host http://127.0.0.1:port; writes what it is asked

if (args is ["serve", var port])
{
    using var alone = new FakeServer(int.Parse(port));
    for (int told = 0; ; Thread.Sleep(50))
        lock (alone.Asked)
            for (; told < alone.Asked.Count; told++)
                if (alone.Asked[told] is var (what, parameters, agent))
                    Console.WriteLine($"{what} {string.Join(' ', parameters.Where(p => p.Key is "u" or "g" or "a" or "h" or "m" or "path").Select(p => $"{p.Key}={p.Value}"))} [{agent}]");
}

int wrong = 0;
string folder = Path.Combine(Path.GetTempPath(), $"norforge-achievements-{Environment.ProcessId}");
using var server = new FakeServer(18000 + Environment.ProcessId % 2000);
try
{
    OwnSet.Run(Path.Combine(folder, "own"), Check);
    Check("the library is there", AchievementClient.Available);
    byte[] memory = new byte[0x22000];
    var heard = new List<(Happening What, AchievementInfo? Of, string Text)>();
    AchievementClient Make()
    {
        var made = new AchievementClient((address, into) =>
        {
            int count = Math.Clamp(memory.Length - (int)address, 0, into.Length);
            memory.AsSpan((int)Math.Min(address, memory.Length), count).CopyTo(into);
            return count;
        }, server.Address);
        made.Happened += (what, of, text) => heard.Add((what, of, text));
        return made;
    }

    // Signing in
    SignedIn? user = null;
    Problem? problem = null;
    using (AchievementClient first = Make())
    {
        Check("not in hardcore", !first.Hardcore);
        Password(first, "wrong");
        Check($"a wrong password: refused ({problem?.Message})", user == null && problem is { SignInAgain: true });
        Password(first, FakeServer.Password);
        Check("the right one: a token", problem == null && user is { Name: "Tester", Token: FakeServer.Token, Points: 42 });
    }
    new Account(user!.Name, user.DisplayName, user.Token).Save(folder);
    string kept = File.ReadAllText(Path.Combine(folder, "Achievements", "account.json"));
    Check("neither the password nor the bare token is in its file", !kept.Contains(FakeServer.Password) && !(OperatingSystem.IsWindows() && kept.Contains(FakeServer.Token)));
    Account? account = Account.Load(folder);
    Check("the account read again", account == new Account("Tester", "Tester", FakeServer.Token));
    File.WriteAllText(Path.Combine(folder, "Achievements", "account.json"), kept.Replace("\"token\": \"", "\"token\": \"AAAA"));
    Check("a damaged one: not signed in", Account.Load(folder) == null);
    try
    {
        new AchievementClient((_, _) => 0, "http://example.com").Dispose();
        Check("no other server elsewhere", false);
    }
    catch (ArgumentException)
    {
        Check("no other server elsewhere", true);
    }

    // The game
    using AchievementClient client = Make();
    Token(client);
    Check("signed in with the token", problem == null && user != null);
    Load(client, "00000000000000000000000000000000");
    Check($"another ROM: no achievements ({problem?.Message})", problem is { SignInAgain: false });
    Load(client, FakeServer.Hash);
    List<AchievementInfo> all = client.All();
    Check("the game is found, with what was earned", problem == null && all.Count == FakeServer.Achievements.Length && all.Single(a => a.Earned != null).Id == 14);
    Check("words and pictures", all.First(a => a.Id == 13) is { Title: "A Matter of Time", Points: 25, Badge: "013", Rarity: > 50 and < 51 } a13 && a13.BadgeLockedUrl.EndsWith("013_lock.png"));
    Check("a picture is had", client.Download(all[0].BadgeUrl).Result is { Length: > 60 });
    Check("not from an unsafe place", client.Download("http://example.com/x.png").Result == null);

    Frames(5);
    Check("nothing earned by nothing", heard.Count == 0);
    memory[0x10] = 1;
    Frames(2);
    Check("how far it is", heard.Any(h => h.What == Happening.ProgressShown && h.Of?.Progress == "2/3"));
    Frames(1);
    Until(() => server.Of("awardachievement").Count == 1);
    Check("earned at the third frame, once", heard.Count(h => h.What == Happening.Earned) == 1 && heard.Last(h => h.What == Happening.Earned).Of!.Id == 13);
    var award = server.Of("awardachievement")[0].Parameters;
    Check("RetroAchievements is told, not in hardcore", award["a"] == "13" && award["h"] == "0");
    memory[0x20] = 9;
    Frames(3);
    Check("one that was had is not earned again", heard.Count(h => h.What == Happening.Earned) == 1);
    memory[0x20000] = 7;
    Frames(2);
    Check("the save memory comes after the work memory", heard.Last(h => h.What == Happening.Earned).Of!.Id == 15);
    Until(() => client.Waiting == 0);

    // The connection goes, and comes back
    server.Fails = true;
    memory[0x998] = 42;
    Frames(2);
    Check("earned with no server", heard.Last(h => h.What == Happening.Earned).Of!.Id == 12);
    Until(() => heard.Any(h => h.What == Happening.Disconnected));
    Check("said that it was not sent", heard.Any(h => h.What == Happening.Disconnected));
    int asked = server.Of("awardachievement").Count;
    server.Fails = false;
    Until(() => heard.Any(h => h.What == Happening.Reconnected));
    Check("sent later", heard.Any(h => h.What == Happening.Reconnected) && server.Of("awardachievement").Count > asked);

    // The token is no longer good
    server.TokenIsOld = true;
    using (AchievementClient late = Make())
        Token(late);
    Check($"an old token: sign in again ({problem?.Message})", problem is { SignInAgain: true });

    // Closed with a request on its way
    server.TokenIsOld = false;
    AchievementClient closed = Make();
    closed.SignIn("Tester", FakeServer.Token, (_, _) => Check("answered after it was closed", false));
    closed.Dispose();
    Thread.Sleep(300);
    closed.Dispose();

    // The list for the launcher
    new AchievementShelf("Tester", DateTime.Now, client.All()).Save(folder);
    Check("the list is kept", AchievementShelf.Load(folder) is { User: "Tester" } shelf && shelf.All.Count(a => a.Earned != null) == 4);
    new Account("Other", "Other", "x").Save(folder);
    Check("not for another account", AchievementShelf.Load(folder) == null);
    Account.Forget(folder);
    Check("signed out", Account.Load(folder) == null);

    // Of all that was sent
    var everything = server.Asked;
    Check("never in hardcore", everything.All(r => r.Parameters.GetValueOrDefault("h", "0") == "0"));
    Check("no leaderboard", !everything.Any(r => r.What == "submitlbentry"));
    Check("the password only to sign in with it", everything.Count(r => r.Parameters.ContainsKey("p")) == 2);
    string agent = everything[0].Agent;
    Check($"always the same name ({agent})", everything.All(r => r.Agent == agent) && System.Text.RegularExpressions.Regex.IsMatch(agent, @"^Norforge/\d+\.\d+\.\d+ \([^/()]+\) rcheevos/[\d.]+$"));

    void Password(AchievementClient c, string password) => Wait(c, done => c.SignInWithPassword("Tester", password, (u, p) => { (user, problem) = (u, p); done(); }));
    void Token(AchievementClient c) => Wait(c, done => c.SignIn("Tester", FakeServer.Token, (u, p) => { (user, problem) = (u, p); done(); }));
    void Load(AchievementClient c, string hash) => Wait(c, done => c.LoadGame(hash, p => { problem = p; done(); }));
    void Frames(int count)
    {
        for (int i = 0; i < count; i++)
        {
            client.DoFrame();
            client.Pump();
        }
    }
    void Until(Func<bool> so)
    {
        for (var time = Stopwatch.StartNew(); !so() && time.Elapsed.TotalSeconds < 15; Thread.Sleep(10))
            client.Pump();
    }
}
finally
{
    if (Directory.Exists(folder))
        Directory.Delete(folder, true);
}
Console.WriteLine(wrong == 0 ? "OK" : $"{wrong} WRONG");
return wrong == 0 ? 0 : 1;

static void Wait(AchievementClient client, Action<Action> ask)
{
    bool over = false;
    ask(() => over = true);
    for (var time = Stopwatch.StartNew(); !over; Thread.Sleep(5))
    {
        client.Pump();
        if (time.Elapsed.TotalSeconds > 20)
            throw new TimeoutException("There was no answer");
    }
}

void Check(string name, bool right)
{
    Console.WriteLine($"{(right ? "ok   " : "WRONG")} {name}");
    if (!right)
        wrong++;
}
