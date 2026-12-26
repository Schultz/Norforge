using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>Colors that glow and cycle: up to eight at once, each with a small program in the ROM (bank 8D).</summary>
public static unsafe class PaletteFx
{
    public static void Enable() => flag_for_palette_fx_objects |= 0x8000;  // 0x8DC4C2
    public static void Disable() => flag_for_palette_fx_objects &= 0x7fff;  // 0x8DC4CD
    public static void ClearObjects() => new Span<ushort>(palettefx_ids, 8).Clear();  // 0x8DC4D8

    public static void Spawn(ushort id)  // 0x8DC4E9
    {
        for (int i = 7; i >= 0; i--)
        {
            if (palettefx_ids[i] != 0)
                continue;
            palettefx_ids[i] = id;
            palettefx_color_indexes[i] = 0;
            palettefx_pre_instr[i] = Low(Fn.PalPreInstr_nullsub_129);
            palettefx_instr_list_ptrs[i] = RomWord(0x8D, id + 2);
            palettefx_instr_timers[i] = 1;
            palettefx_timers[i] = 0;
            uint init = 0x8D0000u | RomWord(0x8D, id);
            if (init == Fn.PalInit_E1BC)
                palettefx_pre_instr[i] = Low(Fn.PalPreInstr_E1BC);
            else if (init != Fn.nullsub_131)
                GameCode.CallPalfxFunc(init, 0xffff, (ushort)(i * 2));
            return;
        }
    }

    public static void Handle()  // 0x8DC527
    {
        if (!Sign16(flag_for_palette_fx_objects))
            return;
        for (int i = 14; i >= 0; i -= 2)
        {
            palettefx_index = (ushort)i;
            if (palettefx_ids[i >> 1] != 0)
            {
                RunObject((ushort)i);
                i = palettefx_index;
            }
        }
    }

    private static void RunObject(ushort k)  // 0x8DC54A
    {
        uint pre = 0x8D0000u | palettefx_pre_instr[k >> 1];
        if (pre == Fn.PalPreInstr_E1BC)
        {
            // The intro's room of Mother Brain: ends with the scene
            if (cinematic_function == Low(Fn.CinematicFunction_Intro_Page2))
            {
                palettefx_instr_list_ptrs[k >> 1] = 0xE192;
                palettefx_instr_timers[k >> 1] = 1;
            }
        }
        else if (pre != Fn.PalPreInstr_nullsub_129)
            GameCode.CallPalFxPreInstr(pre, k);
        k = palettefx_index;
        if (palettefx_instr_timers[k >> 1]-- != 1)
            return;
        ushort j = palettefx_instr_list_ptrs[k >> 1], word;
        while (Sign16(word = RomWord(0x8D, j)))
        {
            (k, j) = CallInstr(0x8D0000u | word, k, (ushort)(j + 2));
            if (j == 0)
                return;
        }
        // How long, then the colors, until an instruction ends them
        palettefx_instr_timers[k >> 1] = word;
        ushort color = palettefx_color_indexes[k >> 1];
        do
        {
            while (!Sign16(word = RomWord(0x8D, j + 2)))
            {
                palette_buffer[color >> 1] = word;
                color += 2;
                j += 2;
            }
            (color, j) = CallInstr(0x8D0000u | word, color, j);
        } while (j != 0);
    }

    private static (ushort K, ushort J) CallInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.PalInstr_Wait:
                palettefx_instr_list_ptrs[palettefx_index >> 1] = (ushort)(j + 4);
                return (0, 0);
            case Fn.PalInstr_Delete:
                palettefx_ids[k >> 1] = 0;
                return (k, 0);
            case Fn.PalInstr_Goto:
                return (k, RomWord(0x8D, j));
            case Fn.PalInstr_SetColorIndex:
                palettefx_color_indexes[k >> 1] = RomWord(0x8D, j);
                return (k, (ushort)(j + 2));
            default:
                PairU16 next = GameCode.CallPalInstr(ea, k, j);
                return (next.k, next.j);
        }
    }
}
