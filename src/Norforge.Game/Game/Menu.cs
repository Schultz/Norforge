using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>What the menus share: their graphics, their page of text, their sprites (banks 81 and 82).</summary>
public static unsafe class Menu
{
    public const int Missile = 0, HelmetA = 2;
    /// <summary>The page's tile with nothing on it.</summary>
    public const ushort Empty = 15;
    public const byte SoundMove = 0x37, SoundConfirm = 0x38;
    private const ushort SpriteColors = 0xE00;

    // Sprites with an animation: 0 the missile that points at a line, 2 to 4 the helmets of the three saves.
    // The memory is that of the enemies' projectiles in the game.
    public static ushort* Timer => (ushort*)(g_ram + 0x198D);
    public static ushort* Frame => eproj_id;
    public static ushort* X => eproj_id + 5;
    public static ushort* Y => eproj_id + 10;

    /// <summary>The page of text, 32 by 32 tiles.</summary>
    public static ushort* Page => (ushort*)(g_ram + 0x3600);
    /// <summary>Added to the tiles of a text: its colors. (The first enemy's palette_index in the game.)</summary>
    public static ref ushort TextColors => ref *(ushort*)(g_ram + 0xF96);
    public const ushort Bright = 0, Dim = 0x400;

    public static void MapVram()  // 0x818DBA
    {
        reg_TS = 0;
        reg_OBSEL = 3;
        reg_BG1SC = 0x51;
        reg_BG2SC = 0x58;
        reg_BG3SC = 0x5C;
        reg_BG12NBA = 0;
        reg_BG34NBA = 4;
        reg_TM = 0x13;
    }

    public static void LoadTiles()  // 0x818DDB
    {
        Nmi.CopyToVram(0x8e8000, 0x0000, 0x5600);
        Nmi.CopyToVram(0xb68000, 0x3000, 0x2000);
        Nmi.CopyToVram(0xb6c000, 0x6000, 0x2000);
        Nmi.CopyToVram(0x8ed600, 0x4000, 0x0600);
    }

    public static void LoadPalettes() =>  // 0x819486
        new Span<ushort>(RomPtr(0x8ee400), 256).CopyTo(new Span<ushort>(palette_buffer, 256));

    // ---- The page ----

    /// <param name="first">The first tile, from the page's top left.</param>
    public static void FillPage(int first, int count) => new Span<ushort>(Page + first, count).Fill(Empty);
    public static void ClearPage() => FillPage(0, 0x400);  // 0x8195A6

    /// <summary>Writes a text of the ROM (bank 81), which may have several lines.</summary>
    /// <param name="at">In bytes from the page's top left, 64 a line, as in the ROM's code.</param>
    public static void Text(int at, ushort text)  // 0x81B3E2
    {
        int line = at >> 1, tile = line;
        for (ushort* p = (ushort*)RomPtr(0x81, text); *p != 0xffff; p++)
        {
            if (*p == 0xfffe)
                tile = line += 32;
            else
                Page[tile++] = (ushort)(TextColors | *p);
        }
    }

    /// <summary>To the picture chip in the next vertical blank.</summary>
    public static void QueuePage(byte map) => Nmi.QueueCopyToVram(0x7e3600, (ushort)((map & 0xFC) << 8), 0x800);  // 0x81969F

    // ---- Sprites ----

    /// <summary>Like <see cref="Sprites.DrawSpritemap"/>, with nothing done at the picture's edges.</summary>
    public static void DrawSprite(int id, ushort x, ushort y, ushort chr)  // 0x81891F
    {
        byte* p = RomPtr(0x82, ((ushort*)RomPtr(0x82, 0xc569))[(ushort)id]);
        int at = oam_next_ptr;
        int n = Word(p);
        for (p += 2; n > 0; n--, p += 5, at = at + 4 & 0x1FF)
        {
            int spriteX = x + Word(p);
            ref OamEnt oam = ref oam_ent[at >> 2];
            oam.xcoord = (byte)spriteX;
            oam.ycoord = (byte)(y + p[2]);
            oam.charnum_flags = (ushort)(chr | Word(p + 3) & 0xF1FF);
            int large = Sign16(Word(p)) ? 2 : 0;
            oam_ext[at >> 5] |= (ushort)((spriteX >> 8 & 1 | large) << 2 * (at >> 2 & 7));
        }
        oam_next_ptr = (ushort)at;
    }

    public static void DrawBorderSamusData() => DrawSprite(0x48, 0x80, 0x10, SpriteColors);  // 0x82BA35
    public static void DrawBorderCopy() => DrawSprite(0x49, 0x80, 0x10, SpriteColors);  // 0x82BA48
    public static void DrawBorderClear() => DrawSprite(0x4A, 0x7C, 0x10, SpriteColors);  // 0x82BA5B

    public static void DrawMissile()  // 0x82BA6E
    {
        if (Timer[Missile] != 0 && --Timer[Missile] == 0)
        {
            Frame[Missile] = (ushort)(Frame[Missile] + 1 & 3);
            Timer[Missile] = 8;
        }
        DrawSprite(0x37 - Frame[Missile], X[Missile], Y[Missile], SpriteColors);
    }

    /// <summary>A save's helmet: once its timer is set, it turns until it faces the player.</summary>
    public static void DrawHelmet(int i)  // 0x819DE4
    {
        if (Timer[i] != 0 && --Timer[i] == 0)
        {
            if (Sign16(Frame[i] - 7))
            {
                Timer[i] = 8;
                ++Frame[i];
            }
            else
                Frame[i] = 7;
        }
        DrawSprite(0x2c + Frame[i], X[i], Y[i], SpriteColors);
    }

    /// <summary>The arrow from the copied save to the other.</summary>
    public static void DrawCopyArrow(int from, int to)  // 0x82BABA
    {
        int arrow = from >= to
            ? from - to >= 2 ? 3 : from == 1 ? 4 : 5
            : to - from >= 2 ? 0 : from == 0 ? 1 : 2;
        ushort* p = (ushort*)RomPtr(0x82bb0c) + arrow * 3;   // sprite, x, y
        DrawSprite(p[0], p[1], p[2], 0x200);
    }
}
