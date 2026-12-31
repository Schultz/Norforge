// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static void PalPreInstr_nullsub_129(ushort k)  // 0x8DC526
    {
    }

    public static PairU16 PalInstr_Wait(ushort k, ushort j)  // 0x8DC595
    {
        palettefx_instr_list_ptrs[palettefx_index >> 1] = (ushort)(j + 4);
        return MakePairU16(0, 0);
    }

    public static PairU16 PalInstr_ColorPlus2(ushort k, ushort j)  // 0x8DC599
    {
        return MakePairU16((ushort)(k + 4), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ColorPlus3(ushort k, ushort j)  // 0x8DC5A2
    {
        return MakePairU16((ushort)(k + 6), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ColorPlus4(ushort k, ushort j)  // 0x8DC5AB
    {
        return MakePairU16((ushort)(k + 8), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ColorPlus8(ushort k, ushort j)  // 0x8DC5B4
    {
        return MakePairU16((ushort)(k + 16), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ColorPlus9(ushort k, ushort j)  // 0x8DC5BD
    {
        return MakePairU16((ushort)(k + 18), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ColorPlus15(ushort k, ushort j)  // 0x8DC5C6
    {
        return MakePairU16((ushort)(k + 30), (ushort)(j + 2));
    }

    public static PairU16 PalInstr_Delete(ushort k, ushort j)  // 0x8DC5CF
    {
        palettefx_ids[k >> 1] = 0;
        return MakePairU16(k, 0);
    }

    public static PairU16 PalInstr_SetPreInstr(ushort k, ushort j)  // 0x8DC5D4
    {
        palettefx_pre_instr[k >> 1] = *(ushort*)RomPtr(0x8D, j);
        return MakePairU16(k, (ushort)(j + 2));
    }

    public static PairU16 PalInstr_ClearPreInstr(ushort k, ushort j)  // 0x8DC5DD
    {
        palettefx_pre_instr[k >> 1] = addr_locret_8DC5E3;
        return MakePairU16(k, j);
    }

    public static PairU16 PalInstr_Goto(ushort k, ushort j)  // 0x8DC61E
    {
        ushort v2 = *(ushort*)RomPtr(0x8D, j);
        return MakePairU16(k, v2);
    }

    public static PairU16 PalInstr_DecTimerGoto(ushort k, ushort j)  // 0x8DC639
    {
        PairU16 v4;
        int v2 = k >> 1;
        if (palettefx_timers[v2]-- == 1)
            return MakePairU16(k, (ushort)(j + 2));
        v4 = PalInstr_Goto(k, j);
        return MakePairU16(v4.k, v4.j);
    }

    public static PairU16 PalInstr_SetTimer(ushort k, ushort j)  // 0x8DC648
    {
        *((byte*)palettefx_timers + k) = *RomPtr(0x8D, j);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static PairU16 PalInstr_SetColorIndex(ushort k, ushort j)  // 0x8DC655
    {
        palettefx_color_indexes[k >> 1] = *(ushort*)RomPtr(0x8D, j);
        return MakePairU16(k, (ushort)(j + 2));
    }

    public static PairU16 PalInstr_QueueMusic(ushort k, ushort j)  // 0x8DC65E
    {
        byte* v2 = RomPtr(0x8D, j);
        QueueMusic_Delayed8(*v2);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static PairU16 PalInstr_QueueSfx1(ushort k, ushort j)  // 0x8DC66A
    {
        ushort* v2 = (ushort*)RomPtr(0x8D, j);
        QueueSfx1_Max6(*v2);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static PairU16 PalInstr_QueueSfx2(ushort k, ushort j)  // 0x8DC673
    {
        ushort* v2 = (ushort*)RomPtr(0x8D, j);
        QueueSfx2_Max6(*v2);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static PairU16 PalInstr_QueueSfx3(ushort k, ushort j)  // 0x8DC67C
    {
        ushort* v2 = (ushort*)RomPtr(0x8D, j);
        QueueSfx3_Max6(*v2);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static void PalInit_E1BC(ushort k, ushort j)  // 0x8DE204
    {
        palettefx_pre_instr[j >> 1] = Low(Fn.PalPreInstr_E1BC);
    }

    public static void PalPreInstr_E1BC(ushort k)  // 0x8DE20B
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Page2))
        {
            int v1 = k >> 1;
            palettefx_instr_list_ptrs[v1] = addr_off_8DE192;
            palettefx_instr_timers[v1] = 1;
        }
    }

    public static void PalPreInstr_CheckEnemy0Health(ushort k)  // 0x8DE2E0
    {
        if (enemy_data[0].health == 0)
            palettefx_ids[k >> 1] = 0;
    }

    public static void PalPreInstr_SamusInHeat(ushort k)  // 0x8DE379
    {
        if ((equipped_items & Code(0x8DE37C, 0x21)) == 0)
        {
            AddToHiLo(Ptr(ref samus_periodic_damage), Ptr(ref samus_periodic_subdamage), Code(0x8DE385, 0x4000));
            if ((nmi_frame_counter_word & 7) == 0 && samus_health > 0x46)
                QueueSfx3_Max6(0x2D);
        }
        if (samus_in_heat_palfx_index != samus_in_heat_palettefx_prev_index)
        {
            samus_in_heat_palettefx_prev_index = samus_in_heat_palfx_index;
            ushort v2 = (ushort)(2 * samus_in_heat_palfx_index);
            ushort v4;
            int v3 = k >> 1;
            palettefx_instr_timers[v3] = 1;
            if ((equipped_items & 0x20) != 0)
                v4 = addr_off_8DE3E0;
            else if ((equipped_items & 1) != 0)
                v4 = addr_off_8DE400;
            else
                v4 = addr_off_8DE420;
            palettefx_instr_list_ptrs[v3] = *(ushort*)&RomPtr(0x8D, v4)[v2];
        }
    }

    public static void PalInit_F761_Norfair1(ushort k, ushort j)  // 0x8DE440
    {
        ushort v2;
        if ((equipped_items & 0x20) != 0)
            v2 = addr_off_8DE8B6;
        else if ((equipped_items & 1) != 0)
            v2 = addr_off_8DE68A;
        else
            v2 = addr_kPalfxInstrList_E45E;
        palettefx_instr_list_ptrs[j >> 1] = v2;
    }

    public static void PalPreInstr_SwitchIfYpos(ushort k)  // 0x8DEC59
    {
        if (samus_y_pos < 0x380)
        {
            int v2 = k >> 1;
            palettefx_instr_timers[v2] = 1;
            palettefx_instr_list_ptrs[v2] = addr_word_8DEB43;
        }
    }

    public static void PalPreInstr_SwitchIfYpos2(ushort k)  // 0x8DED84
    {
        if (samus_y_pos < 0x380)
        {
            int v2 = k >> 1;
            palettefx_instr_timers[v2] = 1;
            palettefx_instr_list_ptrs[v2] = addr_word_8DEC76;
        }
    }

    public static void PalPreInstr_DeletePalfxIfMinibossDead(ushort k)  // 0x8DEEC5
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 2) != 0)
            palettefx_ids[k >> 1] = 0;
    }

    public static PairU16 PalInstr_SetPalfxIndex(ushort k, ushort j)  // 0x8DF1C6
    {
        samus_in_heat_palfx_index = *RomPtr(0x8D, j);
        return MakePairU16(k, (ushort)(j + 1));
    }

    public static void PalPreInstr_F621(ushort k)  // 0x8DF621
    {
        if (*(ushort*)((byte*)Ptr(ref flag_for_palette_fx_objects) + k) != 0)
            palettefx_ids[k >> 1] = 0;
    }

    public static void PalInit_F779_Brinstar8(ushort k, ushort j)  // 0x8DF730
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 2) != 0)
            palettefx_ids[j >> 1] = 0;
    }

    public static void CallPalFxPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.PalPreInstr_nullsub_129: PalPreInstr_nullsub_129(k); return;
            case Fn.PalPreInstr_E1BC: PalPreInstr_E1BC(k); return;
            case Fn.PalPreInstr_CheckEnemy0Health: PalPreInstr_CheckEnemy0Health(k); return;
            case Fn.PalPreInstr_SamusInHeat: PalPreInstr_SamusInHeat(k); return;
            case Fn.PalPreInstr_DeletePalfxIfMinibossDead: PalPreInstr_DeletePalfxIfMinibossDead(k); return;
            case Fn.PalPreInstr_SwitchIfYpos: PalPreInstr_SwitchIfYpos(k); return;
            case Fn.PalPreInstr_SwitchIfYpos2: PalPreInstr_SwitchIfYpos2(k); return;
            case Fn.PalPreInstr_F621: PalPreInstr_F621(k); return;
            default: Unreachable(); break;
        }
    }

    public static PairU16 CallPalInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.PalInstr_Wait: return PalInstr_Wait(k, j);
            case Fn.PalInstr_ColorPlus2: return PalInstr_ColorPlus2(k, j);
            case Fn.PalInstr_ColorPlus3: return PalInstr_ColorPlus3(k, j);
            case Fn.PalInstr_ColorPlus4: return PalInstr_ColorPlus4(k, j);
            case Fn.PalInstr_ColorPlus8: return PalInstr_ColorPlus8(k, j);
            case Fn.PalInstr_ColorPlus9: return PalInstr_ColorPlus9(k, j);
            case Fn.PalInstr_ColorPlus15: return PalInstr_ColorPlus15(k, j);
            case Fn.PalInstr_Delete: return PalInstr_Delete(k, j);
            case Fn.PalInstr_SetPreInstr: return PalInstr_SetPreInstr(k, j);
            case Fn.PalInstr_ClearPreInstr: return PalInstr_ClearPreInstr(k, j);
            case Fn.PalInstr_Goto: return PalInstr_Goto(k, j);
            case Fn.PalInstr_DecTimerGoto: return PalInstr_DecTimerGoto(k, j);
            case Fn.PalInstr_SetTimer: return PalInstr_SetTimer(k, j);
            case Fn.PalInstr_SetColorIndex: return PalInstr_SetColorIndex(k, j);
            case Fn.PalInstr_QueueMusic: return PalInstr_QueueMusic(k, j);
            case Fn.PalInstr_QueueSfx1: return PalInstr_QueueSfx1(k, j);
            case Fn.PalInstr_QueueSfx2: return PalInstr_QueueSfx2(k, j);
            case Fn.PalInstr_QueueSfx3: return PalInstr_QueueSfx3(k, j);
            case Fn.PalInstr_SetPalfxIndex: return PalInstr_SetPalfxIndex(k, j);
            default:
                Unreachable();
                return new PairU16 { k = 0, j = 0 };
        }
    }

    public static void CallPalfxFunc(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.nullsub_131: return;
            case Fn.PalInit_E1BC: PalInit_E1BC(k, j); return;
            case Fn.PalInit_F761_Norfair1: PalInit_F761_Norfair1(k, j); return;
            case Fn.PalInit_F779_Brinstar8: PalInit_F779_Brinstar8(k, j); return;
            default: Unreachable(); break;
        }
    }
}
