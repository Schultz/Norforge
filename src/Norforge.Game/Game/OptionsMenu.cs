using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The options before a game: text, buttons, special settings (bank 82).</summary>
/// <remarks>
/// game_options_screen_index is the page and what it does; menu_option_index the line. The cursor, the pages' titles and
/// their borders are sprite objects with programs in the ROM, as the title has.
/// </remarks>
public static unsafe class OptionsMenu
{
    // game_options_screen_index
    private const ushort Options = 3, StartGame = 4, DissolveOutStep = 5, DissolveInStep = 6, Controller = 7, Special = 8;
    private const ushort ScrollDown = 9, ScrollUp = 10, BackToSaves = 11, FadeOutToStart = 12;

    // Sprite objects, in bank 82
    private const ushort Cursor = 0xF4B8, TitleOptions = 0xF4C4, TitleController = 0xF4CA, TitleSpecial = 0xF4D0, ObjectF4D6 = 0xF4D6;
    private const ushort EndProgram = 0xF4B6;

    // The unpacked pages, in words of custom_background
    private const int PageOptions = 5375, PageControllerEnglish = 6399, PageControllerJapanese = 7423;
    private const int PageSpecialEnglish = 8447, PageSpecialJapanese = 9471;

    /// <summary>The page of text, 32 by 32 tiles.</summary>
    private static ushort* Page => (ushort*)(g_ram + 0x3000);

    public static void GameState_2_GameOptionsMenu()  // 0x82EB9F
    {
        switch (game_options_screen_index)
        {
            case 0: FadeOutSaves(); break;
            case 1: Load(); break;
            case 2: FadeIn(); break;
            case Options: OptionsPage(); break;
            case StartGame: Start(); break;
            case DissolveOutStep: DissolveOut(); break;
            case DissolveInStep: DissolveIn(); break;
            case Controller: ControllerPage(); break;
            case Special: SpecialPage(); break;
            case ScrollDown: Scroll(2, until: 32); break;
            case ScrollUp: Scroll(-2, until: 0); break;
            case BackToSaves: FadeOutToSaves(); break;
            case FadeOutToStart: FadeOutToGame(); break;
            default: throw new InvalidOperationException($"game_options_screen_index is {game_options_screen_index}");
        }
        HandleObjects();
        DrawObjects();
        if (!Sign16(game_options_screen_index - 2))
            Nmi.QueueCopyToVram(0x7e3000, 0x5000, 0x800);
    }

    // ---- In and out ----

    private static bool FadedOut()
    {
        Screen.FadeOut();
        if (reg_INIDISP != 0x80)
            return false;
        Nmi.EnableNMI();
        Screen.ResetFade();
        return true;
    }

    private static void FadeOutSaves()  // 0x82EBDB
    {
        if (FadedOut())
            ++game_options_screen_index;
        else if (reg_INIDISP == 14 && (reg_TS & 4) == 0)
            CreateObject(ObjectF4D6, reg_TS);
    }

    private static void Load()  // 0x82EC11
    {
        reg_BG12NBA = 0;
        reg_TM = 0x13;
        reg_TS = 0;
        reg_TMW = 0;
        reg_TSW = 0;
        next_gameplay_CGWSEL = 0;
        next_gameplay_CGADSUB = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        Nmi.CopyToVram(0x8edc00, 0x5800, 0x800);   // Zebes and the stars
        reg_BG1HOFS = reg_BG1VOFS = 0;
        reg_BG2HOFS = reg_BG2VOFS = 0;
        debug_invincibility = 0;
        Menu.LoadPalettes();
        Decompress.ToMem(0x978DF4, g_ram + 0x1c000);
        Decompress.ToMem(0x978FCD, g_ram + 0x1c800);
        Decompress.ToMem(0x9791C4, g_ram + 0x1d000);
        Decompress.ToMem(0x97938D, g_ram + 0x1d800);
        Decompress.ToMem(0x97953A, g_ram + 0x1e000);
        ShowPage(PageOptions);
        menu_option_index = 0;
        new Span<ushort>(optionsmenu_cur_data, 8).Clear();
        new Span<ushort>(optionsmenu_instr_ptr, 8).Clear();
        CreateObject(Cursor, 0);
        CreateObject(TitleOptions, 0);
        ++game_options_screen_index;
        ShowLanguage();
    }

    private static void FadeIn()  // 0x82ECE4
    {
        Screen.FadeIn();
        if (reg_INIDISP != 15)
            return;
        Screen.ResetFade();
        ++game_options_screen_index;
    }

    private static void FadeOutToSaves()  // 0x82EE6A
    {
        if (!FadedOut())
            return;
        game_state = 4;
        menu_index = 0;
        game_options_screen_index = 0;
    }

    private static void FadeOutToGame()  // 0x82EE92
    {
        if (FadedOut())
            game_options_screen_index = StartGame;
    }

    private static void Start()  // 0x82EEB4
    {
        game_options_screen_index = 0;
        if (enable_debug != 0 && !HeldL)
        {
            game_state = 5;
            if (loading_game_state != 5)
            {
                loading_game_state = 5;
                SaveFile.SaveToSram(selected_save_slot);
            }
        }
        else if (loading_game_state != 0)
        {
            game_state = loading_game_state;   // where the save was made: 5 on Zebes, 31 on Ceres, 34 as it explodes
            if (loading_game_state == 34)
                cinematic_function = Low(Fn.CinematicFunctionBlackoutFromCeres);
            menu_option_index = 0;
        }
        else
        {
            game_state = 30;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Initial);
            menu_option_index = 0;
            Screen.ResetFade();
        }
    }

    private static bool HeldL => (joypad1_lastkeys & (ushort)Button.L) != 0;

    // ---- From page to page: menu_option_index is the line chosen on the first page, or 0 to go back to it ----

    private static void StartDissolve()  // 0x82EE55
    {
        reg_MOSAIC = 3;
        Screen.ResetFade();
        game_options_screen_index = DissolveOutStep;
    }

    private static void DissolveOut()  // 0x82EF18
    {
        bool dark = FadedOut();
        if (reg_MOSAIC != 0xF3)
            reg_MOSAIC += 0x10;
        if (!dark)
            return;
        reg_BG1VOFS = 0;
        ++game_options_screen_index;
        bool japanese = japanese_text_flag != 0;
        if (menu_option_index == 0)
        {
            ShowPage(PageOptions);
            ShowLanguage();
            CreateObject(TitleOptions, 0);
        }
        else if ((menu_option_index & 4) != 0)
        {
            ShowPage(japanese ? PageSpecialJapanese : PageSpecialEnglish);
            ShowSpecialSetting(0);
            ShowSpecialSetting(1);
            menu_option_index = 4;
            CreateObject(TitleSpecial, 4);
        }
        else
        {
            ShowPage(japanese ? PageControllerJapanese : PageControllerEnglish);
            CreateObject(TitleController, Page[0]);
            ReadButtons();
            ShowButtons();
        }
    }

    private static void DissolveIn()  // 0x82EFDB
    {
        Screen.FadeIn();
        if (reg_MOSAIC != 3)
            reg_MOSAIC -= 0x10;
        if (reg_INIDISP != 15)
            return;
        reg_MOSAIC = 0;
        Screen.ResetFade();
        game_options_screen_index = menu_option_index == 0 ? Options : (menu_option_index & 4) != 0 ? Special : Controller;
        menu_option_index = 0;
    }

    private static void ShowPage(int page) =>
        new Span<ushort>(custom_background + page, 0x400).CopyTo(new Span<ushort>(Page, 0x400));

    /// <summary>Colors of a part of a line: bright if chosen.</summary>
    private static void SetColors(bool chosen, int at, int size)  // 0x82ED28
    {
        for (int i = at / 2; i < (at + size) / 2; i++)
            Page[i] = (ushort)(Page[i] & 0xE3FF | (chosen ? Menu.Bright : Menu.Dim));
    }

    // ---- The first page: start, English, Japanese, buttons, special settings ----

    private static void MoveLine(int lines)
    {
        int step = Joypad.Pressed(Button.Up) ? -1 : Joypad.Pressed(Button.Down) ? 1 : 0;
        if (step == 0)
            return;
        Sound.QueueSfx1_Max6(Menu.SoundMove);
        menu_option_index = (ushort)((menu_option_index + step + lines) % lines);
    }

    private static void OptionsPage()  // 0x82ED42
    {
        MoveLine(5);
        if (Joypad.Pressed(Button.B))
        {
            game_options_screen_index = BackToSaves;
            return;
        }
        if (!Joypad.Pressed(Button.A | Button.Start))
            return;
        Sound.QueueSfx1_Max6(Menu.SoundConfirm);
        switch (menu_option_index)
        {
            case 0:
                if (enable_debug != 0 && !HeldL || loading_game_state == 5)
                    game_options_screen_index = StartGame;   // the map comes up over this page
                else
                {
                    Screen.ResetFade();
                    game_options_screen_index = FadeOutToStart;
                }
                break;
            case 1 or 2:   // either line changes it to the other
                menu_option_index = 0;
                japanese_text_flag = (ushort)(japanese_text_flag == 0 ? 1 : 0);
                ShowLanguage();
                break;
            default:
                StartDissolve();
                break;
        }
    }

    private static void ShowLanguage()  // 0x82EDED
    {
        bool japanese = japanese_text_flag != 0;
        SetColors(!japanese, 0x288, 0x18);
        SetColors(!japanese, 0x2C8, 0x18);
        SetColors(japanese, 0x348, 0x32);
        SetColors(japanese, 0x388, 0x32);
    }

    // ---- Special settings: icon cancel, moon walk ----

    private static ref ushort SpecialSetting(int line) => ref *(ushort*)(g_ram + RomWord(0x82, 0xf0ae + line * 2));

    private static void SpecialPage()  // 0x82F024
    {
        MoveLine(3);
        if (Joypad.Pressed(Button.B))
        {
            Sound.QueueSfx1_Max6(Menu.SoundConfirm);
            BackToOptions();
        }
        else if (Joypad.Pressed(Button.Start | Button.Left | Button.Right | Button.A))
        {
            Sound.QueueSfx1_Max6(Menu.SoundConfirm);
            if (menu_option_index == 2)
            {
                BackToOptions();
                return;
            }
            ref ushort setting = ref SpecialSetting(menu_option_index);
            setting = (ushort)(setting == 0 ? 1 : 0);
            ShowSpecialSetting(menu_option_index);
        }
    }

    private static void BackToOptions()
    {
        menu_option_index = 0;
        StartDissolve();
    }

    private static void ShowSpecialSetting(int line)  // 0x82F0B9
    {
        bool on = SpecialSetting(line) != 0;
        int at = 0x1e0 + line * 0x180;
        SetColors(on, at, 0xC);
        SetColors(on, at + 0x40, 0xC);
        SetColors(!on, at + 0xE, 0xC);
        SetColors(!on, at + 0x4E, 0xC);
    }

    // ---- Buttons ----

    private const int Actions = 7, LineEnd = 7, LineReset = 8;
    /// <summary>Each action's button, as a place in <see cref="Choices"/>.</summary>
    private static ushort* Chosen => optionsmenu_arr11;
    private static ReadOnlySpan<ushort> Choices =>
        [(ushort)Button.X, (ushort)Button.A, (ushort)Button.B, (ushort)Button.Select, (ushort)Button.Y, (ushort)Button.L, (ushort)Button.R];
    private const int ChoiceL = 5;
    /// <summary>Shot, jump, dash, item select, item cancel, angle up, angle down.</summary>
    private static ref ushort ActionButton(int action) => ref *(ushort*)(g_ram + RomWord(0x82, 0xf54a + action * 2));

    private static void ControllerPage()  // 0x82F159
    {
        if (Joypad.Pressed(Button.Up))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            if (menu_option_index == 0)
            {
                menu_option_index = LineReset;
                game_options_screen_index = ScrollDown;
            }
            else if (--menu_option_index == LineEnd - 1)
                game_options_screen_index = ScrollUp;
        }
        else if (Joypad.Pressed(Button.Down))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            if (++menu_option_index == LineEnd)
                game_options_screen_index = ScrollDown;
            else if (menu_option_index > LineReset)
            {
                menu_option_index = 0;
                game_options_screen_index = ScrollUp;
            }
        }
        else if (joypad1_newkeys != 0)
        {
            Sound.QueueSfx1_Max6(Menu.SoundConfirm);
            bool confirm = Joypad.Pressed(Button.Start | Button.A);
            if (menu_option_index < Actions)
                ChooseButton();
            else if (confirm && menu_option_index == LineEnd)
            {
                for (int i = 0; i < Actions; i++)
                    ActionButton(i) = Choices[Chosen[i]];
                BackToOptions();
            }
            else if (confirm)
            {
                SaveFile.DefaultButtons();
                ReadButtons();
                ShowButtons();
            }
        }
        else if (joypad2_new_keys != 0 && menu_option_index == LineReset && Sign16(debug_invincibility - 16))
        {
            // The developers' code, on the second controller: 16 buttons, and Samus cannot be hurt
            ReadOnlySpan<ushort> code =
            [
                0x20, 0x20, 0x20, 0x20, 0x10, 0x10, 0x10, 0x10,   // L, R
                0x10, 0x10, 0x4000, 0x40, 0x40, 0x80, 0x80, 0x80,   // R, Y, X, A
            ];
            ushort next = code[debug_invincibility];
            debug_invincibility = (ushort)((joypad2_new_keys & next) == next ? debug_invincibility + 1 : 0);
        }
    }

    /// <summary>The button pressed is the line's; the action that had it gets the line's former one.</summary>
    private static void ChooseButton()  // 0x82F6B9
    {
        int pressed = Choices.Length - 1;
        while ((Choices[pressed] & joypad1_newkeys) == 0)
            if (--pressed < 0)
                return;
        int line = menu_option_index, other = line;
        do
            other = (other + 1) % Actions;
        while (other != line && Chosen[other] != pressed);
        ushort former = Chosen[line];
        Chosen[line] = (ushort)pressed;
        Chosen[other] = former;
        ShowButtons();
    }

    private static void ReadButtons()  // 0x82F4DC
    {
        for (int action = 0; action < Actions; action++)
        {
            int i = 0;
            while (i < Choices.Length && (ActionButton(action) & Choices[i]) == 0)
                i++;
            Chosen[action] = (ushort)(i < Choices.Length ? i : 0);
        }
    }

    private static void ShowButtons()  // 0x82F587
    {
        for (int action = 0; action < Actions; action++)
            DrawBlock(RomWord(0x82, 0xf639 + action * 2) / 2, new ReadOnlySpan<ushort>(RomPtr(0x82, RomWord(0x82, 0xf647 + Chosen[action] * 2)), 6));
        // The game only aims with L and R: with another button the action is off
        ReadOnlySpan<ushort> off = [0, 0xe, 0xe, 0x10, 0x1f, 0x1f];
        if (Chosen[5] < ChoiceL)
            DrawBlock(663, off);
        if (Chosen[6] < ChoiceL)
            DrawBlock(759, off);

        // Three tiles by two
        static void DrawBlock(int at, ReadOnlySpan<ushort> tiles)
        {
            tiles[..3].CopyTo(new Span<ushort>(Page + at, 3));
            tiles[3..].CopyTo(new Span<ushort>(Page + at + 32, 3));
        }
    }

    private static void Scroll(int step, int until)  // 0x82F271, 0x82F285
    {
        reg_BG1VOFS = (ushort)(reg_BG1VOFS + step);
        if (reg_BG1VOFS == until)
            game_options_screen_index = Controller;
    }

    // ---- Sprite objects: eight, each with a program ----

    private static ushort* PreInstr => optionsmenu_arr1;
    private static ushort* Repeats => optionsmenu_arr5;
    private static ushort* X => optionsmenu_arr8;
    private static ushort* Y => optionsmenu_arr9;
    private static ushort* Tiles => optionsmenu_arr10;

    private static void CreateObject(ushort definition, ushort parameter)
    {
        options_menu_init_param = parameter;
        for (int i = 7; i >= 0; i--)
        {
            if (optionsmenu_instr_ptr[i] != 0)
                continue;
            PreInstr[i] = RomWord(0x82, definition + 2);
            optionsmenu_instr_ptr[i] = RomWord(0x82, definition + 4);
            optionsmenu_instr_timer[i] = 1;
            optionsmenu_cur_data[i] = 0;
            Repeats[i] = 0;
            optionsmenu_arr6[i] = 0;
            optionsmenu_arr7[i] = 0;
            (X[i], Y[i]) = (0x820000u | RomWord(0x82, definition)) switch
            {
                0x82F296 => ((ushort)24, (ushort)56),
                0x82F34B => ((ushort)124, (ushort)16),
                0x82F353 => ((ushort)132, (ushort)16),
                0x82F35B or 0x82F363 => ((ushort)128, (ushort)16),
                0x82F419 => ((ushort)216, (ushort)16),
                var ea => throw new InvalidOperationException($"no such options object: {ea:X6}"),
            };
            Tiles[i] = 0xE00;
            return;
        }
    }

    private static void HandleObjects()  // 0x828C11
    {
        for (int i = 7; i >= 0; i--)
        {
            optionsmenu_index = (ushort)(i * 2);
            if (optionsmenu_instr_ptr[i] != 0)
                RunObject(i);
        }
    }

    private static void RunObject(int i)  // 0x828C2B
    {
        CallPreInstr(0x820000u | PreInstr[i], i);
        if (optionsmenu_instr_timer[i]-- != 1)
            return;
        ushort at = optionsmenu_instr_ptr[i];
        while (Sign16(RomWord(0x82, at)))
            if ((at = CallInstr(0x820000u | RomWord(0x82, at), i, (ushort)(at + 2))) == 0)
                return;
        optionsmenu_instr_timer[i] = RomWord(0x82, at);
        optionsmenu_cur_data[i] = RomWord(0x82, at + 2);
        optionsmenu_instr_ptr[i] = (ushort)(at + 4);
    }

    /// <summary>Where the program goes on; 0: not in this frame.</summary>
    private static ushort CallInstr(uint ea, int i, ushort at)
    {
        switch (ea)
        {
            case 0x828C5A:   // end
                optionsmenu_cur_data[i] = 0;
                optionsmenu_instr_ptr[i] = 0;
                return 0;
            case 0x828C64:   // stay here
                optionsmenu_instr_ptr[i] = (ushort)(at - 2);
                return 0;
            case 0x828C6E:
                PreInstr[i] = RomWord(0x82, at);
                return (ushort)(at + 2);
            case 0x828C79:
                PreInstr[i] = Low(Fn.locret_828C81);
                return at;
            case 0x828C82:
                return RomWord(0x82, at);
            case 0x828C89:   // again, so many times
                return Repeats[i]-- == 1 ? (ushort)(at + 2) : RomWord(0x82, at);
            case 0x828C93:
                Repeats[i] = RomWord(0x82, at);
                return (ushort)(at + 2);
            default:
                throw new InvalidOperationException($"no such options instruction: {ea:X6}");
        }
    }

    private static void CallPreInstr(uint ea, int i)
    {
        bool dark = game_options_screen_index == DissolveInStep && reg_INIDISP == 0x80;   // the page has changed
        switch (ea)
        {
            case Fn.OptionsPreInstr_nullsub_57 or Fn.locret_828C81:
                return;
            case Fn.OptionsPreInstr_F2A9:   // the cursor
                if (game_state != 2)
                    End();
                else if (RomWord(0x82, 0xf2ed + game_options_screen_index * 2) is var lines and not 0)
                {
                    X[i] = RomWord(0x82, lines + menu_option_index * 4);
                    Y[i] = RomWord(0x82, lines + menu_option_index * 4 + 2);
                }
                else
                    (X[i], Y[i]) = (384, 16);   // out of the picture
                return;
            case Fn.OptionsPreInstr_F376:
                if (game_state != 2 || dark)
                    End();
                return;
            case Fn.OptionsPreInstr_F3A0:   // scrolls with the buttons' page
                if (dark)
                    End();
                else if (game_options_screen_index == ScrollDown)
                    Y[i] -= 2;
                else if (game_options_screen_index == ScrollUp)
                    Y[i] += 2;
                return;
            case Fn.OptionsPreInstr_F3E2:
                if (dark)
                    End();
                return;
            case 0x82F404:   // the C leaves it out of its list, though it has the function
                if (game_options_screen_index == 1)
                    End();
                return;
            case Fn.OptionsPreInstr_F42C:
                if (game_state != 2)
                    End();
                return;
            default:
                throw new InvalidOperationException($"no such options object's code: {ea:X6}");
        }

        void End()
        {
            optionsmenu_instr_timer[i] = 1;
            optionsmenu_instr_ptr[i] = EndProgram;
        }
    }

    private static void DrawObjects()  // 0x828CA1
    {
        for (int i = 7; i >= 0; i--)
            if (optionsmenu_cur_data[i] != 0)
                Sprites.DrawSpritemap(0x82, optionsmenu_cur_data[i], X[i], Y[i], Tiles[i]);
    }
}
