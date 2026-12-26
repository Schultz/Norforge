using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The three saves: choosing, copying and clearing one (bank 81).</summary>
/// <remarks>menu_index is the step the menu is at; most steps go on to the next, or by so many up or down.</remarks>
public static unsafe class FileSelect
{
    // Texts, in bank 81
    private const ushort SamusData = 0xB40A, SamusA = 0xB436, Energy = 0xB496, Time = 0xB4A0, Colon = 0xB4A8, NoData = 0xB4AC;
    private const ushort DataCopy = 0xB4C4, DataClear = 0xB4D8, Exit = 0xB4EE, DataCopyMode = 0xB4F8, DataClearMode = 0xB534;
    private const ushort CopyWhichData = 0xB574, CopySamusToWhere = 0xB596, CopySamusToSamus = 0xB5C8, IsThisOk = 0xB602;
    private const ushort Yes = 0xB61A, No = 0xB62A, CopyCompleted = 0xB63A, ClearWhichData = 0xB65A, ClearSamusA = 0xB69A, DataCleared = 0xB6DA;
    private const int NameLength = 0x20;   // in bytes, of SAMUS A to C
    private const ushort Digit0 = 0x2060, LetterA = 0x206A;

    // The lines of the main page after the three saves
    private const int LineCopy = 3, LineClear = 4, LineExit = 5;
    private const int StepExit = 33;

    /// <summary>In copying and clearing: the line the missile is at (3: exit; when asked if sure, 0: yes, 1: no).</summary>
    private static ref ushort Line => ref eproj_id[15];
    private static ref ushort Source => ref eproj_id[16];
    private static ref ushort Destination => ref eproj_id[17];
    /// <summary>For the colors that run along the arrow.</summary>
    private static ref ushort ArrowTimer => ref eproj_unk198F;

    private static bool HasData(int slot) => (nonempty_save_slots >> slot & 1) != 0;

    public static void GameState_4_FileSelectMenus()  // 0x8289E5
    {
        switch (menu_index)
        {
            case 0: FadeOutAndLoad(); break;
            case 1: LoadBackground(); break;
            case 2: selected_save_slot = SaveFile.LastSlot; ShowMain(); break;
            case 3: FadeInToMain(); break;
            case 4: Main(); break;
            case 5 or 19: Menu.DrawMissile(); DissolveOut(); break;
            case 6: ++menu_index; ShowCopy(); break;
            case 7 or 21: DissolveIn(); break;
            case 8: ChooseSource(Menu.DrawBorderCopy, toExit: 7, exitSounds: 1); break;
            case 9: ShowDestinations(); break;
            case 10: ChooseDestination(); break;
            case 11: AskCopy(); break;
            case 12: ConfirmCopy(); break;
            case 13: Copy(); break;
            case 14: CopyDone(); break;
            case 15 or 27: DissolveOut(); break;
            case 16 or 28: ShowMain(); break;
            case 17 or 29: PointAtSelectedSlot(); DissolveIn(); break;
            case 18: menu_index -= 14; break;
            case 20: Menu.DrawBorderClear(); ++menu_index; ShowClear(); break;
            case 22: ChooseSource(Menu.DrawBorderClear, toExit: 5, exitSounds: 2); break;
            case 23: AskClear(); break;
            case 24: ConfirmClear(); break;
            case 25: Clear(); break;
            case 26: ClearDone(); break;
            case 30: Menu.DrawBorderSamusData(); menu_index -= 26; break;
            case 31: TurnHelmet(); break;
            case 32: FadeOutToOptions(); break;
            case StepExit: FadeOutToTitle(); break;
            default: throw new InvalidOperationException($"menu_index is {menu_index}");
        }
    }

    // ---- The main page ----

    private static void FadeOutAndLoad()  // 0x81944E
    {
        Screen.FadeOut();
        if (Screen.Brightness != 0)
            return;
        Screen.Off();
        Sound.QueueSfx3_Max6(1);
        Hdma.DisableHdmaObjects();
        Hdma.Clear();
        ++menu_index;
        Menu.MapVram();
        Menu.LoadTiles();
        reg_BG1HOFS = reg_BG2HOFS = reg_BG3HOFS = 0;
        reg_BG1VOFS = reg_BG2VOFS = reg_BG3VOFS = 0;
        Menu.LoadPalettes();
    }

    private static void LoadBackground()  // 0x819E93
    {
        new Span<ushort>(RomPtr(0x8edc00), 0x400).CopyTo(new Span<ushort>(Menu.Page, 0x400));   // Zebes and the stars
        Menu.QueuePage(reg_BG2SC);
        ++menu_index;
        Menu.Timer[Menu.Missile] = 1;
        Menu.Frame[Menu.Missile] = 0;
    }

    private static void ShowMain()  // 0x819EF3
    {
        Menu.ClearPage();
        Menu.TextColors = Menu.Bright;
        Menu.Text(0x56, SamusData);
        int good = 0;
        for (int slot = 0; slot < 3; slot++)
        {
            int at = 0x146 + slot * 0x140;
            Menu.TextColors = Menu.Bright;
            Menu.Text(at, (ushort)(SamusA + slot * NameLength));
            bool empty = SaveFile.LoadFromSram(slot);
            if (!empty)
                good |= 1 << slot;
            DrawEnergy(empty, at + 0x16);
            DrawTime(empty, slot == 2 ? 0x434 : at + 0x6E);
            Menu.Text(at + 0x30, Time);
        }
        nonempty_save_slots = (ushort)good;
        if (good != 0)
        {
            Menu.Text(0x508, DataCopy);
            Menu.Text(0x5C8, DataClear);
        }
        Menu.Text(0x688, Exit);
        Menu.QueuePage(reg_BG1SC);

        new Span<ushort>(Menu.Timer, 5).Clear();
        new Span<ushort>(eproj_id, 18).Clear();
        Menu.Timer[Menu.Missile] = 1;
        for (int slot = 0; slot < 3; slot++)
        {
            Menu.X[Menu.HelmetA + slot] = 100;
            Menu.Y[Menu.HelmetA + slot] = (ushort)(47 + slot * 40);
        }
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        Screen.On();
        ++menu_index;
    }

    private static void FadeInToMain()  // 0x81A058
    {
        DrawStillHelmets();
        PointAtSelectedSlot();
        Menu.DrawMissile();
        Menu.DrawBorderSamusData();
        Screen.FadeIn();
        if (Screen.Brightness == 15)
            ++menu_index;
    }

    private static void Main()  // 0x81A1C2
    {
        Menu.DrawBorderSamusData();
        Menu.DrawMissile();
        DrawHelmets();
        if (Joypad.Pressed(Button.Start | Button.A))
        {
            switch (selected_save_slot)
            {
                case LineCopy: ToPage(1); break;
                case LineClear: ToPage(15); break;
                case LineExit: menu_index = StepExit; break;
                default: SelectSlot(); break;
            }
            return;
        }
        if (Joypad.Pressed(Button.Up | Button.Down))
        {
            selected_save_slot = Joypad.Pressed(Button.Up) ? LineAbove(selected_save_slot) : LineBelow(selected_save_slot);
            Sound.QueueSfx1_Max6(Menu.SoundMove);
        }
        else if (Joypad.Pressed(Button.B))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            menu_index = StepExit;
            Sound.QueueSfx1_Max6(Menu.SoundMove);
        }
        PointAtSelectedSlot();

        static void ToPage(ushort steps)
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            menu_index += steps;
            reg_MOSAIC = (byte)(reg_MOSAIC & 0x0C | 3);
        }
    }

    // With no save there is nothing to copy or clear: those lines are left out

    private static ushort LineAbove(ushort line) =>
        line == 0 ? (ushort)LineExit : nonempty_save_slots == 0 && line == LineExit ? (ushort)2 : (ushort)(line - 1);
    private static ushort LineBelow(ushort line) =>
        line == LineExit ? (ushort)0 : nonempty_save_slots == 0 && line == 2 ? (ushort)LineExit : (ushort)(line + 1);

    private static void SelectSlot()
    {
        Sound.QueueSfx1_Max6(0x2A);
        menu_index += 27;
        Menu.Timer[Menu.HelmetA + selected_save_slot] = 1;
        SaveFile.LastSlot = selected_save_slot;
        if (SaveFile.LoadFromSram(selected_save_slot))
        {
            SaveFile.New();
            has_area_map = 0;
        }
        else
            SaveFile.LoadExploredMap();
        PointAtSelectedSlot();
    }

    private static void PointAtSelectedSlot()
    {
        ReadOnlySpan<byte> y = [0x30, 0x58, 0x80, 0xa3, 0xbb, 0xd3];
        PointAt(0xe, y[selected_save_slot]);
    }

    private static void PointAt(ushort x, ushort y)
    {
        Menu.Y[Menu.Missile] = y;
        Menu.X[Menu.Missile] = x;
    }

    private static void TurnHelmet()  // 0x819D77
    {
        Menu.DrawMissile();
        Menu.DrawBorderSamusData();
        DrawHelmets();
        bool turned = false;
        for (int i = Menu.HelmetA; i < Menu.HelmetA + 3; i++)
            turned |= Menu.Frame[i] == 7 && Menu.Timer[i] == 0;
        if (turned || Joypad.Pressed(Button.Start | Button.A))
            ++menu_index;
    }

    private static void DrawHelmets()
    {
        for (int slot = 0; slot < 3; slot++)
            Menu.DrawHelmet(Menu.HelmetA + slot);
    }

    private static void DrawStillHelmets()  // 0x819DC3
    {
        for (int slot = 0; slot < 3; slot++)
        {
            Menu.Timer[Menu.HelmetA + slot] = 0;
            Menu.DrawHelmet(Menu.HelmetA + slot);
        }
    }

    private static void FadeOutToOptions()  // 0x8194A3
    {
        Menu.DrawMissile();
        Menu.DrawBorderSamusData();
        DrawStillHelmets();
        Screen.FadeOut();
        if (Screen.Brightness != 0)
            return;
        game_state = 2;
        menu_index = 0;
        new Span<ushort>(Menu.Timer, 24).Clear();
    }

    private static void FadeOutToTitle()  // 0x8194D5
    {
        Menu.DrawBorderSamusData();
        DrawStillHelmets();
        Screen.FadeOut();
        if (Screen.Brightness == 0)
            GameLoop.SoftReset();
    }

    // ---- From page to page: the picture turns to larger and larger blocks as it darkens ----

    private static void DissolveOut()  // 0x8194F4
    {
        Screen.FadeOut();
        SetMosaic();
        if (Screen.Brightness != 0)
            return;
        Screen.Off();
        ++menu_index;
    }

    private static void DissolveIn()  // 0x819532
    {
        Menu.DrawMissile();
        Screen.FadeIn();
        SetMosaic();
        if (Screen.Brightness == 15)
            ++menu_index;
    }

    private static void SetMosaic() => reg_MOSAIC = (byte)(reg_MOSAIC & 0x0F | (15 - Screen.Brightness) << 4);

    // ---- A save's line: energy and time ----

    private static void DrawSlots(Func<int, bool> bright)
    {
        for (int slot = 0; slot < 3; slot++)
        {
            SaveFile.LoadFromSram(slot);
            Menu.TextColors = bright(slot) ? Menu.Bright : Menu.Dim;
            int at = 0x208 + slot * 0x100;
            DrawEnergy(!HasData(slot), at + 0x10);
            DrawTime(!HasData(slot), at + 0x6A);
            Menu.Text(at + 0x2C, Time);
            Menu.Text(at, (ushort)(SamusA + slot * NameLength));
        }
        Menu.QueuePage(reg_BG1SC);
    }

    private static void DrawEnergy(bool empty, int at)  // 0x81A087
    {
        int tile = at >> 1;
        if (empty)
        {
            Menu.FillPage(tile, 32 - tile % 32);
            Menu.Text(at + 64, NoData);
            return;
        }
        Menu.Text(at, Energy);
        // The tanks: seven, then the others in the line above
        int full = samus_health / 100, left = samus_health % 100;
        int tank = tile + 4 + 32;
        for (int i = 0; i < samus_max_health / 100; i++)
        {
            Menu.Page[tank++] = (ushort)(Menu.TextColors | (i < full ? 152 : 153));
            if (i >= 6 && (i - 6) % 8 == 0)
                tank -= 39;
        }
        Number(tile + 33, left);
    }

    private static void DrawTime(bool empty, int at)  // 0x81A14E
    {
        if (empty)
            return;
        Number(at >> 1, game_time_hours);
        Menu.Text(at + 4, Colon);
        Number((at >> 1) + 3, game_time_minutes);
    }

    private static void Number(int tile, int value)
    {
        Menu.Page[tile] = (ushort)(Menu.TextColors | value / 10 + Digit0);
        Menu.Page[tile + 1] = (ushort)(Menu.TextColors | value % 10 + Digit0);
    }

    // ---- Copying and clearing: which save ----

    private static void ShowCopy()  // 0x819566
    {
        ShowSources(0x52, DataCopyMode, 0x150, CopyWhichData);
        Destination = 0;
    }

    private static void ShowClear() => ShowSources(0x50, DataClearMode, 0x140, ClearWhichData);  // 0x819B3C

    private static void ShowSources(int titleAt, ushort title, int questionAt, ushort question)
    {
        Menu.ClearPage();
        Menu.TextColors = Menu.Bright;
        Menu.Text(titleAt, title);
        Menu.Text(questionAt, question);
        Menu.Text(0x688, Exit);
        DrawSlots(HasData);
        Source = 0;
        Line = 0;
        while (Line < 3 && !HasData(Line))
            ++Line;
        PointAtLine(211);
    }

    private static void PointAtLine(ushort exitY) => PointAt(22, Line == 3 ? exitY : (ushort)(72 + Line * 32));  // 0x81975E

    private static void ChooseSource(Action drawBorder, ushort toExit, int exitSounds)  // 0x8196C5, 0x819B64
    {
        drawBorder();
        Menu.DrawMissile();
        if (Joypad.Pressed(Button.Start | Button.A))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            if (Line != 3)
            {
                Source = Line;
                ++menu_index;
                return;
            }
            if (exitSounds == 2)
                Sound.QueueSfx1_Max6(Menu.SoundMove);
            menu_index += toExit;
            return;
        }
        if (Joypad.Pressed(Button.B))
        {
            menu_index += toExit;
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            return;
        }
        if (MoveLine(HasData))
            Sound.QueueSfx1_Max6(Menu.SoundMove);
        PointAtLine(211);
    }

    /// <summary>Up or down to the next save that can be chosen, or the exit.</summary>
    private static bool MoveLine(Func<int, bool> canChoose)
    {
        int step = Joypad.Pressed(Button.Up) ? -1 : Joypad.Pressed(Button.Down) ? 1 : 0;
        if (step == 0)
            return false;
        for (int line = Line + step; line is >= 0 and <= 3; line += step)
        {
            if (line == 3 || canChoose(line))
            {
                Line = (ushort)line;
                return true;
            }
        }
        return false;
    }

    // ---- Copying ----

    private static void ShowDestinations()  // 0x81977A, 0x819799
    {
        Menu.DrawBorderCopy();
        Menu.ClearPage();
        Menu.TextColors = Menu.Bright;
        Menu.Text(0x52, DataCopyMode);
        Menu.Text(0x148, CopySamusToWhere);
        Menu.Page[176] = (ushort)(LetterA + Source);
        Menu.Text(0x688, Exit);
        DrawSlots(slot => slot != Source);
        ++menu_index;
        Line = (ushort)(Source == 0 ? 1 : 0);
        PointAtLine(211);
    }

    private static void ChooseDestination()  // 0x819813
    {
        Menu.DrawBorderCopy();
        Menu.DrawMissile();
        if (Joypad.Pressed(Button.Start | Button.A))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            if (Line == 3)
            {
                menu_index += 5;
                return;
            }
            Destination = Line;
            ++menu_index;
        }
        else if (Joypad.Pressed(Button.B))
        {
            menu_index -= 2;
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            ShowCopy();
            return;
        }
        else if (Joypad.Pressed(Button.Up | Button.Down))
        {
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            MoveLine(slot => slot != Source);
        }
        PointAtLine(212);
    }

    private static void AskCopy()  // 0x8198B7
    {
        Menu.DrawBorderCopy();
        Menu.TextColors = Menu.Bright;
        Menu.Text(0x144, CopySamusToSamus);
        Menu.Page[174] = (ushort)(LetterA + Source);
        Menu.Page[187] = (ushort)(LetterA + Destination);
        AskIfSure();
        ArrowTimer = 8;
    }

    private static void ConfirmCopy()  // 0x819984
    {
        Menu.DrawBorderCopy();
        Menu.DrawMissile();
        AnimateArrow();
        if (Joypad.Pressed(Button.Up | Button.Down))
            OtherAnswer();
        else if (Joypad.Pressed(Button.B))
        {
            menu_index -= 3;
            Line = Destination;
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            return;
        }
        else if (Joypad.Pressed(Button.Start | Button.A))
        {
            Sound.QueueSfx1_Max6(Menu.SoundConfirm);
            if (Line == 0)
                ++menu_index;
            else
            {
                menu_index -= 4;
                ShowCopy();
            }
            return;
        }
        PointAtAnswer();
    }

    private static void AnimateArrow()  // 0x8199FE
    {
        if (ArrowTimer != 0 && --ArrowTimer == 0)
        {
            ArrowTimer = 4;
            ushort first = palette_buffer[145];
            for (int i = 145; i < 151; i++)
                palette_buffer[i] = palette_buffer[i + 1];
            palette_buffer[151] = first;
        }
        Menu.DrawCopyArrow(Source, Destination);
    }

    private static void Copy()  // 0x819A2C
    {
        Menu.DrawBorderCopy();
        Menu.DrawMissile();
        AnimateArrow();
        SaveFile.Copy(Source, Destination);
        ++menu_index;
        nonempty_save_slots |= (ushort)(1 << Destination);
        // Where NO DATA was, in two lines
        int noData = (4 * Destination + 9) * 32 + 12;
        Menu.FillPage(noData, 11);
        Menu.FillPage(noData - 32, 11);
        ShowDone(0x510, CopyCompleted);
    }

    private static void CopyDone()  // 0x819AFA
    {
        Menu.DrawBorderCopy();
        if (joypad1_newkeys == 0)
            return;
        Sound.QueueSfx1_Max6(Menu.SoundMove);
        ++menu_index;
        selected_save_slot = SaveFile.LastSlot;
    }

    // ---- Clearing ----

    private static void AskClear()  // 0x819C0B
    {
        Menu.DrawBorderClear();
        Menu.TextColors = Menu.Bright;
        Menu.Text(0x140, ClearSamusA);
        Menu.Page[181] = (ushort)(LetterA + Source);
        Destination = 3;   // none
        AskIfSure();
    }

    private static void ConfirmClear()  // 0x819C36
    {
        Menu.DrawBorderClear();
        Menu.DrawMissile();
        bool back = false;
        if (Joypad.Pressed(Button.Up | Button.Down))
            OtherAnswer();
        else if (Joypad.Pressed(Button.B))
            back = true;
        else if (Joypad.Pressed(Button.Start | Button.A))
        {
            Sound.QueueSfx1_Max6(Menu.SoundConfirm);
            if (Line == 0)
            {
                ++menu_index;
                return;
            }
            back = true;
        }
        if (back)
        {
            menu_index -= 2;
            Sound.QueueSfx1_Max6(Menu.SoundMove);
            ShowClear();
        }
        else
            PointAtAnswer();
    }

    private static void Clear()  // 0x819C9E
    {
        Menu.DrawBorderClear();
        SaveFile.Clear(Source);
        ++menu_index;
        SaveFile.New();
        SaveFile.LoadFromSram(Source);
        area_index = Source;   // the game's mistake: a slot is no area. Harmless here
        SaveFile.LoadExploredMap();
        nonempty_save_slots &= (ushort)~(1 << Source);
        ShowDone(0x500, DataCleared);
    }

    private static void ClearDone()  // 0x819D26
    {
        Menu.DrawBorderClear();
        if (joypad1_newkeys == 0)
            return;
        Sound.QueueSfx1_Max6(Menu.SoundMove);
        ++menu_index;
        // The first that has a game
        ushort slot = 0;
        while (slot < 3 && SaveFile.LoadFromSram(slot))
            slot++;
        selected_save_slot = slot < 3 ? slot : (ushort)0;
    }

    // ---- "Is this OK?" ----

    private static void AskIfSure()  // 0x8198ED
    {
        Menu.Text(0x514, IsThisOk);
        Menu.Text(0x59C, Yes);
        Menu.FillPage(832, 32);   // the exit's line
        Menu.Text(0x65C, No);
        DrawConcernedSlots();
        ++menu_index;
        Line = 0;
    }

    private static void ShowDone(int at, ushort text)
    {
        Menu.FillPage(640, 288);   // the question
        Menu.TextColors = Menu.Bright;
        Menu.Text(at, text);
        DrawConcernedSlots();
        Machine.WriteSaveFile();
    }

    private static void DrawConcernedSlots() => DrawSlots(slot => slot == Source || slot == Destination);  // 0x819922

    private static void OtherAnswer()
    {
        Line ^= 1;
        Sound.QueueSfx1_Max6(Menu.SoundMove);
    }

    private static void PointAtAnswer() => PointAt(94, (ushort)(Line == 0 ? 184 : 208));
}
