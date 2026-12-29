using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>
/// How Ridley and the baby Metroid fly to a point: faster the farther they are from it, and braking harder when they are on
/// their way from it. The original adds several times without clearing the carry between, which gives one more when the
/// speed goes past zero; sm's C leaves that out, and Ridley is then elsewhere after some seconds.
/// </summary>
public static unsafe partial class GameCode
{
    public static void Ridley_Func_104(ushort k, ushort j, ushort a, ushort r18, ushort r20)  // 0xA6D526
    {
        ushort slowness = (ushort)(16 - j);   // 0xA6D61F
        Ridley_Func_105(k, r18, slowness, a);
        Enemy_Ridley* E = Get_Ridley(k);
        SpeedTowards(ref E->ridley_var_C, E->@base.y_pos, r20, slowness, 0x500, a);
    }

    public static void Ridley_Func_105(ushort k, ushort r18, ushort r24, ushort r26)  // 0xA6D5A9
    {
        Enemy_Ridley* E = Get_Ridley(k);
        SpeedTowards(ref E->ridley_var_B, E->@base.x_pos, r18, r24, 0x500, r26);
    }

    public static void Ridley_Func_106(ushort k, ushort j, ushort r18, ushort r20)  // 0xA6D62F
    {
        ushort slowness = (ushort)(16 - j);   // 0xA6D712
        Ridley_Func_107(k, r18, slowness);
        Enemy_Ridley* E = Get_Ridley(k);
        SpeedTowards(ref E->ridley_var_C, E->@base.y_pos, r20, slowness, 0x500, null);
    }

    public static void Ridley_Func_107(ushort k, ushort r18, ushort r24)  // 0xA6D6A6
    {
        Enemy_Ridley* E = Get_Ridley(k);
        SpeedTowards(ref E->ridley_var_B, E->@base.x_pos, r18, r24, 0x500, null);
    }

    public static void Shitroid_GraduallyAccelerateTowardsPt(ushort k, ushort j, ushort r18, ushort r20, ushort r26)  // 0xA9F46B
    {
        ushort slowness = (ushort)(16 - j);   // 0xA9F56A
        Shitroid_GraduallyAccelerateHoriz(k, r18, slowness, r26);
        Enemy_Shitroid* E = Get_Shitroid(k);
        SpeedTowards(ref E->shitr_var_C, E->@base.y_pos, r20, slowness, 0x500, 0);
    }

    public static void Shitroid_GraduallyAccelerateHoriz(ushort k, ushort r18, ushort r24, ushort r26)  // 0xA9F4E6
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        int brake = 0;
        if ((Shitroid_CheckIfOnScreen(k) & 1) != 0)   // it is not
            brake = (short)(E->@base.x_pos - r18) < 0 ? r26 + 1 : r26;   // the carry says so, and is added too
        SpeedTowards(ref E->shitr_var_B, E->@base.x_pos, r18, r24, 0x800, brake);
    }

    /// <param name="brake">Added, with 8 more, when it goes the wrong way; null: the step once more instead.</param>
    private static void SpeedTowards(ref ushort speed, ushort at, ushort to, ushort slowness, int most, int? brake)
    {
        short off = (short)(at - to);
        if (off == 0)
            return;
        bool up = off < 0;
        ushort step = Math.Max((ushort)1, SnesDivide((ushort)(up ? -off : off), (byte)slowness));
        bool carry = at >= to;
        int times = 1;
        ushort now = speed;
        if (up == (short)now < 0)
        {
            times = 3;
            if (brake is { } more)
            {
                times = 2;
                now = (ushort)(up ? now + more : now - more);
                carry = up ? now + 8 > 0xFFFF : now >= 8;
                now = (ushort)(up ? now + 8 : now - 8);
            }
        }
        for (; times > 0; times--)
        {
            int sum = now + (up ? step : (ushort)~step) + (carry ? 1 : 0);   // ADC, SBC
            carry = sum > 0xFFFF;
            now = (ushort)sum;
        }
        if (up ? !Sign16((ushort)(now - most)) : Sign16((ushort)(now + most)))
            now = (ushort)(up ? most : -most);
        speed = now;
    }
}
