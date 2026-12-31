// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static byte* g_byte_A5CE07 => RomPtr(0xA5CE07);
    private static ushort* g_word_A587DC => (ushort*)RomPtr(0xA587DC);
    private static ushort* g_word_A596AF => (ushort*)RomPtr(0xA596AF);
    private static ushort* g_word_A596EF => (ushort*)RomPtr(0xA596EF);
    private static ushort* g_word_A5A19F => (ushort*)RomPtr(0xA5A19F);
    private static ushort* g_word_A5A1AF => (ushort*)RomPtr(0xA5A1AF);
    private static ushort* g_word_A5A1C7 => (ushort*)RomPtr(0xA5A1C7);
    private static ushort* g_word_A5A1DF => (ushort*)RomPtr(0xA5A1DF);
    private static ushort* g_word_A5E379 => (ushort*)RomPtr(0xA5E379);
    private static ushort* g_word_A5E3F9 => (ushort*)RomPtr(0xA5E3F9);
    private static ushort* g_word_A5E4F9 => (ushort*)RomPtr(0xA5E4F9);
    private static ushort* g_word_A5E5D9 => (ushort*)RomPtr(0xA5E5D9);
    private static ushort* kDraygon_MorePalettes => (ushort*)RomPtr(0xA5A217);
    private static ushort* kSporeSpawn_Palette => (ushort*)RomPtr(0xA5E359);

    public static void Enemy_GrappleReact_NoInteract_A5()  // 0xA58000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_CancelBeam_A5()  // 0xA5800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalTouchAI_A5()  // 0xA58023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A5()  // 0xA5802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalFrozenAI_A5()  // 0xA58041
    {
        NormalEnemyFrozenAI();
    }

    public static void Draygon_Init()  // 0xA58687
    {
        ushort j;
        for (int i = 48; i >= 0; i -= 2)
            target_palettes[(i >> 1) + 144] = kDraygon_MorePalettes[i >> 1];
        for (j = 4094; (j & 0x8000) == 0; j -= 2)
            tilemap_stuff[j >> 1] = 824;
        Get_Draygon(cur_enemy_index)->@base.palette_index = 0xe00;
        *(ushort*)Ptr(ref enemy_gfx_drawn_hook.bank) = 165;
        enemy_gfx_drawn_hook.addr = Low(Fn.Draygon_Func_36);
        flag_process_all_enemies = 0xffff;
        Get_Draygon(0)->@base.current_instruction = addr_kDraygon_Ilist_9889;
        Get_Draygon(0x40)->@base.current_instruction = addr_kDraygon_Ilist_9944;
        Get_Draygon(0x80)->@base.current_instruction = addr_kDraygon_Ilist_99FC;
        Get_Draygon(0xC0)->@base.current_instruction = addr_kDraygon_Ilist_9813;
        enemy_bg2_tilemap_size = 1024;
        Get_Draygon(cur_enemy_index)->draygon_var_A = Low(Fn.Draygon_Func_1);
        sub_88DF34();
        room_loading_irq_handler = 12;
        SpawnBG3ScrollHdmaObject();
        Get_Draygon(0)->draygon_var_45 = 1;
        DisableMinimapAndMarkBossRoomAsExplored();
    }

    public static void CallDraygonFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_169_A5: return;
            case Fn.Draygon_Func_1: Draygon_Func_1(); return;
            case Fn.Draygon_Func_2: Draygon_Func_2(); return;
            case Fn.Draygon_Func_4: Draygon_Func_4(); return;
            case Fn.Draygon_Func_6: Draygon_Func_6(); return;
            case Fn.Draygon_Func_8: Draygon_Func_8(); return;
            case Fn.Draygon_Func_9: Draygon_Func_9(); return;
            case Fn.Draygon_Func_10: Draygon_Func_10(); return;
            case Fn.Draygon_Func_11: Draygon_Func_11(); return;
            case Fn.Draygon_Func_12: Draygon_Func_12(); return;
            case Fn.Draygon_Func_13: Draygon_Func_13(); return;
            case Fn.Draygon_Func_14: Draygon_Func_14(); return;
            case Fn.Draygon_Func_15: Draygon_Func_15(); return;
            case Fn.Draygon_Func_16: Draygon_Func_16(); return;
            case Fn.Draygon_Func_17: Draygon_Func_17(k); return;
            case Fn.Draygon_Func_18: Draygon_Func_18(); return;
            case Fn.Draygon_Func_19: Draygon_Func_19(); return;
            case Fn.Draygon_Func_20: Draygon_Func_20(); return;
            case Fn.Draygon_Func_21: Draygon_Func_21(k); return;
            case Fn.Draygon_Func_22: Draygon_Func_22(); return;
            case Fn.Draygon_Func_23: Draygon_Func_23(); return;
            case Fn.Draygon_Func_24: Draygon_Func_24(k); return;
            case Fn.Draygon_Func_25: Draygon_Func_25(k); return;
            case Fn.Draygon_Func_26: Draygon_Func_26(k); return;
            case Fn.Draygon_Func_27: Draygon_Func_27(k); return;
            case Fn.Draygon_Func_28: Draygon_Func_28(k); return;
            case Fn.Draygon_Func_29: Draygon_Func_29(); return;
            case Fn.Draygon_Func_30: Draygon_Func_30(); return;
            case Fn.Draygon_Func_31: Draygon_Func_31(); return;
            case Fn.Draygon_Func_32: Draygon_Func_32(); return;
            case Fn.Draygon_Func_33: Draygon_Func_33(); return;
            case Fn.Draygon_Func_48: Draygon_Func_48(k); return;
            case Fn.Draygon_Func_49: Draygon_Func_49(k); return;
            case Fn.nullsub_223: return;
            case Fn.SporeSpawn_Func_1: SporeSpawn_Func_1(); return;
            case Fn.SporeSpawn_Func_2: SporeSpawn_Func_2(k); return;
            case Fn.SporeSpawn_Func_3: SporeSpawn_Func_3(); return;
            case Fn.SporeSpawn_Func_4: SporeSpawn_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void Draygon_Main()  // 0xA586FC
    {
        Enemy_Draygon* EK = Get_Draygon(cur_enemy_index);
        CallDraygonFunc((uint)(EK->draygon_var_A | 0xA50000), cur_enemy_index);
        Enemy_Draygon* E0 = Get_Draygon(0);
        ushort x_pos = E0->@base.x_pos;
        Enemy_Draygon* E1 = Get_Draygon(0x40);
        E1->@base.x_pos = x_pos;
        Enemy_Draygon* E2 = Get_Draygon(0x80);
        E2->@base.x_pos = x_pos;
        Enemy_Draygon* E3 = Get_Draygon(0xC0);
        E3->@base.x_pos = x_pos;
        ushort y_pos = E0->@base.y_pos;
        E1->@base.y_pos = y_pos;
        E2->@base.y_pos = y_pos;
        E3->@base.y_pos = y_pos;
    }

    public static void Draygon_Func_1()  // 0xA5871B
    {
        VramWriteEntry* v2;
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        if (Sign16(E->draygon_var_B - 256))
        {
            if (E->draygon_var_B == 0)
            {
                v2 = gVramWriteEntry(vram_write_queue_tail);
                v2->size = 1536;
                v2->src.addr = 0x9400;
                *(ushort*)&v2->src.bank = 177;
                v2->vram_dst = 27904;
                vram_write_queue_tail += 7;
                Draygon_Func_45();
            }
            ++E->draygon_var_B;
        }
        else
        {
            E->draygon_var_A = Low(Fn.Draygon_Func_2);
            E->draygon_var_B = 0;
            ushort x_pos = E->@base.x_pos;
            E->draygon_var_00 = x_pos;
            E->draygon_var_02 = (ushort)(x_pos + 672);
            E->draygon_var_01 = E->@base.y_pos;
            E->@base.x_pos = E->draygon_var_00;
            E->@base.y_pos = E->draygon_var_01;
            E->draygon_var_0F = 24;
        }
    }

    public static void Draygon_Func_2()  // 0xA5878B
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        if (Sign16(E->draygon_var_B - 1232))
        {
            Draygon_Func_46();
            ++E->draygon_var_B;
        }
        else
        {
            E->draygon_var_A = Low(Fn.Draygon_Func_4);
            E->draygon_var_B = 0;
        }
    }

    public static void Draygon_Func_3()  // 0xA587AA
    {
        sbyte Random;
        if ((nmi_frame_counter_word & Code(0xA587AD, 0x3F)) == 0)
        {
            Random = (sbyte)NextRandom();
            ushort result = (ushort)(2 * ((Random & 3) + 2));
            if (Get_Draygon(result)->draygon_var_40 == 0)
            {
                int v2 = (ushort)(4 * ((Random & 3) + 2)) >> 1;
                *eproj_spawn_pt = new Point16U { x = g_word_A587DC[v2], y = g_word_A587DC[v2 + 1] };
                SpawnEprojWithGfx(3, result, addr_stru_868E5E);
            }
        }
    }

    public static void Draygon_Func_4()  // 0xA587F4
    {
        Draygon_Func_3();
        Draygon_Func_5();
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_A = Low(Fn.Draygon_Func_6);
        E->@base.current_instruction = addr_kDraygon_Ilist_97D1;
        E->@base.instruction_timer = 1;
        E->draygon_var_20 = 1;
    }

    public static void Draygon_Func_5()  // 0xA58817
    {
        Enemy_Draygon* E = Get_Draygon(0);
        ushort varE24 = 384;
        ushort varE22 = 0;
        ushort varE26 = 0;
        while (true)
        {
            varE22 += E->draygon_var_0F;
            ushort v1 = (ushort)(varE24 - (byte)(varE22 >> 8));
            if ((short)(v1 - E->draygon_var_01) < 0)
                break;
            varE24 -= (byte)(varE22 >> 8);
            *(ushort*)((byte*)Ptr(ref g_word_7E9002) + varE26++) = v1;
            varE26 += 2;
            if (!Sign16(++varE26 - 2048))
                Unreachable();
        }
        uint t = EnemyFunc_Divide((uint)(varE26 >> 2), (uint)(Abs16((ushort)(E->draygon_var_00 - samus_x_pos)) << 16));
        SetHiLo(&E->draygon_var_D, &E->draygon_var_E, t);
        ushort v6 = varE26;
        *(ushort*)((byte*)Ptr(ref g_word_7E9002) + varE26) = E->@base.y_pos;
        E->draygon_var_B = v6;
        E->draygon_var_C = v6;
    }

    public static void Draygon_Func_6()  // 0xA588B1
    {
        Draygon_Func_3();
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort draygon_var_B = E->draygon_var_B;
        if (draygon_var_B == 104)
        {
            Enemy_Draygon* E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_9C06;
            E3->@base.instruction_timer = 1;
        }
        Get_Draygon(cur_enemy_index)->@base.y_pos = *(ushort*)((byte*)Ptr(ref g_word_7E9002) + draygon_var_B);
        E->draygon_var_B -= 4;
        if (E->draygon_var_B != 0)
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->draygon_var_D << 16 | E->draygon_var_E);
        else
            E->draygon_var_A = Low(Fn.Draygon_Func_8);
    }

    public static void Draygon_Func_8()  // 0xA58922
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        uint t = EnemyFunc_Divide((uint)(E->draygon_var_C >> 2), (uint)(672 - E->@base.x_pos << 16));
        SetHiLo(&E->draygon_var_D, &E->draygon_var_E, t);
        E->draygon_var_A = Low(Fn.Draygon_Func_9);
    }

    public static void Draygon_Func_9()  // 0xA58951
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort draygon_var_B = E->draygon_var_B;
        if (draygon_var_B == 104)
        {
            Enemy_Draygon* E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_9BDA;
            E3->@base.instruction_timer = 1;
        }
        Get_Draygon(cur_enemy_index)->@base.y_pos = *(ushort*)((byte*)Ptr(ref g_word_7E9002) + draygon_var_B);
        E->draygon_var_B += 4;
        if (E->draygon_var_B == E->draygon_var_C)
        {
            E->draygon_var_B = 0;
            if ((random_number & 1) != 0)
                E->draygon_var_A = Low(Fn.Draygon_Func_10);
            else
                E->draygon_var_A = Low(Fn.Draygon_Func_18);
        }
        else
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->draygon_var_D << 16 | E->draygon_var_E);
    }

    public static void Draygon_Func_10()  // 0xA589B3
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort varE26 = 0;
        uint t = EnemyFunc_Divide((uint)(varE26 >> 2), (uint)(Abs16((ushort)(E->draygon_var_02 - samus_x_pos)) << 16));
        SetHiLo(&E->draygon_var_D, &E->draygon_var_E, t);
        E->draygon_var_A = Low(Fn.Draygon_Func_11);
        E->@base.current_instruction = addr_kDraygon_Ilist_97BB;
        E->@base.instruction_timer = 1;
        E->draygon_var_20 = 0;
        E->draygon_var_B = E->draygon_var_C;
    }

    public static void Draygon_Func_11()  // 0xA58A00
    {
        Draygon_Func_3();
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort draygon_var_B = E->draygon_var_B;
        if (draygon_var_B == 104)
        {
            Enemy_Draygon* E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_9813;
            E3->@base.instruction_timer = 1;
        }
        Get_Draygon(cur_enemy_index)->@base.y_pos = *(ushort*)((byte*)Ptr(ref g_word_7E9002) + draygon_var_B);
        E->draygon_var_B -= 4;
        if (E->draygon_var_B != 0)
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(E->draygon_var_D << 16 | E->draygon_var_E));
        else
            E->draygon_var_A = Low(Fn.Draygon_Func_12);
    }

    public static void Draygon_Func_12()  // 0xA58A50
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        uint t = EnemyFunc_Divide((uint)(E->draygon_var_C >> 2), (uint)(E->@base.x_pos - E->draygon_var_00 << 16));
        E->draygon_var_D = (ushort)(t >> 16);
        E->draygon_var_E = (ushort)t;
        E->draygon_var_A = Low(Fn.Draygon_Func_13);
    }

    public static void Draygon_Func_13()  // 0xA58A90
    {
        Draygon_Func_3();
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort draygon_var_B = E->draygon_var_B;
        if (draygon_var_B == 104)
        {
            Enemy_Draygon* E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_97E7;
            E3->@base.instruction_timer = 1;
        }
        Get_Draygon(cur_enemy_index)->@base.y_pos = *(ushort*)((byte*)Ptr(ref g_word_7E9002) + draygon_var_B);
        E->draygon_var_B += 4;
        if (E->draygon_var_B == E->draygon_var_C)
        {
            if ((random_number & 1) != 0)
            {
                E->draygon_var_A = Low(Fn.Draygon_Func_4);
                E->draygon_var_B = 0;
                E->@base.x_pos = E->draygon_var_00;
                E->@base.y_pos = E->draygon_var_01;
            }
            else
            {
                E->draygon_var_A = Low(Fn.Draygon_Func_14);
                E->@base.x_pos = E->draygon_var_00;
            }
        }
        else
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(E->draygon_var_D << 16 | E->draygon_var_E));
    }

    public static void Draygon_Func_14()  // 0xA58B0A
    {
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        E->@base.x_pos = 0xffb0;
        E->@base.y_pos = 384;
        E->draygon_var_E = 0;
        E->draygon_var_D = 1;
        E->draygon_var_0D = 0;
        Enemy_Draygon* E3 = Get_Draygon(0xC0);
        E3->@base.current_instruction = addr_kDraygon_Ilist_9C06;
        E3->@base.instruction_timer = 1;
        E->draygon_var_A = Low(Fn.Draygon_Func_15);
        E->@base.current_instruction = addr_kDraygon_Ilist_97D1;
        E->@base.instruction_timer = 1;
        E->draygon_var_20 = 1;
    }

    public static void Draygon_Func_15()  // 0xA58B52
    {
        Draygon_Func_3();
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort v2 = Abs16((ushort)(E->@base.x_pos - samus_x_pos));
        if (Sign16(v2 - 208))
        {
            E->draygon_var_A = Low(Fn.Draygon_Func_16);
            E->draygon_var_03 = 16;
        }
        else
        {
            E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
            E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->draygon_var_D << 16 | E->draygon_var_E);
        }
    }

    public static void Draygon_Func_16()  // 0xA58BAE
    {
        Enemy_Draygon* E = null;
        ushort v1 = 0;
        Enemy_Draygon* E3 = null;
        E = Get_Draygon(0);
        Draygon_Func_3();
        if (samus_x_speed_divisor != 0)
            goto LABEL_9;
        if ((random_number & 0xF) == 0)
        {
            v1 = (ushort)(E->draygon_var_03 - 1);
            E->draygon_var_03 = v1;
            if (v1 == 0)
                goto LABEL_8;
            E->@base.current_instruction = addr_kDraygon_Ilist_9C90;
            E->@base.instruction_timer = 1;
        }
        E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
        E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->draygon_var_D << 16 | E->draygon_var_E);
        if (!((short)E->@base.x_pos >= 0 && !Sign16(E->@base.x_pos - 672)))
            goto end_1;
        LABEL_8:
        if (samus_x_speed_divisor == 0)
        {
            E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_9BDA;
            E3->@base.instruction_timer = 1;
            E->draygon_var_A = Low(Fn.Draygon_Func_17);
            return;
        }
        LABEL_9:
        E->draygon_var_A = Low(Fn.Draygon_Func_22);
        end_1:
        ;
    }

    public static void Draygon_Func_17(ushort k)  // 0xA58C33
    {
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
        E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)E->draygon_var_D << 16 | E->draygon_var_E);
        if ((short)E->@base.x_pos >= 0 && !Sign16(E->@base.x_pos - 672))
        {
            E->draygon_var_A = Low(Fn.Draygon_Func_10);
            E->@base.x_pos = 592;
            E->@base.y_pos = 0xffb0;
            E->draygon_var_B = E->draygon_var_C;
        }
    }

    public static void Draygon_Func_18()  // 0xA58C8E
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->@base.x_pos = E->draygon_var_02;
        E->@base.y_pos = 384;
        E->draygon_var_E = 0;
        E->draygon_var_D = 1;
        E->draygon_var_0D = 0;
        Enemy_Draygon* E3 = Get_Draygon(0xC0);
        E3->@base.current_instruction = addr_kDraygon_Ilist_9C06;
        E3->@base.instruction_timer = 1;
        E->draygon_var_A = Low(Fn.Draygon_Func_19);
        E->@base.current_instruction = addr_kDraygon_Ilist_97BB;
        E->@base.instruction_timer = 1;
        E->draygon_var_20 = 0;
    }

    public static void Draygon_Func_19()  // 0xA58CD4
    {
        Draygon_Func_3();
        Draygon_Func_35();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort v2 = Abs16((ushort)(E->@base.x_pos - samus_x_pos));
        if (Sign16(v2 - 208))
        {
            E->draygon_var_A = Low(Fn.Draygon_Func_20);
            E->draygon_var_03 = 16;
        }
        else
        {
            E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
            E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(E->draygon_var_D << 16 | E->draygon_var_E));
        }
    }

    public static void Draygon_Func_20()  // 0xA58D30
    {
        Enemy_Draygon* E = null;
        ushort v1 = 0;
        Enemy_Draygon* E3 = null;
        E = Get_Draygon(0);
        if (samus_x_speed_divisor != 0)
            goto LABEL_9;
        if ((random_number & 0xF) == 0)
        {
            v1 = (ushort)(E->draygon_var_03 - 1);
            E->draygon_var_03 = v1;
            if (v1 == 0)
                goto LABEL_8;
            E->@base.current_instruction = addr_kDraygon_Ilist_98FE;
            E->@base.instruction_timer = 1;
        }
        E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
        E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(E->draygon_var_D << 16 | E->draygon_var_E));
        if (!((int)E->@base.x_pos < 0 && Sign16(E->@base.x_pos + 80)))
            goto end_1;
        LABEL_8:
        if (samus_x_speed_divisor == 0)
        {
            E3 = Get_Draygon(0xC0);
            E3->@base.current_instruction = addr_kDraygon_Ilist_97E7;
            E3->@base.instruction_timer = 1;
            Get_Draygon(0)->draygon_var_A = Low(Fn.Draygon_Func_21);
            return;
        }
        LABEL_9:
        Get_Draygon(0)->draygon_var_A = Low(Fn.Draygon_Func_22);
        end_1:
        ;
    }

    public static void Draygon_Func_21(ushort k)  // 0xA58DB2
    {
        Enemy_Draygon* E = Get_Draygon(0);
        Draygon_Func_35();
        if (samus_x_speed_divisor != 0)
            E->draygon_var_A = Low(Fn.Draygon_Func_22);
        else
        {
            E->@base.y_pos = (ushort)(CosineMult8bit(E->draygon_var_0D, 32) + 384);
            E->draygon_var_0D = (byte)(E->draygon_var_0D + 1);
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)-(E->draygon_var_D << 16 | E->draygon_var_E));
            if ((short)E->@base.x_pos < 0 && Sign16(E->@base.x_pos + 80))
            {
                E->draygon_var_A = Low(Fn.Draygon_Func_4);
                E->@base.x_pos = 0xffb0;
                E->@base.y_pos = 0xffb0;
                E->draygon_var_B = E->draygon_var_C;
            }
        }
    }

    public static void Draygon_Func_22()  // 0xA58E19
    {
        Enemy_Draygon* E = Get_Draygon(0);
        short v2;
        ushort v4;
        Draygon_Func_3();
        if (samus_x_speed_divisor != 0)
        {
            E->@base.properties |= kEnemyProps_Tangible;
            v2 = 8;
            if (E->draygon_var_20 == 0)
                v2 = -8;
            ushort v3 = Abs16((ushort)(E->@base.x_pos + v2 - samus_x_pos));
            if (Sign16(v3 - 8) && After(v4 = Abs16((ushort)(E->@base.y_pos - samus_y_pos)), Sign16(v4 - 8)))
            {
                ushort v5 = addr_kDraygon_Ilist_9845;
                if (E->draygon_var_20 != 0)
                    v5 = addr_kDraygon_Ilist_9C38;
                Enemy_Draygon* E3 = Get_Draygon(0xC0);
                E3->@base.current_instruction = v5;
                E3->@base.instruction_timer = 1;
                if (CallSomeSamusCode(0xD) != 0)
                    E->draygon_var_A = Low(Fn.Draygon_Func_23);
                else
                {
                    Samus_SetGrabbedByDraygonPose((ushort)(E->draygon_var_20 != 0 ? 1 : 0));
                    E->draygon_var_06 = 256;
                    E->draygon_var_07 = 384;
                    E->draygon_var_05 = 0;
                    E->draygon_var_09 = 0;
                    E->draygon_var_08 = 192;
                    E->draygon_var_0B = 2048;
                    E->draygon_var_A = Low(Fn.Draygon_Func_24);
                }
            }
            else
            {
                ushort varE20 = (byte)(64 - CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos), (ushort)(samus_y_pos - E->@base.y_pos)));
                Point32 pt = ConvertAngleToXy(varE20, 2);
                EnemyFunc_B691(varE20, pt);
            }
        }
        else
            E->draygon_var_A = Low(Fn.Draygon_Func_30);
    }

    public static void Draygon_Func_23()  // 0xA58F10
    {
        grapple_beam_function = Low(Fn.GrappleBeam_Func2);
        Get_Draygon(0)->draygon_var_A = Low(Fn.Draygon_Func_29);
    }

    public static void Draygon_Func_24(ushort k)  // 0xA58F1E
    {
        Enemy_Draygon* E = Get_Draygon(0);
        ushort v5;
        if ((samus_grapple_flags & 1) != 0)
        {
            E->@base.flash_timer = (ushort)(get_EnemyDef_A2(E->@base.enemy_ptr)->hurt_ai_time + 8);
            E->@base.ai_handler_bits |= 2;
        }
        else
        {
            ushort v4 = Abs16((ushort)(E->@base.x_pos - 256));
            if (Sign16(v4 - 2) && After(v5 = Abs16((ushort)(E->@base.y_pos - 384)), Sign16(v5 - 2)))
            {
                E->draygon_var_A = Low(Fn.Draygon_Func_25);
                ushort v6 = addr_kDraygon_Ilist_9922;
                if (E->draygon_var_20 != 0)
                    v6 = addr_kDraygon_Ilist_9CB4;
                Enemy_Draygon* EK = Get_Draygon(k);
                EK->@base.current_instruction = v6;
                EK->@base.instruction_timer = 1;
                E->@base.properties |= kEnemyProps_Tangible;
            }
            else
            {
                ushort varE20 = (byte)(64 - CalculateAngleFromXY((ushort)(256 - E->@base.x_pos), (ushort)(384 - E->@base.y_pos)));
                Point32 pt = ConvertAngleToXy(varE20, 2);
                EnemyFunc_B691(varE20, pt);
                Draygon_Func_40(k);
            }
        }
    }

    public static void Draygon_Func_25(ushort k)  // 0xA58FD6
    {
        Enemy_Draygon* E = Get_Draygon(0);
        ushort v6;
        if ((samus_grapple_flags & 1) != 0)
        {
            E->@base.flash_timer = (ushort)(get_EnemyDef_A2(E->@base.enemy_ptr)->hurt_ai_time + 8);
            E->@base.ai_handler_bits |= 2;
        }
        else if ((byte)random_number != 0)
        {
            E->@base.x_pos = (ushort)(E->draygon_var_06 + CosineMult8bit(E->draygon_var_08, E->draygon_var_05));
            E->@base.y_pos = (ushort)(E->draygon_var_07 + SineMult8bit(E->draygon_var_08, (ushort)(E->draygon_var_05 >> 2)));
            if ((Get_Draygon(k)->@base.frame_counter & 7) == 0)
            {
                ushort x = (ushort)(E->draygon_var_20 != 0 ? E->@base.x_pos + 32 : E->@base.x_pos - 32);
                ushort y = (ushort)(E->@base.y_pos - 16);
                CreateSpriteAtPos(x, y, 61, 0);
            }
            AddToHiLo(&E->draygon_var_05, &E->draygon_var_09, 0x2000);
            ushort draygon_var_0A;
            ushort v8;
            if (!Sign16(E->draygon_var_05 - 160) || After(v6 = (ushort)(E->draygon_var_0B - 1), After(E->draygon_var_0B = v6, After(E->draygon_var_08 = (byte)((byte)E->draygon_var_08 + (byte)(v6 >> 8)), After(draygon_var_0A = E->draygon_var_0A, After(E->draygon_var_0A = (ushort)(draygon_var_0A - 0x4000), After(v8 = (ushort)(((uint)E->draygon_var_07 << 16 | draygon_var_0A) - 0x4000 >> 16), After(E->draygon_var_07 = v8, Sign16(v8 - 64)))))))))
                E->draygon_var_A = Low(Fn.Draygon_Func_27);
            else
                Draygon_Func_40(k);
        }
        else
        {
            E->draygon_var_0C = 64;
            E->draygon_var_A = Low(Fn.Draygon_Func_26);
        }
    }

    public static void Draygon_Func_26(ushort k)  // 0xA590D4
    {
        ushort v0 = k;
        ushort v3;
        Draygon_Func_40(v0);
        Enemy_Draygon* E = Get_Draygon(0);
        ushort v2 = (ushort)(E->draygon_var_0C - 1);
        E->draygon_var_0C = v2;
        if (v2 != 0)
        {
            if (v2 == 63)
            {
                v3 = addr_kDraygon_Ilist_9AE8;
                if (E->draygon_var_20 != 0)
                    v3 = addr_kDraygon_Ilist_9EA1;
                Enemy_Draygon* E2 = Get_Draygon(0x80);
                E2->@base.current_instruction = v3;
                E2->@base.instruction_timer = 1;
            }
        }
        else
            E->draygon_var_A = Low(Fn.Draygon_Func_25);
    }

    public static void Draygon_Func_27(ushort k)  // 0xA59105
    {
        Draygon_Func_40(k);
        ushort v1 = addr_kDraygon_Ilist_9A68;
        if (Get_Draygon(k)->draygon_var_20 != 0)
            v1 = addr_kDraygon_Ilist_9E21;
        Enemy_Draygon* E = Get_Draygon(0x80);
        E->@base.current_instruction = v1;
        E->@base.instruction_timer = 1;
        Get_Draygon(0)->draygon_var_A = Low(Fn.Draygon_Func_28);
    }

    public static void Draygon_Func_28(ushort k)  // 0xA59124
    {
        Draygon_Func_40(k);
    }

    public static void Draygon_Func_29()  // 0xA59128
    {
        Samus_ReleaseFromDraygon_();
        samus_grapple_flags = 0;
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_A = Low(Fn.Draygon_Func_30);
        E->@base.properties &= 0xfbff;
        ushort v1 = addr_kDraygon_Ilist_9B5A;
        if (E->draygon_var_20 != 0)
            v1 = addr_kDraygon_Ilist_9F15;
        Enemy_Draygon* E2 = Get_Draygon(0x80);
        E2->@base.current_instruction = v1;
        E2->@base.instruction_timer = 1;
    }

    public static void Draygon_Func_30()  // 0xA59154
    {
        short v1;
        Draygon_Func_3();
        Enemy_Draygon* E = Get_Draygon(0);
        v1 = (short)(E->@base.y_pos - 4);
        E->@base.y_pos = (ushort)v1;
        if (v1 < 0)
        {
            E->@base.properties &= 0xfbff;
            E->draygon_var_A = Low(Fn.Draygon_Func_4);
            E->draygon_var_B = 0;
            E->@base.x_pos = E->draygon_var_00;
            E->@base.y_pos = E->draygon_var_01;
        }
    }

    public static void Draygon_Func_31()  // 0xA59185
    {
        Enemy_Draygon* E = Get_Draygon(0);
        if ((Get_Draygon(cur_enemy_index)->@base.frame_counter & 0xF) == 0)
        {
            ushort x = (ushort)(E->draygon_var_20 != 0 ? E->@base.x_pos + 32 : E->@base.x_pos - 32);
            ushort y = (ushort)(E->@base.y_pos - 16);
            CreateSpriteAtPos(x, y, 61, 0);
        }
        E->draygon_var_43 = (byte)(64 - CalculateAngleFromXY((ushort)(64 - (E->@base.x_pos >> 2)), (ushort)(120 - (E->@base.y_pos >> 2))));
        Point32 pt = ConvertAngleToXy((byte)E->draygon_var_43, 1);
        EnemyFunc_B691((byte)E->draygon_var_43, pt);
        ushort v3 = Abs16((ushort)(E->@base.x_pos - 256));
        if (Sign16(v3 - 4))
        {
            ushort v4 = Abs16((ushort)(E->@base.y_pos - 480));
            if (Sign16(v4 - 4))
            {
                Draygon_Func_43();
                E->draygon_var_A = Low(Fn.Draygon_Func_32);
                QueueMusic_Delayed8(3);
                E->draygon_var_B = 416;
                E->@base.current_instruction = addr_kDraygon_Ilist_97B9;
                E->@base.instruction_timer = 1;
                ushort v5 = (ushort)(E->@base.properties | kEnemyProps_Deleted);
                Get_Draygon(0x80)->@base.properties = v5;
                Get_Draygon(0xC0)->@base.properties = v5;
                ushort v6 = addr_kDraygon_Ilist_999C;
                if (E->draygon_var_20 != 0)
                    v6 = addr_kDraygon_Ilist_9D3E;
                Enemy_Draygon* E1 = Get_Draygon(0x40);
                E1->@base.current_instruction = v6;
                E1->@base.instruction_timer = 1;
                E1->draygon_var_A = Low(Fn.nullsub_169_A5);
            }
        }
    }

    public static void Draygon_Func_32()  // 0xA59294
    {
        Draygon_Func_34();
        Enemy_Draygon* E = Get_Draygon(0);
        if (--E->draygon_var_B != 0)
            Draygon_Func_42(0);
        else
            E->draygon_var_A = Low(Fn.Draygon_Func_33);
    }

    public static void Draygon_Func_33()  // 0xA592AB
    {
        Draygon_Func_34();
        Draygon_Func_42(0);
        Enemy_Draygon* E = Get_Draygon(0);
        if (!Sign16(++E->@base.y_pos - 576))
        {
            E->@base.current_instruction = addr_kDraygon_Ilist_98ED;
            E->@base.instruction_timer = 1;
            ushort v1 = (ushort)(E->@base.properties | kEnemyProps_Deleted);
            E->@base.properties = v1;
            Get_Draygon(0x40)->@base.properties = v1;
            ushort v2 = area_index;
            *(ushort*)&boss_bits_for_area[area_index] |= 1;
            Enemy_ItemDrop_Draygon(v2);
            Draygon_Func_44();
        }
    }

    public static void Draygon_Func_34()  // 0xA592EA
    {
        if ((nmi_frame_counter_word & 7) == 0)
        {
            ushort x = (ushort)((NextRandom() & 0x7F) + 192);
            ushort y = (ushort)(((ushort)(random_number & 0x3F00) >> 8) + 400);
            CreateSpriteAtPos(x, y, 21, 0);
        }
    }

    public static void Draygon_Func_35()  // 0xA5931C
    {
        Enemy_Draygon* Draygon = Get_Draygon(cur_enemy_index);
        if ((Draygon->@base.frame_counter & 0x7F) == 0)
        {
            Draygon = Get_Draygon(0);
            CreateSpriteAtPos((ushort)(Draygon->@base.x_pos - 16), (ushort)(Draygon->@base.y_pos - 16), 24, 0);
        }
    }

    public static void Draygon_Func_36()  // 0xA59342
    {
        Enemy_Draygon* E = Get_Draygon(0);
        reg_BG2HOFS = (ushort)(E->draygon_var_5E + layer1_x_pos - E->@base.x_pos - 450);
        reg_BG2VOFS = (ushort)(E->draygon_var_5F + layer1_y_pos - E->@base.y_pos - 192);
    }

    public static void Draygon_Func_40(ushort k)  // 0xA594A9
    {
        short v1;
        v1 = 8;
        if (Get_Draygon(k)->draygon_var_20 == 0)
            v1 = -8;
        Enemy_Draygon* E = Get_Draygon(0);
        samus_x_pos = (ushort)(E->@base.x_pos + v1);
        samus_y_pos = (ushort)(E->@base.y_pos + 40);
        EnemyFunc_B7A1();
        if ((samus_grapple_flags & 2) != 0)
        {
            samus_grapple_flags = 0;
            E->draygon_var_A = Low(Fn.Draygon_Func_30);
        }
    }

    public static ushort* Draygon_Instr_1(ushort k, ushort* jp)  // 0xA594DD
    {
        Get_Draygon(0)->@base.current_instruction = jp[0];
        Get_Draygon(0x40)->@base.current_instruction = jp[1];
        Get_Draygon(0x80)->@base.current_instruction = jp[2];
        Get_Draygon(0xC0)->@base.current_instruction = jp[3];
        Get_Draygon(0)->@base.instruction_timer = 1;
        Get_Draygon(0x40)->@base.instruction_timer = 1;
        Get_Draygon(0x80)->@base.instruction_timer = 1;
        Get_Draygon(0xC0)->@base.instruction_timer = 1;
        return jp + 4;
    }

    public static void Draygon_Hurt()  // 0xA5954D
    {
        ushort v0 = addr_kDraygon_MorePalettes2;
        if ((Get_Draygon(cur_enemy_index)->@base.flash_timer & 2) != 0)
            v0 = addr_word_A5A297;
        Copy(g_ram + addr_kDraygon_BigSprmap_C08F + 17, RomPtr(0xA5, v0), 32);
        if ((Get_Draygon(cur_enemy_index)->@base.flash_timer & 2) == 0)
        {
            ushort v3 = (ushort)(4 * Get_Draygon(0)->draygon_var_0E);
            for (int i = 0; i != 8; i += 2)
            {
                palette_buffer[(i >> 1) + 89] = g_word_A596AF[v3 >> 1];
                v3 += 2;
            }
        }
        ushort v5 = addr_kDraygon_Palette;
        if ((Get_Draygon(cur_enemy_index)->@base.flash_timer & 2) != 0)
            v5 = addr_word_A5A297;
        Copy(g_ram + addr_kDraygon_BigSprmap_C11B + 197, RomPtr(0xA5, v5), 32);
        if ((samus_grapple_flags & 1) != 0)
        {
            Enemy_Draygon* E = Get_Draygon(0);
            if ((E->@base.frame_counter & 7) == 0)
            {
                short v9 = (short)(E->@base.health - 256);
                if (v9 < 0)
                    v9 = 0;
                E->@base.health = (ushort)v9;
                sub_A5960D();
            }
        }
    }

    public static void Draygon_Touch()  // 0xA595EA
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
        sub_A5960D();
    }

    public static void Draygon_Shot()  // 0xA595F0
    {
        Enemy_Draygon* E = Get_Draygon(0);
        if (Sign16(E->draygon_var_0F - 152))
            E->draygon_var_0F += 8;
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        sub_A5960D();
    }

    public static void Draygon_Powerbomb()  // 0xA59607
    {
        NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
        sub_A5960D();
    }

    public static void sub_A5960D()  // 0xA5960D
    {
        if (Get_Draygon(cur_enemy_index)->@base.health != 0)
            Draygon_Func_41();
        else
        {
            grapple_beam_function = Low(Fn.GrappleBeam_Func2);
            ushort v0 = addr_kDraygon_Ilist_9867;
            Enemy_Draygon* E = Get_Draygon(0);
            if (E->draygon_var_20 != 0)
                v0 = addr_kDraygon_Ilist_9C5A;
            E->@base.current_instruction = v0;
            E->@base.instruction_timer = 1;
            ushort v3 = addr_kDraygon_Ilist_997A;
            if (E->draygon_var_20 != 0)
                v3 = addr_kDraygon_Ilist_9D1C;
            Enemy_Draygon* E1 = Get_Draygon(0x40);
            E1->@base.current_instruction = v3;
            E1->@base.instruction_timer = 1;
            E1->draygon_var_A = Low(Fn.nullsub_169_A5);
            E->draygon_var_A = Low(Fn.Draygon_Func_31);
            Samus_ReleaseFromDraygon_();
            samus_grapple_flags = 0;
            E->draygon_var_43 = (byte)(64 - CalculateAngleFromXY((ushort)(256 - E->@base.x_pos), (ushort)(480 - E->@base.y_pos)));
            Point32 pt = ConvertAngleToXy((byte)E->draygon_var_43, 1);
            E->draygon_var_28 = (ushort)(pt.x >> 16);
            E->draygon_var_29 = (ushort)pt.x;
            E->draygon_var_2A = (ushort)(pt.y >> 16);
            E->draygon_var_2B = (ushort)pt.y;
        }
    }

    public static void Draygon_Func_41()  // 0xA59701
    {
        int i;
        ushort j;
        Enemy_Draygon* E = Get_Draygon(0);
        for (i = 0; ; i += 2)
            if ((short)(E->@base.health - g_word_A596EF[i >> 1]) >= 0)
                break;
        if (i != E->draygon_var_0E)
        {
            E->draygon_var_0E = (ushort)i;
            ushort v2 = (ushort)(4 * E->draygon_var_0E);
            for (j = 0; j != 8; j += 2)
            {
                palette_buffer[(j >> 1) + 89] = g_word_A596AF[v2 >> 1];
                v2 += 2;
            }
        }
    }

    public static ushort* Draygon_Instr_13(ushort k, ushort* jp)  // 0xA59736
    {
        Get_Draygon(k)->draygon_var_A = jp[0];
        return jp + 1;
    }

    public static Point16U Draygon_Func_47()  // 0xA5978B
    {
        NextRandom();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort r18 = (ushort)((random_number & 0x7F) - 64);
        ushort r20 = (ushort)(((random_number & 0x7F00) >> 8) - 64);
        return new Point16U { x = (ushort)(r18 + E->@base.x_pos), y = (ushort)(r20 + E->@base.y_pos) };
    }

    public static ushort* Draygon_Instr_8(ushort k, ushort* jp)  // 0xA5973F
    {
        Point16U pt = Draygon_Func_47();
        CreateSpriteAtPos(pt.x, pt.y, 21, 0);
        return jp;
    }

    public static ushort* Draygon_Instr_7(ushort k, ushort* jp)  // 0xA59752
    {
        Point16U pt = Draygon_Func_47();
        CreateSpriteAtPos(pt.x, pt.y, 3, 0);
        return jp;
    }

    public static ushort* Draygon_Instr_6(ushort k, ushort* jp)  // 0xA59765
    {
        Point16U pt = Draygon_Func_47();
        CreateSpriteAtPos(pt.x, pt.y, 29, 0);
        return jp;
    }

    public static ushort* Draygon_Instr_9(ushort k, ushort* jp)  // 0xA59778
    {
        Point16U pt = Draygon_Func_47();
        CreateSpriteAtPos(pt.x, pt.y, 24, 0);
        return jp;
    }

    public static ushort* Draygon_Instr_2(ushort k, ushort* jp)  // 0xA59895
    {
        room_loading_irq_handler = 12;
        return jp;
    }

    public static ushort* Draygon_Instr_11(ushort k, ushort* jp)  // 0xA598D3
    {
        Enemy_Draygon* E2 = Get_Draygon(0x80);
        E2->@base.instruction_timer = 1;
        E2->@base.current_instruction = addr_kDraygon_Ilist_97B9;
        Enemy_Draygon* E3 = Get_Draygon(0xC0);
        E3->@base.instruction_timer = 1;
        E3->@base.current_instruction = addr_kDraygon_Ilist_97B9;
        return jp;
    }

    public static ushort* Draygon_Instr_5(ushort k, ushort* jp)  // 0xA598EF
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->@base.properties |= kEnemyProps_Tangible;
        return jp;
    }

    public static ushort* Draygon_Instr_15(ushort k, ushort* jp)  // 0xA59B9A
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_0F = 24;
        byte* v3 = RomPtr(0xA0, E->@base.enemy_ptr);
        Samus_DealDamage(SuitDamageDivision(Word(v3 + 6)));
        earthquake_timer = 32;
        earthquake_type = 7;
        CreateSpriteAtPos(samus_x_pos, (ushort)(samus_y_pos + 16), 21, 0);
        return jp;
    }

    public static ushort* Draygon_Instr_17(ushort k, ushort* jp)  // 0xA59C8A
    {
        room_loading_irq_handler = 12;
        return jp;
    }

    public static ushort* Draygon_Instr_14(ushort k, ushort* jp)  // 0xA59E0A
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_5E = jp[0];
        E->draygon_var_5F = jp[1];
        return jp + 2;
    }

    public static ushort* Draygon_Instr_16(ushort k, ushort* jp)  // 0xA59F57
    {
        Get_Draygon(0)->draygon_var_A = jp[0];
        return jp + 1;
    }

    public static ushort* Draygon_Instr_10(ushort k, ushort* jp)  // 0xA59F60
    {
        QueueSfx2_Max6(jp[0]);
        return jp + 1;
    }

    public static ushort* Draygon_Instr_4(ushort k, ushort* jp)  // 0xA59F6E
    {
        QueueSfx3_Max6(jp[0]);
        return jp + 1;
    }

    public static ushort* Draygon_Instr_12(ushort k, ushort* jp)  // 0xA59F7C
    {
        Enemy_Draygon* E = Get_Draygon(0);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos - 28), y = (ushort)(E->@base.y_pos - 16) };
        eproj_unk1995 = (ushort)((NextRandom() & 0x3F) + 128);
        SpawnEprojWithGfx(Code(0xA59FA4, 2), cur_enemy_index, addr_stru_868E50);
        return jp;
    }

    public static ushort* Draygon_Instr_18(ushort k, ushort* jp)  // 0xA59FAE
    {
        Enemy_Draygon* E = Get_Draygon(0);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + 24), y = (ushort)(E->@base.y_pos - 16) };
        eproj_unk1995 = (ushort)((NextRandom() & 0x3F) + 192);
        SpawnEprojWithGfx(Code(0xA59FD6, 2), cur_enemy_index, addr_stru_868E50);
        return jp;
    }

    public static void Draygon_Func_42(ushort varE24)  // 0xA59FE0
    {
        ushort v0 = 62;
        for (int i = 20; i >= 0; i -= 4)
        {
            int v2 = i >> 1;
            int v3 = v0 >> 1;
            if ((g_word_A5A1DF[v2] + 64 & 0x80) != 0)
                AddToHiLo(&sprite_x_pos[v3], &sprite_x_subpos[v3], g_word_A5A1AF[v2]);
            else
                AddToHiLo(&sprite_x_pos[v3], &sprite_x_subpos[v3], (uint)(-g_word_A5A1AF[v2] - (varE24 << 16)));
            ushort v8 = sprite_y_subpos[v3];
            if ((g_word_A5A1DF[v2] + 128 & 0x80) != 0)
                AddToHiLo(&sprite_y_pos[v3], &sprite_y_subpos[v3], g_word_A5A1AF[v2 + 1]);
            else
                AddToHiLo(&sprite_y_pos[v3], &sprite_y_subpos[v3], (uint)-g_word_A5A1AF[v2 + 1]);
            v0 -= 2;
        }
    }

    public static void Draygon_Func_43()  // 0xA5A06C
    {
        short v1;
        short j;
        for (int i = 62; i >= 0; i -= 2)
            sprite_instr_list_ptrs[i >> 1] = 0;
        v1 = 2;
        ushort v2 = 20;
        do
        {
            int v3 = v2 >> 1;
            CreateSpriteAtPos(g_word_A5A1C7[v3], g_word_A5A1C7[v3 + 1], 59, 0xe00);
            v2 -= 4;
        }
        while (--v1 >= 0);
        for (j = 2; j >= 0; --j)
        {
            int v5 = v2 >> 1;
            CreateSpriteAtPos(g_word_A5A1C7[v5], g_word_A5A1C7[v5 + 1], 60, 0xe00);
            v2 -= 4;
        }
    }

    public static void Draygon_Func_44()  // 0xA5A0C6
    {
        for (int i = 62; i >= 0; i -= 2)
            sprite_instr_list_ptrs[i >> 1] = 0;
    }

    public static void Draygon_Func_45()  // 0xA5A0D9
    {
        CreateSpriteAtPos(Code(0xA5A0DB, 16), 384, 59, 0xe00);
        CreateSpriteAtPos(Code(0xA5A0F3, 16), 384, 59, 0xe00);
        CreateSpriteAtPos(Code(0xA5A10B, 16), 384, 59, 0xe00);
        CreateSpriteAtPos(Code(0xA5A123, 16), 384, 59, 0xe00);
    }

    public static void Draygon_Func_46()  // 0xA5A13E
    {
        ushort v0 = 62;
        do
        {
            ushort v1 = (ushort)(Get_Draygon(0)->draygon_var_46 + g_word_A5A19F[(ushort)(v0 - 56) >> 1]);
            if ((v1 & 0x8000) == 0)
            {
                ushort v2 = v1;
                if (*(ushort*)&g_byte_A5CE07[v1] == 0x8080)
                    sprite_instr_list_ptrs[v0 >> 1] = 0;
                else
                {
                    int v3 = v0 >> 1;
                    sprite_x_pos[v3] += SignExtend8(g_byte_A5CE07[v1]);
                    sprite_y_pos[v3] += SignExtend8(g_byte_A5CE07[v2 + 1]);
                }
            }
            v0 -= 2;
        }
        while ((short)(v0 - 56) >= 0);
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_46 += 4;
    }

    public static void DraygonsEye_Init()  // 0xA5C46B
    {
        Enemy_Draygon* E = Get_Draygon(cur_enemy_index);
        E->@base.current_instruction = addr_kDraygon_Ilist_9944;
        E->draygon_var_A = Low(Fn.nullsub_169_A5);
    }

    public static ushort* Draygon_Instr_3(ushort k, ushort* jp)  // 0xA5C47B
    {
        Get_Draygon(0x40)->draygon_var_A = jp[0];
        return jp + 1;
    }

    public static void DraygonsEye_Main()  // 0xA5C486
    {
        Enemy_Draygon* E = Get_Draygon(cur_enemy_index);
        CallDraygonFunc((uint)(E->draygon_var_A | 0xA50000), cur_enemy_index);
    }

    public static void Draygon_Func_48(ushort k)  // 0xA5C48D
    {
        if ((Get_Draygon(k)->@base.frame_counter & 0x7F) == 0)
        {
            Enemy_Draygon* E1 = Get_Draygon(0x40);
            *eproj_spawn_pt = new Point16U { x = (ushort)(E1->@base.x_pos - 24), y = (ushort)(E1->@base.y_pos - 32) };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x18);
        }
        Enemy_Draygon* E0 = Get_Draygon(0);
        ushort v4 = CalculateAngleFromXY((ushort)(samus_x_pos - (E0->@base.x_pos - 24)), (ushort)(samus_y_pos - (E0->@base.y_pos - 32)));
        Enemy_Draygon* E = Get_Draygon(cur_enemy_index);
        if (v4 != E->draygon_var_F)
        {
            ushort v6 = addr_kDraygon_Ilist_99BA;
            if (!Sign16(v4 - 32))
            {
                v6 = addr_kDraygon_Ilist_99B4;
                if (!Sign16(v4 - 96))
                {
                    v6 = addr_kDraygon_Ilist_99C0;
                    if (!Sign16(v4 - 160))
                    {
                        v6 = addr_kDraygon_Ilist_99AE;
                        if (!Sign16(v4 - 224))
                            v6 = addr_kDraygon_Ilist_99BA;
                    }
                }
            }
            E->draygon_var_F = v4;
            E->@base.current_instruction = v6;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Draygon_Func_49(ushort k)  // 0xA5C513
    {
        Enemy_Draygon* E0 = Get_Draygon(0);
        if ((Get_Draygon(k)->@base.frame_counter & 0x7F) == 0)
        {
            *eproj_spawn_pt = new Point16U { x = (ushort)(E0->@base.x_pos + 24), y = (ushort)(E0->@base.y_pos - 32) };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x18);
        }
        ushort v4 = CalculateAngleFromXY((ushort)(samus_x_pos - (E0->@base.x_pos + 24)), (ushort)(samus_y_pos - (E0->@base.y_pos - 32)));
        Enemy_Draygon* E = Get_Draygon(cur_enemy_index);
        if (v4 != E->draygon_var_F)
        {
            ushort v6 = addr_kDraygon_Ilist_9D5C;
            if (!Sign16(v4 - 32))
            {
                v6 = addr_kDraygon_Ilist_9D50;
                if (!Sign16(v4 - 96))
                {
                    v6 = addr_kDraygon_Ilist_9D62;
                    if (!Sign16(v4 - 160))
                    {
                        v6 = addr_kDraygon_Ilist_9D56;
                        if (!Sign16(v4 - 224))
                            v6 = addr_kDraygon_Ilist_9D5C;
                    }
                }
            }
            E->draygon_var_F = v4;
            E->@base.current_instruction = v6;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void DraygonsTail_Init()  // 0xA5C599
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->current_instruction = addr_kDraygon_Ilist_99FC;
        v0->palette_index = 0xe00;
    }

    public static void DraygonsArms_Init()  // 0xA5C5AD
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->current_instruction = addr_kDraygon_Ilist_97E7;
        v0->palette_index = 0xe00;
        v0->layer = 2;
    }

    public static ushort* Draygon_Instr_25(ushort k, ushort* jp)  // 0xA5E75F
    {
        Enemy_Draygon* E = Get_Draygon(0);
        if (Sign16(E->draygon_var_0B - 40))
            E->draygon_var_0B += 8;
        return jp;
    }

    public static ushort* Draygon_Instr_24(ushort k, ushort* jp)  // 0xA5E771
    {
        Get_Draygon(0)->draygon_var_2F = 0;
        return jp;
    }

    public static ushort* Draygon_Instr_21(ushort k, ushort* jp)  // 0xA5E82D
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->draygon_var_0B = jp[0];
        E->draygon_var_0C = jp[1];
        return jp + 2;
    }

    public static ushort* Draygon_Instr_22(ushort k, ushort* jp)  // 0xA5E872
    {
        kraid_unk9000 = jp[0];
        return jp + 1;
    }

    public static ushort* Draygon_Instr_27(ushort k, ushort* jp)  // 0xA5E87C
    {
        Enemy_Draygon* E = Get_Draygon(0);
        E->@base.x_pos = 128;
        E->@base.y_pos = 624;
        E->@base.properties = (ushort)(E->@base.properties & 0x5BFF | 0xA000);
        return jp;
    }

    public static ushort* Draygon_Instr_23(ushort k, ushort* jp)  // 0xA5E895
    {
        QueueSfx2_Max6(jp[0]);
        return jp + 1;
    }

    public static ushort* Draygon_Instr_30(ushort k, ushort* jp)  // 0xA5E8B1
    {
        Enemy_ItemDrop_SporeSpawn(k);
        return jp;
    }

    public static ushort* Draygon_Instr_20(ushort k, ushort* jp)  // 0xA5E8BA
    {
        Get_Draygon(cur_enemy_index)->draygon_var_A = jp[0];
        return jp + 1;
    }

    public static ushort* Draygon_Instr_29(ushort k, ushort* jp)  // 0xA5E8CA
    {
        ushort v2 = jp[0];
        for (int i = 0; i != 32; i += 2)
            palette_buffer[(i >> 1) + 144] = g_word_A5E3F9[v2 + i >> 1];
        for (int i = 0; i != 32; i += 2)
            palette_buffer[(i >> 1) + 64] = g_word_A5E4F9[v2 + i >> 1];
        for (int i = 0; i != 32; i += 2)
            palette_buffer[(i >> 1) + 112] = g_word_A5E5D9[v2 + i >> 1];
        return jp + 1;
    }

    public static ushort* Draygon_Instr_19(ushort k, ushort* jp)  // 0xA5E91C
    {
        ushort v2 = jp[0];
        for (int i = 0; i != 32; i += 2)
            target_palettes[(i >> 1) + 144] = g_word_A5E3F9[v2 + i >> 1];
        for (int i = 0; i != 32; i += 2)
            target_palettes[(i >> 1) + 64] = g_word_A5E4F9[v2 + i >> 1];
        for (int i = 0; i != 32; i += 2)
            target_palettes[(i >> 1) + 112] = g_word_A5E5D9[v2 + i >> 1];
        return jp + 1;
    }

    public static ushort* Draygon_Instr_28(ushort k, ushort* jp)  // 0xA5E96E
    {
        NextRandom();
        ushort r18 = (ushort)((random_number & 0x7F) - 64);
        Enemy_Draygon* E = Get_Draygon(0);
        r18 += E->@base.x_pos;
        ushort r20 = (ushort)(((ushort)(random_number & 0x7F00) >> 8) - 64);
        r20 += E->@base.y_pos;
        *eproj_spawn_pt = new Point16U { x = r18, y = r20 };
        SpawnEprojWithRoomGfx(0xE509, 0x15);
        QueueSfx2_Max6(0x29);
        return jp;
    }

    public static ushort* Draygon_Instr_26(ushort k, ushort* jp)  // 0xA5E9B1
    {
        NextRandom();
        Enemy_Draygon* E = Get_Draygon(0);
        ushort x = (ushort)(E->@base.x_pos + (random_number & 0x7F) - 64);
        ushort y = (ushort)(E->@base.y_pos + ((ushort)(random_number & 0x3F00) >> 8) - 32);
        CreateSpriteAtPos(x, y, Code(0xA5E9E0, 3), 0);
        QueueSfx2_Max6(Code(0xA5E9EB, 0x25));
        return jp;
    }

    public static void sub_A5E9F5()  // 0xA5E9F5
    {
        if ((nmi_frame_counter_word & 0xF) == 0)
        {
            NextRandom();
            ushort x = (ushort)((random_number & 0x3F) + 96);
            ushort y = (ushort)(((ushort)(random_number & 0xF00) >> 8) + 480);
            CreateSpriteAtPos(x, y, 21, 0);
        }
    }

    public static void SporeSpawn_Init()  // 0xA5EA2A
    {
        ushort v0 = 0;
        for (int i = 0; i != 32; i += 2)
        {
            target_palettes[(i >> 1) + 240] = kSporeSpawn_Palette[v0 >> 1];
            v0 += 2;
        }
        SpawnEprojWithGfx(0, cur_enemy_index, addr_kEproj_SporeSpawnsStalk);
        SpawnEprojWithGfx(1, cur_enemy_index, addr_kEproj_SporeSpawnsStalk);
        SpawnEprojWithGfx(2, cur_enemy_index, addr_kEproj_SporeSpawnsStalk);
        SpawnEprojWithGfx(3, cur_enemy_index, addr_kEproj_SporeSpawnsStalk);
        Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
        Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
        E->ssn_var_04 = E->@base.x_pos;
        E->ssn_var_05 = (ushort)(E->@base.y_pos - 72);
        E->ssn_var_C = E->@base.x_pos;
        E->ssn_var_D = E->@base.y_pos;
        E->ssn_var_F = 0;
        if ((boss_bits_for_area[area_index] & 2) != 0)
        {
            E0->@base.current_instruction = addr_kDraygon_Ilist_E6B9;
            E0->ssn_var_A = Low(Fn.nullsub_223);
            E0->@base.properties |= 0x8000;
            SporeSpawn_Func_5();
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x07, field_1 = 0x1e, field_2 = 0xb793 });
            scrolling_finished_hook = 0;
        }
        else
        {
            E0->@base.current_instruction = addr_kDraygon_Ilist_E6C7;
            flag_process_all_enemies = 0xffff;
            ushort v5 = cur_enemy_index;
            E->ssn_var_A = Low(Fn.nullsub_223);
            scrolling_finished_hook = Low(Fn.Samus_ScrollFinishedHook_SporeSpawnFight);
            E->@base.y_pos -= 128;
            SpawnEprojWithGfx(0, v5, addr_kEproj_SporeSpawners);
            SpawnEprojWithGfx(1, v5, addr_kEproj_SporeSpawners);
            SpawnEprojWithGfx(2, v5, addr_kEproj_SporeSpawners);
            SpawnEprojWithGfx(3, v5, addr_kEproj_SporeSpawners);
            SporeSpawn_Func_5();
        }
    }

    public static void CallSporeSpawnFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.nullsub_223: return;
            case Fn.SporeSpawn_Func_1: SporeSpawn_Func_1(); return;
            case Fn.SporeSpawn_Func_2: SporeSpawn_Func_2(cur_enemy_index); return;
            case Fn.SporeSpawn_Func_3: SporeSpawn_Func_3(); return;
            case Fn.SporeSpawn_Func_4: SporeSpawn_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void SporeSpawn_Main()  // 0xA5EB13
    {
        Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
        CallSporeSpawnFunc((uint)(E->ssn_var_A | 0xA50000));
    }

    public static void SporeSpawn_Func_1()  // 0xA5EB1B
    {
        SporeSpawn_Func_5();
        Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
        ushort v1 = (ushort)(E->@base.y_pos + Code(0xA5EB25, 1));
        E->@base.y_pos = v1;
        if (!Sign16(v1 - 624))
        {
            E->@base.current_instruction = addr_kDraygon_Ilist_E6D5;
            E->@base.instruction_timer = 1;
        }
        Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
        E0->ssn_var_0B = 48;
        E0->ssn_var_0C = 1;
        E0->ssn_var_0A = 192;
    }

    public static void SporeSpawn_Func_2(ushort k)  // 0xA5EB52
    {
        SporeSpawn_Func_5();
        Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
        Enemy_SporeSpawn* E = Get_SporeSpawn(k);
        E->@base.x_pos = (ushort)(E->ssn_var_C + CosineMult8bit(E0->ssn_var_0A, E0->ssn_var_0B));
        E->@base.y_pos = (ushort)(E->ssn_var_D + SineMult8bit((ushort)(2 * (E0->ssn_var_0A - 64)), (ushort)(E0->ssn_var_0B - 16)));
        E0->ssn_var_0A = (byte)((byte)E0->ssn_var_0C + E0->ssn_var_0A);
    }

    public static void SporeSpawn_Func_3()  // 0xA5EB9B
    {
        Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
        E0->ssn_var_43 = (byte)(64 - CalculateAngleFromXY((ushort)(128 - E0->@base.x_pos), (ushort)(624 - E0->@base.y_pos)));
        Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
        Point32 pt = ConvertAngleToXy((byte)E0->ssn_var_43, Code(0xA5EBC3, 1));
        E->ssn_var_28 = (ushort)(pt.x >> 16);
        E->ssn_var_29 = (ushort)pt.x;
        E->ssn_var_2A = (ushort)(pt.y >> 16);
        E->ssn_var_2B = (ushort)pt.y;
    }

    public static void SporeSpawn_Func_4()  // 0xA5EBEE
    {
        Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
        Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
        ushort varE20 = (byte)E0->ssn_var_43;
        EnemyFunc_B691(varE20, new Point32 { x = (uint)E->ssn_var_28 << 16 | E->ssn_var_29, y = (uint)E->ssn_var_2A << 16 | E->ssn_var_2B });
        ushort v2 = Abs16((ushort)(E0->@base.x_pos - 128));
        if (Sign16(v2 - 8))
        {
            ushort v3 = Abs16((ushort)(E0->@base.y_pos - 624));
            if (Sign16(v3 - 8))
                E0->ssn_var_A = Low(Fn.nullsub_223);
        }
        SporeSpawn_Func_5();
        sub_A5E9F5();
    }

    public static void SporeSpawn_Func_5()  // 0xA5EC49
    {
        Enemy_SporeSpawn* E = Get_SporeSpawn(0);
        ushort v1 = (ushort)(E->@base.x_pos - E->ssn_var_04);
        ushort v2;
        ushort r18;
        ushort r20;
        ushort r22;
        if ((v1 & 0x8000) == 0)
        {
            r18 = (ushort)(v1 >> 1);
            r20 = (ushort)(v1 >> 2);
            r22 = (ushort)((v1 >> 1) + (v1 >> 2));
            eproj_x_pos[14] = 128;
            eproj_x_pos[15] = (ushort)(E->ssn_var_04 + (v1 >> 2));
            E->ssn_var_20 = eproj_x_pos[15];
            eproj_x_pos[16] = (ushort)(E->ssn_var_04 + r18);
            E->ssn_var_21 = eproj_x_pos[16];
            v2 = (ushort)(E->ssn_var_04 + r22);
        }
        else
        {
            r18 = (ushort)((ushort)(E->ssn_var_04 - E->@base.x_pos) >> 1);
            r20 = (ushort)((ushort)-v1 >> 2);
            r22 = (ushort)(r18 + r20);
            eproj_x_pos[14] = 128;
            eproj_x_pos[15] = (ushort)(E->ssn_var_04 - r20);
            E->ssn_var_20 = eproj_x_pos[15];
            eproj_x_pos[16] = (ushort)(E->ssn_var_04 - r18);
            E->ssn_var_21 = eproj_x_pos[16];
            v2 = (ushort)(E->ssn_var_04 - r22);
        }
        eproj_x_pos[17] = v2;
        E->ssn_var_22 = v2;
        ushort v3 = (ushort)(E->@base.y_pos - 40 - E->ssn_var_05);
        ushort v4;
        if ((v3 & 0x8000) == 0)
        {
            r18 = (ushort)(v3 >> 1);
            r20 = (ushort)(v3 >> 2);
            r22 = (ushort)((v3 >> 1) + (v3 >> 2));
            eproj_y_pos[14] = 560;
            eproj_y_pos[15] = (ushort)(E->ssn_var_05 + (v3 >> 2));
            E->ssn_var_23 = eproj_y_pos[15];
            eproj_y_pos[16] = (ushort)(E->ssn_var_05 + r18);
            E->ssn_var_24 = eproj_y_pos[16];
            v4 = (ushort)(E->ssn_var_05 + r22);
        }
        else
        {
            r18 = (ushort)((ushort)(E->ssn_var_05 - (E->@base.y_pos - 40)) >> 1);
            r20 = (ushort)((ushort)-v3 >> 2);
            r22 = (ushort)(r18 + r20);
            eproj_y_pos[14] = 560;
            eproj_y_pos[15] = (ushort)(E->ssn_var_05 - r20);
            E->ssn_var_23 = eproj_y_pos[15];
            eproj_y_pos[16] = (ushort)(E->ssn_var_05 - r18);
            E->ssn_var_24 = eproj_y_pos[16];
            v4 = (ushort)(E->ssn_var_05 - r22);
        }
        eproj_y_pos[17] = v4;
        E->ssn_var_25 = v4;
    }

    public static void SporeSpawn_Shot()  // 0xA5ED5A
    {
        short v4;
        ushort v0 = (ushort)(2 * collision_detection_index);
        ushort v1 = projectile_type[collision_detection_index];
        if ((v1 & 0x700) != 0 || (v1 & 0x10) != 0)
        {
            EnemyFunc_A6B4_UsedBySporeSpawn();
            v0 = cur_enemy_index;
            Enemy_SporeSpawn* EK = Get_SporeSpawn(v0);
            if (EK->@base.flash_timer != 0)
            {
                Enemy_SporeSpawn* E = Get_SporeSpawn(0);
                EK->ssn_var_A = Low(Fn.SporeSpawn_Func_2);
                v4 = 2;
                if (Sign16(EK->@base.health - Code(0xA5ED82, 400)))
                {
                    if ((E->ssn_var_0C & 0x8000) != 0)
                        v4 = -2;
                    E->ssn_var_0C = (ushort)v4;
                }
                if (E->ssn_var_2F == 0)
                {
                    E->ssn_var_0C = (ushort)-E->ssn_var_0C;
                    E->ssn_var_2F = 1;
                    EK->@base.current_instruction = addr_stru_A5E729;
                    EK->@base.instruction_timer = Code(0xA5EDB7, 1);
                    ushort v7 = 96;
                    ushort health = EK->@base.health;
                    if (!Sign16(health - Code(0xA5EDC3, 70)))
                    {
                        v7 = 64;
                        if (!Sign16(health - Code(0xA5EDCB, 410)))
                        {
                            v7 = 32;
                            if (!Sign16(health - Code(0xA5EDD3, 770)))
                                v7 = 0;
                        }
                    }
                    if (health != E->ssn_var_40)
                    {
                        E->ssn_var_40 = health;
                        SporeSpawn_Func_7(v7);
                    }
                }
            }
            SporeSpawn_Func_6();
        }
    }

    public static void SporeSpawn_Touch()  // 0xA5EDEC
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
        SporeSpawn_Func_6();
    }

    public static void SporeSpawn_Func_6()  // 0xA5EDF3
    {
        if (Get_SporeSpawn(cur_enemy_index)->@base.health == 0)
        {
            Enemy_SporeSpawn* E = Get_SporeSpawn(cur_enemy_index);
            Enemy_SporeSpawn* E0 = Get_SporeSpawn(0);
            E0->ssn_var_0E = 0;
            E->@base.invincibility_timer = 0;
            E->@base.flash_timer = 0;
            E->@base.ai_handler_bits = 0;
            E->@base.properties |= kEnemyProps_Tangible;
            for (int i = 26; i >= 0; i -= 2)
                *(ushort*)((byte*)eproj_id + (ushort)i) = 0;
            E0->@base.current_instruction = addr_kDraygon_Ilist_E77D;
            E0->@base.instruction_timer = 1;
            *(ushort*)&boss_bits_for_area[area_index] |= 2;
            scrolling_finished_hook = 0;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x07, field_1 = 0x1e, field_2 = 0xb78f });
        }
    }

    public static void SporeSpawn_Func_7(ushort a)  // 0xA5EE4A
    {
        ushort v1 = a;
        for (int i = 0; i != 32; i += 2)
        {
            palette_buffer[(i >> 1) + 144] = g_word_A5E379[v1 >> 1];
            v1 += 2;
        }
    }
}
