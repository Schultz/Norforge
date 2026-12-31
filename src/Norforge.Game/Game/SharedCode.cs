namespace Norforge.SuperMetroid;

/// <summary>What many hacks change in the game's own program, in C#. Found by its exact bytes in the ROM that the patch makes.</summary>
internal enum HackRule
{
    FastDoors, NoDemos, SteadyShots, FreeShinespark, ShortShinesparkCrash, SpinJumpAgain, RunAddsNoSmallSpeed, TorizoStaysPut, NoTorizoHaze,
    SoundsStopAtPickup, SoundsGoOnAtMessage, FastElevatorDown, PowerBombsOpenBlueDoors, PlmCallsNothing, WholeMapSaved, FlyToZebes, StartAtZebes, StartAtShip,
}

/// <summary>
/// The small programs that many hacks share. Each is on only if a patch has all of its pieces, byte for byte; in the original game none
/// is. Numbers that hacks change in the program are not here: <see cref="Rtl.Code"/>.
/// </summary>
internal static class SharedCode
{
    /// <summary>In the ROM at this place; "??": any byte.</summary>
    internal readonly record struct Piece(uint At, string Bytes);

    internal static readonly (HackRule Rule, Piece[] Pieces)[] Known = [
        // Between two rooms, all moves twice as far in a picture, in half the time
        (HackRule.FastDoors, [
            new(0x80AE9C, "69 08 00"), new(0x80AEA6, "69 08 00"), new(0x80AEB5, "E0 20 00"), new(0x80AEE0, "E9 08 00"), new(0x80AEEA, "E9 08 00"), new(0x80AEF9, "E0 20 00"),
            new(0x80AF63, "69 08 00"), new(0x80AF6D, "69 08 00"), new(0x80AF7C, "E0 1D 00"), new(0x80AFE5, "E9 08 00"), new(0x80AFEF, "E9 08 00"), new(0x80AFF5, "E0 03 00"), new(0x80B029, "E0 1D 00"),
            new(0x82DE50, "10 0F AD 91 07 6A 6A B0 05 A9 C8 00 80 03 A9 80 01 0A"),
        ]),
        // The title waits for a button for ever
        (HackRule.NoDemos, [new(0x8B9F29, "A9 53 1F")]),
        // Shots are drawn in each picture, and not in every second
        (HackRule.SteadyShots, [new(0x93826B, "80 39")]),
        (HackRule.FreeShinespark, [new(0x90D0CE, "AD C2 09"), new(0x90D0FD, "AD C2 09"), new(0x90D129, "AD C2 09")]),
        (HackRule.ShortShinesparkCrash, [new(0x90D396, "80 27")]),
        // With another table of moves: a spin jump begun in the air is not a new jump
        (HackRule.SpinJumpAgain, [new(0x91FC99, "22 3A F6 90 60"), new(0x90F63A, "AD 23 0A 29 FF 00 C9 03 00 F0 13 C9 02 00 F0 0E C9 06 00 F0 09 C9 14 00 F0 04 22 BC 98 90 6B")]),
        (HackRule.RunAddsNoSmallSpeed, [new(0x90992B, "EA EA EA")]),
        // Where the room has it, and not where its own program puts it
        (HackRule.TorizoStaysPut, [new(0xAAC8E0, "EA EA EA"), new(0xAAC8E6, "EA EA EA")]),
        (HackRule.NoTorizoHaze, [new(0xAAC90F, "6B")]),
        // An item is taken without the long wait: the game goes on while its music plays
        (HackRule.SoundsStopAtPickup, [new(0x848BF2, "20 F0 EF"), new(0x84EFF0, "A9 01 00 8D D7 05 22 17 BE 82 A9 00 00 60"),
            new(0x82E126, "22 D3 EF 84 80 08"), new(0x84EFD3, "AD D7 05 C9 02 00 F0 0E A9 00 00 22 F7 8F 80 AD F5 07 22 C1 8F 80 A9 00 00 8D D7 05 6B")]),
        (HackRule.SoundsStopAtPickup, [new(0x848BF2, "20 9E F0"), new(0x84F09E, "A9 01 00 8D D7 05 22 17 BE 82 A9 00 00 60"),
            new(0x82E126, "22 87 F0 84 80 08"), new(0x84F087, "AD D7 05 C9 02 00 F0 0E A9 00 00 22 F7 8F 80 AD F5 07 22 C1 8F 80 6B")]),
        (HackRule.SoundsStopAtPickup, [new(0x848BF2, "20 97 FF"), new(0x84FF97, "A9 01 00 8D D7 05 22 17 BE 82 A9 00 00 60"),
            new(0x82E126, "22 80 FF 84 80 08"), new(0x84FF80, "AD D7 05 C9 02 00 F0 0E A9 00 00 22 F7 8F 80 AD F5 07 22 C1 8F 80 6B")]),
        (HackRule.SoundsGoOnAtMessage, [new(0x858089, "80 02")]),
        (HackRule.FastElevatorDown, [new(0xA39581, "9C 99 07 A9 08 00 CD 98 09 D0 0A BD 7E 0F 18 69 03 00 9D 7E 0F FE 7E 0F EA")]),
        (HackRule.PowerBombsOpenBlueDoors, [new(0x84C7C7, "80")]),
        (HackRule.PlmCallsNothing, [new(0x848717, "EA EA EA EA")]),
        (HackRule.WholeMapSaved, [new(0x818000, "4C 2D EF"), new(0x818085, "4C DF EF"),
            new(0x81EF2D, "08 C2 30 8B DA 5A F4 7E 7E AB AB 64 14 29 03 00 0A 85 12 AD 9F 07 1A EB AA A0 FE 00 B9 F7 07 9D 50 CD CA CA 88 88 10 F4")]),
        // The story's end: past Ceres. In the first, the player still sees the flight
        (HackRule.FlyToZebes, [new(0x8BBDCC, "A9 CA C5 8D 51 1F 20 13 A6"), new(0x8BA613, "A9 ?? 00 A2 0C 00 22 A6 81 80 A9 22 00 8F 14 D9 7E A9 2D FF 60")]),
        (HackRule.FlyToZebes, [new(0x8BBDCC, "A9 CA C5 8D 51 1F 20 13 A6"), new(0x8BA613, "A9 ?? 00 8F 2E D8 7E EA EA EA A9 22 00 8F 14 D9 7E A9 2D FF 60")]),
        (HackRule.StartAtZebes, [new(0x8BBDCC, "A9 DF CA 8D 51 1F A9 ?? 00 A2 0C 00 22 A6 81 80 A9 22 00 8F 14 D9 7E 60")]),
        (HackRule.StartAtZebes, [new(0x8BBDCC, "A9 DF CA 8D 51 1F 9C E2 09 A9 22 00 8F 14 D9 7E 60")]),
        (HackRule.StartAtShip, [new(0x8BBDCF, "A9 95 A3 20 13 A6 60"), new(0x8BA613, "8D 51 1F A9 ?? 00 A2 0C 00 22 A6 81 80 A9 00 00 8F 14 D9 7E A9 1F 00 8D 98 09 9C 23 07 9C 25 07 22 A0 A9 A2 60")]),
    ];

    private static readonly bool[] s_on = new bool[Enum.GetValues<HackRule>().Length];

    public static bool Has(HackRule rule) => s_on[(int)rule];

    // ---- What the game asks for most

    public static ushort DoorStep => (ushort)(Has(HackRule.FastDoors) ? 8 : 4);
    /// <summary>Of a door to the side.</summary>
    public static int DoorFrames => Has(HackRule.FastDoors) ? 32 : 64;
    /// <summary>Of a door up or down.</summary>
    public static int ShaftFrames => Has(HackRule.FastDoors) ? 29 : 57;

    /// <summary>For the game that begins.</summary>
    /// <param name="patched">The ROM that a patch made; empty: the original game.</param>
    public static void Begin(ReadOnlySpan<byte> patched)
    {
        Array.Clear(s_on);
        if (!patched.IsEmpty)
            foreach (var (rule, _) in In(patched))
                s_on[(int)rule] = true;
    }

    /// <summary>Those that a ROM has, and where their bytes are in it.</summary>
    public static List<(HackRule Rule, (int At, int Length)[] Places)> In(ReadOnlySpan<byte> rom)
    {
        var found = new List<(HackRule, (int, int)[])>();
        foreach (var (rule, pieces) in Known)
        {
            bool all = true;
            foreach (Piece piece in pieces)
                all &= Is(rom, piece);
            if (all)
                found.Add((rule, [.. pieces.Select(p => (Offset(p.At), (p.Bytes.Length + 1) / 3))]));
        }
        return found;
    }

    private static bool Is(ReadOnlySpan<byte> rom, Piece piece)
    {
        int at = Offset(piece.At);
        foreach (Range each in piece.Bytes.AsSpan().Split(' '))
        {
            ReadOnlySpan<char> its = piece.Bytes.AsSpan(each);
            if (its is not "??" && rom[at] != byte.Parse(its, System.Globalization.NumberStyles.HexNumber))
                return false;
            at++;
        }
        return true;
    }

    private static int Offset(uint address) => (int)((address >> 16 & 0x7f) << 15 | address & 0x7fff);
}
