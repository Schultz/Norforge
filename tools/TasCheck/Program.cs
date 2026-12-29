using System.Diagnostics;
using Norforge;
using Norforge.Achievements;
using Norforge.SuperMetroid;
using TasCheck;

// Norforge plays a recorded run (a TAS) of the original, and is compared with it after each turn of the game's loop.
// See the README for how to record one.
if (args is ["record", var into, var film])
{
    into = Path.GetFullPath(into);
    Directory.CreateDirectory(into);
    string script = Path.Combine(into, "record.lua");
    File.WriteAllText(script, $"folder = [[{into.Replace('\\', '/')}/]]\nfilm = [[{Path.GetFullPath(film).Replace('\\', '/')}]]\n" + File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "record.lua")));
    Console.WriteLine($"lsnes-bsnes.exe \"--rom=<the game>\" \"--lua={script}\" --unpause");
    return 0;
}
bool showMemory = args.Contains("memory");
args = [.. args.Where(a => a != "memory")];
if (args.Length is < 2 or > 4)
{
    Console.WriteLine("""
        TasCheck record <folder> <movie.lsmv>                             makes the script with which lsnes records the movie
        TasCheck <folder> <supermetroid_assets.dat> [from] [to] [memory]  plays it in Norforge: all, or from one of its rooms to another
        """);
    return 2;
}

var recording = new Recording(args[0]);
int[] rooms = [.. recording.Rooms.Keys];
int end = args.Length > 3 && int.Parse(args[3]) < rooms.Length ? rooms[int.Parse(args[3])] : recording.Count;
var console = new SnesConsole(GameAssets.Load(args[1]), null) { BothWays = true };
byte[] pixels = new byte[256 * 4 * 240];
short[] sound = new short[735 * 2];
console.Ppu.SetOutput(pixels, 256 * 4);

int wait = 0, apart = 0, differences = 0, losses = 0, longer = 0, shorter = 0, doors = 0;
var earned = new List<string>();
string own = Directory.CreateTempSubdirectory("tascheck").FullName;
var watch = new GameWatch(new AchievementBook(own, true), (all, _) => earned.AddRange(all.Select(a => $"{a.Id}@{recording.Movie(wait)}")));

// Not compared: the keys, that are given, and the frames with the late ones, that Norforge does not have
int[] same = [.. Recording.Watched.Where(a => a is not (0x8B or 0x8F or 0xDFE or 0xE00 or 0x5B8))];

Console.WriteLine($"{recording.Count} waits recorded, to the movie's frame {recording.Movie(recording.Count - 1)}, {rooms.Length} rooms");
if (args.Length > 2)
{
    for (int i = 0; i < 200 || Busy(); i++)
        console.RunFrame(0);
    TakeRoom(rooms[int.Parse(args[2])]);
}

var clock = Stopwatch.StartNew();
bool ahead = false;
for (; wait < end; wait++)
{
    if (wait % 10000 == 0)
        Console.WriteLine($"wait {wait}, movie {recording.Movie(wait)}, {clock.Elapsed.TotalSeconds:0} s: state {Word(0x998)}, room {Word(0x79B):X4}, items {Word(0x9A4):X4}, energy {Word(0x9C2)}");

    // A door scrolls by the picture's interrupt, in the console's late frames too: it takes some turns less, or more, than here
    if (!Busy() && wait > 0 && recording[wait - 1, 0x998] == 11 && Word(0x998) == 8)
    {
        ahead = true;
        if (recording[wait, 0x998] == 11)
            continue;
    }
    if (ahead)
    {
        ahead = false;
        doors++;
        Set(0x5E5, recording[wait, 0x5E5]);
        Set(0x5B6, recording[wait, 0x5B6]);
        SamusKeys();
        AfterDoor();
        continue;
    }

    if (!Turn())
        continue;

    if (recording[wait, 0x998] == 8 && Word(0x998) == 11)
    {
        doors++;
        for (int more = 0; more < 100 && (Word(0x998) == 11 || Busy()); more++)
            Frame(recording.Buttons(wait - 1));
        Set(0x5E5, recording[wait, 0x5E5]);
        SamusKeys();
    }
    // What Samus got is shown for as long as in the movie: how often lava swapped the bytes meanwhile is not known
    if (Word(0x5E5) == Swapped(recording[wait, 0x5E5]))
        Set(0x5E5, recording[wait, 0x5E5]);
    if (Word(0x998) == 11 && recording[wait, 0x998] == 11)
        continue;
    // The frames that the game counted, those of loading too, are the console's own
    if (recording[wait, 0x5B6] - Word(0x5B6) is not 0 and var by)
    {
        console.Memory[0x5B5] += (byte)by;
        Set(0x5B6, Word(0x5B6) + by);
    }
    if (recording.Rooms.ContainsKey(wait))
    {
        if (showMemory)
            CompareMemory();
        AfterDoor();
    }
    Compare();
}
Console.WriteLine($"to wait {wait}, movie {recording.Movie(Math.Min(wait, recording.Count - 1))}, in {clock.Elapsed.TotalSeconds:0} s: {differences} differences, lost {losses} times; {doors} doors put in step, {longer} waits more and {shorter} less than here");
Console.WriteLine($"achievements: {string.Join(' ', earned)}");
Directory.Delete(own, true);
return differences == 0 ? 0 : 1;

int Word(int address) => console.Memory[address] | console.Memory[address + 1] << 8;
void Set(int address, int value) => (console.Memory[address], console.Memory[address + 1]) = ((byte)value, (byte)(value >> 8));
ushort Swapped(int word) => (ushort)(word << 8 | word >> 8);

// In the middle of a turn that takes several frames: coroutine_state_0
bool Busy() => console.Memory[0x611] != 0;

// Each turn begins with a new random number; lava swaps its two bytes
bool SameTurn(int at) => at > 0 && at < recording.Count && (recording[at, 0x5E5] == recording[at - 1, 0x5E5] || recording[at, 0x5E5] == Swapped(recording[at - 1, 0x5E5]));

void Frame(int buttons)
{
    console.RunFrame(buttons);
    console.RenderAudio(sound);
}

// To the end of the console's wait. False: not at the end of a turn, there is nothing to compare
bool Turn()
{
    if (!Busy() && SameTurn(wait))
    {
        longer++;   // it waits once more in this turn
        return !SameTurn(wait + 1);
    }
    // The console's first turn comes before it has read the controller, Norforge's after
    bool starting = console.Memory[0x611] is >= 1 and <= 3;
    if (wait > 0 && !Busy())
        Set(0x97, recording[wait - 1, 0x8B] & ~recording[wait - 1, 0x8F]);   // the keys of before: those held that are not new
    Frame(wait == 0 || starting ? 0 : recording.Buttons(wait - 1));
    int before = shorter;
    for (int more = 0; !starting && Busy() && !SameTurn(wait + 1); more++)
    {
        if (more > 2000)
            throw new InvalidOperationException($"Norforge stays in a turn: wait {wait}, movie {recording.Movie(wait)}, state {Word(0x998)}, room {Word(0x79B):X4}");
        shorter++;
        Frame(more % 2 << 8);   // A: what it is that Samus has got waits for a button
    }
    if (shorter > before)
        SamusKeys();
    watch.Frame();
    return !Busy() && !SameTurn(wait + 1);
}

// What Samus was told of the keys: those read while a message was shown, or a door passed, are not in the recording but there
void SamusKeys()
{
    Set(0xDFE, recording[wait, 0xDFE]);
    Set(0xE00, recording[wait, 0xE00]);
}

// What went on in the door's turns, of which the console had more or fewer: the counts, chance, the enemies and theirs
void AfterDoor()
{
    if (!recording.Rooms.ContainsKey(wait) || wait == 0)
        return;
    byte[] all = recording.Room(wait);
    console.Memory[0x5B5] = all[0x5B5];
    if (recording[wait - 1, 0x998] != 11)
        return;
    Set(0x5E5, recording[wait, 0x5E5]);
    foreach (Range range in (Range[])[0xE44..0xE46, 0xF78..0x1778, 0x1997..0x1C1F, 0x7000..0x8800])
        all.AsSpan(range).CopyTo(console.Memory[range]);
}

void Compare()
{
    string wrong = string.Join(' ', same.Where(a => recording[wait, a] != Word(a)).Select(a => $"{a:X}:{recording[wait, a]:X}/{Word(a):X}"));
    if (wrong.Length == 0)
    {
        if (apart > 0)
            Console.WriteLine($"  together again after {apart}");
        apart = 0;
        return;
    }
    if (apart++ == 0)
    {
        differences++;
        Console.WriteLine($"apart: wait {wait}, movie {recording.Movie(wait)}, state {Word(0x998)}, room {Word(0x79B):X4} (theirs/ours) {wrong}");
    }
    if (apart <= 120)
        return;
    losses++;
    Console.WriteLine($"lost: wait {wait}, movie {recording.Movie(wait)} {wrong}");
    int next = Array.Find(rooms, at => at > wait);
    if (next == 0 || next >= end)
    {
        wait = end;
        return;
    }
    TakeRoom(next);
    Console.WriteLine($"  on from wait {next}, movie {recording.Movie(next)}, room {recording[next, 0x79B]:X4}");
    wait = next;   // the loop goes on after it
    apart = 0;
    ahead = false;
}

// All the memory of a room, as the console had it at the end of a wait
void TakeRoom(int at)
{
    byte[] all = recording.Room(at);
    byte[] mine = console.Memory[0x611..0x619].ToArray();   // what the C# keeps in bytes that the game does not use
    all.AsSpan(0, 0x20000).CopyTo(console.Memory);
    mine.CopyTo(console.Memory[0x611..]);
    console.Memory[0x782] = 0;
    console.Memory[0x5B4] = 0;
    Buffer.BlockCopy(all, 0x20000, console.Ppu.Vram, 0, 0x10000);
    Buffer.BlockCopy(all, 0x30000, console.Ppu.Cgram, 0, 0x200);
    Buffer.BlockCopy(all, 0x30200, console.Ppu.Oam, 0, 0x200);
    Buffer.BlockCopy(all, 0x30400, console.Ppu.HighOam, 0, 0x20);
    all.AsSpan(0x30420, 0x2000).CopyTo(console.Save);
    wait = at + 1;
}

// Most of what it lists are bytes that the C# has no use for
void CompareMemory()
{
    byte[] all = recording.Room(wait);
    var spans = new List<string>();
    for (int i = 0; i < 0x20000; i++)
    {
        if (all[i] == console.Memory[i])
            continue;
        int from = i, last = i;
        for (; i < 0x20000 && i < last + 8; i++)
            if (all[i] != console.Memory[i])
                last = i;
        spans.Add(from == last ? $"{from:X}" : $"{from:X}-{last:X}");
    }
    Console.WriteLine($"memory at wait {wait}, room {recording[wait, 0x79B]:X4}: {string.Join(' ', spans)}");
}
