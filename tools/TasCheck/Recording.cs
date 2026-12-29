using System.Runtime.InteropServices;

namespace TasCheck;

/// <summary>What record.lua wrote of the run in lsnes: the watched words each time the game has waited for the picture, and all the memory in each room.</summary>
internal sealed class Recording
{
    /// <summary>In the order of record.lua.</summary>
    public static readonly int[] Watched =
        [0x8B, 0x8F, 0xDFE, 0xE00, 0x998, 0x79B, 0x78D, 0xAF6, 0xAFA, 0xAF8, 0xAFC, 0x9C2, 0x9C6, 0x9CA, 0x9CE, 0x9D6, 0x9A4, 0x9A8, 0x5E5, 0x5B6, 0x5B8, 0x9DA, 0x9DC, 0x9DE, 0x9E0, 0xA1C, 0x911, 0x915, 0xF8C, 0xB42, 0xB2E, 0x93F, 0x943];
    private const int Size = 4 + 33 * 2;

    private readonly byte[] _waits;
    /// <summary>By the wait: where each room's memory is in dumps.bin.</summary>
    public SortedDictionary<int, long> Rooms { get; } = [];
    public string Folder { get; }
    public int Count => _waits.Length / Size;

    public Recording(string folder)
    {
        Folder = folder;
        _waits = Read("waits.bin");
        foreach (string line in System.Text.Encoding.ASCII.GetString(Read("notes.txt")).Split('\n'))
            if (line.Split(' ') is ["dump", var at, "wait", var wait, ..])
                Rooms[int.Parse(wait)] = long.Parse(at);
    }

    /// <summary>The movie's frame: more than one can pass in a wait, when the console was late.</summary>
    public int Movie(int wait) => BitConverter.ToInt32(_waits, wait * Size);

    public ushort this[int wait, int address] => MemoryMarshal.Cast<byte, ushort>(_waits.AsSpan(wait * Size + 4, Size - 4))[Array.IndexOf(Watched, address)];

    /// <summary>What the game read at the end of a wait, for what it does next; in the order of <see cref="Norforge.SuperMetroid.SnesConsole.RunFrame"/>.</summary>
    public int Buttons(int wait)
    {
        int read = this[wait, 0x8B], buttons = 0;
        for (int i = 0; i < 12; i++)
            if ((read & 0x8000 >> i) != 0)
                buttons |= 1 << i;
        return buttons;
    }

    /// <summary>WRAM, VRAM, CGRAM, OAM and SRAM.</summary>
    public byte[] Room(int wait)
    {
        using var file = new FileStream(Path.Combine(Folder, "dumps.bin"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        byte[] all = new byte[0x20000 + 0x10000 + 0x200 + 0x220 + 0x2000];
        file.Position = Rooms[wait];
        file.ReadExactly(all);
        return all;
    }

    // It may still be recorded
    private byte[] Read(string name)
    {
        using var file = new FileStream(Path.Combine(Folder, name), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        byte[] all = new byte[file.Length];
        file.ReadExactly(all);
        return all;
    }
}
