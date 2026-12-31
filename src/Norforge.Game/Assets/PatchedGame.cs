using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>What of the game a patch can change that Norforge plays.</summary>
public enum GamePart { Rooms, RoomLook, SamusLook, SamusMoves, Weapons, Items, Enemies, Music, Texts, Map, Story, Rules }

/// <summary>What a patch does, or several together, kept with the data made of it.</summary>
/// <param name="Changed">What of it is played.</param>
/// <param name="Rooms">All that it has.</param>
/// <param name="RoomsNew">Rooms that the original has not.</param>
/// <param name="RoomsLacking">Rooms with something that needs the patch's own program: it is not there, or does nothing.</param>
/// <param name="Program">How many bytes of the game's program it changes that are not played.</param>
/// <param name="Layers">Each patch, in their order; null: this is one of them.</param>
public sealed record PatchInfo(string Name, GamePart[] Changed, int Rooms, int RoomsChanged, int RoomsNew, int RoomsLacking, int Program,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PatchLayer[]? Layers = null);

/// <param name="Alone">What it does by itself; of a patch made for a game with those before it: with them.</param>
/// <param name="Over">What it takes from those before it.</param>
public sealed record PatchLayer(PatchInfo Alone, PatchClash[] Over);

/// <summary>Two patches change the same: the later one's is played.</summary>
/// <param name="Parts">Empty: it is something of their own, that both put in the same place.</param>
public sealed record PatchClash(string Name, GamePart[] Parts);

/// <param name="Name">For the player.</param>
public sealed record PatchFile(string Name, byte[] Data);

/// <summary>
/// The game's data with patches on it. Norforge is the original's program in C#: it plays what a patch changes in the data, that it reads from the
/// same places as the original; of the patch's own program only what is in C# too: <see cref="SharedCode"/>, and the numbers of <see cref="Rtl.Code"/>.
/// <see cref="PatchInfo"/> tells which is which.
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

    private const int Title = 0x7FC0, TitleEnd = 0x7FE0;   // the ROM's name and sums: nobody reads them

    public static GameAssets Make(GameAssets original, byte[] patch, string name) => Make(original, [new(name, patch)]);

    /// <param name="original">The data of the original game: the ROM is in it.</param>
    /// <param name="patches">Where two change the same, the later one's is played.</param>
    /// <exception cref="InvalidDataException">It cannot be played: what to tell the player.</exception>
    public static GameAssets Make(GameAssets original, IReadOnlyList<PatchFile> patches)
    {
        byte[] rom = original.MakeImage()[..RomFile.Size];
        if (Convert.ToHexStringLower(SHA1.HashData(rom)) != RomFile.Sha1)
            throw new InvalidDataException("The game's own data is damaged. Close Norforge, delete supermetroid_assets.dat in its folder, and give your ROM again.");
        var layers = new List<(byte[] Alone, PatchClash[] Over)>();
        byte[] made = Stack(rom, patches, layers), before = RomFile.Whole(rom);
        if (AssetBuilder.Rooms(RomFile.Whole(made), true).Count < 8)
            throw new InvalidDataException(patches.Count == 1
                ? "After this patch, the game's rooms cannot be read. It is for another game, damaged, or a hack made in a way that Norforge cannot play."
                : "With these patches together, the game's rooms cannot be read. Turn one of them off.");
        GameAssets its = AssetBuilder.BuildPatched(made);
        PatchInfo whole = Look(original, its, before, RomFile.Whole(made), string.Join(" + ", patches.Select(p => p.Name)));
        PatchInfo[] alone = patches.Count == 1 ? [whole]
            : [.. layers.AsParallel().AsOrdered().Select((l, i) => Look(original, AssetBuilder.BuildPatched(l.Alone), before, RomFile.Whole(l.Alone), patches[i].Name))];
        if (Array.Find(alone, a => a.Changed.Length == 0) is { } nothing)
            throw new InvalidDataException($"{(patches.Count == 1 ? "This patch" : nothing.Name)} only changes the game's program. Norforge has a program of its own, so it would change nothing here. Look for a mod or an option that does the same.");
        its.Patch = whole with { Layers = [.. alone.Select((a, i) => new PatchLayer(a, layers[i].Over))] };
        its.PatchStamp = Stamp(patches);
        its.Numbers = Numbers(before, RomFile.Whole(made), SharedCode.In(RomFile.Whole(made)));
        return its;
    }

    /// <summary>The same for the same patches in the same order, made by a Norforge that plays as much of them.</summary>
    public static string Stamp(IEnumerable<PatchFile> patches)
    {
        var all = new StringBuilder($"1 {CodeNumbers.All.Length}\n");
        foreach (PatchFile patch in patches)
            all.Append($"{Convert.ToHexString(SHA1.HashData(patch.Data))} {patch.Name}\n");
        return Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes(all.ToString())));
    }

    /// <summary>What each patch changes in the original, one after the other: most are not made to be put on another.</summary>
    /// <param name="layers">For each: the ROM that it makes by itself, and what it takes from those before.</param>
    private static byte[] Stack(byte[] rom, IReadOnlyList<PatchFile> patches, List<(byte[], PatchClash[])> layers)
    {
        bool[] program = ProgramMap.Read();
        byte[] made = [.. rom], owner = new byte[RomPatch.LargestRom];   // whose each byte is: 1, the first patch
        for (int i = 0; i < patches.Count; i++)
        {
            byte[] its, on = rom;
            try
            {
                its = RomPatch.Apply(rom, patches[i].Data);
            }
            catch (InvalidDataException e)
            {
                // One that says which ROM it is for may be made for a game with those before
                try
                {
                    on = [.. made];
                    its = i > 0 ? RomPatch.Apply(on, patches[i].Data) : throw new InvalidDataException();
                }
                catch (InvalidDataException)
                {
                    throw new InvalidDataException(patches.Count == 1 ? e.Message : $"{patches[i].Name}: {e.Message}");
                }
            }
            if (its.AsSpan().SequenceEqual(on))
                throw new InvalidDataException($"{(patches.Count == 1 ? "This patch" : patches[i].Name)} changes nothing in Super Metroid (Japan, USA).");
            if (made.Length < its.Length)
                Array.Resize(ref made, its.Length);
            var over = new SortedDictionary<int, (SortedSet<GamePart> Parts, bool Any)>();
            for (int at = 0; at < its.Length; at++)
            {
                if (at < on.Length ? its[at] == on[at] : its[at] == made[at] || its[at] is 0 or 0xFF && owner[at] != 0)
                    continue;
                if (on == rom && owner[at] != 0 && made[at] != its[at] && !(at < program.Length && program[at]) && at is < Title or >= TitleEnd)
                {
                    if (!over.TryGetValue(owner[at], out var clash))
                        over[owner[at]] = clash = ([], true);
                    if (PartAt(at) is { } part)
                        clash.Parts.Add(part);
                }
                made[at] = its[at];
                if (at < on.Length || its[at] is not (0 or 0xFF))
                    owner[at] = (byte)(i + 1);
            }
            layers.Add((its, [.. over.Select(o => new PatchClash(patches[o.Key - 1].Name, [.. o.Value.Parts]))]));
        }
        return made;
    }

    private static GamePart? PartAt(int at)
    {
        if (at >= RomFile.Size)
            return null;
        foreach (var (from, to, part) in s_places)
            if (at >= Offset(from) && at <= Offset(to))
                return part;
        return at < Offset(0xB98000) ? null : at < Offset(0xCF8000) ? GamePart.Rooms : GamePart.Music;
    }

    /// <summary>
    /// The numbers in the game's program that are other ones now. Only where nothing else of that function is changed, but for what is in C# too:
    /// half of what a hack does with it can be worse than nothing.
    /// </summary>
    private static Dictionary<uint, ushort> Numbers(byte[] before, byte[] after, List<(HackRule Rule, (int At, int Length)[] Places)> rules)
    {
        var numbers = new Dictionary<uint, ushort>();
        bool[] known = Known(rules);
        foreach (CodeNumber number in CodeNumbers.All)
            known.AsSpan(Offset((int)number.At) + 1, number.Size).Fill(true);
        foreach (CodeNumber number in CodeNumbers.All)
        {
            int at = Offset((int)number.At) + 1, value = number.Size == 1 ? after[at] : BitConverter.ToUInt16(after, at);
            if (value == number.Usual)
                continue;
            bool whole = true;
            for (int i = Offset((int)number.From); i < Offset((int)number.To) && whole; i++)
                whole = before[i] == after[i] || known[i] || !s_program.Value[i];
            if (whole)
                numbers[number.At] = (ushort)value;
        }
        return numbers;
    }

    private static readonly Lazy<bool[]> s_program = new(ProgramMap.Read);

    private static bool[] Known(List<(HackRule Rule, (int At, int Length)[] Places)> rules)
    {
        bool[] known = new bool[RomPatch.LargestRom];
        foreach (var (at, length) in rules.SelectMany(r => r.Places))
            known.AsSpan(at, length).Fill(true);
        return known;
    }

    private static PatchInfo Look(GameAssets original, GameAssets its, byte[] before, byte[] after, string name)
    {
        var changed = new SortedSet<GamePart>();
        bool[] program = s_program.Value;
        var rules = SharedCode.In(after);
        bool[] played = Known(rules);
        var numbers = Numbers(before, after, rules);
        foreach (CodeNumber number in CodeNumbers.All.Where(n => numbers.ContainsKey(n.At)))
            played.AsSpan(Offset((int)number.At) + 1, number.Size).Fill(true);
        if (rules.Count + numbers.Count > 0)
            changed.Add(GamePart.Rules);
        int programBytes = 0;
        for (int i = 0; i < program.Length; i++)
            if (program[i] && before[i] != after[i] && !played[i])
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
