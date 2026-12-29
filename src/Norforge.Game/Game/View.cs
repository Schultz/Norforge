using Norforge.Snes;
using static Norforge.SuperMetroid.Ram;

namespace Norforge.SuperMetroid;

/// <summary>
/// A picture wider than the console's 256 pixels. Those stay as they are; to their left and right the room goes on, from its
/// level in memory (the picture chip only has the columns that the game is about to scroll to), with the sprites that are there.
/// Near the room's end the 256 are not in the middle: the view stays in the room while the game's camera goes on.
/// </summary>
/// <remarks>Off (<see cref="Width"/> 256) nothing here has any effect on the game.</remarks>
public static unsafe class View
{
    public const int MaxWidth = 256 + Ppu.MaxExtraSide;
    private const int Blur = 16;   // how far a part that is shown fades into one that is not

    private static int s_width = 256;
    private static float s_left;
    private static float s_fade;   // of the sides: 0 in doors and where there is no room
    private static int s_room = -1;
    private static bool s_enemyOnBackground;
    private static readonly float[] s_shown = new float[0x40];   // each of the room's screens: those the camera cannot go to are dark
    private static readonly short[] s_spriteX = new short[128], s_drawnX = new short[128];
    private static readonly bool[] s_spriteKnown = new bool[128], s_drawnKnown = new bool[128];

    /// <summary>Of the whole picture, even, 256 to <see cref="MaxWidth"/>.</summary>
    public static int Width
    {
        get => s_width;
        set => s_width = Math.Clamp(value & ~1, 256, MaxWidth);
    }

    /// <summary>The game wakes the enemies, and keeps the shots, as far as is seen. Else as far as in the original.</summary>
    public static bool WidensGame { get; set; } = true;
    /// <summary>The energy at the picture's left, the map at its right.</summary>
    public static bool SpreadsHud { get; set; } = true;

    /// <summary>Columns seen to the left and to the right of the game's 256.</summary>
    public static int Left { get; private set; }
    public static int Right { get; private set; }
    /// <summary>Where in the picture the 256 begin.</summary>
    public static int Origin { get; private set; }

    /// <summary>The same for what the game does.</summary>
    public static int ReachLeft { get; private set; }
    public static int ReachRight { get; private set; }

    // ---- For the game's code, in the place of its own tests: with no reach, the same ----

    /// <summary>A place on the screen, or up to half a screen beside it.</summary>
    public static bool Near(int x) => (uint)((short)x + 128 + ReachLeft) < (uint)(512 + ReachLeft + ReachRight);
    public static bool Shows(int x) => (uint)((short)x + ReachLeft) < (uint)(256 + ReachLeft + ReachRight);

    /// <summary>Where a sprite really is: the console's memory has only nine bits of it.</summary>
    /// <param name="offset">What was added to the centre of an object of several sprites: nine bits, others above.</param>
    public static void Sprite(OamEnt* sprite, int x, int offset = 0)
    {
        x += (offset << 23 >> 23) - offset;
        int i = (int)(sprite - oam_ent) & 0x7f;
        s_spriteX[i] = (short)x;
        s_spriteKnown[i] = true;
    }

    /// <summary>An enemy is drawn as tiles of the background.</summary>
    public static void EnemyOnBackground() => s_enemyOnBackground = true;

    internal static void ForgetSprites() => Array.Clear(s_spriteKnown);

    /// <summary>The sprites go to the picture chip.</summary>
    internal static void SendSprites()
    {
        s_spriteX.CopyTo(s_drawnX, 0);
        s_spriteKnown.CopyTo(s_drawnKnown, 0);
    }

    // ---- The picture ----

    private static bool Steady => game_state is 7 or 8 or 12 or 18 or 19 or 27 or 35 or 36 or 38 or 42;
    private static bool Door => game_state is 9 or 10 or 11;

    /// <summary>Before the picture: what of the room the sides show.</summary>
    internal static void Prepare(Ppu ppu)
    {
        int extra = s_width - 256;
        ppu.Width = s_width;
        if (extra == 0)
        {
            Left = Right = ReachLeft = ReachRight = Origin = 0;
            ppu.SetSides(0, 0, 0);
            ppu.SideWindow = null;
            return;
        }
        // The turning rooms of Ceres have no level: the 256 alone
        bool inRoom = (Steady || Door) && irq_enable_mode7 == 0 && room_width_in_blocks is > 0 and <= 256;
        if (!inRoom)
        {
            s_fade = 0;
            s_room = -1;
            Left = Right = ReachLeft = ReachRight = 0;
            Origin = extra / 2;
            ppu.HudLines = 0;
            ppu.SetSides(Origin, 0, 0);
            return;
        }

        bool entered = s_room != room_ptr;
        s_room = room_ptr;
        s_enemyOnBackground &= !entered;
        Place(extra, entered && !Door);
        // In a door the picture is of two rooms: only the 256, until the new one appears
        bool seen = Steady || door_transition_function == Rtl.Low(Fn.DoorTransition_FadeInScreenAndFinish);
        s_fade = entered && !Door ? 1 : Math.Clamp(s_fade + (seen ? 1 : -1) / 16f, 0, 1);

        Origin = Left = (int)MathF.Round(s_left);
        Right = extra - Left;
        ReachLeft = WidensGame ? Left : 0;
        ReachRight = WidensGame ? Right : 0;
        ppu.SetSides(Left, s_fade > 0 ? Left : 0, s_fade > 0 ? Right : 0);
        ppu.HudLines = 31;
        ppu.SpreadsHud = SpreadsHud;
        if (s_fade == 0)
            return;

        UpdateShown(entered);
        s_drawnX.CopyTo(ppu.SpriteX, 0);
        s_drawnKnown.CopyTo(ppu.SpriteXKnown, 0);
        FillSide(ppu.Sides[0], level_data, layer1_x_pos, layer1_y_pos, bg1_x_offset, bg1_y_offset, false);
        // The background is part of the level, or a picture that goes round, or a boss; the X-ray puts the room there, with what it hides
        if ((layer2_scroll_x & 1) == 0)
            FillSide(ppu.Sides[1], custom_background, layer2_x_pos, layer2_y_pos, bg2_x_scroll, bg2_y_scroll, true);
        ppu.Sides[1].Kind = time_is_frozen_flag != 0 && GameCode.CanXrayShowBlocks() || BossIsBackground ? SideKind.None : (layer2_scroll_x & 1) == 0 ? SideKind.Tiles : SideKind.Repeats;
        bool xray = time_is_frozen_flag != 0 && (fx_layer_blending_config_c & 0x7000) != 0;
        ppu.SideWindow = xray ? XrayBeam : null;
        if (xray && (fx_layer_blending_config_c & 0x4000) != 0)
            FillXray(ppu.Sides[1]);
        // A message takes the place of the rain, the water or the fog, in the 256 alone
        ppu.Sides[2].Kind = message_box_index != 0 ? SideKind.Ends : SideKind.Repeats;
        ppu.SideShade = ShadeLine;
    }

    // Kraid, Crocomire, Phantoon, Draygon and, once she stands, Mother Brain are a background: one 256 wide would be seen again
    // beside them. Kraid's is 512 wide, and has the half of him that the console's screen hides
    private static bool BossIsBackground => (boss_id is 3 or 6 or 7 or 8 || s_enemyOnBackground) && (reg_BG2SC & 1) == 0;

    /// <summary>The 256 in the view: as near to its middle as the room's ends let them be.</summary>
    private static void Place(int extra, bool atOnce)
    {
        int room = room_width_in_blocks * 16, camera = (short)layer1_x_pos;
        int view = room <= s_width ? (room - s_width) / 2 : Math.Clamp(camera - extra / 2, 0, room - s_width);
        int target = Math.Clamp(camera - view, 0, extra);
        // Through a door the 256 go from one side of the view to the other, in the time of the game's own scrolling
        float step = Door ? extra / 60f : 8;
        // (The clamp: the window was made narrower meanwhile)
        s_left = atOnce ? target : Math.Clamp(s_left + Math.Clamp(target - s_left, -step, step), 0, extra);
    }

    private static void UpdateShown(bool atOnce)
    {
        int count = Math.Min(room_width_in_scrolls * room_height_in_scrolls, s_shown.Length);
        for (int i = 0; i < count; i++)
        {
            float target = scrolls[i] != 0 ? 1 : 0;
            s_shown[i] = atOnce ? target : s_shown[i] + Math.Clamp(target - s_shown[i], -1 / 24f, 1 / 24f);
        }
    }

    private static float Shown(int column, int row)
    {
        if ((uint)column >= room_width_in_scrolls || (uint)row >= room_height_in_scrolls)
            return 0;
        int i = row * room_width_in_scrolls + column;
        return i < s_shown.Length ? s_shown[i] : 1;
    }

    /// <summary>How much of each column is seen on a line: 0 to 256.</summary>
    /// <param name="line">0 to 223.</param>
    /// <param name="shade">From the picture's left.</param>
    internal static void ShadeLine(int line, Span<ushort> shade)
    {
        int y = (short)layer1_y_pos + line, row = y >> 8, inRow = y & 0xff;
        int left = (short)layer1_x_pos - Origin;
        for (int i = 0; i < shade.Length; )
        {
            if (i >= Origin && i < Origin + 256)
            {
                shade.Slice(Origin, 256).Fill(256);
                i = Origin + 256;
                continue;
            }
            int x = left + i, column = x >> 8, end = Math.Min(i + 256 - (x & 0xff), i < Origin ? Origin : shade.Length);
            float own = Shown(column, row), before = Shown(column - 1, row), after = Shown(column + 1, row);
            float around = Math.Max(Near(Shown(column, row - 1), inRow), Near(Shown(column, row + 1), 255 - inRow));
            for (; i < end; i++, x++)
            {
                float seen = own;
                if (own < 1)
                {
                    int inColumn = x & 0xff;
                    seen = Math.Max(Math.Max(seen, around), Math.Max(Near(before, inColumn), Near(after, 255 - inColumn)));
                    seen = Math.Max(seen, Near(1, i < Origin ? Origin - 1 - i : i - Origin - 256));
                }
                shade[i] = (ushort)(seen * s_fade * 256);
            }
        }
        static float Near(float shown, int distance) => distance >= Blur ? 0 : shown * (1 - (distance + 1) / (float)(Blur + 1));
    }

    // ---- The X-ray ----

    /// <summary>
    /// The room with its hidden blocks, for left and right of the 256 (whose first and last blocks go on there): made by the game's own functions, for one screen after another. They
    /// work in the console's memory: all that they write there is put back.
    /// </summary>
    private static void FillXray(SideLayer side)
    {
        const int Low = 0x2000, Tiles = 2048;
        side.Kind = SideKind.Tiles;
        byte* low = stackalloc byte[Low];
        ushort* map = ram4000.xray_tilemaps, was = stackalloc ushort[Tiles];
        Buffer.MemoryCopy(Rtl.g_ram, low, Low, Low);
        Buffer.MemoryCopy(map, was, Tiles * 2, Tiles * 2);
        int camera = layer1_x_pos >> 4, top = layer1_y_pos >> 4, width = room_width_in_blocks, height = room_height_in_blocks;
        for (int screen = -(Left + 31 >> 4) & ~15; screen <= 16 + (Right + 15 >> 4); screen += 16)
        {
            int first = camera + screen;
            for (int row = 0; row < 16; row++)
                for (int column = 0; column < 16; column++)
                {
                    int at = Math.Clamp(top + row, 0, height - 1) * width + Math.Clamp(first + column, 0, width - 1);
                    int block = at < 0x3200 ? level_data[at] : 0, flip = (block & 0xC00) >> 10;
                    ushort* tiles = (ushort*)Rtl.Ptr(ref tile_table) + (block & 0x3FF) * 4;
                    for (int i = 0; i < 4; i++)
                        map[(row * 2 + (i >> 1)) * 32 + column * 2 + (i & 1)] = (ushort)(tiles[i ^ flip] ^ flip << 14);
                }
            for (int row = 0; row < 16 && top + row < height; row++)
            {
                // A block of several may begin before this screen
                if (first > 0 && first <= width)
                    GameCode.Xray_SetupStage4_Func2((ushort)(row * 128), (ushort)((top + row) * width + first));
                for (int column = Math.Max(0, -first); column < 16 && first + column < width; column++)
                    GameCode.Xray_SetupStage4_Func3((ushort)(16 - column), (ushort)(row * 128 + column * 4), (ushort)((top + row) * width + first + column));
            }
            layer1_x_pos = (ushort)(first << 4);
            GameCode.LoadXrayBlocks();
            for (int row = 0; row < 32; row++)
                for (int column = 0; column < 32; column++)
                    side.Map[row * 128 + (screen * 2 + column & 127)] = map[row * 32 + column];
            Buffer.MemoryCopy(low, Rtl.g_ram, Low, Low);
        }
        Buffer.MemoryCopy(was, map, Tiles * 2, Tiles * 2);
    }

    /// <summary>The visor that the beam comes from, in the room.</summary>
    internal static (int X, int Y) XrayFrom() => (samus_x_pos + (samus_pose_x_dir == 4 ? -3 : 3), samus_y_pos - (samus_movement_type == 5 ? 12 : 16));

    /// <summary>What the beam covers of a line, without the console's end at 0 and 255.</summary>
    private static (int First, int Last) XrayBeam(int line)
    {
        const int Far = 4096;
        if (demo_input_pre_instr == 0)
            return (0, -1);   // not begun
        bool left = samus_pose_x_dir == 4;
        var (x, y) = XrayFrom();
        (x, y) = (x - (short)layer1_x_pos, y - (short)layer1_y_pos);
        // As if to the right: 0 is up, 64 straight on, 128 down
        double middle = left ? 256 - xray_angle : xray_angle, from = middle - demo_input, to = middle + demo_input;
        int down = line - y + 1;
        double near, far;
        if (down == 0)
            (near, far) = from <= 64 && to >= 64 ? (0, Far) : (0, -1);
        else if (down < 0)
            (near, far) = from >= 64 ? (0, -1) : (-down * Tangent(from), to >= 64 ? Far : -down * Tangent(to));
        else
            (near, far) = to <= 64 ? (0, -1) : (down * Tangent(128 - to), from <= 64 ? Far : down * Tangent(128 - from));
        if (far < near)
            return (0, -1);
        return left ? (x - (int)Math.Min(far, Far), x - (int)near) : (x + (int)near, x + (int)Math.Min(far, Far));

        static double Tangent(double angle) => Math.Tan(angle * Math.PI / 128);
    }

    /// <summary>The tiles left and right of the 256, as the game would put them in the chip's tile map.</summary>
    /// <param name="x">What the layer shows at the left of the 256, in the room; <paramref name="offsetX"/>: from there to the chip's scroll.</param>
    /// <param name="repeats">Past the room's ends, its nearest screen again; else its last column.</param>
    private static void FillSide(SideLayer side, ushort* level, ushort x, ushort y, ushort offsetX, ushort offsetY, bool repeats)
    {
        side.Kind = SideKind.Tiles;
        int width = room_width_in_blocks, height = room_height_in_blocks;
        // A block more at each end: waves and earthquakes move the lines
        int first = (short)x - Left - 16 >> 4, last = (short)x + 256 + Right + 16 >> 4, top = (short)y - 8 >> 4;
        int skipFrom = ((short)x + 32 >> 4), skipTo = (short)x + 256 - 32 >> 4;
        int toX = offsetX >> 4, toY = offsetY >> 4;
        for (int column = first; column <= last; column++)
        {
            if (column == skipFrom)
                column = skipTo;   // the 256: the chip has them
            int from = column;
            if (repeats && width >= 16)
            {
                while (from < 0) from += 16;
                while (from >= width) from -= 16;
            }
            from = Math.Clamp(from, 0, width - 1);
            for (int row = top; row < top + 16; row++)
            {
                int at = Math.Clamp(row, 0, height - 1) * width + from;
                int block = at < 0x3200 ? level[at] : 0, flip = (block & 0xC00) >> 10;
                ushort* tiles = (ushort*)Rtl.Ptr(ref tile_table) + (block & 0x3FF) * 4;
                int mapColumn = (column + toX) * 2 & 127, mapRow = (row + toY) * 2 & 31;
                for (int i = 0; i < 4; i++)
                    side.Map[(mapRow + (i >> 1)) * 128 + mapColumn + (i & 1)] = (ushort)(tiles[i ^ flip] ^ flip << 14);
            }
        }
    }
}
