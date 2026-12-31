using System.Buffers.Binary;
using System.Reflection;
using Norforge;
using Norforge.SuperMetroid;

namespace PatchCheck;

/// <summary>Patches made here, of each kind, and what is told of them.</summary>
internal static class OwnPatches
{
    private static int s_wrong;

    public static int Check(GameAssets original)
    {
        byte[] rom = original.MakeImage()[..RomFile.Size], headed = [.. new byte[0x200], .. rom];
        byte[] Changed(params (int At, byte[] Data)[] pieces)
        {
            byte[] made = [.. rom];
            foreach (var (at, data) in pieces)
                data.CopyTo(made, Place(at));
            return made;
        }

        // The same change in each kind of file: Samus's pictures here and there (many: by them the header is found), and a run of the same byte
        byte[] suit = Changed([.. Enumerable.Range(0, 2000).Select(i => (0x9C8000 + i * 3, new[] { (byte)(rom[Place(0x9C8000 + i * 3)] + 0x21) })), (0x9B9500, [.. Enumerable.Repeat((byte)0x55, 40)])]), suitHeaded = [.. new byte[0x200], .. suit];
        foreach (var (name, patch) in new (string, byte[])[] { (".ips", Ips(rom, suit)), (".ups", Ups(rom, suit)), (".bps", Bps(rom, suit)),
            (".ips for a ROM with a header", Ips(headed, suitHeaded)), (".ups for one", Ups(headed, suitHeaded)), (".bps for one", Bps(headed, suitHeaded)) })
            That($"{name}", RomPatch.Apply(rom, patch).AsSpan().SequenceEqual(suit));
        PatchInfo info = Make(suit);
        That("a new suit is a new look, and no more", info is { Changed: [GamePart.SamusLook], RoomsChanged: 0, RoomsNew: 0, RoomsLacking: 0, Program: 0 });

        // What cannot be
        byte[] bps = Bps(rom, suit);
        Refused("a patch cut short", () => RomPatch.Apply(rom, Ips(rom, suit)[..^20]));
        Refused("an empty one", () => RomPatch.Apply(rom, "PATCH"u8.ToArray()));
        Refused("a short .bps", () => RomPatch.Apply(rom, "BPS1"u8.ToArray()));
        Refused("a damaged .bps", () => RomPatch.Apply(rom, [.. bps[..30], (byte)(bps[30] ^ 1), .. bps[31..]]));
        Refused("a .bps for another file", () => RomPatch.Apply(rom, Bps(suit, rom)));
        Refused("a file that is none", () => RomPatch.Apply(rom, [1, 2, 3]));
        Refused("one that changes nothing", () => PatchedGame.Make(original, Bps(rom, rom), ""));
        Refused("one of the program only", () => Make(Changed((0x808146, [0xEA, 0xEA]))));
        Refused("one that spoils the rooms", () => Make(Changed((0x8F8000, [.. Enumerable.Repeat((byte)0xFF, 0x7FFF)]), (0x80C4B5, new byte[0x800]))));
        Refused("a ROM of 6 MB", () => RomPatch.Apply(rom, Bps(rom, [.. rom, .. rom])));

        // Rooms: one moved to the banks that a larger ROM has, and one that asks for a program of its own
        That("the original asks for nothing that is not there", !AssetBuilder.Rooms(rom4(rom)).Any(r => PatchedGame.Lacks(rom4(rom), r)) && AssetBuilder.Rooms(rom4(rom), true).IsSupersetOf(AssetBuilder.Rooms(rom4(rom))));
        int state = AssetBuilder.States(rom4(rom), 0x92FD)[^1], level = Place(rom[Place(0x8F0000 | state) + 2] << 16 | BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(Place(0x8F0000 | state))));
        byte[] larger = [.. Changed((0x8F0000 | state, [0x00, 0x80, 0xE0]), (0x9B9402, [0x1F, 0x7C])), .. rom.AsSpan(level, 0x8000), .. new byte[0xF8000]];
        GameAssets moved = PatchedGame.Make(original, Bps(rom, larger), "");
        That("a room kept elsewhere is the same room", moved.Patch is { RoomsChanged: 0, RoomsNew: 0 } && moved.Unpacked(0xE08000) is { } there && there.AsSpan().SequenceEqual(original.Get(moved.Names.First(n => n.StartsWith("levels/92FD-")))));
        That("the fourth megabyte is there", moved.MakeImage().AsSpan(0x300000, 0x8000).SequenceEqual(rom.AsSpan(level, 0x8000)));
        That("a room with a program of its own is told", Make(Changed((0x8F0000 | state + 18, [0x00, 0xF0]))) is { RoomsChanged: 1, RoomsLacking: 1 });

        // Several: each is a patch for the original, or one for the game with those before it
        byte[] red = Changed((0x9B9402, [0x1F, 0x00, 0x1F, 0x00])), blue = Changed((0x9B9404, [0x00, 0x7C]), (0x909EB9, [0x09, 0x00])), both = [.. blue];
        new byte[] { 0x1F, 0x00 }.CopyTo(both, Place(0x9B9402));
        PatchFile first = new("Red", Ips(rom, red)), second = new("Blue", Bps(rom, blue)), third = new("On both", Bps(both, Changed((0x9B9402, [0x1F, 0x00, 0x00, 0x7C, 0x55]), (0x909EB9, [0x09, 0x00]))));
        GameAssets together = PatchedGame.Make(original, [first, second]), other = PatchedGame.Make(original, [second, first]);
        That("two together: where both change the same, the later one", together.MakeImage().AsSpan(0, rom.Length).SequenceEqual(both) && other.MakeImage()[Place(0x9B9404)] == 0x1F && other.MakeImage()[Place(0x909EB9)] == 9);
        That("what each does, and what it takes from the other", together.Patch is { Name: "Red + Blue", Layers: [{ Alone: { Name: "Red", Changed: [GamePart.SamusLook] }, Over: [] },
            { Alone: { Name: "Blue", Changed: [GamePart.SamusLook, GamePart.SamusMoves] }, Over: [{ Name: "Red", Parts: [GamePart.SamusLook] }] }] });
        That("one made for the game with those before", PatchedGame.Make(original, [first, second, third]).MakeImage()[Place(0x9B9406)] == 0x55);
        Refused("without them", () => PatchedGame.Make(original, [third]));
        Refused("before them", () => PatchedGame.Make(original, [third, first, second]));
        That("the order is in the stamp", together.PatchStamp == PatchedGame.Stamp([first, second]) && together.PatchStamp != other.PatchStamp);
        // Small tweaks from an assembler: whole instructions, that are in part the ROM's own
        byte[] tweak = [.. "PATCH"u8, 0x01, 0x1F, 0x29, 0, 3, 0xA9, rom[0x11F29 + 1], rom[0x11F29 + 2], .. "EOF"u8];
        That("a small one from an assembler is not moved", RomPatch.Apply(rom, tweak)[0x11F29] == 0xA9);

        string file = Path.GetTempFileName();
        try
        {
            GameAssets jump = PatchedGame.Make(original, Ips(rom, Changed((0x909EB9, [0x09, 0x00]))), "High jump");
            jump.Save(file);
            That("kept with the data", GameAssets.Problem(file) == null && GameAssets.PatchOf(file) is { Name: "High jump", Changed: [GamePart.SamusMoves] } && GameAssets.Load(file).Patch != null);
            // The tables that the C# has with their values come from the data too
            _ = new SnesConsole(jump, null);
            var table = (ConstTable<ushort>)typeof(GameCode).GetField("kSamus_InitJump_Speed_Y", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
            That("a table of numbers in the game's code has the patch's", table[0] == 9);
            _ = new SnesConsole(original, null);
            That("and the original's again", table[0] != 9);
        }
        finally
        {
            File.Delete(file);
        }
        Console.WriteLine(s_wrong == 0 ? "OK" : $"{s_wrong} WRONG");
        return s_wrong == 0 ? 0 : 1;

        PatchInfo Make(byte[] made)
        {
            PatchInfo info = PatchedGame.Make(original, Bps(rom, made), "").Patch!;
            Console.WriteLine($"      {string.Join(", ", info.Changed)}; {info.RoomsChanged} rooms changed, {info.RoomsNew} new, {info.RoomsLacking} lacking; {info.Program} of program");
            return info;
        }
        static byte[] rom4(byte[] rom) => RomFile.Whole(rom);
    }

    private static int Place(int address) => (address >> 16 & 0x7f) << 15 | address & 0x7fff;

    private static void That(string name, bool right)
    {
        Console.WriteLine($"{(right ? "ok   " : "WRONG")} {name}");
        if (!right)
            s_wrong++;
    }

    private static void Refused(string name, Action make)
    {
        try
        {
            make();
            That($"refused: {name}", false);
        }
        catch (InvalidDataException e)
        {
            That($"refused: {name} ({e.Message})", true);
        }
    }

    private static IEnumerable<(int At, int End)> Differences(byte[] from, byte[] to)
    {
        for (int i = 0; i < to.Length;)
        {
            int start = i;
            while (i < to.Length && i - start < 0xFFFF && (i >= from.Length || from[i] != to[i]))
                i++;
            if (i > start)
                yield return (start, i);
            else
                i++;
        }
    }

    private static byte[] Ips(byte[] from, byte[] to)
    {
        var patch = new MemoryStream();
        patch.Write("PATCH"u8);
        foreach (var (at, end) in Differences(from, to))
        {
            Number(at, 3);
            if (to.AsSpan(at, end - at).IndexOfAnyExcept(to[at]) < 0)
            {
                Number(0, 2);
                Number(end - at, 2);
                patch.WriteByte(to[at]);
                continue;
            }
            Number(end - at, 2);
            patch.Write(to, at, end - at);
        }
        patch.Write("EOF"u8);
        return patch.ToArray();

        void Number(int value, int bytes)
        {
            while (bytes-- > 0)
                patch.WriteByte((byte)(value >> bytes * 8));
        }
    }

    private static void Number(MemoryStream to, long value)
    {
        for (; ; value = (value >> 7) - 1)
        {
            if (value < 0x80)
            {
                to.WriteByte((byte)(value | 0x80));
                return;
            }
            to.WriteByte((byte)(value & 0x7f));
        }
    }

    private static byte[] Summed(MemoryStream patch, byte[] from, byte[] to)
    {
        patch.Write(BitConverter.GetBytes(RomPatch.Sum(from)));
        patch.Write(BitConverter.GetBytes(RomPatch.Sum(to)));
        patch.Write(BitConverter.GetBytes(RomPatch.Sum(patch.ToArray())));
        return patch.ToArray();
    }

    private static byte[] Ups(byte[] from, byte[] to)
    {
        var patch = new MemoryStream();
        patch.Write("UPS1"u8);
        Number(patch, from.Length);
        Number(patch, to.Length);
        int last = 0;
        foreach (var (at, end) in Differences(from, to))
        {
            Number(patch, at - last);
            for (int i = at; i < end; i++)
                patch.WriteByte((byte)(from[i] ^ to[i]));
            patch.WriteByte(0);
            last = end + 1;
        }
        return Summed(patch, from, to);
    }

    // What is the same, from the ROM at the same place (or, once, from another); what is not, from the patch; long runs from what was made
    private static byte[] Bps(byte[] from, byte[] to)
    {
        var patch = new MemoryStream();
        patch.Write("BPS1"u8);
        Number(patch, from.Length);
        Number(patch, to.Length);
        Number(patch, 4);
        patch.Write("note"u8);
        int last = 0, made = 0, moved = 0;
        foreach (var (at, end) in Differences(from, to).Append((to.Length, to.Length)))
        {
            if (at > last && last > 0 && at - last > 8)   // by its other way to say the same
            {
                Number(patch, (long)(at - last - 1) << 2 | 2);
                Number(patch, Math.Abs((long)last - moved) << 1 | (last < moved ? 1L : 0));
                moved = at;
            }
            else if (at > last)
                Number(patch, (long)(at - last - 1) << 2);
            if (end == at)
                break;
            if (end - at > 4 && to.AsSpan(at, end - at).IndexOfAnyExcept(to[at]) < 0)
            {
                Number(patch, 1);
                patch.WriteByte(to[at]);
                Number(patch, (long)(end - at - 2) << 2 | 3);
                Number(patch, Math.Abs((long)at - made) << 1 | (at < made ? 1L : 0));
                made = end - 1;
            }
            else
            {
                Number(patch, (long)(end - at - 1) << 2 | 1);
                patch.Write(to, at, end - at);
            }
            last = end;
        }
        return Summed(patch, from, to);
    }
}
