// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ushort g_word_A7A916 = 0x120;
    private static readonly ushort g_word_A7A918 = 0xa0;
    private static readonly ushort g_word_A7A91A = 0x40;
    private static readonly ushort g_word_A7A91C = 3;
    private static readonly ushort g_word_A7A920 = 3;
    private static readonly ushort g_word_A7A922 = 4;
    private static readonly ushort g_word_A7A926 = 0x8000;
    private static readonly ushort g_word_A7A928 = 3;
    private static readonly ushort g_word_A7CD73 = 0x600;
    private static readonly ushort g_word_A7CD75 = 0;
    private static readonly ushort g_word_A7CD77 = 0x1000;
    private static readonly ushort g_word_A7CD79 = 0;
    private static readonly ushort g_word_A7CD7B = 2;
    private static readonly ushort g_word_A7CD7D = 7;
    private static readonly ushort g_word_A7CD7F = 0;
    private static readonly ushort g_word_A7CD81 = 0x600;
    private static readonly ushort g_word_A7CD83 = 0;
    private static readonly ushort g_word_A7CD85 = 0x1000;
    private static readonly ushort g_word_A7CD87 = 0;
    private static readonly ushort g_word_A7CD89 = 0xfffe;
    private static readonly ushort g_word_A7CD8B = 0xfff9;
    private static readonly ushort g_word_A7CD8D = 0;
    private static readonly ushort g_word_A7CD9B = 0x40;
    private static readonly ushort g_word_A7CD9D = 0xc00;
    private static readonly ushort g_word_A7CD9F = 0x100;
    private static readonly ushort g_word_A7CDA1 = 0xf000;
    private static readonly ushort g_word_A7CDA3 = 8;
    private static readonly ConstTable<byte> g_byte_A7CDA5 = Table<byte>([6, 6, 8, 8, 6, 8, 6, 8], at: 0xA7CDA5);
    private static readonly ushort g_word_A7E900 = 0xfffd;
    private static readonly ushort g_word_A7E902 = 0;
    private static readonly ushort g_word_A7E906 = 0;
    private static readonly ushort g_word_A7E904 = 0xfffc;
    private static readonly ushort g_word_A7E908 = 2;
    private static readonly ushort g_word_A7E90A = 0;
    private static readonly ushort g_word_A7E90C = 0xfffe;
    private static readonly ushort g_word_A7E90E = 0;
    private static readonly ushort g_word_A7E910 = 0x40;
    private static readonly ushort g_word_A7F4C9 = 0x60;
    private static readonly ushort g_word_A7F4CD = 0x78;
    private static readonly ushort g_word_A7F4CF = 0x3c;
    private static readonly ushort g_word_A7F4D1 = 1;
    private static readonly ushort g_word_A7F4D3 = 8;
    private static readonly ushort g_word_A7F4D5 = 8;
    private static readonly ushort g_word_A7F4D7 = 0;
    private static readonly ushort g_word_A7F4D9 = 0;
    private static readonly ushort g_word_A7F4DB = 0x1000;
    private static readonly StartDmaCopy* unk_A7C26B = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7e }, das = 0x0400 }], 1, at: 0xA7C26B);
    private static readonly StartDmaCopy* unk_A7C28D = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x2000, bank = 0x7e }, das = 0x0800 }], 1, at: 0xA7C28D);
    private static readonly StartDmaCopy* unk_A7C2BD = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7e }, das = 0x0400 }], 1, at: 0xA7C2BD);
    private static readonly delegate*<ushort, void>[] funcs_A2A79 =
    [
        &Etecoon_Func_13, &Etecoon_Func_14, &Etecoon_Func_15,
    ];
    private static byte* g_byte_A7CFC2 => RomPtr(0xA7CFC2);
    private static byte* g_byte_A7DA1D => RomPtr(0xA7DA1D);
    private static ushort* g_off_A7BE3E => (ushort*)RomPtr(0xA7BE3E);
    private static ushort* g_off_A7BE46 => (ushort*)RomPtr(0xA7BE46);
    private static ushort* g_off_A7CCFD => (ushort*)RomPtr(0xA7CCFD);
    private static ushort* g_off_A7CE8E => (ushort*)RomPtr(0xA7CE8E);
    private static ushort* g_off_A7D40D => (ushort*)RomPtr(0xA7D40D);
    private static ushort* g_off_A7DC4A => (ushort*)RomPtr(0xA7DC4A);
    private static ushort* g_off_A7F55F => (ushort*)RomPtr(0xA7F55F);
    private static ushort* g_off_A7F787 => (ushort*)RomPtr(0xA7F787);
    private static ushort* g_off_A7F92D => (ushort*)RomPtr(0xA7F92D);
    private static ExtendedSpriteMap* g_stru_A7902D => (ExtendedSpriteMap*)RomPtr(0xA7902D);
    private static ref Hitbox g_stru_A792B7 => ref *(Hitbox*)RomPtr(0xA792B7);
    private static ref KraidInstrList g_stru_A796D2 => ref *(KraidInstrList*)RomPtr(0xA796D2);
    private static KraidInstrList* g_stru_A7974A => (KraidInstrList*)RomPtr(0xA7974A);
    private static KraidInstrList* g_stru_A79764 => (KraidInstrList*)RomPtr(0xA79764);
    private static ushort* g_word_A7ACB3 => (ushort*)RomPtr(0xA7ACB3);
    private static ushort* g_word_A7B161 => (ushort*)RomPtr(0xA7B161);
    private static ushort* g_word_A7BA7D => (ushort*)RomPtr(0xA7BA7D);
    private static ushort* g_word_A7BC65 => (ushort*)RomPtr(0xA7BC65);
    private static ushort* g_word_A7BF1D => (ushort*)RomPtr(0xA7BF1D);
    private static ushort* g_word_A7CA41 => (ushort*)RomPtr(0xA7CA41);
    private static ushort* g_word_A7CA61 => (ushort*)RomPtr(0xA7CA61);
    private static ushort* g_word_A7CD41 => (ushort*)RomPtr(0xA7CD41);
    private static ushort* g_word_A7CD53 => (ushort*)RomPtr(0xA7CD53);
    private static ushort* g_word_A7CD63 => (ushort*)RomPtr(0xA7CD63);
    private static ushort* g_word_A7CDAD => (ushort*)RomPtr(0xA7CDAD);
    private static ushort* g_word_A7CDED => (ushort*)RomPtr(0xA7CDED);
    private static KraidSinkTable* kKraidSinkEntry => (KraidSinkTable*)RomPtr(0xA7C5E7);
    private static ushort* kKraid_BgPalette7 => (ushort*)RomPtr(0xA7B3D3);
    private static ushort* kKraid_BgPalette7_KraidDeath => (ushort*)RomPtr(0xA7B4F3);
    private static ushort* kKraid_BgTargetPalette3 => (ushort*)RomPtr(0xA7AAA6);
    private static ref SpriteDrawInstr kKraid_Ilist_8B0A => ref *(SpriteDrawInstr*)RomPtr(0xA78B0A);
    private static ushort* kKraid_Palette2 => (ushort*)RomPtr(0xA786C7);
    private static ushort* kKraid_SprPalette7_KraidDeath => (ushort*)RomPtr(0xA7B513);

    public static void CallEnemyInstrExtFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Phantoon_Func_1: Phantoon_Func_1(); return;
            case Fn.Phantoon_Func_4: Phantoon_Func_4(k); return;
            case Fn.Phantoon_StartTrackingSamusAndInitEyeTimer: Phantoon_StartTrackingSamusAndInitEyeTimer(); return;
            case Fn.Phantoon_PickPatternForRound2: Phantoon_PickPatternForRound2(); return;
            default: Unreachable(); break;
        }
    }

    public static ushort* EnemyInstr_Call_A7(ushort k, ushort* jp)  // 0xA7808A
    {
        CallEnemyInstrExtFunc((uint)(jp[0] | 0xA70000), k);
        return jp + 1;
    }

    public static void Enemy_GrappleReact_NoInteract_A7()  // 0xA78000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_CancelBeam_A7()  // 0xA7800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalShotAI_A7()  // 0xA7802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalPowerBombAI_SkipDeathAnim_A7()  // 0xA7803C
    {
        NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
    }

    public static void Enemy_NormalFrozenAI_A7()  // 0xA78041
    {
        NormalEnemyFrozenAI();
    }

    public static ushort* Kraid_Instr_9(ushort k, ushort* jp)  // 0xA78A8F
    {
        Enemy_Kraid* E = Get_Kraid(0);
        if ((short)(E->@base.health - E->kraid_healths_8ths[3]) < 0)
        {
            Enemy_Kraid* E1 = Get_Kraid(0x40);
            if (Sign16(E1->@base.current_instruction + 0x75BF))
                return (ushort*)(nuint)(addr_kKraid_Ilist_8A41);
        }
        return jp;
    }

    public static void Kraid_Touch_ArmFoot()  // 0xA7948B
    {
        NormalEnemyTouchAi();
    }

    public static void Kraid_Func_1()  // 0xA794A4
    {
        extra_samus_x_displacement = 4;
        extra_samus_y_displacement = 0xfff8;
    }

    public static void Kraid_Touch()  // 0xA7949F
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void KraidsArm_Touch()  // 0xA79490
    {
        if (samus_invincibility_timer == 0)
        {
            Kraid_Func_1();
            gEnemyData(0)[4].ai_var_A = Low(Fn.KraidLint_FireLint);
            Kraid_Touch();
        }
    }

    public static void Kraid_Arm_Shot(ushort j)  // 0xA794B6
    {
        Kraid_SpawnExplosionEproj(j);
        projectile_dir[j >> 1] |= 0x10;
    }

    public static ushort Kraid_CheckIfDead()  // 0xA7A92C
    {
        return (ushort)((*(ushort*)&boss_bits_for_area[area_index] & 1) != 0 ? 1 : 0);
    }

    public static void Kraid_SetEnemyPropsToDead()  // 0xA7A943
    {
        Enemy_Kraid* E = Get_Kraid(cur_enemy_index);
        E->@base.properties = (ushort)(E->@base.properties & 0x50FF | 0x700);
    }

    public static void Kraid_Init()  // 0xA7A959
    {
        VramWriteEntry* v5;
        ushort j;
        unpause_hook.bank = 167;
        pause_hook.bank = 167;
        unpause_hook.addr = Low(Fn.UnpauseHook_Kraid_IsAlive);
        pause_hook.addr = Low(Fn.PauseHook_Kraid);
        if (Kraid_CheckIfDead() != 0)
        {
            ushort v0 = 192;
            ushort v1 = 0;
            do
            {
                target_palettes[v0 >> 1] = kKraid_Palette2[v1 >> 1];
                v0 += 2;
                v1 += 2;
            }
            while ((short)(v1 - 32) < 0);
            for (int i = 2046; i >= 0; i -= 2)
                tilemap_stuff[i >> 1] = 824;
            Enemy_Kraid* E = Get_Kraid(0);
            E->field_4 = 0;
            ushort v4 = vram_write_queue_tail;
            v5 = gVramWriteEntry(vram_write_queue_tail);
            v5->size = 512;
            v5->src.addr = addr_kKraidsRoomBg;
            v5->src.bank = 167;
            v5->vram_dst = (ushort)(((reg_BG12NBA & 0xF) << 8) + 16128);
            vram_write_queue_tail = (ushort)(v4 + 7);
            Kraid_SpawnPlmToClearCeiling();
            Kraid_ClearSomeSpikes();
            E->kraid_var_A = Low(Fn.Kraid_FadeInBg_ClearBg2TilemapTopHalf);
        }
        else
        {
            reg_BG2SC = 67;
            camera_distance_index = 2;
            *(ushort*)scrolls = 0;
            *(ushort*)&scrolls[2] = 1;
            Enemy_Kraid* E = Get_Kraid(0);
            E->kraid_min_y_pos_eject = 324;
            ushort v7 = 0;
            ushort v8 = (ushort)(E->@base.health >> 3);
            ushort r18 = v8;
            do
            {
                Get_Kraid(v7)->kraid_healths_8ths[0] = v8;
                v8 += r18;
                v7 += 2;
            }
            while ((short)(v7 - 16) < 0);
            Kraid_SetupGfxWithTilePrioClear(0xDFFF);
            ushort v10 = (ushort)(E->@base.health >> 2);
            E->kraid_healths_4ths[0] = v10;
            ushort v11 = (ushort)(E->kraid_healths_4ths[0] + v10);
            E->kraid_healths_4ths[1] = v11;
            ushort v12 = (ushort)(E->kraid_healths_4ths[0] + v11);
            E->kraid_healths_4ths[2] = v12;
            E->kraid_healths_4ths[3] = (ushort)(E->kraid_healths_4ths[0] + v12);
            E->field_2E[8] = 0;
            E->@base.x_pos = 176;
            E->@base.y_pos = 592;
            E->@base.properties |= kEnemyProps_Tangible;
            E->kraid_var_A = Low(Fn.Kraid_RestrictSamusXtoFirstScreen);
            E->kraid_var_F = 300;
            E->kraid_next = Low(Fn.Kraid_RaiseKraidThroughFloor);
            E->kraid_var_C = 64;
            DisableMinimapAndMarkBossRoomAsExplored();
            for (j = 62; (j & 0x8000) == 0; j -= 2)
                tilemap_stuff[(j >> 1) + 2016] = 824;
            earthquake_type = 5;
            ushort v14 = 0;
            do
            {
                target_palettes[(v14 >> 1) + 176] = kKraid_BgTargetPalette3[v14 >> 1];
                v14 += 2;
            }
            while ((short)(v14 - 32) < 0);
        }
    }

    public static void Kraid_SetupGfxWithTilePrioClear(ushort r18)  // 0xA7AAC6
    {
        DecompressToMem(0xB9FA38, g_ram + 0x4000);
        DecompressToMem(0xB9FE3E, g_ram + 0x2000);
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_hurt_frame = 0;
        E->kraid_hurt_frame_timer = 0;
        ushort v1 = 0;
        do
        {
            tilemap_stuff[(v1 >> 1) + 1024] = (ushort)(tilemap_stuff[v1 >> 1] & 0xDFFF);
            v1 += 2;
        }
        while ((short)(v1 - 1536) < 0);
        ushort v2 = 0;
        do
        {
            tilemap_stuff[v2] = (ushort)(r18 & ram4000.xray_tilemaps[v2]);
            ++v2;
        }
        while ((short)(v2 * 2 - 2048) < 0);
    }

    public static void KraidsArm_Init()  // 0xA7AB43
    {
        if (Kraid_CheckIfDead() != 0)
            Kraid_SetEnemyPropsToDead();
        else
        {
            EnemyData* v0 = gEnemyData(0);
            v0[1].palette_index = v0->palette_index;
            v0[1].ai_var_A = Low(Fn.nullsub_234);
            v0[1].current_instruction = addr_kKraid_Ilist_8AA4;
            v0[1].instruction_timer = 1;
            v0[1].ai_var_B = 0;
        }
    }

    public static void KraidsTopLint_Init()  // 0xA7AB68
    {
        if (Kraid_CheckIfDead() != 0)
            Kraid_SetEnemyPropsToDead();
        else
        {
            EnemyData* v0 = gEnemyData(0);
            v0[2].palette_index = v0->palette_index;
            v0[2].instruction_timer = 0x7FFF;
            v0[2].current_instruction = addr_kKraid_Ilist_8AFE;
            v0[2].spritemap_pointer = addr_kKraid_Sprmap_A5DF;
            v0[2].ai_var_A = addr_locret_A7B831;
            v0[2].ai_preinstr = 0x7FFF;
            v0[2].ai_var_C = 0;
        }
    }

    public static void KraidsMiddleLint_Init()  // 0xA7AB9C
    {
        if (Kraid_CheckIfDead() != 0)
            Kraid_SetEnemyPropsToDead();
        else
        {
            EnemyData* v0 = gEnemyData(0);
            v0[3].palette_index = v0->palette_index;
            v0[3].instruction_timer = 0x7FFF;
            v0[3].current_instruction = addr_kKraid_Ilist_8AFE;
            v0[3].spritemap_pointer = addr_kKraid_Sprmap_A5DF;
            v0[3].ai_var_A = addr_locret_A7B831;
            v0[3].ai_var_C = 0xfff0;
        }
    }

    public static void KraidsBottomLint_Init()  // 0xA7ABCA
    {
        if (Kraid_CheckIfDead() != 0)
            Kraid_SetEnemyPropsToDead();
        else
        {
            EnemyData* v0 = gEnemyData(0);
            v0[4].palette_index = v0->palette_index;
            v0[4].instruction_timer = 0x7FFF;
            v0[4].current_instruction = addr_kKraid_Ilist_8AFE;
            v0[4].spritemap_pointer = addr_kKraid_Sprmap_A5DF;
            v0[4].ai_var_A = addr_locret_A7B831;
            v0[4].ai_var_C = 0xfff0;
        }
    }

    public static void KraidsFoot_Init()  // 0xA7ABF8
    {
        if (Kraid_CheckIfDead() != 0)
            Kraid_SetEnemyPropsToDead();
        else
        {
            ushort palette_index = Get_Kraid(0)->@base.palette_index;
            Enemy_Kraid* E = Get_Kraid(0x140);
            E->@base.palette_index = palette_index;
            E->@base.current_instruction = addr_kKraid_Ilist_86E7;
            E->@base.instruction_timer = 1;
            E->kraid_var_A = Low(Fn.nullsub_234);
            E->kraid_next = 0;
        }
    }

    public static void Kraid_Main()  // 0xA7AC21
    {
        Kraid_Shot_Mouth();
        Kraid_Palette_Handling();
        Kraid_Shot_Body();
        Kraid_Enemy_Touch();
        Enemy_Kraid* E = Get_Kraid(0);
        reg_BG2HOFS = (ushort)(E->@base.x_width + reg_BG1HOFS - bg1_x_offset - E->@base.x_pos);
        reg_BG2VOFS = (ushort)(layer1_y_pos - E->@base.y_pos + 152);
        CallKraidFunc((uint)(E->kraid_var_A | 0xA70000));
    }

    public static void Kraid_GetsBig_BreakCeilingPlatforms()  // 0xA7AC4D
    {
        ushort kraid_var_F;
        if ((nmi_frame_counter_word & 7) == 0)
            Kraid_SpawnRandomQuakeProjs();
        ushort v0 = 1;
        Enemy_Kraid* E = Get_Kraid(0);
        if ((E->@base.y_pos & 2) != 0)
            v0 = 0xffff;
        E->@base.x_pos += v0;
        --E->@base.y_pos;
        if ((E->@base.y_pos & 3) != 0 || After(kraid_var_F = E->kraid_var_F, (short)(kraid_var_F - 18) >= 0))
        {
        }
        else
        {
            SpawnEprojWithGfx(g_word_A7ACB3[kraid_var_F >> 1], cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
            switch (E->kraid_var_F >> 1)
            {
                case 0:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x06, field_1 = 0x12, field_2 = 0xb7b3 });
                    break;
                case 1:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0d, field_1 = 0x12, field_2 = 0xb7ab });
                    break;
                case 2:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x12, field_2 = 0xb7a3 });
                    break;
                case 3:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0a, field_1 = 0x12, field_2 = 0xb7b3 });
                    break;
                case 4:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x05, field_1 = 0x12, field_2 = 0xb7ab });
                    break;
                case 5:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0c, field_1 = 0x12, field_2 = 0xb7b3 });
                    break;
                case 6:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x03, field_1 = 0x12, field_2 = 0xb7ab });
                    break;
                case 7:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0b, field_1 = 0x12, field_2 = 0xb7ab });
                    break;
                case 8:
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x04, field_1 = 0x12, field_2 = 0xb7b3 });
                    break;
            }
            E->kraid_var_F += 2;
        }
        if (Sign16(E->@base.y_pos - 296))
            E->kraid_var_A = Low(Fn.Kraid_GetsBig_SetBG2TilemapPrioBits);
    }

    public static void Kraid_GetsBig_SetBG2TilemapPrioBits()  // 0xA7AD3A
    {
        ushort v0 = 0;
        do
        {
            tilemap_stuff[v0 >> 1] |= 0x2000;
            v0 += 2;
        }
        while ((short)(v0 - 4096) < 0);
        Enemy_Kraid* E = Get_Kraid(0x40);
        E->@base.properties &= 0xfbff;
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_GetsBig_FinishUpdateBg2Tilemap);
        Kraid_UpdateBg2TilemapTopHalf();
    }

    public static void Kraid_GetsBig_FinishUpdateBg2Tilemap()  // 0xA7AD61
    {
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_GetsBig_DrawRoomBg);
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        E5->@base.instruction_timer = 1;
        E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
        Enemy_Kraid* E2 = Get_Kraid(0x80);
        E2->@base.current_instruction = addr_kKraid_Ilist_8B04;
        Enemy_Kraid* E3 = Get_Kraid(0xC0);
        E3->@base.current_instruction = addr_kKraid_Ilist_8B04;
        Enemy_Kraid* E = Get_Kraid(0x100);
        E->@base.current_instruction = addr_kKraid_Ilist_8B04;
        E2->@base.spritemap_pointer = addr_kKraid_Sprmap_8C6C;
        E3->@base.spritemap_pointer = addr_kKraid_Sprmap_8C6C;
        E->@base.spritemap_pointer = addr_kKraid_Sprmap_8C6C;
        Kraid_UpdateBG2TilemapBottomHalf();
    }

    public static void Kraid_DrawRoomBg()  // 0xA7AD9A
    {
        VramWriteEntry* v3;
        ushort v0 = 192;
        ushort v1 = 0;
        do
        {
            target_palettes[v0 >> 1] = kKraid_Palette2[v1 >> 1];
            v0 += 2;
            v1 += 2;
        }
        while ((short)(v1 - 32) < 0);
        palette_change_num = 0;
        ushort v2 = vram_write_queue_tail;
        v3 = gVramWriteEntry(vram_write_queue_tail);
        v3->size = 512;
        v3->src.addr = addr_kKraidsRoomBg;
        v3->src.bank = 167;
        v3->vram_dst = (ushort)(((reg_BG12NBA & 0xF) << 8) + 16128);
        vram_write_queue_tail = (ushort)(v2 + 7);
    }

    public static void Kraid_GetsBig_DrawRoomBg()  // 0xA7AD8E
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_var_A = Low(Fn.Kraid_GetsBig_FadeInRoomBg);
        E->kraid_var_E = 0;
        E->kraid_var_F = 0;
        Kraid_DrawRoomBg();
    }

    public static void Kraid_SetLintYAndRandomThinkTimer()  // 0xA7ADEF
    {
        short v1;
        Enemy_Kraid* E = Get_Kraid(0);
        Get_Kraid(0x80)->@base.y_pos = (ushort)(E->@base.y_pos - 20);
        Get_Kraid(0xC0)->@base.y_pos = (ushort)(E->@base.y_pos + 46);
        Get_Kraid(0x100)->@base.y_pos = (ushort)(E->@base.y_pos + 112);
        v1 = (short)(random_number & 7);
        if ((random_number & 7) == 0)
            v1 = 2;
        E->kraid_thinking = (ushort)(v1 << 6);
    }

    public static void Kraid_GetsBig_Thinking_Setup()  // 0xA7ADE1
    {
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_GetsBig_Thinking);
        Kraid_SetLintYAndRandomThinkTimer();
    }

    public static void Kraid_Mainloop_Thinking_Setup()  // 0xA7ADE9
    {
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_Mainloop_Thinking);
        Kraid_SetLintYAndRandomThinkTimer();
    }

    public static void Kraid_Lints_Enable(ushort k, ushort a)  // 0xA7AE90
    {
        Enemy_Kraid* E = Get_Kraid(k);
        E->kraid_var_F = a;
        E->kraid_var_A = Low(Fn.Kraid_AlignEnemyToKraid);
        E->kraid_next = Low(Fn.KraidLint_ProduceLint);
        E->kraid_var_B = 0;
    }

    public static void Kraid_GetsBig_FadeInRoomBg()  // 0xA7AE23
    {
        if ((AdvancePaletteFade_BgPalette6() & 1) != 0)
        {
            Kraid_GetsBig_Thinking_Setup();
            Kraid_Lints_Enable(0x80, g_word_A7A916);
            Kraid_Lints_Enable(0xc0, g_word_A7A918);
            Kraid_Lints_Enable(0x100, g_word_A7A91A);
            Enemy_Kraid* E6 = Get_Kraid(0x180);
            E6->kraid_next = Low(Fn.KraidsFingernail_Init);
            Enemy_Kraid* E7 = Get_Kraid(0x1C0);
            E7->kraid_next = Low(Fn.KraidsFingernail_Init);
            E6->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
            E7->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
            E6->kraid_var_F = 64;
            E7->kraid_var_F = 128;
            Get_Kraid(0x40)->kraid_var_C = 1;
            Enemy_Kraid* E0 = Get_Kraid(0);
            E0->kraid_var_B = addr_stru_A796DA;
            E0->kraid_target_x = 288;
            Enemy_Kraid* E5 = Get_Kraid(0x140);
            E5->kraid_var_A = Low(Fn.KraidsFoot_SecondPhaseSetup_WalkToStartPt);
            E5->@base.instruction_timer = 1;
            E5->@base.current_instruction = addr_kKraid_Ilist_8887;
        }
    }

    public static void Kraid_Mainloop_Thinking()  // 0xA7AEA4
    {
        Enemy_Kraid* E = Get_Kraid(0);
        ushort kraid_thinking = E->kraid_thinking;
        if (kraid_thinking != 0)
        {
            ushort v2 = (ushort)(kraid_thinking - 1);
            E->kraid_thinking = v2;
            if (v2 == 0)
            {
                E->kraid_var_A = Low(Fn.Kraid_Main_AttackWithMouthOpen);
                E->kraid_var_B = addr_stru_A796DA;
                E->kraid_var_C = g_stru_A796D2.timer;
            }
        }
    }

    public static void Kraid_GetsBig_Thinking()  // 0xA7AEC4
    {
        Enemy_Kraid* E = Get_Kraid(0);
        ushort kraid_thinking = E->kraid_thinking;
        if (kraid_thinking != 0)
        {
            ushort v2 = (ushort)(kraid_thinking - 1);
            E->kraid_thinking = v2;
            if (v2 == 0)
            {
                E->kraid_var_A = Low(Fn.Kraid_Shot_MouthIsOpen);
                E->kraid_var_B = addr_stru_A796DA;
                E->kraid_var_C = g_stru_A796D2.timer;
            }
        }
    }

    public static void Kraid_Shot_MouthIsOpen()  // 0xA7AEE4
    {
        ushort v2;
        Enemy_Kraid* E = Get_Kraid(0);
        if (Kraid_ProcessKraidInstr() == 0xFFFF)
        {
            E->kraid_var_A = Low(Fn.Kraid_Mainloop_Thinking);
            E->kraid_var_C = 90;
            ushort kraid_mouth_flags = E->kraid_mouth_flags;
            if ((kraid_mouth_flags & 4) != 0 && After(v2 = (ushort)(kraid_mouth_flags - 256), After(E->kraid_mouth_flags = v2, (v2 & 0xFF00) != 0)))
            {
                E->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
                E->kraid_var_F = 64;
                E->kraid_next = Low(Fn.Kraid_InitEyeGlowing);
                E->field_2 = 2;
            }
            else
                E->kraid_mouth_flags = 0;
        }
    }

    public static ushort Kraid_ProcessKraidInstr()  // 0xA7AF32
    {
        Enemy_Kraid* E = Get_Kraid(0);
        ushort result = E->kraid_var_C;
        if (result != 0)
            if (E->kraid_var_C-- == 1)
                return Kraid_ExecuteInstr();
        return result;
    }

    public static void KraidInstr_PlayRoarSfx()  // 0xA7AF94
    {
        QueueSfx2_Max6(0x2D);
    }

    public static void KraidInstr_PlayDyingSfx()  // 0xA7AF9F
    {
        QueueSfx2_Max15(0x2E);
    }

    public static void CallKraidInstr(uint ea)
    {
        switch (ea)
        {
            case Fn.KraidInstr_PlayRoarSfx: KraidInstr_PlayRoarSfx(); return;
            case Fn.KraidInstr_PlayDyingSfx: KraidInstr_PlayDyingSfx(); return;
            default: Unreachable(); break;
        }
    }

    public static ushort Kraid_ExecuteInstr()  // 0xA7AF3D
    {
        Enemy_Kraid* E = Get_Kraid(0);
        RESTART:
        ;
        ushort kraid_var_B = E->kraid_var_B;
        ushort* v2 = (ushort*)RomPtr(0xA7, kraid_var_B);
        ushort result = *v2;
        if (*v2 != 0xFFFF)
            if ((short)(*v2 + 1) < 0)
            {
                CallKraidInstr((uint)(result | 0xA70000));
                E->kraid_var_B += 2;
                goto RESTART;
            }
            else
            {
                E->kraid_var_C = result;
                E->kraid_var_B = (ushort)(kraid_var_B + 8);
                ushort v4 = v2[1];
                ushort v5 = vram_write_queue_tail;
                gVramWriteEntry(vram_write_queue_tail)->size = 704;
                v5 += 2;
                gVramWriteEntry(v5)->size = v4;
                v5 += 2;
                Lo(ref gVramWriteEntry(v5++)->size) = 167;
                gVramWriteEntry(v5)->size = (ushort)((reg_BG2SC & 0xFC) << 8);
                vram_write_queue_tail = (ushort)(v5 + 2);
                return 1;
            }
        return result;
    }

    public static void Kraid_Shot_Mouth()  // 0xA7AFAA
    {
        short v3 = 0;
        Enemy_Kraid* E = null;
        byte* v2 = null;
        ushort v4 = 0;
        byte* v5 = null;
        ushort r22 = 0;
        ushort r20 = 0;
        ushort r18 = 0;
        ushort v6 = 0;
        int v7 = 0;
        ushort v8 = 0;
        ushort kraid_mouth_flags = 0;
        ushort v12 = 0;
        Enemy_Kraid* EL = null;
        E = Get_Kraid(0);
        if (!Sign16(E->kraid_var_A + 0x3AC9))
            return;
        v2 = RomPtr(0xA7, (ushort)(E->kraid_var_B - 8));
        if (Word(v2 + 6) == 0xFFFF)
        {
            v3 = 0;
            goto LABEL_14;
        }
        v4 = Word(v2 + 6);
        E->kraid_var_E = 1;
        v3 = 0;
        v5 = RomPtr(0xA7, v4);
        r22 = (ushort)(E->@base.x_pos + Word(v5));
        r20 = (ushort)(E->@base.y_pos + Word(v5 + 2));
        r18 = (ushort)(E->@base.y_pos + Word(v5 + 6));
        if (projectile_counter != 0)
        {
            v6 = (ushort)(2 * projectile_counter);
        next_1:
            ;
            v7 = v6 >> 1;
            if (!Sign16(projectile_y_pos[v7] - projectile_y_radius[v7] - 1 - r18) || Sign16(projectile_y_radius[v7] + projectile_y_pos[v7] - r20) || Sign16(projectile_x_radius[v7] + projectile_x_pos[v7] - r22))
                goto LABEL_13;
            v8 = projectile_type[v7];
            if ((v8 & 0xF00) != 0)
                goto LABEL_12;
            if ((v8 & 0x10) != 0)
                goto end_1;
        LABEL_13:
            v6 -= 2;
            if ((v6 & 0x8000) != 0)
                goto LABEL_14;
            goto next_1;
        end_1:
            ;
            E->kraid_mouth_flags |= 1;
        LABEL_12:
            collision_detection_index = (ushort)(v6 >> 1);
            NormalEnemyShotAiSkipDeathAnim_CurEnemy();
            projectile_dir[v6 >> 1] |= 0x10;
            v3 = 1;
            v6 = 0;
            goto LABEL_13;
        }
        LABEL_14:
        if (v3 != 0)
        {
            E->kraid_hurt_frame = 6;
            E->kraid_hurt_frame_timer = 2;
            kraid_mouth_flags = E->kraid_mouth_flags;
            if ((kraid_mouth_flags & 2) != 0)
                E->kraid_mouth_flags = (ushort)(kraid_mouth_flags | 4);
            if (Sign16(E->@base.health - 1) && Sign16(E->kraid_var_A + 0x3CA0))
            {
                E->kraid_var_A = Low(Fn.Kraid_Death_Init);
                E->kraid_mouth_flags = 0;
                E->@base.properties |= kEnemyProps_Tangible;
                Kraid_SetupGfxWithTilePrioClear(0xdfff);
                v12 = 0;
                do
                {
                    EL = Get_Kraid(v12);
                    EL->@base.properties |= kEnemyProps_Tangible;
                    v12 += 64;
                }
                while ((short)(v12 - 384) < 0);
                if (Sign16(E->kraid_var_B + 0x68F2))
                    E->kraid_var_B += 60;
            }
        }
    }

    public static void Kraid_SpawnExplosionEproj(ushort k)  // 0xA7B0CB
    {
        int v1 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = projectile_x_pos[v1], y = projectile_y_pos[v1] };
        ushort v2 = (ushort)((projectile_type[v1] & 0x200) == 0 ? 6 : 29);
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v2);
        QueueSfx1_Max6(0x3D);
    }

    public static void Kraid_Enemy_Touch()  // 0xA7B0F3
    {
        short v1;
        Enemy_Kraid* E = Get_Kraid(0);
        if (Sign16(E->kraid_var_A + 0x3CA0))
        {
            ushort r18 = (ushort)(samus_x_radius + samus_x_pos);
            v1 = (short)(samus_y_pos - E->@base.y_pos);
            int i;
            for (i = 0; ; i += 4)
            {
                int v3 = i >> 1;
                if ((short)(v1 - g_word_A7B161[v3]) >= 0 || (short)(v1 - g_word_A7B161[v3 + 2]) >= 0)
                    break;
            }
            if ((short)(E->@base.x_pos + g_word_A7B161[(i >> 1) + 1] - r18) < 0)
            {
                if (!Sign16(samus_x_pos - 40))
                {
                    samus_x_pos -= 8;
                    samus_prev_x_pos = samus_x_pos;
                }
                ushort kraid_min_y_pos_eject = (ushort)(samus_y_pos - 8);
                if ((short)(samus_y_pos - 8 - E->kraid_min_y_pos_eject) < 0)
                    kraid_min_y_pos_eject = E->kraid_min_y_pos_eject;
                samus_y_pos = kraid_min_y_pos_eject;
                samus_prev_y_pos = kraid_min_y_pos_eject;
                Kraid_Func_1();
                if (samus_invincibility_timer == 0)
                    NormalEnemyTouchAi();
            }
        }
    }

    public static void Kraid_Shot_Body()  // 0xA7B181
    {
        short v11 = 0;
        ushort j = 0;
        Enemy_Kraid* E = null;
        ushort R48 = 0;
        byte* v2 = null;
        byte* v3 = null;
        ushort r22 = 0;
        ushort r20 = 0;
        ushort r18 = 0;
        int i = 0;
        int v5 = 0;
        int v10 = 0;
        int v13 = 0;
        int v6 = 0;
        ushort kraid_mouth_flags = 0;
        E = Get_Kraid(0);
        if (Sign16(E->kraid_var_A + 0x3AC9))
        {
            E->kraid_var_E = 0;
            E->kraid_mouth_flags &= 0xfffe;
            R48 = 0;
            v2 = RomPtr(0xA7, (ushort)(E->kraid_var_B - 8));
            v3 = RomPtr(0xA7, Word(v2 + 4));
            r22 = (ushort)(E->@base.x_pos + Word(v3));
            r20 = (ushort)(E->@base.y_pos + Word(v3 + 2));
            r18 = (ushort)(E->@base.y_pos + Word(v3 + 6));
            if (projectile_counter != 0)
                for (i = 2 * projectile_counter; i >= 0; i -= 2)
                {
                    v5 = i >> 1;
                    if (!Sign16(projectile_y_pos[v5] - projectile_y_radius[v5] - 1 - r18))
                        goto else_2;
                    if (!Sign16(projectile_y_radius[v5] + projectile_y_pos[v5] - r20) && !Sign16(projectile_x_radius[v5] + projectile_x_pos[v5] - r22))
                        goto LABEL_7;
                    goto end_2;
                else_2:
                    ;
                    v10 = i >> 1;
                    r18 = (ushort)(projectile_x_radius[v10] + projectile_x_pos[v10]);
                    v11 = (short)(projectile_y_pos[v10] - E->@base.y_pos);
                    for (j = 0; ; j += 4)
                    {
                        v13 = j >> 1;
                        if ((short)(v11 - g_word_A7B161[v13]) >= 0 || (short)(v11 - g_word_A7B161[v13 + 2]) >= 0)
                            break;
                    }
                    if (!((short)(E->@base.x_pos + g_word_A7B161[(j >> 1) + 1] - r18) < 0))
                        goto end_1;
                LABEL_7:
                    Kraid_SpawnExplosionEproj((ushort)i);
                    v6 = i >> 1;
                    projectile_dir[v6] |= 0x10;
                    if ((projectile_type[v6] & 0x10) != 0)
                        E->kraid_mouth_flags |= 1;
                    ++R48;
                end_1:
                    ;
                end_2:
                    ;
                }
            if (R48 != 0)
                if (E->kraid_var_A == Low(Fn.Kraid_Mainloop_Thinking))
                {
                    E->kraid_var_A = Low(Fn.Kraid_InitEyeGlowing);
                    kraid_mouth_flags = E->kraid_mouth_flags;
                    if ((kraid_mouth_flags & 1) != 0)
                        E->kraid_mouth_flags = (ushort)(kraid_mouth_flags | 0x302);
                }
        }
    }

    public static void Kraid_Palette_Handling()  // 0xA7B337
    {
        Enemy_Kraid* E = null;
        ushort v1 = 0;
        E = Get_Kraid(0);
        if (!Sign16(E->@base.health - 1))
            goto end_1;
        E->kraid_hurt_frame = E->@base.health;
        LABEL_6:
        Kraid_HurtFlash_Handling();
        Kraid_HealthBasedPaletteHandling();
        return;
        end_1:
        ;
        if (E->kraid_hurt_frame != 0)
        {
            v1 = (ushort)(E->kraid_hurt_frame_timer - 1);
            E->kraid_hurt_frame_timer = v1;
            if (v1 == 0)
            {
                E->kraid_hurt_frame_timer = 2;
                --E->kraid_hurt_frame;
                goto LABEL_6;
            }
        }
    }

    public static void Kraid_HurtFlash_Handling()  // 0xA7B371
    {
        ushort v0 = 0;
        if ((Get_Kraid(0)->kraid_hurt_frame & 1) == 0)
            v0 = 32;
        ushort v1 = 0;
        do
        {
            palette_buffer[(v1 >> 1) + 240] = kKraid_SprPalette7_KraidDeath[v0 >> 1];
            v1 += 2;
            v0 += 2;
        }
        while ((short)(v1 - 32) < 0);
    }

    public static void Kraid_HealthBasedPaletteHandling()  // 0xA7B394
    {
        ushort v0 = 0;
        Enemy_Kraid* E = Get_Kraid(0);
        if ((E->kraid_hurt_frame & 1) == 0)
        {
            ushort v2 = 14;
            ushort health = E->@base.health;
            do
            {
                if ((short)(health - Get_Kraid(v2)->kraid_healths_8ths[0]) >= 0)
                    break;
                v2 -= 2;
            }
            while (v2 != 0);
            v0 = (ushort)(16 * (v2 + 2));
        }
        ushort v4 = 0;
        do
        {
            int v5 = v0 >> 1;
            int v6 = v4 >> 1;
            palette_buffer[v6 + 112] = kKraid_BgPalette7[v5];
            palette_buffer[v6 + 240] = kKraid_SprPalette7_KraidDeath[v5];
            v0 += 2;
            v4 += 2;
        }
        while ((short)(v4 - 32) < 0);
    }

    public static ushort* Kraid_Instr_1(ushort k, ushort* jp)  // 0xA7B633
    {
        return jp;
    }

    public static ushort* Kraid_Instr_DecYpos(ushort k, ushort* jp)  // 0xA7B636
    {
        Enemy_Kraid* E = Get_Kraid(0);
        --E->@base.y_pos;
        return jp;
    }

    public static ushort* Kraid_Instr_IncrYpos_Shake(ushort k, ushort* jp)  // 0xA7B63C
    {
        Enemy_Kraid* E = Get_Kraid(0);
        ++E->@base.y_pos;
        earthquake_type = 1;
        earthquake_timer = 10;
        return jp;
    }

    public static ushort* Kraid_Instr_PlaySound_0x76(ushort k, ushort* jp)  // 0xA7B64E
    {
        QueueSfx2_Max6(0x76);
        return jp;
    }

    public static ushort* Kraid_Instr_XposMinus3(ushort k, ushort* jp)  // 0xA7B65A
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->@base.x_pos -= g_word_A7A91C;
        return jp;
    }

    public static ushort* Kraid_Instr_XposMinus3b(ushort k, ushort* jp)  // 0xA7B667
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->@base.x_pos -= g_word_A7A91C;
        return jp;
    }

    public static ushort* Kraid_Instr_XposPlus3(ushort k, ushort* jp)  // 0xA7B674
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->@base.x_pos += g_word_A7A920;
        return jp;
    }

    public static ushort* Kraid_Instr_MoveHimRight(ushort k, ushort* jp)  // 0xA7B683
    {
        ushort v3;
        Enemy_Kraid* E = Get_Kraid(0);
        if (Sign16(E->@base.x_pos - 320) || After(v3 = (ushort)(E->kraid_target_x - 1), (E->kraid_target_x = v3) == 0))
            if (Enemy_MoveRight_IgnoreSlopes(0, (short)g_word_A7A922 << 16) != 0)
            {
                earthquake_type = 0;
                earthquake_timer = 7;
                ushort x_pos = Get_Kraid(0)->@base.x_pos;
                Get_Kraid(0x140)->@base.x_pos = x_pos;
            }
        return jp;
    }

    public static void Kraid_InitEyeGlowing()  // 0xA7B6BF
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_var_A = Low(Fn.Kraid_Shot_MouthIsOpen);
        E->kraid_var_A = Low(Fn.Kraid_Shot_GlowHisEye);
        E->kraid_var_B = addr_stru_A7974A + 8;
        E->kraid_var_C = g_stru_A7974A[0].timer;
        Kraid_Shot_GlowHisEye();
    }

    public static void Kraid_Shot_GlowHisEye()  // 0xA7B6D7
    {
        short v1;
        Kraid_ProcessKraidInstr();
        ushort v0 = 226;
        v1 = 0;
        do
        {
            int v2 = v0 >> 1;
            ushort v3 = (ushort)((palette_buffer[v2] & 0x1F) + 1);
            if (!Sign16((palette_buffer[v2] & 0x1F) - 30))
            {
                ++v1;
                v3 = 31;
            }
            ushort v4 = (ushort)((palette_buffer[v2] & 0x3E0) + 32);
            if (!Sign16((palette_buffer[v2] & 0x3E0) - 960))
            {
                ++v1;
                v4 = 992;
            }
            palette_buffer[v2] = (ushort)(v4 | v3 | palette_buffer[v2] & 0xFC00);
            v0 += 2;
        }
        while ((short)(v0 - 232) < 0);
        if ((short)(v1 - 6) >= 0)
            Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_Shot_UnglowEye);
    }

    public static void Kraid_Shot_UnglowEye()  // 0xA7B73D
    {
        Enemy_Kraid* E = Get_Kraid(0);
        ushort v0 = 14;
        ushort health = E->@base.health;
        do
        {
            if ((short)(health - Get_Kraid(v0)->kraid_healths_8ths[0]) >= 0)
                break;
            v0 -= 2;
        }
        while (v0 != 0);
        ushort v2 = (ushort)(16 * (v0 + 2));
        ushort v3 = 226;
        ushort r20 = 0;
        ushort r18;
        do
        {
            int v4 = v3 >> 1;
            r18 = (ushort)(palette_buffer[v4] & 0x1F);
            int v5 = v2 >> 1;
            if ((kKraid_BgPalette7[v5 + 1] & 0x1F) != r18)
            {
                ++r20;
                --palette_buffer[v4];
            }
            r18 = (ushort)(palette_buffer[v4] & 0x3E0);
            if ((kKraid_BgPalette7[v5 + 1] & 0x3E0) != r18)
            {
                ++r20;
                palette_buffer[v4] -= 32;
            }
            v3 += 2;
            v2 += 2;
        }
        while ((short)(v3 - 232) < 0);
        if (r20 == 0)
        {
            E->kraid_var_A = Low(Fn.Kraid_Shot_MouthIsOpen);
            E->kraid_var_B = addr_stru_A796DA;
            E->kraid_var_C = g_stru_A796D2.timer;
        }
    }

    public static void KraidsArm_Main()  // 0xA7B7BD
    {
        ushort r18 = (ushort)(layer1_y_pos + 224);
        Enemy_Kraid* E = Get_Kraid(0);
        ushort v1 = (ushort)(E->@base.y_pos - 44);
        Enemy_Kraid* E1 = Get_Kraid(0x40);
        E1->@base.y_pos = v1;
        ushort v3 = v1;
        ushort v4 = (ushort)(E1->@base.properties | 0x100);
        if ((short)(v3 - layer1_y_pos) >= 0 && (short)(v3 - r18) < 0)
            v4 = (ushort)(E1->@base.properties & 0xFEFF);
        E1->@base.properties = v4;
        E1->@base.x_pos = E->@base.x_pos;
        if ((byte)(E->kraid_mouth_flags >> 8) != 0)
            ++E1->@base.instruction_timer;
    }

    public static void KraidLintCommon_Main(ushort k)  // 0xA7B822
    {
        Kraid_EnemyTouch_Lint(k);
        EnemyData* v1 = gEnemyData(k);
        CallKraidFunc((uint)(v1->ai_var_A | 0xA70000));
    }

    public static void KraidsTopLint_Main()  // 0xA7B801
    {
        gEnemyData(0x80)->instruction_timer = 0x7FFF;
        KraidLintCommon_Main(0x80);
    }

    public static void KraidsMiddleLint_Main()  // 0xA7B80D
    {
        gEnemyData(0xC0)->instruction_timer = 0x7FFF;
        KraidLintCommon_Main(0xC0);
    }

    public static void KraidsBottomLint_Main()  // 0xA7B819
    {
        gEnemyData(0x100)->instruction_timer = 0x7FFF;
        KraidLintCommon_Main(0x100);
    }

    public static void KraidLint_ProduceLint(ushort k)  // 0xA7B832
    {
        EnemyData* v1 = gEnemyData(k);
        v1->properties &= 0xFAFF;
        v1->x_pos = (ushort)(v1->ai_var_C + gEnemyData(0)->x_pos - v1->ai_var_B);
        ushort v2 = (ushort)(v1->ai_var_B + 1);
        v1->ai_var_B = v2;
        if (!Sign16(v2 - 32))
        {
            v1->ai_var_A = Low(Fn.KraidLint_ChargeLint);
            v1->ai_preinstr = 30;
        }
    }

    public static void KraidLint_ChargeLint(ushort k)  // 0xA7B868
    {
        EnemyData* E = gEnemyData(k);
        short v1 = 0;
        if ((E->ai_preinstr & 1) != 0)
            v1 = 3584;
        E->palette_index = (ushort)v1;
        E->x_pos = (ushort)(E->ai_var_C + gEnemyData(0)->x_pos - E->ai_var_B);
        if (E->ai_preinstr-- == 1)
        {
            E->ai_var_A = Low(Fn.KraidLint_FireLint);
            QueueSfx3_Max6(0x1F);
        }
    }

    public static void KraidLint_FireLint(ushort k)  // 0xA7B89B
    {
        Enemy_Kraid* E = Get_Kraid(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(g_word_A7A928 << 16 | g_word_A7A926));
        if (Sign16(E->@base.x_pos - 56))
            E->@base.properties |= kEnemyProps_Tangible;
        if (Sign16(E->@base.x_pos - 32))
        {
            E->@base.properties |= kEnemyProps_Invisible;
            E->kraid_var_A = Low(Fn.Kraid_AlignEnemyToKraid);
            E->kraid_var_F = 300;
            E->kraid_next = Low(Fn.KraidLint_ProduceLint);
            E->kraid_var_B = 0;
        }
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            AddToHiLo(Ptr(ref extra_samus_x_displacement), Ptr(ref extra_samus_x_subdisplacement), (uint)-(g_word_A7A928 << 16 | g_word_A7A926));
            if (Sign16(extra_samus_x_displacement + 16))
                extra_samus_x_displacement = 0xfff0;
        }
    }

    public static void KraidFingernail_WaitForLintXpos(ushort k)  // 0xA7B907
    {
        Enemy_Kraid* E2 = Get_Kraid(0x80);
        if (!Sign16(E2->@base.x_pos - 256))
        {
            Enemy_Kraid* E = Get_Kraid(k);
            E->kraid_var_A = E->kraid_next;
            E->@base.properties &= 0xFAFF;
        }
    }

    public static void KraidEnemy_HandleFunctionTimer(ushort k)  // 0xA7B92D
    {
        Enemy_Kraid* E = Get_Kraid(k);
        if (E->kraid_var_F != 0 && E->kraid_var_F-- == 1)
            E->kraid_var_A = E->kraid_next;
    }

    public static void Kraid_AlignEnemyToKraid(ushort k)  // 0xA7B923
    {
        ushort x_pos = Get_Kraid(0)->@base.x_pos;
        Enemy_Kraid* E = Get_Kraid(k);
        E->@base.x_pos = (ushort)(x_pos - E->@base.x_width);
        KraidEnemy_HandleFunctionTimer(k);
    }

    public static void KraidEnemy_DecrementEnemyFunctionTimer()  // 0xA7B93F
    {
        Enemy_Kraid* E = Get_Kraid(cur_enemy_index);
        if (E->kraid_var_F != 0)
            if (E->kraid_var_F-- == 1)
            {
                E->kraid_var_A = E->kraid_next;
                E->@base.current_instruction = addr_kKraid_Ilist_8887;
                E->@base.instruction_timer = 1;
            }
    }

    public static void KraidFoot_FirstPhase_Thinking(ushort k)  // 0xA7B960
    {
        Kraid_HandleFirstPhase();
        KraidEnemy_HandleFunctionTimer(k);
    }

    public static void KraidEnemy_ProcessInstrEnemyTimer(ushort k)  // 0xA7B965
    {
        Kraid_ProcessKraidInstr();
        KraidEnemy_HandleFunctionTimer(k);
    }

    public static void Kraid_EnemyTouch_Lint(ushort k)  // 0xA7B96A
    {
        Enemy_Kraid* E = Get_Kraid(k);
        if ((E->@base.properties & kEnemyProps_Tangible) == 0 && samus_invincibility_timer == 0)
        {
            ushort r18 = (ushort)(g_stru_A792B7.left + E->@base.x_pos - 2);
            if (!Sign16(samus_x_radius + samus_x_pos - r18))
                if (Sign16(samus_x_pos - samus_x_radius - r18))
                {
                    ushort r22 = (ushort)(g_stru_A792B7.top + E->@base.y_pos + 2);
                    if (!Sign16(samus_y_radius + samus_y_pos - r22))
                    {
                        ushort r24 = (ushort)(g_stru_A792B7.bottom + E->@base.y_pos - 2);
                        if (Sign16(samus_y_pos - samus_y_radius - r24))
                        {
                            ushort v2 = (ushort)(extra_samus_x_displacement + ~(samus_x_radius + 16));
                            if (!Sign16(v2 - 16))
                                v2 = 16;
                            extra_samus_x_displacement = v2;
                            NormalEnemyTouchAi();
                            E->@base.properties |= kEnemyProps_Tangible;
                        }
                    }
                }
        }
    }

    public static void KraidsFoot_Main()  // 0xA7B9F6
    {
        short v3;
        EnemyData* v0 = gEnemyData(0);
        v0[5].x_pos = v0->x_pos;
        ushort v1 = (ushort)(v0->y_pos + 100);
        v0[5].y_pos = v1;
        ushort v2 = v1;
        v3 = (short)(v1 - 224);
        ushort v4 = (ushort)(v0[5].properties & 0xFEFF);
        if ((short)(v2 - layer1_y_pos) >= 0)
        {
            if ((short)(v3 - layer1_y_pos) >= 0)
                v4 |= 0x100;
        }
        else
            v4 |= 0x100;
        v0[5].properties = v4;
        CallKraidFunc((uint)(v0[5].ai_var_A | 0xA70000));
    }

    public static void Kraid_SetWalkingBackwards(ushort j, ushort a)  // 0xA7BB0D
    {
        Get_Kraid(0)->kraid_target_x = a;
        Enemy_Kraid* E = Get_Kraid(0x140);
        E->kraid_next = j;
        E->kraid_var_A = Low(Fn.KraidsFoot_SecondPhase_WalkingBackwards);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_8887;
    }

    public static void Kraid_SetWalkingForwards(ushort j, ushort a)  // 0xA7BB29
    {
        Get_Kraid(0)->kraid_target_x = a;
        Enemy_Kraid* E = Get_Kraid(0x140);
        E->kraid_next = j;
        E->kraid_var_A = Low(Fn.KraidsFoot_SecondPhase_WalkForward);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_86F3;
    }

    public static void KraidsFoot_SecondPhase_Thinking()  // 0xA7BA2E
    {
        short v4;
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        ushort v1 = (ushort)(E5->kraid_next - 1);
        E5->kraid_next = v1;
        if (v1 == 0)
        {
            ushort v2 = 0;
            Enemy_Kraid* E0;
            while (true)
            {
                E0 = Get_Kraid(0);
                if (E0->@base.x_pos == g_word_A7BA7D[v2 >> 1])
                    break;
                v2 += 4;
                if ((short)(v2 - 24) >= 0)
                {
                    v2 = 4;
                    break;
                }
            }
            v4 = (short)(random_number & 0x1C);
            if (!Sign16(v4 - 16))
                v4 = 16;
            ushort* v5 = (ushort*)RomPtr(0xA7, (ushort)(g_word_A7BA7D[(v2 >> 1) + 1] + v4));
            ushort v6 = v5[1];
            if ((short)(*v5 - E0->@base.x_pos) >= 0)
                Kraid_SetWalkingBackwards(v6, *v5);
            else
                Kraid_SetWalkingForwards(v6, *v5);
        }
    }

    public static void KraidsFoot_SecondPhase_WalkingBackwards()  // 0xA7BB45
    {
        Enemy_Kraid* E0 = Get_Kraid(0);
        ushort kraid_target_x = E0->kraid_target_x;
        if (kraid_target_x != E0->@base.x_pos)
        {
            if ((short)(kraid_target_x - E0->@base.x_pos) >= 0)
                return;
            E0->@base.x_pos = kraid_target_x;
        }
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        if (!Sign16(E5->@base.current_instruction + 0x76C7))
        {
            E5->kraid_var_A = Low(Fn.KraidsFoot_SecondPhase_Thinking);
            E5->@base.instruction_timer = 1;
            E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
        }
    }

    public static void KraidsFoot_SecondPhaseSetup_WalkToStartPt()  // 0xA7BB6E
    {
        Enemy_Kraid* E0 = Get_Kraid(0);
        ushort kraid_target_x = E0->kraid_target_x;
        if (kraid_target_x != E0->@base.x_pos)
        {
            if ((short)(kraid_target_x - E0->@base.x_pos) >= 0)
                return;
            E0->@base.x_pos = kraid_target_x;
        }
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        if (!Sign16(E5->@base.current_instruction + 0x76C7))
        {
            E5->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
            E5->kraid_var_F = 180;
            E5->kraid_next = Low(Fn.KraidsFoot_SecondPhase_Init);
            E5->@base.instruction_timer = 1;
            E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
        }
    }

    public static void KraidsFoot_SecondPhase_Init()  // 0xA7BBA4
    {
        Kraid_SetWalkingBackwards(0xB4, 0x160);
    }

    public static void KraidsFoot_SecondPhase_WalkForward()  // 0xA7BBAE
    {
        Enemy_Kraid* E0 = Get_Kraid(0);
        ushort kraid_target_x = E0->kraid_target_x;
        if ((short)(kraid_target_x - E0->@base.x_pos) < 0)
        {
            Enemy_Kraid* E5 = Get_Kraid(0x140);
            if (E5->@base.current_instruction == addr_off_A787BB)
            {
                E5->@base.current_instruction = addr_kKraid_Ilist_86F3;
                E5->@base.instruction_timer = 1;
            }
        }
        else
        {
            E0->@base.x_pos = kraid_target_x;
            Enemy_Kraid* E5 = Get_Kraid(0x140);
            if (E5->@base.current_instruction == addr_off_A787BB)
            {
                E5->kraid_var_A = Low(Fn.KraidsFoot_SecondPhase_Thinking);
                E5->@base.instruction_timer = 1;
                E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
            }
        }
    }

    public static void Kraid_Main_AttackWithMouthOpen()  // 0xA7BBEA
    {
        ushort v3;
        Enemy_Kraid* E = Get_Kraid(0);
        if (Kraid_ProcessKraidInstr() == 0xFFFF)
        {
            Kraid_Mainloop_Thinking_Setup();
            E->kraid_var_C = 90;
            ushort kraid_mouth_flags = E->kraid_mouth_flags;
            if ((kraid_mouth_flags & 4) != 0 && After(v3 = (ushort)(kraid_mouth_flags - 256), After(E->kraid_mouth_flags = v3, (v3 & 0xFF00) != 0)))
            {
                E->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
                E->kraid_var_F = 64;
                E->kraid_next = Low(Fn.Kraid_InitEyeGlowing);
                E->field_2 = 2;
            }
            else
                E->kraid_mouth_flags = 0;
        }
        else if (*((ushort*)RomPtr(0xA7, (ushort)(E->kraid_var_B - 8)) + 1) == addr_kKraidTilemaps_3 && (E->kraid_var_C & 0xF) == 0)
        {
            SpawnEprojWithGfx(g_word_A7BC65[(random_number & 0xE) >> 1], (ushort)(random_number & 0xE), addr_kEproj_RocksKraidSpits);
            QueueSfx3_Max6(0x1E);
        }
    }

    public static void KraidsGoodFingernail_Touch()  // 0xA7BCCF
    {
        ushort v0 = 0;
        NormalEnemyTouchAi();
        EnemyDeathAnimation(cur_enemy_index, v0);
    }

    public static void KraidsBadFingernail_Touch()  // 0xA7BCDE
    {
        ushort v0 = 0;
        NormalEnemyTouchAi();
        EnemyDeathAnimation(cur_enemy_index, v0);
    }

    public static void KraidFingernailInit(ushort k)  // 0xA7BCF2
    {
        ushort palette_index = Get_Kraid(0)->@base.palette_index;
        Enemy_Kraid* E = Get_Kraid(k);
        E->@base.palette_index = palette_index;
        E->kraid_var_B = 40;
        E->@base.properties |= kEnemyProps_Invisible;
        E->@base.instruction_timer = 0x7FFF;
        E->@base.current_instruction = addr_kKraid_Ilist_8B0A;
        E->@base.spritemap_pointer = kKraid_Ilist_8B0A.field_2;
        E->kraid_next = Low(Fn.KraidsFingernail_Init);
        E->kraid_var_A = Low(Fn.KraidEnemy_HandleFunctionTimer);
        E->kraid_var_F = 64;
    }

    public static void KraidsGoodFingernail_Init()  // 0xA7BCEF
    {
        KraidFingernailInit(cur_enemy_index);
    }

    public static void KraidsBadFingernail_Init()  // 0xA7BD2D
    {
        KraidFingernailInit(cur_enemy_index);
    }

    public static void KraidsGoodFingernail_Main()  // 0xA7BD32
    {
        EnemyData* v0 = gEnemyData(0);
        if (Sign16(v0->health - 1))
        {
            EnemyData* v1 = gEnemyData(0);
            v1[6].properties |= kEnemyProps_Deleted | kEnemyProps_Invisible;
        }
        else
            CallKraidFunc((uint)(v0[6].ai_var_A | 0xA70000));
    }

    public static void KraidsBadFingernail_Main()  // 0xA7BD49
    {
        EnemyData* v0 = gEnemyData(0);
        if (Sign16(v0->health - 1))
        {
            EnemyData* v1 = gEnemyData(0);
            v1[7].properties |= kEnemyProps_Deleted | kEnemyProps_Invisible;
        }
        else
            CallKraidFunc((uint)(v0[7].ai_var_A | 0xA70000));
    }

    public static void KraidsFingernail_Init()  // 0xA7BD60
    {
        ushort v2 = 0;
        ushort kraid_var_E = 0;
        byte* v3 = null;
        Enemy_Kraid* E = null;
        ushort v7 = 0;
        Enemy_Kraid* E0 = null;
        kraid_var_E = Get_Kraid(0x180)->kraid_var_E;
        if (cur_enemy_index == 384)
            kraid_var_E = Get_Kraid(0x1C0)->kraid_var_E;
        if (Sign16(kraid_var_E))
            v2 = g_off_A7BE3E[(random_number & 6) >> 1];
        else
            v2 = g_off_A7BE46[(random_number & 6) >> 1];
        v3 = RomPtr(0xA7, v2);
        E = Get_Kraid(cur_enemy_index);
        E->kraid_var_B = Word(v3);
        E->kraid_var_C = Word(v3 + 2);
        E->kraid_var_D = Word(v3 + 4);
        E->kraid_var_E = Word(v3 + 6);
        E->kraid_parameter_1 = 1;
        E->@base.properties &= 0xfaff;
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_8B0A;
        E->kraid_var_A = Low(Fn.KraidsFingernail_Fire);
        if ((random_number & 1) == 0)
            goto LABEL_7;
        v7 = Get_Kraid(0x180)->kraid_healths_8ths[1];
        if (cur_enemy_index != 448)
            v7 = Get_Kraid(0x1C0)->kraid_healths_8ths[1];
        if (!(v7 == 1))
            goto else_1;
        LABEL_7:
        E->kraid_healths_8ths[1] = 0;
        E0 = Get_Kraid(0);
        E->@base.x_pos = (ushort)(E0->@base.x_pos - E0->@base.x_width - E->@base.x_width & 0xFFF0);
        E->@base.y_pos = (ushort)(Get_Kraid(0x40)->@base.y_pos + 128);
        goto end_1;
        else_1:
        ;
        E->kraid_healths_8ths[1] = 1;
        E->@base.x_pos = 50;
        E->@base.y_pos = 240;
        E->kraid_var_B = 0;
        E->kraid_var_C = 1;
        E->kraid_var_D = 0;
        E->kraid_var_E = 0;
        E->kraid_var_A = Low(Fn.KraidFingernail_WaitForLintXpos);
        E->kraid_next = Low(Fn.KraidsFingernail_Fire);
        E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Invisible;
        end_1:
        ;
    }

    public static void KraidsFingernail_Fire(ushort k)  // 0xA7BE8E
    {
        EnemyData* v1 = gEnemyData(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)v1->ai_var_C << 16 | v1->ai_var_B)) != 0)
        {
            v1->ai_var_B = (ushort)-v1->ai_var_B;
            v1->ai_var_C = (ushort)-v1->ai_var_C;
        }
        else
        {
            int i;
            EnemyData* v3;
            EnemyData* v4;
            for (i = 0; ; i += 4)
            {
                v3 = gEnemyData(0);
                v4 = gEnemyData(k);
                if ((short)(g_word_A7BF1D[(i >> 1) + 1] + v3->y_pos - v4->y_pos) < 0)
                    break;
            }
            ushort r18 = (ushort)(g_word_A7BF1D[i >> 1] + v3->x_pos);
            if (!Sign16(v4->x_width + v4->x_pos - r18) && (v4->ai_var_C & 0x8000) == 0)
            {
                v4->ai_var_B = (ushort)-v4->ai_var_B;
                v4->ai_var_C = (ushort)-v4->ai_var_C;
            }
        }
        EnemyData* v5 = gEnemyData(k);
        if (Enemy_MoveDown(k, (int)((uint)v5->ai_var_E << 16 | v5->ai_var_D)) != 0)
            SetHiLo(&v5->ai_var_E, &v5->ai_var_D, (uint)-(v5->ai_var_E << 16 | v5->ai_var_D));
    }

    public static void KraidsFoot_PrepareToLungeForward()  // 0xA7BF2D
    {
        Kraid_HandleFirstPhase();
        EnemyData* v0 = gEnemyData(0);
        if (!Sign16(v0[1].current_instruction + 0x75C9))
        {
            v0[1].current_instruction = addr_kKraid_Ilist_8AF0;
            v0[1].instruction_timer = 1;
            v0[5].instruction_timer = 1;
            v0[5].current_instruction = addr_kKraid_Ilist_87BD;
            v0[5].ai_var_A = Low(Fn.KraidsFoot_FirstPhase_LungeForward);
            v0[5].ai_preinstr = 0;
        }
    }

    public static void KraidsFoot_FirstPhase_LungeForward()  // 0xA7BF5D
    {
        Kraid_HandleFirstPhase();
        Enemy_Kraid* E = Get_Kraid(0);
        if (Sign16(E->@base.x_pos - 92))
            E->@base.x_pos = 92;
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        if (E5->@base.current_instruction == addr_off_A78885)
            if (E->@base.x_pos == 92)
            {
                E5->kraid_next = Low(Fn.KraidsFoot_FirstPhase_RetreatFromLunge);
                E5->kraid_var_A = Low(Fn.KraidEnemy_DecrementEnemyFunctionTimer);
                E5->kraid_var_F = 1;
                E5->@base.instruction_timer = 1;
                E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
            }
            else
            {
                E5->@base.instruction_timer = 1;
                E5->@base.current_instruction = addr_kKraid_Ilist_87BD;
            }
    }

    public static void KraidsFoot_FirstPhase_RetreatFromLunge()  // 0xA7BFAB
    {
        Kraid_HandleFirstPhase();
        Enemy_Kraid* E0 = Get_Kraid(0);
        if (!Sign16(E0->@base.x_pos - 176))
            E0->@base.x_pos = 176;
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        if (!Sign16(E5->@base.current_instruction + 0x76C7))
            if (E0->@base.x_pos == 176)
            {
                Enemy_Kraid* E1 = Get_Kraid(0x40);
                E1->@base.current_instruction = addr_kKraid_Ilist_89F3;
                E1->@base.instruction_timer = 1;
                E5->@base.instruction_timer = 1;
                E5->@base.current_instruction = addr_kKraid_Ilist_86ED;
                E5->kraid_var_A = Low(Fn.KraidFoot_FirstPhase_Thinking);
                E5->kraid_var_F = 300;
                E5->kraid_next = Low(Fn.KraidsFoot_PrepareToLungeForward);
            }
            else
            {
                Enemy_Kraid* E = Get_Kraid(cur_enemy_index);
                E->@base.current_instruction = addr_kKraid_Ilist_8887;
                E->@base.instruction_timer = 1;
            }
    }

    public static void Kraid_HandleFirstPhase()  // 0xA7C005
    {
        Enemy_Kraid* E0 = Get_Kraid(0);
        if ((short)(E0->@base.health - E0->kraid_healths_8ths[6]) < 0)
        {
            E0->kraid_var_A = Low(Fn.KraidEnemy_ProcessInstrEnemyTimer);
            E0->kraid_var_F = Code(0xA7C015, 180);
            E0->kraid_next = Low(Fn.Kraid_GetsBig_ReleaseCamera);
            ushort v2 = *((ushort*)RomPtr(0xA7, E0->kraid_var_B) + 1);
            ushort v3 = 50;
            if (v2 != addr_kKraidTilemaps_0)
            {
                v3 = 42;
                if (v2 != addr_kKraidTilemaps_1)
                {
                    v3 = 34;
                    if (v2 != addr_kKraidTilemaps_2)
                        v3 = 26;
                }
            }
            E0->kraid_var_B = (ushort)(v3 - 26918);
            E0->kraid_var_C = *(ushort*)((byte*)Ptr(ref g_stru_A796D2.timer) + v3);
            earthquake_type = 4;
            earthquake_timer = 340;
            Enemy_Kraid* E5 = Get_Kraid(0x140);
            E5->@base.current_instruction = addr_kKraid_Ilist_86E7;
            E5->@base.instruction_timer = 1;
            E5->kraid_var_A = Low(Fn.nullsub_234);
            Enemy_Kraid* E1 = Get_Kraid(0x40);
            E1->@base.current_instruction = addr_kKraid_Ilist_89F3;
            E1->@base.instruction_timer = 1;
            Enemy_Kraid* E2 = Get_Kraid(0x80);
            E2->@base.properties |= 0x100;
            Enemy_Kraid* E3 = Get_Kraid(0xC0);
            E3->@base.properties |= 0x100;
            Enemy_Kraid* E4 = Get_Kraid(0x100);
            E4->@base.properties |= 0x100;
            E1->@base.properties |= 0x400;
        }
    }

    public static void Kraid_GetsBig_ReleaseCamera()  // 0xA7C0A1
    {
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_var_A = Low(Fn.Kraid_GetsBig_BreakCeilingPlatforms);
        *(ushort*)scrolls = 514;
        *(ushort*)&scrolls[2] = 257;
        E->kraid_min_y_pos_eject = 164;
    }

    public static void Kraid_SpawnPlmToClearCeiling()  // 0xA7C168
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x12, field_2 = 0xb7b7 });
    }

    public static void Kraid_ClearSomeSpikes()  // 0xA7C171
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x05, field_1 = 0x1b, field_2 = 0xb7bb });
    }

    private static readonly StartDmaCopy* unk_A7C21E = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xa716, bank = 0xa7 }, das = 0x0200 }], 1, at: 0xA7C21E);
    private static readonly StartDmaCopy* unk_A7C23E = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xb200, bank = 0x9a }, das = 0x0800 }], 1, at: 0xA7C23E);
    public static byte UnpauseHook_Kraid_IsDead()  // 0xA7C1FB
    {
        ScreenOff();
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 16 * (reg_BG12NBA & 0xF) + 63);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_A7C21E);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x40);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_A7C23E);
        WriteReg(MDMAEN, 2);
        Kraid_TransferTopHalfToVram();
        return 0;
    }

    public static byte UnpauseHook_Kraid_IsAlive()  // 0xA7C24E
    {
        ScreenOff();
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, reg_BG12NBA + 62);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_A7C26B);
        WriteReg(MDMAEN, 2);
        Kraid_TransferTopHalfToVram();
        return 0;
    }

    public static void Kraid_TransferTopHalfToVram()  // 0xA7C278
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, reg_BG2SC & 0xFC);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_A7C28D);
        WriteReg(MDMAEN, 2);
        ScreenOn();
    }

    public static byte Kraid_UnpauseHook_IsSinking()  // 0xA7C2A0
    {
        VramWriteEntry* v2 = null;
        switch (coroutine_state_2)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            default: goto end_1;
        }
        case_1_0:
        ;
        ScreenOff();
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, reg_BG12NBA + 62);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_A7C2BD);
        WriteReg(MDMAEN, 2);
        if (!((short)(Get_Kraid(0)->@base.y_pos - kKraidSinkEntry[0].field_0) >= 0))
            goto end_3;
        my_counter = 0;
        my_counter2 = vram_write_queue_tail;
        next_2:
        ;
        if (!(kKraidSinkEntry[my_counter].field_0 != 0xFFFF && (short)(Get_Kraid(0)->@base.y_pos - kKraidSinkEntry[my_counter].field_0) >= 0))
            goto end_2;
        v2 = gVramWriteEntry(my_counter2);
        v2->size = 64;
        v2->src.addr = 0x2FC0;
        v2->src.bank = 0x7E;
        v2->vram_dst = (ushort)(kKraidSinkEntry[my_counter].field_2 + ((reg_BG2SC & 0xFC) << 8));
        vram_write_queue_tail = (ushort)(my_counter2 + 7);
        case_1_1:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_2 = 1;
            return 1;
        }
        my_counter++;
        goto next_2;
        end_2:
        ;
        end_3:
        ;
        end_1:
        ;
        coroutine_state_2 = 0;
        return 0;
    }

    public static void PauseHook_Kraid()  // 0xA7C325
    {
        uint v1;
        ushort v0 = vram_read_queue_tail;
        v1 = vram_read_queue_tail;
        *(ushort*)((byte*)&vram_read_queue[0].vram_target + vram_read_queue_tail) = (ushort)(((reg_BG12NBA & 0xFC) << 8) + 15872);
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v1) = 129;
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v0 + 1) = 57;
        *(ushort*)((byte*)&vram_read_queue[0].src.addr + v0) = 20480;
        *(ushort*)(&vram_read_queue[0].src.bank + v0) = 126;
        *(ushort*)((byte*)&vram_read_queue[0].size + v0) = 1024;
        vram_read_queue_tail = (ushort)(v0 + 9);
    }

    public static void Kraid_Death_Init()  // 0xA7C360
    {
        Enemy_Kraid* E0 = Get_Kraid(0);
        if (E0->kraid_hurt_frame == 0)
        {
            ushort v0 = 192;
            do
            {
                target_palettes[v0 >> 1] = 0;
                v0 += 2;
            }
            while ((short)(v0 - 224) < 0);
            for (int i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 112] = kKraid_BgPalette7_KraidDeath[i >> 1];
            Enemy_Kraid* E1 = Get_Kraid(0x40);
            E1->@base.current_instruction = addr_kKraid_Ilist_8AF0;
            E1->@base.instruction_timer = 1;
            E0->kraid_var_A = Low(Fn.Kraid_Death_Fadeout);
            E0->kraid_var_B = addr_stru_A79764 + 8;
            E0->kraid_var_C = g_stru_A79764[0].timer;
            ushort v4 = cur_enemy_index;
            ushort v7 = cur_enemy_index;
            Enemy_Kraid* E6 = Get_Kraid(0x180);
            E6->@base.properties &= 0xbfff;
            cur_enemy_index = 384;
            EnemyDeathAnimation(v4, 0x180);
            Enemy_Kraid* E7 = Get_Kraid(0x1C0);
            E7->@base.properties &= 0xbfff;
            cur_enemy_index = 448;
            EnemyDeathAnimation(v4, 0x1C0);
            cur_enemy_index = 128;
            EnemyDeathAnimation(v4, 0x80);
            cur_enemy_index = 192;
            EnemyDeathAnimation(v4, 0xC0);
            cur_enemy_index = 256;
            EnemyDeathAnimation(v4, 0x100);
            cur_enemy_index = v7;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x05, field_1 = 0x1b, field_2 = 0xb7bf });
        }
    }

    public static void Kraid_Death_Fadeout()  // 0xA7C3F9
    {
        VramWriteEntry* v3;
        Kraid_ProcessKraidInstr();
        if ((AdvancePaletteFade_BgPalette6() & 1) != 0)
        {
            Enemy_Kraid* E = Get_Kraid(0);
            E->kraid_var_A = Low(Fn.Kraid_Death_UpdateBG2TilemapTopHalf);
            E->kraid_hurt_frame_timer = 1;
            E->kraid_hurt_frame = 1;
            Kraid_Palette_Handling();
            ushort v1 = 0;
            do
            {
                ram4000.xray_tilemaps[v1] = 0;
                ram4000.xray_tilemaps[v1 + 1] = 0;
                v1 += 2;
            }
            while ((short)(v1 * 2 - 512) < 0);
            ushort v2 = vram_write_queue_tail;
            v3 = gVramWriteEntry(vram_write_queue_tail);
            v3->size = 512;
            v3->src.addr = 0x4000;
            v3->src.bank = 126;
            v3->vram_dst = (ushort)(((reg_BG12NBA & 0xF) << 8) + 16128);
            vram_write_queue_tail = (ushort)(v2 + 7);
        }
    }

    public static void Kraid_Death_UpdateBG2TilemapTopHalf()  // 0xA7C4A4
    {
        Kraid_ProcessKraidInstr();
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_Death_UpdateBG2TilemapBottomHalf);
        Enemy_Kraid* E2 = Get_Kraid(0x80);
        E2->kraid_var_A = Low(Fn.Kraid_AlignEnemyToKraid);
        E2->kraid_var_F = 0x7FFF;
        Enemy_Kraid* E3 = Get_Kraid(0xC0);
        E3->kraid_var_A = Low(Fn.Kraid_AlignEnemyToKraid);
        E3->kraid_var_F = 0x7FFF;
        Enemy_Kraid* E4 = Get_Kraid(0x100);
        E4->kraid_var_A = Low(Fn.Kraid_AlignEnemyToKraid);
        E4->kraid_var_F = 0x7FFF;
        Kraid_UpdateBg2TilemapTopHalf();
    }

    public static void Kraid_Death_UpdateBG2TilemapBottomHalf()  // 0xA7C4C8
    {
        Kraid_ProcessKraidInstr();
        unpause_hook.bank = 167;
        unpause_hook.addr = Low(Fn.Kraid_UnpauseHook_IsSinking);
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_var_A = Low(Fn.Kraid_Death_SinkThroughFloor);
        kraid_unk9000 = 43;
        E->@base.properties |= 0x8000;
        earthquake_type = 1;
        earthquake_timer = 256;
        Enemy_Kraid* E1 = Get_Kraid(0x40);
        E1->@base.current_instruction = addr_kKraid_Ilist_8AA4;
        E1->@base.instruction_timer = 1;
        Enemy_Kraid* E5 = Get_Kraid(0x140);
        E5->@base.current_instruction = addr_kKraid_Ilist_86E7;
        E5->@base.instruction_timer = 1;
        E5->kraid_var_A = Low(Fn.nullsub_234);
        Kraid_UpdateBG2TilemapBottomHalf();
    }

    public static void Kraid_PlaySoundEveryHalfSecond()  // 0xA7C51D
    {
        if (--kraid_unk9000 == 0)
        {
            QueueSfx3_Max6(0x1E);
            kraid_unk9000 = 30;
        }
    }

    public static void Kraid_HandleSinking()  // 0xA7C59F
    {
        short v1;
        VramWriteEntry* v3;
        for (int i = 0; ; ++i)
        {
            v1 = (short)kKraidSinkEntry[i].field_0;
            if (v1 < 0)
                break;
            if (v1 == Get_Kraid(0)->@base.y_pos)
            {
                if ((kKraidSinkEntry[i].field_2 & 0x8000) == 0)
                {
                    ushort v2 = vram_write_queue_tail;
                    v3 = gVramWriteEntry(vram_write_queue_tail);
                    v3->size = 64;
                    v3->src.addr = 12224;
                    v3->src.bank = 126;
                    v3->vram_dst = (ushort)(kKraidSinkEntry[i].field_2 + ((reg_BG2SC & 0xFC) << 8));
                    vram_write_queue_tail = (ushort)(v2 + 7);
                }
                CallKraidSinkTableFunc((uint)(kKraidSinkEntry[i].field_4 | 0xA70000));
                return;
            }
        }
    }

    public static void Kraid_Death_SinkThroughFloor()  // 0xA7C537
    {
        Kraid_ProcessKraidInstr();
        Kraid_PlaySoundEveryHalfSecond();
        Kraid_HandleSinking();
        Enemy_Kraid* E0 = Get_Kraid(0);
        if (!Sign16(++E0->@base.y_pos - 608))
        {
            E0->@base.properties &= 0xfbff;
            enemy_bg2_tilemap_size = 2;
            ushort enemy_ptr = Get_Kraid(cur_enemy_index)->@base.enemy_ptr;
            get_EnemyDef_A2(enemy_ptr)->shot_ai = Low(Fn.nullsub_170_A7);
            Enemy_Kraid* E1 = Get_Kraid(0x40);
            ushort v3 = (ushort)(E1->@base.properties | kEnemyProps_Tangible | kEnemyProps_Deleted);
            E1->@base.properties = v3;
            ushort v4 = (ushort)(v3 & 0x51FF | 0x600);
            Get_Kraid(0x80)->@base.properties = v4;
            Get_Kraid(0xC0)->@base.properties = v4;
            Get_Kraid(0x100)->@base.properties = v4;
            Get_Kraid(0x140)->@base.properties = v4;
            Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_ClearBg2TilemapTopHalf);
            camera_distance_index = 0;
            Enemy_ItemDrop_Kraid(enemy_ptr);
            Kraid_DrawRoomBg();
        }
    }

    public static void Kraid_CrumbleLeftPlatform_Left()  // 0xA7C691
    {
        SpawnEprojWithGfx(0x70, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x07, field_1 = 0x12, field_2 = 0xb7a7 });
    }

    public static void Kraid_CrumbleRightPlatform_Middle()  // 0xA7C6A7
    {
        SpawnEprojWithGfx(0xF0, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x12, field_2 = 0xb7a7 });
    }

    public static void Kraid_CrumbleRightPlatform_Left()  // 0xA7C6BD
    {
        SpawnEprojWithGfx(0xE0, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0e, field_1 = 0x12, field_2 = 0xb7af });
    }

    public static void Kraid_CrumbleLeftPlatform_Right()  // 0xA7C6D3
    {
        SpawnEprojWithGfx(0x90, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x09, field_1 = 0x12, field_2 = 0xb7a7 });
    }

    public static void Kraid_CrumbleLeftPlatform_Middle()  // 0xA7C6E9
    {
        SpawnEprojWithGfx(0x80, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x08, field_1 = 0x12, field_2 = 0xb7af });
    }

    public static void Kraid_CrumbleRightPlatform_Right()  // 0xA7C6FF
    {
        SpawnEprojWithGfx(0x100, cur_enemy_index, addr_kEproj_RocksFallingKraidCeiling);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x10, field_1 = 0x12, field_2 = 0xb7af });
    }

    public static void CallKraidSinkTableFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Kraid_CrumbleLeftPlatform_Left: Kraid_CrumbleLeftPlatform_Left(); return;
            case Fn.nullsub_356: return;
            case Fn.Kraid_CrumbleRightPlatform_Middle: Kraid_CrumbleRightPlatform_Middle(); return;
            case Fn.Kraid_CrumbleRightPlatform_Left: Kraid_CrumbleRightPlatform_Left(); return;
            case Fn.Kraid_CrumbleLeftPlatform_Right: Kraid_CrumbleLeftPlatform_Right(); return;
            case Fn.Kraid_CrumbleLeftPlatform_Middle: Kraid_CrumbleLeftPlatform_Middle(); return;
            case Fn.Kraid_CrumbleRightPlatform_Right: Kraid_CrumbleRightPlatform_Right(); return;
            default: Unreachable(); break;
        }
    }

    public static void Kraid_FadeInBg_ClearBg2TilemapTopHalf()  // 0xA7C715
    {
        VramWriteEntry* v2;
        reg_BG2SC = 72;
        for (int i = 2046; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 824;
        ushort v1 = vram_write_queue_tail;
        v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 1024;
        v2->src.addr = 0x2000;
        *(ushort*)&v2->src.bank = 126;
        v2->vram_dst = 18432;
        vram_write_queue_tail = (ushort)(v1 + 7);
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_ClearBg2TilemapBottomHalf);
    }

    public static void Kraid_FadeInBg_ClearBg2TilemapBottomHalf()  // 0xA7C751
    {
        VramWriteEntry* v1;
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 1024;
        v1->src.addr = 0x2000;
        *(ushort*)&v1->src.bank = 126;
        v1->vram_dst = 18944;
        vram_write_queue_tail = (ushort)(v0 + 7);
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_LoadBg3Tiles1of4);
    }

    public static void Kraid_FadeInBg_LoadBg3Tiles1of4()  // 0xA7C777
    {
        VramWriteEntry* v1;
        unpause_hook.addr = Low(Fn.UnpauseHook_Kraid_IsDead);
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_LoadBg3Tiles2of4);
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 1024;
        v1->src.addr = 0xb200;
        *(ushort*)&v1->src.bank = 154;
        v1->vram_dst = 0x4000;
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_FadeInBg_LoadBg3Tiles2of4()  // 0xA7C7A3
    {
        VramWriteEntry* v1;
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_LoadBg3Tiles3of4);
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 1024;
        v1->src.addr = 0xb600;
        *(ushort*)&v1->src.bank = 154;
        v1->vram_dst = 16896;
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_FadeInBg_LoadBg3Tiles3of4()  // 0xA7C7C9
    {
        VramWriteEntry* v1;
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_LoadBg3Tiles4of4);
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 1024;
        v1->src.addr = 0xba00;
        *(ushort*)&v1->src.bank = 154;
        v1->vram_dst = 17408;
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_FadeInBg_LoadBg3Tiles4of4()  // 0xA7C7EF
    {
        VramWriteEntry* v1;
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_FadeInBp6);
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 1024;
        v1->src.addr = 0xbe00;
        *(ushort*)&v1->src.bank = 154;
        v1->vram_dst = 17920;
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_FadeInBg_FadeInBp6()  // 0xA7C815
    {
        short v0;
        if ((AdvancePaletteFade_BgPalette6() & 1) != 0)
        {
            QueueMusic_Delayed8(3);
            v0 = (short)*(ushort*)&boss_bits_for_area[area_index];
            if ((v0 & 1) != 0)
                Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_SetEnemyDead_KraidWasDead);
            else
            {
                *(ushort*)&boss_bits_for_area[area_index] = (ushort)(v0 | 1);
                Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_FadeInBg_SetEnemyDead_KraidWasAlive);
            }
        }
    }

    public static void Kraid_FadeInBg_SetEnemyDead_KraidWasAlive()  // 0xA7C843
    {
        if (Kraid_CheckIfDead() == 0 || layer1_x_pos != 0)
            Kraid_SetEnemyPropsToDead();
    }

    public static void Kraid_FadeInBg_SetEnemyDead_KraidWasDead()  // 0xA7C851
    {
        if (Kraid_CheckIfDead() == 0 || layer1_x_pos != 0)
            Kraid_SetEnemyPropsToDead();
        previous_layer1_x_block = 0xffff;
    }

    public static void Kraid_RestrictSamusXtoFirstScreen(ushort k)  // 0xA7C865
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        KraidEnemy_HandleFunctionTimer(k);
    }

    public static void Kraid_UpdateBg2TilemapTopHalf()  // 0xA7C874
    {
        VramWriteEntry* v1;
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 2048;
        v1->src.addr = 0x2000;
        v1->src.bank = 126;
        v1->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_UpdateBG2TilemapBottomHalf()  // 0xA7C8B6
    {
        VramWriteEntry* v1;
        ushort v0 = vram_write_queue_tail;
        v1 = gVramWriteEntry(vram_write_queue_tail);
        v1->size = 2048;
        v1->src.addr = 10240;
        v1->src.bank = 126;
        v1->vram_dst = (ushort)(((reg_BG2SC & 0xFC) << 8) + 2048);
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Kraid_RaiseKraidThroughFloor(ushort k)  // 0xA7C86B
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        Get_Kraid(0)->kraid_var_A = Low(Fn.Kraid_Raise_LoadTilemapBottomAndShake);
        Kraid_UpdateBg2TilemapTopHalf();
    }

    public static void Kraid_Raise_LoadTilemapBottomAndShake()  // 0xA7C89A
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        Enemy_Kraid* E = Get_Kraid(0);
        E->kraid_var_A = Low(Fn.Kraid_Raise_SpawnRandomEarthquakeProjs16);
        E->kraid_var_F = 120;
        earthquake_timer = 496;
        QueueMusic_Delayed8(5);
        Kraid_UpdateBG2TilemapBottomHalf();
    }

    public static void Kraid_Raise_SpawnRandomEarthquakeProjs16()  // 0xA7C8E0
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        Enemy_Kraid* E = Get_Kraid(0);
        ushort v1 = (ushort)(E->kraid_var_F - 1);
        E->kraid_var_F = v1;
        if (v1 != 0)
        {
            if ((v1 & 0xF) == 0)
                Kraid_SpawnRandomQuakeProjs();
        }
        else
        {
            E->kraid_var_A = Low(Fn.Kraid_Raise_SpawnRandomEarthquakeProjs8);
            E->kraid_var_F = 96;
        }
    }

    public static void Kraid_Raise_SpawnRandomEarthquakeProjs8()  // 0xA7C902
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        Enemy_Kraid* E = Get_Kraid(0);
        ushort v1 = (ushort)(E->kraid_var_F - 1);
        E->kraid_var_F = v1;
        if (v1 != 0)
        {
            if ((v1 & 7) == 0)
                Kraid_SpawnRandomQuakeProjs();
        }
        else
        {
            E->kraid_var_A = Low(Fn.Kraid_Raise_Handler);
            E->kraid_var_F = 288;
        }
    }

    public static void Kraid_Raise_Handler()  // 0xA7C924
    {
        Kraid_RestrictSamusXtoFirstScreen_2();
        if ((earthquake_timer & 5) == 0)
            Kraid_SpawnRandomQuakeProjs();
        Enemy_Kraid* E0 = Get_Kraid(0);
        E0->@base.x_pos += (ushort)((E0->@base.y_pos & 2) == 0 ? -1 : 1);
        AddToHiLo(&E0->@base.y_pos, &E0->@base.y_subpos, 0xffff8000u);
        if (Sign16(E0->@base.y_pos - 457))
        {
            E0->@base.x_pos = 176;
            Enemy_Kraid* E5 = Get_Kraid(0x140);
            E5->kraid_var_A = Low(Fn.KraidFoot_FirstPhase_Thinking);
            E5->kraid_var_F = 300;
            E5->kraid_next = Low(Fn.KraidsFoot_PrepareToLungeForward);
            E0->kraid_var_B = addr_stru_A796DA;
            Kraid_Mainloop_Thinking_Setup();
            Enemy_Kraid* E1 = Get_Kraid(0x40);
            E1->@base.current_instruction = addr_kKraid_Ilist_89F3;
            E1->@base.instruction_timer = 1;
        }
    }

    public static void Kraid_SpawnRandomQuakeProjs()  // 0xA7C995
    {
        ushort v0 = (ushort)(random_number & 0x3F);
        if ((random_number & 2) == 0)
            v0 = (ushort)~v0;
        ushort x = (ushort)(Get_Kraid(0)->@base.x_pos + v0);
        ushort y = (ushort)(448 - ((ushort)(random_number & 0x3F00) >> 8));
        CreateSpriteAtPos(x, y, 21, 0);
        ushort v1 = (ushort)((random_number & 0x10) != 0 ? addr_kEproj_RocksWhenKraidRisesRight : addr_kEproj_RocksWhenKraidRisesLeft);
        SpawnEprojWithGfx((ushort)(random_number & 0x3F0), cur_enemy_index, v1);
    }

    public static void Kraid_RestrictSamusXtoFirstScreen_2()  // 0xA7C9EE
    {
        if ((short)(samus_x_pos - 256) >= 0)
        {
            samus_x_pos = 256;
            samus_prev_x_pos = 256;
        }
    }

    public static void CallKraidFunc(uint ea)
    {
        ushort k = cur_enemy_index;
        switch (ea)
        {
            case Fn.Kraid_GetsBig_BreakCeilingPlatforms: Kraid_GetsBig_BreakCeilingPlatforms(); return;
            case Fn.Kraid_GetsBig_SetBG2TilemapPrioBits: Kraid_GetsBig_SetBG2TilemapPrioBits(); return;
            case Fn.Kraid_GetsBig_FinishUpdateBg2Tilemap: Kraid_GetsBig_FinishUpdateBg2Tilemap(); return;
            case Fn.Kraid_GetsBig_DrawRoomBg: Kraid_GetsBig_DrawRoomBg(); return;
            case Fn.Kraid_GetsBig_FadeInRoomBg: Kraid_GetsBig_FadeInRoomBg(); return;
            case Fn.Kraid_Mainloop_Thinking: Kraid_Mainloop_Thinking(); return;
            case Fn.Kraid_GetsBig_Thinking: Kraid_GetsBig_Thinking(); return;
            case Fn.Kraid_Shot_MouthIsOpen: Kraid_Shot_MouthIsOpen(); return;
            case Fn.Kraid_InitEyeGlowing: Kraid_InitEyeGlowing(); return;
            case Fn.Kraid_Shot_GlowHisEye: Kraid_Shot_GlowHisEye(); return;
            case Fn.Kraid_Shot_UnglowEye: Kraid_Shot_UnglowEye(); return;
            case Fn.KraidLint_ProduceLint: KraidLint_ProduceLint(k); return;
            case Fn.KraidLint_FireLint: KraidLint_FireLint(k); return;
            case Fn.KraidFingernail_WaitForLintXpos: KraidFingernail_WaitForLintXpos(k); return;
            case Fn.Kraid_AlignEnemyToKraid: Kraid_AlignEnemyToKraid(k); return;
            case Fn.KraidEnemy_HandleFunctionTimer: KraidEnemy_HandleFunctionTimer(k); return;
            case Fn.KraidEnemy_DecrementEnemyFunctionTimer: KraidEnemy_DecrementEnemyFunctionTimer(); return;
            case Fn.KraidFoot_FirstPhase_Thinking: KraidFoot_FirstPhase_Thinking(k); return;
            case Fn.KraidEnemy_ProcessInstrEnemyTimer: KraidEnemy_ProcessInstrEnemyTimer(k); return;
            case Fn.KraidsFoot_SecondPhase_Thinking: KraidsFoot_SecondPhase_Thinking(); return;
            case Fn.KraidsFoot_SecondPhase_WalkingBackwards: KraidsFoot_SecondPhase_WalkingBackwards(); return;
            case Fn.KraidsFoot_SecondPhaseSetup_WalkToStartPt: KraidsFoot_SecondPhaseSetup_WalkToStartPt(); return;
            case Fn.KraidsFoot_SecondPhase_Init: KraidsFoot_SecondPhase_Init(); return;
            case Fn.KraidsFoot_SecondPhase_WalkForward: KraidsFoot_SecondPhase_WalkForward(); return;
            case Fn.Kraid_Main_AttackWithMouthOpen: Kraid_Main_AttackWithMouthOpen(); return;
            case Fn.KraidsFingernail_Init: KraidsFingernail_Init(); return;
            case Fn.KraidsFingernail_Fire: KraidsFingernail_Fire(k); return;
            case Fn.KraidsFoot_PrepareToLungeForward: KraidsFoot_PrepareToLungeForward(); return;
            case Fn.KraidsFoot_FirstPhase_RetreatFromLunge: KraidsFoot_FirstPhase_RetreatFromLunge(); return;
            case Fn.Kraid_GetsBig_ReleaseCamera: Kraid_GetsBig_ReleaseCamera(); return;
            case Fn.Kraid_Death_Init: Kraid_Death_Init(); return;
            case Fn.Kraid_Death_Fadeout: Kraid_Death_Fadeout(); return;
            case Fn.Kraid_Death_UpdateBG2TilemapTopHalf: Kraid_Death_UpdateBG2TilemapTopHalf(); return;
            case Fn.Kraid_Death_UpdateBG2TilemapBottomHalf: Kraid_Death_UpdateBG2TilemapBottomHalf(); return;
            case Fn.Kraid_Death_SinkThroughFloor: Kraid_Death_SinkThroughFloor(); return;
            case Fn.Kraid_FadeInBg_ClearBg2TilemapTopHalf: Kraid_FadeInBg_ClearBg2TilemapTopHalf(); return;
            case Fn.Kraid_FadeInBg_ClearBg2TilemapBottomHalf: Kraid_FadeInBg_ClearBg2TilemapBottomHalf(); return;
            case Fn.Kraid_FadeInBg_LoadBg3Tiles1of4: Kraid_FadeInBg_LoadBg3Tiles1of4(); return;
            case Fn.Kraid_FadeInBg_LoadBg3Tiles2of4: Kraid_FadeInBg_LoadBg3Tiles2of4(); return;
            case Fn.Kraid_FadeInBg_LoadBg3Tiles3of4: Kraid_FadeInBg_LoadBg3Tiles3of4(); return;
            case Fn.Kraid_FadeInBg_LoadBg3Tiles4of4: Kraid_FadeInBg_LoadBg3Tiles4of4(); return;
            case Fn.Kraid_FadeInBg_FadeInBp6: Kraid_FadeInBg_FadeInBp6(); return;
            case Fn.Kraid_FadeInBg_SetEnemyDead_KraidWasAlive: Kraid_FadeInBg_SetEnemyDead_KraidWasAlive(); return;
            case Fn.Kraid_FadeInBg_SetEnemyDead_KraidWasDead: Kraid_FadeInBg_SetEnemyDead_KraidWasDead(); return;
            case Fn.Kraid_RestrictSamusXtoFirstScreen: Kraid_RestrictSamusXtoFirstScreen(k); return;
            case Fn.Kraid_RaiseKraidThroughFloor: Kraid_RaiseKraidThroughFloor(k); return;
            case Fn.Kraid_Raise_LoadTilemapBottomAndShake: Kraid_Raise_LoadTilemapBottomAndShake(); return;
            case Fn.Kraid_Raise_SpawnRandomEarthquakeProjs16: Kraid_Raise_SpawnRandomEarthquakeProjs16(); return;
            case Fn.Kraid_Raise_SpawnRandomEarthquakeProjs8: Kraid_Raise_SpawnRandomEarthquakeProjs8(); return;
            case Fn.Kraid_Raise_Handler: Kraid_Raise_Handler(); return;
            case Fn.KraidLint_ChargeLint: KraidLint_ChargeLint(k); return;
            case Fn.nullsub_234: return;
            case Fn.KraidsFoot_FirstPhase_LungeForward: KraidsFoot_FirstPhase_LungeForward(); return;
            case Fn.nullsub_347: return;
            default: Unreachable(); break;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_A7CE51 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x01, field_1 = 0x14, addr = 0xce96 }], 1);
    public static void Phantoon_Init()  // 0xA7CDF3
    {
        short j;
        ushort k;
        for (int i = 4094; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 824;
        for (j = 2046; j >= 0; j -= 2)
            *(ushort*)((byte*)Ptr(ref kraid_unk9000) + (ushort)j) = 0;
        for (k = 30; (k & 0x8000) == 0; k -= 2)
            target_palettes[(k >> 1) + 112] = 0;
        enemy_bg2_tilemap_size = 864;
        DisableMinimapAndMarkBossRoomAsExplored();
        Enemy_Phantoon* E = Get_Phantoon(cur_enemy_index);
        E->phant_var_E = Code(0xA7CE2B, 120);
        E->phant_var_A = 0;
        E->phant_var_B = 0;
        g_word_7E9032 = 0;
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_parameter_1 = 0;
        E1->phant_parameter_2 = 0;
        Enemy_Phantoon* E0 = Get_Phantoon(0);
        E0->@base.properties |= kEnemyProps_Tangible;
        SpawnHdmaObject(0xa7, unk_A7CE51);
        Phantoon2_Init();
    }

    public static void Phantoon2_Init()  // 0xA7CE55
    {
        EnemyData* v6 = gEnemyData(cur_enemy_index);
        v6->spritemap_pointer = addr_kSpritemap_Nothing_A7;
        v6->instruction_timer = 1;
        v6->timer = 0;
        EnemyData* v7 = gEnemyData(0);
        v6->palette_index = v7->palette_index;
        v6->vram_tiles_index = v7->vram_tiles_index;
        v6->current_instruction = g_off_A7CE8E[v6->parameter_2];
        v6->ai_preinstr = Low(Fn.Phantoon_Spawn8FireballsInCircleAtStart);
        v7[3].parameter_1 = 0;
        v7[3].ai_var_C = 0xffff;
    }

    public static void Phantoon_Main()  // 0xA7CEA6
    {
        Phantoon_Func_2(cur_enemy_index);
        Enemy_Phantoon* EK = Get_Phantoon(cur_enemy_index);
        CallEnemyPreInstr((uint)(EK->phant_var_F | 0xA70000));
        if (cur_enemy_index == 0)
        {
            Enemy_Phantoon* E0 = Get_Phantoon(0);
            Enemy_Phantoon* E1 = Get_Phantoon(0x40);
            Enemy_Phantoon* E2 = Get_Phantoon(0x80);
            Enemy_Phantoon* E3 = Get_Phantoon(0xC0);
            ushort x_pos = E0->@base.x_pos;
            E1->@base.x_pos = x_pos;
            E2->@base.x_pos = x_pos;
            E3->@base.x_pos = x_pos;
            ushort y_pos = E0->@base.y_pos;
            E1->@base.y_pos = y_pos;
            E2->@base.y_pos = y_pos;
            E3->@base.y_pos = y_pos;
            if (E1->phant_parameter_1 == 0)
            {
                reg_BG2HOFS = (ushort)(layer1_x_pos - E0->@base.x_pos + 40);
                reg_BG2VOFS = (ushort)(layer1_y_pos - E0->@base.y_pos + 40);
            }
        }
    }

    public static void Phantoon_Func_1()  // 0xA7CEED
    {
        QueueSfx2_Max6(g_word_A7CDED[g_word_7E9032]);
        ushort v0 = (ushort)(g_word_7E9032 + 1);
        if (!Sign16(g_word_7E9032 - 2))
            v0 = 0;
        g_word_7E9032 = v0;
    }

    public static void Phantoon_Func_2(ushort k)  // 0xA7CF0C
    {
        if (k == 0 && (joypad1_newkeys & 0x4000) != 0)
            *(ushort*)((byte*)&g_stru_A7902D[0].ypos + 1) = (ushort)(*(ushort*)((byte*)&g_stru_A7902D[0].ypos + 1) == 0 ? 1 : 0);
    }

    public static byte Phantoon_Func_3(int amt)  // 0xA7CF27
    {
        Enemy_Phantoon* E = Get_Phantoon(0xC0);
        ushort r18 = (ushort)amt;
        ushort r20 = (ushort)(amt >> 16);
        if (E->phant_var_E != 0)
        {
            ushort phant_var_D = E->phant_var_D;
            bool v4 = phant_var_D < r18;
            E->phant_var_D = (ushort)(phant_var_D - r18);
            if (v4)
            {
                E->phant_var_D = 0;
                return 1;
            }
        }
        else
        {
            ushort r22 = (ushort)((r20 & 0xFF00) >> 8);
            ushort v1 = (ushort)(r18 + E->phant_var_D);
            E->phant_var_D = v1;
            v1 = (ushort)((v1 & 0xFF00) >> 8);
            if (!Sign16(v1 - r22))
                E->phant_var_D = r20;
        }
        return 0;
    }

    public static void Phantoon_Func_4(ushort k)  // 0xA7CF5E
    {
        SpawnEprojWithGfx(0, k, addr_kEproj_DestroyableFireballs);
        QueueSfx3_Max6(Code(0xA7CF68, 0x1D));
    }

    public static void Phantoon_Func_5(ushort k)  // 0xA7CF70
    {
        for (int i = 7; i >= 0; --i)
            SpawnEprojWithGfx((ushort)(i | 0x600), k, addr_kEproj_DestroyableFireballs);
        QueueSfx3_Max6(0x28);
    }

    public static void Phantoon_Func_6(ushort k, ushort a)  // 0xA7CF8B
    {
        short v2;
        short v3;
        v2 = g_byte_A7CFC2[a];
        int n = 7;
        int r20 = 16;
        do
        {
            v3 = v2;
            SpawnEprojWithGfx((ushort)(r20 | v2++ | 0x400), k, addr_kEproj_DestroyableFireballs);
            if ((short)(v3 - 8) >= 0)
                v2 = 0;
            r20 += 16;
        }
        while (--n >= 0);
    }

    public static void Phantoon_Func_7(ushort k)  // 0xA7CFCA
    {
        Enemy_Phantoon* E = Get_Phantoon(k + 192);
        bool v3 = E->phant_var_B == 1;
        bool v4 = (--E->phant_var_B & 0x8000) != 0;
        if (v3 || v4)
            if ((E->phant_var_C & 0x8000) == 0)
            {
                v3 = E->phant_var_C == 1;
                bool v8 = (--E->phant_var_C & 0x8000) != 0;
                if (v3 || v8)
                {
                    E->phant_var_C = 0xffff;
                    E->phant_var_B = *((ushort*)RomPtr(0xA7, g_off_A7CCFD[E->phant_var_A]) + 1);
                }
                else
                    E->phant_var_B = *((ushort*)RomPtr(0xA7, (ushort)(2 * E->phant_var_C + g_off_A7CCFD[E->phant_var_A])) + 1);
                E->@base.instruction_timer = 1;
                E->@base.current_instruction = addr_kKraid_Ilist_CCEB;
            }
            else
            {
                ushort v5 = (ushort)(NextRandom() & 3);
                E->phant_var_A = v5;
                ushort v6 = g_off_A7CCFD[v5];
                ushort v7 = *(ushort*)RomPtr(0xA7, v6);
                E->phant_var_C = v7;
                E->phant_var_B = *((ushort*)RomPtr(0xA7, (ushort)(2 * v7 + v6)) + 1);
            }
    }

    public static void Phantoon_StartTrackingSamusAndInitEyeTimer()  // 0xA7D03F
    {
        Get_Phantoon(0x80)->phant_var_A = 0;
        Enemy_Phantoon* E = Get_Phantoon(0);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_CC4D;
        E->@base.properties &= 0xfbff;
        E->phant_var_E = g_word_A7CD41[NextRandom() & 7];
        E->phant_var_F = Low(Fn.Phantoon_EyeFollowsSamusUntilTimerRunsOut);
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->@base.instruction_timer = 1;
        E1->@base.current_instruction = addr_kKraid_Ilist_CC9D;
    }

    public static void Phantoon_PickPatternForRound2()  // 0xA7D076
    {
        short v4;
        Enemy_Phantoon* E = Get_Phantoon(0);
        E->phant_var_E = 60;
        ushort v1 = g_word_A7CD53[NextRandom() & 7];
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_var_A = v1;
        if ((nmi_frame_counter_word & 1) != 0)
        {
            if (E1->phant_var_C == 0)
            {
                v4 = (short)(E->phant_var_A - 1);
                E->phant_var_A = (ushort)v4;
                if (v4 < 0)
                    E->phant_var_A = 533;
            }
            E->phant_var_C = 0;
            E->phant_var_B = 0;
            E->phant_var_D = 0;
            E1->phant_var_C = 1;
        }
        else
        {
            if (E1->phant_var_C != 0)
            {
                ushort v3 = (ushort)(E->phant_var_A + 1);
                E->phant_var_A = v3;
                if (!Sign16(v3 - 534))
                    E->phant_var_A = 0;
            }
            E->phant_var_C = 1;
            E->phant_var_B = 0;
            E->phant_var_D = 0;
            E1->phant_var_C = 0;
        }
        if (E->phant_parameter_2 != 0)
        {
            E1->phant_var_F = 0;
            E->phant_var_F = Low(Fn.Phantoon_FadeOutBeforeFirstFireballRain);
        }
        else
            E->phant_var_F = Low(Fn.Phantoon_MovePhantoonInFigure8ThenOpenEye);
    }

    public static void Phantoon_AdjustSpeedAndMoveInFigure8()  // 0xA7D0F1
    {
        if (Get_Phantoon(0x40)->phant_var_C != 0)
        {
            Phantoon_AdjustSpeedRightSideClockwise();
            Phantoon_MoveInFigure8_RightSideClockwise(addr_kPhantoonMoveData, 533);
        }
        else
        {
            Phantoon_AdjustSpeedLeftSideClockwise();
            Phantoon_MoveInFigure8_LeftSideClockwise(addr_kPhantoonMoveData, 534);
        }
    }

    public static void Phantoon_AdjustSpeedLeftSideClockwise()  // 0xA7D114
    {
        Enemy_Phantoon* E = Get_Phantoon(0);
        ushort phant_var_D = E->phant_var_D;
        if (phant_var_D != 0)
        {
            if ((phant_var_D & 1) != 0)
            {
                AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)g_word_A7CD79 << 16 | g_word_A7CD77);
                if ((short)(E->phant_var_C - g_word_A7CD7D) >= 0)
                {
                    E->phant_var_C = g_word_A7CD7D;
                    E->phant_var_B = 0;
                    ++E->phant_var_D;
                }
            }
            else
            {
                AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)-(g_word_A7CD79 << 16 | g_word_A7CD77));
                if (E->phant_var_C == g_word_A7CD7F || (short)(E->phant_var_C - g_word_A7CD7F) < 0)
                {
                    E->phant_var_C = (ushort)(g_word_A7CD7F + 1);
                    E->phant_var_B = 0;
                    E->phant_var_D = 0;
                }
            }
        }
        else
        {
            AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)g_word_A7CD75 << 16 | g_word_A7CD73);
            if ((short)(E->phant_var_C - g_word_A7CD7B) >= 0)
            {
                E->phant_var_C = (ushort)(g_word_A7CD7B - 1);
                E->phant_var_B = 0;
                ++E->phant_var_D;
            }
        }
    }

    public static void Phantoon_AdjustSpeedRightSideClockwise()  // 0xA7D193
    {
        Enemy_Phantoon* E = Get_Phantoon(0);
        ushort phant_var_D = E->phant_var_D;
        if (phant_var_D != 0)
        {
            if ((phant_var_D & 1) != 0)
            {
                AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)-(g_word_A7CD87 << 16 | g_word_A7CD85));
                if (E->phant_var_C == g_word_A7CD8B || (short)(E->phant_var_C - g_word_A7CD8B) < 0)
                {
                    E->phant_var_C = (ushort)(g_word_A7CD8B + 1);
                    E->phant_var_B = 0;
                    ++E->phant_var_D;
                }
            }
            else
            {
                AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)g_word_A7CD87 << 16 | g_word_A7CD85);
                if ((short)(E->phant_var_C - g_word_A7CD8D) >= 0)
                {
                    E->phant_var_C = g_word_A7CD8D;
                    E->phant_var_B = 0;
                    E->phant_var_D = 0;
                }
            }
        }
        else
        {
            AddToHiLo(&E->phant_var_C, &E->phant_var_B, (uint)-(g_word_A7CD83 << 16 | g_word_A7CD81));
            if (E->phant_var_C == g_word_A7CD89 || (short)(E->phant_var_C - g_word_A7CD89) < 0)
            {
                E->phant_var_C = (ushort)(g_word_A7CD89 + 2);
                E->phant_var_B = 0;
                ++E->phant_var_D;
            }
        }
    }

    public static void Phantoon_MoveInFigure8_LeftSideClockwise(ushort j, ushort r20)  // 0xA7D215
    {
        Enemy_Phantoon* E = Get_Phantoon(0);
        for (int n = E->phant_var_C; n != 0; --n)
        {
            byte* v2 = RomPtr(0xA7, (ushort)(2 * E->phant_var_A + j));
            E->@base.x_pos += (ushort)(sbyte)v2[0];
            E->@base.y_pos += (ushort)(sbyte)v2[1];
            if (!Sign16(++E->phant_var_A - r20))
                E->phant_var_A = 0;
        }
    }

    public static void Phantoon_MoveInFigure8_RightSideClockwise(ushort j, ushort r20)  // 0xA7D271
    {
        Enemy_Phantoon* E = Get_Phantoon(0);
        for (int n = (ushort)-E->phant_var_C; n != 0; n--)
        {
            byte* v4 = RomPtr(0xA7, (ushort)(2 * E->phant_var_A + j));
            E->@base.x_pos -= (ushort)(sbyte)v4[0];
            E->@base.y_pos -= (ushort)(sbyte)v4[1];
            if (Sign16(--E->phant_var_A))
                E->phant_var_A = r20;
        }
    }

    public static void Phantoon_MoveInSwoopingPattern(ushort k)  // 0xA7D2D1
    {
        short phant_var_E;
        ushort v4;
        ushort v5;
        ushort v6;
        short v13;
        Enemy_Phantoon* E2 = Get_Phantoon(0x80);
        phant_var_E = (short)E2->phant_var_E;
        if (phant_var_E < 0)
        {
            v6 = (ushort)(phant_var_E - Code(0xA7D2D7, 2));
            E2->phant_var_E = v6;
            v4 = (ushort)(v6 & 0x7FFF);
            if (v4 == 0)
            {
                v4 = 0;
                E2->phant_var_E = 0;
            }
        }
        else
        {
            v4 = (ushort)(phant_var_E + 2);
            E2->phant_var_E = v4;
            if (!Sign16(v4 - 256))
            {
                v5 = (ushort)(v4 | 0x8000);
                E2->phant_var_E = v5;
                v4 = (ushort)(v5 & 0x7FFF);
            }
        }
        Enemy_Phantoon* E0 = Get_Phantoon(0);
        if ((short)(v4 - E0->@base.x_pos) < 0)
        {
            if (!Sign16(E2->phant_var_C + 2047))
                E2->phant_var_C -= 32;
        }
        else if (Sign16(E2->phant_var_C - 2048))
            E2->phant_var_C += 32;
        AddToHiLo(&E0->@base.x_pos, &E0->@base.x_subpos, (uint)((short)E2->phant_var_C << 8));
        if (Sign16(E0->@base.x_pos + 64))
            E0->@base.x_pos = 0xffc0;
        else if (!Sign16(E0->@base.x_pos - 448))
            E0->@base.x_pos = 448;
        if (Get_Phantoon(k)->phant_var_F == Low(Fn.Phantoon_CompleteSwoopAfterFatalShot))
            v13 = 112;
        else
            v13 = (short)(samus_y_pos - 48);
        if ((short)(v13 - E0->@base.y_pos) < 0)
        {
            if (!Sign16(E2->phant_var_D + 1535))
                E2->phant_var_D -= 64;
        }
        else if (Sign16(E2->phant_var_D - 1536))
            E2->phant_var_D += 64;
        AddToHiLo(&E0->@base.y_pos, &E0->@base.y_subpos, (uint)((short)E2->phant_var_D << 8));
        if (Sign16(E0->@base.y_pos - 64))
            E0->@base.y_pos = 64;
        else if (!Sign16(E0->@base.y_pos - 216))
            E0->@base.y_pos = 216;
    }

    public static void Phantoon_BeginSwoopingPattern(ushort k)  // 0xA7D3E1
    {
        Enemy_Phantoon* E2 = Get_Phantoon(0x80);
        E2->phant_var_C = 1024;
        E2->phant_var_D = 1024;
        E2->phant_var_E = 0;
        Enemy_Phantoon* E = Get_Phantoon(k);
        E->phant_var_F = Low(Fn.Phantoon_IsSwooping);
        E->phant_var_E = 360;
    }

    public static void Phantoon_ChangeEyeSpriteBasedOnSamusDist()  // 0xA7D3FA
    {
        ushort v0 = (ushort)(2 * DetermineDirectionOfSamusFromEnemy());
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = g_off_A7D40D[v0 >> 1];
    }

    public static void Phantoon_StartDeathSequence(ushort k)  // 0xA7D421
    {
        short v3;
        Enemy_Phantoon* E = Get_Phantoon(k);
        if (E->phant_var_F == Low(Fn.Phantoon_IsSwooping) || E->phant_var_F == Low(Fn.Phantoon_FadeoutWithSwoop))
            E->phant_var_F = Low(Fn.Phantoon_CompleteSwoopAfterFatalShot);
        else
            E->phant_var_F = Low(Fn.Phantoon_DyingPhantoonFadeInOut);
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_var_C = 0;
        E1->phant_var_F = 0;
        Phantoon_ChangeEyeSpriteBasedOnSamusDist();
        v3 = 510;
        ushort v4 = reg_BG2HOFS;
        do
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9100) + (ushort)v3) = v4;
            v3 -= 2;
        }
        while (v3 >= 0);
        phantom_related_layer_flag |= 0x4000;
        Get_Phantoon(0xC0)->phant_parameter_2 = 1;
    }

    public static void Phantoon_FadeOut(ushort a)  // 0xA7D464
    {
        if ((nmi_frame_counter_word & 1) == 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(0x40);
            if (E->phant_var_F == 0)
            {
                E->phant_var_D = a;
                if ((Phantoon_Func_8() & 1) != 0)
                    E->phant_var_F = 1;
            }
        }
    }

    public static void Phantoon_FadeIn(ushort a)  // 0xA7D486
    {
        if ((nmi_frame_counter_word & 1) == 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(0x40);
            if (E->phant_var_F == 0)
            {
                E->phant_var_D = a;
                if ((Phantoon_SetColorBasedOnHp() & 1) != 0)
                    E->phant_var_F = 1;
            }
        }
    }

    public static void Phantoon_Spawn8FireballsInCircleAtStart(ushort k)  // 0xA7D4A9
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            Enemy_Phantoon* E0 = Get_Phantoon(0);
            SpawnEprojWithGfx(E0->phant_var_A, k, addr_kEproj_StartingFireballs);
            QueueSfx3_Max6(Code(0xA7D4BA, 0x1D));
            EK->phant_var_E = Code(0xA7D4C1, 30);
            ushort v5 = (ushort)(E0->phant_var_A + 1);
            E0->phant_var_A = v5;
            if (!Sign16(v5 - 8))
            {
                E0->phant_var_A = 0;
                Get_Phantoon(k + 128)->phant_var_B = 0;
                EK->phant_var_F = Low(Fn.Phantoon_WaitBetweenSpawningAndSpinningFireballs);
                EK->phant_var_E = Code(0xA7D4DF, 30);
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x00, field_1 = 0x06, field_2 = 0xb781 });
            }
        }
    }

    public static void Phantoon_WaitBetweenSpawningAndSpinningFireballs(ushort k)  // 0xA7D4EE
    {
        Enemy_Phantoon* E = Get_Phantoon(k);
        bool v2 = E->phant_var_E == 1;
        bool v3 = (--E->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->phant_var_E = Code(0xA7D4F5, 240);
            E->phant_var_B = 1;
            E->phant_var_F = Low(Fn.Phantoon_SpawnFireballsBeforeFight);
        }
    }

    public static void Phantoon_SpawnFireballsBeforeFight(ushort k)  // 0xA7D508
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v3 = EK->phant_var_E == 1;
        bool v4 = (--EK->phant_var_E & 0x8000) != 0;
        if (v3 || v4)
        {
            EK->phant_var_B = 0;
            phantom_related_layer_flag |= 0x4000;
            EK->phant_var_F = Low(Fn.Phantoon_WavyFadeIn);
            Enemy_Phantoon* E3 = Get_Phantoon(0xC0);
            E3->phant_parameter_1 = 0x8001;
            EK->phant_var_E = 120;
            sub_88E487(Code(0xA7D532, 2), g_word_A7CDA3);
            E3->phant_var_D = g_word_A7CD9D;
            Get_Phantoon(0x40)->phant_var_F = 0;
            QueueMusic_Delayed8(5);
        }
    }

    public static void Phantoon_WavyFadeIn(ushort k)  // 0xA7D54A
    {
        Phantoon_FadeIn(0xC);
        if (Phantoon_Func_3((int)((uint)g_word_A7CD9D << 16 | g_word_A7CD9B)) != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_PickPatternForRound1);
            Get_Phantoon(0xC0)->phant_parameter_1 = 1;
            E->phant_var_E = 30;
        }
        else
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            bool v2 = E->phant_var_E == 1;
            bool v3 = (--E->phant_var_E & 0x8000) != 0;
            if (v2 || v3)
                Get_Phantoon(0xC0)->phant_var_E = 1;
        }
    }

    public static void Phantoon_PickPatternForRound1(ushort k)  // 0xA7D596
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            Enemy_Phantoon* E1 = Get_Phantoon(0x40);
            E1->phant_parameter_1 = 0;
            EK->phant_var_F = Low(Fn.Phantoon_MovePhantoonInFigure8ThenOpenEye);
            E1->phant_var_A = g_word_A7CD53[nmi_frame_counter_word >> 1 & 3];
            if ((NextRandom() & 1) != 0)
            {
                Enemy_Phantoon* E = Get_Phantoon(0);
                E->phant_var_C = 0;
                E->phant_var_B = 0;
                E->phant_var_D = 0;
                E1->phant_var_C = 1;
                E->phant_var_A = 533;
            }
            else
            {
                Enemy_Phantoon* E = Get_Phantoon(0);
                E->phant_var_C = 1;
                E->phant_var_B = 0;
                E->phant_var_D = 0;
                E1->phant_var_C = 0;
                E->phant_var_A = 0;
            }
        }
    }

    public static void Phantoon_MovePhantoonInFigure8ThenOpenEye(ushort k)  // 0xA7D5E7
    {
        Phantoon_AdjustSpeedAndMoveInFigure8();
        Phantoon_Func_7(k);
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        bool v2 = E->phant_var_A == 1;
        bool v3 = (--E->phant_var_A & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_Phantoon(k)->phant_var_F = Low(Fn.nullsub_237);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kKraid_Ilist_CC53;
            Get_Phantoon(0)->phant_parameter_2 = 0;
            Phantoon_Func_5(k);
        }
    }

    public static void Phantoon_EyeFollowsSamusUntilTimerRunsOut(ushort k)  // 0xA7D60D
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_Phantoon(k + 128)->phant_var_B = 0;
            Enemy_Phantoon* E2 = Get_Phantoon(0x80);
            if (E2->phant_var_A == 0)
            {
                EK->phant_var_F = Low(Fn.nullsub_237);
                Enemy_Phantoon* E0 = Get_Phantoon(0);
                E0->@base.instruction_timer = 1;
                Enemy_Phantoon* E1 = Get_Phantoon(0x40);
                E1->@base.instruction_timer = 1;
                E0->@base.current_instruction = addr_kKraid_Ilist_CC41;
                E1->@base.current_instruction = addr_kKraid_Ilist_CC81;
                E0->@base.properties |= kEnemyProps_Tangible;
                E0->phant_parameter_2 = 1;
                return;
            }
            E2->phant_var_A = 0;
            EK->phant_var_E = 60;
            EK->phant_var_F = Low(Fn.Phantoon_BecomesSolidAndBodyVuln);
        }
        Phantoon_ChangeEyeSpriteBasedOnSamusDist();
    }

    public static void Phantoon_BecomesSolidAndBodyVuln(ushort v0)  // 0xA7D65C
    {
        Phantoon_ChangeEyeSpriteBasedOnSamusDist();
        phantom_related_layer_flag &= 0xbfff;
        Phantoon_BeginSwoopingPattern(v0);
        Enemy_Phantoon* E = Get_Phantoon(0);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_CC47;
    }

    public static void Phantoon_IsSwooping(ushort k)  // 0xA7D678
    {
        Phantoon_ChangeEyeSpriteBasedOnSamusDist();
        Phantoon_MoveInSwoopingPattern(k);
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            EK->phant_var_F = Low(Fn.Phantoon_FadeoutWithSwoop);
            phantom_related_layer_flag |= 0x4000;
            Enemy_Phantoon* E0 = Get_Phantoon(0);
            E0->@base.instruction_timer = 1;
            Enemy_Phantoon* E1 = Get_Phantoon(0x40);
            E1->@base.instruction_timer = 1;
            E0->@base.current_instruction = addr_kKraid_Ilist_CC41;
            E1->@base.current_instruction = addr_kKraid_Ilist_CC91;
            E0->@base.properties |= kEnemyProps_Tangible;
            E1->phant_var_F = 0;
            Get_Phantoon(k + 128)->phant_var_B = 0;
        }
    }

    public static void Phantoon_FadeoutWithSwoop(ushort k)  // 0xA7D6B9
    {
        Phantoon_MoveInSwoopingPattern(k);
        Phantoon_FadeOut(0xC);
        if (Get_Phantoon(0x40)->phant_var_F != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_WaitAfterFadeOut);
            E->phant_var_E = Code(0xA7D6CD, 120);
        }
    }

    public static void Phantoon_WaitAfterFadeOut(ushort k)  // 0xA7D6D4
    {
        Enemy_Phantoon* E = Get_Phantoon(k);
        bool v2 = E->phant_var_E == 1;
        bool v3 = (--E->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
            E->phant_var_F = Low(Fn.Phantoon_MoveLeftOrRightAndPickEyeOpenPatt);
    }

    public static void Phantoon_MoveLeftOrRightAndPickEyeOpenPatt(ushort k)  // 0xA7D6E2
    {
        Enemy_Phantoon* E = Get_Phantoon(0);
        if ((NextRandom() & 1) != 0)
        {
            E->phant_var_A = 136;
            E->@base.x_pos = 208;
        }
        else
        {
            E->phant_var_A = 399;
            E->@base.x_pos = 48;
        }
        E->@base.y_pos = 96;
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_var_C = 0;
        E->phant_var_C = 1;
        E->phant_var_B = 0;
        E->phant_parameter_2 = 0;
        Phantoon_PickPatternForRound2();
        Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_FadeInBeforeFigure8);
        E1->phant_var_F = 0;
    }

    public static void Phantoon_FadeInBeforeFigure8(ushort k)  // 0xA7D72D
    {
        Phantoon_FadeIn(Code(0xA7D72D, 0xC));
        if (Get_Phantoon(0x40)->phant_var_F != 0)
            Get_Phantoon(0)->phant_var_F = Low(Fn.Phantoon_MovePhantoonInFigure8ThenOpenEye);
    }

    public static void Phantoon_BecomeSolidAfterRainingFireballs(ushort k)  // 0xA7D73F
    {
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_var_F = 0;
        phantom_related_layer_flag &= 0xbfff;
        Enemy_Phantoon* E = Get_Phantoon(0);
        E->@base.instruction_timer = 1;
        E1->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kKraid_Ilist_CC47;
        E1->@base.current_instruction = addr_kKraid_Ilist_CC9D;
        Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_FadeInDuringFireballRain);
    }

    public static void Phantoon_FadeInDuringFireballRain(ushort k)  // 0xA7D767
    {
        Phantoon_FadeIn(1);
        if (Get_Phantoon(0x40)->phant_var_F != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(0);
            E->@base.properties &= 0xfbff;
            Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_FollowSamusWithEyeDuringFireballRain);
            E->phant_var_E = 90;
        }
    }

    public static void Phantoon_FollowSamusWithEyeDuringFireballRain(ushort k)  // 0xA7D788
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_Phantoon(k + 128)->phant_var_B = 0;
            Enemy_Phantoon* E2 = Get_Phantoon(0x80);
            if (E2->phant_var_A != 0)
            {
                E2->phant_var_A = 0;
                Get_Phantoon(0)->phant_parameter_2 = 1;
                Phantoon_BeginSwoopingPattern(k);
            }
            else
            {
                EK->phant_var_F = Low(Fn.Phantoon_FadeOutDuringFireballRain);
                Enemy_Phantoon* E1 = Get_Phantoon(0x40);
                E1->phant_var_F = 0;
                Enemy_Phantoon* E0 = Get_Phantoon(0);
                E0->@base.instruction_timer = 1;
                E1->@base.instruction_timer = 1;
                E0->@base.current_instruction = addr_kKraid_Ilist_CC41;
                E1->@base.current_instruction = addr_kKraid_Ilist_CC91;
                E0->@base.properties |= kEnemyProps_Tangible;
                phantom_related_layer_flag |= 0x4000;
            }
        }
    }

    public static void Phantoon_FadeOutDuringFireballRain(ushort k)  // 0xA7D7D5
    {
        Phantoon_FadeOut(0xC);
        if (Get_Phantoon(0x40)->phant_var_F != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_SpawnRainingFireballs);
            E->phant_var_E = g_word_A7CD63[NextRandom() & 7];
        }
    }

    public static void Phantoon_SpawnRainingFireballs(ushort k)  // 0xA7D7F7
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            ushort a = (ushort)(NextRandom() & 7);
            int v4 = 8 * a >> 1;
            Enemy_Phantoon* E0 = Get_Phantoon(0);
            E0->phant_var_A = g_word_A7CDAD[v4];
            E0->@base.x_pos = g_word_A7CDAD[v4 + 1];
            E0->@base.y_pos = g_word_A7CDAD[v4 + 2];
            Get_Phantoon(0x40)->phant_var_C = 0;
            EK->phant_var_F = Low(Fn.Phantoon_BecomeSolidAfterRainingFireballs);
            Phantoon_Func_6(k, a);
        }
    }

    public static void Phantoon_FadeOutBeforeFirstFireballRain(ushort k)  // 0xA7D82A
    {
        Phantoon_FadeOut(0xC);
        Phantoon_AdjustSpeedAndMoveInFigure8();
        Phantoon_Func_7(k);
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        bool v2 = E->phant_var_A == 1;
        bool v3 = (--E->phant_var_A & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_Phantoon(0x80)->phant_var_A = 0;
            Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_BecomeSolidAfterRainingFireballs);
            if (Sign16(Get_Phantoon(0)->@base.x_pos - 128))
                Phantoon_Func_6(k, 0);
            else
                Phantoon_Func_6(k, 2);
        }
    }

    public static void Phantoon_FadeOutBeforeEnrage(ushort k)  // 0xA7D85C
    {
        Phantoon_FadeOut(Code(0xA7D85C, 0xC));
        if (Get_Phantoon(0x40)->phant_var_F != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_MoveEnragedPhantoonToTopCenter);
            E->phant_var_E = Code(0xA7D86D, 120);
        }
    }

    public static void Phantoon_MoveEnragedPhantoonToTopCenter(ushort k)  // 0xA7D874
    {
        Enemy_Phantoon* E = Get_Phantoon(k);
        bool v2 = E->phant_var_E == 1;
        bool v3 = (--E->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->phant_var_F = Low(Fn.Phantoon_FadeInEnragedPhantoon);
            Enemy_Phantoon* E_2 = Get_Phantoon(0);
            E_2->@base.x_pos = 128;
            E_2->@base.y_pos = 32;
            Get_Phantoon(0x40)->phant_var_F = 0;
        }
    }

    public static void Phantoon_FadeInEnragedPhantoon(ushort k)  // 0xA7D891
    {
        Phantoon_FadeIn(Code(0xA7D891, 0xC));
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if (E->phant_var_F != 0)
        {
            Get_Phantoon(0)->phant_var_F = Low(Fn.Phantoon_Enraged);
            Get_Phantoon(k)->phant_var_E = Code(0xA7D8A2, 4);
            E->phant_var_F = 0;
        }
    }

    public static void Phantoon_Enraged(ushort k)  // 0xA7D8AC
    {
        short v5;
        short v8;
        Enemy_Phantoon* E = Get_Phantoon(k);
        bool v2 = E->phant_var_E == 1;
        bool v3 = (--E->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            if ((Get_Phantoon(0x40)->phant_var_F & 1) != 0)
            {
                v5 = 15;
                do
                {
                    v8 = v5;
                    SpawnEprojWithGfx((ushort)(v5-- | 0x200), k, addr_kEproj_DestroyableFireballs);
                }
                while ((short)(v8 - 9) >= 0);
            }
            else
                for (int i = 6; i >= 0; --i)
                    SpawnEprojWithGfx((ushort)(i | 0x200), k, addr_kEproj_DestroyableFireballs);
            QueueSfx3_Max6(0x29);
            Enemy_Phantoon* E1 = Get_Phantoon(0x40);
            ushort v7 = (ushort)(E1->phant_var_F + 1);
            E1->phant_var_F = v7;
            if (Sign16(v7 - 8))
                Get_Phantoon(k)->phant_var_E = Code(0xA7D8F9, 128);
            else
            {
                E1->@base.instruction_timer = 1;
                E1->@base.current_instruction = addr_kKraid_Ilist_CC91;
                E1->phant_var_F = 0;
                Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_FadeoutAfterEnrage);
            }
        }
    }

    public static void Phantoon_FadeoutAfterEnrage(ushort k)  // 0xA7D916
    {
        Phantoon_FadeOut(Code(0xA7D916, 0xC));
        if (Get_Phantoon(0x40)->phant_var_F != 0)
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_WaitAfterFadeOut);
            E->phant_var_E = Code(0xA7D927, 120);
        }
    }

    public static void Phantoon_CompleteSwoopAfterFatalShot(ushort k)  // 0xA7D92E
    {
        Phantoon_ChangeEyeSpriteBasedOnSamusDist();
        Phantoon_MoveInSwoopingPattern(k);
        ushort x_pos = Get_Phantoon(0)->@base.x_pos;
        if (!Sign16(x_pos - 96))
            if (Sign16(x_pos - 160))
                Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_DyingPhantoonFadeInOut);
    }

    public static void Phantoon_DyingPhantoonFadeInOut(ushort k)  // 0xA7D948
    {
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        if ((E1->phant_var_C & 1) != 0)
        {
            Phantoon_FadeIn(Code(0xA7D951, 0xC));
            if (E1->phant_var_F == 0)
                return;
        }
        else
        {
            Phantoon_FadeOut(Code(0xA7D95E, 0xC));
            if (E1->phant_var_F == 0)
                return;
        }
        E1->phant_var_F = 0;
        ushort v2 = (ushort)(E1->phant_var_C + 1);
        E1->phant_var_C = v2;
        if (!Sign16(v2 - Code(0xA7D973, 10)))
        {
            Enemy_Phantoon* E = Get_Phantoon(k);
            E->phant_var_F = Low(Fn.Phantoon_DyingPhantoonExplosions);
            E->phant_var_E = Code(0xA7D97E, 15);
            Get_Phantoon(0x80)->phant_var_F = 0;
            Get_Phantoon(0)->phant_var_A = 0;
        }
    }

    public static void Phantoon_DyingPhantoonExplosions(ushort k)  // 0xA7D98B
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        bool v2 = EK->phant_var_E == 1;
        bool v3 = (--EK->phant_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            Enemy_Phantoon* E2 = Get_Phantoon(0x80);
            ushort v5 = (ushort)(4 * E2->phant_var_F);
            Enemy_Phantoon* E0 = Get_Phantoon(0);
            *eproj_spawn_pt = new Point16U { x = (ushort)((sbyte)g_byte_A7DA1D[v5] + E0->@base.x_pos), y = (ushort)((sbyte)g_byte_A7DA1D[v5 + 1] + E0->@base.y_pos) };
            ushort v11 = g_byte_A7DA1D[v5 + 2];
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v11);
            if (v11 == 29)
                QueueSfx2_Max6(0x24);
            else
                QueueSfx2_Max6(0x2B);
            EK->phant_var_E = g_byte_A7DA1D[v5 + 3];
            ushort v9 = (ushort)(E2->phant_var_F + 1);
            E2->phant_var_F = v9;
            if (!Sign16(v9 - 13))
            {
                E2->phant_var_F = 5;
                ushort v10 = (ushort)(E0->phant_var_A + 1);
                E0->phant_var_A = v10;
                if (!Sign16(v10 - 3))
                    EK->phant_var_F = Low(Fn.Phantoon_WavyDyingPhantoonAndCry);
            }
        }
    }

    public static void Phantoon_WavyDyingPhantoonAndCry(ushort k)  // 0xA7DA51
    {
        Enemy_Phantoon* Phantoon;
        sub_88E487(1, g_word_A7CDA3);
        Get_Phantoon(0xC0)->phant_var_D = 0;
        Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_DyingFadeOut);
        Phantoon = Get_Phantoon(0x40);
        Phantoon->phant_var_C = 2;
        ushort v2 = (ushort)(Get_Phantoon(0)->@base.properties & ~(kEnemyProps_DisableSamusColl | kEnemyProps_Tangible | kEnemyProps_Invisible) | kEnemyProps_Tangible | kEnemyProps_Invisible);
        Phantoon->@base.properties = v2;
        Get_Phantoon(0x80)->@base.properties = v2;
        Get_Phantoon(0xC0)->@base.properties = v2;
        QueueSfx2_Max6(0x7E);
    }

    public static void Phantoon_DyingFadeOut(ushort k)  // 0xA7DA86
    {
        Phantoon_Func_3((int)((uint)g_word_A7CDA1 << 16 | g_word_A7CD9F));
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if (E->phant_var_C == 0xFFFF)
        {
            Phantoon_FadeOut(0xC);
            if (E->phant_var_F != 0)
                Get_Phantoon(k)->phant_var_F = Low(Fn.Phantoon_AlmostDead);
        }
        else if ((nmi_frame_counter_word & 0xF) == 0)
            if ((byte)E->phant_var_C == 0xF2)
            {
                E->phant_var_C = 0xffff;
                E->phant_var_F = 0;
            }
            else
            {
                byte v2 = (byte)((byte)E->phant_var_C + 16);
                Lo(ref E->phant_var_C) = v2;
                reg_MOSAIC = v2;
            }
    }

    public static void Phantoon_AlmostDead(ushort k)  // 0xA7DAD7
    {
        reg_MOSAIC = 0;
        Enemy_Phantoon* E1 = Get_Phantoon(0x40);
        E1->phant_parameter_1 = 0;
        phantom_related_layer_flag &= 0xbfff;
        Get_Phantoon(0xC0)->phant_parameter_1 = 0xffff;
        Enemy_Phantoon* EK = Get_Phantoon(k);
        EK->phant_var_F = Low(Fn.Phantoon_Dead);
        EK->phant_var_E = 60;
        E1->phant_var_F = 0;
        Enemy_Phantoon* E0 = Get_Phantoon(0);
        E0->@base.x_pos = 384;
        E0->@base.y_pos = 128;
        for (int i = 1022; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 824;
        ushort v5 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 1024;
        v5 += 2;
        gVramWriteEntry(v5)->size = 0x2000;
        v5 += 2;
        Lo(ref gVramWriteEntry(v5++)->size) = 126;
        gVramWriteEntry(v5)->size = 18432;
        vram_write_queue_tail = (ushort)(v5 + 2);
    }

    public static void Phantoon_Dead(ushort k)  // 0xA7DB3D
    {
        Enemy_Phantoon* EK = Get_Phantoon(k);
        if (EK->phant_var_E != 0)
            --EK->phant_var_E;
        else if ((nmi_frame_counter_word & 3) == 0)
        {
            Enemy_Phantoon* E1 = Get_Phantoon(0x40);
            E1->phant_var_D = 12;
            if ((Phantoon_Func_9() & 1) != 0)
            {
                reg_TM |= 2;
                Enemy_ItemDrop_Phantoon(k);
                Enemy_Phantoon* E0 = Get_Phantoon(0);
                ushort v4 = (ushort)(E0->@base.properties | kEnemyProps_Deleted);
                E0->@base.properties = v4;
                E1->@base.properties = v4;
                Get_Phantoon(0x80)->@base.properties = v4;
                Get_Phantoon(0xC0)->@base.properties = v4;
                *(ushort*)&boss_bits_for_area[area_index] |= 1;
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x00, field_1 = 0x06, field_2 = 0xb78b });
                QueueMusic_Delayed8(3);
            }
        }
    }

    public static byte Phantoon_Func_8()  // 0xA7DB9A
    {
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if ((ushort)(E->phant_var_D + 1) >= E->phant_var_E)
        {
            for (int i = 0; i < 0x20; i += 2)
                palette_buffer[(i >> 1) + 112] = Phantoon_Func_10_CalculateNthTransitionColorFromXtoY(E->phant_var_E, palette_buffer[(i >> 1) + 112], g_word_A7CA41[i >> 1]);
            ++E->phant_var_E;
            return 0;
        }
        else
        {
            E->phant_var_E = 0;
            return 1;
        }
    }

    public static byte Phantoon_SetColorBasedOnHp()  // 0xA7DBD5
    {
        PairU16 Entry;
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if ((ushort)(E->phant_var_D + 1) >= E->phant_var_E)
        {
            ushort v2 = 0;
            ushort v7;
            do
            {
                v7 = v2;
                Entry = Phantoon_SetColorBasedOnHp_FindEntry(v2);
                ushort j = Entry.j;
                ushort v5 = palette_buffer[(Entry.k >> 1) + 112];
                palette_buffer[(v7 >> 1) + 112] = Phantoon_Func_10_CalculateNthTransitionColorFromXtoY(E->phant_var_E, v5, j);
                v2 = (ushort)(v7 + 2);
            }
            while ((ushort)(v7 + 2) < 0x20);
            ++E->phant_var_E;
            return 0;
        }
        else
        {
            E->phant_var_E = 0;
            return 1;
        }
    }

    public static PairU16 Phantoon_SetColorBasedOnHp_FindEntry(ushort k)  // 0xA7DC0F
    {
        ushort r24 = k;
        ushort r18 = 312;
        ushort r20 = 312;
        ushort r22 = 0;
        do
        {
            if ((short)(r20 - Get_Phantoon(cur_enemy_index)->@base.health) >= 0)
                break;
            r20 += r18;
            ++r22;
        }
        while (Sign16(r22 - 7));
        ushort* v1 = (ushort*)RomPtr(0xA7, (ushort)(r24 + g_off_A7DC4A[r22]));
        return MakePairU16(r24, *v1);
    }

    public static byte Phantoon_Func_9()  // 0xA7DC5A
    {
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if ((ushort)(E->phant_var_D + 1) >= E->phant_var_E)
        {
            for (int i = 0; i < 0xE0; i += 2)
                palette_buffer[i >> 1] = Phantoon_Func_10_CalculateNthTransitionColorFromXtoY(E->phant_var_E, palette_buffer[i >> 1], g_word_A7CA61[i >> 1]);
            ++E->phant_var_E;
            return 0;
        }
        else
        {
            E->phant_var_E = 0;
            return 1;
        }
    }

    public static ushort Phantoon_Func_10_CalculateNthTransitionColorFromXtoY(ushort a, ushort k, ushort j)  // 0xA7DC95
    {
        return (ushort)(Phantoon_CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k & 0x1F), (ushort)(j & 0x1F)) + (Phantoon_CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k >> 5 & 0x1F), (ushort)(j >> 5 & 0x1F)) << 5) + (Phantoon_CalculateNthTransitionColorComponentFromXtoY(a, (ushort)(k >> 10 & 0x1F), (ushort)(j >> 10 & 0x1F)) << 10));
    }

    public static ushort Phantoon_CalculateNthTransitionColorComponentFromXtoY(ushort a, ushort k, ushort j)  // 0xA7DCF1
    {
        if (a == 0)
            return k;
        ushort v4 = (ushort)(a - 1);
        Enemy_Phantoon* E = Get_Phantoon(0x40);
        if (v4 == E->phant_var_D)
            return j;
        ushort r20 = (ushort)(v4 + 1);
        ushort r18 = (ushort)(j - k);
        byte v6 = (byte)abs16(r18);
        ushort RegWord = SnesDivide((ushort)(v6 << 8), (byte)((byte)E->phant_var_D - r20 + 1));
        r18 = (ushort)(Sign16(r18) ? -RegWord : RegWord);
        return (ushort)((ushort)(r18 + swap16(k)) >> 8);
    }

    public static void Phantoon_Hurt()  // 0xA7DD3F
    {
        PairU16 Entry = default;
        Enemy_Phantoon* E0 = null;
        ushort v1 = 0;
        Enemy_Phantoon* E3 = null;
        int i = 0;
        E0 = Get_Phantoon(0);
        if (!(E0->@base.flash_timer == 8))
            goto end_1;
        LABEL_4:
        ;
        v1 = 30;
        do
        {
            Entry = Phantoon_SetColorBasedOnHp_FindEntry(v1);
            palette_buffer[(Entry.k >> 1) + 112] = Entry.j;
            v1 = (ushort)(Entry.k - 2);
        }
        while ((short)(Entry.k - 2) >= 0);
        E3 = Get_Phantoon(0x80);
        E3->phant_parameter_2 = (byte)E3->phant_parameter_2;
        return;
        end_1:
        ;
        if ((E0->@base.frame_counter & 2) == 0)
        {
            if ((byte)(Get_Phantoon(0x80)->phant_parameter_2 >> 8) == 0)
                return;
            goto LABEL_4;
        }
        if ((byte)(Get_Phantoon(0x80)->phant_parameter_2 >> 8) == 0)
        {
            for (i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 112] = Code(0xA7DD7F, 0x7FFF);
            E3 = Get_Phantoon(0x80);
            E3->phant_parameter_2 |= 0x100;
        }
    }

    public static void Phantoon_Touch()  // 0xA7DD95
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void Phantoon_Shot()  // 0xA7DD9B
    {
        Enemy_Phantoon* E0 = null;
        ushort v1 = 0;
        Enemy_Phantoon* EK = null;
        ushort health = 0;
        ushort phanto_var_F = 0;
        Enemy_Phantoon* E2_2 = null;
        ushort v7 = 0;
        Enemy_Phantoon* E2 = null;
        ushort v9 = 0;
        Enemy_Phantoon* E1 = null;
        ushort v10 = 0;
        Enemy_Phantoon* E2x = null;
        E0 = Get_Phantoon(0);
        if (!Sign16(E0->phant_var_F + 0x26B8))
            return;
        v1 = cur_enemy_index;
        EK = Get_Phantoon(cur_enemy_index);
        health = EK->@base.health;
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        if (EK->@base.health == 0)
        {
            QueueSfx2_Max6(0x73);
            Get_Phantoon(0x80)->phant_parameter_2 = 1;
            E0->@base.properties |= kEnemyProps_Tangible;
            Phantoon_StartDeathSequence(v1);
            return;
        }
        if ((EK->@base.ai_handler_bits & 2) != 0)
        {
            QueueSfx2_Max6(Code(0xA7DDDC, 0x73));
            phanto_var_F = EK->phant_var_F;
            if (!(phanto_var_F != Low(Fn.Phantoon_EyeFollowsSamusUntilTimerRunsOut) && phanto_var_F != Low(Fn.Phantoon_FollowSamusWithEyeDuringFireballRain)))
                goto end_4;
            if (!(phanto_var_F != Low(Fn.Phantoon_IsSwooping)))
                goto end_1;
        LABEL_20:
            Get_Phantoon(0x80)->phant_parameter_2 = 2;
            return;
        end_1:
            ;
            health -= EK->@base.health;
            if (Sign16(health - 300) || (projectile_type[collision_detection_index] & 0xF00) != 512)
            {
                E2_2 = Get_Phantoon(v1 + 0x80);
                v7 = (ushort)(health + E2_2->phant_var_B);
                E2_2->phant_var_B = v7;
                if (!Sign16(v7 - 300))
                    EK->phant_var_E = 1;
                goto LABEL_20;
            }
            goto LABEL_23;
        end_4:
            ;
            health -= EK->@base.health;
            if (!(!Sign16(health - 300) && (projectile_type[collision_detection_index] & 0xF00) == 512))
                goto end_2;
        LABEL_23:
            EK->phant_var_F = Low(Fn.Phantoon_FadeOutBeforeEnrage);
            goto LABEL_22;
        end_2:
            ;
            E2 = Get_Phantoon(v1 + 0x80);
            v9 = (ushort)(health + E2->phant_var_B);
            E2->phant_var_B = v9;
            if (!!Sign16(v9 - 300))
                goto end_3;
            EK->phant_var_F = Low(Fn.Phantoon_FadeoutWithSwoop);
        LABEL_22:
            EK->phant_var_E = 0;
            Get_Phantoon(0x80)->phant_var_A = 0;
            Get_Phantoon(v1 + 0x80)->phant_var_B = 0;
            phantom_related_layer_flag |= 0x4000;
            E0->@base.instruction_timer = 1;
            E1 = Get_Phantoon(0x40);
            E1->@base.instruction_timer = 1;
            E0->@base.current_instruction = addr_kKraid_Ilist_CC41;
            E1->@base.current_instruction = addr_kKraid_Ilist_CC91;
            E0->@base.properties |= kEnemyProps_Tangible;
            E1->phant_var_F = 0;
            goto LABEL_20;
        end_3:
            ;
            v10 = (ushort)(NextRandom() & 7);
            Get_Phantoon(0x40)->phant_var_B = g_byte_A7CDA5[v10];
            Get_Phantoon(0xC0)->phant_parameter_2 = v10;
            E2x = Get_Phantoon(0x80);
            E2x->phant_parameter_2 = 1;
            if (E2x->phant_var_A == 0)
            {
                E2x->phant_var_A = 1;
                if (!Sign16(EK->phant_var_E - 16))
                    EK->phant_var_E = 16;
            }
        }
    }

    public static void Etecoon_Init()  // 0xA7E912
    {
        Enemy_Etecoon* E = Get_Etecoon(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A7;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kEtecoon_Ilist_E8CE;
        E->etecoon_var_F = Low(Fn.Etecoon_Func_4);
        E->etecoon_var_E = 0xffff;
    }

    public static void Etecoon_Main()  // 0xA7E940
    {
        Enemy_Etecoon* E = Get_Etecoon(cur_enemy_index);
        if ((byte)(E->etecoon_parameter_2 >> 8) != 0)
            E->etecoon_parameter_2 -= 256;
        else
            CallEnemyPreInstr((uint)(E->etecoon_var_F | 0xA70000));
    }

    public static void Etecoon_Func_1(ushort k)  // 0xA7E958
    {
        if (earthquake_timer != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            E->etecoon_parameter_2 = (ushort)((byte)E->etecoon_parameter_2 | 0x8000);
            E->@base.instruction_timer += 128;
        }
    }

    public static byte Etecoon_Func_2(ushort k)  // 0xA7E974
    {
        Enemy_Etecoon* E = Get_Etecoon(k);
        return Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->etecoon_var_C << 16 | E->etecoon_var_D));
    }

    public static byte Etecoon_Func_3(ushort k)  // 0xA7E983
    {
        Enemy_Etecoon* E = Get_Etecoon(k);
        int amt = (int)((uint)E->etecoon_var_A << 16 | E->etecoon_var_B);
        if (Sign16(E->etecoon_var_A - 5))
            AddToHiLo(&E->etecoon_var_A, &E->etecoon_var_B, (uint)samus_y_accel << 16 | samus_y_subaccel);
        return Enemy_MoveDown(k, amt);
    }

    public static void Etecoon_Func_4(ushort k)  // 0xA7E9AF
    {
        if (door_transition_flag_enemies == 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            if ((E->etecoon_var_E & 0x8000) == 0)
            {
                bool v2 = E->etecoon_var_E == 1;
                bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
                if (v2 || v3)
                {
                    E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
                    E->etecoon_var_F = Low(Fn.Etecoon_Func_5);
                    E->etecoon_var_E = 11;
                }
            }
            else if (IsSamusWithinEnemy_Y(k, 0x80) != 0)
            {
                if ((E->etecoon_parameter_2 & 3) == 0)
                    QueueSfx2_Max15(0x35);
                E->@base.instruction_timer = 1;
                E->@base.current_instruction = addr_kEtecoon_Ilist_E8D6;
                E->etecoon_var_E = 256;
            }
        }
    }

    public static void Etecoon_Func_5(ushort k)  // 0xA7EA00
    {
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
            E->@base.current_instruction += 2;
            E->@base.instruction_timer = 1;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_6);
            if (!Sign16(samus_x_pos - 256))
                QueueSfx2_Max6(0x33);
        }
    }

    public static void Etecoon_Func_6(ushort k)  // 0xA7EA37
    {
        if ((Etecoon_Func_3(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            if ((E->etecoon_var_A & 0x8000) == 0)
            {
                if (IsSamusWithinEnemy_Y(k, 0x40) != 0 && IsSamusWithinEnemy_X(k, g_word_A7E910) != 0)
                {
                    ushort v2 = DetermineDirectionOfSamusFromEnemy();
                    if (Sign16(v2 - 5))
                    {
                        E->@base.current_instruction = addr_kEtecoon_Ilist_E81E;
                        E->etecoon_parameter_1 = 0;
                    }
                    else
                    {
                        E->@base.current_instruction = addr_kEtecoon_Ilist_E876;
                        E->etecoon_parameter_1 = 1;
                    }
                    E->etecoon_var_E = 32;
                    E->@base.instruction_timer = 1;
                    E->etecoon_var_F = Low(Fn.Etecoon_Func_7);
                }
                else
                {
                    E->etecoon_var_E = 11;
                    E->etecoon_var_F = Low(Fn.Etecoon_Func_5);
                    E->@base.instruction_timer = 1;
                    E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
                }
            }
            else
            {
                E->etecoon_var_A = 0;
                E->etecoon_var_B = 0;
                E->@base.instruction_timer = 3;
                E->@base.current_instruction = addr_stru_A7E862;
            }
        }
    }

    public static void Etecoon_Func_7(ushort k)  // 0xA7EAB5
    {
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->@base.current_instruction += 2;
            E->@base.instruction_timer = 1;
            if (E->etecoon_parameter_1 != 0)
            {
                E->etecoon_var_C = g_word_A7E908;
                E->etecoon_var_D = g_word_A7E90A;
                E->etecoon_var_F = Low(Fn.Etecoon_Func_9);
            }
            else
            {
                E->etecoon_var_C = g_word_A7E90C;
                E->etecoon_var_D = g_word_A7E90E;
                E->etecoon_var_F = Low(Fn.Etecoon_Func_8);
            }
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
        }
    }

    public static void Etecoon_Func_8(ushort k)  // 0xA7EB02
    {
        if ((Etecoon_Func_2(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            E->etecoon_var_C = g_word_A7E908;
            E->etecoon_var_D = g_word_A7E90A;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_9);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E880;
            E->etecoon_parameter_1 = 1;
        }
    }

    public static void Etecoon_Func_9(ushort k)  // 0xA7EB2C
    {
        if (EnemyFunc_BBBF(k, 0x200000) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E898;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_10);
        }
        else
            Etecoon_Func_2(k);
    }

    public static void Etecoon_Func_10(ushort k)  // 0xA7EB50
    {
        Etecoon_Func_1(k);
        if ((Etecoon_Func_2(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            if (E->etecoon_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kEtecoon_Ilist_E870;
                E->etecoon_parameter_1 = 0;
            }
            else
            {
                E->@base.current_instruction = addr_kEtecoon_Ilist_E8C8;
                E->etecoon_parameter_1 = 1;
            }
            E->@base.instruction_timer = 1;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_11);
            E->etecoon_var_E = 8;
            if (!Sign16(samus_x_pos - 256))
                QueueSfx2_Max6(0x32);
        }
        else if ((Etecoon_Func_3(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            if (E->etecoon_parameter_1 != 0)
                E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
            else
                E->@base.current_instruction = addr_kEtecoon_Ilist_E8AC;
            E->@base.instruction_timer = 1;
            E->etecoon_var_E = 11;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_12);
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
        }
    }

    public static void Etecoon_Func_11(ushort k)  // 0xA7EBCD
    {
        Etecoon_Func_1(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            if (E->etecoon_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kEtecoon_Ilist_E894;
                E->etecoon_var_C = g_word_A7E908;
                E->etecoon_var_D = g_word_A7E90A;
            }
            else
            {
                E->@base.current_instruction = addr_kEtecoon_Ilist_E83C;
                E->etecoon_var_C = g_word_A7E90C;
                E->etecoon_var_D = g_word_A7E90E;
            }
            E->@base.instruction_timer = 1;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_10);
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
        }
    }

    public static void Etecoon_Func_12(ushort k)  // 0xA7EC1B
    {
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
            funcs_A2A79[Within((byte)E->etecoon_parameter_2, funcs_A2A79.Length)](k);
            Get_Etecoon(k)->@base.instruction_timer = 1;
        }
    }

    public static void Etecoon_Func_13(ushort j)  // 0xA7EC47
    {
        Enemy_Etecoon* E = Get_Etecoon(j);
        E->etecoon_var_F = Low(Fn.Etecoon_Func_16);
        E->@base.current_instruction = addr_stru_A7E828;
        E->etecoon_var_C = g_word_A7E90C;
        E->etecoon_var_D = g_word_A7E90E;
    }

    public static void Etecoon_Func_14(ushort j)  // 0xA7EC61
    {
        Enemy_Etecoon* E = Get_Etecoon(j);
        E->etecoon_var_F = Low(Fn.Etecoon_Func_17);
        E->@base.current_instruction = addr_stru_A7E880;
        E->etecoon_var_C = g_word_A7E908;
        E->etecoon_var_D = g_word_A7E90A;
    }

    public static void Etecoon_Func_15(ushort j)  // 0xA7EC7B
    {
        Enemy_Etecoon* E = Get_Etecoon(j);
        E->etecoon_var_F = Low(Fn.Etecoon_Func_22);
        E->@base.current_instruction += 2;
        E->etecoon_var_C = g_word_A7E908;
        E->etecoon_var_D = g_word_A7E90A;
    }

    public static void Etecoon_Func_16(ushort k)  // 0xA7EC97
    {
        Etecoon_Func_2(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (Sign16(E->@base.x_pos - 537))
        {
            E->etecoon_var_E = 11;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_23);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
        }
    }

    public static void Etecoon_Func_17(ushort k)  // 0xA7ECBB
    {
        Etecoon_Func_2(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (!Sign16(E->@base.x_pos - 600))
        {
            E->etecoon_var_E = 11;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_23);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
        }
    }

    public static void Etecoon_Func_18(ushort k)  // 0xA7ECDF
    {
        Etecoon_Func_2(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (!Sign16(E->@base.x_pos - 600))
        {
            E->etecoon_var_F = Low(Fn.Etecoon_Func_19);
            E->etecoon_var_A = g_word_A7E904;
            E->etecoon_var_B = g_word_A7E906;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E898;
        }
    }

    public static void Etecoon_Func_19(ushort k)  // 0xA7ED09
    {
        Etecoon_Func_2(k);
        Etecoon_Func_3(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (!Sign16(E->@base.x_pos - 680))
        {
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E880;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_20);
        }
    }

    public static void Etecoon_Func_20(ushort k)  // 0xA7ED2A
    {
        Etecoon_Func_2(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (!Sign16(E->@base.x_pos - 840))
        {
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E898;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_21);
            E->etecoon_var_A = 0xffff;
            E->etecoon_var_B = g_word_A7E906;
        }
    }

    public static void Etecoon_Func_21(ushort k)  // 0xA7ED54
    {
        Etecoon_Func_2(k);
        if ((Etecoon_Func_3(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            E->etecoon_var_E = 11;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_23);
        }
    }

    public static void Etecoon_Func_22(ushort k)  // 0xA7ED75
    {
        Etecoon_Func_1(k);
        if ((Etecoon_Func_3(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            if ((E->etecoon_var_A & 0x8000) == 0)
            {
                E->etecoon_var_E = 11;
                E->@base.instruction_timer = 1;
                E->@base.current_instruction = addr_kEtecoon_Ilist_E854;
                if ((E->etecoon_parameter_2 & 2) != 0 && Sign16(E->@base.x_pos - 832))
                    E->etecoon_var_F = Low(Fn.Etecoon_Func_24);
                else
                    E->etecoon_var_F = Low(Fn.Etecoon_Func_23);
            }
            else
            {
                E->etecoon_var_A = 0;
                E->etecoon_var_B = 0;
                E->@base.instruction_timer = 3;
                E->@base.current_instruction = addr_stru_A7E862;
            }
        }
    }

    public static void Etecoon_Func_23(ushort k)  // 0xA7EDC7
    {
        Etecoon_Func_1(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            ushort v4 = (ushort)(E->etecoon_parameter_1 + 256);
            E->etecoon_parameter_1 = v4;
            if (Sign16((v4 & 0xFF00) - 1024) || After(E->etecoon_parameter_1 = (byte)E->etecoon_parameter_1, (E->etecoon_parameter_2 & 2) != 0))
            {
                E->etecoon_var_F = Low(Fn.Etecoon_Func_22);
                E->@base.current_instruction += 2;
            }
            else
            {
                E->etecoon_var_F = Low(Fn.Etecoon_Func_25);
                E->@base.current_instruction = addr_stru_A7E880;
                E->etecoon_var_C = g_word_A7E908;
                E->etecoon_var_D = g_word_A7E90A;
            }
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
            E->@base.instruction_timer = 1;
            if (!Sign16(samus_x_pos - 256))
                QueueSfx2_Max6(0x33);
        }
    }

    public static void Etecoon_Func_24(ushort k)  // 0xA7EE3E
    {
        Etecoon_Func_1(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        bool v2 = E->etecoon_var_E == 1;
        bool v3 = (--E->etecoon_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            if (IsSamusWithinEnemy_Y(k, 0x40) != 0 && IsSamusWithinEnemy_X(k, 0x30) != 0)
            {
                E->@base.current_instruction = addr_stru_A7E880;
                E->etecoon_var_F = Low(Fn.Etecoon_Func_18);
            }
            else
            {
                E->etecoon_var_A = g_word_A7E900;
                E->etecoon_var_B = g_word_A7E902;
                E->@base.current_instruction += 2;
                E->etecoon_var_F = Low(Fn.Etecoon_Func_22);
                if (!Sign16(samus_x_pos - 256))
                    QueueSfx2_Max6(0x33);
            }
            E->@base.instruction_timer = 1;
        }
    }

    public static void Etecoon_Func_25(ushort k)  // 0xA7EE9A
    {
        Etecoon_Func_2(k);
        Enemy_Etecoon* E = Get_Etecoon(k);
        if (!Sign16(E->@base.x_pos - 600))
        {
            E->etecoon_var_F = Low(Fn.Etecoon_Func_26);
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E898;
        }
    }

    public static void Etecoon_Func_26(ushort k)  // 0xA7EEB8
    {
        Etecoon_Func_2(k);
        if ((Etecoon_Func_3(k) & 1) != 0)
        {
            Enemy_Etecoon* E = Get_Etecoon(k);
            E->etecoon_var_C = g_word_A7E90C;
            E->etecoon_var_D = g_word_A7E90E;
            E->etecoon_var_F = Low(Fn.Etecoon_Func_8);
            E->etecoon_var_A = g_word_A7E900;
            E->etecoon_var_B = g_word_A7E902;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_stru_A7E828;
        }
    }

    public static void Dachora_Init()  // 0xA7F4DD
    {
        short dachor_parameter_1;
        Enemy_Dachora* E = Get_Dachora(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A7;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        dachor_parameter_1 = (short)E->dachor_parameter_1;
        if (dachor_parameter_1 < 0)
        {
            if ((dachor_parameter_1 & 1) != 0)
                E->@base.current_instruction = addr_kDachora_Ilist_F4B9;
            else
                E->@base.current_instruction = addr_kDachora_Ilist_F3F7;
            E->dachor_var_F = Low(Fn.Dachora_Func_12);
        }
        else
        {
            if (dachor_parameter_1 != 0)
                E->@base.current_instruction = addr_kDachora_Ilist_F45B;
            else
                E->@base.current_instruction = addr_kDachora_Ilist_F399;
            E->dachor_var_F = Low(Fn.Dachora_Func_2);
        }
    }

    public static void Dachora_Main()  // 0xA7F52E
    {
        Enemy_Dachora* E = Get_Dachora(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->dachor_var_F | 0xA70000));
    }

    public static void Dachora_Func_1(ushort j, ushort k)  // 0xA7F535
    {
        Enemy_Dachora* E = Get_Dachora(k);
        ushort v3 = swap16(E->@base.palette_index);
        Copy(g_ram + g_off_A7F55F[v3 >> 1], RomPtr(0xA7, j), 32);
    }

    public static void Dachora_Func_2(ushort k)  // 0xA7F570
    {
        Enemy_MoveDown(k, 0x10000);
        if (IsSamusWithinEnemy_Y(k, 0x40) != 0 && IsSamusWithinEnemy_X(k, g_word_A7F4C9) != 0)
        {
            Enemy_Dachora* E = Get_Dachora(k);
            if (E->dachor_parameter_1 != 0)
                E->@base.current_instruction = addr_kDachora_Ilist_F48B;
            else
                E->@base.current_instruction = addr_kDachora_Ilist_F3C9;
            E->@base.instruction_timer = 1;
            E->dachor_var_F = Low(Fn.Dachora_Func_3);
            E->dachor_var_A = g_word_A7F4CD;
            QueueSfx2_Max15(0x1D);
        }
    }

    public static void Dachora_Func_3(ushort k)  // 0xA7F5BC
    {
        Enemy_Dachora* E = Get_Dachora(k);
        if (E->dachor_var_A-- == 1)
        {
            if (E->dachor_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F407;
                E->dachor_var_F = Low(Fn.Dachora_Func_5);
            }
            else
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F345;
                E->dachor_var_F = Low(Fn.Dachora_Func_4);
            }
            E->@base.instruction_timer = 1;
            E->dachor_var_E = 1;
        }
    }

    public static void Dachora_Func_4(ushort k)  // 0xA7F5ED
    {
        int amt = -Dachora_Func_6(k);
        Enemy_Dachora* E = Get_Dachora(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, amt) != 0 || After(EnemyFunc_C8AD(k), Sign16(E->@base.x_pos - 96)))
        {
            E->@base.current_instruction = addr_kDachora_Ilist_F407;
            E->dachor_var_F = Low(Fn.Dachora_Func_5);
            E->dachor_var_E = 1;
            E->dachor_parameter_1 = 1;
            E->@base.instruction_timer = 1;
            E->dachor_var_A = 0;
            E->dachor_var_B = 0;
            Dachora_Func_1(addr_kDachora_Palette, k);
        }
    }

    public static void Dachora_Func_5(ushort k)  // 0xA7F65E
    {
        int amt = 0;
        Enemy_Dachora* E = null;
        amt = Dachora_Func_6(k);
        E = Get_Dachora(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, amt) == 0)
            goto end_1;
        QueueSfx2_Max15(0x71);
        E->@base.current_instruction = addr_kDachora_Ilist_F345;
        E->dachor_var_F = Low(Fn.Dachora_Func_4);
        E->dachor_parameter_1 = 0;
        E->dachor_var_A = 0;
        Dachora_Func_1(addr_kDachora_Palette, k);
        LABEL_4:
        E->dachor_var_E = 0;
        E->dachor_var_B = 0;
        E->@base.instruction_timer = 1;
        return;
        end_1:
        ;
        EnemyFunc_C8AD(k);
        if (!Sign16(E->@base.x_pos - 1152))
        {
            E->@base.current_instruction = addr_kDachora_Ilist_F4B3;
            E->dachor_var_F = Low(Fn.Dachora_Func_7);
            E->dachor_var_A = g_word_A7F4CF;
            E->@base.y_pos += 8;
            QueueSfx2_Max6(0x3D);
            goto LABEL_4;
        }
    }

    public static int Dachora_Func_6(ushort k)  // 0xA7F6D5
    {
        Enemy_Dachora* E = Get_Dachora(k);
        if ((short)(E->dachor_var_A - g_word_A7F4D5) >= 0)
        {
            if (E->dachor_var_E == 1)
                QueueSfx2_Max6(0x39);
            ushort v2 = (ushort)(E->dachor_var_E - 1);
            E->dachor_var_E = v2;
            if ((byte)v2 == 0)
            {
                Dachora_Func_1(g_off_A7F787[(byte)(E->dachor_var_E >> 8)], k);
                ushort v3 = (ushort)(E->dachor_var_E + 272);
                E->dachor_var_E = v3;
                if (!Sign16(v3 - 1040))
                    E->dachor_var_E = 784;
            }
        }
        Enemy_MoveDown(k, 0x10000);
        if ((short)(E->dachor_var_A - g_word_A7F4D5) >= 0 && (short)(E->dachor_var_B - g_word_A7F4D7) >= 0)
        {
            E->dachor_var_A = g_word_A7F4D5;
            E->dachor_var_B = g_word_A7F4D7;
            return (int)((uint)g_word_A7F4D5 << 16 | g_word_A7F4D7);
        }
        AddToHiLo(&E->dachor_var_A, &E->dachor_var_B, (uint)g_word_A7F4D9 << 16 | g_word_A7F4DB);
        if ((E->dachor_var_A == 4 || E->dachor_var_A == 8) && E->dachor_var_B == 0)
            E->@base.current_instruction += 28;
        return (int)((uint)E->dachor_var_A << 16 | E->dachor_var_B);
    }

    public static void Dachora_Func_7(ushort k)  // 0xA7F78F
    {
        Dachora_Func_10(k);
        Enemy_Dachora* E = Get_Dachora(k);
        if (E->dachor_var_A-- == 1)
        {
            E->@base.current_instruction += 2;
            E->@base.instruction_timer = 1;
            E->dachor_var_F = Low(Fn.Dachora_Func_8);
            Enemy_Dachora* E1 = Get_Dachora(k + 64);
            E1->dachor_var_A = 0;
            E1->dachor_var_D = 0;
            Get_Dachora(k + 128)->dachor_var_D = 0;
            Get_Dachora(k + 192)->dachor_var_D = 0;
            Get_Dachora(k + 256)->dachor_var_D = 0;
            E->dachor_var_C = 0;
            E->dachor_var_D = 0;
            E->@base.y_pos -= 8;
            QueueSfx2_Max6(0x3B);
            if (E->dachor_parameter_1 != 0)
            {
                Get_Dachora(k + 64)->@base.current_instruction = addr_kDachora_Ilist_F4B9;
                Get_Dachora(k + 128)->@base.current_instruction = addr_kDachora_Ilist_F4B9;
                Get_Dachora(k + 192)->@base.current_instruction = addr_kDachora_Ilist_F4B9;
                Get_Dachora(k + 256)->@base.current_instruction = addr_kDachora_Ilist_F4B9;
            }
            else
            {
                Get_Dachora(k + 64)->@base.current_instruction = addr_kDachora_Ilist_F3F7;
                Get_Dachora(k + 128)->@base.current_instruction = addr_kDachora_Ilist_F3F7;
                Get_Dachora(k + 192)->@base.current_instruction = addr_kDachora_Ilist_F3F7;
                Get_Dachora(k + 256)->@base.current_instruction = addr_kDachora_Ilist_F3F7;
            }
            Get_Dachora(k + 64)->@base.instruction_timer = 1;
            Get_Dachora(k + 128)->@base.instruction_timer = 1;
            Get_Dachora(k + 192)->@base.instruction_timer = 1;
            Get_Dachora(k + 256)->@base.instruction_timer = 1;
        }
    }

    public static void Dachora_Func_8(ushort k)  // 0xA7F806
    {
        Dachora_Func_10(k);
        Dachora_Func_9(k);
        Enemy_Dachora* E = Get_Dachora(k);
        AddToHiLo(&E->dachor_var_C, &E->dachor_var_D, (uint)samus_y_accel << 16 | samus_y_subaccel);
        AddToHiLo(&E->dachor_var_A, &E->dachor_var_B, (uint)E->dachor_var_C << 16 | E->dachor_var_D);
        ushort v6 = E->dachor_var_A;
        if (!Sign16(v6 - 15))
            v6 = 15;
        int amt = (int)((uint)v6 << 16 | E->dachor_var_B);
        if (Enemy_MoveDown(k, -amt) != 0)
        {
            if (E->dachor_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F3FF;
                E->dachor_parameter_1 = 0;
            }
            else
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F4C1;
                E->dachor_parameter_1 = 1;
            }
            E->dachor_var_F = Low(Fn.Dachora_Func_11);
            E->@base.instruction_timer = 1;
            E->dachor_var_A = 0;
            E->dachor_var_B = 0;
            E->dachor_var_E = 0;
            Dachora_Func_1(addr_kDachora_Palette, k);
            QueueSfx2_Max6(0x3C);
        }
    }

    public static void Dachora_Func_9(ushort k)  // 0xA7F89A
    {
        Enemy_Dachora* EK = Get_Dachora(k);
        Enemy_Dachora* E1 = Get_Dachora(k + 64);
        ushort dachor_var_A = E1->dachor_var_A;
        if (dachor_var_A != 0)
            E1->dachor_var_A = (ushort)(dachor_var_A - 1);
        else
        {
            E1->dachor_var_A = g_word_A7F4D1;
            if (E1->dachor_var_D != 0)
            {
                Enemy_Dachora* E2 = Get_Dachora(k + 128);
                if (E2->dachor_var_D != 0)
                {
                    Enemy_Dachora* E3 = Get_Dachora(k + 192);
                    if (E3->dachor_var_D != 0)
                    {
                        Enemy_Dachora* E4 = Get_Dachora(k + 256);
                        if (E4->dachor_var_D == 0)
                        {
                            E4->@base.x_pos = EK->@base.x_pos;
                            E4->@base.y_pos = EK->@base.y_pos;
                            E4->dachor_var_D = g_word_A7F4D3;
                        }
                    }
                    else
                    {
                        E3->@base.x_pos = EK->@base.x_pos;
                        E3->@base.y_pos = EK->@base.y_pos;
                        E3->dachor_var_D = g_word_A7F4D3;
                    }
                }
                else
                {
                    E2->@base.x_pos = EK->@base.x_pos;
                    E2->@base.y_pos = EK->@base.y_pos;
                    E2->dachor_var_D = g_word_A7F4D3;
                }
            }
            else
            {
                E1->@base.x_pos = EK->@base.x_pos;
                E1->@base.y_pos = EK->@base.y_pos;
                E1->dachor_var_D = g_word_A7F4D3;
            }
        }
    }

    public static void Dachora_Func_10(ushort k)  // 0xA7F90A
    {
        Enemy_Dachora* E = Get_Dachora(k);
        Dachora_Func_1(g_off_A7F92D[(byte)(E->dachor_var_E >> 8)], k);
        ushort v2 = (ushort)(E->dachor_var_E + 256);
        E->dachor_var_E = v2;
        if (!Sign16(v2 - 1024))
            E->dachor_var_E = 0;
    }

    public static void Dachora_Func_11(ushort k)  // 0xA7F935
    {
        Enemy_Dachora* E = Get_Dachora(k);
        AddToHiLo(&E->dachor_var_A, &E->dachor_var_B, (uint)samus_y_accel << 16 | samus_y_subaccel);
        int amt = (int)((uint)E->dachor_var_A << 16 | E->dachor_var_B);
        if (!Sign16((amt >> 16) - 10))
            amt = 0xa0000;
        if (Enemy_MoveDown(k, amt) != 0)
        {
            if (E->dachor_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F407;
                E->dachor_var_F = Low(Fn.Dachora_Func_5);
            }
            else
            {
                E->@base.current_instruction = addr_kDachora_Ilist_F345;
                E->dachor_var_F = Low(Fn.Dachora_Func_4);
            }
            E->@base.instruction_timer = 1;
            E->dachor_var_A = 0;
            E->dachor_var_B = 0;
        }
    }

    public static void Dachora_Func_12(ushort k)  // 0xA7F98C
    {
        Enemy_Dachora* E = null;
        ushort dachor_var_D = 0;
        E = Get_Dachora(k);
        dachor_var_D = E->dachor_var_D;
        if (dachor_var_D == 0)
            goto LABEL_6;
        E->dachor_var_D = (ushort)(dachor_var_D - 1);
        if ((k & 0x40) == 0)
            goto else_2;
        if ((nmi_frame_counter_word & 1) == 0)
            goto LABEL_6;
        goto end_2;
        else_2:
        ;
        if ((nmi_frame_counter_word & 1) == 0)
            goto end_1;
        LABEL_6:
        E->@base.properties |= kEnemyProps_Invisible;
        return;
        end_1:
        ;
        end_2:
        ;
        E->@base.properties &= 0xfeff;
    }
}
