using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Norforge.Launcher.Model;
using Norforge.Launcher.Shell;

// Every request of the launcher's page, sent to its bridge as the page does, in a new folder; and what is on the disk after.
//   LauncherCheck <Norforge.exe> <rom>
// Exit code: 0 all right, 1 not.

// Started as the launcher of a newer version: before it is put in place, then after; or as something that is open
if (args is ["--version"])
{
    Console.WriteLine(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "version.txt")));
    return 0;
}
if (args.Contains("--updated"))
{
    File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "started.txt"), string.Join('\n', args));
    return 0;
}
if (args is ["--wait"])
{
    Thread.Sleep(60000);
    return 0;
}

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
bool closed = false;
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

    // The picture in one choice
    {
        bool Lit() => (bool)state["mods"]!.AsArray().First(m => (string)m!["folder"]! == "DynamicLights")!["on"]!;
        bool Is(string quality, bool lights, bool hd) => (string?)state["quality"] == quality && Lit() == lights && (bool)state["options"]!["hd"]! == hd;
        Check("as it comes: beautiful", Is("beautiful", true, true));
        state = Ask("option", new { name = "widescreen", value = false });
        state = Ask("quality", new { value = "fast" });
        Check("fast: no lights, no HD, the rest as it was", Is("fast", false, false) && !(bool)state["options"]!["widescreen"]!);
        state = Ask("quality", new { value = "balanced" });
        Check("balanced: the lights", Is("balanced", true, false));
        state = Ask("mod", new { folder = "DynamicLights", on = false });
        state = Ask("option", new { name = "hd", value = true });
        Check("HD alone is the player's own", state["quality"] == null);
        string lights = Path.Combine(Folders.Profiles, first, "ModSettings", "DynamicLights", "settings.json");
        Directory.CreateDirectory(Path.GetDirectoryName(lights)!);
        File.WriteAllText(lights, """{ "on": false, "haze": 0.5 }""");
        state = Ask("mod", new { folder = "DynamicLights", on = true });
        Check("lights put out in the game too", state["quality"] == null);
        state = Ask("quality", new { value = "beautiful" });
        Check("beautiful lights them again, the mod's other settings kept", Is("beautiful", true, true) && File.ReadAllText(lights).Contains("0.5"));
        Refused("a quality there is not", "quality", new { value = "best" });
        Ask("option", new { name = "widescreen", value = true });
    }

    // Norforge's own achievements: with no account, and before a game was played
    {
        JsonArray Own() => Send("achievements", null)["achievements"]!["own"]!.AsArray();
        JsonNode[] All() => [.. Own().SelectMany(g => g!["all"]!.AsArray()).Select(a => a!)];
        Check($"{All().Length} achievements of its own, none earned", All().Length > 50 && All().All(a => a["earned"] == null));
        Check("the secret ones are not told", Own().First(g => (string?)g!["name"] == "Secrets")!["all"]!.AsArray().All(a => a!["title"] == null && a["description"] == null));
        Check("a picture for each group", Own().All(g => g!["picture"] != null));
        string book = Path.Combine(ProfileStore.Chosen.Folder, "achievements.json");
        File.WriteAllText(book, """{ "earned": { "kraid": "2026-12-01T10:00:00" }, "best": { "energy_7": 3 } }""");
        Check("one earned, and how far another is", All().Count(a => a["earned"] != null) == 1 && All().Any(a => (int)a["best"]! == 3 && (int)a["goal"]! == 7));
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
    Refused("a mod that the game has", "drop", new { name = "m.zip", sure = true, data = Zip(("DynamicLights/DynamicLights.dll", File.ReadAllBytes(light))) });
    state = Ask("drop", new { name = "m.zip", sure = true, data = Zip(("a/b/MyMod.dll", File.ReadAllBytes(light)), ("a/b/data/x.txt", [1]), ("readme.txt", [1])) });
    Check("a mod added from inside its .zip, with its files", File.Exists(Path.Combine(Folders.Mods, "MyMod", "data", "x.txt")) && state["mods"]!.AsArray().Count == 3);
    state = Ask("drop", new { name = "m.zip", sure = true, data = Zip(("MyMod.dll", File.ReadAllBytes(light))) });
    Check("again, alone in it: put in the place of the first", state["mods"]!.AsArray().Count == 3 && !Directory.Exists(Path.Combine(Folders.Mods, "MyMod", "data")));
    Refused("a .zip with no mod", "drop", new { name = "m.zip", sure = true, data = Zip(("x.dll", [1, 2, 3])) });
    Refused("a .zip that leads out of its folder", "drop", new { name = "m.zip", sure = true, data = Zip(("../../out.txt", [1]), ("MyMod.dll", File.ReadAllBytes(light))) });
    Check("nothing went out", !File.Exists(Path.Combine(folder, "out.txt")) && !File.Exists(Path.Combine(folder, "..", "out.txt")));
    Refused("a broken .zip", "drop", new { name = "m.zip", sure = true, data = "AAAA" });
    Refused("the game's mod removed", "removeMod", new { folder = "DynamicLights" });
    state = Ask("removeMod", new { folder = "MyMod" });
    Check("a mod removed", state["mods"]!.AsArray().Count == 2 && !Directory.Exists(Path.Combine(Folders.Mods, "MyMod")));
    Check("no work left", !Directory.GetFileSystemEntries(Folders.Own).Any(f => Path.GetFileName(f) is var n && (n.StartsWith("installing") || n.StartsWith("dropped") || n.StartsWith("mods-"))));

    // Patches: of the check's own
    {
        byte[] Ips(params (int At, byte[] Data)[] pieces) => [.. "PATCH"u8, .. pieces.SelectMany(p => (byte[])[(byte)(p.At >> 16), (byte)(p.At >> 8), (byte)p.At, 0, (byte)p.Data.Length, .. p.Data]), .. "EOF"u8];
        byte[] suit = Ips((0xD9402, [0x1F, 0x7C, 0x1F, 0x7C])), program = Ips((0x146, [0xEA, 0xEA])), title = Ips((0x70000, [1, 2, 3, 4, 5]));
        string Data(byte[] of) => Convert.ToBase64String(of);
        JsonNode Dropped(string name, string data) => Send("drop", new { name, data });
        string mine = (string)state["chosen"]!, there = Path.Combine(Folders.Profiles, mine, "Patch");
        int count = state["profiles"]!.AsArray().Count, away = Directory.GetDirectories(Folders.Deleted).Length;
        Check("no patch at first", state["patch"] == null && !Directory.Exists(there));
        JsonNode told = Dropped("Pink_suit.ips", Data(suit));
        Check("a patch dropped: the page is told, and nothing is done yet", (string?)told["what"] == "patch" && (string?)told["patches"]![0] == "Pink suit" && told["state"]!["patch"] == null);
        state = Ask("patch", new { name = "Pink suit", fresh = false });
        Check("put on the profile, with what it changes", (string?)state["patch"]?["name"] == "Pink suit" && state["patch"]!["changed"]!.AsArray().Select(c => (string)c!).SequenceEqual(["SamusLook"]) && (int)state["patch"]!["program"]! == 0);
        Check("kept in its folder, the original's data as it was", File.ReadAllBytes(Path.Combine(there, "Pink suit.ips")).AsSpan().SequenceEqual(suit) && File.Exists(Path.Combine(there, "supermetroid_assets.dat"))
            && Norforge.GameAssets.PatchOf(Path.Combine(folder, "supermetroid_assets.dat")) == null);
        Refused("one that was not asked about", "patch", new { name = "Pink suit", fresh = false });
        Dropped("p.ips", Data(program));
        Refused("one of the program only", "patch", new { name = "p", fresh = true });
        Check("no profile is made for it", (state = Ask("choose", new { profile = mine }))["profiles"]!.AsArray().Count == count && (string?)state["patch"]?["name"] == "Pink suit");
        told = Dropped("two.zip", Zip(("a/One.ips", suit), ("b/One.ips", title), ("readme.txt", [1])));
        Check("several in a .zip", told["patches"]!.AsArray().Select(n => (string)n!).SequenceEqual(["One", "One (2)"]));
        state = Ask("patch", new { name = "One (2)", fresh = true });
        Check("on a new profile, with its name and the options of this one", state["profiles"]!.AsArray().Count == count + 1 && (string)Of(state, (string)state["chosen"]!)["name"]! == "One (2)" && (string?)state["patch"]?["name"] == "One (2)");
        string its = (string)state["chosen"]!;
        state = Ask("duplicate", new { profile = its });
        string copy = (string)state["chosen"]!;
        Check("a copy has it too", copy != its && (string?)state["patch"]?["name"] == "One (2)");
        Ask("deleteProfile", new { profile = copy });
        Ask("deleteProfile", new { profile = its });
        Ask("choose", new { profile = mine });
        chosenFile = Path.Combine(folder, "chosen.ips");
        File.WriteAllBytes(chosenFile, title);
        Check("from the button", (string?)Send("choosePatch", null)["patches"]?[0] == "chosen");
        state = Ask("patch", new { name = "chosen", fresh = false });
        string[] Names() => [.. state["patches"]!.AsArray().Select(p => (string)p!["name"]!)];
        byte First() => Norforge.GameAssets.Load(Path.Combine(there, "supermetroid_assets.dat")).MakeImage()[0xD9402];
        Check("after the first, both played", (string?)state["patch"]?["name"] == "Pink suit + chosen" && Names().SequenceEqual(["Pink suit", "chosen"]) && Directory.GetFiles(there).Length == 4);
        Dropped("Red suit.ips", Data(Ips((0xD9402, [0x55, 0x7C]))));
        state = Ask("patch", new { name = "Red suit", fresh = false });
        Check("what the third takes from the first", (string?)state["patches"]![2]!["over"]![0]!["name"] == "Pink suit" && (string?)state["patches"]![2]!["over"]![0]!["parts"]![0] == "SamusLook" && First() == 0x55);
        state = Ask("movePatch", new { name = "Red suit", by = -1 });
        state = Ask("movePatch", new { name = "Red suit", by = -1 });
        Check("before it: now the other is played", Names().SequenceEqual(["Red suit", "Pink suit", "chosen"]) && First() == 0x1F);
        state = Ask("movePatch", new { name = "Red suit", by = -1 });
        Check("no further up", Names()[0] == "Red suit");
        state = Ask("turnPatch", new { name = "Pink suit", on = false });
        Check("off: the first is played, and what it does is still told", First() == 0x55 && !(bool)state["patches"]![1]!["on"]! && (string?)state["patches"]![1]!["about"]?["changed"]![0] == "SamusLook" && (string?)state["patch"]?["name"] == "Red suit + chosen");
        // The game itself: the data it plays is of those that are on, though somebody else changed the list
        string problem;
        var list = Norforge.PlayerAssets.PatchesOf(Path.Combine(Folders.Profiles, mine));
        Norforge.PlayerAssets.SavePatches(Path.Combine(Folders.Profiles, mine), list.Select(p => p with { On = p.Name == "Pink suit" }));
        Check("the game makes its data again if it is of others", Norforge.PlayerAssets.Get(folder, Path.Combine(Folders.Profiles, mine), null, out problem)?.Patch?.Name == "Pink suit" && First() == 0x1F);
        Norforge.PlayerAssets.SavePatches(Path.Combine(Folders.Profiles, mine), list);
        File.Delete(Path.Combine(there, "patches.json"));
        Check("without a list, all are on", Norforge.PlayerAssets.Get(folder, Path.Combine(Folders.Profiles, mine), null, out problem)?.Patch?.Name == "Pink suit + Red suit + chosen");
        Norforge.PlayerAssets.SavePatches(Path.Combine(Folders.Profiles, mine), list);
        foreach (string name in Names())
            state = Ask("turnPatch", new { name, on = false });
        Check("all off: the original game, and the patches are kept", state["patch"] == null && Names().Length == 3 && Norforge.PlayerAssets.Get(folder, Path.Combine(Folders.Profiles, mine), null, out problem) is { Patch: null });
        state = Ask("turnPatch", new { name = "Red suit", on = true });
        state = Ask("removePatch", new { name = "Red suit" });
        Check("one removed, kept aside", Names().SequenceEqual(["Pink suit", "chosen"]) && Directory.GetFiles(Folders.Deleted).Any(f => f.EndsWith("Red suit.ips")));
        state = Ask("removePatch", new { name = "Pink suit" });
        Refused("a damaged one", "drop", new { name = "x.zip", data = Data([.. "PK\u0003\u0004"u8, 1, 2, 3]) });
        Refused("a file that is none", "drop", new { name = "x.ips", data = Data([1, 2, 3]) });
        state = Ask("removePatch", new { name = "chosen" });
        Check("removed", state["patch"] == null && !Directory.Exists(there));
        Refused("twice", "removePatch", new { name = "chosen" });
        Check("a .zip with no patch is asked about as a mod", (string?)Dropped("m.zip", Zip(("MyMod.dll", File.ReadAllBytes(light))))["what"] == "mod" && !Directory.Exists(Path.Combine(Folders.Mods, "MyMod")));
        chosenFile = rom;
    }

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

    CheckUpdates();

    ProfileStore.Load();
    Check("all of it is there at the next start", ProfileStore.All.Count == 2 && ProfileStore.Chosen.Id == first && ProfileStore.Chosen.LastPlayed != null);
}
finally
{
    Directory.Delete(folder, true);
}
Console.WriteLine(wrong == 0 ? "OK" : $"{wrong} WRONG");
return wrong == 0 ? 0 : 1;

// Updates: from a server of the check's own, of a made-up program in the check's folder. Its launcher is this program
void CheckUpdates()
{
    string program = Path.Combine(folder, "program"), current = Updates.Current.ToString(), next = $"{Updates.Current.Major}.{Updates.Current.Minor + 1}.0", zipName = $"Norforge-{next}-win-x64.zip";
    void Put(string name, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(program, name))!);
        File.WriteAllText(Path.Combine(program, name), text);
    }
    string[] came = ["Norforge.exe", "gone.dll", "Launcher/NorforgeLauncher.exe", "Mods/Gone/Gone.dll", "Mods/Stays/Stays.dll", "files.txt"];
    foreach (string name in came)
        Put(name, name == "files.txt" ? string.Join('\n', came) : "old " + name);
    Put("Mods/Mine/Mine.dll", "the player's");
    Put("Mods/New/New.dll", "the player's, of the same name");
    Put("notes.txt", "the player's");

    (string, byte[])[] launcher = [.. Directory.GetFiles(AppContext.BaseDirectory).Where(f => Path.GetFileName(f) is not ("NorforgeLauncher.exe" or "version.txt"))
        .Select(f => ($"Norforge/Launcher/{(Path.GetFileName(f) == "LauncherCheck.exe" ? "NorforgeLauncher.exe" : Path.GetFileName(f))}", File.ReadAllBytes(f)))];
    byte[] Package(string says, params (string, byte[])[] more) => Convert.FromBase64String(Zip([("Norforge/Norforge.exe", "new"u8.ToArray()), ("Norforge/Mods/Stays/Stays.dll", "new"u8.ToArray()),
        ("Norforge/Mods/New/New.dll", "new"u8.ToArray()), ("Norforge/files.txt", "Norforge.exe\nLauncher/NorforgeLauncher.exe\nMods/Stays/Stays.dll\nMods/New/New.dll\nfiles.txt\n"u8.ToArray()),
        ("Norforge/Launcher/version.txt", Encoding.UTF8.GetBytes(says)), .. launcher, .. more]));
    byte[] good = Package(next);

    using var server = new UpdateServer(20000 + Environment.ProcessId % 2000);
    void Offer(string version, byte[] file, byte[]? summed = null)
    {
        string name = $"Norforge-{version}-win-x64.zip";
        server.Files[name] = file;
        server.Files["SHA256SUMS.txt"] = Encoding.UTF8.GetBytes($"{new string('0', 64)}  other.zip\n{Convert.ToHexString(SHA256.HashData(summed ?? file)).ToLowerInvariant()}  {name}\n");
    }
    Dictionary<string, string> Look(string of) => Directory.GetFiles(of, "*", SearchOption.AllDirectories).Where(f => !f.EndsWith("launcher.log"))
        .ToDictionary(f => Path.GetRelativePath(of, f).Replace('\\', '/'), f => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))));
    static bool Same(Dictionary<string, string> a, Dictionary<string, string> b) => a.Count == b.Count && a.All(f => b.TryGetValue(f.Key, out string? sum) && sum == f.Value);
    int AskedFor(string name)
    {
        lock (server.Asked)
            return server.Asked.Count(a => a.Name == name);
    }

    Offer(next, good);
    // The page's start, then what comes by itself
    JsonNode? AtStart()
    {
        JsonNode state = Ask("start");
        for (int i = 0; Updates.Possible && Updates.Looked == null && i < 300; i++)
            Thread.Sleep(100);
        return Updates.Possible ? Ask("choose", new { profile = (string)state["chosen"]! })["update"] : state["update"];
    }
    Folders.Set(folder, game);
    Updates.Set(null, program);
    if (!Updates.Possible)   // (the setting may have an address one day)
        Check("with no address, nothing is said", AtStart() == null);
    Updates.Set("", program);
    Check("an empty address: nothing is said", AtStart() == null);
    Refused("looking for updates with no address", "lookForUpdate");
    Refused("an update with no address", "update");
    Updates.Set(server.Address, folder);
    Check("a build of the source does not look", AtStart() == null);
    Check("nothing was asked of the network", server.Asked.Count == 0);

    Updates.Set($"http://localhost:{new Uri(server.Address).Port}/", program);
    Refused("an address that is not https", "lookForUpdate");
    Check("it was not asked", server.Asked.Count == 0);

    Updates.Set(server.Address, program);
    Offer(current, good);
    Check("the same version is not offered", AtStart() is { } same && same["newer"] == null && (bool)same["looked"]!);
    Refused("an update to the same version", "update");
    Offer("0.0.9", good);
    Check("nor an older one", Ask("lookForUpdate")["update"]!["newer"] == null);
    server.Files.Clear();
    Updates.Set(server.Address, program);
    Check("no answer when it starts: no error", AtStart() is { } none && none["newer"] == null && !(bool)none["looked"]!);
    Refused("no answer when asked for", "lookForUpdate");
    Offer(next, good);
    Updates.Set(server.Address, program);
    Check("a newer one is told when it starts", (string?)AtStart()?["newer"] == next);

    // What goes wrong leaves all as it was
    Dictionary<string, string> before = Look(program), players = Look(folder);
    void Fails(string name)
    {
        Refused(name, "update");
        Check("    all as before", Same(before, Look(program)) && Same(players, Look(folder)) && !Directory.Exists(Path.Combine(program, ".update")) && !closed);
    }
    Offer(next, good, [1]);
    Fails("a wrong checksum");
    Offer(next, good);
    server.CutAt = good.Length / 2;
    Fails("a download cut off");
    server.Silent = () => new Bridge(_ => { }, (_, _, _) => null).Receive("""{"id":0,"do":"cancelUpdate"}""");
    Fails("a download that is cancelled");
    (server.CutAt, server.Silent) = (null, null);
    server.Files.Remove(zipName);
    Fails("a file that is not there");
    Offer(next, good[..(good.Length / 2)]);
    Fails("a .zip that is broken, though its checksum is right");
    Offer(next, Package("0.0.1"));
    Fails("a launcher of another version than told");
    Offer(next, Convert.FromBase64String(Zip(("Norforge/files.txt", [1]), ("Norforge/Launcher/NorforgeLauncher.exe", [1, 2, 3]))));
    Fails("a launcher that does not start");
    Offer(next, Package(next, ("../../out.txt", [1])));
    Fails("a .zip that leads out of its folder");
    Offer(next, good);
    using (File.Open(Path.Combine(program, "Mods/Stays/Stays.dll"), FileMode.Open, FileAccess.Read, FileShare.Read))
        Fails("a file in use, after others were changed");
    string open = Path.Combine(folder, "program", "Norforge.exe");
    foreach (string file in Directory.GetFiles(AppContext.BaseDirectory))
        File.Copy(file, Path.Combine(program, Path.GetFileName(file) == "LauncherCheck.exe" ? "Norforge.exe" : Path.GetFileName(file)), true);
    before = Look(program);
    players = Look(folder);
    using (Process running = Process.Start(new ProcessStartInfo(open, ["--wait"]) { UseShellExecute = false, CreateNoWindow = true })!)
    {
        Fails("while the game is open");
        running.Kill();
        running.WaitForExit();
    }

    // And right
    string mine = File.ReadAllText(Path.Combine(program, "Mods/New/New.dll"));
    Ask("update");
    for (int i = 0; !closed && i < 100; i++)
        Thread.Sleep(20);
    Check("the launcher closes", closed);
    Check("the new files are there", new[] { "Norforge.exe", "Mods/Stays/Stays.dll", "Mods/New/New.dll" }.All(f => File.ReadAllText(Path.Combine(program, f)) == "new"));
    Check("those that it has no more are gone", !File.Exists(Path.Combine(program, "gone.dll")) && !Directory.Exists(Path.Combine(program, "Mods/Gone")));
    Check("the player's files beside them stay", File.ReadAllText(Path.Combine(program, "Mods/Mine/Mine.dll")) == "the player's" && File.ReadAllText(Path.Combine(program, "notes.txt")) == "the player's");
    Check("one that had a new file's name is kept aside", Directory.GetFiles(Folders.Deleted, "New.dll", SearchOption.AllDirectories) is [var aside] && File.ReadAllText(aside) == mine);
    Dictionary<string, string> after = Look(folder);
    Check("profiles, saves, mods, the game's data: the same", players.Where(f => !f.Key.StartsWith("program/")).All(f => after.TryGetValue(f.Key, out string? sum) && sum == f.Value));
    string startedFile = Path.Combine(program, "Launcher", "started.txt");
    for (int i = 0; !File.Exists(startedFile) && i < 100; i++)
        Thread.Sleep(100);
    Thread.Sleep(300);
    Check("the new launcher is started, with the same folders", File.Exists(startedFile) && File.ReadAllText(startedFile) == $"--data\n{folder}\n--updated\n{Environment.ProcessId}");
    Updates.AfterStart(null);
    for (int i = 0; Directory.Exists(Path.Combine(program, ".update")) && i < 100; i++)
        Thread.Sleep(100);
    Check("then nothing is left of the update", !Directory.Exists(Path.Combine(program, ".update")));
    Check("asked with nothing about the player or the computer", server.Asked.All(a => a.Headers == $"Host: {new Uri(server.Address).Authority}, User-Agent: NorforgeLauncher") && AskedFor(zipName) > 0);
    Updates.Set("", program);
}

JsonNode Send(string what, object? more)
{
    JsonObject asked = more == null ? [] : JsonSerializer.SerializeToNode(more)!.AsObject();
    asked["id"] = ++id;
    asked["do"] = what;
    new Bridge(text => sent.Add(JsonNode.Parse(text)!), (_, _, _) => chosenFile) { Arguments = ["--data", folder], Close = () => closed = true }.Receive(asked.ToJsonString());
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
