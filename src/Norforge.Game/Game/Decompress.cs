using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The ROM's packed data (bank 80).</summary>
public static unsafe class Decompress
{
    public static void ToMem(uint source, byte* to)  // 0x80B119
    {
        int at = 0;
        while (true)
        {
            int b = Next();
            if (b == 0xFF)
                return;
            int command = b & 0xE0, length = (b & 0x1F) + 1;
            if (command == 0xE0)
            {
                command = b << 3 & 0xE0;
                length = ((b & 3) << 8 | Next()) + 1;
            }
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
            byte b = *RomPtr(source);
            if ((source++ & 0xffff) == 0xffff)
                source += 0x8000;
            return b;
        }
    }
}
