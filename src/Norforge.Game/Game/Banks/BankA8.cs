// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<short> g_word_A890CA = Table<short>([-8, 8, 0, 0], at: 0xA890CA);
    private static readonly ConstTable<short> g_word_A890D2 = Table<short>([0, 0, -8, 8], at: 0xA890D2);
    private static readonly ushort g_word_A89050 = 0x80;
    private static readonly ushort g_word_A89052 = 0xb0;
    private static readonly ushort g_word_A89054 = 0x80;
    private static readonly ushort g_word_A89056 = 0x80;
    private static readonly ushort g_word_A89A9C = 0x10;
    private static readonly ushort g_word_A89A9E = 0x40;
    private static readonly ushort g_word_A89AA0 = 0x1800;
    private static readonly ushort g_word_A89AA2 = 1;
    private static readonly ushort g_word_A89AA4 = 0x78;
    private static readonly ushort g_word_A89AA6 = 0x78;
    private static readonly ConstTable<ushort> g_word_A89AA8 = Table<ushort>([
        0xffc0, 0xffc0, 0, 0xffc0, 0x40, 0, 0xffc0, 0, 0, 0, 0x40, 0, 0xffc0, 0x40, 0, 0x40, 0x40, 0x40,
    ], at: 0xA89AA8);
    private static readonly ConstTable<ushort> g_word_A89ACC = Table<ushort>([
        1, 8, 1, 8, 1, 7, 1, 7, 2, 6, 2, 6, 3, 5, 3, 5, 0xffff,
    ], at: 0xA89ACC);
    private static readonly ConstTable<ushort> kWreckedShipGhost_Palette = Table<ushort>([
        0x3800, 0x57ff, 0x42f7, 0x929, 0xa5, 0x4f5a, 0x36b5, 0x2610, 0x1dce, 0x1df, 0x1f, 0x18, 0xa, 0x6b9, 0xea,
        0x45,
    ], at: 0xA899AC);
    private static readonly ushort g_word_A89D32 = 1;
    private static readonly ushort g_word_A89D34 = 1;
    private static readonly ConstTable<short> g_word_A8C277 = Table<short>([-12, -16, -20], at: 0xA8C277);
    private static readonly ConstTable<short> g_word_A8C27D = Table<short>([-20, -16, -12], at: 0xA8C27D);
    private static readonly ushort g_word_A8C19F = 0x40;
    private static readonly ConstTable<ushort> g_word_A8C1A1 = Table<ushort>([
        0, 1, 2, 3, 2, 1, 0, 0xffff, 0xfffe, 0xfffd, 0xfffe, 0xffff,
    ], at: 0xA8C1A1);
    private static readonly ushort g_word_A8C1B9 = 0;
    private static readonly ushort g_word_A8C1BB = 0;
    private static readonly ushort g_word_A8C1BD = 0;
    private static readonly ushort g_word_A8C1BF = 0;
    private static readonly ushort g_word_A8C1C1 = 1;
    private static readonly ushort g_word_A8C1C3 = 0;
    private static readonly ushort g_word_A8C1C5 = 0xffff;
    private static readonly ushort g_word_A8C1C7 = 0x8000;
    private static readonly ConstTable<short> g_word_A8CCC1 = Table<short>([
        0x1f, 0x18, 0xf, 8, 0x40, 0x18, 0xf, 8, 0x1f, 0x10, 0xf, 8, 0x1f, 0x18, 0x10, 8, 0x1f, 0x18, 0xf, 0x40, 0xf,
        8, 0x1f, 0x18, 0x10, 0x18, 0xf, 8, 0x1f, 0x10, -1,
    ], at: 0xA8CCC1);
    private static readonly ConstTable<short> g_word_A8D871 = Table<short>([
        0xc0, 0xe0, 0, 0x20, 0x40, 0x40, 0x60, 0x80, 0xa0, 0xc0,
    ], at: 0xA8D871);
    private static readonly ConstTable<short> g_word_A8D885 = Table<short>([
        0x3ff, 0x4ff, 0x5ff, 0x6ff, 0x7ff, 0x8ff, 0x9ff, 0xaff,
    ], at: 0xA8D885);
    private static readonly ConstTable<short> g_word_A8D895 = Table<short>([
        3, 1, 4, 1, 5, 2, 6, 2, 7, 2, 8, 3, 9, 3, 0xa, 4, 0xb, 4, 0xc, 5, 0xd, 5, 0xe, 6, 0xf, 6,
    ], at: 0xA8D895);
    private static readonly ushort g_word_A8DCC7 = 0x50;
    private static readonly ushort g_word_A8DCCB = 0x70;
    private static readonly ushort g_word_A8F180 = 0x60;
    private static readonly ushort g_word_A8F182 = 0xe000;
    private static readonly ushort g_word_A8F184 = 0;
    private static readonly byte g_byte_A8F186 = 0x30;
    private static readonly delegate*<void>[] g_off_A8AF4F =
    [
        &NorfairLavaMan_Func_1, &NorfairLavaMan_Func_2, &NorfairLavaMan_Func_3,
    ];
    private static ushort* g_off_A890DA => (ushort*)RomPtr(0xA890DA);
    private static ushort* g_off_A8A097 => (ushort*)RomPtr(0xA8A097);
    private static ushort* g_off_A8AF67 => (ushort*)RomPtr(0xA8AF67);
    private static ushort* g_off_A8C599 => (ushort*)RomPtr(0xA8C599);
    private static ushort* g_off_A8CC30 => (ushort*)RomPtr(0xA8CC30);
    private static ushort* g_off_A8E380 => (ushort*)RomPtr(0xA8E380);
    private static ushort* g_off_A8E682 => (ushort*)RomPtr(0xA8E682);
    private static ushort* g_off_A8E688 => (ushort*)RomPtr(0xA8E688);
    private static ushort* g_off_A8F3B0 => (ushort*)RomPtr(0xA8F3B0);
    private static ref ushort g_word_A8A0A7 => ref *(ushort*)RomPtr(0xA8A0A7);
    private static ref ushort g_word_A8A0A9 => ref *(ushort*)RomPtr(0xA8A0A9);
    private static ref ushort g_word_A8A0AB => ref *(ushort*)RomPtr(0xA8A0AB);
    private static ref ushort g_word_A8A0AD => ref *(ushort*)RomPtr(0xA8A0AD);
    private static ref ushort g_word_A8A0B3 => ref *(ushort*)RomPtr(0xA8A0B3);
    private static ref ushort g_word_A8A0B5 => ref *(ushort*)RomPtr(0xA8A0B5);
    private static ref ushort g_word_A8A0B7 => ref *(ushort*)RomPtr(0xA8A0B7);
    private static ref ushort g_word_A8A0B9 => ref *(ushort*)RomPtr(0xA8A0B9);
    private static ref ushort g_word_A8A0BB => ref *(ushort*)RomPtr(0xA8A0BB);
    private static ref ushort g_word_A8A0BD => ref *(ushort*)RomPtr(0xA8A0BD);
    private static ref ushort g_word_A8A0C3 => ref *(ushort*)RomPtr(0xA8A0C3);
    private static ref ushort g_word_A8A0C5 => ref *(ushort*)RomPtr(0xA8A0C5);
    private static ushort* g_word_A8AF55 => (ushort*)RomPtr(0xA8AF55);
    private static ushort* g_word_A8AF79 => (ushort*)RomPtr(0xA8AF79);
    private static ushort* g_word_A8E7CC => (ushort*)RomPtr(0xA8E7CC);
    private static ushort* kBeetom_Ilist_B74E => (ushort*)RomPtr(0xA8B74E);
    private static ushort* kNorfairLavaMan_Palette => (ushort*)RomPtr(0xA8AC1C);

    public static void Enemy_GrappleReact_NoInteract_A8()  // 0xA88000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_KillEnemy_A8()  // 0xA8800A
    {
        EnemyGrappleDeath();
    }

    public static void Enemy_GrappleReact_CancelBeam_A8()  // 0xA8800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_GrappleReact_SamusLatchesNoInvinc_A8()  // 0xA88014
    {
        SamusLatchesOnWithGrappleNoInvinc();
    }

    public static void Enemy_GrappleReact_HurtSamus_A8()  // 0xA8801E
    {
        SamusHurtFromGrapple();
    }

    public static void Enemy_NormalTouchAI_A8()  // 0xA88023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A8()  // 0xA8802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalPowerBombAI_A8()  // 0xA88037
    {
        NormalEnemyPowerBombAi();
    }

    public static void Enemy_NormalFrozenAI_A8()  // 0xA88041
    {
        NormalEnemyFrozenAI();
    }

    public static ushort* MiniDraygon_Instr_2(ushort k, ushort* jp)  // 0xA8878F
    {
        QueueSfx2_Max6(0x5E);
        return jp;
    }

    public static ushort* MiniDraygon_Instr_1(ushort k, ushort* jp)  // 0xA8879B
    {
        if (gEnemySpawnData(cur_enemy_index)[30].cause_of_death == addr_kMiniDraygon_Ilist_870B)
            Get_MiniDraygon(cur_enemy_index)->mdn_var_F = 0xfff8;
        else
            Get_MiniDraygon(cur_enemy_index)->mdn_var_F = 8;
        return jp;
    }

    public static ushort* MiniDraygon_Instr_3(ushort k, ushort* jp)  // 0xA887B6
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        if (gEnemySpawnData(cur_enemy_index)[30].cause_of_death == addr_kMiniDraygon_Ilist_870B)
            ++E->mdn_var_F;
        else
            --E->mdn_var_F;
        return jp;
    }

    public static ushort* MiniDraygon_Instr_4(ushort k, ushort* jp)  // 0xA887CB
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        E->mdn_var_0C = 0;
        E->mdn_var_0B = 0;
        E->mdn_var_C = Low(Fn.MiniDraygon_Func_8);
        return jp;
    }

    public static void MiniDraygon_Init()  // 0xA887E0
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        if (E->mdn_parameter_1 != 0)
        {
            MiniDraygon_Func_2();
            E->@base.layer = 4;
        }
        else
        {
            MiniDraygon_Func_1();
            ushort v2 = (ushort)(8 * (byte)E->mdn_parameter_2);
            int v3 = v2 >> 1;
            E->mdn_var_04 = kCommonEnemySpeeds_Linear[v3];
            E->mdn_var_03 = kCommonEnemySpeeds_Linear[v3 + 1];
            E->mdn_var_06 = kCommonEnemySpeeds_Linear[v3 + 2];
            E->mdn_var_05 = kCommonEnemySpeeds_Linear[v3 + 3];
            E->mdn_var_E = (ushort)((byte)(Get_MiniDraygon(v2)->mdn_parameter_2 >> 8) >> 1);
        }
        E->mdn_var_00 = 0;
        E->mdn_var_01 = 0;
        E->mdn_var_C = Low(Fn.MiniDraygon_Func_4);
    }

    public static void MiniDraygon_Func_1()  // 0xA88838
    {
        Get_MiniDraygon(cur_enemy_index)->mdn_var_B = (ushort)((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0 ? 1 : 0);
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        E->mdn_var_02 = addr_kMiniDraygon_Ilist_86A7;
        if (E->mdn_var_B != 0)
            E->mdn_var_02 = addr_kMiniDraygon_Ilist_870B;
        MiniDraygon_Func_12();
    }

    public static void MiniDraygon_Func_2()  // 0xA88866
    {
        int v0 = cur_enemy_index >> 1;
        ushort v1 = enemy_drawing_queue_sizes[v0 + 1];
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        E->mdn_var_B = v1;
        if (v1 != 0)
        {
            E->@base.x_pos = (ushort)(enemy_drawing_queue[v0 + 91] + 4);
            E->@base.y_pos = (ushort)(enemy_drawing_queue[v0 + 93] + 10);
            E->mdn_var_02 = addr_kMiniDraygon_Ilist_8727;
        }
        else
        {
            E->@base.x_pos = (ushort)(enemy_drawing_queue[v0 + 91] - 4);
            E->@base.y_pos = (ushort)(enemy_drawing_queue[v0 + 93] + 10);
            E->mdn_var_02 = addr_kMiniDraygon_Ilist_86C3;
        }
        MiniDraygon_Func_12();
    }

    public static void EvirProjectile_Init()  // 0xA888B0
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        E->mdn_var_02 = addr_kMiniDraygon_Ilist_876F;
        MiniDraygon_Func_12();
        int v2 = cur_enemy_index >> 1;
        E->@base.palette_index = enemy_drawing_queue[v2 + 73];
        E->@base.vram_tiles_index = enemy_drawing_queue[v2 + 74];
        MiniDraygon_Func_3();
        E->mdn_var_01 = 0;
        E->mdn_var_0C = 0;
        E->mdn_var_0B = 0;
        E->mdn_var_F = 0;
        E->mdn_var_C = Low(Fn.MiniDraygon_Func_8);
    }

    public static void MiniDraygon_Func_3()  // 0xA888E5
    {
        int v0 = cur_enemy_index >> 1;
        ushort v1 = enemy_drawing_queue[v0 + 83];
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        E->mdn_var_B = v1;
        if (v1 != 0)
            E->@base.x_pos = (ushort)(enemy_drawing_queue[v0 + 59] + 4);
        else
            E->@base.x_pos = (ushort)(enemy_drawing_queue[v0 + 59] - 4);
        E->@base.y_pos = (ushort)(enemy_drawing_queue[v0 + 61] + 18);
    }

    public static void CallMiniDraygonFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.MiniDraygon_Func_4: MiniDraygon_Func_4(); return;
            case Fn.MiniDraygon_Func_8: MiniDraygon_Func_8(); return;
            case Fn.MiniDraygon_Func_9: MiniDraygon_Func_9(); return;
            case Fn.MiniDraygon_Func_10: MiniDraygon_Func_10(); return;
            default: Unreachable(); break;
        }
    }

    public static void MiniDraygon_Main()  // 0xA8891B
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        CallMiniDraygonFunc((uint)(E->mdn_var_C | 0xA80000));
    }

    public static void MiniDraygon_Func_4()  // 0xA88922
    {
        if (Get_MiniDraygon(cur_enemy_index)->mdn_parameter_1 != 0)
            MiniDraygon_Func_6();
        else
            MiniDraygon_Func_5();
    }

    public static void MiniDraygon_Func_5()  // 0xA88933
    {
        if (Get_MiniDraygon(cur_enemy_index + 128)->mdn_var_0C == 0)
            MiniDraygon_Func_1();
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        if (E->mdn_var_00 != 0)
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->mdn_var_04 << 16 | E->mdn_var_03);
        else
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->mdn_var_06 << 16 | E->mdn_var_05);
        if ((--E->mdn_var_E & 0x8000) != 0)
        {
            E->mdn_var_E = (byte)(E->mdn_parameter_2 >> 8);
            E->mdn_var_00 ^= 1;
        }
    }

    public static void MiniDraygon_Func_6()  // 0xA88997
    {
        MiniDraygon_Func_2();
    }

    public static void EvirProjectile_Main()  // 0xA8899E
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        if (E->@base.frozen_timer == 0)
            if (E->mdn_var_0B != 0)
            {
                E->mdn_var_02 = addr_kMiniDraygon_Ilist_876F;
                MiniDraygon_Func_12();
            }
            else if (E->mdn_var_0C != 0)
            {
                E->mdn_var_02 = addr_kMiniDraygon_Ilist_8775;
                MiniDraygon_Func_12();
            }
            else
                MiniDraygon_Func_7();
        CallMiniDraygonFunc((uint)(E->mdn_var_C | 0xA80000));
    }

    public static void MiniDraygon_Func_7()  // 0xA889D4
    {
        if (IsSamusWithinEnemy_X((ushort)(cur_enemy_index - 128), 0x80) != 0)
        {
            ushort r22 = (ushort)-(byte)(CalculateAngleOfSamusFromEnemy(cur_enemy_index) - 64);
            Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
            SetHiLo(&E->mdn_var_07, &E->mdn_var_08, CosineMult8bitFull(r22, 4));
            SetHiLo(&E->mdn_var_09, &E->mdn_var_0A, SineMult8bitFull(r22, 4));
            E->mdn_var_02 = addr_kMiniDraygon_Ilist_876F;
            MiniDraygon_Func_12();
            E->mdn_var_0B = 1;
            E->mdn_var_C = Low(Fn.MiniDraygon_Func_9);
        }
    }

    public static void MiniDraygon_Func_8()  // 0xA88A34
    {
        MiniDraygon_Func_3();
    }

    public static void MiniDraygon_Func_9()  // 0xA88A3B
    {
        MiniDraygon_Func_11();
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->mdn_var_07 << 16 | E->mdn_var_08);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->mdn_var_09 << 16 | E->mdn_var_0A);
    }

    public static void MiniDraygon_Func_10()  // 0xA88A78
    {
        if (enemy_drawing_queue[(cur_enemy_index >> 1) + 77] == 0)
        {
            Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
            if (E->mdn_var_0C != 0)
            {
                MiniDraygon_Func_3();
                E->@base.x_pos += E->mdn_var_F;
            }
            else
            {
                E->mdn_var_02 = addr_kMiniDraygon_Ilist_876F;
                MiniDraygon_Func_12();
                E->mdn_var_0C = 0;
                E->mdn_var_0B = 0;
                E->mdn_var_C = Low(Fn.MiniDraygon_Func_8);
            }
        }
    }

    public static void MiniDraygon_Func_11()  // 0xA88AB1
    {
        if (EnemyFunc_ADA3(0x100) != 0)
            if (enemy_drawing_queue[(cur_enemy_index >> 1) + 77] == 0)
            {
                Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
                E->mdn_var_0B = 0;
                E->mdn_var_0C = 1;
                E->mdn_var_C = Low(Fn.MiniDraygon_Func_10);
                E->mdn_var_0C = 1;
                E->mdn_var_02 = addr_kMiniDraygon_Ilist_8775;
                MiniDraygon_Func_12();
            }
    }

    public static void MiniDraygon_Func_12()  // 0xA88AE8
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        ushort mdn_var_02 = E->mdn_var_02;
        if (mdn_var_02 != E->mdn_var_01)
        {
            E->@base.current_instruction = mdn_var_02;
            E->mdn_var_01 = mdn_var_02;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void MiniDraygon_Touch()  // 0xA88B06
    {
        Enemy_NormalTouchAI_A8();
        MiniDraygon_Func_13();
    }

    public static void MiniDraygon_Powerbomb()  // 0xA88B0C
    {
        Enemy_NormalPowerBombAI_A8();
        MiniDraygon_Func_13();
    }

    public static void MiniDraygon_Shot()  // 0xA88B12
    {
        NormalEnemyShotAi();
        MiniDraygon_Func_13();
    }

    public static void MiniDraygon_Func_13()  // 0xA88B16
    {
        Enemy_MiniDraygon* E = Get_MiniDraygon(cur_enemy_index);
        Enemy_MiniDraygon* E1 = Get_MiniDraygon(cur_enemy_index + 64);
        Enemy_MiniDraygon* E2 = Get_MiniDraygon(cur_enemy_index + 128);
        if (E->@base.health == 0)
        {
            E1->@base.properties |= 0x200;
            E2->@base.properties |= 0x200;
        }
        ushort frozen_timer = E->@base.frozen_timer;
        if (frozen_timer != 0)
        {
            E1->@base.frozen_timer = frozen_timer;
            E1->@base.ai_handler_bits |= 4;
            if (E2->mdn_var_C != Low(Fn.MiniDraygon_Func_9))
            {
                E2->@base.ai_handler_bits |= 4;
                E2->@base.frozen_timer = E->@base.frozen_timer;
            }
        }
    }

    public static void MorphBallEye_Init()  // 0xA89058
    {
        Enemy_MorphBallEye* E = Get_MorphBallEye(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A8;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        if ((E->mbee_parameter_2 & 0x8000) != 0)
        {
            int v1 = E->mbee_parameter_2 & 0xF;
            E->@base.x_pos += (ushort)g_word_A890CA[v1];
            E->@base.y_pos += (ushort)g_word_A890D2[v1];
            E->mbee_var_F = Low(Fn.nullsub_244);
            E->@base.current_instruction = g_off_A890DA[v1];
            for (int i = 510; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref g_word_7E9100) + (ushort)i) = 255;
        }
        else
        {
            E->mbee_var_F = Low(Fn.MorphBallEye_Func_1);
            if ((E->mbee_parameter_1 & 1) != 0)
                E->@base.current_instruction = addr_stru_A8900E;
            else
                E->@base.current_instruction = addr_stru_A88FFC;
        }
    }

    public static void MorphBallEye_Main()  // 0xA890E2
    {
        if ((collected_items & 4) != 0)
        {
            Enemy_MorphBallEye* E = Get_MorphBallEye(cur_enemy_index);
            CallEnemyPreInstr((uint)(E->mbee_var_F | 0xA80000));
        }
    }

    public static void MorphBallEye_Func_1(ushort k)  // 0xA890F1
    {
        if (IsSamusWithinEnemy_Y(k, g_word_A89054) != 0 && IsSamusWithinEnemy_X(k, g_word_A89050) != 0)
        {
            Enemy_MorphBallEye* E = Get_MorphBallEye(k);
            E->mbee_var_E = 32;
            E->@base.instruction_timer = 1;
            if ((E->mbee_parameter_1 & 1) != 0)
                E->@base.current_instruction = addr_kMorphBallEye_Ilist_9026;
            else
                E->@base.current_instruction = addr_kMorphBallEye_Ilist_9014;
            E->mbee_var_F = Low(Fn.MorphBallEye_Func_2);
        }
    }

    public static void MorphBallEye_Func_2(ushort k)  // 0xA8912E
    {
        Enemy_MorphBallEye* E = Get_MorphBallEye(k);
        bool v2 = E->mbee_var_E == 1;
        bool v3 = (--E->mbee_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            QueueSfx2_Max6(Code(0xA89135, 0x17));
            SpawnMorphBallEyeBeamHdma();
            E->mbee_var_F = Low(Fn.MorphBallEye_Func_3);
            E->mbee_var_D = CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos), (ushort)(samus_y_pos - E->@base.y_pos));
        }
    }

    public static void MorphBallEye_Func_3(ushort k)  // 0xA89160
    {
        Enemy_MorphBallEye* E = Get_MorphBallEye(k);
        if (IsSamusWithinEnemy_Y(k, g_word_A89056) != 0 && IsSamusWithinEnemy_X(k, g_word_A89052) != 0)
        {
            ushort v3 = CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos), (ushort)(samus_y_pos - E->@base.y_pos));
            E->mbee_var_D = v3;
            E->@base.current_instruction = (ushort)(((v3 & 0xF0) >> 2) - 28756);
        }
        else
        {
            QueueSfx2_Max6(0x71);
            E->mbee_var_C = 0;
            E->mbee_var_E = 32;
            if ((E->mbee_parameter_1 & 1) != 0)
                E->@base.current_instruction = addr_kMorphBallEye_Ilist_9002;
            else
                E->@base.current_instruction = addr_kMorphBallEye_Ilist_8FF0;
            E->mbee_var_F = Low(Fn.MorphBallEye_Func_4);
        }
        E->@base.instruction_timer = 1;
    }

    public static void MorphBallEye_Func_4(ushort k)  // 0xA891CE
    {
        Enemy_MorphBallEye* E = Get_MorphBallEye(k);
        bool v2 = E->mbee_var_E == 1;
        bool v3 = (--E->mbee_var_E & 0x8000) != 0;
        if (v2 || v3)
            E->mbee_var_F = Low(Fn.MorphBallEye_Func_1);
    }

    public static ushort* Fune_Instr_2(ushort k, ushort* jp)  // 0xA89625
    {
        QueueSfx2_Max9(Code(0xA89627, 0x1F));
        return jp;
    }

    public static ushort* Fune_Instr_6(ushort k, ushort* jp)  // 0xA89631
    {
        eproj_unk1995 = (byte)Get_Fune(cur_enemy_index)->fune_parameter_2;
        SpawnEprojWithGfx(0, cur_enemy_index, addr_stru_86DFBC);
        return jp;
    }

    public static ushort* Fune_Instr_7(ushort k, ushort* jp)  // 0xA8964A
    {
        eproj_unk1995 = (byte)Get_Fune(cur_enemy_index)->fune_parameter_2;
        SpawnEprojWithGfx(1, cur_enemy_index, addr_stru_86DFBC);
        return jp;
    }

    public static ushort* Fune_Instr_1(ushort k, ushort* jp)  // 0xA89663
    {
        eproj_unk1995 = (byte)Get_Fune(cur_enemy_index)->fune_parameter_2;
        SpawnEprojWithGfx(0, cur_enemy_index, addr_stru_86DFCA);
        return jp;
    }

    public static ushort* Fune_Instr_4(ushort k, ushort* jp)  // 0xA8967C
    {
        eproj_unk1995 = (byte)Get_Fune(cur_enemy_index)->fune_parameter_2;
        SpawnEprojWithGfx(1, cur_enemy_index, addr_stru_86DFCA);
        return jp;
    }

    public static ushort* Fune_Instr_3(ushort k, ushort* jp)  // 0xA89695
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        E->fune_var_A += 4;
        E->fune_var_B = Low(Fn.Fune_Func_1);
        if (E->fune_var_D != 0)
            E->fune_var_B = Low(Fn.Fune_Func_2);
        return jp;
    }

    public static ushort* Fune_Instr_5(ushort k, ushort* jp)  // 0xA896B4
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        E->fune_var_A += 4;
        E->fune_var_B = Low(Fn.Fune_Func_1);
        if (E->fune_var_D != 0)
            E->fune_var_B = Low(Fn.Fune_Func_2);
        return jp;
    }

    public static void Fune_Init()  // 0xA896E3
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        E->fune_var_A = addr_off_A896D7;
        E->fune_var_B = Low(Fn.Fune_Func_1);
        ushort v1 = (ushort)(E->fune_parameter_1 & 0xF);
        E->fune_var_D = v1;
        if (v1 != 0)
        {
            E->fune_var_A = addr_off_A896DF;
            E->fune_var_B = Low(Fn.Fune_Func_2);
        }
        if ((E->fune_parameter_1 & 0xF0) != 0)
            E->fune_var_A += 2;
        Fune_Func_4();
        E->fune_var_C = (byte)(E->fune_parameter_2 >> 8);
        E->fune_var_F = (byte)(E->fune_parameter_1 >> 8);
        E->fune_var_E = 0;
    }

    public static void CallFuneFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Fune_Func_1: Fune_Func_1(); return;
            case Fn.Fune_Func_2: Fune_Func_2(); return;
            case Fn.nullsub_247: return;
            case Fn.nullsub_248: return;
            default: Unreachable(); break;
        }
    }

    public static void Fune_Main()  // 0xA89730
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        CallFuneFunc((uint)(E->fune_var_B | 0xA80000));
    }

    public static void Fune_Func_1()  // 0xA89737
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        if ((short)(++E->fune_var_E - E->fune_var_F) >= 0)
        {
            E->fune_var_A -= 4;
            Fune_Func_4();
            E->fune_var_B = Low(Fn.nullsub_247);
            E->fune_var_E = 0;
        }
    }

    public static void Fune_Func_2()  // 0xA8975C
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        E->fune_var_00 = E->fune_var_A;
        if (Fune_Func_3() != 0)
        {
            ushort fune_var_00 = E->fune_var_00;
            E->fune_var_A = fune_var_00;
            fune_var_00 -= 4;
            E->fune_var_00 = fune_var_00;
            E->fune_var_A = fune_var_00;
            Fune_Func_4();
            E->fune_var_B = Low(Fn.nullsub_248);
        }
        E->fune_var_A = E->fune_var_00;
    }

    public static ushort Fune_Func_3()  // 0xA89790
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        return IsSamusWithinEnemy_Y(cur_enemy_index, E->fune_var_C);
    }

    public static void Fune_Func_4()  // 0xA8979B
    {
        Enemy_Fune* E = Get_Fune(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = *(ushort*)RomPtr(0xA8, E->fune_var_A);
    }

    public static void WreckedShipGhost_Init()  // 0xA89AEE
    {
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_Tangible | kEnemyProps_Invisible;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kWreckedShipGhost_Ilist_9A8C;
        E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_6);
        E->wsgt_var_B = (ushort)(g_word_A89AA4 + Code(0xA89B13, 160));
        ushort v2 = swap16(E->@base.palette_index);
        ushort v3 = (ushort)(16 * v2 + 256);
        int n = 16;
        do
        {
            target_palettes[v3 >> 1] = 0;
            v3 += 2;
        }
        while (--n >= 0);
    }

    public static void CallWreckedShipGhost(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.WreckedShipGhost_Func_1: WreckedShipGhost_Func_1(k); return;
            case Fn.WreckedShipGhost_Func_2: WreckedShipGhost_Func_2(k); return;
            case Fn.WreckedShipGhost_Func_4: WreckedShipGhost_Func_4(k); return;
            case Fn.WreckedShipGhost_Func_5: WreckedShipGhost_Func_5(k); return;
            case Fn.WreckedShipGhost_Func_6: WreckedShipGhost_Func_6(k); return;
            case Fn.WreckedShipGhost_Func_7: WreckedShipGhost_Func_7(k); return;
            default: Unreachable(); break;
        }
    }

    public static void WreckedShipGhost_Main()  // 0xA89B3C
    {
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
        CallWreckedShipGhost((uint)(E->wsgt_var_A | 0xA80000), cur_enemy_index);
    }

    public static void WreckedShipGhost_Func_1(ushort k)  // 0xA89B42
    {
        WreckedShipGhost_Func_3(k);
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
        ushort v3 = swap16(E->@base.palette_index);
        ushort v4 = (ushort)(16 * v3 + 256);
        int n = 16;
        int v1 = 16;
        do
        {
            int v5 = v4 >> 1;
            if (Sign16((palette_buffer[v5] & 0x1F) - 31))
            {
                palette_buffer[v5] += 1057;
                --v1;
            }
            v4 += 2;
        }
        while (--n != 0);
        if ((short)(v1 - 16) >= 0)
        {
            E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_2);
            ushort v7 = swap16(E->@base.palette_index);
            ushort v8 = (ushort)(16 * v7 + 256);
            ushort v9 = 0;
            do
            {
                target_palettes[v8 >> 1] = kWreckedShipGhost_Palette[v9 >> 1];
                v8 += 2;
                v9 += 2;
            }
            while ((short)(v9 - 32) < 0);
        }
    }

    public static void WreckedShipGhost_Func_2(ushort k)  // 0xA89BAD
    {
        ushort v4 = WreckedShipGhost_Func_8();
        WreckedShipGhost_Func_3(cur_enemy_index);
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
        if ((E->wsgt_var_B | v4) == 0)
        {
            E->@base.properties &= 0xFAFF;
            E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_5);
            E->wsgt_var_00 = E->@base.y_pos;
            E->wsgt_var_B = 1;
            E->wsgt_var_C = 2;
            E->wsgt_var_01 = 0;
            E->wsgt_var_02 = g_word_A89AA2;
            E->wsgt_var_B = g_word_A89AA6;
            E->wsgt_var_05 = 4;
            ushort v2 = samus_x_pos;
            E->wsgt_var_06 = samus_x_pos;
            E->wsgt_var_07 = v2;
            E->wsgt_var_08 = v2;
            E->wsgt_var_09 = 12;
            ushort v3 = *(ushort*)((byte*)Ptr(ref samus_y_pos) + cur_enemy_index);
            E->wsgt_var_0A = v3;
            E->wsgt_var_0B = v3;
            E->wsgt_var_0C = v3;
            E->wsgt_var_0D = g_word_A89A9E;
            E->wsgt_var_0E = g_word_A89A9C;
        }
    }

    public static void WreckedShipGhost_Func_3(ushort k)  // 0xA89C31
    {
        short v5 = 0;
        Enemy_WreckedShipGhost* E = null;
        ushort wsgt_var_B = 0;
        ushort v3 = 0;
        ushort wsgt_var_C = 0;
        E = Get_WreckedShipGhost(k);
        wsgt_var_B = E->wsgt_var_B;
        if (wsgt_var_B == 0)
            goto LABEL_6;
        v3 = (ushort)(wsgt_var_B - 1);
        E->wsgt_var_B = v3;
        if (v3 != 0)
            goto end_2;
        wsgt_var_C = E->wsgt_var_C;
        v5 = (short)g_word_A89ACC[wsgt_var_C >> 1];
        if (v5 < 0)
        {
            E->wsgt_var_B = 0;
            E->wsgt_var_C = 0;
            return;
        }
        E->wsgt_var_B = (ushort)v5;
        E->wsgt_var_C = (ushort)(wsgt_var_C + 2);
        if ((wsgt_var_C & 2) != 0)
            goto end_1;
        LABEL_6:
        E->@base.properties &= 0xfeff;
        end_1:
        ;
        end_2:
        ;
    }

    public static void WreckedShipGhost_Func_4(ushort k)  // 0xA89C69
    {
        if (WreckedShipGhost_Func_8() == 0)
        {
            Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
            E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_6);
            E->@base.properties |= kEnemyProps_Invisible;
            E->wsgt_var_B = g_word_A89AA4;
        }
    }

    public static void WreckedShipGhost_Func_5(ushort k)  // 0xA89C8A
    {
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(k);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wsgt_var_02 << 16 | E->wsgt_var_01);
        AddToHiLo(&E->wsgt_var_02, &E->wsgt_var_01, (uint)((short)(E->@base.y_pos - E->wsgt_var_00) < 0 ? g_word_A89AA0 : -g_word_A89AA0));
        if (--E->wsgt_var_B == 0)
        {
            E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_4);
            E->@base.properties |= kEnemyProps_Tangible;
            int t = swap16(E->@base.palette_index);
            ushort v9 = (ushort)(16 * t + 256);
            int n = 16;
            do
            {
                target_palettes[v9 >> 1] = 0x7FFF;
                v9 += 2;
            }
            while ((--n & 0x8000) == 0);
        }
    }

    public static void WreckedShipGhost_Func_6(ushort k)  // 0xA89D13
    {
        ushort v3;
        Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(k);
        ushort wsgt_var_B = E->wsgt_var_B;
        if (wsgt_var_B == 0 || After(v3 = (ushort)(wsgt_var_B - 1), (E->wsgt_var_B = v3) == 0))
        {
            E->wsgt_var_B = 1;
            E->wsgt_var_C = 2;
            E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_7);
        }
    }

    public static void WreckedShipGhost_Func_7(ushort k)  // 0xA89D36
    {
        short v2 = 0;
        short v4 = 0;
        short v7 = 0;
        short v9 = 0;
        Enemy_WreckedShipGhost* E = null;
        ushort v10 = 0;
        ushort v3 = 0;
        int v6 = 0;
        ushort v11 = 0;
        ushort v13 = 0;
        E = Get_WreckedShipGhost(k);
        if (!((short)(samus_x_pos - E->wsgt_var_07) < 0 || (short)(samus_x_pos - E->wsgt_var_08) >= 0 || After(v2 = (short)*(ushort*)((byte*)Ptr(ref samus_y_pos) + k), (short)(v2 - E->wsgt_var_0B) < 0) || (short)(v2 - E->wsgt_var_0C) >= 0))
            goto else_2;
        E->wsgt_var_0D = g_word_A89A9E;
        v4 = 0;
        if ((short)(samus_x_pos - E->wsgt_var_06) >= 0)
            v4 = (short)(samus_x_pos == E->wsgt_var_06 ? 4 : 8);
        if (v4 == E->wsgt_var_05)
        {
            v7 = 0;
            v9 = (short)(samus_y_pos - E->wsgt_var_0A);
            if (v9 >= 0)
                v7 = (short)(v9 != 0 ? 24 : 12);
            if (v7 == E->wsgt_var_09)
            {
                v10 = (ushort)(E->wsgt_var_0E - 1);
                E->wsgt_var_0E = v10;
                if (v10 == 0)
                    goto LABEL_13;
            }
            else
            {
                E->wsgt_var_09 = (ushort)v7;
                E->wsgt_var_0E = g_word_A89A9C;
            }
        }
        else
        {
            E->wsgt_var_05 = (ushort)v4;
            E->wsgt_var_0E = g_word_A89A9C;
        }
        goto end_2;
        else_2:
        ;
        v3 = (ushort)(E->wsgt_var_0D - 1);
        E->wsgt_var_0D = v3;
        if (v3 != 0)
            goto end_1;
        E->wsgt_var_05 = 4;
        E->wsgt_var_09 = 12;
        LABEL_13:
        E->wsgt_var_A = Low(Fn.WreckedShipGhost_Func_1);
        E->wsgt_var_0D = g_word_A89A9E;
        E->wsgt_var_0E = g_word_A89A9C;
        v6 = (ushort)(E->wsgt_var_09 + E->wsgt_var_05) >> 1;
        E->@base.x_pos = (ushort)(g_word_A89AA8[v6] + *(ushort*)((byte*)Ptr(ref samus_x_pos) + k));
        E->@base.y_pos = (ushort)(g_word_A89AA8[v6 + 1] + *(ushort*)((byte*)Ptr(ref samus_y_pos) + k));
        return;
        end_1:
        ;
        end_2:
        ;
        v11 = samus_x_pos;
        E->wsgt_var_06 = samus_x_pos;
        E->wsgt_var_07 = (ushort)(v11 - g_word_A89D32);
        E->wsgt_var_08 = (ushort)(g_word_A89D32 + samus_x_pos);
        v13 = samus_y_pos;
        E->wsgt_var_0A = samus_y_pos;
        E->wsgt_var_0B = (ushort)(v13 - g_word_A89D34);
        E->wsgt_var_0C = (ushort)(g_word_A89D34 + samus_y_pos);
    }

    public static ushort WreckedShipGhost_Func_8()  // 0xA89E88
    {
        ushort v0 = 0;
        if (door_transition_flag_enemies == 0)
        {
            Enemy_WreckedShipGhost* E = Get_WreckedShipGhost(cur_enemy_index);
            ushort v2 = swap16(E->@base.palette_index);
            ushort v3 = (ushort)(16 * v2 + 256);
            ushort r20 = (ushort)(16 * v2 + 288);
            do
            {
                int v4 = v3 >> 1;
                if (target_palettes[v4] != palette_buffer[v4])
                {
                    ushort r18 = (ushort)(target_palettes[v4] & 0x1F);
                    ushort v5 = (ushort)(palette_buffer[v4] & 0x1F);
                    if (v5 != r18)
                    {
                        ushort v6;
                        if ((short)(v5 - r18) >= 0)
                            v6 = (ushort)(v5 - 1);
                        else
                            v6 = (ushort)(v5 + 1);
                        r18 = v6;
                        palette_buffer[v4] = (ushort)(v6 | palette_buffer[v4] & 0xFFE0);
                        ++v0;
                    }
                    r18 = (ushort)(target_palettes[v4] & 0x3E0);
                    ushort v7 = (ushort)(palette_buffer[v4] & 0x3E0);
                    if (v7 != r18)
                    {
                        ushort v8;
                        if ((short)(v7 - r18) >= 0)
                            v8 = (ushort)(v7 - 32);
                        else
                            v8 = (ushort)(v7 + 32);
                        palette_buffer[v4] = (ushort)(v8 | palette_buffer[v4] & 0xFC1F);
                        ++v0;
                    }
                    r18 = (ushort)(target_palettes[v4] & 0x7C00);
                    ushort v9 = (ushort)(palette_buffer[v4] & 0x7C00);
                    if (v9 != r18)
                    {
                        ushort v10;
                        if ((short)(v9 - r18) >= 0)
                            v10 = (ushort)(v9 - 1024);
                        else
                            v10 = (ushort)(v9 + 1024);
                        r18 = v10;
                        palette_buffer[v4] = (ushort)(v10 | palette_buffer[v4] & 0x83FF);
                        ++v0;
                    }
                }
                v3 += 2;
            }
            while ((short)(v3 - r20) < 0);
        }
        return v0;
    }

    public static ushort* YappingMaw_Instr_2(ushort k, ushort* jp)  // 0xA8A0C7
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0AB;
        E->ymw_var_33 = g_word_A8A0AD;
        return jp;
    }

    public static ushort* YappingMaw_Instr_4(ushort k, ushort* jp)  // 0xA8A0D9
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0C3;
        E->ymw_var_33 = g_word_A8A0C5;
        return jp;
    }

    public static ushort* YappingMaw_Instr_5(ushort k, ushort* jp)  // 0xA8A0EB
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0B3;
        E->ymw_var_33 = g_word_A8A0B5;
        return jp;
    }

    public static ushort* YappingMaw_Instr_7(ushort k, ushort* jp)  // 0xA8A0FD
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0BB;
        E->ymw_var_33 = g_word_A8A0BD;
        return jp;
    }

    public static ushort* YappingMaw_Instr_3(ushort k, ushort* jp)  // 0xA8A10F
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0A7;
        E->ymw_var_33 = g_word_A8A0A9;
        return jp;
    }

    public static ushort* YappingMaw_Instr_6(ushort k, ushort* jp)  // 0xA8A121
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_32 = g_word_A8A0B7;
        E->ymw_var_33 = g_word_A8A0B9;
        return jp;
    }

    public static ushort* YappingMaw_Instr_1(ushort k, ushort* jp)  // 0xA8A133
    {
        if (Get_YappingMaw(cur_enemy_index)->ymw_var_36 == 0)
            QueueSfx2_Max6(0x2F);
        return jp;
    }

    public static void YappingMaw_Init()  // 0xA8A148
    {
        short v1;
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_0C = E->@base.x_pos;
        E->ymw_var_0D = E->@base.y_pos;
        E->ymw_var_00 = 0;
        E->ymw_var_01 = 0;
        E->ymw_var_02 = 0;
        E->ymw_var_03 = 0;
        E->ymw_var_04 = 0;
        E->ymw_var_05 = 0;
        E->ymw_var_06 = 0;
        E->ymw_var_07 = 0;
        E->ymw_var_30 = 0;
        E->ymw_var_F = E->ymw_parameter_1;
        E->ymw_var_E = 64;
        E->@base.current_instruction = addr_kYappingMaw_Ilist_9F6F;
        ushort R36 = 57;
        ushort R34 = 8;
        if (E->ymw_parameter_2 == 0)
        {
            E->@base.current_instruction = addr_kYappingMaw_Ilist_9FC7;
            R36 = 56;
            R34 = 0xfff8;
        }
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->ymw_var_A = Low(Fn.YappingMaw_Func_1);
        E->ymw_var_45 = (ushort)(E->@base.palette_index & 0xE00);
        v1 = 3;
        E->ymw_var_44 = 3;
        do
        {
            SpawnEprojWithGfx((ushort)v1, cur_enemy_index, addr_kEproj_YappingMawsBody);
            v1 = (short)(E->ymw_var_44 - 1);
            E->ymw_var_44 = (ushort)v1;
        }
        while (v1 >= 0);
        ushort v3 = (ushort)(E->@base.vram_tiles_index | E->@base.palette_index);
        E->ymw_var_47 = v3;
        E->ymw_var_46 = CreateSpriteAtPos(E->@base.x_pos, (ushort)(R34 + E->@base.y_pos), R36, v3);
    }

    public static void CallYappingMawFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.YappingMaw_Func_1: YappingMaw_Func_1(); return;
            case Fn.YappingMaw_Func_2: YappingMaw_Func_2(); return;
            case Fn.YappingMaw_Func_8: YappingMaw_Func_8(); return;
            case Fn.YappingMaw_Func_11: YappingMaw_Func_11(); return;
            default: Unreachable(); break;
        }
    }

    public static void YappingMaw_Main()  // 0xA8A211
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        --E->ymw_var_35;
        E->ymw_var_36 = CheckIfEnemyIsOnScreen();
        CallYappingMawFunc((uint)(E->ymw_var_A | 0xA80000));
        YappingMaw_Func_15();
        YappingMaw_Func_14();
        YappingMaw_Func_13();
        YappingMaw_Func_12();
    }

    public static void YappingMaw_Func_1()  // 0xA8A235
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        PairU16 pair = EnemyFunc_ACA8(new Point16U { x = E->@base.x_pos, y = E->@base.y_pos }, new Point16U { x = samus_x_pos, y = samus_y_pos });
        ushort v2 = Abs16(pair.k);
        E->ymw_var_08 = v2;
        if (Sign16(v2 - 32))
            E->ymw_var_35 = 48;
        else if ((short)(v2 - E->ymw_var_F) < 0)
        {
            if (!Sign16(E->ymw_var_08 - 64))
                E->ymw_var_08 = 64;
            E->ymw_var_0A = pair.j;
            E->ymw_var_A = Low(Fn.YappingMaw_Func_2);
        }
    }

    public static void YappingMaw_Func_2()  // 0xA8A28C
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_B = 0;
        E->ymw_var_C = 0;
        E->ymw_var_D = 0;
        E->ymw_var_09 = (ushort)(E->ymw_var_08 >> 1);
        ushort v1 = (byte)(64 - E->ymw_var_0A);
        E->ymw_var_0B = v1;
        if (Sign16(v1 - 128))
            E->ymw_var_2F = 0;
        else
            E->ymw_var_2F = 1;
        YappingMaw_Func_3();
        ushort v2 = (ushort)(2 * ((byte)(E->ymw_var_0A + 16) >> 5));
        E->ymw_var_34 = v2;
        E->@base.current_instruction = g_off_A8A097[v2 >> 1];
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->ymw_var_32 = *(ushort*)((byte*)Ptr(ref g_word_A8A0A7) + (ushort)(2 * v2));
        E->ymw_var_33 = *(ushort*)((byte*)Ptr(ref g_word_A8A0A9) + (ushort)(2 * v2));
        E->ymw_var_A = Low(Fn.YappingMaw_Func_8);
    }

    public static void YappingMaw_Func_3()  // 0xA8A310
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        E->ymw_var_0E = YappingMaw_Func_16(0x80, E->ymw_var_09);
        E->ymw_var_0F = YappingMaw_Func_17(0x80, (ushort)(E->ymw_var_09 >> 1));
    }

    public static void YappingMaw_Func_4()  // 0xA8A339
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        ushort varE32 = E->ymw_var_00;
        E->ymw_var_10 = YappingMaw_Func_16(0, varE32);
        E->ymw_var_11 = YappingMaw_Func_17(0, varE32);
        E->ymw_var_27 = (ushort)(YappingMaw_Func_16(E->ymw_var_0B, varE32) - E->ymw_var_10);
        E->ymw_var_28 = (ushort)(YappingMaw_Func_17(E->ymw_var_0B, varE32) - E->ymw_var_11);
    }

    public static void YappingMaw_Func_5()  // 0xA8A37C
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        ushort varE32 = E->ymw_var_02;
        E->ymw_var_10 = YappingMaw_Func_16(0, varE32);
        E->ymw_var_11 = YappingMaw_Func_17(0, varE32);
        E->ymw_var_29 = (ushort)(YappingMaw_Func_16(E->ymw_var_0B, varE32) - E->ymw_var_10);
        E->ymw_var_2A = (ushort)(YappingMaw_Func_17(E->ymw_var_0B, varE32) - E->ymw_var_11);
    }

    public static void YappingMaw_Func_6()  // 0xA8A3BF
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        ushort varE32 = E->ymw_var_04;
        E->ymw_var_10 = YappingMaw_Func_16(0, varE32);
        E->ymw_var_11 = YappingMaw_Func_17(0, varE32);
        E->ymw_var_2B = (ushort)(YappingMaw_Func_16(E->ymw_var_0B, varE32) - E->ymw_var_10);
        E->ymw_var_2C = (ushort)(YappingMaw_Func_17(E->ymw_var_0B, varE32) - E->ymw_var_11);
    }

    public static void YappingMaw_Func_7()  // 0xA8A402
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        ushort varE32 = E->ymw_var_06;
        E->ymw_var_10 = YappingMaw_Func_16(0, varE32);
        E->ymw_var_11 = YappingMaw_Func_17(0, varE32);
        E->ymw_var_2D = (ushort)(YappingMaw_Func_16(E->ymw_var_0B, varE32) - E->ymw_var_10);
        E->ymw_var_2E = (ushort)(YappingMaw_Func_17(E->ymw_var_0B, varE32) - E->ymw_var_11);
    }

    public static void YappingMaw_Func_8()  // 0xA8A445
    {
        Enemy_YappingMaw* E = null;
        ushort r20 = 0;
        ushort varE32 = 0;
        E = Get_YappingMaw(cur_enemy_index);
        r20 = (ushort)(E->ymw_var_B >> 2);
        if (E->ymw_var_2F != 0)
        {
            E->ymw_var_21 = (ushort)(128 + r20);
            E->ymw_var_22 = (ushort)(128 + r20 * 2);
            E->ymw_var_23 = (ushort)(128 + r20 * 3);
            E->ymw_var_24 = (ushort)(128 + r20 * 4);
        }
        else
        {
            E->ymw_var_21 = (ushort)(128 - r20);
            E->ymw_var_22 = (ushort)(128 - r20 * 2);
            E->ymw_var_23 = (ushort)(128 - r20 * 3);
            E->ymw_var_24 = (ushort)(128 - r20 * 4);
        }
        varE32 = E->ymw_var_09;
        E->ymw_var_00 = (ushort)(YappingMaw_Func_16(E->ymw_var_21, varE32) - E->ymw_var_0E);
        E->ymw_var_02 = (ushort)(YappingMaw_Func_16(E->ymw_var_22, varE32) - E->ymw_var_0E);
        E->ymw_var_04 = (ushort)(YappingMaw_Func_16(E->ymw_var_23, varE32) - E->ymw_var_0E);
        E->ymw_var_06 = (ushort)(YappingMaw_Func_16(E->ymw_var_24, varE32) - E->ymw_var_0E);
        varE32 = (ushort)(E->ymw_var_09 >> 1);
        E->ymw_var_01 = (ushort)(YappingMaw_Func_17(E->ymw_var_21, varE32) - E->ymw_var_0F);
        E->ymw_var_03 = (ushort)(YappingMaw_Func_17(E->ymw_var_22, varE32) - E->ymw_var_0F);
        E->ymw_var_05 = (ushort)(YappingMaw_Func_17(E->ymw_var_23, varE32) - E->ymw_var_0F);
        E->ymw_var_07 = (ushort)(YappingMaw_Func_17(E->ymw_var_24, varE32) - E->ymw_var_0F);
        YappingMaw_Func_4();
        YappingMaw_Func_5();
        YappingMaw_Func_6();
        YappingMaw_Func_7();
        E->ymw_var_00 += E->ymw_var_27;
        E->ymw_var_01 += E->ymw_var_28;
        E->ymw_var_02 += E->ymw_var_29;
        E->ymw_var_03 += E->ymw_var_2A;
        E->ymw_var_04 += E->ymw_var_2B;
        E->ymw_var_05 += E->ymw_var_2C;
        E->ymw_var_06 += E->ymw_var_2D;
        E->ymw_var_07 += E->ymw_var_2E;
        E->@base.x_pos = (ushort)(E->ymw_var_06 + E->ymw_var_0C);
        E->@base.y_pos = (ushort)(E->ymw_var_07 + E->ymw_var_0D);
        YappingMaw_Func_9(cur_enemy_index);
        if (!!Sign16(E->ymw_var_B))
            goto end_1;
        if (!Sign16(E->ymw_var_B - 128))
        {
            E->ymw_var_B = 128;
            E->ymw_var_C = 0;
            E->ymw_var_D += 4;
        }
        LABEL_19:
        if (E->ymw_var_30 != 0)
            YappingMaw_Func_10();
        return;
        end_1:
        ;
        E->ymw_var_A = Low(Fn.YappingMaw_Func_11);
        E->ymw_var_35 = 48;
        if (E->ymw_var_34 == 4)
            E->@base.current_instruction = addr_kYappingMaw_Ilist_A01F;
        else if (E->ymw_var_34 == 12)
            E->@base.current_instruction = addr_kYappingMaw_Ilist_A03D;
        else
            E->@base.current_instruction = addr_off_A8A025;
        if (E->ymw_parameter_2 == 0)
        {
            if (E->ymw_var_34 == 4)
                E->@base.current_instruction = addr_kYappingMaw_Ilist_A05B;
            else
            {
                if (E->ymw_var_34 != 12)
                {
                    E->@base.current_instruction = addr_off_A8A061;
                    return;
                }
                E->@base.current_instruction = addr_kYappingMaw_Ilist_A079;
            }
            goto LABEL_19;
        }
    }

    public static void YappingMaw_Func_9(ushort k)  // 0xA8A63E
    {
        Enemy_YappingMaw* E = Get_YappingMaw(k);
        int v2 = E->ymw_var_D >> 1;
        AddToHiLo(&E->ymw_var_B, &E->ymw_var_C, (uint)kCommonEnemySpeeds_Quadratic[v2 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v2]);
        E->ymw_var_D += 8;
    }

    public static void YappingMaw_Func_10()  // 0xA8A665
    {
        CallSomeSamusCode(3);
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        samus_x_pos = (ushort)(E->ymw_var_32 + E->@base.x_pos);
        samus_y_pos = (ushort)(E->ymw_var_33 + E->@base.y_pos);
        EnemyFunc_B7A1();
    }

    public static void YappingMaw_Func_11()  // 0xA8A68A
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        if (E->ymw_var_30 != 0)
            YappingMaw_Func_10();
        if ((--E->ymw_var_E & 0x8000) != 0 && samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
        {
            samus_input_handler = Low(Fn.Samus_InputHandler_E913);
            E->ymw_var_30 = 0;
            E->ymw_var_35 = 48;
            E->ymw_var_E = 64;
            E->ymw_var_A = Low(Fn.YappingMaw_Func_1);
        }
    }

    public static void YappingMaw_Func_12()  // 0xA8A6C4
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        int v1 = E->ymw_var_40 >> 1;
        eproj_x_pos[v1] = E->ymw_var_0C;
        eproj_y_pos[v1] = E->ymw_var_0D;
    }

    public static void YappingMaw_Func_13()  // 0xA8A6DB
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        int v1 = E->ymw_var_41 >> 1;
        eproj_x_pos[v1] = (ushort)(E->ymw_var_00 + E->ymw_var_0C);
        eproj_y_pos[v1] = (ushort)(E->ymw_var_01 + E->ymw_var_0D);
    }

    public static void YappingMaw_Func_14()  // 0xA8A6FC
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        int v1 = E->ymw_var_42 >> 1;
        eproj_x_pos[v1] = (ushort)(E->ymw_var_02 + E->ymw_var_0C);
        eproj_y_pos[v1] = (ushort)(E->ymw_var_03 + E->ymw_var_0D);
    }

    public static void YappingMaw_Func_15()  // 0xA8A71D
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        int v1 = E->ymw_var_43 >> 1;
        eproj_x_pos[v1] = (ushort)(E->ymw_var_04 + E->ymw_var_0C);
        eproj_y_pos[v1] = (ushort)(E->ymw_var_05 + E->ymw_var_0D);
    }

    public static ushort YappingMaw_Func_16(ushort a, ushort varE32)  // 0xA8A73E
    {
        return YappingMaw_Func_17((ushort)(a - 64), varE32);
    }

    public static ushort YappingMaw_Func_17(ushort a, ushort varE32)  // 0xA8A742
    {
        short v1;
        ushort r20 = 0;
        ushort r22 = 0;
        v1 = (short)kSine16bit[(byte)-a];
        if (v1 < 0)
        {
            v1 = (short)-v1;
            ++r20;
        }
        WriteReg(WRMPYA, (byte)((ushort)v1 >> 8));
        if ((byte)varE32 != 0)
        {
            ushort prod = Mult8x8((byte)((ushort)v1 >> 8), (byte)varE32);
            r22 = (ushort)(2 * ((prod & 0xFF00) >> 8));
            if (r20 != 0)
                r22 = (ushort)(2 * ((ushort)-prod >> 8) | 0xFF00);
        }
        return r22;
    }

    public static void YappingMaw_Touch()  // 0xA8A799
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        if ((E->ymw_var_35 & 0x8000) != 0 && E->ymw_var_30 == 0)
        {
            E->ymw_var_35 = 0;
            E->ymw_var_30 = 1;
            samus_input_handler = Low(Fn.nullsub_152);
        }
    }

    public static void YappingMaw_Shot()  // 0xA8A7BD
    {
        NormalEnemyShotAi();
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        if (E->@base.health != 0)
        {
            if (E->@base.frozen_timer != 0)
            {
                if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
                    samus_input_handler = Low(Fn.Samus_InputHandler_E913);
                E->ymw_var_30 = 0;
            }
        }
        else
        {
            *(ushort*)((byte*)eproj_id + E->ymw_var_40) = 0;
            *(ushort*)((byte*)eproj_id + E->ymw_var_41) = 0;
            *(ushort*)((byte*)eproj_id + E->ymw_var_42) = 0;
            *(ushort*)((byte*)eproj_id + E->ymw_var_43) = 0;
            sprite_instr_list_ptrs[E->ymw_var_46 >> 1] = 0;
            if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
                samus_input_handler = Low(Fn.Samus_InputHandler_E913);
            Get_YappingMaw(cur_enemy_index)->ymw_var_30 = 0;
        }
    }

    public static void YappingMaw_Frozen()  // 0xA8A835
    {
        Enemy_NormalFrozenAI_A8();
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        YappingMaw_Func_18(E->ymw_var_40);
        YappingMaw_Func_18(E->ymw_var_41);
        YappingMaw_Func_18(E->ymw_var_42);
        YappingMaw_Func_18(E->ymw_var_43);
        YappingMaw_Func_19();
    }

    public static void YappingMaw_Func_18(ushort j)  // 0xA8A85D
    {
        int v1 = j >> 1;
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        eproj_gfx_idx[v1] = (ushort)(E->ymw_var_45 | eproj_gfx_idx[v1] & 0xF1FF);
        if (E->@base.frozen_timer != 0)
        {
            eproj_gfx_idx[v1] = (ushort)(eproj_gfx_idx[v1] & 0xF1FF | 0xC00);
            ushort frozen_timer = E->@base.frozen_timer;
            if (Sign16(frozen_timer - 90))
                if ((frozen_timer & 2) == 0)
                    eproj_gfx_idx[v1] = (ushort)(E->ymw_var_45 | eproj_gfx_idx[v1] & 0xF1FF);
        }
    }

    public static void YappingMaw_Func_19()  // 0xA8A899
    {
        Enemy_YappingMaw* E = Get_YappingMaw(cur_enemy_index);
        ushort r18 = E->ymw_var_45;
        ushort r20 = E->ymw_var_46;
        sprite_palettes[r20 >> 1] = (ushort)(r18 | sprite_palettes[r20 >> 1] & 0xF1FF);
        if (E->@base.frozen_timer != 0)
        {
            sprite_palettes[r20 >> 1] = (ushort)(sprite_palettes[r20 >> 1] & 0xF1FF | 0xC00);
            ushort frozen_timer = E->@base.frozen_timer;
            if (Sign16(frozen_timer - 90))
                if ((frozen_timer & 2) == 0)
                    sprite_palettes[r20 >> 1] = (ushort)(r18 | sprite_palettes[r20 >> 1] & 0xF1FF);
        }
    }

    public static void Kago_Init()  // 0xA8AB46
    {
        Enemy_Kago* E = Get_Kago(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->kago_var_E = 0;
        E->@base.current_instruction = addr_kKago_Ilist_AB1E;
        E->kago_var_A = Low(Fn.Kago_Func_1);
        E->kago_var_F = 0;
        E->kago_var_04 = E->kago_parameter_1;
    }

    public static void CallKagoFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Kago_Func_1: Kago_Func_1(k); return;
            case Fn.nullsub_306: return;
            default: Unreachable(); break;
        }
    }

    public static void Kago_Main()  // 0xA8AB75
    {
        Enemy_Kago* E = Get_Kago(cur_enemy_index);
        CallKagoFunc((uint)(E->kago_var_A | 0xA80000), cur_enemy_index);
    }

    public static void Kago_Func_1(ushort k)  // 0xA8AB7B
    {
        Get_Kago(k)->kago_var_A = Low(Fn.nullsub_306);
    }

    public static void Kago_Shot()  // 0xA8AB83
    {
        short v2;
        NormalEnemyShotAi();
        earthquake_type = Code(0xA8AB89, 2);
        earthquake_timer = Code(0xA8AB8F, 16);
        Enemy_Kago* E = Get_Kago(cur_enemy_index);
        if (E->kago_var_B == 0)
        {
            E->kago_var_B = 1;
            E->@base.current_instruction = addr_kKago_Ilist_AB32;
            E->@base.instruction_timer = 1;
        }
        v2 = (short)(E->kago_var_04 - 1);
        E->kago_var_04 = (ushort)v2;
        if (v2 < 0)
        {
            EnemyDeathAnimation(cur_enemy_index, 4);
            E->kago_var_F = 1;
        }
        SpawnEprojWithGfx(E->@base.y_pos, cur_enemy_index, addr_loc_A8D02E);
    }

    public static ushort* NorfairLavaMan_Instr_1(ushort k, ushort* jp)  // 0xA8AE12
    {
        if (CheckIfEnemyIsOnScreen() == 0)
            QueueSfx2_Max6(jp[0]);
        return jp + 1;
    }

    public static ushort* NorfairLavaMan_Instr_8(ushort k, ushort* jp)  // 0xA8AE26
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ++E->@base.y_pos;
        ++E->@base.y_pos;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_14(ushort k, ushort* jp)  // 0xA8AE30
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        --E->@base.y_pos;
        --E->@base.y_pos;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_2(ushort k, ushort* jp)  // 0xA8AE3A
    {
        Get_NorfairLavaMan(cur_enemy_index)->nlmn_var_01 = 1;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_7(ushort k, ushort* jp)  // 0xA8AE45
    {
        Get_NorfairLavaMan(cur_enemy_index)->nlmn_var_01 = 0;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_10(ushort k, ushort* jp)  // 0xA8AE50
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        --E->@base.y_pos;
        Enemy_NorfairLavaMan* E1 = Get_NorfairLavaMan(cur_enemy_index + 64);
        --E1->@base.y_pos;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_12(ushort k, ushort* jp)  // 0xA8AE5A
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ++E->@base.y_pos;
        Enemy_NorfairLavaMan* E1 = Get_NorfairLavaMan(cur_enemy_index + 64);
        ++E1->@base.y_pos;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_9(ushort k, ushort* jp)  // 0xA8AE64
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ushort v4 = (ushort)(E->nlmn_var_03 + 24);
        E->@base.y_pos = v4;
        Enemy_NorfairLavaMan* E1 = Get_NorfairLavaMan(cur_enemy_index + 64);
        E1->@base.y_pos = v4;
        E1->@base.properties &= 0xfeff;
        Enemy_NorfairLavaMan* E2 = Get_NorfairLavaMan(cur_enemy_index + 128);
        E2->@base.properties &= 0xfeff;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_11(ushort k, ushort* jp)  // 0xA8AE88
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ushort nlmn_var_03 = E->nlmn_var_03;
        E->@base.y_pos = nlmn_var_03;
        Get_NorfairLavaMan(cur_enemy_index + 64)->@base.y_pos = nlmn_var_03;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_13(ushort k, ushort* jp)  // 0xA8AE96
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ushort v4 = (ushort)(E->nlmn_var_03 + 4);
        E->@base.y_pos = v4;
        Enemy_NorfairLavaMan* E1 = Get_NorfairLavaMan(cur_enemy_index + 64);
        E1->@base.y_pos = v4;
        E1->@base.properties |= 0x100;
        Enemy_NorfairLavaMan* E2 = Get_NorfairLavaMan(cur_enemy_index + 128);
        E2->@base.properties |= 0x100;
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_5(ushort k, ushort* jp)  // 0xA8AEBA
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        SpawnEprojWithGfx(E->nlmn_var_B, cur_enemy_index, addr_kEproj_LavaThrownByLavaman);
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_15(ushort k, ushort* jp)  // 0xA8AECA
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->nlmn_var_12 + 8);
        E->@base.y_pos = (ushort)(E->nlmn_var_13 - 4);
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_4(ushort k, ushort* jp)  // 0xA8AEE4
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->nlmn_var_12 - 8);
        E->@base.y_pos = (ushort)(E->nlmn_var_13 - 4);
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_16(ushort k, ushort* jp)  // 0xA8AEFE
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->nlmn_var_12 + 8);
        E->@base.y_pos = (ushort)(E->nlmn_var_13 - 8);
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_6(ushort k, ushort* jp)  // 0xA8AF18
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->@base.x_pos = (ushort)(E->nlmn_var_12 - 8);
        E->@base.y_pos = (ushort)(E->nlmn_var_13 - 4);
        return jp;
    }

    public static ushort* NorfairLavaMan_Instr_3(ushort k, ushort* jp)  // 0xA8AF44
    {
        Get_NorfairLavaMan(cur_enemy_index)->nlmn_var_04 = 256;
        return jp;
    }

    public static void NorfairLavaMan_Init()  // 0xA8AF8B
    {
        ushort v0 = (ushort)(2 * Get_NorfairLavaMan(cur_enemy_index)->nlmn_parameter_1);
        g_off_A8AF4F[Within(v0 >> 1, g_off_A8AF4F.Length)]();
        NorfairLavaMan_Func_4();
        NorfairLavaMan_Func_5(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_1()  // 0xA8AF9D
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->nlmn_var_C = 0;
        E->nlmn_var_00 = 0;
        E->nlmn_var_02 = 0;
        E->nlmn_var_03 = E->@base.y_pos;
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
            E->nlmn_var_00 = 1;
        E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AC9C;
        if (E->nlmn_var_00 == 0)
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD3C;
        NorfairLavaMan_Func_20();
        E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_7);
    }

    public static void NorfairLavaMan_Func_2()  // 0xA8AFE2
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->nlmn_var_03 = E->@base.y_pos;
        E->nlmn_var_C = 0;
        E->nlmn_var_0C = 0;
        E->nlmn_var_0D = 1;
        E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_ADDC;
        NorfairLavaMan_Func_20();
        E->@base.y_pos += 32;
        E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_10);
        E->@base.properties |= kEnemyProps_Invisible;
    }

    public static void NorfairLavaMan_Func_3()  // 0xA8B020
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->nlmn_var_03 = E->@base.y_pos;
        E->nlmn_var_11 = E->@base.x_pos;
        E->nlmn_var_C = 0;
        E->nlmn_var_04 = 0;
        E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AE0C;
        NorfairLavaMan_Func_20();
        E->@base.y_pos += 32;
        E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_15);
        E->@base.properties |= kEnemyProps_Invisible;
    }

    public static void NorfairLavaMan_Func_4()  // 0xA8B05E
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        int v1 = 8 * (byte)(E->nlmn_parameter_2 >> 8) >> 1;
        E->nlmn_var_08 = kCommonEnemySpeeds_Linear[v1];
        E->nlmn_var_07 = kCommonEnemySpeeds_Linear[v1 + 1];
        E->nlmn_var_0A = kCommonEnemySpeeds_Linear[v1 + 2];
        E->nlmn_var_09 = kCommonEnemySpeeds_Linear[v1 + 3];
    }

    public static void NorfairLavaMan_Func_5(ushort k)  // 0xA8B088
    {
        enemy_gfx_drawn_hook.addr = Low(Fn.NorfairLavaMan_Func_6);
        *(ushort*)Ptr(ref enemy_gfx_drawn_hook.bank) = 168;
        variables_for_enemy_graphics_drawn_hook[0] = (ushort)(((ushort)(Get_NorfairLavaMan(k)->@base.palette_index & 0xE00) >> 4) + 256);
        variables_for_enemy_graphics_drawn_hook[2] = 8;
        variables_for_enemy_graphics_drawn_hook[1] = 0;
    }

    public static void NorfairLavaMan_Func_6()  // 0xA8B0B2
    {
        if (door_transition_flag_enemies == 0 && --variables_for_enemy_graphics_drawn_hook[2] == 0)
        {
            variables_for_enemy_graphics_drawn_hook[2] = 8;
            ++variables_for_enemy_graphics_drawn_hook[1];
            int v0 = (ushort)(32 * (variables_for_enemy_graphics_drawn_hook[1] & 3)) >> 1;
            ushort r18 = kNorfairLavaMan_Palette[v0 + 9];
            ushort r20 = kNorfairLavaMan_Palette[v0 + 10];
            ushort r22 = kNorfairLavaMan_Palette[v0 + 11];
            ushort r24 = kNorfairLavaMan_Palette[v0 + 12];
            int v1 = variables_for_enemy_graphics_drawn_hook[0] >> 1;
            palette_buffer[v1 + 9] = r18;
            palette_buffer[v1 + 10] = r20;
            palette_buffer[v1 + 11] = r22;
            palette_buffer[v1 + 12] = r24;
        }
    }

    public static void NorfairLavaMan_Main()  // 0xA8B10A
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        --E->nlmn_var_04;
        CallEnemyPreInstr((uint)(E->nlmn_var_F | 0xA80000));
    }

    public static void NorfairLavaMan_Func_7(ushort k)  // 0xA8B11A
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        E->nlmn_var_00 = 0;
        E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AC9C;
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
        {
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD3C;
            E->nlmn_var_00 = 1;
        }
        NorfairLavaMan_Func_20();
        Enemy_NorfairLavaMan* E2 = Get_NorfairLavaMan(cur_enemy_index + 128);
        if ((E2->nlmn_var_04 & 0x8000) != 0)
        {
            E2->nlmn_var_04 = 0;
            if (IsSamusWithinEnemy_X(cur_enemy_index, (byte)E->nlmn_parameter_2) != 0)
            {
                E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_ACDE;
                if (E->nlmn_var_00 != 0)
                    E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD7E;
                NorfairLavaMan_Func_20();
                E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_8);
            }
        }
    }

    public static void NorfairLavaMan_Func_8(ushort k)  // 0xA8B175
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        if (E->nlmn_var_01 == 0)
        {
            E->nlmn_var_02 = 1;
            Get_NorfairLavaMan(cur_enemy_index + 64)->nlmn_var_0D = 0;
            E->nlmn_var_F = Low(Fn.sub_A8B193);
        }
    }

    public static void sub_A8B193(ushort k)  // 0xA8B193
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        if (E->nlmn_var_02 == 0)
        {
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD0C;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
                E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_ADAC;
            NorfairLavaMan_Func_20();
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_9);
        }
    }

    public static void NorfairLavaMan_Func_9(ushort k)  // 0xA8B1B8
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        if (E->nlmn_var_01 == 0)
        {
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AC9C;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
                E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD3C;
            NorfairLavaMan_Func_20();
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_7);
        }
    }

    public static void NorfairLavaMan_Func_10(ushort k)  // 0xA8B1DD
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        if (E->nlmn_var_0D == 0)
        {
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_11);
            E->nlmn_var_E = 0;
            E->nlmn_var_0D = 0;
            E->nlmn_var_B = 2;
            E->@base.y_pos = E->nlmn_var_03;
        }
    }

    public static void NorfairLavaMan_Func_11(ushort k)  // 0xA8B204
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        EnemySpawnData* v3 = gEnemySpawnData(cur_enemy_index);
        uint v = (uint)(v3[31].ypos2 + E->@base.y_subpos);
        E->@base.y_subpos = (ushort)v;
        E->@base.y_pos += (ushort)(v3[31].field_14 + (v >> 16));
        E->nlmn_var_E += (ushort)(v3[31].field_14 + (v >> 16));
        NorfairLavaMan_Func_12(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_12(ushort k)  // 0xA8B230
    {
        int v3 = 0;
        Enemy_NorfairLavaMan* E = null;
        ushort nlmn_var_B = 0;
        E = Get_NorfairLavaMan(k);
        if (!Sign16(-E->nlmn_var_E - 108))
        { }
        nlmn_var_B = E->nlmn_var_B;
        if (!Sign16(-E->nlmn_var_E - 108) || After(v3 = nlmn_var_B >> 1, (short)(E->@base.y_pos - g_word_A8AF79[v3] - samus_y_pos) < 0))
        {
            E->nlmn_var_F = Low(Fn.sub_A8B291);
            E->nlmn_var_0C = 1;
            if ((short)(-E->nlmn_var_E - g_word_A8AF55[nlmn_var_B >> 1]) < 0)
                return;
            goto LABEL_6;
        }
        if (!((short)(-E->nlmn_var_E - g_word_A8AF55[v3]) >= 0))
            goto end_1;
        LABEL_6:
        ++E->nlmn_var_B;
        ++E->nlmn_var_B;
        E->@base.y_pos += 8;
        E->nlmn_var_D = g_off_A8AF67[E->nlmn_var_B >> 1];
        NorfairLavaMan_Func_20();
        end_1:
        ;
    }

    public static void sub_A8B291(ushort k)  // 0xA8B291
    {
    }

    public static void NorfairLavaMan_Func_13()  // 0xA8B295
    {
        EnemySpawnData* v2;
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        v2 = gEnemySpawnData(cur_enemy_index);
        bool v4 = __CFADD__uint16(v2[31].field_E, E->@base.y_subpos);
        E->@base.y_subpos = (ushort)(v2[31].field_E + E->@base.y_subpos);
        E->@base.y_pos += (ushort)(v2[31].xpos2 + (v4 ? 1 : 0));
        E->nlmn_var_E += (ushort)(v2[31].xpos2 + (v4 ? 1 : 0));
        NorfairLavaMan_Func_14(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_14(ushort k)  // 0xA8B2C5
    {
        short nlmn_var_E;
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(k);
        nlmn_var_E = (short)E->nlmn_var_E;
        if (nlmn_var_E >= 0)
        {
            E->nlmn_var_0D = 1;
            gEnemySpawnData(k)[31].field_4 = 0;
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_10);
        }
        else if ((short)(-nlmn_var_E - g_word_A8AF55[(ushort)(E->nlmn_var_B - 2) >> 1]) < 0)
        {
            E->nlmn_var_B -= 2;
            E->@base.y_pos -= 8;
            E->nlmn_var_D = g_off_A8AF67[E->nlmn_var_B >> 1];
            NorfairLavaMan_Func_20();
        }
    }

    public static void NorfairLavaMan_Func_15(ushort k)  // 0xA8B30D
    {
        if (enemy_drawing_queue[(cur_enemy_index >> 1) + 87] == Low(Fn.NorfairLavaMan_Func_8))
            Get_NorfairLavaMan(cur_enemy_index)->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_17);
    }

    public static void NorfairLavaMan_Func_16(ushort k)  // 0xA8B31F
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        if (E->nlmn_var_01 == 0)
        {
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AE0C;
            NorfairLavaMan_Func_20();
            enemy_drawing_queue_sizes[(cur_enemy_index >> 1) + 5] = Low(Fn.NorfairLavaMan_Func_13);
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_18);
            gEnemySpawnData(cur_enemy_index)[31].field_18 = 0;
            E->@base.x_pos = E->nlmn_var_12;
            E->@base.y_pos = E->nlmn_var_13;
        }
        NorfairLavaMan_Func_19(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_17(ushort k)  // 0xA8B356
    {
        if (gEnemySpawnData(cur_enemy_index)[31].field_18 != 0)
        {
            Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
            E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_ACB0;
            E->nlmn_var_B = 0;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            {
                E->nlmn_var_D = addr_kNorfairLavaMan_Ilist_AD50;
                E->nlmn_var_B = 1;
            }
            NorfairLavaMan_Func_20();
            E->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_16);
            E->nlmn_var_12 = E->@base.x_pos;
            E->nlmn_var_13 = E->@base.y_pos;
        }
        else
            Get_NorfairLavaMan(cur_enemy_index)->@base.y_pos = (ushort)(enemy_drawing_queue[(cur_enemy_index >> 1) + 93] - g_word_A8AF79[enemy_drawing_queue_sizes[(cur_enemy_index >> 1) + 1] >> 1]);
        NorfairLavaMan_Func_19(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_18(ushort k)  // 0xA8B3A7
    {
        int v1 = cur_enemy_index >> 1;
        if (enemy_drawing_queue[v1 + 87] == Low(Fn.NorfairLavaMan_Func_7))
            Get_NorfairLavaMan(cur_enemy_index)->nlmn_var_F = Low(Fn.NorfairLavaMan_Func_15);
        else
            Get_NorfairLavaMan(cur_enemy_index)->@base.y_pos = (ushort)(enemy_drawing_queue[v1 + 93] - g_word_A8AF79[enemy_drawing_queue_sizes[v1 + 1] >> 1]);
        NorfairLavaMan_Func_19(cur_enemy_index);
    }

    public static void NorfairLavaMan_Func_19(ushort k)  // 0xA8B3CB
    {
        int v1 = k >> 1;
        ushort v2 = (ushort)(enemy_drawing_queue[v1 + 61] - Get_NorfairLavaMan(k)->@base.y_pos + 2);
        enemy_drawing_queue[v1 + 64] = v2;
        if (Sign16(v2 - 8))
            enemy_drawing_queue[v1 + 64] = 8;
    }

    public static void NorfairLavaMan_Func_20()  // 0xA8B3E5
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        ushort nlmn_var_D = E->nlmn_var_D;
        if (nlmn_var_D != E->nlmn_var_C)
        {
            E->@base.current_instruction = nlmn_var_D;
            E->nlmn_var_C = nlmn_var_D;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void NorfairLavaMan_Powerbomb()  // 0xA8B400
    {
        Enemy_NormalPowerBombAI_A8();
        NorfairLavaMan_Common();
    }

    public static void NorfairLavaMan_Touch()  // 0xA8B406
    {
        Enemy_NormalTouchAI_A8();
        NorfairLavaMan_Common();
    }

    public static void NorfairLavaMan_Shot()  // 0xA8B40C
    {
        NormalEnemyShotAi();
        NorfairLavaMan_Common();
    }

    public static void NorfairLavaMan_Common()  // 0xA8B410
    {
        Enemy_NorfairLavaMan* E = Get_NorfairLavaMan(cur_enemy_index);
        Enemy_NorfairLavaMan* E1 = Get_NorfairLavaMan(cur_enemy_index + 64);
        Enemy_NorfairLavaMan* E2 = Get_NorfairLavaMan(cur_enemy_index + 128);
        if (E->@base.health == 0)
        {
            E1->@base.properties |= 0x200;
            E2->@base.properties |= 0x200;
        }
        ushort frozen_timer = E->@base.frozen_timer;
        if (frozen_timer != 0)
        {
            E1->@base.frozen_timer = frozen_timer;
            E1->@base.ai_handler_bits |= 4;
            E2->@base.frozen_timer = frozen_timer;
            E2->@base.ai_handler_bits |= 4;
        }
    }

    public static ushort* Beetom_Instr_1(ushort k, ushort* jp)  // 0xA8B75E
    {
        return jp;
    }

    public static void Beetom_Func_1()  // 0xA8B762
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->@base.current_instruction = E->beetom_var_00;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void Beetom_Init()  // 0xA8B776
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_D = 0;
        E->beetom_var_C = 0;
        E->beetom_var_05 = 0;
        E->beetom_var_08 = 0;
        E->beetom_var_A = 0;
        E->beetom_var_E = 64;
        E->beetom_var_F = joypad1_lastkeys;
        random_number = 23;
        E->beetom_var_02 = Beetom_Func_2(Code(0xA8B79E, 12288), Code(0xA8B7A3, 4));
        E->beetom_var_03 = Beetom_Func_2(Code(0xA8B7AF, 0x4000), Code(0xA8B7B4, 5));
        E->beetom_var_04 = Beetom_Func_2(Code(0xA8B7C0, 12288), Code(0xA8B7C5, 3));
        E->beetom_var_00 = addr_kBeetom_Ilist_B6F2;
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
            E->beetom_var_00 = addr_kBeetom_Ilist_B696;
        Beetom_Func_1();
        E->beetom_var_C = Low(Fn.Beetom_Func_3);
    }

    public static ushort Beetom_Func_2(ushort r22, ushort r24)  // 0xA8B7EF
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

    public static void Beetom_Func_3()  // 0xA8B814
    {
        if (IsSamusWithinEnemy_X(cur_enemy_index, 0x60) != 0)
            Get_Beetom(cur_enemy_index)->beetom_var_C = Low(Fn.Beetom_Func_12);
        else
            Get_Beetom(cur_enemy_index)->beetom_var_C = Low(Fn.Beetom_Func_4);
    }

    public static void Beetom_Func_4()  // 0xA8B82F
    {
        NextRandom();
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_C = kBeetom_Ilist_B74E[random_number & 7];
        E->beetom_var_09 = (ushort)(random_number & 1);
    }

    public static void Beetom_Func_5()  // 0xA8B84F
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_D = 32;
        E->beetom_var_C = Low(Fn.Beetom_Func_17);
    }

    public static void Beetom_Func_6()  // 0xA8B85F
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_C = Low(Fn.Beetom_Func_18);
        E->beetom_var_00 = addr_kBeetom_Ilist_B696;
        Beetom_Func_1();
    }

    public static void Beetom_Func_7()  // 0xA8B873
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_C = Low(Fn.Beetom_Func_19);
        E->beetom_var_00 = addr_kBeetom_Ilist_B6F2;
        Beetom_Func_1();
    }

    public static void Beetom_Func_8()  // 0xA8B887
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = E->beetom_var_02;
        E->beetom_var_C = Low(Fn.Beetom_Func_20);
        E->beetom_var_05 = 0;
        E->beetom_var_00 = addr_kBeetom_Ilist_B6AC;
        Beetom_Func_1();
    }

    public static void Beetom_Func_9()  // 0xA8B8A9
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = E->beetom_var_02;
        E->beetom_var_C = Low(Fn.Beetom_Func_21);
        E->beetom_var_05 = 0;
        E->beetom_var_00 = addr_kBeetom_Ilist_B708;
        Beetom_Func_1();
    }

    public static void Beetom_Func_10()  // 0xA8B8CB
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = E->beetom_var_03;
        E->beetom_var_C = Low(Fn.Beetom_Func_24);
        E->beetom_var_05 = 0;
        E->beetom_var_00 = addr_kBeetom_Ilist_B6AC;
        Beetom_Func_1();
    }

    public static void Beetom_Func_11()  // 0xA8B8ED
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = E->beetom_var_03;
        E->beetom_var_C = Low(Fn.Beetom_Func_25);
        E->beetom_var_05 = 0;
        E->beetom_var_00 = addr_kBeetom_Ilist_B708;
        Beetom_Func_1();
    }

    public static void Beetom_Func_12()  // 0xA8B90F
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = E->beetom_var_04;
        E->beetom_var_00 = addr_kBeetom_Ilist_B708;
        E->beetom_var_C = Low(Fn.Beetom_Func_29);
        E->beetom_var_09 = 1;
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
        {
            E->beetom_var_00 = addr_kBeetom_Ilist_B6AC;
            E->beetom_var_C = Low(Fn.Beetom_Func_28);
            E->beetom_var_09 = 0;
        }
        Beetom_Func_1();
        E->beetom_var_05 = 0;
    }

    public static void Beetom_Func_13()  // 0xA8B952
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_00 = addr_kBeetom_Ilist_B6CC;
        Beetom_Func_1();
        E->beetom_var_C = Low(Fn.Beetom_Func_32);
    }

    public static void Beetom_Func_14()  // 0xA8B966
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_00 = addr_kBeetom_Ilist_B728;
        Beetom_Func_1();
        E->beetom_var_C = Low(Fn.Beetom_Func_33);
    }

    public static void Beetom_Func_15()  // 0xA8B97A
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_00 = addr_kBeetom_Ilist_B696;
        if (E->beetom_var_09 != 0)
            E->beetom_var_00 = addr_kBeetom_Ilist_B6F2;
        Beetom_Func_1();
        E->beetom_var_05 = 0;
        E->beetom_var_C = Low(Fn.Beetom_Func_35);
    }

    public static void Beetom_Func_16()  // 0xA8B9A2
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        E->beetom_var_B = 0;
        E->beetom_var_C = Low(Fn.Beetom_Func_36);
    }

    public static void Beetom_Func_17()  // 0xA8B9B2
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if ((--E->beetom_var_D & 0x8000) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
    }

    public static void Beetom_Func_18()  // 0xA8B9C1
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if ((--E->beetom_var_D & 0x8000) != 0)
        {
            E->beetom_var_D = 64;
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        }
        else
        {
            E->@base.x_pos -= 8;
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.x_pos += 8;
                if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x4000) != 0)
                    E->beetom_var_C = Low(Fn.Beetom_Func_7);
            }
            else
            {
                E->beetom_var_C = Low(Fn.Beetom_Func_7);
                --E->@base.y_pos;
                E->@base.x_pos += 8;
            }
        }
    }

    public static void Beetom_Func_19()  // 0xA8BA24
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if ((--E->beetom_var_D & 0x8000) != 0)
        {
            E->beetom_var_D = 64;
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        }
        else
        {
            E->@base.x_pos += 8;
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.x_pos -= 8;
                if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x4000) != 0)
                    E->beetom_var_C = Low(Fn.Beetom_Func_6);
            }
            else
            {
                E->beetom_var_C = Low(Fn.Beetom_Func_6);
                --E->@base.y_pos;
                E->@base.x_pos -= 8;
            }
        }
    }

    public static void Beetom_Func_22(ushort k)  // 0xA8BAE7
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 + 2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        else
        {
            E->beetom_var_B -= 4;
            if (Sign16(E->beetom_var_B))
            {
                E->beetom_var_B = 0;
                E->beetom_var_05 = 1;
            }
        }
    }

    public static void Beetom_Func_23(ushort k)  // 0xA8BB20
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        else
        {
            E->beetom_var_B += 4;
            if (!Sign16(E->beetom_var_B - 64))
                E->beetom_var_B = 64;
        }
    }

    public static void Beetom_Func_20()  // 0xA8BA84
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_23(cur_enemy_index);
        else
            Beetom_Func_22(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x4000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_21()  // 0xA8BAB7
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_23(cur_enemy_index);
        else
            Beetom_Func_22(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x4000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_26(ushort k)  // 0xA8BBB8
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 + 2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        else
        {
            E->beetom_var_B -= 5;
            if (Sign16(E->beetom_var_B))
            {
                E->beetom_var_B = 0;
                E->beetom_var_05 = 1;
            }
        }
    }

    public static void Beetom_Func_27(ushort k)  // 0xA8BBF1
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        else
        {
            E->beetom_var_B += 5;
            if (!Sign16(E->beetom_var_B - 64))
                E->beetom_var_B = 64;
        }
    }

    public static void Beetom_Func_24()  // 0xA8BB55
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_27(cur_enemy_index);
        else
            Beetom_Func_26(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x4000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_25()  // 0xA8BB88
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_27(cur_enemy_index);
        else
            Beetom_Func_26(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x4000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_30(ushort k)  // 0xA8BC8A
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 + 2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        else
        {
            short v3 = (short)(E->beetom_var_B - 5);
            E->beetom_var_B = (ushort)v3;
            if (v3 < 0)
            {
                E->beetom_var_B = 0;
                E->beetom_var_05 = 1;
            }
        }
    }

    public static void Beetom_Func_31(ushort k)  // 0xA8BCC3
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        else
        {
            ushort v3 = (ushort)(E->beetom_var_B + 3);
            E->beetom_var_B = v3;
            if (!Sign16(v3 - 64))
                E->beetom_var_B = 64;
        }
    }

    public static void Beetom_Func_28()  // 0xA8BC26
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_31(cur_enemy_index);
        else
            Beetom_Func_30(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x30000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_29()  // 0xA8BC5A
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_05 != 0)
            Beetom_Func_31(cur_enemy_index);
        else
            Beetom_Func_30(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x30000) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_34()  // 0xA8BD8C
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (joypad1_lastkeys != E->beetom_var_F)
        {
            E->beetom_var_F = joypad1_lastkeys;
            --E->beetom_var_E;
        }
    }

    public static void Beetom_Func_32()  // 0xA8BCF8
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_E != 0)
        {
            E->@base.x_pos = samus_x_pos;
            E->@base.y_pos = (ushort)(samus_y_pos - 4);
            Beetom_Func_34();
        }
        else
        {
            if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x100000) != 0)
            {
                E->beetom_var_09 = 1;
                Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x200000);
            }
            E->beetom_var_08 = 0;
            E->beetom_var_C = Low(Fn.Beetom_Func_16);
        }
    }

    public static void Beetom_Func_33()  // 0xA8BD42
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_E != 0)
        {
            E->@base.x_pos = samus_x_pos;
            E->@base.y_pos = (ushort)(samus_y_pos - 4);
            Beetom_Func_34();
        }
        else
        {
            if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x100000) != 0)
            {
                E->beetom_var_09 = 0;
                Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x200000);
            }
            E->beetom_var_08 = 0;
            E->beetom_var_C = Low(Fn.Beetom_Func_16);
        }
    }

    public static void Beetom_Func_35()  // 0xA8BD9D
    {
        if (Enemy_MoveDown(cur_enemy_index, 0x30000) != 0)
        {
            Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
            if (E->beetom_var_09 != 0)
                E->beetom_var_C = Low(Fn.Beetom_Func_7);
            else
                E->beetom_var_C = Low(Fn.Beetom_Func_6);
        }
    }

    public static void Beetom_Func_37(ushort k)  // 0xA8BDCC
    {
        Enemy_Beetom* E = Get_Beetom(k);
        int v2 = 8 * E->beetom_var_B >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v2 >> 1]) != 0)
            E->beetom_var_C = Low(Fn.Beetom_Func_3);
        else
        {
            ushort v3 = (ushort)(E->beetom_var_B + 1);
            E->beetom_var_B = v3;
            if (!Sign16(v3 - 64))
                E->beetom_var_B = 64;
        }
        ushort v4 = (ushort)(E->beetom_var_09 != 0 ? -2 : 2);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)v4 << 16 | 0)) != 0)
        {
            E->beetom_var_09 ^= 1;
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        }
    }

    public static void Beetom_Func_36()  // 0xA8BDC5
    {
        Beetom_Func_37(cur_enemy_index);
    }

    public static void CallBeetomFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Beetom_Func_3: Beetom_Func_3(); return;
            case Fn.Beetom_Func_4: Beetom_Func_4(); return;
            case Fn.Beetom_Func_5: Beetom_Func_5(); return;
            case Fn.Beetom_Func_6: Beetom_Func_6(); return;
            case Fn.Beetom_Func_7: Beetom_Func_7(); return;
            case Fn.Beetom_Func_8: Beetom_Func_8(); return;
            case Fn.Beetom_Func_9: Beetom_Func_9(); return;
            case Fn.Beetom_Func_10: Beetom_Func_10(); return;
            case Fn.Beetom_Func_11: Beetom_Func_11(); return;
            case Fn.Beetom_Func_12: Beetom_Func_12(); return;
            case Fn.Beetom_Func_13: Beetom_Func_13(); return;
            case Fn.Beetom_Func_14: Beetom_Func_14(); return;
            case Fn.Beetom_Func_15: Beetom_Func_15(); return;
            case Fn.Beetom_Func_16: Beetom_Func_16(); return;
            case Fn.Beetom_Func_17: Beetom_Func_17(); return;
            case Fn.Beetom_Func_18: Beetom_Func_18(); return;
            case Fn.Beetom_Func_19: Beetom_Func_19(); return;
            case Fn.Beetom_Func_20: Beetom_Func_20(); return;
            case Fn.Beetom_Func_21: Beetom_Func_21(); return;
            case Fn.Beetom_Func_24: Beetom_Func_24(); return;
            case Fn.Beetom_Func_25: Beetom_Func_25(); return;
            case Fn.Beetom_Func_28: Beetom_Func_28(); return;
            case Fn.Beetom_Func_29: Beetom_Func_29(); return;
            case Fn.Beetom_Func_32: Beetom_Func_32(); return;
            case Fn.Beetom_Func_33: Beetom_Func_33(); return;
            case Fn.Beetom_Func_35: Beetom_Func_35(); return;
            case Fn.Beetom_Func_36: Beetom_Func_36(); return;
            default: Unreachable(); break;
        }
    }

    public static void Beetom_Main()  // 0xA8B80D
    {
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        CallBeetomFunc((uint)(E->beetom_var_C | 0xA80000));
    }

    public static void Beetom_Touch()  // 0xA8BE2E
    {
        Enemy_Beetom* E = null;
        E = Get_Beetom(cur_enemy_index);
        if (E->beetom_var_08 == 0)
        {
            if (E->beetom_var_09 != 0)
                E->beetom_var_C = Low(Fn.Beetom_Func_14);
            else
                E->beetom_var_C = Low(Fn.Beetom_Func_13);
            E->beetom_var_08 = 1;
            E->beetom_var_E = 64;
            E->@base.layer = 2;
            E->beetom_var_06 = (ushort)(samus_x_pos - E->@base.x_pos);
            E->beetom_var_07 = (ushort)(samus_y_pos - E->@base.y_pos);
        }
        if (samus_contact_damage_index != 0)
            goto LABEL_11;
        if ((random_enemy_counter & 7) == 7 && !Sign16(samus_health - 30))
            QueueSfx3_Max6(0x2D);
        if (!((E->@base.frame_counter & 0x3F) == 63))
            goto end_1;
        LABEL_11:
        Enemy_NormalTouchAI_A8();
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        end_1:
        ;
    }

    public static void Beetom_Shot()  // 0xA8BEAC
    {
        Enemy_NormalShotAI_A8();
        Enemy_Beetom* E = Get_Beetom(cur_enemy_index);
        if (E->@base.frozen_timer != 0 && (E->beetom_var_C == Low(Fn.Beetom_Func_33) || E->beetom_var_C == Low(Fn.Beetom_Func_32)))
            E->beetom_var_C = Low(Fn.Beetom_Func_15);
        E->beetom_var_08 = 0;
    }

    public static void MaridiaFloater_Init()  // 0xA8C1C9
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A8;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        if (E->mfr_parameter_1 != 0)
        {
            E->mfr_var_A = E->@base.x_pos;
            E->mfr_var_B = E->@base.y_pos;
            E->mfr_var_F = Low(Fn.nullsub_256);
            E->@base.current_instruction = addr_stru_A8C199;
            E->mfr_var_D = E->mfr_parameter_2;
        }
        else
        {
            E->mfr_var_E = 60;
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_3);
            E->@base.current_instruction = addr_kMaridiaFloater_Ilist_C173;
        }
    }

    public static void MaridiaFloater_Main()  // 0xA8C21C
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->mfr_var_F | 0xA80000));
    }

    public static void MaridiaFloater_Func_1(ushort k)  // 0xA8C223
    {
        for (int i = 7; i >= 0; --i)
            SpawnEprojWithGfx((ushort)i, k, addr_kEproj_MaridiaFloatersSpikes);
    }

    public static void MaridiaFloater_Func_2(ushort k)  // 0xA8C234
    {
        int v1 = k >> 1;
        ushort v2 = enemy_drawing_queue[v1 + 103];
        if (Sign16(v2 + 0x3E6F))
        {
            ushort v3 = (ushort)((ushort)(v2 - 4 + 15997) >> 1);
            if (!Sign16(v3 - 6))
                v3 = 0;
            enemy_drawing_queue[v1 + 93] = (ushort)(g_word_A8C277[v3 >> 1] + Get_MaridiaFloater(k)->@base.y_pos);
        }
        else
        {
            ushort v4 = (ushort)((ushort)(v2 - 4 + 15983) >> 1);
            if (!Sign16(v4 - 6))
                v4 = 0;
            enemy_drawing_queue[v1 + 93] = (ushort)(g_word_A8C27D[v4 >> 1] + Get_MaridiaFloater(k)->@base.y_pos);
        }
    }

    public static void MaridiaFloater_Func_3(ushort k)  // 0xA8C283
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        bool v2 = E->mfr_var_E == 1;
        bool v3 = (--E->mfr_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            int v4 = k >> 1;
            enemy_drawing_queue[v4 + 104] = 1;
            enemy_drawing_queue[v4 + 103] = addr_kMaridiaFloater_Ilist_C183;
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_4);
            E->mfr_var_E = 10;
        }
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_4(ushort k)  // 0xA8C2A6
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        bool v2 = E->mfr_var_E == 1;
        bool v3 = (--E->mfr_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_5);
            E->mfr_var_A = g_word_A8C1C5;
            E->mfr_var_B = g_word_A8C1C7;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kMaridiaFloater_Ilist_C163;
        }
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_5(ushort k)  // 0xA8C2CF
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        if ((E->@base.ai_handler_bits & 1) != 0)
        {
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_7);
            MaridiaFloater_Func_7(k);
        }
        else
        {
            bool v2 = E->mfr_var_D == 1;
            bool v3 = (--E->mfr_var_D & 0x8000) != 0;
            if (v2 || v3)
            {
                E->mfr_var_D = 5;
                int v4 = k >> 1;
                ushort v5 = (ushort)(g_word_A8C1A1[E->mfr_var_C] + enemy_drawing_queue_sizes[v4]);
                enemy_drawing_queue[v4 + 91] = v5;
                E->@base.x_pos = v5;
                ushort v6 = (ushort)(E->mfr_var_C + 1);
                if (!Sign16(E->mfr_var_C - 11))
                    v6 = 0;
                E->mfr_var_C = v6;
            }
            AddToHiLo(&E->mfr_var_A, &E->mfr_var_B, (uint)g_word_A8C1B9 << 16 | g_word_A8C1BB);
            if (Enemy_MoveDown(k, (int)((uint)E->mfr_var_A << 16 | E->mfr_var_B)) != 0 || (short)(enemy_drawing_queue_sizes[(k >> 1) + 1] - g_word_A8C19F - E->@base.y_pos) >= 0)
            {
                ushort mfr_var_C = E->mfr_var_C;
                if (mfr_var_C == 0 || mfr_var_C == 6)
                {
                    E->mfr_var_F = Low(Fn.MaridiaFloater_Func_10);
                    E->mfr_var_E = 10;
                    int v10 = k >> 1;
                    enemy_drawing_queue[v10 + 104] = 1;
                    enemy_drawing_queue[v10 + 103] = addr_kMaridiaFloater_Ilist_C191;
                }
                else
                    E->mfr_var_F = Low(Fn.MaridiaFloater_Func_6);
            }
            MaridiaFloater_Func_2(k);
        }
    }

    public static void MaridiaFloater_Func_6(ushort k)  // 0xA8C36B
    {
        Enemy_MaridiaFloater* E = null;
        bool v2 = false;
        bool v3 = false;
        int v4 = 0;
        ushort v5 = 0;
        ushort v7 = 0;
        E = Get_MaridiaFloater(k);
        v2 = E->mfr_var_D == 1;
        v3 = (--E->mfr_var_D & 0x8000) != 0;
        if (!(!v2 && !v3))
            goto end_1;
        LABEL_9:
        ;
        AddToHiLo(&E->mfr_var_A, &E->mfr_var_B, (uint)g_word_A8C1B9 << 16 | g_word_A8C1BB);
        Enemy_MoveDown(k, (int)((uint)E->mfr_var_A << 16 | E->mfr_var_B));
        goto LABEL_10;
        end_1:
        ;
        E->mfr_var_D = 5;
        v4 = k >> 1;
        {
            v5 = (ushort)(g_word_A8C1A1[E->mfr_var_C] + enemy_drawing_queue_sizes[v4]);
            enemy_drawing_queue[v4 + 91] = v5;
            E->@base.x_pos = v5;
        }
        if (E->mfr_var_C != 0 && E->mfr_var_C != 6)
        {
            v7 = (ushort)(E->mfr_var_C + 1);
            if (!Sign16(v7 - 12))
                v7 = 0;
            E->mfr_var_C = v7;
            goto LABEL_9;
        }
        E->mfr_var_F = Low(Fn.MaridiaFloater_Func_10);
        E->mfr_var_E = 10;
        enemy_drawing_queue[v4 + 104] = 1;
        enemy_drawing_queue[v4 + 103] = addr_kMaridiaFloater_Ilist_C191;
        LABEL_10:
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_7(ushort k)  // 0xA8C3E1
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        if ((E->@base.ai_handler_bits & 1) != 0)
        {
            bool v2 = E->mfr_var_D == 1;
            bool v3 = (--E->mfr_var_D & 0x8000) != 0;
            if (v2 || v3)
            {
                E->mfr_var_D = 5;
                int v4 = k >> 1;
                ushort v5 = (ushort)(g_word_A8C1A1[E->mfr_var_C] + enemy_drawing_queue_sizes[v4]);
                enemy_drawing_queue[v4 + 91] = v5;
                E->@base.x_pos = v5;
                ushort v6 = (ushort)(E->mfr_var_C + 1);
                if (!Sign16(E->mfr_var_C - 11))
                    v6 = 0;
                E->mfr_var_C = v6;
            }
            AddToHiLo(&E->mfr_var_A, &E->mfr_var_B, (uint)g_word_A8C1B9 << 16 | g_word_A8C1BB);
            if (Enemy_MoveDown(k, (int)((uint)E->mfr_var_A << 16 | E->mfr_var_B)) != 0 || (short)(enemy_drawing_queue_sizes[(k >> 1) + 1] - enemy_drawing_queue_sizes[(k >> 1) + 3] - E->@base.y_pos) >= 0)
                if (E->mfr_var_C == 0 || E->mfr_var_C == 6)
                    E->mfr_var_F = Low(Fn.MaridiaFloater_Func_9);
                else
                    E->mfr_var_F = Low(Fn.MaridiaFloater_Func_8);
            MaridiaFloater_Func_2(k);
        }
        else
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_6);
    }

    public static void MaridiaFloater_Func_8(ushort k)  // 0xA8C469
    {
        Enemy_MaridiaFloater* E = null;
        bool v2 = false;
        bool v3 = false;
        int v4 = 0;
        ushort v5 = 0;
        ushort v7 = 0;
        E = Get_MaridiaFloater(k);
        if ((E->@base.ai_handler_bits & 1) == 0)
        {
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_6);
            return;
        }
        v2 = E->mfr_var_D == 1;
        v3 = (--E->mfr_var_D & 0x8000) != 0;
        if (!v2 && !v3)
            goto LABEL_11;
        E->mfr_var_D = 5;
        v4 = k >> 1;
        v5 = (ushort)(g_word_A8C1A1[E->mfr_var_C] + enemy_drawing_queue_sizes[v4]);
        enemy_drawing_queue[v4 + 91] = v5;
        E->@base.x_pos = v5;
        if (!(E->mfr_var_C != 0 && E->mfr_var_C != 6))
            goto end_1;
        {
            v7 = (ushort)(E->mfr_var_C + 1);
            if (!Sign16(v7 - 12))
                v7 = 0;
            E->mfr_var_C = v7;
        }
        LABEL_11:
        ;
        AddToHiLo(&E->mfr_var_A, &E->mfr_var_B, (uint)g_word_A8C1B9 << 16 | g_word_A8C1BB);
        Enemy_MoveDown(k, (int)((uint)E->mfr_var_A << 16 | E->mfr_var_B));
        goto LABEL_12;
        end_1:
        ;
        E->mfr_var_F = Low(Fn.MaridiaFloater_Func_9);
        LABEL_12:
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_9(ushort k)  // 0xA8C4DC
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        if ((E->@base.ai_handler_bits & 1) == 0)
        {
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_10);
            E->mfr_var_E = 10;
            int v2 = k >> 1;
            enemy_drawing_queue[v2 + 104] = 1;
            enemy_drawing_queue[v2 + 103] = addr_kMaridiaFloater_Ilist_C191;
        }
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_10(ushort k)  // 0xA8C500
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        bool v2 = E->mfr_var_E == 1;
        bool v3 = (--E->mfr_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_11);
            E->mfr_var_A = g_word_A8C1C1;
            E->mfr_var_B = g_word_A8C1C3;
        }
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_11(ushort k)  // 0xA8C51D
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        AddToHiLo(&E->mfr_var_A, &E->mfr_var_B, (uint)g_word_A8C1BD << 16 | g_word_A8C1BF);
        Enemy_MoveDown(k, (int)((uint)E->mfr_var_A << 16 | E->mfr_var_B));
        int v4 = k >> 1;
        if ((short)(E->@base.y_pos - enemy_drawing_queue_sizes[v4 + 1]) >= 0)
        {
            E->@base.y_pos = enemy_drawing_queue_sizes[v4 + 1];
            E->mfr_var_F = Low(Fn.MaridiaFloater_Func_3);
            E->mfr_var_E = 60;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kMaridiaFloater_Ilist_C173;
        }
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_12(ushort k)  // 0xA8C569
    {
        int v1 = k >> 1;
        if (!Sign16(enemy_drawing_queue[v1 + 103] + 0x3E6F))
        {
            ushort v2 = (ushort)((ushort)(enemy_drawing_queue[v1 + 103] - 4 + 15983) >> 1);
            if (v2 != 0)
            {
                enemy_drawing_queue[v1 + 103] = g_off_A8C599[v2 >> 1];
                enemy_drawing_queue[v1 + 104] = 1;
            }
        }
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        E->mfr_var_F = Low(Fn.MaridiaFloater_Func_13);
        E->mfr_var_E = 32;
        MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Func_13(ushort k)  // 0xA8C59F
    {
        ushort v5;
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(k);
        bool v2 = E->mfr_var_E == 1;
        bool v3 = (--E->mfr_var_E & 0x8000) != 0;
        if (v2 || v3)
        {
            int v4 = k >> 1;
            enemy_drawing_queue[v4 + 100] = 0;
            enemy_drawing_queue[v4 + 97] |= 0x200;
            MaridiaFloater_Func_1(k);
            v5 = 0;
            EnemyDeathAnimation(k, v5);
        }
        else
            MaridiaFloater_Func_2(k);
    }

    public static void MaridiaFloater_Touch()  // 0xA8C5BE
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(cur_enemy_index);
        if (E->mfr_parameter_2 == 0)
        {
            ushort palette_index = E->@base.palette_index;
            NormalEnemyTouchAi();
            if (E->@base.health == 0)
            {
                enemy_drawing_queue[(cur_enemy_index >> 1) + 97] |= 0x200;
                E->@base.palette_index = palette_index;
                MaridiaFloater_Func_1(cur_enemy_index);
                E->@base.palette_index = 2560;
            }
        }
    }

    public static void MaridiaFloater_Shot()  // 0xA8C5EF
    {
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(cur_enemy_index);
        if (E->mfr_parameter_2 == 0)
        {
            NormalEnemyShotAiSkipDeathAnim_CurEnemy();
            if ((E->@base.ai_handler_bits & 4) != 0)
            {
                int v2 = cur_enemy_index >> 1;
                enemy_drawing_queue[v2 + 109] = E->@base.frozen_timer;
                enemy_drawing_queue[v2 + 99] |= 4;
            }
            if ((E->@base.ai_handler_bits & 2) != 0)
            {
                int v3 = cur_enemy_index >> 1;
                enemy_drawing_queue[v3 + 108] = E->@base.flash_timer;
                enemy_drawing_queue[v3 + 99] |= 2;
            }
            if (E->@base.health == 0)
            {
                E->mfr_var_F = Low(Fn.MaridiaFloater_Func_12);
                E->mfr_parameter_2 = 1;
            }
        }
    }

    public static void MaridiaFloater_Powerbomb()  // 0xA8C63F
    {
        Enemy_NormalPowerBombAI_A8();
        Enemy_MaridiaFloater* E = Get_MaridiaFloater(cur_enemy_index);
        if (E->@base.health != 0)
        {
            int v1 = cur_enemy_index >> 1;
            enemy_drawing_queue[v1 + 111] = E->@base.shake_timer;
            enemy_drawing_queue[v1 + 110] = E->@base.invincibility_timer;
            enemy_drawing_queue[v1 + 108] = E->@base.flash_timer;
            enemy_drawing_queue[v1 + 109] = E->@base.frozen_timer;
            enemy_drawing_queue[v1 + 99] = E->@base.ai_handler_bits;
        }
        else
            enemy_drawing_queue[(cur_enemy_index >> 1) + 97] |= 0x200;
    }

    public static void WreckedShipRobot_Init()  // 0xA8CB77
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 1) != 0)
        {
            enemy_gfx_drawn_hook.bank = 168;
            enemy_gfx_drawn_hook.addr = Low(Fn.WreckedShipRobot_Func_1);
            Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
            E->@base.properties |= 0xA000;
            E->@base.instruction_timer = 4;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kWreckedShipRobot_Ilist_C6E5;
            E->wsrt_var_A = 0xfe00;
            wrecked_ship_robot_palanim_timer = 1;
            *(ushort*)Ptr(ref wrecked_ship_robot_palanim_table_index) = 0;
            E->wsrt_var_B = 0;
            wrecked_ship_robot_palanim_palindex = E->@base.palette_index;
        }
        else
            WreckedShipRobotDeactivated_Init();
    }

    public static void WreckedShipRobotDeactivated_Init()  // 0xA8CBCC
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        ushort parameter_1 = v0->parameter_1;
        if (Sign16(parameter_1) || !Sign16(parameter_1 - 4))
            parameter_1 = 0;
        v0->parameter_1 = parameter_1;
        v0->current_instruction = g_off_A8CC30[parameter_1];
        v0->properties |= 0x8000;
        v0->instruction_timer = 1;
        v0->timer = 0;
        wrecked_ship_robot_palanim_timer = 0;
        v0->ai_var_E = 0;
        v0->ai_preinstr = 1;
        int v2 = 16 * ((wrecked_ship_robot_palanim_palindex & 0xFF00) >> 8) >> 1;
        palette_buffer[v2 + 137] = 10;
        palette_buffer[v2 + 138] = 10;
        palette_buffer[v2 + 139] = 10;
        palette_buffer[v2 + 140] = 10;
    }

    public static void WreckedShipRobot_Main()  // 0xA8CC36
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)E->wsrt_var_F << 16 | E->wsrt_var_E)) == 0)
        {
            ++E->@base.instruction_timer;
            AddToHiLo(&E->wsrt_var_F, &E->wsrt_var_E, 0x8000);
        }
    }

    public static void WreckedShipRobot_Func_1()  // 0xA8CC67
    {
        ushort i;
        short v2;
        if (door_transition_flag_enemies == 0)
            if (wrecked_ship_robot_palanim_timer != 0)
                if (--wrecked_ship_robot_palanim_timer == 0)
                {
                    int v1;
                    for (i = *(ushort*)Ptr(ref wrecked_ship_robot_palanim_table_index); ; i = 0)
                    {
                        v1 = i >> 1;
                        v2 = g_word_A8CCC1[v1];
                        if (v2 >= 0)
                            break;
                    }
                    int v3 = 16 * ((wrecked_ship_robot_palanim_palindex & 0xFF00) >> 8) >> 1;
                    palette_buffer[v3 + 137] = (ushort)v2;
                    palette_buffer[v3 + 138] = (ushort)g_word_A8CCC1[v1 + 1];
                    palette_buffer[v3 + 139] = (ushort)g_word_A8CCC1[v1 + 2];
                    palette_buffer[v3 + 140] = (ushort)g_word_A8CCC1[v1 + 3];
                    wrecked_ship_robot_palanim_timer = (ushort)g_word_A8CCC1[v1 + 4];
                    *(ushort*)Ptr(ref wrecked_ship_robot_palanim_table_index) = (ushort)(i + 10);
                }
    }

    public static void WreckedShipRobot_Func_2(ushort k)  // 0xA8CCFF
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(k);
        ushort wsrt_var_B = E->wsrt_var_B;
        if (wsrt_var_B != 0)
            E->wsrt_var_B = (ushort)(wsrt_var_B - 1);
    }

    public static ushort* WreckedShipRobot_Instr_4(ushort k, ushort* jp)  // 0xA8CD09
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 0xfe00;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C73F);
        }
        else
        {
            if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            {
                extra_samus_x_subdisplacement = 0;
                extra_samus_x_displacement = 0xfffc;
            }
            E->wsrt_var_D = E->@base.y_pos;
            ushort x_pos = E->@base.x_pos;
            E->wsrt_var_C = x_pos;
            E->@base.x_pos = (ushort)(x_pos - E->@base.x_width - E->@base.x_width);
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
            }
            else
            {
                E->wsrt_var_B += 8;
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
                E->wsrt_var_A = 512;
                return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_CB65);
            }
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_9(ushort k, ushort* jp)  // 0xA8CDA4
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 0xfe00;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C73F);
        }
        else if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 0xfffc;
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_6(ushort k, ushort* jp)  // 0xA8CDEA
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 0xfe00;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_stru_A8C6E9);
        }
        else
        {
            if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            {
                extra_samus_x_subdisplacement = 0;
                extra_samus_x_displacement = 4;
            }
            E->wsrt_var_D = E->@base.y_pos;
            ushort x_pos = E->@base.x_pos;
            E->wsrt_var_C = x_pos;
            E->@base.x_pos = (ushort)(E->@base.x_width + E->@base.x_width + x_pos);
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
            }
            else
            {
                E->wsrt_var_B += 8;
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
                E->wsrt_var_A = 0xfe00;
                return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C91B);
            }
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_8(ushort k, ushort* jp)  // 0xA8CE85
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 0xfe00;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_stru_A8C6E9);
        }
        else if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 4;
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_7(ushort k, ushort* jp)  // 0xA8CECB
    {
        return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C92D);
    }

    public static ushort* WreckedShipRobot_Instr_15(ushort k, ushort* jp)  // 0xA8CECF
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 512;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C985);
        }
        else
        {
            if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            {
                extra_samus_x_subdisplacement = 0;
                extra_samus_x_displacement = 4;
            }
            E->wsrt_var_D = E->@base.y_pos;
            ushort x_pos = E->@base.x_pos;
            E->wsrt_var_C = x_pos;
            E->@base.x_pos = (ushort)(E->@base.x_width + E->@base.x_width + x_pos);
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
            }
            else
            {
                E->wsrt_var_B += 8;
                E->@base.x_pos = E->wsrt_var_C;
                E->@base.y_pos = E->wsrt_var_D;
                E->wsrt_var_A = 0xfe00;
                return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C91B);
            }
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_18(ushort k, ushort* jp)  // 0xA8CF6A
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 512;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_C985);
        }
        else if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 4;
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_16(ushort k, ushort* jp)  // 0xA8CFB0
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 512;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_stru_A8C6E9);
        }
        else
        {
            if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            {
                extra_samus_x_subdisplacement = 0;
                extra_samus_x_displacement = 0xfffc;
            }
            E->wsrt_var_D = E->@base.y_pos;
            ushort x_pos = E->@base.x_pos;
            E->wsrt_var_C = x_pos;
            E->@base.x_pos = (ushort)(x_pos - E->@base.x_width - E->@base.x_width);
            if (Enemy_MoveDown(cur_enemy_index, 0x10000) != 0)
            {
                E->@base.y_pos = E->wsrt_var_D;
                E->@base.x_pos = E->wsrt_var_C;
            }
            else
            {
                E->wsrt_var_B += 8;
                E->@base.y_pos = E->wsrt_var_D;
                E->@base.x_pos = E->wsrt_var_C;
                E->wsrt_var_A = 512;
                return (ushort*)(nuint)(addr_kWreckedShipRobot_Ilist_CB65);
            }
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_17(ushort k, ushort* jp)  // 0xA8D04B
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        E->wsrt_var_A = 512;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000) != 0)
        {
            E->wsrt_var_B += 8;
            return (ushort*)(nuint)(addr_stru_A8C6E9);
        }
        else if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 0xfffc;
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_3(ushort k, ushort* jp)  // 0xA8D091
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
        if ((short)(layer1_x_pos - E->@base.x_pos) < 0 && (short)(layer1_x_pos + 256 - E->@base.x_pos) >= 0 && (short)(layer1_y_pos - E->@base.y_pos) < 0 && (short)(layer1_y_pos + 224 - E->@base.y_pos) >= 0)
            QueueSfx2_Max6(0x68);
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_10(ushort k, ushort* jp)  // 0xA8D0C2
    {
        return (ushort*)(nuint)(addr_stru_A8C6E9);
    }

    public static ushort* WreckedShipRobot_Instr_14(ushort k, ushort* jp)  // 0xA8D0C6
    {
        return WreckedShipRobot_CommonInstr(k, jp, addr_kWreckedShipRobot_Ilist_CB1D, addr_kEproj_WreckedShipRobotLaserUpRight);
    }

    public static ushort* WreckedShipRobot_Instr_2(ushort k, ushort* jp)  // 0xA8D0D2
    {
        return WreckedShipRobot_CommonInstr(k, jp, addr_kWreckedShipRobot_Ilist_C8D1, addr_kEproj_WreckedShipRobotLaserUpLeft);
    }

    public static ushort* WreckedShipRobot_CommonInstr(ushort k, ushort* jp, ushort r50, ushort r48)  // 0xA8D0DC
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(k);
        if (E->wsrt_var_B != 0)
            WreckedShipRobot_Func_2(k);
        else
        {
            ushort v3 = (ushort)((random_number & 0x1F) + 16);
            E->wsrt_var_B = v3;
            SpawnEprojWithGfx(v3, cur_enemy_index, r48);
            return (ushort*)(nuint)(r50);
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_13(ushort k, ushort* jp)  // 0xA8D100
    {
        return WreckedShipRobot_D10C(k, jp, addr_kWreckedShipRobot_Ilist_CB09);
    }

    public static ushort* WreckedShipRobot_Instr_1(ushort k, ushort* jp)  // 0xA8D107
    {
        return WreckedShipRobot_D10C(k, jp, addr_kWreckedShipRobot_Ilist_C8BD);
    }

    public static ushort* WreckedShipRobot_D10C(ushort k, ushort* jp, ushort r50)  // 0xA8D10C
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(k);
        if (E->wsrt_var_B != 0)
            WreckedShipRobot_Func_2(k);
        else
        {
            ushort v3 = (ushort)((random_number & 0x1F) + 16);
            E->wsrt_var_B = v3;
            SpawnEprojWithGfx(v3, cur_enemy_index, addr_kEproj_WreckedShipRobotLaserHorizontal);
            return (ushort*)(nuint)(r50);
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_12(ushort k, ushort* jp)  // 0xA8D131
    {
        return WreckedShipRobot_D147(k, jp, addr_kEproj_WreckedShipRobotLaserDownRight, addr_kWreckedShipRobot_Ilist_CAFD);
    }

    public static ushort* WreckedShipRobot_Instr_5(ushort k, ushort* jp)  // 0xA8D13D
    {
        return WreckedShipRobot_D147(k, jp, addr_kEproj_WreckedShipRobotLaserDownLeft, addr_kWreckedShipRobot_Ilist_C8B1);
    }

    public static ushort* WreckedShipRobot_D147(ushort k, ushort* jp, ushort r48, ushort r50)  // 0xA8D147
    {
        Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(k);
        if (E->wsrt_var_B != 0)
            WreckedShipRobot_Func_2(k);
        else
        {
            ushort v3 = (ushort)((random_number & 0x1F) + 16);
            E->wsrt_var_B = v3;
            SpawnEprojWithGfx(v3, cur_enemy_index, r48);
            return (ushort*)(nuint)(r50);
        }
        return jp;
    }

    public static ushort* WreckedShipRobot_Instr_11(ushort k, ushort* jp)  // 0xA8D16B
    {
        WreckedShipRobot_Func_2(cur_enemy_index);
        return jp;
    }

    public static void WreckedShipRobotDeactivated_Touch()  // 0xA8D174
    {
        if ((short)(gEnemyData(cur_enemy_index)->x_pos - samus_x_pos) < 0)
            extra_samus_x_displacement = 4;
        else
            extra_samus_x_displacement = 0xfffc;
    }

    public static void WreckedShipRobotDeactivated_Shot()  // 0xA8D18D
    {
        NormalEnemyShotAi();
    }

    public static void WreckedShipRobot_Shot()  // 0xA8D192
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 1) != 0)
        {
            NormalEnemyShotAi();
            Enemy_WreckedShipRobot* E = Get_WreckedShipRobot(cur_enemy_index);
            if (E->@base.health != 0)
            {
                ushort v1;
                if ((E->wsrt_var_A & 0x8000) != 0)
                {
                    if ((short)(samus_x_pos - E->@base.x_pos) >= 0)
                        v1 = addr_kWreckedShipRobot_Ilist_C833;
                    else
                        v1 = addr_kWreckedShipRobot_Ilist_C7BB;
                }
                else if ((short)(samus_x_pos - E->@base.x_pos) < 0)
                    v1 = addr_kWreckedShipRobot_Ilist_CA7D;
                else
                    v1 = addr_kWreckedShipRobot_Ilist_CA01;
                E->@base.current_instruction = v1;
                E->@base.instruction_timer = 1;
                E->wsrt_var_B += 64;
            }
        }
    }

    public static void MaridiaPuffer_Init()  // 0xA8D8C9
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kMaridiaPuffer_Ilist_D841;
        int v1 = (ushort)(4 * E->mpr_parameter_1) >> 1;
        ushort v2 = (ushort)g_word_A8D895[v1];
        E->mpr_var_05 = v2;
        E->mpr_var_F = v2;
        E->mpr_var_06 = (ushort)g_word_A8D895[v1 + 1];
        E->mpr_var_E = 16;
        E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_1);
        E->mpr_var_00 = (ushort)g_word_A8D885[E->mpr_parameter_2];
    }

    public static void CallMaridiaPuffer(uint ea)
    {
        switch (ea)
        {
            case Fn.MaridiaPuffer_Func_1: MaridiaPuffer_Func_1(); return;
            case Fn.MaridiaPuffer_Func_2: MaridiaPuffer_Func_2(); return;
            case Fn.MaridiaPuffer_Func_3: MaridiaPuffer_Func_3(); return;
            case Fn.MaridiaPuffer_Func_4: MaridiaPuffer_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void MaridiaPuffer_Main()  // 0xA8D90B
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        ushort v1 = (ushort)(E->mpr_var_07 - 1);
        E->mpr_var_07 = v1;
        if (v1 == 0)
        {
            E->mpr_var_07 = 1;
            E->mpr_var_03 = 0;
        }
        CallMaridiaPuffer((uint)(E->mpr_var_A | 0xA80000));
    }

    public static void MaridiaPuffer_Func_1()  // 0xA8D92B
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        if (E->mpr_var_E-- == 1)
        {
            E->mpr_var_E = 16;
            E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_2);
        }
    }

    public static void MaridiaPuffer_Func_2()  // 0xA8D940
    {
        byte v1 = (byte)(CalculateAngleOfSamusFromEnemy(cur_enemy_index) - 64);
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        E->mpr_var_01 = v1;
        E->mpr_var_02 = v1;
        E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_3);
        E->mpr_var_C = 24;
    }

    public static void MaridiaPuffer_Func_3()  // 0xA8D963
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        if ((short)(E->mpr_var_D - E->mpr_var_00) < 0)
            MaridiaPuffer_Func_8(cur_enemy_index);
        MaridiaPuffer_Func_6();
        MaridiaPuffer_Func_7();
        MaridiaPuffer_Func_5();
    }

    public static void MaridiaPuffer_Func_4()  // 0xA8D97C
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        if ((short)E->mpr_var_D > 0 && (short)E->mpr_var_B > 0)
        {
            MaridiaPuffer_Func_6();
            MaridiaPuffer_Func_7();
            MaridiaPuffer_Func_9(cur_enemy_index);
        }
        else
        {
            E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_1);
            E->mpr_var_B = 0;
            E->mpr_var_C = 0;
            E->mpr_var_D = 0;
        }
    }

    public static void MaridiaPuffer_Func_5()  // 0xA8D9AA
    {
        byte v1 = (byte)(CalculateAngleOfSamusFromEnemy(cur_enemy_index) - 64);
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        E->mpr_var_01 = v1;
        ushort v3 = SignExtend8((ushort)(v1 - E->mpr_var_02));
        ushort v4 = Abs16(v3);
        if (!Sign16(v4 - 48))
        {
            E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_4);
            E->mpr_var_C = 24;
        }
    }

    public static void MaridiaPuffer_Func_6()  // 0xA8D9DB
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        ushort R26 = 0;
        ushort r18 = kSine16bit[(byte)(E->mpr_var_02 + 64)];
        if ((r18 & 0x8000) != 0)
            ++R26;
        uint t = (uint)(((Abs16(r18) & 0xFF00) >> 8) * E->mpr_var_D);
        if (R26 != 0)
            t = (uint)-(int)t;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, t);
    }

    public static void MaridiaPuffer_Func_7()  // 0xA8DA28
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        ushort R26 = 0;
        ushort r18 = kSine16bit[(byte)E->mpr_var_02];
        if ((r18 & 0x8000) != 0)
            ++R26;
        uint t = (uint)(((Abs16(r18) & 0xFF00) >> 8) * E->mpr_var_D);
        if (R26 != 0)
            t = (uint)-(int)t;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, t);
    }

    public static void MaridiaPuffer_Func_8(ushort k)  // 0xA8DA71
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(k);
        if (E->mpr_var_F-- == 1)
        {
            E->mpr_var_F = E->mpr_var_05;
            E->mpr_var_B += E->mpr_var_C;
            E->mpr_var_D += E->mpr_var_B;
        }
    }

    public static void MaridiaPuffer_Func_9(ushort k)  // 0xA8DA92
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(k);
        if (E->mpr_var_F-- == 1)
        {
            E->mpr_var_F = E->mpr_var_06;
            E->mpr_var_B -= E->mpr_var_C;
            E->mpr_var_D -= E->mpr_var_B;
        }
    }

    public static void MaridiaPuffer_Shot()  // 0xA8DB14
    {
        Enemy_MaridiaPuffer* E = Get_MaridiaPuffer(cur_enemy_index);
        E->mpr_var_40 = E->@base.health;
        Enemy_NormalShotAI_A8();
        if (E->@base.health == E->mpr_var_40 && E->mpr_var_03 == 0)
        {
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kMaridiaPuffer_Ilist_D855;
            E->mpr_var_02 = (ushort)g_word_A8D871[projectile_dir[collision_detection_index] & 0xF];
            E->mpr_var_B = 256;
            E->mpr_var_D = 1536;
            E->mpr_var_A = Low(Fn.MaridiaPuffer_Func_4);
            E->mpr_var_07 = 48;
            E->mpr_var_03 = 1;
        }
    }

    public static void WalkingLavaSeahorse_Init()  // 0xA8DCCD
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(cur_enemy_index);
        E->wlse_var_04 = 0;
        E->wlse_var_F = E->@base.y_pos;
        E->wlse_var_02 = E->@base.x_pos;
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.current_instruction = addr_kWalkingLavaSeahorse_Ilist_DBE7;
        E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_3);
        WalkingLavaSeahorse_Func_1(cur_enemy_index);
        do
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wlse_var_B << 16 | E->wlse_var_C);
        while ((WalkingLavaSeahorse_Func_2(cur_enemy_index) & 0x8000) != 0);
        while (true)
        {
            if (Enemy_MoveDown(cur_enemy_index, (int)((uint)E->wlse_var_B << 16 | E->wlse_var_C)) != 0)
                break;
            WalkingLavaSeahorse_Func_2(cur_enemy_index);
        }
        E->wlse_var_03 = E->@base.y_pos;
        E->@base.y_pos = E->wlse_var_F;
    }

    public static void WalkingLavaSeahorse_Func_1(ushort k)  // 0xA8DD37
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        E->wlse_var_B = 0xfff4;
        E->wlse_var_C = 0;
        E->wlse_var_D = 0;
        E->wlse_var_E = 0;
        E->wlse_var_00 = 0;
        E->wlse_var_01 = 0x8000;
    }

    public static ushort WalkingLavaSeahorse_Func_2(ushort k)  // 0xA8DD55
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        AddToHiLo(&E->wlse_var_B, &E->wlse_var_C, (uint)E->wlse_var_00 << 16 | E->wlse_var_01);
        return E->wlse_var_B;
    }

    public static void CallWalkingLavaSeahorseFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_257: return;
            case Fn.WalkingLavaSeahorse_Func_3: WalkingLavaSeahorse_Func_3(k); return;
            case Fn.WalkingLavaSeahorse_Func_4: WalkingLavaSeahorse_Func_4(k); return;
            case Fn.WalkingLavaSeahorse_Func_6: WalkingLavaSeahorse_Func_6(k); return;
            case Fn.WalkingLavaSeahorse_Func_7: WalkingLavaSeahorse_Func_7(k); return;
            case Fn.WalkingLavaSeahorse_Func_8: WalkingLavaSeahorse_Func_8(k); return;
            case Fn.WalkingLavaSeahorse_Func_9: WalkingLavaSeahorse_Func_9(k); return;
            default: Unreachable(); break;
        }
    }

    public static void WalkingLavaSeahorse_Main()  // 0xA8DD6B
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(cur_enemy_index);
        CallWalkingLavaSeahorseFunc((uint)(E->wlse_var_A | 0xA80000), cur_enemy_index);
    }

    public static void WalkingLavaSeahorse_Func_3(ushort k)  // 0xA8DD71
    {
        ushort v4;
        short v5;
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        ushort xxx;
        ushort v3 = abs16((ushort)(E->wlse_var_03 - samus_y_pos));
        if (Sign16(v3 - 32) && (short)(abs16(xxx = (ushort)(samus_x_pos - E->@base.x_pos)) - g_word_A8DCC7) < 0)
        {
            WalkingLavaSeahorse_Func_1(k);
            v4 = addr_stru_A8DC4B;
            v5 = -2;
            if (!Sign16(xxx))
            {
                v4 = addr_stru_A8DCBB;
                v5 = 2;
            }
            E->wlse_var_D = (ushort)v5;
            E->@base.current_instruction = v4;
            E->@base.instruction_timer = 1;
            E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_4);
            QueueSfx2_Max6(0x5E);
        }
    }

    public static void WalkingLavaSeahorse_Func_4(ushort k)  // 0xA8DDC6
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wlse_var_B << 16 | E->wlse_var_C);
        if ((WalkingLavaSeahorse_Func_2(k) & 0x8000) == 0)
            sub_A8DDDE(k);
    }

    public static void sub_A8DDDE(ushort k)  // 0xA8DDDE
    {
        EnemyData* v1 = gEnemyData(k);
        v1->ai_var_A = Low(Fn.WalkingLavaSeahorse_Func_6);
        ushort v2 = addr_kWalkingLavaSeahorse_Ilist_DC51;
        if ((v1->ai_var_D & 0x8000) == 0)
            v2 = addr_kWalkingLavaSeahorse_Ilist_DCC1;
        v1->current_instruction = v2;
        v1->instruction_timer = 1;
    }

    public static void WalkingLavaSeahorse_Func_6(ushort k)  // 0xA8DE05
    {
        short v3;
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        if (Enemy_MoveDown(k, (int)((uint)E->wlse_var_B << 16 | E->wlse_var_C)) != 0)
        {
            int t = samus_x_pos - E->@base.x_pos;
            ushort v2 = addr_kWalkingLavaSeahorse_Ilist_DBE7;
            v3 = -2;
            if (!Sign16(t))
            {
                v3 = 2;
                v2 = addr_kWalkingLavaSeahorse_Ilist_DC57;
            }
            E->wlse_var_D = (ushort)v3;
            E->@base.current_instruction = v2;
            E->@base.instruction_timer = 1;
            E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_7);
            E->wlse_var_04 = 1;
        }
        else
            WalkingLavaSeahorse_Func_2(k);
    }

    public static void WalkingLavaSeahorse_Func_7(ushort k)  // 0xA8DE4B
    {
        Enemy_MoveDown(k, 0x20000);
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        if ((short)(abs16((ushort)(E->wlse_var_02 - E->@base.x_pos)) - g_word_A8DCCB) >= 0)
        {
            E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_8);
            E->wlse_var_B = 0xfffc;
            E->wlse_var_C = 0;
            ushort v4 = addr_kWalkingLavaSeahorse_Ilist_DC51;
            if ((E->wlse_var_D & 0x8000) == 0)
                v4 = addr_kWalkingLavaSeahorse_Ilist_DCC1;
            E->@base.current_instruction = v4;
            E->@base.instruction_timer = 1;
        }
        else
        {
            if (E->wlse_var_04 != 0)
                return;
            int t = samus_x_pos - E->@base.x_pos;
            ushort v3;
            if (!Sign16(t))
            {
                v3 = addr_kWalkingLavaSeahorse_Ilist_DC73;
                if ((E->wlse_var_D & 0x8000) != 0)
                    return;
            }
            else
            {
                v3 = addr_kWalkingLavaSeahorse_Ilist_DC03;
                if ((E->wlse_var_D & 0x8000) == 0)
                    return;
            }
            E->@base.current_instruction = v3;
            E->@base.instruction_timer = 1;
            E->wlse_var_A = Low(Fn.nullsub_257);
        }
    }

    public static void WalkingLavaSeahorse_Func_8(ushort k)  // 0xA8DECD
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wlse_var_B << 16 | E->wlse_var_C);
        if ((WalkingLavaSeahorse_Func_2(k) & 0x8000) == 0)
            E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_9);
    }

    public static void WalkingLavaSeahorse_Func_9(ushort k)  // 0xA8DEEC
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(k);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wlse_var_B << 16 | E->wlse_var_C);
        if ((short)(E->@base.y_pos - E->wlse_var_F) >= 0)
        {
            E->@base.y_pos = E->wlse_var_F;
            E->@base.x_pos = E->wlse_var_02;
            E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_3);
        }
        else
            WalkingLavaSeahorse_Func_2(k);
    }

    public static ushort* WalkingLavaSeahorse_Instr_4(ushort k, ushort* jp)  // 0xA8DF1C
    {
        WalkingLavaSeahorse_DF20(0);
        return jp;
    }

    public static void WalkingLavaSeahorse_DF20(ushort a)  // 0xA8DF20
    {
        SpawnEprojWithGfx(a, cur_enemy_index, addr_loc_A89E90);
        QueueSfx2_Max6(Code(0xA8DF2A, 0x3F));
    }

    public static ushort* WalkingLavaSeahorse_Instr_3(ushort k, ushort* jp)  // 0xA8DF33
    {
        WalkingLavaSeahorse_DF20(2);
        return jp;
    }

    public static ushort* WalkingLavaSeahorse_Instr_5(ushort k, ushort* jp)  // 0xA8DF39
    {
        WalkingLavaSeahorse_DF20(4);
        return jp;
    }

    public static ushort* WalkingLavaSeahorse_Instr_6(ushort k, ushort* jp)  // 0xA8DF3F
    {
        short v3;
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(cur_enemy_index);
        E->wlse_var_A = Low(Fn.WalkingLavaSeahorse_Func_7);
        v3 = (short)(random_number & 3);
        if ((random_number & 3) == 0)
            v3 = 2;
        E->wlse_var_04 = (ushort)v3;
        if ((E->wlse_var_D & 0x8000) == 0)
            return (ushort*)(nuint)(addr_kWalkingLavaSeahorse_Ilist_DC57);
        return (ushort*)(nuint)(addr_kWalkingLavaSeahorse_Ilist_DBE7);
    }

    public static ushort* WalkingLavaSeahorse_Instr_2(ushort k, ushort* jp)  // 0xA8DF63
    {
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(cur_enemy_index);
        ushort wlse_var_04 = E->wlse_var_04;
        if (wlse_var_04 != 0)
            E->wlse_var_04 = (ushort)(wlse_var_04 - 1);
        return WalkingLavaSeahorse_Instr_1(cur_enemy_index, jp);
    }

    public static ushort* WalkingLavaSeahorse_Instr_1(ushort k, ushort* jp)  // 0xA8DF71
    {
        short wlse_var_D;
        Enemy_WalkingLavaSeahorse* E = Get_WalkingLavaSeahorse(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->wlse_var_D << 16) != 0)
        {
            jp = (ushort*)(nuint)(addr_stru_A8DBE9);
            wlse_var_D = (short)E->wlse_var_D;
            if (wlse_var_D < 0)
                jp = (ushort*)(nuint)(addr_stru_A8DC59);
            E->wlse_var_D = (ushort)-wlse_var_D;
        }
        else
            EnemyFunc_C8AD(cur_enemy_index);
        return jp;
    }

    public static void WreckedShipOrbs_Init()  // 0xA8E388
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = g_off_A8E380[E->wsos_parameter_1];
        int v1 = 8 * E->wsos_parameter_2 >> 1;
        E->wsos_var_01 = kCommonEnemySpeeds_Linear[v1];
        E->wsos_var_00 = kCommonEnemySpeeds_Linear[v1 + 1];
        E->wsos_var_03 = kCommonEnemySpeeds_Linear[v1 + 2];
        E->wsos_var_02 = kCommonEnemySpeeds_Linear[v1 + 3];
    }

    public static void CallWreckedShipOrbsA(uint ea)
    {
        switch (ea)
        {
            case Fn.WreckedShipOrbs_Func_3: WreckedShipOrbs_Func_3(); return;
            case Fn.WreckedShipOrbs_Func_4: WreckedShipOrbs_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void CallWreckedShipOrbsB(uint ea)
    {
        switch (ea)
        {
            case Fn.WreckedShipOrbs_Func_5: WreckedShipOrbs_Func_5(); return;
            case Fn.WreckedShipOrbs_Func_6: WreckedShipOrbs_Func_6(); return;
            default: Unreachable(); break;
        }
    }

    public static void WreckedShipOrbs_Main()  // 0xA8E3C3
    {
        WreckedShipOrbs_Func_1();
        WreckedShipOrbs_Func_2();
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        CallWreckedShipOrbsA((uint)(E->wsos_var_A | 0xA80000));
        CallWreckedShipOrbsB((uint)(E->wsos_var_B | 0xA80000));
    }

    public static void WreckedShipOrbs_Func_1()  // 0xA8E3D9
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        E->wsos_var_A = Low(Fn.WreckedShipOrbs_Func_3);
        if ((GetSamusEnemyDelta_Y(cur_enemy_index) & 0x8000) == 0)
            E->wsos_var_A = Low(Fn.WreckedShipOrbs_Func_4);
    }

    public static void WreckedShipOrbs_Func_2()  // 0xA8E3EF
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        E->wsos_var_B = Low(Fn.WreckedShipOrbs_Func_5);
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            E->wsos_var_B = Low(Fn.WreckedShipOrbs_Func_6);
    }

    public static void WreckedShipOrbs_Func_3()  // 0xA8E405
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wsos_var_03 << 16 | E->wsos_var_02);
    }

    public static void WreckedShipOrbs_Func_4()  // 0xA8E424
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->wsos_var_01 << 16 | E->wsos_var_00);
    }

    public static void WreckedShipOrbs_Func_5()  // 0xA8E443
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->wsos_var_03 << 16 | E->wsos_var_02);
    }

    public static void WreckedShipOrbs_Func_6()  // 0xA8E462
    {
        Enemy_WreckedShipOrbs* E = Get_WreckedShipOrbs(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->wsos_var_01 << 16 | E->wsos_var_00);
    }

    public static ushort* WreckedShipSpark_Instr_2(ushort k, ushort* jp)  // 0xA8E61D
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(cur_enemy_index);
        E->@base.properties |= kEnemyProps_Tangible;
        return jp;
    }

    public static ushort* WreckedShipSpark_Instr_1(ushort k, ushort* jp)  // 0xA8E62A
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(cur_enemy_index);
        E->@base.properties &= 0xfbff;
        return jp;
    }

    public static void WreckedShipSpark_Func_4(ushort k, ushort r18)  // 0xA8E6F6
    {
        short wssk_var_E;
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(k);
        wssk_var_E = (short)E->wssk_var_E;
        if (wssk_var_E < 0)
            wssk_var_E = (short)((NextRandom() & 0x3F) + 4);
        E->wssk_var_F = (ushort)(r18 + wssk_var_E);
    }

    public static void WreckedShipSpark_Init()  // 0xA8E637
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(cur_enemy_index);
        int v2 = E->wssk_parameter_1 & 3;
        E->wssk_var_B = g_off_A8E688[v2];
        E->wssk_var_E = E->wssk_parameter_2;
        WreckedShipSpark_Func_4(cur_enemy_index, 0);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = g_off_A8E682[v2];
        E->@base.timer = 0;
        E->@base.instruction_timer = 1;
        if ((boss_bits_for_area[area_index] & 1) == 0)
            E->@base.properties |= *(ushort*)((byte*)&gVramWriteEntry(0)[6].vram_dst + 1);
    }

    public static void CallWreckedShipSpark(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.WreckedShipSpark_Func_1: WreckedShipSpark_Func_1(k); return;
            case Fn.WreckedShipSpark_Func_2: WreckedShipSpark_Func_2(k); return;
            case Fn.WreckedShipSpark_Func_3: WreckedShipSpark_Func_3(k); return;
            case Fn.nullsub_259: return;
            default: Unreachable(); break;
        }
    }

    public static void WreckedShipSpark_Main()  // 0xA8E68E
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(cur_enemy_index);
        CallWreckedShipSpark((uint)(E->wssk_var_B | 0xA80000), cur_enemy_index);
    }

    public static void WreckedShipSpark_Func_1(ushort k)  // 0xA8E695
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(k);
        if (E->wssk_var_F == 1)
        {
            E->wssk_var_B = Low(Fn.WreckedShipSpark_Func_2);
            E->@base.current_instruction = addr_kWreckedShipSpark_Ilist_E5A7;
            E->@base.instruction_timer = 1;
            WreckedShipSpark_Func_4(k, 0);
        }
        else
            --E->wssk_var_F;
    }

    public static void WreckedShipSpark_Func_2(ushort k)  // 0xA8E6B7
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(k);
        if (E->wssk_var_F == 1)
        {
            E->wssk_var_B = Low(Fn.WreckedShipSpark_Func_1);
            E->@base.current_instruction = addr_kWreckedShipSpark_Ilist_E5E5;
            E->@base.instruction_timer = 1;
            WreckedShipSpark_Func_4(k, 8);
        }
        else
            --E->wssk_var_F;
    }

    public static void WreckedShipSpark_Func_3(ushort k)  // 0xA8E6DC
    {
        Enemy_WreckedShipSpark* E = Get_WreckedShipSpark(k);
        if (E->wssk_var_F == 1)
        {
            ushort v2 = cur_enemy_index;
            SpawnEprojWithGfx(0, cur_enemy_index, addr_kEproj_Sparks);
            WreckedShipSpark_Func_4(v2, 0);
        }
        else
            --E->wssk_var_F;
    }

    public static void WreckedShipSpark_Shot()  // 0xA8E70E
    {
        projectile_dir[collision_detection_index] &= 0xffef;
    }

    public static void BlueBrinstarFaceBlock_Init()  // 0xA8E82E
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->current_instruction = addr_kBlueBrinstarFaceBlock_Ilist_E828;
        ushort v1 = Low(Fn.BlueBrinstarFaceBlock_Func_1);
        if ((collected_items & 4) == 0)
            v1 = Low(Fn.nullsub_170_A8);
        enemy_gfx_drawn_hook.addr = v1;
        *(ushort*)Ptr(ref enemy_gfx_drawn_hook.bank) = 168;
        variables_for_enemy_graphics_drawn_hook[0] = (ushort)((16 * v0->palette_index & 0xFF00) >> 8);
        variables_for_enemy_graphics_drawn_hook[2] = 16;
        v0->parameter_2 = (ushort)((v0->parameter_2 & 1) >> 2 | (v0->parameter_2 & 1) << 15);
    }

    public static void BlueBrinstarFaceBlock_Func_1()  // 0xA8E86E
    {
        if (door_transition_flag_enemies == 0 && --variables_for_enemy_graphics_drawn_hook[2] == 0)
        {
            variables_for_enemy_graphics_drawn_hook[2] = 16;
            ushort v0 = variables_for_enemy_graphics_drawn_hook[0];
            ushort v1 = (ushort)(8 * variables_for_enemy_graphics_drawn_hook[1]);
            int n = 4;
            do
            {
                palette_buffer[(v0 >> 1) + 137] = g_word_A8E7CC[v1 >> 1];
                v1 += 2;
                v0 += 2;
            }
            while (--n != 0);
            variables_for_enemy_graphics_drawn_hook[1] = (ushort)((byte)variables_for_enemy_graphics_drawn_hook[1] + 1 & 7);
        }
    }

    public static void BlueBrinstarFaceBlock_Main()  // 0xA8E8AE
    {
        if ((collected_items & 4) != 0)
        {
            enemy_gfx_drawn_hook.addr = Low(Fn.BlueBrinstarFaceBlock_Func_1);
            EnemyData* v1 = gEnemyData(cur_enemy_index);
            variables_for_enemy_graphics_drawn_hook[0] = (ushort)((16 * v1->palette_index & 0xFF00) >> 8);
            if (v1->ai_var_A == 0)
            {
                ushort SamusEnemyDelta_Y = GetSamusEnemyDelta_Y(cur_enemy_index);
                if ((short)(Abs16(SamusEnemyDelta_Y) - v1->parameter_1) < 0)
                {
                    ushort SamusEnemyDelta_X = GetSamusEnemyDelta_X(cur_enemy_index);
                    v1->ai_var_B = SamusEnemyDelta_X;
                    if ((short)(Abs16(SamusEnemyDelta_X) - v1->parameter_1) < 0 && (v1->ai_var_B & 0x8000) != v1->parameter_2)
                    {
                        ushort v4 = addr_kBlueBrinstarFaceBlock_Ilist_E80C;
                        if ((v1->ai_var_B & 0x8000) == 0)
                            v4 = addr_kBlueBrinstarFaceBlock_Ilist_E81A;
                        v1->current_instruction = v4;
                        v1->instruction_timer = 1;
                        v1->ai_var_A = 1;
                        variables_for_enemy_graphics_drawn_hook[2] = 16;
                    }
                }
            }
        }
    }

    public static void BlueBrinstarFaceBlock_Shot()  // 0xA8E91D
    {
        projectile_dir[collision_detection_index] &= 0xffef;
    }

    public static void KiHunter_Init()  // 0xA8F188
    {
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->khr_var_14 = 0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kKiHunter_Ilist_E9FA;
        E->khr_var_F = 0;
        E->khr_var_A = Low(Fn.KiHunter_Func_1);
        E->khr_var_08 = 0;
        E->khr_var_09 = 1;
        E->khr_var_06 = 0;
        E->khr_var_07 = 0xffff;
        ushort v1 = (ushort)(E->@base.y_pos - 16);
        E->khr_var_0A = v1;
        E->khr_var_0B = (ushort)(v1 + 32);
        E->khr_var_0C = E->@base.x_pos;
        E->khr_var_0D = E->@base.y_pos;
        if ((E->khr_parameter_1 & 0x8000) != 0)
        {
            E->khr_var_14 = 1;
            E->khr_var_A = Low(Fn.KiHunter_Func_4);
            E->khr_var_08 = 0;
            E->khr_var_09 = 1;
        }
    }

    public static void KiHunterWings_Init()  // 0xA8F214
    {
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kKiHunter_Ilist_EA4E;
        int v2 = cur_enemy_index >> 1;
        E->@base.y_pos = enemy_drawing_queue[v2 + 93];
        E->@base.x_pos = enemy_drawing_queue[v2 + 91];
        E->khr_var_A = Low(Fn.KiHunter_Func_9);
        E->@base.palette_index = enemy_drawing_queue[v2 + 105];
        E->@base.vram_tiles_index = enemy_drawing_queue[v2 + 106];
        if ((enemy_drawing_queue_sizes[v2 + 6] & 0x8000) != 0)
            E->@base.properties |= kEnemyProps_Deleted;
    }

    public static void CallKiHunterFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.KiHunter_Func_1: KiHunter_Func_1(k); return;
            case Fn.KiHunter_Func_2: KiHunter_Func_2(k); return;
            case Fn.KiHunter_Func_3: KiHunter_Func_3(k); return;
            case Fn.KiHunter_Func_4: KiHunter_Func_4(k); return;
            case Fn.KiHunter_Func_5: KiHunter_Func_5(k); return;
            case Fn.KiHunter_Func_6: KiHunter_Func_6(k); return;
            case Fn.KiHunter_Func_7: KiHunter_Func_7(k); return;
            case Fn.KiHunter_Func_8: KiHunter_Func_8(k); return;
            case Fn.KiHunter_Func_9: KiHunter_Func_9(k); return;
            case Fn.KiHunter_Func_10: KiHunter_Func_10(k); return;
            case Fn.nullsub_346: return;
            default: Unreachable(); break;
        }
    }

    public static void KiHunter_Main()  // 0xA8F25C
    {
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        CallKiHunterFunc((uint)(E->khr_var_A | 0xA80000), cur_enemy_index);
    }

    public static void KiHunterWings_Main()  // 0xA8F262
    {
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        CallKiHunterFunc((uint)(E->khr_var_A | 0xA80000), cur_enemy_index);
    }

    public static void KiHunter_Func_1(ushort k)  // 0xA8F268
    {
        short v4;
        Enemy_KiHunter* E = Get_KiHunter(k);
        if (Enemy_MoveDown(k, (int)((uint)E->khr_var_09 << 16 | E->khr_var_08)) != 0)
            v4 = (short)-E->khr_var_09;
        else
        {
            ushort y_pos = E->@base.y_pos;
            if ((short)(y_pos - E->khr_var_0A) < 0)
                v4 = 1;
            else
            {
                if ((short)(y_pos - E->khr_var_0B) < 0)
                    goto LABEL_8;
                v4 = -1;
            }
        }
        E->khr_var_09 = (ushort)v4;
        LABEL_8:
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->khr_var_07 << 16 | E->khr_var_06)) != 0)
        {
            ushort v5 = 0;
            bool v6 = (-E->khr_var_07 & 0x8000) != 0;
            E->khr_var_07 = (ushort)-E->khr_var_07;
            if (!v6)
                v5 = 4;
            int v7 = v5 >> 1;
            E->@base.current_instruction = g_off_A8F3B0[v7];
            Enemy_KiHunter* E1 = Get_KiHunter(k + 64);
            E1->@base.current_instruction = g_off_A8F3B0[v7 + 1];
            E->@base.instruction_timer = 1;
            E1->@base.instruction_timer = 1;
        }
        EnemyFunc_C8AD(k);
        ushort r18 = (ushort)(samus_x_pos - E->@base.x_pos);
        ushort r20 = abs16(r18);
        if ((short)(r20 - g_word_A8F180) < 0 && !Sign16(samus_y_pos - E->@base.y_pos - 32))
        {
            ushort r24 = (ushort)(samus_y_pos - E->@base.y_pos);
            ushort v9;
            if ((r18 & 0x8000) != 0)
            {
                E->khr_var_00 = 0xfffe;
                E->khr_var_02 = 0;
                E->khr_var_03 = 0;
                E->khr_var_04 = 0xffff;
                E->khr_var_07 = 0xffff;
                E->khr_var_05 = 0xe000;
                E->khr_var_F = 255;
                E->khr_var_0E = 240;
                v9 = 0;
            }
            else
            {
                E->khr_var_00 = 2;
                E->khr_var_02 = 0;
                E->khr_var_03 = 0;
                E->khr_var_04 = 0;
                E->khr_var_05 = 0x2000;
                E->khr_var_F = 128;
                E->khr_var_07 = 1;
                E->khr_var_0E = 144;
                v9 = 4;
            }
            int v10 = v9 >> 1;
            E->@base.current_instruction = g_off_A8F3B0[v10];
            Enemy_KiHunter* E1 = Get_KiHunter(k + 64);
            E1->@base.current_instruction = g_off_A8F3B0[v10 + 1];
            E->@base.instruction_timer = 1;
            E1->@base.instruction_timer = 1;
            E->khr_var_B = (ushort)(r18 + E->@base.x_pos);
            E->khr_var_C = E->@base.y_pos;
            E->khr_var_A = Low(Fn.KiHunter_Func_2);
            E->khr_var_12 = r24;
            E->khr_var_11 = r20;
            E->khr_var_10 = 0;
        }
    }

    public static void KiHunter_Func_2(ushort k)  // 0xA8F3B8
    {
        Enemy_KiHunter* E = null;
        ushort v2 = 0;
        ushort r20 = 0;
        E = Get_KiHunter(k);
        if ((E->khr_var_04 & 0x8000) == 0)
        {
            if ((short)(E->khr_var_F - E->khr_var_0E) < 0)
                goto LABEL_9;
        }
        else if ((short)(E->khr_var_F - E->khr_var_0E) >= 0)
            goto LABEL_9;
        if (E->khr_var_10 == 0)
        {
            E->khr_var_10 = 1;
            v2 = addr_kKiHunter_Ilist_EA32;
            if ((E->khr_var_04 & 0x8000) != 0)
                v2 = addr_kKiHunter_Ilist_EA08;
            E->@base.current_instruction = v2;
            E->@base.instruction_timer = 1;
        }
        LABEL_9:
        if ((E->khr_var_04 & 0x8000) == 0)
        {
            AddToHiLo(&E->khr_var_02, &E->khr_var_03, (uint)E->khr_var_04 << 16 | E->khr_var_05);
            if ((short)(E->khr_var_02 - E->khr_var_00) >= 0)
                E->khr_var_02 = E->khr_var_00;
            E->khr_var_F += E->khr_var_02;
            if (!Sign16(E->khr_var_F - 256))
            {
                E->khr_var_A = Low(Fn.KiHunter_Func_1);
                return;
            }
        }
        else
        {
            AddToHiLo(&E->khr_var_02, &E->khr_var_03, (uint)E->khr_var_04 << 16 | E->khr_var_05);
            if ((short)(E->khr_var_02 - E->khr_var_00) < 0)
                E->khr_var_02 = E->khr_var_00;
            E->khr_var_F += E->khr_var_02;
            if (Sign16(E->khr_var_F - 128))
            {
                E->khr_var_A = Low(Fn.KiHunter_Func_1);
                return;
            }
        }
        r20 = (ushort)(E->khr_var_B + CosineMult8bit(E->khr_var_F, E->khr_var_11) - E->@base.x_pos);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)r20 << 16) != 0)
        {
            if ((E->khr_var_04 & 0x8000) == 0)
            {
                E->khr_var_06 = 0;
                E->khr_var_07 = 0xffff;
            }
            else
            {
                E->khr_var_06 = 0;
                E->khr_var_07 = 1;
            }
            goto LABEL_24;
        }
        EnemyFunc_C8AD(k);
        r20 = (ushort)(E->khr_var_C + SineMult8bit(E->khr_var_F, E->khr_var_12) - E->@base.y_pos);
        if (Enemy_MoveDown(k, (short)r20 << 16) == 0)
            goto end_1;
        LABEL_24:
        E->khr_var_A = Low(Fn.KiHunter_Func_3);
        E->khr_var_08 = 0;
        E->khr_var_09 = 0xffff;
        end_1:
        ;
    }

    public static void KiHunter_Func_3(ushort k)  // 0xA8F4ED
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->khr_var_07 << 16 | E->khr_var_06)) != 0 || After(EnemyFunc_C8AD(k), Enemy_MoveDown(k, (int)((uint)E->khr_var_09 << 16 | E->khr_var_08))) != 0 || (short)(E->@base.y_pos - E->khr_var_0D) < 0)
            E->khr_var_A = Low(Fn.KiHunter_Func_1);
    }

    public static ushort* KiHunter_Instr_1(ushort k, ushort* jp)  // 0xA8F526
    {
        ushort result = addr_kKiHunter_Ilist_E9FA;
        ushort r18 = addr_kKiHunter_Ilist_EA4E;
        Enemy_KiHunter* E = Get_KiHunter(k);
        if ((E->khr_var_07 & 0x8000) == 0)
        {
            result = addr_kKiHunter_Ilist_EA24;
            r18 = addr_kKiHunter_Ilist_EA5E;
        }
        E->@base.current_instruction = r18;
        E->@base.instruction_timer = 1;
        Enemy_KiHunter* E1 = Get_KiHunter(k + 64);
        if (E1->khr_var_A == Low(Fn.KiHunter_Func_9))
        {
            E1->@base.current_instruction = r18;
            E1->@base.instruction_timer = 1;
        }
        return (ushort*)(nuint)(result);
    }

    public static void KiHunter_Func_4(ushort k)  // 0xA8F55A
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        if (Enemy_MoveDown(k, (int)((uint)E->khr_var_09 << 16 | E->khr_var_08)) != 0)
            E->khr_var_A = Low(Fn.KiHunter_Func_5);
        else
            AddToHiLo(&E->khr_var_09, &E->khr_var_08, (uint)g_word_A8F184 << 16 | g_word_A8F182);
    }

    public static void KiHunter_Func_5(ushort k)  // 0xA8F58B
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        E->khr_var_A = addr_locret_A8F5E3;
        E->khr_var_08 = 0;
        E->khr_var_09 = (ushort)((random_number & 1) - 8);
        if ((short)(E->@base.x_pos - samus_x_pos) >= 0)
        {
            E->khr_var_06 = 0;
            E->khr_var_07 = 0xfffe;
            E->@base.current_instruction = addr_kKiHunter_Ilist_EA8A;
        }
        else
        {
            E->khr_var_06 = 0;
            E->khr_var_07 = 2;
            E->@base.current_instruction = addr_kKiHunter_Ilist_EAA6;
        }
        E->@base.instruction_timer = 1;
    }

    public static ushort* KiHunter_Instr_2(ushort k, ushort* jp)  // 0xA8F5E4
    {
        Get_KiHunter(cur_enemy_index)->khr_var_A = Low(Fn.KiHunter_Func_6);
        return jp;
    }

    public static void KiHunter_Func_6(ushort k)  // 0xA8F5F0
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        if (Enemy_MoveDown(k, (int)((uint)E->khr_var_09 << 16 | E->khr_var_08)) != 0)
        {
            if ((E->khr_var_09 & 0x8000) != 0)
                E->khr_var_09 = 1;
            else
            {
                E->khr_var_08 = 0;
                E->khr_var_09 = 0xfffc;
                E->khr_var_A = addr_locret_A8F5E3;
                E->khr_var_0F = 12;
                ushort v4 = addr_kKiHunter_Ilist_EAC2;
                if (!Sign16(E->@base.current_instruction + 0x155A))
                    v4 = addr_kKiHunter_Ilist_EADA;
                E->@base.current_instruction = v4;
                E->@base.instruction_timer = 1;
            }
        }
        else if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->khr_var_07 << 16 | E->khr_var_06)) != 0)
            E->khr_var_07 = (ushort)-E->khr_var_07;
        else
        {
            EnemyFunc_C8AD(k);
            AddToHiLo(&E->khr_var_09, &E->khr_var_08, (uint)g_word_A8F184 << 16 | g_word_A8F182);
        }
    }

    public static ushort* KiHunter_Instr_3(ushort k, ushort* jp)  // 0xA8F67F
    {
        Get_KiHunter(cur_enemy_index)->khr_var_A = Low(Fn.KiHunter_Func_7);
        return jp;
    }

    public static void KiHunter_Func_7(ushort k)  // 0xA8F68B
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        ushort v2 = (ushort)(E->khr_var_0F - 1);
        E->khr_var_0F = v2;
        if (v2 == 0)
        {
            ushort v3 = Low(Fn.KiHunter_Func_5);
            ushort v4 = abs16((ushort)(E->@base.x_pos - samus_x_pos));
            if (Sign16(v4 - 96))
                v3 = Low(Fn.KiHunter_Func_8);
            E->khr_var_A = v3;
        }
    }

    public static void KiHunter_Func_8(ushort k)  // 0xA8F6B3
    {
        ushort v1 = addr_kKiHunter_Ilist_EAF2;
        Enemy_KiHunter* E = Get_KiHunter(k);
        if ((short)(E->@base.x_pos - samus_x_pos) < 0)
            v1 = addr_kKiHunter_Ilist_EB10;
        E->@base.current_instruction = v1;
        E->@base.instruction_timer = 1;
        E->khr_var_A = addr_locret_A8F5E3;
    }

    public static ushort* KiHunter_Instr_4(ushort k, ushort* jp)  // 0xA8F6D2
    {
        sub_A8F6DC(k, addr_loc_A8CF18);
        return jp;
    }

    public static ushort* KiHunter_Instr_5(ushort k, ushort* jp)  // 0xA8F6D8
    {
        sub_A8F6DC(k, addr_loc_A8CF26);
        return jp;
    }

    public static void sub_A8F6DC(ushort k, ushort j)  // 0xA8F6DC
    {
        QueueSfx2_Max6(Code(0xA8F6DC, 0x4C));
        SpawnEprojWithGfx(0, cur_enemy_index, j);
        Get_KiHunter(cur_enemy_index)->khr_var_0F = 24;
    }

    public static void KiHunter_Func_9(ushort k)  // 0xA8F6F3
    {
        int v1 = k >> 1;
        Enemy_KiHunter* E = Get_KiHunter(k);
        E->@base.x_pos = enemy_drawing_queue[v1 + 91];
        E->@base.y_pos = enemy_drawing_queue[v1 + 93];
    }

    public static void KiHunter_Shot()  // 0xA8F701
    {
        NormalEnemyShotAi();
        ushort old_cur_enemy_index = cur_enemy_index;
        Enemy_KiHunter* EK = Get_KiHunter(cur_enemy_index);
        Enemy_KiHunter* E1 = Get_KiHunter(cur_enemy_index + 64);
        ushort health = EK->@base.health;
        if (health != 0)
        {
            if (health == E1->khr_parameter_1 || (short)(health - E1->khr_parameter_1) < 0)
            {
                if (EK->khr_var_14 == 0)
                {
                    EK->khr_var_14 = 1;
                    EK->khr_var_A = Low(Fn.KiHunter_Func_4);
                    EK->khr_var_08 = 0;
                    EK->khr_var_09 = 1;
                    cur_enemy_index = (ushort)(old_cur_enemy_index + 64);
                    if (E1->khr_var_A != Low(Fn.KiHunter_Func_10))
                    {
                        E1->khr_var_07 = E1->@base.y_pos;
                        E1->khr_var_08 = E1->@base.x_pos;
                        KiHunter_Func_17();
                        KiHunter_Func_12();
                        KiHunter_Func_13();
                        E1->khr_var_F = 0xe000;
                        E1->khr_var_A = Low(Fn.KiHunter_Func_10);
                        E1->khr_var_00 = Low(Fn.KiHunter_Func_11);
                        E1->khr_var_06 = (ushort)(E1->khr_var_07 - E1->khr_var_0B);
                        E1->khr_var_05 = E1->@base.x_pos;
                        E1->khr_var_B = E1->khr_var_0A;
                        E1->@base.current_instruction = addr_kKiHunter_Ilist_EA7E;
                        E1->@base.spritemap_pointer = addr_kSpritemap_Nothing_A8;
                        E1->@base.instruction_timer = 1;
                        E1->@base.timer = 0;
                        E1->@base.properties |= kEnemyProps_ProcessedOffscreen;
                    }
                    cur_enemy_index = old_cur_enemy_index;
                }
            }
            else
            {
                E1->@base.ai_handler_bits = EK->@base.ai_handler_bits;
                E1->@base.frozen_timer = EK->@base.frozen_timer;
                E1->@base.invincibility_timer = EK->@base.invincibility_timer;
                E1->@base.flash_timer = EK->@base.flash_timer;
            }
        }
        else
            E1->@base.properties = 512;
    }

    public static void CallKiHunterBFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.KiHunter_Func_11: KiHunter_Func_11(); return;
            case Fn.KiHunter_Func_14: KiHunter_Func_14(); return;
            default: Unreachable(); break;
        }
    }

    public static void KiHunter_Func_10(ushort k)  // 0xA8F7CF
    {
        ushort r18 = Get_KiHunter(cur_enemy_index)->khr_var_00;
        CallKiHunterBFunc((uint)(r18 | 0xA80000));
    }

    public static void KiHunter_Func_11()  // 0xA8F7DB
    {
        short v2;
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->khr_var_F += *(ushort*)((byte*)&kCommonEnemySpeeds_Quadratic[2] + 8 * (byte)(E->khr_var_B >> 8) + 1);
        E->@base.y_pos = (ushort)(E->khr_var_06 + SineMult8bit((byte)(E->khr_var_F >> 8), g_byte_A8F186) - E->khr_var_04);
        E->@base.x_pos = (ushort)(E->khr_var_05 + CosineMult8bit((byte)(E->khr_var_F >> 8), g_byte_A8F186) - E->khr_var_03);
        if (Sign16(E->khr_var_F + 0x4000))
            KiHunter_Func_16(cur_enemy_index);
        else
        {
            v2 = (short)(E->khr_var_B - 384);
            if (v2 < 0)
                v2 = 256;
            E->khr_var_B = (ushort)v2;
        }
    }

    public static void KiHunter_Func_12()  // 0xA8F851
    {
        ushort v1 = CosineMult8bit(0xE0, g_byte_A8F186);
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->khr_var_03 = v1;
        E->khr_var_04 = SineMult8bit(0xE0, g_byte_A8F186);
    }

    public static void KiHunter_Func_13()  // 0xA8F87F
    {
        ushort v1 = CosineMult8bit(0xA0, g_byte_A8F186);
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->khr_var_01 = v1;
        E->khr_var_02 = SineMult8bit(0xA0, g_byte_A8F186);
    }

    public static void KiHunter_Func_14()  // 0xA8F8AD
    {
        short khr_var_07;
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->khr_var_F += *(ushort*)((byte*)kCommonEnemySpeeds_Quadratic + 8 * (byte)(E->khr_var_B >> 8) + 1);
        ushort r20 = (ushort)(E->khr_var_06 + SineMult8bit((byte)(E->khr_var_F >> 8), g_byte_A8F186) - E->khr_var_02 - E->@base.y_pos);
        if (Enemy_MoveDown(cur_enemy_index, (short)r20 << 16) != 0)
        {
            E->@base.properties |= kEnemyProps_Deleted;
            E->@base.x_pos = E->khr_var_08;
            khr_var_07 = (short)E->khr_var_07;
            E->@base.y_pos = (ushort)khr_var_07;
        }
        else
        {
            E->@base.x_pos = (ushort)(E->khr_var_05 + CosineMult8bit((byte)(E->khr_var_F >> 8), g_byte_A8F186) - E->khr_var_01);
            if (!Sign16(E->khr_var_F + 0x4000))
            {
                KiHunter_Func_15(cur_enemy_index);
                return;
            }
            khr_var_07 = (short)(E->khr_var_B - 384);
            if (khr_var_07 < 0)
                khr_var_07 = 256;
        }
        Get_KiHunter(cur_enemy_index)->khr_var_B = (ushort)khr_var_07;
    }

    public static void KiHunter_Func_15(ushort k)  // 0xA8F947
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        E->khr_var_00 = Low(Fn.KiHunter_Func_11);
        E->khr_var_B = E->khr_var_0A;
        E->khr_var_F = 0xe000;
        E->khr_var_05 = E->@base.x_pos;
        E->khr_var_06 = E->@base.y_pos;
    }

    public static void KiHunter_Func_16(ushort k)  // 0xA8F96A
    {
        Enemy_KiHunter* E = Get_KiHunter(k);
        E->khr_var_00 = Low(Fn.KiHunter_Func_14);
        E->khr_var_B = E->khr_var_0A;
        E->khr_var_F = 0xa000;
        E->khr_var_05 = E->@base.x_pos;
        E->khr_var_06 = E->@base.y_pos;
    }

    public static void KiHunter_Func_17()  // 0xA8F98D
    {
        ushort v5;
        Enemy_KiHunter* E = Get_KiHunter(cur_enemy_index);
        E->khr_var_0A = 0;
        E->khr_var_B = 0;
        do
        {
            ushort v3 = (ushort)(E->khr_var_0A + 384);
            E->khr_var_0A = v3;
            v3 >>= 8;
            v5 = (ushort)(*(ushort*)((byte*)kCommonEnemySpeeds_Quadratic + 8 * v3 + 1) + E->khr_var_D);
            E->khr_var_D = v5;
        }
        while (Sign16(v5 - 0x2000));
    }
}
