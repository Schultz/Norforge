using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The list of the frame's sprites (banks 80 and 81).</summary>
public static unsafe class Sprites
{
    /// <summary>Puts the sprites that the frame did not use below the picture.</summary>
    public static void ClearUnusedOam()
    {
        for (int i = oam_next_ptr >> 2; i < 0x80; i++)
            oam_ent[i].ycoord = 0xf0;
        oam_next_ptr = 0;
    }

    public static void ClearOamExt()  // 0x808B1A
    {
        Clear(Addr16(oam_ext), 32);
        View.ForgetSprites();
    }

    /// <summary>Adds an object of several sprites; those that wrap round from the picture's bottom to its top are left out.</summary>
    public static void DrawSpritemap(int bank, ushort map, ushort x, ushort y, ushort chr) => Draw(bank, map, x, y, chr, false);  // 0x81879F

    /// <summary>For an object whose centre is above or below the picture.</summary>
    public static void DrawSpritemapOffScreen(ushort map, ushort x, ushort y, ushort chr) => Draw(0x8C, map, x, y, chr, true);  // 0x818853

    private static void Draw(int bank, ushort map, ushort centreX, ushort centreY, ushort chr, bool offScreen)
    {
        byte* p = RomPtr(bank, map);
        int n = Word(p), at = oam_next_ptr;
        p += 2;
        for (; n != 0 && at < 0x200; n--, at += 4, p += 5)
        {
            int x = centreX + Word(p);
            int y = (byte)centreY + p[2];
            bool below = !Sign8(p[2]) ? y >= 0xe0 : (y & 0x100) != 0 ? (byte)y >= 0xe0 : (byte)y < 0xe0;
            if (below != offScreen)
                (x, y) = (0x180, 0xe0);
            ref OamEnt oam = ref oam_ent[at >> 2];
            oam.xcoord = (byte)x;
            oam.ycoord = (byte)y;
            oam.charnum_flags = (ushort)(chr | Word(p + 3) & 0xF1FF);
            int large = Sign16(Word(p)) ? 2 : 0;
            oam_ext[at >> 5] |= (ushort)((x >> 8 & 1 | large) << 2 * (at >> 2 & 7));
        }
        oam_next_ptr = (ushort)at;
    }
}
