// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> kFileSelectMap_AreaIndexes = Table<ushort>([0, 3, 5, 1, 4, 2], at: 0x81AAA0);
    private static readonly delegate*<void>[] kGameOverMenuFuncs =
    [
        &GameOverMenu_0_FadeOutConfigGfx, &GameOverMenu_1_Init, &GameOverMenu_2_PlayMusic, &GameOverMenu_3_FadeIn,
        &GameOverMenu_4_Main, &GameOverMenu_5_FadeOutToGameMap, &GameOverMenu_6_LoadGameMapView,
        &GameOverMenu_7_FadeOutToSoftReset,
    ];
    private static readonly delegate*<void>[] kFileSelectMapFuncs =
    [
        &FileSelectMap_0, &FileSelectMap_1, &FileSelectMap_2_LoadAreaSelectForegroundTilemap,
        &FileSelectMap_3_LoadAreaSelectBackgroundTilemap, &FileSelectMap_4_SetupExpandingSquareTransition,
        &FileSelectMap_5_ExpandingSquare, &FileSelectMap_6_AreaSelectMap,
        &FileSelectMap_7_PrepExpandSquareTransToRoomMap, &FileSelectMap_8_ExpandSquareTransToRoomSelectMap,
        &FileSelectMap_9_InitRoomSelectMap, &FileSelectMap_10_RoomSelectMap, &FileSelectMap_11, &FileSelectMap_11,
        &FileSelectMap_13, &FileSelectMap_14, &FileSelectMap_15_ClearTileMap, &FileSelectMap_16_LoadPalettes,
        &FileSelectMap_2_LoadAreaSelectForegroundTilemap, &FileSelectMap_18,
        &FileSelectMap_4_SetupExpandingSquareTransition, &FileSelectMap_20_SetupExpandingSquare,
        &FileSelectMap_21_MoveExpandingSquare, &FileSelectMap_22,
    ];
    private static readonly ConstTable<ushort> kActiveAreaMapForegroundColors = Table<ushort>([
        0, 0xa, 0x10, 0x16, 0x24, 0x2a,
    ], at: 0x81A4CE);
    private static readonly ConstTable<ushort> kInactiveAreaMapForegroundColors = Table<ushort>([
        0x30, 0x3a, 0x40, 0x46, 0x54, 0x5a,
    ], at: 0x81A4DA);
    private static readonly byte kExpandingSquareTransitionSpeed = 4;
    private static readonly ConstTable<ushort> kAreaSelectMapLabelPositions = Table<ushort>([
        0x5b, 0x32, 0x2a, 0x7f, 0x5e, 0xb5, 0xce, 0x50, 0xce, 0x9f, 0x87, 0x8b,
    ], at: 0x81AA1C);
    private static readonly ConstTable<ushort> kRoomSelectMapExpandingSquareTimers = Table<ushort>([
        0x33, 0x35, 0x2d, 0x33, 0x33, 0x22,
    ], at: 0x81AA94);
    private static ushort* g_off_93A1A1 => (ushort*)RomPtr(0x93A1A1);
    private static ushort* g_word_82C749 => (ushort*)RomPtr(0x82C749);
    private static ushort* kAreaMapForegroundColors => (ushort*)RomPtr(0x81A40E);
    private static ushort* kAreaMapForegroundSetDefs => (ushort*)RomPtr(0x81A4E6);
    private static ushort* kBg2RoomSelectMapTilemap => (ushort*)RomPtr(0xB6E000);
    private static ref MapScrollArrowData kDownMapScrollArrowData => ref *(MapScrollArrowData*)RomPtr(0x81AF50);
    private static ExpandingSquareVels* kExpandingSquareVels => (ExpandingSquareVels*)RomPtr(0x81AA34);
    private static ushort* kFileSelectExpandingSquareTilemap => (ushort*)RomPtr(0x81B14B);
    private static MapIconDataPointers* kMapIconDataPointers => (MapIconDataPointers*)RomPtr(0x82C7CB);
    private static ushort* kMenuPalettes => (ushort*)RomPtr(0x8EE400);
    private static ushort* kSamusSpritemapTable => (ushort*)RomPtr(0x92808D);

    public static void SoftReset()
    {
        game_state = 0xffff;
    }

    public static void DrawSamusSpritemap(ushort a, ushort x_pos, ushort y_pos)  // 0x8189AE
    {
        if (kSamusSpritemapTable[a] == 0)
            return;
        byte* pp = RomPtr(0x92, kSamusSpritemapTable[a]);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            ushort x = (ushort)(x_pos + Word(pp));
            OamEnt* v9 = gOamEnt(idx);
            v9->xcoord = (byte)x;
            View.Sprite(v9, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            v9->ycoord = (byte)(y_pos + pp[2]);
            *(ushort*)&v9->charnum = Word(pp + 3);
            pp += 5;
            idx = idx + 4 & 0x1FF;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawBeamGrappleSpritemap(ushort a, ushort x_r20, ushort y_r18)  // 0x818A37
    {
        DrawGrappleOrProjectileSpritemap(RomPtr(0x93, g_off_93A1A1[a]), x_r20, y_r18);
    }

    public static void DrawProjectileSpritemap(ushort k, ushort x_r20, ushort y_r18)  // 0x818A4B
    {
        DrawGrappleOrProjectileSpritemap(RomPtr(0x93, projectile_spritemap_pointers[k >> 1]), x_r20, y_r18);
    }

    public static void DrawGrappleOrProjectileSpritemap(byte* pp, ushort x_r20, ushort y_r18)  // 0x818A5F
    {
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            ushort x = (ushort)(x_r20 + Word(pp));
            OamEnt* v4 = gOamEnt(idx);
            v4->xcoord = (byte)x;
            View.Sprite(v4, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            v4->ycoord = (byte)(y_r18 + pp[2]);
            *(ushort*)&v4->charnum = Word(pp + 3);
            pp += 5;
            idx = idx + 4 & 0x1FF;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawSpritemapWithBaseTile(byte db, ushort j, ushort r20_x, ushort r18_y, ushort r3, ushort r0)  // 0x818AB8
    {
        if (j == 0)
            return;
        byte* pp = RomPtrWithBank(db, j);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            OamEnt* oam = gOamEnt(idx);
            ushort x = (ushort)(r20_x + Word(pp + 0));
            oam->xcoord = (byte)x;
            View.Sprite(oam, x, Word(pp + 0));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            oam->ycoord = (byte)(r18_y + pp[2]);
            *(ushort*)&oam->charnum = (ushort)(r3 | r0 + Word(pp + 3));
            pp += 5;
            idx = idx + 4 & 0x1FF;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawSpritemapWithBaseTile2(byte db, ushort j, ushort r20_x, ushort r18_y, ushort r3, ushort r0)  // 0x818B22
    {
        byte* pp = RomPtrWithBank(db, j);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            OamEnt* oam = gOamEnt(idx);
            ushort x = (ushort)(r20_x + Word(pp));
            oam->xcoord = (byte)x;
            View.Sprite(oam, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            int y = pp[2] + (byte)r18_y;
            oam->ycoord = (byte)(((y & 0x100) == 0 ? 1 : 0) == (!Sign8(pp[2]) ? 1 : 0) ? y : 0xf0);
            *(ushort*)&oam->charnum = (ushort)(r3 | r0 + Word(pp + 3));
            pp += 5;
            idx = idx + 4 & 0x1FF;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawSpritemapWithBaseTileOffscreen(byte db, ushort j, ushort r20_x, ushort r18_y, ushort r3, ushort r0)  // 0x818B96
    {
        byte* pp = RomPtrWithBank(db, j);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            OamEnt* oam = gOamEnt(idx);
            int x = r20_x + Word(pp);
            oam->xcoord = (byte)x;
            View.Sprite(oam, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            int y = pp[2] + (byte)r18_y;
            oam->ycoord = (byte)(((y & 0x100) == 0 ? 1 : 0) != (!Sign8(pp[2]) ? 1 : 0) ? y : 0xf0);
            *(ushort*)&oam->charnum = (ushort)(r3 | r0 + Word(pp + 3));
            pp += 5;
            idx = idx + 4 & 0x1FF;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawEprojSpritemapWithBaseTile(byte db, ushort j, ushort x_r20, ushort y_r18, ushort chr_r26, ushort chr_r28)  // 0x818C0A
    {
        byte* pp = RomPtrWithBank(db, j);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            OamEnt* oam = gOamEnt(idx);
            ushort x = (ushort)(x_r20 + Word(pp));
            oam->xcoord = (byte)x;
            View.Sprite(oam, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            int y = pp[2] + (byte)y_r18;
            oam->ycoord = (byte)(((y & 0x100) == 0 ? 1 : 0) == (!Sign8(pp[2]) ? 1 : 0) ? y : 0xf0);
            *(ushort*)&oam->charnum = (ushort)(chr_r28 | chr_r26 + Word(pp + 3));
            idx = idx + 4 & 0x1FF;
            pp += 5;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void DrawEprojSpritemapWithBaseTileOffscreen(byte db, ushort j, ushort x_r20, ushort y_r18, ushort chr_r26, ushort chr_r28)  // 0x818C7F
    {
        byte* pp = RomPtrWithBank(db, j);
        int idx = oam_next_ptr;
        int n = Word(pp);
        pp += 2;
        for (; n != 0; n--)
        {
            OamEnt* oam = gOamEnt(idx);
            ushort x = (ushort)(x_r20 + Word(pp));
            oam->xcoord = (byte)x;
            View.Sprite(oam, x, Word(pp));
            oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)pp < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
            int y = pp[2] + (byte)y_r18;
            oam->ycoord = (byte)(((y & 0x100) == 0 ? 1 : 0) != (!Sign8(pp[2]) ? 1 : 0) ? y : 0xf0);
            *(ushort*)&oam->charnum = (ushort)(chr_r28 | chr_r26 + Word(pp + 3));
            idx = idx + 4 & 0x1FF;
            pp += 5;
        }
        oam_next_ptr = (ushort)idx;
    }

    public static void GameOverMenu_0_FadeOutConfigGfx()  // 0x818D0F
    {
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
        {
            ScreenOff();
            QueueSfx3_Max6(1);
            DisableHdmaObjects();
            WaitUntilEndOfVblankAndClearHdma();
            ushort v0 = 0;
            do
            {
                ram3000.pause_menu_map_tilemap[v0 + 384] = palette_buffer[v0];
                ++v0;
            }
            while ((short)(v0 * 2 - 512) < 0);
            ushort v1 = 0;
            do
            {
                ram3000.pause_menu_map_tilemap[v1 + 640] = *(ushort*)(Ptr(ref reg_INIDISP) + v1 * 2);
                ++v1;
            }
            while ((short)(v1 * 2 - 54) < 0);
            MapVramForMenu();
            LoadInitialMenuTiles();
            reg_BG1HOFS = 0;
            reg_BG2HOFS = 0;
            reg_BG3HOFS = 0;
            reg_BG1VOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG3VOFS = 0;
            LoadMenuPalettes();
            ++menu_index;
        }
    }

    public static void LoadMenuPalettes()  // 0x818E60
    {
        ushort v0 = 0;
        do
        {
            int v1 = v0 >> 1;
            palette_buffer[v1] = kMenuPalettes[v1];
            palette_buffer[v1 + 1] = kMenuPalettes[v1 + 1];
            v0 += 4;
        }
        while ((short)(v0 - 512) < 0);
    }

    public static void GameOverMenu()
    {
        kGameOverMenuFuncs[Within(menu_index, kGameOverMenuFuncs.Length)]();
    }

    public static void GameOverMenu_3_FadeIn()  // 0x8190CD
    {
        HandleGameOverBabyMetroid();
        DrawMenuSelectionMissile();
        HandleFadeIn();
        if ((reg_INIDISP & 0xF) == 15)
            ++menu_index;
    }

    public static void GameOverMenu_5_FadeOutToGameMap()  // 0x8190E7
    {
        HandleGameOverBabyMetroid();
        DrawMenuSelectionMissile();
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
            ++menu_index;
    }

    public static void GameOverMenu_7_FadeOutToSoftReset()  // 0x8190FE
    {
        DrawMenuSelectionMissile();
        HandleGameOverBabyMetroid();
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
            SoftReset();
    }

    public static void GameOverMenu_6_LoadGameMapView()  // 0x819116
    {
        DisableHdmaObjects();
        WaitUntilEndOfVblankAndClearHdma();
        game_state = kGameState_5_FileSelectMap;
        menu_index = 0;
    }

    public static void GameOverMenu_4_Main()  // 0x81912B
    {
        HandleGameOverBabyMetroid();
        DrawMenuSelectionMissile();
        if ((joypad1_newkeys & kButton_Select) != 0 || (joypad1_newkeys & kButton_Up) != 0 || (joypad1_newkeys & kButton_Down) != 0)
        {
            QueueSfx1_Max6(0x37);
            file_select_map_area_index ^= 1;
        }
        else if ((joypad1_newkeys & kButton_A) != 0)
        {
            enemy_data[0].instruction_timer = 180;
            if (file_select_map_area_index != 0)
                menu_index = 7;
            else
            {
                if (loading_game_state == kGameState_31_SetUpNewGame)
                    game_state = loading_game_state;
                else
                    ++menu_index;
                LoadFromSram(selected_save_slot);
            }
            return;
        }
        ushort v0 = 160;
        if (file_select_map_area_index != 0)
            v0 = 192;
        eproj_id[5] = 40;
        eproj_id[10] = v0;
    }

    private static readonly SpawnHdmaObject_Args* unk_819254 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x32, addr = 0x927d }], 1);
    private static readonly SpawnHdmaObject_Args* unk_81925C = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x31, addr = 0x928d }], 1);
    public static void GameOverMenu_1_Init()  // 0x8191A4
    {
        reg_TM = 17;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        QueueMusic_Delayed8(0);
        QueueMusic_Delayed8(0xFF03);
        eproj_enable_flag = 1;
        eproj_id[0] = 0;
        int v0 = 0;
        do
        {
            ((ushort*)ram3000.menu.menu_tilemap)[v0] = 15;
            ++v0;
        }
        while ((short)(v0 * 2 - 2048) < 0);
        int v1 = vram_write_queue_tail;
        VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 2048;
        v2->src.addr = Addr16(ram3000.menu.menu_tilemap);
        *(ushort*)&v2->src.bank = 126;
        v2->vram_dst = (ushort)((reg_BG1SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v1 + 7);
        enemy_data[0].palette_index = 0;
        LoadMenuTilemap(0x156, addr_kMenuTilemap_GameOver);
        LoadMenuTilemap(0x38A, addr_kMenuTilemap_FindMetroidLarva);
        LoadMenuTilemap(0x414, addr_kMenuTilemap_TryAgain);
        LoadMenuTilemap(0x4CE, addr_kMenuTilemap_YesReturnToGame);
        LoadMenuTilemap(0x5CE, addr_kMenuTilemap_NoGoToTitle);
        enemy_data[0].current_instruction = 0;
        enemy_data[0].instruction_timer = 0;
        HandleGameOverBabyMetroid();
        *(ushort*)Ptr(ref reg_CGWSEL) = (ushort)(gameplay_CGWSEL << 8);
        DisableHdmaObjects();
        WaitUntilEndOfVblankAndClearHdma();
        EnableHdmaObjects();
        SpawnHdmaObject(0x81, unk_819254);
        SpawnHdmaObject(0x81, unk_81925C);
        ScreenOn();
        ++menu_index;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        file_select_map_area_index = 0;
        eproj_id[5] = 40;
        eproj_id[10] = 160;
    }

    public static void GameOverMenu_2_PlayMusic()  // 0x8193E8
    {
        if (HasQueuedMusic() == 0)
        {
            ++menu_index;
            QueueMusic_Delayed8(4);
        }
    }

    public static void FileSelectMap()
    {
        kFileSelectMapFuncs[Within(menu_index, kFileSelectMapFuncs.Length)]();
    }

    public static void FileSelectMap_22()  // 0x819E7B
    {
        DrawAreaSelectMapLabels();
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
        {
            game_state = kGameState_2_GameOptionsMenu;
            menu_index = 0;
        }
    }

    public static void FileSelectMap_0()  // 0x81A32A
    {
        VramWriteEntry* v1;
        ClearMenuTilemap();
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 2048;
        v1->src.addr = Addr16(ram3000.menu.menu_tilemap);
        *(ushort*)&v1->src.bank = 126;
        v1->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v0 + 7);
        palette_change_num = 0;
        LoadFileSelectPalettes();
        ushort v2 = 0;
        do
        {
            target_palettes[v2 >> 1] = palette_buffer[v2 >> 1];
            v2 += 2;
        }
        while ((short)(v2 - 64) < 0);
        target_palettes[14] = 0;
        target_palettes[30] = 0;
        ++menu_index;
    }

    public static void FileSelectMap_1()  // 0x81A37C
    {
        short v1;
        short v2;
        if (AdvanceGradualColorChangeOfPalette(0, 0x40) != 0)
        {
            reg_BG1VOFS = 0;
            reg_BG1HOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG2HOFS = 0;
            ushort v0 = 0;
            while (area_index != kFileSelectMap_AreaIndexes[v0 >> 1])
            {
                v0 += 2;
                if ((short)(v0 - 12) >= 0)
                {
                    v0 = 0;
                    break;
                }
            }
            file_select_map_area_index = (ushort)(v0 >> 1);
            v1 = 0;
            do
            {
                v2 = v1;
                if (v1 == area_index)
                    LoadActiveAreaMapForegroundColors((ushort)v1);
                else
                    LoadInactiveAreaMapForegroundColors((ushort)v1);
                ++v1;
            }
            while ((short)(v2 - 5) < 0);
            ++menu_index;
            g_word_7E0787 = 0;
            reg_TM = 2;
        }
    }

    public static void LoadActiveAreaMapForegroundColors(ushort v0)
    {
        LoadAreaMapForegroundColors(kActiveAreaMapForegroundColors[v0]);
    }

    public static void LoadInactiveAreaMapForegroundColors(ushort v0)  // 0x81A3DC
    {
        LoadAreaMapForegroundColors(kInactiveAreaMapForegroundColors[v0]);
    }

    public static void LoadAreaMapForegroundColors(ushort j)  // 0x81A3E3
    {
        while (true)
        {
            int v1 = j >> 1;
            if (kAreaMapForegroundSetDefs[v1] == 0xFFFF)
                break;
            ushort v4 = j;
            ushort v2 = kAreaMapForegroundSetDefs[v1 + 1];
            ushort v3 = kAreaMapForegroundSetDefs[v1];
            int n = 5;
            do
            {
                palette_buffer[v2 >> 1] = kAreaMapForegroundColors[v3 >> 1];
                v2 += 2;
                v3 += 2;
            }
            while (--n != 0);
            j = (ushort)(v4 + 4);
        }
    }

    public static void FileSelectMap_2_LoadAreaSelectForegroundTilemap()  // 0x81A546
    {
        VramWriteEntry* v1;
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 2048;
        v1->src.addr = addr_kAreaSelectForegroundTilemap;
        *(ushort*)&v1->src.bank = 129;
        v1->vram_dst = (ushort)((reg_BG1SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v0 + 7);
        *(ushort*)Ptr(ref reg_INIDISP) = (ushort)(reg_OBSEL << 8 | 0xF);
        ++menu_index;
    }

    public static void FileSelectMap_18()  // 0x81A578
    {
        ++menu_index;
        LoadAreaSelectBackgroundTilemap(area_index);
    }

    public static void FileSelectMap_3_LoadAreaSelectBackgroundTilemap()  // 0x81A582
    {
        ++menu_index;
        LoadAreaSelectBackgroundTilemap(area_index);
    }

    public static void LoadAreaSelectBackgroundTilemap(ushort j)  // 0x81A58A
    {
        ushort v1 = vram_write_queue_tail;
        VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 2048;
        v2->src.addr = (ushort)(2048 * j + addr_kAreaSelectBackgroundTilemaps);
        v2->src.bank = 0x81;
        v2->vram_dst = (ushort)((reg_BG3SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v1 + 7);
    }

    public static void FileSelectMap_4_SetupExpandingSquareTransition()  // 0x81A5B3
    {
        reg_TS = 4;
        WriteReg(TS, 4);
        reg_TSW = 4;
        WriteReg(TSW, 4);
        reg_CGWSEL = 2;
        WriteReg(CGWSEL, 2);
        reg_CGADSUB = 37;
        WriteReg(CGADSUB, 0x25);
        reg_COLDATA[2] = 0x80;
        reg_COLDATA[1] = 64;
        reg_COLDATA[0] = 32;
        SetupInitialExpandingSquareHDMA();
        reg_HDMAEN = 12;
        WriteReg(HDMAEN, 0xC);
        ConfigureWindow1ForExpandingSquare();
        hdma_objects_enable_flag = 0;
        Lo(ref menu_index) = (byte)(menu_index + 1);
    }

    public static void ConfigureWindow1ForExpandingSquare()  // 0x81A5F6
    {
        reg_TM = 19;
        WriteReg(TM, 0x13);
        reg_TMW = 19;
        WriteReg(TMW, 0x13);
        reg_W12SEL = 35;
        WriteReg(W12SEL, 0x23);
        reg_W34SEL = 3;
        WriteReg(W34SEL, 3);
        reg_WOBJSEL = 35;
        WriteReg(WOBJSEL, 0x23);
    }

    public static void SetupInitialExpandingSquareHDMA()  // 0x81A61C
    {
        expand_sq_topbottom_margin_right_pos = 0;
        expand_sq_topbottom_margin_left_pos = 0xffff;
        Lo(ref expand_sq_left_pos) = 127;
        Lo(ref expand_sq_right_pos) = 129;
        hdma_window_1_left_pos[0].field_0 = 111;
        hdma_window_1_left_pos[0].field_1 = 34;
        hdma_window_1_left_pos[0].field_2 = 158;
        hdma_window_1_left_pos[1].field_0 = 1;
        hdma_window_1_left_pos[1].field_1 = 50;
        hdma_window_1_left_pos[1].field_2 = 158;
        hdma_window_1_left_pos[2].field_0 = 1;
        hdma_window_1_left_pos[2].field_1 = 50;
        hdma_window_1_left_pos[2].field_2 = 158;
        hdma_window_1_left_pos[3].field_0 = 111;
        hdma_window_1_left_pos[3].field_1 = 32;
        hdma_window_1_left_pos[3].field_2 = 158;
        WriteReg(DMAP2, 0x40);
        WriteReg(BBAD2, 0x26);
        WriteReg(A1T2L, 0);
        WriteReg(A1T2H, 0x9E);
        WriteReg(A1B2, 0x7E);
        WriteReg(DAS20, 0x7E);
        WriteReg(DAS2L, 0);
        WriteReg(DAS2H, 0);
        WriteReg(A2A2L, 0);
        WriteReg(A2A2H, 0);
        WriteReg(NTRL2, 0);
        hdma_window_1_right_pos[0].field_0 = 111;
        hdma_window_1_right_pos[0].field_1 = 32;
        hdma_window_1_right_pos[0].field_2 = 158;
        hdma_window_1_right_pos[1].field_0 = 1;
        hdma_window_1_right_pos[1].field_1 = 54;
        hdma_window_1_right_pos[1].field_2 = 158;
        hdma_window_1_right_pos[2].field_0 = 1;
        hdma_window_1_right_pos[2].field_1 = 54;
        hdma_window_1_right_pos[2].field_2 = 158;
        hdma_window_1_right_pos[3].field_0 = 111;
        hdma_window_1_right_pos[3].field_1 = 32;
        hdma_window_1_right_pos[3].field_2 = 158;
        WriteReg(DMAP3, 0x40);
        WriteReg(BBAD3, 0x27);
        WriteReg(A1T3L, 0x10);
        WriteReg(A1T3H, 0x9E);
        WriteReg(A1B3, 0x7E);
        WriteReg(DAS30, 0x7E);
        WriteReg(DAS3L, 0);
        WriteReg(DAS3H, 0);
        WriteReg(A2A3L, 0);
        WriteReg(A2A3H, 0);
        WriteReg(NTRL3, 0);
    }

    public static void FileSelectMap_5_ExpandingSquare()  // 0x81A725
    {
        VramWriteEntry* v5;
        DrawAreaSelectMapLabels();
        byte v0 = (byte)(hdma_window_1_left_pos[0].field_0 - kExpandingSquareTransitionSpeed);
        if ((sbyte)(hdma_window_1_left_pos[0].field_0 - kExpandingSquareTransitionSpeed) < 0)
        {
            Lo(ref menu_index) = (byte)(menu_index + 1);
            reg_TM &= 253;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_BG2VOFS = 24;
            pausemenu_palette_animation_timer = 1;
            ushort v1 = 0;
            do
            {
                ram4000.xray_tilemaps[v1] = kBg2RoomSelectMapTilemap[v1];
                ++v1;
            }
            while ((short)(v1 * 2 - 1600) < 0);
            do
                ram4000.xray_tilemaps[v1++] = Code(0x81A7AE, 10241);
            while ((short)(v1 * 2 - 2048) < 0);
            DrawRoomSelectMapAreaLabel(ram4000.bg2_room_select_map_tilemap + 170);
            ushort v2 = 320;
            ushort v3 = 959;
            do
            {
                ram4000.xray_tilemaps[v3--] = kFileSelectExpandingSquareTilemap[v2 >> 1];
                v2 -= 2;
            }
            while (v2 != 0);
            ushort v4 = vram_write_queue_tail;
            v5 = gVramWriteEntry(vram_write_queue_tail);
            v5->size = 2048;
            v5->src.addr = Addr16(Ptr(ref ram4000));
            v5->src.bank = 126;
            v5->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
            vram_write_queue_tail = (ushort)(v4 + 7);
        }
        else
        {
            hdma_window_1_left_pos[0].field_0 -= kExpandingSquareTransitionSpeed;
            hdma_window_1_left_pos[3].field_0 = v0;
            hdma_window_1_right_pos[0].field_0 = v0;
            hdma_window_1_right_pos[3].field_0 = v0;
            hdma_window_1_left_pos[1].field_0 += kExpandingSquareTransitionSpeed;
            hdma_window_1_left_pos[2].field_0 = hdma_window_1_left_pos[1].field_0;
            hdma_window_1_right_pos[1].field_0 = hdma_window_1_left_pos[1].field_0;
            hdma_window_1_right_pos[2].field_0 = hdma_window_1_left_pos[1].field_0;
            Lo(ref expand_sq_left_pos) = (byte)(expand_sq_left_pos - kExpandingSquareTransitionSpeed);
            Lo(ref expand_sq_right_pos) = (byte)(kExpandingSquareTransitionSpeed + expand_sq_right_pos);
        }
    }

    public static void FileSelectMap_6_AreaSelectMap()  // 0x81A800
    {
        short v0 = 0;
        ushort R28_2 = 0;
        int n = 0;
        ushort R28 = 0;
        v0 = (short)joypad1_newkeys;
        if ((joypad1_newkeys & (kButton_Up | kButton_Left)) == 0)
            goto end_1;
        v0 = (short)enable_debug;
        if (enable_debug != 0)
        {
            R28_2 = DecAndWraparoundTo5(file_select_map_area_index);
            if (CheckIfFileSelectMapAreaCanBeSelected(R28_2) != 0 || After(R28_2 = DecAndWraparoundTo5(R28_2), CheckIfFileSelectMapAreaCanBeSelected(R28_2)) != 0 || After(R28_2 = DecAndWraparoundTo5(R28_2), CheckIfFileSelectMapAreaCanBeSelected(R28_2)) != 0)
            {
                QueueSfx1_Max6(0x37);
                SwitchActiveFileSelectMapArea(R28_2);
                DrawAreaSelectMapLabels();
                return;
            }
            goto LABEL_18;
        }
        LABEL_6:
        if (v0 < 0)
        {
            menu_index = 22;
            DrawAreaSelectMapLabels();
            return;
        }
        if ((v0 & (kButton_Start | kButton_A)) != 0)
        {
            QueueSfx1_Max6(0x38);
            SelectFileSelectMapArea();
            return;
        }
        LABEL_18:
        DrawAreaSelectMapLabels();
        return;
        end_1:
        ;
        if ((joypad1_newkeys & (kButton_Select | kButton_Down | kButton_Right)) == 0)
            goto LABEL_6;
        v0 = (short)enable_debug;
        if (enable_debug == 0)
            goto LABEL_6;
        n = 6;
        R28 = file_select_map_area_index;
        while (true)
        {
            R28 = WraparoundFrom6to0(R28);
            if (CheckIfFileSelectMapAreaCanBeSelected(R28) != 0)
                break;
            if (--n == 0)
                goto LABEL_18;
        }
        SwitchActiveFileSelectMapArea(R28);
        QueueSfx1_Max6(0x37);
        DrawAreaSelectMapLabels();
    }

    public static ushort DecAndWraparoundTo5(ushort a)  // 0x81A898
    {
        ushort result = (ushort)(a - 1);
        if ((result & 0x8000) != 0)
            return 5;
        return result;
    }

    public static ushort WraparoundFrom6to0(ushort a)  // 0x81A89F
    {
        ushort result = (ushort)(a + 1);
        if (!Sign16(result - 6))
            return 0;
        return result;
    }

    public static void SelectFileSelectMapArea()  // 0x81A8A9
    {
        sbyte v2;
        short v3;
        short v4;
        ++menu_index;
        if (enable_debug == 0)
        {
            area_index = sram_area_index;
            load_station_index = sram_save_station_index;
            DrawAreaSelectMapLabels();
            return;
        }
        area_index = kFileSelectMap_AreaIndexes[file_select_map_area_index];
        ushort q = *(ushort*)&used_save_stations_and_elevators[2 * area_index];
        ushort v0 = 0;
        ushort* r0 = (ushort*)RomPtr(0x82, Word(RomPtr(0x82, (ushort)(addr_kMapIconDataPointers + 64 + 2 * area_index))));
        ushort r20 = 16;
        while (true)
        {
            v2 = (sbyte)(q & 1);
            q >>= 1;
            if (v2 == 0)
                goto LABEL_10;
            v3 = (short)r0[2 * v0];
            if (v3 == -2)
                goto LABEL_10;
            if (v3 != -1)
                break;
            v0 = 0xffff;
        LABEL_10:
            ++v0;
            if (--r20 == 0)
                while (true)
                {
                    v4 = (short)r0[2 * v0];
                    if (v4 != -2)
                    {
                        if (v4 != -1)
                            goto LABEL_16;
                        v0 = 0xffff;
                    }
                    ++v0;
                    if (--r20 == 0)
                        Unreachable();
                }
        }
        LABEL_16:
        load_station_index = v0;
        DrawAreaSelectMapLabels();
    }

    public static ushort CheckIfFileSelectMapAreaCanBeSelected(ushort a)  // 0x81A931
    {
        int v1 = 2 * kFileSelectMap_AreaIndexes[a];
        if (*(ushort*)&used_save_stations_and_elevators[v1] != 0)
            return (ushort)(true ? 1 : 0);
        ushort t = (ushort)(*(ushort*)((byte*)&kMapIconDataPointers[4].crateria + v1) + 64);
        return (ushort)(t != 0xffff ? 1 : 0);
    }

    public static void SwitchActiveFileSelectMapArea(ushort R28)  // 0x81A958
    {
        LoadInactiveAreaMapForegroundColors(kFileSelectMap_AreaIndexes[file_select_map_area_index]);
        file_select_map_area_index = R28;
        LoadActiveAreaMapForegroundColors(kFileSelectMap_AreaIndexes[R28]);
        LoadAreaSelectBackgroundTilemap(kFileSelectMap_AreaIndexes[file_select_map_area_index]);
    }

    public static void DrawAreaSelectMapLabels()
    {
        ushort r3 = 0;
        int i = 0;
        ushort v1 = 0;
        ushort r36 = 0;
        ushort* v2 = null;
        int R30 = 0;
        int v4 = 0;
        int j = 0;
        r3 = 0;
        DrawMenuSpritemap(g_word_82C749[0], 0x80, 0x10, r3);
        for (i = 0; i < 6; i++)
        {
            r3 = (ushort)(i == file_select_map_area_index ? 0 : 512);
            v1 = (ushort)(2 * kFileSelectMap_AreaIndexes[i]);
            r36 = *(ushort*)&used_save_stations_and_elevators[v1];
            v2 = (ushort*)RomPtr(0x82, *(ushort*)((byte*)&kMapIconDataPointers[4].crateria + v1));
            R30 = 16;
            while (*v2 != 0xffff)
            {
                v4 = r36 & 1;
                r36 >>= 1;
                if (v4 != 0 && *v2 != 0xfffe)
                    goto LABEL_11;
                v2 += 2;
                if (--R30 != 0)
                    goto end_2;
                if (!(enable_debug != 0 && *v2 != 0xFFFF))
                    goto end_1;
            LABEL_11:
                ;
                j = 4 * kFileSelectMap_AreaIndexes[i] >> 1;
                DrawMenuSpritemap((ushort)(g_word_82C749[0] + kFileSelectMap_AreaIndexes[i] + 1), kAreaSelectMapLabelPositions[j], kAreaSelectMapLabelPositions[j + 1], r3);
                break;
            end_1:
                ;
                break;
            end_2:
                ;
            }
        }
    }

    public static void FileSelectMap_7_PrepExpandSquareTransToRoomMap()  // 0x81AAAC
    {
        DrawAreaSelectMapLabels();
        SetupInitialExpandingSquareHDMA();
        reg_TM = 19;
        reg_TMW = 19;
        reg_W12SEL = 50;
        WriteReg(W12SEL, 0x32);
        reg_W34SEL = 2;
        WriteReg(W34SEL, 2);
        reg_CGADSUB = 5;
        WriteReg(CGADSUB, 5);
        reg_WOBJSEL = 34;
        WriteReg(WOBJSEL, 0x22);
        reg_BG12NBA = 48;
        hdma_window_1_left_pos[3].field_0 = 0;
        hdma_window_1_right_pos[3].field_0 = 0;
        DrawRoomSelectMapAreaLabel(ram4000.bg2_room_select_map_tilemap + 170);
        ushort v0 = vram_write_queue_tail;
        VramWriteEntry* v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 512;
        v1->src.addr = Addr16(Ptr(ref ram4000));
        v1->src.bank = 126;
        v1->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v0 + 7);
        expand_sq_timer = kRoomSelectMapExpandingSquareTimers[area_index];
        int v2 = (ushort)(4 * area_index) >> 1;
        expand_sq_left_pos = kAreaSelectMapLabelPositions[v2];
        expand_sq_right_pos = expand_sq_left_pos;
        expand_sq_top_pos = kAreaSelectMapLabelPositions[v2 + 1];
        expand_sq_bottom_pos = expand_sq_top_pos;
        expand_sq_left_subpos = 0;
        expand_sq_right_subpos = 0;
        expand_sq_top_subpos = 0;
        expand_sq_bottom_subpos = 0;
        ExpandingSquareVels* vels = &kExpandingSquareVels[area_index];
        expand_sq_left_subvel = vels->left_subvel;
        expand_sq_left_vel = vels->left_vel;
        expand_sq_right_subvel = vels->right_subvel;
        expand_sq_right_vel = vels->right_vel;
        expand_sq_top_subvel = vels->top_subvel;
        expand_sq_top_vel = vels->top_vel;
        expand_sq_bottom_subvel = vels->bottom_subvel;
        expand_sq_bottom_vel = vels->bottom_vel;
        SetupRoomSelectMapExpandingSquareTransHDMA();
        reg_HDMAEN = 12;
        WriteReg(HDMAEN, 0xC);
        ++menu_index;
        QueueSfx1_Max6(0x3B);
    }

    public static void SetupRoomSelectMapExpandingSquareTransHDMA()  // 0x81ABA7
    {
        ushort k = 0;
        ushort v0 = expand_sq_top_pos;
        AddExpandingSqTransLeftIndirHDMA(v0, k, 0x9E22);
        k = AddExpandingSqTransRightIndirHDMA(v0, k, 0x9E20);
        ushort v2 = (ushort)(expand_sq_bottom_pos - expand_sq_top_pos);
        if ((byte)expand_sq_bottom_pos == (byte)expand_sq_top_pos)
            v2 = 1;
        AddExpandingSqTransLeftIndirHDMA(v2, k, 0x9E32);
        k = AddExpandingSqTransRightIndirHDMA(v2, k, 0x9E36);
        ushort v4 = (ushort)(-32 - expand_sq_bottom_pos);
        if ((byte)expand_sq_bottom_pos == 0xE0)
            v4 = 1;
        AddExpandingSqTransLeftIndirHDMA(v4, k, 0x9E22);
        k = AddExpandingSqTransRightIndirHDMA(v4, k, 0x9E20);
        *(&hdma_window_1_left_pos[0].field_0 + k) = 0;
        *(&hdma_window_1_right_pos[0].field_0 + k) = 0;
    }

    public static void AddExpandingSqTransLeftIndirHDMA(ushort a, ushort k, ushort j)  // 0x81ABF7
    {
        if ((a & 0x80) != 0)
        {
            *(&hdma_window_1_left_pos[0].field_0 + k) = (byte)(a - 127);
            *(&hdma_window_1_left_pos[1].field_0 + k) = 127;
            *(ushort*)(&hdma_window_1_left_pos[0].field_1 + k) = j;
            *(ushort*)(&hdma_window_1_left_pos[1].field_1 + k) = j;
        }
        else
        {
            *(&hdma_window_1_left_pos[0].field_0 + k) = (byte)a;
            *(ushort*)(&hdma_window_1_left_pos[0].field_1 + k) = j;
        }
    }

    public static ushort AddExpandingSqTransRightIndirHDMA(ushort a, ushort k, ushort j)  // 0x81AC2D
    {
        if ((a & 0x80) != 0)
        {
            *(&hdma_window_1_right_pos[0].field_0 + k) = (byte)(a - 127);
            *(&hdma_window_1_right_pos[1].field_0 + k) = 127;
            *(ushort*)(&hdma_window_1_right_pos[0].field_1 + k) = j;
            *(ushort*)(&hdma_window_1_right_pos[1].field_1 + k) = j;
            return (ushort)(k + 6);
        }
        else
        {
            *(&hdma_window_1_right_pos[0].field_0 + k) = (byte)a;
            *(ushort*)(&hdma_window_1_right_pos[0].field_1 + k) = j;
            return (ushort)(k + 3);
        }
    }

    public static void FileSelectMap_8_ExpandSquareTransToRoomSelectMap()  // 0x81AC66
    {
        if ((HandleRoomSelectMapExpandingSquareTrans() & 0x8000) != 0)
        {
            ++menu_index;
            reg_TM = 2;
            reg_TMW = 0;
            reg_TSW = 0;
            reg_TS = 0;
        }
        DrawAreaSelectMapLabels();
    }

    public static ushort HandleRoomSelectMapExpandingSquareTrans()  // 0x81AC84
    {
        AddToHiLo(Ptr(ref expand_sq_left_pos), Ptr(ref expand_sq_left_subpos), (uint)expand_sq_left_vel << 16 | expand_sq_left_subvel);
        if (Sign16(expand_sq_left_pos - 1))
            expand_sq_left_pos = 1;
        AddToHiLo(Ptr(ref expand_sq_right_pos), Ptr(ref expand_sq_right_subpos), (uint)expand_sq_right_vel << 16 | expand_sq_right_subvel);
        if (!Sign16(expand_sq_right_pos - 256))
            expand_sq_right_pos = 255;
        AddToHiLo(Ptr(ref expand_sq_top_pos), Ptr(ref expand_sq_top_subpos), (uint)expand_sq_top_vel << 16 | expand_sq_top_subvel);
        if (Sign16(expand_sq_top_pos - 1))
            expand_sq_top_pos = 1;
        AddToHiLo(Ptr(ref expand_sq_bottom_pos), Ptr(ref expand_sq_bottom_subpos), (uint)expand_sq_bottom_vel << 16 | expand_sq_bottom_subvel);
        if (!Sign16(expand_sq_bottom_pos - 224))
            expand_sq_bottom_pos = 224;
        SetupRoomSelectMapExpandingSquareTransHDMA();
        return --expand_sq_timer;
    }

    public static void FileSelectMap_9_InitRoomSelectMap()  // 0x81AD17
    {
        LoadMirrorOfExploredMapTiles();
        DrawRoomSelectMap();
        LoadFromLoadStation();
        DisableHdmaObjects();
        WaitUntilEndOfVblankAndClearHdma();
        RoomDefHeader* RoomDefHeader = get_RoomDefHeader(room_ptr);
        Lo(ref area_index) = RoomDefHeader->area_index_;
        Lo(ref room_x_coordinate_on_map) = RoomDefHeader->x_coordinate_on_map;
        Lo(ref room_y_coordinate_on_map) = RoomDefHeader->y_coordinate_on_map;
        SetupMapScrollingForFileSelectMap();
        map_min_y_scroll += 24;
        reg_BG2VOFS = 24;
        *(ushort*)Ptr(ref reg_TM) &= 0xfffb;
        ++menu_index;
        map_scrolling_direction = 0;
        map_scrolling_speed_index = 0;
        samus_position_indicator_animation_frame = 0;
        samus_position_indicator_animation_timer = 0;
        samus_position_indicator_animation_loop_counter = 0;
    }

    public static void FileSelectMap_10_RoomSelectMap()  // 0x81AD7F
    {
        short v1 = 0;
        short v3 = 0;
        sbyte v4 = 0;
        short v5 = 0;
        short v8 = 0;
        ushort r24 = 0;
        ushort* r0 = null;
        ushort r18 = 0;
        ushort r20 = 0;
        ushort v6 = 0;
        ushort w7 = 0;
        ushort v9 = 0;
        ushort v10 = 0;
        ushort v11 = 0;
        ushort v0 = 0;
        DrawFileSelectMapIcons();
        HandleFileSelectMapScrollArrows();
        MapScrolling();
        DisplayMapElevatorDestinations();
        if (enable_debug != 0 && (joypad2_new_keys & kButton_Select) != 0)
        {
            QueueSfx1_Max6(0x38);
            r24 = *(ushort*)&used_save_stations_and_elevators[2 * area_index];
            v1 = (short)load_station_index;
            do
            {
                r24 >>= 1;
                --v1;
            }
            while (v1 >= 0);
            r0 = (ushort*)RomPtr(0x82, Word(RomPtr(0x82, (ushort)(addr_kMapIconDataPointers + 64 + 2 * area_index))));
            v3 = (short)(4 * load_station_index);
            r18 = r0[v3 >> 1];
            r20 = r0[(v3 >> 1) + 1];
            if (!Sign16(load_station_index - 16))
                goto LABEL_23;
        again_3:
            ;
            if (!!Sign16(++load_station_index - 16))
                goto end_2;
        next_1:
            ;
            v5 = (short)r0[2 * load_station_index];
            if (v5 == -1)
                goto end_1;
            if (v5 != -2)
                goto LABEL_25;
        LABEL_23:
            ++load_station_index;
            goto next_1;
        end_1:
            ;
            load_station_index = 0;
            r24 = *(ushort*)&used_save_stations_and_elevators[2 * area_index];
        end_2:
            ;
            v4 = (sbyte)(r24 & 1);
            r24 >>= 1;
            ;
            if (v4 == 0 || r0[2 * load_station_index] >= 0xFFFE)
                goto again_3;
            ;
        LABEL_25:
            ;
            v6 = (ushort)(4 * load_station_index);
            w7 = r0[2 * load_station_index];
            if (Sign16(w7 - reg_BG1HOFS) || !Sign16(w7 - 256 - reg_BG1HOFS))
            {
                v8 = (short)(reg_BG1HOFS + r0[v6 >> 1] - r18);
                if (v8 >= 0)
                {
                    if ((short)(v8 - map_min_x_scroll) >= 0)
                        v8 = (short)map_min_x_scroll;
                }
                else
                    v8 = 0;
                reg_BG1HOFS = (ushort)v8;
            }
            v9 = (ushort)(v6 + 2);
            v10 = r0[v9 >> 1];
            if (Sign16(v10 - reg_BG1VOFS) || !Sign16(v10 - 161 - reg_BG1VOFS))
            {
                v11 = (ushort)(reg_BG1VOFS + r0[v9 >> 1] - r20);
                if ((short)(v11 - map_min_y_scroll) >= 0)
                    v11 = map_min_y_scroll;
                reg_BG1VOFS = v11;
            }
        }
        else if ((joypad1_newkeys & 0x8000) != 0)
        {
            menu_index += 5;
            v0 = 0;
            while (area_index != kFileSelectMap_AreaIndexes[v0 >> 1])
            {
                v0 += 2;
                if ((short)(v0 - 12) >= 0)
                {
                    file_select_map_area_index = 0;
                    return;
                }
            }
            file_select_map_area_index = (ushort)(v0 >> 1);
            QueueSfx1_Max6(0x3C);
        }
        else if ((joypad1_newkeys & (kButton_Start | kButton_A)) != 0)
        {
            ++menu_index;
            QueueSfx1_Max6(0x38);
        }
    }

    public static void HandleFileSelectMapScrollArrows()  // 0x81AECA
    {
        if (Sign16(map_min_x_scroll - 24 - reg_BG1HOFS))
            DrawMapScrollArrowAndCheckToScroll(0x81, addr_kLeftMapScrollArrowData);
        if (!Sign16(map_max_x_scroll - 232 - reg_BG1HOFS))
            DrawMapScrollArrowAndCheckToScroll(0x81, addr_kRightMapScrollArrowData);
        if (Sign16(map_min_y_scroll - 64 - reg_BG1VOFS))
            DrawMapScrollArrowAndCheckToScroll(0x81, addr_kUpMapScrollArrowData);
        if (Sign16(map_max_y_scroll - 145 - reg_BG1VOFS))
        {
            if (map_scrolling_direction == kDownMapScrollArrowData.map_scroll_dir)
            {
                map_scrolling_gear_switch_timer = 0;
                map_scrolling_direction = 0;
                map_scrolling_speed_index = 0;
            }
        }
        else
            DrawMapScrollArrowAndCheckToScroll(0x81, addr_kDownMapScrollArrowData);
    }

    public static void FileSelectMap_11()  // 0x81AF5A
    {
        DrawFileSelectMapIcons();
        DisplayMapElevatorDestinations();
        ++menu_index;
    }

    public static void FileSelectMap_13()  // 0x81AF66
    {
        DrawFileSelectMapIcons();
        DisplayMapElevatorDestinations();
        HandleFadeOut();
        if ((reg_INIDISP & 0xF) == 0)
        {
            ++menu_index;
            enemy_data[0].x_pos = 32;
        }
    }

    public static void FileSelectMap_14()  // 0x81AF83
    {
        if (--enemy_data[0].x_pos == 0)
        {
            ScreenOff();
            ++game_state;
            menu_index = 0;
        }
    }

    public static void FileSelectMap_15_ClearTileMap()  // 0x81AF97
    {
        reg_TM = 18;
        for (int i = 2046; i >= 0; i -= 2)
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + (ushort)i) = 15;
        ushort v1 = vram_write_queue_tail;
        VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 2048;
        v2->src.addr = Addr16(ram3000.pause_menu_map_tilemap);
        *(ushort*)&v2->src.bank = 126;
        v2->vram_dst = (ushort)((reg_BG1SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v1 + 7);
        ++menu_index;
    }

    public static void FileSelectMap_16_LoadPalettes()  // 0x81AFD3
    {
        short v0;
        short v1;
        LoadMenuPalettes();
        v0 = 0;
        do
        {
            v1 = v0;
            LoadInactiveAreaMapForegroundColors((ushort)v0++);
        }
        while ((short)(v1 - 5) < 0);
        LoadActiveAreaMapForegroundColors(area_index);
        LoadAreaSelectBackgroundTilemap(area_index);
        ++menu_index;
    }

    public static void FileSelectMap_20_SetupExpandingSquare()  // 0x81AFF6
    {
        reg_HDMAEN = 0;
        QueueSfx1_Max6(0x3C);
        expand_sq_timer = (ushort)(kRoomSelectMapExpandingSquareTimers[area_index] - 12);
        expand_sq_left_subvel = *(ushort*)((byte*)&kExpandingSquareVels[0].left_subvel + (ushort)(16 * area_index));
        expand_sq_left_vel = *(ushort*)((byte*)&kExpandingSquareVels[0].left_vel + (ushort)(16 * area_index));
        expand_sq_right_subvel = *(ushort*)((byte*)&kExpandingSquareVels[0].right_subvel + (ushort)(16 * area_index));
        expand_sq_right_vel = *(ushort*)((byte*)&kExpandingSquareVels[0].right_vel + (ushort)(16 * area_index));
        expand_sq_top_subvel = *(ushort*)((byte*)&kExpandingSquareVels[0].top_subvel + (ushort)(16 * area_index));
        expand_sq_top_vel = *(ushort*)((byte*)&kExpandingSquareVels[0].top_vel + (ushort)(16 * area_index));
        expand_sq_bottom_subvel = *(ushort*)((byte*)&kExpandingSquareVels[0].bottom_subvel + (ushort)(16 * area_index));
        expand_sq_bottom_vel = *(ushort*)((byte*)&kExpandingSquareVels[0].bottom_vel + (ushort)(16 * area_index));
        expand_sq_left_pos = 8;
        expand_sq_right_pos = 248;
        expand_sq_top_pos = 8;
        expand_sq_bottom_pos = 216;
        expand_sq_left_subpos = 0;
        expand_sq_right_subpos = 0;
        expand_sq_top_subpos = 0;
        expand_sq_bottom_subpos = 0;
        SetupRoomSelectMapExpandingSquareTransHDMA();
        ++menu_index;
        reg_HDMAEN = 12;
        WriteReg(HDMAEN, 0xC);
        reg_W12SEL = 50;
        WriteReg(W12SEL, 0x32);
        reg_W34SEL = 2;
        WriteReg(W34SEL, 2);
        reg_BG12NBA = 48;
        reg_WOBJSEL = 34;
        hdma_window_1_left_pos[3].field_0 = 0;
        hdma_window_1_right_pos[3].field_0 = 0;
        reg_BG1VOFS = 0;
        reg_BG1HOFS = 0;
    }

    public static void FileSelectMap_21_MoveExpandingSquare()  // 0x81B0BB
    {
        AddToHiLo(Ptr(ref expand_sq_left_pos), Ptr(ref expand_sq_left_subpos), (uint)-(expand_sq_left_vel << 16 | expand_sq_left_subvel));
        AddToHiLo(Ptr(ref expand_sq_right_pos), Ptr(ref expand_sq_right_subpos), (uint)-(expand_sq_right_vel << 16 | expand_sq_right_subvel));
        AddToHiLo(Ptr(ref expand_sq_top_pos), Ptr(ref expand_sq_top_subpos), (uint)-(expand_sq_top_vel << 16 | expand_sq_top_subvel));
        AddToHiLo(Ptr(ref expand_sq_bottom_pos), Ptr(ref expand_sq_bottom_subpos), (uint)-(expand_sq_bottom_vel << 16 | expand_sq_bottom_subvel));
        SetupRoomSelectMapExpandingSquareTransHDMA();
        DrawAreaSelectMapLabels();
        if ((--expand_sq_timer & 0x8000) != 0)
        {
            menu_index -= 15;
            reg_TM = 17;
            reg_TMW = 0;
            reg_TSW = 0;
        }
    }
}
