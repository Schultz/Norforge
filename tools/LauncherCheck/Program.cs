using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Nodes;
using Norforge.Launcher.Model;
using Norforge.Launcher.Shell;

// Every request of the launcher's page, sent to its bridge as the page does, in a new folder; and what is on the disk after.
//   LauncherCheck <Norforge.exe> <rom>
// Exit code: 0 all right, 1 not.

// Started by the launcher in the game's place
if (args.Contains("--profile"))
{
    string profile = args[Array.IndexOf(args, "--profile") + 1];
    File.WriteAllText(Path.Combine(profile, "played.txt"), string.Join('\n', args));
    Thread.Sleep(700);
    if (!File.Exists(Path.Combine(profile, "crash.txt")))
        return 0;
    Console.Error.WriteLine("Unhandled exception: of the check");
    return 3;
}

string game = Path.GetFullPath(args[0]), rom = args[1], folder = Path.Combine(Path.GetTempPath(), $"norforge-check-{Environment.ProcessId}");
int wrong = 0, id = 0;
var sent = new BlockingCollection<JsonNode>();
string? chosenFile = null;
Directory.CreateDirectory(Path.Combine(folder, "saves"));
try
{
    byte[] save = MakeSave();
    File.WriteAllBytes(Path.Combine(folder, "saves", "sm.srm"), save);
    Folders.Set(folder, game);
    ProfileStore.Load();

    JsonNode state = Ask("start");
    Check("starts with no data, one profile", !(bool)state["ready"]! && state["profiles"]!.AsArray().Count == 1);
    JsonNode slot = state["profiles"]![0]!["saves"]![0]!;
    Check("the saves of before are in it, read right", (int)slot["maxEnergy"]! == 899 && (int)slot["percent"]! == 58 && (string)slot["area"]! == "Norfair" && (int)slot["hours"]! == 4);
    Check("a slot with a wrong sum is empty", state["profiles"]![0]!["saves"]![1] == null && state["profiles"]![0]!["saves"]![2] == null);
    Check("the game's mod is listed, on", state["mods"]!.AsArray().Any(m => (string)m!["folder"]! == "DynamicLights" && (bool)m["on"]! && (bool)m["ofTheGame"]!));
    Refused("no game without the ROM", "play");

    // The ROM
    Refused("a file that is no ROM", "drop", new { name = "x.sfc", data = "AAAA" });
    Refused("a name that leads elsewhere", "drop", new { name = "../x.zip", data = "AAAA" });
    Refused("a file of another kind", "drop", new { name = "x.txt", data = "AAAA" });
    chosenFile = null;
    Check("no file chosen: nothing", !(bool)Ask("chooseRom")["ready"]!);
    state = Ask("drop", new { name = "game.smc", data = Convert.ToBase64String(File.ReadAllBytes(rom)) });
    Check("the ROM dropped makes the data", (bool)state["ready"]! && File.Exists(Path.Combine(folder, "supermetroid_assets.dat")));
    Check("no copy of the ROM stays", !Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Any(f => new FileInfo(f).Length >= 0x300000));
    File.Delete(Path.Combine(folder, "supermetroid_assets.dat"));
    chosenFile = rom;
    Check("the ROM chosen too", (bool)Ask("chooseRom")["ready"]!);

    // Profiles
    string first = (string)state["chosen"]!;
    state = Ask("newProfile", new { name = "  ../Été: 100%?  " });
    string second = (string)state["chosen"]!;
    Check("a new profile is chosen, its folder inside", second != first && Path.GetDirectoryName(Path.GetFullPath(Path.Combine(Folders.Profiles, second))) == Folders.Profiles && Directory.Exists(Path.Combine(Folders.Profiles, second)));
    Check("with its name whole, no saves", (string)Of(state, second)["name"]! == "../Été: 100%?" && Of(state, second)["saves"]![0] == null);
    Refused("a name of spaces", "newProfile", new { name = "   " });
    Refused("a long name", "rename", new { profile = first, name = new string('a', 41) });
    Refused("a profile that is not there", "choose", new { profile = "../.." });
    Ask("option", new { name = "hd", value = false });
    Ask("option", new { name = "volume", value = 250 });
    state = Ask("mod", new { folder = "dynamiclights", on = false });
    Check("options and a mod off are kept", !(bool)state["options"]!["hd"]! && (int)state["options"]!["volume"]! == 100 && !(bool)state["mods"]!.AsArray().First(m => (string)m!["folder"]! == "DynamicLights")!["on"]!);
    state = Ask("duplicate", new { profile = second });
    string third = (string)state["chosen"]!;
    Check("a copy has them", !(bool)state["options"]!["hd"]! && !(bool)state["mods"]!.AsArray().First(m => (string)m!["folder"]! == "DynamicLights")!["on"]!);
    state = Ask("choose", new { profile = first });
    Check("another profile has its own", (bool)state["options"]!["hd"]! && (bool)state["mods"]!.AsArray().First(m => (string)m!["folder"]! == "DynamicLights")!["on"]!);
    Refused("an option there is not", "option", new { name = "speed", value = true });

    // Norforge's own achievements: with no account, and before a game was played
    {
        JsonNode own = Send("achievements", null)["achievements"]!["own"]!;
        int count = own["all"]!.AsArray().Count;
        Check($"{count} achievements of its own, none earned", count > 50 && own["all"]!.AsArray().All(a => a!["earned"] == null));
        Check("the secret ones are not told", own["all"]!.AsArray().Where(a => (string?)a!["group"] == "Secrets").All(a => a!["title"] == null && a["description"] == null));
        Check("a picture for each group", own["all"]!.AsArray().All(a => own["pictures"]![(string)a!["group"]!] != null));
        string book = Path.Combine(ProfileStore.Chosen.Folder, "achievements.json");
        File.WriteAllText(book, """{ "earned": { "kraid": "2026-12-01T10:00:00" }, "best": { "energy_7": 3 } }""");
        own = Send("achievements", null)["achievements"]!["own"]!;
        Check("one earned, and how far another is", own["all"]!.AsArray().Count(a => a!["earned"] != null) == 1 && own["all"]!.AsArray().Any(a => (int)a!["best"]! == 3 && (int)a["goal"]! == 7));
        string was = ProfileStore.Chosen.Id;
        state = Ask("newProfile", new { name = "Achieved nothing" });
        string other = (string)state["profiles"]!.AsArray().First(p => (string?)p!["name"] == "Achieved nothing")!["id"]!;
        Check("counted for each profile", (int)state["profiles"]!.AsArray().First(p => (string?)p!["id"] == was)!["achievements"]!["earned"]! == 1 && (int)state["profiles"]!.AsArray().First(p => (string?)p!["id"] == other)!["achievements"]!["earned"]! == 0);
        Ask("choose", new { profile = was });
        Ask("deleteProfile", new { profile = other });
        File.Delete(book);
        Directory.Delete(Folders.Deleted, true);
        Check("off for a profile, RetroAchievements still on", Ask("option", new { name = "achievements", value = false })["options"] is { } o && !(bool)o["achievements"]! && (bool)o["retroAchievements"]!);
        Ask("option", new { name = "achievements", value = true });
    }

    // RetroAchievements: a server of the check's own
    using (var server = new FakeServer(18000 + Environment.ProcessId % 2000))
    {
        PlayerAccount.Host = server.Address;
        Check("not signed in", (bool)state["retro"]!["possible"]! && state["retro"]!["user"] == null);
        Refused("a wrong password", "signIn", new { name = "Tester", password = "x" });
        Refused("no password", "signIn", new { name = "Tester", password = "" });
        state = Ask("signIn", new { name = " Tester ", password = FakeServer.Password });
        Check("signed in", (string?)state["retro"]!["user"] == "Tester");
        Check("the password is nowhere", !Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Where(f => new FileInfo(f).Length < 1 << 20).Any(f => File.ReadAllText(f).Contains(FakeServer.Password)));
        Check("no list before it was played", Send("achievements", null)["achievements"]!["retro"] == null);
        new Norforge.Achievements.AchievementShelf("Tester", DateTime.Now, [new(1, "One", "x", 5, "", 0, 10, DateTimeOffset.Now, "001", "", "")]).Save(folder);
        Check("then there is", (string?)Send("achievements", null)["achievements"]?["retro"]?["all"]?[0]?["title"] == "One");
        Check("off for a profile", !(bool)Ask("option", new { name = "retroAchievements", value = false })["options"]!["retroAchievements"]!);
        Ask("option", new { name = "retroAchievements", value = true });
        state = Ask("signOut");
        Check("signed out, nothing left", state["retro"]!["user"] == null && Send("achievements", null)["achievements"]!["retro"] == null);
        PlayerAccount.Host = "http://127.0.0.1:1";
        Refused("a server that is not there", "signIn", new { name = "Tester", password = "x" });
        PlayerAccount.Host = null;
    }

    // A mod's own settings
    string Icons() => (string)state["mods"]!.AsArray().First(m => (string)m!["folder"]! == "ButtonPrompts")!["options"]![0]!["value"]!;
    Check("a mod's setting, as it comes", Icons() == "Xbox");
    string modSettings = Path.Combine(Folders.Profiles, first, "ModSettings", "ButtonPrompts", "settings.json");
    Directory.CreateDirectory(Path.GetDirectoryName(modSettings)!);
    File.WriteAllText(modSettings, """{ "other": 5 }""");
    state = Ask("modOption", new { folder = "ButtonPrompts", name = "style", value = "PlayStation" });
    Check("chosen, the rest of its file kept", Icons() == "PlayStation" && File.ReadAllText(modSettings).Contains("\"other\": 5"));
    Refused("a choice there is not", "modOption", new { folder = "ButtonPrompts", name = "style", value = "Sega" });
    Refused("a setting there is not", "modOption", new { folder = "ButtonPrompts", name = "../x", value = "Xbox" });
    File.WriteAllText(modSettings, "{ broken");
    Check("a broken file: as it comes", (string)(state = Ask("start"))["mods"]!.AsArray().First(m => (string)m!["folder"]! == "ButtonPrompts")!["options"]![0]!["value"]! == "Xbox");

    // Controls: of the first profile
    string Set(string name, bool pad) => (string)state["controls"]!.AsArray().First(c => (string)c!["name"]! == name)![pad ? "pad" : "key"]!;
    Check("the controls are as they come", Set("A", false) == "X" && Set("A", true) == "B" && Set("FastForward", true) == "");
    state = Ask("control", new { name = "A", pad = false, value = "Space" });
    Check("a key chosen, the controller as before", Set("A", false) == "Space" && Set("A", true) == "B");
    state = Ask("control", new { name = "A", pad = false, value = "Z" });
    Check("one that another had: exchanged", Set("A", false) == "Z" && Set("B", false) == "Space");
    state = Ask("control", new { name = "FastForward", pad = true, value = "Y" });
    Check("exchanged with none", Set("FastForward", true) == "Y" && Set("X", true) == "");
    state = Ask("control", new { name = "L", pad = false, value = "" });
    Check("none", Set("L", false) == "");
    Refused("a key there is not", "control", new { name = "A", pad = false, value = "LeftWindows" });
    Refused("a controller's button as a key", "control", new { name = "A", pad = false, value = "LeftShoulder" });
    Refused("a control there is not", "control", new { name = "Fly", pad = false, value = "Z" });
    state = Ask("choose", new { profile = second });
    Check("another profile has its own controls", Set("A", false) == "X");
    state = Ask("choose", new { profile = first });
    Check("kept", Set("A", false) == "Z" && Set("B", false) == "Space" && Set("L", false) == "" && (bool)state["options"]!["hd"]!);
    state = Ask("resetControls");
    Check("reset", Norforge.Controls.All.All(c => Set(c.Name, false) == c.Key && Set(c.Name, true) == c.Pad));

    state = Ask("rename", new { profile = third, name = "Third" });
    Check("renamed", (string)Of(state, third)["name"]! == "Third");
    state = Ask("deleteProfile", new { profile = third });
    Check("deleted, but kept aside", state["profiles"]!.AsArray().Count == 2 && Directory.GetDirectories(Folders.Deleted).Length == 1);

    // Backups
    string file = Path.Combine(Folders.Profiles, first, "saves", "sm.srm");
    state = Ask("backup");
    string backup = (string)state["backups"]![0]!;
    Refused("the same saves twice", "backup");
    File.WriteAllBytes(file, new byte[0x2000]);
    state = Ask("bringBack", new { name = backup });
    Check("a backup brought back, what was there kept", File.ReadAllBytes(file).AsSpan().SequenceEqual(save) && state["backups"]!.AsArray().Count == 2);
    Refused("a backup from elsewhere", "bringBack", new { name = "../../x" });

    // Mods: the game's own, under another name, stands for one that the player adds
    string light = Path.Combine(Folders.GameMods, "DynamicLights", "DynamicLights.dll");
    Refused("a mod that the game has", "drop", new { name = "m.zip", data = Zip(("DynamicLights/DynamicLights.dll", File.ReadAllBytes(light))) });
    state = Ask("drop", new { name = "m.zip", data = Zip(("a/b/MyMod.dll", File.ReadAllBytes(light)), ("a/b/data/x.txt", [1]), ("readme.txt", [1])) });
    Check("a mod added from inside its .zip, with its files", File.Exists(Path.Combine(Folders.Mods, "MyMod", "data", "x.txt")) && state["mods"]!.AsArray().Count == 3);
    state = Ask("drop", new { name = "m.zip", data = Zip(("MyMod.dll", File.ReadAllBytes(light))) });
    Check("again, alone in it: put in the place of the first", state["mods"]!.AsArray().Count == 3 && !Directory.Exists(Path.Combine(Folders.Mods, "MyMod", "data")));
    Refused("a .zip with no mod", "drop", new { name = "m.zip", data = Zip(("x.dll", [1, 2, 3])) });
    Refused("a .zip that leads out of its folder", "drop", new { name = "m.zip", data = Zip(("../../out.txt", [1]), ("MyMod.dll", File.ReadAllBytes(light))) });
    Check("nothing went out", !File.Exists(Path.Combine(folder, "out.txt")) && !File.Exists(Path.Combine(folder, "..", "out.txt")));
    Refused("a broken .zip", "drop", new { name = "m.zip", data = "AAAA" });
    Refused("the game's mod removed", "removeMod", new { folder = "DynamicLights" });
    state = Ask("removeMod", new { folder = "MyMod" });
    Check("a mod removed", state["mods"]!.AsArray().Count == 2 && !Directory.Exists(Path.Combine(Folders.Mods, "MyMod")));
    Check("no work left", !Directory.GetFileSystemEntries(Folders.Own).Any(f => Path.GetFileName(f) is var n && (n.StartsWith("installing") || n.StartsWith("dropped") || n.StartsWith("mods-"))));

    // Play
    Folders.Set(folder, Environment.ProcessPath);
    state = Ask("play");
    Check("plays", (string?)state["playing"] == first);
    Refused("not twice", "play");
    Refused("its saves are the game's", "bringBack", new { name = backup });
    Refused("nor is it deleted", "deleteProfile", new { profile = first });
    JsonNode over = Next();
    Check("over, with no problem", over["state"]!["playing"] == null && over["problem"] == null && Of(over["state"]!, first)["lastPlayed"] != null);
    Check("it was given its folders", File.ReadAllText(Path.Combine(Folders.Profiles, first, "played.txt")) == $"--data\n{folder}\n--profile\n{Path.Combine(Folders.Profiles, first)}");
    File.WriteAllText(Path.Combine(Folders.Profiles, first, "crash.txt"), "");
    Ask("play");
    Check("a crash is told", ((string?)Next()["problem"])?.Contains("of the check") == true);

    ProfileStore.Load();
    Check("all of it is there at the next start", ProfileStore.All.Count == 2 && ProfileStore.Chosen.Id == first && ProfileStore.Chosen.LastPlayed != null);
}
finally
{
    Directory.Delete(folder, true);
}
Console.WriteLine(wrong == 0 ? "OK" : $"{wrong} WRONG");
return wrong == 0 ? 0 : 1;

JsonNode Send(string what, object? more)
{
    JsonObject asked = more == null ? [] : JsonSerializer.SerializeToNode(more)!.AsObject();
    asked["id"] = ++id;
    asked["do"] = what;
    new Bridge(text => sent.Add(JsonNode.Parse(text)!), (_, _, _) => chosenFile).Receive(asked.ToJsonString());
    JsonNode answer;
    do
        answer = Next();
    while ((int?)answer["id"] != id);   // (others: the state while it works)
    return answer;
}

JsonNode Next() => sent.TryTake(out JsonNode? next, 60000) ? next : throw new TimeoutException("The launcher did not answer");

JsonNode Ask(string what, object? more = null)
{
    JsonNode answer = Send(what, more);
    if (!(bool)answer["ok"]!)
        Check($"{what}: {answer["error"]}", false);
    return answer["state"]!;
}

void Refused(string name, string what, object? more = null)
{
    JsonNode answer = Send(what, more);
    Check($"refused: {name} ({answer["error"]})", !(bool)answer["ok"]! && !((string)answer["error"]!).StartsWith("That did not work"));
}

void Check(string name, bool right)
{
    Console.WriteLine($"{(right ? "ok   " : "WRONG")} {name}");
    if (!right)
        wrong++;
}

static JsonNode Of(JsonNode state, string profile) => state["profiles"]!.AsArray().First(p => (string)p!["id"]! == profile)!;

static string Zip(params (string Name, byte[] Data)[] files)
{
    using var all = new MemoryStream();
    using (var zip = new ZipArchive(all, ZipArchiveMode.Create, true))
        foreach (var (name, data) in files)
        {
            using Stream entry = zip.CreateEntry(name).Open();
            entry.Write(data);
        }
    return Convert.ToBase64String(all.ToArray());
}

// The first slot good, the second with a wrong sum
static byte[] MakeSave()
{
    byte[] save = new byte[0x2000];
    foreach (var (slot, offset) in new[] { (0, 0x10), (1, 0x66C) })
    {
        Span<byte> data = save.AsSpan(offset, 0x65C);
        foreach (var (address, value) in new[] { (0x9A4, 0xF32F), (0x9A8, 0x1007), (0x9C2, 634), (0x9C4, 899), (0x9D4, 200), (0x9C8, 120), (0x9CC, 25), (0x9D0, 20), (0x9DE, 37), (0x9E0, 4), (0x9A2 + 0x158, 2) })
            BinaryPrimitives.WriteUInt16LittleEndian(data[(address - 0x9A2)..], (ushort)value);
        ushort sum = (ushort)slot;
        for (int i = 0; i < data.Length; i += 2)
            sum += BinaryPrimitives.ReadUInt16LittleEndian(data[i..]);
        BinaryPrimitives.WriteUInt16LittleEndian(save.AsSpan(slot * 2), sum);
        BinaryPrimitives.WriteUInt16LittleEndian(save.AsSpan(8 + slot * 2), (ushort)~sum);
    }
    return save;
}
