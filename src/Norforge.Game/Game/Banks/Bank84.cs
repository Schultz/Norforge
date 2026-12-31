// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<ushort, void>[] kPlmSetup_QuicksandSurface =
    [
        &PlmSetup_QuicksandSurface_0, &PlmSetup_QuicksandSurface_1, &PlmSetup_QuicksandSurface_2,
        &PlmSetup_QuicksandSurface_0,
    ];
    private static readonly ConstTable<ushort> g_word_84B48B = Table<ushort>([0x200, 0x200], at: 0x84B48B);
    private static readonly ConstTable<ushort> g_word_84B48F = Table<ushort>([0x120, 0x100], at: 0x84B48F);
    private static readonly ConstTable<ushort> g_word_84B493 = Table<ushort>([0x280, 0x380], at: 0x84B493);
    private static ushort* kDowardGateLeftBlockBts => (ushort*)RomPtr(0x84C71A);
    private static ushort* kDowardGatePlmListPtrs => (ushort*)RomPtr(0x84C70A);
    private static ushort* kDowardGateRightBlockBts => (ushort*)RomPtr(0x84C72A);
    private static ushort* kGoldenTorizoPalette1 => (ushort*)RomPtr(0x848032);
    private static ushort* kGoldenTorizoPalette2 => (ushort*)RomPtr(0x848132);
    private static ushort* kGrayDoorPreInstrs => (ushort*)RomPtr(0x84BE4B);
    private static ushort* kPlmStartingTileNumber => (ushort*)RomPtr(0x8487DD);
    private static ushort* kPlmTileDataOffs => (ushort*)RomPtr(0x8487D5);
    private static ushort* kPlmVramAddresses => (ushort*)RomPtr(0x8487CD);
    private static ushort* kUpwardGateLeftBlockBts => (ushort*)RomPtr(0x84C774);
    private static ushort* kUpwardGatePlmListPtrs => (ushort*)RomPtr(0x84C764);
    private static ushort* kUpwardGateRightBlockBts => (ushort*)RomPtr(0x84C784);
    private static ushort* kXrayBlockDrawingInstrs => (ushort*)RomPtr(0x84839D);
    private static ushort* off_84DB28 => (ushort*)RomPtr(0x84DB28);
    private static ushort* off_84E05F => (ushort*)RomPtr(0x84E05F);
    private static ushort* off_84E077 => (ushort*)RomPtr(0x84E077);

    public static void SetGoldenTorizoPalette(ushort a)  // 0x848000
    {
        short v1;
        v1 = (short)((byte)(a >> 8) & 0x78);
        if ((v1 & 0x40) != 0)
            v1 = 56;
        ushort v2 = (ushort)(4 * v1 | 0x1E);
        for (int i = 30; i >= 0; i -= 2)
        {
            int v4 = v2 >> 1;
            int v5 = i >> 1;
            palette_buffer[v5 + 160] = kGoldenTorizoPalette2[v4];
            palette_buffer[v5 + 144] = kGoldenTorizoPalette1[v4];
            v2 -= 2;
        }
    }

    public static void LoadRoomPlmGfx()  // 0x848232
    {
        plm_item_gfx_index = 0;
        int v0 = 0;
        do
        {
            if (plm_item_gfx_ptrs[v0 >> 1] != 0)
                PlmInstr_LoadItemPlmGfx(RomPtr(0x84, plm_item_gfx_ptrs[v0 >> 1]), (ushort)v0);
            v0 += 2;
        }
        while (v0 != 8);
    }

    public static void ClearSoundsWhenGoingThroughDoor()  // 0x848250
    {
        CallSomeSamusCode(0x1D);
    }

    public static void PlaySpinJumpSoundIfSpinJumping()  // 0x848270
    {
        CallSomeSamusCode(0x1C);
    }

    public static void CalculatePlmBlockCoords(ushort k)  // 0x848290
    {
        ushort t = (ushort)(plm_block_indices[k >> 1] >> 1);
        plm_y_block = SnesDivide(t, (byte)room_width_in_blocks);
        plm_x_block = SnesModulus(t, (byte)room_width_in_blocks);
    }

    public static void WriteLevelDataBlockTypeAndBts(ushort k, ushort a)  // 0x8482B4
    {
        byte* v2 = &g_ram[0x10000 + k];
        v2[3] = (byte)((byte)(a >> 8) | v2[3] & 0xF);
        BTS[k >> 1] = (byte)a;
    }

    public static void WriteRowOfLevelDataBlockAndBTS(ushort k, ushort arg0, ushort arg1, ushort arg2)  // 0x8482D6
    {
        ushort v2 = plm_block_indices[k >> 1];
        ushort v8 = (ushort)(v2 >> 1);
        for (int i = 0; i < arg2; i++)
        {
            level_data[v2 + i * 2 >> 1] = arg0;
            BTS[v8 + i] = (byte)arg1;
        }
    }

    public static void LoadXrayBlocks()  // 0x84831A
    {
        for (int i = 78; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (plm_header_ptr[v1] >= Low(Fn.PlmPreInstr_GotoLinkIfTriggered))
            {
                ushort k = (ushort)i;
                ushort v2 = item_bit_array[PrepareBitAccess(plm_room_arguments[v1])];
                i = k;
                if ((bitmask & v2) == 0)
                {
                    CalculatePlmBlockCoords(k);
                    byte* v3 = RomPtr(0x84, kXrayBlockDrawingInstrs[plm_variables[k >> 1] >> 1]);
                    LoadBlockToXrayTilemap((ushort)(Word(v3 + 2) & 0xFFF), plm_x_block, plm_y_block);
                    i = k;
                }
            }
        }
        RoomDefRoomstate* RS = get_RoomDefRoomstate(roomdefroomstate_ptr);
        if (RS->xray_special_casing_ptr != 0)
        {
            XraySpecialCasing* p = (XraySpecialCasing*)RomPtr(0x8F, RS->xray_special_casing_ptr);
            for (; p->x_block != 0 || p->y_block != 0; p++)
                LoadBlockToXrayTilemap(p->level_data_block, p->x_block, p->y_block);
        }
    }

    public static void EnablePLMs()  // 0x8483AD
    {
        plm_flag |= 0x8000;
    }

    public static void DisablePLMs()  // 0x8483B8
    {
        plm_flag &= 0x7fff;
    }

    public static void ClearPLMs()  // 0x8483C3
    {
        for (int i = 78; i >= 0; i -= 2)
            plm_header_ptr[i >> 1] = 0;
        plm_item_gfx_index = 0;
    }

    public static void SpawnHardcodedPlm(SpawnHardcodedPlmArgs p)  // 0x8483D7
    {
        SpawnHardcodedPlmArgs* pp = &p;
        ushort v1 = 78;
        while (plm_header_ptr[v1 >> 1] != 0)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return;
        }
        ushort prod = Mult8x8(pp->field_1, (byte)room_width_in_blocks);
        plm_block_indices[v1 >> 1] = (ushort)(2 * (prod + pp->field_0));
        ushort v3 = pp->field_2;
        plm_header_ptr[v1 >> 1] = v3;
        int v4 = v1 >> 1;
        plm_room_arguments[v4] = 0;
        plm_variables[v4] = 0;
        plm_pre_instrs[v4] = 0x8469;
        PlmHeader_Size4* PH = get_PlmHeader_Size4(v3);
        plm_instr_list_ptrs[v4] = PH->instr_list_ptr;
        plm_instruction_timer[v4] = 1;
        plm_instruction_draw_ptr[v4] = addr_kDefaultPlmDrawInstruction;
        plm_timers[v4] = 0;
        plm_id = v1;
        CallPlmHeaderFunc((uint)(PH->func_ptr | 0x840000), v1);
    }

    public static void SpawnRoomPLM(ushort k)  // 0x84846A
    {
        RoomPlmEntry* rpe;
        short x_block;
        ushort v1 = 78;
        while (plm_header_ptr[v1 >> 1] != 0)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return;
        }
        rpe = k == 0x12 ? (RoomPlmEntry*)(g_ram + 0x12) : get_RoomPlmEntry(k);
        ushort prod = Mult8x8(rpe->y_block, (byte)room_width_in_blocks);
        x_block = rpe->x_block;
        int v4 = v1 >> 1;
        plm_block_indices[v4] = (ushort)(2 * (prod + x_block));
        plm_room_arguments[v4] = rpe->plm_room_argument;
        ushort pp = rpe->plm_header_ptr_;
        plm_header_ptr[v4] = rpe->plm_header_ptr_;
        plm_variables[v4] = 0;
        plm_pre_instrs[v4] = Low(Fn.PlmPreInstr_Empty2);
        PlmHeader_Size4* PH = get_PlmHeader_Size4(pp);
        plm_instr_list_ptrs[v4] = PH->instr_list_ptr;
        plm_instruction_timer[v4] = 1;
        plm_instruction_draw_ptr[v4] = addr_kDefaultPlmDrawInstruction;
        plm_timers[v4] = 0;
        plm_id = v1;
        CallPlmHeaderFunc((uint)(PH->func_ptr | 0x840000), v1);
    }

    public static byte SpawnPLM(ushort a)  // 0x8484E7
    {
        ushort v1 = 78;
        while (plm_header_ptr[v1 >> 1] != 0)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return 0;
        }
        int v3 = v1 >> 1;
        plm_block_indices[v3] = (ushort)(2 * cur_block_index);
        plm_header_ptr[v3] = a;
        plm_pre_instrs[v3] = Low(Fn.PlmPreInstr_Empty3);
        PlmHeader_Size4* PH = get_PlmHeader_Size4(a);
        plm_instr_list_ptrs[v3] = PH->instr_list_ptr;
        plm_instruction_timer[v3] = 1;
        plm_instruction_draw_ptr[v3] = addr_kDefaultPlmDrawInstruction;
        plm_timers[v3] = 0;
        plm_room_arguments[v3] = 0;
        plm_variables[v3] = 0;
        plm_id = v1;
        return CallPlmHeaderFunc((uint)(PH->func_ptr | 0x840000), v1);
    }

    public static byte PlmHandler_Async()  // 0x8485B4
    {
        byte* @base = null;
        byte* v5 = null;
        int v7 = 0;
        switch (coroutine_state_2)
        {
            case 0: goto case_1_0;
            case 1: goto case_1_1;
            default: goto end_1;
        }
        case_1_0:
        ;
        if ((plm_flag & 0x8000) == 0)
            return 0;
        plm_draw_tilemap_index = 0;
        plm_id = 78;
        again_4:
        ;
        if ((plm_id & 0x8000) != 0)
            goto end_4;
        if (plm_header_ptr[plm_id >> 1] == 0)
            goto next_4;
        CallPlmPreInstr((uint)(plm_pre_instrs[plm_id >> 1] | 0x840000), plm_id);
        if (--plm_instruction_timer[plm_id >> 1] != 0)
            goto next_4;
        @base = RomBankBase(0x84);
        v5 = @base + plm_instr_list_ptrs[plm_id >> 1];
        next_3:
        ;
        if ((Word(v5) & 0x8000) == 0)
            goto end_3;
        v5 = CallPlmInstr((uint)(Word(v5) | 0x840000), v5 + 2, plm_id);
        if (v5 == null)
            goto NEXT_PLM;
        if ((nuint)v5 < 0x10000)
            v5 = @base + (nuint)v5;
        if (queued_message_box_index == 0)
            goto end_2;
        plm_instr_list_ptrs[plm_id >> 1] = (ushort)(int)(v5 - @base);
        case_1_1:
        ;
        if (DisplayMessageBox_Async(queued_message_box_index) != 0)
        {
            coroutine_state_2 = 1;
            return 1;
        }
        queued_message_box_index = 0;
        @base = RomBankBase(0x84);
        v5 = @base + plm_instr_list_ptrs[plm_id >> 1];
        end_2:
        ;
        goto next_3;
        end_3:
        ;
        v7 = plm_id >> 1;
        plm_instruction_timer[v7] = Word(v5);
        plm_instruction_draw_ptr[v7] = Word(v5 + 2);
        plm_instr_list_ptrs[v7] = (ushort)(int)(v5 + 4 - @base);
        ProcessPlmDrawInstruction(plm_id);
        CalculatePlmBlockCoords(plm_id);
        DrawPlm(plm_id);
        NEXT_PLM:
        ;
        next_4:
        ;
        plm_id -= 2;
        goto again_4;
        end_4:
        ;
        plm_id = 0;
        end_1:
        ;
        coroutine_state_2 = 0;
        return 0;
    }

    public static byte* RomPtr_84orRAM(ushort addr)
    {
        if ((addr & 0x8000) != 0)
            return RomPtr((uint)(0x840000 | addr));
        else
        {
            return RomPtr_RAM(addr);
        }
    }

    public static void ProcessPlmDrawInstruction(ushort v0)  // 0x84861E
    {
        int v1 = v0 >> 1;
        ushort* p = (ushort*)RomPtr_84orRAM(plm_instruction_draw_ptr[v1]);
        ushort dst = plm_block_indices[v1];
        ushort dst_base = dst;
        for (int pieces = 0; pieces < 256; pieces++)   // of a patch's block with no picture here, the list may not end
        {
            ushort v4 = *p++;
            if ((v4 & 0x8000) != 0)
            {
                for (int i = 0, t = room_width_in_blocks * 2; i < (byte)v4; i++)
                    level_data[(ushort)(dst + i * t) >> 1] = *p++;
            }
            else
                for (int i = 0; i < (byte)v4; i++)
                    level_data[(ushort)(dst + i * 2) >> 1] = *p++;
            if (*p == 0)
                break;
            dst = (ushort)(dst_base + 2 * ((sbyte)*p + (sbyte)(*p >> 8) * room_width_in_blocks));
            p++;
        }
    }

    public static byte* PlmInstr_Sleep(byte* plmp, ushort k)  // 0x8486B4
    {
        plm_instr_list_ptrs[k >> 1] = (ushort)((int)(plmp - RomBankBase(0x84)) - 2);
        return null;
    }

    public static byte* PlmInstr_Delete(byte* plmp, ushort k)  // 0x8486BC
    {
        plm_header_ptr[k >> 1] = 0;
        return null;
    }

    public static byte* PlmInstr_PreInstr(byte* plmp, ushort k)  // 0x8486C1
    {
        plm_pre_instrs[k >> 1] = Word(plmp);
        return plmp + 2;
    }

    public static byte* PlmInstr_ClearPreInstr(byte* plmp, ushort k)  // 0x8486CA
    {
        plm_pre_instrs[k >> 1] = Low(Fn.PlmPreInstr_Empty);
        return plmp;
    }

    public static void CallPlmInstrFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.VariaSuitPickup: VariaSuitPickup(); return;
            case Fn.GravitySuitPickup: GravitySuitPickup(); return;
            default: Unreachable(); break;
        }
    }

    public static byte* PlmInstr_CallFunction(byte* plmp, ushort k)  // 0x84870B
    {
        if (!SharedCode.Has(HackRule.PlmCallsNothing))
            CallPlmInstrFunc(Load24((LongPtr*)plmp));
        return plmp + 3;
    }

    public static byte* PlmInstr_Goto(byte* plmp, ushort k)  // 0x848724
    {
        return (byte*)(nuint)(Word(plmp));
    }

    public static byte* PlmInstr_DecrementAndBranchNonzero(byte* plmp, ushort k)  // 0x84873F
    {
        if (plm_timers[k >> 1]-- == 1)
            return plmp + 2;
        else
            return PlmInstr_Goto(plmp, k);
    }

    public static byte* PlmInstr_SetTimer(byte* plmp, ushort k)  // 0x84874E
    {
        *((byte*)plm_timers + k) = *plmp;
        return plmp + 1;
    }

    public static byte* PlmInstr_LoadItemPlmGfx(byte* plmp, ushort k)  // 0x848764
    {
        ushort v2 = plm_item_gfx_index;
        plm_variables[k >> 1] = plm_item_gfx_index;
        plm_item_gfx_index = (ushort)(v2 + 2 & 6);
        int v3 = v2 >> 1;
        int r18 = kPlmVramAddresses[v3];
        int r20 = kPlmTileDataOffs[v3];
        int R22 = kPlmStartingTileNumber[v3];
        plm_item_gfx_ptrs[v3] = (ushort)(int)(plmp - RomBankBase(0x84));
        int v4 = vram_write_queue_tail;
        VramWriteEntry* v5 = gVramWriteEntry(vram_write_queue_tail);
        v5->size = 256;
        v5->src.addr = Word(plmp);
        v5->src.bank = 0x89;
        v5->vram_dst = (ushort)r18;
        vram_write_queue_tail = (ushort)(v4 + 7);
        plmp += 2;
        int v7 = r20;
        int R24 = r20 + 16;
        do
        {
            *(ushort*)((byte*)&tile_table.tables[0].top_left + v7) = (ushort)(R22 + (plmp[0] << 10));
            ++R22;
            plmp++;
            v7 += 2;
        }
        while (v7 != R24);
        return plmp;
    }

    public static byte* PlmInstr_CopyFromRamToVram(byte* plmp, ushort k)  // 0x8487E5
    {
        ushort v2 = vram_write_queue_tail;
        VramWriteEntry* v4 = gVramWriteEntry(vram_write_queue_tail);
        v4->size = Word(plmp);
        v4->src.addr = Word(plmp + 2);
        v4->src.bank = plmp[4];
        v4->vram_dst = Word(plmp + 5);
        vram_write_queue_tail = (ushort)(v2 + 7);
        return plmp + 7;
    }

    public static byte* PlmInstr_GotoIfBossBitSet(byte* plmp, ushort k)  // 0x84880E
    {
        if (CheckBossBitForCurArea(plmp[0]) != 0)
            return PlmInstr_Goto(plmp + 1, k);
        else
            return plmp + 3;
    }

    public static byte* PlmInstr_GotoIfEventSet(byte* plmp, ushort k)  // 0x84882D
    {
        if (CheckEventHappened(Word(plmp)) != 0)
            return PlmInstr_Goto(plmp + 2, k);
        else
            return plmp + 4;
    }

    public static byte* PlmInstr_SetEvent(byte* plmp, ushort k)  // 0x84883E
    {
        SetEventHappened(Word(plmp));
        return plmp + 2;
    }

    public static byte* PlmInstr_GotoIfChozoSet(byte* plmp, ushort k)  // 0x848848
    {
        ushort v3 = plm_room_arguments[k >> 1];
        int idx = PrepareBitAccess(v3);
        if (!Sign16(v3) && (bitmask & room_chozo_bits[idx]) != 0)
            return PlmInstr_Goto(plmp, k);
        else
            return plmp + 2;
    }

    public static byte* PlmInstr_SetRoomChozoBit(byte* plmp, ushort k)  // 0x848865
    {
        ushort v3 = plm_room_arguments[k >> 1];
        if (!Sign16(v3))
        {
            int idx = PrepareBitAccess(v3);
            room_chozo_bits[idx] |= (byte)bitmask;
        }
        return plmp;
    }

    public static byte* PlmInstr_GotoIfItemBitSet(byte* plmp, ushort k)  // 0x84887C
    {
        ushort v2 = plm_room_arguments[k >> 1];
        int idx = PrepareBitAccess(v2);
        if (!Sign16(v2) && (bitmask & item_bit_array[idx]) != 0)
            return PlmInstr_Goto(plmp, k);
        else
            return plmp + 2;
    }

    public static byte* PlmInstr_SetItemBit(byte* plmp, ushort k)  // 0x848899
    {
        ushort v2 = plm_room_arguments[k >> 1];
        if (!Sign16(v2))
        {
            ushort v3 = PrepareBitAccess(v2);
            item_bit_array[v3] |= (byte)bitmask;
        }
        return plmp;
    }

    public static byte* PlmInstr_PickupBeamAndShowMessage(byte* plmp, ushort k)  // 0x8488B0
    {
        ushort t = Word(plmp);
        collected_beams |= t;
        equipped_beams |= t;
        equipped_beams &= (ushort)~(t << 1 & 8);
        equipped_beams &= (ushort)~(t >> 1 & 4);
        UpdateBeamTilesAndPalette();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(plmp[2]);
        return plmp + 3;
    }

    public static byte* PlmInstr_PickupEquipmentAndShowMessage(byte* plmp, ushort k)  // 0x8488F3
    {
        ushort t = Word(plmp);
        equipped_items |= t;
        collected_items |= t;
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(plmp[2]);
        return plmp + 3;
    }

    public static byte* PlmInstr_PickupEquipmentAddGrappleShowMessage(byte* plmp, ushort k)  // 0x84891A
    {
        ushort t = Word(plmp);
        equipped_items |= t;
        collected_items |= t;
        AddGrappleToHudTilemap();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(5);
        return plmp + 2;
    }

    public static byte* PlmInstr_PickupEquipmentAddXrayShowMessage(byte* plmp, ushort k)  // 0x848941
    {
        ushort t = Word(plmp);
        equipped_items |= t;
        collected_items |= t;
        AddXrayToHudTilemap();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(6);
        return plmp + 2;
    }

    public static byte* PlmInstr_CollectHealthEnergyTank(byte* plmp, ushort k)  // 0x848968
    {
        samus_max_health += Word(plmp);
        samus_health = samus_max_health;
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(1);
        return plmp + 2;
    }

    public static byte* PlmInstr_CollectHealthReserveTank(byte* plmp, ushort k)  // 0x848986
    {
        samus_max_reserve_health += Word(plmp);
        if (reserve_health_mode == 0)
            ++reserve_health_mode;
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(0x19);
        return plmp + 2;
    }

    public static byte* PlmInstr_CollectAmmoMissileTank(byte* plmp, ushort k)  // 0x8489A9
    {
        ushort t = Word(plmp);
        samus_max_missiles += t;
        samus_missiles += t;
        AddMissilesToHudTilemap();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(2);
        return plmp + 2;
    }

    public static byte* PlmInstr_CollectAmmoSuperMissileTank(byte* plmp, ushort k)  // 0x8489D2
    {
        ushort t = Word(plmp);
        samus_max_super_missiles += t;
        samus_super_missiles += t;
        AddSuperMissilesToHudTilemap();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(3);
        return plmp + 2;
    }

    public static byte* PlmInstr_CollectAmmoPowerBombTank(byte* plmp, ushort k)  // 0x8489FB
    {
        ushort t = Word(plmp);
        samus_max_power_bombs += t;
        samus_power_bombs += t;
        AddPowerBombsToHudTilemap();
        PlayRoomMusicTrackAfterAFrames(0x168);
        DisplayMessageBox(4);
        return plmp + 2;
    }

    public static byte* PlmInstr_SetLinkReg(byte* plmp, ushort k)  // 0x848A24
    {
        plm_instruction_list_link_reg[k >> 1] = Word(plmp);
        return plmp + 2;
    }

    public static byte* PlmInstr_Call(byte* plmp, ushort k)  // 0x848A2E
    {
        plm_instruction_list_link_reg[k >> 1] = (ushort)((int)(plmp - RomBankBase(0x84)) + 2);
        return (byte*)(nuint)(Word(plmp));
    }

    public static byte* PlmInstr_Return(byte* plmp, ushort k)  // 0x848A3A
    {
        return (byte*)(nuint)(plm_instruction_list_link_reg[k >> 1]);
    }

    public static byte* PlmInstr_GotoIfDoorBitSet(byte* plmp, ushort k)  // 0x848A72
    {
        ushort v2 = plm_room_arguments[k >> 1];
        if (Sign16(v2))
            return plmp + 2;
        int idx = PrepareBitAccess(v2);
        if (!Sign16(v2) && (bitmask & opened_door_bit_array[idx]) != 0)
            return (byte*)(nuint)(Word(plmp));
        else
            return plmp + 2;
    }

    public static byte* PlmInstr_IncrementDoorHitCounterAndJGE(byte* plmp, ushort k)  // 0x848A91
    {
        int v2 = k >> 1;
        if ((byte)++plm_variables[v2] < plmp[0])
            return plmp + 3;
        ushort v5 = plm_room_arguments[v2];
        if (!Sign16(v5))
        {
            int idx = PrepareBitAccess(v5);
            opened_door_bit_array[idx] |= (byte)bitmask;
            plm_room_arguments[v2] = (ushort)(*(ushort*)&opened_door_bit_array[idx] | 0x8000);
        }
        plm_pre_instrs[v2] = addr_PlmPreInstr_Empty4;
        return PlmInstr_Goto(plmp + 1, k);
    }

    public static byte* PlmInstr_IncrementArgumentAndJGE(byte* plmp, ushort k)  // 0x848ACD
    {
        byte v2 = (byte)(*((byte*)plm_room_arguments + k) + 1);
        if (v2 >= plmp[0])
        {
            int v4 = k >> 1;
            plm_room_arguments[v4] = 0xffff;
            plm_pre_instrs[v4] = addr_locret_848AE0;
            return PlmInstr_Goto(plmp + 1, k);
        }
        else
        {
            plm_room_arguments[k >> 1] = v2;
            return plmp + 3;
        }
    }

    public static byte* PlmInstr_SetBTS(byte* plmp, ushort k)  // 0x848AF1
    {
        BTS[plm_block_indices[k >> 1] >> 1] = plmp[0];
        return plmp + 1;
    }

    public static byte* PlmInstr_DrawPlmBlock(byte* plmp, ushort k)  // 0x848B17
    {
        int v2 = k >> 1;
        ushort v3 = plm_variable[v2];
        level_data[plm_block_indices[v2] >> 1] = v3;
        custom_draw_instr_plm_block = v3;
        custom_draw_instr_num_blocks = 1;
        custom_draw_instr_zero_terminator = 0;
        plm_instruction_timer[v2] = 1;
        plm_instruction_draw_ptr[v2] = Addr16(Ptr(ref custom_draw_instr_num_blocks));
        plm_instr_list_ptrs[v2] = (ushort)(int)(plmp - RomBankBase(0x84));
        ProcessPlmDrawInstruction(k);
        ushort v4 = plm_id;
        CalculatePlmBlockCoords(plm_id);
        DrawPlm(v4);
        return null;
    }

    public static byte* PlmInstr_ProcessAirScrollUpdate(byte* plmp, ushort k)  // 0x848B55
    {
        plm_variable[k >> 1] = 0;
        byte* v5 = RomPtr(0x8F, plm_room_arguments[k >> 1]);
        while (true)
        {
            if ((v5[0] & 0x80) != 0)
                break;
            scrolls[v5[0]] = v5[1];
            v5 += 2;
        }
        int v7 = plm_block_indices[k >> 1] >> 1;
        level_data[v7] = (ushort)(level_data[v7] & 0xFFF | 0x3000);
        return plmp;
    }

    public static byte* PlmInstr_ProcessSolidScrollUpdate(byte* plmp, ushort k)  // 0x848B93
    {
        plm_variable[k >> 1] = 0;
        byte* v5 = RomPtr(0x8F, plm_room_arguments[k >> 1]);
        while (true)
        {
            if ((v5[0] & 0x80) != 0)
                break;
            scrolls[v5[0]] = v5[1];
            v5 += 2;
        }
        int v7 = plm_block_indices[k >> 1] >> 1;
        level_data[v7] = (ushort)(level_data[v7] & 0xFFF | 0xB000);
        return plmp;
    }

    public static byte* PlmInstr_QueueMusic(byte* plmp, ushort k)  // 0x848BD1
    {
        QueueMusic_Delayed8(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_ClearMusicQueueAndQueueTrack(byte* plmp, ushort k)  // 0x848BDD
    {
        for (int i = 14; i >= 0; i -= 2)
        {
            int v3 = i >> 1;
            music_queue_track[v3] = 0;
            music_queue_delay[v3] = 0;
        }
        music_queue_read_pos = music_queue_write_pos;
        if (SharedCode.Has(HackRule.SoundsStopAtPickup))
            CancelSoundEffects();
        music_timer = 0;
        music_entry = 0;
        QueueMusic_Delayed8(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx1_Max6(byte* plmp, ushort k)  // 0x848C07
    {
        QueueSfx1_Max6(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx2_Max6(byte* plmp, ushort k)  // 0x848C10
    {
        QueueSfx2_Max6(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx3_Max6(byte* plmp, ushort k)  // 0x848C19
    {
        QueueSfx3_Max6(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx1_Max15(byte* plmp, ushort k)  // 0x848C22
    {
        QueueSfx1_Max15(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx2_Max15(byte* plmp, ushort k)  // 0x848C2B
    {
        QueueSfx2_Max15(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx3_Max15(byte* plmp, ushort k)  // 0x848C34
    {
        QueueSfx3_Max15(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx1_Max3(byte* plmp, ushort k)  // 0x848C3D
    {
        QueueSfx1_Max3(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx2_Max3(byte* plmp, ushort k)  // 0x848C46
    {
        QueueSfx2_Max3(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx_Max3(byte* plmp, ushort k)  // 0x848C4F
    {
        QueueSfx3_Max3(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx1_Max9(byte* plmp, ushort k)  // 0x848C58
    {
        QueueSfx1_Max9(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx2_Max9(byte* plmp, ushort k)  // 0x848C61
    {
        QueueSfx2_Max9(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx3_Max9(byte* plmp, ushort k)  // 0x848C6A
    {
        QueueSfx3_Max9(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx1_Max1(byte* plmp, ushort k)  // 0x848C73
    {
        QueueSfx1_Max1(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx2_Max1(byte* plmp, ushort k)  // 0x848C7C
    {
        QueueSfx2_Max1(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_QueueSfx3_Max1(byte* plmp, ushort k)  // 0x848C85
    {
        QueueSfx3_Max1(plmp[0]);
        return plmp + 1;
    }

    public static byte* PlmInstr_ActivateMapStation(byte* plmp, ushort k)  // 0x848C8F
    {
        *(ushort*)&map_station_byte_array[area_index] |= 0xFF;
        DisplayMessageBox(0x14);
        has_area_map = 1;
        return plmp;
    }

    public static byte* PlmInstr_ActivateEnergyStation(byte* plmp, ushort k)  // 0x848CAF
    {
        if (samus_max_health != samus_health)
        {
            DisplayMessageBox(0x15);
            samus_health = samus_max_health;
        }
        CallSomeSamusCode(1);
        return plmp;
    }

    public static byte* PlmInstr_ActivateMissileStation(byte* plmp, ushort k)  // 0x848CD0
    {
        if (samus_max_missiles != samus_missiles)
        {
            DisplayMessageBox(0x16);
            samus_missiles = samus_max_missiles;
        }
        CallSomeSamusCode(1);
        return plmp;
    }

    public static byte* PlmInstr_ActivateSaveStationAndGotoIfNo(byte* plmp, ushort k)  // 0x848CF1
    {
        int r = DisplayMessageBox_Poll(23);
        if (r < 0)
            return plmp - 2;
        if (r == 2)
            return (byte*)(nuint)(Word(plmp));
        SpawnEprojWithRoomGfx(addr_kEproj_SaveStationElectricity, 0);
        load_station_index = (ushort)(plm_room_arguments[plm_id >> 1] & Code(0x848D0C, 7));
        PrepareBitAccess(load_station_index);
        used_save_stations_and_elevators[2 * area_index] |= (byte)bitmask;
        SaveToSram(selected_save_slot);
        return plmp + 2;
    }

    public static byte* PlmInstr_GotoIfSamusNear(byte* plmp, ushort k)  // 0x848D41
    {
        CalculatePlmBlockCoords(k);
        byte v2 = (byte)abs16((ushort)((samus_x_pos >> 4) - plm_x_block));
        byte v4 = (byte)abs16((ushort)((samus_y_pos >> 4) - plm_y_block));
        if (v2 <= plmp[0] && v4 <= plmp[1])
            return (byte*)(nuint)(Word(plmp + 2));
        else
            return plmp + 4;
    }

    public static void PartiallyQueueVramForSingleScreenPlm(ushort a, ushort k, ushort r20, ushort r28)  // 0x849220
    {
        VramWriteEntry* ent = gVramWriteEntry(k);
        ent->vram_dst = (ushort)(r28 | a);
        ushort size = (ushort)(4 * r20);
        ushort @base = (ushort)(plm_draw_tilemap_index + 0xC6C8);
        ent[0].size = size;
        ent[1].size = size;
        ent[0].src = new LongPtr { addr = @base, bank = 126 };
        ent[1].src = new LongPtr { addr = (ushort)(@base + size), bank = 126 };
    }

    public static void CalculatePlmDrawTilemapVramDst(ushort k, ushort r9, ushort r12, ushort r20, ushort r24, ushort r26, ushort r28)  // 0x8491DC
    {
        ushort a;
        ushort prod = (ushort)((r26 & 0xF) * 0x40);
        ushort v1 = (ushort)(r24 & 0x1F);
        if (v1 >= 0x10)
        {
            a = (ushort)(prod + r12 + 2 * v1);
            if ((bg1_x_offset & 0x100) != 0)
                a -= 1024;
        }
        else
        {
            a = (ushort)(prod + r9 + 2 * v1);
            if ((bg1_x_offset & 0x100) != 0)
                a += 1024;
        }
        PartiallyQueueVramForSingleScreenPlm(a, k, r20, r28);
    }

    public static void DrawPlm(ushort k)  // 0x848DAA
    {
        short v2 = 0;
        short v5 = 0;
        short v8 = 0;
        VramWriteEntry* v10 = null;
        ushort v12 = 0;
        ushort v13 = 0;
        VramWriteEntry* v15 = null;
        short v18 = 0;
        short v20 = 0;
        bool v23 = false;
        VramWriteEntry* v25 = null;
        short v28 = 0;
        short v31 = 0;
        ushort v35 = 0;
        ushort r26 = 0;
        ushort r22 = 0;
        ushort a = 0;
        ushort r24 = 0;
        ushort r20 = 0;
        ushort r18 = 0;
        ushort r9 = 0;
        ushort r12 = 0;
        ushort v1 = 0;
        ushort x = 0;
        ushort y = 0;
        ushort r3 = 0;
        ushort* r0 = null;
        ushort* r6 = null;
        bool v21 = false;
        bool v22 = false;
        ushort v24 = 0;
        ushort v26 = 0;
        ushort v27 = 0;
        ushort v29 = 0;
        ushort addr = 0;
        ushort v32 = 0;
        ushort v3 = 0;
        ushort prod = 0;
        ushort v4 = 0;
        ushort RegWord = 0;
        ushort R34 = 0;
        ushort v9 = 0;
        ushort v11 = 0;
        ushort v14 = 0;
        ushort v16 = 0;
        ushort v17 = 0;
        ushort v19 = 0;
        r9 = addr_unk_605000;
        r12 = addr_unk_6053E0;
        v1 = plm_instruction_draw_ptr[k >> 1];
        x = plm_x_block;
        y = plm_y_block;
        LABEL_2:
        r26 = (ushort)(layer1_y_pos >> 4);
        if (Sign16((layer1_y_pos >> 4) + 15 - y))
            return;
        v2 = (short)*(ushort*)RomPtr_84orRAM(v1);
        if (!(v2 < 0))
            goto else_7;
        r20 = (ushort)(v2 & 0x7FFF);
        if (!(layer1_x_pos >> 4 == x || (short)((layer1_x_pos >> 4) - x) < 0))
            goto end_6;
        v20 = (short)((layer1_x_pos >> 4) + 17);
        if (!(v20 != x && (short)(v20 - x) >= 0))
            goto end_5;
        r24 = x;
        r18 = 0;
        r22 = (ushort)(r26 + 16);
        if ((short)(r26 - y) < 0)
            r26 = y;
        else
        {
            r18 = (ushort)(r26 - y);
            if (Sign16(y + r20 - r26))
                return;
            v21 = r20 == r18;
            v22 = (short)(r20 - r18) < 0;
            r20 -= r18;
            if (v22)
                Unreachable();
            if (v21)
                return;
        }
        r22 = (ushort)(r20 + r26 - r22);
        if (!((r22 & 0x8000) != 0 || After(v23 = (short)(r20 - r22) < 0, (r20 -= r22) != 0) && !v23))
            goto end_4;
        v35 = k;
        v24 = vram_write_queue_tail;
        if (!((short)(vram_write_queue_tail - 240) < 0 && !Sign16(((ushort)(512 - plm_draw_tilemap_index) >> 3) - r20)))
            goto end_3;
        CalculatePlmDrawTilemapVramDst(vram_write_queue_tail, r9, r12, r20, r24, r26, 0x8000);
        v25 = gVramWriteEntry(v24);
        v25[1].vram_dst = (ushort)(v25[0].vram_dst + 1);
        r0 = (ushort*)(g_ram + v25[0].src.addr);
        r6 = (ushort*)(g_ram + v25[1].src.addr);
        vram_write_queue_tail = (ushort)(v24 + 14);
        r18 *= 2;
        r3 = (ushort)(r18 + v1 + 2);
        v26 = 0;
        next_2:
        ;
        x = *(ushort*)RomPtr_84orRAM(r3);
        v27 = (ushort)(x & 0x3FF);
        v28 = (short)(x & 0xC00);
        if ((x & 0xC00) != 0)
        {
            if (v28 == 1024)
            {
                r0[v26 >> 1] = (ushort)(tile_table.tables[v27].top_right ^ 0x4000);
                r6[v26 >> 1] = (ushort)(tile_table.tables[v27].top_left ^ 0x4000);
                v29 = (ushort)(v26 + 2);
                r0[v29 >> 1] = (ushort)(tile_table.tables[v27].bottom_right ^ 0x4000);
                r6[v29 >> 1] = (ushort)(tile_table.tables[v27].bottom_left ^ 0x4000);
            }
            else if (v28 == 2048)
            {
                r0[v26 >> 1] = (ushort)(tile_table.tables[v27].bottom_left ^ 0x8000);
                r6[v26 >> 1] = (ushort)(tile_table.tables[v27].bottom_right ^ 0x8000);
                v29 = (ushort)(v26 + 2);
                r0[v29 >> 1] = (ushort)(tile_table.tables[v27].top_left ^ 0x8000);
                r6[v29 >> 1] = (ushort)(tile_table.tables[v27].top_right ^ 0x8000);
            }
            else
            {
                r0[v26 >> 1] = (ushort)(tile_table.tables[v27].bottom_right ^ 0xC000);
                r6[v26 >> 1] = (ushort)(tile_table.tables[v27].bottom_left ^ 0xC000);
                v29 = (ushort)(v26 + 2);
                r0[v29 >> 1] = (ushort)(tile_table.tables[v27].top_right ^ 0xC000);
                r6[v29 >> 1] = (ushort)(tile_table.tables[v27].top_left ^ 0xC000);
            }
        }
        else
        {
            r0[v26 >> 1] = tile_table.tables[v27].top_left;
            r6[v26 >> 1] = tile_table.tables[v27].top_right;
            v29 = (ushort)(v26 + 2);
            r0[v29 >> 1] = tile_table.tables[v27].bottom_left;
            r6[v29 >> 1] = tile_table.tables[v27].bottom_right;
        }
        v26 = (ushort)(v29 + 2);
        ++r3;
        ++r3;
        plm_draw_tilemap_index += 8;
        if (!Sign16(plm_draw_tilemap_index - 512))
            goto end_2;
        if (--r20 != 0)
            goto end_1;
        LABEL_70:
        k = v35;
        addr = r3;
        if ((r22 & 0x8000) == 0)
            addr = (ushort)(r3 + 2 * r22);
        v31 = (short)*(ushort*)RomPtr_84orRAM(addr);
        if (v31 != 0)
        {
            x = (ushort)(plm_x_block + (sbyte)v31);
            v32 = (ushort)(addr + 1);
            y = (ushort)(plm_y_block + (sbyte)*RomPtr_84orRAM(v32));
            v1 = (ushort)(v32 + 1);
            goto LABEL_2;
        }
        return;
        end_1:
        ;
        goto next_2;
        end_2:
        ;
        end_3:
        ;
        end_4:
        ;
        end_5:
        ;
        end_6:
        ;
        goto end_7;
        else_7:
        ;
        r20 = (ushort)(v2 & 0x7FFF);
        if (Sign16(y - r26))
            return;
        r26 = y;
        r18 = 0;
        r24 = x;
        r22 = (ushort)(((ushort)(layer1_x_pos + 15) >> 4) - 1);
        if ((short)(r22 - x) >= 0 && r22 != x)
        {
            r18 = (ushort)(r22 - x);
            if (x + r20 == r22 || (short)(x + r20 - r22) < 0)
                return;
            r20 -= r18;
            r24 = r22;
        }
        r22 += 17;
        if (!Sign16(r22 - x))
        {
            r22 = (ushort)(r20 + r24 - 1 - r22);
            if ((r22 & 0x8000) != 0 || (r20 -= r22) != 0)
            {
                v35 = k;
                v3 = vram_write_queue_tail;
                if ((short)(vram_write_queue_tail - 480) < 0 && !Sign16(((ushort)(512 - plm_draw_tilemap_index) >> 3) - r20))
                {
                    prod = (ushort)((r26 & 0xF) * 0x40);
                    v4 = (ushort)(r24 & 0x1F);
                    if (v4 >= 0x10)
                    {
                        v8 = (short)(r12 + 2 * v4);
                        a = (ushort)(prod + v8);
                        if ((bg1_x_offset & 0x100) != 0)
                            a -= 1024;
                    }
                    else
                    {
                        v5 = (short)(r9 + 2 * v4);
                        RegWord = prod;
                        a = (ushort)(RegWord + v5);
                        if ((bg1_x_offset & 0x100) != 0)
                            a += 1024;
                    }
                    x = (ushort)(2 * r20);
                    R34 = (ushort)(a & 0x1F);
                    if ((2 * r20 + (a & 0x1F) - 1 & 0xFFE0) != 0)
                    {
                        if ((short)(v3 - 228) >= 0 || (short)(32 - R34) < 0)
                            return;
                        v9 = (ushort)(2 * (32 - R34));
                        v10 = gVramWriteEntry(v3);
                        v10->size = v9;
                        v10[2].size = v9;
                        v10[0].vram_dst = a;
                        v10[1].vram_dst = (ushort)(a & 0xFFE0 ^ 0x400);
                        v10[3].vram_dst = (ushort)(v10[1].vram_dst + 32);
                        v10[2].vram_dst = (ushort)(v10->vram_dst + 32);
                        x = (ushort)(4 * r20);
                        v11 = (ushort)(4 * r20 - v10->size);
                        v10[1].size = v11;
                        v10[3].size = v11;
                        v12 = (ushort)(plm_draw_tilemap_index - 14648);
                        v10->src.addr = (ushort)(plm_draw_tilemap_index - 14648);
                        r0 = (ushort*)(g_ram + v12);
                        v13 = (ushort)(v10->size + v12);
                        v10[1].src.addr = v13;
                        v14 = (ushort)(v10[1].size + v13);
                        v10[2].src.addr = v14;
                        r6 = (ushort*)(g_ram + v14);
                        v10[3].src.addr = (ushort)(v10[2].size + v14);
                        v10->src.bank = 126;
                        v10[1].src.bank = 126;
                        v10[2].src.bank = 126;
                        v10[3].src.bank = 126;
                        vram_write_queue_tail = (ushort)(v3 + 28);
                    }
                    else
                    {
                        PartiallyQueueVramForSingleScreenPlm(a, v3, r20, 0);
                        v15 = gVramWriteEntry(v3);
                        v15[1].vram_dst = (ushort)(v15[0].vram_dst + 32);
                        r0 = (ushort*)(g_ram + v15[0].src.addr);
                        r6 = (ushort*)(g_ram + v15[1].src.addr);
                        vram_write_queue_tail = (ushort)(v3 + 14);
                    }
                    r18 *= 2;
                    r3 = (ushort)(r18 + v1 + 2);
                    v16 = 0;
                    while (true)
                    {
                        x = *(ushort*)RomPtr_84orRAM(r3);
                        v17 = (ushort)(x & 0x3FF);
                        v18 = (short)(x & 0xC00);
                        if ((x & 0xC00) != 0)
                        {
                            if (v18 == 1024)
                            {
                                r0[v16 >> 1] = (ushort)(tile_table.tables[v17].top_right ^ 0x4000);
                                r6[v16 >> 1] = (ushort)(tile_table.tables[v17].bottom_right ^ 0x4000);
                                v19 = (ushort)(v16 + 2);
                                r0[v19 >> 1] = (ushort)(tile_table.tables[v17].top_left ^ 0x4000);
                                r6[v19 >> 1] = (ushort)(tile_table.tables[v17].bottom_left ^ 0x4000);
                            }
                            else if (v18 == 2048)
                            {
                                r0[v16 >> 1] = (ushort)(tile_table.tables[v17].bottom_left ^ 0x8000);
                                r6[v16 >> 1] = (ushort)(tile_table.tables[v17].top_left ^ 0x8000);
                                v19 = (ushort)(v16 + 2);
                                r0[v19 >> 1] = (ushort)(tile_table.tables[v17].bottom_right ^ 0x8000);
                                r6[v19 >> 1] = (ushort)(tile_table.tables[v17].top_right ^ 0x8000);
                            }
                            else
                            {
                                r0[v16 >> 1] = (ushort)(tile_table.tables[v17].bottom_right ^ 0xC000);
                                r6[v16 >> 1] = (ushort)(tile_table.tables[v17].top_right ^ 0xC000);
                                v19 = (ushort)(v16 + 2);
                                r0[v19 >> 1] = (ushort)(tile_table.tables[v17].bottom_left ^ 0xC000);
                                r6[v19 >> 1] = (ushort)(tile_table.tables[v17].top_left ^ 0xC000);
                            }
                        }
                        else
                        {
                            r0[v16 >> 1] = tile_table.tables[v17].top_left;
                            r6[v16 >> 1] = tile_table.tables[v17].bottom_left;
                            v19 = (ushort)(v16 + 2);
                            r0[v19 >> 1] = tile_table.tables[v17].top_right;
                            r6[v19 >> 1] = tile_table.tables[v17].bottom_right;
                        }
                        v16 = (ushort)(v19 + 2);
                        r3 += 2;
                        plm_draw_tilemap_index += 8;
                        if (!Sign16(plm_draw_tilemap_index - 512))
                            break;
                        if (--r20 == 0)
                            goto LABEL_70;
                    }
                }
            }
        }
        end_7:
        ;
    }

    public static byte* PlmInstr_MovePlmDownOneBlock(byte* plmp, ushort k)  // 0x84AB00
    {
        plm_block_indices[k >> 1] += (ushort)(2 * room_width_in_blocks);
        return plmp;
    }

    public static byte PlmSetup_CrumbleBotwoonWall(ushort j)  // 0x84AB28
    {
        plm_instruction_timer[j >> 1] = 64;
        return 0;
    }

    public static byte* PlmInstr_Scroll_0_1_Blue(byte* plmp, ushort k)  // 0x84AB51
    {
        *(ushort*)scrolls = 257;
        return plmp;
    }

    public static byte* PlmInstr_MovePlmDownOneBlock_0(byte* plmp, ushort k)  // 0x84AB59
    {
        plm_block_indices[k >> 1] += (ushort)(2 * room_width_in_blocks);
        return plmp;
    }

    public static byte* PlmInstr_ABD6(byte* plmp, ushort k)  // 0x84ABD6
    {
        plm_block_indices[k >> 1] += 2;
        return plmp;
    }

    public static void PlmPreInstr_PositionSamusAndInvincible(ushort k)  // 0x84AC89
    {
        int v1 = k >> 1;
        samus_x_pos = plm_variable[v1];
        samus_y_pos = plm_variables[v1];
        samus_invincibility_timer |= 0x10;
    }

    public static byte* PlmInstr_DealDamage_2(byte* plmp, ushort k)  // 0x84AC9D
    {
        samus_periodic_damage += Code(0x84ACAA, 2);
        return plmp;
    }

    public static byte* PlmInstr_GiveInvincibility(byte* plmp, ushort k)  // 0x84ACB1
    {
        samus_invincibility_timer = 48;
        return plmp;
    }

    public static byte* PlmInstr_Draw0x38FramesOfRightTreadmill(byte* plmp, ushort k)  // 0x84AD43
    {
        WriteRowOfLevelDataBlockAndBTS(k, 0x30ff, 0x8, 0x38);
        return plmp;
    }

    public static byte* PlmInstr_Draw0x38FramesOfLeftTreadmill(byte* plmp, ushort k)  // 0x84AD58
    {
        WriteRowOfLevelDataBlockAndBTS(k, 0x30ff, 0x9, 0x38);
        return plmp;
    }

    public static byte* PlmInstr_GotoIfSamusHealthFull(byte* plmp, ushort k)  // 0x84AE35
    {
        if (samus_max_health != samus_health)
            return plmp + 2;
        CallSomeSamusCode(1);
        return (byte*)(nuint)(Word(plmp));
    }

    public static byte* PlmInstr_GotoIfMissilesFull(byte* plmp, ushort k)  // 0x84AEBF
    {
        if (samus_max_missiles != samus_missiles)
            return plmp + 2;
        CallSomeSamusCode(1);
        return (byte*)(nuint)(Word(plmp));
    }

    public static byte* PlmInstr_PlaceSamusOnSaveStation(byte* plmp, ushort k)  // 0x84B00E
    {
        samus_x_pos = (ushort)(samus_x_pos + 8 & 0xFFF0);
        MakeSamusFaceForward();
        return plmp;
    }

    public static byte* PlmInstr_DisplayGameSavedMessageBox(byte* plmp, ushort k)  // 0x84B024
    {
        DisplayMessageBox(0x18);
        return plmp;
    }

    public static byte* PlmInstr_EnableMovementAndSetSaveStationUsed(byte* plmp, ushort k)  // 0x84B030
    {
        CallSomeSamusCode(1);
        save_station_lockout_flag = 1;
        return plmp;
    }

    public static byte PlmSetup_SetrupWreckedShipEntrance(ushort j)  // 0x84B04A
    {
        short v2;
        ushort v1 = plm_block_indices[j >> 1];
        v2 = 56;
        do
        {
            level_data[v1 >> 1] = 255;
            v1 += 2;
            --v2;
        }
        while (v2 != 0);
        return 0;
    }

    public static byte PlmSetup_BTS_Brinstar_0x80_Floorplant(ushort j)  // 0x84B0DC
    {
        if ((samus_y_radius + samus_y_pos - 1 & 0xF) == 15)
        {
            int v1 = plm_block_indices[j >> 1] >> 1;
            level_data[v1] &= 0x8FFF;
            int v2 = j >> 1;
            plm_variable[v2] = samus_x_pos;
            plm_variables[v2] = (ushort)(samus_y_pos - 1);
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_BTS_Brinstar_0x81_Ceilingplant(ushort j)  // 0x84B113
    {
        if ((samus_y_pos - samus_y_radius & 0xF) != 0)
            plm_header_ptr[j >> 1] = 0;
        else
        {
            int v1 = plm_block_indices[j >> 1] >> 1;
            level_data[v1] &= 0x8FFF;
            int v2 = j >> 1;
            plm_variable[v2] = samus_x_pos;
            plm_variables[v2] = (ushort)(samus_y_pos + 1);
        }
        return 0;
    }

    public static byte ActivateStationIfSamusCannonLinedUp(ushort a, ushort j)  // 0x84B146
    {
        ushort v2 = 78;
        while (a != plm_block_indices[v2 >> 1])
        {
            v2 -= 2;
            if ((v2 & 0x8000) != 0)
                goto LABEL_7;
        }
        CalculatePlmBlockCoords(plm_id);
        if (((ushort)(16 * plm_y_block) | 0xB) == samus_y_pos)
        {
            int v3 = v2 >> 1;
            plm_instr_list_ptrs[v3] = plm_instruction_list_link_reg[v3];
            plm_instruction_timer[v3] = 1;
            CallSomeSamusCode(6);
            return 1;
        }
        LABEL_7:
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_B6D3_MapStation(ushort j)  // 0x84B18B
    {
        int v1 = j >> 1;
        int v2 = plm_block_indices[v1] >> 1;
        level_data[v2] = (ushort)(level_data[v2] & 0xFFF | 0x8000);
        if (map_station_byte_array[area_index] != 0)
            plm_instr_list_ptrs[v1] = addr_word_84AD76;
        else
        {
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), 0xB047);
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] - 4), 0xB048);
        }
        return 0;
    }

    public static byte PlmSetup_Bts47_MapStationRightAccess(ushort j)  // 0x84B1C8
    {
        if ((samus_collision_direction & 0xF) == 0 && samus_pose == kPose_8A_FaceL_Ranintowall && (samus_pose_x_dir & 4) != 0)
            return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] - 2), j);
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_Bts4_MapStationLeftAccess(ushort j)  // 0x84B1F0
    {
        if ((samus_collision_direction & 0xF) == 1 && samus_pose == kPose_89_FaceR_Ranintowall && (samus_pose_x_dir & 8) != 0)
            return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] + 4), j);
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_PlmB6DF_EnergyStation(ushort j)  // 0x84B21D
    {
        int v1 = j >> 1;
        int v2 = plm_block_indices[v1] >> 1;
        level_data[v2] = (ushort)(level_data[v2] & 0xFFF | 0x8000);
        WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), 0xB049);
        WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] - 2), Low(Fn.PlmSetup_SetrupWreckedShipEntrance));
        return 0;
    }

    public static byte PlmSetup_PlmB6EB_EnergyStation(ushort j)  // 0x84B245
    {
        int v1 = j >> 1;
        int v2 = plm_block_indices[v1] >> 1;
        level_data[v2] = (ushort)(level_data[v2] & 0xFFF | 0x8000);
        WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), 0xB04B);
        WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] - 2), 0xB04C);
        return 0;
    }

    public static byte PlmSetup_B6E3_EnergyStationRightAccess(ushort j)  // 0x84B26D
    {
        if ((samus_collision_direction & 0xF) != 0 || samus_pose != kPose_8A_FaceL_Ranintowall || (samus_pose_x_dir & 4) == 0 || samus_health == samus_max_health)
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
        else
            return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] - 2), j);
    }

    public static byte PlmSetup_B6E7_EnergyStationLeftAccess(ushort j)  // 0x84B29D
    {
        if ((samus_collision_direction & 0xF) == 1 && samus_pose == kPose_89_FaceR_Ranintowall && (samus_pose_x_dir & 8) != 0 && samus_health != samus_max_health)
            return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] + 2), j);
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_B6EF_MissileStationRightAccess(ushort j)  // 0x84B2D0
    {
        if ((samus_collision_direction & 0xF) != 0 || samus_pose != kPose_8A_FaceL_Ranintowall || (samus_pose_x_dir & 4) == 0 || samus_missiles == samus_max_missiles)
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
        return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] - 2), j);
    }

    public static byte PlmSetup_B6F3_MissileStationLeftAccess(ushort j)  // 0x84B300
    {
        if ((samus_collision_direction & 0xF) == 1 && samus_pose == kPose_89_FaceR_Ranintowall && (samus_pose_x_dir & 8) != 0 && samus_missiles != samus_max_missiles)
            return ActivateStationIfSamusCannonLinedUp((ushort)(plm_block_indices[j >> 1] + 2), j);
        else
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
    }

    public static void DeletePlm(ushort j)  // 0x84B333
    {
        plm_header_ptr[j >> 1] = 0;
    }

    public static byte PlmSetup_B638_Rightwards_Extension(ushort j)  // 0x84B33A
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x50FF);
        DeletePlm(j);
        return 0;
    }

    public static byte PlmSetup_B63F_Leftwards_Extension(ushort j)  // 0x84B345
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x5001);
        DeletePlm(j);
        return 0;
    }

    public static byte PlmSetup_B643_Downwards_Extension(ushort j)  // 0x84B350
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xD0FF);
        DeletePlm(j);
        return 0;
    }

    public static byte PlmSetup_B647_Upwards_Extension(ushort j)  // 0x84B35B
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xD001);
        DeletePlm(j);
        return 0;
    }

    public static void SkipDebugDrawInstructionsForScrollPlms(ushort j)  // 0x84B366
    {
        plm_instr_list_ptrs[j >> 1] += 4;
    }

    public static byte PlmSetup_B703_ScrollPLM(ushort j)  // 0x84B371
    {
        int v1 = j >> 1;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0x3046);
        plm_variable[v1] = 0;
        SkipDebugDrawInstructionsForScrollPlms(j);
        return 0;
    }

    public static byte PlmSetup_B707_SolidScrollPLM(ushort j)  // 0x84B382
    {
        int v1 = j >> 1;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0xB046);
        plm_variable[v1] = 0;
        SkipDebugDrawInstructionsForScrollPlms(j);
        return 0;
    }

    public static byte PlmSetup_B6FF_ScrollBlockTouch(ushort j)  // 0x84B393
    {
        int v1 = j >> 1;
        ushort v2 = plm_block_indices[v1];
        plm_block_indices[v1] = 0;
        ushort v3 = 78;
        while (v2 != plm_block_indices[v3 >> 1])
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                while (true)
                { }
        }
        int v4 = v3 >> 1;
        if ((plm_variable[v4] & 0x8000) == 0)
        {
            plm_variable[v4] = 0x8000;
            ++plm_instr_list_ptrs[v4];
            ++plm_instr_list_ptrs[v4];
            plm_instruction_timer[v4] = 1;
        }
        return 0;
    }

    public static byte PlmSetup_DeactivatePlm(ushort j)  // 0x84B3C1
    {
        int v1 = plm_block_indices[j >> 1] >> 1;
        level_data[v1] &= 0x8FFF;
        return 0;
    }

    public static byte PlmSetup_ReturnCarryClear(ushort j)  // 0x84B3D0
    {
        return 0;
    }

    public static byte PlmSetup_ReturnCarrySet(ushort j)  // 0x84B3D2
    {
        return 1;
    }

    public static byte PlmSetup_D094_EnemyBreakableBlock(ushort j)  // 0x84B3D4
    {
        int v1 = plm_block_indices[j >> 1] >> 1;
        level_data[v1] &= 0xFFF;
        return 0;
    }

    public static byte UNUSED_sub_84B3E3(ushort j)  // 0x84B3E3
    {
        return 0;
    }

    public static byte PlmSetup_B70F_IcePhysics(ushort j)  // 0x84B3EB
    {
        if ((samus_y_radius + samus_y_pos - 1 & 0xF) == 7 || (samus_y_radius + samus_y_pos - 1 & 0xF) == 15)
            *(ushort*)Ptr(ref samus_x_decel_mult) = 16;
        return 0;
    }

    public static byte PlmSetup_QuicksandSurface(ushort j)
    {
        samus_has_momentum_flag = 0;
        speed_boost_counter = 0;
        samus_echoes_sound_flag = 0;
        samus_x_extra_run_subspeed = 0;
        samus_x_extra_run_speed = 0;
        samus_x_base_subspeed &= 0x7fff;
        samus_x_base_speed = 0;
        ushort v1 = 0;
        if ((equipped_items & 0x20) != 0)
            v1 = 2;
        if (inside_block_reaction_samus_point == 0)
            kPlmSetup_QuicksandSurface[samus_y_dir & 3](v1);
        return 0;
    }

    public static void PlmSetup_QuicksandSurface_0(ushort j)  // 0x84B447
    {
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        extra_samus_y_subdisplacement = 0;
        extra_samus_y_displacement = 0;
        *(ushort*)((byte*)Ptr(ref extra_samus_y_subdisplacement) + 1) = g_word_84B48F[j >> 1];
    }

    public static void PlmSetup_QuicksandSurface_1(ushort j)  // 0x84B45A
    {
        int v1 = j >> 1;
        if (g_word_84B493[v1] < *(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1))
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            *(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1) = g_word_84B493[v1];
        }
        extra_samus_y_subdisplacement = 0;
        extra_samus_y_displacement = 0;
        *(ushort*)((byte*)Ptr(ref extra_samus_y_subdisplacement) + 1) = g_word_84B48B[v1];
    }

    public static void PlmSetup_QuicksandSurface_2(ushort j)  // 0x84B47B
    {
        extra_samus_y_subdisplacement = 0;
        extra_samus_y_displacement = 0;
        *(ushort*)((byte*)Ptr(ref extra_samus_y_subdisplacement) + 1) = g_word_84B48B[j >> 1];
        autojump_timer = 0;
    }

    public static byte PlmSetup_B71F_SubmergingQuicksand(ushort j)  // 0x84B497
    {
        autojump_timer = 0;
        extra_samus_y_subdisplacement = 0x2000;
        extra_samus_y_displacement = 1;
        return 0;
    }

    public static byte PlmSetup_B723_SandfallsSlow(ushort j)  // 0x84B4A8
    {
        extra_samus_y_subdisplacement = 0x4000;
        extra_samus_y_displacement = 1;
        return 0;
    }

    public static byte PlmSetup_B727_SandFallsFast(ushort j)  // 0x84B4B6
    {
        extra_samus_y_subdisplacement = 0xc000;
        extra_samus_y_displacement = 1;
        return 0;
    }

    public static byte PlmSetup_QuicksandSurfaceB(ushort j)
    {
        if ((samus_collision_direction & 2) == 0)
            return 0;
        if (cur_coll_amt32 == null)
        {
            Unreachable();
            return 0;
        }
        switch (samus_y_dir & 3)
        {
            case 0:
            case 3:
                if ((samus_collision_direction & 0xF) == 3)
                    if (samus_contact_damage_index == 1)
                    {
                        *cur_coll_amt32 = 0;
                        return 1;
                    }
                    else
                    {
                        if ((ushort)(*cur_coll_amt32 >> 8) > 0x30)
                            *cur_coll_amt32 = (int)((uint)*cur_coll_amt32 & 0xff0000ffu | 0x3000);
                        flag_samus_in_quicksand++;
                    }
                break;
            case 2:
                if (samus_contact_damage_index == 1)
                {
                    *cur_coll_amt32 = 0;
                    return 1;
                }
                else
                {
                    flag_samus_in_quicksand++;
                    return 0;
                }
        }
        return 0;
    }

    public static byte PlmSetup_B737_SubmergingQuicksand(ushort j)  // 0x84B541
    {
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_subaccel = 0;
        samus_y_accel = 0;
        return 0;
    }

    public static byte PlmSetup_B73B_B73F_SandFalls(ushort j)  // 0x84B54F
    {
        return 0;
    }

    public static byte PlmSetup_ClearShitroidInvisibleWall(ushort j)  // 0x84B551
    {
        short v2;
        ushort v1 = plm_block_indices[j >> 1];
        v2 = 10;
        do
        {
            level_data[v1 >> 1] &= 0xFFF;
            v1 += (ushort)(room_width_in_blocks * 2);
            --v2;
        }
        while (v2 != 0);
        return 0;
    }

    public static byte PlmSetup_B767_ClearShitroidInvisibleWall(ushort j)  // 0x84B56F
    {
        short v2;
        ushort v1 = plm_block_indices[j >> 1];
        v2 = 10;
        do
        {
            level_data[v1 >> 1] = (ushort)(level_data[v1 >> 1] & 0xFFF | 0x8000);
            v1 += (ushort)(room_width_in_blocks * 2);
            --v2;
        }
        while (v2 != 0);
        return 0;
    }

    public static byte PlmSetup_B76B_SaveStationTrigger(ushort j)  // 0x84B590
    {
        if (power_bomb_explosion_status == 0 && (samus_pose == kPose_01_FaceR_Normal || samus_pose == kPose_02_FaceL_Normal) && save_station_lockout_flag == 0 && (samus_collision_direction & 0xF) == 3)
        {
            CalculatePlmBlockCoords(j);
            if ((ushort)(samus_x_pos - 8) >> 4 == plm_x_block)
            {
                int v1 = j >> 1;
                ushort v2 = plm_block_indices[v1];
                plm_block_indices[v1] = 0;
                plm_header_ptr[v1] = 0;
                ushort v3 = 78;
                while (v2 != plm_block_indices[v3 >> 1])
                {
                    v3 -= 2;
                    if ((v3 & 0x8000) != 0)
                        return 1;
                }
                int v4 = v3 >> 1;
                ++plm_instr_list_ptrs[v4];
                ++plm_instr_list_ptrs[v4];
                plm_instruction_timer[v4] = 1;
            }
        }
        return 1;
    }

    public static byte PlmSetup_B76F_SaveStation(ushort j)  // 0x84B5EE
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xB04D);
        return 0;
    }

    public static byte PlmSetup_MotherBrainRoomEscapeDoor(ushort j)  // 0x84B5F8
    {
        ushort v1 = plm_block_indices[j >> 1];
        WriteLevelDataBlockTypeAndBts(v1, 0x9001);
        ushort v2 = (ushort)(room_width_in_blocks * 2 + v1);
        WriteLevelDataBlockTypeAndBts(v2, 0xD0FF);
        ushort v3 = (ushort)(room_width_in_blocks * 2 + v2);
        WriteLevelDataBlockTypeAndBts(v3, 0xD0FF);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v3), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_B7EB_EnableSoundsIn32Frames(ushort j)  // 0x84B7C3
    {
        ushort v1;
        if (area_index == 6)
            v1 = 32;
        else
            v1 = 240;
        int v2 = j >> 1;
        plm_timers[v2] = v1;
        plm_pre_instrs[v2] = Low(Fn.PlmPreInstr_B7EB_DecTimerEnableSoundsDeletePlm);
        return 0;
    }

    public static void PlmPreInstr_B7EB_DecTimerEnableSoundsDeletePlm(ushort k)  // 0x84B7DD
    {
        int v2 = k >> 1;
        if (plm_timers[v2]-- == 1)
        {
            debug_disable_sounds = 0;
            plm_header_ptr[v2] = 0;
        }
    }

    public static void PlmPreInstr_WakeAndLavaIfBoosterCollected(ushort k)  // 0x84B7EF
    {
        if ((collected_items & 0x2000) != 0)
        {
            if ((fx_target_y_pos & 0x8000) != 0)
                plm_header_ptr[k >> 1] = 0;
            else
            {
                fx_y_vel = 0xff80;
                int v1 = k >> 1;
                plm_instruction_timer[v1] = 1;
                ++plm_instr_list_ptrs[v1];
                ++plm_instr_list_ptrs[v1];
                plm_timers[v1] = 0;
            }
        }
        else
        {
            fx_target_y_pos = 0xffff;
            fx_y_vel = 0;
            fx_timer = 0;
            earthquake_timer = 0;
            plm_header_ptr[k >> 1] = 0;
        }
    }

    public static void PlmPreInstr_WakePLMAndStartFxMotionSamusFarLeft(ushort k)  // 0x84B82A
    {
        if (samus_x_pos <= 0xAE0)
        {
            fx_timer = 1;
            int v1 = k >> 1;
            plm_instruction_timer[v1] = 1;
            ++plm_instr_list_ptrs[v1];
            ++plm_instr_list_ptrs[v1];
            plm_timers[v1] = 0;
        }
    }

    private static readonly ConstTable<ushort> g_word_84B876 = Table<ushort>([
        0x72b, 0x1bf, 0xff50, 0x50a, 0x167, 0xff20, 0x244, 0x100, 0xff20, 0x8000,
    ], at: 0x84B876);
    public static void PlmPreInstr_AdvanceLavaSamusMovesLeft(ushort k)  // 0x84B846
    {
        int v1 = k >> 1;
        ushort v2 = plm_timers[v1];
        int v3 = v2 >> 1;
        ushort v4 = g_word_84B876[v3];
        if ((v4 & 0x8000) != 0)
            SetEventHappened(0x15);
        else if (v4 >= samus_x_pos)
        {
            if (g_word_84B876[v3 + 1] < fx_base_y_pos)
                fx_base_y_pos = g_word_84B876[v3 + 1];
            fx_y_vel = g_word_84B876[v3 + 2];
            plm_timers[v1] = (ushort)(v2 + 6);
        }
    }

    public static byte PlmSetup_SpeedBoosterEscape(ushort j)  // 0x84B89C
    {
        if (CheckEventHappened(0x15) != 0)
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static void PlmPreInstr_ShaktoolsRoom(ushort k)  // 0x84B8B0
    {
        if (power_bomb_explosion_status != 0)
        {
            *(ushort*)scrolls = 257;
            *(ushort*)&scrolls[2] = 257;
        }
        if (samus_x_pos > Code(0x84B8C3, 0x348))
        {
            SetEventHappened(0xD);
            plm_header_ptr[k >> 1] = 0;
        }
    }

    public static byte PlmSetup_ShaktoolsRoom(ushort j)  // 0x84B8DC
    {
        *(ushort*)scrolls = 1;
        *(ushort*)&scrolls[2] = 0;
        return 0;
    }

    public static byte WakePlmIfSamusIsBelowAndRightOfTarget(ushort k, ushort x_r18, ushort y_r20)  // 0x84B8FD
    {
        if (x_r18 < samus_x_pos && y_r20 < samus_y_pos)
        {
            int v2 = k >> 1;
            plm_instr_list_ptrs[v2] += 2;
            plm_instruction_timer[v2] = 1;
            return (byte)(false ? 1 : 0);
        }
        return (byte)(true ? 1 : 0);
    }

    public static void PlmPreInstr_OldTourianEscapeShaftEscape(ushort k)  // 0x84B927
    {
        if (WakePlmIfSamusIsBelowAndRightOfTarget(k, 240, 2080) == 0)
            SpawnEprojWithRoomGfx(0xB4B1, 0);
    }

    public static void PlmPreInstr_EscapeRoomBeforeOldTourianEscapeShaft(ushort k)  // 0x84B948
    {
        if (WakePlmIfSamusIsBelowAndRightOfTarget(k, 240, 1344) == 0)
        {
            fx_y_vel = 0xff98;
            fx_timer = 16;
        }
    }

    public static byte PlmSetup_B974(ushort j)  // 0x84B96C
    {
        return 0;
    }

    public static byte PlmSetup_B9C1_CrittersEscapeBlock(ushort j)  // 0x84B978
    {
        if (projectile_type[projectile_index >> 1] != 0)
        {
            int v1 = j >> 1;
            int v2 = plm_block_indices[v1] >> 1;
            ushort v3 = (ushort)(level_data[v2] & 0xF000 | 0x9F);
            plm_variable[v1] = v3;
            level_data[v2] = (ushort)(v3 & 0x8FFF);
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte* PlmInstr_SetCrittersEscapedEvent(byte* plmp, ushort k)  // 0x84B9B9
    {
        SetEventHappened(0xF);
        return plmp;
    }

    public static byte PlmSetup_B9ED_CrittersEscapeBlock(ushort j)  // 0x84B9C5
    {
        ushort v1 = plm_block_indices[j >> 1];
        WriteLevelDataBlockTypeAndBts(v1, 0xC04F);
        ushort v2 = (ushort)(v1 + room_width_in_blocks * 2);
        WriteLevelDataBlockTypeAndBts(v2, 0xD0FF);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 + room_width_in_blocks * 2), 0xD0FF);
        return 0;
    }

    public static byte sub_84B9F1(ushort j)  // 0x84B9F1
    {
        ushort v1 = plm_block_indices[j >> 1];
        level_data[v1 >> 1] = (ushort)(level_data[v1 >> 1] & 0xFFF | 0x8000);
        ushort v2 = (ushort)(room_width_in_blocks * 2 + v1);
        level_data[v2 >> 1] = (ushort)(level_data[v2 >> 1] & 0xFFF | 0x8000);
        ushort v3 = (ushort)(room_width_in_blocks + room_width_in_blocks + v2);
        level_data[v3 >> 1] = (ushort)(level_data[v3 >> 1] & 0xFFF | 0x8000);
        int v4 = (ushort)(room_width_in_blocks * 2 + v3) >> 1;
        level_data[v4] = (ushort)(level_data[v4] & 0xFFF | 0x8000);
        return 0;
    }

    public static byte* PlmInstr_JumpIfSamusHasNoBombs(byte* plmp, ushort k)  // 0x84BA6F
    {
        if ((collected_items & Code(0x84BA72, 0x1000)) != 0)
            return plmp + 2;
        else
            return (byte*)(nuint)(Word(plmp));
    }

    public static byte PlmSetup_BB30_CrateriaMainstreetEscape(ushort j)  // 0x84BB09
    {
        if (CheckEventHappened(0xF) == 0)
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte* PlmInstr_MovePlmRight4Blocks(byte* plmp, ushort k)  // 0x84BB25
    {
        plm_block_indices[k >> 1] += 8;
        return plmp;
    }

    public static void PlmPreInstr_WakePlmIfTriggered(ushort k)  // 0x84BB52
    {
        int v1 = k >> 1;
        if (plm_timers[v1] != 0)
        {
            ++plm_instr_list_ptrs[v1];
            ++plm_instr_list_ptrs[v1];
            plm_instruction_timer[v1] = 1;
            plm_pre_instrs[v1] = addr_locret_84BB6A;
        }
    }

    public static void PlmPreInstr_WakePlmIfTriggeredOrSamusBelowPlm(ushort k)  // 0x84BB6B
    {
        CalculatePlmBlockCoords(k);
        if (samus_x_pos >> 4 == plm_x_block && (ushort)((samus_y_pos >> 4) - plm_y_block) < 5 || plm_timers[k >> 1] != 0)
        {
            int v1 = k >> 1;
            ++plm_instr_list_ptrs[v1];
            ++plm_instr_list_ptrs[v1];
            plm_instruction_timer[v1] = 1;
            plm_pre_instrs[v1] = Low(Fn.PlmPreInstr_Empty5);
        }
    }

    public static void PlmPreInstr_WakePlmIfTriggeredOrSamusAbovePlm(ushort k)  // 0x84BBA4
    {
        CalculatePlmBlockCoords(k);
        if (samus_x_pos >> 4 == plm_x_block && (ushort)((samus_y_pos >> 4) - plm_y_block) >= 0xFFFC || plm_timers[k >> 1] != 0)
        {
            int v1 = k >> 1;
            ++plm_instr_list_ptrs[v1];
            ++plm_instr_list_ptrs[v1];
            plm_instruction_timer[v1] = 1;
            plm_pre_instrs[v1] = addr_locret_84BBDC;
        }
    }

    public static byte* PlmInstr_ClearTrigger(byte* plmp, ushort k)  // 0x84BBDD
    {
        plm_timers[k >> 1] = 0;
        return plmp;
    }

    public static byte* PlmInstr_SpawnEproj(byte* plmp, ushort k)  // 0x84BBE1
    {
        SpawnEprojWithRoomGfx(Word(plmp), 0);
        return plmp + 2;
    }

    public static byte* PlmInstr_WakeEprojAtPlmPos(byte* plmp, ushort k)  // 0x84BBF0
    {
        int i;
        ushort v2 = plm_block_indices[k >> 1];
        for (i = 34; i >= 0; i -= 2)
            if (v2 == eproj_E[i >> 1])
                break;
        int v4 = i >> 1;
        eproj_instr_timers[v4] = 1;
        eproj_instr_list_ptr[v4] += 2;
        return plmp + 2;
    }

    public static void PlmPreInstr_GoToLinkInstrIfShot(ushort k)  // 0x84BD0F
    {
        int v2 = k >> 1;
        if (plm_timers[v2] != 0)
        {
            plm_timers[v2] = 0;
            plm_instr_list_ptrs[v2] = plm_instruction_list_link_reg[v2];
            plm_instruction_timer[v2] = 1;
        }
    }

    public static void PlmPreInstr_GoToLinkInstrIfShotWithPowerBomb(ushort k)  // 0x84BD26
    {
        int v2 = k >> 1;
        ushort v3 = plm_timers[v2];
        if (v3 != 0)
        {
            if ((v3 & 0xF00) == 768)
            {
                plm_timers[v2] = 0;
                plm_instr_list_ptrs[v2] = plm_instruction_list_link_reg[v2];
                plm_instruction_timer[v2] = 1;
                return;
            }
            QueueSfx2_Max6(0x57);
        }
        plm_timers[v2] = 0;
    }

    public static void PlmPreInstr_GoToLinkInstrIfShotWithAnyMissile(ushort k)  // 0x84BD50
    {
        short v3 = 0;
        ushort v2 = 0;
        int v4 = 0;
        v2 = plm_timers[k >> 1];
        if (v2 != 0)
        {
            v3 = (short)(v2 & 0xF00);
            if (v3 == 512)
            {
                plm_variables[k >> 1] = 119;
                goto LABEL_4;
            }
            if (!(v3 == 256))
                goto end_1;
        LABEL_4:
            ;
            v4 = k >> 1;
            plm_timers[v4] = 0;
            plm_instr_list_ptrs[v4] = plm_instruction_list_link_reg[v4];
            plm_instruction_timer[v4] = 1;
            return;
        end_1:
            ;
            QueueSfx2_Max6(0x57);
        }
        plm_timers[k >> 1] = 0;
    }

    public static void PlmPreInstr_GoToLinkInstrIfShotWithSuperMissile(ushort k)  // 0x84BD88
    {
        int v2 = k >> 1;
        ushort v3 = plm_timers[v2];
        if (v3 != 0)
        {
            if ((v3 & 0xF00) == 512)
            {
                plm_timers[v2] = 0;
                plm_instr_list_ptrs[v2] = plm_instruction_list_link_reg[v2];
                plm_instruction_timer[v2] = 1;
                return;
            }
            QueueSfx2_Max6(0x57);
        }
        plm_timers[v2] = 0;
    }

    public static void PlmPreInstr_GoToLinkInstruction(ushort k)  // 0x84BDB2
    {
        int v2 = k >> 1;
        plm_timers[v2] = 0;
        plm_instr_list_ptrs[v2] = plm_instruction_list_link_reg[v2];
        plm_instruction_timer[v2] = 1;
    }

    public static void PlmPreInstr_PlayDudSound(ushort k)  // 0x84BE1C
    {
        int v2 = k >> 1;
        if (plm_timers[v2] != 0)
            QueueSfx2_Max6(0x57);
        plm_timers[v2] = 0;
    }

    public static void PlmPreInstr_GotoLinkIfBoss1Dead(ushort k)  // 0x84BDD4
    {
        if ((CheckBossBitForCurArea(1) & 1) != 0)
            PlmPreInstr_GoToLinkInstruction(k);
        else
            PlmPreInstr_PlayDudSound(k);
    }

    public static void PlmPreInstr_GotoLinkIfMiniBossDead(ushort k)  // 0x84BDE3
    {
        if ((CheckBossBitForCurArea(2) & 1) != 0)
            PlmPreInstr_GoToLinkInstruction(k);
        else
            PlmPreInstr_PlayDudSound(k);
    }

    public static void PlmPreInstr_GotoLinkIfTorizoDead(ushort k)  // 0x84BDF2
    {
        if ((CheckBossBitForCurArea(4) & 1) != 0)
            PlmPreInstr_GoToLinkInstruction(k);
        else
            PlmPreInstr_PlayDudSound(k);
    }

    public static void PlmPreInstr_GotoLinkIfEnemyDeathQuotaOk(ushort k)  // 0x84BE01
    {
        if (num_enemies_killed_in_room < num_enemy_deaths_left_to_clear)
            PlmPreInstr_PlayDudSound(k);
        else
        {
            SetEventHappened(0);
            PlmPreInstr_GoToLinkInstruction(k);
        }
    }

    public static void PlmPreInstr_GotoLinkIfTourianStatueFinishedProcessing(ushort k)  // 0x84BE1F
    {
        if ((tourian_entrance_statue_finished & 0x8000) == 0)
            PlmPreInstr_PlayDudSound(k);
        else
            PlmPreInstr_GoToLinkInstruction(k);
    }

    public static void PlmPreInstr_GotoLinkIfCrittersEscaped(ushort k)  // 0x84BE30
    {
        if ((CheckEventHappened(0xF) & 1) != 0)
            PlmPreInstr_GoToLinkInstruction(k);
        else
            PlmPreInstr_PlayDudSound(k);
    }

    public static byte* PlmInstr_SetGreyDoorPreInstr(byte* plmp, ushort k)  // 0x84BE3F
    {
        plm_pre_instrs[k >> 1] = kGrayDoorPreInstrs[plm_variable[k >> 1] >> 1];
        return plmp;
    }

    public static byte PlmSetup_C806_LeftGreenGateTrigger(ushort j)  // 0x84C54D
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) == 512)
            return sub_84C63F(j);
        QueueSfx2_Max6(0x57);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C80A_RightGreenGateTrigger(ushort j)  // 0x84C56C
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) == 512)
            return sub_84C647(j);
        QueueSfx2_Max6(0x57);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C80E_LeftRedGateTrigger(ushort j)  // 0x84C58B
    {
        short v1;
        v1 = (short)(projectile_type[projectile_index >> 1] & 0xFFF);
        if (v1 == 256 || v1 == 512)
            return sub_84C63F(j);
        QueueSfx2_Max6(0x57);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C812_RightRedGateTrigger(ushort j)  // 0x84C5AF
    {
        short v1;
        v1 = (short)(projectile_type[projectile_index >> 1] & 0xFFF);
        if (v1 == 256 || v1 == 512)
            return sub_84C647(j);
        QueueSfx2_Max6(0x57);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C822_RightYellowGateTrigger(ushort j)  // 0x84C5F1
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) != 768)
            return sub_84C647(j);
        QueueSfx2_Max6(0x57);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C81E_LeftYellowGateTrigger(ushort j)  // 0x84C5D3
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) == 768)
            return sub_84C63F(j);
        QueueSfx2_Max6(0x57);
        int v1 = j >> 1;
        plm_header_ptr[v1] = 0;
        return PlmSetup_C822_RightYellowGateTrigger(j);
    }

    public static byte PlmSetup_C81A_RightBlueGateTrigger(ushort j)  // 0x84C627
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) != 768)
            return sub_84C647(j);
        plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_C816_LeftBlueGateTrigger(ushort j)  // 0x84C610
    {
        if ((projectile_type[projectile_index >> 1] & 0xFFF) != 768)
            return sub_84C63F(j);
        plm_header_ptr[j >> 1] = 0;
        return PlmSetup_C81A_RightBlueGateTrigger(j);
    }

    public static byte sub_84C63F(ushort j)  // 0x84C63F
    {
        return sub_84C64C(j, (ushort)(plm_block_indices[j >> 1] + 2));
    }

    public static byte sub_84C647(ushort j)  // 0x84C647
    {
        return sub_84C64C(j, (ushort)(plm_block_indices[j >> 1] - 2));
    }

    public static byte sub_84C64C(ushort j, ushort a)  // 0x84C64C
    {
        ushort v2 = 78;
        while (a != plm_block_indices[v2 >> 1])
        {
            v2 -= 2;
            if ((v2 & 0x8000) != 0)
                goto LABEL_7;
        }
        int v3;
        v3 = v2 >> 1;
        if (plm_timers[v3] == 0)
            ++plm_timers[v3];
        LABEL_7:
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static void SetBts0x10FiveStepsDown(ushort j)  // 0x84C66A
    {
        ushort v1 = SetBtsTo0x10AdvanceRow((ushort)(plm_block_indices[j >> 1] >> 1));
        ushort v2 = SetBtsTo0x10AdvanceRow(v1);
        ushort v3 = SetBtsTo0x10AdvanceRow(v2);
        ushort v4 = SetBtsTo0x10AdvanceRow(v3);
        SetBtsTo0x10AdvanceRow(v4);
    }

    public static ushort SetBtsTo0x10AdvanceRow(ushort k)  // 0x84C67F
    {
        *(ushort*)&BTS[k] = (ushort)(BTS[k + 1] << 8 | 0x10);
        return (ushort)(room_width_in_blocks + k);
    }

    public static void SetBts0x10FiveStepsUp(ushort j)  // 0x84C694
    {
        ushort v1 = SetBtsTo0x10AdvanceRowUp((ushort)(plm_block_indices[j >> 1] >> 1));
        ushort v2 = SetBtsTo0x10AdvanceRowUp(v1);
        ushort v3 = SetBtsTo0x10AdvanceRowUp(v2);
        ushort v4 = SetBtsTo0x10AdvanceRowUp(v3);
        SetBtsTo0x10AdvanceRowUp(v4);
    }

    public static ushort SetBtsTo0x10AdvanceRowUp(ushort k)  // 0x84C6A9
    {
        *(ushort*)&BTS[k] = (ushort)(BTS[k + 1] << 8 | 0x10);
        return (ushort)(k - room_width_in_blocks);
    }

    public static byte PlmSetup_C82A_DownwardsClosedGate(ushort j)  // 0x84C6BE
    {
        SpawnEprojWithRoomGfx(0xE659, 0);
        SetBts0x10FiveStepsDown(j);
        return 0;
    }

    public static byte PlmSetup_C832_UpwardsClosedGate(ushort j)  // 0x84C6CB
    {
        SpawnEprojWithRoomGfx(0xE675, 0);
        SetBts0x10FiveStepsUp(j);
        return 0;
    }

    public static byte PlmSetup_C826_DownwardsOpenGate(ushort j)  // 0x84C6D8
    {
        SetBts0x10FiveStepsDown(j);
        return 0;
    }

    public static byte PlmSetup_C82E_UpwardsOpenGate(ushort j)  // 0x84C6DC
    {
        SetBts0x10FiveStepsUp(j);
        return 0;
    }

    public static byte PlmSetup_C836_DownwardsGateShootblock(ushort j)  // 0x84C6E0
    {
        int v1 = j >> 1;
        plm_instr_list_ptrs[v1] = kDowardGatePlmListPtrs[plm_room_arguments[v1] >> 1];
        ushort v2 = kDowardGateLeftBlockBts[plm_room_arguments[v1] >> 1];
        if (v2 != 0)
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] - 2), v2);
        ushort v3 = kDowardGateRightBlockBts[plm_room_arguments[v1] >> 1];
        if (v3 != 0)
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), v3);
        return 0;
    }

    public static byte PlmSetup_C73A_UpwardsGateShootblock(ushort j)  // 0x84C73A
    {
        int v1 = j >> 1;
        plm_instr_list_ptrs[v1] = kUpwardGatePlmListPtrs[plm_room_arguments[v1] >> 1];
        ushort v2 = kUpwardGateLeftBlockBts[plm_room_arguments[v1] >> 1];
        if (v2 != 0)
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] - 2), v2);
        ushort v3 = kUpwardGateRightBlockBts[plm_room_arguments[v1] >> 1];
        if (v3 != 0)
            WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), v3);
        return 0;
    }

    public static byte PlmSetup_C794_GreyDoor(ushort j)  // 0x84C794
    {
        int v1 = j >> 1;
        plm_variable[v1] = (ushort)((ushort)((byte)(plm_room_arguments[v1] >> 8) & 0x7C) >> 1);
        plm_room_arguments[v1] &= 0x83ff;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0xC044);
        return 0;
    }

    public static byte PlmSetup_Door_Colored(ushort j)  // 0x84C7B1
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xC044);
        return 0;
    }

    public static byte PlmSetup_Door_Blue(ushort j)  // 0x84C7BB
    {
        if (!SharedCode.Has(HackRule.PowerBombsOpenBlueDoors) && !Sign16(projectile_index) && (projectile_type[projectile_index >> 1] & 0xF00) == 768)
            plm_header_ptr[j >> 1] = 0;
        else
        {
            ushort v1 = plm_block_indices[j >> 1];
            level_data[v1 >> 1] = (ushort)(level_data[v1 >> 1] & 0xFFF | 0x8000);
        }
        return 0;
    }

    public static byte PlmSetup_Door_Strange(ushort j)  // 0x84C7E2
    {
        int v1 = j >> 1;
        ushort v2 = plm_block_indices[v1];
        plm_block_indices[v1] = 0;
        ushort v3 = 78;
        while (v2 != plm_block_indices[v3 >> 1])
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                return 0;
        }
        plm_timers[v3 >> 1] = (ushort)(projectile_type[(short)projectile_index >> 1] & 0x1FFF | 0x8000);
        return 0;
    }

    public static byte* PlmInstr_SetBtsTo1(byte* plmp, ushort k)  // 0x84CD93
    {
        BTS[plm_block_indices[k >> 1] >> 1] = 1;
        return plmp;
    }

    public static byte PlmSetup_D028_D02C_Unused(ushort j)  // 0x84CDC2
    {
        if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack)
        {
            int v1 = j >> 1;
            int v2 = plm_block_indices[v1] >> 1;
            ushort v3 = level_data[v2];
            plm_variable[v1] = v3;
            level_data[v2] = (ushort)(v3 & 0xFFF);
            return 0;
        }
        else
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
    }

    public static byte PlmSetup_RespawningSpeedBoostBlock(ushort j)  // 0x84CDEA
    {
        if ((speed_boost_counter & 0xF00) == 1024 || samus_pose == kPose_C9_FaceR_Shinespark_Horiz || samus_pose == kPose_CA_FaceL_Shinespark_Horiz || samus_pose == kPose_CB_FaceR_Shinespark_Vert || samus_pose == kPose_CC_FaceL_Shinespark_Vert || samus_pose == kPose_CD_FaceR_Shinespark_Diag || samus_pose == kPose_CE_FaceL_Shinespark_Diag)
        {
            int v1 = j >> 1;
            int v2 = plm_block_indices[v1] >> 1;
            ushort v3 = (ushort)(level_data[v2] & 0xF000 | 0xB6);
            plm_variable[v1] = v3;
            level_data[v2] = (ushort)(v3 & 0xFFF);
            return 0;
        }
        else
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
    }

    public static byte PlmSetup_RespawningCrumbleBlock(ushort j)  // 0x84CE37
    {
        if ((samus_collision_direction & 0xF) == 3)
        {
            int v1 = j >> 1;
            int v2 = plm_block_indices[v1] >> 1;
            ushort v3 = (ushort)(level_data[v2] & 0xF000 | 0xBC);
            plm_variable[v1] = v3;
            level_data[v2] = (ushort)(v3 & 0x8FFF);
            plm_instruction_timer[v1] = 4;
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_RespawningShotBlock(ushort j)  // 0x84CE6B
    {
        int v1 = j >> 1;
        int v2 = plm_block_indices[v1] >> 1;
        ushort v3 = (ushort)(level_data[v2] & 0xF000 | 0x52);
        plm_variable[v1] = v3;
        level_data[v2] = (ushort)(v3 & 0x8FFF);
        return 0;
    }

    public static byte PlmSetup_RespawningBombBlock(ushort j)  // 0x84CE83
    {
        if ((speed_boost_counter & 0xF00) == 1024 || samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack || samus_pose == kPose_C9_FaceR_Shinespark_Horiz || samus_pose == kPose_CA_FaceL_Shinespark_Horiz || samus_pose == kPose_CB_FaceR_Shinespark_Vert || samus_pose == kPose_CC_FaceL_Shinespark_Vert || samus_pose == kPose_CD_FaceR_Shinespark_Diag || samus_pose == kPose_CE_FaceL_Shinespark_Diag)
        {
            int v2 = j >> 1;
            int v3 = plm_block_indices[v2] >> 1;
            ushort v4 = (ushort)(level_data[v3] & 0xF000 | 0x58);
            plm_variable[v2] = v4;
            level_data[v3] = (ushort)(v4 & 0xFFF);
            return 0;
        }
        else
        {
            plm_header_ptr[j >> 1] = 0;
            return 1;
        }
    }

    public static byte PlmSetup_RespawningBombBlock2(ushort j)  // 0x84CEDA
    {
        short v1;
        v1 = (short)(projectile_type[projectile_index >> 1] & 0xF00);
        if (v1 == 1280)
        {
            int v5 = j >> 1;
            plm_instr_list_ptrs[v5] += 3;
            int v6 = plm_block_indices[v5] >> 1;
            ushort v7 = (ushort)(level_data[v6] & 0xF000 | 0x58);
            plm_variable[v5] = v7;
            level_data[v6] = (ushort)(v7 & 0x8FFF);
        }
        else if (v1 == 768)
        {
            int v2 = j >> 1;
            int v3 = plm_block_indices[v2] >> 1;
            ushort v4 = (ushort)(level_data[v3] & 0xF000 | 0x58);
            plm_variable[v2] = v4;
            level_data[v3] = (ushort)(v4 & 0x8FFF);
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_RespawningPowerBombBlock(ushort j)  // 0x84CF2E
    {
        short v1;
        v1 = (short)(projectile_type[projectile_index >> 1] & 0xF00);
        if (v1 == 1280)
            plm_instr_list_ptrs[j >> 1] = addr_kPlmInstrList_C91C;
        else if (v1 == 768)
        {
            int v2 = j >> 1;
            int v3 = plm_block_indices[v2] >> 1;
            ushort v4 = (ushort)(level_data[v3] & 0xF000 | 0x57);
            plm_variable[v2] = v4;
            level_data[v3] = (ushort)(v4 & 0x8FFF);
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_D08C_SuperMissileBlockRespawning(ushort j)  // 0x84CF67
    {
        short v1;
        v1 = (short)(projectile_type[projectile_index >> 1] & 0xF00);
        if (v1 == Code(0x84CF70, 1280))
            plm_instr_list_ptrs[j >> 1] = addr_kPlmInstrList_C922;
        else if (v1 == 512)
        {
            int v2 = j >> 1;
            int v3 = plm_block_indices[v2] >> 1;
            ushort v4 = (ushort)(level_data[v3] & 0xF000 | 0x9F);
            plm_variable[v2] = v4;
            level_data[v3] = (ushort)(v4 & 0x8FFF);
        }
        else
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_D08C_CrumbleBlock(ushort j)  // 0x84CFA0
    {
        if ((projectile_type[projectile_index >> 1] & 0xF00) != Code(0x84CFA9, 1280))
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_D0DC_BreakableGrappleBlock(ushort j)  // 0x84CFB5
    {
        int v1 = j >> 1;
        ushort v2 = plm_block_indices[v1];
        plm_variable[v1] = level_data[v2 >> 1];
        *(ushort*)&BTS[v2 >> 1] = (ushort)(BTS[(v2 >> 1) + 1] << 8);
        return 0x41;
    }

    public static byte PlmSetup_D0D8_SetVFlag(ushort j)  // 0x84CFCD
    {
        return 0x41;
    }

    public static byte PlmSetup_D0D8_ClearVflag(ushort j)  // 0x84CFD1
    {
        return 1;
    }

    public static byte PlmSetup_D0E8_GiveSamusDamage(ushort j)  // 0x84CFD5
    {
        ++samus_periodic_damage;
        return 0x41;
    }

    public static byte PlmSetup_D113_LowerNorfairChozoRoomPlug(ushort j)  // 0x84D108
    {
        ushort a = 0;
        level_data[plm_block_indices[j >> 1] >> 1] = (ushort)(a & 0xFFF);
        return 0;
    }

    public static byte PlmSetup_D127(ushort j)  // 0x84D117
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xC000);
        return 0;
    }

    public static byte PlmSetup_D138(ushort j)  // 0x84D12B
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xE000);
        return 0;
    }

    public static byte* PlmInstr_FxBaseYPos_0x2D2(byte* plmp, ushort k)  // 0x84D155
    {
        fx_base_y_pos = Code(0x84D155, 722);
        return plmp;
    }

    public static void PlmPreInstr_DeletePlmAndSpawnTriggerIfBlockDestroyed(ushort k)  // 0x84D15C
    {
        ushort prod = (ushort)(8 * (byte)room_width_in_blocks);
        ushort v1 = (ushort)(2 * (prod + Code8(0x84D16A, 4)));
        if (level_data[v1 >> 1] == 255)
        {
            WriteLevelDataBlockTypeAndBts(v1, 0xB083);
            plm_header_ptr[plm_id >> 1] = 0;
        }
    }

    public static byte PlmSetup_D6DA_LowerNorfairChozoHandTrigger(ushort j)  // 0x84D18F
    {
        if ((collected_items & Code(0x84D192, 0x200)) != 0 && (samus_collision_direction & 0xF) == 3 && (samus_pose == kPose_1D_FaceR_Morphball_Ground || samus_pose == kPose_79_FaceR_Springball_Ground || samus_pose == kPose_7A_FaceL_Springball_Ground))
        {
            SetEventHappened(0xC);
            enemy_data[0].parameter_1 = 1;
            int v2 = plm_block_indices[j >> 1] >> 1;
            level_data[v2] &= 0xFFF;
            CallSomeSamusCode(0);
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0c, field_1 = 0x1d, field_2 = 0xd113 });
        }
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static void PlmPreInstr_IncrementRoomArgIfShotBySuperMissile(ushort k)  // 0x84D1E6
    {
        int v1 = k >> 1;
        ushort v2 = plm_timers[v1];
        if ((v2 & 0xF00) == 512 || (v2 & 0xF00) == 256)
            plm_room_arguments[v1]++;
        plm_timers[v1] = 0;
    }

    public static byte* PlmInstr_GotoIfRoomArgLess(byte* plmp, ushort k)  // 0x84D2F9
    {
        if (plm_room_arguments[k >> 1] >= Word(plmp))
            return plmp + 4;
        else
            return (byte*)(nuint)(Word(plmp + 2));
    }

    public static byte* PlmInstr_SpawnFourMotherBrainGlass(byte* plmp, ushort k)  // 0x84D30B
    {
        QueueSfx3_Max15(0x2E);
        SpawnMotherBrainGlassShatteringShard(Word(plmp + 0));
        SpawnMotherBrainGlassShatteringShard(Word(plmp + 2));
        SpawnMotherBrainGlassShatteringShard(Word(plmp + 4));
        SpawnMotherBrainGlassShatteringShard(Word(plmp + 6));
        return plmp + 8;
    }

    public static void SpawnMotherBrainGlassShatteringShard(ushort a)  // 0x84D331
    {
        SpawnEprojWithRoomGfx(0xCEFC, a);
    }

    public static void PlmPreInstr_WakePlmIfSamusHasBombs(ushort k)  // 0x84D33B
    {
        if ((collected_items & Code(0x84D33E, 0x1000)) != 0)
        {
            int v1 = k >> 1;
            plm_instruction_timer[v1] = 1;
            plm_instr_list_ptrs[v1] += 2;
            plm_pre_instrs[v1] = Low(Fn.nullsub_351);
        }
    }

    public static byte* PlmInstr_SpawnTorizoStatueBreaking(byte* plmp, ushort k)  // 0x84D357
    {
        SpawnEprojWithRoomGfx(0xA993, Word(plmp));
        return plmp + 2;
    }

    public static byte* PlmInstr_QueueSong1MusicTrack(byte* plmp, ushort k)  // 0x84D3C7
    {
        QueueMusic_Delayed8(6);
        return plmp;
    }

    public static byte* PlmInstr_TransferWreckedShipChozoSpikesToSlopes(byte* plmp, ushort k)  // 0x84D3D7
    {
        WriteLevelDataBlockTypeAndBts(0x1608, 0x1012);
        WriteLevelDataBlockTypeAndBts(0x160A, 0x1013);
        return plmp;
    }

    public static byte* PlmInstr_TransferWreckedShipSlopesToChozoSpikes(byte* plmp, ushort k)  // 0x84D3F4
    {
        WriteLevelDataBlockTypeAndBts(0x1608, 0xA000);
        WriteLevelDataBlockTypeAndBts(0x160A, 0xA000);
        return plmp;
    }

    public static void PlmPreInstr_WakeOnKeyPress(ushort k)  // 0x84D4BF
    {
        if ((joypad1_newkeys & (kButton_B | kButton_Y | kButton_Left | kButton_Right | kButton_A | kButton_X)) != 0)
        {
            int v2 = k >> 1;
            plm_instruction_timer[v2] = 1;
            ++plm_instr_list_ptrs[v2];
            ++plm_instr_list_ptrs[v2];
        }
    }

    public static byte* PlmInstr_EnableWaterPhysics(byte* plmp, ushort k)  // 0x84D525
    {
        fx_liquid_options &= 0xfffb;
        return plmp;
    }

    public static byte* PlmInstr_SpawnN00bTubeCrackEproj(byte* plmp, ushort k)  // 0x84D52C
    {
        SpawnEprojWithRoomGfx(0xD904, 0);
        return plmp;
    }

    public static byte* PlmInstr_DiagonalEarthquake(byte* plmp, ushort k)  // 0x84D536
    {
        earthquake_type = 11;
        earthquake_timer = 64;
        return plmp;
    }

    public static byte* PlmInstr_Spawn10shardsAnd6n00bs(byte* plmp, ushort k)  // 0x84D543
    {
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 2);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 4);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 6);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 8);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0xA);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0xC);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0xE);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0x10);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeShards, 0x12);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 0);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 2);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 4);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 6);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 8);
        SpawnEprojWithRoomGfx(addr_kEproj_N00bTubeReleasedAirBubbles, 0xA);
        return plmp;
    }

    public static byte* PlmInstr_DisableSamusControls(byte* plmp, ushort k)  // 0x84D5E6
    {
        CallSomeSamusCode(0);
        return plmp;
    }

    public static byte* PlmInstr_EnableSamusControls(byte* plmp, ushort k)  // 0x84D5EE
    {
        CallSomeSamusCode(1);
        return plmp;
    }

    public static byte PlmSetup_MotherBrainGlass(ushort j)  // 0x84D5F6
    {
        int v1 = j >> 1;
        plm_room_arguments[v1] = 0;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0x8044);
        return 0;
    }

    public static byte PlmSetup_DeletePlmIfAreaTorizoDead(ushort j)  // 0x84D606
    {
        if ((CheckBossBitForCurArea(4) & 1) != 0)
            plm_header_ptr[j >> 1] = 0;
        return 0;
    }

    public static byte PlmSetup_MakeBllockChozoHandTrigger(ushort j)  // 0x84D616
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xB080);
        return 0;
    }

    public static byte PlmSetup_D6F2_WreckedShipChozoHandTrigger(ushort j)  // 0x84D620
    {
        if ((CheckBossBitForCurArea(1) & 1) != 0 && (samus_collision_direction & 0xF) == 3 && (samus_pose == kPose_1D_FaceR_Morphball_Ground || samus_pose == kPose_79_FaceR_Springball_Ground || samus_pose == kPose_7A_FaceL_Springball_Ground))
        {
            enemy_data[0].parameter_1 = 1;
            *(ushort*)&scrolls[7] = 514;
            *(ushort*)&scrolls[13] = 257;
            int v1 = plm_block_indices[j >> 1] >> 1;
            level_data[v1] &= 0xFFF;
            CallSomeSamusCode(0);
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x17, field_1 = 0x1d, field_2 = 0xd6f8 });
        }
        plm_header_ptr[j >> 1] = 0;
        return 1;
    }

    public static byte PlmSetup_D700_MakePlmAirBlock_Unused(ushort j)  // 0x84D67F
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x44);
        return 0;
    }

    public static byte PlmSetup_D704_AlteranateLowerNorfairChozoHand_Unused(ushort j)  // 0x84D689
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x8044);
        return 0;
    }

    public static byte PlmSetup_D708_LowerNorfairChozoBlockUnused(ushort j)  // 0x84D693
    {
        int v1 = j >> 1;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0x8044);
        WriteLevelDataBlockTypeAndBts((ushort)(plm_block_indices[v1] + 2), 0x50FF);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks + room_width_in_blocks + plm_block_indices[v1]), 0xD0FF);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks + room_width_in_blocks + plm_block_indices[v1] + 2), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_D70C_NoobTube(ushort j)  // 0x84D6CC
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x8044);
        return 0;
    }

    public static void PlmPreInstr_WakePlmIfRoomArgumentDoorIsSet(ushort k)  // 0x84D753
    {
        int v2 = k >> 1;
        int idx = PrepareBitAccess(plm_room_arguments[v2]);
        if ((bitmask & opened_door_bit_array[idx]) != 0)
        {
            int v3 = k >> 1;
            plm_pre_instrs[v3] = addr_locret_84D779;
            plm_instr_list_ptrs[v3] = plm_instruction_list_link_reg[v3];
            plm_instruction_timer[v3] = 1;
        }
    }

    public static byte* PlmInstr_ShootEyeDoorProjectileWithProjectileArg(byte* plmp, ushort k)  // 0x84D77A
    {
        SpawnEprojWithRoomGfx(addr_kEproj_EyeDoorProjectile, Word(plmp));
        QueueSfx2_Max6(Code(0x84D785, 0x4C));
        return plmp + 2;
    }

    public static byte* PlmInstr_SpawnEyeDoorSweatEproj(byte* plmp, ushort k)  // 0x84D790
    {
        SpawnEprojWithRoomGfx(addr_kEproj_EyeDoorSweat, Word(plmp));
        return plmp + 2;
    }

    public static byte* PlmInstr_SpawnTwoEyeDoorSmoke(byte* plmp, ushort k)  // 0x84D79F
    {
        SpawnEprojWithRoomGfx(0xE517, 0x30A);
        SpawnEprojWithRoomGfx(0xE517, 0x30A);
        return plmp;
    }

    public static byte* PlmInstr_SpawnEyeDoorSmokeProjectile(byte* plmp, ushort k)  // 0x84D7B6
    {
        SpawnEprojWithRoomGfx(addr_kEproj_EyeDoorSmoke, 0xB);
        return plmp;
    }

    public static byte* PlmInstr_MoveUpAndMakeBlueDoorFacingRight(byte* plmp, ushort k)  // 0x84D7C3
    {
        int v2 = k >> 1;
        ushort blk = plm_block_indices[v2] -= (ushort)(room_width_in_blocks * 2);
        WriteLevelDataBlockTypeAndBts(blk, 0xC041);
        sub_84D7EF(blk);
        return plmp;
    }

    public static byte* PlmInstr_MoveUpAndMakeBlueDoorFacingLeft(byte* plmp, ushort k)  // 0x84D7DA
    {
        int v2 = k >> 1;
        ushort blk = plm_block_indices[v2] -= (ushort)(room_width_in_blocks * 2);
        WriteLevelDataBlockTypeAndBts(blk, 0xC040);
        sub_84D7EF(blk);
        return plmp;
    }

    public static void sub_84D7EF(ushort k)  // 0x84D7EF
    {
        ushort v1 = (ushort)(room_width_in_blocks * 2 + k);
        WriteLevelDataBlockTypeAndBts(v1, 0xD0FF);
        ushort v2 = (ushort)(room_width_in_blocks * 2 + v1);
        WriteLevelDataBlockTypeAndBts(v2, 0xD0FE);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v2), 0xD0FD);
    }

    public static byte PlmSetup_EyeDoorEye(ushort j)  // 0x84DA8C
    {
        int idx = PrepareBitAccess(plm_room_arguments[j >> 1]);
        if ((bitmask & opened_door_bit_array[idx]) == 0)
        {
            int v1 = j >> 1;
            WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0xC044);
            WriteLevelDataBlockTypeAndBts((ushort)(2 * room_width_in_blocks + plm_block_indices[v1]), 0xD0FF);
        }
        return 0;
    }

    public static byte PlmSetup_EyeDoor(ushort j)  // 0x84DAB9
    {
        int idx = PrepareBitAccess(plm_room_arguments[j >> 1]);
        if ((bitmask & opened_door_bit_array[idx]) == 0)
            WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0xA000);
        return 0;
    }

    public static void PlmPreInstr_SetMetroidsClearState_Ev0x10(ushort k)  // 0x84DADE
    {
        if (num_enemies_killed_in_room >= num_enemy_deaths_left_to_clear)
            SetEventHappened(0x10);
    }

    public static void PlmPreInstr_SetMetroidsClearState_Ev0x11(ushort k)  // 0x84DAEE
    {
        if (num_enemies_killed_in_room >= num_enemy_deaths_left_to_clear)
            SetEventHappened(0x11);
    }

    public static void PlmPreInstr_SetMetroidsClearState_Ev0x12(ushort k)  // 0x84DAFE
    {
        if (num_enemies_killed_in_room >= num_enemy_deaths_left_to_clear)
            SetEventHappened(0x12);
    }

    public static void PlmPreInstr_SetMetroidsClearState_Ev0x13(ushort k)  // 0x84DB0E
    {
        if (num_enemies_killed_in_room >= num_enemy_deaths_left_to_clear)
            SetEventHappened(0x13);
    }

    public static byte PlmSetup_SetMetroidRequiredClearState(ushort j)  // 0x84DB1E
    {
        plm_pre_instrs[j >> 1] = off_84DB28[plm_room_arguments[j >> 1] >> 1];
        return 0;
    }

    public static void PlmPreInstr_GotoLinkIfShotWithSuperMissile(ushort k)  // 0x84DB64
    {
        short v1;
        v1 = (short)(plm_timers[k >> 1] & 0xF00);
        if (v1 == 512)
            plm_room_arguments[k >> 1] = 119;
        else if (v1 != 256)
            return;
        int v2 = k >> 1;
        plm_timers[v2] = 0;
        plm_instr_list_ptrs[v2] = plm_instruction_list_link_reg[v2];
        plm_instruction_timer[v2] = 1;
    }

    public static void SetPlmVarPtr(ushort k, ushort a)
    {
        *(ushort*)&g_ram[plm_variable[k >> 1]] = a;
    }

    public static byte* PlmInstr_DamageDraygonTurret(byte* plmp, ushort k)  // 0x84DB8E
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v2), 0xA003);
        return plmp;
    }

    public static byte* PlmInstr_DamageDraygonTurretFacingDownRight(byte* plmp, ushort k)  // 0x84DBB8
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 + 2), 0xA003);
        ushort v3 = plm_block_indices[plm_id >> 1];
        ushort v4 = (ushort)(room_width_in_blocks * 2 + v3);
        WriteLevelDataBlockTypeAndBts(v4, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v4 + 2), 0);
        return plmp;
    }

    public static byte* PlmInstr_DamageDraygonTurretFacingUpRight(byte* plmp, ushort k)  // 0x84DBF7
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 + 2), 0);
        ushort v4 = (ushort)(room_width_in_blocks * 2 + v2);
        WriteLevelDataBlockTypeAndBts(v4, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v4 + 2), 0xA003);
        return plmp;
    }

    public static byte* PlmInstr_DamageDraygonTurret2(byte* plmp, ushort k)  // 0x84DC36
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v2), 0xA003);
        return plmp;
    }

    public static byte* PlmInstr_DamageDraygonTurretFacingDownLeft(byte* plmp, ushort k)  // 0x84DC60
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 - 2), 0xA003);
        ushort v4 = (ushort)(room_width_in_blocks * 2 + v2);
        WriteLevelDataBlockTypeAndBts(v4, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v4 - 2), 0);
        return plmp;
    }

    public static byte* PlmInstr_DamageDraygonTurretFacingUpLeft(byte* plmp, ushort k)  // 0x84DC9F
    {
        SetPlmVarPtr(k, 1);
        ushort v2 = plm_block_indices[k >> 1];
        WriteLevelDataBlockTypeAndBts(v2, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 - 2), 0);
        ushort v4 = (ushort)(v2 + room_width_in_blocks * 2);
        WriteLevelDataBlockTypeAndBts(v4, 0xA003);
        WriteLevelDataBlockTypeAndBts((ushort)(v4 - 2), 0xA003);
        return plmp;
    }

    public static byte PlmSetup_DraygonCannonFacingRight(ushort j)  // 0x84DE94
    {
        int v1 = j >> 1;
        plm_variable[v1] = plm_room_arguments[v1];
        plm_room_arguments[v1] = 0;
        ushort v2 = plm_block_indices[v1];
        WriteLevelDataBlockTypeAndBts(v2, 0xC044);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v2), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_DraygonCannonFacingDiagonalRight(ushort j)  // 0x84DEB9
    {
        int v1 = j >> 1;
        plm_variable[v1] = plm_room_arguments[v1];
        plm_room_arguments[v1] = 0;
        ushort v2 = plm_block_indices[v1];
        WriteLevelDataBlockTypeAndBts(v2, 0xC044);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 + 2), 0x50FF);
        ushort v3 = (ushort)(room_width_in_blocks * 2 + v2);
        WriteLevelDataBlockTypeAndBts(v3, 0xD0FF);
        WriteLevelDataBlockTypeAndBts((ushort)(v3 + 2), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_DraygonCannonFacingLeft(ushort j)  // 0x84DEF0
    {
        int v1 = j >> 1;
        plm_variable[v1] = plm_room_arguments[v1];
        plm_room_arguments[v1] = 0;
        ushort v2 = plm_block_indices[v1];
        WriteLevelDataBlockTypeAndBts(v2, 0xC044);
        WriteLevelDataBlockTypeAndBts((ushort)(room_width_in_blocks * 2 + v2), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_DraygonCannonFacingDiagonalLeft(ushort j)  // 0x84DF15
    {
        int v1 = j >> 1;
        plm_variable[v1] = plm_room_arguments[v1];
        plm_room_arguments[v1] = 0;
        ushort v2 = plm_block_indices[v1];
        WriteLevelDataBlockTypeAndBts(v2, 0xC044);
        WriteLevelDataBlockTypeAndBts((ushort)(v2 - 2), 0x5001);
        ushort v3 = (ushort)(room_width_in_blocks * 2 + v2);
        WriteLevelDataBlockTypeAndBts(v3, 0xD0FF);
        WriteLevelDataBlockTypeAndBts((ushort)(v3 - 2), 0xD0FF);
        return 0;
    }

    public static byte PlmSetup_DraygonCannon(ushort j)  // 0x84DF4C
    {
        int v1 = j >> 1;
        plm_variable[v1] = plm_room_arguments[v1];
        plm_room_arguments[v1] = 3;
        return 0;
    }

    public static void PlmPreInstr_GotoLinkIfTriggered(ushort k)  // 0x84DF89
    {
        int v1 = k >> 1;
        if ((byte)plm_timers[v1] == 255)
        {
            plm_pre_instrs[v1] = Low(Fn.PlmPreInstr_nullsub_301);
            plm_instr_list_ptrs[v1] = plm_instruction_list_link_reg[v1];
            plm_instruction_timer[v1] = 1;
        }
    }

    public static void PlmPreInstr_WakeIfTriggered(ushort k)  // 0x84DFE6
    {
        int v1 = k >> 1;
        ushort v2 = plm_timers[v1];
        if (v2 != 768 && (byte)v2 == 255)
        {
            plm_timers[v1] = 0;
            ++plm_instr_list_ptrs[v1];
            ++plm_instr_list_ptrs[v1];
            plm_instruction_timer[v1] = 1;
        }
    }

    public static byte* PlmInstr_DrawItemFrame_Common(byte* plmp, ushort k)  // 0x84E07F
    {
        int v2 = k >> 1;
        plm_instruction_timer[v2] = 4;
        plm_instr_list_ptrs[v2] = (ushort)(int)(plmp - RomBankBase(0x84));
        ProcessPlmDrawInstruction(k);
        ushort v3 = plm_id;
        CalculatePlmBlockCoords(plm_id);
        DrawPlm(v3);
        return null;
    }

    public static byte* PlmInstr_DrawItemFrame0(byte* plmp, ushort k)  // 0x84E04F
    {
        plm_instruction_draw_ptr[k >> 1] = off_84E05F[plm_variables[k >> 1] >> 1];
        return PlmInstr_DrawItemFrame_Common(plmp, k);
    }

    public static byte* PlmInstr_DrawItemFrame1(byte* plmp, ushort k)  // 0x84E067
    {
        plm_instruction_draw_ptr[k >> 1] = off_84E077[plm_variables[k >> 1] >> 1];
        return PlmInstr_DrawItemFrame_Common(plmp, k);
    }

    public static byte* PlmInstr_ClearChargeBeamCounter(byte* plmp, ushort k)  // 0x84E29D
    {
        flare_counter = 0;
        return plmp;
    }

    public static byte* PlmInstr_E63B(byte* plmp, ushort k)  // 0x84E63B
    {
        fx_y_vel = 0xffe0;
        return plmp;
    }

    public static byte sub_84EE4D(ushort j)  // 0x84EE4D
    {
        return sub_84EE5F(j, 8);
    }

    public static byte sub_84EE52(ushort j)  // 0x84EE52
    {
        return sub_84EE5F(j, 0xA);
    }

    public static byte sub_84EE57(ushort j)  // 0x84EE57
    {
        return sub_84EE5F(j, 0xC);
    }

    public static byte sub_84EE5C(ushort j)  // 0x84EE5C
    {
        return sub_84EE5F(j, 0xE);
    }

    public static byte sub_84EE5F(ushort j, ushort a)  // 0x84EE5F
    {
        plm_variables[j >> 1] = a;
        return sub_84EE64(j);
    }

    public static byte sub_84EE64(ushort j)  // 0x84EE64
    {
        WriteLevelDataBlockTypeAndBts(plm_block_indices[j >> 1], 0x45);
        ++global_number_of_items_loaded_ctr;
        return 0;
    }

    public static byte sub_84EE77(ushort j)  // 0x84EE77
    {
        return sub_84EE89(j, 8);
    }

    public static byte sub_84EE7C(ushort j)  // 0x84EE7C
    {
        return sub_84EE89(j, 0xA);
    }

    public static byte sub_84EE81(ushort j)  // 0x84EE81
    {
        return sub_84EE89(j, 0xC);
    }

    public static byte sub_84EE86(ushort j)  // 0x84EE86
    {
        return sub_84EE89(j, 0xE);
    }

    public static byte sub_84EE89(ushort j, ushort a)  // 0x84EE89
    {
        plm_variables[j >> 1] = a;
        return sub_84EE8E(j);
    }

    public static byte sub_84EE8E(ushort j)  // 0x84EE8E
    {
        int v1 = j >> 1;
        WriteLevelDataBlockTypeAndBts(plm_block_indices[v1], 0xC045);
        plm_variable[v1] = level_data[plm_block_indices[v1] >> 1];
        ++global_number_of_items_loaded_ctr;
        return 0;
    }

    public static byte sub_84EEAB(ushort v0)  // 0x84EEAB
    {
        int i;
        if (time_is_frozen_flag != 0)
            plm_header_ptr[v0 >> 1] = 0;
        else
        {
            int v1 = v0 >> 1;
            ushort v2 = plm_block_indices[v1];
            plm_block_indices[v1] = 0;
            for (i = 78; i >= 0; i -= 2)
                if (v2 == plm_block_indices[i >> 1])
                    break;
            plm_timers[i >> 1] = 255;
        }
        return 0;
    }

    public static byte CallPlmHeaderFunc(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.nullsub_67:
            case Fn.nullsub_290:
            case Fn.nullsub_68:
            case Fn.nullsub_84BAFA:
            case Fn.nullsub_71:
            case Fn.nullsub_72:
            case Fn.nullsub_69: return 0;
            case Fn.PlmSetup_CrumbleBotwoonWall: return PlmSetup_CrumbleBotwoonWall(j);
            case Fn.PlmSetup_SetrupWreckedShipEntrance: return PlmSetup_SetrupWreckedShipEntrance(j);
            case Fn.PlmSetup_BTS_Brinstar_0x80_Floorplant: return PlmSetup_BTS_Brinstar_0x80_Floorplant(j);
            case Fn.PlmSetup_BTS_Brinstar_0x81_Ceilingplant: return PlmSetup_BTS_Brinstar_0x81_Ceilingplant(j);
            case Fn.PlmSetup_B6D3_MapStation: return PlmSetup_B6D3_MapStation(j);
            case Fn.PlmSetup_Bts47_MapStationRightAccess: return PlmSetup_Bts47_MapStationRightAccess(j);
            case Fn.PlmSetup_Bts4_MapStationLeftAccess: return PlmSetup_Bts4_MapStationLeftAccess(j);
            case Fn.PlmSetup_PlmB6DF_EnergyStation: return PlmSetup_PlmB6DF_EnergyStation(j);
            case Fn.PlmSetup_PlmB6EB_EnergyStation: return PlmSetup_PlmB6EB_EnergyStation(j);
            case Fn.PlmSetup_B6E3_EnergyStationRightAccess: return PlmSetup_B6E3_EnergyStationRightAccess(j);
            case Fn.PlmSetup_B6E7_EnergyStationLeftAccess: return PlmSetup_B6E7_EnergyStationLeftAccess(j);
            case Fn.PlmSetup_B6EF_MissileStationRightAccess: return PlmSetup_B6EF_MissileStationRightAccess(j);
            case Fn.PlmSetup_B6F3_MissileStationLeftAccess: return PlmSetup_B6F3_MissileStationLeftAccess(j);
            case Fn.PlmSetup_B638_Rightwards_Extension: return PlmSetup_B638_Rightwards_Extension(j);
            case Fn.PlmSetup_B63F_Leftwards_Extension: return PlmSetup_B63F_Leftwards_Extension(j);
            case Fn.PlmSetup_B643_Downwards_Extension: return PlmSetup_B643_Downwards_Extension(j);
            case Fn.PlmSetup_B647_Upwards_Extension: return PlmSetup_B647_Upwards_Extension(j);
            case Fn.PlmSetup_B703_ScrollPLM: return PlmSetup_B703_ScrollPLM(j);
            case Fn.PlmSetup_B707_SolidScrollPLM: return PlmSetup_B707_SolidScrollPLM(j);
            case Fn.PlmSetup_B6FF_ScrollBlockTouch: return PlmSetup_B6FF_ScrollBlockTouch(j);
            case Fn.PlmSetup_DeactivatePlm: return PlmSetup_DeactivatePlm(j);
            case Fn.PlmSetup_ReturnCarryClear: return PlmSetup_ReturnCarryClear(j);
            case Fn.PlmSetup_ReturnCarrySet: return PlmSetup_ReturnCarrySet(j);
            case Fn.PlmSetup_D094_EnemyBreakableBlock: return PlmSetup_D094_EnemyBreakableBlock(j);
            case Fn.UNUSED_sub_84B3E3: return UNUSED_sub_84B3E3(j);
            case Fn.PlmSetup_B70F_IcePhysics: return PlmSetup_B70F_IcePhysics(j);
            case Fn.PlmSetup_QuicksandSurface: return PlmSetup_QuicksandSurface(j);
            case Fn.PlmSetup_B71F_SubmergingQuicksand: return PlmSetup_B71F_SubmergingQuicksand(j);
            case Fn.PlmSetup_B723_SandfallsSlow: return PlmSetup_B723_SandfallsSlow(j);
            case Fn.PlmSetup_B727_SandFallsFast: return PlmSetup_B727_SandFallsFast(j);
            case Fn.PlmSetup_QuicksandSurfaceB: return PlmSetup_QuicksandSurfaceB(j);
            case Fn.PlmSetup_B737_SubmergingQuicksand: return PlmSetup_B737_SubmergingQuicksand(j);
            case Fn.PlmSetup_B73B_B73F_SandFalls: return PlmSetup_B73B_B73F_SandFalls(j);
            case Fn.PlmSetup_ClearShitroidInvisibleWall: return PlmSetup_ClearShitroidInvisibleWall(j);
            case Fn.PlmSetup_B767_ClearShitroidInvisibleWall: return PlmSetup_B767_ClearShitroidInvisibleWall(j);
            case Fn.PlmSetup_B76B_SaveStationTrigger: return PlmSetup_B76B_SaveStationTrigger(j);
            case Fn.PlmSetup_B76F_SaveStation: return PlmSetup_B76F_SaveStation(j);
            case Fn.PlmSetup_MotherBrainRoomEscapeDoor: return PlmSetup_MotherBrainRoomEscapeDoor(j);
            case Fn.PlmSetup_B7EB_EnableSoundsIn32Frames: return PlmSetup_B7EB_EnableSoundsIn32Frames(j);
            case Fn.PlmSetup_SpeedBoosterEscape: return PlmSetup_SpeedBoosterEscape(j);
            case Fn.PlmSetup_ShaktoolsRoom: return PlmSetup_ShaktoolsRoom(j);
            case Fn.PlmSetup_B974: return PlmSetup_B974(j);
            case Fn.PlmSetup_B9C1_CrittersEscapeBlock: return PlmSetup_B9C1_CrittersEscapeBlock(j);
            case Fn.PlmSetup_B9ED_CrittersEscapeBlock: return PlmSetup_B9ED_CrittersEscapeBlock(j);
            case Fn.sub_84B9F1: return sub_84B9F1(j);
            case Fn.PlmSetup_BB30_CrateriaMainstreetEscape: return PlmSetup_BB30_CrateriaMainstreetEscape(j);
            case Fn.PlmSetup_C806_LeftGreenGateTrigger: return PlmSetup_C806_LeftGreenGateTrigger(j);
            case Fn.PlmSetup_C80A_RightGreenGateTrigger: return PlmSetup_C80A_RightGreenGateTrigger(j);
            case Fn.PlmSetup_C80E_LeftRedGateTrigger: return PlmSetup_C80E_LeftRedGateTrigger(j);
            case Fn.PlmSetup_C812_RightRedGateTrigger: return PlmSetup_C812_RightRedGateTrigger(j);
            case Fn.PlmSetup_C81E_LeftYellowGateTrigger: return PlmSetup_C81E_LeftYellowGateTrigger(j);
            case Fn.PlmSetup_C822_RightYellowGateTrigger: return PlmSetup_C822_RightYellowGateTrigger(j);
            case Fn.PlmSetup_C816_LeftBlueGateTrigger: return PlmSetup_C816_LeftBlueGateTrigger(j);
            case Fn.PlmSetup_C81A_RightBlueGateTrigger: return PlmSetup_C81A_RightBlueGateTrigger(j);
            case Fn.PlmSetup_C82A_DownwardsClosedGate: return PlmSetup_C82A_DownwardsClosedGate(j);
            case Fn.PlmSetup_C832_UpwardsClosedGate: return PlmSetup_C832_UpwardsClosedGate(j);
            case Fn.PlmSetup_C826_DownwardsOpenGate: return PlmSetup_C826_DownwardsOpenGate(j);
            case Fn.PlmSetup_C82E_UpwardsOpenGate: return PlmSetup_C82E_UpwardsOpenGate(j);
            case Fn.PlmSetup_C836_DownwardsGateShootblock: return PlmSetup_C836_DownwardsGateShootblock(j);
            case Fn.PlmSetup_C73A_UpwardsGateShootblock: return PlmSetup_C73A_UpwardsGateShootblock(j);
            case Fn.PlmSetup_C794_GreyDoor: return PlmSetup_C794_GreyDoor(j);
            case Fn.PlmSetup_Door_Colored: return PlmSetup_Door_Colored(j);
            case Fn.PlmSetup_Door_Blue: return PlmSetup_Door_Blue(j);
            case Fn.PlmSetup_Door_Strange: return PlmSetup_Door_Strange(j);
            case Fn.PlmSetup_D028_D02C_Unused: return PlmSetup_D028_D02C_Unused(j);
            case Fn.PlmSetup_RespawningSpeedBoostBlock: return PlmSetup_RespawningSpeedBoostBlock(j);
            case Fn.PlmSetup_RespawningCrumbleBlock: return PlmSetup_RespawningCrumbleBlock(j);
            case Fn.PlmSetup_RespawningShotBlock: return PlmSetup_RespawningShotBlock(j);
            case Fn.PlmSetup_RespawningBombBlock: return PlmSetup_RespawningBombBlock(j);
            case Fn.PlmSetup_RespawningBombBlock2: return PlmSetup_RespawningBombBlock2(j);
            case Fn.PlmSetup_RespawningPowerBombBlock: return PlmSetup_RespawningPowerBombBlock(j);
            case Fn.PlmSetup_D08C_SuperMissileBlockRespawning: return PlmSetup_D08C_SuperMissileBlockRespawning(j);
            case Fn.PlmSetup_D08C_CrumbleBlock: return PlmSetup_D08C_CrumbleBlock(j);
            case Fn.PlmSetup_D0DC_BreakableGrappleBlock: return PlmSetup_D0DC_BreakableGrappleBlock(j);
            case Fn.PlmSetup_D0D8_SetVFlag: return PlmSetup_D0D8_SetVFlag(j);
            case Fn.PlmSetup_D0D8_ClearVflag: return PlmSetup_D0D8_ClearVflag(j);
            case Fn.PlmSetup_D0E8_GiveSamusDamage: return PlmSetup_D0E8_GiveSamusDamage(j);
            case Fn.PlmSetup_D113_LowerNorfairChozoRoomPlug: return PlmSetup_D113_LowerNorfairChozoRoomPlug(j);
            case Fn.PlmSetup_D127: return PlmSetup_D127(j);
            case Fn.PlmSetup_D138: return PlmSetup_D138(j);
            case Fn.PlmSetup_D6DA_LowerNorfairChozoHandTrigger: return PlmSetup_D6DA_LowerNorfairChozoHandTrigger(j);
            case Fn.PlmSetup_MotherBrainGlass: return PlmSetup_MotherBrainGlass(j);
            case Fn.PlmSetup_DeletePlmIfAreaTorizoDead: return PlmSetup_DeletePlmIfAreaTorizoDead(j);
            case Fn.PlmSetup_MakeBllockChozoHandTrigger: return PlmSetup_MakeBllockChozoHandTrigger(j);
            case Fn.PlmSetup_D6F2_WreckedShipChozoHandTrigger: return PlmSetup_D6F2_WreckedShipChozoHandTrigger(j);
            case Fn.PlmSetup_D700_MakePlmAirBlock_Unused: return PlmSetup_D700_MakePlmAirBlock_Unused(j);
            case Fn.PlmSetup_D704_AlteranateLowerNorfairChozoHand_Unused: return PlmSetup_D704_AlteranateLowerNorfairChozoHand_Unused(j);
            case Fn.PlmSetup_D708_LowerNorfairChozoBlockUnused: return PlmSetup_D708_LowerNorfairChozoBlockUnused(j);
            case Fn.PlmSetup_D70C_NoobTube: return PlmSetup_D70C_NoobTube(j);
            case Fn.PlmSetup_EyeDoorEye: return PlmSetup_EyeDoorEye(j);
            case Fn.PlmSetup_EyeDoor: return PlmSetup_EyeDoor(j);
            case Fn.PlmSetup_SetMetroidRequiredClearState: return PlmSetup_SetMetroidRequiredClearState(j);
            case Fn.PlmSetup_DraygonCannonFacingRight: return PlmSetup_DraygonCannonFacingRight(j);
            case Fn.PlmSetup_DraygonCannonFacingDiagonalRight: return PlmSetup_DraygonCannonFacingDiagonalRight(j);
            case Fn.PlmSetup_DraygonCannonFacingLeft: return PlmSetup_DraygonCannonFacingLeft(j);
            case Fn.PlmSetup_DraygonCannonFacingDiagonalLeft: return PlmSetup_DraygonCannonFacingDiagonalLeft(j);
            case Fn.PlmSetup_DraygonCannon: return PlmSetup_DraygonCannon(j);
            case Fn.sub_84EE4D: return sub_84EE4D(j);
            case Fn.sub_84EE52: return sub_84EE52(j);
            case Fn.sub_84EE57: return sub_84EE57(j);
            case Fn.sub_84EE5C: return sub_84EE5C(j);
            case Fn.sub_84EE64: return sub_84EE64(j);
            case Fn.sub_84EE77: return sub_84EE77(j);
            case Fn.sub_84EE7C: return sub_84EE7C(j);
            case Fn.sub_84EE81: return sub_84EE81(j);
            case Fn.sub_84EE86: return sub_84EE86(j);
            case Fn.sub_84EE8E: return sub_84EE8E(j);
            case Fn.sub_84EEAB: return sub_84EEAB(j);
            default: return (byte)(Unreachable() ? 1 : 0);
        }
    }

    public static void CallPlmPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.PlmPreInstr_nullsub_60: return;
            case Fn.PlmPreInstr_nullsub_301: return;
            case Fn.PlmPreInstr_Empty: return;
            case Fn.PlmPreInstr_Empty2: return;
            case Fn.PlmPreInstr_Empty3: return;
            case Fn.PlmPreInstr_Empty4: return;
            case Fn.PlmPreInstr_Empty5: return;
            case Fn.nullsub_351: return;
            case Fn.nullsub_84BAFA: return;
            case Fn.PlmSetup_BTS_Brinstar_0x80_Floorplant: PlmSetup_BTS_Brinstar_0x80_Floorplant(k); return;
            case Fn.PlmSetup_BTS_Brinstar_0x81_Ceilingplant: PlmSetup_BTS_Brinstar_0x81_Ceilingplant(k); return;
            case Fn.PlmPreInstr_B7EB_DecTimerEnableSoundsDeletePlm: PlmPreInstr_B7EB_DecTimerEnableSoundsDeletePlm(k); return;
            case Fn.PlmPreInstr_WakeAndLavaIfBoosterCollected: PlmPreInstr_WakeAndLavaIfBoosterCollected(k); return;
            case Fn.PlmPreInstr_WakePLMAndStartFxMotionSamusFarLeft: PlmPreInstr_WakePLMAndStartFxMotionSamusFarLeft(k); return;
            case Fn.PlmPreInstr_AdvanceLavaSamusMovesLeft: PlmPreInstr_AdvanceLavaSamusMovesLeft(k); return;
            case Fn.PlmPreInstr_ShaktoolsRoom: PlmPreInstr_ShaktoolsRoom(k); return;
            case Fn.PlmPreInstr_OldTourianEscapeShaftEscape: PlmPreInstr_OldTourianEscapeShaftEscape(k); return;
            case Fn.PlmPreInstr_EscapeRoomBeforeOldTourianEscapeShaft: PlmPreInstr_EscapeRoomBeforeOldTourianEscapeShaft(k); return;
            case Fn.PlmPreInstr_WakePlmIfTriggered: PlmPreInstr_WakePlmIfTriggered(k); return;
            case Fn.PlmPreInstr_WakePlmIfTriggeredOrSamusBelowPlm: PlmPreInstr_WakePlmIfTriggeredOrSamusBelowPlm(k); return;
            case Fn.PlmPreInstr_WakePlmIfTriggeredOrSamusAbovePlm: PlmPreInstr_WakePlmIfTriggeredOrSamusAbovePlm(k); return;
            case Fn.PlmPreInstr_DeletePlmAndSpawnTriggerIfBlockDestroyed: PlmPreInstr_DeletePlmAndSpawnTriggerIfBlockDestroyed(k); return;
            case Fn.PlmPreInstr_IncrementRoomArgIfShotBySuperMissile: PlmPreInstr_IncrementRoomArgIfShotBySuperMissile(k); return;
            case Fn.PlmPreInstr_WakePlmIfSamusHasBombs: PlmPreInstr_WakePlmIfSamusHasBombs(k); return;
            case Fn.PlmPreInstr_WakePlmIfRoomArgumentDoorIsSet: PlmPreInstr_WakePlmIfRoomArgumentDoorIsSet(k); return;
            case Fn.PlmPreInstr_GotoLinkIfShotWithSuperMissile: PlmPreInstr_GotoLinkIfShotWithSuperMissile(k); return;
            case Fn.PlmPreInstr_GotoLinkIfTriggered: PlmPreInstr_GotoLinkIfTriggered(k); return;
            case Fn.PlmPreInstr_WakeIfTriggered: PlmPreInstr_WakeIfTriggered(k); return;
            case Fn.PlmPreInstr_GoToLinkInstrIfShot: PlmPreInstr_GoToLinkInstrIfShot(k); return;
            case Fn.PlmPreInstr_GoToLinkInstrIfShotWithPowerBomb: PlmPreInstr_GoToLinkInstrIfShotWithPowerBomb(k); return;
            case Fn.PlmPreInstr_GoToLinkInstrIfShotWithAnyMissile: PlmPreInstr_GoToLinkInstrIfShotWithAnyMissile(k); return;
            case Fn.PlmPreInstr_GoToLinkInstrIfShotWithSuperMissile: PlmPreInstr_GoToLinkInstrIfShotWithSuperMissile(k); return;
            case Fn.PlmPreInstr_GoToLinkInstruction: PlmPreInstr_GoToLinkInstruction(k); return;
            case Fn.PlmPreInstr_PlayDudSound: PlmPreInstr_PlayDudSound(k); return;
            case Fn.PlmPreInstr_GotoLinkIfBoss1Dead: PlmPreInstr_GotoLinkIfBoss1Dead(k); return;
            case Fn.PlmPreInstr_GotoLinkIfMiniBossDead: PlmPreInstr_GotoLinkIfMiniBossDead(k); return;
            case Fn.PlmPreInstr_GotoLinkIfTorizoDead: PlmPreInstr_GotoLinkIfTorizoDead(k); return;
            case Fn.PlmPreInstr_GotoLinkIfEnemyDeathQuotaOk: PlmPreInstr_GotoLinkIfEnemyDeathQuotaOk(k); return;
            case Fn.PlmPreInstr_GotoLinkIfTourianStatueFinishedProcessing: PlmPreInstr_GotoLinkIfTourianStatueFinishedProcessing(k); return;
            case Fn.PlmPreInstr_GotoLinkIfCrittersEscaped: PlmPreInstr_GotoLinkIfCrittersEscaped(k); return;
            case Fn.PlmPreInstr_PositionSamusAndInvincible: PlmPreInstr_PositionSamusAndInvincible(k); return;
            case Fn.PlmPreInstr_WakeOnKeyPress: PlmPreInstr_WakeOnKeyPress(k); return;
            case Fn.nullsub_359: return;
            case Fn.nullsub_73:
            case Fn.nullsub_74:
            case Fn.nullsub_75:
            case Fn.nullsub_76:
            case Fn.nullsub_77:
            case Fn.nullsub_78:
            case Fn.nullsub_79:
            case Fn.nullsub_80:
            case Fn.nullsub_81:
            case Fn.locret_848AE0: return;
            case Fn.PlmPreInstr_SetMetroidsClearState_Ev0x10: PlmPreInstr_SetMetroidsClearState_Ev0x10(k); return;
            case Fn.PlmPreInstr_SetMetroidsClearState_Ev0x11: PlmPreInstr_SetMetroidsClearState_Ev0x11(k); return;
            case Fn.PlmPreInstr_SetMetroidsClearState_Ev0x12: PlmPreInstr_SetMetroidsClearState_Ev0x12(k); return;
            case Fn.PlmPreInstr_SetMetroidsClearState_Ev0x13: PlmPreInstr_SetMetroidsClearState_Ev0x13(k); return;
            default: Unreachable(); break;
        }
    }

    public static byte* CallPlmInstr(uint ea, byte* j, ushort k)
    {
        switch (ea)
        {
            case Fn.PlmInstr_Sleep: return PlmInstr_Sleep(j, k);
            case Fn.PlmInstr_Delete: return PlmInstr_Delete(j, k);
            case Fn.PlmInstr_PreInstr: return PlmInstr_PreInstr(j, k);
            case Fn.PlmInstr_ClearPreInstr: return PlmInstr_ClearPreInstr(j, k);
            case Fn.PlmInstr_CallFunction: return PlmInstr_CallFunction(j, k);
            case Fn.PlmInstr_Goto: return PlmInstr_Goto(j, k);
            case Fn.PlmInstr_DecrementAndBranchNonzero: return PlmInstr_DecrementAndBranchNonzero(j, k);
            case Fn.PlmInstr_SetTimer: return PlmInstr_SetTimer(j, k);
            case Fn.PlmInstr_LoadItemPlmGfx: return PlmInstr_LoadItemPlmGfx(j, k);
            case Fn.PlmInstr_CopyFromRamToVram: return PlmInstr_CopyFromRamToVram(j, k);
            case Fn.PlmInstr_GotoIfBossBitSet: return PlmInstr_GotoIfBossBitSet(j, k);
            case Fn.PlmInstr_GotoIfEventSet: return PlmInstr_GotoIfEventSet(j, k);
            case Fn.PlmInstr_SetEvent: return PlmInstr_SetEvent(j, k);
            case Fn.PlmInstr_GotoIfChozoSet: return PlmInstr_GotoIfChozoSet(j, k);
            case Fn.PlmInstr_SetRoomChozoBit: return PlmInstr_SetRoomChozoBit(j, k);
            case Fn.PlmInstr_GotoIfItemBitSet: return PlmInstr_GotoIfItemBitSet(j, k);
            case Fn.PlmInstr_SetItemBit: return PlmInstr_SetItemBit(j, k);
            case Fn.PlmInstr_PickupBeamAndShowMessage: return PlmInstr_PickupBeamAndShowMessage(j, k);
            case Fn.PlmInstr_PickupEquipmentAndShowMessage: return PlmInstr_PickupEquipmentAndShowMessage(j, k);
            case Fn.PlmInstr_PickupEquipmentAddGrappleShowMessage: return PlmInstr_PickupEquipmentAddGrappleShowMessage(j, k);
            case Fn.PlmInstr_PickupEquipmentAddXrayShowMessage: return PlmInstr_PickupEquipmentAddXrayShowMessage(j, k);
            case Fn.PlmInstr_CollectHealthEnergyTank: return PlmInstr_CollectHealthEnergyTank(j, k);
            case Fn.PlmInstr_CollectHealthReserveTank: return PlmInstr_CollectHealthReserveTank(j, k);
            case Fn.PlmInstr_CollectAmmoMissileTank: return PlmInstr_CollectAmmoMissileTank(j, k);
            case Fn.PlmInstr_CollectAmmoSuperMissileTank: return PlmInstr_CollectAmmoSuperMissileTank(j, k);
            case Fn.PlmInstr_CollectAmmoPowerBombTank: return PlmInstr_CollectAmmoPowerBombTank(j, k);
            case Fn.PlmInstr_SetLinkReg: return PlmInstr_SetLinkReg(j, k);
            case Fn.PlmInstr_Call: return PlmInstr_Call(j, k);
            case Fn.PlmInstr_Return: return PlmInstr_Return(j, k);
            case Fn.PlmInstr_GotoIfDoorBitSet: return PlmInstr_GotoIfDoorBitSet(j, k);
            case Fn.PlmInstr_IncrementDoorHitCounterAndJGE: return PlmInstr_IncrementDoorHitCounterAndJGE(j, k);
            case Fn.PlmInstr_IncrementArgumentAndJGE: return PlmInstr_IncrementArgumentAndJGE(j, k);
            case Fn.PlmInstr_SetBTS: return PlmInstr_SetBTS(j, k);
            case Fn.PlmInstr_DrawPlmBlock: return PlmInstr_DrawPlmBlock(j, k);
            case Fn.PlmInstr_DrawPlmBlock_: return PlmInstr_DrawPlmBlock(j, k);
            case Fn.PlmInstr_ProcessAirScrollUpdate: return PlmInstr_ProcessAirScrollUpdate(j, k);
            case Fn.PlmInstr_ProcessSolidScrollUpdate: return PlmInstr_ProcessSolidScrollUpdate(j, k);
            case Fn.PlmInstr_QueueMusic: return PlmInstr_QueueMusic(j, k);
            case Fn.PlmInstr_ClearMusicQueueAndQueueTrack: return PlmInstr_ClearMusicQueueAndQueueTrack(j, k);
            case Fn.PlmInstr_QueueSfx1_Max6: return PlmInstr_QueueSfx1_Max6(j, k);
            case Fn.PlmInstr_QueueSfx2_Max6: return PlmInstr_QueueSfx2_Max6(j, k);
            case Fn.PlmInstr_QueueSfx3_Max6: return PlmInstr_QueueSfx3_Max6(j, k);
            case Fn.PlmInstr_QueueSfx1_Max15: return PlmInstr_QueueSfx1_Max15(j, k);
            case Fn.PlmInstr_QueueSfx2_Max15: return PlmInstr_QueueSfx2_Max15(j, k);
            case Fn.PlmInstr_QueueSfx3_Max15: return PlmInstr_QueueSfx3_Max15(j, k);
            case Fn.PlmInstr_QueueSfx1_Max3: return PlmInstr_QueueSfx1_Max3(j, k);
            case Fn.PlmInstr_QueueSfx2_Max3: return PlmInstr_QueueSfx2_Max3(j, k);
            case Fn.PlmInstr_QueueSfx_Max3: return PlmInstr_QueueSfx_Max3(j, k);
            case Fn.PlmInstr_QueueSfx1_Max9: return PlmInstr_QueueSfx1_Max9(j, k);
            case Fn.PlmInstr_QueueSfx2_Max9: return PlmInstr_QueueSfx2_Max9(j, k);
            case Fn.PlmInstr_QueueSfx3_Max9: return PlmInstr_QueueSfx3_Max9(j, k);
            case Fn.PlmInstr_QueueSfx1_Max1: return PlmInstr_QueueSfx1_Max1(j, k);
            case Fn.PlmInstr_QueueSfx2_Max1: return PlmInstr_QueueSfx2_Max1(j, k);
            case Fn.PlmInstr_QueueSfx3_Max1: return PlmInstr_QueueSfx3_Max1(j, k);
            case Fn.PlmInstr_ActivateMapStation: return PlmInstr_ActivateMapStation(j, k);
            case Fn.PlmInstr_ActivateEnergyStation: return PlmInstr_ActivateEnergyStation(j, k);
            case Fn.PlmInstr_ActivateMissileStation: return PlmInstr_ActivateMissileStation(j, k);
            case Fn.PlmInstr_ActivateSaveStationAndGotoIfNo: return PlmInstr_ActivateSaveStationAndGotoIfNo(j, k);
            case Fn.PlmInstr_GotoIfSamusNear: return PlmInstr_GotoIfSamusNear(j, k);
            case Fn.PlmInstr_MovePlmDownOneBlock: return PlmInstr_MovePlmDownOneBlock(j, k);
            case Fn.PlmInstr_Scroll_0_1_Blue: return PlmInstr_Scroll_0_1_Blue(j, k);
            case Fn.PlmInstr_MovePlmDownOneBlock_0: return PlmInstr_MovePlmDownOneBlock_0(j, k);
            case Fn.PlmInstr_DealDamage_2: return PlmInstr_DealDamage_2(j, k);
            case Fn.PlmInstr_GiveInvincibility: return PlmInstr_GiveInvincibility(j, k);
            case Fn.PlmInstr_Draw0x38FramesOfRightTreadmill: return PlmInstr_Draw0x38FramesOfRightTreadmill(j, k);
            case Fn.PlmInstr_Draw0x38FramesOfLeftTreadmill: return PlmInstr_Draw0x38FramesOfLeftTreadmill(j, k);
            case Fn.PlmInstr_GotoIfSamusHealthFull: return PlmInstr_GotoIfSamusHealthFull(j, k);
            case Fn.PlmInstr_GotoIfMissilesFull: return PlmInstr_GotoIfMissilesFull(j, k);
            case Fn.PlmInstr_PlaceSamusOnSaveStation: return PlmInstr_PlaceSamusOnSaveStation(j, k);
            case Fn.PlmInstr_DisplayGameSavedMessageBox: return PlmInstr_DisplayGameSavedMessageBox(j, k);
            case Fn.PlmInstr_EnableMovementAndSetSaveStationUsed: return PlmInstr_EnableMovementAndSetSaveStationUsed(j, k);
            case Fn.PlmInstr_SetCrittersEscapedEvent: return PlmInstr_SetCrittersEscapedEvent(j, k);
            case Fn.PlmInstr_JumpIfSamusHasNoBombs: return PlmInstr_JumpIfSamusHasNoBombs(j, k);
            case Fn.PlmInstr_MovePlmRight4Blocks: return PlmInstr_MovePlmRight4Blocks(j, k);
            case Fn.PlmInstr_ClearTrigger: return PlmInstr_ClearTrigger(j, k);
            case Fn.PlmInstr_SpawnEproj: return PlmInstr_SpawnEproj(j, k);
            case Fn.PlmInstr_WakeEprojAtPlmPos: return PlmInstr_WakeEprojAtPlmPos(j, k);
            case Fn.PlmInstr_SetGreyDoorPreInstr: return PlmInstr_SetGreyDoorPreInstr(j, k);
            case Fn.PlmInstr_FxBaseYPos_0x2D2: return PlmInstr_FxBaseYPos_0x2D2(j, k);
            case Fn.PlmInstr_GotoIfRoomArgLess: return PlmInstr_GotoIfRoomArgLess(j, k);
            case Fn.PlmInstr_SpawnFourMotherBrainGlass: return PlmInstr_SpawnFourMotherBrainGlass(j, k);
            case Fn.PlmInstr_SpawnTorizoStatueBreaking: return PlmInstr_SpawnTorizoStatueBreaking(j, k);
            case Fn.PlmInstr_QueueSong1MusicTrack: return PlmInstr_QueueSong1MusicTrack(j, k);
            case Fn.PlmInstr_TransferWreckedShipChozoSpikesToSlopes: return PlmInstr_TransferWreckedShipChozoSpikesToSlopes(j, k);
            case Fn.PlmInstr_TransferWreckedShipSlopesToChozoSpikes: return PlmInstr_TransferWreckedShipSlopesToChozoSpikes(j, k);
            case Fn.PlmInstr_EnableWaterPhysics: return PlmInstr_EnableWaterPhysics(j, k);
            case Fn.PlmInstr_SpawnN00bTubeCrackEproj: return PlmInstr_SpawnN00bTubeCrackEproj(j, k);
            case Fn.PlmInstr_DiagonalEarthquake: return PlmInstr_DiagonalEarthquake(j, k);
            case Fn.PlmInstr_Spawn10shardsAnd6n00bs: return PlmInstr_Spawn10shardsAnd6n00bs(j, k);
            case Fn.PlmInstr_ShootEyeDoorProjectileWithProjectileArg: return PlmInstr_ShootEyeDoorProjectileWithProjectileArg(j, k);
            case Fn.PlmInstr_SpawnEyeDoorSweatEproj: return PlmInstr_SpawnEyeDoorSweatEproj(j, k);
            case Fn.PlmInstr_SpawnTwoEyeDoorSmoke: return PlmInstr_SpawnTwoEyeDoorSmoke(j, k);
            case Fn.PlmInstr_SpawnEyeDoorSmokeProjectile: return PlmInstr_SpawnEyeDoorSmokeProjectile(j, k);
            case Fn.PlmInstr_MoveUpAndMakeBlueDoorFacingRight: return PlmInstr_MoveUpAndMakeBlueDoorFacingRight(j, k);
            case Fn.PlmInstr_MoveUpAndMakeBlueDoorFacingLeft: return PlmInstr_MoveUpAndMakeBlueDoorFacingLeft(j, k);
            case Fn.PlmInstr_DamageDraygonTurret: return PlmInstr_DamageDraygonTurret(j, k);
            case Fn.PlmInstr_DamageDraygonTurretFacingDownRight: return PlmInstr_DamageDraygonTurretFacingDownRight(j, k);
            case Fn.PlmInstr_DamageDraygonTurretFacingUpRight: return PlmInstr_DamageDraygonTurretFacingUpRight(j, k);
            case Fn.PlmInstr_DamageDraygonTurret2: return PlmInstr_DamageDraygonTurret2(j, k);
            case Fn.PlmInstr_DamageDraygonTurretFacingDownLeft: return PlmInstr_DamageDraygonTurretFacingDownLeft(j, k);
            case Fn.PlmInstr_DamageDraygonTurretFacingUpLeft: return PlmInstr_DamageDraygonTurretFacingUpLeft(j, k);
            case Fn.PlmInstr_DrawItemFrame0: return PlmInstr_DrawItemFrame0(j, k);
            case Fn.PlmInstr_DrawItemFrame1: return PlmInstr_DrawItemFrame1(j, k);
            case Fn.PlmInstr_DrawItemFrame_Common: return PlmInstr_DrawItemFrame_Common(j, k);
            case Fn.PlmInstr_ClearChargeBeamCounter: return PlmInstr_ClearChargeBeamCounter(j, k);
            case Fn.PlmInstr_ABD6: return PlmInstr_ABD6(j, k);
            case Fn.PlmInstr_E63B: return PlmInstr_E63B(j, k);
            case Fn.PlmInstr_SetBtsTo1: return PlmInstr_SetBtsTo1(j, k);
            case Fn.PlmInstr_DisableSamusControls: return PlmInstr_DisableSamusControls(j, k);
            case Fn.PlmInstr_EnableSamusControls: return PlmInstr_EnableSamusControls(j, k);
            default:
                Unreachable();
                return null;
        }
    }
}
