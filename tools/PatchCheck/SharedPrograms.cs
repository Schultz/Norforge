using System.Diagnostics;
using Norforge;
using Norforge.SuperMetroid;
using PlayMcp;

namespace PatchCheck;

/// <summary>What many hacks share in the game's program, each played: made here from its bytes, on the original.</summary>
internal static unsafe class SharedPrograms
{
    private const int StateAt = 0x998, DoorAt = 0x78D, RoomAt = 0x79B;
    private static int s_wrong;

    private static int Word(SnesConsole console, int at) => BitConverter.ToUInt16(console.Memory[at..]);
    private static void Word(SnesConsole console, int at, int value) => BitConverter.TryWriteBytes(console.Memory[at..], (ushort)value);

    /// <summary>The original with these of <see cref="SharedCode.Known"/>, and two colors of the suit.</summary>
    private static GameAssets With(GameAssets original, params int[] known)
    {
        byte[] patch = [.. "PATCH"u8, .. known.SelectMany(k => SharedCode.Known[k].Pieces).SelectMany(p =>
        {
            byte[] bytes = [.. p.Bytes.Split(' ').Select(b => b == "??" ? (byte)1 : Convert.ToByte(b, 16))];
            return Piece(Place(p.At), bytes);
        }), .. Piece(0xD9402, [0x1F, 0x7C]), .. "EOF"u8];
        return PatchedGame.Make(original, patch, "its");
    }

    private static byte[] Piece(int at, byte[] bytes) => [(byte)(at >> 16), (byte)(at >> 8), (byte)at, (byte)(bytes.Length >> 8), (byte)bytes.Length, .. bytes];
    private static int Place(uint address) => (int)((address >> 16 & 0x7f) << 15 | address & 0x7fff);

    public static int Check(string path, GameAssets original)
    {
        byte[] rom = original.MakeImage();
        That("the original has all numbers that are asked for", CodeNumbers.All.All(n => (n.Size == 1 ? rom[Place(n.At) + 1] : BitConverter.ToUInt16(rom, Place(n.At) + 1)) == n.Usual && n.From <= n.At && n.At < n.To));
        That("and none of the hacks' programs", SharedCode.In(rom).Count == 0);
        for (int i = 0; i < SharedCode.Known.Length; i++)
        {
            GameAssets its = With(original, i);
            var found = SharedCode.In(its.MakeImage());
            if (found.Count != 1 || found[0].Rule != SharedCode.Known[i].Rule || its.Patch is not { Program: 0 } info || !info.Changed.Contains(GamePart.Rules))
                That($"{SharedCode.Known[i].Rule} is known, and nothing else: {string.Join(", ", found.Select(f => f.Rule))}, {its.Patch!.Program} of program", false);
        }

        // A number: alone in its function, and with a part of it that is not known
        CodeNumber number = Array.Find(CodeNumbers.All, n => n.Size == 2);
        byte[] look = Piece(0xD9402, [0x1F, 0x7C]), changed = Piece(Place(number.At) + 1, [0x34, 0x12]);
        That("a number of the program is the patch's", PatchedGame.Make(original, [.. "PATCH"u8, .. look, .. changed, .. "EOF"u8], "n").Numbers is { Count: 1 } numbers && numbers[number.At] == 0x1234);
        That("not in a routine that is another", PatchedGame.Make(original, [.. "PATCH"u8, .. look, .. changed, .. Piece(Place(number.From), [0x6B]), .. "EOF"u8], "n").Numbers is not { Count: > 0 });

        Doors(original);
        Map(original);

        // New games, each in a program of its own: the console is one in a program
        string[] starts = ["original", .. Enumerable.Range(0, SharedCode.Known.Length).Where(i => SharedCode.Known[i].Rule is HackRule.FlyToZebes or HackRule.StartAtZebes or HackRule.StartAtShip).Select(i => $"{i}")];
        foreach (var (start, said) in starts.AsParallel().AsOrdered().WithDegreeOfParallelism(6).Select(s => (s, Run(path, "begins", s))))
        {
            string name = start == "original" ? start : $"{SharedCode.Known[int.Parse(start)].Rule} ({start})";
            bool flies = start != "original" && SharedCode.Known[int.Parse(start)].Rule is HackRule.FlyToZebes or HackRule.StartAtZebes;
            That($"a new game, {name}: {said}", said.StartsWith(start == "original" ? "room DF45 " : "room 91F8 ") && said.Contains(" 22 ") == flies);
        }
        Console.WriteLine(s_wrong == 0 ? "OK" : $"{s_wrong} WRONG");
        return s_wrong == 0 ? 0 : 1;
    }

    private static string Run(params string[] with)
    {
        using Process child = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, with) { RedirectStandardOutput = true })!;
        using var late = new Timer(_ => child.Kill(), null, 90000, -1);
        string said = child.StandardOutput.ReadToEnd().Trim();
        child.WaitForExit();
        return said;
    }

    /// <summary>From the title to the moment that Samus can move: where, and the game's states on the way.</summary>
    public static void Begins(GameAssets original, string which) => Begins(which == "original" ? original : With(original, int.Parse(which)));

    public static void Begins(GameAssets assets)
    {
        var console = new SnesConsole(assets, null);
        byte[] pixels = new byte[256 * 4 * 240];
        console.Ppu.SetOutput(pixels, 256 * 4);
        var states = new List<int>();
        int frame = 0;
        for (; frame < 40000 && Word(console, StateAt) != 8; frame++)
        {
            if (states.Count == 0 || states[^1] != Word(console, StateAt))
                states.Add(Word(console, StateAt));
            console.RunFrame(frame % 16 < 4 ? 0x8 : 0);
        }
        for (int i = 0; i < 600; i++)   // on, for a while: the landing
            console.RunFrame(0);
        Console.WriteLine($"room {Word(console, RoomAt):X4} in {frame} frames, energy {Word(console, 0x9C2)}, bosses of Ceres {console.Memory[0xD82E]:X2}, now state {Word(console, StateAt):X}; states {string.Join(' ', states.Select(s => $"{s:X}"))}");
    }

    /// <summary>With the fast doors, the picture and Samus end where they do in the original, with half the scrolling.</summary>
    private static void Doors(GameAssets original)
    {
        byte[] rom = original.MakeImage();
        var doors = AssetBuilder.Rooms(rom, true).Order().SelectMany(r => AssetBuilder.Doors(rom, r, true)).Distinct()
            .Where(d => BitConverter.ToUInt16(rom, 3 << 15 | d & 0x7fff) is var to && to > 0x9000 && to < 0xDF00)   // not to Ceres
            .GroupBy(d => rom[(3 << 15 | d & 0x7fff) + 3] & 3).SelectMany(g => g.Where((_, i) => i % 7 == 0).Take(8)).ToList();
        var usual = Enter(original, doors);
        var fast = Enter(With(original, 0), doors);
        int same = 0;
        for (int i = 0; i < doors.Count; i++)
        {
            // Where Samus is differs by a part of one of her steps, and then the game puts her on a line of 8
            bool right = usual[i].Where == fast[i].Where && fast[i].Frames < usual[i].Frames - 20 && Math.Abs(usual[i].Samus.X - fast[i].Samus.X) <= 8 && Math.Abs(usual[i].Samus.Y - fast[i].Samus.Y) <= 8;
            if (right)
                same++;
            else
                That($"fast door {doors[i]:X4} (to {rom[(3 << 15 | doors[i] & 0x7fff) + 3] & 3}): {fast[i]}, the original {usual[i]}", false);
        }
        That($"fast doors: {same} of {doors.Count} end as the original's, in {usual.Average(f => f.Frames) - fast.Average(f => f.Frames):0} frames less", same == doors.Count && same > 20);
    }

    private static List<(string Where, (short X, short Y) Samus, int Frames)> Enter(GameAssets assets, List<int> doors)
    {
        SnesConsole console = Walk.ToLandingSite(assets);
        var moment = new Moment(console);
        var all = new List<(string, (short, short), int)>();
        foreach (int door in doors)
        {
            moment.GoBack();
            Word(console, DoorAt, door);
            Word(console, 0x99C, 0xE17D);
            Word(console, 0xE16, 0);
            Word(console, StateAt, 9);
            int frames = 0;
            while (Word(console, StateAt) != 8 && frames++ < 1500)
                console.RunFrame(0);
            // The camera, and Samus
            all.Add(($"room {Word(console, RoomAt):X4}, picture {Word(console, 0x911):X4} {Word(console, 0x915):X4}", ((short)Word(console, 0xAF6), (short)Word(console, 0xAFA)), frames));
        }
        return all;
    }

    private static void Map(GameAssets original)
    {
        int whole = Array.FindIndex(SharedCode.Known, k => k.Rule == HackRule.WholeMapSaved);
        var random = new Random(1);
        byte[] map = new byte[7 * 256];
        for (int i = 0; i < map.Length; i++)   // as a player who saw all of large maps: more than half of each
            map[i] = i % 32 < 20 ? (byte)random.Next(1, 256) : (byte)0;
        SnesConsole console = Walk.ToLandingSite(With(original, whole));
        Span<byte> its = new((byte*)Ram.explored_map_tiles_saved, map.Length);
        map.CopyTo(its);
        // The area that Samus is in has its own
        map.AsSpan(Word(console, 0x79F) * 256, 256).CopyTo(new(Ram.map_tiles_explored, 256));
        SaveFile.SaveToSram(1);
        its.Clear();
        bool read = !SaveFile.LoadFromSram(1);
        int lost = Enumerable.Range(0, map.Length).Count(i => ((byte*)Ram.explored_map_tiles_saved)[i] != map[i]);
        That($"all of the map is in a save ({lost} tiles lost)", read && lost == 0);
        byte[] save = console.Save.ToArray();
        console = Walk.ToLandingSite(original);
        save.CopyTo(console.Save);
        That("the original reads that save", !SaveFile.LoadFromSram(1));
        SaveFile.SaveToSram(1);
        That("and leaves the rest alone in its own", console.Save[0x1324..0x1FE0].SequenceEqual(save.AsSpan(0x1324..0x1FE0)));
    }

    private static void That(string name, bool right)
    {
        Console.WriteLine($"{(right ? "ok   " : "WRONG")} {name}");
        if (!right)
            s_wrong++;
    }
}
