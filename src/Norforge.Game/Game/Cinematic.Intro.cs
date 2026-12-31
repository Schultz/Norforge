using System.Runtime.CompilerServices;
using static Norforge.SuperMetroid.PaletteFade;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

// The intro: "The last Metroid is in captivity", five pages of text with a scene after each of the first four (Mother
// Brain, the Metroid's egg, the scientists twice), then the flight to Ceres.
//
// Samus in the first two scenes is the game's Samus, played by a program in place of the buttons.
public static unsafe partial class Cinematic
{
    // Sprite objects
    private const ushort MotherBrain = 0xCE55, MetroidEgg = 0xCE5B, Scientists1 = 0xCE61, Scientists2 = 0xCE67;
    private const ushort TextCursor = 0xCE6D, NextPageArrow = 0xCE73, HatchingMetroid = 0xCE79;
    private const ushort EggDrip = 0xCEF1, MotherBrainBlast = 0xCF15, MotherBrainBlast2 = 0xCF1B, Rinka = 0xCF21;
    private const ushort RinkaMaker = 0xCF27;
    private const ushort Stars = 0xCF0F, OtherStars = 0xCE91, Ceres = 0xCE85, Asteroids = 0xCF39, FarAsteroids = 0xCE8B;
    private static ReadOnlySpan<ushort> EggShells => [0xCECD, 0xCED3, 0xCED9, 0xCEDF, 0xCEE5, 0xCEEB];

    // Programs that sprites go to
    private const ushort Gone = 0xCE53, MotherBrainDies = 0xCB19, EggHatches = 0xCB3B, EggOpen = 0xCB79;
    private const ushort CursorWrites = 0xCBFB, CursorBlinks = 0xCC03, ArrowEnds = 0xCC23, DripLands = 0xCD71;

    private const int Cursor = 15;   // the text's cursor is always the last sprite object
    private const uint IntroPalette = 0x8CE3E9, FlightPalette = 0x8CE5E9;

    private static readonly Colors[] TextColors = [new(0, 16), new(48, 16), new(233, 6)];
    private static readonly Colors[] TextColorsWithJapanese = [new(0, 20), new(48, 16), new(233, 6)];
    private static readonly Colors[] SamusSceneColors = [new(20, 3), new(112, 16), new(192, 32), new(240, 16)];
    private static readonly Colors[] ScientistColors = [new(32, 16), new(224, 9)];

    /// <summary>Of a wait, or of a scene coming in.</summary>
    private static ref ushort FramesLeft => ref cinematic_var4;
    /// <summary>Of a scene going out; at 0 its sprites leave.</summary>
    private static ref ushort SceneFramesLeft => ref cinematic_var13;
    /// <summary>Until a button is looked at.</summary>
    private static ref ushort ButtonDelay => ref cinematic_var16;
    /// <summary>0: no Samus. Negative: in front of the other sprites.</summary>
    private static ref ushort SamusInScene => ref cinematic_var15;
    /// <summary>In 1/256 of a point a frame.</summary>
    private static ref ushort MetroidSpeedX => ref cinematic_var14;
    private static ref ushort MetroidSpeedY => ref cinematic_var17;

    public static void GameState_30_Intro()  // 0x8BA35B
    {
        CallCinematicFunction(0x8B0000u | cinematic_function);
        if (!Sign16(cinematic_var11))
            ++cinematic_var11;
        ++cinematic_var12;
        if (SamusInScene != 0)  // 0x8B8E0D
        {
            GameCode.HandleControllerInputForGamePhysics();
            GameCode.HandleSamusMovementAndPause();
            if (samus_invincibility_timer != 0)
                --samus_invincibility_timer;
            if (samus_knockback_timer != 0)
                --samus_knockback_timer;
        }
        HandleSprites();
        HandleMode7Objects();
        HandleTextObjects();
        HandleGlows();
        PaletteFx.Handle();
        DrawIntroSprites();
        Rotate();
    }

    private static void DrawIntroSprites()  // 0x8B8E2D
    {
        if (!Sign16(SamusInScene))
            DrawSprites();
        if (SamusInScene == 0)
            return;
        GameCode.DrawSamusAndProjectiles();
        GameCode.DrawPlayerExplosions2();
        if (Sign16(SamusInScene))
            DrawSprites();
    }

    /// <summary>The mode 7 picture's scale, angle (cinematic_var5, 256 for a turn) and place.</summary>
    private static void Rotate()  // 0x8B8532
    {
        reg_M7A = reg_M7D = Scaled(cinematic_var5 + 64);
        reg_M7B = Scaled(cinematic_var5);
        reg_M7C = (ushort)-reg_M7B;
        reg_BG1HOFS = cinematic_var8;
        reg_BG1VOFS = cinematic_var10;

        static ushort Scaled(int angle) => (ushort)((short)RomWord(0xA0, 0xB443 + (byte)angle * 2) * (short)cinematic_var6 >> 8);
    }

    private static void CallIntroFunction(uint ea)
    {
        switch (ea)
        {
            case Fn.CinematicFunc_Nothing or Fn.nullsub_120 or Fn.nullsub_121: return;
            // "The last Metroid is in captivity. The galaxy is at peace..."
            case Fn.CinematicFunction_Intro_Initial: LoadIntro(); return;
            case Fn.CinematicFunction_Intro_FadeIn: AfterMusic(Fn.CinematicFunction_Intro_DrawInitJpn); return;
            case Fn.CinematicFunction_Intro_DrawInitJpn: ShowFirstText(); return;
            case Fn.CinematicFunction_Intro_LastMetroidCaptivity: SayMetroidInCaptivity(); return;
            case Fn.CinematicFunc_Intro_QueueGalaxyIsAtPeace: SayGalaxyAtPeace(); return;
            case Fn.CinematicFunc_Intro_WaitForQueueWait4secs: WaitForVoice(); return;
            case Fn.CinematicFunc_Intro_FadeOut:
                if (FramesPassed())
                    StartFade(Fn.CinematicFunc_Intro_WaitForFadeOut);
                return;
            case Fn.CinematicFunc_Intro_WaitForFadeOut:
                if (AdvanceSlowScreenFadeOut())
                    SetFunction(Fn.CinematicFunc_Intro_SetupTextPage2);
                return;
            // The pages
            case Fn.CinematicFunc_Intro_SetupTextPage2: SetupPages(); return;
            case Fn.CinematicFunc_Intro_WaitFadeinShowText:
                if (AfterMusic(Fn.CinematicFunc_Intro_WaitForFadeinSleep))
                    SpawnTextObject(0xCF3F, 0x4C00);
                return;
            case Fn.CinematicFunc_Intro_WaitForFadeinSleep:
                if (AdvanceSlowScreenFadeIn())
                    SetFunction(Fn.CinematicFunc_Nothing);
                return;
            case Fn.CinematicFunction_Intro_Page2: StartPageAfterScene(0xCF45, Fn.CinematicFunction_Intro_Fadestuff); return;
            case Fn.CinematicFunction_Intro_Page3: StartPageAfterScene(0xCF4B, Fn.CinematicFunction_Intro_Fadestuff); return;
            case Fn.CinematicFunction_Intro_Page4: StartPageAfterScene(0xCF51, Fn.CinematicFunction_Intro_Fadestuff2); return;
            case Fn.CinematicFunction_Intro_Page5: StartPageAfterScene(0xCF57, Fn.CinematicFunction_Intro_Fadestuff2); return;
            // The scenes, at a button
            case Fn.CinematicFunction_Intro_WaitInputSetupMotherBrainFight: if (ButtonPressed()) StartMotherBrainScene(); return;
            case Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid: if (ButtonPressed()) StartMetroidScene(); return;
            case Fn.CinematicFunction_Intro_Func11: if (ButtonPressed()) StartScientistScene(88, 32, 8, Scientists1); return;
            case Fn.CinematicFunction_Intro_Func12: if (ButtonPressed()) StartScientistScene(92, 0, -24, Scientists2); return;
            case Fn.CinematicFunction_Intro_XfadeGameplayFade: FadeToScene(SamusSceneColors); return;
            case Fn.CinematicFunction_Intro_XfadeScientistFade: FadeToScene(ScientistColors); return;
            case Fn.CinematicFunction_Intro_Fadestuff: FadeToText(SamusSceneColors); return;
            case Fn.CinematicFunction_Intro_Fadestuff2: FadeToText(ScientistColors); return;
            // The last page, and the flight
            case Fn.CinematicFunction_Intro_Func15: if (ButtonPressed()) EndPages(); return;
            case Fn.CinematicFunction_Intro_Func15b: ShowLastText(); return;
            case Fn.CinematicFunction_Intro_Func34: FadeOutToFlight(); return;
            case Fn.CinematicFunction_Intro_Func54: LoadFlight(); return;
            case Fn.CinematicFunction_Intro_Func55:
                if (Sound.HasQueuedMusic)
                    return;
                reg_INIDISP = 15;
                SetFunction(Fn.CinematicFunction_Intro_Func56);
                return;
            case Fn.CinematicFunction_Intro_Func56: FlyToShip(); return;
            case Fn.CinematicFunction_Intro_Func67: FlyToCeres(); return;
            case Fn.CinematicFunction_Intro_Func72:
                if (FadedOut())
                    SetFunction(Fn.CinematicFunction_Intro_Func73);
                return;
            case Fn.CinematicFunction_Intro_Func73: StartGame(); return;
            default: NotPorted(ea); return;
        }
    }

    // ---- Waits ----

    private static bool FramesPassed()
    {
        --FramesLeft;
        return FramesLeft == 0 || Sign16(FramesLeft);
    }

    private static bool ButtonPressed()
    {
        if (ButtonDelay == 0)
            return joypad1_newkeys != 0;
        --ButtonDelay;
        return false;
    }

    private static void StartFade(uint function)
    {
        SetFunction(function);
        screen_fade_delay = 2;
        screen_fade_counter = 2;
    }

    /// <summary>When the music is loaded, a fade.</summary>
    private static bool AfterMusic(uint function)
    {
        if (Sound.HasQueuedMusic)
            return false;
        StartFade(function);
        return true;
    }

    /// <summary>Black, and nothing left of what was shown.</summary>
    private static bool FadedOut()  // 0x8BB72F, 0x8BC0C5
    {
        Screen.FadeOut();
        if (reg_INIDISP != 0x80)
            return false;
        Nmi.EnableNMI();
        Screen.ResetFade();
        reg_BG2HOFS = 0;
        reg_BG3HOFS = 0;
        reg_BG2VOFS = 0;
        reg_BG3VOFS = 0;
        ClearVariables();
        return true;
    }

    // ---- "The last Metroid is in captivity" ----

    private static void LoadIntro()  // 0x8BA395
    {
        SetupPpuForText();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        area_index = 0;
        room_width_in_blocks = 16;
        room_height_in_blocks = 16;
        GameCode.Samus_Initialize();
        GameCode.UpdateBeamTilesAndPalette();
        samus_max_missiles = 900;
        samus_missiles = 900;
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        UseDefaultButtons();
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        ClearVariables();
        LoadPalette(IntroPalette);
        Decompress.ToMem(0x95f90e, g_ram + 0x10000);   // the pictures' tiles
        Decompress.ToMem(0x95d089, g_ram + 0x18000);   // the letters
        Decompress.ToMem(0x9788cc, g_ram + 0x19000);   // the tilemap of Samus's face
        Decompress.ToMem(0x96ff14, g_ram + 0x19800);   // those of the four scenes
        Decompress.ToMem(0x95e4c2, g_ram + 0x1b800);   // the sprites
        Decompress.ToMem(0x978d12, g_ram + 0x1e000);   // that of the first text
        Nmi.CopyToVram(0x7f0000, 0, 0x8000);
        Nmi.CopyToVram(0x7f8000, 0x4000, 0x900);
        Nmi.CopyToVram(0x7f9000, 0x4800, 0x800);
        Nmi.CopyToVram(0x7fe000, 0x4C00, 0x800);
        Nmi.CopyToVram(0x7f9800, 0x5000, 0x2000);
        Nmi.CopyToVram(0x9ad200, 0x6000, 0x2000);
        Nmi.CopyToVram(0x7fb800, 0x6E00, 0x2400);
        Decompress.ToMem(0x95D713, g_ram + 0x1a000);   // the Japanese letters
        Nmi.EnableNMI();
        screen_fade_delay = 3;
        screen_fade_counter = 3;
        Hdma.EnableHdmaObjects();
        PaletteFx.ClearObjects();
        PaletteFx.Enable();
        door_def_ptr = 0;
        layer1_x_pos = 0;
        layer1_y_pos = 0;
        new Span<byte>(g_ram + 0x19000, 0x800).CopyTo(new Span<byte>(g_ram + 0x3800, 0x800));
        new Span<ushort>(RomPtr(0x8CD81B), 128).CopyTo(new Span<ushort>(TextMap, 128));   // the first text in Japanese
        cinematic_var11 = 0xffff;
        SetFunction(Fn.CinematicFunction_Intro_FadeIn);
        Sound.QueueMusic_Delayed8(0);
        Sound.QueueMusic_Delayed8(0xFF3F);
    }

    private static void SetupPpuForText()  // 0x8B80DA
    {
        SetPpuRegisters(mode: 9, mode7: 0, bg1: 0x50, bg2: 0x48, bg3: 0x4C, bg3Tiles: 4, layers: 4);
        WriteReg(SETINI, ref reg_SETINI, 0);
        SetBackdropBlack();
        reg_MOSAIC = 0;
        new Span<ushort>(TextMap, 0x3FF).Fill(Empty);
        oam_next_ptr = 0;
        cinematic_var5 = 0;
        PlacePicture(256, 0, 0, 0, 0);
        fx_layer_blending_config_a = 0;
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
        reg_BG3HOFS = 0;
        reg_BG3VOFS = 0;
    }

    private static void LoadPalette(uint from) => new Span<ushort>(RomPtr(from), 256).CopyTo(new Span<ushort>(palette_buffer, 256));

    private static void ShowFirstText()  // 0x8BA5BD
    {
        if (!AdvanceSlowScreenFadeIn())
            return;
        SetFunction(Fn.CinematicFunction_Intro_LastMetroidCaptivity);
        FramesLeft = 60;
        if (japanese_text_flag != 0)
            Nmi.QueueCopyToVram(0x7e3000, 0x4EE0, 0x100);
    }

    private static void SayMetroidInCaptivity()  // 0x8BA5F8
    {
        if (!FramesPassed())
            return;
        SetFunction(Fn.CinematicFunc_Intro_QueueGalaxyIsAtPeace);
        FramesLeft = 200;
        Sound.QueueMusic_Delayed8(5);
    }

    private static void SayGalaxyAtPeace()  // 0x8BA613
    {
        if (!FramesPassed())
            return;
        Sound.QueueMusic_Delayed8(0);
        Sound.QueueMusic_Delayed8(0xFF42);
        Sound.QueueMusic(5, delay: 14);
        SetFunction(Fn.CinematicFunc_Intro_WaitForQueueWait4secs);
    }

    private static void WaitForVoice()  // 0x8BA639
    {
        if (Sound.HasQueuedMusic)
            return;
        SetFunction(Fn.CinematicFunc_Intro_FadeOut);
        FramesLeft = 240;
    }

    // ---- The pages ----

    private static void SetupPages()  // 0x8BA66F
    {
        const ushort Bar = 0x3C29, BarBehindArrow = 0x1C29;
        ClearJapaneseText();
        Nmi.CopyToVram(0x7e4000, 0x4180, 0x600);
        WriteReg(TM, ref reg_TM, 0x16);
        ClearTextObjects(Empty);
        EnableTextObjects();
        EnableTextUpdates();
        new Span<ushort>(TextMap, 128).Fill(Bar);
        new Span<ushort>(RomPtr(0x8BA72B), 128).CopyTo(new Span<ushort>(TextMap + 768, 128));
        new Span<ushort>(TextMap + 896, 128).Fill(Bar);
        TextMap[911] = BarBehindArrow;
        TextMap[912] = BarBehindArrow;
        SpawnSprite(TextCursor, BarBehindArrow);
        FramesLeft = 127;
        SpawnTextObject(0xCF63, 0x4C00);   // Samus's eyes
        cinematic_var10 = 8;
        reg_BG2VOFS = 8;
        reg_BG3VOFS = 8;
        ClearText();
        PutCursorAtStart();
        Sound.QueueMusic_Delayed8(0);
        Sound.QueueMusic_Delayed8(0xFF36);
        Sound.QueueMusic(5, delay: 14);
        SetFunction(Fn.CinematicFunc_Intro_WaitFadeinShowText);
    }

    private static void PutCursorAtStart()  // 0x8BADEE
    {
        SpriteX[Cursor] = 8;
        SpriteY[Cursor] = 24;
        SetProgram(Cursor, CursorWrites);
    }

    private static void HideCursor()  // 0x8BADE1
    {
        SpriteX[Cursor] = 8;
        SpriteY[Cursor] = 248;
    }

    private static void BlinkCursor() => SetProgram(Cursor, CursorBlinks);  // 0x8BADD4

    /// <param name="japanese">The object that shows the page's text in Japanese.</param>
    private static void StartPage(ushort japanese)  // 0x8BAE43
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(japanese, japanese_text_flag);
    }

    private static void EndFirstPage()  // 0x8BAE5B
    {
        BlinkCursor();
        if (japanese_text_flag != 0)
            SpawnSprite(NextPageArrow, japanese_text_flag);
        SetFunction(Fn.CinematicFunction_Intro_WaitInputSetupMotherBrainFight);
    }

    /// <summary>The next button is for the scene; in Japanese, first for the text's second half.</summary>
    private static void EndPage(uint scene, ushort secondHalf)  // 0x8BAE91, 0x8BB08C, 0x8BB0CB, 0x8BB1B3
    {
        BlinkCursor();
        if (japanese_text_flag == 0)
        {
            SetFunction(scene);
            return;
        }
        SpawnSprite(NextPageArrow, japanese_text_flag);
        SpawnMode7Object(secondHalf, 0);
    }

    // The Japanese pages are mode 7 objects only for their programs: nothing of mode 7 is shown

    private static ushort CallPageInstr(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.sub_8BB51E: ShowFirstHalf(0xCF75, 0xCFBD); return j;
            case Fn.CinematicFunction_Intro_Func21: ShowFirstHalf(0xCFFD, 0xD055); return j;
            case Fn.CinematicFunction_Intro_Func23: ShowFirstHalf(0xD0F9); return j;
            case Fn.CinematicFunction_Intro_Func26: ShowFirstHalf(0xD1B9, 0xD215); return j;
            case Fn.CinematicFunction_Intro_Func29: ShowFirstHalf(0xD2D5); return j;
            case Fn.CinematicFunction_Intro_Func32: ShowJapaneseText(0xD371); return j;
            case Fn.EnableCinematicBgTilemapUpdates__0 or Fn.EnableCinematicBgTilemapUpdates__: EnableTextUpdates(); return j;
            // After the second half: a button shows the scene
            case Fn.CinematicFunction_Intro_ThenWaitInputSetupBabyMetroid: ThenWait(Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid); return j;
            case Fn.CinematicFunction_Intro_Func25: ThenWait(Fn.CinematicFunction_Intro_Func11); return j;
            case Fn.CinematicFunction_Intro_Func28: ThenWait(Fn.CinematicFunction_Intro_Func12); return j;
            case Fn.CinematicFunction_Intro_Func31: ThenWait(Fn.CinematicFunction_Intro_Func15); return j;
            default: NotPorted(ea); return j;
        }

        static void ShowFirstHalf(params ReadOnlySpan<ushort> lines)
        {
            // The text's colors: the fade to the last scene took them
            new Span<ushort>((ushort*)RomPtr(IntroPalette) + 17, 3).CopyTo(new Span<ushort>(palette_buffer + 17, 3));
            ShowJapaneseText(lines);
        }

        static void ThenWait(uint function)
        {
            EnableTextUpdates();
            SetFunction(function);
        }
    }

    private static void CallPagePreInstr(uint ea, int i)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_Intro_Func22: SecondHalfAtButton(0xD3A5, 0xD085, 0xD0E1); return;
            case Fn.CinematicFunction_Intro_Func24: SecondHalfAtButton(0xD3BB, 0xD15D); return;
            case Fn.CinematicFunction_Intro_Func27: SecondHalfAtButton(0xD3D1, 0xD259, 0xD2A5); return;
            case Fn.CinematicFunction_Intro_Func30: SecondHalfAtButton(0xD3E7, 0xD30D); return;
            default: NotPorted(ea); return;
        }

        void SecondHalfAtButton(ushort program, params ReadOnlySpan<ushort> lines)
        {
            if (joypad1_newkeys == 0)
                return;
            mode7_obj_instr_ptr[i] = program;
            mode7_obj_instr_timer[i] = 1;
            mode7_obj_preinstr_func[i] = Low(Fn.CinematicFunction_nullsub_116);
            ShowJapaneseText(lines);
            ButtonDelay = 60;
        }
    }

    /// <summary>At a scene's end, one of its sprites asks for the next page.</summary>
    private static void AskForPage(uint function)  // 0x8BB336
    {
        SetFunction(function);
        ShowJapaneseText();
    }

    private static void StartPageAfterScene(ushort text, uint fade)  // 0x8BB35F, 0x8BB3A1
    {
        SpawnTextObject(text, 0x4C00);
        SetFunction(fade);
        BlendTextAndScene();
        PaletteFade.Start((ushort*)RomPtr(IntroPalette), TextColors);
        FramesLeft = 127;
        EnableTextUpdates();
        PutCursorAtStart();
    }

    private static void BlendTextAndScene()
    {
        reg_TM = 6;
        reg_TS = 17;
        reg_CGWSEL = 2;
        reg_CGADSUB = 0;
    }

    private static void FadeToText(Colors[] scene)  // 0x8BB3F4, 0x8BB458
    {
        if ((SceneFramesLeft & 3) == 0)
            Advance(comingIn: TextColors, goingOut: scene);
        --SceneFramesLeft;
        if (!Sign16(SceneFramesLeft))
            return;
        reg_TM = 22;
        reg_TS = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        if (scene == ScientistColors)
            new Span<ushort>((ushort*)RomPtr(IntroPalette) + 224, 7).CopyTo(new Span<ushort>(palette_buffer + 224, 7));
        SetFunction(Fn.CinematicFunc_Nothing);
    }

    private static void FadeToScene(Colors[] scene)  // 0x8BB250, 0x8BB2D2
    {
        if ((FramesLeft & 3) == 0)
            Advance(comingIn: scene, goingOut: TextColorsWithJapanese);
        --FramesLeft;
        if (!Sign16(FramesLeft))
            return;
        reg_TM = 21;
        reg_TS = 0;
        reg_CGWSEL = 0;
        ClearText();
        ClearJapaneseText();
        SetFunction(Fn.CinematicFunc_Nothing);
        if (scene == SamusSceneColors && Sign16(SamusInScene))
            PaletteFx.Spawn(0xE1BC);   // Mother Brain's room
    }

    private static void StartFadeToScene(uint function, Colors[] scene)  // 0x8BB018, 0x8BB151
    {
        BlendTextAndScene();
        Hdma.SpawnIntroCrossfade();
        HideCursor();
        SetFunction(function);
        PaletteFade.Start((ushort*)RomPtr(IntroPalette), scene);
    }

    // ---- The scenes ----

    private static void StartMotherBrainScene()  // 0x8BAEB8
    {
        reg_BG1SC = 80;
        PlaceSamus(155, 115);
        cinematic_var8 = 0;
        SceneFramesLeft = 127;
        SpawnSpriteAt(0, MotherBrain);
        SpawnSprite(RinkaMaker, 0);
        LoadBlocks(0x8CBEC3, 224);
        new Span<byte>(BTS, 512).Clear();
        hud_item_index = 1;   // missiles
        PlaySamus(0x8784);
        SamusInScene = 0xffff;
        StartFadeToScene(Fn.CinematicFunction_Intro_XfadeGameplayFade, SamusSceneColors);
    }

    private static void StartMetroidScene()  // 0x8BAF6C
    {
        reg_BG1SC = 84;
        room_width_in_blocks = 32;
        room_height_in_blocks = 16;
        PlaceSamus(376, 147);
        cinematic_var8 = 0;
        SceneFramesLeft = 127;
        SpawnSprite(MetroidEgg, 0x7F);
        SpawnSprite(HatchingMetroid, 0);
        cinematic_var11 = 0;
        LoadBlocks(0x8CC083, 384);
        hud_item_index = 0;
        PlaySamus(0x877E);
        SamusInScene = 1;
        StartFadeToScene(Fn.CinematicFunction_Intro_XfadeGameplayFade, SamusSceneColors);
    }

    private static void StartScientistScene(byte tilemap, int x, int y, ushort scientists)  // 0x8BB0F2, 0x8BB123
    {
        reg_BG1SC = tilemap;
        cinematic_var8 = (ushort)x;
        cinematic_var10 = (ushort)y;
        SceneFramesLeft = 127;
        SpawnSprite(scientists, 0x7F);
        StartFadeToScene(Fn.CinematicFunction_Intro_XfadeScientistFade, ScientistColors);
    }

    private static void PlaceSamus(ushort x, ushort y)
    {
        samus_pose = 2;   // standing, to the left
        GameCode.SamusFunc_F433();
        GameCode.Samus_SetAnimationFrameIfPoseChanged();
        Copy(ref samus_last_different_pose, ref samus_prev_pose);
        Copy(ref samus_prev_pose, ref samus_pose);
        samus_x_pos = samus_prev_x_pos = x;
        samus_y_pos = samus_prev_y_pos = y;

        // With the direction and kind of movement that follow it
        static void Copy(ref ushort to, ref ushort from) => Unsafe.As<ushort, uint>(ref to) = Unsafe.As<ushort, uint>(ref from);
    }

    private static void PlaySamus(ushort demo)
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func12);
        frame_handler_beta = Low(Fn.Samus_Func15);
        Demo.Start(demo);
    }

    private static void LoadBlocks(uint from, int count) => new Span<ushort>(RomPtr(from), count).CopyTo(new Span<ushort>(level_data, count));

    // ---- After the pages ----

    private static void EndPages()  // 0x8BB1DA
    {
        SceneFramesLeft = 127;
        if (japanese_text_flag == 0)
        {
            ShowLastText();
            return;
        }
        SetFunction(Fn.CinematicFunction_Intro_Func15b);
        ShowJapaneseText();
    }

    private static void ShowLastText()  // 0x8BB207
    {
        EnableTextUpdates();
        ClearText();
        SpawnTextObject(0xCF5D, 0x4C00);
        SetFunction(Fn.nullsub_121);
        PutCursorAtStart();
        Sound.QueueMusic_Delayed8(0);
    }

    /// <summary>With the last text, Samus's eyes go on to the end of their program.</summary>
    private static void BlinkAtEnd(int i)  // 0x8BB4BC
    {
        if (cinematic_function != Low(Fn.CinematicFunction_Intro_Func15b) && cinematic_function != Low(Fn.nullsub_121))
            return;
        cinematicbg_instr_ptr[i] = 0xD613;
        cinematicbg_instr_timer[i] = 1;
        cinematicbg_preinstr[i] = Low(Fn.CinematicFunction_nullsub_116);
    }

    private static void FadeOutToFlight()  // 0x8BB72F
    {
        if (!FadedOut())
            return;
        SetFunction(Fn.CinematicFunction_Intro_Func54);
        UsePlayersButtons();
        samus_max_missiles = 0;
        samus_missiles = 0;
    }

    private static void LoadFlight()  // 0x8BBCA0
    {
        SetPpuRegisters(mode: 7, mode7: 0x80, bg1: 0, bg2: 0, bg3: 0, bg3Tiles: 0, layers: 0x11);  // 0x8B819B
        SetBackdropBlack();
        reg_MOSAIC = 0;
        fx_layer_blending_config_a = 0;
        ClearSprites();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        LoadPalette(FlightPalette);
        Decompress.ToMem(0x95A82F, g_ram + 0x10000);   // the ship's and Ceres's tiles
        Decompress.ToMem(0x96FE69, g_ram + 0x14000);   // their tilemaps
        Decompress.ToMem(0x96D10A, g_ram + 0x15000);   // the sprites
        CopyMode7Picture(emptyTile: 0x8C, tilemapSize: 0x300, centreX: 0x38, centreY: 0x18);
        PlacePicture(512, -72, -104, 0, 0);
        cinematic_var5 = 224;
        PaletteFx.ClearObjects();
        PaletteFx.Enable();
        ClearTextObjects(0);
        cinematicbg_var3 = 0x5C00;
        Nmi.EnableNMI();
        SpawnSprite(Stars, 0);
        SetFunction(Fn.CinematicFunction_Intro_Func55);
        if (StartsAfterCeres())
            return;
        Sound.QueueMusic_Delayed8(0xFF2D);
        Sound.QueueMusic(5, delay: 14);
    }

    /// <summary>Many hacks have no Ceres. False: this is not one of them.</summary>
    private static bool StartsAfterCeres()
    {
        bool flight = SharedCode.Has(HackRule.FlyToZebes);
        if (flight || SharedCode.Has(HackRule.StartAtZebes))
        {
            // On with the flight from Ceres to Zebes, or with its end
            SetFunction(flight ? Fn.CinematicFunction_Intro_Func77 : Fn.CinematicFunction_Intro_Func95);
            game_state = 34;
            loading_game_state = 34;
            SetBossesOfStart(flight ? 0x8BA613u : 0x8BBDD2);
            if (flight)
            {
                Sound.QueueMusic_Delayed8(0xFF2D);
                Sound.QueueMusic(5, delay: RomWord(0x8B, 0xBDDD));
            }
            return true;
        }
        if (!SharedCode.Has(HackRule.StartAtShip))
            return false;
        SetBossesOfStart(0x8BA616);
        game_state = 31;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        // As when the ship has saved the game
        loading_game_state = 5;
        *(ushort*)used_save_stations_and_elevators |= 1;
        load_station_index = 0;
        SaveFile.SaveToSram(selected_save_slot);
        return true;
    }

    /// <summary>The bosses that a hack says are dead already, as its program has it here.</summary>
    private static void SetBossesOfStart(uint at)
    {
        byte* program = RomPtr(at);
        if (program[0] != 0xA9)
            japanese_text_flag = 0;   // the one that has this in its place
        else if (program[3] == 0x8F)
            *(ushort*)(g_ram + 0xD82E) = Word(program + 1);
        else
            GameCode.SetBossBitForCurArea(Word(program + 1));
    }

    /// <summary>Nearer and nearer to the ship; then a flash, and Ceres.</summary>
    private static void FlyToShip()  // 0x8BBDF9
    {
        if (!Sign16(cinematic_var6 - 32))
        {
            cinematic_var6 -= 16;
            return;
        }
        reg_CGWSEL = 0;
        reg_CGADSUB = 49;
        reg_COLDATA[0] = 0x3F;
        reg_COLDATA[1] = 0x5F;
        reg_COLDATA[2] = 0x9F;
        ClearSprites();
        Nmi.QueueMode7Transfers(0x8B, 0xBE74);
        cinematic_var8 = unchecked((ushort)-32);
        cinematic_var10 = unchecked((ushort)-128);
        cinematic_var5 = 32;
        SpawnSprite(Asteroids, 0);
        SpawnSprite(Ceres, 0);
        SpawnSprite(FarAsteroids, 0);
        SpawnSprite(OtherStars, 1);
        SpawnSprite(Stars, 1);
        SetFunction(Fn.CinematicFunction_Intro_Func67);
        PaletteFx.Spawn(0xE1A8);
        PaletteFx.Spawn(0xE1AC);
    }

    private static void FlyToCeres()  // 0x8BBFDA
    {
        for (int i = 0; i < 3; i++)
        {
            byte none = (byte)(0x20 << i);
            if (Sign8(--reg_COLDATA[i] - none))
                reg_COLDATA[i] = none;
        }
        AddToHiLo(ref cinematic_var8, ref cinematic_var7, -0x2000);
        if (Sign16(cinematic_var6 - 0x2000))
        {
            cinematic_var6 += (ushort)(Sign16(cinematic_var6 - 0xC00) ? 16 : 32);
            return;
        }
        // Too small to be seen: the background is a text again
        reg_TM = 17;
        reg_BGMODE = 1;
        reg_M7SEL = 0;
        reg_BG1SC = 92;
        reg_BG12NBA = 6;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        EnableTextObjects();
        EnableTextUpdates();
        SpawnTextObject(0xCF69, 0x5C00);
        SetFunction(Fn.nullsub_120);
    }

    private static void StartGame()  // 0x8BC100
    {
        loading_game_state = 31;
        game_state = 31;
        area_index = 6;   // Ceres
        load_station_index = 0;
        SaveFile.SaveToSram(selected_save_slot);
    }

    // ---- The player's buttons are put aside: the scenes' programs press the usual ones ----

    private static void UseDefaultButtons()  // 0x8BBC08
    {
        SwapButtons(toSaved: true);
        button_config_up = (ushort)Button.Up;
        button_config_down = (ushort)Button.Down;
        button_config_left = (ushort)Button.Left;
        button_config_right = (ushort)Button.Right;
        SaveFile.DefaultButtons();
    }

    private static void UsePlayersButtons() => SwapButtons(toSaved: false);  // 0x8BBC75

    private static void SwapButtons(bool toSaved)
    {
        Copy(ref button_config_shoot_x, ref button_config_shoot_x_saved);
        Copy(ref button_config_jump_a, ref button_config_jump_a_saved);
        Copy(ref button_config_run_b, ref button_config_run_b_saved);
        Copy(ref button_config_itemcancel_y, ref button_config_itemcancel_y_saved);
        Copy(ref button_config_itemswitch, ref button_config_itemswitch_saved);
        Copy(ref button_config_aim_down_L, ref button_config_aim_down_L_saved);
        Copy(ref button_config_aim_up_R, ref button_config_aim_up_R_saved);

        void Copy(ref ushort used, ref ushort saved)
        {
            if (toSaved)
                saved = used;
            else
                used = saved;
        }
    }

    // ---- The scenes' sprites ----

    /// <summary>Its program goes on from there, this frame.</summary>
    private static void SetProgram(int i, ushort program)
    {
        cinematicspr_instr_ptr[i] = program;
        cinematicspr_instr_timer[i] = 1;
    }

    private static void SetPreInstr(int i, uint function) => cinematicspr_preinstr_func[i] = Low(function);

    /// <summary>One of a table of speeds in bank 8B, in 1/65536 of a point.</summary>
    private static int RomSpeed(int table, int index) => RomWord(0x8B, table + index * 4) << 16 | RomWord(0x8B, table + index * 4 + 2);

    private static void Move(int i, int x, int y)
    {
        AddToHiLo(ref SpriteX[i], ref SpriteSubX[i], x);
        AddToHiLo(ref SpriteY[i], ref SpriteSubY[i], y);
    }

    private static void SetupIntroSprite(uint ea, int i)
    {
        ushort parameter = cinematic_spawn_param;
        switch (ea)
        {
            case Fn.SetSomeStuffForSpriteObject_2: Place(8, 24, 0xC00); return;       // the cursor
            case Fn.SetSomeStuffForSpriteObject_3: Place(112, 155, 0xE00); return;    // the egg
            case Fn.SetSomeStuffForSpriteObject_10: Place(84, 139, 0xC00); return;    // the scientists
            case Fn.SetSomeStuffForSpriteObject_12: Place(112, 111, 0xC00); return;
            case Fn.SetSomeStuffForSpriteObject_17: Place(128, 216, 0xC00); return;   // the arrow
            case Fn.CinematicFunction_Intro_Func35: Place(56, 111, 0xE00); return;    // Mother Brain
            case Fn.CinematicFunction_Intro_Func49: Place(112, 155, 0xE00); return;   // the Metroid
            case Fn.CinematicFunction_Intro_Func59: Place(80, 159, 0x800); return;    // the asteroids in front of Ceres
            case Fn.CinematicFunction_Intro_Func61: Place(116, 160, 0xC00); return;   // Ceres
            case Fn.CinematicFunction_Intro_Func63: Place(128, 96, 0x800); return;    // the asteroids behind it
            case Fn.CinematicFunction_Intro_Func68: Place(124, 186, 0); return;
            case Fn.CinematicFunction_Intro_Func71: Place(124, 204, 0); return;
            case Fn.SetSomeStuffForSpriteObject_6:   // a piece of the egg's shell
                cinematicspr_goto_timer[i] = parameter;
                Place(RomWord(0x8B, 0xA97C + parameter * 4) + 16, RomWord(0x8B, 0xA97E + parameter * 4) + 59, 0xE00);
                return;
            case Fn.SetSomeStuffForSpriteObject_8:   // a drop from the Metroid
                cinematicspr_goto_timer[i] = parameter;
                Place(SpriteX[13], SpriteY[13], 0xE00);
                return;
            case Fn.CinematicFunction_Intro_Func42:   // a rinka
                cinematicspr_goto_timer[i] = parameter;
                Place(RomWord(0x8B, 0xB8B5 + parameter * 2), RomWord(0x8B, 0xB8BD + parameter * 2) - 8, 0xE00);
                return;
            case Fn.CinematicFunction_Intro_Func46: PlaceBlast(xs: 0xB9B6, ys: 0xB9C0, delays: 0xB9CA); return;
            case Fn.CinematicFunction_Intro_Func47: PlaceBlast(xs: 0xB9FD, ys: 0xBA03, delays: 0xBA09); return;
            case Fn.CinematicFunction_Intro_Func57:   // the stars, around the ship and then around Ceres
                if (parameter != 0)
                    SetPreInstr(i, Fn.CinematicFunction_Intro_Func66);
                else
                    cinematicspr_goto_timer[i] = unchecked((ushort)-1024);
                Place(parameter != 0 ? -32 : 112, 87, 0x800);
                return;
            case Fn.CinematicFunction_Intro_Func65:
                if (parameter == 0)
                    SetPreInstr(i, Fn.CinematicSprPreInstr_nullsub_300);
                Place(parameter != 0 ? 224 : 112, 87, 0x800);
                return;
            default: NotPorted(ea); return;
        }

        void Place(int x, int y, ushort palette) => PlaceSprite(i, x, y, palette);

        // An explosion on Mother Brain, a little later than the one before
        void PlaceBlast(int xs, int ys, int delays)
        {
            cinematicspr_goto_timer[i] = parameter;
            cinematicspr_instr_timer[i] = RomWord(0x8B, delays + parameter * 2);
            Place(RomWord(0x8B, xs + parameter * 2) + 56, RomWord(0x8B, ys + parameter * 2) + 111, 0xA00);
        }
    }

    private static ushort CallIntroSpriteInstr(uint ea, int i, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicSprInstr_StartIntroPage2: AskForPage(Fn.CinematicFunction_Intro_Page2); return j;
            case Fn.CinematicSprInstr_StartIntroPage3: AskForPage(Fn.CinematicFunction_Intro_Page3); return j;
            case Fn.CinematicSprInstr_StartIntroPage4: AskForPage(Fn.CinematicFunction_Intro_Page4); return j;
            case Fn.CinematicSprInstr_StartIntroPage5: AskForPage(Fn.CinematicFunction_Intro_Page5); return j;
            case Fn.CinematicSprInstr_SpawnMetroidEggParticles:
                for (ushort n = 0; n < EggShells.Length; n++)
                    SpawnSprite(EggShells[n], n);
                Sound.QueueSfx2_Max6(0xB);
                return j;
            case Fn.CinematicSprInstr_SpawnIntroRinkas01:
                SpawnSprite(Rinka, 0);
                SpawnSprite(Rinka, 1);
                return j;
            case Fn.CinematicSprInstr_SpawnIntroRinkas23:
                SpawnSprite(Rinka, 2);
                SpawnSprite(Rinka, 3);
                return j;
            case Fn.CinematicSprInstr_Func43:   // a rinka starts to move: the first one at Samus
                SetPreInstr(i, cinematicspr_goto_timer[i] != 0 ? Fn.CinematicFunction_Intro_Func45 : Fn.CinematicFunction_Intro_Func44);
                return j;
            case Fn.CinematicCommonInstr_Func69: return SkipIfEnglish(j);
            case Fn.CinematicCommonInstr_Func70:
                SetFunction(Fn.CinematicFunction_Intro_Func72);
                screen_fade_delay = 1;
                screen_fade_counter = 1;
                return j;
            default: NotPorted(ea); return j;
        }
    }

    /// <summary>What a sprite does every frame, besides its program.</summary>
    private static void CallIntroSpritePreInstr(uint ea, int i)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_Intro_Func36: HitMotherBrain(i); return;
            case Fn.CinematicFunction_Intro_Func39: ExplodeMotherBrain(i); return;
            case Fn.CinematicSprPreInstr_B82E:   // what is left of Mother Brain
                ShakeScene();
                LeaveWithSamus(i);
                return;
            case Fn.CinematicFunction_Intro_Func48:
                if (SceneFramesLeft == 0)
                    SetProgram(i, Gone);
                return;
            case Fn.CinematicFunction_Intro_Func44: MoveRinkaToSamus(i); return;
            case Fn.CinematicFunction_Intro_Func45: MoveRinka(i); return;
            case Fn.SetSomeStuffForSpriteObject_4_MetroidEgg:   // hatches when Samus is near
                if (Sign16(samus_x_pos - 169))
                {
                    SetProgram(i, EggHatches);
                    SetPreInstr(i, Fn.CinematicFunction_nullsub_116);
                }
                return;
            case Fn.CinematicSprPreInstr_A903: LeaveWithSamus(i); return;
            case Fn.SetSomeStuffForSpriteObject_7: MoveShell(i); return;
            case Fn.SetSomeStuffForSpriteObject_9: MoveDrop(i); return;
            case Fn.CinematicFunction_Intro_Func50:   // the Metroid waits for the egg, the next object, to open
                if (Sign16(cinematicspr_instr_ptr[i + 1] - EggOpen))
                    return;
                SetPreInstr(i, Fn.CinematicFunction_Intro_Func51);
                MetroidSpeedX = 0;
                MetroidSpeedY = 0;
                return;
            case Fn.CinematicFunction_Intro_Func51: RaiseMetroid(i); return;
            case Fn.CinematicFunction_Intro_Func52: HoldMetroid(i); return;
            case Fn.CinematicFunction_Intro_Func53: FollowSamus(i); return;
            case Fn.SetSomeStuffForSpriteObject_11: ScrollScientists1(i); return;
            case Fn.SetSomeStuffForSpriteObject_13: ScrollScientists2(i); return;
            case Fn.SetSomeStuffForSpriteObject_18:   // the arrow: until a button
                if (ButtonDelay == 59)
                    SetProgram(i, ArrowEnds);
                if (SceneFramesLeft == 127)
                    SetProgram(i, Gone);
                return;
            case Fn.CinematicFunction_Intro_Func58: MoveStarsAndShip(i); return;
            case Fn.CinematicFunction_Intro_Func60: Drift(i, 0x4000); return;
            case Fn.CinematicFunction_Intro_Func62: Drift(i, 0x1000); return;
            case Fn.CinematicFunction_Intro_Func64: Drift(i, 0x800); return;
            case Fn.CinematicFunction_Intro_Func66: Move(i, -0x2000, 0); return;
            default: NotPorted(ea); return;
        }

        static void LeaveWithSamus(int i)
        {
            if (SceneFramesLeft != 0)
                return;
            SetProgram(i, Gone);
            SamusInScene = 0;
        }

        static void Drift(int i, int speed)
        {
            Move(i, speed, 0);
            SpriteX[i] &= 0x1ff;
        }
    }

    // Mother Brain: four missiles

    private static ref ushort FlashFrames(int i) => ref SpriteSubX[i];

    private static void HitMotherBrain(int i)  // 0x8BB786
    {
        FlashMotherBrain(i);
        int shot = 4;
        while ((projectile_type[shot] & 0xFFF) != 0x100)
            if (--shot < 0)
                return;
        if (!Sign16(projectile_x_pos[shot] - 84))
            return;
        GameCode.KillProjectile((ushort)(shot * 2));
        FlashFrames(i) = 8;
        if (++cinematicspr_goto_timer[i] != 4)
            return;
        cinematicspr_goto_timer[i] = 0;
        SetPreInstr(i, Fn.CinematicFunction_Intro_Func39);
        for (ushort n = 0; n < 3; n++)
            SpawnSprite(MotherBrainBlast2, n);
        for (ushort n = 0; n < 5; n++)
            SpawnSprite(MotherBrainBlast, n);
    }

    private static void ExplodeMotherBrain(int i)  // 0x8BB80F
    {
        FlashMotherBrain(i);
        ShakeScene();
        if (!Sign16(++cinematicspr_goto_timer[i] - 128))
            SetProgram(i, MotherBrainDies);
    }

    private static void FlashMotherBrain(int i)  // 0x8BB846
    {
        if (FlashFrames(i) == 0)
            return;
        var colors = new Span<ushort>(palette_buffer + 240, 16);
        if ((FlashFrames(i) & 1) != 0)
            new Span<ushort>((ushort*)RomPtr(IntroPalette) + 240, 16).CopyTo(colors);
        else
            colors.Fill(0x7FFF);
        --FlashFrames(i);
    }

    private static void ShakeScene() => cinematic_var10 += (ushort)((cinematic_var12 & 1) != 0 ? -4 : 4);  // 0x8BB877

    private static bool MotherBrainIsDying => cinematicspr_preinstr_func[0] == Low(Fn.CinematicFunction_Intro_Func39);

    private static void MoveRinkaToSamus(int i)  // 0x8BB8D8
    {
        Move(i, 0x8000, 0x8000);
        if (Sign16(SpriteX[i] + 8 - (samus_x_pos - 5)))
        {
            if (!MotherBrainIsDying)
                return;
        }
        else
        {
            samus_invincibility_timer = 11;
            samus_knockback_timer = 11;
            knockback_x_dir = 1;
        }
        SetProgram(i, Gone);
    }

    private static void MoveRinka(int i)  // 0x8BB93B
    {
        bool left = (cinematicspr_goto_timer[i] & 1) != 0;
        Move(i, left ? -0x8000 : 0x8000, 0x8000);
        if (Sign16(SpriteY[i] - 16) || !Sign16(SpriteY[i] - 208) || MotherBrainIsDying)
            SetProgram(i, Gone);
    }

    // The Metroid's egg. In the pieces' goto_timer: which piece, and in the high byte how far it is in its fall

    private static void MoveShell(int i)  // 0x8BA994
    {
        ref ushort state = ref cinematicspr_goto_timer[i];
        Move(i, RomSpeed(0xA9EA, (byte)state), RomSpeed(0xAA02, state >> 8));
        if (Sign16(SpriteY[i] - 168))
            state += 0x100;
        else
            SetProgram(i, Gone);
    }

    private static void MoveDrop(int i)  // 0x8BAAB3
    {
        ref ushort state = ref cinematicspr_goto_timer[i];
        Move(i, RomSpeed(0xAB35, (byte)state), RomSpeed((state & 1) != 0 ? 0xAB49 : 0xAC41, state >> 8));
        if (Sign16(SpriteY[i] - 168))
        {
            state += 0x100;
            return;
        }
        SetProgram(i, DripLands);
        SetPreInstr(i, Fn.CinematicFunction_nullsub_116);
    }

    private static void RaiseMetroid(int i)  // 0x8BBA73
    {
        if (SpriteY[i] == 145)
        {
            for (ushort n = 0; n < 4; n++)
                SpawnSprite(EggDrip, n);
            Sound.QueueSfx3_Max6(0x23);
        }
        Accelerate(ref MetroidSpeedY, samus_y_pos - 32 - SpriteY[i], 544);
        Move(i, 0, (short)MetroidSpeedY << 8);
        if (Sign16(MetroidSpeedY))
            return;
        MetroidSpeedX = 128;   // for now, a number of frames
        SetPreInstr(i, Fn.CinematicFunction_Intro_Func52);
    }

    private static void HoldMetroid(int i)  // 0x8BBB0D
    {
        --MetroidSpeedX;
        if (MetroidSpeedX != 0 && !Sign16(MetroidSpeedX))
            return;
        SetPreInstr(i, Fn.CinematicFunction_Intro_Func53);
        MetroidSpeedX = 0;
        MetroidSpeedY = 0;
        cinematicspr_goto_timer[i] = 0;
    }

    private static void FollowSamus(int i)  // 0x8BBB24
    {
        if (SceneFramesLeft == 0)
        {
            SetProgram(i, Gone);
            SamusInScene = 0;
            return;
        }
        if (Sign16(cinematicspr_goto_timer[i] - 128) && (++cinematicspr_goto_timer[i] & 0x3F) == 0)
            Sound.QueueSfx3_Max6(0x23);
        Accelerate(ref MetroidSpeedX, samus_x_pos - SpriteX[i], 640);
        SamusInScene = (ushort)(Sign16(MetroidSpeedX) ? 1 : 0xffff);   // it goes round Samus
        Move(i, (short)MetroidSpeedX << 8, 0);
        Accelerate(ref MetroidSpeedY, samus_y_pos - 8 - SpriteY[i], 544);
        Move(i, 0, (short)MetroidSpeedY << 8);
    }

    private static void Accelerate(ref ushort speed, int distance, int limit)
    {
        if (Sign16(distance))
        {
            if (!Sign16(speed + limit - 1))
                speed -= 32;
        }
        else if (Sign16(speed - limit))
            speed += 32;
    }

    // The scientists: the picture moves a little, and they with it

    private static void ScrollScientists1(int i)  // 0x8BAD68
    {
        if (SceneFramesLeft == 0)
            SetProgram(i, Gone);
        else if ((FramesLeft & 3) == 0 && cinematic_var8 != 0)
        {
            --cinematic_var8;
            ++SpriteX[i];
        }
    }

    private static void ScrollScientists2(int i)  // 0x8BADA6
    {
        if (SceneFramesLeft == 0)
            SetProgram(i, Gone);
        else if ((FramesLeft & 3) == 0 && Sign16(cinematic_var10 - 8))
        {
            ++cinematic_var10;
            --SpriteY[i];
        }
    }

    // The flight

    /// <summary>The stars, and the ship with them.</summary>
    private static void MoveStarsAndShip(int i)  // 0x8BBEB5
    {
        if (cinematic_function != Low(Fn.CinematicFunction_Intro_Func56))
            return;
        cinematicspr_goto_timer[i] += 128;
        int speed = (short)cinematicspr_goto_timer[i] << 8;
        Move(i, speed, speed);
        AddToHiLo(ref cinematic_var8, ref cinematic_var7, speed);
        AddToHiLo(ref cinematic_var10, ref cinematic_var9, speed);
    }
}
