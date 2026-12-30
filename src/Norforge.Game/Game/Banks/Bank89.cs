// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<void>[] kFxTypeFuncPtrs =
    [
        &nullsub_106, &FxTypeFunc_2_Lava, &FxTypeFunc_4_Acid, &FxTypeFunc_6_Water, &FxTypeFunc_8_Spores,
        &FxTypeFunc_A_Rain, &FxTypeFunc_C, &nullsub_106, &nullsub_106, &nullsub_106, &nullsub_106, &nullsub_106,
        &nullsub_106, &nullsub_106, &nullsub_106, &nullsub_106, &FxTypeFunc_20, &FxTypeFunc_22_ScrollingSky,
        &FxTypeFunc_24, &FxTypeFunc_26_TourianEntranceStatue, &FxTypeFunc_28_CeresRidley, &FxTypeFunc_CeresElevator,
        &FxTypeFunc_2C_Haze,
    ];
    private static ushort* g_word_89AA02 => (ushort*)RomPtr(0x89AA02);
    private static ushort* g_word_89AD5F => (ushort*)RomPtr(0x89AD5F);
    private static ushort* kAreaAnimtilesListPtrs => (ushort*)RomPtr(0x83AC56);
    private static ushort* kAreaPalFxListPointers => (ushort*)RomPtr(0x83AC46);
    private static ushort* kFxTypeTilemapPtrs => (ushort*)RomPtr(0x83ABF0);

    public static void LoadFxEntry(ushort v0)  // 0x89AB02
    {
        FxDef* FD = get_FxDef((ushort)(room_layer3_asm_ptr + 16 * (v0 & 7)));
        fx_base_y_pos = FD->base_y_pos;
        fx_target_y_pos = FD->target_y_pos;
        fx_y_vel = FD->y_vel;
        fx_timer = FD->timer;
        fx_layer_blending_config_a = FD->default_layer_blend;
        fx_layer_blending_config_b = FD->layer3_layer_blend;
        fx_liquid_options = FD->fx_liquid_options_;
        if (FD->palette_blend != 0)
        {
            int v2 = FD->palette_blend >> 1;
            palette_buffer[25] = g_word_89AA02[v2];
            palette_buffer[26] = g_word_89AA02[v2 + 1];
            palette_buffer[27] = g_word_89AA02[v2 + 2];
        }
        else
            palette_buffer[27] = 0;
    }

    public static void nullsub_106()
    {
    }

    public static void LoadFXHeader()
    {
        ushort entry_ptr = room_layer3_asm_ptr;
        if (entry_ptr == 0)
            return;
        for (; ; )
        {
            ushort door_ptr = get_FxDef(entry_ptr)->door_ptr;
            if (door_ptr == 0)
                break;
            if (door_ptr == 0xFFFF)
                return;
            if (door_ptr == door_def_ptr)
                break;
            entry_ptr += 16;
        }
        FxDef* FD = get_FxDef(entry_ptr);
        fx_base_y_pos = FD->base_y_pos;
        fx_target_y_pos = FD->target_y_pos;
        fx_y_vel = FD->y_vel;
        fx_timer = FD->timer;
        fx_layer_blending_config_a = FD->default_layer_blend;
        fx_layer_blending_config_b = FD->layer3_layer_blend;
        fx_liquid_options = FD->fx_liquid_options_;
        if (FD->palette_blend != 0)
        {
            int v4 = FD->palette_blend >> 1;
            target_palettes[25] = g_word_89AA02[v4];
            target_palettes[26] = g_word_89AA02[v4 + 1];
            target_palettes[27] = g_word_89AA02[v4 + 2];
        }
        else
            target_palettes[27] = 0;
        fx_type = FD->type;
        if (FD->type != 0)
        {
            fx_tilemap_ptr = kFxTypeTilemapPtrs[FD->type >> 1];
            if (FD->type >> 1 < kFxTypeFuncPtrs.Length)
                kFxTypeFuncPtrs[FD->type >> 1]();
        }
        if (FD->palette_fx_bitset != 0)
        {
            int bits = FD->palette_fx_bitset;
            byte* v11 = RomPtr(0x83, kAreaPalFxListPointers[area_index]);
            for (int j = 0; j != 16; j += 2, bits >>= 1)
                if ((bits & 1) != 0)
                    SpawnPalfxObject(*(ushort*)&v11[j]);
        }
        if (FD->animtiles_bitset != 0)
        {
            int bits = FD->animtiles_bitset;
            byte* v14 = RomPtr(0x83, kAreaAnimtilesListPtrs[area_index]);
            for (int k = 0; k != 16; k += 2, bits >>= 1)
                if ((bits & 1) != 0)
                    SpawnAnimtiles(*(ushort*)&v14[k]);
        }
    }

    public static void RoomCode_CeresElevatorShaft()  // 0x89ACC3
    {
        short v1;
        if ((ceres_status & 0x8000) != 0)
        {
            if ((short)(112 - samus_x_pos) < 0 && (short)(144 - samus_x_pos) >= 0 && Sign16(samus_y_pos - 128) && !Sign16(samus_y_pos - 75) && samus_y_speed == 0 && samus_y_subspeed == 0 && game_state == kGameState_8_MainGameplay)
            {
                CallSomeSamusCode(2);
                screen_fade_delay = 0;
                screen_fade_counter = 0;
                game_state = 32;
            }
            --*(ushort*)&room_main_asm_variables[2];
            if (*(short*)&room_main_asm_variables[2] < 0)
            {
                int v0 = (ushort)(6 * *(ushort*)room_main_asm_variables) >> 1;
                *(ushort*)&room_main_asm_variables[2] = g_word_89AD5F[v0];
                reg_M7B = g_word_89AD5F[v0 + 1];
                reg_M7C = (ushort)-reg_M7B;
                reg_M7A = g_word_89AD5F[v0 + 2];
                reg_M7D = reg_M7A;
                if (*(short*)room_main_asm_variables < 0)
                {
                    v1 = (short)(*(ushort*)room_main_asm_variables - 1);
                    if (*(ushort*)room_main_asm_variables == 0x8001)
                        v1 = 0;
                }
                else
                {
                    v1 = (short)(*(ushort*)room_main_asm_variables + 1);
                    if (*(ushort*)room_main_asm_variables == 67)
                        v1 = -0x7fbc;
                }
                *(ushort*)room_main_asm_variables = (ushort)v1;
            }
        }
    }
}
