using Norforge.Reference;
using Norforge.SuperMetroid;

/// <summary>
/// The game's functions one by one, in the C and in C#, from the state the game is in with the variables they use changed at
/// random: what the game does rarely, or never by chance, is compared too.
/// </summary>
internal sealed unsafe class RandomCalls(int seed, string? only)
{
    private const int EnemyData = 0xF78, CurrentEnemy = 0xE54;

    private sealed class Tally
    {
        public int Same, Crashed, Endless, Undefined, Different;
        public string? First;
    }

    private readonly Random _random = new(seed);
    private readonly Tally[] _tallies = [.. Functions.All.Select(_ => new Tally())];
    private readonly int[] _which = [.. Enumerable.Range(0, Functions.All.Length).Where(i => only is null || Functions.All[i].Name == only)];
    private readonly byte[] _was = new byte[0x20000];
    private int _next;

    private long _inC, _inCSharp, _rest;

    /// <summary>What is called now, for a crash that nothing catches.</summary>
    public string Now { get; private set; } = "";

    public void Call(int times)
    {
        for (; times > 0; times--)
        {
            if (_next % _which.Length == 0)
                _random.Shuffle(_which);
        {
            // One that often has no end: less often
            int index = _which[_next++ % _which.Length];
            if (_tallies[index].Endless < 3 || _random.Next(2 * _tallies[index].Endless) == 0)
                One(index);
        }
        }
    }

    private void One(int index)
    {
        long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
        Function f = Functions.All[index];
        Tally tally = _tallies[index];
        Now = f.Name;
        ReferenceEngine.Ram.CopyTo(_was);
        int k = _random.Next(3) == 0 ? _random.Next(32) * 64 : LiveEnemy();
        ulong* a = stackalloc ulong[Math.Max(1, f.Arguments.Length)];
        for (int i = 0; i < 1024; i++)
            ((ushort*)ReferenceEngine.Calls.Scratch)[i] = (ushort)Value(f);
        for (int i = 0; i < f.Arguments.Length; i++)
            a[i] = f.Arguments[i] switch
            {
                's' => (ulong)(ReferenceEngine.Calls.Scratch + 256 * i),
                'p' when f.Name.Contains("Instr") => (ulong)Rtl.RomPtr((uint)f.Bank << 16 | 0x8000u | (uint)_random.Next(0x7F00)),
                'p' => (ulong)(ReferenceEngine.Calls.Scratch + 256 * i),
                'l' when f.Values.Length > 0 && _random.Next(8) != 0 => f.Values[_random.Next(f.Values.Length)],
                _ => i == 0 && f.Bank >= 0xA0 && _random.Next(4) != 0 ? (uint)k : Value(f),
            };
        if (f.Bank >= 0xA0 && _random.Next(4) != 0)
            Poke(CurrentEnemy, k);
        // Places in the ROM, that are nothing below 0x8000; and what is copied to the picture's memory is not from the chips
        if (f.Name is "UpdateBackgroundCommand_4_Decompression" or "LoadLibraryBackgroundFunc_4_Decompress")
            a[0] |= 0x8000;
        if (f.Name == "CopyToVramNow")
            a[1] = 0x7E0000 | a[1] & 0xFFFF;
        // The variables it names, and those of the enemy it is for
        for (int i = 0; i < f.Uses.Length; i += 2)
        {
            if (_random.Next(2) == 0 || f.Uses[i] == CurrentEnemy)
                continue;
            int size = f.Uses[i + 1], at = f.Uses[i];
            if (size < 0)
                at += -size * (_random.Next(2) == 0 ? _random.Next(4) : _random.Next(40));
            if (size != 0)
                Poke(at, (int)Value(f), Math.Abs(size));
        }
        foreach (int field in f.Fields)
            if (_random.Next(2) == 0)
                Poke(EnemyData + (_random.Next(4) == 0 ? 0 : k) + field, (int)Value(f), _random.Next(8) == 0 ? 1 : 2);

        Poke(0x590, _random.Next(0x80) * 4);   // oam_next_ptr
        if (f.Name.StartsWith("GameOverMenu"))
            Poke(0x1997, _random.Next(4));   // the missile's frame
        ushort* spawn = stackalloc ushort[7];
        for (int i = 0; i < 7; i++)
            spawn[i] = (ushort)Value(f);
        long t1 = System.Diagnostics.Stopwatch.GetTimestamp();
        int how = ReferenceEngine.Calls.InC(index, a, out ulong c, spawn);
        long t2 = System.Diagnostics.Stopwatch.GetTimestamp();
        string difference = "";
        if (how == 0)
        {
            *GameCode.eproj_spawn_rect = new() { x = spawn[0], y = spawn[1], w = spawn[2], h = spawn[3] };
            *GameCode.eproj_spawn_pt = new() { x = spawn[0], y = spawn[1] };
            GameCode.eproj_spawn_r22 = spawn[4];
            GameCode.eproj_spawn_varE24 = spawn[5];
            GameCode.cur_coll_amt32 = ReferenceEngine.Calls.Amount;
            ulong ours = 0;
            ConstTables.PastAnEnd = false;
            try
            {
                ours = ((delegate*<ulong*, ulong>)f.Call)(a);
                if (ConstTables.PastAnEnd)
                {
                    tally.Undefined++;
                    how = 3;
                }
                if (ours != c)
                    difference = $"result: C {c:x}, C# {ours:x}\n";
            }
            catch (Exception e) when (e is IndexOutOfRangeException or InvalidOperationException or NotSupportedException)
            {
                tally.Undefined++;   // past a table of functions: the C called whatever was there
                how = 3;
            }
        }
        long t3 = System.Diagnostics.Stopwatch.GetTimestamp();
        _rest += t1 - t0; _inC += t2 - t1; _inCSharp += t3 - t2;
        difference += ReferenceEngine.Calls.End(how == 0);
        _was.CopyTo(new Span<byte>(Rtl.g_ram, _was.Length));
        if (how == 1) tally.Crashed++;
        else if (how == 2) tally.Endless++;
        else if (how == 0 && difference.Length == 0) tally.Same++;
        else if (how == 0)
        {
            tally.Different++;
            tally.First ??= $"({string.Join(", ", Enumerable.Range(0, f.Arguments.Length).Select(i => $"{a[i]:x}"))}) {difference.Replace("\n", "; ")}";
        }
    }

    /// <summary>Where an enemy is that is there.</summary>
    private int LiveEnemy()
    {
        for (int i = 0; i < 40; i++)
        {
            int k = _random.Next(32) * 64;
            if (ReferenceEngine.Ram[EnemyData + k] != 0)
                return k;
        }
        return 0;
    }

    private uint Value(Function f)
    {
        if (f.Values.Length > 0 && _random.Next(2) == 0)
            return (uint)(f.Values[_random.Next(f.Values.Length)] + (_random.Next(3) == 0 ? _random.Next(-1, 2) : 0));
        return _random.Next(8) switch
        {
            0 => 0,
            1 => 1,
            2 => (uint)_random.Next(20) * 2,
            3 => 0xFFFF,
            4 => (uint)_random.Next(0x100),
            5 => (uint)_random.Next(0x400),
            6 => 0u - (uint)_random.Next(0x100) & 0xFFFF,
            _ => (uint)_random.Next(0x10000),
        };
    }

    private static void Poke(int at, int value, int size = 2)
    {
        for (int i = 0; i < size && at + i < 0x20000; i++)
            Rtl.g_ram[at + i] = (byte)(value >> 8 * i);
    }

    /// <summary>True if nothing was different.</summary>
    public bool Report()
    {
        var all = _tallies.Select((t, i) => (Tally: t, Functions.All[i].Name)).ToArray();
        foreach (var (t, name) in all.Where(x => x.Tally.Different > 0).OrderBy(x => x.Tally.Same))
            Console.WriteLine($"DIFFERENT {name}: {t.Different}, same {t.Same}: {t.First}");
        foreach (var (t, name) in all.Where(x => x.Tally.Same == 0 && x.Tally.Different == 0))
            Console.WriteLine($"NOT COMPARED {name}: crashed {t.Crashed}, endless {t.Endless}, undefined {t.Undefined}");
        Console.WriteLine($"times: C {_inC / 10000000.0:f1} s, C# {_inCSharp / 10000000.0:f1} s, before {_rest / 10000000.0:f1} s");
        Console.WriteLine($"random calls: {all.Sum(x => (long)x.Tally.Same)} the same, {all.Sum(x => x.Tally.Different)} different; {all.Count(x => x.Tally.Same > 0)} functions of {all.Length} compared; "
            + $"left out: {all.Sum(x => x.Tally.Crashed)} crashed in the C, {all.Sum(x => x.Tally.Endless)} without end, {all.Sum(x => x.Tally.Undefined)} undefined");
        return all.All(x => x.Tally.Different == 0);
    }
}
