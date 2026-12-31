// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ushort g_word_A48692 = 8;
    private static readonly ushort g_word_A48694 = 8;
    private static readonly ushort g_word_A48698 = 2;
    private static readonly ushort g_word_A4869A = 1;
    private static readonly ushort g_word_A4869C = 3;
    private static readonly ushort g_word_A4869E = 3;
    private static readonly ushort g_word_A486A0 = 8;
    private static readonly ushort g_word_A486A2 = 0x300;
    private static readonly ushort g_word_A486A4 = 0x640;
    private static readonly delegate*<ushort, ushort*, ushort*>[] off_A486B3 =
    [
        &Crocomire_Func_2, &Crocomire_Func_3, &Crocomire_Func_4, &Crocomire_Func_5, &Crocomire_Func_7,
        &Crocomire_Func_8, &Crocomire_Func_9, &Crocomire_Func_10, &Crocomire_Func_11, &Crocomire_Func_13,
        &Crocomire_Func_14, &Crocomire_Func_15, &Crocomire_Func_16, &Crocomire_Func_17, &Crocomire_Func_18,
        &Crocomire_Func_21, &Crocomire_Func_22, &Crocomire_Func_23, &Crocomire_Func_24, &Crocomire_Func_25,
        &Crocomire_Func_26,
    ];
    private static readonly delegate*<void>[] off_A48C14 =
    [
        &Crocomire_Func_28, &Crocomire_Func_52, &Crocomire_Func_36, &Crocomire_92CE, &Crocomire_Func_54,
        &Crocomire_Func_36, &Crocomire_92CE, &Crocomire_Func_54, &Crocomire_Func_57, &Crocomire_Func_60,
        &Crocomire_Func_62, &Crocomire_929E, &Crocomire_Func_64, &Crocomire_Func_65, &Crocomire_Func_66,
        &Crocomire_Func_51, &Crocomire_8D47, &Crocomire_929E, &Crocomire_Func_51, &Crocomire_8D47, &Crocomire_929E,
        &Crocomire_Func_51, &Crocomire_Func_59, &Crocomire_Func_60, &Crocomire_Func_62, &Crocomire_Func_63,
        &Crocomire_Func_56, &Crocomire_9506, &Crocomire_Func_65, &Crocomire_Func_66, &Crocomire_Func_49,
        &Crocomire_Func_68, &Crocomire_Func_70, &Crocomire_Func_71, &Crocomire_Func_72, &Crocomire_Func_73,
        &Crocomire_Func_88, &Crocomire_9B65, &Crocomire_Func_90, &Crocomire_Func_89, &Crocomire_9B86, &nullsub_305,
        &Crocomire_Func_91, &Crocomire_Func_29, &Crocomire_Func_69,
    ];
    private static readonly ConstTable<byte> kCrocoEraseLineMasks = Table<byte>([
        0x7f, 0xbf, 0xdf, 0xef, 0xf7, 0xfb, 0xfd, 0xfe,
    ], at: 0xA49BBD);
    private static ushort* g_off_A48B79 => (ushort*)RomPtr(0xA48B79);
    private static ushort* g_word_A49156 => (ushort*)RomPtr(0xA49156);
    private static ushort* g_word_A498CA => (ushort*)RomPtr(0xA498CA);
    private static ushort* g_word_A499CB => (ushort*)RomPtr(0xA499CB);
    private static ushort* g_word_A499D9 => (ushort*)RomPtr(0xA499D9);
    private static ref ushort g_word_A49BC5 => ref *(ushort*)RomPtr(0xA49BC5);
    private static ref ushort g_word_A49BC7 => ref *(ushort*)RomPtr(0xA49BC7);
    private static ref ushort g_word_A49BC9 => ref *(ushort*)RomPtr(0xA49BC9);
    private static ref ushort g_word_A49BCB => ref *(ushort*)RomPtr(0xA49BCB);
    private static ushort* g_word_A49C79 => (ushort*)RomPtr(0xA49C79);
    private static ushort* g_word_A49E7B => (ushort*)RomPtr(0xA49E7B);
    private static ushort* g_word_A4B89D => (ushort*)RomPtr(0xA4B89D);
    private static ushort* g_word_A4B8BD => (ushort*)RomPtr(0xA4B8BD);
    private static ushort* g_word_A4B8DD => (ushort*)RomPtr(0xA4B8DD);
    private static ushort* g_word_A4B8FD => (ushort*)RomPtr(0xA4B8FD);
    private static ushort* g_word_A4B91D => (ushort*)RomPtr(0xA4B91D);
    private static byte* kCrocoVlineRandomPos => RomPtr(0xA49697);

    public static void Enemy_GrappleReact_SamusLatchesOn_A4()  // 0xA48005
    {
        SamusLatchesOnWithGrapple();
    }

    public static void Enemy_NormalTouchAI_A4()  // 0xA48023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A4()  // 0xA4802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalFrozenAI_A4()  // 0xA48041
    {
        NormalEnemyFrozenAI();
    }

    public static void Crocomire_Hurt()  // 0xA48687
    {
        Crocomire_Func_27(cur_enemy_index);
        Crocomire_Func_31();
    }

    public static ushort* Crocomire_Instr_1(ushort k, ushort* jp)
    {
        ushort crocom_var_C = Get_Crocomire(cur_enemy_index)->crocom_var_C;
        return off_A486B3[Within(crocom_var_C >> 1, off_A486B3.Length)](crocom_var_C, jp);
    }

    public static ushort* Crocomire_Func_2(ushort k, ushort* jp)  // 0xA486DE
    {
        Get_Crocomire(k)->@base.instruction_timer = 1;
        return (ushort*)(nuint)(addr_kCrocomire_Ilist_BADE);
    }

    public static ushort* Crocomire_Func_3(ushort k, ushort* jp)  // 0xA486E8
    {
        Get_Crocomire(0)->crocom_var_C = 4;
        return (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCE);
    }

    public static ushort* Crocomire_Func_4(ushort k, ushort* jp)  // 0xA486F2
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort v1 = abs16((ushort)(E->@base.x_pos - samus_x_pos));
        if (Sign16(v1 - 224))
        {
            E->crocom_var_B |= 0x8000;
            E->crocom_var_C = 18;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BC56);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_5(ushort k, ushort* jp)  // 0xA48717
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((E->crocom_var_B & 0x800) != 0 && After(E->crocom_var_B &= 0xf7ff, E->crocom_var_D) != 0)
        {
            jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
            E->crocom_var_C = 12;
        }
        else if ((short)(E->@base.x_pos - g_word_A486A2) < 0)
        {
            jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BE7E);
            E->crocom_var_C = 10;
        }
        else if ((short)((int)((byte*)jp - RomBankBase(gEnemyData(0)->bank)) - addr_kCrocomire_Ilist_BC34) >= 0)
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCE);
        return jp;
    }

    public static ushort* Crocomire_Instr_14(ushort k, ushort* jp)  // 0xA48752
    {
        if (Sign16((random_number & 0xFFF) - 1024))
        {
            Enemy_Crocomire* E = Get_Crocomire(0);
            E->crocom_var_C = 8;
            E->crocom_var_F = 0;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BB36);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_7(ushort k, ushort* jp)  // 0xA4876C
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_B = E->crocom_var_B;
        if ((crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B = (ushort)(crocom_var_B & 0xF7FF);
            jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
            E->crocom_var_C = 12;
        }
        else
        {
            ushort crocom_var_F = E->crocom_var_F;
            if (Sign16(crocom_var_F - 18))
            {
                E->crocom_var_F += 2;
                SpawnEprojWithGfx(crocom_var_F, cur_enemy_index, addr_stru_868F8F);
                QueueSfx3_Max6(Code(0xA4879E, 0x1C));
            }
            else
            {
                jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCA);
                E->crocom_var_C = 6;
            }
        }
        return jp;
    }

    public static ushort* Crocomire_Func_8(ushort k, ushort* jp)  // 0xA487B2
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_B = E->crocom_var_B;
        if ((crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B = (ushort)(crocom_var_B & 0xF7FF);
            jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
            E->crocom_var_C = 12;
        }
        return jp;
    }

    public static ushort* Crocomire_Func_9(ushort k, ushort* jp)  // 0xA487CA
    {
        ushort v2;
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_D = E->crocom_var_D;
        if (crocom_var_D != 0 && After(v2 = (ushort)(crocom_var_D - 1), (E->crocom_var_D = v2) != 0))
        {
            E->crocom_var_C = 12;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BC34);
        }
        else
        {
            E->crocom_var_C = 6;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCE);
        }
    }

    public static ushort* Crocomire_Func_10(ushort k, ushort* jp)  // 0xA487E9
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((short)(E->@base.x_pos - g_word_A486A2) >= 0)
        {
            E->crocom_var_C = 6;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCE);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_11(ushort k, ushort* jp)  // 0xA487FB
    {
        Get_Crocomire(0)->crocom_var_C = 6;
        return (ushort*)(nuint)(addr_kCrocomire_Ilist_BD2A);
    }

    public static ushort* Crocomire_Func_12(ushort k, ushort* jp)  // 0xA48805
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        E->crocom_var_B &= 0xfbff;
        return (ushort*)(nuint)(addr_kCrocomire_Ilist_BCD8);
    }

    public static ushort* Crocomire_Func_13(ushort k, ushort* jp)  // 0xA48812
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((E->crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B &= 0xf7ff;
            E->crocom_var_C = 20;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
        }
        else if ((short)((int)((byte*)jp - RomBankBase(gEnemyData(0)->bank)) - addr_kCrocomire_Ilist_BDA2) >= 0)
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BD2A);
        return jp;
    }

    public static ushort* Crocomire_Func_14(ushort k, ushort* jp)  // 0xA48836
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((E->crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B &= 0xf7ff;
            E->crocom_var_C = 12;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
        }
        else if ((short)((int)((byte*)jp - RomBankBase(gEnemyData(0)->bank)) - addr_kCrocomire_Ilist_BDA2) >= 0)
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BD2A);
        return jp;
    }

    public static ushort* Crocomire_Func_15(ushort k, ushort* jp)  // 0xA4885A
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((E->crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B &= 0xf7ff;
            E->crocom_var_C = 12;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BC30);
        }
        else if ((short)((int)((byte*)jp - RomBankBase(gEnemyData(0)->bank)) - addr_kCrocomire_Ilist_BDA2) >= 0)
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BD2A);
        return jp;
    }

    public static ushort* Crocomire_Func_16(ushort k, ushort* jp)  // 0xA4887E
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort v1 = (ushort)(E->crocom_var_D - 1);
        E->crocom_var_D = v1;
        if (Sign16(v1 - 2))
        {
            E->crocom_var_D = 0;
            E->crocom_var_C = 6;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BBCE);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_17(ushort k, ushort* jp)  // 0xA4889A
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_B = E->crocom_var_B;
        if ((crocom_var_B & 0x800) != 0)
        {
            E->crocom_var_B = (ushort)(crocom_var_B & 0x1F00 | 0xA000);
            E->crocom_var_D = 1;
            E->crocom_var_E = 10;
            E->crocom_var_C = 12;
            QueueSfx2_Max6(0x54);
        }
        else
        {
            Get_Crocomire(cur_enemy_index)->crocom_var_C = 10;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BD8E);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_18(ushort k, ushort* jp)  // 0xA488D2
    {
        ushort* result = Crocomire_Func_2(cur_enemy_index, jp);
        Enemy_Crocomire* E = Get_Crocomire(0);
        E->crocom_var_B |= 0x200;
        E->crocom_var_D = 32;
        E->crocom_var_C = 30;
        return result;
    }

    public static ushort* Crocomire_Func_20(ushort k)  // 0xA4890B
    {
        Get_Crocomire(k)->crocom_var_C = 20;
        Enemy_Crocomire* E = Get_Crocomire(0);
        E->crocom_var_B = E->crocom_var_B;
        return (ushort*)(nuint)(addr_kCrocomire_Ilist_BAEA);
    }

    public static ushort* Crocomire_Func_21(ushort k, ushort* jp)  // 0xA4891B
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((E->crocom_var_B & 0x100) != 0)
        {
            jp = Crocomire_Func_2(cur_enemy_index, jp);
            E->crocom_var_D = 16;
            E->crocom_var_C = 34;
        }
        else
        {
            jp = Crocomire_Func_20(cur_enemy_index);
            E->crocom_var_C = 32;
        }
        return jp;
    }

    public static ushort* Crocomire_Func_22(ushort k, ushort* jp)  // 0xA48940
    {
        k = cur_enemy_index;
        jp = Crocomire_Func_2(k, jp);
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_D == 0)
        {
            E->crocom_var_B |= 0x2000;
            jp = Crocomire_Func_3(k, jp);
            E->crocom_var_C = 36;
        }
        return jp;
    }

    public static ushort* Crocomire_Func_23(ushort k, ushort* jp)  // 0xA4895E
    {
        k = cur_enemy_index;
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (Sign16(E->@base.x_pos - 672))
        {
            jp = Crocomire_Func_3(k, jp);
            E->crocom_var_C = 36;
            E->crocom_var_D = 3;
        }
        else
        {
            if ((E->crocom_var_B & 0x4000) == 0)
            {
                E->crocom_var_C = 38;
                jp = Crocomire_Func_12(k, jp);
            }
            if ((E->crocom_var_B & 0x4000) != 0)
            {
                E->crocom_var_D = 5;
                jp = (ushort*)(nuint)(addr_kCrocomire_Ilist_BCD8);
                E->crocom_var_F = E->crocom_var_C;
                E->crocom_var_C = 42;
            }
        }
        return jp;
    }

    public static ushort* Crocomire_Func_24(ushort k, ushort* jp)  // 0xA489A8
    {
        bool v2;
        k = cur_enemy_index;
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_D == 0 || After(v2 = E->crocom_var_D == 1, After(--E->crocom_var_D, v2)))
        {
            jp = Crocomire_Func_3(k, jp);
            E->crocom_var_C = 40;
            E->crocom_var_B &= 0xfbff;
        }
        else
        {
            E->crocom_var_C = 36;
            Get_Crocomire(0x40)->crocom_var_D = 0;
            E->crocom_var_B |= 0x400;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BCD8);
        }
        return jp;
    }

    public static ushort* Crocomire_Func_25(ushort k, ushort* jp)  // 0xA489DE
    {
        k = cur_enemy_index;
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_B = E->crocom_var_B;
        if ((crocom_var_B & 0x2000) == 0)
            E->crocom_var_B = (ushort)(crocom_var_B & 0xFCFF);
        jp = Crocomire_Func_3(k, jp);
        E->crocom_var_C = 40;
        return jp;
    }

    public static ushort* Crocomire_Func_26(ushort k, ushort* jp)  // 0xA489F9
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_D != 0)
        {
            ushort crocom_var_B = E->crocom_var_B;
            if ((crocom_var_B & 0x4000) != 0)
            {
                --E->crocom_var_D;
                QueueSfx2_Max6(0x3B);
                return (ushort*)(nuint)(addr_kCrocomire_Ilist_BCD8);
            }
            else
            {
                E->crocom_var_B = (ushort)(crocom_var_B & 0xBFFF);
                E->crocom_var_C = 12;
            }
        }
        else
        {
            E->crocom_var_B &= 0xbfff;
            E->@base.instruction_timer = 1;
            E->crocom_var_C = E->crocom_var_F;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BCD8);
        }
        return jp;
    }

    public static void Crocomire_Init()  // 0xA48A5A
    {
        VramWriteEntry* v7;
        boss_id = 6;
        ushort v0 = 0;
        do
        {
            tilemap_stuff[v0 >> 1] = 824;
            v0 += 2;
        }
        while ((short)(v0 - 4096) < 0);
        if ((*(ushort*)&boss_bits_for_area[area_index] & 2) != 0)
        {
            *(ushort*)scrolls = 257;
            *(ushort*)&scrolls[2] = 257;
            croco_target_0688 = 0;
            Enemy_Crocomire* E = Get_Crocomire(0);
            E->@base.properties = (ushort)(E->@base.properties & 0x7BFF | 0x400);
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x20, field_1 = 0x03, field_2 = 0xb753 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x1e, field_1 = 0x03, field_2 = 0xb753 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x61, field_1 = 0x0b, field_2 = 0xb747 });
            E->crocom_var_A = 84;
            E->@base.current_instruction = addr_kCrocomire_Ilist_E1CC;
            E->@base.instruction_timer = 1;
            E->@base.x_pos = 576;
            E->@base.y_pos = 144;
            E->@base.y_height = 28;
            E->@base.x_width = 40;
            ushort v6 = vram_write_queue_tail;
            v7 = gVramWriteEntry(vram_write_queue_tail);
            v7->size = 2048;
            v7->src.addr = 0x2000;
            *(ushort*)&v7->src.bank = 126;
            v7->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
            vram_write_queue_tail = (ushort)(v6 + 7);
        }
        else
        {
            DisableMinimapAndMarkBossRoomAsExplored();
            croco_word_7E069A = 0;
            Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
            E->crocom_var_A = 0;
            E->crocom_var_E = 0;
            *(ushort*)scrolls = 0;
            for (int i = 32; i >= 0; i -= 2)
            {
                int v3 = i >> 1;
                target_palettes[v3 + 160] = g_word_A4B8BD[v3];
                target_palettes[v3 + 208] = g_word_A4B8DD[v3];
            }
            E->crocom_var_C = 4;
            UNUSED_word_7E179E = 16;
            camera_distance_index = 2;
            enemy_bg2_tilemap_size = 1024;
            E->@base.current_instruction = addr_kCrocomire_Ilist_BADE;
            E->@base.extra_properties |= 4;
            E->@base.instruction_timer = 1;
        }
    }

    public static void Crocomire_Func_27(ushort k)  // 0xA48B5B
    {
        reg_BG2VOFS = (ushort)(67 - Get_Crocomire(k)->@base.y_pos);
        ushort v1 = 32;
        ushort spritemap_pointer;
        while (true)
        {
            spritemap_pointer = Get_Crocomire(0)->@base.spritemap_pointer;
            if (spritemap_pointer == g_off_A48B79[v1 >> 1])
                break;
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
            {
                Crocomire_8BA4();
                return;
            }
        }
        reg_BG2VOFS += *((ushort*)RomPtr(0xA4, spritemap_pointer) + 14);
        Crocomire_8BA4();
    }

    public static void Crocomire_8BA4()  // 0xA48BA4
    {
        Enemy_Crocomire* E0 = null;
        Enemy_Crocomire* E1 = null;
        ushort x_pos = 0;
        ushort v6 = 0;
        ushort v4 = 0;
        E0 = Get_Crocomire(cur_enemy_index);
        E1 = Get_Crocomire(cur_enemy_index + 64);
        E1->@base.x_pos = (ushort)(E1->crocom_var_A + E0->@base.x_pos);
        E1->@base.y_pos = E0->@base.y_pos;
        x_pos = E0->@base.x_pos;
        if (!((short)(x_pos - layer1_x_pos) >= 0))
            goto end_1;
        if (Sign16(E0->@base.x_pos - 128 - (layer1_x_pos + 256)))
            goto LABEL_3;
        LABEL_6:
        reg_BG2HOFS = 256;
        return;
        end_1:
        ;
        if ((short)(x_pos + 128 - layer1_x_pos) < 0)
            goto LABEL_6;
        LABEL_3:
        ;
        v6 = (ushort)(layer1_x_pos - E0->@base.x_pos + 51);
        v4 = abs16(v6);
        if (!Sign16(v4 - 284))
            v6 = 256;
        reg_BG2HOFS = v6;
    }

    public static void nullsub_305()
    {
    }

    public static void Crocomire_Main()
    {
        int v0 = Get_Crocomire(0)->crocom_var_A >> 1;
        off_A48C14[Within(v0, off_A48C14.Length)]();
        Crocomire_Func_30();
        Crocomire_Func_31();
    }

    public static void Crocomire_Func_28()  // 0xA48C6E
    {
        Crocomire_Func_37();
        *(ushort*)&scrolls[4] = 257;
        if (!Sign16(samus_x_pos - 1312))
            *(ushort*)&scrolls[4] = 256;
        Crocomire_Func_27(cur_enemy_index);
    }

    public static void Crocomire_Func_29()  // 0xA48C90
    {
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
    }

    public static void Crocomire_Func_30()  // 0xA48C95
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_A == 0 && (short)(E->@base.x_pos - E->@base.x_width - samus_x_radius - samus_x_pos) < 0)
        {
            NormalEnemyTouchAi();
            samus_x_pos = (ushort)(E->@base.x_pos - E->@base.x_width - samus_x_radius);
            samus_prev_x_pos = samus_x_pos;
            extra_samus_x_displacement = 0xfffc;
            extra_samus_y_displacement = 0xffff;
        }
    }

    public static void Crocomire_Func_31()  // 0xA48CCB
    {
        ushort j;
        if (door_transition_flag_enemies == 0)
            if (Get_Crocomire(0)->@base.flash_timer != 0 && (random_enemy_counter & 2) != 0)
            {
                for (int i = 14; i >= 0; i -= 2)
                    palette_buffer[(i >> 1) + 112] = 0x7FFF;
            }
            else
                for (j = 14; (j & 0x8000) == 0; j -= 2)
                    palette_buffer[(j >> 1) + 112] = g_word_A4B89D[j >> 1];
    }

    public static ushort* Crocomire_Instr_11(ushort k, ushort* jp)  // 0xA48CFB
    {
        QueueSfx2_Max6(0x74);
        return jp;
    }

    public static ushort* Crocomire_Instr_7(ushort k, ushort* jp)  // 0xA48D07
    {
        QueueSfx2_Max6(0x25);
        return jp;
    }

    public static ushort* Crocomire_Instr_19(ushort k, ushort* jp)  // 0xA48D13
    {
        QueueSfx2_Max6(0x75);
        return jp;
    }

    public static void Crocomire_Func_35()  // 0xA48D1F
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_20 = E->crocom_var_20;
        if (crocom_var_20 != 0)
        {
            ushort v2 = (ushort)(crocom_var_20 - 1);
            E->crocom_var_20 = v2;
            if (v2 == 0)
            {
                E->crocom_var_20 = 32;
                QueueSfx3_Max6(0x22);
            }
        }
    }

    public static void Crocomire_Func_36()  // 0xA48D3F
    {
        Crocomire_Func_35();
        Crocomire_8BA4();
        Crocomire_8D47();
    }

    public static void Crocomire_8D47()  // 0xA48D47
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_D = E->crocom_var_D;
        if (crocom_var_D != 0)
            E->crocom_var_D = (ushort)(crocom_var_D - 1);
        else
        {
            ++E->crocom_var_A;
            ++E->crocom_var_A;
            E->crocom_var_E = 768;
        }
    }

    public static void Crocomire_Func_37()  // 0xA48D5E
    {
        Enemy_Crocomire* E0 = Get_Crocomire(0);
        if (Sign16(E0->@base.x_pos - 1536))
        {
            kraid_unk9000 = 0;
            g_word_7E9002 = 0;
            g_word_7E9006 = 0;
            g_word_7E900A = 0;
        }
        else if (Sign16(E0->@base.x_pos - 1552))
        {
            if (kraid_unk9000 == 0)
            {
                kraid_unk9000 = 1;
                *eproj_spawn_pt = new Point16U { x = 1536, y = 176 };
                SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
            }
        }
        else if (Sign16(E0->@base.x_pos - 1552))
        {
            g_word_7E9002 = 0;
            g_word_7E9006 = 0;
            g_word_7E900A = 0;
        }
        else if (Sign16(E0->@base.x_pos - 1568))
        {
            if (g_word_7E9002 == 0)
            {
                g_word_7E9002 = 1;
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x61, field_1 = 0x0b, field_2 = 0xb74b });
                *eproj_spawn_pt = new Point16U { x = 1568, y = 176 };
                SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
            }
        }
        else
        {
            ushort x_pos = E0->@base.x_pos;
            if (Sign16(x_pos - 1568))
            {
                g_word_7E9006 = 0;
                g_word_7E900A = 0;
            }
            else if (Sign16(x_pos - 1584))
            {
                if (g_word_7E9006 == 0)
                {
                    g_word_7E9006 = 1;
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x62, field_1 = 0x0b, field_2 = 0xb74b });
                    SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x63, field_1 = 0x0b, field_2 = 0xb74b });
                    *eproj_spawn_pt = new Point16U { x = 1584, y = 176 };
                    SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
                }
            }
            else if ((short)(x_pos - g_word_A486A4) >= 0)
            {
                Crocomire_8EE5();
                E0->crocom_var_20 = 1;
                g_word_7E9018 = 1;
                ushort v3 = cur_enemy_index;
                Enemy_Crocomire* EK = Get_Crocomire(cur_enemy_index);
                EK->crocom_var_A += 2;
                Get_Crocomire(0)->crocom_var_00 = 2;
                Get_Crocomire(0x40)->crocom_var_00 = 2;
                Get_Crocomire(0x80)->crocom_var_00 = 2;
                Get_Crocomire(0xC0)->crocom_var_00 = 2;
                Get_Crocomire(0x100)->crocom_var_00 = 2;
                Get_Crocomire(0x140)->crocom_var_00 = 2;
                Get_Crocomire(0)->crocom_var_01 = 0;
                Get_Crocomire(0x40)->crocom_var_01 = 0;
                Get_Crocomire(0x80)->crocom_var_01 = 0;
                Get_Crocomire(0xC0)->crocom_var_01 = 0;
                Get_Crocomire(0x100)->crocom_var_01 = 0;
                Get_Crocomire(0x140)->crocom_var_01 = 0;
                QueueSfx2_Max6(0x3B);
                *(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1) = 0;
                SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x4e, field_1 = 0x03, field_2 = 0xb757 });
                EK->@base.current_instruction = addr_kCrocomire_Ilist_BFB0;
                EK->@base.instruction_timer = 1;
                EK->@base.properties |= kEnemyProps_Tangible;
                Enemy_Crocomire* E1 = Get_Crocomire(cur_enemy_index + 64);
                E1->@base.instruction_timer = 0x7FFF;
                E1->@base.current_instruction = addr_kCrocomire_Ilist_BF62;
                Get_Crocomire(0x40)->@base.properties |= 0x100;
                EK->crocom_var_E = 0;
                EK->crocom_var_F = 0;
                EK->crocom_var_D = 2048;
                Get_Crocomire(0)->@base.y_height = 16;
            }
        }
    }

    public static void Crocomire_8EE5()  // 0xA48EE5
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x61, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x62, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x63, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x64, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x65, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x66, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x67, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x68, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x69, field_1 = 0x0b, field_2 = 0xb74f });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x6a, field_1 = 0x0b, field_2 = 0xb74f });
        *eproj_spawn_pt = new Point16U { x = 1536, y = 176 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1552, y = 192 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1568, y = 176 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1584, y = 192 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1600, y = 192 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1616, y = 192 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        *eproj_spawn_pt = new Point16U { x = 1632, y = 192 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
    }

    public static ushort* Crocomire_Instr_2(ushort k, ushort* jp)  // 0xA48FC7
    {
        earthquake_type = 4;
        earthquake_timer = 5;
        QueueSfx2_Max6(0x76);
        return jp;
    }

    public static ushort* Crocomire_Instr_4(ushort k, ushort* jp)  // 0xA48FDF
    {
        if ((Get_Crocomire(0)->crocom_var_B & 0x800) == 0)
            Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000);
        return jp;
    }

    public static ushort* Crocomire_Instr_3(ushort k, ushort* jp)  // 0xA48FFA
    {
        Crocomire_Func_43();
        return Crocomire_Instr_4(k, jp);
    }

    public static ushort* Crocomire_Instr_15(ushort k, ushort* jp)  // 0xA48FFF
    {
        Crocomire_Func_43();
        return Crocomire_Instr_4(k, jp);
    }

    public static void Crocomire_Func_43()  // 0xA49004
    {
        ushort v1 = (ushort)(random_number & 0x1F);
        if ((short)(random_number - 4096) >= 0)
            v1 = (ushort)-v1;
        Crocomire_Func_87(null, v1);
    }

    public static ushort* Crocomire_Instr_16(ushort k, ushort* jp)  // 0xA4901D
    {
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, -0x40000) != 0)
        {
            Get_Crocomire(0)->crocom_var_C = 14;
            return (ushort*)(nuint)(addr_kCrocomire_Ilist_BF3C);
        }
        else
        {
            ushort v2 = 32;
            if (!Sign16(random_number - 2048))
                v2 = 0xffe0;
            return Crocomire_Func_87(jp, (ushort)(v2 + (random_number & 0xF)));
        }
    }

    public static ushort* Crocomire_Instr_13(ushort k, ushort* jp)  // 0xA4905B
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if ((short)(E->@base.x_pos - E->@base.x_width - 260 - layer1_x_pos) < 0)
            Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, 0x40000);
        return jp;
    }

    public static ushort* Crocomire_Instr_18(ushort k, ushort* jp)  // 0xA4907F
    {
        Enemy_MoveRight_IgnoreSlopes(k, 0x40000);
        return jp;
    }

    public static ushort* Crocomire_Instr_12(ushort k, ushort* jp)  // 0xA4908F
    {
        Crocomire_Func_43();
        return Crocomire_Instr_13(k, jp);
    }

    public static ushort* Crocomire_Instr_17(ushort k, ushort* jp)  // 0xA49094
    {
        Crocomire_Func_43();
        return Crocomire_Instr_18(k, jp);
    }

    public static void Crocomire_Func_49()  // 0xA49099
    {
        Crocomire_Func_50();
        Crocomire_Func_53();
        Crocomire_Func_55();
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_A == 62)
        {
            QueueMusic_Delayed8(6);
            E->crocom_var_A = 88;
            E->@base.current_instruction = addr_kCrocomire_Ilist_E1D2;
            *(ushort*)&scrolls[4] = 257;
            debug_disable_minimap = 0;
            Get_Crocomire(0x40)->@base.properties |= 0x200;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x4e, field_1 = 0x03, field_2 = 0xb753 });
            camera_distance_index = 0;
            croco_target_0688 = 0;
        }
    }

    public static void Crocomire_Func_50()  // 0xA490DF
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort y_pos = E->@base.y_pos;
        ushort v2 = addr_kCrocomire_Ilist_BF7E;
        if (Sign16(y_pos - 280))
        {
            v2 = addr_kCrocomire_Ilist_BF86;
            if (Sign16(y_pos - 264))
            {
                v2 = addr_kCrocomire_Ilist_BF8C;
                if (Sign16(y_pos - 248))
                    v2 = addr_kCrocomire_Ilist_BF92;
            }
        }
        E->@base.current_instruction = v2;
        E->@base.instruction_timer = 1;
    }

    public static void Crocomire_Func_51()  // 0xA49108
    {
        Crocomire_Func_53();
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort y_pos = E->@base.y_pos;
        ushort v2 = addr_kCrocomire_Ilist_BF64;
        if (Sign16(y_pos - 280))
        {
            v2 = addr_kCrocomire_Ilist_BF6C;
            if (Sign16(y_pos - 264))
            {
                v2 = addr_kCrocomire_Ilist_BF72;
                if (Sign16(y_pos - 248))
                    v2 = addr_kCrocomire_Ilist_BF78;
            }
        }
        E->@base.current_instruction = v2;
        E->@base.instruction_timer = 1;
        Crocomire_Func_55();
    }

    public static void Crocomire_Func_52()  // 0xA49136
    {
        ushort v0 = *(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1);
        if (Sign16(*(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1) - 22))
        {
            ushort v1 = *(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1);
            *(ushort*)((byte*)Ptr(ref g_word_7E9015) + 1) += 2;
            SpawnEprojWithGfx(g_word_A49156[v0 >> 1], v1, addr_stru_868F9D);
        }
        Crocomire_Func_54();
    }

    public static void Crocomire_Func_53()  // 0xA4916C
    {
        if (--g_word_7E9018 == 0)
        {
            g_word_7E9018 = 6;
            ushort v0 = (ushort)(random_number & 0x3F);
            if ((random_number & 2) == 0)
                v0 = (ushort)~v0;
            ushort x = (ushort)(Get_Crocomire(0)->@base.x_pos + v0);
            ushort y = (ushort)(lava_acid_y_pos + 16 - ((ushort)(random_number & 0x1F00) >> 8));
            CreateSpriteAtPos(x, y, 21, 0);
        }
    }

    public static void Crocomire_Func_54()  // 0xA491BA
    {
        Crocomire_Func_35();
        Crocomire_Func_53();
        Crocomire_Func_55();
    }

    public static void Crocomire_Func_55()  // 0xA491C1
    {
        sbyte crocom_var_D;
        sbyte v7;
        sbyte v9;
        sbyte crocom_var_E;
        sbyte crocom_var_E_high;
        sbyte v12;
        Crocomire_Func_58();
        Enemy_Crocomire* E0 = Get_Crocomire(0);
        E0->crocom_var_B &= 0xf7ff;
        Crocomire_Func_27(cur_enemy_index);
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        if (Sign16(E->@base.y_pos - 280))
        {
            ushort v3 = (ushort)(8 * (reg_BG2VOFS + 288 & 0xFFF8));
            int m = 32;
            do
            {
                tilemap_stuff[v3 >> 1] = 824;
                v3 += 2;
            }
            while (--m != 0);
            nmi_flag_bg2_enemy_vram_transfer = 1;
            E0->@base.extra_properties &= 0x7fff;
            crocom_var_D = (sbyte)E->crocom_var_D;
            Lo(ref E->crocom_var_D) = (byte)(crocom_var_D + 0x80);
            v7 = (sbyte)((__CFADD__uint8((byte)crocom_var_D, 0x80) ? 1 : 0) + (byte)(E->crocom_var_D >> 8) + 3);
            if (!Sign8(v7 - 48))
                v7 = 48;
            Hi(ref E->crocom_var_D) = (byte)v7;
            bool v8 = __CFADD__uint8((byte)E->crocom_var_E, (byte)v7);
            Lo(ref E->crocom_var_E) += (byte)v7;
            v9 = (sbyte)((v8 ? 1 : 0) + (byte)(E->crocom_var_E >> 8));
            if (!Sign8(v9 - 3))
                v9 = 3;
            Hi(ref E->crocom_var_E) = (byte)v9;
            crocom_var_E = (sbyte)E->crocom_var_E;
            v8 = __CFADD__uint8((byte)(E->crocom_var_F >> 8), (byte)crocom_var_E);
            Hi(ref E->crocom_var_F) += (byte)crocom_var_E;
            crocom_var_E_high = (sbyte)(byte)(E->crocom_var_E >> 8);
            bool v13 = v8;
            v8 = __CFADD__uint8((byte)(v8 ? 1 : 0), (byte)crocom_var_E_high);
            v12 = (sbyte)((v13 ? 1 : 0) + crocom_var_E_high);
            v8 |= (__CFADD__uint8((byte)E->@base.y_pos, (byte)v12) ? 1 : 0) != 0;
            Lo(ref E->@base.y_pos) += (byte)v12;
            Hi(ref E->@base.y_pos) += (byte)(v8 ? 1 : 0);
        }
        else
        {
            ++E->crocom_var_A;
            ++E->crocom_var_A;
            E0->crocom_var_D = 48;
        }
    }

    public static void Crocomire_Func_56()  // 0xA4926E
    {
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        ushort y_pos = E->@base.y_pos;
        ushort v2 = addr_kCrocomire_Ilist_BF7E;
        if (Sign16(y_pos - 280))
        {
            v2 = addr_kCrocomire_Ilist_BF86;
            if (Sign16(y_pos - 264))
            {
                v2 = addr_kCrocomire_Ilist_BF8C;
                if (Sign16(y_pos - 248))
                    v2 = addr_kCrocomire_Ilist_BF92;
            }
        }
        E->@base.current_instruction = v2;
        E->@base.instruction_timer = 1;
        Crocomire_Func_53();
        Crocomire_92D8();
    }

    public static void Crocomire_929E()  // 0xA4929E
    {
        Crocomire_Func_53();
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        ushort y_pos = E->@base.y_pos;
        ushort v2 = addr_kCrocomire_Ilist_BF64;
        if (Sign16(y_pos - 280))
        {
            v2 = addr_kCrocomire_Ilist_BF6C;
            if (Sign16(y_pos - 264))
            {
                v2 = addr_kCrocomire_Ilist_BF72;
                if (Sign16(y_pos - 248))
                    v2 = addr_kCrocomire_Ilist_BF78;
            }
        }
        E->@base.current_instruction = v2;
        E->@base.instruction_timer = 1;
        Crocomire_92D8();
    }

    public static void Crocomire_92CE()  // 0xA492CE
    {
        Crocomire_Func_35();
        Crocomire_Func_53();
        Crocomire_92D8();
    }

    public static void Crocomire_92D8()  // 0xA492D8
    {
        short v3;
        sbyte v6;
        Crocomire_Func_58();
        Enemy_Crocomire* EK = Get_Crocomire(cur_enemy_index);
        if (Sign16(EK->@base.y_pos - 218))
        {
            ++EK->crocom_var_A;
            ++EK->crocom_var_A;
        }
        else
        {
            Crocomire_Func_27(cur_enemy_index);
            Enemy_Crocomire* E0 = Get_Crocomire(0);
            v3 = (short)(E0->crocom_var_D + 256);
            if (!Sign16(E0->crocom_var_D - 7680))
                v3 = 7936;
            E0->crocom_var_D = (ushort)v3;
            byte crocom_var_E = (byte)E0->crocom_var_E;
            bool v5 = crocom_var_E < (byte)(E0->crocom_var_D >> 8);
            Lo(ref E0->crocom_var_E) = (byte)(crocom_var_E - (byte)(E0->crocom_var_D >> 8));
            v6 = (sbyte)((byte)(E0->crocom_var_E >> 8) - (v5 ? 1 : 0));
            if (v6 < 0)
            {
                Lo(ref E0->crocom_var_E) = 255;
                v6 = 0;
            }
            Hi(ref E0->crocom_var_E) = (byte)v6;
            byte crocom_var_F_high = (byte)(E0->crocom_var_F >> 8);
            v5 = crocom_var_F_high < (byte)E0->crocom_var_E;
            Hi(ref E0->crocom_var_F) = (byte)(crocom_var_F_high - (byte)E0->crocom_var_E);
            byte y_pos = (byte)E0->@base.y_pos;
            byte v9 = (byte)((v5 ? 1 : 0) + (byte)(E0->crocom_var_E >> 8));
            Lo(ref E0->@base.y_pos) = (byte)(y_pos - v9);
            Hi(ref E0->@base.y_pos) -= (byte)(y_pos < v9 ? 1 : 0);
        }
    }

    public static void Crocomire_Func_57()  // 0xA49341
    {
        int i;
        croco_word_068C = 48;
        croco_target_0688 = 48;
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        ++E->crocom_var_A;
        ++E->crocom_var_A;
        E->@base.current_instruction = addr_kCrocomire_Ilist_BF64;
        E->@base.instruction_timer = 1;
        nmi_flag_bg2_enemy_vram_transfer = 1;
        Enemy_Crocomire* E1 = Get_Crocomire(cur_enemy_index + 64);
        E1->@base.current_instruction = addr_kCrocomire_Ilist_BF98;
        E1->@base.instruction_timer = 1;
        E1->@base.properties = (ushort)(E1->@base.properties & 0xD2FF | 0x2C00);
        E1->@base.x_pos = E->@base.x_pos;
        E1->@base.y_pos = (ushort)(E->@base.y_pos + 16);
        ushort v3 = 0;
        do
        {
            int v4 = v3 >> 1;
            tilemap_stuff[v4] = 824;
            tilemap_stuff[v4 + 1] = 824;
            v3 += 4;
        }
        while ((short)(v3 - 1024) < 0);
        for (i = 0; ; i += 2)
        {
            int v6 = i >> 1;
            if (g_word_A49C79[v6] == 0xFFFF)
                break;
            tilemap_stuff[v6 + 32] = g_word_A49C79[v6];
        }
        Crocomire_93BE((ushort)(i + 1024));
    }

    public static void Crocomire_93BE(ushort k)  // 0xA493BE
    {
        VramWriteEntry* v3;
        ushort v2 = vram_write_queue_tail;
        v3 = gVramWriteEntry(vram_write_queue_tail);
        v3->size = k;
        v3->src.addr = 0x2000;
        *(ushort*)&v3->src.bank = 126;
        v3->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
        vram_write_queue_tail = (ushort)(v2 + 7);
    }

    public static void Crocomire_Func_58()  // 0xA493DF
    {
        ushort v0 = reg_BG2VOFS;
        for (int i = 510; i >= 0; i -= 2)
            crocomire_bg2_scroll_hdma_data[i >> 1] = v0;
    }

    public static void Crocomire_Func_59()  // 0xA493ED
    {
        int i;
        Crocomire_Func_58();
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        ++E->crocom_var_A;
        ++E->crocom_var_A;
        E->@base.instruction_timer = 1;
        croco_word_068C = 48;
        croco_target_0688 = 48;
        E->@base.current_instruction = addr_kCrocomire_Ilist_BF7E;
        ushort v1 = 0;
        do
        {
            tilemap_stuff[v1 >> 1] = 824;
            v1 += 2;
        }
        while ((short)(v1 - 2048) < 0);
        for (i = 0; ; i += 2)
        {
            int v3 = i >> 1;
            if (g_word_A49E7B[v3] == 0xFFFF)
                break;
            tilemap_stuff[v3 + 32] = g_word_A49E7B[v3];
        }
        Crocomire_93BE((ushort)(i + 1024));
    }

    public static void Crocomire_Func_60()  // 0xA4943D
    {
        int i;
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        E->crocom_var_A += 2;
        g_word_7E0692 = 256;
        croco_cur_vline_idx = 0;
        g_word_7E0698 = *(ushort*)((byte*)Ptr(ref g_word_A49BC5) + croco_word_7E069A);
        g_word_7E0694 = g_word_7E0698;
        g_word_7E0696 = *(ushort*)((byte*)Ptr(ref g_word_A49BC7) + croco_word_7E069A);
        g_word_7E068E = *(ushort*)((byte*)Ptr(ref g_word_A49BC9) + croco_word_7E069A);
        byte bank = (byte)*(ushort*)((byte*)Ptr(ref g_word_A49BCB) + croco_word_7E069A);
        ushort v6;
        for (i = croco_word_7E069A + 8; ; i = v6 + 4)
        {
            ushort v2 = *(ushort*)((byte*)Ptr(ref g_word_A49BC5) + i);
            if (v2 == 0xFFFF)
                break;
            v6 = (ushort)i;
            ushort v3 = *(ushort*)((byte*)Ptr(ref g_word_A49BC7) + i);
            int n = g_word_7E068E;
            do
            {
                *(ushort*)&g_ram[v3] = Word(RomPtrWithBank(bank, v2));
                v3 += 2;
                v2 += 2;
            }
            while (--n >= 0);
        }
        croco_word_7E069A = (ushort)(i + 2);
        g_word_7E068A = (ushort)(i + 2);
        for (int j = 128; j >= 0; j -= 2)
            *(ushort*)&croco_vline_height[(ushort)j] = 0;
    }

    public static void Crocomire_Func_62()  // 0xA494B6
    {
        VramWriteEntry* v2;
        ushort v0 = g_word_7E068A;
        ushort v1 = vram_write_queue_tail;
        if (*(ushort*)((byte*)Ptr(ref g_word_A49BC5) + g_word_7E068A) == 0xFFFF)
        {
            Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
            ++E->crocom_var_A;
            ++E->crocom_var_A;
            g_word_7E068A = 0;
        }
        else
        {
            v2 = gVramWriteEntry(vram_write_queue_tail);
            v2->size = *(ushort*)((byte*)Ptr(ref g_word_A49BC5) + g_word_7E068A);
            v2->src.addr = *(ushort*)((byte*)Ptr(ref g_word_A49BCB) + v0);
            *(ushort*)&v2->src.bank = *(ushort*)((byte*)Ptr(ref g_word_A49BC9) + v0);
            v2->vram_dst = *(ushort*)((byte*)Ptr(ref g_word_A49BC7) + v0);
            g_word_7E068A = (ushort)(v0 + 8);
            vram_write_queue_tail = (ushort)(v1 + 7);
        }
    }

    public static void Crocomire_Func_64()  // 0xA494FB
    {
        QueueSfx2_Max6(0x77);
        Crocomire_950F();
    }

    public static void Crocomire_9506()  // 0xA49506
    {
        QueueSfx2_Max6(0x2D);
        Crocomire_950F();
    }

    private static readonly SpawnHdmaObject_Args* unk_A49559 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x42, field_1 = 0x10, addr = 0x9563 }], 1);
    public static void Crocomire_950F()  // 0xA4950F
    {
        Enemy_Crocomire* v4;
        ushort v1 = (ushort)(2 * (Get_Crocomire(0x40)->@base.y_pos - 72));
        ushort v2 = reg_BG2VOFS;
        do
        {
            crocomire_bg2_scroll_hdma_data[v1 >> 1] = v2;
            v1 -= 2;
        }
        while ((v1 & 0x8000) == 0);
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        ++E->crocom_var_A;
        ++E->crocom_var_A;
        v4 = Get_Crocomire(0);
        Get_Crocomire(0x80)->crocom_var_D = v4->@base.x_pos;
        *(ushort*)crocomire_bg2_scroll_hdma_indirect = 255;
        *(ushort*)&crocomire_bg2_scroll_hdma_indirect[1] = 0xcaf0;
        *(ushort*)&crocomire_bg2_scroll_hdma_indirect[3] = 225;
        *(ushort*)&crocomire_bg2_scroll_hdma_indirect[4] = 0xcbee;
        *(ushort*)&crocomire_bg2_scroll_hdma_indirect[6] = 0;
        v4->crocom_var_1F = SpawnHdmaObject(0xa4, unk_A49559);
    }

    public static void Crocomire_Func_63()  // 0xA49576
    {
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        E->crocom_var_A += 2;
    }

    public static void Crocomire_Func_65()  // 0xA49580
    {
        int i = 0;
        Enemy_Crocomire* E0 = null;
        Enemy_Crocomire* E1 = null;
        Enemy_Crocomire* E2 = null;
        ushort crocom_var_D = 0;
        ushort v4 = 0;
        Enemy_Crocomire* EK = null;
        ushort v5 = 0;
        ushort r18 = 0;
        ushort v6 = 0;
        ushort v7 = 0;
        bool v8 = false;
        ushort v9 = 0;
        Crocomire_Func_53();
        E0 = Get_Crocomire(0);
        E1 = Get_Crocomire(0x40);
        E2 = Get_Crocomire(0x80);
        crocom_var_D = E2->crocom_var_D;
        --E1->crocom_var_D;
        if ((E1->crocom_var_D & 2) != 0)
            crocom_var_D += 4;
        E0->@base.x_pos = crocom_var_D;
        if (Crocomire_Func_67() == 0)
            goto LABEL_4;
        Crocomire_Func_27(cur_enemy_index);
        v4 = (ushort)(g_word_7E0694 - 3);
        if (!Sign16(g_word_7E0694 - 19))
            goto end_2;
        if (!((short)(g_word_7E0692 - 20480) >= 0))
            goto end_1;
        LABEL_4:
        ;
        EK = Get_Crocomire(cur_enemy_index);
        EK->crocom_var_A += 2;
        for (i = croco_word_7E069A; *(ushort*)((byte*)Ptr(ref g_word_A49BC5) + i) != 0xFFFF; i += 8)
        { }
        croco_word_7E069A = (ushort)(i + 2);
        hdma_object_channels_bitmask[E0->crocom_var_1F >> 1] = 0;
        return;
        end_1:
        ;
        v4 = 16;
        end_2:
        ;
        g_word_7E0694 = v4;
        v5 = (ushort)(g_word_7E0692 + 384);
        if (!Sign16(g_word_7E0692 - 20096))
            v5 = 20480;
        g_word_7E0692 = v5;
        r18 = 0;
        v6 = (ushort)(2 * (E1->@base.y_pos - 72));
        v7 = g_word_7E0694;
        message_box_animation_y1 = g_word_7E0694;
        do
        {
            crocomire_bg2_scroll_hdma_data[v6 >> 1] = (ushort)(reg_BG2VOFS + v7 - message_box_animation_y1);
            v8 = __CFADD__uint16(g_word_7E0692, r18);
            r18 += g_word_7E0692;
            if (!v8)
                ++v7;
            message_box_animation_y1++;
            v6 += 2;
        }
        while ((short)(v7 - g_word_7E0698) < 0);
        if ((short)(v6 - 512) < 0)
        {
            v9 = reg_BG2VOFS;
            do
            {
                crocomire_bg2_scroll_hdma_data[v6 >> 1] = v9;
                v6 += 2;
            }
            while ((short)(v6 - 512) < 0);
        }
    }

    public static void Crocomire_Func_66()  // 0xA49653
    {
        VramWriteEntry* v3;
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        E->crocom_var_E = 0;
        E->crocom_var_F = 0;
        E->crocom_var_D = 2048;
        for (int i = 4094; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 824;
        ushort v2 = vram_write_queue_tail;
        v3 = gVramWriteEntry(vram_write_queue_tail);
        v3->size = 2048;
        v3->src.addr = 0x2000;
        *(ushort*)&v3->src.bank = 126;
        v3->vram_dst = (ushort)((reg_BG2SC & 0xFE) << 8);
        vram_write_queue_tail = (ushort)(v2 + 7);
        Crocomire_9BB3();
    }

    public static ushort Crocomire_Func_67()  // 0xA496C8
    {
        int n = croco_word_068C;
        while (true)
        {
            if (croco_cur_vline_idx > 48)
                return 1;
            int rr = kCrocoVlineRandomPos[croco_cur_vline_idx];
            if ((sbyte)(croco_vline_height[rr] - croco_target_0688) < 0)
                break;
            if (++croco_cur_vline_idx >= 128)
            {
                croco_cur_vline_idx = 0;
                return 0;
            }
        }
        int vline_idx = kCrocoVlineRandomPos[croco_cur_vline_idx];
        byte mask = kCrocoEraseLineMasks[vline_idx & 7];
        do
        {
            int q = croco_vline_height[vline_idx];
            int j = 2 * (q & 7) + ((q & -8) << 6) + 4 * (vline_idx & -8);
            ram4000.backups.field_0[j + 0] &= mask;
            ram4000.backups.field_0[j + 1] &= mask;
            ram4000.backups.field_0[j + 16] &= mask;
            ram4000.backups.field_0[j + 17] &= mask;
            if (croco_vline_height[vline_idx] == 48)
                break;
            croco_vline_height[vline_idx]++;
        }
        while (--n != 0);
        ushort v7;
        ushort v8;
        while (true)
        {
            v7 = (ushort)(g_word_7E068A + croco_word_7E069A);
            v8 = vram_write_queue_tail;
            if (*(ushort*)((byte*)Ptr(ref g_word_A49BC5) + v7) != 0xFFFF)
                break;
            g_word_7E068A = 0;
        }
        VramWriteEntry* v9 = gVramWriteEntry(vram_write_queue_tail);
        v9->size = *(ushort*)((byte*)Ptr(ref g_word_A49BC5) + v7);
        v9->src.addr = *(ushort*)((byte*)Ptr(ref g_word_A49BCB) + v7);
        *(ushort*)&v9->src.bank = *(ushort*)((byte*)Ptr(ref g_word_A49BC9) + v7);
        v9->vram_dst = *(ushort*)((byte*)Ptr(ref g_word_A49BC7) + v7);
        vram_write_queue_tail = (ushort)(v8 + 7);
        g_word_7E068A += 8;
        return 1;
    }

    public static void Crocomire_Func_68()  // 0xA497D3
    {
        if (Sign16(samus_x_pos - 640))
        {
            QueueMusic_Delayed8(5);
            *(ushort*)&scrolls[3] = 256;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x30, field_1 = 0x03, field_2 = 0xb757 });
            camera_distance_index = 6;
            Enemy_Crocomire* E0 = Get_Crocomire(0);
            E0->@base.properties = (ushort)(E0->@base.properties & 0x7BFF | kEnemyProps_Tangible);
            Enemy_Crocomire* E1 = Get_Crocomire(0x40);
            E1->@base.properties |= 0x500;
            E0->crocom_var_D = 4;
            E1->crocom_var_D = 0;
            Get_Crocomire(0x80)->crocom_var_D = 10;
            Get_Crocomire(0xC0)->crocom_var_D = 1;
            E0->crocom_var_B = 0;
            E0->@base.y_height = 56;
            Crocomire_9BB3();
        }
    }

    public static void Crocomire_Func_69()  // 0xA49830
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort v1 = (ushort)(E->@base.x_pos - 2);
        E->@base.x_pos = v1;
        if (Sign16(v1 - 480))
        {
            E->@base.x_pos = 480;
            E->@base.y_pos = 54;
            E->crocom_var_A = 62;
        }
        else
            E->@base.y_pos = 220;
    }

    public static void Crocomire_Func_70()  // 0xA49859
    {
        Enemy_Crocomire* E0 = Get_Crocomire(0);
        Enemy_Crocomire* E1 = Get_Crocomire(0x40);
        Enemy_Crocomire* E2 = Get_Crocomire(0x80);
        Enemy_Crocomire* E3 = Get_Crocomire(0xc0);
        if (g_word_A498CA[E0->crocom_var_D >> 1] == 0x8080)
        {
            E1->crocom_var_D = 0x8080;
            E0->crocom_var_D = 128;
            for (int i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 176] = g_word_A4B91D[i >> 1];
            Crocomire_9BB3();
        }
        else
        {
            ushort crocom_var_D = E0->crocom_var_D;
            ushort v3 = E1->crocom_var_D;
            int v4 = crocom_var_D >> 1;
            if (v3 == g_word_A498CA[v4])
            {
                if ((g_word_A498CA[crocom_var_D >> 1] & 0x8000) != 0)
                {
                    ushort v7 = E2->crocom_var_D;
                    if (v7 != 0)
                    {
                        E2->crocom_var_D = (ushort)(v7 - 1);
                        E0->crocom_var_D = (ushort)(crocom_var_D - 2);
                        QueueSfx2_Max6(0x2B);
                        return;
                    }
                    ushort v8 = (ushort)(crocom_var_D + 2);
                    E2->crocom_var_D = g_word_A498CA[v8 >> 1];
                    crocom_var_D = (ushort)(v8 + 2);
                    E3->crocom_var_D = g_word_A498CA[crocom_var_D >> 1];
                }
                E0->crocom_var_D = (ushort)(crocom_var_D + 2);
            }
            else
            {
                ushort v5;
                if ((short)(v3 - g_word_A498CA[v4]) >= 0)
                    v5 = (ushort)(v3 - E3->crocom_var_D);
                else
                    v5 = (ushort)(E3->crocom_var_D + v3);
                E1->crocom_var_D = v5;
            }
        }
    }

    public static void Crocomire_Func_71()  // 0xA4990A
    {
        short v3;
        VramWriteEntry* v6;
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort crocom_var_D = E->crocom_var_D;
        if (crocom_var_D != 0)
        {
            E->crocom_var_D = (ushort)(crocom_var_D - 1);
            v3 = (short)croco_target_0688;
            int v4 = croco_target_0688 >> 1;
            if (g_word_A499CB[v4] != 0xFFFF)
            {
                ushort v5 = vram_write_queue_tail;
                v6 = gVramWriteEntry(vram_write_queue_tail);
                v6->size = 512;
                v6->src.addr = g_word_A499D9[v4];
                *(ushort*)&v6->src.bank = 173;
                v6->vram_dst = (ushort)(g_word_A499CB[v4] + ((reg_OBSEL & 7) << 13));
                vram_write_queue_tail = (ushort)(v5 + 7);
                croco_target_0688 = (ushort)(v3 + 2);
            }
        }
        else
        {
            E->@base.x_pos = 480;
            E->@base.y_pos = 54;
            Get_Crocomire(0x80)->crocom_var_D = 80;
            E->crocom_var_E = 0;
            E->crocom_var_F = 0;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x20, field_1 = 0x03, field_2 = 0xb753 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x1e, field_1 = 0x03, field_2 = 0xb757 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x70, field_1 = 0x0b, field_2 = 0xb747 });
            QueueSfx2_Max6(0x29);
            E->@base.current_instruction = addr_kCrocomire_Ilist_E158;
            E->@base.instruction_timer = 1;
            E->@base.palette_index = 0;
            for (int i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 144] = g_word_A4B8FD[i >> 1];
            ClearEprojs();
            ushort v8 = 8;
            int n = 8;
            do
                SpawnEprojWithGfx(v8, cur_enemy_index, addr_kEproj_CrocomireSpikeWallPieces);
            while (--n != 0);
            QueueSfx2_Max6(0x30);
            Crocomire_9BB3();
        }
    }

    public static void Crocomire_Func_72()  // 0xA499E5
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (Sign16(E->@base.x_pos - 224))
        {
            uint t = ((uint)E->crocom_var_F << 16 | E->crocom_var_E) + 0x8000;
            if (!Sign16((int)((t >> 16) - 2)))
                t = t & 0xffff | 0x20000;
            SetHiLo(&E->crocom_var_F, &E->crocom_var_E, t);
            AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, t);
        }
        Enemy_Crocomire* E2 = Get_Crocomire(0x80);
        if (E2->crocom_var_D != 0 && E2->crocom_var_D-- == 1)
        {
            E->crocom_var_E = 0;
            E->@base.current_instruction = addr_kCrocomire_Ilist_E14A;
            E->@base.instruction_timer = 1;
            Crocomire_9BB3();
        }
    }

    public static void Crocomire_Func_73()  // 0xA49A38
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        uint t = ((uint)E->crocom_var_F << 16 | E->crocom_var_E) + 2048;
        if (!Sign16((int)((t >> 16) - 5)))
            t = t & 0xffff | 0x50000;
        SetHiLo(&E->crocom_var_F, &E->crocom_var_E, t);
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0xe000);
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, t);
        if (!Sign16(E->@base.x_pos - 576))
        {
            QueueSfx2_Max6(0x25);
            Get_Crocomire(0x40)->@base.palette_index = E->@base.palette_index;
            E->@base.current_instruction = addr_kCrocomire_Ilist_E158;
            E->@base.instruction_timer = 1;
            Crocomire_9BB3();
        }
    }

    public static ushort* Crocomire_Instr_8(ushort k, ushort* jp)  // 0xA49A9B
    {
        return Crocomire_Func_87(jp, 0xFFE0);
    }

    public static ushort* Crocomire_Instr_6(ushort k, ushort* jp)  // 0xA49AA0
    {
        return Crocomire_Func_87(jp, 0);
    }

    public static ushort* Crocomire_Instr_9(ushort k, ushort* jp)  // 0xA49AA5
    {
        return Crocomire_Func_87(jp, 0xFFF0);
    }

    public static ushort* Crocomire_Instr_5(ushort k, ushort* jp)  // 0xA49AAA
    {
        return Crocomire_Func_87(jp, 0x10);
    }

    public static ushort* Crocomire_Instr_20(ushort k, ushort* jp)  // 0xA49AAF
    {
        return Crocomire_Func_87(jp, 0);
    }

    public static ushort* Crocomire_Instr_21(ushort k, ushort* jp)  // 0xA49AB4
    {
        return Crocomire_Func_87(jp, 8);
    }

    public static ushort* Crocomire_Instr_22(ushort k, ushort* jp)  // 0xA49AB9
    {
        return Crocomire_Func_87(jp, 0x10);
    }

    public static ushort* Crocomire_Instr_23(ushort k, ushort* jp)  // 0xA49ABE
    {
        return Crocomire_Func_87(jp, 0x18);
    }

    public static ushort* Crocomire_Instr_24(ushort k, ushort* jp)  // 0xA49AC3
    {
        return Crocomire_Func_87(jp, 0x20);
    }

    public static ushort* Crocomire_Instr_10(ushort k, ushort* jp)  // 0xA49AC8
    {
        return Crocomire_Func_87(jp, 0x28);
    }

    public static ushort* Crocomire_Instr_25(ushort k, ushort* jp)  // 0xA49ACD
    {
        return Crocomire_Func_87(jp, 0x30);
    }

    public static ushort* Crocomire_Instr_26(ushort k, ushort* jp)  // 0xA49AD2
    {
        return Crocomire_Func_87(jp, 0x38);
    }

    public static ushort* Crocomire_Instr_27(ushort k, ushort* jp)  // 0xA49AD7
    {
        return Crocomire_Func_87(jp, 0x40);
    }

    public static ushort* Crocomire_Func_87(ushort* jp, ushort a)  // 0xA49ADA
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        *eproj_spawn_pt = new Point16U { x = (ushort)(a + E->@base.x_pos + (random_number & 7)), y = (ushort)(E->@base.y_height + E->@base.y_pos - 16) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x15);
        return jp;
    }

    public static void Crocomire_Func_88()  // 0xA49B06
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (Sign16(E->@base.current_instruction + 0x1E3A))
        {
            uint t = ((uint)E->crocom_var_F << 16 | E->crocom_var_E) + 4096;
            if (!Sign16((int)((t >> 16) - 6)))
                t = t & 0xffff | 0x60000;
            SetHiLo(&E->crocom_var_F, &E->crocom_var_E, t);
        }
        else
        {
            E->@base.current_instruction = addr_kCrocomire_Ilist_E1CC;
            E->@base.instruction_timer = 1;
            E->@base.x_pos += 64;
            E->@base.y_pos += 21;
            E->@base.y_height = 28;
            E->@base.x_width = 40;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x30, field_1 = 0x03, field_2 = 0xb753 });
            Enemy_ItemDrop_Crocomire(0);
            Crocomire_9BB3();
        }
    }

    public static void Crocomire_9B65()  // 0xA49B65
    {
        *(ushort*)scrolls = 257;
        *(ushort*)&scrolls[2] = 257;
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x1e, field_1 = 0x03, field_2 = 0xb753 });
        Crocomire_9BB3();
    }

    public static void Crocomire_Func_89()  // 0xA49B7B
    {
        Crocomire_9BB3();
    }

    public static void Crocomire_Func_90()  // 0xA49B7D
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (!Sign16(E->@base.current_instruction + 0x1E3A))
            Crocomire_9BB3();
    }

    public static void Crocomire_9B86()  // 0xA49B86
    {
        QueueMusic_Delayed8(6);
        camera_distance_index = 0;
        *(ushort*)&boss_bits_for_area[area_index] |= 2;
        QueueMusic_Delayed8(Code(0xA49B9E, 6));
        Crocomire_Func_87(null, 0xFFF0);
        Crocomire_Func_87(null, 0x10);
        Crocomire_9BB3();
    }

    public static void Crocomire_9BB3()  // 0xA49BB3
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ++E->crocom_var_A;
        ++E->crocom_var_A;
    }

    public static void Crocomire_Func_91()  // 0xA49BBA
    {
        Crocomire_9BB3();
    }

    public static void Crocomire_Func_92()  // 0xA4B93D
    {
        NormalEnemyTouchAi();
        Enemy_Crocomire* E = Get_Crocomire(0);
        E->crocom_var_B |= 0x4000;
        extra_samus_x_displacement = 0xfffc;
    }

    public static void Crocomire_Func_93()  // 0xA4B951
    {
        Enemy_Crocomire* E = Get_Crocomire(0);
        ushort v1 = (ushort)(E->crocom_var_B & 0xF);
        if (Sign16(v1 - 15))
            ++v1;
        E->crocom_var_B |= v1;
    }

    public static void Crocomire_Func_94()  // 0xA4B968
    {
        int v0 = collision_detection_index;
        *eproj_spawn_pt = new Point16U { x = projectile_x_pos[v0], y = projectile_y_pos[v0] };
        ushort v1 = (ushort)((projectile_type[v0] & 0x200) == 0 ? 6 : 29);
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v1);
    }

    public static void Crocomire_Powerbomb()  // 0xA4B992
    {
        ushort v2;
        Enemy_Crocomire* E = Get_Crocomire(0);
        if (E->crocom_var_A == 0)
            if (g_word_A4869E != 0)
            {
                E->crocom_var_D = g_word_A4869E;
                if (E->crocom_var_C != 24)
                {
                    E->crocom_var_B = (ushort)(E->crocom_var_B & 0x3FF0 | 0x8000);
                    E->crocom_var_E = 10;
                    E->@base.flash_timer += 4;
                    E->@base.ai_handler_bits |= 2;
                    E->crocom_var_C = 24;
                    ushort spritemap_pointer = E->@base.spritemap_pointer;
                    ushort v3;
                    int n = *(ushort*)RomPtr(0xA4, spritemap_pointer);
                    while (true)
                    {
                        v2 = *((ushort*)RomPtr(0xA4, spritemap_pointer) + 3);
                        v3 = addr_kCrocomire_Ilist_BDAE;
                        if (v2 == addr_kCrocomire_BigSprmap_D600)
                            break;
                        v3 = addr_kCrocomire_Ilist_BDB2;
                        if (v2 == addr_kCrocomire_BigSprmap_D51C)
                            break;
                        spritemap_pointer += 8;
                        if (--n == 0)
                        {
                            v3 = addr_kCrocomire_Ilist_BDB6;
                            break;
                        }
                    }
                    Enemy_Crocomire* E0 = Get_Crocomire(0);
                    E0->@base.current_instruction = v3;
                    E0->@base.instruction_timer = 1;
                }
            }
    }

    public static void Crocomire_Func_95()  // 0xA4BA05
    {
        short v3 = 0;
        Enemy_Crocomire* E = null;
        ushort v1 = 0;
        ushort v2 = 0;
        ushort v4 = 0;
        ushort v5 = 0;
        E = Get_Crocomire(0);
        E->@base.invincibility_timer = 0;
        if ((short)(E->@base.x_pos - E->@base.x_width - 256 - layer1_x_pos) >= 0)
            goto LABEL_10;
        v1 = projectile_type[collision_detection_index];
        if ((v1 & 0xF00) != 0)
        {
            v3 = (short)(v1 & 0xF00);
            v2 = g_word_A4869A;
            if (v3 != 256)
            {
                v2 = g_word_A4869C;
                if (v3 != 512)
                    v2 = 0;
            }
        }
        else
        {
            v2 = g_word_A48698;
            if ((v1 & 0x10) == 0)
            {
                E->@base.instruction_timer = g_word_A486A0;
                Crocomire_Func_1();
                return;
            }
        }
        if (v2 == 0)
            goto end_1;
        E->crocom_var_D += v2;
        LABEL_10:
        ;
        v4 = (ushort)(E->crocom_var_B & 0xF);
        if (Sign16(v4 - 15))
            ++v4;
        if ((E->crocom_var_B & 0x800) == 0)
        {
            v5 = g_word_A48692;
            if (E->crocom_var_C == 8)
                v5 = g_word_A48694;
            E->@base.instruction_timer += v5;
        }
        E->crocom_var_B = (ushort)(v4 | E->crocom_var_B & 0xB7F0 | 0x800);
        E->crocom_var_E = 10;
        end_1:
        ;
        E->@base.flash_timer += 14;
        E->@base.ai_handler_bits |= 2;
    }

    public static void Crocomire_Func_1()  // 0xA4BAB4
    {
        int v0 = collision_detection_index;
        *eproj_spawn_pt = new Point16U { x = projectile_x_pos[v0], y = projectile_y_pos[v0] };
        ushort v1 = (ushort)((projectile_type[v0] & 0x200) == 0 ? 6 : 29);
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v1);
    }

    public static void CrocomireTongue_Init()  // 0xA4F67A
    {
        Enemy_Crocomire* E = Get_Crocomire(cur_enemy_index);
        if ((*(ushort*)&boss_bits_for_area[area_index] & 2) != 0)
            E->@base.properties = (ushort)(E->@base.properties & 0xDCFF | 0x300);
        else
        {
            E->@base.current_instruction = addr_kCrocomire_Ilist_BE56;
            E->@base.extra_properties |= 0x404;
            E->@base.instruction_timer = 1;
            E->crocom_var_A = 23;
            E->@base.palette_index = 3584;
        }
    }

    public static void CrocomireTongue_Main()  // 0xA4F6BB
    {
    }
}
