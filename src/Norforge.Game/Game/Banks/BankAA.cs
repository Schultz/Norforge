// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ushort g_word_AAB096 = 6;
    private static readonly ushort g_word_AAB098 = 5;
    private static readonly ushort g_word_AAB09A = 3;
    private static readonly ConstTable<short> g_word_AAC3EE = Table<short>([
        -9, -6, -7, 5, -16, -7, 0, 0, 9, 6, 7, -5, 16, 7, 0, 0,
    ], at: 0xAAC3EE);
    private static readonly ConstTable<short> g_word_AAC40E = Table<short>([0, -6, -6, -7, 0, 0, 0, 0], at: 0xAAC40E);
    private static readonly ConstTable<short> g_word_AAC440 = Table<short>([
        -9, -6, -7, 5, -16, -7, 0, 0, 9, 6, 7, -5, 16, 7, 0, 0,
    ], at: 0xAAC440);
    private static readonly ConstTable<short> g_word_AAC460 = Table<short>([0, -6, -6, -7, 0, 0, 0, 0], at: 0xAAC460);
    private static readonly ConstTable<short> g_word_AAC4BD = Table<short>([
        -5, 0, -5, -19, -16, -7, 0, -7, -17, -18, 5, 0, 5, 19, 16, 7, 0, 7, 17, 18,
    ], at: 0xAAC4BD);
    private static readonly ConstTable<short> g_word_AAC532 = Table<short>([
        -5, 0, -5, -19, -16, -7, 0, -7, -17, -18, 5, 0, 5, 0x13, 0x10, 7, 0, 7, 0x11, 0x12,
    ], at: 0xAAC532);
    private static readonly ConstTable<short> g_word_AAC95F = Table<short>([0xdb, 0x1a8], at: 0xAAC95F);
    private static readonly ConstTable<short> g_word_AAC963 = Table<short>([0xb3, 0x90], at: 0xAAC963);
    private static readonly ConstTable<short> g_word_AAC96B = Table<short>([0x2800, 0x2800], at: 0xAAC96B);
    private static readonly ConstTable<short> g_word_AAC96F = Table<short>([0x12, 0x12], at: 0xAAC96F);
    private static readonly ConstTable<short> g_word_AAC973 = Table<short>([0x30, 0x29], at: 0xAAC973);
    private static readonly ConstTable<ushort> kTorizo_Palette = Table<ushort>([
        0x3800, 0x3ff, 0x33b, 0x216, 0x113, 0x6b1e, 0x4a16, 0x3591, 0x20e9, 0x1580, 0x1580, 0x1580, 0x1580, 0x1580,
        0x1580, 0x1580,
    ], at: 0xAA8687);
    private static readonly ConstTable<ushort> kTorizo_Palettes_1 = Table<ushort>([
        0x3800, 0x2df, 0x1d7, 0xac, 0x5a73, 0x41ad, 0x2d08, 0x1863, 0x1486, 0x145, 0x145, 0x145, 0x7fff, 0x145, 0x145,
        0,
    ], at: 0xAA86A7);
    private static readonly ConstTable<ushort> kTorizo_Palettes_2 = Table<ushort>([
        0x3800, 0x679f, 0x5299, 0x252e, 0x14aa, 0x5efc, 0x4657, 0x35b2, 0x2d70, 0x5b7f, 0x3df8, 0x2d0e, 0x5f5f,
        0x5e1a, 0x5d35, 0xc63,
    ], at: 0xAA86C7);
    private static readonly ConstTable<ushort> kTorizo_Palettes_3 = Table<ushort>([
        0x3800, 0x4aba, 0x35b2, 0x847, 3, 0x4215, 0x2970, 0x18cb, 0x1089, 0x463a, 0x28b3, 0x1809, 0x6f7f, 0x51fd,
        0x4113, 0xc63,
    ], at: 0xAA86E7);
    private static readonly ConstTable<ushort> kTorizo_Palettes_4 = Table<ushort>([
        0x3800, 0x56ba, 0x41b2, 0x1447, 0x403, 0x4e15, 0x3570, 0x24cb, 0x1868, 0x6f7f, 0x51f8, 0x410e, 0x31f, 0x1da,
        0xf5, 0xc63,
    ], at: 0xAA8707);
    private static readonly ConstTable<ushort> kTorizo_Palettes_5 = Table<ushort>([
        0x3800, 0x4215, 0x2d0d, 2, 0, 0x3970, 0x20cb, 0xc26, 0x403, 0x463a, 0x28b3, 0x1809, 0x6f7f, 0x51fd, 0x4113,
        0xc63,
    ], at: 0xAA8727);
    private static readonly ConstTable<ushort> kTorizo_Palettes_6 = Table<ushort>([
        0x3800, 0x6ab5, 0x49b0, 0x1c45, 0xc01, 0x5613, 0x416d, 0x2cc9, 0x2066, 0x5714, 0x31cc, 0x14e3, 0x5630, 0x3569,
        0x1883, 0xc66,
    ], at: 0xAA8747);
    private static readonly ConstTable<ushort> kTorizo_Palettes_7 = Table<ushort>([
        0x3800, 0x5610, 0x350b, 0x800, 0, 0x416e, 0x2cc8, 0x1823, 0xc01, 0x6a31, 0x4caa, 0x2406, 0x7f7b, 0x75f4,
        0x4d10, 0xc63,
    ], at: 0xAA8767);
    private static readonly ConstTable<ushort> kTorizo_Palettes_8 = Table<ushort>([
        0x3800, 0x4bbe, 0x6b9, 0xa8, 0, 0x173a, 0x276, 0x1f2, 0x14d, 0x73e0, 0x4f20, 0x2a20, 0x7fe0, 0x5aa0, 0x5920,
        0x43,
    ], at: 0xAA8787);
    private static readonly ConstTable<ushort> kTorizo_Palettes_10 = Table<ushort>([
        0x3800, 0x3719, 0x214, 3, 0, 0x295, 0x1d1, 0x14d, 0xa8, 0x4b40, 0x25e0, 0xe0, 0x6b40, 0x4600, 0x4480, 0,
    ], at: 0xAA87A7);
    private static readonly ConstTable<short> g_word_AAD59A = Table<short>([
        -5, 0, -5, -19, -16, -7, 0, -7, -17, -18, 5, 0, 5, 19, 16, 7, 0, 7, 17, 18,
    ], at: 0xAAD59A);
    private static readonly ConstTable<ushort> g_word_AADEE9 = Table<ushort>([
        0, 0x20, 0x60, 0xc0, 0x140, 0x1a0, 0x1e0,
    ], at: 0xAADEE9);
    private static readonly ConstTable<ushort> kChozoStatue_Palette = Table<ushort>([
        0x3800, 0x633f, 0x4a9f, 0x2ddf, 0x6739, 0x4e73, 0x318c, 0x18c6, 0x27ff, 0x1af7, 0xdce, 0xc6, 0x3fff, 0x2b39,
        0x7fff, 0,
    ], at: 0xAAE31D);
    private static readonly ConstTable<short> kChozoStatue_Palettes = Table<short>([
        0x3800, 0x633f, 0x4a9f, 0x2ddf, 0x4210, 0x318c, 0x2108, 0x1084, 0x27ff, 0x1af7, 0xdce, 0xc6, 0x3fff, 0x2b39,
        0x5294, 0,
    ], at: 0xAAE33D);
    private static readonly ConstTable<short> kChozoStatue_Palettes2 = Table<short>([
        0x3800, 0x633f, 0x4a9f, 0x2ddf, 0x2f7c, 0x2295, 0x118d, 0x8e8, 0x27ff, 0x1af7, 0xdce, 0xc6, 0x3fff, 0x2b39,
        0x73df, 0x43,
    ], at: 0xAAE35D);
    private static readonly ConstTable<short> kChozoStatue_Palettes3 = Table<short>([
        0x3800, 0x633f, 0x4a9f, 0x2ddf, 0x2295, 0x118d, 0x8e8, 0x85, 0x27ff, 0x1af7, 0xdce, 0xc6, 0x3fff, 0x2b39,
        0x5294, 1,
    ], at: 0xAAE37D);
    private static ushort* g_off_AAC967 => (ushort*)RomPtr(0xAAC967);
    private static ushort* g_off_AAD810 => (ushort*)RomPtr(0xAAD810);
    private static ushort* g_off_AADD15 => (ushort*)RomPtr(0xAADD15);
    private static ushort* g_off_AADEDB => (ushort*)RomPtr(0xAADEDB);
    private static ushort* g_off_AADF13 => (ushort*)RomPtr(0xAADF13);
    private static ushort* g_off_AAE7A2 => (ushort*)RomPtr(0xAAE7A2);
    private static ushort* g_word_AAD765 => (ushort*)RomPtr(0xAAD765);
    private static ushort* g_word_AAD785 => (ushort*)RomPtr(0xAAD785);
    private static ushort* g_word_AADE95 => (ushort*)RomPtr(0xAADE95);
    private static ushort* g_word_AADEA3 => (ushort*)RomPtr(0xAADEA3);
    private static ushort* g_word_AADEB1 => (ushort*)RomPtr(0xAADEB1);
    private static ushort* g_word_AADECD => (ushort*)RomPtr(0xAADECD);
    private static ushort* g_word_AADEF7 => (ushort*)RomPtr(0xAADEF7);
    private static ushort* g_word_AAE630 => (ushort*)RomPtr(0xAAE630);
    private static ushort* g_word_AAE670 => (ushort*)RomPtr(0xAAE670);
    private static ushort* g_word_AAE6B0 => (ushort*)RomPtr(0xAAE6B0);
    private static ushort* kN00bTubeCracks_Palette2 => (ushort*)RomPtr(0xAAE2DD);
    private static ushort* kNegativeCosine => (ushort*)RomPtr(0xAAE03D);
    private static ushort* kSine => (ushort*)RomPtr(0xAAE0BD);

    public static void Enemy_GrappleReact_CancelBeam_AA()  // 0xAA800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalFrozenAI_AA()  // 0xAA8041
    {
        NormalEnemyFrozenAI();
    }

    public static ushort* Enemy_ClearAiPreInstr_AA(ushort k, ushort* jp)  // 0xAA8074
    {
        gEnemyData(k)->ai_preinstr = Low(Fn.nullsub_171_AA);
        return jp;
    }

    public static ushort* Enemy_SetAiPreInstr_AA(ushort k, ushort* jp)  // 0xAA806B
    {
        gEnemyData(k)->ai_preinstr = jp[0];
        return jp + 1;
    }

    public static ushort* Torizo_Instr_3(ushort k, ushort* jp)  // 0xAAB09C
    {
        Get_Torizo(k)->toriz_var_E = jp[0];
        return jp + 1;
    }

    public static ushort* Torizo_Instr_31(ushort k, ushort* jp)  // 0xAAB11D
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_2 = (ushort)(E->toriz_parameter_2 | 0x8000);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        SpawnEprojWithGfx(0, k, addr_stru_86A95B);
        return jp;
    }

    public static ushort* Torizo_Instr_33(ushort k, ushort* jp)  // 0xAAB1BE
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_2 |= 0x4000;
        return jp;
    }

    public static ushort* Torizo_Instr_36(ushort k, ushort* jp)  // 0xAAB224
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.properties &= 0xfeff;
        return jp;
    }

    public static ushort* Torizo_Instr_37(ushort k, ushort* jp)  // 0xAAB22E
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.properties |= kEnemyProps_Invisible;
        return jp;
    }

    public static ushort* Torizo_Instr_35(ushort k, ushort* jp)  // 0xAAB238
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v3 = i >> 1;
            target_palettes[v3 + 160] = 0;
            target_palettes[v3 + 144] = 0;
        }
        return jp;
    }

    public static ushort* Torizo_Instr_38(ushort k, ushort* jp)  // 0xAAB24D
    {
        SetBossBitForCurArea(4);
        QueueMusic_Delayed8(g_word_AAB09A);
        if (area_index != 0)
            Enemy_ItemDrop_GoldenTorizo(k);
        else
            Enemy_ItemDrop_BombTorizo(k);
        return jp;
    }

    public static ushort* Torizo_Instr_6(ushort k, ushort* jp)  // 0xAAB271
    {
        sub_82DAF7(0x600);
        return jp;
    }

    public static ushort* Torizo_Instr_5(ushort k, ushort* jp)  // 0xAAB94D
    {
        Torizo_C268();
        return jp;
    }

    public static ushort* Torizo_Instr_9(ushort k, ushort* jp)  // 0xAAB951
    {
        QueueMusic_Delayed8(g_word_AAB098);
        SpawnPalfxObject(addr_stru_8DF759);
        return jp;
    }

    public static void Torizo_C20A(ushort k)  // 0xAAC20A
    {
        short v2;
        Enemy_Torizo* E = Get_Torizo(k);
        if ((E->toriz_parameter_1 & 0x8000) != 0)
            v2 = 512;
        else
            v2 = -512;
        E->toriz_var_A = (ushort)v2;
        E->toriz_var_B = 0xfa40;
        E->toriz_var_C = 40;
        E->@base.instruction_timer = 1;
    }

    public static void Torizo_C22D(ushort k)  // 0xAAC22D
    {
        short v2;
        Enemy_Torizo* E = Get_Torizo(k);
        if ((E->toriz_parameter_1 & 0x8000) != 0)
            v2 = -768;
        else
            v2 = 768;
        E->toriz_var_A = (ushort)v2;
        E->toriz_var_B = 0xfb80;
        E->toriz_var_C = 40;
        E->@base.instruction_timer = 1;
    }

    public static void Torizo_C250()  // 0xAAC250
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            target_palettes[v1 + 160] = kTorizo_Palettes_3[v1];
            target_palettes[v1 + 144] = kTorizo_Palettes_2[v1];
        }
    }

    public static void Torizo_C268()  // 0xAAC268
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            target_palettes[v1 + 160] = kTorizo_Palettes_5[v1];
            target_palettes[v1 + 144] = kTorizo_Palettes_4[v1];
        }
    }

    public static void Torizo_C280()  // 0xAAC280
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            target_palettes[v1 + 160] = kTorizo_Palettes_7[v1];
            target_palettes[v1 + 144] = kTorizo_Palettes_6[v1];
        }
    }

    public static void Torizo_C298()  // 0xAAC298
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            target_palettes[v1 + 160] = kTorizo_Palettes_10[v1];
            target_palettes[v1 + 144] = kTorizo_Palettes_8[v1];
        }
    }

    public static void Torizo_C2B0()  // 0xAAC2B0
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            palette_buffer[v1 + 160] = kTorizo_Palettes_5[v1];
            palette_buffer[v1 + 144] = kTorizo_Palettes_4[v1];
        }
    }

    public static ushort* Torizo_Instr_7(ushort k, ushort* jp)  // 0xAAC2C8
    {
        return jp;
    }

    public static ushort* Torizo_Instr_2(ushort k, ushort* jp)  // 0xAAC2C9
    {
        Get_Torizo(k)->toriz_var_04 = 30583;
        return jp;
    }

    public static ushort* Torizo_Instr_8(ushort k, ushort* jp)  // 0xAAC2D1
    {
        Get_Torizo(k)->toriz_var_04 = 0;
        return jp;
    }

    public static ushort* Torizo_Instr_25(ushort k, ushort* jp)  // 0xAAC2D9
    {
        if ((Get_Torizo(k)->toriz_parameter_2 & 0x4000) != 0)
            return (ushort*)(nuint)(jp[0]);
        if (area_index != 0)
            return (ushort*)(nuint)(jp[1]);
        else
            return jp + 2;
    }

    public static ushort* Torizo_Instr_22(ushort k, ushort* jp)  // 0xAAC2ED
    {
        Get_Torizo(k)->toriz_var_00 = jp[0];
        return jp + 1;
    }

    public static ushort* Torizo_Instr_19(ushort k, ushort* jp)  // 0xAAC2F7
    {
        return (ushort*)(nuint)(Get_Torizo(k)->toriz_var_00);
    }

    public static ushort* Torizo_Instr_32(ushort k, ushort* jp)  // 0xAAC2FD
    {
        return (ushort*)(nuint)(Get_Torizo(k)->toriz_var_01);
    }

    public static ushort* Torizo_Instr_30(ushort k, ushort* jp)  // 0xAAC303
    {
        ushort a = jp[0];
        for (int i = 5; i >= 0; --i)
            SpawnEprojWithRoomGfx(addr_kEproj_BombTorizoLowHealthExplode, a);
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.current_instruction = (ushort)(int)((byte*)(jp + 1) - RomBankBase(gEnemyData(k)->bank));
        E->@base.flash_timer = 40;
        E->@base.instruction_timer = 40;
        return null;
    }

    public static ushort* Torizo_Instr_34(ushort k, ushort* jp)  // 0xAAC32F
    {
        SpawnEprojWithRoomGfx(addr_kEproj_BombTorizoDeathExplosion, 0);
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.current_instruction = (ushort)(int)((byte*)jp - RomBankBase(gEnemyData(k)->bank));
        E->@base.flash_timer = 1;
        E->@base.instruction_timer = 1;
        return null;
    }

    public static ushort* Torizo_Instr_24(ushort k, ushort* jp)  // 0xAAC34A
    {
        SpawnEprojWithRoomGfx(addr_kEproj_TourianLandingDustCloudsRightFoot, 0);
        SpawnEprojWithRoomGfx(addr_stru_86AFF3, 0);
        return jp;
    }

    public static ushort* Torizo_Instr_12(ushort k, ushort* jp)  // 0xAAC35B
    {
        ushort health = Get_Torizo(k)->@base.health;
        if (health < 0x15E)
            SpawnEprojWithGfx(health, k, addr_kEproj_BombTorizoLowHealthInitialDrool);
        return jp;
    }

    public static ushort* Torizo_Instr_10(ushort k, ushort* jp)  // 0xAAC36D
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_1 |= 0x4000;
        return jp;
    }

    public static ushort* Torizo_Instr_11(ushort k, ushort* jp)  // 0xAAC377
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_1 &= 0x1FFF;
        ++E->toriz_var_09;
        return jp;
    }

    public static ushort* Torizo_Instr_29(ushort k, ushort* jp)  // 0xAAC38A
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_1 = (ushort)(E->toriz_parameter_1 & 0x1FFF | 0x8000);
        ++E->toriz_var_09;
        return jp;
    }

    public static ushort* Torizo_Instr_1(ushort k, ushort* jp)  // 0xAAC3A0
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_1 = (ushort)(E->toriz_parameter_1 & 0x1FFF | 0x2000);
        ++E->toriz_var_09;
        return jp;
    }

    public static ushort* Torizo_Instr_28(ushort k, ushort* jp)  // 0xAAC3B6
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_1 = (ushort)(E->toriz_parameter_1 & 0x1FFF | 0xA000);
        ++E->toriz_var_09;
        return jp;
    }

    public static ushort* Torizo_Instr_4(ushort k, ushort* jp)  // 0xAAC3CC
    {
        ushort v2 = jp[0];
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.x_pos += (ushort)g_word_AAC3EE[v2 >> 1];
        E->@base.y_pos += (ushort)g_word_AAC40E[(v2 & 0xF) >> 1];
        return jp + 1;
    }

    public static ushort* Torizo_Instr_40(ushort k, ushort* jp)  // 0xAAC41E
    {
        ushort v2 = jp[0];
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.x_pos -= (ushort)g_word_AAC440[v2 >> 1];
        E->@base.y_pos -= (ushort)g_word_AAC460[(v2 & 0xF) >> 1];
        return jp + 1;
    }

    public static ushort* Torizo_Instr_16(ushort k, ushort* jp)  // 0xAAC470
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_A = (ushort)g_word_AAC4BD[jp[0] >> 1];
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->toriz_var_A << 16) != 0)
        {
            E->toriz_var_03 = 0;
            if ((E->toriz_parameter_1 & 0x8000) != 0)
                return (ushort*)(nuint)(addr_kTorizo_Ilist_B962);
            else
                return (ushort*)(nuint)(addr_kTorizo_Ilist_BDD8);
        }
        else
        {
            EnemyFunc_C8AD(k);
            if (((E->toriz_parameter_1 ^ samus_x_pos - E->@base.x_pos) & 0x8000) == 0)
            {
                if (E->toriz_var_03 == 0)
                    E->toriz_var_03 = 72;
                return jp + 1;
            }
            else
                return jp + 1;
        }
    }

    public static ushort* Torizo_Instr_27(ushort k, ushort* jp)  // 0xAAC4E5
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_A = (ushort)g_word_AAC532[jp[0] >> 1];
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->toriz_var_A << 16) != 0)
        {
            E->toriz_var_03 = 0;
            if ((E->toriz_parameter_1 & 0x8000) != 0)
                return (ushort*)(nuint)(addr_kTorizo_Ilist_BD0E);
            else
                return (ushort*)(nuint)(addr_kTorizo_Ilist_C188);
        }
        else
        {
            EnemyFunc_C8AD(k);
            if (((E->toriz_parameter_1 ^ samus_x_pos - E->@base.x_pos) & 0x8000) == 0)
            {
                if (E->toriz_var_03 == 0)
                    E->toriz_var_03 = 72;
                return jp + 1;
            }
            else
                return jp + 1;
        }
    }

    public static ushort* Torizo_Instr_23(ushort k, ushort* jp)  // 0xAAC55A
    {
        if ((Get_Torizo(k)->toriz_var_B & 0x8000) != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return jp + 1;
    }

    public static ushort* Torizo_Instr_14(ushort k, ushort* jp)  // 0xAAC567
    {
        if ((CompareDistToSamus_X(k, 0x38) & 1) != 0)
            return jp + 1;
        Enemy_Torizo* E = Get_Torizo(k);
        if (((E->toriz_parameter_1 ^ samus_x_pos - E->@base.x_pos) & 0x8000) == 0)
            return jp + 1;
        E->toriz_var_00 = (ushort)(int)((byte*)(jp + 1) - RomBankBase(gEnemyData(k)->bank));
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_15(ushort k, ushort* jp)  // 0xAAC58B
    {
        if ((CompareDistToSamus_X(k, 0x20) & 1) != 0 || (Torizo_Func_12(k) & 0x8000) != 0)
            return jp + 1;
        Torizo_C22D(k);
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_26(ushort k, ushort* jp)  // 0xAAC5A4
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_00 = (ushort)(int)((byte*)(jp + 2) - RomBankBase(gEnemyData(k)->bank));
        if (samus_missiles < 5 || (nmi_frame_counter_word + (samus_x_pos & 1) + (samus_x_pos >> 1) & 8) != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return (ushort*)(nuint)(jp[1]);
    }

    public static ushort* Torizo_Instr_18(ushort k, ushort* jp)  // 0xAAC5CB
    {
        SpawnEprojWithGfx(0, k, addr_kEproj_BombTorizosChozoOrbs);
        SpawnEprojWithGfx(0, k, addr_kEproj_BombTorizosChozoOrbs);
        SpawnEprojWithGfx(0, k, addr_kEproj_BombTorizosChozoOrbs);
        return jp;
    }

    public static ushort* Torizo_Instr_20(ushort k, ushort* jp)  // 0xAAC5E3
    {
        SpawnEprojWithGfx(jp[0], k, addr_kEproj_BombTorizoSonicBoom);
        return jp + 1;
    }

    public static ushort* Torizo_Instr_44(ushort k, ushort* jp)  // 0xAAC5F2
    {
        SpawnEprojWithGfx(jp[0], k, addr_kEproj_GoldenTorizoSonicBoom);
        return jp + 1;
    }

    public static ushort* Torizo_Instr_21(ushort k, ushort* jp)  // 0xAAC601
    {
        SpawnEprojWithRoomGfx(addr_kEproj_BombTorizoExplosiveSwipe, jp[0]);
        return jp + 1;
    }

    public static ushort* Torizo_Instr_17(ushort k, ushort* jp)  // 0xAAC610
    {
        QueueSfx2_Max6(Code(0xAAC610, 0x27));
        return jp;
    }

    public static ushort* Torizo_Instr_13(ushort k, ushort* jp)  // 0xAAC618
    {
        QueueSfx2_Max6(0x4B);
        return jp;
    }

    public static void Torizo_C620(ushort k)  // 0xAAC620
    {
        if (area_index == 0 && (random_number & 0x8142) == 0)
        {
            ushort health = Get_Torizo(k)->@base.health;
            if (health != 0 && health < 0x15E)
                SpawnEprojWithGfx(health, k, addr_kEproj_BombTorizoLowHealthInitialDrool);
        }
    }

    public static void Torizo_C643(ushort k)  // 0xAAC643
    {
        Enemy_Torizo* E = Get_Torizo(k);
        if (Enemy_MoveDown(k, (short)E->toriz_var_B << 8) != 0)
        {
            short v3 = (short)E->toriz_var_B;
            if (v3 >= 0 && v3 != 256)
            {
                earthquake_type = 4;
                earthquake_timer = 32;
                E->toriz_var_B = 256;
            }
        }
        else
            E->toriz_var_B += 40;
    }

    public static void Torizo_Hurt()  // 0xAAC67E
    {
        Torizo_C620(cur_enemy_index);
        if ((Get_Torizo(cur_enemy_index)->@base.flash_timer & 1) != 0)
        {
            for (int i = 30; i >= 0; i -= 2)
            {
                int v2 = i >> 1;
                palette_buffer[v2 + 160] = 0x7FFF;
                palette_buffer[v2 + 144] = 0x7FFF;
            }
        }
        else
            Torizo_C2B0();
    }

    public static void CallTorizoFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_270: return;
            case Fn.Torizo_Func_3: Torizo_Func_3(k); return;
            case Fn.Torizo_Func_4: Torizo_Func_4(k); return;
            case Fn.Torizo_Func_1: Torizo_Func_1(k); return;
            case Fn.Torizo_Func_9: Torizo_Func_9(k); return;
            case Fn.Torizo_Func_10: Torizo_Func_10(k); return;
            case Fn.Torizo_D5E6: Torizo_D5E6(k); return;
            default: Unreachable(); break;
        }
    }

    public static void Torizo_Main()  // 0xAAC6A4
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        CallTorizoFunc((uint)(E->toriz_var_E | 0xAA0000), cur_enemy_index);
    }

    public static void Torizo_Func_3(ushort k)  // 0xAAC6BF
    {
        Torizo_C620(k);
        Torizo_C643(k);
    }

    public static void Torizo_Func_4(ushort k)  // 0xAAC6C6
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.properties |= kEnemyProps_Tangible;
        ushort v2 = 78;
        while (plm_header_ptr[v2 >> 1] != addr_kPlmHeader_D6EA)
        {
            v2 -= 2;
            if ((v2 & 0x8000) != 0)
            {
                QueueMusic_Delayed8(g_word_AAB096);
                E->@base.properties &= 0xfbff;
                E->@base.current_instruction += 2;
                E->@base.instruction_timer = 1;
                return;
            }
        }
    }

    public static void Torizo_Func_1(ushort k)  // 0xAAC6FF
    {
        Torizo_C620(k);
        Enemy_Torizo* E = Get_Torizo(k);
        if ((E->toriz_parameter_2 & 0x8000) != 0 || E->@base.health >= Code(0xAAC70A, 0x15E))
        {
            if ((E->toriz_parameter_2 & 0x4000) != 0 || E->@base.health >= Code(0xAAC72B, 0x64))
                CallEnemyPreInstr((uint)(E->toriz_var_F | 0xAA0000));
            else
            {
                ushort v2;
                if ((E->toriz_parameter_1 & 0x8000) != 0)
                    v2 = addr_kTorizo_Ilist_BD0E;
                else
                    v2 = addr_kTorizo_Ilist_C188;
                E->toriz_var_00 = v2;
                E->@base.current_instruction = addr_kTorizo_Ilist_B155;
                E->@base.instruction_timer = 1;
            }
        }
        else
        {
            E->toriz_var_01 = E->@base.current_instruction;
            E->@base.current_instruction = addr_kTorizo_Ilist_B0E5;
            E->@base.instruction_timer = 1;
        }
    }

    public static void Torizo_Func_5(ushort k)  // 0xAAC752
    {
        ushort v3;
        ushort v8;
        Enemy_Torizo* E = Get_Torizo(k);
        if ((E->toriz_parameter_2 & 0x4000) != 0)
        {
            ushort torizo_var_03 = E->toriz_var_03;
            if (torizo_var_03 == 0 || After(v8 = (ushort)(torizo_var_03 - 1), (E->toriz_var_03 = v8) != 0))
            {
                ushort v10 = (ushort)(abs16(E->toriz_var_A) + 1);
                if (v10 >= 0x10)
                    v10 = 15;
                if (Enemy_MoveDown(k, (short)v10 << 16) == 0)
                {
                    ushort v11;
                    if ((E->toriz_parameter_1 & 0x8000) != 0)
                        v11 = addr_off_AAC0F2;
                    else
                        v11 = addr_off_AABC78;
                    E->@base.current_instruction = v11;
                    E->@base.instruction_timer = 1;
                    E->toriz_var_B = 256;
                    E->toriz_var_A = 0;
                }
            }
            else
            {
                E->toriz_var_03 = 0;
                ushort v9;
                if ((E->toriz_parameter_1 & 0x8000) != 0)
                    v9 = addr_kTorizo_Ilist_BD0E;
                else
                    v9 = addr_kTorizo_Ilist_C188;
                E->@base.current_instruction = v9;
                E->@base.instruction_timer = 1;
            }
        }
        else
        {
            ushort v2 = E->toriz_var_03;
            if (v2 == 0 || After(v3 = (ushort)(v2 - 1), (E->toriz_var_03 = v3) != 0))
            {
                ushort v5 = (ushort)(abs16(E->toriz_var_A) + 1);
                if (v5 >= 0x10)
                    v5 = 15;
                if (Enemy_MoveDown(k, (short)v5 << 16) == 0)
                {
                    ushort v6;
                    if ((E->toriz_parameter_1 & 0x8000) != 0)
                        v6 = addr_off_AAC0F2;
                    else
                        v6 = addr_off_AABC78;
                    E->@base.current_instruction = v6;
                    E->@base.instruction_timer = 1;
                    E->toriz_var_B = 256;
                    E->toriz_var_A = 0;
                }
            }
            else
            {
                E->toriz_var_03 = 0;
                ushort v4;
                if ((E->toriz_parameter_1 & 0x8000) != 0)
                    v4 = addr_kTorizo_Ilist_B962;
                else
                    v4 = addr_kTorizo_Ilist_BDD8;
                E->@base.current_instruction = v4;
                E->@base.instruction_timer = 1;
            }
        }
    }

    public static void Torizo_Func_6(ushort k)  // 0xAAC828
    {
        Torizo_C643(k);
    }

    public static void Torizo_Func_7(ushort k)  // 0xAAC82C
    {
        Enemy_Torizo* E = Get_Torizo(k);
        Enemy_MoveRight_IgnoreSlopes(k, (short)E->toriz_var_A << 8);
        EnemyFunc_C8AD(k);
        if (Enemy_MoveDown(k, (short)E->toriz_var_B << 8) != 0)
        {
            E->@base.current_instruction = E->toriz_var_00;
            E->@base.instruction_timer = 1;
            E->toriz_var_B = 256;
            earthquake_type = 4;
            earthquake_timer = Code(0xAAC878, 32);
        }
        else
            E->toriz_var_B += E->toriz_var_C;
    }

    public static void Torizo_Init()  // 0xAAC87F
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if ((CheckBossBitForCurArea(4) & 1) != 0)
            E->@base.properties |= kEnemyProps_Deleted;
        else
        {
            int v2 = area_index >> 1;
            E->@base.properties |= (ushort)g_word_AAC96B[v2];
            E->@base.extra_properties |= 4;
            E->@base.x_width = (ushort)g_word_AAC96F[v2];
            E->@base.y_height = (ushort)g_word_AAC973[v2];
            E->toriz_var_E = Low(Fn.Torizo_Func_3);
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.palette_index = 0;
            E->toriz_var_F = addr_locret_AAC95E;
            E->@base.current_instruction = g_off_AAC967[v2];
            E->@base.spritemap_pointer = addr_kTorizo_ExtSprmap_87D0;
            if (!SharedCode.Has(HackRule.TorizoStaysPut))
            {
                E->@base.x_pos = (ushort)g_word_AAC95F[v2];
                E->@base.y_pos = (ushort)g_word_AAC963[v2];
            }
            E->toriz_var_A = 0;
            E->toriz_var_B = 256;
            for (int i = 30; i >= 0; i -= 2)
            {
                int v4 = i >> 1;
                target_palettes[v4 + 240] = kTorizo_Palettes_1[v4];
                target_palettes[v4 + 176] = kTorizo_Palette[v4];
            }
            if (area_index != 0)
            {
                Torizo_C280();
                if (joypad1_lastkeys == 0xC0C0)
                {
                    samus_health = 700;
                    samus_max_health = 700;
                    samus_max_reserve_health = 300;
                    samus_reserve_health = 300;
                    samus_missiles = 100;
                    samus_max_missiles = 100;
                    samus_super_missiles = 20;
                    samus_max_super_missiles = 20;
                    samus_power_bombs = 20;
                    samus_max_power_bombs = 20;
                    equipped_items = 0xf337;
                    collected_items = 0xf337;
                    equipped_beams = 4111;
                    collected_beams = 4111;
                }
            }
            else
            {
                Torizo_C250();
                if (!SharedCode.Has(HackRule.NoTorizoHaze))
                    SpawnBombTorizoHaze();
            }
        }
    }

    public static void GoldTorizo_Touch()  // 0xAAC977
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void Torizo_Shot()  // 0xAAC97C
    {
        if (area_index != 0)
            GoldTorizo_Shot();
        else
        {
            Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
            if ((E->toriz_var_04 | E->@base.flash_timer) == 0)
            {
                NormalEnemyShotAiSkipDeathAnim_CurEnemy();
                if (E->@base.health == 0)
                {
                    E->toriz_var_E = Low(Fn.nullsub_270);
                    E->@base.current_instruction = addr_kTorizo_Ilist_B1C8;
                    E->@base.instruction_timer = 1;
                    E->toriz_parameter_2 |= 0xC000;
                    E->@base.properties |= kEnemyProps_Tangible;
                }
            }
        }
    }

    public static void Torizo_Func_8()  // 0xAAC9C2
    {
        if (area_index != 0)
            Torizo_D658();
    }

    public static ushort* Torizo_Instr_39(ushort k, ushort* jp)  // 0xAACACE
    {
        if (Get_Torizo(k)->@base.y_pos == 375)
            return jp + 1;
        else
            return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_41(ushort k, ushort* jp)  // 0xAACADE
    {
        Torizo_C298();
        return jp;
    }

    public static ushort* Torizo_Instr_42(ushort k, ushort* jp)  // 0xAACAE2
    {
        QueueMusic_Delayed8(5);
        Enemy_Torizo* E = Get_Torizo(k);
        E->@base.x_width = 18;
        E->@base.y_height = 48;
        SpawnPalfxObject(addr_stru_8DF75D);
        return jp;
    }

    public static ushort* Torizo_Instr_48(ushort k, ushort* jp)  // 0xAACDD7
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_2 &= 0xefff;
        return jp;
    }

    public static ushort* Torizo_Instr_57(ushort k, ushort* jp)  // 0xAAD0E9
    {
        SpawnEprojWithRoomGfx(addr_stru_86B1C0, 0);
        return jp;
    }

    public static ushort* Torizo_Instr_58(ushort k, ushort* jp)  // 0xAAD0F3
    {
        short v2;
        v2 = 34;
        while (*(ushort*)((byte*)eproj_id + (ushort)v2) != 0xB1C0)
        {
            v2 -= 2;
            if (v2 < 0)
                return jp + 1;
        }
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_59(ushort k, ushort* jp)  // 0xAAD17B
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_06 &= 0x7fff;
        return jp;
    }

    public static ushort* Torizo_Instr_62(ushort k, ushort* jp)  // 0xAAD187
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_06 |= 0x8000;
        return jp;
    }

    public static ushort* Torizo_Instr_63(ushort k, ushort* jp)  // 0xAAD1E7
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_parameter_2 &= 0xdfff;
        return jp;
    }

    public static void GoldTorizo_Main()  // 0xAAD369
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if (samus_pose == kPose_1B_FaceR_SpaceJump || samus_pose == kPose_1C_FaceL_SpaceJump)
            ++E->toriz_var_07;
        else
            E->toriz_var_07 = 0;
        CallTorizoFunc((uint)(E->toriz_var_E | 0xAA0000), cur_enemy_index);
    }

    public static ushort* Torizo_Instr_56(ushort k, ushort* jp)  // 0xAAD38F
    {
        QueueSfx2_Max6(0x34);
        return jp;
    }

    public static ushort* Torizo_Instr_60(ushort k, ushort* jp)  // 0xAAD397
    {
        QueueSfx2_Max6(0x67);
        return jp;
    }

    public static ushort* Torizo_Instr_46(ushort k, ushort* jp)  // 0xAAD39F
    {
        QueueSfx2_Max6(Code(0xAAD39F, 0x48));
        return jp;
    }

    public static ushort Torizo_Func_12(ushort k)  // 0xAAD3A7
    {
        Enemy_Torizo* E = Get_Torizo(k);
        return (ushort)(E->toriz_parameter_1 ^ E->@base.x_pos - samus_x_pos);
    }

    public static void Torizo_Func_11(ushort k)  // 0xAAD3B2
    {
        Enemy_Torizo* E = Get_Torizo(k);
        SetGoldenTorizoPalette(E->@base.health);
    }

    public static void GoldTorizo_Hurt()  // 0xAAD3BA
    {
        Torizo_C620(cur_enemy_index);
        if ((gEnemyData(cur_enemy_index)->flash_timer & 1) != 0)
        {
            for (int i = 30; i >= 0; i -= 2)
            {
                int v2 = i >> 1;
                palette_buffer[v2 + 160] = 0x7FFF;
                palette_buffer[v2 + 144] = 0x7FFF;
            }
        }
        else
            Torizo_Func_11(cur_enemy_index);
    }

    public static ushort* Torizo_Instr_47(ushort k, ushort* jp)  // 0xAAD3E0
    {
        SpawnEprojWithRoomGfx(addr_kEproj_GoldenTorizoSuperMissile, 0);
        return jp;
    }

    public static ushort* Torizo_Instr_49(ushort k, ushort* jp)  // 0xAAD3EA
    {
        if ((Torizo_Func_12(k) & 0x8000) == 0 || (CompareDistToSamus_X(k, 4) & 1) == 0 || (CompareDistToSamus_X(k, 0x28) & 1) != 0 || samus_pose != kPose_1D_FaceR_Morphball_Ground && samus_pose != kPose_1E_MoveR_Morphball_Ground && samus_pose != kPose_1F_MoveL_Morphball_Ground && samus_pose != kPose_79_FaceR_Springball_Ground && samus_pose != kPose_7A_FaceL_Springball_Ground && samus_pose != kPose_7B_MoveR_Springball_Ground && samus_pose != kPose_7C_MoveL_Springball_Ground)
            return jp + 1;
        Get_Torizo(k)->toriz_var_09 = 0;
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_61(ushort k, ushort* jp)  // 0xAAD436
    {
        SpawnEprojWithRoomGfx(addr_kEproj_GoldenTorizoEyeBeam, jp[0]);
        return jp + 1;
    }

    public static ushort* Torizo_Instr_53(ushort k, ushort* jp)  // 0xAAD445
    {
        if ((Torizo_Func_12(k) & 0x8000) != 0 || (CompareDistToSamus_X(k, 0x20) & 1) == 0 || (CompareDistToSamus_X(k, 0x60) & 1) != 0 || (NextRandom() & 0x110) != 0)
            return jp + 1;
        Get_Torizo(k)->toriz_var_00 = (ushort)(int)((byte*)(jp + 1) - RomBankBase(gEnemyData(k)->bank));
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_55(ushort k, ushort* jp)  // 0xAAD474
    {
        Enemy_Torizo* E = Get_Torizo(k);
        if (E->@base.health > 0x788 || (NextRandom() & 0x102) != 0)
            return (ushort*)(nuint)(jp + 1);
        E->toriz_var_09 = 0;
        E->toriz_var_00 = (ushort)(int)((byte*)(jp + 1) - RomBankBase(gEnemyData(k)->bank));
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_52(ushort k, ushort* jp)  // 0xAAD49B
    {
        Enemy_Torizo* E = Get_Torizo(k);
        if (E->@base.health <= 0x2A30 || (E->toriz_parameter_2 & 0x2000) == 0)
            return jp + 1;
        E->toriz_var_00 = (ushort)(int)((byte*)(jp + 1) - RomBankBase(gEnemyData(k)->bank));
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_50(ushort k, ushort* jp)  // 0xAAD4BA
    {
        if ((CompareDistToSamus_X(k, 0x70) & 1) == 0)
            return jp + 1;
        if ((Torizo_Func_12(k) & 0x8000) != 0)
            return jp + 1;
        Enemy_Torizo* E = Get_Torizo(k);
        if (E->toriz_var_07 <= 0x168 && ((joypad1_lastkeys & 0x300) == 0 || (NextRandom() & 0x101) == 0))
            return jp + 1;
        E->toriz_var_09 = 0;
        Torizo_C20A(k);
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_43(ushort k, ushort* jp)  // 0xAAD4F3
    {
        SpawnEprojWithGfx(0, k, addr_kEproj_GoldenTorizosChozoOrbs);
        return jp;
    }

    public static ushort* Torizo_Instr_51(ushort k, ushort* jp)  // 0xAAD4FD
    {
        Enemy_Torizo* E = Get_Torizo(k);
        if (E->toriz_var_09 < 8 && ((CompareDistToSamus_X(k, Code(0xAAD506, 0x20)) & 1) != 0 || (Torizo_Func_12(k) & 0x8000) != 0))
            return jp + 1;
        E->toriz_var_09 = 0;
        Torizo_C22D(k);
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Torizo_Instr_45(ushort k, ushort* jp)  // 0xAAD526
    {
        Get_Torizo(k)->toriz_var_00 = (ushort)(int)((byte*)(jp + 2) - RomBankBase(gEnemyData(k)->bank));
        if (samus_missiles < 0x20 || (nmi_frame_counter_word + (samus_x_pos & 1) + (samus_x_pos >> 1) & 8) != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return (ushort*)(nuint)(jp[1]);
    }

    public static ushort* Torizo_Instr_54(ushort k, ushort* jp)  // 0xAAD54D
    {
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_A = (ushort)g_word_AAD59A[jp[0] >> 1];
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)E->toriz_var_A << 16) != 0)
        {
            E->toriz_var_03 = 0;
            if ((E->toriz_parameter_1 & 0x8000) != 0)
                return (ushort*)(nuint)(addr_kTorizo_Ilist_D203);
            else
                return (ushort*)(nuint)(addr_kTorizo_Ilist_D2BF);
        }
        else
        {
            EnemyFunc_C8AD(k);
            if (((E->toriz_parameter_1 ^ samus_x_pos - E->@base.x_pos) & 0x8000) == 0)
            {
                if (E->toriz_var_03 == 0)
                    E->toriz_var_03 = 16;
                return jp + 1;
            }
            else
                return jp + 1;
        }
    }

    public static void Torizo_Func_9(ushort k)  // 0xAAD5C2
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if (samus_y_pos > Code(0xAAD5C2, 0x140) && samus_x_pos > Code(0xAAD5CA, 0x170))
        {
            ++E->@base.current_instruction;
            ++E->@base.current_instruction;
            E->@base.instruction_timer = 1;
        }
    }

    public static void Torizo_Func_10(ushort k)  // 0xAAD5DF
    {
        Torizo_C620(k);
        Torizo_C643(k);
    }

    public static void Torizo_D5E6(ushort k)  // 0xAAD5E6
    {
        Torizo_C620(k);
        Enemy_Torizo* E = Get_Torizo(k);
        CallEnemyPreInstr((uint)(E->toriz_var_F | 0xAA0000));
    }

    public static void Torizo_D5ED(ushort k)  // 0xAAD5ED
    {
        Torizo_C643(k);
    }

    public static void Torizo_D5F1(ushort k)  // 0xAAD5F1
    {
        ushort v3;
        Enemy_Torizo* E = Get_Torizo(k);
        ushort torizo_var_03 = E->toriz_var_03;
        if (torizo_var_03 == 0 || After(v3 = (ushort)(torizo_var_03 - 1), (E->toriz_var_03 = v3) != 0))
        {
            ushort v5 = (ushort)(abs16(E->toriz_var_A) + 1);
            if (v5 >= 0x10)
                v5 = 15;
            if (Enemy_MoveDown(k, (short)v5 << 16) == 0)
            {
                ushort v6;
                if ((E->toriz_parameter_1 & 0x8000) != 0)
                    v6 = addr_off_AAC0F2;
                else
                    v6 = addr_off_AABC78;
                E->@base.current_instruction = v6;
                E->@base.instruction_timer = 1;
                E->toriz_var_B = 256;
                E->toriz_var_A = 0;
            }
        }
        else
        {
            E->toriz_var_03 = 0;
            ushort v4;
            if ((E->toriz_parameter_1 & 0x8000) != 0)
                v4 = addr_kTorizo_Ilist_D203;
            else
                v4 = addr_kTorizo_Ilist_D2BF;
            E->@base.current_instruction = v4;
            E->@base.instruction_timer = 1;
        }
    }

    public static void Torizo_D658()  // 0xAAD658
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if (E->@base.flash_timer == 0 && E->toriz_var_04 == 0)
            Torizo_D6A6();
    }

    public static void GoldTorizo_Shot()  // 0xAAD667
    {
        Enemy_Torizo* E = null;
        ushort v2 = 0;
        ushort v3 = 0;
        E = Get_Torizo(cur_enemy_index);
        if (E->@base.flash_timer == 0)
        {
            if (E->toriz_var_04 != 0)
            {
                Torizo_D6A6();
                return;
            }
            if ((E->toriz_parameter_2 & 0x1000) != 0)
                goto LABEL_11;
            v2 = (ushort)(2 * collision_detection_index);
            v3 = (ushort)(projectile_type[collision_detection_index] & 0xF00);
            E->toriz_var_05 = v3;
            if (v3 == Code(0xAAD693, 256))
            {
                Torizo_D6D1(cur_enemy_index, v2);
                return;
            }
            if (!(v3 != 512))
                goto else_1;
        LABEL_11:
            E->toriz_parameter_2 |= Code(0xAAD6A0, 0x2000);
            Torizo_D6A6();
            goto end_1;
        else_1:
            ;
            Torizo_D6F7(cur_enemy_index, v2);
        end_1:
            ;
        }
    }

    public static void Torizo_D6A6()  // 0xAAD6A6
    {
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if (E->@base.health == 0)
        {
            E->@base.current_instruction = addr_kTorizo_Ilist_B1C8;
            E->@base.instruction_timer = 1;
            E->toriz_parameter_2 |= 0xC000;
            E->@base.properties |= kEnemyProps_Tangible;
        }
    }

    public static void Torizo_D6D1(ushort k, ushort j)  // 0xAAD6D1
    {
        projectile_dir[j >> 1] &= 0xffef;
        Enemy_Torizo* E = Get_Torizo(k);
        E->toriz_var_E = Low(Fn.nullsub_270);
        E->@base.instruction_timer = 1;
        ushort v3;
        if ((E->toriz_parameter_1 & 0x8000) != 0)
            v3 = addr_kTorizo_Ilist_D2AD;
        else
            v3 = addr_kTorizo_Ilist_D1F1;
        E->@base.current_instruction = v3;
    }

    public static void Torizo_D6F7(ushort k, ushort j)  // 0xAAD6F7
    {
        Enemy_Torizo* E = Get_Torizo(cur_enemy_index);
        if ((Torizo_Func_12(k) & 0x8000) == 0)
        {
            E->toriz_parameter_2 |= 0x1000;
            E->toriz_var_E = Low(Fn.nullsub_270);
            projectile_dir[j >> 1] |= 0x10;
            E->@base.instruction_timer = 1;
            ushort v3;
            if ((E->toriz_parameter_1 & 0x2000) != 0)
            {
                if ((E->toriz_parameter_1 & 0x8000) != 0)
                    v3 = addr_kTorizo_Ilist_CEFF;
                else
                    v3 = addr_kTorizo_Ilist_CE43;
            }
            else if ((E->toriz_parameter_1 & 0x8000) != 0)
                v3 = addr_kTorizo_Ilist_CEA5;
            else
                v3 = addr_kTorizo_Ilist_CDE1;
            E->@base.current_instruction = v3;
        }
        else
            Torizo_D6A6();
    }

    public static void TourianEntranceStatue_Init()  // 0xAAD7C8
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->palette_index = 0;
        v0->instruction_timer = 1;
        v0->timer = 0;
        ushort v1 = g_off_AAD810[v0->parameter_1 >> 1];
        v0->current_instruction = v1;
        if (v0->parameter_1 == 0)
        {
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueBaseDecoration, 0);
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueRidley, 0);
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatuePhantoon, 0);
        }
        for (int i = 30; i >= 0; i -= 2)
        {
            int v5 = i >> 1;
            target_palettes[v5 + 240] = g_word_AAD785[v5];
            target_palettes[v5 + 160] = g_word_AAD765[v5];
        }
    }

    public static ushort* Shaktool_Instr_2(ushort k, ushort* jp)  // 0xAAD931
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        Enemy_Shaktool* EX = Get_Shaktool(E->shakt_var_E + 192);
        return Shaktool_D956(k, jp, (ushort)(EX->shakt_var_D ^ 0x80));
    }

    public static ushort* Shaktool_Instr_3(ushort k, ushort* jp)  // 0xAAD93F
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        Enemy_Shaktool* EX = Get_Shaktool(E->shakt_var_E + 192);
        return Shaktool_D956(k, jp, EX->shakt_var_D);
    }

    public static ushort* Shaktool_Instr_4(ushort k, ushort* jp)  // 0xAAD94A
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        return Shaktool_D956(k, jp, (ushort)(*(ushort*)((byte*)&E->shakt_var_A + 1) ^ 0x80));
    }

    public static ushort* Shaktool_Instr_5(ushort k, ushort* jp)  // 0xAAD953
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        return Shaktool_D956(k, jp, *(ushort*)((byte*)&E->shakt_var_A + 1));
    }

    public static ushort* Shaktool_D956(ushort k, ushort* jp, ushort a)  // 0xAAD956
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        int v3 = (byte)a;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)(kSinCosTable8bit_Sext[v3 + 64] << 8));
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)(kSinCosTable8bit_Sext[v3] << 8));
        return jp;
    }

    public static ushort* Shaktool_Instr_6(ushort k, ushort* jp)  // 0xAAD99F
    {
        return jp;
    }

    public static ushort* Shaktool_Instr_1(ushort k, ushort* jp)  // 0xAAD9BA
    {
        ushort shakt_var_E = Get_Shaktool(k)->shakt_var_E;
        Get_Shaktool(shakt_var_E)->shakt_var_F = g_off_AADEDB[0];
        Get_Shaktool(shakt_var_E + 64)->shakt_var_F = g_off_AADEDB[1];
        Get_Shaktool(shakt_var_E + 128)->shakt_var_F = g_off_AADEDB[2];
        Get_Shaktool(shakt_var_E + 192)->shakt_var_F = g_off_AADEDB[3];
        Get_Shaktool(shakt_var_E + 256)->shakt_var_F = g_off_AADEDB[4];
        Get_Shaktool(shakt_var_E + 320)->shakt_var_F = g_off_AADEDB[5];
        Get_Shaktool(shakt_var_E + 384)->shakt_var_F = g_off_AADEDB[6];
        return jp;
    }

    public static void Shaktool_DB0E(ushort k, ushort a)  // 0xAADB0E
    {
        ushort shakt_var_E = Get_Shaktool(k)->shakt_var_E;
        Get_Shaktool(shakt_var_E)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 64)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 128)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 192)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 256)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 320)->shakt_parameter_1 = a;
        Get_Shaktool(shakt_var_E + 384)->shakt_parameter_1 = a;
    }

    public static void Shaktool_DB27(ushort k, ushort a)  // 0xAADB27
    {
        ushort shakto_var_E = Get_Shaktool(k)->shakt_var_E;
        Get_Shaktool(shakto_var_E)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 64)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 128)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 192)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 256)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 320)->shakt_var_A = a;
        Get_Shaktool(shakto_var_E + 384)->shakt_var_A = a;
    }

    public static void Shaktool_DB40(ushort k, ushort a)  // 0xAADB40
    {
        ushort shakto_var_E = Get_Shaktool(k)->shakt_var_E;
        Get_Shaktool(shakto_var_E)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 64)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 128)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 192)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 256)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 320)->shakt_var_B = a;
        Get_Shaktool(shakto_var_E + 384)->shakt_var_B = a;
    }

    public static void Shaktool_DB59(ushort k)  // 0xAADB59
    {
        ushort shakto_var_E;
        ushort shakto_var_B;
        ushort v7;
        ushort v10;
        ushort x_subpos;
        ushort y_subpos;
        ushort x_pos;
        ushort y_pos;
        shakto_var_E = Get_Shaktool(k)->shakt_var_E;
        Enemy_Shaktool* Shaktool = Get_Shaktool(shakto_var_E + 192);
        Shaktool->shakt_var_D ^= 0x8000;
        Enemy_Shaktool* v3 = Get_Shaktool(shakto_var_E + 384);
        shakto_var_B = v3->shakt_var_B;
        Enemy_Shaktool* v5 = Get_Shaktool(shakto_var_E + 64);
        v3->shakt_var_B = (ushort)((v5->shakt_var_B ^ 0x8000) & 0xFF00);
        v5->shakt_var_B = (ushort)((shakto_var_B ^ 0x8000) & 0xFF00);
        Enemy_Shaktool* v6 = Get_Shaktool(shakto_var_E + 320);
        v7 = v6->shakt_var_B;
        Enemy_Shaktool* v8 = Get_Shaktool(shakto_var_E + 128);
        v6->shakt_var_B = (ushort)((v8->shakt_var_B ^ 0x8000) & 0xFF00);
        v8->shakt_var_B = (ushort)((v7 ^ 0x8000) & 0xFF00);
        Enemy_Shaktool* v9 = Get_Shaktool(shakto_var_E + 256);
        v10 = v9->shakt_var_B;
        Enemy_Shaktool* v11 = Get_Shaktool(shakto_var_E + 192);
        v9->shakt_var_B = (ushort)((v11->shakt_var_B ^ 0x8000) & 0xFF00);
        v11->shakt_var_B = (ushort)((v10 ^ 0x8000) & 0xFF00);
        Enemy_Shaktool* v12 = Get_Shaktool(shakto_var_E + 384);
        x_subpos = v12->@base.x_subpos;
        Enemy_Shaktool* v14 = Get_Shaktool(shakto_var_E);
        v12->@base.x_subpos = v14->@base.x_subpos;
        v14->@base.x_subpos = x_subpos;
        y_subpos = v12->@base.y_subpos;
        v12->@base.y_subpos = v14->@base.y_subpos;
        v14->@base.y_subpos = y_subpos;
        x_pos = v12->@base.x_pos;
        v12->@base.x_pos = v14->@base.x_pos;
        v14->@base.x_pos = x_pos;
        y_pos = v12->@base.y_pos;
        v12->@base.y_pos = v14->@base.y_pos;
        v14->@base.y_pos = y_pos;
        Get_Shaktool(shakto_var_E + 64)->@base.x_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 128)->@base.x_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 192)->@base.x_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 256)->@base.x_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 320)->@base.x_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 64)->@base.y_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 128)->@base.y_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 192)->@base.y_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 256)->@base.y_subpos = 0x8000;
        Get_Shaktool(shakto_var_E + 320)->@base.y_subpos = 0x8000;
    }

    public static void Shaktool_DC07(ushort k)  // 0xAADC07
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        ushort v2;
        if ((E->shakt_parameter_1 & 0x8000) != 0)
            v2 = (ushort)(E->shakt_var_B - E->shakt_var_A);
        else
            v2 = (ushort)(E->shakt_var_A - E->shakt_var_B);
        E->shakt_var_C = (ushort)(4 * (byte)(v2 >> 8));
    }

    public static void Shaktool_DC2A(ushort k)  // 0xAADC2A
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        int v3 = (byte)(E->shakt_var_B >> 8);
        int v5 = k >> 1;
        SetHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)((short)kSine[v3] << 8) + ((uint)enemy_drawing_queue[v5 + 91] << 16 | enemy_drawing_queue[v5 + 92]));
        SetHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)((short)kNegativeCosine[v3] << 8) + ((uint)enemy_drawing_queue[v5 + 93] << 16 | enemy_drawing_queue[v5 + 94]));
    }

    public static void Shaktool_DC6F(ushort k)  // 0xAADC6F
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        Shaktool_DB40(k, E->shakt_var_A);
        ushort shakto_var_E = E->shakt_var_E;
        Get_Shaktool(shakto_var_E)->shakt_var_C = g_word_AADEE9[0];
        Get_Shaktool(shakto_var_E + 64)->shakt_var_C = g_word_AADEE9[1];
        Get_Shaktool(shakto_var_E + 128)->shakt_var_C = g_word_AADEE9[2];
        Get_Shaktool(shakto_var_E + 192)->shakt_var_C = g_word_AADEE9[3];
        Get_Shaktool(shakto_var_E + 256)->shakt_var_C = g_word_AADEE9[4];
        Get_Shaktool(shakto_var_E + 320)->shakt_var_C = g_word_AADEE9[5];
        Get_Shaktool(shakto_var_E + 384)->shakt_var_C = g_word_AADEE9[6];
    }

    public static void Shaktool_Hurt()  // 0xAADCA3
    {
        Enemy_Shaktool* E = Get_Shaktool(cur_enemy_index);
        CallEnemyPreInstr((uint)(E->shakt_var_F | 0xAA0000));
    }

    public static void Shaktool_DCAC(ushort k)  // 0xAADCAC
    {
        Shaktool_DC2A(k);
        Enemy_Shaktool* E = Get_Shaktool(k);
        ushort shakto_var_C;
        if ((E->shakt_parameter_1 & 0x4000) != 0)
        {
            E->shakt_var_A += 256;
            shakto_var_C = 256;
        }
        else
            shakto_var_C = E->shakt_var_C;
        E->shakt_var_B += (ushort)(Sign16(E->shakt_parameter_1) ? -shakto_var_C : shakto_var_C);
    }

    public static void Shaktool_DCD7(ushort k)  // 0xAADCD7
    {
        Shaktool_DCAC(k);
        Enemy_Shaktool* E = Get_Shaktool(k);
        ushort r18 = (ushort)(E->shakt_var_B ^ 0x8000);
        short v2 = (short)(r18 + ((ushort)(Get_Shaktool(k + 64)->shakt_var_B - r18) >> 1));
        if ((E->shakt_var_D & 0x8000) != 0)
            ((byte*)&v2)[1] ^= 0x80;
        ushort v3 = (ushort)((byte)((ushort)v2 >> 8) + 8 & 0xE0);
        Lo(ref E->shakt_var_D) = (byte)v3;
        E->@base.current_instruction = g_off_AADD15[(ushort)(v3 >> 4) >> 1];
        E->@base.instruction_timer = 1;
    }

    public static void Shaktool_DD25(ushort k)  // 0xAADD25
    {
        short v7;
        Enemy_Shaktool* E = Get_Shaktool(k);
        ushort y_pos = E->@base.y_pos;
        ushort x_pos = E->@base.x_pos;
        Shaktool_DCAC(k);
        ushort v12 = E->@base.y_pos;
        ushort v11 = E->@base.x_pos;
        E->@base.x_pos = x_pos;
        E->@base.y_pos = y_pos;
        if (Enemy_MoveRight_IgnoreSlopes(k, (short)(v11 - x_pos) << 16) != 0 || After(E->@base.y_pos = y_pos, Enemy_MoveDown(k, (short)(v12 - y_pos) << 16)) != 0)
        {
            if ((E->shakt_parameter_1 & 0x2000) != 0)
                Shaktool_DB0E(k, (ushort)((E->shakt_parameter_1 ^ 0x8000) & 0x8FFF));
            else
            {
                E->@base.x_pos = x_pos;
                E->@base.y_pos = y_pos;
                Shaktool_DB59(k);
                Shaktool_DB0E(cur_enemy_index, (ushort)(E->shakt_parameter_1 | 0x2000));
                Shaktool_DB0E(cur_enemy_index, (ushort)(E->shakt_parameter_1 & 0xBFFF));
            }
            E->shakt_var_D = 0;
            ushort v5 = CalculateAngleOfEnemyXfromEnemyY(k, E->shakt_var_E);
            v7 = (short)(v5 << 8);
            ushort v8;
            if ((E->shakt_parameter_1 & 0x8000) != 0)
                v8 = (ushort)(v7 - 0x4000);
            else
                v8 = (ushort)(v7 + 0x4000);
            Shaktool_DB27(k, v8);
            for (int i = 12; i >= 0; i -= 2)
            {
                Shaktool_DC07(k);
                Enemy_Shaktool* EK = Get_Shaktool(k);
                EK->shakt_var_F = Low(Fn.nullsub_274);
                EK->@base.current_instruction = g_off_AADF13[i >> 1];
                EK->@base.instruction_timer = 1;
                k -= 64;
            }
        }
        else
        {
            E->@base.x_pos = v11;
            E->@base.y_pos = v12;
            if ((E->shakt_parameter_1 & 0x4000) != 0)
                E->shakt_var_A += 256;
            else
            {
                if (((E->shakt_var_A ^ E->shakt_var_B) & 0xFF00) == 0)
                {
                    Shaktool_DC6F(k);
                    E->shakt_var_D = 30720;
                    Shaktool_DB0E(k, (ushort)(E->shakt_parameter_1 & 0xDFFF));
                    E->shakt_var_D = (ushort)((byte)(E->shakt_var_D >> 8) << 8);
                }
                ushort v2 = (ushort)(E->shakt_var_D + E->shakt_var_C);
                E->shakt_var_D = v2;
                if (v2 >= 0xF000)
                    Shaktool_DB0E(k, (ushort)(E->shakt_parameter_1 | 0x4000));
            }
        }
    }

    public static void Shaktool_Init()  // 0xAADE43
    {
        Enemy_Shaktool* E = Get_Shaktool(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->shakt_var_A = 0;
        E->shakt_var_D = 0;
        ushort shakto_parameter_2 = E->shakt_parameter_2;
        int v3 = shakto_parameter_2 >> 1;
        E->@base.properties |= g_word_AADE95[v3];
        E->shakt_var_E = (ushort)(cur_enemy_index - g_word_AADEA3[v3]);
        E->shakt_var_F = *(ushort*)((byte*)g_off_AADEDB + shakto_parameter_2);
        E->shakt_var_C = (ushort)(*(ushort*)g_word_AADEE9.Bytes(shakto_parameter_2) - g_word_AADEF7[v3]);
        E->shakt_var_B = g_word_AADEB1[v3];
        E->@base.current_instruction = g_word_AADEB1[v3 + 7];
        E->@base.layer = g_word_AADECD[v3];
        if (shakto_parameter_2 != 0)
            Shaktool_DC2A(cur_enemy_index);
    }

    public static void Shaktool_Touch()  // 0xAADF2F
    {
        NormalEnemyTouchAi();
    }

    public static void Shaktool_Shot()  // 0xAADF34
    {
        NormalEnemyShotAi();
        Enemy_Shaktool* E = Get_Shaktool(cur_enemy_index);
        if (E->@base.health == 0)
        {
            ushort shakto_var_E = E->shakt_var_E;
            Get_Shaktool(shakto_var_E)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 64)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 128)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 192)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 256)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 320)->@base.properties = 512;
            Get_Shaktool(shakto_var_E + 384)->@base.properties = 512;
        }
    }

    public static ushort* Shaktool_Instr_9(ushort k, ushort* jp)  // 0xAAE429
    {
        fx_timer = Code(0xAAE429, 32);
        fx_y_vel = Code(0xAAE42F, 64);
        return jp;
    }

    public static ushort* Shaktool_Instr_11(ushort k, ushort* jp)  // 0xAAE436
    {
        fx_base_y_pos = 722;
        return jp;
    }

    public static ushort* Shaktool_Instr_10(ushort k, ushort* jp)  // 0xAAE43D
    {
        CallSomeSamusCode(1);
        return jp;
    }

    public static void sub_AAE445(ushort k)  // 0xAAE445
    {
        EnemyData* v1 = gEnemyData(k);
        if (v1->parameter_1 != 0)
        {
            v1->current_instruction = addr_kShaktool_Ilist_E3A7;
            v1->instruction_timer = 1;
        }
    }

    public static ushort* Shaktool_Instr_8(ushort k, ushort* jp)  // 0xAAE57F
    {
        QueueSfx2_Max6(Code(0xAAE57F, 0x1C));
        return jp;
    }

    public static ushort* Shaktool_Instr_13(ushort k, ushort* jp)  // 0xAAE587
    {
        QueueSfx2_Max6(Code(0xAAE587, 0x4B));
        return jp;
    }

    public static ushort* Shaktool_Instr_12(ushort k, ushort* jp)  // 0xAAE58F
    {
        Enemy_Shaktool* e = Get_Shaktool(k);
        ushort arg = jp[0];
        CalculateBlockContainingPixelPos((ushort)(e->@base.x_pos + arg), (ushort)(e->@base.y_pos + 28));
        if ((level_data[room_width_in_blocks + cur_block_index] & 0xF000) == 0xA000)
        {
            SpawnPLM(addr_kPlmHeader_D113);
            SpawnEprojWithRoomGfx(addr_kEproj_WreckedShipChozoSpikeFootsteps_1, arg);
        }
        return jp + 1;
    }

    public static ushort* Shaktool_Instr_7(ushort k, ushort* jp)  // 0xAAE5D8
    {
        Enemy_Shaktool* E = Get_Shaktool(k);
        E->shakt_var_C = jp[0];
        Enemy_MoveRight_IgnoreSlopes(k, (short)g_word_AAE630[E->shakt_var_C >> 1] << 8);
        Enemy_MoveDown(k, (short)abs16(g_word_AAE630[E->shakt_var_C >> 1]) << 8);
        EnemyFunc_C8AD(k);
        int v6 = E->shakt_var_C >> 1;
        samus_x_pos = (ushort)(g_word_AAE670[v6] + E->@base.x_pos);
        samus_y_pos = (ushort)(g_word_AAE6B0[v6] + E->@base.y_pos);
        return jp + 1;
    }

    public static ushort* Shaktool_Instr_14(ushort k, ushort* jp)  // 0xAAE6F0
    {
        CallSomeSamusCode(1);
        *(ushort*)&scrolls[6] = 0;
        *(ushort*)&scrolls[8] = 0;
        *(ushort*)&scrolls[9] = 0;
        *(ushort*)&scrolls[13] = 1;
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x17, field_1 = 0x1d, field_2 = 0xd6fc });
        return jp;
    }

    public static void N00bTubeCracks_Init()  // 0xAAE716
    {
        for (int i = 62; i >= 0; i -= 2)
            target_palettes[(i >> 1) + 144] = kN00bTubeCracks_Palette2[i >> 1];
    }

    public static void ChozoStatue_Init()  // 0xAAE725
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        v0->properties |= kEnemyProps_DisableSamusColl | kEnemyProps_ProcessedOffscreen | 0x8000;
        v0->spritemap_pointer = addr_kSpritemap_Nothing_AA;
        v0->instruction_timer = 1;
        v0->timer = 0;
        v0->ai_preinstr = Low(Fn.nullsub_276);
        v0->parameter_1 = 0;
        v0->palette_index = 0;
        gEnemyData(0)->layer = 0;
        ushort parameter_2 = v0->parameter_2;
        v0->current_instruction = g_off_AAE7A2[parameter_2 >> 1];
        if (parameter_2 != 0)
            sub_AAE784();
        else
        {
            for (int i = 30; i >= 0; i -= 2)
            {
                int v3 = i >> 1;
                target_palettes[v3 + 160] = (ushort)kChozoStatue_Palettes[v3];
                target_palettes[v3 + 144] = kChozoStatue_Palette[v3];
            }
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x4a, field_1 = 0x17, field_2 = 0xd6ee });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x17, field_1 = 0x1d, field_2 = 0xd6fc });
        }
    }

    public static void sub_AAE784()  // 0xAAE784
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            target_palettes[v1 + 160] = (ushort)kChozoStatue_Palettes3[v1];
            target_palettes[v1 + 144] = (ushort)kChozoStatue_Palettes2[v1];
        }
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0c, field_1 = 0x1d, field_2 = 0xd6d6 });
    }

    public static void ChozoStatue_Main()  // 0xAAE7A7
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        CallEnemyPreInstr((uint)(v0->ai_preinstr | 0xAA0000));
    }

    public static void Shaktool_PreInstr_0(ushort k)  // 0xAAE7AE
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 1) != 0)
        {
            Enemy_Shaktool* E = Get_Shaktool(k);
            if (E->shakt_parameter_1 != 0)
            {
                E->@base.current_instruction = addr_kShaktool_Ilist_E461;
                E->@base.instruction_timer = 1;
                E->shakt_var_A = 0xff00;
                E->shakt_var_B = 256;
            }
        }
    }
}
