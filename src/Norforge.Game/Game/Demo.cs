using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>Buttons pressed by a program in the ROM in place of the player: the demos, and the intro's scenes (bank 91).</summary>
public static unsafe class Demo
{
    /// <param name="program">Its definition, in bank 91.</param>
    public static void Start(ushort program)
    {
        // 0x918370
        demo_input_pre_instr = 0;
        demo_input_instr_timer = 0;
        demo_input_instr_ptr = 0;
        demo_timer_counter = 0;
        demo_input = 0;
        demo_input_new = 0;
        demo_input_prev = 0;
        demo_input_prev_new = 0;
        // 0x91834E
        samus_input_handler = Low(Fn.Samus_InputHandler_E91D);
        demo_enable = 0x8000;
        // 0x918395
        xray_angle = 0;
        demo_input_pre_instr = RomWord(0x91, program + 2);
        demo_input_instr_ptr = RomWord(0x91, program + 4);
        demo_input_instr_timer = 1;
    }
}
