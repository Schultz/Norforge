using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The game's frame, its states and its sound effects (bank 82).</summary>
/// <remarks>
/// Functions named _Async take several frames: they return true until they are done, and are called again the next
/// frame. Where they are is in the game's memory (coroutine_state_*), so that a saved state can continue one.
/// </remarks>
public static unsafe class GameLoop
{
    /// <summary>One frame of the game, up to and with the vertical blank. The picture's lines follow.</summary>
    public static void RunOneFrame()  // 0x828948
    {
        if (!RunOneFrameInner_Async())
            waiting_for_nmi = 1;
        Nmi.Vector_NMI();
    }

    private static bool RunOneFrameInner_Async()
    {
        int state = coroutine_state_0;
        if (state is >= 1 and <= 3)
        {
            if (Startup.Vector_RESET_Async())
                return true;
            state = 0;
        }
        if (state == 0)
        {
            coroutine_state_1 = coroutine_state_2 = coroutine_state_3 = coroutine_state_4 = 0;
            Joypad.ReadJoypadInputs();
            Hdma.HdmaObjectHandler();
            NextRandom();
            Sprites.ClearOamExt();
            oam_next_ptr = 0;
            nmi_copy_samus_halves = 0;
            nmi_copy_samus_top_half_src = 0;
            nmi_copy_samus_bottom_half_src = 0;
            // The state may change while its function waits: what continues is the state it began as
            coroutine_state_0 = (byte)(state = game_state + 10);
        }
        else if (state < 10)
            throw new InvalidOperationException($"coroutine_state_0 is {state}");

        if (CallGameState_Async(state - 10))
            return true;
        HandleSoundEffects();
        Sprites.ClearUnusedOam();
        joypad1_input_samusfilter = joypad1_lastkeys;
        coroutine_state_0 = 0;
        return false;
    }

    private static bool CallGameState_Async(int state)
    {
        switch (state)
        {
            case 0: GameState_0_Reset(); return false;
            case 1: Cinematic.GameState_1_OpeningCinematic(); return false;
            case 2: OptionsMenu.GameState_2_GameOptionsMenu(); return false;
            case 4: FileSelect.GameState_4_FileSelectMenus(); return false;
            case 30: Cinematic.GameState_30_Intro(); return false;
            case > 44: return false;   // a soft reset was asked for (0xffff): it begins the next frame
            default: return Unported.GameState(state);
        }
    }

    /// <summary>Back to the title, from the next frame.</summary>
    public static void SoftReset() => game_state = 0xffff;

    private static void GameState_0_Reset()  // 0x828AE4
    {
        UNUSED_word_7E0DF8 = 0;
        UNUSED_word_7E0DFA = 0;
        UNUSED_word_7E0DFC = 0;
        cinematic_function = Low(Fn.CinematicFunctionOpening);
        demo_set = 0;
        if (num_demo_sets == 4)
            demo_set = 3;
        ++game_state;
    }

    public static ushort NextRandom()  // 0x808111
    {
        int low = (byte)random_number * 5;
        int high = (byte)((random_number >> 8) * 5);
        int carry = (low >> 8) + high + 1;
        return random_number = (ushort)((carry >> 8) + ((byte)carry << 8 | (byte)low) + 17);
    }

    private static void HandleSoundEffects()
    {
        if ((sbyte)(sound_handler_downtime - 1) >= 0)
        {
            Lo(ref sound_handler_downtime)--;
            for (int i = 0; i < 3; i++)
            {
                Machine.WriteApu(i + 1, 0);
                sfx_cur[i] = 0;
            }
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            switch (sfx_state[i])
            {
                case 0: SendToApu(i); break;
                case 1:
                    ++sfx_state[i];
                    sfx_clear_delay[i] = 6;
                    break;
                case 2:
                    if (sfx_clear_delay[i]-- == 1)
                    {
                        sfx_cur[i] = 0;
                        ++sfx_state[i];
                    }
                    break;
                case 3:
                    sfx_state[i] = 0;
                    SendToApu(i);
                    break;
                case 4:
                    if (sfx_clear_delay[i]-- == 1)
                        sfx_state[i] = 0;
                    break;
            }
        }
    }

    private static void SendToApu(int i)  // 0x828A2C
    {
        if (sfx_readpos[i] == sfx_writepos[i])
            return;
        byte at = (byte)(sfx_readpos[i] + i * 16);
        byte sound = sfx1_queue[at];
        Machine.WriteApu(i + 1, sound);
        sfx_cur[i] = sound;
        sfx_readpos[i] = (byte)(at + 1 & 0xF);
        ++sfx_state[i];
    }
}
