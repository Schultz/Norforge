// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> kRoomCode_SpawnCeresFallingDebris_Tab = Table<ushort>([
        0x50, 0x60, 0x70, 0x80, 0x90, 0xa0, 0xb0, 0xc0, 0xd0, 0xe0, 0xf0, 0x110, 0x130, 0x150, 0x170, 0x190,
    ], at: 0x8FE551);
    private static readonly ConstTable<short> kRoomCode_RidleyRoomShaking_X = Table<short>([
        0, 2, 2, 2, 0, -2, -2, -2,
    ], at: 0x8FE97B);
    private static readonly ConstTable<short> kRoomCode_RidleyRoomShaking_Y = Table<short>([
        -2, -2, 0, 2, 2, 2, 0, -2,
    ], at: 0x8FE98B);

    public static void RoomSetup_AfterSavingAnimals()  // 0x8F9194
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x3d, field_1 = 0x0b, field_2 = 0xbb30 });
        earthquake_type = 24;
        earthquake_timer = 0xffff;
    }

    public static void RoomSetup_AutoDestroyWallAfterEscape()  // 0x8F91A9
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x10, field_1 = 0x87, field_2 = 0xb964 });
    }

    public static void RoomSetup_TurnWallIntoShotblocks()  // 0x8F91B2
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x0a, field_2 = 0xb9ed });
    }

    public static void RoomSetup_ShakeDuringEscape()  // 0x8F91BD
    {
        earthquake_type = 6;
        earthquake_timer = 0xffff;
        FxTypeFunc_20();
    }

    public static void RoomSetup_ScrollingSkyLand()  // 0x8F91C9
    {
        FxTypeFunc_20();
    }

    public static void RoomSetup_ScrollingSkyOcean()  // 0x8F91CE
    {
        RoomSetupAsm_ScrollingSkyOcean();
    }

    public static void RoomSetup_RunStatueUnlockAnims()  // 0x8F91D7
    {
        SpawnAnimtiles(addr_kAnimtiles_TourianStatue_Kraid);
        SpawnAnimtiles(addr_kAnimtiles_TourianStatue_Phantoon);
        SpawnAnimtiles(addr_kAnimtiles_TourianStatue_Draygon);
        SpawnAnimtiles(addr_kAnimtiles_TourianStatue_Ridley);
    }

    public static void DoorCode_StartWreckedShipTreadmillWest()  // 0x8FB971
    {
        SpawnAnimtiles(addr_kAnimtiles_WreckedShipTradmillRight);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x04, field_1 = 0x09, field_2 = 0xb64b });
    }

    public static void DoorCode_Scroll6_Green()  // 0x8FB981
    {
        scrolls[6] = 2;
    }

    public static void DoorCode_Scroll0_Blue()  // 0x8FB98C
    {
        scrolls[0] = 1;
    }

    public static void DoorCode_Scroll13_Blue()  // 0x8FB997
    {
        scrolls[19] = 1;
    }

    public static void DoorCode_Scroll_4Blue_8Green()  // 0x8FB9A2
    {
        scrolls[4] = 0;
        scrolls[8] = 2;
    }

    public static void DoorCode_Scroll_8toB_Red()  // 0x8FB9B3
    {
        scrolls[8] = 0;
        scrolls[9] = 0;
        scrolls[10] = 0;
        scrolls[11] = 0;
    }

    public static void DoorCode_Scroll_LotsRed()  // 0x8FB9CA
    {
        scrolls[2] = 0;
        scrolls[3] = 0;
        scrolls[4] = 0;
        scrolls[5] = 0;
        scrolls[11] = 0;
        scrolls[12] = 0;
        scrolls[13] = 0;
        scrolls[17] = 0;
    }

    public static void DoorCode_Scroll_1_4_Green()  // 0x8FB9F1
    {
        scrolls[1] = 2;
        scrolls[4] = 2;
    }

    public static void DoorCode_Scroll_2_Blue()  // 0x8FBA00
    {
        scrolls[2] = 1;
    }

    public static void DoorCode_Scroll_17_Blue()  // 0x8FBA0B
    {
        scrolls[23] = 1;
    }

    public static void DoorCode_Scroll_4_Blue()  // 0x8FBA16
    {
        scrolls[4] = 1;
    }

    public static void DoorCode_Scroll_6_Green()  // 0x8FBA21
    {
        scrolls[6] = 2;
    }

    public static void DoorCode_Scroll_3_Green()  // 0x8FBA2C
    {
        scrolls[3] = 2;
    }

    public static void DoorCode_SetScroll_0()  // 0x8FBD07
    {
        scrolls[24] = 2;
        scrolls[28] = 2;
    }

    public static void DoorCode_SetScroll_1()  // 0x8FBD16
    {
        scrolls[5] = 1;
        scrolls[6] = 1;
    }

    public static void DoorCode_SetScroll_2()  // 0x8FBD25
    {
        scrolls[29] = 1;
    }

    public static void DoorCode_SetScroll_3()  // 0x8FBD30
    {
        scrolls[2] = 2;
        scrolls[3] = 2;
    }

    public static void DoorCode_SetScroll_4()  // 0x8FBD3F
    {
        scrolls[0] = 0;
        scrolls[1] = 2;
    }

    public static void DoorCode_SetScroll_5()  // 0x8FBD50
    {
        scrolls[11] = 2;
    }

    public static void DoorCode_SetScroll_6()  // 0x8FBD5B
    {
        scrolls[28] = 0;
        scrolls[29] = 1;
    }

    public static void DoorCode_SetScroll_7()  // 0x8FBD6C
    {
        scrolls[4] = 0;
    }

    public static void DoorCode_SetScroll_8()  // 0x8FBD77
    {
        scrolls[32] = 2;
        scrolls[36] = 2;
        scrolls[37] = 2;
    }

    public static void DoorCode_SetScroll_9()  // 0x8FBD8A
    {
        scrolls[2] = 1;
    }

    public static void DoorCode_SetScroll_10()  // 0x8FBD95
    {
        scrolls[0] = 2;
    }

    public static void DoorCode_SetScroll_11()  // 0x8FBDA0
    {
        scrolls[6] = 2;
        scrolls[7] = 2;
    }

    public static void DoorCode_SetScroll_12()  // 0x8FBDAF
    {
        scrolls[1] = 1;
        scrolls[2] = 0;
    }

    public static void DoorCode_SetScroll_13()  // 0x8FBDC0
    {
        scrolls[1] = 1;
        scrolls[3] = 0;
    }

    public static void DoorCode_SetScroll_14()  // 0x8FBDD1
    {
        scrolls[0] = 0;
        scrolls[4] = 1;
    }

    public static void DoorCode_SetScroll_15()  // 0x8FBDE2
    {
        scrolls[2] = 1;
        scrolls[3] = 1;
    }

    public static void DoorCode_SetScroll_16()  // 0x8FBDF1
    {
        scrolls[0] = 2;
        scrolls[1] = 2;
    }

    public static void DoorCode_SetScroll_17()  // 0x8FBE00
    {
        scrolls[1] = 2;
    }

    public static void DoorCode_SetScroll_18()  // 0x8FBE0B
    {
        scrolls[15] = 2;
        scrolls[18] = 2;
    }

    public static void DoorCode_SetScroll_19()  // 0x8FBE1A
    {
        scrolls[6] = 2;
    }

    public static void DoorCode_SetScroll_20()  // 0x8FBE25
    {
        scrolls[0] = 2;
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_21()  // 0x8FBE36
    {
        scrolls[2] = 2;
    }

    public static void DoorCode_SetScroll_22()  // 0x8FBF9E
    {
        scrolls[3] = 0;
        scrolls[4] = 0;
        scrolls[6] = 1;
        scrolls[7] = 1;
        scrolls[8] = 1;
    }

    public static void DoorCode_SetScroll_23()  // 0x8FBFBB
    {
        scrolls[1] = 1;
        scrolls[2] = 1;
        scrolls[3] = 1;
        scrolls[4] = 2;
        scrolls[6] = 0;
    }

    public static void DoorCode_SetScroll_24()  // 0x8FBFDA
    {
        scrolls[0] = 1;
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_25()  // 0x8FBFE9
    {
        scrolls[1] = 0;
        scrolls[0] = 1;
    }

    public static void DoorCode_SetScroll_26()  // 0x8FBFFA
    {
        scrolls[10] = 2;
    }

    public static void DoorCode_SetScroll_28()  // 0x8FC016
    {
        scrolls[0] = 2;
        scrolls[2] = 2;
    }

    public static void DoorCode_SetScroll_29()  // 0x8FC025
    {
        scrolls[6] = 1;
        scrolls[7] = 1;
        scrolls[8] = 0;
    }

    public static void DoorCode_SetScroll_30()  // 0x8FC03A
    {
        scrolls[2] = 0;
        scrolls[3] = 1;
    }

    public static void DoorCode_SetScroll_31()  // 0x8FC04B
    {
        scrolls[7] = 2;
    }

    public static void DoorCode_SetScroll_32()  // 0x8FC056
    {
        scrolls[1] = 0;
        scrolls[2] = 1;
    }

    public static void DoorCode_SetScroll_33()  // 0x8FC067
    {
        scrolls[3] = 0;
        scrolls[0] = 1;
    }

    public static void DoorCode_SetScroll_34()  // 0x8FC078
    {
        scrolls[1] = 1;
        scrolls[4] = 0;
    }

    public static void DoorCode_SetScroll_35()  // 0x8FC089
    {
        scrolls[0] = 1;
        scrolls[1] = 0;
        scrolls[2] = 0;
        scrolls[3] = 0;
    }

    public static void DoorCode_SetScroll_36()  // 0x8FC0A2
    {
        scrolls[0] = 2;
    }

    public static void DoorCode_SetScroll_37()  // 0x8FC0AD
    {
        scrolls[0] = 1;
        scrolls[1] = 1;
        scrolls[4] = 0;
    }

    public static void DoorCode_SetScroll_38()  // 0x8FC0C2
    {
        scrolls[0] = 1;
        scrolls[3] = 0;
    }

    public static void DoorCode_SetScroll_39()  // 0x8FC0D3
    {
        scrolls[0] = 1;
    }

    public static void DoorCode_SetScroll_40()  // 0x8FC0DE
    {
        scrolls[0] = 1;
        scrolls[1] = 0;
    }

    public static void DoorCode_SetScroll_41()  // 0x8FC0EF
    {
        scrolls[24] = 1;
    }

    public static void DoorCode_SetScroll_42()  // 0x8FC0FA
    {
        scrolls[3] = 0;
        scrolls[2] = 1;
    }

    public static void DoorCode_SetScroll_43()  // 0x8FC10B
    {
        scrolls[14] = 0;
    }

    public static void RoomCode_ScrollingSkyLand_()  // 0x8FC116
    {
        RoomCode_ScrollingSkyLand();
    }

    public static void RoomCode_ScrollingSkyOcean_()  // 0x8FC11B
    {
        RoomMainAsm_ScrollingSkyOcean();
    }

    public static void RoomCode_GenRandomExplodes_Nonblank()  // 0x8FC131
    {
        if (time_is_frozen_flag == 0 && (nmi_frame_counter_word & 1) == 0)
        {
            ushort Random = NextRandom();
            ushort x = (ushort)(layer1_x_pos + (byte)Random);
            ushort y = (ushort)(layer1_y_pos + (byte)(Random >> 8));
            ushort prod = Mult8x8((byte)(y >> 4), (byte)room_width_in_blocks);
            if ((level_data[prod + (x >> 4)] & 0x3FF) != 255)
                RoomCode_GenRandomExplodes(x, y);
        }
    }

    public static void RoomCode_ScrollingSkyLand_Shakes()  // 0x8FC120
    {
        RoomCode_ScrollingSkyLand();
        RoomCode_GenRandomExplodes_Nonblank();
        earthquake_timer |= 0x8000;
    }

    public static void RoomCode_ExplodeShakes()  // 0x8FC124
    {
        RoomCode_GenRandomExplodes_Nonblank();
        earthquake_timer |= 0x8000;
    }

    public static void RoomCode_GenRandomExplodes_4th()  // 0x8FC183
    {
        if (time_is_frozen_flag == 0 && (nmi_frame_counter_word & 3) == 0)
        {
            ushort Random = NextRandom();
            RoomCode_GenRandomExplodes((ushort)(layer1_x_pos + (byte)Random), (ushort)(layer1_y_pos + (byte)(Random >> 8)));
        }
    }

    private static readonly ConstTable<byte> kRoomCode_GenRandomExplodes_Sprite = Table<byte>([
        3, 3, 9, 12, 12, 18, 18, 21,
    ], at: 0x8FC1D6);
    private static readonly ConstTable<byte> kRoomCode_GenRandomExplodes_Sfx = Table<byte>([
        0x24, 0, 0, 0x25, 0, 0, 0, 0,
    ], at: 0x8FC1DE);
    public static void RoomCode_GenRandomExplodes(ushort x_r18, ushort y_r20)  // 0x8FC1A9
    {
        ushort v1 = (ushort)(NextRandom() & 0xF);
        if (v1 < 8)
        {
            ushort v2 = kRoomCode_GenRandomExplodes_Sfx[v1];
            if (v2 != 0)
                QueueSfx2_Max6(v2);
        }
        CreateSpriteAtPos(x_r18, y_r20, kRoomCode_GenRandomExplodes_Sprite[v1 & 7], 0);
    }

    public static void RoomCode_ScrollRightDachora()  // 0x8FC1E6
    {
        if (scrolls[11] == 2 && layer1_y_pos < 0x500 && layer1_x_pos < 0x380)
            layer1_x_pos += (ushort)((layer1_x_pos >= 0x380 ? 1 : 0) + 3);
    }

    public static void RoomCode_8FC8C8()  // 0x8FC8C8
    {
        SpawnEprojWithRoomGfx(addr_kEproj_PrePhantomRoom, 0);
    }

    public static void RoomCode_SetupShaktoolRoomPlm()  // 0x8FC8D3
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x00, field_1 = 0x00, field_2 = 0xb8eb });
    }

    public static void RoomCode_SetPauseCodeForDraygon()  // 0x8FC8DD
    {
        mov24(Ptr(ref pause_hook), Fn.PauseHook_DraygonRoom);
        mov24(Ptr(ref unpause_hook), Fn.UnpauseHook_DraygonRoom);
    }

    public static void PauseHook_DraygonRoom()  // 0x8FC8F6
    {
        irqhandler_next_handler = 4;
    }

    public static byte UnpauseHook_DraygonRoom()  // 0x8FC8FC
    {
        if (hdma_object_channels_bitmask[1] == 8)
            irqhandler_next_handler = 12;
        return 0;
    }

    public static void RoomCode_SetCollectedMap()  // 0x8FC90A
    {
        ushort v0 = (ushort)(*(ushort*)&map_station_byte_array[area_index] | 1);
        *(ushort*)&map_station_byte_array[area_index] = v0;
        has_area_map = v0;
    }

    public static void RoomCode_SetZebesTimebombEvent()  // 0x8FC91F
    {
        SetEventHappened(0xE);
        earthquake_type = 18;
        earthquake_timer = 0xffff;
    }

    public static void RoomCode_SetLightHorizRoomShake()  // 0x8FC933
    {
        earthquake_type = 18;
        *(ushort*)&room_main_asm_variables[2] = 18;
        *(ushort*)room_main_asm_variables = 0;
        earthquake_timer = 0xffff;
    }

    public static void RoomCode_SetMediumHorizRoomShake()  // 0x8FC946
    {
        earthquake_type = 21;
        earthquake_timer = 0xffff;
    }

    public static void RoomCode_Escape4_SetMediumHorizRoomShake()  // 0x8FC953
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x10, field_1 = 0x10, field_2 = 0xb968 });
        earthquake_type = 21;
        *(ushort*)&room_main_asm_variables[2] = 21;
        *(ushort*)room_main_asm_variables = 0;
        earthquake_timer = 0xffff;
    }

    public static void RoomCode_SetCeresDoorSolid()  // 0x8FC96E
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x26, field_2 = 0xba48 });
        FxTypeFunc_2C_Haze();
    }

    public static void RoomCode_CeresColorMathHdma()  // 0x8FC976
    {
        FxTypeFunc_2C_Haze();
    }

    public static void RoomCode_CeresColorMathHdma_BgBase()  // 0x8FC97B
    {
        reg_BG12NBA = 102;
        FxTypeFunc_2C_Haze();
        hdma_data_table_in_ceres = 9;
    }

    public static void DoorCode_StartWreckedSkipTreadmill_East()  // 0x8FE1D8
    {
        SpawnAnimtiles(addr_kAnimtiles_WreckedShipTradmillLeft);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x04, field_1 = 0x09, field_2 = 0xb64f });
    }

    public static void DoorCode_SetScroll_44()  // 0x8FE1E8
    {
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_45()  // 0x8FE1F3
    {
        scrolls[0] = 2;
    }

    public static void DoorCode_SetScroll_46()  // 0x8FE1FE
    {
        scrolls[3] = 0;
        scrolls[4] = 1;
    }

    public static void DoorCode_SetScroll_47()  // 0x8FE20F
    {
        scrolls[41] = 1;
    }

    public static void DoorCode_SetScroll_48()  // 0x8FE21A
    {
        scrolls[40] = 2;
        scrolls[46] = 2;
    }

    public static void DoorCode_SetScroll_49()  // 0x8FE229
    {
        scrolls[6] = 0;
        scrolls[7] = 0;
        scrolls[8] = 0;
        scrolls[9] = 0;
        scrolls[10] = 0;
        scrolls[11] = 0;
    }

    public static void DoorCode_SetupElevatubeFromSouth()  // 0x8FE26C
    {
        *(ushort*)&room_main_asm_variables[4] = 0xff00;
        *(ushort*)&room_main_asm_variables[2] = 2496;
        *(ushort*)&room_main_asm_variables[6] = 0xffe0;
        CallSomeSamusCode(0);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x01, field_1 = 0x00, field_2 = 0xb8f9 });
    }

    public static void DoorCode_SetupElevatubeFromNorth()  // 0x8FE291
    {
        *(ushort*)&room_main_asm_variables[4] = 256;
        *(ushort*)&room_main_asm_variables[2] = 64;
        *(ushort*)&room_main_asm_variables[6] = 32;
        CallSomeSamusCode(0);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x01, field_1 = 0x00, field_2 = 0xb8f9 });
    }

    public static void RoomCode_Elevatube()  // 0x8FE2B6
    {
        ushort v0;
        samus_x_pos = 128;
        samus_x_subpos = 0;
        int amt = (short)*(ushort*)&room_main_asm_variables[4] << 8;
        v0 = (ushort)((uint)amt + *(uint*)room_main_asm_variables >> 16);
        *(ushort*)room_main_asm_variables += (ushort)amt;
        *(ushort*)&room_main_asm_variables[2] = v0;
        Samus_MoveDown_NoSolidColl(amt);
        if ((ushort)(*(ushort*)&room_main_asm_variables[6] + *(ushort*)&room_main_asm_variables[4] + 3616) < 0x1C41)
            *(ushort*)&room_main_asm_variables[4] += *(ushort*)&room_main_asm_variables[6];
    }

    public static void DoorCode_ResetElevatubeNorthExit()  // 0x8FE301
    {
        CallSomeSamusCode(1);
    }

    public static void DoorCode_ResetElevatubeSouthExit()  // 0x8FE309
    {
        *(ushort*)scrolls = 514;
        CallSomeSamusCode(1);
    }

    public static void DoorCode_SetScroll_50()  // 0x8FE318
    {
        scrolls[10] = 0;
        scrolls[11] = 1;
    }

    public static void DoorCode_SetScroll_53()  // 0x8FE345
    {
        scrolls[0] = 0;
        scrolls[4] = 1;
    }

    public static void DoorCode_SetScroll_54()  // 0x8FE356
    {
        scrolls[0] = 0;
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_55()  // 0x8FE367
    {
        scrolls[9] = 0;
        scrolls[10] = 1;
    }

    public static void DoorCode_SetScroll_56()  // 0x8FE378
    {
        scrolls[0] = 0;
        scrolls[2] = 0;
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_57()  // 0x8FE38D
    {
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_58()  // 0x8FE398
    {
        scrolls[6] = 1;
    }

    public static void DoorCode_SetScroll_59()  // 0x8FE3A3
    {
        scrolls[4] = 0;
    }

    public static void DoorCode_SetScroll_61()  // 0x8FE3B9
    {
        scrolls[4] = 0;
        scrolls[7] = 0;
    }

    public static void DoorCode_SetScroll_62()  // 0x8FE3C8
    {
        scrolls[2] = 0;
        scrolls[1] = 1;
    }

    public static void DoorCode_SetScroll_63()  // 0x8FE3D9
    {
        scrolls[0] = 2;
        scrolls[2] = 2;
    }

    public static void DoorCode_SetScroll_64()  // 0x8FE4C0
    {
        scrolls[0] = 2;
        scrolls[1] = 2;
    }

    public static void DoorCode_SetScroll_65()  // 0x8FE4CF
    {
        scrolls[24] = 1;
        scrolls[25] = 0;
    }

    public static void DoorCode_CeresElevatorShaft()  // 0x8FE4E0
    {
        reg_BGMODE_fake = 7;
        WriteReg(BGMODE, 7);
        reg_M7A = 256;
        reg_M7D = 256;
        reg_M7B = 0;
        reg_M7C = 0;
        reg_M7X = 128;
        reg_M7Y = 1008;
        irq_enable_mode7 = 1;
        *(ushort*)room_main_asm_variables = 34;
        *(ushort*)&room_main_asm_variables[2] = 60;
    }

    public static void DoorCode_CeresElevatorShaft_2()  // 0x8FE513
    {
        reg_BGMODE_fake = 9;
        irq_enable_mode7 = 0;
    }

    public static void RoomCode_CeresElevatorShaft_()  // 0x8FE51F
    {
        RoomCode_CeresElevatorShaft();
    }

    public static void RoomCode_SpawnCeresFallingDebris()
    {
        if (ceres_status != 0 && After(--*(ushort*)room_main_asm_variables, *(short*)room_main_asm_variables < 0))
        {
            room_main_asm_variables[0] = 8;
            room_main_asm_variables[1] = 0;
            ushort v0 = (ushort)((random_number & 0x8000) != 0 ? addr_stru_869742 : addr_stru_869734);
            SpawnEprojWithRoomGfx(v0, kRoomCode_SpawnCeresFallingDebris_Tab[random_number & 0xF]);
        }
    }

    public static void RoomCode_HandleCeresRidleyGetaway()  // 0x8FE571
    {
        if ((ceres_status & 1) != 0)
            HandleCeresRidleyGetawayCutscene();
    }

    public static void RoomCode_ShakeScreenHorizDiag()  // 0x8FE57C
    {
        ushort v0 = 0;
        if (*(ushort*)room_main_asm_variables == 0)
            goto else_2;
        if (--*(ushort*)room_main_asm_variables != 0)
            goto end_1;
        v0 = 18;
        LABEL_6:
        earthquake_type = v0;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        if (NextRandom() < 0x200)
        {
            *(ushort*)room_main_asm_variables = 42;
            v0 = 23;
            goto LABEL_6;
        }
        end_2:
        ;
        RoomCode_GenRandomExplodes_4th();
    }

    public static void RoomCode_ShakeScreenHorizDiagStrong()  // 0x8FE5A4
    {
        short v0 = 0;
        if (*(ushort*)room_main_asm_variables == 0)
            goto else_2;
        if (--*(ushort*)room_main_asm_variables != 0)
            goto end_1;
        v0 = 21;
        LABEL_6:
        *(ushort*)&room_main_asm_variables[2] = (ushort)v0;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        if (NextRandom() < 0x180)
        {
            *(ushort*)room_main_asm_variables = 42;
            v0 = 26;
            goto LABEL_6;
        }
        end_2:
        ;
        earthquake_type = *(ushort*)&room_main_asm_variables[2];
        RoomCode_GenRandomExplodes_4th();
    }

    public static ushort CallRoomDefStateSelect(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.RoomDefStateSelect_Finish: return RoomDefStateSelect_Finish(k);
            case Fn.RoomDefStateSelect_TourianBoss01: return RoomDefStateSelect_TourianBoss01(k);
            case Fn.RoomDefStateSelect_IsEventSet: return RoomDefStateSelect_IsEventSet(k);
            case Fn.RoomDefStateSelect_IsBossDead: return RoomDefStateSelect_IsBossDead(k);
            case Fn.RoomDefStateSelect_MorphBallMissiles: return RoomDefStateSelect_MorphBallMissiles(k);
            case Fn.RoomDefStateSelect_PowerBombs: return RoomDefStateSelect_PowerBombs(k);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void HandleRoomDefStateSelect(ushort k)  // 0x8FE5D2
    {
        ushort v1 = (ushort)(k + 11);
        do
        {
            ushort event_pointer = get_RoomDefStateSelect_E6E5_Finish(v1)->code_ptr;
            v1 = event_pointer is 0xE5E6 or 0xE5FF or 0xE612 or 0xE629 or 0xE652 or 0xE669 ? CallRoomDefStateSelect((uint)(event_pointer | 0x8F0000), (ushort)(v1 + 2)) : GamePatch.StateSelect(event_pointer, v1);
        }
        while (v1 != 0);
    }

    public static ushort RoomDefStateSelect_Finish(ushort k)  // 0x8FE5E6
    {
        roomdefroomstate_ptr = k;
        return 0;
    }

    public static ushort RoomDefStateSelect_TourianBoss01(ushort k)  // 0x8FE5FF
    {
        if ((CheckBossBitForCurArea(1) & 1) == 0)
            return (ushort)(k + 2);
        ushort* v1 = (ushort*)RomPtr(0x8F, k);
        return RoomDefStateSelect_Finish(*v1);
    }

    public static ushort RoomDefStateSelect_IsEventSet(ushort k)  // 0x8FE612
    {
        byte* v1 = RomPtr(0x8F, k);
        if (CheckEventHappened(*v1) != 0)
            return RoomDefStateSelect_Finish(Word(v1 + 1));
        else
            return (ushort)(k + 3);
    }

    public static ushort RoomDefStateSelect_IsBossDead(ushort k)  // 0x8FE629
    {
        byte* v1 = RomPtr(0x8F, k);
        if ((CheckBossBitForCurArea(*v1) & 1) != 0)
            return RoomDefStateSelect_Finish(Word(v1 + 1));
        else
            return (ushort)(k + 3);
    }

    public static ushort RoomDefStateSelect_MorphBallMissiles(ushort k)  // 0x8FE652
    {
        if ((collected_items & 4) == 0 || samus_max_missiles == 0)
            return (ushort)(k + 2);
        ushort* v1 = (ushort*)RomPtr(0x8F, k);
        return RoomDefStateSelect_Finish(*v1);
    }

    public static ushort RoomDefStateSelect_PowerBombs(ushort k)  // 0x8FE669
    {
        if (samus_max_power_bombs == 0)
            return (ushort)(k + 2);
        ushort* v1 = (ushort*)RomPtr(0x8F, k);
        return RoomDefStateSelect_Finish(*v1);
    }

    public static void CallRoomSetupCode(uint ea)
    {
        switch (ea)
        {
            case Fn.RoomSetup_AfterSavingAnimals: RoomSetup_AfterSavingAnimals(); return;
            case Fn.RoomSetup_AutoDestroyWallAfterEscape: RoomSetup_AutoDestroyWallAfterEscape(); return;
            case Fn.RoomSetup_TurnWallIntoShotblocks: RoomSetup_TurnWallIntoShotblocks(); return;
            case Fn.RoomSetup_ShakeDuringEscape: RoomSetup_ShakeDuringEscape(); return;
            case Fn.RoomSetup_ScrollingSkyLand: RoomSetup_ScrollingSkyLand(); return;
            case Fn.RoomSetup_ScrollingSkyOcean: RoomSetup_ScrollingSkyOcean(); return;
            case Fn.RoomSetup_RunStatueUnlockAnims: RoomSetup_RunStatueUnlockAnims(); return;
            case Fn.RoomCode_8FC8C8: RoomCode_8FC8C8(); return;
            case Fn.RoomCode_SetupShaktoolRoomPlm: RoomCode_SetupShaktoolRoomPlm(); return;
            case Fn.RoomCode_SetPauseCodeForDraygon: RoomCode_SetPauseCodeForDraygon(); return;
            case Fn.RoomCode_SetCollectedMap: RoomCode_SetCollectedMap(); return;
            case Fn.nullsub_132:
            case Fn.nullsub_133:
            case Fn.nullsub_134:
            case Fn.nullsub_135:
            case Fn.nullsub_136:
            case Fn.nullsub_137:
            case Fn.nullsub_138:
            case Fn.nullsub_139:
            case Fn.nullsub_140:
            case Fn.nullsub_141:
            case Fn.nullsub_142:
            case Fn.nullsub_143:
            case Fn.nullsub_144:
            case Fn.nullsub_145:
            case Fn.nullsub_146:
            case Fn.nullsub_147: return;
            case Fn.RoomCode_SetZebesTimebombEvent: RoomCode_SetZebesTimebombEvent(); return;
            case Fn.RoomCode_SetLightHorizRoomShake: RoomCode_SetLightHorizRoomShake(); return;
            case Fn.RoomCode_SetMediumHorizRoomShake: RoomCode_SetMediumHorizRoomShake(); return;
            case Fn.RoomCode_Escape4_SetMediumHorizRoomShake: RoomCode_Escape4_SetMediumHorizRoomShake(); return;
            case Fn.RoomCode_SetCeresDoorSolid: RoomCode_SetCeresDoorSolid(); return;
            case Fn.RoomCode_CeresColorMathHdma: RoomCode_CeresColorMathHdma(); return;
            case Fn.RoomCode_CeresColorMathHdma_BgBase: RoomCode_CeresColorMathHdma_BgBase(); return;
            default: Unreachable(); break;
        }
    }

    public static void RunRoomSetupCode()  // 0x8FE88F
    {
        RoomDefRoomstate* RoomDefRoomstate;
        RoomDefRoomstate = get_RoomDefRoomstate(roomdefroomstate_ptr);
        if (RoomDefRoomstate->room_setup_code != 0)
            CallRoomSetupCode((uint)(RoomDefRoomstate->room_setup_code | 0x8F0000));
    }

    public static void CallDoorDefSetupCode(uint ea)
    {
        switch (ea)
        {
            case Fn.DoorCode_StartWreckedShipTreadmillWest: DoorCode_StartWreckedShipTreadmillWest(); return;
            case Fn.DoorCode_Scroll6_Green: DoorCode_Scroll6_Green(); return;
            case Fn.DoorCode_Scroll0_Blue: DoorCode_Scroll0_Blue(); return;
            case Fn.DoorCode_Scroll13_Blue: DoorCode_Scroll13_Blue(); return;
            case Fn.DoorCode_Scroll_4Blue_8Green: DoorCode_Scroll_4Blue_8Green(); return;
            case Fn.DoorCode_Scroll_8toB_Red: DoorCode_Scroll_8toB_Red(); return;
            case Fn.DoorCode_Scroll_LotsRed: DoorCode_Scroll_LotsRed(); return;
            case Fn.DoorCode_Scroll_1_4_Green: DoorCode_Scroll_1_4_Green(); return;
            case Fn.DoorCode_Scroll_2_Blue: DoorCode_Scroll_2_Blue(); return;
            case Fn.DoorCode_Scroll_17_Blue: DoorCode_Scroll_17_Blue(); return;
            case Fn.DoorCode_Scroll_4_Blue: DoorCode_Scroll_4_Blue(); return;
            case Fn.DoorCode_Scroll_6_Green: DoorCode_Scroll_6_Green(); return;
            case Fn.DoorCode_Scroll_3_Green: DoorCode_Scroll_3_Green(); return;
            case Fn.DoorCode_SetScroll_0: DoorCode_SetScroll_0(); return;
            case Fn.DoorCode_SetScroll_1: DoorCode_SetScroll_1(); return;
            case Fn.DoorCode_SetScroll_2: DoorCode_SetScroll_2(); return;
            case Fn.DoorCode_SetScroll_3: DoorCode_SetScroll_3(); return;
            case Fn.DoorCode_SetScroll_4: DoorCode_SetScroll_4(); return;
            case Fn.DoorCode_SetScroll_5: DoorCode_SetScroll_5(); return;
            case Fn.DoorCode_SetScroll_6: DoorCode_SetScroll_6(); return;
            case Fn.DoorCode_SetScroll_7: DoorCode_SetScroll_7(); return;
            case Fn.DoorCode_SetScroll_8: DoorCode_SetScroll_8(); return;
            case Fn.DoorCode_SetScroll_9: DoorCode_SetScroll_9(); return;
            case Fn.DoorCode_SetScroll_10: DoorCode_SetScroll_10(); return;
            case Fn.DoorCode_SetScroll_11: DoorCode_SetScroll_11(); return;
            case Fn.DoorCode_SetScroll_12: DoorCode_SetScroll_12(); return;
            case Fn.DoorCode_SetScroll_13: DoorCode_SetScroll_13(); return;
            case Fn.DoorCode_SetScroll_14: DoorCode_SetScroll_14(); return;
            case Fn.DoorCode_SetScroll_15: DoorCode_SetScroll_15(); return;
            case Fn.DoorCode_SetScroll_16: DoorCode_SetScroll_16(); return;
            case Fn.DoorCode_SetScroll_17: DoorCode_SetScroll_17(); return;
            case Fn.DoorCode_SetScroll_18: DoorCode_SetScroll_18(); return;
            case Fn.DoorCode_SetScroll_19: DoorCode_SetScroll_19(); return;
            case Fn.DoorCode_SetScroll_20: DoorCode_SetScroll_20(); return;
            case Fn.DoorCode_SetScroll_21: DoorCode_SetScroll_21(); return;
            case Fn.DoorCode_SetScroll_22: DoorCode_SetScroll_22(); return;
            case Fn.DoorCode_SetScroll_23: DoorCode_SetScroll_23(); return;
            case Fn.DoorCode_SetScroll_24: DoorCode_SetScroll_24(); return;
            case Fn.DoorCode_SetScroll_25: DoorCode_SetScroll_25(); return;
            case Fn.DoorCode_SetScroll_26: DoorCode_SetScroll_26(); return;
            case Fn.DoorCode_SetScroll_28: DoorCode_SetScroll_28(); return;
            case Fn.DoorCode_SetScroll_29: DoorCode_SetScroll_29(); return;
            case Fn.DoorCode_SetScroll_30: DoorCode_SetScroll_30(); return;
            case Fn.DoorCode_SetScroll_31: DoorCode_SetScroll_31(); return;
            case Fn.DoorCode_SetScroll_32: DoorCode_SetScroll_32(); return;
            case Fn.DoorCode_SetScroll_33: DoorCode_SetScroll_33(); return;
            case Fn.DoorCode_SetScroll_34: DoorCode_SetScroll_34(); return;
            case Fn.DoorCode_SetScroll_35: DoorCode_SetScroll_35(); return;
            case Fn.DoorCode_SetScroll_36: DoorCode_SetScroll_36(); return;
            case Fn.DoorCode_SetScroll_37: DoorCode_SetScroll_37(); return;
            case Fn.DoorCode_SetScroll_38: DoorCode_SetScroll_38(); return;
            case Fn.DoorCode_SetScroll_39: DoorCode_SetScroll_39(); return;
            case Fn.DoorCode_SetScroll_40: DoorCode_SetScroll_40(); return;
            case Fn.DoorCode_SetScroll_41: DoorCode_SetScroll_41(); return;
            case Fn.DoorCode_SetScroll_42: DoorCode_SetScroll_42(); return;
            case Fn.DoorCode_SetScroll_43: DoorCode_SetScroll_43(); return;
            case Fn.DoorCode_StartWreckedSkipTreadmill_East: DoorCode_StartWreckedSkipTreadmill_East(); return;
            case Fn.DoorCode_SetScroll_44: DoorCode_SetScroll_44(); return;
            case Fn.DoorCode_SetScroll_45: DoorCode_SetScroll_45(); return;
            case Fn.DoorCode_SetScroll_46: DoorCode_SetScroll_46(); return;
            case Fn.DoorCode_SetScroll_47: DoorCode_SetScroll_47(); return;
            case Fn.DoorCode_SetScroll_48: DoorCode_SetScroll_48(); return;
            case Fn.DoorCode_SetScroll_49: DoorCode_SetScroll_49(); return;
            case Fn.DoorCode_SetupElevatubeFromSouth: DoorCode_SetupElevatubeFromSouth(); return;
            case Fn.DoorCode_SetupElevatubeFromNorth: DoorCode_SetupElevatubeFromNorth(); return;
            case Fn.DoorCode_ResetElevatubeNorthExit: DoorCode_ResetElevatubeNorthExit(); return;
            case Fn.DoorCode_ResetElevatubeSouthExit: DoorCode_ResetElevatubeSouthExit(); return;
            case Fn.DoorCode_SetScroll_50: DoorCode_SetScroll_50(); return;
            case Fn.DoorCode_SetScroll_53: DoorCode_SetScroll_53(); return;
            case Fn.DoorCode_SetScroll_54: DoorCode_SetScroll_54(); return;
            case Fn.DoorCode_SetScroll_55: DoorCode_SetScroll_55(); return;
            case Fn.DoorCode_SetScroll_56: DoorCode_SetScroll_56(); return;
            case Fn.DoorCode_SetScroll_57: DoorCode_SetScroll_57(); return;
            case Fn.DoorCode_SetScroll_58: DoorCode_SetScroll_58(); return;
            case Fn.DoorCode_SetScroll_59: DoorCode_SetScroll_59(); return;
            case Fn.DoorCode_SetScroll_61: DoorCode_SetScroll_61(); return;
            case Fn.DoorCode_SetScroll_62: DoorCode_SetScroll_62(); return;
            case Fn.DoorCode_SetScroll_63: DoorCode_SetScroll_63(); return;
            case Fn.DoorCode_SetScroll_64: DoorCode_SetScroll_64(); return;
            case Fn.DoorCode_SetScroll_65: DoorCode_SetScroll_65(); return;
            case Fn.DoorCode_CeresElevatorShaft: DoorCode_CeresElevatorShaft(); return;
            case Fn.DoorCode_CeresElevatorShaft_2: DoorCode_CeresElevatorShaft_2(); return;
            default: Unreachable(); break;
        }
    }

    public static void RunDoorSetupCode()  // 0x8FE8A3
    {
        DoorDef* DD = get_DoorDef(door_def_ptr);
        if (DD->door_setup_code != 0)
            CallDoorDefSetupCode((uint)(DD->door_setup_code | 0x8F0000));
    }

    public static void RoomCode_CrocomireShaking()  // 0x8FE8CD
    {
        ushort ai_var_D;
        if ((enemy_data[0].properties & 0x200) == 0)
            if (enemy_data[0].ai_var_A == 64)
                reg_BG1VOFS = (ushort)(enemy_data[1].ai_var_D + bg1_y_offset + layer1_y_pos);
            else if ((enemy_data[0].ai_var_B & 0x400) != 0)
            {
                if (Sign16(--enemy_data[1].ai_var_D + 7))
                    ai_var_D = (ushort)(enemy_data[1].ai_var_D - 2 * (enemy_data[1].ai_var_D + 7));
                else
                    ai_var_D = enemy_data[1].ai_var_D;
                reg_BG1VOFS += ai_var_D;
                reg_BG2VOFS = (ushort)(ai_var_D - 48);
            }
            else if (enemy_data[0].ai_var_C == 34 && enemy_data[0].ai_var_D != 0)
            {
                --enemy_data[0].ai_var_D;
                if ((enemy_data[0].ai_var_D & 1) != 0)
                    layer1_x_pos -= 4;
                else
                    layer1_x_pos += 4;
            }
    }

    public static void RoomCode_RidleyRoomShaking()  // 0x8FE950
    {
        ushort ai_var_A = enemy_data[4].ai_var_A;
        if (enemy_data[4].ai_var_A != 0)
        {
            --enemy_data[4].ai_var_A;
            int v1 = ai_var_A - 1;
            reg_BG1HOFS += (ushort)kRoomCode_RidleyRoomShaking_X[v1];
            reg_BG2HOFS += (ushort)kRoomCode_RidleyRoomShaking_X[v1];
            reg_BG1VOFS += (ushort)kRoomCode_RidleyRoomShaking_Y[v1];
            reg_BG2VOFS += (ushort)kRoomCode_RidleyRoomShaking_Y[v1];
        }
    }

    public static void CallRoomCode(uint ea)
    {
        switch (ea)
        {
            case Fn.RoomCode_ScrollingSkyLand_: RoomCode_ScrollingSkyLand_(); return;
            case Fn.RoomCode_ScrollingSkyOcean_: RoomCode_ScrollingSkyOcean_(); return;
            case Fn.RoomCode_ScrollingSkyLand_Shakes: RoomCode_ScrollingSkyLand_Shakes(); return;
            case Fn.RoomCode_ExplodeShakes: RoomCode_ExplodeShakes(); return;
            case Fn.RoomCode_ScrollRightDachora: RoomCode_ScrollRightDachora(); return;
            case Fn.RoomCode_Elevatube: RoomCode_Elevatube(); return;
            case Fn.RoomCode_CeresElevatorShaft_: RoomCode_CeresElevatorShaft_(); return;
            case Fn.nullsub_148: return;
            case Fn.RoomCode_SpawnCeresFallingDebris: RoomCode_SpawnCeresFallingDebris(); return;
            case Fn.RoomCode_HandleCeresRidleyGetaway: RoomCode_HandleCeresRidleyGetaway(); return;
            case Fn.RoomCode_ShakeScreenHorizDiag: RoomCode_ShakeScreenHorizDiag(); return;
            case Fn.RoomCode_GenRandomExplodes_4th_: RoomCode_GenRandomExplodes_4th(); return;
            case Fn.RoomCode_ShakeScreenHorizDiagStrong: RoomCode_ShakeScreenHorizDiagStrong(); return;
            case Fn.RoomCode_CrocomireShaking: RoomCode_CrocomireShaking(); return;
            case Fn.RoomCode_RidleyRoomShaking: RoomCode_RidleyRoomShaking(); return;
            default: Unreachable(); break;
        }
    }

    public static void RunRoomMainCode()  // 0x8FE8BD
    {
        if (room_main_code_ptr != 0)
            CallRoomCode((uint)(room_main_code_ptr | 0x8F0000));
    }
}
