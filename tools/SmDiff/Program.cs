using System.Diagnostics;
using Norforge.Reference;
using Norforge.Snes;

// The C# port against sm's C code.
//   SmDiff ppu [seed] [frames]                  the PPU alone on random pictures; needs no ROM
//   SmDiff rom <file> [frames] [both|c|rom|csharp|csharpandc] [idle|seed] [first frame with buttons] [save] [menus|intro]   the game with random buttons (idle: none), drawn by both PPUs
//                                               save: made-up saves. menus: stays in the title and the menus, one button at a time
//                                               intro: the intro to its end, again and again, in both languages
// Exit code: 0 all the same, 1 a difference, 2 a wrong command.

byte[] pixels = new byte[ReferenceEngine.PixelsPitch * Ppu.Height];
var ppu = new Ppu();
ppu.SetOutput(pixels, ReferenceEngine.PixelsPitch);

switch (args)
{
    case ["ppu", .. var rest]:
        return RandomPictures(rest.Length > 0 ? int.Parse(rest[0]) : 1, rest.Length > 1 ? int.Parse(rest[1]) : 1000);
    case ["rom", var file, .. var rest]:
        return Game(file, rest.Length > 0 ? int.Parse(rest[0]) : 3600, rest.Length > 1 ? Enum.Parse<ReferenceMode>(rest[1], true) : ReferenceMode.Both, rest.Contains("idle"), rest.Length > 2 && int.TryParse(rest[2], out int seed) ? seed : 1, rest.Length > 3 && int.TryParse(rest[3], out int from) ? from : 0, rest.Contains("save"), rest.Contains("menus"), rest.Contains("intro"));
    default:
        Console.Error.WriteLine("SmDiff ppu [seed] [frames]  |  SmDiff rom <file> [frames] [both|c|rom|csharp|csharpandc] [idle|seed] [first frame with buttons] [save] [menus|intro]");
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

int Game(string file, int frames, ReferenceMode mode, bool idle, int seed, int from, bool save, bool menus, bool intro)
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
    if (save)
        File.WriteAllBytes(Path.Combine("saves", "sm.srm"), MadeUpSaves(File.ReadAllBytes(file), seed, menus));
    ReferenceEngine.Start(file, mode);
    var random = new Random(seed);
    var clock = Stopwatch.StartNew();
    int buttons = 0, mismatches = 0, black = 0, state = -1, loudest = 0;
    bool mismatched = false;
    var pictures = new HashSet<ulong>();
    var digest = new System.IO.Hashing.XxHash3();   // to compare separate runs: memory, picture and sound of every frame
    short[] sound = new short[735 * 2];
    var states = new List<string>();
    var steps = new SortedDictionary<(int State, int Step), int>();   // of the menus: which were gone through
    var introSteps = new SortedDictionary<(bool Japanese, int Step), int>();
    int away = 0, introsEnded = 0, wait = 0;
    bool codeDone = false;
    for (int frame = 0; frame < frames; frame++)
    {
        if (idle || frame < from)
            buttons = 0;
        else if (frame % 12 == 0)
            buttons = random.Next(3) == 0 ? 1 << 3 : random.Next(0x1000);   // Start often: through the menus
        if (menus)
            PlayMenus(frame);
        if (intro)
            PlayIntro();
        ReferenceEngine.RunFrame(buttons);
        if (mode == ReferenceMode.CSharpAndC && CMachine.Difference is { Length: > 0 } wrong)
        {
            Console.WriteLine($"DIFFERENT: seed {seed}, frame {frame}, game state {ReferenceEngine.Ram[0x998]}, the C# game code:\n{wrong}");
            return 1;
        }
        ReferenceEngine.Replay(ppu);
        if (ReferenceEngine.Compare(ppu, pixels) is { } difference)
        {
            Console.WriteLine($"DIFFERENT: frame {frame}, {difference}");
            return 1;
        }
        // What the run went through: a stuck or black game would pass the comparison too
        if (!pixels.AsSpan().ContainsAnyExcept((byte)0))
            black++;
        ReferenceEngine.RenderAudio(sound);
        loudest = Math.Max(loudest, sound.Max(x => Math.Abs((int)x)));
        digest.Append(ReferenceEngine.Ram);
        digest.Append(pixels);
        digest.Append(System.Runtime.InteropServices.MemoryMarshal.AsBytes(sound.AsSpan()));
        pictures.Add(System.IO.Hashing.XxHash3.HashToUInt64(pixels));
        int now = ReferenceEngine.Ram[0x998];   // game_state
        if (now != state)
            states.Add($"{frame}:{state = now}");
        if (now is 2 or 4)
        {
            (int, int) step = (now, ReferenceEngine.Ram[now == 2 ? 0xDE2 : 0x727]);   // game_options_screen_index, menu_index
            steps[step] = steps.GetValueOrDefault(step) + 1;
        }
        if (now == 30)
        {
            (bool, int) step = (ReferenceEngine.Ram[0x9E2] != 0, Word(0x1F51));   // japanese_text_flag, cinematic_function
            introSteps[step] = introSteps.GetValueOrDefault(step) + 1;
        }
        if (ReferenceEngine.Mismatch && !mismatched)
        {
            Console.WriteLine($"frame {frame}: sm's C and the ROM's own code disagree (see above)");
            mismatches++;
        }
        mismatched = ReferenceEngine.Mismatch;
    }
    Console.WriteLine($"PPU OK: {frames} frames, identical, {frames / clock.Elapsed.TotalSeconds:0} a second; sm against the ROM: {(mode == ReferenceMode.Both ? $"{mismatches} mismatches" : "not compared")}");
    Console.WriteLine($"{pictures.Count} different pictures, {black} black frames; game states (frame:state) {string.Join(' ', states)}");
    foreach (var menu in steps.GroupBy(s => s.Key.State))
        Console.WriteLine($"menu {menu.Key} (step:frames) {string.Join(' ', menu.Select(s => $"{s.Key.Step}:{s.Value}"))}");
    foreach (var language in introSteps.GroupBy(s => s.Key.Japanese))
        Console.WriteLine($"intro in {(language.Key ? "Japanese" : "English")}, {language.Count()} steps (function:frames) {string.Join(' ', language.Select(s => $"{s.Key.Step:X4}:{s.Value}"))}");
    if (intro)
        Console.WriteLine($"intros played to their end: {introsEnded}");
    if (codeDone)
        Console.WriteLine("the developers' code was entered");
    Console.WriteLine($"digest of memory, pictures and sound: {digest.GetCurrentHashAsUInt64():x16} (loudest sample {loudest})");
    if (mode is ReferenceMode.CSharp or ReferenceMode.CSharpAndC)
    {
        Console.WriteLine($"C# game code: {(mode == ReferenceMode.CSharpAndC ? "every frame as the C's" : "not compared")}. Called in the C from startup, title, menus and intro: "
            + (string.Join(", ", CMachine.CallsToC.Where(c => c.Key.State is 0 or 1 or 2 or 4 or 30).Select(c => $"{c.Key.What} {c.Key.Address:X6} x{c.Value}")) is { Length: > 0 } calls ? calls : "nothing"));
    }
    if (black > frames / 2)
    {
        Console.WriteLine("FAILED: most frames are black, the pictures were not really compared");
        return 1;
    }
    return mismatches == 0 ? 0 : 1;

    int Word(int at) => ReferenceEngine.Ram[at] | ReferenceEngine.Ram[at + 1] << 8;
    void PokeWord(int at, int value)
    {
        ReferenceEngine.Poke(at, (byte)value);
        ReferenceEngine.Poke(at + 1, (byte)(value >> 8));
    }

    // The first time through the menus; then from the title at once, as a new game does. Buttons for a frame, now after
    // a few frames, now after many: the pages' waits, and the scenes, are met at different moments
    void PlayIntro()
    {
        int now = ReferenceEngine.Ram[0x998];
        buttons = 0;
        if (idle)
            return;
        if (--wait < 0)
        {
            wait = random.Next(3) == 0 ? random.Next(200) : random.Next(30);
            buttons = now is 2 or 4 ? 1 << 8 : 1 << random.Next(12);
        }
        if (now == 30)
            away = 0;
        else if (introSteps.Count > 0 && now == 1)
        {
            PokeWord(0x998, 30);
            PokeWord(0x1F51, 0xA395);   // cinematic_function: Intro_Initial
            PokeWord(0x9E2, random.Next(2));
            for (int i = 0; i < 11; i++)
                PokeWord(0x9AA + i * 2, 1 << random.Next(4, 16));   // the player's buttons, from button_config_up on
        }
        else if (introSteps.Count > 0 && now > 4)
        {
            if (away == 0)
                introsEnded++;
            if (++away == 20)
                ReferenceEngine.Poke(0x611, 3);   // coroutine_state_0: a soft reset
        }
    }

    // One button at a time, for two frames of four: more of the lines up and down than of those that leave
    void PlayMenus(int frame)
    {
        const int B = 1 << 0, Start = 1 << 3, Up = 1 << 4, Down = 1 << 5, A = 1 << 8;
        int now = ReferenceEngine.Ram[0x998];
        if (frame % 4 == 0)
            buttons = frame < from || idle ? 0 : random.Next(20) switch
            {
                < 5 => Down, < 9 => Up, < 13 => A, 13 => Start, 14 => B, < 18 => 1 << random.Next(12), _ => 0,
            };
        else if (frame % 4 == 2)
            buttons = 0;
        // Every other seed as the developers played: their flag set, and their buttons, held with Select and L or R
        if (seed % 2 == 0 && now is (1 or 2 or 4))
        {
            ReferenceEngine.Poke(0x5D1, 1);   // enable_debug
            if (frame % 4 == 0 && random.Next(15) == 0)
                buttons = 1 << 2 | 1 << random.Next(10, 12) | (random.Next(3) == 0 ? 0 : 1 << random.Next(12));
        }
        // The others, on the last line of the buttons' page: the developers' code. sm has no second controller, so
        // its keys (joypad2_new_keys) are written to the memory; now and then a wrong one
        else if (now == 2 && ReferenceEngine.Ram[0xDE2] == 7 && ReferenceEngine.Ram[0x99E] == 8 && ReferenceEngine.Ram[0xDE0] < 16)
        {
            int[] code = [0x20, 0x20, 0x20, 0x20, 0x10, 0x10, 0x10, 0x10, 0x10, 0x10, 0x4000, 0x40, 0x40, 0x80, 0x80, 0x80];
            buttons = 0;
            int key = random.Next(40) == 0 ? 0x100 : code[ReferenceEngine.Ram[0xDE0]];
            ReferenceEngine.Poke(0x91, (byte)key);
            ReferenceEngine.Poke(0x92, (byte)(key >> 8));
            codeDone |= ReferenceEngine.Ram[0xDE0] == 15 && key == 0x80;
        }
        // Elsewhere: soon back to the title
        away = now is 0 or 1 or 2 or 4 ? 0 : away + 1;
        if (away > 20)
            ReferenceEngine.Poke(0x611, 3);   // coroutine_state_0: a soft reset
    }
}

// Saves with random maps. The game looks for the first good one: the seed says which that is (the ones before it have no
// checksum, so they are cleared), and whether its checksum is the one at the start of the memory or the copy at the end.
static byte[] MadeUpSaves(byte[] rom, int seed, bool varied)
{
    var random = new Random(seed);
    const int Size = 0xDE1C - 0xD7C0, Map = 0xD91C - 0xD7C0;
    byte[] sram = new byte[0x2000];
    Span<ushort> words = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, ushort>(sram.AsSpan());
    for (int slot = 0; slot < 3; slot++)
    {
        int at = BitConverter.ToUInt16(rom, 0x812b + slot * 2);   // 81:812B, where each slot is
        random.NextBytes(sram.AsSpan(at + Map, Size - Map));
        sram[at + 0x20] = 99;   // some energy: the rest is as a new game
        if (varied)
        {
            void Set(int offset, int value) => BitConverter.TryWriteBytes(sram.AsSpan(at + offset), (ushort)value);
            for (int i = 0x10; i <= 0x1C; i += 2)
                Set(i, 1 << random.Next(4, 16));   // the buttons, some that cannot be chosen
            Set(0x20, random.Next(1500));   // energy, of so much, minutes, hours
            Set(0x22, random.Next(1500));
            Set(0x3C, random.Next(60));
            Set(0x3E, random.Next(100));
            Set(0x40, random.Next(2));   // Japanese, moon walk, icon cancel
            Set(0x42, random.Next(2));
            Set(0x48, random.Next(2));
            Set(0x154, new[] { 0, 5, 31, 34 }[random.Next(4)]);   // where the game goes on
        }
        ushort sum = 0;
        foreach (ushort word in words.Slice(at / 2, Size / 2))
            sum += word;
        if (slot < seed % 3)
            continue;
        int sums = seed / 3 % 2 == 0 ? 0 : 0x1FF0;
        words[sums / 2 + slot] = sum;
        words[sums / 2 + 4 + slot] = (ushort)~sum;
    }
    return sram;
}
