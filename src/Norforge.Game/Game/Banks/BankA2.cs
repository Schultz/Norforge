// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ushort g_word_A28D50 = 0x30;
    private static readonly ushort g_word_A28D52 = 1;
    private static readonly ushort g_word_A28D5E = 3;
    private static readonly ushort g_word_A28D60 = 0x1e8;
    private static readonly ushort g_word_A28D62 = 7;
    private static readonly ushort g_word_A28D64 = 0x1e;
    private static readonly ushort g_word_A28D66 = 4;
    private static readonly ushort g_word_A28D68 = 0xfffd;
    private static readonly ushort g_word_A28D6A = 3;
    private static readonly ConstTable<short> g_word_A28E80 = Table<short>([
        -16, -16, -16, -16, -15, -15, -15, -15, -15, -14, -13, -13, -12, -11, -10, -9, -8, -7, -6, -5, -4, -4, 0, 0,
        -16, -16, -16, -15, -15, -15, -14, -13, -12, -11, -10, -9, -8, -7, -6, -5, -4, -3, -3, -2, 0, 0, 0, 0,
    ], at: 0xA28E80);
    private static readonly delegate*<void>[] off_A28718 = [&BouncingGoofball_State0, &BouncingGoofball_State1];
    private static readonly delegate*<void>[] off_A2A3D3 =
    [
        &MaridiaSpikeyShell_1, &MaridiaSpikeyShell_2, &MaridiaSpikeyShell_3, &MaridiaSpikeyShell_4,
        &MaridiaSpikeyShell_5, &MaridiaSpikeyShell_6, &MaridiaSpikeyShell_7,
    ];
    private static readonly delegate*<void>[] off_A2EB1A =
    [
        &TimedShutter_Func_6, &TimedShutter_Func_7, &TimedShutter_Func_8, &TimedShutter_Func_9,
        &TimedShutter_Func_Null,
    ];
    private static readonly delegate*<void>[] off_A2EC3A =
    [
        &TimedShutter_Func_11, &TimedShutter_Func_12, &TimedShutter_Func_13, &TimedShutter_Func_14,
        &TimedShutter_Func_Null2,
    ];
    private static readonly delegate*<void>[] off_A2EDFB =
    [
        &RisingFallingPlatform_Func_3, &RisingFallingPlatform_Func_4, &RisingFallingPlatform_Func_5,
        &RisingFallingPlatform_Func_6, &RisingFallingPlatform_Func_6,
    ];
    private static readonly delegate*<void>[] off_A2F107 =
    [
        &HorizontalShootableShutter_Func_3, &HorizontalShootableShutter_Func_4, &HorizontalShootableShutter_Func_5,
        &HorizontalShootableShutter_Func_6, &HorizontalShootableShutter_Func_6,
    ];
    private static byte* g_byte_A2A7CF => RomPtr(0xA2A7CF);
    private static ushort* g_off_A29F42 => (ushort*)RomPtr(0xA29F42);
    private static ushort* g_off_A2CB77 => (ushort*)RomPtr(0xA2CB77);
    private static ushort* g_off_A2DF5E => (ushort*)RomPtr(0xA2DF5E);
    private static ushort* g_off_A2DF6A => (ushort*)RomPtr(0xA2DF6A);
    private static ushort* g_off_A2E5EF => (ushort*)RomPtr(0xA2E5EF);
    private static ushort* g_off_A2EA4E => (ushort*)RomPtr(0xA2EA4E);
    private static ref ushort g_word_A28D56 => ref *(ushort*)RomPtr(0xA28D56);
    private static ref ushort g_word_A28D58 => ref *(ushort*)RomPtr(0xA28D58);
    private static ref ushort g_word_A29A07 => ref *(ushort*)RomPtr(0xA29A07);
    private static ref ushort g_word_A29A09 => ref *(ushort*)RomPtr(0xA29A09);
    private static ref ushort g_word_A29A0B => ref *(ushort*)RomPtr(0xA29A0B);
    private static ref ushort g_word_A29A0D => ref *(ushort*)RomPtr(0xA29A0D);
    private static ushort* g_word_A29F36 => (ushort*)RomPtr(0xA29F36);
    private static ushort* g_word_A2A3DD => (ushort*)RomPtr(0xA2A3DD);
    private static ushort* g_word_A2A3ED => (ushort*)RomPtr(0xA2A3ED);
    private static ushort* g_word_A2A622 => (ushort*)RomPtr(0xA2A622);
    private static ushort* g_word_A2AC07 => (ushort*)RomPtr(0xA2AC07);
    private static ushort* g_word_A2AC11 => (ushort*)RomPtr(0xA2AC11);
    private static ushort* g_word_A2B520 => (ushort*)RomPtr(0xA2B520);
    private static ushort* g_word_A2B530 => (ushort*)RomPtr(0xA2B530);
    private static ushort* g_word_A2B550 => (ushort*)RomPtr(0xA2B550);
    private static ushort* g_word_A2B75B => (ushort*)RomPtr(0xA2B75B);
    private static ref ushort g_word_A2BBBB => ref *(ushort*)RomPtr(0xA2BBBB);
    private static ref ushort g_word_A2BBBF => ref *(ushort*)RomPtr(0xA2BBBF);
    private static ushort* g_word_A2BE86 => (ushort*)RomPtr(0xA2BE86);
    private static ushort* g_word_A2C1C1 => (ushort*)RomPtr(0xA2C1C1);
    private static ref ushort g_word_A2C1C5 => ref *(ushort*)RomPtr(0xA2C1C5);
    private static ref ushort g_word_A2C6CA => ref *(ushort*)RomPtr(0xA2C6CA);
    private static ref ushort g_word_A2C6CE => ref *(ushort*)RomPtr(0xA2C6CE);
    private static ushort* g_word_A2EA56 => (ushort*)RomPtr(0xA2EA56);
    private static byte* kBouncingGoofball_Tab0 => RomPtr(0xA28701);
    private static ushort* kCommonEnemySpeeds_Linear => (ushort*)RomPtr(0xA28187);
    private static ushort* kCommonEnemySpeeds_Quadratic => (ushort*)RomPtr(0xA2838F);
    private static ushort* kEnemyInit_BouncingGoofball_Tab0 => (ushort*)RomPtr(0xA286DF);
    private static ushort* kEnemyInit_BouncingGoofball_Tab1 => (ushort*)RomPtr(0xA286EF);

    public static void Enemy_GrappleReact_CancelBeam_A2()  // 0xA2800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_GrappleReact_KillEnemy_A2()  // 0xA2800A
    {
        EnemyGrappleDeath();
    }

    public static void Enemy_GrappleReact_SamusLatchesOn_A2()  // 0xA28005
    {
        SamusLatchesOnWithGrapple();
    }

    public static void Enemy_NormalFrozenAI_A2()  // 0xA28041
    {
        NormalEnemyFrozenAI();
    }

    public static void Enemy_NormalPowerBombAI_A2()  // 0xA28037
    {
        NormalEnemyPowerBombAi();
    }

    public static void Enemy_NormalTouchAI_A2()  // 0xA28023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A2()  // 0xA2802D
    {
        NormalEnemyShotAi();
    }

    public static void BouncingGoofball_Init()  // 0xA2871C
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        BouncingGoofball_Func2();
        E->bgl_var_01 = 1;
        E->bgl_var_A = kEnemyInit_BouncingGoofball_Tab0[(ushort)(2 * (byte)E->bgl_parameter_1) >> 1];
        E->bgl_var_C = kEnemyInit_BouncingGoofball_Tab1[(ushort)(2 * (byte)(E->bgl_parameter_1 >> 8)) >> 1];
        E->bgl_var_D = 0;
        E->bgl_var_E = 0;
        E->bgl_var_F = 0;
    }

    public static void BouncingGoofball_Func1(ushort k)  // 0xA28755
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(k);
        ushort v5;
        do
        {
            ushort bgl_var_E = E->bgl_var_E;
            byte v3 = kBouncingGoofball_Tab0[bgl_var_E];
            if ((short)(bgl_var_E - 23) >= 0)
                v3 = 255;
            ushort prod = Mult8x8(v3, (byte)E->bgl_var_A);
            ushort RegWord = prod;
            E->bgl_var_B = RegWord;
            v5 = (ushort)(E->bgl_var_D + RegWord);
            E->bgl_var_D = v5;
            ++E->bgl_var_E;
        }
        while ((short)(v5 - E->bgl_var_C) < 0);
        E->bgl_var_00 = E->bgl_var_E;
        E->bgl_var_02 = 1;
        E->bgl_var_04 = 1;
    }

    public static void BouncingGoofball_Main()  // 0xA2879C
    {
        Enemy_BouncingGoofball* E = null;
        E = Get_BouncingGoofball(cur_enemy_index);
        if (E->bgl_var_05 == 0)
        {
            BouncingGoofball_Func1(cur_enemy_index);
            E->bgl_var_05 = 1;
            return;
        }
        E->bgl_var_03 = E->bgl_var_A;
        if (BouncingGoofball_SamusCloseX() != 0)
        {
            E->bgl_var_02 = 0;
            E->bgl_var_04 = 0;
            if (E->bgl_var_F == 0)
            {
                E->bgl_var_F = 1;
                BouncingGoofball_Func3();
            }
            goto LABEL_9;
        }
        if (E->bgl_var_02 != 0)
            goto end_1;
        LABEL_9:
        E->bgl_var_A = E->bgl_var_03;
        off_A28718[Within(E->bgl_var_01, off_A28718.Length)]();
        return;
        end_1:
        ;
        if (E->bgl_var_04 == 0)
        {
            E->bgl_var_04 = 1;
            BouncingGoofball_Func2();
        }
    }

    public static void BouncingGoofball_State0()  // 0xA28801
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        ushort v1 = ++E->bgl_var_E;
        byte v2 = kBouncingGoofball_Tab0[v1];
        if ((short)(v1 - 23) >= 0)
            v2 = 255;
        ushort RegWord = Mult8x8(v2, (byte)E->bgl_var_A);
        E->bgl_var_B = RegWord;
        E->@base.y_pos += (byte)(RegWord >> 8);
        if ((short)(E->bgl_var_E - E->bgl_var_00) >= 0)
        {
            E->bgl_var_01 = 1;
            E->bgl_var_02 = 1;
            E->bgl_var_F = 0;
        }
    }

    public static void BouncingGoofball_State1()  // 0xA28850
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        ushort bgl_var_E = E->bgl_var_E;
        byte v2 = kBouncingGoofball_Tab0[bgl_var_E];
        if ((short)(bgl_var_E - 23) >= 0)
            v2 = 255;
        ushort RegWord = Mult8x8(v2, (byte)E->bgl_var_A);
        E->bgl_var_B = RegWord;
        E->@base.y_pos -= (byte)(RegWord >> 8);
        if ((--E->bgl_var_E & 0x8000) != 0)
            E->bgl_var_01 = 0;
    }

    public static ushort BouncingGoofball_SamusCloseX()  // 0xA28894
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        return IsSamusWithinEnemy_X(cur_enemy_index, E->bgl_parameter_2);
    }

    public static void BouncingGoofball_Func2()  // 0xA2889F
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        E->@base.current_instruction = addr_kBouncingGoofball_Ilist_86A7;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void BouncingGoofball_Func3()  // 0xA288B2
    {
        Enemy_BouncingGoofball* E = Get_BouncingGoofball(cur_enemy_index);
        E->@base.current_instruction = addr_kBouncingGoofball_Ilist_86BF;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static ushort* BouncingGoofball_Instr_88C5(ushort k, ushort* jp)  // 0xA288C5
    {
        return jp;
    }

    public static ushort* BouncingGoofball_Instr_88C6(ushort k, ushort* jp)  // 0xA288C6
    {
        Get_BouncingGoofball(cur_enemy_index)->bgl_var_02 = 0;
        QueueSfx2_Max6(0xE);
        return jp;
    }

    public static ushort* MiniCrocomire_Instr_897E(ushort k, ushort* jp)  // 0xA2897E
    {
        SpawnEprojWithGfx(*jp, cur_enemy_index, addr_Eproj_DBF2);
        return jp + 1;
    }

    public static ushort* MiniCrocomire_Instr_8990(ushort k, ushort* jp)  // 0xA28990
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->mce_var_F = Low(Fn.MiniCrocomire_PreInstr5);
        E->mce_var_E = 0;
        return jp;
    }

    public static ushort* MiniCrocomire_Instr_899D(ushort k, ushort* jp)  // 0xA2899D
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->mce_var_F = Low(Fn.MiniCrocomire_PreInstr6);
        E->mce_var_E = 1;
        return jp;
    }

    public static void MiniCrocomire_Init()  // 0xA289AD
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        int v1 = 8 * E->mce_parameter_2 >> 1;
        E->mce_var_B = kCommonEnemySpeeds_Linear[v1];
        E->mce_var_A = kCommonEnemySpeeds_Linear[v1 + 1];
        E->mce_var_D = kCommonEnemySpeeds_Linear[v1 + 2];
        E->mce_var_C = kCommonEnemySpeeds_Linear[v1 + 3];
        MiniCrocomire_Func1();
        E->mce_var_F = Low(Fn.MiniCrocomire_PreInstr5);
        ushort mce_parameter_1 = E->mce_parameter_1;
        E->mce_var_E = mce_parameter_1;
        if (mce_parameter_1 != 0)
        {
            MiniCrocomire_Func3();
            E->mce_var_F = Low(Fn.MiniCrocomire_PreInstr6);
        }
    }

    public static void MiniCrocomire_Main()  // 0xA289F0
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->mce_var_F | 0xA20000));
    }

    public static void MiniCrocomire_Func1()  // 0xA289F7
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kMiniCrocomire_Ilist_8932;
    }

    public static void MiniCrocomire_Func2()  // 0xA28A0A
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kMiniCrocomire_Ilist_8948;
    }

    public static void MiniCrocomire_Func3()  // 0xA28A1D
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kMiniCrocomire_Ilist_8958;
    }

    public static void MiniCrocomire_Func4()  // 0xA28A30
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kMiniCrocomire_Ilist_896E;
    }

    public static void MiniCrocomire_PreInstr5(ushort k)  // 0xA28A43
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        MiniCrocomire_Func7((int)((uint)E->mce_var_D << 16 | E->mce_var_C));
        if (MiniCrocomire_Func9() != 0)
            MiniCrocomire_Func2();
    }

    public static void MiniCrocomire_PreInstr6(ushort k)  // 0xA28A5C
    {
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        MiniCrocomire_Func7((int)((uint)E->mce_var_B << 16 | E->mce_var_A));
        if (MiniCrocomire_Func9() != 0)
            MiniCrocomire_Func4();
    }

    public static void MiniCrocomire_Func7(int amt)  // 0xA28A76
    {
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, amt) == 0)
            if (EnemyFunc_BC76(cur_enemy_index, 0x20000) != 0)
                return;
        MiniCrocomire_Func8();
    }

    public static void MiniCrocomire_Func8()  // 0xA28A95
    {
        MiniCrocomire_Func1();
        if (Get_MiniCrocomire(cur_enemy_index)->mce_var_E != 1)
            MiniCrocomire_Func3();
    }

    public static byte MiniCrocomire_Func9()  // 0xA28AA7
    {
        NextRandom();
        Enemy_MiniCrocomire* E = Get_MiniCrocomire(cur_enemy_index);
        if (Sign16((byte)((byte)E->@base.frame_counter + random_number) - 2))
        {
            E->mce_var_F = Low(Fn.nullsub_175);
            return 1;
        }
        return 0;
    }

    public static void MaridiaBeybladeTurtle_Init()  // 0xA28D6C
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.y_height = 0;
        E->@base.current_instruction = addr_kMaridiaBeybladeTurtle_Ilist_8C44;
        E->mbte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func1);
        E->mbte_var_F = g_word_A28D52;
    }

    public static void MiniMaridiaBeybladeTurtle_Init()  // 0xA28D9D
    {
        short mmbte_parameter_1;
        Enemy_MiniMaridiaBeybladeTurtle* E = Get_MiniMaridiaBeybladeTurtle(cur_enemy_index);
        E->mmbte_var_C = E->@base.x_pos;
        E->mmbte_var_D = (ushort)(E->@base.y_pos - E->@base.y_height);
        E->mmbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        ushort v1 = addr_kMaridiaBeybladeTurtle_Ilist_8B80;
        mmbte_parameter_1 = (short)E->mmbte_parameter_1;
        E->mmbte_var_E = (ushort)mmbte_parameter_1;
        if (mmbte_parameter_1 >= 0)
            v1 = addr_kMaridiaBeybladeTurtle_Ilist_8C72;
        E->@base.current_instruction = v1;
    }

    public static void CallMaridiaBeybladeTurtleFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.MaridiaBeybladeTurtle_Func1: MaridiaBeybladeTurtle_Func1(k); return;
            case Fn.MaridiaBeybladeTurtle_Func2: MaridiaBeybladeTurtle_Func2(k); return;
            case Fn.MaridiaBeybladeTurtle_Func3: MaridiaBeybladeTurtle_Func3(k); return;
            case Fn.MaridiaBeybladeTurtle_Func5: MaridiaBeybladeTurtle_Func5(k); return;
            case Fn.MaridiaBeybladeTurtle_Func7: MaridiaBeybladeTurtle_Func7(k); return;
            case Fn.MaridiaBeybladeTurtle_Func8: MaridiaBeybladeTurtle_Func8(k); return;
            case Fn.MaridiaBeybladeTurtle_Func9: MaridiaBeybladeTurtle_Func9(k); return;
            case Fn.MaridiaBeybladeTurtle_Func10: MaridiaBeybladeTurtle_Func10(k); return;
            case Fn.MaridiaBeybladeTurtle_Func11: MaridiaBeybladeTurtle_Func11(k); return;
            case Fn.nullsub_360: return;
            case Fn.MiniMaridiaBeybladeTurtle_Func1: MiniMaridiaBeybladeTurtle_Func1(k); return;
            case Fn.MiniMaridiaBeybladeTurtle_Func2: MiniMaridiaBeybladeTurtle_Func2(k); return;
            case Fn.MiniMaridiaBeybladeTurtle_Func3: MiniMaridiaBeybladeTurtle_Func3(k); return;
            case Fn.MiniMaridiaBeybladeTurtle_Func4: MiniMaridiaBeybladeTurtle_Func4(k); return;
            case Fn.MiniMaridiaBeybladeTurtle_Func6: MiniMaridiaBeybladeTurtle_Func6(k); return;
            case Fn.MiniMaridiaBeybladeTurtle_Func7: MiniMaridiaBeybladeTurtle_Func7(); return;
            default: Unreachable(); break;
        }
    }

    public static void MaridiaBeybladeTurtle_Main()  // 0xA28DD2
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        CallMaridiaBeybladeTurtleFunc((uint)(E->mbte_var_A | 0xA20000), cur_enemy_index);
    }

    public static void MaridiaBeybladeTurtle_Func1(ushort k)  // 0xA28DD8
    {
        ushort palette_index = Get_MaridiaBeybladeTurtle(k)->@base.palette_index;
        Get_MaridiaBeybladeTurtle(k + 64)->@base.palette_index = palette_index;
        Get_MaridiaBeybladeTurtle(k + 128)->@base.palette_index = palette_index;
        Get_MaridiaBeybladeTurtle(k + 192)->@base.palette_index = palette_index;
        Get_MaridiaBeybladeTurtle(k + 256)->@base.palette_index = palette_index;
        ushort vram_tiles_index = Get_MaridiaBeybladeTurtle(k)->@base.vram_tiles_index;
        Enemy_MaridiaBeybladeTurtle* E1 = Get_MaridiaBeybladeTurtle(k + 64);
        E1->@base.vram_tiles_index = vram_tiles_index;
        Enemy_MaridiaBeybladeTurtle* E2 = Get_MaridiaBeybladeTurtle(k + 128);
        E2->@base.vram_tiles_index = vram_tiles_index;
        Enemy_MaridiaBeybladeTurtle* E3 = Get_MaridiaBeybladeTurtle(k + 192);
        E3->@base.vram_tiles_index = vram_tiles_index;
        Enemy_MaridiaBeybladeTurtle* E4 = Get_MaridiaBeybladeTurtle(k + 256);
        E4->@base.vram_tiles_index = vram_tiles_index;
        E1->mbte_var_B = k;
        E2->mbte_var_B = k;
        E3->mbte_var_B = k;
        E4->mbte_var_B = k;
        Get_MaridiaBeybladeTurtle(k)->mbte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func2);
    }

    public static void MaridiaBeybladeTurtle_Func2(ushort k)  // 0xA28E0A
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(k);
        if (E->mbte_var_F != 0)
        {
            E->@base.y_height = 0;
            ushort xd = (ushort)(E->@base.x_pos - samus_x_pos);
            ushort v2 = abs16(xd);
            if (Sign16(v2 - 24))
            {
                if (Sign16(xd))
                    v2 += 24;
                ushort v3 = cur_enemy_index;
                E->@base.y_height = (ushort)-g_word_A28E80[v2];
                E->@base.properties |= 0x8000;
                if (CheckIfEnemyTouchesSamus(v3) != 0)
                {
                    ushort r18 = (ushort)(E->@base.y_pos - E->@base.y_height);
                    if ((short)(samus_y_radius + samus_y_pos - r18) >= 0)
                        extra_samus_y_displacement += (ushort)(r18 - (samus_y_radius + samus_y_pos));
                }
            }
        }
        else
        {
            E->mbte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func3);
            E->@base.properties &= 0xfbff;
        }
    }

    public static void MaridiaBeybladeTurtle_Func3(ushort k)  // 0xA28EE0
    {
        MaridiaBeybladeTurtle_Func4();
        if ((nmi_frame_counter_byte & 1) == 0)
        {
            if (CheckIfEnemyTouchesSamus(k) != 0)
                --extra_samus_x_displacement;
            Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(k);
            --E->@base.y_pos;
            E->@base.y_height = 16;
            if ((E->@base.y_pos & 1) != 0)
                --E->@base.x_pos;
            else
                ++E->@base.x_pos;
            if (Enemy_MoveRight_IgnoreSlopes(k, 0x10000) == 0)
            {
                E->@base.current_instruction = addr_kMaridiaBeybladeTurtle_Ilist_8C4A;
                E->@base.instruction_timer = 1;
                E->mbte_var_A = addr_locret_A28E09;
            }
        }
    }

    public static void MaridiaBeybladeTurtle_Func5(ushort k)  // 0xA28F3F
    {
        ushort v1 = addr_kMaridiaBeybladeTurtle_Ilist_8C1C;
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(k);
        if ((short)(E->@base.x_pos - samus_x_pos) < 0)
            v1 = addr_kMaridiaBeybladeTurtle_Ilist_8D00;
        E->@base.current_instruction = v1;
        E->@base.instruction_timer = 1;
        E->mbte_var_A = addr_locret_A28E09;
    }

    public static void MaridiaBeybladeTurtle_Func6(ushort k)  // 0xA28F5F
    {
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
            E->mte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func9);
            AddToHiLo(Ptr(ref extra_samus_x_displacement), Ptr(ref extra_samus_x_subdisplacement), (uint)-(E->mte_var_E << 16 | E->mte_var_03));
            if (Sign16(extra_samus_x_displacement + 16))
                extra_samus_x_displacement = 0xfff0;
        }
    }

    public static void MaridiaBeybladeTurtle_Func7(ushort k)  // 0xA28F8D
    {
        MaridiaBeybladeTurtle_Func4();
        if (Enemy_MoveDown(k, -0x10000) == 0)
        {
            if (CheckIfEnemyTouchesSamus(k) != 0)
                --extra_samus_y_displacement;
            Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
            ushort v2 = (ushort)(E->mte_var_00 - 1);
            E->mte_var_00 = v2;
            if (v2 == 0)
            {
                ushort v3 = 0;
                if ((short)(E->@base.x_pos - samus_x_pos) < 0)
                    v3 = 4;
                E->mte_var_01 = *(ushort*)((byte*)Ptr(ref g_word_A28D56) + v3);
                E->mte_var_02 = *(ushort*)((byte*)Ptr(ref g_word_A28D58) + v3);
                E->mte_var_E = 0;
                E->mte_var_03 = 0;
                E->mte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func8);
            }
        }
    }

    public static void MaridiaBeybladeTurtle_Func8(ushort k)  // 0xA28FEB
    {
        MaridiaBeybladeTurtle_Func4();
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->mte_var_E << 16 | E->mte_var_03)) != 0)
        {
            SetHiLo(&E->mte_var_E, &E->mte_var_03, (uint)-(E->mte_var_E << 16 | E->mte_var_03));
            SetHiLo(&E->mte_var_02, &E->mte_var_01, (uint)-(E->mte_var_02 << 16 | E->mte_var_01));
            earthquake_type = 0;
            earthquake_timer = 16;
            QueueSfx2_Max6(0x1B);
        }
        else
        {
            MaridiaBeybladeTurtle_Func6(k);
            AddToHiLo(&E->mte_var_E, &E->mte_var_03, (uint)E->mte_var_02 << 16 | E->mte_var_01);
            if ((short)(abs16(E->mte_var_E) - g_word_A28D5E) >= 0)
                E->mte_var_E = (ushort)((E->mte_var_E & 0x8000) != 0 ? -g_word_A28D5E : g_word_A28D5E);
        }
    }

    public static void MaridiaBeybladeTurtle_Func9(ushort k)  // 0xA29083
    {
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
        ushort v2;
        MaridiaBeybladeTurtle_Func4();
        if ((short)(E->@base.y_pos - g_word_A28D60) < 0)
        {
            E->mte_var_00 = g_word_A28D64;
            v2 = Low(Fn.MaridiaBeybladeTurtle_Func10);
        }
        else
        {
            if (CheckIfEnemyTouchesSamus(k) != 0)
            {
                E->@base.y_pos -= g_word_A28D62;
                extra_samus_y_displacement -= g_word_A28D62;
                return;
            }
            v2 = Low(Fn.MaridiaBeybladeTurtle_Func11);
        }
        E->mte_var_A = v2;
        E->mte_var_07 = 0;
        E->mte_var_04 = 0;
    }

    public static void MaridiaBeybladeTurtle_Func10(ushort k)  // 0xA290CC
    {
        MaridiaBeybladeTurtle_Func4();
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
        ushort v2 = (ushort)(E->mte_var_00 - 1);
        E->mte_var_00 = v2;
        if (v2 == 0)
            E->mte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func11);
    }

    public static void MaridiaBeybladeTurtle_Func11(ushort k)  // 0xA290E1
    {
        MaridiaBeybladeTurtle_Func4();
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(k);
        if ((short)(Get_MaridiaTurtle(0)->mte_var_04 - g_word_A28D66) < 0)
            AddToHiLo(&E->mte_var_04, &E->mte_var_07, 0x2000);
        if (Enemy_MoveDown(k, (short)E->mte_var_04 << 16) != 0)
        {
            E->@base.current_instruction = (ushort)((E->mte_var_E & 0x8000) == 0 ? addr_kMaridiaBeybladeTurtle_Ilist_8D28 : addr_kMaridiaBeybladeTurtle_Ilist_8C4A);
            E->@base.instruction_timer = 1;
            E->mte_var_A = addr_locret_A28E09;
        }
    }

    public static void MiniMaridiaBeybladeTurtle_Main()  // 0xA2912E
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(cur_enemy_index);
        Get_MiniMaridiaTurtle(E->mmte_var_B)->mmte_var_06 = 0;
        CallMaridiaBeybladeTurtleFunc((uint)(E->mmte_var_A | 0xA20000), cur_enemy_index);
    }

    public static void MiniMaridiaBeybladeTurtle_Func1(ushort k)  // 0xA29142
    {
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(k);
            E->mmte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func2);
            E->mmte_var_05 = 4;
            ushort v2 = addr_kMaridiaBeybladeTurtle_Ilist_8C30;
            if ((E->mmte_var_E & 0x8000) == 0)
                v2 = addr_kMaridiaBeybladeTurtle_Ilist_8D14;
            E->@base.current_instruction = v2;
            E->@base.instruction_timer = 1;
        }
    }

    public static void MiniMaridiaBeybladeTurtle_Func2(ushort k)  // 0xA2916E
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(k);
        if (CheckIfEnemyTouchesSamus(k) != 0)
            E->mmte_var_05 = 4;
        else
        {
            ushort v2 = (ushort)(E->mmte_var_05 - 1);
            E->mmte_var_05 = v2;
            if (v2 == 0)
            {
                E->mmte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func3);
                E->mmte_var_00 = 60;
            }
        }
    }

    public static void MiniMaridiaBeybladeTurtle_Func3(ushort k)  // 0xA29198
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(k);
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            E->mmte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func4);
            E->@base.current_instruction = addr_kMaridiaBeybladeTurtle_Ilist_8BD2;
            E->@base.instruction_timer = 1;
            E->mmte_var_04 = 1;
            ushort v2 = g_word_A28D68;
            if ((samus_pose_x_dir & 0xF) == 8)
                v2 = g_word_A28D6A;
            E->mmte_var_E = v2;
        }
        else
        {
            ushort v4 = (ushort)(E->mmte_var_00 - 1);
            E->mmte_var_00 = v4;
            if (v4 == 0)
            {
                ushort v5 = addr_kMaridiaBeybladeTurtle_Ilist_8B80;
                if ((E->mmte_var_E & 0x8000) == 0)
                    v5 = addr_kMaridiaBeybladeTurtle_Ilist_8C72;
                E->@base.current_instruction = v5;
                E->@base.instruction_timer = 1;
                E->mmte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
            }
        }
    }

    public static void MiniMaridiaBeybladeTurtle_Func4(ushort k)  // 0xA291F8
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (int)((uint)E->mmte_var_E << 16 | 0)) != 0)
            E->mmte_var_E = (ushort)-E->mmte_var_E;
        else
            Enemy_MoveDown(k, (short)E->mmte_var_04 << 16);
    }

    public static void MiniMaridiaBeybladeTurtle_Func6(ushort k)  // 0xA29239
    {
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            ushort v1 = addr_kMaridiaBeybladeTurtle_Ilist_8B80;
            Enemy_MiniMaridiaBeybladeTurtle* E = Get_MiniMaridiaBeybladeTurtle(k);
            if ((E->mmbte_var_E & 0x8000) == 0)
                v1 = addr_kMaridiaBeybladeTurtle_Ilist_8C72;
            E->@base.current_instruction = v1;
            E->@base.instruction_timer = 1;
            E->mmbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
        }
        else
            MiniMaridiaBeybladeTurtle_Func4(k);
    }

    public static void MiniMaridiaBeybladeTurtle_Func7()  // 0xA2925E
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(cur_enemy_index);
        Get_MiniMaridiaTurtle(E->mmte_var_B)->mmte_var_06 = E->@base.y_height;
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) == 0)
            Get_MiniMaridiaTurtle(cur_enemy_index)->mmte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
    }

    public static void MaridiaBeybladeTurtle_Touch()  // 0xA29281
    {
        Enemy_MiniMaridiaTurtle* E = Get_MiniMaridiaTurtle(cur_enemy_index);
        if ((E->@base.properties & 0x8000) == 0)
        {
            Enemy_NormalTouchAI_A2();
            E->mmte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func11);
            E->mmte_var_04 = 2;
        }
    }

    public static void MiniMaridiaBeybladeTurtle_Touch()  // 0xA2929F
    {
        short v2;
        Enemy_MiniMaridiaBeybladeTurtle* E = Get_MiniMaridiaBeybladeTurtle(cur_enemy_index);
        if (E->mmbte_var_A != 0x925E)
        {
            if ((E->mmbte_var_E & 0x8000) != 0)
            {
                E->@base.current_instruction = addr_kMaridiaBeybladeTurtle_Ilist_8C72;
                v2 = 1;
            }
            else
            {
                E->@base.current_instruction = addr_kMaridiaBeybladeTurtle_Ilist_8B80;
                v2 = -1;
            }
            E->mmbte_var_E = (ushort)v2;
            E->@base.instruction_timer = 1;
            ushort v3;
            if ((short)(E->@base.x_pos - samus_x_pos) >= 0)
                v3 = (ushort)(E->@base.x_width + samus_x_radius + samus_x_pos);
            else
                v3 = (ushort)(((uint)(samus_x_pos - samus_x_radius) << 16 | samus_x_pos) - ((uint)E->@base.x_width << 16 | samus_x_radius) >> 16);
            E->@base.x_pos = v3;
            E->mmbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
            Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->mmbte_var_E << 16 | 0));
            MaridiaBeybladeTurtle_Func21();
        }
    }

    public static void MaridiaBeybladeTurtle_Func21()  // 0xA292FF
    {
        ushort mbte_var_B = Get_MaridiaBeybladeTurtle(cur_enemy_index)->mbte_var_B;
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(mbte_var_B);
        if (E->mbte_var_F != 0)
            --E->mbte_var_F;
    }

    public static void MiniMaridiaBeybladeTurtle_Shot()  // 0xA2930F
    {
        NormalEnemyShotAi();
        MaridiaBeybladeTurtle_Func21();
    }

    public static void MaridiaBeybladeTurtle_Func4()  // 0xA29315
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(0);
        ushort r18 = (ushort)(E->@base.x_pos - E->@base.x_width - 8);
        ushort r20 = (ushort)(E->@base.x_width + E->@base.x_pos + 8);
        ushort r22 = (ushort)(E->@base.y_pos - E->@base.y_height + 4);
        ushort r24 = (ushort)(E->@base.y_height + E->@base.y_pos - 4);
        if (Sign16(samus_x_pos - samus_x_radius - 1 - r20) && !Sign16(samus_x_radius + samus_x_pos - r18) && Sign16(samus_y_pos - samus_y_radius + 1 - r24) && !Sign16(samus_y_radius + samus_y_pos - r22) && samus_invincibility_timer == 0)
            NormalEnemyTouchAi();
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_9381(ushort k, ushort* jp)  // 0xA29381
    {
        ushort R48 = 0;
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
        {
            extra_samus_x_displacement += Get_MaridiaBeybladeTurtle(cur_enemy_index)->mbte_var_E;
            R48 = 1;
        }
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        ushort R50 = E->@base.y_pos;
        E->@base.y_pos = E->mbte_var_D;
        Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->mbte_var_E << 16);
        if (Get_MaridiaBeybladeTurtle(E->mbte_var_B)->mbte_var_A == 0x8E0A)
        {
            ushort x_pos = Get_MaridiaBeybladeTurtle(E->mbte_var_B)->@base.x_pos;
            ushort xd = (ushort)(x_pos - E->@base.x_pos);
            ushort v7 = abs16(xd);
            ushort v8;
            if (Sign16(v7 - 24))
            {
                if (Sign16(xd))
                    v7 += 24;
                v8 = (ushort)g_word_A28E80[v7];
            }
            else
                v8 = 1;
            Enemy_MoveDown(cur_enemy_index, (short)v8 << 16);
            if (R48 != 0)
                extra_samus_y_displacement += (ushort)(Get_MaridiaBeybladeTurtle(cur_enemy_index)->@base.y_pos - R50);
        }
        return jp;
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_9412(ushort k, ushort* jp)  // 0xA29412
    {
        short v4;
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        ushort xd = (ushort)(E->mbte_var_C - E->@base.x_pos);
        if ((short)(abs16(xd) - g_word_A28D50) >= 0)
        {
            if (!Sign16(xd))
                v4 = 1;
            else
                v4 = -1;
            E->mbte_var_E = (ushort)v4;
        }
        if ((Get_MaridiaBeybladeTurtle(cur_enemy_index)->mbte_var_E & 0x8000) != 0)
            return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8B80);
        return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8C72);
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_9447(ushort k, ushort* jp)  // 0xA29447
    {
        Get_MaridiaBeybladeTurtle(cur_enemy_index)->mbte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func5);
        return jp;
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_9451(ushort k, ushort* jp)  // 0xA29451
    {
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(cur_enemy_index);
        E->mte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func7);
        E->mte_var_E = 0xffff;
        E->mte_var_00 = 16;
        return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8C02);
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_946B(ushort k, ushort* jp)  // 0xA2946B
    {
        Enemy_MaridiaTurtle* E = Get_MaridiaTurtle(cur_enemy_index);
        E->mte_var_A = Low(Fn.MaridiaBeybladeTurtle_Func7);
        E->mte_var_E = 1;
        E->mte_var_00 = 16;
        return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8C02);
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_9485(ushort k, ushort* jp)  // 0xA29485
    {
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            if ((Get_MaridiaBeybladeTurtle(cur_enemy_index)->mbte_var_E & 0x8000) == 0)
                return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8D40);
            else
                return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8C62);
        return jp;
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_94A1(ushort k, ushort* jp)  // 0xA294A1
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            E->mbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func7);
        else
            E->mbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func1);
        if ((E->mbte_var_E & 0x8000) == 0)
            return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8C72);
        return (ushort*)(nuint)(addr_kMaridiaBeybladeTurtle_Ilist_8B80);
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_94C7(ushort k, ushort* jp)  // 0xA294C7
    {
        Enemy_MaridiaBeybladeTurtle* E = Get_MaridiaBeybladeTurtle(cur_enemy_index);
        E->mbte_var_A = Low(Fn.MiniMaridiaBeybladeTurtle_Func6);
        return jp;
    }

    public static ushort* MaridiaBeybladeTurtle_Instr_94D1(ushort k, ushort* jp)  // 0xA294D1
    {
        QueueSfx2_Max6(Code(0xA294D1, 0x3A));
        return jp;
    }

    public static void ThinHoppingBlobs_Init()  // 0xA29A3F
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        E->thbs_var_A = 0;
        sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99AD);
        E->thbs_var_00 = 0;
        E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func6);
        E->thbs_var_C = E->thbs_parameter_1;
        E->thbs_var_04 = 0;
    }

    public static void sub_A29A6C(ushort a)  // 0xA29A6C
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->current_instruction = a;
        v1->instruction_timer = 1;
        v1->timer = 0;
    }

    public static void CallThinHoppingBlobs(uint ea)
    {
        switch (ea)
        {
            case Fn.ThinHoppingBlobs_Func6: ThinHoppingBlobs_Func6(cur_enemy_index); return;
            case Fn.ThinHoppingBlobs_Func7: ThinHoppingBlobs_Func7(); return;
            default: Unreachable(); break;
        }
    }

    public static void ThinHoppingBlobs_Main()  // 0xA29A7D
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        CallThinHoppingBlobs((uint)(E->thbs_var_D | 0xA20000));
    }

    public static void ThinHoppingBlobs_Func1(ushort k)  // 0xA29A84
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(k);
        if (Sign16(E->thbs_var_00 - 3))
            TwinHoppingBlobs_Func2();
        ThinHoppingBlobs_Func3();
        ThinHoppingBlobs_Func5();
    }

    public static void TwinHoppingBlobs_Func2()  // 0xA29A9B
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        E->thbs_var_00 = IsSamusWithinEnemy_X(cur_enemy_index, E->thbs_parameter_2);
    }

    public static void ThinHoppingBlobs_Func3()  // 0xA29AAA
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        E->thbs_var_02 = 1;
        if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) == 0)
            E->thbs_var_02 = 0;
        if (E->thbs_var_04 != 0)
            E->thbs_var_02 = E->thbs_var_05;
        E->thbs_var_04 = 0;
        ushort R28 = ThinHoppingBlobs_Func4();
        ushort thbs_var_00 = E->thbs_var_00;
        if (Sign16(thbs_var_00 - 3))
        {
            if (thbs_var_00 == 0)
                R28 &= 1;
            thbs_var_00 = R28;
            if (!Sign16(R28 - 2))
                thbs_var_00 = 2;
        }
        ushort v3 = (ushort)(8 * thbs_var_00);
        E->thbs_var_F = v3;
        E->thbs_var_E = *(ushort*)((byte*)Ptr(ref g_word_A29A0D) + v3);
    }

    public static ushort ThinHoppingBlobs_Func4()  // 0xA29B06
    {
        NextRandom();
        return (ushort)(Get_ThinHoppingBlobs(cur_enemy_index)->@base.frame_counter + random_number & 7);
    }

    public static void ThinHoppingBlobs_Func5()  // 0xA29B1A
    {
        ushort v2;
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        ushort thbs_var_F = E->thbs_var_F;
        ushort r22 = 0;
        ushort r24 = 0;
        do
        {
            r22 += *(ushort*)((byte*)Ptr(ref g_word_A29A09) + thbs_var_F);
            r24 += *(ushort*)((byte*)kCommonEnemySpeeds_Quadratic + 8 * ((r22 & 0xFF00) >> 8) + 1);
            thbs_var_F = E->thbs_var_F;
            v2 = swap16(*(ushort*)((byte*)Ptr(ref g_word_A29A07) + thbs_var_F));
        }
        while (!Sign16(v2 - r24));
        E->thbs_var_B = r22;
        E->thbs_var_03 = 0;
        ushort v3 = (ushort)(r22 >> 1);
        E->thbs_var_07 = (ushort)(r22 >> 1);
        E->thbs_var_06 = (ushort)(E->thbs_var_07 + (v3 >> 1));
    }

    public static void ThinHoppingBlobs_Func6(ushort k)  // 0xA29B65
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(k);
        if ((--E->thbs_var_C & 0x8000) != 0)
        {
            E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func7);
            E->thbs_var_C = E->thbs_parameter_1;
            E->thbs_var_01 = 1;
            ThinHoppingBlobs_Func1(k);
        }
    }

    public static void CallThinHoppingBlobsVarE(uint ea)
    {
        switch (ea)
        {
            case Fn.ThinHoppingBlobs_Func11: ThinHoppingBlobs_Func11(); return;
            case Fn.ThinHoppingBlobs_Func12: ThinHoppingBlobs_Func12(); return;
            case Fn.ThinHoppingBlobs_Func13: ThinHoppingBlobs_Func13(); return;
            case Fn.ThinHoppingBlobs_Func14: ThinHoppingBlobs_Func14(); return;
            case Fn.ThinHoppingBlobs_Func15: ThinHoppingBlobs_Func15(); return;
            case Fn.ThinHoppingBlobs_Func16: ThinHoppingBlobs_Func16(); return;
            default: Unreachable(); break;
        }
    }

    public static void ThinHoppingBlobs_Func7()  // 0xA29B81
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        CallThinHoppingBlobsVarE((uint)(E->thbs_var_E | 0xA20000));
    }

    public static void ThinHoppingBlobs_Func8()  // 0xA29B88
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        ushort thbs_var_B = E->thbs_var_B;
        if (!Sign16(thbs_var_B - 0x4000))
            thbs_var_B = 0x4000;
        ushort v6 = (ushort)(8 * (thbs_var_B >> 8));
        if (E->thbs_var_03 == 0)
            v6 += 4;
        if (Enemy_MoveDown(cur_enemy_index, (int)kCommonEnemySpeeds_Quadratic32[v6 >> 2]) != 0)
        {
            if (E->thbs_var_03 != 0)
                E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func6);
            else
            {
                E->thbs_var_04 = 1;
                E->thbs_var_05 = (ushort)(E->thbs_var_02 ^ 1);
                E->thbs_var_00 = 4;
                E->thbs_var_E = Low(Fn.ThinHoppingBlobs_Func15);
            }
            E->thbs_var_01 = 0;
        }
        else
        {
            ushort thbs_var_F = E->thbs_var_F;
            if (E->thbs_var_03 != 0)
            {
                ThinHoppingBlobs_Func10();
                E->thbs_var_B += *(ushort*)((byte*)Ptr(ref g_word_A29A0B) + thbs_var_F);
            }
            else
            {
                ThinHoppingBlobs_Func9();
                E->thbs_var_B -= *(ushort*)((byte*)Ptr(ref g_word_A29A0B) + thbs_var_F);
            }
            if (Sign16(E->thbs_var_B))
            {
                E->thbs_var_03 = 1;
                E->thbs_var_B = 0;
            }
            ushort R20 = (ushort)((*(ushort*)((byte*)Ptr(ref g_word_A29A09) + E->thbs_var_F) & 0xFF00) >> 8);
            if (E->thbs_var_02 != 0)
                R20 = (ushort)-R20;
            if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)R20 << 16) != 0)
            {
                E->thbs_var_04 = 1;
                E->thbs_var_05 = (ushort)(E->thbs_var_02 ^ 1);
                E->thbs_var_01 = 0;
                E->thbs_var_00 = 4;
                E->thbs_var_E = Low(Fn.ThinHoppingBlobs_Func15);
            }
        }
    }

    public static void ThinHoppingBlobs_Func9()  // 0xA29C71
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        ushort v2;
        if (E->thbs_var_02 != 0)
        {
            ushort thbs_var_B = E->thbs_var_B;
            if ((short)(thbs_var_B - E->thbs_var_06) >= 0)
                v2 = addr_kThinHoppingBlobs_Ilist_9A01;
            else if ((short)(thbs_var_B - E->thbs_var_07) >= 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99FB;
            else
                v2 = addr_kThinHoppingBlobs_Ilist_99F5;
        }
        else
        {
            ushort v1 = E->thbs_var_B;
            if ((short)(v1 - E->thbs_var_06) >= 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99E9;
            else if ((short)(v1 - E->thbs_var_07) >= 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99EF;
            else
                v2 = addr_kThinHoppingBlobs_Ilist_99F5;
        }
        sub_A29A6C(v2);
    }

    public static void ThinHoppingBlobs_Func10()  // 0xA29CBE
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        ushort v2;
        if (E->thbs_var_02 != 0)
        {
            ushort thbs_var_B = E->thbs_var_B;
            if ((short)(thbs_var_B - E->thbs_var_07) < 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99F5;
            else if ((short)(thbs_var_B - E->thbs_var_06) < 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99EF;
            else
                v2 = addr_kThinHoppingBlobs_Ilist_99E9;
        }
        else
        {
            ushort v1 = E->thbs_var_B;
            if ((short)(v1 - E->thbs_var_07) < 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99F5;
            else if ((short)(v1 - E->thbs_var_06) < 0)
                v2 = addr_kThinHoppingBlobs_Ilist_99FB;
            else
                v2 = addr_kThinHoppingBlobs_Ilist_9A01;
        }
        sub_A29A6C(v2);
    }

    public static void ThinHoppingBlobs_Func11()  // 0xA29D0B
    {
        ThinHoppingBlobs_Func8();
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        if (E->thbs_var_04 != 0 || E->thbs_var_01 == 0)
        {
            E->thbs_var_01 = 0;
            sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99D5);
        }
    }

    public static void ThinHoppingBlobs_Func12()  // 0xA29D2B
    {
        ThinHoppingBlobs_Func8();
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        if (E->thbs_var_04 != 0 || E->thbs_var_01 == 0)
        {
            E->thbs_var_01 = 0;
            sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99C1);
        }
    }

    public static void ThinHoppingBlobs_Func13()  // 0xA29D4B
    {
        ThinHoppingBlobs_Func8();
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        if (E->thbs_var_04 != 0 || E->thbs_var_01 == 0)
        {
            E->thbs_var_01 = 0;
            sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99AD);
        }
    }

    public static void ThinHoppingBlobs_Func14()  // 0xA29D6B
    {
        ThinHoppingBlobs_Func8();
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        if (E->thbs_var_04 == 0)
        {
            if (E->thbs_var_01 != 0)
                return;
            E->thbs_var_00 = 0;
            E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func6);
        }
        E->thbs_var_01 = 0;
        sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99D5);
    }

    public static void ThinHoppingBlobs_Func15()  // 0xA29D98
    {
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        ushort thbs_var_F = E->thbs_var_F;
        ushort R20 = (ushort)((*(ushort*)((byte*)Ptr(ref g_word_A29A0B) + thbs_var_F) & 0xFF00) >> 8);
        ushort R18 = (ushort)(*((byte*)Ptr(ref g_word_A29A0B) + thbs_var_F) << 8);
        if (Enemy_MoveDown(cur_enemy_index, (int)((uint)R20 << 16 | R18)) != 0)
        {
            ushort R28 = ThinHoppingBlobs_Func4();
            E->thbs_var_00 = (ushort)((R28 & 1) + 5);
            E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func6);
        }
    }

    public static void ThinHoppingBlobs_Func16()  // 0xA29DCD
    {
        ThinHoppingBlobs_Func8();
        Enemy_ThinHoppingBlobs* E = Get_ThinHoppingBlobs(cur_enemy_index);
        if (E->thbs_var_01 == 0)
        {
            E->thbs_var_01 = 0;
            E->thbs_var_00 = 3;
            E->thbs_var_D = Low(Fn.ThinHoppingBlobs_Func6);
            sub_A29A6C(addr_kThinHoppingBlobs_Ilist_99D5);
        }
    }

    public static ushort* SpikeShootingPlant_Instr_9F2A(ushort k, ushort* jp)  // 0xA29F2A
    {
        QueueSfx2_Max6(Code(0xA29F2C, 0x34));
        return jp;
    }

    public static void SpikeShootingPlant_Init()  // 0xA29F48
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        if ((byte)(E->sspt_parameter_1 >> 8) != 0)
            SpikeShootingPlant_5();
        else
            SpikeShootingPlant_7();
        ushort sspt_parameter_1_low = (byte)E->sspt_parameter_1;
        E->sspt_var_E = sspt_parameter_1_low;
        E->sspt_var_F = g_off_A29F42[sspt_parameter_1_low];
        int v2 = (byte)E->sspt_parameter_2;
        E->sspt_var_01 = (ushort)(g_word_A29F36[v2] + E->@base.x_pos);
        E->sspt_var_00 = (ushort)(E->@base.x_pos - g_word_A29F36[v2]);
        int v3 = 8 * (byte)(E->sspt_parameter_2 >> 8) >> 1;
        E->sspt_var_B = kCommonEnemySpeeds_Linear[v3];
        E->sspt_var_A = kCommonEnemySpeeds_Linear[v3 + 1];
        E->sspt_var_D = kCommonEnemySpeeds_Linear[v3 + 2];
        E->sspt_var_C = kCommonEnemySpeeds_Linear[v3 + 3];
    }

    public static void SpikeShootingPlant_Main()  // 0xA29FB3
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->sspt_var_F | 0xA20000));
    }

    public static void SpikeShootingPlant_2(ushort k)  // 0xA29FBA
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->sspt_var_D << 16 | E->sspt_var_C);
        if ((short)(E->@base.x_pos - E->sspt_var_00) < 0)
        {
            E->sspt_var_F = Low(Fn.SpikeShootingPlant_3);
            E->sspt_var_E = 1;
        }
        SpikeShootingPlant_4();
    }

    public static void SpikeShootingPlant_3(ushort k)  // 0xA29FEC
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->sspt_var_B << 16 | E->sspt_var_A);
        if ((short)(E->@base.x_pos - E->sspt_var_01) >= 0)
        {
            E->sspt_var_F = Low(Fn.SpikeShootingPlant_2);
            E->sspt_var_E = 0;
        }
        SpikeShootingPlant_4();
    }

    public static void SpikeShootingPlant_4()  // 0xA2A01C
    {
        NextRandom();
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        if (Sign16((byte)((byte)E->@base.frame_counter + random_number) - Code(0xA2A02D, 3)))
        {
            E->sspt_var_F = Low(Fn.nullsub_182);
            if ((byte)(E->sspt_parameter_1 >> 8) != 0)
                SpikeShootingPlant_6();
            else
                SpikeShootingPlant_8();
        }
    }

    public static void SpikeShootingPlant_5()  // 0xA2A049
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        E->@base.current_instruction = addr_kSpikeShootingPlant_Ilist_9E8A;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void SpikeShootingPlant_6()  // 0xA2A05C
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        E->@base.current_instruction = addr_kSpikeShootingPlant_Ilist_9EB0;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void SpikeShootingPlant_7()  // 0xA2A06F
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        E->@base.current_instruction = addr_kSpikeShootingPlant_Ilist_9EDA;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void SpikeShootingPlant_8()  // 0xA2A082
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(cur_enemy_index);
        E->@base.current_instruction = addr_kSpikeShootingPlant_Ilist_9F00;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static ushort* SpikeShootingPlant_Instr_A095(ushort k, ushort* jp)  // 0xA2A095
    {
        Enemy_SpikeShootingPlant* E = Get_SpikeShootingPlant(k);
        E->sspt_var_F = Low(Fn.SpikeShootingPlant_2);
        if (E->sspt_var_E != 0)
            E->sspt_var_F = Low(Fn.SpikeShootingPlant_3);
        return jp;
    }

    public static ushort* SpikeShootingPlant_Instr_A0A7(ushort k, ushort* jp)  // 0xA2A0A7
    {
        SpawnEprojWithGfx(*jp, cur_enemy_index, addr_kEproj_SpikeShootingPlantSpikes);
        return jp + 1;
    }

    public static void MaridiaSpikeyShell_Init()
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        ushort mssl_parameter_1_low = (byte)E->mssl_parameter_1;
        E->mssl_var_E = mssl_parameter_1_low;
        off_A2A3D3[mssl_parameter_1_low & 1]();
        int v3 = 4 * (byte)E->mssl_parameter_2;
        E->mssl_var_B = kCommonEnemySpeeds_Linear[v3];
        E->mssl_var_A = kCommonEnemySpeeds_Linear[v3 + 1];
        E->mssl_var_D = kCommonEnemySpeeds_Linear[v3 + 2];
        E->mssl_var_C = kCommonEnemySpeeds_Linear[v3 + 3];
        int v4 = (byte)(E->mssl_parameter_2 >> 8);
        E->mssl_var_02 = (ushort)(g_word_A2A3DD[v4] + E->@base.x_pos);
        E->mssl_var_01 = (ushort)(E->@base.x_pos - g_word_A2A3DD[v4]);
        E->mssl_var_00 = g_word_A2A3ED[(byte)(E->mssl_parameter_1 >> 8)];
        E->mssl_var_F = 0;
        if (E->mssl_var_E == 2)
        {
            E->mssl_var_F = 16;
            E->@base.y_pos += 16;
        }
    }

    public static void MaridiaSpikeyShell_Main()  // 0xA2A47E
    {
        Enemy_MaridiaSpikeyShell* e = Get_MaridiaSpikeyShell(cur_enemy_index);
        off_A2A3D3[Within((short)e->mssl_var_E + 2, off_A2A3D3.Length)]();
    }

    public static void MaridiaSpikeyShell_1()  // 0xA2A48A
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        E->@base.current_instruction = addr_kMaridiaSpikeyShell_Ilist_A3AB;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void MaridiaSpikeyShell_2()  // 0xA2A49D
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        E->@base.current_instruction = addr_kMaridiaSpikeyShell_Ilist_A3BD;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void MaridiaSpikeyShell_3()  // 0xA2A4B0
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->mssl_var_D << 16 | E->mssl_var_C);
        if ((short)(E->@base.x_pos - E->mssl_var_01) < 0)
            --E->mssl_var_E;
        MaridiaSpikeyShell_8(cur_enemy_index);
    }

    public static void MaridiaSpikeyShell_4()  // 0xA2A4D9
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->mssl_var_B << 16 | E->mssl_var_A);
        if ((short)(E->@base.x_pos - E->mssl_var_02) >= 0)
            E->mssl_var_E = 0;
        MaridiaSpikeyShell_8(cur_enemy_index);
    }

    public static void MaridiaSpikeyShell_5()  // 0xA2A502
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        ushort v1 = (ushort)(E->mssl_var_00 - 1);
        E->mssl_var_00 = v1;
        if (v1 == 0)
            E->mssl_var_E = 4;
    }

    public static void MaridiaSpikeyShell_6()  // 0xA2A517
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        ++E->@base.y_pos;
        if (!Sign16(++E->mssl_var_F - 16))
        {
            E->mssl_var_E = 2;
            E->mssl_var_00 = g_word_A2A3ED[(byte)(E->mssl_parameter_1 >> 8)];
        }
    }

    public static void MaridiaSpikeyShell_7()  // 0xA2A53E
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        --E->@base.y_pos;
        if (E->mssl_var_F-- == 1)
            E->mssl_var_E = (ushort)((byte)(random_number >> 8) & 1);
    }

    public static void MaridiaSpikeyShell_8(ushort k)  // 0xA2A553
    {
        NextRandom();
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(k);
        if (Sign16((byte)((byte)E->@base.frame_counter + random_number) - 6))
            E->mssl_var_E = 3;
    }

    public static ushort* MaridiaSpikeyShell_Instr_A56D(ushort k, ushort* jp)  // 0xA2A56D
    {
        Get_MaridiaSpikeyShell(k)->mssl_var_E = 0;
        return jp;
    }

    public static ushort* MaridiaSpikeyShell_Instr_A571(ushort k, ushort* jp)  // 0xA2A571
    {
        Get_MaridiaSpikeyShell(k)->mssl_var_E = 1;
        return jp;
    }

    public static void MaridiaSpikeyShell_Shot()  // 0xA2A579
    {
        Enemy_MaridiaSpikeyShell* E = Get_MaridiaSpikeyShell(cur_enemy_index);
        if (Sign16(E->mssl_var_E - 1))
            Enemy_NormalShotAI_A2();
    }

    public static void GunshipTop_Init()  // 0xA2A644
    {
        Enemy_GunshipTop* E = Get_GunshipTop(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_Tangible;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.current_instruction = addr_kGunshipTop_Ilist_A616;
        E->@base.palette_index = 3584;
        if (game_state != 40 || demo_set != 0)
        {
            if (loading_game_state == kLoadingGameState_22_EscapingCeres)
            {
                E->@base.y_pos = (ushort)(samus_y_pos - 17);
                E->gtp_var_F = Low(Fn.GunshipTop_3);
            }
            else
            {
                ushort v3 = (ushort)(E->@base.y_pos - 25);
                E->@base.y_pos = v3;
                E->gtp_var_E = v3;
                E->gtp_var_F = Low(Fn.GunshipTop_8);
            }
        }
        else
        {
            samus_y_pos = 1138;
            ushort v5 = (ushort)(E->@base.y_pos - 25);
            E->@base.y_pos = v5;
            E->gtp_var_E = v5;
            E->gtp_var_F = Low(Fn.GunshipTop_14);
            Get_GunshipTop(0)->gtp_var_A = 144;
        }
        SpawnPalfxObject(addr_stru_8DE1C0);
        Get_GunshipTop(cur_enemy_index)->gtp_var_D = 1;
        Get_GunshipTop(0)->gtp_var_C = 0;
    }

    public static void GunshipBottom_Init()  // 0xA2A6D2
    {
        Enemy_GunshipBottom* E = Get_GunshipBottom(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_Tangible;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        if (E->gbm_parameter_2 != 0)
            E->@base.current_instruction = addr_kGunshipTop_Ilist_A60E;
        else
            E->@base.current_instruction = addr_kGunshipTop_Ilist_A61C;
        int v2 = cur_enemy_index >> 1;
        E->@base.vram_tiles_index = enemy_drawing_queue[v2 + 106];
        E->@base.palette_index = 3584;
        if (E->gbm_parameter_2 != 0)
        {
            E->@base.y_pos = (ushort)(enemy_drawing_queue[v2 + 61] - 1);
            if (game_state == kPose_28_FaceL_Crouch && demo_set == 0)
            {
                E->@base.instruction_timer = 1;
                E->@base.current_instruction = addr_kGunshipTop_Ilist_A5BE;
            }
        }
        else if (loading_game_state == kGameState_34_CeresGoesBoom)
            E->@base.y_pos = (ushort)(samus_y_pos + 23);
        else
        {
            E->@base.y_pos += 15;
            E->gbm_var_D = 71;
        }
        E->gbm_var_F = Low(Fn.nullsub_187);
    }

    public static void GunshipTop_Main()  // 0xA2A759
    {
        Enemy_GunshipTop* E1 = Get_GunshipTop(cur_enemy_index + 64);
        bool v2 = E1->gtp_var_D == 1;
        bool v3 = (--E1->gtp_var_D & 0x8000) != 0;
        if (v2 || v3)
        {
            QueueSfx2_Max6(0x4D);
            E1->gtp_var_D = 70;
        }
        Enemy_GunshipTop* E0 = Get_GunshipTop(cur_enemy_index);
        if (!Sign16(E0->gtp_var_F + 0x56BE) && Sign16(E0->gtp_var_F + 0x53E5))
            GunshipTop_1(cur_enemy_index);
        CallEnemyPreInstr((uint)(E0->gtp_var_F | 0xA20000));
    }

    public static void GunshipTop_1(ushort k)  // 0xA2A784
    {
        Enemy_GunshipTop* E0 = Get_GunshipTop(k);
        bool v3 = E0->gtp_var_D == 1;
        bool v4 = (--E0->gtp_var_D & 0x8000) != 0;
        if (v3 || v4)
        {
            ushort v5 = (ushort)(2 * E0->gtp_var_C);
            E0->gtp_var_D = g_byte_A2A7CF[v5];
            ushort v6 = (ushort)(sbyte)g_byte_A2A7CF[v5 + 1];
            E0->@base.y_pos += v6;
            Enemy_GunshipTop* E1 = Get_GunshipTop(k + 64);
            E1->@base.y_pos += v6;
            Enemy_GunshipTop* E2 = Get_GunshipTop(k + 128);
            E2->@base.y_pos += v6;
            E0->gtp_var_C = (ushort)(E0->gtp_var_C + 1 & 3);
        }
    }

    public static void GunshipTop_3(ushort k)  // 0xA2A80C
    {
        Enemy_GunshipTop* E = Get_GunshipTop(k);
        if (Sign16(E->@base.y_pos - Code(0xA2A80F, 768)))
        {
            AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), 0x48000);
            Enemy_GunshipTop* v3 = Get_GunshipTop(k + 128);
            AddToHiLo(&v3->@base.y_pos, &v3->@base.y_subpos, 0x48000);
            Enemy_GunshipTop* v5 = Get_GunshipTop(k + 64);
            AddToHiLo(&v5->@base.y_pos, &v5->@base.y_subpos, 0x48000);
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0x48000);
        }
        else
        {
            AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), 0x28000);
            Enemy_GunshipTop* v8 = Get_GunshipTop(k + 128);
            AddToHiLo(&v8->@base.y_pos, &v8->@base.y_subpos, 0x28000);
            Enemy_GunshipTop* v10 = Get_GunshipTop(k + 64);
            AddToHiLo(&v10->@base.y_pos, &v10->@base.y_subpos, 0x28000);
            AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0x28000);
            if (!Sign16(E->@base.y_pos - Code(0xA2A8AD, 1119)))
            {
                E->@base.y_pos = Code(0xA2A8B2, 1119);
                v10->@base.y_pos = 1159;
                v8->@base.y_pos = (ushort)(E->@base.y_pos - 1);
                E->gtp_var_F = Low(Fn.GunshipTop_4);
                E->gtp_var_E = 0;
            }
        }
    }

    public static void GunshipTop_4(ushort k)  // 0xA2A8D0
    {
        int v2;
        ushort v5;
        Enemy_GunshipTop* GunshipTop = Get_GunshipTop(k);
        v2 = GunshipTop->gtp_var_E;
        samus_y_pos += g_word_A2A622[v2];
        Enemy_GunshipTop* v3 = Get_GunshipTop(k + 128);
        v3->@base.y_pos += g_word_A2A622[v2];
        Enemy_GunshipTop* v4 = Get_GunshipTop(k + 64);
        v4->@base.y_pos += g_word_A2A622[v2];
        GunshipTop->@base.y_pos += g_word_A2A622[v2];
        v5 = (ushort)(GunshipTop->gtp_var_E + 1);
        GunshipTop->gtp_var_E = v5;
        if (!Sign16(v5 - 17))
        {
            GunshipTop->gtp_var_F = Low(Fn.GunshipTop_5);
            GunshipTop->gtp_var_E = GunshipTop->@base.y_pos;
            GunshipTop->gtp_var_D = 1;
            Enemy_GunshipTop* v6 = Get_GunshipTop(0);
            v6->gtp_var_C = 0;
            samus_x_pos = (ushort)(GunshipTop->@base.x_pos + 1);
            samus_prev_x_pos = samus_x_pos;
            Enemy_GunshipTop* v7 = Get_GunshipTop(k + 128);
            v7->@base.instruction_timer = 1;
            v7->@base.current_instruction = addr_kGunshipTop_Ilist_A5BE;
            v6->gtp_var_A = 144;
            QueueSfx3_Max6(0x14);
        }
    }

    public static void GunshipTop_5(ushort k)  // 0xA2A942
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_6);
    }

    public static void GunshipTop_6(ushort k)  // 0xA2A950
    {
        Enemy_GunshipTop* E = Get_GunshipTop(k);
        ushort r18 = (ushort)(E->gtp_var_E - 30);
        if (Sign16(--samus_y_pos - r18))
        {
            E->gtp_var_F = Low(Fn.GunshipTop_7);
            Enemy_GunshipTop* E2 = Get_GunshipTop(k + 128);
            E2->@base.instruction_timer = 1;
            E2->@base.current_instruction = addr_kGunshipTop_Ilist_A5EE;
            Get_GunshipTop(0)->gtp_var_A = 144;
            QueueSfx3_Max6(0x15);
        }
    }

    public static void GunshipTop_7(ushort k)  // 0xA2A987
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_8);
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
            loading_game_state = kLoadingGameState_5_Main;
            *(ushort*)used_save_stations_and_elevators |= 1;
            load_station_index = 0;
            SaveToSram(selected_save_slot);
        }
    }

    public static void GunshipTop_8(ushort k)  // 0xA2A9BD
    {
        if (game_state == 8 && frame_handler_alfa == Low(Fn.Samus_FrameHandlerAlfa_Func11))
        {
            Enemy_GunshipTop* E = Get_GunshipTop(k);
            if ((short)(E->@base.x_pos - 8 - samus_x_pos) < 0 && (short)(E->@base.x_pos + 8 - samus_x_pos) >= 0 && (short)(E->@base.y_pos - 64 - samus_y_pos) < 0 && (short)(E->@base.y_pos - samus_y_pos) >= 0 && samus_movement_type == 0 && (joypad1_newkeys & kButton_Down) != 0)
            {
                E->gtp_var_F = Low(Fn.GunshipTop_9);
                if (samus_x_pos != 1152)
                {
                    samus_x_pos = E->@base.x_pos;
                    samus_prev_x_pos = samus_x_pos;
                }
                MakeSamusFaceForward();
                CallSomeSamusCode(0x1A);
                elevator_status = 0;
                ushort v3 = (ushort)(E->@base.y_pos - 1);
                Enemy_GunshipTop* E2 = Get_GunshipTop(k + 128);
                E2->@base.y_pos = v3;
                E2->@base.instruction_timer = 1;
                E2->@base.current_instruction = addr_kGunshipTop_Ilist_A5BE;
                Get_GunshipTop(0)->gtp_var_A = Code(0xA2AA41, 144);
                QueueSfx3_Max6(0x14);
            }
        }
    }

    public static void GunshipTop_9(ushort k)  // 0xA2AA4F
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_10);
    }

    public static void GunshipTop_10(ushort k)  // 0xA2AA5D
    {
        Enemy_GunshipTop* E = Get_GunshipTop(k);
        ushort r18 = (ushort)(E->gtp_var_E + 18);
        samus_y_pos += Code(0xA2AA6A, 2);
        if (!Sign16(samus_y_pos - r18))
        {
            E->gtp_var_F = Low(Fn.GunshipTop_11);
            Enemy_GunshipTop* E2 = Get_GunshipTop(k + 128);
            E2->@base.instruction_timer = 1;
            E2->@base.current_instruction = addr_kGunshipTop_Ilist_A5EE;
            Get_GunshipTop(0)->gtp_var_A = 144;
            QueueSfx3_Max6(0x15);
        }
    }

    public static void GunshipTop_11(ushort k)  // 0xA2AA94
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_12);
    }

    public static void GunshipTop_12(ushort k)  // 0xA2AAA2
    {
        if (CheckEventHappened(0xE) != 0)
        {
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_17);
            Enemy_GunshipTop* E = Get_GunshipTop(k + 64);
            E->gtp_var_F = 0;
            E->gtp_var_E = 0;
            substate = 0;
            suit_pickup_light_beam_pos = 0;
            *(ushort*)Ptr(ref suit_pickup_color_math_R) = 0;
            *(ushort*)Ptr(ref suit_pickup_color_math_B) = 0;
            CallSomeSamusCode(0xA);
        }
        else
        {
            Samus_RestoreHealth(2);
            Samus_RestoreMissiles(2);
            Samus_RestoreSuperMissiles(2);
            Samus_RestorePowerBombs(2);
            if ((short)(samus_reserve_health - samus_max_reserve_health) >= 0 && (short)(samus_health - samus_max_health) >= 0 && (short)(samus_missiles - samus_max_missiles) >= 0 && (short)(samus_super_missiles - samus_max_super_missiles) >= 0 && (short)(samus_power_bombs - samus_max_power_bombs) >= 0)
                Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_13);
        }
    }

    public static void GunshipTop_13(ushort k)  // 0xA2AB1F
    {
        int rv = DisplayMessageBox_Poll(0x1c);
        if (rv < 0)
            return;
        if (rv != 2)
        {
            *(ushort*)used_save_stations_and_elevators |= 1;
            load_station_index = 0;
            SaveToSram(selected_save_slot);
        }
        Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_14);
        Enemy_GunshipTop* E = Get_GunshipTop(k + 128);
        E->@base.instruction_timer = 1;
        E->@base.current_instruction = addr_kGunshipTop_Ilist_A5BE;
        Get_GunshipTop(0)->gtp_var_A = Code(0xA2AB52, 144);
        QueueSfx3_Max6(0x14);
    }

    public static void GunshipTop_14(ushort k)  // 0xA2AB60
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_15);
    }

    public static void GunshipTop_15(ushort k)  // 0xA2AB6E
    {
        Enemy_GunshipTop* E = Get_GunshipTop(k);
        ushort r18 = (ushort)(E->gtp_var_E - 30);
        samus_y_pos -= Code(0xA2AB7B, 2);
        if (Sign16(samus_y_pos - r18))
        {
            E->gtp_var_F = Low(Fn.GunshipTop_16);
            Enemy_GunshipTop* E2 = Get_GunshipTop(k + 128);
            E2->@base.instruction_timer = 1;
            E2->@base.current_instruction = addr_kGunshipTop_Ilist_A5EE;
            Get_GunshipTop(0)->gtp_var_A = Code(0xA2AB97, 144);
            QueueSfx3_Max6(0x15);
        }
    }

    public static void GunshipTop_16(ushort k)  // 0xA2ABA5
    {
        Enemy_GunshipTop* E = Get_GunshipTop(0);
        bool v2 = E->gtp_var_A == 1;
        bool v3 = (--E->gtp_var_A & 0x8000) != 0;
        if (v2 || v3)
        {
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_8);
            if (Sign16(game_state - kGameState_40_TransitionToDemo))
            {
                frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
                frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
            }
        }
    }

    public static void GunshipTop_17(ushort k)  // 0xA2ABC7
    {
        ushort v1 = substate;
        ushort v2 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 1024;
        v2 += 2;
        int v3 = v1 >> 1;
        gVramWriteEntry(v2)->size = g_word_A2AC07[v3];
        v2 += 2;
        Lo(ref gVramWriteEntry(v2++)->size) = 148;
        gVramWriteEntry(v2)->size = g_word_A2AC11[v3];
        vram_write_queue_tail = (ushort)(v2 + 2);
        substate += 2;
        if (!Sign16(substate - 10))
        {
            Get_GunshipTop(k)->gtp_var_F = Low(Fn.GunshipTop_18);
            substate = 0;
        }
    }

    public static void GunshipTop_18(ushort k)  // 0xA2AC1B
    {
        short v5;
        Enemy_GunshipTop* E1 = Get_GunshipTop(k + 64);
        ushort gtp_var_E = E1->gtp_var_E;
        if (Sign16(gtp_var_E - 64))
        {
            ushort v3;
            if ((gtp_var_E & 1) != 0)
                v3 = (ushort)(samus_y_pos + 1);
            else
                v3 = (ushort)(samus_y_pos - 1);
            samus_y_pos = v3;
            samus_prev_y_pos = v3;
        }
        else
        {
            ushort v4;
            if ((gtp_var_E & 1) != 0)
                v4 = (ushort)(samus_y_pos + 2);
            else
                v4 = (ushort)(samus_y_pos - 2);
            samus_y_pos = v4;
            samus_prev_y_pos = v4;
        }
        v5 = (short)(samus_y_pos - 17);
        Enemy_GunshipTop* E0 = Get_GunshipTop(k);
        E0->@base.y_pos = (ushort)(samus_y_pos - 17);
        Get_GunshipTop(k + 128)->@base.y_pos = (ushort)(v5 - 1);
        E1->@base.y_pos = (ushort)(samus_y_pos + 23);
        ushort v7 = (ushort)(E1->gtp_var_E + 1);
        E1->gtp_var_E = v7;
        if (Sign16(v7 - 128))
        {
            if (v7 == 64)
            {
                SpawnEprojWithRoomGfx(addr_stru_86A379, 0);
                SpawnEprojWithRoomGfx(addr_stru_86A379, 2);
                SpawnEprojWithRoomGfx(addr_stru_86A379, 4);
                SpawnEprojWithRoomGfx(addr_stru_86A379, 6);
                SpawnEprojWithRoomGfx(addr_stru_86A379, 8);
                SpawnEprojWithRoomGfx(addr_stru_86A379, 0xA);
            }
        }
        else
        {
            E0->gtp_var_F = Low(Fn.GunshipTop_19);
            Get_GunshipTop(0)->gtp_var_A = 0;
        }
    }

    public static void GunshipTop_19(ushort k)  // 0xA2ACD7
    {
        short v1;
        samus_y_pos -= 2;
        v1 = (short)(samus_y_pos - 17);
        Enemy_GunshipTop* E0 = Get_GunshipTop(k);
        E0->@base.y_pos = (ushort)(samus_y_pos - 17);
        Get_GunshipTop(k + 128)->@base.y_pos = (ushort)(v1 - 1);
        Enemy_GunshipTop* E1 = Get_GunshipTop(k + 64);
        E1->@base.y_pos = (ushort)(samus_y_pos + 23);
        if (Sign16(E0->@base.y_pos - 896))
        {
            E0->gtp_var_F = Low(Fn.GunshipTop_20);
            E1->gtp_var_F = 512;
        }
    }

    public static void GunshipTop_20(ushort k)  // 0xA2AD0E
    {
        GunshipTop_21(k);
        Enemy_GunshipTop* E = Get_GunshipTop(k);
        if (Sign16(E->@base.y_pos - 256))
        {
            E->gtp_var_F = Low(Fn.GunshipTop_21);
            game_state = 38;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
        }
    }

    public static void GunshipTop_21(ushort k)  // 0xA2AD2D
    {
        Enemy_GunshipTop* E = Get_GunshipTop(k + 64);
        ushort v3 = (ushort)(E->gtp_var_F + 64);
        E->gtp_var_F = v3;
        if (!Sign16((v3 & 0xFF00) - 2560))
            E->gtp_var_F = 2304;
        uint v6 = ((uint)samus_y_pos << 16 | samus_y_subpos) - ((uint)(E->gtp_var_F >> 8) << 16 | (ushort)(E->gtp_var_F << 8));
        samus_y_subpos = (ushort)v6;
        samus_y_pos = (ushort)(v6 >> 16);
        ushort v5 = (ushort)(samus_y_pos - 17);
        Get_GunshipTop(k)->@base.y_pos = v5;
        Get_GunshipTop(k + 128)->@base.y_pos = (ushort)(v5 - 1);
        E->@base.y_pos = (ushort)(samus_y_pos + 23);
    }

    public static void Flies_Init()  // 0xA2B06B
    {
        Enemy_Flies* E = Get_Flies(cur_enemy_index);
        E->flies_var_E = 0;
        E->flies_var_F = Low(Fn.Flies_4);
        E->@base.current_instruction = addr_kFlies_Ilist_B013;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
        E->@base.instruction_timer = 1;
        E->@base.spritemap_pointer = addr_kSpritemap_Nothing_A2;
    }

    public static bool CarryAdd16(ushort* rv, ushort v)
    {
        int i = *rv + v;
        *rv = (ushort)i;
        return i >> 16 != 0;
    }

    public static void Flies_1(ushort k)  // 0xA2B090
    {
        Enemy_Flies* E = Get_Flies(k);
        int v2 = E->flies_var_E >> 1;
        bool carry = CarryAdd16(&E->@base.x_subpos, (ushort)((byte)kSinCosTable8bit_Sext[v2 + 64] << 8));
        E->@base.x_pos += (ushort)((sbyte)(byte)((ushort)kSinCosTable8bit_Sext[v2 + 64] >> 8) + (carry ? 1 : 0));
        carry = CarryAdd16(&E->@base.y_subpos, (ushort)((byte)kSinCosTable8bit_Sext[v2] << 8));
        E->@base.y_pos += (ushort)((sbyte)(byte)((ushort)kSinCosTable8bit_Sext[v2] >> 8) + (carry ? 1 : 0));
    }

    public static ushort Flies_2(ushort k)  // 0xA2B0DC
    {
        Enemy_Flies* E = Get_Flies(k);
        bool carry = CarryAdd16(&E->@base.x_subpos, (ushort)((byte)E->flies_var_B << 8));
        E->@base.x_pos += (ushort)((sbyte)(byte)(E->flies_var_B >> 8) + (carry ? 1 : 0));
        carry = CarryAdd16(&E->@base.y_subpos, (ushort)((byte)E->flies_var_C << 8));
        ushort result = (ushort)(E->@base.y_pos + (sbyte)(byte)(E->flies_var_C >> 8) + (carry ? 1 : 0));
        E->@base.y_pos = result;
        return result;
    }

    public static void Flies_Main()  // 0xA2B11F
    {
        NextRandom();
        Enemy_Flies* E = Get_Flies(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->flies_var_F | 0xA20000));
    }

    public static void Flies_3(ushort k)  // 0xA2B129
    {
        int v1 = CalculateAngleOfSamusFromEnemy(k);
        Enemy_Flies* E = Get_Flies(k);
        E->flies_var_B = (ushort)(2 * kSinCosTable8bit_Sext[v1 + 64]);
        E->flies_var_C = (ushort)(4 * kSinCosTable8bit_Sext[v1]);
        E->flies_var_D = samus_y_pos;
        E->flies_var_F = Low(Fn.Flies_6);
    }

    public static void Flies_4(ushort k)  // 0xA2B14E
    {
        Enemy_Flies* E = Get_Flies(k);
        ushort flies_var_A = E->flies_var_A;
        if (flies_var_A != 0)
            E->flies_var_A = (ushort)(flies_var_A - 1);
        else if ((CompareDistToSamus_X(k, 0x70) & 1) == 0)
        {
            Flies_3(k);
            return;
        }
        Flies_1(k);
        bool v3 = (E->flies_var_E + 32 & 0x1FF) == 0;
        E->flies_var_E = (ushort)(E->flies_var_E + 32 & 0x1FF);
        if (v3)
            E->flies_var_F = Low(Fn.Flies_5);
    }

    public static void Flies_5(ushort k)  // 0xA2B17C
    {
        Enemy_Flies* E = Get_Flies(k);
        ushort flies_var_A = E->flies_var_A;
        if (flies_var_A != 0)
            E->flies_var_A = (ushort)(flies_var_A - 1);
        else if ((CompareDistToSamus_X(k, 0x70) & 1) == 0)
        {
            Flies_3(k);
            return;
        }
        Flies_1(k);
        bool v3 = (E->flies_var_E - 32 & 0x1FF) == 0;
        E->flies_var_E = (ushort)(E->flies_var_E - 32 & 0x1FF);
        if (v3)
            E->flies_var_F = Low(Fn.Flies_4);
    }

    public static void Flies_6(ushort k)  // 0xA2B1AA
    {
        ushort v1 = 0;
        Enemy_Flies* E = null;
        v1 = Flies_2(k);
        E = Get_Flies(k);
        ++E->flies_var_A;
        if ((E->flies_var_C & 0x8000) == 0)
        {
            if (v1 < E->flies_var_D)
                return;
            goto LABEL_5;
        }
        if (!(v1 < E->flies_var_D))
            goto end_1;
        LABEL_5:
        E->flies_var_C = (ushort)-E->flies_var_C;
        E->flies_var_F = Low(Fn.Flies_7);
        end_1:
        ;
    }

    public static void Flies_7(ushort k)  // 0xA2B1D2
    {
        Flies_2(k);
        Enemy_Flies* E = Get_Flies(k);
        if ((--E->flies_var_A & 0x8000) != 0)
        {
            E->flies_var_A = 24;
            E->flies_var_F = Low(Fn.Flies_4);
        }
    }

    public static void NorfairErraticFireball_Init()  // 0xA2B3E0
    {
        Enemy_NorfairErraticFireball* E = Get_NorfairErraticFireball(cur_enemy_index);
        Point32 pt = ConvertAngleToXy(E->nefl_parameter_1, (byte)E->nefl_parameter_2);
        E->nefl_var_C = (ushort)(pt.x >> 16);
        E->nefl_var_D = (ushort)pt.x;
        E->nefl_var_E = (ushort)(pt.y >> 16);
        E->nefl_var_F = (ushort)pt.y;
        E->@base.current_instruction = addr_kNorfairErraticFireball_Ilist_B2DC;
    }

    public static void NorfairErraticFireball_Main()  // 0xA2B40F
    {
        Enemy_NorfairErraticFireball* E = Get_NorfairErraticFireball(cur_enemy_index);
        Point32 pt = ConvertAngleToXy(E->nefl_parameter_1, (byte)E->nefl_parameter_2);
        E->nefl_var_C = (ushort)(pt.x >> 16);
        E->nefl_var_D = (ushort)pt.x;
        E->nefl_var_E = (ushort)(pt.y >> 16);
        E->nefl_var_F = (ushort)pt.y;
        if ((E->nefl_parameter_1 + 64 & 0x80) == 0)
        {
            E->nefl_var_C = (ushort)~E->nefl_var_C;
            E->nefl_var_D = (ushort)-E->nefl_var_D;
        }
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->nefl_var_C << 16 | E->nefl_var_D)) != 0)
            E->nefl_parameter_1 ^= 0x40;
        else
        {
            if ((E->nefl_parameter_1 + 128 & 0x80) == 0)
            {
                E->nefl_var_E = (ushort)~E->nefl_var_E;
                E->nefl_var_F = (ushort)-E->nefl_var_F;
            }
            if (Enemy_MoveDown(cur_enemy_index, (int)((uint)E->nefl_var_E << 16 | E->nefl_var_F)) != 0)
                E->nefl_parameter_1 ^= 0xC0;
        }
    }

    public static void LavaquakeRocks_Init()  // 0xA2B570
    {
        Enemy_LavaquakeRocks* E = Get_LavaquakeRocks(cur_enemy_index);
        E->@base.current_instruction = addr_kNorfairErraticFireball_Ilist_B51A;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->lrs_var_A = Low(Fn.LavaquakeRocks_1);
        random_number = 17;
    }

    public static void CallLavaQuakeRocksFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.LavaquakeRocks_1: LavaquakeRocks_1(); return;
            case Fn.LavaquakeRocks_2: LavaquakeRocks_2(); return;
            case Fn.LavaquakeRocks_3: LavaquakeRocks_3(); return;
            default: Unreachable(); break;
        }
    }

    public static void LavaquakeRocks_Main()  // 0xA2B58F
    {
        Enemy_LavaquakeRocks* E = Get_LavaquakeRocks(cur_enemy_index);
        CallLavaQuakeRocksFunc((uint)(E->lrs_var_A | 0xA20000));
    }

    public static void LavaquakeRocks_1()  // 0xA2B596
    {
        if (IsSamusWithinEnemy_X(cur_enemy_index, 0x40) != 0)
            if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x40) != 0)
                Get_LavaquakeRocks(cur_enemy_index)->lrs_var_A = Low(Fn.LavaquakeRocks_2);
    }

    public static void LavaquakeRocks_2()  // 0xA2B5B2
    {
        eproj_unk1995 = g_word_A2B550[(NextRandom() & 0x1E) >> 1];
        int v1 = (NextRandom() & 0x1E) >> 1;
        SpawnEprojWithGfx(g_word_A2B530[v1], cur_enemy_index, addr_stru_86BD5A);
        Enemy_LavaquakeRocks* E = Get_LavaquakeRocks(cur_enemy_index);
        E->lrs_var_A = Low(Fn.LavaquakeRocks_3);
        E->lrs_var_B = g_word_A2B520[(ushort)(NextRandom() & 0xE) >> 1];
    }

    public static void LavaquakeRocks_3()  // 0xA2B5EA
    {
        Enemy_LavaquakeRocks* E = Get_LavaquakeRocks(cur_enemy_index);
        if ((--E->lrs_var_B & 0x8000) != 0)
            E->lrs_var_A = Low(Fn.LavaquakeRocks_1);
    }

    public static void Rinka_Init()  // 0xA2B602
    {
        Enemy_Rinka* E = Get_Rinka(cur_enemy_index);
        if (E->rinka_parameter_1 != 0)
        {
            Rinka_1(cur_enemy_index);
            E->@base.properties = (ushort)(E->@base.properties & ~(kEnemyProps_RespawnIfKilled | kEnemyProps_DisableSamusColl | kEnemyProps_ProcessedOffscreen | kEnemyProps_Tangible) | 0x2C00);
        }
        else
            E->@base.properties = (ushort)(E->@base.properties & ~(kEnemyProps_RespawnIfKilled | kEnemyProps_DisableSamusColl | kEnemyProps_ProcessedOffscreen | kEnemyProps_Tangible) | 0x6400);
        E->@base.palette_index = 1024;
        Rinka_Init3(cur_enemy_index);
    }

    public static void Rinka_Init2(ushort k)  // 0xA2B63E
    {
        EnemySpawnData* v2;
        Enemy_Rinka* E = Get_Rinka(k);
        if (E->rinka_parameter_1 != 0)
            Rinka_1(k);
        v2 = gEnemySpawnData(k);
        E->@base.x_pos = v2->x_pos;
        E->@base.y_pos = v2->y_pos;
        Rinka_Init3(k);
    }

    public static void Rinka_Init3(ushort k)  // 0xA2B654
    {
        Enemy_Rinka* E = Get_Rinka(k);
        E->rinka_var_A = Low(Fn.Rinka_5);
        E->rinka_var_F = Code(0xA2B65A, 26);
        E->rinka_var_B = 0;
        E->rinka_var_C = 0;
        if (E->rinka_parameter_1 != 0)
        {
            if (Get_Rinka(0)->rinka_var_1D != 0)
                E->@base.properties |= kEnemyProps_Deleted;
            else
            {
                E->@base.current_instruction = addr_kRinka_Ilist_BA0C;
                E->@base.instruction_timer = 1;
                E->@base.timer = 0;
            }
        }
        else
        {
            E->@base.current_instruction = addr_kRinka_Ilist_B9E0;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Rinka_1(ushort k)  // 0xA2B69B
    {
        ushort v2;
        EnemySpawnData* ES = gEnemySpawnData(k);
        if (Rinka_10(ES->x_pos, ES->y_pos) || After(v2 = Rinka_2(k), gRam8000_Default(v2)[31].var_3F & 1) != 0)
        {
            ushort v3 = 0;
            do
            {
                int v4 = v3 >> 1;
                ushort x = g_word_A2B75B[v4];
                ushort y = g_word_A2B75B[v4 + 1];
                if (!Rinka_10(x, y) && (gRam8000_Default(g_word_A2B75B[v4 + 2])[31].var_3F & 1) == 0)
                {
                    Enemy_Rinka* E_2 = Get_Rinka(k);
                    ES->x_pos = x;
                    E_2->@base.x_pos = x;
                    ES->y_pos = y;
                    E_2->@base.y_pos = y;
                    ushort v9 = g_word_A2B75B[(v3 >> 1) + 2];
                    gRam8000_Default(v9)[31].var_3F = 0xffff;
                    E_2->rinka_var_D = v9;
                    return;
                }
                v3 += 6;
            }
            while ((short)(v3 - 66) < 0);
            ushort v10 = 0;
            while ((gRam8000_Default(g_word_A2B75B[(v10 >> 1) + 2])[31].var_3F & 1) != 0)
            {
                v10 += 6;
                if ((short)(v10 - 66) >= 0)
                    return;
            }
            int v11 = v10 >> 1;
            ushort v12 = g_word_A2B75B[v11];
            ES->x_pos = v12;
            Enemy_Rinka* E = Get_Rinka(k);
            E->@base.x_pos = v12;
            ushort v15 = g_word_A2B75B[v11 + 1];
            ES->y_pos = v15;
            E->@base.y_pos = v15;
            ushort v16 = g_word_A2B75B[v11 + 2];
            E->rinka_var_D = v16;
            gRam8000_Default(v16)[31].var_3F = 0xffff;
        }
        else
        {
            Get_Rinka(k)->rinka_var_D = v2;
            gRam8000_Default(v2)[31].var_3F = 0xffff;
        }
    }

    public static ushort Rinka_2(ushort k)  // 0xA2B79D
    {
        EnemySpawnData* v3;
        ushort v1 = 0;
        while (true)
        {
            int v2 = v1 >> 1;
            v3 = gEnemySpawnData(k);
            if (g_word_A2B75B[v2] == v3->x_pos && g_word_A2B75B[v2 + 1] == v3->y_pos)
                break;
            v1 += 6;
            if (!Sign16(v1 - 66))
            {
                v1 = 0;
                return g_word_A2B75B[(v1 >> 1) + 2];
            }
        }
        return g_word_A2B75B[(v1 >> 1) + 2];
    }

    public static void CallRinkaFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Rinka_3: Rinka_3(k); return;
            case Fn.Rinka_4: Rinka_4(k); return;
            case Fn.Rinka_5: Rinka_5(k); return;
            case Fn.Rinka_B85B: Rinka_B85B(k); return;
            default: Unreachable(); break;
        }
    }

    public static void Rinka_Main()  // 0xA2B7C4
    {
        ushort v2;
        Enemy_Rinka* E = Get_Rinka(cur_enemy_index);
        if (E->rinka_parameter_1 != 0 && Get_Rinka(0)->rinka_var_1D != 0)
        {
            Rinka_6(cur_enemy_index);
            Rinka_8(cur_enemy_index);
            v2 = 0;
            RinkasDeathAnimation(v2);
        }
        else
            CallRinkaFunc((uint)(E->rinka_var_A | 0xA20000), cur_enemy_index);
    }

    public static void Rinka_3(ushort k)  // 0xA2B7DF
    {
        Enemy_Rinka* E = Get_Rinka(k);
        if ((--E->rinka_var_F & 0x8000) != 0)
        {
            E->rinka_var_A = Low(Fn.Rinka_B85B);
            ushort v3;
            if (E->rinka_parameter_1 != 0)
                v3 = (ushort)(E->@base.properties & ~kEnemyProps_Tangible);
            else
                v3 = (ushort)(E->@base.properties & 0xF3FF | 0x800);
            E->@base.properties = v3;
            ushort r18 = (byte)-(CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos), (ushort)(samus_y_pos - E->@base.y_pos)) + 0x80);
            E->rinka_var_B = Math_MultBySin(Code(0xA2B829, 0x120), r18);
            E->rinka_var_C = Math_MultByCos(Code(0xA2B836, 0x120), r18);
        }
    }

    public static void Rinka_4(ushort k)  // 0xA2B844
    {
        Enemy_Rinka* E = Get_Rinka(k);
        if ((--E->rinka_var_F & 0x8000) != 0)
        {
            E->@base.health = 10;
            Rinka_Init2(k);
        }
    }

    public static void Rinka_5(ushort k)  // 0xA2B852
    {
        if ((Rinka_9(k) & 1) != 0)
            Rinka_B865(k);
    }

    public static void Rinka_B85B(ushort k)  // 0xA2B85B
    {
        MoveEnemyWithVelocity();
        if ((Rinka_9(k) & 1) != 0)
            Rinka_B865(k);
    }

    public static void Rinka_B865(ushort k)  // 0xA2B865
    {
        if (Get_Rinka(k)->rinka_parameter_1 != 0 && After(Do(&Rinka_8, k), Get_Rinka(0)->rinka_var_1D) != 0)
        {
            Rinka_6(k);
            DeleteEnemyAndConnectedEnemies();
        }
        else
        {
            Rinka_6(k);
            Rinka_Init2(k);
        }
    }

    public static void Rinka_6(ushort k)  // 0xA2B880
    {
        short v3;
        Enemy_Rinka* E = Get_Rinka(k);
        if (E->rinka_parameter_1 != 0 && (E->@base.properties & kEnemyProps_Invisible) == 0)
        {
            Enemy_Rinka* E0 = Get_Rinka(0);
            v3 = (short)(E0->rinka_var_1E - 1);
            if (v3 < 0)
                v3 = 0;
            E0->rinka_var_1E = (ushort)v3;
        }
    }

    public static void Rinka_8(ushort k)  // 0xA2B8BB
    {
        Enemy_Rinka* E = Get_Rinka(k);
        if (E->rinka_parameter_1 != 0)
        {
            ushort rinka_var_D = E->rinka_var_D;
            if (rinka_var_D != 0)
            {
                gRam8000_Default(rinka_var_D)[31].var_3F = 0;
                E->rinka_var_D = 0;
            }
        }
    }

    public static byte Rinka_9(ushort k)  // 0xA2B8D3
    {
        short y_pos;
        short v3;
        short x_pos;
        short v5;
        Enemy_Rinka* E = Get_Rinka(k);
        y_pos = (short)E->@base.y_pos;
        byte result = 1;
        if (y_pos >= 0)
        {
            v3 = (short)(y_pos + 16 - layer1_y_pos);
            if (v3 >= 0)
                if (Sign16(v3 - 256))
                {
                    x_pos = (short)E->@base.x_pos;
                    if (x_pos >= 0)
                    {
                        v5 = (short)(x_pos + 16 - layer1_x_pos);
                        if (v5 >= 0)
                            if (Sign16(v5 - 288))
                                return 0;
                    }
                }
        }
        return result;
    }

    public static bool Rinka_10(ushort r18, ushort r20)  // 0xA2B8FF
    {
        return (r20 & 0x8000) != 0 || (short)(r20 - layer1_y_pos) < 0 || !Sign16(r20 - layer1_y_pos - 224) || (r20 & 0x8000) != 0 || (short)(r18 - layer1_x_pos) < 0 || !Sign16(r18 - layer1_x_pos - 256);
    }

    public static void Rinka_Frozen(ushort k)  // 0xA2B929
    {
        if ((Rinka_9(k) & 1) != 0)
            Get_Rinka(k)->@base.frozen_timer = 0;
        NormalEnemyFrozenAI();
        if (Get_Rinka(0)->rinka_var_1D != 0)
        {
            Rinka_6(k);
            Rinka_8(k);
            ushort v1 = 0;
            RinkasDeathAnimation(v1);
        }
    }

    public static void Rinka_Touch()  // 0xA2B947
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
        Rinka_B960(cur_enemy_index);
    }

    public static void Rinka_Shot()  // 0xA2B94D
    {
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        Rinka_B960(cur_enemy_index);
    }

    public static void Rinka_Powerbomb(ushort k)  // 0xA2B953
    {
        if ((Get_Rinka(k)->@base.properties & kEnemyProps_Invisible) == 0)
        {
            NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
            Rinka_B960(k);
        }
    }

    public static void Rinka_B960(ushort k)  // 0xA2B960
    {
        Enemy_Rinka* E = Get_Rinka(k);
        if (E->@base.health == 0)
        {
            Rinka_6(k);
            Rinka_8(k);
            if (E->rinka_parameter_1 != 0)
            {
                E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Invisible;
                *eproj_spawn_pt = new Point16U { x = E->@base.x_pos, y = E->@base.y_pos };
                SpawnEprojWithRoomGfx(0xE509, 3);
                E->rinka_var_A = Low(Fn.Rinka_4);
                E->rinka_var_F = 1;
            }
            else
                RinkasDeathAnimation(0);
        }
    }

    public static ushort* Rinka_Instr_B9B3(ushort k, ushort* jp)  // 0xA2B9B3
    {
        Enemy_Rinka* E = Get_Rinka(k);
        E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Invisible;
        return jp;
    }

    public static ushort* Rinka_Instr_B9BD(ushort k, ushort* jp)  // 0xA2B9BD
    {
        Enemy_Rinka* E = Get_Rinka(k);
        E->@base.properties |= kEnemyProps_ProcessedOffscreen | kEnemyProps_Tangible | kEnemyProps_Invisible;
        return jp;
    }

    public static ushort* Rinka_Instr_B9C7(ushort k, ushort* jp)  // 0xA2B9C7
    {
        Enemy_Rinka* E = Get_Rinka(k);
        E->@base.properties &= 0xfaff;
        E->rinka_var_A = Low(Fn.Rinka_3);
        Enemy_Rinka* E0 = Get_Rinka(0);
        ++E0->rinka_var_1E;
        return jp;
    }

    public static ushort* EnemyInstr_Rio_Instr_1(ushort k, ushort* jp)  // 0xA2BBC3
    {
        Get_Rio(cur_enemy_index)->rio_var_E = 1;
        return jp;
    }

    public static void Rio_Init()  // 0xA2BBCD
    {
        Enemy_Rio* E = Get_Rio(cur_enemy_index);
        E->rio_var_E = 0;
        E->rio_var_F = 0;
        E->@base.current_instruction = addr_kRio_Ilist_BB4B;
        E->rio_var_B = Low(Fn.Rio_1);
    }

    public static void CallRioFunc(uint ea)
    {
        ushort k = cur_enemy_index;
        switch (ea)
        {
            case Fn.Rio_1: Rio_1(k); return;
            case Fn.Rio_2: Rio_2(k); return;
            case Fn.Rio_3: Rio_3(k); return;
            case Fn.Rio_4: Rio_4(k); return;
            case Fn.Rio_5: Rio_5(k); return;
            default: Unreachable(); break;
        }
    }

    public static void Rio_Main()  // 0xA2BBE3
    {
        NextRandom();
        Enemy_Rio* E = Get_Rio(cur_enemy_index);
        CallRioFunc((uint)(E->rio_var_B | 0xA20000));
    }

    public static void Rio_1(ushort k)  // 0xA2BBED
    {
        if ((CompareDistToSamus_X(k, 0xA0) & 1) == 0)
        {
            Enemy_Rio* E = Get_Rio(k);
            E->rio_var_C = g_word_A2BBBB;
            E->rio_var_D = g_word_A2BBBF;
            if ((short)(samus_x_pos - E->@base.x_pos) < 0)
                E->rio_var_D = (ushort)-E->rio_var_D;
            Rio_6(addr_kRio_Ilist_BB7F);
            E->rio_var_B = Low(Fn.Rio_3);
            if (CheckIfEnemyIsOnScreen() == 0)
                QueueSfx2_Max6(Code(0xA2BC2A, 0x65));
        }
    }

    public static void Rio_2(ushort k)  // 0xA2BC32
    {
        Enemy_Rio* E = Get_Rio(k);
        if (E->rio_var_E != 0)
        {
            E->rio_var_E = 0;
            Rio_6(addr_stru_A2BB53);
            E->rio_var_B = Low(Fn.Rio_1);
        }
    }

    public static void Rio_3(ushort k)  // 0xA2BC48
    {
        short v4 = 0;
        Enemy_Rio* E = null;
        E = Get_Rio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->rio_var_D << 8) == 0)
            goto end_1;
        E->rio_var_D = (ushort)-E->rio_var_D;
        LABEL_13:
        E->rio_var_C = (ushort)-E->rio_var_C;
        E->rio_var_B = Low(Fn.Rio_4);
        return;
        end_1:
        ;
        if (Enemy_MoveDown(k, (short)E->rio_var_C << 8) != 0)
            goto LABEL_13;
        v4 = (short)(E->rio_var_C - 24);
        E->rio_var_C = (ushort)v4;
        if (v4 < 0)
        {
            E->rio_var_A = E->rio_var_D;
            E->rio_var_D = 0;
            E->rio_var_C = 0;
            E->rio_var_B = Low(Fn.Rio_5);
        }
        else if (E->rio_var_E != 0)
        {
            E->rio_var_E = 0;
            Rio_6(addr_kRio_Ilist_BB97);
        }
    }

    public static void Rio_4(ushort k)  // 0xA2BCB7
    {
        Enemy_Rio* E = Get_Rio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->rio_var_D << 8) != 0)
            E->rio_var_D = (ushort)-E->rio_var_D;
        if (Enemy_MoveDown(k, (short)E->rio_var_C << 8) != 0)
        {
            Rio_6(addr_kRio_Ilist_BBA3);
            E->rio_var_B = Low(Fn.Rio_2);
        }
        else
            E->rio_var_C -= 24;
    }

    public static void Rio_5(ushort k)  // 0xA2BCFF
    {
        Enemy_Rio* E = Get_Rio(k);
        if ((short)(Get_Rio(k)->@base.y_pos - samus_y_pos) >= 0)
        {
            E->rio_var_D = E->rio_var_A;
            E->rio_var_C = 0xffff;
            E->rio_var_B = Low(Fn.Rio_4);
        }
        else
        {
            int v1 = CalculateAngleOfSamusFromEnemy(k);
            E->rio_var_D = (ushort)kSinCosTable8bit_Sext[v1 + 64];
            E->rio_var_C = (ushort)kSinCosTable8bit_Sext[v1];
            Enemy_MoveRight_IgnoreSlopes(k, (short)E->rio_var_D << 8);
            Enemy_MoveDown(k, (short)E->rio_var_C << 8);
        }
    }

    public static void Rio_6(ushort a)  // 0xA2BD54
    {
        Enemy_Rio* E = Get_Rio(cur_enemy_index);
        if (a != E->rio_var_F)
        {
            E->rio_var_F = a;
            E->@base.current_instruction = a;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* NorfairLavajumpingEnemy_Instr_BE8E(ushort k, ushort* jp)  // 0xA2BE8E
    {
        Get_NorfairLavajumpingEnemy(cur_enemy_index)->nley_var_00 = 1;
        return jp;
    }

    public static void NorfairLavajumpingEnemy_Init()  // 0xA2BE99
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(cur_enemy_index);
        E->nley_var_00 = 0;
        E->nley_var_01 = 0;
        if ((E->nley_parameter_1 & 0x8000) != 0)
        {
            E->@base.current_instruction = addr_kNorfairLavajumpingEnemy_Ilist_BE62;
            E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_1);
        }
        else
        {
            E->nley_var_D = E->@base.x_pos;
            E->nley_var_E = E->@base.y_pos;
            E->@base.current_instruction = addr_kNorfairLavajumpingEnemy_Ilist_BE3C;
            E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_2);
        }
    }

    public static void NorfairLavajumpingEnemy_Main()  // 0xA2BED2
    {
        NextRandom();
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->nley_var_F | 0xA20000));
    }

    public static void NorfairLavajumpingEnemy_Func_1(ushort k)  // 0xA2BEDC
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(k);
        int v1 = k >> 1;
        if (enemy_drawing_queue[v1 + 100] != 0)
        {
            ushort v3 = enemy_drawing_queue[v1 + 109];
            E->@base.frozen_timer = v3;
            if (v3 != 0 || (enemy_drawing_queue_sizes[v1 + 2] & 0x8000) == 0)
                E->@base.properties |= kEnemyProps_Invisible;
            else
            {
                E->@base.properties &= 0xfeff;
                E->@base.y_pos = enemy_drawing_queue[v1 + 93];
            }
        }
        else
            E->@base.properties |= kEnemyProps_Deleted;
    }

    public static void NorfairLavajumpingEnemy_Func_2(ushort k)  // 0xA2BF1A
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(k);
        E->nley_var_C = g_word_A2BE86[(ushort)((byte)(random_number >> 8) & 6) >> 1];
        E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_3);
        E->@base.properties |= kEnemyProps_ProcessedOffscreen;
        QueueSfx2_Max6(Code(0xA2BF36, 0xD));
    }

    public static void NorfairLavajumpingEnemy_Func_3(ushort k)  // 0xA2BF3E
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(k);
        int t = E->@base.y_subpos + ((byte)E->nley_var_C << 8);
        E->@base.y_subpos = (ushort)t;
        E->@base.y_pos += (ushort)((sbyte)(byte)(E->nley_var_C >> 8) + (t >> 16));
        ushort v3 = (ushort)(E->nley_var_C + 56);
        E->nley_var_C = v3;
        if (v3 >= 0xFC00)
        {
            NorfairLavajumpingEnemy_Func_6(addr_kNorfairLavajumpingEnemy_Ilist_BE42);
            E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_4);
        }
    }

    public static void NorfairLavajumpingEnemy_Func_4(ushort k)  // 0xA2BF7C
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(k);
        int t = E->@base.y_subpos + ((byte)E->nley_var_C << 8);
        E->@base.y_subpos = (ushort)t;
        E->@base.y_pos += (ushort)((sbyte)(byte)(E->nley_var_C >> 8) + (t >> 16));
        E->nley_var_C += 56;
        if (E->nley_var_00 != 0)
        {
            E->nley_var_00 = 0;
            E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_5);
        }
    }

    public static void NorfairLavajumpingEnemy_Func_5(ushort k)  // 0xA2BFBC
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(k);
        int t = E->@base.y_subpos + ((byte)E->nley_var_C << 8);
        E->@base.y_subpos = (ushort)t;
        E->@base.y_pos = (ushort)(E->@base.y_pos + (sbyte)(byte)(E->nley_var_C >> 8) + (t >> 16));
        if ((E->@base.y_pos & 0xF0) == 240)
        {
            E->@base.x_pos = E->nley_var_D;
            E->@base.y_pos = E->nley_var_E;
            NorfairLavajumpingEnemy_Func_6(addr_kNorfairLavajumpingEnemy_Ilist_BE3C);
            E->nley_var_F = Low(Fn.NorfairLavajumpingEnemy_Func_2);
            E->@base.properties &= 0xf7ff;
        }
        else
            E->nley_var_C += 56;
    }

    public static void NorfairLavajumpingEnemy_Func_6(ushort a)  // 0xA2C012
    {
        Enemy_NorfairLavajumpingEnemy* E = Get_NorfairLavajumpingEnemy(cur_enemy_index);
        if (a != E->nley_var_01)
        {
            E->nley_var_01 = a;
            E->@base.current_instruction = a;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* NorfairRio_Instr_C1C9(ushort k, ushort* jp)  // 0xA2C1C9
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_01 = 1;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C1D4(ushort k, ushort* jp)  // 0xA2C1D4
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 8;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C1DF(ushort k, ushort* jp)  // 0xA2C1DF
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 8;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C1EA(ushort k, ushort* jp)  // 0xA2C1EA
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 12;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C1F5(ushort k, ushort* jp)  // 0xA2C1F5
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0xfff4;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C200(ushort k, ushort* jp)  // 0xA2C200
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 4;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C20B(ushort k, ushort* jp)  // 0xA2C20B
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C216(ushort k, ushort* jp)  // 0xA2C216
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0xfffc;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C221(ushort k, ushort* jp)  // 0xA2C221
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0xfff4;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C22C(ushort k, ushort* jp)  // 0xA2C22C
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0xfff0;
        return jp;
    }

    public static ushort* NorfairRio_Instr_C237(ushort k, ushort* jp)  // 0xA2C237
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 12;
        return jp;
    }

    public static void NorfairRio_Init()  // 0xA2C242
    {
        Enemy_NorfairRio* E = Get_NorfairRio(cur_enemy_index);
        E->nro_var_01 = 0;
        E->nro_var_02 = 0;
        if ((E->nro_parameter_1 & 0x8000) != 0)
        {
            E->nro_var_00 = addr_kNorfairRio_Ilist_C18F;
            E->@base.current_instruction = addr_kNorfairRio_Ilist_C18F;
            E->nro_var_F = Low(Fn.NorfairRio_Func_1);
        }
        else
        {
            E->nro_var_00 = addr_kNorfairRio_Ilist_C0F1;
            E->@base.current_instruction = addr_kNorfairRio_Ilist_C0F1;
            E->nro_var_F = Low(Fn.NorfairRio_Func_2);
        }
    }

    public static void NorfairRio_Main()  // 0xA2C277
    {
        NextRandom();
        Enemy_NorfairRio* E = Get_NorfairRio(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->nro_var_F | 0xA20000));
    }

    public static void NorfairRio_Func_1(ushort k)  // 0xA2C281
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        EnemySpawnData* v6;
        int v1 = k >> 1;
        if (enemy_drawing_queue[v1 + 100] != 0)
        {
            ushort v3 = enemy_drawing_queue[v1 + 109];
            E->@base.frozen_timer = v3;
            if (v3 != 0 || After(E->@base.properties &= 0xfeff, gEnemySpawnData(k)[31].some_flag == addr_kNorfairRio_Ilist_C0F1))
                E->@base.properties |= kEnemyProps_Invisible;
            else
            {
                ushort r18 = addr_kNorfairRio_Ilist_C18F;
                v6 = gEnemySpawnData(k);
                if ((v6[31].field_4 & 0x8000) != 0)
                    r18 = addr_kNorfairRio_Ilist_C1A3;
                NorfairRio_Func_7(r18);
                E->@base.properties &= 0xfeff;
                E->@base.x_pos = enemy_drawing_queue[v1 + 91];
                E->@base.y_pos = (ushort)(v6[31].field_4 + enemy_drawing_queue[v1 + 93]);
            }
        }
        else
            E->@base.properties |= kEnemyProps_Deleted;
    }

    public static void NorfairRio_Func_2(ushort k)  // 0xA2C2E7
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if ((random_number & 0x101) != 0 && (CompareDistToSamus_X(k, 0xC0) & 1) == 0)
        {
            E->nro_var_A = g_word_A2C1C1[(ushort)(random_number >> 1 & 2) >> 1];
            E->nro_var_B = g_word_A2C1C5;
            if ((short)(samus_x_pos - E->@base.x_pos) < 0)
                E->nro_var_B = (ushort)-E->nro_var_B;
            NorfairRio_Func_7(addr_kNorfairRio_Ilist_C107);
            E->nro_var_F = Low(Fn.NorfairRio_Func_3);
        }
        else if (E->nro_var_01 != 0)
        {
            E->nro_var_01 = 0;
            NorfairRio_Func_7(addr_kNorfairRio_Ilist_C0F1);
        }
    }

    public static void NorfairRio_Func_3(ushort k)  // 0xA2C33F
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (E->nro_var_01 != 0)
        {
            E->nro_var_01 = 0;
            NorfairRio_Func_7(addr_kNorfairRio_Ilist_C12F);
            E->nro_var_F = Low(Fn.NorfairRio_Func_4);
            QueueSfx2_Max6(Code(0xA2C359, 0x65));
        }
    }

    public static void NorfairRio_Func_4(ushort k)  // 0xA2C361
    {
        short v4;
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->nro_var_B << 8) != 0)
            E->nro_var_B = (ushort)-E->nro_var_B;
        if (Enemy_MoveDown(k, (short)E->nro_var_A << 8) != 0 || After(v4 = (short)(E->nro_var_A - 32), After(E->nro_var_A = (ushort)v4, v4 < 0)))
        {
            E->nro_var_A = 0xffff;
            NorfairRio_Func_7(addr_kNorfairRio_Ilist_C145);
            E->nro_var_F = Low(Fn.NorfairRio_Func_5);
        }
    }

    public static void NorfairRio_Func_5(ushort k)  // 0xA2C3B1
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->nro_var_B << 8) != 0)
            E->nro_var_B = (ushort)-E->nro_var_B;
        if (Enemy_MoveDown(k, (short)E->nro_var_A << 8) != 0)
            E->nro_var_F = Low(Fn.NorfairRio_Func_6);
        else
        {
            E->nro_var_A -= 32;
            if (E->nro_var_01 != 0)
            {
                E->nro_var_01 = 0;
                NorfairRio_Func_7(addr_kNorfairRio_Ilist_C179);
            }
        }
    }

    public static void NorfairRio_Func_6(ushort k)  // 0xA2C406
    {
        Get_NorfairRio(k)->nro_var_F = Low(Fn.NorfairRio_Func_2);
    }

    public static void NorfairRio_Func_7(ushort a)  // 0xA2C40D
    {
        Enemy_NorfairRio* E = Get_NorfairRio(cur_enemy_index);
        if (a != E->nro_var_00)
        {
            E->nro_var_00 = a;
            E->@base.current_instruction = a;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* LowerNorfairRio_Instr_C6D2(ushort k, ushort* jp)  // 0xA2C6D2
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_01 = 1;
        return jp;
    }

    public static ushort* LowerNorfairRio_Instr_C6DD(ushort k, ushort* jp)  // 0xA2C6DD
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 0;
        return jp;
    }

    public static ushort* LowerNorfairRio_Instr_C6E8(ushort k, ushort* jp)  // 0xA2C6E8
    {
        Get_NorfairRio(cur_enemy_index)->nro_var_02 = 1;
        return jp;
    }

    public static void LowerNorfairRio_Init()  // 0xA2C6F3
    {
        Enemy_NorfairRio* E = Get_NorfairRio(cur_enemy_index);
        E->nro_var_01 = 0;
        if ((E->nro_parameter_1 & 0x8000) == 0)
        {
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_2);
            E->nro_var_00 = addr_kLowerNorfairRio_Ilist_C61A;
            E->@base.current_instruction = addr_kLowerNorfairRio_Ilist_C61A;
        }
        else
        {
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_1);
            E->nro_var_00 = addr_kLowerNorfairRio_Ilist_C6B0;
            E->@base.current_instruction = addr_kLowerNorfairRio_Ilist_C6B0;
        }
    }

    public static void LowerNorfairRio_Main()  // 0xA2C724
    {
        NextRandom();
        Enemy_LowerNorfairRio* E = Get_LowerNorfairRio(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->lnro_var_F | 0xA20000));
    }

    public static void LowerNorfairRio_Func_1(ushort k)  // 0xA2C72E
    {
        Enemy_LowerNorfairRio* E = Get_LowerNorfairRio(k);
        int v1 = k >> 1;
        if (enemy_drawing_queue[v1 + 100] != 0)
        {
            ushort v3 = enemy_drawing_queue[v1 + 109];
            E->@base.frozen_timer = v3;
            if (v3 == 0 && gEnemySpawnData(k)[31].field_4 != 0)
            {
                E->@base.properties &= 0xfeff;
                E->@base.x_pos = enemy_drawing_queue[v1 + 91];
                E->@base.y_pos = (ushort)(enemy_drawing_queue[v1 + 93] + 12);
            }
            else
                E->@base.properties |= kEnemyProps_Invisible;
        }
        else
            E->@base.properties |= kEnemyProps_Deleted;
    }

    public static void LowerNorfairRio_Func_2(ushort k)  // 0xA2C771
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if ((random_number & 0x101) != 0 && (CompareDistToSamus_X(k, 0x70) & 1) == 0)
        {
            E->nro_var_C = g_word_A2C6CA;
            E->nro_var_D = g_word_A2C6CE;
            if ((short)(samus_x_pos - E->@base.x_pos) < 0)
                E->nro_var_D = (ushort)-E->nro_var_D;
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C630);
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_3);
        }
        else
        {
            E->nro_var_01 = 0;
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C61A);
        }
    }

    public static void LowerNorfairRio_Func_3(ushort k)  // 0xA2C7BB
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (E->nro_var_01 != 0)
        {
            E->nro_var_01 = 0;
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C65A);
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_4);
        }
    }

    public static void LowerNorfairRio_Func_4(ushort k)  // 0xA2C7D6
    {
        short v4;
        Enemy_LowerNorfairRio* E = Get_LowerNorfairRio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->lnro_var_D << 8) != 0)
            E->lnro_var_D = (ushort)-E->lnro_var_D;
        if (Enemy_MoveDown(k, (short)E->lnro_var_C << 8) != 0 || After(v4 = (short)(E->lnro_var_C - 32), After(E->lnro_var_C = (ushort)v4, v4 < 0)))
        {
            E->lnro_var_C = 0xffff;
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C662);
            E->lnro_var_F = Low(Fn.LowerNorfairRio_Func_5);
            QueueSfx2_Max6(0x64);
        }
    }

    public static void LowerNorfairRio_Func_5(ushort k)  // 0xA2C82D
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->nro_var_D << 8) != 0)
            E->nro_var_D = (ushort)-E->nro_var_D;
        if (Enemy_MoveDown(k, (short)E->nro_var_C << 8) != 0)
        {
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C686);
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_6);
        }
        else
        {
            E->nro_var_C -= 32;
            if (E->nro_var_01 != 0)
            {
                E->nro_var_01 = 0;
                LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C674);
            }
        }
    }

    public static void LowerNorfairRio_Func_6(ushort k)  // 0xA2C888
    {
        Enemy_NorfairRio* E = Get_NorfairRio(k);
        if (E->nro_var_01 != 0)
        {
            E->nro_var_01 = 0;
            LowerNorfairRio_Func_7(addr_kLowerNorfairRio_Ilist_C686);
            E->nro_var_F = Low(Fn.LowerNorfairRio_Func_2);
        }
    }

    public static void LowerNorfairRio_Func_7(ushort a)  // 0xA2C8A3
    {
        Enemy_NorfairRio* E = Get_NorfairRio(cur_enemy_index);
        if (a != E->nro_var_00)
        {
            E->nro_var_00 = a;
            E->@base.current_instruction = a;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* MaridiaLargeSnail_Instr_CB6B(ushort k, ushort* jp)  // 0xA2CB6B
    {
        QueueSfx2_Max6(Code(0xA2CB6D, 0xE));
        return jp;
    }

    public static ushort* MaridiaLargeSnail_Instr_CCB3(ushort k, ushort* jp)  // 0xA2CCB3
    {
        Get_MaridiaLargeSnail(cur_enemy_index)->mlsl_var_02 = 1;
        return jp;
    }

    public static ushort* MaridiaLargeSnail_Instr_CCBE(ushort k, ushort* jp)  // 0xA2CCBE
    {
        Get_MaridiaLargeSnail(cur_enemy_index)->mlsl_var_03 = 1;
        return jp;
    }

    public static ushort* MaridiaLargeSnail_Instr_CCC9(ushort k, ushort* jp)  // 0xA2CCC9
    {
        Get_MaridiaLargeSnail(cur_enemy_index)->mlsl_var_03 = 0;
        return jp;
    }

    public static void MaridiaLargeSnail_Init()  // 0xA2CCD4
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        E->mlsl_var_B = 0;
        E->mlsl_var_D = 0;
        E->mlsl_var_00 = 0;
        E->mlsl_var_01 = 0;
        E->mlsl_var_02 = 0;
        E->mlsl_var_03 = 0;
        E->mlsl_var_0A = 0;
        E->mlsl_var_E = 3;
        E->mlsl_var_C = 128;
        E->@base.current_instruction = addr_kMaridiaLargeSnail_Ilist_CA4B;
        E->mlsl_var_A = Low(Fn.MaridiaLargeSnail_Func_4);
        E->mlsl_var_F = Low(Fn.MaridiaLargeSnail_Func_7);
    }

    public static void CallMaridiaLargeSnailFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.MaridiaLargeSnail_Func_4: MaridiaLargeSnail_Func_4(); return;
            case Fn.MaridiaLargeSnail_Func_5: MaridiaLargeSnail_Func_5(); return;
            case Fn.MaridiaLargeSnail_Func_6: MaridiaLargeSnail_Func_6(); return;
            default: Unreachable(); break;
        }
    }

    public static void MaridiaLargeSnail_Main()  // 0xA2CD13
    {
        MaridiaLargeSnail_Func_1(cur_enemy_index);
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        CallMaridiaLargeSnailFunc((uint)(E->mlsl_var_A | 0xA20000));
        MaridiaLargeSnail_Func_2(cur_enemy_index);
        MaridiaLargeSnail_Func_3(cur_enemy_index);
    }

    public static void MaridiaLargeSnail_Func_1(ushort k)  // 0xA2CD23
    {
        MaridiaLargeSnail_Func_11();
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        E->mlsl_var_06 = E->@base.x_pos;
        E->mlsl_var_08 = E->@base.y_pos;
    }

    public static void MaridiaLargeSnail_Func_2(ushort k)  // 0xA2CD35
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        E->mlsl_var_0B = 0;
        if (CheckIfEnemyTouchesSamus(k) != 0)
            extra_samus_y_displacement = (ushort)(E->@base.y_pos - E->mlsl_var_08);
        if (E->mlsl_var_04 != 0)
        {
            ushort r18 = (ushort)(E->@base.x_pos - E->mlsl_var_06);
            if ((r18 & 0x8000) != 0)
            {
                if (E->mlsl_var_05 == 0)
                    return;
            }
            else if (E->mlsl_var_05 != 0)
                return;
            extra_samus_x_displacement += r18;
        }
    }

    public static void MaridiaLargeSnail_Func_3(ushort k)  // 0xA2CD77
    {
        short v2;
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        if (E->mlsl_var_04 != 0)
        {
            v2 = (short)(E->@base.x_pos - E->mlsl_var_06);
            if (v2 == 0)
            {
                if (E->mlsl_var_05 != 0)
                {
                    if (E->mlsl_var_D == 0 || (joypad1_lastkeys & 0x100) == 0)
                        return;
                }
                else if (E->mlsl_var_D != 0 || (joypad1_lastkeys & 0x200) == 0)
                    return;
                E->mlsl_var_0B = 1;
                E->@base.x_pos = E->mlsl_var_06;
                return;
            }
            if (v2 < 0)
            {
                if ((joypad1_lastkeys & 0x100) != 0)
                {
                    E->mlsl_var_0B = 1;
                    E->@base.x_pos = E->mlsl_var_06;
                }
            }
            else if ((joypad1_lastkeys & 0x200) != 0)
            {
                E->mlsl_var_0B = 1;
                E->@base.x_pos = E->mlsl_var_06;
            }
        }
    }

    public static void MaridiaLargeSnail_Func_4()  // 0xA2CDE6
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        if (E->mlsl_var_E != 0)
            CallEnemyPreInstr((uint)(E->mlsl_var_F | 0xA20000));
        else
        {
            E->mlsl_var_00 = 0;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
            {
                E->mlsl_var_D = 1;
                E->mlsl_var_00 = 1;
            }
            MaridiaLargeSnail_Func_10(cur_enemy_index);
            if (IsSamusWithinEnemy_X(cur_enemy_index, 0x18) != 0)
            {
                E->mlsl_var_00 |= 2;
                MaridiaLargeSnail_Func_10(cur_enemy_index);
                E->mlsl_var_A = Low(Fn.MaridiaLargeSnail_Func_5);
            }
        }
    }

    public static void MaridiaLargeSnail_Func_5()  // 0xA2CE2B
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        if (E->mlsl_var_E != 0)
            CallEnemyPreInstr((uint)(E->mlsl_var_F | 0xA20000));
        else if (Enemy_MoveDown(cur_enemy_index, 0x10000) == 0)
        {
            E->mlsl_var_B = 0;
            E->mlsl_var_F = Low(Fn.MaridiaLargeSnail_Func_7);
            E->mlsl_var_E = 3;
        }
        if (E->mlsl_var_0B == 0)
        {
            ushort R36 = 0;
            bool v4 = (--E->mlsl_var_C & 0x8000) != 0;
            if (v4 && After(E->mlsl_var_C = 0, IsSamusWithinEnemy_X(cur_enemy_index, 0x20)) != 0 && E->mlsl_var_03 != 0 && E->mlsl_var_E == 0)
            {
                E->mlsl_var_00 = 0;
                E->mlsl_var_D = 0;
                if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
                {
                    E->mlsl_var_00 = 1;
                    E->mlsl_var_D = 1;
                }
                E->mlsl_var_C = 128;
                E->mlsl_var_00 = (ushort)(E->mlsl_var_00 & 1 | 4);
                MaridiaLargeSnail_Func_10(cur_enemy_index);
                E->mlsl_var_A = Low(Fn.MaridiaLargeSnail_Func_6);
            }
            else
            {
                ushort v5 = 128;
                if (E->mlsl_var_D != 0)
                    v5 = 132;
                int v6 = v5 >> 1;
                ushort r18 = kCommonEnemySpeeds_Linear[v6 + 1];
                ushort r20 = kCommonEnemySpeeds_Linear[v6];
                if (E->mlsl_var_04 != 0 && E->mlsl_var_D == E->mlsl_var_05)
                    if (E->mlsl_var_D != 0)
                        r20 -= 16;
                    else
                        r20 += 16;
                if (Enemy_MoveRight_SlopesAsWalls(cur_enemy_index, (int)((uint)r20 << 16 | r18)) != 0)
                    ++R36;
                if (E->mlsl_var_04 != 0 && E->mlsl_var_D == E->mlsl_var_05)
                {
                    ushort v7;
                    if (E->mlsl_var_D != 0)
                        v7 = (ushort)(E->@base.x_pos + 16);
                    else
                        v7 = (ushort)(E->@base.x_pos - 16);
                    E->@base.x_pos = v7;
                }
                if (R36 != 0)
                {
                    E->mlsl_var_D ^= 1;
                    E->mlsl_var_00 ^= 4;
                    MaridiaLargeSnail_Func_10(cur_enemy_index);
                }
            }
        }
    }

    public static void MaridiaLargeSnail_Func_6()  // 0xA2CF40
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        if (E->mlsl_var_02 != 0)
        {
            E->mlsl_var_02 = 0;
            E->mlsl_var_00 -= 2;
            MaridiaLargeSnail_Func_10(cur_enemy_index);
            E->mlsl_var_A = Low(Fn.MaridiaLargeSnail_Func_5);
        }
    }

    public static void MaridiaLargeSnail_Func_7(ushort k)  // 0xA2CF66
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        ushort v2 = (ushort)(E->mlsl_var_B + 384);
        if (!Sign16(v2 - 0x4000))
            v2 = 0x4000;
        E->mlsl_var_B = v2;
        int v5 = 8 * (v2 >> 8) >> 1;
        if (Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v5 >> 1]) != 0)
        {
            --E->mlsl_var_E;
            short v6 = (short)(E->mlsl_var_B - 4096);
            if (v6 < 0)
                E->mlsl_var_E = 0;
            E->mlsl_var_B = (ushort)v6;
            E->mlsl_var_F = Low(Fn.MaridiaLargeSnail_Func_8);
        }
    }

    public static void MaridiaLargeSnail_Func_8(ushort k)  // 0xA2CFA9
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        short v2 = (short)(E->mlsl_var_B - 384);
        E->mlsl_var_B = (ushort)v2;
        if (v2 >= 0)
        {
            ushort v3 = (ushort)((v2 & 0x7F00) >> 8);
            int v5 = 8 * v3 >> 1;
            Enemy_MoveDown(k, (int)kCommonEnemySpeeds_Quadratic32[v5 + 2 >> 1]);
        }
        else
        {
            E->mlsl_var_B = 0;
            E->mlsl_var_F = Low(Fn.MaridiaLargeSnail_Func_7);
        }
    }

    public static void MaridiaLargeSnail_Func_10(ushort k)  // 0xA2CFDF
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(k);
        ushort mlsl_var_00 = E->mlsl_var_00;
        if (mlsl_var_00 != E->mlsl_var_01)
        {
            E->mlsl_var_01 = mlsl_var_00;
            E->@base.current_instruction = g_off_A2CB77[mlsl_var_00];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void MaridiaLargeSnail_Func_11()  // 0xA2CFFF
    {
        Enemy_MaridiaLargeSnail* E = Get_MaridiaLargeSnail(cur_enemy_index);
        E->mlsl_var_04 = 0;
        E->mlsl_var_05 = 0;
        if (IsSamusWithinEnemy_Y(cur_enemy_index, 0x20) != 0 && IsSamusWithinEnemy_X(cur_enemy_index, 0x18) != 0)
        {
            E->mlsl_var_04 = 1;
            if ((GetSamusEnemyDelta_X(cur_enemy_index) & 0x8000) != 0)
                E->mlsl_var_05 = 1;
        }
    }

    public static void MaridiaLargeSnail_Func_12()  // 0xA2D388
    {
        Enemy_NormalTouchAI_A2();
        MaridiaLargeSnail_Touch();
    }

    public static void MaridiaLargeSnail_Touch()  // 0xA2D38C
    {
        ushort k = cur_enemy_index;
        if (CheckIfEnemyTouchesSamus(k) == 0)
            if ((short)(samus_x_pos - Get_MaridiaLargeSnail(cur_enemy_index)->@base.x_pos) < 0)
                extra_samus_x_displacement -= 4;
            else
                extra_samus_x_displacement += 4;
    }

    public static void MaridiaLargeSnail_Shot()  // 0xA2D3B4
    {
        NormalEnemyShotAi();
        QueueSfx2_Max6(0x57);
    }

    public static ushort HirisingSlowfalling_Func_1(ushort k)  // 0xA2DFCE
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(k);
        return Mult8x8((byte)E->hsg_parameter_1, (byte)E->hsg_var_F);
    }

    public static void HirisingSlowfalling_Init()  // 0xA2DF76
    {
        HirisingSlowfalling_Func_3(addr_kHirisingSlowfalling_Ilist_D82C);
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        E->hsg_var_A = Low(Fn.HirisingSlowfalling_Func_4);
        E->hsg_var_00 = E->@base.x_pos;
        E->hsg_var_01 = E->@base.y_pos;
        int v2 = (byte)(E->hsg_parameter_1 >> 8);
        E->hsg_var_E = g_off_A2DF5E[v2];
        E->hsg_var_F = *(ushort*)RomPtr(0xA2, g_off_A2DF6A[v2]);
        ushort r18 = HirisingSlowfalling_Func_1(cur_enemy_index);
        HirisingSlowfalling_Func_2(cur_enemy_index, r18);
        E->hsg_var_03 = (ushort)(E->hsg_var_01 - r18);
        E->hsg_var_02 = E->hsg_var_00;
        E->hsg_var_B = E->hsg_var_06;
    }

    public static void HirisingSlowfalling_Func_2(ushort k, ushort r18)  // 0xA2DFE9
    {
        uint v = 0;
        ushort r24 = 0;
        do
        {
            r24 += 512;
            int v1 = 4 * (r24 >> 8);
            v += (uint)kCommonEnemySpeeds_Quadratic[v1 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v1];
        }
        while (Sign16((int)((v >> 16) - r18)));
        Get_HirisingSlowfalling(k)->hsg_var_06 = r24;
    }

    public static void HirisingSlowfalling_Func_3(ushort a)  // 0xA2E01E
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        E->@base.current_instruction = a;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void CallHirisingSlowfalling(uint ea)
    {
        switch (ea)
        {
            case Fn.HirisingSlowfalling_Func_4: HirisingSlowfalling_Func_4(); return;
            case Fn.HirisingSlowfalling_Func_5: HirisingSlowfalling_Func_5(); return;
            case Fn.HirisingSlowfalling_Func_6: HirisingSlowfalling_Func_6(); return;
            case Fn.HirisingSlowfalling_Func_7: HirisingSlowfalling_Func_7(); return;
            default: Unreachable(); break;
        }
    }

    public static void HirisingSlowfalling_Main()  // 0xA2E02E
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        CallHirisingSlowfalling((uint)(E->hsg_var_A | 0xA20000));
    }

    public static void HirisingSlowfalling_Func_4()  // 0xA2E035
    {
        if (IsSamusWithinEnemy_X(cur_enemy_index, 0x50) != 0)
        {
            Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
            E->hsg_var_07 = E->hsg_parameter_2;
            E->hsg_var_A = Low(Fn.HirisingSlowfalling_Func_5);
        }
    }

    public static void HirisingSlowfalling_Func_5()  // 0xA2E04F
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        short v1 = (short)(E->hsg_var_07 - 1);
        E->hsg_var_07 = (ushort)v1;
        if (v1 < 0)
        {
            HirisingSlowfalling_Func_3(addr_kHirisingSlowfalling_Ilist_D834);
            E->hsg_var_A = Low(Fn.HirisingSlowfalling_Func_6);
        }
    }

    public static void HirisingSlowfalling_Func_6()  // 0xA2E06A
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        int v2 = 4 * (byte)(E->hsg_var_B >> 8);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Quadratic[v2 + 3] << 16 | kCommonEnemySpeeds_Quadratic[v2 + 2]);
        short v5 = (short)(E->hsg_var_B - 512);
        E->hsg_var_B = (ushort)v5;
        if (v5 < 0)
        {
            E->@base.x_pos = E->hsg_var_04 = E->hsg_var_02;
            E->@base.y_pos = E->hsg_var_05 = E->hsg_var_03;
            E->hsg_var_C = 0;
            E->hsg_var_D = (ushort)((byte)E->hsg_parameter_1 - 1);
            HirisingSlowfalling_Func_3(addr_kHirisingSlowfalling_Ilist_D840);
            E->hsg_var_A = Low(Fn.HirisingSlowfalling_Func_7);
        }
    }

    public static void HirisingSlowfalling_Func_7()  // 0xA2E0CD
    {
        Enemy_HirisingSlowfalling* E = Get_HirisingSlowfalling(cur_enemy_index);
        byte* v1 = RomPtr(0xA2, (ushort)(E->hsg_var_E + 4 * (byte)(E->hsg_var_C >> 8)));
        if (Word(v1) == 0x8000)
        {
            E->hsg_var_05 += E->hsg_var_F;
            E->hsg_var_C = 0;
            if ((--E->hsg_var_D & 0x8000) != 0)
            {
                E->hsg_var_B = E->hsg_var_06;
                E->@base.x_pos = E->hsg_var_00;
                E->@base.x_subpos = 0;
                E->@base.y_pos = E->hsg_var_01;
                E->@base.y_subpos = 0;
                HirisingSlowfalling_Func_3(addr_kHirisingSlowfalling_Ilist_D82C);
                E->hsg_var_A = Low(Fn.HirisingSlowfalling_Func_4);
            }
        }
        else
        {
            E->@base.x_pos = (ushort)(Word(v1) + E->hsg_var_04);
            E->@base.y_pos = (ushort)(Word(v1 + 2) + E->hsg_var_05);
            E->hsg_var_C += 256;
        }
    }

    public static void Gripper_Init()  // 0xA2E1D3
    {
        Enemy_Gripper* E = Get_Gripper(cur_enemy_index);
        ushort v1 = (ushort)(8 * (byte)E->@base.current_instruction);
        E->gripper_var_E = v1;
        int v2 = v1 >> 1;
        ushort v3;
        if ((E->@base.current_instruction & 0xFEFF) != 0)
        {
            E->gripper_var_D = kCommonEnemySpeeds_Linear[v2];
            v3 = kCommonEnemySpeeds_Linear[v2 + 1];
        }
        else
        {
            E->gripper_var_D = kCommonEnemySpeeds_Linear[v2 + 2];
            v3 = kCommonEnemySpeeds_Linear[v2 + 3];
        }
        E->gripper_var_C = v3;
        ushort v4 = addr_kGripper_Ilist_E19B;
        if ((E->gripper_var_D & 0x8000) == 0)
            v4 = addr_kGripper_Ilist_E1AF;
        E->@base.current_instruction = v4;
        E->gripper_var_A = E->gripper_parameter_1;
        E->gripper_var_B = E->gripper_parameter_2;
    }

    public static void Gripper_Main()  // 0xA2E221
    {
        Enemy_Gripper* E = Get_Gripper(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->gripper_var_D << 16 | E->gripper_var_C)) != 0 || (Gripper_Func_1(cur_enemy_index) & 1) != 0 || (Gripper_Func_2(cur_enemy_index) & 1) != 0)
        {
            int v3 = E->gripper_var_E >> 1;
            ushort v4;
            if ((E->gripper_var_D & 0x8000) == 0)
            {
                E->gripper_var_D = kCommonEnemySpeeds_Linear[v3 + 2];
                E->gripper_var_C = kCommonEnemySpeeds_Linear[v3 + 3];
                v4 = addr_kGripper_Ilist_E19B;
            }
            else
            {
                E->gripper_var_D = kCommonEnemySpeeds_Linear[v3];
                E->gripper_var_C = kCommonEnemySpeeds_Linear[v3 + 1];
                v4 = addr_kGripper_Ilist_E1AF;
            }
            E->@base.current_instruction = v4;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static byte Gripper_Func_1(ushort k)  // 0xA2E279
    {
        Enemy_Gripper* E = Get_Gripper(k);
        return (byte)((E->gripper_var_D & 0x8000) != 0 && (short)(E->@base.x_pos - E->gripper_var_A) < 0 ? 1 : 0);
    }

    public static byte Gripper_Func_2(ushort k)  // 0xA2E28A
    {
        Enemy_Gripper* E = Get_Gripper(k);
        return (byte)((E->gripper_var_D & 0x8000) == 0 && (short)(E->@base.x_pos - E->gripper_var_B) >= 0 ? 1 : 0);
    }

    public static void JetPowerRipper_Init()  // 0xA2E318
    {
        ushort v0 = addr_kRipper_Ilist_E2E0;
        Enemy_JetPowerRipper* E = Get_JetPowerRipper(cur_enemy_index);
        if (E->jprr_parameter_2 != 0)
            v0 = addr_kRipper_Ilist_E2F4;
        E->@base.current_instruction = v0;
        ushort v2 = (ushort)(8 * E->jprr_parameter_1);
        E->jprr_var_E = v2;
        int v3 = v2 >> 1;
        ushort v4;
        if (E->jprr_parameter_2 != 0)
        {
            E->jprr_var_D = kCommonEnemySpeeds_Linear[v3];
            v4 = kCommonEnemySpeeds_Linear[v3 + 1];
        }
        else
        {
            E->jprr_var_D = kCommonEnemySpeeds_Linear[v3 + 2];
            v4 = kCommonEnemySpeeds_Linear[v3 + 3];
        }
        E->jprr_var_C = v4;
    }

    public static void JetPowerRipper_Main()  // 0xA2E353
    {
        short v3;
        Enemy_JetPowerRipper* E = Get_JetPowerRipper(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->jprr_var_D << 16 | E->jprr_var_C)) != 0)
        {
            int v2 = E->jprr_var_E >> 1;
            if ((E->jprr_var_D & 0x8000) == 0)
            {
                E->jprr_var_D = kCommonEnemySpeeds_Linear[v2 + 2];
                E->jprr_var_C = kCommonEnemySpeeds_Linear[v2 + 3];
                v3 = -0x1d20;
            }
            else
            {
                E->jprr_var_D = kCommonEnemySpeeds_Linear[v2];
                E->jprr_var_C = kCommonEnemySpeeds_Linear[v2 + 1];
                v3 = -0x1d0c;
            }
            E->@base.current_instruction = (ushort)v3;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void JetPowerRipper_Shot()  // 0xA2E3A9
    {
        short v1;
        NormalEnemyShotAi();
        Enemy_JetPowerRipper* E = Get_JetPowerRipper(cur_enemy_index);
        if (E->@base.frozen_timer != 0)
        {
            v1 = -0x1bc1;
            if ((E->jprr_var_D & 0x8000) == 0)
                v1 = -0x1bb5;
            E->@base.spritemap_pointer = (ushort)v1;
        }
    }

    public static void Ripper_Init()  // 0xA2E49F
    {
        ushort v0 = addr_kRipper_Ilist_E477;
        Enemy_Ripper* E = Get_Ripper(cur_enemy_index);
        if (E->ripper_parameter_2 == 0)
            v0 = addr_kRipper_Ilist_E48B;
        E->@base.current_instruction = v0;
        ushort v2 = (ushort)(8 * E->ripper_parameter_1);
        E->ripper_var_E = v2;
        int v3 = v2 >> 1;
        ushort v4;
        if (E->ripper_parameter_2 != 0)
        {
            E->ripper_var_D = kCommonEnemySpeeds_Linear[v3];
            v4 = kCommonEnemySpeeds_Linear[v3 + 1];
        }
        else
        {
            E->ripper_var_D = kCommonEnemySpeeds_Linear[v3 + 2];
            v4 = kCommonEnemySpeeds_Linear[v3 + 3];
        }
        E->ripper_var_C = v4;
    }

    public static void Ripper_Main()  // 0xA2E4DA
    {
        short v3;
        Enemy_Ripper* E = Get_Ripper(cur_enemy_index);
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)((uint)E->ripper_var_D << 16 | E->ripper_var_C)) != 0)
        {
            int v2 = E->ripper_var_E >> 1;
            if ((E->ripper_var_D & 0x8000) == 0)
            {
                E->ripper_var_D = kCommonEnemySpeeds_Linear[v2 + 2];
                E->ripper_var_C = kCommonEnemySpeeds_Linear[v2 + 3];
                v3 = -0x1b75;
            }
            else
            {
                E->ripper_var_D = kCommonEnemySpeeds_Linear[v2];
                E->ripper_var_C = kCommonEnemySpeeds_Linear[v2 + 1];
                v3 = -0x1b89;
            }
            E->@base.current_instruction = (ushort)v3;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static ushort* LavaSeahorse_Instr_E5FB(ushort k, ushort* jp)  // 0xA2E5FB
    {
        Get_LavaSeahorse(cur_enemy_index)->lse_var_02 = 1;
        return jp;
    }

    public static void LavaSeahorse_Init()  // 0xA2E606
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(cur_enemy_index);
        E->lse_var_02 = 0;
        if (E->lse_parameter_1 != 0)
        {
            E->lse_var_00 = 2;
            E->lse_var_01 = 2;
            E->@base.current_instruction = addr_kLavaSeahorse_Ilist_E5A1;
            E->@base.properties |= kEnemyProps_Tangible;
            E->lse_var_F = Low(Fn.nullsub_196);
        }
        else
        {
            E->lse_var_00 = 0;
            E->lse_var_01 = 0;
            E->@base.current_instruction = addr_kLavaSeahorse_Ilist_E59B;
            E->lse_var_F = Low(Fn.LavaSeahorse_Func_1);
        }
    }

    public static void LavaSeahorse_Main()  // 0xA2E64E
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->lse_var_F | 0xA20000));
    }

    public static void LavaSeahorse_Func_1(ushort k)  // 0xA2E654
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(k);
        if ((--E->lse_var_D & 0x8000) != 0)
        {
            E->lse_var_D = Code(0xA2E65A, 48);
            E->lse_var_F = Low(Fn.LavaSeahorse_Func_2);
            ushort t = GetSamusEnemyDelta_X(k);
            E->lse_var_A = (ushort)(E->lse_var_A & 0x7fff | t & 0x8000);
            if ((E->lse_var_A & 0x8000) != 0)
            {
                Lo(ref E->lse_var_00) &= 254;
                Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(k + 64);
                Lo(ref E1->lse_var_00) &= 254;
            }
            else
            {
                Lo(ref E->lse_var_00) |= 1;
                Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(k + 64);
                Lo(ref E1->lse_var_00) |= 1;
            }
            LavaSeahorse_Func_6();
            LavaSeahorse_Func_7();
        }
    }

    public static void LavaSeahorse_Func_2(ushort k)  // 0xA2E6AD
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(k);
        if ((--E->lse_var_D & 0x8000) != 0)
        {
            E->lse_var_00 += 4;
            E->lse_var_D = Code(0xA2E6BE, 3);
            E->lse_var_F = Low(Fn.LavaSeahorse_Func_3);
        }
        --E->@base.y_pos;
        Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(k + 64);
        --E1->@base.y_pos;
    }

    public static void LavaSeahorse_Func_3(ushort k)  // 0xA2E6F1
    {
        LavaSeahorse_Func_6();
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(k);
        if (E->lse_var_02 != 0)
        {
            E->lse_var_02 = 0;
            E->lse_var_01 = 0xffff;
            SpawnEprojWithGfx(0xFFFF, k, addr_kEproj_LavaSeahorseFireball);
            QueueSfx2_Max6(Code(0xA2E70F, 0x61));
            if (E->lse_var_D-- == 1)
            {
                E->lse_var_00 -= 4;
                E->lse_var_D = 96;
                E->lse_var_F = Low(Fn.LavaSeahorse_Func_4);
            }
        }
    }

    public static void LavaSeahorse_Func_4(ushort k)  // 0xA2E734
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(k);
        if (E->lse_var_D-- == 1)
        {
            E->lse_var_D = Code(0xA2E739, 48);
            E->lse_var_F = Low(Fn.LavaSeahorse_Func_5);
            LavaSeahorse_Func_6();
        }
    }

    public static void LavaSeahorse_Func_5(ushort k)  // 0xA2E749
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(k);
        if ((--E->lse_var_D & 0x8000) != 0)
        {
            E->lse_var_D = 128;
            E->lse_var_F = Low(Fn.LavaSeahorse_Func_1);
        }
        ++E->@base.y_pos;
        Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(k + 64);
        ++E1->@base.y_pos;
    }

    public static void LavaSeahorse_Func_6()  // 0xA2E782
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(cur_enemy_index);
        ushort lse_var_00 = E->lse_var_00;
        if (lse_var_00 != E->lse_var_01)
        {
            E->lse_var_01 = lse_var_00;
            E->@base.current_instruction = g_off_A2E5EF[lse_var_00];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void LavaSeahorse_Func_7()  // 0xA2E7A5
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(cur_enemy_index + 64);
        ushort lse_var_00 = E->lse_var_00;
        if (lse_var_00 != E->lse_var_01)
        {
            E->lse_var_01 = lse_var_00;
            E->@base.current_instruction = g_off_A2E5EF[lse_var_00];
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void LavaSeahorse_Touch()  // 0xA2E7C8
    {
        Enemy_NormalTouchAI_A2();
        LavaSeahorse_E7DA();
    }

    public static void LavaSeahorse_Shot()  // 0xA2E7CE
    {
        Enemy_NormalShotAI_A2();
        LavaSeahorse_E7DA();
    }

    public static void LavaSeahorse_Powerbomb()  // 0xA2E7D4
    {
        Enemy_NormalPowerBombAI_A2();
        LavaSeahorse_E7DA();
    }

    public static void LavaSeahorse_E7DA()  // 0xA2E7DA
    {
        Enemy_LavaSeahorse* E = Get_LavaSeahorse(cur_enemy_index);
        if (E->@base.health != 0)
        {
            ushort shake_timer = E->@base.shake_timer;
            Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(cur_enemy_index + 64);
            E1->@base.shake_timer = shake_timer;
            E1->@base.invincibility_timer = E->@base.invincibility_timer;
            E1->@base.flash_timer = E->@base.flash_timer;
            E1->@base.frozen_timer = E->@base.frozen_timer;
            E1->@base.ai_handler_bits = E->@base.ai_handler_bits;
        }
        else
        {
            Enemy_LavaSeahorse* E1 = Get_LavaSeahorse(cur_enemy_index + 64);
            E1->@base.properties |= 0x200;
        }
    }

    public static void TimedShutter_Init()  // 0xA2E9DA
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        E->tsr_var_A = g_off_A2EA4E[E->@base.current_instruction + 2 * E->@base.extra_properties];
        ushort y_pos = E->@base.y_pos;
        ushort v3;
        if (E->@base.extra_properties != 0)
        {
            E->tsr_var_B = y_pos;
            ushort v2 = (ushort)(y_pos - 8);
            E->tsr_var_C = v2;
            v2 -= 8;
            E->tsr_var_D = v2;
            v3 = (ushort)(v2 - 8);
        }
        else
        {
            E->tsr_var_B = y_pos;
            ushort v4 = (ushort)(y_pos + 8);
            E->tsr_var_C = v4;
            v4 += 8;
            E->tsr_var_D = v4;
            v3 = (ushort)(v4 + 8);
        }
        E->tsr_var_E = v3;
        E->@base.extra_properties = 0;
        E->tsr_var_F = 0;
        E->@base.current_instruction = addr_kTimedShutter_Ilist_E998;
        int v5 = (ushort)(4 * (byte)E->tsr_parameter_2) >> 1;
        E->tsr_var_00 = g_word_A2EA56[v5];
        E->tsr_var_01 = g_word_A2EA56[v5 + 1];
    }

    public static void CallTimedShutterFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.TimedShutter_Func_1: TimedShutter_Func_1(k); return;
            case Fn.TimedShutter_Func_2: TimedShutter_Func_2(k); return;
            case Fn.TimedShutter_Func_3: TimedShutter_Func_3(k); return;
            case Fn.TimedShutter_Func_4: TimedShutter_Func_4(k); return;
            case Fn.TimedShutter_Func_5: TimedShutter_Func_5(k); return;
            case Fn.TimedShutter_Func_10: TimedShutter_Func_10(k); return;
            default: Unreachable(); break;
        }
    }

    public static void TimedShutter_Main()  // 0xA2EAB6
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        CallTimedShutterFunc((uint)(E->tsr_var_A | 0xA20000), cur_enemy_index);
    }

    public static void TimedShutter_Func_1(ushort k)  // 0xA2EABD
    {
        Enemy_TimedShutter* E = Get_TimedShutter(k);
        ushort tsr_parameter_1 = E->tsr_parameter_1;
        if (tsr_parameter_1 != 0)
            E->tsr_parameter_1 = (ushort)(tsr_parameter_1 - 1);
        else
        {
            RisingFallingPlatform_Func_8();
            E->tsr_var_A = Low(Fn.TimedShutter_Func_10);
        }
    }

    public static void TimedShutter_Func_2(ushort k)  // 0xA2EAD1
    {
        Enemy_TimedShutter* E = Get_TimedShutter(k);
        if (IsSamusWithinEnemy_X(k, E->tsr_parameter_1) != 0)
        {
            RisingFallingPlatform_Func_8();
            E->tsr_var_A = Low(Fn.TimedShutter_Func_10);
        }
    }

    public static void TimedShutter_Func_3(ushort k)  // 0xA2EAE7
    {
        Enemy_TimedShutter* E = Get_TimedShutter(k);
        if (IsSamusWithinEnemy_X(k, E->tsr_parameter_1) != 0)
        {
            RisingFallingPlatform_Func_8();
            E->tsr_var_A = Low(Fn.TimedShutter_Func_5);
        }
    }

    public static void TimedShutter_Func_4(ushort k)  // 0xA2EAFD
    {
        Enemy_TimedShutter* E = Get_TimedShutter(k);
        ushort tsr_parameter_1 = E->tsr_parameter_1;
        if (tsr_parameter_1 != 0)
            E->tsr_parameter_1 = (ushort)(tsr_parameter_1 - 1);
        else
        {
            RisingFallingPlatform_Func_8();
            E->tsr_var_A = Low(Fn.TimedShutter_Func_5);
        }
    }

    public static void TimedShutter_Func_Null()
    {
    }

    public static void TimedShutter_Func_5(ushort k)  // 0xA2EB11
    {
        int v1 = Get_TimedShutter(k)->tsr_var_F;
        off_A2EB1A[Within(v1, off_A2EB1A.Length)]();
    }

    public static void TimedShutter_Func_6()  // 0xA2EB25
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->tsr_var_00 << 16 | E->tsr_var_01);
        if ((short)(E->tsr_var_B + 16 - E->@base.y_pos) < 0)
        {
            E->@base.y_pos = (ushort)(E->tsr_var_B + 9);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E99E;
            E->@base.y_height = 16;
        }
    }

    public static void TimedShutter_Func_7()  // 0xA2EB66
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->tsr_var_00 << 16 | E->tsr_var_01);
        if ((short)(E->tsr_var_C + 16 - E->@base.y_pos) < 0)
        {
            E->@base.y_pos = (ushort)(E->tsr_var_C + 9);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E9A4;
            E->@base.y_height = 24;
        }
    }

    public static void TimedShutter_Func_8()  // 0xA2EBA7
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->tsr_var_00 << 16 | E->tsr_var_01);
        if ((short)(E->tsr_var_D + 16 - E->@base.y_pos) < 0)
        {
            E->@base.y_pos = (ushort)(E->tsr_var_D + 9);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E9AA;
            E->@base.y_height = 32;
        }
    }

    public static void TimedShutter_Func_9()  // 0xA2EBE8
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->tsr_var_00 << 16 | E->tsr_var_01);
        ushort v3 = (ushort)(E->tsr_var_E + 16);
        if ((short)(v3 - E->@base.y_pos) < 0)
        {
            E->@base.y_pos = v3;
            ++E->tsr_var_F;
        }
    }

    public static void TimedShutter_Func_Null2()
    {
    }

    public static void TimedShutter_Func_10(ushort k)
    {
        Enemy_TimedShutter* E = Get_TimedShutter(k);
        E->tsr_var_40 = E->@base.y_pos;
        ushort v2 = (ushort)(2 * E->tsr_var_F);
        off_A2EC3A[Within(v2 >> 1, off_A2EC3A.Length)]();
        if (CheckIfEnemyTouchesSamus(k) != 0)
        {
            short v4 = (short)(E->@base.y_pos - E->tsr_var_40);
            if (v4 < 0)
                extra_samus_y_displacement += (ushort)v4;
        }
    }

    public static void TimedShutter_Func_11()  // 0xA2EC45
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(E->tsr_var_00 << 16 | E->tsr_var_01));
        short v3 = (short)(E->tsr_var_B - 16);
        if ((short)(v3 - E->@base.y_pos) >= 0)
        {
            E->@base.y_pos = (ushort)(v3 + 7);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E99E;
            E->@base.y_height = 16;
        }
    }

    public static void TimedShutter_Func_12()  // 0xA2EC86
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(E->tsr_var_00 << 16 | E->tsr_var_01));
        short v3 = (short)(E->tsr_var_C - 16);
        if ((short)(v3 - E->@base.y_pos) >= 0)
        {
            E->@base.y_pos = (ushort)(v3 + 7);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E9A4;
            E->@base.y_height = 24;
        }
    }

    public static void TimedShutter_Func_13()  // 0xA2ECC7
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(E->tsr_var_00 << 16 | E->tsr_var_01));
        short v3 = (short)(E->tsr_var_D - 16);
        if ((short)(v3 - E->@base.y_pos) >= 0)
        {
            E->@base.y_pos = (ushort)(v3 + 7);
            ++E->tsr_var_F;
            E->@base.instruction_timer = 1;
            E->@base.current_instruction = addr_kTimedShutter_Ilist_E9AA;
            E->@base.y_height = 32;
        }
    }

    public static void TimedShutter_Func_14()  // 0xA2ED08
    {
        Enemy_TimedShutter* E = Get_TimedShutter(cur_enemy_index);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)-(E->tsr_var_00 << 16 | E->tsr_var_01));
        ushort v3 = (ushort)(E->tsr_var_E - 16);
        if ((short)(v3 - E->@base.y_pos) >= 0)
        {
            E->@base.y_pos = v3;
            ++E->tsr_var_F;
        }
    }

    public static void RisingFallingPlatform_Init()  // 0xA2EE05
    {
        RisingFallingPlatform_Func_1(cur_enemy_index);
        Get_RisingFallingPlatform(cur_enemy_index)->@base.current_instruction = addr_kRisingFallingPlatform_Ilist_EDE7;
    }

    public static void ShootableShutter_Init()  // 0xA2EE12
    {
        RisingFallingPlatform_Func_1(cur_enemy_index);
        gEnemyData(cur_enemy_index)->current_instruction = addr_kTimedShutter_Ilist_E9AA;
    }

    public static void RisingFallingPlatform_Func_1(ushort k)  // 0xA2EE1F
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(k);
        ushort current_instruction_low = (byte)E->@base.current_instruction;
        E->rfpm_var_00 = current_instruction_low;
        int v3 = 8 * current_instruction_low >> 1;
        E->rfpm_var_D = kCommonEnemySpeeds_Linear[v3];
        E->rfpm_var_C = kCommonEnemySpeeds_Linear[v3 + 1];
        E->rfpm_var_F = kCommonEnemySpeeds_Linear[v3 + 2];
        E->rfpm_var_E = kCommonEnemySpeeds_Linear[v3 + 3];
        ushort current_instruction_high = (byte)(E->@base.current_instruction >> 8);
        E->rfpm_var_01 = current_instruction_high;
        E->rfpm_var_20 = current_instruction_high;
        ushort extra_properties_low = (byte)E->@base.extra_properties;
        E->rfpm_var_02 = extra_properties_low;
        E->rfpm_var_08 = (ushort)(16 * extra_properties_low);
        ushort extra_properties_high = (byte)(E->@base.extra_properties >> 8);
        E->rfpm_var_03 = extra_properties_high;
        E->rfpm_var_09 = (ushort)(16 * extra_properties_high);
        ushort rfpm_parameter_1_low = (byte)E->rfpm_parameter_1;
        E->rfpm_var_04 = rfpm_parameter_1_low;
        E->rfpm_var_07 = (ushort)(2 * rfpm_parameter_1_low);
        E->rfpm_var_05 = (byte)(E->rfpm_parameter_1 >> 8);
        ushort rfpm_parameter_2 = E->rfpm_parameter_2;
        E->rfpm_var_06 = rfpm_parameter_2;
        E->rfpm_var_B = rfpm_parameter_2;
        ushort y_pos = E->@base.y_pos;
        E->rfpm_var_0F = y_pos;
        E->rfpm_var_10 = (ushort)(E->rfpm_var_05 + y_pos);
        if (E->rfpm_var_01 == 0)
        {
            ushort v10 = E->@base.y_pos;
            E->rfpm_var_10 = v10;
            E->rfpm_var_0F = (ushort)(v10 - E->rfpm_var_05);
        }
        E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_2);
        E->@base.extra_properties = 0;
        E->rfpm_var_0A = 0;
    }

    public static void CallRisingFallingPlatformFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.RisingFallingPlatform_Func_2: RisingFallingPlatform_Func_2(); return;
            case Fn.RisingFallingPlatform_Func_4: RisingFallingPlatform_Func_4(); return;
            case Fn.RisingFallingPlatform_Func_9: RisingFallingPlatform_Func_9(); return;
            case Fn.RisingFallingPlatform_Func_10: RisingFallingPlatform_Func_10(); return;
            case Fn.RisingFallingPlatform_Func_11: RisingFallingPlatform_Func_11(); return;
            case Fn.RisingFallingPlatform_Func_12: RisingFallingPlatform_Func_12(); return;
            case Fn.RisingFallingPlatform_Func_13: RisingFallingPlatform_Func_13(); return;
            case Fn.HorizontalShootableShutter_Func_2: HorizontalShootableShutter_Func_2(); return;
            case Fn.HorizontalShootableShutter_Func_4: HorizontalShootableShutter_Func_4(); return;
            case Fn.HorizontalShootableShutter_Func_8: HorizontalShootableShutter_Func_8(); return;
            case Fn.HorizontalShootableShutter_Func_9: HorizontalShootableShutter_Func_9(); return;
            case Fn.HorizontalShootableShutter_Func_12: HorizontalShootableShutter_Func_12(); return;
            case Fn.HorizontalShootableShutter_Func_13: HorizontalShootableShutter_Func_13(); return;
            case Fn.HorizontalShootableShutter_Func_14: HorizontalShootableShutter_Func_14(); return;
            default: Unreachable(); break;
        }
    }

    public static void RisingFallingPlatform_Main()  // 0xA2EED1
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        CallRisingFallingPlatformFunc((uint)(E->rfpm_var_A | 0xA20000));
        if (E->rfpm_var_A != Low(Fn.RisingFallingPlatform_Func_9) && E->rfpm_var_A != Low(Fn.RisingFallingPlatform_Func_10) && (enemy_index_colliding_dirs[3] & (ushort)(enemy_index_colliding_dirs[2] & enemy_index_colliding_dirs[1] & enemy_index_colliding_dirs[0])) != 0xFFFF && (enemy_index_colliding_dirs[3] & (ushort)(enemy_index_colliding_dirs[2] & enemy_index_colliding_dirs[1] & enemy_index_colliding_dirs[0])) == cur_enemy_index)
            if (samus_contact_damage_index != 0)
                RisingFallingPlatform_Powerbomb();
    }

    public static void RisingFallingPlatform_Func_2()
    {
        int v0 = Get_RisingFallingPlatform(cur_enemy_index)->rfpm_var_07 >> 1;
        off_A2EDFB[Within(v0, off_A2EDFB.Length)]();
    }

    public static void RisingFallingPlatform_Func_3()  // 0xA2EF15
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if (E->rfpm_var_B-- == 1)
        {
            E->rfpm_var_B = E->rfpm_var_06;
            RisingFallingPlatform_Func_7(cur_enemy_index);
        }
    }

    public static void RisingFallingPlatform_Func_4()  // 0xA2EF28
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if (IsSamusWithinEnemy_X(cur_enemy_index, E->rfpm_var_06) != 0)
            RisingFallingPlatform_Func_7(cur_enemy_index);
    }

    public static void RisingFallingPlatform_Func_5()  // 0xA2EF39
    {
        RisingFallingPlatform_Func_7(cur_enemy_index);
    }

    public static void RisingFallingPlatform_Func_6()  // 0xA2EF40
    {
    }

    public static void RisingFallingPlatform_Func_7(ushort k)  // 0xA2EF44
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(k);
        E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_9);
        if (E->rfpm_var_01 != 0)
            E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_10);
        RisingFallingPlatform_Func_8();
    }

    public static void RisingFallingPlatform_Func_8()  // 0xA2EF5A
    {
        if (CheckIfEnemyIsOnScreen() == 0)
            QueueSfx3_Max6(0xE);
    }

    public static void RisingFallingPlatform_Func_9()  // 0xA2EF68
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        E->rfpm_var_0E = E->@base.y_pos;
        E->rfpm_var_0A = 0;
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            E->rfpm_var_0A = 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->rfpm_var_F << 16 | E->rfpm_var_E);
        if (E->rfpm_var_0A != 0)
            extra_samus_y_displacement = (ushort)(E->@base.y_pos - E->rfpm_var_0E);
        if ((short)(E->rfpm_var_0F - E->@base.y_pos) >= 0)
            if (E->rfpm_var_08 == 4080)
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_13);
            else
            {
                E->rfpm_var_B = E->rfpm_var_08;
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_11);
            }
    }

    public static void RisingFallingPlatform_Func_10()  // 0xA2EFD4
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        E->rfpm_var_0E = E->@base.y_pos;
        E->rfpm_var_0A = 0;
        if (CheckIfEnemyTouchesSamus(cur_enemy_index) != 0)
            E->rfpm_var_0A = 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)E->rfpm_var_D << 16 | E->rfpm_var_C);
        if (E->rfpm_var_0A != 0)
            extra_samus_y_displacement = (ushort)(E->@base.y_pos - E->rfpm_var_0E);
        if ((short)(E->@base.y_pos - E->rfpm_var_10) >= 0)
            if (E->rfpm_var_09 == 4080)
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_13);
            else
            {
                E->rfpm_var_B = E->rfpm_var_09;
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_12);
            }
    }

    public static void RisingFallingPlatform_Func_11()  // 0xA2F040
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if ((--E->rfpm_var_B & 0x8000) != 0)
        {
            E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_10);
            if (E->rfpm_var_04 == 1 && E->rfpm_var_01 != 0)
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_4);
            if (Get_RisingFallingPlatform(cur_enemy_index)->@base.enemy_ptr != 0xD83F)
                RisingFallingPlatform_Func_8();
        }
    }

    public static void RisingFallingPlatform_Func_12()  // 0xA2F072
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if ((--E->rfpm_var_B & 0x8000) != 0)
        {
            RisingFallingPlatform_Func_8();
            E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_9);
            if (E->rfpm_var_04 == 1 && E->rfpm_var_01 == 0)
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_4);
        }
    }

    public static void RisingFallingPlatform_Func_13()  // 0xA2F099
    {
    }

    public static void RisingFallingPlatform_Touch()  // 0xA2F09D
    {
        RisingFallingPlatform_Powerbomb();
    }

    public static void RisingFallingPlatform_Shot()  // 0xA2F0A2
    {
        RisingFallingPlatform_Powerbomb();
    }

    public static void ShootableShutter_Shot()  // 0xA2F0AA
    {
        NormalEnemyShotAi();
        RisingFallingPlatform_Powerbomb();
    }

    public static void RisingFallingPlatform_Powerbomb()  // 0xA2F0B6
    {
        Enemy_RisingFallingPlatform* E = null;
        E = Get_RisingFallingPlatform(cur_enemy_index);
        if (!Sign16(E->rfpm_var_07 - 6))
            goto end_1;
        LABEL_10:
        RisingFallingPlatform_Func_8();
        return;
        end_1:
        ;
        if (E->rfpm_var_07 != 8)
        {
            if (E->rfpm_var_0C != 0)
                return;
            E->rfpm_var_0C = 1;
        }
        if (E->rfpm_var_A != Low(Fn.RisingFallingPlatform_Func_9) && E->rfpm_var_A != Low(Fn.RisingFallingPlatform_Func_10))
        {
            E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_9);
            if (E->rfpm_var_20 != 0)
                E->rfpm_var_A = Low(Fn.RisingFallingPlatform_Func_10);
            E->rfpm_var_20 ^= 1;
            goto LABEL_10;
        }
    }

    public static void HorizontalShootableShutter_Init()  // 0xA2F111
    {
        HorizontalShootableShutter_Func_1(cur_enemy_index);
        Get_HorizontalShootableShutter(cur_enemy_index)->@base.current_instruction = addr_kTimedShutter_Ilist_E9D4;
    }

    public static void HorizontalShootableShutter_Func_1(ushort k)  // 0xA2F11E
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(k);
        ushort current_instruction_low = (byte)E->@base.current_instruction;
        E->rfpm_var_00 = current_instruction_low;
        int v3 = 8 * current_instruction_low >> 1;
        E->rfpm_var_D = kCommonEnemySpeeds_Linear[v3];
        E->rfpm_var_C = kCommonEnemySpeeds_Linear[v3 + 1];
        E->rfpm_var_F = kCommonEnemySpeeds_Linear[v3 + 2];
        E->rfpm_var_E = kCommonEnemySpeeds_Linear[v3 + 3];
        ushort current_instruction_high = (byte)(E->@base.current_instruction >> 8);
        E->rfpm_var_01 = current_instruction_high;
        E->rfpm_var_20 = (ushort)(current_instruction_high ^ 1);
        ushort extra_properties_low = (byte)E->@base.extra_properties;
        E->rfpm_var_02 = extra_properties_low;
        E->rfpm_var_08 = (ushort)(16 * extra_properties_low);
        ushort extra_properties_high = (byte)(E->@base.extra_properties >> 8);
        E->rfpm_var_03 = extra_properties_high;
        E->rfpm_var_09 = (ushort)(16 * extra_properties_high);
        ushort rfpm_parameter_1_low = (byte)E->rfpm_parameter_1;
        E->rfpm_var_04 = rfpm_parameter_1_low;
        E->rfpm_var_07 = (ushort)(2 * rfpm_parameter_1_low);
        E->rfpm_var_05 = (byte)(E->rfpm_parameter_1 >> 8);
        ushort rfpm_parameter_2 = E->rfpm_parameter_2;
        E->rfpm_var_06 = rfpm_parameter_2;
        E->rfpm_var_B = rfpm_parameter_2;
        ushort x_pos = E->@base.x_pos;
        E->rfpm_var_11 = x_pos;
        E->rfpm_var_12 = (ushort)(E->rfpm_var_05 + x_pos);
        if (E->rfpm_var_01 == 0)
        {
            ushort v10 = E->@base.x_pos;
            E->rfpm_var_12 = v10;
            E->rfpm_var_11 = (ushort)(v10 - E->rfpm_var_05);
        }
        E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_2);
        E->rfpm_var_15 = samus_x_pos;
        E->@base.extra_properties = 0;
        E->rfpm_var_0A = 0;
        E->rfpm_var_0B = 0;
    }

    public static void HorizontalShootableShutter_Main()  // 0xA2F1DE
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        CallRisingFallingPlatformFunc((uint)(E->rfpm_var_A | 0xA20000));
        if (E->rfpm_var_A != Low(Fn.HorizontalShootableShutter_Func_8) && E->rfpm_var_A != Low(Fn.HorizontalShootableShutter_Func_9) && (enemy_index_colliding_dirs[3] & (ushort)(enemy_index_colliding_dirs[2] & enemy_index_colliding_dirs[1] & enemy_index_colliding_dirs[0])) != 0xFFFF && (enemy_index_colliding_dirs[3] & (ushort)(enemy_index_colliding_dirs[2] & enemy_index_colliding_dirs[1] & enemy_index_colliding_dirs[0])) == cur_enemy_index && samus_contact_damage_index != 0)
            HorizontalShootableShutter_Powerbomb();
        E->rfpm_var_15 = samus_x_pos;
        E->rfpm_var_16 = samus_x_subpos;
    }

    public static void HorizontalShootableShutter_Func_2()
    {
        int v0 = Get_RisingFallingPlatform(cur_enemy_index)->rfpm_var_07 >> 1;
        off_A2F107[Within(v0, off_A2F107.Length)]();
    }

    public static void HorizontalShootableShutter_Func_3()  // 0xA2F230
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if (E->rfpm_var_B-- == 1)
        {
            E->rfpm_var_B = E->rfpm_var_06;
            HorizontalShootableShutter_Func_7(cur_enemy_index);
        }
    }

    public static void HorizontalShootableShutter_Func_4()  // 0xA2F243
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if (IsSamusWithinEnemy_X(cur_enemy_index, E->rfpm_var_06) != 0)
            HorizontalShootableShutter_Func_7(cur_enemy_index);
    }

    public static void HorizontalShootableShutter_Func_5()  // 0xA2F254
    {
        HorizontalShootableShutter_Func_7(cur_enemy_index);
    }

    public static void HorizontalShootableShutter_Func_6()  // 0xA2F25B
    {
    }

    public static void HorizontalShootableShutter_Func_7(ushort k)  // 0xA2F25F
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(k);
        E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_8);
        if (E->rfpm_var_01 != 0)
            E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_9);
    }

    public static void HorizontalShootableShutter_Func_8()  // 0xA2F272
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        E->rfpm_var_0D = E->@base.x_pos;
        E->rfpm_var_13 = 0;
        if (EnemyFunc_AC67(cur_enemy_index) != 0 && (short)(samus_x_pos - E->@base.x_pos) < 0)
            E->rfpm_var_13 = 1;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->rfpm_var_F << 16 | E->rfpm_var_E);
        if (E->rfpm_var_13 != 0)
        {
            extra_samus_x_subdisplacement = E->rfpm_var_E;
            extra_samus_x_displacement = E->rfpm_var_F;
            HorizontalShootableShutter_Func_10(cur_enemy_index);
        }
        if ((short)(E->rfpm_var_11 - E->@base.x_pos) >= 0)
            if (E->rfpm_var_08 == 4080)
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_14);
            else
            {
                E->rfpm_var_B = E->rfpm_var_08;
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_12);
            }
    }

    public static void HorizontalShootableShutter_Func_9()  // 0xA2F2E4
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        E->rfpm_var_0D = E->@base.x_pos;
        E->rfpm_var_13 = 0;
        if (EnemyFunc_AC67(cur_enemy_index) != 0 && (short)(samus_x_pos - E->@base.x_pos) >= 0)
            E->rfpm_var_13 = 1;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->rfpm_var_D << 16 | E->rfpm_var_C);
        if (E->rfpm_var_13 != 0)
        {
            extra_samus_x_subdisplacement = E->rfpm_var_C;
            extra_samus_x_displacement = E->rfpm_var_D;
            HorizontalShootableShutter_Func_11(cur_enemy_index);
        }
        if ((short)(E->@base.x_pos - E->rfpm_var_12) >= 0)
            if (E->rfpm_var_09 == 4080)
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_14);
            else
            {
                E->rfpm_var_B = E->rfpm_var_09;
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_13);
            }
    }

    public static void HorizontalShootableShutter_Func_10(ushort k)  // 0xA2F356
    {
        if (Get_RisingFallingPlatform(k)->rfpm_var_13 != 0)
            if ((joypad1_lastkeys & 0x100) != 0)
            {
                extra_samus_x_displacement -= 4;
                extra_samus_y_subdisplacement = 0;
            }
    }

    public static void HorizontalShootableShutter_Func_11(ushort k)  // 0xA2F371
    {
        if (Get_RisingFallingPlatform(k)->rfpm_var_13 != 0)
            if ((joypad1_lastkeys & 0x200) != 0)
            {
                extra_samus_x_displacement += 4;
                extra_samus_y_subdisplacement = 0;
            }
    }

    public static void HorizontalShootableShutter_Func_12()  // 0xA2F38C
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if ((--E->rfpm_var_B & 0x8000) != 0)
        {
            E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_9);
            if (E->rfpm_var_04 == 1)
                if (E->rfpm_var_01 != 0)
                    E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_4);
        }
    }

    public static void HorizontalShootableShutter_Func_13()  // 0xA2F3B0
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if ((--E->rfpm_var_B & 0x8000) != 0)
        {
            E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_8);
            if (E->rfpm_var_04 == 1 && E->rfpm_var_01 == 0)
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_4);
        }
    }

    public static void HorizontalShootableShutter_Func_14()  // 0xA2F3D4
    {
    }

    public static void HorizontalShootableShutter_Touch()  // 0xA2F3D8
    {
        Enemy_HorizontalShootableShutter* E = Get_HorizontalShootableShutter(cur_enemy_index);
        if (E->hssr_var_A == Low(Fn.HorizontalShootableShutter_Func_14))
            if ((short)(samus_x_pos - E->@base.x_pos) >= 0)
            {
                if ((joypad1_lastkeys & 0x200) != 0)
                {
                    extra_samus_x_displacement = 4;
                    extra_samus_y_subdisplacement = 0;
                }
            }
            else if ((joypad1_lastkeys & 0x100) != 0)
            {
                extra_samus_x_displacement = 0xfffc;
                extra_samus_y_subdisplacement = 0;
            }
    }

    public static void HorizontalShootableShutter_Shot()  // 0xA2F40E
    {
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        HorizontalShootableShutter_Powerbomb();
    }

    public static void HorizontalShootableShutter_Powerbomb()  // 0xA2F41A
    {
        Enemy_RisingFallingPlatform* E = Get_RisingFallingPlatform(cur_enemy_index);
        if (!Sign16(E->rfpm_var_07 - 6))
        {
            if (E->rfpm_var_07 != 8)
            {
                if (E->rfpm_var_0C != 0)
                    return;
                E->rfpm_var_0C = 1;
            }
            if (E->rfpm_var_A != Low(Fn.HorizontalShootableShutter_Func_8) && E->rfpm_var_A != Low(Fn.HorizontalShootableShutter_Func_9))
            {
                E->rfpm_var_20 ^= 1;
                E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_8);
                if (E->rfpm_var_20 != 0)
                    E->rfpm_var_A = Low(Fn.HorizontalShootableShutter_Func_9);
            }
        }
    }
}
