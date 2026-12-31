// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static ushort* g_off_B2F959 => (ushort*)RomPtr(0xB2F959);
    private static ushort* kWallSpacePirates_Palette_3 => (ushort*)RomPtr(0xB28727);

    public static void Enemy_GrappleReact_CancelBeam_B2()  // 0xB2800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalFrozenAI_B2()  // 0xB28041
    {
        NormalEnemyFrozenAI();
    }

    public static void WalkingSpacePirates_Powerbomb()  // 0xB28767
    {
        NormalEnemyPowerBombAi();
    }

    public static void WalkingSpacePirates_Touch()  // 0xB2876C
    {
        if (Get_SpacePirates(cur_enemy_index)->@base.frozen_timer == 0)
            NormalEnemyTouchAi();
    }

    public static void WalkingSpacePirates_Shot()  // 0xB28779
    {
        if (Get_SpacePirates(cur_enemy_index)->@base.enemy_ptr == addr_kEnemyDef_F593)
            WalkingSpacePirates_8789();
        else
            NormalEnemyShotAi();
    }

    public static void WalkingSpacePirates_8789()  // 0xB28789
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        special_death_item_drop_x_origin_pos = E->@base.x_pos;
        special_death_item_drop_y_origin_pos = E->@base.y_pos;
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        if (E->@base.health == 0)
        {
            ushort v1 = cur_enemy_index;
            if (E->@base.enemy_ptr == addr_kEnemyDef_F593)
            {
                E->sps_var_B = 0;
                EnemyDeathAnimation(v1, 4);
                Enemy_ItemDrop_LowerNorfairSpacePirate(v1);
            }
            else
            {
                E->sps_var_B = 0;
                EnemyDeathAnimation(v1, 4);
            }
        }
    }

    public static void WalkingSpacePirates_87C8()  // 0xB287C8
    {
        Vulnerability* v2 = null;
        short v3 = 0;
        Vulnerability* v = null;
        ushort r18 = 0;
        ushort enemy_ptr = 0;
        ushort vulnerability_ptr = 0;
        ushort r20 = 0;
        if (Get_SpacePirates(cur_enemy_index)->@base.enemy_ptr != addr_kEnemyDef_F593)
            goto LABEL_2;
        r18 = projectile_type[collision_detection_index];
        if (!Sign16((r18 & kProjectileType_TypeMask) - kProjectileType_PowerBomb))
            goto end_3;
        enemy_ptr = Get_SpacePirates(cur_enemy_index)->@base.enemy_ptr;
        vulnerability_ptr = get_EnemyDef_A2(enemy_ptr)->vulnerability_ptr;
        if (vulnerability_ptr == 0)
            vulnerability_ptr = addr_stru_B4EC1C;
        r20 = vulnerability_ptr;
        if ((r18 & kProjectileType_TypeMask) == 0)
            goto else_2;
        if ((r18 & kProjectileType_TypeMask) != kProjectileType_Missile && (r18 & kProjectileType_TypeMask) != kProjectileType_SuperMissile)
            goto LABEL_2;
        v3 = (short)((ushort)(r18 & kProjectileType_TypeMask) >> 8);
        v = get_Vulnerability((ushort)(r20 + v3));
        if ((v->plasma_ice_wave & 0xF) != 0 && (v->plasma_ice_wave & 0xF) != 15)
            goto LABEL_2;
        goto end_2;
        else_2:
        ;
        v2 = get_Vulnerability((ushort)(r20 + (r18 & 0xF)));
        if (!((v2->power & 0xF) != 0 && (v2->power & 0xF) != 15))
            goto end_1;
        LABEL_2:
        WalkingSpacePirates_8789();
        return;
        end_1:
        ;
        end_2:
        ;
        WalkingSpacePirates_883E();
        end_3:
        ;
    }

    public static void WalkingSpacePirates_883E()  // 0xB2883E
    {
        if (Get_SpacePirates(cur_enemy_index)->@base.enemy_ptr != addr_kEnemyDef_F593)
        {
            WalkingSpacePirates_8789();
            return;
        }
        ushort v0 = (ushort)(2 * collision_detection_index);
        int v1 = collision_detection_index;
        ushort r18 = projectile_type[v1];
        if ((r18 & kProjectileType_TypeMask) == kProjectileType_SuperMissile)
        {
            if (projectile_variables[v1] == 0)
                return;
        }
        else if (!Sign16((r18 & kProjectileType_TypeMask) - kProjectileType_PowerBomb))
            return;
        Get_SpacePirates(cur_enemy_index)->@base.invincibility_timer = 10;
        ushort v2;
        if ((projectile_dir[v1] & 0xF) == 7)
            v2 = 1;
        else if ((projectile_dir[v1] & 0xF) == 2)
            v2 = 8;
        else
            v2 = 5;
        projectile_dir[v1] = v2;
        ProjectileReflection(v0);
        QueueSfx2_Max6(0x66);
    }

    public static ushort* SpacePirates_Instr_MovePixelsDownAndChangeDirFaceRight(ushort k, ushort* jp)  // 0xB2EE40
    {
        if (Enemy_MoveDown(cur_enemy_index, (short)jp[0] << 16) == 0)
            return jp + 1;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->sps_var_C ^= 1;
        if (E->sps_var_C != 0)
            return (ushort*)(nuint)(addr_off_B2ECEC);
        return (ushort*)(nuint)(addr_kSpacePirates_Ilist_ED36);
    }

    public static ushort* SpacePirates_Instr_MovePixelsDownAndChangeDirFaceLeft(ushort k, ushort* jp)  // 0xB2EE72
    {
        if (Enemy_MoveDown(cur_enemy_index, (short)jp[0] << 16) == 0)
            return jp + 1;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->sps_var_C ^= 1;
        if (E->sps_var_C != 0)
            return (ushort*)(nuint)(addr_kSpacePirates_Ilist_EDF6);
        return (ushort*)(nuint)(addr_off_B2EDAC);
    }

    public static ushort* SpacePirates_Instr_RandomNewDirFaceR(ushort k, ushort* jp)  // 0xB2EEA4
    {
        ushort result = addr_kSpacePirates_Ilist_ED36;
        ushort v4 = (ushort)(NextRandom() & 1);
        Get_SpacePirates(cur_enemy_index)->sps_var_C = v4;
        if (v4 != 0)
            return (ushort*)(nuint)(addr_off_B2ECEC);
        return (ushort*)(nuint)(result);
    }

    public static ushort* SpacePirates_Instr_RandomNewDirFaceL(ushort k, ushort* jp)  // 0xB2EEBC
    {
        ushort result = addr_off_B2EDAC;
        ushort v4 = (ushort)(NextRandom() & 1);
        Get_SpacePirates(cur_enemy_index)->sps_var_C = v4;
        if (v4 != 0)
            return (ushort*)(nuint)(addr_kSpacePirates_Ilist_EDF6);
        return (ushort*)(nuint)(result);
    }

    public static ushort* SpacePirates_Instr_PrepareWallJumpR(ushort k, ushort* jp)  // 0xB2EED4
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->sps_var_B = (ushort)(E->@base.x_pos + E->sps_parameter_2);
        E->sps_var_D = (ushort)(E->@base.x_pos + (E->sps_parameter_2 >> 1));
        E->sps_var_E = E->@base.y_pos;
        E->sps_var_F = 64;
        return jp;
    }

    public static ushort* SpacePirates_Instr_PrepareWallJumpL(ushort k, ushort* jp)  // 0xB2EEFD
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->sps_var_B = (ushort)(E->@base.x_pos - E->sps_parameter_2);
        E->sps_var_D = (ushort)(E->@base.x_pos - (E->sps_parameter_2 >> 1));
        E->sps_var_E = E->@base.y_pos;
        E->sps_var_F = 192;
        return jp;
    }

    public static ushort* SpacePirates_Instr_FireLaserL(ushort k, ushort* jp)  // 0xB2EF2A
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        eproj_init_param_1 = *((ushort*)RomPtr(0xA0, E->@base.enemy_ptr) + 3);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos - 24), y = (ushort)(E->@base.y_pos - 16) };
        eproj_spawn_r22 = 0;
        SpawnEprojWithRoomGfx(addr_stru_86A17B, 0);
        return jp;
    }

    public static ushort* SpacePirates_Instr_FireLaserR(ushort k, ushort* jp)  // 0xB2EF5D
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + 24), y = (ushort)(E->@base.y_pos - 16) };
        eproj_spawn_r22 = 1;
        SpawnEprojWithRoomGfx(addr_stru_86A17B, 1);
        return jp;
    }

    public static ushort* SpacePirates_Instr_SetEnemyFunc(ushort k, ushort* jp)  // 0xB2EF83
    {
        Get_SpacePirates(cur_enemy_index)->sps_var_A = jp[0];
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_PlaySfx(ushort k, ushort* jp)  // 0xB2EF93
    {
        QueueSfx2_Max6(Code(0xB2EF95, 0x66));
        return jp;
    }

    public static void WallSpacePirates_Init()  // 0xB2EF9F
    {
        ushort v0 = addr_kSpacePirates_Ilist_ED36;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((E->sps_parameter_1 & 1) != 0)
            v0 = addr_off_B2EDAC;
        E->@base.current_instruction = v0;
        E->sps_var_20 = 190;
        E->sps_var_21 = 66;
        E->sps_var_22 = 2;
        if ((E->sps_parameter_1 & 0x8000) == 0)
        {
            E->sps_var_20 += 2;
            E->sps_var_21 -= 2;
            E->sps_var_22 += 2;
        }
        ushort v2 = Low(Fn.SpacePirates_Func_1);
        if ((E->sps_parameter_1 & 1) != 0)
            v2 = Low(Fn.SpacePirates_Func_3);
        E->sps_var_A = v2;
        ushort v3;
        if (Sign16((E->@base.x_pos & 0xF) - 11))
            v3 = (ushort)(E->@base.x_pos & 0xFFF8);
        else
            v3 = (ushort)((E->@base.x_pos & 0xFFF0) + 16);
        E->@base.x_pos = v3;
    }

    public static void CallSpacePiratesEnemyFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_169_B2: return;
            case Fn.SpacePirates_Func_1: SpacePirates_Func_1(k); return;
            case Fn.nullsub_279: return;
            case Fn.SpacePirates_Func_2: SpacePirates_Func_2(k); return;
            case Fn.SpacePirates_Func_3: SpacePirates_Func_3(k); return;
            case Fn.nullsub_281: return;
            case Fn.nullsub_282: return;
            case Fn.SpacePirates_Func_4: SpacePirates_Func_4(k); return;
            case Fn.SpacePirates_Func_5: SpacePirates_Func_5(k); return;
            case Fn.SpacePirates_Func_6: SpacePirates_Func_6(k); return;
            case Fn.SpacePirates_Func_11: SpacePirates_Func_11(k); return;
            case Fn.SpacePirates_Func_12: SpacePirates_Func_12(k); return;
            case Fn.SpacePirates_Func_13: SpacePirates_Func_13(k); return;
            case Fn.SpacePirates_Func_14: SpacePirates_Func_14(k); return;
            case Fn.SpacePirates_Func_15: SpacePirates_Func_15(k); return;
            case Fn.SpacePirates_F985: SpacePirates_F985(k); return;
            case Fn.SpacePirates_F9C1: SpacePirates_F9C1(k); return;
            case Fn.SpacePirates_FA15: SpacePirates_FA15(k); return;
            case Fn.SpacePirates_FA59: SpacePirates_FA59(k); return;
            case Fn.SpacePirates_FA95: SpacePirates_FA95(k); return;
            case Fn.SpacePirates_FAE9: SpacePirates_FAE9(k); return;
            case Fn.WalkingSpacePirates_FD44: WalkingSpacePirates_FD44(); return;
            case Fn.WalkingSpacePirates_FDCE: WalkingSpacePirates_FDCE(); return;
            default: Unreachable(); break;
        }
    }

    public static void WallSpacePirates_Main()  // 0xB2F02D
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        CallSpacePiratesEnemyFunc((uint)(v0->ai_var_A | 0xB20000), cur_enemy_index);
    }

    public static void SpacePirates_Func_1(ushort k)  // 0xB2F034
    {
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x20) != 0)
        {
            Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_ED80;
            E->@base.instruction_timer = 1;
        }
    }

    public static void SpacePirates_Func_2(ushort k)  // 0xB2F050
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->sps_var_D + SineMult8bit(E->sps_var_F, (ushort)(E->sps_parameter_2 >> 1)));
        E->@base.y_pos = (ushort)(E->sps_var_E - CosineMult8bit(E->sps_var_F, (ushort)(E->sps_parameter_2 >> 2)));
        ushort v1 = (byte)((byte)E->sps_var_F - (byte)E->sps_var_22);
        E->sps_var_F = v1;
        if (v1 == E->sps_var_20)
        {
            E->@base.current_instruction = addr_kSpacePirates_Ilist_EDA4;
            E->@base.instruction_timer = 1;
            ushort v2;
            if (Sign16((E->@base.x_pos & 0xF) - 11))
                v2 = (ushort)(E->@base.x_pos & 0xFFF8);
            else
                v2 = (ushort)((E->@base.x_pos & 0xFFF0) + 16);
            E->@base.x_pos = v2;
        }
    }

    public static void SpacePirates_Func_3(ushort k)  // 0xB2F0C8
    {
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x20) != 0)
        {
            Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_ECC0;
            E->@base.instruction_timer = 1;
        }
    }

    public static void SpacePirates_Func_4(ushort k)  // 0xB2F0E4
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->sps_var_D + SineMult8bit(E->sps_var_F, (ushort)(E->sps_parameter_2 >> 1)));
        E->@base.y_pos = (ushort)(E->sps_var_E - CosineMult8bit(E->sps_var_F, (ushort)(E->sps_parameter_2 >> 2)));
        ushort v1 = (byte)((byte)E->sps_var_22 + (byte)E->sps_var_F);
        E->sps_var_F = v1;
        if (v1 == E->sps_var_21)
        {
            E->@base.current_instruction = addr_kSpacePirates_Ilist_ECE4;
            E->@base.instruction_timer = 1;
            ushort v2;
            if (Sign16((E->@base.x_pos & 0xF) - 11))
                v2 = (ushort)(E->@base.x_pos & 0xFFF8);
            else
                v2 = (ushort)((E->@base.x_pos & 0xFFF0) + 16);
            E->@base.x_pos = v2;
        }
    }

    public static ushort* SpacePirates_Instr_20(ushort k, ushort* jp)  // 0xB2F536
    {
        Get_SpacePirates(cur_enemy_index)->@base.palette_index = jp[0];
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_16(ushort k, ushort* jp)  // 0xB2F546
    {
        QueueSfx2_Max6(jp[0]);
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_15(ushort k, ushort* jp)  // 0xB2F564
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        *eproj_spawn_rect = new Rect16U { x = E->@base.x_pos, y = E->@base.y_pos, w = jp[1], h = jp[2] };
        SpawnEprojWithGfx(jp[0], cur_enemy_index, addr_kEproj_PirateClaw);
        return jp + 3;
    }

    public static ushort* SpacePirates_Instr_18(ushort k, ushort* jp)  // 0xB2F590
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->sps_var_C = (ushort)((E->@base.x_pos - samus_x_pos & 0x8000) != 0 ? addr_kSpacePirates_Ilist_F420 : addr_kSpacePirates_Ilist_F22E);
        return (ushort*)(nuint)(E->sps_var_C);
    }

    public static ushort* SpacePirates_Instr_17(ushort k, ushort* jp)  // 0xB2F5D6
    {
        Get_SpacePirates(k)->sps_var_00 = 0;
        return jp;
    }

    public static void NinjaSpacePirates_Init()  // 0xB2F5DE
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        E->@base.current_instruction = (ushort)((E->sps_parameter_1 & 1) != 0 ? addr_kSpacePirates_Ilist_F4CC : addr_kSpacePirates_Ilist_F2DA);
        E->sps_var_C = E->@base.current_instruction;
        ushort x_pos = E->@base.x_pos;
        if ((E->sps_parameter_1 & 1) != 0)
        {
            E->sps_var_E = x_pos;
            E->sps_var_F = (ushort)(E->sps_parameter_2 + x_pos);
        }
        else
        {
            E->sps_var_F = x_pos;
            E->sps_var_E = (ushort)(x_pos - E->sps_parameter_2);
        }
        ushort r20 = (ushort)((ushort)(E->sps_var_F - E->sps_var_E) >> 1);
        E->sps_var_D = (ushort)(E->sps_var_E + r20);
        ushort r18 = 0;
        ushort R22 = 0;
        r20 = (ushort)((byte)r20 << 8);
        do
        {
            r18 += 32;
            R22 += r18;
        }
        while (Sign16(R22 - r20));
        E->sps_var_B = r18;
        ushort R24 = (ushort)((R22 & 0xFF00) >> 8);
        E->sps_var_F = (ushort)(E->sps_var_D + R24);
        E->sps_var_E = (ushort)(E->sps_var_D - R24);
        ushort sps_var_E = E->sps_var_E;
        if ((E->sps_parameter_1 & 1) == 0)
            sps_var_E = E->sps_var_F;
        E->@base.x_pos = sps_var_E;
        E->sps_var_A = Low(Fn.nullsub_169_B2);
        E->sps_var_08 = E->@base.y_pos;
        ushort v6 = 0;
        ushort v7 = 0;
        int n = 15;
        do
        {
            target_palettes[(v7 >> 1) + 240] = kWallSpacePirates_Palette_3[v6 >> 1];
            v6 += 2;
            v7 += 2;
        }
        while (--n >= 0);
    }

    public static void NinjaSpacePirates_Main()  // 0xB2F6A2
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        CallSpacePiratesEnemyFunc((uint)(E->sps_var_A | 0xB20000), cur_enemy_index);
    }

    public static void SpacePirates_Func_5(ushort k)  // 0xB2F6A9
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(E->@base.x_pos - samus_x_pos)) - 128) >= 0)
            SpacePirates_Func_8();
        else
        {
            E->@base.current_instruction = (ushort)((E->@base.x_pos - samus_x_pos & 0x8000) != 0 ? addr_kSpacePirates_Ilist_F420 : addr_kSpacePirates_Ilist_F22E);
            E->sps_var_C = E->@base.current_instruction;
            E->@base.instruction_timer = 1;
        }
    }

    public static void SpacePirates_Func_6(ushort k)  // 0xB2F6E4
    {
        if (SpacePirates_Func_8() == 0 && SpacePirates_Func_10() == 0 && SpacePirates_Func_9() == 0)
            SpacePirates_Func_7(k);
    }

    public static void SpacePirates_Func_7(ushort k)  // 0xB2F6F7
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        if ((E->@base.frame_counter & 0x3F) == 0)
        {
            if (E->@base.x_pos == E->sps_var_E)
            {
                if ((short)(E->@base.x_pos - samus_x_pos) < 0)
                    return;
                E->@base.current_instruction = addr_kSpacePirates_Ilist_F15C;
            }
            else
            {
                if ((short)(E->@base.x_pos - samus_x_pos) >= 0)
                    return;
                E->@base.current_instruction = addr_kSpacePirates_Ilist_F34A;
            }
            E->@base.instruction_timer = 1;
        }
    }

    public static ushort SpacePirates_Func_8()  // 0xB2F72E
    {
        ushort v0 = 8;
        while (projectile_type[v0 >> 1] == 0)
        {
            v0 -= 2;
            if ((v0 & 0x8000) != 0)
                return 0;
        }
        int v1 = v0 >> 1;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(projectile_x_pos[v1] - E->@base.x_pos)) - 32) >= 0 || (short)(abs16((ushort)(projectile_y_pos[v1] - E->@base.y_pos)) - 32) >= 0)
            return 0;
        E->@base.current_instruction = (ushort)((E->@base.x_pos - samus_x_pos & 0x8000) != 0 ? addr_kSpacePirates_Ilist_F462 : addr_kSpacePirates_Ilist_F270);
        E->@base.instruction_timer = 1;
        return 1;
    }

    public static ushort SpacePirates_Func_9()  // 0xB2F78D
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(E->sps_var_D - samus_x_pos)) - 32) >= 0)
            return 0;
        ushort v1 = addr_kSpacePirates_Ilist_F1C4;
        if (E->@base.x_pos == E->sps_var_E)
            v1 = addr_kSpacePirates_Ilist_F3B2;
        E->@base.current_instruction = v1;
        E->@base.instruction_timer = 1;
        return 1;
    }

    public static ushort SpacePirates_Func_10()  // 0xB2F7C6
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(samus_x_pos - E->@base.x_pos)) - 40) >= 0 || (short)(abs16((ushort)(samus_y_pos - E->@base.y_pos)) - 40) >= 0)
            return 0;
        E->@base.current_instruction = (ushort)((E->@base.x_pos - samus_x_pos & 0x8000) != 0 ? addr_kSpacePirates_Ilist_F51A : addr_kSpacePirates_Ilist_F32E);
        E->@base.instruction_timer = 1;
        return 1;
    }

    public static void SpacePirates_Func_11(ushort k)  // 0xB2F817
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos -= (byte)(E->sps_var_00 >> 8);
        --E->@base.y_pos;
        --E->@base.y_pos;
        E->sps_var_00 += 32;
        if ((short)(E->@base.x_pos - E->sps_var_D) < 0)
            E->sps_var_A = Low(Fn.SpacePirates_Func_12);
    }

    public static void SpacePirates_Func_12(ushort k)  // 0xB2F84C
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos -= (byte)(E->sps_var_00 >> 8);
        ++E->@base.y_pos;
        ++E->@base.y_pos;
        ushort v2 = (ushort)(E->sps_var_00 - 32);
        E->sps_var_00 = v2;
        if (v2 == 0)
        {
            E->sps_var_A = Low(Fn.nullsub_169_B2);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F2F8;
            E->@base.instruction_timer = 1;
            E->@base.x_pos = E->sps_var_E;
            SpacePirates_FB11(k);
        }
    }

    public static void SpacePirates_Func_13(ushort k)  // 0xB2F890
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos += (byte)(E->sps_var_00 >> 8);
        --E->@base.y_pos;
        --E->@base.y_pos;
        E->sps_var_00 += 32;
        if ((short)(E->@base.x_pos - E->sps_var_D) >= 0)
            E->sps_var_A = Low(Fn.SpacePirates_Func_14);
    }

    public static void SpacePirates_Func_14(ushort k)  // 0xB2F8C5
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos += (byte)(E->sps_var_00 >> 8);
        ++E->@base.y_pos;
        ++E->@base.y_pos;
        ushort v2 = (ushort)(E->sps_var_00 - 32);
        E->sps_var_00 = v2;
        if (v2 == 0)
        {
            E->sps_var_A = Low(Fn.nullsub_169_B2);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F4EA;
            E->@base.instruction_timer = 1;
            E->@base.x_pos = E->sps_var_F;
            SpacePirates_FB11(k);
        }
    }

    public static void SpacePirates_Func_15(ushort k)  // 0xB2F909
    {
        if (SpacePirates_Func_8() == 0 && SpacePirates_Func_10() == 0)
            SpacePirates_Func_16();
    }

    public static void SpacePirates_Func_16()  // 0xB2F917
    {
        short v3;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(E->sps_var_D - samus_x_pos)) - 32) < 0)
        {
            ushort v2;
            do
                v2 = (ushort)(NextRandom() & 3);
            while (v2 == 0);
            v3 = 0;
            if (E->@base.x_pos == E->sps_var_E)
                v3 = 4;
            E->@base.current_instruction = g_off_B2F959[v2 + v3];
            E->@base.instruction_timer = 1;
        }
    }

    public static ushort* SpacePirates_Instr_19(ushort k, ushort* jp)  // 0xB2F969
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->sps_var_00 = 1536;
        E->sps_var_03 = (ushort)(E->sps_var_D + ((ushort)(E->sps_var_F - E->sps_var_D) >> 1));
        return jp;
    }

    public static void SpacePirates_F985(ushort k)  // 0xB2F985
    {
        short v2;
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.y_pos -= (byte)(E->sps_var_00 >> 8);
        v2 = (short)(E->sps_var_00 - 64);
        E->sps_var_00 = (ushort)v2;
        if (v2 < 0)
        {
            E->sps_var_A = Low(Fn.SpacePirates_F9C1);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F2A0;
            E->@base.instruction_timer = 1;
            E->sps_var_00 = 1536;
        }
    }

    public static void SpacePirates_F9C1(ushort k)  // 0xB2F9C1
    {
        short v2;
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos -= 5;
        if (Enemy_MoveDown(k, (int)((uint)(byte)(E->sps_var_00 >> 8) << 16 | (ushort)(byte)E->sps_var_00)) != 0 || After(v2 = (short)(E->sps_var_00 - 64), After(E->sps_var_00 = (ushort)v2, v2 < 0)) || (v2 & 0xFF00) == 0)
        {
            E->sps_var_A = Low(Fn.SpacePirates_FA15);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F2B2;
            E->@base.instruction_timer = 1;
            E->@base.y_pos = E->sps_var_08;
            SpacePirates_FB11(k);
        }
    }

    public static void SpacePirates_FA15(ushort k)  // 0xB2FA15
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        ushort v2 = (ushort)(E->@base.x_pos - 2);
        E->@base.x_pos = v2;
        if ((short)(v2 - E->sps_var_E) < 0)
        {
            E->@base.x_pos = E->sps_var_E;
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F2F8;
            E->@base.instruction_timer = 1;
            E->sps_var_A = Low(Fn.nullsub_169_B2);
        }
    }

    public static ushort* SpacePirates_Instr_21(ushort k, ushort* jp)  // 0xB2FA3D
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->sps_var_00 = 1536;
        E->sps_var_03 = (ushort)(E->sps_var_E + ((ushort)(E->sps_var_D - E->sps_var_E) >> 1));
        return jp;
    }

    public static void SpacePirates_FA59(ushort k)  // 0xB2FA59
    {
        short v2;
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.y_pos -= (byte)(E->sps_var_00 >> 8);
        v2 = (short)(E->sps_var_00 - 64);
        E->sps_var_00 = (ushort)v2;
        if (v2 < 0)
        {
            E->sps_var_A = Low(Fn.SpacePirates_FA95);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F492;
            E->@base.instruction_timer = 1;
            E->sps_var_00 = 1536;
        }
    }

    public static void SpacePirates_FA95(ushort k)  // 0xB2FA95
    {
        short v2;
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        E->@base.x_pos += 5;
        if (Enemy_MoveDown(k, (int)((uint)(byte)(E->sps_var_00 >> 8) << 16 | (ushort)(byte)E->sps_var_00)) != 0 || After(v2 = (short)(E->sps_var_00 - 64), After(E->sps_var_00 = (ushort)v2, v2 < 0)) || (v2 & 0xFF00) == 0)
        {
            E->sps_var_A = Low(Fn.SpacePirates_FAE9);
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F4A4;
            E->@base.instruction_timer = 1;
            E->@base.y_pos = E->sps_var_08;
            SpacePirates_FB11(k);
        }
    }

    public static void SpacePirates_FAE9(ushort k)  // 0xB2FAE9
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        ushort v2 = (ushort)(E->@base.x_pos + 2);
        E->@base.x_pos = v2;
        if ((short)(v2 - E->sps_var_F) >= 0)
        {
            E->@base.x_pos = E->sps_var_F;
            E->@base.current_instruction = addr_kSpacePirates_Ilist_F4EA;
            E->@base.instruction_timer = 1;
            E->sps_var_A = Low(Fn.nullsub_169_B2);
        }
    }

    public static void SpacePirates_FB11(ushort k)  // 0xB2FB11
    {
        Enemy_SpacePirates* E = Get_SpacePirates(k);
        CreateSpriteAtPos((ushort)(E->@base.x_pos - 8), (ushort)(E->@base.y_pos + 28), 10, 0);
        CreateSpriteAtPos((ushort)(E->@base.x_pos + 8), (ushort)(E->@base.y_pos + 28), 10, 0);
    }

    public static ushort* SpacePirates_Instr_12(ushort k, ushort* jp)  // 0xB2FC68
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos - 24), y = (ushort)(E->@base.y_pos - jp[0]) };
        eproj_spawn_r22 = 0;
        SpawnEprojWithRoomGfx(addr_stru_86A17B, 0);
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_14(ushort k, ushort* jp)  // 0xB2FC90
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + 24), y = (ushort)(E->@base.y_pos - jp[0]) };
        eproj_spawn_r22 = 1;
        SpawnEprojWithRoomGfx(addr_stru_86A17B, 1);
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_11(ushort k, ushort* jp)  // 0xB2FCB8
    {
        Get_SpacePirates(cur_enemy_index)->sps_var_A = jp[0];
        return jp + 1;
    }

    public static ushort* SpacePirates_Instr_13(ushort k, ushort* jp)  // 0xB2FCC8
    {
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x10) != 0)
        {
            if ((short)(samus_x_pos - Get_SpacePirates(cur_enemy_index)->@base.x_pos) >= 0)
                return (ushort*)(nuint)(addr_kSpacePirates_Ilist_FC0E);
            return (ushort*)(nuint)(addr_kSpacePirates_Ilist_FB8C);
        }
        else
        {
            if ((short)(samus_x_pos - Get_SpacePirates(cur_enemy_index)->@base.x_pos) >= 0)
                return (ushort*)(nuint)(addr_kSpacePirates_Ilist_FB64);
            return (ushort*)(nuint)(addr_kSpacePirates_Ilist_FBE6);
        }
    }

    public static void WalkingSpacePirates_Init()  // 0xB2FD02
    {
        ushort v0 = addr_kSpacePirates_Ilist_FB64;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((E->sps_parameter_1 & 1) != 0)
            v0 = addr_kSpacePirates_Ilist_FBE6;
        E->@base.current_instruction = v0;
        E->sps_var_A = Low(Fn.nullsub_169_B2);
        E->sps_var_F = (ushort)(E->sps_parameter_2 + E->@base.x_pos);
        E->sps_var_E = (ushort)(E->@base.x_pos - E->sps_parameter_2);
    }

    public static void WalkingSpacePirates_Main()  // 0xB2FD32
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        CallSpacePiratesEnemyFunc((uint)(E->sps_var_A | 0xB20000), cur_enemy_index);
        if ((E->sps_parameter_1 & 0x8000) != 0)
            WalkingSpacePirates_FE4B();
    }

    public static void WalkingSpacePirates_FD44()  // 0xB2FD44
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x10) != 0)
        {
            ushort v1 = addr_kSpacePirates_Ilist_FB8C;
            if ((short)(samus_x_pos - E->@base.x_pos) >= 0)
                v1 = addr_kSpacePirates_Ilist_FC0E;
            E->@base.current_instruction = v1;
            E->@base.instruction_timer = 1;
        }
        else if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
        {
            ushort x_pos = E->@base.x_pos;
            E->sps_var_00 = x_pos;
            E->@base.x_pos = (ushort)(x_pos - 17);
            byte result = Enemy_MoveDown(cur_enemy_index, 0x10000);
            E->@base.x_pos = E->sps_var_00;
            if (result != 0)
            {
                EnemyFunc_BBBF(cur_enemy_index, -0x90000);
                if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x3801) == 0)
                    if ((short)(E->@base.x_pos - E->sps_var_E) >= 0)
                        return;
            }
            E->@base.current_instruction = addr_kSpacePirates_Ilist_FBC6;
            E->@base.instruction_timer = 1;
        }
    }

    public static void WalkingSpacePirates_FDCE()  // 0xB2FDCE
    {
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x10) != 0)
        {
            ushort v1 = addr_kSpacePirates_Ilist_FB8C;
            if ((short)(samus_x_pos - E->@base.x_pos) >= 0)
                v1 = addr_kSpacePirates_Ilist_FC0E;
            E->@base.current_instruction = v1;
            E->@base.instruction_timer = 1;
        }
        else if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
        {
            ushort x_pos = E->@base.x_pos;
            E->sps_var_00 = x_pos;
            E->@base.x_pos = (ushort)(x_pos + 16);
            byte result = Enemy_MoveDown(cur_enemy_index, 0x10000);
            E->@base.x_pos = E->sps_var_00;
            if (result == 0 || Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 14336) != 0 || (short)(E->@base.x_pos - E->sps_var_F) >= 0)
            {
                E->@base.current_instruction = addr_kSpacePirates_Ilist_FC48;
                E->@base.instruction_timer = 1;
            }
        }
    }

    public static void WalkingSpacePirates_FE4B()  // 0xB2FE4B
    {
        ushort v0 = 8;
        while (projectile_type[v0 >> 1] == 0)
        {
            v0 -= 2;
            if ((v0 & 0x8000) != 0)
                return;
        }
        int v1 = v0 >> 1;
        Enemy_SpacePirates* E = Get_SpacePirates(cur_enemy_index);
        if ((short)(abs16((ushort)(projectile_x_pos[v1] - E->@base.x_pos)) - 32) < 0 && (short)(abs16((ushort)(projectile_y_pos[v1] - E->@base.y_pos)) - 32) < 0)
        {
            E->@base.current_instruction = (ushort)((E->@base.x_pos - samus_x_pos & 0x8000) != 0 ? addr_kSpacePirates_Ilist_FB58 : addr_kSpacePirates_Ilist_FB4C);
            E->@base.instruction_timer = 1;
        }
    }
}
