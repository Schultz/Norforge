using System.Security.Cryptography;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>
/// Makes the <see cref="GameAssets"/> from the player's ROM: goes through all the rooms by their doors, unpacks their levels,
/// backgrounds and tile sets, then the scenes, and takes out the music. The banks stay whole: in rare cases the game reads a packed thing as a table.
/// </summary>
public sealed class AssetBuilder
{
    /// <summary>Two rooms from which doors lead to all the others: the landing site, and Ceres's first.</summary>
    public static ReadOnlySpan<ushort> FirstRooms => [0x91F8, 0xDF45];
    public const int TileSets = 29, SoundBlocks = 25;

    // What the game's code asks for by an address of its own: menus, title, intro, Ceres, the ending
    private static readonly uint[] s_scenes = [
        0x94E000, 0x9580D8, 0x95A5E1, 0x95A82F, 0x95D089, 0x95D713, 0x95E4C2, 0x95F90E, 0x96D10A, 0x96EC76, 0x96FC04, 0x96FE69,
        0x96FF14, 0x9788CC, 0x978ADB, 0x978D12, 0x978DF4, 0x978FCD, 0x9791C4, 0x97938D, 0x97953A, 0x9796F4, 0x979803, 0x97B957,
        0x97D7FC, 0x97E7DE, 0x97EEFF, 0x97F987, 0x988304, 0x98B5C1, 0x98B857, 0x98BAED, 0x98BCCD, 0x98BCD6, 0x98ED4F, 0x999101,
        0x99A56F, 0x99D17E, 0x99D65B, 0x99D932, 0x99DA9F, 0x99DAB1, 0x99E089, 0x99ECC4, 0xB98000, 0xB9A09D, 0xB9FA38, 0xB9FE3E,
    ];
    private static readonly Dictionary<uint, string> s_named = new() { [0xB98000] = "tilesets/common/tiles", [0xB9A09D] = "tilesets/common/table" };

    private readonly byte[] _rom;
    private readonly SortedDictionary<string, byte[]> _files = new(StringComparer.Ordinal);
    private readonly Dictionary<uint, string> _packed = [], _sound = [];

    private readonly bool _patched;

    private AssetBuilder(byte[] rom, bool patched) => (_rom, _patched) = (rom, patched);

    /// <param name="romFile">Checked before by <see cref="RomFile.Problem"/>.</param>
    public static GameAssets Build(string romFile) => new AssetBuilder(RomFile.Load(romFile), false).Build(RomFile.Size);

    /// <summary>
    /// Of a ROM that a patch made, up to 4 MB. What cannot be read is left out, and not an error: the game then looks for it in the bank itself.
    /// </summary>
    internal static GameAssets BuildPatched(byte[] rom) => new AssetBuilder(RomFile.Whole(rom), true).Build(rom.Length);

    private GameAssets Build(int size)
    {
        for (int i = 0; i < TileSets; i++)
        {
            int at = Word(0x8F, 0xE7A7 + i * 2);
            Unpack(Long(0x8F, at), $"tilesets/{i:X2}/table");
            Unpack(Long(0x8F, at + 3), $"tilesets/{i:X2}/tiles");
            Unpack(Long(0x8F, at + 6), $"tilesets/{i:X2}/palette");
        }
        foreach (int room in Rooms(_rom, _patched))
        {
            int level = 0, background = 0;
            foreach (int state in States(_rom, room, _patched))
            {
                if (Unpack(Long(0x8F, state), $"levels/{room:X4}-{level}"))
                    level++;
                foreach (uint packed in Backgrounds(Word(0x8F, state + 22)))
                    if (Unpack(packed, $"backgrounds/{room:X4}-{background}"))
                        background++;
            }
        }
        foreach (uint scene in s_scenes)
            Unpack(scene, s_named.GetValueOrDefault(scene) ?? $"scenes/{scene:X6}");

        TakeSound(0xCF8000, "sound/engine");
        for (int i = 0; i < SoundBlocks; i++)
            TakeSound(Long(0x8F, 0xE7E1 + i * 3), $"sound/{i:X2}");

        for (int bank = 0; bank < size >> 15; bank++)
            if (_rom.AsSpan(bank << 15, 0x8000) is var data && data.ContainsAnyExcept((byte)0))
                _files[$"banks/{bank | 0x80:X2}"] = data.ToArray();
        return new(Convert.ToHexStringLower(MD5.HashData(_rom.AsSpan(0, size))), _files, _packed, _sound);
    }

    private int Word(int bank, int at) => Word(_rom, bank, at);
    private static int Word(byte[] rom, int bank, int at) => BitConverter.ToUInt16(rom, (bank & 0x7f) << 15 | at & 0x7fff);
    private uint Long(int bank, int at) => (uint)(Word(bank, at) | _rom[(bank & 0x7f) << 15 | at + 2 & 0x7fff] << 16);

    /// <summary>False: it was there already.</summary>
    private bool Unpack(uint address, string name)
    {
        if (_packed.ContainsKey(address) || _patched && (address & 0x808000) != 0x808000)
            return false;
        try
        {
            _files[name] = Decompress.Unpack(_rom, address);
        }
        catch (Exception e) when (_patched && e is InvalidDataException or IndexOutOfRangeException)
        {
            return false;
        }
        _packed[address] = name;
        return true;
    }

    private void TakeSound(uint address, string name)
    {
        if ((_patched ? (address & 0x808000) != 0x808000 : address >> 16 < 0xCF) || _sound.ContainsKey(address))
            return;
        int at = Offset(address), end = at;
        while (end + 1 < _rom.Length && BitConverter.ToUInt16(_rom, end) is var size && size != 0)
            end += size + 4;
        end += 2;
        if (end > _rom.Length || end - at > 0x10000)   // more than the sound chip has room for
            return;
        _files[name] = _rom[at..end];
        _sound[address] = name;
    }

    private static int Offset(uint address) => (int)((address >> 16 & 0x7f) << 15 | address & 0x7fff);

    /// <summary>All the rooms (their addresses in bank 8F), going through the doors.</summary>
    /// <param name="patched">They can be anywhere in their banks, and lead to anything.</param>
    public static SortedSet<int> Rooms(byte[] rom, bool patched = false)
    {
        var rooms = new SortedSet<int>();
        var todo = new Queue<int>();
        foreach (ushort first in FirstRooms)
            todo.Enqueue(first);
        if (patched)   // and where the game can begin again: the save stations' of each area
            for (int area = 0; area < 8; area++)
                for (int station = Word(rom, 0x80, 0xC4B5 + area * 2), i = 0; i < 32 && station is >= 0x8000 and < 0xFFF0 && IsRoom(rom, Word(rom, 0x80, station)); i++, station += 14)
                    todo.Enqueue(Word(rom, 0x80, station));
        while (todo.TryDequeue(out int room))
            if ((!patched || IsRoom(rom, room)) && rooms.Add(room))
                foreach (int door in Doors(rom, room, patched))
                    todo.Enqueue(Word(rom, 0x83, door));
        return rooms;
    }

    /// <summary>A room's doors (their addresses in bank 83). Elevators' ends, which lead nowhere, are not among them.</summary>
    public static List<int> Doors(byte[] rom, int room, bool patched = false)
    {
        var doors = new List<int>();
        if (patched)
        {
            for (int list = Word(rom, 0x8F, room + 9); list is >= 0x8000 and < 0xFFFE && Word(rom, 0x8F, list) is >= 0x8000 and < 0xFFF4 and int door && IsRoom(rom, Word(rom, 0x83, door)); list += 2)
                doors.Add(door);
            return doors;
        }
        for (int list = Word(rom, 0x8F, room + 9); Word(rom, 0x8F, list) is >= 0x88FE and < 0xABF0 and int door; list += 2)
        {
            if (Word(rom, 0x83, door) is < 0x91F8 or > 0xE82C)
                break;   // an elevator's end, or past the list
            doors.Add(door);
        }
        return doors;
    }

    /// <summary>There may be a room there: an area, a size, doors, and its states end.</summary>
    internal static bool IsRoom(byte[] rom, int room)
    {
        if (room is < 0x8000 or > 0xFFD0)
            return false;
        int width = rom[0xF << 15 | room + 4 & 0x7fff], height = rom[0xF << 15 | room + 5 & 0x7fff];
        return rom[0xF << 15 | room + 1 & 0x7fff] < 8 && width is > 0 and <= 16 && height is > 0 and <= 16 && Word(rom, 0x8F, room + 9) >= 0x8000 && States(rom, room, true).Count > 0;
    }

    /// <summary>What a room can be: its states' addresses in bank 8F, the usual one last.</summary>
    public static List<int> States(byte[] rom, int room, bool patched = false)
    {
        var states = new List<int>();
        for (int at = room + 11; ;)
        {
            int condition = Word(rom, 0x8F, at);
            switch (condition)
            {
                case 0xE5E6:   // else
                    states.Add(at + 2);
                    return states;
                case 0xE612 or 0xE629:   // an event, a boss: which one, then the state
                    states.Add(Word(rom, 0x8F, at + 3));
                    at += 5;
                    break;
                case 0xE5EB:   // the door it is entered by
                    states.Add(Word(rom, 0x8F, at + 4));
                    at += 6;
                    break;
                case 0xE5FF or 0xE640 or 0xE652 or 0xE669 or 0xE678:   // Tourian's boss, items
                    states.Add(Word(rom, 0x8F, at + 2));
                    at += 4;
                    break;
                case var _ when patched:
                    // One of the patch's own: as the game does here (HandleRoomDefStateSelect), on to the usual state
                    if (AfterUnknown(rom, at) is not (> 0 and var usual))
                        return [];
                    at = usual;
                    break;
                default:
                    throw new InvalidDataException($"Room {room:X4} has a condition {condition:X4} that is not known");
            }
        }
    }

    /// <summary>After a condition that is not known, how long is not known too: the usual state's mark. 0: none near.</summary>
    internal static int AfterUnknown(byte[] rom, int at)
    {
        for (int i = at + 2; i < at + 64 && i < 0xFFE4; i++)
            if (Word(rom, 0x8F, i) == 0xE5E6)
                return i;
        return 0;
    }

    // The packed ones among the commands that load a state's background
    private IEnumerable<uint> Backgrounds(int at)
    {
        if (at < 0x8000)
            yield break;
        while (!_patched || at < 0xFFF0)
        {
            int command = Word(0x8F, at);
            at += 2;
            switch (command)
            {
                case 0: yield break;
                case 2 or 8: at += 7; break;
                case 4: yield return Long(0x8F, at); at += 5; break;
                case 6 or 0xA or 0xC: break;
                case 0xE: at += 9; break;
                case var _ when _patched: yield break;
                default: throw new InvalidDataException($"A background has a command {command:X} that is not known");
            }
        }
    }
}
