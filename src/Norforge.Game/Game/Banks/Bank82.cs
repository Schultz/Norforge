// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<ushort, void>[] kSfxHandlers =
    [
        &SfxHandlers_0_SendToApu, &SfxHandlers_1_WaitForAck, &SfxHandlers_2_ClearRequest, &SfxHandlers_3_WaitForAck,
        &SfxHandlers_4_Reset,
    ];
    private static readonly delegate*<void>[] kPauseMenuFuncs =
    [
        &PauseMenu_0_MapScreen, &PauseMenu_1_EquipmentScreen, &PauseMenu_2, &PauseMenu_3_MapToEquipment_Load,
        &PauseMenu_4_MapToEquipment_FadeIn, &PauseMenu_5, &PauseMenu_6_EquipmentToMap_Load,
        &PauseMenu_7_EquipmentToMap_FadeIn,
    ];
    private static readonly delegate*<void>[] kMapScrollingFuncs =
    [
        &MapScrolling_0_None, &MapScrolling_1_Left, &MapScrolling_2_Right, &MapScrolling_3_Up, &MapScrolling_4_Down,
    ];
    private static readonly ConstTable<ushort> kMapScrollingSpeedTable = Table<ushort>([
        0, 0, 0, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x8292E4);
    private static readonly ConstTable<byte> k0x80Shr = Table<byte>([0x80, 0x40, 0x20, 0x10, 8, 4, 2, 1]);
    private static readonly ConstTable<byte> k0x80Shr_0 = Table<byte>([0x80, 0x40, 0x20, 0x10, 8, 4, 2, 1]);
    private static readonly ConstTable<ushort> kPauseLrButtonPressedHighlight_Spritemap = Table<ushort>([0x28, 0x29], at: 0x82C182);
    private static readonly ConstTable<ushort> kPauseLrButtonPressedHighlight_Y = Table<ushort>([0x18, 0xe8], at: 0x82C186);
    private static readonly ConstTable<ushort> kPauseLrButtonPressedHighlight_X = Table<ushort>([0xd0, 0xd0], at: 0x82C18A);
    private static readonly delegate*<void>[] kSetPauseScreenButtonLabelPalettes_Funcs =
    [
        &SetPauseScreenButtonLabelPalettes_0, &SetPauseScreenButtonLabelPalettes_1,
        &SetPauseScreenButtonLabelPalettes_2,
    ];
    private static readonly delegate*<void>[] kEquipmentScreenCategories =
    [
        &EquipmentScreenCategory_Tanks, &EquipmentScreenCategory_Weapons, &EquipmentScreenCategory_Suit,
        &EquipmentScreenCategory_Boots,
    ];
    private static readonly delegate*<void>[] kEquipmentScreenCategory_TanksFuncs =
    [
        &EquipmentScreenCategory_Tanks_0, &EquipmentScreenCategory_Tanks_1,
    ];
    private static readonly delegate*<void>[] kEquipmentScreenGlowingArrowFuncs =
    [
        &EquipmentScreenGlowingArrowAnimated, &EquipmentScreenGlowingArrowSolidOn,
    ];
    private static readonly ConstTable<ushort> kEquipmentScreenGlowingArrowPalettes0 = Table<ushort>([
        0x39e, 0x77d, 0xb5c, 0xf5b, 0x133a, 0x171a, 0x1f19, 0x22f8, 0x26d7, 0x2ad6, 0x2eb6, 0x3695, 0x3a94, 0x3e73,
        0x4253, 0x4a52, 0x4a52, 0x4253, 0x3e73, 0x3a94, 0x3695, 0x2eb6, 0x2ad6, 0x26d7, 0x22f8, 0x1f19, 0x171a,
        0x133a, 0xf5b, 0xb5c, 0x77d, 0x39e,
    ], at: 0x82AD5D);
    private static readonly ConstTable<ushort> kEquipmentScreenGlowingArrowPalettes1 = Table<ushort>([
        0x156, 0x155, 0x554, 0x954, 0xd53, 0xd52, 0x1152, 0x1551, 0x1970, 0x1d70, 0x1d6f, 0x216e, 0x256e, 0x296d,
        0x296c, 0x318c, 0x318c, 0x296c, 0x296d, 0x256e, 0x216e, 0x1d6f, 0x1d70, 0x1970, 0x1551, 0x1152, 0xd52, 0xd53,
        0x954, 0x554, 0x155, 0x156,
    ], at: 0x82AD9D);
    private static readonly ConstTable<ushort> kEquipmentScreenTilemap_MANUAL = Table<ushort>([
        0x3d46, 0x3d47, 0x3d48, 0x3d49,
    ], at: 0x82BF22);
    private static readonly ConstTable<ushort> kEquipmentScreenTilemap_AUTO = Table<ushort>([
        0x3d56, 0x3d57, 0x3d58, 0x3d59,
    ], at: 0x82BF2A);
    private static readonly ushort kReserveTankEnergyTransferPerFrame = 1;
    private static readonly ConstTable<ushort> kEquipmentScreenReserveTank_X = Table<ushort>([
        0x18, 0x20, 0x28, 0x30, 0x38, 0x40,
    ], at: 0x82C1D6);
    private static readonly ushort kEquipmentScreenReserveTank_Y = 0x60;
    private static readonly ConstTable<ushort> kPartialReserveTankSpritemapIds = Table<ushort>([
        0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27,
    ], at: 0x82B3D9);
    private static readonly ConstTable<ushort> kMap_Criteria_SavePoints = Table<ushort>([
        0xd8, 0x28, 0x90, 0x38, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe, 0xfffe,
        0xfffe, 0xfffe,
    ], at: 0x82C853);
    private static readonly ConstTable<ushort> kMap_SamusPositionIndicator_Delays = Table<ushort>([8, 4, 8, 4], at: 0x82BA25);
    private static readonly ConstTable<ushort> kMap_SamusPositionIndicator_SpritemapIds = Table<ushort>([
        0x5f, 0x60, 0x61, 0x60,
    ], at: 0x82BA2D);
    private static readonly delegate*<ushort, ushort>[] kUpdateBackgroundCommands =
    [
        &UpdateBackgroundCommand_0_Finish, &UpdateBackgroundCommand_2_TransferToVram,
        &UpdateBackgroundCommand_4_Decompression, &UpdateBackgroundCommand_6_ClearFxTilemap,
        &UpdateBackgroundCommand_8_TransferToVramAndSetBg3, &UpdateBackgroundCommand_A_ClearBg2Tilemap,
        &UpdateBackgroundCommand_C_ClearKraidBg2Tilemap, &UpdateBackgroundCommand_E_DoorDependentTransferToVRAM,
    ];
    private static readonly delegate*<ushort, ushort>[] kLoadLibraryBackgroundFuncs =
    [
        &LoadLibraryBackgroundFunc_0_DONE, &LoadLibraryBackgroundFunc_2_TransferToVram,
        &LoadLibraryBackgroundFunc_4_Decompress, &LoadLibraryBackgroundFunc_6_ClearFxTilemap,
        &LoadLibraryBackgroundFunc_8_TransferToVramAndSetBg3, &LoadLibraryBackgroundFunc_A_ClearBG2Tilemap,
        &LoadLibraryBackgroundFunc_C_ClearKraidLayer2, &LoadLibraryBackgroundFunc_E_DoorDependentTransferToVram,
    ];
    private static ref MapScrollArrowData g_stru_82B9BE => ref *(MapScrollArrowData*)RomPtr(0x82B9BE);
    private static ushort* kCommonSpritesPalette1 => (ushort*)RomPtr(0x9AFC00);
    private static ushort* kDemoRoomData => (ushort*)RomPtr(0x82876C);
    private static ushort* kEquipmentBitmasks_Boots => (ushort*)RomPtr(0x82C062);
    private static ushort* kEquipmentBitmasks_Suits => (ushort*)RomPtr(0x82C056);
    private static ushort* kEquipmentBitmasks_Weapons => (ushort*)RomPtr(0x82C04C);
    private static ushort* kEquipmentPtrsToBitmasks => (ushort*)RomPtr(0x82C034);
    private static ushort* kEquipmentPtrsToBitsets => (ushort*)RomPtr(0x82C03C);
    private static ushort* kEquipmentPtrsToEquipmentTilemaps => (ushort*)RomPtr(0x82C044);
    private static ushort* kEquipmentPtrsToRamTilemapOffsets => (ushort*)RomPtr(0x82C02C);
    private static ushort* kEquipmentScreenPtrsToItemXYpos => (ushort*)RomPtr(0x82C18E);
    private static ushort* kEquipmentScreenWireframeCmp => (ushort*)RomPtr(0x82B257);
    private static ushort* kEquipmentScreenWireframePtrs => (ushort*)RomPtr(0x82B25F);
    private static ushort* kEquipmentTilemapOffs_Tanks => (ushort*)RomPtr(0x82C068);
    private static ushort* kEquipmentTilemapOffs_Weapons => (ushort*)RomPtr(0x82C06C);
    private static ushort* kEquipmentTilemaps_Boots => (ushort*)RomPtr(0x82C0A2);
    private static ushort* kEquipmentTilemaps_Suits => (ushort*)RomPtr(0x82C096);
    private static ushort* kEquipmentTilemaps_Tanks => (ushort*)RomPtr(0x82C088);
    private static ushort* kEquipmentTilemaps_Weapons => (ushort*)RomPtr(0x82C08C);
    private static ushort* kHyperBeamWeaponsTilemaps => (ushort*)RomPtr(0x82C0A8);
    private static ushort* kInitialPalette => (ushort*)RomPtr(0x9A8000);
    private static ushort* kMapElevatorDests => (ushort*)RomPtr(0x82C74D);
    private static ushort* kPAuseSpritePaletteIndexValues => (ushort*)RomPtr(0x82C0FA);
    private static ushort* kPauseAnimatedPalette => (ushort*)RomPtr(0x82A987);
    private static ushort* kPauseAreaLabelTilemap => (ushort*)RomPtr(0x82965F);
    private static byte* kPauseLrHighlightAnimData => RomPtr(0x82C10C);
    private static ushort* kPauseMenuMapData => (ushort*)RomPtr(0x829717);
    private static LongPtr* kPauseMenuMapTilemaps => (LongPtr*)RomPtr(0x82964A);
    private static ushort* kPausePtsToAnimationSpritemapBaseIds => (ushort*)RomPtr(0x82C1E4);
    private static byte* kPauseReserveTankAnimationData => RomPtr(0x82C165);
    private static ushort* kPauseScreenPalettes => (ushort*)RomPtr(0xB6F000);
    private static ref PauseScreenSpriteAnimationData kPauseScreenSpriteAnimationData_0 => ref *(PauseScreenSpriteAnimationData*)RomPtr(0x82C0B2);
    private static ref PauseScreenSpriteAnimationData kPauseScreenSpriteAnimationData_1 => ref *(PauseScreenSpriteAnimationData*)RomPtr(0x82C0C4);
    private static ref PauseScreenSpriteAnimationData kPauseScreenSpriteAnimationData_2 => ref *(PauseScreenSpriteAnimationData*)RomPtr(0x82C0D6);
    private static ref PauseScreenSpriteAnimationData kPauseScreenSpriteAnimationData_3 => ref *(PauseScreenSpriteAnimationData*)RomPtr(0x82C0E8);
    private static ushort* kStateHeaderTileSets => (ushort*)RomPtr(0x8FE7A7);

    public static void CallDemoRoomDataFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.DemoRoom_ChargeBeamRoomScroll21: DemoRoom_ChargeBeamRoomScroll21(); return;
            case Fn.nullsub_291: return;
            case Fn.DemoRoom_SetBG2TilemapBase: DemoRoom_SetBG2TilemapBase(); return;
            case Fn.DemoRoom_SetKraidFunctionTimer: DemoRoom_SetKraidFunctionTimer(); return;
            case Fn.DemoRoom_SetBrinstarBossBits: DemoRoom_SetBrinstarBossBits(); return;
            default: Unreachable(); break;
        }
    }

    public static byte InitAndLoadGameData_Async()  // 0x828000
    {
        short v0 = 0;
        short v2 = 0;
        short v4 = 0;
        short v7 = 0;
        ushort v1 = 0;
        ushort r18 = 0;
        ushort v8 = 0;
        ushort v3 = 0;
        ushort v5 = 0;
        switch (coroutine_state_1)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            case 2: goto case_1_2;
            case 3: goto case_1_3;
            case 4: goto case_1_4;
            default: goto end_1;
        }
        case_1_0:
        ;
        if (game_state == kGameState_40_TransitionToDemo)
        {
            InitIoForGameplay();
            LoadStdBG3andSpriteTilesClearTilemaps();
            LoadInitialPalette();
            Samus_Initialize();
            LoadDemoRoomData();
        }
        else
        {
            if (loading_game_state != kLoadingGameState_5_Main)
                if (loading_game_state == kLoadingGameState_1F_StartingAtCeres)
                {
                    area_index = 6;
                    load_station_index = 0;
                    ClearTimerRam();
                }
                else if (loading_game_state == kLoadingGameState_22_EscapingCeres)
                {
                    area_index = 0;
                    load_station_index = 18;
                    LoadMirrorOfExploredMapTiles();
                }
            InitIoForGameplay();
            LoadStdBG3andSpriteTilesClearTilemaps();
            LoadInitialPalette();
            Samus_Initialize();
            LoadFromLoadStation();
        }
        case_1_1:
        ;
        if (StartGameplay_Async() != 0)
        {
            coroutine_state_1 = 1;
            return 1;
        }
        InitializeHud();
        {
            v0 = 32;
            v1 = 0;
            do
            {
                target_palettes[(v1 >> 1) + 192] = palette_buffer[(v1 >> 1) + 192];
                v1 += 2;
                v0 -= 2;
            }
            while (v0 != 0);
        }
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        EnableNMI();
        EnableEprojs();
        EnablePLMs();
        EnablePaletteFx();
        EnableHdmaObjects();
        EnableAnimtiles();
        SetLiquidPhysicsType();
        if (!(game_state == kGameState_40_TransitionToDemo))
            goto else_3;
        loop_counter_transfer_enemies_to_vram = 6;
        again_2:
        ;
        TransferEnemyTilesToVramAndInit();
        case_1_2:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_1 = 2;
            return 1;
        }
        --loop_counter_transfer_enemies_to_vram;
        ;
        if ((loop_counter_transfer_enemies_to_vram & 0x8000) == 0)
            goto again_2;
        ;
        r18 = get_DemoRoomData((ushort)(kDemoRoomData[demo_set] + 18 * (demo_scene - 1)))->demo_code_ptr;
        CallDemoRoomDataFunc((uint)(r18 | 0x820000));
        ++game_state;
        v7 = 512;
        v8 = 0;
        do
        {
            palette_buffer[v8 >> 1] = target_palettes[v8 >> 1];
            v8 += 2;
            v7 -= 2;
        }
        while (v7 != 0);
        goto end_3;
        else_3:
        ;
        if (!(loading_game_state == kLoadingGameState_22_EscapingCeres))
            goto else_5;
        QueueMusic_Delayed8(5);
        loop_counter_transfer_enemies_to_vram = 15;
        again_4:
        ;
        TransferEnemyTilesToVramAndInit();
        case_1_3:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_1 = 3;
            return 1;
        }
        --loop_counter_transfer_enemies_to_vram;
        ;
        if ((loop_counter_transfer_enemies_to_vram & 0x8000) == 0)
            goto again_4;
        ;
        ++game_state;
        v2 = 512;
        v3 = 0;
        do
        {
            palette_buffer[v3 >> 1] = target_palettes[v3 >> 1];
            v3 += 2;
            v2 -= 2;
        }
        while (v2 != 0);
        goto end_5;
        else_5:
        ;
        loop_counter_transfer_enemies_to_vram = 6;
        again_6:
        ;
        TransferEnemyTilesToVramAndInit();
        case_1_4:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_1 = 4;
            return 1;
        }
        --loop_counter_transfer_enemies_to_vram;
        ;
        if ((loop_counter_transfer_enemies_to_vram & 0x8000) == 0)
            goto again_6;
        ;
        game_state = kGameState_7_MainGameplayFadeIn;
        v4 = 512;
        v5 = 0;
        do
        {
            palette_buffer[v5 >> 1] = target_palettes[v5 >> 1];
            v5 += 2;
            v4 -= 2;
        }
        while (v4 != 0);
        if (loading_game_state == kLoadingGameState_1F_StartingAtCeres)
        {
            palette_buffer[223] = 0;
            CallSomeSamusCode(8);
        }
        else
            CallSomeSamusCode(9);
        end_5:
        ;
        end_3:
        ;
        end_1:
        ;
        coroutine_state_1 = 0;
        return 0;
    }

    public static void InitIoForGameplay()  // 0x82819B
    {
        InitCpuForGameplay();
        InitPpuForGameplay();
    }

    public static void InitCpuForGameplay()  // 0x8281A4
    {
        WriteReg(NMITIMEN, 1);
        reg_NMITIMEN = 1;
        WriteReg(WRIO, 0);
        WriteReg(WRMPYA, 0);
        WriteReg(WRMPYB, 0);
        WriteReg(WRDIVL, 0);
        WriteReg(WRDIVH, 0);
        WriteReg(WRDIVB, 0);
        WriteReg(HTIMEL, 0);
        WriteReg(HTIMEH, 0);
        WriteReg(VTIMEL, 0);
        WriteReg(VTIMEH, 0);
        WriteReg(MDMAEN, 0);
        WriteReg(HDMAEN, 0);
        reg_HDMAEN = 0;
        WriteReg(MEMSEL, 1);
        reg_MEMSEL = 1;
    }

    public static void InitPpuForGameplay()  // 0x8281DD
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(OAMADDL, 0);
        Lo(ref reg_OAMaddr_UNUSED) = 0;
        WriteReg(OAMADDH, 0x80);
        Hi(ref reg_OAMaddr_UNUSED) = 0x80;
        WriteReg(OAMDATA, 0);
        WriteReg(OAMDATA, 0);
        WriteReg(BGMODE, 9);
        reg_BGMODE = 9;
        WriteReg(MOSAIC, 0);
        reg_MOSAIC = 0;
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 4;
        WriteReg(BG34NBA, 4);
        reg_BG1SC = 81;
        WriteReg(BG1SC, 0x51);
        reg_BG2SC = 73;
        WriteReg(BG2SC, 0x49);
        reg_BG3SC = 90;
        WriteReg(BG3SC, 0x5A);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        WriteReg(VMAIN, 0);
        WriteReg(W12SEL, 0);
        reg_W12SEL = 0;
        WriteReg(W12SEL, 0);
        reg_W12SEL = 0;
        WriteReg(W34SEL, 0);
        reg_W34SEL = 0;
        WriteReg(WOBJSEL, 0);
        reg_WOBJSEL = 0;
        WriteReg(WH0, 0);
        reg_WH0 = 0;
        WriteReg(WH1, 0);
        reg_WH1 = 0;
        WriteReg(WH2, 0);
        reg_WH2 = 0;
        WriteReg(WH3, 0);
        reg_WH3 = 0;
        WriteReg(WBGLOG, 0);
        reg_WBGLOG = 0;
        WriteReg(WOBJLOG, 0);
        reg_WOBJLOG = 0;
        WriteReg(TM, 0x17);
        reg_TM = 23;
        WriteReg(TMW, 0);
        reg_TMW = 0;
        WriteReg(TS, 0);
        reg_TS = 0;
        WriteReg(TSW, 0);
        reg_TSW = 0;
        WriteReg(CGWSEL, 0);
        next_gameplay_CGWSEL = 0;
        WriteReg(CGADSUB, 0);
        next_gameplay_CGADSUB = 0;
        WriteReg(COLDATA, 0xE0);
        WriteReg(SETINI, 0);
        reg_SETINI = 0;
        oam_next_ptr = 0;
        memset7E((ushort*)Ptr(ref ram3000), 0, 0x7FE);
        memset7E((ushort*)Ptr(ref ram4000), 0x6F, 0x7FE);
        memset7E(ram4000.bg2_tilemap, 0x2C0F, 0xFE);
    }

    public static void LoadInitialPalette()  // 0x8282C5
    {
        short v0;
        v0 = 512;
        ushort v1 = 0;
        do
        {
            palette_buffer[v1 >> 1] = kInitialPalette[v1 >> 1];
            v1 += 2;
            v0 -= 2;
        }
        while (v0 != 0);
    }

    private static readonly StartDmaCopy* unk_8282F8 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xb200, bank = 0x9a }, das = 0x2000 }], 1, at: 0x8282F8);
    private static readonly StartDmaCopy* unk_828318 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xd200, bank = 0x9a }, das = 0x2e00 }], 1);
    private static readonly StartDmaCopy* unk_828338 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7e }, das = 0x1000 }], 1, at: 0x828338);
    private static readonly StartDmaCopy* unk_828358 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7e }, das = 0x0800 }], 1, at: 0x828358);
    public static void LoadStdBG3andSpriteTilesClearTilemaps()  // 0x8282E2
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x40);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8282F8);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828318);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x50);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828338);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x58);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828358);
        WriteReg(MDMAEN, 2);
    }

    public static byte GameState_32_MadeItToCeresElevator()  // 0x828367
    {
        if (timer_status != 0)
            DrawTimer();
        if (GameState_8_MainGameplay() != 0)
            return 1;
        bool v0 = (--reached_ceres_elevator_fade_timer & 0x8000) != 0;
        if (reached_ceres_elevator_fade_timer == 0 || v0)
        {
            ++game_state;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
        }
        return 0;
    }

    public static byte GameState_33_BlackoutFromCeres()  // 0x828388
    {
        if (timer_status != 0)
            DrawTimer();
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            WaitUntilEndOfVblankAndClearHdma();
            DisableIrqInterrupts();
            fx_layer_blending_config_a = 0;
            cur_irq_handler = 0;
            next_gameplay_CGWSEL = 0;
            next_gameplay_CGADSUB = 0;
            reg_TM = 16;
            reg_TS = 0;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_BGMODE = 9;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            loading_game_state = kLoadingGameState_22_EscapingCeres;
            game_state = 34;
            SaveToSram(selected_save_slot);
            cinematic_function = Low(Fn.CinematicFunctionBlackoutFromCeres);
            ceres_status = 0;
            timer_status = 0;
            QueueMusic_Delayed8(0);
            QueueSfx1_Max15(2);
            QueueSfx2_Max15(0x71);
            QueueSfx3_Max15(1);
        }
        return 0;
    }

    public static byte GameState_35_TimeUp()  // 0x828411
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        palette_change_denom = 8;
        if (AdvancePaletteFadeForAllPalettes() != 0)
        {
            game_state = kGameState_36_WhitingOutFromTimeUp;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
        }
        return 0;
    }

    public static byte GameState_36_WhitingOutFromTimeUp()  // 0x828431
    {
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            WaitUntilEndOfVblankAndClearHdma();
            DisableIrqInterrupts();
            fx_layer_blending_config_a = 0;
            cur_irq_handler = 0;
            next_gameplay_CGWSEL = 0;
            next_gameplay_CGADSUB = 0;
            reg_TM = 16;
            reg_TS = 0;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_BGMODE = 9;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ceres_status = 0;
            timer_status = 0;
            QueueSfx1_Max15(2);
            QueueSfx2_Max15(0x71);
            QueueSfx3_Max15(1);
            if (CheckEventHappened(0xE) != 0)
            {
                game_options_screen_index = 0;
                menu_index = 0;
                for (int i = 254; i >= 0; i -= 2)
                    eproj_y_subpos[(i >> 1) + 15] = 0;
                game_state = kGameState_25_SamusNoHealth;
            }
            else
            {
                game_state = kGameState_37_CeresGoesBoomWithSamus;
                cinematic_function = Low(Fn.CinematicFunctionBlackoutFromCeres);
            }
        }
        return 0;
    }

    public static byte GameState_38_SamusEscapesFromZebes()  // 0x8284BD
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            WaitUntilEndOfVblankAndClearHdma();
            DisableIrqInterrupts();
            fx_layer_blending_config_a = 0;
            next_gameplay_CGWSEL = 0;
            next_gameplay_CGADSUB = 0;
            reg_TM = 16;
            reg_TS = 0;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_BGMODE = 9;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            game_state = kGameState_39_EndingAndCredits;
            cinematic_function = Low(Fn.CinematicFunctionEscapeFromCebes);
            timer_status = 0;
            QueueMusic_Delayed8(0);
            QueueSfx1_Max15(2);
            QueueSfx2_Max15(0x71);
            QueueSfx3_Max15(1);
        }
        return 0;
    }

    public static byte GameState_41_TransitionToDemo()  // 0x82852D
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HdmaObjectHandler();
        ++game_state;
        reg_INIDISP = 15;
        return 0;
    }

    public static byte GameState_42_PlayingDemo_Async()  // 0x828548
    {
        switch (coroutine_state_3)
        {
            case 0: goto case_1_0;
            case 2: goto case_1_1;
            case 1: goto case_1_2;
            default: goto end_1;
        }
        case_1_0:
        ;
        case_1_1:
        ;
        if (GameState_8_MainGameplay() != 0)
        {
            coroutine_state_3 = 2;
            return 1;
        }
        if (joypad1_newkeys != 0)
        {
            substate = 1;
            goto LABEL_10;
        }
        demo_timer--;
        if (!(demo_timer == 0 || (demo_timer & 0x8000) != 0))
            goto end_3;
        substate = 0;
        my_counter = 90;
        next_2:
        ;
        case_1_2:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_3 = 1;
            return 1;
        }
        if (joypad1_newkeys != 0)
            goto end_2;
        if (--my_counter == 0)
            goto LABEL_10;
        goto next_2;
        end_2:
        ;
        substate = 1;
        LABEL_10:
        ++game_state;
        debug_disable_sounds = 0;
        reg_INIDISP = 0x80;
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        end_3:
        ;
        end_1:
        ;
        coroutine_state_3 = 0;
        return 0;
    }

    public static byte GameState_43_TransitionFromDemo()  // 0x828593
    {
        if (substate != 1)
            CheckForNextDemo();
        EnableNMI();
        ++game_state;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        WaitUntilEndOfVblankAndClearHdma();
        DisableIrqInterrupts();
        fx_layer_blending_config_a = 0;
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        DisablePaletteFx();
        ClearPaletteFXObjects();
        for (int i = 656; i >= 0; i -= 2)
            *(ushort*)((byte*)Ptr(ref eproj_enable_flag) + i) = 0;
        for (int j = 538; j >= 0; j -= 2)
            *(ushort*)((byte*)Ptr(ref hud_item_tilemap_palette_bits) + j) = 0;
        next_gameplay_CGWSEL = 0;
        next_gameplay_CGADSUB = 0;
        reg_TM = 16;
        reg_TS = 0;
        reg_TMW = 0;
        reg_TSW = 0;
        return 0;
    }

    public static byte GameState_44_TransitionFromDemo()  // 0x8285FB
    {
        game_state = kGameState_1_OpeningCinematic;
        if ((substate & 0x8000) != 0)
            game_state = kGameState_40_TransitionToDemo;
        else if (substate != 0)
        {
            LoadTitleSequenceGraphics();
            eproj_x_pos[4] = 2;
            cinematic_function = Low(Fn.CinematicFunctionNone);
        }
        else
        {
            QueueMusic_Delayed8(0);
            debug_disable_sounds = 0;
            cinematic_function = Low(Fn.CinematicFunctionOpening);
        }
        return 0;
    }

    public static void CheckForNextDemo()  // 0x828637
    {
        if (*(ushort*)RomPtr(0x82, (ushort)(kDemoRoomData[demo_set] + 18 * demo_scene)) == 0xFFFF)
        {
            substate = 0;
            ushort v0 = (ushort)(demo_set + 1);
            if (v0 >= num_demo_sets)
                v0 = 0;
            demo_set = v0;
            demo_scene = 0;
        }
        else
            substate = 0x8000;
    }

    public static void LoadDemoRoomData()  // 0x828679
    {
        DemoRoomData* drd;
        door_def_ptr = 0;
        drd = get_DemoRoomData((ushort)(18 * demo_scene + kDemoRoomData[demo_set]));
        room_ptr = drd->room_ptr_;
        door_def_ptr = drd->door_ptr;
        layer1_x_pos = drd->screen_x_pos;
        bg1_x_offset = layer1_x_pos;
        layer1_y_pos = drd->screen_y_pos;
        bg1_y_offset = layer1_y_pos;
        samus_y_pos = (ushort)(layer1_y_pos + drd->samus_x_offs);
        samus_prev_y_pos = samus_y_pos;
        samus_x_pos = (ushort)(drd->samus_y_offs + layer1_x_pos + 128);
        samus_prev_x_pos = samus_x_pos;
        demo_timer = drd->demo_length;
        Lo(ref area_index) = get_RoomDefHeader(room_ptr)->area_index_;
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
        ++demo_scene;
        ushort v1 = 0;
        do
        {
            int v2 = v1 >> 1;
            *(ushort*)&room_chozo_bits[v1] = 0xffff;
            *(ushort*)&item_bit_array[v1] = 0xffff;
            UNUSED_word_7ED8F0[v2] = 0xffff;
            *(ushort*)&map_station_byte_array[v1] = 0xffff;
            *(ushort*)&used_save_stations_and_elevators[v1] = 0xffff;
            *(ushort*)&used_save_stations_and_elevators[v1 + 8] = 0xffff;
            *(ushort*)&opened_door_bit_array[v1] = 0;
            *(ushort*)&events_that_happened[v1] = 0;
            *(ushort*)&boss_bits_for_area[v1] = 0;
            v1 += 2;
        }
        while ((short)(v1 - 8) < 0);
        do
        {
            int v3 = v1 >> 1;
            *(ushort*)&room_chozo_bits[v1] = 0xffff;
            *(ushort*)&item_bit_array[v1] = 0xffff;
            *(ushort*)&opened_door_bit_array[v1] = 0;
            v1 += 2;
        }
        while ((short)(v1 - 64) < 0);
        ushort v4 = 0;
        do
        {
            explored_map_tiles_saved[v4 >> 1] = 0;
            v4 += 2;
        }
        while ((short)(v4 - 1536) < 0);
        samus_max_reserve_health = 0;
        samus_reserve_health = 0;
        reserve_health_mode = 0;
        loading_game_state = kLoadingGameState_0_Intro;
        debug_disable_minimap = 0;
    }

    public static void DemoRoom_ChargeBeamRoomScroll21()  // 0x82891A
    {
        scrolls[33] = 0;
    }

    public static void DemoRoom_SetBG2TilemapBase()  // 0x828925
    {
        *(ushort*)Ptr(ref reg_BG2SC) = 74;
    }

    public static void DemoRoom_SetKraidFunctionTimer()  // 0x82892B
    {
        enemy_data[0].ai_preinstr = 60;
    }

    public static void DemoRoom_SetBrinstarBossBits()  // 0x828932
    {
        boss_bits_for_area[1] = 1;
    }

    public static byte GameState_29_DebugGameOverMenu()  // 0x8289DB
    {
        DebugGameOverMenu();
        return 0;
    }

    public static byte GameState_26_GameOverMenu()  // 0x8289E0
    {
        GameOverMenu();
        return 0;
    }

    public static byte GameState_5_FileSelectMap()  // 0x8289EA
    {
        FileSelectMap();
        return 0;
    }

    public static void HandleSoundEffects()
    {
        if ((sbyte)(sound_handler_downtime - 1) >= 0)
        {
            Lo(ref sound_handler_downtime) = (byte)(sound_handler_downtime - 1);
            RtlApuWrite(APUI01, 0);
            sfx_cur[0] = 0;
            RtlApuWrite(APUI02, 0);
            sfx_cur[1] = 0;
            RtlApuWrite(APUI03, 0);
            sfx_cur[2] = 0;
        }
        else
            for (int i = 0; i < 3; ++i)
                kSfxHandlers[Within(sfx_state[i], kSfxHandlers.Length)]((ushort)i);
    }

    public static void SfxHandlers_0_SendToApu(ushort j)  // 0x828A2C
    {
        if (sfx_readpos[j] != sfx_writepos[j])
        {
            byte v2 = (byte)(sfx_readpos[j] + j * 16);
            byte v3 = sfx1_queue[v2];
            RtlApuWrite((uint)(j + APUI01), v3);
            sfx_cur[j] = v3;
            sfx_readpos[j] = (byte)(v2 + 1 & 0xF);
            ++sfx_state[j];
        }
    }

    public static void SfxHandlers_1_WaitForAck(ushort j)  // 0x828A55
    {
        byte v1 = sfx_cur[j];
        ++sfx_state[j];
        sfx_clear_delay[j] = 6;
    }

    public static void SfxHandlers_2_ClearRequest(ushort j)  // 0x828A6C
    {
        if (sfx_clear_delay[j]-- == 1)
        {
            sfx_cur[j] = 0;
            ++sfx_state[j];
        }
    }

    public static void SfxHandlers_3_WaitForAck(ushort j)  // 0x828A7C
    {
        byte v1 = sfx_cur[j];
        sfx_state[j] = 0;
        SfxHandlers_0_SendToApu(j);
    }

    public static void SfxHandlers_4_Reset(ushort j)  // 0x828A90
    {
        if (sfx_clear_delay[j]-- == 1)
            sfx_state[j] = 0;
    }

    public static void ResetSoundQueues()  // 0x828A9A
    {
        *(ushort*)sfx_readpos = 0;
        *(ushort*)&sfx_readpos[2] = 0;
        *(ushort*)&sfx_writepos[1] = 0;
        *(ushort*)sfx_state = 0;
        sfx_state[2] = 0;
    }

    public static byte GameState_3_Null()
    {
        return 0;
    }

    public static byte GameState_37_CeresGoesBoomWithSamus()  // 0x828B0E
    {
        return GameState_37_CeresGoesBoomWithSamus_();
    }

    public static byte GameState_39_EndingAndCredits()  // 0x828B13
    {
        return GameState_39_EndingAndCredits_();
    }

    public static byte GameState_7_MainGameplayFadeIn()  // 0x828B20
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++game_state;
        }
        return 0;
    }

    public static byte GameState_28_Unused()  // 0x828B3F
    {
        GameState_28_Unused_();
        return 0;
    }

    public static byte GameState_8_MainGameplay()  // 0x828B44
    {
        int debug_scrolling_enabled = 0;
        switch (coroutine_state_1)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            case 2: goto case_1_2;
            default: goto end_1;
        }
        case_1_0:
        ;
        DetermineWhichEnemiesToProcess();
        if (1 == 0)
            goto end_3;
        PaletteFxHandler();
        HandleControllerInputForGamePhysics();
        if (debug_disable_sprite_interact == 0)
            SamusProjectileInteractionHandler();
        EnemyMain();
        if (queued_message_box_index == 0)
            goto end_2;
        case_1_1:
        ;
        if (DisplayMessageBox_Async(queued_message_box_index) != 0)
        {
            coroutine_state_1 = 1;
            return 1;
        }
        queued_message_box_index = 0;
        end_2:
        ;
        HandleSamusMovementAndPause();
        EprojRunAll();
        case_1_2:
        ;
        if (PlmHandler_Async() != 0)
        {
            coroutine_state_1 = 2;
            return 1;
        }
        AnimtilesHandler();
        if (debug_disable_sprite_interact == 0)
        {
            EprojSamusCollDetect();
            EprojProjCollDet();
            ProcessEnemyPowerBombInteraction();
        }
        MainScrollingRoutine();
        debug_scrolling_enabled = 0;
        if (debug_scrolling_enabled != 0)
            DebugScrollPosSaveLoad();
        DrawSamusEnemiesAndProjectiles();
        QueueEnemyBG2TilemapTransfers();
        end_3:
        ;
        HandleHudTilemap();
        CalculateLayer2PosAndScrollsWhenScrolling();
        RunRoomMainCode();
        HandleSamusOutOfHealthAndGameTile();
        HandleRoomShaking();
        DecrementSamusTimers();
        end_1:
        ;
        coroutine_state_1 = 0;
        return 0;
    }

    public static byte GameState_12_Pausing_Darkening_Async()  // 0x828CCF
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++game_state;
        }
        return 0;
    }

    public static void CallPauseHook(uint ea)
    {
        switch (ea)
        {
            case Fn.PauseHook_Empty: return;
            case Fn.PauseHook_DraygonRoom: PauseHook_DraygonRoom(); return;
            case Fn.PauseHook_Kraid: PauseHook_Kraid(); return;
            default: Unreachable(); break;
        }
    }

    public static byte CallUnpauseHook_Async(uint ea)
    {
        switch (ea)
        {
            case Fn.PauseHook_Empty: return 0;
            case Fn.UnpauseHook_DraygonRoom: return UnpauseHook_DraygonRoom();
            case Fn.UnpauseHook_Kraid_IsDead: return UnpauseHook_Kraid_IsDead();
            case Fn.UnpauseHook_Kraid_IsAlive: return UnpauseHook_Kraid_IsAlive();
            case Fn.Kraid_UnpauseHook_IsSinking: return Kraid_UnpauseHook_IsSinking();
            case Fn.MotherBrainsBody_UnpauseHook: return MotherBrainsBody_UnpauseHook();
            default:
                Unreachable();
                return 0;
        }
    }

    public static byte GameState_13_Pausing_Async()  // 0x828CEF
    {
        DisableHdmaObjects();
        reg_HDMAEN = 0;
        WriteReg(HDMAEN, 0);
        DisableAnimtiles();
        BackupBG2TilemapForPauseMenu();
        CallPauseHook(Load24(Ptr(ref pause_hook)));
        CancelSoundEffects();
        BackupSomeGfxStateForPause();
        LoadPauseMenuTilesAndClearBG2();
        LoadPauseScreenBaseTilemaps();
        LoadPauseMenuMapTilemapAndAreaLabel();
        BackupGameplayPalettesAndLoadForPause();
        ContinueInitPauseMenu();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        pausemenu_leftarrow_animation_frame = 0;
        pausemenu_palette_animation_timer = 1;
        map_scrolling_direction = 0;
        map_scrolling_speed_index = 0;
        QueueClearingOfFxTilemap();
        ++game_state;
        return 0;
    }

    public static void BackupBG2TilemapForPauseMenu()  // 0x828D51
    {
        WriteRegWord(VMADDL, (reg_BG2SC & 0xFC) << 8 | 1);
        WriteReg(VMAIN, 0x80);
        WriteReg(DMAP1, 0x81);
        WriteReg(BBAD1, 0x39);
        WriteRegWord(A1T1L, 0xDF5C);
        WriteReg(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x1000);
        WriteReg(DAS10, 0);
        WriteRegWord(A2A1L, 0);
        WriteReg(NTRL1, 0);
        WriteReg(MDMAEN, 2);
    }

    private static readonly StartDmaCopy* unk_828DAE = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xdf5c, bank = 0x7e }, das = 0x1000 }], 1, at: 0x828DAE);
    public static void RestoreBG2TilemapFromPauseScreen()  // 0x828D96
    {
        WriteRegWord(VMADDL, (reg_BG2SC & 0xFC) << 8);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828DAE);
        WriteReg(MDMAEN, 2);
    }

    public static void BackupSomeGfxStateForPause()  // 0x828DBD
    {
        pausemenu_bak_BG1SC = reg_BG1SC;
        pausemenu_bak_BG2SC = reg_BG2SC;
        pausemenu_bak_BG3SC = reg_BG3SC;
        pausemenu_bak_BG12NBA = reg_BG12NBA;
        pausemenu_bak_BG34NBA = reg_BG34NBA;
        pausemenu_bak_OBSEL = reg_OBSEL;
        pausemenu_bak_BG1HOFS = (byte)reg_BG1HOFS;
        pausemenu_bak_BG2HOFS = (byte)reg_BG2HOFS;
        pausemenu_bak_BG3HOFS = (byte)reg_BG3HOFS;
        pausemenu_bak_BG1VOFS = (byte)reg_BG1VOFS;
        pausemenu_bak_BG2VOFS = (byte)reg_BG2VOFS;
        pausemenu_bak_BG3VOFS = (byte)reg_BG3VOFS;
        pausemenu_bak_BGMODE = reg_BGMODE;
        pausemenu_bak_layer2_scroll_x = layer2_scroll_x;
        pausemenu_bak_layer2_scroll_y = layer2_scroll_y;
        pausemenu_bak_MOSAIC = reg_MOSAIC;
        pausemenu_bak_CGADSUB = next_gameplay_CGADSUB;
    }

    public static void RestoreSomeGfxStateForPause()  // 0x828E19
    {
        layer2_scroll_x = pausemenu_bak_layer2_scroll_x;
        layer2_scroll_y = pausemenu_bak_layer2_scroll_y;
        reg_BGMODE = pausemenu_bak_BGMODE;
        Lo(ref reg_BG3VOFS) = pausemenu_bak_BG3VOFS;
        Lo(ref reg_BG2VOFS) = pausemenu_bak_BG2VOFS;
        Lo(ref reg_BG1VOFS) = pausemenu_bak_BG1VOFS;
        Lo(ref reg_BG3HOFS) = pausemenu_bak_BG3HOFS;
        Lo(ref reg_BG2HOFS) = pausemenu_bak_BG2HOFS;
        Lo(ref reg_BG1HOFS) = pausemenu_bak_BG1HOFS;
        reg_OBSEL = pausemenu_bak_OBSEL;
        reg_BG34NBA = pausemenu_bak_BG34NBA;
        reg_BG12NBA = pausemenu_bak_BG12NBA;
        reg_BG3SC = pausemenu_bak_BG3SC;
        reg_BG2SC = pausemenu_bak_BG2SC;
        reg_BG1SC = pausemenu_bak_BG1SC;
        reg_MOSAIC = pausemenu_bak_MOSAIC;
        next_gameplay_CGADSUB = pausemenu_bak_CGADSUB;
    }

    private static readonly StartDmaCopy* unk_828E8B = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x8000, bank = 0xb6 }, das = 0x4000 }], 1, at: 0x828E8B);
    private static readonly StartDmaCopy* unk_828EAB = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xc000, bank = 0xb6 }, das = 0x2000 }], 1, at: 0x828EAB);
    private static readonly StartDmaCopy* unk_828ECB = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xb200, bank = 0x9a }, das = 0x2000 }], 1, at: 0x828ECB);
    public static void LoadPauseMenuTilesAndClearBG2()  // 0x828E75
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828E8B);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x20);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828EAB);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, Code8(0x828EBD, 0x40));
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828ECB);
        WriteReg(MDMAEN, 2);
    }

    private static readonly StartDmaCopy* unk_828EF0 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe000, bank = 0xb6 }, das = 0x0800 }], 1, at: 0x828EF0);
    private static readonly StartDmaCopy* unk_828F10 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x80, a1 = new LongPtr { addr = 0xe400, bank = 0xb6 }, das = 0x0400 }], 1, at: 0x828F10);
    private static readonly StartDmaCopy* unk_828F30 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x80, a1 = new LongPtr { addr = 0xe800, bank = 0xb6 }, das = 0x0800 }], 1, at: 0x828F30);
    public static void LoadPauseScreenBaseTilemaps()  // 0x828EDA
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x38);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_828EF0);
        WriteReg(MDMAEN, 2);
        WriteReg(WMADDL, 0);
        WriteReg(WMADDM, 0x34);
        WriteReg(WMADDH, 0x7E);
        SetupDmaTransfer(unk_828F10);
        WriteReg(MDMAEN, 2);
        WriteReg(WMADDL, 0);
        WriteReg(WMADDM, 0x38);
        WriteReg(WMADDH, 0x7E);
        SetupDmaTransfer(unk_828F30);
        WriteReg(MDMAEN, 2);
        ushort v0 = addr_kDummySamusWireframeTilemap;
        ushort v1 = 236;
        int m = 17;
        do
        {
            int n = 8;
            do
            {
                ram3000.pause_menu_map_tilemap[v1++] = *(ushort*)RomPtr(0x82, v0);
                v0 += 2;
            }
            while (--n != 0);
            v1 += 8;
        }
        while (--m != 0);
        WriteSamusWireframeTilemap();
        LoadEqupmentScreenReserveHealthTilemap();
    }

    public static void LoadEqupmentScreenReserveHealthTilemap()  // 0x828F70
    {
        if (samus_max_reserve_health != 0)
        {
            int r42 = samus_reserve_health / 100;
            int rest = samus_reserve_health % 100;
            int div10 = rest / 10;
            int mod10 = rest % 10;
            ram3800.cinematic_bg_tilemap[394] = (ushort)(mod10 + Code(0x828FB6, 2052));
            ram3800.cinematic_bg_tilemap[393] = (ushort)(div10 + Code(0x828FC1, 2052));
            ram3800.cinematic_bg_tilemap[392] = (ushort)(r42 + Code(0x828FCB, 2052));
        }
    }

    public static void BackupGameplayPalettesAndLoadForPause()  // 0x828FD4
    {
        short v0;
        short v2;
        v0 = 512;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 384] = palette_buffer[v1];
            ++v1;
            v0 -= 2;
        }
        while (v0 != 0);
        v2 = 512;
        ushort v3 = 0;
        do
        {
            palette_buffer[v3 >> 1] = kPauseScreenPalettes[v3 >> 1];
            v3 += 2;
            v2 -= 2;
        }
        while (v2 != 0);
    }

    public static void ContinueInitPauseMenu()  // 0x829009
    {
        SetupPpuForPauseMenu();
        ResetPauseMenuAnimations();
        LoadEquipmentScreenEquipmentTilemaps();
        SetPauseScreenButtonLabelPalettes_0();
        UpdatePauseMenuLRStartVramTilemap();
        DetermineMapScrollLimits();
        SetupMapScrollingForPauseMenu(0x80);
    }

    public static void SetupMapScrollingForFileSelectMap()  // 0x829028
    {
        ResetPauseMenuAnimations();
        DetermineMapScrollLimits();
        reg_BG1HOFS = (ushort)(map_min_x_scroll + ((ushort)(map_max_x_scroll - map_min_x_scroll) >> 1) - 128);
        ushort r18 = (ushort)(8 * (room_x_coordinate_on_map + ((samus_x_pos & 0xFF00) >> 8)) - reg_BG1HOFS);
        short v0 = (short)(224 - r18);
        if ((short)(224 - r18) >= 0)
        {
            r18 = (ushort)(32 - r18);
            if ((r18 & 0x8000) == 0)
                reg_BG1HOFS -= r18;
        }
        else
        {
            r18 = (ushort)(224 - r18);
            reg_BG1HOFS -= (ushort)v0;
        }
        r18 = (ushort)(map_min_y_scroll + ((ushort)(map_max_y_scroll - map_min_y_scroll) >> 1) + 16);
        reg_BG1VOFS = (ushort)-(112 - r18 & 0xFFF8);
        r18 = (ushort)(8 * (room_y_coordinate_on_map + (byte)(samus_y_pos >> 8) + 1) + (112 - r18 & 0xFFF8));
        short v1 = (short)(64 - r18);
        if ((short)(64 - r18) >= 0)
        {
            r18 = (ushort)(64 - r18);
            reg_BG1VOFS -= (ushort)v1;
            if (Sign16(reg_BG1VOFS + 40))
                reg_BG1VOFS = 0xffd8;
        }
    }

    public static byte GameState_14_Paused_Async()  // 0x8290C8
    {
        DrawPauseMenuDuringFadeIn();
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++game_state;
        }
        return 0;
    }

    public static byte GameState_15_Paused_Async()  // 0x8290E8
    {
        ReleaseButtonsFilter(3);
        MainPauseRoutine();
        HandleHudTilemap();
        HandlePauseScreenPaletteAnimation();
        return 0;
    }

    public static void MainPauseRoutine()
    {
        kPauseMenuFuncs[Within(menu_index, kPauseMenuFuncs.Length)]();
    }

    public static void PauseMenu_0_MapScreen()  // 0x829120
    {
        HandlePauseScreenLR();
        HandlePauseScreenStart();
        HandleMapScrollArrows();
        MapScrolling();
        MapScreenDrawSamusPositionIndicator();
        DrawMapIcons();
        DisplayMapElevatorDestinations();
        pause_screen_mode = 0;
    }

    public static void PauseMenu_1_EquipmentScreen()  // 0x829142
    {
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
        EquipmentScreenMain();
        HandlePauseScreenLR();
        HandlePauseScreenStart();
        pause_screen_mode = 1;
    }

    public static void PauseMenu_2()  // 0x829156
    {
        DisplayMapElevatorDestinations();
        MapScreenDrawSamusPositionIndicator();
        DrawMapIcons();
        HandlePauseMenuLRPressHighlight();
        pause_screen_mode = 0;
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++menu_index;
        }
    }

    public static void PauseMenu_5()  // 0x829186
    {
        EquipmentScreenDrawItemSelector();
        EquipmentScreenDisplayReserveTankAmount();
        HandlePauseMenuLRPressHighlight();
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++menu_index;
        }
    }

    public static void PauseMenu_3_MapToEquipment_Load()  // 0x8291AB
    {
        DisplayMapElevatorDestinations();
        EquipmentScreenSetupReserveMode();
        EquipmentScreenTransferBG1Tilemap();
        pause_screen_mode = 1;
        SetPauseScreenButtonLabelPalettes();
        pausemenu_lr_animation_frame = 0;
        pausemenu_lr_animation_timer = *(ushort*)kPauseLrHighlightAnimData;
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        ++menu_index;
    }

    public static void PauseMenu_6_EquipmentToMap_Load()  // 0x8291D7
    {
        DisplayMapElevatorDestinations();
        LoadPauseMenuMapTilemapAndAreaLabel();
        SetPauseScreenButtonLabelPalettes();
        pausemenu_lr_animation_frame = 0;
        pausemenu_lr_animation_timer = *(ushort*)kPauseLrHighlightAnimData;
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        pause_screen_mode = 0;
        ++menu_index;
    }

    public static void PauseMenu_7_EquipmentToMap_FadeIn()  // 0x829200
    {
        MapScreenDrawSamusPositionIndicator();
        DrawMapIcons();
        DisplayMapElevatorDestinations();
        pause_screen_mode = 0;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ushort v0 = pausemenu_button_label_mode;
            if (pausemenu_button_label_mode != 0)
                v0 = 1;
            menu_index = v0;
        }
    }

    public static void PauseMenu_4_MapToEquipment_FadeIn()  // 0x829231
    {
        EquipmentScreenDrawItemSelector();
        EquipmentScreenDisplayReserveTankAmount();
        pause_screen_mode = 1;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ushort v0 = pausemenu_button_label_mode;
            if (pausemenu_button_label_mode != 0)
                v0 = 1;
            menu_index = v0;
        }
    }

    public static void MapScrolling()
    {
        kMapScrollingFuncs[Within(map_scrolling_direction, kMapScrollingFuncs.Length)]();
    }

    public static void MapScrolling_0_None()  // 0x829278
    {
        map_scrolling_gear_switch_timer = 4;
    }

    public static ushort MapScrolling_GetSpeedIndex()  // 0x82927F
    {
        ushort result = map_scrolling_speed_index;
        if (map_scrolling_gear_switch_timer == 0)
            return (ushort)(map_scrolling_speed_index + 32);
        return result;
    }

    public static void MapScrolling_1_Left()
    {
        reg_BG1HOFS -= kMapScrollingSpeedTable[MapScrolling_GetSpeedIndex() >> 1];
        MapScrolling_Common();
    }

    public static void MapScrolling_Common()  // 0x829299
    {
        ++map_scrolling_speed_index;
        if ((++map_scrolling_speed_index & 0xF) == 0)
        {
            QueueSfx1_Max6(0x36);
            map_scrolling_direction = 0;
            map_scrolling_speed_index = 0;
            if (map_scrolling_gear_switch_timer != 0)
                --map_scrolling_gear_switch_timer;
        }
    }

    public static void MapScrolling_2_Right()  // 0x8292BD
    {
        reg_BG1HOFS += kMapScrollingSpeedTable[MapScrolling_GetSpeedIndex() >> 1];
        MapScrolling_Common();
    }

    public static void MapScrolling_3_Up()  // 0x8292CA
    {
        reg_BG1VOFS -= kMapScrollingSpeedTable[MapScrolling_GetSpeedIndex() >> 1];
        MapScrolling_Common();
    }

    public static void MapScrolling_4_Down()  // 0x8292D7
    {
        reg_BG1VOFS += kMapScrollingSpeedTable[MapScrolling_GetSpeedIndex() >> 1];
        MapScrolling_Common();
    }

    public static byte GameState_16_Unpausing_Async()  // 0x829324
    {
        HighlightPauseScreenButton();
        DrawPauseMenuDuringFadeout();
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++game_state;
        }
        return 0;
    }

    public static void DrawPauseMenuDuringFadeout()  // 0x82934B
    {
        if (pause_screen_mode == 1)
        {
            EquipmentScreenDrawItemSelector();
            EquipmentScreenDisplayReserveTankAmount();
            HandlePauseMenuLRPressHighlight();
        }
        else
        {
            DisplayMapElevatorDestinations();
            DrawMapIcons();
            MapScreenDrawSamusPositionIndicator();
        }
    }

    public static byte GameState_17_Unpausing_Async()  // 0x829367
    {
        switch (coroutine_state_1)
        {
            case 0:
                ClearSamusBeamTiles();
                ContinueInitGameplayResume();
                ResumeGameplay();
                RestoreSomeGfxStateForPause();
                RestoreBG2TilemapFromPauseScreen();
                screen_fade_delay = 1;
                screen_fade_counter = 1;
                goto case 1;
            case 1:
                if (CallUnpauseHook_Async(Load24(Ptr(ref unpause_hook))) != 0)
                {
                    coroutine_state_1 = 1;
                    return 1;
                }
                EnableHdmaObjects();
                EnableAnimtiles();
                QueueSamusMovementSfx();
                ++game_state;
                break;
        }
        coroutine_state_1 = 0;
        return 0;
    }

    public static byte GameState_18_Unpausing()  // 0x8293A1
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            game_state = kGameState_8_MainGameplay;
        }
        return 0;
    }

    private static readonly StartDmaCopy* unk_8293E9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7e }, das = 0x1000 }], 1, at: 0x8293E9);
    public static void LoadPauseMenuMapTilemapAndAreaLabel()  // 0x8293C3
    {
        reg_BG1HOFS = reg_BG4HOFS;
        reg_BG1VOFS = reg_BG4VOFS;
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x30);
        WriteReg(VMAIN, 0x80);
        LoadPauseMenuMapTilemap();
        SetupDmaTransfer(unk_8293E9);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0xAA);
        WriteReg(VMADDH, 0x38);
        WriteReg(VMAIN, 0x80);
        WriteReg(DMAP1, 1);
        WriteReg(BBAD1, 0x18);
        WriteReg(DAS1L, 0x18);
        WriteReg(DAS1H, 0);
        ushort v0 = area_index;
        if (!Sign16(area_index - 7))
            v0 = 0;
        WriteRegWord(A1T1L, kPauseAreaLabelTilemap[v0]);
        WriteReg(A1B1, 0x82);
        WriteReg(MDMAEN, 2);
    }

    public static void LoadPauseMenuMapTilemap()  // 0x82943D
    {
        ushort v0 = area_index;
        if (!Sign16(area_index - 7))
            v0 = 0;
        ushort* r0 = (ushort*)RomPtr(Load24(&kPauseMenuMapTilemaps[v0]));
        ushort* r3 = (ushort*)Ptr(ref ram4000);
        ushort* r6 = (ushort*)RomPtr(0x82, kPauseMenuMapData[v0]);
        ushort* r9 = (ushort*)map_tiles_explored;
        if (map_station_byte_array[area_index] != 0)
        {
            ushort r38 = swap16(*r6++);
            ushort r40 = swap16(*r9++);
            ushort v8 = 0;
            int v9 = 16;
            do
            {
                ushort v10 = r0[v8 >> 1];
                bool v11 = r40 >> 15 != 0;
                r40 *= 2;
                if (v11)
                {
                    v10 &= 0xfbff;
                    r38 *= 2;
                }
                else
                {
                    v11 = r38 >> 15 != 0;
                    r38 *= 2;
                    if (!v11)
                        v10 = 31;
                }
                r3[v8 >> 1] = v10;
                if (--v9 == 0)
                {
                    v9 = 16;
                    r38 = swap16(*r6++);
                    r40 = swap16(*r9++);
                }
                v8 += 2;
            }
            while ((short)(v8 - 4096) < 0);
        }
        else
        {
            ushort v1 = 0;
            ushort v2 = 0;
            byte r18 = 0;
            while (true)
            {
                byte t = map_tiles_explored[v2];
                map_tiles_explored[v2] <<= 1;
                if ((t & 0x80) == 0)
                    r3[v1 >> 1] = 0x1f;
                else
                {
                    ++map_tiles_explored[v2];
                    r3[v1 >> 1] = (ushort)(r0[v1 >> 1] & 0xFBFF);
                }
                v1 += 2;
                if (++r18 >= 8)
                {
                    r18 = 0;
                    if ((short)(++v2 - 256) >= 0)
                        break;
                }
            }
        }
    }

    public static void DrawRoomSelectMap()  // 0x829517
    {
        reg_BG12NBA = 51;
        reg_TM = 19;
        reg_BG1VOFS = 0xffd8;
        ushort v0 = area_index;
        if (!Sign16(area_index - 7))
            v0 = 0;
        ushort* r0 = (ushort*)RomPtr(Load24(&kPauseMenuMapTilemaps[v0]));
        ushort* r3 = (ushort*)Ptr(ref ram3000);
        ushort* r6 = (ushort*)RomPtr(0x82, kPauseMenuMapData[v0]);
        ushort* r9 = (ushort*)map_tiles_explored;
        if (map_station_byte_array[area_index] != 0)
        {
            ushort r38 = swap16(*r6++);
            ushort r40 = swap16(*r9++);
            ushort v9 = 0;
            int v10 = 16;
            do
            {
                ushort v11 = r0[v9 >> 1];
                bool v12 = r40 >> 15 != 0;
                r40 *= 2;
                if (v12)
                {
                    v11 &= 0xfbff;
                    r38 *= 2;
                }
                else
                {
                    v12 = r38 >> 15 != 0;
                    r38 *= 2;
                    if (!v12)
                        v11 = 31;
                }
                r3[v9 >> 1] = v11;
                if (--v10 == 0)
                {
                    v10 = 16;
                    r38 = swap16(*r6++);
                    r40 = swap16(*r9++);
                }
                v9 += 2;
            }
            while ((short)(v9 - 4096) < 0);
        }
        else
        {
            ushort v1 = 0;
            ushort v2 = 0;
            byte r18 = 0;
            while (true)
            {
                byte what = map_tiles_explored[v2];
                map_tiles_explored[v2] <<= 1;
                if ((what & 0x80) == 0)
                    r3[v1 >> 1] = 0xf;
                else
                {
                    ++map_tiles_explored[v2];
                    r3[v1 >> 1] = (ushort)(r0[v1 >> 1] & -1025);
                }
                v1 += 2;
                r18++;
                if (!Sign8(r18 - 8))
                {
                    r18 = 0;
                    if ((short)(++v2 - 256) >= 0)
                        break;
                }
            }
        }
        ushort v16 = vram_write_queue_tail;
        VramWriteEntry* v17 = gVramWriteEntry(vram_write_queue_tail);
        v17->size = 4096;
        v17->src.addr = Addr16(Ptr(ref ram3000));
        v17->src.bank = 126;
        v17->vram_dst = (ushort)((reg_BG1SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v16 + 7);
    }

    public static void DrawRoomSelectMapAreaLabel(ushort* dst)  // 0x829628
    {
        ushort* v2 = (ushort*)RomPtr(0x82, kPauseAreaLabelTilemap[area_index]);
        for (int i = 0; i < 12; i++)
            dst[i] = (ushort)(v2[i] & 0xEFFF);
    }

    public static void SetupMapScrollingForPauseMenu(ushort a)  // 0x829E27
    {
        short v1;
        short v2;
        reg_BG1HOFS = (ushort)(map_min_x_scroll + ((ushort)(map_max_x_scroll - map_min_x_scroll) >> 1) - 128);
        ushort r18 = (ushort)(8 * (room_x_coordinate_on_map + ((samus_x_pos & 0xFF00) >> 8)) - reg_BG1HOFS);
        v1 = (short)(224 - r18);
        if ((short)(224 - r18) >= 0)
        {
            r18 = (ushort)(32 - r18);
            if ((r18 & 0x8000) == 0)
                reg_BG1HOFS -= r18;
        }
        else
        {
            r18 = (ushort)(224 - r18);
            reg_BG1HOFS -= (ushort)v1;
        }
        r18 = (ushort)(map_min_y_scroll + ((ushort)(map_max_y_scroll - map_min_y_scroll) >> 1) + 16);
        reg_BG1VOFS = (ushort)-(a - r18 & 0xFFF8);
        r18 = (ushort)(8 * (room_y_coordinate_on_map + (byte)(samus_y_pos >> 8) + 1) + (a - r18 & 0xFFF8));
        v2 = (short)(64 - r18);
        if (v2 >= 0)
        {
            reg_BG1VOFS -= (ushort)v2;
            if (Sign16(reg_BG1VOFS + 40))
                reg_BG1VOFS = 0xffd8;
        }
    }

    public static ushort DetermineLeftmostMapColumn(byte* r0)
    {
        ushort v0;
        ushort result = 0;
        LABEL_2:
        v0 = (ushort)(result & 7);
        byte r18 = k0x80Shr[v0];
        ushort v2 = 0;
        while ((r18 & r0[v2]) == 0)
        {
            v2 += 4;
            if ((short)(v2 - 128) >= 0)
            {
                if ((short)(++result - 64) >= 0)
                    return 26;
                if ((result & 7) == 0)
                    r0 += 1;
                if (result == 32)
                    r0 += 123;
                goto LABEL_2;
            }
        }
        return result;
    }

    public static ushort DetermineRightmostMapColumn(byte* r0)  // 0x829FA9
    {
        ushort result = 63;
        LABEL_2:
        ;
        byte r18 = k0x80Shr_0[result & 7];
        ushort v1 = 0;
        while ((r18 & r0[v1]) == 0)
        {
            v1 += 4;
            if ((short)(v1 - 128) >= 0)
            {
                if ((--result & 0x8000) != 0)
                    return 28;
                if ((result & 7) == 7)
                    r0--;
                if (result == 31)
                    r0 -= 124;
                goto LABEL_2;
            }
        }
        return result;
    }

    public static ushort DetermineTopmostMapColumn(byte* r0)  // 0x82A009
    {
        byte* r3 = r0 + 128;
        ushort result = 0;
        ushort v1 = 0;
        while (r0[v1] == 0 && r3[v1] == 0)
            if ((short)(++v1 - 4) >= 0)
            {
                v1 = 0;
                r0 += 4;
                r3 += 4;
                if ((short)(++result - 31) >= 0)
                    return 1;
            }
        return result;
    }

    public static ushort DetermineBottommostMapColumn(byte* r0)  // 0x82A053
    {
        byte* r3 = r0 + 128;
        ushort result = 31;
        ushort v1 = 0;
        while (r0[v1] == 0 && r3[v1] == 0)
            if ((short)(++v1 - 4) >= 0)
            {
                v1 = 0;
                r0 -= 4;
                r3 -= 4;
                if (--result == 0)
                    return 11;
            }
        return result;
    }

    public static void DetermineMapScrollLimits()  // 0x829EC4
    {
        byte* r6;
        if (has_area_map != 0)
            r6 = RomPtr(0x82, Word(RomPtr(0x82, (ushort)(addr_kPauseMenuMapData + 2 * area_index))));
        else
            r6 = map_tiles_explored;
        map_min_x_scroll = (ushort)(DetermineLeftmostMapColumn(r6) * 8);
        if (area_index == 4)
            map_min_x_scroll -= 24;
        map_max_x_scroll = (ushort)(DetermineRightmostMapColumn(r6 + 131) * 8);
        map_min_y_scroll = (ushort)(DetermineTopmostMapColumn(r6) * 8);
        map_max_y_scroll = (ushort)(DetermineBottommostMapColumn(r6 + 124) * 8);
    }

    public static void SetupPpuForPauseMenu()  // 0x82A09A
    {
        WriteReg(OBSEL, 1);
        reg_OBSEL = 1;
        WriteReg(BGMODE, 9);
        reg_BGMODE = 9;
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 4;
        WriteReg(BG34NBA, 4);
        reg_BG1SC = 49;
        WriteReg(BG1SC, 0x31);
        reg_BG2SC = 56;
        WriteReg(BG2SC, 0x38);
        reg_BG3SC = 88;
        WriteReg(BG3SC, 0x58);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        WriteReg(TM, 0x17);
        reg_TM = 23;
        WriteReg(MOSAIC, 0);
        reg_MOSAIC = 0;
        reg_COLDATA[0] &= 0xE0;
        reg_COLDATA[1] &= 0xE0;
        reg_COLDATA[2] &= 0xE0;
        next_gameplay_CGADSUB = 0;
    }

    public static void ResetPauseMenuAnimations()  // 0x82A0F7
    {
        pausemenu_reserve_tank_delay_ctr = 0;
        reg_BG1HOFS = 0;
        reg_BG2HOFS = 0;
        reg_BG3HOFS = 0;
        reg_BG2VOFS = 0;
        reg_BG3VOFS = 0;
        pausemenu_button_label_mode = 0;
        pausemenu_lr_animation_frame = 0;
        UNUSED_word_7E0745 = 0;
        samus_position_indicator_animation_frame = 0;
        samus_position_indicator_animation_timer = 0;
        samus_position_indicator_animation_loop_counter = 0;
        pausemenu_lr_animation_timer = *(ushort*)kPauseLrHighlightAnimData;
        pausemenu_palette_animation_timer = 1;
        pausemenu_palette_animation_frame = 0;
    }

    public static void ChangePaletteValues(ushort* target, ushort new_color, nuint n)  // 0x82A29D
    {
        for (nuint i = 0; i != n; i++)
            target[i] = (ushort)(target[i] & -0x1c01 | new_color);
    }

    public static void LoadEquipmentScreenEquipmentTilemaps()  // 0x82A12B
    {
        if (samus_max_reserve_health != 0)
        {
            Copy(g_ram + kEquipmentTilemapOffs_Tanks[0], RomPtr(0x82, kEquipmentTilemaps_Tanks[0]), 14);
            Copy(g_ram + kEquipmentTilemapOffs_Tanks[1], RomPtr(0x82, kEquipmentTilemaps_Tanks[1]), 14);
        }
        ushort* p = (ushort*)RomPtr(0x82, addr_kEquipmentTilemapOffs_Weapons);
        if (hyper_beam_flag != 0)
        {
            for (int i = 0; i < 5; i++)
                Copy(g_ram + p[i], RomPtr(0x82, kHyperBeamWeaponsTilemaps[i]), 10);
        }
        else
            for (int i = 0; i < 6; i++)
            {
                ushort* target = (ushort*)(g_ram + p[i]);
                if ((collected_beams & kEquipmentBitmasks_Weapons[i]) != 0)
                {
                    Copy(target, RomPtr(0x82, kEquipmentTilemaps_Weapons[i]), 10);
                    if ((equipped_beams & kEquipmentBitmasks_Weapons[i]) == 0)
                        ChangePaletteValues(target, 3072, 5);
                }
                else
                    Copy(target, RomPtr(0x82, addr_kEquipmentScreenTilemap_Blank), 10);
            }
        p = (ushort*)RomPtr(0x82, addr_kEquipmentTilemapOffs_Suits);
        for (int i = 0; i < 6; i++)
        {
            ushort* target = (ushort*)(g_ram + p[i]);
            if ((collected_items & kEquipmentBitmasks_Suits[i]) != 0)
            {
                Copy(target, RomPtr(0x82, kEquipmentTilemaps_Suits[i]), 18);
                if ((equipped_items & kEquipmentBitmasks_Suits[i]) == 0)
                    ChangePaletteValues(target, 3072, 9);
            }
            else
                Copy(target, RomPtr(0x82, addr_kEquipmentScreenTilemap_Blank), 18);
        }
        p = (ushort*)RomPtr(0x82, addr_kEquipmentTilemapOffs_Boots);
        for (int i = 0; i < 3; i++)
        {
            ushort* target = (ushort*)(g_ram + p[i]);
            if ((collected_items & kEquipmentBitmasks_Boots[i]) != 0)
            {
                Copy(target, RomPtr(0x82, kEquipmentTilemaps_Boots[i]), 18);
                if ((equipped_items & kEquipmentBitmasks_Boots[i]) == 0)
                    ChangePaletteValues(target, 3072, 9);
            }
            else
                Copy(target, RomPtr(0x82, addr_kEquipmentScreenTilemap_Blank), 18);
        }
    }

    private static readonly StartDmaCopy* unk_82A2D4 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xd200, bank = 0x9a }, das = 0x1000 }], 1, at: 0x82A2D4);
    public static void ClearSamusBeamTiles()  // 0x82A2BE
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_82A2D4);
        WriteReg(MDMAEN, 2);
    }

    public static void ContinueInitGameplayResume()  // 0x82A2E3
    {
        short v0;
        v0 = 512;
        ushort v1 = 0;
        do
        {
            palette_buffer[v1] = ram3000.pause_menu_map_tilemap[v1 + 384];
            ++v1;
            v0 -= 2;
        }
        while (v0 != 0);
        SetupPpuForGameplayResume();
        CalculateBgScrolls_Unpause();
        UpdateBeamTilesAndPalette_Unpause();
        ClearPauseMenuData();
        CallSomeSamusCode(0xC);
    }

    public static void SetupPpuForGameplayResume()  // 0x82A313
    {
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(BGMODE, 9);
        reg_BGMODE = 9;
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 4;
        WriteReg(BG34NBA, 4);
        reg_BG1SC = 81;
        WriteReg(BG1SC, 0x51);
        reg_BG2SC = 73;
        WriteReg(BG2SC, 0x49);
        reg_BG3SC = 90;
        WriteReg(BG3SC, 0x5A);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
    }

    public static void CalculateBgScrolls_Unpause()  // 0x82A34E
    {
        reg_BG1HOFS = (ushort)(bg1_x_offset + layer1_x_pos);
        reg_BG1VOFS = (ushort)(bg1_y_offset + layer1_y_pos);
        reg_BG2HOFS = (ushort)(bg2_x_scroll + layer2_x_pos);
        reg_BG2VOFS = (ushort)(bg2_y_scroll + layer2_y_pos);
    }

    public static void UpdateBeamTilesAndPalette_Unpause()  // 0x82A377
    {
        UpdateBeamTilesAndPalette();
    }

    public static void ClearPauseMenuData()  // 0x82A380
    {
        menu_index = 0;
        pausemenu_start_lr_pressed_highlight_timer = 0;
        pausemenu_lr_animation_timer = 0;
        pausemenu_item_selector_animation_timer = 0;
        pausemenu_reserve_tank_animation_timer = 0;
        UNUSED_word_7E0731 = 0;
        pausemenu_uparrow_animation_timer = 0;
        pausemenu_downarrow_animation_timer = 0;
        pausemenu_rightarrow_animation_timer = 0;
        pausemenu_leftarrow_animation_timer = 0;
        UNUSED_word_7E073D = 0;
        pausemenu_lr_animation_frame = 0;
        pausemenu_item_selector_animation_frame = 0;
        pausemenu_reserve_tank_animation_frame = 0;
        UNUSED_word_7E0745 = 0;
        pausemenu_uparrow_animation_frame = 0;
        pausemenu_downarrow_animation_frame = 0;
        pausemenu_rightarrow_animation_frame = 0;
        pausemenu_leftarrow_animation_frame = 0;
        pausemenu_shoulder_button_highlight = 0;
        pausemenu_button_label_mode = 0;
        pausemenu_equipment_category_item = 0;
        pausemenu_reserve_tank_delay_ctr = 0;
        UNUSED_word_7E0759 = 0;
        UNUSED_word_7E075B = 0;
        UNUSED_word_7E075D = 0;
        UNUSED_word_7E075F = 0;
        UNUSED_word_7E0761 = 0;
    }

    public static void HandlePauseScreenLR()  // 0x82A505
    {
        HandlePauseScreenLrInput();
        DrawLrHighlight();
    }

    public static void HandlePauseScreenLrInput()  // 0x82A50C
    {
        if ((newly_held_down_timed_held_input & kButton_L) != 0)
        {
            if (pausemenu_button_label_mode == 0)
                return;
            pausemenu_start_lr_pressed_highlight_timer = 5;
            menu_index = 5;
            pausemenu_shoulder_button_highlight = 1;
            pausemenu_button_label_mode = 0;
            SetPauseScreenButtonLabelPalettes();
            goto LABEL_7;
        }
        if (!((newly_held_down_timed_held_input & kButton_R) != 0 && pausemenu_button_label_mode != 2))
            goto end_1;
        pausemenu_start_lr_pressed_highlight_timer = 5;
        menu_index = 2;
        pausemenu_shoulder_button_highlight = 2;
        pausemenu_button_label_mode = 2;
        SetPauseScreenButtonLabelPalettes();
        LABEL_7:
        QueueSfx1_Max6(0x38);
        end_1:
        ;
    }

    public static void HandlePauseMenuLRPressHighlight()  // 0x82A56D
    {
        if (pausemenu_start_lr_pressed_highlight_timer != 0)
        {
            --pausemenu_start_lr_pressed_highlight_timer;
            if (pausemenu_shoulder_button_highlight != 0)
            {
                int v0 = pausemenu_shoulder_button_highlight - 1;
                DrawMenuSpritemap(kPauseLrButtonPressedHighlight_Spritemap[v0], kPauseLrButtonPressedHighlight_Y[v0], (ushort)(kPauseLrButtonPressedHighlight_X[v0] - 1), 0);
            }
        }
    }

    public static void DrawLrHighlight()  // 0x82A59A
    {
        DrawPauseScreenSpriteAnim(2, 0x18, 0xD0);
        DrawPauseScreenSpriteAnim(2, 0xE8, 0xD0);
    }

    public static void HandlePauseScreenStart()  // 0x82A5B7
    {
        if ((newly_held_down_timed_held_input & kButton_Start) != 0)
        {
            QueueSfx1_Max6(0x38);
            screen_fade_delay = 1;
            screen_fade_counter = 1;
            ushort v0 = pausemenu_button_label_mode;
            pausemenu_button_label_mode = 1;
            SetPauseScreenButtonLabelPalettes();
            pausemenu_button_label_mode = v0;
            pausemenu_start_lr_pressed_highlight_timer = 11;
            ++game_state;
        }
        UpdatePauseMenuLRStartVramTilemap();
    }

    public static void HighlightPauseScreenButton()  // 0x82A5F1
    {
        if (pausemenu_start_lr_pressed_highlight_timer != 0)
        {
            --pausemenu_start_lr_pressed_highlight_timer;
            DrawMenuSpritemap(0x2B, 0x90, 0xD0, 0);
        }
    }

    public static void SetPauseScreenButtonLabelPalettes()
    {
        kSetPauseScreenButtonLabelPalettes_Funcs[Within(pausemenu_button_label_mode, kSetPauseScreenButtonLabelPalettes_Funcs.Length)]();
    }

    public static void SetPauseScreenButtonLabelPalettes_2()  // 0x82A628
    {
        short v0;
        short v2;
        short v4;
        short v6;
        short v8;
        short v10;
        v0 = 10;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 805] = (ushort)(ram3000.pause_menu_map_tilemap[v1 + 805] & 0xE3FF | 0x800);
            ++v1;
            v0 -= 2;
        }
        while (v0 != 0);
        v2 = 10;
        ushort v3 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v3 + 837] = (ushort)(ram3000.pause_menu_map_tilemap[v3 + 837] & 0xE3FF | 0x800);
            ++v3;
            v2 -= 2;
        }
        while (v2 != 0);
        v4 = 8;
        ushort v5 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v5 + 812] = (ushort)(ram3000.pause_menu_map_tilemap[v5 + 812] & 0xE3FF | 0x800);
            ++v5;
            v4 -= 2;
        }
        while (v4 != 0);
        v6 = 8;
        ushort v7 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v7 + 844] = (ushort)(ram3000.pause_menu_map_tilemap[v7 + 844] & 0xE3FF | 0x800);
            ++v7;
            v6 -= 2;
        }
        while (v6 != 0);
        v8 = 10;
        ushort v9 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v9 + 822] = (ushort)(ram3000.pause_menu_map_tilemap[v9 + 822] & 0xE3FF | 0x1400);
            ++v9;
            v8 -= 2;
        }
        while (v8 != 0);
        v10 = 10;
        ushort v11 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v11 + 854] = (ushort)(ram3000.pause_menu_map_tilemap[v11 + 854] & 0xE3FF | 0x1400);
            ++v11;
            v10 -= 2;
        }
        while (v10 != 0);
    }

    public static void SetPauseScreenButtonLabelPalettes_1()  // 0x82A6DF
    {
        short v0;
        short v2;
        short v4;
        short v6;
        short v8;
        short v10;
        v0 = 8;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 812] = (ushort)(ram3000.pause_menu_map_tilemap[v1 + 812] & 0xE3FF | 0x800);
            ++v1;
            v0 -= 2;
        }
        while (v0 != 0);
        v2 = 8;
        ushort v3 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v3 + 844] = (ushort)(ram3000.pause_menu_map_tilemap[v3 + 844] & 0xE3FF | 0x800);
            ++v3;
            v2 -= 2;
        }
        while (v2 != 0);
        v4 = 10;
        ushort v5 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v5 + 805] = (ushort)(ram3000.pause_menu_map_tilemap[v5 + 805] & 0xE3FF | 0x1400);
            ++v5;
            v4 -= 2;
        }
        while (v4 != 0);
        v6 = 10;
        ushort v7 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v7 + 837] = (ushort)(ram3000.pause_menu_map_tilemap[v7 + 837] & 0xE3FF | 0x1400);
            ++v7;
            v6 -= 2;
        }
        while (v6 != 0);
        v8 = 10;
        ushort v9 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v9 + 822] = (ushort)(ram3000.pause_menu_map_tilemap[v9 + 822] & 0xE3FF | 0x1400);
            ++v9;
            v8 -= 2;
        }
        while (v8 != 0);
        v10 = 10;
        ushort v11 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v11 + 854] = (ushort)(ram3000.pause_menu_map_tilemap[v11 + 854] & 0xE3FF | 0x1400);
            ++v11;
            v10 -= 2;
        }
        while (v10 != 0);
    }

    public static void SetPauseScreenButtonLabelPalettes_0()  // 0x82A796
    {
        short v0;
        short v2;
        short v4;
        short v6;
        short v8;
        short v10;
        v0 = 10;
        ushort v1 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1 + 822] = (ushort)(ram3000.pause_menu_map_tilemap[v1 + 822] & 0xE3FF | 0x800);
            ++v1;
            v0 -= 2;
        }
        while (v0 != 0);
        v2 = 10;
        ushort v3 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v3 + 854] = (ushort)(ram3000.pause_menu_map_tilemap[v3 + 854] & 0xE3FF | 0x800);
            ++v3;
            v2 -= 2;
        }
        while (v2 != 0);
        v4 = 8;
        ushort v5 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v5 + 812] = (ushort)(ram3000.pause_menu_map_tilemap[v5 + 812] & 0xE3FF | 0x800);
            ++v5;
            v4 -= 2;
        }
        while (v4 != 0);
        v6 = 8;
        ushort v7 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v7 + 844] = (ushort)(ram3000.pause_menu_map_tilemap[v7 + 844] & 0xE3FF | 0x800);
            ++v7;
            v6 -= 2;
        }
        while (v6 != 0);
        v8 = 10;
        ushort v9 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v9 + 805] = (ushort)(ram3000.pause_menu_map_tilemap[v9 + 805] & 0xE3FF | 0x1400);
            ++v9;
            v8 -= 2;
        }
        while (v8 != 0);
        v10 = 10;
        ushort v11 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v11 + 837] = (ushort)(ram3000.pause_menu_map_tilemap[v11 + 837] & 0xE3FF | 0x1400);
            ++v11;
            v10 -= 2;
        }
        while (v10 != 0);
    }

    public static void UpdatePauseMenuLRStartVramTilemap()  // 0x82A84D
    {
        ushort v0 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 128;
        v0 += 2;
        gVramWriteEntry(v0)->size = 0x3640;
        v0 += 2;
        Lo(ref gVramWriteEntry(v0++)->size) = 126;
        gVramWriteEntry(v0)->size = (ushort)(((reg_BG2SC & 0xFC) << 8) + 800);
        vram_write_queue_tail = (ushort)(v0 + 2);
    }

    public static void DrawPauseScreenSpriteAnim(ushort a, ushort input_k, ushort input_j)  // 0x82A881
    {
        int t = a - 1;
        ushort* v8 = (ushort*)RomPtr_RAM(kPauseScreenSpriteAnimationData_1.arr[t]);
        ushort* v5 = (ushort*)RomPtr_RAM(kPauseScreenSpriteAnimationData_0.arr[t]);
        byte* v3 = RomPtr(0x82, kPauseScreenSpriteAnimationData_3.arr[t]);
        if ((short)--*v5 <= 0)
        {
            ushort v10 = v3[3 * ++*v8];
            if (v10 == 255)
            {
                *v8 = 0;
                v10 = v3[0];
            }
            *v5 = v10;
        }
        ushort r3 = kPAuseSpritePaletteIndexValues[3];
        int r24 = v3[3 * *v8 + 2];
        int r26 = 2 * *RomPtr_RAM(kPauseScreenSpriteAnimationData_2.arr[t]);
        byte* v11 = RomPtr(0x82, (ushort)(r26 + kPausePtsToAnimationSpritemapBaseIds[t]));
        DrawMenuSpritemap((ushort)(r24 + Word(v11)), input_k, (ushort)(input_j - 1), r3);
    }

    public static void HandlePauseScreenPaletteAnimation()  // 0x82A92B
    {
        ushort v2 = default;
        ushort j = default;
        byte v1 = default;
        if ((byte)pausemenu_palette_animation_timer != 0)
        {
            Lo(ref pausemenu_palette_animation_timer) = (byte)(pausemenu_palette_animation_timer - 1);
            if ((byte)pausemenu_palette_animation_timer == 0)
            {
                for (int i = pausemenu_palette_animation_frame + 1; ; i = 0)
                {
                    Lo(ref pausemenu_palette_animation_frame) = (byte)i;
                    v1 = kPauseLrHighlightAnimData[3 * i];
                    if (v1 != 0xFF)
                        break;
                    QueueSfx3_Max6(0x2A);
                }
                Lo(ref pausemenu_palette_animation_timer) = v1;
                Lo(ref v2) = 0;
                Hi(ref v2) = (byte)pausemenu_palette_animation_frame;
                ushort v3 = (ushort)((v2 >> 3) + 30);
                for (j = 30; (j & 0x8000) == 0; j -= 2)
                {
                    palette_buffer[(j >> 1) + 176] = kPauseAnimatedPalette[v3 >> 1];
                    v3 -= 2;
                }
            }
        }
    }

    public static void EquipmentScreenSetupReserveMode()  // 0x82AB47
    {
        ushort v0 = 0;
        short v5 = 0;
        short v7 = 0;
        short v8 = 0;
        ushort* table = null;
        int i = 0;
        ushort v6 = 0;
        ushort v4 = 0;
        reg_BG4HOFS = reg_BG1HOFS;
        reg_BG4VOFS = reg_BG1VOFS;
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
        if (samus_max_reserve_health != 0 && reserve_health_mode != 0)
        {
            v0 = addr_kEquipmentScreenTilemap_AUTO;
            if (reserve_health_mode != 1)
                v0 = addr_kEquipmentScreenTilemap_MANUAL;
            table = (ushort*)RomPtr(0x82, v0);
            for (i = 0; i < 4; i++)
                ram3800.cinematic_bg_tilemap[i + 327] = (ushort)(ram3800.cinematic_bg_tilemap[i + 327] & 0xFC00 | table[i]);
        }
        pausemenu_item_selector_animation_frame = 0;
        pausemenu_item_selector_animation_timer = kPauseLrHighlightAnimData[0];
        pausemenu_reserve_tank_animation_frame = 0;
        pausemenu_reserve_tank_animation_timer = kPauseReserveTankAnimationData[0];
        if (samus_max_reserve_health != 0)
            pausemenu_equipment_category_item = 0;
        else
        {
            if (hyper_beam_flag == 0)
                goto else_1;
        LABEL_15:
            ;
            v6 = 0;
            do
            {
                if ((kEquipmentBitmasks_Suits[v6 >> 1] & collected_items) != 0)
                {
                    ((byte*)&v7)[0] = (byte)((ushort)(v6 >> 1) >> 8);
                    ((byte*)&v7)[1] = (byte)(v6 >> 1);
                    pausemenu_equipment_category_item = (ushort)(v7 | 2);
                    goto LABEL_21;
                }
                v6 += 2;
            }
            while ((short)(v6 - 12) < 0);
            v8 = 0;
            do
                v8 += 2;
            while ((short)(v8 - 6) < 0);
            goto end_1;
        else_1:
            ;
            v4 = 0;
            while ((kEquipmentBitmasks_Weapons[v4 >> 1] & collected_beams) == 0)
            {
                v4 += 2;
                if ((short)(v4 - 10) >= 0)
                    goto LABEL_15;
            }
            ((byte*)&v5)[0] = (byte)((ushort)(v4 >> 1) >> 8);
            ((byte*)&v5)[1] = (byte)(v4 >> 1);
            pausemenu_equipment_category_item = (ushort)(v5 | 1);
        end_1:
            ;
        }
        LABEL_21:
        if (samus_reserve_health != 0)
        {
            EquipmentScreenGlowingArrowSolidOn();
            WriteSamusWireframeTilemapAndQueue();
        }
    }

    private static readonly StartDmaCopy* unk_82AC3B = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x3800, bank = 0x7e }, das = 0x0800 }], 1, at: 0x82AC3B);
    public static void EquipmentScreenTransferBG1Tilemap()  // 0x82AC22
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x30);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_82AC3B);
        WriteReg(MDMAEN, 2);
        reg_BG1VOFS = 0;
    }

    public static void EquipmentScreenMain()
    {
        kEquipmentScreenCategories[Within((byte)pausemenu_equipment_category_item, kEquipmentScreenCategories.Length)]();
        EquipmentScreenDrawItemSelector();
        EquipmentScreenDisplayReserveTankAmount();
        WriteSamusWireframeTilemapAndQueue();
    }

    public static void EquipmentScreenCategory_Tanks()
    {
        kEquipmentScreenCategory_TanksFuncs[Within((byte)(pausemenu_equipment_category_item >> 8), kEquipmentScreenCategory_TanksFuncs.Length)]();
        EquipmentScreenHandleDpad();
        EquipmentScreenGlowingArrow();
    }

    public static void EquipmentScreenHandleDpad()  // 0x82AC8B
    {
        ushort r18 = pausemenu_equipment_category_item;
        if ((joypad1_newkeys & kButton_Right) != 0)
        {
            if ((joypad1_newkeys & kButton_Down) != 0 || EquipmentScreenMoveLowerOnSuitsMisc(0) == 0xFFFF)
                EquipmentScreenMoveToHighJumpOrLowerInBoots(0, r18);
        }
        else if ((joypad1_newkeys & kButton_Up) != 0)
        {
            if ((pausemenu_equipment_category_item & 0xFF00) != 0)
            {
                QueueSfx1_Max6(0x37);
                pausemenu_equipment_category_item -= 256;
            }
        }
        else if ((joypad1_newkeys & kButton_Down) != 0)
            if ((pausemenu_equipment_category_item & 0xFF00) == 256 || reserve_health_mode == 1 || After(pausemenu_equipment_category_item += 256, samus_reserve_health == 0))
                EquipmentScreenMoveToBeams(0, r18);
            else
                QueueSfx1_Max6(0x37);
    }

    public static void EquipmentScreenGlowingArrow()
    {
        if ((byte)pausemenu_equipment_category_item != 0)
            EquipmentScreenGlowingArrowSolidOff();
        else
            kEquipmentScreenGlowingArrowFuncs[Within((byte)(pausemenu_equipment_category_item >> 8), kEquipmentScreenGlowingArrowFuncs.Length)]();
    }

    public static void EquipmentScreenGlowingArrowAnimated()  // 0x82AD29
    {
        if (reserve_health_mode == 1)
        {
            int v0 = nmi_frame_counter_byte & 0x1F;
            palette_buffer[102] = kEquipmentScreenGlowingArrowPalettes0[v0];
            palette_buffer[107] = kEquipmentScreenGlowingArrowPalettes1[v0];
            EquipmentScreenEnergyArrowGlow_On();
        }
        else
        {
            palette_buffer[107] = 926;
            palette_buffer[102] = 342;
            EquipmentScreenEnergyArrowGlow_Off();
        }
    }

    public static void EquipmentScreenGlowingArrowSolidOn()  // 0x82ADDD
    {
        palette_buffer[107] = 926;
        palette_buffer[102] = 342;
        EquipmentScreenEnergyArrowGlow_On();
    }

    public static void EquipmentScreenGlowingArrowSolidOff()  // 0x82ADEF
    {
        palette_buffer[107] = 926;
        palette_buffer[102] = 342;
        EquipmentScreenEnergyArrowGlow_Off();
    }

    public static void EquipmentScreenEnergyArrowGlow_On()  // 0x82AE01
    {
        for (int i = 0; i < 8; i++)
            ram3800.equipment_screen_bg1_tilemap[129 + i * 32] = (ushort)(ram3800.equipment_screen_bg1_tilemap[129 + i * 32] & -0x1c01 | 0x1800);
        for (int i = 0; i < 2; i++)
            ram3800.equipment_screen_bg1_tilemap[385 + i] = (ushort)(ram3800.equipment_screen_bg1_tilemap[385 + i] & -0x1c01 | 0x1800);
    }

    public static void EquipmentScreenEnergyArrowGlow_Off()  // 0x82AE46
    {
        for (int i = 0; i < 8; i++)
            ram3800.equipment_screen_bg1_tilemap[129 + i * 32] = (ushort)(ram3800.equipment_screen_bg1_tilemap[129 + i * 32] & -0x1c01 | 0x1C00);
        for (int i = 0; i < 2; i++)
            ram3800.equipment_screen_bg1_tilemap[385 + i] = (ushort)(ram3800.equipment_screen_bg1_tilemap[385 + i] & -0x1c01 | 0x1C00);
    }

    public static void EquipmentScreenCategory_Tanks_0()
    {
        short v0;
        short v2;
        if ((joypad1_newkeys & kButton_A) != 0 && samus_max_reserve_health != 0)
        {
            QueueSfx1_Max6(0x37);
            if (reserve_health_mode == 1)
            {
                reserve_health_mode = 2;
                EquipmentScreenHudReserveAutoTilemap_Off();
                v0 = 8;
                ushort v1 = 0;
                do
                {
                    ram3800.cinematic_bg_tilemap[v1 + 327] = (ushort)(kEquipmentScreenTilemap_MANUAL[v1] | ram3800.cinematic_bg_tilemap[v1 + 327] & 0xFC00);
                    ++v1;
                    v0 -= 2;
                }
                while (v0 != 0);
            }
            else
            {
                reserve_health_mode = 1;
                EquipmentScreenHudReserveAutoTilemap_On_BUGGY();
                v2 = 8;
                ushort v3 = 0;
                do
                {
                    ram3800.cinematic_bg_tilemap[v3 + 327] = (ushort)(kEquipmentScreenTilemap_AUTO[v3] | ram3800.cinematic_bg_tilemap[v3 + 327] & 0xFC00);
                    ++v3;
                    v2 -= 2;
                }
                while (v2 != 0);
            }
        }
    }

    public static void EquipmentScreenHudReserveAutoTilemap_On_BUGGY()  // 0x82AEFD
    {
        ushort v0 = 0x998b;
        if (samus_reserve_health == 0)
            v0 = 0x9997;
        ushort* v1 = (ushort*)RomPtr(0x82, v0);
        hud_tilemap[8] = *v1;
        hud_tilemap[9] = v1[1];
        hud_tilemap[40] = v1[2];
        hud_tilemap[41] = v1[3];
        hud_tilemap[72] = v1[4];
        hud_tilemap[73] = v1[5];
    }

    public static void EquipmentScreenHudReserveAutoTilemap_Off()  // 0x82AF33
    {
        hud_tilemap[8] = 11279;
        hud_tilemap[9] = 11279;
        hud_tilemap[40] = 11279;
        hud_tilemap[41] = 11279;
        hud_tilemap[72] = 11279;
        hud_tilemap[73] = 11279;
    }

    public static void EquipmentScreenCategory_Tanks_1()  // 0x82AF4F
    {
        if (pausemenu_reserve_tank_delay_ctr == 0)
        {
            if ((joypad1_newkeys & kButton_A) == 0)
                return;
            pausemenu_reserve_tank_delay_ctr = (ushort)(samus_reserve_health + 7 & 0xFFF8);
        }
        if ((--pausemenu_reserve_tank_delay_ctr & 7) == 7)
            QueueSfx3_Max6(0x2D);
        samus_health += kReserveTankEnergyTransferPerFrame;
        if ((short)(samus_health - samus_max_health) < 0)
        {
            samus_reserve_health -= kReserveTankEnergyTransferPerFrame;
            if ((short)samus_reserve_health > 0)
                return;
            samus_health += samus_reserve_health;
        }
        else
            samus_health = samus_max_health;
        samus_reserve_health = 0;
        pausemenu_reserve_tank_delay_ctr = 0;
        EquipmentScreenEnergyArrowGlow_Off();
        pausemenu_equipment_category_item = 0;
    }

    public static void EquipmentScreenCategory_Weapons()  // 0x82AFBE
    {
        EquipmentScreenCategory_Weapons_MoveButtons();
        ushort R36 = equipped_beams;
        if (collected_beams != 0)
            if ((byte)pausemenu_equipment_category_item == 1)
            {
                EquipmentScreenCategory_ButtonResponse(10);
                EquipmentScreenCategory_Weapons_PlazmaSpazerCheck(R36);
            }
    }

    public static void EquipmentScreenCategory_Weapons_MoveButtons()  // 0x82AFDB
    {
        ushort r18 = pausemenu_equipment_category_item;
        if ((joypad1_newkeys & 0x100) != 0)
        {
            if ((joypad1_newkeys & 0x800) != 0)
                EquipmentScreenMoveLowerOnSuitsMisc(0);
            else if (EquipmentScreenMoveLowerOnSuitsMisc(4) != 0)
                EquipmentScreenMoveToHighJumpOrLowerInBoots(0, r18);
        }
        else if ((joypad1_newkeys & 0x400) != 0)
        {
            if (hyper_beam_flag == 0 && pausemenu_equipment_category_item != 1025)
            {
                pausemenu_equipment_category_item += 256;
                EquipmentScreenMoveToBeams((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8)), r18);
            }
        }
        else if ((joypad1_newkeys & 0x800) != 0)
            if ((pausemenu_equipment_category_item & 0xFF00) == 0 || After(pausemenu_equipment_category_item -= 256, EquipmentScreenMoveToBottomOfBeams((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8))) == 0xFFFF))
                if (EquipmentScreenMoveToReserveTanks() == 0)
                    pausemenu_equipment_category_item = r18;
    }

    public static void EquipmentScreenCategory_Weapons_PlazmaSpazerCheck(ushort R36)  // 0x82B068
    {
        int t = equipped_beams & ~R36;
        if ((t & 4) != 0)
        {
            if ((R36 & 4) == 0 && (equipped_beams & 8) != 0)
            {
                equipped_beams &= 0xfff7;
                ChangePaletteValues((ushort*)(g_ram + kEquipmentTilemapOffs_Weapons[4]), 3072, 5);
            }
        }
        else if ((t & 8) != 0 && (R36 & 8) == 0 && (equipped_beams & 4) != 0)
        {
            equipped_beams &= 0xfffb;
            ChangePaletteValues((ushort*)(g_ram + kEquipmentTilemapOffs_Weapons[3]), 3072, 5);
        }
    }

    public static void EquipmentScreenCategory_Suit()  // 0x82B0C2
    {
        EquipmentScreenCategory_Suit_MoveResponse();
        if ((byte)pausemenu_equipment_category_item == 2)
            EquipmentScreenCategory_ButtonResponse(18);
    }

    public static void EquipmentScreenCategory_Suit_MoveResponse()  // 0x82B0D2
    {
        ushort r18 = pausemenu_equipment_category_item;
        if ((joypad1_newkeys & kButton_Left) != 0)
        {
            if ((joypad1_newkeys & kButton_Down) == 0)
            {
                if (EquipmentScreenMoveToReserveTanks() != 0)
                    return;
                pausemenu_equipment_category_item = r18;
            }
            EquipmentScreenMoveToBeams(0, r18);
        }
        else if ((joypad1_newkeys & kButton_Up) != 0)
        {
            if ((pausemenu_equipment_category_item & 0xFF00) != 0)
            {
                pausemenu_equipment_category_item -= 256;
                EquipmentScreenMoveToScrewOrHigherOnSuits((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8)), r18);
            }
        }
        else if ((joypad1_newkeys & kButton_Down) != 0)
            if ((pausemenu_equipment_category_item & 0xFF00) == 1280 || After(pausemenu_equipment_category_item += 256, EquipmentScreenMoveLowerOnSuitsMisc((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8))) == 0xFFFF))
                EquipmentScreenMoveToHighJumpOrLowerInBoots(0, r18);
    }

    public static void EquipmentScreenCategory_Boots()  // 0x82B150
    {
        EquipmentScreenCategory_Boots_MoveResponse();
        if ((byte)pausemenu_equipment_category_item == 3)
            EquipmentScreenCategory_ButtonResponse(18);
    }

    public static void EquipmentScreenCategory_Boots_MoveResponse()  // 0x82B160
    {
        ushort r18 = pausemenu_equipment_category_item;
        if ((joypad1_newkeys & kButton_Left) != 0)
        {
            if (((joypad1_newkeys & kButton_Up) != 0 || EquipmentScreenMoveToBottomOfBeams(8) == 0xFFFF) && EquipmentScreenMoveToReserveTanks() == 0)
                pausemenu_equipment_category_item = r18;
        }
        else if ((joypad1_newkeys & kButton_Down) != 0)
        {
            if (pausemenu_equipment_category_item != Code(0x82B1C6, 515))
            {
                pausemenu_equipment_category_item += 256;
                EquipmentScreenMoveToHighJumpOrLowerInBoots((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8)), r18);
            }
        }
        else if ((joypad1_newkeys & kButton_Up) != 0)
            if ((pausemenu_equipment_category_item & 0xFF00) == 0 || After(pausemenu_equipment_category_item -= 256, EquipmentScreenCategory_Boots_MoveUpInBoots((ushort)(2 * (byte)(pausemenu_equipment_category_item >> 8))) == 0xFFFF))
                EquipmentScreenMoveToScrewOrHigherOnSuits(0xA, r18);
    }

    public static void WriteSamusWireframeTilemapAndQueue()  // 0x82B1E0
    {
        WriteSamusWireframeTilemap();
        ushort v0 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 1280;
        v0 += 2;
        gVramWriteEntry(v0)->size = (ushort)(Addr16(Ptr(ref ram3800)) + 256);
        v0 += 2;
        Lo(ref gVramWriteEntry(v0++)->size) = 126;
        gVramWriteEntry(v0)->size = 0x3080;
        vram_write_queue_tail = (ushort)(v0 + 2);
    }

    public static void WriteSamusWireframeTilemap()  // 0x82B20C
    {
        ushort i;
        for (i = 0; (equipped_items & 0x101) != kEquipmentScreenWireframeCmp[i >> 1]; i += 2)
        { }
        ushort* src = (ushort*)RomPtr(0x82, kEquipmentScreenWireframePtrs[i >> 1]);
        int m = 17;
        ushort v1 = 0;
        ushort v2 = 472;
        do
        {
            ushort v3 = v2;
            int n = 8;
            do
            {
                *(ushort*)((byte*)ram3800.cinematic_bg_tilemap + v2) = *src++;
                v2 += 2;
            }
            while (--n != 0);
            v2 = (ushort)(v3 + 64);
        }
        while (--m != 0);
    }

    public static void EquipmentScreenDrawItemSelector()  // 0x82B267
    {
        if ((samus_max_reserve_health | (ushort)(collected_items | collected_beams)) != 0)
        {
            ushort* t = (ushort*)RomPtr(0x82, (ushort)(kEquipmentScreenPtrsToItemXYpos[(byte)pausemenu_equipment_category_item] + 4 * (byte)(pausemenu_equipment_category_item >> 8)));
            DrawPauseScreenSpriteAnim(3, (ushort)(t[0] - 1), t[1]);
        }
    }

    public static void EquipmentScreenDisplayReserveTankAmount()  // 0x82B2A2
    {
        EquipmentScreenDisplayReserveTankAmount_();
    }

    public static void EquipmentScreenDisplayReserveTankAmount_()
    {
        ushort r3 = EquipmentScreenDisplayReserves_PaletteSetup();
        int r52 = 0;
        if (samus_max_reserve_health == 0)
            return;
        ushort R44 = (ushort)(samus_max_reserve_health / 100);
        int mod_value = samus_reserve_health % 100;
        ushort R50 = (ushort)mod_value;
        int r42 = samus_reserve_health / 100;
        ushort R48 = (ushort)r42;
        int r46 = r42;
        if (r42 != 0)
        {
            ushort v0 = 0;
            do
            {
                DrawMenuSpritemap(0x1B, kEquipmentScreenReserveTank_X[v0 >> 1], (ushort)(kEquipmentScreenReserveTank_Y - 1), r3);
                v0 += 2;
            }
            while (--r46 != 0);
            r52 = v0;
        }
        ushort RegWord = (ushort)mod_value;
        if (RegWord != 0)
        {
            ushort v2 = (ushort)(2 * (RegWord / 14));
            if (Sign16(v2 - 7) && RegWord % 14 != 0 && (nmi_frame_counter_byte & 4) == 0)
                v2 += 2;
            if (!Sign16(samus_reserve_health - 100))
                v2 += 16;
            DrawMenuSpritemap(kPartialReserveTankSpritemapIds[v2 >> 1], kEquipmentScreenReserveTank_X[r52 >> 1], (ushort)(kEquipmentScreenReserveTank_Y - 1), r3);
            ++R48;
            r52 += 2;
        }
        while (Sign16(R48 - R44))
        {
            DrawMenuSpritemap(0x20, kEquipmentScreenReserveTank_X[r52 >> 1], (ushort)(kEquipmentScreenReserveTank_Y - 1), r3);
            r52 += 2;
            ++R48;
        }
        DrawMenuSpritemap(0x1F, kEquipmentScreenReserveTank_X[r52 >> 1], (ushort)(kEquipmentScreenReserveTank_Y - 1), r3);
        int div_val = R50 / 10;
        int mod_val = R50 % 10;
        ram3800.cinematic_bg_tilemap[394] = (ushort)(mod_val + 2052);
        ram3800.cinematic_bg_tilemap[393] = (ushort)(div_val + 2052);
        ram3800.cinematic_bg_tilemap[392] = (ushort)(r42 + 2052);
    }

    public static ushort EquipmentScreenDisplayReserves_PaletteSetup()  // 0x82B3F9
    {
        if (samus_reserve_health != 0)
        {
            bool v0 = (--pausemenu_reserve_tank_animation_timer & 0x8000) != 0;
            if (pausemenu_reserve_tank_animation_timer == 0 || v0)
            {
                ++pausemenu_reserve_tank_animation_frame;
                ushort v1 = kPauseReserveTankAnimationData[2 * pausemenu_reserve_tank_animation_frame];
                if (v1 == 255)
                {
                    pausemenu_reserve_tank_animation_frame = 0;
                    v1 = kPauseReserveTankAnimationData[0];
                }
                pausemenu_reserve_tank_animation_timer = v1;
            }
            return kPAuseSpritePaletteIndexValues[3];
        }
        else
            return 1536;
    }

    public static ushort EquipmentScreenMoveToReserveTanks()  // 0x82B43F
    {
        ushort result = samus_max_reserve_health;
        if (samus_max_reserve_health != 0)
        {
            pausemenu_equipment_category_item = 0;
            QueueSfx1_Max6(0x37);
            return 1;
        }
        return result;
    }

    public static void EquipmentScreenMoveToBeams(ushort v0, ushort r18)  // 0x82B456
    {
        short v1 = 0;
        if (hyper_beam_flag == 0)
            goto else_1;
        LABEL_4:
        pausemenu_equipment_category_item = r18;
        goto end_1;
        else_1:
        ;
        while ((kEquipmentBitmasks_Weapons[v0 >> 1] & collected_beams) == 0)
        {
            v0 += 2;
            if ((short)(v0 - 10) >= 0)
                goto LABEL_4;
        }
        ((byte*)&v1)[0] = (byte)((ushort)(v0 >> 1) >> 8);
        ((byte*)&v1)[1] = (byte)(v0 >> 1);
        pausemenu_equipment_category_item = (ushort)(v1 & 0xFF00 | 1);
        QueueSfx1_Max6(0x37);
        end_1:
        ;
    }

    public static ushort EquipmentScreenMoveToBottomOfBeams(ushort k)  // 0x82B489
    {
        if (hyper_beam_flag != 0)
            return 0xffff;
        while ((kEquipmentBitmasks_Weapons[k >> 1] & collected_beams) == 0)
        {
            k -= 2;
            if ((k & 0x8000) != 0)
                return 0xffff;
        }
        QueueSfx1_Max6(0x37);
        ushort result = (ushort)(k >> 1 << 8 | 1);
        pausemenu_equipment_category_item = result;
        return result;
    }

    public static ushort EquipmentScreenMoveLowerOnSuitsMisc(ushort v0)  // 0x82B4B7
    {
        short v1;
        while ((kEquipmentBitmasks_Suits[v0 >> 1] & collected_items) == 0)
        {
            v0 += 2;
            if ((short)(v0 - Code(0x82B4C4, 10)) >= 0)
                return 0xffff;
        }
        QueueSfx1_Max6(0x37);
        ((byte*)&v1)[0] = (byte)((ushort)(v0 >> 1) >> 8);
        ((byte*)&v1)[1] = (byte)(v0 >> 1);
        pausemenu_equipment_category_item = (ushort)(v1 & 0xFF00 | 2);
        return 0;
    }

    public static void EquipmentScreenMoveToScrewOrHigherOnSuits(ushort v0, ushort r18)  // 0x82B4E6
    {
        while ((kEquipmentBitmasks_Suits[v0 >> 1] & collected_items) == 0)
        {
            v0 -= 2;
            if ((v0 & 0x8000) != 0)
            {
                pausemenu_equipment_category_item = r18;
                return;
            }
        }
        QueueSfx1_Max6(0x37);
        pausemenu_equipment_category_item = (ushort)(v0 >> 1 << 8 | 2);
    }

    public static void EquipmentScreenMoveToHighJumpOrLowerInBoots(ushort v0, ushort r18)  // 0x82B511
    {
        while ((kEquipmentBitmasks_Boots[v0 >> 1] & collected_items) == 0)
        {
            v0 += 2;
            if ((short)(v0 - Code(0x82B51E, 6)) >= 0)
            {
                pausemenu_equipment_category_item = r18;
                return;
            }
        }
        QueueSfx1_Max6(0x37);
        pausemenu_equipment_category_item = (ushort)(v0 >> 1 << 8 | 3);
    }

    public static ushort EquipmentScreenCategory_Boots_MoveUpInBoots(ushort k)  // 0x82B53F
    {
        while ((kEquipmentBitmasks_Boots[k >> 1] & collected_items) == 0)
        {
            k -= 2;
            if ((k & 0x8000) != 0)
                return 0xffff;
        }
        QueueSfx1_Max6(0x37);
        ushort result = (ushort)(k >> 1 << 8 | 3);
        pausemenu_equipment_category_item = result;
        return result;
    }

    public static void EquipmentScreenCategory_ButtonResponse(ushort r24)  // 0x82B568
    {
        if ((joypad1_newkeys & kButton_A) != 0)
        {
            QueueSfx1_Max6(0x38);
            int item = (byte)(pausemenu_equipment_category_item >> 8);
            int category = (byte)pausemenu_equipment_category_item;
            byte* target = g_ram + *(ushort*)RomPtr(0x82, (ushort)(kEquipmentPtrsToRamTilemapOffsets[category] + item * 2));
            ushort* var = (ushort*)RomPtr_RAM(kEquipmentPtrsToBitsets[category]);
            ushort mask = *(ushort*)RomPtr(0x82, (ushort)(kEquipmentPtrsToBitmasks[category] + item * 2));
            if ((*var & mask) != 0)
            {
                *var &= (ushort)~mask;
                ChangePaletteValues((ushort*)target, 0xc00, (nuint)(r24 >> 1));
            }
            else
            {
                *var |= mask;
                ushort src = *(ushort*)RomPtr(0x82, (ushort)(kEquipmentPtrsToEquipmentTilemaps[category] + item * 2));
                Copy(target, RomPtr(0x82, src), r24);
            }
        }
    }

    public static void DrawPauseMenuDuringFadeIn()  // 0x82B62B
    {
        if (menu_index != 0)
        {
            EquipmentScreenDrawItemSelector();
            EquipmentScreenDisplayReserveTankAmount();
        }
        else
        {
            MapScreenDrawSamusPositionIndicator();
            DrawMapIcons();
            DisplayMapElevatorDestinations();
        }
    }

    public static void DrawMapIcons()  // 0x82B672
    {
        DrawBossMapIcons(9, addr_kMapIconDataPointers);
        DrawSimpleMapIcons(0xB, addr_kMapIconDataPointers + 0x10, 3584);
        DrawSimpleMapIcons(0xA, addr_kMapIconDataPointers + 0x20, 3584);
        DrawSimpleMapIcons(0x4E, addr_kMapIconDataPointers + 0x30, 3584);
        DrawSaveStationMapIcon(8, 0xC80B, 1024);
        if (enable_debug != 0)
            DrawSimpleMapIcons(8, 0xC82B, 1024);
        if (area_index == 0)
            DrawMenuSpritemap(0x63, (ushort)(kMap_Criteria_SavePoints[0] - reg_BG1HOFS), (ushort)(kMap_Criteria_SavePoints[1] - reg_BG1VOFS), 3584);
    }

    public static void DrawFileSelectMapIcons()  // 0x82B6DD
    {
        HandlePauseScreenPaletteAnimation();
        DrawBossMapIcons(9, 0xC7CB);
        DrawSimpleMapIcons(0xB, 0xC7DB, 3584);
        DrawSimpleMapIcons(0xA, 0xC7EB, 3584);
        DrawSimpleMapIcons(0x4E, 0xC7FB, 3584);
        ushort a = UpdateSamusPositionIndicatorAnimation();
        ushort* data = (ushort*)RomPtr(0x82, *(ushort*)((byte*)&kMapIconDataPointers[4].crateria + 2 * area_index)) + load_station_index * 2;
        ushort v1 = (ushort)(data[0] - reg_BG1HOFS);
        ushort v2 = (ushort)(data[1] - reg_BG1VOFS);
        if ((samus_position_indicator_animation_loop_counter & 1) == 0)
            DrawMenuSpritemap(0x12, v1, v2, 3584);
        DrawMenuSpritemap(a, v1, v2, 3584);
        if (enable_debug != 0)
        {
            DrawDebugSaveMapIcons(0xC, 0xC80B, 1536);
            DrawDebugElevatorMapIcons(0x17, 0xC81B, 1536);
            DrawSimpleMapIcons(0xC, 0xC82B, 1536);
        }
        if (area_index == 0)
            DrawMenuSpritemap(0x63, (ushort)(kMap_Criteria_SavePoints[0] - reg_BG1HOFS), (ushort)(kMap_Criteria_SavePoints[1] - reg_BG1VOFS), 3584);
    }

    private static readonly ConstTable<byte> kShlBit = Table<byte>([1, 2, 4, 8, 0x10, 0x20, 0x40, 0x80], at: 0x82B7C9);
    public static void DrawSaveStationMapIcon(ushort a, ushort k, ushort r3)  // 0x82B798
    {
        ushort R34 = a;
        if (area_index == sram_area_index)
        {
            ushort R36 = *(ushort*)&used_save_stations_and_elevators[2 * area_index];
            Lo(ref R36) = (byte)(R36 & kShlBit[load_station_index]);
            ushort v2 = *(ushort*)RomPtr(0x82, (ushort)(k + 2 * area_index));
            if (v2 != 0)
                DrawMapIconsOfType(v2, R34, R36, r3);
        }
    }

    public static void DrawDebugSaveMapIcons(ushort a, ushort k, ushort r3)  // 0x82B7D1
    {
        ushort R34 = a;
        ushort R36 = *(ushort*)&used_save_stations_and_elevators[2 * area_index];
        ushort v2 = *(ushort*)RomPtr(0x82, (ushort)(k + 2 * area_index));
        if (v2 != 0)
            DrawMapIconsOfType(v2, R34, R36, r3);
    }

    public static void DrawDebugElevatorMapIcons(ushort a, ushort k, ushort r3)  // 0x82B7EB
    {
        ushort R34 = a;
        ushort R36 = *(ushort*)&used_save_stations_and_elevators[2 * area_index + 1];
        ushort v2 = *(ushort*)RomPtr(0x82, (ushort)(k + 2 * area_index));
        if (v2 != 0)
            DrawMapIconsOfType(v2, R34, R36, r3);
    }

    public static void DrawSimpleMapIcons(ushort a, ushort k, ushort r3)  // 0x82B805
    {
        ushort R34 = a;
        ushort v2 = *(ushort*)RomPtr(0x82, (ushort)(k + 2 * area_index));
        if (v2 != 0)
            DrawMapIconsOfType(v2, R34, 0xffff, r3);
    }

    public static void DrawMapIconsOfType(ushort a, ushort r34, ushort r36, ushort r3)  // 0x82B81C
    {
        sbyte v3;
        short v4;
        while (true)
        {
            ushort* v2 = (ushort*)RomPtr(0x82, a);
            if ((*v2 & 0x8000) != 0)
                break;
            v3 = (sbyte)(r36 & 1);
            r36 >>= 1;
            if (v3 != 0)
            {
                v4 = (short)CheckIfMapPositionIsExplored(v2[0], v2[1]);
                if (v4 != 0)
                    DrawMenuSpritemap(r34, (ushort)(v2[0] - reg_BG1HOFS), (ushort)(v2[1] - reg_BG1VOFS), r3);
            }
            a += 4;
        }
    }

    private static readonly ConstTable<byte> kBits0x80Shr = Table<byte>([0x80, 0x40, 0x20, 0x10, 8, 4, 2, 1]);
    public static ushort CheckIfMapPositionIsExplored(ushort k, ushort j)  // 0x82B855
    {
        int r18 = (ushort)(k & 0xFF00) >> 1;
        r18 += (byte)k >> 6;
        r18 += (ushort)(j & 0xFFF8) >> 1;
        ushort v3 = (ushort)(k >> 3 & 7);
        return (ushort)((kBits0x80Shr[v3] & map_tiles_explored[r18]) != 0 ? 1 : 0);
    }

    public static void DrawBossMapIcons(ushort a, ushort k)  // 0x82B892
    {
        int bits = boss_bits_for_area[area_index];
        int t = *(ushort*)RomPtr(0x82, (ushort)(k + 2 * area_index));
        if (t == 0)
            return;
        ushort* v4 = (ushort*)RomPtr(0x82, (ushort)t);
        for (; ; v4 += 2)
        {
            if (v4[0] == 0xffff)
                return;
            if (v4[0] != 0xfffe)
            {
                int v5 = bits & 1;
                bits >>= 1;
                if (v5 != 0)
                {
                    DrawMenuSpritemap(0x62, (ushort)(v4[0] - reg_BG1HOFS), (ushort)(v4[1] - reg_BG1VOFS), 3584);
                    DrawMenuSpritemap(a, (ushort)(v4[0] - reg_BG1HOFS), (ushort)(v4[1] - reg_BG1VOFS), 3072);
                    continue;
                }
                if (has_area_map != 0)
                {
                    DrawMenuSpritemap(a, (ushort)(v4[0] - reg_BG1HOFS), (ushort)(v4[1] - reg_BG1VOFS), 3584);
                    continue;
                }
            }
            bits >>= 1;
        }
    }

    public static void DrawMapScrollArrowAndCheckToScroll(byte db, ushort k)  // 0x82B90A
    {
        ushort* v1 = (ushort*)RomPtrWithBank(db, k);
        DrawPauseScreenSpriteAnim(v1[2], *v1, v1[1]);
        byte* v2 = RomPtrWithBank(db, k);
        if ((joypad1_lastkeys & Word(v2 + 6)) != 0 && map_scrolling_direction == 0)
            map_scrolling_direction = Word(v2 + 8);
    }

    public static void HandleMapScrollArrows()  // 0x82B934
    {
        if (Sign16(map_min_x_scroll - 24 - reg_BG1HOFS))
            DrawMapScrollArrowAndCheckToScroll(0x82, addr_stru_82B9A0);
        if (!Sign16(map_max_x_scroll - 232 - reg_BG1HOFS))
            DrawMapScrollArrowAndCheckToScroll(0x82, addr_stru_82B9AA);
        if (Sign16(map_min_y_scroll - 56 - reg_BG1VOFS))
            DrawMapScrollArrowAndCheckToScroll(0x82, addr_stru_82B9B4);
        if (Sign16(map_max_y_scroll - 177 - reg_BG1VOFS))
        {
            if (map_scrolling_direction == g_stru_82B9BE.map_scroll_dir)
            {
                map_scrolling_gear_switch_timer = 0;
                map_scrolling_direction = 0;
                map_scrolling_speed_index = 0;
            }
        }
        else
            DrawMapScrollArrowAndCheckToScroll(0x82, addr_stru_82B9BE);
    }

    public static void MapScreenDrawSamusPositionIndicator()  // 0x82B9C8
    {
        ushort a = UpdateSamusPositionIndicatorAnimation();
        DrawMenuSpritemap(a, (ushort)(8 * (room_x_coordinate_on_map + (byte)(samus_x_pos >> 8)) - reg_BG1HOFS), (ushort)(8 * (room_y_coordinate_on_map + (byte)(samus_y_pos >> 8) + 1) - reg_BG1VOFS), 3584);
    }

    public static ushort UpdateSamusPositionIndicatorAnimation()  // 0x82B9FC
    {
        ushort v0 = samus_position_indicator_animation_timer;
        if (v0 == 0)
        {
            ushort v1 = (ushort)(samus_position_indicator_animation_frame + 2);
            if ((short)(v1 - 8) >= 0)
            {
                ++samus_position_indicator_animation_loop_counter;
                v1 = 0;
            }
            samus_position_indicator_animation_frame = v1;
            v0 = kMap_SamusPositionIndicator_Delays[v1 >> 1];
            samus_position_indicator_animation_timer = v0;
        }
        samus_position_indicator_animation_timer = (ushort)(v0 - 1);
        return kMap_SamusPositionIndicator_SpritemapIds[samus_position_indicator_animation_frame >> 1];
    }

    public static void DisplayMapElevatorDestinations()  // 0x82BB30
    {
        if (map_station_byte_array[area_index] != 0)
            for (int i = kMapElevatorDests[area_index]; ; i += 6)
            {
                byte* v1 = RomPtr(0x82, (ushort)i);
                if (Word(v1) == 0xFFFF)
                    break;
                DrawMenuSpritemap(Word(v1 + 4), (ushort)(Word(v1) - reg_BG1HOFS), (ushort)(Word(v1 + 2) - reg_BG1VOFS), 0);
            }
    }

    public static void HandleGameOverBabyMetroid()  // 0x82BB75
    {
        if (enemy_data[0].instruction_timer != 0)
            sub_82BB7F(enemy_data[0].instruction_timer);
        else
            sub_82BBDD();
    }

    public static void CallBabyMetroidPlaySfx(uint ea)
    {
        switch (ea)
        {
            case Fn.BabyMetroidPlaySfx0x23: BabyMetroidPlaySfx0x23(); return;
            case Fn.BabyMetroidPlaySfx0x26: BabyMetroidPlaySfx0x26(); return;
            case Fn.BabyMetroidPlaySfx0x27: BabyMetroidPlaySfx0x27(); return;
            default: Unreachable(); break;
        }
    }

    public static void sub_82BB7F(ushort a)  // 0x82BB7F
    {
        ushort current_instruction = enemy_data[0].current_instruction;
        enemy_data[0].instruction_timer = (ushort)(a - 1);
        if (a == 1)
        {
            byte* v2 = RomPtr(0x82, enemy_data[0].current_instruction);
            if (Word(v2 + 6) == 0xFFFF)
                sub_82BBDD();
            else if ((short)(Word(v2 + 6) + 1) >= 0)
            {
                enemy_data[0].instruction_timer = Word(v2 + 6);
                enemy_data[0].current_instruction += 6;
                DrawBabyMetroid((ushort)(current_instruction + 6));
            }
            else
                CallBabyMetroidPlaySfx((uint)(Word(v2 + 6) | 0x820000));
        }
        else
            DrawBabyMetroid(enemy_data[0].current_instruction);
    }

    public static void sub_82BBDD()  // 0x82BBDD
    {
        enemy_data[0].current_instruction = addr_kgameOverBabyMetridInstructionList;
        enemy_data[0].instruction_timer = 10;
        sub_82BB7F(0xA);
    }

    public static void DrawBabyMetroid(ushort k)  // 0x82BB9E
    {
        ushort v1 = *((ushort*)RomPtr(0x82, k) + 2);
        for (int i = 0; i < 32; i += 2)
            palette_buffer[(i >> 1) + 192] = *(ushort*)RomPtr(0x82, (ushort)(v1 + i));
        byte* v3 = RomPtr(0x82, k);
        DrawMenuSpritemap(Word(v3 + 2), 0x7C, 0x50, 2048);
        DrawMenuSpritemap(0x64, 0x7C, 0x50, 2560);
    }

    public static void FinishProcessingGameOverBabyMetroidAsm()  // 0x82BBF0
    {
        ushort t = *((ushort*)RomPtr(0x82, enemy_data[0].current_instruction) + 4);
        enemy_data[0].instruction_timer = t;
        enemy_data[0].current_instruction += 8;
        if (t == 0xFFFF)
            sub_82BBDD();
        else
            DrawBabyMetroid(enemy_data[0].current_instruction);
    }

    public static void BabyMetroidPlaySfx0x23()  // 0x82BC0C
    {
        QueueSfx3_Max6(0x23);
        FinishProcessingGameOverBabyMetroidAsm();
    }

    public static void BabyMetroidPlaySfx0x26()  // 0x82BC15
    {
        QueueSfx3_Max6(0x26);
        FinishProcessingGameOverBabyMetroidAsm();
    }

    public static void BabyMetroidPlaySfx0x27()  // 0x82BC1E
    {
        QueueSfx3_Max6(0x27);
        FinishProcessingGameOverBabyMetroidAsm();
    }

    public static void CancelSoundEffects()  // 0x82BE17
    {
        QueueSfx1_Max6(2);
        QueueSfx2_Max6(0x71);
        QueueSfx3_Max6(1);
    }

    public static void QueueSamusMovementSfx()  // 0x82BE2F
    {
        if ((speed_boost_counter & 0xFF00) == 1024)
            QueueSfx3_Max6(Code(0x82BE3C, 0x2B));
        if (!Sign16(flare_counter - 16))
            QueueSfx1_Max6(Code(0x82BE4B, 0x41));
        CallSomeSamusCode(0x14);
    }

    public static byte AdvancePaletteFadeForAllPalettes_0xc()  // 0x82D961
    {
        palette_change_denom = Code(0x82D961, 12);
        return AdvancePaletteFadeForAllPalettes();
    }

    public static byte AdvancePaletteFade_BgPalette6()  // 0x82D96C
    {
        palette_change_denom = 12;
        if (palette_change_num <= 0xD)
        {
            for (int i = 192; i < 0xE0; i += 2)
                palette_buffer[i >> 1] = CalculateNthTransitionColorFromXtoY(palette_change_num, palette_buffer[i >> 1], target_palettes[i >> 1]);
            ++palette_change_num;
            return 0;
        }
        else
        {
            palette_change_num = 0;
            return 1;
        }
    }

    public static byte AdvanceGradualColorChangeOfPalette(ushort k, ushort j)  // 0x82D9B8
    {
        palette_change_denom = 15;
        if ((short)(15 - palette_change_num) >= 0)
        {
            ushort R34 = j;
            do
            {
                palette_buffer[k >> 1] = CalculateNthTransitionColorFromXtoY((ushort)(palette_change_num + 1), palette_buffer[k >> 1], target_palettes[k >> 1]);
                k += 2;
            }
            while (k < R34);
            ++palette_change_num;
            return 0;
        }
        else
        {
            palette_change_num = 0;
            return 1;
        }
    }

    public static byte AdvancePaletteFadeForAllPalettes()  // 0x82DA02
    {
        if ((ushort)(palette_change_denom + 1) >= palette_change_num)
        {
            for (int i = 0; i < 0x200; i += 2)
            {
                g_word_7EC404 = (ushort)i;
                int v2 = i >> 1;
                if (target_palettes[v2] != palette_buffer[v2])
                {
                    ushort v3 = CalculateNthTransitionColorFromXtoY(palette_change_num, palette_buffer[v2], target_palettes[v2]);
                    i = g_word_7EC404;
                    palette_buffer[g_word_7EC404 >> 1] = v3;
                }
            }
            ++palette_change_num;
            return 0;
        }
        else
        {
            palette_change_num = 0;
            return 1;
        }
    }

    public static ushort CalculateNthTransitionColorFromXtoY(ushort a, ushort k, ushort j)  // 0x82DA4A
    {
        return (ushort)(CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k & 0x1F), (ushort)(j & 0x1F)) | CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k >> 5 & 0x1F), (ushort)(j >> 5 & 0x1F)) << 5 | CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k >> 10 & 0x1F), (ushort)(j >> 10 & 0x1F)) << 10);
    }

    public static ushort CalculateNthTransitionColorComponentFromXtoY(ushort a, ushort k, ushort j)  // 0x82DAA6
    {
        if (a == 0)
            return k;
        ushort v4 = (ushort)(a - 1);
        if (v4 == palette_change_denom)
            return j;
        ushort RegWord = SnesDivide((ushort)(abs16((ushort)(j - k)) << 8), (byte)(palette_change_denom - (v4 + 1) + 1));
        ushort r18 = (ushort)(Sign16(j - k) ? -RegWord : RegWord);
        return (ushort)((ushort)(r18 + (k << 8)) >> 8);
    }

    public static byte sub_82DAF7(ushort a)  // 0x82DAF7
    {
        palette_change_denom = 12;
        return sub_82DB0C(a);
    }

    public static byte sub_82DB0C(ushort a)  // 0x82DB0C
    {
        if ((ushort)(palette_change_denom + 1) >= palette_change_num)
        {
            g_word_7EC404 = 0;
            while (a != 0)
            {
                if ((a & 1) == 0)
                    g_word_7EC404 += 32;
                else
                    sub_82DB41();
                a >>= 1;
            }
            ++palette_change_num;
            return 0;
        }
        else
        {
            palette_change_num = 0;
            return 1;
        }
    }

    public static void sub_82DB41()  // 0x82DB41
    {
        ushort v0 = g_word_7EC404;
        do
        {
            int v1 = v0 >> 1;
            if (target_palettes[v1] != palette_buffer[v1])
            {
                ushort v2 = CalculateNthTransitionColorFromXtoY(palette_change_num, palette_buffer[v1], target_palettes[v1]);
                v0 = g_word_7EC404;
                palette_buffer[g_word_7EC404 >> 1] = v2;
            }
            v0 += 2;
            g_word_7EC404 = v0;
        }
        while ((v0 & 0x1F) != 0);
    }

    public static void HandleSamusOutOfHealthAndGameTile()  // 0x82DB69
    {
        if ((short)samus_health <= 0)
            if ((reserve_health_mode & 1) != 0 && samus_reserve_health != 0)
            {
                time_is_frozen_flag = 0x8000;
                game_state = kGameState_27_ReserveTanksAuto;
                CallSomeSamusCode(0x1B);
            }
            else
            {
                if (game_state != kGameState_8_MainGameplay)
                    return;
                time_is_frozen_flag = 0x8000;
                CallSomeSamusCode(0x11);
                game_state = kGameState_19_SamusNoHealth;
            }
        if (!Sign16(++game_time_frames - 60))
        {
            game_time_frames = 0;
            if (!Sign16(++game_time_seconds - 60))
            {
                game_time_seconds = 0;
                if (!Sign16(++game_time_minutes - 60))
                {
                    game_time_minutes = 0;
                    ++game_time_hours;
                }
            }
        }
        if (!Sign16(game_time_hours - 100))
        {
            game_time_frames = 59;
            game_time_seconds = 59;
            game_time_minutes = 59;
            game_time_hours = 99;
        }
    }

    public static byte GameState_27_ReserveTanksAuto()  // 0x82DC10
    {
        if (coroutine_state_1 == 0 && RefillHealthFromReserveTanks() != 0)
        {
            time_is_frozen_flag = 0;
            game_state = kGameState_8_MainGameplay;
            CallSomeSamusCode(0x10);
        }
        if (GameState_8_MainGameplay() != 0)
            return 1;
        Samus_LowHealthCheck_0();
        return 0;
    }

    public static byte RefillHealthFromReserveTanks()  // 0x82DC31
    {
        bool v0 = false;
        if (samus_reserve_health != 0)
        {
            if ((nmi_frame_counter_word & 7) == 0)
                QueueSfx3_Max3(0x2D);
            if (!((short)(++samus_health - samus_max_health) >= 0))
                goto end_1;
            samus_health = samus_max_health;
        LABEL_9:
            samus_reserve_health = 0;
            return (byte)(samus_reserve_health == 0 ? 1 : 0);
        end_1:
            ;
            v0 = (--samus_reserve_health & 0x8000) != 0;
            if (samus_reserve_health == 0)
                goto LABEL_9;
            if (v0)
            {
                samus_health += samus_reserve_health;
                goto LABEL_9;
            }
        }
        return (byte)(samus_reserve_health == 0 ? 1 : 0);
    }

    public static byte GameState_19_SamusNoHealth()  // 0x82DC80
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        for (int i = 255; i >= 0; --i)
            ram3000.pause_menu_map_tilemap[i + 384] = palette_buffer[i];
        for (int j = 382; (j & 0x8000) == 0; j -= 2)
            target_palettes[j >> 1] = 0;
        for (int k = 94; (k & 0x8000) == 0; k -= 2)
            target_palettes[(k >> 1) + 208] = 0;
        for (int m = 30; (m & 0x8000) == 0; m -= 2)
            target_palettes[(m >> 1) + 192] = palette_buffer[(m >> 1) + 192];
        game_options_screen_index = 3;
        g_word_7E0DE4 = 0;
        g_word_7E0DE6 = 0;
        g_word_7E0DE8 = 0;
        hud_item_index = 0;
        samus_auto_cancel_hud_item_index = 0;
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        ++game_state;
        return 0;
    }

    public static byte GameState_20_SamusNoHealth_BlackOut()  // 0x82DCE0
    {
        if (GameState_8_MainGameplay() != 0)
            return 1;
        palette_change_denom = 6;
        if (AdvancePaletteFadeForAllPalettes() != 0)
        {
            WaitUntilEndOfVblankAndClearHdma();
            DisableIrqInterrupts();
            fx_layer_blending_config_a = 0;
            cur_irq_handler = 0;
            next_gameplay_CGWSEL = 0;
            next_gameplay_CGADSUB = 0;
            reg_TM = 16;
            reg_TS = 0;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_BGMODE = 9;
            game_options_screen_index = 0;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            for (int i = 254; i >= 0; i -= 2)
                eproj_y_subpos[(i >> 1) + 15] = 0;
            g_word_7E0DE8 = 16;
            game_options_screen_index = 3;
            g_word_7E0DE4 = 0;
            g_word_7E0DE6 = 0;
            ++game_state;
            power_bomb_explosion_status = 0;
            QueueSfx1_Max15(2);
            QueueSfx2_Max15(0x71);
            QueueSfx3_Max15(1);
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8(0xFF39);
            QueueMusic_DelayedY(5, 0xE);
        }
        return 0;
    }

    public static byte GameState_21_SamusNoHealth()  // 0x82DD71
    {
        Samus_DrawWhenNotAnimatingOrDying();
        if (HasQueuedMusic() == 0)
        {
            StartSamusDeathAnimation();
            ++game_state;
        }
        return 0;
    }

    public static byte GameState_22_SamusNoHealth_Dying()  // 0x82DD87
    {
        DrawSamusStartingDeathAnim_();
        bool v0 = (--g_word_7E0DE8 & 0x8000) != 0;
        if (g_word_7E0DE8 == 0 || v0)
            ++game_state;
        return 0;
    }

    public static byte GameState_23_SamusNoHealth_Flashing()  // 0x82DD9A
    {
        if (HandleSamusDeathSequence() != 0)
            ++game_state;
        else
            Samus_DrawDuringDeathAnim();
        return 0;
    }

    public static byte GameState_24_SamusNoHealth_Explosion()  // 0x82DDAF
    {
        if (GameState_24_SamusNoHealth_Explosion_Helper() != 0)
        {
            screen_fade_delay = 1;
            screen_fade_counter = 1;
            ++game_state;
        }
        return 0;
    }

    public static byte GameState_25_SamusNoHealth_BlackOut()  // 0x82DDC7
    {
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            ++game_state;
            menu_index = 0;
            debug_disable_sounds = 0;
        }
        return 0;
    }

    public static void LoaadDesinationRoomCreBitset()  // 0x82DDF1
    {
        ushort room_definition_ptr = get_DoorDef(door_def_ptr)->room_definition_ptr;
        previous_cre_bitset = cre_bitset;
        cre_bitset = get_RoomDefHeader(room_definition_ptr)->cre_bitset_;
    }

    public static void LoadDoorHeader()  // 0x82DE12
    {
        DoorDef* DoorDef;
        short samus_distance_from_door;
        DoorDef = get_DoorDef(door_def_ptr);
        room_ptr = DoorDef->room_definition_ptr;
        elevator_door_properties_orientation = *(ushort*)&DoorDef->door_bitflags;
        elevator_flags = (ushort)(elevator_door_properties_orientation & 0x80);
        door_direction = DoorDef->door_orientation;
        door_destination_x_pos = (ushort)(DoorDef->x_pos_in_room << 8);
        door_destination_y_pos = (ushort)(DoorDef->y_pos_in_room << 8);
        samus_distance_from_door = (short)DoorDef->samus_distance_from_door;
        if (samus_distance_from_door < 0)
            if ((door_direction & 2) != 0)
                samus_distance_from_door = 384;
            else
                samus_distance_from_door = 200;
        uint t = (uint)(samus_distance_from_door << (SharedCode.Has(HackRule.FastDoors) ? 9 : 8));
        samus_door_transition_subspeed = (ushort)(t & 0xffff);
        samus_door_transition_speed = (ushort)(t >> 16);
    }

    public static void LoadRoomHeader()  // 0x82DE6F
    {
        RoomDefHeader* RoomDefHeader;
        RoomDefHeader = get_RoomDefHeader(room_ptr);
        room_index = RoomDefHeader->semiunique_room_number;
        area_index = RoomDefHeader->area_index_;
        room_x_coordinate_on_map = RoomDefHeader->x_coordinate_on_map;
        room_y_coordinate_on_map = RoomDefHeader->y_coordinate_on_map;
        room_width_in_scrolls = RoomDefHeader->width;
        room_width_in_blocks = (ushort)(16 * room_width_in_scrolls);
        room_height_in_scrolls = RoomDefHeader->height;
        room_height_in_blocks = (ushort)(16 * room_height_in_scrolls);
        up_scroller = RoomDefHeader->up_scroller_;
        down_scroller = RoomDefHeader->down_scroller_;
        door_list_pointer = RoomDefHeader->ptr_to_doorout;
        HandleRoomDefStateSelect(room_ptr);
        ushort prod = Mult8x8((byte)room_width_in_blocks, (byte)room_height_in_blocks);
        room_size_in_blocks = (ushort)(2 * prod);
    }

    public static void LoadStateHeader()  // 0x82DEF2
    {
        RoomDefRoomstate* RD = get_RoomDefRoomstate(roomdefroomstate_ptr);
        TileSet* TS = get_TileSet(kStateHeaderTileSets[RD->graphics_set]);
        tileset_tile_table_pointer = TS->tile_table_ptr;
        tileset_tiles_pointer = TS->tiles_ptr;
        tileset_compr_palette_ptr = TS->palette_ptr;
        room_compr_level_data_ptr = RD->compressed_room_map_ptr;
        room_music_data_index = RD->music_track;
        room_music_track_index = RD->music_control;
        room_layer3_asm_ptr = RD->room_layer3_fx_ptr;
        room_enemy_population_ptr = RD->enemy_population_ptr_;
        room_enemy_tilesets_ptr = RD->enemy_tilesets_ptr;
        *(ushort*)Ptr(ref layer2_scroll_x) = RD->vertical_screen_nudge_limit;
        room_main_code_ptr = RD->main_code_ptr;
    }

    public static void WaitUntilEndOfVblankAndEnableIrq()  // 0x82DF69
    {
        if ((reg_NMITIMEN & 0x30) != 0x30)
            EnableIrqInterruptsNow();
    }

    public static void PointlessFunctionStupidToo()  // 0x82DF80
    {
    }

    public static void SaveMapExploredifElevator()  // 0x82DF99
    {
        if ((elevator_door_properties_orientation & 0xF) != 0)
            SetElevatorsAsUsed();
        if ((get_DoorDef(door_def_ptr)->door_bitflags & 0x40) != 0)
            SaveExploredMapTilesToSaved();
    }

    public static void LoadMapExploredIfElevator()  // 0x82DFB6
    {
        if ((get_DoorDef(door_def_ptr)->door_bitflags & 0x40) != 0)
            LoadMirrorOfExploredMapTiles();
    }

    public static void EnsureSamusDrawnEachFrame()  // 0x82DFC7
    {
        if (elevator_flags == 0)
            Samus_DrawWhenNotAnimatingOrDying();
    }

    public static void LoadEnemyGfxToVram()  // 0x82DFD1
    {
        EnemyDef* ED;
        ushort dst = 0x7000;
        ushort v0 = room_enemy_tilesets_ptr;
        if (room_enemy_tilesets_ptr != 0)
            for (int i = room_enemy_tilesets_ptr; ; v0 = (ushort)i)
            {
                ushort enemy_def = get_EnemyTileset(v0)->enemy_def;
                if (enemy_def == 0xFFFF)
                    break;
                ED = get_EnemyDef_A2(enemy_def);
                ushort vram_update_size;
                ushort vram_update_dst;
                if ((ED->tile_data_size & 0x8000) != 0)
                {
                    vram_update_size = (ushort)(ED->tile_data_size & 0x7FFF);
                    vram_update_dst = (ushort)((ushort)(get_EnemyTileset((ushort)i)->vram_dst & 0xF000) >> 4 | 0x6000);
                }
                else
                {
                    vram_update_size = ED->tile_data_size;
                    vram_update_dst = dst;
                    dst += (ushort)(ED->tile_data_size >> 1);
                }
                CopyToVramNow(vram_update_dst, Load24(&ED->tile_data), vram_update_size);
                i += 4;
            }
    }

    public static void LoadRoomMusic()  // 0x82E071
    {
        if (game_state < kGameState_40_TransitionToDemo && room_music_data_index != 0 && room_music_data_index != music_data_index)
        {
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8((ushort)(room_music_data_index | 0xFF00));
        }
    }

    public static void UpdateMusicTrackIndex()  // 0x82E09B
    {
        if (game_state < kGameState_40_TransitionToDemo && room_music_track_index != 0)
        {
            ushort r18 = (ushort)(room_music_data_index << 8);
            r18 |= room_music_track_index;
            ushort r20 = (ushort)(music_data_index << 8);
            r20 |= music_track_index;
            if (r18 != r20)
                music_track_index = room_music_track_index;
        }
    }

    public static void LoadNewMusicTrackIfChanged()  // 0x82E0D5
    {
        if (game_state < 0x28 && room_music_track_index != 0)
        {
            ushort r18 = (ushort)(room_music_data_index << 8);
            r18 |= room_music_track_index;
            ushort r20 = (ushort)(music_data_index << 8);
            r20 |= music_track_index;
            if (r18 != r20)
                QueueMusic_DelayedY(room_music_track_index, 6);
        }
    }

    public static void NullFunc()  // 0x82E113
    {
    }

    public static void PlayRoomMusicTrackAfterAFrames(ushort a)  // 0x82E118
    {
        if (game_state < kGameState_40_TransitionToDemo)
        {
            QueueMusic_DelayedY(0, a);
            QueueMusic_Delayed8(music_track_index);
        }
    }

    public static void LoadColorsForSpritesBeamsAndEnemies()  // 0x82E139
    {
        ushort j;
        ushort k;
        for (int i = 30; i >= 0; i -= 2)
            target_palettes[(i >> 1) + 208] = kInitialPalette[(i >> 1) + 208];
        for (j = 30; (j & 0x8000) == 0; j -= 2)
            target_palettes[(j >> 1) + 224] = palette_buffer[(j >> 1) + 224];
        for (k = 30; (k & 0x8000) == 0; k -= 2)
            target_palettes[(k >> 1) + 128] = kCommonSpritesPalette1[k >> 1];
    }

    public static byte CallDoorTransitionFunction_Async(uint ea)
    {
        switch (ea)
        {
            case Fn.DoorTransitionFunction_HandleElevator: return DoorTransitionFunction_HandleElevator();
            case Fn.DoorTransitionFunction_Wait48frames: return DoorTransitionFunction_Wait48frames();
            case Fn.DoorTransitionFunction_WaitForSoundsToFinish: return DoorTransitionFunction_WaitForSoundsToFinish();
            case Fn.DoorTransitionFunction_FadeOutScreen: return DoorTransitionFunction_FadeOutScreen();
            case Fn.DoorTransitionFunction_LoadDoorHeaderEtc: return DoorTransitionFunction_LoadDoorHeaderEtc();
            case Fn.DoorTransitionFunction_ScrollScreenToAlignment: return DoorTransitionFunction_ScrollScreenToAlignment();
            case Fn.DoorTransitionFunction_FixDoorsMovingUp: return DoorTransitionFunction_FixDoorsMovingUp();
            case Fn.DoorTransitionFunction_SetupNewRoom: return DoorTransitionFunction_SetupNewRoom();
            case Fn.DoorTransitionFunction_SetupScrolling: return DoorTransitionFunction_SetupScrolling();
            case Fn.DoorTransitionFunction_PlaceSamusLoadTiles: return DoorTransitionFunction_PlaceSamusLoadTiles();
            case Fn.DoorTransitionFunction_LoadMoreThings_Async: return DoorTransitionFunction_LoadMoreThings_Async();
            case Fn.DoorTransition_C_HandleAnimTiles: return DoorTransition_C_HandleAnimTiles();
            case Fn.DoorTransition_WaitForMusicToClear: return DoorTransition_WaitForMusicToClear();
            case Fn.DoorTransition_HandleTransition: return DoorTransition_HandleTransition();
            case Fn.DoorTransition_FadeInScreenAndFinish: return DoorTransition_FadeInScreenAndFinish();
            default: return (byte)(Unreachable() ? 1 : 0);
        }
    }

    public static byte GameState_9_HitDoorBlock()  // 0x82E169
    {
        return CallDoorTransitionFunction_Async((uint)(door_transition_function | 0x820000));
    }

    public static byte DoorTransitionFunction_HandleElevator()  // 0x82E17D
    {
        if (elevator_flags == 0)
        {
            ++game_state;
            return GameState_10_LoadingNextRoom_Async();
        }
        CallSomeSamusCode(0);
        if ((elevator_direction & 0x8000) != 0)
        {
            ++game_state;
            return GameState_10_LoadingNextRoom_Async();
        }
        downwards_elevator_delay_timer = 48;
        door_transition_function = Low(Fn.DoorTransitionFunction_Wait48frames);
        return DoorTransitionFunction_Wait48frames();
    }

    public static byte DoorTransitionFunction_Wait48frames()  // 0x82E19F
    {
        if ((--downwards_elevator_delay_timer & 0x8000) != 0)
        {
            ++game_state;
            return GameState_10_LoadingNextRoom_Async();
        }
        else
        {
            DetermineWhichEnemiesToProcess();
            EnemyMain();
            DrawSamusEnemiesAndProjectiles();
            EnsureSamusDrawnEachFrame();
        }
        return 0;
    }

    public static byte GameState_10_LoadingNextRoom_Async()  // 0x82E1B7
    {
        int i = 0;
        int v1 = 0;
        door_transition_flag_enemies = 1;
        door_transition_flag_elevator_zebetites = 1;
        debug_disable_minimap = 0;
        save_station_lockout_flag = 0;
        DetermineWhichEnemiesToProcess();
        EnemyMain();
        DrawSamusEnemiesAndProjectiles();
        EnsureSamusDrawnEachFrame();
        LoaadDesinationRoomCreBitset();
        for (i = 254; i >= 0; i -= 2)
        {
            v1 = i >> 1;
            target_palettes[v1] = 0;
            target_palettes[v1 + 128] = 0;
        }
        target_palettes[9] = palette_buffer[9];
        target_palettes[10] = palette_buffer[10];
        target_palettes[13] = palette_buffer[13];
        target_palettes[14] = palette_buffer[14];
        target_palettes[17] = palette_buffer[17];
        target_palettes[18] = palette_buffer[18];
        target_palettes[19] = palette_buffer[19];
        target_palettes[29] = palette_buffer[29];
        if (((previous_cre_bitset | cre_bitset) & 1) == 0)
        {
            target_palettes[20] = palette_buffer[20];
            target_palettes[21] = palette_buffer[21];
            target_palettes[22] = palette_buffer[22];
            target_palettes[23] = palette_buffer[23];
            target_palettes[28] = palette_buffer[28];
            if (timer_status != 0)
            {
                target_palettes[209] = palette_buffer[209];
                target_palettes[210] = palette_buffer[210];
                target_palettes[212] = palette_buffer[212];
                target_palettes[221] = palette_buffer[221];
                DrawTimer();
            }
        }
        ClearSoundsWhenGoingThroughDoor();
        QueueSfx2_Max15(0x71);
        debug_disable_sounds = 0xffff;
        door_transition_function = Low(Fn.DoorTransitionFunction_WaitForSoundsToFinish);
        ++game_state;
        return 0;
    }

    public static byte GameState_11_LoadingNextRoom_Async()  // 0x82E288
    {
        if (CallDoorTransitionFunction_Async((uint)(door_transition_function | 0x820000)) != 0)
            return 1;
        if (timer_status != 0)
            DrawTimer();
        return 0;
    }

    public static byte DoorTransitionFunction_WaitForSoundsToFinish()  // 0x82E29E
    {
        DetermineWhichEnemiesToProcess();
        EnemyMain();
        DrawSamusEnemiesAndProjectiles();
        EnsureSamusDrawnEachFrame();
        if ((sfx_writepos[0] - sfx_readpos[0] & 0xF) == 0 && (sfx_writepos[1] - sfx_readpos[1] & 0xF) == 0 && (sfx_writepos[2] - sfx_readpos[2] & 0xF) == 0)
            door_transition_function = Low(Fn.DoorTransitionFunction_FadeOutScreen);
        return 0;
    }

    public static byte DoorTransitionFunction_FadeOutScreen()  // 0x82E2DB
    {
        if (AdvancePaletteFadeForAllPalettes_0xc() != 0)
            door_transition_function = Low(Fn.DoorTransitionFunction_LoadDoorHeaderEtc);
        else
        {
            DetermineWhichEnemiesToProcess();
            EnemyMain();
            DrawSamusEnemiesAndProjectiles();
            EnsureSamusDrawnEachFrame();
        }
        return 0;
    }

    public static byte DoorTransitionFunction_LoadDoorHeaderEtc()  // 0x82E2F7
    {
        LoadDoorHeader();
        sub_8882AC();
        hdma_objects_enable_flag &= 0x7fff;
        irqhandler_next_handler = 8;
        door_transition_function = Low(Fn.DoorTransitionFunction_ScrollScreenToAlignment);
        return 0;
    }

    public static byte DoorTransitionFunction_ScrollScreenToAlignment()  // 0x82E310
    {
        if ((door_direction & 2) == 0)
            goto else_2;
        if ((byte)layer1_x_pos != 0)
        {
            if ((layer1_x_pos & 0x80) != 0)
                ++layer1_x_pos;
            else
                --layer1_x_pos;
            goto LABEL_10;
        }
        goto end_2;
        else_2:
        ;
        if ((byte)layer1_y_pos == 0)
            goto end_1;
        if ((layer1_y_pos & 0x80) != 0)
            ++layer1_y_pos;
        else
            --layer1_y_pos;
        LABEL_10:
        CalculateLayer2PosAndScrollsWhenScrolling();
        return 0;
        end_1:
        ;
        end_2:
        ;
        CalculateLayer2PosAndScrollsWhenScrolling();
        door_transition_function = Low(Fn.DoorTransitionFunction_FixDoorsMovingUp);
        return 0;
    }

    public static byte DoorTransitionFunction_FixDoorsMovingUp()  // 0x82E353
    {
        if ((door_direction & 3) == 3)
            FixDoorsMovingUp();
        door_transition_function = Low(Fn.DoorTransitionFunction_SetupNewRoom);
        return 0;
    }

    public static byte DoorTransitionFunction_SetupNewRoom()  // 0x82E36E
    {
        SaveMapExploredifElevator();
        LoadRoomHeader();
        LoadStateHeader();
        LoadMapExploredIfElevator();
        InitializeSpecialEffectsForNewRoom();
        LoadLevelScrollAndCre();
        door_transition_function = Low(Fn.DoorTransitionFunction_SetupScrolling);
        return 0;
    }

    public static byte DoorTransitionFunction_SetupScrolling()  // 0x82E38E
    {
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
        scrolling_finished_hook = 0;
        if ((door_direction & 3) == 2)
            ++reg_BG1VOFS;
        if ((door_direction & 3) != 3)
            door_transition_frame_counter = 0;
        DoorTransitionScrollingSetup();
        door_transition_function = Low(Fn.DoorTransitionFunction_PlaceSamusLoadTiles);
        return 0;
    }

    public static byte DoorTransitionFunction_PlaceSamusLoadTiles()  // 0x82E3C0
    {
        ushort v0;
        samus_x_pos = (ushort)(layer1_x_pos + (byte)samus_x_pos);
        samus_prev_x_pos = samus_x_pos;
        samus_y_pos = (ushort)(layer1_y_pos + (byte)samus_y_pos);
        samus_prev_y_pos = samus_y_pos;
        door_transition_flag = 0;
        if ((door_direction & 3) == Code(0x82E3F1, 2))
            v0 = 16;
        else
            v0 = 22;
        irqhandler_next_handler = v0;
        WaitUntilEndOfVblankAndEnableIrq();
        if ((cre_bitset & 2) != 0 && door_def_ptr != addr_kDoorDef_947a)
            DecompressToMem(0xb98000, g_ram + 0x7000);
        DecompressToMem(Load24(Ptr(ref tileset_tiles_pointer)), g_ram + 0x2000);
        DecompressToMem(Load24(Ptr(ref tileset_compr_palette_ptr)), g_ram + 0xc200);
        CopyToVramNow(0x0000, 0x7e2000, 0x2000);
        CopyToVramNow(0x1000, 0x7e4000, 0x2000);
        CopyToVramNow(0x2000, 0x7e6000, 0x1000);
        if ((cre_bitset & 6) != 0 && door_def_ptr != addr_kDoorDef_947a)
        {
            CopyToVramNow(0x2800, 0x7e7000, 0x1000);
            CopyToVramNow(0x3000, 0x7e8000, 0x2000);
            CopyToVramNow(0x4000, 0x9ab200, 0x1000);
        }
        if ((door_direction & 3) == 3)
            irqhandler_next_handler = 16;
        door_transition_function = Low(Fn.DoorTransitionFunction_LoadMoreThings_Async);
        return 0;
    }

    public static byte DoorTransitionFunction_LoadMoreThings_Async()
    {
        ushort bg_data_ptr = 0;
        int v1 = 0;
        switch (coroutine_state_1)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            case 2: goto case_1_2;
            default: goto end_1;
        }
        case_1_0:
        ;
        LoadEnemyGfxToVram();
        LoadRoomMusic();
        ClearEprojs();
        ClearAnimtiles();
        ClearPaletteFXObjects();
        ClearPLMs();
        CreatePlmsExecuteDoorAsmRoomSetup();
        LoadFXHeader();
        SpawnDoorClosingPLM();
        UpdateBeamTilesAndPalette();
        LoadColorsForSpritesBeamsAndEnemies();
        LoadEnemies();
        InitializeEnemies();
        ResetProjectileData();
        Samus_LoadSuitTargetPalette();
        ClearFxTilemap();
        if (fx_tilemap_ptr != 0)
            CopyToVramNow(addr_unk_605BE0, (uint)(0x8a0000 | fx_tilemap_ptr), 2112);
        bg_data_ptr = get_RoomDefRoomstate(roomdefroomstate_ptr)->bg_data_ptr;
        if ((bg_data_ptr & 0x8000) != 0)
            do
            {
                v1 = *(ushort*)RomPtr(0x8F, bg_data_ptr) >> 1;
                bg_data_ptr = v1 < kUpdateBackgroundCommands.Length ? kUpdateBackgroundCommands[v1]((ushort)(bg_data_ptr + 2)) : (ushort)0;
            }
            while (bg_data_ptr != 0);
        next_2:
        ;
        if ((door_transition_flag & 0x8000) != 0)
            goto end_2;
        case_1_1:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_1 = 1;
            return 1;
        }
        goto next_2;
        end_2:
        ;
        palette_buffer[196] = 15328;
        SpawnBG3ScrollHdmaObject();
        hdma_objects_enable_flag |= 0x8000;
        case_1_2:
        ;
        if (PlmHandler_Async() != 0)
        {
            coroutine_state_1 = 2;
            return 1;
        }
        if ((door_direction & 2) == 0)
            if ((door_direction & 3) != 0)
                samus_x_pos &= 0xFFF8;
            else
                samus_x_pos |= 7;
        door_transition_function = Low(Fn.DoorTransition_C_HandleAnimTiles);
        end_1:
        ;
        coroutine_state_1 = 0;
        return 0;
    }

    public static void ClearFxTilemap()  // 0x82E566
    {
        for (int i = 959; i >= 0; --i)
        {
            ram4000.xray_tilemaps[i] = 6222;
            ram4000.xray_tilemaps[i + 960] = 6222;
        }
        CopyToVramNow(0x5880, 0x7e4000, 0xf00);
    }

    public static void ClearBg2Tilemap()  // 0x82E583
    {
        for (int i = 1023; i >= 0; --i)
        {
            ram4000.xray_tilemaps[i] = 824;
            ram4000.xray_tilemaps[i + 1024] = 824;
        }
        CopyToVramNow(0x4800, 0x7e4000, 0x1000);
    }

    public static void ClearKraidBg2Tilemap()  // 0x82E5A0
    {
        for (int i = 1023; i >= 0; --i)
        {
            ram4000.xray_tilemaps[i] = 824;
            ram4000.xray_tilemaps[i + 1024] = 824;
        }
        CopyToVramNow(0x4000, 0x7e4000, 0x1000);
        CopyToVramNow(0x4800, 0x7e4000, 0x1000);
    }

    public static ushort UpdateBackgroundCommand_0_Finish(ushort y)  // 0x82E5D7
    {
        return 0;
    }

    public static ushort UpdateBackgroundCommand_E_DoorDependentTransferToVRAM(ushort j)  // 0x82E5D9
    {
        if (door_def_ptr == *(ushort*)RomPtr(0x8F, j))
            return UpdateBackgroundCommand_2_TransferToVram((ushort)(j + 2));
        else
            return (ushort)(j + 9);
    }

    public static ushort UpdateBackgroundCommand_2_TransferToVram(ushort j)  // 0x82E5EB
    {
        byte* v1 = RomPtr(0x8F, j);
        CopyToVramNow(Word(v1 + 3), Load24((LongPtr*)v1), Word(v1 + 5));
        return (ushort)(j + 7);
    }

    public static ushort UpdateBackgroundCommand_4_Decompression(ushort j)  // 0x82E616
    {
        byte* v1 = RomPtr(0x8F, j);
        DecompressToMem(Load24((LongPtr*)v1), g_ram + Word(v1 + 3));
        return (ushort)(j + 5);
    }

    public static ushort UpdateBackgroundCommand_6_ClearFxTilemap(ushort j)  // 0x82E637
    {
        ClearFxTilemap();
        return j;
    }

    public static ushort UpdateBackgroundCommand_8_TransferToVramAndSetBg3(ushort j)  // 0x82E63E
    {
        j = UpdateBackgroundCommand_2_TransferToVram(j);
        reg_BG34NBA = 2;
        return j;
    }

    public static ushort UpdateBackgroundCommand_A_ClearBg2Tilemap(ushort j)  // 0x82E64B
    {
        ClearBg2Tilemap();
        return j;
    }

    public static ushort UpdateBackgroundCommand_C_ClearKraidBg2Tilemap(ushort j)  // 0x82E652
    {
        ClearKraidBg2Tilemap();
        return j;
    }

    public static byte DoorTransition_C_HandleAnimTiles()  // 0x82E659
    {
        AnimtilesHandler();
        door_transition_function = Low(Fn.DoorTransition_WaitForMusicToClear);
        return 0;
    }

    public static byte DoorTransition_WaitForMusicToClear()  // 0x82E664
    {
        if (HasQueuedMusic() == 0)
        {
            door_transition_function = Low(Fn.DoorTransition_HandleTransition);
            LoadNewMusicTrackIfChanged();
        }
        return 0;
    }

    public static byte DoorTransition_HandleTransition()  // 0x82E6A2
    {
        if ((samus_x_pos & 0xF0) == 16)
            samus_x_pos = (ushort)((samus_x_pos | 0xF) + 8);
        else if ((samus_x_pos & 0xF0) == 224)
            samus_x_pos = (ushort)((samus_x_pos & 0xFFF0) - 8);
        if ((samus_y_pos & 0xF0) == 16)
            samus_y_pos = (ushort)((samus_y_pos | 0xF) + 8);
        for (int i = 510; i >= 0; i -= 2)
        {
            *(ushort*)&mother_brain_indirect_hdma[i] = 0;
            *(ushort*)(&hdma_window_1_left_pos[0].field_0 + i) = 0;
        }
        ushort v1 = room_loading_irq_handler;
        if (room_loading_irq_handler == 0)
            v1 = 4;
        irqhandler_next_handler = v1;
        PointlessFunctionStupidToo();
        if (elevator_flags != 0)
            if ((elevator_direction & 0x8000) == 0)
                CallSomeSamusCode(7);
            else
                CallSomeSamusCode(0);
        SetLiquidPhysicsType();
        door_transition_function = Low(Fn.DoorTransition_FadeInScreenAndFinish);
        *(ushort*)Ptr(ref reg_INIDISP) |= 0x1F;
        return 0;
    }

    public static byte DoorTransition_FadeInScreenAndFinish()  // 0x82E737
    {
        AnimtilesHandler();
        DetermineWhichEnemiesToProcess();
        EnemyMain();
        EprojRunAll();
        DrawSamusEnemiesAndProjectiles();
        EnsureSamusDrawnEachFrame();
        QueueEnemyBG2TilemapTransfers();
        if (AdvancePaletteFadeForAllPalettes_0xc() != 0)
        {
            debug_disable_sounds = 0;
            PlaySpinJumpSoundIfSpinJumping();
            door_transition_flag_elevator_zebetites = 0;
            door_transition_flag_enemies = 0;
            game_state = kGameState_8_MainGameplay;
        }
        return 0;
    }

    public static void LoadDestinationRoomThings()  // 0x82E76B
    {
        LoaadDesinationRoomCreBitset();
        LoadDoorHeader();
        LoadRoomHeader();
        LoadStateHeader();
        LoadCRETilesTilesetTilesAndPalette();
    }

    public static void LoadCRETilesTilesetTilesAndPalette()  // 0x82E783
    {
        elevator_flags = 0;
        WriteRegWord(VMAIN, 0x80);
        WriteRegWord(VMADDL, 0x2800);
        DecompressToVRAM(0xb98000, addr_unk_605000);
        WriteRegWord(VMADDL, 0);
        DecompressToVRAM(Load24(Ptr(ref tileset_tiles_pointer)), 0);
        DecompressToMem(Load24(Ptr(ref tileset_compr_palette_ptr)), &g_ram[0xc200]);
    }

    public static void LoadLevelDataAndOtherThings()  // 0x82E7D3
    {
        short rdf_scroll_ptr;
        ushort m;
        sbyte v10;
        sbyte v11;
        ushort n;
        for (int i = 25598; i >= 0; i -= 2)
            level_data[i >> 1] = 0x8000;
        DecompressToMem(Load24(Ptr(ref room_compr_level_data_ptr)), (byte*)Ptr(ref ram7F_start));
        ushort size = ram7F_start;
        Copy(custom_background, (byte*)level_data + size + (size >> 1), size);
        Copy(BTS, (byte*)level_data + size, size >> 1);
        if (area_index == 6)
            DecompressToMem(Load24(Ptr(ref tileset_tile_table_pointer)), g_ram + 0xa000);
        else
        {
            DecompressToMem(0xb9a09d, g_ram + 0xa000);
            DecompressToMem(Load24(Ptr(ref tileset_tile_table_pointer)), g_ram + 0xa800);
        }
        RoomDefRoomstate* RD = get_RoomDefRoomstate(roomdefroomstate_ptr);
        rdf_scroll_ptr = (short)RD->rdf_scroll_ptr;
        if (rdf_scroll_ptr >= 0)
        {
            ushort scrollval = RD->rdf_scroll_ptr;
            byte r20 = (byte)(room_height_in_scrolls - 1);
            byte v8 = 2;
            byte v9 = 0;
            v10 = 0;
            do
            {
                if (v10 == r20)
                    v8 = (byte)(scrollval + 1);
                v11 = 0;
                do
                {
                    scrolls[v9++] = v8;
                    ++v11;
                }
                while (v11 != (byte)room_width_in_scrolls);
                v10++;
            }
            while (v10 != (byte)room_height_in_scrolls);
        }
        else
            for (m = 0; m != 50; m += 2)
            {
                *(ushort*)&scrolls[m] = *(ushort*)RomPtr(0x8F, (ushort)rdf_scroll_ptr);
                rdf_scroll_ptr += 2;
            }
        if (RD->room_plm_header_ptr != 0)
            for (n = RD->room_plm_header_ptr; get_RoomPlmEntry(n)->plm_header_ptr_ != 0; n += 6)
                SpawnRoomPLM(n);
        RunDoorSetupCode();
        RunRoomSetupCode();
        if (elevator_flags != 0)
            elevator_status = 2;
    }

    public static void SpawnDoorClosingPLM()  // 0x82E8EB
    {
        if (CheckIfColoredDoorCapSpawned() == 0)
        {
            ushort* v0 = (ushort*)RomPtr(0x8F, (ushort)(2 * door_direction + addr_kDoorClosingPlmIds));
            if (*v0 != 0)
            {
                RoomPlmEntry* rp = (RoomPlmEntry*)(g_ram + 0x12);
                rp->plm_header_ptr_ = *v0;
                *(ushort*)&rp->x_block = *(ushort*)&get_DoorDef(door_def_ptr)->x_pos_plm;
                rp->plm_room_argument = 0;
                SpawnRoomPLM(0x12);
            }
        }
    }

    public static byte CheckIfColoredDoorCapSpawned()  // 0x82E91C
    {
        DoorDef* DD = get_DoorDef(door_def_ptr);
        ushort v2 = (ushort)(2 * (Mult8x8(DD->y_pos_plm, (byte)room_width_in_blocks) + DD->x_pos_plm));
        ushort v3 = 78;
        while (v2 != plm_block_indices[v3 >> 1])
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                return 0;
        }
        int v5 = v3 >> 1;
        if (plm_header_ptr[v5] == 0)
            return 0;
        short v6 = (short)plm_room_arguments[v5];
        if (v6 >= 0)
        {
            int idx = PrepareBitAccess((ushort)v6);
            if ((bitmask & opened_door_bit_array[idx]) != 0)
                return 0;
        }
        plm_instruction_timer[v5] = 1;
        ushort v8 = plm_header_ptr[v5];
        if (v8 == 0)
            return 0;
        plm_instr_list_ptrs[v5] = get_PlmHeader_Size6(v8)->instr_list_2_ptr;
        return 1;
    }

    public static void LoadLibraryBackground()
    {
        ushort bg_data_ptr;
        ClearFXTilemap();
        if (fx_tilemap_ptr != 0)
        {
            WriteRegWord(A1T1L, fx_tilemap_ptr);
            WriteRegWord(VMADDL, addr_unk_605BE0);
            WriteRegWord(DMAP1, 0x1801);
            WriteRegWord(A1B1, 0x8A);
            WriteRegWord(DAS1L, 0x840);
            WriteReg(VMAIN, 0x80);
            WriteReg(MDMAEN, 2);
        }
        bg_data_ptr = get_RoomDefRoomstate(roomdefroomstate_ptr)->bg_data_ptr;
        if ((bg_data_ptr & 0x8000) != 0)
            do
            {
                ushort v1 = *(ushort*)RomPtr(0x8F, bg_data_ptr);
                bg_data_ptr = v1 >> 1 < kLoadLibraryBackgroundFuncs.Length ? kLoadLibraryBackgroundFuncs[v1 >> 1]((ushort)(bg_data_ptr + 2)) : (ushort)0;
            }
            while (bg_data_ptr != 0);
    }

    public static ushort LoadLibraryBackgroundFunc_0_DONE(ushort j)  // 0x82E9E5
    {
        return 0;
    }

    public static ushort LoadLibraryBackgroundFunc_E_DoorDependentTransferToVram(ushort j)  // 0x82E9E7
    {
        if (door_def_ptr == get_LoadBg_E(j)->field_0)
            return LoadLibraryBackgroundFunc_2_TransferToVram((ushort)(j + 2));
        else
            return (ushort)(j + 9);
    }

    public static ushort LoadLibraryBackgroundFunc_2_TransferToVram(ushort j)  // 0x82E9F9
    {
        ushort* LoadBg_28 = (ushort*)RomPtr(0x8F, j);
        WriteRegWord(VMADDL, *(ushort*)((byte*)LoadBg_28 + 3));
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, *LoadBg_28);
        WriteRegWord(A1B1, LoadBg_28[1]);
        WriteRegWord(DAS1L, *(ushort*)((byte*)LoadBg_28 + 5));
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
        return (ushort)(j + 7);
    }

    public static ushort LoadLibraryBackgroundFunc_4_Decompress(ushort j)  // 0x82EA2D
    {
        byte* p = RomPtr(0x8F, j);
        DecompressToMem(Load24((LongPtr*)p), g_ram + Word(p + 3));
        return (ushort)(j + 5);
    }

    public static ushort LoadLibraryBackgroundFunc_6_ClearFxTilemap(ushort j)  // 0x82EA4E
    {
        ClearFXTilemap();
        return j;
    }

    public static ushort LoadLibraryBackgroundFunc_A_ClearBG2Tilemap(ushort j)  // 0x82EA56
    {
        ClearBG2Tilemap();
        return j;
    }

    public static ushort LoadLibraryBackgroundFunc_C_ClearKraidLayer2(ushort j)  // 0x82EA5E
    {
        ClearBG2Tilemap();
        return j;
    }

    public static ushort LoadLibraryBackgroundFunc_8_TransferToVramAndSetBg3(ushort j)  // 0x82EA66
    {
        j = LoadLibraryBackgroundFunc_2_TransferToVram(j);
        reg_BG34NBA = 2;
        return j;
    }

    public static void LoadLevelScrollAndCre()  // 0x82EA73
    {
        short rdf_scroll_ptr;
        ushort m;
        sbyte v10;
        sbyte v11;
        sbyte v12;
        for (int i = 6398; i >= 0; i -= 2)
        {
            level_data[i >> 1] = 0x8000;
            level_data[(i >> 1) + 3200] = 0x8000;
            level_data[(i >> 1) + 0x1900] = 0x8000;
            level_data[(i >> 1) + 0x2580] = 0x8000;
        }
        DecompressToMem(Load24(Ptr(ref room_compr_level_data_ptr)), (byte*)Ptr(ref ram7F_start));
        ushort size = ram7F_start;
        Copy(custom_background, (byte*)level_data + size + (size >> 1), size);
        Copy(BTS, (byte*)level_data + size, size >> 1);
        if (area_index == 6)
            DecompressToMem(Load24(Ptr(ref tileset_tile_table_pointer)), g_ram + 0xa000);
        else
        {
            if ((cre_bitset & 2) != 0)
                DecompressToMem(0xb9a09d, g_ram + 0xa000);
            DecompressToMem(Load24(Ptr(ref tileset_tile_table_pointer)), g_ram + 0xa800);
        }
        RoomDefRoomstate* RD = get_RoomDefRoomstate(roomdefroomstate_ptr);
        rdf_scroll_ptr = (short)RD->rdf_scroll_ptr;
        if (rdf_scroll_ptr >= 0)
        {
            ushort r18 = RD->rdf_scroll_ptr;
            byte r20 = (byte)(room_height_in_scrolls - 1);
            byte v8 = 2;
            byte v9 = 0;
            v10 = 0;
            do
            {
                if (v10 == r20)
                    v8 = (byte)(r18 + 1);
                v12 = v10;
                v11 = 0;
                do
                {
                    scrolls[v9++] = v8;
                    ++v11;
                }
                while (v11 != (byte)room_width_in_scrolls);
                v10 = (sbyte)(v12 + 1);
            }
            while (v12 + 1 != (byte)room_height_in_scrolls);
        }
        else
            for (m = 0; m != 50; m += 2)
            {
                *(ushort*)&scrolls[m] = *(ushort*)RomPtr(0x8F, (ushort)rdf_scroll_ptr);
                rdf_scroll_ptr += 2;
            }
    }

    public static void CreatePlmsExecuteDoorAsmRoomSetup()  // 0x82EB6C
    {
        RoomDefRoomstate* RoomDefRoomstate;
        RoomDefRoomstate = get_RoomDefRoomstate(roomdefroomstate_ptr);
        if (RoomDefRoomstate->room_plm_header_ptr != 0)
            for (int i = RoomDefRoomstate->room_plm_header_ptr; get_RoomPlmEntry((ushort)i)->plm_header_ptr_ != 0; i += 6)
                SpawnRoomPLM((ushort)i);
        RunDoorSetupCode();
        RunRoomSetupCode();
        if (elevator_flags != 0)
            elevator_status = 2;
    }
}
