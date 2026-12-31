using System.Diagnostics;
using Norforge;
using Norforge.SuperMetroid;
using PlayMcp;

namespace PatchCheck;

/// <summary>From the same moment, through a door into each room that doors lead to: the game must go on there.</summary>
internal static class Walk
{
    private const int StateAt = 0x998, DoorAt = 0x78D, RoomAt = 0x79B, EnergyAt = 0x9C2, MostEnergyAt = 0x9C4, UnknownAt = 0x1FFFF;
    private static SnesConsole s_console = null!;

    private static int Word(int at) => BitConverter.ToUInt16(s_console.Memory[at..]);
    private static void Word(int at, int value) => BitConverter.TryWriteBytes(s_console.Memory[at..], (ushort)value);

    private const int Walkers = 4;
    private static readonly Lock s_lock = new();
    private static int s_rooms, s_problems, s_unknown;

    public static int Rooms(string assets, string[] patch)
    {
        var clock = Stopwatch.StartNew();
        Task.WaitAll([.. Enumerable.Range(0, Walkers).Select(i => Task.Run(() => Rooms(assets, patch, i)))]);
        Console.WriteLine($"{s_rooms} rooms, {s_problems} with a problem, {s_unknown} that asked for a program that is not there, {clock.Elapsed.TotalSeconds:0} s");
        return s_problems == 0 && s_rooms > 0 ? 0 : 1;
    }

    // One room in four; where a game stops, another goes on after that room
    private static void Rooms(string assets, string[] patch, int next)
    {
        for (int stops = 0; stops < 15; stops++)
        {
            var start = new ProcessStartInfo(Environment.ProcessPath!, [assets, "rooms-from", $"{next}", .. patch]) { RedirectStandardOutput = true, RedirectStandardError = true };
            using Process child = Process.Start(start)!;
            string at = "the start", error = "";
            child.ErrorDataReceived += (_, e) => error = error.Length < 300 ? error + e.Data + " " : error;
            child.BeginErrorReadLine();
            using var late = new Timer(_ => { error = "it does not go on"; try { child.Kill(); } catch (InvalidOperationException) { } });
            late.Change(20000, -1);
            bool over = false;
            while (child.StandardOutput.ReadLine() is { } line)
                lock (s_lock)
                {
                    late.Change(20000, -1);
                    if (line.StartsWith("at ")) { at = line[3..]; next += Walkers; s_rooms++; }
                    else if (line.StartsWith("demo ")) at = $"the title or a demo, frame {line[5..]}";
                    else if (line == "over") over = true;
                    else if (line == "unknown") s_unknown++;
                    else { s_problems++; Console.WriteLine($"{at}: {line}"); }
                }
            child.WaitForExit();
            if (over)
                return;
            lock (s_lock)
            {
                s_problems++;
                Console.WriteLine($"{at}: stopped, {error}");
            }
            if (at.StartsWith("the "))
                return;
        }
    }

    public static void From(GameAssets assets, int from)
    {
        byte[] rom = assets.MakeImage(), pixels = new byte[256 * 4 * 240];
        var doorTo = new Dictionary<int, int>();
        foreach (int room in AssetBuilder.Rooms(rom, true))
            foreach (int door in AssetBuilder.Doors(rom, room, true))
                doorTo.TryAdd(BitConverter.ToUInt16(rom, 3 << 15 | door & 0x7fff), door);
        using var late = new Timer(_ => Process.GetCurrentProcess().Kill());   // the one who started this may be gone
        late.Change(40000, -1);
        if (from == 0)   // the title and the demos, that begin by themselves
            try
            {
                s_console = new SnesConsole(assets, null);
                s_console.Ppu.SetOutput(pixels, 256 * 4);
                for (int i = 0; i < 12000; i++)
                {
                    if (i % 500 == 0)
                    {
                        Console.WriteLine($"demo {i}");
                        late.Change(40000, -1);
                    }
                    s_console.RunFrame(0);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"the title or a demo: {e.GetType().Name}: {e.Message} {string.Join(" < ", (e.StackTrace ?? "").Split('\n').Take(3).Select(l => l.Trim().Split('(')[0]))}");
            }
        Begin(assets, pixels);
        var moment = new Moment(s_console);
        foreach (var (room, door) in doorTo.Skip(from).Where((_, i) => i % Walkers == 0))
        {
            Console.WriteLine($"at room {room:X4} by door {door:X4}{(PatchedGame.Lacks(rom, room) ? " (lacking)" : "")}");
            late.Change(40000, -1);
            moment.GoBack();
            s_console.Memory[UnknownAt] = 0;
            Word(DoorAt, door);
            Word(0x99C, 0xE17D);   // door_transition_function
            Word(0xE16, 0);
            Word(StateAt, 9);
            try
            {
                int i = 0;
                for (; i < 1500 && !(Word(StateAt) == 8 && Word(RoomAt) == room); i++)
                    s_console.RunFrame(Word(0x1C1F) != 0 && i % 16 < 4 ? 0x80 : 0);   // (a message waits for a button)
                if (i == 1500)
                    Console.WriteLine($"not reached: state {Word(StateAt):X}, room {Word(RoomAt):X4}, function {Word(0x99C):X4}, step {Word(0x931):X4}, scrolled {Word(0x925):X4}, message {Word(0x1C1F):X4}, waits {Word(0x612):X4} {Word(0x614):X4}");
                for (i = 0; i < 240 && Word(StateAt) == 8; i++)
                    s_console.RunFrame((i % 80 < 40 ? 0x80 : 0x40) | (i % 60 < 25 ? 0x100 : 0) | (i % 12 < 6 ? 0x200 : 0));   // to both sides, jumping and shooting
                if (s_console.Memory[UnknownAt] != 0)
                    Console.WriteLine("unknown");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.GetType().Name}: {e.Message} {string.Join(" < ", (e.StackTrace ?? "").Split('\n').Take(3).Select(l => l.Trim().Split('(')[0]))}");
            }
        }
        Console.WriteLine("over");
    }

    public static SnesConsole ToLandingSite(GameAssets assets)
    {
        Begin(assets, new byte[256 * 4 * 240]);
        return s_console;
    }

    // To the landing site, with much energy, without the intro and Ceres
    private static void Begin(GameAssets assets, byte[] pixels)
    {
        s_console = new SnesConsole(assets, null);
        s_console.Ppu.SetOutput(pixels, 256 * 4);
        bool chosen = false;
        for (int i = 0; i < 6000 && Word(StateAt) != 8; i++)
        {
            if (Word(StateAt) == 4 && !chosen && i > 300)
            {
                chosen = true;
                Word(MostEnergyAt, 1499);
                Word(EnergyAt, 1499);
                Word(0x9A2, 0xF32F & ~0x4000);   // all but the grapple beam
                Word(0x9A4, 0xF32F & ~0x4000);
                Word(0x79F, 0);
                Word(0x78B, 0);
                Word(0xD914, 5);
                Word(StateAt, 6);
            }
            s_console.RunFrame(chosen ? 0 : i % 16 < 4 ? 8 : 0);
        }
        if (Word(StateAt) != 8)
            throw new InvalidOperationException($"No new game: state {Word(StateAt):X}");
    }
}
