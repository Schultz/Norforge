using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>Effects that change registers from line to line of the picture: up to six at once, each with a small
/// program in the ROM (bank 88).</summary>
public static unsafe class Hdma
{
    public static void EnableHdmaObjects() => hdma_objects_enable_flag |= 0x8000;  // 0x888288

    public static void DisableHdmaObjects() => hdma_objects_enable_flag &= 0x7fff;  // 0x888293

    /// <summary>Ends them all, now.</summary>
    public static void Clear()  // 0x88829E
    {
        WriteReg(MDMAEN, 0);
        WriteReg(HDMAEN, ref reg_HDMAEN, 0);
        new Span<ushort>(hdma_object_channels_bitmask, 6).Clear();
    }

    /// <param name="bank">Where its program is.</param>
    /// <param name="target">The register written, from 0x2100.</param>
    public static void SpawnHdmaObject(int bank, byte control, byte target, ushort program)  // 0x888435
    {
        for (int i = 0; i < 6; i++)
        {
            if (hdma_object_channels_bitmask[i] != 0)
                continue;
            int registers = 0x20 + i * 0x10;   // DMA channels 2 to 7
            hdma_object_pre_instructions[i] = Low(Fn.nullsub_293);
            hdma_object_pre_instruction_bank[i] = 0x88;
            hdma_object_instruction_list_pointers[i] = program;
            hdma_object_instruction_timers[i] = 1;
            hdma_object_timers[i] = 0;
            hdma_object_A[i] = 0;
            hdma_object_B[i] = 0;
            hdma_object_C[i] = 0;
            hdma_object_D[i] = 0;
            hdma_object_channels_bitmask[i] = (ushort)(4 << i);
            hdma_object_bank_slot[i] = (ushort)(bank << 8 | registers);
            WriteRegWord(DMAP0 + registers, control | target << 8);
            return;
        }
    }

    public static void HdmaObjectHandler()  // 0x8884B9
    {
        Sound.HandleMusicQueue();
        if (time_is_frozen_flag == 0 && (power_bomb_explosion_status & 0x4000) != 0)
        {
            power_bomb_explosion_status = 0x8000;
            SpawnHdmaObject(0x88, 0x40, 0x28, 0x8ace);
            SpawnHdmaObject(0x88, 0x40, 0x29, 0x8b80);
        }
        fx_layer_blending_config_c = fx_layer_blending_config_a;
        if (!Sign16(hdma_objects_enable_flag))
            return;
        reg_HDMAEN = 0;
        int i = 0;
        do
        {
            hdma_object_index = (ushort)i;
            byte channel = (byte)hdma_object_channels_bitmask[i >> 1];
            if (channel != 0)
            {
                reg_HDMAEN |= channel;
                RunObject((ushort)i);
                i = hdma_object_index;
            }
            i += 2;
        } while (i != 12);
        if ((fx_layer_blending_config_c & 0xF0FF) != 0)
            GameCode.LayerBlendingHandler();
    }

    private static void RunObject(ushort k)  // 0x88851C
    {
        int i = k >> 1;
        CallPreInstr((uint)((byte)hdma_object_pre_instruction_bank[i] << 16 | hdma_object_pre_instructions[i]), k);
        if (hdma_object_instruction_timers[i]-- != 1)
            return;
        byte* bank = RomBankBase(hdma_object_bank_slot[i] >> 8);
        byte* p = bank + hdma_object_instruction_list_pointers[i];
        while (Sign16(Word(p)))
        {
            p = CallInstr(0x880000u | Word(p), k, p + 2);
            if ((nuint)p < 0x10000)   // the C gives an address in the bank in place of a pointer; 0: stop here
            {
                if (p == null)
                    return;
                p = bank + (nuint)p;
            }
        }
        hdma_object_instruction_timers[i] = Word(p);
        hdma_object_table_pointers[i] = Word(p + 2);
        hdma_object_instruction_list_pointers[i] = (ushort)(p + 4 - bank);
    }

    private static void CallPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_56 or Fn.nullsub_293 or Fn.nullsub_309 or Fn.nullsub_357: return;
            case Fn.HdmaobjPreInstr_Backdrop_TitleSequenceGradient:
                ConfigureTitleSequenceGradientHDMA();
                EndWithTitle();
                return;
            case Fn.HdmaobjPreInstr_IntroCutsceneCrossfade:
                if (eproj_x_pos[0] == 1)   // cinematic_var13: the scene's last frame
                    GoOn();
                return;
            case Fn.HdmaobjPreInstr_ColorMathControlB_TitleGradient: EndWithTitle(); return;
            default: GameCode.CallHdmaobjPreInstr(ea, k); return;
        }
    }

    private static byte* CallInstr(uint ea, ushort k, byte* p)
    {
        int i = k >> 1;
        switch (ea)
        {
            case Fn.nullsub_112: return p;
            case Fn.HdmaobjInstr_SetPreInstr:
                hdma_object_pre_instructions[i] = Word(p);
                Lo(ref hdma_object_pre_instruction_bank[i]) = p[2];
                return p + 3;
            case Fn.HdmaobjInstr_SetHdmaTableBank:
                WriteReg((byte)hdma_object_bank_slot[i] + A1B0, *p);
                return p + 1;
            case Fn.HdmaobjInstr_Delete:
                hdma_object_channels_bitmask[i] = 0;
                return null;
            case Fn.HdmaobjInstr_Sleep:
                hdma_object_instruction_list_pointers[i] = (ushort)(p - RomBankBase(hdma_object_bank_slot[i] >> 8) - 2);
                return null;
            case Fn.HdmaobjInsr_ConfigTitleSequenceGradientHDMA:
                reg_CGWSEL = 0;
                ConfigureTitleSequenceGradientHDMA();
                return p;
            default: return GameCode.CallHdmaobjInstr(ea, k, p);
        }
    }

    // ---- The title: the picture darker towards its top and bottom ----

    public static void SpawnTitleScreenGradientObjs()  // 0x88EB58
    {
        SpawnHdmaObject(0x88, 0x00, 0x32, 0xeb73);
        SpawnHdmaObject(0x88, 0x00, 0x31, 0xeb85);
    }

    /// <summary>The gradient's table goes with how near the picture is.</summary>
    private static void ConfigureTitleSequenceGradientHDMA()  // 0x8BA00A
    {
        ushort table = RomWord(0x8c, 0xbc5d + (cinematic_var6 >> 4 & 0xF) * 2);
        for (int i = 0; ; i++)
            if ((hdma_table_1[i] = RomWord(0x8c, table + i * 2)) == 0)
                return;
    }

    /// <summary>When the title starts again, or a demo begins, the programs go on to their end.</summary>
    private static void EndWithTitle()
    {
        if (cinematic_function == Low(Fn.CinematicFunctionOpening))
            GoOn();
    }

    /// <summary>The intro: its text in front of the scene that comes or goes.</summary>
    public static void SpawnIntroCrossfade() => SpawnHdmaObject(0x88, 0x00, 0x31, 0xec03);  // 0x88EBF0

    /// <summary>The object that is running does not sleep any more.</summary>
    private static void GoOn()
    {
        int i = hdma_object_index >> 1;
        hdma_object_instruction_list_pointers[i] += 2;
        hdma_object_instruction_timers[i] = 1;
    }
}
