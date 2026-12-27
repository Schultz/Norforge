// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> g_word_A686F1 = Table<ushort>([0x1000, 0x1800]);
    private static readonly ushort g_word_A68DBB = 5;
    private static readonly ushort g_word_A68DBD = 0xa;
    private static readonly ushort g_word_A68DBF = 0xf;
    private static readonly ushort g_word_A68DC1 = 0x14;
    private static readonly ushort g_word_A68DC3 = 0x19;
    private static readonly ushort g_word_A68DC5 = 0x1e;
    private static readonly ushort g_word_A68DC7 = 0x23;
    private static readonly ushort g_word_A68DC9 = 0x28;
    private static readonly ushort g_word_A68DCB = 0x2d;
    private static readonly ushort g_word_A68DCD = 0x32;
    private static readonly ushort g_word_A68DCF = 0x37;
    private static readonly ushort g_word_A68DD1 = 0x3c;
    private static readonly ushort g_word_A68DD3 = 0x41;
    private static readonly ushort g_word_A68DD5 = 0x46;
    private static readonly ushort g_word_A68DD7 = 0x4b;
    private static readonly ushort g_word_A68DD9 = 0x50;
    private static readonly ushort g_word_A68DDB = 0x55;
    private static readonly ushort g_word_A68DDD = 0x5a;
    private static readonly ushort g_word_A68DDF = 0x5f;
    private static readonly ushort g_word_A68DE1 = 0x64;
    private static readonly ushort g_word_A68DE3 = 0x69;
    private static readonly ushort g_word_A68DE5 = 0x6e;
    private static readonly ushort g_word_A68DE7 = 0x18;
    private static readonly ushort g_word_A68DE9 = 0x18;
    private static readonly ushort g_word_A68DEB = 0x18;
    private static readonly ushort g_word_A68DED = 0x18;
    private static readonly ushort g_word_A68DEF = 0x18;
    private static readonly ushort g_word_A68DF1 = 0x18;
    private static readonly ushort g_word_A68DF3 = 0x18;
    private static readonly ushort g_word_A68DF5 = 0x18;
    private static readonly ushort g_word_A68DF7 = 0x18;
    private static readonly ushort g_word_A68DF9 = 0x18;
    private static readonly ushort g_word_A68DFB = 0x18;
    private static readonly ushort g_word_A68DFD = 0x18;
    private static readonly ushort g_word_A68DFF = 0x18;
    private static readonly ushort g_word_A68E01 = 0x18;
    private static readonly ushort g_word_A68E03 = 0x18;
    private static readonly ushort g_word_A68E05 = 0x18;
    private static readonly ushort g_word_A68E07 = 0x18;
    private static readonly ushort g_word_A68E09 = 0x18;
    private static readonly ushort g_word_A68E0B = 0x14;
    private static readonly ushort g_word_A68E0D = 0x10;
    private static readonly ushort g_word_A68E0F = 0xc;
    private static readonly ushort g_word_A68E11 = 8;
    private static readonly ConstTable<ushort> g_word_A695F6 = Table<ushort>([0x190, 0xf0, 0xf0, 0x190]);
    private static readonly ConstTable<ushort> g_word_A695FE = Table<ushort>([0xffe8, 0xfff4, 0x18, 0xc]);
    private static readonly ConstTable<ushort> g_word_A69606 = Table<ushort>([0x180, 0x100, 0x100, 0x180]);
    private static readonly ConstTable<ushort> g_word_A69A48 = Table<ushort>([
        0xfe00, 0xfb00, 0xfc00, 0xfb00, 0x200, 0xfb00, 0x400, 0xfb00,
    ]);
    private static readonly ushort g_word_A6B288 = 8;
    private static readonly ConstTable<ushort> g_word_A6BBEB = Table<ushort>([0x40, 0, 0xd0]);
    private static readonly ConstTable<ushort> g_word_A6BC62 = Table<ushort>([0xb0, 0, 0x50]);
    private static readonly ConstTable<short> g_word_A6C66E = Table<short>([
        -24, -24, -20, 20, 16, -30, 30, -3, 14, -13, -2, 18, -2, -32, -31, 8, -4, -10, 19, 19,
    ]);
    private static readonly ConstTable<short> g_word_A6CF54 = Table<short>([0x20, 0, -32]);
    private static readonly ConstTable<byte> g_byte_A6D61F = Table<byte>([
        0x10, 0xf, 0xe, 0xd, 0xc, 0xb, 0xa, 9, 8, 7, 6, 5, 4, 3, 2, 1,
    ]);
    private static readonly ConstTable<byte> g_byte_A6D712 = Table<byte>([
        0x10, 0xf, 0xe, 0xd, 0xc, 0xb, 0xa, 9, 8, 7, 6, 5, 4, 3, 2, 1,
    ]);
    private static readonly ConstTable<ushort> g_word_A6D9ED = Table<ushort>([
        0xc, 0xe, 0x10, 0x12, 0x1c, 0x20, 0x28, 0x30,
    ]);
    private static readonly ConstTable<byte> byte_A6BD04 = Table<byte>([
        0x80, 0x80, 0x80, 0, 0xff, 0x80, 0x80, 0xff, 0xff, 0xff, 0x80, 0, 0, 0x80, 0x80, 0x80, 0x80, 0xff, 0xff, 0xff,
        0x80, 0x80, 0, 0x80, 0x80, 0, 0, 0x80,
    ]);
    private static readonly delegate*<void>[] off_A6CB21 =
    [
        &locret_A6CB20, &Ridley_CBC0, &Ridley_Func_71, &Ridley_Func_72, &Ridley_CBC7, &Ridley_CBCE, &Ridley_Func_73,
        &Ridley_Func_74, &Ridley_CBD5,
    ];
    private static byte* g_byte_A6E269 => RomPtr(0xA6E269);
    private static ushort* g_off_A6A4EB => (ushort*)RomPtr(0xA6A4EB);
    private static ushort* g_off_A6A743 => (ushort*)RomPtr(0xA6A743);
    private static ushort* g_off_A6ACDA => (ushort*)RomPtr(0xA6ACDA);
    private static ushort* g_off_A6AD45 => (ushort*)RomPtr(0xA6AD45);
    private static ushort* g_off_A6B965 => (ushort*)RomPtr(0xA6B965);
    private static ushort* g_off_A6B96D => (ushort*)RomPtr(0xA6B96D);
    private static ushort* g_off_A6C7BA => (ushort*)RomPtr(0xA6C7BA);
    private static ushort* g_off_A6C808 => (ushort*)RomPtr(0xA6C808);
    private static ushort* g_off_A6C83A => (ushort*)RomPtr(0xA6C83A);
    private static ushort* g_off_A6C86C => (ushort*)RomPtr(0xA6C86C);
    private static ushort* g_off_A6C89E => (ushort*)RomPtr(0xA6C89E);
    private static ushort* g_off_A6C8D0 => (ushort*)RomPtr(0xA6C8D0);
    private static ushort* g_off_A6DB02 => (ushort*)RomPtr(0xA6DB02);
    private static ushort* g_off_A6EFF5 => (ushort*)RomPtr(0xA6EFF5);
    private static ushort* g_off_A6F001 => (ushort*)RomPtr(0xA6F001);
    private static ushort* g_off_A6F52C => (ushort*)RomPtr(0xA6F52C);
    private static ushort* g_off_A6F72B => (ushort*)RomPtr(0xA6F72B);
    private static ushort* g_off_A6F900 => (ushort*)RomPtr(0xA6F900);
    private static ushort* g_off_A6FC13 => (ushort*)RomPtr(0xA6FC13);
    private static ushort* g_off_A6FD4A => (ushort*)RomPtr(0xA6FD4A);
    private static ushort* g_off_A6FD54 => (ushort*)RomPtr(0xA6FD54);
    private static ushort* g_word_A6AE4D => (ushort*)RomPtr(0xA6AE4D);
    private static ushort* g_word_A6AF2F => (ushort*)RomPtr(0xA6AF2F);
    private static ushort* g_word_A6B00F => (ushort*)RomPtr(0xA6B00F);
    private static ushort* g_word_A6B60D => (ushort*)RomPtr(0xA6B60D);
    private static ushort* g_word_A6B63B => (ushort*)RomPtr(0xA6B63B);
    private static ushort* g_word_A6B6C8 => (ushort*)RomPtr(0xA6B6C8);
    private static ushort* g_word_A6B94D => (ushort*)RomPtr(0xA6B94D);
    private static ushort* g_word_A6B959 => (ushort*)RomPtr(0xA6B959);
    private static ushort* g_word_A6B9D5 => (ushort*)RomPtr(0xA6B9D5);
    private static ushort* g_word_A6B9DB => (ushort*)RomPtr(0xA6B9DB);
    private static ushort* g_word_A6BB48 => (ushort*)RomPtr(0xA6BB48);
    private static ushort* g_word_A6BB4E => (ushort*)RomPtr(0xA6BB4E);
    private static ushort* g_word_A6C1DF => (ushort*)RomPtr(0xA6C1DF);
    private static ushort* g_word_A6C6CE => (ushort*)RomPtr(0xA6C6CE);
    private static ushort* g_word_A6C804 => (ushort*)RomPtr(0xA6C804);
    private static ushort* g_word_A6C836 => (ushort*)RomPtr(0xA6C836);
    private static ushort* g_word_A6C868 => (ushort*)RomPtr(0xA6C868);
    private static ushort* g_word_A6C89A => (ushort*)RomPtr(0xA6C89A);
    private static ushort* g_word_A6C8CC => (ushort*)RomPtr(0xA6C8CC);
    private static ushort* g_word_A6CC12 => (ushort*)RomPtr(0xA6CC12);
    private static ushort* g_word_A6CC18 => (ushort*)RomPtr(0xA6CC18);
    private static ushort* g_word_A6E2AA => (ushort*)RomPtr(0xA6E2AA);
    private static ushort* g_word_A6E30A => (ushort*)RomPtr(0xA6E30A);
    private static ushort* g_word_A6F840 => (ushort*)RomPtr(0xA6F840);
    private static ushort* g_word_A6FC03 => (ushort*)RomPtr(0xA6FC03);
    private static ushort* g_word_A6FC0B => (ushort*)RomPtr(0xA6FC0B);
    private static ushort* g_word_A6FC1B => (ushort*)RomPtr(0xA6FC1B);
    private static ushort* g_word_A6FC23 => (ushort*)RomPtr(0xA6FC23);
    private static ushort* g_word_A6FC2B => (ushort*)RomPtr(0xA6FC2B);
    private static ushort* kRidley_Ilist_DCBA => (ushort*)RomPtr(0xA6DCBA);

    public static void Enemy_GrappleReact_NoInteract_A6()  // 0xA68000
    {
        SwitchEnemyAiToMainAi();
    }

    public static void Enemy_GrappleReact_CancelBeam_A6()  // 0xA6800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalTouchAI_A6()  // 0xA68023
    {
        NormalEnemyTouchAi();
    }

    public static void Enemy_NormalShotAI_A6()  // 0xA6802D
    {
        NormalEnemyShotAi();
    }

    public static void Enemy_NormalFrozenAI_A6()  // 0xA68041
    {
        NormalEnemyFrozenAI();
    }

    public static void Boulder_Init()  // 0xA686F5
    {
        short boulder_parameter_2_high;
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        E->boulder_var_C = 0;
        E->boulder_var_B = 0;
        E->boulder_var_D = 2;
        E->boulder_var_A = Low(Fn.Boulder_Func_1);
        E->boulder_var_04 = E->@base.x_pos;
        ushort y_pos = E->@base.y_pos;
        E->boulder_var_05 = y_pos;
        E->boulder_var_03 = y_pos;
        E->boulder_var_02 = E->@base.y_subpos;
        boulder_parameter_2_high = (byte)(E->boulder_parameter_2 >> 8);
        if ((byte)(E->boulder_parameter_2 >> 8) == 0)
        {
            boulder_parameter_2_high = 1;
            E->boulder_var_07 = 1;
        }
        E->@base.y_pos = (ushort)(E->boulder_var_05 - boulder_parameter_2_high);
        E->boulder_var_00 = (ushort)-(byte)E->boulder_parameter_2;
        E->boulder_var_06 = (byte)E->@base.current_instruction;
        E->@base.current_instruction = addr_kBoulder_Ilist_86A7;
        ushort boulder_parameter_1_high = (byte)(E->boulder_parameter_1 >> 8);
        E->boulder_var_E = boulder_parameter_1_high;
        if (boulder_parameter_1_high == 0)
        {
            E->boulder_var_00 = (ushort)-E->boulder_var_00;
            E->@base.current_instruction = addr_kBoulder_Ilist_86CB;
        }
        E->boulder_var_01 = 2;
        if ((byte)E->boulder_parameter_1 != 0)
            E->boulder_var_01 = 5;
    }

    public static void CallBoulderFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.Boulder_Func_1: Boulder_Func_1(); return;
            case Fn.Boulder_Func_2: Boulder_Func_2(); return;
            case Fn.Boulder_Func_3: Boulder_Func_3(); return;
            case Fn.Boulder_Func_4: Boulder_Func_4(); return;
            case Fn.Boulder_Func_5: Boulder_Func_5(); return;
            case Fn.Boulder_Func_6: Boulder_Func_6(); return;
            default: Unreachable(); break;
        }
    }

    public static void Boulder_Main()  // 0xA68793
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        CallBoulderFunc((uint)(E->boulder_var_A | 0xA60000));
    }

    public static void Boulder_Func_1()  // 0xA6879A
    {
        short SamusEnemyDelta_Y;
        short v3;
        short SamusEnemyDelta_X;
        SamusEnemyDelta_Y = (short)GetSamusEnemyDelta_Y(cur_enemy_index);
        if (SamusEnemyDelta_Y >= 0)
        {
            Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
            if ((short)(SamusEnemyDelta_Y - E->boulder_var_06) < 0)
                if (E->boulder_var_E != 0)
                {
                    SamusEnemyDelta_X = (short)GetSamusEnemyDelta_X(cur_enemy_index);
                    if (SamusEnemyDelta_X < 0 && (short)(SamusEnemyDelta_X - E->boulder_var_00) >= 0)
                    {
                        E->boulder_var_A = Low(Fn.Boulder_Func_2);
                        if (E->boulder_var_07 != 0)
                            E->boulder_var_A = Low(Fn.Boulder_Func_5);
                    }
                }
                else
                {
                    v3 = (short)GetSamusEnemyDelta_X(cur_enemy_index);
                    if (v3 >= 0 && (short)(v3 - E->boulder_var_00) < 0)
                    {
                        E->boulder_var_A = Low(Fn.Boulder_Func_2);
                        if (E->boulder_var_07 != 0)
                            E->boulder_var_A = Low(Fn.Boulder_Func_5);
                    }
                }
        }
    }

    public static void Boulder_Func_2()  // 0xA687ED
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        Boulder_Func_9((ushort)(8 * (byte)(E->boulder_var_C >> 8)));
        if ((short)(E->@base.y_pos - E->boulder_var_05) < 0)
        {
            ushort v1 = (ushort)(E->boulder_var_C + 256);
            E->boulder_var_C = v1;
            if (!Sign16(v1 - 20480))
                E->boulder_var_C = 20480;
        }
        else
        {
            E->@base.y_pos = E->boulder_var_05;
            E->boulder_var_A = Low(Fn.Boulder_Func_3);
            E->boulder_var_C = 0x2000;
        }
    }

    public static void Boulder_Func_3()  // 0xA68832
    {
        short v1;
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        Boulder_Func_9((ushort)(8 * (byte)(E->boulder_var_C >> 8) + 4));
        v1 = (short)(E->boulder_var_C - 256);
        E->boulder_var_C = (ushort)v1;
        if (v1 >= 0)
        {
            ushort v2 = (ushort)(8 * (byte)(E->boulder_var_B >> 8));
            if (E->boulder_var_E != 0)
                v2 += 4;
            Boulder_Func_7(v2);
            ushort v3 = (ushort)(E->boulder_var_B + 32);
            E->boulder_var_B = v3;
            if (!Sign16(v3 - 20480))
                E->boulder_var_B = 20480;
        }
        else
        {
            E->boulder_var_C = 0;
            E->boulder_var_A = Low(Fn.Boulder_Func_4);
        }
    }

    public static void Boulder_Func_4()  // 0xA6888B
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        int v1 = 8 * (byte)(E->boulder_var_C >> 8) >> 1;
        if (Enemy_MoveDown(cur_enemy_index, (int)kCommonEnemySpeeds_Quadratic32[v1 >> 1]) != 0)
        {
            QueueSfx2_Max6(0x42);
            if (E->boulder_var_E == 2)
            {
                E->@base.properties |= kEnemyProps_Deleted;
                *eproj_spawn_pt = new Point16U { x = E->@base.x_pos, y = E->@base.y_pos };
                SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x11);
                QueueSfx2_Max6(0x43);
            }
            else
            {
                E->boulder_var_A = Low(Fn.Boulder_Func_3);
                E->boulder_var_C = g_word_A686F1[E->boulder_var_D - 1];
                if ((--E->boulder_var_D & 0x8000) != 0)
                {
                    E->boulder_var_03 = E->@base.y_pos;
                    E->boulder_var_02 = E->@base.y_subpos;
                    E->boulder_var_A = Low(Fn.Boulder_Func_5);
                }
            }
        }
        else
        {
            E->boulder_var_C += 256;
            ushort v3 = (ushort)(8 * (byte)(E->boulder_var_B >> 8));
            if (E->boulder_var_E != 0)
                v3 += 4;
            Boulder_Func_7(v3);
            ushort v4 = (ushort)(E->boulder_var_B + 32);
            E->boulder_var_B = v4;
            if (!Sign16(v4 - 20480))
                E->boulder_var_B = 20480;
        }
    }

    public static void Boulder_Func_5()  // 0xA68942
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        ushort v2 = (ushort)(8 * (byte)(E->boulder_var_B >> 8));
        int v3 = v2 >> 1;
        Enemy_MoveDown(cur_enemy_index, (int)(kCommonEnemySpeeds_Quadratic32[v3 >> 1] + (uint)(E->boulder_var_01 << 16)));
        E->@base.y_pos -= E->boulder_var_01;
        if (E->boulder_var_E != 0)
            v2 += 4;
        int v4 = v2 >> 1;
        if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (int)kCommonEnemySpeeds_Quadratic32[v4 >> 1]) != 0)
        {
            E->@base.properties |= 0x300;
            E->boulder_var_A = Low(Fn.Boulder_Func_6);
            QueueSfx2_Max6(0x42);
            *eproj_spawn_pt = new Point16U { x = E->@base.x_pos, y = E->@base.y_pos };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0x11);
            QueueSfx2_Max6(0x43);
        }
        else
        {
            ushort v5 = (ushort)(E->boulder_var_B + 64);
            E->boulder_var_B = v5;
            if (!Sign16(v5 - 0x4000))
                E->boulder_var_B = 0x4000;
            if (E->@base.y_pos == E->boulder_var_03 && E->@base.y_subpos == E->boulder_var_02)
                E->boulder_var_01 = 0;
        }
        E->boulder_var_03 = E->@base.y_pos;
        E->boulder_var_02 = E->@base.y_subpos;
    }

    public static void Boulder_Func_6()  // 0xA689FC
    {
    }

    public static void Boulder_Func_7(ushort j)  // 0xA68A00
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        int v3 = j >> 1;
        AddToHiLo(&E->@base.x_pos, &E->@base.x_subpos, (uint)kCommonEnemySpeeds_Quadratic[v3 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v3]);
    }

    public static void Boulder_Func_9(ushort j)  // 0xA68A3A
    {
        Enemy_Boulder* E = Get_Boulder(cur_enemy_index);
        int v3 = j >> 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Quadratic[v3 + 1] << 16 | kCommonEnemySpeeds_Quadratic[v3]);
    }

    public static void SpikeyPlatform_Init()  // 0xA68B2F
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(cur_enemy_index);
        E->@base.current_instruction = addr_kSpikeyPlatform_Ilist_8B29;
        E->spm_var_A = Low(Fn.SpikeyPlatform_Func_1);
        ushort v1 = (ushort)(8 * (byte)E->spm_parameter_1);
        E->spm_var_02 = v1;
        int v2 = v1 >> 1;
        E->spm_var_E = kCommonEnemySpeeds_Linear[v2 + 1];
        E->spm_var_F = kCommonEnemySpeeds_Linear[v2];
        E->spm_var_D = (ushort)(E->@base.y_pos + (byte)(E->spm_parameter_2 >> 8));
        E->spm_var_C = E->@base.y_pos;
        ushort spm_parameter_2_low = (byte)E->spm_parameter_2;
        E->spm_var_00 = spm_parameter_2_low;
        E->spm_var_B = spm_parameter_2_low;
    }

    public static void SpikeyPlatform2ndEnemy_Init()  // 0xA68B85
    {
        int v0 = cur_enemy_index >> 1;
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->x_pos = enemy_drawing_queue[v0 + 91];
        v1->y_pos = (ushort)(enemy_drawing_queue[v0 + 93] + 12);
    }

    public static void SpikeyPlatform2ndEnemy_Main()  // 0xA68B99
    {
        int v0 = cur_enemy_index >> 1;
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->x_pos = enemy_drawing_queue[v0 + 91];
        v1->y_pos = (ushort)(enemy_drawing_queue[v0 + 93] + 12);
    }

    public static void CallSpikeyPlatformFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.SpikeyPlatform_Func_1: SpikeyPlatform_Func_1(); return;
            case Fn.SpikeyPlatform_Func_2: SpikeyPlatform_Func_2(); return;
            case Fn.SpikeyPlatform_Func_3: SpikeyPlatform_Func_3(k); return;
            case Fn.SpikeyPlatform_Func_4: SpikeyPlatform_Func_4(); return;
            default: Unreachable(); break;
        }
    }

    public static void SpikeyPlatform_Main()  // 0xA68BAD
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(cur_enemy_index);
        CallSpikeyPlatformFunc((uint)(E->spm_var_A | 0xA60000), cur_enemy_index);
    }

    public static void SpikeyPlatform_Func_1()  // 0xA68BB4
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(cur_enemy_index);
        if (--E->spm_var_B == 0)
        {
            E->spm_var_B = E->spm_var_00;
            E->spm_var_02 = (ushort)(8 * (byte)E->spm_parameter_1);
            E->spm_var_A = Low(Fn.SpikeyPlatform_Func_2);
        }
    }

    public static void SpikeyPlatform_Func_2()  // 0xA68BDC
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(cur_enemy_index);
        E->spm_var_01 = E->@base.y_pos;
        int v1 = E->spm_var_02 >> 1;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, (uint)kCommonEnemySpeeds_Linear[v1] << 16 | kCommonEnemySpeeds_Linear[v1 + 1]);
        if ((short)(E->@base.y_pos - E->spm_var_D) >= 0)
        {
            E->spm_var_03 = 64;
            E->spm_var_A = Low(Fn.SpikeyPlatform_Func_3);
            E->@base.y_pos = E->spm_var_D;
            QueueSfx2_Max6(0x1B);
        }
        if (SpikeyPlatform_Func_5(cur_enemy_index) != 0)
            extra_samus_y_displacement += (ushort)(E->@base.y_pos - E->spm_var_01);
        short v4 = (short)(E->spm_var_02 + 8);
        if (!Sign16(E->spm_var_02 - 504))
            v4 = 512;
        E->spm_var_02 = (ushort)v4;
    }

    public static void SpikeyPlatform_Func_3(ushort k)  // 0xA68C4A
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(k);
        ushort v2 = (ushort)(E->spm_var_03 - 1);
        E->spm_var_03 = v2;
        if (v2 == 0)
            E->spm_var_A = Low(Fn.SpikeyPlatform_Func_4);
    }

    public static void SpikeyPlatform_Func_4()  // 0xA68C5D
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(cur_enemy_index);
        E->spm_var_01 = E->@base.y_pos;
        AddToHiLo(&E->@base.y_pos, &E->@base.y_subpos, 0xffff8000u);
        if ((short)(E->@base.y_pos - E->spm_var_C) < 0)
        {
            E->spm_var_A = Low(Fn.SpikeyPlatform_Func_1);
            E->@base.y_pos = E->spm_var_C;
        }
        if (SpikeyPlatform_Func_5(cur_enemy_index) != 0)
            extra_samus_y_displacement += (ushort)(E->@base.y_pos - E->spm_var_01);
    }

    public static ushort SpikeyPlatform_Func_5(ushort k)  // 0xA68CA1
    {
        Enemy_SpikeyPlatform* E = Get_SpikeyPlatform(k);
        ushort v2 = abs16((ushort)(samus_x_pos - E->@base.x_pos));
        bool v3 = v2 < samus_x_radius;
        ushort v4 = (ushort)(v2 - samus_x_radius);
        if (!v3 && v4 >= E->@base.x_width)
            return 0;
        if ((short)(samus_y_pos + 5 - E->@base.y_pos) < 0)
        {
            ushort v6 = (ushort)(E->@base.y_pos - (samus_y_pos + 5));
            v3 = v6 < samus_y_radius;
            ushort v7 = (ushort)(v6 - samus_y_radius);
            if (v3 || v7 == E->@base.y_height || v7 < E->@base.y_height)
                return 0xffff;
        }
        return 0;
    }

    public static ushort* FireGeyser_Instr_1(ushort k, ushort* jp)  // 0xA68DAF
    {
        QueueSfx2_Max6(0x61);
        return jp;
    }

    public static ushort* FireGeyser_Instr_2(ushort k, ushort* jp)  // 0xA68E13
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DBB);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DE7;
        E->@base.x_width = 8;
        return jp;
    }

    public static ushort* FireGeyser_Instr_3(ushort k, ushort* jp)  // 0xA68E2D
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DBD);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DE9;
        return jp;
    }

    public static ushort* FireGeyser_Instr_4(ushort k, ushort* jp)  // 0xA68E41
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DBF);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DEB;
        return jp;
    }

    public static ushort* FireGeyser_Instr_5(ushort k, ushort* jp)  // 0xA68E55
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DC1);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DED;
        return jp;
    }

    public static ushort* FireGeyser_Instr_6(ushort k, ushort* jp)  // 0xA68E69
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DC3);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DEF;
        return jp;
    }

    public static ushort* FireGeyser_Instr_7(ushort k, ushort* jp)  // 0xA68E7D
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DC5);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DF1;
        return jp;
    }

    public static ushort* FireGeyser_Instr_8(ushort k, ushort* jp)  // 0xA68E91
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DC7);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DF3;
        return jp;
    }

    public static ushort* FireGeyser_Instr_9(ushort k, ushort* jp)  // 0xA68EA5
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DC9);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DF5;
        return jp;
    }

    public static ushort* FireGeyser_Instr_10(ushort k, ushort* jp)  // 0xA68EB9
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DCB);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DF7;
        return jp;
    }

    public static ushort* FireGeyser_Instr_11(ushort k, ushort* jp)  // 0xA68ECD
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DCD);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DF9;
        return jp;
    }

    public static ushort* FireGeyser_Instr_12(ushort k, ushort* jp)  // 0xA68EE1
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DCF);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DFB;
        return jp;
    }

    public static ushort* FireGeyser_Instr_13(ushort k, ushort* jp)  // 0xA68EF5
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DD1);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DFD;
        return jp;
    }

    public static ushort* FireGeyser_Instr_14(ushort k, ushort* jp)  // 0xA68F09
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DD3);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68DFF;
        return jp;
    }

    public static ushort* FireGeyser_Instr_15(ushort k, ushort* jp)  // 0xA68F1D
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DD5);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E01;
        return jp;
    }

    public static ushort* FireGeyser_Instr_16(ushort k, ushort* jp)  // 0xA68F31
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DD7);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E03;
        return jp;
    }

    public static ushort* FireGeyser_Instr_17(ushort k, ushort* jp)  // 0xA68F45
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DD9);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E05;
        return jp;
    }

    public static ushort* FireGeyser_Instr_18(ushort k, ushort* jp)  // 0xA68F59
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DDB);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E07;
        return jp;
    }

    public static ushort* FireGeyser_Instr_19(ushort k, ushort* jp)  // 0xA68F6D
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DDD);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E09;
        return jp;
    }

    public static ushort* FireGeyser_Instr_20(ushort k, ushort* jp)  // 0xA68F81
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DDF);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E0B;
        return jp;
    }

    public static ushort* FireGeyser_Instr_21(ushort k, ushort* jp)  // 0xA68F95
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DE1);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E0D;
        return jp;
    }

    public static ushort* FireGeyser_Instr_22(ushort k, ushort* jp)  // 0xA68FA9
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DE3);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E0F;
        return jp;
    }

    public static ushort* FireGeyser_Instr_23(ushort k, ushort* jp)  // 0xA68FBD
    {
        ushort v2 = (ushort)(Get_FireGeyser(cur_enemy_index)->fgr_var_D - g_word_A68DE5);
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index + 64);
        E->@base.y_pos = v2;
        E->@base.y_height = g_word_A68E11;
        return jp;
    }

    public static ushort* FireGeyser_Instr_24(ushort k, ushort* jp)  // 0xA68FD1
    {
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index);
        E->fgr_var_C = 1;
        Enemy_FireGeyser* E1 = Get_FireGeyser(cur_enemy_index + 64);
        E1->@base.x_width = 0;
        E1->@base.y_height = 0;
        E->@base.y_pos = E->fgr_var_D;
        E->@base.properties |= kEnemyProps_Invisible;
        E1->@base.properties |= 0x400;
        return jp;
    }

    public static void FireGeyser_Init()  // 0xA68FFC
    {
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index);
        E->@base.current_instruction = addr_kFireGeyser_Ilist_8DA9;
        if (E->fgr_parameter_2 == 0)
        {
            E->@base.current_instruction = addr_kFireGeyser_Ilist_8D1B;
            E->fgr_var_A = Low(Fn.FireGeyser_Func_1);
            E->fgr_var_D = E->@base.y_pos;
            E->@base.x_width = 0;
        }
    }

    public static void CallFireGeyserFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.FireGeyser_Func_1: FireGeyser_Func_1(); return;
            case Fn.FireGeyser_Func_2: FireGeyser_Func_2(); return;
            default: Unreachable(); break;
        }
    }

    public static void FireGeyser_Main()  // 0xA69023
    {
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index);
        if (E->fgr_parameter_2 == 0)
            CallFireGeyserFunc((uint)(E->fgr_var_A | 0xA60000));
    }

    public static void FireGeyser_Func_1()  // 0xA6902F
    {
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index);
        if ((--E->fgr_var_B & 0x8000) != 0)
        {
            E->fgr_var_A = Low(Fn.FireGeyser_Func_2);
            E->fgr_var_C = 0;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->@base.current_instruction = addr_kFireGeyser_Ilist_8D1B;
            E->@base.properties &= 0xfeff;
            Enemy_FireGeyser* E1 = Get_FireGeyser(cur_enemy_index + 64);
            E1->@base.properties &= 0xfbff;
        }
    }

    public static void FireGeyser_Func_2()  // 0xA69062
    {
        Enemy_FireGeyser* E = Get_FireGeyser(cur_enemy_index);
        if (E->fgr_var_C != 0)
        {
            E->fgr_var_B = E->fgr_parameter_1;
            E->@base.properties |= kEnemyProps_Invisible;
            E->fgr_var_A = Low(Fn.FireGeyser_Func_1);
        }
    }

    public static void NuclearWaffle_Init()  // 0xA694C4
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        E->@base.current_instruction = addr_kNuclearWaffle_Ilist_9490;
        E->nwe_var_C = (byte)E->nwe_parameter_1;
        E->nwe_var_D = (byte)(E->nwe_parameter_1 >> 8);
        E->nwe_var_E = (byte)E->nwe_parameter_2;
        ushort nwe_parameter_2_high = (byte)(E->nwe_parameter_2 >> 8);
        E->nwe_var_F = nwe_parameter_2_high;
        E->nwe_var_B = nwe_parameter_2_high;
        E->nwe_var_A = Low(Fn.NuclearWaffle_Func_1);
        int v2 = (ushort)(4 * E->nwe_var_E) >> 1;
        ushort v3 = g_word_A695F6[v2];
        E->nwe_var_23 = v3;
        E->nwe_var_21 = v3;
        E->nwe_var_2E = g_word_A695F6[v2 + 1];
        E->nwe_var_2B = g_word_A695FE[v2];
        E->nwe_var_2C = g_word_A695FE[v2 + 1];
        E->nwe_var_30 = g_word_A69606[v2];
        E->nwe_var_2F = g_word_A69606[v2 + 1];
        ushort v4 = (ushort)(8 * E->nwe_var_C);
        if (E->nwe_var_E == 0)
            v4 += 4;
        int v5 = v4 >> 1;
        E->nwe_var_25 = kCommonEnemySpeeds_Linear[v5];
        E->nwe_var_24 = kCommonEnemySpeeds_Linear[v5 + 1];
        E->nwe_var_26 = E->@base.x_pos;
        E->nwe_var_27 = E->@base.y_pos;
        ushort v6 = (ushort)(E->nwe_var_26 + CosineMult8bit(E->nwe_var_23, E->nwe_var_D));
        E->nwe_var_28 = v6;
        E->@base.x_pos = v6;
        ushort v7 = (ushort)(E->nwe_var_27 + SineMult8bit(E->nwe_var_23, E->nwe_var_D));
        E->nwe_var_29 = v7;
        E->@base.y_pos = v7;
        ushort v8 = 8;
        E->nwe_var_2A = 8;
        do
        {
            SpawnEprojWithGfx(v8, cur_enemy_index, addr_kEproj_NuclearWaffleBody);
            v8 = (ushort)(E->nwe_var_2A - 2);
            E->nwe_var_2A = v8;
        }
        while (v8 != 0);
        E->nwe_var_2A = 6;
        ushort v15;
        do
        {
            ushort v13 = (ushort)(E->@base.vram_tiles_index | E->@base.palette_index);
            E->nwe_var_34 = v13;
            ushort r18 = CreateSpriteAtPos(E->@base.x_pos, E->@base.y_pos, 43, v13);
            Get_NuclearWaffle(cur_enemy_index + E->nwe_var_2A)->nwe_var_10 = r18;
            v15 = (ushort)(E->nwe_var_2A - 2);
            E->nwe_var_2A = v15;
        }
        while (v15 != 0);
    }

    public static void CallNuclearWaffleFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.NuclearWaffle_Func_1: NuclearWaffle_Func_1(); return;
            case Fn.NuclearWaffle_Func_2: NuclearWaffle_Func_2(); return;
            default: Unreachable(); break;
        }
    }

    public static void NuclearWaffle_Main()  // 0xA6960E
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        CallNuclearWaffleFunc((uint)(E->nwe_var_A | 0xA60000));
    }

    public static void NuclearWaffle_Func_1()  // 0xA69615
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        if ((--E->nwe_var_B & 0x8000) != 0)
        {
            E->nwe_var_B = E->nwe_var_F;
            E->nwe_var_21 = E->nwe_var_23;
            E->nwe_var_A = Low(Fn.NuclearWaffle_Func_2);
            E->nwe_var_33 = 0;
            E->nwe_var_08 = 0;
            E->nwe_var_09 = 0;
            E->nwe_var_0A = 0;
            E->nwe_var_0B = 0;
            E->nwe_var_0C = 0;
            E->nwe_var_0D = 0;
            E->nwe_var_0E = 0;
            E->nwe_var_0F = 0;
            E->nwe_var_18 = 0;
            E->nwe_var_19 = 0;
            E->nwe_var_1A = 0;
            E->nwe_var_1B = 0;
            E->nwe_var_1C = 0;
            E->nwe_var_1D = 0;
            E->nwe_var_1E = 0;
            E->nwe_var_1F = 0;
            E->@base.properties |= kEnemyProps_ProcessedOffscreen;
        }
    }

    public static void NuclearWaffle_Func_2()  // 0xA69682
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        ushort varE32 = E->nwe_var_D;
        PairU16 pair = NuclearWaffle_Func_6(E->nwe_var_21);
        ushort v8 = pair.j;
        if (pair.j != E->nwe_var_33)
        {
            CreateSpriteAtPos(E->@base.x_pos, E->@base.y_pos, 46, E->nwe_var_34);
            CreateSpriteAtPos(E->@base.x_pos, E->@base.y_pos, (ushort)(pair.k + 44), E->nwe_var_34);
            NuclearWaffle_Func_7(pair.j);
        }
        E->nwe_var_33 = v8;
        ushort tmp;
        ushort v4 = NuclearWaffle_Func_5(E->nwe_var_21, &tmp);
        E->@base.x_pos = (ushort)(E->nwe_var_26 + CosineMult8bit(v4, E->nwe_var_D));
        ushort v5 = NuclearWaffle_Func_5(E->nwe_var_21, &tmp);
        E->@base.y_pos = (ushort)(E->nwe_var_27 + SineMult8bit(v5, E->nwe_var_D));
        NuclearWaffle_Func_3(varE32);
        NuclearWaffle_Func_4(varE32);
        AddToHiLo(&E->nwe_var_21, &E->nwe_var_20, (uint)E->nwe_var_25 << 16 | E->nwe_var_24);
    }

    public static void NuclearWaffle_Func_3(ushort varE32)  // 0xA69721
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        ushort v12;
        E->nwe_var_2A = 8;
        ushort R36 = (ushort)(E->nwe_var_2C + E->nwe_var_21);
        ushort r28;
        do
        {
            R36 -= E->nwe_var_2B;
            Enemy_NuclearWaffle* ET = Get_NuclearWaffle(cur_enemy_index + E->nwe_var_2A);
            ushort nwe_var_00 = ET->nwe_var_00;
            PairU16 pair = NuclearWaffle_Func_6(R36);
            ushort v13 = pair.j;
            if (pair.j != ET->nwe_var_08)
            {
                int v5 = nwe_var_00 >> 1;
                CreateSpriteAtPos(eproj_x_pos[v5], eproj_y_pos[v5], 46, E->nwe_var_34);
                CreateSpriteAtPos(eproj_x_pos[v5], eproj_y_pos[v5], (ushort)(pair.k + 44), E->nwe_var_34);
                NuclearWaffle_Func_7(pair.j);
            }
            ET->nwe_var_08 = v13;
            ushort v7 = NuclearWaffle_Func_5(R36, &r28);
            int v10 = nwe_var_00 >> 1;
            eproj_x_pos[v10] = (ushort)(E->nwe_var_26 + CosineMult8bit(v7, varE32));
            ushort v11 = NuclearWaffle_Func_5(R36, &r28);
            eproj_y_pos[v10] = (ushort)(E->nwe_var_27 + SineMult8bit(v11, varE32));
            v12 = (ushort)(E->nwe_var_2A - 2);
            E->nwe_var_2A = v12;
        }
        while (v12 != 0);
        if (r28 != 0)
        {
            E->nwe_var_A = Low(Fn.NuclearWaffle_Func_1);
            E->@base.properties &= 0xf7ff;
        }
    }

    public static void NuclearWaffle_Func_4(ushort varE32)  // 0xA697E9
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        E->nwe_var_2A = 6;
        ushort R36 = E->nwe_var_21;
        ushort v12;
        ushort r28 = 0;
        do
        {
            R36 -= E->nwe_var_2B;
            Enemy_NuclearWaffle* ET = Get_NuclearWaffle(cur_enemy_index + E->nwe_var_2A);
            ushort nwe_var_10 = ET->nwe_var_10;
            PairU16 pair = NuclearWaffle_Func_6(R36);
            ushort v13 = pair.j;
            if (pair.j != ET->nwe_var_18)
            {
                ushort r38 = E->nwe_var_34;
                int v5 = nwe_var_10 >> 1;
                CreateSpriteAtPos(sprite_x_pos[v5], sprite_y_pos[v5], 46, r38);
                CreateSpriteAtPos(sprite_x_pos[v5], sprite_y_pos[v5], (ushort)(pair.k + 44), r38);
                NuclearWaffle_Func_7(pair.j);
            }
            ET->nwe_var_18 = v13;
            ushort v6 = NuclearWaffle_Func_5(R36, &r28);
            ushort v7 = CosineMult8bit(v6, varE32);
            ushort R32 = (ushort)(E->nwe_var_26 + v7);
            ushort v9 = NuclearWaffle_Func_5(R36, &r28);
            ushort R34 = (ushort)(E->nwe_var_27 + SineMult8bit(v9, varE32));
            sprite_x_pos[nwe_var_10 >> 1] = R32;
            sprite_y_pos[nwe_var_10 >> 1] = R34;
            v12 = (ushort)(E->nwe_var_2A - 2);
            E->nwe_var_2A = v12;
        }
        while (v12 != 0);
    }

    public static ushort NuclearWaffle_Func_5(ushort a, ushort* r28_out)  // 0xA698AD
    {
        Enemy_NuclearWaffle* E = null;
        *r28_out = 0;
        E = Get_NuclearWaffle(cur_enemy_index);
        if (E->nwe_var_E != 0)
            goto end_1;
        if ((short)(a - E->nwe_var_2E) >= 0)
        {
            if ((short)(a - E->nwe_var_23) < 0)
                return a;
            return E->nwe_var_23;
        }
        LABEL_8:
        ++*r28_out;
        return E->nwe_var_2E;
        end_1:
        ;
        if ((short)(a - E->nwe_var_2E) >= 0)
            goto LABEL_8;
        if ((short)(a - E->nwe_var_23) < 0)
            return E->nwe_var_23;
        return a;
    }

    public static PairU16 NuclearWaffle_Func_6(ushort a)  // 0xA698E7
    {
        Enemy_NuclearWaffle* E = Get_NuclearWaffle(cur_enemy_index);
        if (E->nwe_var_E != 0)
        {
            if ((short)(a - E->nwe_var_2F) >= 0)
                return new PairU16 { k = 1, j = 2 };
            else if ((short)(a - E->nwe_var_30) >= 0)
                return new PairU16 { k = 0, j = 1 };
            else
                return new PairU16 { k = 0, j = 0 };
        }
        else if ((short)(a - E->nwe_var_2F) < 0)
            return new PairU16 { k = 0, j = 2 };
        else if ((short)(a - E->nwe_var_30) < 0)
            return new PairU16 { k = 1, j = 1 };
        else
            return new PairU16 { k = 0, j = 0 };
    }

    public static void NuclearWaffle_Func_7(ushort r30)  // 0xA6993F
    {
        if (r30 != 2)
            QueueSfx2_Max6(0x5E);
    }

    public static void FakeKraid_Init()  // 0xA69A58
    {
        ushort v0 = (ushort)((random_number & 3) + 2);
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        E->fkd_var_D = v0;
        E->fkd_var_E = v0;
        v0 += 64;
        E->fkd_var_03 = v0;
        v0 += 32;
        E->fkd_var_04 = v0;
        E->fkd_var_05 = (ushort)(v0 - 48);
        E->fkd_var_07 = 0;
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->fkd_var_B = 0xfffc;
        E->fkd_var_C = 0xfffc;
        ushort v2 = addr_stru_A699AE;
        if ((short)(E->@base.x_pos - samus_x_pos) < 0)
        {
            E->fkd_var_B = 4;
            E->fkd_var_C = 4;
            v2 = addr_stru_A699FC;
        }
        E->@base.current_instruction = v2;
    }

    public static void FakeKraid_Main()  // 0xA69AC2
    {
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        ushort fkd_var_07 = E->fkd_var_07;
        ushort v3 = (ushort)(fkd_var_07 + 2);
        if (!Sign16(fkd_var_07 - 4))
            v3 = 0;
        E->fkd_var_07 = v3;
        FakeKraid_Func_1(cur_enemy_index, fkd_var_07);
    }

    public static void FakeKraid_Func_1(ushort k, ushort j)  // 0xA69ADC
    {
        Enemy_FakeKraid* ET = Get_FakeKraid(k + j);
        ushort fkd_var_03 = ET->fkd_var_03;
        if (fkd_var_03 != 0)
            ET->fkd_var_03 = (ushort)(fkd_var_03 - 1);
        else
        {
            ET->fkd_var_03 = (ushort)((random_number & 0x3F) + 16);
            Enemy_FakeKraid* E = Get_FakeKraid(k);
            E->fkd_var_06 = j;
            ushort v6 = addr_kEproj_MiniKraidSpikesLeft;
            short fkd_var_C = (short)E->fkd_var_C;
            if (fkd_var_C >= 0)
                v6 = addr_kEproj_MiniKraidSpikesRight;
            SpawnEprojWithGfx(0, k, v6);
            if (CheckIfEnemyIsOnScreen() == 0)
                QueueSfx2_Max6(0x3F);
        }
    }

    public static ushort* FakeKraid_Instr_2(ushort k, ushort* jp)  // 0xA69B26
    {
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        if (E->fkd_var_E != 0)
            --E->fkd_var_E;
        if (E->fkd_var_D-- == 1)
            E->fkd_var_D = (ushort)((random_number & 3) + 7);
        else if (Enemy_MoveRight_IgnoreSlopes(cur_enemy_index, (short)E->fkd_var_B << 16) == 0)
            goto LABEL_7;
        E->fkd_var_B = (ushort)-E->fkd_var_B;
        LABEL_7:
        E->fkd_var_C = 0xfffc;
        if ((short)(E->@base.x_pos - samus_x_pos) < 0)
            E->fkd_var_C = 4;
        return jp;
    }

    public static ushort* FakeKraid_Instr_1(ushort k, ushort* jp)  // 0xA69B74
    {
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        if (E->fkd_var_E != 0)
        {
            if ((E->fkd_var_C & 0x8000) != 0)
            {
                if ((Get_FakeKraid(cur_enemy_index)->fkd_var_B & 0x8000) == 0)
                    return (ushort*)(nuint)(addr_stru_A699C6);
                return (ushort*)(nuint)(addr_stru_A699AE);
            }
            else
            {
                if ((E->fkd_var_B & 0x8000) != 0)
                    return (ushort*)(nuint)(addr_stru_A69A14);
                return (ushort*)(nuint)(addr_stru_A699FC);
            }
        }
        else
        {
            E->fkd_var_E = (ushort)((random_number & 3) + 3);
            if ((E->fkd_var_C & 0x8000) != 0)
                return (ushort*)(nuint)(addr_kFakeKraid_Ilist_99DC);
            return (ushort*)(nuint)(addr_kFakeKraid_Ilist_9A2A);
        }
    }

    public static ushort* FakeKraid_Instr_3(ushort k, ushort* jp)  // 0xA69BB2
    {
        if (CheckIfEnemyIsOnScreen() == 0)
            QueueSfx2_Max6(0x16);
        return jp;
    }

    public static ushort* FakeKraid_Instr_4(ushort k, ushort* jp)  // 0xA69BC4
    {
        FakeKraid_InstrHelper_45(k, 0, 0xFFFC);
        return jp;
    }

    public static void FakeKraid_InstrHelper_45(ushort k, ushort j, ushort a)  // 0xA69BCB
    {
        ushort ka = cur_enemy_index;
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        E->fkd_var_02 = a;
        int v5 = j >> 1;
        E->fkd_var_00 = g_word_A69A48[v5];
        ushort v6 = g_word_A69A48[v5 + 1];
        E->fkd_var_01 = v6;
        SpawnEprojWithGfx(v6, cur_enemy_index, addr_kEproj_MiniKraidSpit);
        E->fkd_var_00 = g_word_A69A48[v5 + 2];
        ushort v8 = g_word_A69A48[v5 + 3];
        E->fkd_var_01 = v8;
        SpawnEprojWithGfx(v8, ka, addr_kEproj_MiniKraidSpit);
    }

    public static ushort* FakeKraid_Instr_5(ushort k, ushort* jp)  // 0xA69C02
    {
        FakeKraid_InstrHelper_45(k, 8, 4);
        return jp;
    }

    public static void FakeKraid_Touch()  // 0xA69C22
    {
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        special_death_item_drop_x_origin_pos = E->@base.x_pos;
        special_death_item_drop_y_origin_pos = E->@base.y_pos;
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
        FakeKraid_9C50();
    }

    public static void FakeKraid_Shot()  // 0xA69C39
    {
        Enemy_FakeKraid* E = Get_FakeKraid(cur_enemy_index);
        special_death_item_drop_x_origin_pos = E->@base.x_pos;
        special_death_item_drop_y_origin_pos = E->@base.y_pos;
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        FakeKraid_9C50();
    }

    public static void FakeKraid_9C50()  // 0xA69C50
    {
        if (Get_FakeKraid(cur_enemy_index)->@base.health == 0)
        {
            EnemyDeathAnimation(cur_enemy_index, 3);
            Enemy_ItemDrop_MiniKraid(cur_enemy_index);
        }
    }

    public static void CeresRidley_Init()  // 0xA6A0F5
    {
        short v4;
        short v8;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((boss_bits_for_area[area_index] & 1) != 0)
            E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Deleted | kEnemyProps_Invisible;
        else
        {
            for (int i = 4094; i >= 0; i -= 2)
                tilemap_stuff[i >> 1] = 0;
            DisableMinimapAndMarkBossRoomAsExplored();
            E->cry_parameter_1 = 0;
            E->cry_parameter_2 = 0;
            Ridley_Func_99(addr_kRidley_Ilist_E538);
            E->@base.palette_index = 3584;
            E->cry_var_0C = 3584;
            E->@base.extra_properties |= 4;
            E->cry_var_01 = 0;
            E->cry_var_0D = 0;
            earthquake_type = 0;
            earthquake_timer = 0;
            Ridley_Func_92();
            Ridley_Func_117();
            if (area_index == 2)
            {
                E->@base.properties |= kEnemyProps_BlockPlasmaBeam | kEnemyProps_Tangible;
                E->@base.x_pos = 96;
                E->@base.y_pos = 394;
                E->cry_var_A = Low(Fn.CeresRidley_Func_3);
                E->cry_var_B = 0;
                E->cry_var_C = 0;
                E->@base.layer = 5;
                E->cry_var_01 = 0;
                E->cry_var_02 = 1;
                E->cry_var_20 = 64;
                E->cry_var_21 = 416;
                E->cry_var_22 = 64;
                E->cry_var_23 = 224;
                E->cry_var_10 = 2;
                E->cry_var_1C = 120;
                WriteColorsToTargetPalette(0xa6, 0x140, addr_word_A6E1CF, 0x20);
                ushort v3 = 0;
                v4 = 15;
                do
                {
                    int v5 = v3 >> 1;
                    target_palettes[v5 + 113] = 0;
                    target_palettes[v5 + 241] = 0;
                    v3 += 2;
                    --v4;
                }
                while (v4 != 0);
            }
            else
            {
                E->@base.properties |= kEnemyProps_BlockPlasmaBeam | kEnemyProps_Tangible;
                E->@base.x_pos = 186;
                E->@base.y_pos = 169;
                ceres_status = 0;
                E->cry_var_10 = 0;
                E->cry_var_02 = 0;
                tilemap_stuff[1] = 1;
                E->cry_var_1C = 15;
                E->cry_var_A = Low(Fn.CeresRidley_Func_3);
                E->cry_var_B = 0;
                E->cry_var_C = 0;
                E->cry_var_20 = 0xffe0;
                E->cry_var_21 = 176;
                E->cry_var_22 = 40;
                E->cry_var_23 = 224;
                WriteColorsToTargetPalette(0xa6, 0x140, addr_word_A6E16F, 0x20);
                ushort v7 = 482;
                v8 = 15;
                do
                {
                    target_palettes[v7 >> 1] = 0;
                    v7 += 2;
                    --v8;
                }
                while (v8 != 0);
                E->cry_var_03 = addr_kBabyMetroid_Ilist_BF31;
                E->cry_var_04 = 1;
                gRam8800_Default(0)->var_40 = Low(Fn.Ridley_Func_50);
                E->cry_var_07 = 5;
                QueueMusic_Delayed8(0);
            }
        }
    }

    public static void CallRidleyFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.CeresRidley_Func_2: CeresRidley_Func_2(); return;
            case Fn.CeresRidley_Func_3: CeresRidley_Func_3(); return;
            case Fn.CeresRidley_A377: CeresRidley_A377(); return;
            case Fn.CeresRidley_Func_4: CeresRidley_Func_4(); return;
            case Fn.CeresRidley_Func_5: CeresRidley_Func_5(); return;
            case Fn.CeresRidley_Func_6: CeresRidley_Func_6(); return;
            case Fn.CeresRidley_Func_7: CeresRidley_Func_7(); return;
            case Fn.CeresRidley_Func_9: CeresRidley_Func_9(); return;
            case Fn.CeresRidley_Func_10: CeresRidley_Func_10(); return;
            case Fn.CeresRidley_Func_11: CeresRidley_Func_11(); return;
            case Fn.CeresRidley_Func_13: CeresRidley_Func_13(); return;
            case Fn.CeresRidley_A7F9: CeresRidley_A7F9(); return;
            case Fn.CeresRidley_Func_14: CeresRidley_Func_14(); return;
            case Fn.CeresRidley_Func_15: CeresRidley_Func_15(); return;
            case Fn.CeresRidley_Func_16: CeresRidley_Func_16(); return;
            case Fn.CeresRidley_Func_17: CeresRidley_Func_17(); return;
            case Fn.CeresRidley_Func_18: CeresRidley_Func_18(); return;
            case Fn.CeresRidley_Func_19: CeresRidley_Func_19(); return;
            case Fn.CeresRidley_Func_20: CeresRidley_Func_20(); return;
            case Fn.CeresRidley_Func_21: CeresRidley_Func_21(); return;
            case Fn.CeresRidley_Func_22: CeresRidley_Func_22(); return;
            case Fn.CeresRidley_Func_23: CeresRidley_Func_23(); return;
            case Fn.CeresRidley_Func_24: CeresRidley_Func_24(); return;
            case Fn.nullsub_233: return;
            case Fn.CeresRidley_Func_26: CeresRidley_Func_26(); return;
            case Fn.Ridley_Func_3: Ridley_Func_3(); return;
            case Fn.Ridley_Func_3b: Ridley_Func_3b(); return;
            case Fn.Ridley_Func_5: Ridley_Func_5(); return;
            case Fn.Ridley_Func_6: Ridley_Func_6(); return;
            case Fn.Ridley_Func_8: Ridley_Func_8(); return;
            case Fn.Ridley_B455: Ridley_B455(); return;
            case Fn.Ridley_Func_9: Ridley_Func_9(); return;
            case Fn.Ridley_Func_10: Ridley_Func_10(); return;
            case Fn.Ridley_Func_11: Ridley_Func_11(); return;
            case Fn.Ridley_Func_12: Ridley_Func_12(); return;
            case Fn.Ridley_Func_13: Ridley_Func_13(); return;
            case Fn.Ridley_Func_14: Ridley_Func_14(); return;
            case Fn.Ridley_Func_15: Ridley_Func_15(); return;
            case Fn.Ridley_Func_16: Ridley_Func_16(); return;
            case Fn.Ridley_Func_19: Ridley_Func_19(); return;
            case Fn.Ridley_Func_20: Ridley_Func_20(); return;
            case Fn.Ridley_Func_21: Ridley_Func_21(); return;
            case Fn.Ridley_Func_22: Ridley_Func_22(); return;
            case Fn.Ridley_Func_33: Ridley_Func_33(); return;
            case Fn.Ridley_Func_33b: Ridley_Func_33b(); return;
            case Fn.Ridley_Func_34: Ridley_Func_34(); return;
            case Fn.Ridley_Func_35: Ridley_Func_35(); return;
            case Fn.Ridley_Func_36: Ridley_Func_36(); return;
            case Fn.Ridley_Func_43: Ridley_Func_43(); return;
            case Fn.Ridley_Func_44: Ridley_Func_44(); return;
            case Fn.Ridley_Func_45: Ridley_Func_45(); return;
            case Fn.Ridley_Func_46: Ridley_Func_46(); return;
            case Fn.Ridley_Func_47: Ridley_Func_47(); return;
            case Fn.Ridley_Func_54: Ridley_Func_54(); return;
            case Fn.Ridley_Func_63: Ridley_Func_63(); return;
            case Fn.Ridley_C53E: Ridley_C53E(); return;
            case Fn.Ridley_C551: Ridley_C551(); return;
            case Fn.Ridley_Func_64: Ridley_Func_64(); return;
            case Fn.Ridley_Func_65: Ridley_Func_65(); return;
            case Fn.Ridley_Func_66: Ridley_Func_66(); return;
            case Fn.Ridley_Func_67: Ridley_Func_67(); return;
            case Fn.nullsub_349: return;
            default: Unreachable(); break;
        }
    }

    public static void CeresRidley_Main()  // 0xA6A288
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->@base.health = 0x7FFF;
        CallRidleyFunc((uint)(E->cry_var_A | 0xA60000));
        if (ceres_status == 0)
        {
            if (Get_CeresRidley(0)->cry_var_02 != 0)
            {
                Ridley_Func_102();
                Ridley_Func_112();
                Ridley_Func_115();
                CeresRidley_Func_1();
                Ridley_Func_70();
                Ridley_Func_101();
                Ridley_Func_118();
                sub_A6DB2A();
                Ridley_Func_120();
            }
            Ridley_A2DC();
        }
    }

    public static void CeresRidley_Func_1()  // 0xA6A2BD
    {
        if (random_number >= 0xFF00)
            tilemap_stuff[15] = (ushort)((random_number & 0xF) + 8);
    }

    public static void CeresRidley_Hurt()  // 0xA6A2D3
    {
        Ridley_Func_102();
        sub_A6DB2A();
        Ridley_Func_120();
        Ridley_A2DC();
    }

    public static void Ridley_A2DC()  // 0xA6A2DC
    {
        Ridley_Func_49();
        if (Get_CeresRidley(0)->cry_var_02 != 0)
            mov24(Ptr(ref enemy_gfx_drawn_hook), 0xA6A2F2);
        else
            Ridley_A2F2();
    }

    private static readonly ConstTable<short> g_word_A6A321 = Table<short>([0, -1024, -4, -1]);
    public static void Ridley_A2F2()  // 0xA6A2F2
    {
        if (ceres_status == 0)
            DrawBabyMetroid_0();
        Enemy_CeresRidley* E = Get_CeresRidley(0x40);
        if (E->cry_var_B != 0)
        {
            DrawSpritemap(0xA6, addr_kCeresRidley_Sprmap_A329, (ushort)(E->@base.x_pos + g_word_A6A321[earthquake_timer & 3]), E->@base.y_pos, 1024);
        }
    }

    public static void CeresRidley_Func_2()  // 0xA6A354
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_B = 0;
        E->cry_var_C = 0;
    }

    public static void CeresRidley_Func_3()  // 0xA6A35B
    {
        short v1;
        if (door_transition_flag_enemies != 0)
        {
        }
        else
        {
            Enemy_CeresRidley* E = Get_CeresRidley(0);
            E->cry_var_A = Low(Fn.CeresRidley_A377);
            v1 = 512;
            if (area_index == 2)
                v1 = 170;
            E->cry_var_F = (ushort)v1;
            CeresRidley_A377();
        }
    }

    public static void CeresRidley_A377()  // 0xA6A377
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_4);
            E->cry_var_E = 0;
            E->cry_var_F = 0;
        }
    }

    public static void CeresRidley_Func_4()  // 0xA6A389
    {
        short v2;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((E->cry_var_E & 0x8000) == 0)
        {
            ushort cry_var_E = E->cry_var_E;
            if (++E->cry_var_F != 0)
            {
                E->cry_var_F = 0;
                v2 = g_byte_A6E269[cry_var_E];
                if (v2 == 255)
                {
                    E->cry_var_E = 0;
                    E->cry_var_A = Low(Fn.CeresRidley_Func_5);
                    E->cry_var_02 = 1;
                }
                else
                {
                    E->cry_var_E = (ushort)(cry_var_E + 1);
                    int v3 = (ushort)(6 * v2) >> 1;
                    palette_buffer[252] = g_word_A6E2AA[v3];
                    palette_buffer[253] = g_word_A6E2AA[v3 + 1];
                    palette_buffer[254] = g_word_A6E2AA[v3 + 2];
                }
            }
        }
    }

    public static void CeresRidley_Func_5()  // 0xA6A3DF
    {
        short v2;
        short v5;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if (++E->cry_var_F >= 2)
        {
            E->cry_var_F = 0;
            ushort cry_var_E = E->cry_var_E;
            ushort r18 = 290;
            ushort r20 = 482;
            v2 = 11;
            do
            {
                v5 = v2;
                ushort v3 = g_word_A6E30A[cry_var_E >> 1];
                palette_buffer[r18 >> 1] = v3;
                palette_buffer[r20 >> 1] = v3;
                cry_var_E += 2;
                r18 += 2;
                r20 += 2;
                v2 = (short)(v5 - 1);
            }
            while (v5 != 1);
            if (cry_var_E >= 0x160)
            {
                if (area_index == 2)
                    E->@base.layer = 2;
                E->@base.properties &= 0xfbff;
                E->cry_var_E = 0;
                E->cry_var_A = Low(Fn.CeresRidley_Func_6);
                E->cry_var_F = 4;
                QueueMusic_Delayed8(5);
            }
            else
                E->cry_var_E = cry_var_E;
        }
    }

    public static void CeresRidley_Func_6()  // 0xA6A455
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            Ridley_Func_99(addr_kRidley_Ilist_E690);
            E->cry_var_F = 0;
            E->cry_var_A = Low(Fn.CeresRidley_Func_7);
            if (area_index != 2)
                E->cry_var_F = 252;
        }
    }

    public static void CeresRidley_Func_7()  // 0xA6A478
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if (area_index == 2)
        {
            bool v1 = (--E->cry_var_F & 0x8000) != 0;
            if (!v1)
                return;
            E->cry_var_F = 2;
            ushort v2 = (ushort)(E->cry_var_E + 1);
            E->cry_var_E = v2;
            if ((CeresRidley_Func_8((ushort)(v2 - 1)) & 1) == 0)
                return;
            fx_target_y_pos = 440;
            fx_y_vel = 0xffa0;
            fx_timer = 32;
        }
        else
        {
            bool v1 = (--E->cry_var_F & 0x8000) != 0;
            if (!v1)
                return;
        }
        E->cry_var_E = 0;
        Ridley_Func_99(addr_kRidley_Ilist_E91D);
        E->cry_var_08 = 8;
        E->cry_var_09 = 8;
        Ridley_Func_95();
        tilemap_stuff[0] = 1;
        E->cry_var_A = Low(Fn.CeresRidley_Func_2);
    }

    public static byte CeresRidley_Func_8(ushort a)  // 0xA6A4D6
    {
        ushort v1 = g_off_A6A4EB[a];
        if (v1 == 0)
            return 1;
        WriteColorsToPalette(0xE2, 0xa6, v1, 0xE);
        return 0;
    }

    public static void CeresRidley_Func_9()  // 0xA6A6AF
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_C -= 16;
        if (Sign16(E->@base.y_pos - 112))
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_10);
            CeresRidley_Func_10();
        }
    }

    public static void CeresRidley_Func_10()  // 0xA6A6C8
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_C += 20;
        if (Sign16(E->@base.y_pos - 80))
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_11);
            E->cry_var_01 = 1;
        }
    }

    public static void CeresRidley_Func_11()  // 0xA6A6E8
    {
        ushort v1;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if (E->cry_var_0D >= 0x64)
        {
            E->cry_var_01 = 0;
            E->cry_var_A = Low(Fn.Ridley_Func_44);
            Ridley_Func_44();
        }
        else if (Sign16(samus_health - 30))
        {
            E->cry_var_01 = 0;
            E->cry_var_A = Low(Fn.CeresRidley_Func_22);
            CeresRidley_Func_22();
        }
        else if ((CeresRidley_Func_12() & 1) == 0 || After(v1 = (ushort)(E->cry_var_00 + 1), After(E->cry_var_00 = v1, v1 >= 0x7C)))
        {
            E->cry_var_A = g_off_A6A743[random_number & 0xF];
            E->cry_var_00 = 0;
        }
    }

    public static byte CeresRidley_Func_12()  // 0xA6A763
    {
        Rect16U rect = new Rect16U { x = 192, y = 100, w = 8, h = 8 };
        Ridley_Func_106(0, 0, rect.x, rect.y);
        return Shitroid_Func_2(0, rect);
    }

    public static void CeresRidley_Func_13()  // 0xA6A782
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        ushort v1 = abs16(E->cry_var_C);
        if (v1 < 0x80)
            v1 = 128;
        E->cry_var_C = (ushort)(Sign16(E->cry_var_C) ? -v1 : v1);
        Ridley_Func_106(0, 0, E->@base.x_pos, 88);
        if (Sign16(E->@base.y_pos - 80))
        {
            ushort v3 = (ushort)(E->cry_var_00 + 1);
            E->cry_var_00 = v3;
            if (v3 >= 0x30)
                E->cry_var_A = Low(Fn.CeresRidley_Func_16);
        }
        else if (Sign16(E->@base.y_pos - 128))
        {
            E->cry_var_17 = E->@base.x_pos;
            E->cry_var_18 = E->@base.y_pos;
            Ridley_Func_99(addr_kRidley_Ilist_E73A);
            E->cry_var_A = addr_loc_A6A7F9;
            E->cry_var_00 = 224;
            CeresRidley_A7F9();
        }
    }

    public static void CeresRidley_A7F9()  // 0xA6A7F9
    {
        ushort r22 = (ushort)(Sign16(random_number) ? -(random_number & 7) : random_number & 7);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        ushort r18 = (ushort)(E->cry_var_17 + r22);
        ushort r20 = (ushort)(E->cry_var_18 + r22);
        Ridley_Func_106(0, 0, r18, r20);
        short v4 = (short)(E->cry_var_00 - 1);
        E->cry_var_00 = (ushort)v4;
        if (v4 < 0)
        {
            E->cry_var_00 = 0;
            E->cry_var_A = Low(Fn.CeresRidley_Func_11);
        }
    }

    public static void CeresRidley_Func_14()  // 0xA6A83C
    {
        Ridley_Func_99(addr_kRidley_Ilist_E548);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_A = Low(Fn.CeresRidley_Func_15);
        E->cry_var_F = 64;
        CeresRidley_Func_15();
    }

    public static void CeresRidley_Func_15()  // 0xA6A84E
    {
        bool v2;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        ushort r18 = samus_x_pos;
        ushort v0 = (ushort)(samus_y_pos - 68);
        if (Sign16(samus_y_pos - 132))
            v0 = 64;
        ushort r20 = v0;
        Ridley_Func_106(0, 0xD, r18, r20);
        Rect16U rect = new Rect16U { x = r18, y = r20, w = 2, h = 2 };
        if (Shitroid_Func_2(0, rect) == 0 || After(v2 = (short)(E->cry_var_F - 1) < 0, After(--E->cry_var_F, v2)))
        {
            E->cry_var_00 = 0;
            E->cry_var_A = Low(Fn.CeresRidley_Func_11);
        }
    }

    public static void CeresRidley_Func_16()  // 0xA6A88D
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_A = Low(Fn.CeresRidley_Func_17);
        E->cry_var_F = 10;
        E->cry_var_0A = 0;
        tilemap_stuff[1] = 0;
        CeresRidley_Func_17();
    }

    public static void CeresRidley_Func_17()  // 0xA6A8A4
    {
        Ridley_Func_106(0, 1, 192, 80);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if (Sign16(E->@base.y_pos - 96))
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_18);
            E->cry_var_F = 10;
            E->cry_var_0A = 0;
        }
    }

    public static void CeresRidley_Func_18()  // 0xA6A8D4
    {
        Ridley_Func_111(0xffe0, 0xfc00, 768);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_19);
            E->cry_var_F = 36;
        }
    }

    public static void CeresRidley_Func_19()  // 0xA6A8F8
    {
        Ridley_Func_111(0xfe00, 0xc000, 768);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_20);
            E->cry_var_F = 28;
            tilemap_stuff[2] = 1;
        }
    }

    public static void CeresRidley_Func_20()  // 0xA6A923
    {
        Ridley_Func_111(0xfe00, 0x8800, 768);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_21);
            E->cry_var_F = 1;
        }
    }

    public static void CeresRidley_Func_21()  // 0xA6A947
    {
        Ridley_Func_111(0xfd00, 0x8800, 768);
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            E->cry_var_A = Low(Fn.CeresRidley_Func_11);
            E->cry_var_00 = 0;
            tilemap_stuff[1] = 1;
        }
    }

    public static void CeresRidley_Func_22()  // 0xA6A971
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_20 = 0xff40;
        Ridley_Func_106(0, 1, 192, 0xff80);
        if (Sign16(E->@base.y_pos + 128))
            CeresRidley_A994();
    }

    public static void CeresRidley_A994()  // 0xA6A994
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_A = Low(Fn.CeresRidley_Func_23);
        E->cry_var_F = 64;
        CeresRidley_Func_23();
    }

    public static void CeresRidley_Func_23()  // 0xA6A9A0
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        if ((--E->cry_var_F & 0x8000) != 0)
        {
            CeresRidley_Func_25();
            E->cry_var_B = 0;
            E->cry_var_C = 0;
            tilemap_stuff[0] = 0;
            E->cry_var_A = Low(Fn.CeresRidley_Func_24);
            WriteColorsToPalette(0xA2, 0xa6, addr_word_A6A9E3, 0xF);
            WriteColorsToPalette(0x42, 0xa6, addr_word_A6AA01, 8);
            WriteColorsToPalette(0x1E2, 0xa6, addr_word_A6AA01, 8);
        }
    }

    public static void CeresRidley_Func_24()  // 0xA6AA11
    {
        Get_CeresRidley(0)->cry_var_A = Low(Fn.nullsub_233);
        ceres_status = 1;
        CeresRidley_Func_27();
    }

    public static void CeresRidley_Func_25()  // 0xA6AA20
    {
        SpawnEnemy(0xA6, addr_stru_A6AA2F);
        SpawnEnemy(0xA6, addr_stru_A6AA3F);
    }

    public static void CeresRidley_Func_26()  // 0xA6AA50
    {
        Ridley_Func_61();
    }

    public static void CeresRidley_Func_27()  // 0xA6AA54
    {
        reg_BGMODE_fake = 7;
        irq_enable_mode7 = 1;
        reg_M7SEL = 0x80;
        reg_M7A = 256;
        reg_M7B = 256;
        reg_M7C = 256;
        reg_M7D = 256;
        reg_M7X = 64;
        reg_M7Y = 64;
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        E->cry_var_32 = 0;
        E->cry_var_33 = 0;
        E->cry_var_0A = 1;
        E->cry_var_34 = 0xff80;
        reg_BG1HOFS = 0xff80;
        E->cry_var_35 = 32;
        reg_BG1VOFS = 32;
        E->cry_var_30 = 2048;
        E->cry_var_31 = 1024;
    }

    public static void HandleCeresRidleyGetawayCutscene()  // 0xA6AAAF
    {
        if (Get_CeresRidley(0)->cry_var_32 == 0)
            CeresRidley_Func_28();
    }

    public static void CeresRidley_Func_28()  // 0xA6AABD
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        ushort cry_var_33 = E->cry_var_33;
        E->cry_var_33 = (ushort)(cry_var_33 + 2);
        if (cry_var_33 == 0)
            QueueSfx2_Max6(0x4E);
        if (cry_var_33 == 208)
        {
            Samus_SetPushedOutOfCeresRidley();
            earthquake_type = 35;
            earthquake_timer = 64;
        }
        int v2 = cry_var_33 >> 1;
        if (g_word_A6AE4D[v2] == 0xFFFF)
        {
            ++E->cry_var_32;
            reg_BGMODE_fake = 9;
            reg_M7SEL = 0;
            reg_M7A = 0;
            reg_M7B = 0;
            reg_M7C = 0;
            reg_M7D = 0;
            reg_M7X = 0;
            reg_M7Y = 0;
            reg_BG1HOFS = 0;
            reg_BG1VOFS = 0;
            E->cry_var_A = Low(Fn.Ridley_Func_54);
            E->cry_var_F = 0;
        }
        else
        {
            E->cry_var_30 = g_word_A6AE4D[v2];
            ushort v3 = (ushort)(g_word_A6AF2F[v2] + E->cry_var_35);
            E->cry_var_35 = v3;
            reg_BG1VOFS = v3;
            ushort v4 = (ushort)(E->cry_var_34 - g_word_A6B00F[v2]);
            E->cry_var_34 = v4;
            reg_BG1HOFS = v4;
            CeresRidley_Func_35(E->cry_var_30);
            E->cry_var_0A += 48;
            CeresRidley_Func_29();
            CeresRidley_Func_33();
            CeresRidley_Func_34();
        }
    }

    public static ushort CeresMult(ushort a, ushort b)
    {
        ushort r = (ushort)(abs16(a) * b >> 8);
        return (ushort)(Sign16(a) ? -r : r);
    }

    public static void CeresRidley_Func_29()  // 0xA6AB5F
    {
        Enemy_CeresRidley* E = Get_CeresRidley(0);
        ushort r18 = (byte)(E->cry_var_0A >> 8);
        reg_M7A = CeresMult((ushort)CeresRidley_AC30((ushort)(r18 + 64), 0x100), E->cry_var_30);
        reg_M7B = CeresMult((ushort)CeresRidley_AC30(r18, 0x100), E->cry_var_30);
        reg_M7C = CeresMult((ushort)-CeresRidley_AC30(r18, 0x100), E->cry_var_30);
        reg_M7D = CeresMult((ushort)CeresRidley_AC30((ushort)(r18 + 64), 0x100), E->cry_var_30);
    }

    public static short CeresRidley_AC30(ushort a, short r20)  // 0xA6AC30
    {
        return (short)(kSinCosTable8bit_Sext[(a & 0xff) + 64] * r20 >> 8);
    }

    public static void CeresRidley_Func_33()  // 0xA6ACBC
    {
        if ((nmi_frame_counter_word & 3) == 0)
        {
            Enemy_CeresRidley* E = Get_CeresRidley(0);
            ushort v1 = (ushort)(E->cry_var_36 + 1 & 3);
            E->cry_var_36 = v1;
            QueueMode7Transfers(0xA6, g_off_A6ACDA[v1]);
        }
    }

    public static void CeresRidley_Func_34()  // 0xA6AD27
    {
        if ((nmi_frame_counter_word & 7) == 0)
        {
            Enemy_CeresRidley* E = Get_CeresRidley(0);
            ushort v1 = (ushort)(E->cry_var_37 + 1 & 1);
            E->cry_var_37 = v1;
            QueueMode7Transfers(0xA6, g_off_A6AD45[v1]);
        }
    }

    public static void CeresRidley_Func_35(ushort a)  // 0xA6B0EF
    {
        WriteColorsToPalette(0xA2, 0xa6, (ushort)(32 * (byte)(a >> 8) - 0x4EF9), 0xF);
    }

    public static void Ridley_Main()  // 0xA6B227
    {
        short v1;
        Enemy_Ridley* E = Get_Ridley(0);
        v1 = (short)(E->ridley_var_24 - 4);
        if (v1 < 0)
            v1 = 0;
        E->ridley_var_24 = (ushort)v1;
        Ridley_Func_39();
        Ridley_Func_42();
        CallRidleyFunc((uint)(E->ridley_var_A | 0xA60000));
        if (E->ridley_var_02 != 0)
        {
            Ridley_Func_102();
            Ridley_Func_112();
            Ridley_Func_115();
            Ridley_Func_70();
            Ridley_Func_129();
            sub_A6DB2A();
            Ridley_Func_120();
            Ridley_Func_118();
            if (E->ridley_var_1B != 0)
                Ridley_Func_30();
        }
        Ridley_Func_100();
    }

    public static void Ridley_Func_2()  // 0xA6B28A
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_24 = 0;
        E->@base.frame_counter = 1;
        Ridley_Hurt();
    }

    public static void Ridley_Hurt()  // 0xA6B297
    {
        Enemy_Ridley* E = null;
        ushort v2 = 0;
        E = Get_Ridley(0);
        if ((E->@base.frame_counter & 1) != 0)
            goto end_2;
        Ridley_Func_39();
        Ridley_Func_42();
        CallRidleyFunc((uint)(E->ridley_var_A | 0xA60000));
        if (Get_Ridley(0)->ridley_var_02 != 0)
            goto end_1;
        LABEL_7:
        if (Get_Ridley(0)->ridley_var_1B != 0)
            Ridley_Func_30();
        return;
        end_1:
        ;
        Ridley_Func_112();
        Ridley_Func_115();
        Ridley_Func_70();
        end_2:
        ;
        Ridley_Func_129();
        Ridley_Func_102();
        sub_A6DB2A();
        Ridley_Func_120();
        Ridley_Func_100();
        Ridley_Func_118();
        v2 = (ushort)(E->ridley_var_24 + 1);
        if ((short)(v2 - g_word_A6B288) >= 0)
            v2 = g_word_A6B288;
        E->ridley_var_24 = v2;
        if ((short)(E->ridley_var_24 - g_word_A6B288) >= 0)
            goto LABEL_7;
    }

    public static void Ridley_Func_3()  // 0xA6B2F3
    {
        Rect16U rect = new Rect16U { x = 64, y = 256, w = 8, h = 8 };
        Ridley_Func_104_0(0, 14, rect.x, rect.y);
        if (Shitroid_Func_2(0, rect) == 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            E->ridley_var_01 = 1;
            E->ridley_var_A = Low(Fn.Ridley_Func_3b);
            Ridley_Func_3b();
        }
    }

    public static void Ridley_Func_3b()  // 0xA6B321
    {
        ushort r18 = Ridley_Func_4();
        int v0 = 2 * (NextRandom() & 7);
        ushort v1 = *(ushort*)&RomPtr(0xA6, r18)[v0];
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = v1;
        CallRidleyFunc((uint)(E->ridley_var_A | 0xA60000));
    }

    public static ushort Ridley_Func_4()  // 0xA6B335
    {
        ushort r18;
        if (samus_movement_type == 3)
            r18 = addr_off_A6B3CC;
        else
        {
            Enemy_Ridley* E = Get_Ridley(0);
            ushort health = E->@base.health;
            if (health != 0)
            {
                if (Sign16(health - 14400))
                    r18 = addr_off_A6B38C;
                else if ((Ridley_Func_41() & 1) != 0)
                    r18 = addr_off_A6B3BC;
                else if ((Ridley_Func_40_Carry() & 1) != 0)
                    r18 = addr_off_A6B3AC;
                else
                    r18 = (ushort)(Sign16(E->@base.health - 9000) ? addr_off_A6B39C : addr_off_A6B38C);
            }
            else
            {
                r18 = addr_off_A6B3DC;
                ++E->ridley_var_25;
            }
        }
        return r18;
    }

    public static void Ridley_Func_5()  // 0xA6B3EC
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = Low(Fn.Ridley_Func_6);
        E->ridley_var_F = 128;
        Ridley_Func_6();
    }

    public static void Ridley_Func_6()  // 0xA6B3F8
    {
        Enemy_Ridley* E = null;
        ushort v2 = 0;
        Rect16U rect = default;
        E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
            goto LABEL_5;
        v2 = 192;
        if (E->ridley_var_10 != 0)
            v2 = 96;
        rect = new Rect16U { x = v2, y = 256, w = 8, h = 8 };
        Ridley_Func_104_0(0, Ridley_Func_7(), rect.x, rect.y);
        if (Shitroid_Func_2(0, rect) != 0)
            goto end_1;
        LABEL_5:
        E->ridley_var_A = Low(Fn.Ridley_Func_3b);
        end_1:
        ;
    }

    private static readonly ConstTable<ushort> g_word_A6B439 = Table<ushort>([4, 8, 0xa, 0xc]);
    public static ushort Ridley_Func_7()  // 0xA6B42E
    {
        return g_word_A6B439[Get_Ridley(0)->ridley_var_12];
    }

    public static void Ridley_Func_8()  // 0xA6B441
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = addr_loc_A6B455;
        E->ridley_var_00 = 10;
        E->ridley_var_0A = 0;
        Ridley_B455();
    }

    public static void Ridley_B455()  // 0xA6B455
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v1 = 192;
        if (E->ridley_var_10 != 0)
            v1 = 64;
        Rect16U rect = new Rect16U { x = v1, y = 128, w = 8, h = 8 };
        Ridley_Func_104_0(0, 1, rect.x, rect.y);
        if (Shitroid_Func_2(0, rect) == 0)
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_9);
            E->ridley_var_00 = 32;
            E->ridley_var_0A = 0;
        }
    }

    public static void Ridley_Func_9()  // 0xA6B493
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_10 != 0)
            Ridley_Func_111(32, 512, 1152);
        else
            Ridley_Func_111(0xffe0, 0xfe00, 1152);
        ushort ridley_var_00 = E->ridley_var_00;
        if (ridley_var_00 != 0)
            E->ridley_var_00 = (ushort)(ridley_var_00 - 1);
        else
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_10);
            E->ridley_var_00 = 20;
        }
    }

    public static void Ridley_Func_10()  // 0xA6B4D1
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_10 != 0)
            Ridley_Func_111(320, 0x4000, 1280);
        else
            Ridley_Func_111(0xfec0, 0xc000, 1280);
        ushort ridley_var_00 = E->ridley_var_00;
        if (ridley_var_00 != 0)
            E->ridley_var_00 = (ushort)(ridley_var_00 - 1);
        else
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_11);
            E->ridley_var_00 = 16;
            tilemap_stuff[2] = 1;
        }
    }

    public static void Ridley_Func_11()  // 0xA6B516
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_10 != 0)
            Ridley_Func_111(512, 30720, 768);
        else
            Ridley_Func_111(0xfe00, 0x8800, 768);
        ushort ridley_var_00 = E->ridley_var_00;
        if (ridley_var_00 != 0)
            E->ridley_var_00 = (ushort)(ridley_var_00 - 1);
        else
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_12);
            E->ridley_var_00 = 32;
        }
    }

    public static void Ridley_Func_12()  // 0xA6B554
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_10 != 0)
            Ridley_Func_111(1024, 30720, 768);
        else
            Ridley_Func_111(0xfc00, 0x8800, 768);
        ushort ridley_var_00 = E->ridley_var_00;
        if (ridley_var_00 != 0)
            E->ridley_var_00 = (ushort)(ridley_var_00 - 1);
        else
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_13);
            E->ridley_var_00 = 32;
            Ridley_Func_114();
        }
    }

    public static void Ridley_Func_13()  // 0xA6B594
    {
        Ridley_Func_111(0, 0x8000, 448);
        Enemy_Ridley* E = Get_Ridley(0);
        ushort ridley_var_00 = E->ridley_var_00;
        if (ridley_var_00 != 0)
            E->ridley_var_00 = (ushort)(ridley_var_00 - 1);
        else
            E->ridley_var_A = Ridley_Func_40_Carry() != 0 ? Low(Fn.Ridley_Func_33) : Low(Fn.Ridley_Func_3b);
    }

    public static void Ridley_Func_14()  // 0xA6B5C4
    {
        tilemap_stuff[15] = 11;
        tilemap_stuff[9] = 384;
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = Low(Fn.Ridley_Func_15);
        E->ridley_var_F = (ushort)((random_number & 0x1F) + 32);
        Ridley_Func_15();
    }

    public static void Ridley_Func_15()  // 0xA6B5E5
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((Ridley_Func_17(g_word_A6B60D[E->ridley_var_10]) & 1) != 0)
            Ridley_Func_18();
        else if ((--E->ridley_var_F & 0x8000) != 0)
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_16);
            E->ridley_var_F = 128;
            Ridley_Func_114();
        }
    }

    public static void Ridley_Func_16()  // 0xA6B613
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((Ridley_Func_17(g_word_A6B63B[E->ridley_var_10]) & 1) != 0)
            Ridley_Func_18();
        else if ((--E->ridley_var_F & 0x8000) != 0)
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_15);
            E->ridley_var_F = 128;
            Ridley_Func_114();
        }
    }

    public static byte Ridley_Func_17(ushort r18)  // 0xA6B641
    {
        ushort v0 = samus_y_pos;
        if (!Sign16(samus_y_pos - 352))
            v0 = 352;
        Ridley_Func_104_0(0, Ridley_Func_7(), r18, v0);
        tilemap_stuff[2] = 1;
        if (samus_movement_type != 3)
            return 1;
        if ((byte)random_number >= 0x80)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            if (E->ridley_var_0F == 0 && E->ridley_var_10 != 1)
                Ridley_Func_99(addr_kRidley_Ilist_E73A);
        }
        return 0;
    }

    public static void Ridley_Func_18()  // 0xA6B68B
    {
        tilemap_stuff[9] = 240;
        tilemap_stuff[15] = 16;
        tilemap_stuff[0] = 1;
        Get_Ridley(0)->ridley_var_A = Low(Fn.Ridley_Func_19);
    }

    public static void Ridley_Func_19()  // 0xA6B6A7
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (Sign16(E->@base.y_pos - 288))
        {
            Ridley_Func_114();
            E->ridley_var_A = Low(Fn.Ridley_Func_20);
            E->ridley_var_F = 32;
            Ridley_Func_20();
        }
        else
            Ridley_Func_104_0(0, 0, g_word_A6B6C8[E->ridley_var_10], 288);
    }

    public static void Ridley_Func_20()  // 0xA6B6DD
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Ridley_Func_104_0(0, 0, E->@base.x_pos, 288);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            Ridley_Func_71();
            Ridley_Func_29();
            E->ridley_var_A = Low(Fn.Ridley_Func_21);
            E->ridley_var_F = (ushort)((random_number & 0x3F) + 128);
        }
    }

    public static void Ridley_Func_21()  // 0xA6B70E
    {
        short v1;
        if ((Ridley_Func_25() & 1) != 0)
        {
            Ridley_Func_24();
            Ridley_Func_27();
        }
        else
        {
            Enemy_Ridley* E = Get_Ridley(0);
            v1 = (short)(tilemap_stuff[6] + E->ridley_var_C);
            if (!Sign16(v1 - 1536))
                v1 = 1536;
            E->ridley_var_C = (ushort)v1;
            if ((Ridley_Func_23() & 1) != 0)
            {
                *eproj_spawn_pt = new Point16U { x = tilemap_stuff[82], y = (ushort)(tilemap_stuff[83] + 12) };
                SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
                QueueSfx2_Max6(0x76);
                earthquake_type = 13;
                earthquake_timer = 4;
                Ridley_Func_28();
                Ridley_Func_29();
                Ridley_Func_93(0x2026, addr_word_A6D37C);
                tilemap_stuff[20] = 3072;
                tilemap_stuff[30] = 3072;
                tilemap_stuff[40] = 3072;
                tilemap_stuff[50] = 3072;
                tilemap_stuff[60] = 3072;
                tilemap_stuff[70] = 3072;
                tilemap_stuff[80] = 3072;
                tilemap_stuff[0] = 4;
                ushort v2 = (ushort)(E->ridley_var_26 + 1);
                if (!Sign16(E->ridley_var_26 - 1))
                {
                    if (E->ridley_var_10 != 1)
                        Ridley_Func_99(addr_kRidley_Ilist_E73A);
                    v2 = 0;
                }
                E->ridley_var_26 = v2;
                E->ridley_var_A = Low(Fn.Ridley_Func_22);
            }
        }
    }

    public static void Ridley_Func_22()  // 0xA6B7B9
    {
        Enemy_Ridley* E = Get_Ridley(0);
        bool v1;
        if ((Ridley_Func_41() & 1) == 0 || After(v1 = (short)(E->ridley_var_F - 1) < 0, After(--E->ridley_var_F, v1)))
        {
            Ridley_Func_24();
            E->ridley_var_A = Low(Fn.Ridley_Func_3b);
        }
        else
        {
            ushort ridley_var_C = E->ridley_var_C;
            v1 = (short)(tilemap_stuff[7] + ridley_var_C) < 0;
            E->ridley_var_C = (ushort)(tilemap_stuff[7] + ridley_var_C);
            if (!v1)
            {
                E->ridley_var_C = 0;
                E->ridley_var_A = Low(Fn.Ridley_Func_21);
            }
        }
    }

    public static byte Ridley_Func_23()  // 0xA6B7E7
    {
        byte v0 = (byte)(Ridley_Func_103(tilemap_stuff[82], (ushort)(tilemap_stuff[83] + 16)) & 1);
        if (v0 == 0)
        {
            v0 = (byte)(Ridley_Func_103(tilemap_stuff[72], (ushort)(tilemap_stuff[73] + 18)) & 1);
            if (v0 == 0)
            {
                v0 = (byte)(Ridley_Func_103(tilemap_stuff[62], (ushort)(tilemap_stuff[63] + 18)) & 1);
                if (v0 == 0)
                {
                    v0 = (byte)(Ridley_Func_103(tilemap_stuff[52], (ushort)(tilemap_stuff[53] + 18)) & 1);
                    if (v0 == 0)
                        return (byte)(Ridley_Func_103(tilemap_stuff[42], (ushort)(tilemap_stuff[43] + 18)) & 1);
                }
            }
        }
        return v0;
    }

    public static void Ridley_Func_24()  // 0xA6B84D
    {
        tilemap_stuff[0] = 1;
        tilemap_stuff[10] = 1;
    }

    public static byte Ridley_Func_25()  // 0xA6B859
    {
        if ((Ridley_Func_40_Carry() & 1) != 0)
            return (byte)(Ridley_Func_26(4, 4) & 1);
        else
            return 0;
    }

    public static byte Ridley_Func_26(ushort k, ushort j)  // 0xA6B865
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Rect16U rect = new Rect16U { x = (ushort)(E->@base.x_pos + g_word_A6B9D5[E->ridley_var_10]), y = (ushort)(E->@base.y_pos + g_word_A6B9DB[E->ridley_var_1D >> 1]), w = k, h = j };
        return Ridley_Func_124(rect);
    }

    public static void Ridley_Func_27()  // 0xA6B889
    {
        short ridley_var_C;
        Enemy_Ridley* E = Get_Ridley(0);
        ridley_var_C = (short)E->ridley_var_C;
        if (ridley_var_C >= 0)
            ridley_var_C = (short)-ridley_var_C;
        if (!Sign16(ridley_var_C + 512))
            ridley_var_C = -512;
        E->ridley_var_C = (ushort)ridley_var_C;
        Ridley_Func_24();
        E->ridley_var_A = Low(Fn.Ridley_Func_33b);
        Ridley_Func_33b();
    }

    public static void Ridley_Func_28()  // 0xA6B8A9
    {
        Enemy_Ridley* E = null;
        ushort x_pos = 0;
        ushort v4 = 0;
        E = Get_Ridley(0);
        if (E->ridley_var_B == 0)
            E->ridley_var_B = (ushort)((E->@base.x_pos & 0x80) != 0 ? -192 : 0xc0);
        if (((E->ridley_var_B ^ E->@base.x_pos - samus_x_pos) & 0x8000) != 0)
            goto end_2;
        x_pos = E->@base.x_pos;
        if ((short)(x_pos - E->ridley_var_22) >= 0)
        {
            if ((short)(x_pos - E->ridley_var_23) < 0)
            {
                if (random_number < 0x555)
                    return;
                goto LABEL_7;
            }
            goto LABEL_15;
        }
        LABEL_13:
        if ((E->ridley_var_B & 0x8000) == 0)
            return;
        LABEL_7:
        E->ridley_var_B = (ushort)-E->ridley_var_B;
        return;
        end_2:
        ;
        v4 = E->@base.x_pos;
        if ((short)(v4 - E->ridley_var_22) < 0)
            goto LABEL_13;
        if (!((short)(v4 - E->ridley_var_23) >= 0))
            goto end_1;
        LABEL_15:
        if ((E->ridley_var_B & 0x8000) != 0)
            return;
        goto LABEL_7;
        end_1:
        ;
        if (random_number < 0x555)
            goto LABEL_7;
    }

    public static void Ridley_Func_29()  // 0xA6B90F
    {
        int v0 = random_number & 3;
        ushort r18 = g_off_A6B965[v0];
        ushort r20 = g_off_A6B96D[v0];
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v2 = (ushort)(2 * (E->ridley_var_12 + 2));
        int v3 = v2 >> 1;
        tilemap_stuff[7] = g_word_A6B94D[v3];
        tilemap_stuff[6] = g_word_A6B959[v3];
        E->ridley_var_C = *(ushort*)&RomPtr(0xA6, r20)[v2];
        byte* v4 = RomPtr(0xA6, r18);
        ushort t = *(ushort*)&v4[v2];
        E->ridley_var_B = (ushort)(Sign16(E->ridley_var_B) ? -t : t);
    }

    public static void Ridley_Func_30()  // 0xA6B9E1
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort ridley_var_14 = E->ridley_var_14;
        ushort v3;
        ushort v6;
        if (ridley_var_14 != 0)
        {
            short v2 = (short)(abs16(ridley_var_14) - 4);
            if (v2 >= 0)
                v3 = (ushort)(Sign16(ridley_var_14) ? -v2 : v2);
            else
                v3 = 0;
            E->ridley_var_14 = v3;
        }
        ushort ridley_var_15 = E->ridley_var_15;
        if (ridley_var_15 != 0)
        {
            short v5 = (short)(abs16(ridley_var_15) - 4);
            if (v5 >= 0)
                v6 = (ushort)(Sign16(ridley_var_15) ? -v5 : v5);
            else
                v6 = 0;
            E->ridley_var_15 = v6;
        }
        samus_x_pos = (ushort)(E->ridley_var_14 + E->@base.x_pos + g_word_A6B9D5[E->ridley_var_10]);
        samus_y_pos = (ushort)(E->ridley_var_15 + E->@base.y_pos + g_word_A6B9DB[E->ridley_var_1D >> 1]);
    }

    public static void Ridley_Func_31()  // 0xA6BA54
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_14 = (ushort)(samus_x_pos - (E->@base.x_pos + g_word_A6B9D5[E->ridley_var_10]));
        E->ridley_var_15 = (ushort)(samus_y_pos - (E->@base.y_pos + g_word_A6B9DB[E->ridley_var_1D >> 1]));
    }

    public static void Ridley_Func_32()  // 0xA6BA85
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (Sign16(E->ridley_var_25 - 10))
        {
            if (power_bomb_flag != 0)
            {
                E->ridley_var_A = Low(Fn.Ridley_Func_43);
                Ridley_Func_43();
            }
            else
            {
                E->ridley_var_A = Low(Fn.Ridley_Func_5);
                tilemap_stuff[2] = 1;
            }
        }
        else
        {
            Ridley_Func_126();
            E->ridley_var_A = Low(Fn.Ridley_C53E);
            Ridley_C53E();
        }
    }

    public static void Ridley_Func_33()  // 0xA6BAB7
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v1;
        short v2;
        ushort r18;
        ushort r20;
        if ((Ridley_Func_40_Carry() & 1) != 0 && E->ridley_var_1F == 0 && (After(r18 = g_word_A6BB48[E->ridley_var_10], After(r20 = (ushort)(E->@base.x_pos - samus_x_pos), ((r18 ^ r20) & 0x8000) == 0)) || After(v1 = abs16(r20), Sign16(v1 - 32))) && (short)(E->@base.y_pos + 35 - samus_y_pos) < 0)
        {
            v2 = -16;
            if (E->ridley_var_10 != 0)
                v2 = 16;
            Ridley_Func_104_0(0, g_word_A6BB4E[E->ridley_var_12], (ushort)(samus_x_pos + v2), (ushort)(samus_y_pos - 4));
            Rect16U rect = new Rect16U { x = (ushort)(E->@base.x_pos + g_word_A6B9D5[E->ridley_var_10]), y = (ushort)(E->@base.y_pos + 35), w = 8, h = 12 };
            if (Ridley_Func_124(rect) != 0)
            {
                E->ridley_var_C = (ushort)-E->ridley_var_C;
                if (E->@base.health != 0)
                {
                    if (power_bomb_flag != 0)
                    {
                        Ridley_Func_37();
                        E->ridley_var_A = Low(Fn.Ridley_Func_43);
                        Ridley_Func_43();
                    }
                    else
                        Ridley_Func_33b();
                }
                else
                {
                    if (E->ridley_var_1B == 0)
                        Ridley_Func_37();
                    Ridley_Func_126();
                    E->ridley_var_A = Low(Fn.Ridley_Func_63);
                    Ridley_Func_63();
                }
            }
        }
        else
            Ridley_Func_32();
    }

    public static void Ridley_Func_33b()  // 0xA6BB8F
    {
        short v1;
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_17 = g_word_A6BBEB[E->ridley_var_10];
        v1 = (short)(E->@base.y_pos - 64);
        if (Sign16(E->@base.y_pos - 320))
            v1 = 256;
        E->ridley_var_18 = (ushort)v1;
        if (E->ridley_var_1B == 0)
            Ridley_Func_37();
        E->ridley_var_A = Low(Fn.Ridley_Func_34);
        E->ridley_var_F = 32;
        Ridley_Func_34();
    }

    public static void Ridley_Func_34()  // 0xA6BBC4
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Ridley_Func_104_0(0, 0, E->ridley_var_17, E->ridley_var_18);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_35);
            E->ridley_var_F = 32;
        }
    }

    public static void Ridley_Func_35()  // 0xA6BBF1
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            tilemap_stuff[15] = 8;
            tilemap_stuff[9] = 240;
            Ridley_Func_38();
            E->ridley_var_A = Low(Fn.Ridley_Func_36);
            E->ridley_var_F = 64;
        }
        else
            Ridley_Func_104_0(0, 0, E->ridley_var_17, 256);
    }

    public static void Ridley_Func_36()  // 0xA6BC2E
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            tilemap_stuff[15] = 16;
            tilemap_stuff[9] = 240;
            E->ridley_var_A = Low(Fn.Ridley_Func_3b);
        }
        else
            Ridley_Func_104_0(0, 0, g_word_A6BC62[E->ridley_var_10], 224);
    }

    public static void Ridley_Func_37()  // 0xA6BC68
    {
        Ridley_Func_31();
        Enemy_Ridley* E = Get_Ridley(0);
        E->@base.properties |= kEnemyProps_Tangible;
        E->ridley_var_1B = 1;
        CallSomeSamusCode(0);
        Ridley_Func_119(1);
    }

    public static void Ridley_Func_38()  // 0xA6BC84
    {
        tilemap_stuff[2] = 1;
        tilemap_stuff[0] = 1;
        Enemy_Ridley* E = Get_Ridley(0);
        if ((E->ridley_var_01 & 0x8000) == 0)
            E->ridley_var_1E = (ushort)(Ridley_Func_40_Sign() != 0 ? 6 : 10);
        E->ridley_var_1B = 0;
        CallSomeSamusCode(1);
        Ridley_Func_119(0);
    }

    public static void Ridley_Func_39()  // 0xA6BCB4
    {
        short ridley_var_01;
        Enemy_Ridley* E = Get_Ridley(0);
        ridley_var_01 = (short)E->ridley_var_01;
        if (ridley_var_01 >= 0)
        {
            if (ridley_var_01 != 0)
            {
                if ((Ridley_Func_121() & 1) != 0)
                {
                    E->@base.properties |= kEnemyProps_Tangible;
                    return;
                }
                E->@base.properties &= 0xfbff;
            }
            ushort ridley_var_1E = E->ridley_var_1E;
            if (ridley_var_1E != 0)
            {
                ushort v3 = (ushort)(ridley_var_1E - 1);
                E->ridley_var_1E = v3;
                if (v3 == 0 && (E->ridley_var_01 & 0x8000) == 0)
                    E->@base.properties &= 0xfbff;
            }
        }
    }

    public static byte Ridley_Func_40_Carry()
    {
        return (byte)((byte_A6BD04[samus_movement_type] & 0x80) != 0 ? 1 : 0);
    }

    public static byte Ridley_Func_40_Sign()
    {
        return (byte)((byte_A6BD04[samus_movement_type] & 0x40) != 0 ? 1 : 0);
    }

    public static byte Ridley_Func_41()  // 0xA6BD20
    {
        return (byte)((samus_y_pos - 352 & 0x8000) == 0 ? 1 : 0);
    }

    public static void Ridley_Func_42()  // 0xA6BD2C
    {
        short ridley_var_01;
        Enemy_Ridley* E = Get_Ridley(0);
        ridley_var_01 = (short)E->ridley_var_01;
        if (ridley_var_01 > 0 && ridley_var_01 != 2 && power_bomb_flag != 0 && E->ridley_var_1B == 0)
        {
            Ridley_Func_24();
            E->ridley_var_A = Low(Fn.Ridley_Func_33);
        }
    }

    public static void Ridley_Func_43()  // 0xA6BD4E
    {
        if (power_bomb_flag != 0)
        {
            Get_Ridley(0)->ridley_var_01 = 2;
            ushort r18 = (ushort)(Sign16(power_bomb_explosion_x_pos - 128) ? 192 : 80);
            ushort r20 = (ushort)(Sign16(power_bomb_explosion_y_pos - 256) ? 384 : 192);
            Ridley_Func_104_0(0, Ridley_Func_7(), r18, r20);
        }
        else
        {
            Enemy_Ridley* E = Get_Ridley(0);
            E->ridley_var_01 = 1;
            E->ridley_var_A = E->ridley_var_1B != 0 ? Low(Fn.Ridley_Func_33b) : Low(Fn.Ridley_Func_3b);
        }
    }

    public static void Ridley_Func_44()  // 0xA6BD9A
    {
        Ridley_Func_106(0, 1, 192, 128);
        Enemy_Ridley* E = Get_Ridley(0);
        if (!Sign16(E->@base.x_pos - 192))
            E->ridley_var_A = Low(Fn.Ridley_Func_45);
    }

    public static void Ridley_Func_45()  // 0xA6BDBC
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_20 = 0xff40;
        Ridley_Func_106(0, 1, 192, 0xff80);
        if (Sign16(E->@base.y_pos - 32))
        {
            E->ridley_var_40 = Low(Fn.Ridley_Func_52);
            E->ridley_var_A = Low(Fn.Ridley_Func_46);
            E->ridley_var_F = 21;
        }
    }

    public static void Ridley_Func_46()  // 0xA6BDF2
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            Ridley_Func_99(addr_kRidley_Ilist_E658);
            E->ridley_var_A = Low(Fn.Ridley_Func_47);
            Ridley_Func_47();
        }
    }

    public static void Ridley_Func_47()  // 0xA6BE03
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Ridley_Func_104_0(0, 12, (ushort)(E->ridley_var_42 - 10), (ushort)(E->ridley_var_44 - 56));
        Rect16U rect = new Rect16U { x = (ushort)(E->@base.x_pos + 14), y = (ushort)(E->@base.y_pos + 66), w = 4, h = 4 };
        if ((Ridley_Func_48(rect) & 1) != 0)
        {
            E->ridley_var_1B = 1;
            Ridley_Func_119(1);
            E->ridley_var_C = 0xfe00;
            E->ridley_var_40 = Low(Fn.Ridley_Func_51);
            E->ridley_var_A = Low(Fn.CeresRidley_Func_22);
        }
    }

    public static byte Ridley_Func_48(Rect16U rect)  // 0xA6BE61
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v1 = abs16((ushort)(E->ridley_var_42 - rect.x));
        bool v2 = v1 < 4;
        ushort v3 = (ushort)(v1 - 4);
        byte result = 0;
        if (v2 || v3 < rect.w)
        {
            ushort v4 = abs16((ushort)(E->ridley_var_44 - rect.y));
            v2 = v4 < 4;
            ushort v5 = (ushort)(v4 - 4);
            if (v2 || v5 < rect.h)
                return 1;
        }
        return result;
    }

    public static void CallRidleyFunc_var40(uint ea)
    {
        switch (ea)
        {
            case Fn.Ridley_Func_50: Ridley_Func_50(); return;
            case Fn.Ridley_Func_51: Ridley_Func_51(); return;
            case Fn.Ridley_Func_52: Ridley_Func_52(); return;
            case Fn.Ridley_Func_53: Ridley_Func_53(); return;
            case Fn.nullsub_348: return;
            default: Unreachable(); break;
        }
    }

    public static void Ridley_Func_49()  // 0xA6BE93
    {
        CallRidleyFunc_var40((uint)(Get_Ridley(0)->ridley_var_40 | 0xA60000));
    }

    public static void Ridley_Func_50()  // 0xA6BE9C
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_42 = (ushort)(E->@base.x_pos - 16);
        E->ridley_var_44 = (ushort)(E->@base.y_pos + 22);
    }

    public static void Ridley_Func_51()  // 0xA6BEB3
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_42 = (ushort)(E->@base.x_pos + 14);
        E->ridley_var_44 = (ushort)(E->@base.y_pos + 66);
    }

    public static void Ridley_Func_52()  // 0xA6BECA
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_45 = 0;
        E->ridley_var_46 = 0;
        E->ridley_var_40 = Low(Fn.Ridley_Func_53);
        Ridley_Func_53();
    }

    public static void Ridley_Func_53()  // 0xA6BEDC
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v1 = (ushort)(E->ridley_var_46 + 8);
        E->ridley_var_46 = v1;
        int t = (byte)(E->ridley_var_43 >> 8) + (v1 & 0xff);
        Hi(ref E->ridley_var_43) = (byte)t;
        E->ridley_var_44 += (ushort)((sbyte)(v1 >> 8) + (t >> 8));
        if (!Sign16(E->ridley_var_44 - 192))
        {
            E->ridley_var_44 = 192;
            E->ridley_var_40 = addr_locret_A6BF19;
        }
    }

    public static void DrawBabyMetroid_0()  // 0xA6BF1A
    {
        int v0 = BabyMetroid_DBCB_DoubleRetEx((ushort)(Addr16(enemy_ram7800) + 6));
        if (v0 < 0)
            return;
        Enemy_Ridley* E = Get_Ridley(0);
        sub_A6DC13((ushort)v0, E->ridley_var_42, E->ridley_var_44, 0);
    }

    public static ushort BabyMetroid_Instr_2(ushort k)  // 0xA6BFC9
    {
        if (Get_Ridley(0)->ridley_var_46 == 0 && (random_number & 1) != 0)
            return BabyMetroid_Goto(k);
        QueueSfx3_Max6(0x24);
        return (ushort)(k + 2);
    }

    public static ushort BabyMetroid_Instr_3(ushort k)  // 0xA6BFE1
    {
        ushort v1 = *(ushort*)RomPtr(0xA6, k);
        WriteColorsToPalette(0x162, 0xa6, v1, 0xF);
        return (ushort)(k + 2);
    }

    public static ushort BabyMetroid_Instr_1(ushort k)  // 0xA6BFF2
    {
        if (Get_Ridley(0)->ridley_var_46 != 0)
            return BabyMetroid_Goto(k);
        else
            return (ushort)(k + 2);
    }

    public static ushort BabyMetroid_Goto(ushort k)  // 0xA6BFF8
    {
        return *(ushort*)RomPtr(0xA6, k);
    }

    public static void Ridley_Func_54()  // 0xA6C04E
    {
        ushort ridley_var_F = Get_Ridley(0)->ridley_var_F;
        if (ridley_var_F != 0)
            switch (ridley_var_F)
            {
                case 2: Ridley_C08E(); break;
                case 4: Ridley_C09F(); break;
                case 6: Ridley_Func_56(); break;
                case 8: Ridley_Func_57(); break;
                case 0xA: Ridley_C104(); break;
                case 0xC: Ridley_Func_58(); break;
                default:
                    Unreachable();
                    while (true)
                    { }
            }
        else
            Ridley_Func_55();
    }

    public static void Ridley_Func_55()  // 0xA6C062
    {
        palette_buffer[97] = palette_buffer[1];
        palette_buffer[99] = palette_buffer[3];
        palette_buffer[81] = palette_buffer[17];
        palette_buffer[83] = palette_buffer[19];
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_E = 0xc4cb;
        ++E->ridley_var_F;
        ++E->ridley_var_F;
        Ridley_C08E();
    }

    public static void Ridley_C08E()  // 0xA6C08E
    {
        if ((ProcessEscapeTimerTileTransfers() & 1) != 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            E->ridley_var_E = 0xc4fe;
            ++E->ridley_var_F;
            ++E->ridley_var_F;
            Ridley_C09F();
        }
    }

    public static void Ridley_C09F()  // 0xA6C09F
    {
        if ((ProcessEscapeTimerTileTransfers() & 1) != 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            ++E->ridley_var_F;
            ++E->ridley_var_F;
            Ridley_Func_59();
            E->ridley_var_E = 128;
            QueueMusic_Delayed8(7);
        }
    }

    public static void Ridley_Func_56()  // 0xA6C0BB
    {
        Ridley_Func_61();
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_E-- == 1)
        {
            E->ridley_var_3B = 0xc450;
            E->ridley_var_3C = 0;
            E->ridley_var_3D = 0;
            E->ridley_var_3E = 0;
            E->ridley_var_3F = 0;
            E->ridley_var_E = 32;
            if (japanese_text_flag == 0)
            {
                ++E->ridley_var_F;
                ++E->ridley_var_F;
            }
            ++E->ridley_var_F;
            ++E->ridley_var_F;
        }
    }

    public static void Ridley_Func_57()  // 0xA6C0F5
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_E-- == 1)
        {
            ++E->ridley_var_F;
            ++E->ridley_var_F;
            Ridley_Func_62();
        }
        Ridley_C104();
    }

    public static void Ridley_C104()  // 0xA6C104
    {
        Ridley_Func_61();
        if ((HandleTypewriterText_Ext(0x3582) & 1) != 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            ++E->ridley_var_F;
            ++E->ridley_var_F;
        }
    }

    public static void Ridley_Func_58()  // 0xA6C117
    {
        Ridley_Func_61();
        CeresRidley_Func_2();
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_F = 0;
        E->ridley_var_A = Low(Fn.CeresRidley_Func_26);
        timer_status = 1;
        ceres_status = 2;
        SetBossBitForCurArea(1);
    }

    public static void Ridley_Func_59()  // 0xA6C136
    {
        VramWriteEntry* v2;
        ushort v0 = vram_write_queue_tail;
        byte* v1 = RomPtr(0xA6, addr_byte_A6C15D);
        v2 = gVramWriteEntry(vram_write_queue_tail);
        v2->size = Word(v1);
        *(ushort*)((byte*)&v2->src.addr + 1) = Word(v1 + 3);
        v2->src.addr = Word(v1 + 2);
        v2->vram_dst = Word(v1 + 5);
        vram_write_queue_tail = (ushort)(v0 + 7);
    }

    public static void Ridley_Func_61()  // 0xA6C19C
    {
        if ((door_transition_flag_enemies | palette_change_num) == 0 && (nmi_frame_counter_word & 3) == 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            ushort v1 = (ushort)(E->ridley_var_38 + 1);
            if (v1 >= 0x10)
                v1 = 0;
            E->ridley_var_38 = v1;
            int v2 = E->ridley_var_38 + 2 * v1;
            palette_buffer[97] = g_word_A6C1DF[v2];
            palette_buffer[98] = g_word_A6C1DF[v2 + 1];
            palette_buffer[99] = g_word_A6C1DF[v2 + 2];
        }
    }

    public static void SetupZebesEscapeTypewriter()  // 0xA6C23F
    {
        palette_buffer[157] = palette_buffer[125];
        palette_buffer[158] = palette_buffer[126];
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_3B = addr_loc_A9C49C;
        E->mbn_var_3C = 0;
        E->mbn_var_3D = 0;
        E->mbn_var_3E = 0;
        E->mbn_var_3F = 0;
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
    }

    public static byte ProcessEscapeTimerTileTransfers()  // 0xA6C26E
    {
        VramWriteEntry* v4;
        EnemyData* v0 = gEnemyData(0);
        ushort ai_var_E = v0->ai_var_E;
        ushort v2 = vram_write_queue_tail;
        byte* v3 = RomPtr(0xA6, ai_var_E);
        byte result = 1;
        if (Word(v3) != 0)
        {
            v4 = gVramWriteEntry(vram_write_queue_tail);
            v4->size = Word(v3);
            *(ushort*)((byte*)&v4->src.addr + 1) = Word(v3 + 3);
            v4->src.addr = Word(v3 + 2);
            v4->vram_dst = Word(v3 + 5);
            vram_write_queue_tail = (ushort)(v2 + 7);
            v0->ai_var_E = (ushort)(ai_var_E + 7);
            if (*(ushort*)RomPtr(0xA6, v0->ai_var_E) != 0)
                return 0;
        }
        return result;
    }

    public static byte HandleTypewriterText_Ext(ushort a)  // 0xA6C2A7
    {
        ushort r18 = a;
        short v4;
        VramWriteEntry* v12;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort mbn_var_3D = E->mbn_var_3D;
        if (mbn_var_3D != 0)
        {
            E->mbn_var_3D = (ushort)(mbn_var_3D - 1);
            return 0;
        }
        else
        {
            E->mbn_var_3D = E->mbn_var_3E;
            int i;
            int v7;
            for (i = E->mbn_var_3B; ; i = v7 + 2)
            {
                while (true)
                {
                    v4 = (short)*(ushort*)RomPtr(0xA6, (ushort)i);
                    if (v4 == 0)
                        return 1;
                    if (v4 != 1)
                        break;
                    ushort v5 = (ushort)(i + 2);
                    ushort v6 = *(ushort*)RomPtr(0xA6, v5);
                    E->mbn_var_3E = v6;
                    i = v5 + 2;
                }
                if (v4 != 13)
                    break;
                v7 = i + 2;
                ushort v8 = *(ushort*)RomPtr(0xA6, (ushort)v7);
                E->mbn_var_3C = v8;
            }
            v4 = (byte)v4;
            if ((byte)v4 == 32)
            {
                ++E->mbn_var_3C;
                E->mbn_var_3B = (ushort)(i + 1);
                return 0;
            }
            else
            {
                if ((byte)v4 == 33)
                    v4 = 91;
                E->mbn_var_3B = (ushort)(i + 1);
                ushort v11 = vram_write_queue_tail;
                v12 = gVramWriteEntry(vram_write_queue_tail);
                v12->size = 2;
                *(ushort*)((byte*)&v12->src.addr + 1) = 32256;
                E->mbn_var_3A = (ushort)(r18 + v4 - 65);
                v12->src.addr = (ushort)(Addr16(extra_enemy_ram8000) + 52);
                ushort mbn_var_3C = E->mbn_var_3C;
                v12->vram_dst = mbn_var_3C;
                E->mbn_var_3C = (ushort)(mbn_var_3C + 1);
                vram_write_queue_tail = (ushort)(v11 + 7);
                ushort v14 = (ushort)(E->mbn_var_3F + 1);
                E->mbn_var_3F = v14;
                if (!Sign16(v14 - 2))
                {
                    E->mbn_var_3F = 0;
                    if (area_index == 6)
                        QueueSfx2_Max3(0x45);
                    else
                        QueueSfx3_Max3(0xD);
                }
                return 0;
            }
        }
    }

    public static void Ridley_Func_62()  // 0xA6C383
    {
        int i;
        VramWriteEntry* v3;
        ushort v0 = addr_stru_A6C3B8;
        for (i = vram_write_queue_tail; ; i += 7)
        {
            byte* v2 = RomPtr(0xA6, v0);
            if (Word(v2) == 0)
                break;
            v3 = gVramWriteEntry(i);
            v3->size = Word(v2);
            *(ushort*)((byte*)&v3->src.addr + 1) = Word(v2 + 3);
            v3->src.addr = Word(v2 + 2);
            v3->vram_dst = Word(v2 + 5);
            v0 += 7;
        }
        vram_write_queue_tail = (ushort)i;
    }

    public static void Ridley_Func_63()  // 0xA6C538
    {
        if ((Ridley_Func_68() & 1) == 0)
            Ridley_C53E();
    }

    public static void Ridley_C53E()  // 0xA6C53E
    {
        Ridley_Func_99(addr_kRidley_Ilist_E6C8);
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = Low(Fn.Ridley_C551);
        E->ridley_var_F = 32;
    }

    public static void Ridley_C551()  // 0xA6C551
    {
        Ridley_Func_68();
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            E->ridley_var_B = 0;
            E->ridley_var_C = 0;
            fx_target_y_pos = 528;
            fx_y_vel = 64;
            fx_timer = 1;
            E->ridley_var_27 = 0;
            E->ridley_var_28 = 0;
            E->ridley_var_A = Low(Fn.Ridley_Func_64);
            E->ridley_var_F = 160;
            Ridley_Func_64();
        }
    }

    public static void Ridley_Func_64()  // 0xA6C588
    {
        Ridley_Func_69();
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            if (E->ridley_var_1B != 0)
                Ridley_Func_38();
            E->ridley_var_A = Low(Fn.Ridley_Func_65);
            E->ridley_var_B = 0;
            E->ridley_var_C = 0;
            RidleysExplosion_Func_2();
        }
    }

    public static void Ridley_Func_65()  // 0xA6C5A8
    {
        Ridley_Func_69();
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_02 = 0;
        E->@base.properties |= kEnemyProps_Invisible;
        E->ridley_var_A = Low(Fn.Ridley_Func_66);
        E->ridley_var_F = 32;
    }

    public static void Ridley_Func_66()  // 0xA6C5C8
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            E->ridley_var_A = Low(Fn.Ridley_Func_67);
            E->ridley_var_F = 256;
        }
    }

    public static void Ridley_Func_67()  // 0xA6C5DA
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if ((--E->ridley_var_F & 0x8000) != 0)
        {
            ushort k = 0;
            SetBossBitForCurArea(1);
            Enemy_ItemDrop_Ridley(k);
            QueueMusic_Delayed8(3);
            E->@base.properties |= kEnemyProps_Deleted;
            E->ridley_var_A = addr_locret_A6C600;
        }
    }

    public static byte Ridley_Func_68()  // 0xA6C601
    {
        Rect16U rect = new Rect16U { x = 128, y = 328, w = 4, h = 4 };
        Ridley_Func_104(0, 0, 0x10, rect.x, rect.y);
        return Shitroid_Func_2(0, rect);
    }

    public static void Ridley_Func_69()  // 0xA6C623
    {
        short v1;
        Enemy_Ridley* E = Get_Ridley(0);
        v1 = (short)(E->ridley_var_27 - 1);
        if (v1 < 0)
        {
            E->ridley_var_27 = 4;
            ushort v2 = (ushort)(E->ridley_var_28 + 1);
            if (!Sign16(E->ridley_var_28 - 9))
                v2 = 0;
            E->ridley_var_28 = v2;
            int v3 = (ushort)(4 * v2) >> 1;
            *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + g_word_A6C66E[v3]), y = (ushort)(E->@base.y_pos + g_word_A6C66E[v3 + 1]) };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 3);
            QueueSfx2_Max3(0x24);
        }
        else
            E->ridley_var_27 = (ushort)v1;
    }

    public static void RidleysExplosion_Init()  // 0xA6C696
    {
        Enemy_Ridley* E = Get_Ridley(cur_enemy_index);
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.vram_tiles_index = 0;
        E->@base.palette_index = 3584;
        ushort ridley_parameter_1 = E->ridley_parameter_1;
        E->ridley_var_F = g_word_A6C6CE[ridley_parameter_1 >> 1];
        ushort Random = NextRandom();
        E->ridley_var_B = (ushort)(Sign16(Random) ? -(Random & 0x130) : Random & 0x130);
        E->ridley_var_C = 0;
        if (ridley_parameter_1 != 0)
            switch (ridley_parameter_1)
            {
                case 2:
                    E->@base.x_pos = tilemap_stuff[32];
                    E->@base.y_pos = tilemap_stuff[33];
                    E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA47;
                    break;
                case 4:
                    E->@base.x_pos = tilemap_stuff[42];
                    E->@base.y_pos = tilemap_stuff[43];
                    E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA4D;
                    break;
                case 6:
                    E->@base.x_pos = tilemap_stuff[52];
                    E->@base.y_pos = tilemap_stuff[53];
                    E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA4D;
                    break;
                case 8:
                    E->@base.x_pos = tilemap_stuff[62];
                    E->@base.y_pos = tilemap_stuff[63];
                    E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA53;
                    break;
                case 0xA:
                    E->@base.x_pos = tilemap_stuff[72];
                    E->@base.y_pos = tilemap_stuff[73];
                    E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA53;
                    break;
                case 0xC:
                    E->@base.x_pos = tilemap_stuff[82];
                    E->@base.y_pos = tilemap_stuff[83];
                    E->@base.current_instruction = g_off_A6C7BA[(byte)((byte)tilemap_stuff[71] + (byte)tilemap_stuff[81] + 8 & 0xF0) >> 4];
                    break;
                case 0xE:
                {
                    ushort v10 = 0;
                    Enemy_Ridley* E0 = Get_Ridley(0);
                    if (E0->ridley_var_10 != 0)
                        v10 = 2;
                    int v13 = v10 >> 1;
                    ushort v14 = (ushort)(E0->@base.x_pos + g_word_A6C804[v13]);
                    E->@base.x_pos = v14;
                    E->@base.y_pos = E0->@base.y_pos;
                    E->@base.current_instruction = g_off_A6C808[v13];
                    break;
                }
                case 0x10:
                {
                    ushort v16 = 0;
                    Enemy_Ridley* E0 = Get_Ridley(0);
                    if (E0->ridley_var_10 != 0)
                        v16 = 2;
                    int v19 = v16 >> 1;
                    ushort v20 = (ushort)(E0->@base.x_pos + g_word_A6C836[v19]);
                    E->@base.x_pos = v20;
                    E->@base.y_pos = (ushort)(E0->@base.y_pos + 22);
                    E->@base.current_instruction = g_off_A6C83A[v19];
                    break;
                }
                case 0x12:
                {
                    ushort v22 = 0;
                    Enemy_Ridley* E0 = Get_Ridley(0);
                    if (E0->ridley_var_10 != 0)
                        v22 = 2;
                    int v25 = v22 >> 1;
                    ushort v26 = (ushort)(E0->@base.x_pos + g_word_A6C868[v25]);
                    E->@base.x_pos = v26;
                    E->@base.y_pos = (ushort)(E0->@base.y_pos - 24);
                    E->@base.current_instruction = g_off_A6C86C[v25];
                    break;
                }
                case 0x14:
                {
                    ushort v28 = 0;
                    Enemy_Ridley* E0 = Get_Ridley(0);
                    if (E0->ridley_var_10 != 0)
                        v28 = 2;
                    int v31 = v28 >> 1;
                    ushort v32 = (ushort)(E0->@base.x_pos + g_word_A6C89A[v31]);
                    E->@base.x_pos = v32;
                    E->@base.y_pos = E0->@base.y_pos;
                    E->@base.current_instruction = g_off_A6C89E[v31];
                    break;
                }
                case 0x16:
                {
                    ushort v34 = 0;
                    Enemy_Ridley* E0 = Get_Ridley(0);
                    if (E0->ridley_var_10 != 0)
                        v34 = 2;
                    int v37 = v34 >> 1;
                    ushort v38 = (ushort)(E0->@base.x_pos + g_word_A6C8CC[v37]);
                    E->@base.x_pos = v38;
                    E->@base.y_pos = (ushort)(E0->@base.y_pos + 7);
                    E->@base.current_instruction = g_off_A6C8D0[v37];
                    break;
                }
                default:
                    Unreachable();
                    while (true)
                    { }
            }
        else
        {
            E->@base.x_pos = tilemap_stuff[22];
            E->@base.y_pos = tilemap_stuff[23];
            E->@base.current_instruction = addr_kRidleysExplosion_Ilist_CA47;
        }
    }

    public static void RidleysExplosion_Main()  // 0xA6C8D4
    {
        short v2;
        RidleysExplosion_Func_1(cur_enemy_index);
        Enemy_RidleysExplosion* E = Get_RidleysExplosion(cur_enemy_index);
        v2 = (short)(abs16(E->ren_var_B) - 4);
        if (v2 < 0)
            v2 = 0;
        E->ren_var_B = (ushort)(Sign16(E->ren_var_B) ? -v2 : v2);
        E->ren_var_C += 4;
        MoveEnemyWithVelocity();
        if ((--E->ren_var_F & 0x8000) != 0)
            EnemyDeathAnimation(cur_enemy_index, 0);
    }

    public static void RidleysExplosion_Func_1(ushort k)  // 0xA6C913
    {
        Enemy_RidleysExplosion* E = Get_RidleysExplosion(k);
        ushort v2 = (ushort)(E->@base.frame_counter & 1);
        ushort v3;
        E->@base.frame_counter = v2;
        if (v2 != 0)
            v3 = (ushort)(E->@base.properties | kEnemyProps_Invisible);
        else
            v3 = (ushort)(E->@base.properties & ~kEnemyProps_Invisible);
        E->@base.properties = v3;
    }

    public static void RidleysExplosion_Func_2()  // 0xA6C932
    {
        SpawnEnemy(0xA6, addr_stru_A6C9E7);
        SpawnEnemy(0xA6, addr_stru_A6C9D7);
        SpawnEnemy(0xA6, addr_stru_A6C9C7);
        SpawnEnemy(0xA6, addr_stru_A6C9B7);
        SpawnEnemy(0xA6, addr_stru_A6C9A7);
        SpawnEnemy(0xA6, addr_stru_A6C997);
        SpawnEnemy(0xA6, addr_stru_A6C987);
        SpawnEnemy(0xA6, addr_stru_A6C9F7);
        SpawnEnemy(0xA6, addr_stru_A6CA07);
        SpawnEnemy(0xA6, addr_stru_A6CA27);
        SpawnEnemy(0xA6, addr_stru_A6CA17);
        SpawnEnemy(0xA6, addr_stru_A6CA37);
    }

    public static void locret_A6CB20()
    {
    }

    public static void Ridley_Func_70()  // 0xA6CAF5
    {
        Ridley_Func_91();
        off_A6CB21[tilemap_stuff[0]]();
        Ridley_Func_86();
        Ridley_Func_87();
        Enemy_Ridley* E = Get_Ridley(0);
        if ((E->ridley_var_1B | (ushort)(samus_invincibility_timer | E->@base.properties & kEnemyProps_Tangible)) == 0)
            Ridley_Func_127();
    }

    public static void Ridley_Func_71()  // 0xA6CB33
    {
        tilemap_stuff[10] = 8;
        Ridley_Func_75();
        tilemap_stuff[0] = 3;
    }

    public static void Ridley_Func_72()  // 0xA6CB45
    {
        tilemap_stuff[10] = 8;
        Ridley_Func_75();
    }

    public static void Ridley_Func_73()  // 0xA6CB4E
    {
        tilemap_stuff[10] = 3;
        Ridley_Func_75();
        tilemap_stuff[0] = 6;
    }

    public static void Ridley_Func_74()  // 0xA6CB60
    {
        tilemap_stuff[10] = 2;
        Ridley_Func_75();
        tilemap_stuff[0] = 7;
    }

    public static void Ridley_Func_75()  // 0xA6CB72
    {
        if (Get_Ridley(0)->ridley_var_10 != 0)
        {
            tilemap_stuff[13] = 0x4000;
            tilemap_stuff[14] = 0xffff;
        }
        else
        {
            tilemap_stuff[14] = 0x4000;
            tilemap_stuff[13] = 0xffff;
        }
        Ridley_CBC7();
        if ((tilemap_stuff[76] | (ushort)(tilemap_stuff[66] | tilemap_stuff[56] | tilemap_stuff[46] | tilemap_stuff[36] | tilemap_stuff[26] | tilemap_stuff[16])) == 0)
            tilemap_stuff[0] = 4;
    }

    public static void Ridley_CBC0()  // 0xA6CBC0
    {
        Ridley_Func_79();
        Ridley_CBDC();
    }

    public static void Ridley_CBC7()  // 0xA6CBC7
    {
        Ridley_Func_83();
        Ridley_CBDC();
    }

    public static void Ridley_CBCE()  // 0xA6CBCE
    {
        Ridley_Func_84();
        Ridley_CBDC();
    }

    public static void Ridley_CBD5()  // 0xA6CBD5
    {
        Ridley_Func_81();
        Ridley_CBDC();
    }

    public static void Ridley_CBDC()  // 0xA6CBDC
    {
        ushort v0 = 7;
        ushort v1 = 0;
        do
        {
            Ridley_Func_88(v1);
            v1 += 20;
        }
        while (v0-- != 1);
    }

    public static void Ridley_Func_77()  // 0xA6CBFE
    {
        int v0 = Get_Ridley(0)->ridley_var_10;
        tilemap_stuff[11] = g_word_A6CC12[v0];
        tilemap_stuff[12] = g_word_A6CC18[v0];
    }

    public static byte Ridley_Func_78()  // 0xA6CC1E
    {
        return (byte)((tilemap_stuff[76] & (ushort)(tilemap_stuff[66] & tilemap_stuff[56] & tilemap_stuff[46] & tilemap_stuff[36] & tilemap_stuff[26] & tilemap_stuff[16])) != 0 ? 1 : 0);
    }

    public static void Ridley_Func_79()  // 0xA6CC39
    {
        Ridley_Func_77();
        if (Ridley_Func_78() != 0)
            if (Ridley_Func_80_DoubleRet() != 0)
                return;
        if ((tilemap_stuff[76] | (ushort)(tilemap_stuff[66] | tilemap_stuff[56] | tilemap_stuff[46] | tilemap_stuff[36] | tilemap_stuff[26] | tilemap_stuff[16])) == 0)
        {
            tilemap_stuff[16] = 0x8000;
            tilemap_stuff[13] = 0xffff;
            tilemap_stuff[14] = 0xffff;
            ushort v0 = 2;
            if (samus_x_pos < 0x70)
                v0 = 1;
            tilemap_stuff[10] = v0;
        }
    }

    public static byte Ridley_Func_80_DoubleRet()  // 0xA6CC7D
    {
        Enemy_Ridley* E = null;
        bool retval = false;
        ushort v1 = 0;
        E = Get_Ridley(0);
        retval = false;
        if (tilemap_stuff[2] != 0 && (tilemap_stuff[13] & tilemap_stuff[14] & 0x8000) != 0)
            goto LABEL_7;
        if (tilemap_stuff[1] == 0)
            goto LABEL_9;
        if (!((byte)random_number >= 0xF0))
            goto end_1;
        LABEL_7:
        v1 = (ushort)(tilemap_stuff[2] - 1);
        goto LABEL_8;
        end_1:
        ;
        if (!(abs16((ushort)(samus_x_pos - E->@base.x_pos)) < 0x80))
            goto end_2;
        v1 = 0;
        LABEL_8:
        Ridley_Func_89(v1);
        retval = true;
        end_2:
        ;
        LABEL_9:
        tilemap_stuff[2] = 0;
        return (byte)(retval ? 1 : 0);
    }

    public static void Ridley_Func_81()  // 0xA6CCBD
    {
        Ridley_Func_77();
        if ((Ridley_Func_78() & 1) != 0)
            if (Ridley_Func_82_DoubleRet())
                return;
        if ((tilemap_stuff[76] | (ushort)(tilemap_stuff[66] | tilemap_stuff[56] | tilemap_stuff[46] | tilemap_stuff[36] | tilemap_stuff[26] | tilemap_stuff[16])) == 0)
        {
            tilemap_stuff[16] = 0x8000;
            tilemap_stuff[13] = 0xffff;
            tilemap_stuff[14] = 0xffff;
            ushort v0 = 2;
            if (samus_x_pos < 0x70)
                v0 = 1;
            tilemap_stuff[10] = v0;
        }
    }

    public static bool Ridley_Func_82_DoubleRet()
    {
        if (tilemap_stuff[2] != 0)
            if ((tilemap_stuff[13] & tilemap_stuff[14] & 0x8000) != 0)
            {
                Ridley_Func_89(1);
                tilemap_stuff[2] = 0;
                return true;
            }
        return false;
    }

    public static void Ridley_Func_83()  // 0xA6CD24
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Ridley_Func_77();
        if ((Ridley_Func_78() & 1) != 0 && ((byte)random_number >= 0xF0 || abs16((ushort)(samus_x_pos - E->@base.x_pos)) < 0x80) && (tilemap_stuff[13] & tilemap_stuff[14] & 0x8000) != 0)
        {
            tilemap_stuff[13] = 16128;
            tilemap_stuff[10] = 8;
        }
        else if ((tilemap_stuff[76] | (ushort)(tilemap_stuff[66] | tilemap_stuff[56] | tilemap_stuff[46] | tilemap_stuff[36] | tilemap_stuff[26] | tilemap_stuff[16])) == 0)
        {
            if ((Get_Ridley(0)->ridley_var_C & 0x8000) == 0)
                tilemap_stuff[0] = 5;
            tilemap_stuff[13] = 0xffff;
            tilemap_stuff[14] = 0xffff;
            ushort v1 = tilemap_stuff[8];
            if (tilemap_stuff[8] == 0 || After(v1 = (ushort)(tilemap_stuff[8] - 1), (tilemap_stuff[8] = v1) != 0))
                tilemap_stuff[10] = v1;
            else
            {
                tilemap_stuff[16] = 0x8000;
                Ridley_Func_85();
                tilemap_stuff[10] = 8;
            }
        }
    }

    public static void Ridley_Func_84()  // 0xA6CDAA
    {
        Enemy_Ridley* E = Get_Ridley(0);
        Ridley_Func_77();
        if ((Ridley_Func_78() & 1) != 0 && ((byte)random_number >= 0xF0 || abs16((ushort)(samus_x_pos - E->@base.x_pos)) < 0x80) && (tilemap_stuff[13] & tilemap_stuff[14] & 0x8000) != 0)
        {
            tilemap_stuff[13] = 16128;
            tilemap_stuff[10] = 8;
        }
        else if ((tilemap_stuff[76] | (ushort)(tilemap_stuff[66] | tilemap_stuff[56] | tilemap_stuff[46] | tilemap_stuff[36] | tilemap_stuff[26] | tilemap_stuff[16])) == 0)
        {
            if ((E->ridley_var_C & 0x8000) == 0)
            {
                tilemap_stuff[0] = 6;
                tilemap_stuff[20] = 2560;
                tilemap_stuff[30] = 2560;
                tilemap_stuff[40] = 2560;
                tilemap_stuff[50] = 2560;
                tilemap_stuff[60] = 2560;
                tilemap_stuff[70] = 2560;
                tilemap_stuff[80] = 2560;
                tilemap_stuff[21] = 0x4000;
                tilemap_stuff[31] = 0x4000;
                tilemap_stuff[41] = 0x4000;
                tilemap_stuff[51] = 0x4000;
                tilemap_stuff[61] = 0x4000;
                tilemap_stuff[71] = 0x4000;
                tilemap_stuff[81] = 0x4000;
                tilemap_stuff[16] = 0x8000;
            }
            tilemap_stuff[13] = 0xffff;
            tilemap_stuff[14] = 0xffff;
            ushort v1 = tilemap_stuff[8];
            if (tilemap_stuff[8] != 0)
            {
                v1 = (ushort)(tilemap_stuff[8] - 1);
                tilemap_stuff[8] = v1;
                if (v1 == 0)
                {
                    tilemap_stuff[16] = 0x8000;
                    Ridley_Func_85();
                    v1 = 8;
                }
            }
            tilemap_stuff[10] = v1;
        }
    }

    public static void Ridley_Func_85()  // 0xA6CE65
    {
        tilemap_stuff[21] = (ushort)((byte)tilemap_stuff[21] | 0x4000);
        tilemap_stuff[31] = (ushort)((byte)tilemap_stuff[31] | 0x4000);
        tilemap_stuff[41] = (ushort)((byte)tilemap_stuff[41] | 0x4000);
        tilemap_stuff[51] = (ushort)((byte)tilemap_stuff[51] | 0x4000);
        tilemap_stuff[61] = (ushort)(tilemap_stuff[21] & 0x4FF | 0x4000);
        tilemap_stuff[71] = (ushort)((byte)tilemap_stuff[71] | 0x4000);
        tilemap_stuff[81] = (ushort)((byte)tilemap_stuff[81] | 0x4000);
    }

    public static void Ridley_Func_86()  // 0xA6CEBA
    {
        short v1;
        Enemy_Ridley* E = Get_Ridley(0);
        tilemap_stuff[23] = (ushort)(tilemap_stuff[25] + E->@base.y_pos + 16);
        tilemap_stuff[33] = (ushort)(tilemap_stuff[35] + tilemap_stuff[23]);
        tilemap_stuff[43] = (ushort)(tilemap_stuff[45] + tilemap_stuff[35] + tilemap_stuff[23]);
        tilemap_stuff[53] = (ushort)(tilemap_stuff[55] + tilemap_stuff[43]);
        tilemap_stuff[63] = (ushort)(tilemap_stuff[65] + tilemap_stuff[55] + tilemap_stuff[43]);
        tilemap_stuff[73] = (ushort)(tilemap_stuff[75] + tilemap_stuff[63]);
        tilemap_stuff[83] = (ushort)(tilemap_stuff[85] + tilemap_stuff[75] + tilemap_stuff[63]);
        v1 = (short)(E->ridley_var_10 - 1);
        if (E->ridley_var_10 != 1)
            v1 = (short)(tilemap_stuff[24] + g_word_A6CF54[E->ridley_var_10]);
        tilemap_stuff[22] = (ushort)(E->@base.x_pos + v1);
        if (E->ridley_var_10 == 1)
        {
            tilemap_stuff[32] = E->@base.x_pos;
            tilemap_stuff[42] = tilemap_stuff[32];
            tilemap_stuff[52] = tilemap_stuff[32];
            tilemap_stuff[62] = tilemap_stuff[32];
            tilemap_stuff[72] = tilemap_stuff[32];
            tilemap_stuff[82] = tilemap_stuff[32];
        }
        else
        {
            tilemap_stuff[32] = (ushort)(tilemap_stuff[34] + tilemap_stuff[22]);
            tilemap_stuff[42] = (ushort)(tilemap_stuff[44] + tilemap_stuff[34] + tilemap_stuff[22]);
            tilemap_stuff[52] = (ushort)(tilemap_stuff[54] + tilemap_stuff[42]);
            tilemap_stuff[62] = (ushort)(tilemap_stuff[64] + tilemap_stuff[54] + tilemap_stuff[42]);
            tilemap_stuff[72] = (ushort)(tilemap_stuff[74] + tilemap_stuff[62]);
            tilemap_stuff[82] = (ushort)(tilemap_stuff[84] + tilemap_stuff[74] + tilemap_stuff[62]);
        }
    }

    public static void Ridley_Func_87()  // 0xA6CF5A
    {
        if (tilemap_stuff[30] != 0)
        {
            if ((short)(tilemap_stuff[30] - tilemap_stuff[29]) < 0)
                tilemap_stuff[30] = 0;
            ushort v0 = (ushort)(tilemap_stuff[9] + tilemap_stuff[29]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[29] - 6144))
                v0 = 6144;
            tilemap_stuff[29] = v0;
        }
        else if ((short)(2048 - tilemap_stuff[29]) < 0)
            tilemap_stuff[29] -= 128;
        if (tilemap_stuff[40] != 0)
        {
            if ((short)(tilemap_stuff[40] - tilemap_stuff[39]) < 0)
                tilemap_stuff[40] = 0;
            ushort v1 = (ushort)(tilemap_stuff[9] + tilemap_stuff[39]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[39] - 6144))
                v1 = 6144;
            tilemap_stuff[39] = v1;
        }
        else if ((short)(2048 - tilemap_stuff[39]) < 0)
            tilemap_stuff[39] -= 128;
        if (tilemap_stuff[50] != 0)
        {
            if ((short)(tilemap_stuff[50] - tilemap_stuff[49]) < 0)
                tilemap_stuff[50] = 0;
            ushort v2 = (ushort)(tilemap_stuff[9] + tilemap_stuff[49]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[49] - 5632))
                v2 = 5632;
            tilemap_stuff[49] = v2;
        }
        else if ((short)(2048 - tilemap_stuff[49]) < 0)
            tilemap_stuff[49] -= 128;
        if (tilemap_stuff[60] != 0)
        {
            if ((short)(tilemap_stuff[60] - tilemap_stuff[59]) < 0)
                tilemap_stuff[60] = 0;
            ushort v3 = (ushort)(tilemap_stuff[9] + tilemap_stuff[59]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[59] - 5632))
                v3 = 5632;
            tilemap_stuff[59] = v3;
        }
        else if ((short)(2048 - tilemap_stuff[59]) < 0)
            tilemap_stuff[59] -= 128;
        if (tilemap_stuff[70] != 0)
        {
            if ((short)(tilemap_stuff[70] - tilemap_stuff[69]) < 0)
                tilemap_stuff[70] = 0;
            ushort v4 = (ushort)(tilemap_stuff[9] + tilemap_stuff[69]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[69] - 4608))
                v4 = 4608;
            tilemap_stuff[69] = v4;
        }
        else if ((short)(2048 - tilemap_stuff[69]) < 0)
            tilemap_stuff[69] -= 128;
        if (tilemap_stuff[80] != 0)
        {
            if ((short)(tilemap_stuff[80] - tilemap_stuff[79]) < 0)
                tilemap_stuff[80] = 0;
            ushort v5 = (ushort)(tilemap_stuff[9] + tilemap_stuff[79]);
            if (!Sign16(tilemap_stuff[9] + tilemap_stuff[79] - 1280))
                v5 = 1280;
            tilemap_stuff[79] = v5;
        }
        else if ((short)(1280 - tilemap_stuff[79]) < 0)
            tilemap_stuff[79] -= 128;
    }

    public static void Ridley_Func_88(ushort k)  // 0xA6D09F
    {
        short v6 = 0;
        ushort v2 = 0;
        int v1 = 0;
        int v4 = 0;
        ushort v5 = 0;
        int v3 = 0;
        ushort r18 = 0;
        int v7 = 0;
        v1 = k >> 1;
        if ((tilemap_stuff[v1 + 16] & 0x8000) != 0)
        {
            v4 = k >> 1;
            v5 = tilemap_stuff[v4 + 17];
            if (v5 < tilemap_stuff[15])
            {
                tilemap_stuff[(k >> 1) + 17] += tilemap_stuff[10];
                return;
            }
            if (v5 != 0xFFFF)
            {
                tilemap_stuff[v4 + 17] = 0xffff;
                tilemap_stuff[v4 + 26] = 0x8000;
                tilemap_stuff[v4 + 28] = tilemap_stuff[v4 + 18];
            }
            if ((tilemap_stuff[v4 + 18] & 0x8000) != 0)
                goto end_3;
            if ((tilemap_stuff[14] & 0x8000) == 0)
                goto else_2;
            v2 = (ushort)(tilemap_stuff[10] + tilemap_stuff[v4 + 21]);
            if (!((short)(v2 - tilemap_stuff[12]) >= 0))
                goto end_1;
        LABEL_15:
            tilemap_stuff[v4 + 18] = 0x8000;
            v2 = tilemap_stuff[12];
        end_1:
            ;
            goto end_2;
        else_2:
            ;
            tilemap_stuff[v4 + 20] = 3072;
            v2 = (ushort)(tilemap_stuff[10] + tilemap_stuff[v4 + 21]);
            if (!((short)(v2 - tilemap_stuff[14]) >= 0))
                goto end_5;
            if (!(k == 0 || tilemap_stuff[v4 + 6] == 0))
                goto end_4;
            tilemap_stuff[v4 + 21] = tilemap_stuff[14];
        LABEL_3:
            ;
            v3 = k >> 1;
            tilemap_stuff[v3 + 16] = 0;
            tilemap_stuff[v3 + 17] = 0;
            tilemap_stuff[v3 + 18] ^= 0x8000;
            return;
        end_4:
            ;
            goto LABEL_15;
        end_5:
            ;
        end_2:
            ;
        LABEL_24:
            tilemap_stuff[v4 + 21] = v2;
            goto LABEL_25;
        end_3:
            ;
            if ((tilemap_stuff[13] & 0x8000) == 0)
                goto else_7;
            v6 = (short)(tilemap_stuff[v4 + 21] - tilemap_stuff[10] - 1);
            if (!((short)(v6 - tilemap_stuff[11]) < 0))
                goto end_6;
        LABEL_22:
            tilemap_stuff[v4 + 18] = 0;
            v2 = tilemap_stuff[11];
            goto LABEL_24;
        end_6:
            ;
            goto end_7;
        else_7:
            ;
            tilemap_stuff[v4 + 20] = 3072;
            v6 = (short)(tilemap_stuff[v4 + 21] - tilemap_stuff[10] - 1);
            if ((short)(v6 - tilemap_stuff[13]) < 0)
            {
                if (k == 0 || tilemap_stuff[v4 + 6] == 0)
                {
                    tilemap_stuff[v4 + 21] = tilemap_stuff[13];
                    goto LABEL_3;
                }
                goto LABEL_22;
            }
        end_7:
            ;
            v2 = (ushort)(v6 + 1);
            goto LABEL_24;
        }
        v2 = tilemap_stuff[v1 + 21];
        LABEL_25:
        ;
        r18 = (byte)v2;
        if (k != 0)
            r18 = (byte)((byte)tilemap_stuff[(k >> 1) + 11] + r18);
        v7 = k >> 1;
        tilemap_stuff[v7 + 24] = ComputeSinMult((byte)(tilemap_stuff[v7 + 19] >> 8), r18);
        tilemap_stuff[v7 + 25] = ComputeCosMult((byte)(tilemap_stuff[v7 + 19] >> 8), r18);
    }

    public static void Ridley_Func_89(ushort a)  // 0xA6D19D
    {
        ushort v1 = default;
        ushort r18 = default;
        ushort r20 = default;
        sbyte v2 = default;
        v2 = (sbyte)a;
        Lo(ref v1) = 0;
        Hi(ref v1) = (byte)v2;
        tilemap_stuff[5] = v1;
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_10 != 1 && E->ridley_var_01 != 0)
        {
            Point16U pt = default;
            if (Ridley_Func_90(&pt) != 0)
            {
                r18 = (ushort)(pt.x - tilemap_stuff[22]);
                r20 = (ushort)(pt.y - tilemap_stuff[23]);
            }
            else
            {
                r18 = (ushort)(samus_x_pos - tilemap_stuff[22]);
                r20 = (ushort)(samus_y_pos + 24 - tilemap_stuff[23]);
            }
            r18 = (byte)-(CalculateAngleFromXY(r18, r20) + 0x80);
            if (E->ridley_var_10 != 0)
            {
                ushort v7 = r18;
                if (r18 >= 0x18 && r18 < 0xE8)
                    v7 = 24;
                ushort v8 = (ushort)(tilemap_stuff[5] + v7 + 0x4000);
                if (v8 >= tilemap_stuff[21])
                {
                    tilemap_stuff[14] = v8;
                    tilemap_stuff[10] = 8;
                }
            }
            else
            {
                ushort v5 = r18;
                if (r18 >= 0x18 && r18 < 0xE8)
                    v5 = 232;
                ushort v6 = (ushort)(v5 + 16128 - tilemap_stuff[5]);
                if (v6 < tilemap_stuff[21])
                {
                    tilemap_stuff[13] = v6;
                    tilemap_stuff[10] = 8;
                }
            }
        }
    }

    public static byte Ridley_Func_90(Point16U* @out)  // 0xA6D242
    {
        Rect16U rect = new Rect16U { x = tilemap_stuff[82], y = tilemap_stuff[83], w = 64, h = 64 };
        if (projectile_counter == 0)
            return 0;
        ushort v1 = 0;
        while (true)
        {
            int v2 = v1 >> 1;
            if (((byte)(projectile_type[v2] >> 8) & 0xF) == 1 || ((byte)(projectile_type[v2] >> 8) & 0xF) == 2)
            {
                ushort v3 = abs16((ushort)(projectile_x_pos[v2] - rect.x));
                bool v4 = v3 < projectile_x_radius[v2];
                ushort v5 = (ushort)(v3 - projectile_x_radius[v2]);
                if (v4 || v5 < rect.w)
                {
                    ushort v6 = abs16((ushort)(projectile_y_pos[v2] - rect.y));
                    v4 = v6 < projectile_y_radius[v2];
                    ushort v7 = (ushort)(v6 - projectile_y_radius[v2]);
                    if (v4 || v7 < rect.h)
                        break;
                }
            }
            v1 += 2;
            if ((short)(v1 - 10) >= 0)
                return 0;
        }
        int v8 = v1 >> 1;
        @out->x = projectile_x_pos[v8];
        @out->y = projectile_y_pos[v8];
        return 1;
    }

    public static void Ridley_Func_91()  // 0xA6D2AA
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (!Sign16(tilemap_stuff[10] - 8))
        {
            ushort v1 = (ushort)(E->ridley_var_0E + 1);
            E->ridley_var_0E = v1;
            if (Sign16(v1 - 16))
                return;
            if (E->ridley_var_0F == 0)
                QueueSfx3_Max6(0x21);
        }
        E->ridley_var_0E = 0;
    }

    public static void Ridley_Func_92()  // 0xA6D2D6
    {
        tilemap_stuff[10] = 1;
        tilemap_stuff[11] = 16368;
        tilemap_stuff[12] = 16448;
        tilemap_stuff[13] = 0xffff;
        tilemap_stuff[14] = 0xffff;
        tilemap_stuff[9] = 240;
        tilemap_stuff[15] = 16;
        tilemap_stuff[17] = 17;
        tilemap_stuff[27] = 17;
        tilemap_stuff[37] = 17;
        tilemap_stuff[47] = 17;
        tilemap_stuff[57] = 17;
        tilemap_stuff[67] = 17;
        tilemap_stuff[77] = 17;
        Ridley_Func_93(0x2024, addr_word_A6D36E);
        Ridley_Func_93(0x2026, addr_word_A6D37C);
        Ridley_Func_93(0x202A, addr_word_A6D38A);
        Ridley_Func_93(0x202C, addr_word_A6D398);
        Ridley_Func_93(0x202E, addr_word_A6D3A6);
        tilemap_stuff[16] = 0;
        tilemap_stuff[26] = 0;
        tilemap_stuff[36] = 0;
        tilemap_stuff[46] = 0;
        tilemap_stuff[56] = 0;
        tilemap_stuff[66] = 0;
        tilemap_stuff[76] = 0;
    }

    public static void Ridley_Func_93(ushort j, ushort k)  // 0xA6D3B4
    {
        ushort* dst = (ushort*)(g_ram + j);
        ushort* src = (ushort*)RomPtr(0xA6, k);
        int v3 = 7;
        do
        {
            *dst = *src;
            dst += 10;
            src++;
        }
        while (--v3 != 0);
    }

    public static void Ridley_Func_95()  // 0xA6D3D9
    {
        Ridley_Func_D3DC(0x8000);
    }

    public static void Ridley_Func_D3DC(ushort a)  // 0xA6D3DC
    {
        tilemap_stuff[16] = a;
        tilemap_stuff[26] = a;
        tilemap_stuff[36] = a;
        tilemap_stuff[46] = a;
        tilemap_stuff[56] = a;
        tilemap_stuff[66] = a;
        tilemap_stuff[76] = a;
    }

    public static void Ridley_Func_96()  // 0xA6D3F9
    {
        short v0;
        Ridley_Func_93(0x2026, addr_word_A6D37C);
        v0 = 7;
        ushort v1 = 0;
        do
        {
            int v2 = v1 >> 1;
            tilemap_stuff[v2 + 21] = (ushort)(0x8000 - tilemap_stuff[v2 + 21]);
            tilemap_stuff[v2 + 18] |= 0x8000;
            v1 += 20;
            --v0;
        }
        while (v0 != 0);
    }

    public static void Ridley_Func_98()  // 0xA6D453
    {
        ushort enemy_ptr = Get_Ridley(cur_enemy_index)->@base.enemy_ptr;
        byte* v1 = RomPtr(0xA0, enemy_ptr);
        Samus_DealDamage(SuitDamageDivision(Word(v1 + 6)));
    }

    public static void Ridley_Func_99(ushort a)  // 0xA6D467
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->@base.current_instruction = a;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void Ridley_Func_100()  // 0xA6D474
    {
        short v0;
        v0 = 0;
        Enemy_Ridley* E = Get_Ridley(0);
        ushort health = E->@base.health;
        if (health < 0x2328)
        {
            v0 = 1;
            if (health < 0x1518)
            {
                v0 = 2;
                if (health < 0x708)
                    v0 = 3;
            }
        }
        E->ridley_var_12 = (ushort)v0;
        if ((short)(v0 - 1) >= 0)
            Ridley_D495((ushort)(v0 - 1));
    }

    public static void Ridley_D495(ushort r18)  // 0xA6D495
    {
        if (palette_change_num == 0)
            WriteColorsToPalette(0x1E2, 0xa6, (ushort)(28 * r18 - 7062), 0xE);
    }

    public static void Ridley_Func_101()  // 0xA6D4B5
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->ridley_var_01 != 0 && E->ridley_var_0D >= 0x32)
            Ridley_D495((ushort)(E->ridley_var_0D >= 0x46 ? 2 : 0));
    }

    public static void Ridley_Func_102()  // 0xA6D4DA
    {
        short v0;
        v0 = 3584;
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->@base.flash_timer >= 2 && (random_enemy_counter + 1 & 2) != 0)
            v0 = 0;
        E->ridley_var_0C = (ushort)v0;
    }

    public static byte Ridley_Func_103(ushort k, ushort j)  // 0xA6D4F9
    {
        ushort prod = Mult8x8((byte)(j >> 4), (byte)room_width_in_blocks);
        return (byte)((level_data[prod + (k >> 4)] & 0xF000) != 0 ? 1 : 0);
    }

    public static void Ridley_Func_104_0(ushort k, ushort j, ushort r18, ushort r20)  // 0xA6D523
    {
        Ridley_Func_104(k, j, 0, r18, r20);
    }

    public static void Ridley_Func_104(ushort k, ushort j, ushort a, ushort r18, ushort r20)  // 0xA6D526
    {
        short v4;
        short v6;
        short v8;
        short v9;
        short v11;
        short ridley_var_C;
        short v17;
        ushort R26 = a;
        ushort r24 = g_byte_A6D61F[j];
        Ridley_Func_105(k, r18, r24, a);
        Enemy_Ridley* E = Get_Ridley(k);
        v4 = (short)(E->@base.y_pos - r20);
        if (v4 != 0)
            if (v4 >= 0)
            {
                ushort RegWord = SnesDivide((ushort)v4, (byte)r24);
                if (RegWord == 0)
                    RegWord = 1;
                ushort r22 = RegWord;
                ridley_var_C = (short)E->ridley_var_C;
                bool v14 = false;
                if (ridley_var_C >= 0)
                {
                    ushort v15 = (ushort)(ridley_var_C - R26);
                    v15 -= 8;
                    ushort v16 = r22;
                    ridley_var_C = (short)(v15 - v16);
                }
                v17 = (short)(ridley_var_C - r22);
                if (Sign16(v17 + 1280))
                    v17 = -1280;
                E->ridley_var_C = (ushort)v17;
            }
            else
            {
                ushort v5 = SnesDivide((ushort)(r20 - E->@base.y_pos), (byte)r24);
                if (v5 == 0)
                    v5 = 1;
                ushort r22 = v5;
                v6 = (short)E->ridley_var_C;
                bool v7 = false;
                if (v6 < 0)
                {
                    v8 = (short)(R26 + v6);
                    v8 += 8;
                    v9 = v8;
                    v6 = (short)(r22 + v9);
                }
                v11 = (short)(r22 + v6);
                if (!Sign16(v11 - 1280))
                    v11 = 1280;
                E->ridley_var_C = (ushort)v11;
            }
    }

    public static void Ridley_Func_105(ushort k, ushort r18, ushort r24, ushort r26)  // 0xA6D5A9
    {
        short v2;
        short v4;
        short v6;
        short v7;
        short v9;
        short ridley_var_B;
        short v15;
        Enemy_Ridley* E = Get_Ridley(k);
        v2 = (short)(E->@base.x_pos - r18);
        if (v2 != 0)
            if (v2 >= 0)
            {
                ushort RegWord = SnesDivide((ushort)v2, (byte)r24);
                if (RegWord == 0)
                    RegWord = 1;
                ushort r22 = RegWord;
                ridley_var_B = (short)E->ridley_var_B;
                bool v12 = false;
                if (ridley_var_B >= 0)
                {
                    ushort v13 = (ushort)(ridley_var_B - r26);
                    v13 -= 8;
                    ushort v14 = r22;
                    ridley_var_B = (short)(v13 - v14);
                }
                v15 = (short)(ridley_var_B - r22);
                if (Sign16(v15 + 1280))
                    v15 = -1280;
                E->ridley_var_B = (ushort)v15;
            }
            else
            {
                ushort v3 = SnesDivide((ushort)(r18 - E->@base.x_pos), (byte)r24);
                if (v3 == 0)
                    v3 = 1;
                ushort r22 = v3;
                v4 = (short)E->ridley_var_B;
                if (v4 < 0)
                {
                    v6 = (short)(r26 + v4);
                    v6 += 8;
                    v7 = v6;
                    v4 = (short)(r22 + v7);
                }
                v9 = (short)(r22 + v4);
                if (!Sign16(v9 - 1280))
                    v9 = 1280;
                E->ridley_var_B = (ushort)v9;
            }
    }

    public static void Ridley_Func_106(ushort k, ushort j, ushort r18, ushort r20)  // 0xA6D62F
    {
        short v3;
        short v5;
        short v6;
        short ridley_var_C;
        short v9;
        ushort r24 = g_byte_A6D712[j];
        Ridley_Func_107(k, r18, r24);
        Enemy_Ridley* E = Get_Ridley(k);
        v3 = (short)(E->@base.y_pos - r20);
        if (v3 != 0)
            if (v3 >= 0)
            {
                ushort RegWord = SnesDivide((ushort)v3, (byte)r24);
                if (RegWord == 0)
                    RegWord = 1;
                ushort r22 = RegWord;
                ridley_var_C = (short)E->ridley_var_C;
                if (ridley_var_C >= 0)
                    ridley_var_C = (short)(ridley_var_C - r22 - r22);
                v9 = (short)(ridley_var_C - r22);
                if (Sign16(v9 + 1280))
                    v9 = -1280;
                E->ridley_var_C = (ushort)v9;
            }
            else
            {
                ushort v4 = SnesDivide((ushort)(r20 - E->@base.y_pos), (byte)r24);
                if (v4 == 0)
                    v4 = 1;
                ushort r22 = v4;
                v5 = (short)E->ridley_var_C;
                if (v5 < 0)
                    v5 += (short)(r22 + r22);
                v6 = (short)(r22 + v5);
                if (!Sign16(v6 - 1280))
                    v6 = 1280;
                E->ridley_var_C = (ushort)v6;
            }
    }

    public static void Ridley_Func_107(ushort k, ushort r18, ushort r24)  // 0xA6D6A6
    {
        Enemy_Ridley* E = Get_Ridley(k);
        short v2 = (short)(E->@base.x_pos - r18);
        if (v2 == 0)
            return;
        if (v2 >= 0)
        {
            ushort RegWord = SnesDivide((ushort)v2, (byte)r24);
            ushort r22 = RegWord = (ushort)(RegWord != 0 ? RegWord : 1);
            short s = (short)E->ridley_var_B;
            if (s >= 0)
                s -= (short)(2 * RegWord);
            s -= (short)RegWord;
            E->ridley_var_B = (ushort)(Sign16(s + 1280) ? -1280 : s);
        }
        else
        {
            ushort v3 = SnesDivide((ushort)(r18 - E->@base.x_pos), (byte)r24);
            ushort r22 = (ushort)(v3 != 0 ? v3 : 1);
            short s = (short)E->ridley_var_B;
            if (s < 0)
                s += (short)(2 * r22);
            s += (short)r22;
            E->ridley_var_B = (ushort)(!Sign16(s - 1280) ? 1280 : s);
        }
    }

    public static void Ridley_Func_111(ushort r18, ushort r20, ushort r22)  // 0xA6D800
    {
        Enemy_Ridley* E = null;
        ushort v2 = 0;
        ushort v1 = 0;
        ushort v3 = 0;
        E = Get_Ridley(0);
        if (r22 != E->ridley_var_0B)
            if ((short)(r22 - E->ridley_var_0B) >= 0)
            {
                v2 = (ushort)(E->ridley_var_0B + 32);
                if (!Sign16(v2 - r22))
                    v2 = r22;
                E->ridley_var_0B = v2;
            }
            else
            {
                v1 = (ushort)(E->ridley_var_0B - 32);
                if (Sign16(v1 - r22))
                    v1 = r22;
                E->ridley_var_0B = v1;
            }
        if ((r18 & 0x8000) == 0)
            goto else_2;
        v3 = (ushort)(E->ridley_var_0A + r18);
        if (!Sign16(v3 - r20))
            goto end_1;
        LABEL_13:
        v3 = r20;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        v3 = (ushort)(E->ridley_var_0A + r18);
        if (!Sign16(v3 - r20))
            goto LABEL_13;
        end_2:
        ;
        E->ridley_var_0A = v3;
        r18 = (byte)(v3 >> 8);
        E->ridley_var_B = Math_MultBySin(E->ridley_var_0B, r18);
        E->ridley_var_C = Math_MultByCos(E->ridley_var_0B, r18);
    }

    public static void Ridley_Func_112()  // 0xA6D86B
    {
        Enemy_Ridley* Ridley;
        ushort v1;
        Enemy_Ridley* v2;
        ushort ridley_var_23;
        ushort ridley_var_21;
        Ridley = Get_Ridley(0);
        Ridley->ridley_var_1F = 0;
        v1 = cur_enemy_index;
        v2 = Get_Ridley(cur_enemy_index);
        int with_carry = (byte)(v2->@base.x_subpos >> 8) + (byte)v2->ridley_var_B;
        Hi(ref v2->@base.x_subpos) = (byte)with_carry;
        ridley_var_23 = (ushort)(v2->@base.x_pos + (sbyte)(v2->ridley_var_B >> 8) + (with_carry >> 8));
        if ((short)(ridley_var_23 - Ridley->ridley_var_22) >= 0)
        {
            if ((short)(ridley_var_23 - Ridley->ridley_var_23) >= 0)
            {
                v2->ridley_var_B = 0;
                Ridley->ridley_var_1F = 2;
                ridley_var_23 = Ridley->ridley_var_23;
            }
            v2->@base.x_pos = ridley_var_23;
        }
        else
        {
            Ridley_Func_113(v1);
            v2->@base.x_pos = Ridley->ridley_var_22;
            v2->ridley_var_B = 0;
            Ridley->ridley_var_1F = 1;
        }
        with_carry = (byte)(v2->@base.y_subpos >> 8) + (byte)v2->ridley_var_C;
        Hi(ref v2->@base.y_subpos) = (byte)with_carry;
        ridley_var_21 = (ushort)(v2->@base.y_pos + (sbyte)(v2->ridley_var_C >> 8) + (with_carry >> 8));
        if ((short)(ridley_var_21 - Ridley->ridley_var_20) >= 0)
        {
            if ((short)(ridley_var_21 - Ridley->ridley_var_21) >= 0)
            {
                v2->ridley_var_C = 0;
                Ridley->ridley_var_1F = 8;
                ridley_var_21 = Ridley->ridley_var_21;
            }
            v2->@base.y_pos = ridley_var_21;
        }
        else
        {
            v2->@base.y_pos = Ridley->ridley_var_20;
            v2->ridley_var_C = 0;
            Ridley->ridley_var_1F = 4;
        }
    }

    public static void Ridley_Func_113(ushort k)  // 0xA6D914
    {
        if (area_index != 2)
        {
            Enemy_Ridley* E = Get_Ridley(k);
            ushort r18 = abs16(E->ridley_var_B);
            ushort v2 = abs16(E->ridley_var_C);
            if (v2 < r18)
                v2 = r18;
            if (v2 >= 0x280)
            {
                ushort v3;
                if (area_index == 2)
                    v3 = 24;
                else
                    v3 = 33;
                earthquake_type = v3;
                earthquake_timer = 12;
            }
        }
    }

    public static void Ridley_Func_114()  // 0xA6D955
    {
        Enemy_Ridley* E = null;
        ushort ridley_var_10 = 0;
        ushort v2 = 0;
        E = Get_Ridley(0);
        ridley_var_10 = E->ridley_var_10;
        if (ridley_var_10 == 0)
        {
            if (*(short*)((byte*)&E->@base.enemy_ptr + 1) < 0)
                return;
            v2 = addr_kRidley_Ilist_E6F0;
            goto LABEL_7;
        }
        if (!(ridley_var_10 != 1 && *(short*)((byte*)&E->@base.enemy_ptr + 1) < 0))
            goto end_1;
        v2 = addr_kRidley_Ilist_E706;
        LABEL_7:
        E->@base.current_instruction = v2;
        E->@base.instruction_timer = 2;
        E->@base.timer = 0;
        end_1:
        ;
    }

    public static void Ridley_Func_115()  // 0xA6D97D
    {
        short v1;
        Ridley_Func_116();
        Enemy_Ridley* E = Get_Ridley(0);
        v1 = (short)(E->ridley_var_09 - E->ridley_var_08);
        E->ridley_var_09 = (ushort)v1;
        if (v1 < 0)
        {
            E->ridley_var_09 = 32;
            ushort v2 = (ushort)(E->ridley_var_07 + 1);
            if (v2 >= 0xA)
                v2 = 0;
            E->ridley_var_07 = v2;
        }
    }

    public static void Ridley_Func_116()  // 0xA6D9A8
    {
        Enemy_Ridley* E = Get_Ridley(0);
        ushort r18 = abs16(E->ridley_var_B);
        ushort v1 = (ushort)(r18 + abs16(E->ridley_var_C));
        if (v1 != 0)
        {
            ushort v2 = (ushort)(v1 - r18);
            if (Sign16(v2 - r18))
                v2 = r18;
            int v5 = (4 * v2 & 0xF00) >> 8;
            if (v5 >= 7)
                v5 = 7;
            ushort v6 = g_word_A6D9ED[v5];
            if ((E->ridley_var_C & 0x8000) == 0)
                v6 >>= 1;
            E->ridley_var_08 = v6;
        }
        else
            E->ridley_var_08 = 0;
    }

    public static void Ridley_Func_117()  // 0xA6D9FD
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_05 = addr_word_A6DA71;
        E->ridley_var_06 = 1;
    }

    public static void Ridley_Func_118()  // 0xA6DA0C
    {
        VramWriteEntry* v7;
        Enemy_Ridley* E = Get_Ridley(0);
        ushort v1 = (ushort)(E->ridley_var_06 - 1);
        E->ridley_var_06 = v1;
        if (v1 == 0)
        {
            int i;
            ushort v3;
            ushort* v4;
            for (i = E->ridley_var_05; ; E->ridley_var_05 = (ushort)i)
            {
                v3 = (ushort)i;
                v4 = (ushort*)RomPtr(0xA6, (ushort)i);
                i = *v4;
                if ((*v4 & 0x8000) == 0)
                    break;
            }
            E->ridley_var_06 = (ushort)i;
            ushort v6 = vram_write_queue_tail;
            v7 = gVramWriteEntry(vram_write_queue_tail);
            *(ushort*)((byte*)&v7->src.addr + 1) = 0xb000;
            *(ushort*)((byte*)&v7[1].src.addr + 1) = 0xb000;
            v7->src.addr = v4[1];
            v7[1].src.addr = v4[2];
            v7->vram_dst = 29216;
            v7[1].vram_dst = 29472;
            v7->size = 64;
            v7[1].size = 64;
            vram_write_queue_tail = (ushort)(v6 + 14);
            gVramWriteEntry(v6 + 14)->size = 0;
            E->ridley_var_05 = (ushort)(v3 + 6);
        }
    }

    public static void Ridley_Func_119(byte carry)  // 0xA6DA8B
    {
        VramWriteEntry* v3;
        ushort v1 = addr_off_A6DAD0;
        if (carry != 0)
            v1 = addr_off_A6DAD4;
        ushort v2 = vram_write_queue_tail;
        v3 = gVramWriteEntry(vram_write_queue_tail);
        *(ushort*)((byte*)&v3->src.addr + 1) = 0xb000;
        *(ushort*)((byte*)&v3[1].src.addr + 1) = 0xb000;
        byte* v4 = RomPtr(0xA6, v1);
        v3->src.addr = Word(v4);
        v3[1].src.addr = Word(v4 + 2);
        v3->vram_dst = 31424;
        v3[1].vram_dst = 31680;
        v3->size = 128;
        v3[1].size = 128;
        vram_write_queue_tail = (ushort)(v2 + 14);
        gVramWriteEntry(v2 + 14)->size = 0;
    }

    public static void Ridley_Func_120()  // 0xA6DAD8
    {
        short ridley_var_10;
        Enemy_Ridley* E = Get_Ridley(0);
        ridley_var_10 = (short)E->ridley_var_10;
        if (ridley_var_10 != 0)
        {
            if (ridley_var_10 == 1)
                return;
            ridley_var_10 = 10;
        }
        ushort v2 = g_off_A6DB02[E->ridley_var_07 + ridley_var_10];
        sub_A6DC13(v2, E->@base.x_pos, E->@base.y_pos, E->ridley_var_0C);
    }

    public static void sub_A6DB2A()  // 0xA6DB2A
    {
        if ((gEnemyData(0)->properties & kEnemyProps_Invisible) == 0)
        {
            sub_A6DBC2(kRidley_Ilist_DCBA[(byte)((byte)tilemap_stuff[71] + (byte)tilemap_stuff[81] + 8 & 0xF0) >> 4], tilemap_stuff[82], tilemap_stuff[83]);
            sub_A6DBC2(0xDC9E, tilemap_stuff[72], tilemap_stuff[73]);
            sub_A6DBC2(0xDC9E, tilemap_stuff[62], tilemap_stuff[63]);
            sub_A6DBC2(0xDC97, tilemap_stuff[52], tilemap_stuff[53]);
            sub_A6DBC2(0xDC97, tilemap_stuff[42], tilemap_stuff[43]);
            sub_A6DBC2(0xDC90, tilemap_stuff[32], tilemap_stuff[33]);
            sub_A6DBC2(0xDC90, tilemap_stuff[22], tilemap_stuff[23]);
        }
    }

    public static void sub_A6DBC2(ushort j, ushort x, ushort y)  // 0xA6DBC2
    {
        sub_A6DC13(j, x, y, Get_Ridley(0)->ridley_var_0C);
    }

    public static ushort CallBabyMetroidInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.BabyMetroid_Instr_2: return BabyMetroid_Instr_2(k);
            case Fn.BabyMetroid_Instr_3: return BabyMetroid_Instr_3(k);
            case Fn.BabyMetroid_Instr_1: return BabyMetroid_Instr_1(k);
            case Fn.BabyMetroid_Instr_4: return BabyMetroid_Goto(k);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static int BabyMetroid_DBCB_DoubleRetEx(ushort a)
    {
        BabyMetroidExecState* st = null;
        ushort v2 = 0;
        ushort* v3 = null;
        st = (BabyMetroidExecState*)&g_ram[a];
        if ((st->ip & 0x8000) == 0)
            return -1;
        v2 = st->ip;
        v3 = (ushort*)RomPtr(0xA6, v2);
        if (Sign16(v3[0]))
            goto LABEL_7;
        if (st->timer != v3[0])
        {
            st->timer++;
            return v3[1];
        }
        v2 += 4;
        again_1:
        ;
        v3 = (ushort*)RomPtr(0xA6, v2);
        if (!Sign16(v3[0]))
            goto end_1;
        LABEL_7:
        v2 = CallBabyMetroidInstr((uint)(v3[0] | 0xA60000), (ushort)(v2 + 2));
        ;
        goto again_1;
        end_1:
        ;
        st->timer = 1;
        st->ip = v2;
        return v3[1];
    }

    public static void sub_A6DC13(ushort j, ushort r18, ushort r20, ushort r22)  // 0xA6DC13
    {
        byte* p = RomPtr(0xA6, j);
        int n = Word(p);
        p += 2;
        int idx = oam_next_ptr;
        do
        {
            short v9 = (short)(r20 + (sbyte)p[2] - layer1_y_pos);
            if (v9 >= 0 && Sign16(v9 - 224))
            {
                ushort x = (ushort)(r18 + Word(p) - layer1_x_pos);
                OamEnt* v11 = gOamEnt(idx);
                v11->xcoord = (byte)x;
                View.Sprite(v11, x, Word(p));
                v11->ycoord = (byte)v9;
                *(ushort*)&v11->charnum = (ushort)(r22 | Word(p + 3));
                oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)p < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
                idx = idx + 4 & 0x1FF;
            }
            p += 5;
        }
        while (--n != 0);
        oam_next_ptr = (ushort)idx;
    }

    public static byte Ridley_Func_121()  // 0xA6DE7A
    {
        short y_pos;
        short v2;
        short x_pos;
        short v4;
        Enemy_Ridley* E = Get_Ridley(0);
        y_pos = (short)E->@base.y_pos;
        byte result = 1;
        if (y_pos >= 0)
        {
            v2 = (short)(y_pos + 32 - layer1_y_pos);
            if (v2 >= 0)
                if (Sign16(v2 - 288))
                {
                    x_pos = (short)E->@base.x_pos;
                    if (x_pos >= 0)
                    {
                        v4 = (short)(x_pos + 32 - layer1_x_pos);
                        if (v4 >= 0)
                            if (Sign16(v4 - 320))
                                return 0;
                    }
                }
        }
        return result;
    }

    public static ushort Ridley_Func_122(Rect16U rect)  // 0xA6DEA6
    {
        short v2;
        if (projectile_counter == 0)
            return 0xffff;
        ushort result = 0;
        while (true)
        {
            int v1 = result >> 1;
            v2 = (short)projectile_type[v1];
            if (v2 < 0)
                if (Sign16(((byte)((ushort)v2 >> 8) & 0xF) - 3))
                {
                    ushort v3 = abs16((ushort)(projectile_x_pos[v1] - rect.x));
                    bool v4 = v3 < projectile_x_radius[v1];
                    ushort v5 = (ushort)(v3 - projectile_x_radius[v1]);
                    if (v4 || v5 < rect.w)
                    {
                        ushort v6 = abs16((ushort)(projectile_y_pos[v1] - rect.y));
                        v4 = v6 < projectile_y_radius[v1];
                        ushort v7 = (ushort)(v6 - projectile_y_radius[v1]);
                        if (v4 || v7 < rect.h)
                            break;
                    }
                }
            result += 2;
            if ((short)(result - 10) >= 0)
                return 0xffff;
        }
        int v8 = result >> 1;
        projectile_x_pos[v8] = rect.x;
        projectile_y_pos[v8] = rect.y;
        projectile_dir[v8] |= 0x10;
        return result;
    }

    public static byte Ridley_Func_124(Rect16U rect)  // 0xA6DF29
    {
        ushort v0 = abs16((ushort)(samus_x_pos - rect.x));
        bool v1 = v0 < samus_x_radius;
        ushort v2 = (ushort)(v0 - samus_x_radius);
        if (v1 || v2 < rect.w)
        {
            ushort v3 = abs16((ushort)(samus_y_pos - rect.y));
            v1 = v3 < samus_y_radius;
            ushort v4 = (ushort)(v3 - samus_y_radius);
            if (v1 || v4 < rect.h)
                return 1;
        }
        return 0;
    }

    public static void sub_A6DF59()  // 0xA6DF59
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void Ridley_Shot()  // 0xA6DF8A
    {
        short v0;
        if (area_index == 2)
            NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        else
        {
            v0 = 13;
            Enemy_Ridley* E = Get_Ridley(0);
            ushort flash_timer = E->@base.flash_timer;
            if (flash_timer != 0)
                if ((flash_timer & 1) != 0)
                    v0 = 14;
            E->@base.flash_timer = (ushort)v0;
            ++E->ridley_var_0D;
        }
    }

    public static void Ridley_Powerbomb()  // 0xA6DFB2
    {
        NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
    }

    public static void Ridley_Func_126()  // 0xA6DFB7
    {
        Enemy_Ridley* E = Get_Ridley(0);
        if (E->@base.health == 0 && (E->ridley_var_01 & 0x8000) == 0)
        {
            E->ridley_var_01 = 0xffff;
            E->@base.properties |= kEnemyProps_Tangible;
            E->ridley_var_A = Low(Fn.Ridley_Func_63);
        }
    }

    public static void Ridley_Func_127()  // 0xA6DFD9
    {
        Rect16U rect = new Rect16U { x = tilemap_stuff[82], y = tilemap_stuff[83], w = 14, h = 14 };
        if (Ridley_Func_124(rect) != 0)
        {
            Enemy_Ridley* E = Get_Ridley(0);
            Samus_DealDamage(SuitDamageDivision(E->ridley_var_1C));
            samus_invincibility_timer = 96;
            samus_knockback_timer = 5;
            knockback_x_dir = (ushort)((short)(samus_x_pos - tilemap_stuff[82]) >= 0 ? 1 : 0);
        }
    }

    public static void Ridley_Func_129()  // 0xA6E088
    {
        if ((Get_Ridley(0)->@base.properties & kEnemyProps_Tangible) == 0)
        {
            ushort v0 = Ridley_Func_122(new Rect16U { x = tilemap_stuff[82], y = tilemap_stuff[83], w = 14, h = 14 });
            if (Sign16(v0))
            {
                v0 = Ridley_Func_122(new Rect16U { x = tilemap_stuff[72], y = tilemap_stuff[73], w = 10, h = 10 });
                if (Sign16(v0))
                    return;
            }
            int v1 = v0 >> 1;
            *eproj_spawn_pt = new Point16U { x = projectile_x_pos[v1], y = projectile_y_pos[v1] };
            ushort v2 = 12;
            if (((byte)(projectile_type[v1] >> 8) & 0xF) == 1)
            {
                QueueSfx1_Max6(0x3D);
                v2 = 6;
            }
            SpawnEprojWithRoomGfx(0xE509, v2);
        }
    }

    public static ushort* Ridley_Instr_5(ushort k, ushort* jp)  // 0xA6E4BE
    {
        Get_Ridley(0)->ridley_var_0F = 89;
        QueueSfx2_Max6(0x59);
        return jp;
    }

    public static ushort* Ridley_Instr_6(ushort k, ushort* jp)  // 0xA6E4CA
    {
        Get_Ridley(0)->ridley_var_0F = 0;
        return jp;
    }

    public static ushort* Ridley_Instr_10(ushort k, ushort* jp)  // 0xA6E4D2
    {
        if (area_index == 2 || !Sign16(samus_health - 30))
            return jp + 1;
        Get_Ridley(0)->ridley_var_00 = 8;
        return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Ridley_Instr_4(ushort k, ushort* jp)  // 0xA6E4EE
    {
        if (Get_Ridley(0)->ridley_var_1B != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return (ushort*)(nuint)(jp[1]);
    }

    public static ushort* Ridley_Instr_3(ushort k, ushort* jp)  // 0xA6E4F8
    {
        if (Get_Ridley(0)->ridley_var_1B != 0)
            return jp + 1;
        else
            return (ushort*)(nuint)(jp[0]);
    }

    public static ushort* Ridley_Instr_2(ushort k, ushort* jp)  // 0xA6E501
    {
        samus_prev_x_pos = samus_x_pos;
        samus_prev_y_pos = samus_y_pos;
        Get_Ridley(0)->ridley_var_1D = jp[0];
        return jp + 1;
    }

    public static ushort* Ridley_Instr_1(ushort k, ushort* jp)  // 0xA6E517
    {
        if (Get_Ridley(0)->ridley_var_10 != 0)
            return (ushort*)(nuint)(jp[0]);
        else
            return jp + 1;
    }

    public static ushort* Ridley_Instr_14(ushort k, ushort* jp)  // 0xA6E51F
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->@base.x_pos += jp[0];
        E->@base.y_pos += jp[1];
        return jp + 2;
    }

    public static ushort* Ridley_Instr_9(ushort k, ushort* jp)  // 0xA6E71C
    {
        Get_Ridley(0)->ridley_var_10 = 0;
        Ridley_Func_96();
        return jp;
    }

    public static ushort* Ridley_Instr_7(ushort k, ushort* jp)  // 0xA6E727
    {
        Get_Ridley(0)->ridley_var_10 = 1;
        return jp;
    }

    public static ushort* Ridley_Instr_8(ushort k, ushort* jp)  // 0xA6E72F
    {
        Get_Ridley(0)->ridley_var_10 = 2;
        Ridley_Func_96();
        return jp;
    }

    public static ushort* Ridley_Instr_11(ushort k, ushort* jp)  // 0xA6E84D
    {
        ushort r18 = 0;
        Enemy_Ridley* E = null;
        ushort v4 = 0;
        ushort v3 = 0;
        E = Get_Ridley(0);
        if (E->ridley_var_10 != 0)
        {
            v4 = (byte)-(CalculateAngleFromXY((ushort)(samus_x_pos - (E->@base.x_pos + 25)), (ushort)(samus_y_pos - (E->@base.y_pos - 43))) + 0x80);
            if (!(v4 < 0x50))
                goto else_2;
            if (v4 >= 0x15)
                goto LABEL_13;
            goto end_2;
        else_2:
            ;
            if (!(v4 < 0xC0))
                goto end_1;
            v4 = 80;
        LABEL_13:
            r18 = v4;
            goto LABEL_14;
        end_1:
            ;
        end_2:
            ;
            v4 = 21;
            goto LABEL_13;
        }
        v3 = (byte)-(CalculateAngleFromXY((ushort)(samus_x_pos - (E->@base.x_pos - 25)), (ushort)(samus_y_pos - (E->@base.y_pos - 43))) + 0x80);
        if (!(v3 >= 0xB0))
            goto end_3;
        if (v3 < 0xEB)
            goto LABEL_7;
        LABEL_6:
        v3 = 235;
        goto LABEL_7;
        end_3:
        ;
        if (v3 < 0x40)
            goto LABEL_6;
        v3 = 176;
        LABEL_7:
        r18 = v3;
        LABEL_14:
        E->ridley_var_19 = Math_MultBySin(0x500, r18);
        E->ridley_var_1A = Math_MultByCos(0x500, r18);
        return jp;
    }

    public static ushort* Ridley_Instr_12(ushort k, ushort* jp)  // 0xA6E904
    {
        return Ridley_E90C(k, jp, 0);
    }

    public static ushort* Ridley_Instr_13(ushort k, ushort* jp)  // 0xA6E909
    {
        return Ridley_E90C(k, jp, 0xe);
    }

    public static ushort* Ridley_E90C(ushort k, ushort* jp, ushort a)  // 0xA6E90C
    {
        eproj_unk1995 = a;
        Enemy_Ridley* E = Get_Ridley(0);
        SpawnEprojWithRoomGfx(0x9642, E->ridley_var_10);
        return jp;
    }

    public static ushort* Ridley_Instr_15(ushort k, ushort* jp)  // 0xA6E969
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = Low(Fn.CeresRidley_Func_9);
        E->ridley_var_C = 0xfea0;
        return jp;
    }

    public static ushort* Ridley_Instr_16(ushort k, ushort* jp)  // 0xA6E976
    {
        Enemy_Ridley* E = Get_Ridley(0);
        E->ridley_var_A = Low(Fn.Ridley_Func_3);
        E->ridley_var_C = 0xfea0;
        return jp;
    }

    public static void CeresSteam_Init()  // 0xA6EFB1
    {
        Enemy_CeresSteam* E = Get_CeresSteam(cur_enemy_index);
        E->@base.vram_tiles_index = 0;
        E->@base.properties |= kEnemyProps_DisableSamusColl;
        E->@base.extra_properties |= 4;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.palette_index = 2560;
        E->csm_var_D = (ushort)((NextRandom() & 0x1F) + 1);
        int v1 = E->csm_parameter_1;
        E->@base.current_instruction = g_off_A6EFF5[v1];
        E->csm_var_A = g_off_A6F001[v1];
    }

    public static void CallCeresSteamFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_350: return;
            case Fn.CeresSteam_Func_1: CeresSteam_Func_1(k); return;
            default: Unreachable(); break;
        }
    }

    public static void CeresSteam_Main()  // 0xA6F00D
    {
        Enemy_CeresSteam* E = Get_CeresSteam(cur_enemy_index);
        E->@base.health = 0x7FFF;
        CallCeresSteamFunc((uint)(E->csm_var_A | 0xA60000), cur_enemy_index);
    }

    public static void CeresSteam_Func_1(ushort k)  // 0xA6F019
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        Point16U pt = CalcCeresSteamPos_Mode7(new Point16U { x = E->@base.x_pos, y = E->@base.y_pos });
        EnemySpawnData* v3 = gEnemySpawnData(cur_enemy_index);
        v3->xpos2 = (ushort)(pt.x - E->@base.x_pos);
        v3->ypos2 = (ushort)(pt.y - E->@base.y_pos);
    }

    public static void CeresSteam_Touch()  // 0xA6F03F
    {
        Get_CeresSteam(cur_enemy_index)->@base.health = 0x7FFF;
        NormalEnemyTouchAi();
    }

    public static ushort* CeresSteam_Instr_1(ushort k, ushort* jp)  // 0xA6F11D
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Invisible;
        return jp;
    }

    public static ushort* CeresSteam_Instr_2(ushort k, ushort* jp)  // 0xA6F127
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        if (E->csm_var_D-- != 1)
            return (ushort*)(nuint)(jp[0]);
        return CeresSteam_Instr_3(k, (ushort*)RomPtr(0xA6, jp[1]));
    }

    public static ushort* CeresSteam_Instr_3(ushort k, ushort* jp)  // 0xA6F135
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        E->@base.properties &= 0xFAFF;
        return jp;
    }

    public static ushort* CeresDoor_Instr_6(ushort k, ushort* jp)  // 0xA6F63E
    {
        Enemy_CeresDoor* E = Get_CeresDoor(k);
        if (abs16((ushort)(E->@base.x_pos - samus_x_pos)) >= 0x30 || abs16((ushort)(E->@base.y_pos - samus_y_pos)) >= 0x30)
            return (ushort*)(nuint)(*jp);
        else
            return jp + 1;
    }

    public static ushort* CeresDoor_Instr_4(ushort k, ushort* jp)  // 0xA6F66A
    {
        if ((*(ushort*)&boss_bits_for_area[area_index] & 1) != 0)
            return jp + 1;
        else
            return (ushort*)(nuint)(*jp);
    }

    public static ushort* CeresDoor_Instr_8(ushort k, ushort* jp)  // 0xA6F678
    {
        if (ceres_status != 0)
            return jp + 1;
        else
            return (ushort*)(nuint)(*jp);
    }

    public static void CeresDoor_Func_6b()  // 0xA6F67F
    {
        if (ceres_status != 0)
            ceres_status = 0x8000;
    }

    public static ushort* CeresSteam_Instr_4(ushort k, ushort* jp)  // 0xA6F68B
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        E->@base.properties |= kEnemyProps_Tangible;
        return jp;
    }

    public static ushort* CeresDoor_Instr_1(ushort k, ushort* jp)  // 0xA6F695
    {
        Enemy_CeresDoor* E = Get_CeresDoor(k);
        E->@base.properties &= 0xfbff;
        return jp;
    }

    public static ushort* CeresDoor_Instr_3(ushort k, ushort* jp)  // 0xA6F69F
    {
        Get_CeresDoor(k)->cdr_var_B = 1;
        return jp;
    }

    public static ushort* CeresSteam_Instr_5(ushort k, ushort* jp)  // 0xA6F6A6
    {
        Enemy_CeresSteam* E = Get_CeresSteam(k);
        E->@base.properties |= kEnemyProps_Invisible;
        return jp;
    }

    public static ushort* CeresDoor_Instr_5(ushort k, ushort* jp)  // 0xA6F6B0
    {
        Get_CeresDoor(k)->cdr_var_B = 0;
        return CeresDoor_Instr_2(k, jp);
    }

    public static ushort* CeresDoor_Instr_2(ushort k, ushort* jp)  // 0xA6F6B3
    {
        Enemy_CeresDoor* E = Get_CeresDoor(k);
        E->@base.properties &= 0xfeff;
        return jp;
    }

    public static ushort* CeresDoor_Instr_7(ushort k, ushort* jp)  // 0xA6F6BD
    {
        QueueSfx3_Max6(0x2C);
        return jp;
    }

    public static void CeresDoor_Init()  // 0xA6F6C5
    {
        Enemy_CeresDoor* E = Get_CeresDoor(cur_enemy_index);
        E->@base.spritemap_pointer = addr_kCeresDoor_Sprmap_FAC7;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.vram_tiles_index = 0;
        E->@base.palette_index = 1024;
        int v2 = E->cdr_parameter_1;
        E->cdr_var_A = g_off_A6F72B[v2];
        E->@base.current_instruction = g_off_A6F52C[v2];
        E->cdr_var_B = 0;
        CeresDoor_Func_1(cur_enemy_index);
        ushort v3;
        if (ceres_status != 0)
            v3 = addr_word_A6F50C + 2;
        else
        {
            if (E->cdr_parameter_1 == 3)
            {
                WriteColorsToTargetPalette(0xa6, 0x142, addr_kCeresDoor_Palette + 2, 0xF);
                return;
            }
            v3 = addr_kCeresDoor_Palette + 2;
        }
        Get_CeresDoor(cur_enemy_index)->@base.palette_index = 3584;
        WriteColorsToTargetPalette(0xa6, 0x1E2, v3, 0xF);
    }

    public static void CeresDoor_Func_1(ushort k)  // 0xA6F739
    {
        VramWriteEntry* v2;
        if (Get_CeresDoor(k)->cdr_parameter_1 == 2)
        {
            ushort v1 = vram_write_queue_tail;
            v2 = gVramWriteEntry(vram_write_queue_tail);
            v2->size = 1024;
            *(ushort*)((byte*)&v2->src.addr + 1) = 0xb000;
            v2->src.addr = 0xc400;
            v2->vram_dst = 28672;
            vram_write_queue_tail = (ushort)(v1 + 7);
        }
    }

    public static void CallCeresDoor(uint ea)
    {
        ushort k = cur_enemy_index;
        switch (ea)
        {
            case Fn.CeresDoor_Func_2: CeresDoor_Func_2(); return;
            case Fn.CeresDoor_Func_3: CeresDoor_Func_3(); return;
            case Fn.CeresDoor_Func_4: CeresDoor_Func_4(); return;
            case Fn.CeresDoor_Func_5: CeresDoor_Func_5(k); return;
            case Fn.CeresDoor_Func_6: CeresDoor_Func_6(k); return;
            case Fn.CeresDoor_Func_7: CeresDoor_Func_7(); return;
            default: Unreachable(); break;
        }
    }

    public static void CeresDoor_Main()  // 0xA6F765
    {
        Enemy_CeresDoor* E = Get_CeresDoor(cur_enemy_index);
        CallCeresDoor((uint)(E->cdr_var_A | 0xA60000));
    }

    public static void CeresDoor_Func_2()  // 0xA6F76B
    {
        CeresDoor_F773(0x14);
    }

    public static void CeresDoor_Func_3()  // 0xA6F770
    {
        CeresDoor_F773(0x1D);
    }

    public static void CeresDoor_F773(ushort j)  // 0xA6F773
    {
        if (ceres_status >= 2 && earthquake_timer == 0)
            if ((random_number & 0xFFF) < 0x80)
            {
                earthquake_timer = 4;
                earthquake_type = (ushort)(j + 6);
            }
            else
            {
                earthquake_timer = 2;
                earthquake_type = j;
            }
    }

    public static void CeresDoor_Func_4()  // 0xA6F7A5
    {
        CeresSteam_Instr_5(cur_enemy_index, null);
        if ((ceres_status & 1) != 0)
        {
            Get_CeresDoor(cur_enemy_index)->@base.palette_index = 3584;
            CeresDoor_Instr_2(cur_enemy_index, null);
        }
    }

    public static void CeresDoor_Func_5(ushort k)  // 0xA6F7BD
    {
        CeresDoor_Func_7();
        if (ceres_status >= 2)
        {
            Enemy_CeresDoor* E = Get_CeresDoor(k);
            E->cdr_var_A = Low(Fn.CeresDoor_Func_6);
            E->cdr_var_D = 48;
            Enemy_CeresDoor* E0 = Get_CeresDoor(0);
            E0->cdr_var_E = 0;
            E0->cdr_var_F = 0;
        }
    }

    public static void CeresDoor_Func_6(ushort k)  // 0xA6F7DC
    {
        Enemy_CeresDoor* E = Get_CeresDoor(k);
        bool v3 = (--E->cdr_var_D & 0x8000) != 0;
        if (v3)
        {
            E->@base.properties |= kEnemyProps_Invisible;
            E->cdr_var_A = Low(Fn.CeresDoor_Func_7);
            CeresDoor_Func_6b();
        }
        else
        {
            Enemy_CeresDoor* E0 = Get_CeresDoor(0);
            v3 = (--E0->cdr_var_E & 0x8000) != 0;
            if (v3)
            {
                E0->cdr_var_E = 4;
                v3 = (--E0->cdr_var_F & 0x8000) != 0;
                if (v3)
                    E0->cdr_var_F = 3;
                int v5 = (ushort)(4 * E0->cdr_var_F) >> 1;
                *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + g_word_A6F840[v5]), y = (ushort)(E->@base.y_pos + g_word_A6F840[v5 + 1]) };
                ushort v6 = 3;
                if (NextRandom() < 0x4000)
                    v6 = 12;
                SpawnEprojWithRoomGfx(0xE509, v6);
                QueueSfx2_Max6(0x25);
            }
        }
    }

    public static void CeresDoor_Func_7()  // 0xA6F850
    {
        CeresDoor_Func_8();
        if (palette_change_num == 0)
            WriteColorsToPalette(0x52, 0xa6, (ushort)(2 * (nmi_frame_counter_word & 0x38) - 0x78F), 6);
    }

    public static void CeresDoor_Func_8()  // 0xA6F8F1
    {
        QueueMode7Transfers(0xA6, g_off_A6F900[(nmi_frame_counter_word & 2) >> 1]);
    }

    public static void Zebetites_Init()  // 0xA6FB72
    {
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        E->@base.properties |= 0xA000;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.palette_index = 1024;
        E->@base.vram_tiles_index = 128;
        E->zebet_var_C = 0;
        ushort v1 = Low(Fn.Zebetites_Func_1);
        if (E->zebet_parameter_1 != 0)
            v1 = Low(Fn.Zebetites_Func_2);
        E->zebet_var_A = v1;
        ushort r18 = 0;
        r18 = (ushort)(r18 << 1 | CheckEventHappened(5));
        r18 = (ushort)(r18 << 1 | CheckEventHappened(4));
        r18 = (ushort)(r18 << 1 | CheckEventHappened(3));
        ushort v2 = r18;
        E->zebet_var_D = r18;
        if (Sign16(v2 - 4))
        {
            int v3 = v2;
            E->zebet_var_F = g_word_A6FC03[v3];
            E->@base.y_height = g_word_A6FC0B[v3];
            E->@base.current_instruction = g_off_A6FC13[v3];
            E->@base.x_pos = g_word_A6FC1B[v3];
            ushort v4;
            if (E->zebet_parameter_1 != 0)
                v4 = g_word_A6FC2B[v3];
            else
                v4 = g_word_A6FC23[v3];
            E->@base.y_pos = v4;
        }
        else
            E->@base.properties |= kEnemyProps_Deleted;
    }

    public static void CallZebetitesFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Zebetites_Func_1: Zebetites_Func_1(k); return;
            case Fn.Zebetites_Func_2: Zebetites_Func_2(k); return;
            case Fn.Zebetites_Func_3: Zebetites_Func_3(); return;
            default: Unreachable(); break;
        }
    }

    public static void Zebetites_Main()  // 0xA6FC33
    {
        if (earthquake_timer == 0)
            Get_Zebetites(cur_enemy_index)->@base.shake_timer = 0;
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        CallZebetitesFunc((uint)(E->zebet_var_A | 0xA60000), cur_enemy_index);
    }

    public static void Zebetites_Func_1(ushort k)  // 0xA6FC41
    {
        Enemy_Zebetites* E = Get_Zebetites(k);
        if ((E->zebet_var_F & 0x8000) != 0)
        {
            ushort new_k = Zebetites_Func_9();
            Get_Zebetites(new_k)->zebet_parameter_2 = k;
            Get_Zebetites(k)->zebet_parameter_2 = new_k;
        }
        Get_Zebetites(k)->zebet_var_A = Low(Fn.Zebetites_Func_2);
        Zebetites_Func_2(k);
    }

    public static void Zebetites_Func_2(ushort k)  // 0xA6FC5B
    {
        if (door_transition_flag_elevator_zebetites == 0)
        {
            Get_Zebetites(k)->zebet_var_A = Low(Fn.Zebetites_Func_3);
            Zebetites_Func_3();
        }
    }

    public static void Zebetites_Func_3()  // 0xA6FC67
    {
        short v3;
        Zebetites_Func_4();
        Zebetites_Func_5();
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        ushort health = E->@base.health;
        if (health != 0)
        {
            v3 = (short)(health + 1);
            if (!Sign16(v3 - 1000))
                v3 = 1000;
            E->@base.health = (ushort)v3;
        }
        else if (E->zebet_parameter_1 != 0 || After(Do(&Zebetites_Func_6), !Sign16(E->zebet_var_D - 4)))
            EnemyDeathAnimation(cur_enemy_index, 0);
        else
        {
            EnemyDeathAnimation(cur_enemy_index, 0);
            Zebetites_Func_8();
        }
    }

    public static void Zebetites_Func_6()  // 0xA6FCAA
    {
        short v1;
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        v1 = (short)(E->zebet_var_D + 1);
        E->zebet_var_D = (ushort)v1;
        ushort r18 = (ushort)v1;
        Zebetites_Func_7(3, (byte)(r18 >> 0 & 1));
        Zebetites_Func_7(4, (byte)(r18 >> 1 & 1));
        Zebetites_Func_7(5, (byte)(r18 >> 2 & 1));
    }

    public static void Zebetites_Func_7(ushort j, byte a)  // 0xA6FCCB
    {
        if (a != 0)
            SetEventHappened(j);
        else
            ClearEventHappened(j);
    }

    public static void Zebetites_Func_8()  // 0xA6FCD9
    {
        SpawnEnemy(0xA6, addr_stru_A6FCE1);
    }

    public static ushort Zebetites_Func_9()  // 0xA6FCF1
    {
        return SpawnEnemy(0xA6, addr_stru_A6FCF9);
    }

    public static void Zebetites_Func_5()  // 0xA6FD09
    {
        ushort v0 = 0;
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        ushort health = E->@base.health;
        if (Sign16(health - 800))
        {
            v0 = 2;
            if (Sign16(health - 600))
            {
                v0 = 4;
                if (Sign16(health - 400))
                {
                    v0 = 6;
                    if (Sign16(health - 200))
                        v0 = 8;
                }
            }
        }
        int v3 = v0 >> 1;
        ushort v4 = g_off_A6FD4A[v3];
        if ((E->zebet_var_F & 0x8000) != 0)
            v4 = g_off_A6FD54[v3];
        E->@base.current_instruction = v4;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void Zebetites_Func_4()  // 0xA6FD5E
    {
        if (palette_change_num == 0 && Get_Zebetites(cur_enemy_index)->zebet_parameter_1 == 0)
        {
            Enemy_Zebetites* E = Get_Zebetites(0);
            ushort v1 = (ushort)(E->zebet_var_C + 1 & 7);
            E->zebet_var_C = v1;
            WriteColorsToPalette(0x158, 0xa6, (ushort)(4 * v1 - 0x279), 2);
        }
    }

    public static void Zebetites_Touch()  // 0xA6FDA7
    {
        NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
    }

    public static void Zebetites_Shot()  // 0xA6FDAC
    {
        QueueSfx3_Max6(9);
        NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        Enemy_Zebetites* E = Get_Zebetites(cur_enemy_index);
        Enemy_Zebetites* G = Get_Zebetites(E->zebet_parameter_2);
        G->@base.health = E->@base.health;
        G->@base.flash_timer = E->@base.flash_timer;
    }
}
