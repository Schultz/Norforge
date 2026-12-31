using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The ROM's packed data (bank 80).</summary>
public static unsafe class Decompress
{
    /// <summary>From the game's assets, where it is unpacked; or from its bank, as the original does.</summary>
    public static void ToMem(uint source, byte* to)  // 0x80B119
    {
        if (Assets?.Unpacked(source) is { } ready)
        {
            long room = g_ram + 0x20000 - to;
            if (to < g_ram || ready.Length > room)
                throw new InvalidDataException($"{Assets.NameOf(source)} is {ready.Length} bytes long: the game has room for {Math.Max(room, 0)}");
            ready.CopyTo(new Span<byte>(to, ready.Length));
        }
        else
            try
            {
                Unpack(g_rom, source, to, (int)Math.Clamp(g_ram + 0x20000 - to, 0, 0x20000));
            }
            catch (InvalidDataException) when (Assets?.Patch != null) { }   // a room that the patch left broken: seen so
    }

    public static byte[] Unpack(byte[] rom, uint address)
    {
        byte[] to = new byte[0x20000];
        fixed (byte* from = rom, start = to)
        {
            int size = Unpack(from, address, start, to.Length);
            return to[..size];
        }
    }

    private static int Unpack(byte* rom, uint address, byte* to, int most)
    {
        uint source = address;
        int at = 0;
        while (true)
        {
            int b = Next();
            if (b == 0xFF)
                return at;
            int command = b & 0xE0, length = (b & 0x1F) + 1;
            if (command == 0xE0)
            {
                command = b << 3 & 0xE0;
                length = ((b & 3) << 8 | Next()) + 1;
            }
            if (at + length > most)
                throw new InvalidDataException($"What is packed at {address:X6} does not end");
            switch (command)
            {
                case 0x20:   // one byte, many times
                    for (byte value = Next(); length > 0; length--)
                        to[at++] = value;
                    break;
                case 0x40:   // two bytes in turn
                {
                    byte even = Next(), odd = Next();
                    for (int i = 0; i < length; i++)
                        to[at++] = (i & 1) == 0 ? even : odd;
                    break;
                }
                case 0x60:   // counting up
                    for (byte value = Next(); length > 0; length--)
                        to[at++] = value++;
                    break;
                case >= 0x80:   // from what is unpacked already: by its place, or from 0xC0 by its distance; inverted or not
                {
                    byte invert = (byte)((command & 0x20) != 0 ? 0xff : 0);
                    int from = command >= 0xC0 ? at - Next() : Next() | Next() << 8;
                    if (from < 0 || from + length > most)
                        throw new InvalidDataException($"What is packed at {address:X6} is made of what is not there");
                    for (; length > 0; length--)
                        to[at++] = (byte)(to[from++] ^ invert);
                    break;
                }
                default:   // as they are
                    for (; length > 0; length--)
                        to[at++] = Next();
                    break;
            }
        }

        byte Next()
        {
            byte b = rom[(source >> 16 << 15 | source & 0x7fff) & 0x3fffff];
            if ((source++ & 0xffff) == 0xffff)
                source += 0x8000;
            return b;
        }
    }
}
