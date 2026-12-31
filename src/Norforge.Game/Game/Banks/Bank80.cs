// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<void>[] kIrqHandlers =
    [
        &IrqHandler_0_Nothing, &IrqHandler_2_DisableIRQ, &IrqHandler_4_Main_BeginHudDraw,
        &IrqHandler_6_Main_EndHudDraw, &IrqHandler_8_StartOfDoor_BeginHud, &IrqHandler_10_StartOfDoor_EndHud,
        &IrqHandler_12_Draygon_BeginHud, &IrqHandler_14_Draygon_EndHud, &IrqHandler_16_VerticalDoor_BeginHud,
        &IrqHandler_18_VerticalDoor_EndHud, &IrqHandler_20_VerticalDoor_EndDraw, &IrqHandler_22_HorizDoor_BeginHud,
        &IrqHandler_24_HorizDoor_EndHud, &IrqHandler_26_HorizDoor_EndDraw,
    ];
    private static readonly ConstTable<ushort> kHudTilemaps_Row1to3 = Table<ushort>([
        0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f,
        0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f,
        0x2c12, 0x2c12, 0x2c23, 0x2c12, 0x2c12, 0x2c1e, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f,
        0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f,
        0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2822, 0x2822, 0x2823, 0x2813, 0x2c14, 0x2c1e, 0x2c0f,
        0x2c0b, 0x2c0c, 0x2c0d, 0x2c32, 0x2c0f, 0x2c09, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f,
        0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c0f, 0x2c12,
        0x2c12, 0xa824, 0x2815, 0x2c16, 0x2c1e,
    ], at: 0x8098CB);
    private static readonly ConstTable<ushort> kHudTilemaps_Missiles = Table<ushort>([
        0x344b, 0x3449, 0x744b, 0x344c, 0x344a, 0x744c, 0x3434, 0x7434, 0x3435, 0x7435, 0x3436, 0x7436, 0x3437,
        0x7437, 0x3438, 0x7438, 0x3439, 0x7439, 0x343a, 0x743a, 0x343b, 0x743b,
    ], at: 0x8099A3);
    private static readonly ConstTable<ushort> kEnergyTankIconTilemapOffsets = Table<ushort>([
        0x42, 0x44, 0x46, 0x48, 0x4a, 0x4c, 0x4e, 2, 4, 6, 8, 0xa, 0xc, 0xe,
    ], at: 0x809CCE);
    private static readonly ConstTable<ushort> kHudItemTilemapOffsets = Table<ushort>([0x14, 0x1c, 0x22, 0x28, 0x2e], at: 0x809D6E);
    private static readonly delegate*<byte>[] kTimerProcessFuncs =
    [
        &ProcessTimer_Empty, &ProcessTimer_CeresStart, &ProcessTimer_MotherBrainStart, &ProcessTimer_InitialDelay,
        &ProcessTimer_MovementDelayed, &ProcessTimer_MovingIntoPlace, &ProcessTimer_Decrement,
    ];
    private static readonly delegate*<void>[] kDoorTransitionSetupFuncs =
    [
        &DoorTransitionScrollingSetup_Right, &DoorTransitionScrollingSetup_Left, &DoorTransitionScrollingSetup_Down,
        &DoorTransitionScrollingSetup_Up,
    ];
    private static readonly delegate*<byte>[] kDoorTransitionFuncs =
    [
        &DoorTransition_Right, &DoorTransition_Left, &DoorTransition_Down, &DoorTransition_Up,
    ];
    public static uint decompress_src;
    private static ushort* kLoadStationLists => (ushort*)RomPtr(0x80C4B5);
    private static ushort* kTimerDigitsSpritemapPtr => (ushort*)RomPtr(0x809FD4);
    private static ushort* off_80CD46 => (ushort*)RomPtr(0x80CD46);

    public static void ReleaseButtonsFilter(ushort v0)  // 0x808146
    {
        timed_held_input_timer_reset = v0;
        bool v1 = ((ushort)~joypad1_newkeys & joypad1_lastkeys) == joypad_released_keys;
        joypad_released_keys = (ushort)(~joypad1_newkeys & joypad1_lastkeys);
        if (!v1)
        {
            timed_held_input_timer = timed_held_input_timer_reset;
            timed_held_input = 0;
            goto LABEL_6;
        }
        if ((--timed_held_input_timer & 0x8000) == 0)
        {
            timed_held_input = 0;
            goto LABEL_6;
        }
        timed_held_input_timer = 0;
        previous_timed_held_input = timed_held_input;
        timed_held_input = (ushort)(~joypad1_newkeys & joypad1_lastkeys);
        LABEL_6:
        newly_held_down_timed_held_input = (ushort)(timed_held_input & (previous_timed_held_input ^ timed_held_input));
    }

    public static ushort PrepareBitAccess(ushort a)  // 0x80818E
    {
        bitmask = (ushort)(1 << (a & 7));
        return (ushort)(a >> 3);
    }

    public static void SetBossBitForCurArea(ushort a)  // 0x8081A6
    {
        boss_bits_for_area[area_index] |= (byte)a;
    }

    public static byte CheckBossBitForCurArea(ushort a)  // 0x8081DC
    {
        return (byte)((a & boss_bits_for_area[area_index]) != 0 ? 1 : 0);
    }

    public static void SetEventHappened(ushort a)  // 0x8081FA
    {
        ushort v1 = PrepareBitAccess(a);
        events_that_happened[v1] |= (byte)bitmask;
    }

    public static void ClearEventHappened(ushort v0)  // 0x808212
    {
        ushort v1 = PrepareBitAccess(v0);
        events_that_happened[v1] &= (byte)~bitmask;
    }

    public static ushort CheckEventHappened(ushort a)  // 0x808233
    {
        ushort idx = PrepareBitAccess(a);
        return (ushort)((bitmask & events_that_happened[idx]) != 0 ? 1 : 0);
    }

    public static void CopySuperMetroidString()  // 0x80824F
    {
        Copy(&g_sram[0x1fe0], Text("supermetroid"), 12);
        RtlWriteSram();
    }

    public static uint Multiply16x16(ushort a, ushort j)  // 0x8082D6
    {
        uint result = (uint)a * (uint)j;
        return result;
    }

    public static byte WaitForNMI_NoUpdate_Async()
    {
        if (coroutine_completion_flags != 0)
        {
            coroutine_completion_flags = 0;
            return 0;
        }
        coroutine_completion_flags = 1;
        return 1;
    }

    public static void DisableNMI()  // 0x80835D
    {
        byte v0 = (byte)(reg_NMITIMEN & 0x7F);
        WriteReg(NMITIMEN, reg_NMITIMEN & 0x7F);
        reg_NMITIMEN = v0;
    }

    public static void ScreenOff()
    {
        reg_INIDISP |= 0x80;
    }

    public static void ScreenOn()
    {
        reg_INIDISP &= 127;
    }

    public static void memset7E(ushort* k, ushort a, ushort j)  // 0x8083F6
    {
        do
            *k++ = a;
        while ((j -= 2) != 0);
    }

    public static void InvalidInterrupt_Crash()  // 0x808573
    {
        if (Assets?.Patch != null)
            return;   // where the original stops on purpose, as at a shot with no damage: a patch has its own program there
        Unreachable();
        for (; ; )
        { }
    }

    public static void SaveExploredMapTilesToSaved()  // 0x8085C6
    {
        ushort v1 = swap16(area_index);
        ushort v2 = 0;
        do
        {
            explored_map_tiles_saved[v1 >> 1] = *(ushort*)&map_tiles_explored[v2];
            v1 += 2;
            v2 += 2;
        }
        while ((short)(v2 - 256) < 0);
        if (has_area_map != 0)
            *(ushort*)&map_station_byte_array[area_index] |= 0xFF;
    }

    public static void QueueSfx1_Max15(ushort a)  // 0x809021
    {
        QueueSfx1_Internal((ushort)(a << 8 | 15));
    }

    public static void QueueSfx1_Max9(ushort a)  // 0x80902B
    {
        QueueSfx1_Internal((ushort)(a << 8 | 9));
    }

    public static void QueueSfx1_Max3(ushort a)  // 0x809035
    {
        QueueSfx1_Internal((ushort)(a << 8 | 3));
    }

    public static void QueueSfx1_Max1(ushort a)  // 0x80903F
    {
        QueueSfx1_Internal((ushort)(a << 8 | 1));
    }

    public static void QueueSfx1_Internal(ushort a)  // 0x809051
    {
        sfx_max_queued[0] = (byte)a;
        if ((sfx_writepos[0] - sfx_readpos[0] & 0xF) < (byte)a)
        {
            byte v2 = (byte)((a & 0xff00) >> 8);
            if (debug_disable_sounds == 0 && game_state < 0x28 && (power_bomb_explosion_status & 0x8000) == 0)
            {
                byte v1 = sfx_writepos[0];
                byte v3 = (byte)(sfx_writepos[0] + 1);
                if (v3 >= 0x10)
                    v3 = 0;
                if (v3 == sfx_readpos[0])
                {
                    if (v2 < sfx1_queue[v1])
                        sfx1_queue[v1] = v2;
                }
                else
                {
                    sfx1_queue[sfx_writepos[0]] = v2;
                    sfx_writepos[0] = v3;
                    sfx1_queue[v3] = 0;
                }
            }
        }
    }

    public static void QueueSfx2_Max15(ushort a)  // 0x8090A3
    {
        QueueSfx2_Internal((ushort)(a << 8 | 15));
    }

    public static void QueueSfx2_Max9(ushort a)  // 0x8090AD
    {
        QueueSfx2_Internal((ushort)(a << 8 | 9));
    }

    public static void QueueSfx2_Max3(ushort a)  // 0x8090B7
    {
        QueueSfx2_Internal((ushort)(a << 8 | 3));
    }

    public static void QueueSfx2_Max1(ushort a)  // 0x8090C1
    {
        QueueSfx2_Internal((ushort)(a << 8 | 1));
    }

    public static void QueueSfx2_Internal(ushort a)  // 0x8090D3
    {
        sfx_max_queued[1] = (byte)a;
        if ((sfx_writepos[1] - sfx_readpos[1] & 0xF) < (byte)a)
        {
            byte v2 = (byte)((a & 0xff00) >> 8);
            if (debug_disable_sounds == 0 && game_state < 0x28 && (power_bomb_explosion_status & 0x8000) == 0)
            {
                byte v1 = sfx_writepos[1];
                byte v3 = (byte)(sfx_writepos[1] + 1);
                if (v3 >= 0x10)
                    v3 = 0;
                if (v3 == sfx_readpos[1])
                {
                    if (v2 < sfx2_queue[v1])
                        sfx2_queue[v1] = v2;
                }
                else
                {
                    sfx2_queue[sfx_writepos[1]] = v2;
                    sfx_writepos[1] = v3;
                    sfx2_queue[v3] = 0;
                }
            }
        }
    }

    public static void QueueSfx3_Max15(ushort a)  // 0x809125
    {
        QueueSfx3_Internal((ushort)(a << 8 | 15));
    }

    public static void QueueSfx3_Max9(ushort a)  // 0x80912F
    {
        QueueSfx3_Internal((ushort)(a << 8 | 9));
    }

    public static void QueueSfx3_Max3(ushort a)  // 0x809139
    {
        QueueSfx3_Internal((ushort)(a << 8 | 3));
    }

    public static void QueueSfx3_Max1(ushort a)  // 0x809143
    {
        QueueSfx3_Internal((ushort)(a << 8 | 1));
    }

    public static void QueueSfx3_Internal(ushort a)  // 0x809155
    {
        sfx_max_queued[2] = (byte)a;
        if ((sfx_writepos[2] - sfx_readpos[2] & 0xF) < (byte)a)
        {
            byte v2 = (byte)((a & 0xff00) >> 8);
            if (debug_disable_sounds == 0 && game_state < 0x28 && (power_bomb_explosion_status & 0x8000) == 0)
            {
                byte v1 = sfx_writepos[2];
                byte v3 = (byte)(sfx_writepos[2] + 1);
                if (v3 >= 0x10)
                    v3 = 0;
                if (v3 == sfx_readpos[2])
                {
                    if (v2 < sfx3_queue[v1])
                        sfx3_queue[v1] = v2;
                }
                else
                {
                    sfx3_queue[sfx_writepos[2]] = v2;
                    sfx_writepos[2] = v3;
                    sfx3_queue[v3] = 0;
                }
            }
        }
    }

    public static void SetupDmaTransfer(void* p)  // 0x8091A9
    {
        StartDmaCopy* s = (StartDmaCopy*)p;
        int v2 = s->chan * 16;
        WriteRegWord(v2 + DMAP0, *(ushort*)&s->dmap);
        WriteRegWord(v2 + A1T0L, *&s->a1.addr);
        WriteReg(v2 + A1B0, s->a1.bank);
        WriteRegWord(v2 + DAS0L, s->das);
    }

    public static void CopyToVramNow(ushort vram_dst, uint src, ushort size)
    {
        WriteReg(INIDISP, 0x80);
        WriteRegWord(VMADDL, vram_dst);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, (ushort)src);
        WriteReg(A1B1, (int)(src >> 16));
        WriteRegWord(DAS1L, size);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
        WriteReg(INIDISP, 0xF);
    }

    public static void IrqHandler_SetResult(ushort a, ushort y, ushort x)
    {
        cur_irq_handler = a;
        WriteRegWord(VTIMEL, y);
        WriteRegWord(HTIMEL, x);
    }

    public static void IrqHandler_0_Nothing()  // 0x80966E
    {
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult(a, 0, 0);
    }

    public static void IrqHandler_2_DisableIRQ()  // 0x809680
    {
        *(ushort*)Ptr(ref reg_NMITIMEN) &= 0xffcf;
        IrqHandler_SetResult(0, 0, 0);
    }

    public static void IrqHandler_4_Main_BeginHudDraw()  // 0x80968B
    {
        WriteReg(BG3SC, 0x5A);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        WriteReg(TM, 4);
        IrqHandler_SetResult(6, 31, 152);
    }

    public static void IrqHandler_6_Main_EndHudDraw()  // 0x8096A9
    {
        WriteReg(CGWSEL, gameplay_CGWSEL);
        WriteReg(CGADSUB, gameplay_CGADSUB);
        WriteReg(BG3SC, gameplay_BG3SC);
        WriteReg(TM, gameplay_TM);
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult((ushort)(a != 0 ? a : 4), 0, 152);
    }

    public static void IrqHandler_8_StartOfDoor_BeginHud()  // 0x8096D3
    {
        WriteReg(BG3SC, 0x5A);
        WriteReg(TM, 4);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        IrqHandler_SetResult(10, 31, 152);
    }

    public static void IrqHandler_10_StartOfDoor_EndHud()  // 0x8096F1
    {
        byte v0;
        if (((previous_cre_bitset | cre_bitset) & 1) != 0)
            v0 = 16;
        else
            v0 = 17;
        WriteReg(TM, v0);
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult((ushort)(a != 0 ? a : 8), 0, 152);
    }

    public static void IrqHandler_12_Draygon_BeginHud()  // 0x80971A
    {
        WriteReg(TM, 4);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        IrqHandler_SetResult(14, 31, 152);
    }

    public static void IrqHandler_14_Draygon_EndHud()  // 0x809733
    {
        WriteReg(BG3SC, gameplay_BG3SC);
        WriteReg(CGWSEL, gameplay_CGWSEL);
        WriteReg(CGADSUB, gameplay_CGADSUB);
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult((ushort)(a != 0 ? a : 12), 0, 152);
    }

    public static void IrqHandler_16_VerticalDoor_BeginHud()  // 0x809758
    {
        WriteReg(TM, 4);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        IrqHandler_SetResult(18, 31, 152);
    }

    public static void IrqHandler_18_VerticalDoor_EndHud()  // 0x809771
    {
        byte v0;
        if (((previous_cre_bitset | cre_bitset) & 1) != 0)
            v0 = 16;
        else
            v0 = 17;
        WriteReg(TM, v0);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        if ((door_transition_flag & 0x8000) == 0)
            Irq_FollowDoorTransition();
        IrqHandler_SetResult(20, 216, 152);
    }

    public static void IrqHandler_20_VerticalDoor_EndDraw()  // 0x8097A9
    {
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult((ushort)(a != 0 ? a : 16), 0, 152);
    }

    public static void IrqHandler_22_HorizDoor_BeginHud()  // 0x8097C1
    {
        WriteReg(TM, 4);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        IrqHandler_SetResult(24, 31, 152);
    }

    public static void IrqHandler_24_HorizDoor_EndHud()  // 0x8097DA
    {
        byte v0;
        if (((previous_cre_bitset | cre_bitset) & 1) != 0)
            v0 = 16;
        else
            v0 = 17;
        WriteReg(TM, v0);
        WriteReg(CGWSEL, 0);
        WriteReg(CGADSUB, 0);
        if ((door_transition_flag & 0x8000) == 0)
            Irq_FollowDoorTransition();
        IrqHandler_SetResult(26, 160, 152);
    }

    public static void IrqHandler_26_HorizDoor_EndDraw()  // 0x80980A
    {
        ushort a = irqhandler_next_handler;
        irqhandler_next_handler = 0;
        IrqHandler_SetResult((ushort)(a != 0 ? a : 22), 0, 152);
    }

    public static void EnableIrqInterrupts()  // 0x80982A
    {
        WriteRegWord(VTIMEL, 0);
        WriteRegWord(HTIMEL, 152);
        *(ushort*)Ptr(ref reg_NMITIMEN) |= 0x30;
    }

    public static void EnableIrqInterruptsNow()  // 0x809841
    {
        WriteRegWord(VTIMEL, 0);
        WriteRegWord(HTIMEL, 152);
        *(ushort*)Ptr(ref reg_NMITIMEN) |= 0x30;
        WriteReg(NMITIMEN, reg_NMITIMEN);
    }

    public static void DisableIrqInterrupts()  // 0x80985F
    {
        *(ushort*)Ptr(ref reg_NMITIMEN) &= 0xffcf;
    }

    public static void Vector_IRQ()
    {
        kIrqHandlers[Within(cur_irq_handler >> 1, kIrqHandlers.Length)]();
    }

    public static void AddMissilesToHudTilemap()
    {
        if ((hud_tilemap[10] & 0x3FF) == 15)
        {
            hud_tilemap[10] = kHudTilemaps_Missiles[0];
            hud_tilemap[11] = kHudTilemaps_Missiles[1];
            hud_tilemap[12] = kHudTilemaps_Missiles[2];
            hud_tilemap[42] = kHudTilemaps_Missiles[3];
            hud_tilemap[43] = kHudTilemaps_Missiles[4];
            hud_tilemap[44] = kHudTilemaps_Missiles[5];
        }
    }

    public static void AddSuperMissilesToHudTilemap()  // 0x809A0E
    {
        AddToTilemapInner(0x1C, (ushort*)RomPtr(0x80, addr_kHudTilemaps_Missiles + 12));
    }

    public static void AddPowerBombsToHudTilemap()  // 0x809A1E
    {
        AddToTilemapInner(0x22, (ushort*)RomPtr(0x80, addr_kHudTilemaps_Missiles + 20));
    }

    public static void AddGrappleToHudTilemap()  // 0x809A2E
    {
        AddToTilemapInner(0x28, (ushort*)RomPtr(0x80, addr_kHudTilemaps_Missiles + 28));
    }

    public static void AddXrayToHudTilemap()  // 0x809A3E
    {
        AddToTilemapInner(0x2E, (ushort*)RomPtr(0x80, addr_kHudTilemaps_Missiles + 36));
    }

    public static void AddToTilemapInner(ushort k, ushort* j)  // 0x809A4C
    {
        int v2 = k >> 1;
        if ((hud_tilemap[v2] & 0x3FF) == 15)
        {
            hud_tilemap[v2] = j[0];
            hud_tilemap[v2 + 1] = j[1];
            hud_tilemap[v2 + 32] = j[2];
            hud_tilemap[v2 + 33] = j[3];
        }
    }

    private static readonly StartDmaCopy* unk_809A8F = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x988b, bank = 0x80 }, das = 0x0040 }], 1, at: 0x809A8F);
    public static void InitializeHud()  // 0x809A79
    {
        WriteRegWord(VMADDL, addr_unk_605800);
        WriteRegWord(VMAIN, 0x80);
        SetupDmaTransfer(unk_809A8F);
        WriteReg(MDMAEN, 2);
        for (int i = 0; i != 192; i += 2)
            hud_tilemap[i >> 1] = kHudTilemaps_Row1to3[i >> 1];
        if ((equipped_items & 0x8000) != 0)
            AddXrayToHudTilemap();
        if ((equipped_items & 0x4000) != 0)
            AddGrappleToHudTilemap();
        if (samus_max_missiles != 0)
            AddMissilesToHudTilemap();
        if (samus_max_super_missiles != 0)
            AddSuperMissilesToHudTilemap();
        if (samus_max_power_bombs != 0)
            AddPowerBombsToHudTilemap();
        samus_prev_health = 0;
        samus_prev_missiles = 0;
        samus_prev_super_missiles = 0;
        samus_prev_power_bombs = 0;
        samus_prev_hud_item_index = 0;
        InitializeMiniMapBroken();
        if (samus_max_missiles != 0)
            DrawThreeHudDigits(addrl_kDigitTilesetsWeapon, samus_missiles, 0x94);
        if (samus_max_super_missiles != 0)
            DrawTwoHudDigits(addrl_kDigitTilesetsWeapon, samus_super_missiles, 0x9C);
        if (samus_max_power_bombs != 0)
            DrawTwoHudDigits(addrl_kDigitTilesetsWeapon, samus_power_bombs, 0xA2);
        ToggleHudItemHighlight(hud_item_index, 0x1000);
        ToggleHudItemHighlight(samus_prev_hud_item_index, 0x1400);
        HandleHudTilemap();
    }

    public static void HandleHudTilemap()  // 0x809B44
    {
        if (reserve_health_mode == 1)
        {
            ushort* v1 = (ushort*)RomPtr(0x80, addr_kHudTilemaps_AutoReserve);
            if (samus_reserve_health == 0)
                v1 += 6;
            hud_tilemap[8] = v1[0];
            hud_tilemap[9] = v1[1];
            hud_tilemap[40] = v1[2];
            hud_tilemap[41] = v1[3];
            hud_tilemap[72] = v1[4];
            hud_tilemap[73] = v1[5];
        }
        if (samus_health != samus_prev_health)
        {
            samus_prev_health = samus_health;
            ushort r20 = SnesDivide(samus_health, 100);
            ushort r18 = SnesModulus(samus_health, 100);
            int v2 = 0;
            int n = SnesDivide(samus_max_health, 100) + 1;
            do
            {
                if (--n == 0)
                    break;
                ushort v3 = 13360;
                if (r20 != 0)
                {
                    --r20;
                    v3 = 10289;
                }
                hud_tilemap[kEnergyTankIconTilemapOffsets[v2 >> 1] >> 1] = v3;
                v2 += 2;
            }
            while ((short)(v2 - 28) < 0);
            DrawTwoHudDigits(addrl_kDigitTilesetsHealth, r18, 0x8C);
        }
        if (samus_max_missiles != 0 && samus_missiles != samus_prev_missiles)
        {
            samus_prev_missiles = samus_missiles;
            DrawThreeHudDigits(addrl_kDigitTilesetsWeapon, samus_missiles, Code(0x809C10, 0x94));
        }
        if (samus_max_super_missiles != 0 && samus_super_missiles != samus_prev_super_missiles)
        {
            samus_prev_super_missiles = samus_super_missiles;
            if ((joypad_dbg_flags & 0x1F40) != 0)
                DrawThreeHudDigits(addrl_kDigitTilesetsWeapon, samus_prev_super_missiles, 0x9C);
            else
                DrawTwoHudDigits(addrl_kDigitTilesetsWeapon, samus_prev_super_missiles, 0x9C);
        }
        if (samus_max_power_bombs != 0 && samus_power_bombs != samus_prev_power_bombs)
        {
            samus_prev_power_bombs = samus_power_bombs;
            DrawTwoHudDigits(addrl_kDigitTilesetsWeapon, samus_power_bombs, 0xA2);
        }
        if (hud_item_index != samus_prev_hud_item_index)
        {
            ToggleHudItemHighlight(hud_item_index, Code(0x809C5D, 0x1000));
            ToggleHudItemHighlight(samus_prev_hud_item_index, 0x1400);
            samus_prev_hud_item_index = hud_item_index;
            if (samus_movement_type != 3 && samus_movement_type != 20 && grapple_beam_function == 0xC4F0 && time_is_frozen_flag == 0)
                QueueSfx1_Max6(0x39);
        }
        ushort v4 = 5120;
        if ((nmi_frame_counter_byte & 0x10) != 0)
            v4 = 4096;
        ToggleHudItemHighlight(samus_auto_cancel_hud_item_index, v4);
        ushort v5 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 192;
        v5 += 2;
        gVramWriteEntry(v5)->size = Addr16(hud_tilemap);
        v5 += 2;
        gVramWriteEntry(v5++)->size = 126;
        gVramWriteEntry(v5)->size = addr_unk_605820;
        vram_write_queue_tail = (ushort)(v5 + 2);
    }

    public static void ToggleHudItemHighlight(ushort a, ushort k)  // 0x809CEA
    {
        short v2;
        hud_item_tilemap_palette_bits = k;
        v2 = (short)(a - 1);
        if (v2 >= 0)
        {
            int v3 = kHudItemTilemapOffsets[v2] >> 1;
            if (hud_tilemap[v3] != 11279)
                hud_tilemap[v3] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3] & 0xE3FF);
            if (hud_tilemap[v3 + 1] != 11279)
                hud_tilemap[v3 + 1] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3 + 1] & 0xE3FF);
            if (hud_tilemap[v3 + 32] != 11279)
                hud_tilemap[v3 + 32] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3 + 32] & 0xE3FF);
            if (hud_tilemap[v3 + 33] != 11279)
                hud_tilemap[v3 + 33] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3 + 33] & 0xE3FF);
            if (2 * v2 == 0)
            {
                if (hud_tilemap[v3 + 2] != 11279)
                    hud_tilemap[v3 + 2] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3 + 2] & 0xE3FF);
                if (hud_tilemap[v3 + 34] != 11279)
                    hud_tilemap[v3 + 34] = (ushort)(hud_item_tilemap_palette_bits | hud_tilemap[v3 + 34] & 0xE3FF);
            }
        }
    }

    public static void DrawThreeHudDigits(uint addr, ushort a, ushort k)  // 0x809D78
    {
        hud_tilemap[k >> 1] = Word(RomPtr(addr + (uint)(2 * (a / 100))));
        DrawTwoHudDigits(addr, (ushort)(a % 100), (ushort)(k + 2));
    }

    public static void DrawTwoHudDigits(uint addr, ushort a, ushort k)  // 0x809D98
    {
        int v3 = k >> 1;
        hud_tilemap[v3] = Word(RomPtr(addr + (uint)(2 * (a / 10))));
        hud_tilemap[v3 + 1] = Word(RomPtr(addr + (uint)(2 * (a % 10))));
    }

    public static byte ProcessTimer()
    {
        return kTimerProcessFuncs[Within((byte)timer_status, kTimerProcessFuncs.Length)]();
    }

    public static byte ProcessTimer_CeresStart()  // 0x809E09
    {
        ClearTimerRam();
        SetTimerMinutes(Code(0x809E0D, 0x100));
        timer_status = 0x8003;
        return 0;
    }

    public static byte ProcessTimer_Empty()  // 0x809E1A
    {
        return 0;
    }

    public static byte ProcessTimer_MotherBrainStart()  // 0x809E1C
    {
        ClearTimerRam();
        SetTimerMinutes(Code(0x809E20, 0x300));
        timer_status = 0x8003;
        return 0;
    }

    public static byte ProcessTimer_InitialDelay()  // 0x809E2F
    {
        Lo(ref timer_x_pos) = (byte)(timer_x_pos + 1);
        if ((byte)timer_x_pos >= 0x10)
            Lo(ref timer_status) = (byte)(timer_status + 1);
        return 0;
    }

    public static byte ProcessTimer_MovementDelayed()  // 0x809E41
    {
        Lo(ref timer_x_pos) = (byte)(timer_x_pos + 1);
        if ((byte)timer_x_pos >= 0x60)
        {
            Lo(ref timer_x_pos) = 0;
            Lo(ref timer_status) = (byte)(timer_status + 1);
        }
        return ProcessTimer_Decrement();
    }

    public static byte ProcessTimer_MovingIntoPlace()  // 0x809E58
    {
        int v0 = 0;
        ushort v1 = (ushort)(timer_x_pos + 224);
        if ((ushort)(timer_x_pos + 224) >= 0xDC00)
        {
            v0 = 1;
            v1 = 0xdc00;
        }
        timer_x_pos = v1;
        ushort v2 = (ushort)(timer_y_pos - 193);
        if ((ushort)(timer_y_pos - 193) < 0x3000)
        {
            ++v0;
            v2 = 12288;
        }
        timer_y_pos = v2;
        if (v0 == 2)
            ++timer_status;
        return ProcessTimer_Decrement();
    }

    public static void SetTimerMinutes(ushort a)  // 0x809E8C
    {
        *(ushort*)Ptr(ref timer_centiseconds) = 0;
        *(ushort*)Ptr(ref timer_seconds) = a;
    }

    public static void ClearTimerRam()  // 0x809E93
    {
        timer_x_pos = 0x8000;
        timer_y_pos = 0x8000;
        *(ushort*)Ptr(ref timer_centiseconds) = 0;
        *(ushort*)Ptr(ref timer_seconds) = 0;
        timer_status = 0;
    }

    public static bool DecrementDecimal(byte* number, byte value)
    {
        int result = (*number & 0xf) + (~value & 0xf) + 1;
        if (result < 0x10)
            result = result - 0x6 & (result - 0x6 < 0 ? 0xf : 0x1f);
        result = (*number & 0xf0) + (~value & 0xf0) + result;
        if (result < 0x100)
            result -= 0x60;
        *number = (byte)result;
        return result < 0x100;
    }

    private static readonly ConstTable<byte> kTimerCentisecondDecrements = Table<byte>([
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2,
        2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1,
        2, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2,
        2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
    ], at: 0x809EEC);
    public static byte ProcessTimer_Decrement()  // 0x809EA9
    {
        if (DecrementDecimal(Ptr(ref timer_centiseconds), kTimerCentisecondDecrements[nmi_frame_counter_word & 0x7f]))
            if (DecrementDecimal(Ptr(ref timer_seconds), 1))
                if (DecrementDecimal(Ptr(ref timer_minutes), 1))
                {
                    timer_centiseconds = 0;
                    timer_seconds = 0;
                    timer_minutes = 0;
                }
                else
                    timer_seconds = 0x59;
        return (byte)((timer_centiseconds | timer_seconds | timer_minutes) == 0 ? 1 : 0);
    }

    public static void DrawTimer()  // 0x809F6C
    {
        DrawTimerSpritemap(0, addr_word_80A060);
        DrawTwoTimerDigits(*(ushort*)Ptr(ref timer_minutes), 0xFFE4);
        DrawTwoTimerDigits(*(ushort*)Ptr(ref timer_seconds), 0xFFFC);
        DrawTwoTimerDigits(*(ushort*)Ptr(ref timer_centiseconds), 0x14);
    }

    public static void DrawTwoTimerDigits(ushort a, ushort k)  // 0x809F95
    {
        DrawTimerSpritemap(k, kTimerDigitsSpritemapPtr[(a & 0xF0) >> 4]);
        DrawTimerSpritemap((ushort)(k + 8), kTimerDigitsSpritemapPtr[a & 0xF]);
    }

    public static void DrawTimerSpritemap(ushort a, ushort j)  // 0x809FB3
    {
        DrawSpritemap(0x80, j, (ushort)(a + (byte)(timer_x_pos >> 8)), (byte)(timer_y_pos >> 8), 2560);
    }

    public static byte StartGameplay_Async()  // 0x80A07B
    {
        switch (coroutine_state_2)
        {
            case 0:
                WriteRegWord(MDMAEN, 0);
                scrolling_finished_hook = 0;
                music_data_index = 0;
                music_track_index = 0;
                timer_status = 0;
                ResetSoundQueues();
                debug_disable_sounds = 0xffff;
                DisableNMI();
                DisableIrqInterrupts();
                LoadDestinationRoomThings();
                goto case 1;
            case 1:
                if (Play20FramesOfMusic_Async() != 0)
                {
                    coroutine_state_2 = 1;
                    return 1;
                }
                ClearAnimtiles();
                WaitUntilEndOfVblankAndClearHdma();
                InitializeSpecialEffectsForNewRoom();
                ClearPLMs();
                ClearEprojs();
                ClearPaletteFXObjects();
                UpdateBeamTilesAndPalette();
                LoadColorsForSpritesBeamsAndEnemies();
                LoadEnemies();
                LoadRoomMusic();
                goto case 2;
            case 2:
                if (Play20FramesOfMusic_Async() != 0)
                {
                    coroutine_state_2 = 2;
                    return 1;
                }
                UpdateMusicTrackIndex();
                NullFunc();
                ClearBG2Tilemap();
                LoadLevelDataAndOtherThings();
                LoadFXHeader();
                LoadLibraryBackground();
                CalculateLayer2Xpos();
                CalculateLayer2Ypos();
                bg2_x_scroll = layer2_x_pos;
                bg2_y_scroll = layer2_y_pos;
                CalculateBgScrolls();
                DisplayViewablePartOfRoom();
                EnableNMI();
                irqhandler_next_handler = (ushort)(room_loading_irq_handler == 0 ? 4 : room_loading_irq_handler);
                EnableIrqInterrupts();
                goto case 3;
            case 3:
                if (Play20FramesOfMusic_Async() != 0)
                {
                    coroutine_state_2 = 3;
                    return 1;
                }
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x08, field_1 = 0x08, field_2 = 0xb7eb });
                door_transition_function = Low(Fn.DoorTransition_FadeInScreenAndFinish);
                break;
        }
        coroutine_state_2 = 0;
        return 0;
    }

    public static byte Play20FramesOfMusic_Async()  // 0x80A12B
    {
        switch (coroutine_state_3)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            default: goto end_1;
        }
        case_1_0:
        ;
        EnableNMI();
        my_counter = 0;
        again_2:
        ;
        if (!(my_counter != 20))
            goto end_2;
        HandleMusicQueue();
        case_1_1:
        ;
        if (WaitForNMI_Async() != 0)
        {
            coroutine_state_3 = 1;
            return 1;
        }
        ;
        my_counter++;
        goto again_2;
        end_2:
        ;
        DisableNMI();
        end_1:
        ;
        coroutine_state_3 = 0;
        return 0;
    }

    public static void ResumeGameplay()  // 0x80A149
    {
        WriteRegWord(MDMAEN, 0);
        DisableNMI();
        DisableIrqInterrupts();
        LoadCRETilesTilesetTilesAndPalette();
        LoadLibraryBackground();
        DisplayViewablePartOfRoom();
        LoadRoomPlmGfx();
        EnableNMI();
        EnableIrqInterrupts();
    }

    public static void DisplayViewablePartOfRoom()  // 0x80A176
    {
        int v1;
        int v2;
        int v3;
        v1 = reg_BG1SC - reg_BG2SC << 8;
        size_of_bg2 = (ushort)(v1 & 0xF800);
        CalculateBgScrollAndLayerPositionBlocks();
        v2 = 0;
        do
        {
            v3 = v2;
            blocks_to_update_x_block = layer1_x_block;
            blocks_to_update_y_block = layer1_y_block;
            vram_blocks_to_update_x_block = bg1_x_block;
            vram_blocks_to_update_y_block = bg1_y_block;
            UploadLevelDataColumn();
            if ((layer2_scroll_x & 1) == 0)
            {
                blocks_to_update_x_block = layer2_x_block;
                blocks_to_update_y_block = layer2_y_block;
                vram_blocks_to_update_x_block = bg2_x_block;
                vram_blocks_to_update_y_block = bg2_y_block;
                UploadBackgroundDataColumn();
            }
            NMI_ProcessVramWriteQueue();
            ++layer1_x_block;
            ++bg1_x_block;
            ++layer2_x_block;
            ++bg2_x_block;
            ++v2;
        }
        while (v3 != 16);
    }

    public static void QueueClearingOfFxTilemap()  // 0x80A211
    {
        for (int i = 3838; i >= 0; i -= 2)
            *(ushort*)((byte*)ram4000.xray_tilemaps + (ushort)i) = Code(0x80A214, 6222);
        ushort v1 = vram_write_queue_tail;
        VramWriteEntry* v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = 3840;
        v2->src.addr = Addr16(Ptr(ref ram4000));
        *(ushort*)&v2->src.bank = 126;
        v2->vram_dst = addr_unk_605880;
        vram_write_queue_tail = (ushort)(v1 + 7);
    }

    public static void ClearBG2Tilemap()  // 0x80A23F
    {
        WriteRegWord(VMADDL, 0x4800);
        WriteRegWord(DMAP1, 0x1808);
        WriteRegWord(A1T1L, 0xA29A);
        WriteRegWord(A1B1, 0x80);
        WriteRegWord(DAS1L, 0x800);
        WriteReg(VMAIN, 0);
        WriteReg(MDMAEN, 2);
        WriteRegWord(VMADDL, 0x4800);
        WriteRegWord(DMAP1, 0x1908);
        WriteRegWord(A1T1L, 0xA29A);
        WriteRegWord(A1B1, 0x80);
        WriteRegWord(DAS1L, 0x800);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static void ClearFXTilemap()  // 0x80A29C
    {
        WriteRegWord(VMADDL, 0x5880);
        WriteRegWord(DMAP1, 0x1808);
        WriteRegWord(A1T1L, 0xA2F7);
        WriteRegWord(A1B1, 0x80);
        WriteRegWord(DAS1L, 0x780);
        WriteReg(VMAIN, 0);
        WriteReg(MDMAEN, 2);
        WriteRegWord(VMADDL, 0x5880);
        WriteRegWord(DMAP1, 0x1908);
        WriteRegWord(A1T1L, 0xA2F8);
        WriteRegWord(A1B1, 0x80);
        WriteRegWord(DAS1L, 0x780);
        WriteReg(VMAIN, 0x80);
        WriteReg(MDMAEN, 2);
    }

    public static byte CalculateLayer2Xpos()  // 0x80A2F9
    {
        if (layer2_scroll_x == 0)
        {
            layer2_x_pos = layer1_x_pos;
            return 0;
        }
        if (layer2_scroll_x != 1)
        {
            int t = layer2_scroll_x & 0xFE;
            byte var933 = (byte)(t * (byte)layer1_x_pos >> 8);
            layer2_x_pos = (ushort)(t * (byte)(layer1_x_pos >> 8) + var933);
            return 0;
        }
        return 1;
    }

    public static byte CalculateLayer2Ypos()  // 0x80A33A
    {
        if (layer2_scroll_y == 0)
        {
            layer2_y_pos = layer1_y_pos;
            return 0;
        }
        if (layer2_scroll_y != 1)
        {
            int t = layer2_scroll_y & 0xFE;
            byte var933 = (byte)(t * (byte)layer1_y_pos >> 8);
            layer2_y_pos = (ushort)(t * (byte)(layer1_y_pos >> 8) + var933);
            return 0;
        }
        return 1;
    }

    public static void CalculateBgScrolls()  // 0x80A37B
    {
        reg_BG1HOFS = (ushort)(bg1_x_offset + layer1_x_pos);
        reg_BG1VOFS = (ushort)(bg1_y_offset + layer1_y_pos);
        reg_BG2HOFS = (ushort)(bg2_x_scroll + layer2_x_pos);
        reg_BG2VOFS = (ushort)(bg2_y_scroll + layer2_y_pos);
    }

    public static void UpdateScrollVarsUpdateMap()  // 0x80A3A0
    {
        CalculateBgScrolls();
        UpdateBgGraphicsWhenScrolling();
    }

    public static void CalculateLayer2PosAndScrollsWhenScrolling()  // 0x80A3AB
    {
        if (time_is_frozen_flag == 0)
        {
            reg_BG1HOFS = (ushort)(bg1_x_offset + layer1_x_pos);
            reg_BG1VOFS = (ushort)(bg1_y_offset + layer1_y_pos);
            if (CalculateLayer2Xpos() == 0)
                reg_BG2HOFS = (ushort)(bg2_x_scroll + layer2_x_pos);
            if (CalculateLayer2Ypos() == 0)
                reg_BG2VOFS = (ushort)(bg2_y_scroll + layer2_y_pos);
            UpdateBgGraphicsWhenScrolling();
        }
    }

    public static void UpdateBgGraphicsWhenScrolling()  // 0x80A3DF
    {
        CalculateBgScrollAndLayerPositionBlocks();
        int v0 = 0;
        bool v1 = (short)(layer1_x_block - previous_layer1_x_block) < 0;
        if (layer1_x_block != previous_layer1_x_block)
        {
            previous_layer1_x_block = layer1_x_block;
            if (!v1)
                v0 = 16;
            blocks_to_update_x_block = (ushort)(layer1_x_block + v0);
            vram_blocks_to_update_x_block = (ushort)(bg1_x_block + v0);
            blocks_to_update_y_block = layer1_y_block;
            vram_blocks_to_update_y_block = bg1_y_block;
            UploadLevelDataColumn();
        }
        if ((layer2_scroll_x & 1) == 0)
        {
            int v2 = 0;
            bool v3 = (short)(layer2_x_block - previous_layer2_x_block) < 0;
            if (layer2_x_block != previous_layer2_x_block)
            {
                previous_layer2_x_block = layer2_x_block;
                if (!v3)
                    v2 = 16;
                blocks_to_update_x_block = (ushort)(layer2_x_block + v2);
                vram_blocks_to_update_x_block = (ushort)(bg2_x_block + v2);
                blocks_to_update_y_block = layer2_y_block;
                vram_blocks_to_update_y_block = bg2_y_block;
                UploadBackgroundDataColumn();
            }
        }
        int v4 = 1;
        bool v5 = (short)(layer1_y_block - previous_layer1_y_block) < 0;
        if (layer1_y_block != previous_layer1_y_block)
        {
            previous_layer1_y_block = layer1_y_block;
            if (!v5)
                v4 = 15;
            blocks_to_update_y_block = (ushort)(layer1_y_block + v4);
            vram_blocks_to_update_y_block = (ushort)(bg1_y_block + v4);
            blocks_to_update_x_block = layer1_x_block;
            vram_blocks_to_update_x_block = bg1_x_block;
            UpdateLevelDataRow();
        }
        if ((layer2_scroll_y & 1) == 0)
        {
            int v6 = 1;
            bool v7 = (short)(layer2_y_block - previous_layer2_y_block) < 0;
            if (layer2_y_block != previous_layer2_y_block)
            {
                previous_layer2_y_block = layer2_y_block;
                if (!v7)
                    v6 = 15;
                blocks_to_update_y_block = (ushort)(layer2_y_block + v6);
                vram_blocks_to_update_y_block = (ushort)(bg2_y_block + v6);
                blocks_to_update_x_block = layer2_x_block;
                vram_blocks_to_update_x_block = bg2_x_block;
                UpdateBackgroundDataRow();
            }
        }
    }

    public static void CalculateBgScrollAndLayerPositionBlocks()  // 0x80A4BB
    {
        bg1_x_block = (ushort)(reg_BG1HOFS >> 4);
        bg2_x_block = (ushort)(reg_BG2HOFS >> 4);
        ushort v0 = (ushort)(layer1_x_pos >> 4);
        if ((layer1_x_pos >> 4 & 0x800) != 0)
            v0 |= 0xF000;
        layer1_x_block = v0;
        ushort v1 = (ushort)(layer2_x_pos >> 4);
        if ((layer2_x_pos >> 4 & 0x800) != 0)
            v1 |= 0xF000;
        layer2_x_block = v1;
        bg1_y_block = (ushort)(reg_BG1VOFS >> 4);
        bg2_y_block = (ushort)(reg_BG2VOFS >> 4);
        ushort v2 = (ushort)(layer1_y_pos >> 4);
        if ((layer1_y_pos >> 4 & 0x800) != 0)
            v2 |= 0xF000;
        layer1_y_block = v2;
        ushort v3 = (ushort)(layer2_y_pos >> 4);
        if ((layer2_y_pos >> 4 & 0x800) != 0)
            v3 |= 0xF000;
        layer2_y_block = v3;
    }

    public static void HandleAutoscrolling_X()  // 0x80A528
    {
        short v1;
        short v3;
        short v6;
        ushort v4;
        ushort var933;
        if (time_is_frozen_flag == 0)
        {
            ushort var939 = layer1_x_pos;
            if ((layer1_x_pos & 0x8000) != 0)
                layer1_x_pos = 0;
            ushort v0 = swap16((ushort)(room_width_in_scrolls - 1));
            if (v0 < layer1_x_pos)
                layer1_x_pos = v0;
            v1 = (byte)(layer1_x_pos >> 8);
            ushort v2 = (ushort)(Mult8x8((byte)((ushort)(layer1_y_pos + 128) >> 8), (byte)room_width_in_scrolls) + v1);
            if (scrolls[v2] != 0)
            {
                if (scrolls[(ushort)(v2 + 1)] != 0)
                    return;
                var933 = (ushort)(layer1_x_pos & 0xFF00);
                ushort v5 = (ushort)(var939 - absolute_moved_last_frame_x - 2);
                if ((short)(v5 - (layer1_x_pos & 0xFF00)) < 0)
                    v4 = var933;
                else
                {
                    var939 = v5;
                    v6 = (byte)(var939 >> 8);
                    if (scrolls[(ushort)(Mult8x8((byte)((ushort)(layer1_y_pos + 128) >> 8), (byte)room_width_in_scrolls) + v6)] != 0)
                        v4 = var939;
                    else
                        v4 = (ushort)((var939 & 0xFF00) + 256);
                }
            }
            else
            {
                var933 = (ushort)((layer1_x_pos & 0xFF00) + 256);
                if ((ushort)(absolute_moved_last_frame_x + var939 + 2) >= var933)
                    v4 = var933;
                else
                {
                    var939 += (ushort)(absolute_moved_last_frame_x + 2);
                    v3 = (byte)((byte)(var939 >> 8) + 1);
                    if (scrolls[(ushort)(Mult8x8((byte)((ushort)(layer1_y_pos + 128) >> 8), (byte)room_width_in_scrolls) + v3)] != 0)
                        v4 = var939;
                    else
                        v4 = (ushort)(var939 & 0xFF00);
                }
            }
            layer1_x_pos = v4;
        }
    }

    public static void HandleScrollingWhenTriggeringScrollRight()  // 0x80A641
    {
        short v1;
        ushort var939 = layer1_x_pos;
        if ((short)(ideal_layer1_xpos - layer1_x_pos) < 0)
        {
            layer1_x_pos = ideal_layer1_xpos;
            layer1_x_subpos = 0;
        }
        ushort v0 = swap16((ushort)(room_width_in_scrolls - 1));
        if (v0 >= layer1_x_pos)
        {
            v1 = (byte)(layer1_x_pos >> 8);
            ushort RegWord = Mult8x8((byte)((ushort)(layer1_y_pos + 128) >> 8), (byte)room_width_in_scrolls);
            if (scrolls[(ushort)(RegWord + 1 + v1)] == 0)
            {
                ushort var933 = (ushort)(layer1_x_pos & 0xFF00);
                ushort v4 = (ushort)(var939 - absolute_moved_last_frame_x - 2);
                if ((short)(v4 - (layer1_x_pos & 0xFF00)) < 0)
                    v4 = var933;
                layer1_x_pos = v4;
            }
        }
        else
            layer1_x_pos = v0;
    }

    public static void HandleScrollingWhenTriggeringScrollLeft()  // 0x80A6BB
    {
        short v0;
        ushort var939 = layer1_x_pos;
        if ((short)(layer1_x_pos - ideal_layer1_xpos) < 0)
        {
            layer1_x_pos = ideal_layer1_xpos;
            layer1_x_subpos = 0;
        }
        if ((layer1_x_pos & 0x8000) == 0)
        {
            v0 = (byte)(layer1_x_pos >> 8);
            ushort prod = Mult8x8((byte)((ushort)(layer1_y_pos + 128) >> 8), (byte)room_width_in_scrolls);
            if (scrolls[(ushort)(prod + v0)] == 0)
            {
                ushort var933 = (ushort)((layer1_x_pos & 0xFF00) + 256);
                ushort v1 = (ushort)(absolute_moved_last_frame_x + var939 + 2);
                if (v1 >= var933)
                    v1 = var933;
                layer1_x_pos = v1;
            }
        }
        else
            layer1_x_pos = 0;
    }

    public static void HandleAutoscrolling_Y()  // 0x80A731
    {
        short v1;
        short v2;
        short v4;
        short v7;
        short v10;
        ushort v8;
        if (time_is_frozen_flag == 0)
        {
            ushort v0 = 0;
            v1 = (short)((ushort)(layer1_x_pos + 128) >> 8);
            ushort r20 = (ushort)(Mult8x8((byte)(layer1_y_pos >> 8), (byte)room_width_in_scrolls) + v1);
            if (scrolls[r20] != 1)
                v0 = 31;
            ushort var933 = v0;
            ushort var939 = layer1_y_pos;
            if ((layer1_y_pos & 0x8000) != 0)
                layer1_y_pos = 0;
            ((byte*)&v2)[0] = (byte)((ushort)(room_height_in_scrolls - 1) >> 8);
            ((byte*)&v2)[1] = (byte)(room_height_in_scrolls - 1);
            ushort v3 = (ushort)(var933 + v2);
            if (v3 < layer1_y_pos)
                layer1_y_pos = v3;
            v4 = (short)((ushort)(layer1_x_pos + 128) >> 8);
            ushort v5 = (ushort)(Mult8x8((byte)(layer1_y_pos >> 8), (byte)room_width_in_scrolls) + v4);
            if (scrolls[v5] == 0)
            {
                ushort var935 = (ushort)((layer1_y_pos & 0xFF00) + 256);
                ushort v6 = (ushort)(absolute_moved_last_frame_y + var939 + 2);
                if (v6 >= var935)
                    v8 = var935;
                else
                {
                    var939 += (ushort)(absolute_moved_last_frame_y + 2);
                    v7 = (short)((ushort)(layer1_x_pos + 128) >> 8);
                    ushort prod = Mult8x8((byte)((byte)(v6 >> 8) + 1), (byte)room_width_in_scrolls);
                    if (scrolls[(ushort)(prod + v7)] != 0)
                        v8 = var939;
                    else
                        v8 = (ushort)(var939 & 0xFF00);
                }
                layer1_y_pos = v8;
                return;
            }
            if (scrolls[(ushort)(room_width_in_scrolls + v5)] == 0)
            {
                ushort var937 = (ushort)(var933 + (layer1_y_pos & 0xFF00));
                if (var937 < layer1_y_pos)
                {
                    ushort v9 = (ushort)(var939 - absolute_moved_last_frame_y - 2);
                    if ((short)(v9 - var937) < 0)
                        v8 = var937;
                    else
                    {
                        var939 = v9;
                        ushort prod = Mult8x8((byte)(v9 >> 8), (byte)room_width_in_scrolls);
                        v10 = (short)((ushort)(layer1_x_pos + 128) >> 8);
                        if (scrolls[(ushort)(prod + v10)] != 0)
                            v8 = var939;
                        else
                            v8 = (ushort)((var939 & 0xFF00) + 256);
                    }
                    layer1_y_pos = v8;
                    return;
                }
            }
        }
    }

    public static void HandleScrollingWhenTriggeringScrollDown()  // 0x80A893
    {
        ushort var939 = layer1_y_pos;
        int v0 = 0;
        ushort prod = Mult8x8((byte)(layer1_y_pos >> 8), (byte)room_width_in_scrolls);
        ushort v1 = (ushort)((ushort)(layer1_x_pos + 128) >> 8);
        ushort r20 = (ushort)(prod + v1);
        if (scrolls[r20] != 1)
            v0 = 31;
        ushort var933 = (ushort)v0;
        if ((short)(ideal_layer1_ypos - layer1_y_pos) < 0)
        {
            layer1_y_pos = ideal_layer1_ypos;
            layer1_y_subpos = 0;
        }
        ushort v2 = swap16((ushort)(room_height_in_scrolls - 1));
        ushort var937 = (ushort)(var933 + v2);
        if ((ushort)(var933 + v2) < layer1_y_pos || scrolls[(ushort)(room_width_in_scrolls + r20)] == 0 && After(var937 = (ushort)(var933 + (layer1_y_pos & 0xFF00)), var937 < layer1_y_pos))
        {
            ushort v3 = (ushort)(var939 - absolute_moved_last_frame_y - 2);
            if ((short)(v3 - var937) < 0)
                v3 = var937;
            layer1_y_pos = v3;
        }
    }

    public static void HandleScrollingWhenTriggeringScrollUp()  // 0x80A936
    {
        short v0;
        ushort var939 = layer1_y_pos;
        if ((short)(layer1_y_pos - ideal_layer1_ypos) < 0)
        {
            layer1_y_pos = ideal_layer1_ypos;
            layer1_y_subpos = 0;
        }
        if ((layer1_y_pos & 0x8000) == 0)
        {
            ushort prod = Mult8x8((byte)(layer1_y_pos >> 8), (byte)room_width_in_scrolls);
            v0 = (short)((ushort)(layer1_x_pos + 128) >> 8);
            if (scrolls[(ushort)(prod + v0)] == 0)
            {
                ushort var933 = (ushort)((layer1_y_pos & 0xFF00) + 256);
                ushort v1 = (ushort)(absolute_moved_last_frame_y + var939 + 2);
                if (v1 >= var933)
                    v1 = var933;
                layer1_y_pos = v1;
            }
        }
        else
            layer1_y_pos = 0;
    }

    public static void DebugScrollPosSaveLoad()  // 0x80A9AC
    {
        if ((joypad2_new_keys & 0x40) != 0)
            ++debug_saveload_scrollpos_toggle;
        if ((debug_saveload_scrollpos_toggle & 1) != 0)
        {
            layer1_x_pos = debug_saved_xscroll;
            layer1_y_pos = debug_saved_yscroll;
        }
        else
        {
            debug_saved_xscroll = layer1_x_pos;
            debug_saved_yscroll = layer1_y_pos;
        }
    }

    public static void UploadBackgroundDataColumn()  // 0x80A9D6
    {
        UpdateLevelOrBackgroundDataColumn(0x1c);
    }

    public static void UploadLevelDataColumn()  // 0x80A9DB
    {
        UpdateLevelOrBackgroundDataColumn(0);
    }

    public static void UpdateLevelOrBackgroundDataColumn(ushort k)  // 0x80A9DE
    {
        if (irq_enable_mode7 != 0)
            return;
        ushort prod = Mult8x8((byte)blocks_to_update_y_block, (byte)room_width_in_blocks);
        ushort v1 = blocks_to_update_x_block;
        ushort v2 = (ushort)(2 * (prod + v1) + 2);
        if (k != 0)
            v2 += 0x9600;
        ushort* r54 = (ushort*)(g_ram + 0x10000 + v2);
        ushort v3 = (ushort)(4 * vram_blocks_to_update_y_block & 0x3C);
        *(ushort*)((byte*)Ptr(ref bg1_update_col_wrapped_size) + k) = v3;
        *(ushort*)((byte*)Ptr(ref bg1_update_col_unwrapped_size) + k) = (ushort)((v3 ^ 0x3F) + 1);
        prod = Mult8x8((byte)(vram_blocks_to_update_y_block & 0xF), 0x40);
        ushort var935 = (ushort)(vram_blocks_to_update_x_block & 0x1F);
        ushort v4 = (ushort)(2 * var935);
        ushort var933 = (ushort)(prod + v4);
        ushort v5 = addr_unk_605000;
        if (var935 >= 0x10)
            v5 = addr_unk_6053E0;
        if (k != 0)
            v5 -= size_of_bg2;
        ushort var937 = v5;
        *(ushort*)((byte*)Ptr(ref bg1_update_col_unwrapped_dst) + k) = (ushort)(var933 + v5);
        *(ushort*)((byte*)Ptr(ref bg1_update_col_wrapped_dst) + k) = (ushort)(var935 + var935 + var937);
        ushort v6 = Addr16(bg1_column_update_tilemap_left_halves);
        ushort v7 = 0;
        if (k != 0)
        {
            v6 = Addr16(bg2_column_update_tilemap_left_halves);
            v7 = 264;
        }
        ushort v8 = (ushort)(*(ushort*)((byte*)Ptr(ref bg1_update_col_unwrapped_size) + k) + v6);
        *(ushort*)((byte*)Ptr(ref bg1_update_col_wrapped_left_src) + k) = v8;
        *(ushort*)((byte*)Ptr(ref bg1_update_col_wrapped_right_src) + k) = (ushort)(v8 + 64);
        var937 = v7;
        ushort t2 = k;
        ushort v9 = 0;
        ushort var939 = 16;
        do
        {
            ushort var93B = r54[v9 >> 1];
            ushort v10 = (ushort)(var93B & 0x3FF);
            ushort v17 = v9;
            ushort v11 = var937;
            ushort v12 = (ushort)(var93B & 0xC00);
            if ((var93B & 0xC00) != 0)
            {
                if (v12 == 1024)
                {
                    ushort v14 = (ushort)(var937 >> 1);
                    bg1_column_update_tilemap_left_halves[v14] = (ushort)(tile_table.tables[v10].top_right ^ 0x4000);
                    bg1_column_update_tilemap_right_halves[v14] = (ushort)(tile_table.tables[v10].top_left ^ 0x4000);
                    bg1_column_update_tilemap_left_halves[v14 + 1] = (ushort)(tile_table.tables[v10].bottom_right ^ 0x4000);
                    bg1_column_update_tilemap_right_halves[v14 + 1] = (ushort)(tile_table.tables[v10].bottom_left ^ 0x4000);
                }
                else
                {
                    ushort v15 = (ushort)(var937 >> 1);
                    ushort v16;
                    if (v12 == 2048)
                    {
                        bg1_column_update_tilemap_left_halves[v15] = (ushort)(tile_table.tables[v10].bottom_left ^ 0x8000);
                        bg1_column_update_tilemap_right_halves[v15] = (ushort)(tile_table.tables[v10].bottom_right ^ 0x8000);
                        bg1_column_update_tilemap_left_halves[v15 + 1] = (ushort)(tile_table.tables[v10].top_left ^ 0x8000);
                        v16 = (ushort)(tile_table.tables[v10].top_right ^ 0x8000);
                    }
                    else
                    {
                        bg1_column_update_tilemap_left_halves[v15] = (ushort)(tile_table.tables[v10].bottom_right ^ 0xC000);
                        bg1_column_update_tilemap_right_halves[v15] = (ushort)(tile_table.tables[v10].bottom_left ^ 0xC000);
                        bg1_column_update_tilemap_left_halves[v15 + 1] = (ushort)(tile_table.tables[v10].top_right ^ 0xC000);
                        v16 = (ushort)(tile_table.tables[v10].top_left ^ 0xC000);
                    }
                    bg1_column_update_tilemap_right_halves[v15 + 1] = v16;
                }
            }
            else
            {
                ushort v13 = (ushort)(var937 >> 1);
                bg1_column_update_tilemap_left_halves[v13] = tile_table.tables[v10].top_left;
                bg1_column_update_tilemap_right_halves[v13] = tile_table.tables[v10].top_right;
                bg1_column_update_tilemap_left_halves[v13 + 1] = tile_table.tables[v10].bottom_left;
                bg1_column_update_tilemap_right_halves[v13 + 1] = tile_table.tables[v10].bottom_right;
            }
            var937 = (ushort)(v11 + 4);
            v9 = (ushort)(room_width_in_blocks * 2 + v17);
            --var939;
        }
        while (var939 != 0);
        ++*(ushort*)((byte*)Ptr(ref bg1_update_col_enable) + t2);
    }

    public static void UpdateBackgroundDataRow()  // 0x80AB70
    {
        UpdateLevelOrBackgroundDataRow(0x1c);
    }

    public static void UpdateLevelDataRow()  // 0x80AB75
    {
        UpdateLevelOrBackgroundDataRow(0);
    }

    public static void UpdateLevelOrBackgroundDataRow(ushort v0)  // 0x80AB78
    {
        if (irq_enable_mode7 != 0)
            return;
        ushort prod = Mult8x8((byte)blocks_to_update_y_block, (byte)room_width_in_blocks);
        ushort v1 = blocks_to_update_x_block;
        ushort v2 = (ushort)(2 * (prod + v1) + 2);
        if (v0 != 0)
            v2 -= 27136;
        ushort* r54 = (ushort*)(g_ram + 0x10000 + v2);
        ushort var933 = (ushort)(vram_blocks_to_update_x_block & 0xF);
        *(ushort*)((byte*)Ptr(ref bg1_update_row_unwrapped_size) + v0) = (ushort)(4 * (16 - var933));
        *(ushort*)((byte*)Ptr(ref bg1_update_row_wrapped_size) + v0) = (ushort)(4 * (var933 + 1));
        prod = Mult8x8((byte)(vram_blocks_to_update_y_block & 0xF), 0x40);
        ushort var935 = (ushort)(vram_blocks_to_update_x_block & 0x1F);
        ushort v3 = (ushort)(2 * var935);
        var933 = (ushort)(prod + v3);
        ushort var937 = addr_unk_605400;
        ushort v4 = addr_unk_605000;
        if (var935 >= 0x10)
        {
            var937 = addr_unk_605000;
            v4 = addr_unk_6053E0;
        }
        if (v0 != 0)
            v4 -= size_of_bg2;
        *(ushort*)((byte*)Ptr(ref bg1_update_row_unwrapped_dst) + v0) = (ushort)(var933 + v4);
        ushort v5 = var937;
        if (v0 != 0)
            v5 = (ushort)(var937 - size_of_bg2);
        *(ushort*)((byte*)Ptr(ref bg1_update_row_wrapped_dst) + v0) = (ushort)(prod + v5);
        ushort v6 = Addr16(bg1_column_update_tilemap_top_halves);
        ushort v7 = 0;
        if (v0 != 0)
        {
            v6 = Addr16(bg2_column_update_tilemap_top_halves);
            v7 = 264;
        }
        ushort v8 = (ushort)(*(ushort*)((byte*)Ptr(ref bg1_update_row_unwrapped_size) + v0) + v6);
        *(ushort*)((byte*)Ptr(ref bg1_update_row_wrapped_top_src) + v0) = v8;
        *(ushort*)((byte*)Ptr(ref bg1_update_row_wrapped_bottom_src) + v0) = (ushort)(v8 + 68);
        var937 = v7;
        ushort t2 = v0;
        ushort v9 = 0;
        ushort var939 = 17;
        do
        {
            ushort var93B = r54[v9 >> 1];
            ushort v10 = (ushort)(var93B & 0x3FF);
            ushort v17 = v9;
            ushort v11 = var937;
            ushort v12 = (ushort)(var93B & 0xC00);
            if ((var93B & 0xC00) != 0)
            {
                if (v12 == 1024)
                {
                    ushort v14 = (ushort)(var937 >> 1);
                    bg1_column_update_tilemap_top_halves[v14] = (ushort)(tile_table.tables[v10].top_right ^ 0x4000);
                    bg1_column_update_tilemap_top_halves[v14 + 1] = (ushort)(tile_table.tables[v10].top_left ^ 0x4000);
                    bg1_column_update_tilemap_bottom_halves[v14] = (ushort)(tile_table.tables[v10].bottom_right ^ 0x4000);
                    bg1_column_update_tilemap_bottom_halves[v14 + 1] = (ushort)(tile_table.tables[v10].bottom_left ^ 0x4000);
                }
                else
                {
                    ushort v15 = (ushort)(var937 >> 1);
                    ushort v16;
                    if (v12 == 2048)
                    {
                        bg1_column_update_tilemap_top_halves[v15] = (ushort)(tile_table.tables[v10].bottom_left ^ 0x8000);
                        bg1_column_update_tilemap_top_halves[v15 + 1] = (ushort)(tile_table.tables[v10].bottom_right ^ 0x8000);
                        bg1_column_update_tilemap_bottom_halves[v15] = (ushort)(tile_table.tables[v10].top_left ^ 0x8000);
                        v16 = (ushort)(tile_table.tables[v10].top_right ^ 0x8000);
                    }
                    else
                    {
                        bg1_column_update_tilemap_top_halves[v15] = (ushort)(tile_table.tables[v10].bottom_right ^ 0xC000);
                        bg1_column_update_tilemap_top_halves[v15 + 1] = (ushort)(tile_table.tables[v10].bottom_left ^ 0xC000);
                        bg1_column_update_tilemap_bottom_halves[v15] = (ushort)(tile_table.tables[v10].top_right ^ 0xC000);
                        v16 = (ushort)(tile_table.tables[v10].top_left ^ 0xC000);
                    }
                    bg1_column_update_tilemap_bottom_halves[v15 + 1] = v16;
                }
            }
            else
            {
                ushort v13 = (ushort)(var937 >> 1);
                bg1_column_update_tilemap_top_halves[v13] = tile_table.tables[v10].top_left;
                bg1_column_update_tilemap_top_halves[v13 + 1] = tile_table.tables[v10].top_right;
                bg1_column_update_tilemap_bottom_halves[v13] = tile_table.tables[v10].bottom_left;
                bg1_column_update_tilemap_bottom_halves[v13 + 1] = tile_table.tables[v10].bottom_right;
            }
            var937 = (ushort)(v11 + 4);
            v9 = (ushort)(v17 + 2);
            --var939;
        }
        while (var939 != 0);
        ++*(ushort*)((byte*)Ptr(ref bg1_update_row_enable) + t2);
    }

    public static void FixDoorsMovingUp()  // 0x80AD1D
    {
        door_transition_frame_counter = 0;
        CalculateBgScrollAndLayerPositionBlocks();
        UpdatePreviousLayerBlocks();
        ++previous_layer1_y_block;
        ++previous_layer2_y_block;
        DoorTransition_Up();
    }

    public static void DoorTransitionScrollingSetup()
    {
        layer1_x_pos = door_destination_x_pos;
        layer1_y_pos = door_destination_y_pos;
        kDoorTransitionSetupFuncs[door_direction & 3]();
    }

    public static void DoorTransitionScrollingSetup_Right()  // 0x80AD4A
    {
        CalculateLayer2Xpos();
        layer2_x_pos -= 256;
        CalculateLayer2Ypos();
        layer1_x_pos -= 256;
        UpdateBgScrollOffsets();
        CalculateBgScrollAndLayerPositionBlocks();
        UpdatePreviousLayerBlocks();
        --previous_layer1_x_block;
        --previous_layer2_x_block;
        DoorTransition_Right();
    }

    public static void DoorTransitionScrollingSetup_Left()  // 0x80AD74
    {
        CalculateLayer2Xpos();
        layer2_x_pos += 256;
        CalculateLayer2Ypos();
        layer1_x_pos += 256;
        UpdateBgScrollOffsets();
        CalculateBgScrollAndLayerPositionBlocks();
        UpdatePreviousLayerBlocks();
        ++previous_layer1_x_block;
        ++previous_layer2_x_block;
        DoorTransition_Left();
    }

    public static void DoorTransitionScrollingSetup_Down()  // 0x80AD9E
    {
        CalculateLayer2Xpos();
        CalculateLayer2Ypos();
        layer2_y_pos -= 224;
        layer1_y_pos -= 224;
        UpdateBgScrollOffsets();
        CalculateBgScrollAndLayerPositionBlocks();
        UpdatePreviousLayerBlocks();
        --previous_layer1_y_block;
        --previous_layer2_y_block;
        DoorTransition_Down();
    }

    public static void DoorTransitionScrollingSetup_Up()  // 0x80ADC8
    {
        CalculateLayer2Xpos();
        ushort v1 = layer1_y_pos;
        layer1_y_pos += 31;
        CalculateLayer2Ypos();
        layer2_y_pos += 224;
        layer1_y_pos = (ushort)(v1 + 256);
        UpdateBgScrollOffsets();
        door_destination_y_pos += 32;
        CalculateBgScrollAndLayerPositionBlocks();
        UpdatePreviousLayerBlocks();
        ++previous_layer1_y_block;
        ++previous_layer2_y_block;
        --layer1_y_pos;
        DoorTransition_Up();
    }

    public static void UpdatePreviousLayerBlocks()  // 0x80AE10
    {
        previous_layer1_x_block = layer1_x_block;
        previous_layer2_x_block = layer2_x_block;
        previous_layer1_y_block = layer1_y_block;
        previous_layer2_y_block = layer2_y_block;
    }

    public static void UpdateBgScrollOffsets()  // 0x80AE29
    {
        bg1_x_offset = (ushort)(reg_BG1HOFS - layer1_x_pos);
        bg1_y_offset = (ushort)(reg_BG1VOFS - layer1_y_pos);
        bg2_x_scroll = (ushort)(reg_BG2HOFS - layer1_x_pos);
        bg2_y_scroll = (ushort)(reg_BG2VOFS - layer1_y_pos);
    }

    public static void Irq_FollowDoorTransition()
    {
        if (kDoorTransitionFuncs[door_direction & 3]() != 0)
        {
            layer1_x_pos = door_destination_x_pos;
            layer1_y_pos = door_destination_y_pos;
            door_transition_flag |= 0x8000;
        }
    }

    public static byte DoorTransition_Right()  // 0x80AE7E
    {
        ushort v2 = door_transition_frame_counter;
        AddToHiLo(Ptr(ref samus_x_pos), Ptr(ref samus_x_subpos), (uint)samus_door_transition_speed << 16 | samus_door_transition_subspeed);
        samus_prev_x_pos = samus_x_pos;
        layer1_x_pos += SharedCode.DoorStep;
        layer2_x_pos += SharedCode.DoorStep;
        UpdateScrollVarsUpdateMap();
        door_transition_frame_counter = (ushort)(v2 + 1);
        if (v2 != SharedCode.DoorFrames - 1)
            return 0;
        UpdateScrollVarsUpdateMap();
        return 1;
    }

    public static byte DoorTransition_Left()  // 0x80AEC2
    {
        ushort v2 = door_transition_frame_counter;
        AddToHiLo(Ptr(ref samus_x_pos), Ptr(ref samus_x_subpos), (uint)-(samus_door_transition_speed << 16 | samus_door_transition_subspeed));
        samus_prev_x_pos = samus_x_pos;
        layer1_x_pos -= SharedCode.DoorStep;
        layer2_x_pos -= SharedCode.DoorStep;
        UpdateScrollVarsUpdateMap();
        door_transition_frame_counter = (ushort)(v2 + 1);
        return (byte)(v2 == SharedCode.DoorFrames - 1 ? 1 : 0);
    }

    public static byte DoorTransition_Down()  // 0x80AF02
    {
        ushort v6 = door_transition_frame_counter;
        if (door_transition_frame_counter != 0)
        {
            if (door_transition_frame_counter < SharedCode.ShaftFrames)
            {
                AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)samus_door_transition_speed << 16 | samus_door_transition_subspeed);
                samus_prev_y_pos = samus_y_pos;
                layer1_y_pos += SharedCode.DoorStep;
                layer2_y_pos += SharedCode.DoorStep;
                UpdateScrollVarsUpdateMap();
            }
        }
        else
        {
            ushort v5 = reg_BG1VOFS;
            ushort v4 = reg_BG2VOFS;
            ushort v3 = layer1_y_pos;
            layer1_y_pos -= 15;
            ushort v2 = layer2_y_pos;
            layer2_y_pos -= 15;
            CalculateBgScrollAndLayerPositionBlocks();
            UpdatePreviousLayerBlocks();
            --previous_layer1_y_block;
            --previous_layer2_y_block;
            UpdateScrollVarsUpdateMap();
            layer2_y_pos = v2;
            layer1_y_pos = v3;
            reg_BG2VOFS = v4;
            reg_BG1VOFS = v5;
        }
        door_transition_frame_counter = (ushort)(v6 + 1);
        if ((ushort)(v6 + 1) < SharedCode.ShaftFrames)
            return 0;
        UpdateScrollVarsUpdateMap();
        return 1;
    }

    public static byte DoorTransition_Up()  // 0x80AF89
    {
        ushort v6 = door_transition_frame_counter;
        if (door_transition_frame_counter != 0)
        {
            AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)-(samus_door_transition_speed << 16 | samus_door_transition_subspeed));
            samus_prev_y_pos = samus_y_pos;
            layer1_y_pos -= SharedCode.DoorStep;
            layer2_y_pos -= SharedCode.DoorStep;
            if (door_transition_frame_counter >= (SharedCode.Has(HackRule.FastDoors) ? 3 : 5))
                UpdateScrollVarsUpdateMap();
            else
            {
                reg_BG1HOFS = (ushort)(bg1_x_offset + layer1_x_pos);
                reg_BG1VOFS = (ushort)(bg1_y_offset + layer1_y_pos);
                reg_BG2HOFS = (ushort)(bg2_x_scroll + layer2_x_pos);
                reg_BG2VOFS = (ushort)(bg2_y_scroll + layer2_y_pos);
            }
        }
        else
        {
            ushort v5 = reg_BG1VOFS;
            ushort v4 = reg_BG2VOFS;
            ushort v3 = layer1_y_pos;
            layer1_y_pos -= 16;
            ushort v2 = layer2_y_pos;
            layer2_y_pos -= 16;
            CalculateBgScrollAndLayerPositionBlocks();
            UpdatePreviousLayerBlocks();
            ++previous_layer1_y_block;
            ++previous_layer2_y_block;
            UpdateScrollVarsUpdateMap();
            layer2_y_pos = v2;
            layer1_y_pos = v3;
            reg_BG2VOFS = v4;
            reg_BG1VOFS = v5;
        }
        door_transition_frame_counter = (ushort)(v6 + 1);
        return (byte)(v6 == SharedCode.ShaftFrames - 1 ? 1 : 0);
    }

    public static byte DecompNextByte()
    {
        byte b = *RomPtr(decompress_src);
        if ((decompress_src++ & 0xffff) == 0xffff)
            decompress_src += 0x8000;
        return b;
    }

    public static byte ReadPpuByte(ushort addr)
    {
        WriteRegWord(VMADDL, addr >> 1);
        ReadRegWord(RDVRAML);
        ushort data = ReadRegWord(RDVRAML);
        return (byte)((addr & 1) != 0 ? (data & 0xff00) >> 8 : data);
    }

    public static void DecompressToVRAM(uint src, ushort dst_addr)  // 0x80B271
    {
        if (UnpackedToVram(src, dst_addr))
            return;
        decompress_src = src;
        int src_pos;
        int dst_pos = dst_addr;
        while (true)
        {
            int len;
            byte b = DecompNextByte();
            byte cmd;
            if (b == 0xFF)
                break;
            if ((b & 0xE0) == 0xE0)
            {
                cmd = (byte)(8 * b & 0xE0);
                len = ((b & 3) << 8 | DecompNextByte()) + 1;
            }
            else
            {
                cmd = (byte)(b & 0xE0);
                len = (b & 0x1F) + 1;
            }
            if ((cmd & 0x80) != 0)
            {
                byte want_xor = (byte)((cmd & 0x20) != 0 ? 0xff : 0);
                if (cmd >= 0xC0)
                    src_pos = dst_pos - DecompNextByte();
                else
                {
                    src_pos = DecompNextByte();
                    src_pos += DecompNextByte() * 256;
                    src_pos += dst_addr;
                }
                do
                {
                    b = (byte)(ReadPpuByte((ushort)src_pos++) ^ want_xor);
                    WriteRegWord(VMADDL, dst_pos >> 1);
                    WriteReg(VMDATAL + (dst_pos++ & 1), b);
                }
                while (--len != 0);
            }
            else
                switch (cmd)
                {
                    case 0x20:
                        b = DecompNextByte();
                        do
                            WriteReg(VMDATAL + (dst_pos++ & 1), b);
                        while (--len != 0);
                        break;
                    case 0x40:
                    {
                        b = DecompNextByte();
                        byte b2 = DecompNextByte();
                        do
                        {
                            WriteReg(VMDATAL + (dst_pos++ & 1), b);
                            if (--len == 0)
                                break;
                            WriteReg(VMDATAL + (dst_pos++ & 1), b2);
                        }
                        while (--len != 0);
                        break;
                    }
                    case 0x60:
                        b = DecompNextByte();
                        do
                            WriteReg(VMDATAL + (dst_pos++ & 1), b++);
                        while (--len != 0);
                        break;
                    default:
                        do
                        {
                            b = DecompNextByte();
                            WriteReg(VMDATAL + (dst_pos++ & 1), b++);
                        }
                        while (--len != 0);
                        break;
                }
        }
    }

    public static void LoadFromLoadStation()  // 0x80C437
    {
        save_station_lockout_flag = 1;
        LoadStationList* L = (LoadStationList*)RomPtr(0x80, (ushort)(kLoadStationLists[area_index] + 14 * load_station_index));
        room_ptr = L->room_ptr_;
        door_def_ptr = L->door_ptr;
        bg1_x_offset = layer1_x_pos = L->screen_x_pos;
        bg1_y_offset = layer1_y_pos = L->screen_y_pos;
        samus_y_pos = (ushort)(layer1_y_pos + L->samus_y_offset);
        samus_prev_y_pos = samus_y_pos;
        samus_x_pos = (ushort)(layer1_x_pos + 128 + L->samus_x_offset);
        samus_prev_x_pos = samus_x_pos;
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
        Lo(ref area_index) = get_RoomDefHeader(room_ptr)->area_index_;
        Lo(ref debug_disable_minimap) = 0;
    }

    public static void SetElevatorsAsUsed()  // 0x80CD07
    {
        byte* v0 = RomPtr(0x80, (ushort)(off_80CD46[area_index] + 4 * ((elevator_door_properties_orientation & 0xF) - 1)));
        used_save_stations_and_elevators[v0[0]] |= v0[1];
        used_save_stations_and_elevators[v0[2]] |= v0[3];
    }
}
