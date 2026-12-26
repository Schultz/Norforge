using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The controllers (bank 80), with the developers' second-controller helps, which a retail game never turns on.</summary>
public static unsafe class Joypad
{
    public static bool Pressed(Button any) => (joypad1_newkeys & (ushort)any) != 0;
    private static bool Held(Button all) => (joypad1_lastkeys & (ushort)all) == (ushort)all;

    public static void ReadJoypadInputs()  // 0x809459
    {
        ushort keys = ReadRegWord(JOY1L);
        joypad1_lastkeys = keys;
        joypad1_newkeys = (ushort)(keys & (joypad1_prev ^ keys));
        joypad1_newkeys2_UNUSED = joypad1_newkeys;
        if (keys != 0 && keys == joypad1_prev)
        {
            if (--joypad1_keyrepeat_ctr == 0)
            {
                joypad1_newkeys2_UNUSED = keys;
                joypad1_keyrepeat_ctr = joypad_ctr_repeat_next;
            }
        }
        else
            joypad1_keyrepeat_ctr = joypad_ctr_repeat_first;
        joypad1_prev = keys;
        if (enable_debug != 0)
            ReadDebugInputs();
    }

    private static void ReadDebugInputs()
    {
        ushort keys = ReadRegWord(JOY2L);
        joypad2_last = keys;
        joypad2_new_keys = (ushort)(keys & (joypad2_prev ^ keys));
        joypad2_newkeys2 = joypad2_new_keys;
        if (keys != 0 && keys == joypad2_prev)
        {
            if (--joypad2_keyrepeat_ctr == 0)
            {
                joypad2_newkeys2 = keys;
                joypad2_keyrepeat_ctr = joypad_ctr_repeat_next;
            }
        }
        else
            joypad2_keyrepeat_ctr = joypad_ctr_repeat_first;
        joypad2_prev = keys;

        if (is_uploading_apu == 0 && joypad1_lastkeys == (ushort)(Button.Select | Button.Start | Button.L | Button.R))
        {
            debug_disable_sounds = 0;
            GameLoop.SoftReset();
            return;
        }
        joypad_dbg_1 = 0;
        joypad_dbg_2 = 0;
        if ((joypad_dbg_flags & 0x4000) != 0)
            return;
        if (Held(Button.Select | Button.L))
        {
            joypad_dbg_1 = joypad1_newkeys;
            joypad1_lastkeys = 0;
            joypad1_newkeys = 0;
        }
        if (Held(Button.Select | Button.R))
        {
            joypad_dbg_2 = joypad1_newkeys;
            joypad1_lastkeys = 0;
            joypad1_newkeys = 0;
        }
        if ((joypad_dbg_2 & (ushort)Button.A) != 0)
            reg_NMITIMEN ^= 0x30;
        if ((joypad_dbg_2 & (ushort)Button.B) != 0)
        {
            joypad_dbg_flags ^= 0x8000;
            if (Sign16(joypad_dbg_flags))
            {
                (joypad_dbg_missiles_swap, samus_missiles) = (samus_missiles, 0);
                (joypad_dbg_super_missiles_swap, samus_super_missiles) = (samus_super_missiles, 0);
                (joypad_dbg_power_bombs_swap, samus_power_bombs) = (samus_power_bombs, 0);
            }
            else
            {
                samus_missiles = joypad_dbg_missiles_swap;
                samus_super_missiles = joypad_dbg_super_missiles_swap;
                samus_power_bombs = joypad_dbg_power_bombs_swap;
            }
        }
        if ((joypad_dbg_2 & (ushort)Button.X) != 0)
            joypad_dbg_flags ^= 0x2000;
    }
}
