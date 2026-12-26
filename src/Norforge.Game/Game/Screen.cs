using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;

namespace Norforge.SuperMetroid;

/// <summary>The picture's brightness (bank 80).</summary>
public static unsafe class Screen
{
    /// <summary>From 0 to 15, whether or not the picture is off.</summary>
    public static int Brightness => reg_INIDISP & 0xF;

    public static void Off() => reg_INIDISP |= 0x80;
    public static void On() => reg_INIDISP &= 0x7f;

    /// <summary>A step darker every screen_fade_delay + 1 frames, then off.</summary>
    public static void FadeOut()  // 0x808924
    {
        if (Waits() || Brightness == 0)
            return;
        reg_INIDISP = (byte)(Brightness == 1 ? 0x80 : Brightness - 1);
    }

    public static void FadeIn()  // 0x80894D
    {
        if (!Waits() && Brightness != 15)
            reg_INIDISP = (byte)(Brightness + 1);
    }

    private static bool Waits()
    {
        if (!Rtl.Sign16(screen_fade_counter - 1))
        {
            --screen_fade_counter;
            return true;
        }
        screen_fade_counter = screen_fade_delay;
        return false;
    }

    public static void ResetFade()
    {
        screen_fade_delay = 0;
        screen_fade_counter = 0;
    }
}
