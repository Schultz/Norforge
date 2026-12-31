// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static readonly Rect16U* eproj_spawn_rect = Table<Rect16U>(1);
    public static ushort eproj_spawn_r22;
    public static readonly Point16U* eproj_spawn_pt = Table<Point16U>(1);
    public static ushort eproj_spawn_varE24;
    private static readonly ConstTable<byte> unk_868729 = Table<byte>([
        0, 1, 0x82, 0x83, 0, 0x81, 2, 0x83, 0, 1, 2, 0x83, 0, 0x81, 0x82, 0x83, 0x80, 0x81, 0x82, 0x83,
    ], at: 0x868729);
    private static readonly delegate*<EprojCollInfo*, byte>[] kEprojBlockCollisition_FuncA =
    [
        &EprojColl_ClearCarry, &EprojColl_858E, &EprojColl_ClearCarry, &EprojColl_ClearCarry, &EprojColl_ClearCarry,
        &EprojColl_8506, &EprojColl_ClearCarry, &EprojColl_ClearCarry, &EprojColl_SetCarry, &EprojColl_SetCarry,
        &EprojColl_SetCarry, &EprojColl_SetCarry, &EprojColl_SetCarry, &EprojColl_Unknown8536, &EprojColl_ClearCarry,
        &EprojColl_SetCarry,
    ];
    private static readonly delegate*<EprojCollInfo*, byte>[] kEprojBlockCollisition_FuncB =
    [
        &EprojColl_ClearCarry, &EprojColl_85AD, &EprojColl_ClearCarry, &EprojColl_ClearCarry, &EprojColl_ClearCarry,
        &EprojColl_8506, &EprojColl_ClearCarry, &EprojColl_ClearCarry, &EprojColl_SetCarry, &EprojColl_SetCarry,
        &EprojColl_SetCarry, &EprojColl_SetCarry, &EprojColl_SetCarry, &EprojColl_Unknown8536, &EprojColl_ClearCarry,
        &EprojColl_SetCarry,
    ];
    private static readonly ConstTable<ushort> CrocomireSpikeWallPieces_Tab2 = Table<ushort>([
        0, 0, 0xff0, 0xee0, 0xcc0, 0xaa0, 0x880, 0x660, 0x440, 0x220, 0xff0, 0xee0, 0xcc0, 0xaa0, 0x880, 0x660, 0x440,
        0x220,
    ], at: 0x8691C3);
    private static readonly ConstTable<ushort> CrocomireSpikeWallPieces_Tab1 = Table<ushort>([
        0, 0, 0xff00, 0xee00, 0xcc00, 0xaa00, 0x8800, 0x6600, 0x4400, 0x2200, 0xff00, 0xee00, 0xcc00, 0xaa00, 0x8800,
        0x6600, 0x4400, 0x2200,
    ], at: 0x8691E7);
    private static readonly ConstTable<sbyte> CrocomireSpikeWallPieces_Tab3 = Table<sbyte>([
        0, 0, 0, 0, 4, 0, 4, 0, 3, 0, 3, 0, 2, 0, 2, 0, 1, 0, 1, 0, 6, 0, 5, 0, 4, 0, 3, 0, 2, 0, 2, 0, 1, 0, 1, 0,
    ], at: 0x86920B);
    private static readonly ConstTable<short> kEprojInit_9634_Xvel = Table<short>([-512, -496, -444, -362], at: 0x869382);
    private static readonly ConstTable<short> kEprojInit_9634_Yvel = Table<short>([0, 0x88, 0xfc, 0x16a], at: 0x86938A);
    private static readonly ConstTable<byte> byte_8698B4 = Table<byte>([
        0x10, 0x20, 0x30, 0x40, 0x50, 0x60, 0x70, 0x80, 0xf0, 0xe0, 0xd0, 0xc0, 0xb0, 0xa0, 0x90, 0x80,
    ], at: 0x8698B4);
    private static readonly ConstTable<byte> byte_8698F7 = Table<byte>([
        0x30, 0x44, 0x58, 0x6c, 0x80, 0x94, 0xa8, 0xbc, 0xd0,
    ], at: 0x8698F7);
    private static readonly ConstTable<byte> byte_869979 = Table<byte>([0, 0x20, 0x40, 0x60, 0x80, 0xa0, 0xc0, 0xe0], at: 0x869979);
    private static readonly ConstTable<ushort> word_869A3E = Table<ushort>([0xfd00, 0xfe00, 0xff00], at: 0x869A3E);
    private static readonly ConstTable<short> kEprojInit_MiniKraidSpikes_Tab0 = Table<short>([-2, 12, 24], at: 0x869E7D);
    private static readonly ConstTable<short> word_86A2D6 = Table<short>([64, 72, 80, -64, -72, -80], at: 0x86A2D6);
    private static readonly ConstTable<short> kEprojInit_BombTorizoExplosiveSwipe_Tab0 = Table<short>([
        -30, -40, -47, -31, -21, -1, -28, -43, -48, -31, -21,
    ], at: 0x86A738);
    private static readonly ConstTable<short> kEprojInit_BombTorizoExplosiveSwipe_Tab1 = Table<short>([
        -52, -28, -11, 9, 21, 20, -52, -27, -10, 9, 20,
    ], at: 0x86A74E);
    private static readonly ConstTable<short> kEprojInit_BombTorizoStatueBreaking_Xpos = Table<short>([
        8, 0x18, -8, 8, 0x18, -8, 8, 0x18, 8, -8, 0x18, 8, -8, 0x18, 8, -8,
    ], at: 0x86A7CB);
    private static readonly ConstTable<short> kEprojInit_BombTorizoStatueBreaking_Ypos = Table<short>([
        -8, -8, 8, 8, 8, 0x18, 0x18, 0x18,
    ], at: 0x86A7EB);
    private static readonly ConstTable<short> kEprojInit_BombTorizoStatueBreaking_Yvel = Table<short>([
        256, 256, 256, 256, 256, 256, 256, 256,
    ], at: 0x86A7FB);
    private static readonly ConstTable<short> kEprojInit_BombTorizoStatueBreaking_F = Table<short>([
        16, 16, 16, 16, 16, 16, 16, 16,
    ], at: 0x86A80B);
    private static readonly ConstTable<short> kEprojInit_BombTorizoLowHealthExplode_X = Table<short>([
        0, 12, -12, 0, 16, -16,
    ], at: 0x86A859);
    private static readonly ConstTable<short> kEprojInit_BombTorizoLowHealthExplode_Y = Table<short>([
        -8, -8, -8, -20, -20, -20,
    ], at: 0x86A865);
    private static readonly ConstTable<short> word_86B205 = Table<short>([-30, 0x1e], at: 0x86B205);
    private static readonly ConstTable<short> word_86B65B = Table<short>([
        -16, 16, -96, -64, -128, -32, -96, 64, -128, 32, 16, 16, 96, -64, 112, -64, 128, -64, 144, -64,
    ], at: 0x86B65B);
    private static readonly ConstTable<short> word_86B6B1 = Table<short>([-64, 512, 64, 512], at: 0x86B6B1);
    private static readonly ConstTable<ushort> kEprojInit_TourianStatueEyeGlow_X = Table<ushort>([
        0x84, 0x7a, 0x9e, 0x68,
    ], at: 0x86B90E);
    private static readonly ConstTable<ushort> kEprojInit_TourianStatueEyeGlow_Y = Table<ushort>([
        0x90, 0x51, 0x80, 0x72,
    ], at: 0x86B916);
    private static readonly ConstTable<ushort> kEprojInit_TourianStatueEyeGlow_Colors = Table<ushort>([
        0x6bff, 0x33b, 0x216, 0x173, 0x7f5f, 0x7c1f, 0x5816, 0x300c, 0x7f5a, 0x7ec0, 0x6de0, 0x54e0, 0x6bfa, 0x3be0,
        0x2680, 0x1580,
    ], at: 0x86B91E);
    private static readonly ConstTable<short> kEprojInit_ShaktoolAttackMiddleBackCircle_X = Table<short>([
        0, 12, 16, 12, 0, -12, -16, -12,
    ], at: 0x86BDE3);
    private static readonly ConstTable<short> kEprojInit_ShaktoolAttackMiddleBackCircle_Y = Table<short>([
        -16, -12, 0, 12, 16, 12, 0, -12,
    ], at: 0x86BDF3);
    private static readonly ConstTable<short> kEprojInit_MotherBrainRoomTurrets_X = Table<short>([
        0x398, 0x348, 0x328, 0x2d8, 0x288, 0x268, 0x218, 0x1c8, 0x1a8, 0x158, 0x108, 0xe8,
    ], at: 0x86BE89);
    private static readonly ConstTable<short> EprojInit_MotherBrainRoomTurrets_Y = Table<short>([
        0x30, 0x40, 0x40, 0x30, 0x40, 0x40, 0x30, 0x40, 0x40, 0x30, 0x40, 0x40,
    ], at: 0x86BEA1);
    private static readonly ConstTable<short> kEproj_MotherBrainRoomTurretBullets_X = Table<short>([
        -17, -12, 0, 12, 17, 12, 0, -12,
    ], at: 0x86BF9F);
    private static readonly ConstTable<short> kEproj_MotherBrainRoomTurretBullets_Y = Table<short>([
        -9, 3, 7, 3, -9, -19, -21, -19,
    ], at: 0x86BFAF);
    private static readonly ConstTable<short> kEproj_MotherBrainRoomTurretBullets_Xvel = Table<short>([
        -704, -498, 0, 498, 704, 498, 0, -498,
    ], at: 0x86BFBF);
    private static readonly ConstTable<short> kEproj_MotherBrainRoomTurretBullets_Yvel = Table<short>([
        0, 498, 704, 498, 0, -498, -704, -498,
    ], at: 0x86BFCF);
    private static readonly ConstTable<short> kMotherBrainsBomb_Yaccel = Table<short>([
        7, 0x10, 0x20, 0x40, 0x70, 0xb0, 0xf0, 0x130, 0x170, 0,
    ], at: 0x86C550);
    private static readonly ConstTable<short> kEprojInit_MotherBrainsDrool = Table<short>([
        6, 0x14, 0xe, 0x12, 8, 0x17, 0xa, 0x13, 0xb, 0x19, 0xc, 0x12,
    ], at: 0x86C86E);
    private static readonly ConstTable<short> kEprojInit_MotherBrainGlassShatteringShard_X = Table<short>([
        8, -40, -16,
    ], at: 0x86CE61);
    private static readonly ConstTable<short> kEprojInit_MotherBrainGlassShatteringShard_Y = Table<short>([
        32, 32, 32,
    ], at: 0x86CE67);
    private static readonly ushort word_86D082 = 0xe0;
    private static readonly ushort g_word_86D086 = 0x200;
    private static readonly ushort g_word_86D084 = 0x30;
    private static readonly ConstTable<short> word_86D21A = Table<short>([0, 32, 32, 32, 0, -32, -32, -32], at: 0x86D21A);
    private static readonly ConstTable<short> word_86D22A = Table<short>([-32, -32, 0, 32, 32, 32, 0, -32], at: 0x86D22A);
    private static readonly ConstTable<short> kEprojInit_N00bTubeShards_X = Table<short>([
        -56, -64, -20, -40, -64, -48, -24, -40, 0, -8,
    ], at: 0x86D710);
    private static readonly ConstTable<short> kEprojInit_N00bTubeShards_Y = Table<short>([
        8, -12, -26, -24, -32, 28, 16, -8, -24, 16,
    ], at: 0x86D724);
    private static readonly ConstTable<short> kEprojInit_N00bTubeShards_Xvel = Table<short>([
        -384, -384, -160, -288, -288, -320, -96, -352, 0, -64,
    ], at: 0x86D738);
    private static readonly ConstTable<short> kEprojInit_N00bTubeShards_Yvel = Table<short>([
        320, -256, -416, -288, -288, 448, 576, -96, -288, 384,
    ], at: 0x86D74C);
    private static readonly ConstTable<ushort> kEprojInit_N00bTubeReleasedAirBubbles_X = Table<ushort>([
        40, 80, 104, 120, 152, 184,
    ], at: 0x86D7A7);
    private static readonly ConstTable<ushort> kEprojInit_N00bTubeReleasedAirBubbles_Y = Table<ushort>([
        80, 72, 84, 32, 64, 84,
    ], at: 0x86D7B3);
    private static readonly delegate*<ushort, void>[] kEprojPreInstr_SpikeShootingPlantSpikes =
    [
        &EprojPreInstr_SpikeShootingPlantSpikes_0_MoveX1, &EprojPreInstr_SpikeShootingPlantSpikes_1_MoveY1,
        &EprojPreInstr_SpikeShootingPlantSpikes_2_MoveX2, &EprojPreInstr_SpikeShootingPlantSpikes_0_MoveX1,
        &EprojPreInstr_SpikeShootingPlantSpikes_4_MoveY2, &EprojPreInstr_SpikeShootingPlantSpikes_2_MoveX2,
        &EprojPreInstr_SpikeShootingPlantSpikes_6_MoveX1Y1, &EprojPreInstr_SpikeShootingPlantSpikes_7_MoveX2Y1,
        &EprojPreInstr_SpikeShootingPlantSpikes_8_MoveX1Y2, &EprojPreInstr_SpikeShootingPlantSpikes_9_MoveX2Y2,
    ];
    private static readonly ConstTable<short> word_86DCB9 = Table<short>([-64, -56, -48, -40, -32], at: 0x86DCB9);
    private static readonly ConstTable<short> kEprojInit_SporeSpawners_X = Table<short>([0x20, 0x60, 0xa0, 0xe0], at: 0x86DCE6);
    private static readonly delegate*<void>[] off_86F0AD =
    [
        null, &Eproj_Pickup_SmallHealth, &Eproj_Pickup_BigHealth, &Eproj_Pickup_PowerBombs, &Eproj_Pickup_Missiles,
        &Eproj_Pickup_SuperMissiles, null,
    ];
    private static readonly ConstTable<byte> byte_86F25E = Table<byte>([1, 2, 4, 6, 5, 3], at: 0x86F25E);
    private static ushort* g_off_86C040 => (ushort*)RomPtr(0x86C040);
    private static ushort* g_word_869059 => (ushort*)RomPtr(0x869059);
    private static ushort* g_word_86F3D4 => (ushort*)RomPtr(0x86F3D4);
    private static byte* kAlignYPos_Tab0 => RomPtr(0x948B2B);
    private static uint* kCommonEnemySpeeds_Quadratic32 => (uint*)RomPtr(0xA0CBC7);
    private static ushort* kCommonEnemySpeeds_Quadratic_Copy => (ushort*)RomPtr(0xA0CBC7);
    private static ushort* kEprojInit_BombTorizoStatueBreaking_InstrList => (ushort*)RomPtr(0x86A7AB);
    private static ushort* kEprojInit_BotwoonsBody_InstrLists => (ushort*)RomPtr(0x86E9F1);
    private static ushort* kEprojInit_MotherBrainGlassShatteringShard_InstrPtrs => (ushort*)RomPtr(0x86CE41);
    private static ushort* kEprojInit_N00bTubeShards_InstrPtrs => (ushort*)RomPtr(0x86D760);
    private static ushort* kEproj_MotherBrainRoomTurrets_AllowedRotations => (ushort*)RomPtr(0x86BEC9);
    private static ushort* kEproj_MotherBrainRoomTurrets_DirectionIndexes => (ushort*)RomPtr(0x86BEE1);
    private static ushort* kEproj_MotherBrainRoomTurrets_InstrLists => (ushort*)RomPtr(0x86BEB9);
    private static ushort* kScreenShakeOffsets => (ushort*)RomPtr(0x86846B);
    private static byte* kSporeMovementData => RomPtr(0x86DD6C);
    private static ushort* off_868A75 => (ushort*)RomPtr(0x868A75);
    private static ushort* off_86A2E2 => (ushort*)RomPtr(0x86A2E2);
    private static ushort* off_86A64D => (ushort*)RomPtr(0x86A64D);
    private static ushort* off_86B209 => (ushort*)RomPtr(0x86B209);
    private static ushort* off_86BB1E => (ushort*)RomPtr(0x86BB1E);
    private static ushort* off_86C929 => (ushort*)RomPtr(0x86C929);
    private static ushort* off_86D96A => (ushort*)RomPtr(0x86D96A);
    private static ushort* off_86E42C => (ushort*)RomPtr(0x86E42C);
    private static ushort* off_86EF04 => (ushort*)RomPtr(0x86EF04);
    private static ushort* off_86EFD5 => (ushort*)RomPtr(0x86EFD5);
    private static ushort* word_869105 => (ushort*)RomPtr(0x869105);
    private static ushort* word_86DEB6 => (ushort*)RomPtr(0x86DEB6);
    private static ushort* word_86E47E => (ushort*)RomPtr(0x86E47E);

    public static void EnableEprojs()  // 0x868000
    {
        eproj_enable_flag |= 0x8000;
    }

    public static void DisableEprojs()  // 0x86800B
    {
        eproj_enable_flag &= 0x7fff;
    }

    public static void ClearEprojs()  // 0x868016
    {
        for (int i = 34; i >= 0; i -= 2)
            eproj_id[i >> 1] = 0;
    }

    public static void SpawnEprojInner(ushort j, ushort gfx_idx)  // 0x868027
    {
        ushort v3 = 34;
        while (eproj_id[v3 >> 1] != 0)
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                return;
        }
        int v4 = v3 >> 1;
        eproj_gfx_idx[v4] = gfx_idx;
        eproj_id[v4] = j;
        EprojDef* Edef = get_EprojDef(j);
        eproj_pre_instr[v4] = Edef->pre_instr_ptr;
        eproj_instr_list_ptr[v4] = Edef->instr_list;
        eproj_radius[v4] = Edef->radius;
        eproj_properties[v4] = Edef->properties;
        eproj_instr_timers[v4] = 1;
        eproj_spritemap_ptr[v4] = 0x8000;
        eproj_E[v4] = 0;
        eproj_F[v4] = 0;
        eproj_timers[v4] = 0;
        eproj_x_subpos[v4] = 0;
        eproj_y_subpos[v4] = 0;
        eproj_G[v4] = 0;
        CallEprojInit((uint)(Edef->init_code_ptr | 0x860000), v3);
    }

    public static void SpawnEprojWithGfx(ushort a, ushort k, ushort j)  // 0x868027
    {
        eproj_init_param_1 = a;
        EnemyData* E = gEnemyData(k);
        SpawnEprojInner(j, (ushort)(E->vram_tiles_index | E->palette_index));
    }

    public static void SpawnEprojWithRoomGfx(ushort j, ushort a)  // 0x868097
    {
        eproj_init_param_1 = a;
        SpawnEprojInner(j, 0);
    }

    public static void EprojRunOne(ushort k)  // 0x868125
    {
        CallEprojPreInstr((uint)(eproj_pre_instr[k >> 1] | 0x860000), k);
        ushort v1 = eproj_index;
        int v2 = eproj_index >> 1;
        if (eproj_instr_timers[v2]-- == 1)
        {
            byte* @base = RomBankBase(0x86);
            byte* p = @base + eproj_instr_list_ptr[v2];
            while (true)
            {
                if ((Word(p) & 0x8000) == 0)
                    break;
                p = CallEprojInstr((uint)(Word(p) | 0x860000), v1, p + 2);
                if ((nuint)p < 0x10000)
                {
                    if (p == null)
                        return;
                    p = @base + (nuint)p;
                }
            }
            int v7 = v1 >> 1;
            eproj_instr_timers[v7] = Word(p);
            eproj_spritemap_ptr[v7] = Word(p + 2);
            eproj_instr_list_ptr[v7] = (ushort)(int)(p + 4 - @base);
        }
    }

    public static void EprojRunAll()  // 0x868104
    {
        if ((eproj_enable_flag & 0x8000) != 0)
            for (int i = 34; i >= 0; i -= 2)
            {
                eproj_index = (ushort)i;
                if (eproj_id[i >> 1] != 0)
                {
                    EprojRunOne((ushort)i);
                    i = eproj_index;
                }
            }
    }

    public static byte* EprojInstr_Delete(ushort k, byte* epjp)  // 0x868154
    {
        eproj_id[k >> 1] = 0;
        return null;
    }

    public static byte* EprojInstr_Sleep(ushort k, byte* epjp)  // 0x868159
    {
        eproj_instr_list_ptr[k >> 1] = (ushort)((int)(epjp - RomBankBase(0x86)) - 2);
        return null;
    }

    public static byte* EprojInstr_SetPreInstr_(ushort k, byte* epjp)  // 0x868161
    {
        eproj_pre_instr[k >> 1] = Word(epjp);
        return epjp + 2;
    }

    public static byte* EprojInstr_ClearPreInstr(ushort k, byte* epjp)  // 0x86816A
    {
        eproj_pre_instr[k >> 1] = 0x8170;
        return epjp;
    }

    public static void CallEprojFunc(uint ea, uint k)
    {
        switch (ea)
        {
            case Fn.SpawnMotherBrainDeathBeam: SpawnMotherBrainDeathBeam((ushort)k); return;
            default: Unreachable(); break;
        }
    }

    public static byte* EprojInstr_CallFunc(ushort k, byte* epjp)  // 0x868171
    {
        CallEprojFunc(Load24((LongPtr*)epjp), k);
        return epjp + 3;
    }

    public static byte* EprojInstr_Goto(ushort k, byte* epjp)  // 0x8681AB
    {
        return (byte*)(nuint)(Word(epjp));
    }

    public static byte* EprojInstr_GotoRel(ushort k, byte* epjp)  // 0x8681B0
    {
        return epjp + (sbyte)*epjp;
    }

    public static byte* EprojInstr_DecTimerAndGotoIfNonZero(ushort k, byte* epjp)  // 0x8681C6
    {
        int v2 = k >> 1;
        if (eproj_timers[v2]-- == 1)
            return epjp + 2;
        else
            return EprojInstr_Goto(k, epjp);
    }

    public static byte* EprojInstr_DecTimerAndGotoRelIfNonZero(ushort k, byte* epjp)  // 0x8681CE
    {
        int v2 = k >> 1;
        if (eproj_timers[v2]-- == 1)
            return epjp + 1;
        else
            return EprojInstr_GotoRel(k, epjp);
    }

    public static byte* EprojInstr_SetTimer(ushort k, byte* epjp)  // 0x8681D5
    {
        eproj_timers[k >> 1] = Word(epjp);
        return epjp + 2;
    }

    public static byte* EprojInstr_MoveRandomlyWithinRadius(ushort k, byte* epjp)  // 0x8681DF
    {
        sbyte Random;
        sbyte v4;
        short v6;
        ushort r18 = NextRandom();
        do
        {
            Random = (sbyte)NextRandom();
            v4 = (sbyte)((*epjp & Random) - epjp[1]);
        }
        while (v4 < 0);
        eproj_x_pos[k >> 1] += (ushort)(Sign16(r18) ? -(byte)v4 : (byte)v4);
        do
        {
            ((byte*)&v6)[0] = (byte)NextRandom();
            ((byte*)&v6)[0] = (byte)((epjp[2] & v6) - epjp[3]);
        }
        while ((v6 & 0x80) != 0);
        v6 = (byte)v6;
        if ((r18 & 0x4000) != 0)
            v6 = (short)-(byte)v6;
        eproj_y_pos[k >> 1] += (ushort)v6;
        return epjp + 4;
    }

    public static byte* EprojInstr_SetProjectileProperties(ushort k, byte* epjp)  // 0x868230
    {
        eproj_properties[k >> 1] |= Word(epjp);
        return epjp + 2;
    }

    public static byte* EprojInstr_ClearProjectileProperties(ushort k, byte* epjp)  // 0x86823C
    {
        eproj_properties[k >> 1] &= Word(epjp);
        return epjp + 2;
    }

    public static byte* EprojInstr_EnableCollisionWithSamusProj(ushort k, byte* epjp)  // 0x868248
    {
        eproj_properties[k >> 1] |= 0x8000;
        return epjp;
    }

    public static byte* EprojInstr_DisableCollisionWithSamusProj(ushort k, byte* epjp)  // 0x868252
    {
        eproj_properties[k >> 1] &= 0x7fff;
        return epjp;
    }

    public static byte* EprojInstr_DisableCollisionWithSamus(ushort k, byte* epjp)  // 0x86825C
    {
        eproj_properties[k >> 1] |= 0x2000;
        return epjp;
    }

    public static byte* EprojInstr_EnableCollisionWithSamus(ushort k, byte* epjp)  // 0x868266
    {
        eproj_properties[k >> 1] &= 0xdfff;
        return epjp;
    }

    public static byte* EprojInstr_SetToNotDieOnContact(ushort k, byte* epjp)  // 0x868270
    {
        eproj_properties[k >> 1] |= 0x4000;
        return epjp;
    }

    public static byte* EprojInstr_SetToDieOnContact(ushort k, byte* epjp)  // 0x86827A
    {
        eproj_properties[k >> 1] &= 0xbfff;
        return epjp;
    }

    public static byte* EprojInstr_SetLowPriority(ushort k, byte* epjp)  // 0x868284
    {
        eproj_properties[k >> 1] |= 0x1000;
        return epjp;
    }

    public static byte* EprojInstr_SetHighPriority(ushort k, byte* epjp)  // 0x86828E
    {
        eproj_properties[k >> 1] &= 0xefff;
        return epjp;
    }

    public static byte* EprojInstr_SetXyRadius(ushort k, byte* epjp)  // 0x868298
    {
        eproj_radius[k >> 1] = Word(epjp);
        return epjp + 2;
    }

    public static byte* EprojInstr_SetXyRadiusZero(ushort k, byte* epjp)  // 0x8682A1
    {
        eproj_radius[k >> 1] = 0;
        return epjp;
    }

    public static byte* EprojInstr_CalculateDirectionTowardsSamus(ushort k, byte* epjp)  // 0x8682A5
    {
        int v2 = k >> 1;
        ushort x = (ushort)(samus_x_pos - eproj_x_pos[v2]);
        ushort y = (ushort)(samus_y_pos - eproj_y_pos[v2]);
        ushort v3 = (ushort)(2 * CalculateAngleFromXY(x, y));
        int v4 = eproj_index >> 1;
        eproj_E[v4] = v3;
        int v5 = v3 >> 1;
        eproj_x_vel[v4] = (ushort)kSinCosTable8bit_Sext[v5 + 64];
        eproj_y_vel[v4] = (ushort)kSinCosTable8bit_Sext[v5];
        return epjp;
    }

    public static byte* EprojInstr_WriteColorsToPalette(ushort k, byte* epjp)  // 0x8682D5
    {
        ushort v3 = Word(epjp + 2);
        int n = epjp[4];
        ushort v4 = Word(epjp);
        do
        {
            palette_buffer[v3 >> 1] = *(ushort*)RomPtr(0x86, v4);
            v4 += 2;
            v3 += 2;
        }
        while ((--n & 0x8000) == 0);
        return epjp + 5;
    }

    public static byte* EprojInstr_QueueMusic(ushort k, byte* epjp)  // 0x8682FD
    {
        QueueMusic_Delayed8(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx1_Max6(ushort k, byte* epjp)  // 0x868309
    {
        QueueSfx1_Max6(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx2_Max6(ushort k, byte* epjp)  // 0x868312
    {
        QueueSfx2_Max6(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx3_Max6(ushort k, byte* epjp)  // 0x86831B
    {
        QueueSfx3_Max6(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx1_Max15(ushort k, byte* epjp)  // 0x868324
    {
        QueueSfx1_Max15(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx2_Max15(ushort k, byte* epjp)  // 0x86832D
    {
        QueueSfx2_Max15(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx3_Max15(ushort k, byte* epjp)  // 0x868336
    {
        QueueSfx3_Max15(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx1_Max3(ushort k, byte* epjp)  // 0x86833F
    {
        QueueSfx1_Max3(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx2_Max3(ushort k, byte* epjp)  // 0x868348
    {
        QueueSfx2_Max3(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx3_Max3(ushort k, byte* epjp)  // 0x868351
    {
        QueueSfx3_Max3(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx1_Max9(ushort k, byte* epjp)  // 0x86835A
    {
        QueueSfx1_Max9(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx2_Max9(ushort k, byte* epjp)  // 0x868363
    {
        QueueSfx2_Max9(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx3_Max9(ushort k, byte* epjp)  // 0x86836C
    {
        QueueSfx3_Max9(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx1_Max1(ushort k, byte* epjp)  // 0x868375
    {
        QueueSfx1_Max1(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx2_Max1(ushort k, byte* epjp)  // 0x86837E
    {
        QueueSfx2_Max1(*epjp);
        return epjp + 1;
    }

    public static byte* EprojInstr_QueueSfx3_Max1(ushort k, byte* epjp)  // 0x868387
    {
        QueueSfx3_Max1(*epjp);
        return epjp + 1;
    }

    public static void DrawLowPriorityEprojs()  // 0x868390
    {
        Point16U pt = GetValuesForScreenShaking();
        for (int i = 34; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (eproj_id[v1] != 0)
                if ((eproj_properties[v1] & 0x1000) != 0)
                    DrawEprojs((ushort)i, pt);
        }
    }

    public static void DrawHighPriorityEprojs()  // 0x8683B2
    {
        Point16U pt = GetValuesForScreenShaking();
        for (int i = 34; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (eproj_id[v1] != 0)
                if ((eproj_properties[v1] & 0x1000) == 0)
                    DrawEprojs((ushort)i, pt);
        }
    }

    public static void DrawEprojs(ushort k, Point16U pt)  // 0x8683D6
    {
        int v1 = k >> 1;
        ushort v2 = eproj_spritemap_ptr[v1];
        ushort r26 = (byte)eproj_gfx_idx[v1];
        ushort R28 = (ushort)(eproj_gfx_idx[v1] & 0xFF00);
        ushort r20 = (ushort)(pt.x + eproj_x_pos[v1] - layer1_x_pos);
        if (View.Near(r20))
        {
            ushort v3 = (ushort)(pt.y + eproj_y_pos[v1] - layer1_y_pos);
            ushort r18 = v3;
            if ((v3 & 0xFF00) != 0)
            {
                if ((v3 + 128 & 0xFE00) == 0)
                    DrawEprojSpritemapWithBaseTileOffscreen(0x8D, v2, r20, r18, r26, R28);
            }
            else
                DrawEprojSpritemapWithBaseTile(0x8D, v2, r20, r18, r26, R28);
        }
    }

    public static Point16U GetValuesForScreenShaking()  // 0x868427
    {
        ushort R34;
        ushort R36;
        if (earthquake_timer != 0 && time_is_frozen_flag == 0 && Sign16(earthquake_type - 36))
        {
            int v0 = (ushort)(4 * earthquake_type) >> 1;
            if ((earthquake_timer & 2) != 0)
            {
                R36 = (ushort)-kScreenShakeOffsets[v0];
                R34 = (ushort)-kScreenShakeOffsets[v0 + 1];
            }
            else
            {
                R36 = kScreenShakeOffsets[v0];
                R34 = kScreenShakeOffsets[v0 + 1];
            }
        }
        else
        {
            R34 = 0;
            R36 = 0;
        }
        return new Point16U { x = R36, y = R34 };
    }

    public static byte EprojColl_8506(EprojCollInfo* eci)  // 0x868506
    {
        if (BTS[cur_block_index] != 0)
        {
            cur_block_index += (ushort)(sbyte)BTS[cur_block_index];
            return 0xff;
        }
        return 0;
    }

    public static byte EprojColl_Unknown8536(EprojCollInfo* eci)  // 0x86853C
    {
        if (BTS[cur_block_index] != 0)
        {
            cur_block_index += (ushort)((sbyte)BTS[cur_block_index] * room_width_in_blocks);
            return 0xff;
        }
        return 0;
    }

    public static byte EprojColl_ClearCarry(EprojCollInfo* eci)  // 0x86858A
    {
        return 0;
    }

    public static byte EprojColl_SetCarry(EprojCollInfo* eci)  // 0x86858C
    {
        return 1;
    }

    public static byte EprojColl_858E(EprojCollInfo* eci)  // 0x86858E
    {
        ushort v0 = (ushort)(BTS[cur_block_index] & 0x1F);
        if (v0 < 5)
            return EprojColl_85C2(eci, v0, cur_block_index);
        current_slope_bts = BTS[cur_block_index];
        return EprojColl_873D();
    }

    public static byte EprojColl_85AD(EprojCollInfo* eci)  // 0x8685AD
    {
        ushort v0 = (ushort)(BTS[cur_block_index] & 0x1F);
        if (v0 >= 5)
            return EprojColl_874E(eci);
        else
            return EprojColl_8676(eci, v0, cur_block_index, 0);
    }

    public static byte EprojColl_85C2(EprojCollInfo* eci, ushort a, ushort k)
    {
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v2 = 0;
        int v3 = 0;
        ushort v4 = 0;
        int v6 = 0;
        ushort v7 = 0;
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v2 = (ushort)(4 * a + (temp_collision_DD6 ^ (eci->eci_r34 & 8) >> 3));
        if (eci->eci_r32 == 0)
        {
            v3 = eproj_index >> 1;
            if ((eproj_y_pos[v3] - eci->eci_r30 & 8) != 0 || ((unk_868729[v2] & 0x80) != 0 ? -1 : 0) >= 0)
            {
                v4 = (ushort)(v2 ^ 2);
                if ((eci->eci_r30 + eproj_y_pos[v3] - 1 & 8) == 0 || ((unk_868729[v4] & 0x80) != 0 ? -1 : 0) >= 0)
                    return 0;
            }
            goto LABEL_17;
        }
        if (eci->eci_r26 == 0)
        {
            if ((eci->eci_r30 + eproj_y_pos[eproj_index >> 1] - 1 & 8) == 0)
            {
                if (((unk_868729[v2] & 0x80) != 0 ? -1 : 0) >= 0)
                    return 0;
                goto LABEL_17;
            }
            goto LABEL_14;
        }
        if (!(eci->eci_r26 != eci->eci_r32 || (eproj_y_pos[eproj_index >> 1] - eci->eci_r30 & 8) == 0))
            goto end_1;
        LABEL_14:
        if (((unk_868729[v2] & 0x80) != 0 ? -1 : 0) < 0)
            goto LABEL_17;
        end_1:
        ;
        if (((unk_868729[v2 ^ 2] & 0x80) != 0 ? -1 : 0) >= 0)
            return 0;
        LABEL_17:
        ;
        v6 = eproj_index >> 1;
        eproj_x_subpos[v6] = 0;
        if ((eci->eci_r20 & 0x8000) != 0)
            v7 = (ushort)(eci->eci_r28 + (eci->eci_r34 | 7) + 1);
        else
            v7 = (ushort)((eci->eci_r34 & 0xFFF8) - eci->eci_r28);
        eproj_x_pos[v6] = v7;
        return 1;
    }

    public static byte EprojColl_8676(EprojCollInfo* eci, ushort a, ushort k, ushort j)  // 0x868676
    {
        ushort v2 = 0;
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v3 = 0;
        int v4 = 0;
        ushort v5 = 0;
        int v7 = 0;
        ushort v8 = 0;
        v2 = eproj_index;
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v3 = (ushort)(4 * a + (temp_collision_DD6 ^ (eci->eci_r34 & 8) >> 2));
        if (eci->eci_r32 == 0)
        {
            v4 = v2 >> 1;
            if ((eproj_x_pos[v4] - eci->eci_r28 & 8) != 0 || ((unk_868729[v3] & 0x80) != 0 ? -1 : 0) >= 0)
            {
                v5 = (ushort)(v3 ^ 1);
                if ((eci->eci_r28 + eproj_x_pos[v4] - 1 & 8) == 0 || ((unk_868729[v5] & 0x80) != 0 ? -1 : 0) >= 0)
                    return 0;
            }
            goto LABEL_17;
        }
        if (eci->eci_r26 == 0)
        {
            if ((eci->eci_r28 + eproj_x_pos[eproj_index >> 1] - 1 & 8) == 0)
            {
                if (((unk_868729[v3] & 0x80) != 0 ? -1 : 0) >= 0)
                    return 0;
                goto LABEL_17;
            }
            goto LABEL_14;
        }
        if (!(eci->eci_r26 != eci->eci_r32 || (eproj_x_pos[eproj_index >> 1] - eci->eci_r28 & 8) == 0))
            goto end_1;
        LABEL_14:
        if (((unk_868729[v3] & 0x80) != 0 ? -1 : 0) < 0)
            goto LABEL_17;
        end_1:
        ;
        if (((unk_868729[v3 ^ 1] & 0x80) != 0 ? -1 : 0) >= 0)
            return 0;
        LABEL_17:
        ;
        v7 = eproj_index >> 1;
        eproj_y_subpos[v7] = 0;
        if ((eci->eci_r20 & 0x8000) != 0)
            v8 = (ushort)(eci->eci_r30 + (eci->eci_r34 | 7) + 1);
        else
            v8 = (ushort)((eci->eci_r34 & 0xFFF8) - eci->eci_r30);
        eproj_y_pos[v7] = v8;
        return 1;
    }

    public static byte EprojColl_873D()  // 0x86873D
    {
        return 0;
    }

    public static byte EprojColl_874E(EprojCollInfo* eci)  // 0x86874E
    {
        short v3;
        short v5;
        ushort v6;
        ushort v7;
        short v8;
        short v11;
        short v12;
        ushort v13;
        ushort v14;
        short v15;
        ushort v0 = eproj_index;
        if ((eci->eci_r20 & 0x8000) != 0)
        {
            ushort v9 = cur_block_index;
            ushort mod = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
            int v10 = v0 >> 1;
            v11 = (short)(eproj_x_pos[v10] >> 4);
            if (v11 == mod)
            {
                ushort temp_collision_DD4 = (ushort)(eci->eci_r24 - eci->eci_r30 & 0xF ^ 0xF);
                ushort temp_collision_DD6 = (ushort)(16 * (BTS[v9] & 0x1F));
                v12 = (short)(BTS[v9] << 8);
                if (v12 < 0 && After((v12 & 0x4000) != 0 ? (v13 = (ushort)(eproj_x_pos[v10] ^ 0xF)) : (v13 = eproj_x_pos[v10]), After(v14 = (ushort)(temp_collision_DD6 + (v13 & 0xF)), After(v15 = (short)((kAlignYPos_Tab0[v14] & 0x1F) - temp_collision_DD4 - 1), (kAlignYPos_Tab0[v14] & 0x1F) - temp_collision_DD4 == 1)) || v15 < 0))
                {
                    eproj_y_pos[v10] = (ushort)(eci->eci_r24 - v15);
                    eproj_y_subpos[v10] = 0;
                    return 1;
                }
                else
                    return 0;
            }
            else
                return 0;
        }
        else
        {
            ushort v1 = cur_block_index;
            ushort mod = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
            int v2 = v0 >> 1;
            v3 = (short)(eproj_x_pos[v2] >> 4);
            if (v3 == mod)
            {
                ushort temp_collision_DD4 = (ushort)(eci->eci_r30 + eci->eci_r24 - 1 & 0xF);
                ushort temp_collision_DD6 = (ushort)(16 * (BTS[v1] & 0x1F));
                v5 = (short)(BTS[v1] << 8);
                if (v5 >= 0 && After((v5 & 0x4000) != 0 ? (v6 = (ushort)(eproj_x_pos[v2] ^ 0xF)) : (v6 = eproj_x_pos[v2]), After(v7 = (ushort)(temp_collision_DD6 + (v6 & 0xF)), After(v8 = (short)((kAlignYPos_Tab0[v7] & 0x1F) - temp_collision_DD4 - 1), (kAlignYPos_Tab0[v7] & 0x1F) - temp_collision_DD4 == 1)) || v8 < 0))
                {
                    eproj_y_pos[v2] = (ushort)(eci->eci_r24 + v8);
                    eproj_y_subpos[v2] = 0xffff;
                    return 1;
                }
                else
                    return 0;
            }
            else
                return 0;
        }
    }

    public static byte EprojBlockCollisition_CheckHorizontal(EprojCollInfo* eci, ushort k)
    {
        byte rv;
        cur_block_index = (ushort)(k >> 1);
        do
            rv = kEprojBlockCollisition_FuncA[(level_data[cur_block_index] & 0xF000) >> 12](eci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static byte EprojBlockCollisition_CheckVertical(EprojCollInfo* eci, ushort k)  // 0x86889E
    {
        byte rv;
        cur_block_index = (ushort)(k >> 1);
        do
            rv = kEprojBlockCollisition_FuncB[(level_data[cur_block_index] & 0xF000) >> 12](eci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static byte EprojBlockCollisition_Horiz(ushort k)  // 0x8688B6
    {
        int v1 = k >> 1;
        int amt = (short)eproj_x_vel[v1] << 8;
        ushort R30 = (byte)(eproj_radius[v1] >> 8);
        ushort R28 = (byte)eproj_radius[v1];
        ushort r26 = (ushort)(eproj_y_pos[v1] - R30 & 0xFFF0);
        r26 = (ushort)((ushort)(R30 + eproj_y_pos[v1] - 1 - r26) >> 4);
        ushort R32 = r26;
        ushort prod = Mult8x8((byte)((ushort)(eproj_y_pos[v1] - R30) >> 4), (byte)room_width_in_blocks);
        ushort v3 = (ushort)((uint)amt + ((uint)eproj_x_pos[v1] << 16 | eproj_x_subpos[v1]) >> 16);
        ushort r22 = (ushort)(amt + eproj_x_subpos[v1]);
        ushort r24 = v3;
        ushort v4;
        if (amt < 0)
            v4 = (ushort)(v3 - R28);
        else
            v4 = (ushort)(R28 + v3 - 1);
        EprojCollInfo eci = new EprojCollInfo { eci_r20 = (ushort)(amt >> 16), eci_r24 = r24, eci_r26 = r26, eci_r28 = R28, eci_r30 = R30, eci_r32 = R32, eci_r34 = v4 };
        ushort v5 = (ushort)(2 * (prod + (v4 >> 4)));
        while ((EprojBlockCollisition_CheckHorizontal(&eci, v5) & 1) == 0)
        {
            v5 += (ushort)(room_width_in_blocks * 2);
            if ((--eci.eci_r26 & 0x8000) != 0)
            {
                int v6 = k >> 1;
                eproj_x_subpos[v6] = r22;
                eproj_x_pos[v6] = r24;
                return 0;
            }
        }
        int v8 = k >> 1;
        eproj_x_subpos[v8] = 0;
        if (amt < 0)
        {
            ushort v10 = (ushort)(eci.eci_r28 + (eci.eci_r34 | 0xF) + 1);
            if (v10 <= eproj_x_pos[v8])
                eproj_x_pos[v8] = v10;
        }
        else
        {
            ushort v9 = (ushort)((eci.eci_r34 & 0xFFF0) - eci.eci_r28);
            if (v9 >= eproj_x_pos[v8])
                eproj_x_pos[v8] = v9;
        }
        return 1;
    }

    public static byte EprojBlockCollisition_Vertical(ushort k)  // 0x86897B
    {
        short v5;
        int v1 = k >> 1;
        int amt = (short)eproj_y_vel[v1] << 8;
        ushort R30 = (byte)(eproj_radius[v1] >> 8);
        ushort R28 = (byte)eproj_radius[v1];
        ushort r26 = (ushort)(eproj_x_pos[v1] - R28 & 0xFFF0);
        r26 = (ushort)((ushort)(R28 + eproj_x_pos[v1] - 1 - r26) >> 4);
        ushort R32 = r26;
        ushort v3 = (ushort)((uint)amt + ((uint)eproj_y_pos[v1] << 16 | eproj_y_subpos[v1]) >> 16);
        ushort r22 = (ushort)(amt + eproj_y_subpos[v1]);
        ushort r24 = v3;
        ushort v4;
        if (amt < 0)
            v4 = (ushort)(v3 - R30);
        else
            v4 = (ushort)(R30 + v3 - 1);
        EprojCollInfo eci = new EprojCollInfo { eci_r20 = (ushort)(amt >> 16), eci_r24 = r24, eci_r26 = r26, eci_r28 = R28, eci_r30 = R30, eci_r32 = R32, eci_r34 = v4 };
        ushort prod = Mult8x8((byte)(v4 >> 4), (byte)room_width_in_blocks);
        v5 = (short)((ushort)(eproj_x_pos[v1] - R28) >> 4);
        for (int i = 2 * (prod + v5); (EprojBlockCollisition_CheckVertical(&eci, (ushort)i) & 1) == 0; i += 2)
            if ((--eci.eci_r26 & 0x8000) != 0)
            {
                int v7 = k >> 1;
                eproj_y_subpos[v7] = r22;
                eproj_y_pos[v7] = r24;
                return 0;
            }
        int v9 = k >> 1;
        eproj_y_subpos[v9] = 0;
        if (amt < 0)
        {
            ushort v11 = (ushort)(eci.eci_r30 + (eci.eci_r34 | 0xF) + 1);
            if (v11 <= eproj_y_pos[v9])
                eproj_y_pos[v9] = v11;
        }
        else
        {
            ushort v10 = (ushort)((eci.eci_r34 & 0xFFF0) - eci.eci_r30);
            if (v10 >= eproj_y_pos[v9])
                eproj_y_pos[v9] = v10;
        }
        return 1;
    }

    public static void Eproj_Init_0x8aaf(ushort j)  // 0x868A39
    {
        NextRandom();
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        ushort v2 = (ushort)(v1->y_pos + 12);
        int v3 = j >> 1;
        eproj_y_pos[v3] = v2;
        eproj_timers[v3] = (ushort)(v2 + 72);
        eproj_y_vel[v3] = v1->ai_var_D;
        eproj_x_pos[v3] = (ushort)(v1->x_pos + (random_number & 0x1F) - 16);
        eproj_instr_list_ptr[v3] = off_868A75[(ushort)((byte)(eproj_y_vel[v3] >> 8) & 6) >> 1];
    }

    public static void Eproj_PreInit_0x8aaf(ushort k)  // 0x868A7D
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
        if (eproj_y_pos[v1] >= eproj_timers[v1])
            eproj_id[v1] = 0;
    }

    public static void Eproj_Init_0x8bc2_SkreeDownRight(ushort j)  // 0x868ACD
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_y_vel[v2] = 0xfcff;
        eproj_x_pos[v2] = (ushort)(v1->x_pos + 6);
        eproj_x_vel[v2] = 320;
    }

    public static void Eproj_Init_0x8bd0_SkreeUpRight(ushort j)  // 0x868AF1
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_y_vel[v2] = 0xfbff;
        eproj_x_pos[v2] = (ushort)(v1->x_pos + 6);
        eproj_x_vel[v2] = 96;
    }

    public static void Eproj_Init_0x8bde_SkreeDownLeft(ushort j)  // 0x868B15
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_y_vel[v2] = 0xfcff;
        eproj_x_pos[v2] = (ushort)(v1->x_pos - 6);
        eproj_x_vel[v2] = 0xfec0;
    }

    public static void Eproj_Init_0x8bec_SkreeUpLeft(ushort j)  // 0x868B39
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_y_vel[v2] = 0xfbff;
        eproj_x_pos[v2] = (ushort)(v1->x_pos - 6);
        eproj_x_vel[v2] = 0xffa0;
    }

    public static void Eproj_PreInstr_SkreeParticle(ushort k)  // 0x868B5D
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
        eproj_y_vel[v1] += 80;
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[v1] = 0;
    }

    public static byte* EprojInstr_SpawnEnemyDropsWithDraygonsEyeDrops(ushort k, byte* epjp)  // 0x868C68
    {
        int v1 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEnemyDrops(addr_kEnemyDef_DE7F, k, 0);
        return epjp;
    }

    public static byte* EprojInstr_SetPreInstrA(ushort k, byte* epjp)  // 0x868CF6
    {
        eproj_pre_instr[k >> 1] = Low(Fn.EprojPreInstr_DraygonsTurret_8DFF);
        return epjp;
    }

    public static byte* EprojInstr_SetPreInstrB(ushort k, byte* epjp)  // 0x868CFD
    {
        eproj_pre_instr[k >> 1] = Low(Fn.EprojPreInstr_8DCA);
        return epjp;
    }

    public static void EprojInit_DraygonsGunk(ushort j)  // 0x868D04
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = eproj_spawn_pt->x;
        eproj_y_pos[v1] = eproj_spawn_pt->y;
        g_word_7E97DC[v1] = eproj_unk1995;
        Point32 pt = ConvertAngleToXy(eproj_unk1995, eproj_init_param_1);
        eproj_x_vel[v1] = (ushort)(pt.x >> 16);
        eproj_E[v1] = (ushort)pt.x;
        eproj_y_vel[v1] = (ushort)(pt.y >> 16);
        eproj_F[v1] = (ushort)pt.y;
        eproj_gfx_idx[v1] = 1024;
    }

    public static void EprojInit_DraygonsWallTurretProjs(ushort j)  // 0x868D40
    {
        Eproj_AngleToSamus(j, eproj_spawn_pt->x, eproj_spawn_pt->y);
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 2560;
        eproj_pre_instr[v1] = Low(Fn.nullsub_84);
    }

    public static void EprojPowerBombCollision(ushort k)  // 0x868D5C
    {
        ushort r18 = (byte)(power_bomb_explosion_radius >> 8);
        if ((byte)(power_bomb_explosion_radius >> 8) != 0)
        {
            ushort r20 = (ushort)((ushort)(r18 + ((byte)(power_bomb_explosion_radius >> 8) & 1) + (power_bomb_explosion_radius >> 9)) >> 1);
            int v1 = k >> 1;
            if (abs16((ushort)(power_bomb_explosion_x_pos - eproj_x_pos[v1])) < r18 && abs16((ushort)(power_bomb_explosion_y_pos - eproj_y_pos[v1])) < r20)
            {
                eproj_id[v1] = 0;
                samus_x_speed_divisor = 0;
            }
        }
    }

    public static byte* EprojInstr_868D99(ushort k, byte* epjp)  // 0x868D99
    {
        EprojPowerBombCollision(k);
        ushort v2 = (ushort)(samus_x_speed_divisor + 1);
        if (Sign16(samus_x_speed_divisor - 5))
        {
            ++samus_x_speed_divisor;
            int v3 = k >> 1;
            eproj_F[v3] = v2;
            eproj_E[v3] = 256;
            eproj_pre_instr[v3] = Low(Fn.EprojPreInstr_8DCA);
            eproj_properties[v3] = (ushort)(eproj_properties[v3] & 0x5FFF | 0x2000);
            samus_invincibility_timer = 0;
            samus_knockback_timer = 0;
        }
        return epjp;
    }

    public static void EprojPreInstr_8DCA(ushort k)  // 0x868DCA
    {
        int v1;
        EprojPowerBombCollision(k);
        if (samus_contact_damage_index != 0 || After(v1 = k >> 1, After(eproj_x_pos[v1] = samus_x_pos, After(eproj_y_pos[v1] = (ushort)(samus_y_pos + 4 * eproj_F[v1] - 12), After(--eproj_E[v1], eproj_E[v1] == 0)))))
        {
            eproj_id[k >> 1] = 0;
            if ((--samus_x_speed_divisor & 0x8000) != 0)
                samus_x_speed_divisor = 0;
        }
    }

    public static void EprojPreInstr_DraygonsTurret_8DFF(ushort k)  // 0x868DFF
    {
        short v1;
        EprojPowerBombCollision(k);
        Eproj_FuncE73E_MoveXY(k);
        v1 = (short)Eproj_FuncE722(k);
        if (v1 != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_DraygonsGunk_8E0F(ushort k)  // 0x868E0F
    {
        ushort v3;
        EprojPowerBombCollision(k);
        Eproj_FuncE73E_MoveXY(k);
        int v1 = k >> 1;
        ushort v2 = abs16((ushort)(samus_x_pos - eproj_x_pos[v1]));
        if (Sign16(v2 - 16) && After(v3 = abs16((ushort)(samus_y_pos - eproj_y_pos[v1])), Sign16(v3 - 20)))
        {
            eproj_instr_list_ptr[v1] = 0x8C38;
            eproj_instr_timers[v1] = 1;
        }
        else if (Eproj_FuncE722(k) != 0)
            eproj_id[v1] = 0;
    }

    public static void EprojInit_CrocomireProjectile(ushort j)  // 0x869023
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = 0xfe00;
        eproj_y_vel[v2] = 1;
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = (ushort)(v3->x_pos - 32);
        eproj_y_pos[v2] = (ushort)(v3->y_pos - 16);
        eproj_timers[v2] = 0;
        eproj_x_subpos[v2] = 0;
        eproj_y_subpos[v2] = 0;
        eproj_gfx_idx[v2] = 2560;
    }

    public static void EprojPreInstr_CrocomireProjectile(ushort k)  // 0x86906B
    {
        EprojBlockCollisition_Horiz(k);
        eproj_gfx_idx[0] = 2560;
        eproj_timers[k >> 1] += eproj_x_vel[k >> 1];
        ushort x = 0xffc0;
        ushort y = g_word_869059[enemy_data[0].ai_preinstr >> 1];
        int v1 = CalculateAngleFromXY(x, y);
        int v2 = k >> 1;
        eproj_x_vel[v2] = (ushort)(4 * kSinCosTable8bit_Sext[v1 + 64]);
        eproj_y_vel[v2] = (ushort)(4 * kSinCosTable8bit_Sext[v1]);
        eproj_pre_instr[v2] = Low(Fn.sub_8690B3);
    }

    public static void sub_8690B3(ushort k)  // 0x8690B3
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0 || (EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojInit_CrocomireSpikeWallPieces(ushort j)  // 0x8690CF
    {
        int v1 = j >> 1;
        eproj_y_pos[v1] = word_869105[(ushort)(j - 20) >> 1];
        eproj_x_pos[v1] = 528;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_E[v1] = 0;
        eproj_F[v1] = 0;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        eproj_y_vel[v1] = 0xfffb;
        eproj_F[v1] = 0x8800;
    }

    public static void EprojPreInstr_CrocomireSpikeWallPieces(ushort k)
    {
        sbyte v3;
        sbyte v6;
        sbyte v7;
        sbyte v8;
        int v1 = k >> 1;
        ushort v2 = eproj_E[v1];
        if (v2 != CrocomireSpikeWallPieces_Tab1[v1])
        {
            v2 += CrocomireSpikeWallPieces_Tab2[v1];
            if (v2 >= CrocomireSpikeWallPieces_Tab1[v1])
                v2 = CrocomireSpikeWallPieces_Tab1[v1];
        }
        eproj_E[v1] = v2;
        v3 = (sbyte)*((byte*)eproj_E + k + 1);
        bool v4 = __CFADD__uint8(*((byte*)eproj_x_vel + k), (byte)v3);
        *((byte*)eproj_x_vel + k) += (byte)v3;
        byte v5 = (byte)((v4 ? 1 : 0) + *((byte*)eproj_x_vel + k + 1));
        if ((sbyte)(v5 - CrocomireSpikeWallPieces_Tab3[k]) >= 0)
            v5 = (byte)CrocomireSpikeWallPieces_Tab3[k];
        *((byte*)eproj_x_vel + k + 1) = v5;
        v6 = (sbyte)*((byte*)eproj_x_vel + k);
        v4 = __CFADD__uint8(*((byte*)eproj_x_subpos + k + 1), (byte)v6);
        *((byte*)eproj_x_subpos + k + 1) += (byte)v6;
        v7 = (sbyte)*((byte*)eproj_x_vel + k + 1);
        bool v9 = v4;
        v4 = __CFADD__uint8((byte)(v4 ? 1 : 0), (byte)v7);
        v8 = (sbyte)((v9 ? 1 : 0) + v7);
        v4 |= (__CFADD__uint8(*((byte*)eproj_x_pos + k), (byte)v8) ? 1 : 0) != 0;
        *((byte*)eproj_x_pos + k) += (byte)v8;
        *((byte*)eproj_x_pos + k + 1) += (byte)(v4 ? 1 : 0);
        AddToHiLo(&eproj_y_vel[v1], &eproj_F[v1], 0x3000);
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)eproj_y_vel[v1] << 16 | eproj_F[v1]);
        if (eproj_y_pos[v1] >= 0xA8)
        {
            eproj_id[v1] = 0;
            if ((k & 2) == 0)
                QueueSfx2_Max6(0x29);
            int v12 = k >> 1;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v12], y = eproj_y_pos[v12] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
            QueueSfx2_Max6(0x25);
        }
    }

    public static byte* EprojInstr_9270(ushort k, byte* epjp)  // 0x869270
    {
        int v1 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEnemyDrops(addr_kEnemyDef_DDBF, k, 0);
        return epjp;
    }

    public static void EprojInit_CrocomireBridgeCrumbling(ushort j)  // 0x869286
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = eproj_init_param_1;
        eproj_y_pos[v1] = 187;
        eproj_y_subpos[v1] = 0;
        eproj_x_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = (ushort)((random_number & 0x3F) + 64);
        eproj_gfx_idx[v1] = 1024;
    }

    public static void EprojPreInstr_CrocomireBridgeCrumbling(ushort k)  // 0x8692BA
    {
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
        else
            eproj_y_vel[k >> 1] = (ushort)(eproj_y_vel[k >> 1] + 24 & 0x3FFF);
    }

    public static ushort MoveEprojWithVelocity(ushort k)  // 0x8692D6
    {
        int v1 = k >> 1;
        ushort v2 = eproj_x_vel[v1];
        int carry = *((byte*)eproj_x_subpos + k + 1) + (v2 & 0xff);
        *((byte*)eproj_x_subpos + k + 1) = (byte)carry;
        eproj_x_pos[v1] += (ushort)((sbyte)(v2 >> 8) + (carry >> 8));
        return MoveEprojWithVelocityY(k);
    }

    public static ushort MoveEprojWithVelocityY(ushort k)  // 0x8692F3
    {
        int v1 = k >> 1;
        ushort v2 = eproj_y_vel[v1];
        int carry = *((byte*)eproj_y_subpos + k + 1) + (v2 & 0xff);
        *((byte*)eproj_y_subpos + k + 1) = (byte)carry;
        ushort result = (ushort)(eproj_y_pos[v1] + (sbyte)(v2 >> 8) + (carry >> 8));
        eproj_y_pos[v1] = result;
        return result;
    }

    public static ushort MoveEprojWithVelocityX(ushort k)  // 0x869311
    {
        int v1 = k >> 1;
        ushort v2 = eproj_x_vel[v1];
        int carry = *((byte*)eproj_x_subpos + k + 1) + (v2 & 0xff);
        *((byte*)eproj_x_subpos + k + 1) = (byte)carry;
        ushort result = (ushort)(eproj_x_pos[v1] + (sbyte)(v2 >> 8) + (carry >> 8));
        eproj_x_pos[v1] = result;
        return result;
    }

    public static void SetAreaDependentEprojPropertiesEx(ushort k, ushort j)  // 0x86932F
    {
        ushort v2;
        ushort* p = (ushort*)RomPtr(0x86, k);
        if (area_index == 2)
            v2 = p[1];
        else if (area_index == 5)
            v2 = p[2];
        else
            v2 = p[0];
        eproj_properties[j >> 1] = v2;
    }

    public static void EprojInit_9634(ushort j)  // 0x86934D
    {
        int v1 = j >> 1;
        eproj_E[v1] = 0;
        eproj_F[v1] = 0;
        eproj_x_pos[v1] = (ushort)(enemy_data[0].x_pos - 29);
        eproj_y_pos[v1] = (ushort)(enemy_data[0].y_pos - 35);
        eproj_gfx_idx[v1] = 2560;
        int v2 = enemy_data[0].parameter_1;
        eproj_x_vel[v1] = (ushort)kEprojInit_9634_Xvel[v2];
        eproj_y_vel[v1] = (ushort)kEprojInit_9634_Yvel[v2];
    }

    public static void EprojPreInstr_9634(ushort k)  // 0x869392
    {
        int v1 = k >> 1;
        if (eproj_E[v1] >= 8)
        {
            MoveEprojWithVelocity(k);
            if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            {
                eproj_instr_list_ptr[v1] = addr_off_869574;
                ++eproj_E[v1];
                eproj_instr_timers[v1] = 1;
                eproj_x_vel[v1] = 0;
                eproj_y_vel[v1] = 0;
                eproj_gfx_idx[v1] = 2560;
                QueueSfx2_Max6(0x2B);
            }
        }
        else
            ++eproj_E[v1];
    }

    public static void EprojInit_9642_RidleysFireball(ushort j)  // 0x8693CA
    {
        int v1 = j >> 1;
        eproj_F[v1] = eproj_unk1995;
        short v2 = (short)(eproj_init_param_1 != 0 ? 25 : -25);
        eproj_x_pos[v1] = (ushort)(enemy_data[0].x_pos + v2);
        eproj_y_pos[v1] = (ushort)(enemy_data[0].y_pos - 43);
        eproj_gfx_idx[v1] = 2560;
        Ram7800_Default* v4 = gRam7800_Default(0);
        eproj_x_vel[v1] = v4->var_19;
        eproj_y_vel[v1] = v4->var_1A;
        SetAreaDependentEprojPropertiesEx(addr_kRidleysFireball_Tab0, j);
    }

    public static void SetAreaDependentEprojProperties(ushort j)  // 0x869402
    {
        SetAreaDependentEprojPropertiesEx(addr_kRidleysFireball_Tab0, j);
    }

    public static void EprojPreInstr_9642_RidleysFireball(ushort k)  // 0x86940E
    {
        ushort v1;
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            v1 = 0x965e;
        else
        {
            if ((EprojBlockCollisition_Vertical(k) & 1) == 0)
                return;
            v1 = 0x9650;
        }
        int v2 = k >> 1;
        eproj_id[v2] = 0;
        if (eproj_F[v2] == 0)
        {
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v2], y = eproj_y_pos[v2] };
            SpawnEprojWithRoomGfx(v1, 3);
            QueueSfx2_Max6(0x2B);
        }
    }

    public static byte* EprojInstr_DisableCollisionsWithSamus(ushort k, byte* epjp)  // 0x869475
    {
        eproj_properties[k >> 1] |= 0x2000;
        return epjp;
    }

    public static void EprojInit_9660_FireballExplosion(ushort j)  // 0x86947F
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 2560;
        eproj_x_pos[v1] = eproj_spawn_pt->x;
        eproj_y_pos[v1] = eproj_spawn_pt->y;
        eproj_E[v1] = eproj_init_param_1;
        eproj_F[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
    }

    public static void EprojInit_Common(ushort j, ushort k, ushort a)  // 0x8694EE
    {
        int v3 = j >> 1;
        eproj_F[v3] = a;
        int v4 = k >> 1;
        eproj_x_pos[v3] = eproj_x_pos[v4];
        eproj_y_pos[v3] = eproj_y_pos[v4];
        eproj_E[v3] = eproj_E[v4];
        eproj_gfx_idx[v3] = 2560;
        SetAreaDependentEprojProperties(j);
    }

    public static void EprojInit_9688(ushort j)  // 0x8694A0
    {
        ushort v1 = eproj_init_param_1;
        int v2 = j >> 1;
        eproj_x_vel[v2] = 0;
        eproj_y_vel[v2] = 0xf200;
        EprojInit_Common(j, v1, 0x9688);
    }

    public static void EprojInit_9696(ushort j)  // 0x8694B4
    {
        ushort v1 = eproj_init_param_1;
        int v2 = j >> 1;
        eproj_x_vel[v2] = 0;
        eproj_y_vel[v2] = 3584;
        EprojInit_Common(j, v1, 0x9696);
    }

    public static void EprojInit_966C(ushort j)  // 0x8694C8
    {
        ushort v1 = eproj_init_param_1;
        int v2 = j >> 1;
        eproj_x_vel[v2] = 3584;
        eproj_y_vel[v2] = 0;
        EprojInit_Common(j, v1, 0x966C);
    }

    public static void EprojInit_967A(ushort j)  // 0x8694DC
    {
        ushort v1 = eproj_init_param_1;
        int v2 = j >> 1;
        eproj_x_vel[v2] = 0xf200;
        eproj_y_vel[v2] = 0;
        EprojInit_Common(j, v1, 0x967A);
    }

    public static void EprojPreInstr_966C(ushort k)  // 0x86950D
    {
        MoveEprojWithVelocityX(k);
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            int v1 = k >> 1;
            eproj_instr_list_ptr[v1] = addr_off_869574;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static void EprojPreInstr_9688(ushort k)  // 0x869522
    {
        MoveEprojWithVelocityY(k);
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
        {
            int v1 = k >> 1;
            eproj_instr_list_ptr[v1] = addr_off_869574;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static void EprojPreInstr_96A4(ushort k)  // 0x869537
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_96C0(ushort k)  // 0x869540
    {
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_96CE(ushort k)  // 0x869549
    {
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static byte* EprojInstr_95BA(ushort k, byte* epjp)  // 0x8695BA
    {
        eproj_unk1995 = 0;
        SpawnEprojWithRoomGfx(addr_stru_86966C, k);
        eproj_unk1995 = 0;
        SpawnEprojWithRoomGfx(addr_stru_86967A, k);
        return epjp;
    }

    public static byte* EprojInstr_95ED(ushort k, byte* epjp)  // 0x8695ED
    {
        eproj_unk1995 = 0;
        SpawnEprojWithRoomGfx(addr_stru_869688, k);
        eproj_unk1995 = 0;
        SpawnEprojWithRoomGfx(addr_stru_869696, k);
        return epjp;
    }

    public static byte* EprojInstr_9620(ushort k, byte* epjp)  // 0x869620
    {
        if ((sbyte)--*((byte*)eproj_E + k) >= 0)
            SpawnEprojWithRoomGfx(eproj_F[k >> 1], k);
        return epjp;
    }

    public static void EprojInit_9734_CeresFallingDebris(ushort j)  // 0x8696DC
    {
        int v1 = j >> 1;
        eproj_E[v1] = 0;
        eproj_F[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_gfx_idx[v1] = 3584;
        eproj_x_pos[v1] = eproj_init_param_1;
        eproj_y_pos[v1] = 42;
        eproj_y_vel[v1] = 16;
    }

    public static void EprojPreInstr_9734_CeresFallingDebris(ushort k)  // 0x869701
    {
        int v1 = k >> 1;
        eproj_y_vel[v1] += 16;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            eproj_id[v1] = 0;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
            QueueSfx2_Max6(0x6D);
        }
    }

    public static byte* EprojInstr_980E(ushort k, byte* epjp)  // 0x86980E
    {
        int v2 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v2], y = eproj_y_pos[v2] };
        SpawnEnemyDrops(addr_kEnemyDef_E4FF, k, 0);
        return epjp;
    }

    public static void EprojInit_PhantoonDestroyableFireballs(ushort j)  // 0x869824
    {
        sbyte v1;
        v1 = (sbyte)((ushort)(eproj_init_param_1 & 0xFF00) >> 8);
        switch (v1)
        {
            case 0:
            {
                int v2 = j >> 1;
                eproj_x_subpos[v2] = 0;
                eproj_y_subpos[v2] = 0;
                eproj_x_vel[v2] = 0;
                eproj_y_vel[v2] = 0;
                eproj_x_pos[v2] = enemy_data[0].x_pos;
                eproj_y_pos[v2] = (ushort)(enemy_data[0].y_pos + 32);
                eproj_instr_list_ptr[v2] = addr_off_8697B4;
                eproj_properties[v2] = (ushort)(eproj_properties[v2] & 0xFFF | 0x2000);
                break;
            }
            case 2:
            {
                int v3 = j >> 1;
                eproj_x_subpos[v3] = 0;
                eproj_y_subpos[v3] = 0;
                eproj_y_vel[v3] = 0;
                ushort v4 = (byte)eproj_init_param_1;
                if ((short)((byte)eproj_init_param_1 - 8) >= 0)
                    eproj_x_vel[v3] = 0xfffe;
                else
                    eproj_x_vel[v3] = 2;
                eproj_E[v3] = byte_8698B4[v4];
                eproj_x_pos[v3] = enemy_data[0].x_pos;
                eproj_y_pos[v3] = (ushort)(enemy_data[0].y_pos + 32);
                eproj_pre_instr[v3] = Low(Fn.EprojPreInstr_PhantoonDestroyableFireballs);
                break;
            }
            case 4:
            {
                int v5 = j >> 1;
                eproj_x_subpos[v5] = 0;
                eproj_y_subpos[v5] = 0;
                eproj_y_vel[v5] = 0;
                eproj_x_vel[v5] = (ushort)((eproj_init_param_1 & 0xF0) >> 1);
                eproj_x_pos[v5] = byte_8698F7[eproj_init_param_1 & 0xF];
                eproj_y_pos[v5] = 40;
                eproj_pre_instr[v5] = Low(Fn.EprojPreInstr_PhantoonDestroyableFireballs_2);
                break;
            }
            case 6:
            {
                int v7 = j >> 1;
                eproj_x_subpos[v7] = 0;
                eproj_y_subpos[v7] = 0;
                eproj_y_vel[v7] = 0;
                eproj_x_vel[v7] = 128;
                eproj_E[v7] = byte_869979[(byte)eproj_init_param_1];
                eproj_x_pos[v7] = enemy_data[0].x_pos;
                eproj_y_pos[v7] = (ushort)(enemy_data[0].y_pos + 16);
                eproj_pre_instr[v7] = Low(Fn.EprojPreInstr_PhantoonDestroyableFireballs_3);
                break;
            }
            default: Unreachable(); break;
        }
    }

    public static void EprojInit_PhantoonStartingFireballs(ushort j)  // 0x86993A
    {
        int v1 = j >> 1;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        ushort v2 = byte_869979[eproj_init_param_1];
        eproj_E[v1] = v2;
        Point16U pt = Eproj_PhantomFireballs_Func1(v2, 0x30);
        eproj_x_pos[v1] = (ushort)(pt.x + enemy_data[0].x_pos);
        eproj_y_pos[v1] = (ushort)(pt.y + enemy_data[0].y_pos + 16);
    }

    public static void EprojPreInstr_PhantoonStartingFireballs(ushort k)  // 0x869981
    {
        int v1 = k >> 1;
        eproj_y_vel[v1] += 16;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            eproj_properties[v1] = (ushort)(eproj_properties[v1] & 0xFFF | 0x8000);
            eproj_pre_instr[v1] = Low(Fn.EprojPreInstr_PhantoonStartingFireballs2);
            eproj_instr_list_ptr[v1] = addr_word_86976C;
            eproj_instr_timers[v1] = 1;
            eproj_E[v1] = 8;
            eproj_y_pos[v1] += 8;
        }
    }

    public static void EprojPreInstr_PhantoonStartingFireballs2(ushort k)  // 0x8699BF
    {
        int v1 = k >> 1;
        bool v2 = eproj_E[v1] == 1;
        bool v3 = (--eproj_E[v1] & 0x8000) != 0;
        if (v2 || v3)
        {
            eproj_pre_instr[v1] = Low(Fn.EprojPreInstr_PhantoonStartingFireballs3);
            eproj_instr_list_ptr[v1] = addr_word_869772;
            eproj_instr_timers[v1] = 1;
            eproj_y_pos[v1] -= 8;
            eproj_y_vel[v1] = 0xfd00;
            eproj_E[v1] = 0;
            if ((nmi_frame_counter_word & 1) != 0)
                eproj_x_vel[v1] = 0xff80;
            else
                eproj_x_vel[v1] = 128;
        }
    }

    public static void EprojPreInstr_PhantoonStartingFireballs3(ushort k)  // 0x869A01
    {
        int v1 = 0;
        ushort v2 = 0;
        v1 = k >> 1;
        eproj_y_vel[v1] += 16;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            v2 = (ushort)(eproj_E[v1] + 1);
            eproj_E[v1] = v2;
            if (Sign16(v2 - 3))
            {
                eproj_y_vel[v1] = word_869A3E[v2];
                return;
            }
            goto LABEL_6;
        }
        if ((EprojBlockCollisition_Horiz(k) & 1) == 0)
            goto end_1;
        LABEL_6:
        eproj_instr_list_ptr[v1] = addr_word_869782;
        eproj_instr_timers[v1] = 1;
        eproj_pre_instr[v1] = Low(Fn.nullsub_86);
        end_1:
        ;
    }

    public static void EprojPreInstr_PhantoonDestroyableFireballs(ushort k)  // 0x869A45
    {
        short v4;
        ushort v5;
        int v1 = k >> 1;
        eproj_y_vel[v1] += 4;
        ushort v2 = (byte)((byte)eproj_x_vel[v1] + eproj_E[v1]);
        eproj_E[v1] = v2;
        Point16U pt = Eproj_PhantomFireballs_Func1(v2, eproj_y_vel[v1]);
        bool v3 = (short)(pt.x + enemy_data[0].x_pos) < 0;
        v4 = (short)(pt.x + enemy_data[0].x_pos);
        eproj_x_pos[v1] = (ushort)(pt.x + enemy_data[0].x_pos);
        if (v3 || !Sign16(v4 - 256) || After(v3 = (short)(pt.y + enemy_data[0].y_pos + 16) < 0, After(v5 = (ushort)(pt.y + enemy_data[0].y_pos + 16), After(eproj_y_pos[v1] = v5, v3))) || !Sign16(v5 - 256))
        {
            eproj_instr_list_ptr[v1] = addr_off_8697F8;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static void EprojPreInstr_PhantoonDestroyableFireballs_2(ushort k)  // 0x869A94
    {
        int v1 = 0;
        bool v2 = false;
        bool v3 = false;
        v1 = k >> 1;
        if (eproj_x_vel[v1] == 0)
            goto LABEL_5;
        v2 = eproj_x_vel[v1] == 1;
        v3 = (--eproj_x_vel[v1] & 0x8000) != 0;
        if (!(v2 || v3))
            goto end_1;
        QueueSfx3_Max6(Code(0x869AA0, 0x1D));
        LABEL_5:
        eproj_y_vel[v1] += 16;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            eproj_instr_list_ptr[v1] = addr_word_8697AC;
            eproj_instr_timers[v1] = 1;
            eproj_y_pos[v1] += 8;
            eproj_pre_instr[v1] = Low(Fn.nullsub_86);
            QueueSfx3_Max6(0x1D);
        }
        end_1:
        ;
    }

    public static void EprojPreInstr_PhantoonDestroyableFireballs_3(ushort k)  // 0x869ADA
    {
        short v4;
        ushort v5;
        int v1 = k >> 1;
        eproj_y_vel[v1] += 2;
        ushort v2 = (byte)(eproj_E[v1] + 2);
        eproj_E[v1] = v2;
        Point16U pt = Eproj_PhantomFireballs_Func1(v2, eproj_y_vel[v1]);
        bool v3 = (short)(pt.x + enemy_data[0].x_pos) < 0;
        v4 = (short)(pt.x + enemy_data[0].x_pos);
        eproj_x_pos[v1] = (ushort)(pt.x + enemy_data[0].x_pos);
        if (v3 || !Sign16(v4 - 256) || After(v3 = (short)(pt.y + enemy_data[0].y_pos + 16) < 0, After(v5 = (ushort)(pt.y + enemy_data[0].y_pos + 16), After(eproj_y_pos[v1] = v5, v3))) || !Sign16(v5 - 256))
        {
            eproj_instr_list_ptr[v1] = addr_off_8697F8;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static void EprojPreInstr_PhantoonStartingFireballsB(ushort k)  // 0x869B29
    {
        if (enemy_data[0].ai_var_B != 0)
        {
            int v1 = k >> 1;
            eproj_pre_instr[v1] = Low(Fn.EprojPreInstr_PhantoonStartingFireballsB_2);
            eproj_x_vel[v1] = 180;
            eproj_y_vel[v1] = 48;
        }
    }

    public static void EprojPreInstr_PhantoonStartingFireballsB_2(ushort k)  // 0x869B41
    {
        int v1 = 0;
        ushort v2 = 0;
        byte v4 = 0;
        Point16U pt = default;
        ushort v3 = 0;
        v1 = k >> 1;
        v2 = eproj_x_vel[v1];
        if (v2 == 0)
            goto end_1;
        eproj_x_vel[v1] = (ushort)(v2 - 1);
        LABEL_5:
        ;
        v4 = (byte)(eproj_E[v1] + 1);
        eproj_E[v1] = v4;
        pt = Eproj_PhantomFireballs_Func1(v4, eproj_y_vel[v1]);
        eproj_x_pos[v1] = (ushort)(pt.x + enemy_data[0].x_pos);
        eproj_y_pos[v1] = (ushort)(pt.y + enemy_data[0].y_pos + 16);
        return;
        end_1:
        ;
        if ((nmi_frame_counter_word & 1) == 0)
            goto LABEL_5;
        v3 = (ushort)(eproj_y_vel[v1] - 1);
        eproj_y_vel[v1] = v3;
        if (v3 != 0)
            goto LABEL_5;
        eproj_x_pos[v1] = enemy_data[0].x_pos;
        eproj_y_pos[v1] = (ushort)(enemy_data[0].y_pos + 16);
        eproj_instr_timers[v1] = 1;
        eproj_instr_list_ptr[v1] = addr_off_8697F8;
    }

    public static Point16U Eproj_PhantomFireballs_Func1(ushort j, ushort a)  // 0x869BA2
    {
        short v3;
        ushort v2;
        ushort v4;
        ushort r24 = a;
        ushort r26 = j;
        if (Sign16(j - 128))
            v2 = Eproj_PhantomFireballs_Func2((ushort)(2 * j), r24);
        else
            v2 = (ushort)-Eproj_PhantomFireballs_Func2((ushort)(2 * (byte)(j + 0x80)), r24);
        ushort r20 = v2;
        v3 = (byte)(r26 - 64);
        if (Sign16(v3 - 128))
            v4 = Eproj_PhantomFireballs_Func2((ushort)(2 * v3), r24);
        else
            v4 = (ushort)-Eproj_PhantomFireballs_Func2((ushort)(2 * (byte)(v3 + 0x80)), r24);
        ushort r22 = v4;
        return new Point16U { x = r20, y = r22 };
    }

    public static ushort Eproj_PhantomFireballs_Func2(ushort k, ushort r24)  // 0x869BF3
    {
        ushort r18 = (ushort)(Mult8x8(*(kSinCosTable8bit_Sext.Bytes(128 + k)), (byte)r24) >> 8);
        return (ushort)(r18 + Mult8x8(*(kSinCosTable8bit_Sext.Bytes(128 + k + 1)), (byte)r24));
    }

    public static void EprojInit_RocksKraidSpits(ushort j)  // 0x869CA3
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = (ushort)(v1->x_pos + 16);
        eproj_y_pos[v2] = (ushort)(v1->y_pos - 96);
        eproj_y_subpos[v2] = 0;
        eproj_x_subpos[v2] = 0;
        eproj_x_vel[v2] = eproj_init_param_1;
        eproj_y_vel[v2] = 0xfc00;
        eproj_gfx_idx[v2] = 1536;
    }

    public static void EprojInit_RocksFallingKraidCeiling(ushort j)  // 0x869CD8
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = eproj_init_param_1;
        eproj_y_pos[v1] = 312;
        eproj_y_subpos[v1] = 0;
        eproj_x_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = (ushort)((random_number & 0x3F) + 64);
        eproj_gfx_idx[v1] = 1536;
    }

    public static void EprojInit_RocksWhenKraidRises(ushort j)  // 0x869D0C
    {
        short v1;
        v1 = (short)(random_number & 0x3F);
        if ((random_number & 1) == 0)
            v1 = (short)~v1;
        int v2 = j >> 1;
        eproj_x_pos[v2] = (ushort)(gEnemyData(cur_enemy_index)->x_pos + v1);
        eproj_y_pos[v2] = 432;
        eproj_y_subpos[v2] = 0;
        eproj_x_subpos[v2] = 0;
        eproj_x_vel[v2] = eproj_init_param_1;
        eproj_y_vel[v2] = 0xfb00;
        eproj_gfx_idx[v2] = 1536;
        QueueSfx3_Max6(0x1E);
    }

    public static void EprojPreInstr_KraidRocks(ushort k)  // 0x869D56
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0 || (EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
        else
        {
            int v1 = k >> 1;
            ushort v2 = (ushort)(eproj_x_vel[v1] + 8);
            eproj_x_vel[v1] = v2;
            if (!Sign16(v2 - 256))
                v2 = 0xff00;
            eproj_x_vel[v1] = v2;
            eproj_y_vel[v1] += 64;
        }
    }

    public static void EprojPreInstr_RocksFallingKraidCeiling(ushort k)  // 0x869D89
    {
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
        else
            eproj_y_vel[k >> 1] = (ushort)(eproj_y_vel[k >> 1] + 24 & 0x3FFF);
    }

    public static void sub_869DA5(ushort k)  // 0x869DA5
    {
        eproj_gfx_idx[k >> 1] = 0;
    }

    public static void EprojInit_MiniKraidSpit(ushort j)  // 0x869DEC
    {
        ExtraEnemyRam7800* v2;
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v2 = gExtraEnemyRam7800(cur_enemy_index);
        int v3 = j >> 1;
        eproj_x_pos[v3] = (ushort)(v2->kraid.field_4 + v1->x_pos);
        eproj_y_pos[v3] = (ushort)(v1->y_pos - 16);
        eproj_y_subpos[v3] = 0;
        eproj_x_subpos[v3] = 0;
        eproj_x_vel[v3] = v2->kraid.kraid_next;
        eproj_y_vel[v3] = v2->kraid.field_2;
    }

    public static void EprojPreInit_MiniKraidSpit(ushort k)  // 0x869E1E
    {
        short v2;
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0 || (EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
        else
        {
            int v1 = k >> 1;
            v2 = (short)(eproj_y_vel[v1] + 64);
            if (v2 >= 0 && !Sign16(eproj_y_vel[v1] - 960))
                v2 = 1024;
            eproj_y_vel[v1] = (ushort)v2;
        }
    }

    public static void EprojInit_MiniKraidSpikes(ushort j, ushort a)  // 0x869E4E
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = a;
        ushort r18 = (ushort)kEprojInit_MiniKraidSpikes_Tab0[gExtraEnemyRam7800(cur_enemy_index)->kraid.kraid_healths_8ths[0] >> 1];
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_y_pos[v2] = (ushort)(r18 + v3->y_pos);
        eproj_y_subpos[v2] = 0;
        eproj_x_subpos[v2] = 0;
        eproj_y_vel[v2] = 0;
    }

    public static void EprojInit_MiniKraidSpikesLeft(ushort j)  // 0x869E46
    {
        EprojInit_MiniKraidSpikes(j, 0xfe00);
    }

    public static void EprojInit_MiniKraidSpikesRight(ushort j)  // 0x869E4B
    {
        EprojInit_MiniKraidSpikes(j, 0x200);
    }

    public static void EprojPreInstr_MiniKraidSpikes(ushort k)  // 0x869E83
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
    }

    private static readonly ConstTable<short> word_869EF9 = Table<short>([-256, 0, 0x100], at: 0x869EF9);
    public static void EprojInit_WalkingLavaSeahorseFireball(ushort j)  // 0x869EB2
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = (ushort)(v1->y_pos - 12);
        eproj_x_vel[v2] = 0xfc00;
        eproj_x_pos[v2] = (ushort)(v1->x_pos - 16);
        if ((v1->ai_var_D & 0x8000) == 0)
        {
            eproj_x_vel[v2] = 1024;
            eproj_x_pos[v2] = (ushort)(v1->x_pos + 16);
        }
        eproj_y_vel[v2] = (ushort)word_869EF9[eproj_init_param_1 >> 1];
        eproj_y_subpos[v2] = 0;
        eproj_x_subpos[v2] = 0;
    }

    public static void EprojPreInstr_WalkingLavaSeahorseFireball(ushort k)  // 0x869EFF
    {
        ushort v2;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0 || (EprojBlockCollisition_Horiz(k) & 1) != 0)
            eproj_id[k >> 1] = 0;
        else
        {
            int v1 = k >> 1;
            if ((eproj_x_vel[v1] & 0x8000) == 0)
            {
                v2 = (ushort)(eproj_x_vel[v1] - 64);
                eproj_x_vel[v1] = v2;
                if (Sign16(v2 - 512))
                    v2 = 512;
            }
            else
            {
                v2 = (ushort)(eproj_x_vel[v1] + 64);
                eproj_x_vel[v1] = v2;
                if (!Sign16(v2 + 512))
                    v2 = 0xfe00;
            }
            eproj_x_vel[v1] = v2;
        }
    }

    public static void EprojInit_PirateMotherBrainLaser(ushort j)  // 0x86A009
    {
        int v2 = j >> 1;
        eproj_instr_list_ptr[v2] = (ushort)(eproj_spawn_r22 != 0 ? addr_word_869F7D : addr_word_869F41);
        eproj_pre_instr[v2] = Low(Fn.nullsub_87);
        eproj_x_pos[v2] = eproj_spawn_pt->x;
        eproj_y_pos[v2] = eproj_spawn_pt->y;
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_properties[v2] = (ushort)(*((ushort*)RomPtr(0xA0, v3->enemy_ptr) + 3) | 0x1000);
        eproj_E[v2] = v3->parameter_1;
        QueueSfx2_Max6(0x67);
    }

    public static byte* EprojInstr_SetPreInstrAndRun(ushort k, byte* epjp)  // 0x86A050
    {
        eproj_pre_instr[k >> 1] = Word(epjp);
        return epjp;
    }

    public static void EprojPreInstr_PirateMotherBrainLaser_MoveLeft(ushort k)  // 0x86A05C
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] -= 2;
        if ((eproj_E[v1] & 0x8000) == 0)
            eproj_x_pos[v1] -= 2;
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[v1] = 0;
    }

    public static void EprojPreInstr_PirateMotherBrainLaser_MoveRight(ushort k)  // 0x86A07A
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] += 2;
        if ((eproj_E[v1] & 0x8000) == 0)
            eproj_x_pos[v1] += 2;
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[v1] = 0;
    }

    public static void EprojInit_PirateClaw(ushort j)  // 0x86A098
    {
        Rect16U r = *eproj_spawn_rect;
        int v1 = j >> 1;
        eproj_y_pos[v1] = (ushort)(r.y + r.h);
        eproj_x_pos[v1] = (ushort)(r.x + r.w);
        eproj_instr_list_ptr[v1] = (ushort)(eproj_init_param_1 != 0 ? addr_off_869FE1 : addr_off_869FB9);
        eproj_pre_instr[v1] = Low(Fn.nullsub_87);
        eproj_E[v1] = 2048;
        eproj_F[v1] = 1;
    }

    public static void EprojPreInstr_PirateClawThrownLeft(ushort k)  // 0x86A0D1
    {
        int v1 = k >> 1;
        if (eproj_F[v1] != 0)
        {
            eproj_x_pos[v1] -= (byte)(eproj_E[v1] >> 8);
            ushort v2 = (ushort)(eproj_E[v1] - 32);
            eproj_E[v1] = v2;
            if (v2 == 0)
                eproj_F[v1] = 0;
        }
        else
        {
            eproj_x_pos[v1] += (byte)(eproj_E[v1] >> 8);
            eproj_E[v1] += 32;
        }
        ++eproj_y_pos[v1];
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[v1] = 0;
    }

    public static void EprojPreInstr_PirateClawThrownRight(ushort k)  // 0x86A124
    {
        int v1 = k >> 1;
        if (eproj_F[v1] != 0)
        {
            eproj_x_pos[v1] += (byte)(eproj_E[v1] >> 8);
            ushort v2 = (ushort)(eproj_E[v1] - 32);
            eproj_E[v1] = v2;
            if (v2 == 0)
                eproj_F[v1] = 0;
        }
        else
        {
            eproj_x_pos[v1] -= (byte)(eproj_E[v1] >> 8);
            eproj_E[v1] += 32;
        }
        ++eproj_y_pos[v1];
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[v1] = 0;
    }

    public static void EprojInit_A379(ushort j)  // 0x86A2A1
    {
        int v1 = j >> 1;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        ushort v2 = eproj_init_param_1;
        int v3 = eproj_init_param_1 >> 1;
        eproj_x_pos[v1] = (ushort)(word_86A2D6[v3] + samus_x_pos);
        eproj_y_pos[v1] = (ushort)(samus_y_pos + 80);
        eproj_instr_list_ptr[v1] = off_86A2E2[v3];
        eproj_E[v1] = v2;
    }

    public static void EprojInit_CeresElevatorPad(ushort j)  // 0x86A2EE
    {
        int v1 = j >> 1;
        eproj_y_pos[v1] = (ushort)(samus_y_pos + 28);
        eproj_E[v1] = 60;
        sub_86A301(j);
    }

    public static void sub_86A301(ushort j)  // 0x86A301
    {
        int v1 = j >> 1;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_gfx_idx[v1] = 0;
        eproj_x_pos[v1] = samus_x_pos;
    }

    public static void EprojInit_CeresElevatorPlatform(ushort j)  // 0x86A31B
    {
        eproj_y_pos[j >> 1] = 97;
        sub_86A301(j);
    }

    public static void EprojPreInstr_CeresElevatorPad(ushort k)  // 0x86A328
    {
        bool v2;
        bool v3;
        int v1 = k >> 1;
        if (eproj_E[v1] == 0 || After(v2 = eproj_E[v1] == 1, After(v3 = (short)(eproj_E[v1] - 1) < 0, After(--eproj_E[v1], v2))) || v3)
        {
            eproj_y_pos[v1] = (ushort)(samus_y_pos + 28);
            if (!Sign16(++samus_y_pos - 73))
            {
                samus_y_pos = 72;
                eproj_instr_timers[v1] = 1;
                eproj_instr_list_ptr[v1] = addr_off_86A28B;
                CallSomeSamusCode(0xE);
            }
        }
    }

    public static void EprojPreInstr_CeresElevatorPlatform(ushort k)  // 0x86A364
    {
        if (samus_y_pos == 72)
        {
            int v1 = k >> 1;
            eproj_instr_timers[v1] = 1;
            eproj_instr_list_ptr[v1] = addr_off_86A28B;
        }
    }

    public static void EprojPreInstr_PrePhantomRoom(ushort j)  // 0x86A3A3
    {
        bg2_y_scroll = 0;
    }

    public static byte* EprojInstr_A3BE(ushort k, byte* epjp)  // 0x86A3BE
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] = eproj_E[v1];
        eproj_y_pos[v1] = eproj_F[v1];
        return epjp;
    }

    public static byte* EprojInstr_GotoWithProbability25(ushort k, byte* epjp)  // 0x86A456
    {
        if ((NextRandom() & 0xC000) == 0xC000)
            return (byte*)(nuint)(Word(epjp));
        else
            return epjp + 2;
    }

    public static void EprojInit_BombTorizoLowHealthDrool(ushort j)  // 0x86A5D3
    {
        short parameter_1;
        ushort v4;
        ushort v5;
        ushort v8;
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_instr_list_ptr[v1] = off_86A64D[(ushort)(NextRandom() >> 1 & 0xE) >> 1];
        NextRandom();
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        eproj_y_pos[v1] = (ushort)(v2->y_pos - 5);
        parameter_1 = (short)v2->parameter_1;
        if ((parameter_1 & 0x4000) != 0)
            v4 = (ushort)(random_number & 0x1FE);
        else
        {
            if (parameter_1 < 0)
                v5 = 32;
            else
                v5 = 224;
            v4 = (ushort)(2 * (v5 + (random_number & 0xF) - 8));
        }
        int v6 = v4 >> 1;
        eproj_x_vel[v1] = (ushort)kSinCosTable8bit_Sext[v6 + 64];
        eproj_y_vel[v1] = (ushort)kSinCosTable8bit_Sext[v6];
        EnemyData* v7 = gEnemyData(cur_enemy_index);
        if ((v7->parameter_1 & 0x8000) != 0)
            v8 = (ushort)(v7->x_pos + 8);
        else
            v8 = (ushort)(v7->x_pos - 8);
        eproj_x_pos[v1] = v8;
    }

    public static void EprojInit_BombTorizoLowHealthInitialDrool(ushort j)  // 0x86A65D
    {
        short v3;
        short parameter_1;
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        NextRandom();
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        eproj_y_pos[v1] = (ushort)(v2->y_pos + (random_number & 3) - 5);
        eproj_y_vel[v1] = (ushort)((random_number & 0x1F) + 48);
        NextRandom();
        v3 = (short)(random_number & 3);
        parameter_1 = (short)v2->parameter_1;
        if ((parameter_1 & 0x4000) != 0)
        {
            eproj_x_pos[v1] = (ushort)(v2->x_pos + v3);
            eproj_x_vel[v1] = 0;
        }
        else
        {
            if (parameter_1 < 0)
                eproj_x_pos[v1] = (ushort)(v2->x_pos + v3 + 8);
            else
                eproj_x_pos[v1] = (ushort)(v2->x_pos + v3 - 8);
            eproj_x_vel[v1] = 0;
        }
    }

    public static void EprojInit_A977(ushort j)  // 0x86A6C7
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        CalculatePlmBlockCoords(plm_id);
        eproj_x_pos[v1] = (ushort)(16 * plm_x_block);
        eproj_y_pos[v1] = (ushort)(16 * plm_y_block - 4);
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
    }

    public static void EprojInit_BombTorizoExplosiveSwipe(ushort j)  // 0x86A6F6
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        if ((v1->parameter_1 & 0x8000) != 0)
        {
            int v4 = eproj_init_param_1 >> 1;
            int v5 = j >> 1;
            eproj_x_pos[v5] = (ushort)(v1->x_pos - kEprojInit_BombTorizoExplosiveSwipe_Tab0[v4]);
            eproj_y_pos[v5] = (ushort)(v1->y_pos + kEprojInit_BombTorizoExplosiveSwipe_Tab1[v4]);
        }
        else
        {
            int v2 = eproj_init_param_1 >> 1;
            int v3 = j >> 1;
            eproj_x_pos[v3] = (ushort)(v1->x_pos + kEprojInit_BombTorizoExplosiveSwipe_Tab0[v2]);
            eproj_y_pos[v3] = (ushort)(v1->y_pos + kEprojInit_BombTorizoExplosiveSwipe_Tab1[v2]);
        }
    }

    public static void EprojInit_BombTorizoStatueBreaking(ushort j)  // 0x86A764
    {
        sbyte v1;
        CalculatePlmBlockCoords(plm_id);
        v1 = (sbyte)eproj_init_param_1;
        int v2 = eproj_init_param_1 >> 1;
        int v3 = j >> 1;
        eproj_instr_list_ptr[v3] = kEprojInit_BombTorizoStatueBreaking_InstrList[v2];
        eproj_x_pos[v3] = (ushort)(kEprojInit_BombTorizoStatueBreaking_Xpos[v2] + 16 * plm_x_block);
        int v4 = (v1 & 0xF) >> 1;
        eproj_y_pos[v3] = (ushort)(kEprojInit_BombTorizoStatueBreaking_Ypos[v4] + 16 * plm_y_block);
        eproj_y_vel[v3] = (ushort)kEprojInit_BombTorizoStatueBreaking_Yvel[v4];
        eproj_F[v3] = (ushort)kEprojInit_BombTorizoStatueBreaking_F[v4];
        eproj_properties[v3] |= 0x1000;
    }

    public static void EprojInit_BombTorizoLowHealthExplode(ushort j)  // 0x86A81B
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = v1->x_pos;
        eproj_y_pos[v2] = v1->y_pos;
        if ((v1->parameter_1 & 0x8000) == 0)
            eproj_init_param_1 += 2;
        eproj_init_param_1 += 2;
        int v3 = eproj_init_param_1 >> 1;
        ushort v4 = (ushort)(kEprojInit_BombTorizoLowHealthExplode_X[v3] + eproj_x_pos[v2]);
        eproj_x_pos[v2] = v4;
        eproj_E[v2] = v4;
        ushort v5 = (ushort)(kEprojInit_BombTorizoLowHealthExplode_Y[v3] + eproj_y_pos[v2]);
        eproj_y_pos[v2] = v5;
        eproj_F[v2] = v5;
    }

    public static void EprojInit_BombTorizoDeathExplosion(ushort j)  // 0x86A871
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        ushort x_pos = v1->x_pos;
        int v3 = j >> 1;
        eproj_x_pos[v3] = x_pos;
        eproj_E[v3] = x_pos;
        ushort y_pos = v1->y_pos;
        eproj_y_pos[v3] = y_pos;
        eproj_F[v3] = y_pos;
    }

    public static void sub_86A887(ushort v0)  // 0x86A887
    {
        short v2;
        short v3;
        short v4;
        if ((EprojBlockCollisition_Horiz(v0) & 1) != 0)
        {
            int v6 = v0 >> 1;
            eproj_instr_list_ptr[v6] = 0xA48A;
            eproj_instr_timers[v6] = 1;
        }
        else
        {
            int v1 = v0 >> 1;
            v2 = (short)eproj_x_vel[v1];
            if (v2 >= 0)
            {
                v4 = (short)(v2 - 4);
                if (v4 < 0)
                    v4 = 3;
                eproj_x_vel[v1] = (ushort)v4;
            }
            else
            {
                v3 = (short)(v2 + 4);
                if (v3 >= 0)
                    v3 = 3;
                eproj_x_vel[v1] = (ushort)v3;
            }
            byte carry = EprojBlockCollisition_Vertical(v0);
            if ((eproj_y_vel[v1] & 0x8000) != 0 || carry == 0)
            {
                ushort v5 = (ushort)(eproj_y_vel[v1] + 16);
                eproj_y_vel[v1] = v5;
                if ((v5 & 0xF000) == 4096)
                    eproj_id[v1] = 0;
            }
            else
            {
                int v7 = v0 >> 1;
                eproj_y_pos[v7] -= 3;
                eproj_instr_list_ptr[v7] = 0xA48E;
                eproj_instr_timers[v7] = 1;
            }
        }
    }

    public static void EprojPreInstr_A977(ushort k)  // 0x86A8EF
    {
        byte carry = EprojBlockCollisition_Vertical(k);
        int v1 = k >> 1;
        if ((eproj_y_vel[v1] & 0x8000) != 0 || carry == 0)
        {
            ushort v2 = (ushort)(eproj_F[0] + eproj_y_vel[v1]);
            eproj_y_vel[v1] = v2;
            if ((v2 & 0xF000) == 4096)
                eproj_y_vel[v1] = 4096;
        }
        else
            eproj_pre_instr[v1] = 0xA918;
    }

    public static void EprojInit_AB07(ushort j)  // 0x86AA3D
    {
        ushort v1 = vram_write_queue_tail;
        VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 64;
        v2->src.addr = addr_kEprojInit_AB07_Tile0;
        *(ushort*)&v2->src.bank = 134;
        v2->vram_dst = 28160;
        v1 += 7;
        VramWriteEntry* v3 = gVramWriteEntry(v1);
        v3->size = 64;
        v3->src.addr = addr_kEprojInit_AB07_Tile1;
        *(ushort*)&v3->src.bank = 134;
        v3->vram_dst = 28416;
        vram_write_queue_tail = (ushort)(v1 + 7);
        int v4 = j >> 1;
        eproj_x_pos[v4] = samus_x_pos;
        eproj_y_pos[v4] = (ushort)(samus_y_pos - 36);
    }

    public static void EprojPreInstr_AB07(ushort k)  // 0x86AA8C
    {
        int v1 = k >> 1;
        int amt = (short)(8 * (samus_x_pos - eproj_x_pos[v1])) << 8;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)amt);
        amt = (short)(8 * (samus_y_pos - 36 - eproj_y_pos[v1])) << 8;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
    }

    public static byte* EprojInstr_SpawnEnemyDrops(ushort k, byte* epjp)  // 0x86AB8A
    {
        int v2 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v2], y = eproj_y_pos[v2] };
        SpawnEnemyDrops(area_index != 0 ? Word(epjp + 2) : Word(epjp), k, 0);
        return epjp + 4;
    }

    public static void Eproj_InitXYVelRandom(ushort j, ushort k, Point16U pt)  // 0x86ABAE
    {
        ushort* v2 = (ushort*)RomPtr(0x86, k);
        int v3 = j >> 1;
        eproj_instr_list_ptr[v3] = *v2;
        eproj_x_pos[v3] = (ushort)(v2[1] + pt.x);
        eproj_x_vel[v3] = (ushort)(v2[2] + (byte)NextRandom() - 128);
        eproj_y_pos[v3] = (ushort)(v2[3] + pt.y);
        eproj_y_vel[v3] = (ushort)(v2[4] + (byte)NextRandom() - 128);
    }

    public static void EprojInit_BombTorizosChozoOrbs(ushort j)  // 0x86ABEB
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        ushort v2 = (ushort)((E->parameter_1 & 0x8000) != 0 ? addr_kEprojInit_BombTorizosChozoOrbs_init0 : addr_kEprojInit_BombTorizosChozoOrbs_init1);
        Eproj_InitXYVelRandom(j, v2, new Point16U { x = E->x_pos, y = E->y_pos });
    }

    public static void EprojInit_GoldenTorizosChozoOrbs(ushort j)  // 0x86AC7C
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        ushort v2 = (ushort)((E->parameter_1 & 0x8000) != 0 ? addr_kEprojInit_GoldenTorizosChozoOrbs_init0 : addr_kEprojInit_GoldenTorizosChozoOrbs_init1);
        Eproj_InitXYVelRandom(j, v2, new Point16U { x = E->x_pos, y = E->y_pos });
    }

    public static void EprojPreInstr_BombTorizosChozoOrbs(ushort k)  // 0x86ACAD
    {
        if (EprojBlockCollisition_Horiz(k) != 0)
        {
            int v3 = k >> 1;
            eproj_instr_list_ptr[v3] = addr_off_86AB25;
            eproj_instr_timers[v3] = 1;
        }
        else
        {
            byte carry = EprojBlockCollisition_Vertical(k);
            int v1 = k >> 1;
            if ((eproj_y_vel[v1] & 0x8000) != 0 || carry == 0)
            {
                ushort v2 = (ushort)(eproj_y_vel[v1] + 18);
                eproj_y_vel[v1] = v2;
                if ((v2 & 0xF000) == 4096)
                    eproj_id[v1] = 0;
            }
            else
            {
                int v4 = k >> 1;
                eproj_y_pos[v4] = (ushort)((eproj_y_pos[v4] & 0xFFF0 | 8) - 2);
                eproj_instr_list_ptr[v4] = addr_off_86AB41;
                eproj_instr_timers[v4] = 1;
            }
        }
    }

    public static void EprojPreInstr_GoldenTorizosChozoOrbs(ushort k)  // 0x86ACFA
    {
        int v1;
        short v2;
        ushort v3;
        ushort v4;
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            eproj_x_vel[k >> 1] = (ushort)-eproj_x_vel[k >> 1];
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0 && After(v1 = k >> 1, (eproj_y_vel[v1] & 0x8000) == 0) && After(After(v2 = (short)eproj_x_vel[v1], v2 >= 0) ? (v3 = (ushort)(v2 - 64)) : (v3 = (ushort)(v2 + 64)), After(eproj_x_vel[v1] = v3, After(v4 = (ushort)-(eproj_y_vel[v1] >> 1), After(eproj_y_vel[v1] = v4, (v4 & 0xFF80) == 0xFF80)))))
        {
            int v5 = k >> 1;
            eproj_y_pos[v5] = (ushort)((eproj_y_pos[v5] & 0xFFF0 | 8) - 2);
            eproj_instr_list_ptr[v5] = addr_off_86AB41;
            eproj_instr_timers[v5] = 1;
        }
        else
            eproj_y_vel[k >> 1] += 24;
    }

    public static byte* EprojInstr_GotoDependingOnXDirection(ushort k, byte* epjp)  // 0x86AD92
    {
        int v2 = k >> 1;
        int amt = (short)eproj_x_vel[v2] << 8;
        AddToHiLo(&eproj_x_pos[v2], &eproj_x_subpos[v2], (uint)amt);
        if ((eproj_x_vel[v2] & 0x8000) == 0)
            return (byte*)(nuint)(Word(epjp + 2));
        else
            return (byte*)(nuint)(Word(epjp));
    }

    public static void EprojInit_TorizoSonicBoom(ushort j)  // 0x86AE15
    {
        int v1 = (NextRandom() & 1) != 0 ? -12 : 20;
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        int v3 = j >> 1;
        eproj_y_pos[v3] = (ushort)(v2->y_pos + v1);
        eproj_y_vel[v3] = 0;
        if ((v2->parameter_1 & 0x8000) != 0)
        {
            eproj_x_pos[v3] = (ushort)(v2->x_pos + 32);
            eproj_x_vel[v3] = 624;
            eproj_instr_list_ptr[v3] = addr_off_86ADD2;
        }
        else
        {
            eproj_x_pos[v3] = (ushort)(v2->x_pos - 32);
            eproj_x_vel[v3] = 0xfd90;
            eproj_instr_list_ptr[v3] = addr_off_86ADBF;
        }
    }

    public static void EprojPreInstr_TorizoSonicBoom(ushort k)  // 0x86AE6C
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
        {
            int v4 = k >> 1;
            eproj_instr_list_ptr[v4] = addr_off_86ADE5;
            eproj_instr_timers[v4] = 1;
            eproj_E[v4] = eproj_x_pos[v4];
            eproj_F[v4] = eproj_y_pos[v4];
        }
        else
        {
            int v1 = k >> 1;
            eproj_x_vel[v1] += (ushort)(Sign16(eproj_x_vel[v1]) ? -16 : 16);
            if ((eproj_x_vel[v1] & 0xF000) == 4096)
                eproj_id[v1] = 0;
        }
    }

    public static void EprojInit_WreckedShipChozoSpikeFootsteps(ushort j)  // 0x86AEFC
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = (ushort)(eproj_init_param_1 + v1->x_pos);
        eproj_y_pos[v2] = (ushort)(v1->y_pos + 28);
    }

    public static byte* EprojInstr_ResetXYpos1(ushort k, byte* epjp)  // 0x86AF36
    {
        int v2 = k >> 1;
        eproj_x_pos[v2] = eproj_E[v2];
        eproj_y_pos[v2] = eproj_F[v2];
        return epjp;
    }

    public static void EprojInit_TourianStatueDustClouds(ushort j)  // 0x86AF43
    {
        int v1 = j >> 1;
        eproj_E[v1] = 128;
        eproj_F[v1] = 188;
    }

    public static void EprojInit_TourianLandingDustCloudsRightFoot(ushort j)  // 0x86AF50
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = (ushort)(v1->y_pos + 48);
        eproj_x_pos[v2] = (ushort)(v1->x_pos + 24);
    }

    public static byte* EprojInstr_MoveY_Minus4(ushort k, byte* epjp)  // 0x86AF92
    {
        eproj_y_pos[k >> 1] -= 4;
        return epjp;
    }

    public static void EprojInit_TorizoLandingDustCloudLeftFoot(ushort j)  // 0x86AFCD
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = (ushort)(v1->y_pos + 48);
        eproj_x_pos[v2] = (ushort)(v1->x_pos - 24);
    }

    public static void EprojInit_GoldenTorizoEgg(ushort j)  // 0x86B001
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_F[v2] = 66;
        eproj_E[v2] = v1->parameter_1;
        ushort v4 = (ushort)(Sign16(v1->parameter_1) ? addr_kEprojInit_GoldenTorizoEgg0 : addr_kEprojInit_GoldenTorizoEgg1);
        Eproj_InitXYVelRandom(j, v4, new Point16U { x = v1->x_pos, y = v1->y_pos });
    }

    public static void EprojPreInstr_GoldenTorizoEgg(ushort k)  // 0x86B043
    {
        int v1 = k >> 1;
        if ((--eproj_F[v1] & 0x8000) != 0)
        {
            eproj_instr_list_ptr[v1] += 2;
            eproj_instr_timers[v1] = 1;
            eproj_x_vel[v1] = (ushort)((eproj_E[v1] & 0x8000) != 0 ? 256 : -256);
        }
        else
        {
            if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            {
                eproj_x_vel[v1] = (ushort)-eproj_x_vel[v1];
                eproj_E[v1] ^= 0x8000;
            }
            if ((EprojBlockCollisition_Vertical(k) & 1) != 0 && (eproj_y_vel[v1] & 0x8000) == 0)
            {
                eproj_x_vel[v1] += (ushort)(Sign16(eproj_x_vel[v1]) ? 32 : -32);
                eproj_y_vel[v1] = (ushort)-eproj_y_vel[v1];
            }
            eproj_y_vel[v1] += 48;
            if ((eproj_y_vel[v1] & 0xF000) == 4096)
                eproj_id[v1] = 0;
        }
    }

    public static void sub_86B0B9(ushort k)  // 0x86B0B9
    {
        short v2;
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
        {
            int v3 = k >> 1;
            eproj_pre_instr[v3] = 0xB0DD;
            eproj_y_vel[v3] = 0;
        }
        else
        {
            int v1 = k >> 1;
            if ((eproj_E[v1] & 0x8000) != 0)
                v2 = 48;
            else
                v2 = -48;
            eproj_x_vel[v1] += (ushort)v2;
        }
    }

    public static void sub_86B0DD(ushort k)  // 0x86B0DD
    {
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            int v1 = k >> 1;
            eproj_instr_list_ptr[v1] = (ushort)((eproj_E[v1] & 0x8000) != 0 ? addr_off_86B1A8 : addr_off_86B190);
            eproj_instr_timers[v1] = 1;
        }
        else
            eproj_y_vel[k >> 1] += 48;
    }

    public static byte* sub_86B13E(ushort k, byte* epjp)  // 0x86B13E
    {
        return (byte*)(nuint)((eproj_E[k >> 1] & 0x8000) != 0 ? addr_off_86B166 : addr_off_86B14B);
    }

    public static void EprojInit_GoldenTorizoSuperMissile(ushort j)  // 0x86B1CE
    {
        int v2 = j >> 1;
        eproj_E[v2] = cur_enemy_index;
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        int v4 = (v3->parameter_1 & 0x8000) != 0 ? 1 : 0;
        eproj_x_pos[v2] = (ushort)(v3->x_pos + word_86B205[v4]);
        eproj_y_pos[v2] = (ushort)(v3->y_pos - 52);
        eproj_instr_list_ptr[v2] = off_86B209[v4];
    }

    public static void EprojPreInstr_GoldenTorizoSuperMissile(ushort k)  // 0x86B20D
    {
        int v1 = k >> 1;
        EnemyData* v2 = gEnemyData(eproj_E[v1]);
        int v3 = (v2->parameter_1 & 0x8000) != 0 ? 32 : -32;
        eproj_x_pos[v1] = (ushort)(v2->x_pos + v3);
        eproj_y_pos[v1] = (ushort)(v2->y_pos - 52);
    }

    public static void EprojPreInstr_B237(ushort k)  // 0x86B237
    {
        int v1;
        byte carry;
        if (EprojBlockCollisition_Horiz(k) != 0 || After(carry = EprojBlockCollisition_Vertical(k), After(v1 = k >> 1, (eproj_y_vel[v1] & 0x8000) == 0)) && carry != 0)
        {
            int v3 = k >> 1;
            eproj_instr_list_ptr[v3] = addr_off_86B2EF;
            eproj_instr_timers[v3] = 1;
        }
        else
        {
            ushort v2 = (ushort)(eproj_y_vel[v1] + 16);
            eproj_y_vel[v1] = v2;
            if ((v2 & 0xF000) == 4096)
                eproj_id[v1] = 0;
        }
    }

    public static void sub_86B279(ushort k, ushort a)  // 0x86B279
    {
        int v3 = k >> 1;
        eproj_x_vel[v3] = (ushort)(4 * kSinCosTable8bit_Sext[a + 64]);
        eproj_y_vel[v3] = (ushort)(4 * kSinCosTable8bit_Sext[a]);
    }

    public static byte* EprojInstr_SetVelTowardsSamus1(ushort k, byte* epjp)  // 0x86B269
    {
        sub_86B279(k, (ushort)(CalculateAngleOfSamusFromEproj(k) & 0x7F));
        return epjp;
    }

    public static byte* EprojInstr_SetVelTowardsSamus2(ushort k, byte* epjp)  // 0x86B272
    {
        sub_86B279(k, (ushort)(CalculateAngleOfSamusFromEproj(k) | 0x80));
        return epjp;
    }

    public static void EprojInit_GoldenTorizoEyeBeam(ushort j)  // 0x86B328
    {
        EnemyData* E = gEnemyData(cur_enemy_index);
        ushort v2 = (ushort)((E->parameter_1 & 0x8000) != 0 ? addr_stru_86B376 : addr_stru_86B380);
        Eproj_InitXYVelRandom(j, v2, new Point16U { x = E->x_pos, y = E->y_pos });
        ushort v3 = (ushort)((NextRandom() & 0x1E) - 16 + 192);
        if ((E->parameter_1 & 0x8000) == 0)
            v3 += 128;
        int v4 = v3 >> 1;
        int v5 = j >> 1;
        eproj_x_vel[v5] = (ushort)(8 * kSinCosTable8bit_Sext[v4 + 64]);
        eproj_y_vel[v5] = (ushort)(8 * kSinCosTable8bit_Sext[v4]);
    }

    public static void EprojPreInstr_GoldenTorizoEyeBeam(ushort k)  // 0x86B38A
    {
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
        {
            eproj_instr_list_ptr[k >> 1] = addr_off_86B3CD;
            eproj_instr_timers[k >> 1] = 1;
            return;
        }
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            int v1 = k >> 1;
            eproj_y_pos[v1] = (ushort)((eproj_y_pos[v1] & 0xFFF0 | 8) - 2);
            eproj_instr_list_ptr[v1] = addr_off_86B3E5;
            eproj_instr_timers[v1] = 1;
            return;
        }
    }

    public static byte* EprojInstr_GotoIfFunc1(ushort k, byte* epjp)  // 0x86B3B8
    {
        if ((gExtraEnemyRam7800(eproj_F[k >> 1])->kraid.kraid_healths_8ths[0] & 0x8000) == 0)
            return (byte*)(nuint)(Word(epjp));
        else
            return epjp + 2;
    }

    public static byte* EprojInstr_ResetXYpos2(ushort k, byte* epjp)  // 0x86B436
    {
        int v2 = k >> 1;
        eproj_x_pos[v2] = eproj_E[v2];
        eproj_y_pos[v2] = eproj_F[v2];
        return epjp;
    }

    public static void EprojInit_TourianEscapeShaftFakeWallExplode(ushort j)  // 0x86B49D
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = 272;
        eproj_E[v1] = 272;
        eproj_y_pos[v1] = 2184;
        eproj_F[v1] = 2184;
    }

    public static void EprojInit_LavaSeahorseFireball(ushort j)  // 0x86B4EF
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_y_pos[v2] = (ushort)(v1->y_pos - 28);
        eproj_y_vel[v2] = 0xfc3f;
        if ((v1->ai_var_A & 0x8000) == 0)
        {
            eproj_x_pos[v2] = (ushort)(v1->x_pos + 12);
            eproj_x_vel[v2] = 704;
            eproj_instr_list_ptr[v2] = addr_word_86B4CB;
        }
        else
        {
            eproj_x_pos[v2] = (ushort)(v1->x_pos - 12);
            eproj_x_vel[v2] = 0xfd40;
            eproj_instr_list_ptr[v2] = addr_word_86B4BF;
        }
    }

    public static void sub_86B535(ushort k)  // 0x86B535
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
        short v6 = (short)eproj_y_vel[v1];
        if (v6 >= 0)
        {
            eproj_y_vel[v1] = (ushort)(v6 + 32);
            Eproj_DeleteIfYposOutside(k);
        }
        else
        {
            eproj_y_vel[v1] = (ushort)(v6 + 32);
            if ((short)(v6 + 32) >= 0)
            {
                eproj_instr_list_ptr[v1] = (ushort)((eproj_x_vel[v1] & 0x8000) == 0 ? addr_word_86B4E3 : addr_word_86B4D7);
                eproj_instr_timers[v1] = 1;
            }
        }
    }

    public static void Eproj_DeleteIfYposOutside(ushort k)  // 0x86B5B9
    {
        int v1 = k >> 1;
        if ((short)(eproj_y_pos[v1] - layer1_y_pos) >= 288)
            eproj_id[v1] = 0;
    }

    public static void EprojInit_EyeDoorProjectile(ushort j)
    {
        ushort v1 = plm_id;
        int v2 = j >> 1;
        eproj_F[v2] = plm_room_arguments[plm_id >> 1];
        CalculatePlmBlockCoords(v1);
        int v3 = eproj_init_param_1 >> 1;
        eproj_x_pos[v2] = (ushort)(word_86B65B[v3] + 8 * (2 * plm_x_block + 1));
        eproj_y_pos[v2] = (ushort)(word_86B65B[v3 + 1] + 16 * plm_y_block);
    }

    public static void EprojInit_EyeDoorSweat(ushort j)  // 0x86B683
    {
        CalculatePlmBlockCoords(plm_id);
        int v1 = j >> 1;
        eproj_x_pos[v1] = (ushort)(8 * (2 * (plm_x_block - 1) + 1));
        eproj_y_pos[v1] = (ushort)(16 * (plm_y_block + 1));
        int v2 = eproj_init_param_1 >> 1;
        eproj_x_vel[v1] = (ushort)word_86B6B1[v2];
        eproj_y_vel[v1] = (ushort)word_86B6B1[v2 + 1];
    }

    public static void EprojPreInstr_EyeDoorProjectile(ushort k)  // 0x86B6B9
    {
        int v3 = 0;
        int v1 = 0;
        int t = 0;
        v3 = k >> 1;
        if (!((EprojBlockCollisition_Horiz(k) & 1) != 0 || (EprojBlockCollisition_Vertical(k) & 1) != 0))
            goto end_1;
        LABEL_8:
        ;
        eproj_instr_list_ptr[v3] = addr_off_86B5F3;
        eproj_instr_timers[v3] = 1;
        return;
        end_1:
        ;
        v1 = eproj_E[k >> 1] >> 1;
        eproj_x_vel[v3] += (ushort)(kSinCosTable8bit_Sext[v1 + 64] >> 4);
        eproj_y_vel[v3] += (ushort)(kSinCosTable8bit_Sext[v1] >> 4);
        t = PrepareBitAccess(eproj_F[v3]);
        if ((bitmask & opened_door_bit_array[t]) != 0)
            goto LABEL_8;
    }

    public static void EprojPreInstr_EyeDoorSweat(ushort k)  // 0x86B714
    {
        EprojBlockCollisition_Horiz(k);
        byte carry = EprojBlockCollisition_Vertical(k);
        int v1 = k >> 1;
        if ((eproj_y_vel[v1] & 0x8000) != 0 || carry == 0)
            eproj_y_vel[v1] += 12;
        else
        {
            eproj_y_pos[v1] -= 4;
            eproj_instr_list_ptr[v1] = addr_off_86B61D;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static byte* EprojInstr_SpawnTourianStatueUnlockingParticle(ushort k, byte* epjp)  // 0x86B7EA
    {
        SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueUnlockingParticle, k);
        return epjp;
    }

    public static byte* EprojInstr_Earthquake(ushort k, byte* epjp)  // 0x86B7F5
    {
        earthquake_type = 1;
        earthquake_timer |= 0x20;
        return epjp;
    }

    public static byte* EprojInstr_SpawnTourianStatueUnlockingParticleTail(ushort k, byte* epjp)  // 0x86B818
    {
        SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueUnlockingParticleTail, k);
        return epjp;
    }

    public static byte* EprojInstr_AddToYpos(ushort k, byte* epjp)  // 0x86B841
    {
        eproj_y_pos[k >> 1] += Word(epjp);
        return epjp + 2;
    }

    public static void EprojInit_TourianStatueUnlockingParticleWaterSplash(ushort j)  // 0x86B87A
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = eproj_x_pos[eproj_init_param_1 >> 1];
        eproj_y_pos[v1] = (ushort)(fx_y_pos - 4);
    }

    public static void EprojInit_TourianStatueEyeGlow(ushort j)  // 0x86B88E
    {
        ushort v1 = eproj_init_param_1;
        int v2 = eproj_init_param_1 >> 1;
        int v3 = j >> 1;
        eproj_x_pos[v3] = kEprojInit_TourianStatueEyeGlow_X[v2];
        eproj_y_pos[v3] = kEprojInit_TourianStatueEyeGlow_Y[v2];
        ushort v4 = (ushort)(4 * v1);
        for (int i = 498; i != 506; i += 2)
        {
            palette_buffer[i >> 1] = kEprojInit_TourianStatueEyeGlow_Colors[v4 >> 1];
            v4 += 2;
        }
    }

    public static void EprojInit_TourianStatueUnlockingParticle(ushort j)  // 0x86B8B5
    {
        int v1 = eproj_init_param_1 >> 1;
        int v2 = j >> 1;
        eproj_x_pos[v2] = eproj_x_pos[v1];
        eproj_y_pos[v2] = eproj_y_pos[v1];
        ushort v3 = (ushort)(2 * (byte)((NextRandom() & 0x3F) - 32));
        eproj_E[v2] = v3;
        int v4 = v3 >> 1;
        eproj_x_vel[v2] = (ushort)kSinCosTable8bit_Sext[v4 + 64];
        eproj_y_vel[v2] = (ushort)(4 * kSinCosTable8bit_Sext[v4]);
    }

    public static void EprojIni_TourianStatueUnlockingParticleTail(ushort v0)  // 0x86B8E8
    {
        int v1 = eproj_init_param_1 >> 1;
        int v2 = v0 >> 1;
        eproj_x_pos[v2] = eproj_x_pos[v1];
        eproj_y_pos[v2] = eproj_y_pos[v1];
    }

    public static void EprojInit_TourianStatueSoul(ushort j)  // 0x86B8F8
    {
        int v1 = eproj_init_param_1 >> 1;
        int v2 = j >> 1;
        eproj_x_pos[v2] = kEprojInit_TourianStatueEyeGlow_X[v1];
        eproj_y_pos[v2] = kEprojInit_TourianStatueEyeGlow_Y[v1];
        eproj_y_vel[v2] = 0xfc00;
    }

    public static void EprojInit_TourianStatueBaseDecoration(ushort j)  // 0x86B93E
    {
        int v1 = j >> 1;
        eproj_E[v1] = 120;
        eproj_x_pos[v1] = 120;
        eproj_F[v1] = 184;
        eproj_y_pos[v1] = 184;
    }

    public static void EprojInit_TourianStatueRidley(ushort j)  // 0x86B951
    {
        int v1 = j >> 1;
        eproj_E[v1] = 142;
        eproj_x_pos[v1] = 142;
        eproj_F[v1] = 85;
        eproj_y_pos[v1] = 85;
    }

    public static void EprojInit_TourianStatuePhantoon(ushort j)  // 0x86B964
    {
        int v1 = j >> 1;
        eproj_E[v1] = 132;
        eproj_x_pos[v1] = 132;
        eproj_F[v1] = 136;
        eproj_y_pos[v1] = 136;
    }

    public static void EprojPreInstr_TourianStatueUnlockingParticleWaterSplash(ushort k)  // 0x86B977
    {
        eproj_y_pos[k >> 1] = (ushort)(fx_y_pos - 4);
    }

    public static void EprojPreInstr_TourianStatueUnlockingParticle(ushort k)  // 0x86B982
    {
        int v1 = k >> 1;
        int amt = (short)eproj_x_vel[v1] << 8;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)amt);
        ushort v7 = (ushort)(fx_y_pos - eproj_y_pos[v1]);
        amt = (short)eproj_y_vel[v1] << 8;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
        if (((v7 ^ fx_y_pos - eproj_y_pos[v1]) & 0x8000) != 0)
            SpawnEprojWithRoomGfx(addr_stru_86BA5C, k);
        if ((eproj_y_pos[v1] & 0xFF00) == 256)
        {
            eproj_instr_list_ptr[v1] = addr_off_86B79F;
            eproj_instr_timers[v1] = 1;
        }
        else
            eproj_y_vel[v1] += 16;
    }

    public static void EprojPreInstr_TourianStatueSoul(ushort k)  // 0x86B9FD
    {
        int v1 = k >> 1;
        int amt = (short)eproj_y_vel[v1] << 8;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
        if ((eproj_y_pos[v1] & 0x100) != 0)
        {
            eproj_instr_list_ptr[v1] = addr_off_86B79F;
            eproj_instr_timers[v1] = 1;
        }
        eproj_y_vel[v1] -= 128;
    }

    public static void EprojPreInstr_BA42(ushort k)  // 0x86BA42
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] = eproj_E[v1];
        eproj_y_pos[v1] = (ushort)(eproj_F[v1] + layer1_y_pos - *(ushort*)&hdma_window_1_left_pos[0].field_0);
    }

    public static void EprojPreInstr_TourianStatueStuff(ushort k)  // 0x86BA37
    {
        if (tourian_entrance_statue_animstate == 0)
            tourian_entrance_statue_finished |= 0x8000;
        EprojPreInstr_BA42(k);
    }

    public static void sub_86BB30(ushort j)  // 0x86BB30
    {
        ExtraEnemyRam8000* v1 = gExtraEnemyRam8000(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = *(ushort*)&v1->pad[34];
        eproj_y_pos[v2] = *(ushort*)&v1->pad[36];
        eproj_instr_list_ptr[v2] = off_86BB1E[eproj_init_param_1];
    }

    public static void EprojInit_NuclearWaffleBody(ushort j)  // 0x86BB92
    {
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        int v3 = j >> 1;
        eproj_x_pos[v3] = v2->x_pos;
        eproj_x_subpos[v3] = v2->x_subpos;
        eproj_y_pos[v3] = v2->y_pos;
        eproj_y_subpos[v3] = v2->y_subpos;
        ExtraEnemyRam8000* v4 = gExtraEnemyRam8000(cur_enemy_index);
        gExtraEnemyRam7800(cur_enemy_index + *(ushort*)&v4->pad[20])->kraid.kraid_next = j;
        eproj_flags[v3] = 1;
    }

    public static void EprojInit_NorfairLavaquakeRocks(ushort j)  // 0x86BBDB
    {
        int v1 = j >> 1;
        eproj_instr_list_ptr[v1] = addr_word_86BBD5;
        eproj_E[v1] = Low(Fn.Eproj_NorfairLavaquakeRocks_Func1);
        eproj_y_vel[v1] = eproj_init_param_1;
        eproj_x_vel[v1] = eproj_unk1995;
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v1] = v2->x_pos;
        eproj_x_subpos[v1] = v2->x_subpos;
        eproj_y_pos[v1] = v2->y_pos;
        eproj_y_subpos[v1] = v2->y_subpos;
    }

    public static void CallNorfairLavaquakeRocksFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Eproj_NorfairLavaquakeRocks_Func1: Eproj_NorfairLavaquakeRocks_Func1(k); return;
            case Fn.Eproj_NorfairLavaquakeRocks_Func2: Eproj_NorfairLavaquakeRocks_Func2(k); return;
            default: Unreachable(); break;
        }
    }

    public static ushort EprojPreInstr_NorfairLavaquakeRocks_Inner2(ushort k)  // 0x86BD2A
    {
        int v1 = k >> 1;
        return (ushort)((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - eproj_x_pos[v1]) < 0 || (short)(eproj_y_pos[v1] - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - eproj_y_pos[v1]) < 0 ? 1 : 0);
    }

    public static void EprojPreInstr_NorfairLavaquakeRocks_Inner(ushort k)  // 0x86BD1E
    {
        if (EprojPreInstr_NorfairLavaquakeRocks_Inner2(k) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_NorfairLavaquakeRocks(ushort k)  // 0x86BC0F
    {
        CallNorfairLavaquakeRocksFunc((uint)(eproj_E[k >> 1] | 0x860000), k);
        EprojPreInstr_NorfairLavaquakeRocks_Inner(k);
    }

    public static void Eproj_NorfairLavaquakeRocks_Func1(ushort k)  // 0x86BC16
    {
        short v2;
        short v3;
        int v1 = k >> 1;
        v2 = (short)(eproj_y_vel[v1] - 2);
        eproj_y_vel[v1] = (ushort)v2;
        if (v2 >= 0)
        {
            int n = 2;
            do
            {
                v3 = (short)(n + eproj_y_vel[v1] - 1);
                if (v3 < 0)
                    v3 = 0;
                int t = 8 * v3 + 4 >> 1;
                AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], kCommonEnemySpeeds_Quadratic32[t >> 1]);
                eproj_F[v1] = kCommonEnemySpeeds_Quadratic_Copy[t + 1];
            }
            while (--n != 0);
            Eproj_NorfairLavaquakeRocks_Func3(k);
        }
        else
        {
            eproj_y_vel[v1] = 0;
            eproj_E[v1] = Low(Fn.Eproj_NorfairLavaquakeRocks_Func2);
        }
    }

    public static void Eproj_NorfairLavaquakeRocks_Func2(ushort k)  // 0x86BC8F
    {
        int v1 = k >> 1;
        ushort v2 = (ushort)(eproj_y_vel[v1] + 2);
        eproj_y_vel[v1] = v2;
        if (!Sign16(v2 - 64))
            eproj_y_vel[v1] = 64;
        int n = 2;
        do
        {
            int t = 8 * (eproj_y_vel[v1] - n + 1) >> 1;
            AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], kCommonEnemySpeeds_Quadratic32[t >> 1]);
            eproj_F[v1] = kCommonEnemySpeeds_Quadratic_Copy[t + 1];
        }
        while (--n != 0);
        Eproj_NorfairLavaquakeRocks_Func3(k);
    }

    public static void Eproj_NorfairLavaquakeRocks_Func3(ushort k)  // 0x86BCF4
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static void EprojInit_BDA2(ushort j)  // 0x86BDA2
    {
        int v1 = j >> 1;
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v1] = v2->x_pos;
        eproj_y_pos[v1] = v2->y_pos;
        ushort v3 = (ushort)(2 * (byte)v2->ai_var_D);
        int v4 = v3 >> 1;
        eproj_x_vel[v1] = (ushort)kSinCosTable8bit_Sext[v4 + 64];
        eproj_y_vel[v1] = (ushort)kSinCosTable8bit_Sext[v4];
        int v5 = (ushort)(v3 >> 5) >> 1;
        eproj_x_pos[v1] += (ushort)kEprojInit_ShaktoolAttackMiddleBackCircle_X[v5];
        eproj_y_pos[v1] += (ushort)kEprojInit_ShaktoolAttackMiddleBackCircle_Y[v5];
    }

    public static void EprojInit_ShaktoolAttackMiddleBackCircle(ushort j)  // 0x86BD9C
    {
        eproj_E[j >> 1] = eproj_init_param_1;
        EprojInit_BDA2(j);
    }

    public static void EprojInit_ShaktoolAttackFrontCircle(ushort v1)  // 0x86BE03
    {
        if ((EprojBlockCollisition_Horiz(v1) & 1) != 0 || (EprojBlockCollisition_Vertical(v1) & 1) != 0)
            eproj_id[v1 >> 1] = 0;
    }

    public static void EprojPreInstr_BE12(ushort k)  // 0x86BE12
    {
        int v1 = k >> 1;
        if (eproj_id[eproj_E[v1] >> 1] != 0)
        {
            EprojBlockCollisition_Horiz(k);
            EprojBlockCollisition_Vertical(k);
        }
        else
            eproj_id[v1] = 0;
    }

    public static void EprojInit_MotherBrainRoomTurrets(ushort j)  // 0x86BE4F
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 1024;
        ushort v2 = (ushort)(2 * eproj_init_param_1);
        ushort v3 = (ushort)(kEproj_MotherBrainRoomTurrets_DirectionIndexes[eproj_init_param_1] | 0x100);
        eproj_y_subpos[v1] = v3;
        eproj_instr_list_ptr[v1] = kEproj_MotherBrainRoomTurrets_InstrLists[(ushort)(2 * (byte)v3) >> 1];
        int v4 = v2 >> 1;
        eproj_x_pos[v1] = (ushort)kEprojInit_MotherBrainRoomTurrets_X[v4];
        eproj_y_pos[v1] = (ushort)EprojInit_MotherBrainRoomTurrets_Y[v4];
        eproj_x_subpos[v1] = kEproj_MotherBrainRoomTurrets_AllowedRotations[v4];
        Eproj_SetXvelRandom(j);
        Eproj_SetYvelRandom(j);
    }

    public static void EprojInit_MotherBrainRoomTurretBullets(ushort j)  // 0x86BF59
    {
        int v1 = j >> 1;
        eproj_F[v1] = 0;
        eproj_gfx_idx[v1] = 1024;
        ushort v2 = (ushort)(2 * (byte)eproj_y_subpos[eproj_init_param_1 >> 1]);
        eproj_E[v1] = v2;
        int v3 = v2 >> 1;
        Point16U pt = new Point16U { x = (ushort)kEproj_MotherBrainRoomTurretBullets_X[v3], y = (ushort)kEproj_MotherBrainRoomTurretBullets_Y[v3] };
        eproj_x_vel[v1] = (ushort)kEproj_MotherBrainRoomTurretBullets_Xvel[v3];
        eproj_y_vel[v1] = (ushort)kEproj_MotherBrainRoomTurretBullets_Yvel[v3];
        int v4 = eproj_init_param_1 >> 1;
        eproj_x_pos[v1] = (ushort)(pt.x + eproj_x_pos[v4]);
        eproj_y_pos[v1] = (ushort)(pt.y + eproj_y_pos[v4]);
    }

    public static void EprojPreInstr_MotherBrainRoomTurrets(ushort k)  // 0x86BFDF
    {
        if ((Eproj_MotherBrainRoomTurretBullets_CheckIfTurretOnScreen(k) & 1) != 0)
        {
            if (gRam7800_Default(0)->var_1D != 0)
                *(ushort*)((byte*)eproj_id + k) = 0;
        }
        else if (gRam7800_Default(0)->var_1D != 0)
        {
            *(ushort*)((byte*)eproj_id + k) = 0;
            int v5 = k >> 1;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v5], y = eproj_y_pos[v5] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0xC);
        }
        else
        {
            int v1 = k >> 1;
            bool v2 = eproj_x_vel[v1]-- == 1;
            if (v2)
            {
                Eproj_SetXvelRandom(k);
                Eproj_MotherBrainRoomTurretBullets_Func2(k);
                int v3 = k >> 1;
                eproj_instr_list_ptr[v3] = g_off_86C040[(byte)eproj_y_subpos[v3]];
                eproj_instr_timers[v3] = 1;
            }
            int v4 = k >> 1;
            v2 = eproj_y_vel[v4]-- == 1;
            if (v2)
            {
                Eproj_SetYvelRandom(k);
                SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainRoomTurretBullets, k);
            }
        }
    }

    public static void Eproj_MotherBrainRoomTurretBullets_Func2(ushort v0)  // 0x86C050
    {
        byte r20 = (byte)(*((byte*)eproj_y_subpos + v0 + 1) + *((byte*)eproj_y_subpos + v0) & 7);
        ushort r18 = eproj_x_subpos[v0 >> 1];
        if (RomPtr(0x86, r18)[r20 & 7] != 0)
            *((byte*)eproj_y_subpos + v0) = r20;
        else
        {
            sbyte v1 = (sbyte)-*((byte*)eproj_y_subpos + v0 + 1);
            *((byte*)eproj_y_subpos + v0 + 1) = (byte)v1;
            *((byte*)eproj_y_subpos + v0) += (byte)v1;
        }
    }

    public static void Eproj_SetXvelRandom(ushort v0)  // 0x86C08E
    {
        ushort Random = (byte)NextRandom();
        if (Sign16((byte)Random - 32))
            Random = 32;
        eproj_x_vel[v0 >> 1] = Random;
    }

    public static void Eproj_SetYvelRandom(ushort v0)  // 0x86C0A1
    {
        ushort Random = (byte)NextRandom();
        if (Sign16((byte)Random - 128))
            Random = 128;
        eproj_y_vel[v0 >> 1] = Random;
    }

    public static byte Eproj_MotherBrainRoomTurretBullets_CheckIfTurretOnScreen(ushort k)  // 0x86C0B4
    {
        short v2;
        short v3;
        short v4;
        short v5;
        int v1 = k >> 1;
        v2 = (short)eproj_y_pos[v1];
        byte result = 1;
        if (v2 >= 0)
        {
            v3 = (short)(v2 + 16 - layer1_y_pos);
            if (v3 >= 0)
                if (Sign16(v3 - 256))
                {
                    v4 = (short)eproj_x_pos[v1];
                    if (v4 >= 0)
                    {
                        v5 = (short)(v4 + 4 - layer1_x_pos);
                        if (v5 >= 0)
                            if (Sign16(v5 - 264))
                                return 0;
                    }
                }
        }
        return result;
    }

    public static void EprojPreInstr_MotherBrainRoomTurretBullets(ushort k)  // 0x86C0E0
    {
        int v1 = k >> 1;
        eproj_properties[v1] ^= 0x8000;
        MoveEprojWithVelocity(k);
        if ((Ridley_Func_103(eproj_x_pos[v1], eproj_y_pos[v1]) & 1) != 0)
            eproj_id[eproj_index >> 1] = 0;
    }

    public static void EprojPreInstr_MotherBrainBomb(ushort k)  // 0x86C4C8
    {
        short v2 = 0;
        int v1 = 0;
        int v4 = 0;
        ushort v5 = 0;
        int v3 = 0;
        if (MotherBrainBomb_Bomb_CollDetect_DoubleRet(k) != 0)
            return;
        v1 = k >> 1;
        if (eproj_F[v1] == 0)
            goto else_2;
        v4 = k >> 1;
        v5 = (ushort)kMotherBrainsBomb_Yaccel[eproj_F[v4] >> 1];
        if (v5 == 0)
        {
            eproj_x_vel[v4] = 0;
            eproj_y_vel[v4] = 0;
            --enemy_ram7800[1].kraid.kraid_mouth_flags;
            eproj_id[v4] = 0;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v4], y = eproj_y_pos[v4] };
            SpawnEprojWithRoomGfx(addr_stru_869650, (byte)eproj_x_subpos[v4]);
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v4], y = eproj_y_pos[v4] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 3);
            QueueSfx3_Max6(0x13);
            return;
        }
        if ((MoveMotherBrainBomb(k, v5) & 1) != 0)
            goto LABEL_5;
        goto end_2;
        else_2:
        ;
        v2 = (short)(abs16(eproj_x_vel[v1]) - 2);
        if (v2 < 0)
            v2 = 0;
        eproj_x_vel[v1] = (ushort)(Sign16(eproj_x_vel[v1]) ? -v2 : v2);
        if ((MoveMotherBrainBomb(k, 7) & 1) == 0)
            goto end_1;
        LABEL_5:
        ;
        v3 = k >> 1;
        eproj_F[v3] += 2;
        end_1:
        ;
        end_2:
        ;
    }

    public static byte* EprojInstr_SwitchJump(ushort k, byte* epjp)  // 0x86C173
    {
        return (byte*)(nuint)(Word(epjp + eproj_E[k >> 1]));
    }

    public static byte* EprojInstr_UserPalette0(ushort k, byte* epjp)  // 0x86C1B4
    {
        eproj_gfx_idx[k >> 1] = 0;
        return epjp;
    }

    public static byte Eproj_CheckForBombCollisionWithRect(Rect16U rect)  // 0x86C1B8
    {
        if (bomb_counter == 0)
            return 0;
        for (int v1 = 10; v1 < 20; v1 += 2)
        {
            int v2 = v1 >> 1;
            if ((projectile_type[v2] & 0xF00) == 1280 && projectile_variables[v2] == 0)
            {
                ushort x = abs16((ushort)(projectile_x_pos[v2] - rect.x));
                if (x < projectile_x_radius[v2] || (ushort)(x - projectile_x_radius[v2]) < rect.w)
                {
                    ushort y = abs16((ushort)(projectile_y_pos[v2] - rect.y));
                    if (y < projectile_y_radius[v2] || (ushort)(y - projectile_y_radius[v2]) < rect.h)
                        return 1;
                }
            }
        }
        return 0;
    }

    public static byte Eproj_CheckForEnemyCollisionWithRect(ushort k, Rect16U rect)  // 0x86C209
    {
        EnemyData* v1 = gEnemyData(k);
        return (byte)(abs16((ushort)(v1->x_pos - rect.x)) - v1->x_width < rect.w && abs16((ushort)(v1->y_pos - rect.y)) - v1->y_height < rect.h ? 1 : 0);
    }

    public static byte Eproj_CheckForCollisionWithSamus(ushort v0)  // 0x86C239
    {
        Rect16U rect = Eproj_GetCollDetectRect(v0);
        ushort v1 = abs16((ushort)(samus_x_pos - rect.x));
        bool v2 = v1 < samus_x_radius;
        ushort v3 = (ushort)(v1 - samus_x_radius);
        byte result = 0;
        if (v2 || v3 < rect.w)
        {
            ushort v4 = abs16((ushort)(samus_y_pos - rect.y));
            v2 = v4 < samus_y_radius;
            ushort v5 = (ushort)(v4 - samus_y_radius);
            if (v2 || v5 < rect.h)
                return 1;
        }
        return result;
    }

    public static ushort Math_MultBySin(ushort a, ushort r18)  // 0x86C26C
    {
        return Math_MultBySinCos(a, r18);
    }

    public static ushort Math_MultByCos(ushort a, ushort r18)  // 0x86C272
    {
        return Math_MultBySinCos(a, (ushort)(r18 + 64));
    }

    public static ushort Math_MultBySinCos(ushort r38, ushort a)  // 0x86C27A
    {
        ushort r46 = (ushort)kSinCosTable8bit_Sext[(a & 0xff) + 64];
        ushort prod = (ushort)((uint)r38 * abs16(r46) >> 8);
        return (ushort)(Sign16(r46) ? -prod : prod);
    }

    public static void Eproj_MotherBrainsBlueRingLasers(ushort j)  // 0x86C2F3
    {
        int v1 = j >> 1;
        eproj_E[v1] = 8;
        eproj_F[v1] = 0;
        eproj_gfx_idx[v1] = 1024;
        ushort r18 = eproj_init_param_1;
        eproj_x_vel[v1] = Math_MultBySin(0x450, r18);
        eproj_y_vel[v1] = Math_MultByCos(0x450, r18);
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + 10);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + 16);
        sub_86C320(j);
    }

    public static void sub_86C320(ushort k)  // 0x86C320
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + 10);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + 16);
    }

    public static void Eproj_MoveToBlueRingSpawnPosition(ushort k)  // 0x86C335
    {
        short v5;
        int v1 = k >> 1;
        if (eproj_E[v1] != 0)
        {
            --eproj_E[v1];
            sub_86C320(k);
        }
        else
        {
            MoveEprojWithVelocity(k);
            byte t = CheckForCollisionWithShitroid_DoubleRet(k);
            if ((t & 0x80) != 0)
                return;
            if (t != 0)
            {
                ++enemy_ram7800[0].kraid.field_28;
                BlueRingContactExplosion(k);
                ushort v3 = enemy_ram7800[1].kraid.kraid_healths_8ths[4];
                gExtraEnemyRam7800(enemy_ram7800[1].kraid.kraid_healths_8ths[4])->kraid.kraid_healths_8ths[0] = 16;
                EnemyData* v4 = gEnemyData(v3);
                v5 = (short)(v4->health - 80);
                if (v5 < 0)
                    v5 = 0;
                v4->health = (ushort)v5;
            }
            else if ((Eproj_CheckForCollisionWithSamus(k) & 1) != 0)
            {
                BlueRingContactExplosion(k);
                Samus_DealDamage(SuitDamageDivision(0x50));
                samus_invincibility_timer = 96;
                samus_knockback_timer = 5;
                knockback_x_dir = (ushort)((short)(samus_x_pos - eproj_x_pos[k >> 1]) >= 0 ? 1 : 0);
            }
            else if ((CheckForBlueRingCollisionWithRoom(k) & 1) != 0)
                Eproj_Earthqhake5(k);
        }
    }

    public static byte CheckForCollisionWithShitroid_DoubleRet(ushort v0)  // 0x86C3A9
    {
        if (enemy_ram7800[1].kraid.kraid_healths_8ths[4] == 0)
            return 0;
        if (gEnemyData(enemy_ram7800[1].kraid.kraid_healths_8ths[4])->health != 0)
        {
            Rect16U rect = Eproj_GetCollDetectRect(v0);
            return Eproj_CheckForEnemyCollisionWithRect(enemy_ram7800[1].kraid.kraid_healths_8ths[4], rect);
        }
        eproj_id[v0 >> 1] = 0;
        return 0xff;
    }

    public static byte CheckForBlueRingCollisionWithRoom(ushort k)  // 0x86C3C9
    {
        short v2;
        short v3;
        int v1 = k >> 1;
        byte result = 1;
        if (!Sign16(eproj_y_pos[v1] - 32) && eproj_y_pos[v1] < 0xD8)
        {
            v2 = (short)eproj_x_pos[v1];
            if (v2 >= 0)
            {
                v3 = (short)(v2 - layer1_x_pos);
                if (v3 >= 0)
                    if (Sign16(v3 - 248))
                        return 0;
            }
        }
        return result;
    }

    public static Rect16U Eproj_GetCollDetectRect(ushort k)  // 0x86C3E9
    {
        int v1 = k >> 1;
        Rect16U rect = new Rect16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1], w = (byte)eproj_radius[v1], h = (byte)(eproj_radius[v1] >> 8) };
        return rect;
    }

    public static void Eproj_Earthqhake5(ushort k)  // 0x86C404
    {
        earthquake_timer = 10;
        earthquake_type = 5;
        BlueRingContactExplosion(k);
    }

    public static void BlueRingContactExplosion(ushort k)  // 0x86C410
    {
        int v1 = k >> 1;
        eproj_id[v1] = 0;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 3);
        QueueSfx3_Max6(0x13);
        sub_86C42E(k);
    }

    public static void sub_86C42E(ushort k)  // 0x86C42E
    {
        eproj_gfx_idx[k >> 1] = 0;
    }

    public static void EprojInit_MotherBrainBomb(ushort j)  // 0x86C482
    {
        *((byte*)eproj_x_subpos + j) = (byte)eproj_init_param_1;
        int v1 = j >> 1;
        eproj_y_vel[v1] = 256;
        eproj_x_vel[v1] = 224;
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + 12);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + 16);
        eproj_gfx_idx[v1] = 1024;
        eproj_E[v1] = 112;
        eproj_F[v1] = 0;
        ++enemy_ram7800[1].kraid.kraid_mouth_flags;
    }

    public static byte MotherBrainBomb_Bomb_CollDetect_DoubleRet(ushort k)  // 0x86C564
    {
        int v1 = k >> 1;
        Rect16U rect = new Rect16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1], w = (byte)eproj_radius[v1], h = (byte)(eproj_radius[v1] >> 8) };
        if (Eproj_CheckForBombCollisionWithRect(rect) == 0)
            return 0;
        --enemy_ram7800[1].kraid.kraid_mouth_flags;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_id[v1] = 0;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEnemyDrops(addr_kEnemyDef_EC3F, k, 0);
        return 1;
    }

    public static byte MoveMotherBrainBomb(ushort k, ushort a)  // 0x86C5C2
    {
        int v2 = k >> 1;
        eproj_y_vel[v2] += a;
        MoveEprojWithVelocity(k);
        if (!Sign16(eproj_x_pos[v2] - 240))
            eproj_x_vel[v2] = (ushort)-eproj_x_vel[v2];
        if (Sign16(eproj_y_pos[v2] - 208))
            return 0;
        eproj_y_pos[v2] = 208;
        eproj_x_vel[v2] = (ushort)(Sign16(eproj_x_vel[v2]) ? -eproj_E[v2] : eproj_E[v2]);
        eproj_y_vel[v2] = 0xfe00;
        return 1;
    }

    public static void sub_86C605(ushort j)  // 0x86C605
    {
        int v1 = j >> 1;
        eproj_E[v1] = 0;
        eproj_F[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_23 = 0;
        E->mbn_var_25 = 0;
        eproj_gfx_idx[v1] = 1024;
        E->mbn_var_24 = eproj_x_pos[v1] = (ushort)(E->@base.x_pos + 64);
        ushort x = (ushort)(samus_x_pos - E->mbn_var_24);
        E->mbn_var_26 = eproj_y_pos[v1] = (ushort)(E->@base.y_pos - 48);
        ushort y = (ushort)(samus_y_pos - E->mbn_var_26);
        int r18 = (byte)-(CalculateAngleFromXY(x, y) + 0x80);
        E->mbn_var_29 = (ushort)r18;
        E->mbn_var_27 = Math_MultBySin(0xC00, (ushort)r18);
        E->mbn_var_28 = Math_MultByCos(0xC00, (ushort)r18);
    }

    public static void EprojInit_MotherBrainDeathBeemFired(ushort j)  // 0x86C684
    {
        int v1 = j >> 1;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        eproj_x_pos[v1] = E->mbn_var_24;
        eproj_x_subpos[v1] = E->mbn_var_23;
        eproj_y_pos[v1] = E->mbn_var_26;
        eproj_y_subpos[v1] = E->mbn_var_25;
        eproj_x_vel[v1] = E->mbn_var_27;
        eproj_y_vel[v1] = E->mbn_var_28;
        MoveEprojWithVelocity(j);
        E->mbn_var_24 = eproj_x_pos[v1];
        E->mbn_var_23 = eproj_x_subpos[v1];
        E->mbn_var_26 = eproj_y_pos[v1];
        E->mbn_var_25 = eproj_y_subpos[v1];
        ushort r18 = (byte)((byte)E->mbn_var_29 + NextRandom());
        ushort rv = NextRandom();
        eproj_x_vel[v1] = Math_MultBySin((ushort)(rv & 0x700), r18);
        eproj_y_vel[v1] = Math_MultByCos((ushort)(random_number & 0x700), r18);
        MoveEprojWithVelocity(j);
        if (Sign16(eproj_y_pos[v1] - 34) || !Sign16(eproj_y_pos[v1] - 206) || Sign16(eproj_x_pos[v1] - 2) || !Sign16(eproj_x_pos[v1] - 238))
        {
            eproj_id[v1] = 0;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x1D);
            QueueSfx3_Max6(0x13);
            earthquake_timer = 10;
            earthquake_type = 5;
        }
        else
        {
            eproj_E[v1] = (ushort)(eproj_E[v1] + 1 & 3);
            eproj_F[v1] = 0;
            eproj_x_vel[v1] = 0;
            eproj_y_vel[v1] = 0;
        }
    }

    public static void SpawnMotherBrainDeathBeam(ushort x)  // 0x86C7FB
    {
        SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainDeathBeamFired, eproj_E[x >> 1]);
    }

    public static void EprojPreInstr_MotherBrainRainbowBeam(ushort k)  // 0x86C814
    {
        int v2 = k >> 1;
        eproj_x_pos[v2] = enemy_data[1].x_pos;
        eproj_y_pos[v2] = enemy_data[1].y_pos;
    }

    public static void EprojInit_MotherBrainRainbowBeam(ushort j)  // 0x86C80A
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        EprojPreInstr_MotherBrainRainbowBeam(j);
    }

    public static void EprojPreInstr_C84D(ushort k)  // 0x86C84D
    {
        int v1 = k >> 1;
        int v2 = (ushort)(4 * eproj_E[v1]) >> 1;
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + kEprojInit_MotherBrainsDrool[v2]);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + kEprojInit_MotherBrainsDrool[v2 + 1]);
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
    }

    public static void EprojInit_MotherBrainsDrool(ushort j)  // 0x86C843
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_E[v1] = eproj_init_param_1;
        EprojPreInstr_C84D(j);
    }

    public static void EprojInit_MotherBrainsDrool_Falling(ushort k)  // 0x86C886
    {
        int v1 = k >> 1;
        eproj_y_vel[v1] += 12;
        if (MoveEprojWithVelocityY(k) >= 0xD7)
        {
            eproj_y_pos[v1] -= 4;
            eproj_instr_list_ptr[v1] = addr_off_86C8E1;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static byte* EprojInstr_Add12ToY(ushort k, byte* epjp)  // 0x86C8D0
    {
        eproj_y_pos[k >> 1] += 12;
        return epjp;
    }

    public static void EprojPreInit_MotherBrainsDeathExplosion_0(ushort k)  // 0x86C914
    {
        int v2 = k >> 1;
        eproj_x_pos[v2] = (ushort)(enemy_data[0].x_pos + eproj_x_vel[v2]);
        eproj_y_pos[v2] = (ushort)(enemy_data[0].y_pos + eproj_y_vel[v2]);
    }

    public static void EprojInit_MotherBrainsDeathExplosion(ushort j)  // 0x86C8F5
    {
        int v1 = j >> 1;
        eproj_instr_list_ptr[v1] = off_86C929[eproj_init_param_1];
        eproj_instr_timers[v1] = 1;
        eproj_gfx_idx[v1] = 0;
        eproj_x_vel[v1] = eproj_spawn_pt->x;
        eproj_y_vel[v1] = eproj_spawn_pt->y;
        EprojPreInit_MotherBrainsDeathExplosion_0(j);
    }

    public static void EprojInit_MotherBrainsRainbowBeamExplosion(ushort j)  // 0x86C92F
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_x_vel[v1] = eproj_spawn_pt->x;
        eproj_x_pos[v1] = (ushort)(samus_x_pos + eproj_spawn_pt->x);
        eproj_y_vel[v1] = eproj_spawn_pt->y;
        eproj_y_pos[v1] = (ushort)(samus_y_pos + eproj_spawn_pt->y);
    }

    public static void EprojPreInstr_MotherBrainsRainbowBeamExplosion(ushort k)  // 0x86C94C
    {
        int v1 = k >> 1;
        eproj_x_pos[v1] = (ushort)(samus_x_pos + eproj_x_vel[v1]);
        eproj_y_pos[v1] = (ushort)(samus_y_pos + eproj_y_vel[v1]);
    }

    private static readonly ConstTable<short> kEprojInit_MotherBrainEscapeDoorParticles_X = Table<short>([
        0, -32, 0, -24, 0, -16, 0, -8, 0, 0, 0, 8, 0, 0x10, 0, 0x18,
    ], at: 0x86C992);
    private static readonly ConstTable<short> kEprojInit_MotherBrainEscapeDoorParticles_Xvel = Table<short>([
        0x500, -512, 0x500, -256, 0x500, -256, 0x500, -128, 0x500, -128, 0x500, 0x80, 0x500, -256, 0x500, 0x200,
    ], at: 0x86C9B2);
    public static void EprojInit_MotherBrainEscapeDoorParticles(ushort j)  // 0x86C961
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        int v2 = 4 * eproj_init_param_1 >> 1;
        eproj_x_pos[v1] = (ushort)(kEprojInit_MotherBrainEscapeDoorParticles_X[v2] + 16);
        eproj_y_pos[v1] = (ushort)(kEprojInit_MotherBrainEscapeDoorParticles_X[v2 + 1] + 128);
        eproj_x_vel[v1] = (ushort)kEprojInit_MotherBrainEscapeDoorParticles_Xvel[v2];
        eproj_y_vel[v1] = (ushort)kEprojInit_MotherBrainEscapeDoorParticles_Xvel[v2 + 1];
        eproj_E[v1] = 32;
    }

    public static void EprojPreInstr_MotherBrainsExplodedDoorParticles(ushort k)  // 0x86C9D2
    {
        int v1 = k >> 1;
        short v2 = (short)(abs16(eproj_x_vel[v1]) - 16);
        if (v2 < 0)
            v2 = 0;
        eproj_x_vel[v1] = (ushort)(Sign16(eproj_x_vel[v1]) ? -v2 : v2);
        eproj_y_vel[v1] += 32;
        MoveEprojWithVelocity(k);
        if ((--eproj_E[v1] & 0x8000) != 0)
        {
            eproj_id[v1] = 0;
            eproj_y_pos[v1] -= 4;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
        }
    }

    public static void EprojInit_MotherBrainPurpleBreathBig(ushort j)  // 0x86CA6A
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + 6);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + 16);
    }

    public static void EprojInit_MotherBrainPurpleBreathSmall(ushort j)  // 0x86CA83
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 0;
        eproj_x_pos[v1] = (ushort)(enemy_data[1].x_pos + 6);
        eproj_y_pos[v1] = (ushort)(enemy_data[1].y_pos + 16);
        enemy_ram7800[1].kraid.kraid_hurt_frame = 1;
    }

    public static byte* EprojInstr_MotherBrainPurpleBreathIsActive(ushort k, byte* epjp)  // 0x86CAEE
    {
        enemy_ram7800[1].kraid.kraid_hurt_frame = 0;
        return epjp;
    }

    public static void EprojPreInstr_TimeBombSetJapaneseText(ushort k)  // 0x86CAFA
    {
        int v1 = k >> 1;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_x_pos[v1] = 128;
        eproj_y_pos[v1] = 192;
    }

    public static void EprojInit_TimeBombSetJapaneseText(ushort j)  // 0x86CAF6
    {
        eproj_gfx_idx[j >> 1] = 0;
        EprojPreInstr_TimeBombSetJapaneseText(j);
    }

    public static void EprojInit_MotherBrainTubeFalling(ushort j)  // 0x86CBC9
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] = 3584;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        eproj_x_pos[v1] = eproj_spawn_pt->x;
        eproj_y_pos[v1] = eproj_spawn_pt->y;
        eproj_E[v1] = Low(Fn.MotherBrainTubeFallingFunc_GenerateExplosion);
    }

    public static void CallMotherBrainTubeFallingFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.MotherBrainTubeFallingFunc_GenerateExplosion: MotherBrainTubeFallingFunc_GenerateExplosion(k); return;
            case Fn.MotherBrainTubeFallingFunc_Falling: MotherBrainTubeFallingFunc_Falling(k); return;
            default: Unreachable(); break;
        }
    }

    public static void EprojPreInstr_MotherBrainTubeFalling(ushort k)  // 0x86CBE7
    {
        CallMotherBrainTubeFallingFunc((uint)(eproj_E[k >> 1] | 0x860000), k);
    }

    public static void MotherBrainTubeFallingFunc_GenerateExplosion(ushort k)  // 0x86CBEA
    {
        int v1 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = (ushort)(eproj_y_pos[v1] + 8) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
        eproj_E[v1] = Low(Fn.MotherBrainTubeFallingFunc_Falling);
        MotherBrainTubeFallingFunc_Falling(k);
    }

    public static void MotherBrainTubeFallingFunc_Falling(ushort k)  // 0x86CC08
    {
        short v2;
        int v1 = k >> 1;
        eproj_y_vel[v1] += 6;
        v2 = (short)MoveEprojWithVelocityY(k);
        if (!Sign16(v2 - 208))
        {
            eproj_id[v1] = 0;
            *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0xC);
        }
    }

    public static void EprojInit_MotherBrainGlassShatteringShard(ushort j)  // 0x86CDC5
    {
        ushort v1 = (ushort)(2 * NextRandom() & 0x1FE);
        int v2 = j >> 1;
        eproj_E[v2] = v1;
        int v3 = v1 >> 1;
        eproj_x_vel[v2] = (ushort)kSinCosTable8bit_Sext[v3 + 64];
        eproj_y_vel[v2] = (ushort)(4 * kSinCosTable8bit_Sext[v3]);
        eproj_instr_list_ptr[v2] = kEprojInit_MotherBrainGlassShatteringShard_InstrPtrs[(ushort)(v1 >> 4 & 0x1E) >> 1];
        eproj_gfx_idx[v2] = 1600;
        CalculatePlmBlockCoords(plm_id);
        int v4 = eproj_init_param_1 >> 1;
        eproj_x_pos[v2] = (ushort)(kEprojInit_MotherBrainGlassShatteringShard_X[v4] + 16 * plm_x_block);
        eproj_y_pos[v2] = (ushort)(kEprojInit_MotherBrainGlassShatteringShard_Y[v4] + 16 * plm_y_block);
        eproj_x_pos[v2] += (ushort)((NextRandom() & 0xF) - 8);
        eproj_y_pos[v2] += (ushort)((NextRandom() & 0xF) - 8);
    }

    public static void EprojInit_MotherBrainGlassShatteringSparkle(ushort j)  // 0x86CE6D
    {
        int v1 = eproj_init_param_1 >> 1;
        int v2 = j >> 1;
        eproj_x_pos[v2] = (ushort)(eproj_x_pos[v1] + (NextRandom() & 0x1F) - 16);
        eproj_y_pos[v2] = (ushort)(eproj_y_pos[v1] + (NextRandom() & 0x1F) - 16);
        eproj_gfx_idx[v2] = 1600;
    }

    public static void EprojPreInstr_MotherBrainGlassShatteringShard(ushort k)  // 0x86CE9B
    {
        int v1 = k >> 1;
        int amt = (short)eproj_x_vel[v1] << 8;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)amt);
        amt = (short)eproj_y_vel[v1] << 8;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
        ushort v6 = eproj_y_subpos[v1];
        if ((eproj_y_pos[v1] & 0xFF00) != 0)
            eproj_id[v1] = 0;
        else
        {
            eproj_y_vel[v1] += 32;
            if ((NextRandom() & 0x420) == 0)
                SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainGlassShatteringSparkle, k);
        }
    }

    public static void EprojInit_KiHunterAcidSpitCommon(ushort k, ushort j)  // 0x86CFBA
    {
        int v2 = j >> 1;
        eproj_y_vel[v2] = 0;
        eproj_y_pos[v2] = (ushort)(gEnemyData(k)->y_pos - 16);
        eproj_y_subpos[v2] = 0;
        eproj_x_subpos[v2] = 0;
    }

    public static void EprojInit_KiHunterAcidSpitLeft(ushort j)  // 0x86CF90
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = 0xfd00;
        eproj_x_pos[v2] = (ushort)(gEnemyData(cur_enemy_index)->x_pos - 22);
        EprojInit_KiHunterAcidSpitCommon(cur_enemy_index, j);
    }

    public static void EprojInit_KiHunterAcidSpitRight(ushort j)  // 0x86CFA6
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = 768;
        eproj_x_pos[v2] = (ushort)(gEnemyData(cur_enemy_index)->x_pos + 22);
        EprojInit_KiHunterAcidSpitCommon(cur_enemy_index, j);
    }

    public static void sub_86CFD5(ushort k)  // 0x86CFD5
    {
        int v1 = k >> 1;
        eproj_pre_instr[v1] = Low(Fn.sub_86CFF8);
        eproj_x_pos[v1] -= 19;
    }

    public static void sub_86CFE6(ushort k)  // 0x86CFE6
    {
        int v1 = k >> 1;
        eproj_pre_instr[v1] = Low(Fn.sub_86CFF8);
        eproj_x_pos[v1] += 19;
    }

    public static void sub_86CFF8(ushort k)  // 0x86CFF8
    {
        int v1 = k >> 1;
        if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            eproj_instr_list_ptr[v1] = addr_off_86CF56;
            eproj_instr_timers[v1] = 1;
        }
        else if ((EprojBlockCollisition_Horiz(k) & 1) != 0)
            eproj_x_vel[k >> 1] = 0;
        else
        {
            ushort v2 = (ushort)(eproj_y_vel[v1] + 16);
            eproj_y_vel[v1] = v2;
            if (!Sign16(v2 - 512))
                v2 = 512;
            eproj_y_vel[v1] = v2;
        }
    }

    public static void EprojInit_KagosBugs(ushort j)  // 0x86D088
    {
        int v2 = j >> 1;
        eproj_F[v2] = cur_enemy_index;
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_y_pos[v2] = v3->y_pos;
        ushort v4 = (ushort)((random_number & 7) + 1);
        eproj_G[v2] = v4;
        eproj_E[v2] = (ushort)(v4 + 4);
        eproj_pre_instr[v2] = Low(Fn.EprojPreInstr_KagosBugs);
    }

    public static void EprojPreInstr_KagosBugs_Func1(ushort k)  // 0x86D0B3
    {
        int v1 = k >> 1;
        ushort v2 = eproj_E[v1];
        if (v2 != 0)
        {
            ushort v3 = (ushort)(v2 - 1);
            eproj_E[v1] = v3;
            if (v3 == 0)
                QueueSfx2_Max6(0x6C);
        }
    }

    public static void EprojPreInstr_KagosBugs_Func2(ushort k)  // 0x86D1E4
    {
        int v1 = k >> 1;
        EnemyData* v2 = gEnemyData(eproj_F[v1]);
        ushort v3 = abs16((ushort)(v2->x_pos - eproj_x_pos[v1]));
        if (!Sign16(v3 - 23))
            eproj_properties[v1] |= 0x8000;
    }

    public static void EprojPreInstr_KagosBugs(ushort k)  // 0x86D0CA
    {
        EprojPreInstr_KagosBugs_Func1(k);
        EprojPreInstr_KagosBugs_Func2(k);
        int v1 = k >> 1;
        if (eproj_G[v1] != 0)
            --eproj_G[v1];
        else
        {
            eproj_instr_list_ptr[v1] = addr_word_86D052;
            eproj_instr_timers[v1] = 1;
            eproj_pre_instr[v1] = Low(Fn.nullsub_302);
        }
    }

    public static void EprojPreInstr_D0EC(ushort k)  // 0x86D0EC
    {
        ushort v2 = 0;
        bool v3 = false;
        EprojPreInstr_KagosBugs_Func1(k);
        EprojPreInstr_KagosBugs_Func2(k);
        if (EprojBlockCollisition_Horiz(k) != 0)
        {
            eproj_x_vel[k >> 1] = 0;
            goto LABEL_6;
        }
        if (EprojBlockCollisition_Vertical(k) == 0)
            goto end_1;
        LABEL_6:
        eproj_y_vel[k >> 1] = 256;
        LABEL_7:
        ;
        eproj_pre_instr[k >> 1] = Low(Fn.EprojPreInstr_D128);
        eproj_instr_list_ptr[k >> 1] = addr_word_86D04A;
        eproj_instr_timers[k >> 1] = 1;
        return;
        end_1:
        ;
        v2 = eproj_y_vel[k >> 1];
        v3 = (short)(word_86D082 + v2) < 0;
        eproj_y_vel[k >> 1] = (ushort)(word_86D082 + v2);
        if (!v3)
            goto LABEL_7;
    }

    public static void EprojPreInstr_D128(ushort v0)  // 0x86D128
    {
        EprojPreInstr_KagosBugs_Func1(v0);
        EprojPreInstr_KagosBugs_Func2(v0);
        if ((EprojBlockCollisition_Horiz(v0) & 1) != 0)
            eproj_x_vel[v0 >> 1] = 0;
        else if ((EprojBlockCollisition_Vertical(v0) & 1) != 0)
        {
            int v1 = v0 >> 1;
            eproj_pre_instr[v1] = Low(Fn.nullsub_302);
            eproj_instr_list_ptr[v1] = addr_word_86D03C;
            eproj_instr_timers[v1] = 1;
        }
        else
            eproj_y_vel[v0 >> 1] += word_86D082;
    }

    public static byte* EprojInstr_D15C(ushort k, byte* epjp)  // 0x86D15C
    {
        EprojPreInstr_KagosBugs_Func1(k);
        EprojPreInstr_KagosBugs_Func2(k);
        int v2 = k >> 1;
        ushort t = (ushort)((random_number & 0x300) + 2048);
        eproj_y_vel[v2] = (ushort)-t;
        EnemyData* v3 = gEnemyData(eproj_F[v2]);
        ushort t2 = (ushort)(v3->x_pos - eproj_x_pos[v2]);
        if ((short)(abs16(t2) - g_word_86D084) >= 0)
            t = (ushort)(Sign16(t2) ? -1 : 0);
        ushort v4 = g_word_86D086;
        if ((t & 0x100) != 0)
            v4 = (ushort)-v4;
        eproj_x_vel[v2] = v4;
        eproj_pre_instr[v2] = Low(Fn.EprojPreInstr_D0EC);
        return epjp;
    }

    public static byte* EprojInstr_D1B6(ushort k, byte* epjp)  // 0x86D1B6
    {
        int v1 = k >> 1;
        eproj_G[v1] = (ushort)((random_number & 0x1F) + 1);
        eproj_pre_instr[v1] = Low(Fn.EprojPreInstr_KagosBugs);
        return epjp;
    }

    public static byte* EprojInstr_D1C7(ushort k, byte* epjp)  // 0x86D1C7
    {
        eproj_gfx_idx[k >> 1] = 0;
        return epjp;
    }

    public static byte* EprojInstr_D1CE(ushort k, byte* epjp)  // 0x86D1CE
    {
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[k >> 1], y = eproj_y_pos[k >> 1] };
        SpawnEnemyDrops(addr_kEnemyDef_E7FF, k, 0);
        return epjp;
    }

    public static void EprojInit_MaridiaFloatersSpikes(ushort j)  // 0x86D23A
    {
        int v1 = j >> 1;
        eproj_x_subpos[v1] = 0;
        eproj_y_subpos[v1] = 0;
        eproj_x_vel[v1] = 0;
        eproj_y_vel[v1] = 0;
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v1] = v2->x_pos;
        eproj_y_pos[v1] = v2->y_pos;
        eproj_E[v1] = eproj_init_param_1;
    }

    public static void EprojPreInstr_MaridiaFloatersSpikes(ushort k)  // 0x86D263
    {
        int v1 = k >> 1;
        eproj_x_vel[v1] += (ushort)word_86D21A[eproj_E[v1]];
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0 || After(eproj_y_vel[v1] += (ushort)word_86D22A[eproj_E[v1]], EprojBlockCollisition_Vertical(k) & 1) != 0)
        {
            eproj_instr_list_ptr[v1] = addr_off_86D218;
            eproj_instr_timers[v1] = 1;
        }
    }

    public static void EprojInit_WreckedShipRobotLaserCommon(ushort k, ushort j)  // 0x86D35B
    {
        EnemyData* v2 = gEnemyData(k);
        int v3 = j >> 1;
        eproj_y_pos[v3] = (ushort)(v2->y_pos - 16);
        eproj_x_pos[v3] = (ushort)(v2->x_pos + (Sign16(eproj_x_vel[v3]) ? -4 : 4));
        eproj_y_subpos[v3] = 0;
        eproj_x_subpos[v3] = 0;
        if ((short)(v2->x_width + v2->x_pos - layer1_x_pos) >= 0 && (short)(v2->x_pos - v2->x_width - 257 - layer1_x_pos) < 0 && (short)(v2->y_height + v2->y_pos - layer1_y_pos) >= 0 && (short)(v2->y_pos - v2->y_height - 224) < 0)
            QueueSfx2_Max6(0x67);
    }

    public static void EprojInit_WreckedShipRobotLaserDown(ushort j)  // 0x86D30C
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = gEnemyData(cur_enemy_index)->ai_var_A;
        eproj_y_vel[v2] = 128;
        eproj_gfx_idx[v2] = 0;
        EprojInit_WreckedShipRobotLaserCommon(cur_enemy_index, j);
    }

    public static void EprojInit_WreckedShipRobotLaserHorizontal(ushort j)  // 0x86D32E
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = gEnemyData(cur_enemy_index)->ai_var_A;
        eproj_y_vel[v2] = 0;
        EprojInit_WreckedShipRobotLaserCommon(cur_enemy_index, j);
    }

    public static void EprojInit_WreckedShipRobotLaserUp(ushort j)  // 0x86D341
    {
        int v2 = j >> 1;
        eproj_x_vel[v2] = gEnemyData(cur_enemy_index)->ai_var_A;
        eproj_y_vel[v2] = 0xff80;
        EprojInit_WreckedShipRobotLaserCommon(cur_enemy_index, j);
    }

    public static void EprojPreInstr_WreckedShipRobotLaser(ushort k)  // 0x86D3BF
    {
        int v1 = k >> 1;
        eproj_gfx_idx[v1] = 0;
        if ((EprojBlockCollisition_Horiz(k) & 1) != 0 || (EprojBlockCollisition_Vertical(k) & 1) != 0)
            eproj_id[v1] = 0;
    }

    public static byte* EprojInstr_AssignNewN00bTubeShardVelocity(ushort k, byte* epjp)  // 0x86D5E1
    {
        NextRandom();
        int v2 = k >> 1;
        eproj_x_vel[v2] = *(ushort*)((byte*)Ptr(ref random_number) + 1);
        eproj_y_vel[v2] = 192;
        return epjp;
    }

    public static byte* EprojInstr_SetN00bTubeShardX(ushort k, byte* epjp)  // 0x86D5F2
    {
        int v2 = k >> 1;
        if ((nmi_frame_counter_word & 1) != 0)
        {
            eproj_x_pos[v2] = eproj_F[v2];
            eproj_spritemap_ptr[v2] = Word(epjp);
        }
        else
        {
            eproj_x_pos[v2] = (ushort)(128 - eproj_F[v2] + 128);
            eproj_spritemap_ptr[v2] = Word(epjp + 2);
        }
        eproj_instr_list_ptr[v2] = (ushort)((int)(epjp - RomBankBase(0x86)) + 4);
        eproj_instr_timers[v2] = 1;
        return null;
    }

    public static byte* EprojInstr_D62A(ushort k, byte* epjp)  // 0x86D62A
    {
        if ((nmi_frame_counter_word & 1) != 0)
            eproj_x_pos[k >> 1] = eproj_F[k >> 1];
        else
            eproj_x_pos[k >> 1] = 0xee00;
        int v2 = k >> 1;
        eproj_spritemap_ptr[v2] = Word(epjp);
        eproj_instr_list_ptr[v2] = (ushort)((int)(epjp - RomBankBase(0x86)) + 2);
        eproj_instr_timers[v2] = 1;
        return null;
    }

    public static byte* EprojInstr_SetXvelRandom(ushort k, byte* epjp)  // 0x86D69A
    {
        NextRandom();
        eproj_x_vel[k >> 1] = *(ushort*)((byte*)Ptr(ref random_number) + 1);
        return epjp;
    }

    public static void EprojInit_N00bTubeCrack(ushort j)  // 0x86D6A5
    {
        CalculatePlmBlockCoords(plm_id);
        int v1 = j >> 1;
        eproj_x_pos[v1] = (ushort)(16 * plm_x_block + 96);
        eproj_y_pos[v1] = (ushort)(16 * plm_y_block + 48);
    }

    public static void EprojInit_N00bTubeShards(ushort j)  // 0x86D6C9
    {
        CalculatePlmBlockCoords(plm_id);
        int v1 = eproj_init_param_1 >> 1;
        int v2 = j >> 1;
        eproj_F[v2] = (ushort)(kEprojInit_N00bTubeShards_X[v1] + 16 * plm_x_block + 96);
        eproj_E[v2] = 0;
        eproj_y_pos[v2] = (ushort)(kEprojInit_N00bTubeShards_Y[v1] + 16 * plm_y_block + 48);
        eproj_instr_list_ptr[v2] = kEprojInit_N00bTubeShards_InstrPtrs[v1];
        eproj_x_vel[v2] = (ushort)kEprojInit_N00bTubeShards_Xvel[v1];
        eproj_y_vel[v2] = (ushort)kEprojInit_N00bTubeShards_Yvel[v1];
    }

    public static void EprojInit_N00bTubeReleasedAirBubbles(ushort j)  // 0x86D774
    {
        CalculatePlmBlockCoords(plm_id);
        int v1 = eproj_init_param_1 >> 1;
        int v2 = j >> 1;
        eproj_F[v2] = (ushort)(kEprojInit_N00bTubeReleasedAirBubbles_X[v1] + 16 * plm_x_block);
        eproj_E[v2] = 0;
        eproj_y_pos[v2] = (ushort)(kEprojInit_N00bTubeReleasedAirBubbles_Y[v1] + 16 * plm_y_block);
        eproj_y_vel[v2] = 0xfb00;
    }

    public static void sub_86D7BF(ushort k)  // 0x86D7BF
    {
        int v1 = k >> 1;
        if (eproj_x_pos[v1] != 0xEE00)
            eproj_E[v1] = eproj_x_pos[v1];
        if ((nmi_frame_counter_word & 1) != 0)
            eproj_x_pos[v1] = 0xee00;
        else
            eproj_x_pos[v1] = eproj_E[v1];
    }

    public static void sub_86D7DE(ushort k)  // 0x86D7DE
    {
        int v1 = k >> 1;
        int amt = 0xc000;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
    }

    public static void EprojPreInstr_N00bTubeShards(ushort k)  // 0x86D7FD
    {
        int v1 = k >> 1;
        int amt = (short)eproj_x_vel[v1] << 8;
        AddToHiLo(&eproj_F[v1], &eproj_E[v1], (uint)amt);
        amt = (short)eproj_y_vel[v1] << 8;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)amt);
        Eproj_DeleteIfYposOutside(k);
    }

    public static void sub_86D83D(ushort k)  // 0x86D83D
    {
        int v2 = (eproj_x_vel[k >> 1] & 0x17E | 0x80) >> 1;
        int v6 = eproj_index >> 1;
        int amt = (short)(kSinCosTable8bit_Sext[v2 + 64] >> 2) << 8;
        AddToHiLo(&eproj_F[v6], &eproj_E[v6], (uint)amt);
        eproj_x_vel[v6] += 2;
        amt = (short)eproj_y_vel[v6] << 8;
        AddToHiLo(&eproj_y_pos[v6], &eproj_y_subpos[v6], (uint)amt);
        Eproj_DeleteIfYposOutside(eproj_index);
    }

    public static void sub_86D89F(ushort k)  // 0x86D89F
    {
        ushort v1 = (ushort)(eproj_x_vel[k >> 1] & 0x17E | 0x80);
        int v2 = v1 >> 1;
        int amt = (short)(kSinCosTable8bit_Sext[v2 + 64] >> 2) << 8;
        int v5 = eproj_index >> 1;
        AddToHiLo(&eproj_F[v5], &eproj_E[v5], (uint)amt);
        eproj_x_vel[v5] += 4;
        sub_86D8DF(eproj_index);
    }

    public static void sub_86D8DF(ushort k)  // 0x86D8DF
    {
        int v5 = k >> 1;
        int amt = (short)eproj_y_vel[v5] << 8;
        AddToHiLo(&eproj_y_pos[v5], &eproj_y_subpos[v5], (uint)amt);
        eproj_x_pos[v5] = eproj_F[v5];
    }

    public static void sub_86D992(ushort v0)  // 0x86D992
    {
        ushort v1 = eproj_init_param_1;
        int v2 = v0 >> 1;
        eproj_E[v2] = eproj_init_param_1;
        eproj_instr_list_ptr[v2] = off_86D96A[v1 >> 1];
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_x_subpos[v2] = v3->x_subpos;
        eproj_y_pos[v2] = v3->y_pos;
        eproj_y_subpos[v2] = v3->y_subpos;
        eproj_y_vel[v2] = 0xfe00;
        eproj_x_vel[v2] = 512;
        if (!Sign16(eproj_init_param_1 - 12))
        {
            eproj_y_vel[v2] = 0xfe80;
            eproj_x_vel[v2] = 384;
        }
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_MoveY1(ushort k)  // 0x86D9E6
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_MoveY2(ushort k)  // 0x86DA10
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_MoveX1(ushort k)  // 0x86DA3A
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_MoveX2(ushort k)  // 0x86DA64
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_0_MoveX1(ushort k)  // 0x86DA8E
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX1(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_2_MoveX2(ushort k)  // 0x86DA93
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX2(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_1_MoveY1(ushort k)  // 0x86DA98
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY1(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_4_MoveY2(ushort k)  // 0x86DA9D
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY2(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_6_MoveX1Y1(ushort k)  // 0x86DAA2
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX1(k);
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY1(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_8_MoveX1Y2(ushort k)  // 0x86DAAA
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX1(k);
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY2(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_7_MoveX2Y1(ushort k)  // 0x86DAB2
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX2(k);
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY1(k);
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes_9_MoveX2Y2(ushort k)  // 0x86DABA
    {
        EprojPreInstr_SpikeShootingPlantSpikes_MoveX2(k);
        EprojPreInstr_SpikeShootingPlantSpikes_MoveY2(k);
    }

    public static void EprojPreInstrHelper_SpikeShootingPlantSpikes_Func1(ushort k)  // 0x86DAC2
    {
        if (EprojPreInstrHelper_SpikeShootingPlantSpikes_Func2(k) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_SpikeShootingPlantSpikes(ushort k)
    {
        kEprojPreInstr_SpikeShootingPlantSpikes[Within(eproj_E[k >> 1] >> 1, kEprojPreInstr_SpikeShootingPlantSpikes.Length)](k);
        EprojPreInstrHelper_SpikeShootingPlantSpikes_Func1(k);
    }

    public static ushort EprojPreInstrHelper_SpikeShootingPlantSpikes_Func2(ushort k)  // 0x86DACE
    {
        int v1 = k >> 1;
        return (ushort)((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - eproj_x_pos[v1]) < 0 || (short)(eproj_y_pos[v1] - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - eproj_y_pos[v1]) < 0 ? 1 : 0);
    }

    public static void EprojInit_DBF2(ushort j)  // 0x86DB18
    {
        int v2 = j >> 1;
        eproj_instr_list_ptr[v2] = addr_word_86DB0C;
        eproj_E[v2] = Low(Fn.EprojPreInstr_DBF2_MoveX1);
        if (eproj_init_param_1 != 0)
            eproj_E[v2] = Low(Fn.EprojPreInstr_DBF2_MoveX2);
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_x_subpos[v2] = v3->x_subpos;
        eproj_y_pos[v2] = (ushort)(v3->y_pos + 2);
        eproj_y_subpos[v2] = v3->y_subpos;
        eproj_y_vel[v2] = 0xff00;
        eproj_x_vel[v2] = 256;
    }

    public static void EprojPreInstr_DBF2_Func1(ushort k)  // 0x86DBB6
    {
        if (EprojPreInstrHelper_DBF2_Func2(k) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static void EprojPreInstr_DBF2(ushort k)  // 0x86DB5B
    {
        CallEprojPreInstr((uint)(eproj_E[k >> 1] | 0x860000), k);
        EprojPreInstr_DBF2_Func1(k);
    }

    public static void EprojPreInstr_DBF2_MoveX1(ushort k)  // 0x86DB62
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
    }

    public static void EprojPreInstr_DBF2_MoveX2(ushort k)  // 0x86DB8C
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static ushort EprojPreInstrHelper_DBF2_Func2(ushort k)  // 0x86DBC2
    {
        int v1 = k >> 1;
        return (ushort)((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - eproj_x_pos[v1]) < 0 || (short)(eproj_y_pos[v1] - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - eproj_y_pos[v1]) < 0 ? 1 : 0);
    }

    public static byte* EprojInstr_DC5A(ushort k, byte* epjp)  // 0x86DC5A
    {
        eproj_properties[k >> 1] = 12288;
        return epjp;
    }

    public static byte* EprojInstr_SpawnEnemyDrops_0(ushort k, byte* epjp)  // 0x86DC61
    {
        int v2 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v2], y = eproj_y_pos[v2] };
        SpawnEnemyDrops(addr_kEnemyDef_DF7F, k, 0);
        return epjp;
    }

    public static byte* EprojInstr_SpawnSporesEproj(ushort k, byte* epjp)  // 0x86DC77
    {
        int v2 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v2], y = eproj_y_pos[v2] };
        SpawnEprojWithRoomGfx(addr_kEproj_Spores, 0);
        return epjp;
    }

    public static void EprojInit_Spores(ushort j)  // 0x86DC8D
    {
        int v2 = j >> 1;
        eproj_F[v2] = eproj_x_pos[v2] = eproj_spawn_pt->x;
        eproj_y_pos[v2] = eproj_spawn_pt->y;
        eproj_gfx_idx[v2] = 512;
    }

    public static void EprojInit_SporeSpawnStalk(ushort j)  // 0x86DCA3
    {
        int v1 = j >> 1;
        eproj_y_pos[v1] = (ushort)(enemy_data[0].y_pos + word_86DCB9[eproj_init_param_1]);
        eproj_x_pos[v1] = enemy_data[0].x_pos;
    }

    public static void EprojInit_SporeSpawners(ushort j)  // 0x86DCD4
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = (ushort)kEprojInit_SporeSpawners_X[eproj_init_param_1];
        eproj_y_pos[v1] = 520;
    }

    public static void EprojPreInstr_Spores(ushort k)  // 0x86DCEE
    {
        int v1 = k >> 1;
        ushort v2 = (byte)eproj_E[v1];
        ushort r18 = SignExtend8(kSporeMovementData[(byte)eproj_E[v1]]);
        if ((eproj_F[v1] & 0x80) != 0)
            r18 = (ushort)-r18;
        eproj_x_pos[v1] += r18;
        r18 = SignExtend8(kSporeMovementData[v2 + 1]);
        ushort v3 = (ushort)(r18 + eproj_y_pos[v1] + r18);
        eproj_y_pos[v1] = v3;
        if (!Sign16(v3 - 768))
            eproj_id[v1] = 0;
        eproj_E[v1] = (byte)((byte)eproj_E[v1] + 2);
    }

    public static void EprojPreInstr_SporeSpawners(ushort k)  // 0x86DD46
    {
        if (kraid_unk9000 == 0)
        {
            int v1 = k >> 1;
            if (eproj_F[v1] == 0)
            {
                eproj_instr_list_ptr[v1] = addr_word_86DC06;
                eproj_instr_timers[v1] = 1;
                eproj_F[v1] = (ushort)(NextRandom() & 0x1FF);
            }
            --eproj_F[v1];
        }
    }

    public static void EprojInit_NamiFuneFireball(ushort j)  // 0x86DED6
    {
        int v2 = j >> 1;
        eproj_instr_list_ptr[v2] = addr_word_86DE96;
        eproj_E[v2] = Low(Fn.EprojInit_NamiFuneFireball_MoveX1);
        if (eproj_init_param_1 != 0)
        {
            eproj_instr_list_ptr[v2] = addr_word_86DEA6;
            eproj_E[v2] = Low(Fn.EprojInit_NamiFuneFireball_MoveX2);
        }
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_x_subpos[v2] = v3->x_subpos;
        eproj_y_pos[v2] = v3->y_pos;
        eproj_y_subpos[v2] = v3->y_subpos;
        if ((v3->parameter_1 & 0xF) != 0)
            eproj_y_pos[v2] += 4;
        int v4 = (ushort)(4 * (byte)v3->parameter_2) >> 1;
        eproj_y_vel[v2] = word_86DEB6[v4];
        eproj_x_vel[v2] = word_86DEB6[v4 + 1];
    }

    public static void EprojInit_NamiFuneFireball_MoveX1(ushort k)  // 0x86DF40
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
    }

    public static void EprojInit_NamiFuneFireball_MoveX2(ushort k)  // 0x86DF6A
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static void CallNamiFuneFireballFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.EprojInit_NamiFuneFireball_MoveX1: EprojInit_NamiFuneFireball_MoveX1(k); return;
            case Fn.EprojInit_NamiFuneFireball_MoveX2: EprojInit_NamiFuneFireball_MoveX2(k); return;
            default: Unreachable(); break;
        }
    }

    public static void EprojPreInstr_NamiFuneFireball(ushort v0)  // 0x86DF39
    {
        CallNamiFuneFireballFunc((uint)(eproj_E[v0 >> 1] | 0x860000), v0);
        Eproj_NamiFuneFireball_After(v0);
    }

    public static void Eproj_NamiFuneFireball_After(ushort v0)  // 0x86DF94
    {
        if (EprojPreInstrHelper_DBF2_Func2(v0) != 0)
            eproj_id[v0 >> 1] = 0;
    }

    public static byte* EprojInstr_DFEA(ushort k, byte* epjp)  // 0x86DFEA
    {
        int v1 = k >> 1;
        *eproj_spawn_pt = new Point16U { x = eproj_x_pos[v1], y = eproj_y_pos[v1] };
        SpawnEnemyDrops(addr_kEnemyDef_E83F, k, 0);
        return epjp;
    }

    public static void EprojInit_LavaThrownByLavaman(ushort j)  // 0x86E000
    {
        int v2 = j >> 1;
        eproj_instr_list_ptr[v2] = addr_word_86DFD8;
        eproj_E[v2] = Low(Fn.Eproj_LavaThrownByLavaman_MoveX1);
        if (eproj_init_param_1 != 0)
        {
            eproj_instr_list_ptr[v2] = addr_word_86DFDE;
            eproj_E[v2] = Low(Fn.Eproj_LavaThrownByLavaman_MoveX2);
        }
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_x_subpos[v2] = v3->x_subpos;
        eproj_y_pos[v2] = (ushort)(v3->y_pos + 2);
        eproj_y_subpos[v2] = v3->y_subpos;
        eproj_y_vel[v2] = 0xfd00;
        eproj_x_vel[v2] = 768;
    }

    public static void CallLavamanFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Eproj_LavaThrownByLavaman_MoveX1: Eproj_LavaThrownByLavaman_MoveX1(k); return;
            case Fn.Eproj_LavaThrownByLavaman_MoveX2: Eproj_LavaThrownByLavaman_MoveX2(k); return;
            default: Unreachable(); break;
        }
    }

    public static void sub_86E049(ushort v0)  // 0x86E049
    {
        CallLavamanFunc((uint)(eproj_E[v0 >> 1] | 0x860000), v0);
        sub_86E0A4(v0);
    }

    public static void Eproj_LavaThrownByLavaman_MoveX1(ushort k)  // 0x86E050
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_y_vel[v1] << 8));
    }

    public static void Eproj_LavaThrownByLavaman_MoveX2(ushort k)  // 0x86E07A
    {
        int v1 = k >> 1;
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)((short)eproj_x_vel[v1] << 8));
    }

    public static void sub_86E0A4(ushort v0)  // 0x86E0A4
    {
        if (sub_86E0B0(v0) != 0)
            eproj_id[v0 >> 1] = 0;
    }

    public static ushort sub_86E0B0(ushort k)  // 0x86E0B0
    {
        int v1 = k >> 1;
        return (ushort)((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - eproj_x_pos[v1]) < 0 || (short)(eproj_y_pos[v1] - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - eproj_y_pos[v1]) < 0 ? 1 : 0);
    }

    public static void EprojInit_DustCloudOrExplosion(ushort v0)  // 0x86E468
    {
        int v1 = v0 >> 1;
        eproj_instr_list_ptr[v1] = off_86E42C[eproj_init_param_1];
        eproj_x_pos[v1] = eproj_spawn_pt->x;
        eproj_y_pos[v1] = eproj_spawn_pt->y;
    }

    public static void EprojInit_EyeDoorSmoke(ushort j)  // 0x86E4A6
    {
        int v1 = j >> 1;
        eproj_instr_list_ptr[v1] = off_86E42C[(byte)eproj_init_param_1];
        int v2 = 8 * (byte)(eproj_init_param_1 >> 8) >> 1;
        ushort x = (ushort)(word_86E47E[v2 + 2] + (word_86E47E[v2] & random_number));
        ushort y = (ushort)(word_86E47E[v2 + 3] + (word_86E47E[v2 + 1] & random_number >> 8));
        CalculatePlmBlockCoords(plm_id);
        eproj_x_pos[v1] = (ushort)(x + 8 * (2 * plm_x_block + 1));
        eproj_y_pos[v1] = (ushort)(y + 8 * (2 * plm_y_block + 1));
        NextRandom();
    }

    public static void EprojPreInstr_DustCloudOrExplosion(ushort k)  // 0x86E4FE
    {
        if (CheckIfEprojIsOffScreen(k) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static byte* EprojInstr_SetYVel(ushort k, byte* epjp)  // 0x86E533
    {
        eproj_y_vel[k >> 1] = Word(epjp);
        return epjp + 2;
    }

    public static void EprojInit_SpawnedGate_Common(ushort j, ushort v1)  // 0x86E5DD
    {
        ushort v2 = plm_id;
        CalculatePlmBlockCoords(plm_id);
        int v3 = j >> 1;
        eproj_E[v3] = plm_block_indices[v2 >> 1];
        eproj_x_pos[v3] = (ushort)(16 * plm_x_block);
        eproj_y_pos[v3] = (ushort)(v1 + 16 * plm_y_block);
    }

    public static void EprojInit_SpawnedShotGate(ushort j)  // 0x86E5D0
    {
        EprojInit_SpawnedGate_Common(j, 0);
    }

    public static void EprojInit_ClosedDownwardsShotGate(ushort j)  // 0x86E5D5
    {
        EprojInit_SpawnedGate_Common(j, 0x40);
    }

    public static void EprojInit_ClosedUpwardsShotGate(ushort j)  // 0x86E5DA
    {
        EprojInit_SpawnedGate_Common(j, 0xffc0);
    }

    public static void EprojPreInstr_E605(ushort k)  // 0x86E605
    {
        int v1 = k >> 1;
        ushort v2 = (ushort)(eproj_timers[v1] + abs16(eproj_y_vel[v1]));
        if (v2 >= 0x1000)
        {
            eproj_instr_timers[v1] = 1;
            ++eproj_instr_list_ptr[v1];
            ++eproj_instr_list_ptr[v1];
            v2 = 0;
        }
        eproj_timers[v1] = v2;
        eproj_y_subpos[v1] += (ushort)((byte)eproj_y_vel[v1] << 8);
        eproj_y_pos[v1] += (ushort)(sbyte)(byte)(eproj_y_vel[v1] >> 8);
    }

    public static void EprojInit_SaveStationElectricity(ushort j)  // 0x86E6AD
    {
        CalculatePlmBlockCoords(plm_id);
        int v1 = j >> 1;
        eproj_x_pos[v1] = (ushort)(16 * (plm_x_block + 1));
        eproj_y_pos[v1] = (ushort)(16 * (plm_y_block - 2));
    }

    public static ushort CheckIfEprojIsOffScreen(ushort k)  // 0x86E6E0
    {
        int v1 = k >> 1;
        if ((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) >= 0)
            if ((short)(eproj_x_pos[v1] - (layer1_x_pos + 256 + View.ReachRight)) < 0 && (short)(eproj_y_pos[v1] - layer1_y_pos) >= 0)
                if ((short)(eproj_y_pos[v1] - (layer1_y_pos + 256)) < 0)
                    return 0;
        return 1;
    }

    public static ushort Eproj_FuncE722(ushort k)  // 0x86E722
    {
        short v2;
        short v3;
        int v1 = k >> 1;
        v2 = (short)eproj_x_pos[v1];
        ushort result = 1;
        if (v2 >= 0)
            if (Sign16(v2 - 512))
            {
                v3 = (short)eproj_y_pos[v1];
                if (v3 >= 0)
                    if (Sign16(v3 - 512))
                        return 0;
            }
        return result;
    }

    public static void Eproj_FuncE73E_MoveXY(ushort k)  // 0x86E73E
    {
        int v1 = k >> 1;
        if ((g_word_7E97DC[v1] + 64 & 0x80) != 0)
            AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)-(eproj_x_vel[v1] << 16 | eproj_E[v1]));
        else
            AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)eproj_x_vel[v1] << 16 | eproj_E[v1]);
        if ((g_word_7E97DC[v1] + 128 & 0x80) != 0)
            AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)-(eproj_y_vel[v1] << 16 | eproj_F[v1]));
        else
            AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)eproj_y_vel[v1] << 16 | eproj_F[v1]);
    }

    public static void Eproj_AngleToSamus(ushort j, ushort r18, ushort r20)  // 0x86E7AB
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = r18;
        eproj_y_pos[v1] = r20;
        ushort v2 = (byte)(64 - CalculateAngleFromXY((ushort)(samus_x_pos - eproj_x_pos[v1]), (ushort)(samus_y_pos - eproj_y_pos[v1])));
        g_word_7E97DC[v1] = v2;
        Point32 pt = ConvertAngleToXy(v2, eproj_init_param_1);
        eproj_x_vel[v1] = (ushort)(pt.x >> 16);
        eproj_E[v1] = (ushort)pt.x;
        eproj_y_vel[v1] = (ushort)(pt.y >> 16);
        eproj_F[v1] = (ushort)pt.y;
    }

    public static void EprojInit_BotwoonsBody(ushort j)  // 0x86EA31
    {
        int v1 = j >> 1;
        eproj_x_pos[v1] = enemy_data[0].x_pos;
        eproj_y_pos[v1] = enemy_data[0].y_pos;
        eproj_y_vel[v1] = 0;
        ushort v2 = (ushort)(enemy_data[0].ai_var_A != 0 ? 16 : 48);
        ushort v3 = kEprojInit_BotwoonsBody_InstrLists[v2 >> 1];
        eproj_instr_list_ptr[v1] = v3;
        eproj_F[v1] = v3;
        eproj_E[v1] = v2;
        eproj_x_vel[v1] = Low(Fn.Eproj_BotwoonsBody_Main);
        ExtraEnemyRam7800* Ex = gExtraEnemyRam7800(enemy_data[0].ai_var_A);
        Ex->kraid.kraid_next = j;
        eproj_flags[v1] = 2;
        Ex->kraid.kraid_healths_4ths[0] = 1;
    }

    public static void CallBotwoonEprojFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Eproj_BotwoonsBody_Main: Eproj_BotwoonsBody_Main(k); return;
            case Fn.Eproj_BotwonsBodyFunction_Dying: Eproj_BotwonsBodyFunction_Dying(k); return;
            case Fn.Eproj_BotwonsBodyFunction_Dying2: Eproj_BotwonsBodyFunction_Dying2(k); return;
            case Fn.Eproj_BotwonsBodyFunction_DyingFalling: Eproj_BotwonsBodyFunction_DyingFalling(k); return;
            case Fn.nullsub_101: return;
            default: Unreachable(); break;
        }
    }

    public static void EprojPreInstr_BotwoonsBody(ushort k)  // 0x86EA80
    {
        if (*(ushort*)&extra_enemy_ram8000[0].pad[32] != 0)
        {
            int v1 = k >> 1;
            if (eproj_x_vel[v1] == Low(Fn.Eproj_BotwoonsBody_Main))
                eproj_x_vel[v1] = Low(Fn.Eproj_BotwonsBodyFunction_Dying);
        }
        CallBotwoonEprojFunc((uint)(eproj_x_vel[k >> 1] | 0x860000), k);
    }

    public static void Eproj_BotwoonsBody_Main(ushort k)  // 0x86EA98
    {
        int v1 = k >> 1;
        ushort v2 = kEprojInit_BotwoonsBody_InstrLists[eproj_E[v1] >> 1];
        if (v2 != eproj_F[v1])
        {
            eproj_instr_list_ptr[v1] = v2;
            eproj_F[v1] = v2;
            eproj_instr_timers[v1] = 1;
        }
        Eproj_BotwoonsBodyHurtFlashHandling1(k);
    }

    public static void Eproj_BotwoonsBodyHurtFlashHandling1(ushort k)  // 0x86EAB4
    {
        int v1 = k >> 1;
        eproj_gfx_idx[v1] |= 0xE00;
        if (enemy_data[0].flash_timer != 0)
            if ((random_enemy_counter & 2) != 0)
                eproj_gfx_idx[v1] &= 0xF1FF;
    }

    public static void Eproj_BotwoonsBodyHurtFlashHandling2(ushort j)  // 0x86EAD4
    {
        int v1 = j >> 1;
        eproj_gfx_idx[v1] |= 0xE00;
        if (enemy_data[0].flash_timer != 0)
            if ((random_enemy_counter & 2) != 0)
                eproj_gfx_idx[v1] &= 0xF1FF;
    }

    public static void Eproj_BotwonsBodyFunction_Dying(ushort v0)  // 0x86EAF4
    {
        int v1 = v0 >> 1;
        eproj_E[v1] = (ushort)(4 * v0 + 96);
        eproj_x_vel[v1] = 0xEB04;
        Eproj_BotwonsBodyFunction_Dying2(v0);
    }

    public static void Eproj_BotwonsBodyFunction_Dying2(ushort v0)  // 0x86EB04
    {
        int v1 = v0 >> 1;
        if (!Sign16(++eproj_E[v1] - 256))
            eproj_x_vel[v1] = Low(Fn.Eproj_BotwonsBodyFunction_DyingFalling);
        eproj_instr_timers[v1] = 0;
        Eproj_BotwoonsBodyHurtFlashHandling1(v0);
    }

    public static void Eproj_BotwonsBodyFunction_DyingFalling(ushort v0)  // 0x86EB1F
    {
        int v1 = v0 >> 1;
        int v3 = 8 * ((eproj_y_vel[v1] & 0xFF00) >> 8) >> 1;
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], kCommonEnemySpeeds_Quadratic32[v3 >> 1]);
        if (Sign16(eproj_y_pos[v1] - 200))
        {
            int v7 = v0 >> 1;
            eproj_y_vel[v7] += 192;
            eproj_instr_timers[v7] = 0;
            Eproj_BotwoonsBodyHurtFlashHandling2(v0);
        }
        else
        {
            eproj_y_pos[v1] = 200;
            eproj_x_vel[v1] = Low(Fn.nullsub_101);
            eproj_instr_list_ptr[v1] = addr_word_86E208;
            eproj_gfx_idx[v1] = 2560;
            eproj_instr_timers[v1] = 1;
            QueueSmallExplosionSfx();
            if (v0 == 10)
                *(ushort*)&extra_enemy_ram8800[0].pad[62] = 1;
        }
    }

    public static void QueueSmallExplosionSfx()  // 0x86EB94
    {
        QueueSfx2_Max6(0x24);
    }

    public static void EprojInit_BotwoonsSpit(ushort j)  // 0x86EBC6
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = v1->x_pos;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_instr_list_ptr[v2] = addr_word_86EBAE;
        g_word_7E97DC[v2] = eproj_init_param_3;
        Point32 pt = ConvertAngleToXy(eproj_init_param_3, eproj_init_param_1);
        eproj_x_vel[v2] = (ushort)(pt.x >> 16);
        eproj_E[v2] = (ushort)pt.x;
        eproj_y_vel[v2] = (ushort)(pt.y >> 16);
        eproj_F[v2] = (ushort)pt.y;
    }

    public static void EprojPreInstr_BotwoonsSpit(ushort k)  // 0x86EC05
    {
        Eproj_FuncE73E_MoveXY(k);
        sub_86EC0C(k);
    }

    public static void sub_86EC0C(ushort k)  // 0x86EC0C
    {
        if (sub_86EC18(k) != 0)
            eproj_id[k >> 1] = 0;
    }

    public static ushort sub_86EC18(ushort k)  // 0x86EC18
    {
        int v1 = k >> 1;
        return (ushort)((short)(eproj_x_pos[v1] - layer1_x_pos + View.ReachLeft) < 0 || (short)(layer1_x_pos + 256 + View.ReachRight - eproj_x_pos[v1]) < 0 || (short)(eproj_y_pos[v1] - layer1_y_pos) < 0 || (short)(layer1_y_pos + 256 - eproj_y_pos[v1]) < 0 ? 1 : 0);
    }

    public static void EprojInit_YappingMawsBody(ushort j)  // 0x86EC62
    {
        EnemyData* v2 = gEnemyData(cur_enemy_index);
        int v3 = j >> 1;
        eproj_x_pos[v3] = v2->x_pos;
        eproj_y_pos[v3] = v2->y_pos;
        eproj_instr_list_ptr[v3] = addr_word_86EC5C;
        if (v2->parameter_2 == 0)
            eproj_instr_list_ptr[v3] = addr_word_86EC56;
        *(ushort*)&extra_enemy_ram8800[0].pad[(ushort)(cur_enemy_index + 2 * *(ushort*)&extra_enemy_ram8800[0].pad[cur_enemy_index + 8])] = j;
    }

    public static byte* EprojInstr_ECE3(ushort k, byte* epjp)  // 0x86ECE3
    {
        int v2 = k >> 1;
        ushort x = (ushort)(eproj_x_pos[v2] + (NextRandom() & 0x3F) - 32);
        ushort y = (ushort)(eproj_y_pos[v2] + ((ushort)(random_number & 0x3F00) >> 8) - 32);
        CreateSpriteAtPos(x, y, Word(epjp), 0);
        return epjp + 2;
    }

    public static byte* EprojInstr_ED17(ushort k, byte* epjp)  // 0x86ED17
    {
        int v2 = k >> 1;
        ushort x = (ushort)(eproj_x_pos[v2] + (NextRandom() & 0x1F) - 16);
        ushort y = (ushort)(eproj_y_pos[v2] + ((ushort)(random_number & 0x1F00) >> 8) - 16);
        CreateSpriteAtPos(x, y, Word(epjp), 0);
        return epjp + 2;
    }

    public static byte* EprojInstr_QueueSfx2_9(ushort k, byte* epjp)  // 0x86EE8B
    {
        QueueSfx2_Max1(Code(0x86EE8D, 9));
        return epjp;
    }

    public static byte* EprojInstr_QueueSfx2_24(ushort k, byte* epjp)  // 0x86EE97
    {
        QueueSfx2_Max1(0x24);
        return epjp;
    }

    public static byte* EprojInstr_QueueSfx2_B(ushort k, byte* epjp)  // 0x86EEA3
    {
        QueueSfx2_Max1(Code(0x86EEA5, 0xB));
        return epjp;
    }

    public static byte* EprojInstr_EEAF(ushort k, byte* epjp)  // 0x86EEAF
    {
        ushort v2 = RandomDropRoutine(k);
        if (k != 0 && Sign16(v2 - 6))
        {
            ushort v3 = (ushort)(2 * v2);
            int v4 = k >> 1;
            eproj_E[v4] = v3;
            eproj_instr_list_ptr[v4] = off_86EF04[v3 >> 1];
            eproj_instr_timers[v4] = 1;
            eproj_F[v4] = 400;
            eproj_pre_instr[v4] = Low(Fn.EprojPreInstr_Pickup);
            eproj_properties[v4] &= 0xbfff;
            return (byte*)(nuint)(eproj_instr_list_ptr[v4]);
        }
        else
        {
            int v6 = k >> 1;
            eproj_instr_timers[v6] = 1;
            eproj_properties[v6] = 12288;
            eproj_pre_instr[v6] = Low(Fn.EprojPreInstr_Empty);
            eproj_instr_list_ptr[v6] = 0xECA3;
            return (byte*)(nuint)(0xECA3);
        }
    }

    public static byte* EprojInstr_HandleRespawningEnemy(ushort k, byte* epjp)  // 0x86EF10
    {
        if ((short)eproj_killed_enemy_index[k >> 1] <= -2)
            RespawnEnemy((ushort)(eproj_killed_enemy_index[k >> 1] & 0x7fff));
        return epjp;
    }

    public static void EprojInit_F337(ushort j)  // 0x86EF29
    {
        int v2 = j >> 1;
        eproj_x_pos[v2] = eproj_spawn_pt->x;
        eproj_y_pos[v2] = eproj_spawn_pt->y;
        eproj_gfx_idx[v2] = 0;
        eproj_enemy_header_ptr[v2] = eproj_spawn_varE24;
        ushort v3 = RandomDropRoutine(j);
        if (v3 != 0 && Sign16(v3 - 6))
        {
            ushort v4 = (ushort)(2 * v3);
            eproj_E[v2] = v4;
            eproj_instr_list_ptr[v2] = off_86EF04[v4 >> 1];
            eproj_instr_timers[v2] = 1;
            eproj_F[v2] = 400;
            eproj_killed_enemy_index[j >> 1] = 0xffff;
        }
        else
        {
            int v5 = j >> 1;
            eproj_instr_list_ptr[v5] = addr_word_86ECA3;
            eproj_instr_timers[v5] = 1;
            eproj_properties[v5] = 12288;
            eproj_pre_instr[v5] = Low(Fn.EprojPreInstr_Empty);
        }
    }

    public static void EprojInit_EnemyDeathExplosion(ushort j)  // 0x86EF89
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        int v2 = j >> 1;
        eproj_x_pos[v2] = v1->x_pos;
        eproj_y_pos[v2] = v1->y_pos;
        eproj_killed_enemy_index[v2] = cur_enemy_index;
        if ((v1->properties & 0x4000) != 0)
            eproj_killed_enemy_index[v2] = (ushort)(cur_enemy_index | 0x8000);
        eproj_enemy_header_ptr[v2] = v1->enemy_ptr;
        eproj_gfx_idx[v2] = 0;
        eproj_instr_list_ptr[v2] = off_86EFD5[eproj_init_param_1];
        eproj_instr_timers[v2] = 1;
    }

    public static void EprojPreInstr_Pickup(ushort k)
    {
        int v1 = 0;
        ushort v2 = 0;
        ushort v3 = 0;
        int v4 = 0;
        int v5 = 0;
        ushort varE20 = 0;
        ushort varE22 = 0;
        ushort v6 = 0;
        bool v7 = false;
        ushort v8 = 0;
        ushort v9 = 0;
        ushort v10 = 0;
        int v11 = 0;
        v1 = k >> 1;
        if (--eproj_F[v1] == 0)
            goto LABEL_7;
        if (CallSomeSamusCode(0xD) == 0)
            goto end_4;
        if (!Sign16(eproj_F[v1] - 384))
            goto end_3;
        v2 = abs16((ushort)(eproj_x_pos[v1] - grapple_beam_end_x_pos));
        if (!Sign16(v2 - 16))
            goto end_2;
        v3 = abs16((ushort)(eproj_y_pos[v1] - grapple_beam_end_y_pos));
        if (!Sign16(v3 - 16))
            goto end_1;
        off_86F0AD[Within(eproj_E[v1] >> 1, off_86F0AD.Length)]();
        LABEL_7:
        ;
        v4 = k >> 1;
        eproj_instr_list_ptr[v4] = addr_word_86ECA3;
        eproj_instr_timers[v4] = 1;
        eproj_properties[v4] = 12288;
        eproj_pre_instr[v4] = Low(Fn.EprojPreInstr_Empty);
        return;
        end_1:
        ;
        end_2:
        ;
        end_3:
        ;
        end_4:
        ;
        v5 = k >> 1;
        varE20 = (byte)eproj_radius[v5];
        varE22 = (byte)(eproj_radius[v5] >> 8);
        v6 = abs16((ushort)(samus_x_pos - eproj_x_pos[v5]));
        v7 = v6 < samus_x_radius;
        v8 = (ushort)(v6 - samus_x_radius);
        if (v7 || v8 < varE20)
        {
            v9 = abs16((ushort)(samus_y_pos - eproj_y_pos[v5]));
            v7 = v9 < samus_y_radius;
            v10 = (ushort)(v9 - samus_y_radius);
            if (v7 || v10 < varE22)
            {
                off_86F0AD[Within(eproj_E[v5] >> 1, off_86F0AD.Length)]();
                v11 = k >> 1;
                eproj_instr_list_ptr[v11] = addr_word_86ECA3;
                eproj_instr_timers[v11] = 1;
                eproj_properties[v11] = 12288;
                eproj_pre_instr[v11] = Low(Fn.EprojPreInstr_Empty);
            }
        }
    }

    public static void Eproj_Pickup_SmallHealth()  // 0x86F0BB
    {
        Samus_RestoreHealth(Code(0x86F0BB, 5));
        QueueSfx2_Max1(1);
    }

    public static void Eproj_Pickup_BigHealth()  // 0x86F0CA
    {
        Samus_RestoreHealth(Code(0x86F0CA, 0x14));
        QueueSfx2_Max1(2);
    }

    public static void Eproj_Pickup_PowerBombs()  // 0x86F0D9
    {
        Samus_RestorePowerBombs(Code(0x86F0D9, 1));
        QueueSfx2_Max1(5);
    }

    public static void Eproj_Pickup_Missiles()  // 0x86F0E8
    {
        Samus_RestoreMissiles(Code(0x86F0E8, 2));
        QueueSfx2_Max1(3);
    }

    public static void Eproj_Pickup_SuperMissiles()  // 0x86F0F7
    {
        Samus_RestoreSuperMissiles(Code(0x86F0F7, 1));
        QueueSfx2_Max1(4);
    }

    public static ushort RandomDropRoutine(ushort k)  // 0x86F106
    {
        sbyte v9 = 0;
        byte r18 = 0;
        byte r22 = 0;
        byte r20 = 0;
        ushort r24 = 0;
        int v1 = 0;
        ushort varE28 = 0;
        ushort v2 = 0;
        byte Random = 0;
        ushort v5 = 0;
        byte* v7 = null;
        int i = 0;
        byte* v10 = null;
        ushort RegWord = 0;
        int divved = 0;
        ushort v12 = 0;
        ushort v13 = 0;
        byte* v14 = null;
        v1 = k >> 1;
        varE28 = eproj_enemy_header_ptr[v1];
        if (varE28 == 0)
            goto LABEL_30;
        v2 = get_EnemyDef_A2(varE28)->item_drop_chances_ptr;
        if (v2 == 0)
            goto LABEL_30;
        do
            Random = (byte)NextRandom();
        while (Random == 0);
        r20 = 255;
        r24 = 0;
        v5 = 1;
        if ((ushort)(samus_reserve_health + samus_health) >= 0x1E)
        {
            if ((ushort)(samus_reserve_health + samus_health) < 0x32)
                goto LABEL_7;
            v5 = 0;
        }
        health_drop_bias_flag = v5;
        LABEL_7:
        ;
        v7 = RomPtr(0xB4, v2);
        if ((byte)health_drop_bias_flag != 0)
        {
            r18 = (byte)(v7[1] + *v7);
            r22 = 3;
        }
        else
        {
            r18 = v7[3];
            r22 = 8;
            if (samus_health != samus_max_health || samus_reserve_health != samus_max_reserve_health)
            {
                r18 = (byte)(v7[1] + *v7 + r18);
                r22 = (byte)(r22 | 3);
            }
            if (samus_missiles != samus_max_missiles)
            {
                r18 = (byte)(v7[2] + r18);
                r22 = (byte)(r22 | 4);
            }
            if (samus_super_missiles != samus_max_super_missiles)
            {
                r20 = (byte)(r20 - v7[4]);
                r22 = (byte)(r22 | 0x10);
            }
            if (samus_power_bombs != samus_max_power_bombs)
            {
                r20 = (byte)(r20 - v7[5]);
                r22 = (byte)(r22 | 0x20);
            }
        }
        for (i = 0; i != 4; ++i)
        {
            if (r18 == 0)
            {
                r22 = (byte)(r22 >> 4);
                v2 += 4;
                i = 4;
                goto LABEL_26;
            }
            v9 = (sbyte)(r22 & 1);
            r22 = (byte)(r22 >> 1);
            if (v9 != 0)
            {
                v10 = RomPtr(0xB4, v2);
                RegWord = Mult8x8(r20, *v10);
                divved = SnesDivide(RegWord, r18);
                v12 = r24;
                v13 = (ushort)(divved + v12);
                if (v13 >= Random)
                    return byte_86F25E[i];
                r24 = v13;
            }
            ++v2;
        }
        again_1:
        ;
        LABEL_26:
        v9 = (sbyte)(r22 & 1);
        r22 = (byte)(r22 >> 1);
        if (v9 != 0)
        {
            v14 = RomPtr(0xB4, v2);
            if ((ushort)(r24 + *v14) >= Random)
                return byte_86F25E[i];
            r24 += *v14;
        }
        ++v2;
        ++i;
        ;
        if (i != 6)
            goto again_1;
        ;
        LABEL_30:
        i = 3;
        return byte_86F25E[i];
    }

    public static void RespawnEnemy(ushort v0)  // 0x86F264
    {
        cur_enemy_index = v0;
        byte* v1 = RomPtr(0xA1, (ushort)(room_enemy_population_ptr + (v0 >> 2)));
        EnemyData* E = gEnemyData(v0);
        E->enemy_ptr = Word(v1);
        E->x_pos = Word(v1 + 2);
        E->y_pos = Word(v1 + 4);
        E->current_instruction = Word(v1 + 6);
        E->properties = Word(v1 + 8);
        E->extra_properties = Word(v1 + 10);
        E->parameter_1 = Word(v1 + 12);
        E->parameter_2 = Word(v1 + 14);
        EnemySpawnData* ESD = gEnemySpawnData(v0);
        E->palette_index = ESD->palette_index;
        E->vram_tiles_index = ESD->vram_tiles_index;
        E->frozen_timer = 0;
        E->flash_timer = 0;
        E->invincibility_timer = 0;
        E->timer = 0;
        E->frame_counter = 0;
        E->ai_var_A = 0;
        E->ai_var_B = 0;
        E->ai_var_C = 0;
        E->ai_var_D = 0;
        E->ai_var_E = 0;
        E->ai_preinstr = 0;
        E->instruction_timer = 1;
        EnemyDef* Edef = get_EnemyDef_A2(E->enemy_ptr);
        E->x_width = Edef->x_radius;
        E->y_height = Edef->y_radius;
        E->health = Edef->health;
        E->layer = Edef->layer;
        *(ushort*)&E->bank = *(ushort*)&Edef->bank;
        CallEnemyAi((uint)(Edef->bank << 16 | Edef->ai_init));
    }

    private static readonly ConstTable<ushort> word_86F3D4 = Table<ushort>([
        0xffff, 0xb800, 0xffff, 0xc000, 0xffff, 0xe000, 0xffff, 0xff00, 0, 0x100, 0, 0x2000, 0, 0x4000,
    ], at: 0x86F3D4);
    public static void EprojInit_Sparks(ushort j)  // 0x86F391
    {
        int v2 = j >> 1;
        eproj_instr_list_ptr[v2] = addr_kEnemyDef_F353;
        EnemyData* v3 = gEnemyData(cur_enemy_index);
        eproj_x_pos[v2] = v3->x_pos;
        eproj_x_subpos[v2] = v3->x_subpos;
        eproj_y_pos[v2] = (ushort)(v3->y_pos + 8);
        eproj_y_subpos[v2] = v3->y_subpos;
        eproj_x_vel[v2] = 0;
        eproj_y_vel[v2] = 0;
        ushort v4 = (ushort)((NextRandom() & 0x1C) >> 1);
        eproj_F[v2] = g_word_86F3D4[v4 + 0];
        eproj_E[v2] = g_word_86F3D4[v4 + 1];
    }

    public static void EprojPreInstr_Sparks(ushort k)  // 0x86F3F0
    {
        int v1 = k >> 1;
        if ((eproj_y_vel[v1] & 0x8000) == 0)
        {
            if ((EprojBlockCollisition_Vertical(k) & 1) != 0)
            {
                eproj_instr_list_ptr[v1] = 0xF363;
                eproj_instr_timers[v1] = 1;
                eproj_F[v1] = (ushort)(eproj_F[v1] * 2 + (eproj_E[v1] >> 15));
                eproj_E[v1] *= 2;
                eproj_F[v1] = (ushort)(eproj_F[v1] * 2 + (eproj_E[v1] >> 15));
                eproj_E[v1] *= 2;
                eproj_x_vel[v1] = 0x8000;
                eproj_y_vel[v1] = 0xffff;
                eproj_y_pos[v1] -= 2;
                return;
            }
            ushort v2 = eproj_x_vel[v1];
            eproj_x_vel[v1] = (ushort)(v2 + 0x4000);
            ushort v3 = (ushort)((__CFADD__uint16(v2, 0x4000) ? 1 : 0) + eproj_y_vel[v1]);
            if (v3 < 4)
                eproj_y_vel[v1] = v3;
        }
        AddToHiLo(&eproj_y_pos[v1], &eproj_y_subpos[v1], (uint)eproj_y_vel[v1] << 16 | eproj_x_vel[v1]);
        AddToHiLo(&eproj_x_pos[v1], &eproj_x_subpos[v1], (uint)eproj_F[v1] << 16 | eproj_E[v1]);
        if ((nmi_frame_counter_byte & 3) == 0)
            CreateSpriteAtPos(eproj_x_pos[v1], eproj_y_pos[v1], 48, eproj_gfx_idx[v1]);
    }

    public static void CallEprojInit(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.Eproj_Init_0x8aaf: Eproj_Init_0x8aaf(j); return;
            case Fn.Eproj_Init_0x8bc2_SkreeDownRight: Eproj_Init_0x8bc2_SkreeDownRight(j); return;
            case Fn.Eproj_Init_0x8bd0_SkreeUpRight: Eproj_Init_0x8bd0_SkreeUpRight(j); return;
            case Fn.Eproj_Init_0x8bde_SkreeDownLeft: Eproj_Init_0x8bde_SkreeDownLeft(j); return;
            case Fn.Eproj_Init_0x8bec_SkreeUpLeft: Eproj_Init_0x8bec_SkreeUpLeft(j); return;
            case Fn.EprojInit_DraygonsGunk: EprojInit_DraygonsGunk(j); return;
            case Fn.EprojInit_DraygonsWallTurretProjs: EprojInit_DraygonsWallTurretProjs(j); return;
            case Fn.EprojInit_CrocomireProjectile: EprojInit_CrocomireProjectile(j); return;
            case Fn.EprojInit_CrocomireSpikeWallPieces: EprojInit_CrocomireSpikeWallPieces(j); return;
            case Fn.EprojInit_CrocomireBridgeCrumbling: EprojInit_CrocomireBridgeCrumbling(j); return;
            case Fn.EprojInit_9634: EprojInit_9634(j); return;
            case Fn.EprojInit_9642_RidleysFireball: EprojInit_9642_RidleysFireball(j); return;
            case Fn.EprojInit_9660_FireballExplosion: EprojInit_9660_FireballExplosion(j); return;
            case Fn.EprojInit_9688: EprojInit_9688(j); return;
            case Fn.EprojInit_9696: EprojInit_9696(j); return;
            case Fn.EprojInit_966C: EprojInit_966C(j); return;
            case Fn.EprojInit_967A: EprojInit_967A(j); return;
            case Fn.EprojInit_9734_CeresFallingDebris: EprojInit_9734_CeresFallingDebris(j); return;
            case Fn.EprojInit_PhantoonDestroyableFireballs: EprojInit_PhantoonDestroyableFireballs(j); return;
            case Fn.EprojInit_PhantoonStartingFireballs: EprojInit_PhantoonStartingFireballs(j); return;
            case Fn.EprojInit_RocksKraidSpits: EprojInit_RocksKraidSpits(j); return;
            case Fn.EprojInit_RocksFallingKraidCeiling: EprojInit_RocksFallingKraidCeiling(j); return;
            case Fn.EprojInit_RocksWhenKraidRises: EprojInit_RocksWhenKraidRises(j); return;
            case Fn.EprojInit_MiniKraidSpit: EprojInit_MiniKraidSpit(j); return;
            case Fn.EprojInit_MiniKraidSpikesLeft: EprojInit_MiniKraidSpikesLeft(j); return;
            case Fn.EprojInit_MiniKraidSpikesRight: EprojInit_MiniKraidSpikesRight(j); return;
            case Fn.EprojInit_WalkingLavaSeahorseFireball: EprojInit_WalkingLavaSeahorseFireball(j); return;
            case Fn.EprojInit_PirateMotherBrainLaser: EprojInit_PirateMotherBrainLaser(j); return;
            case Fn.EprojInit_PirateClaw: EprojInit_PirateClaw(j); return;
            case Fn.EprojInit_A379: EprojInit_A379(j); return;
            case Fn.EprojInit_CeresElevatorPad: EprojInit_CeresElevatorPad(j); return;
            case Fn.EprojInit_CeresElevatorPlatform: EprojInit_CeresElevatorPlatform(j); return;
            case Fn.EprojPreInstr_PrePhantomRoom: EprojPreInstr_PrePhantomRoom(j); return;
            case Fn.EprojInit_BombTorizoLowHealthDrool: EprojInit_BombTorizoLowHealthDrool(j); return;
            case Fn.EprojInit_BombTorizoLowHealthInitialDrool: EprojInit_BombTorizoLowHealthInitialDrool(j); return;
            case Fn.EprojInit_A977: EprojInit_A977(j); return;
            case Fn.EprojInit_BombTorizoExplosiveSwipe: EprojInit_BombTorizoExplosiveSwipe(j); return;
            case Fn.EprojInit_BombTorizoStatueBreaking: EprojInit_BombTorizoStatueBreaking(j); return;
            case Fn.EprojInit_BombTorizoLowHealthExplode: EprojInit_BombTorizoLowHealthExplode(j); return;
            case Fn.EprojInit_BombTorizoDeathExplosion: EprojInit_BombTorizoDeathExplosion(j); return;
            case Fn.EprojInit_AB07: EprojInit_AB07(j); return;
            case Fn.EprojInit_BombTorizosChozoOrbs: EprojInit_BombTorizosChozoOrbs(j); return;
            case Fn.EprojInit_GoldenTorizosChozoOrbs: EprojInit_GoldenTorizosChozoOrbs(j); return;
            case Fn.EprojInit_TorizoSonicBoom: EprojInit_TorizoSonicBoom(j); return;
            case Fn.EprojInit_WreckedShipChozoSpikeFootsteps: EprojInit_WreckedShipChozoSpikeFootsteps(j); return;
            case Fn.EprojInit_TourianStatueDustClouds: EprojInit_TourianStatueDustClouds(j); return;
            case Fn.EprojInit_TourianLandingDustCloudsRightFoot: EprojInit_TourianLandingDustCloudsRightFoot(j); return;
            case Fn.EprojInit_TorizoLandingDustCloudLeftFoot: EprojInit_TorizoLandingDustCloudLeftFoot(j); return;
            case Fn.EprojInit_GoldenTorizoEgg: EprojInit_GoldenTorizoEgg(j); return;
            case Fn.EprojInit_GoldenTorizoSuperMissile: EprojInit_GoldenTorizoSuperMissile(j); return;
            case Fn.EprojInit_GoldenTorizoEyeBeam: EprojInit_GoldenTorizoEyeBeam(j); return;
            case Fn.EprojInit_TourianEscapeShaftFakeWallExplode: EprojInit_TourianEscapeShaftFakeWallExplode(j); return;
            case Fn.EprojInit_LavaSeahorseFireball: EprojInit_LavaSeahorseFireball(j); return;
            case Fn.EprojInit_EyeDoorProjectile: EprojInit_EyeDoorProjectile(j); return;
            case Fn.EprojInit_EyeDoorSweat: EprojInit_EyeDoorSweat(j); return;
            case Fn.EprojInit_TourianStatueUnlockingParticleWaterSplash: EprojInit_TourianStatueUnlockingParticleWaterSplash(j); return;
            case Fn.EprojInit_TourianStatueEyeGlow: EprojInit_TourianStatueEyeGlow(j); return;
            case Fn.EprojInit_TourianStatueUnlockingParticle: EprojInit_TourianStatueUnlockingParticle(j); return;
            case Fn.EprojIni_TourianStatueUnlockingParticleTail: EprojIni_TourianStatueUnlockingParticleTail(j); return;
            case Fn.EprojInit_TourianStatueSoul: EprojInit_TourianStatueSoul(j); return;
            case Fn.EprojInit_TourianStatueBaseDecoration: EprojInit_TourianStatueBaseDecoration(j); return;
            case Fn.EprojInit_TourianStatueRidley: EprojInit_TourianStatueRidley(j); return;
            case Fn.EprojInit_TourianStatuePhantoon: EprojInit_TourianStatuePhantoon(j); return;
            case Fn.sub_86BB30: sub_86BB30(j); return;
            case Fn.EprojInit_NuclearWaffleBody: EprojInit_NuclearWaffleBody(j); return;
            case Fn.EprojInit_NorfairLavaquakeRocks: EprojInit_NorfairLavaquakeRocks(j); return;
            case Fn.EprojInit_ShaktoolAttackMiddleBackCircle: EprojInit_ShaktoolAttackMiddleBackCircle(j); return;
            case Fn.EprojInit_BDA2: EprojInit_BDA2(j); return;
            case Fn.EprojInit_MotherBrainRoomTurrets: EprojInit_MotherBrainRoomTurrets(j); return;
            case Fn.EprojInit_MotherBrainRoomTurretBullets: EprojInit_MotherBrainRoomTurretBullets(j); return;
            case Fn.Eproj_MotherBrainsBlueRingLasers: Eproj_MotherBrainsBlueRingLasers(j); return;
            case Fn.EprojInit_MotherBrainBomb: EprojInit_MotherBrainBomb(j); return;
            case Fn.sub_86C605: sub_86C605(j); return;
            case Fn.EprojInit_MotherBrainDeathBeemFired: EprojInit_MotherBrainDeathBeemFired(j); return;
            case Fn.EprojInit_MotherBrainRainbowBeam: EprojInit_MotherBrainRainbowBeam(j); return;
            case Fn.EprojInit_MotherBrainsDrool: EprojInit_MotherBrainsDrool(j); return;
            case Fn.EprojInit_MotherBrainsDeathExplosion: EprojInit_MotherBrainsDeathExplosion(j); return;
            case Fn.EprojInit_MotherBrainsRainbowBeamExplosion: EprojInit_MotherBrainsRainbowBeamExplosion(j); return;
            case Fn.EprojInit_MotherBrainEscapeDoorParticles: EprojInit_MotherBrainEscapeDoorParticles(j); return;
            case Fn.EprojInit_MotherBrainPurpleBreathBig: EprojInit_MotherBrainPurpleBreathBig(j); return;
            case Fn.EprojInit_MotherBrainPurpleBreathSmall: EprojInit_MotherBrainPurpleBreathSmall(j); return;
            case Fn.EprojInit_TimeBombSetJapaneseText: EprojInit_TimeBombSetJapaneseText(j); return;
            case Fn.EprojInit_MotherBrainTubeFalling: EprojInit_MotherBrainTubeFalling(j); return;
            case Fn.EprojInit_MotherBrainGlassShatteringShard: EprojInit_MotherBrainGlassShatteringShard(j); return;
            case Fn.EprojInit_MotherBrainGlassShatteringSparkle: EprojInit_MotherBrainGlassShatteringSparkle(j); return;
            case Fn.EprojInit_KiHunterAcidSpitLeft: EprojInit_KiHunterAcidSpitLeft(j); return;
            case Fn.EprojInit_KiHunterAcidSpitRight: EprojInit_KiHunterAcidSpitRight(j); return;
            case Fn.EprojInit_KagosBugs: EprojInit_KagosBugs(j); return;
            case Fn.EprojInit_MaridiaFloatersSpikes: EprojInit_MaridiaFloatersSpikes(j); return;
            case Fn.EprojInit_WreckedShipRobotLaserDown: EprojInit_WreckedShipRobotLaserDown(j); return;
            case Fn.EprojInit_WreckedShipRobotLaserHorizontal: EprojInit_WreckedShipRobotLaserHorizontal(j); return;
            case Fn.EprojInit_WreckedShipRobotLaserUp: EprojInit_WreckedShipRobotLaserUp(j); return;
            case Fn.EprojInit_N00bTubeCrack: EprojInit_N00bTubeCrack(j); return;
            case Fn.EprojInit_N00bTubeShards: EprojInit_N00bTubeShards(j); return;
            case Fn.EprojInit_N00bTubeReleasedAirBubbles: EprojInit_N00bTubeReleasedAirBubbles(j); return;
            case Fn.sub_86D992: sub_86D992(j); return;
            case Fn.EprojInit_DBF2: EprojInit_DBF2(j); return;
            case Fn.EprojInit_Spores: EprojInit_Spores(j); return;
            case Fn.EprojInit_SporeSpawnStalk: EprojInit_SporeSpawnStalk(j); return;
            case Fn.EprojInit_SporeSpawners: EprojInit_SporeSpawners(j); return;
            case Fn.EprojInit_NamiFuneFireball: EprojInit_NamiFuneFireball(j); return;
            case Fn.EprojInit_LavaThrownByLavaman: EprojInit_LavaThrownByLavaman(j); return;
            case Fn.EprojInit_DustCloudOrExplosion: EprojInit_DustCloudOrExplosion(j); return;
            case Fn.EprojInit_EyeDoorSmoke: EprojInit_EyeDoorSmoke(j); return;
            case Fn.EprojInit_SpawnedShotGate: EprojInit_SpawnedShotGate(j); return;
            case Fn.EprojInit_ClosedDownwardsShotGate: EprojInit_ClosedDownwardsShotGate(j); return;
            case Fn.EprojInit_ClosedUpwardsShotGate: EprojInit_ClosedUpwardsShotGate(j); return;
            case Fn.EprojInit_SaveStationElectricity: EprojInit_SaveStationElectricity(j); return;
            case Fn.EprojInit_BotwoonsBody: EprojInit_BotwoonsBody(j); return;
            case Fn.EprojInit_BotwoonsSpit: EprojInit_BotwoonsSpit(j); return;
            case Fn.EprojInit_YappingMawsBody: EprojInit_YappingMawsBody(j); return;
            case Fn.EprojInit_F337: EprojInit_F337(j); return;
            case Fn.EprojInit_EnemyDeathExplosion: EprojInit_EnemyDeathExplosion(j); return;
            case Fn.EprojInit_Sparks: EprojInit_Sparks(j); return;
            default: Unreachable(); break;
        }
    }

    public static void CallEprojPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_352: return;
            case Fn.EprojPreInstr_nullsub_297: return;
            case Fn.EprojPreInstr_nullsub_83: return;
            case Fn.Eproj_PreInit_0x8aaf: Eproj_PreInit_0x8aaf(k); return;
            case Fn.Eproj_PreInstr_SkreeParticle: Eproj_PreInstr_SkreeParticle(k); return;
            case Fn.nullsub_84: return;
            case Fn.EprojPreInstr_8DCA: EprojPreInstr_8DCA(k); return;
            case Fn.EprojPreInstr_DraygonsTurret_8DFF: EprojPreInstr_DraygonsTurret_8DFF(k); return;
            case Fn.EprojPreInstr_DraygonsGunk_8E0F: EprojPreInstr_DraygonsGunk_8E0F(k); return;
            case Fn.EprojPreInstr_CrocomireProjectile: EprojPreInstr_CrocomireProjectile(k); return;
            case Fn.sub_8690B3: sub_8690B3(k); return;
            case Fn.EprojPreInstr_CrocomireSpikeWallPieces: EprojPreInstr_CrocomireSpikeWallPieces(k); return;
            case Fn.EprojPreInstr_CrocomireBridgeCrumbling: EprojPreInstr_CrocomireBridgeCrumbling(k); return;
            case Fn.EprojPreInstr_9634: EprojPreInstr_9634(k); return;
            case Fn.EprojPreInstr_9642_RidleysFireball: EprojPreInstr_9642_RidleysFireball(k); return;
            case Fn.nullsub_85: return;
            case Fn.EprojPreInstr_966C: EprojPreInstr_966C(k); return;
            case Fn.EprojPreInstr_9688: EprojPreInstr_9688(k); return;
            case Fn.EprojPreInstr_96A4: EprojPreInstr_96A4(k); return;
            case Fn.EprojPreInstr_96C0: EprojPreInstr_96C0(k); return;
            case Fn.EprojPreInstr_96CE: EprojPreInstr_96CE(k); return;
            case Fn.EprojPreInstr_9734_CeresFallingDebris: EprojPreInstr_9734_CeresFallingDebris(k); return;
            case Fn.EprojPreInstr_PhantoonStartingFireballs: EprojPreInstr_PhantoonStartingFireballs(k); return;
            case Fn.EprojPreInstr_PhantoonStartingFireballs2: EprojPreInstr_PhantoonStartingFireballs2(k); return;
            case Fn.EprojPreInstr_PhantoonStartingFireballs3: EprojPreInstr_PhantoonStartingFireballs3(k); return;
            case Fn.nullsub_86: return;
            case Fn.EprojPreInstr_PhantoonDestroyableFireballs: EprojPreInstr_PhantoonDestroyableFireballs(k); return;
            case Fn.EprojPreInstr_PhantoonDestroyableFireballs_2: EprojPreInstr_PhantoonDestroyableFireballs_2(k); return;
            case Fn.EprojPreInstr_PhantoonDestroyableFireballs_3: EprojPreInstr_PhantoonDestroyableFireballs_3(k); return;
            case Fn.EprojPreInstr_PhantoonStartingFireballsB: EprojPreInstr_PhantoonStartingFireballsB(k); return;
            case Fn.EprojPreInstr_PhantoonStartingFireballsB_2: EprojPreInstr_PhantoonStartingFireballsB_2(k); return;
            case Fn.EprojPreInstr_KraidRocks: EprojPreInstr_KraidRocks(k); return;
            case Fn.EprojPreInstr_RocksFallingKraidCeiling: EprojPreInstr_RocksFallingKraidCeiling(k); return;
            case Fn.sub_869DA5: sub_869DA5(k); return;
            case Fn.EprojPreInit_MiniKraidSpit: EprojPreInit_MiniKraidSpit(k); return;
            case Fn.EprojPreInstr_MiniKraidSpikes: EprojPreInstr_MiniKraidSpikes(k); return;
            case Fn.EprojPreInstr_WalkingLavaSeahorseFireball: EprojPreInstr_WalkingLavaSeahorseFireball(k); return;
            case Fn.nullsub_87: return;
            case Fn.EprojPreInstr_PirateMotherBrainLaser_MoveLeft: EprojPreInstr_PirateMotherBrainLaser_MoveLeft(k); return;
            case Fn.EprojPreInstr_PirateMotherBrainLaser_MoveRight: EprojPreInstr_PirateMotherBrainLaser_MoveRight(k); return;
            case Fn.EprojPreInstr_PirateClawThrownLeft: EprojPreInstr_PirateClawThrownLeft(k); return;
            case Fn.EprojPreInstr_PirateClawThrownRight: EprojPreInstr_PirateClawThrownRight(k); return;
            case Fn.nullsub_88: return;
            case Fn.EprojPreInstr_CeresElevatorPad: EprojPreInstr_CeresElevatorPad(k); return;
            case Fn.EprojPreInstr_CeresElevatorPlatform: EprojPreInstr_CeresElevatorPlatform(k); return;
            case Fn.EprojPreInstr_PrePhantomRoom: EprojPreInstr_PrePhantomRoom(k); return;
            case Fn.sub_86A887: sub_86A887(k); return;
            case Fn.EprojPreInstr_A977: EprojPreInstr_A977(k); return;
            case Fn.nullsub_89: return;
            case Fn.EprojPreInstr_AB07: EprojPreInstr_AB07(k); return;
            case Fn.EprojPreInstr_BombTorizosChozoOrbs: EprojPreInstr_BombTorizosChozoOrbs(k); return;
            case Fn.EprojPreInstr_GoldenTorizosChozoOrbs: EprojPreInstr_GoldenTorizosChozoOrbs(k); return;
            case Fn.EprojPreInstr_TorizoSonicBoom: EprojPreInstr_TorizoSonicBoom(k); return;
            case Fn.EprojPreInstr_GoldenTorizoEgg: EprojPreInstr_GoldenTorizoEgg(k); return;
            case Fn.sub_86B0B9: sub_86B0B9(k); return;
            case Fn.sub_86B0DD: sub_86B0DD(k); return;
            case Fn.EprojPreInstr_GoldenTorizoSuperMissile: EprojPreInstr_GoldenTorizoSuperMissile(k); return;
            case Fn.EprojPreInstr_B237: EprojPreInstr_B237(k); return;
            case Fn.EprojPreInstr_GoldenTorizoEyeBeam: EprojPreInstr_GoldenTorizoEyeBeam(k); return;
            case Fn.nullsub_90: return;
            case Fn.sub_86B535: sub_86B535(k); return;
            case Fn.EprojPreInstr_EyeDoorProjectile: EprojPreInstr_EyeDoorProjectile(k); return;
            case Fn.EprojPreInstr_EyeDoorSweat: EprojPreInstr_EyeDoorSweat(k); return;
            case Fn.EprojPreInstr_TourianStatueUnlockingParticleWaterSplash: EprojPreInstr_TourianStatueUnlockingParticleWaterSplash(k); return;
            case Fn.EprojPreInstr_TourianStatueUnlockingParticle: EprojPreInstr_TourianStatueUnlockingParticle(k); return;
            case Fn.EprojPreInstr_TourianStatueSoul: EprojPreInstr_TourianStatueSoul(k); return;
            case Fn.EprojPreInstr_TourianStatueStuff: EprojPreInstr_TourianStatueStuff(k); return;
            case Fn.EprojPreInstr_BA42: EprojPreInstr_BA42(k); return;
            case Fn.nullsub_91: return;
            case Fn.nullsub_92: return;
            case Fn.EprojPreInstr_NorfairLavaquakeRocks: EprojPreInstr_NorfairLavaquakeRocks(k); return;
            case Fn.EprojPreInstr_NorfairLavaquakeRocks_Inner: EprojPreInstr_NorfairLavaquakeRocks_Inner(k); return;
            case Fn.EprojPreInstr_NorfairLavaquakeRocks_Inner2: EprojPreInstr_NorfairLavaquakeRocks_Inner2(k); return;
            case Fn.EprojInit_ShaktoolAttackFrontCircle: EprojInit_ShaktoolAttackFrontCircle(k); return;
            case Fn.EprojPreInstr_BE12: EprojPreInstr_BE12(k); return;
            case Fn.EprojPreInstr_MotherBrainRoomTurrets: EprojPreInstr_MotherBrainRoomTurrets(k); return;
            case Fn.EprojPreInstr_MotherBrainRoomTurretBullets: EprojPreInstr_MotherBrainRoomTurretBullets(k); return;
            case Fn.Eproj_MoveToBlueRingSpawnPosition: Eproj_MoveToBlueRingSpawnPosition(k); return;
            case Fn.EprojPreInstr_MotherBrainBomb: EprojPreInstr_MotherBrainBomb(k); return;
            case Fn.EprojPreInstr_MotherBrainRainbowBeam: EprojPreInstr_MotherBrainRainbowBeam(k); return;
            case Fn.EprojPreInstr_C84D: EprojPreInstr_C84D(k); return;
            case Fn.EprojInit_MotherBrainsDrool_Falling: EprojInit_MotherBrainsDrool_Falling(k); return;
            case Fn.EprojPreInit_MotherBrainsDeathExplosion_0: EprojPreInit_MotherBrainsDeathExplosion_0(k); return;
            case Fn.EprojPreInstr_MotherBrainsRainbowBeamExplosion: EprojPreInstr_MotherBrainsRainbowBeamExplosion(k); return;
            case Fn.EprojPreInstr_MotherBrainsExplodedDoorParticles: EprojPreInstr_MotherBrainsExplodedDoorParticles(k); return;
            case Fn.nullsub_94: return;
            case Fn.EprojPreInstr_TimeBombSetJapaneseText: EprojPreInstr_TimeBombSetJapaneseText(k); return;
            case Fn.EprojPreInstr_MotherBrainTubeFalling: EprojPreInstr_MotherBrainTubeFalling(k); return;
            case Fn.EprojPreInstr_MotherBrainGlassShatteringShard: EprojPreInstr_MotherBrainGlassShatteringShard(k); return;
            case Fn.sub_86CFD5: sub_86CFD5(k); return;
            case Fn.sub_86CFE6: sub_86CFE6(k); return;
            case Fn.nullsub_95: return;
            case Fn.sub_86CFF8: sub_86CFF8(k); return;
            case Fn.EprojPreInstr_KagosBugs_Func1: EprojPreInstr_KagosBugs_Func1(k); return;
            case Fn.EprojPreInstr_KagosBugs: EprojPreInstr_KagosBugs(k); return;
            case Fn.nullsub_302: return;
            case Fn.EprojPreInstr_D0EC: EprojPreInstr_D0EC(k); return;
            case Fn.EprojPreInstr_D128: EprojPreInstr_D128(k); return;
            case Fn.EprojPreInstr_KagosBugs_Func2: EprojPreInstr_KagosBugs_Func2(k); return;
            case Fn.EprojPreInstr_MaridiaFloatersSpikes: EprojPreInstr_MaridiaFloatersSpikes(k); return;
            case Fn.EprojPreInstr_WreckedShipRobotLaser: EprojPreInstr_WreckedShipRobotLaser(k); return;
            case Fn.sub_86D7BF: sub_86D7BF(k); return;
            case Fn.sub_86D7DE: sub_86D7DE(k); return;
            case Fn.EprojPreInstr_N00bTubeShards: EprojPreInstr_N00bTubeShards(k); return;
            case Fn.sub_86D83D: sub_86D83D(k); return;
            case Fn.sub_86D89F: sub_86D89F(k); return;
            case Fn.sub_86D8DF: sub_86D8DF(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes: EprojPreInstr_SpikeShootingPlantSpikes(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_MoveY1: EprojPreInstr_SpikeShootingPlantSpikes_MoveY1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_MoveY2: EprojPreInstr_SpikeShootingPlantSpikes_MoveY2(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_MoveX1: EprojPreInstr_SpikeShootingPlantSpikes_MoveX1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_MoveX2: EprojPreInstr_SpikeShootingPlantSpikes_MoveX2(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_0_MoveX1: EprojPreInstr_SpikeShootingPlantSpikes_0_MoveX1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_2_MoveX2: EprojPreInstr_SpikeShootingPlantSpikes_2_MoveX2(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_1_MoveY1: EprojPreInstr_SpikeShootingPlantSpikes_1_MoveY1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_4_MoveY2: EprojPreInstr_SpikeShootingPlantSpikes_4_MoveY2(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_6_MoveX1Y1: EprojPreInstr_SpikeShootingPlantSpikes_6_MoveX1Y1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_8_MoveX1Y2: EprojPreInstr_SpikeShootingPlantSpikes_8_MoveX1Y2(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_7_MoveX2Y1: EprojPreInstr_SpikeShootingPlantSpikes_7_MoveX2Y1(k); return;
            case Fn.EprojPreInstr_SpikeShootingPlantSpikes_9_MoveX2Y2: EprojPreInstr_SpikeShootingPlantSpikes_9_MoveX2Y2(k); return;
            case Fn.EprojPreInstr_DBF2: EprojPreInstr_DBF2(k); return;
            case Fn.EprojPreInstr_DBF2_MoveX1: EprojPreInstr_DBF2_MoveX1(k); return;
            case Fn.EprojPreInstr_DBF2_MoveX2: EprojPreInstr_DBF2_MoveX2(k); return;
            case Fn.EprojPreInstr_DBF2_Func1: EprojPreInstr_DBF2_Func1(k); return;
            case Fn.EprojPreInstr_Spores: EprojPreInstr_Spores(k); return;
            case Fn.nullsub_96: return;
            case Fn.EprojPreInstr_SporeSpawners: EprojPreInstr_SporeSpawners(k); return;
            case Fn.EprojPreInstr_NamiFuneFireball: EprojPreInstr_NamiFuneFireball(k); return;
            case Fn.sub_86E049: sub_86E049(k); return;
            case Fn.EprojPreInstr_DustCloudOrExplosion: EprojPreInstr_DustCloudOrExplosion(k); return;
            case Fn.EprojPreInstr_nullsub_98: return;
            case Fn.EprojPreInstr_nullsub_99: return;
            case Fn.EprojPreInstr_E605: EprojPreInstr_E605(k); return;
            case Fn.nullsub_100: return;
            case Fn.EprojPreInstr_BotwoonsBody: EprojPreInstr_BotwoonsBody(k); return;
            case Fn.EprojPreInstr_BotwoonsSpit: EprojPreInstr_BotwoonsSpit(k); return;
            case Fn.EprojPreInstr_Empty2: return;
            case Fn.EprojPreInstr_Empty: return;
            case Fn.EprojPreInstr_Pickup: EprojPreInstr_Pickup(k); return;
            case Fn.EprojPreInstr_Sparks: EprojPreInstr_Sparks(k); return;
            case Fn.nullsub_366: return;
            default: Unreachable(); break;
        }
    }

    public static byte* CallEprojInstr(uint ea, ushort k, byte* j)
    {
        switch (ea)
        {
            case Fn.EprojInstr_Delete: return EprojInstr_Delete(k, j);
            case Fn.EprojInstr_Sleep: return EprojInstr_Sleep(k, j);
            case Fn.EprojInstr_SetPreInstr_: return EprojInstr_SetPreInstr_(k, j);
            case Fn.EprojInstr_ClearPreInstr: return EprojInstr_ClearPreInstr(k, j);
            case Fn.EprojInstr_CallFunc: return EprojInstr_CallFunc(k, j);
            case Fn.EprojInstr_Goto: return EprojInstr_Goto(k, j);
            case Fn.EprojInstr_GotoRel: return EprojInstr_GotoRel(k, j);
            case Fn.EprojInstr_DecTimerAndGotoIfNonZero: return EprojInstr_DecTimerAndGotoIfNonZero(k, j);
            case Fn.EprojInstr_DecTimerAndGotoRelIfNonZero: return EprojInstr_DecTimerAndGotoRelIfNonZero(k, j);
            case Fn.EprojInstr_SetTimer: return EprojInstr_SetTimer(k, j);
            case Fn.EprojInstr_MoveRandomlyWithinRadius: return EprojInstr_MoveRandomlyWithinRadius(k, j);
            case Fn.EprojInstr_SetProjectileProperties: return EprojInstr_SetProjectileProperties(k, j);
            case Fn.EprojInstr_ClearProjectileProperties: return EprojInstr_ClearProjectileProperties(k, j);
            case Fn.EprojInstr_EnableCollisionWithSamusProj: return EprojInstr_EnableCollisionWithSamusProj(k, j);
            case Fn.EprojInstr_DisableCollisionWithSamusProj: return EprojInstr_DisableCollisionWithSamusProj(k, j);
            case Fn.EprojInstr_DisableCollisionWithSamus: return EprojInstr_DisableCollisionWithSamus(k, j);
            case Fn.EprojInstr_EnableCollisionWithSamus: return EprojInstr_EnableCollisionWithSamus(k, j);
            case Fn.EprojInstr_SetToNotDieOnContact: return EprojInstr_SetToNotDieOnContact(k, j);
            case Fn.EprojInstr_SetToDieOnContact: return EprojInstr_SetToDieOnContact(k, j);
            case Fn.EprojInstr_SetLowPriority: return EprojInstr_SetLowPriority(k, j);
            case Fn.EprojInstr_SetHighPriority: return EprojInstr_SetHighPriority(k, j);
            case Fn.EprojInstr_SetXyRadius: return EprojInstr_SetXyRadius(k, j);
            case Fn.EprojInstr_SetXyRadiusZero: return EprojInstr_SetXyRadiusZero(k, j);
            case Fn.EprojInstr_CalculateDirectionTowardsSamus: return EprojInstr_CalculateDirectionTowardsSamus(k, j);
            case Fn.EprojInstr_WriteColorsToPalette: return EprojInstr_WriteColorsToPalette(k, j);
            case Fn.EprojInstr_QueueMusic: return EprojInstr_QueueMusic(k, j);
            case Fn.EprojInstr_QueueSfx1_Max6: return EprojInstr_QueueSfx1_Max6(k, j);
            case Fn.EprojInstr_QueueSfx2_Max6: return EprojInstr_QueueSfx2_Max6(k, j);
            case Fn.EprojInstr_QueueSfx3_Max6: return EprojInstr_QueueSfx3_Max6(k, j);
            case Fn.EprojInstr_QueueSfx1_Max15: return EprojInstr_QueueSfx1_Max15(k, j);
            case Fn.EprojInstr_QueueSfx2_Max15: return EprojInstr_QueueSfx2_Max15(k, j);
            case Fn.EprojInstr_QueueSfx3_Max15: return EprojInstr_QueueSfx3_Max15(k, j);
            case Fn.EprojInstr_QueueSfx1_Max3: return EprojInstr_QueueSfx1_Max3(k, j);
            case Fn.EprojInstr_QueueSfx2_Max3: return EprojInstr_QueueSfx2_Max3(k, j);
            case Fn.EprojInstr_QueueSfx3_Max3: return EprojInstr_QueueSfx3_Max3(k, j);
            case Fn.EprojInstr_QueueSfx1_Max9: return EprojInstr_QueueSfx1_Max9(k, j);
            case Fn.EprojInstr_QueueSfx2_Max9: return EprojInstr_QueueSfx2_Max9(k, j);
            case Fn.EprojInstr_QueueSfx3_Max9: return EprojInstr_QueueSfx3_Max9(k, j);
            case Fn.EprojInstr_QueueSfx1_Max1: return EprojInstr_QueueSfx1_Max1(k, j);
            case Fn.EprojInstr_QueueSfx2_Max1: return EprojInstr_QueueSfx2_Max1(k, j);
            case Fn.EprojInstr_QueueSfx3_Max1: return EprojInstr_QueueSfx3_Max1(k, j);
            case Fn.EprojInstr_SpawnEnemyDropsWithDraygonsEyeDrops: return EprojInstr_SpawnEnemyDropsWithDraygonsEyeDrops(k, j);
            case Fn.EprojInstr_868D99: return EprojInstr_868D99(k, j);
            case Fn.EprojInstr_DisableCollisionsWithSamus: return EprojInstr_DisableCollisionsWithSamus(k, j);
            case Fn.EprojInstr_95BA: return EprojInstr_95BA(k, j);
            case Fn.EprojInstr_95ED: return EprojInstr_95ED(k, j);
            case Fn.EprojInstr_9620: return EprojInstr_9620(k, j);
            case Fn.EprojInstr_980E: return EprojInstr_980E(k, j);
            case Fn.EprojInstr_SetPreInstrAndRun: return EprojInstr_SetPreInstrAndRun(k, j);
            case Fn.EprojInstr_GotoWithProbability25: return EprojInstr_GotoWithProbability25(k, j);
            case Fn.EprojInstr_SpawnEnemyDrops: return EprojInstr_SpawnEnemyDrops(k, j);
            case Fn.EprojInstr_GotoDependingOnXDirection: return EprojInstr_GotoDependingOnXDirection(k, j);
            case Fn.EprojInstr_ResetXYpos1: return EprojInstr_ResetXYpos1(k, j);
            case Fn.EprojInstr_MoveY_Minus4: return EprojInstr_MoveY_Minus4(k, j);
            case Fn.EprojInstr_SetVelTowardsSamus1: return EprojInstr_SetVelTowardsSamus1(k, j);
            case Fn.EprojInstr_SetVelTowardsSamus2: return EprojInstr_SetVelTowardsSamus2(k, j);
            case Fn.EprojInstr_GotoIfFunc1: return EprojInstr_GotoIfFunc1(k, j);
            case Fn.EprojInstr_ResetXYpos2: return EprojInstr_ResetXYpos2(k, j);
            case Fn.EprojInstr_SpawnTourianStatueUnlockingParticle: return EprojInstr_SpawnTourianStatueUnlockingParticle(k, j);
            case Fn.EprojInstr_Earthquake: return EprojInstr_Earthquake(k, j);
            case Fn.EprojInstr_SpawnTourianStatueUnlockingParticleTail: return EprojInstr_SpawnTourianStatueUnlockingParticleTail(k, j);
            case Fn.EprojInstr_AddToYpos: return EprojInstr_AddToYpos(k, j);
            case Fn.EprojInstr_SwitchJump: return EprojInstr_SwitchJump(k, j);
            case Fn.EprojInstr_UserPalette0: return EprojInstr_UserPalette0(k, j);
            case Fn.EprojInstr_Add12ToY: return EprojInstr_Add12ToY(k, j);
            case Fn.EprojInstr_MotherBrainPurpleBreathIsActive: return EprojInstr_MotherBrainPurpleBreathIsActive(k, j);
            case Fn.EprojInstr_D15C: return EprojInstr_D15C(k, j);
            case Fn.EprojInstr_D1B6: return EprojInstr_D1B6(k, j);
            case Fn.EprojInstr_D1C7: return EprojInstr_D1C7(k, j);
            case Fn.EprojInstr_D1CE: return EprojInstr_D1CE(k, j);
            case Fn.EprojInstr_AssignNewN00bTubeShardVelocity: return EprojInstr_AssignNewN00bTubeShardVelocity(k, j);
            case Fn.EprojInstr_SetN00bTubeShardX: return EprojInstr_SetN00bTubeShardX(k, j);
            case Fn.EprojInstr_D62A: return EprojInstr_D62A(k, j);
            case Fn.EprojInstr_SetXvelRandom: return EprojInstr_SetXvelRandom(k, j);
            case Fn.EprojInstr_DC5A: return EprojInstr_DC5A(k, j);
            case Fn.EprojInstr_SpawnEnemyDrops_0: return EprojInstr_SpawnEnemyDrops_0(k, j);
            case Fn.EprojInstr_SpawnSporesEproj: return EprojInstr_SpawnSporesEproj(k, j);
            case Fn.EprojInstr_DFEA: return EprojInstr_DFEA(k, j);
            case Fn.EprojInstr_SetYVel: return EprojInstr_SetYVel(k, j);
            case Fn.EprojInstr_ECE3: return EprojInstr_ECE3(k, j);
            case Fn.EprojInstr_ED17: return EprojInstr_ED17(k, j);
            case Fn.EprojInstr_QueueSfx2_9: return EprojInstr_QueueSfx2_9(k, j);
            case Fn.EprojInstr_QueueSfx2_24: return EprojInstr_QueueSfx2_24(k, j);
            case Fn.EprojInstr_QueueSfx2_B: return EprojInstr_QueueSfx2_B(k, j);
            case Fn.EprojInstr_EEAF: return EprojInstr_EEAF(k, j);
            case Fn.EprojInstr_HandleRespawningEnemy: return EprojInstr_HandleRespawningEnemy(k, j);
            case Fn.EprojInstr_SetPreInstrA: return EprojInstr_SetPreInstrA(k, j);
            case Fn.EprojInstr_SetPreInstrB: return EprojInstr_SetPreInstrB(k, j);
            case Fn.EprojPreInstr_PirateMotherBrainLaser_MoveRight:
                EprojPreInstr_PirateMotherBrainLaser_MoveRight(k);
                return j;
            case Fn.EprojPreInstr_PirateMotherBrainLaser_MoveLeft:
                EprojPreInstr_PirateMotherBrainLaser_MoveLeft(k);
                return j;
            case Fn.EprojInstr_A3BE: return EprojInstr_A3BE(k, j);
            case Fn.EprojInstr_9270: return EprojInstr_9270(k, j);
            case Fn.nullsub_82: return j;
            case Fn.sub_86B13E: return sub_86B13E(k, j);
            default:
                Unreachable();
                return null;
        }
    }
}
