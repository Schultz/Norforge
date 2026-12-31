// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static ushort message_box_das0l_value;
    private static readonly ConstTable<ushort> kMsgBoxSpecialButtonTilemapOffs = Table<ushort>([
        0, 0x12a, 0x12a, 0x12c, 0x12c, 0x12c, 0, 0, 0, 0, 0, 0, 0x120, 0, 0, 0, 0, 0, 0x12a, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x858749);
    private static readonly ConstTable<ushort> kTileNumbersForButtonLetters = Table<ushort>([
        0x28e0, 0x3ce1, 0x2cf7, 0x38f8, 0x38d0, 0x38eb, 0x38f1, 0x284e,
    ], at: 0x858426);
    private static readonly ConstTable<ushort> kLargeMsgBoxTopBottomBorderTilemap = Table<ushort>([
        0xe, 0xe, 0xe, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f,
        0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x280f, 0x284e,
        0x284e, 0xe, 0xe, 0xe,
    ], at: 0x858000);
    private static readonly ConstTable<ushort> kSmallMsgBoxTopBottomBorderTilemap = Table<ushort>([
        0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e,
        0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0x284e, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe,
    ], at: 0x858040);
    private static readonly ConstTable<ushort> kSaveConfirmationSelectionTilemap = Table<ushort>([
        0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0x3c4e, 0x3c4e, 0x38cc, 0x38cd, 0x3cf8, 0x3ce4, 0x3cf2, 0x3c4e, 0x3c4e, 0x3c4e,
        0x3c4e, 0x3c4e, 0x3c4e, 0x2ced, 0x2cee, 0x3c4e, 0x3c4e, 0x3c4e, 0x3c4e, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe,
        0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0x3c4e, 0x3c4e, 0x38cc, 0x38cd, 0x3cf8, 0x3ce4, 0x3cf2, 0x3c4e, 0x3c4e, 0x3c4e,
        0x3c4e, 0x3c4e, 0x3c4e, 0x2ced, 0x2cee, 0x3c4e, 0x3c4e, 0x3c4e, 0x3c4e, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe,
        0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0x3c4e, 0x3c4e, 0x3c4e, 0x3c4e, 0x2cf8, 0x2ce4, 0x2cf2, 0x3c4e, 0x3c4e, 0x3c4e,
        0x3c4e, 0x38cc, 0x38cd, 0x3ced, 0x3cee, 0x3c4e, 0x3c4e, 0x3c4e, 0x3c4e, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe, 0xe,
    ], at: 0x859581);
    private static MsgBoxConfig* kMessageBoxDefs => (MsgBoxConfig*)RomPtr(0x85869B);

    public static void InitializePpuForMessageBoxes()  // 0x858143
    {
        save_confirmation_selection = 0;
        WriteReg(HDMAEN, 0);
        WriteReg(CGADD, 0x19);
        WriteReg(CGDATA, 0xB1);
        WriteReg(CGDATA, 0xB);
        WriteReg(CGDATA, 0x1F);
        WriteReg(CGDATA, 0);
        ram3000.msgbox.backup_of_enabled_hdma_channels = reg_HDMAEN;
        ram3000.misc.field_3E8[3] = gameplay_BG3SC;
        gameplay_BG3SC = 88;
        gameplay_TM = 23;
        gameplay_CGWSEL = 0;
        gameplay_CGADSUB = 0;
        WriteReg(COLDATA, 0x20);
        WriteReg(COLDATA, 0x40);
        WriteReg(COLDATA, 0x80);
        ReadReg(BG3HOFS);
        WriteReg(BG3HOFS, 0);
        WriteReg(BG3HOFS, 0);
        ReadReg(BG3VOFS);
        WriteReg(BG3VOFS, 0);
        WriteReg(BG3VOFS, 0);
        for (int i = 128; i >= 0; i -= 2)
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + (ushort)i) = 0;
        WriteRegWord(VMADDL, addr_unk_605880);
        ReadRegWord(RDVRAML);
        WriteRegWord(DMAP1, 0x3981);
        WriteRegWord(A1T1L, Addr16(Ptr(ref ram4000)) + 256);
        WriteRegWord(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x700);
        WriteRegWord(DAS10, 0);
        WriteRegWord(A2A1H, 0);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static void ClearMessageBoxBg3Tilemap()  // 0x8581F3
    {
        short v0;
        v0 = 1790;
        do
        {
            *(ushort*)((byte*)ram3800.cinematic_bg_tilemap + (ushort)v0) = 0xe;
            v0 -= 2;
        }
        while (v0 >= 0);
        WriteRegWord(VMADDL, addr_unk_605880);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, Addr16(Ptr(ref ram3800)));
        WriteRegWord(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x700);
        WriteRegWord(DAS10, 0);
        WriteRegWord(A2A1H, 0);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static ushort WriteMessageTilemap()  // 0x8582B8
    {
        message_box_animation_y1 = 112;
        message_box_animation_y0 = 124;
        message_box_animation_y_radius = 0;
        for (int i = 0; i != 112; ++i)
            ram3000.pause_menu_map_tilemap[i] = 0;
        ushort r0 = kMessageBoxDefs[message_box_index - 1].message_tilemap;
        ushort r9 = (ushort)(kMessageBoxDefs[message_box_index].message_tilemap - r0);
        int n = r9 >> 1;
        r9 += 128;
        message_box_das0l_value = r9;
        ushort v1 = 32;
        ushort v2 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 256] = *(ushort*)&RomPtr(0x85, r0)[v2];
            ++v1;
            v2 += 2;
        }
        while (--n != 0);
        return v1;
    }

    public static void WriteLargeMessageBoxTilemap()
    {
        for (int i_2 = 0; i_2 != 32; ++i_2)
            ram3000.pause_menu_map_tilemap[i_2 + 256] = kLargeMsgBoxTopBottomBorderTilemap[i_2];
        ushort i = WriteMessageTilemap();
        int n = 32;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[i + 256] = kLargeMsgBoxTopBottomBorderTilemap[v1 >> 1];
            v1 += 2;
            ++i;
        }
        while (--n != 0);
    }

    public static void WriteSmallMessageBoxTilemap()  // 0x858289
    {
        for (int i_2 = 0; i_2 != 32; ++i_2)
            ram3000.pause_menu_map_tilemap[i_2 + 256] = kSmallMsgBoxTopBottomBorderTilemap[i_2];
        ushort i = WriteMessageTilemap();
        int n = 32;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[i + 256] = kSmallMsgBoxTopBottomBorderTilemap[v1 >> 1];
            v1 += 2;
            ++i;
        }
        while (--n != 0);
    }

    public static void CallMsgBoxDraw(uint ea)
    {
        switch (ea)
        {
            case Fn.WriteLargeMessageBoxTilemap: WriteLargeMessageBoxTilemap(); return;
            case Fn.WriteSmallMessageBoxTilemap: WriteSmallMessageBoxTilemap(); return;
            default: Unreachable(); break;
        }
    }

    public static void MsgBoxMakeHdmaTable()
    {
        message_box_animation_y2 = (ushort)((ushort)(31488 - message_box_animation_y_radius) >> 8);
        message_box_animation_y3 = 99;
        message_box_animation_y0 = (ushort)((ushort)(message_box_animation_y_radius + 31744) >> 8);
        message_box_animation_y1 = 148;
        ushort v0 = 123;
        ushort v1 = 124;
        ushort r20 = 30;
        do
        {
            ram3000.pause_menu_map_tilemap[v0] = (ushort)(message_box_animation_y3 - message_box_animation_y2);
            --message_box_animation_y3;
            --message_box_animation_y2;
            ram3000.pause_menu_map_tilemap[v1] = (ushort)(message_box_animation_y1 - message_box_animation_y0);
            --v0;
            ++message_box_animation_y1;
            ++message_box_animation_y0;
            ++v1;
        }
        while (--r20 != 0);
        ushort v2 = (ushort)(v1 * 2);
        do
        {
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + v2) = 0;
            v2 += 2;
        }
        while ((short)(v2 - 480) < 0);
    }

    public static void SetupMessageBoxBg3YscrollHdma()  // 0x858363
    {
        *(uint*)&ram3000.menu.palette_backup_in_menu[64] = 0xe13000ffu;
        ram3000.pause_menu_map_tilemap[450] = 12542;
        ram3000.msgbox.indirect_hdma[6] = 0;
        WriteReg(DMAP6, 0x42);
        WriteReg(BBAD6, 0x12);
        WriteReg(A1T6L, 0x80);
        WriteReg(DAS6L, 0x80);
        WriteReg(A1T6H, 0x33);
        WriteReg(DAS6H, 0x33);
        WriteReg(A1B6, 0x7E);
        WriteReg(DAS60, 0x7E);
        WriteReg(A2A6L, 0);
        WriteReg(A2A6H, 0);
        WriteReg(NTRL6, 0);
        MsgBoxMakeHdmaTable();
        WriteReg(HDMAEN, 0x40);
    }

    public static void SetupPpuForActiveMessageBox(ushort r52)  // 0x85831E
    {
        SetupMessageBoxBg3YscrollHdma();
        r52 += 22528;
        WriteRegWord(VMADDL, r52);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, Addr16(Ptr(ref ram3000)) + 512);
        WriteRegWord(A1B1, 0x7E);
        WriteRegWord(DAS1L, message_box_das0l_value);
        WriteRegWord(DAS10, 0);
        WriteRegWord(A2A1H, 0);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static void DrawSpecialButtonAndSetupPpuForLargeMessageBox(ushort a)
    {
        ushort v1 = 0;
        if ((a & kButton_A) == 0)
        {
            v1 = 2;
            if ((a & 0x8000) == 0)
            {
                v1 = 4;
                if ((a & kButton_X) == 0)
                {
                    v1 = 6;
                    if ((a & kButton_Y) == 0)
                    {
                        v1 = 8;
                        if ((a & kButton_Select) == 0)
                        {
                            v1 = 10;
                            if ((a & kButton_L) == 0)
                            {
                                v1 = 12;
                                if ((a & kButton_R) == 0)
                                    v1 = 14;
                            }
                        }
                    }
                }
            }
        }
        *(ushort*)((byte*)&ram3000.pause_menu_map_tilemap[256] + kMsgBoxSpecialButtonTilemapOffs[message_box_index - 1]) = kTileNumbersForButtonLetters[v1 >> 1];
        SetupPpuForActiveMessageBox(416);
    }

    public static void DrawShootButtonAndSetupPpuForLargeMessageBox()  // 0x8583C5
    {
        DrawSpecialButtonAndSetupPpuForLargeMessageBox(button_config_shoot_x);
    }

    public static void DrawRunButtonAndSetupPpuForLargeMessageBox()  // 0x8583CC
    {
        DrawSpecialButtonAndSetupPpuForLargeMessageBox(button_config_run_b);
    }

    public static void SetupPpuForSmallMessageBox()  // 0x858436
    {
        SetupPpuForActiveMessageBox(448);
    }

    public static void SetupPpuForLargeMessageBox()  // 0x858441
    {
        SetupPpuForActiveMessageBox(416);
    }

    public static void CallMsgBoxModify(uint ea)
    {
        switch (ea)
        {
            case Fn.DrawShootButtonAndSetupPpuForLargeMessageBox: DrawShootButtonAndSetupPpuForLargeMessageBox(); return;
            case Fn.DrawRunButtonAndSetupPpuForLargeMessageBox: DrawRunButtonAndSetupPpuForLargeMessageBox(); return;
            case Fn.SetupPpuForSmallMessageBox: SetupPpuForSmallMessageBox(); return;
            case Fn.SetupPpuForLargeMessageBox: SetupPpuForLargeMessageBox(); return;
            default: Unreachable(); break;
        }
    }

    public static void InitializeMessageBox()  // 0x858241
    {
        int v0 = message_box_index - 1;
        CallMsgBoxDraw((uint)(kMessageBoxDefs[v0].draw_initial_tilemap | 0x850000));
        CallMsgBoxModify((uint)(kMessageBoxDefs[v0].modify_box_func | 0x850000));
    }

    public static void ToggleSaveConfirmationSelection()
    {
        save_confirmation_selection ^= 2;
        ushort v0 = 64;
        if (save_confirmation_selection == 2)
            v0 = 128;
        ushort v1 = 128;
        int r52 = 32;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 256] = kSaveConfirmationSelectionTilemap[v0 >> 1];
            ++v1;
            v0 += 2;
        }
        while (--r52 != 0);
        WriteRegWord(VMADDL, addr_unk_6059A0);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, Addr16(Ptr(ref ram3000)) + 512);
        WriteRegWord(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x180);
        WriteRegWord(DAS10, 0);
        WriteRegWord(A2A1H, 0);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static void RestorePpuForMessageBox()  // 0x85861A
    {
        WriteRegWord(VMADDL, addr_unk_605880);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, Addr16(Ptr(ref ram4000)) + 256);
        WriteRegWord(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x700);
        WriteRegWord(DAS10, 0);
        WriteRegWord(A2A1H, 0);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
        reg_HDMAEN = ram3000.msgbox.backup_of_enabled_hdma_channels;
        WriteReg(HDMAEN, ram3000.msgbox.backup_of_enabled_hdma_channels);
        gameplay_BG3SC = ram3000.misc.field_3E8[3];
        gameplay_TM = reg_TM;
        gameplay_CGWSEL = next_gameplay_CGWSEL;
        gameplay_CGADSUB = next_gameplay_CGADSUB;
        WriteReg(CGADD, 0x19);
        WriteReg(CGDATA, palette_buffer[25]);
        WriteReg(CGDATA, (byte)(palette_buffer[25] >> 8));
        WriteReg(CGDATA, palette_buffer[26]);
        WriteReg(CGDATA, (byte)(palette_buffer[26] >> 8));
        HdmaObjectHandler();   // sm leaves these two out
        HandleSoundEffects();
    }

    public static byte OpenMessageBox_Async()  // 0x85844C
    {
        switch (coroutine_state_4)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            default: goto end_1;
        }
        case_1_0:
        ;
        message_box_animation_y_radius = 0;
        again_2:
        ;
        case_1_1:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_4 = 1;
            return 1;
        }
        HandleMusicQueue();
        HandleSoundEffects();
        MsgBoxMakeHdmaTable();
        if (message_box_animation_y_radius == 0x1800)
            goto end_2;
        ;
        message_box_animation_y_radius += 512;
        goto again_2;
        end_2:
        ;
        end_1:
        ;
        coroutine_state_4 = 0;
        return 0;
    }

    public static byte HandleMessageBoxInteraction_Async()  // 0x85846D
    {
        switch (coroutine_state_4)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            case 2: goto case_1_2;
            case 3: goto case_1_3;
            default: goto end_1;
        }
        case_1_0:
        ;
        if (!(message_box_index == 23 || message_box_index == 28))
            goto else_4;
        save_confirmation_selection = 0;
        next_3:
        ;
        again_2:
        ;
        case_1_1:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_4 = 1;
            return 1;
        }
        HandleMusicQueue();
        HandleSoundEffects();
        ReadJoypadInputs();
        ;
        if (joypad1_newkeys == 0)
            goto again_2;
        ;
        if ((joypad1_newkeys & kButton_A) != 0)
            goto end_3;
        if ((joypad1_newkeys & kButton_B) != 0)
        {
            save_confirmation_selection = 2;
            goto GETOUT;
        }
        if ((joypad1_newkeys & (kButton_Select | kButton_Left | kButton_Right)) != 0)
        {
            ToggleSaveConfirmationSelection();
            QueueSfx1_Max6(0x37);
        }
        goto next_3;
        end_3:
        ;
        goto end_4;
        else_4:
        ;
        my_counter = 10;
        if (message_box_index != 20 && message_box_index != 21 && message_box_index != 22 && message_box_index != 24)
            my_counter = Code(0x858490, 360);
        again_5:
        ;
        case_1_2:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_4 = 2;
            return 1;
        }
        HandleMusicQueue();
        HandleSoundEffects();
        ;
        if (--my_counter != 0)
            goto again_5;
        ;
        again_6:
        ;
        case_1_3:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_4 = 3;
            return 1;
        }
        ReadJoypadInputs();
        ;
        if ((bug_fix_counter < 1 ? joypad1_newkeys : joypad1_lastkeys) == 0)
            goto again_6;
        ;
        end_4:
        ;
        GETOUT:
        ;
        end_1:
        ;
        coroutine_state_4 = 0;
        return 0;
    }

    public static byte CloseMessageBox_Async()  // 0x858589
    {
        switch (coroutine_state_4)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            default: goto end_1;
        }
        case_1_0:
        ;
        again_2:
        ;
        case_1_1:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_4 = 1;
            return 1;
        }
        HandleMusicQueue();
        HandleSoundEffects();
        MsgBoxMakeHdmaTable();
        message_box_animation_y_radius -= 512;
        ;
        if ((message_box_animation_y_radius & 0x8000) == 0)
            goto again_2;
        ;
        end_1:
        ;
        coroutine_state_4 = 0;
        return 0;
    }

    public static byte DisplayMessageBox_Async(ushort a)  // 0x858080
    {
        switch (coroutine_state_3)
        {
            case 0: goto case_1_0;
            case 2: goto case_1_1;
            case 3: goto case_1_2;
            case 4: goto case_1_3;
            case 8: goto case_1_4;
            case 5: goto case_1_5;
            case 6: goto case_1_6;
            case 7: goto case_1_7;
            default: goto end_1;
        }
        case_1_0:
        ;
        message_box_index = a;
        if (!SharedCode.Has(HackRule.SoundsGoOnAtMessage))
            CancelSoundEffects();
        InitializePpuForMessageBoxes();
        ClearMessageBoxBg3Tilemap();
        InitializeMessageBox();
        case_1_1:
        ;
        if (OpenMessageBox_Async() != 0)
        {
            coroutine_state_3 = 2;
            return 1;
        }
        case_1_2:
        ;
        if (HandleMessageBoxInteraction_Async() != 0)
        {
            coroutine_state_3 = 3;
            return 1;
        }
        case_1_3:
        ;
        if (CloseMessageBox_Async() != 0)
        {
            coroutine_state_3 = 4;
            return 1;
        }
        if (!(message_box_index == 28 && save_confirmation_selection != 2))
            goto end_3;
        message_box_index = 24;
        SaveFile.SaveAhead();   // the player's file, before this message and not after
        ClearMessageBoxBg3Tilemap();
        QueueSfx1_Max6(0x2E);
        my_counter = 160;
        again_2:
        ;
        HandleMusicQueue();
        HandleSoundEffects();
        case_1_4:
        ;
        if (WaitForNMI_NoUpdate_Async() != 0)
        {
            coroutine_state_3 = 8;
            return 1;
        }
        ;
        if (--my_counter != 0)
            goto again_2;
        ;
        InitializeMessageBox();
        case_1_5:
        ;
        if (OpenMessageBox_Async() != 0)
        {
            coroutine_state_3 = 5;
            return 1;
        }
        case_1_6:
        ;
        if (HandleMessageBoxInteraction_Async() != 0)
        {
            coroutine_state_3 = 6;
            return 1;
        }
        case_1_7:
        ;
        if (CloseMessageBox_Async() != 0)
        {
            coroutine_state_3 = 7;
            return 1;
        }
        message_box_index = 28;
        end_3:
        ;
        ClearMessageBoxBg3Tilemap();
        RestorePpuForMessageBox();
        QueueSamusMovementSfx();
        if (message_box_index == 20)
            game_state = kGameState_12_Pausing;
        end_1:
        ;
        coroutine_state_3 = 0;
        return 0;
    }

    public static int DisplayMessageBox_Poll(ushort a)
    {
        if (a == message_box_index)
        {
            message_box_index = 0;
            return save_confirmation_selection;
        }
        queued_message_box_index = a;
        return -1;
    }

    public static void DisplayMessageBox(ushort a)  // 0x858080
    {
        queued_message_box_index = a;
    }
}
