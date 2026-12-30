using System.Reflection;
using System.Security.Cryptography;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>What of the game a patch can change that Norforge plays.</summary>
public enum GamePart { Rooms, RoomLook, SamusLook, SamusMoves, Weapons, Items, Enemies, Music, Texts, Map, Story }

/// <summary>What a patch does, kept with the data made of it.</summary>
/// <param name="Changed">What of it is played.</param>
/// <param name="Rooms">All that it has.</param>
/// <param name="RoomsNew">Rooms that the original has not.</param>
/// <param name="RoomsLacking">Rooms with something that needs the patch's own program: it is not there, or does nothing.</param>
/// <param name="Program">How many bytes of the game's program it changes: not played.</param>
public sealed record PatchInfo(string Name, GamePart[] Changed, int Rooms, int RoomsChanged, int RoomsNew, int RoomsLacking, int Program);

/// <summary>
/// The game's data with a patch on it. Norforge is the original's program in C#: it plays what a patch changes in the data, that it reads from the
/// same places as the original, and never the patch's own program. <see cref="PatchInfo"/> tells which is which.
/// </summary>
public static class PatchedGame
{
    // What each bank has besides its program. Not here: those with only packed things and music, which are compared unpacked
    private static readonly (int From, int To, GamePart Part)[] s_places = [
        (0x809000, 0x80C4B4, GamePart.Texts), (0x80C4B5, 0x80CD8D, GamePart.Rooms), (0x818000, 0x82FFFF, GamePart.Texts), (0x838000, 0x83AD65, GamePart.Rooms),
        (0x848000, 0x84EFFF, GamePart.Items), (0x858000, 0x859642, GamePart.Texts), (0x868000, 0x86F4FF, GamePart.Enemies), (0x878000, 0x87C963, GamePart.RoomLook),
        (0x888000, 0x88EE31, GamePart.RoomLook), (0x898000, 0x89AEFC, GamePart.Items), (0x8A8000, 0x8AE97F, GamePart.RoomLook), (0x8B8000, 0x8CF3E8, GamePart.Story),
        (0x8D8000, 0x8DFFF0, GamePart.RoomLook), (0x8E8000, 0x8EE5FF, GamePart.Texts), (0x908000, 0x91FFED, GamePart.SamusMoves), (0x928000, 0x92EDF3, GamePart.SamusLook),
        (0x938000, 0x93F61C, GamePart.Weapons), (0x948000, 0x94B19E, GamePart.SamusMoves), (0x9A8000, 0x9AB1FF, GamePart.Weapons), (0x9AB200, 0x9AFBFF, GamePart.Texts),
        (0x9B8000, 0x9FF740, GamePart.SamusLook), (0xA08000, 0xA0F7D2, GamePart.Enemies), (0xA28000, 0xB3FFFF, GamePart.Enemies), (0xB48000, 0xB4F4B7, GamePart.Enemies),
        (0xB58000, 0xB5EFFF, GamePart.Map), (0xB68000, 0xB6F1FF, GamePart.Texts), (0xB78000, 0xB7FCFF, GamePart.Enemies),
    ];

    /// <summary>The functions that Norforge has, by their addresses in the ROM.</summary>
    private static readonly Lazy<HashSet<uint>> s_functions = new(() =>
        [.. typeof(Fn).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Where(f => f.IsLiteral).Select(f => (uint)f.GetRawConstantValue()!)]);

    /// <param name="original">The data of the original game: the ROM is in it.</param>
    /// <param name="name">The patch's, for the player.</param>
    /// <exception cref="InvalidDataException">It cannot be played: what to tell the player.</exception>
    public static GameAssets Make(GameAssets original, byte[] patch, string name)
    {
        byte[] rom = original.MakeImage()[..RomFile.Size];
        if (Convert.ToHexStringLower(SHA1.HashData(rom)) != RomFile.Sha1)
            throw new InvalidDataException("The game's own data is damaged. Close Norforge, delete supermetroid_assets.dat in its folder, and give your ROM again.");
        byte[] made = RomPatch.Apply(rom, patch);
        if (made.AsSpan().SequenceEqual(rom))
            throw new InvalidDataException("This patch changes nothing in Super Metroid (Japan, USA).");
        if (AssetBuilder.Rooms(RomFile.Whole(made), true).Count < 8)
            throw new InvalidDataException("After this patch, the game's rooms cannot be read. It is for another game, damaged, or a hack made in a way that Norforge cannot play.");
        GameAssets its = AssetBuilder.BuildPatched(made);
        its.Patch = Look(original, its, RomFile.Whole(rom), RomFile.Whole(made), name);
        if (its.Patch.Changed.Length == 0)
            throw new InvalidDataException("This patch only changes the game's program. Norforge has a program of its own, so it would change nothing here. Look for a mod or an option that does the same.");
        return its;
    }

    private static PatchInfo Look(GameAssets original, GameAssets its, byte[] before, byte[] after, string name)
    {
        var changed = new SortedSet<GamePart>();
        bool[] program = ProgramMap.Read();
        int programBytes = 0;
        for (int i = 0; i < program.Length; i++)
            if (program[i] && before[i] != after[i])
                programBytes++;
        foreach (var (from, to, part) in s_places)
            for (int i = Offset(from); i <= Offset(to); i++)
                if (before[i] != after[i] && !program[i])
                {
                    changed.Add(part);
                    break;
                }

        // What was packed, by its name: it may be elsewhere in the ROM, the same
        foreach (var (kind, part) in ((string, GamePart)[])[("tilesets/", GamePart.RoomLook), ("scenes/", GamePart.Story), ("sound/", GamePart.Music)])
            if (Of(original, kind).Any(n => !its.Names.Contains(n) || !original.Get(n).AsSpan().SequenceEqual(its.Get(n))) || Of(its, kind).Any(n => !original.Names.Contains(n)))
                changed.Add(part);

        SortedSet<int> rooms = AssetBuilder.Rooms(before, true), now = AssetBuilder.Rooms(after, true);
        int roomsNew = now.Count(r => !rooms.Contains(r)), roomsChanged = now.Count(r => rooms.Contains(r) && !Same(r)), lacking = now.Count(r => Lacks(after, r) && !(rooms.Contains(r) && Lacks(before, r)));
        if (roomsNew + roomsChanged > 0)
            changed.Add(GamePart.Rooms);
        return new(name, [.. changed], now.Count, roomsChanged, roomsNew, lacking, programBytes);

        static IEnumerable<string> Of(GameAssets of, string kind) => of.Names.Where(n => n.StartsWith(kind));
        bool Same(int room) => Describe(original, before, room, false).AsSpan().SequenceEqual(Describe(its, after, room, true));
    }

    // All that a room has, but for where it is kept
    private static byte[] Describe(GameAssets assets, byte[] rom, int room, bool patched)
    {
        var all = new MemoryStream();
        all.Write(rom, Offset(0x8F0000 | room), 9);
        foreach (int door in AssetBuilder.Doors(rom, room, patched))
            all.Write(rom, Offset(0x830000 | door), 12);
        foreach (int state in AssetBuilder.States(rom, room, patched))
        {
            int at = Offset(0x8F0000 | state);
            all.Write(Level((uint)(Word(rom, 0x8F, state) | rom[at + 2] << 16)));
            all.Write(rom, at + 3, 3);
            all.Write(rom, at + 18, 2);
            all.Write(rom, at + 24, 2);
            List(all, rom, 0x8F, Word(rom, 0x8F, state + 20), 6, 0);
            List(all, rom, 0xA1, Word(rom, 0x8F, state + 8), 16, 0xFFFF);
        }
        return all.ToArray();

        // (the original's data has not those of the rooms that only a developer could reach)
        byte[] Level(uint address)
        {
            try
            {
                return assets.Unpacked(address) ?? Decompress.Unpack(rom, address);
            }
            catch (InvalidDataException)
            {
                return [];
            }
        }
    }

    private static void List(MemoryStream to, byte[] rom, int bank, int at, int size, int end)
    {
        foreach (int entry in Entries(rom, bank, at, size, end))
            to.Write(rom, Offset(bank << 16 | entry), size);
    }

    private static IEnumerable<int> Entries(byte[] rom, int bank, int at, int size, int end)
    {
        for (; at >= 0x8000 && at + size <= 0x10000 && Word(rom, bank, at) != end; at += size)
            yield return at;
    }

    /// <summary>The room has code, doors, items or enemies with a function that Norforge does not have.</summary>
    internal static bool Lacks(byte[] rom, int room)
    {
        if (AssetBuilder.Doors(rom, room, true).Any(d => !Known(0x8F, Word(rom, 0x83, d + 10))))
            return true;
        foreach (int state in AssetBuilder.States(rom, room, true))
        {
            if (!Known(0x8F, Word(rom, 0x8F, state + 18)) || !Known(0x8F, Word(rom, 0x8F, state + 24)))
                return true;
            foreach (int plm in Entries(rom, 0x8F, Word(rom, 0x8F, state + 20), 6, 0))
                if (Word(rom, 0x8F, plm) is var header && (header < 0x8000 || !Known(0x84, Word(rom, 0x84, header))))
                    return true;
            foreach (int enemy in Entries(rom, 0xA1, Word(rom, 0x8F, state + 8), 16, 0xFFFF))
            {
                int kind = Word(rom, 0xA1, enemy);
                if (kind < 0x8000 || kind > 0xFFC0)
                    return true;
                int bank = rom[Offset(0xA00000 | kind + 12)];
                if (!Known(bank, Word(rom, 0xA0, kind + 18)) || !Known(bank, Word(rom, 0xA0, kind + 24)))
                    return true;
            }
        }
        return false;
    }

    private static bool Known(int bank, int address) => address == 0 || s_functions.Value.Contains((uint)(bank << 16 | address));

    private static int Offset(int address) => (address >> 16 & 0x7f) << 15 | address & 0x7fff;
    private static int Word(byte[] rom, int bank, int at) => BitConverter.ToUInt16(rom, Offset(bank << 16 | at));
}
