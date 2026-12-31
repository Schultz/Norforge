// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> kRoomShakes = Table<ushort>([
        1, 0, 0, 0, 0, 1, 0, 0, 1, 1, 0, 0, 2, 0, 0, 0, 0, 2, 0, 0, 2, 2, 0, 0, 3, 0, 0, 0, 0, 3, 0, 0, 3, 3, 0, 0, 1,
        0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 2, 0, 2, 0, 0, 2, 0, 2, 2, 2, 2, 2, 3, 0, 3, 0, 0, 3, 0, 3, 3, 3, 3, 3, 1, 0,
        1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 2, 0, 2, 0, 0, 2, 0, 2, 2, 2, 2, 2, 3, 0, 3, 0, 0, 3, 0, 3, 3, 3, 3, 3, 0, 0, 1,
        0, 0, 0, 0, 1, 0, 0, 1, 1, 0, 0, 2, 0, 0, 0, 0, 2, 0, 0, 2, 2, 0, 0, 3, 0, 0, 0, 0, 3, 0, 0, 3, 3,
    ], at: 0xA0872D);
    private static readonly delegate*<ushort, byte>[] funcs_758EE =
    [
        &CalculateAngleFromXY_1, &CalculateAngleFromXY_2, &CalculateAngleFromXY_4, &CalculateAngleFromXY_7,
    ];
    private static readonly delegate*<ushort, byte>[] funcs_7587D =
    [
        &CalculateAngleFromXY_0, &CalculateAngleFromXY_3, &CalculateAngleFromXY_5, &CalculateAngleFromXY_6,
    ];
    private static readonly ConstTable<byte> byte_A0C435 = Table<byte>([
        0, 1, 0x82, 0x83, 0, 0x81, 2, 0x83, 0, 1, 2, 0x83, 0, 0x81, 0x82, 0x83, 0x80, 0x81, 0x82, 0x83,
    ], at: 0xA0C435);
    private static readonly delegate*<EnemyBlockCollInfo*, byte>[] off_A0C859 =
    [
        &ClearCarry_13, &EnemyBlockCollHorizReact_Slope, &ClearCarry_13, &ClearCarry_13, &ClearCarry_13,
        &EnemyBlockCollReact_HorizExt, &ClearCarry_13, &ClearCarry_13, &SetCarry_4, &SetCarry_4,
        &EnemyBlockCollReact_Spike, &SetCarry_4, &SetCarry_4, &EnemyBlockCollReact_VertExt, &SetCarry_4, &SetCarry_4,
    ];
    private static readonly delegate*<EnemyBlockCollInfo*, byte>[] off_A0C88D =
    [
        &ClearCarry_13, &EnemyBlockCollVertReact_Slope, &ClearCarry_13, &ClearCarry_13, &ClearCarry_13,
        &EnemyBlockCollReact_HorizExt, &ClearCarry_13, &ClearCarry_13, &SetCarry_4, &SetCarry_4,
        &EnemyBlockCollReact_Spike, &SetCarry_4, &SetCarry_4, &EnemyBlockCollReact_VertExt, &SetCarry_4, &SetCarry_4,
    ];
    private static ushort* g_off_A0C2DA => (ushort*)RomPtr(0xA0C2DA);
    private static ushort* g_word_A0C49F => (ushort*)RomPtr(0xA0C49F);
    private static ushort* kEnemyLayerToQueuePtr => (ushort*)RomPtr(0xA0B133);
    private static ushort* kEquationForQuarterCircle => (ushort*)RomPtr(0xA0B7EE);
    private static byte* kSine8bit => RomPtr(0xA0B143);
    private static ushort* kStandardSpriteTiles => (ushort*)RomPtr(0x9AD200);

    public static void Enemy_NormalTouchAI_A0()  // 0xA08023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A0()  // 0xA0802D
    {
        NormalEnemyShotAi();
    }

    public static void CreateADudShot()  // 0xA08046
    {
        CreateDudShot();
    }

    public static ushort* EnemyInstr_StopScript(ushort k, ushort* jp)  // 0xA0807C
    {
        EnemyData* v2 = gEnemyData(k);
        v2->properties |= kEnemyProps_Deleted;
        return null;
    }

    public static ushort* EnemyInstr_Goto(ushort k, ushort* jp)  // 0xA280ED
    {
        return (ushort*)(nuint)(*jp);
    }

    public static ushort* EnemyInstr_DecTimerAndGoto(ushort k, ushort* jp)  // 0xA08108
    {
        EnemyData* v2 = gEnemyData(k);
        if (v2->timer-- == 1)
            return jp + 1;
        else
            return EnemyInstr_Goto(k, jp);
    }

    public static ushort* EnemyInstr_SetTimer(ushort k, ushort* jp)  // 0xA08123
    {
        gEnemyData(k)->timer = *jp;
        return jp + 1;
    }

    public static ushort* EnemyInstr_Sleep(ushort k, ushort* jp)  // 0xA2812F
    {
        EnemyData* ED = gEnemyData(k);
        byte* base_ptr = RomBankBase(ED->bank);
        ED->current_instruction = (ushort)(int)((byte*)jp - 2 - base_ptr);
        return null;
    }

    public static ushort* EnemyInstr_WaitNframes(ushort k, ushort* jp)  // 0xA0813A
    {
        EnemyData* ED = gEnemyData(k);
        byte* base_ptr = RomBankBase(ED->bank);
        ED->instruction_timer = jp[0];
        ED->current_instruction = (ushort)(int)((byte*)jp + 2 - base_ptr);
        return null;
    }

    public static ushort* EnemyInstr_CopyToVram(ushort k, ushort* jp)  // 0xA0814B
    {
        VramWriteEntry* v4;
        ushort v2 = vram_write_queue_tail;
        byte* v3 = (byte*)jp;
        v4 = gVramWriteEntry(vram_write_queue_tail);
        v4->size = Word(v3);
        v4->src.addr = Word(v3 + 2);
        *(ushort*)((byte*)&v4->src.addr + 1) = Word(v3 + 3);
        v4->vram_dst = Word(v3 + 5);
        vram_write_queue_tail = (ushort)(v2 + 7);
        return (ushort*)((byte*)jp + 7);
    }

    public static ushort* EnemyInstr_EnableOffScreenProcessing(ushort k, ushort* jp)  // 0xA08173
    {
        EnemyData* v2 = gEnemyData(k);
        v2->properties |= 0x800;
        return jp;
    }

    public static ushort* EnemyInstr_DisableOffScreenProcessing(ushort k, ushort* jp)  // 0xA0817D
    {
        EnemyData* v2 = gEnemyData(k);
        v2->properties &= 0xf7ff;
        return jp;
    }

    public static void HandleRoomShaking()
    {
        if (earthquake_timer != 0 && time_is_frozen_flag == 0 && Sign16(earthquake_type - 36))
        {
            int v0 = 8 * earthquake_type >> 1;
            if ((earthquake_timer & 2) != 0)
            {
                reg_BG1HOFS -= kRoomShakes[v0];
                reg_BG1VOFS -= kRoomShakes[v0 + 1];
                reg_BG2HOFS -= kRoomShakes[v0 + 2];
                reg_BG2VOFS -= kRoomShakes[v0 + 3];
            }
            else
            {
                reg_BG1HOFS += kRoomShakes[v0];
                reg_BG1VOFS += kRoomShakes[v0 + 1];
                reg_BG2HOFS += kRoomShakes[v0 + 2];
                reg_BG2VOFS += kRoomShakes[v0 + 3];
            }
            --earthquake_timer;
            if (!Sign16(earthquake_type - 18))
                SetAllEnemiesToShakeFor2Frames();
        }
        ++frame_counter_every_frame;
    }

    public static void SetAllEnemiesToShakeFor2Frames()  // 0xA08712
    {
        for (int i = 0; ; i += 2)
        {
            int v1 = i >> 1;
            if (active_enemy_indexes[v1] == 0xFFFF)
                break;
            gEnemyData(active_enemy_indexes[v1])->shake_timer = 2;
        }
    }

    public static void CallEnemyGfxDrawHook(uint ea)
    {
        switch (ea)
        {
            case Fn.nullsub_170: return;
            case Fn.Reflec_Func_1: Reflec_Func_1(); return;
            case Fn.Draygon_Func_36: Draygon_Func_36(); return;
            case Fn.Ridley_A2F2: Ridley_A2F2(); return;
            case Fn.nullsub_170_A8: return;
            case Fn.NorfairLavaMan_Func_6: NorfairLavaMan_Func_6(); return;
            case Fn.WreckedShipRobot_Func_1: WreckedShipRobot_Func_1(); return;
            case Fn.BlueBrinstarFaceBlock_Func_1: BlueBrinstarFaceBlock_Func_1(); return;
            case Fn.nullsub_264: return;
            case Fn.MotherBrain_DrawBrainNeck_EnemyGfxDrawHook: MotherBrain_DrawBrainNeck_EnemyGfxDrawHook(); return;
            case Fn.MotherBrainsBrain_GfxDrawHook: MotherBrainsBrain_GfxDrawHook(); return;
            case Fn.DeadTorizo_MainGfxHook: DeadTorizo_MainGfxHook(); return;
            default: Unreachable(); break;
        }
    }

    public static void DrawSamusEnemiesAndProjectiles()  // 0xA0884D
    {
        DrawSpriteObjects();
        DrawBombAndProjectileExplosions();
        DrawLowPriorityEprojs();
        for (ushort phase_varE32 = 0; phase_varE32 != 8; ++phase_varE32)
        {
            if (phase_varE32 == 3)
                DrawSamusAndProjectiles();
            else if (phase_varE32 == 6)
                DrawHighPriorityEprojs();
            if (enemy_drawing_queue_sizes[phase_varE32] != 0)
            {
                ushort varE36 = enemy_drawing_queue_sizes[phase_varE32];
                ushort varE3A = kEnemyLayerToQueuePtr[phase_varE32];
                ushort v1 = 0;
                ushort varE38;
                enemy_drawing_queue_sizes[phase_varE32] = 0;
                do
                {
                    varE38 = v1;
                    byte* v2 = RomPtr_RAM((ushort)(varE3A + v1));
                    ushort v3 = Word(v2);
                    *(ushort*)v2 = 0;
                    cur_enemy_index = v3;
                    WriteEnemyOams();
                    v1 = (ushort)(varE38 + 2);
                }
                while (varE38 + 2 != varE36);
            }
        }
        CallEnemyGfxDrawHook(Load24(Ptr(ref enemy_gfx_drawn_hook)));
    }

    public static void RecordEnemySpawnData(ushort j)  // 0xA088D0
    {
        EnemySpawnData* v2;
        EnemySpawnData* v5;
        EnemyData* v1 = gEnemyData(j);
        v2 = gEnemySpawnData(j);
        v2->id = v1->enemy_ptr;
        v2->x_pos = v1->x_pos;
        v2->y_pos = v1->y_pos;
        v2->init_param = v1->current_instruction;
        v2->properties = v1->properties;
        v2->extra_properties = v1->extra_properties;
        v2->param_1 = v1->parameter_1;
        v2->param_2 = v1->parameter_2;
        ushort r18 = 0;
        ushort r20 = 0;
        ushort r22 = 0;
        ushort r24 = 0;
        ushort R26 = 0;
        ushort R28 = 0;
        ushort name_ptr = get_EnemyDef_A2(v1->enemy_ptr)->name_ptr;
        if (name_ptr != 0)
        {
            ushort* v4 = (ushort*)RomPtr(0xB4, name_ptr);
            r18 = v4[0];
            r20 = v4[1];
            r22 = v4[2];
            r24 = v4[3];
            R26 = v4[4];
            R28 = v4[6];
        }
        v5 = gEnemySpawnData(j);
        *(ushort*)v5->name = r18;
        *(ushort*)&v5->name[2] = r20;
        *(ushort*)&v5->name[4] = r22;
        *(ushort*)&v5->name[6] = r24;
        *(ushort*)&v5->name[8] = R26;
        *(ushort*)&v5->name[10] = R28;
    }

    public static void LoadEnemies()  // 0xA08A1E
    {
        debug_time_frozen_for_enemies = 0;
        enemy_gfx_drawn_hook.bank = 160;
        enemy_gfx_drawn_hook.addr = Low(Fn.nullsub_170);
        enemy_bg2_tilemap_size = 2048;
        UNUSED_word_7E179E = 0;
        UNUSED_word_7E17A0 = 0;
        boss_id = 0;
        ClearEnemyDataAndProcessEnemySet();
        LoadEnemyTileData();
        enemy_tile_vram_src = 0;
        flag_disable_projectile_interaction = 0;
        ClearSpriteObjects();
    }

    public static void ClearEnemyDataAndProcessEnemySet()  // 0xA08A6D
    {
        Fill(g_ram + 0xF78, 0, 2048);
        if (*(ushort*)RomPtr(0xA1, room_enemy_population_ptr) != 0xFFFF)
            ProcessEnemyTilesets();
    }

    public static void InitializeEnemies()  // 0xA08A9E
    {
        Fill(&g_ram[0x7000], 0, 0x2800);
        num_enemies_in_room = 0;
        num_enemies_killed_in_room = 0;
        flag_process_all_enemies = 0;
        for (int i = 286; i >= 0; i -= 2)
            eproj_flags[i >> 1] = 0;
        for (int j = 34; j >= 0; j -= 2)
            eproj_killed_enemy_index[j >> 1] = 0xffff;
        ushort v4 = room_enemy_population_ptr;
        if (get_EnemyPopulation(0xa1, room_enemy_population_ptr)->enemy_ptr == 0xFFFF)
            return;
        UNUSED_word_7E0E48 = 0;
        ushort v5 = 0;
        do
        {
            LoadEnemyGfxIndexes(v4, v5);
            EnemyPopulation* EP = get_EnemyPopulation(0xa1, v4);
            EnemyDef* ED = get_EnemyDef_A2(EP->enemy_ptr);
            EnemyData* E = gEnemyData(v5);
            E->x_width = ED->x_radius;
            E->y_height = ED->y_radius;
            E->health = ED->health;
            E->layer = ED->layer;
            *(ushort*)&E->bank = *(ushort*)&ED->bank;
            if (ED->boss_fight_value != 0)
                boss_id = ED->boss_fight_value;
            E->enemy_ptr = EP->enemy_ptr;
            E->x_pos = EP->x_pos;
            E->y_pos = EP->y_pos;
            E->current_instruction = EP->init_param;
            E->properties = EP->properties;
            E->extra_properties = EP->extra_properties;
            E->parameter_1 = EP->parameter1;
            E->parameter_2 = EP->parameter2;
            E->frame_counter = 0;
            E->timer = 0;
            E->instruction_timer = 1;
            E->frame_counter = 0;
            RecordEnemySpawnData(v5);
            cur_enemy_index = v5;
            CallEnemyAi((uint)(ED->bank << 16 | ED->ai_init));
            E->spritemap_pointer = 0;
            if ((E->properties & 0x2000) != 0)
            {
                ushort v12 = addr_kSpritemap_Nothing_A4;
                if ((E->extra_properties & 4) != 0)
                    v12 = addr_kExtendedSpritemap_Nothing_A4;
                E->spritemap_pointer = v12;
            }
            v5 += 64;
            v4 += 16;
        }
        while (get_EnemyPopulation(0xa1, v4)->enemy_ptr != 0xFFFF);
        first_free_enemy_index = v5;
        num_enemies_in_room = (ushort)(v5 >> 6);
        num_enemy_deaths_left_to_clear = RomPtr(0xA1, v4)[2];
    }

    public static void LoadEnemyGfxIndexes(ushort k, ushort j)  // 0xA08BF3
    {
        EnemyData* E = gEnemyData(j);
        EnemySpawnData* ES = gEnemySpawnData(j);
        ushort e = room_enemy_tilesets_ptr;
        ushort f = 0;
        while (true)
        {
            EnemyTileset* ET = get_EnemyTileset(e);
            if (get_EnemyPopulation(0xa1, k)->enemy_ptr == ET->enemy_def)
            {
                E->palette_index = ES->palette_index = (ushort)((ET->vram_dst & 0xF) << 9);
                E->vram_tiles_index = ES->vram_tiles_index = f;
                return;
            }
            if (ET->enemy_def == 0xFFFF)
            {
                E->vram_tiles_index = ES->vram_tiles_index = 0;
                E->palette_index = ES->palette_index = 2560;
                return;
            }
            f += (ushort)(get_EnemyDef_A2(ET->enemy_def)->tile_data_size >> 5);
            e += 4;
        }
    }

    public static void LoadEnemyTileData()  // 0xA08C6C
    {
        for (int i = 510; i >= 0; i -= 2)
            gEnemySpawnData(i)->some_flag = kStandardSpriteTiles[(i >> 1) + 3072];
        if (enemy_tile_load_data_write_pos != 0)
        {
            ushort v1 = 0;
            EnemyTileLoadData* load_data = enemy_tile_load_data;
            do
            {
                ushort v2 = load_data->tile_data_ptr.addr;
                ushort r18 = (ushort)(load_data->tile_data_size + v2);
                ushort v3 = load_data->offset_into_ram;
                byte db = load_data->tile_data_ptr.bank;
                do
                {
                    Copy(&g_ram[0x7000 + v3], RomPtrWithBank(db, v2), 8);
                    v3 += 8;
                    v2 += 8;
                }
                while ((short)(r18 - v2) > 0);   // of a patch's wrong enemy, the size may be no multiple of 8
                load_data++;
                v1 += 7;
            }
            while (v1 != enemy_tile_load_data_write_pos);
            enemy_tile_load_data_write_pos = 0;
        }
    }

    public static void TransferEnemyTilesToVramAndInit()  // 0xA08CD7
    {
        ushort v0 = enemy_tile_vram_src;
        if (enemy_tile_vram_src == 0)
        {
            v0 = Addr16(enemy_spawn_data);
            enemy_tile_vram_src = Addr16(enemy_spawn_data);
            enemy_tile_vram_dst = 0x6c00;
        }
        if (v0 != 0xFFFF)
            if (v0 == 0xFFFE)
            {
                InitializeEnemies();
                enemy_tile_vram_src = 0xffff;
            }
            else if (v0 == 0x9800)
                enemy_tile_vram_src = 0xfffe;
            else
            {
                ushort v1 = vram_write_queue_tail;
                VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
                v2->size = 2048;
                ushort v3 = enemy_tile_vram_src;
                v2->src.addr = enemy_tile_vram_src;
                enemy_tile_vram_src = (ushort)(v3 + 2048);
                *(ushort*)&v2->src.bank = 126;
                ushort v4 = enemy_tile_vram_dst;
                v2->vram_dst = enemy_tile_vram_dst;
                enemy_tile_vram_dst = (ushort)(v4 + 1024);
                vram_write_queue_tail = (ushort)(v1 + 7);
            }
    }

    public static void ProcessEnemyTilesets()  // 0xA08D64
    {
        enemy_tile_load_data_write_pos = 0;
        ushort r30 = 2048;
        enemy_def_ptr[0] = 0;
        enemy_def_ptr[1] = 0;
        enemy_def_ptr[2] = 0;
        enemy_def_ptr[3] = 0;
        enemy_gfxdata_tiles_index[0] = 0;
        enemy_gfxdata_tiles_index[1] = 0;
        enemy_gfxdata_tiles_index[2] = 0;
        enemy_gfxdata_tiles_index[3] = 0;
        enemy_gfxdata_vram_ptr[0] = 0;
        enemy_gfxdata_vram_ptr[1] = 0;
        enemy_gfxdata_vram_ptr[2] = 0;
        enemy_gfxdata_vram_ptr[3] = 0;
        ushort enemy_gfx_data_write_ptr = 0;
        ushort next_enemy_tiles_index = 0;
        EnemyTileset* ET = get_EnemyTileset(room_enemy_tilesets_ptr);
        EnemyTileLoadData* LD = enemy_tile_load_data;
        for (; ET->enemy_def != 0xffff; ET++)
        {
            EnemyDef* ED = get_EnemyDef_A2(ET->enemy_def);
            Copy(&target_palettes[((byte)ET->vram_dst + 8) * 16], RomPtrWithBank(ED->bank, ED->palette_ptr), 32);
            LD->tile_data_size = (ushort)(ED->tile_data_size & 0x7FFF);
            LD->tile_data_ptr = ED->tile_data;
            ushort v10 = r30;
            if ((ED->tile_data_size & 0x8000) != 0)
                v10 = (ushort)((ushort)(ET->vram_dst & 0x3000) >> 3);
            LD->offset_into_ram = v10;
            enemy_tile_load_data_write_pos += 7;
            LD++;
            ushort v11 = enemy_gfx_data_write_ptr;
            enemy_gfxdata_tiles_index[enemy_gfx_data_write_ptr >> 1] = next_enemy_tiles_index;
            enemy_def_ptr[v11 >> 1] = ET->enemy_def;
            enemy_gfxdata_vram_ptr[v11 >> 1] = ET->vram_dst;
            enemy_gfx_data_write_ptr += 2;
            next_enemy_tiles_index += (ushort)(ED->tile_data_size >> 5);
            r30 += ED->tile_data_size;
        }
    }

    public static void DetermineWhichEnemiesToProcess()  // 0xA08EB6
    {
        ++UNUSED_word_7E0E46;
        cur_enemy_index = 0;
        active_enemy_indexes_write_ptr = 0;
        interactive_enemy_indexes_write_ptr = 0;
        if (flag_process_all_enemies != 0)
        {
            do
            {
                ushort v5 = cur_enemy_index;
                EnemyData* v6 = gEnemyData(cur_enemy_index);
                if (v6->enemy_ptr != 0 && v6->enemy_ptr != addr_kEnemyDef_DAFF)
                    if ((v6->properties & 0x200) != 0)
                        v6->enemy_ptr = 0;
                    else
                    {
                        ushort v7 = active_enemy_indexes_write_ptr;
                        int v8 = active_enemy_indexes_write_ptr >> 1;
                        active_enemy_indexes[v8] = cur_enemy_index;
                        interactive_enemy_indexes[v8] = v5;
                        active_enemy_indexes_write_ptr = (ushort)(v7 + 2);
                        if ((v6->properties & 0x400) == 0)
                        {
                            ushort v9 = interactive_enemy_indexes_write_ptr;
                            interactive_enemy_indexes[interactive_enemy_indexes_write_ptr >> 1] = v5;
                            interactive_enemy_indexes_write_ptr = (ushort)(v9 + 2);
                        }
                    }
                cur_enemy_index += 64;
            }
            while (Sign16(cur_enemy_index - 2048));
            active_enemy_indexes[active_enemy_indexes_write_ptr >> 1] = 0xffff;
            interactive_enemy_indexes[interactive_enemy_indexes_write_ptr >> 1] = 0xffff;
        }
        else
        {
            do
            {
                ushort v0 = cur_enemy_index;
                EnemyData* v1 = gEnemyData(cur_enemy_index);
                if (v1->enemy_ptr != 0 && v1->enemy_ptr != addr_kEnemyDef_DAFF)
                {
                    ushort properties = v1->properties;
                    if ((properties & 0x200) != 0)
                        v1->enemy_ptr = 0;
                    else if ((properties & 0x800) != 0 || (v1->ai_handler_bits & 4) != 0 || (short)(v1->x_width + v1->x_pos - layer1_x_pos + View.ReachLeft) >= 0 && (short)(v1->x_width + layer1_x_pos + 256 + View.ReachRight - v1->x_pos) >= 0 && (short)(v1->y_pos + 8 - layer1_y_pos) >= 0 && (short)(layer1_y_pos + 248 - v1->y_pos) >= 0)
                    {
                        ushort v3 = active_enemy_indexes_write_ptr;
                        active_enemy_indexes[active_enemy_indexes_write_ptr >> 1] = cur_enemy_index;
                        active_enemy_indexes_write_ptr = (ushort)(v3 + 2);
                        if ((v1->properties & 0x400) == 0)
                        {
                            ushort v4 = interactive_enemy_indexes_write_ptr;
                            interactive_enemy_indexes[interactive_enemy_indexes_write_ptr >> 1] = v0;
                            interactive_enemy_indexes_write_ptr = (ushort)(v4 + 2);
                        }
                    }
                }
                cur_enemy_index += 64;
            }
            while (Sign16(cur_enemy_index - 2048));
            active_enemy_indexes[active_enemy_indexes_write_ptr >> 1] = 0xffff;
            interactive_enemy_indexes[interactive_enemy_indexes_write_ptr >> 1] = 0xffff;
        }
    }

    public static void CallEnemyAi(uint ea)
    {
        switch (ea)
        {
            case Fn.Enemy_GrappleReact_SamusLatchesOn_A2: Enemy_GrappleReact_SamusLatchesOn_A2(); return;
            case Fn.Enemy_GrappleReact_KillEnemy_A2: Enemy_GrappleReact_KillEnemy_A2(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A2: Enemy_GrappleReact_CancelBeam_A2(); return;
            case Fn.Enemy_NormalTouchAI_A2: Enemy_NormalTouchAI_A2(); return;
            case Fn.Enemy_NormalShotAI_A2: Enemy_NormalShotAI_A2(); return;
            case Fn.Enemy_NormalFrozenAI_A2: Enemy_NormalFrozenAI_A2(); return;
            case Fn.nullsub_170_A2: return;
            case Fn.BouncingGoofball_Init: BouncingGoofball_Init(); return;
            case Fn.BouncingGoofball_Main: BouncingGoofball_Main(); return;
            case Fn.MiniCrocomire_Init: MiniCrocomire_Init(); return;
            case Fn.MiniCrocomire_Main: MiniCrocomire_Main(); return;
            case Fn.MaridiaBeybladeTurtle_Init: MaridiaBeybladeTurtle_Init(); return;
            case Fn.MiniMaridiaBeybladeTurtle_Init: MiniMaridiaBeybladeTurtle_Init(); return;
            case Fn.MaridiaBeybladeTurtle_Main: MaridiaBeybladeTurtle_Main(); return;
            case Fn.MiniMaridiaBeybladeTurtle_Main: MiniMaridiaBeybladeTurtle_Main(); return;
            case Fn.MaridiaBeybladeTurtle_Touch: MaridiaBeybladeTurtle_Touch(); return;
            case Fn.MiniMaridiaBeybladeTurtle_Touch: MiniMaridiaBeybladeTurtle_Touch(); return;
            case Fn.MiniMaridiaBeybladeTurtle_Shot: MiniMaridiaBeybladeTurtle_Shot(); return;
            case Fn.ThinHoppingBlobs_Init: ThinHoppingBlobs_Init(); return;
            case Fn.ThinHoppingBlobs_Main: ThinHoppingBlobs_Main(); return;
            case Fn.SpikeShootingPlant_Init: SpikeShootingPlant_Init(); return;
            case Fn.SpikeShootingPlant_Main: SpikeShootingPlant_Main(); return;
            case Fn.MaridiaSpikeyShell_Init: MaridiaSpikeyShell_Init(); return;
            case Fn.MaridiaSpikeyShell_Main: MaridiaSpikeyShell_Main(); return;
            case Fn.MaridiaSpikeyShell_Shot: MaridiaSpikeyShell_Shot(); return;
            case Fn.GunshipTop_Init: GunshipTop_Init(); return;
            case Fn.GunshipBottom_Init: GunshipBottom_Init(); return;
            case Fn.GunshipTop_Main: GunshipTop_Main(); return;
            case Fn.Flies_Init: Flies_Init(); return;
            case Fn.Flies_Main: Flies_Main(); return;
            case Fn.NorfairErraticFireball_Init: NorfairErraticFireball_Init(); return;
            case Fn.NorfairErraticFireball_Main: NorfairErraticFireball_Main(); return;
            case Fn.LavaquakeRocks_Init: LavaquakeRocks_Init(); return;
            case Fn.LavaquakeRocks_Main: LavaquakeRocks_Main(); return;
            case Fn.Rinka_Init: Rinka_Init(); return;
            case Fn.Rinka_Main: Rinka_Main(); return;
            case Fn.Rinka_Frozen: Rinka_Frozen(cur_enemy_index); return;
            case Fn.Rinka_Touch: Rinka_Touch(); return;
            case Fn.Rinka_Shot: Rinka_Shot(); return;
            case Fn.Rinka_Powerbomb: Rinka_Powerbomb(cur_enemy_index); return;
            case Fn.Rio_Init: Rio_Init(); return;
            case Fn.Rio_Main: Rio_Main(); return;
            case Fn.NorfairLavajumpingEnemy_Init: NorfairLavajumpingEnemy_Init(); return;
            case Fn.NorfairLavajumpingEnemy_Main: NorfairLavajumpingEnemy_Main(); return;
            case Fn.NorfairRio_Init: NorfairRio_Init(); return;
            case Fn.NorfairRio_Main: NorfairRio_Main(); return;
            case Fn.LowerNorfairRio_Init: LowerNorfairRio_Init(); return;
            case Fn.LowerNorfairRio_Main: LowerNorfairRio_Main(); return;
            case Fn.MaridiaLargeSnail_Init: MaridiaLargeSnail_Init(); return;
            case Fn.MaridiaLargeSnail_Main: MaridiaLargeSnail_Main(); return;
            case Fn.MaridiaLargeSnail_Touch: MaridiaLargeSnail_Touch(); return;
            case Fn.MaridiaLargeSnail_Shot: MaridiaLargeSnail_Shot(); return;
            case Fn.HirisingSlowfalling_Init: HirisingSlowfalling_Init(); return;
            case Fn.HirisingSlowfalling_Main: HirisingSlowfalling_Main(); return;
            case Fn.Gripper_Init: Gripper_Init(); return;
            case Fn.Gripper_Main: Gripper_Main(); return;
            case Fn.JetPowerRipper_Init: JetPowerRipper_Init(); return;
            case Fn.JetPowerRipper_Main: JetPowerRipper_Main(); return;
            case Fn.JetPowerRipper_Shot: JetPowerRipper_Shot(); return;
            case Fn.Ripper_Init: Ripper_Init(); return;
            case Fn.Ripper_Main: Ripper_Main(); return;
            case Fn.LavaSeahorse_Init: LavaSeahorse_Init(); return;
            case Fn.LavaSeahorse_Main: LavaSeahorse_Main(); return;
            case Fn.LavaSeahorse_Touch: LavaSeahorse_Touch(); return;
            case Fn.LavaSeahorse_Shot: LavaSeahorse_Shot(); return;
            case Fn.LavaSeahorse_Powerbomb: LavaSeahorse_Powerbomb(); return;
            case Fn.TimedShutter_Init: TimedShutter_Init(); return;
            case Fn.TimedShutter_Main: TimedShutter_Main(); return;
            case Fn.RisingFallingPlatform_Init: RisingFallingPlatform_Init(); return;
            case Fn.ShootableShutter_Init: ShootableShutter_Init(); return;
            case Fn.RisingFallingPlatform_Main: RisingFallingPlatform_Main(); return;
            case Fn.RisingFallingPlatform_Touch: RisingFallingPlatform_Touch(); return;
            case Fn.RisingFallingPlatform_Shot: RisingFallingPlatform_Shot(); return;
            case Fn.ShootableShutter_Shot: ShootableShutter_Shot(); return;
            case Fn.RisingFallingPlatform_Powerbomb: RisingFallingPlatform_Powerbomb(); return;
            case Fn.HorizontalShootableShutter_Init: HorizontalShootableShutter_Init(); return;
            case Fn.HorizontalShootableShutter_Main: HorizontalShootableShutter_Main(); return;
            case Fn.HorizontalShootableShutter_Touch: HorizontalShootableShutter_Touch(); return;
            case Fn.HorizontalShootableShutter_Shot: HorizontalShootableShutter_Shot(); return;
            case Fn.HorizontalShootableShutter_Powerbomb: HorizontalShootableShutter_Powerbomb(); return;
            case Fn.Enemy_GrappleReact_NoInteract_A3: Enemy_GrappleReact_NoInteract_A3(); return;
            case Fn.Enemy_GrappleReact_KillEnemy_A3: Enemy_GrappleReact_KillEnemy_A3(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A3: Enemy_GrappleReact_CancelBeam_A3(); return;
            case Fn.Enemy_NormalTouchAI_A3: Enemy_NormalTouchAI_A3(); return;
            case Fn.Enemy_NormalShotAI_A3: Enemy_NormalShotAI_A3(); return;
            case Fn.Enemy_NormalFrozenAI_A3: Enemy_NormalFrozenAI_A3(); return;
            case Fn.nullsub_170_A3: return;
            case Fn.Waver_Init: Waver_Init(); return;
            case Fn.Waver_Main: Waver_Main(); return;
            case Fn.Metalee_Init: Metalee_Init(); return;
            case Fn.Metalee_Main: Metalee_Main(); return;
            case Fn.Metalee_Shot: Metalee_Shot(); return;
            case Fn.Fireflea_Init: Fireflea_Init(); return;
            case Fn.Fireflea_Main: Fireflea_Main(); return;
            case Fn.Fireflea_Touch: Fireflea_Touch(cur_enemy_index); return;
            case Fn.Fireflea_Powerbomb: Fireflea_Powerbomb(); return;
            case Fn.Fireflea_Shot: Fireflea_Shot(); return;
            case Fn.MaridiaFish_Init: MaridiaFish_Init(); return;
            case Fn.MaridiaFish_Main: MaridiaFish_Main(); return;
            case Fn.Elevator_Init: Elevator_Init(); return;
            case Fn.Elevator_Frozen: Elevator_Frozen(); return;
            case Fn.Crab_Init: Crab_Init(); return;
            case Fn.Slug_Init: Slug_Init(); return;
            case Fn.PlatformThatFallsWithSamus_Init: PlatformThatFallsWithSamus_Init(); return;
            case Fn.FastMovingSlowSinkingPlatform_Init: FastMovingSlowSinkingPlatform_Init(); return;
            case Fn.PlatformThatFallsWithSamus_Main: PlatformThatFallsWithSamus_Main(); return;
            case Fn.nullsub_32: return;
            case Fn.FastMovingSlowSinkingPlatform_Shot: FastMovingSlowSinkingPlatform_Shot(); return;
            case Fn.Roach_Init: Roach_Init(); return;
            case Fn.Roach_Main: Roach_Main(); return;
            case Fn.Mochtroid_Init: Mochtroid_Init(); return;
            case Fn.Mochtroid_Main: Mochtroid_Main(); return;
            case Fn.Mochtroid_Touch: Mochtroid_Touch(); return;
            case Fn.Mochtroid_Shot: Mochtroid_Shot(); return;
            case Fn.Sidehopper_Init: Sidehopper_Init(); return;
            case Fn.Sidehopper_Main: Sidehopper_Main(); return;
            case Fn.MaridiaRefillCandy_Init: MaridiaRefillCandy_Init(); return;
            case Fn.MaridiaRefillCandy_Main: MaridiaRefillCandy_Main(); return;
            case Fn.NorfairSlowFireball_Init: NorfairSlowFireball_Init(); return;
            case Fn.Bang_Init: Bang_Init(); return;
            case Fn.Bang_Main: Bang_Main(); return;
            case Fn.Bang_Shot: Bang_Shot(); return;
            case Fn.Skree_Init: Skree_Init(); return;
            case Fn.Skree_Main: Skree_Main(); return;
            case Fn.Skree_Shot: Skree_Shot(); return;
            case Fn.MaridiaSnail_Init: MaridiaSnail_Init(); return;
            case Fn.MaridiaSnail_Main: MaridiaSnail_Main(); return;
            case Fn.MaridiaSnail_Touch: MaridiaSnail_Touch(); return;
            case Fn.MaridiaSnail_Shot: MaridiaSnail_Shot(); return;
            case Fn.Reflec_Init: Reflec_Init(); return;
            case Fn.nullsub_33: return;
            case Fn.Reflec_Shot: Reflec_Shot(); return;
            case Fn.WreckedShipOrangeZoomer_Init: WreckedShipOrangeZoomer_Init(); return;
            case Fn.WreckedShipOrangeZoomer_Main: WreckedShipOrangeZoomer_Main(); return;
            case Fn.BigEyeBugs_Init: BigEyeBugs_Init(); return;
            case Fn.FireZoomer_Init: FireZoomer_Init(); return;
            case Fn.StoneZoomer_Init: StoneZoomer_Init(); return;
            case Fn.StoneZoomer_Main: StoneZoomer_Main(); return;
            case Fn.Metroid_Init: Metroid_Init(); return;
            case Fn.Metroid_Frozen: Metroid_Frozen(); return;
            case Fn.Metroid_Hurt: Metroid_Hurt(); return;
            case Fn.Metroid_Main: Metroid_Main(); return;
            case Fn.Metroid_Touch: Metroid_Touch(); return;
            case Fn.Metroid_Shot: Metroid_Shot(); return;
            case Fn.Metroid_Powerbomb: Metroid_Powerbomb(cur_enemy_index); return;
            case Fn.Enemy_GrappleReact_SamusLatchesOn_A4: Enemy_GrappleReact_SamusLatchesOn_A4(); return;
            case Fn.Enemy_NormalTouchAI_A4: Enemy_NormalTouchAI_A4(); return;
            case Fn.Enemy_NormalShotAI_A4: Enemy_NormalShotAI_A4(); return;
            case Fn.Enemy_NormalFrozenAI_A4: Enemy_NormalFrozenAI_A4(); return;
            case Fn.nullsub_170_A4: return;
            case Fn.Crocomire_Hurt: Crocomire_Hurt(); return;
            case Fn.Crocomire_Init: Crocomire_Init(); return;
            case Fn.Crocomire_Main: Crocomire_Main(); return;
            case Fn.nullsub_34: return;
            case Fn.Crocomire_Powerbomb: Crocomire_Powerbomb(); return;
            case Fn.CrocomireTongue_Init: CrocomireTongue_Init(); return;
            case Fn.CrocomireTongue_Main: CrocomireTongue_Main(); return;
            case Fn.Enemy_GrappleReact_NoInteract_A5: Enemy_GrappleReact_NoInteract_A5(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A5: Enemy_GrappleReact_CancelBeam_A5(); return;
            case Fn.Enemy_NormalTouchAI_A5: Enemy_NormalTouchAI_A5(); return;
            case Fn.Enemy_NormalShotAI_A5: Enemy_NormalShotAI_A5(); return;
            case Fn.Enemy_NormalFrozenAI_A5: Enemy_NormalFrozenAI_A5(); return;
            case Fn.nullsub_170_A5: return;
            case Fn.Draygon_Init: Draygon_Init(); return;
            case Fn.Draygon_Main: Draygon_Main(); return;
            case Fn.Draygon_Hurt: Draygon_Hurt(); return;
            case Fn.Draygon_Touch: Draygon_Touch(); return;
            case Fn.Draygon_Shot: Draygon_Shot(); return;
            case Fn.Draygon_Powerbomb: Draygon_Powerbomb(); return;
            case Fn.DraygonsEye_Init: DraygonsEye_Init(); return;
            case Fn.DraygonsEye_Main: DraygonsEye_Main(); return;
            case Fn.DraygonsTail_Init: DraygonsTail_Init(); return;
            case Fn.nullsub_37: return;
            case Fn.DraygonsArms_Init: DraygonsArms_Init(); return;
            case Fn.nullsub_38: return;
            case Fn.SporeSpawn_Init: SporeSpawn_Init(); return;
            case Fn.SporeSpawn_Main: SporeSpawn_Main(); return;
            case Fn.SporeSpawn_Shot: SporeSpawn_Shot(); return;
            case Fn.SporeSpawn_Touch: SporeSpawn_Touch(); return;
            case Fn.nullsub_39: return;
            case Fn.Enemy_GrappleReact_NoInteract_A6: Enemy_GrappleReact_NoInteract_A6(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A6: Enemy_GrappleReact_CancelBeam_A6(); return;
            case Fn.Enemy_NormalTouchAI_A6: Enemy_NormalTouchAI_A6(); return;
            case Fn.Enemy_NormalShotAI_A6: Enemy_NormalShotAI_A6(); return;
            case Fn.Enemy_NormalFrozenAI_A6: Enemy_NormalFrozenAI_A6(); return;
            case Fn.nullsub_170_A6: return;
            case Fn.Boulder_Init: Boulder_Init(); return;
            case Fn.Boulder_Main: Boulder_Main(); return;
            case Fn.SpikeyPlatform_Init: SpikeyPlatform_Init(); return;
            case Fn.SpikeyPlatform2ndEnemy_Init: SpikeyPlatform2ndEnemy_Init(); return;
            case Fn.SpikeyPlatform2ndEnemy_Main: SpikeyPlatform2ndEnemy_Main(); return;
            case Fn.SpikeyPlatform_Main: SpikeyPlatform_Main(); return;
            case Fn.FireGeyser_Init: FireGeyser_Init(); return;
            case Fn.FireGeyser_Main: FireGeyser_Main(); return;
            case Fn.NuclearWaffle_Init: NuclearWaffle_Init(); return;
            case Fn.NuclearWaffle_Main: NuclearWaffle_Main(); return;
            case Fn.FakeKraid_Init: FakeKraid_Init(); return;
            case Fn.FakeKraid_Main: FakeKraid_Main(); return;
            case Fn.FakeKraid_Touch: FakeKraid_Touch(); return;
            case Fn.FakeKraid_Shot: FakeKraid_Shot(); return;
            case Fn.CeresRidley_Init: CeresRidley_Init(); return;
            case Fn.CeresRidley_Main: CeresRidley_Main(); return;
            case Fn.CeresRidley_Hurt: CeresRidley_Hurt(); return;
            case Fn.Ridley_Main: Ridley_Main(); return;
            case Fn.Ridley_Func_2: Ridley_Func_2(); return;
            case Fn.Ridley_Hurt: Ridley_Hurt(); return;
            case Fn.RidleysExplosion_Init: RidleysExplosion_Init(); return;
            case Fn.RidleysExplosion_Main: RidleysExplosion_Main(); return;
            case Fn.Ridley_Shot: Ridley_Shot(); return;
            case Fn.Ridley_Powerbomb: Ridley_Powerbomb(); return;
            case Fn.CeresSteam_Init: CeresSteam_Init(); return;
            case Fn.CeresSteam_Main: CeresSteam_Main(); return;
            case Fn.CeresSteam_Touch: CeresSteam_Touch(); return;
            case Fn.CeresDoor_Init: CeresDoor_Init(); return;
            case Fn.CeresDoor_Main: CeresDoor_Main(); return;
            case Fn.nullsub_41: return;
            case Fn.Zebetites_Init: Zebetites_Init(); return;
            case Fn.Zebetites_Main: Zebetites_Main(); return;
            case Fn.Zebetites_Touch: Zebetites_Touch(); return;
            case Fn.Zebetites_Shot: Zebetites_Shot(); return;
            case Fn.Enemy_GrappleReact_NoInteract_A7: Enemy_GrappleReact_NoInteract_A7(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A7: Enemy_GrappleReact_CancelBeam_A7(); return;
            case Fn.Enemy_NormalShotAI_A7: Enemy_NormalShotAI_A7(); return;
            case Fn.Enemy_NormalPowerBombAI_SkipDeathAnim_A7: Enemy_NormalPowerBombAI_SkipDeathAnim_A7(); return;
            case Fn.Enemy_NormalFrozenAI_A7: Enemy_NormalFrozenAI_A7(); return;
            case Fn.nullsub_170_A7: return;
            case Fn.nullsub_44: return;
            case Fn.KraidsArm_Touch: KraidsArm_Touch(); return;
            case Fn.Kraid_Touch: Kraid_Touch(); return;
            case Fn.nullsub_43: return;
            case Fn.Kraid_Init: Kraid_Init(); return;
            case Fn.KraidsArm_Init: KraidsArm_Init(); return;
            case Fn.KraidsTopLint_Init: KraidsTopLint_Init(); return;
            case Fn.KraidsMiddleLint_Init: KraidsMiddleLint_Init(); return;
            case Fn.KraidsBottomLint_Init: KraidsBottomLint_Init(); return;
            case Fn.KraidsFoot_Init: KraidsFoot_Init(); return;
            case Fn.Kraid_Main: Kraid_Main(); return;
            case Fn.KraidsArm_Main: KraidsArm_Main(); return;
            case Fn.KraidsTopLint_Main: KraidsTopLint_Main(); return;
            case Fn.KraidsMiddleLint_Main: KraidsMiddleLint_Main(); return;
            case Fn.KraidsBottomLint_Main: KraidsBottomLint_Main(); return;
            case Fn.KraidsFoot_Main: KraidsFoot_Main(); return;
            case Fn.KraidsGoodFingernail_Touch: KraidsGoodFingernail_Touch(); return;
            case Fn.KraidsBadFingernail_Touch: KraidsBadFingernail_Touch(); return;
            case Fn.KraidsGoodFingernail_Init: KraidsGoodFingernail_Init(); return;
            case Fn.KraidsBadFingernail_Init: KraidsBadFingernail_Init(); return;
            case Fn.KraidsGoodFingernail_Main: KraidsGoodFingernail_Main(); return;
            case Fn.KraidsBadFingernail_Main: KraidsBadFingernail_Main(); return;
            case Fn.Phantoon_Init: Phantoon_Init(); return;
            case Fn.Phantoon2_Init: Phantoon2_Init(); return;
            case Fn.Phantoon_Main: Phantoon_Main(); return;
            case Fn.Phantoon_Hurt: Phantoon_Hurt(); return;
            case Fn.Phantoon_Touch: Phantoon_Touch(); return;
            case Fn.nullsub_358: return;
            case Fn.Phantoon_Shot: Phantoon_Shot(); return;
            case Fn.nullsub_45: return;
            case Fn.Etecoon_Init: Etecoon_Init(); return;
            case Fn.Etecoon_Main: Etecoon_Main(); return;
            case Fn.Dachora_Init: Dachora_Init(); return;
            case Fn.Dachora_Main: Dachora_Main(); return;
            case Fn.Enemy_GrappleReact_NoInteract_A8: Enemy_GrappleReact_NoInteract_A8(); return;
            case Fn.Enemy_GrappleReact_KillEnemy_A8: Enemy_GrappleReact_KillEnemy_A8(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A8: Enemy_GrappleReact_CancelBeam_A8(); return;
            case Fn.Enemy_GrappleReact_SamusLatchesNoInvinc_A8: Enemy_GrappleReact_SamusLatchesNoInvinc_A8(); return;
            case Fn.Enemy_GrappleReact_HurtSamus_A8: Enemy_GrappleReact_HurtSamus_A8(); return;
            case Fn.Enemy_NormalTouchAI_A8: Enemy_NormalTouchAI_A8(); return;
            case Fn.Enemy_NormalShotAI_A8: Enemy_NormalShotAI_A8(); return;
            case Fn.Enemy_NormalFrozenAI_A8: Enemy_NormalFrozenAI_A8(); return;
            case Fn.nullsub_170_A8: return;
            case Fn.MiniDraygon_Init: MiniDraygon_Init(); return;
            case Fn.EvirProjectile_Init: EvirProjectile_Init(); return;
            case Fn.MiniDraygon_Main: MiniDraygon_Main(); return;
            case Fn.EvirProjectile_Main: EvirProjectile_Main(); return;
            case Fn.MiniDraygon_Touch: MiniDraygon_Touch(); return;
            case Fn.MiniDraygon_Powerbomb: MiniDraygon_Powerbomb(); return;
            case Fn.MiniDraygon_Shot: MiniDraygon_Shot(); return;
            case Fn.MorphBallEye_Init: MorphBallEye_Init(); return;
            case Fn.MorphBallEye_Main: MorphBallEye_Main(); return;
            case Fn.Fune_Init: Fune_Init(); return;
            case Fn.Fune_Main: Fune_Main(); return;
            case Fn.WreckedShipGhost_Init: WreckedShipGhost_Init(); return;
            case Fn.WreckedShipGhost_Main: WreckedShipGhost_Main(); return;
            case Fn.YappingMaw_Init: YappingMaw_Init(); return;
            case Fn.YappingMaw_Main: YappingMaw_Main(); return;
            case Fn.YappingMaw_Touch: YappingMaw_Touch(); return;
            case Fn.YappingMaw_Shot: YappingMaw_Shot(); return;
            case Fn.YappingMaw_Frozen: YappingMaw_Frozen(); return;
            case Fn.Kago_Init: Kago_Init(); return;
            case Fn.Kago_Main: Kago_Main(); return;
            case Fn.Kago_Shot: Kago_Shot(); return;
            case Fn.NorfairLavaMan_Init: NorfairLavaMan_Init(); return;
            case Fn.NorfairLavaMan_Main: NorfairLavaMan_Main(); return;
            case Fn.NorfairLavaMan_Powerbomb: NorfairLavaMan_Powerbomb(); return;
            case Fn.NorfairLavaMan_Touch: NorfairLavaMan_Touch(); return;
            case Fn.NorfairLavaMan_Shot: NorfairLavaMan_Shot(); return;
            case Fn.Beetom_Init: Beetom_Init(); return;
            case Fn.Beetom_Main: Beetom_Main(); return;
            case Fn.Beetom_Touch: Beetom_Touch(); return;
            case Fn.Beetom_Shot: Beetom_Shot(); return;
            case Fn.MaridiaFloater_Init: MaridiaFloater_Init(); return;
            case Fn.MaridiaFloater_Main: MaridiaFloater_Main(); return;
            case Fn.MaridiaFloater_Touch: MaridiaFloater_Touch(); return;
            case Fn.MaridiaFloater_Shot: MaridiaFloater_Shot(); return;
            case Fn.MaridiaFloater_Powerbomb: MaridiaFloater_Powerbomb(); return;
            case Fn.WreckedShipRobot_Init: WreckedShipRobot_Init(); return;
            case Fn.WreckedShipRobotDeactivated_Init: WreckedShipRobotDeactivated_Init(); return;
            case Fn.WreckedShipRobot_Main: WreckedShipRobot_Main(); return;
            case Fn.nullsub_342: return;
            case Fn.WreckedShipRobotDeactivated_Touch: WreckedShipRobotDeactivated_Touch(); return;
            case Fn.WreckedShipRobotDeactivated_Shot: WreckedShipRobotDeactivated_Shot(); return;
            case Fn.WreckedShipRobot_Shot: WreckedShipRobot_Shot(); return;
            case Fn.MaridiaPuffer_Init: MaridiaPuffer_Init(); return;
            case Fn.MaridiaPuffer_Main: MaridiaPuffer_Main(); return;
            case Fn.MaridiaPuffer_Shot: MaridiaPuffer_Shot(); return;
            case Fn.WalkingLavaSeahorse_Init: WalkingLavaSeahorse_Init(); return;
            case Fn.WalkingLavaSeahorse_Main: WalkingLavaSeahorse_Main(); return;
            case Fn.WreckedShipOrbs_Init: WreckedShipOrbs_Init(); return;
            case Fn.WreckedShipOrbs_Main: WreckedShipOrbs_Main(); return;
            case Fn.WreckedShipSpark_Init: WreckedShipSpark_Init(); return;
            case Fn.WreckedShipSpark_Main: WreckedShipSpark_Main(); return;
            case Fn.WreckedShipSpark_Shot: WreckedShipSpark_Shot(); return;
            case Fn.BlueBrinstarFaceBlock_Init: BlueBrinstarFaceBlock_Init(); return;
            case Fn.BlueBrinstarFaceBlock_Main: BlueBrinstarFaceBlock_Main(); return;
            case Fn.BlueBrinstarFaceBlock_Shot: BlueBrinstarFaceBlock_Shot(); return;
            case Fn.KiHunter_Init: KiHunter_Init(); return;
            case Fn.KiHunterWings_Init: KiHunterWings_Init(); return;
            case Fn.KiHunter_Main: KiHunter_Main(); return;
            case Fn.KiHunterWings_Main: KiHunterWings_Main(); return;
            case Fn.KiHunter_Shot: KiHunter_Shot(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_A9: Enemy_GrappleReact_CancelBeam_A9(); return;
            case Fn.Enemy_NormalFrozenAI_A9: Enemy_NormalFrozenAI_A9(); return;
            case Fn.nullsub_170_A9: return;
            case Fn.MotherBrainsBody_Init: MotherBrainsBody_Init(); return;
            case Fn.MotherBrainsBrain_Init: MotherBrainsBrain_Init(); return;
            case Fn.MotherBrainsBody_Hurt: MotherBrainsBody_Hurt(); return;
            case Fn.MotherBrainsBody_Powerbomb: MotherBrainsBody_Powerbomb(); return;
            case Fn.MotherBrainsBrain_Hurt: MotherBrainsBrain_Hurt(); return;
            case Fn.MotherBrainsTubesFalling_Init: MotherBrainsTubesFalling_Init(); return;
            case Fn.MotherBrainsTubesFalling_Main: MotherBrainsTubesFalling_Main(cur_enemy_index); return;
            case Fn.MotherBrainsBody_Shot: MotherBrainsBody_Shot(); return;
            case Fn.MotherBrainsBrain_Shot: MotherBrainsBrain_Shot(); return;
            case Fn.nullsub_47: return;
            case Fn.MotherBrainsBrain_Touch: MotherBrainsBrain_Touch(); return;
            case Fn.ShitroidInCutscene_Init: ShitroidInCutscene_Init(); return;
            case Fn.ShitroidInCutscene_Main: ShitroidInCutscene_Main(); return;
            case Fn.ShitroidInCutscene_Touch: ShitroidInCutscene_Touch(); return;
            case Fn.DeadTorizo_Init: DeadTorizo_Init(); return;
            case Fn.DeadTorizo_Main: DeadTorizo_Main(); return;
            case Fn.DeadTorizo_Powerbomb: DeadTorizo_Powerbomb(); return;
            case Fn.DeadTorizo_Shot: DeadTorizo_Shot(); return;
            case Fn.DeadSidehopper_Init: DeadSidehopper_Init(); return;
            case Fn.DeadZoomer_Init: DeadZoomer_Init(); return;
            case Fn.DeadRipper_Init: DeadRipper_Init(); return;
            case Fn.DeadSkree_Init: DeadSkree_Init(); return;
            case Fn.DeadSidehopper_Powerbomb: DeadSidehopper_Powerbomb(); return;
            case Fn.DeadSidehopper_Main: DeadSidehopper_Main(); return;
            case Fn.DeadZoomer_Powerbomb: DeadZoomer_Powerbomb(); return;
            case Fn.DeadZoomer_Shot: DeadZoomer_Shot(); return;
            case Fn.DeadRipper_Powerbomb: DeadRipper_Powerbomb(); return;
            case Fn.DeadRipper_Shot: DeadRipper_Shot(); return;
            case Fn.DeadSkree_Powerbomb: DeadSkree_Powerbomb(); return;
            case Fn.DeadSkree_Shot: DeadSkree_Shot(); return;
            case Fn.DeadSidehopper_Shot: DeadSidehopper_Shot(); return;
            case Fn.DeadSidehopper_Touch: DeadSidehopper_Touch(); return;
            case Fn.Shitroid_Init: Shitroid_Init(); return;
            case Fn.Shitroid_Powerbomb: Shitroid_Powerbomb(); return;
            case Fn.Shitroid_Main: Shitroid_Main(); return;
            case Fn.Shitroid_Touch: Shitroid_Touch(); return;
            case Fn.Shitroid_Shot: Shitroid_Shot(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_AA: Enemy_GrappleReact_CancelBeam_AA(); return;
            case Fn.Enemy_NormalFrozenAI_AA: Enemy_NormalFrozenAI_AA(); return;
            case Fn.nullsub_170_AA: return;
            case Fn.Torizo_Hurt: Torizo_Hurt(); return;
            case Fn.Torizo_Main: Torizo_Main(); return;
            case Fn.Torizo_Init: Torizo_Init(); return;
            case Fn.GoldTorizo_Touch: GoldTorizo_Touch(); return;
            case Fn.Torizo_Shot: Torizo_Shot(); return;
            case Fn.GoldTorizo_Main: GoldTorizo_Main(); return;
            case Fn.GoldTorizo_Hurt: GoldTorizo_Hurt(); return;
            case Fn.GoldTorizo_Shot: GoldTorizo_Shot(); return;
            case Fn.nullsub_49: return;
            case Fn.TourianEntranceStatue_Init: TourianEntranceStatue_Init(); return;
            case Fn.Shaktool_Hurt: Shaktool_Hurt(); return;
            case Fn.Shaktool_Init: Shaktool_Init(); return;
            case Fn.Shaktool_Touch: Shaktool_Touch(); return;
            case Fn.Shaktool_Shot: Shaktool_Shot(); return;
            case Fn.N00bTubeCracks_Init: N00bTubeCracks_Init(); return;
            case Fn.ChozoStatue_Init: ChozoStatue_Init(); return;
            case Fn.ChozoStatue_Main: ChozoStatue_Main(); return;
            case Fn.nullsub_51: return;
            case Fn.nullsub_52: return;
            case Fn.Enemy_GrappleReact_CancelBeam_B2: Enemy_GrappleReact_CancelBeam_B2(); return;
            case Fn.Enemy_NormalFrozenAI_B2: Enemy_NormalFrozenAI_B2(); return;
            case Fn.nullsub_170_B2: return;
            case Fn.WalkingSpacePirates_Powerbomb: WalkingSpacePirates_Powerbomb(); return;
            case Fn.WalkingSpacePirates_Touch: WalkingSpacePirates_Touch(); return;
            case Fn.WalkingSpacePirates_Shot: WalkingSpacePirates_Shot(); return;
            case Fn.WallSpacePirates_Init: WallSpacePirates_Init(); return;
            case Fn.WallSpacePirates_Main: WallSpacePirates_Main(); return;
            case Fn.NinjaSpacePirates_Init: NinjaSpacePirates_Init(); return;
            case Fn.NinjaSpacePirates_Main: NinjaSpacePirates_Main(); return;
            case Fn.WalkingSpacePirates_Init: WalkingSpacePirates_Init(); return;
            case Fn.WalkingSpacePirates_Main: WalkingSpacePirates_Main(); return;
            case Fn.Enemy_GrappleReact_NoInteract_B3: Enemy_GrappleReact_NoInteract_B3(); return;
            case Fn.Enemy_GrappleReact_KillEnemy_B3: Enemy_GrappleReact_KillEnemy_B3(); return;
            case Fn.Enemy_GrappleReact_CancelBeam_B3: Enemy_GrappleReact_CancelBeam_B3(); return;
            case Fn.Enemy_NormalTouchAI_B3: Enemy_NormalTouchAI_B3(); return;
            case Fn.Enemy_NormalShotAI_B3: Enemy_NormalShotAI_B3(); return;
            case Fn.Enemy_NormalFrozenAI_B3: Enemy_NormalFrozenAI_B3(); return;
            case Fn.nullsub_170_B3: return;
            case Fn.UnusedSpinningTurtleEye_Init: UnusedSpinningTurtleEye_Init(); return;
            case Fn.UnusedSpinningTurtleEye_Main: UnusedSpinningTurtleEye_Main(); return;
            case Fn.BrinstarPipeBug_Init: BrinstarPipeBug_Init(); return;
            case Fn.BrinstarPipeBug_Main: BrinstarPipeBug_Main(); return;
            case Fn.NorfairPipeBug_Init: NorfairPipeBug_Init(); return;
            case Fn.NorfairPipeBug_Main: NorfairPipeBug_Main(); return;
            case Fn.BrinstarYellowPipeBug_Init: BrinstarYellowPipeBug_Init(); return;
            case Fn.BrinstarYellowPipeBug_Main: BrinstarYellowPipeBug_Main(); return;
            case Fn.Botwoon_Init: Botwoon_Init(); return;
            case Fn.Botwoon_Main: Botwoon_Main(); return;
            case Fn.Botwoon_Touch: Botwoon_Touch(); return;
            case Fn.Botwoon_Shot: Botwoon_Shot(); return;
            case Fn.Botwoon_Powerbomb: Botwoon_Powerbomb(); return;
            case Fn.EscapeEtecoon_Main: EscapeEtecoon_Main(); return;
            case Fn.EscapeEtecoon_Init: EscapeEtecoon_Init(); return;
            case Fn.EscapeDachora_Init: EscapeDachora_Init(); return;
            case Fn.nullsub_54: return;
            case Fn.Enemy_NormalPowerBombAI_A0:
            case Fn.Enemy_NormalPowerBombAI_A2:
            case Fn.Enemy_NormalPowerBombAI_A3:
            case Fn.Enemy_NormalPowerBombAI_A4:
            case Fn.Enemy_NormalPowerBombAI_A5:
            case Fn.Enemy_NormalPowerBombAI_A6:
            case Fn.Enemy_NormalPowerBombAI_A7:
            case Fn.Enemy_NormalPowerBombAI_A8:
            case Fn.Enemy_NormalPowerBombAI_A9:
            case Fn.Enemy_NormalPowerBombAI_AA:
            case Fn.Enemy_NormalPowerBombAI_B2:
            case Fn.Enemy_NormalPowerBombAI_B3: NormalEnemyPowerBombAi(); return;
            default: Unreachable(); break;
        }
    }

    public static void CallEnemyPreInstr(uint ea)
    {
        ushort k = cur_enemy_index;
        switch (ea)
        {
            case Fn.nullsub_171: return;
            case Fn.nullsub_171_A2: return;
            case Fn.MiniCrocomire_PreInstr5: MiniCrocomire_PreInstr5(k); return;
            case Fn.MiniCrocomire_PreInstr6: MiniCrocomire_PreInstr6(k); return;
            case Fn.nullsub_175: return;
            case Fn.SpikeShootingPlant_2: SpikeShootingPlant_2(k); return;
            case Fn.SpikeShootingPlant_3: SpikeShootingPlant_3(k); return;
            case Fn.nullsub_182: return;
            case Fn.nullsub_187: return;
            case Fn.GunshipTop_3: GunshipTop_3(k); return;
            case Fn.GunshipTop_4: GunshipTop_4(k); return;
            case Fn.GunshipTop_5: GunshipTop_5(k); return;
            case Fn.GunshipTop_6: GunshipTop_6(k); return;
            case Fn.GunshipTop_7: GunshipTop_7(k); return;
            case Fn.GunshipTop_8: GunshipTop_8(k); return;
            case Fn.GunshipTop_9: GunshipTop_9(k); return;
            case Fn.GunshipTop_10: GunshipTop_10(k); return;
            case Fn.GunshipTop_11: GunshipTop_11(k); return;
            case Fn.GunshipTop_12: GunshipTop_12(k); return;
            case Fn.GunshipTop_13: GunshipTop_13(k); return;
            case Fn.GunshipTop_14: GunshipTop_14(k); return;
            case Fn.GunshipTop_15: GunshipTop_15(k); return;
            case Fn.GunshipTop_16: GunshipTop_16(k); return;
            case Fn.GunshipTop_17: GunshipTop_17(k); return;
            case Fn.GunshipTop_18: GunshipTop_18(k); return;
            case Fn.GunshipTop_19: GunshipTop_19(k); return;
            case Fn.GunshipTop_20: GunshipTop_20(k); return;
            case Fn.GunshipTop_21: GunshipTop_21(k); return;
            case Fn.Flies_4: Flies_4(k); return;
            case Fn.Flies_5: Flies_5(k); return;
            case Fn.Flies_6: Flies_6(k); return;
            case Fn.Flies_7: Flies_7(k); return;
            case Fn.NorfairLavajumpingEnemy_Func_1: NorfairLavajumpingEnemy_Func_1(k); return;
            case Fn.NorfairLavajumpingEnemy_Func_2: NorfairLavajumpingEnemy_Func_2(k); return;
            case Fn.NorfairLavajumpingEnemy_Func_3: NorfairLavajumpingEnemy_Func_3(k); return;
            case Fn.NorfairLavajumpingEnemy_Func_4: NorfairLavajumpingEnemy_Func_4(k); return;
            case Fn.NorfairLavajumpingEnemy_Func_5: NorfairLavajumpingEnemy_Func_5(k); return;
            case Fn.NorfairRio_Func_1: NorfairRio_Func_1(k); return;
            case Fn.NorfairRio_Func_2: NorfairRio_Func_2(k); return;
            case Fn.NorfairRio_Func_3: NorfairRio_Func_3(k); return;
            case Fn.NorfairRio_Func_4: NorfairRio_Func_4(k); return;
            case Fn.NorfairRio_Func_5: NorfairRio_Func_5(k); return;
            case Fn.NorfairRio_Func_6: NorfairRio_Func_6(k); return;
            case Fn.LowerNorfairRio_Func_1: LowerNorfairRio_Func_1(k); return;
            case Fn.LowerNorfairRio_Func_2: LowerNorfairRio_Func_2(k); return;
            case Fn.LowerNorfairRio_Func_3: LowerNorfairRio_Func_3(k); return;
            case Fn.LowerNorfairRio_Func_4: LowerNorfairRio_Func_4(k); return;
            case Fn.LowerNorfairRio_Func_5: LowerNorfairRio_Func_5(k); return;
            case Fn.LowerNorfairRio_Func_6: LowerNorfairRio_Func_6(k); return;
            case Fn.MaridiaLargeSnail_Func_7: MaridiaLargeSnail_Func_7(k); return;
            case Fn.MaridiaLargeSnail_Func_8: MaridiaLargeSnail_Func_8(k); return;
            case Fn.LavaSeahorse_Func_1: LavaSeahorse_Func_1(k); return;
            case Fn.LavaSeahorse_Func_2: LavaSeahorse_Func_2(k); return;
            case Fn.LavaSeahorse_Func_3: LavaSeahorse_Func_3(k); return;
            case Fn.LavaSeahorse_Func_4: LavaSeahorse_Func_4(k); return;
            case Fn.LavaSeahorse_Func_5: LavaSeahorse_Func_5(k); return;
            case Fn.nullsub_196: return;
            case Fn.Bang_Func_6: Bang_Func_6(k); return;
            case Fn.Bang_Func_7: Bang_Func_7(k); return;
            case Fn.Bang_Func_8: Bang_Func_8(k); return;
            case Fn.Bang_Func_10: Bang_Func_10(k); return;
            case Fn.Bang_Func_11: Bang_Func_11(k); return;
            case Fn.nullsub_215: return;
            case Fn.MaridiaSnail_Func_15: MaridiaSnail_Func_15(k); return;
            case Fn.nullsub_343: return;
            case Fn.WreckedShipOrangeZoomer_Func_2: WreckedShipOrangeZoomer_Func_2(k); return;
            case Fn.nullsub_304: return;
            case Fn.FireZoomer_Func_1: FireZoomer_Func_1(k); return;
            case Fn.FireZoomer_Func_2: FireZoomer_Func_2(k); return;
            case Fn.FireZoomer_Func_3: FireZoomer_Func_3(k); return;
            case Fn.nullsub_237: return;
            case Fn.Phantoon_Spawn8FireballsInCircleAtStart: Phantoon_Spawn8FireballsInCircleAtStart(k); return;
            case Fn.Phantoon_WaitBetweenSpawningAndSpinningFireballs: Phantoon_WaitBetweenSpawningAndSpinningFireballs(k); return;
            case Fn.Phantoon_SpawnFireballsBeforeFight: Phantoon_SpawnFireballsBeforeFight(k); return;
            case Fn.Phantoon_WavyFadeIn: Phantoon_WavyFadeIn(k); return;
            case Fn.Phantoon_PickPatternForRound1: Phantoon_PickPatternForRound1(k); return;
            case Fn.Phantoon_MovePhantoonInFigure8ThenOpenEye: Phantoon_MovePhantoonInFigure8ThenOpenEye(k); return;
            case Fn.Phantoon_EyeFollowsSamusUntilTimerRunsOut: Phantoon_EyeFollowsSamusUntilTimerRunsOut(k); return;
            case Fn.Phantoon_BecomesSolidAndBodyVuln: Phantoon_BecomesSolidAndBodyVuln(k); return;
            case Fn.Phantoon_IsSwooping: Phantoon_IsSwooping(k); return;
            case Fn.Phantoon_FadeoutWithSwoop: Phantoon_FadeoutWithSwoop(k); return;
            case Fn.Phantoon_WaitAfterFadeOut: Phantoon_WaitAfterFadeOut(k); return;
            case Fn.Phantoon_MoveLeftOrRightAndPickEyeOpenPatt: Phantoon_MoveLeftOrRightAndPickEyeOpenPatt(k); return;
            case Fn.Phantoon_FadeInBeforeFigure8: Phantoon_FadeInBeforeFigure8(k); return;
            case Fn.Phantoon_BecomeSolidAfterRainingFireballs: Phantoon_BecomeSolidAfterRainingFireballs(k); return;
            case Fn.Phantoon_FadeInDuringFireballRain: Phantoon_FadeInDuringFireballRain(k); return;
            case Fn.Phantoon_FollowSamusWithEyeDuringFireballRain: Phantoon_FollowSamusWithEyeDuringFireballRain(k); return;
            case Fn.Phantoon_FadeOutDuringFireballRain: Phantoon_FadeOutDuringFireballRain(k); return;
            case Fn.Phantoon_SpawnRainingFireballs: Phantoon_SpawnRainingFireballs(k); return;
            case Fn.Phantoon_FadeOutBeforeFirstFireballRain: Phantoon_FadeOutBeforeFirstFireballRain(k); return;
            case Fn.Phantoon_FadeOutBeforeEnrage: Phantoon_FadeOutBeforeEnrage(k); return;
            case Fn.Phantoon_MoveEnragedPhantoonToTopCenter: Phantoon_MoveEnragedPhantoonToTopCenter(k); return;
            case Fn.Phantoon_FadeInEnragedPhantoon: Phantoon_FadeInEnragedPhantoon(k); return;
            case Fn.Phantoon_Enraged: Phantoon_Enraged(k); return;
            case Fn.Phantoon_FadeoutAfterEnrage: Phantoon_FadeoutAfterEnrage(k); return;
            case Fn.Phantoon_CompleteSwoopAfterFatalShot: Phantoon_CompleteSwoopAfterFatalShot(k); return;
            case Fn.Phantoon_DyingPhantoonFadeInOut: Phantoon_DyingPhantoonFadeInOut(k); return;
            case Fn.Phantoon_DyingPhantoonExplosions: Phantoon_DyingPhantoonExplosions(k); return;
            case Fn.Phantoon_WavyDyingPhantoonAndCry: Phantoon_WavyDyingPhantoonAndCry(k); return;
            case Fn.Phantoon_DyingFadeOut: Phantoon_DyingFadeOut(k); return;
            case Fn.Phantoon_AlmostDead: Phantoon_AlmostDead(k); return;
            case Fn.Phantoon_Dead: Phantoon_Dead(k); return;
            case Fn.Etecoon_Func_4: Etecoon_Func_4(k); return;
            case Fn.Etecoon_Func_5: Etecoon_Func_5(k); return;
            case Fn.Etecoon_Func_6: Etecoon_Func_6(k); return;
            case Fn.Etecoon_Func_7: Etecoon_Func_7(k); return;
            case Fn.Etecoon_Func_8: Etecoon_Func_8(k); return;
            case Fn.Etecoon_Func_9: Etecoon_Func_9(k); return;
            case Fn.Etecoon_Func_10: Etecoon_Func_10(k); return;
            case Fn.Etecoon_Func_11: Etecoon_Func_11(k); return;
            case Fn.Etecoon_Func_12: Etecoon_Func_12(k); return;
            case Fn.Etecoon_Func_16: Etecoon_Func_16(k); return;
            case Fn.Etecoon_Func_17: Etecoon_Func_17(k); return;
            case Fn.Etecoon_Func_18: Etecoon_Func_18(k); return;
            case Fn.Etecoon_Func_19: Etecoon_Func_19(k); return;
            case Fn.Etecoon_Func_20: Etecoon_Func_20(k); return;
            case Fn.Etecoon_Func_21: Etecoon_Func_21(k); return;
            case Fn.Etecoon_Func_22: Etecoon_Func_22(k); return;
            case Fn.Etecoon_Func_23: Etecoon_Func_23(k); return;
            case Fn.Etecoon_Func_24: Etecoon_Func_24(k); return;
            case Fn.Etecoon_Func_25: Etecoon_Func_25(k); return;
            case Fn.Etecoon_Func_26: Etecoon_Func_26(k); return;
            case Fn.Dachora_Func_2: Dachora_Func_2(k); return;
            case Fn.Dachora_Func_3: Dachora_Func_3(k); return;
            case Fn.Dachora_Func_4: Dachora_Func_4(k); return;
            case Fn.Dachora_Func_5: Dachora_Func_5(k); return;
            case Fn.Dachora_Func_7: Dachora_Func_7(k); return;
            case Fn.Dachora_Func_8: Dachora_Func_8(k); return;
            case Fn.Dachora_Func_11: Dachora_Func_11(k); return;
            case Fn.Dachora_Func_12: Dachora_Func_12(k); return;
            case Fn.MorphBallEye_Func_1: MorphBallEye_Func_1(k); return;
            case Fn.MorphBallEye_Func_2: MorphBallEye_Func_2(k); return;
            case Fn.MorphBallEye_Func_3: MorphBallEye_Func_3(k); return;
            case Fn.MorphBallEye_Func_4: MorphBallEye_Func_4(k); return;
            case Fn.nullsub_244: return;
            case Fn.NorfairLavaMan_Func_7: NorfairLavaMan_Func_7(k); return;
            case Fn.NorfairLavaMan_Func_8: NorfairLavaMan_Func_8(k); return;
            case Fn.sub_A8B193: sub_A8B193(k); return;
            case Fn.NorfairLavaMan_Func_9: NorfairLavaMan_Func_9(k); return;
            case Fn.NorfairLavaMan_Func_10: NorfairLavaMan_Func_10(k); return;
            case Fn.NorfairLavaMan_Func_11: NorfairLavaMan_Func_11(k); return;
            case Fn.sub_A8B291: sub_A8B291(k); return;
            case Fn.NorfairLavaMan_Func_13: NorfairLavaMan_Func_13(); return;
            case Fn.NorfairLavaMan_Func_15: NorfairLavaMan_Func_15(k); return;
            case Fn.NorfairLavaMan_Func_16: NorfairLavaMan_Func_16(k); return;
            case Fn.NorfairLavaMan_Func_17: NorfairLavaMan_Func_17(k); return;
            case Fn.NorfairLavaMan_Func_18: NorfairLavaMan_Func_18(k); return;
            case Fn.MaridiaFloater_Func_3: MaridiaFloater_Func_3(k); return;
            case Fn.MaridiaFloater_Func_4: MaridiaFloater_Func_4(k); return;
            case Fn.MaridiaFloater_Func_5: MaridiaFloater_Func_5(k); return;
            case Fn.MaridiaFloater_Func_6: MaridiaFloater_Func_6(k); return;
            case Fn.MaridiaFloater_Func_7: MaridiaFloater_Func_7(k); return;
            case Fn.MaridiaFloater_Func_8: MaridiaFloater_Func_8(k); return;
            case Fn.MaridiaFloater_Func_9: MaridiaFloater_Func_9(k); return;
            case Fn.MaridiaFloater_Func_10: MaridiaFloater_Func_10(k); return;
            case Fn.MaridiaFloater_Func_11: MaridiaFloater_Func_11(k); return;
            case Fn.nullsub_256: return;
            case Fn.MaridiaFloater_Func_12: MaridiaFloater_Func_12(k); return;
            case Fn.MaridiaFloater_Func_13: MaridiaFloater_Func_13(k); return;
            case Fn.nullsub_344: return;
            case Fn.nullsub_274: return;
            case Fn.nullsub_276: return;
            case Fn.nullsub_171_AA: return;
            case Fn.nullsub_171_B3: return;
            case Fn.BrinstarPipeBug_PreInstr_1: BrinstarPipeBug_PreInstr_1(k); return;
            case Fn.BrinstarPipeBug_PreInstr_2: BrinstarPipeBug_PreInstr_2(k); return;
            case Fn.BrinstarPipeBug_PreInstr_3: BrinstarPipeBug_PreInstr_3(k); return;
            case Fn.BrinstarPipeBug_PreInstr_4: BrinstarPipeBug_PreInstr_4(k); return;
            case Fn.BrinstarPipeBug_PreInstr_5: BrinstarPipeBug_PreInstr_5(k); return;
            case Fn.NorfairPipeBug_Func_5: NorfairPipeBug_Func_5(k); return;
            case Fn.Botwoon_Func_26: Botwoon_Func_26(k); return;
            case Fn.Botwoon_Func_27: Botwoon_Func_27(k); return;
            case Fn.Botwoon_Func_28: Botwoon_Func_28(k); return;
            case Fn.Botwoon_Func_29: Botwoon_Func_29(k); return;
            case Fn.Botwoon_Func_30: Botwoon_Func_30(k); return;
            case Fn.Torizo_Func_5: Torizo_Func_5(k); return;
            case Fn.Torizo_Func_6: Torizo_Func_6(k); return;
            case Fn.Torizo_Func_7: Torizo_Func_7(k); return;
            case Fn.Torizo_D5ED: Torizo_D5ED(k); return;
            case Fn.Torizo_D5F1: Torizo_D5F1(k); return;
            case Fn.sub_AAE445: sub_AAE445(k); return;
            case Fn.Shaktool_PreInstr_0: Shaktool_PreInstr_0(k); return;
            case Fn.nullsub_277: return;
            case Fn.EscapeEtecoon_E65C: EscapeEtecoon_E65C(k); return;
            case Fn.EscapeEtecoon_E670: EscapeEtecoon_E670(k); return;
            case Fn.EscapeEtecoon_E680: EscapeEtecoon_E680(k); return;
            case Fn.sub_A3E168: sub_A3E168(k); return;
            case Fn.MaridiaSnail_Func_7: MaridiaSnail_Func_7(k); return;
            case Fn.MaridiaSnail_Func_9: MaridiaSnail_Func_9(k); return;
            case Fn.MaridiaSnail_CFB7: MaridiaSnail_CFB7(k); return;
            case Fn.MaridiaSnail_CFBD: MaridiaSnail_CFBD(k); return;
            case Fn.MaridiaSnail_CFCE: MaridiaSnail_CFCE(k); return;
            case Fn.MaridiaSnail_CFD4: MaridiaSnail_CFD4(k); return;
            case Fn.MaridiaSnail_CFE5: MaridiaSnail_CFE5(k); return;
            case Fn.MaridiaSnail_CFEB: MaridiaSnail_CFEB(k); return;
            case Fn.MaridiaSnail_CFFC: MaridiaSnail_CFFC(k); return;
            case Fn.nullsub_275: return;
            case Fn.Shaktool_DCAC: Shaktool_DCAC(k); return;
            case Fn.Shaktool_DCD7: Shaktool_DCD7(k); return;
            case Fn.Shaktool_DD25: Shaktool_DD25(k); return;
            default: Unreachable(); break;
        }
    }

    public static ushort* CallEnemyInstr(uint ea, ushort k, ushort* j)
    {
        switch (ea)
        {
            case Fn.EnemyInstr_Goto_A2: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_A2: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_A2: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_A2: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_EnableOffScreenProcessing_A2: return EnemyInstr_EnableOffScreenProcessing(k, j);
            case Fn.EnemyInstr_DisableOffScreenProcessing_A2: return EnemyInstr_DisableOffScreenProcessing(k, j);
            case Fn.BouncingGoofball_Instr_88C5: return BouncingGoofball_Instr_88C5(k, j);
            case Fn.BouncingGoofball_Instr_88C6: return BouncingGoofball_Instr_88C6(k, j);
            case Fn.MiniCrocomire_Instr_897E: return MiniCrocomire_Instr_897E(k, j);
            case Fn.MiniCrocomire_Instr_8990: return MiniCrocomire_Instr_8990(k, j);
            case Fn.MiniCrocomire_Instr_899D: return MiniCrocomire_Instr_899D(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_9381: return MaridiaBeybladeTurtle_Instr_9381(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_9412: return MaridiaBeybladeTurtle_Instr_9412(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_9447: return MaridiaBeybladeTurtle_Instr_9447(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_9451: return MaridiaBeybladeTurtle_Instr_9451(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_946B: return MaridiaBeybladeTurtle_Instr_946B(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_9485: return MaridiaBeybladeTurtle_Instr_9485(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_94A1: return MaridiaBeybladeTurtle_Instr_94A1(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_94C7: return MaridiaBeybladeTurtle_Instr_94C7(k, j);
            case Fn.MaridiaBeybladeTurtle_Instr_94D1: return MaridiaBeybladeTurtle_Instr_94D1(k, j);
            case Fn.SpikeShootingPlant_Instr_9F2A: return SpikeShootingPlant_Instr_9F2A(k, j);
            case Fn.SpikeShootingPlant_Instr_A095: return SpikeShootingPlant_Instr_A095(k, j);
            case Fn.SpikeShootingPlant_Instr_A0A7: return SpikeShootingPlant_Instr_A0A7(k, j);
            case Fn.MaridiaSpikeyShell_Instr_A56D: return MaridiaSpikeyShell_Instr_A56D(k, j);
            case Fn.MaridiaSpikeyShell_Instr_A571: return MaridiaSpikeyShell_Instr_A571(k, j);
            case Fn.Rinka_Instr_B9B3: return Rinka_Instr_B9B3(k, j);
            case Fn.Rinka_Instr_B9BD: return Rinka_Instr_B9BD(k, j);
            case Fn.Rinka_Instr_B9C7: return Rinka_Instr_B9C7(k, j);
            case Fn.EnemyInstr_Rio_Instr_1: return EnemyInstr_Rio_Instr_1(k, j);
            case Fn.NorfairLavajumpingEnemy_Instr_BE8E: return NorfairLavajumpingEnemy_Instr_BE8E(k, j);
            case Fn.NorfairRio_Instr_C1C9: return NorfairRio_Instr_C1C9(k, j);
            case Fn.NorfairRio_Instr_C1D4: return NorfairRio_Instr_C1D4(k, j);
            case Fn.NorfairRio_Instr_C1DF: return NorfairRio_Instr_C1DF(k, j);
            case Fn.NorfairRio_Instr_C1EA: return NorfairRio_Instr_C1EA(k, j);
            case Fn.NorfairRio_Instr_C1F5: return NorfairRio_Instr_C1F5(k, j);
            case Fn.NorfairRio_Instr_C200: return NorfairRio_Instr_C200(k, j);
            case Fn.NorfairRio_Instr_C20B: return NorfairRio_Instr_C20B(k, j);
            case Fn.NorfairRio_Instr_C216: return NorfairRio_Instr_C216(k, j);
            case Fn.NorfairRio_Instr_C221: return NorfairRio_Instr_C221(k, j);
            case Fn.NorfairRio_Instr_C22C: return NorfairRio_Instr_C22C(k, j);
            case Fn.NorfairRio_Instr_C237: return NorfairRio_Instr_C237(k, j);
            case Fn.LowerNorfairRio_Instr_C6D2: return LowerNorfairRio_Instr_C6D2(k, j);
            case Fn.LowerNorfairRio_Instr_C6DD: return LowerNorfairRio_Instr_C6DD(k, j);
            case Fn.LowerNorfairRio_Instr_C6E8: return LowerNorfairRio_Instr_C6E8(k, j);
            case Fn.MaridiaLargeSnail_Instr_CB6B: return MaridiaLargeSnail_Instr_CB6B(k, j);
            case Fn.MaridiaLargeSnail_Instr_CCB3: return MaridiaLargeSnail_Instr_CCB3(k, j);
            case Fn.MaridiaLargeSnail_Instr_CCBE: return MaridiaLargeSnail_Instr_CCBE(k, j);
            case Fn.MaridiaLargeSnail_Instr_CCC9: return MaridiaLargeSnail_Instr_CCC9(k, j);
            case Fn.LavaSeahorse_Instr_E5FB: return LavaSeahorse_Instr_E5FB(k, j);
            case Fn.EnemyInstr_Goto_A3: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_Sleep_A3: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_EnableOffScreenProcessing_A3: return EnemyInstr_EnableOffScreenProcessing(k, j);
            case Fn.EnemyInstr_DisableOffScreenProcessing_A3: return EnemyInstr_DisableOffScreenProcessing(k, j);
            case Fn.Waver_Instr_1: return Waver_Instr_1(k, j);
            case Fn.Metalee_Instr_1: return Metalee_Instr_1(k, j);
            case Fn.MaridiaFish_Instr_3: return MaridiaFish_Instr_3(k, j);
            case Fn.MaridiaFish_Instr_1: return MaridiaFish_Instr_1(k, j);
            case Fn.MaridiaFish_Instr_2: return MaridiaFish_Instr_2(k, j);
            case Fn.PlatformThatFallsWithSamus_Instr_3: return PlatformThatFallsWithSamus_Instr_3(k, j);
            case Fn.PlatformThatFallsWithSamus_Instr_4: return PlatformThatFallsWithSamus_Instr_4(k, j);
            case Fn.PlatformThatFallsWithSamus_Instr_1: return PlatformThatFallsWithSamus_Instr_1(k, j);
            case Fn.PlatformThatFallsWithSamus_Instr_2: return PlatformThatFallsWithSamus_Instr_2(k, j);
            case Fn.Sidehopper_Func_1: return Sidehopper_Func_1(k, j);
            case Fn.Sidehopper_Instr_1: return Sidehopper_Instr_1(k, j);
            case Fn.MaridiaRefillCandy_Instr_1: return MaridiaRefillCandy_Instr_1(k, j);
            case Fn.MaridiaRefillCandy_Instr_2: return MaridiaRefillCandy_Instr_2(k, j);
            case Fn.MaridiaRefillCandy_Instr_3: return MaridiaRefillCandy_Instr_3(k, j);
            case Fn.Bang_Instr_1: return Bang_Instr_1(k, j);
            case Fn.Bang_Instr_2: return Bang_Instr_2(k, j);
            case Fn.Skree_Instr_1: return Skree_Instr_1(k, j);
            case Fn.MaridiaSnail_Instr_1: return MaridiaSnail_Instr_1(k, j);
            case Fn.MaridiaSnail_Instr_2: return MaridiaSnail_Instr_2(k, j);
            case Fn.MaridiaSnail_Instr_4: return MaridiaSnail_Instr_4(k, j);
            case Fn.MaridiaSnail_Instr_3: return MaridiaSnail_Instr_3(k, j);
            case Fn.MaridiaSnail_Instr_5: return MaridiaSnail_Instr_5(k, j);
            case Fn.Reflec_Instr_1: return Reflec_Instr_1(k, j);
            case Fn.WreckedShipOrangeZoomer_Func_1: return WreckedShipOrangeZoomer_Func_1(k, j);
            case Fn.Zoomer_Instr_SetPreinstr: return Zoomer_Instr_SetPreinstr(k, j);
            case Fn.Metroid_Instr_2: return Metroid_Instr_2(k, j);
            case Fn.Metroid_Instr_1: return Metroid_Instr_1(k, j);
            case Fn.EnemyInstr_Goto_A4: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_Sleep_A4: return EnemyInstr_Sleep(k, j);
            case Fn.Crocomire_Instr_1: return Crocomire_Instr_1(k, j);
            case Fn.Crocomire_Instr_14: return Crocomire_Instr_14(k, j);
            case Fn.Crocomire_Instr_11: return Crocomire_Instr_11(k, j);
            case Fn.Crocomire_Instr_7: return Crocomire_Instr_7(k, j);
            case Fn.Crocomire_Instr_19: return Crocomire_Instr_19(k, j);
            case Fn.Crocomire_Instr_2: return Crocomire_Instr_2(k, j);
            case Fn.Crocomire_Instr_4: return Crocomire_Instr_4(k, j);
            case Fn.Crocomire_Instr_3: return Crocomire_Instr_3(k, j);
            case Fn.Crocomire_Instr_15: return Crocomire_Instr_15(k, j);
            case Fn.Crocomire_Instr_16: return Crocomire_Instr_16(k, j);
            case Fn.Crocomire_Instr_13: return Crocomire_Instr_13(k, j);
            case Fn.Crocomire_Instr_18: return Crocomire_Instr_18(k, j);
            case Fn.Crocomire_Instr_12: return Crocomire_Instr_12(k, j);
            case Fn.Crocomire_Instr_17: return Crocomire_Instr_17(k, j);
            case Fn.Crocomire_Instr_8: return Crocomire_Instr_8(k, j);
            case Fn.Crocomire_Instr_6: return Crocomire_Instr_6(k, j);
            case Fn.Crocomire_Instr_9: return Crocomire_Instr_9(k, j);
            case Fn.Crocomire_Instr_5: return Crocomire_Instr_5(k, j);
            case Fn.Crocomire_Instr_20: return Crocomire_Instr_20(k, j);
            case Fn.Crocomire_Instr_21: return Crocomire_Instr_21(k, j);
            case Fn.Crocomire_Instr_22: return Crocomire_Instr_22(k, j);
            case Fn.Crocomire_Instr_23: return Crocomire_Instr_23(k, j);
            case Fn.Crocomire_Instr_24: return Crocomire_Instr_24(k, j);
            case Fn.Crocomire_Instr_10: return Crocomire_Instr_10(k, j);
            case Fn.Crocomire_Instr_25: return Crocomire_Instr_25(k, j);
            case Fn.Crocomire_Instr_26: return Crocomire_Instr_26(k, j);
            case Fn.Crocomire_Instr_27: return Crocomire_Instr_27(k, j);
            case Fn.EnemyInstr_StopScript_A5: return EnemyInstr_StopScript(k, j);
            case Fn.EnemyInstr_Goto_A5: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_A5: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_A5: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_A5: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_WaitNframes_A5: return EnemyInstr_WaitNframes(k, j);
            case Fn.Draygon_Instr_1: return Draygon_Instr_1(k, j);
            case Fn.Draygon_Instr_13: return Draygon_Instr_13(k, j);
            case Fn.Draygon_Instr_8: return Draygon_Instr_8(k, j);
            case Fn.Draygon_Instr_7: return Draygon_Instr_7(k, j);
            case Fn.Draygon_Instr_6: return Draygon_Instr_6(k, j);
            case Fn.Draygon_Instr_9: return Draygon_Instr_9(k, j);
            case Fn.Draygon_Instr_2: return Draygon_Instr_2(k, j);
            case Fn.Draygon_Instr_11: return Draygon_Instr_11(k, j);
            case Fn.Draygon_Instr_5: return Draygon_Instr_5(k, j);
            case Fn.Draygon_Instr_15: return Draygon_Instr_15(k, j);
            case Fn.Draygon_Instr_17: return Draygon_Instr_17(k, j);
            case Fn.Draygon_Instr_14: return Draygon_Instr_14(k, j);
            case Fn.Draygon_Instr_16: return Draygon_Instr_16(k, j);
            case Fn.Draygon_Instr_10: return Draygon_Instr_10(k, j);
            case Fn.Draygon_Instr_4: return Draygon_Instr_4(k, j);
            case Fn.Draygon_Instr_12: return Draygon_Instr_12(k, j);
            case Fn.Draygon_Instr_18: return Draygon_Instr_18(k, j);
            case Fn.Draygon_Instr_3: return Draygon_Instr_3(k, j);
            case Fn.Draygon_Instr_25: return Draygon_Instr_25(k, j);
            case Fn.Draygon_Instr_24: return Draygon_Instr_24(k, j);
            case Fn.Draygon_Instr_21: return Draygon_Instr_21(k, j);
            case Fn.Draygon_Instr_22: return Draygon_Instr_22(k, j);
            case Fn.Draygon_Instr_27: return Draygon_Instr_27(k, j);
            case Fn.Draygon_Instr_23: return Draygon_Instr_23(k, j);
            case Fn.Draygon_Instr_30: return Draygon_Instr_30(k, j);
            case Fn.Draygon_Instr_20: return Draygon_Instr_20(k, j);
            case Fn.Draygon_Instr_29: return Draygon_Instr_29(k, j);
            case Fn.Draygon_Instr_19: return Draygon_Instr_19(k, j);
            case Fn.Draygon_Instr_28: return Draygon_Instr_28(k, j);
            case Fn.Draygon_Instr_26: return Draygon_Instr_26(k, j);
            case Fn.EnemyInstr_Goto_A6: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_Sleep_A6: return EnemyInstr_Sleep(k, j);
            case Fn.FireGeyser_Instr_1: return FireGeyser_Instr_1(k, j);
            case Fn.FireGeyser_Instr_2: return FireGeyser_Instr_2(k, j);
            case Fn.FireGeyser_Instr_3: return FireGeyser_Instr_3(k, j);
            case Fn.FireGeyser_Instr_4: return FireGeyser_Instr_4(k, j);
            case Fn.FireGeyser_Instr_5: return FireGeyser_Instr_5(k, j);
            case Fn.FireGeyser_Instr_6: return FireGeyser_Instr_6(k, j);
            case Fn.FireGeyser_Instr_7: return FireGeyser_Instr_7(k, j);
            case Fn.FireGeyser_Instr_8: return FireGeyser_Instr_8(k, j);
            case Fn.FireGeyser_Instr_9: return FireGeyser_Instr_9(k, j);
            case Fn.FireGeyser_Instr_10: return FireGeyser_Instr_10(k, j);
            case Fn.FireGeyser_Instr_11: return FireGeyser_Instr_11(k, j);
            case Fn.FireGeyser_Instr_12: return FireGeyser_Instr_12(k, j);
            case Fn.FireGeyser_Instr_13: return FireGeyser_Instr_13(k, j);
            case Fn.FireGeyser_Instr_14: return FireGeyser_Instr_14(k, j);
            case Fn.FireGeyser_Instr_15: return FireGeyser_Instr_15(k, j);
            case Fn.FireGeyser_Instr_16: return FireGeyser_Instr_16(k, j);
            case Fn.FireGeyser_Instr_17: return FireGeyser_Instr_17(k, j);
            case Fn.FireGeyser_Instr_18: return FireGeyser_Instr_18(k, j);
            case Fn.FireGeyser_Instr_19: return FireGeyser_Instr_19(k, j);
            case Fn.FireGeyser_Instr_20: return FireGeyser_Instr_20(k, j);
            case Fn.FireGeyser_Instr_21: return FireGeyser_Instr_21(k, j);
            case Fn.FireGeyser_Instr_22: return FireGeyser_Instr_22(k, j);
            case Fn.FireGeyser_Instr_23: return FireGeyser_Instr_23(k, j);
            case Fn.FireGeyser_Instr_24: return FireGeyser_Instr_24(k, j);
            case Fn.FakeKraid_Instr_2: return FakeKraid_Instr_2(k, j);
            case Fn.FakeKraid_Instr_1: return FakeKraid_Instr_1(k, j);
            case Fn.FakeKraid_Instr_3: return FakeKraid_Instr_3(k, j);
            case Fn.FakeKraid_Instr_4: return FakeKraid_Instr_4(k, j);
            case Fn.FakeKraid_Instr_5: return FakeKraid_Instr_5(k, j);
            case Fn.Ridley_Instr_5: return Ridley_Instr_5(k, j);
            case Fn.Ridley_Instr_6: return Ridley_Instr_6(k, j);
            case Fn.Ridley_Instr_10: return Ridley_Instr_10(k, j);
            case Fn.Ridley_Instr_4: return Ridley_Instr_4(k, j);
            case Fn.Ridley_Instr_3: return Ridley_Instr_3(k, j);
            case Fn.Ridley_Instr_2: return Ridley_Instr_2(k, j);
            case Fn.Ridley_Instr_1: return Ridley_Instr_1(k, j);
            case Fn.Ridley_Instr_14: return Ridley_Instr_14(k, j);
            case Fn.Ridley_Instr_9: return Ridley_Instr_9(k, j);
            case Fn.Ridley_Instr_7: return Ridley_Instr_7(k, j);
            case Fn.Ridley_Instr_8: return Ridley_Instr_8(k, j);
            case Fn.Ridley_Instr_11: return Ridley_Instr_11(k, j);
            case Fn.Ridley_Instr_12: return Ridley_Instr_12(k, j);
            case Fn.Ridley_Instr_13: return Ridley_Instr_13(k, j);
            case Fn.Ridley_Instr_15: return Ridley_Instr_15(k, j);
            case Fn.Ridley_Instr_16: return Ridley_Instr_16(k, j);
            case Fn.CeresSteam_Instr_1: return CeresSteam_Instr_1(k, j);
            case Fn.CeresSteam_Instr_2: return CeresSteam_Instr_2(k, j);
            case Fn.CeresSteam_Instr_3: return CeresSteam_Instr_3(k, j);
            case Fn.CeresDoor_Instr_6: return CeresDoor_Instr_6(k, j);
            case Fn.CeresDoor_Instr_4: return CeresDoor_Instr_4(k, j);
            case Fn.CeresDoor_Instr_8: return CeresDoor_Instr_8(k, j);
            case Fn.CeresSteam_Instr_4: return CeresSteam_Instr_4(k, j);
            case Fn.CeresDoor_Instr_1: return CeresDoor_Instr_1(k, j);
            case Fn.CeresDoor_Instr_3: return CeresDoor_Instr_3(k, j);
            case Fn.CeresSteam_Instr_5: return CeresSteam_Instr_5(k, j);
            case Fn.CeresDoor_Instr_5: return CeresDoor_Instr_5(k, j);
            case Fn.CeresDoor_Instr_2: return CeresDoor_Instr_2(k, j);
            case Fn.CeresDoor_Instr_7: return CeresDoor_Instr_7(k, j);
            case Fn.EnemyInstr_Call_A7: return EnemyInstr_Call_A7(k, j);
            case Fn.EnemyInstr_Goto_A7: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_A7: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_A7: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_A7: return EnemyInstr_Sleep(k, j);
            case Fn.Kraid_Instr_9: return Kraid_Instr_9(k, j);
            case Fn.Kraid_Instr_1: return Kraid_Instr_1(k, j);
            case Fn.Kraid_Instr_DecYpos: return Kraid_Instr_DecYpos(k, j);
            case Fn.Kraid_Instr_IncrYpos_Shake: return Kraid_Instr_IncrYpos_Shake(k, j);
            case Fn.Kraid_Instr_PlaySound_0x76: return Kraid_Instr_PlaySound_0x76(k, j);
            case Fn.Kraid_Instr_XposMinus3: return Kraid_Instr_XposMinus3(k, j);
            case Fn.Kraid_Instr_XposMinus3b: return Kraid_Instr_XposMinus3b(k, j);
            case Fn.Kraid_Instr_XposPlus3: return Kraid_Instr_XposPlus3(k, j);
            case Fn.Kraid_Instr_MoveHimRight: return Kraid_Instr_MoveHimRight(k, j);
            case Fn.EnemyInstr_Goto_A8: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_A8: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_A8: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_A8: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_EnableOffScreenProcessing_A8: return EnemyInstr_EnableOffScreenProcessing(k, j);
            case Fn.EnemyInstr_DisableOffScreenProcessing_A8: return EnemyInstr_DisableOffScreenProcessing(k, j);
            case Fn.MiniDraygon_Instr_2: return MiniDraygon_Instr_2(k, j);
            case Fn.MiniDraygon_Instr_1: return MiniDraygon_Instr_1(k, j);
            case Fn.MiniDraygon_Instr_3: return MiniDraygon_Instr_3(k, j);
            case Fn.MiniDraygon_Instr_4: return MiniDraygon_Instr_4(k, j);
            case Fn.Fune_Instr_2: return Fune_Instr_2(k, j);
            case Fn.Fune_Instr_6: return Fune_Instr_6(k, j);
            case Fn.Fune_Instr_7: return Fune_Instr_7(k, j);
            case Fn.Fune_Instr_1: return Fune_Instr_1(k, j);
            case Fn.Fune_Instr_4: return Fune_Instr_4(k, j);
            case Fn.Fune_Instr_3: return Fune_Instr_3(k, j);
            case Fn.Fune_Instr_5: return Fune_Instr_5(k, j);
            case Fn.YappingMaw_Instr_2: return YappingMaw_Instr_2(k, j);
            case Fn.YappingMaw_Instr_4: return YappingMaw_Instr_4(k, j);
            case Fn.YappingMaw_Instr_5: return YappingMaw_Instr_5(k, j);
            case Fn.YappingMaw_Instr_7: return YappingMaw_Instr_7(k, j);
            case Fn.YappingMaw_Instr_3: return YappingMaw_Instr_3(k, j);
            case Fn.YappingMaw_Instr_6: return YappingMaw_Instr_6(k, j);
            case Fn.YappingMaw_Instr_1: return YappingMaw_Instr_1(k, j);
            case Fn.NorfairLavaMan_Instr_1: return NorfairLavaMan_Instr_1(k, j);
            case Fn.NorfairLavaMan_Instr_8: return NorfairLavaMan_Instr_8(k, j);
            case Fn.NorfairLavaMan_Instr_14: return NorfairLavaMan_Instr_14(k, j);
            case Fn.NorfairLavaMan_Instr_2: return NorfairLavaMan_Instr_2(k, j);
            case Fn.NorfairLavaMan_Instr_7: return NorfairLavaMan_Instr_7(k, j);
            case Fn.NorfairLavaMan_Instr_10: return NorfairLavaMan_Instr_10(k, j);
            case Fn.NorfairLavaMan_Instr_12: return NorfairLavaMan_Instr_12(k, j);
            case Fn.NorfairLavaMan_Instr_9: return NorfairLavaMan_Instr_9(k, j);
            case Fn.NorfairLavaMan_Instr_11: return NorfairLavaMan_Instr_11(k, j);
            case Fn.NorfairLavaMan_Instr_13: return NorfairLavaMan_Instr_13(k, j);
            case Fn.NorfairLavaMan_Instr_5: return NorfairLavaMan_Instr_5(k, j);
            case Fn.NorfairLavaMan_Instr_15: return NorfairLavaMan_Instr_15(k, j);
            case Fn.NorfairLavaMan_Instr_4: return NorfairLavaMan_Instr_4(k, j);
            case Fn.NorfairLavaMan_Instr_16: return NorfairLavaMan_Instr_16(k, j);
            case Fn.NorfairLavaMan_Instr_6: return NorfairLavaMan_Instr_6(k, j);
            case Fn.NorfairLavaMan_Instr_3: return NorfairLavaMan_Instr_3(k, j);
            case Fn.Beetom_Instr_1: return Beetom_Instr_1(k, j);
            case Fn.WreckedShipRobot_Instr_4: return WreckedShipRobot_Instr_4(k, j);
            case Fn.WreckedShipRobot_Instr_9: return WreckedShipRobot_Instr_9(k, j);
            case Fn.WreckedShipRobot_Instr_6: return WreckedShipRobot_Instr_6(k, j);
            case Fn.WreckedShipRobot_Instr_8: return WreckedShipRobot_Instr_8(k, j);
            case Fn.WreckedShipRobot_Instr_7: return WreckedShipRobot_Instr_7(k, j);
            case Fn.WreckedShipRobot_Instr_15: return WreckedShipRobot_Instr_15(k, j);
            case Fn.WreckedShipRobot_Instr_18: return WreckedShipRobot_Instr_18(k, j);
            case Fn.WreckedShipRobot_Instr_16: return WreckedShipRobot_Instr_16(k, j);
            case Fn.WreckedShipRobot_Instr_17: return WreckedShipRobot_Instr_17(k, j);
            case Fn.WreckedShipRobot_Instr_3: return WreckedShipRobot_Instr_3(k, j);
            case Fn.WreckedShipRobot_Instr_10: return WreckedShipRobot_Instr_10(k, j);
            case Fn.WreckedShipRobot_Instr_14: return WreckedShipRobot_Instr_14(k, j);
            case Fn.WreckedShipRobot_Instr_2: return WreckedShipRobot_Instr_2(k, j);
            case Fn.WreckedShipRobot_Instr_13: return WreckedShipRobot_Instr_13(k, j);
            case Fn.WreckedShipRobot_Instr_1: return WreckedShipRobot_Instr_1(k, j);
            case Fn.WreckedShipRobot_Instr_12: return WreckedShipRobot_Instr_12(k, j);
            case Fn.WreckedShipRobot_Instr_5: return WreckedShipRobot_Instr_5(k, j);
            case Fn.WreckedShipRobot_Instr_11: return WreckedShipRobot_Instr_11(k, j);
            case Fn.WalkingLavaSeahorse_Instr_4: return WalkingLavaSeahorse_Instr_4(k, j);
            case Fn.WalkingLavaSeahorse_Instr_3: return WalkingLavaSeahorse_Instr_3(k, j);
            case Fn.WalkingLavaSeahorse_Instr_5: return WalkingLavaSeahorse_Instr_5(k, j);
            case Fn.WalkingLavaSeahorse_Instr_6: return WalkingLavaSeahorse_Instr_6(k, j);
            case Fn.WalkingLavaSeahorse_Instr_2: return WalkingLavaSeahorse_Instr_2(k, j);
            case Fn.WalkingLavaSeahorse_Instr_1: return WalkingLavaSeahorse_Instr_1(k, j);
            case Fn.WreckedShipSpark_Instr_2: return WreckedShipSpark_Instr_2(k, j);
            case Fn.WreckedShipSpark_Instr_1: return WreckedShipSpark_Instr_1(k, j);
            case Fn.KiHunter_Instr_1: return KiHunter_Instr_1(k, j);
            case Fn.KiHunter_Instr_2: return KiHunter_Instr_2(k, j);
            case Fn.KiHunter_Instr_3: return KiHunter_Instr_3(k, j);
            case Fn.KiHunter_Instr_4: return KiHunter_Instr_4(k, j);
            case Fn.KiHunter_Instr_5: return KiHunter_Instr_5(k, j);
            case Fn.EnemyInstr_Sleep_A9: return EnemyInstr_Sleep(k, j);
            case Fn.Shitroid_Instr_1: return Shitroid_Instr_1(k, j);
            case Fn.Shitroid_Instr_2: return Shitroid_Instr_2(k, j);
            case Fn.sub_A9ECD0: return sub_A9ECD0(k, j);
            case Fn.Shitroid_Instr_3: return Shitroid_Instr_3(k, j);
            case Fn.Shitroid_Instr_4: return Shitroid_Instr_4(k, j);
            case Fn.Shitroid_Instr_6: return Shitroid_Instr_6(k, j);
            case Fn.Shitroid_Instr_5: return Shitroid_Instr_5(k, j);
            case Fn.Enemy_SetAiPreInstr_AA: return Enemy_SetAiPreInstr_AA(k, j);
            case Fn.Enemy_ClearAiPreInstr_AA: return Enemy_ClearAiPreInstr_AA(k, j);
            case Fn.EnemyInstr_StopScript_AA: return EnemyInstr_StopScript(k, j);
            case Fn.EnemyInstr_Goto_AA: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_AA: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_AA: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_AA: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_WaitNframes_AA: return EnemyInstr_WaitNframes(k, j);
            case Fn.EnemyInstr_CopyToVram_AA: return EnemyInstr_CopyToVram(k, j);
            case Fn.Torizo_Instr_3: return Torizo_Instr_3(k, j);
            case Fn.Torizo_Instr_31: return Torizo_Instr_31(k, j);
            case Fn.Torizo_Instr_33: return Torizo_Instr_33(k, j);
            case Fn.Torizo_Instr_36: return Torizo_Instr_36(k, j);
            case Fn.Torizo_Instr_37: return Torizo_Instr_37(k, j);
            case Fn.Torizo_Instr_35: return Torizo_Instr_35(k, j);
            case Fn.Torizo_Instr_38: return Torizo_Instr_38(k, j);
            case Fn.Torizo_Instr_6: return Torizo_Instr_6(k, j);
            case Fn.Torizo_Instr_5: return Torizo_Instr_5(k, j);
            case Fn.Torizo_Instr_9: return Torizo_Instr_9(k, j);
            case Fn.Torizo_Instr_7: return Torizo_Instr_7(k, j);
            case Fn.Torizo_Instr_2: return Torizo_Instr_2(k, j);
            case Fn.Torizo_Instr_8: return Torizo_Instr_8(k, j);
            case Fn.Torizo_Instr_25: return Torizo_Instr_25(k, j);
            case Fn.Torizo_Instr_22: return Torizo_Instr_22(k, j);
            case Fn.Torizo_Instr_19: return Torizo_Instr_19(k, j);
            case Fn.Torizo_Instr_32: return Torizo_Instr_32(k, j);
            case Fn.Torizo_Instr_30: return Torizo_Instr_30(k, j);
            case Fn.Torizo_Instr_34: return Torizo_Instr_34(k, j);
            case Fn.Torizo_Instr_24: return Torizo_Instr_24(k, j);
            case Fn.Torizo_Instr_12: return Torizo_Instr_12(k, j);
            case Fn.Torizo_Instr_10: return Torizo_Instr_10(k, j);
            case Fn.Torizo_Instr_11: return Torizo_Instr_11(k, j);
            case Fn.Torizo_Instr_29: return Torizo_Instr_29(k, j);
            case Fn.Torizo_Instr_1: return Torizo_Instr_1(k, j);
            case Fn.Torizo_Instr_28: return Torizo_Instr_28(k, j);
            case Fn.Torizo_Instr_4: return Torizo_Instr_4(k, j);
            case Fn.Torizo_Instr_40: return Torizo_Instr_40(k, j);
            case Fn.Torizo_Instr_16: return Torizo_Instr_16(k, j);
            case Fn.Torizo_Instr_27: return Torizo_Instr_27(k, j);
            case Fn.Torizo_Instr_23: return Torizo_Instr_23(k, j);
            case Fn.Torizo_Instr_14: return Torizo_Instr_14(k, j);
            case Fn.Torizo_Instr_15: return Torizo_Instr_15(k, j);
            case Fn.Torizo_Instr_26: return Torizo_Instr_26(k, j);
            case Fn.Torizo_Instr_18: return Torizo_Instr_18(k, j);
            case Fn.Torizo_Instr_20: return Torizo_Instr_20(k, j);
            case Fn.Torizo_Instr_44: return Torizo_Instr_44(k, j);
            case Fn.Torizo_Instr_21: return Torizo_Instr_21(k, j);
            case Fn.Torizo_Instr_17: return Torizo_Instr_17(k, j);
            case Fn.Torizo_Instr_13: return Torizo_Instr_13(k, j);
            case Fn.Torizo_Instr_39: return Torizo_Instr_39(k, j);
            case Fn.Torizo_Instr_41: return Torizo_Instr_41(k, j);
            case Fn.Torizo_Instr_42: return Torizo_Instr_42(k, j);
            case Fn.Torizo_Instr_48: return Torizo_Instr_48(k, j);
            case Fn.Torizo_Instr_57: return Torizo_Instr_57(k, j);
            case Fn.Torizo_Instr_58: return Torizo_Instr_58(k, j);
            case Fn.Torizo_Instr_59: return Torizo_Instr_59(k, j);
            case Fn.Torizo_Instr_62: return Torizo_Instr_62(k, j);
            case Fn.Torizo_Instr_63: return Torizo_Instr_63(k, j);
            case Fn.Torizo_Instr_56: return Torizo_Instr_56(k, j);
            case Fn.Torizo_Instr_60: return Torizo_Instr_60(k, j);
            case Fn.Torizo_Instr_46: return Torizo_Instr_46(k, j);
            case Fn.Torizo_Instr_47: return Torizo_Instr_47(k, j);
            case Fn.Torizo_Instr_49: return Torizo_Instr_49(k, j);
            case Fn.Torizo_Instr_61: return Torizo_Instr_61(k, j);
            case Fn.Torizo_Instr_53: return Torizo_Instr_53(k, j);
            case Fn.Torizo_Instr_55: return Torizo_Instr_55(k, j);
            case Fn.Torizo_Instr_52: return Torizo_Instr_52(k, j);
            case Fn.Torizo_Instr_50: return Torizo_Instr_50(k, j);
            case Fn.Torizo_Instr_43: return Torizo_Instr_43(k, j);
            case Fn.Torizo_Instr_51: return Torizo_Instr_51(k, j);
            case Fn.Torizo_Instr_45: return Torizo_Instr_45(k, j);
            case Fn.Torizo_Instr_54: return Torizo_Instr_54(k, j);
            case Fn.Shaktool_Instr_2: return Shaktool_Instr_2(k, j);
            case Fn.Shaktool_Instr_3: return Shaktool_Instr_3(k, j);
            case Fn.Shaktool_Instr_4: return Shaktool_Instr_4(k, j);
            case Fn.Shaktool_Instr_5: return Shaktool_Instr_5(k, j);
            case Fn.Shaktool_Instr_6: return Shaktool_Instr_6(k, j);
            case Fn.Shaktool_Instr_1: return Shaktool_Instr_1(k, j);
            case Fn.Shaktool_Instr_9: return Shaktool_Instr_9(k, j);
            case Fn.Shaktool_Instr_11: return Shaktool_Instr_11(k, j);
            case Fn.Shaktool_Instr_10: return Shaktool_Instr_10(k, j);
            case Fn.Shaktool_Instr_8: return Shaktool_Instr_8(k, j);
            case Fn.Shaktool_Instr_13: return Shaktool_Instr_13(k, j);
            case Fn.Shaktool_Instr_12: return Shaktool_Instr_12(k, j);
            case Fn.Shaktool_Instr_7: return Shaktool_Instr_7(k, j);
            case Fn.Shaktool_Instr_14: return Shaktool_Instr_14(k, j);
            case Fn.EnemyInstr_Goto_B2: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_B2: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_B2: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_B2: return EnemyInstr_Sleep(k, j);
            case Fn.EnemyInstr_WaitNframes_B2: return EnemyInstr_WaitNframes(k, j);
            case Fn.SpacePirates_Instr_MovePixelsDownAndChangeDirFaceRight: return SpacePirates_Instr_MovePixelsDownAndChangeDirFaceRight(k, j);
            case Fn.SpacePirates_Instr_MovePixelsDownAndChangeDirFaceLeft: return SpacePirates_Instr_MovePixelsDownAndChangeDirFaceLeft(k, j);
            case Fn.SpacePirates_Instr_RandomNewDirFaceR: return SpacePirates_Instr_RandomNewDirFaceR(k, j);
            case Fn.SpacePirates_Instr_RandomNewDirFaceL: return SpacePirates_Instr_RandomNewDirFaceL(k, j);
            case Fn.SpacePirates_Instr_PrepareWallJumpR: return SpacePirates_Instr_PrepareWallJumpR(k, j);
            case Fn.SpacePirates_Instr_PrepareWallJumpL: return SpacePirates_Instr_PrepareWallJumpL(k, j);
            case Fn.SpacePirates_Instr_FireLaserL: return SpacePirates_Instr_FireLaserL(k, j);
            case Fn.SpacePirates_Instr_FireLaserR: return SpacePirates_Instr_FireLaserR(k, j);
            case Fn.SpacePirates_Instr_SetEnemyFunc: return SpacePirates_Instr_SetEnemyFunc(k, j);
            case Fn.SpacePirates_Instr_PlaySfx: return SpacePirates_Instr_PlaySfx(k, j);
            case Fn.SpacePirates_Instr_20: return SpacePirates_Instr_20(k, j);
            case Fn.SpacePirates_Instr_16: return SpacePirates_Instr_16(k, j);
            case Fn.SpacePirates_Instr_15: return SpacePirates_Instr_15(k, j);
            case Fn.SpacePirates_Instr_18: return SpacePirates_Instr_18(k, j);
            case Fn.SpacePirates_Instr_17: return SpacePirates_Instr_17(k, j);
            case Fn.SpacePirates_Instr_19: return SpacePirates_Instr_19(k, j);
            case Fn.SpacePirates_Instr_21: return SpacePirates_Instr_21(k, j);
            case Fn.SpacePirates_Instr_12: return SpacePirates_Instr_12(k, j);
            case Fn.SpacePirates_Instr_14: return SpacePirates_Instr_14(k, j);
            case Fn.SpacePirates_Instr_11: return SpacePirates_Instr_11(k, j);
            case Fn.SpacePirates_Instr_13: return SpacePirates_Instr_13(k, j);
            case Fn.Enemy_SetAiPreInstr_B3: return Enemy_SetAiPreInstr_B3(k, j);
            case Fn.Enemy_ClearAiPreInstr_B3: return Enemy_ClearAiPreInstr_B3(k, j);
            case Fn.EnemyInstr_Goto_B3: return EnemyInstr_Goto(k, j);
            case Fn.EnemyInstr_DecTimerAndGoto2_B3: return EnemyInstr_DecTimerAndGoto(k, j);
            case Fn.EnemyInstr_SetTimer_B3: return EnemyInstr_SetTimer(k, j);
            case Fn.EnemyInstr_Sleep_B3: return EnemyInstr_Sleep(k, j);
            case Fn.Botwoon_Instr_1: return Botwoon_Instr_1(k, j);
            case Fn.Botwoon_Instr_2: return Botwoon_Instr_2(k, j);
            case Fn.Botwoon_Instr_3: return Botwoon_Instr_3(k, j);
            case Fn.Botwoon_Instr_4: return Botwoon_Instr_4(k, j);
            case Fn.Botwoon_Instr_5: return Botwoon_Instr_5(k, j);
            case Fn.Botwoon_Instr_6: return Botwoon_Instr_6(k, j);
            case Fn.Botwoon_Instr_7: return Botwoon_Instr_7(k, j);
            case Fn.Botwoon_Instr_8: return Botwoon_Instr_8(k, j);
            case Fn.Botwoon_Instr_9: return Botwoon_Instr_9(k, j);
            case Fn.Botwoon_Instr_10: return Botwoon_Instr_10(k, j);
            case Fn.Botwoon_Instr_SetSpitting: return Botwoon_Instr_SetSpitting(k, j);
            case Fn.Botwoon_Instr_QueueSpitSfx: return Botwoon_Instr_QueueSpitSfx(k, j);
            case Fn.EscapeEtecoon_Instr_1: return EscapeEtecoon_Instr_1(k, j);
            case Fn.EscapeEtecoon_Instr_2: return EscapeEtecoon_Instr_2(k, j);
            case Fn.EscapeDachora_Instr_2: return EscapeDachora_Instr_2(k, j);
            case Fn.EscapeDachora_Instr_3: return EscapeDachora_Instr_3(k, j);
            case Fn.EscapeDachora_Instr_1: return EscapeDachora_Instr_1(k, j);
            case Fn.EscapeDachora_Instr_4: return EscapeDachora_Instr_4(k, j);
            case Fn.MotherBrain_Instr_MoveBodyUp10Left4: return MotherBrain_Instr_MoveBodyUp10Left4(k, j);
            case Fn.MotherBrain_Instr_MoveBodyUp16Left4: return MotherBrain_Instr_MoveBodyUp16Left4(k, j);
            case Fn.MotherBrain_Instr_MoveBodyUp12Right2: return MotherBrain_Instr_MoveBodyUp12Right2(k, j);
            case Fn.MotherBrain_Instr_MoveDown12Left4: return MotherBrain_Instr_MoveDown12Left4(k, j);
            case Fn.MotherBrain_Instr_MoveDown16Right2: return MotherBrain_Instr_MoveDown16Right2(k, j);
            case Fn.MotherBrain_Instr_MoveDown10Right2: return MotherBrain_Instr_MoveDown10Right2(k, j);
            case Fn.MotherBrain_Instr_MoveUp2Right1: return MotherBrain_Instr_MoveUp2Right1(k, j);
            case Fn.MotherBrain_Instr_MoveRight2: return MotherBrain_Instr_MoveRight2(k, j);
            case Fn.MotherBrain_Instr_MoveUp1: return MotherBrain_Instr_MoveUp1(k, j);
            case Fn.MotherBrain_Instr_MoveUp1Right3_Sfx: return MotherBrain_Instr_MoveUp1Right3_Sfx(k, j);
            case Fn.MotherBrain_Instr_Down2Right15: return MotherBrain_Instr_Down2Right15(k, j);
            case Fn.MotherBrain_Instr_Down4Right6: return MotherBrain_Instr_Down4Right6(k, j);
            case Fn.MotherBrain_Instr_Up4Left2: return MotherBrain_Instr_Up4Left2(k, j);
            case Fn.MotherBrain_Instr_Up2Left1_Sfx: return MotherBrain_Instr_Up2Left1_Sfx(k, j);
            case Fn.MotherBrain_Instr_Up2Left1_Sfx2: return MotherBrain_Instr_Up2Left1_Sfx2(k, j);
            case Fn.MotherBrain_Instr_MoveLeft2: return MotherBrain_Instr_MoveLeft2(k, j);
            case Fn.MotherBrain_Instr_MoveDown1: return MotherBrain_Instr_MoveDown1(k, j);
            case Fn.MotherBrain_Instr_MoveDown1Left3: return MotherBrain_Instr_MoveDown1Left3(k, j);
            case Fn.MotherBrain_Instr_MoveUp2Left15_Sfx: return MotherBrain_Instr_MoveUp2Left15_Sfx(k, j);
            case Fn.MotherBrain_Instr_MoveUp4Left6: return MotherBrain_Instr_MoveUp4Left6(k, j);
            case Fn.MotherBrain_Instr_MoveDown4Right2: return MotherBrain_Instr_MoveDown4Right2(k, j);
            case Fn.MotherBrain_Instr_MoveDown2Right1: return MotherBrain_Instr_MoveDown2Right1(k, j);
            case Fn.MotherBrain_Instr_SetPose_Standing: return MotherBrain_Instr_SetPose_Standing(k, j);
            case Fn.MotherBrain_Instr_SetPose_Walking: return MotherBrain_Instr_SetPose_Walking(k, j);
            case Fn.MotherBrain_Instr_SetPose_Crouched: return MotherBrain_Instr_SetPose_Crouched(k, j);
            case Fn.MotherBrain_Instr_SetPose_CrouchedTrans: return MotherBrain_Instr_SetPose_CrouchedTrans(k, j);
            case Fn.MotherBrain_Instr_SetPose_DeathBeamMode: return MotherBrain_Instr_SetPose_DeathBeamMode(k, j);
            case Fn.MotherBrain_Instr_SetPose_LeaningDown: return MotherBrain_Instr_SetPose_LeaningDown(k, j);
            case Fn.MotherBrain_Instr_SpawnEprojToOffset: return MotherBrain_Instr_SpawnEprojToOffset(k, j);
            case Fn.MotherBrain_Instr_SpawnDeathBeamEproj: return MotherBrain_Instr_SpawnDeathBeamEproj(k, j);
            case Fn.MotherBrain_Instr_IncrBeamAttackPhase: return MotherBrain_Instr_IncrBeamAttackPhase(k, j);
            default:
                Unreachable();
                return null;
        }
    }

    public static void EnemyMain()  // 0xA08FD4
    {
        EnemyDef* ED = null;
        short v6 = 0;
        sbyte v8 = 0;
        int active_enemy_indexes_index = 0;
        ushort v1 = 0;
        EnemyData* E = null;
        ushort ai_handler_bits = 0;
        if (first_free_enemy_index != 0)
        {
            if (enemy_index_to_shake != 0xFFFF)
            {
                gEnemyData(enemy_index_to_shake)->shake_timer = 64;
                enemy_index_to_shake = 0xffff;
            }
            for (active_enemy_indexes_index = 0; ; active_enemy_indexes_index += 2)
            {
                v1 = active_enemy_indexes[active_enemy_indexes_index >> 1];
                if (v1 == 0xFFFF)
                    break;
                cur_enemy_index = v1;
                E = gEnemyData(cur_enemy_index);
                if ((E->properties & 0x400) == 0)
                    if (E->invincibility_timer != 0)
                        --E->invincibility_timer;
                    else if (debug_disable_sprite_interact == 0)
                    {
                        if ((debug_time_frozen_for_enemies | time_is_frozen_flag) == 0)
                        {
                            EnemyCollisionHandler();
                            if (E->enemy_ptr == 0)
                                goto LABEL_32;
                        }
                        if ((E->extra_properties & 1) != 0)
                            goto LABEL_23;
                    }
                UNUSED_word_7E17A2 = 0;
                if ((debug_time_frozen_for_enemies | time_is_frozen_flag) == 0)
                {
                    v6 = 0;
                    ai_handler_bits = E->ai_handler_bits;
                    if (ai_handler_bits != 0)
                        do
                        {
                            ++v6;
                            v8 = (sbyte)(ai_handler_bits & 1);
                            ai_handler_bits >>= 1;
                        }
                        while (v8 == 0);
                    CallEnemyAi((uint)(E->bank << 16 | get_EnemyDef_A2((ushort)(E->enemy_ptr + 2 * v6))->main_ai));
                    goto LABEL_20;
                }
                ED = get_EnemyDef_A2(E->enemy_ptr);
                if (ED->time_is_frozen_ai == 0)
                    goto end_1;
                CallEnemyAi((uint)(E->bank << 16 | ED->time_is_frozen_ai));
            LABEL_20:
                if ((debug_time_frozen_for_enemies | time_is_frozen_flag) == 0)
                {
                    ++E->frame_counter;
                    if ((E->properties & 0x2000) != 0)
                    {
                        enemy_processing_stage = 2;
                        ProcessEnemyInstructions();
                    }
                }
            end_1:
                ;
            LABEL_23:
                ;
                if ((E->extra_properties & 1) != 0 && (E->flash_timer == 1 || E->frozen_timer == 1))
                {
                    gEnemySpawnData(cur_enemy_index)->cause_of_death = 0;
                    EnemyDeathAnimation(cur_enemy_index, 0);
                }
                if (((E->extra_properties & 4) != 0 || EnemyWithNormalSpritesIsOffScreen() == 0) && (E->properties & 0x300) == 0 && (UNUSED_word_7E17A2 & 1) == 0)
                    DrawOneEnemy();
            LABEL_32:
                ;
                if (E->flash_timer != 0 && (debug_time_frozen_for_enemies | time_is_frozen_flag) == 0)
                    if (Sign16(--E->flash_timer - 8))
                        E->ai_handler_bits &= 0xfffd;
            }
        }
        HandleSpriteObjects();
        random_enemy_counter++;
        enemy_index_colliding_dirs[0] = 0xffff;
        enemy_index_colliding_dirs[1] = 0xffff;
        enemy_index_colliding_dirs[2] = 0xffff;
        enemy_index_colliding_dirs[3] = 0xffff;
    }

    public static void DecrementSamusTimers()  // 0xA09169
    {
        if (samus_invincibility_timer != 0)
            --samus_invincibility_timer;
        if (samus_knockback_timer != 0)
            --samus_knockback_timer;
        if (projectile_invincibility_timer != 0)
            --projectile_invincibility_timer;
        interactive_enemy_indexes[0] = 0xffff;
        active_enemy_indexes[0] = 0xffff;
    }

    public static void SpawnEnemyDrops(ushort a, ushort k, ushort varE20)  // 0xA0920E
    {
        eproj_spawn_varE24 = a;
        SpawnEprojWithGfx(varE20, k, addr_kEproj_Pickup);
    }

    public static void DeleteEnemyAndConnectedEnemies()  // 0xA0922B
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        ushort num_parts = get_EnemyDef_A2(v0->enemy_ptr)->num_parts;
        if (num_parts == 0)
            num_parts = 1;
        ushort v2 = num_parts;
        do
        {
            gEnemyData(cur_enemy_index)->enemy_ptr = 0;
            cur_enemy_index += 64;
            --v2;
        }
        while (v2 != 0);
    }

    public static ushort SpawnEnemy(byte db, ushort k)  // 0xA09275
    {
        ushort varE20 = k;
        ushort cur_enemy_index_backup = cur_enemy_index;
        ushort enemy_ptr = get_EnemyPopulation(db, k)->enemy_ptr;
        short v3 = (short)(get_EnemyDef_A2(enemy_ptr)->num_parts - 1);
        if (v3 < 0)
            v3 = 0;
        ushort varE22 = (ushort)v3;
        ushort varE26 = (ushort)v3;
        ushort new_enemy_index = 0;
        do
        {
            ushort v4 = new_enemy_index;
            while (gEnemyData(v4)->enemy_ptr == 0)
            {
                if (varE22 == 0)
                    goto add_enemy;
                --varE22;
                v4 += 64;
                if (v4 >= 2048)
                    return 0xffff;
            }
            new_enemy_index += 64;
        }
        while (new_enemy_index < 2048);
        return 0xffff;
        add_enemy:
        while (true)
        {
            EnemyData* E = gEnemyData(new_enemy_index);
            EnemyPopulation* EP = get_EnemyPopulation(db, varE20);
            int v10 = 0;
            if (EP->enemy_ptr == enemy_def_ptr[0] || After(v10 = 1, EP->enemy_ptr == enemy_def_ptr[1]) || After(v10 = 2, EP->enemy_ptr == enemy_def_ptr[2]) || After(v10 = 3, EP->enemy_ptr == enemy_def_ptr[3]))
            {
                E->vram_tiles_index = enemy_gfxdata_tiles_index[v10];
                E->palette_index = (ushort)(2 * swap16(enemy_gfxdata_vram_ptr[v10]));
            }
            else
            {
                E->vram_tiles_index = 0;
                E->palette_index = 0;
            }
            EnemyDef* ED = get_EnemyDef_A2(EP->enemy_ptr);
            E->x_width = ED->x_radius;
            E->y_height = ED->y_radius;
            E->health = ED->health;
            E->layer = ED->layer;
            *(ushort*)&E->bank = *(ushort*)&ED->bank;
            E->enemy_ptr = EP->enemy_ptr;
            E->x_pos = EP->x_pos;
            E->y_pos = EP->y_pos;
            E->current_instruction = EP->init_param;
            E->properties = EP->properties;
            E->extra_properties = EP->extra_properties;
            E->parameter_1 = EP->parameter1;
            E->parameter_2 = EP->parameter2;
            E->frame_counter = 0;
            E->timer = 0;
            E->ai_var_A = 0;
            E->ai_var_B = 0;
            E->ai_var_C = 0;
            E->ai_var_D = 0;
            E->ai_var_E = 0;
            E->ai_preinstr = 0;
            E->instruction_timer = 1;
            E->frame_counter = 0;
            RecordEnemySpawnData(new_enemy_index);
            cur_enemy_index = new_enemy_index;
            if (Sign16(ED->ai_init))
                CallEnemyAi((uint)(ED->bank << 16 | ED->ai_init));
            if ((E->properties & 0x2000) != 0)
                E->spritemap_pointer = addr_kSpritemap_Nothing_A0;
            if (varE26 == 0 || --varE26 == 0)
            {
                cur_enemy_index = cur_enemy_index_backup;
                return new_enemy_index;
            }
            new_enemy_index += 64;
            varE20 += 16;
        }
    }

    public static void DrawOneEnemy()  // 0xA09423
    {
        ushort varE34 = (ushort)(2 * gEnemyData(cur_enemy_index)->layer);
        *(ushort*)RomPtr_RAM((ushort)(enemy_drawing_queue_sizes[varE34 >> 1] + kEnemyLayerToQueuePtr[varE34 >> 1])) = cur_enemy_index;
        enemy_drawing_queue_sizes[varE34 >> 1] += 2;
    }

    public static void WriteEnemyOams()  // 0xA0944A
    {
        ushort palette_index;
        EnemyData* E = gEnemyData(cur_enemy_index);
        EnemySpawnData* ES = gEnemySpawnData(cur_enemy_index);
        ushort x2 = (ushort)(ES->xpos2 + E->x_pos - layer1_x_pos);
        ushort y2 = (ushort)(ES->ypos2 + E->y_pos - layer1_y_pos);
        if (E->shake_timer != 0)
        {
            x2 += (ushort)((E->frame_counter & 2) == 0 ? 1 : -1);
            E->shake_timer--;
        }
        ushort x = x2;
        ushort y = y2;
        if (E->flash_timer != 0 && (random_enemy_counter & 2) != 0)
            palette_index = 0;
        else if (E->frozen_timer != 0 && (E->frozen_timer >= 0x5A || (E->frozen_timer & 2) != 0))
            palette_index = 3072;
        else
            palette_index = E->palette_index;
        ushort r3 = palette_index;
        ushort r0 = E->vram_tiles_index;
        if ((E->extra_properties & 4) != 0)
        {
            if ((short)(E->spritemap_pointer + 0x8000) < 0)
                Unreachable();
            int n = *RomPtrWithBank(E->bank, E->spritemap_pointer);
            ushort v5 = (ushort)(E->spritemap_pointer + 2);
            do
            {
                ExtendedSpriteMap* ext = get_ExtendedSpriteMap(E->bank, v5);
                if (*(ushort*)RomPtrWithBank(E->bank, ext->spritemap) == 0xFFFE)
                {
                    x = (ushort)(x2 + ext->xpos);
                    y = (ushort)(y2 + ext->ypos);
                    if ((E->extra_properties & 0x8000) != 0)
                        ProcessExtendedTilemap(E->bank, ext->spritemap);
                }
                else
                {
                    x = (ushort)(x2 + ext->xpos);
                    y = (ushort)(y2 + ext->ypos);
                    if (View.Near(x) && (y + 128 & 0xFE00) == 0)
                        if ((byte)(y >> 8) != 0)
                            DrawSpritemapWithBaseTileOffscreen(E->bank, ext->spritemap, x, y, r3, r0);
                        else
                            DrawSpritemapWithBaseTile2(E->bank, ext->spritemap, x, y, r3, r0);
                }
                v5 += 8;
            }
            while (--n != 0);
        }
        else
        {
            enemy_processing_stage = 1;
            DrawSpritemapWithBaseTile(E->bank, E->spritemap_pointer, x, y, r3, r0);
        }
    }

    public static void NormalEnemyFrozenAI()  // 0xA0957E
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->flash_timer = 0;
        if (v0->frozen_timer == 0 || After(--v0->frozen_timer, (equipped_beams & 2) == 0))
        {
            ushort v1 = (ushort)(v0->ai_handler_bits & 0xFFFB);
            v0->ai_handler_bits = v1;
            v0->frozen_timer = v1;
        }
    }

    public static void ProcessExtendedTilemap(byte db, ushort r22)  // 0xA096CA
    {
        byte* p = RomPtrWithBank(db, (ushort)(r22 + 2));
        while (true)
        {
            ushort v2 = *(ushort*)p;
            if (v2 == 0xFFFF)
                break;
            int n = *((ushort*)p + 1);
            p += 4;
            Copy(g_ram + v2, p, n * 2);
            p += n * 2;
        }
        View.EnemyOnBackground();
        ++nmi_flag_bg2_enemy_vram_transfer;
    }

    public static void QueueEnemyBG2TilemapTransfers()  // 0xA09726
    {
        VramWriteEntry* v0;
        if (nmi_flag_bg2_enemy_vram_transfer != 0 && (debug_time_frozen_for_enemies | time_is_frozen_flag) == 0)
        {
            v0 = gVramWriteEntry(vram_write_queue_tail);
            v0->size = enemy_bg2_tilemap_size;
            v0->src.addr = Addr16(tilemap_stuff);
            v0->src.bank = 126;
            v0->vram_dst = addr_unk_604800;
            vram_write_queue_tail += 7;
        }
        nmi_flag_bg2_enemy_vram_transfer = 0;
    }

    public static void EnemyCollisionHandler()  // 0xA09758
    {
        if ((gEnemyData(cur_enemy_index)->extra_properties & 4) != 0)
        {
            EprojCollHandler_Multibox();
            EnemyBombCollHandler_Multibox();
            EnemySamusCollHandler_Multibox();
        }
        else
        {
            EprojCollHandler();
            EnemyBombCollHandler();
            EnemySamusCollHandler();
        }
    }

    public static void SamusProjectileInteractionHandler()  // 0xA09785
    {
        enemy_processing_stage = 10;
        if (flag_disable_projectile_interaction != 0)
            return;
        int num_colls_to_check = 5;
        if (bomb_counter != 0)
            num_colls_to_check = 10;
        else if (projectile_counter == 0)
            return;
        if (projectile_invincibility_timer != 0 || samus_contact_damage_index != 0)
            return;
        for (int pidx = 0; pidx != num_colls_to_check; pidx++)
        {
            collision_detection_index = (ushort)pidx;
            if (projectile_damage[pidx] == 0 || Sign16(projectile_type[pidx]) || !Sign16((projectile_type[pidx] & 0xF00) - 1792))
                continue;
            if ((projectile_dir[pidx] & 0x10) != 0)
                continue;
            if (abs16((ushort)(projectile_x_pos[pidx] - samus_x_pos)) - projectile_x_radius[pidx] < samus_x_radius && abs16((ushort)(projectile_y_pos[pidx] - samus_y_pos)) - projectile_y_radius[pidx] < samus_y_radius)
            {
                if ((projectile_type[pidx] & 0xFF00) != 768 && (projectile_type[pidx] & 0xFF00) != 1280)
                {
                    projectile_dir[pidx] |= 0x10;
                    Samus_DealDamage(SuitDamageDivision(projectile_damage[pidx]));
                    samus_invincibility_timer = 96;
                    samus_knockback_timer = 5;
                    ushort v0 = 0;
                    knockback_x_dir = (ushort)((short)(samus_x_pos - eproj_x_pos[v0 >> 1]) >= 0 ? 1 : 0);
                    return;
                }
                if (projectile_variables[pidx] == 8)
                    bomb_jump_dir = (ushort)(samus_x_pos == projectile_x_pos[pidx] ? 2 : (short)(samus_x_pos - projectile_x_pos[pidx]) < 0 ? 1 : 3);
            }
        }
    }

    public static void EprojSamusCollDetect()  // 0xA09894
    {
        enemy_processing_stage = 11;
        if (samus_invincibility_timer != 0 || samus_contact_damage_index != 0)
            return;
        for (int i = 17; i >= 0; i--)
            if (eproj_id[i] != 0 && (eproj_properties[i] & 0x2000) == 0 && eproj_radius[i] != 0)
            {
                ushort varE20 = (byte)eproj_radius[i];
                ushort varE22 = (byte)(eproj_radius[i] >> 8);
                if (abs16((ushort)(samus_x_pos - eproj_x_pos[i])) - samus_x_radius < varE20 && abs16((ushort)(samus_y_pos - eproj_y_pos[i])) - samus_y_radius < varE22)
                {
                    collision_detection_index = (ushort)(i * 2);
                    HandleEprojCollWithSamus((ushort)(i * 2));
                }
            }
    }

    public static void HandleEprojCollWithSamus(ushort k)  // 0xA09923
    {
        samus_invincibility_timer = Code(0xA09923, 96);
        samus_knockback_timer = 5;
        ushort v1 = *((ushort*)RomPtr(0x86, *(ushort*)((byte*)eproj_id + k)) + 5);
        if (v1 != 0)
        {
            int v2 = k >> 1;
            eproj_instr_list_ptr[v2] = v1;
            eproj_instr_timers[v2] = 1;
        }
        int v3 = k >> 1;
        if ((eproj_properties[v3] & 0x4000) == 0)
            *(ushort*)((byte*)eproj_id + k) = 0;
        Samus_DealDamage(SuitDamageDivision((ushort)(eproj_properties[v3] & 0xFFF)));
        knockback_x_dir = (ushort)((short)(samus_x_pos - eproj_x_pos[v3]) >= 0 ? 1 : 0);
    }

    public static void EprojProjCollDet()  // 0xA0996C
    {
        enemy_processing_stage = 12;
        if (projectile_counter == 0)
            return;
        for (int i = 17; i >= 0; i--)
        {
            if (eproj_id[i] == 0 || (eproj_properties[i] & 0x8000) == 0)
                continue;
            for (int j = 0; j < 5; j++)
            {
                if (eproj_flags[i] == 2)
                    break;
                ushort v4 = projectile_type[j];
                if (v4 != 0 && (v4 & 0xF00) != 768 && (v4 & 0xF00) != 1280 && Sign16((v4 & 0xF00) - 1792))
                    if ((eproj_x_pos[i] & 0xFFE0) == (projectile_x_pos[j] & 0xFFE0) && (eproj_y_pos[i] & 0xFFE0) == (projectile_y_pos[j] & 0xFFE0))
                        HandleEprojCollWithProj((ushort)(i * 2), (ushort)(j * 2));
            }
        }
    }

    public static void HandleEprojCollWithProj(ushort k, ushort j)  // 0xA099F9
    {
        int i = j >> 1;
        if ((projectile_type[i] & 8) == 0)
            projectile_dir[i] |= 0x10;
        if (eproj_flags[k >> 1] == 1)
        {
            int v4 = k >> 1;
            CreateSpriteAtPos(projectile_x_pos[v4], projectile_y_pos[v4], 6, 0);
            QueueSfx1_Max6(0x3D);
        }
        else
        {
            int j_2 = k >> 1;
            eproj_G[j_2] = projectile_type[i];
            eproj_instr_list_ptr[j_2] = get_EprojDef(eproj_id[j_2])->shot_instruction_list;
            eproj_instr_timers[j_2] = 1;
            eproj_pre_instr[j_2] = Low(Fn.EprojPreInstr_nullsub_83);
            eproj_properties[j_2] &= 0xFFF;
        }
    }

    public static void CallHitboxTouch(uint ea)
    {
        switch (ea)
        {
            case Fn.Enemy_NormalTouchAI_A0: Enemy_NormalTouchAI_A0(); return;
            case Fn.MaridiaLargeSnail_Func_12: MaridiaLargeSnail_Func_12(); return;
            case Fn.MaridiaLargeSnail_Touch: MaridiaLargeSnail_Touch(); return;
            case Fn.Enemy_NormalTouchAI_A4: Enemy_NormalTouchAI_A4(); return;
            case Fn.Crocomire_Func_92: Crocomire_Func_92(); return;
            case Fn.nullsub_34: return;
            case Fn.nullsub_170_A5: return;
            case Fn.Draygon_Touch: Draygon_Touch(); return;
            case Fn.SporeSpawn_Touch: SporeSpawn_Touch(); return;
            case Fn.sub_A6DF59: sub_A6DF59(); return;
            case Fn.CeresSteam_Touch: CeresSteam_Touch(); return;
            case Fn.nullsub_170_A7: return;
            case Fn.Kraid_Touch_ArmFoot: Kraid_Touch_ArmFoot(); return;
            case Fn.KraidsArm_Touch: KraidsArm_Touch(); return;
            case Fn.Phantoon_Touch: Phantoon_Touch(); return;
            case Fn.nullsub_47: return;
            case Fn.MotherBrainsBrain_Touch: MotherBrainsBrain_Touch(); return;
            case Fn.GoldTorizo_Touch: GoldTorizo_Touch(); return;
            case Fn.WalkingSpacePirates_Touch: WalkingSpacePirates_Touch(); return;
            default: Unreachable(); break;
        }
    }

    public static void CallHitboxShot(uint ea, ushort j)  // 0xA09D17
    {
        switch (ea)
        {
            case Fn.Enemy_NormalShotAI_A0: Enemy_NormalShotAI_A0(); return;
            case Fn.nullsub_170_A2: return;
            case Fn.MaridiaLargeSnail_Shot: MaridiaLargeSnail_Shot(); return;
            case Fn.Enemy_NormalShotAI_A4: Enemy_NormalShotAI_A4(); return;
            case Fn.Crocomire_Func_93: Crocomire_Func_93(); return;
            case Fn.Crocomire_Func_94: Crocomire_Func_94(); return;
            case Fn.Crocomire_Func_95: Crocomire_Func_95(); return;
            case Fn.Crocomire_Func_1: Crocomire_Func_1(); return;
            case Fn.Enemy_NormalShotAI_A5: Enemy_NormalShotAI_A5(); return;
            case Fn.CreateADudShot_A5: CreateADudShot(); return;
            case Fn.nullsub_170_A5: return;
            case Fn.Draygon_Shot: Draygon_Shot(); return;
            case Fn.SporeSpawn_Shot: SporeSpawn_Shot(); return;
            case Fn.nullsub_170_A6: return;
            case Fn.Ridley_Shot: Ridley_Shot(); return;
            case Fn.nullsub_170_A7: return;
            case Fn.nullsub_43: return;
            case Fn.Kraid_Arm_Shot: Kraid_Arm_Shot(j); return;
            case Fn.Phantoon_Shot: Phantoon_Shot(); return;
            case Fn.MotherBrainsBody_Shot: MotherBrainsBody_Shot(); return;
            case Fn.MotherBrainsBrain_Shot: MotherBrainsBrain_Shot(); return;
            case Fn.Torizo_Shot: Torizo_Shot(); return;
            case Fn.nullsub_271: return;
            case Fn.Torizo_Func_8: Torizo_Func_8(); return;
            case Fn.WalkingSpacePirates_Shot: WalkingSpacePirates_Shot(); return;
            case Fn.WalkingSpacePirates_87C8: WalkingSpacePirates_87C8(); return;
            case Fn.WalkingSpacePirates_883E: WalkingSpacePirates_883E(); return;
            default: Unreachable(); break;
        }
    }

    public static void EnemySamusCollHandler_Multibox()  // 0xA09A5A
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 6;
        if (E->spritemap_pointer == 0)
            return;
        ushort touch_ai = get_EnemyDef_A2(E->enemy_ptr)->touch_ai;
        if (touch_ai == Low(Fn.nullsub_170) || touch_ai == Low(Fn.nullsub_169))
            return;
        if (samus_contact_damage_index != 0)
            samus_invincibility_timer = 0;
        else if (samus_invincibility_timer != 0)
            return;
        if (!Sign16(E->spritemap_pointer))
            return;
        ushort samus_right_border_coll = (ushort)(samus_x_radius + samus_x_pos);
        ushort samus_left_border_coll = (ushort)(samus_x_pos - samus_x_radius);
        ushort samus_bottom_border_coll = (ushort)(samus_y_radius + samus_y_pos);
        ushort samus_top_border_coll = (ushort)(samus_y_pos - samus_y_radius);
        int n = *RomPtrWithBank(E->bank, E->spritemap_pointer);
        ushort enemy_spritemap_entry_pointer = (ushort)(E->spritemap_pointer + 2);
        do
        {
            ExtendedSpriteMap* ES = get_ExtendedSpriteMap(E->bank, enemy_spritemap_entry_pointer);
            ushort coll_x_pos = (ushort)(ES->xpos + E->x_pos);
            ushort coll_y_pos = (ushort)(ES->ypos + E->y_pos);
            byte* p = RomPtrWithBank(E->bank, ES->hitbox_ptr_);
            int m = Word(p);
            for (Hitbox* hb = (Hitbox*)(p + 2); m != 0; m--, hb++)
                if ((short)(hb->left + coll_x_pos - samus_right_border_coll) < 0 && (short)(hb->right + coll_x_pos - samus_left_border_coll) >= 0 && (short)(hb->top + coll_y_pos - samus_bottom_border_coll) < 0 && (short)(hb->bottom + coll_y_pos - samus_top_border_coll) >= 0)
                {
                    CallHitboxTouch((uint)(E->bank << 16 | hb->func_ptr));
                    return;
                }
            enemy_spritemap_entry_pointer += 8;
        }
        while (--n != 0);
    }

    public static void EprojCollHandler_Multibox()  // 0xA09B7F
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 3;
        if (projectile_counter == 0 || E->spritemap_pointer == 0 || E->spritemap_pointer == addr_kExtendedSpritemap_Nothing_A0)
            return;
        ushort shot_ai = get_EnemyDef_A2(E->enemy_ptr)->shot_ai;
        if (shot_ai == Low(Fn.nullsub_170) || shot_ai == Low(Fn.nullsub_169))
            return;
        if ((E->properties & 0x400) != 0 || E->invincibility_timer != 0 || E->enemy_ptr == addr_kEnemyDef_DAFF)
            return;
        for (int pidx = 0; pidx < 5; pidx++)
        {
            ushort v4 = projectile_type[pidx];
            if (!(v4 != 0 && (v4 & 0xF00) != 768 && (v4 & 0xF00) != 1280 && Sign16((v4 & 0xF00) - 1792)))
                continue;
            if (!Sign16(E->spritemap_pointer))
                Unreachable();
            byte* esep = RomPtrWithBank(E->bank, E->spritemap_pointer);
            int n = esep[0];
            for (ExtendedSpriteMap* ES = (ExtendedSpriteMap*)(esep + 2); n != 0; n--, ES++)
            {
                ushort coll_x_pos = (ushort)(ES->xpos + E->x_pos);
                ushort coll_y_pos = (ushort)(ES->ypos + E->y_pos);
                byte* p = RomPtrWithBank(E->bank, ES->hitbox_ptr_);
                int m = Word(p);
                for (Hitbox* hb = (Hitbox*)(p + 2); m != 0; m--, hb++)
                    if ((short)(projectile_x_radius[pidx] + projectile_x_pos[pidx] - (coll_x_pos + hb->left)) >= 0 && (short)(projectile_x_pos[pidx] - projectile_x_radius[pidx] - (coll_x_pos + hb->right)) < 0 && (short)(projectile_y_radius[pidx] + projectile_y_pos[pidx] - (coll_y_pos + hb->top)) >= 0 && (short)(projectile_y_pos[pidx] - projectile_y_radius[pidx] - (coll_y_pos + hb->bottom)) < 0)
                    {
                        if ((projectile_type[pidx] & 0xF00) == 512)
                        {
                            earthquake_timer = Code(0xA09CB1, 30);
                            earthquake_type = Code(0xA09CB7, 18);
                        }
                        if ((E->properties & 0x1000) != 0 || (projectile_type[pidx] & 8) == 0)
                            projectile_dir[pidx] |= 0x10;
                        collision_detection_index = (ushort)pidx;
                        CallHitboxShot((uint)(E->bank << 16 | hb->func_ptrA), (ushort)(pidx * 2));
                        return;
                    }
            }
        }
    }

    public static void EnemyBombCollHandler_Multibox()  // 0xA09D23
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 4;
        if (E->spritemap_pointer == 0 || (E->properties & 0x400) != 0 || E->invincibility_timer != 0)
            return;
        ushort shot_ai = get_EnemyDef_A2(E->enemy_ptr)->shot_ai;
        if (shot_ai == Low(Fn.nullsub_170) || shot_ai == Low(Fn.nullsub_169) || bomb_counter == 0)
            return;
        for (int pidx = 5; pidx != 10; pidx++)
        {
            if (projectile_x_pos[pidx] == 0)
                continue;
            ushort v4 = projectile_type[pidx];
            if (!(v4 != 0 && (v4 & 0xF00) == 1280 && projectile_variables[pidx] == 0))
                continue;
            if (!Sign16(E->spritemap_pointer))
                Unreachable();
            byte* esep = RomPtrWithBank(E->bank, E->spritemap_pointer);
            int n = Word(esep);
            for (ExtendedSpriteMap* ES = (ExtendedSpriteMap*)(esep + 2); n != 0; n--, ES++)
            {
                ushort coll_x_pos = (ushort)(ES->xpos + E->x_pos);
                ushort coll_y_pos = (ushort)(ES->ypos + E->y_pos);
                byte* p = RomPtrWithBank(E->bank, ES->hitbox_ptr_);
                int m = Word(p);
                for (Hitbox* hb = (Hitbox*)(p + 2); m != 0; m--, hb++)
                    if ((short)(projectile_x_radius[pidx] + projectile_x_pos[pidx] - (coll_x_pos + hb->left)) >= 0 && (short)(projectile_x_pos[pidx] - projectile_x_radius[pidx] - (coll_x_pos + hb->right)) < 0 && (short)(projectile_y_radius[pidx] + projectile_y_pos[pidx] - (coll_y_pos + hb->top)) >= 0 && (short)(projectile_y_pos[pidx] - projectile_y_radius[pidx] - (coll_y_pos + hb->bottom)) < 0)
                    {
                        projectile_dir[pidx] |= 0x10;
                        collision_detection_index = (ushort)pidx;
                        CallHitboxShot((uint)(E->bank << 16 | hb->func_ptrA), (ushort)(pidx * 2));
                        return;
                    }
            }
        }
    }

    public static PairU16 GrappleBeam_CollDetect_Enemy()  // 0xA09E9A
    {
        ushort grapple_ai;
        EnemyData* E;
        CallSomeSamusCode(0xD);
        collision_detection_index = 0;
        for (int i = 0; ; i++)
        {
            cur_enemy_index = interactive_enemy_indexes[i];
            if (cur_enemy_index == 0xFFFF)
                return new PairU16 { k = 0, j = 0 };
            E = gEnemyData(cur_enemy_index);
            if (E->invincibility_timer == 0)
            {
                ushort v5 = abs16((ushort)(E->x_pos - grapple_beam_end_x_pos));
                bool v6 = v5 < E->x_width;
                ushort v7 = (ushort)(v5 - E->x_width);
                if (v6 || v7 < 8)
                {
                    ushort v8 = abs16((ushort)(E->y_pos - grapple_beam_end_y_pos));
                    v6 = v8 < E->y_height;
                    ushort v9 = (ushort)(v8 - E->y_height);
                    if (v6 || v9 < 8)
                        break;
                }
            }
        }
        E->ai_handler_bits = 1;
        ushort v0 = 0;
        ushort enemy_ptr = E->enemy_ptr;
        grapple_ai = get_EnemyDef_A2(E->enemy_ptr)->grapple_ai;
        if (grapple_ai != Low(Fn.Enemy_GrappleReact_NoInteract_A0))
        {
            v0 = 1;
            if (grapple_ai != Low(Fn.Enemy_GrappleReact_SamusLatchesOn_A0))
            {
                v0 = 2;
                if (grapple_ai != Low(Fn.Enemy_GrappleReact_KillEnemy_A0))
                {
                    v0 = 3;
                    if (grapple_ai != Low(Fn.Enemy_GrappleReact_CancelBeam_A0))
                    {
                        v0 = 4;
                        if (grapple_ai != Low(Fn.Enemy_GrappleReact_SamusLatchesNoInvinc_A0))
                        {
                            v0 = 5;
                            if (grapple_ai != Low(Fn.Enemy_GrappleReact_SamusLatchesParalyze_A0))
                            {
                                v0 = 6;
                                if (grapple_ai != Low(Fn.Enemy_GrappleReact_HurtSamus_A0))
                                    v0 = 0;
                            }
                        }
                    }
                }
            }
        }
        if (v0 == 1 || v0 == 4 || v0 == 5)
        {
            EnemyData* v11 = gEnemyData(cur_enemy_index);
            grapple_beam_end_x_pos = v11->x_pos;
            grapple_beam_end_y_pos = v11->y_pos;
        }
        return new PairU16 { k = v0, j = enemy_ptr };
    }

    public static void SwitchEnemyAiToMainAi()  // 0xA09F6D
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        E->ai_handler_bits = 0;
        E->invincibility_timer = 0;
        E->frozen_timer = 0;
        E->shake_timer = 0;
    }

    public static void SamusLatchesOnWithGrapple()  // 0xA09F7D
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        grapple_beam_end_x_pos = E->x_pos;
        grapple_beam_end_y_pos = E->y_pos;
        if (E->frozen_timer != 0)
            E->ai_handler_bits = 4;
        else
        {
            EnemyDef* ED = get_EnemyDef_A2(E->enemy_ptr);
            E->flash_timer = (ushort)(ED->hurt_ai_time != 0 ? ED->hurt_ai_time : 4);
            E->ai_handler_bits = 0;
        }
    }

    public static void EnemyGrappleDeath()  // 0xA09FC4
    {
        gEnemySpawnData(cur_enemy_index)->cause_of_death = 4;
        EnemyDeathAnimation(cur_enemy_index, 0);
        gEnemyData(cur_enemy_index)->ai_handler_bits = 0;
    }

    public static void Enemy_SwitchToFrozenAi()  // 0xA09FDF
    {
        gEnemyData(cur_enemy_index)->ai_handler_bits = 4;
    }

    public static void SamusLatchesOnWithGrappleNoInvinc()  // 0xA09FE9
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        if (E->frozen_timer != 0)
            E->ai_handler_bits = 4;
        else
        {
            CallEnemyAi((uint)(E->bank << 16 | get_EnemyDef_A2(E->enemy_ptr)->main_ai));
            E->ai_handler_bits = 0;
        }
        grapple_beam_end_x_pos = E->x_pos;
        grapple_beam_end_y_pos = E->y_pos;
    }

    public static void SamusHurtFromGrapple()  // 0xA0A070
    {
        gEnemyData(cur_enemy_index)->ai_handler_bits = 4;
    }

    public static void EnemySamusCollHandler()  // 0xA0A07A
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 9;
        if (E->spritemap_pointer == 0)
            return;
        if (samus_contact_damage_index != 0)
            samus_invincibility_timer = 0;
        else if (samus_invincibility_timer != 0)
        {
            if (E->enemy_ptr != addr_kEnemyDef_DAFF)
                return;
            ushort some_flag = gEnemySpawnData(cur_enemy_index)->some_flag;
            if (some_flag == 0 || some_flag == 8)
                return;
        }
        EnemyDef* ED = get_EnemyDef_A2(E->enemy_ptr);
        if (ED->touch_ai == Low(Fn.nullsub_170) || ED->touch_ai == Low(Fn.nullsub_169))
            return;
        if (abs16((ushort)(samus_x_pos - E->x_pos)) - samus_x_radius < E->x_width && abs16((ushort)(samus_y_pos - E->y_pos)) - samus_y_radius < E->y_height)
            if (E->enemy_ptr == addr_kEnemyDef_DAFF || E->frozen_timer == 0)
                CallEnemyAi((uint)(E->bank << 16 | ED->touch_ai));
    }

    public static void EprojCollHandler()  // 0xA0A143
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 7;
        if (projectile_counter == 0)
            return;
        if (E->spritemap_pointer == 0 || E->spritemap_pointer == addr_kSpritemap_Nothing_A0 || (E->properties & 0x400) != 0 || E->enemy_ptr == addr_kEnemyDef_DAFF || E->invincibility_timer != 0)
            return;
        for (int pidx = 0; pidx < 5; pidx++)
        {
            ushort j = projectile_type[pidx];
            if (j != 0 && (j & 0xF00) != 768 && (j & 0xF00) != 1280 && Sign16((j & 0xF00) - 1792))
            {
                ushort x = abs16((ushort)(projectile_x_pos[pidx] - E->x_pos));
                ushort y = abs16((ushort)(projectile_y_pos[pidx] - E->y_pos));
                if (x - projectile_x_radius[pidx] < E->x_width)
                    if (y - projectile_y_radius[pidx] < E->y_height)
                    {
                        if ((projectile_type[pidx] & 0xF00) == 512)
                        {
                            earthquake_timer = Code(0xA0A1E3, 30);
                            earthquake_type = Code(0xA0A1E9, 18);
                        }
                        if ((E->properties & 0x1000) != 0 || (projectile_type[pidx] & 8) == 0)
                            projectile_dir[pidx] |= 0x10;
                        collision_detection_index = (ushort)pidx;
                        CallEnemyAi((uint)(E->bank << 16 | get_EnemyDef_A2(E->enemy_ptr)->shot_ai));
                        return;
                    }
            }
        }
    }

    public static void EnemyBombCollHandler()  // 0xA0A236
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        enemy_processing_stage = 8;
        if (bomb_counter == 0 || E->spritemap_pointer == 0 || E->invincibility_timer != 0 || E->enemy_ptr == addr_kEnemyDef_DAFF)
            return;
        for (int pidx = 5; pidx < 10; pidx++)
        {
            if (projectile_type[pidx] == 0 || projectile_variables[pidx] != 0 || (projectile_type[pidx] & 0xF00) != 1280 && (projectile_type[pidx] & 0x8000) == 0)
                continue;
            if (abs16((ushort)(projectile_x_pos[pidx] - E->x_pos)) - projectile_x_radius[pidx] < E->x_width && abs16((ushort)(projectile_y_pos[pidx] - E->y_pos)) - projectile_y_radius[pidx] < E->y_height)
            {
                collision_detection_index = (ushort)pidx;
                projectile_dir[pidx] |= 0x10;
                CallEnemyAi((uint)(E->bank << 16 | get_EnemyDef_A2(E->enemy_ptr)->shot_ai));
                return;
            }
        }
    }

    public static void ProcessEnemyPowerBombInteraction()  // 0xA0A306
    {
        enemy_processing_stage = 5;
        ushort rx = (byte)(power_bomb_explosion_radius >> 8);
        ushort ry = (ushort)(rx + (rx >> 1) + (rx & 1) >> 1);   // LSR, then ADC: the bit shifted out too, that sm leaves out
        for (int i = 0x7c0; rx != 0 && i >= 0; i -= 0x40)
        {
            EnemyData* E = gEnemyData(i);
            if (E->invincibility_timer != 0 || E->enemy_ptr == 0 || E->enemy_ptr == addr_kEnemyDef_DAFF)
                continue;
            EnemyDef* ED = get_EnemyDef_A2(E->enemy_ptr);
            if ((get_Vulnerability((ushort)(ED->vulnerability_ptr != 0 ? ED->vulnerability_ptr : addr_stru_B4EC1C))->power_bomb & 0x7F) == 0)
                continue;
            if (abs16((ushort)(power_bomb_explosion_x_pos - E->x_pos)) < rx && abs16((ushort)(power_bomb_explosion_y_pos - E->y_pos)) < ry)
            {
                cur_enemy_index = (ushort)i;
                ushort func = ED->powerbomb_reaction != 0 ? ED->powerbomb_reaction : Low(Fn.Enemy_NormalPowerBombAI_A0);
                CallEnemyAi((uint)(E->bank << 16 | func));
                E->properties |= 0x800;
            }
        }
    }

    public static void EnemyDeathAnimation(ushort k, ushort a)  // 0xA0A3AF
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        if (E->ai_handler_bits == 1)
            grapple_beam_function = Low(Fn.GrappleBeam_Func2);
        if (!Sign16(a - 5))
            a = 0;
        SpawnEprojWithGfx(a, cur_enemy_index, addr_kEproj_EnemyDeathExplosion);
        ushort r18 = (ushort)(E->properties & 0x4000);
        Fill(E, 0, 64);
        if (r18 != 0)
        {
            E->enemy_ptr = addr_kEnemyDef_DAFF;
            E->bank = 0xa3;
        }
        num_enemies_killed_in_room++;
    }

    public static void RinkasDeathAnimation(ushort a)  // 0xA0A410
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        if (!Sign16(a - 3))
            a = 0;
        SpawnEprojWithGfx(a, cur_enemy_index, addr_kEproj_EnemyDeathExplosion);
        ushort r18 = (ushort)(E->properties & 0x4000);
        Fill(E, 0, 64);
        if (r18 != 0)
        {
            E->enemy_ptr = addr_kEnemyDef_DAFF;
            E->bank = 0xa3;
        }
    }

    public static ushort SuitDamageDivision(ushort a)  // 0xA0A45E
    {
        if ((equipped_items & 0x20) != 0)
            return (ushort)(a >> 2);
        if ((equipped_items & 1) != 0)
            return (ushort)(a >> 1);
        return a;
    }

    public static void NormalEnemyTouchAi()  // 0xA0A477
    {
        NormalEnemyTouchAiSkipDeathAnim();
        if (gEnemyData(cur_enemy_index)->health == 0)
        {
            gEnemySpawnData(cur_enemy_index)->cause_of_death = 6;
            EnemyDeathAnimation(cur_enemy_index, 1);
        }
    }

    public static void NormalEnemyTouchAiSkipDeathAnim_CurEnemy()  // 0xA0A497
    {
        NormalEnemyTouchAiSkipDeathAnim();
    }

    public static void NormalEnemyTouchAiSkipDeathAnim()  // 0xA0A4A1
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        EnemyDef* ED = get_EnemyDef_A2(E->enemy_ptr);
        if (samus_contact_damage_index == 0)
        {
            Samus_DealDamage(SuitDamageDivision(ED->damage));
            samus_invincibility_timer = Code(0xA0A575, 96);
            samus_knockback_timer = 5;
            knockback_x_dir = (ushort)((short)(samus_x_pos - E->x_pos) >= 0 ? 1 : 0);
            return;
        }
        ushort r20 = (ushort)(samus_contact_damage_index + 15);
        ushort r22;
        if (samus_contact_damage_index == 1)
            r22 = 500;
        else if (samus_contact_damage_index == 2)
            r22 = 300;
        else if (samus_contact_damage_index == 3)
            r22 = Code(0xA0A4C2, 2000);
        else
        {
            ++r20;
            if (samus_contact_damage_index == 4)
                CallSomeSamusCode(4);
            r22 = 200;
        }
        ushort vp = (ushort)(ED->vulnerability_ptr != 0 ? ED->vulnerability_ptr : addr_stru_B4EC1C);
        last_enemy_power = *(ushort*)&get_Vulnerability((ushort)(r20 + vp))->power;
        ushort varE32 = (ushort)(last_enemy_power & 0x7F);
        if ((last_enemy_power & 0x7F) != 0)
        {
            ushort dmg = (ushort)((r22 >> 1) * varE32);
            if (dmg != 0)
            {
                E->flash_timer = (ushort)(ED->hurt_ai_time != 0 ? ED->hurt_ai_time : 4);
                E->ai_handler_bits |= kEnemyAiBits_Hurt;
                samus_invincibility_timer = 0;
                samus_knockback_timer = 0;
                E->health = (ushort)((short)(E->health - dmg) < 0 ? 0 : (short)(E->health - dmg));
                QueueSfx2_Max1(Code(0xA0A55A, 0xB));
            }
        }
    }

    public static void NormalEnemyPowerBombAi()  // 0xA0A597
    {
        NormalEnemyPowerBombAiSkipDeathAnim();
        if (gEnemyData(cur_enemy_index)->health == 0)
        {
            gEnemySpawnData(cur_enemy_index)->cause_of_death = 3;
            EnemyDeathAnimation(cur_enemy_index, 0);
        }
    }

    public static void NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy()  // 0xA0A5B7
    {
        NormalEnemyPowerBombAiSkipDeathAnim();
    }

    public static void NormalEnemyPowerBombAiSkipDeathAnim()  // 0xA0A5C1
    {
        EnemyDef* EnemyDef_A2;
        short hurt_ai_time;
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        ushort vulnerability_ptr = get_EnemyDef_A2(v0->enemy_ptr)->vulnerability_ptr;
        if (vulnerability_ptr == 0)
            vulnerability_ptr = 0xec1c;
        byte power_bomb = get_Vulnerability(vulnerability_ptr)->power_bomb;
        if (power_bomb != 255)
        {
            ushort varE32 = (ushort)(power_bomb & 0x7F);
            if ((power_bomb & 0x7F) != 0)
            {
                uint ttt = (uint)(100 * varE32);
                if (ttt != 0)
                {
                    gEnemyData(cur_enemy_index)->invincibility_timer = 48;
                    EnemyData* j = gEnemyData(cur_enemy_index);
                    EnemyDef_A2 = get_EnemyDef_A2(j->enemy_ptr);
                    hurt_ai_time = EnemyDef_A2->hurt_ai_time;
                    if (EnemyDef_A2->hurt_ai_time == 0)
                        hurt_ai_time = 4;
                    EnemyData* v6 = gEnemyData(cur_enemy_index);
                    v6->flash_timer = (ushort)(hurt_ai_time + 8);
                    v6->ai_handler_bits |= 2;
                    ushort health = v6->health;
                    bool v9 = health < ttt;
                    ushort v8 = (ushort)(health - ttt);
                    v9 = !v9;
                    if (v8 == 0 || !v9)
                        v8 = 0;
                    v6->health = v8;
                }
            }
        }
    }

    public static void NormalEnemyShotAi()  // 0xA0A63D
    {
        ushort varE2E = NormalEnemyShotAiSkipDeathAnim();
        EnemyData* E = gEnemyData(cur_enemy_index);
        if (varE2E != 0)
            CreateSpriteAtPos(E->x_pos, E->y_pos, 55, 0);
        if (E->health == 0)
        {
            ushort j = (ushort)((byte)(projectile_type[collision_detection_index] >> 8) & 0xF);
            gEnemySpawnData(cur_enemy_index)->cause_of_death = j;
            ushort death_anim = 2;
            if (j == 2)
            {
                EnemyDef* ED = get_EnemyDef_A2(E->enemy_ptr);
                if (!Sign16(ED->death_anim - 3))
                    death_anim = ED->death_anim;
            }
            else
                death_anim = get_EnemyDef_A2(E->enemy_ptr)->death_anim;
            EnemyDeathAnimation(E->enemy_ptr, death_anim);
        }
    }

    public static void NormalEnemyShotAiSkipDeathAnim_CurEnemy()  // 0xA0A6A7
    {
        NormalEnemyShotAiSkipDeathAnim();
    }

    public static void EnemyFunc_A6B4_UsedBySporeSpawn()  // 0xA0A6B4
    {
        ushort varE2E = NormalEnemyShotAiSkipDeathAnim();
        if (varE2E != 0)
        {
            EnemyData* ED = gEnemyData(cur_enemy_index);
            CreateSpriteAtPos(ED->x_pos, ED->y_pos, 55, 0);
        }
    }

    public static ushort NormalEnemyShotAiSkipDeathAnim()  // 0xA0A6DE
    {
        ushort varE2E = 0;
        short v5 = 0;
        short v6 = 0;
        short v9 = 0;
        EnemyDef* EnemyDef_A2 = null;
        short hurt_ai_time = 0;
        short v20 = 0;
        ushort varE32 = 0;
        int v0 = 0;
        ushort pd = 0;
        ushort r18 = 0;
        EnemyData* j = null;
        ushort vulnerability_ptr = 0;
        ushort r20 = 0;
        uint ttt = 0;
        ushort r42 = 0;
        EnemyData* v10 = null;
        EnemyData* v13 = null;
        ushort hurt_sfx = 0;
        ushort v15 = 0;
        EnemyData* v16 = null;
        ushort health = 0;
        bool v19 = false;
        ushort v18 = 0;
        int v7 = 0;
        byte charged_beam = 0;
        ushort v4 = 0;
        EnemyData* v8 = null;
        varE2E = 0;
        v0 = collision_detection_index;
        pd = projectile_damage[v0];
        r18 = projectile_type[v0];
        j = gEnemyData(cur_enemy_index);
        vulnerability_ptr = get_EnemyDef_A2(j->enemy_ptr)->vulnerability_ptr;
        if (vulnerability_ptr == 0)
            vulnerability_ptr = addr_stru_B4EC1C;
        r20 = vulnerability_ptr;
        if ((r18 & 0xF00) == 0)
            goto end_1;
        v5 = (short)(r18 & 0xF00);
        if ((r18 & 0xF00) == 256 || v5 == 512)
        {
            v6 = (short)((r18 & 0xF00) >> 8);
            varE32 = (ushort)(get_Vulnerability((ushort)(r20 + v6))->plasma_ice_wave & 0x7F);
        }
        else if (v5 == 1280)
            varE32 = (ushort)(get_Vulnerability(r20)->bomb & 0x7F);
        else
        {
            if (v5 != 768)
                goto LABEL_18;
            varE32 = (ushort)(get_Vulnerability(r20)->power_bomb & 0x7F);
        }
        LABEL_9:
        ;
        ttt = (uint)(pd >> 1) * (uint)varE32;
        r42 = (ushort)ttt;
        if (r42 != 0)
        {
            pd = r42;
            v10 = gEnemyData(cur_enemy_index);
            EnemyDef_A2 = get_EnemyDef_A2(v10->enemy_ptr);
            hurt_ai_time = EnemyDef_A2->hurt_ai_time;
            if (EnemyDef_A2->hurt_ai_time == 0)
                hurt_ai_time = 4;
            v13 = gEnemyData(cur_enemy_index);
            v13->flash_timer = (ushort)(hurt_ai_time + 8);
            v13->ai_handler_bits |= 2;
            if (v13->frozen_timer == 0)
            {
                hurt_sfx = get_EnemyDef_A2(v13->enemy_ptr)->hurt_sfx;
                if (hurt_sfx != 0)
                    QueueSfx2_Max3(hurt_sfx);
                ++varE2E;
            }
            v15 = cur_enemy_index;
            if ((projectile_type[collision_detection_index] & 8) != 0)
                gEnemyData(cur_enemy_index)->invincibility_timer = 16;
            v16 = gEnemyData(v15);
            health = v16->health;
            v19 = health < pd;
            v18 = (ushort)(health - pd);
            v19 = !v19;
            if (v18 == 0 || !v19)
            {
                if ((projectile_type[collision_detection_index] & 2) != 0 && (last_enemy_power & 0xF0) != 128 && v16->frozen_timer == 0)
                {
                    v20 = 400;
                    if (area_index == 2)
                        v20 = 300;
                    v16->frozen_timer = (ushort)v20;
                    v16->ai_handler_bits |= 4;
                    v16->invincibility_timer = 10;
                    QueueSfx3_Max3(0xA);
                    return varE2E;
                }
                v18 = 0;
            }
            v16->health = v18;
            return varE2E;
        }
        LABEL_18:
        ;
        v7 = collision_detection_index;
        projectile_dir[v7] |= 0x10;
        CreateSpriteAtPos(projectile_x_pos[v7], projectile_y_pos[v7], 6, 0);
        QueueSfx1_Max3(0x3D);
        return varE2E;
        end_1:
        ;
        last_enemy_power = get_Vulnerability((ushort)(r20 + (r18 & 0xF)))->power;
        varE32 = (ushort)(last_enemy_power & 0x7F);
        if (last_enemy_power != 255)
        {
            if ((r18 & 0x10) != 0)
            {
                charged_beam = get_Vulnerability(r20)->charged_beam;
                if (charged_beam == 255)
                    goto LABEL_18;
                v4 = (ushort)(charged_beam & 0xF);
                if (v4 == 0)
                    goto LABEL_18;
                varE32 = v4;
            }
            goto LABEL_9;
        }
        v8 = gEnemyData(cur_enemy_index);
        if (v8->frozen_timer == 0)
            QueueSfx3_Max3(0xA);
        v9 = (short)Code(0xA0A88A, 400);
        if (area_index == 2)
            v9 = (short)Code(0xA0A895, 300);
        v8->frozen_timer = (ushort)v9;
        v8->ai_handler_bits |= 4;
        v8->invincibility_timer = 10;
        return varE2E;
    }

    public static void CreateDudShot()  // 0xA0A8BC
    {
        int v0 = collision_detection_index;
        CreateSpriteAtPos(projectile_x_pos[v0], projectile_y_pos[v0], 6, 0);
        QueueSfx1_Max3(0x3D);
        projectile_dir[collision_detection_index] |= 0x10;
    }

    public static CheckSolidEnemyColl_Result Samus_CheckSolidEnemyColl(int amt)  // 0xA0A8F0
    {
        short v18 = 0;
        ushort r18 = 0;
        ushort r20 = 0;
        ushort varE32 = 0;
        PositionAndWidth pos = default;
        bool i = false;
        bool j = false;
        bool v4 = false;
        bool v5 = false;
        int i_2 = 0;
        ushort v7 = 0;
        EnemyData* ED = null;
        ushort* v9 = null;
        ushort* v10 = null;
        ushort v11 = 0;
        bool v12 = false;
        ushort v13 = 0;
        ushort v14 = 0;
        ushort v15 = 0;
        int v23 = 0;
        int v25 = 0;
        r18 = (ushort)(amt >> 16);
        r20 = (ushort)amt;
        if (interactive_enemy_indexes_write_ptr == 0)
            return new CheckSolidEnemyColl_Result { collision = 0, amt = amt };
        switch (samus_collision_direction & 3)
        {
            case 0:
                pos.x_pos = (ushort)(samus_x_pos - r18);
                i = samus_x_subpos == r20;
                if (samus_x_subpos < r20)
                    i = pos.x_pos-- == 1;
                if (!i)
                    --pos.x_pos;
                pos.y_pos = samus_y_pos;
                pos.y_subpos = samus_y_subpos;
                break;
            case 1:
                pos.x_pos = (ushort)(samus_x_pos + r18);
                j = samus_x_subpos + r20 == 0;
                if (__CFADD__uint16(samus_x_subpos, r20))
                    j = pos.x_pos++ == 0xFFFF;
                if (!j)
                    ++pos.x_pos;
                pos.y_pos = samus_y_pos;
                pos.y_subpos = samus_y_subpos;
                break;
            case 2:
                pos.y_pos = (ushort)(samus_y_pos - r18);
                v4 = samus_y_subpos == r20;
                if (samus_y_subpos < r20)
                    v4 = pos.y_pos-- == 1;
                if (!v4)
                    --pos.y_pos;
                pos.x_pos = samus_x_pos;
                pos.x_subpos = samus_x_subpos;
                break;
            case 3:
                pos.y_pos = (ushort)(samus_y_pos + r18);
                v5 = samus_y_subpos + r20 == 0;
                if (__CFADD__uint16(samus_y_subpos, r20))
                    v5 = pos.y_pos++ == 0xFFFF;
                if (!v5)
                    ++pos.y_pos;
                pos.x_pos = samus_x_pos;
                pos.x_subpos = samus_x_subpos;
                break;
            default: Unreachable(); break;
        }
        pos.width = samus_x_radius;
        pos.height = samus_y_radius;
        collision_detection_index = 0;
        for (i_2 = 0; ; i_2++)
        {
            v7 = interactive_enemy_indexes[i_2];
            if (v7 == 0xFFFF)
                break;
            collision_detection_index = v7;
            ED = gEnemyData(v7);
            if (ED->frozen_timer == 0 && (ED->properties & 0x8000) == 0)
                continue;
            v9 = &ED->x_pos;
            v10 = &pos.x_pos;
            v11 = abs16((ushort)(*v9 - *v10));
            v12 = v11 < *(v9 + 4);
            v13 = (ushort)(v11 - *(v9 + 4));
            if (v12 || v13 < *(v10 + 4))
            {
                v14 = abs16((ushort)(*(v9 + 2) - *(v10 + 2)));
                v12 = v14 < *(v9 + 5);
                v15 = (ushort)(v14 - *(v9 + 5));
                if (v12 || v15 < *(v10 + 5))
                    switch (samus_collision_direction & 3)
                    {
                        case 0:
                            varE32 = (ushort)(ED->x_width + ED->x_pos);
                            v18 = (short)(samus_x_pos - samus_x_radius - varE32);
                            if (samus_x_pos - samus_x_radius == varE32)
                                goto LABEL_57;
                            if ((short)(samus_x_pos - samus_x_radius - varE32) >= 0)
                                goto LABEL_58;
                            break;
                        case 1:
                            varE32 = (ushort)(samus_x_radius + samus_x_pos);
                            v18 = (short)(ED->x_pos - ED->x_width - (samus_x_radius + samus_x_pos));
                            if (v18 == 0)
                                goto LABEL_57;
                            if (v18 >= 0)
                                goto LABEL_58;
                            break;
                        case 2:
                            varE32 = (ushort)(ED->y_height + ED->y_pos);
                            v18 = (short)(samus_y_pos - samus_y_radius - varE32);
                            if (samus_y_pos - samus_y_radius == varE32)
                                goto LABEL_57;
                            if ((short)(samus_y_pos - samus_y_radius - varE32) >= 0)
                                goto LABEL_58;
                            break;
                        case 3:
                            varE32 = (ushort)(samus_y_radius + samus_y_pos);
                            v18 = (short)(ED->y_pos - ED->y_height - (samus_y_radius + samus_y_pos));
                            if (v18 != 0)
                                goto end_1;
                        LABEL_57:
                            samus_y_subpos = 0;
                            v23 = samus_collision_direction & 3;
                            enemy_index_colliding_dirs[v23] = collision_detection_index;
                            return new CheckSolidEnemyColl_Result { collision = 0xffff, amt = 0 };
                        end_1:
                            ;
                            if (!(v18 >= 0))
                                goto end_3;
                        LABEL_58:
                            ;
                            v25 = samus_collision_direction & 3;
                            enemy_index_colliding_dirs[v25] = collision_detection_index;
                            return new CheckSolidEnemyColl_Result { collision = 0xffff, amt = v18 << 16 };
                        end_3:
                            ;
                            break;
                        default: Unreachable(); break;
                    }
            }
        }
        return new CheckSolidEnemyColl_Result { collision = 0, amt = amt };
    }

    public static ushort CheckIfEnemyTouchesSamus(ushort k)  // 0xA0ABE7
    {
        EnemyData* E = gEnemyData(k);
        ushort i = abs16((ushort)(samus_x_pos - E->x_pos));
        bool v3 = i < samus_x_radius;
        ushort v4 = (ushort)(i - samus_x_radius);
        if (!v3 && v4 >= E->x_width)
            return 0;
        if ((short)(samus_y_pos + 3 - E->y_pos) < 0)
        {
            ushort v6 = (ushort)(E->y_pos - (samus_y_pos + 3));
            ushort v7 = (ushort)(v6 - samus_y_radius);
            if (v6 < samus_y_radius || v7 == E->y_height || v7 < E->y_height)
                return 0xffff;
        }
        return 0;
    }

    public static ushort EnemyFunc_AC67(ushort k)  // 0xA0AC67
    {
        EnemyData* E = gEnemyData(k);
        ushort i = abs16((ushort)(samus_x_pos - E->x_pos));
        bool v3 = i < samus_x_radius;
        ushort v4 = (ushort)(i - samus_x_radius);
        if (!v3 && v4 >= E->x_width && v4 >= 8)
            return 0;
        ushort v6 = abs16((ushort)(samus_y_pos - E->y_pos));
        v3 = v6 < samus_y_radius;
        ushort v7 = (ushort)(v6 - samus_y_radius);
        if (v3 || v7 < E->y_height)
            return 0xffff;
        else
            return 0;
    }

    public static PairU16 EnemyFunc_ACA8(Point16U base_pt, Point16U samus_pt)  // 0xA0ACA8
    {
        ushort varE3C = (ushort)(samus_pt.x - base_pt.x);
        ushort result = abs16(varE3C);
        if (Sign16(result - 255))
        {
            ushort x = result;
            ushort varE20 = result;
            ushort varE3E = (ushort)(samus_pt.y - base_pt.y);
            result = abs16(varE3E);
            if (Sign16(result - 255))
            {
                ushort y = result;
                ushort varE22 = result;
                ushort varE24 = CalculateAngleFromXY(x, y);
                ushort dist = (ushort)(abs16(SineMult8bit(varE24, varE20)) + abs16(CosineMult8bit(varE24, varE22)));
                ushort varE3A = CalculateAngleFromXY(varE3C, varE3E);
                return new PairU16 { k = dist, j = varE3A };
            }
        }
        return new PairU16 { k = result, j = 0 };
    }

    public static ushort CheckIfEnemyIsOnScreen()  // 0xA0AD70
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        return (ushort)((short)(v0->x_pos - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - v0->x_pos) < 0 || (short)(v0->y_pos - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - v0->y_pos) < 0 ? 1 : 0);
    }

    public static ushort EnemyFunc_ADA3(ushort a)  // 0xA0ADA3
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        return (ushort)((short)(a + E->x_pos - layer1_x_pos + View.ReachLeft) < 0 || (short)(a + layer1_x_pos + 256 + View.ReachRight - E->x_pos) < 0 || (short)(a + E->y_pos - layer1_y_pos) < 0 || (short)(a + layer1_y_pos + 256 - E->y_pos) < 0 ? 1 : 0);
    }

    public static ushort EnemyWithNormalSpritesIsOffScreen()  // 0xA0ADE7
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        return (ushort)((short)(E->x_width + E->x_pos - layer1_x_pos + View.ReachLeft) < 0 || (short)(E->x_width + layer1_x_pos + 256 + View.ReachRight - E->x_pos) < 0 || (short)(E->y_pos + 8 - layer1_y_pos) < 0 || (short)(layer1_y_pos + 248 - E->y_pos) < 0 ? 1 : 0);
    }

    public static ushort DetermineDirectionOfSamusFromEnemy()  // 0xA0AE29
    {
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x20) != 0)
        {
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
                return 7;
            return 2;
        }
        else if (IsSamusWithinEnemy_X(cur_enemy_index, 0x20) != 0)
        {
            if ((GetSamusEnemyDelta_Y(cur_enemy_index) & 0x8000) != 0)
                return 0;
            return 4;
        }
        else if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
        {
            if ((GetSamusEnemyDelta_Y(cur_enemy_index) & 0x8000) != 0)
                return 8;
            return 6;
        }
        else
        {
            if ((GetSamusEnemyDelta_Y(cur_enemy_index) & 0x8000) != 0)
                return 1;
            return 3;
        }
    }

    public static ushort GetSamusEnemyDelta_Y(ushort k)  // 0xA0AEDD
    {
        return (ushort)(samus_y_pos - gEnemyData(k)->y_pos);
    }

    public static ushort GetSamusEnemyDelta_X(ushort k)  // 0xA0AEE5
    {
        return (ushort)(samus_x_pos - gEnemyData(k)->x_pos);
    }

    public static ushort IsSamusWithinEnemy_Y(ushort k, ushort a)  // 0xA0AEED
    {
        return (ushort)((short)(SubtractThenAbs16(gEnemyData(k)->y_pos, samus_y_pos) - a) < 0 ? 1 : 0);
    }

    public static ushort IsSamusWithinEnemy_X(ushort k, ushort a)  // 0xA0AF0B
    {
        return (ushort)((short)(SubtractThenAbs16(gEnemyData(k)->x_pos, samus_x_pos) - a) < 0 ? 1 : 0);
    }

    public static ushort SignExtend8(ushort a)  // 0xA0AFEA
    {
        return (ushort)((a & 0x80) != 0 ? a | 0xff00 : a);
    }

    public static ushort Abs16(ushort a)  // 0xA0B067
    {
        return (ushort)((a & 0x8000) != 0 ? -a : a);
    }

    public static ushort SubtractThenAbs16(ushort k, ushort j)  // 0xA0B07D
    {
        return Abs16((ushort)(j - k));
    }

    public static uint SineMult8bitInner(ushort varE32, ushort varE34)  // 0xA0B0DA
    {
        ushort mult = Mult8x8(kSine8bit[varE34 & 0x7F], (byte)varE32);
        ushort a = (ushort)(mult >> 8);
        ushort b = (ushort)(mult << 8);
        if ((varE34 & 0x80) != 0)
        {
            a = (ushort)-a;
            b = (ushort)-b;
        }
        return (uint)a << 16 | b;
    }

    public static ushort CosineMult8bit(ushort a, ushort varE32)  // 0xA0B0B2
    {
        return (ushort)(SineMult8bitInner(varE32, (byte)(a + 64)) >> 16);
    }

    public static ushort SineMult8bit(ushort a, ushort varE32)  // 0xA0B0C6
    {
        return (ushort)(SineMult8bitInner(varE32, (byte)(a + 0x80)) >> 16);
    }

    public static uint CosineMult8bitFull(ushort a, ushort varE32)
    {
        return SineMult8bitInner(varE32, (byte)(a + 64));
    }

    public static uint SineMult8bitFull(ushort a, ushort varE32)
    {
        return SineMult8bitInner(varE32, (byte)(a + 0x80));
    }

    public static Point32 ConvertAngleToXy(ushort r18, ushort r20)  // 0xA0B643
    {
        uint ss = (uint)(kEquationForQuarterCircle[r18 + 0x40 & 0x7F] * r20);
        uint tt = (uint)(kEquationForQuarterCircle[r18 + 0x80 & 0x7F] * r20);
        return new Point32 { x = ss, y = tt };
    }

    public static void EnemyFunc_B691(ushort varE20, Point32 pt)  // 0xA0B691
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        if ((varE20 + 64 & 0x80) != 0)
            AddToHiLo(&E->x_pos, &E->x_subpos, (uint)-(int)pt.x);
        else
            AddToHiLo(&E->x_pos, &E->x_subpos, pt.x);
        if ((varE20 + 128 & 0x80) != 0)
            AddToHiLo(&E->y_pos, &E->y_subpos, (uint)-(int)pt.y);
        else
            AddToHiLo(&E->y_pos, &E->y_subpos, pt.y);
    }

    public static uint EnemyFunc_Divide(uint a, uint b)  // 0xA0B761
    {
        return a != 0 ? b / a : 0;
    }

    public static void EnemyFunc_B7A1()  // 0xA0B7A1
    {
        ushort yd = (ushort)(samus_y_pos - samus_prev_y_pos);
        ushort v0 = Abs16((ushort)(samus_y_pos - samus_prev_y_pos));
        if (!Sign16(v0 - 12))
            samus_prev_y_pos = (ushort)(samus_y_pos + ((yd & 0x8000) == 0 ? 12 : -12));
        ushort xd = (ushort)(samus_x_pos - samus_prev_x_pos);
        ushort i = Abs16((ushort)(samus_x_pos - samus_prev_x_pos));
        if (!Sign16(i - 12))
            samus_prev_x_pos = (ushort)(samus_x_pos + ((xd & 0x8000) == 0 ? 12 : -12));
    }

    public static void Enemy_ItemDrop_MiniKraid(ushort k)  // 0xA0B8EE
    {
        int n = 4;
        do
        {
            eproj_spawn_pt->x = (ushort)(special_death_item_drop_x_origin_pos + (NextRandom() & 0x1F) - 16);
            eproj_spawn_pt->y = (ushort)(special_death_item_drop_y_origin_pos + ((random_number & 0x1F00) >> 8) - 16);
            SpawnEnemyDrops(addr_kEnemyDef_E0FF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_LowerNorfairSpacePirate(ushort k)  // 0xA0B92B
    {
        int n = 5;
        do
        {
            eproj_spawn_pt->x = (ushort)(special_death_item_drop_x_origin_pos + (NextRandom() & 0x1F) - 16);
            eproj_spawn_pt->y = (ushort)(special_death_item_drop_y_origin_pos + ((random_number & 0x1F00) >> 8) - 16);
            SpawnEnemyDrops(addr_kEnemyDef_F593, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Metroid(ushort k)  // 0xA0B968
    {
        int n = 5;
        do
        {
            eproj_spawn_pt->x = (ushort)(special_death_item_drop_x_origin_pos + (NextRandom() & 0x1F) - 16);
            eproj_spawn_pt->y = (ushort)(special_death_item_drop_y_origin_pos + ((random_number & 0x1F00) >> 8) - 16);
            SpawnEnemyDrops(addr_kEnemyDef_DD7F, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Ridley(ushort k)  // 0xA0B9A5
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 64);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 320);
            SpawnEnemyDrops(addr_kEnemyDef_E17F, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Crocomire(ushort k)  // 0xA0B9D8
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 576);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 96);
            SpawnEnemyDrops(addr_kEnemyDef_DDBF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Phantoon(ushort k)  // 0xA0BA0B
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 64);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 96);
            SpawnEnemyDrops(addr_kEnemyDef_E4BF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Botwoon(ushort k)  // 0xA0BA3E
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 64);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 128);
            SpawnEnemyDrops(addr_kEnemyDef_F293, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Kraid(ushort k)  // 0xA0BA71
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((byte)NextRandom() + 128);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 352);
            SpawnEnemyDrops(addr_kEnemyDef_E2BF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_BombTorizo(ushort k)  // 0xA0BAA4
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 64);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 96);
            SpawnEnemyDrops(addr_kEnemyDef_EEFF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_GoldenTorizo(ushort k)  // 0xA0BAD7
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((byte)NextRandom() + 128);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 288);
            SpawnEnemyDrops(addr_kEnemyDef_EEFF, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_SporeSpawn(ushort k)  // 0xA0BB0A
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((NextRandom() & 0x7F) + 64);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 528);
            SpawnEnemyDrops(addr_kEnemyDef_DF3F, k, 0);
        }
        while (--n != 0);
    }

    public static void Enemy_ItemDrop_Draygon(ushort k)  // 0xA0BB3D
    {
        int n = 16;
        do
        {
            eproj_spawn_pt->x = (ushort)((byte)NextRandom() + 128);
            eproj_spawn_pt->y = (ushort)(((random_number & 0x3F00) >> 8) + 352);
            SpawnEnemyDrops(addr_kEnemyDef_DE3F, k, 0);
        }
        while (--n != 0);
    }

    public static byte CompareDistToSamus_X(ushort k, ushort a)  // 0xA0BB9B
    {
        EnemyData* i = gEnemyData(k);
        return (byte)(abs16((ushort)(samus_x_pos - i->x_pos)) >= a ? 1 : 0);
    }

    public static byte EnemyFunc_BBBF(ushort k, int amt)  // 0xA0BBBF
    {
        EnemyData* E = gEnemyData(k);
        ushort R26 = (ushort)(E->y_pos - E->y_height & 0xFFF0);
        R26 = (ushort)((ushort)(E->y_height + E->y_pos - 1 - R26) >> 4);
        ushort prod = Mult8x8((byte)((ushort)(E->y_pos - E->y_height) >> 4), (byte)room_width_in_blocks);
        ushort i = (ushort)((uint)amt + ((uint)E->x_pos << 16 | E->x_subpos) >> 16);
        ushort j;
        if (amt < 0)
            j = (ushort)(i - E->x_width);
        else
            j = (ushort)(E->x_width + i - 1);
        ushort R34 = j;
        ushort v4 = (ushort)(2 * (prod + (j >> 4)));
        while ((level_data[v4 >> 1] & 0x8000) == 0)
        {
            v4 += (ushort)(room_width_in_blocks * 2);
            if ((--R26 & 0x8000) != 0)
                return 0;
        }
        return 1;
    }

    public static byte EnemyFunc_BC76(ushort k, int amt)  // 0xA0BC76
    {
        EnemyData* E = gEnemyData(k);
        ushort R26 = (ushort)(E->x_pos - E->x_width & 0xFFF0);
        R26 = (ushort)((ushort)(E->x_width + E->x_pos - 1 - R26) >> 4);
        ushort i = (ushort)((uint)amt + ((uint)E->y_pos << 16 | E->y_subpos) >> 16);
        ushort j;
        if (amt < 0)
            j = (ushort)(i - E->y_height);
        else
            j = (ushort)(E->y_height + i - 1);
        ushort R34 = j;
        ushort prod = Mult8x8((byte)(j >> 4), (byte)room_width_in_blocks);
        short v4 = (short)((ushort)(E->x_pos - E->x_width) >> 4);
        for (int i_2 = 2 * (prod + v4); (level_data[i_2 >> 1] & 0x8000) == 0; i_2 += 2)
            if ((--R26 & 0x8000) != 0)
                return 0;
        return 1;
    }

    public static byte EnemyFunc_BF8A(ushort k, ushort a, int amt)  // 0xA0BF8A
    {
        ushort v4;
        EnemyData* E = gEnemyData(k);
        ushort R26 = (ushort)(E->x_pos - E->x_width & 0xFFF0);
        R26 = (ushort)((ushort)(E->x_width + E->x_pos - 1 - R26) >> 4);
        if ((a & 1) != 0)
        {
            ushort j = (ushort)((uint)amt + ((uint)E->y_pos << 16 | E->y_subpos) >> 16);
            v4 = (ushort)(E->y_height + j - 1);
        }
        else
        {
            ushort v5 = (ushort)(((uint)E->y_pos << 16 | E->y_subpos) - (uint)amt >> 16);
            v4 = (ushort)(v5 - E->y_height);
        }
        ushort R34 = v4;
        ushort prod = Mult8x8((byte)(v4 >> 4), (byte)room_width_in_blocks);
        short v6 = (short)((ushort)(E->x_pos - E->x_width) >> 4);
        for (int i = 2 * (prod + v6); (level_data[i >> 1] & 0x8000) == 0; i += 2)
            if ((--R26 & 0x8000) != 0)
                return 0;
        return 1;
    }

    public static ushort CalculateAngleOfSamusFromEproj(ushort k)  // 0xA0C04E
    {
        int j = k >> 1;
        return CalculateAngleFromXY((ushort)(samus_x_pos - eproj_x_pos[j]), (ushort)(samus_y_pos - eproj_y_pos[j]));
    }

    public static ushort CalculateAngleOfSamusFromEnemy(ushort k)  // 0xA0C066
    {
        EnemyData* E = gEnemyData(k);
        return CalculateAngleFromXY((ushort)(samus_x_pos - E->x_pos), (ushort)(samus_y_pos - E->y_pos));
    }

    public static ushort CalculateAngleOfEnemyXfromEnemyY(ushort k, ushort j)  // 0xA0C096
    {
        EnemyData* Ek = gEnemyData(k);
        EnemyData* Ej = gEnemyData(j);
        return CalculateAngleFromXY((ushort)(Ek->x_pos - Ej->x_pos), (ushort)(Ek->y_pos - Ej->y_pos));
    }

    public static byte CalculateAngleFromXY_0(ushort div)  // 0xA0C112
    {
        return (byte)((div >> 3) + 64);
    }

    public static byte CalculateAngleFromXY_1(ushort div)  // 0xA0C120
    {
        return (byte)(0x80 - (div >> 3));
    }

    public static byte CalculateAngleFromXY_2(ushort div)  // 0xA0C132
    {
        return (byte)(div >> 3);
    }

    public static byte CalculateAngleFromXY_3(ushort div)  // 0xA0C13C
    {
        return (byte)(64 - (div >> 3));
    }

    public static byte CalculateAngleFromXY_4(ushort div)  // 0xA0C14E
    {
        return (byte)((div >> 3) + 0x80);
    }

    public static byte CalculateAngleFromXY_5(ushort div)  // 0xA0C15C
    {
        return (byte)(-64 - (div >> 3));
    }

    public static byte CalculateAngleFromXY_6(ushort div)  // 0xA0C16E
    {
        return (byte)((div >> 3) - 64);
    }

    public static byte CalculateAngleFromXY_7(ushort div)  // 0xA0C17C
    {
        return (byte)(0 - (div >> 3));
    }

    public static ushort CalculateAngleFromXY(ushort x_r18, ushort y_r20)  // 0xA0C0B1
    {
        int idx = 0;
        if ((x_r18 & 0x8000) != 0)
        {
            idx += 2;
            x_r18 = (ushort)-x_r18;
        }
        if ((y_r20 & 0x8000) != 0)
        {
            idx += 1;
            y_r20 = (ushort)-y_r20;
        }
        if (y_r20 < x_r18)
        {
            ushort div = SnesDivide((ushort)(y_r20 << 8), (byte)x_r18);
            return funcs_7587D[Within(idx, funcs_7587D.Length)](div);
        }
        else
        {
            ushort div = SnesDivide((ushort)(x_r18 << 8), (byte)y_r20);
            return funcs_758EE[Within(idx, funcs_758EE.Length)](div);
        }
    }

    public static byte IsEnemyLeavingScreen(ushort k)  // 0xA0C18E
    {
        short x_pos;
        short v3;
        EnemyData* E = gEnemyData(k);
        x_pos = (short)E->x_pos;
        if (x_pos >= 0)
        {
            v3 = (short)(E->x_width + x_pos - layer1_x_pos);
            if (v3 >= 0 && (short)(v3 - 256 - E->x_width) < 0)
                return 0;
        }
        return 1;
    }

    public static void ProcessEnemyInstructions()  // 0xA0C26A
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        if ((E->ai_handler_bits & 4) == 0)
            if (E->instruction_timer-- == 1)
            {
                byte* base_ptr = RomBankBase(E->bank);
                ushort* pc = (ushort*)(base_ptr + E->current_instruction);
                while ((*pc & 0x8000) != 0)
                {
                    pc = CallEnemyInstr((uint)(E->bank << 16 | *pc), cur_enemy_index, pc + 1);
                    if (pc == null)
                        return;
                    if ((nuint)pc < 0x10000)
                        pc = (ushort*)(base_ptr + (nuint)pc);
                }
                E->instruction_timer = pc[0];
                E->spritemap_pointer = pc[1];
                E->current_instruction = (ushort)(int)((byte*)pc + 4 - base_ptr);
                E->extra_properties |= 0x8000;
            }
            else
                E->extra_properties &= 0x7fff;
    }

    public static byte ClearCarry_13(EnemyBlockCollInfo* ebci)  // 0xA0C2BC
    {
        return 0;
    }

    public static byte SetCarry_4(EnemyBlockCollInfo* ebci)  // 0xA0C2BE
    {
        return 1;
    }

    public static byte EnemyBlockCollReact_Spike(EnemyBlockCollInfo* ebci)  // 0xA0C2C0
    {
        ushort v0 = g_off_A0C2DA[BTS[cur_block_index] & Code(0xA0C2C7, 0x7F)];
        if (v0 == 0)
            return 1;
        SpawnPLM(v0);
        return 0;
    }

    public static byte EnemyBlockCollHorizReact_Slope(EnemyBlockCollInfo* ebci)  // 0xA0C2FA
    {
        if ((BTS[cur_block_index] & 0x1F) >= 5)
        {
            current_slope_bts = BTS[cur_block_index];
            return EnemyBlockCollHorizReact_Slope_NonSquare(ebci);
        }
        else
            return EnemyBlockCollHorizReact_Slope_Square(ebci, cur_block_index, (ushort)(BTS[cur_block_index] & 0x1F));
    }

    public static byte EnemyBlockCollVertReact_Slope(EnemyBlockCollInfo* ebci)  // 0xA0C319
    {
        if ((BTS[cur_block_index] & 0x1F) >= 5)
            return EnemyBlockCollVertReact_Slope_NonSquare(ebci);
        else
            return EnemyBlockCollVertReact_Slope_Square(ebci, (ushort)(BTS[cur_block_index] & 0x1F), cur_block_index);
    }

    public static byte EnemyBlockCollHorizReact_Slope_Square(EnemyBlockCollInfo* ebci, ushort k, ushort a)
    {
        EnemyData* E = null;
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort i = 0;
        E = gEnemyData(cur_enemy_index);
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        i = (ushort)(4 * a + (temp_collision_DD6 ^ (ebci->ebci_r26 & 8) >> 3));
        if (ebci->ebci_r28 == 0)
        {
            if (((byte)E->y_height + (byte)E->y_pos - 1 & 8) == 0)
                return (byte)(((byte_A0C435[i] & 0x80) != 0 ? -1 : 0) < 0 ? 1 : 0);
            goto LABEL_7;
        }
        if (!(ebci->ebci_r28 != ebci->ebci_r30 || (E->y_pos - E->y_height & 8) == 0))
            goto end_1;
        LABEL_7:
        if (((byte_A0C435[i] & 0x80) != 0 ? -1 : 0) < 0)
            return 1;
        end_1:
        ;
        return (byte)(((byte_A0C435[i ^ 2] & 0x80) != 0 ? -1 : 0) < 0 ? 1 : 0);
    }

    public static byte EnemyBlockCollVertReact_Slope_Square(EnemyBlockCollInfo* ebci, ushort a, ushort k)  // 0xA0C3B2
    {
        EnemyData* E = null;
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort i = 0;
        E = gEnemyData(cur_enemy_index);
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        i = (ushort)(4 * a + (temp_collision_DD6 ^ (ebci->ebci_r26 & 8) >> 2));
        if (ebci->ebci_r28 == 0)
        {
            if (((byte)E->x_width + (byte)E->x_pos - 1 & 8) == 0)
                return (byte)(((byte_A0C435[i] & 0x80) != 0 ? -1 : 0) < 0 ? 1 : 0);
            goto LABEL_7;
        }
        if (!(ebci->ebci_r28 != ebci->ebci_r30 || (E->x_pos - E->x_width & 8) == 0))
            goto end_1;
        LABEL_7:
        if (((byte_A0C435[i] & 0x80) != 0 ? -1 : 0) < 0)
            return 1;
        end_1:
        ;
        return (byte)(((byte_A0C435[i ^ 1] & 0x80) != 0 ? -1 : 0) < 0 ? 1 : 0);
    }

    public static byte EnemyBlockCollHorizReact_Slope_NonSquare(EnemyBlockCollInfo* ebci)  // 0xA0C449
    {
        if ((ebci->ebci_r32 & 0x8000) == 0)
            return (byte)((ebci->ebci_r32 & 0x4000) != 0 ? 1 : 0);
        int i = 2 * (current_slope_bts & 0x1F);
        if (ebci->ebci_r18_r20 >= 0)
            ebci->ebci_r18_r20 = (ebci->ebci_r18_r20 >> 8) * g_word_A0C49F[i + 1];
        else
            ebci->ebci_r18_r20 = -(-(short)(ebci->ebci_r18_r20 >> 8) * g_word_A0C49F[i + 1]);
        return 0;
    }

    public static byte EnemyBlockCollVertReact_Slope_NonSquare(EnemyBlockCollInfo* ebci)  // 0xA0C51F
    {
        short v3;
        short v5;
        short v6;
        ushort v7;
        short v8;
        short v11;
        short v12;
        short x_pos;
        ushort v14;
        short v15;
        ushort mod = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
        EnemyData* E = gEnemyData(cur_enemy_index);
        ushort v1 = cur_block_index;
        if (ebci->ebci_r18_r20 < 0)
        {
            v11 = (short)(E->x_pos >> 4);
            if (v11 != mod)
                return 0;
            ushort temp_collision_DD4 = (ushort)(ebci->ebci_r24 - E->y_height & 0xF ^ 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[v1] & 0x1F));
            v12 = (short)(BTS[v1] << 8);
            if (v12 < 0 && After((v12 & 0x4000) != 0 ? (x_pos = (short)(E->x_pos ^ 0xF)) : (x_pos = (short)E->x_pos), After(v14 = (ushort)(temp_collision_DD6 + (x_pos & 0xF)), After(v15 = (short)((kAlignYPos_Tab0[v14] & 0x1F) - temp_collision_DD4 - 1), v15 <= 0))))
            {
                E->y_pos = (ushort)(ebci->ebci_r24 - v15);
                E->y_subpos = 0;
                return 1;
            }
            else
                return 0;
        }
        else
        {
            v3 = (short)(E->x_pos >> 4);
            if (v3 != mod)
                return 0;
            ushort temp_collision_DD4 = (ushort)(E->y_height + ebci->ebci_r24 - 1 & 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[v1] & 0x1F));
            v5 = (short)(BTS[v1] << 8);
            if (v5 >= 0 && After((v5 & 0x4000) != 0 ? (v6 = (short)(E->x_pos ^ 0xF)) : (v6 = (short)E->x_pos), After(v7 = (ushort)(temp_collision_DD6 + (v6 & 0xF)), After(v8 = (short)((kAlignYPos_Tab0[v7] & 0x1F) - temp_collision_DD4 - 1), (kAlignYPos_Tab0[v7] & 0x1F) - temp_collision_DD4 == 1)) || v8 < 0))
            {
                E->y_pos = (ushort)(ebci->ebci_r24 + v8);
                E->y_subpos = 0xffff;
                return 1;
            }
            else
                return 0;
        }
    }

    public static byte EnemyBlockCollReact_HorizExt(EnemyBlockCollInfo* ebci)  // 0xA0C619
    {
        byte t = BTS[cur_block_index];
        if (t != 0)
        {
            cur_block_index += (ushort)(sbyte)t;
            return 0xff;
        }
        return 0;
    }

    public static byte EnemyBlockCollReact_VertExt(EnemyBlockCollInfo* ebci)  // 0xA0C64F
    {
        if (BTS[cur_block_index] != 0)
        {
            cur_block_index += (ushort)((sbyte)BTS[cur_block_index] * room_width_in_blocks);
            return 0xff;
        }
        return 0;
    }

    public static byte Enemy_MoveRight_SlopesAsWalls(ushort k, int amt)  // 0xA0C69D
    {
        return Enemy_MoveRight_IgnoreSlopes_Inner(k, amt, 0x4000);
    }

    public static byte Enemy_MoveRight_ProcessSlopes(ushort k, int amt)  // 0xA0C6A4
    {
        return Enemy_MoveRight_IgnoreSlopes_Inner(k, amt, 0x8000);
    }

    public static byte Enemy_MoveRight_IgnoreSlopes(ushort k, int amt)  // 0xA0C6AB
    {
        return Enemy_MoveRight_IgnoreSlopes_Inner(k, amt, 0);
    }

    public static byte Enemy_MoveRight_IgnoreSlopes_Inner(ushort k, int amount32, ushort r32)  // 0xA0C6AD
    {
        if (amount32 == 0)
            return 0;
        EnemyData* E = gEnemyData(k);
        ushort r28 = (ushort)((ushort)(E->y_height + E->y_pos - 1 - (E->y_pos - E->y_height & 0xFFF0)) >> 4);
        ushort r30 = r28;
        ushort prod = Mult8x8((byte)((ushort)(E->y_pos - E->y_height) >> 4), (byte)room_width_in_blocks);
        uint new_pos = (uint)amount32 + ((uint)E->x_pos << 16 | E->x_subpos);
        ushort v5;
        ushort r24 = (ushort)(new_pos >> 16);
        if (amount32 < 0)
            v5 = (ushort)((new_pos >> 16) - E->x_width);
        else
            v5 = (ushort)(E->x_width + (new_pos >> 16) - 1);
        EnemyBlockCollInfo ebci = new EnemyBlockCollInfo { ebci_r18_r20 = amount32, ebci_r24 = r24, ebci_r26 = v5, ebci_r28 = r28, ebci_r30 = r30, ebci_r32 = r32 };
        ushort v6 = (ushort)(2 * (prod + (v5 >> 4)));
        while ((EnemyBlockCollReact_Horiz(&ebci, v6) & 1) == 0)
        {
            v6 += (ushort)(room_width_in_blocks * 2);
            if ((--ebci.ebci_r28 & 0x8000) != 0)
            {
                AddToHiLo(&E->x_pos, &E->x_subpos, (uint)ebci.ebci_r18_r20);
                return 0;
            }
        }
        if (amount32 < 0)
        {
            ushort v12 = (ushort)(E->x_width + 1 + (ebci.ebci_r26 | 0xF));
            if (v12 <= E->x_pos)
                E->x_pos = v12;
            E->x_subpos = 0;
            return 1;
        }
        else
        {
            ushort v10 = (ushort)((ebci.ebci_r26 & 0xFFF0) - E->x_width);
            if (v10 >= E->x_pos)
                E->x_pos = v10;
            E->x_subpos = 0xffff;
            return 1;
        }
    }

    public static byte Enemy_MoveDown(ushort k, int amount32)  // 0xA0C786
    {
        short v6;
        ushort v5;
        if (amount32 == 0)
            return 0;
        EnemyData* E = gEnemyData(k);
        ushort r28 = (ushort)((ushort)(E->x_width + E->x_pos - 1 - (E->x_pos - E->x_width & 0xFFF0)) >> 4);
        ushort r30 = r28;
        uint new_pos = (uint)amount32 + ((uint)E->y_pos << 16 | E->y_subpos);
        ushort r24 = (ushort)(new_pos >> 16);
        if (amount32 < 0)
            v5 = (ushort)((new_pos >> 16) - E->y_height);
        else
            v5 = (ushort)(E->y_height + (new_pos >> 16) - 1);
        ushort prod = Mult8x8((byte)(v5 >> 4), (byte)room_width_in_blocks);
        v6 = (short)((ushort)(E->x_pos - E->x_width) >> 4);
        EnemyBlockCollInfo ebci = new EnemyBlockCollInfo { ebci_r18_r20 = amount32, ebci_r24 = r24, ebci_r26 = v5, ebci_r28 = r28, ebci_r30 = r30, ebci_r32 = 0 };
        for (int i = 2 * (prod + v6); (EnemyBlockCollReact_Vert(&ebci, (ushort)i) & 1) == 0; i += 2)
            if ((--ebci.ebci_r28 & 0x8000) != 0)
            {
                E->y_subpos = (ushort)new_pos;
                E->y_pos = (ushort)(new_pos >> 16);
                return 0;
            }
        if (amount32 < 0)
        {
            ushort v13 = (ushort)(E->y_height + 1 + (ebci.ebci_r26 | 0xF));
            if (v13 <= E->y_pos)
                E->y_pos = v13;
            E->y_subpos = 0;
            return 1;
        }
        else
        {
            ushort v10 = (ushort)((ebci.ebci_r26 & 0xFFF0) - E->y_height);
            if (v10 >= E->y_pos)
                E->y_pos = v10;
            E->y_subpos = 0xffff;
            return 1;
        }
    }

    public static byte EnemyBlockCollReact_Horiz(EnemyBlockCollInfo* ebci, ushort k)
    {
        cur_block_index = (ushort)(k >> 1);
        byte rv = 0;
        int steps = 0;   // of a patch's blocks, two can send to each other
        do
            rv = off_A0C859[(level_data[cur_block_index] & 0xf000) >> 12](ebci);
        while ((rv & 0x80) != 0 && ++steps < 256);
        return rv;
    }

    public static byte EnemyBlockCollReact_Vert(EnemyBlockCollInfo* ebci, ushort k)
    {
        cur_block_index = (ushort)(k >> 1);
        byte rv = 0;
        int steps = 0;   // of a patch's blocks, two can send to each other
        do
            rv = off_A0C88D[(level_data[cur_block_index] & 0xf000) >> 12](ebci);
        while ((rv & 0x80) != 0 && ++steps < 256);
        return rv;
    }

    public static void CalculateBlockContainingPixelPos(ushort xpos, ushort ypos)
    {
        ushort prod = Mult8x8((byte)(ypos >> 4), (byte)room_width_in_blocks);
        cur_block_index = (ushort)(prod + (xpos >> 4));
    }

    public static byte EnemyFunc_C8AD(ushort k)  // 0xA0C8AD
    {
        byte result = 0;
        EnemyData* E = gEnemyData(k);
        CalculateBlockContainingPixelPos(E->x_pos, (ushort)(E->y_pos + E->y_height - 1));
        if ((level_data[cur_block_index] & 0xF000) == 4096 && (BTS[cur_block_index] & 0x1F) >= 5)
        {
            result = 1;
            ushort temp_collision_DD4 = (ushort)(E->y_height + E->y_pos - 1 & 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[cur_block_index] & 0x1F));
            if ((BTS[cur_block_index] & 0x80) == 0)
            {
                ushort j = (ushort)((BTS[cur_block_index] & 0x40) != 0 ? E->x_pos ^ 0xF : E->x_pos);
                short v4 = (short)((kAlignYPos_Tab0[temp_collision_DD6 + (j & 0xF)] & 0x1F) - temp_collision_DD4 - 1);
                if (v4 < 0)
                    E->y_pos += (ushort)v4;
            }
        }
        CalculateBlockContainingPixelPos(E->x_pos, (ushort)(E->y_pos - E->y_height));
        if ((level_data[cur_block_index] & 0xF000) == 4096 && (BTS[cur_block_index] & 0x1F) >= 5)
        {
            result = 1;
            ushort temp_collision_DD4 = (ushort)(E->y_pos - E->y_height & 0xF ^ 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[cur_block_index] & 0x1F));
            if ((BTS[cur_block_index] & 0x80) != 0)
            {
                ushort j = (ushort)((BTS[cur_block_index] & 0x40) != 0 ? E->x_pos ^ 0xF : E->x_pos);
                short v7 = (short)((kAlignYPos_Tab0[temp_collision_DD6 + (j & 0xF)] & 0x1F) - temp_collision_DD4 - 1);
                if (v7 < 0)
                    E->y_pos -= (ushort)v7;
            }
        }
        return result;
    }
}
