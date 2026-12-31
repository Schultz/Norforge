// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<short> g_word_B39E77 = Table<short>([2, 3, 4], at: 0xB39E77);
    private static ushort* g_off_B3882B => (ushort*)RomPtr(0xB3882B);
    private static ushort* g_off_B38833 => (ushort*)RomPtr(0xB38833);
    private static ushort* g_off_B3946B => (ushort*)RomPtr(0xB3946B);
    private static ushort* g_off_B3948B => (ushort*)RomPtr(0xB3948B);
    private static ushort* g_off_B3E724 => (ushort*)RomPtr(0xB3E724);
    private static ushort* g_off_B3E72A => (ushort*)RomPtr(0xB3E72A);
    private static ushort* g_word_B3949B => (ushort*)RomPtr(0xB3949B);
    private static ushort* g_word_B394BB => (ushort*)RomPtr(0xB394BB);
    private static ushort* g_word_B3E718 => (ushort*)RomPtr(0xB3E718);
    private static ushort* g_word_B3E71E => (ushort*)RomPtr(0xB3E71E);
    private static ushort* g_word_B3E730 => (ushort*)RomPtr(0xB3E730);
    private static ushort* kBotwoonHealthBasedPalette => (ushort*)RomPtr(0xB3971B);
    private static ushort* kBotwoonHealthThresForPalChange => (ushort*)RomPtr(0xB3981B);

    public static void Enemy_GrappleReact_NoInteract_B3()  // 0xB38000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_KillEnemy_B3()  // 0xB3800A
    {
        EnemyGrappleDeath();
    }

    public static void Enemy_GrappleReact_CancelBeam_B3()  // 0xB3800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalTouchAI_B3()  // 0xB38023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalTouchAI_SkipDeathAnim_B3()  // 0xB38028
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void Enemy_NormalShotAI_B3()  // 0xB3802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalShotAI_SkipSomeParts_B3()  // 0xB38032
    {
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
    }

    public static void Enemy_NormalPowerBombAI_SkipDeathAnim_B3()  // 0xB3803C
    {
        NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
    }

    public static void Enemy_NormalFrozenAI_B3()  // 0xB38041
    {
        NormalEnemyFrozenAI();
    }

    public static ushort* Enemy_SetAiPreInstr_B3(ushort k, ushort* jp)  // 0xB3806B
    {
        gEnemyData(k)->ai_preinstr = jp[0];
        return jp + 1;
    }

    public static ushort* Enemy_ClearAiPreInstr_B3(ushort k, ushort* jp)  // 0xB38074
    {
        gEnemyData(k)->ai_preinstr = Low(Fn.nullsub_171_B3);
        return jp;
    }

    public static void UnusedSpinningTurtleEye_Init()  // 0xB386FB
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->properties |= kEnemyProps_DisableSamusColl;
        v0->current_instruction = addr_kUnusedSpinningTurtleEye_Ilist_86A7;
    }

    public static void UnusedSpinningTurtleEye_Main()  // 0xB3870E
    {
    }

    public static void BrinstarPipeBug_Init()  // 0xB3883B
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        PipeBug->pbg_var_B = PipeBug->@base.x_pos;
        ushort y_pos = PipeBug->@base.y_pos;
        PipeBug->pbg_var_C = y_pos;
        PipeBug->pbg_var_00 = (ushort)(y_pos - 16);
        PipeBug->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_1);
        PipeBug->pbg_var_D = 48;
        PipeBug->pbg_var_E = 0;
        PipeBug->pbg_var_01 = 0;
        PipeBug->@base.current_instruction = addr_kBrinstarPipeBug_Ilist_87AB;
        if (PipeBug->pbg_parameter_1 != 0)
            PipeBug->@base.current_instruction = addr_kBrinstarPipeBug_Ilist_8A1D;
    }

    public static void BrinstarPipeBug_Main()  // 0xB3887A
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        CallEnemyPreInstr((uint)(PipeBug->pbg_var_F | 0xB30000));
    }

    public static void BrinstarPipeBug_PreInstr_1(ushort k)  // 0xB38880
    {
        if (CheckIfEnemyIsOnScreen() == 0)
            Get_PipeBug(cur_enemy_index)->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_2);
    }

    public static void BrinstarPipeBug_PreInstr_2(ushort k)  // 0xB38890
    {
        short SamusEnemyDelta_Y;
        SamusEnemyDelta_Y = (short)GetSamusEnemyDelta_Y(k);
        if (SamusEnemyDelta_Y < 0 && !Sign16(SamusEnemyDelta_Y + 96))
        {
            Enemy_PipeBug* PipeBug = Get_PipeBug(k);
            ushort a = GetSamusEnemyDelta_X(k);
            PipeBug->pbg_var_A = (ushort)(PipeBug->pbg_var_A & 0x7fff | a & 0x8000);
            if (abs16((ushort)(PipeBug->@base.x_pos - samus_x_pos)) < Code(0xB388B4, 0x40))
            {
                PipeBug->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_3);
                PipeBug->@base.properties &= 0xfeff;
                PipeBug->@base.timer = 0;
                ushort v4;
                if ((PipeBug->pbg_var_A & 0x8000) != 0)
                    v4 = 0;
                else
                    v4 = 2;
                PipeBug->pbg_var_E = v4;
                BrinstarPipeBug_Func_1();
            }
        }
    }

    public static void BrinstarPipeBug_PreInstr_3(ushort k)  // 0xB388E3
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(k);
        bool v2 = PipeBug->@base.y_subpos-- != 0;
        PipeBug->@base.y_pos += (ushort)((v2 ? 1 : 0) - 2);
        if ((short)(PipeBug->pbg_var_00 - PipeBug->@base.y_pos) >= 0 && PipeBug->@base.y_pos < samus_y_pos)
        {
            PipeBug->pbg_var_E |= 1;
            BrinstarPipeBug_Func_1();
            PipeBug->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_4);
        }
    }

    public static void BrinstarPipeBug_PreInstr_4(ushort k)  // 0xB3891C
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(k);
        if ((PipeBug->pbg_var_A & 0x8000) == 0)
        {
            PipeBug->@base.x_subpos = PipeBug->@base.x_subpos;
            PipeBug->@base.x_pos = (ushort)(PipeBug->@base.x_pos + 2);
        }
        else
        {
            PipeBug->@base.x_subpos = PipeBug->@base.x_subpos;
            PipeBug->@base.x_pos = (ushort)(PipeBug->@base.x_pos - 2);
        }
        if ((IsEnemyLeavingScreen(k) & 1) != 0)
        {
            PipeBug->@base.x_pos = PipeBug->pbg_var_B;
            PipeBug->@base.x_subpos = 0;
            ushort pbg_var_C = PipeBug->pbg_var_C;
            PipeBug->@base.y_pos = pbg_var_C;
            PipeBug->@base.y_subpos = pbg_var_C;
            PipeBug->pbg_var_E = 0;
            BrinstarPipeBug_Func_1();
            PipeBug->@base.properties |= kEnemyProps_Invisible;
            PipeBug->pbg_var_D = 48;
            PipeBug->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_5);
        }
    }

    public static void BrinstarPipeBug_PreInstr_5(ushort k)  // 0xB3897E
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        if (E->pbg_var_D-- == 1)
            E->pbg_var_F = Low(Fn.BrinstarPipeBug_PreInstr_2);
    }

    public static void BrinstarPipeBug_Func_1()  // 0xB3898B
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        ushort pbg_var_E = PipeBug->pbg_var_E;
        if (pbg_var_E != PipeBug->pbg_var_01)
        {
            PipeBug->pbg_var_01 = pbg_var_E;
            PipeBug->@base.current_instruction = PipeBug->pbg_parameter_1 != 0 ? g_off_B38833[pbg_var_E] : g_off_B3882B[pbg_var_E];
            PipeBug->@base.instruction_timer = 1;
            PipeBug->@base.timer = 0;
        }
    }

    public static void NorfairPipeBug_Init()  // 0xB38B61
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        PipeBug->pbg_var_D = PipeBug->@base.x_pos;
        PipeBug->pbg_var_E = PipeBug->@base.y_pos;
        PipeBug->@base.properties |= kEnemyProps_Invisible;
        PipeBug->pbg_var_B = (ushort)(8 * (byte)(PipeBug->pbg_parameter_2 >> 8));
        PipeBug->pbg_var_C = 0;
        PipeBug->@base.instruction_timer = 1;
        PipeBug->@base.timer = 0;
        PipeBug->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
        PipeBug->pbg_var_A = Low(Fn.NorfairPipeBug_Func_1);
    }

    public static void CallBugInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.NorfairPipeBug_Func_1: NorfairPipeBug_Func_1(); return;
            case Fn.NorfairPipeBug_Func_2: NorfairPipeBug_Func_2(); return;
            case Fn.NorfairPipeBug_Func_4: NorfairPipeBug_Func_4(); return;
            case Fn.NorfairPipeBug_Func_5: NorfairPipeBug_Func_5(k); return;
            case Fn.NorfairPipeBug_Func_6: NorfairPipeBug_Func_6(); return;
            case Fn.NorfairPipeBug_Func_7: NorfairPipeBug_Func_7(); return;
            case Fn.NorfairPipeBug_Func_8: NorfairPipeBug_Func_8(); return;
            case Fn.NorfairPipeBug_Func_9: NorfairPipeBug_Func_9(); return;
            case Fn.NorfairPipeBug_Func_10: NorfairPipeBug_Func_10(); return;
            case Fn.NorfairPipeBug_Func_11: NorfairPipeBug_Func_11(); return;
            case Fn.NorfairPipeBug_Func_12: NorfairPipeBug_Func_12(); return;
            case Fn.BrinstarYellowPipeBug_Func_1: BrinstarYellowPipeBug_Func_1(); return;
            case Fn.BrinstarYellowPipeBug_Func_2: BrinstarYellowPipeBug_Func_2(cur_enemy_index); return;
            case Fn.BrinstarYellowPipeBug_Func_3: BrinstarYellowPipeBug_Func_3(); return;
            case Fn.BrinstarYellowPipeBug_Func_5: BrinstarYellowPipeBug_Func_5(); return;
            case Fn.BrinstarYellowPipeBug_Func_7: BrinstarYellowPipeBug_Func_7(); return;
            case Fn.BrinstarYellowPipeBug_Func_8: BrinstarYellowPipeBug_Func_8(); return;
            default: Unreachable(); break;
        }
    }

    public static void NorfairPipeBug_Main()  // 0xB38B9E
    {
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        CallBugInstr((uint)(PipeBug->pbg_var_A | 0xB30000), cur_enemy_index);
        NorfairPipeBug_8BA8();
    }

    public static void NorfairPipeBug_8BA8()  // 0xB38BA8
    {
        if (CheckIfEnemyIsOnScreen() != 0)
        {
            Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
            PipeBug->@base.properties |= kEnemyProps_Invisible;
            PipeBug->pbg_var_A = Low(Fn.NorfairPipeBug_Func_1);
            PipeBug->@base.x_pos = PipeBug->pbg_var_D;
            PipeBug->@base.y_pos = PipeBug->pbg_var_E;
        }
    }

    public static void NorfairPipeBug_Func_1()  // 0xB38BCD
    {
        if ((byte)Get_PipeBug(cur_enemy_index)->pbg_parameter_2 != 0 && Get_PipeBug(cur_enemy_index + 64)->pbg_var_A == Low(Fn.NorfairPipeBug_Func_1) && Get_PipeBug(cur_enemy_index + 128)->pbg_var_A == Low(Fn.NorfairPipeBug_Func_1) && Get_PipeBug(cur_enemy_index + 192)->pbg_var_A == Low(Fn.NorfairPipeBug_Func_1) && Get_PipeBug(cur_enemy_index + 256)->pbg_var_A == Low(Fn.NorfairPipeBug_Func_1))
            Get_PipeBug(cur_enemy_index)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_2);
    }

    public static void NorfairPipeBug_Func_2()  // 0xB38BFF
    {
        int k = cur_enemy_index;
        Enemy_PipeBug* PipeBug = Get_PipeBug(cur_enemy_index);
        if (IsSamusWithinEnemy_X(cur_enemy_index, (byte)PipeBug->pbg_parameter_2) != 0 && (short)(PipeBug->@base.y_pos - samus_y_pos) >= 0)
        {
            ++PipeBug->pbg_var_C;
            PipeBug->@base.instruction_timer = 1;
            PipeBug->@base.timer = 0;
            if ((GetSamusEnemyDelta_X((ushort)k) & 0x8000) == 0)
            {
                Get_PipeBug(k)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
                Get_PipeBug(k + 64)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
                Get_PipeBug(k + 128)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
                Get_PipeBug(k + 192)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
                Get_PipeBug(k + 256)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
            }
            else
            {
                PipeBug->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
                Get_PipeBug(k + 64)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
                Get_PipeBug(k + 128)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
                Get_PipeBug(k + 192)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
                Get_PipeBug(k + 256)->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
            }
            NorfairPipeBug_Func_3((ushort)k);
        }
    }

    public static void NorfairPipeBug_Func_3(ushort k)  // 0xB38C52
    {
        Get_PipeBug(k)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_4);
        Get_PipeBug(k + 64)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_4);
        Get_PipeBug(k + 128)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_4);
        Get_PipeBug(k + 192)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_4);
        Get_PipeBug(k + 256)->pbg_var_A = Low(Fn.NorfairPipeBug_Func_4);
        Get_PipeBug(k)->pbg_var_02 = Code(0xB38C64, 104);
        Get_PipeBug(k + 64)->pbg_var_02 = Code(0xB38C6B, 96);
        Get_PipeBug(k + 128)->pbg_var_02 = Code(0xB38C72, 88);
        Get_PipeBug(k + 192)->pbg_var_02 = Code(0xB38C79, 112);
        Get_PipeBug(k + 256)->pbg_var_02 = Code(0xB38C80, 120);
        Get_PipeBug(k)->pbg_var_F = Low(Fn.NorfairPipeBug_Func_5);
        Get_PipeBug(k + 64)->pbg_var_F = Low(Fn.NorfairPipeBug_Func_6);
        Get_PipeBug(k + 128)->pbg_var_F = Low(Fn.NorfairPipeBug_Func_7);
        Get_PipeBug(k + 192)->pbg_var_F = Low(Fn.NorfairPipeBug_Func_8);
        Get_PipeBug(k + 256)->pbg_var_F = Low(Fn.NorfairPipeBug_Func_9);
    }

    public static void NorfairPipeBug_Func_4()  // 0xB38CA6
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        E->@base.properties &= 0xfeff;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[66] << 16 | kCommonEnemySpeeds_Linear[67]);
        if ((short)(E->@base.y_pos - samus_y_pos) < 0)
        {
            E->pbg_var_A = E->pbg_var_F;
            E->pbg_var_01 = E->@base.y_pos;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
                E->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B21;
            else
                E->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8AE1;
        }
    }

    public static void NorfairPipeBug_Func_5(ushort k)  // 0xB38CFF
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        ++E->pbg_var_C;
        E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_12);
    }

    public static void NorfairPipeBug_Func_6()  // 0xB38D0C
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        ++E->pbg_var_C;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[66] << 16 | kCommonEnemySpeeds_Linear[67]);
        if ((short)(E->@base.y_pos + 16 - E->pbg_var_01) < 0)
        {
            E->@base.y_pos = (ushort)(E->pbg_var_01 - 16);
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_12);
        }
    }

    public static void NorfairPipeBug_Func_7()  // 0xB38D4E
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        ++E->pbg_var_C;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[66] << 16 | kCommonEnemySpeeds_Linear[67]);
        if ((short)(E->@base.y_pos + 32 - E->pbg_var_01) < 0)
        {
            E->@base.y_pos = (ushort)(E->pbg_var_01 - 32);
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_12);
        }
    }

    public static void NorfairPipeBug_Func_8()  // 0xB38D90
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        ++E->pbg_var_C;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[64] << 16 | kCommonEnemySpeeds_Linear[65]);
        if ((short)(E->@base.y_pos - 16 - E->pbg_var_01) >= 0)
        {
            E->@base.y_pos = (ushort)(E->pbg_var_01 + 16);
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_12);
        }
    }

    public static void NorfairPipeBug_Func_9()  // 0xB38DD2
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        ++E->pbg_var_C;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[64] << 16 | kCommonEnemySpeeds_Linear[65]);
        if ((short)(E->@base.y_pos - 32 - E->pbg_var_01) >= 0)
        {
            E->@base.y_pos = (ushort)(E->pbg_var_01 + 32);
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_12);
        }
    }

    public static void NorfairPipeBug_Func_10()  // 0xB38E14
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        int v2 = E->pbg_var_B >> 1;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)kCommonEnemySpeeds_Linear[v2 + 2] << 16 | kCommonEnemySpeeds_Linear[v2 + 3]);
    }

    public static void NorfairPipeBug_Func_11()  // 0xB38E35
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        int v2 = E->pbg_var_B >> 1;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)kCommonEnemySpeeds_Linear[v2] << 16 | kCommonEnemySpeeds_Linear[v2 + 1]);
    }

    public static void NorfairPipeBug_Func_12()  // 0xB38E5A
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        if ((short)(++E->pbg_var_C - E->pbg_var_02) >= 0)
        {
            E->pbg_var_C = 0;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_10);
            E->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B05;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            {
                E->pbg_var_A = Low(Fn.NorfairPipeBug_Func_11);
                E->@base.current_instruction = addr_kNorfairPipeBug_Ilist_8B45;
            }
        }
    }

    public static void BrinstarYellowPipeBug_Init()  // 0xB38F4C
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        E->pbg_var_07 = E->@base.x_pos;
        E->pbg_var_08 = E->@base.y_pos;
        E->@base.x_subpos = 0;
        E->@base.y_subpos = 0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8EFC;
        if (E->pbg_parameter_1 == 0)
            E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F24;
        int v1 = 8 * E->pbg_parameter_2 >> 1;
        E->pbg_var_01 = kCommonEnemySpeeds_Linear[v1];
        E->pbg_var_00 = kCommonEnemySpeeds_Linear[v1 + 1];
        E->pbg_var_03 = kCommonEnemySpeeds_Linear[v1 + 2];
        E->pbg_var_02 = kCommonEnemySpeeds_Linear[v1 + 3];
        E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_1);
        E->pbg_var_06 = 0;
    }

    public static void BrinstarYellowPipeBug_Main()  // 0xB38FAE
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        CallBugInstr((uint)(E->pbg_var_A | 0xB30000), cur_enemy_index);
    }

    public static void BrinstarYellowPipeBug_Func_1()  // 0xB38FB5
    {
        short v2 = 0;
        short SamusEnemyDelta_X = 0;
        Enemy_PipeBug* E = null;
        E = Get_PipeBug(cur_enemy_index);
        if (E->pbg_parameter_1 == 0)
            goto else_2;
        SamusEnemyDelta_X = (short)GetSamusEnemyDelta_X(cur_enemy_index);
        if (SamusEnemyDelta_X < 0 && !Sign16(SamusEnemyDelta_X + 192))
            goto LABEL_7;
        goto end_2;
        else_2:
        ;
        v2 = (short)GetSamusEnemyDelta_X(cur_enemy_index);
        if (!(v2 >= 0 && Sign16(v2 - 192)))
            goto end_1;
        LABEL_7:
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x30) != 0)
        {
            E->@base.properties &= 0xfeff;
            E->pbg_var_20 = 24;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_2);
        }
        end_1:
        ;
        end_2:
        ;
    }

    public static void BrinstarYellowPipeBug_Func_2(ushort k)  // 0xB38FF5
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        ushort v2 = (ushort)(E->pbg_var_20 - 1);
        E->pbg_var_20 = v2;
        if (v2 == 0)
        {
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8EFC;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_3);
            if (E->pbg_parameter_1 == 0)
            {
                E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F24;
                E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_5);
            }
        }
    }

    public static void BrinstarYellowPipeBug_Func_3()  // 0xB39028
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        BrinstarYellowPipeBug_Func_4(cur_enemy_index);
        if (CheckIfEnemyIsOnScreen() != 0)
        {
            E->@base.x_pos = E->pbg_var_07;
            E->@base.y_pos = E->pbg_var_08;
            E->@base.x_subpos = 0;
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_1);
            E->pbg_var_06 = 0;
            E->@base.properties |= kEnemyProps_Invisible;
        }
        else if (E->pbg_var_06 == 0)
            if (Sign16(E->@base.x_pos - samus_x_pos - 48))
            {
                E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_7);
                E->pbg_var_C = 0;
                E->pbg_var_D = 0;
                E->pbg_var_E = 40;
                E->pbg_var_F = 1;
                E->pbg_var_04 = E->@base.x_pos;
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
                E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F10;
            }
    }

    public static void BrinstarYellowPipeBug_Func_4(ushort k)  // 0xB390A1
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->pbg_var_03 << 16 | E->pbg_var_02);
    }

    public static void BrinstarYellowPipeBug_Func_5()  // 0xB390BD
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        BrinstarYellowPipeBug_Func_6(cur_enemy_index);
        if (CheckIfEnemyIsOnScreen() != 0)
        {
            E->@base.x_pos = E->pbg_var_07;
            E->@base.y_pos = E->pbg_var_08;
            E->@base.x_subpos = 0;
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_1);
            E->pbg_var_06 = 0;
            E->@base.properties |= kEnemyProps_Invisible;
        }
        else if (E->pbg_var_06 == 0)
            if (Sign16(samus_x_pos - E->@base.x_pos - 48))
            {
                E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_8);
                E->pbg_var_C = 0;
                E->pbg_var_D = 0;
                E->pbg_var_E = 40;
                E->pbg_var_F = 1;
                E->pbg_var_04 = E->@base.x_pos;
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
                E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F38;
            }
    }

    public static void BrinstarYellowPipeBug_Func_6(ushort k)  // 0xB3913A
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->pbg_var_01 << 16 | E->pbg_var_00);
    }

    public static void BrinstarYellowPipeBug_Func_7()  // 0xB3915A
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        if (CheckIfEnemyIsOnScreen() != 0)
        {
            E->@base.x_pos = E->pbg_var_07;
            E->@base.y_pos = E->pbg_var_08;
            E->@base.x_subpos = 0;
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_1);
            E->pbg_var_06 = 0;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8EFC;
            E->@base.properties |= kEnemyProps_Invisible;
        }
        else
        {
            BrinstarYellowPipeBug_Func_4(cur_enemy_index);
            if (E->pbg_var_F != 0)
                BrinstarYellowPipeBug_Func_10(cur_enemy_index);
            else
            {
                BrinstarYellowPipeBug_Func_9(cur_enemy_index);
                if ((short)(E->@base.y_pos - E->pbg_var_08) < 0)
                {
                    E->pbg_var_06 = 1;
                    E->pbg_var_F = 1;
                    E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_3);
                    E->@base.instruction_timer = 1;
                    E->@base.timer = 0;
                    E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8EFC;
                }
            }
        }
    }

    public static void BrinstarYellowPipeBug_Func_8()  // 0xB391D8
    {
        Enemy_PipeBug* E = Get_PipeBug(cur_enemy_index);
        if (CheckIfEnemyIsOnScreen() != 0)
        {
            E->@base.x_pos = E->pbg_var_07;
            E->@base.y_pos = E->pbg_var_08;
            E->@base.x_subpos = 0;
            E->@base.y_subpos = 0;
            E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_1);
            E->pbg_var_06 = 0;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F24;
            E->@base.properties |= kEnemyProps_Invisible;
        }
        else
        {
            BrinstarYellowPipeBug_Func_6(cur_enemy_index);
            if (E->pbg_var_F != 0)
                BrinstarYellowPipeBug_Func_10(cur_enemy_index);
            else
            {
                BrinstarYellowPipeBug_Func_9(cur_enemy_index);
                if ((short)(E->pbg_var_08 - E->@base.y_pos) >= 0)
                {
                    E->pbg_var_06 = 1;
                    E->pbg_var_F = 1;
                    E->@base.instruction_timer = 1;
                    E->@base.timer = 0;
                    E->@base.current_instruction = addr_kBrinstarYellowPipeBug_Ilist_8F24;
                    E->pbg_var_A = Low(Fn.BrinstarYellowPipeBug_Func_5);
                }
            }
        }
    }

    public static void BrinstarYellowPipeBug_Func_9(ushort k)  // 0xB39256
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        ++E->pbg_var_E;
        int v3 = 8 * E->pbg_var_E >> 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Quadratic[v3 + 3] << 16 | kCommonEnemySpeeds_Quadratic[v3 + 2]);
    }

    public static void BrinstarYellowPipeBug_Func_10(ushort k)  // 0xB3927A
    {
        Enemy_PipeBug* E = Get_PipeBug(k);
        if ((--E->pbg_var_E & 0x8000) != 0)
        {
            E->pbg_var_E = 0;
            E->pbg_var_F = 0;
        }
        else
        {
            int v4 = 8 * E->pbg_var_E >> 1;
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Quadratic[v4 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v4]);
        }
    }

    public static ushort* Botwoon_Instr_1(ushort k, ushort* jp)  // 0xB394C7
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 8;
        E->@base.y_height = 16;
        return jp;
    }

    public static ushort* Botwoon_Instr_2(ushort k, ushort* jp)  // 0xB394D7
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 12;
        E->@base.y_height = 12;
        return jp;
    }

    public static ushort* Botwoon_Instr_3(ushort k, ushort* jp)  // 0xB394E7
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 16;
        E->@base.y_height = 8;
        return jp;
    }

    public static ushort* Botwoon_Instr_4(ushort k, ushort* jp)  // 0xB394F7
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 12;
        E->@base.y_height = 12;
        return jp;
    }

    public static ushort* Botwoon_Instr_5(ushort k, ushort* jp)  // 0xB39507
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 8;
        E->@base.y_height = 16;
        return jp;
    }

    public static ushort* Botwoon_Instr_6(ushort k, ushort* jp)  // 0xB39517
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 8;
        E->@base.y_height = 16;
        return jp;
    }

    public static ushort* Botwoon_Instr_7(ushort k, ushort* jp)  // 0xB39527
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 12;
        E->@base.y_height = 12;
        return jp;
    }

    public static ushort* Botwoon_Instr_8(ushort k, ushort* jp)  // 0xB39537
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 16;
        E->@base.y_height = 8;
        return jp;
    }

    public static ushort* Botwoon_Instr_9(ushort k, ushort* jp)  // 0xB39547
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 12;
        E->@base.y_height = 12;
        return jp;
    }

    public static ushort* Botwoon_Instr_10(ushort k, ushort* jp)  // 0xB39557
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.x_width = 8;
        E->@base.y_height = 16;
        return jp;
    }

    public static ushort* Botwoon_Instr_SetSpitting(ushort k, ushort* jp)  // 0xB39567
    {
        Get_Botwoon(cur_enemy_index)->botwoon_var_5A = 1;
        return jp;
    }

    public static ushort* Botwoon_Instr_QueueSpitSfx(ushort k, ushort* jp)  // 0xB39572
    {
        QueueSfx2_Max6(0x7C);
        return jp;
    }

    public static void Botwoon_QueueExplosionSfx()  // 0xB3957B
    {
        QueueSfx2_Max6(0x24);
    }

    public static void Botwoon_Init()  // 0xB39583
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if ((boss_bits_for_area[4] & 2) != 0)
        {
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x04, field_2 = 0xb797 });
            *(ushort*)scrolls = 257;
            E->@base.current_instruction = addr_kBotwoon_Ilist_9389;
            E->@base.properties |= kEnemyProps_Deleted;
        }
        else
        {
            ushort v3 = 24;
            E->botwoon_var_A = 24;
            bool v5;
            do
            {
                SpawnEprojWithGfx(v3, cur_enemy_index, addr_kEproj_BotwoonsBody);
                v5 = (short)(--E->botwoon_var_A - 1) < 0;
                --E->botwoon_var_A;
            }
            while (!v5);
            E->@base.current_instruction = addr_kBotwoon_Ilist_9389;
            E->botwoon_var_3B = addr_kBotwoon_Ilist_9389;
            E->botwoon_var_D = Low(Fn.Botwoon_Func_6);
            E->botwoon_var_E = Low(Fn.Botwoon_Func_19);
            E->botwoon_var_F = Low(Fn.Botwoon_Func_26);
            E->botwoon_var_20 = Code(0xB395E7, 256);
            E->botwoon_var_38 = g_word_B394BB[0];
            E->botwoon_var_C = g_word_B394BB[1];
            E->botwoon_var_33 = 1;
            E->botwoon_var_34 = 1;
            E->botwoon_var_59 = 1;
            E->botwoon_var_36 = 0xffff;
            E->botwoon_var_37 = 0;
            E->@base.properties |= kEnemyProps_Tangible;
            ushort health = E->@base.health;
            E->botwoon_var_5B = health;
            health >>= 1;
            E->botwoon_var_5C = health;
            E->botwoon_var_5D = (ushort)(health >> 1);
            ushort x_pos = E->@base.x_pos;
            E->botwoon_var_50 = x_pos;
            E->botwoon_var_52 = x_pos;
            E->botwoon_var_54 = x_pos;
            E->botwoon_var_56 = x_pos;
            ushort y_pos = E->@base.y_pos;
            E->botwoon_var_51 = y_pos;
            E->botwoon_var_53 = y_pos;
            E->botwoon_var_55 = y_pos;
            E->botwoon_var_57 = y_pos;
            E->botwoon_var_4E = (ushort)((E->@base.palette_index >> 4) + 256);
        }
    }

    public static void CallBotwoonFuncVarD(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Botwoon_Func_6: Botwoon_Func_6(); return;
            case Fn.Botwoon_Func_7: Botwoon_Func_7(); return;
            case Fn.Botwoon_Func_12: Botwoon_Func_12(); return;
            case Fn.Botwoon_Func_13: Botwoon_Func_13(); return;
            case Fn.Botwoon_Func_14: Botwoon_Func_14(); return;
            case Fn.Botwoon_Func_15: Botwoon_Func_15(); return;
            case Fn.Botwoon_Func_16: Botwoon_Func_16(); return;
            case Fn.Botwoon_Func_18: Botwoon_Func_18(k); return;
            default: Unreachable(); break;
        }
    }

    public static void CallBotwoonFuncVarE(uint ea)
    {
        switch (ea)
        {
            case Fn.Botwoon_Func_19: Botwoon_Func_19(); return;
            case Fn.Botwoon_Func_32: Botwoon_Func_32(); return;
            case Fn.Botwoon_Func_33: Botwoon_Func_33(); return;
            default: Unreachable(); break;
        }
    }

    public static void Botwoon_Main()  // 0xB39668
    {
        Botwoon_Func_3();
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        CallBotwoonFuncVarD((uint)(E->botwoon_var_D | 0xB30000), cur_enemy_index);
        Botwoon_HealthBasedPalHandling();
    }

    public static void Botwoon_Func_3()  // 0xB396C6
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_2F != 0)
            if (E->botwoon_var_3E != 0)
            {
                E->botwoon_var_30 = 1;
                E->botwoon_var_D = Low(Fn.Botwoon_Func_14);
                E->botwoon_var_22 = 240;
                E->botwoon_var_2F = 0;
                E->botwoon_var_3E = 0;
            }
    }

    public static void Botwoon_Func_4()  // 0xB396F5
    {
        Enemy_Botwoon* E = Get_Botwoon(0);
        E->@base.properties |= kEnemyProps_Tangible;
    }

    public static void Botwoon_HealthBasedPalHandling()  // 0xB3982B
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_4F != 16 && (short)(E->@base.health - kBotwoonHealthThresForPalChange[E->botwoon_var_4F >> 1]) < 0)
        {
            ushort r18 = (ushort)(16 * E->botwoon_var_4F);
            ushort r20 = E->botwoon_var_4E;
            do
            {
                palette_buffer[r20 >> 1] = kBotwoonHealthBasedPalette[r18++ >> 1];
                r18++;
                r20 += 2;
            }
            while (r20 != 512);
            E->botwoon_var_4F += 2;
        }
    }

    public static void Botwoon_Func_6()  // 0xB39878
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        ushort v1 = (ushort)(E->botwoon_var_20 - 1);
        E->botwoon_var_20 = v1;
        if (v1 == 0)
            E->botwoon_var_D = Low(Fn.Botwoon_Func_7);
    }

    public static void Botwoon_Func_7()  // 0xB3989D
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_3C != 0)
        {
            E->botwoon_var_3C = 0;
            byte r18 = 0;
            if (E->botwoon_var_33 == 0 && E->botwoon_var_59 == 0 && E->botwoon_var_3F == 0)
                r18 = (byte)(NextRandom() & 0xE);
            E->botwoon_var_59 = 0;
            if (r18 == 0 || r18 == 2 || r18 == 4)
                Botwoon_Func_8();
            else
            {
                if (r18 != 6 && r18 != 8 && r18 != 10 && r18 != 12 && r18 != 14)
                    Unreachable();
                Botwoon_Func_9();
            }
        }
        else
        {
            CallBotwoonFuncVarE((uint)(E->botwoon_var_E | 0xB30000));
            Botwoon_Func_22();
            Botwoon_Func_23();
            CallEnemyPreInstr((uint)(E->botwoon_var_F | 0xB30000));
            Botwoon_Func_25();
            Botwoon_Func_24();
            Botwoon_Func_31(cur_enemy_index);
        }
    }

    public static void Botwoon_Func_8()  // 0xB398EC
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_D = Low(Fn.Botwoon_Func_12);
        E->botwoon_var_E = Low(Fn.Botwoon_Func_32);
        E->botwoon_var_21 = 0;
        E->botwoon_var_F = Low(Fn.Botwoon_Func_26);
        E->botwoon_var_4B = 0;
        Botwoon_Func_10(cur_enemy_index);
    }

    public static void Botwoon_Func_9()  // 0xB39913
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_D = Low(Fn.Botwoon_Func_13);
        E->botwoon_var_F = Low(Fn.Botwoon_Func_27);
        E->botwoon_var_21 = 48;
        E->@base.properties &= 0xfbff;
    }

    public static void Botwoon_Func_10(ushort k)  // 0xB39933
    {
        Botwoon_Func_11(k);
        Enemy_Botwoon* E = Get_Botwoon(k);
        ushort r18 = (ushort)(E->botwoon_var_33 != 0 ? 128 : 0);
        E->botwoon_var_40 = (ushort)((NextRandom() & 0x18) + r18 + 4 * E->botwoon_var_37);
    }

    public static void Botwoon_Func_11(ushort k)  // 0xB3995D
    {
        short health;
        Enemy_Botwoon* E = Get_Botwoon(k);
        if (E->botwoon_var_33 == 0)
        {
            E->botwoon_var_3F = 0;
            health = (short)E->@base.health;
            if (health > 0 && (short)(health - E->botwoon_var_5C) < 0)
            {
                if ((short)(health - E->botwoon_var_5D) < 0)
                    E->botwoon_var_3F = 2;
                else
                    E->botwoon_var_3F = 1;
                int v3 = (ushort)(4 * E->botwoon_var_3F) >> 1;
                E->botwoon_var_38 = g_word_B394BB[v3];
                E->botwoon_var_C = g_word_B394BB[v3 + 1];
            }
        }
    }

    public static void Botwoon_Func_12()  // 0xB399A4
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_3C != 0)
        {
            E->botwoon_var_3C = 0;
            E->botwoon_var_D = Low(Fn.Botwoon_Func_7);
            E->botwoon_var_E = Low(Fn.Botwoon_Func_19);
            if (E->botwoon_var_33 != 0)
                E->botwoon_var_35 = 0;
        }
        else
        {
            CallBotwoonFuncVarE((uint)(E->botwoon_var_E | 0xB30000));
            Botwoon_Func_22();
            Botwoon_Func_23();
            CallEnemyPreInstr((uint)(E->botwoon_var_F | 0xB30000));
            Botwoon_Func_25();
            Botwoon_Func_24();
        }
    }

    public static void Botwoon_Func_13()  // 0xB399E4
    {
        ushort v3;
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_21 != 0)
        {
            E->botwoon_var_2E = 0;
            CallEnemyPreInstr((uint)(E->botwoon_var_F | 0xB30000));
        }
        else
        {
            E->botwoon_var_3C = 0;
            E->botwoon_var_D = Low(Fn.Botwoon_Func_12);
            E->botwoon_var_E = Low(Fn.Botwoon_Func_32);
            E->botwoon_var_F = Low(Fn.Botwoon_Func_26);
            if (E->botwoon_var_2F != 0 || After(v3 = (ushort)(NextRandom() & 1), After(E->botwoon_var_33 = v3, (E->botwoon_var_34 = v3) == 0)))
                E->botwoon_var_4B = 0;
            else
            {
                E->botwoon_var_35 = 0;
                E->botwoon_var_36 = 0xffff;
            }
            Botwoon_Func_10(cur_enemy_index);
        }
    }

    public static void Botwoon_Func_14()  // 0xB39A46
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        ushort v1 = (ushort)(E->botwoon_var_22 + 1);
        E->botwoon_var_22 = v1;
        if (!Sign16(v1 - 256))
            E->botwoon_var_D = Low(Fn.Botwoon_Func_15);
    }

    public static void Botwoon_Func_15()  // 0xB39A5E
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        int v2 = 8 * (byte)(E->botwoon_var_28 >> 8) >> 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Quadratic[v2 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v2]);
        if (Sign16(E->@base.y_pos - 200))
            E->botwoon_var_28 += 192;
        else
        {
            E->@base.y_pos = 200;
            E->botwoon_var_D = Low(Fn.Botwoon_Func_16);
            *eproj_spawn_pt = new Point16U { x = E->@base.x_pos, y = E->@base.y_pos };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x1D);
            Botwoon_QueueExplosionSfx();
            E->@base.properties |= 0x500;
        }
    }

    public static void Botwoon_Func_16()  // 0xB39ACA
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_5F != 0)
        {
            E->botwoon_var_D = Low(Fn.Botwoon_Func_18);
            Botwoon_Func_17(cur_enemy_index);
        }
    }

    public static void Botwoon_Func_17(ushort k)  // 0xB39ADD
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x04, field_2 = 0xb79b });
        Enemy_ItemDrop_Botwoon(k);
        Enemy_Botwoon* E = Get_Botwoon(k);
        E->botwoon_var_23 = 0;
        E->botwoon_var_24 = 0;
        E->botwoon_var_25 = 0;
    }

    public static void Botwoon_Func_18(ushort k)  // 0xB39AF9
    {
        Enemy_Botwoon* E = Get_Botwoon(k);
        if (Sign16(E->botwoon_var_23 - 192))
        {
            if (!Sign16(E->botwoon_var_23 - 64))
            {
                short v2 = (short)(E->botwoon_var_24 - 1);
                E->botwoon_var_24 = (ushort)v2;
                if (v2 < 0)
                {
                    E->botwoon_var_24 = 12;
                    ushort x = (ushort)((NextRandom() & 0x1F) + 232);
                    ushort y = (ushort)(E->botwoon_var_23 + (NextRandom() & 0x1F) - 8);
                    CreateSpriteAtPos(x, y, 29, 2560);
                    Botwoon_QueueExplosionSfx();
                }
                short v3 = (short)(E->botwoon_var_25 - 1);
                E->botwoon_var_25 = (ushort)v3;
                if (v3 < 0)
                {
                    E->botwoon_var_25 = 4;
                    int n = 2;
                    do
                    {
                        ushort x = (ushort)((NextRandom() & 0x3F) + 224);
                        ushort y = (ushort)(Get_Botwoon(k)->botwoon_var_23 + ((NextRandom() & 0x1F) - 8));
                        CreateSpriteAtPos(x, y, 9, 2560);
                    }
                    while (--n != 0);
                }
            }
            ++E->botwoon_var_23;
        }
        else
        {
            E->@base.properties |= kEnemyProps_Deleted;
            SetBossBitForCurArea(2);
            QueueMusic_Delayed8(3);
        }
    }

    public static void Botwoon_Func_19()  // 0xB39BB7
    {
        Point16U pt = Botwoon_Func_20(cur_enemy_index);
        ushort v1 = CalculateAngleFromXY(pt.x, pt.y);
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_39 = v1;
        E->botwoon_var_3A = (byte)(64 - v1);
        if (E->botwoon_var_33 == E->botwoon_var_34)
            Botwoon_Func_21();
        else
        {
            E->botwoon_var_34 = E->botwoon_var_33;
            E->botwoon_var_3C = 1;
        }
    }

    public static Point16U Botwoon_Func_20(ushort k)  // 0xB39BF8
    {
        Enemy_Botwoon* E = Get_Botwoon(k);
        int v2 = E->botwoon_var_37 >> 1;
        ushort v3 = (ushort)(g_word_B3949B[v2] + 4 - E->@base.x_pos);
        ushort r18 = v3;
        if (Sign16(v3 - 256))
        {
            if (Sign16(v3 + 256))
                r18 = 0xff01;
        }
        else
            r18 = 255;
        ushort v4 = (ushort)(g_word_B3949B[v2 + 2] + 4 - E->@base.y_pos);
        ushort r20 = v4;
        if (Sign16(v4 - 256))
        {
            if (Sign16(v4 + 256))
                r20 = 0xff01;
        }
        else
            r20 = 255;
        return new Point16U { x = r18, y = r20 };
    }

    public static void Botwoon_Func_21()  // 0xB39C48
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        Point32 pt = ConvertAngleToXy(E->botwoon_var_3A, E->botwoon_var_38);
        EnemyFunc_B691(E->botwoon_var_3A, pt);
    }

    public static void Botwoon_Func_22()  // 0xB39C7B
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        ushort botwoon_var_B = E->botwoon_var_B;
        *(ushort*)((byte*)Ptr(ref kraid_unk9000) + botwoon_var_B) = E->@base.x_pos;
        *(ushort*)((byte*)Ptr(ref g_word_7E9002) + botwoon_var_B) = E->@base.y_pos;
    }

    public static void Botwoon_Func_23()  // 0xB39C90
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        ushort r18 = (ushort)(E->botwoon_var_B - E->botwoon_var_C & 0x3FF);
        int n = 24;
        do
        {
            Enemy_Botwoon* ET = Get_Botwoon(n);
            ushort botwoo_var_00 = ET->botwoon_var_00;
            if (E->botwoon_var_36 == r18)
            {
                ushort v2 = (ushort)n;
                bool v4 = ET->botwoon_var_10 == 1;
                ET->botwoon_var_10 ^= 1;
                if (v4)
                {
                    eproj_properties[botwoo_var_00 >> 1] &= 0xdfff;
                    eproj_flags[botwoo_var_00 >> 1] = 1;
                }
                else
                {
                    eproj_properties[botwoo_var_00 >> 1] |= 0x2000;
                    eproj_flags[botwoo_var_00 >> 1] = 2;
                }
                if (v2 == 0)
                {
                    E->botwoon_var_35 = 0;
                    E->botwoon_var_3E = 0;
                    E->botwoon_var_36 = 0xffff;
                    if (E->botwoon_var_33 == 0)
                        E->botwoon_var_3E = 1;
                }
            }
            int v7 = botwoo_var_00 >> 1;
            eproj_x_pos[v7] = *(ushort*)((byte*)Ptr(ref kraid_unk9000) + r18);
            eproj_y_pos[v7] = *(ushort*)((byte*)Ptr(ref g_word_7E9002) + r18);
            r18 = (ushort)(r18 - E->botwoon_var_C & 0x3FF);
            n -= 2;
        }
        while ((n & 0x8000) == 0);
    }

    public static void Botwoon_Func_24()  // 0xB39D3C
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_B = (ushort)(E->botwoon_var_B + 4 & 0x3FF);
    }

    public static void Botwoon_Func_25()  // 0xB39D4D
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        int n = 24;
        do
        {
            ushort r24 = 0;
            Enemy_Botwoon* ERR = Get_Botwoon(n);
            ushort botwoo_var_00 = ERR->botwoon_var_00;
            if (ERR->botwoon_var_10 != 0)
                r24 = 256;
            ushort x;
            ushort y;
            if (n == 24)
            {
                int v4 = botwoo_var_00 >> 1;
                x = (ushort)(E->@base.x_pos - eproj_x_pos[v4]);
                y = (ushort)(E->@base.y_pos - eproj_y_pos[v4]);
            }
            else
            {
                if (n == 0)
                    r24 += 512;
                int v2 = botwoo_var_00 >> 1;
                x = (ushort)(eproj_x_pos[v2 + 1] - eproj_x_pos[v2]);
                y = (ushort)(eproj_y_pos[v2 + 1] - eproj_y_pos[v2]);
            }
            eproj_E[botwoo_var_00 >> 1] = (ushort)(2 * ((ushort)(r24 + CalculateAngleFromXY(x, y)) >> 5));
            n -= 2;
        }
        while (n >= 0);
    }

    public static void Botwoon_Func_26(ushort k)  // 0xB39DC0
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        ushort x = (ushort)(E->@base.x_pos - E->botwoon_var_56);
        ushort y = (ushort)(E->@base.y_pos - E->botwoon_var_57);
        ushort r22 = CalculateAngleFromXY(x, y);
        if (x != 0 || y != 0)
        {
            ushort v1;
            if (E->botwoon_var_33 != 0)
            {
                E->@base.layer = 7;
                E->@base.properties |= kEnemyProps_Tangible;
                v1 = addr_kBotwoon_Ilist_9389;
            }
            else
            {
                E->@base.layer = 2;
                E->@base.properties &= 0xfbff;
                E->botwoon_var_45 = (byte)(E->botwoon_var_45 + (sbyte)(r22 - E->botwoon_var_45) * 3 / 4);
                v1 = g_off_B3946B[E->botwoon_var_45 >> 5];
            }
            if (v1 != E->botwoon_var_3B)
            {
                E->@base.current_instruction = v1;
                E->botwoon_var_3B = v1;
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
            }
        }
        E->botwoon_var_56 = E->botwoon_var_54;
        E->botwoon_var_57 = E->botwoon_var_55;
        E->botwoon_var_54 = E->botwoon_var_52;
        E->botwoon_var_55 = E->botwoon_var_53;
        E->botwoon_var_52 = E->botwoon_var_50;
        E->botwoon_var_53 = E->botwoon_var_51;
        E->botwoon_var_50 = E->@base.x_pos;
        E->botwoon_var_51 = E->@base.y_pos;
    }

    public static void Botwoon_Func_27(ushort k)  // 0xB39E7D
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->@base.layer = 2;
        ushort v2 = CalculateAngleOfSamusFromEnemy(cur_enemy_index);
        E->botwoon_var_3D = v2;
        ushort v3 = g_off_B3948B[(byte)(v2 + 16) >> 5];
        E->@base.current_instruction = v3;
        E->botwoon_var_3B = v3;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->botwoon_var_3D = (byte)(64 - E->botwoon_var_3D);
        E->botwoon_var_F = Low(Fn.Botwoon_Func_28);
        if (E->botwoon_var_D != 0x99E4)
            E->botwoon_var_F = Low(Fn.Botwoon_Func_29);
        CallEnemyPreInstr((uint)(E->botwoon_var_F | 0xB30000));
    }

    public static void Botwoon_Func_28(ushort k)  // 0xB39EE0
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->botwoon_var_5A != 0)
        {
            eproj_init_param_3 = (byte)(E->botwoon_var_3D - 32);
            int n = 5;
            ushort varE32 = (ushort)g_word_B39E77[E->botwoon_var_3F];
            do
            {
                SpawnEprojWithGfx(varE32, cur_enemy_index, addr_kEproj_BotwoonsSpit);
                eproj_init_param_3 += 16;
            }
            while (--n != 0);
            E->botwoon_var_5A = 0;
            E->botwoon_var_F = Low(Fn.Botwoon_Func_30);
        }
    }

    public static void Botwoon_Func_29(ushort k)  // 0xB39F34
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        eproj_init_param_3 = (byte)(E->botwoon_var_3D - 16);
        int n = 3;
        ushort varE32 = (ushort)g_word_B39E77[E->botwoon_var_3F];
        do
        {
            SpawnEprojWithGfx(varE32, cur_enemy_index, addr_kEproj_BotwoonsSpit);
            eproj_init_param_3 += 16;
        }
        while (--n != 0);
        Get_Botwoon(cur_enemy_index)->botwoon_var_F = Low(Fn.Botwoon_Func_30);
    }

    public static void Botwoon_Func_30(ushort k)  // 0xB39F7A
    {
        Enemy_Botwoon* E = Get_Botwoon(k);
        short v2 = (short)(E->botwoon_var_21 - 1);
        E->botwoon_var_21 = (ushort)v2;
        if (v2 < 0)
        {
            E->botwoon_var_21 = 0;
            E->botwoon_var_F = Low(Fn.Botwoon_Func_26);
        }
    }

    public static void Botwoon_Func_31(ushort k)  // 0xB39F93
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (Get_Botwoon(k)->botwoon_var_35 == 0)
        {
            int n = 24;
            do
            {
                int v2 = n >> 1;
                if ((short)(E->@base.x_pos - g_word_B3949B[v2]) >= 0 && (short)(E->@base.x_pos - g_word_B3949B[v2 + 1]) < 0 && (short)(E->@base.y_pos - g_word_B3949B[v2 + 2]) >= 0 && (short)(E->@base.y_pos - g_word_B3949B[v2 + 3]) < 0)
                {
                    E->botwoon_var_35 = 1;
                    E->botwoon_var_33 ^= 1;
                    E->botwoon_var_36 = E->botwoon_var_B;
                    --E->botwoon_var_26;
                    break;
                }
                E->botwoon_var_35 = 0;
                n -= 8;
            }
            while (n >= 0);
        }
    }

    public static void Botwoon_Touch()  // 0xB39FFF
    {
        Enemy_NormalTouchAI_SkipDeathAnim_B3();
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->@base.health == 0)
        {
            E->botwoon_var_2F = 1;
            Botwoon_Func_4();
        }
    }

    public static void Botwoon_Shot()  // 0xB3A016
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_4C = E->@base.health;
        Enemy_NormalShotAI_SkipSomeParts_B3();
        if (E->@base.health == 0)
        {
            E->botwoon_var_2F = 1;
            Botwoon_Func_4();
        }
    }

    public static void Botwoon_Powerbomb()  // 0xB3A041
    {
        Enemy_NormalPowerBombAI_SkipDeathAnim_B3();
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        if (E->@base.health == 0)
        {
            E->botwoon_var_2F = 1;
            Botwoon_Func_4();
        }
    }

    public static void Botwoon_Func_32()  // 0xB3E250
    {
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        E->botwoon_var_E = addr_loc_B3E28C;
        E->botwoon_var_3C = 0;
        byte* v1 = RomPtr(0xB3, (ushort)(E->botwoon_var_40 + addr_stru_B3E150));
        E->botwoon_var_42 = Word(v1);
        E->botwoon_var_37 = Word(v1 + 4);
        short v2 = (short)Word(v1 + 2);
        E->botwoon_var_44 = (ushort)v2;
        if (v2 < 0)
            E->botwoon_var_42 -= 4;
        Botwoon_Func_33();
    }

    public static void Botwoon_Func_33()  // 0xB3E28C
    {
        ushort x = 0;
        ushort y = 0;
        Enemy_Botwoon* E = Get_Botwoon(cur_enemy_index);
        int n = E->botwoon_var_38;
        int step = (E->botwoon_var_44 & 0x8000) == 0 ? 2 : -2;
        do
        {
            byte* v6 = RomPtr(0xB3, E->botwoon_var_42);
            ushort v7 = SignExtend8(*v6);
            ushort v8;
            if (v7 == 0xFF80 || After(x += v7, After(v8 = SignExtend8(v6[1]), v8 == 0xFF80)))
            {
                E->botwoon_var_41 = 0;
                E->botwoon_var_3C = 1;
                return;
            }
            y += v8;
            E->botwoon_var_42 += (ushort)step;
        }
        while (--n != 0);
        if ((E->botwoon_var_44 & 0x8000) != 0)
        {
            x = (ushort)-x;
            y = (ushort)-y;
        }
        E->@base.x_pos += x;
        E->@base.y_pos += y;
    }

    public static ushort* EscapeEtecoon_Instr_1(ushort k, ushort* jp)  // 0xB3E545
    {
        if (lava_acid_y_pos >= 0xCE)
            return jp + 1;
        else
            return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* EscapeEtecoon_Instr_2(ushort k, ushort* jp)  // 0xB3E610
    {
        Enemy_EscapeEtecoon* E = Get_EscapeEtecoon(k);
        E->@base.x_pos += jp[0];
        return jp + 1;
    }

    public static void EscapeEtecoon_Main()  // 0xB3E655
    {
        Enemy_EscapeEtecoon* E = Get_EscapeEtecoon(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->een_var_F | 0xB30000));
    }

    public static void EscapeEtecoon_E65C(ushort k)  // 0xB3E65C
    {
        Enemy_EscapeEtecoon* E = Get_EscapeEtecoon(k);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, 0x38000);
    }

    public static void EscapeEtecoon_E670(ushort k)  // 0xB3E670
    {
        if (CheckEventHappened(0xF) != 0)
            Get_EscapeEtecoon(k)->@base.current_instruction = addr_kEscapeEtecoon_Ilist_E5DA;
    }

    public static void EscapeEtecoon_E680(ushort k)  // 0xB3E680
    {
        Enemy_EscapeEtecoon* E = Get_EscapeEtecoon(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->een_var_A << 8) != 0)
        {
            E->@base.instruction_timer = 1;
            bool v3 = (-E->een_var_A & 0x8000) != 0;
            E->een_var_A = (ushort)-E->een_var_A;
            E->@base.current_instruction = (ushort)(v3 ? addr_kEscapeEtecoon_Ilist_E556 : addr_kEscapeEtecoon_Ilist_E582);
            if (CheckEventHappened(0xF) != 0)
                E->@base.current_instruction = addr_kEscapeEtecoon_Ilist_E5AE;
        }
        Enemy_MoveDown(k, 0x10000);
    }

    public static void EscapeEtecoon_Init()  // 0xB3E6CB
    {
        Enemy_EscapeEtecoon* E = Get_EscapeEtecoon(cur_enemy_index);
        if (CheckEventHappened(0xF) != 0)
            E->@base.properties |= kEnemyProps_Deleted;
        else
        {
            E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_Tangible | 0x8000;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.palette_index = 0;
            int v3 = E->een_parameter_1 >> 1;
            E->@base.x_pos = g_word_B3E718[v3];
            E->@base.y_pos = g_word_B3E71E[v3];
            E->een_var_F = g_off_B3E724[v3];
            E->@base.current_instruction = g_off_B3E72A[v3];
            E->een_var_A = g_word_B3E730[v3];
        }
    }

    public static ushort* EscapeDachora_Instr_2(ushort k, ushort* jp)  // 0xB3EAA8
    {
        if (lava_acid_y_pos >= 0xCE)
            return jp + 1;
        else
            return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* EscapeDachora_Instr_3(ushort k, ushort* jp)  // 0xB3EAB8
    {
        if (CheckEventHappened(0xF) != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return jp + 1;
    }

    public static ushort* EscapeDachora_Instr_1(ushort k, ushort* jp)  // 0xB3EAC9
    {
        Enemy_EscapeDachora* E = Get_EscapeDachora(cur_enemy_index);
        E->@base.x_pos -= 6;
        return jp;
    }

    public static ushort* EscapeDachora_Instr_4(ushort k, ushort* jp)  // 0xB3EAD7
    {
        Enemy_EscapeDachora* E = Get_EscapeDachora(cur_enemy_index);
        E->@base.x_pos += 6;
        return jp;
    }

    public static void EscapeDachora_Init()  // 0xB3EAE5
    {
        Enemy_EscapeDachora* E = Get_EscapeDachora(cur_enemy_index);
        if (CheckEventHappened(0xF) != 0)
            E->@base.properties |= kEnemyProps_Deleted;
        else
        {
            E->@base.properties |= kEnemyProps_DisableSamusColl;
            E->@base.spritemap_pointer = addr_kSpritemap_Nothing_B3;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kEscapeDachora_Ilist_E964;
        }
    }
}
