// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<short> g_word_A3A76D = Table<short>([2, 0, -2, 0], at: 0xA3A76D);
    private static readonly ConstTable<short> g_word_A3A775 = Table<short>([0, -2, 0, 2], at: 0xA3A775);
    private static readonly delegate*<void>[] off_A39540 =
    [
        &Elevator_Func_1, &Elevator_Func_2, &Elevator_Func_3, &Elevator_Func3b,
    ];
    private static readonly delegate*<void>[] off_A39C97 =
    [
        &PlatformThatFallsWithSamus_Func_1, &PlatformThatFallsWithSamus_Func_2,
    ];
    private static readonly delegate*<void>[] off_A39C9B =
    [
        &PlatformThatFallsWithSamus_Func_3, &PlatformThatFallsWithSamus_Func_4,
    ];
    private static readonly delegate*<void>[] off_A3A7A4 = [&Mochtroid_Func_1, &Mochtroid_Func_3, &Mochtroid_Func_2];
    private static readonly delegate*<ushort, void>[] off_A3EC09 =
    [
        &Metroid_Func_1, &Metroid_Func_2, &Metroid_Func_3, &Metroid_Func_4,
    ];
    private static ushort* g_off_A386DB => (ushort*)RomPtr(0xA386DB);
    private static ushort* g_off_A3894E => (ushort*)RomPtr(0xA3894E);
    private static ushort* g_off_A396DB => (ushort*)RomPtr(0xA396DB);
    private static ushort* g_off_A3992B => (ushort*)RomPtr(0xA3992B);
    private static ushort* g_off_A3A111 => (ushort*)RomPtr(0xA3A111);
    private static ushort* g_off_A3A121 => (ushort*)RomPtr(0xA3A121);
    private static ushort* g_off_A3AAC2 => (ushort*)RomPtr(0xA3AAC2);
    private static ushort* g_off_A3AACA => (ushort*)RomPtr(0xA3AACA);
    private static ushort* g_off_A3AAD2 => (ushort*)RomPtr(0xA3AAD2);
    private static ushort* g_off_A3AADA => (ushort*)RomPtr(0xA3AADA);
    private static ushort* g_off_A3AAE2 => (ushort*)RomPtr(0xA3AAE2);
    private static ushort* g_off_A3B40D => (ushort*)RomPtr(0xA3B40D);
    private static ushort* g_off_A3B667 => (ushort*)RomPtr(0xA3B667);
    private static ushort* g_off_A3B722 => (ushort*)RomPtr(0xA3B722);
    private static ushort* g_off_A3C69C => (ushort*)RomPtr(0xA3C69C);
    private static ushort* g_off_A3CDD2 => (ushort*)RomPtr(0xA3CDD2);
    private static ushort* g_off_A3D1AB => (ushort*)RomPtr(0xA3D1AB);
    private static ushort* g_off_A3D30D => (ushort*)RomPtr(0xA3D30D);
    private static ushort* g_off_A3D50F => (ushort*)RomPtr(0xA3D50F);
    private static ushort* g_off_A3D5A4 => (ushort*)RomPtr(0xA3D5A4);
    private static ushort* g_off_A3DC0B => (ushort*)RomPtr(0xA3DC0B);
    private static ushort* g_off_A3DCA6 => (ushort*)RomPtr(0xA3DCA6);
    private static ushort* g_off_A3E03B => (ushort*)RomPtr(0xA3E03B);
    private static ushort* g_off_A3E2CC => (ushort*)RomPtr(0xA3E2CC);
    private static ushort* g_off_A3E630 => (ushort*)RomPtr(0xA3E630);
    private static ushort* g_off_A3E63C => (ushort*)RomPtr(0xA3E63C);
    private static ushort* g_off_A3E648 => (ushort*)RomPtr(0xA3E648);
    private static ushort* g_off_A3E654 => (ushort*)RomPtr(0xA3E654);
    private static MaridiaSnailData2* g_stru_A3CD42 => (MaridiaSnailData2*)RomPtr(0xA3CD42);
    private static ushort* g_word_A38D1D => (ushort*)RomPtr(0xA38D1D);
    private static ushort* g_word_A394E2 => (ushort*)RomPtr(0xA394E2);
    private static ushort* g_word_A3AAE6 => (ushort*)RomPtr(0xA3AAE6);
    private static ushort* g_word_A3AAEA => (ushort*)RomPtr(0xA3AAEA);
    private static ushort* g_word_A3AAEE => (ushort*)RomPtr(0xA3AAEE);
    private static ushort* g_word_A3AAF2 => (ushort*)RomPtr(0xA3AAF2);
    private static ushort* g_word_A3AAF6 => (ushort*)RomPtr(0xA3AAF6);
    private static ushort* g_word_A3AAFA => (ushort*)RomPtr(0xA3AAFA);
    private static ushort* g_word_A3B415 => (ushort*)RomPtr(0xA3B415);
    private static ushort* g_word_A3BA84 => (ushort*)RomPtr(0xA3BA84);
    private static ushort* g_word_A3BA94 => (ushort*)RomPtr(0xA3BA94);
    private static ushort* g_word_A3BC4A => (ushort*)RomPtr(0xA3BC4A);
    private static ushort* g_word_A3BC6A => (ushort*)RomPtr(0xA3BC6A);
    private static ushort* g_word_A3CCA2 => (ushort*)RomPtr(0xA3CCA2);
    private static ushort* g_word_A3CD82 => (ushort*)RomPtr(0xA3CD82);
    private static ushort* g_word_A3CDC2 => (ushort*)RomPtr(0xA3CDC2);
    private static ushort* g_word_A3D517 => (ushort*)RomPtr(0xA3D517);
    private static ushort* g_word_A3DABC => (ushort*)RomPtr(0xA3DABC);
    private static ushort* g_word_A3DCAE => (ushort*)RomPtr(0xA3DCAE);
    private static ushort* g_word_A3E5F0 => (ushort*)RomPtr(0xA3E5F0);
    private static ushort* g_word_A3E931 => (ushort*)RomPtr(0xA3E931);
    private static ushort* g_word_A3EA3F => (ushort*)RomPtr(0xA3EA3F);
    private static ushort* g_word_A3EAD6 => (ushort*)RomPtr(0xA3EAD6);
    private static ushort* kSine16bit => (ushort*)RomPtr(0xA0B1C3);

    public static void Enemy_GrappleReact_NoInteract_A3()  // 0xA38000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_KillEnemy_A3()  // 0xA3800A
    {
        EnemyGrappleDeath();
    }

    public static void Enemy_GrappleReact_CancelBeam_A3()  // 0xA3800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalTouchAI_A3()  // 0xA38023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A3()  // 0xA3802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalShotAI_SkipSomeParts_A3()  // 0xA38032
    {
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
    }

    public static void Enemy_NormalPowerBombAI_A3()  // 0xA38037
    {
        NormalEnemyPowerBombAi();
    }

    public static void Enemy_NormalFrozenAI_A3()  // 0xA38041
    {
        NormalEnemyFrozenAI();
    }

    public static ushort* Waver_Instr_1(ushort k, ushort* jp)  // 0xA386E3
    {
        Get_Waver(cur_enemy_index)->waver_var_E = 1;
        return jp;
    }

    public static void Waver_Init()  // 0xA386ED
    {
        Enemy_Waver* E = Get_Waver(cur_enemy_index);
        E->waver_var_B = 1;
        E->waver_var_A = 0x8000;
        if ((E->waver_parameter_1 & 1) == 0)
        {
            E->waver_var_B = SignExtend8(0xFE);
            E->waver_var_A = SignExtend8(0x8000);
        }
        E->waver_var_F = 0;
        E->waver_var_C = 0;
        E->waver_var_E = 0;
        E->@base.current_instruction = addr_kWaver_Ilist_86A7;
        E->waver_var_F = (ushort)(E->waver_parameter_1 & 1);
        Waver_Func_1();
    }

    public static void Waver_Main()  // 0xA3874C
    {
        Enemy_Waver* E = Get_Waver(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->waver_var_B << 16 | E->waver_var_A)) != 0)
        {
            ushort r18 = *(ushort*)((byte*)&E->waver_var_A + 1);
            E->waver_var_B = SignExtend8((ushort)((-r18 & 0xFF00) >> 8));
            E->waver_var_A = (ushort)(-(sbyte)r18 << 8);
            E->waver_var_F = (ushort)((E->waver_var_F ^ 1) & 1);
            Waver_Func_1();
        }
        else if (Enemy_MoveDown(cur_enemy_index, (short)SineMult8bit((byte)E->waver_var_D, 4) << 16) != 0)
            E->waver_var_D = (byte)(E->waver_var_D + 0x80);
        else
            E->waver_var_D += 2;
        if ((E->waver_var_D & 0x7F) == 56)
        {
            E->waver_var_F |= 2;
            Waver_Func_1();
        }
        if (E->waver_var_E != 0)
        {
            E->waver_var_E = 0;
            E->waver_var_F = (ushort)(E->waver_var_F & 1);
            Waver_Func_1();
        }
    }

    public static void Waver_Func_1()  // 0xA387FE
    {
        Enemy_Waver* E = Get_Waver(cur_enemy_index);
        ushort waver_var_F = E->waver_var_F;
        if (waver_var_F != E->waver_var_C)
        {
            E->waver_var_C = waver_var_F;
            E->@base.current_instruction = g_off_A386DB[waver_var_F];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* Metalee_Instr_1(ushort k, ushort* jp)  // 0xA38956
    {
        Get_Metalee(cur_enemy_index)->metalee_var_E = 1;
        return jp;
    }

    public static void Metalee_Init()  // 0xA38960
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        E->metalee_var_C = 0;
        E->metalee_var_D = 0;
        E->metalee_var_E = 0;
        E->@base.current_instruction = addr_kMetalee_Ilist_8910;
        E->metalee_var_B = Low(Fn.Metalee_Func_1);
    }

    public static void CallMetaleeFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Metalee_Func_1: Metalee_Func_1(); return;
            case Fn.Metalee_Func_3: Metalee_Func_3(cur_enemy_index); return;
            case Fn.Metalee_Func_4: Metalee_Func_4(); return;
            case Fn.Metalee_Func_5: Metalee_Func_5(); return;
            default: Unreachable(); break;
        }
    }

    public static void Metalee_Main()  // 0xA38979
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        CallMetaleeFunc((uint)(E->metalee_var_B | 0xA30000));
    }

    public static void Metalee_Func_1()  // 0xA38987
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        if (abs16((ushort)(E->@base.x_pos - samus_x_pos)) < Code(0xA38997, 0x48))
        {
            Metalee_Func_2(cur_enemy_index);
            ++E->metalee_var_C;
            Metalee_Func_6();
            E->metalee_var_B = Low(Fn.Metalee_Func_3);
        }
    }

    public static void Metalee_Func_2(ushort k)  // 0xA389AC
    {
        Enemy_Metalee* E = Get_Metalee(k);
        ushort div = (byte)SnesDivide((ushort)(samus_y_pos - E->@base.y_pos), 24);
        E->metalee_var_F = (ushort)(div + 4);
    }

    public static void Metalee_Func_3(ushort k)  // 0xA389D4
    {
        Enemy_Metalee* E = Get_Metalee(k);
        if (E->metalee_var_E != 0)
        {
            E->metalee_var_E = 0;
            ++E->metalee_var_C;
            Metalee_Func_6();
            E->metalee_var_B = Low(Fn.Metalee_Func_4);
            QueueSfx2_Max6(Code(0xA389EB, 0x5B));
        }
    }

    public static void Metalee_Func_4()  // 0xA389F3
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        E->metalee_var_A = 21;
        ushort v1 = (ushort)(E->@base.properties | 3);
        E->@base.properties = v1;
        if ((EnemyFunc_BF8A(cur_enemy_index, v1, (short)E->metalee_var_F << 16) & 1) != 0)
        {
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->metalee_var_B = Low(Fn.Metalee_Func_5);
            QueueSfx2_Max6(Code(0xA38A54, 0x5C));
        }
        else
        {
            E->@base.y_pos += E->metalee_var_F;
            E->@base.x_pos += (ushort)((short)(E->@base.x_pos - samus_x_pos) >= 0 ? (short)Code(0xA38A30, 65534) : 2);
        }
    }

    public static void Metalee_Func_5()  // 0xA38A5C
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        if (E->metalee_var_A-- == 1)
        {
            gEnemySpawnData(cur_enemy_index)->vram_tiles_index = (ushort)(E->@base.vram_tiles_index | E->@base.palette_index);
            E->@base.palette_index = 2560;
            E->@base.vram_tiles_index = 0;
            E->@base.properties |= kEnemyProps_Deleted;
        }
        else
        {
            if (E->metalee_var_A == 8)
            {
                ushort v2 = cur_enemy_index;
                SpawnEprojWithGfx(0, v2, addr_stru_868BFA);
                SpawnEprojWithGfx(0, v2, addr_stru_868C08);
                SpawnEprojWithGfx(0, v2, addr_stru_868C16);
                SpawnEprojWithGfx(0, v2, addr_stru_868C24);
            }
            ++E->@base.y_pos;
        }
    }

    public static void Metalee_Func_6()  // 0xA38AB2
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        ushort metalee_var_C = E->metalee_var_C;
        if (metalee_var_C != E->metalee_var_D)
        {
            E->metalee_var_D = metalee_var_C;
            E->@base.current_instruction = g_off_A3894E[metalee_var_C];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Metalee_Shot()  // 0xA38B0F
    {
        Enemy_Metalee* E = Get_Metalee(cur_enemy_index);
        ushort varE2A = E->@base.vram_tiles_index;
        ushort varE2C = E->@base.palette_index;
        Enemy_NormalShotAI_A3();
        if (Get_Metalee(cur_enemy_index)->@base.health == 0)
        {
            E->@base.vram_tiles_index = varE2A;
            E->@base.palette_index = varE2C;
            ushort v2 = cur_enemy_index;
            SpawnEprojWithGfx(E->metalee_var_A, cur_enemy_index, addr_stru_868BFA);
            SpawnEprojWithGfx(0, v2, addr_stru_868C08);
            SpawnEprojWithGfx(0, v2, addr_stru_868C16);
            SpawnEprojWithGfx(0, v2, addr_stru_868C24);
            E->@base.vram_tiles_index = 0;
            E->@base.palette_index = 0;
        }
    }

    public static void Fireflea_Init()  // 0xA38D2D
    {
        Enemy_FireFlea* E = Get_FireFlea(cur_enemy_index);
        E->@base.current_instruction = addr_kFireflea_Ilist_8C2F;
        if ((E->ffa_parameter_1 & 2) != 0)
        {
            Fireflea_Func_1(cur_enemy_index);
            Fireflea_Func_2(cur_enemy_index);
            Fireflea_Func_3(cur_enemy_index);
            Fireflea_Func_4(cur_enemy_index);
            Fireflea_Func_5(cur_enemy_index);
        }
        else
        {
            Fireflea_Func_3(cur_enemy_index);
            Fireflea_Func_4(cur_enemy_index);
            Fireflea_Func_6(cur_enemy_index);
        }
    }

    public static void Fireflea_Func_1(ushort k)  // 0xA38D5D
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        E->ffa_var_E = E->@base.x_pos;
        E->ffa_var_F = E->@base.y_pos;
    }

    public static void Fireflea_Func_2(ushort k)  // 0xA38D6A
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        E->ffa_var_D = (ushort)((byte)(E->ffa_parameter_1 >> 8) << 8);
    }

    public static void Fireflea_Func_3(ushort k)  // 0xA38D75
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        ushort v2 = (ushort)(8 * (byte)E->ffa_parameter_2);
        if ((E->ffa_parameter_1 & 1) == 0)
            v2 += 4;
        E->ffa_var_02 = v2;
        int v3 = v2 >> 1;
        E->ffa_var_B = kCommonEnemySpeeds_Linear[v3];
        E->ffa_var_A = kCommonEnemySpeeds_Linear[v3 + 1];
    }

    public static void Fireflea_Func_4(ushort k)  // 0xA38D9C
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        E->ffa_var_C = (byte)g_word_A38D1D[(byte)(E->ffa_parameter_2 >> 8)];
    }

    public static void Fireflea_Func_5(ushort k)  // 0xA38DAE
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        E->@base.x_pos = (ushort)(E->ffa_var_E + CosineMult8bit(E->ffa_var_D, E->ffa_var_C));
        E->@base.y_pos = (ushort)(E->ffa_var_F + SineMult8bit(E->ffa_var_D, E->ffa_var_C));
    }

    public static void Fireflea_Func_6(ushort k)  // 0xA38DD7
    {
        Enemy_FireFlea* E = Get_FireFlea(k);
        E->ffa_var_00 = (ushort)(E->@base.y_pos - E->ffa_var_C);
        E->ffa_var_01 = (ushort)(E->ffa_var_C + E->@base.y_pos);
    }

    public static void Fireflea_Main()  // 0xA38DEE
    {
        Enemy_FireFlea* E = Get_FireFlea(cur_enemy_index);
        if ((E->ffa_parameter_1 & 2) != 0)
        {
            E->@base.x_pos = (ushort)(E->ffa_var_E + CosineMult8bit((byte)(E->ffa_var_D >> 8), E->ffa_var_C));
            E->@base.y_pos = (ushort)(E->ffa_var_F + SineMult8bit((byte)(E->ffa_var_D >> 8), E->ffa_var_C));
            E->ffa_var_D += *(ushort*)((byte*)&E->ffa_var_A + 1);
        }
        else
        {
            int v2 = E->ffa_var_02 >> 1;
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[v2] << 16 | kCommonEnemySpeeds_Linear[v2 + 1]);
            if ((short)(E->@base.y_pos - E->ffa_var_00) < 0 || (short)(E->@base.y_pos - E->ffa_var_01) >= 0)
                E->ffa_var_02 ^= 4;
        }
    }

    public static void Fireflea_Touch(ushort k)  // 0xA38E6B
    {
        ushort v1 = 0;
        Enemy_NormalTouchAI_A3();
        EnemyDeathAnimation(k, v1);
        if (Sign16(fireflea_darkness_level - 12))
            fireflea_darkness_level += 2;
    }

    public static void Fireflea_Powerbomb()  // 0xA38E83
    {
        Enemy_NormalPowerBombAI_A3();
        Fireflea_Common();
    }

    public static void Fireflea_Shot()  // 0xA38E89
    {
        Enemy_NormalShotAI_A3();
        Fireflea_Common();
    }

    public static void Fireflea_Common()  // 0xA38E8D
    {
        if (Get_FireFlea(cur_enemy_index)->@base.health == 0)
            if (Sign16(fireflea_darkness_level - 12))
                fireflea_darkness_level += 2;
    }

    public static ushort* MaridiaFish_Instr_3(ushort k, ushort* jp)  // 0xA39096
    {
        Get_MaridiaFish(cur_enemy_index)->@base.layer = 6;
        return jp;
    }

    public static ushort* MaridiaFish_Instr_1(ushort k, ushort* jp)  // 0xA390A0
    {
        Get_MaridiaFish(cur_enemy_index)->@base.layer = 2;
        return jp;
    }

    public static ushort* MaridiaFish_Instr_2(ushort k, ushort* jp)  // 0xA390AA
    {
        Get_MaridiaFish(cur_enemy_index)->mfh_var_01 = 1;
        return jp;
    }

    public static void MaridiaFish_Init()  // 0xA390B5
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        E->@base.current_instruction = addr_kMaridiaFish_Ilist_902A;
        E->mfh_var_A = Low(Fn.MaridiaFish_Func_1);
        if ((byte)(E->mfh_parameter_1 >> 8) == 0)
        {
            E->@base.current_instruction = addr_kMaridiaFish_Ilist_9060;
            E->mfh_var_A = Low(Fn.MaridiaFish_Func_2);
        }
        int v1 = 8 * (byte)E->mfh_parameter_1 >> 1;
        E->mfh_var_C = kCommonEnemySpeeds_Linear[v1];
        E->mfh_var_B = kCommonEnemySpeeds_Linear[v1 + 1];
        E->mfh_var_E = kCommonEnemySpeeds_Linear[v1 + 2];
        E->mfh_var_D = kCommonEnemySpeeds_Linear[v1 + 3];
        E->mfh_var_00 = (byte)E->mfh_parameter_2;
        E->mfh_var_02 = (byte)(E->mfh_parameter_2 >> 8);
        E->mfh_var_F = 0;
        E->mfh_var_01 = 0;
        E->mfh_var_03 = SineMult8bit(E->mfh_var_F, E->mfh_var_00);
    }

    public static void MaridiaFish_Func_1()  // 0xA39132
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->mfh_var_E << 16 | E->mfh_var_D)) != 0)
        {
            E->mfh_var_A = Low(Fn.MaridiaFish_Func_3);
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kMaridiaFish_Ilist_903C;
        }
        else
        {
            ushort v2 = SineMult8bit(E->mfh_var_F, E->mfh_var_00);
            E->mfh_var_04 = v2;
            if (Enemy_MoveDown(cur_enemy_index, (short)(v2 - E->mfh_var_03) << 16) != 0)
            {
                E->mfh_var_A = Low(Fn.MaridiaFish_Func_3);
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
                E->@base.current_instruction = addr_kMaridiaFish_Ilist_903C;
            }
            else
                E->mfh_var_F = (byte)((byte)E->mfh_var_02 + E->mfh_var_F);
        }
        E->mfh_var_03 = E->mfh_var_04;
    }

    public static void MaridiaFish_Func_2()  // 0xA391AB
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->mfh_var_C << 16 | E->mfh_var_B)) != 0)
        {
            E->mfh_var_A = Low(Fn.MaridiaFish_Func_4);
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kMaridiaFish_Ilist_9072;
        }
        else
        {
            ushort v2 = SineMult8bit(E->mfh_var_F, E->mfh_var_00);
            E->mfh_var_04 = v2;
            if (Enemy_MoveDown(cur_enemy_index, (short)(v2 - E->mfh_var_03) << 16) != 0)
            {
                E->mfh_var_A = Low(Fn.MaridiaFish_Func_4);
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
                E->@base.current_instruction = addr_kMaridiaFish_Ilist_9072;
            }
            else
                E->mfh_var_F = (byte)((byte)E->mfh_var_02 + E->mfh_var_F);
        }
        E->mfh_var_03 = E->mfh_var_04;
    }

    public static void MaridiaFish_Func_3()  // 0xA39224
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        if (E->mfh_var_01 != 0)
        {
            E->mfh_var_01 = 0;
            E->mfh_var_A = Low(Fn.MaridiaFish_Func_2);
            E->mfh_var_02 = (ushort)-E->mfh_var_02;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kMaridiaFish_Ilist_9060;
        }
    }

    public static void MaridiaFish_Func_4()  // 0xA39256
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        if (E->mfh_var_01 != 0)
        {
            E->mfh_var_01 = 0;
            E->mfh_var_A = Low(Fn.MaridiaFish_Func_1);
            E->mfh_var_02 = (ushort)-E->mfh_var_02;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kMaridiaFish_Ilist_902A;
        }
    }

    public static void CallMaridiaFishFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.MaridiaFish_Func_1: MaridiaFish_Func_1(); return;
            case Fn.MaridiaFish_Func_2: MaridiaFish_Func_2(); return;
            case Fn.MaridiaFish_Func_3: MaridiaFish_Func_3(); return;
            case Fn.MaridiaFish_Func_4: MaridiaFish_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void MaridiaFish_Main()  // 0xA3912B
    {
        Enemy_MaridiaFish* E = Get_MaridiaFish(cur_enemy_index);
        CallMaridiaFishFunc((uint)(E->mfh_var_A | 0xA30000));
    }

    public static void Elevator_Init()  // 0xA394E6
    {
        Enemy_Elevator* E = Get_Elevator(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A3;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kElevator_Ilist_94D6;
        E->elevat_parameter_1 *= 2;
        E->elevat_var_A = E->@base.y_pos;
        if (elevator_status != 2)
            elevator_flags = elevator_status = 0;
        if (((uint)elevator_status << 16 | elevator_flags) != 0)
        {
            E->@base.y_pos = E->elevat_parameter_2;
            Elevator_Func_4();
        }
    }

    public static void Elevator_Frozen()  // 0xA3952A
    {
        if (door_transition_flag_elevator_zebetites == 0)
            if (((uint)elevator_status << 16 | elevator_flags) != 0)
                off_A39540[Within(elevator_status, off_A39540.Length)]();
    }

    public static void Elevator_Func_1()  // 0xA39548
    {
        if ((g_word_A394E2[Get_Elevator(cur_enemy_index)->elevat_parameter_1 >> 1] & joypad1_newkeys) != 0)
        {
            QueueSfx3_Max6(0xB);
            QueueSfx1_Max6(0x32);
            CallSomeSamusCode(7);
            ResetProjectileData();
            Elevator_Func_4();
            ++elevator_status;
        }
        else
            elevator_flags = 0;
    }

    public static void Elevator_Func_2()  // 0xA39579
    {
        Enemy_Elevator* E = Get_Elevator(cur_enemy_index);
        if (E->elevat_parameter_1 != 0)
        {
            elevator_direction = 0x8000;
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(Code(0xA395AF, 1) << 16 | 0x8000));
        }
        else
        {
            elevator_direction = 0;
            if (SharedCode.Has(HackRule.FastElevatorDown))
                E->@base.y_pos += (ushort)(game_state == kGameState_8_MainGameplay ? 4 : 1);
            else
                AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0x18000);
        }
        Elevator_Func_4();
    }

    public static void Elevator_Func_3()  // 0xA395B9
    {
        ++elevator_status;
        Elevator_Func3b();
    }

    public static void Elevator_Func3b()  // 0xA395BC
    {
        Enemy_Elevator* E = Get_Elevator(cur_enemy_index);
        if (E->elevat_parameter_1 != 0)
        {
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)(Code(0xA395D1, 1) << 16 | 0x8000));
            if (E->@base.y_pos < E->elevat_var_A)
            {
                Elevator_Func_4();
                return;
            }
        }
        else
        {
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(Code(0xA395EB, 1) << 16 | 0x8000));
            if (E->@base.y_pos >= E->elevat_var_A)
            {
                Elevator_Func_4();
                return;
            }
        }
        elevator_status = 0;
        elevator_flags = 0;
        QueueSfx3_Max6(Code(0xA395FE, 0x25));
        E->@base.y_pos = E->elevat_var_A;
        CallSomeSamusCode(0xB);
        Elevator_Func_4();
    }

    public static void Elevator_Func_4()  // 0xA39612
    {
        Enemy_Elevator* E = Get_Elevator(cur_enemy_index);
        samus_y_pos = (ushort)(E->@base.y_pos - 26);
        samus_y_subpos = 0;
        samus_x_pos = E->@base.x_pos;
        samus_y_speed = 0;
        samus_y_subspeed = 0;
    }

    public static void Crab_Init()  // 0xA396E3
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->parameter_2 = 8;
        v1->current_instruction = g_off_A396DB[v1->current_instruction & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static void Slug_Init()  // 0xA3993B
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->parameter_2 = 10;
        v1->current_instruction = g_off_A3992B[v1->current_instruction & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static ushort* PlatformThatFallsWithSamus_Instr_3(ushort k, ushort* jp)  // 0xA39C6B
    {
        Get_PlatformThatFallsWithSamus(cur_enemy_index)->ptfwss_var_02 = 0;
        return jp;
    }

    public static ushort* PlatformThatFallsWithSamus_Instr_4(ushort k, ushort* jp)  // 0xA39C76
    {
        Get_PlatformThatFallsWithSamus(cur_enemy_index)->ptfwss_var_02 = 1;
        return jp;
    }

    public static ushort* PlatformThatFallsWithSamus_Instr_1(ushort k, ushort* jp)  // 0xA39C81
    {
        Get_PlatformThatFallsWithSamus(cur_enemy_index)->ptfwss_var_02 = 0;
        return jp;
    }

    public static ushort* PlatformThatFallsWithSamus_Instr_2(ushort k, ushort* jp)  // 0xA39C8C
    {
        Get_PlatformThatFallsWithSamus(cur_enemy_index)->ptfwss_var_02 = 1;
        return jp;
    }

    public static void PlatformThatFallsWithSamus_Init()  // 0xA39C9F
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        E->ptfwss_var_1F = 0xffff;
        ushort ptfwss_parameter_1 = E->ptfwss_parameter_1;
        E->ptfwss_var_02 = ptfwss_parameter_1;
        if (ptfwss_parameter_1 != 0)
            PlatformThatFalls_Init(cur_enemy_index, addr_kPlatformThatFallsWithSamus_Ilist_9BFD);
        else
            PlatformThatFalls_Init(cur_enemy_index, addr_kPlatformThatFallsWithSamus_Ilist_9BE7);
    }

    public static void FastMovingSlowSinkingPlatform_Init()  // 0xA39CBA
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        ushort ptfwss_parameter_1 = E->ptfwss_parameter_1;
        E->ptfwss_var_02 = ptfwss_parameter_1;
        if (ptfwss_parameter_1 != 0)
            PlatformThatFalls_Init(cur_enemy_index, addr_kPlatformThatFallsWithSamus_Ilist_9C55);
        else
            PlatformThatFalls_Init(cur_enemy_index, addr_kPlatformThatFallsWithSamus_Ilist_9C3F);
    }

    public static void PlatformThatFalls_Init(ushort k, ushort j)  // 0xA39CCC
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(k);
        E->@base.current_instruction = j;
        int v3 = 8 * (byte)E->ptfwss_parameter_2 >> 1;
        E->ptfwss_var_C = kCommonEnemySpeeds_Linear[v3];
        E->ptfwss_var_B = kCommonEnemySpeeds_Linear[v3 + 1];
        E->ptfwss_var_E = kCommonEnemySpeeds_Linear[v3 + 2];
        E->ptfwss_var_D = kCommonEnemySpeeds_Linear[v3 + 3];
        E->ptfwss_var_00 = 0;
        E->ptfwss_var_03 = 0;
        E->ptfwss_var_04 = 0;
        E->ptfwss_var_A = (ushort)(E->@base.y_pos + 1);
        E->ptfwss_var_F = 0;
        E->ptfwss_var_05 = (byte)(E->ptfwss_parameter_2 >> 8);
    }

    public static void PlatformThatFallsWithSamus_Main()  // 0xA39D16
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        E->ptfwss_var_00 = 0;
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            E->ptfwss_var_00 = 1;
        off_A39C97[Within(E->ptfwss_var_02, off_A39C97.Length)]();
        int v3 = Get_PlatformThatFallsWithSamus(cur_enemy_index)->ptfwss_var_00;
        off_A39C9B[Within(v3, off_A39C9B.Length)]();
        if (E->ptfwss_var_00 != E->ptfwss_var_06)
            E->ptfwss_var_F = 0;
        E->ptfwss_var_06 = E->ptfwss_var_00;
    }

    public static void PlatformThatFallsWithSamus_Func_1()  // 0xA39D5E
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        E->ptfwss_var_01 = E->@base.x_pos;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->ptfwss_var_E << 16 | E->ptfwss_var_D)) != 0)
        {
            E->ptfwss_var_02 = 1;
            PlatformThatFallsWithSamus_Func_8();
        }
    }

    public static void PlatformThatFallsWithSamus_Func_2()  // 0xA39D83
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        E->ptfwss_var_01 = E->@base.x_pos;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->ptfwss_var_C << 16 | E->ptfwss_var_B)) != 0)
        {
            E->ptfwss_var_02 = 0;
            PlatformThatFallsWithSamus_Func_7();
        }
    }

    public static void PlatformThatFallsWithSamus_Func_3()  // 0xA39DA8
    {
        Enemy_PlatformThatFallsWithSamus* E = null;
        ushort ptfwss_var_05 = 0;
        int v3 = 0;
        E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        if ((short)(E->@base.y_pos - E->ptfwss_var_A) < 0)
            goto LABEL_5;
        PlatformThatFallsWithSamus_Func_9();
        ptfwss_var_05 = ++E->ptfwss_var_F;
        if ((short)(ptfwss_var_05 - E->ptfwss_var_05) >= 0)
        {
            ptfwss_var_05 = E->ptfwss_var_05;
            E->ptfwss_var_F = ptfwss_var_05;
        }
        v3 = 8 * ptfwss_var_05 >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v3 + 3] << 16 | kCommonEnemySpeeds_Quadratic[v3 + 2])) == 0)
            goto end_1;
        LABEL_5:
        E->ptfwss_var_F = 0;
        PlatformThatFallsWithSamus_Func_10();
        end_1:
        ;
    }

    public static void PlatformThatFallsWithSamus_Func_4()  // 0xA39DE4
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        if ((short)(++E->ptfwss_var_F - E->ptfwss_var_05) >= 0)
            E->ptfwss_var_F = E->ptfwss_var_05;
        extra_samus_x_displacement += (ushort)(E->@base.x_pos - E->ptfwss_var_01);
        E->ptfwss_var_01 = E->@base.y_pos;
        int v2 = 8 * E->ptfwss_var_F >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v2 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v2])) != 0)
        {
            E->ptfwss_var_F = 0;
            PlatformThatFallsWithSamus_Func_10();
        }
        extra_samus_y_displacement += (ushort)(E->@base.y_pos - E->ptfwss_var_01);
    }

    public static void PlatformThatFallsWithSamus_Func_5()  // 0xA39E47
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        ushort v0 = addr_kPlatformThatFallsWithSamus_Ilist_9C13;
        if ((E->ptfwss_var_1F & 0x8000) != 0)
            v0 = addr_kPlatformThatFallsWithSamus_Ilist_9BBB;
        E->@base.current_instruction = v0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void PlatformThatFallsWithSamus_Func_6()  // 0xA39E64
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        ushort v0 = addr_kPlatformThatFallsWithSamus_Ilist_9C29;
        if ((E->ptfwss_var_1F & 0x8000) != 0)
            v0 = addr_kPlatformThatFallsWithSamus_Ilist_9BD1;
        E->@base.current_instruction = v0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void PlatformThatFallsWithSamus_Func_7()  // 0xA39E81
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        ushort v0 = addr_kPlatformThatFallsWithSamus_Ilist_9C3F;
        if ((E->ptfwss_var_1F & 0x8000) != 0)
            v0 = addr_kPlatformThatFallsWithSamus_Ilist_9BE7;
        E->@base.current_instruction = v0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void PlatformThatFallsWithSamus_Func_8()  // 0xA39E9E
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        ushort v0 = addr_kPlatformThatFallsWithSamus_Ilist_9C55;
        if ((E->ptfwss_var_1F & 0x8000) != 0)
            v0 = addr_kPlatformThatFallsWithSamus_Ilist_9BFD;
        E->@base.current_instruction = v0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void PlatformThatFallsWithSamus_Func_9()  // 0xA39EBB
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        if (E->ptfwss_var_03 == 0)
        {
            E->ptfwss_var_03 = 1;
            if (E->ptfwss_var_02 != 0)
                PlatformThatFallsWithSamus_Func_6();
            else
                PlatformThatFallsWithSamus_Func_5();
        }
        E->ptfwss_var_04 = 0;
    }

    public static void PlatformThatFallsWithSamus_Func_10()  // 0xA39EE1
    {
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        if (E->ptfwss_var_04 == 0)
        {
            E->ptfwss_var_04 = 1;
            if (E->ptfwss_var_02 != 0)
                PlatformThatFallsWithSamus_Func_8();
            else
                PlatformThatFallsWithSamus_Func_7();
        }
        E->ptfwss_var_03 = 0;
    }

    public static void FastMovingSlowSinkingPlatform_Shot()  // 0xA39F08
    {
        Enemy_NormalShotAI_A3();
        Enemy_PlatformThatFallsWithSamus* E = Get_PlatformThatFallsWithSamus(cur_enemy_index);
        if (E->@base.frozen_timer != 0)
            if (E->ptfwss_var_02 != 0)
                E->@base.spritemap_pointer = addr_kPlatformThatFallsWithSamus_Sprmap_A015;
            else
                E->@base.spritemap_pointer = addr_kPlatformThatFallsWithSamus_Sprmap_A009;
    }

    public static void Roach_Func_1()  // 0xA3A12F
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        ushort roach_var_24 = E->roach_var_24;
        if (roach_var_24 != E->roach_var_25)
        {
            E->roach_var_25 = roach_var_24;
            E->@base.current_instruction = roach_var_24;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Roach_Init()  // 0xA3A14D
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_25 = 0;
        E->roach_var_24 = 0;
        Roach_Func_2(cur_enemy_index);
        Roach_Func_4(cur_enemy_index);
        Roach_Func_5(cur_enemy_index);
        Roach_Func_6(cur_enemy_index);
        Roach_Func_7(cur_enemy_index);
        Roach_Func_8(cur_enemy_index);
        E->roach_var_24 = g_off_A3A111[E->roach_var_20 >> 1];
        Roach_Func_1();
        E->roach_var_B = Low(Fn.Roach_Func_9);
    }

    public static void Roach_Func_2(ushort k)  // 0xA3A183
    {
        Enemy_Roach* E = Get_Roach(k);
        Point32 pt = ConvertAngleToXy((byte)(E->roach_parameter_1 >> 8), (byte)E->roach_parameter_1);
        SetHiLo(&E->roach_var_01, &E->roach_var_00, pt.x);
        SetHiLo(&E->roach_var_03, &E->roach_var_02, pt.y);
    }

    public static void Roach_Func_4(ushort k)  // 0xA3A1F3
    {
        Enemy_Roach* E = Get_Roach(k);
        SetHiLo(&E->roach_var_05, &E->roach_var_04, CosineMult8bitFull((byte)((byte)(E->roach_parameter_1 >> 8) - 32), (byte)E->roach_parameter_1));
        SetHiLo(&E->roach_var_07, &E->roach_var_06, SineMult8bitFull((byte)((byte)(E->roach_parameter_1 >> 8) - 32), (byte)E->roach_parameter_1));
    }

    public static void Roach_Func_5(ushort k)  // 0xA3A23E
    {
        Enemy_Roach* E = Get_Roach(k);
        SetHiLo(&E->roach_var_09, &E->roach_var_08, CosineMult8bitFull((byte)((byte)(E->roach_parameter_1 >> 8) + 32), (byte)E->roach_parameter_1));
        SetHiLo(&E->roach_var_0B, &E->roach_var_0A, SineMult8bitFull((byte)((byte)(E->roach_parameter_1 >> 8) + 32), (byte)E->roach_parameter_1));
    }

    public static void Roach_Func_6(ushort k)  // 0xA3A289
    {
        Enemy_Roach* E = Get_Roach(k);
        E->roach_var_20 = (ushort)(2 * ((byte)((byte)(E->roach_parameter_1 >> 8) - 48) >> 5));
    }

    public static void Roach_Func_7(ushort k)  // 0xA3A29E
    {
        Enemy_Roach* E = Get_Roach(k);
        E->roach_var_21 = (ushort)(2 * ((byte)((byte)(E->roach_parameter_1 >> 8) - 80) >> 5));
    }

    public static void Roach_Func_8(ushort k)  // 0xA3A2B7
    {
        Enemy_Roach* E = Get_Roach(k);
        E->roach_var_22 = (ushort)(2 * ((byte)((byte)(E->roach_parameter_1 >> 8) - 48 + 32) >> 5));
    }

    public static void CallRoachFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Roach_Func_9: Roach_Func_9(); return;
            case Fn.Roach_Func_10: Roach_Func_10(); return;
            case Fn.Roach_Func_11: Roach_Func_11(); return;
            case Fn.Roach_Func_12: Roach_Func_12(); return;
            case Fn.Roach_Func_13: Roach_Func_13(); return;
            case Fn.Roach_Func_14: Roach_Func_14(); return;
            case Fn.Roach_Func_15: Roach_Func_15(); return;
            case Fn.Roach_Func_16: Roach_Func_16(); return;
            case Fn.Roach_Func_19: Roach_Func_19(); return;
            case Fn.Roach_Func_20: Roach_Func_20(); return;
            case Fn.Roach_Func_21: Roach_Func_21(); return;
            case Fn.Roach_Func_22: Roach_Func_22(); return;
            case Fn.Roach_Func_23: Roach_Func_23(); return;
            case Fn.Roach_Func_24: Roach_Func_24(); return;
            case Fn.Roach_Func_25: Roach_Func_25(); return;
            case Fn.Roach_Func_26: Roach_Func_26(); return;
            case Fn.Roach_Func_27: Roach_Func_27(); return;
            default: Unreachable(); break;
        }
    }

    public static void Roach_Main()  // 0xA3A2D0
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        CallRoachFunc((uint)(E->roach_var_B | 0xA30000));
    }

    public static void Roach_Func_9()  // 0xA3A2D7
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        if (IsSamusWithinEnemy_X(cur_enemy_index, (byte)E->roach_parameter_2) != 0)
            if (IsSamusWithinEnemy_Y(cur_enemy_index, (byte)E->roach_parameter_2) != 0)
                E->roach_var_B = g_off_A3A121[(byte)(E->roach_parameter_2 >> 8)];
    }

    public static void Roach_Func_10()  // 0xA3A301
    {
        Get_Roach(cur_enemy_index)->roach_var_B = Low(Fn.Roach_Func_19);
    }

    public static void Roach_Func_11()  // 0xA3A30B
    {
        Get_Roach(cur_enemy_index)->roach_var_B = Low(Fn.Roach_Func_20);
    }

    public static void Roach_Func_12()  // 0xA3A315
    {
        random_number = 11;
        Get_Roach(cur_enemy_index)->roach_var_B = Low(Fn.Roach_Func_27);
    }

    public static void Roach_Func_13()  // 0xA3A325
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_A = 512;
        random_number = 11;
        E->roach_var_B = Low(Fn.Roach_Func_26);
    }

    public static void Roach_Func_14()  // 0xA3A33B
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_F = 32;
        E->roach_var_B = Low(Fn.Roach_Func_23);
    }

    public static void Roach_Func_15()  // 0xA3A34B
    {
        byte v1 = (byte)(64 - CalculateAngleOfSamusFromEnemy(cur_enemy_index));
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_C = v1;
        Roach_Func_18(cur_enemy_index);
        Roach_Func_17(cur_enemy_index);
        E->roach_var_24 = g_off_A3A111[E->roach_var_23 >> 1];
        Roach_Func_1();
        E->roach_var_B = Low(Fn.Roach_Func_21);
    }

    public static void Roach_Func_16()  // 0xA3A380
    {
        ushort v1 = (byte)(64 - CalculateAngleOfSamusFromEnemy(cur_enemy_index) + 0x80);
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_C = v1;
        Roach_Func_18(cur_enemy_index);
        Roach_Func_17(cur_enemy_index);
        E->roach_var_24 = g_off_A3A111[E->roach_var_23 >> 1];
        Roach_Func_1();
        E->roach_var_B = Low(Fn.Roach_Func_22);
    }

    public static void Roach_Func_17(ushort k)  // 0xA3A3B5
    {
        Enemy_Roach* E = Get_Roach(k);
        E->roach_var_23 = (ushort)(2 * ((byte)(E->roach_var_C - 48) >> 5));
    }

    public static void Roach_Func_18(ushort k)  // 0xA3A3CA
    {
        Enemy_Roach* E = Get_Roach(k);
        SetHiLo(&E->roach_var_0D, &E->roach_var_0C, CosineMult8bitFull(E->roach_var_C, (byte)E->roach_parameter_1));
        SetHiLo(&E->roach_var_0F, &E->roach_var_0E, SineMult8bitFull(E->roach_var_C, (byte)E->roach_parameter_1));
    }

    public static void Roach_Func_19()  // 0xA3A407
    {
        Roach_Func_29(cur_enemy_index);
    }

    public static void Roach_Func_20()  // 0xA3A40E
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        if ((E->@base.frame_counter & 0x10) != 0)
        {
            E->roach_var_24 = g_off_A3A111[E->roach_var_22 >> 1];
            Roach_Func_1();
            Roach_Func_31(cur_enemy_index);
        }
        else
        {
            E->roach_var_24 = g_off_A3A111[E->roach_var_21 >> 1];
            Roach_Func_1();
            Roach_Func_30(cur_enemy_index);
        }
    }

    public static void Roach_Func_21()  // 0xA3A440
    {
        Roach_Func_32(cur_enemy_index);
    }

    public static void Roach_Func_22()  // 0xA3A447
    {
        Roach_Func_32(cur_enemy_index);
    }

    public static void Roach_Func_23()  // 0xA3A44E
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        if ((--E->roach_var_F & 0x8000) != 0)
            E->roach_var_B = Low(Fn.Roach_Func_9);
        else
            Roach_Func_29(cur_enemy_index);
    }

    public static void Roach_Func_24()  // 0xA3A462
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        if ((--E->roach_var_F & 0x8000) != 0)
            E->roach_var_B = Low(Fn.Roach_Func_27);
        else
            Roach_Func_33(cur_enemy_index);
    }

    public static void Roach_Func_25()  // 0xA3A476
    {
        Enemy_Roach* E = null;
        bool v2 = false;
        ushort v3 = 0;
        ushort v4 = 0;
        E = Get_Roach(cur_enemy_index);
        v2 = (--E->roach_var_A & 0x8000) != 0;
        if (!v2)
            goto end_1;
        LABEL_6:
        Roach_Func_32(cur_enemy_index);
        return;
        end_1:
        ;
        v2 = (--E->roach_var_F & 0x8000) != 0;
        if (!v2)
        {
            v3 = Abs16((ushort)(E->@base.x_pos - samus_x_pos));
            if (!Sign16(v3 - 96))
            {
                v4 = Abs16((ushort)(E->@base.y_pos - samus_y_pos));
                if (!Sign16(v4 - 96))
                    Roach_Func_28();
            }
            goto LABEL_6;
        }
        E->roach_var_B = Low(Fn.Roach_Func_26);
    }

    public static void Roach_Func_26()  // 0xA3A4B6
    {
        byte v1 = (byte)(NextRandom() - 64);
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_C += v1;
        Roach_Func_18(cur_enemy_index);
        Roach_Func_17(cur_enemy_index);
        E->roach_var_24 = g_off_A3A111[E->roach_var_23 >> 1];
        Roach_Func_1();
        E->roach_var_F = 32;
        E->roach_var_B = Low(Fn.Roach_Func_25);
    }

    public static void Roach_Func_27()  // 0xA3A4F0
    {
        byte v1 = (byte)(NextRandom() - 64);
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_C += v1;
        Roach_Func_18(cur_enemy_index);
        Roach_Func_17(cur_enemy_index);
        E->roach_var_24 = g_off_A3A111[E->roach_var_23 >> 1];
        Roach_Func_1();
        E->roach_var_F = 32;
        E->roach_var_B = Low(Fn.Roach_Func_24);
    }

    public static void Roach_Func_28()  // 0xA3A52A
    {
        Enemy_Roach* E = Get_Roach(cur_enemy_index);
        E->roach_var_0D = (ushort)-E->roach_var_0D;
        E->roach_var_0C = (ushort)-E->roach_var_0C;
        E->roach_var_0F = (ushort)-E->roach_var_0F;
        E->roach_var_0E = (ushort)-E->roach_var_0E;
        ushort v1 = (ushort)(E->roach_var_23 + 4 & 7);
        E->roach_var_23 = v1;
        E->roach_var_24 = g_off_A3A111[v1 >> 1];
        Roach_Func_1();
    }

    public static void Roach_Func_29(ushort k)  // 0xA3A578
    {
        Enemy_Roach* E = Get_Roach(k);
        ushort varE20 = (byte)(E->roach_parameter_1 >> 8);
        EnemyFunc_B691(varE20, new Point32 { x = (uint)E->roach_var_01 << 16 | E->roach_var_00, y = (uint)E->roach_var_03 << 16 | E->roach_var_02 });
    }

    public static void Roach_Func_30(ushort k)  // 0xA3A5A3
    {
        Enemy_Roach* E = Get_Roach(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->roach_var_05 << 16 | E->roach_var_04);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->roach_var_07 << 16 | E->roach_var_06);
    }

    public static void Roach_Func_31(ushort k)  // 0xA3A5DA
    {
        Enemy_Roach* E = Get_Roach(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->roach_var_09 << 16 | E->roach_var_08);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->roach_var_0B << 16 | E->roach_var_0A);
    }

    public static void Roach_Func_32(ushort k)  // 0xA3A611
    {
        Enemy_Roach* E = Get_Roach(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->roach_var_0D << 16 | E->roach_var_0C);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->roach_var_0F << 16 | E->roach_var_0E);
    }

    public static void Roach_Func_33(ushort k)  // 0xA3A648
    {
        Enemy_Roach* E = Get_Roach(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->roach_var_0D << 16 | E->roach_var_0C)) != 0)
            E->roach_var_B = Low(Fn.Roach_Func_9);
        else if (Enemy_MoveDown(k, (int)((uint)E->roach_var_0F << 16 | E->roach_var_0E)) != 0)
            E->roach_var_B = Low(Fn.Roach_Func_9);
    }

    public static void Mochtroid_Init()  // 0xA3A77D
    {
        Enemy_Mochtroid* E = Get_Mochtroid(cur_enemy_index);
        E->@base.layer = 2;
        Mochtroid_Func_4(cur_enemy_index, addr_kMochtroid_Ilist_A745);
        E->mochtr_var_F = 0;
    }

    public static void Mochtroid_Main()  // 0xA3A790
    {
        ushort v0 = (ushort)(2 * Get_Mochtroid(cur_enemy_index)->mochtr_var_F);
        Get_Mochtroid(cur_enemy_index)->mochtr_var_F = 0;
        off_A3A7A4[Within(v0 >> 1, off_A3A7A4.Length)]();
    }

    public static void Mochtroid_Func_1()  // 0xA3A7AA
    {
        short v5 = 0;
        short v10 = 0;
        Enemy_Mochtroid* E = null;
        int t = 0;
        E = Get_Mochtroid(cur_enemy_index);
        t = (short)((short)(E->@base.y_pos - samus_y_pos) >> 2) << 8;
        AddToHiLo(&E->mochtr_var_D, &E->mochtr_var_C, (uint)-t);
        if (!((short)E->mochtr_var_D < 0))
            goto else_2;
        if (E->mochtr_var_D < 0xFFFD)
        {
            v5 = -3;
            goto LABEL_8;
        }
        goto end_2;
        else_2:
        ;
        if (!(E->mochtr_var_D >= 3))
            goto end_1;
        v5 = 3;
        LABEL_8:
        E->mochtr_var_D = (ushort)v5;
        E->mochtr_var_C = 0;
        end_1:
        ;
        end_2:
        ;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)E->mochtr_var_D << 16 | E->mochtr_var_C)) != 0)
        {
            E->mochtr_var_C = 0;
            E->mochtr_var_D = 0;
        }
        t = (short)((short)(E->@base.x_pos - samus_x_pos) >> 2) << 8;
        AddToHiLo(&E->mochtr_var_B, &E->mochtr_var_A, (uint)-t);
        if (!((short)E->mochtr_var_B < 0))
            goto else_4;
        if (E->mochtr_var_B < 0xFFFD)
        {
            v10 = -3;
            goto LABEL_21;
        }
        goto end_4;
        else_4:
        ;
        if (!(E->mochtr_var_B >= 3))
            goto end_3;
        v10 = 3;
        LABEL_21:
        E->mochtr_var_B = (ushort)v10;
        E->mochtr_var_A = 0;
        end_3:
        ;
        end_4:
        ;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->mochtr_var_B << 16 | E->mochtr_var_A)) != 0)
        {
            E->mochtr_var_A = 0;
            E->mochtr_var_B = 0;
        }
        Mochtroid_Func_4(cur_enemy_index, addr_kMochtroid_Ilist_A745);
    }

    public static void Mochtroid_Func_2()  // 0xA3A88F
    {
        Enemy_Mochtroid* E = Get_Mochtroid(cur_enemy_index);
        int v2 = (E->mochtr_var_E & 6) >> 1;
        E->@base.x_pos += (ushort)g_word_A3A76D[v2];
        E->@base.y_pos += (ushort)g_word_A3A775[v2];
        E->mochtr_var_A = 0;
        E->mochtr_var_B = 0;
        E->mochtr_var_C = 0;
        E->mochtr_var_D = 0;
        if (E->mochtr_var_E-- == 1)
            E->mochtr_var_F = 0;
        Mochtroid_Func_4(cur_enemy_index, addr_kMochtroid_Ilist_A745);
    }

    public static void Mochtroid_Func_3()  // 0xA3A8C8
    {
        Enemy_Mochtroid* E = Get_Mochtroid(cur_enemy_index);
        ushort x_pos = E->@base.x_pos;
        if (x_pos == samus_x_pos)
        {
            E->mochtr_var_A = 0;
            E->mochtr_var_B = 0;
        }
        else if ((short)(x_pos - samus_x_pos) >= 0)
        {
            E->mochtr_var_A = 0;
            E->mochtr_var_B = 0xffff;
        }
        else
        {
            E->mochtr_var_A = 0;
            E->mochtr_var_B = 1;
        }
        Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->mochtr_var_B << 16 | E->mochtr_var_A));
        ushort y_pos = E->@base.y_pos;
        if (y_pos == samus_y_pos)
        {
            E->mochtr_var_C = 0;
            E->mochtr_var_D = 0;
        }
        else if ((short)(y_pos - samus_y_pos) >= 0)
        {
            E->mochtr_var_C = 0;
            E->mochtr_var_D = 0xffff;
        }
        else
        {
            E->mochtr_var_C = 0;
            E->mochtr_var_D = 1;
        }
        Enemy_MoveDown(cur_enemy_index, (int)((uint)E->mochtr_var_D << 16 | E->mochtr_var_C));
    }

    public static void Mochtroid_Func_4(ushort k, ushort a)  // 0xA3A93C
    {
        Enemy_Mochtroid* E = Get_Mochtroid(k);
        if (a != E->mochtr_var_01)
        {
            E->mochtr_var_01 = a;
            E->@base.current_instruction = a;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Mochtroid_Touch()  // 0xA3A953
    {
        Enemy_Mochtroid* E = null;
        E = Get_Mochtroid(cur_enemy_index);
        E->mochtr_var_F = 1;
        Mochtroid_Func_4(cur_enemy_index, addr_kMochtroid_Ilist_A759);
        ++E->mochtr_var_20;
        if (samus_contact_damage_index != 0)
            goto LABEL_7;
        if ((random_enemy_counter & 7) == 7 && !Sign16(samus_health - 30))
            QueueSfx3_Max6(0x2D);
        if (!!Sign16(E->mochtr_var_20 - Code(0xA3A98E, 80)))
            goto end_1;
        E->mochtr_var_20 = 0;
        LABEL_7:
        Enemy_NormalTouchAI_A3();
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        end_1:
        ;
    }

    public static void Mochtroid_Shot()  // 0xA3A9A8
    {
        Enemy_NormalShotAI_A3();
    }

    public static ushort* Sidehopper_Func_1(ushort k, ushort* jp)  // 0xA3AA68
    {
        QueueSfx2_Max3(*jp);
        return jp + 1;
    }

    public static ushort* Sidehopper_Instr_1(ushort k, ushort* jp)  // 0xA3AAFE
    {
        Get_Sidehopper(cur_enemy_index)->sideh_var_04 = 1;
        return jp;
    }

    public static void Sidehopper_Init()  // 0xA3AB09
    {
        random_number = 37;
        NextRandom();
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_03 = 0;
        E->sideh_var_04 = 0;
        E->sideh_var_05 = 0;
        ushort v2 = (ushort)(2 * get_EnemyDef_A2(E->@base.enemy_ptr)->field_2A);
        E->sideh_var_06 = v2;
        ushort v4;
        if (E->sideh_parameter_1 != 0)
            v4 = g_off_A3AACA[E->sideh_var_06 >> 1];
        else
            v4 = g_off_A3AAC2[E->sideh_var_06 >> 1];
        E->sideh_var_00 = v4;
        Sidehopper_Func_3();
        if (get_EnemyDef_A2(E->@base.enemy_ptr)->field_2A != 0)
            E->sideh_var_05 = 2;
        int v6 = E->sideh_var_05 >> 1;
        E->sideh_var_01 = Sidehopper_Func_2(g_word_A3AAEE[v6], g_word_A3AAE6[v6]);
        int v8 = E->sideh_var_05 >> 1;
        E->sideh_var_02 = Sidehopper_Func_2(g_word_A3AAFA[v8], g_word_A3AAF2[v8]);
        E->sideh_var_B = Low(Fn.Sidehopper_Func_4);
    }

    public static ushort Sidehopper_Func_2(ushort r22, ushort r24)  // 0xA3AB9D
    {
        ushort r18 = 0;
        ushort r20 = 0;
        do
        {
            r18 += r24;
            r20 += *(ushort*)((byte*)kCommonEnemySpeeds_Quadratic + 8 * r18 + 1);
        }
        while (Sign16(r20 - r22));
        return r18;
    }

    public static void Sidehopper_Func_3()  // 0xA3ABBB
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->@base.current_instruction = E->sideh_var_00;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void Sidehopper_Main()  // 0xA3ABCF
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        CallSidehopperFunc((uint)(E->sideh_var_B | 0xA30000));
    }

    public static void Sidehopper_Func_4(ushort k)  // 0xA3ABD6
    {
        ushort v1 = g_off_A3AAE2[NextRandom() & 1];
        Get_Sidehopper(k)->sideh_var_B = v1;
    }

    public static void Sidehopper_Func_5()  // 0xA3ABE6
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v1 = E->sideh_var_05 >> 1;
        E->sideh_var_E = g_word_A3AAE6[v1];
        E->sideh_var_D = g_word_A3AAEA[v1];
        E->sideh_var_C = E->sideh_var_01;
        E->sideh_var_B = Low(Fn.Sidehopper_Func_7);
        if (E->sideh_parameter_1 != 0)
            E->sideh_var_B = Low(Fn.Sidehopper_Func_8);
    }

    public static void Sidehopper_Func_6()  // 0xA3AC13
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v1 = E->sideh_var_05 >> 1;
        E->sideh_var_E = g_word_A3AAF2[v1];
        E->sideh_var_D = g_word_A3AAF6[v1];
        E->sideh_var_C = E->sideh_var_02;
        E->sideh_var_B = Low(Fn.Sidehopper_Func_7);
        if (E->sideh_parameter_1 != 0)
            E->sideh_var_B = Low(Fn.Sidehopper_Func_8);
    }

    public static void Sidehopper_Func_7()  // 0xA3AC40
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_B = Low(Fn.Sidehopper_Func_9);
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            E->sideh_var_B = Low(Fn.Sidehopper_Func_10);
    }

    public static void Sidehopper_Func_8()  // 0xA3AC56
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_B = Low(Fn.Sidehopper_Func_11);
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            E->sideh_var_B = Low(Fn.Sidehopper_Func_12);
    }

    public static void Sidehopper_Func_9()  // 0xA3AC6C
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_D = (ushort)-E->sideh_var_D;
        E->sideh_var_00 = g_off_A3AAD2[E->sideh_var_06 >> 1];
        Sidehopper_Func_3();
        E->sideh_var_B = Low(Fn.Sidehopper_Func_14);
    }

    public static void Sidehopper_Func_10()  // 0xA3AC8F
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_00 = g_off_A3AAD2[E->sideh_var_06 >> 1];
        Sidehopper_Func_3();
        E->sideh_var_B = Low(Fn.Sidehopper_Func_15);
    }

    public static void Sidehopper_Func_11()  // 0xA3ACA8
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_D = (ushort)-E->sideh_var_D;
        E->sideh_var_00 = g_off_A3AADA[E->sideh_var_06 >> 1];
        Sidehopper_Func_3();
        E->sideh_var_B = Low(Fn.Sidehopper_Func_16);
    }

    public static void Sidehopper_Func_12()  // 0xA3ACCB
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_00 = g_off_A3AADA[E->sideh_var_06 >> 1];
        Sidehopper_Func_3();
        E->sideh_var_B = Low(Fn.Sidehopper_Func_17);
    }

    public static void Sidehopper_Func_13()  // 0xA3ACE4
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        E->sideh_var_00 = g_off_A3AAC2[E->sideh_var_06 >> 1];
        if (E->sideh_parameter_1 != 0)
            E->sideh_var_00 = g_off_A3AACA[E->sideh_var_06 >> 1];
        Sidehopper_Func_3();
        E->sideh_var_B = Low(Fn.Sidehopper_Func_18);
    }

    public static void Sidehopper_Func_14()  // 0xA3AD0E
    {
        if (Get_Sidehopper(cur_enemy_index)->sideh_var_03 != 0)
            Sidehopper_Func_20();
        else
            Sidehopper_Func_19();
    }

    public static void Sidehopper_Func_15()  // 0xA3AD20
    {
        if (Get_Sidehopper(cur_enemy_index)->sideh_var_03 != 0)
            Sidehopper_Func_20();
        else
            Sidehopper_Func_19();
    }

    public static void Sidehopper_Func_16()  // 0xA3AD32
    {
        if (Get_Sidehopper(cur_enemy_index)->sideh_var_03 != 0)
            Sidehopper_Func_22();
        else
            Sidehopper_Func_21();
    }

    public static void Sidehopper_Func_17()  // 0xA3AD44
    {
        if (Get_Sidehopper(cur_enemy_index)->sideh_var_03 != 0)
            Sidehopper_Func_22();
        else
            Sidehopper_Func_21();
    }

    public static void Sidehopper_Func_18()  // 0xA3AD56
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        if (E->sideh_var_04 != 0)
        {
            E->sideh_var_04 = 0;
            E->sideh_var_B = Low(Fn.Sidehopper_Func_4);
        }
    }

    public static void CallSidehopperFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Sidehopper_Func_4: Sidehopper_Func_4(cur_enemy_index); return;
            case Fn.Sidehopper_Func_5: Sidehopper_Func_5(); return;
            case Fn.Sidehopper_Func_6: Sidehopper_Func_6(); return;
            case Fn.Sidehopper_Func_7: Sidehopper_Func_7(); return;
            case Fn.Sidehopper_Func_8: Sidehopper_Func_8(); return;
            case Fn.Sidehopper_Func_9: Sidehopper_Func_9(); return;
            case Fn.Sidehopper_Func_10: Sidehopper_Func_10(); return;
            case Fn.Sidehopper_Func_11: Sidehopper_Func_11(); return;
            case Fn.Sidehopper_Func_12: Sidehopper_Func_12(); return;
            case Fn.Sidehopper_Func_13: Sidehopper_Func_13(); return;
            case Fn.Sidehopper_Func_14: Sidehopper_Func_14(); return;
            case Fn.Sidehopper_Func_15: Sidehopper_Func_15(); return;
            case Fn.Sidehopper_Func_16: Sidehopper_Func_16(); return;
            case Fn.Sidehopper_Func_17: Sidehopper_Func_17(); return;
            case Fn.Sidehopper_Func_18: Sidehopper_Func_18(); return;
            default: Unreachable(); break;
        }
    }

    public static void Sidehopper_Func_19()  // 0xA3AD6D
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v2 = 8 * E->sideh_var_C >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v2 + 3] << 16 | kCommonEnemySpeeds_Quadratic[v2 + 2])) != 0)
        {
            E->sideh_var_D = (ushort)-E->sideh_var_D;
            E->sideh_var_03 = 1;
        }
        else if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->sideh_var_D << 16) != 0)
        {
            E->sideh_var_D = (ushort)-E->sideh_var_D;
            E->sideh_var_03 = 1;
        }
        else
        {
            short v3 = (short)(E->sideh_var_C - E->sideh_var_E);
            E->sideh_var_C = (ushort)v3;
            if (v3 < 0)
            {
                E->sideh_var_03 = 1;
                E->sideh_var_C = 0;
            }
        }
    }

    public static void Sidehopper_Func_20()  // 0xA3ADD4
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v2 = 8 * E->sideh_var_C >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v2 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v2])) != 0)
        {
            E->sideh_var_03 = 0;
            E->sideh_var_B = Low(Fn.Sidehopper_Func_13);
        }
        else
        {
            if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->sideh_var_D << 16) != 0)
                E->sideh_var_D = (ushort)-E->sideh_var_D;
            short v3 = (short)(E->sideh_var_E + E->sideh_var_C);
            if (!Sign16(v3 - 64))
                v3 = 64;
            E->sideh_var_C = (ushort)v3;
        }
    }

    public static void Sidehopper_Func_21()  // 0xA3AE27
    {
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v2 = 8 * E->sideh_var_C >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v2 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v2])) != 0)
        {
            E->sideh_var_D = (ushort)-E->sideh_var_D;
            E->sideh_var_03 = 1;
        }
        else if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->sideh_var_D << 16) != 0)
        {
            E->sideh_var_D = (ushort)-E->sideh_var_D;
            E->sideh_var_03 = 1;
        }
        else
        {
            short v3 = (short)(E->sideh_var_C - E->sideh_var_E);
            E->sideh_var_C = (ushort)v3;
            if (v3 < 0)
            {
                E->sideh_var_03 = 1;
                E->sideh_var_C = 0;
            }
        }
    }

    public static void Sidehopper_Func_22()  // 0xA3AE8E
    {
        short v3;
        Enemy_Sidehopper* E = Get_Sidehopper(cur_enemy_index);
        int v2 = 8 * E->sideh_var_C >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)kCommonEnemySpeeds_Quadratic[v2 + 3] << 16 | kCommonEnemySpeeds_Quadratic[v2 + 2])) != 0)
        {
            E->sideh_var_03 = 0;
            E->sideh_var_B = Low(Fn.Sidehopper_Func_13);
        }
        else
        {
            if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->sideh_var_D << 16) != 0)
                E->sideh_var_D = (ushort)-E->sideh_var_D;
            v3 = (short)(E->sideh_var_E + E->sideh_var_C);
            if (!Sign16(v3 - 64))
                v3 = 64;
            E->sideh_var_C = (ushort)v3;
        }
    }

    public static ushort* MaridiaRefillCandy_Instr_1(ushort k, ushort* jp)  // 0xA3B429
    {
        Get_MaridiaRefillCandy(cur_enemy_index)->mrcy_var_00 = 4;
        return jp;
    }

    public static ushort* MaridiaRefillCandy_Instr_2(ushort k, ushort* jp)  // 0xA3B434
    {
        Get_MaridiaRefillCandy(cur_enemy_index)->mrcy_var_00 = 8;
        return jp;
    }

    public static ushort* MaridiaRefillCandy_Instr_3(ushort k, ushort* jp)  // 0xA3B43F
    {
        Get_MaridiaRefillCandy(cur_enemy_index)->mrcy_var_00 = 12;
        return jp;
    }

    public static void MaridiaRefillCandy_Init()  // 0xA3B44A
    {
        Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(cur_enemy_index);
        E->mrcy_parameter_1 = Low(Fn.MaridiaRefillCandy_Func_1);
        E->mrcy_var_D = 0;
        E->mrcy_var_E = 0;
        E->mrcy_var_00 = 0;
        E->@base.current_instruction = addr_kMaridiaRefillCandy_Ilist_B3C1;
        E->@base.properties |= kEnemyProps_Invisible;
        E->mrcy_var_B = E->@base.x_pos;
        E->mrcy_var_C = E->@base.y_pos;
    }

    public static void CallMaridiaRefillCandyFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.MaridiaRefillCandy_Func_1: MaridiaRefillCandy_Func_1(); return;
            case Fn.MaridiaRefillCandy_Func_2: MaridiaRefillCandy_Func_2(k); return;
            case Fn.MaridiaRefillCandy_Func_3: MaridiaRefillCandy_Func_3(k); return;
            default: Unreachable(); break;
        }
    }

    public static void MaridiaRefillCandy_Main()  // 0xA3B47C
    {
        Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(cur_enemy_index);
        CallMaridiaRefillCandyFunc((uint)(E->mrcy_parameter_1 | 0xA30000), cur_enemy_index);
    }

    public static void MaridiaRefillCandy_Func_1()  // 0xA3B482
    {
        short v1;
        if (IsSamusWithinEnemy_X(cur_enemy_index, 0x80) != 0)
        {
            v1 = 1;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
                v1 = 3;
            Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(cur_enemy_index);
            E->mrcy_var_D = (ushort)v1;
            MaridiaRefillCandy_Func_4();
            E->mrcy_parameter_1 = Low(Fn.MaridiaRefillCandy_Func_2);
        }
    }

    public static void MaridiaRefillCandy_Func_2(ushort k)  // 0xA3B4A8
    {
        Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(k);
        E->@base.properties &= 0xfeff;
        if ((GetSamusEnemyDelta_Y(k) & 0x8000) != 0)
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0xffff8000u);
        else
        {
            --E->mrcy_var_D;
            MaridiaRefillCandy_Func_4();
            E->mrcy_var_F = 0;
            E->mrcy_parameter_1 = Low(Fn.MaridiaRefillCandy_Func_3);
        }
    }

    public static void MaridiaRefillCandy_Func_3(ushort k)  // 0xA3B4D6
    {
        Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(k);
        int v2 = E->mrcy_var_00 >> 1;
        int v = (int)((uint)g_word_A3B415[v2] << 16 | g_word_A3B415[v2 + 1]);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)(E->mrcy_var_D != 0 ? v : -v));
        if (CheckIfEnemyIsOnScreen() == 0)
        {
            MaridiaRefillCandy_Func_4();
            return;
        }
        E->@base.properties |= kEnemyProps_Invisible;
        E->@base.x_pos = E->mrcy_var_B;
        E->@base.y_pos = E->mrcy_var_C;
        E->mrcy_var_D = 0;
        MaridiaRefillCandy_Func_4();
        E->mrcy_parameter_1 = Low(Fn.MaridiaRefillCandy_Func_1);
    }

    public static void MaridiaRefillCandy_Func_4()  // 0xA3B537
    {
        Enemy_MaridiaRefillCandy* E = Get_MaridiaRefillCandy(cur_enemy_index);
        ushort mrcy_var_D = E->mrcy_var_D;
        if (mrcy_var_D != E->mrcy_var_E)
        {
            E->mrcy_var_E = mrcy_var_D;
            E->@base.current_instruction = g_off_A3B40D[mrcy_var_D];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void NorfairSlowFireball_Init()  // 0xA3B66F
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->parameter_2 = 6;
        v1->current_instruction = g_off_A3B667[v1->properties & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static ushort* Bang_Instr_1(ushort k, ushort* jp)  // 0xA3BA78
    {
        QueueSfx2_Max6(0x56);
        return jp;
    }

    public static ushort* Bang_Instr_2(ushort k, ushort* jp)  // 0xA3BAA8
    {
        Get_Bang(cur_enemy_index)->bang_var_22 = 1;
        return jp;
    }

    public static void Bang_Init()  // 0xA3BAB3
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        E->bang_var_B = E->@base.palette_index;
        E->@base.properties |= kEnemyProps_BlockPlasmaBeam;
        E->bang_var_F = Low(Fn.Bang_Func_6);
        E->bang_var_00 = 16;
        E->bang_var_01 = 0;
        E->bang_var_02 = 0;
        E->bang_var_20 = 0;
        E->bang_var_21 = 0;
        E->bang_var_22 = 0;
        E->bang_var_0B = g_word_A3BA84[(byte)E->bang_parameter_2];
        int v1 = 2 * (byte)(E->bang_parameter_2 >> 8);
        ushort v2 = g_word_A3BC6A[v1];
        E->bang_var_0C = v2;
        E->bang_var_0D = v2;
        E->bang_var_0E = g_word_A3BC6A[v1 + 1];
        if (E->@base.current_instruction == 0)
            E->bang_var_F = Low(Fn.Bang_Func_7);
        E->@base.current_instruction = addr_kBang_Ilist_B75E;
    }

    public static void Bang_Main()  // 0xA3BB25
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        CallBang((uint)(E->bang_parameter_1 | 0xA30000));
    }

    public static void Bang_Func_1()  // 0xA3BB2B
    {
        ushort v0 = (ushort)(Get_Bang(cur_enemy_index + 64)->bang_var_20 + 10);
        Get_Bang(cur_enemy_index)->bang_var_20 = v0;
        Bang_Func_18();
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        E->@base.properties |= kEnemyProps_Tangible;
    }

    public static void Bang_Func_2()  // 0xA3BB4A
    {
        ushort v0 = (ushort)(Get_Bang(cur_enemy_index + 1984)->bang_var_00 + 20);
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        E->bang_var_20 = v0;
        Bang_Func_18();
        E->@base.properties |= kEnemyProps_Tangible;
    }

    public static void Bang_Func_3()  // 0xA3BB66
    {
        short bang_var_B;
        Bang_Func_5();
        Enemy_Bang* E0 = Get_Bang(cur_enemy_index);
        ushort x_pos = E0->@base.x_pos;
        int v3 = cur_enemy_index >> 1;
        enemy_drawing_queue[v3 + 91] = x_pos;
        Enemy_Bang* E1 = Get_Bang(cur_enemy_index + 64);
        E1->@base.x_pos = x_pos;
        ushort y_pos = E0->@base.y_pos;
        enemy_drawing_queue[v3 + 93] = y_pos;
        E1->@base.y_pos = y_pos;
        bang_var_B = (short)E0->bang_var_B;
        if ((E0->bang_var_20 & 1) != 0)
            bang_var_B = 3072;
        E0->@base.palette_index = (ushort)bang_var_B;
        Bang_Func_18();
        if (E0->bang_var_22 != 0)
        {
            E0->bang_var_22 = 0;
            if (E0->bang_var_20 == 9)
            {
                E0->@base.invincibility_timer = 16;
                E0->@base.properties |= kEnemyProps_Tangible;
                ushort v7 = DetermineDirectionOfSamusFromEnemy();
                ushort v8 = Bang_Func_4(v7);
                EnemyDeathAnimation(cur_enemy_index, v8);
                ushort v9 = cur_enemy_index;
                Enemy_Bang* E = Get_Bang(cur_enemy_index + 64);
                E->@base.properties |= 0x200;
                enemy_drawing_queue[(v9 >> 1) + 97] |= 0x200;
            }
            else
            {
                ++E0->bang_var_20;
                Bang_Func_18();
            }
        }
    }

    public static ushort Bang_Func_4(ushort a)  // 0xA3BBEB
    {
        int i;
        if (!Sign16(projectile_counter - 5))
            return 1;
        for (i = 0; projectile_damage[i >> 1] != 0; i += 2)
        { }
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        int v3 = i >> 1;
        projectile_x_pos[v3] = E->@base.x_pos;
        projectile_y_pos[v3] = E->@base.y_pos;
        projectile_dir[v3] = a;
        projectile_type[v3] = (ushort)(equipped_beams & 0xF | 0x10);
        ++projectile_counter;
        ProjectileReflection((ushort)i);
        projectile_damage[v3] = E->bang_var_E;
        QueueSfx1_Max6(g_word_A3BC4A[projectile_type[v3] & 0xF]);
        return 0;
    }

    public static void Bang_Func_5()  // 0xA3BC9E
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->bang_var_F | 0xA30000));
    }

    public static void Bang_Func_6(ushort k)  // 0xA3BCA5
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        ushort v1 = (ushort)(E->bang_var_00 - 1);
        E->bang_var_00 = v1;
        if (v1 == 0)
        {
            E->bang_var_00 = 16;
            E->bang_var_F = Low(Fn.Bang_Func_8);
        }
    }

    public static void Bang_Func_7(ushort k)  // 0xA3BCC1
    {
    }

    public static void Bang_Func_8(ushort k)  // 0xA3BCC5
    {
        byte v1 = (byte)(CalculateAngleOfSamusFromEnemy(cur_enemy_index) - 64);
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        E->bang_var_01 = v1;
        E->bang_var_F = Low(Fn.Bang_Func_10);
        E->bang_var_07 = 0;
        E->bang_var_08 = 0;
        E->bang_var_09 = 0;
        E->bang_var_0A = 0;
    }

    public static void Bang_Func_9()  // 0xA3BCF1
    {
        byte v1 = (byte)(CalculateAngleOfSamusFromEnemy(cur_enemy_index) - 64);
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        E->bang_var_02 = v1;
        ushort v3 = SignExtend8((ushort)(v1 - E->bang_var_01));
        ushort v4 = Abs16(v3);
        if (!Sign16(v4 - 48))
            E->bang_var_F = Low(Fn.Bang_Func_11);
    }

    public static void Bang_Func_10(ushort k)  // 0xA3BD1C
    {
        Bang_Func_14();
        Bang_Func_15();
        Bang_Func_12();
        Bang_Func_9();
    }

    public static void Bang_Func_11(ushort k)  // 0xA3BD2C
    {
        Bang_Func_14();
        Bang_Func_15();
        Bang_Func_13();
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        if (E->bang_var_0A != 0 || (short)E->bang_var_09 <= 0)
            E->bang_var_F = Low(Fn.Bang_Func_6);
    }

    public static void Bang_Func_12()  // 0xA3BD4F
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        short v1 = (short)(E->bang_var_0C - 1);
        E->bang_var_0C = (ushort)v1;
        if (v1 < 0)
        {
            E->bang_var_0C = E->bang_var_0D;
            if ((short)(E->bang_var_0A - E->bang_var_0B) < 0)
            {
                E->bang_var_09 += 22;
                E->bang_var_0A += E->bang_var_09;
            }
        }
    }

    public static void Bang_Func_13()  // 0xA3BD89
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        short v1 = (short)(E->bang_var_0C - 1);
        E->bang_var_0C = (ushort)v1;
        if (v1 < 0)
        {
            E->bang_var_0C = E->bang_var_0E;
            E->bang_var_09 -= 22;
            E->bang_var_0A -= E->bang_var_09;
        }
    }

    public static void Bang_Func_14()  // 0xA3BDB9
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        ushort r18 = kSine16bit[(byte)(E->bang_var_01 + 64)];
        if ((r18 & 0x8000) != 0)
            E->bang_var_07 = 1;
        uint t = (uint)((Abs16(r18) >> 8) * E->bang_var_0A);
        if (E->bang_var_07 != 0)
            t = (uint)-(int)t;
        t = t + E->@base.x_subpos;
        E->@base.x_subpos = (ushort)t;
        E->@base.x_pos = (ushort)(t >> 16);
    }

    public static void Bang_Func_15()  // 0xA3BE1C
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        ushort r18 = kSine16bit[(byte)E->bang_var_01];
        if ((r18 & 0x8000) != 0)
            E->bang_var_08 = 1;
        uint t = (uint)((Abs16(r18) >> 8) * E->bang_var_0A);
        if (E->bang_var_08 != 0)
            t = (uint)-(int)t;
        t = t + E->@base.y_subpos;
        E->@base.y_subpos = (ushort)t;
        E->@base.y_pos = (ushort)(t >> 16);
    }

    public static void Bang_Func_18()  // 0xA3BEDA
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        ushort bang_var_20 = E->bang_var_20;
        if (bang_var_20 != E->bang_var_21)
        {
            E->bang_var_21 = bang_var_20;
            E->@base.current_instruction = g_off_A3B722[bang_var_20];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Bang_Shot()  // 0xA3BEFD
    {
        Enemy_Bang* E = Get_Bang(cur_enemy_index);
        if (E->bang_var_F != 0xBCC1)
        {
            E->bang_var_01 = g_word_A3BA94[projectile_dir[collision_detection_index] & 0xF];
            E->bang_var_F = Low(Fn.Bang_Func_11);
            E->bang_var_07 = 0;
            E->bang_var_08 = 0;
            E->bang_var_09 = 256;
            E->bang_var_0A = 1536;
        }
        if (E->bang_var_20 != 9)
        {
            ++E->bang_var_20;
            Bang_Func_18();
            int v1 = collision_detection_index;
            E->bang_var_E += projectile_damage[v1];
            projectile_dir[v1] |= 0x10;
            if (E->bang_var_20 == 9)
                E->bang_var_D = 1;
        }
    }

    public static ushort* Skree_Instr_1(ushort k, ushort* jp)  // 0xA3C6A4
    {
        Get_Skree(cur_enemy_index)->skree_var_E = 1;
        return jp;
    }

    public static void Skree_Init()  // 0xA3C6AE
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        E->skree_var_C = 0;
        E->skree_var_D = 0;
        E->skree_var_E = 0;
        E->@base.current_instruction = addr_kSkree_Ilist_C65E;
        E->skree_var_B = Low(Fn.Skree_Func_1);
    }

    public static void CallSkreeFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Skree_Func_1: Skree_Func_1(); return;
            case Fn.Skree_Func_2: Skree_Func_2(cur_enemy_index); return;
            case Fn.Skree_Func_3: Skree_Func_3(); return;
            case Fn.Skree_Func_4: Skree_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void Skree_Main()  // 0xA3C6C7
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        CallSkreeFunc((uint)(E->skree_var_B | 0xA30000));
    }

    public static void Skree_Func_1()  // 0xA3C6D5
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        if (abs16((ushort)(E->@base.x_pos - samus_x_pos)) < Code(0xA3C6E5, 0x30))
        {
            ++E->skree_var_C;
            Skree_Func_5();
            E->skree_var_B = Low(Fn.Skree_Func_2);
        }
    }

    public static void Skree_Func_2(ushort k)  // 0xA3C6F7
    {
        Enemy_Skree* E = Get_Skree(k);
        if (E->skree_var_E != 0)
        {
            E->skree_var_E = 0;
            ++E->skree_var_C;
            Skree_Func_5();
            E->skree_var_B = Low(Fn.Skree_Func_3);
            QueueSfx2_Max6(Code(0xA3C70E, 0x5B));
        }
    }

    public static void Skree_Func_3()  // 0xA3C716
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        E->skree_var_A = 21;
        ushort v1 = (ushort)(E->@base.properties | 3);
        E->@base.properties = v1;
        if ((EnemyFunc_BF8A(cur_enemy_index, v1, 0x60000) & 1) != 0)
        {
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->skree_var_B = Low(Fn.Skree_Func_4);
            QueueSfx2_Max6(Code(0xA3C777, 0x5C));
        }
        else
        {
            E->@base.y_pos += 6;
            E->@base.x_pos += (ushort)((short)(E->@base.x_pos - samus_x_pos) >= 0 ? (short)Code(0xA3C753, 65535) : 1);
        }
    }

    public static void Skree_Func_4()  // 0xA3C77F
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        if (E->skree_var_A-- == 1)
        {
            gEnemySpawnData(cur_enemy_index)->vram_tiles_index = (ushort)(E->@base.vram_tiles_index | E->@base.palette_index);
            E->@base.palette_index = 2560;
            E->@base.vram_tiles_index = 0;
            E->@base.properties |= kEnemyProps_Deleted;
        }
        else
        {
            if (E->skree_var_A == 8)
            {
                ushort v2 = cur_enemy_index;
                SpawnEprojWithGfx(8, cur_enemy_index, addr_stru_868BC2);
                SpawnEprojWithGfx(0, v2, addr_stru_868BD0);
                SpawnEprojWithGfx(0, v2, addr_stru_868BDE);
                SpawnEprojWithGfx(0, v2, addr_stru_868BEC);
            }
            ++E->@base.y_pos;
        }
    }

    public static void Skree_Func_5()  // 0xA3C7D5
    {
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        ushort skree_var_C = E->skree_var_C;
        if (skree_var_C != E->skree_var_D)
        {
            E->skree_var_D = skree_var_C;
            E->@base.current_instruction = g_off_A3C69C[skree_var_C];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Skree_Shot()  // 0xA3C7F5
    {
        Enemy_NormalShotAI_SkipSomeParts_A3();
        Enemy_Skree* E = Get_Skree(cur_enemy_index);
        if (E->@base.health == 0)
        {
            ushort v1 = cur_enemy_index;
            SpawnEprojWithGfx(E->skree_var_A, cur_enemy_index, addr_stru_868BC2);
            SpawnEprojWithGfx(0, v1, addr_stru_868BD0);
            SpawnEprojWithGfx(0, v1, addr_stru_868BDE);
            SpawnEprojWithGfx(0, v1, addr_stru_868BEC);
            ushort v5 = 2;
            if ((projectile_type[collision_detection_index] & 0xF00) != 512)
                v5 = 0;
            EnemyDeathAnimation((ushort)(2 * collision_detection_index), v5);
        }
    }

    public static ushort* MaridiaSnail_Instr_1(ushort k, ushort* jp)  // 0xA3CC36
    {
        Get_MaridiaSnail(k)->msl_var_F = *jp;
        return jp + 1;
    }

    public static ushort* MaridiaSnail_Instr_2(ushort k, ushort* jp)  // 0xA3CC3F
    {
        Get_MaridiaSnail(k)->msl_var_D = *jp;
        return jp + 1;
    }

    public static ushort* MaridiaSnail_Instr_4(ushort k, ushort* jp)  // 0xA3CC48
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->msl_var_07 = jp[0];
        E->msl_var_C = *(ushort*)((byte*)&g_stru_A3CD42[0].field_6 + 8 * E->msl_var_07);
        return jp + 1;
    }

    public static ushort* MaridiaSnail_Instr_3(ushort k, ushort* jp)  // 0xA3CC5F
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->@base.x_pos += jp[0];
        E->@base.y_pos += jp[1];
        return jp + 2;
    }

    public static ushort* MaridiaSnail_Instr_5(ushort k, ushort* jp)  // 0xA3CC78
    {
        if (Get_MaridiaSnail(k)->msl_var_08 == 2 || (NextRandom() & 1) != 0)
            jp -= 3;
        return jp;
    }

    public static void MaridiaSnail_Init()  // 0xA3CDE2
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(cur_enemy_index);
        E->msl_var_F = Low(Fn.nullsub_215);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A3;
        E->@base.instruction_timer = 1;
        ushort current_instruction = E->@base.current_instruction;
        E->@base.current_instruction = g_stru_A3CD42[current_instruction].field_0;
        E->@base.properties |= g_stru_A3CD42[current_instruction].field_2;
        E->msl_var_D = g_stru_A3CD42[current_instruction].field_4;
        E->msl_var_C = g_stru_A3CD42[current_instruction].field_6;
        E->msl_var_08 = 0;
        E->msl_var_06 = E->msl_parameter_1;
        MaridiaSnail_Func_2(cur_enemy_index, (ushort)(current_instruction * 8));
    }

    public static void MaridiaSnail_Func_2(ushort k, ushort j)  // 0xA3CE27
    {
        int v2 = j >> 1;
        ushort r18 = g_word_A3CD82[v2];
        ushort r20 = g_word_A3CD82[v2 + 1];
        ushort r22 = g_word_A3CD82[v2 + 2];
        ushort r24 = g_word_A3CD82[v2 + 3];
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->msl_var_A = (ushort)(r20 + (r18 ^ g_word_A3CCA2[E->msl_parameter_1]));
        E->msl_var_B = (ushort)(r24 + (r22 ^ g_word_A3CCA2[E->msl_parameter_1]));
    }

    public static void MaridiaSnail_Func_3(ushort k)  // 0xA3CE57
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->msl_var_F = g_off_A3CDD2[E->msl_var_07];
    }

    public static void MaridiaSnail_Main()  // 0xA3CE64
    {
        MaridiaSnail_Func_4(cur_enemy_index);
        MaridiaSnail_Func_5(cur_enemy_index);
        MaridiaSnail_Func_6(cur_enemy_index);
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->msl_var_F | 0xA30000));
    }

    public static void MaridiaSnail_Func_4(ushort k)  // 0xA3CE73
    {
        ushort msl_var_08 = Get_MaridiaSnail(k)->msl_var_08;
        if (msl_var_08 != 3 && msl_var_08 != 4 && msl_var_08 != 5 && earthquake_timer == 30 && earthquake_type == 20)
            MaridiaSnail_Func_14(k);
    }

    public static void MaridiaSnail_Func_5(ushort k)  // 0xA3CE9A
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        ushort msl_var_08 = E->msl_var_08;
        if (msl_var_08 != 1 && msl_var_08 != 3 && msl_var_08 != 4 && msl_var_08 != 5)
        {
            if (!Sign16(E->@base.y_pos - samus_y_pos + 96))
            {
                if ((short)(E->@base.x_pos - samus_x_pos) < 0)
                {
                    if (samus_pose_x_dir != 4)
                        goto LABEL_14;
                }
                else if (samus_pose_x_dir != 8)
                    goto LABEL_14;
                if (E->msl_var_08 == 2)
                    return;
                if (E->msl_var_D != Low(Fn.nullsub_215))
                {
                    E->@base.current_instruction = E->msl_var_D;
                    E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A3;
                    E->@base.instruction_timer = 1;
                    E->@base.timer = 0;
                    E->msl_var_08 = 2;
                    return;
                }
            }
        LABEL_14:
            E->msl_var_08 = 0;
        }
    }

    public static void MaridiaSnail_Func_6(ushort k)  // 0xA3CF11
    {
        Enemy_MaridiaSnail* E = null;
        ushort msl_var_08 = 0;
        E = Get_MaridiaSnail(k);
        if (E->msl_var_F == Low(Fn.MaridiaSnail_Func_15))
            goto LABEL_11;
        if (!(E->msl_var_08 == 1))
            goto end_1;
        if (samus_has_momentum_flag != 0 || E->msl_var_F != Low(Fn.nullsub_215))
            goto LABEL_11;
        LABEL_10:
        E->@base.properties |= 0x8000;
        return;
        end_1:
        ;
        if (samus_has_momentum_flag == 0)
        {
            msl_var_08 = E->msl_var_08;
            if (msl_var_08 == 2 || msl_var_08 != 3 && msl_var_08 != 5)
                goto LABEL_10;
        }
        LABEL_11:
        E->@base.properties &= 0x7FFF;
    }

    public static uint Shift8AddMagn(short a, int s)
    {
        int r = a << 8;
        r += r < 0 ? -(s << 16) : s << 16;
        return (uint)r;
    }

    public static void MaridiaSnail_Func_7(ushort k)  // 0xA3CF60
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (E->msl_var_07 >= 4)
        {
            if (EnemyFunc_BC76(k, (int)Shift8AddMagn((short)E->msl_var_B, 7)) != 0)
                return;
        }
        else if (EnemyFunc_BBBF(k, (int)Shift8AddMagn((short)E->msl_var_A, 7)) != 0)
            return;
        MaridiaSnail_Func_14(k);
    }

    public static void MaridiaSnail_Func_9(ushort k)  // 0xA3CFA6
    {
        ushort v1 = (ushort)(Get_MaridiaSnail(k)->msl_var_05 != 0 ? addr_stru_A3CD22 : addr_stru_A3CCE2);
        MaridiaSnail_D07E(k, RomPtr(0xA3, v1));
    }

    public static void MaridiaSnail_CFB7(ushort k)  // 0xA3CFB7
    {
        MaridiaSnail_D002(k, RomPtr(0xA3, addr_stru_A3CCEA));
    }

    public static void MaridiaSnail_CFBD(ushort k)  // 0xA3CFBD
    {
        ushort v1 = (ushort)(Get_MaridiaSnail(k)->msl_var_05 != 0 ? addr_stru_A3CD2A : addr_stru_A3CCF2);
        MaridiaSnail_D07E(k, RomPtr(0xA3, v1));
    }

    public static void MaridiaSnail_CFCE(ushort k)  // 0xA3CFCE
    {
        MaridiaSnail_D002(k, RomPtr(0xA3, addr_stru_A3CCFA));
    }

    public static void MaridiaSnail_CFD4(ushort k)  // 0xA3CFD4
    {
        ushort v1 = (ushort)(Get_MaridiaSnail(k)->msl_var_05 != 0 ? addr_stru_A3CD32 : addr_stru_A3CD02);
        MaridiaSnail_D07E(k, RomPtr(0xA3, v1));
    }

    public static void MaridiaSnail_CFE5(ushort k)  // 0xA3CFE5
    {
        MaridiaSnail_D002(k, RomPtr(0xA3, addr_stru_A3CD0A));
    }

    public static void MaridiaSnail_CFEB(ushort k)  // 0xA3CFEB
    {
        ushort v1;
        if (Get_MaridiaSnail(k)->msl_var_05 != 0)
            v1 = addr_stru_A3CD3A;
        else
            v1 = addr_stru_A3CD12;
        MaridiaSnail_D07E(k, RomPtr(0xA3, v1));
    }

    public static void MaridiaSnail_CFFC(ushort k)  // 0xA3CFFC
    {
        MaridiaSnail_D002(k, RomPtr(0xA3, addr_stru_A3CD1A));
    }

    public static void MaridiaSnail_D002(ushort k, byte* j)  // 0xA3D002
    {
        MaridiaSnail_Func_10(k, j);
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        byte rv = Enemy_MoveRight_ProcessSlopes(k, (int)Shift8AddMagn((short)E->msl_var_A, 1));
        MaridiaSnail_Func_11(k, j);
        if (rv != 0)
        {
            E->msl_var_E = 0;
            byte carry = EnemyFunc_C8AD(k);
            MaridiaSnail_Func_12(k, carry);
            if (Enemy_MoveDown(k, (short)E->msl_var_B << 8) != 0)
            {
                E->msl_var_A = (ushort)-E->msl_var_A;
                MaridiaSnail_Func_13(k, Word(j + 6));
            }
        }
        else
        {
            ushort v7 = (ushort)(E->msl_var_E + 1);
            E->msl_var_E = v7;
            if (Sign16(v7 - 4))
            {
                E->msl_var_B = (ushort)-E->msl_var_B;
                MaridiaSnail_Func_13(k, Word(j + 4));
            }
            else
                MaridiaSnail_Func_14(k);
        }
    }

    public static void MaridiaSnail_D07E(ushort k, byte* j)  // 0xA3D07E
    {
        MaridiaSnail_Func_10(k, j);
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        byte rv = Enemy_MoveDown(k, (int)Shift8AddMagn((short)E->msl_var_B, 1));
        MaridiaSnail_Func_11(k, j);
        if (rv != 0)
        {
            E->msl_var_E = 0;
            if (Enemy_MoveRight_ProcessSlopes(k, (short)E->msl_var_A << 8) != 0)
            {
                E->msl_var_B = (ushort)-E->msl_var_B;
                MaridiaSnail_Func_13(k, Word(j + 6));
            }
            else
            {
                byte carry = EnemyFunc_C8AD(k);
                MaridiaSnail_Func_12(k, carry);
            }
        }
        else
        {
            ushort v7 = (ushort)(E->msl_var_E + 1);
            E->msl_var_E = v7;
            if (Sign16(v7 - 4))
            {
                E->msl_var_A = (ushort)-E->msl_var_A;
                MaridiaSnail_Func_13(k, Word(j + 4));
            }
            else
                MaridiaSnail_Func_14(k);
        }
    }

    public static void MaridiaSnail_Func_10(ushort k, byte* j)  // 0xA3D0F8
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->@base.x_pos += Word(j);
        E->@base.y_pos += Word(j + 2);
    }

    public static void MaridiaSnail_Func_11(ushort k, byte* j)  // 0xA3D10D
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->@base.x_pos -= Word(j);
        E->@base.y_pos -= Word(j + 2);
    }

    public static void MaridiaSnail_Func_12(ushort k, ushort carry)  // 0xA3D124
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (carry == 0)
        {
            if ((ushort)(E->msl_var_04 + 1) >= 0x10)
                E->msl_var_05 = 0;
            else
                ++E->msl_var_04;
        }
        else
        {
            E->msl_var_05 = 1;
            E->msl_var_04 = 0;
        }
    }

    public static void MaridiaSnail_Func_13(ushort k, ushort a)  // 0xA3D14C
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->@base.current_instruction = a;
        E->@base.instruction_timer = 1;
        E->msl_var_05 = 1;
        E->msl_var_04 = 0;
    }

    public static void MaridiaSnail_Func_14(ushort k)  // 0xA3D164
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (E->msl_var_08 != 3)
        {
            E->msl_var_08 = 3;
            E->msl_var_F = Low(Fn.MaridiaSnail_Func_15);
            int v2 = 2 * E->msl_var_C;
            E->@base.current_instruction = g_off_A3D1AB[v2];
            E->msl_var_D = g_off_A3D1AB[v2 + 1];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->msl_var_02 = 0;
            E->msl_var_03 = 0;
            E->msl_var_00 = 0;
            E->msl_var_01 = 0;
        }
    }

    public static void MaridiaSnail_Func_15(ushort k)  // 0xA3D1B3
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (E->msl_var_08 != 3)
            if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->msl_var_03 << 16 | E->msl_var_02)) != 0)
            {
                E->msl_var_02 = (ushort)-E->msl_var_02;
                E->msl_var_03 = (ushort)-E->msl_var_03;
                E->msl_var_20 = 1;
                QueueSfx2_Max3(0x70);
            }
            else
            {
                uint delta;
                if ((E->msl_var_03 & 0x8000) != 0)
                    delta = 4096;
                else
                    delta = 0xfffff000u;
                uint t = ((uint)E->msl_var_03 << 16 | E->msl_var_02) + delta;
                E->msl_var_02 = (ushort)t;
                if (t >> 16 != 0)
                    E->msl_var_03 = (ushort)(t >> 16);
            }
        if (Enemy_MoveDown(k, (int)((uint)E->msl_var_01 << 16 | E->msl_var_00)) != 0)
        {
            short msl_var_01 = (short)E->msl_var_01;
            if (msl_var_01 >= 0 && Sign16(msl_var_01 - 3))
            {
                E->msl_var_03 = 0;
                E->msl_var_02 = 0;
                E->msl_var_01 = 0;
                E->msl_var_00 = 0;
                E->msl_var_E = 0;
                E->msl_var_04 = 0;
                E->msl_var_05 = 1;
                if (E->msl_var_08 == 3)
                    E->msl_var_08 = 0;
                else
                {
                    E->msl_var_08 = 1;
                    E->msl_parameter_1 = 8;
                    MaridiaSnail_Func_18(k);
                    MaridiaSnail_Func_16(k);
                }
                E->@base.properties = (ushort)(E->msl_var_C | E->@base.properties & -4);
                StoneZoomer_E67A(k);
                E->msl_var_F = Low(Fn.nullsub_215);
                E->@base.current_instruction = E->msl_var_D;
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
            }
            else
            {
                E->msl_var_00 = (ushort)-E->msl_var_00;
                E->msl_var_01 = (ushort)-E->msl_var_01;
                E->msl_var_20 = 0;
            }
        }
        else
        {
            uint t = ((uint)E->msl_var_01 << 16 | E->msl_var_00) + 0x2000;
            E->msl_var_00 = (ushort)t;
            if (Sign16((int)((t >> 16) - 4)))
                E->msl_var_01 = (ushort)(t >> 16);
        }
    }

    public static void MaridiaSnail_Func_16(ushort k)  // 0xA3D2FA
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        int v2 = (ushort)(4 * E->msl_var_C) >> 1;
        E->@base.current_instruction = g_off_A3D30D[v2];
        E->msl_var_D = g_off_A3D30D[v2 + 1];
    }

    public static byte MaridiaSnail_Func_18(ushort k)  // 0xA3D33E
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (E->msl_var_C != 0)
            return (byte)(E->@base.x_pos >= samus_x_pos ? MaridiaSnail_Func_19(k) : 0);
        else
            return (byte)(E->@base.x_pos < samus_x_pos ? MaridiaSnail_Func_19(k) : 0);
    }

    public static byte MaridiaSnail_Func_19(ushort k)  // 0xA3D356
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        if (E->msl_var_08 == 2 || E->msl_var_F == 0xCF5F)
            return 0;
        ushort v2 = g_word_A3CDC2[E->msl_var_07];
        E->msl_var_07 = v2;
        E->@base.current_instruction = *(ushort*)((byte*)&g_stru_A3CD42[0].field_0 + 8 * v2);
        E->@base.properties = (ushort)(*(ushort*)((byte*)&g_stru_A3CD42[0].field_2 + 8 * v2) | E->@base.properties & -4);
        E->msl_var_D = *(ushort*)((byte*)&g_stru_A3CD42[0].field_4 + 8 * v2);
        E->msl_var_C = *(ushort*)((byte*)&g_stru_A3CD42[0].field_6 + 8 * v2);
        MaridiaSnail_Func_2(k, (ushort)(8 * v2));
        MaridiaSnail_Func_3(k);
        E->msl_var_05 = 1;
        E->msl_var_04 = 0;
        return 1;
    }

    public static void MaridiaSnail_Touch()  // 0xA3D3B0
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(cur_enemy_index);
        if ((E->msl_var_08 != 1 || E->msl_var_F == 0xCF5F || (MaridiaSnail_Func_20(cur_enemy_index) & 1) == 0) && (E->msl_var_F == 0xD1B3 || samus_has_momentum_flag != 0))
        {
            MaridiaSnail_Func_22(cur_enemy_index);
            if (E->msl_var_F == 0xD1B3)
                QueueSfx2_Max3(0x70);
        }
        else if (E->msl_var_F != 0xCF5F && E->msl_var_08 != 4 && E->msl_var_08 != 3)
        {
            Enemy_NormalTouchAI_A3();
            E->msl_parameter_1 = E->msl_var_06;
            if (E->msl_var_08 != 0)
                MaridiaSnail_Func_19(cur_enemy_index);
            E->msl_var_08 = 0;
        }
    }

    public static byte MaridiaSnail_Func_20(ushort k)  // 0xA3D421
    {
        ushort r20 = (ushort)(Get_MaridiaSnail(k)->msl_var_C & 1);
        if ((ushort)(joypad1_lastkeys & 0x300) >> 8 == 1)
        {
            if (r20 != 0)
                return 0;
        }
        else if (r20 == 0)
            return 0;
        return 1;
    }

    public static void MaridiaSnail_Shot()  // 0xA3D469
    {
        ushort v0 = (ushort)(projectile_type[collision_detection_index] & 0xFF00);
        if (v0 == 768 || v0 == 1280)
            Enemy_NormalShotAI_A3();
        else
        {
            ushort msl_var_08 = Get_MaridiaSnail(cur_enemy_index)->msl_var_08;
            if (msl_var_08 != 3 && msl_var_08 != 4)
                MaridiaSnail_Func_23(cur_enemy_index);
            QueueSfx2_Max3(0x70);
        }
    }

    public static void MaridiaSnail_Func_22(ushort k)  // 0xA3D49F
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->msl_var_08 = 4;
        E->msl_var_F = Low(Fn.MaridiaSnail_Func_15);
        int v2 = (ushort)(4 * E->msl_var_C) >> 1;
        E->@base.current_instruction = g_off_A3D50F[v2];
        E->msl_var_D = g_off_A3D50F[v2 + 1];
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->msl_var_02 = absolute_moved_last_frame_x_fract;
        ushort v3 = absolute_moved_last_frame_x;
        E->msl_var_03 = absolute_moved_last_frame_x;
        if (v3 >= 0x10)
            v3 = 15;
        int v4 = (ushort)(4 * v3) >> 1;
        E->msl_var_00 = g_word_A3D517[v4];
        E->msl_var_01 = g_word_A3D517[v4 + 1];
        if ((samus_pose_x_dir & 4) != 0)
        {
            E->msl_var_02 = (ushort)-E->msl_var_02;
            E->msl_var_03 = (ushort)-E->msl_var_03;
        }
    }

    public static void MaridiaSnail_Func_23(ushort k)  // 0xA3D557
    {
        Enemy_MaridiaSnail* E = Get_MaridiaSnail(k);
        E->msl_var_08 = 5;
        E->msl_var_F = Low(Fn.MaridiaSnail_Func_15);
        int v2 = (ushort)(4 * E->msl_var_C) >> 1;
        E->@base.current_instruction = g_off_A3D5A4[v2];
        E->msl_var_D = g_off_A3D5A4[v2 + 1];
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->msl_var_01 = 0xffff;
        E->msl_var_03 = (ushort)(samus_pose_x_dir == 4 ? -1 : 1);
    }

    public static void Reflec_Func_1()  // 0xA3DB0C
    {
        if (door_transition_flag_enemies == 0 && --variables_for_enemy_graphics_drawn_hook[2] == 0)
        {
            variables_for_enemy_graphics_drawn_hook[2] = 16;
            ushort v0 = variables_for_enemy_graphics_drawn_hook[0];
            ushort v1 = (ushort)(8 * variables_for_enemy_graphics_drawn_hook[1]);
            int n = 4;
            do
            {
                palette_buffer[(v0 >> 1) + 137] = g_word_A3DABC[v1 >> 1];
                v1 += 2;
                v0 += 2;
            }
            while (--n != 0);
            variables_for_enemy_graphics_drawn_hook[1] = (ushort)((byte)variables_for_enemy_graphics_drawn_hook[1] + 1 & 7);
        }
    }

    public static ushort* Reflec_Instr_1(ushort k, ushort* jp)  // 0xA3DBC8
    {
        Get_Reflec(k)->reflec_parameter_2 = jp[0];
        return jp + 1;
    }

    public static void Reflec_Init()  // 0xA3DBD3
    {
        Enemy_Reflec* E = Get_Reflec(cur_enemy_index);
        E->@base.properties |= kEnemyProps_BlockPlasmaBeam;
        E->@base.current_instruction = g_off_A3DC0B[E->reflec_parameter_1];
        enemy_gfx_drawn_hook.addr = Low(Fn.Reflec_Func_1);
        *(ushort*)Ptr(ref enemy_gfx_drawn_hook.bank) = 163;
        variables_for_enemy_graphics_drawn_hook[0] = (ushort)((16 * E->@base.palette_index & 0xFF00) >> 8);
        variables_for_enemy_graphics_drawn_hook[2] = 16;
    }

    public static void Reflec_Shot()
    {
        ushort v0 = (ushort)(2 * collision_detection_index);
        Enemy_Reflec* EK = Get_Reflec(cur_enemy_index);
        EK->@base.invincibility_timer = 10;
        ushort v2 = (ushort)(32 * EK->reflec_parameter_2 + 2 * (projectile_dir[v0 >> 1] & 0xF));
        ushort varE32 = v2;
        int v3 = v2 >> 1;
        if (g_word_A3DCAE[v3] == 0x8000)
        {
            projectile_dir[v0 >> 1] |= 0x10;
            Enemy_Reflec* ET = Get_Reflec(v2);
            if (ET->@base.health != 0)
            {
                Enemy_NormalShotAI_SkipSomeParts_A3();
                if (ET->@base.health == 0)
                {
                    ET->@base.current_instruction = g_off_A3DCA6[ET->reflec_parameter_2];
                    ET->@base.instruction_timer = 1;
                    ET->@base.timer = 0;
                }
            }
        }
        else
        {
            short v4 = (short)g_word_A3DCAE[v3];
            if (v4 < 0)
                v4 = (short)-g_word_A3DCAE[varE32 >> 1];
            int v5 = v0 >> 1;
            projectile_dir[v5] = (ushort)v4;
            projectile_type[v5] &= 0x7fff;
            ProjectileReflection(v0);
            QueueSfx2_Max6(0x57);
        }
    }

    public static ushort* WreckedShipOrangeZoomer_Func_1(ushort k, ushort* jp)  // 0xA3DFC2
    {
        Get_WreckedShipOrangeZoomer(k)->wsozr_var_F = jp[0];
        return jp + 1;
    }

    public static void WreckedShipOrangeZoomer_Init()  // 0xA3E043
    {
        Enemy_WreckedShipOrangeZoomer* E = Get_WreckedShipOrangeZoomer(cur_enemy_index);
        E->@base.current_instruction = g_off_A3E03B[E->@base.current_instruction & 3];
        E->wsozr_var_F = addr_locret_A3E08A;
        ushort v1 = g_word_A3E5F0[E->wsozr_parameter_1];
        E->wsozr_var_A = v1;
        E->wsozr_var_B = v1;
        if ((E->@base.properties & 3) != 0)
        {
            if ((E->@base.properties & 3) == 2)
                E->wsozr_var_B = (ushort)-E->wsozr_var_B;
        }
        else
            E->wsozr_var_A = (ushort)-E->wsozr_var_A;
    }

    public static void WreckedShipOrangeZoomer_Main()  // 0xA3E08B
    {
        Enemy_WreckedShipOrangeZoomer* E = Get_WreckedShipOrangeZoomer(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->wsozr_var_F | 0xA30000));
    }

    public static void WreckedShipOrangeZoomer_Func_2(ushort k)  // 0xA3E091
    {
        short v7 = 0;
        ushort v9 = 0;
        ushort v12 = 0;
        Enemy_WreckedShipOrangeZoomer* E = null;
        ushort v11 = 0;
        E = Get_WreckedShipOrangeZoomer(k);
        if (earthquake_timer == 30 && earthquake_type == 20)
        {
            E->wsozr_var_03 = E->wsozr_var_F;
            E->wsozr_var_F = Low(Fn.FireZoomer_Func_2);
        }
        if (Enemy_MoveRight_ProcessSlopes(k, (int)Shift8AddMagn((short)E->wsozr_var_A, 1)) != 0)
        {
            E->wsozr_var_04 = 0;
            EnemyFunc_C8AD(k);
            if (Enemy_MoveDown(k, (short)E->wsozr_var_B << 8) == 0)
            {
                if (!((short)(samus_y_pos - E->@base.y_pos) >= 0))
                    goto else_2;
                v7 = (short)E->wsozr_var_B;
                if (!(v7 < 0))
                    goto end_1;
            LABEL_17:
                v7 = (short)-v7;
            end_1:
                ;
                goto end_2;
            else_2:
                ;
                v7 = (short)E->wsozr_var_B;
                if (v7 >= 0)
                    goto LABEL_17;
            end_2:
                ;
                E->wsozr_var_B = (ushort)v7;
                return;
            }
            E->wsozr_var_A = (ushort)-E->wsozr_var_A;
            v9 = addr_kWreckedShipOrangeZoomer_Ilist_E01F;
            if ((E->wsozr_var_B & 0x8000) != 0)
                v9 = addr_kWreckedShipOrangeZoomer_Ilist_E003;
            E->@base.current_instruction = v9;
            E->@base.instruction_timer = 1;
        }
        else
        {
            v11 = (ushort)(E->wsozr_var_04 + 1);
            E->wsozr_var_04 = v11;
            if (Sign16(v11 - 4))
            {
                E->wsozr_var_B = (ushort)-E->wsozr_var_B;
                v12 = addr_kWreckedShipOrangeZoomer_Ilist_E01F;
                if ((E->wsozr_var_B & 0x8000) != 0)
                    v12 = addr_kWreckedShipOrangeZoomer_Ilist_E003;
                E->@base.current_instruction = v12;
                E->@base.instruction_timer = 1;
            }
            else
            {
                E->wsozr_var_03 = E->wsozr_var_F;
                E->wsozr_var_F = Low(Fn.FireZoomer_Func_2);
            }
        }
    }

    public static void sub_A3E168(ushort k)  // 0xA3E168
    {
        short v7;
        ushort v9;
        ushort v12;
        Enemy_WreckedShipOrangeZoomer* E = Get_WreckedShipOrangeZoomer(k);
        if (earthquake_timer == 30 && earthquake_type == 20)
        {
            E->wsozr_var_03 = E->wsozr_var_F;
            E->wsozr_var_F = Low(Fn.FireZoomer_Func_2);
        }
        if (Enemy_MoveDown(k, (int)Shift8AddMagn((short)E->wsozr_var_B, 1)) != 0)
        {
            E->wsozr_var_04 = 0;
            if (Enemy_MoveRight_ProcessSlopes(k, (short)E->wsozr_var_A << 8) == 0)
            {
                EnemyFunc_C8AD(k);
                if ((short)(samus_x_pos - E->@base.x_pos) >= 0)
                {
                    v7 = (short)E->wsozr_var_A;
                    if (v7 < 0)
                        v7 = (short)-v7;
                }
                else
                {
                    v7 = (short)E->wsozr_var_A;
                    if (v7 >= 0)
                        v7 = (short)-v7;
                }
                E->wsozr_var_A = (ushort)v7;
                return;
            }
            E->wsozr_var_B = (ushort)-E->wsozr_var_B;
            v9 = addr_kWreckedShipOrangeZoomer_Ilist_DFE7;
            if ((E->wsozr_var_A & 0x8000) != 0)
                v9 = addr_kWreckedShipOrangeZoomer_Ilist_DFCB;
            E->@base.current_instruction = v9;
            E->@base.instruction_timer = 1;
        }
        else
        {
            ushort v11 = (ushort)(E->wsozr_var_04 + 1);
            E->wsozr_var_04 = v11;
            if (Sign16(v11 - 4))
            {
                E->wsozr_var_A = (ushort)-E->wsozr_var_A;
                v12 = addr_kWreckedShipOrangeZoomer_Ilist_DFE7;
                if ((E->wsozr_var_A & 0x8000) != 0)
                    v12 = addr_kWreckedShipOrangeZoomer_Ilist_DFCB;
                E->@base.current_instruction = v12;
                E->@base.instruction_timer = 1;
            }
            else
            {
                E->wsozr_var_03 = E->wsozr_var_F;
                E->wsozr_var_F = Low(Fn.FireZoomer_Func_2);
            }
        }
    }

    public static void BigEyeBugs_Init()  // 0xA3E2D4
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->current_instruction = g_off_A3E2CC[v1->current_instruction & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static void FireZoomer_Init()  // 0xA3E59C
    {
        Enemy_FireZoomer* E = Get_FireZoomer(cur_enemy_index);
        E->@base.current_instruction = g_off_A3E2CC[E->@base.current_instruction & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static ushort* Zoomer_Instr_SetPreinstr(ushort k, ushort* jp)  // 0xA3E660
    {
        gEnemyData(k)->ai_preinstr = jp[0];
        return jp + 1;
    }

    public static void StoneZoomer_Init()  // 0xA3E669
    {
        Enemy_StoneZoomer* E = Get_StoneZoomer(cur_enemy_index);
        E->@base.current_instruction = g_off_A3E2CC[E->@base.current_instruction & 3];
        StoneZoomer_E67A(cur_enemy_index);
    }

    public static void StoneZoomer_E67A(ushort k)  // 0xA3E67A
    {
        Enemy_StoneZoomer* E = Get_StoneZoomer(k);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A3;
        E->@base.instruction_timer = 1;
        E->szr_var_F = Low(Fn.nullsub_304);
        if (E->szr_parameter_1 != 255)
        {
            ushort v2 = g_word_A3E5F0[E->szr_parameter_1];
            E->szr_var_A = v2;
            E->szr_var_B = v2;
        }
        if ((E->@base.properties & 3) != 0)
        {
            if ((E->@base.properties & 3) == 2)
                E->szr_var_B = (ushort)-E->szr_var_B;
        }
        else
            E->szr_var_A = (ushort)-E->szr_var_A;
    }

    public static void StoneZoomer_Main()  // 0xA3E6C2
    {
        Enemy_StoneZoomer* E = Get_StoneZoomer(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->szr_var_F | 0xA30000));
    }

    public static void FireZoomer_Func_1(ushort k)  // 0xA3E6C8
    {
        Enemy_FireZoomer* E = Get_FireZoomer(k);
        if (earthquake_timer == Code(0xA3E6CB, 30) && earthquake_type == Code(0xA3E6D3, 20))
        {
            E->fzr_var_03 = E->fzr_var_F;
            E->fzr_var_F = Low(Fn.FireZoomer_Func_2);
        }
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)Shift8AddMagn((short)E->fzr_var_A, 1)) != 0)
        {
            E->fzr_var_04 = 0;
            EnemyFunc_C8AD(k);
            if (Enemy_MoveDown(k, (short)E->fzr_var_B << 8) != 0)
            {
                E->fzr_var_A = (ushort)-E->fzr_var_A;
                ushort fzr_parameter_2 = E->fzr_parameter_2;
                ushort v7;
                if ((E->fzr_var_B & 0x8000) == 0)
                    v7 = g_off_A3E63C[fzr_parameter_2 >> 1];
                else
                    v7 = g_off_A3E630[fzr_parameter_2 >> 1];
                E->@base.current_instruction = v7;
                E->@base.instruction_timer = 1;
            }
        }
        else
        {
            ushort v8 = (ushort)(E->fzr_var_04 + 1);
            E->fzr_var_04 = v8;
            if (Sign16(v8 - 4))
            {
                E->fzr_var_B = (ushort)-E->fzr_var_B;
                ushort v9 = E->fzr_parameter_2;
                ushort v10;
                if ((E->fzr_var_B & 0x8000) == 0)
                    v10 = g_off_A3E63C[v9 >> 1];
                else
                    v10 = g_off_A3E630[v9 >> 1];
                E->@base.current_instruction = v10;
                E->@base.instruction_timer = 1;
            }
            else
            {
                E->fzr_var_03 = E->fzr_var_F;
                E->fzr_var_F = Low(Fn.FireZoomer_Func_2);
            }
        }
    }

    public static void FireZoomer_Func_2(ushort k)  // 0xA3E785
    {
        Enemy_FireZoomer* E = Get_FireZoomer(k);
        if (Enemy_MoveDown(k, (int)((uint)E->fzr_var_02 << 16 | E->fzr_var_01)) != 0)
        {
            if (E->fzr_parameter_1 == 255)
            {
                E->fzr_var_A = 128;
                E->fzr_var_B = 128;
            }
            E->fzr_var_01 = 0;
            E->fzr_var_02 = 0;
            E->fzr_var_04 = 0;
            E->fzr_var_F = E->fzr_var_03;
        }
        else
        {
            if (Sign16(E->fzr_var_02 - 4))
                AddToHiLo(&E->fzr_var_02, &E->fzr_var_01, 0x8000);
            if (E->fzr_var_01 == 0 && E->fzr_var_02 == 0)
                E->fzr_var_F = Low(Fn.FireZoomer_Func_1);
        }
    }

    public static void FireZoomer_Func_3(ushort k)  // 0xA3E7F2
    {
        Enemy_FireZoomer* E = Get_FireZoomer(k);
        if (earthquake_timer == 30 && earthquake_type == 20)
        {
            E->fzr_var_03 = E->fzr_var_F;
            E->fzr_var_F = Low(Fn.FireZoomer_Func_2);
        }
        if (Enemy_MoveDown(k, (int)Shift8AddMagn((short)E->fzr_var_B, 1)) != 0)
        {
            E->fzr_var_04 = 0;
            int amt = FireZoomer_E8A5(k);
            if (Enemy_MoveRight_IgnoreSlopes(k, amt) != 0)
            {
                E->fzr_var_B = (ushort)-E->fzr_var_B;
                ushort fzr_parameter_2 = E->fzr_parameter_2;
                ushort v6;
                if ((E->fzr_var_A & 0x8000) == 0)
                    v6 = g_off_A3E654[fzr_parameter_2 >> 1];
                else
                    v6 = g_off_A3E648[fzr_parameter_2 >> 1];
                E->@base.current_instruction = v6;
                E->@base.instruction_timer = 1;
            }
            else
                EnemyFunc_C8AD(k);
        }
        else
        {
            ushort v7 = (ushort)(E->fzr_var_04 + 1);
            E->fzr_var_04 = v7;
            if (Sign16(v7 - 4))
            {
                E->fzr_var_A = (ushort)-E->fzr_var_A;
                ushort v8 = E->fzr_parameter_2;
                ushort v9;
                if ((E->fzr_var_A & 0x8000) == 0)
                    v9 = g_off_A3E654[v8 >> 1];
                else
                    v9 = g_off_A3E648[v8 >> 1];
                E->@base.current_instruction = v9;
                E->@base.instruction_timer = 1;
            }
            else
            {
                E->fzr_var_03 = E->fzr_var_F;
                E->fzr_var_F = Low(Fn.FireZoomer_Func_2);
            }
        }
    }

    public static int FireZoomer_E8A5(ushort k)  // 0xA3E8A5
    {
        Enemy_FireZoomer* E = Get_FireZoomer(cur_enemy_index);
        ushort xpos = E->@base.x_pos;
        ushort ypos = (ushort)(Sign16(E->fzr_var_B) ? E->@base.y_pos - E->@base.y_height : E->@base.y_pos + E->@base.y_height - 1);
        CalculateBlockContainingPixelPos(xpos, ypos);
        if ((level_data[cur_block_index] & 0xF000) == 4096 && (BTS[cur_block_index] & 0x1F) >= 5)
        {
            ushort v1 = g_word_A3E931[(ushort)(4 * (BTS[cur_block_index] & 0x1F)) >> 1];
            if ((short)E->fzr_var_A >= 0)
                return (int)Multiply16x16(E->fzr_var_A, v1);
            else
                return -(int)Multiply16x16((ushort)-E->fzr_var_A, v1);
        }
        else
            return (short)E->fzr_var_A << 8;
    }

    public static void Metroid_Init()  // 0xA3EA4F
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        E->@base.current_instruction = addr_kMetroid_Ilist_E9CF;
        E->metroid_var_00 = CreateSpriteAtPos(E->@base.x_pos, E->@base.y_pos, 50, (ushort)(E->@base.vram_tiles_index | E->@base.palette_index));
        E->metroid_var_01 = CreateSpriteAtPos(E->@base.x_pos, E->@base.y_pos, 52, (ushort)(E->@base.vram_tiles_index | E->@base.palette_index));
        E->metroid_var_02 = 0;
    }

    public static ushort* Metroid_Instr_2(ushort k, ushort* jp)  // 0xA3EAA5
    {
        QueueSfx2_Max6(0x50);
        return jp;
    }

    public static ushort* Metroid_Instr_1(ushort k, ushort* jp)  // 0xA3EAB1
    {
        int v2 = NextRandom() & 7;
        QueueSfx2_Max6(g_word_A3EAD6[v2]);
        return jp;
    }

    public static void Metroid_Frozen()  // 0xA3EAE6
    {
        Enemy_NormalFrozenAI_A3();
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        if (E->metroid_var_E != 0)
        {
            --E->metroid_var_E;
            E->@base.flash_timer = 2;
        }
        int v1 = E->metroid_var_00 >> 1;
        sprite_palettes[v1] = 3072;
        sprite_disable_flag[v1] = 1;
        sprite_instr_list_ptrs[v1] = addr_kSpriteObject_Ilist_C3BA;
        int v2 = E->metroid_var_01 >> 1;
        sprite_palettes[v2] = 3072;
        sprite_disable_flag[v2] = 1;
        sprite_instr_list_ptrs[v2] = addr_kSpriteObject_Ilist_C4B6;
    }

    public static void Metroid_Hurt()  // 0xA3EB33
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        if ((E->@base.flash_timer & 2) != 0)
        {
            ushort r18 = E->@base.palette_index;
            int v1 = E->metroid_var_00 >> 1;
            sprite_palettes[v1] = (ushort)(r18 | sprite_palettes[v1] & 0xF1FF);
            int v2 = E->metroid_var_01 >> 1;
            sprite_palettes[v2] = (ushort)(r18 | sprite_palettes[v2] & 0xF1FF);
        }
        else
        {
            int v3 = E->metroid_var_00 >> 1;
            sprite_palettes[v3] &= 0xF1FF;
            ushort metroid_var_01 = E->metroid_var_01;
            sprite_palettes[metroid_var_01 >> 1] &= 0xF1FF;
        }
    }

    public static void Metroid_Main()  // 0xA3EB98
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        off_A3EC09[Within(E->metroid_var_F, off_A3EC09.Length)]((ushort)(samus_y_pos - 8));
        ushort r24 = (ushort)(E->@base.vram_tiles_index | E->@base.palette_index);
        int v2 = E->metroid_var_00 >> 1;
        sprite_x_pos[v2] = E->@base.x_pos;
        sprite_y_pos[v2] = E->@base.y_pos;
        sprite_palettes[v2] = r24;
        sprite_disable_flag[v2] = 0;
        int v4 = E->metroid_var_01 >> 1;
        sprite_x_pos[v4] = E->@base.x_pos;
        sprite_y_pos[v4] = E->@base.y_pos;
        sprite_palettes[v4] = r24;
        sprite_disable_flag[v4] = 0;
    }

    public static void Metroid_Func_1(ushort varE32)  // 0xA3EC11
    {
        short v3;
        short v4;
        short v8;
        short v9;
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        int t = (short)((short)(E->@base.y_pos - varE32) >> 2) << 8;
        ushort r18 = (ushort)t;
        ushort r20 = (ushort)(t >> 16);
        ushort metroid_var_C = E->metroid_var_C;
        bool v2 = metroid_var_C < r18;
        E->metroid_var_C = (ushort)(metroid_var_C - r18);
        v3 = (short)(E->metroid_var_D - ((v2 ? 1 : 0) + r20));
        E->metroid_var_D = (ushort)v3;
        if (v3 < 0)
        {
            if ((ushort)v3 >= 0xFFFD)
                goto LABEL_9;
            v4 = -3;
        }
        else
        {
            if ((ushort)v3 < 3)
                goto LABEL_9;
            v4 = 3;
        }
        E->metroid_var_D = (ushort)v4;
        E->metroid_var_C = 0;
        LABEL_9:
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)E->metroid_var_D << 16 | E->metroid_var_C)) != 0)
        {
            E->metroid_var_C = 0;
            E->metroid_var_D = 0;
        }
        t = (short)((short)(E->@base.x_pos - samus_x_pos) >> 2) << 8;
        r18 = (ushort)t;
        r20 = (ushort)(t >> 16);
        ushort metroid_var_A = E->metroid_var_A;
        v2 = metroid_var_A < r18;
        E->metroid_var_A = (ushort)(metroid_var_A - r18);
        v8 = (short)(E->metroid_var_B - ((v2 ? 1 : 0) + r20));
        E->metroid_var_B = (ushort)v8;
        if (v8 < 0)
        {
            if ((ushort)v8 >= 0xFFFD)
                goto LABEL_19;
            v9 = -3;
        }
        else
        {
            if ((ushort)v8 < 3)
                goto LABEL_19;
            v9 = 3;
        }
        E->metroid_var_B = (ushort)v9;
        E->metroid_var_A = 0;
        LABEL_19:
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->metroid_var_B << 16 | E->metroid_var_A)) != 0)
        {
            E->metroid_var_A = 0;
            E->metroid_var_B = 0;
        }
    }

    public static void Metroid_Func_2(ushort varE32)  // 0xA3ECDC
    {
        short v1;
        short v5;
        ushort v2;
        ushort v6;
        ushort r18 = 0;
        ushort r20 = 0;
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        ((byte*)&v1)[0] = (byte)((ushort)(varE32 - E->@base.y_pos) >> 8);
        ((byte*)&v1)[1] = (byte)(varE32 - (byte)E->@base.y_pos);
        r20 = (ushort)((ushort)(v1 & 0xFF00) >> 3);
        if ((r20 & 0x1000) != 0)
            r20 |= 0xE000;
        if ((r20 & 0x8000) != 0)
        {
            if (r20 >= 0xFFFD)
                goto LABEL_9;
            v2 = 0xfffd;
        }
        else
        {
            if (r20 < 3)
                goto LABEL_9;
            v2 = 3;
        }
        r20 = v2;
        r18 = 0;
        LABEL_9:
        E->metroid_var_C = r18;
        E->metroid_var_D = r20;
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)r20 << 16 | r18)) != 0)
        {
            E->metroid_var_C = 0;
            E->metroid_var_D = 0;
        }
        r18 = 0;
        r20 = 0;
        ((byte*)&v5)[0] = (byte)((ushort)(samus_x_pos - E->@base.x_pos) >> 8);
        ((byte*)&v5)[1] = (byte)(samus_x_pos - (byte)E->@base.x_pos);
        r20 = (ushort)((ushort)(v5 & 0xFF00) >> 3);
        if ((r20 & 0x1000) != 0)
            r20 |= 0xE000;
        if ((r20 & 0x8000) != 0)
        {
            if (r20 >= 0xFFFD)
                goto LABEL_19;
            v6 = 0xfffd;
        }
        else
        {
            if (r20 < 3)
                goto LABEL_19;
            v6 = 3;
        }
        r20 = v6;
        r18 = 0;
        LABEL_19:
        E->metroid_var_A = r18;
        E->metroid_var_B = r20;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)r20 << 16 | r18)) != 0)
        {
            E->metroid_var_A = 0;
            E->metroid_var_B = 0;
        }
    }

    public static void Metroid_Func_3(ushort varE32)  // 0xA3ED8F
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        E->@base.x_pos = samus_x_pos;
        E->@base.y_pos = varE32;
        E->metroid_var_A = 0;
        E->metroid_var_B = 0;
        E->metroid_var_C = 0;
        E->metroid_var_D = 0;
    }

    public static void Metroid_Func_4(ushort varE32)  // 0xA3EDAB
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        int v1 = E->metroid_var_E & 3;
        E->@base.x_pos += g_word_A3EA3F[v1];
        E->@base.y_pos += g_word_A3EA3F[v1 + 4];
        E->metroid_var_A = 0;
        E->metroid_var_B = 0;
        E->metroid_var_C = 0;
        E->metroid_var_D = 0;
        if (E->metroid_var_E-- == 1)
        {
            E->metroid_var_F = 0;
            E->@base.current_instruction = addr_kMetroid_Ilist_E9CF;
            E->@base.instruction_timer = 1;
        }
    }

    public static void Metroid_Touch()  // 0xA3EDEB
    {
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        ushort varE32 = (ushort)(samus_y_pos - 8);
        if (samus_contact_damage_index != 0)
        {
            if (E->metroid_var_F != 2)
            {
                E->metroid_var_A = 0;
                E->metroid_var_C = 0;
                short v2 = (short)(E->@base.x_pos - samus_x_pos);
                E->metroid_var_B = (ushort)(v2 < 0 ? -256 : 0);
                *(ushort*)((byte*)&E->metroid_var_A + 1) = (ushort)(v2 << 6);
                short v4 = (short)(E->@base.y_pos - varE32);
                E->metroid_var_D = (ushort)(v4 < 0 ? -256 : 0);
                *(ushort*)((byte*)&E->metroid_var_C + 1) = (ushort)(v4 << 6);
                E->metroid_var_F = 0;
                E->@base.current_instruction = addr_kMetroid_Ilist_E9CF;
                E->@base.instruction_timer = 1;
            }
        }
        else
        {
            ushort v5 = cur_enemy_index;
            if (E->metroid_var_F != 3)
            {
                if ((random_enemy_counter & 7) == 7 && !Sign16(samus_health - 30))
                    QueueSfx3_Max6(0x2D);
                Metroid_Func_5(v5);
            }
            if (E->metroid_var_F < 2)
            {
                ushort v7 = 1;
                if (abs16((ushort)(E->@base.x_pos - samus_x_pos)) < 8 && abs16((ushort)(E->@base.y_pos - varE32)) < 8)
                {
                    v7 = 2;
                    CallSomeSamusCode(0x12);
                }
                E->metroid_var_F = v7;
                if (v7 == 2)
                {
                    E->@base.current_instruction = addr_kMetroid_Ilist_EA25;
                    E->@base.instruction_timer = 1;
                }
            }
        }
    }

    public static void Metroid_Func_5(ushort k)  // 0xA3EECE
    {
        ushort v1;
        ushort varE32 = (ushort)(samus_y_pos - 8);
        if ((equipped_items & 0x20) != 0)
            v1 = 12288;
        else if ((equipped_items & 1) != 0)
            v1 = 24576;
        else
            v1 = 0xc000;
        ushort r18 = v1;
        Enemy_Metroid* E = Get_Metroid(k);
        ushort metroid_var_02 = E->metroid_var_02;
        bool v4 = metroid_var_02 < r18;
        E->metroid_var_02 = (ushort)(metroid_var_02 - r18);
        if (v4)
            Samus_DealDamage(1);
    }

    public static void Metroid_Shot()  // 0xA3EF07
    {
        ushort v0 = (ushort)(2 * collision_detection_index);
        Enemy_Metroid* E = Get_Metroid(cur_enemy_index);
        if (E->@base.frozen_timer != 0)
        {
            ushort v3 = (ushort)(projectile_type[v0 >> 1] & 0xF00);
            if (v3 == 256 || v3 == 512)
            {
                special_death_item_drop_x_origin_pos = E->@base.x_pos;
                special_death_item_drop_y_origin_pos = E->@base.y_pos;
                Enemy_NormalShotAI_SkipSomeParts_A3();
                if (E->@base.health == 0)
                {
                    E->metroid_var_B = 0;
                    EnemyDeathAnimation(cur_enemy_index, 4);
                    CallSomeSamusCode(0x13);
                    sprite_instr_list_ptrs[E->metroid_var_00 >> 1] = 0;
                    ushort metroid_var_01 = E->metroid_var_01;
                    sprite_instr_list_ptrs[metroid_var_01 >> 1] = 0;
                    Enemy_ItemDrop_Metroid(metroid_var_01);
                }
            }
        }
        else if (E->metroid_var_F == 2)
        {
            if ((projectile_type[v0 >> 1] & 0xF00) == 1280)
            {
                E->metroid_var_E = 4;
                E->metroid_var_F = 3;
                E->@base.current_instruction = addr_kMetroid_Ilist_E9CF;
                E->@base.instruction_timer = 1;
                CallSomeSamusCode(0x13);
            }
        }
        else
        {
            E->metroid_var_A = 0;
            E->metroid_var_C = 0;
            short v7 = (short)(E->@base.x_pos - projectile_x_pos[0]);
            E->metroid_var_B = (ushort)(v7 < 0 ? -256 : 0);
            *(ushort*)((byte*)&E->metroid_var_A + 1) = (ushort)(32 * v7);
            short v9 = (short)(E->@base.y_pos - projectile_y_pos[0]);
            E->metroid_var_D = (ushort)(v9 < 0 ? -256 : 0);
            *(ushort*)((byte*)&E->metroid_var_C + 1) = (ushort)(32 * v9);
            E->metroid_var_F = 0;
            E->@base.current_instruction = addr_kMetroid_Ilist_E9CF;
            E->@base.instruction_timer = 1;
            int v10 = collision_detection_index;
            if ((projectile_type[v10] & 2) != 0)
            {
                QueueSfx3_Max6(0xA);
                ushort r18 = projectile_damage[v10];
                E->@base.flash_timer = 4;
                ushort metroid_parameter_2 = E->metroid_parameter_2;
                bool v13 = metroid_parameter_2 < r18;
                ushort v12 = (ushort)(metroid_parameter_2 - r18);
                v13 = !v13;
                if (v12 == 0 || !v13)
                {
                    E->metroid_parameter_2 = 0;
                    E->@base.frozen_timer = 400;
                    E->@base.ai_handler_bits |= 4;
                    return;
                }
                E->metroid_parameter_2 = v12;
            }
            QueueSfx2_Max6(0x5A);
        }
    }

    public static void Metroid_Powerbomb(ushort k)  // 0xA3F042
    {
        NormalEnemyPowerBombAi();
        if (Get_Metroid(k)->@base.health == 0)
        {
            CallSomeSamusCode(0x13);
            sprite_instr_list_ptrs[Get_Metroid(cur_enemy_index)->metroid_var_00 >> 1] = 0;
            sprite_instr_list_ptrs[Get_Metroid(cur_enemy_index)->metroid_var_01 >> 1] = 0;
        }
    }
}
