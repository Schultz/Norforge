using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

// The texts written on the background, letter by letter: objects as the sprites are, with their programs in bank 8C
public static unsafe partial class Cinematic
{
    private const ushort Empty = 0x2F;   // the tile without a drawing
    private const ushort Space = 0xD67D;

    /// <summary>The text's tilemap, 32 tiles wide.</summary>
    private static ushort* TextMap => (ushort*)(g_ram + 0x3000);

    private static void EnableTextObjects() => cinematic_enable_objs |= 0x8000;  // 0x8B95A2
    private static void EnableTextUpdates() => cinematic_enable_bg_tilemap |= 0x8000;  // 0x8B95B8
    private static void DisableTextUpdates() => cinematic_enable_bg_tilemap &= 0x7fff;  // 0x8B95C3

    private static void ClearTextObjects(ushort tile)  // 0x8B95CE
    {
        new Span<ushort>(TextMap, 1024).Fill(tile);
        new Span<ushort>(cinematicbg_arr1, 4).Clear();
        new Span<ushort>(cinematicbg_instr_ptr, 4).Clear();
        cinematicbg_var1 = 0;
    }

    /// <summary>The lines of text, without those above and below.</summary>
    private static void ClearText() => new Span<ushort>(TextMap + 128, 640).Fill(Empty);  // 0x8BA856

    /// <param name="vram">Where the tilemap goes in video memory.</param>
    private static void SpawnTextObject(ushort definition, ushort vram)  // 0x8B95F0
    {
        cinematicbg_var3 = vram;
        for (int i = 3; i >= 0; i--)
        {
            if (cinematicbg_instr_ptr[i] != 0)
                continue;
            cinematicbg_preinstr[i] = RomWord(0x8B, definition + 2);
            cinematicbg_instr_ptr[i] = RomWord(0x8B, definition + 4);
            cinematicbg_instr_timer[i] = 1;
            cinematicbg_arr1[i] = 0;
            cinematicbg_arr6[i] = 0;
            return;
        }
    }

    private static void HandleTextObjects()  // 0x8B962F
    {
        if (!Sign16(cinematic_enable_objs))
            return;
        for (int i = 6; i >= 0; i -= 2)
        {
            cinematicbg_var2 = (ushort)i;
            if (cinematicbg_instr_ptr[i >> 1] != 0)
                RunTextObject(i >> 1);
        }
        if (reg_BGMODE == 7)
            return;
        if (Sign16(cinematic_enable_bg_tilemap))
            Nmi.QueueCopyToVram(0x7e3000, cinematicbg_var3, 0x780);  // 0x8B87A0
        Nmi.QueueCopyToVram(0x7e3b40, 0x49A0, 0x80);   // Samus's eyes  // 0x8B87D3
    }

    private static void RunTextObject(int i)  // 0x8B9659
    {
        if (cinematicbg_preinstr[i] == Low(Fn.CinematicBgPreInstr_SamusBlink))
            BlinkAtEnd(i);
        if (cinematicbg_instr_timer[i]-- != 1)
            return;
        ushort at = cinematicbg_instr_ptr[i], word;
        while (Sign16(word = RomWord(0x8C, at)))
        {
            at = CallTextInstr(0x8B0000u | word, i, (ushort)(at + 2));
            if (at == 0)
                return;
        }
        cinematicbg_instr_timer[i] = word;
        cinematicbg_arr1[i] = RomWord(0x8C, at + 4);
        Draw(i, cinematicbg_arr1[i], RomPtr(0x8C, (ushort)(at + 2)));
        cinematicbg_instr_ptr[i] = (ushort)(at + 6);
    }

    /// <param name="drawing">What draws it, its width and height, its tiles.</param>
    /// <param name="place">Column and line.</param>
    private static void Draw(int i, ushort drawing, byte* place)  // 0x8B8839
    {
        switch (0x8B0000u | RomWord(0x8C, drawing))
        {
            case Fn.ProcessCinematicBgObject_Nothing: return;
            case Fn.ProcessCinematicBgObject_DrawChar: DrawLetter(i, drawing, place); return;
            case Fn.ProcessCinematicBgObject_DrawToTextTilemap: DrawTiles(TextMap, drawing, place); return;
            case Fn.ProcessCinematicBgObject_DrawToBgTilemap: DrawTiles((ushort*)(g_ram + 0x3800), drawing, place); return;
            case var other: NotPorted(other); return;
        }
    }

    private static void DrawLetter(int i, ushort drawing, byte* place)  // 0x8B884D
    {
        cinematicbg_var1 = (ushort)(cinematicbg_var1 == 0 ? 1 : 0);
        SpawnGlow(drawing, place);
        // The cursor goes to the next letter, or to the start of the next line
        byte* now = RomPtr(0x8C, cinematicbg_instr_ptr[i]);
        bool last = Sign16(Word(now + 6));
        SpriteX[Cursor] = (ushort)(last ? 8 : now[8] * 8);
        SpriteY[Cursor] = (ushort)((last ? now[3] + 2 : now[9]) * 8 - 8);
        if (Word(now + 4) != Space && cinematicbg_var1 != 0)   // a click every other letter
            Sound.QueueSfx3_Max6(0xD);
        DrawTiles(TextMap, drawing, place);
    }

    private static void DrawTiles(ushort* map, ushort drawing, byte* place)  // 0x8B88B7, 0x8B88FD
    {
        byte* p = RomPtr(0x8C, drawing);
        int width = p[2], height = p[3];
        p += 4;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++, p += 2)
                map[place[0] + x + (place[1] + y) * 32] = Word(p);
    }

    /// <summary>One instruction of a text's program. Returns where the program goes on; 0: no more this frame.</summary>
    private static ushort CallTextInstr(uint ea, int i, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicBgInstr_Delete:
                cinematicbg_arr1[i] = 0;
                cinematicbg_instr_ptr[i] = 0;
                return 0;
            case Fn.CinematicBgInstr_Goto: return RomWord(0x8C, j);
            case Fn.CinematicCommonInstr_Func69: return SkipIfEnglish(j);
            case Fn.CinematicCommonInstr_Func70: FadeOut(Fn.CinematicFunction_Intro_Func72); return j;
            case Fn.CinematicBgInstr_SetSomeStuffForSpriteObject_14: BlinkCursor(); return j;
            // Each page: the Japanese text at its start, the wait for a button at its end
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page1: StartPage(0xD401); return j;
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page2: StartPage(0xD407); return j;
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page3: StartPage(0xD413); return j;
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page4: StartPage(0xD41F); return j;
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page5: StartPage(0xD42B); return j;
            case Fn.CinematicBgInstr_Func16: StartPage(0xD437); return j;
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page1: EndFirstPage(); return j;
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page2: EndPage(Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid, 0xD40D); return j;
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page3: EndPage(Fn.CinematicFunction_Intro_Func11, 0xD419); return j;
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page4: EndPage(Fn.CinematicFunction_Intro_Func12, 0xD425); return j;
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page5: EndPage(Fn.CinematicFunction_Intro_Func15, 0xD431); return j;
            case Fn.CinematicBgInstr_Func17: FadeOut(Fn.CinematicFunction_Intro_Func34); return j;
            default: NotPorted(ea); return j;
        }

        static void FadeOut(uint function)  // 0x8BB240, 0x8BC0A2
        {
            SetFunction(function);
            screen_fade_delay = 1;
            screen_fade_counter = 1;
        }
    }

    /// <summary>Over an instruction of 6 bytes, for the Japanese text.</summary>
    private static ushort SkipIfEnglish(ushort j) => (ushort)(japanese_text_flag != 0 ? j : j + 6);  // 0x8BC096

    // ---- Each letter is white, then goes through three colors to its own: eight at once ----

    private static ushort* GlowDrawing => (ushort*)(g_ram + 0x19F7);
    private static ushort* GlowTimer => (ushort*)(g_ram + 0x1A07);
    private static ushort* GlowX => (ushort*)(g_ram + 0x1A17);
    private static ushort* GlowY => (ushort*)(g_ram + 0x1A27);
    /// <summary>As in the tilemap: 0x400 for each palette.</summary>
    private static ushort* GlowPalette => (ushort*)(g_ram + 0x1A37);

    private static void SpawnGlow(ushort drawing, byte* place)  // 0x8B97F7
    {
        for (int i = 7; i >= 0; i--)
        {
            if (GlowDrawing[i] != 0)
                continue;
            GlowDrawing[i] = drawing;
            GlowTimer[i] = 1;
            GlowX[i] = place[0];
            GlowY[i] = place[1];
            GlowPalette[i] = 0;
            return;
        }
    }

    private static void HandleGlows()  // 0x8B9828
    {
        for (int i = 7; i >= 0; i--)
        {
            cinematic_var19 = (ushort)(i * 2);
            if (GlowDrawing[i] == 0 || GlowTimer[i]-- != 1)
                continue;
            byte* size = RomPtr(0x8C, GlowDrawing[i]) + 2;
            ushort* map = TextMap + (byte)GlowX[i] + (byte)GlowY[i] * 32;
            for (int y = 0; y < size[1]; y++, map += 32)
                for (int x = 0; x < size[0]; x++)
                    map[x] = (ushort)(map[x] & 0xE3FF | GlowPalette[i]);
            if (GlowPalette[i] == 0xC00)
                GlowDrawing[i] = 0;
            else
            {
                GlowPalette[i] += 0x400;
                GlowTimer[i] = 5;
            }
        }
    }

    // ---- The Japanese text: drawings of 8 by 16 points, copied to where the tilemap shows them ----

    private static byte* JapaneseTiles => g_ram + 0x4000;

    private static void ClearJapaneseText()  // 0x8BA86A
    {
        for (int i = 0; i < 0x600; i += 16)
            new Span<byte>(g_ram + 0x18290, 16).CopyTo(new Span<byte>(JapaneseTiles + i, 16));
    }

    private static void QueueJapaneseText() => Nmi.QueueCopyToVram(0x7e4000, 0x4180, 0x600);  // 0x8B8DE6

    /// <param name="line">In bank 8B: where it goes, how many, and for each its upper and lower half.</param>
    private static void DrawJapaneseText(ushort line)  // 0x8B8D23
    {
        ushort* p = (ushort*)RomPtr(0x8B, line);
        byte* to = JapaneseTiles + p[0];
        for (int n = p[1]; n > 0; n--, p += 2, to += 16)
        {
            new Span<byte>(g_ram + 0x1a000 + p[2], 16).CopyTo(new Span<byte>(to, 16));
            new Span<byte>(g_ram + 0x1a000 + p[3], 16).CopyTo(new Span<byte>(to + 0x300, 16));
        }
    }

    private static void ShowJapaneseText(params ReadOnlySpan<ushort> lines)
    {
        DisableTextUpdates();
        ClearJapaneseText();
        foreach (ushort line in lines)
            DrawJapaneseText(line);
        QueueJapaneseText();
    }

    // A patch's own function does nothing here
    private static void NotPorted(uint ea)
    {
        if (Assets?.Patch == null)
            throw new InvalidOperationException($"{ea:X6} is not of the title or the intro: not ported yet");
    }
}
