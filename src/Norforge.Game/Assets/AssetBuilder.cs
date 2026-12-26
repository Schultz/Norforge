using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>
/// Makes the <see cref="GameAssets"/> from the player's ROM: goes through all the rooms by their doors, unpacks their levels,
/// backgrounds and tile sets, then the scenes, and takes out the music. What it found is no longer in the banks.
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

    private readonly byte[] _rom;   // the ROM, from which what is found is taken out
    private readonly byte[] _whole;
    private readonly SortedDictionary<string, byte[]> _files = new(StringComparer.Ordinal);
    private readonly Dictionary<uint, string> _packed = [], _sound = [];

    private AssetBuilder(byte[] rom)
    {
        _whole = rom;
        _rom = (byte[])rom.Clone();
    }

    /// <param name="romFile">Checked before by <see cref="RomFile.Problem"/>.</param>
    public static GameAssets Build(string romFile) => new AssetBuilder(RomFile.Load(romFile)).Build();

    private GameAssets Build()
    {
        for (int i = 0; i < TileSets; i++)
        {
            int at = Word(0x8F, 0xE7A7 + i * 2);
            Unpack(Long(0x8F, at), $"tilesets/{i:X2}/table");
            Unpack(Long(0x8F, at + 3), $"tilesets/{i:X2}/tiles");
            Unpack(Long(0x8F, at + 6), $"tilesets/{i:X2}/palette");
        }
        foreach (int room in Rooms(_whole))
        {
            int level = 0, background = 0;
            foreach (int state in States(_whole, room))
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

        for (int bank = 0; bank < 0x60; bank++)
            if (_rom.AsSpan(bank << 15, 0x8000) is var data && data.ContainsAnyExcept((byte)0))
                _files[$"banks/{bank | 0x80:X2}"] = data.ToArray();
        return new(_files, _packed, _sound);
    }

    private int Word(int bank, int at) => Word(_whole, bank, at);
    private static int Word(byte[] rom, int bank, int at) => BitConverter.ToUInt16(rom, (bank & 0x7f) << 15 | at & 0x7fff);
    private uint Long(int bank, int at) => (uint)(Word(bank, at) | _whole[(bank & 0x7f) << 15 | at + 2 & 0x7fff] << 16);

    /// <summary>False: it was there already.</summary>
    private bool Unpack(uint address, string name)
    {
        if (_packed.ContainsKey(address))
            return false;
        _files[name] = Decompress.Unpack(_whole, address, out int end);
        _packed[address] = name;
        TakeOut(address, end);
        return true;
    }

    private void TakeSound(uint address, string name)
    {
        if (address >> 16 < 0xCF || _sound.ContainsKey(address))
            return;
        int at = Offset(address), end = at;
        while (BitConverter.ToUInt16(_whole, end) is var size && size != 0)
            end += size + 4;
        end += 2;
        _files[name] = _whole[at..end];
        _sound[address] = name;
        TakeOut(address, end);
    }

    private static int Offset(uint address) => (int)((address >> 16 & 0x7f) << 15 | address & 0x7fff);
    private void TakeOut(uint address, int end) => _rom.AsSpan(Offset(address)..end).Clear();

    /// <summary>All the rooms (their addresses in bank 8F), going through the doors.</summary>
    public static SortedSet<int> Rooms(byte[] rom)
    {
        var rooms = new SortedSet<int>();
        var todo = new Queue<int>();
        foreach (ushort first in FirstRooms)
            todo.Enqueue(first);
        while (todo.TryDequeue(out int room))
            if (rooms.Add(room))
                foreach (int door in Doors(rom, room))
                    todo.Enqueue(Word(rom, 0x83, door));
        return rooms;
    }

    /// <summary>A room's doors (their addresses in bank 83). Elevators' ends, which lead nowhere, are not among them.</summary>
    public static List<int> Doors(byte[] rom, int room)
    {
        var doors = new List<int>();
        for (int list = Word(rom, 0x8F, room + 9); Word(rom, 0x8F, list) is >= 0x88FE and < 0xABF0 and int door; list += 2)
        {
            if (Word(rom, 0x83, door) is < 0x91F8 or > 0xE82C)
                break;   // an elevator's end, or past the list
            doors.Add(door);
        }
        return doors;
    }

    /// <summary>What a room can be: its states' addresses in bank 8F, the usual one last.</summary>
    public static List<int> States(byte[] rom, int room)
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
                default:
                    throw new InvalidDataException($"Room {room:X4} has a condition {condition:X4} that is not known");
            }
        }
    }

    // The packed ones among the commands that load a state's background
    private IEnumerable<uint> Backgrounds(int at)
    {
        if (at < 0x8000)
            yield break;
        while (true)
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
                default: throw new InvalidDataException($"A background has a command {command:X} that is not known");
            }
        }
    }
}
