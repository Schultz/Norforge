// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static void EnableAnimtiles()  // 0x878000
    {
        animtiles_enable_flag |= 0x8000;
    }

    public static void DisableAnimtiles()  // 0x87800B
    {
        animtiles_enable_flag &= 0x7fff;
    }

    public static void ClearAnimtiles()  // 0x878016
    {
        for (int i = 10; i >= 0; i -= 2)
            animtiles_ids[i >> 1] = 0;
    }

    public static void SpawnAnimtiles(ushort j)  // 0x878027
    {
        ushort v0 = j;
        ushort v1 = 10;
        while (animtiles_ids[v1 >> 1] != 0)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return;
        }
        int v2 = v1 >> 1;
        animtiles_ids[v2] = v0;
        animtiles_timers[v2] = 0;
        ushort* v3 = (ushort*)RomPtr(0x87, v0);
        animtiles_instr_list_ptrs[v2] = *v3;
        animtiles_src_ptr[v2] = 0;
        animtiles_sizes[v2] = v3[1];
        animtiles_vram_ptr[v2] = v3[2];
        animtiles_instr_timers[v2] = 1;
    }

    public static void AnimtilesHandler()  // 0x878064
    {
        if ((animtiles_enable_flag & 0x8000) != 0)
            for (int i = 10; i >= 0; i -= 2)
            {
                animtiles_object_index = (ushort)i;
                if (animtiles_ids[i >> 1] != 0)
                {
                    ProcessAnimtilesObject();
                    i = animtiles_object_index;
                }
            }
    }

    public static ushort CallAnimtilesInstr(uint ea, ushort j, ushort k)
    {
        switch (ea)
        {
            case Fn.AnimtilesInstr_Delete: return AnimtilesInstr_Delete(j, k);
            case Fn.AnimtilesInstr_Goto: return AnimtilesInstr_Goto(j, k);
            case Fn.AnimtilesInstr_GotoRel: return AnimtilesInstr_GotoRel(j, k);
            case Fn.AnimtilesInstr_DecrementTimerAndGoto: return AnimtilesInstr_DecrementTimerAndGoto(j, k);
            case Fn.AnimtilesInstr_DecrementTimerAndGotoRel: return AnimtilesInstr_DecrementTimerAndGotoRel(j, k);
            case Fn.AnimtilesInstr_SetTimer: return AnimtilesInstr_SetTimer(j, k);
            case Fn.AnimtilesInstr_QueueMusic: return AnimtilesInstr_QueueMusic(j, k);
            case Fn.AnimtilesInstr_QueueSfx1: return AnimtilesInstr_QueueSfx1(j, k);
            case Fn.AnimtilesInstr_QueueSfx2: return AnimtilesInstr_QueueSfx2(j, k);
            case Fn.AnimtilesInstr_QueueSfx3: return AnimtilesInstr_QueueSfx3(j, k);
            case Fn.AnimtilesInstr_GotoIfBossBitSet: return AnimtilesInstr_GotoIfBossBitSet(j, k);
            case Fn.AnimtilesInstr_SetBossBit: return AnimtilesInstr_SetBossBit(j, k);
            case Fn.AnimtilesInstr_GotoIfEventHappened: return AnimtilesInstr_GotoIfEventHappened(j, k);
            case Fn.AnimtilesInstr_SetEventHappened: return AnimtilesInstr_SetEventHappened(j, k);
            case Fn.AnimtilesInstr_WaitUntilAreaBossDead_DoubleRet: return AnimtilesInstr_WaitUntilAreaBossDead_DoubleRet(j, k);
            case Fn.AnimtilesInstr_GotoIfBossBitSetInArea: return AnimtilesInstr_GotoIfBossBitSetInArea(j, k);
            case Fn.AnimtilesInstr_SpawnTourianStatueEyeGlow: return AnimtilesInstr_SpawnTourianStatueEyeGlow(j, k);
            case Fn.AnimtilesInstr_SpawnTourianStatueSoul: return AnimtilesInstr_SpawnTourianStatueSoul(j, k);
            case Fn.AnimtilesInstr_GotoIfTourianStatueBusy: return AnimtilesInstr_GotoIfTourianStatueBusy(j, k);
            case Fn.AnimtilesInstr_TourianStatueSetState: return AnimtilesInstr_TourianStatueSetState(j, k);
            case Fn.AnimtilesInstr_TourianStatueClearState: return AnimtilesInstr_TourianStatueClearState(j, k);
            case Fn.AnimtilesInstr_Clear3PaletteColors: return AnimtilesInstr_Clear3PaletteColors(j, k);
            case Fn.AnimtilesInstr_SpawnPalfxObj: return AnimtilesInstr_SpawnPalfxObj(j, k);
            case Fn.AnimtilesInstr_Write8PaletteColors: return AnimtilesInstr_Write8PaletteColors(j, k);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void ProcessAnimtilesObject()  // 0x878085
    {
        ushort v0 = animtiles_object_index;
        int v1 = animtiles_object_index >> 1;
        if (animtiles_instr_timers[v1]-- == 1)
        {
            ushort v3 = animtiles_instr_list_ptrs[v1];
            ushort v5;
            while (true)
            {
                ushort* v4 = (ushort*)RomPtr(0x87, v3);
                v5 = *v4;
                if ((*v4 & 0x8000) == 0)
                    break;
                animtiles_instruction = *v4;
                v3 = CallAnimtilesInstr((uint)(v5 | 0x870000), v0, (ushort)(v3 + 2));
                if (v3 == 0)
                    return;
            }
            int v6 = v0 >> 1;
            animtiles_instr_timers[v6] = v5;
            animtiles_src_ptr[v6] = *((ushort*)RomPtr(0x87, v3) + 1);
            animtiles_instr_list_ptrs[v6] = (ushort)(v3 + 4);
        }
    }

    public static ushort AnimtilesInstr_Delete(ushort k, ushort j)  // 0x8780B2
    {
        animtiles_ids[k >> 1] = 0;
        return 0;
    }

    public static ushort AnimtilesInstr_Goto(ushort k, ushort j)  // 0x8780B7
    {
        return *(ushort*)RomPtr(0x87, j);
    }

    public static ushort AnimtilesInstr_GotoRel(ushort k, ushort j)  // 0x8780BC
    {
        animtiles_instruction = j;
        return (ushort)(j + (sbyte)*RomPtr(0x87, j));
    }

    public static ushort AnimtilesInstr_DecrementTimerAndGoto(ushort k, ushort j)  // 0x8780D4
    {
        int v2 = k >> 1;
        if (animtiles_timers[v2]-- == 1)
            return (ushort)(j + 2);
        else
            return AnimtilesInstr_Goto(k, j);
    }

    public static ushort AnimtilesInstr_DecrementTimerAndGotoRel(ushort k, ushort j)  // 0x8780DC
    {
        int v2 = k >> 1;
        if (animtiles_timers[v2]-- == 1)
            return (ushort)(j + 1);
        else
            return AnimtilesInstr_GotoRel(k, j);
    }

    public static ushort AnimtilesInstr_SetTimer(ushort k, ushort j)  // 0x8780E3
    {
        *((byte*)animtiles_timers + k) = *RomPtr(0x87, j);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_QueueMusic(ushort k, ushort j)  // 0x8780F0
    {
        byte* v2 = RomPtr(0x87, j);
        QueueMusic_Delayed8(*v2);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_QueueSfx1(ushort k, ushort j)  // 0x8780FC
    {
        byte* v2 = RomPtr(0x87, j);
        QueueSfx1_Max6(*v2);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_QueueSfx2(ushort k, ushort j)  // 0x878108
    {
        byte* v2 = RomPtr(0x87, j);
        QueueSfx2_Max6(*v2);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_QueueSfx3(ushort k, ushort j)  // 0x878114
    {
        byte* v2 = RomPtr(0x87, j);
        QueueSfx3_Max6(*v2);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_GotoIfBossBitSet(ushort k, ushort j)  // 0x878120
    {
        byte* v2 = RomPtr(0x87, j);
        ushort v3 = (ushort)(j + 1);
        if ((CheckBossBitForCurArea((byte)*(ushort*)v2) & 1) != 0)
            return AnimtilesInstr_Goto(k, v3);
        else
            return (ushort)(v3 + 2);
    }

    public static ushort AnimtilesInstr_SetBossBit(ushort k, ushort j)  // 0x878133
    {
        byte* v2 = RomPtr(0x87, j);
        SetBossBitForCurArea(*v2);
        return (ushort)(j + 1);
    }

    public static ushort AnimtilesInstr_GotoIfEventHappened(ushort k, ushort j)  // 0x87813F
    {
        ushort* v2 = (ushort*)RomPtr(0x87, j);
        ushort v3 = (ushort)(j + 2);
        if ((CheckEventHappened(*v2) & 1) != 0)
            return AnimtilesInstr_Goto(k, v3);
        else
            return (ushort)(v3 + 2);
    }

    public static ushort AnimtilesInstr_SetEventHappened(ushort k, ushort j)  // 0x878150
    {
        ushort* v2 = (ushort*)RomPtr(0x87, j);
        SetEventHappened(*v2);
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_WaitUntilAreaBossDead_DoubleRet(ushort k, ushort j)  // 0x8781BA
    {
        if ((CheckBossBitForCurArea(1) & 1) == 0)
        {
            animtiles_instr_timers[k >> 1] = 1;
            return 0;
        }
        return j;
    }

    public static ushort AnimtilesInstr_GotoIfBossBitSetInArea(ushort k, ushort j)  // 0x878303
    {
        byte* v2 = RomPtr(0x87, j);
        ushort v3 = (ushort)(j + 2);
        if ((*v2 & boss_bits_for_area[v2[1]]) != 0)
            return AnimtilesInstr_Goto(k, v3);
        else
            return (ushort)(v3 + 2);
    }

    public static ushort AnimtilesInstr_SpawnTourianStatueEyeGlow(ushort k, ushort j)  // 0x878320
    {
        ushort* v2 = (ushort*)RomPtr(0x87, j);
        SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueEyeGlow, *v2);
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_SpawnTourianStatueSoul(ushort k, ushort j)  // 0x87832F
    {
        ushort* v2 = (ushort*)RomPtr(0x87, j);
        SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueSoul, *v2);
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_GotoIfTourianStatueBusy(ushort k, ushort j)  // 0x87833E
    {
        if ((tourian_entrance_statue_animstate & 0x8000) == 0)
            return (ushort)(j + 2);
        else
            return AnimtilesInstr_Goto(k, j);
    }

    public static ushort AnimtilesInstr_TourianStatueSetState(ushort k, ushort j)  // 0x878349
    {
        tourian_entrance_statue_animstate |= *(ushort*)RomPtr(0x87, j);
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_TourianStatueClearState(ushort k, ushort j)  // 0x878352
    {
        tourian_entrance_statue_animstate &= (ushort)~*(ushort*)RomPtr(0x87, j);
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_Clear3PaletteColors(ushort k, ushort j)  // 0x87835B
    {
        int v2 = *(ushort*)RomPtr(0x87, j) >> 1;
        palette_buffer[v2] = 0;
        palette_buffer[v2 + 1] = 0;
        palette_buffer[v2 + 2] = 0;
        return (ushort)(j + 2);
    }

    public static ushort AnimtilesInstr_SpawnPalfxObj(ushort k, ushort j)  // 0x878372
    {
        ushort* v2 = (ushort*)RomPtr(0x87, j);
        SpawnPalfxObject(*v2);
        return (ushort)(j + 2);
    }

    private static readonly ConstTable<ushort> kAnimtilesInstr_Write8PaletteColors = Table<ushort>([
        0x3800, 0x7f58, 0x6ed5, 0x5a71, 0x49ee, 0x356a, 0x24e7, 0x1083,
    ], at: 0x87839C);
    public static ushort AnimtilesInstr_Write8PaletteColors(ushort k, ushort j)  // 0x87837F
    {
        ushort v2 = *(ushort*)RomPtr(0x87, j);
        for (int i = 0; i != 16; i += 2)
        {
            target_palettes[v2 >> 1] = kAnimtilesInstr_Write8PaletteColors[i >> 1];
            v2 += 2;
        }
        return (ushort)(j + 2);
    }
}
