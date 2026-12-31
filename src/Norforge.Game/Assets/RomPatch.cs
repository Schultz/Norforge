using System.Buffers.Binary;

namespace Norforge;

/// <summary>
/// A fan's patch: what differs between the original ROM and theirs, as an .ips, .ups or .bps file. It is put on the ROM in memory.
/// </summary>
public static class RomPatch
{
    /// <summary>The kinds of files.</summary>
    public static readonly string[] Kinds = [".ips", ".ups", ".bps"];
    /// <summary>The most that the game's way to read the ROM can reach: 4 MB.</summary>
    public const int LargestRom = 0x400000;
    private const int CopierHeader = 0x200, Sums = 12;

    public static bool Is(ReadOnlySpan<byte> file) => file.StartsWith("PATCH"u8) || file.StartsWith("UPS1"u8) || file.StartsWith("BPS1"u8);

    /// <param name="rom">The original, without a copier's header.</param>
    /// <returns>The ROM it makes, without one too.</returns>
    /// <exception cref="InvalidDataException">It cannot be: what to tell the player.</exception>
    public static byte[] Apply(byte[] rom, byte[] patch)
    {
        byte[] made;
        try
        {
            made = patch.AsSpan().StartsWith("PATCH"u8) ? ApplyIps(rom, patch) : Is(patch) ? ApplySummed(rom, patch)
                : throw new InvalidDataException("This is not a patch (.ips, .ups or .bps).");
        }
        catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException or OverflowException)
        {
            throw new InvalidDataException("This patch is damaged. Download it again.");
        }
        if (made.Length % 0x8000 == CopierHeader)
            made = made[CopierHeader..];
        if (made.Length > LargestRom)
            throw new InvalidDataException("This patch makes a ROM larger than 4 MB. Norforge cannot read those.");
        if (made.Length < rom.Length)
            throw new InvalidDataException("This patch is for another game, or damaged.");
        return made;
    }

    private static byte[] Headed(byte[] rom) => [.. new byte[CopierHeader], .. rom];

    // ---- .ips: "PATCH", then pieces (where: 3 bytes, how many: 2, high byte first; none: a run, its length and its byte), "EOF".
    // It does not say what it is for

    private readonly record struct Piece(int At, int Length, int From, byte Fill);   // From below 0: a run

    private static byte[] ApplyIps(byte[] rom, byte[] patch)
    {
        var pieces = new List<Piece>();
        int p = 5;
        while (Next(3) is var at && at != 0x454f46)
        {
            int length = Next(2);
            if (length == 0)
                pieces.Add(new(at, Next(2), -1, (byte)Next(1)));
            else
            {
                pieces.Add(new(at, length, p, 0));
                p += length;
                if (p > patch.Length)
                    throw new IndexOutOfRangeException();
            }
        }

        if (IsForHeaded(rom, patch, pieces))
            rom = Headed(rom);
        int end = pieces.Count == 0 ? 0 : pieces.Max(x => x.At + x.Length);
        if (end > LargestRom + CopierHeader)
            throw new InvalidDataException("This patch makes a ROM larger than 4 MB. Norforge cannot read those.");
        byte[] made = rom;
        Array.Resize(ref made, Math.Max(rom.Length, end));
        if (made == rom)
            made = [.. rom];
        foreach (Piece piece in pieces)
        {
            Span<byte> to = made.AsSpan(piece.At, piece.Length);
            if (piece.From < 0)
                to.Fill(piece.Fill);
            else
                patch.AsSpan(piece.From, piece.Length).CopyTo(to);
        }
        // Whole banks: one that ends in the middle of its last is made longer by the console too
        int header = made.Length % 0x8000 == CopierHeader || rom.Length % 0x8000 == CopierHeader ? CopierHeader : 0, banks = (made.Length - header + 0x7fff) / 0x8000;
        Array.Resize(ref made, header + banks * 0x8000);
        return made;

        int Next(int count)
        {
            int value = 0;
            for (; count > 0; count--)
                value = value << 8 | patch[p++];
            return value;
        }
    }

    // Of two places, 0x200 bytes apart. A patch made of two files begins and ends each piece with a byte that it changes: at the wrong place, one
    // in some fifty is the ROM's by chance. One from an assembler has whole instructions: at the right place, many of those bytes are the ROM's
    private static bool IsForHeaded(byte[] rom, byte[] patch, List<Piece> pieces)
    {
        int here = Same(0), headed = Same(CopierHeader);
        return Math.Max(here, headed) * 8 > pieces.Count * 2 ? headed > here : headed < here;

        int Same(int header) => pieces.Where(x => x.Length > 0).Sum(x => (Is(x, 0, header) ? 1 : 0) + (Is(x, x.Length - 1, header) ? 1 : 0));
        bool Is(Piece x, int i, int header)
        {
            int at = x.At + i - header;
            return at > 0 && at < rom.Length - 1 && rom[at] == (x.From < 0 ? x.Fill : patch[x.From + i])
                && !(rom[at - 1] == rom[at] && rom[at] == rom[at + 1]);   // where all is the same, it says nothing
        }
    }

    // ---- .ups and .bps say which file they are for, which they make, and their own sum: the CRC-32 of each, at the end

    private static byte[] ApplySummed(byte[] rom, byte[] patch)
    {
        ReadOnlySpan<byte> sums = patch.AsSpan(patch.Length - Sums);
        uint before = BinaryPrimitives.ReadUInt32LittleEndian(sums), after = BinaryPrimitives.ReadUInt32LittleEndian(sums[4..]), own = BinaryPrimitives.ReadUInt32LittleEndian(sums[8..]);
        if (Sum(patch.AsSpan(0, patch.Length - 4)) != own)
            throw new InvalidDataException("This patch is damaged. Download it again.");
        if (Sum(rom) != before)
        {
            rom = Headed(rom);   // (a header of zeros: most are)
            if (Sum(rom) != before)
                throw new InvalidDataException("This patch is not made for the original Super Metroid (Japan, USA): for another version, or on top of another patch.");
        }
        byte[] made = patch[0] == 'U' ? ApplyUps(rom, patch) : ApplyBps(rom, patch);
        return Sum(made) == after ? made : throw new InvalidDataException("This patch is damaged. Download it again.");
    }

    // 7 bits a byte, the low ones first, the last byte with its high bit; each length has one way to be written
    private static int Number(byte[] patch, ref int p)
    {
        long value = 0;
        for (int shift = 0; shift < 35; shift += 7)
        {
            byte b = patch[p++];
            value += (long)(b & 0x7f) << shift;
            if ((b & 0x80) != 0)
                return checked((int)value);
            value += 1L << shift + 7;
        }
        throw new IndexOutOfRangeException();
    }

    private static byte[] New(int length) => length <= LargestRom + CopierHeader ? new byte[length] : throw new InvalidDataException("This patch makes a ROM larger than 4 MB. Norforge cannot read those.");

    // Pieces: how many bytes stay, then what to combine the next ones with, until a 0
    private static byte[] ApplyUps(byte[] rom, byte[] patch)
    {
        int p = 4, end = patch.Length - Sums;
        Number(patch, ref p);
        byte[] made = New(Number(patch, ref p));
        rom.AsSpan(0, Math.Min(rom.Length, made.Length)).CopyTo(made);
        for (int at = 0; p < end; at++)
        {
            at = checked(at + Number(patch, ref p));
            for (byte b; (b = patch[p++]) != 0; at++)
                if (at < made.Length)
                    made[at] ^= b;
        }
        return made;
    }

    // Pieces: from the same place, from the patch, from another place of the ROM, or of what is made already
    private static byte[] ApplyBps(byte[] rom, byte[] patch)
    {
        int p = 4, end = patch.Length - Sums;
        Number(patch, ref p);
        byte[] made = New(Number(patch, ref p));
        int note = Number(patch, ref p);
        p = checked(p + note);
        int at = 0, fromRom = 0, fromMade = 0;
        while (p < end)
        {
            int piece = Number(patch, ref p), kind = piece & 3, length = (piece >> 2) + 1;
            if (kind >= 2)
            {
                int move = Number(patch, ref p);
                move = (move & 1) != 0 ? -(move >> 1) : move >> 1;
                if (kind == 2)
                    fromRom += move;
                else
                    fromMade += move;
            }
            for (; length > 0; length--, at++)
                made[at] = kind switch { 0 => rom[at], 1 => patch[p++], 2 => rom[fromRom++], _ => made[fromMade++] };
        }
        return made;
    }

    /// <summary>CRC-32, as these files have it.</summary>
    public static uint Sum(ReadOnlySpan<byte> data)
    {
        uint sum = ~0u;
        foreach (byte b in data)
            sum = s_sums[(byte)(sum ^ b)] ^ sum >> 8;
        return ~sum;
    }
    private static readonly uint[] s_sums = [.. Enumerable.Range(0, 256).Select(i =>
    {
        uint sum = (uint)i;
        for (int k = 0; k < 8; k++)
            sum = (sum & 1) != 0 ? sum >> 1 ^ 0xEDB88320 : sum >> 1;
        return sum;
    })];
}
