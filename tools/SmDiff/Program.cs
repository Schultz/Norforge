using System.Diagnostics;
using Norforge;
using Norforge.Reference;
using Norforge.Snes;

// The C# port against sm's C code.
//   SmDiff ppu [seed] [frames]                  the PPU alone on random pictures; needs no ROM
//   SmDiff rom <file> [frames] [both|c|rom|csharp|csharpandc] [idle|seed] [first frame with buttons] [save] [menus|intro|play|bosses]   the game with random buttons (idle: none), drawn by both PPUs
//                                               save: made-up saves. menus: stays in the title and the menus, one button at a time
//                                               intro: the intro to its end, again and again, in both languages
//                                               play: room after room, any of the game's, with random equipment and buttons
//                                               calls: with play or bosses, also single functions from random states (SMDIFF_ONLY: one)
//                                               alone: with mode c, the C# console plays beside the C, each its own game
//                                               mods: with alone, the mods built beside Norforge.exe run with it: they must change nothing
//                                               bosses: the same in the rooms of bosses and the like, with long fights
// Exit code: 0 all the same, 1 a difference, 2 a wrong command.

// Torizos, Spore Spawn, Kraid, Crocomire, Phantoon, Botwoon, Draygon, Shaktool, Ridley, Tourian with Mother Brain, the
// statues, and rooms with something that is nowhere else
int[] BossRooms = [0x9804, 0x9DC7, 0xA59F, 0xA98D, 0xB283, 0xB32E, 0xCD13, 0xD95E, 0xDA60, 0xD8C5, 0xDD58, 0xDCB1, 0xDC65, 0xDCFF, 0xDAE1, 0xDB31, 0xDB7D, 0xDBCD, 0xDC19, 0xA66A, 0x9879, 0x9CB3, 0x9F11, 0xB6EE, 0xCC27];
byte[] pixels = new byte[ReferenceEngine.PixelsPitch * Ppu.Height];
var ppu = new Ppu();
ppu.SetOutput(pixels, ReferenceEngine.PixelsPitch);

switch (args)
{
    case ["ppu", .. var rest]:
        return RandomPictures(rest.Length > 0 ? int.Parse(rest[0]) : 1, rest.Length > 1 ? int.Parse(rest[1]) : 1000);
    case ["rom", var file, .. var rest]:
        return PlayGame(file, rest.Length > 0 ? int.Parse(rest[0]) : 3600, rest.Length > 1 ? Enum.Parse<ReferenceMode>(rest[1], true) : ReferenceMode.Both, rest.Contains("idle"), rest.Length > 2 && int.TryParse(rest[2], out int seed) ? seed : 1, rest.Length > 3 && int.TryParse(rest[3], out int from) ? from : 0, rest.Contains("save"), rest.Contains("menus"), rest.Contains("intro"), rest.Contains("play") || rest.Contains("bosses"), rest.Contains("bosses"), rest.Contains("calls"), rest.Contains("alone"), rest.Contains("mods"), rest.Contains("wide") || rest.Contains("widegame"), rest.Contains("widegame"));
    default:
        Console.Error.WriteLine("SmDiff ppu [seed] [frames]  |  SmDiff rom <file> [frames] [both|c|rom|csharp|csharpandc] [idle|seed] [first frame with buttons] [save] [menus|intro|play|bosses]");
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

int PlayGame(string file, int frames, ReferenceMode mode, bool idle, int seed, int from, bool save, bool menus, bool intro, bool play, bool bosses, bool calls, bool alone, bool mods, bool wide, bool wideGame)
{
    if (RomFile.Problem(file) is { } problem)
    {
        Console.Error.WriteLine(problem);
        return 2;
    }
    file = Path.GetFullPath(file);
    string builtMods = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/Norforge/bin/Release/net10.0/Mods"));
    string folder = Directory.CreateTempSubdirectory("smdiff").FullName;   // the game's saves: not the player's
    Directory.CreateDirectory(Path.Combine(folder, "saves"));
    Environment.CurrentDirectory = folder;
    if (save)
        File.WriteAllBytes(Path.Combine("saves", "sm.srm"), MadeUpSaves(File.ReadAllBytes(file), seed, menus));
    if (save && alone)
        File.Copy(Path.Combine("saves", "sm.srm"), Path.Combine("saves", "ours.srm"));
    ReferenceEngine.Start(file, mode);
    var ours = alone ? new Norforge.SuperMetroid.SnesConsole(BuiltAssets(file, folder), Path.Combine("saves", "ours.srm")) : null;
    byte[] oursPixels = new byte[pixels.Length];
    short[] oursSound = new short[735 * 2];
    ours?.Ppu.SetOutput(oursPixels, 256 * 4);
    ModWatch? modWatch = mods && ours != null ? new ModWatch(ours.Ppu, folder, builtMods) : null;
    // The achievements look only: the frames stay as the C's
    var earned = new List<string>();
    int nowFrame = 0;
    var achievements = ours != null ? new Norforge.Achievements.GameWatch(new(folder, true), (list, fromSave) =>
        earned.AddRange(list.Select(a => $"{a.Id}{(fromSave ? " (from a save)" : "")} at {nowFrame}, state {ReferenceEngine.Ram[0x998]}, room {Word(0x79B):X4}"))) : null;
    WideWatch? wideWatch = wide && ours != null ? new WideWatch(ours.Ppu, wideGame) : null;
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
    var doors = play ? AllDoors(File.ReadAllBytes(file)) : ([], []);
    if (bosses)
        doors.Item1 = [.. doors.Item1.Where(d => BossRooms.Contains(BitConverter.ToUInt16(File.ReadAllBytes(file), 0x18000 | d & 0x7FFF)))];
    var rooms = new SortedSet<int>();
    int stay = 0, held = 0, nextDoor = 0, swing = 0, fight = 0;
    bool codeDone = false;
    int played = 0;
    // SMDIFF_SECONDS: an end by the clock, whatever the frames
    double seconds = double.TryParse(Environment.GetEnvironmentVariable("SMDIFF_SECONDS"), out double limit) ? limit : double.MaxValue;
    long begun = Stopwatch.GetTimestamp();
    ReferenceEngine.Watch();
    var randomCalls = calls ? new RandomCalls(seed, Environment.GetEnvironmentVariable("SMDIFF_ONLY")) : null;
    var watch = new Thread(() =>
    {
        while (true)
        {
            Thread.Sleep(1000);
            if (Stopwatch.GetElapsedTime(Volatile.Read(ref begun)).TotalSeconds < 8)
                continue;
            Console.Error.WriteLine($"STUCK: seed {seed}, game state {ReferenceEngine.Ram[0x998]}, room {Word(0x79B):X4}, {randomCalls?.Now} in {ReferenceEngine.Where()}");
            Environment.Exit(4);
        }
    }) { IsBackground = true };
    watch.Start();
    for (int frame = 0; frame < frames; frame++)
    {
        Volatile.Write(ref begun, Stopwatch.GetTimestamp());
        if (clock.Elapsed.TotalSeconds > seconds)
        {
            frames = frame;
            break;
        }
        if (idle || frame < from)
            buttons = 0;
        else if (frame % 12 == 0)
            buttons = random.Next(3) == 0 ? 1 << 3 : random.Next(0x1000);   // Start often: through the menus
        if (menus)
            PlayMenus(frame);
        if (intro)
            PlayIntro();
        if (play)
            PlayRooms();
        ReferenceEngine.RunFrame(buttons);
        ours?.RunFrame(modWatch?.Begin(buttons) ?? buttons);
        nowFrame = frame;
        achievements?.Frame();
        wideWatch?.End(oursPixels);
        modWatch?.End(oursPixels);
        if (mode == ReferenceMode.CSharpAndC && CMachine.Difference is { Length: > 0 } wrong)
        {
            Console.WriteLine($"\nDIFFERENT: seed {seed}, frame {frame}, game state {ReferenceEngine.Ram[0x998]}, room {Word(0x79B):X4}, area {Word(0x79F)}, menu {Word(0x727)}, the C# game code:\n{wrong}");
            return 1;
        }
        ReferenceEngine.Replay(ppu);
        if (ReferenceEngine.Compare(ppu, pixels) is { } difference)
        {
            Console.WriteLine($"\nDIFFERENT: frame {frame}, {difference}");
            return 1;
        }
        // What the run went through: a stuck or black game would pass the comparison too
        if (!pixels.AsSpan().ContainsAnyExcept((byte)0))
            black++;
        ReferenceEngine.RenderAudio(sound);
        if (ours != null)
        {
            ours.RenderAudio(oursSound);
            string? other = ReferenceEngine.First("RAM", ReferenceEngine.Ram, ours.Memory) ?? ReferenceEngine.First("save", ReferenceEngine.Save, ours.Save)
                ?? ReferenceEngine.Compare(ours.Ppu, oursPixels) ?? ReferenceEngine.First("sound chip's registers", ReferenceEngine.SoundRegisters, ours.Sound.Registers)
                ?? ReferenceEngine.First("sound chip's memory", ReferenceEngine.SoundMemory, ours.Sound.Memory) ?? ReferenceEngine.First<short>("sound", sound, oursSound);
            if (other != null && !wideGame)
            {
                wideWatch?.SaveDifference(ReferenceEngine.Pixels, oursPixels);
                Console.WriteLine($"\nDIFFERENT: seed {seed}, frame {frame}, game state {ReferenceEngine.Ram[0x998]}, room {Word(0x79B):X4}, the C# console: {other}");
                return 1;
            }
        }
        loudest = Math.Max(loudest, sound.Max(x => Math.Abs((int)x)));
        if (rooms.Count > 0 && ReferenceEngine.Ram[0x998] == 8)
            for (int i = 0; i < 300 && randomCalls is not null; i++)
            {
                Volatile.Write(ref begun, Stopwatch.GetTimestamp());
                randomCalls.Call(1);
            }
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
    Console.WriteLine($"\nPPU OK: {frames} frames, identical, {frames / clock.Elapsed.TotalSeconds:0} a second; sm against the ROM: {(mode == ReferenceMode.Both ? $"{mismatches} mismatches" : "not compared")}");
    Console.WriteLine($"{pictures.Count} different pictures, {black} black frames; game states (frame:state) {string.Join(' ', states)}");
    foreach (var menu in steps.GroupBy(s => s.Key.State))
        Console.WriteLine($"menu {menu.Key} (step:frames) {string.Join(' ', menu.Select(s => $"{s.Key.Step}:{s.Value}"))}");
    foreach (var language in introSteps.GroupBy(s => s.Key.Japanese))
        Console.WriteLine($"intro in {(language.Key ? "Japanese" : "English")}, {language.Count()} steps (function:frames) {string.Join(' ', language.Select(s => $"{s.Key.Step:X4}:{s.Value}"))}");
    if (intro)
        Console.WriteLine($"intros played to their end: {introsEnded}");
    if (play)
        Console.WriteLine($"rooms: {rooms.Count} of {doors.Item1.Concat(doors.Item2).Count()} doors: {string.Join(' ', rooms.Select(x => $"{x:X4}"))}");
    if (codeDone)
        Console.WriteLine("the developers' code was entered");
    Console.WriteLine($"digest of memory, pictures and sound: {digest.GetCurrentHashAsUInt64():x16} (loudest sample {loudest})");
    bool callsSame = randomCalls?.Report() ?? true;
    if (mode == ReferenceMode.CSharpAndC)
        Console.WriteLine("C# game code: every frame as the C's");
    if (Environment.GetEnvironmentVariable("SMDIFF_COVER") is { } cover && typeof(Norforge.SuperMetroid.GameCode).GetField("Reached") is { } reached)
        File.WriteAllLines(cover, ((HashSet<string>)reached.GetValue(null)!).Order());   // of tools/Translate --cover
    if (achievements != null)
        Console.WriteLine($"achievements: {(earned.Count == 0 ? "none" : string.Join("; ", earned))}");
    modWatch?.Report();
    wideWatch?.Report();
    if (ours != null)
        Console.WriteLine("The C# console alone: every frame and sound as the C's");
    if (black > frames / 2)
    {
        Console.WriteLine("FAILED: most frames are black, the pictures were not really compared");
        return 1;
    }
    return mismatches == 0 && callsSame ? 0 : 1;

    int Word(int at) => ReferenceEngine.Ram[at] | ReferenceEngine.Ram[at + 1] << 8;
    void Poke(int at, byte value)
    {
        ReferenceEngine.Poke(at, value);
        if (ours != null)
            ours.Memory[at] = value;
    }
    void PokeWord(int at, int value)
    {
        Poke(at, (byte)value);
        Poke(at + 1, (byte)(value >> 8));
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
                Poke(0x611, 3);   // coroutine_state_0: a soft reset
        }
    }

    // From the title to a place on Zebes or to Ceres; then through doors taken from the ROM, not from the room. Now and
    // then Samus is moved in the room, the enemies are made weak, and a state that takes long to reach is entered
    void PlayRooms()
    {
        const int B = 1 << 0, Y = 1 << 1, Select = 1 << 2, Start = 1 << 3, Up = 1 << 4, Down = 1 << 5, Left = 1 << 6, Right = 1 << 7;
        const int A = 1 << 8, X = 1 << 9, L = 1 << 10, R = 1 << 11;
        int now = ReferenceEngine.Ram[0x998];
        if (now == 1 && frame_() > 200)
        {
            bool ceres = random.Next(bosses ? 12 : 5) == 0;
            Equip(ceres);
            int[] standard = [0x800, 0x400, 0x200, 0x100, 0x40, 0x80, 0x8000, 0x2000, 0x4000, 0x20, 0x10];
            for (int i = 0; i < standard.Length; i++)
                PokeWord(0x9AA + i * 2, standard[i]);
            PokeWord(0x79F, random.Next(6));   // area_index, load_station_index
            PokeWord(0x78B, 0);
            PokeWord(0xD914, ceres ? 31 : 5);   // loading_game_state
            PokeWord(0x998, ceres ? 31 : 6);
            stay = 0;
            buttons = 0;
            return;
        }
        if (rooms.Count == 0 && now is 0 or 1)
        {
            buttons = 0;
            return;
        }
        if (--wait < 0)
        {
            wait = random.Next(3) == 0 ? random.Next(60) : random.Next(12);
            held = random.Next(10) switch { < 4 => Right, < 8 => Left, 8 => Up, _ => Down };
            if (random.Next(4) == 0) held |= random.Next(2) == 0 ? Up : Down;
            if (random.Next(3) == 0) held |= X;
            if (random.Next(2) == 0) held |= A;
            if (random.Next(2) == 0) held |= B;
            if (random.Next(8) == 0) held |= Y;
            if (random.Next(8) == 0) held |= L;
            if (random.Next(8) == 0) held |= R;
            if (random.Next(10) == 0) held = Select;
            if (random.Next(40) == 0) held = Down | L | R | X;   // a crystal flash, if a power bomb is there
            if (random.Next(60) == 0 || now is > 11 and < 27 && random.Next(4) == 0) held = Start;
        }
        buttons = held & (random.Next(6) == 0 ? ~X : ~0);
        if (now == 8 && swing > 0)
        {
            swing--;
            buttons = X | (swing > 120 ? Up : swing / 25 % 2 == 0 ? Left : Right) | (swing == 1 ? A : 0);
        }
        else if (now == 8 && bosses && --fight > 0)
        {
            // At the first enemy, from near, whatever it does: mostly missiles
            int dx = (short)(Word(0xF7A) - Word(0xAF6)), dy = (short)(Word(0xF7E) - Word(0xAFA));
            buttons = (dx > 0 ? Right : Left) | (dy < -40 ? Up : 0) | (fight % 8 < 4 ? X : 0) | (held & A);
            if (Math.Abs(dx) < 60 && fight % 3 != 0)
                buttons &= ~(Left | Right);
        }
        else if (now == 8 && bosses && fight < -200 && random.Next(100) == 0)
        {
            fight = random.Next(200, 900);
            if (random.Next(2) == 0)
                MoveSamus(Word(0xF7A) + random.Next(-130, 130), Word(0xF7E) + random.Next(-20, 60));
            PokeWord(0x9D2, random.Next(3));
        }
        away = now is 7 or 8 ? 0 : away + 1;
        if (away > (now == 39 ? 14000 : 1500))
        {
            Poke(0x611, 3);   // coroutine_state_0: a soft reset
            away = 0;
        }
        if (now is 2 or 4 or 5 or >= 19 and <= 26 && Word(0x79F) > 5)
            PokeWord(0x79F, 0);   // area_index: the map that follows has no Ceres
        if (now != 8)
            return;
        rooms.Add(Word(0x79B));
        if (random.Next(400) == 0)
            for (int i = 0; i < 32; i++)
                if (Word(0xF8C + i * 64) is > 0 and < 0x7000)
                    PokeWord(0xF8C + i * 64, random.Next(2) == 0 ? 1 : random.Next(1, Word(0xF8C + i * 64) + 1));   // health
        if (bosses && random.Next(200) == 0)
        {
            PokeWord(0x9C2, 1499);
            for (int i = 0x9C6; i <= 0x9CE; i += 4)
                PokeWord(i, 50);
            PokeWord(0x9CC, 50);
            PokeWord(0x9C8, 50);
        }
        // What random buttons rarely do: next to a block that is something, or to an enemy; about to shine; a countdown; ...
        if (random.Next(bosses ? 500 : 120) == 0)
            NextToSomething();
        if (random.Next(400) == 0)
            PokeWord(0x9D2, random.Next(6));   // hud_item_index
        if (random.Next(300) == 0)
            PokeWord(0xA68, 180);   // timer_for_shinesparks_startstop
        if (random.Next(500) == 0)
            PokeWord(0xB3E, 0x401);   // speed_boost_counter
        if (random.Next(2500) == 0 && Word(0x943) == 0)
            PokeWord(0x943, inCeresNow() ? 1 : 2);   // timer_status
        if (random.Next(1500) == 0)
        {
            PokeWord(0x9C2, 30);   // what a crystal flash asks for
            PokeWord(0x9D6, 0);
            PokeWord(0x9C6, 20);
            PokeWord(0x9CA, 20);
            PokeWord(0x9CE, 20);
            PokeWord(0x9D2, 3);
        }
        bool inCeresNow() => Word(0x79F) == 6;
        if (random.Next(bosses ? 900 : 300) == 0)
        {
            MoveSamus(random.Next(0x10000) % Math.Max(17, Word(0x7A5) * 16), random.Next(0x10000) % Math.Max(17, Word(0x7A7) * 16));   // room_width_in_blocks
        }
        if (--stay > 0)
            return;
        stay = bosses ? random.Next(1000, 7000) : random.Next(4) == 0 ? random.Next(2000) : random.Next(100, 700);
        bool inCeres = Word(0x79F) == 6;
        Equip(inCeres);
        if (bosses)
            for (int i = 0; i < 8; i++)
                Poke(0xD828 + i, 0);
        switch (random.Next(40))
        {
            case 0: PokeWord(0x9C2, 0); break;   // dead
            case 1: PokeWord(0x998, inCeres ? 32 : 35); return;
            case 2: PokeWord(0x998, 38); return;
        }
        ushort[] some = inCeres && random.Next(8) != 0 ? doors.Item2 : doors.Item1;
        // Each seed goes on where the one before stops, in the one order that all share
        int door = inCeres ? some[random.Next(some.Length)] : some[(int)((seed * (bosses ? 7L : 24L) + nextDoor++) * 211 % some.Length)];
        PokeWord(0x78D, door);   // door_def_ptr
        PokeWord(0x99C, 0xE17D);   // door_transition_function: DoorTransitionFunction_HandleElevator
        PokeWord(0xE16, 0);        // elevator_flags
        PokeWord(0x998, 9);

        int frame_() => played++;
    }

    void NextToSomething()
    {
        int wide = Word(0x7A5), high = Word(0x7A7);
        if (random.Next(3) == 0)
        {
            int enemy = 0xF78 + 64 * random.Next(32);
            if (Word(enemy) == 0)
                return;
            MoveSamus(Word(enemy + 2), Word(enemy + 6));
            return;
        }
        var some = new List<int>();
        for (int i = 0; i < Math.Min(wide * high, 0x3200); i++)   // no room is larger; a size not yet read could be
            if (Word(0x10002 + i * 2) >> 12 is not (0 or 1 or 8))   // level_data: neither air nor a slope nor solid
                some.Add(i);
        if (some.Count == 0)
            return;
        // Each kind as often as the others
        var kinds = some.GroupBy(i => Word(0x10002 + i * 2) >> 12).ToArray();
        int[] of = [.. kinds[random.Next(kinds.Length)]];
        int kind = of[random.Next(of.Length)];
        int x = kind % wide + random.Next(-1, 2), y = kind / wide + random.Next(-3, 4);
        if (Word(0x10002 + of[0] * 2) >> 12 == 0xE && random.Next(4) != 0)
        {
            // Below a grapple block: hold on to it, then swing
            y = kind / wide + random.Next(3, 7);
            PokeWord(0x9D2, 4);
            PokeWord(0x9A2, Word(0x9A2) | 0x4000);
            swing = 150;
        }
        MoveSamus(x * 16 + 8, y * 16 + 8);
    }

    void MoveSamus(int x, int y)
    {
        x = Math.Clamp(x, 16, Math.Max(16, Word(0x7A5) * 16 - 16));
        y = Math.Clamp(y, 16, Math.Max(16, Word(0x7A7) * 16 - 16));
        PokeWord(0xAF6, x);   // samus_x_pos, then what the camera takes for the last one, and the camera
        PokeWord(0xAFA, y);
        PokeWord(0xB10, x);
        PokeWord(0xB14, y);
        PokeWord(0x911, Math.Clamp(x - 128, 0, Math.Max(0, Word(0x7A5) * 16 - 256)));
        PokeWord(0x915, Math.Clamp(y - 112, 0, Math.Max(0, Word(0x7A7) * 16 - 224)));
    }

    void Equip(bool ceres)
    {
        int energy = random.Next(3) == 0 ? random.Next(1, 200) : 1499, items = ceres ? 0 : random.Next(0x10000) & 0xF32F, beams = ceres ? 0 : random.Next(16) | random.Next(2) << 12;
        if ((beams & 0xC) == 0xC)
            beams &= ~4;   // not Spazer and Plasma
        PokeWord(0x9C2, energy);
        PokeWord(0x9C4, 1499);
        for (int i = 0x9C6; i <= 0x9D0; i += 2)
            PokeWord(i, ceres ? 0 : random.Next(3) == 0 ? 0 : i < 0x9CA ? 230 : 50);
        PokeWord(0x9D4, ceres ? 0 : random.Next(5) * 100);   // reserve tanks
        PokeWord(0x9D6, Word(0x9D4));
        PokeWord(0x9C0, random.Next(3));
        PokeWord(0x9A2, items);
        PokeWord(0x9A4, items);
        PokeWord(0x9A6, beams);
        PokeWord(0x9A8, beams);
        PokeWord(0xA76, !ceres && random.Next(12) == 0 ? 0x8000 : 0);   // hyper_beam_flag
        for (int i = 0; i < 8; i++)
        {
            Poke(0xD828 + i, (byte)(random.Next(3) == 0 ? random.Next(8) : 0));   // boss_bits_for_area
            Poke(0xD820 + i, (byte)(random.Next(3) == 0 && !ceres ? random.Next(256) : 0));   // events_that_happened
        }
        if (ceres)
            PokeWord(0x93F, random.Next(3) == 0 ? 2 : 0);   // ceres_status: the escape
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
            Poke(0x5D1, 1);   // enable_debug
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
            Poke(0x91, (byte)key);
            Poke(0x92, (byte)(key >> 8));
            codeDone |= ReferenceEngine.Ram[0xDE0] == 15 && key == 0x80;
        }
        // Elsewhere: soon back to the title
        away = now is 0 or 1 or 2 or 4 ? 0 : away + 1;
        if (away > 20)
            Poke(0x611, 3);   // coroutine_state_0: a soft reset
    }
}

// The doors of all rooms, found from the landing site's and from Ceres' first room
// As the program does: made from the ROM, written, read again
static GameAssets BuiltAssets(string rom, string folder)
{
    string file = Path.Combine(folder, GameAssets.FileName);
    AssetBuilder.Build(rom).Save(file);
    return GameAssets.Problem(file) is { } problem ? throw new InvalidDataException(problem) : GameAssets.Load(file);
}

static (ushort[] Zebes, ushort[] Ceres) AllDoors(byte[] rom)
{
    int Word(int bank, int at) => BitConverter.ToUInt16(rom, (bank & 0x7F) << 15 | at & 0x7FFF);
    return (From(0x91F8), From(0xDF45));

    ushort[] From(int first)
    {
        var rooms = new HashSet<int> { first };
        var found = new HashSet<ushort>();
        var todo = new Queue<int>([first]);
        while (todo.TryDequeue(out int room))
            for (int list = Word(0x8F, room + 9); Word(0x8F, list) is >= 0x88FE and < 0xABF0 and int door; list += 2)
            {
                int to = Word(0x83, door);
                if (to is < 0x91F8 or > 0xE82C)
                    break;   // an elevator's end, or past the list
                found.Add((ushort)door);
                if (rooms.Add(to))
                    todo.Enqueue(to);
            }
        return [.. found.Order()];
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
