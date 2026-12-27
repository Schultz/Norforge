using System.Buffers.Binary;
using System.Numerics;

namespace Norforge.Launcher.Model;

/// <summary>One of the three saves as the game's own menu tells it, and how much was found.</summary>
internal sealed record SaveSlot(int Number, int Energy, int MaxEnergy, int Reserve, int Missiles, int SuperMissiles, int PowerBombs, string Area, int Hours, int Minutes, int Percent);

internal static class SaveSlots
{
    private const int FileSize = 0x2000, SlotSize = 0x65C;
    private static readonly int[] s_offsets = [0x10, 0x66C, 0xCC8];
    private static readonly string[] s_areas = ["Crateria", "Brinstar", "Norfair", "Wrecked Ship", "Maridia", "Tourian", "Ceres", "Debug"];

    /// <summary>Null for a slot that is empty: also one whose sum is wrong, which the game clears.</summary>
    public static SaveSlot?[] Read(string file)
    {
        var slots = new SaveSlot?[3];
        try
        {
            if (File.Exists(file) && File.ReadAllBytes(file) is { Length: FileSize } save)
                for (int i = 0; i < 3; i++)
                    slots[i] = Read(save, i);
        }
        catch (IOException) { }   // the game is writing it
        return slots;
    }

    private static SaveSlot? Read(byte[] save, int slot)
    {
        ReadOnlySpan<byte> all = save, data = all.Slice(s_offsets[slot], SlotSize);
        ushort sum = 0;
        for (int i = 0; i < SlotSize; i += 2)
            sum += BinaryPrimitives.ReadUInt16LittleEndian(data[i..]);
        if (!Sum(all, 0, slot, sum) && !Sum(all, 0x1FF0, slot, sum))
            return null;
        // The first 96 bytes are the game's memory from 0x9A2 on
        int maxEnergy = Word(data, 0x9C4), reserve = Word(data, 0x9D4), missiles = Word(data, 0x9C8), supers = Word(data, 0x9CC), bombs = Word(data, 0x9D0);
        if (maxEnergy == 0)
            return null;   // zeros have a right sum
        // As the game counts at its end: 100 things
        int found = (maxEnergy - 99) / 100 + reserve / 100 + (missiles + supers + bombs) / 5
            + BitOperations.PopCount((uint)Word(data, 0x9A4)) + BitOperations.PopCount((uint)Word(data, 0x9A8));
        int area = BinaryPrimitives.ReadUInt16LittleEndian(data[0x158..]);
        return new(slot, Word(data, 0x9C2), maxEnergy, reserve, missiles, supers, bombs, area < s_areas.Length ? s_areas[area] : "?", Word(data, 0x9E0), Word(data, 0x9DE), Math.Clamp(found, 0, 100));
    }

    private static bool Sum(ReadOnlySpan<byte> save, int at, int slot, ushort sum) =>
        BinaryPrimitives.ReadUInt16LittleEndian(save[(at + slot * 2)..]) == sum && BinaryPrimitives.ReadUInt16LittleEndian(save[(at + 8 + slot * 2)..]) == (ushort)~sum;

    private static int Word(ReadOnlySpan<byte> data, int address) => BinaryPrimitives.ReadUInt16LittleEndian(data[(address - 0x9A2)..]);
}
