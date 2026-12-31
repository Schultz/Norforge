using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>
/// The title: the laboratory seen from four sides, then the Metroid in its tank and the game's name (bank 8B).
/// </summary>
/// <remarks>
/// The scene is a mode 7 picture; its texts and the name are sprites. Each sprite object, and the Metroid, has a small
/// program in the ROM, whose instructions are the addresses of functions: those here. cinematic_function is what the
/// scene does now, also as an address.
/// </remarks>
public static unsafe partial class Cinematic
{
    // Sprite objects: the texts, one after the other; the name; the copyright; both again when the title is skipped
    private const ushort Text1 = 0xA0EF, Text2 = 0xA0F5, Text3 = 0xA0FB, Text4 = 0xA101;
    private const ushort GameName = 0xA107, Copyright = 0xA113, GameNameAtOnce = 0xA119, CopyrightAtOnce = 0xA125;
    private const ushort BabyMetroid = 0xA355;
    private const ushort GlowGameName = 0xE194, GlowCopyright = 0xE19C, GlowLab1 = 0xE1A0, GlowLab2 = 0xE1A4;

    private static void SetFunction(uint function) => cinematic_function = (ushort)function;

    public static void GameState_1_OpeningCinematic()  // 0x8B9A22
    {
        CallCinematicFunction(0x8B0000u | cinematic_function);
        HandleSprites();
        HandleMode7Objects();
        PaletteFx.Handle();
        DrawSprites();
        MaybeSkip();
        HandleSkipping();
        // Mode 7's scale and place
        reg_M7A = cinematic_var6;
        reg_M7D = cinematic_var6;
        reg_M7B = 0;
        reg_M7C = 0;
        reg_BG1HOFS = cinematic_var8;
        reg_BG1VOFS = cinematic_var10;
    }

    private static void CallCinematicFunction(uint ea)
    {
        switch (ea)
        {
            case Fn.CinematicFunctionNone or Fn.nullsub_117: return;
            case Fn.CinematicFunctionOpening: Opening(); return;
            case Fn.CinematicFunc_Func2: PanLab(Text2, left: true, end: x => Sign16(x + 7)); return;
            case Fn.CinematicFunc_Func4: PanLab(Text3, left: true, end: x => Sign16(x + 176)); return;
            case Fn.CinematicFunc_Func5: PanLab(Text4, left: false, end: y => !Sign16(y - 163)); return;
            case Fn.CinematicFunc_Func7: ZoomOut(); return;
            case Fn.CinematicFunc_Func1: WaitForButton(); return;
            case Fn.CinematicFunc_Func9: FadeToNextState(40); return;   // a demo
            case Fn.CinematicFunc_Func10: FadeToNextState(4); return;   // the saves
            default: CallIntroFunction(ea); return;
        }
    }

    // ---- What the scene does ----

    private static void Opening()  // 0x8B9B68
    {
        LoadGraphics();
        Sound.QueueMusic_Delayed8(0xFF03);
        SetFunction(Fn.CinematicFunctionNone);
        SpawnSprite(Text1, Low(Fn.CinematicFunctionNone));
        Sound.QueueMusic_Delayed8(5);
    }

    /// <summary>Moves over the laboratory; at the end, black and the next text.</summary>
    private static void PanLab(ushort nextText, bool left, Func<int, bool> end)  // 0x8B9D17, 0x8B9D90, 0x8B9E12
    {
        if (left)
            AddToHiLo(ref cinematic_var8, ref cinematic_var7, g_word_7E199B, g_word_7E1999);
        else
            AddToHiLo(ref cinematic_var10, ref cinematic_var9, g_word_7E199F, g_word_7E199D);
        if (end(left ? cinematic_var8 : cinematic_var10))
        {
            reg_TM = 0x10;
            SetFunction(Fn.CinematicFunctionNone);
            SpawnSprite(nextText, Low(Fn.CinematicFunctionNone));
            SetBackdropBlack();
        }
        MaybeSkip();
    }

    /// <summary>Away from the Metroid, until all of the room is seen.</summary>
    private static void ZoomOut()  // 0x8B9E8B
    {
        if ((nmi_frame_counter_word & 1) != 0)
            return;
        if (Sign16(cinematic_var6 - 256))
        {
            ++cinematic_var6;
            return;
        }
        cinematic_var6 = 256;
        SetFunction(Fn.nullsub_117);
        SpawnSprite(GameName, Low(Fn.nullsub_117));
    }

    /// <summary>The whole title: 15 seconds, or a button.</summary>
    private static void WaitForButton()  // 0x8B9F29
    {
        bool demos = !SharedCode.Has(HackRule.NoDemos);
        if (demos)
            --demo_timer;
        if (demos && (demo_timer == 0 || Sign16(demo_timer)))
            SetFunction(Fn.CinematicFunc_Func9);
        else if (Joypad.Pressed(Button.B | Button.Start | Button.A))
            SetFunction(Fn.CinematicFunc_Func10);
        else
            return;
        screen_fade_delay = 2;
        screen_fade_counter = 2;
    }

    private static void FadeToNextState(ushort state)  // 0x8B9F52, 0x8B9FAE
    {
        if (!AdvanceSlowScreenFadeOut())
            return;
        Nmi.EnableNMI();
        reg_BGMODE = 1;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        reg_BG2HOFS = 0;
        reg_BG3HOFS = 0;
        reg_BG2VOFS = 0;
        reg_BG3VOFS = 0;
        SetFunction(Fn.CinematicFunctionOpening);
        PaletteFx.Disable();
        PaletteFx.ClearObjects();
        ClearVariables();
        Clear(Addr16(hdma_table_1), 512);
        game_state = state;
        if (state == 40)
            demo_scene = 0;
        else
            game_options_screen_index = 0;
    }

    // ---- A button during the scene: fade out, and in again on the whole title ----

    private static void MaybeSkip()  // 0x8B9A48
    {
        // Not from the whole title on: the functions from there have the higher addresses
        if (Sign16(cinematic_function + 0x60D8) && Joypad.Pressed(Button.B | Button.Start | Button.A) && cinematic_var18 == 0)
        {
            cinematic_var18 = 1;
            screen_fade_delay = 0;
            screen_fade_counter = 2;
        }
    }

    private static void HandleSkipping()
    {
        switch (cinematic_var18)
        {
            case 1:  // 0x8B9A83
                if (AdvanceFastScreenFadeOut())
                {
                    cinematic_var18 = 2;
                    SetFunction(Fn.nullsub_117);
                    Sound.QueueMusic_Delayed8(6);
                }
                break;
            case 2: ShowWholeTitle(); break;
            case 3:  // 0x8B9B53
                if (AdvanceFastScreenFadeIn())
                {
                    cinematic_var18 = 0;
                    demo_timer = 900;
                    SetFunction(Fn.CinematicFunc_Func1);
                }
                break;
        }
    }

    private static void ShowWholeTitle()  // 0x8B9A9C
    {
        ClearSprites();
        SpawnSprite(GameNameAtOnce, 0);
        SpawnSprite(CopyrightAtOnce, 0);
        screen_fade_delay = 0;
        screen_fade_counter = 2;
        PlacePicture(256, 0, 0, 0, 0);
        cinematic_var18 = 3;
        new Span<ushort>(RomPtr(Startup.TitlePalette) + 256, 128).CopyTo(new Span<ushort>(palette_buffer + 128, 128));
        palette_buffer[201] = 0x7FFF;
        palette_buffer[202] = 0x7D80;
        PaletteFx.ClearObjects();
        PaletteFx.Spawn(GlowLab1);
        PaletteFx.Spawn(GlowLab2);
        SetBackdropBlack();
        reg_TM = 0x11;
        Hdma.SpawnTitleScreenGradientObjs();
    }

    // ---- Setting up ----

    private static void LoadGraphics()  // 0x8B9B87
    {
        SetupPpu();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        new Span<ushort>(RomPtr(Startup.TitlePalette), 256).CopyTo(new Span<ushort>(palette_buffer, 256));
        Decompress.ToMem(0x94E000, g_ram + 0x10000);   // the laboratory's tiles
        Decompress.ToMem(0x96FC04, g_ram + 0x14000);   // its tilemap
        Decompress.ToMem(0x9580D8, g_ram + 0x15000);   // the sprites
        Decompress.ToMem(0x95A5E1, g_ram + 0x19000);   // the Metroid
        CopyMode7Picture(emptyTile: 0xFF, tilemapSize: 0x1000, centreX: 0x80, centreY: 0x80);
        Nmi.EnableNMI();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        Hdma.EnableHdmaObjects();
        PaletteFx.Enable();
        fx_layer_blending_config_a = 0;
        PaletteFx.Spawn(GlowLab1);
        PaletteFx.Spawn(GlowLab2);
        SpawnMode7Object(BabyMetroid, 0);
    }

    private static void SetupPpu()  // 0x8B8000
    {
        SetPpuRegisters(mode: 7, mode7: 0x80, bg1: 0, bg2: 0, bg3: 0, bg3Tiles: 0, layers: 0x10);
        WriteReg(SETINI, ref reg_SETINI, 0);
        Clear(0x3000, 0x7FE);
        oam_next_ptr = 0;
        menu_option_index = 0;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        pausemenu_start_lr_pressed_highlight_timer = 0;
        pausemenu_lr_animation_timer = 0;
        pausemenu_item_selector_animation_timer = 0;
        pausemenu_reserve_tank_animation_timer = 0;
        UNUSED_word_7E0731 = 0;
        UNUSED_word_7E073D = 0;
        pausemenu_lr_animation_frame = 0;
        pausemenu_item_selector_animation_frame = 0;
        pausemenu_reserve_tank_animation_frame = 0;
        UNUSED_word_7E0745 = 0;
        pausemenu_shoulder_button_highlight = 0;
        pausemenu_button_label_mode = 0;
        pausemenu_equipment_category_item = 0;
        pausemenu_reserve_tank_delay_ctr = 0;
        UNUSED_word_7E0759 = 0;
        samus_reserve_health = 0;
        samus_reserve_missiles = 0;
        cinematic_var5 = 0;
        PlacePicture(256, 0, 0, 0, 0);
    }

    /// <summary>From where they were decompressed to video memory: the picture's tiles and tilemap, the sprites.</summary>
    private static void CopyMode7Picture(byte emptyTile, ushort tilemapSize, ushort centreX, ushort centreY)
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        Nmi.SetupDmaTransfer(1, 0, 0x19, 0x7f0000, 0x4000);
        WriteReg(MDMAEN, 2);
        WriteReg(VMAIN, 0);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        for (int i = 0; i < 0x4000; i++)
            WriteReg(VMDATAL, emptyTile);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0);
        Nmi.SetupDmaTransfer(1, 0, 0x18, 0x7f4000, tilemapSize);
        WriteReg(MDMAEN, 2);
        Nmi.CopyToVram(0x7f5000, 0x6000, 0x4000);   // the sprites
        WriteRegWord(M7A, reg_M7A = 0x100);
        WriteRegWord(M7B, reg_M7B = 0);
        WriteRegWord(M7C, reg_M7C = 0);
        WriteRegWord(M7D, reg_M7D = 0x100);
        WriteRegWord(M7X, reg_M7X = centreX);
        WriteRegWord(M7Y, reg_M7Y = centreY);
    }

    /// <summary>The picture off, and all the registers set.</summary>
    private static void SetPpuRegisters(byte mode, byte mode7, byte bg1, byte bg2, byte bg3, byte bg3Tiles, byte layers)
    {
        WriteReg(INIDISP, ref reg_INIDISP, 0x80);
        WriteReg(OBSEL, ref reg_OBSEL, 3);
        WriteReg(BGMODE, ref reg_BGMODE, mode);
        WriteReg(M7SEL, ref reg_M7SEL, mode7);
        WriteReg(BG1SC, ref reg_BG1SC, bg1);
        WriteReg(BG2SC, ref reg_BG2SC, bg2);
        WriteReg(BG3SC, ref reg_BG3SC, bg3);
        WriteReg(BG4SC, ref reg_BG4SC, 0);
        WriteReg(BG12NBA, ref reg_BG12NBA, 0);
        WriteReg(BG34NBA, ref reg_BG34NBA, bg3Tiles);
        WriteReg(TM, ref reg_TM, layers);
        WriteReg(TS, ref reg_TS, 0);
        WriteReg(TMW, ref reg_TMW, 0);
        WriteReg(VMAIN, 0);
        WriteReg(CGWSEL, ref next_gameplay_CGWSEL, 0);
        WriteReg(CGADSUB, ref next_gameplay_CGADSUB, 0);
        WriteReg(COLDATA, 0xE0);
    }

    private static void ClearVariables() => Clear(0x198D, 658);   // from cinematic_var5 on

    /// <param name="scale">256: as drawn; less: nearer.</param>
    /// <param name="speedX">In 1/65536 of a point a frame.</param>
    private static void PlacePicture(ushort scale, int x, int y, int speedX, int speedY)
    {
        cinematic_var6 = scale;
        cinematic_var8 = (ushort)x;
        cinematic_var7 = 0;
        cinematic_var10 = (ushort)y;
        cinematic_var9 = 0;
        g_word_7E199B = (ushort)(speedX >> 16);
        g_word_7E1999 = (ushort)speedX;
        g_word_7E199F = (ushort)(speedY >> 16);
        g_word_7E199D = (ushort)speedY;
    }

    private static void SetBackdropSomeColor() => SetBackdrop(0x81, 0x38, 0x58);  // 0x8B866B
    private static void SetBackdropBlack() => SetBackdrop(0, 0x20, 0x40);  // 0x8B8682
    private static void SetBackdrop(byte math, byte red, byte green)
    {
        reg_CGWSEL = 0;
        reg_CGADSUB = math;
        reg_COLDATA[0] = red;
        reg_COLDATA[1] = green;
        reg_COLDATA[2] = 0x80;
    }

    // ---- Fades: true when done ----

    public static bool AdvanceFastScreenFadeOut()  // 0x8B90B8
    {
        int light = reg_INIDISP & 0xF;
        if (light == 0)
            return true;
        if ((sbyte)(light - screen_fade_counter) > 0)
        {
            reg_INIDISP = (byte)(light - screen_fade_counter);
            return false;
        }
        reg_INIDISP = 0x80;
        return true;
    }

    public static bool AdvanceSlowScreenFadeOut()  // 0x8B90D5
    {
        ref byte delay = ref Lo(ref screen_fade_delay);
        delay--;
        if (delay != 0 && !Sign8(delay))
            return false;
        int light = reg_INIDISP & 0xF;
        if (light == 0)
            return true;
        if (light != 1)
        {
            reg_INIDISP = (byte)(light - 1);
            delay = (byte)screen_fade_counter;
            return false;
        }
        reg_INIDISP = 0x80;
        delay = 0;
        Lo(ref screen_fade_counter) = 0;
        return true;
    }

    public static bool AdvanceFastScreenFadeIn()  // 0x8B9100
    {
        int light = screen_fade_counter + reg_INIDISP & 0x1F;
        bool done = !Sign8(light - 15);
        reg_INIDISP = (byte)(done ? 15 : light);
        return done;
    }

    public static bool AdvanceSlowScreenFadeIn()  // 0x8B911B
    {
        ref byte delay = ref Lo(ref screen_fade_delay);
        delay--;
        if (delay != 0 && !Sign8(delay))
            return false;
        int light = reg_INIDISP + 1 & 0x1F;
        if (Sign8(light - 15))
        {
            reg_INIDISP = (byte)light;
            delay = (byte)screen_fade_counter;
            return false;
        }
        reg_INIDISP = 15;
        delay = 0;
        Lo(ref screen_fade_counter) = 0;
        return true;
    }

    // ---- Sprite objects: sixteen, each with a program ----

    private static ushort* SpriteX => cinematicbg_arr7;
    private static ushort* SpriteY => cinematicbg_arr8;
    private static ushort* SpritePalette => cinematicbg_arr9;
    /// <summary>In 1/65536 of a point.</summary>
    private static ushort* SpriteSubX => cinematicspr_arr6;
    private static ushort* SpriteSubY => cinematicspr_arr7;

    private static void ClearSprites()  // 0x8B93DA
    {
        new Span<ushort>(cinematicspr_instr_ptr, 16).Clear();
        new Span<ushort>(cinematicspr_whattodraw, 16).Clear();
    }

    private static void SpawnSprite(ushort definition, ushort parameter)  // 0x8B938A
    {
        cinematic_spawn_param = parameter;
        for (int i = 15; i >= 0; i--)
        {
            if (cinematicspr_instr_ptr[i] != 0)
                continue;
            StartSprite(i, definition);
            return;
        }
    }

    /// <summary>In place of the object that is there.</summary>
    private static void SpawnSpriteAt(int i, ushort definition)  // 0x8B93A2
    {
        cinematic_spawn_param = 0;
        StartSprite(i, definition);
    }

    private static void StartSprite(int i, ushort definition)  // 0x8B93AC
    {
        cinematicspr_preinstr_func[i] = RomWord(0x8B, definition + 2);
        cinematicspr_instr_ptr[i] = RomWord(0x8B, definition + 4);
        cinematicspr_instr_timer[i] = 1;
        cinematicspr_whattodraw[i] = 0;
        cinematicspr_goto_timer[i] = 0;
        SpriteSubX[i] = 0;
        SpriteSubY[i] = 0;
        SetupSprite(0x8B0000u | RomWord(0x8B, definition), i);
    }

    private static void PlaceSprite(int i, int x, int y, ushort palette)
    {
        SpriteX[i] = (ushort)x;
        SpriteY[i] = (ushort)y;
        SpritePalette[i] = palette;
    }

    private static void SetupSprite(uint ea, int i)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicSpriteInit_0 or Fn.CinematicSpriteInit_1 or Fn.CinematicSpriteInit_2 or Fn.CinematicSpriteInit_3:
                Place(129, 112, 0x200);
                return;
            case Fn.CinematicSpriteInit_4:
                Place(128, 48, 0x400);
                PaletteFx.Spawn(GlowGameName);
                return;
            case Fn.CinematicSpriteInit_6:
                Place(128, 196, 0x800);
                PaletteFx.Spawn(GlowCopyright);
                return;
            case Fn.CinematicSpriteInit_7: Place(128, 48, 0x400); return;
            case Fn.CinematicSpriteInit_9: Place(128, 196, 0x800); return;
            default: SetupIntroSprite(ea, i); return;
        }

        void Place(int x, int y, ushort palette) => PlaceSprite(i, x, y, palette);
    }

    private static void HandleSprites()  // 0x8B93EF
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            cinematic_obj_index = (ushort)i;
            if (cinematicspr_instr_ptr[i >> 1] != 0)
            {
                RunSprite((ushort)i);
                i = cinematic_obj_index;
            }
        }
    }

    private static void RunSprite(ushort k)  // 0x8B9409
    {
        switch (0x8B0000u | cinematicspr_preinstr_func[k >> 1])
        {
            case Fn.CinematicSprPreInstr_nullsub_300 or Fn.CinematicFunction_nullsub_116 or Fn.CinematicFunction_nullsub_298 or Fn.nullsub_122: break;
            case Fn.sub_8B9CCF:   // the first text: the light on, once
                reg_INIDISP = 15;
                cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_nullsub_116);
                break;
            case var other: CallIntroSpritePreInstr(other, k >> 1); break;
        }
        k = cinematic_obj_index;
        int i = k >> 1;
        if (cinematicspr_instr_timer[i]-- != 1)
            return;
        ushort at = cinematicspr_instr_ptr[i], word;
        while (Sign16(word = RomWord(0x8B, at)))
        {
            at = CallSpriteInstr(0x8B0000u | word, k, (ushort)(at + 2));
            if (at == 0)
                return;
        }
        cinematicspr_instr_timer[i] = word;
        cinematicspr_whattodraw[i] = RomWord(0x8B, at + 2);
        cinematicspr_instr_ptr[i] = (ushort)(at + 4);
    }

    /// <summary>One instruction of a sprite's program. Returns where the program goes on; 0: no more this frame.</summary>
    private static ushort CallSpriteInstr(uint ea, ushort k, ushort j)
    {
        int i = k >> 1;
        switch (ea)
        {
            case Fn.CinematicSprInstr_Delete:
                cinematicspr_whattodraw[i] = 0;
                cinematicspr_instr_ptr[i] = 0;
                return 0;
            case Fn.CinematicSprInstr_Sleep:
                cinematicspr_instr_ptr[i] = (ushort)(j - 2);
                return 0;
            case Fn.CinematicSprInstr_SetPreInstr:
                cinematicspr_preinstr_func[i] = RomWord(0x8B, j);
                return (ushort)(j + 2);
            case Fn.CinematicSprInstr_ClearPreInstr:
                cinematicspr_preinstr_func[i] = Low(Fn.CinematicFunction_nullsub_298);
                return j;
            case Fn.CinematicSprInstr_Goto: return RomWord(0x8B, j);
            case Fn.CinematicSprInstr_DecTimerGoto: return cinematicspr_goto_timer[i]-- == 1 ? (ushort)(j + 2) : RomWord(0x8B, j);
            case Fn.CinematicSprInstr_SetTimer:
                cinematicspr_goto_timer[i] = RomWord(0x8B, j);
                return (ushort)(j + 2);
            // At the end of each text, what is shown of the laboratory
            case Fn.CinematicSprInstr_9CE1:
                ShowLab(Fn.CinematicFunc_Func2);
                PlaceMovingX(72, 315, 225);
                SetBackdropSomeColor();
                return j;
            case Fn.CinematicSprInstr_9D5D:
                ShowLab(Fn.CinematicFunc_Func4);
                PlaceMovingX(96, 44, -155);
                return j;
            case Fn.CinematicSprInstr_9DD6:
                ShowLab(Fn.CinematicFunc_Func5);
                PlacePicture(96, -177, -160, 0, 0x18000);
                SetBackdropSomeColor();
                return j;
            case Fn.CinematicSprInstr_Func8:
                ShowLab(Fn.CinematicFunc_Func7);
                PlacePicture(67, 0, 0, 0, 0);
                Hdma.SpawnTitleScreenGradientObjs();
                return j;
            case Fn.CinematicSprInstr_Func9:
                SpawnSprite(Copyright, Low(Fn.CinematicSprInstr_Func9));
                return j;
            case Fn.CinematicSprInstr_9F19:
                demo_timer = 900;
                SetFunction(Fn.CinematicFunc_Func1);
                return j;
            default: return CallIntroSpriteInstr(ea, i, j);
        }

        static void ShowLab(uint function)
        {
            reg_TM = 0x11;
            SetFunction(function);
        }

        // 1.5 points a frame to the left; the speed downwards is left as it was
        static void PlaceMovingX(ushort scale, int x, int y) =>
            PlacePicture(scale, x, y, -0x18000, g_word_7E199F << 16 | g_word_7E199D);
    }

    private static void DrawSprites()  // 0x8B9746
    {
        for (int i = 15; i >= 0; i--)
        {
            ushort map = cinematicspr_whattodraw[i];
            if (map == 0)
                continue;
            ushort x = (ushort)(SpriteX[i] - layer1_x_pos);
            ushort y = (ushort)(SpriteY[i] - layer1_y_pos);
            if ((ushort)(y + 128) >= 0x1FF)
                continue;
            if ((y & 0xFF00) != 0)
                Sprites.DrawSpritemapOffScreen(map, x, y, SpritePalette[i]);
            else
                Sprites.DrawSpritemap(0x8C, map, x, y, SpritePalette[i]);
        }
    }

    // ---- Mode 7 objects: two, parts of the mode 7 picture that move; and the intro's Japanese pages ----

    private static void SpawnMode7Object(ushort definition, ushort parameter)  // 0x8B94E4
    {
        mode7_spawn_param = parameter;
        for (int i = 1; i >= 0; i--)
        {
            if (mode7_obj_instr_ptr[i] != 0)
                continue;
            mode7_obj_preinstr_func[i] = RomWord(0x8B, definition + 2);
            mode7_obj_instr_ptr[i] = RomWord(0x8B, definition + 4);
            mode7_obj_instr_timer[i] = 1;
            mode7_obj_goto_timer[i] = 0;
            return;
        }
    }

    private static void HandleMode7Objects()  // 0x8B951D
    {
        for (int i = 2; i >= 0; i -= 2)
        {
            mode7_cur_index = (ushort)i;
            if (mode7_obj_instr_ptr[i >> 1] != 0)
            {
                RunMode7Object((ushort)i);
                i = mode7_cur_index;
            }
        }
    }

    private static void RunMode7Object(ushort k)  // 0x8B9537
    {
        uint pre = 0x8B0000u | mode7_obj_preinstr_func[k >> 1];
        if (pre != Fn.CinematicFunction_nullsub_116)
            CallPagePreInstr(pre, k >> 1);
        k = mode7_cur_index;
        int i = k >> 1;
        if (mode7_obj_instr_timer[i]-- != 1)
            return;
        ushort at = mode7_obj_instr_ptr[i], word;
        while (Sign16(word = RomWord(0x8B, at)))
        {
            at = CallMode7Instr(0x8B0000u | word, k, (ushort)(at + 2));
            if (at == 0)
                return;
        }
        mode7_obj_instr_timer[i] = word;
        Nmi.QueueMode7Transfers(0x8B, RomWord(0x8B, at + 2));
        mode7_obj_instr_ptr[i] = (ushort)(at + 4);
    }

    private static ushort CallMode7Instr(uint ea, ushort k, ushort j)
    {
        int i = k >> 1;
        switch (ea)
        {
            case Fn.Mode7Instr_Delete:
                mode7_obj_instr_ptr[i] = 0;
                return 0;
            case Fn.Mode7Instr_Goto: return RomWord(0x8B, j);
            case Fn.Mode7Instr_DecTimerAndGoto: return mode7_obj_goto_timer[i]-- == 1 ? (ushort)(j + 2) : RomWord(0x8B, j);
            case Fn.Mode7Instr_SetTimer:
                mode7_obj_goto_timer[i] = RomWord(0x8B, j);
                return (ushort)(j + 2);
            // The Metroid: its cries, and the light in its tank
            case Fn.PlayBabyMetroidCry1: Sound.QueueSfx3_Max6(0x23); return j;
            case Fn.PlayBabyMetroidCry2: Sound.QueueSfx3_Max6(0x26); return j;
            case Fn.PlayBabyMetroidCry3: Sound.QueueSfx3_Max6(0x27); return j;
            case Fn.CinematicSetPal1: SetTankColors(TankLight0); return j;
            case Fn.CinematicSetPal2: SetTankColors(TankLight1); return j;
            case Fn.CinematicSetPal3: SetTankColors(TankLight2); return j;
            case Fn.CinematicSetPal4: SetTankColors(TankLight3); return j;
            default: return CallPageInstr(ea, j);
        }

        static void SetTankColors(ReadOnlySpan<ushort> colors) => colors.CopyTo(new Span<ushort>(palette_buffer + 48, 16));
    }

    private static ReadOnlySpan<ushort> TankLight0 => [0x1000, 0x6bf5, 0x2e41, 0x2da1, 0x2d01, 0x5e5f, 0x183f, 0x1014, 0x80a, 0x404, 0x4f9f, 0x3ed8, 0x2e12, 0x6f70, 0x7fff, 0x5ee0];
    private static ReadOnlySpan<ushort> TankLight1 => [0x3800, 0x6bf5, 0x6e1, 0x641, 0x5a1, 0x5e5f, 0x183f, 0x1014, 0x80a, 0x404, 0x4f9f, 0x3ed8, 0x2e12, 0x6f70, 0x7fff, 0x5ee0];
    private static ReadOnlySpan<ushort> TankLight2 => [0x3800, 0x77f8, 0x1344, 0x12a4, 0x1204, 0x6abf, 0x249f, 0x1c77, 0x146d, 0x1067, 0x5bff, 0x4b38, 0x3a72, 0x7bd3, 0x7fff, 0x6b43];
    private static ReadOnlySpan<ushort> TankLight3 => [0x3800, 0x7ffb, 0x1fa7, 0x1f07, 0x1e67, 0x771f, 0x30ff, 0x28da, 0x20d0, 0x1cca, 0x67ff, 0x579b, 0x46d5, 0x7bd6, 0x7fff, 0x77a6];
}
