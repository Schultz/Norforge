using System.Diagnostics;
using Norforge.Reference;
using Norforge.Snes;

// The C# port against sm's C code.
//   SmDiff ppu [seed] [frames]                  the PPU alone on random pictures; needs no ROM
//   SmDiff rom <file> [frames] [both|c|rom] [idle|seed]   the game with random buttons (idle: none), drawn by both PPUs
// Exit code: 0 all the same, 1 a difference, 2 a wrong command.

byte[] pixels = new byte[ReferenceEngine.PixelsPitch * Ppu.Height];
var ppu = new Ppu();
ppu.SetOutput(pixels, ReferenceEngine.PixelsPitch);

switch (args)
{
    case ["ppu", .. var rest]:
        return RandomPictures(rest.Length > 0 ? int.Parse(rest[0]) : 1, rest.Length > 1 ? int.Parse(rest[1]) : 1000);
    case ["rom", var file, .. var rest]:
        return Game(file, rest.Length > 0 ? int.Parse(rest[0]) : 3600, rest.Length > 1 ? Enum.Parse<ReferenceMode>(rest[1], true) : ReferenceMode.Both, rest.Contains("idle"), rest.Length > 2 && int.TryParse(rest[2], out int seed) ? seed : 1);
    default:
        Console.Error.WriteLine("SmDiff ppu [seed] [frames]  |  SmDiff rom <file> [frames] [both|c|rom] [idle|seed]");
        return 2;
}

int RandomPictures(int seed, int frames)
{
    var random = new Random(seed);
    int[] memoryPorts = [0x02, 0x03, 0x04, 0x15, 0x16, 0x17, 0x18, 0x19, 0x21, 0x22];
    long lit = 0;
    ReferenceEngine.PpuOnly.Init();
    for (int frame = 0; frame < frames; frame++)
    {
        // Memories: a part of each written anew, now and then through a read
        ReferenceEngine.PpuOnly.Write(0x15, random.Next(256));
        ReferenceEngine.PpuOnly.Write(0x16, random.Next(256));
        ReferenceEngine.PpuOnly.Write(0x17, random.Next(256));
        for (int i = frame == 0 ? 0x20000 : random.Next(4000); i > 0; i--)
            ReferenceEngine.PpuOnly.Write(0x18 + (i & 1), random.Next(3) == 0 ? 0 : random.Next(256));
        for (int i = random.Next(600); i > 0; i--)
            ReferenceEngine.PpuOnly.Write(0x22, random.Next(256));
        ReferenceEngine.PpuOnly.Write(0x02, random.Next(4) == 0 ? random.Next(256) : 0);
        ReferenceEngine.PpuOnly.Write(0x03, random.Next(256) & 0x81);
        for (int i = random.Next(800); i > 0; i--)
            ReferenceEngine.PpuOnly.Write(0x04, random.Next(256));
        for (int i = random.Next(12); i > 0; i--)
            ReferenceEngine.PpuOnly.Read(0x34 + random.Next(12));

        // Every register, then some again between the lines, as the game's HDMA does
        for (int adr = 0; adr < 0x34; adr++)
            if (!memoryPorts.Contains(adr))
                for (int twice = 0; twice < 2; twice++)
                    ReferenceEngine.PpuOnly.Write(adr, Value(adr));
        for (int line = 0; line <= Ppu.Height; line++)
        {
            ReferenceEngine.PpuOnly.Line(line);
            for (int i = random.Next(4); i > 0; i--)
            {
                int adr = random.Next(0x34);
                if (!memoryPorts.Contains(adr))
                    ReferenceEngine.PpuOnly.Write(adr, Value(adr));
            }
        }
        ReferenceEngine.PpuOnly.Vblank();

        ReferenceEngine.Replay(ppu);
        if (ReferenceEngine.Compare(ppu, pixels) is { } difference)
        {
            Console.WriteLine($"DIFFERENT: seed {seed}, frame {frame}, {difference}");
            return 1;
        }
        foreach (byte b in pixels)
            if (b != 0) lit++;
    }
    Console.WriteLine($"OK: seed {seed}, {frames} random pictures, identical ({100.0 * lit / frames / (256 * 224 * 3):0} % of the color bytes lit)");
    return 0;

    int Value(int adr) => adr switch
    {
        0x00 => random.Next(20) == 0 ? 0x80 : random.Next(1, 16),   // rarely blank
        0x05 => random.Next(3) == 0 ? 7 : 0x09,                     // the two modes the renderer has
        0x1b or 0x1e => random.Next(4),                             // mode 7: a scale that shows something
        0x1c or 0x1d => random.Next(2) == 0 ? 0 : 0xff,
        _ => random.Next(256),
    };
}

int Game(string file, int frames, ReferenceMode mode, bool idle, int seed)
{
    if (RomFile.Problem(file) is { } problem)
    {
        Console.Error.WriteLine(problem);
        return 2;
    }
    file = Path.GetFullPath(file);
    string folder = Directory.CreateTempSubdirectory("smdiff").FullName;   // the game's saves: not the player's
    Directory.CreateDirectory(Path.Combine(folder, "saves"));
    Environment.CurrentDirectory = folder;
    ReferenceEngine.Start(file, mode);
    var random = new Random(seed);
    var clock = Stopwatch.StartNew();
    int buttons = 0, mismatches = 0, black = 0, state = -1;
    bool mismatched = false;
    var pictures = new HashSet<ulong>();
    var states = new List<string>();
    for (int frame = 0; frame < frames; frame++)
    {
        if (idle)
            buttons = 0;
        else if (frame % 12 == 0)
            buttons = random.Next(3) == 0 ? 1 << 3 : random.Next(0x1000);   // Start often: through the menus
        ReferenceEngine.RunFrame(buttons);
        ReferenceEngine.Replay(ppu);
        if (ReferenceEngine.Compare(ppu, pixels) is { } difference)
        {
            Console.WriteLine($"DIFFERENT: frame {frame}, {difference}");
            return 1;
        }
        // What the run went through: a stuck or black game would pass the comparison too
        if (!pixels.AsSpan().ContainsAnyExcept((byte)0))
            black++;
        pictures.Add(System.IO.Hashing.XxHash3.HashToUInt64(pixels));
        int now = ReferenceEngine.Ram[0x998];   // game_state
        if (now != state)
            states.Add($"{frame}:{state = now}");
        if (ReferenceEngine.Mismatch && !mismatched)
        {
            Console.WriteLine($"frame {frame}: sm's C and the ROM's own code disagree (see above)");
            mismatches++;
        }
        mismatched = ReferenceEngine.Mismatch;
    }
    Console.WriteLine($"PPU OK: {frames} frames, identical, {frames / clock.Elapsed.TotalSeconds:0} a second; sm against the ROM: {(mode == ReferenceMode.Both ? $"{mismatches} mismatches" : "not compared")}");
    Console.WriteLine($"{pictures.Count} different pictures, {black} black frames; game states (frame:state) {string.Join(' ', states)}");
    if (black > frames / 2)
    {
        Console.WriteLine("FAILED: most frames are black, the pictures were not really compared");
        return 1;
    }
    return mismatches == 0 ? 0 : 1;
}
