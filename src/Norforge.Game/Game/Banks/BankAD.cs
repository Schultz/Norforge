// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<void>[] funcs_BE56D =
    [
        &MotherBrain_CalcHdma_Down, &MotherBrain_CalcHdma_BeamAimedRight2, null, null, null,
        &MotherBrain_CalcHdma_BeamAimedUp, &MotherBrain_CalcHdma_BeamAimedUp, null, null, null,
        &MotherBrain_CalcHdma_BeamAimedUp, &nullsub_341, &MotherBrain_CalcHdma_Down, null, null,
        &MotherBrain_CalcHdma_Down,
    ];
    private static readonly delegate*<ushort, ushort, void>[] off_ADE024 =
    [
        &MotherBrain_CalcHdma_Up_UpRight, &MotherBrain_CalcHdma_Up_Up, null, &MotherBrain_CalcHdma_Up_UpLeft,
    ];
    private static readonly delegate*<ushort, ushort, void>[] g_off_ADE20E =
    [
        &MotherBrain_CalcHdma_Down_DownRight, null, &MotherBrain_CalcHdma_Down_Down,
        &MotherBrain_CalcHdma_Down_DownLeft,
    ];
    private static ushort* kMotherBrain_FadePalToBlack => (ushort*)RomPtr(0xADE9E8);
    private static ushort* kMotherBrain_FadeToGray_Drained => (ushort*)RomPtr(0xADEF87);
    private static ushort* kMotherBrain_FadeToGray_RealDeath => (ushort*)RomPtr(0xADF107);
    private static ushort* kMotherBrain_HealthBasedPalettes_BackLeg => (ushort*)RomPtr(0xADE742);
    private static ushort* kMotherBrain_HealthBasedPalettes_Brain => (ushort*)RomPtr(0xADE6A2);
    private static ushort* kMotherBrain_Phase3_TurnLightsBackOn => (ushort*)RomPtr(0xADF273);
    private static ushort* kMotherBrain_TransitionToFromGrey_Decr => (ushort*)RomPtr(0xADED9C);
    private static ushort* kMotherBrain_TransitionToFromGrey_Incr => (ushort*)RomPtr(0xADED8A);

    public static void nullsub_341()
    {
    }

    public static void MotherBrain_CalcHdma()  // 0xADDE00
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        ushort r18 = (ushort)((byte)(E->mbn_var_33 >> 8) >> 1);
        E->mbn_var_3A = (ushort)(E->mbn_var_31 - r18);
        E->mbn_var_3B = (ushort)(r18 + E->mbn_var_31);
        ushort v2 = (ushort)(*(ushort*)((byte*)&E1->@base.enemy_ptr + 1) + 3584 & 0xFF00);
        E->mbn_var_3C = v2;
        E->mbn_var_3E = v2;
        ushort v3 = (ushort)(E1->@base.y_pos + 5);
        E->mbn_var_3D = v3;
        E->mbn_var_3F = v3;
        r18 = (ushort)(4 * (E->mbn_var_3A & 0xC0));
        int i = (r18 | E->mbn_var_3B & 0xC0) >> 6;
        funcs_BE56D[Within(i, funcs_BE56D.Length)]();
    }

    public static void MotherBrain_CalcHdma_BeamAimedRight2()  // 0xADDE7F
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        MotherBrain_CalcHdma_BeamAimedRight(E->mbn_var_3C, E->mbn_var_3E);
        *(ushort*)mother_brain_indirect_hdma = 16;
        *(ushort*)&mother_brain_indirect_hdma[1] = 0x9c00;
        *(ushort*)&mother_brain_indirect_hdma[3] = 16;
        *(ushort*)&mother_brain_indirect_hdma[4] = 0x9c03;
        *(ushort*)&mother_brain_indirect_hdma[6] = 240;
        *(ushort*)&mother_brain_indirect_hdma[7] = 0x9d04;
        *(ushort*)&mother_brain_indirect_hdma[9] = 244;
        *(ushort*)&mother_brain_indirect_hdma[10] = 0x9dec;
        *(ushort*)&mother_brain_indirect_hdma[12] = 0;
    }

    public static void MotherBrain_CalcHdma_BeamAimedRight(ushort r22, ushort r24)  // 0xADDECE
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)E->mbn_var_3A];
        ushort r20 = kTanTable[(byte)E->mbn_var_3B];
        ushort mbn_var_3F = E->mbn_var_3F;
        ushort* v2 = hdma_table_2 + (mbn_var_3F - 32) + 1;
        v2[1] = 255;
        v2[2] = 255;
        ushort* v8 = v2;
        do
        {
            ushort v4 = (ushort)(r20 + r24);
            if (__CFADD__uint16(r20, r24))
                break;
            r24 += r20;
            *v2-- = (ushort)((byte)(v4 >> 8) | 0xFF00);
            --mbn_var_3F;
        }
        while (mbn_var_3F != 32);
        do
        {
            *v2-- = 255;
            --mbn_var_3F;
        }
        while (mbn_var_3F != 32);
        ushort* v5 = v8 + 1;
        ushort var_3F = gRam8000_Default(0)->var_3F;
        while (true)
        {
            ushort v7 = (ushort)(r18 + r22);
            if (__CFADD__uint16(r18, r22))
                break;
            r22 += r18;
            *v5++ = (ushort)((byte)(v7 >> 8) | 0xFF00);
            if (++var_3F == 232)
                return;
        }
        do
        {
            *v5++ = 255;
            ++var_3F;
        }
        while (var_3F != 232);
    }

    public static void MotherBrain_CalcHdma_BeamAimedUp()
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        off_ADE024[E->mbn_var_3A >> 6 & 2 | E->mbn_var_3B >> 7 & 1](E->mbn_var_3C, E->mbn_var_3E);
        *(ushort*)mother_brain_indirect_hdma = 16;
        *(ushort*)&mother_brain_indirect_hdma[1] = 0x9d00;
        *(ushort*)&mother_brain_indirect_hdma[3] = 16;
        *(ushort*)&mother_brain_indirect_hdma[4] = 0x9d02;
        ushort v2 = (ushort)(E->mbn_var_3D - 32);
        if (v2 >= 0x80)
        {
            *(ushort*)&mother_brain_indirect_hdma[6] = (ushort)(v2 - 127 | 0x80);
            *(ushort*)&mother_brain_indirect_hdma[7] = 0x9d04;
            *(ushort*)&mother_brain_indirect_hdma[9] = 255;
            *(ushort*)&mother_brain_indirect_hdma[10] = (ushort)(2 * (v2 - 127) - 25340);
            *(ushort*)&mother_brain_indirect_hdma[12] = 127;
            *(ushort*)&mother_brain_indirect_hdma[13] = (ushort)(2 * (v2 - 127) - 25340 + 254);
            *(ushort*)&mother_brain_indirect_hdma[15] = 0;
        }
        else
        {
            *(ushort*)&mother_brain_indirect_hdma[6] = (ushort)(v2 | 0x80);
            *(ushort*)&mother_brain_indirect_hdma[7] = 0x9d04;
            *(ushort*)&mother_brain_indirect_hdma[9] = 127;
            *(ushort*)&mother_brain_indirect_hdma[10] = (ushort)(2 * v2 - 25340);
            *(ushort*)&mother_brain_indirect_hdma[12] = 0;
        }
    }

    public static void MotherBrain_CalcHdma_Up_UpRight(ushort r22, ushort r24)  // 0xADE02C
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)E->mbn_var_3B];
        ushort r20 = kTanTable[(byte)E->mbn_var_3A];
        ushort mbn_var_3D = E->mbn_var_3D;
        ushort* v2 = hdma_table_2 + (mbn_var_3D - 32) + 1;
        v2[1] = 255;
        v2[2] = 255;
        do
        {
            ushort v4 = (ushort)(r18 + r22);
            if (__CFADD__uint16(r18, r22))
                v4 = 0xffff;
            r22 = v4;
            ushort R36 = (ushort)(v4 >> 8 & 0xff);
            ushort v7 = (ushort)(r20 + r24);
            if (__CFADD__uint16(r20, r24))
                v7 = 0xffff;
            r24 = v7;
            ushort v8 = (ushort)(R36 | v7 & 0xFF00);
            if (v8 == 0xffff)
                v8 = 255;
            *v2-- = v8;
            --mbn_var_3D;
        }
        while (mbn_var_3D != 32);
    }

    public static void MotherBrain_CalcHdma_Up_Up(ushort r22, ushort r24)  // 0xADE0A6
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)-(byte)E->mbn_var_3B];
        ushort r20 = kTanTable[(byte)E->mbn_var_3A];
        ushort mbn_var_3D = E->mbn_var_3D;
        ushort* v2 = hdma_table_2 + (mbn_var_3D - 32) + 1;
        v2[1] = 255;
        v2[2] = 255;
        do
        {
            ushort v4 = (ushort)(r22 - r18);
            if (r22 < r18)
                v4 = 0;
            r22 = v4;
            ushort r26 = (byte)(v4 >> 8);
            ushort v7 = (ushort)(r20 + r24);
            if (__CFADD__uint16(r20, r24))
                v7 = 0xffff;
            r24 = v7;
            ushort v8 = (ushort)(r26 | v7 & 0xFF00);
            if (v8 == 0xffff)
                v8 = 255;
            *v2-- = v8;
            --mbn_var_3D;
        }
        while (mbn_var_3D != 32);
    }

    public static void MotherBrain_CalcHdma_Up_UpLeft(ushort r22, ushort r24)  // 0xADE124
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)-(byte)E->mbn_var_3B];
        ushort r20 = kTanTable[(byte)-(byte)E->mbn_var_3A];
        ushort mbn_var_3D = E->mbn_var_3D;
        ushort* v2 = hdma_table_2 + (mbn_var_3D - 32) + 1;
        v2[1] = 255;
        v2[2] = 255;
        do
        {
            ushort v4 = (ushort)(r22 - r18);
            if (r22 < r18)
                v4 = 0;
            r22 = v4;
            ushort R36 = (ushort)(v4 >> 8);
            ushort v7 = (ushort)(r24 - r20);
            if (r24 < r20)
                v7 = 0;
            r24 = v7;
            ushort v8 = (ushort)(R36 | v7 & 0xFF00);
            if (v8 == 0xffff)
                v8 = 255;
            *v2-- = v8;
            --mbn_var_3D;
        }
        while (mbn_var_3D != 32);
    }

    public static void MotherBrain_CalcHdma_Down()  // 0xADE1A6
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        g_off_ADE20E[E->mbn_var_3A >> 6 & 2 | E->mbn_var_3B >> 7 & 1](E->mbn_var_3C, E->mbn_var_3E);
        *(ushort*)mother_brain_indirect_hdma = 16;
        *(ushort*)&mother_brain_indirect_hdma[1] = 0x9c00;
        *(ushort*)&mother_brain_indirect_hdma[3] = 16;
        *(ushort*)&mother_brain_indirect_hdma[4] = 0x9c03;
        *(ushort*)&mother_brain_indirect_hdma[6] = 240;
        *(ushort*)&mother_brain_indirect_hdma[7] = 0x9d04;
        *(ushort*)&mother_brain_indirect_hdma[9] = 244;
        *(ushort*)&mother_brain_indirect_hdma[10] = 0x9de6;
        *(ushort*)&mother_brain_indirect_hdma[12] = 0;
    }

    public static void MotherBrain_CalcHdma_Down_DownRight(ushort r22, ushort r24)  // 0xADE216
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)E->mbn_var_3A];
        ushort r20 = kTanTable[(byte)E->mbn_var_3B];
        ushort v1 = (ushort)(E->mbn_var_3D - 32);
        ushort* dst = hdma_table_2 + 2;
        do
            *dst++ = 255;
        while (--v1 != 0);
        ushort mbn_var_3D = Get_MotherBrain(0)->mbn_var_3D;
        do
        {
            ushort v4 = (ushort)(r18 + r22);
            if (__CFADD__uint16(r18, r22))
                v4 = 0xffff;
            r22 = v4;
            ushort r26 = (ushort)(v4 >> 8);
            ushort v7 = (ushort)(r20 + r24);
            if (__CFADD__uint16(r20, r24))
                v7 = 0xffff;
            r24 = v7;
            ushort v8 = (ushort)(r26 | v7 & 0xFF00);
            if (v8 == 0xffff)
                v8 = 255;
            *dst++ = v8;
            ++mbn_var_3D;
        }
        while (mbn_var_3D != 232);
    }

    public static void MotherBrain_CalcHdma_Down_Down(ushort r22, ushort r24)  // 0xADE293
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)-(byte)E->mbn_var_3A];
        ushort r20 = kTanTable[(byte)E->mbn_var_3B];
        ushort v1 = (ushort)(E->mbn_var_3D - 32);
        ushort* dst = hdma_table_2 + 2;
        do
            *dst++ = 255;
        while (--v1 != 0);
        ushort mbn_var_3D = Get_MotherBrain(0)->mbn_var_3D;
        do
        {
            ushort v4 = (ushort)(r22 - r18);
            if (r22 < r18)
                v4 = 0;
            r22 = v4;
            ushort r26 = (ushort)(v4 >> 8);
            ushort v7 = (ushort)(r20 + r24);
            if (__CFADD__uint16(r20, r24))
                v7 = 0xffff;
            r24 = v7;
            ushort v8 = (ushort)(r26 | v7 & 0xFF00);
            if (v8 == 0xffff)
                v8 = 255;
            *dst++ = v8;
            ++mbn_var_3D;
        }
        while (mbn_var_3D != 232);
    }

    public static void MotherBrain_CalcHdma_Down_DownLeft(ushort r22, ushort r24)  // 0xADE314
    {
        hdma_table_2[0] = 255;
        hdma_table_2[1] = 255;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort r18 = kTanTable[(byte)-(byte)E->mbn_var_3A];
        ushort r20 = kTanTable[(byte)-(byte)E->mbn_var_3B];
        ushort v1 = (ushort)(E->mbn_var_3D - 32);
        ushort* dst = hdma_table_2 + 2;
        do
            *dst++ = 255;
        while (--v1 != 0);
        ushort mbn_var_3D = Get_MotherBrain(0)->mbn_var_3D;
        do
        {
            ushort v4 = (ushort)(r22 - r18);
            if (r22 < r18)
                v4 = 0;
            r22 = v4;
            ushort v5 = (ushort)(v4 >> 8);
            ushort r26 = v5;
            ushort v7 = (ushort)(r24 - r20);
            if (r24 < r20)
                v7 = 0;
            r24 = v7;
            ushort v8 = (ushort)(r26 | v7 & 0xFF00);
            if (v8 == 0)
                v8 = 255;
            *dst++ = v8;
            ++mbn_var_3D;
        }
        while (mbn_var_3D != 232);
    }

    public static void MotherBrain_SealWall()  // 0xADE396
    {
        *eproj_spawn_pt = new Point16U { x = 248, y = 72 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
        *eproj_spawn_pt = new Point16U { x = 248, y = 152 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x04, field_2 = 0xb673 });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0f, field_1 = 0x09, field_2 = 0xb673 });
        Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_0_Pause);
    }

    public static void MotherBrain_HealthBasedPaletteHandling()  // 0xADE3D5
    {
        if (Get_MotherBrain(0)->mbn_var_1F >= 2)
        {
            ushort v0 = 0;
            ushort health = Get_MotherBrain(0x40)->@base.health;
            if (health < 0x2328)
            {
                v0 = 2;
                if (health < 0x1518)
                {
                    v0 = 4;
                    if (health < 0x708)
                        v0 = 6;
                }
            }
            WriteColorsToPalette(0x82, 0xad, kMotherBrain_HealthBasedPalettes_Brain[v0 >> 1], 0xF);
            WriteColorsToPalette(0x122, 0xad, kMotherBrain_HealthBasedPalettes_Brain[v0 >> 1], 0xF);
            WriteColorsToPalette(0x162, 0xad, kMotherBrain_HealthBasedPalettes_BackLeg[v0 >> 1], 0xF);
        }
    }

    public static byte MotherBrain_FadePalToBlack(ushort a)  // 0xADE9B4
    {
        int v1 = a;
        if (kMotherBrain_FadePalToBlack[v1] == 0)
            return 1;
        ushort j = kMotherBrain_FadePalToBlack[v1];
        WriteColorsToPalette(0x82, 0xad, j, 14);
        WriteColorsToPalette(0x122, 0xad, j, 14);
        WriteColorsToPalette(0x162, 0xad, (ushort)(j + 28), 14);
        return 0;
    }

    public static byte MotherBrain_FadeToGray_FakeDeath(ushort a)  // 0xADEEDE
    {
        ushort v1 = kMotherBrain_TransitionToFromGrey_Incr[a];
        if (v1 != 0)
            return (byte)(MotherBrain_EEF6(v1) & 1);
        else
            return 1;
    }

    public static byte MotherBrain_FadeFromGray_FakeDeath(ushort a)  // 0xADEEEA
    {
        ushort v1 = kMotherBrain_TransitionToFromGrey_Decr[a];
        if (v1 != 0)
            return (byte)(MotherBrain_EEF6(v1) & 1);
        else
            return 1;
    }

    public static byte MotherBrain_EEF6(ushort a)  // 0xADEEF6
    {
        WriteColorsToPalette(0x122, 0xad, a, 3);
        return 0;
    }

    public static byte MotherBrain_FadeFromGray_Drained(ushort a)  // 0xADEF0D
    {
        int v1 = a;
        if (kMotherBrain_TransitionToFromGrey_Decr[v1] == 0)
            return 1;
        ushort j = kMotherBrain_TransitionToFromGrey_Decr[v1];
        WriteColorsToPalette(0x82, 0xad, j, 13);
        WriteColorsToPalette(0x122, 0xad, j, 13);
        WriteColorsToPalette(0x168, 0xad, (ushort)(j + 26), 5);
        *(ushort*)&g_ram[0x17C] = *(ushort*)RomPtr(0xAD, (ushort)(j + 36));
        return 0;
    }

    public static byte MotherBrain_FadeToGray_Drained(ushort a)  // 0xADEF4A
    {
        int v1 = a;
        if (kMotherBrain_FadeToGray_Drained[v1] == 0)
            return 1;
        ushort j = kMotherBrain_FadeToGray_Drained[v1];
        WriteColorsToPalette(0x82, 0xad, j, 15);
        WriteColorsToPalette(0x122, 0xad, j, 15);
        WriteColorsToPalette(0x168, 0xad, (ushort)(j + 30), 5);
        *(ushort*)&g_ram[0x17C] = *(ushort*)RomPtr(0xAD, (ushort)(j + 40));
        return 0;
    }

    public static byte MotherBrain_FadeToGray_RealDeath(ushort a)  // 0xADF0E9
    {
        int v1 = a;
        if (kMotherBrain_FadeToGray_RealDeath[v1] == 0)
            return 1;
        WriteColorsToPalette(0x1E2, 0xad, kMotherBrain_FadeToGray_RealDeath[v1], 0xF);
        return 0;
    }

    public static void TurnOffLightsForShitroidDeath()  // 0xADF209
    {
        WriteColorsToPalette(0x62, 0xad, addr_kTurnOffLightsForShitroidDeath, 14);
        WriteColorsToPalette(0xA2, 0xad, addr_kTurnOffLightsForShitroidDeath, 14);
    }

    public static byte MotherBrain_Phase3_TurnLightsBackOn(ushort a)  // 0xADF24B
    {
        int v1 = a;
        if (kMotherBrain_Phase3_TurnLightsBackOn[v1] == 0)
            return 1;
        ushort v3 = kMotherBrain_Phase3_TurnLightsBackOn[v1];
        WriteColorsToPalette(0x62, 0xad, v3, 14);
        WriteColorsToPalette(0xA2, 0xad, (ushort)(v3 + 28), 14);
        return 0;
    }

    public static void EnableEarthquakeAframes(ushort a)  // 0xADF40B
    {
        earthquake_type = a;
        earthquake_timer = 20;
        QueueSfx2_Max6(0x25);
    }

    public static void HandleMotherBrainBodyFlickering()  // 0xADF41C
    {
        EnemyData* v0 = gEnemyData(0);
        if ((v0->frame_counter & 1) != 0)
        {
            *(ushort*)Ptr(ref reg_TM) |= 2;
            v0->properties &= 0xfeff;
        }
        else
        {
            *(ushort*)Ptr(ref reg_TM) &= 0xfffd;
            v0->properties |= kEnemyProps_Invisible;
        }
    }
}
