// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<ushort, ushort>[] kLayerBlendFuncTable =
    [
        &nullsub_9, &nullsub_9, &LayerBlendFunc_4_PhantoonIntro, &LayerBlendFunc_6, &LayerBlendFunc_8,
        &LayerBlendFunc_A, &LayerBlendFunc_C, &nullsub_10, &LayerBlendFunc_10, &LayerBlendFunc_10, &LayerBlendFunc_14,
        &LayerBlendFunc_16, &LayerBlendFunc_18, &LayerBlendFunc_1A, &LayerBlendFunc_1C, &LayerBlendFunc_18,
        &nullsub_11, &LayerBlendFunc_14, &LayerBlendFunc_24, &LayerBlendFunc_26, &LayerBlendFunc_28,
        &LayerBlendFunc_2A, &LayerBlendFunc_2C, &LayerBlendFunc_2E, &LayerBlendFunc_18, &LayerBlendFunc_32,
        &LayerBlendFunc_34,
    ];
    private static readonly delegate*<void>[] kLayerBlendPowerBombFuncs =
    [
        &LayerBlendPowerBombFunc_0, &LayerBlendPowerBombFunc_0, &LayerBlendPowerBombFunc_4,
        &LayerBlendPowerBombFunc_6,
    ];
    private static readonly delegate*<ushort, void>[] kHdmaobjPreInstr_XrayFuncs =
    [
        &HdmaobjPreInstr_XrayFunc0_NoBeam, &HdmaobjPreInstr_XrayFunc1_BeamWidening,
        &HdmaobjPreInstr_XrayFunc2_FullBeam, &HdmaobjPreInstr_XrayFunc3_DeactivateBeam,
        &HdmaobjPreInstr_XrayFunc4_DeactivateBeam, &HdmaobjPreInstr_XrayFunc5_DeactivateBeam,
    ];
    private static readonly ushort kPowerBombPreExplosionRadiusSpeed = 0x3000;
    private static readonly ushort kPowerBombPreExplosionRadiusAccel = 0x80;
    private static readonly ushort g_word_888B96 = 3;
    private static readonly ushort kPowerBombExplosionRadiusSpeed = 0;
    private static readonly ushort kPowerBombExplosionRadiusAccel = 0x30;
    public static ushort k_out;
    private static readonly ConstTable<short> g_word_88C46E = Table<short>([
        0, 1, 1, 0, 0, -1, -1, 0, 0, 1, 1, 0, 0, -1, -1, 0,
    ], at: 0x88C46E);
    private static readonly SpawnHdmaObject_Args* unk_88A7EF = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x0f, addr = 0xad76 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88A80B = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x0f, addr = 0xad89 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88B08C = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xb0ac }], 1);
    private static readonly ConstTable<ushort> kFirefleaFlashingShades = Table<ushort>([
        0, 0x100, 0x200, 0x300, 0x400, 0x500, 0x600, 0x500, 0x400, 0x300, 0x200, 0x100,
    ], at: 0x88B058);
    private static readonly ConstTable<ushort> kFirefleaDarknessShades = Table<ushort>([
        0, 0x600, 0xc00, 0x1200, 0x1800, 0x1900,
    ], at: 0x88B070);
    private static readonly ConstTable<ushort> g_word_88B256 = Table<ushort>([
        0x46, 1, 0x46, 3, 0x46, 2, 0x46, 1, 0x46, 1, 0x46, 2, 0x46, 2, 0x46, 1, 0x8000,
    ], at: 0x88B256);
    private static readonly SpawnHdmaObject_Args* unk_88B289 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x12, addr = 0xc3e1 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88B291 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x10, addr = 0xc3f0 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88B2B1 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x12, addr = 0xc3e1 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88B2B9 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x10, addr = 0xc3f0 }], 1);
    private static readonly ConstTable<byte> kLavaSoundEffects = Table<byte>([
        0x12, 0x13, 0x14, 0x12, 0x13, 0x14, 0x12, 0x13,
    ], at: 0x88B3A1);
    private static readonly SpawnHdmaObject_Args* unk_88C40F = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xd856 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88C41F = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x0f, addr = 0xd847 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88DF38 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x2c, addr = 0xdf4f }], 1);
    private static readonly delegate*<byte>[] off_88E04E =
    [
        &VariaSuitPickup_0_LightBeamAppears, &VariaSuitPickup_1, &VariaSuitPickup_2_LightBeamWidens,
        &VariaSuitPickup_3, &VariaSuitPickup_4_LightBeamShrinks, &VariaSuitPickup_5_LightBeamDissipates,
        &VariaSuitPickup_6,
    ];
    private static readonly delegate*<byte>[] off_88E084 =
    [
        &VariaSuitPickup_0_LightBeamAppears, &VariaSuitPickup_1, &VariaSuitPickup_2_LightBeamWidens,
        &GravitySuitPickup_3, &VariaSuitPickup_4_LightBeamShrinks, &VariaSuitPickup_5_LightBeamDissipates,
        &GravitySuitPickup_6,
    ];
    private static readonly ushort g_word_88E0D5 = 0x7878;
    private static readonly SpawnHdmaObject_Args* unk_88E4A0 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x0f, addr = 0xe4a8 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88E722 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x2c, addr = 0xe727 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88E74C = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x41, field_1 = 0x26, addr = 0xe751 }], 1);
    private static byte* g_byte_889079 => RomPtr(0x889079);
    private static byte* g_byte_88A206 => RomPtr(0x88A206);
    private static byte* g_byte_88A286 => RomPtr(0x88A286);
    private static byte* g_byte_88E3C9 => RomPtr(0x88E3C9);
    private static byte* g_byte_88EA8B => RomPtr(0x88EA8B);
    private static ushort* g_word_88A938 => (ushort*)RomPtr(0x88A938);
    private static ushort* g_word_88B589 => (ushort*)RomPtr(0x88B589);
    private static ushort* g_word_88B60A => (ushort*)RomPtr(0x88B60A);
    private static ushort* g_word_88D992 => (ushort*)RomPtr(0x88D992);
    private static ushort* g_word_88E833 => (ushort*)RomPtr(0x88E833);
    private static HdmaScrollEntry* kHdmaScrollEntrys => (HdmaScrollEntry*)RomPtr(0x88AEC1);
    private static byte* kPowerBombExplosionColors => RomPtr(0x888D85);

    public static ushort nullsub_9(ushort j)  // 0x888074
    {
        return j;
    }

    public static void InitializeLayerBlending()  // 0x888075
    {
        reg_W12SEL = 0;
        reg_W34SEL = 0;
        reg_WOBJSEL = 0;
        reg_TM = 19;
        reg_TS = 4;
        reg_TMW = 0;
        reg_TSW = 0;
        next_gameplay_CGWSEL = 2;
        next_gameplay_CGADSUB = 51;
    }

    public static ushort LayerBlendFunc_4_PhantoonIntro(ushort j)  // 0x888090
    {
        reg_TM = 17;
        reg_TS = 4;
        return j;
    }

    public static ushort LayerBlendFunc_6(ushort j)  // 0x888099
    {
        reg_TS = 20;
        next_gameplay_CGADSUB = 39;
        return j;
    }

    public static ushort LayerBlendFunc_8(ushort j)  // 0x8880A2
    {
        reg_TS = 20;
        next_gameplay_CGADSUB = 34;
        return j;
    }

    public static ushort LayerBlendFunc_A(ushort j)  // 0x8880AB
    {
        next_gameplay_CGADSUB = 50;
        return j;
    }

    public static ushort LayerBlendFunc_C(ushort j)  // 0x8880B0
    {
        next_gameplay_CGWSEL = 0;
        next_gameplay_CGADSUB = 162;
        return j;
    }

    public static ushort nullsub_10(ushort j)  // 0x8880B7
    {
        return j;
    }

    public static ushort LayerBlendFunc_10(ushort j)  // 0x8880B8
    {
        reg_W34SEL = 2;
        reg_WOBJSEL = 32;
        reg_TSW = 4;
        return j;
    }

    public static ushort LayerBlendFunc_14(ushort j)  // 0x8880C5
    {
        next_gameplay_CGADSUB = 179;
        return j;
    }

    public static ushort LayerBlendFunc_16(ushort j)  // 0x8880CA
    {
        Lo(ref j) = 4;
        reg_TM = 17;
        reg_TS = 6;
        next_gameplay_CGADSUB = 177;
        return j;
    }

    public static ushort LayerBlendFunc_1A(ushort j)  // 0x8880D9
    {
        Lo(ref j) = 4;
        reg_TM = 21;
        reg_TS = 2;
        next_gameplay_CGADSUB = 53;
        return j;
    }

    public static ushort LayerBlendFunc_1C(ushort j)  // 0x8880E8
    {
        reg_TM = 21;
        reg_TS = 2;
        next_gameplay_CGADSUB = 85;
        return j;
    }

    public static ushort LayerBlendFunc_18(ushort j)  // 0x8880F5
    {
        j = 2;
        if ((reg_NMITIMEN & 0x30) == 0x30)
        {
            next_gameplay_CGADSUB = 36;
            reg_TS = 19;
            reg_TM = 4;
        }
        return j;
    }

    public static ushort nullsub_11(ushort j)  // 0x88810C
    {
        return j;
    }

    public static ushort LayerBlendFunc_26(ushort j)  // 0x88810D
    {
        next_gameplay_CGADSUB = 119;
        return j;
    }

    public static ushort LayerBlendFunc_28(ushort j)  // 0x888112
    {
        next_gameplay_CGWSEL = 0;
        next_gameplay_CGADSUB = 179;
        if ((fx_layer_blending_config_c & 0x8000) == 0)
        {
            reg_COLDATA[0] = 37;
            reg_COLDATA[1] = 64;
            reg_COLDATA[2] = 0x80;
        }
        return j;
    }

    public static ushort LayerBlendFunc_2A(ushort j)  // 0x88812A
    {
        next_gameplay_CGWSEL = 0;
        next_gameplay_CGADSUB = 179;
        if ((fx_layer_blending_config_c & 0x8000) == 0)
        {
            reg_COLDATA[0] = 38;
            reg_COLDATA[1] = 66;
            reg_COLDATA[2] = 0x80;
        }
        return j;
    }

    public static ushort LayerBlendFunc_2C(ushort j)  // 0x888142
    {
        next_gameplay_CGWSEL = 0;
        return j;
    }

    public static ushort LayerBlendFunc_2E(ushort j)  // 0x888145
    {
        next_gameplay_CGADSUB = 179;
        return j;
    }

    public static ushort LayerBlendFunc_32(ushort j)  // 0x88814A
    {
        reg_TS = 68;
        next_gameplay_CGADSUB = 178;
        return j;
    }

    public static ushort LayerBlendFunc_34(ushort j)  // 0x888153
    {
        j = 6;
        return j;
    }

    public static ushort LayerBlendFunc_24(ushort j)  // 0x888156
    {
        reg_W12SEL = 0;
        reg_W34SEL = 2;
        reg_WOBJSEL = 32;
        reg_TM = 19;
        reg_TS = 4;
        reg_TMW = 19;
        reg_TSW = 4;
        next_gameplay_CGWSEL = 16;
        next_gameplay_CGADSUB = 51;
        return j;
    }

    public static void HandleLayerBlendingXrayCanShowBlocks()  // 0x88817B
    {
        reg_W12SEL = 200;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        reg_TM = 19;
        reg_TS = 4;
        reg_TMW = 3;
        reg_TSW = 4;
        next_gameplay_CGWSEL = 34;
        next_gameplay_CGADSUB = (byte)(next_gameplay_CGADSUB & 0x80 | 0x73);
    }

    public static void HandleLayerBlendingXrayCantShowBlocks()  // 0x8881A4
    {
        reg_W12SEL = 0;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        reg_TM = 19;
        reg_TS = 4;
        reg_TMW = 3;
        reg_TSW = 4;
        next_gameplay_CGWSEL = 34;
        next_gameplay_CGADSUB = (byte)(next_gameplay_CGADSUB & 0x80 | 0x61);
        if (room_ptr == addr_kRoom_cefb)
            reg_TM = 17;
    }

    public static void HandleLayerBlendingXrayFirefleaRoom()  // 0x8881DB
    {
        reg_W12SEL = 0;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        reg_TM = 19;
        reg_TS = 0;
        reg_TMW = 3;
        reg_TSW = 4;
        next_gameplay_CGWSEL = 32;
        next_gameplay_CGADSUB = 179;
    }

    public static void LayerBlendPowerBombFunc_0()  // 0x888219
    {
        reg_W12SEL = 0;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        next_gameplay_CGWSEL = 2;
        next_gameplay_CGADSUB = 55;
        reg_TMW = 0;
        reg_TSW = 4;
        reg_TM = 19;
        reg_TS = 4;
    }

    public static void LayerBlendPowerBombFunc_4()  // 0x88823E
    {
        reg_W12SEL = 0x80;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        next_gameplay_CGWSEL = 2;
        next_gameplay_CGADSUB = 55;
        reg_TMW = 0;
        reg_TSW = 6;
        reg_TM = 17;
        reg_TS = 6;
    }

    public static void LayerBlendPowerBombFunc_6()  // 0x888263
    {
        reg_W12SEL = 0;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        next_gameplay_CGWSEL = 2;
        next_gameplay_CGADSUB = 49;
        reg_TMW = 0;
        reg_TSW = 4;
        reg_TM = 19;
        reg_TS = 4;
    }

    public static void LayerBlendingHandler()  // 0x888000
    {
        ushort v0 = 0;
        byte v1 = (byte)fx_layer_blending_config_c;
        if ((byte)fx_layer_blending_config_c != 0)
        {
            InitializeLayerBlending();
            if (v1 >> 1 < kLayerBlendFuncTable.Length)   // a patch's own is not here
                v0 = kLayerBlendFuncTable[v1 >> 1](v0);
        }
        if ((fx_layer_blending_config_c & 0x8000) == 0)
        {
            if ((fx_layer_blending_config_c & 0x4000) != 0)
                HandleLayerBlendingXrayCanShowBlocks();
            else if ((fx_layer_blending_config_c & 0x2000) != 0)
                HandleLayerBlendingXrayCantShowBlocks();
            else if ((fx_layer_blending_config_c & 0x1000) != 0)
                HandleLayerBlendingXrayFirefleaRoom();
        }
        else
            HandleLayerBlendingPowerBomb(v0);
    }

    public static void HandleLayerBlendingPowerBomb(ushort j)
    {
        if (room_ptr == addr_kRoom_a66a)
            j = 6;
        kLayerBlendPowerBombFuncs[Within(j >> 1, kLayerBlendPowerBombFuncs.Length)]();
    }

    public static void sub_8882AC()  // 0x8882AC
    {
        reg_HDMAEN = 0;
        for (int i = 10; i >= 0; i -= 2)
            hdma_object_channels_bitmask[i >> 1] = 0;
    }

    public static void InitializeSpecialEffectsForNewRoom()  // 0x8882C1
    {
        earthquake_sfx_index = 0;
        earthquake_sfx_timer = 0;
        if (room_ptr == addr_kRoom_9804 || room_ptr == addr_kRoom_96ba || room_ptr == addr_kRoom_b32e || room_ptr == addr_kRoom_b457 || room_ptr == addr_kRoom_dd58 || room_ptr == addr_kRoom_dede)
            earthquake_sfx_timer = 0xffff;
        debug_disable_minimap = 0;
        for (int i = 32; i != 0x80; i += 16)
        {
            WriteReg(i + 17152, 0);
            WriteReg(i + 17153, 0x13);
            WriteReg(i + 17154, 0);
            WriteReg(i + 17155, 0);
            WriteReg(i + 17156, 0);
            WriteReg(i + 17157, 0);
            WriteReg(i + 17158, 0);
            WriteReg(i + 17160, 0);
            WriteReg(i + 17161, 0);
        }
        fx_y_subpos = 0;
        fx_y_pos = 0xffff;
        lava_acid_y_subpos = 0;
        lava_acid_y_pos = 0xffff;
        hud_bg3_xpos = 0;
        hud_bg3_ypos = 0;
        bg3_xpos = 0;
        bg3_ypos = 0;
        irq_enable_mode7 = 0;
        camera_distance_index = 0;
        tourian_entrance_statue_animstate = 0;
        tourian_entrance_statue_finished = 0;
        earthquake_timer = 0;
        phantom_related_layer_flag = 0;
        power_bomb_explosion_status = 0;
        power_bomb_flag = 0;
        power_bomb_explosion_radius = 0;
        fx_tilemap_ptr = 0;
        fx_type = 0;
        fx_base_y_subpos = 0x8000;
        fx_base_y_pos = 0;
        fx_target_y_pos = 0;
        fx_y_vel = 0;
        fx_liquid_options = 0;
        fx_timer = 0;
        tide_phase = 0;
        fx_y_suboffset = 0;
        fx_y_offset = 0;
        fx_layer_blending_config_a = 2;
        reg_BG3HOFS = 0;
        reg_BG3VOFS = 0;
        layer2_x_pos = 0;
        layer2_y_pos = 0;
        room_loading_irq_handler = 0;
        *(ushort*)((byte*)Ptr(ref pause_hook.addr) + 1) = 0x8800;
        *(ushort*)((byte*)Ptr(ref unpause_hook.addr) + 1) = 0x8800;
        pause_hook.addr = Low(Fn.PauseHook_Empty);
        unpause_hook.addr = Low(Fn.PauseHook_Empty);
        WriteReg(WMADDL, 0xF0);
        WriteReg(WMADDM, 0xFF);
        WriteReg(WMADDH, 1);
        reg_HDMAEN = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        reg_MOSAIC = 0;
        reg_TM = 19;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_BG12NBA = 0;
        reg_BG34NBA = 4;
        reg_BG2SC = 73;
        reg_BG3SC = 90;
        gameplay_BG3SC = 90;
    }

    public static ushort SpawnHdmaObjectInner(ushort k, ushort* p, ushort r18, ushort r20, ushort r24)  // 0x888477
    {
        int v2 = k >> 1;
        hdma_object_pre_instructions[v2] = Low(Fn.nullsub_293);
        hdma_object_pre_instruction_bank[v2] = 136;
        hdma_object_instruction_list_pointers[v2] = p[1];
        hdma_object_instruction_timers[v2] = 1;
        hdma_object_timers[v2] = 0;
        hdma_object_A[v2] = 0;
        hdma_object_B[v2] = 0;
        hdma_object_C[v2] = 0;
        hdma_object_D[v2] = 0;
        hdma_object_channels_bitmask[v2] = swap16(r18);
        hdma_object_bank_slot[v2] = (ushort)(r24 | r20);
        WriteRegWord(r20 + DMAP0, *p);
        return k;
    }

    public static ushort SpawnHdmaObject(byte db, void* p)  // 0x888435
    {
        ushort r18 = 1024;
        ushort r20 = 32;
        ushort v3 = 0;
        for (; ; )
        {
            if (hdma_object_channels_bitmask[v3 >> 1] == 0)
                return SpawnHdmaObjectInner(v3, (ushort*)p, r18, r20, (ushort)(db << 8));
            bool v4 = r18 >> 15 != 0;
            r18 *= 2;
            if (v4)
                return 0xffff;
            r20 += 16;
            v3 += 2;
            if (v3 == 12)
                return 0xffff;
        }
    }

    public static void SpawnHdmaObjectToSlot0xA(byte db, void* p)  // 0x88840A
    {
        SpawnHdmaObjectInner(0xa, (ushort*)p, 0x8000, 0x70, (ushort)(db << 8));
    }

    private static readonly SpawnHdmaObject_Args* unk_8884D5 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x28, addr = 0x8ace }], 1);
    private static readonly SpawnHdmaObject_Args* unk_8884DD = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x29, addr = 0x8b80 }], 1);
    public static void HdmaObjectHandler()  // 0x8884B9
    {
        sbyte v1;
        HandleMusicQueue();
        if (time_is_frozen_flag == 0 && (power_bomb_explosion_status & 0x4000) != 0)
        {
            power_bomb_explosion_status = 0x8000;
            SpawnHdmaObject(0x88, unk_8884D5);
            SpawnHdmaObject(0x88, unk_8884DD);
        }
        fx_layer_blending_config_c = fx_layer_blending_config_a;
        if ((hdma_objects_enable_flag & 0x8000) != 0)
        {
            reg_HDMAEN = 0;
            int i = 0;
            do
            {
                hdma_object_index = (ushort)i;
                v1 = (sbyte)*((byte*)hdma_object_channels_bitmask + i);
                if (v1 != 0)
                {
                    reg_HDMAEN |= (byte)v1;
                    HdmaobjInstructionHandler((byte)i);
                    i = hdma_object_index;
                }
                i += 2;
            }
            while (i != 12);
            LayerBlendingHandler();
        }
    }

    public static void HdmaobjInstructionHandler(byte k)  // 0x88851C
    {
        int kh = k >> 1;
        CallHdmaobjPreInstr((uint)(hdma_object_pre_instruction_bank[kh] << 16 | hdma_object_pre_instructions[kh]), k);
        if (hdma_object_instruction_timers[kh]-- == 1)
        {
            byte* @base = RomBankBase(*((byte*)hdma_object_bank_slot + k + 1));
            byte* p = @base + hdma_object_instruction_list_pointers[kh];
            while ((Word(p) & 0x8000) != 0)
            {
                p = CallHdmaobjInstr((uint)(Word(p) | 0x880000), k, p + 2);
                if ((nuint)p < 0x10000)
                {
                    if (p == null)
                        return;
                    p = @base + (nuint)p;
                }
            }
            hdma_object_instruction_timers[kh] = Word(p);
            hdma_object_table_pointers[kh] = Word(p + 2);
            hdma_object_instruction_list_pointers[kh] = (ushort)(int)(p + 4 - @base);
        }
    }

    public static byte* HdmaobjInstr_Delete(ushort k, byte* hdp)  // 0x888569
    {
        hdma_object_channels_bitmask[k >> 1] = 0;
        return null;
    }

    public static byte* HdmaobjInstr_SetPreInstr(ushort k, byte* hdp)  // 0x888570
    {
        hdma_object_pre_instructions[k >> 1] = Word(hdp);
        *((byte*)hdma_object_pre_instruction_bank + k) = hdp[2];
        return hdp + 3;
    }

    public static byte* HdmaobjInstr_ClearPreInstr(ushort k, byte* hdp)  // 0x888584
    {
        hdma_object_pre_instructions[k >> 1] = addr_locret_88858A;
        return hdp;
    }

    public static void CallHdmaobjInstrFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Hdmaobj_PreExplodeWhite: Hdmaobj_PreExplodeWhite(); return;
            case Fn.Hdmaobj_PreExplodeYellow: Hdmaobj_PreExplodeYellow(); return;
            case Fn.Hdmaobj_ExplodeYellow: Hdmaobj_ExplodeYellow(); return;
            case Fn.Hdmaobj_ExplodeWhite: Hdmaobj_ExplodeWhite(); return;
            case Fn.Hdmaobj_CleanUpTryCrystalFlash: Hdmaobj_CleanUpTryCrystalFlash(k); return;
            case Fn.CrystalFlashSetupPart1: CrystalFlashSetupPart1(); return;
            case Fn.CrystalFlashSetupPart2: CrystalFlashSetupPart2(); return;
            case Fn.CrystalFlashCleanup: CrystalFlashCleanup(k); return;
            case Fn.nullsub_113: return;
            case Fn.nullsub_114: return;
            case Fn.nullsub_357: return;
            case Fn.InitializeRainbowBeam: InitializeRainbowBeam(); return;
            case Fn.Xray_SetupStage1_FreezeTimeBackup: Xray_SetupStage1_FreezeTimeBackup(k); return;
            case Fn.Xray_SetupStage2_ReadBg1_2ndScreen: Xray_SetupStage2_ReadBg1_2ndScreen(); return;
            case Fn.Xray_SetupStage3_ReadBg1_1stScreen: Xray_SetupStage3_ReadBg1_1stScreen(); return;
            case Fn.Xray_SetupStage4: Xray_SetupStage4(); return;
            case Fn.Xray_SetupStage5: Xray_SetupStage5(); return;
            case Fn.Xray_SetupStage6: Xray_SetupStage6(); return;
            case Fn.Xray_SetupStage7: Xray_SetupStage7(); return;
            case Fn.Xray_SetupStage8_SetBackdropColor: Xray_SetupStage8_SetBackdropColor(); return;
            case Fn.InitializeSuitPickupHdma: InitializeSuitPickupHdma(); return;
            default: Unreachable(); break;
        }
    }

    public static byte* HdmaobjInstr_CallFarFunc(ushort k, byte* hdp)  // 0x8885B4
    {
        CallHdmaobjInstrFunc(Load24((LongPtr*)hdp), k);
        return hdp + 3;
    }

    public static byte* HdmaobjInstr_Goto(ushort k, byte* hdp)  // 0x8885EC
    {
        return (byte*)(nuint)(Word(hdp));
    }

    public static byte* HdmaobjInstr_GotoRel(ushort k, byte* hdp)  // 0x8885F1
    {
        return hdp + (sbyte)*hdp;
    }

    public static byte* HdmaobjInstr_DecrementAndGoto(ushort k, byte* hdp)  // 0x888607
    {
        int v2 = k >> 1;
        if (hdma_object_timers[v2]-- == 1)
            return hdp + 2;
        else
            return (byte*)(nuint)(Word(hdp));
    }

    public static byte* HdmaobjInstr_DecrementAndGotoRel(ushort k, byte* hdp)  // 0x88860F
    {
        int v2 = k >> 1;
        if (hdma_object_timers[v2]-- == 1)
            return hdp + 1;
        else
            return hdp + (sbyte)*hdp;
    }

    public static byte* HdmaobjInstr_SetTimer(ushort k, byte* hdp)  // 0x888616
    {
        *((byte*)hdma_object_timers + k) = *hdp;
        return hdp + 1;
    }

    public static byte* HdmaobjInstr_SetHdmaControl(ushort k, byte* hdp)  // 0x888622
    {
        WriteReg((byte)hdma_object_bank_slot[k >> 1] + DMAP0, *hdp);
        return hdp + 1;
    }

    public static byte* HdmaobjInstr_SetHdmaTarget(ushort k, byte* hdp)  // 0x888637
    {
        WriteReg((byte)hdma_object_bank_slot[k >> 1] + BBAD0, *hdp);
        return hdp + 1;
    }

    public static byte* HdmaobjInstr_SetHdmaTablePtr(ushort k, byte* hdp)  // 0x88864C
    {
        hdma_object_table_pointers[k >> 1] = Word(hdp);
        return hdp + 2;
    }

    public static byte* HdmaobjInstr_SetHdmaTableBank(ushort k, byte* hdp)  // 0x888655
    {
        WriteReg((byte)hdma_object_bank_slot[k >> 1] + A1B0, *hdp);
        return hdp + 1;
    }

    public static byte* HdmaobjInstr_SetIndirectHdmaDataBank(ushort k, byte* hdp)  // 0x88866A
    {
        WriteReg((byte)hdma_object_bank_slot[k >> 1] + DAS00, *hdp);
        return hdp + 1;
    }

    public static byte* HdmaobjInstr_Sleep(ushort k, byte* hdp)  // 0x888682
    {
        byte* @base = RomBankBase(*((byte*)hdma_object_bank_slot + k + 1));
        hdma_object_instruction_list_pointers[k >> 1] = (ushort)((int)(hdp - @base) - 2);
        return null;
    }

    public static byte RaiseOrLowerFx()  // 0x88868C
    {
        if ((fx_target_y_pos & 0x8000) != 0)
            return 1;
        uint r24_r22 = (uint)((short)fx_y_vel << 8);
        if ((fx_y_vel & 0x8000) == 0)
        {
            ushort v2 = (ushort)(r24_r22 + ((uint)fx_base_y_pos << 16 | fx_base_y_subpos) >> 16);
            fx_base_y_subpos += (ushort)r24_r22;
            if ((v2 & 0x8000) != 0)
                v2 = 0xffff;
            fx_base_y_pos = v2;
            if (fx_target_y_pos >= v2)
                return 0;
            else
            {
                fx_base_y_pos = fx_target_y_pos;
                fx_base_y_subpos = 0;
                return 1;
            }
        }
        else
        {
            ushort v0 = (ushort)(r24_r22 + ((uint)fx_base_y_pos << 16 | fx_base_y_subpos) >> 16);
            fx_base_y_subpos += (ushort)r24_r22;
            if ((v0 & 0x8000) != 0)
                v0 = 0;
            fx_base_y_pos = v0;
            if (fx_target_y_pos >= v0)
            {
                fx_base_y_pos = fx_target_y_pos;
                fx_base_y_subpos = 0;
            }
            return (byte)(fx_target_y_pos >= v0 ? 1 : 0);
        }
    }

    public static void HdmaobjPreInstr_XrayFunc0_NoBeam(ushort k)  // 0x888732
    {
        if ((button_config_run_b & joypad1_lastkeys) != 0)
        {
            CalculateXrayHdmaTable();
            ++demo_input_pre_instr;
        }
        else
            demo_input_pre_instr = 3;
    }

    public static void HdmaobjPreInstr_XrayFunc1_BeamWidening(ushort k)  // 0x888754
    {
        if ((button_config_run_b & joypad1_lastkeys) != 0)
        {
            AddToHiLo(Ptr(ref demo_input_instr_timer), Ptr(ref demo_input_instr_ptr), 2048);
            AddToHiLo(Ptr(ref demo_input), Ptr(ref demo_input_new), (uint)demo_input_instr_timer << 16 | demo_input_instr_ptr);
            if (!Sign16(demo_input - 11))
            {
                demo_input_new = 0;
                demo_input = Code(0x888799, 10);
                ++demo_input_pre_instr;
            }
            CalculateXrayHdmaTable();
        }
        else
            demo_input_pre_instr = 3;
    }

    public static void HdmaobjPreInstr_XrayFunc2_FullBeam(ushort k)  // 0x8887AB
    {
        if ((button_config_run_b & joypad1_lastkeys) != 0)
        {
            HandleMovingXrayUpDown();
            CalculateXrayHdmaTable();
        }
        else
            ++demo_input_pre_instr;
    }

    public static void HandleMovingXrayUpDown()  // 0x8887C5
    {
        if ((button_config_up & joypad1_lastkeys) != 0)
            MoveXrayUp();
        else if ((button_config_down & joypad1_lastkeys) != 0)
            MoveXrayDown();
    }

    public static void MoveXrayUp()  // 0x8887E0
    {
        bool v0;
        short v1;
        if (Sign16(xray_angle - 128))
        {
            if (xray_angle != demo_input)
                if ((short)(xray_angle - demo_input) < 0 || After(v0 = xray_angle != 0, After(--xray_angle, (short)(xray_angle - ((!v0 ? 1 : 0) + demo_input)) < 0)))
                    xray_angle = demo_input;
        }
        else if (demo_input + xray_angle != 256)
            if ((short)(demo_input + xray_angle - 256) >= 0 || After(v1 = (short)(((uint)demo_input << 16 | xray_angle) + ((uint)xray_angle << 16 | 1) >> 16), After(++xray_angle, v1 != 256)) && (short)(v1 - 256) >= 0)
                xray_angle = (ushort)(256 - demo_input);
    }

    public static void MoveXrayDown()  // 0x888835
    {
        short v0;
        bool v1;
        if (Sign16(xray_angle - 128))
        {
            if (demo_input + xray_angle != 128)
                if ((short)(demo_input + xray_angle - 128) >= 0 || After(v0 = (short)(((uint)demo_input << 16 | xray_angle) + ((uint)xray_angle << 16 | 1) >> 16), After(++xray_angle, v0 != 128)) && (short)(v0 - 128) >= 0)
                    xray_angle = (ushort)(128 - demo_input);
        }
        else if (xray_angle - demo_input != 128)
            if ((short)(xray_angle - demo_input - 128) < 0 || After(v1 = xray_angle != 0, After(--xray_angle, xray_angle - ((!v1 ? 1 : 0) + demo_input) != 128)) && (short)(xray_angle - ((!v1 ? 1 : 0) + demo_input) - 128) < 0)
                xray_angle = (ushort)(demo_input + 128);
    }

    public static void CalculateXrayHdmaTable()  // 0x888896
    {
        short v0 = 0;
        ushort v1 = 0;
        int i = 0;
        if (samus_pose_x_dir == 4)
            v0 = (short)(samus_x_pos - layer1_x_pos - 3);
        else
            v0 = (short)(samus_x_pos - layer1_x_pos + 3);
        if (samus_movement_type == 5)
            v1 = (ushort)(samus_y_pos - layer1_y_pos - 12);
        else
            v1 = (ushort)(samus_y_pos - layer1_y_pos - 16);
        if (!(v0 < 0))
            goto else_2;
        if (!(samus_pose_x_dir != 4))
            goto end_1;
        off_screen:
        CalculateXrayHdmaTableInner((ushort)v0, v1, xray_angle, demo_input, true, (ushort*)(g_ram + 0x9800));
        return;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        if ((short)(v0 - 256) < 0)
        {
            CalculateXrayHdmaTableInner((ushort)v0, v1, xray_angle, demo_input, false, (ushort*)(g_ram + 0x9800));
            return;
        }
        if (samus_pose_x_dir != 8)
            goto off_screen;
        end_2:
        ;
        for (i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 255;
    }

    public static void HdmaobjPreInstr_XrayFunc3_DeactivateBeam(ushort k)  // 0x888934
    {
        short v1;
        VramWriteEntry* v4;
        mov24(Ptr(ref hdma_ptr_1), 0x980001);
        *(ushort*)((byte*)Ptr(ref demo_num_input_frames) + 1) = 0;
        demo_input_prev = 0;
        demo_input_prev_new = 0;
        demo_backup_prev_controller_input = 0;
        hdma_table_1[0] = 255;
        v1 = 4096;
        if (fx_type != 36)
        {
            v1 = 0x2000;
            if (CanXrayShowBlocks())
                v1 = 0x4000;
        }
        fx_layer_blending_config_c |= (ushort)v1;
        palette_buffer[0] = 0;
        int v2 = hdma_object_index >> 1;
        reg_BG2HOFS = hdma_object_A[v2];
        reg_BG2VOFS = hdma_object_B[v2];
        reg_BG2SC = *((byte*)hdma_object_C + hdma_object_index);
        ushort v3 = vram_write_queue_tail;
        if ((short)(vram_write_queue_tail - 240) < 0)
        {
            v4 = gVramWriteEntry(vram_write_queue_tail);
            v4->size = 2048;
            v4->src.addr = (ushort)(Addr16(Ptr(ref ram4000)) + 4096);
            *(ushort*)&v4->src.bank = 126;
            v4->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
            vram_write_queue_tail = (ushort)(v3 + 7);
            ++demo_input_pre_instr;
        }
    }

    public static void HdmaobjPreInstr_XrayFunc4_DeactivateBeam(ushort k)  // 0x8889BA
    {
        short v1;
        VramWriteEntry* v3;
        v1 = 4096;
        if (fx_type != 36)
        {
            v1 = 0x2000;
            if (CanXrayShowBlocks())
                v1 = 0x4000;
        }
        fx_layer_blending_config_c |= (ushort)v1;
        ushort v2 = vram_write_queue_tail;
        if ((short)(vram_write_queue_tail - 240) < 0)
        {
            v3 = gVramWriteEntry(vram_write_queue_tail);
            v3->size = 2048;
            v3->src.addr = (ushort)(Addr16(Ptr(ref ram4000)) + 6144);
            *(ushort*)&v3->src.bank = 126;
            v3->vram_dst = (ushort)(((reg_BG2SC & 0xFC) << 8) + 1024);
            vram_write_queue_tail = (ushort)(v2 + 7);
            ++demo_input_pre_instr;
        }
    }

    public static void HdmaobjPreInstr_XrayFunc5_DeactivateBeam(ushort k)  // 0x888A08
    {
        short v1;
        v1 = 4096;
        if (fx_type != 36)
        {
            v1 = 0x2000;
            if (CanXrayShowBlocks())
                v1 = 0x4000;
        }
        fx_layer_blending_config_c |= (ushort)v1;
        if (time_is_frozen_flag != 0)
        {
            time_is_frozen_flag = 0;
            demo_input_pre_instr = 0;
            demo_input_instr_timer = 0;
            demo_input_instr_ptr = 0;
            xray_angle = 0;
            demo_input = 0;
            demo_input_new = 0;
            mov24(Ptr(ref hdma_ptr_1), 0x980001);
            *(ushort*)((byte*)Ptr(ref demo_num_input_frames) + 1) = 0;
            demo_input_prev = 0;
            demo_input_prev_new = 0;
            demo_backup_prev_controller_input = 0;
            ResponsibleForXrayStandupGlitch();
            hdma_object_channels_bitmask[hdma_object_index >> 1] = 0;
            QueueSfx1_Max6(0xA);
            if ((byte)fx_type != 36)
            {
                reg_COLDATA[2] = 0x80;
                reg_COLDATA[1] = 64;
                reg_COLDATA[0] = 32;
            }
            for (int i = 255; i >= 0; i--)
                hdma_table_1[i] = 0xff;
            if (samus_auto_cancel_hud_item_index != 0)
            {
                hud_item_index = 0;
                samus_auto_cancel_hud_item_index = 0;
            }
        }
    }

    public static void HdmaobjPreInstr_Xray(ushort k)
    {
        short v1;
        v1 = 4096;
        if (fx_type != 36)
        {
            v1 = 0x2000;
            if (CanXrayShowBlocks())
            {
                v1 = 0x4000;
                *(ushort*)&reg_COLDATA[0] = 0x27;
                *(ushort*)&reg_COLDATA[1] = 0x47;
                *(ushort*)&reg_COLDATA[2] = 0x87;
            }
        }
        fx_layer_blending_config_c |= (ushort)v1;
        kHdmaobjPreInstr_XrayFuncs[Within(demo_input_pre_instr, kHdmaobjPreInstr_XrayFuncs.Length)]((ushort)(2 * demo_input_pre_instr));
    }

    private static readonly SpawnHdmaObject_Args* unk_888ABA = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x28, addr = 0x8ace }], 1);
    private static readonly SpawnHdmaObject_Args* unk_888AC2 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x29, addr = 0x8b80 }], 1);
    public static void SpawnPowerBombExplosion()  // 0x888AA4
    {
        if (time_is_frozen_flag != 0)
            power_bomb_explosion_status = 0x4000;
        else
        {
            QueueSfx1_Max15(1);
            power_bomb_explosion_status = 0x8000;
            SpawnHdmaObject(0x88, unk_888ABA);
            SpawnHdmaObject(0x88, unk_888AC2);
        }
    }

    public static void Hdmaobj_PreExplodeWhite()  // 0x888B14
    {
        offscreen_power_bomb_left_hdma = 255;
        offscreen_power_bomb_right_hdma = 0;
        power_bomb_pre_explosion_flash_radius = 1024;
        power_bomb_pre_explosion_radius_speed = kPowerBombPreExplosionRadiusSpeed;
    }

    public static void Hdmaobj_PreExplodeYellow()  // 0x888B32
    {
        pre_scaled_power_bomb_explosion_shape_def_ptr = addr_byte_889F06;
    }

    public static void Hdmaobj_ExplodeYellow()  // 0x888B39
    {
        power_bomb_explosion_radius = 1024;
        power_bomb_pre_explosion_radius_speed = kPowerBombExplosionRadiusSpeed;
    }

    public static void Hdmaobj_ExplodeWhite()  // 0x888B47
    {
        pre_scaled_power_bomb_explosion_shape_def_ptr = addr_kPowerBombExplosionShapeDef0;
    }

    public static void Hdmaobj_CleanUpTryCrystalFlash(ushort v0)  // 0x888B4E
    {
        if (samus_x_pos != power_bomb_explosion_x_pos || samus_y_pos != power_bomb_explosion_y_pos || (Hdmaobj_CrystalFlash() & 1) != 0)
            power_bomb_flag = 0;
        power_bomb_explosion_status = 0;
        int v1 = v0 >> 1;
        hdma_object_channels_bitmask[v1] = 0;
        hdma_object_channels_bitmask[v1 + 1] = 0;
        power_bomb_pre_explosion_flash_radius = 0;
        power_bomb_explosion_radius = 0;
        CallSomeSamusCode(0x1E);
    }

    public static void HdmaobjPreInstr_PowerBombExplode_SetWindowConf(ushort k)  // 0x888B8F
    {
        fx_layer_blending_config_c |= 0x8000;
    }

    public static void HdmaobjPreInstr_PowerBombExplode_Stage5_Afterglow(ushort k)  // 0x888B98
    {
        if ((power_bomb_explosion_status & 0x8000) != 0)
        {
            int v1 = (byte)k >> 1;
            if ((--hdma_object_timers[v1] & 0x8000) != 0)
                if ((*((byte*)hdma_object_D + (byte)k))-- == 1)
                {
                    hdma_object_instruction_timers[v1] = 1;
                    hdma_object_instruction_list_pointers[v1] += 2;
                }
                else
                {
                    if ((reg_COLDATA[0] & 0x1F) != 0)
                        reg_COLDATA[0] = (byte)((reg_COLDATA[0] & 0x1F) - 1 | 0x20);
                    if ((reg_COLDATA[1] & 0x1F) != 0)
                        reg_COLDATA[1] = (byte)((reg_COLDATA[1] & 0x1F) - 1 | 0x40);
                    if ((reg_COLDATA[2] & 0x1F) != 0)
                        reg_COLDATA[2] = (byte)((reg_COLDATA[2] & 0x1F) - 1 | 0x80);
                    *((byte*)hdma_object_timers + (byte)k) = (byte)g_word_888B96;
                }
        }
    }

    public static void CalculatePowerBombHdma_LeftOfScreen(ushort k, byte* j)  // 0x888BEA
    {
        do
        {
            byte w = *j;
            byte c = (byte)power_bomb_explosion_x_pos_plus_0x100;
            if (__CFADD__uint8(w, c))
            {
                power_bomb_explosion_right_hdma[k] = (byte)(w + c);
                power_bomb_explosion_left_hdma[k] = 0;
            }
            else
            {
                power_bomb_explosion_right_hdma[k] = 0;
                power_bomb_explosion_left_hdma[k] = 1;
            }
            ++j;
            ++k;
        }
        while (k != 192);
    }

    public static void CalculatePowerBombHdma_OnScreen(ushort k, byte* j)  // 0x888C12
    {
        do
        {
            byte w = *j;
            if (w == 0)
                break;
            byte c = (byte)power_bomb_explosion_x_pos_plus_0x100;
            byte right = (byte)(__CFADD__uint8(c, w) ? 255 : c + w);
            byte left = (byte)(c >= w ? c - w : 0);
            power_bomb_explosion_left_hdma[k] = left;
            power_bomb_explosion_right_hdma[k] = right;
            ++j;
            ++k;
        }
        while (k != 192);
    }

    public static void CalculatePowerBombHdma_RightOfScreen(ushort k, byte* j)  // 0x888C3A
    {
        do
        {
            byte w = *j;
            if ((byte)power_bomb_explosion_x_pos_plus_0x100 < w)
            {
                power_bomb_explosion_left_hdma[k] = (byte)(power_bomb_explosion_x_pos_plus_0x100 - w);
                power_bomb_explosion_right_hdma[k] = 255;
            }
            else
            {
                power_bomb_explosion_left_hdma[k] = 255;
                power_bomb_explosion_right_hdma[k] = 254;
            }
            ++j;
            ++k;
        }
        while (k != 192);
    }

    public static void CalculatePowerBombHdmaObjectTablePtrs(ushort k)  // 0x888C62
    {
        ushort v1;
        if ((ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256) >= 0x300 || After(power_bomb_explosion_x_pos_plus_0x100 = (ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256), After(v1 = (ushort)(power_bomb_explosion_y_pos - layer1_y_pos + 256), v1 >= 0x300)))
            v1 = 0;
        power_bomb_explosion_y_pos_rsub_0x1ff = (ushort)((v1 ^ 0x3FF) - 256);
        if ((power_bomb_explosion_radius & 0xFF00) == 0)
            power_bomb_explosion_y_pos_rsub_0x1ff = 0;
        hdma_object_table_pointers[(k >> 1) + 0] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeLeft);
        hdma_object_table_pointers[(k >> 1) + 1] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeRight);
    }

    public static ushort CalculatePowerBombHdmaScaled_LeftOfScreen(ushort k, ushort j, byte multval)  // 0x888CC6
    {
        sbyte v2;
        byte v6;
        byte v7;
        do
        {
            byte r20 = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j + 32]) >> 8);
            v2 = (sbyte)power_bomb_explosion_x_pos_plus_0x100;
            byte Reg = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j]) >> 8);
            bool v4 = __CFADD__uint8(Reg, (byte)v2);
            byte v5 = (byte)(Reg + v2);
            if (v4)
            {
                v6 = v5;
                v7 = 0;
            }
            else
            {
                v6 = 0;
                v7 = 255;
            }
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = v7;
                power_bomb_explosion_right_hdma[(byte)k] = v6;
                if ((byte)k == r20)
                    break;
                Lo(ref k) = (byte)(k - 1);
            }
            Lo(ref j) = (byte)(j + 1);
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(v6 << 8 | v7);
    }

    public static ushort CalculatePowerBombHdmaScaled_OnScreen(ushort k, ushort j, byte multval)  // 0x888D04
    {
        sbyte v2;
        sbyte v5;
        byte v6;
        byte v9;
        do
        {
            byte r20 = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j + 32]) >> 8);
            v2 = (sbyte)power_bomb_explosion_x_pos_plus_0x100;
            byte Reg = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j]) >> 8);
            bool v4 = __CFADD__uint8(Reg, (byte)v2);
            v5 = (sbyte)(Reg + v2);
            if (v4)
                v5 = -1;
            v6 = (byte)v5;
            byte v7 = (byte)power_bomb_explosion_x_pos_plus_0x100;
            byte v8 = Reg;
            v4 = v7 < v8;
            v9 = (byte)(v7 - v8);
            if (v4)
                v9 = 0;
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = v9;
                power_bomb_explosion_right_hdma[(byte)k] = v6;
                if ((byte)k == r20)
                    break;
                Lo(ref k) = (byte)(k - 1);
            }
            Lo(ref j) = (byte)(j + 1);
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(v6 << 8 | v9);
    }

    public static ushort CalculatePowerBombHdmaScaled_RightOfScreen(ushort k, ushort j, byte multval)  // 0x888D46
    {
        sbyte v5;
        sbyte v6;
        sbyte v7;
        sbyte v10;
        byte v8;
        byte v9;
        do
        {
            byte r20 = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j + 32]) >> 8);
            byte v2 = (byte)power_bomb_explosion_x_pos_plus_0x100;
            byte Reg = (byte)(Mult8x8(multval, g_byte_88A206[(byte)j]) >> 8);
            bool v4 = v2 < Reg;
            v5 = (sbyte)(v2 - Reg);
            if (v4)
            {
                v6 = v5;
                v7 = -1;
            }
            else
            {
                v6 = -1;
                v7 = 0;
            }
            v10 = v7;
            v8 = (byte)v6;
            v9 = (byte)v10;
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = v8;
                power_bomb_explosion_right_hdma[(byte)k] = v9;
                if ((byte)k == r20)
                    break;
                Lo(ref k) = (byte)(k - 1);
            }
            Lo(ref j) = (byte)(j + 1);
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(v9 << 8 | v8);
    }

    public static void HdmaobjPreInstr_PowerBombExplode_ExplosionYellow(ushort k)  // 0x888DE9
    {
        ushort v2;
        if ((power_bomb_explosion_status & 0x8000) == 0)
            return;
        CalculatePowerBombHdmaObjectTablePtrs(k);
        int kk = Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A286[0]) >> 8;
        if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 != 0)
        {
            if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 == 1)
                v2 = CalculatePowerBombHdmaScaled_OnScreen((ushort)kk, 96, (byte)((power_bomb_explosion_radius & 0xff00) >> 8));
            else
                v2 = CalculatePowerBombHdmaScaled_RightOfScreen((ushort)kk, 96, (byte)((power_bomb_explosion_radius & 0xff00) >> 8));
        }
        else
            v2 = CalculatePowerBombHdmaScaled_LeftOfScreen((ushort)kk, 96, (byte)((power_bomb_explosion_radius & 0xff00) >> 8));
        int i = k_out;
        do
        {
            power_bomb_explosion_left_hdma[i] = (byte)v2;
            power_bomb_explosion_right_hdma[i] = (byte)((v2 & 0xff00) >> 8);
        }
        while ((--i & 0x80) == 0);
        for (int v3 = kk + 1; v3 != 0xc0; v3++)
        {
            power_bomb_explosion_left_hdma[v3] = 255;
            power_bomb_explosion_right_hdma[v3] = 0;
        }
        int t = 3 * ((power_bomb_explosion_radius & 0xff00) >> 8 >> 3);
        reg_COLDATA[0] = (byte)(kPowerBombExplosionColors[t + 0] | 0x20);
        reg_COLDATA[1] = (byte)(kPowerBombExplosionColors[t + 1] | 0x40);
        reg_COLDATA[2] = (byte)(kPowerBombExplosionColors[t + 2] | 0x80);
        power_bomb_explosion_radius += power_bomb_pre_explosion_radius_speed;
        if (power_bomb_explosion_radius < 0x8600)
            power_bomb_pre_explosion_radius_speed += kPowerBombExplosionRadiusAccel;
        else
        {
            int v7 = k >> 1;
            hdma_object_instruction_timers[v7] = 1;
            hdma_object_instruction_list_pointers[v7] += 2;
            hdma_object_timers[v7] = 0;
        }
    }

    public static void HdmaobjPreInstr_PowerBombExplode_ExplosionWhite(ushort k)  // 0x888EB2
    {
        if ((power_bomb_explosion_status & 0x8000) == 0)
            return;
        CalculatePowerBombHdmaObjectTablePtrs(k);
        byte* v1 = RomPtr(0x88, pre_scaled_power_bomb_explosion_shape_def_ptr);
        if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 != 0)
        {
            if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 == 1)
                CalculatePowerBombHdma_OnScreen(0, v1);
            else
                CalculatePowerBombHdma_RightOfScreen(0, v1);
        }
        else
            CalculatePowerBombHdma_LeftOfScreen(0, v1);
        int t = 3 * ((power_bomb_explosion_radius & 0xff00) >> 8 >> 3);
        reg_COLDATA[0] = (byte)(kPowerBombExplosionColors[t] | 0x20);
        reg_COLDATA[1] = (byte)(kPowerBombExplosionColors[t + 1] | 0x40);
        reg_COLDATA[2] = (byte)(kPowerBombExplosionColors[t + 2] | 0x80);
        pre_scaled_power_bomb_explosion_shape_def_ptr += 192;
        if (pre_scaled_power_bomb_explosion_shape_def_ptr == addr_byte_889F06)
        {
            int v3 = k >> 1;
            hdma_object_instruction_timers[v3] = 1;
            hdma_object_instruction_list_pointers[v3] += 2;
            hdma_object_timers[v3] = 0;
            hdma_object_D[v3] = 32;
        }
        if (power_bomb_pre_explosion_radius_speed + power_bomb_explosion_radius < 0x10000)
        {
            power_bomb_explosion_radius += power_bomb_pre_explosion_radius_speed;
            power_bomb_pre_explosion_radius_speed += kPowerBombExplosionRadiusAccel;
        }
    }

    public static void CalculatePowerBombHdmaTablePointers(ushort v0)  // 0x888F56
    {
        ushort v1;
        if ((power_bomb_explosion_status & 0x8000) != 0)
        {
            if ((ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256) >= 0x300 || After(power_bomb_explosion_x_pos_plus_0x100 = (ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256), After(v1 = (ushort)(power_bomb_explosion_y_pos - layer1_y_pos + 256), v1 >= 0x300)))
                v1 = 0;
            power_bomb_explosion_y_pos_rsub_0x1ff = (ushort)((v1 ^ 0x3FF) - 256);
            if ((power_bomb_pre_explosion_flash_radius & 0xFF00) == 0)
                power_bomb_explosion_y_pos_rsub_0x1ff = 0;
            int v2 = v0 >> 1;
            hdma_object_table_pointers[v2] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeLeft);
            hdma_object_table_pointers[v2 + 1] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeRight);
        }
    }

    public static void HdmaobjPreInstr_PowerBombExplode_PreExplosionWhite(ushort k)  // 0x8890DF
    {
        if ((power_bomb_explosion_status & 0x8000) == 0)
            return;
        CalculatePowerBombHdmaTablePointers(k);
        ushort v1 = 96;
        ushort v2;
        int kk = Mult8x8((byte)(power_bomb_pre_explosion_flash_radius >> 8), g_byte_88A286[0]) >> 8;
        if ((byte)(power_bomb_explosion_x_pos_plus_0x100 >> 8) != 0)
        {
            if ((byte)(power_bomb_explosion_x_pos_plus_0x100 >> 8) == 1)
                v2 = CalculatePowerBombHdmaScaled_OnScreen((ushort)kk, v1, (byte)(power_bomb_pre_explosion_flash_radius >> 8));
            else
                v2 = CalculatePowerBombHdmaScaled_RightOfScreen((ushort)kk, v1, (byte)(power_bomb_pre_explosion_flash_radius >> 8));
        }
        else
            v2 = CalculatePowerBombHdmaScaled_LeftOfScreen((ushort)kk, v1, (byte)(power_bomb_pre_explosion_flash_radius >> 8));
        byte i = (byte)k_out;
        do
        {
            power_bomb_explosion_left_hdma[i] = (byte)v2;
            power_bomb_explosion_right_hdma[i] = (byte)(v2 >> 8);
            i--;
        }
        while ((i & 0x80) == 0);
        for (byte v3 = (byte)(kk + 1); v3 != 0xc0; v3++)
        {
            power_bomb_explosion_left_hdma[v3] = 255;
            power_bomb_explosion_right_hdma[v3] = 0;
        }
        int t = (byte)(power_bomb_pre_explosion_flash_radius >> 8) >> 3 & 0xF;
        reg_COLDATA[0] = (byte)(g_byte_889079[t * 3 + 0] | 0x20);
        reg_COLDATA[1] = (byte)(g_byte_889079[t * 3 + 1] | 0x40);
        reg_COLDATA[2] = (byte)(g_byte_889079[t * 3 + 2] | 0x80);
        power_bomb_pre_explosion_flash_radius += power_bomb_pre_explosion_radius_speed;
        if (power_bomb_pre_explosion_flash_radius < 0x9200)
            power_bomb_pre_explosion_radius_speed -= kPowerBombPreExplosionRadiusAccel;
        else
        {
            hdma_object_instruction_timers[k >> 1] = 1;
            hdma_object_instruction_list_pointers[k >> 1] += 2;
            hdma_object_timers[k >> 1] = 0;
        }
    }

    public static void HdmaobjPreInstr_PowerBombExplode_PreExplosionYellow(ushort k)  // 0x8891A8
    {
        if ((power_bomb_explosion_status & 0x8000) == 0)
            return;
        CalculatePowerBombHdmaTablePointers(k);
        byte* v1 = RomPtr(0x88, pre_scaled_power_bomb_explosion_shape_def_ptr);
        if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 != 0)
        {
            if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 == 1)
                CalculatePowerBombHdma_OnScreen(0, v1);
            else
                CalculatePowerBombHdma_RightOfScreen(0, v1);
        }
        else
            CalculatePowerBombHdma_LeftOfScreen(0, v1);
        int t = (power_bomb_pre_explosion_flash_radius & 0xff00) >> 8 >> 3 & 0xF;
        reg_COLDATA[0] = (byte)(g_byte_889079[3 * t] | 0x20);
        reg_COLDATA[1] = (byte)(g_byte_889079[3 * t + 1] | 0x40);
        reg_COLDATA[2] = (byte)(g_byte_889079[3 * t + 2] | 0x80);
        pre_scaled_power_bomb_explosion_shape_def_ptr += 192;
        if (pre_scaled_power_bomb_explosion_shape_def_ptr == 0xA206)
        {
            hdma_object_instruction_timers[k >> 1] = 1;
            hdma_object_instruction_list_pointers[k >> 1] += 2;
            hdma_object_timers[k >> 1] = 0;
        }
        if (power_bomb_pre_explosion_radius_speed + power_bomb_pre_explosion_flash_radius < 0x10000)
        {
            power_bomb_pre_explosion_flash_radius += power_bomb_pre_explosion_radius_speed;
            power_bomb_pre_explosion_radius_speed -= kPowerBombPreExplosionRadiusAccel;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88A2B0 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x28, addr = 0xa2bd }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88A2B8 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x29, addr = 0xa32a }], 1);
    public static void SpawnCrystalFlashHdmaObjs()  // 0x88A2A6
    {
        power_bomb_explosion_status = Low(Fn.LayerBlendingHandler);
        SpawnHdmaObject(0x88, unk_88A2B0);
        SpawnHdmaObject(0x88, unk_88A2B8);
    }

    public static void CrystalFlashSetupPart1()  // 0x88A2E4
    {
        offscreen_power_bomb_left_hdma = 255;
        offscreen_power_bomb_right_hdma = 0;
        power_bomb_pre_explosion_flash_radius = 1024;
        power_bomb_pre_explosion_radius_speed = kPowerBombPreExplosionRadiusSpeed;
        QueueSfx1_Max6(1);
    }

    public static void CrystalFlashSetupPart2()  // 0x88A309
    {
        power_bomb_explosion_radius = 1024;
        power_bomb_pre_explosion_radius_speed = kPowerBombExplosionRadiusSpeed;
    }

    public static void CrystalFlashCleanup(ushort k)  // 0x88A317
    {
        ushort v0 = k;
        power_bomb_flag = 0;
        power_bomb_explosion_status = 0;
        int v1 = v0 >> 1;
        hdma_object_channels_bitmask[v1] = 0;
        hdma_object_channels_bitmask[v1 + 1] = 0;
        power_bomb_pre_explosion_flash_radius = 0;
        power_bomb_explosion_radius = 0;
    }

    public static void HdmaobjPreInstr_CrystalFlash_CustomLayerBlend(ushort k)  // 0x88A339
    {
        reg_W12SEL = 0;
        reg_W34SEL = 8;
        reg_WOBJSEL = 0x80;
        next_gameplay_CGWSEL = 2;
        next_gameplay_CGADSUB = 51;
        reg_TMW = 0;
        reg_TSW = 4;
    }

    public static void HdmaobjPreInstr_CrystalFlash_Stage2_AfterGlow(ushort k)  // 0x88A35D
    {
        if ((power_bomb_explosion_status & 0x8000) != 0)
        {
            int v1 = k >> 1;
            if ((--hdma_object_timers[v1] & 0x8000) != 0)
                if (((reg_COLDATA[2] | reg_COLDATA[1] | reg_COLDATA[0]) & 0x1F) != 0)
                {
                    if ((reg_COLDATA[0] & 0x1F) != 0)
                        reg_COLDATA[0] = (byte)((reg_COLDATA[0] & 0x1F) - 1 | 0x20);
                    if ((reg_COLDATA[1] & 0x1F) != 0)
                        reg_COLDATA[1] = (byte)((reg_COLDATA[1] & 0x1F) - 1 | 0x40);
                    if ((reg_COLDATA[2] & 0x1F) != 0)
                        reg_COLDATA[2] = (byte)((reg_COLDATA[2] & 0x1F) - 1 | 0x80);
                    *((byte*)hdma_object_timers + k) = (byte)g_word_888B96;
                }
                else
                {
                    hdma_object_instruction_timers[v1] = 1;
                    hdma_object_instruction_list_pointers[v1] += 2;
                }
        }
    }

    public static void CalculateCrystalFlashHdmaObjectTablePtrs(ushort k)  // 0x88A42F
    {
        ushort v1;
        if ((ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256) >= 0x300 || After(power_bomb_explosion_x_pos_plus_0x100 = (ushort)(power_bomb_explosion_x_pos - layer1_x_pos + 256), After(v1 = (ushort)(power_bomb_explosion_y_pos - layer1_y_pos + 256), v1 >= 0x300)))
            v1 = 0;
        power_bomb_explosion_y_pos_rsub_0x1ff = (ushort)((v1 ^ 0x3FF) - 256);
        if ((power_bomb_explosion_radius & 0xFF00) == 0)
            power_bomb_explosion_y_pos_rsub_0x1ff = 0;
        hdma_object_table_pointers[k >> 1] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeLeft);
        hdma_object_table_pointers[(k >> 1) + 1] = (ushort)(3 * power_bomb_explosion_y_pos_rsub_0x1ff + addr_kIndirectHdmaTable_PowerBombExplodeRight);
    }

    public static ushort CalculateCrystalFlashHdmaDataTablesScaled_LeftOfScreen(ushort k, ushort j)  // 0x88A493
    {
        byte right;
        byte left;
        do
        {
            byte r20 = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j + 32]) >> 8);
            byte w = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j]) >> 8);
            byte c = (byte)power_bomb_explosion_x_pos_plus_0x100;
            left = (byte)(w + c >= 256 ? 0 : 255);
            right = (byte)(w + c >= 256 ? w + c : 0);
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = left;
                power_bomb_explosion_right_hdma[(byte)k] = right;
                if ((byte)k == r20)
                    break;
                k--;
            }
            j++;
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(right << 8 | left);
    }

    public static ushort CalculateCrystalFlashHdmaDataTablesScaled_OnScreen(ushort k, ushort j)  // 0x88A4D1
    {
        byte right;
        byte left;
        do
        {
            byte r20 = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j + 32]) >> 8);
            byte w = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j]) >> 8);
            byte c = (byte)power_bomb_explosion_x_pos_plus_0x100;
            right = (byte)(c + w < 256 ? c + w : 255);
            left = (byte)(c - w >= 0 ? c - w : 0);
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = left;
                power_bomb_explosion_right_hdma[(byte)k] = right;
                if ((byte)k == r20)
                    break;
                k--;
            }
            j++;
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(right << 8 | left);
    }

    public static ushort CalculateCrystalFlashHdmaDataTablesScaled_RightOfScreen(ushort k, ushort j)  // 0x88A513
    {
        byte left;
        byte right;
        do
        {
            byte r20 = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j + 32]) >> 8);
            byte w = (byte)(Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A206[(byte)j]) >> 8);
            byte c = (byte)power_bomb_explosion_x_pos_plus_0x100;
            right = (byte)(c < w ? 255 : 0);
            left = (byte)(c < w ? c - w : 255);
            while (true)
            {
                power_bomb_explosion_left_hdma[(byte)k] = left;
                power_bomb_explosion_right_hdma[(byte)k] = right;
                if ((byte)k == r20)
                    break;
                k--;
            }
            j++;
        }
        while ((j & 0x80) == 0);
        k_out = (byte)k;
        return (ushort)(right << 8 | left);
    }

    public static void HdmaobjPreInstr_CrystalFlash_Stage1_Explosion(ushort k)  // 0x88A552
    {
        if ((power_bomb_explosion_status & 0x8000) == 0)
            return;
        CalculateCrystalFlashHdmaObjectTablePtrs(k);
        ushort v2;
        int kk = Mult8x8((byte)((power_bomb_explosion_radius & 0xff00) >> 8), g_byte_88A286[0]) >> 8;
        if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 != 0)
        {
            if ((power_bomb_explosion_x_pos_plus_0x100 & 0xff00) >> 8 == 1)
                v2 = CalculateCrystalFlashHdmaDataTablesScaled_OnScreen((ushort)kk, 96);
            else
                v2 = CalculateCrystalFlashHdmaDataTablesScaled_RightOfScreen((ushort)kk, 96);
        }
        else
            v2 = CalculateCrystalFlashHdmaDataTablesScaled_LeftOfScreen((ushort)kk, 96);
        int i = k_out;
        do
        {
            power_bomb_explosion_left_hdma[(byte)i] = (byte)v2;
            power_bomb_explosion_right_hdma[(byte)i] = (byte)((v2 & 0xff00) >> 8);
            i--;
        }
        while ((i & 0x80) == 0);
        for (byte v3 = (byte)(kk + 1); v3 != 0xc0; v3++)
        {
            power_bomb_explosion_left_hdma[v3] = 255;
            power_bomb_explosion_right_hdma[v3] = 0;
        }
        int pos = ((byte)(power_bomb_explosion_radius >> 8) >> 3) * 3;
        reg_COLDATA[0] = (byte)(kPowerBombExplosionColors[pos + 0] | 0x20);
        reg_COLDATA[1] = (byte)(kPowerBombExplosionColors[pos + 1] | 0x40);
        reg_COLDATA[2] = (byte)(kPowerBombExplosionColors[pos + 2] | 0x80);
        power_bomb_explosion_radius += power_bomb_pre_explosion_radius_speed;
        if (power_bomb_explosion_radius < 0x2000)
            power_bomb_pre_explosion_radius_speed += kPowerBombExplosionRadiusAccel;
        else
        {
            hdma_object_instruction_timers[k >> 1] = 1;
            hdma_object_instruction_list_pointers[k >> 1] += 2;
            hdma_object_timers[k >> 1] = 0;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88A62E = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x02, field_1 = 0x12, addr = 0xad63 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88A636 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xad4e }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88A63E = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x0d, addr = 0xad39 }], 1);
    public static void FxTypeFunc_22_ScrollingSky()  // 0x88A61B
    {
        fx_y_pos = 1248;
        fx_type = 6;
        SpawnHdmaObject(0x88, unk_88A62E);
        SpawnHdmaObject(0x88, unk_88A636);
        SpawnHdmaObject(0x88, unk_88A63E);
        HdmaobjPreInstr_FxType22_BG3Yscroll(0);
    }

    public static ushort SetupSomeHdmaTablesBG3(ushort r24, ushort r0, ushort r3, ushort r6, ushort r9)  // 0x88A81C
    {
        short v1;
        g_word_7E0598 = 32;
        *(ushort*)mother_brain_indirect_hdma = 31;
        *(ushort*)&mother_brain_indirect_hdma[1] = 0;
        ushort v0 = 3;
        v1 = (short)(layer1_y_pos + 32);
        ushort r18 = (ushort)(layer1_y_pos + 32);
        ushort v2 = 0;
        while ((short)(v1 - *(ushort*)&RomPtr(0x88, r0)[v2]) < 0 || (short)(v1 - *(ushort*)&RomPtr(0x88, r9)[v2]) >= 0)
        {
            v2 += 6;
            if ((short)(v2 - r24) >= 0)
                return v0;
        }
        ushort v3;
        if (Sign16(r18 - 1248))
            v3 = (ushort)(r18 & 0xF);
        else
            v3 = (ushort)(r18 & 0x1F);
        ushort R22_ = v3;
        *(ushort*)&mother_brain_indirect_hdma[3] = (ushort)(*(ushort*)&RomPtr(0x88, r3)[v2] - v3);
        *(ushort*)&mother_brain_indirect_hdma[4] = (ushort)(R22_ + *(ushort*)&RomPtr(0x88, r6)[v2] - g_word_7E0598);
        while (true)
        {
            ushort r20 = mother_brain_indirect_hdma[v0];
            r18 += r20;
            v0 += 3;
            g_word_7E0598 += r20;
            if (!Sign16(g_word_7E0598 - 224))
                break;
            while ((short)(r18 - *(ushort*)&RomPtr(0x88, r0)[v2]) < 0 || (short)(r18 - *(ushort*)&RomPtr(0x88, r9)[v2]) >= 0)
            {
                v2 += 6;
                if ((short)(v2 - r24) >= 0)
                    return v0;
            }
            *(ushort*)&mother_brain_indirect_hdma[v0] = *(ushort*)&RomPtr(0x88, r3)[v2];
            *(ushort*)&mother_brain_indirect_hdma[v0 + 1] = (ushort)(*(ushort*)&RomPtr(0x88, r6)[v2] - g_word_7E0598);
        }
        return v0;
    }

    public static void HdmaobjPreInstr_FxType22_BG3Yscroll(ushort k)  // 0x88A643
    {
        DamageSamusInTopRow();
        k = SetupSomeHdmaTablesBG3(78, addr_word_88A8E8, addr_word_88A8E8 + 2, addr_word_88A8E8 + 4, addr_word_88A8E8 + 6);
        *(ushort*)&mother_brain_indirect_hdma[k] = 0;
    }

    public static byte* HdmaobjInstr_SetFlagB(ushort k, byte* hdp)  // 0x88A66C
    {
        hdma_object_B[k >> 1] = 1;
        return hdp;
    }

    public static void HdmaobjPreInstr_BG3Xscroll(ushort k)
    {
        short v8;
        short v9;
        if (Sign16(layer1_y_pos - 1024))
        {
            if ((nmi_frame_counter_byte & 1) == 0)
                g_word_7E0596 = (ushort)(g_word_7E0596 + 2 & 0x1E);
            ushort v1 = g_word_7E0596;
            ushort v2 = 0;
            do
            {
                g_word_7E9E80[v2 >> 1] = g_word_88A938[v1 >> 1];
                v2 += 2;
                v1 += 2;
            }
            while ((short)(v1 - 32) < 0);
        }
        else
        {
            int v3 = k >> 1;
            if (hdma_object_B[v3]-- == 1)
            {
                hdma_object_B[v3] = 6;
                hdma_object_A[v3] = (ushort)(hdma_object_A[v3] + 2 & 0x1F);
            }
            ushort v5 = hdma_object_A[v3];
            for (int i = 30; i >= 0; i -= 2)
            {
                g_word_7E9E80[v5 >> 1] = (ushort)(g_word_88C46E[i >> 1] + reg_BG1HOFS);
                v5 = (ushort)(v5 - 2 & 0x1F);
            }
        }
        *(ushort*)&hdma_window_1_left_pos[0].field_0 = 0;
        *(ushort*)scrolling_sky_bg2_indirect_hdma = 0;
        *(ushort*)&hdma_window_1_left_pos[0].field_2 = 31;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[2] = 31;
        ushort r18 = 31;
        *(ushort*)&hdma_window_1_left_pos[1].field_0 = 0x9e00;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[3] = 0x9e00;
        if (Sign16(layer1_y_pos - 1024))
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[2] = 0;
        else
            r18 = HdmaFunc_A786(0x105, r18, 177, 0);
        ushort v7 = 5;
        r18 = HdmaFunc_A786(5, r18, 0x9e80, 128);
        v8 = (short)(224 - r18);
        while ((short)(v8 - 16) >= 0)
        {
            v8 -= 16;
            *(ushort*)(&hdma_window_1_left_pos[0].field_0 + v7) = 144;
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[v7] = 144;
            *(ushort*)(&hdma_window_1_left_pos[0].field_1 + v7) = 0x9e80;
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[v7 + 1] = 0x9e80;
            v7 += 3;
        }
        v9 = v8;
        if (v8 != 0)
            v9 = (short)(v8 + 128);
        *(ushort*)(&hdma_window_1_left_pos[0].field_0 + v7) = (ushort)v9;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v7] = (ushort)v9;
        *(ushort*)(&hdma_window_1_left_pos[0].field_1 + v7) = 0x9e80;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v7 + 1] = 0x9e80;
        *(ushort*)(&hdma_window_1_left_pos[1].field_0 + v7) = 0;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v7 + 3] = 0;
    }

    public static ushort HdmaFunc_A786(ushort k, ushort r18, ushort r20, ushort r22)  // 0x88A786
    {
        ushort v0 = k;
        short v2;
        ushort v1 = (ushort)(1216 - layer1_y_pos);
        ushort r24 = (ushort)(1216 - layer1_y_pos);
        if ((short)(1216 - layer1_y_pos) >= 0 && layer1_y_pos != 1216)
        {
            if (Sign16(v1 - 128))
                r18 = (ushort)(1216 - layer1_y_pos);
            else
            {
                r18 = (ushort)(1216 - layer1_y_pos);
                if (!Sign16(v1 - 193))
                    v1 = 193;
                r18 = v1;
                r24 = v1;
                while (true)
                {
                    v2 = (short)(v1 - 16);
                    if (v2 < 0)
                        break;
                    r24 = (ushort)v2;
                    *(ushort*)(&hdma_window_1_left_pos[0].field_0 + v0) = (ushort)(r22 | 0x10);
                    *(ushort*)(&hdma_window_1_left_pos[0].field_1 + v0) = r20;
                    v1 = r24;
                    v0 += 3;
                }
            }
            *(ushort*)(&hdma_window_1_left_pos[0].field_0 + v0) = (ushort)(r22 | r24);
            *(ushort*)(&hdma_window_1_left_pos[0].field_1 + v0) = r20;
        }
        return r18;
    }

    public static void FxTypeFunc_20()  // 0x88A7D8
    {
        layer2_scroll_x |= 1;
        layer2_scroll_y |= 1;
        SpawnHdmaObject(0x88, unk_88A7EF);
        set_to_e0_by_scrolling_sky = 224;
        UNUSED_word_7E059C = 0;
    }

    public static void RoomSetupAsm_ScrollingSkyOcean()  // 0x88A800
    {
        reg_BG2SC = 74;
        SpawnHdmaObject(0x88, unk_88A80B);
        set_to_e0_by_scrolling_sky = 224;
        UNUSED_word_7E059C = 0;
    }

    public static void DamageSamusInTopRow()  // 0x88A8C4
    {
        if ((short)(samus_y_pos - samus_y_radius) < 0 || Sign16(samus_y_pos - samus_y_radius - 17))
            samus_periodic_damage = 8;
    }

    public static void HdmaobjPreInstr_SkyLandBG2XscrollInner(ushort k)  // 0x88ADC2
    {
        ushort i;
        ushort r24 = 0;
        reg_BG2SC = 74;
        ushort v1 = 0;
        do
        {
            ushort* v3 = (ushort*)&g_ram[kHdmaScrollEntrys[v1].hdma_data_table_entry];
            AddToHiLo(&v3[1], &v3[0], (uint)kHdmaScrollEntrys[v1].scroll_speed << 16 | kHdmaScrollEntrys[v1].scroll_subspeed);
            v1++;
        }
        while (Sign16(v1 * 8 - 184));
        scrolling_sky_bg2_hdma_data[44] = 0;
        scrolling_sky_bg2_hdma_data[45] = 0;
        *(ushort*)scrolling_sky_bg2_indirect_hdma = 31;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[1] = 1438;
        ushort r18 = (ushort)(layer1_y_pos + 32);
        ushort r20 = (ushort)(layer1_y_pos + 224);
        ushort v5 = 0;
        ushort v6 = 3;
        do
        {
            while ((short)(r18 - kHdmaScrollEntrys[v5].top_pos) >= 0 && (short)(r18 - kHdmaScrollEntrys[v5 + 1].top_pos) < 0)
            {
                ushort v8 = (ushort)(kHdmaScrollEntrys[v5 + 1].top_pos - r18);
                r24 = v8;
                if (!Sign16(v8 - 128))
                {
                    *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6] = 127;
                    *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 1] = (ushort)(kHdmaScrollEntrys[v5].hdma_data_table_entry + 2);
                    v6 += 3;
                    v8 = (ushort)(r24 - 127);
                }
                *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6] = v8;
                *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 1] = (ushort)(kHdmaScrollEntrys[v5].hdma_data_table_entry + 2);
                r18 += r24;
                v6 += 3;
                if (!Sign16(r18 - r20))
                {
                    *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 3] = 0;
                    return;
                }
            }
            ++v5;
        }
        while (Sign16(v5 * 8 - 184));
        for (i = (ushort)(1535 - r18); ; i = (ushort)(r24 - 127))
        {
            r24 = i;
            if (Sign16(i - 128))
                break;
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6] = 127;
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 1] = 181;
            v6 += 3;
        }
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6] = i;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 1] = 181;
        *(ushort*)&scrolling_sky_bg2_indirect_hdma[v6 + 3] = 0;
    }

    public static void HdmaobjPreInstr_SkyLandBG2Xscroll(ushort k)  // 0x88ADB2
    {
        if (time_is_frozen_flag == 0)
            HdmaobjPreInstr_SkyLandBG2XscrollInner(k);
    }

    public static void HdmaobjPreInstr_SkyLandBG2Xscroll2(ushort k)  // 0x88ADBA
    {
        if (time_is_frozen_flag == 0)
            HdmaobjPreInstr_SkyLandBG2XscrollInner(k);
    }

    public static void RoomMainAsm_ScrollingSky(ushort* src)  // 0x88AFA3
    {
        if (time_is_frozen_flag != 0)
            *(ushort*)&scrolling_sky_bg2_indirect_hdma[0] = 0;
        else
        {
            reg_BG2VOFS = layer1_y_pos;
            ushort v0 = vram_write_queue_tail;
            VramWriteEntry* v1 = gVramWriteEntry(vram_write_queue_tail);
            v1[0].size = 64;
            v1[1].size = 64;
            v1[2].size = 64;
            v1[3].size = 64;
            int tt = (layer1_y_pos & 0x7F8) - 16;
            if (Sign16(tt))
                tt = 0;
            int v2 = 8 * (byte)tt;
            int y1 = (byte)(tt >> 8);
            int y2 = (byte)((tt >> 8) + 1);
            ushort v3 = (ushort)(src[y1] + v2);
            v1[0].src.addr = v3;
            v1[1].src.addr = (ushort)(v3 + 64);
            ushort v5 = (ushort)(src[y2] + v2);
            v1[2].src.addr = v5;
            v1[3].src.addr = (ushort)(v5 + 64);
            v1[0].src.bank = 0x8a;
            v1[1].src.bank = 0x8a;
            v1[2].src.bank = 0x8a;
            v1[3].src.bank = 0x8a;
            int t = (reg_BG2SC & 0xFC) << 8;
            ushort v6 = (ushort)(t + 4 * (layer1_y_pos - 16 & 0x1F8));
            v1[0].vram_dst = v6;
            v1[1].vram_dst = (ushort)(v6 + 32);
            ushort v7 = (ushort)(t + 4 * (layer1_y_pos + 240 & 0x1F8));
            v1[2].vram_dst = v7;
            v1[3].vram_dst = (ushort)(v7 + 32);
            vram_write_queue_tail = (ushort)(v0 + 28);
        }
    }

    public static void RoomCode_ScrollingSkyLand()  // 0x88AF8D
    {
        RoomMainAsm_ScrollingSky((ushort*)RomPtr(0x88, addr_off_88AD9C));
    }

    public static void RoomMainAsm_ScrollingSkyOcean()  // 0x88AF99
    {
        RoomMainAsm_ScrollingSky((ushort*)RomPtr(0x88, addr_off_88ADA6));
    }

    public static void FxTypeFunc_24()  // 0x88B07C
    {
        fireflea_flashing_timer = 6;
        fireflea_flashing_index = 0;
        SpawnHdmaObject(0x88, unk_88B08C);
        *(ushort*)&hdma_window_1_left_pos[0].field_0 = 0;
        UNUSED_word_7E177C = 0;
        fireflea_darkness_level = 0;
        UNUSED_word_7E1780 = 24;
        UNUSED_word_7E1782 = kFirefleaFlashingShades[0];
    }

    public static void HdmaobjPreInstr_FirefleaBG3XScroll(ushort k)  // 0x88B0BC
    {
        sbyte v2;
        ushort v1;
        fx_layer_blending_config_c = (ushort)(fx_layer_blending_config_c & 0xFF00 | 0xC);
        if (time_is_frozen_flag == 0)
        {
            if (--fireflea_flashing_timer == 0)
            {
                fireflea_flashing_timer = Code(0x88B0D5, 6);
                if (Sign16(fireflea_darkness_level - 10))
                {
                    v1 = (ushort)(fireflea_flashing_index + 1);
                    if ((ushort)(fireflea_flashing_index + 1) >= 0xC)
                        v1 = 0;
                }
                else
                    v1 = 6;
                fireflea_flashing_index = v1;
            }
            v2 = (sbyte)((ushort)(kFirefleaDarknessShades[fireflea_darkness_level >> 1] + kFirefleaFlashingShades[fireflea_flashing_index]) >> 8);
            reg_COLDATA[1] = (byte)(v2 | 0x80);
            reg_COLDATA[2] = (byte)(v2 | 0x40);
            reg_COLDATA[0] = (byte)(v2 | 0x20);
        }
    }

    public static void HandleEarthquakeSoundEffect()  // 0x88B21D
    {
        short v1;
        if ((earthquake_sfx_timer & 0x8000) == 0 && (--earthquake_sfx_timer & 0x8000) != 0)
        {
            ushort v0 = earthquake_sfx_index;
            v1 = (short)g_word_88B256[earthquake_sfx_index >> 1];
            if (v1 < 0)
            {
                v0 = 0;
                v1 = (short)g_word_88B256[0];
            }
            QueueSfx2_Max6((ushort)v1);
            earthquake_sfx_timer = (ushort)(g_word_88B256[(v0 >> 1) + 1] + (v0 & 1) + (random_number & 3));
            earthquake_sfx_index = (ushort)(v0 + 4);
        }
    }

    public static void FxTypeFunc_2_Lava()  // 0x88B279
    {
        fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_LavaAcid);
        lava_acid_y_pos = fx_base_y_pos;
        SpawnHdmaObject(0x88, unk_88B289);
        SpawnHdmaObject(0x88, unk_88B291);
        SpawnBG3ScrollHdmaObject();
        SpawnAnimtiles(addr_kAnimtiles_Lava);
    }

    public static void FxTypeFunc_4_Acid()  // 0x88B2A1
    {
        fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_LavaAcid);
        lava_acid_y_pos = fx_base_y_pos;
        SpawnHdmaObject(0x88, unk_88B2B1);
        SpawnHdmaObject(0x88, unk_88B2B9);
        SpawnBG3ScrollHdmaObject();
        SpawnAnimtiles(addr_kAnimtiles_Acid);
    }

    public static void FxHandleTide()  // 0x88B2C9
    {
        ushort v2;
        ushort v5;
        if (*(short*)((byte*)Ptr(ref fx_y_vel) + 1) < 0)
        {
            fx_y_suboffset = 0;
            fx_y_offset = 0;
            int v0 = (byte)(tide_phase >> 8);
            ushort v1 = (ushort)(8 * kSinCosTable8bit_Sext[v0]);
            if ((kSinCosTable8bit_Sext[v0] & 0x1000) != 0)
                --fx_y_offset;
            *(ushort*)((byte*)Ptr(ref fx_y_suboffset) + 1) = v1;
            if ((kSinCosTable8bit_Sext[v0] & 0x8000) == 0)
                v2 = (ushort)(tide_phase + 288);
            else
                v2 = (ushort)(tide_phase + 192);
            tide_phase = v2;
        }
        else if ((*(ushort*)((byte*)Ptr(ref fx_y_vel) + 1) & 0x4000) != 0)
        {
            fx_y_suboffset = 0;
            fx_y_offset = 0;
            int v3 = (byte)(tide_phase >> 8);
            ushort v4 = (ushort)(32 * kSinCosTable8bit_Sext[v3]);
            if ((kSinCosTable8bit_Sext[v3] & 0x400) != 0)
                --fx_y_offset;
            *(ushort*)((byte*)Ptr(ref fx_y_suboffset) + 1) = v4;
            if ((kSinCosTable8bit_Sext[v3] & 0x8000) == 0)
                v5 = (ushort)(tide_phase + 224);
            else
                v5 = (ushort)(tide_phase + 128);
            tide_phase = v5;
        }
    }

    public static void FxRisingFunction_LavaAcid()  // 0x88B343
    {
        if (fx_y_vel != 0)
        {
            if ((fx_y_vel & 0x8000) != 0)
                goto end_1;
            if (fx_target_y_pos < fx_base_y_pos || fx_target_y_pos == fx_base_y_pos)
                return;
        LABEL_8:
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_LavaAcid_WaitToRise);
            return;
        end_1:
            ;
            if (fx_target_y_pos != fx_base_y_pos && fx_target_y_pos < fx_base_y_pos)
                goto LABEL_8;
        }
    }

    public static void FxRisingFunction_LavaAcid_WaitToRise()  // 0x88B367
    {
        HandleEarthquakeSoundEffect();
        earthquake_type = 21;
        earthquake_timer |= 0x20;
        if (--fx_timer == 0)
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_LavaAcid_Raising);
    }

    public static void FxRisingFunction_LavaAcid_Raising()  // 0x88B382
    {
        HandleEarthquakeSoundEffect();
        earthquake_type = 21;
        earthquake_timer |= 0x20;
        if ((RaiseOrLowerFx() & 1) != 0)
        {
            fx_y_vel = 0;
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_LavaAcid);
        }
    }

    public static byte* HdmaobjInstr_B3A9(ushort k, byte* hdp)  // 0x88B3A9
    {
        hdma_object_C[k >> 1] = 112;
        return hdp;
    }

    public static void CallFxRisingFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.FxRisingFunction_LavaAcid: FxRisingFunction_LavaAcid(); return;
            case Fn.FxRisingFunction_LavaAcid_WaitToRise: FxRisingFunction_LavaAcid_WaitToRise(); return;
            case Fn.FxRisingFunction_LavaAcid_Raising: FxRisingFunction_LavaAcid_Raising(); return;
            case Fn.FxRisingFunction_C428_WaterNormal: FxRisingFunction_C428_WaterNormal(); return;
            case Fn.FxRisingFunction_WaterWaitToRise: FxRisingFunction_WaterWaitToRise(); return;
            case Fn.FxRisingFunction_WaterRising: FxRisingFunction_WaterRising(); return;
            default: Unreachable(); break;
        }
    }

    public static void HdmaobjPreInstr_LavaAcidBG3YScroll(ushort k)  // 0x88B3B0
    {
        short v2 = 0;
        short v3 = 0;
        short v4 = 0;
        short v8 = 0;
        int v5 = 0;
        fx_layer_blending_config_c = fx_layer_blending_config_b;
        if (time_is_frozen_flag == 0)
        {
            CallFxRisingFunc((uint)(fx_rising_function_bank_88 | 0x880000));
            FxHandleTide();
            SetHiLo(Ptr(ref lava_acid_y_pos), Ptr(ref lava_acid_y_subpos), ((uint)fx_y_offset << 16 | fx_y_suboffset) + ((uint)fx_base_y_pos << 16 | fx_base_y_subpos));
            bg3_xpos = reg_BG1HOFS;
            *(ushort*)mother_brain_indirect_hdma = 0;
            bg3_ypos = 0;
            v2 = (short)(((uint)fx_y_offset << 16 | fx_y_suboffset) + ((uint)fx_base_y_pos << 16 | fx_base_y_subpos) >> 16);
            if (!(v2 >= 0))
                goto end_4;
            v3 = (short)(v2 - layer1_y_pos);
            if (!(v3 <= 0))
                goto end_3;
            v4 = (short)((v3 ^ 0x1F) & 0x1F | 0x100);
        LABEL_8:
            *(ushort*)&mother_brain_indirect_hdma[2] = (ushort)v4;
            if (fx_type == 2 && (lava_acid_y_pos & 0x8000) == 0)
            {
                v5 = (byte)hdma_object_index >> 1;
                if (hdma_object_C[v5]-- == 1)
                {
                    hdma_object_C[v5] = 112;
                    QueueSfx2_Max6(kLavaSoundEffects[random_number & 7]);
                }
            }
            random_number = swap16(random_number);
            if ((lava_acid_y_pos & 0x8000) != 0)
                goto end_2;
            v8 = (short)(lava_acid_y_pos - layer1_y_pos + 256);
            if (!(v8 < 0))
                goto end_1;
            v8 = 255;
        LABEL_17:
            hdma_object_table_pointers[(byte)hdma_object_index >> 1] = (ushort)(3 * ((v8 ^ 0x1FF) + 1 & 0x3FF) + 0xB62A);
            return;
        end_1:
            ;
            if ((ushort)v8 < 0x200)
                goto LABEL_17;
        end_2:
            ;
            v8 = 511;
            goto LABEL_17;
        end_3:
            ;
            if ((ushort)v3 < 0x100)
            {
                v4 = (byte)~v3;
                goto LABEL_8;
            }
        end_4:
            ;
            v4 = 0;
            goto LABEL_8;
        }
    }

    public static byte* HdmaobjInstr_SetFlagB_Copy(ushort k, byte* hdp)  // 0x88B4CE
    {
        hdma_object_B[k >> 1] = 1;
        return hdp;
    }

    public static void HdmaobjPreInstr_LavaAcidBG2YScroll(ushort k)  // 0x88B4D5
    {
        g_word_7E9C44 = reg_BG2VOFS;
        if (time_is_frozen_flag == 0 && (fx_liquid_options & 6) != 0)
        {
            if ((fx_liquid_options & 2) != 0)
                Handle_LavaAcidBG2YScroll_Func3(k);
            else
                Handle_LavaAcidBG2YScroll_Func2(k);
        }
        else
            Handle_LavaAcidBG2YScroll_Func1(k);
        hdma_object_table_pointers[(byte)hdma_object_index >> 1] = (ushort)(3 * (reg_BG2VOFS & 0xF) + 0xC0B1);
    }

    public static void Handle_LavaAcidBG2YScroll_Func1(ushort v0)  // 0x88B51D
    {
        WriteReg(*((byte*)hdma_object_bank_slot + v0) + 17153, 0x10);
        byte v1 = 30;
        ushort v2 = (ushort)(reg_BG2VOFS & 0x1FF);
        do
        {
            g_word_7E9C46[v1 >> 1] = v2;
            v1 -= 2;
        }
        while ((v1 & 0x80) == 0);
    }

    public static void Handle_LavaAcidBG2YScroll_Func2(ushort v0)  // 0x88B53B
    {
        WriteReg(*((byte*)hdma_object_bank_slot + v0) + 17153, 0xF);
        int v1 = v0 >> 1;
        if (hdma_object_B[v1]-- == 1)
        {
            hdma_object_B[v1] = 6;
            hdma_object_A[v1] = (ushort)(hdma_object_A[v1] - 2 & 0x1E);
        }
        byte v3 = *((byte*)hdma_object_A + v0);
        byte v4 = 30;
        int n = 15;
        do
        {
            g_word_7E9C46[v4 >> 1] = (ushort)(g_word_88B589[v3 >> 1] + reg_BG2HOFS & 0x1FF);
            v3 = (byte)(v3 - 2 & 0x1E);
            v4 = (byte)(v4 - 2 & 0x1E);
        }
        while (--n >= 0);
    }

    public static void Handle_LavaAcidBG2YScroll_Func3(ushort v0)  // 0x88B5A9
    {
        WriteReg(*((byte*)hdma_object_bank_slot + v0) + BBAD0, 0x10);
        int v1 = v0 >> 1;
        if (hdma_object_B[v1]-- == 1)
        {
            hdma_object_B[v1] = 4;
            hdma_object_A[v1] = (ushort)(hdma_object_A[v1] - 2 & 0x1E);
        }
        byte v3 = (byte)((byte)hdma_object_A[v1] + 2 * (reg_BG2VOFS & 0xF) & 0x1E);
        byte v4 = (byte)(2 * (reg_BG2VOFS & 0xF) + 30 & 0x1E);
        int n = 15;
        do
        {
            g_word_7E9C46[v4 >> 1] = (ushort)(g_word_88B60A[v3 >> 1] + reg_BG2VOFS & 0x1FF);
            v4 = (byte)(v4 - 2 & 0x1E);
            v3 = (byte)(v3 - 2 & 0x1E);
        }
        while (--n >= 0);
    }

    public static void FxTypeFunc_6_Water()  // 0x88C3FF
    {
        fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_C428_WaterNormal);
        fx_y_pos = fx_base_y_pos;
        SpawnHdmaObject(0x88, unk_88C40F);
        if ((fx_liquid_options & 2) != 0)
            SpawnHdmaObject(0x88, unk_88C41F);
        SpawnBG3ScrollHdmaObject();
    }

    public static void FxRisingFunction_C428_WaterNormal()  // 0x88C428
    {
        if (fx_y_vel != 0)
        {
            if ((fx_y_vel & 0x8000) != 0)
                goto end_1;
            if (fx_target_y_pos < fx_base_y_pos || fx_target_y_pos == fx_base_y_pos)
                return;
        LABEL_8:
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_WaterWaitToRise);
            return;
        end_1:
            ;
            if (fx_target_y_pos != fx_base_y_pos && fx_target_y_pos < fx_base_y_pos)
                goto LABEL_8;
        }
    }

    public static void FxRisingFunction_WaterWaitToRise()  // 0x88C44C
    {
        if (--fx_timer == 0)
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_WaterRising);
    }

    public static void FxRisingFunction_WaterRising()  // 0x88C458
    {
        if ((RaiseOrLowerFx() & 1) != 0)
        {
            fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_C428_WaterNormal);
            fx_y_vel = 0;
        }
    }

    public static byte* HdmaobjInstr_SetFlagB_Copy2(ushort k, byte* hdp)  // 0x88C467
    {
        hdma_object_B[k >> 1] = 1;
        return hdp;
    }

    public static void CallFxRisingFunction(uint ea)
    {
        switch (ea)
        {
            case Fn.FxRisingFunction_LavaAcid: FxRisingFunction_LavaAcid(); return;
            case Fn.FxRisingFunction_LavaAcid_WaitToRise: FxRisingFunction_LavaAcid_WaitToRise(); return;
            case Fn.FxRisingFunction_LavaAcid_Raising: FxRisingFunction_LavaAcid_Raising(); return;
            case Fn.FxRisingFunction_C428_WaterNormal: FxRisingFunction_C428_WaterNormal(); return;
            case Fn.FxRisingFunction_WaterWaitToRise: FxRisingFunction_WaterWaitToRise(); return;
            case Fn.FxRisingFunction_WaterRising: FxRisingFunction_WaterRising(); return;
            default: Unreachable(); break;
        }
    }

    public static void HdmaobjPreInstr_WaterBG3XScroll(ushort k)  // 0x88C48E
    {
        fx_layer_blending_config_c = fx_layer_blending_config_b;
        if (time_is_frozen_flag != 0)
            return;
        CallFxRisingFunction((uint)(fx_rising_function_bank_88 | 0x880000));
        FxHandleTide();
        SetHiLo(Ptr(ref fx_y_pos), Ptr(ref fx_y_subpos), ((uint)fx_y_offset << 16 | fx_y_suboffset) + ((uint)fx_base_y_pos << 16 | fx_base_y_subpos));
        short v3 = (short)(fx_y_pos - layer1_y_pos);
        if ((short)fx_y_pos < 0)
            bg3_ypos = 0;
        else if (v3 <= 0)
            bg3_ypos = (ushort)((v3 ^ 0x1F) & 0x1F | 0x100);
        else if ((ushort)v3 < 0x100)
            bg3_ypos = (byte)~v3;
        else
            bg3_ypos = 0;
        int v5 = k >> 1;
        ushort r20 = (ushort)(layer1_x_pos + (sbyte)(byte)(hdma_object_C[v5] >> 8));
        if (hdma_object_B[v5]-- == 1)
        {
            hdma_object_B[v5] = 10;
            hdma_object_A[v5] = (ushort)(hdma_object_A[v5] + 2 & 0x1E);
        }
        byte v7 = (byte)hdma_object_A[v5];
        for (int i = 30; (i & 0x80) == 0; i -= 2)
        {
            *(ushort*)&mother_brain_indirect_hdma[v7 + 4] = (ushort)(g_word_88C46E[i >> 1] + r20);
            v7 = (byte)(v7 - 2 & 0x1E);
        }
        if ((fx_liquid_options & 1) != 0)
            hdma_object_C[k >> 1] += 64;
        short v9 = (short)(fx_y_pos - layer1_y_pos + 256);
        if ((short)fx_y_pos < 0)
            v9 = 511;
        else if (v9 >= 0)
        {
            if ((ushort)v9 >= 0x200)
                v9 = 511;
        }
        else
            v9 = (short)(v9 & 0xF | 0x100);
        hdma_object_table_pointers[k >> 1] = (ushort)(3 * ((v9 ^ 0x1FF) + 1 & 0x3FF) + 0xC645);
    }

    public static byte* HdmaobjInstr_SetFlagB_Copy3(ushort k, byte* hdp)  // 0x88C582
    {
        hdma_object_B[k >> 1] = 1;
        return hdp;
    }

    public static void HdmaobjPreInstr_WaterBG2XScroll(ushort k)  // 0x88C589
    {
        g_word_7E9C44 = reg_BG2HOFS;
        if (time_is_frozen_flag != 0)
            HdmaobjPreInstr_WaterBG2XScroll_Func1(k);
        else if ((fx_liquid_options & 2) == 0)
        {
            hdma_object_channels_bitmask[(byte)k >> 1] = 0;
            HdmaobjPreInstr_WaterBG2XScroll_Func1(k);
        }
        else
            HdmaobjPreInstr_WaterBG2XScroll_Func2(k);
        short v1 = (short)(fx_y_pos - layer1_y_pos + 256);
        if ((short)fx_y_pos < 0)
            v1 = 511;
        else if (v1 >= 0)
        {
            if ((ushort)v1 >= 0x200)
                v1 = 511;
        }
        else
            v1 = (short)(fx_y_pos - layer1_y_pos & 0xF | 0x100);
        hdma_object_table_pointers[(byte)k >> 1] = (ushort)(3 * ((v1 ^ 0x1FF) & 0x3FF) + 0xCF46);
    }

    public static void HdmaobjPreInstr_WaterBG2XScroll_Func2(ushort k)  // 0x88C5E4
    {
        int v1 = (byte)k >> 1;
        if (hdma_object_B[v1]-- == 1)
        {
            hdma_object_B[v1] = 6;
            hdma_object_A[v1] = (ushort)(hdma_object_A[v1] + 2 & 0x1E);
        }
        byte v3 = (byte)((byte)hdma_object_A[v1] + 2 * (reg_BG2VOFS & 0xF) & 0x1E);
        byte v4 = (byte)(2 * (reg_BG2VOFS & 0xF) + 30 & 0x1E);
        int n = 15;
        do
        {
            g_word_7E9C46[(v4 >> 1) + 1] = (ushort)(g_word_88C46E[v3 >> 1] + reg_BG2HOFS);
            v4 = (byte)(v4 - 2 & 0x1E);
            v3 = (byte)(v3 - 2 & 0x1E);
        }
        while (--n >= 0);
    }

    public static void HdmaobjPreInstr_WaterBG2XScroll_Func1(ushort k)  // 0x88C636
    {
        byte v1 = 30;
        ushort v2 = reg_BG2HOFS;
        do
        {
            g_word_7E9C46[(v1 >> 1) + 1] = v2;
            v1 -= 2;
        }
        while ((v1 & 0x80) == 0);
    }

    private static readonly SpawnHdmaObject_Args* unk_88D869 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x43, field_1 = 0x11, addr = 0xd8d0 }], 1);
    public static void SpawnBG3ScrollHdmaObject()  // 0x88D865
    {
        SpawnHdmaObjectToSlot0xA(0x88, unk_88D869);
    }

    private static readonly SpawnHdmaObject_Args* unk_88D8E2 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x05, addr = 0xd906 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88D8EA = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x2c, addr = 0xd91d }], 1);
    public static void FxTypeFunc_28_CeresRidley()  // 0x88D8DE
    {
        SpawnHdmaObject(0x88, unk_88D8E2);
        SpawnHdmaObject(0x88, unk_88D8EA);
    }

    public static void sub_88D916()  // 0x88D916
    {
        hdma_data_table_in_ceres = 9;
    }

    private static readonly SpawnHdmaObject_Args* unk_88D92C = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x05, addr = 0xd939 }], 1);
    public static void FxTypeFunc_CeresElevator()  // 0x88D928
    {
        SpawnHdmaObject(0x88, unk_88D92C);
    }

    public static byte* HdmaobjInstr_SetVideoMode1(ushort k, byte* hdp)  // 0x88D949
    {
        hdma_data_table_in_ceres = 9;
        return hdp;
    }

    private static readonly SpawnHdmaObject_Args* unk_88D95C = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x43, field_1 = 0x11, addr = 0xd96c }], 1);
    public static void FxTypeFunc_A_Rain()  // 0x88D950
    {
        gameplay_BG3SC = 92;
        SpawnHdmaObject(0x88, unk_88D95C);
        SpawnBG3ScrollHdmaObject();
        SpawnAnimtiles(addr_kAnimtiles_Rain);
    }

    public static byte* HdmaobjInstr_1938_RandomNumber(ushort k, byte* hdp)  // 0x88D981
    {
        hdma_object_D[k >> 1] = g_word_88D992[(ushort)(random_number >> 1 & 6) >> 1];
        return hdp;
    }

    public static void HdmaobjPreInstr_RainBg3Scroll(ushort k)  // 0x88D9A1
    {
        gameplay_BG3SC = 92;
        fx_layer_blending_config_c = fx_layer_blending_config_b;
        if (time_is_frozen_flag == 0)
        {
            int v1 = (byte)k >> 1;
            bg3_ypos = (ushort)(hdma_object_E[v1] - layer1_y_pos + (sbyte)(byte)(hdma_object_A[v1] >> 8));
            hdma_object_A[v1] -= 1536;
            hdma_object_E[v1] = layer1_y_pos;
            bg3_xpos = (ushort)(hdma_object_F[v1] - layer1_x_pos + (sbyte)(byte)(hdma_object_B[v1] >> 8));
            hdma_object_B[v1] += hdma_object_D[v1];
            hdma_object_F[v1] = layer1_x_pos;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88DA1D = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xda2d }], 1);
    public static void FxTypeFunc_8_Spores()  // 0x88DA11
    {
        gameplay_BG3SC = 92;
        SpawnHdmaObject(0x88, unk_88DA1D);
        SpawnBG3ScrollHdmaObject();
        SpawnAnimtiles(addr_kAnimtiles_Spores);
    }

    public static void HdmaobjPreInstr_SporesBG3Xscroll(ushort k)  // 0x88DA47
    {
        gameplay_BG3SC = 92;
        fx_layer_blending_config_c = fx_layer_blending_config_b;
        if (time_is_frozen_flag == 0)
        {
            int v1 = (byte)k >> 1;
            bg3_ypos = (ushort)(layer1_y_pos + (sbyte)(byte)(hdma_object_C[v1] >> 8));
            ushort v3 = (ushort)(hdma_object_C[v1] - 64);
            hdma_object_C[v1] = v3;
            bg3_xpos = (ushort)(layer1_x_pos + (sbyte)(byte)(hdma_object_D[v1] >> 8));
            hdma_object_D[v1] = hdma_object_D[v1];
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88DB14 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x43, field_1 = 0x11, addr = 0xdb19 }], 1);
    public static void FxTypeFunc_C()  // 0x88DB08
    {
        gameplay_BG3SC = 92;
        SpawnHdmaObject(0x88, unk_88DB14);
    }

    public static void HdmaobjPreInstr_FogBG3Scroll(ushort k)  // 0x88DB36
    {
        gameplay_BG3SC = 92;
        fx_layer_blending_config_c = fx_layer_blending_config_b;
        if (time_is_frozen_flag == 0)
        {
            int v1 = (byte)k >> 1;
            bg3_ypos = (ushort)(layer1_y_pos + (sbyte)(byte)(hdma_object_A[v1] >> 8));
            hdma_object_A[v1] -= 64;
            bg3_xpos = (ushort)(layer1_x_pos + (sbyte)(byte)(hdma_object_B[v1] >> 8));
            hdma_object_B[v1] += 80;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88DBBA = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xd856 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88DBC2 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x10, addr = 0xdcfa }], 1);
    public static void FxTypeFunc_26_TourianEntranceStatue()  // 0x88DB8A
    {
        if ((CheckEventHappened(0xA) & 1) != 0)
        {
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x06, field_1 = 0x0c, field_2 = 0xb777 });
            *(ushort*)scrolls = 514;
        }
        reg_BG2SC = 74;
        fx_rising_function_bank_88 = Low(Fn.FxRisingFunction_C428_WaterNormal);
        fx_y_pos = fx_base_y_pos;
        SpawnHdmaObject(0x88, unk_88DBBA);
        SpawnHdmaObject(0x88, unk_88DBC2);
        SpawnBG3ScrollHdmaObject();
    }

    public static void sub_88DBCB(ushort k)  // 0x88DBCB
    {
        *(ushort*)&hdma_window_1_left_pos[0].field_0 = (ushort)(layer1_y_pos + hdma_object_B[k >> 1]);
    }

    public static void HdmaobjPreInstr_CheckLotsOfEventsHappened(ushort v0)  // 0x88DBD7
    {
        if ((CheckEventHappened(6) & 1) != 0)
            if ((CheckEventHappened(7) & 1) != 0)
                if ((CheckEventHappened(8) & 1) != 0)
                    if ((CheckEventHappened(9) & 1) != 0)
                    {
                        tourian_entrance_statue_animstate |= 0x10;
                        if ((tourian_entrance_statue_animstate & 0x8000) == 0)
                        {
                            hdma_object_C[v0 >> 1] = 300;
                            v0 = hdma_object_index;
                            int v1 = hdma_object_index >> 1;
                            hdma_object_instruction_timers[v1] = 1;
                            hdma_object_instruction_list_pointers[v1] += 2;
                        }
                    }
        sub_88DBCB(v0);
    }

    public static void HdmaobjPreInstr_DC23(ushort k)  // 0x88DC23
    {
        ushort v0 = k;
        HandleEarthquakeSoundEffect();
        earthquake_type = 13;
        earthquake_timer |= 0x20;
        int v1 = (byte)v0 >> 1;
        if ((--hdma_object_C[v1] & 0x8000) != 0)
        {
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueDustClouds, 0);
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueDustClouds, 0);
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueDustClouds, 0);
            SpawnEprojWithRoomGfx(addr_kEproj_TourianStatueDustClouds, 0);
            hdma_object_instruction_timers[v1] = 1;
            hdma_object_instruction_list_pointers[v1] += 2;
        }
        sub_88DBCB(v0);
    }

    public static void HdmaobjPreInstr_DC69(ushort k)  // 0x88DC69
    {
        HandleEarthquakeSoundEffect();
        earthquake_type = 13;
        earthquake_timer |= 0x20;
        if (time_is_frozen_flag == 0)
        {
            int v1 = k >> 1;
            AddToHiLo(&hdma_object_B[v1], &hdma_object_A[v1], 0xffffc000u);
            if (hdma_object_B[v1] == 0xFF10)
            {
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x06, field_1 = 0x0c, field_2 = 0xb773 });
                SetEventHappened(0xA);
                hdma_object_instruction_timers[v1] = 1;
                hdma_object_instruction_list_pointers[v1] += 2;
            }
            sub_88DBCB(k);
        }
    }

    public static void HdmaobjPreInstr_DCBA(ushort v0)  // 0x88DCBA
    {
        tourian_entrance_statue_finished = 0x8000;
        *(ushort*)scrolls = 514;
        sub_88DBCB(v0);
    }

    public static byte* HdmaobjInstr_GotoIfEventHappened(ushort k, byte* hdp)  // 0x88DCCB
    {
        int v2 = k >> 1;
        hdma_object_C[v2] = 0;
        hdma_object_A[v2] = 0;
        if (CheckEventHappened(0xA) != 0)
        {
            hdma_object_B[v2] = 0xff10;
            *(ushort*)&hdma_window_1_left_pos[0].field_0 = 0xff10;
            return (byte*)(nuint)(Word(hdp));
        }
        else
        {
            hdma_object_B[v2] = 0;
            *(ushort*)&hdma_window_1_left_pos[0].field_0 = 0;
            *(ushort*)scrolls = 1;
            return hdp + 2;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88DD36 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x02, field_1 = 0x32, addr = 0xdd4a }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88DD3E = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x32, addr = 0xdd62 }], 1);
    public static void SpawnBombTorizoHaze()  // 0x88DD32
    {
        SpawnHdmaObject(0x88, unk_88DD36);
        SpawnHdmaObject(0x88, unk_88DD3E);
    }

    public static void HdmaobjPreInstr_BombTorizoHazeColorMathBgColor(ushort k)  // 0x88DD43
    {
        fx_layer_blending_config_c = 44;
    }

    private static readonly SpawnHdmaObject_Args* unk_88DDD4 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x32, addr = 0xded3 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88DDDD = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x40, field_1 = 0x32, addr = 0xdeeb }], 1);
    public static void FxTypeFunc_2C_Haze()  // 0x88DDC7
    {
        if ((CheckBossBitForCurArea(1) & 1) != 0)
            SpawnHdmaObject(0x88, unk_88DDDD);
        else
            SpawnHdmaObject(0x88, unk_88DDD4);
    }

    public static void HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyAlive(ushort k)  // 0x88DE10
    {
        sub_88DE18(k, Code(0x88DE10, 0x80));
    }

    public static void HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyDead(ushort k)  // 0x88DE15
    {
        sub_88DE18(k, Code(0x88DE15, 0x20));
    }

    public static void sub_88DE18(ushort k, ushort a)  // 0x88DE18
    {
        int v2 = (byte)k >> 1;
        hdma_object_B[v2] = a;
        hdma_object_A[v2] = 0;
        if (door_transition_function == Low(Fn.DoorTransition_FadeInScreenAndFinish))
        {
            hdma_object_pre_instructions[v2] = Low(Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadingIn);
            HdmaobjPreInstr_HazeColorMathSubscreen_FadingIn(k);
        }
    }

    public static void HdmaobjPreInstr_HazeColorMathSubscreen_FadingIn(ushort k)  // 0x88DE2D
    {
        sbyte v1;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        fx_layer_blending_config_c = 44;
        if (hdma_object_A[(byte)k >> 1] == 16)
            hdma_object_pre_instructions[(byte)k >> 1] = Low(Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadedIn);
        else
        {
            byte v3 = (byte)k;
            byte r20 = *((byte*)hdma_object_B + (byte)k);
            v1 = (sbyte)*((byte*)hdma_object_A + (byte)k);
            for (int i = 15; i >= 0; --i)
            {
                byte r18 = (byte)v1;
                *((byte*)hdma_table_2 + (byte)i) = (byte)(r20 | v1);
                v1 = (sbyte)(r18 - 1);
                if ((sbyte)(r18 - 1) < 0)
                    v1 = 0;
            }
            ++hdma_object_A[v3 >> 1];
        }
    }

    public static void HdmaobjPreInstr_HazeColorMathSubscreen_FadedIn(ushort k)  // 0x88DE74
    {
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        fx_layer_blending_config_c = 44;
        if (door_transition_function == Low(Fn.DoorTransitionFunction_FadeOutScreen))
            hdma_object_pre_instructions[(byte)k >> 1] = Low(Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadingOut);
    }

    public static void HdmaobjPreInstr_HazeColorMathSubscreen_FadingOut(ushort k)  // 0x88DE96
    {
        sbyte v1;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        fx_layer_blending_config_c = 44;
        if (hdma_object_A[(byte)k >> 1] != 0)
        {
            byte v3 = (byte)k;
            byte r20 = *((byte*)hdma_object_B + (byte)k);
            v1 = (sbyte)*((byte*)hdma_object_A + (byte)k);
            for (int i = 15; i >= 0; --i)
            {
                byte r18 = (byte)v1;
                *((byte*)hdma_table_2 + (byte)i) = (byte)(r20 | v1);
                v1 = (sbyte)(r18 - 1);
                if ((sbyte)(r18 - 1) < 0)
                    v1 = 0;
            }
            --hdma_object_A[v3 >> 1];
        }
    }

    public static void sub_88DF34()  // 0x88DF34
    {
        SpawnHdmaObject(0x88, unk_88DF38);
    }

    public static void HdmaobjPreInstr_DF94(ushort v0)  // 0x88DF94
    {
        short v1;
        if ((enemy_data[0].properties & 0x200) == 0 && (short)(enemy_data[0].x_pos - layer1_x_pos + 64) >= 0 && Sign16(enemy_data[0].x_pos - layer1_x_pos - 320) && (short)(enemy_data[0].y_pos - layer1_y_pos + 16) >= 0 && After(v1 = (short)(enemy_data[0].y_pos - layer1_y_pos), Sign16(enemy_data[0].y_pos - layer1_y_pos - 304)))
        {
            if (Sign16(v1 - 40))
            {
                int v2 = v0 >> 1;
                hdma_object_instruction_timers[v2] = 1;
                hdma_object_instruction_list_pointers[v2] = addr_word_88DF6B;
            }
            else
            {
                int v4 = v0 >> 1;
                hdma_object_instruction_timers[v4] = 1;
                if (Sign16(v1 - 192))
                    hdma_object_instruction_list_pointers[v4] = addr_word_88DF5F;
                else
                    hdma_object_instruction_list_pointers[v4] = addr_word_88DF65;
            }
        }
        else
        {
            int v3 = v0 >> 1;
            hdma_object_instruction_timers[v3] = 1;
            hdma_object_instruction_list_pointers[v3] = addr_word_88DF71;
        }
    }

    public static void HdmaobjPreInstr_VariaSuitPickup(ushort k)
    {
        if ((off_88E04E[Within(substate, off_88E04E.Length)]() & 1) != 0)
        {
            reg_COLDATA[0] = suit_pickup_color_math_R;
            reg_COLDATA[1] = suit_pickup_color_math_G;
            reg_COLDATA[2] = suit_pickup_color_math_B;
            fx_layer_blending_config_c = 18;
        }
    }

    public static void HdmaobjPreInstr_GravitySuitPickup(ushort k)
    {
        if ((off_88E084[Within(substate, off_88E084.Length)]() & 1) != 0)
        {
            reg_COLDATA[0] = suit_pickup_color_math_R;
            reg_COLDATA[1] = suit_pickup_color_math_G;
            reg_COLDATA[2] = suit_pickup_color_math_B;
            fx_layer_blending_config_c = 18;
        }
    }

    public static byte VariaSuitPickup_0_LightBeamAppears()  // 0x88E092
    {
        short v0;
        short v3;
        suit_pickup_light_beam_pos += 8;
        v0 = (short)suit_pickup_light_beam_pos;
        ushort v1 = 0;
        do
        {
            hdma_table_1[v1 >> 1] = g_word_88E0D5;
            v1 += 2;
            --v0;
        }
        while (v0 > 0);
        ushort v2 = 510;
        v3 = (short)suit_pickup_light_beam_pos;
        do
        {
            hdma_table_1[v2 >> 1] = g_word_88E0D5;
            v2 -= 2;
            --v3;
        }
        while (v3 > 0);
        if (!Sign16(suit_pickup_light_beam_pos - 128))
        {
            ++substate;
            suit_pickup_light_beam_pos = 30840;
        }
        return 1;
    }

    public static byte VariaSuitPickup_1()  // 0x88E0D7
    {
        Lo(ref suit_pickup_light_beam_pos) = (byte)(suit_pickup_light_beam_pos - (byte)(suit_pickup_light_beam_widening_speed >> 8));
        Hi(ref suit_pickup_light_beam_pos) += (byte)(suit_pickup_light_beam_widening_speed >> 8);
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = suit_pickup_light_beam_pos;
        if (Sign16((byte)suit_pickup_light_beam_pos - 97))
        {
            ++substate;
            suit_pickup_light_beam_pos = 0x846C;
        }
        return 1;
    }

    public static byte VariaSuitPickup_2_LightBeamWidens()  // 0x88E113
    {
        sbyte v1;
        short v2;
        sbyte v4;
        sbyte v6;
        sbyte v8;
        sbyte v10;
        AdvanceSuitPickupColorMathSubscreenToWhite();
        bool v0 = (sbyte)(suit_pickup_light_beam_pos - (byte)(suit_pickup_light_beam_widening_speed >> 8)) < 0;
        Lo(ref suit_pickup_light_beam_pos) = (byte)(suit_pickup_light_beam_pos - (byte)(suit_pickup_light_beam_widening_speed >> 8));
        if ((byte)suit_pickup_light_beam_pos == 0 || v0)
            suit_pickup_light_beam_pos = 0xff00;
        else
        {
            v1 = (sbyte)((byte)(suit_pickup_light_beam_widening_speed >> 8) + (byte)(suit_pickup_light_beam_pos >> 8));
            if (__CFADD__uint8((byte)(suit_pickup_light_beam_widening_speed >> 8), (byte)(suit_pickup_light_beam_pos >> 8)))
                v1 = -1;
            Hi(ref suit_pickup_light_beam_pos) = (byte)v1;
        }
        v2 = 0;
        ushort v3 = 0;
        do
        {
            v4 = (sbyte)(suit_pickup_light_beam_pos - g_byte_88E3C9[v3]);
            if (v4 < 0)
                v4 = 0;
            *((byte*)hdma_table_1 + (ushort)v2) = (byte)v4;
            ushort v5 = (ushort)(v2 + 1);
            v6 = (sbyte)(g_byte_88E3C9[v3] + (byte)(suit_pickup_light_beam_pos >> 8));
            if (__CFADD__uint8(g_byte_88E3C9[v3], (byte)(suit_pickup_light_beam_pos >> 8)))
                v6 = -1;
            *((byte*)hdma_table_1 + v5) = (byte)v6;
            v2 = (short)(v5 + 1);
            ++v3;
        }
        while (v2 < 0x100);
        ushort v7 = (ushort)(v3 - 1);
        do
        {
            v8 = (sbyte)(suit_pickup_light_beam_pos - g_byte_88E3C9[v7]);
            if (v8 < 0)
                v8 = 0;
            *((byte*)hdma_table_1 + (ushort)v2) = (byte)v8;
            ushort v9 = (ushort)(v2 + 1);
            v10 = (sbyte)(g_byte_88E3C9[v7] + (byte)(suit_pickup_light_beam_pos >> 8));
            if (__CFADD__uint8(g_byte_88E3C9[v7], (byte)(suit_pickup_light_beam_pos >> 8)))
                v10 = -1;
            *((byte*)hdma_table_1 + v9) = (byte)v10;
            v2 = (short)(v9 + 1);
            --v7;
        }
        while (v2 < 0x200);
        suit_pickup_light_beam_widening_speed += 96;
        if (suit_pickup_light_beam_pos == 0xFF00)
        {
            ++substate;
            suit_pickup_light_beam_widening_speed >>= 1;
            suit_pickup_light_beam_pos = 0;
        }
        return 1;
    }

    public static byte VariaSuitPickup_4_LightBeamShrinks()  // 0x88E1BA
    {
        if (suit_pickup_palette_transition_color != 0)
            AdvanceSuitPickupColorMathToBlue();
        else
            AdvanceSuitPickupColorMathToOrange();
        suit_pickup_light_beam_pos += (ushort)((suit_pickup_light_beam_widening_speed & 0xFF00) >> 8);
        short v0 = (short)suit_pickup_light_beam_pos;
        ushort v1 = 0;
        do
        {
            hdma_table_1[v1 >> 1] = 255;
            v1 += 2;
            --v0;
        }
        while (v0 > 0);
        ushort v2 = 510;
        short v3 = (short)(suit_pickup_light_beam_pos - 1);
        do
        {
            hdma_table_1[v2 >> 1] = 255;
            v2 -= 2;
            --v3;
        }
        while (v3 > 0);
        suit_pickup_light_beam_widening_speed -= 32;
        if (Sign16(suit_pickup_light_beam_widening_speed - 256))
            suit_pickup_light_beam_widening_speed = 256;
        if (!Sign16(suit_pickup_light_beam_pos - 128))
        {
            ++substate;
            suit_pickup_light_beam_pos = 0xf8ff;
        }
        return 1;
    }

    public static byte VariaSuitPickup_5_LightBeamDissipates()  // 0x88E22B
    {
        Lo(ref suit_pickup_light_beam_pos) = (byte)(suit_pickup_light_beam_pos + 8);
        Hi(ref suit_pickup_light_beam_pos) -= 8;
        hdma_table_1[128] = suit_pickup_light_beam_pos;
        if (!Sign16((byte)suit_pickup_light_beam_pos - 112))
            ++substate;
        return 1;
    }

    public static byte VariaSuitPickup_6()  // 0x88E258
    {
        QueueMusic_Delayed8(3);
        return GravitySuitPickup_6();
    }

    public static byte GravitySuitPickup_6()  // 0x88E25F
    {
        reg_COLDATA[2] = 0x80;
        reg_COLDATA[1] = 64;
        reg_COLDATA[0] = 32;
        mov24(Ptr(ref hdma_ptr_1), 0x980001);
        *(ushort*)((byte*)Ptr(ref demo_num_input_frames) + 1) = 0;
        demo_input_prev = 0;
        demo_input_prev_new = 0;
        demo_backup_prev_controller_input = 0;
        hdma_table_1[0] = 255;
        substate = 0;
        suit_pickup_light_beam_pos = 0;
        *(ushort*)Ptr(ref suit_pickup_color_math_R) = 0;
        *(ushort*)Ptr(ref suit_pickup_color_math_B) = 0;
        int v0 = hdma_object_index >> 1;
        hdma_object_instruction_list_pointers[v0] += 2;
        hdma_object_instruction_timers[v0] = 1;
        CallSomeSamusCode(0xB);
        return 0;
    }

    public static byte AdvanceSuitPickupColorMathSubscreenToWhite()  // 0x88E2B4
    {
        if (suit_pickup_color_math_R != 63)
        {
            suit_pickup_color_math_R += 2;
            if (!Sign8(suit_pickup_color_math_R - 64))
                suit_pickup_color_math_R = 63;
        }
        if (suit_pickup_color_math_G != 95)
        {
            suit_pickup_color_math_G += 2;
            if (!Sign8(suit_pickup_color_math_G - 96))
                suit_pickup_color_math_G = 95;
        }
        if (suit_pickup_color_math_B != 0x9F)
        {
            suit_pickup_color_math_B += 2;
            if (!Sign8(suit_pickup_color_math_B + 96))
                suit_pickup_color_math_B = 159;
        }
        return 1;
    }

    public static byte AdvanceSuitPickupColorMathToOrange()  // 0x88E2F9
    {
        if (suit_pickup_color_math_R != 63)
            --suit_pickup_color_math_R;
        if (suit_pickup_color_math_G != 77)
            --suit_pickup_color_math_G;
        if (suit_pickup_color_math_B != 0x83)
            --suit_pickup_color_math_B;
        return 1;
    }

    public static byte VariaSuitPickup_3()  // 0x88E320
    {
        equipped_items |= 1;
        collected_items |= 1;
        samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        Samus_LoadSuitPalette();
        ++substate;
        return 1;
    }

    public static byte GravitySuitPickup_3()  // 0x88E361
    {
        equipped_items |= 0x20;
        collected_items |= 0x20;
        samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        Samus_LoadSuitPalette();
        ++substate;
        return 1;
    }

    public static byte AdvanceSuitPickupColorMathToBlue()  // 0x88E3A2
    {
        if (suit_pickup_color_math_R != 48)
            --suit_pickup_color_math_R;
        if (suit_pickup_color_math_G != 73)
            --suit_pickup_color_math_G;
        if (suit_pickup_color_math_B != 0x90)
            --suit_pickup_color_math_B;
        return 1;
    }

    public static void HdmaobjPreInstr_E449(ushort k)  // 0x88E449
    {
        if ((phantom_related_layer_flag & 0x4000) != 0)
            fx_layer_blending_config_c = 26;
        else if ((byte)enemy_data[3].parameter_1 != 0)
        {
            if ((byte)enemy_data[3].parameter_1 == 0xFF)
            {
                fx_layer_blending_config_c = 4;
                int v0 = hdma_object_index >> 1;
                hdma_object_instruction_list_pointers[v0] += 2;
                hdma_object_instruction_timers[v0] = 1;
            }
        }
        else
            fx_layer_blending_config_c = 4;
    }

    public static void sub_88E487(ushort v0, ushort r22)  // 0x88E487
    {
        enemy_data[2].parameter_1 = v0;
        enemy_data[3].ai_var_D = 0;
        enemy_data[3].ai_var_E = 0;
        enemy_data[3].ai_preinstr = r22;
        SpawnHdmaObject(0x88, unk_88E4A0);
    }

    public static byte* HdmaobjInstr_E4BD(ushort k, byte* hdp)  // 0x88E4BD
    {
        uint v2;
        uint v3;
        uint v4;
        uint v5;
        enemy_data[1].parameter_1 = enemy_data[2].parameter_1;
        if ((enemy_data[2].parameter_1 & 1) != 0)
        {
            kraid_unk9000 = 192;
            g_word_7E9006 = 192;
            v4 = 12620032;
            *(ushort*)((byte*)Ptr(ref g_word_7E9002) + 1) = (ushort)(v4 >> 16);
            *(ushort*)((byte*)Ptr(ref kraid_unk9000) + 1) = (ushort)v4;
            g_word_7E9004 = 0x9180;
            v5 = 12620032;
            *(ushort*)((byte*)Ptr(ref g_word_7E9008) + 1) = (ushort)(v5 >> 16);
            *(ushort*)((byte*)Ptr(ref g_word_7E9006) + 1) = (ushort)v5;
            g_word_7E900A = addr_loc_889180;
            g_word_7E900C = 0;
        }
        else
        {
            kraid_unk9000 = 160;
            g_word_7E9006 = 160;
            g_word_7E900C = 160;
            g_word_7E900F = 160;
            g_word_7E9012 = 160;
            g_word_7E9015 = 160;
            v2 = 10522880;
            *(ushort*)((byte*)Ptr(ref g_word_7E9002) + 1) = (ushort)(v2 >> 16);
            *(ushort*)((byte*)Ptr(ref kraid_unk9000) + 1) = (ushort)v2;
            v3 = 10522880;
            *(ushort*)((byte*)Ptr(ref g_word_7E9008) + 1) = (ushort)(v3 >> 16);
            *(ushort*)((byte*)Ptr(ref g_word_7E9006) + 1) = (ushort)v3;
            *(ushort*)((byte*)Ptr(ref g_word_7E900C) + 1) = 0x9100;
            *(ushort*)((byte*)Ptr(ref g_word_7E9012) + 1) = 0x9100;
            g_word_7E9004 = 0x9140;
            g_word_7E900A = 0x9140;
            *(ushort*)((byte*)Ptr(ref g_word_7E900F) + 1) = 0x9140;
            *(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1) = 0x9140;
            g_word_7E9018 = 0;
        }
        int v6 = k >> 1;
        hdma_object_A[v6] = 0xfffe;
        hdma_object_B[v6] = 1;
        hdma_object_C[v6] = 0;
        hdma_object_D[v6] = 0;
        return hdp;
    }

    public static void HdmaobjPreInstr_E567(ushort v0)  // 0x88E567
    {
        short v7;
        ushort j;
        ushort v8;
        ushort r28;
        ushort r30;
        if (enemy_data[1].parameter_1 != 0)
        {
            if ((enemy_data[1].parameter_1 & 1) != 0)
            {
                r28 = 4;
                r30 = 128;
            }
            else
            {
                r28 = 8;
                r30 = 64;
            }
            int v2 = v0 >> 1;
            if (hdma_object_B[v2]-- == 1)
            {
                hdma_object_B[v2] = 1;
                hdma_object_A[v2] = (ushort)(2 * enemy_data[3].ai_preinstr + hdma_object_A[v2] & 0x1FF);
            }
            ushort r20 = hdma_object_A[v2];
            ushort v4 = 0;
            do
            {
                ushort v11 = v4;
                ushort v5 = r20;
                int v6 = r20 >> 1;
                v7 = kSinCosTable8bit_Sext[v6 + 64];
                if (v7 < 0)
                {
                    ushort r18 = (ushort)-v7;
                    ushort r22 = (ushort)(Mult8x8((byte)-(sbyte)v7, (byte)enemy_data[3].ai_var_D) >> 8);
                    r22 += Mult8x8((byte)(r18 >> 8), (byte)enemy_data[3].ai_var_D);
                    ushort r24 = Mult8x8((byte)r18, (byte)(enemy_data[3].ai_var_D >> 8));
                    byte mult = (byte)Mult8x8((byte)(r18 >> 8), (byte)(enemy_data[3].ai_var_D >> 8));
                    r22 += r24;
                    r18 = (ushort)((r22 + (mult << 8) & 0xFF00) >> 8);
                    r20 = (ushort)(r28 + v5 & 0x1FF);
                    v8 = v11;
                    *(ushort*)((byte*)Ptr(ref g_word_7E9100) + v11) = (ushort)(reg_BG2HOFS - r18);
                }
                else
                {
                    ushort r18 = (ushort)kSinCosTable8bit_Sext[v6 + 64];
                    ushort r22 = (ushort)(Mult8x8((byte)v7, (byte)enemy_data[3].ai_var_D) >> 8);
                    r22 += Mult8x8((byte)(r18 >> 8), (byte)enemy_data[3].ai_var_D);
                    ushort r24 = Mult8x8((byte)r18, (byte)(enemy_data[3].ai_var_D >> 8));
                    byte mult = (byte)Mult8x8((byte)(r18 >> 8), (byte)(enemy_data[3].ai_var_D >> 8));
                    r22 += r24;
                    r18 = (ushort)((r22 + (mult << 8) & 0xFF00) >> 8);
                    r20 = (ushort)(r28 + v5 & 0x1FF);
                    v8 = v11;
                    *(ushort*)((byte*)Ptr(ref g_word_7E9100) + v11) = (ushort)(r18 + reg_BG2HOFS);
                }
                v4 = (ushort)(v8 + 2);
            }
            while ((short)(v4 - r30) < 0);
            if ((enemy_data[1].parameter_1 & 1) != 0)
            {
                for (int i = 126; i >= 0; i -= 2)
                    *(ushort*)((byte*)Ptr(ref g_word_7E9180) + i) = (ushort)(reg_BG2HOFS + reg_BG2HOFS - *(ushort*)((byte*)Ptr(ref g_word_7E9100) + i));
            }
            else
                for (j = 62; (j & 0x8000) == 0; j -= 2)
                    *(ushort*)((byte*)Ptr(ref g_word_7E9140) + j) = (ushort)(reg_BG2HOFS + reg_BG2HOFS - *(ushort*)((byte*)Ptr(ref g_word_7E9100) + j));
        }
        else
        {
            int v1 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v1] += 2;
            hdma_object_instruction_timers[v1] = 1;
        }
    }

    public static ushort MotherBrainRisingHdmaObject()  // 0x88E71E
    {
        return SpawnHdmaObject(0x88, unk_88E722);
    }

    public static ushort SpawnMotherBrainRainbowBeamHdma()  // 0x88E748
    {
        return SpawnHdmaObject(0x88, unk_88E74C);
    }

    public static void InitializeRainbowBeam()  // 0x88E767
    {
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 71;
        reg_COLDATA[2] = 0x8f;
        fx_layer_blending_config_c = 36;
        mother_brain_indirect_hdma[0] = 100;
        *(ushort*)&mother_brain_indirect_hdma[1] = 0x9d00;
        *(ushort*)&mother_brain_indirect_hdma[3] = 0;
        hdma_table_2[0] = 0;
        hdma_table_2[1] = 0x8020;
        hdma_table_2[2] = 0;
        MotherBrain_CalculateRainbowBeamHdma();
    }

    public static void HdmaobjPreInstr_E7BC(ushort k)  // 0x88E7BC
    {
        if (game_state == 19)
            hdma_object_channels_bitmask[hdma_object_index >> 1] = 0;
        else
        {
            fx_layer_blending_config_c = 36;
            if (game_state != 27)
            {
                MotherBrain_CalculateRainbowBeamHdma();
                sub_88E7ED();
            }
        }
    }

    public static void sub_88E7ED()  // 0x88E7ED
    {
        ushort v0 = g_word_88E833[hdma_object_A[0] >> 1];
        if ((v0 & 0x8000) == 0)
        {
            ++hdma_object_A[0];
            ++hdma_object_A[0];
            ++hdma_object_A[0];
            ++hdma_object_A[0];
        }
        else
        {
            hdma_object_A[0] = 0;
            v0 = g_word_88E833[0];
        }
        reg_COLDATA[0] = (byte)(v0 & 0x1F | 0x20);
        reg_COLDATA[1] = (byte)(v0 >> 5 & 0x1F | 0x40);
        reg_COLDATA[2] = (byte)((ushort)(v0 >> 2) >> 8 & 0x1F | 0x80);
    }

    private static readonly SpawnHdmaObject_Args* unk_88E8E4 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x41, field_1 = 0x26, addr = 0xe8ec }], 1);
    public static void SpawnMorphBallEyeBeamHdma()  // 0x88E8D9
    {
        SpawnHdmaObject(0x88, unk_88E8E4);
    }

    public static byte* HdmaobjInstr_InitMorphBallEyeBeamHdma(ushort k, byte* hdp)  // 0x88E917
    {
        uint v2;
        uint v3;
        *((byte*)hdma_object_A + k) = 48;
        reg_COLDATA[0] = 48;
        *((byte*)hdma_object_A + k + 1) = 80;
        reg_COLDATA[1] = 80;
        *((byte*)hdma_object_B + k) = 0x80;
        reg_COLDATA[2] = 0x80;
        fx_layer_blending_config_c = 16;
        kraid_unk9000 = 228;
        v2 = 14979328;
        *(ushort*)((byte*)Ptr(ref g_word_7E9002) + 1) = (ushort)(v2 >> 16);
        *(ushort*)((byte*)Ptr(ref kraid_unk9000) + 1) = (ushort)v2;
        g_word_7E9004 = 0x91c8;
        g_word_7E9006 = 152;
        v3 = 37520;
        *(ushort*)((byte*)Ptr(ref g_word_7E9008) + 1) = (ushort)(v3 >> 16);
        *(ushort*)((byte*)Ptr(ref g_word_7E9006) + 1) = (ushort)v3;
        enemy_data[1].ai_var_C = 1;
        int v4 = k >> 1;
        hdma_object_C[v4] = 0;
        hdma_object_D[v4] = 0;
        g_word_7E9080 = 0;
        g_word_7E9082 = 0;
        g_word_7E9090 = 0;
        return hdp;
    }

    public static void sub_88E987(ushort v0)  // 0x88E987
    {
        ushort v3 = v0;
        ushort r18 = enemy_data[1].ai_var_D;
        ushort r20 = hdma_object_C[v0 >> 1];
        ushort v1 = (ushort)(enemy_data[1].y_pos - layer1_y_pos);
        ushort v2 = (ushort)(enemy_data[1].x_pos - layer1_x_pos);
        if ((short)(enemy_data[1].x_pos - layer1_x_pos) >= 0 && Sign16(enemy_data[1].x_pos - layer1_x_pos - 256))
            CalculateXrayHdmaTableInner(v2, v1, r18, r20, false, Ptr(ref g_word_7E9100));
        else
            CalculateXrayHdmaTableInner(v2, v1, r18, r20, true, Ptr(ref g_word_7E9100));
        reg_COLDATA[0] = *((byte*)hdma_object_A + v3);
        reg_COLDATA[1] = *((byte*)hdma_object_A + v3 + 1);
        reg_COLDATA[2] = *((byte*)hdma_object_B + v3);
    }

    public static void HdmaobjPreInstr_E9E6(ushort k)  // 0x88E9E6
    {
        int v2 = k >> 1;
        fx_layer_blending_config_c = 16;
        AddToHiLo(Ptr(ref g_word_7E9080), Ptr(ref g_word_7E9082), 0x4000);
        AddToHiLo(&hdma_object_C[v2], &hdma_object_D[v2], (uint)g_word_7E9080 << 16 | g_word_7E9082);
        if (!Sign16(hdma_object_C[v2] - 4))
        {
            hdma_object_C[v2] = 4;
            int v5 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v5] += 2;
            hdma_object_instruction_timers[v5] = 1;
        }
        sub_88E987(k);
    }

    public static void HdmaobjPreInstr_EA3C(ushort k)  // 0x88EA3C
    {
        fx_layer_blending_config_c = 16;
        if (enemy_data[1].ai_var_C != 0)
        {
            sub_88E987(k);
            ushort v2 = (ushort)(4 * g_word_7E9090);
            *((byte*)hdma_object_A + k) = g_byte_88EA8B[(ushort)(4 * g_word_7E9090)];
            *((byte*)hdma_object_A + k + 1) = g_byte_88EA8B[v2 + 1];
            *((byte*)hdma_object_B + k) = g_byte_88EA8B[v2 + 2];
            g_word_7E9090 = (ushort)(g_word_7E9090 + 1 & 0xF);
        }
        else
        {
            int v1 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v1] += 2;
            hdma_object_instruction_timers[v1] = 1;
        }
    }

    public static void HdmaobjPreInstr_EACB(ushort k)  // 0x88EACB
    {
        fx_layer_blending_config_c = 16;
        if (*((byte*)hdma_object_A + k + 1) == 64)
        {
            reg_COLDATA[0] = 32;
            reg_COLDATA[1] = 64;
            reg_COLDATA[2] = 0x80;
            int v1 = k >> 1;
            hdma_object_D[v1] = 0;
            hdma_object_C[v1] = 0;
            for (int i = 510; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref g_word_7E9100) + (ushort)i) = 255;
            kraid_unk9000 = 0;
            g_word_7E9002 = 0;
            g_word_7E9004 = 0;
            g_word_7E9006 = 0;
            g_word_7E9008 = 0;
            int v3 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v3] += 2;
            hdma_object_instruction_timers[v3] = 1;
        }
        else
        {
            sub_88E987(k);
            ushort v4 = hdma_object_index;
            if (*((byte*)hdma_object_A + hdma_object_index) != 32)
                --*((byte*)hdma_object_A + hdma_object_index);
            if (*((byte*)hdma_object_A + v4 + 1) != 64)
                --*((byte*)hdma_object_A + v4 + 1);
            if (*((byte*)hdma_object_B + v4) != 0x80)
                --*((byte*)hdma_object_B + v4);
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88EB6B = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x31, addr = 0xeb85 }], 1);
    private static readonly SpawnHdmaObject_Args* unk_88EB63 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x32, addr = 0xeb73 }], 1);
    public static void SpawnTitleScreenGradientObjs()  // 0x88EB58
    {
        SpawnHdmaObject(0x88, unk_88EB63);
        SpawnHdmaObject(0x88, unk_88EB6B);
    }

    public static byte* HdmaobjInsr_ConfigTitleSequenceGradientHDMA(ushort k, byte* hdp)  // 0x88EB9F
    {
        reg_CGWSEL = 0;
        ConfigureTitleSequenceGradientHDMA();
        return hdp;
    }

    public static void HdmaobjPreInstr_Backdrop_TitleSequenceGradient(ushort k)  // 0x88EBB0
    {
        ConfigureTitleSequenceGradientHDMA();
        if (cinematic_function == Low(Fn.CinematicFunctionOpening))
        {
            int v1 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v1] += 2;
            hdma_object_instruction_timers[v1] = 1;
        }
    }

    public static void HdmaobjPreInstr_ColorMathControlB_TitleGradient(ushort k)  // 0x88EBD2
    {
        if (cinematic_function == Low(Fn.CinematicFunctionOpening))
        {
            int v1 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v1] += 2;
            hdma_object_instruction_timers[v1] = 1;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88EBFB = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x00, field_1 = 0x31, addr = 0xec03 }], 1);
    public static void SpawnIntroCutsceneCrossfadeHdma()  // 0x88EBF0
    {
        SpawnHdmaObject(0x88, unk_88EBFB);
    }

    public static void HdmaobjPreInstr_IntroCutsceneCrossfade(ushort k)  // 0x88EC1D
    {
        if (eproj_x_pos[0] == 1)
        {
            int v1 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v1] += 2;
            hdma_object_instruction_timers[v1] = 1;
        }
    }

    private static readonly SpawnHdmaObject_Args* unk_88EC82 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x11, addr = 0xec8a }], 1);
    public static void CinematicFunction_Intro_Func133()  // 0x88EC3B
    {
        uint v0;
        uint v1;
        g_word_7E0D9C = 1;
        *(ushort*)Ptr(ref g_byte_7E0D9E) = 0x4000;
        loop_counter_transfer_enemies_to_vram = 8;
        button_config_shoot_x_saved = 192;
        button_config_itemcancel_y_saved = 192;
        v0 = 12621824;
        *(ushort*)((byte*)Ptr(ref button_config_jump_a_saved) + 1) = (ushort)(v0 >> 16);
        *(ushort*)((byte*)Ptr(ref button_config_shoot_x_saved) + 1) = (ushort)v0;
        button_config_run_b_saved = 0x9880;
        v1 = 12621824;
        *(ushort*)((byte*)Ptr(ref button_config_itemswitch_saved) + 1) = (ushort)(v1 >> 16);
        *(ushort*)((byte*)Ptr(ref button_config_itemcancel_y_saved) + 1) = (ushort)v1;
        button_config_aim_down_L_saved = 0x9880;
        button_config_aim_up_R_saved = 0;
        SpawnHdmaObject(0x88, unk_88EC82);
    }

    public static byte* HdmaobjInstr_EC9F_ClearVars(ushort k, byte* hdp)  // 0x88EC9F
    {
        int v2 = k >> 1;
        hdma_object_A[v2] = 0xfffe;
        hdma_object_B[v2] = 1;
        hdma_object_C[v2] = 0;
        hdma_object_D[v2] = 0;
        return hdp;
    }

    public static void HdmaobjPreInstr_ECB6(ushort k)  // 0x88ECB6
    {
        short v7;
        ushort v8;
        if (g_word_7E0D9C != 0)
        {
            ushort r28 = 4;
            int n = 128;
            int v3 = k >> 1;
            hdma_object_A[v3] = (ushort)(2 * loop_counter_transfer_enemies_to_vram + hdma_object_A[v3] & 0x1FF);
            ushort r20 = hdma_object_A[v3];
            ushort v4 = 0;
            do
            {
                ushort v10 = v4;
                ushort v5 = r20;
                int v6 = r20 >> 1;
                v7 = kSinCosTable8bit_Sext[v6 + 64];
                if (v7 < 0)
                {
                    ushort r18 = (ushort)-v7;
                    ushort r22 = (ushort)(Mult8x8((byte)-(sbyte)v7, g_byte_7E0D9E) >> 8);
                    r22 += Mult8x8((byte)(r18 >> 8), g_byte_7E0D9E);
                    ushort r24 = Mult8x8((byte)r18, g_byte_7E0D9F);
                    byte mult = (byte)Mult8x8((byte)(r18 >> 8), g_byte_7E0D9F);
                    r22 += r24;
                    r18 = (ushort)((r22 + (mult << 8) & 0xFF00) >> 8);
                    r20 = (ushort)(r28 + v5 & 0x1FF);
                    v8 = v10;
                    hdma_table_1[v10 >> 1] = (ushort)(reg_BG3HOFS - r18);
                }
                else
                {
                    ushort r18 = (ushort)kSinCosTable8bit_Sext[v6 + 64];
                    ushort r22 = (ushort)(Mult8x8((byte)v7, g_byte_7E0D9E) >> 8);
                    r22 += Mult8x8((byte)(r18 >> 8), g_byte_7E0D9E);
                    ushort r24 = Mult8x8((byte)r18, g_byte_7E0D9F);
                    byte mult = (byte)Mult8x8((byte)(r18 >> 8), g_byte_7E0D9F);
                    r22 += r24;
                    r18 = (ushort)((r22 + (mult << 8) & 0xFF00) >> 8);
                    r20 = (ushort)(r28 + v5 & 0x1FF);
                    v8 = v10;
                    hdma_table_1[v10 >> 1] = (ushort)(r18 + reg_BG3HOFS);
                }
                v4 = (ushort)(v8 + 2);
            }
            while ((short)(v4 - n) < 0);
            for (int i = 126; i >= 0; i -= 2)
                hdma_table_1[(i >> 1) + 64] = (ushort)(reg_BG3HOFS + reg_BG3HOFS - hdma_table_1[i >> 1]);
        }
        else
        {
            int v2 = hdma_object_index >> 1;
            hdma_object_instruction_list_pointers[v2] += 2;
            hdma_object_instruction_timers[v2] = 1;
        }
    }

    public static void CallHdmaobjPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_56: return;
            case Fn.nullsub_293: return;
            case Fn.nullsub_309: return;
            case Fn.HdmaobjPreInstr_XraySetup: HdmaobjPreInstr_XraySetup(k); return;
            case Fn.HdmaobjPreInstr_Xray: HdmaobjPreInstr_Xray(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc0_NoBeam: HdmaobjPreInstr_XrayFunc0_NoBeam(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc1_BeamWidening: HdmaobjPreInstr_XrayFunc1_BeamWidening(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc2_FullBeam: HdmaobjPreInstr_XrayFunc2_FullBeam(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc3_DeactivateBeam: HdmaobjPreInstr_XrayFunc3_DeactivateBeam(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc4_DeactivateBeam: HdmaobjPreInstr_XrayFunc4_DeactivateBeam(k); return;
            case Fn.HdmaobjPreInstr_XrayFunc5_DeactivateBeam: HdmaobjPreInstr_XrayFunc5_DeactivateBeam(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_SetWindowConf: HdmaobjPreInstr_PowerBombExplode_SetWindowConf(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_Stage5_Afterglow: HdmaobjPreInstr_PowerBombExplode_Stage5_Afterglow(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_ExplosionYellow: HdmaobjPreInstr_PowerBombExplode_ExplosionYellow(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_ExplosionWhite: HdmaobjPreInstr_PowerBombExplode_ExplosionWhite(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_PreExplosionWhite: HdmaobjPreInstr_PowerBombExplode_PreExplosionWhite(k); return;
            case Fn.HdmaobjPreInstr_PowerBombExplode_PreExplosionYellow: HdmaobjPreInstr_PowerBombExplode_PreExplosionYellow(k); return;
            case Fn.HdmaobjPreInstr_CrystalFlash_CustomLayerBlend: HdmaobjPreInstr_CrystalFlash_CustomLayerBlend(k); return;
            case Fn.HdmaobjPreInstr_CrystalFlash_Stage2_AfterGlow: HdmaobjPreInstr_CrystalFlash_Stage2_AfterGlow(k); return;
            case Fn.HdmaobjPreInstr_CrystalFlash_Stage1_Explosion: HdmaobjPreInstr_CrystalFlash_Stage1_Explosion(k); return;
            case Fn.HdmaobjPreInstr_FxType22_BG3Yscroll: HdmaobjPreInstr_FxType22_BG3Yscroll(k); return;
            case Fn.HdmaobjPreInstr_BG3Xscroll: HdmaobjPreInstr_BG3Xscroll(k); return;
            case Fn.HdmaobjPreInstr_SkyLandBG2Xscroll: HdmaobjPreInstr_SkyLandBG2Xscroll(k); return;
            case Fn.HdmaobjPreInstr_SkyLandBG2Xscroll2: HdmaobjPreInstr_SkyLandBG2Xscroll2(k); return;
            case Fn.HdmaobjPreInstr_SkyLandBG2XscrollInner: HdmaobjPreInstr_SkyLandBG2XscrollInner(k); return;
            case Fn.HdmaobjPreInstr_FirefleaBG3XScroll: HdmaobjPreInstr_FirefleaBG3XScroll(k); return;
            case Fn.HdmaobjPreInstr_LavaAcidBG3YScroll: HdmaobjPreInstr_LavaAcidBG3YScroll(k); return;
            case Fn.HdmaobjPreInstr_LavaAcidBG2YScroll: HdmaobjPreInstr_LavaAcidBG2YScroll(k); return;
            case Fn.HdmaobjPreInstr_WaterBG3XScroll: HdmaobjPreInstr_WaterBG3XScroll(k); return;
            case Fn.HdmaobjPreInstr_WaterBG2XScroll: HdmaobjPreInstr_WaterBG2XScroll(k); return;
            case Fn.HdmaobjPreInstr_WaterBG2XScroll_Func2: HdmaobjPreInstr_WaterBG2XScroll_Func2(k); return;
            case Fn.HdmaobjPreInstr_WaterBG2XScroll_Func1: HdmaobjPreInstr_WaterBG2XScroll_Func1(k); return;
            case Fn.HdmaobjPreInstr_RainBg3Scroll: HdmaobjPreInstr_RainBg3Scroll(k); return;
            case Fn.HdmaobjPreInstr_SporesBG3Xscroll: HdmaobjPreInstr_SporesBG3Xscroll(k); return;
            case Fn.HdmaobjPreInstr_FogBG3Scroll: HdmaobjPreInstr_FogBG3Scroll(k); return;
            case Fn.HdmaobjPreInstr_CheckLotsOfEventsHappened: HdmaobjPreInstr_CheckLotsOfEventsHappened(k); return;
            case Fn.HdmaobjPreInstr_DC23: HdmaobjPreInstr_DC23(k); return;
            case Fn.HdmaobjPreInstr_DC69: HdmaobjPreInstr_DC69(k); return;
            case Fn.HdmaobjPreInstr_DCBA: HdmaobjPreInstr_DCBA(k); return;
            case Fn.HdmaobjPreInstr_BombTorizoHazeColorMathBgColor: HdmaobjPreInstr_BombTorizoHazeColorMathBgColor(k); return;
            case Fn.HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyAlive: HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyAlive(k); return;
            case Fn.HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyDead: HdmaobjPreInstr_HazeColorMathSubscreen_CeresRidleyDead(k); return;
            case Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadingIn: HdmaobjPreInstr_HazeColorMathSubscreen_FadingIn(k); return;
            case Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadedIn: HdmaobjPreInstr_HazeColorMathSubscreen_FadedIn(k); return;
            case Fn.HdmaobjPreInstr_HazeColorMathSubscreen_FadingOut: HdmaobjPreInstr_HazeColorMathSubscreen_FadingOut(k); return;
            case Fn.HdmaobjPreInstr_DF94: HdmaobjPreInstr_DF94(k); return;
            case Fn.HdmaobjPreInstr_VariaSuitPickup: HdmaobjPreInstr_VariaSuitPickup(k); return;
            case Fn.HdmaobjPreInstr_GravitySuitPickup: HdmaobjPreInstr_GravitySuitPickup(k); return;
            case Fn.HdmaobjPreInstr_E449: HdmaobjPreInstr_E449(k); return;
            case Fn.HdmaobjPreInstr_E567: HdmaobjPreInstr_E567(k); return;
            case Fn.HdmaobjPreInstr_E7BC: HdmaobjPreInstr_E7BC(k); return;
            case Fn.HdmaobjPreInstr_E9E6: HdmaobjPreInstr_E9E6(k); return;
            case Fn.HdmaobjPreInstr_EA3C: HdmaobjPreInstr_EA3C(k); return;
            case Fn.HdmaobjPreInstr_EACB: HdmaobjPreInstr_EACB(k); return;
            case Fn.HdmaobjPreInstr_Backdrop_TitleSequenceGradient: HdmaobjPreInstr_Backdrop_TitleSequenceGradient(k); return;
            case Fn.HdmaobjPreInstr_ColorMathControlB_TitleGradient: HdmaobjPreInstr_ColorMathControlB_TitleGradient(k); return;
            case Fn.HdmaobjPreInstr_IntroCutsceneCrossfade: HdmaobjPreInstr_IntroCutsceneCrossfade(k); return;
            case Fn.nullsub_357: return;
            case Fn.HdmaobjPreInstr_ECB6: HdmaobjPreInstr_ECB6(k); return;
            default: Unreachable(); break;
        }
    }

    public static byte* CallHdmaobjInstr(uint ea, ushort k, byte* j)
    {
        switch (ea)
        {
            case Fn.nullsub_112: return j;
            case Fn.HdmaobjInstr_Delete: return HdmaobjInstr_Delete(k, j);
            case Fn.HdmaobjInstr_SetPreInstr: return HdmaobjInstr_SetPreInstr(k, j);
            case Fn.HdmaobjInstr_ClearPreInstr: return HdmaobjInstr_ClearPreInstr(k, j);
            case Fn.HdmaobjInstr_CallFarFunc: return HdmaobjInstr_CallFarFunc(k, j);
            case Fn.HdmaobjInstr_Goto: return HdmaobjInstr_Goto(k, j);
            case Fn.HdmaobjInstr_GotoRel: return HdmaobjInstr_GotoRel(k, j);
            case Fn.HdmaobjInstr_DecrementAndGoto: return HdmaobjInstr_DecrementAndGoto(k, j);
            case Fn.HdmaobjInstr_DecrementAndGotoRel: return HdmaobjInstr_DecrementAndGotoRel(k, j);
            case Fn.HdmaobjInstr_SetTimer: return HdmaobjInstr_SetTimer(k, j);
            case Fn.HdmaobjInstr_SetHdmaControl: return HdmaobjInstr_SetHdmaControl(k, j);
            case Fn.HdmaobjInstr_SetHdmaTarget: return HdmaobjInstr_SetHdmaTarget(k, j);
            case Fn.HdmaobjInstr_SetHdmaTablePtr: return HdmaobjInstr_SetHdmaTablePtr(k, j);
            case Fn.HdmaobjInstr_SetHdmaTableBank: return HdmaobjInstr_SetHdmaTableBank(k, j);
            case Fn.HdmaobjInstr_SetIndirectHdmaDataBank: return HdmaobjInstr_SetIndirectHdmaDataBank(k, j);
            case Fn.HdmaobjInstr_Sleep: return HdmaobjInstr_Sleep(k, j);
            case Fn.HdmaobjInstr_SetFlagB: return HdmaobjInstr_SetFlagB(k, j);
            case Fn.HdmaobjInstr_SetFlagB_Copy: return HdmaobjInstr_SetFlagB_Copy(k, j);
            case Fn.HdmaobjInstr_SetFlagB_Copy2: return HdmaobjInstr_SetFlagB_Copy2(k, j);
            case Fn.HdmaobjInstr_SetFlagB_Copy3: return HdmaobjInstr_SetFlagB_Copy3(k, j);
            case Fn.HdmaobjInstr_SetVideoMode1: return HdmaobjInstr_SetVideoMode1(k, j);
            case Fn.HdmaobjInstr_1938_RandomNumber: return HdmaobjInstr_1938_RandomNumber(k, j);
            case Fn.HdmaobjInstr_GotoIfEventHappened: return HdmaobjInstr_GotoIfEventHappened(k, j);
            case Fn.HdmaobjInstr_E4BD: return HdmaobjInstr_E4BD(k, j);
            case Fn.HdmaobjInstr_InitMorphBallEyeBeamHdma: return HdmaobjInstr_InitMorphBallEyeBeamHdma(k, j);
            case Fn.HdmaobjInstr_EC9F_ClearVars: return HdmaobjInstr_EC9F_ClearVars(k, j);
            case Fn.HdmaobjInstr_B3A9: return HdmaobjInstr_B3A9(k, j);
            case Fn.HdmaobjInsr_ConfigTitleSequenceGradientHDMA: return HdmaobjInsr_ConfigTitleSequenceGradientHDMA(k, j);
            case Fn.sub_88D916:
                sub_88D916();
                return j;
            default:
                Unreachable();
                return null;
        }
    }
}
