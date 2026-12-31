// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> kMoveUnusedSpritesMasks = Table<ushort>([
        0x5555, 0x5554, 0x5550, 0x5540, 0x5500, 0x5400, 0x5000, 0x4000,
    ], at: 0x8B8F26);
    private static readonly ConstTable<ushort> kCinematicPal1 = Table<ushort>([
        0x1000, 0x6bf5, 0x2e41, 0x2da1, 0x2d01, 0x5e5f, 0x183f, 0x1014, 0x80a, 0x404, 0x4f9f, 0x3ed8, 0x2e12, 0x6f70,
        0x7fff, 0x5ee0,
    ], at: 0x8BA2B7);
    private static readonly ConstTable<ushort> kCinematicPal2 = Table<ushort>([
        0x3800, 0x6bf5, 0x6e1, 0x641, 0x5a1, 0x5e5f, 0x183f, 0x1014, 0x80a, 0x404, 0x4f9f, 0x3ed8, 0x2e12, 0x6f70,
        0x7fff, 0x5ee0,
    ], at: 0x8BA2D7);
    private static readonly ConstTable<ushort> kCinematicPal3 = Table<ushort>([
        0x3800, 0x77f8, 0x1344, 0x12a4, 0x1204, 0x6abf, 0x249f, 0x1c77, 0x146d, 0x1067, 0x5bff, 0x4b38, 0x3a72,
        0x7bd3, 0x7fff, 0x6b43,
    ], at: 0x8BA2F7);
    private static readonly ConstTable<ushort> kCinematicPal4 = Table<ushort>([
        0x3800, 0x7ffb, 0x1fa7, 0x1f07, 0x1e67, 0x771f, 0x30ff, 0x28da, 0x20d0, 0x1cca, 0x67ff, 0x579b, 0x46d5,
        0x7bd6, 0x7fff, 0x77a6,
    ], at: 0x8BA317);
    private static readonly ConstTable<short> kSetSomeStuffForSpriteObject_6_Tab = Table<short>([
        0x5c, 0x58, 0x63, 0x58, 0x59, 0x5d, 0x60, 0x5b, 0x66, 0x5e, 0x63, 0x60,
    ], at: 0x8BA97C);
    private static readonly ConstTable<short> kSetSomeStuffForSpriteObject_7_Tab0 = Table<short>([
        -1, 0x4000, 0, 0x4000, -1, -0x8000, -1, 0x2000, 0, -0x8000, 0, 0x2000,
    ], at: 0x8BA9EA);
    private static readonly ConstTable<ushort> kSetSomeStuffForSpriteObject_7_Tab1 = Table<ushort>([
        0xfffe, 0, 0xfffe, 0xc000, 0xfffe, 0xa000, 0xfffe, 0x8000, 0xfffe, 0x6000, 0xfffe, 0x4000, 0xfffe, 0x2000,
        0xffff, 0, 0xffff, 0xc000, 0xffff, 0xa000, 0xffff, 0x8000, 0xffff, 0x6000, 0xffff, 0x4000, 0xffff, 0x2000, 0,
        0, 0, 0x2000, 0, 0x4000, 0, 0x6000, 0, 0x8000, 0, 0xa000, 0, 0xc000, 0, 0xe000, 1, 0, 1, 0x2000, 1, 0x4000, 1,
        0x6000, 1, 0x8000, 1, 0xa000, 1, 0xc000, 1, 0xe000, 2, 0, 2, 0x2000, 2, 0x4000, 2, 0x6000, 2, 0x8000, 2,
        0xa000, 2, 0xc000, 2, 0xe000, 0x9dad, 0x991b, 0x1b7d, 0x97ad, 0x991a, 0x1a7d,
    ], at: 0x8BAA02);
    private static readonly ConstTable<short> kSetSomeStuffForSpriteObject_9_Tab0 = Table<short>([
        -1, 0, -1, -0x8000, 1, 0, 0, -0x8000, -1, -0x8000,
    ], at: 0x8BAB35);
    private static readonly ConstTable<short> kSetSomeStuffForSpriteObject_9_Tab2 = Table<short>([
        -2, 0, -2, -0x4000, -2, -0x6000, -2, -0x8000, -2, 0x6000, -2, 0x4000, -2, 0x2000, -1, 0, -1, -0x4000, -1,
        -0x6000, -1, -0x8000, -1, 0x6000, -1, 0x4000, -1, 0x2000, 0, 0, 0, 0x2000, 0, 0x4000, 0, 0x6000, 0, -0x8000,
        0, -0x6000, 0, -0x4000, 0, -0x2000, 1, 0, 1, 0x2000, 1, 0x4000, 1, 0x6000, 1, -0x8000, 1, -0x6000, 1, -0x4000,
        1, -0x2000, 2, 0, 2, 0x2000, 2, 0x4000, 2, 0x6000, 2, -0x8000, 2, -0x6000, 2, -0x4000, 2, -0x2000, 3, 0, 3,
        0x2000, 3, 0x4000, 3, 0x6000, 3, -0x8000, 3, -0x6000, 3, -0x4000, 3, -0x2000, 4, 0, 4, 0x2000, 4, 0x4000, 4,
        0x6000, 4, -0x8000, 4, -0x6000, 4, -0x4000, 4, -0x2000, 5, 0, 5, 0x2000, 5, 0x4000, 5, 0x6000, 5, -0x8000, 5,
        -0x6000, 5, -0x4000, 5, -0x2000,
    ], at: 0x8BAB49);
    private static readonly ConstTable<short> kSetSomeStuffForSpriteObject_9_Tab1 = Table<short>([
        -3, 0, -3, -0x4000, -3, -0x6000, -3, -0x8000, -3, 0x6000, -3, 0x4000, -3, 0x2000, -2, 0, -2, -0x4000, -2,
        -0x6000, -2, -0x8000, -2, 0x6000, -2, 0x4000, -2, 0x2000, -1, 0, -1, -0x4000, -1, -0x6000, -1, -0x8000, -1,
        0x6000, -1, 0x4000, -1, 0x2000, 0, 0, 0, 0x2000, 0, 0x4000, 0, 0x6000, 0, -0x8000, 0, -0x6000, 0, -0x4000, 0,
        -0x2000, 1, 0, 1, 0x2000, 1, 0x4000, 1, 0x6000, 1, -0x8000, 1, -0x6000, 1, -0x4000, 1, -0x2000, 2, 0, 2,
        0x2000, 2, 0x4000, 2, 0x6000, 2, -0x8000, 2, -0x6000, 2, -0x4000, 2, -0x2000, 3, 0, 3, 0x2000, 3, 0x4000, 3,
        0x6000, 3, -0x8000, 3, -0x6000, 3, -0x4000, 3, -0x2000, 4, 0, 4, 0x2000, 4, 0x4000, 4, 0x6000, 4, -0x8000, 4,
        -0x6000, 4, -0x4000, 4, -0x2000, 5, 0, 5, 0x2000, 5, 0x4000, 5, 0x6000, 5, -0x8000, 5, -0x6000, 5, -0x4000, 5,
        -0x2000,
    ], at: 0x8BAC41);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func42_Tab0 = Table<ushort>([
        0x70, 0xc0, 0x80, 0xe8,
    ], at: 0x8BB8B5);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func42_Tab1 = Table<ushort>([
        0x50, 0x40, 0x38, 0x58,
    ], at: 0x8BB8BD);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func45_Tab0 = Table<ushort>([
        0, 0xffff, 0, 0xffff,
    ], at: 0x8BB985);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func46_Tab0 = Table<ushort>([
        0, 0x10, 0xfff0, 0xfff8, 8,
    ], at: 0x8BB9B6);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func46_Tab1 = Table<ushort>([
        0, 0xfff0, 8, 0xfff0, 8,
    ], at: 0x8BB9C0);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func46_Tab2 = Table<ushort>([
        1, 0x10, 0x20, 0x30, 0x40,
    ]);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func47_Tab0 = Table<ushort>([
        0x10, 0xfff0, 0xfff0,
    ], at: 0x8BB9FD);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func47_Tab1 = Table<ushort>([0, 4, 0xfff8], at: 0x8BBA03);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func47_Tab2 = Table<ushort>([1, 8, 0x10], at: 0x8BBA09);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func78_Tab0 = Table<ushort>([
        1, 16, 32, 48, 64,
    ]);
    private static readonly ConstTable<short> kCinematicFunction_Intro_Func78_Tab1 = Table<short>([
        16, -16, 16, -16, 0,
    ], at: 0x8BC475);
    private static readonly ConstTable<short> kCinematicFunction_Intro_Func78_Tab2 = Table<short>([
        -16, 16, 16, -16, 0,
    ], at: 0x8BC47F);
    private static readonly ConstTable<short> g_word_8BC4EB = Table<short>([
        14, -8, 8, 12, -16, 12, -8, -14, 0, 0, 16, 14, -12, 4, -8, -16,
    ], at: 0x8BC4EB);
    private static readonly ConstTable<short> kCinematicFunction_Intro_Func81_Tab0 = Table<short>([1, 4, 8, 16], at: 0x8BC56A);
    private static readonly ConstTable<short> kCinematicFunction_Intro_Func81_Tab1 = Table<short>([8, 12, -8, -12], at: 0x8BC572);
    private static readonly ConstTable<short> kCinematicFunction_Intro_Func81_Tab2 = Table<short>([-4, 8, -10, 12], at: 0x8BC57A);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func118_Tab0 = Table<ushort>([
        0, 0x800, 0x1000, 0x1800, 0x2000, 0x2800, 0x3000, 0x3800, 0x4000, 0x4800, 0x5000, 0x5800, 0x6000, 0x6800,
        0x7000, 0x7800,
    ], at: 0x8BDB5D);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func118_Tab1 = Table<ushort>([
        0, 0x800, 0x1000, 0x1800, 0x2000, 0x2800, 0x3000, 0x3800, 0, 0x800, 0x1000, 0x1800, 0x2000, 0x2800, 0x3000,
        0x3800,
    ], at: 0x8BDB7D);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func121_Tab0 = Table<ushort>([
        0, 0x8000, 0, 0x8000, 0, 0x8000, 0, 0x8000, 0xffff, 0x8000, 0xffff, 0x8000, 0, 0x8000, 0, 0x8000, 0, 0x8000,
        0, 0x8000, 0xffff, 0x8000, 0xffff, 0x8000, 0, 0x8000, 0, 0x8000, 0xffff, 0x8000, 0xffff, 0x8000,
    ], at: 0x8BDD02);
    private static readonly ConstTable<ushort> kCinematicFunction_Intro_Func123_Tab0 = Table<ushort>([
        1, 0, 1, 0, 1, 0, 0xffff, 0, 0xffff, 0, 1, 0, 1, 0, 0xffff, 0,
    ], at: 0x8BDDAD);
    private static readonly ConstTable<ushort> g_word_8BDE43 = Table<ushort>([
        0, 0x6f7b, 0x4a52, 0x1ce7, 0, 0x5ad6, 0x4a52, 0x35ad, 0x2529, 0x7fff, 0x56b5, 0x294a, 0x4210, 0x2d6b, 0x18c6,
        0x7fff,
    ], at: 0x8BDE43);
    private static ushort* g_off_8BE70D => (ushort*)RomPtr(0x8BE70D);
    private static ushort* g_off_8CBC5D => (ushort*)RomPtr(0x8CBC5D);
    private static ushort* g_word_8BA72B => (ushort*)RomPtr(0x8BA72B);
    private static ushort* g_word_8BE717 => (ushort*)RomPtr(0x8BE717);
    private static ushort* g_word_8BE721 => (ushort*)RomPtr(0x8BE721);
    private static ushort* g_word_8BE737 => (ushort*)RomPtr(0x8BE737);
    private static ushort* g_word_8BE741 => (ushort*)RomPtr(0x8BE741);
    private static ushort* g_word_8BE9A7 => (ushort*)RomPtr(0x8BE9A7);
    private static ushort* g_word_8BE9CF => (ushort*)RomPtr(0x8BE9CF);
    private static ushort* g_word_8BF6B8 => (ushort*)RomPtr(0x8BF6B8);
    private static ushort* g_word_8BF6D8 => (ushort*)RomPtr(0x8BF6D8);
    private static ushort* g_word_8CD81B => (ushort*)RomPtr(0x8CD81B);
    private static ushort* g_word_8CDC9B => (ushort*)RomPtr(0x8CDC9B);
    private static ushort* g_word_8CDEDB => (ushort*)RomPtr(0x8CDEDB);
    private static ushort* g_word_8CDF5B => (ushort*)RomPtr(0x8CDF5B);
    private static ushort* g_word_8CE1E9 => (ushort*)RomPtr(0x8CE1E9);
    private static ushort* g_word_8CEFE9 => (ushort*)RomPtr(0x8CEFE9);
    private static ushort* kCinematicFunction_Intro_Func142_Tab0 => (ushort*)RomPtr(0x8BE45A);
    private static ushort* kCinematicFunction_Intro_Func144_Tab0 => (ushort*)RomPtr(0x8BE5E7);
    private static ushort* kLevelData_MotherBrainRoomFromCutscene => (ushort*)RomPtr(0x8CBEC3);
    private static ushort* kLevelData_RoomWithBabyMetroidHatching => (ushort*)RomPtr(0x8CC083);
    private static ushort* kPalettes_Intro => (ushort*)RomPtr(0x8CE3E9);
    private static ushort* kPalettes_Intro2 => (ushort*)RomPtr(0x8CE5E9);
    private static ushort* kPalettes_Intro3 => (ushort*)RomPtr(0x8CEDE9);
    private static ushort* kPalettes_Intro4 => (ushort*)RomPtr(0x8CE7E9);
    private static ushort* kPalettes_Intro5 => (ushort*)RomPtr(0x8CE9E9);
    private static ushort* kPalettes_Intro6 => (ushort*)RomPtr(0x8CEBE9);

    public static void SetupPpuForTitleSequence()  // 0x8B8000
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(BGMODE, 7);
        reg_BGMODE = 7;
        WriteReg(M7SEL, 0x80);
        reg_M7SEL = 0x80;
        reg_BG1SC = 0;
        WriteReg(BG1SC, 0);
        reg_BG2SC = 0;
        WriteReg(BG2SC, 0);
        reg_BG3SC = 0;
        WriteReg(BG3SC, 0);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 0;
        WriteReg(BG34NBA, 0);
        WriteReg(TM, 0x10);
        reg_TM = 16;
        WriteReg(TS, 0);
        reg_TS = 0;
        WriteReg(TMW, 0);
        reg_TMW = 0;
        WriteReg(VMAIN, 0);
        WriteReg(CGWSEL, 0);
        next_gameplay_CGWSEL = 0;
        WriteReg(CGADSUB, 0);
        next_gameplay_CGADSUB = 0;
        WriteReg(COLDATA, 0xE0);
        WriteReg(SETINI, 0);
        reg_SETINI = 0;
        Fill(g_ram + 0x3000, 0, 0x7FE);
        oam_next_ptr = 0;
        menu_option_index = 0;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        pausemenu_start_lr_pressed_highlight_timer = 0;
        pausemenu_lr_animation_timer = 0;
        pausemenu_item_selector_animation_timer = 0;
        pausemenu_reserve_tank_animation_timer = 0;
        UNUSED_word_7E0731 = 0;
        UNUSED_word_7E073D = 0;
        pausemenu_lr_animation_frame = 0;
        pausemenu_item_selector_animation_frame = 0;
        pausemenu_reserve_tank_animation_frame = 0;
        UNUSED_word_7E0745 = 0;
        pausemenu_shoulder_button_highlight = 0;
        pausemenu_button_label_mode = 0;
        pausemenu_equipment_category_item = 0;
        pausemenu_reserve_tank_delay_ctr = 0;
        UNUSED_word_7E0759 = 0;
        samus_reserve_health = 0;
        samus_reserve_missiles = 0;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        g_word_7E1999 = 0;
        g_word_7E199B = 0;
        g_word_7E199D = 0;
        g_word_7E199F = 0;
    }

    public static void SetupPpu_Intro()  // 0x8B80DA
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(BGMODE, 9);
        reg_BGMODE = 9;
        WriteReg(M7SEL, 0);
        reg_M7SEL = 0;
        reg_BG1SC = 80;
        WriteReg(BG1SC, 0x50);
        reg_BG2SC = 72;
        WriteReg(BG2SC, 0x48);
        reg_BG3SC = 76;
        WriteReg(BG3SC, 0x4C);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 4;
        WriteReg(BG34NBA, 4);
        WriteReg(TM, 4);
        reg_TM = 4;
        WriteReg(TS, 0);
        reg_TS = 0;
        WriteReg(TMW, 0);
        reg_TMW = 0;
        WriteReg(VMAIN, 0);
        WriteReg(CGWSEL, 0);
        next_gameplay_CGWSEL = 0;
        WriteReg(CGADSUB, 0);
        next_gameplay_CGADSUB = 0;
        WriteReg(COLDATA, 0xE0);
        WriteReg(SETINI, 0);
        reg_SETINI = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        reg_MOSAIC = 0;
        memset7E((ushort*)(g_ram + 0x3000), 0x2F, 0x7FE);
        oam_next_ptr = 0;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        g_word_7E1999 = 0;
        g_word_7E199B = 0;
        g_word_7E199D = 0;
        g_word_7E199F = 0;
        fx_layer_blending_config_a = 0;
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
        reg_BG3HOFS = 0;
        reg_BG3VOFS = 0;
    }

    public static void SetupPpu_3_Mode7()  // 0x8B819B
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(BGMODE, 7);
        reg_BGMODE = 7;
        WriteReg(M7SEL, 0x80);
        reg_M7SEL = 0x80;
        reg_BG1SC = 0;
        WriteReg(BG1SC, 0);
        reg_BG2SC = 0;
        WriteReg(BG2SC, 0);
        reg_BG3SC = 0;
        WriteReg(BG3SC, 0);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 0;
        WriteReg(BG34NBA, 0);
        WriteReg(TM, 0x11);
        reg_TM = 17;
        WriteReg(TS, 0);
        reg_TS = 0;
        WriteReg(TMW, 0);
        reg_TMW = 0;
        WriteReg(VMAIN, 0);
        WriteReg(CGWSEL, 0);
        next_gameplay_CGWSEL = 0;
        WriteReg(CGADSUB, 0);
        next_gameplay_CGADSUB = 0;
        WriteReg(COLDATA, 0xE0);
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        reg_MOSAIC = 0;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        g_word_7E1999 = 0;
        g_word_7E199B = 0;
        g_word_7E199D = 0;
        g_word_7E199F = 0;
        fx_layer_blending_config_a = 0;
    }

    public static void SetupPpu_4_Mode1()  // 0x8B8230
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 3);
        reg_OBSEL = 3;
        WriteReg(BGMODE, 1);
        reg_BGMODE = 1;
        WriteReg(M7SEL, 0);
        reg_M7SEL = 0;
        reg_BG1SC = 92;
        WriteReg(BG1SC, 0x5C);
        reg_BG2SC = 0;
        WriteReg(BG2SC, 0);
        reg_BG3SC = 0;
        WriteReg(BG3SC, 0);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 6;
        WriteReg(BG12NBA, 6);
        reg_BG34NBA = 0;
        WriteReg(BG34NBA, 0);
        WriteReg(TM, 0x11);
        reg_TM = 17;
        WriteReg(TS, 0);
        reg_TS = 0;
        reg_W12SEL = 0;
        reg_W34SEL = 0;
        reg_WOBJSEL = 0;
        reg_TMW = 0;
        reg_TSW = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
    }

    public static void SetupPpu_5_Mode7()  // 0x8B8293
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 0xA3);
        reg_OBSEL = 163;
        WriteReg(BGMODE, 7);
        reg_BGMODE = 7;
        WriteReg(M7SEL, 0);
        reg_M7SEL = 0;
        reg_BG1SC = 0;
        WriteReg(BG1SC, 0);
        reg_BG2SC = 0;
        WriteReg(BG2SC, 0);
        reg_BG3SC = 0;
        WriteReg(BG3SC, 0);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 0;
        WriteReg(BG12NBA, 0);
        reg_BG34NBA = 0;
        WriteReg(BG34NBA, 0);
        WriteReg(TM, 0x11);
        reg_TM = 17;
        WriteReg(TS, 0);
        reg_TS = 0;
        WriteReg(TMW, 0);
        reg_TMW = 0;
        WriteReg(VMAIN, 0);
        WriteReg(CGWSEL, 0);
        next_gameplay_CGWSEL = 0;
        WriteReg(CGADSUB, 0);
        next_gameplay_CGADSUB = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        WriteReg(COLDATA, 0xE0);
        WriteReg(SETINI, 0);
        reg_SETINI = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        oam_next_ptr = 0;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        g_word_7E1999 = 0;
        g_word_7E199B = 0;
        g_word_7E199D = 0;
        g_word_7E199F = 0;
    }

    public static void SetupPpu_7_Mode1()  // 0x8B83D3
    {
        WriteReg(INIDISP, 0x80);
        reg_INIDISP = 0x80;
        WriteReg(OBSEL, 0);
        reg_OBSEL = 0;
        WriteReg(BGMODE, 1);
        reg_BGMODE = 1;
        WriteReg(M7SEL, 0);
        reg_M7SEL = 0;
        reg_BG1SC = 72;
        WriteReg(BG1SC, 0x48);
        reg_BG2SC = 76;
        WriteReg(BG2SC, 0x4C);
        reg_BG3SC = 36;
        WriteReg(BG3SC, 0x24);
        reg_BG4SC = 0;
        WriteReg(BG4SC, 0);
        reg_BG12NBA = 84;
        WriteReg(BG12NBA, 0x54);
        reg_BG34NBA = 2;
        WriteReg(BG34NBA, 2);
        WriteReg(TM, 1);
        reg_TM = 1;
        WriteReg(TS, 0);
        reg_TS = 0;
        reg_W12SEL = 0;
        reg_W34SEL = 0;
        reg_WOBJSEL = 0;
        reg_TMW = 0;
        reg_TSW = 0;
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
        oam_next_ptr = 0;
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x80);
        reg_M7X = 128;
        WriteRegWord(M7Y, 0x80);
        reg_M7Y = 128;
        cinematic_var5 = 0;
        cinematic_var6 = 1;
        reg_BG1HOFS = 0;
        reg_BG1VOFS = 0;
        reg_BG2HOFS = 0;
        reg_BG2VOFS = 0;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
    }

    public static uint Smult16x16(ushort r38, ushort r40)  // 0x8B858F
    {
        uint t = (uint)((short)r38 * (short)r40);
        return t;
    }

    public static void HandleMode7TransformationMatrix()  // 0x8B8532
    {
        reg_M7D = reg_M7A = (ushort)(Smult16x16((ushort)kSinCosTable8bit_Sext[(byte)(cinematic_var5 + 64) + 64], cinematic_var6) >> 8);
        ushort v1 = (ushort)(Smult16x16((ushort)kSinCosTable8bit_Sext[(byte)cinematic_var5 + 64], cinematic_var6) >> 8);
        reg_M7B = v1;
        reg_M7C = (ushort)-v1;
        reg_BG1HOFS = cinematic_var8;
        reg_BG1VOFS = cinematic_var10;
    }

    public static void SetPpuBackdropSomeColor()  // 0x8B866B
    {
        reg_CGWSEL = 0;
        reg_CGADSUB = 129;
        reg_COLDATA[0] = Code8(0x8B8674, 56);
        reg_COLDATA[1] = Code8(0x8B8678, 88);
        reg_COLDATA[2] = 0x80;
    }

    public static void SetPpuBackdropBlack()  // 0x8B8682
    {
        reg_CGWSEL = 0;
        reg_CGADSUB = 0;
        reg_COLDATA[0] = 32;
        reg_COLDATA[1] = 64;
        reg_COLDATA[2] = 0x80;
    }

    public static void UpdateCinematicBgTilemap()  // 0x8B87A0
    {
        if (reg_BGMODE != 7)
        {
            ushort v0 = vram_write_queue_tail;
            gVramWriteEntry(vram_write_queue_tail)->size = 1920;
            v0 += 2;
            gVramWriteEntry(v0)->size = 12288;
            v0 += 2;
            Lo(ref gVramWriteEntry(v0++)->size) = 126;
            gVramWriteEntry(v0)->size = cinematicbg_var3;
            vram_write_queue_tail = (ushort)(v0 + 2);
        }
    }

    public static void UpdateSamusEyesTilemap()  // 0x8B87D3
    {
        if (reg_BGMODE != 7)
        {
            ushort v0 = vram_write_queue_tail;
            gVramWriteEntry(vram_write_queue_tail)->size = 128;
            v0 += 2;
            gVramWriteEntry(v0)->size = (ushort)(Addr16(Ptr(ref ram3800)) + 832);
            v0 += 2;
            Lo(ref gVramWriteEntry(v0++)->size) = 126;
            gVramWriteEntry(v0)->size = 18848;
            vram_write_queue_tail = (ushort)(v0 + 2);
        }
    }

    public static void CinematicUpdateSomeBg()  // 0x8B8806
    {
        if (reg_BGMODE != 7)
        {
            ushort v0 = vram_write_queue_tail;
            gVramWriteEntry(vram_write_queue_tail)->size = 2048;
            v0 += 2;
            gVramWriteEntry(v0)->size = Addr16(Ptr(ref ram3000));
            v0 += 2;
            Lo(ref gVramWriteEntry(v0++)->size) = 126;
            gVramWriteEntry(v0)->size = cinematicbg_var3;
            vram_write_queue_tail = (ushort)(v0 + 2);
        }
    }

    public static void CallProcessCinematicBgObject(uint ea, ushort k, ushort j, ushort r18)
    {
        switch (ea)
        {
            case Fn.ProcessCinematicBgObject_Nothing: ProcessCinematicBgObject_Nothing(k, j, r18); return;
            case Fn.ProcessCinematicBgObject_DrawChar: ProcessCinematicBgObject_DrawChar(k, j, r18); return;
            case Fn.ProcessCinematicBgObject_DrawToTextTilemap: ProcessCinematicBgObject_DrawToTextTilemap(k, j, r18); return;
            case Fn.ProcessCinematicBgObject_DrawToBgTilemap: ProcessCinematicBgObject_DrawToBgTilemap(k, j, r18); return;
            case Fn.ProcessCinematicBgObject_Unk1: ProcessCinematicBgObject_Unk1(k, j, r18); return;
            case Fn.ProcessCinematicBgObject_Unk2: ProcessCinematicBgObject_Unk2(k, j, r18); return;
            default: Unreachable(); break;
        }
    }

    public static void ProcessCinematicBgObject(ushort v0, ushort r18)  // 0x8B8839
    {
        ushort j = cinematicbg_arr1[v0 >> 1];
        CallProcessCinematicBgObject((uint)(*(ushort*)RomPtr(0x8C, j) | 0x8B0000), v0, j, r18);
    }

    public static void ProcessCinematicBgObject_DrawChar(ushort k, ushort j, ushort r18)  // 0x8B884D
    {
        short v3;
        cinematicbg_var1 = (ushort)(cinematicbg_var1 == 0 ? 1 : 0);
        SpawnTextGlowObject(j, r18);
        byte* v2 = RomPtr(0x8C, cinematicbg_instr_ptr[k >> 1]);
        if (*((short*)v2 + 3) < 0)
        {
            cinematicbg_arr7[15] = 8;
            v3 = (short)(8 * (v2[3] + 2));
        }
        else
        {
            cinematicbg_arr7[15] = (ushort)(8 * v2[8]);
            v3 = (short)(8 * v2[9]);
        }
        cinematicbg_arr8[15] = (ushort)(v3 - 8);
        if (Word(v2 + 4) != 0xD67D && cinematicbg_var1 != 0)
            QueueSfx3_Max6(0xD);
        ProcessCinematicBgObject_DrawToTextTilemap(0x1E, j, r18);
    }

    public static void ProcessCinematicBgObject_DrawToTextTilemap(ushort k, ushort j, ushort r18)  // 0x8B88B7
    {
        ushort jorg = j;
        ushort offs = CinematicGetTilemapOffsetForTile(r18);
        ushort r22 = offs;
        byte* v3 = RomPtr(0x8C, j);
        ushort m = v3[2];
        ushort morg = m;
        ushort n = v3[3];
        while (true)
        {
            do
            {
                *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + offs) = *((ushort*)RomPtr(0x8C, j) + 2);
                j += 2;
                offs += 2;
                --m;
            }
            while (m != 0);
            m = morg;
            if (--n == 0)
                break;
            r22 += 64;
            offs = r22;
        }
    }

    public static void ProcessCinematicBgObject_Nothing(ushort k, ushort j, ushort r18)  // 0x8B8849
    {
    }

    public static void ProcessCinematicBgObject_DrawToBgTilemap(ushort k, ushort j, ushort r18)  // 0x8B88FD
    {
        ushort jorg = j;
        ushort offs = CinematicGetTilemapOffsetForTile(r18);
        ushort r22 = offs;
        byte* v3 = RomPtr(0x8C, j);
        ushort m = v3[2];
        ushort morg = m;
        int n = v3[3];
        while (true)
        {
            do
            {
                *(ushort*)((byte*)ram3800.cinematic_bg_tilemap + offs) = *((ushort*)RomPtr(0x8C, j) + 2);
                j += 2;
                offs += 2;
                --m;
            }
            while (m != 0);
            m = morg;
            if (--n == 0)
                break;
            r22 += 64;
            offs = r22;
        }
    }

    public static ushort CinematicGetTilemapOffsetForTile(ushort r18)  // 0x8B8943
    {
        return (ushort)(2 * (byte)r18 + (byte)(r18 >> 8) * 0x40);
    }

    public static void ProcessCinematicBgObject_Unk1(ushort k, ushort j, ushort r18)  // 0x8B896B
    {
        ushort r22 = Mult0x80Add(r18);
        byte* v2 = RomPtr(0x8C, j);
        ushort r18x = v2[2];
        ushort n = v2[3];
        ushort v3 = (ushort)(j + 4);
        ushort v4 = mode7_vram_write_queue_tail;
        do
        {
            *(ushort*)(&mode7_write_queue[0].field_0 + v4) = 128;
            *(ushort*)((byte*)&mode7_write_queue[0].field_1 + v4) = v3;
            *(ushort*)&mode7_write_queue[0].gap3[v4] = 139;
            *(ushort*)&mode7_write_queue[0].gap3[v4 + 1] = r18x;
            *(ushort*)&mode7_write_queue[0].gap3[v4 + 3] = r22;
            *(ushort*)((byte*)&mode7_write_queue[1].field_1 + v4) = 0;
            v4 += 9;
            v3 += r18x;
            r22 += 128;
        }
        while (--n != 0);
        mode7_vram_write_queue_tail = v4;
    }

    public static void ProcessCinematicBgObject_Unk2(ushort k, ushort j, ushort r18)  // 0x8B89CF
    {
        ushort r22 = Mult0x80Add(r18);
        byte* v2 = RomPtr(0x8C, j);
        int n = v2[2];
        ushort r20 = v2[3];
        ushort v3 = (ushort)(j + 4);
        ushort v4 = mode7_vram_write_queue_tail;
        do
        {
            *(ushort*)(&mode7_write_queue[0].field_0 + v4) = 128;
            *(ushort*)((byte*)&mode7_write_queue[0].field_1 + v4) = v3;
            *(ushort*)&mode7_write_queue[0].gap3[v4] = 139;
            *(ushort*)&mode7_write_queue[0].gap3[v4 + 1] = r20;
            *(ushort*)&mode7_write_queue[0].gap3[v4 + 3] = r22;
            *(ushort*)((byte*)&mode7_write_queue[1].field_1 + v4) = 2;
            v4 += 9;
            v3 += r20;
            ++r22;
        }
        while (--n != 0);
        mode7_vram_write_queue_tail = v4;
    }

    public static ushort Mult0x80Add(ushort r18)  // 0x8B8A2C
    {
        return (ushort)((byte)r18 + 0x80 * (byte)(r18 >> 8));
    }

    public static void Samus_CalcPos_Mode7()  // 0x8B8A52
    {
        ushort r34 = (ushort)(samus_x_pos - reg_M7X);
        ushort r36 = (ushort)(reg_M7Y - samus_y_pos);
        ushort r26 = (ushort)(Smult16x16((ushort)(samus_x_pos - reg_M7X), reg_M7A) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7B, r36) >> 8);
        samus_x_pos = (ushort)(r26 + reg_M7X);
        r26 = (ushort)(Smult16x16(reg_M7C, r34) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7A, r36) >> 8);
        samus_y_pos = (ushort)(reg_M7Y - r26);
    }

    public static Point16U CalcExplosion_Mode7(ushort k)  // 0x8B8AD9
    {
        int v1 = k >> 1;
        ushort r34 = (ushort)(projectile_x_pos[v1] - reg_M7X);
        ushort r36 = (ushort)(reg_M7Y - projectile_y_pos[v1]);
        ushort r26 = (ushort)(Smult16x16(r34, reg_M7A) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7B, r36) >> 8);
        ushort r20 = (ushort)(r26 + reg_M7X - layer1_x_pos);
        r26 = (ushort)(Smult16x16(reg_M7C, r34) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7A, r36) >> 8);
        ushort r18 = (ushort)(reg_M7Y - r26 - layer1_y_pos);
        return new Point16U { x = r20, y = r18 };
    }

    public static Point16U CalcCeresSteamPos_Mode7(Point16U pt)  // 0x8B8B66
    {
        ushort r34 = (ushort)(pt.x - reg_M7X);
        ushort r36 = (ushort)(reg_M7Y - pt.y);
        ushort r26 = (ushort)(Smult16x16((ushort)(pt.x - reg_M7X), reg_M7A) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7B, r36) >> 8);
        pt.x = (ushort)(r26 + reg_M7X);
        r26 = (ushort)(Smult16x16(reg_M7C, r34) >> 8);
        r26 += (ushort)(Smult16x16(reg_M7A, r36) >> 8);
        pt.y = (ushort)(reg_M7Y - r26);
        return pt;
    }

    public static void CopyPalettesToFadingPalettes()  // 0x8B8BE9
    {
        int v0 = 256;
        ushort v1 = 0;
        do
        {
            tilemap_stuff[(v1 >> 1) + 256] = palette_buffer[v1 >> 1];
            v1 += 2;
            --v0;
        }
        while (v0 != 0);
    }

    public static void DecomposePaletteDataForFading()  // 0x8B8C09
    {
        ushort v0 = 0;
        int v1 = 256;
        do
        {
            int v2 = v0 >> 1;
            ushort r18 = tilemap_stuff[v2 + 256];
            int v3 = r18 & 0x1F;
            tilemap_stuff[v2 + 512] = (ushort)(v3 << 8);
            tilemap_stuff[v2 + 1280] = (ushort)(v3 << 3);
            int v4 = (r18 & 0x3E0) >> 5;
            tilemap_stuff[v2 + 768] = (ushort)(v4 << 8);
            tilemap_stuff[v2 + 1536] = (ushort)(v4 << 3);
            int v6 = (r18 & 0x7C00) >> 10;
            tilemap_stuff[v2 + 1024] = (ushort)(v6 << 8);
            tilemap_stuff[v2 + 1792] = (ushort)(v6 << 3);
            v0 += 2;
        }
        while (--v1 != 0);
    }

    public static void ClearYColorsFromIndexX(ushort k, ushort j)  // 0x8B8C5E
    {
        do
        {
            int v2 = k >> 1;
            tilemap_stuff[v2 + 256] = 0;
            tilemap_stuff[v2 + 512] = 0;
            tilemap_stuff[v2 + 768] = 0;
            tilemap_stuff[v2 + 1024] = 0;
            k += 2;
        }
        while (--j != 0);
    }

    public static void FadeOutYColorsFromIndexX(ushort k, ushort j)  // 0x8B8C83
    {
        do
        {
            int v2 = k >> 1;
            tilemap_stuff[v2 + 512] -= tilemap_stuff[v2 + 1280];
            tilemap_stuff[v2 + 768] -= tilemap_stuff[v2 + 1536];
            tilemap_stuff[v2 + 1024] -= tilemap_stuff[v2 + 1792];
            k += 2;
        }
        while (--j != 0);
    }

    public static void FadeInYColorsFromIndexX(ushort k, ushort j)  // 0x8B8CB2
    {
        do
        {
            int v2 = k >> 1;
            tilemap_stuff[v2 + 512] = (ushort)(tilemap_stuff[v2 + 1280] + tilemap_stuff[v2 + 512] & 0x1FFF);
            tilemap_stuff[v2 + 768] = (ushort)(tilemap_stuff[v2 + 1536] + tilemap_stuff[v2 + 768] & 0x1FFF);
            tilemap_stuff[v2 + 1024] = (ushort)(tilemap_stuff[v2 + 1792] + tilemap_stuff[v2 + 1024] & 0x1FFF);
            k += 2;
        }
        while (--j != 0);
    }

    public static void ComposeFadingPalettes()  // 0x8B8CEA
    {
        ushort v0 = 0;
        int v1 = 256;
        do
        {
            int v2 = v0 >> 1;
            int r18 = (byte)(tilemap_stuff[v2 + 512] >> 8) & 0x1F;
            r18 |= tilemap_stuff[v2 + 768] >> 3 & 0x3E0;
            ushort v3 = (ushort)(r18 | tilemap_stuff[v2 + 1024] << 2 & 0x7C00);
            tilemap_stuff[v2] = v3;
            palette_buffer[v2] = v3;
            v0 += 2;
        }
        while (--v1 != 0);
    }

    public static void CinematicFunction_Intro_Func20(ushort j)  // 0x8B8D23
    {
        ushort* tt = (ushort*)RomPtr(0x8B, j);
        ushort v2 = tt[0];
        int r18 = tt[1];
        ushort* dst = ram4000.intro_japanese_text_tiles;
        do
        {
            Copy(dst + (v2 >> 1), (ushort*)&g_ram[tt[2] + 0x1a000], 16);
            Copy(dst + (v2 + 768 >> 1), (ushort*)&g_ram[tt[3] + 0x1a000], 16);
            v2 += 16;
            tt += 2;
        }
        while (--r18 != 0);
    }

    public static void TransferJapaneseTextTilesToVram()  // 0x8B8DE6
    {
        ushort v0 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 1536;
        v0 += 2;
        gVramWriteEntry(v0)->size = 0x4000;
        v0 += 2;
        Lo(ref gVramWriteEntry(v0++)->size) = 126;
        gVramWriteEntry(v0)->size = 16768;
        vram_write_queue_tail = (ushort)(v0 + 2);
    }

    public static void HandleSamusDuringIntro()  // 0x8B8E0D
    {
        if (cinematic_var15 != 0)
        {
            HandleControllerInputForGamePhysics();
            HandleSamusMovementAndPause();
            if (samus_invincibility_timer != 0)
                --samus_invincibility_timer;
            if (samus_knockback_timer != 0)
                --samus_knockback_timer;
        }
    }

    public static void DrawIntroSprites()  // 0x8B8E2D
    {
        if (cinematic_var15 != 0)
        {
            if ((cinematic_var15 & 0x8000) != 0)
            {
                DrawSamusAndProjectiles();
                DrawPlayerExplosions2();
                DrawCinematicSpriteObjects_Intro();
            }
            else
            {
                DrawCinematicSpriteObjects_Intro();
                DrawSamusAndProjectiles();
                DrawPlayerExplosions2();
            }
        }
        else
            DrawCinematicSpriteObjects_Intro();
    }

    public static void MoveUnusedSpritesOffScreen()
    {
        if (oam_next_ptr >= 0x200)
            return;
        int j = oam_next_ptr >> 2;
        int i = oam_next_ptr >> 5;
        oam_ext[i++] |= kMoveUnusedSpritesMasks[j & 7];
        for (; i < 16; i++)
            oam_ext[i] = 0x5555;
        for (int i_2 = oam_next_ptr >> 2; i_2 < 0x80; i_2++)
            *(ushort*)&oam_ent[i_2].xcoord = 0x80;
    }

    public static byte AdvanceFastScreenFadeOut()  // 0x8B90B8
    {
        if ((reg_INIDISP & 0xF) != 0)
        {
            if ((sbyte)((reg_INIDISP & 0xF) - screen_fade_counter) > 0)
            {
                reg_INIDISP = (byte)((reg_INIDISP & 0xF) - screen_fade_counter);
                return 0;
            }
            reg_INIDISP = 0x80;
        }
        return 1;
    }

    public static byte AdvanceSlowScreenFadeOut()  // 0x8B90D5
    {
        bool v0 = (sbyte)(screen_fade_delay - 1) < 0;
        Lo(ref screen_fade_delay) = (byte)(screen_fade_delay - 1);
        if ((byte)screen_fade_delay != 0 && !v0)
            return 0;
        if ((reg_INIDISP & 0xF) != 0)
        {
            if ((reg_INIDISP & 0xF) != 1)
            {
                reg_INIDISP = (byte)((reg_INIDISP & 0xF) - 1);
                Lo(ref screen_fade_delay) = (byte)screen_fade_counter;
                return 0;
            }
            reg_INIDISP = 0x80;
            Lo(ref screen_fade_delay) = 0;
            Lo(ref screen_fade_counter) = 0;
        }
        return 1;
    }

    public static byte AdvanceFastScreenFadeIn()  // 0x8B9100
    {
        if (Sign8((screen_fade_counter + reg_INIDISP & 0x1F) - 15))
        {
            reg_INIDISP = (byte)(screen_fade_counter + reg_INIDISP & 0x1F);
            return 0;
        }
        else
        {
            reg_INIDISP = 15;
            return 1;
        }
    }

    public static byte AdvanceSlowScreenFadeIn()  // 0x8B911B
    {
        bool v0 = (sbyte)(screen_fade_delay - 1) < 0;
        Lo(ref screen_fade_delay) = (byte)(screen_fade_delay - 1);
        if ((byte)screen_fade_delay != 0 && !v0)
            return 0;
        if (Sign8((reg_INIDISP + 1 & 0x1F) - 15))
        {
            reg_INIDISP = (byte)(reg_INIDISP + 1 & 0x1F);
            Lo(ref screen_fade_delay) = (byte)screen_fade_counter;
            return 0;
        }
        reg_INIDISP = 15;
        Lo(ref screen_fade_delay) = 0;
        Lo(ref screen_fade_counter) = 0;
        return 1;
    }

    public static byte SpawnCinematicSpriteObject(ushort j, ushort a)  // 0x8B938A
    {
        cinematic_spawn_param = a;
        for (int i = 30; i >= 0; i -= 2)
            if (cinematicspr_instr_ptr[i >> 1] == 0)
                return SpawnCimenaticSpriteObjectInner(j, (ushort)i);
        return 1;
    }

    public static byte SpawnCinematicSpriteObjectToR18(ushort j, ushort r18)  // 0x8B93A2
    {
        cinematic_spawn_param = 0;
        return SpawnCimenaticSpriteObjectInner(j, r18);
    }

    public static byte SpawnCimenaticSpriteObjectInner(ushort k, ushort j)  // 0x8B93AC
    {
        byte* v2 = RomPtr(0x8B, k);
        int v3 = j >> 1;
        cinematicspr_preinstr_func[v3] = Word(v2 + 2);
        cinematicspr_instr_ptr[v3] = Word(v2 + 4);
        cinematicspr_instr_timer[v3] = 1;
        cinematicspr_whattodraw[v3] = 0;
        cinematicspr_goto_timer[v3] = 0;
        cinematicspr_arr6[v3] = 0;
        cinematicspr_arr7[v3] = 0;
        CallCinematicSpriteObjectSetup((uint)(Word(v2) | 0x8B0000), j);
        return 0;
    }

    public static void ClearCinematicSprites()  // 0x8B93DA
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            cinematicspr_instr_ptr[v1] = 0;
            cinematicspr_whattodraw[v1] = 0;
        }
    }

    public static void HandleCinematicSprites()  // 0x8B93EF
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            cinematic_obj_index = (ushort)i;
            if (cinematicspr_instr_ptr[i >> 1] != 0)
            {
                ProcessCinematicSpriteInstructionList((ushort)i);
                i = cinematic_obj_index;
            }
        }
    }

    public static void ProcessCinematicSpriteInstructionList(ushort k)  // 0x8B9409
    {
        CallCinematicSprPreInstr((uint)(cinematicspr_preinstr_func[k >> 1] | 0x8B0000), k);
        ushort v1 = cinematic_obj_index;
        int v2 = cinematic_obj_index >> 1;
        if (cinematicspr_instr_timer[v2]-- == 1)
        {
            ushort v4 = cinematicspr_instr_ptr[v2];
            ushort v6;
            while (true)
            {
                ushort* v5 = (ushort*)RomPtr(0x8B, v4);
                v6 = *v5;
                if ((*v5 & 0x8000) == 0)
                    break;
                v4 = CallCinematicSprInstr((uint)(v6 | 0x8B0000), v1, (ushort)(v4 + 2));
                if (v4 == 0)
                    return;
            }
            int v7 = v1 >> 1;
            cinematicspr_instr_timer[v7] = v6;
            cinematicspr_whattodraw[v7] = *((ushort*)RomPtr(0x8B, v4) + 1);
            cinematicspr_instr_ptr[v7] = (ushort)(v4 + 4);
        }
    }

    public static ushort CinematicSprInstr_Delete(ushort k, ushort j)  // 0x8B9438
    {
        int v2 = k >> 1;
        cinematicspr_whattodraw[v2] = 0;
        cinematicspr_instr_ptr[v2] = 0;
        return 0;
    }

    public static ushort CinematicSprInstr_Sleep(ushort k, ushort j)  // 0x8B9442
    {
        cinematicspr_instr_ptr[k >> 1] = (ushort)(j - 2);
        return 0;
    }

    public static ushort CinematicSprInstr_SetPreInstr(ushort k, ushort j)  // 0x8B944C
    {
        cinematicspr_preinstr_func[k >> 1] = *(ushort*)RomPtr(0x8B, j);
        return (ushort)(j + 2);
    }

    public static ushort CinematicSprInstr_ClearPreInstr(ushort k, ushort j)  // 0x8B9457
    {
        cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_nullsub_298);
        return j;
    }

    public static ushort CinematicSprInstr_GotoRel(ushort k, ushort j)  // 0x8B94A2
    {
        return (ushort)(j + (sbyte)*RomPtr(0x8B, j));
    }

    public static ushort CinematicSprInstr_Goto(ushort k, ushort j)  // 0x8B94BC
    {
        return *(ushort*)RomPtr(0x8B, j);
    }

    public static ushort CinematicSprInstr_DecTimerGoto(ushort k, ushort j)  // 0x8B94C3
    {
        int v2 = k >> 1;
        if (cinematicspr_goto_timer[v2]-- == 1)
            return (ushort)(j + 2);
        else
            return CinematicSprInstr_Goto(k, j);
    }

    public static ushort CinematicSprInstr_DecTimerGotoRel(ushort k, ushort j)  // 0x8B94CD
    {
        int v2 = k >> 1;
        if (cinematicspr_goto_timer[v2]-- == 1)
            return (ushort)(j + 1);
        else
            return CinematicSprInstr_GotoRel(k, j);
    }

    public static ushort CinematicSprInstr_SetTimer(ushort k, ushort j)  // 0x8B94D6
    {
        cinematicspr_goto_timer[k >> 1] = *(ushort*)RomPtr(0x8B, j);
        return (ushort)(j + 2);
    }

    public static byte SpawnMode7Object(ushort j, ushort a)  // 0x8B94E4
    {
        Mode7ObjectDef* Mode7ObjectDef;
        mode7_spawn_param = a;
        ushort v3 = 2;
        while (mode7_obj_instr_ptr[v3 >> 1] != 0)
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                return 1;
        }
        Mode7ObjectDef = get_Mode7ObjectDef(j);
        int v6 = v3 >> 1;
        mode7_obj_preinstr_func[v6] = Mode7ObjectDef->field_2;
        mode7_obj_instr_ptr[v6] = Mode7ObjectDef->field_4;
        mode7_obj_instr_timer[v6] = 1;
        mode7_obj_goto_timer[v6] = 0;
        CallCinematicSpriteInit((uint)(Mode7ObjectDef->field_0 | 0x8B0000), (ushort)v6);
        return 0;
    }

    public static void HandleMode7Objects()  // 0x8B951D
    {
        for (int i = 2; i >= 0; i -= 2)
        {
            mode7_cur_index = (ushort)i;
            if (mode7_obj_instr_ptr[i >> 1] != 0)
            {
                ProcessMode7ObjectInstructions((ushort)i);
                i = mode7_cur_index;
            }
        }
    }

    public static void ProcessMode7ObjectInstructions(ushort k)  // 0x8B9537
    {
        CallMode7PreInstr((uint)(mode7_obj_preinstr_func[k >> 1] | 0x8B0000), k);
        ushort v1 = mode7_cur_index;
        int v2 = mode7_cur_index >> 1;
        if (mode7_obj_instr_timer[v2]-- == 1)
        {
            ushort v4 = mode7_obj_instr_ptr[v2];
            ushort v6;
            while (true)
            {
                ushort* v5 = (ushort*)RomPtr(0x8B, v4);
                v6 = *v5;
                if ((*v5 & 0x8000) == 0)
                    break;
                v4 = CallMode7Instr((uint)(v6 | 0x8B0000), v1, (ushort)(v4 + 2));
                if (v4 == 0)
                    return;
            }
            mode7_obj_instr_timer[v1 >> 1] = v6;
            byte* v7 = RomPtr(0x8B, v4);
            QueueMode7Transfers(0x8b, Word(v7 + 2));
            mode7_obj_instr_ptr[v1 >> 1] = (ushort)(v4 + 4);
        }
    }

    public static ushort Mode7Instr_Delete(ushort k, ushort j)  // 0x8B956B
    {
        mode7_obj_instr_ptr[k >> 1] = 0;
        return 0;
    }

    public static ushort Mode7Instr_SetPreInstr(ushort k, ushort j)  // 0x8B9572
    {
        mode7_obj_preinstr_func[k >> 1] = *(ushort*)RomPtr(0x8B, j);
        return (ushort)(j + 2);
    }

    public static ushort Mode7Instr_ClearPreInstr(ushort k, ushort j)  // 0x8B957D
    {
        mode7_obj_preinstr_func[k >> 1] = Low(Fn.locret_8B9585);
        return j;
    }

    public static ushort Mode7Instr_Goto(ushort k, ushort j)  // 0x8B9586
    {
        return *(ushort*)RomPtr(0x8B, j);
    }

    public static ushort Mode7Instr_DecTimerAndGoto(ushort k, ushort j)  // 0x8B958D
    {
        int v2 = k >> 1;
        if (mode7_obj_goto_timer[v2]-- == 1)
            return (ushort)(j + 2);
        else
            return Mode7Instr_Goto(k, j);
    }

    public static ushort Mode7Instr_SetTimer(ushort k, ushort j)  // 0x8B9597
    {
        mode7_obj_goto_timer[k >> 1] = *(ushort*)RomPtr(0x8B, j);
        return (ushort)(j + 2);
    }

    public static void EnableCinematicBgObjects()  // 0x8B95A2
    {
        cinematic_enable_objs |= 0x8000;
    }

    public static void EnableCinematicBgTilemapUpdates()  // 0x8B95B8
    {
        cinematic_enable_bg_tilemap |= 0x8000;
    }

    public static void DisableCinematicBgTilemapUpdates()  // 0x8B95C3
    {
        cinematic_enable_bg_tilemap &= 0x7fff;
    }

    public static void ClearCinematicBgObjects(ushort a)  // 0x8B95CE
    {
        ushort j;
        for (int i = 2046; i >= 0; i -= 2)
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + (ushort)i) = a;
        for (j = 6; (j & 0x8000) == 0; j -= 2)
        {
            int v3 = j >> 1;
            cinematicbg_arr1[v3] = 0;
            cinematicbg_instr_ptr[v3] = 0;
        }
        cinematicbg_var1 = 0;
    }

    public static void CallCinematicBgObjectSetup(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            default: Unreachable(); break;
        }
    }

    public static byte SpawnCinematicBgObject(ushort j, ushort a)  // 0x8B95F0
    {
        cinematicbg_var3 = a;
        ushort v3 = 6;
        while (cinematicbg_instr_ptr[v3 >> 1] != 0)
        {
            v3 -= 2;
            if ((v3 & 0x8000) != 0)
                return 1;
        }
        byte* v5 = RomPtr(0x8B, j);
        int v6 = v3 >> 1;
        cinematicbg_preinstr[v6] = Word(v5 + 2);
        cinematicbg_instr_ptr[v6] = Word(v5 + 4);
        cinematicbg_instr_timer[v6] = 1;
        cinematicbg_arr1[v6] = 0;
        cinematicbg_arr6[v6] = 0;
        CallCinematicBgObjectSetup((uint)(Word(v5) | 0x8B0000), v3);
        return 0;
    }

    public static void HandleCinematicBgObjects()  // 0x8B962F
    {
        if ((cinematic_enable_objs & 0x8000) != 0)
        {
            for (int i = 6; i >= 0; i -= 2)
            {
                cinematicbg_var2 = (ushort)i;
                if (cinematicbg_instr_ptr[i >> 1] != 0)
                {
                    ProcessCinematicBgObjectsInstrs((ushort)i);
                    i = cinematicbg_var2;
                }
            }
            if ((cinematic_enable_bg_tilemap & 0x8000) != 0)
                UpdateCinematicBgTilemap();
            UpdateSamusEyesTilemap();
        }
    }

    public static void ProcessCinematicBgObjectsInstrs(ushort k)  // 0x8B9659
    {
        CallCinematicBgPreInstr((uint)(cinematicbg_preinstr[k >> 1] | 0x8B0000), k);
        ushort v1 = cinematicbg_var2;
        int v2 = cinematicbg_var2 >> 1;
        if (cinematicbg_instr_timer[v2]-- == 1)
        {
            ushort v4 = cinematicbg_instr_ptr[v2];
            ushort v6;
            while (true)
            {
                ushort* v5 = (ushort*)RomPtr(0x8C, v4);
                v6 = *v5;
                if ((*v5 & 0x8000) == 0)
                    break;
                v4 = CallCinematicBgInstr((uint)(v6 | 0x8B0000), v1, (ushort)(v4 + 2));
                if (v4 == 0)
                    return;
            }
            int v7 = v1 >> 1;
            cinematicbg_instr_timer[v7] = v6;
            byte* v8 = RomPtr(0x8C, v4);
            cinematicbg_arr1[v7] = Word(v8 + 4);
            ProcessCinematicBgObject(v1, Word(v8 + 2));
            cinematicbg_instr_ptr[v7] = (ushort)(v4 + 6);
        }
    }

    public static ushort CinematicBgInstr_Delete(ushort k, ushort j)  // 0x8B9698
    {
        int v2 = k >> 1;
        cinematicbg_arr1[v2] = 0;
        cinematicbg_instr_ptr[v2] = 0;
        return 0;
    }

    public static ushort CinematicBgInstr_Goto(ushort k, ushort j)  // 0x8B971E
    {
        return *(ushort*)RomPtr(0x8C, j);
    }

    public static void DrawCinematicSpriteObjects_Intro()  // 0x8B9746
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (cinematicspr_whattodraw[v1] != 0)
            {
                ushort v2 = cinematicspr_whattodraw[v1];
                ushort chr = cinematicbg_arr9[v1];
                ushort x = (ushort)(cinematicbg_arr7[v1] - layer1_x_pos);
                ushort y = (ushort)(cinematicbg_arr8[v1] - layer1_y_pos);
                if ((y & 0xFF00) != 0)
                {
                    if ((ushort)(y + 128) < 0x1FF)
                        DrawSpritemapOffScreen(v2, x, y, chr);
                }
                else if ((ushort)(y + 128) < 0x1FF)
                    DrawSpritemap(0x8C, v2, x, y, chr);
            }
        }
    }

    public static void DrawCinematicSpriteObjects_Ending()  // 0x8B9799
    {
        for (int i = 30; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (cinematicspr_whattodraw[v1] != 0)
            {
                ushort v2 = cinematicspr_whattodraw[v1];
                ushort chr = cinematicbg_arr9[v1];
                ushort x = (ushort)(cinematicbg_arr7[v1] - layer1_x_pos);
                ushort y = (ushort)(cinematicbg_arr8[v1] - layer1_y_pos);
                if ((y & 0xFF00) != 0)
                {
                    if ((ushort)(y + 128) < 0x1FF)
                        DrawSpritemapOffScreen(v2, x, y, chr);
                }
                else if ((ushort)(y + 128) < 0x1FF)
                    DrawSpritemap(0x8C, v2, x, y, chr);
            }
        }
        if (Sign16(cinematic_function - Low(Fn.CinematicFunction_Intro_Func116)))
            MoveUnusedSpritesOffScreen();
    }

    public static void SpawnTextGlowObject(ushort j, ushort r18)  // 0x8B97F7
    {
        ushort v1 = 14;
        while (*(ushort*)((byte*)Ptr(ref cinematic_var21) + v1) != 0)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return;
        }
        *(ushort*)((byte*)Ptr(ref cinematic_var21) + v1) = j;
        int v2 = v1 >> 1;
        eproj_pre_instr[v2 + 2] = 1;
        eproj_pre_instr[v2 + 10] = (byte)r18;
        *(ushort*)((byte*)eproj_x_subpos + v1) = (byte)(r18 >> 8);
        *(ushort*)((byte*)Ptr(ref cinematic_var20) + v1) = 0;
    }

    public static void HandleTextGlowObjects()  // 0x8B9828
    {
        for (int i = 14; i >= 0; i -= 2)
        {
            cinematic_var19 = (ushort)i;
            if (*(ushort*)((byte*)Ptr(ref cinematic_var21) + (ushort)i) != 0)
            {
                ProcessTextGlowObject();
                i = cinematic_var19;
            }
        }
    }

    public static void ProcessTextGlowObject()  // 0x8B9849
    {
        ushort v0 = cinematic_var19;
        int v1 = cinematic_var19 >> 1;
        if (eproj_pre_instr[v1 + 2]-- == 1)
        {
            ushort R28 = *(ushort*)((byte*)Ptr(ref cinematic_var20) + v0);
            ushort v3 = *(ushort*)((byte*)Ptr(ref cinematic_var21) + v0);
            ushort r22 = (ushort)(2 * (byte)eproj_pre_instr[v1 + 10] + Mult8x8(*((byte*)eproj_x_subpos + v0), 0x40));
            ushort v4 = r22;
            byte* v5 = RomPtr(0x8C, v3);
            int n = v5[2];
            int norg = n;
            int m = v5[3];
            while (true)
            {
                do
                {
                    *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + v4) = (ushort)(R28 | *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + v4) & 0xE3FF);
                    v3 += 2;
                    v4 += 2;
                }
                while (--n != 0);
                n = norg;
                if (--m == 0)
                    break;
                r22 += 64;
                v4 = r22;
            }
            ushort v6 = cinematic_var19;
            if (*(ushort*)((byte*)Ptr(ref cinematic_var20) + cinematic_var19) == 3072)
                *(ushort*)((byte*)Ptr(ref cinematic_var21) + cinematic_var19) = 0;
            else
            {
                *(ushort*)((byte*)Ptr(ref cinematic_var20) + cinematic_var19) += 1024;
                eproj_pre_instr[(v6 >> 1) + 2] = 5;
            }
        }
    }

    public static void EnableTextGlowObjects_()
    {
        cinematic_var25 |= 0x8000;
    }

    public static void DisableTextGlowObjects_()
    {
        cinematic_var25 &= 0x7fff;
    }

    public static void CinematicFunction_Intro_Func128(ushort a)  // 0x8B98F9
    {
        for (int i = 2046; i >= 0; i -= 2)
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + (ushort)i) = a;
        cinematic_var26 = 0;
        cinematic_var21 = 0;
        cinematic_var22 = 0;
        cinematic_var23 = 0;
        cinematic_var24 = 0;
        cinematicbg_var3 = 18432;
        eproj_pre_instr[0] = 0;
        cinematic_var7 = 0;
        cinematic_var8 = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
    }

    public static void CreditsObject_Init(ushort j)  // 0x8B9932
    {
        byte* v1 = RomPtr(0x8B, j);
        cinematic_var24 = Word(v1 + 2);
        cinematic_var21 = Word(v1 + 4);
        cinematic_var22 = 1;
        cinematic_var23 = 0;
        CallCreditsObjectFunc((uint)(Word(v1) | 0x8B0000), 0);
    }

    public static void CreditsObject_Process()  // 0x8B9955
    {
        if ((cinematic_var25 & 0x8000) != 0)
        {
            if (cinematic_var21 != 0)
                CreditsObject_ProcessOne();
            CinematicUpdateSomeBg();
        }
    }

    public static void CreditsObject_ProcessOne()  // 0x8B996A
    {
        int i;
        CallCreditsObjectFunc((uint)(cinematic_var24 | 0x8B0000), 0);
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 0x8000);
        if (!Sign16(cinematic_var10 - eproj_pre_instr[0] - 8))
        {
            eproj_pre_instr[0] = cinematic_var10;
            for (i = cinematic_var21; ; )
            {
                ushort* v2 = (ushort*)RomPtr(0x8C, (ushort)i);
                ushort v3 = *v2;
                if ((*v2 & 0x8000) == 0)
                    break;
                i = CallIntroObjectInstr((uint)(v3 | 0x8B0000), 0, (ushort)(i + 2));
                if (i == 0)
                    return;
            }
            CreditsObject_Func1((ushort)i);
            cinematic_var26 = (ushort)(cinematic_var26 + 1 & 0x1F);
            cinematic_var21 = (ushort)(i + 4);
        }
    }

    public static void CreditsObject_Func1(ushort j)  // 0x8B99C1
    {
        ushort RegWord = Mult8x8((byte)cinematic_var26, 0x40);
        int n = 31;
        ushort* src = (ushort*)(g_ram + 0x10000 + *((ushort*)RomPtr(0x8C, j) + 1));
        do
        {
            *(ushort*)((byte*)ram3000.pause_menu_map_tilemap + RegWord) = *src++;
            RegWord += 2;
        }
        while (--n >= 0);
    }

    public static ushort IntroObject_Delete(ushort k, ushort j)  // 0x8B99FE
    {
        cinematic_var21 = 0;
        return 0;
    }

    public static ushort IntroObject_Goto(ushort k, ushort j)  // 0x8B9A06
    {
        return *(ushort*)RomPtr(0x8C, j);
    }

    public static ushort IntroObject_DecTimerGoto(ushort k, ushort j)  // 0x8B9A0D
    {
        if (--cinematic_var23 != 0)
            return IntroObject_Goto(k, j);
        else
            return (ushort)(j + 2);
    }

    public static ushort IntroObject_SetTimer(ushort k, ushort j)  // 0x8B9A17
    {
        cinematic_var23 = *(ushort*)RomPtr(0x8C, j);
        return (ushort)(j + 2);
    }

    public static void CinematicFunctionNone()  // 0x8B9A47
    {
    }

    public static void MaybeSkipCinematics()  // 0x8B9A48
    {
        if (Sign16(cinematic_function + 0x60D8) && (joypad1_newkeys & (kButton_B | kButton_Start | kButton_A)) != 0 && cinematic_var18 == 0)
        {
            cinematic_var18 = 1;
            screen_fade_delay = 0;
            screen_fade_counter = 2;
        }
    }

    public static void CinematicSpriteInit_7(ushort j)  // 0x8B9B1A
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = Code(0x8B9B20, 48);
        cinematicbg_arr9[v1] = 1024;
    }

    public static void CinematicSpriteInit_8(ushort j)  // 0x8B9B2D
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 81;
        cinematicbg_arr9[v1] = 0;
    }

    public static void CinematicSpriteInit_9(ushort j)  // 0x8B9B40
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 196;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunctionOpening()  // 0x8B9B68
    {
        LoadTitleSequenceGraphics();
        QueueMusic_Delayed8(Code(0x8B9B6C, 0xFF03));
        cinematic_function = Low(Fn.CinematicFunctionNone);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA0EF, Low(Fn.CinematicFunctionNone));
        QueueMusic_Delayed8(5);
    }

    private static readonly StartDmaCopy* unk_8B9BFF = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8B9BFF);
    private static readonly StartDmaCopy* unk_8B9C37 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7f }, das = 0x1000 }], 1, at: 0x8B9C37);
    private static readonly StartDmaCopy* unk_8B9C57 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8B9C57);
    public static void LoadTitleSequenceGraphics()  // 0x8B9B87
    {
        short v1;
        SetupPpuForTitleSequence();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        ushort v0 = 0;
        do
        {
            palette_buffer[v0 >> 1] = g_word_8CE1E9[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        DecompressToMem(0x94E000, g_ram + 0x10000);
        DecompressToMem(0x96FC04, g_ram + 0x14000);
        DecompressToMem(0x9580D8, g_ram + 0x15000);
        DecompressToMem(0x95A5E1, g_ram + 0x19000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8B9BFF);
        WriteReg(MDMAEN, 2);
        WriteReg(VMAIN, 0);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        v1 = 0x4000;
        do
        {
            WriteReg(VMDATAL, 0xFF);
            --v1;
        }
        while (v1 != 0);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0);
        SetupDmaTransfer(unk_8B9C37);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8B9C57);
        WriteReg(MDMAEN, 2);
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x80);
        reg_M7X = 128;
        WriteRegWord(M7Y, 0x80);
        reg_M7Y = 128;
        EnableNMI();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        EnableHdmaObjects();
        EnablePaletteFx();
        fx_layer_blending_config_a = 0;
        SpawnPalfxObject(addr_kPalfx_E1A0);
        SpawnPalfxObject(addr_kPalfx_E1A4);
        ushort v2 = 0;
        SpawnMode7Object(addr_kMode7ObjBabyMetroidInTitle, v2);
    }

    public static void CinematicSpriteInit_0(ushort j)  // 0x8B9CBC
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 129;
        cinematicbg_arr8[v1] = 112;
        cinematicbg_arr9[v1] = 512;
    }

    public static void sub_8B9CCF(ushort k)  // 0x8B9CCF
    {
        reg_INIDISP = 15;
        cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_nullsub_116);
    }

    public static ushort CinematicSprInstr_9CE1(ushort k, ushort j)  // 0x8B9CE1
    {
        reg_TM = 17;
        cinematic_function = Low(Fn.CinematicFunc_Func2);
        cinematic_var6 = Code(0x8B9CEF, 72);
        cinematic_var8 = Code(0x8B9CF5, 315);
        cinematic_var7 = 0;
        cinematic_var10 = Code(0x8B9CFE, 225);
        cinematic_var9 = 0;
        g_word_7E199B = 0xfffe;
        g_word_7E1999 = 0x8000;
        SetPpuBackdropSomeColor();
        return j;
    }

    public static void CinematicFunc_Func2()  // 0x8B9D17
    {
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)g_word_7E199B << 16 | g_word_7E1999);
        if (Sign16(cinematic_var8 + 7))
        {
            reg_TM = 16;
            cinematic_function = Low(Fn.CinematicFunctionNone);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA0F5, Low(Fn.CinematicFunctionNone));
            SetPpuBackdropBlack();
        }
        MaybeSkipCinematics();
    }

    public static void CinematicSpriteInit_1(ushort j)  // 0x8B9D4A
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 129;
        cinematicbg_arr8[v1] = 112;
        cinematicbg_arr9[v1] = 512;
    }

    public static ushort CinematicSprInstr_9D5D(ushort k, ushort j)  // 0x8B9D5D
    {
        reg_TM = 17;
        cinematic_function = Low(Fn.CinematicFunc_Func4);
        cinematic_var6 = Code(0x8B9D6B, 96);
        cinematic_var8 = Code(0x8B9D71, 44);
        cinematic_var7 = 0;
        cinematic_var10 = Code(0x8B9D7A, 0xff65);
        cinematic_var9 = 0;
        g_word_7E199B = Code(0x8B9D83, 0xfffe);
        g_word_7E1999 = 0x8000;
        return j;
    }

    public static void CinematicFunc_Func4()  // 0x8B9D90
    {
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)g_word_7E199B << 16 | g_word_7E1999);
        if (Sign16(cinematic_var8 + 176))
        {
            reg_TM = 16;
            cinematic_function = Low(Fn.CinematicFunctionNone);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA0FB, Low(Fn.CinematicFunctionNone));
            SetPpuBackdropBlack();
        }
        MaybeSkipCinematics();
    }

    public static void CinematicSpriteInit_2(ushort j)  // 0x8B9DC3
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 129;
        cinematicbg_arr8[v1] = 112;
        cinematicbg_arr9[v1] = 512;
    }

    public static ushort CinematicSprInstr_9DD6(ushort k, ushort j)  // 0x8B9DD6
    {
        reg_TM = 17;
        cinematic_function = Low(Fn.CinematicFunc_Func5);
        cinematic_var6 = 96;
        cinematic_var8 = 0xff4f;
        cinematic_var7 = 0;
        cinematic_var10 = 0xff60;
        cinematic_var9 = 0;
        g_word_7E199B = 0;
        g_word_7E1999 = 0;
        g_word_7E199F = 1;
        g_word_7E199D = 0x8000;
        SetPpuBackdropSomeColor();
        return j;
    }

    public static void CinematicFunc_Func5()  // 0x8B9E12
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), (uint)g_word_7E199F << 16 | g_word_7E199D);
        if (!Sign16(cinematic_var10 - 163))
        {
            reg_TM = 16;
            cinematic_function = Low(Fn.CinematicFunctionNone);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA101, Low(Fn.CinematicFunctionNone));
            SetPpuBackdropBlack();
        }
        MaybeSkipCinematics();
    }

    public static void CinematicSpriteInit_3(ushort j)  // 0x8B9E45
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 129;
        cinematicbg_arr8[v1] = 112;
        cinematicbg_arr9[v1] = 512;
    }

    public static ushort CinematicSprInstr_Func8(ushort k, ushort j)  // 0x8B9E58
    {
        reg_TM = 17;
        cinematic_function = Low(Fn.CinematicFunc_Func7);
        cinematic_var6 = Code(0x8B9E66, 67);
        cinematic_var8 = 0;
        cinematic_var7 = 0;
        cinematic_var10 = 0;
        cinematic_var9 = 0;
        g_word_7E199B = 0;
        g_word_7E1999 = 0;
        g_word_7E199F = 0;
        g_word_7E199D = 0;
        SpawnTitleScreenGradientObjs();
        return j;
    }

    public static void CinematicFunc_Func7()  // 0x8B9E8B
    {
        if ((nmi_frame_counter_word & 1) == 0)
            if (Sign16(cinematic_var6 - 256))
                ++cinematic_var6;
            else
            {
                cinematic_var6 = 256;
                cinematic_function = Low(Fn.nullsub_117);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA107, Low(Fn.nullsub_117));
            }
    }

    public static void CinematicSpriteInit_4(ushort j)  // 0x8B9EB3
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = Code(0x8B9EB9, 48);
        cinematicbg_arr9[v1] = 1024;
        SpawnPalfxObject(addr_kPalfx_E194);
    }

    public static ushort CinematicSprInstr_Func9(ushort k, ushort j)  // 0x8B9ECD
    {
        ushort v0 = 0x9ecd;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA113, v0);
        return j;
    }

    public static void CinematicSpriteInit_5(ushort j)  // 0x8B9ED6
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 81;
        cinematicbg_arr9[v1] = 512;
        SpawnPalfxObject(addr_kPalfx_E198);
    }

    public static ushort CinematicSprInstr_sub_8B9EF0(ushort k, ushort j)  // 0x8B9EF0
    {
        cinematicbg_arr9[k >> 1] = 0;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BA113, 0);
        return j;
    }

    public static void CinematicSpriteInit_6(ushort j)  // 0x8B9EFF
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 196;
        cinematicbg_arr9[v1] = 2048;
        SpawnPalfxObject(addr_kPalfx_E19C);
    }

    public static ushort CinematicSprInstr_9F19(ushort k, ushort j)  // 0x8B9F19
    {
        demo_timer = 900;
        cinematic_function = Low(Fn.CinematicFunc_Func1);
        return j;
    }

    public static void CinematicFunc_Func1()  // 0x8B9F29
    {
        bool v0 = false;
        v0 = (--demo_timer & 0x8000) != 0;
        if (!(demo_timer == 0 || v0))
            goto end_1;
        cinematic_function = Low(Fn.CinematicFunc_Func9);
        LABEL_6:
        screen_fade_delay = 2;
        screen_fade_counter = 2;
        goto LABEL_7;
        end_1:
        ;
        if ((joypad1_newkeys & (kButton_B | kButton_Start | kButton_A)) != 0)
        {
            cinematic_function = Low(Fn.CinematicFunc_Func10);
            goto LABEL_6;
        }
        LABEL_7:
        ;
    }

    public static void CinematicFunc_Func10()  // 0x8B9F52
    {
        ushort j;
        if ((AdvanceSlowScreenFadeOut() & 1) != 0)
        {
            EnableNMI();
            reg_BGMODE = 1;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            reg_BG2HOFS = 0;
            reg_BG3HOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG3VOFS = 0;
            cinematic_var5 = 0;
            cinematic_function = Low(Fn.CinematicFunctionOpening);
            DisablePaletteFx();
            ClearPaletteFXObjects();
            for (int i = 656; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
            for (j = 510; (j & 0x8000) == 0; j -= 2)
                hdma_table_1[j >> 1] = 0;
            game_state = 4;
            game_options_screen_index = 0;
        }
    }

    public static void CinematicFunc_Func9()  // 0x8B9FAE
    {
        ushort j;
        if ((AdvanceSlowScreenFadeOut() & 1) != 0)
        {
            EnableNMI();
            reg_BGMODE = 1;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            reg_BG2HOFS = 0;
            reg_BG3HOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG3VOFS = 0;
            cinematic_var5 = 0;
            cinematic_function = Low(Fn.CinematicFunctionOpening);
            DisablePaletteFx();
            ClearPaletteFXObjects();
            for (int i = 656; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
            for (j = 510; (j & 0x8000) == 0; j -= 2)
                hdma_table_1[j >> 1] = 0;
            game_state = 40;
            demo_scene = 0;
        }
    }

    public static void ConfigureTitleSequenceGradientHDMA()  // 0x8BA00A
    {
        ushort v0 = g_off_8CBC5D[(cinematic_var6 & 0xF0) >> 4];
        for (int i = 0; ; i += 2)
        {
            ushort v2 = *(ushort*)RomPtr(0x8C, v0);
            hdma_table_1[i >> 1] = v2;
            if (v2 == 0)
                break;
            v0 += 2;
        }
    }

    public static ushort PlayBabyMetroidCry1(ushort k, ushort j)  // 0x8BA25B
    {
        QueueSfx3_Max6(0x23);
        return j;
    }

    public static ushort PlayBabyMetroidCry2(ushort k, ushort j)  // 0x8BA263
    {
        QueueSfx3_Max6(0x26);
        return j;
    }

    public static ushort PlayBabyMetroidCry3(ushort k, ushort j)  // 0x8BA26B
    {
        QueueSfx3_Max6(0x27);
        return j;
    }

    public static ushort CinematicSetPal1(ushort k, ushort j)  // 0x8BA273
    {
        for (int i = 30; i >= 0; i -= 2)
            palette_buffer[(i >> 1) + 48] = kCinematicPal1[i >> 1];
        return j;
    }

    public static ushort CinematicSetPal2(ushort k, ushort j)  // 0x8BA284
    {
        for (int i = 30; i >= 0; i -= 2)
            palette_buffer[(i >> 1) + 48] = kCinematicPal2[i >> 1];
        return j;
    }

    public static ushort CinematicSetPal3(ushort k, ushort j)  // 0x8BA295
    {
        for (int i = 30; i >= 0; i -= 2)
            palette_buffer[(i >> 1) + 48] = kCinematicPal3[i >> 1];
        return j;
    }

    public static ushort CinematicSetPal4(ushort k, ushort j)  // 0x8BA2A6
    {
        for (int i = 30; i >= 0; i -= 2)
            palette_buffer[(i >> 1) + 48] = kCinematicPal4[i >> 1];
        return j;
    }

    public static byte GameState_37_CeresGoesBoomWithSamus_()  // 0x8BA35B
    {
        CallCinematicFunction((uint)(cinematic_function | 0x8B0000));
        if ((cinematic_var11 & 0x8000) == 0)
            ++cinematic_var11;
        ++cinematic_var12;
        HandleSamusDuringIntro();
        HandleCinematicSprites();
        HandleMode7Objects();
        HandleCinematicBgObjects();
        HandleTextGlowObjects();
        PaletteFxHandler();
        DrawIntroSprites();
        HandleMode7TransformationMatrix();
        return 0;
    }

    public static void CinematicFunc_Nothing()  // 0x8BA391
    {
    }

    private static readonly StartDmaCopy* unk_8BA469 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x8000 }], 1, at: 0x8BA469);
    private static readonly StartDmaCopy* unk_8BA489 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x8000, bank = 0x7f }, das = 0x0900 }], 1, at: 0x8BA489);
    private static readonly StartDmaCopy* unk_8BA4A9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x9000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BA4A9);
    private static readonly StartDmaCopy* unk_8BA4C9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BA4C9);
    private static readonly StartDmaCopy* unk_8BA4E9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x9800, bank = 0x7f }, das = 0x2000 }], 1, at: 0x8BA4E9);
    private static readonly StartDmaCopy* unk_8BA509 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xd200, bank = 0x9a }, das = 0x2000 }], 1, at: 0x8BA509);
    private static readonly StartDmaCopy* unk_8BA529 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xb800, bank = 0x7f }, das = 0x2400 }], 1, at: 0x8BA529);
    public static void CinematicFunction_Intro_Initial()  // 0x8BA395
    {
        ushort j;
        ushort k;
        SetupPpu_Intro();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        area_index = 0;
        room_width_in_blocks = 16;
        room_height_in_blocks = 16;
        Samus_Initialize();
        UpdateBeamTilesAndPalette();
        samus_max_missiles = 900;
        samus_missiles = 900;
        cinematic_var15 = 0;
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        ResetButtonAssignmentsToDefault();
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        for (int i = 656; i >= 0; i -= 2)
            *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
        ushort v1 = 0;
        do
        {
            palette_buffer[v1 >> 1] = kPalettes_Intro[v1 >> 1];
            v1 += 2;
        }
        while ((short)(v1 - 512) < 0);
        DecompressToMem(0x95f90e, g_ram + 0x10000);
        DecompressToMem(0x95d089, g_ram + 0x18000);
        DecompressToMem(0x9788cc, g_ram + 0x19000);
        DecompressToMem(0x96ff14, g_ram + 0x19800);
        DecompressToMem(0x95e4c2, g_ram + 0x1b800);
        DecompressToMem(0x978d12, g_ram + 0x1e000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA469);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x40);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA489);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x48);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA4A9);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x4C);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA4C9);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x50);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA4E9);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA509);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x6E);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA529);
        WriteReg(MDMAEN, 2);
        DecompressToMem(0x95D713, g_ram + 0x1a000);
        EnableNMI();
        screen_fade_delay = 3;
        screen_fade_counter = 3;
        EnableHdmaObjects();
        ClearPaletteFXObjects();
        EnablePaletteFx();
        door_def_ptr = 0;
        layer1_x_pos = 0;
        layer1_y_pos = 0;
        cinematic_var16 = 0;
        for (j = 1023; (j & 0x8000) == 0; --j)
            ram3800.cinematic_bg_tilemap[j] = *(ushort*)&BTS[j * 2 + 11262];
        for (k = 127; (k & 0x8000) == 0; --k)
            ram3000.pause_menu_map_tilemap[k] = *(ushort*)((byte*)g_word_8CD81B + k * 2);
        cinematic_var11 = 0xffff;
        cinematic_function = Low(Fn.CinematicFunction_Intro_FadeIn);
        QueueMusic_Delayed8(0);
        QueueMusic_Delayed8(0xFF3F);
    }

    public static void CinematicFunction_Intro_FadeIn()  // 0x8BA5A7
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            cinematic_function = Low(Fn.CinematicFunction_Intro_DrawInitJpn);
            screen_fade_delay = 2;
            screen_fade_counter = 2;
        }
    }

    public static void CinematicFunction_Intro_DrawInitJpn()  // 0x8BA5BD
    {
        if ((AdvanceSlowScreenFadeIn() & 1) != 0)
        {
            cinematic_function = Low(Fn.CinematicFunction_Intro_LastMetroidCaptivity);
            cinematic_var4 = 60;
            if (japanese_text_flag != 0)
            {
                ushort v0 = vram_write_queue_tail;
                gVramWriteEntry(vram_write_queue_tail)->size = 256;
                v0 += 2;
                gVramWriteEntry(v0)->size = 12288;
                v0 += 2;
                Lo(ref gVramWriteEntry(v0++)->size) = 126;
                gVramWriteEntry(v0)->size = 20192;
                vram_write_queue_tail = (ushort)(v0 + 2);
            }
        }
    }

    public static void CinematicFunction_Intro_LastMetroidCaptivity()  // 0x8BA5F8
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            cinematic_function = Low(Fn.CinematicFunc_Intro_QueueGalaxyIsAtPeace);
            cinematic_var4 = 200;
            QueueMusic_Delayed8(5);
        }
    }

    public static void CinematicFunc_Intro_QueueGalaxyIsAtPeace()  // 0x8BA613
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8(0xFF42);
            QueueMusic_DelayedY(5, 0xE);
            cinematic_function = Low(Fn.CinematicFunc_Intro_WaitForQueueWait4secs);
        }
    }

    public static void CinematicFunc_Intro_WaitForQueueWait4secs()  // 0x8BA639
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            cinematic_function = Low(Fn.CinematicFunc_Intro_FadeOut);
            cinematic_var4 = 240;
        }
    }

    public static void CinematicFunc_Intro_FadeOut()  // 0x8BA64C
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            cinematic_function = Low(Fn.CinematicFunc_Intro_WaitForFadeOut);
            screen_fade_delay = 2;
            screen_fade_counter = 2;
        }
    }

    public static void CinematicFunc_Intro_WaitForFadeOut()  // 0x8BA663
    {
        if ((AdvanceSlowScreenFadeOut() & 1) != 0)
            cinematic_function = Low(Fn.CinematicFunc_Intro_SetupTextPage2);
    }

    private static readonly StartDmaCopy* unk_8BA689 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7e }, das = 0x0600 }], 1, at: 0x8BA689);
    public static void CinematicFunc_Intro_SetupTextPage2()  // 0x8BA66F
    {
        ClearJapaneseTextTiles();
        WriteReg(VMADDL, 0x80);
        WriteReg(VMADDH, 0x41);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BA689);
        WriteReg(MDMAEN, 2);
        WriteReg(TM, 0x16);
        reg_TM = 22;
        ClearCinematicBgObjects(0x2F);
        EnableCinematicBgObjects();
        EnableCinematicBgTilemapUpdates();
        cinematicbg_var3 = addr_unk_604C00;
        for (int i = 127; i >= 0; --i)
        {
            ram3000.pause_menu_map_tilemap[i] = 15401;
            ram3000.pause_menu_map_tilemap[i + 896] = 15401;
        }
        ushort v1 = 768;
        ushort v2 = 0;
        do
        {
            ram3000.pause_menu_map_tilemap[v1] = g_word_8BA72B[v2 >> 1];
            v2 += 2;
            ++v1;
        }
        while ((short)(v1 * 2 - 1792) < 0);
        *(uint*)&ram3000.menu.menu_tilemap[286] = 472456233;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE6D, 0x1C29);
        cinematic_var4 = 127;
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF63, 0x4C00);
        cinematic_var10 = 8;
        reg_BG2VOFS = 8;
        reg_BG3VOFS = 8;
        ClearEnglishTextTilemap();
        SetSomeStuffForSpriteObject_16();
        QueueMusic_Delayed8(0);
        QueueMusic_Delayed8(0xFF36);
        QueueMusic_DelayedY(5, 0xE);
        cinematic_function = Low(Fn.CinematicFunc_Intro_WaitFadeinShowText);
    }

    public static void CinematicFunc_Intro_WaitFadeinShowText()  // 0x8BA82B
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            cinematic_function = Low(Fn.CinematicFunc_Intro_WaitForFadeinSleep);
            screen_fade_delay = 2;
            screen_fade_counter = 2;
            SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF3F, 0x4C00);
        }
    }

    public static void CinematicFunc_Intro_WaitForFadeinSleep()  // 0x8BA84A
    {
        if ((AdvanceSlowScreenFadeIn() & 1) != 0)
            cinematic_function = Low(Fn.CinematicFunc_Nothing);
    }

    public static void ClearEnglishTextTilemap()  // 0x8BA856
    {
        ushort v0 = 128;
        do
            ram3000.pause_menu_map_tilemap[v0++] = 47;
        while ((short)(v0 * 2 - 1536) < 0);
    }

    public static void ClearJapaneseTextTiles()  // 0x8BA86A
    {
        ushort v0 = 0;
        do
        {
            ram4000.xray_tilemaps[v0] = *(ushort*)&BTS[7822];
            ram4000.xray_tilemaps[v0 + 1] = *(ushort*)&BTS[7824];
            ram4000.xray_tilemaps[v0 + 2] = *(ushort*)&BTS[7826];
            ram4000.xray_tilemaps[v0 + 3] = *(ushort*)&BTS[7828];
            ram4000.xray_tilemaps[v0 + 4] = *(ushort*)&BTS[7830];
            ram4000.xray_tilemaps[v0 + 5] = *(ushort*)&BTS[7832];
            ram4000.xray_tilemaps[v0 + 6] = *(ushort*)&BTS[7834];
            ram4000.xray_tilemaps[v0 + 7] = *(ushort*)&BTS[7836];
            v0 += 8;
        }
        while ((short)(v0 * 2 - 1536) < 0);
    }

    public static void SetSomeStuffForSpriteObject_2(ushort v0)  // 0x8BA8C1
    {
        int v1 = v0 >> 1;
        cinematicbg_arr7[v1] = 8;
        cinematicbg_arr8[v1] = 24;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void SetSomeStuffForSpriteObject_3(ushort j)  // 0x8BA8D5
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 112;
        cinematicbg_arr8[v1] = 155;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void SetSomeStuffForSpriteObject_4_MetroidEgg(ushort k)  // 0x8BA8E8
    {
        if (Sign16(samus_x_pos - 169))
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_word_8BCB3B;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
        }
    }

    public static void CinematicSprPreInstr_A903(ushort k)  // 0x8BA903
    {
        if (cinematic_var13 == 0)
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
            cinematic_var15 = 0;
        }
    }

    public static ushort CinematicSprInstr_SpawnMetroidEggParticles(ushort k, ushort j)  // 0x8BA918
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCECD, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCED3, 1);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCED9, 2);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEDF, 3);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEE5, 4);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEEB, 5);
        QueueSfx2_Max6(0xB);
        return j;
    }

    public static void SetSomeStuffForSpriteObject_6(ushort j)  // 0x8BA958
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = (ushort)(4 * v1) >> 1;
        cinematicbg_arr7[v2] = (ushort)(kSetSomeStuffForSpriteObject_6_Tab[v3] + 16);
        cinematicbg_arr8[v2] = (ushort)(kSetSomeStuffForSpriteObject_6_Tab[v3 + 1] + 59);
        cinematicbg_arr9[v2] = 3584;
    }

    public static void SetSomeStuffForSpriteObject_7(ushort k)
    {
        int v1 = k >> 1;
        int v3 = 2 * (byte)cinematicspr_goto_timer[v1];
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], (uint)kSetSomeStuffForSpriteObject_7_Tab0[v3] << 16 | (ushort)kSetSomeStuffForSpriteObject_7_Tab0[v3 + 1]);
        int v6 = 2 * (byte)(cinematicspr_goto_timer[v1] >> 8);
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)kSetSomeStuffForSpriteObject_7_Tab1[v6] << 16 | kSetSomeStuffForSpriteObject_7_Tab1[v6 + 1]);
        if (Sign16(cinematicbg_arr8[v1] - 168))
            cinematicspr_goto_timer[v1] += 256;
        else
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static void SetSomeStuffForSpriteObject_8(ushort j)  // 0x8BAA9A
    {
        int v1 = j >> 1;
        cinematicspr_goto_timer[v1] = cinematic_spawn_param;
        cinematicbg_arr7[v1] = cinematicbg_arr7[13];
        cinematicbg_arr8[v1] = cinematicbg_arr8[13];
        cinematicbg_arr9[v1] = 3584;
    }

    public static void SetSomeStuffForSpriteObject_9(ushort k)
    {
        int v1 = k >> 1;
        int v3 = 2 * (byte)cinematicspr_goto_timer[v1];
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], (uint)kSetSomeStuffForSpriteObject_9_Tab0[v3] << 16 | (ushort)kSetSomeStuffForSpriteObject_9_Tab0[v3 + 1]);
        if ((cinematicspr_goto_timer[v1] & 1) != 0)
        {
            int v12 = 2 * (byte)(cinematicspr_goto_timer[v1] >> 8);
            AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)kSetSomeStuffForSpriteObject_9_Tab2[v12] << 16 | (ushort)kSetSomeStuffForSpriteObject_9_Tab2[v12 + 1]);
        }
        else
        {
            int v6 = 2 * (byte)(cinematicspr_goto_timer[v1] >> 8);
            AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)kSetSomeStuffForSpriteObject_9_Tab1[v6] << 16 | (ushort)kSetSomeStuffForSpriteObject_9_Tab1[v6 + 1]);
        }
        if (!Sign16(cinematicbg_arr8[v1] - 168))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_word_8BCD71;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
        }
        else
            cinematicspr_goto_timer[v1] += 256;
    }

    public static void SetSomeStuffForSpriteObject_10(ushort j)  // 0x8BAD55
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 84;
        cinematicbg_arr8[v1] = 139;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void SetSomeStuffForSpriteObject_11(ushort k)  // 0x8BAD68
    {
        if (cinematic_var13 != 0)
        {
            if ((cinematic_var4 & 3) == 0)
                if (cinematic_var8 != 0)
                {
                    --cinematic_var8;
                    ++cinematicbg_arr7[k >> 1];
                }
        }
        else
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static void SetSomeStuffForSpriteObject_12(ushort j)  // 0x8BAD93
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 112;
        cinematicbg_arr8[v1] = 111;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void SetSomeStuffForSpriteObject_13(ushort k)  // 0x8BADA6
    {
        if (cinematic_var13 != 0)
        {
            if ((cinematic_var4 & 3) == 0)
                if (Sign16(cinematic_var10 - 8))
                {
                    ++cinematic_var10;
                    --cinematicbg_arr8[k >> 1];
                }
        }
        else
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static ushort CinematicBgInstr_SetSomeStuffForSpriteObject_14(ushort k, ushort j)  // 0x8BADD4
    {
        cinematicspr_instr_ptr[15] = addr_unk_8BCC03;
        cinematicspr_instr_timer[15] = 1;
        return j;
    }

    public static void SetSomeStuffForSpriteObject_15()  // 0x8BADE1
    {
        cinematicbg_arr7[15] = 8;
        cinematicbg_arr8[15] = 248;
    }

    public static void SetSomeStuffForSpriteObject_16()  // 0x8BADEE
    {
        cinematicbg_arr7[15] = 8;
        cinematicbg_arr8[15] = 24;
        cinematicspr_instr_ptr[15] = addr_word_8BCBFB;
        cinematicspr_instr_timer[15] = 1;
    }

    public static void SetSomeStuffForSpriteObject_17(ushort j)  // 0x8BAE07
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 216;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void SetSomeStuffForSpriteObject_18(ushort k)  // 0x8BAE1A
    {
        if (cinematic_var16 == 59)
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_word_8BCC23;
        }
        if (cinematic_var13 == 127)
        {
            int v2 = k >> 1;
            cinematicspr_instr_timer[v2] = 1;
            cinematicspr_instr_ptr[v2] = addr_off_8BCE53;
        }
    }

    public static ushort CinematicBgInstr_HandleCreateJpnText_Page1(ushort k, ushort j)  // 0x8BAE43
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD401, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_SpawnMarkerWaitInput_Page1(ushort k, ushort j)  // 0x8BAE5B
    {
        j = CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
        if (japanese_text_flag != 0)
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE73, japanese_text_flag);
        cinematic_function = Low(Fn.CinematicFunction_Intro_WaitInputSetupMotherBrainFight);
        return j;
    }

    public static ushort CinematicBgInstr_HandleCreateJpnText_Page2(ushort k, ushort j)  // 0x8BAE79
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD407, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_SpawnMarkerWaitInput_Page2(ushort k, ushort j)  // 0x8BAE91
    {
        j = CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
        if (japanese_text_flag != 0)
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE73, japanese_text_flag);
            SpawnMode7Object(addr_kMode7ObjectDef_8BD40D, 0);
        }
        else
            cinematic_function = Low(Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid);
        return j;
    }

    public static void CinematicFunction_Intro_WaitInputSetupMotherBrainFight()  // 0x8BAEB8
    {
        if (cinematic_var16 != 0)
            --cinematic_var16;
        else if (joypad1_newkeys != 0)
        {
            reg_BG1SC = 80;
            samus_pose = kPose_02_FaceL_Normal;
            SamusFunc_F433();
            Samus_SetAnimationFrameIfPoseChanged();
            samus_last_different_pose = samus_prev_pose;
            *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
            samus_prev_pose = samus_pose;
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
            samus_x_pos = 155;
            samus_prev_x_pos = 155;
            samus_y_pos = 115;
            samus_prev_y_pos = 115;
            cinematic_var8 = 0;
            cinematic_var13 = 127;
            SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BCE55, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF27, 0);
            ushort v1 = 0;
            do
            {
                level_data[v1 >> 1] = kLevelData_MotherBrainRoomFromCutscene[v1 >> 1];
                v1 += 2;
            }
            while ((short)(v1 - 448) < 0);
            ushort v2 = 0;
            do
            {
                *(ushort*)&BTS[v2] = 0;
                v2 += 2;
            }
            while ((short)(v2 - 512) < 0);
            hud_item_index = 1;
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func12);
            frame_handler_beta = Low(Fn.Samus_Func15);
            ResetDemoData();
            EnableDemoInput();
            LoadDemoInputObject(0, addr_stru_918784);
            cinematic_var15 = 0xffff;
            CinematicFunction_Intro_SetupTransitionToGameplay();
        }
    }

    public static void CinematicFunction_Intro_WaitInputSetupBabyMetroid()  // 0x8BAF6C
    {
        if (cinematic_var16 != 0)
            --cinematic_var16;
        else if (joypad1_newkeys != 0)
        {
            reg_BG1SC = 84;
            room_width_in_blocks = 32;
            room_height_in_blocks = 16;
            samus_pose = kPose_02_FaceL_Normal;
            SamusFunc_F433();
            Samus_SetAnimationFrameIfPoseChanged();
            samus_last_different_pose = samus_prev_pose;
            *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
            samus_prev_pose = samus_pose;
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
            samus_x_pos = 376;
            samus_prev_x_pos = 376;
            samus_y_pos = 147;
            samus_prev_y_pos = 147;
            cinematic_var8 = 0;
            cinematic_var13 = 127;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE5B, 0x7F);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE79, 0);
            cinematic_var11 = 0;
            ushort v1 = 0;
            do
            {
                level_data[v1 >> 1] = kLevelData_RoomWithBabyMetroidHatching[v1 >> 1];
                v1 += 2;
            }
            while ((short)(v1 - 768) < 0);
            hud_item_index = 0;
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func12);
            frame_handler_beta = Low(Fn.Samus_Func15);
            ResetDemoData();
            EnableDemoInput();
            LoadDemoInputObject(0, addr_stru_91877E);
            cinematic_var15 = 1;
            CinematicFunction_Intro_SetupTransitionToGameplay();
        }
    }

    public static void CinematicFunction_Intro_SetupTransitionToGameplay()  // 0x8BB018
    {
        reg_TM = 6;
        reg_TS = 17;
        reg_CGWSEL = 2;
        reg_CGADSUB = 0;
        SpawnIntroCutsceneCrossfadeHdma();
        SetSomeStuffForSpriteObject_15();
        cinematic_function = Low(Fn.CinematicFunction_Intro_XfadeGameplayFade);
        ushort v0 = 0;
        do
        {
            tilemap_stuff[(v0 >> 1) + 256] = kPalettes_Intro[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        DecomposePaletteDataForFading();
        ClearYColorsFromIndexX(0x28, 3);
        ClearYColorsFromIndexX(0xE0, 0x10);
        ClearYColorsFromIndexX(0x180, 0x20);
        ClearYColorsFromIndexX(0x1E0, 0x10);
        ComposeFadingPalettes();
    }

    public static ushort CinematicBgInstr_HandleCreateJpnText_Page3(ushort k, ushort j)  // 0x8BB074
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD413, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_SpawnMarkerWaitInput_Page3(ushort k, ushort j)  // 0x8BB08C
    {
        j = CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
        if (japanese_text_flag != 0)
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE73, japanese_text_flag);
            SpawnMode7Object(addr_kMode7ObjectDef_8BD419, 0);
        }
        else
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func11);
        return j;
    }

    public static ushort CinematicBgInstr_HandleCreateJpnText_Page4(ushort k, ushort j)  // 0x8BB0B3
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD41F, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_SpawnMarkerWaitInput_Page4(ushort k, ushort j)  // 0x8BB0CB
    {
        j = CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
        if (japanese_text_flag != 0)
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE73, japanese_text_flag);
            SpawnMode7Object(addr_kMode7ObjectDef_8BD425, 0);
        }
        else
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func12);
        return j;
    }

    public static void CinematicFunction_Intro_Func11()  // 0x8BB0F2
    {
        if (cinematic_var16 != 0)
            --cinematic_var16;
        else if (joypad1_newkeys != 0)
        {
            reg_BG1SC = 88;
            cinematic_var8 = 32;
            cinematic_var10 = 8;
            cinematic_var13 = 127;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE61, 0x7F);
            CinematicFunction_Intro_Func13();
        }
    }

    public static void CinematicFunction_Intro_Func12()  // 0x8BB123
    {
        if (cinematic_var16 != 0)
            --cinematic_var16;
        else if (joypad1_newkeys != 0)
        {
            reg_BG1SC = 92;
            cinematic_var8 = 0;
            cinematic_var10 = 0xffe8;
            cinematic_var13 = 127;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE67, 0x7F);
            CinematicFunction_Intro_Func13();
        }
    }

    public static void CinematicFunction_Intro_Func13()  // 0x8BB151
    {
        reg_TM = 6;
        reg_TS = 17;
        reg_CGWSEL = 2;
        reg_CGADSUB = 0;
        SpawnIntroCutsceneCrossfadeHdma();
        SetSomeStuffForSpriteObject_15();
        cinematic_function = Low(Fn.CinematicFunction_Intro_XfadeScientistFade);
        ushort v0 = 0;
        do
        {
            tilemap_stuff[(v0 >> 1) + 256] = kPalettes_Intro[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        DecomposePaletteDataForFading();
        ClearYColorsFromIndexX(0x40, 0x10);
        ClearYColorsFromIndexX(0x1C0, 9);
        ComposeFadingPalettes();
    }

    public static ushort CinematicBgInstr_HandleCreateJpnText_Page5(ushort k, ushort j)  // 0x8BB19B
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD42B, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_SpawnMarkerWaitInput_Page5(ushort k, ushort j)  // 0x8BB1B3
    {
        j = CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
        if (japanese_text_flag != 0)
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE73, japanese_text_flag);
            SpawnMode7Object(addr_kMode7ObjectDef_8BD431, 0);
        }
        else
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func15);
        return j;
    }

    public static void CinematicFunction_Intro_Func15b()  // 0x8BB207
    {
        EnableCinematicBgTilemapUpdates();
        ClearEnglishTextTilemap();
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF5D, 0x4C00);
        cinematic_function = Low(Fn.nullsub_121);
        SetSomeStuffForSpriteObject_16();
        QueueMusic_Delayed8(0);
    }

    public static void CinematicFunction_Intro_Func15()  // 0x8BB1DA
    {
        if (cinematic_var16 != 0)
            --cinematic_var16;
        else if (joypad1_newkeys != 0)
        {
            cinematic_var13 = 127;
            if (japanese_text_flag != 0)
            {
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func15b);
                DisableCinematicBgTilemapUpdates();
                ClearJapaneseTextTiles();
                TransferJapaneseTextTilesToVram();
            }
            else
                CinematicFunction_Intro_Func15b();
        }
    }

    public static ushort CinematicBgInstr_Func16(ushort k, ushort j)  // 0x8BB228
    {
        cinematicbg_var1 = 0;
        if (japanese_text_flag != 0)
            SpawnMode7Object(addr_kMode7ObjectDef_8BD437, japanese_text_flag);
        return j;
    }

    public static ushort CinematicBgInstr_Func17(ushort k, ushort j)  // 0x8BB240
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func34);
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        return j;
    }

    public static void CinematicFunction_Intro_XfadeGameplayFade()  // 0x8BB250
    {
        if ((cinematic_var4 & 3) == 0)
        {
            FadeOutYColorsFromIndexX(0, 0x14);
            FadeOutYColorsFromIndexX(0x60, 0x10);
            FadeOutYColorsFromIndexX(0x1D2, 6);
            FadeInYColorsFromIndexX(0x28, 3);
            FadeInYColorsFromIndexX(0xE0, 0x10);
            FadeInYColorsFromIndexX(0x180, 0x20);
            FadeInYColorsFromIndexX(0x1E0, 0x10);
            ComposeFadingPalettes();
        }
        if ((--cinematic_var4 & 0x8000) != 0)
        {
            reg_TM = 21;
            reg_TS = 0;
            reg_CGWSEL = 0;
            ushort v0 = 128;
            do
                ram3000.pause_menu_map_tilemap[v0++] = 47;
            while ((short)(v0 * 2 - 1536) < 0);
            ClearJapaneseTextTiles();
            cinematic_function = Low(Fn.CinematicFunc_Nothing);
            if ((cinematic_var15 & 0x8000) != 0)
                SpawnPalfxObject(addr_kPalfx_E1BC);
        }
    }

    public static void CinematicFunction_Intro_XfadeScientistFade()  // 0x8BB2D2
    {
        if ((cinematic_var4 & 3) == 0)
        {
            FadeOutYColorsFromIndexX(0, 0x14);
            FadeOutYColorsFromIndexX(0x60, 0x10);
            FadeOutYColorsFromIndexX(0x1D2, 6);
            FadeInYColorsFromIndexX(0x40, 0x10);
            FadeInYColorsFromIndexX(0x1C0, 9);
            ComposeFadingPalettes();
        }
        if ((--cinematic_var4 & 0x8000) != 0)
        {
            reg_TM = 21;
            reg_TS = 0;
            reg_CGWSEL = 0;
            ushort v0 = 128;
            do
                ram3000.pause_menu_map_tilemap[v0++] = 47;
            while ((short)(v0 * 2 - 1536) < 0);
            ClearJapaneseTextTiles();
            cinematic_function = Low(Fn.CinematicFunc_Nothing);
        }
    }

    public static ushort CinematicSprInstr_StartIntroPage2(ushort k, ushort j)  // 0x8BB336
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Page2);
        Instr_StartIntroPage_Common();
        return j;
    }

    public static ushort CinematicSprInstr_StartIntroPage3(ushort k, ushort j)  // 0x8BB33E
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Page3);
        Instr_StartIntroPage_Common();
        return j;
    }

    public static ushort CinematicSprInstr_StartIntroPage4(ushort k, ushort j)  // 0x8BB346
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Page4);
        Instr_StartIntroPage_Common();
        return j;
    }

    public static ushort CinematicSprInstr_StartIntroPage5(ushort k, ushort j)  // 0x8BB34E
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Page5);
        Instr_StartIntroPage_Common();
        return j;
    }

    public static void Instr_StartIntroPage_Common()  // 0x8BB354
    {
        DisableCinematicBgTilemapUpdates();
        ClearJapaneseTextTiles();
        TransferJapaneseTextTilesToVram();
    }

    public static void CinematicFunction_Intro_SetupStuff()  // 0x8BB3A1
    {
        reg_TM = 6;
        reg_TS = 17;
        reg_CGWSEL = 2;
        reg_CGADSUB = 0;
        ushort v0 = 0;
        do
        {
            tilemap_stuff[(v0 >> 1) + 256] = kPalettes_Intro[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        DecomposePaletteDataForFading();
        ClearYColorsFromIndexX(0, 0x10);
        ClearYColorsFromIndexX(0x60, 0x10);
        ClearYColorsFromIndexX(0x1D2, 6);
        ComposeFadingPalettes();
        cinematic_var4 = 127;
        EnableCinematicBgTilemapUpdates();
        SetSomeStuffForSpriteObject_16();
    }

    public static void CinematicFunction_Intro_Page2()  // 0x8BB35F
    {
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF45, 0x4C00);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Fadestuff);
        CinematicFunction_Intro_SetupStuff();
    }

    public static void CinematicFunction_Intro_Page3()  // 0x8BB370
    {
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF4B, 0x4C00);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Fadestuff);
        CinematicFunction_Intro_SetupStuff();
    }

    public static void CinematicFunction_Intro_Page4()  // 0x8BB381
    {
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF51, 0x4C00);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Fadestuff2);
        CinematicFunction_Intro_SetupStuff();
    }

    public static void CinematicFunction_Intro_Page5()  // 0x8BB392
    {
        SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF57, 0x4C00);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Fadestuff2);
        CinematicFunction_Intro_SetupStuff();
    }

    public static void CinematicFunction_Intro_Fadestuff()  // 0x8BB3F4
    {
        if ((cinematic_var13 & 3) == 0)
        {
            FadeInYColorsFromIndexX(0, 0x10);
            FadeInYColorsFromIndexX(0x60, 0x10);
            FadeInYColorsFromIndexX(0x1D2, 6);
            FadeOutYColorsFromIndexX(0x28, 3);
            FadeOutYColorsFromIndexX(0xE0, 0x10);
            FadeOutYColorsFromIndexX(0x180, 0x20);
            FadeOutYColorsFromIndexX(0x1E0, 0x10);
            ComposeFadingPalettes();
        }
        if ((--cinematic_var13 & 0x8000) != 0)
        {
            reg_TM = 22;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            cinematic_function = Low(Fn.CinematicFunc_Nothing);
        }
    }

    public static void CinematicFunction_Intro_Fadestuff2()  // 0x8BB458
    {
        if ((cinematic_var13 & 3) == 0)
        {
            FadeInYColorsFromIndexX(0, 0x10);
            FadeInYColorsFromIndexX(0x60, 0x10);
            FadeInYColorsFromIndexX(0x1D2, 6);
            FadeOutYColorsFromIndexX(0x40, 0x10);
            FadeOutYColorsFromIndexX(0x1C0, 9);
            ComposeFadingPalettes();
        }
        if ((--cinematic_var13 & 0x8000) != 0)
        {
            reg_TM = 22;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            ushort v0 = 0;
            do
            {
                palette_buffer[(v0 >> 1) + 224] = kPalettes_Intro[(v0 >> 1) + 224];
                v0 += 2;
            }
            while ((short)(v0 - 14) < 0);
            cinematic_function = Low(Fn.CinematicFunc_Nothing);
        }
    }

    public static void CinematicBgPreInstr_SamusBlink(ushort k)  // 0x8BB4BC
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Func15b) || cinematic_function == Low(Fn.nullsub_121))
        {
            int v1 = k >> 1;
            cinematicbg_instr_ptr[v1] = 0xd613;
            cinematicbg_instr_timer[v1] = 1;
            cinematicbg_preinstr[v1] = Low(Fn.CinematicFunction_nullsub_116);
        }
    }

    public static void CallCreditsObjectFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicBgPreInstr_SamusBlink: CinematicBgPreInstr_SamusBlink(k); return;
            default: Unreachable(); break;
        }
    }

    public static ushort sub_8BB51E(ushort k, ushort j)  // 0x8BB51E
    {
        DisableCinematicBgTilemapUpdates();
        palette_buffer[17] = kPalettes_Intro[17];
        palette_buffer[18] = kPalettes_Intro[18];
        palette_buffer[19] = kPalettes_Intro[19];
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BCF75);
        CinematicFunction_Intro_Func20(addr_word_8BCFBD);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static ushort EnableCinematicBgTilemapUpdates__0(ushort k, ushort j)  // 0x8BB54F
    {
        EnableCinematicBgTilemapUpdates();
        return j;
    }

    public static ushort CinematicFunction_Intro_Func21(ushort k, ushort j)  // 0x8BB554
    {
        DisableCinematicBgTilemapUpdates();
        palette_buffer[17] = kPalettes_Intro[17];
        palette_buffer[18] = kPalettes_Intro[18];
        palette_buffer[19] = kPalettes_Intro[19];
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BCFFD);
        CinematicFunction_Intro_Func20(addr_word_8BD055);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static void CinematicFunction_Intro_Func22(ushort k)  // 0x8BB585
    {
        if (joypad1_newkeys != 0)
        {
            int v1 = k >> 1;
            mode7_obj_instr_ptr[v1] = 0xd3a5;
            mode7_obj_instr_timer[v1] = 1;
            mode7_obj_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
            DisableCinematicBgTilemapUpdates();
            ClearJapaneseTextTiles();
            CinematicFunction_Intro_Func20(addr_word_8BD085);
            CinematicFunction_Intro_Func20(addr_word_8BD0E1);
            TransferJapaneseTextTilesToVram();
            cinematic_var16 = 60;
        }
    }

    public static ushort CinematicFunction_Intro_ThenWaitInputSetupBabyMetroid(ushort k, ushort j)  // 0x8BB5B8
    {
        EnableCinematicBgTilemapUpdates();
        cinematic_function = Low(Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid);
        return j;
    }

    public static ushort CinematicFunction_Intro_Func23(ushort k, ushort j)  // 0x8BB5C3
    {
        DisableCinematicBgTilemapUpdates();
        palette_buffer[17] = kPalettes_Intro[17];
        palette_buffer[18] = kPalettes_Intro[18];
        palette_buffer[19] = kPalettes_Intro[19];
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BD0F9);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static void CinematicFunction_Intro_Func24(ushort k)  // 0x8BB5EE
    {
        if (joypad1_newkeys != 0)
        {
            int v1 = k >> 1;
            mode7_obj_instr_ptr[v1] = 0xd3bb;
            mode7_obj_instr_timer[v1] = 1;
            mode7_obj_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
            DisableCinematicBgTilemapUpdates();
            ClearJapaneseTextTiles();
            CinematicFunction_Intro_Func20(addr_word_8BD15D);
            TransferJapaneseTextTilesToVram();
            cinematic_var16 = 60;
        }
    }

    public static ushort CinematicFunction_Intro_Func25(ushort k, ushort j)  // 0x8BB61B
    {
        EnableCinematicBgTilemapUpdates();
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func11);
        return j;
    }

    public static ushort CinematicFunction_Intro_Func26(ushort k, ushort j)  // 0x8BB626
    {
        DisableCinematicBgTilemapUpdates();
        palette_buffer[17] = kPalettes_Intro[17];
        palette_buffer[18] = kPalettes_Intro[18];
        palette_buffer[19] = kPalettes_Intro[19];
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BD1B9);
        CinematicFunction_Intro_Func20(addr_word_8BD215);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static void CinematicFunction_Intro_Func27(ushort k)  // 0x8BB657
    {
        if (joypad1_newkeys != 0)
        {
            int v1 = k >> 1;
            mode7_obj_instr_ptr[v1] = 0xd3d1;
            mode7_obj_instr_timer[v1] = 1;
            mode7_obj_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
            DisableCinematicBgTilemapUpdates();
            ClearJapaneseTextTiles();
            CinematicFunction_Intro_Func20(addr_word_8BD259);
            CinematicFunction_Intro_Func20(addr_word_8BD2A5);
            TransferJapaneseTextTilesToVram();
            cinematic_var16 = 60;
        }
    }

    public static ushort CinematicFunction_Intro_Func28(ushort k, ushort j)  // 0x8BB68A
    {
        EnableCinematicBgTilemapUpdates();
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func12);
        return j;
    }

    public static ushort CinematicFunction_Intro_Func29(ushort k, ushort j)  // 0x8BB695
    {
        DisableCinematicBgTilemapUpdates();
        palette_buffer[17] = kPalettes_Intro[17];
        palette_buffer[18] = kPalettes_Intro[18];
        palette_buffer[19] = kPalettes_Intro[19];
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BD2D5);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static void CinematicFunction_Intro_Func30(ushort k)  // 0x8BB6C0
    {
        if (joypad1_newkeys != 0)
        {
            int v1 = k >> 1;
            mode7_obj_instr_ptr[v1] = addr_off_8BD3E7;
            mode7_obj_instr_timer[v1] = 1;
            mode7_obj_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
            DisableCinematicBgTilemapUpdates();
            ClearJapaneseTextTiles();
            CinematicFunction_Intro_Func20(addr_word_8BD30D);
            TransferJapaneseTextTilesToVram();
            cinematic_var16 = 60;
        }
    }

    public static ushort CinematicFunction_Intro_Func31(ushort k, ushort j)  // 0x8BB6ED
    {
        EnableCinematicBgTilemapUpdates();
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func15);
        return j;
    }

    public static ushort CinematicFunction_Intro_Func32(ushort k, ushort j)  // 0x8BB6F8
    {
        DisableCinematicBgTilemapUpdates();
        ClearJapaneseTextTiles();
        CinematicFunction_Intro_Func20(addr_word_8BD371);
        TransferJapaneseTextTilesToVram();
        return j;
    }

    public static ushort EnableCinematicBgTilemapUpdates__(ushort k, ushort j)  // 0x8BB70B
    {
        EnableCinematicBgTilemapUpdates();
        return j;
    }

    public static void CinematicFunction_Intro_Func34()  // 0x8BB72F
    {
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            reg_BG2HOFS = 0;
            reg_BG3HOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG3VOFS = 0;
            cinematic_var5 = 0;
            for (int i = 656; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func54);
            RevertButtonConfig();
            samus_max_missiles = 0;
            samus_missiles = 0;
        }
    }

    public static void CinematicFunction_Intro_Func35(ushort j)  // 0x8BB773
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 56;
        cinematicbg_arr8[v1] = 111;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func36(ushort k)  // 0x8BB786
    {
        CinematicFunction_Intro_Func37(k);
        ushort v1 = 8;
        while ((projectile_type[v1 >> 1] & 0xFFF) != 256)
        {
            v1 -= 2;
            if ((v1 & 0x8000) != 0)
                return;
        }
        if (Sign16(projectile_x_pos[v1 >> 1] - 84))
        {
            KillProjectile(v1);
            int v2 = k >> 1;
            cinematicspr_arr6[v2] = 8;
            ushort v3 = (ushort)(cinematicspr_goto_timer[v2] + 1);
            cinematicspr_goto_timer[v2] = v3;
            if (v3 == 4)
            {
                cinematicspr_goto_timer[v2] = 0;
                cinematicspr_preinstr_func[v2] = Low(Fn.CinematicFunction_Intro_Func39);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF1B, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF1B, 1);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF1B, 2);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF15, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF15, 1);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF15, 2);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF15, 3);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF15, 4);
            }
        }
    }

    public static void CinematicFunction_Intro_Func39(ushort k)  // 0x8BB80F
    {
        CinematicFunction_Intro_Func37(k);
        CinematicFunction_Intro_Func40();
        int v1 = k >> 1;
        ushort v2 = (ushort)(cinematicspr_goto_timer[v1] + 1);
        cinematicspr_goto_timer[v1] = v2;
        if (!Sign16(v2 - 128))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCB19;
        }
    }

    public static void CinematicSprPreInstr_B82E(ushort k)  // 0x8BB82E
    {
        CinematicFunction_Intro_Func40();
        if (cinematic_var13 == 0)
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
            cinematic_var15 = 0;
        }
    }

    public static void CinematicFunction_Intro_Func37(ushort k)  // 0x8BB846
    {
        ushort j;
        ushort v3;
        ushort v1 = cinematicspr_arr6[k >> 1];
        if (v1 != 0)
        {
            if ((v1 & 1) != 0)
            {
                for (int i = 30; i >= 0; i -= 2)
                    palette_buffer[(i >> 1) + 240] = kPalettes_Intro[(i >> 1) + 240];
                v3 = k;
            }
            else
            {
                for (j = 30; (j & 0x8000) == 0; j -= 2)
                    palette_buffer[(j >> 1) + 240] = 0x7FFF;
                v3 = k;
            }
            --cinematicspr_arr6[v3 >> 1];
        }
    }

    public static void CinematicFunction_Intro_Func40()  // 0x8BB877
    {
        if ((cinematic_var12 & 1) != 0)
            cinematic_var10 -= 4;
        else
            cinematic_var10 += 4;
    }

    public static void CinematicFunction_Intro_Func42(ushort j)  // 0x8BB896
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = v1;
        cinematicbg_arr7[v2] = kCinematicFunction_Intro_Func42_Tab0[v3];
        cinematicbg_arr8[v2] = (ushort)(kCinematicFunction_Intro_Func42_Tab1[v3] - 8);
        cinematicbg_arr9[v2] = 3584;
    }

    public static ushort CinematicSprInstr_Func43(ushort k, ushort j)  // 0x8BB8C5
    {
        int v1 = k >> 1;
        if (cinematicspr_goto_timer[v1] != 0)
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func45);
        else
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func44);
        return j;
    }

    public static void CinematicFunction_Intro_Func44(ushort k)  // 0x8BB8D8
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 0x8000);
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], 0x8000);
        if (Sign16(cinematicbg_arr7[v1] + 8 - (samus_x_pos - 5)))
        {
            if (cinematicspr_preinstr_func[0] != Low(Fn.CinematicFunction_Intro_Func39))
                return;
        }
        else
        {
            samus_invincibility_timer = 11;
            samus_knockback_timer = 11;
            knockback_x_dir = 1;
        }
        cinematicspr_instr_timer[v1] = 1;
        cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
    }

    public static void CinematicFunction_Intro_Func45(ushort k)  // 0x8BB93B
    {
        int v1 = k >> 1;
        int v2 = cinematicspr_goto_timer[v1];
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], (uint)kCinematicFunction_Intro_Func45_Tab0[v2] << 16 | 0x8000);
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], 0x8000);
        if (Sign16(cinematicbg_arr8[v1] - 16) || !Sign16(cinematicbg_arr8[v1] - 208) || cinematicspr_preinstr_func[0] == Low(Fn.CinematicFunction_Intro_Func39))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static void CinematicFunction_Intro_Func46(ushort j)  // 0x8BB98D
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = v1;
        cinematicbg_arr7[v2] = (ushort)(kCinematicFunction_Intro_Func46_Tab0[v3] + 56);
        cinematicbg_arr8[v2] = (ushort)(kCinematicFunction_Intro_Func46_Tab1[v3] + 111);
        cinematicspr_instr_timer[v2] = kCinematicFunction_Intro_Func46_Tab2[v3];
        cinematicbg_arr9[v2] = 2560;
    }

    public static void CinematicFunction_Intro_Func47(ushort j)  // 0x8BB9D4
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = v1;
        cinematicbg_arr7[v2] = (ushort)(kCinematicFunction_Intro_Func47_Tab0[v3] + 56);
        cinematicbg_arr8[v2] = (ushort)(kCinematicFunction_Intro_Func47_Tab1[v3] + 111);
        cinematicspr_instr_timer[v2] = kCinematicFunction_Intro_Func47_Tab2[v3];
        cinematicbg_arr9[v2] = 2560;
    }

    public static void CinematicFunction_Intro_Func48(ushort k)  // 0x8BBA0F
    {
        if (cinematic_var13 == 0)
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static ushort CinematicSprInstr_SpawnIntroRinkas01(ushort k, ushort j)  // 0x8BBA21
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF21, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF21, 1);
        return j;
    }

    public static ushort CinematicSprInstr_SpawnIntroRinkas23(ushort k, ushort j)  // 0x8BBA36
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF21, 2);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF21, 3);
        return j;
    }

    public static void CinematicFunction_Intro_Func49(ushort j)  // 0x8BBA4B
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 112;
        cinematicbg_arr8[v1] = 155;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func50(ushort k)  // 0x8BBA5E
    {
        int v1 = k >> 1;
        if (!Sign16(cinematicspr_instr_ptr[v1 + 1] + 0x3487))
        {
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func51);
            cinematic_var14 = 0;
            cinematic_var17 = 0;
        }
    }

    public static void CinematicFunction_Intro_Func51(ushort k)  // 0x8BBA73
    {
        int v1 = k >> 1;
        if (cinematicbg_arr8[v1] == 145)
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEF1, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEF1, 1);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEF1, 2);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEF1, 3);
            QueueSfx3_Max6(0x23);
        }
        if ((short)(samus_y_pos - 32 - cinematicbg_arr8[v1]) < 0)
        {
            if (!Sign16(cinematic_var17 + 543))
                cinematic_var17 -= 32;
        }
        else if (Sign16(cinematic_var17 - 544))
            cinematic_var17 += 32;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)((short)cinematic_var17 << 8));
        if ((cinematic_var17 & 0x8000) == 0)
        {
            cinematic_var14 = 128;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func52);
        }
    }

    public static void CinematicFunction_Intro_Func52(ushort k)  // 0x8BBB0D
    {
        bool v1 = (--cinematic_var14 & 0x8000) != 0;
        if (cinematic_var14 == 0 || v1)
        {
            int v2 = k >> 1;
            cinematicspr_preinstr_func[v2] = Low(Fn.CinematicFunction_Intro_Func53);
            cinematic_var14 = 0;
            cinematic_var17 = 0;
            cinematicspr_goto_timer[v2] = 0;
        }
    }

    public static void CinematicFunction_Intro_Func53(ushort k)  // 0x8BBB24
    {
        int kh = k >> 1;
        if (cinematic_var13 != 0)
        {
            if (Sign16(cinematicspr_goto_timer[kh] - 128))
            {
                ushort v3 = (ushort)(cinematicspr_goto_timer[kh] + 1);
                cinematicspr_goto_timer[kh] = v3;
                if ((v3 & 0x3F) == 0)
                    QueueSfx3_Max6(0x23);
            }
            if ((short)(samus_x_pos - cinematicbg_arr7[kh]) < 0)
            {
                if (!Sign16(cinematic_var14 + 639))
                    cinematic_var14 -= 32;
            }
            else if (Sign16(cinematic_var14 - 640))
                cinematic_var14 += 32;
            cinematic_var15 = (ushort)(Sign16(cinematic_var14) ? 1 : -1);
            AddToHiLo(&cinematicbg_arr7[kh], &cinematicspr_arr6[kh], (uint)((short)cinematic_var14 << 8));
            if ((short)(samus_y_pos - 8 - cinematicbg_arr8[kh]) < 0)
            {
                if (!Sign16(cinematic_var17 + 543))
                    cinematic_var17 -= 32;
            }
            else if (Sign16(cinematic_var17 - 544))
                cinematic_var17 += 32;
            AddToHiLo(&cinematicbg_arr8[kh], &cinematicspr_arr7[kh], (uint)((short)cinematic_var17 << 8));
        }
        else
        {
            cinematicspr_instr_timer[kh] = 1;
            cinematicspr_instr_ptr[kh] = addr_off_8BCE53;
            cinematic_var15 = 0;
        }
    }

    public static void ResetButtonAssignmentsToDefault()  // 0x8BBC08
    {
        button_config_shoot_x_saved = button_config_shoot_x;
        button_config_jump_a_saved = button_config_jump_a;
        button_config_run_b_saved = button_config_run_b;
        button_config_itemcancel_y_saved = button_config_itemcancel_y;
        button_config_itemswitch_saved = button_config_itemswitch;
        button_config_aim_down_L_saved = button_config_aim_down_L;
        button_config_aim_up_R_saved = button_config_aim_up_R;
        button_config_up = kButton_Up;
        button_config_down = kButton_Down;
        button_config_left = kButton_Left;
        button_config_right = kButton_Right;
        button_config_shoot_x = kButton_X;
        button_config_jump_a = kButton_A;
        button_config_run_b = kButton_B;
        button_config_itemcancel_y = kButton_Y;
        button_config_itemswitch = kButton_Select;
        button_config_aim_down_L = kButton_L;
        button_config_aim_up_R = kButton_R;
    }

    public static void RevertButtonConfig()  // 0x8BBC75
    {
        button_config_shoot_x = button_config_shoot_x_saved;
        button_config_jump_a = button_config_jump_a_saved;
        button_config_run_b = button_config_run_b_saved;
        button_config_itemcancel_y = button_config_itemcancel_y_saved;
        button_config_itemswitch = button_config_itemswitch_saved;
        button_config_aim_down_L = button_config_aim_down_L_saved;
        button_config_aim_up_R = button_config_aim_up_R_saved;
    }

    private static readonly StartDmaCopy* unk_8BBD04 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BBD04);
    private static readonly StartDmaCopy* unk_8BBD3C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7f }, das = 0x0300 }], 1, at: 0x8BBD3C);
    private static readonly StartDmaCopy* unk_8BBD5C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BBD5C);
    public static void CinematicFunction_Intro_Func54()  // 0x8BBCA0
    {
        short v1;
        SetupPpu_3_Mode7();
        ClearCinematicSprites();
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        ushort v0 = 0;
        do
        {
            palette_buffer[v0 >> 1] = kPalettes_Intro2[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        DecompressToMem(0x95A82F, g_ram + 0x10000);
        DecompressToMem(0x96FE69, g_ram + 0x14000);
        DecompressToMem(0x96D10A, g_ram + 0x15000);
        WriteRegWord(VMADDL, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BBD04);
        WriteReg(MDMAEN, 2);
        WriteReg(VMAIN, 0);
        WriteRegWord(VMADDL, 0);
        v1 = 0x4000;
        do
        {
            WriteReg(VMDATAL, 0x8C);
            --v1;
        }
        while (v1 != 0);
        WriteRegWord(VMADDL, 0);
        WriteReg(VMAIN, 0);
        SetupDmaTransfer(unk_8BBD3C);
        WriteReg(MDMAEN, 2);
        WriteRegWord(VMADDL, 0x6000);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BBD5C);
        WriteReg(MDMAEN, 2);
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x38);
        reg_M7X = 56;
        WriteRegWord(M7Y, 0x18);
        reg_M7Y = 24;
        cinematic_var8 = 0xffb8;
        cinematic_var10 = 0xff98;
        cinematic_var5 = 224;
        cinematic_var6 = 512;
        ClearPaletteFXObjects();
        EnablePaletteFx();
        ClearCinematicBgObjects(0);
        cinematicbg_var3 = 23552;
        EnableNMI();
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF0F, 0);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func55);
        QueueMusic_Delayed8(0xFF2D);
        QueueMusic_DelayedY(5, Code(0x8BBDDC, 0xE));
    }

    public static void CinematicFunction_Intro_Func55()  // 0x8BBDE4
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            reg_INIDISP = 15;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func56);
        }
    }

    public static void CinematicFunction_Intro_Func56()  // 0x8BBDF9
    {
        if (Sign16(cinematic_var6 - 32))
        {
            reg_CGWSEL = 0;
            reg_CGADSUB = 49;
            reg_COLDATA[0] = 63;
            reg_COLDATA[1] = 95;
            reg_COLDATA[2] = 159;
            ClearCinematicSprites();
            QueueMode7Transfers(0x8b, addr_kCinematicFunction_Intro_Func56_M7);
            cinematic_var8 = 0xffe0;
            cinematic_var10 = 0xff80;
            cinematic_var5 = 32;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF39, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE85, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE8B, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE91, 1);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF0F, 1);
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func67);
            SpawnPalfxObject(addr_kPalfx_E1A8);
            SpawnPalfxObject(addr_kPalfx_E1AC);
        }
        else
            cinematic_var6 -= 16;
    }

    public static void CinematicFunction_Intro_Func57(ushort j)  // 0x8BBE7E
    {
        int v1 = j >> 1;
        if (cinematic_spawn_param != 0)
        {
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func66);
            cinematicbg_arr7[v1] = 0xffe0;
        }
        else
        {
            cinematicspr_goto_timer[v1] = 0xfc00;
            cinematicbg_arr7[v1] = 112;
        }
        cinematicbg_arr8[v1] = 87;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func58(ushort k)  // 0x8BBEB5
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Func56))
        {
            int v1 = k >> 1;
            cinematicspr_goto_timer[v1] += 128;
            int d = (short)cinematicspr_goto_timer[v1] << 8;
            AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)d);
            AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], (uint)d);
            AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)d);
            AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), (uint)d);
        }
    }

    public static void CinematicFunction_Intro_Func59(ushort j)  // 0x8BBF22
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 80;
        cinematicbg_arr8[v1] = 159;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func60(ushort k)  // 0x8BBF35
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 0x4000);
        cinematicbg_arr7[v1] &= 0x1ff;
    }

    public static void CinematicFunction_Intro_Func61(ushort j)  // 0x8BBF4C
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 116;
        cinematicbg_arr8[v1] = 160;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void CinematicFunction_Intro_Func62(ushort k)  // 0x8BBF5F
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 4096);
        cinematicbg_arr7[v1] &= 0x1ff;
    }

    public static void CinematicFunction_Intro_Func63(ushort j)  // 0x8BBF76
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 96;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func64(ushort k)  // 0x8BBF89
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 2048);
        cinematicbg_arr7[v1] &= 0x1ff;
    }

    public static void CinematicFunction_Intro_Func65(ushort j)  // 0x8BBFA0
    {
        if (cinematic_spawn_param != 0)
            cinematicbg_arr7[j >> 1] = 224;
        else
        {
            int v1 = j >> 1;
            cinematicbg_arr7[v1] = 112;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicSprPreInstr_nullsub_300);
        }
        int v2 = j >> 1;
        cinematicbg_arr8[v2] = 87;
        cinematicbg_arr9[v2] = 2048;
    }

    public static void CinematicFunction_Intro_Func66(ushort k)  // 0x8BBFC6
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 0xffffe000u);
    }

    public static void CinematicFunction_Intro_Func67()  // 0x8BBFDA
    {
        if (Sign8(--reg_COLDATA[0] - 32))
            reg_COLDATA[0] = 32;
        if (Sign8(--reg_COLDATA[1] - 64))
            reg_COLDATA[1] = 64;
        if (Sign8(--reg_COLDATA[2] + 0x80))
            reg_COLDATA[2] = 0x80;
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0xffffe000u);
        if (Sign16(cinematic_var6 - 3072))
            cinematic_var6 += 16;
        else if (Sign16(cinematic_var6 - 0x2000))
            cinematic_var6 += 32;
        else
        {
            reg_TM = 17;
            reg_BGMODE = 1;
            reg_M7SEL = 0;
            reg_BG1SC = 92;
            reg_BG12NBA = 6;
            cinematic_var6 = 256;
            cinematic_var5 = 0;
            cinematic_var7 = 0;
            cinematic_var8 = 0;
            cinematic_var9 = 0;
            cinematic_var10 = 0;
            EnableCinematicBgObjects();
            EnableCinematicBgTilemapUpdates();
            SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BCF69, 0x5C00);
            cinematic_function = Low(Fn.nullsub_120);
        }
    }

    public static void CinematicFunction_Intro_Func68(ushort j)  // 0x8BC083
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 124;
        cinematicbg_arr8[v1] = 186;
        cinematicbg_arr9[v1] = 0;
    }

    public static ushort CinematicCommonInstr_Func69(ushort k, ushort j)  // 0x8BC096
    {
        if (japanese_text_flag == 0)
            j += 6;
        return j;
    }

    public static ushort CinematicCommonInstr_Func70(ushort k, ushort j)  // 0x8BC0A2
    {
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func72);
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        return j;
    }

    public static void CinematicFunction_Intro_Func71(ushort j)  // 0x8BC0B2
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 124;
        cinematicbg_arr8[v1] = 204;
        cinematicbg_arr9[v1] = 0;
    }

    public static void CinematicFunction_Intro_Func72()  // 0x8BC0C5
    {
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            reg_BG2HOFS = 0;
            reg_BG3HOFS = 0;
            reg_BG2VOFS = 0;
            reg_BG3VOFS = 0;
            cinematic_var5 = 0;
            for (int i = 656; i >= 0; i -= 2)
                *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func73);
        }
    }

    public static void CinematicFunction_Intro_Func73()  // 0x8BC100
    {
        loading_game_state = kGameState_31_SetUpNewGame;
        game_state = kGameState_31_SetUpNewGame;
        area_index = 6;
        load_station_index = 0;
        SaveToSram(selected_save_slot);
    }

    private static readonly StartDmaCopy* unk_8BC19C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BC19C);
    private static readonly StartDmaCopy* unk_8BC1D4 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x18, a1 = new LongPtr { addr = 0x4600, bank = 0x7f }, das = 0x0600 }], 1, at: 0x8BC1D4);
    private static readonly StartDmaCopy* unk_8BC1F4 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BC1F4);
    private static readonly StartDmaCopy* unk_8BC214 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xd200, bank = 0x9a }, das = 0x1a00 }], 1, at: 0x8BC214);
    public static void CinematicFunctionBlackoutFromCeres()  // 0x8BC11B
    {
        short j;
        short v3;
        SetupPpu_3_Mode7();
        for (j = 656; j >= 0; j -= 2)
            *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)j) = 0;
        door_def_ptr = 0;
        layer1_x_pos = 0;
        layer1_y_pos = 0;
        ushort v2 = 0;
        do
        {
            palette_buffer[v2 >> 1] = kPalettes_Intro2[v2 >> 1];
            v2 += 2;
        }
        while ((short)(v2 - 512) < 0);
        DecompressToMem(0x95A82F, g_ram + 0x10000);
        DecompressToMem(0x96FE69, g_ram + 0x14000);
        DecompressToMem(0x96D10A, g_ram + 0x15000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BC19C);
        WriteReg(MDMAEN, 2);
        WriteReg(VMAIN, 0);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        v3 = 0x4000;
        do
        {
            WriteReg(VMDATAL, 0x8C);
            --v3;
        }
        while (v3 != 0);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0);
        SetupDmaTransfer(unk_8BC1D4);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BC1F4);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BC214);
        WriteReg(MDMAEN, 2);
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x34);
        reg_M7X = 52;
        WriteRegWord(M7Y, 0x30);
        reg_M7Y = 48;
        cinematic_var8 = 0xffd4;
        cinematic_var10 = 0xff90;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        DisableHdmaObjects();
        WaitUntilEndOfVblankAndClearHdma();
        ClearPaletteFXObjects();
        EnablePaletteFx();
        ClearCinematicBgObjects(0x2f);
        cinematicbg_var3 = 0;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCE7F, 0);
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BCE8B, 2);
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BCE91, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF33, 0);
        SpawnPalfxObject(addr_kPalfx_E1B8);
        EnableNMI();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func74);
        QueueMusic_Delayed8(0);
        QueueMusic_Delayed8(0xFF2D);
        if (game_state == kGameState_37_CeresGoesBoomWithSamus)
            QueueMusic_DelayedY(8, 0xE);
        else
            QueueMusic_DelayedY(7, 0xE);
    }

    public static void CinematicFunction_Intro_Func74()  // 0x8BC2E4
    {
        if ((HasQueuedMusic() & 1) == 0)
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func75);
    }

    public static void CinematicFunction_Intro_Func75()  // 0x8BC2F1
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 4096);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0xffffc000u);
        ++cinematic_var6;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func76);
            cinematic_var4 = 1;
            cinematic_var13 = 0;
        }
    }

    public static void CinematicFunction_Intro_Func76()  // 0x8BC345
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 4096);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0xffffc000u);
        if (Sign16(cinematic_var6 - Code(0x8BC36E, 640)))
            ++cinematic_var6;
        else
        {
            power_bomb_explosion_x_pos = (ushort)(reg_M7X - cinematic_var8);
            power_bomb_explosion_y_pos = (ushort)(reg_M7Y - cinematic_var10);
            EnableHdmaObjects();
            SpawnPowerBombExplosion();
            reg_CGWSEL = 16;
            reg_CGADSUB = 55;
            cinematic_var6 = 768;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF2D, 0);
            if (game_state == 37)
                QueueMode7Transfers(0x8b, addr_kCinematicFunction_Intro_Func76_M7_2);
            else
                QueueMode7Transfers(0x8b, addr_kCinematicFunction_Intro_Func76_M7_0);
            QueueMode7Transfers(0x8b, addr_kCinematicFunction_Intro_Func76_M7_1);
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func77);
        }
    }

    public static ushort CinematicSprInstr_SpawnCeresExplosions1(ushort k, ushort j)  // 0x8BC404
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEBB, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEBB, 1);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEBB, 2);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEBB, 3);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEBB, 4);
        return j;
    }

    public static void CinematicFunction_Intro_Func78(ushort j)  // 0x8BC434
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = v1;
        cinematicspr_instr_timer[v2] = kCinematicFunction_Intro_Func78_Tab0[v3];
        cinematicbg_arr7[v2] = (ushort)(kCinematicFunction_Intro_Func78_Tab1[v3] + reg_M7X - cinematic_var8);
        cinematicbg_arr8[v2] = (ushort)(kCinematicFunction_Intro_Func78_Tab2[v3] + reg_M7Y - cinematic_var10);
        cinematicbg_arr9[v2] = 2560;
    }

    public static void CinematicSprPreInstr_C489(ushort k)  // 0x8BC489
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Func77))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_nullsub_116);
        else
        {
            bool v1 = (--cinematic_var4 & 0x8000) != 0;
            if (cinematic_var4 == 0 || v1)
            {
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEC1, cinematic_var13);
                cinematic_var4 = 12;
                cinematic_var13 = (ushort)(cinematic_var13 + 1 & 7);
            }
        }
    }

    public static void CinematicFunction_Intro_Func80(ushort j)
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        int v3 = 2 * v1;
        cinematicbg_arr7[v2] = (ushort)(g_word_8BC4EB[v3] + reg_M7X - cinematic_var8);
        cinematicbg_arr8[v2] = (ushort)(g_word_8BC4EB[v3 + 1] + reg_M7Y - cinematic_var10);
        cinematicbg_arr9[v2] = 2560;
    }

    public static ushort CinematicSprInstr_SpawnCeresExplosions3(ushort k, ushort j)  // 0x8BC50C
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEC7, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEC7, 1);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEC7, 2);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEC7, 3);
        return j;
    }

    public static void CinematicFunction_Intro_Func81(ushort j)  // 0x8BC533
    {
        ushort v1 = cinematic_spawn_param;
        int v2 = j >> 1;
        cinematicspr_goto_timer[v2] = cinematic_spawn_param;
        cinematicspr_instr_timer[v2] = (ushort)kCinematicFunction_Intro_Func81_Tab0[v1];
        cinematicbg_arr7[v2] = (ushort)(kCinematicFunction_Intro_Func81_Tab1[v1] + reg_M7X - cinematic_var8);
        cinematicbg_arr8[v2] = (ushort)(kCinematicFunction_Intro_Func81_Tab2[v1] + reg_M7Y - cinematic_var10);
        cinematicbg_arr9[v2] = 2560;
    }

    public static void CinematicFunction_Intro_Func82(ushort k)  // 0x8BC582
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], 0xfffff000u);
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], 0x4000);
    }

    public static void CinematicFunction_Intro_Func83(ushort j)  // 0x8BC5A9
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = (ushort)(reg_M7X - cinematic_var8);
        cinematicbg_arr8[v1] = (ushort)(reg_M7Y - cinematic_var10);
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func77()  // 0x8BC5CA
    {
        reg_CGWSEL = 16;
        reg_CGADSUB = 55;
        cinematic_var8 += 2;
        cinematic_var5 = (byte)(cinematic_var5 - 1);
        if (Sign16(cinematic_var6 - 16))
        {
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func84);
            cinematic_var4 = Code(0x8BC609, 192);
        }
        else
            cinematic_var6 -= 16;
    }

    public static void CinematicFunction_Intro_Func84()  // 0x8BC610
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            screen_fade_delay = 1;
            screen_fade_counter = 1;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func85);
        }
    }

    public static void CinematicFunction_Intro_Func85()  // 0x8BC627
    {
        HandleFadeOut();
        if (reg_INIDISP == 0x80)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            if (game_state == kGameState_37_CeresGoesBoomWithSamus)
            {
                QueueMusic_Delayed8(0);
                hud_item_index = 0;
                samus_auto_cancel_hud_item_index = 0;
                samus_invincibility_timer = 0;
                samus_knockback_timer = 0;
                WaitUntilEndOfVblankAndClearHdma();
                DisableIrqInterrupts();
                fx_layer_blending_config_a = 0;
                next_gameplay_CGWSEL = 0;
                next_gameplay_CGADSUB = 0;
                reg_TM = 16;
                reg_TS = 0;
                reg_TMW = 0;
                reg_TSW = 0;
                reg_BGMODE = 9;
                game_options_screen_index = 0;
                menu_index = 0;
                for (int i = 254; i >= 0; i -= 2)
                    cinematicbg_arr7[(i >> 1) + 8] = 0;
                game_state = kGameState_25_SamusNoHealth;
            }
            else
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func86);
        }
    }

    private static readonly StartDmaCopy* unk_8BC6E4 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x18, a1 = new LongPtr { addr = 0x4300, bank = 0x7f }, das = 0x0300 }], 1, at: 0x8BC6E4);
    private static readonly StartDmaCopy* unk_8BC704 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x9000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BC704);
    private static readonly StartDmaCopy* unk_8BC724 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x5000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BC724);
    public static void CinematicFunction_Intro_Func86()  // 0x8BC699
    {
        SetupPpu_4_Mode1();
        for (int i = 656; i >= 0; i -= 2)
            *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
        DecompressToMem(0x978ADB, g_ram + 0x19000);
        DecompressToMem(0x96EC76, g_ram + 0x15000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0);
        SetupDmaTransfer(unk_8BC6E4);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x5C);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BC704);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BC724);
        WriteReg(MDMAEN, 2);
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x38);
        reg_M7X = 56;
        WriteRegWord(M7Y, 0x18);
        reg_M7Y = 24;
        cinematic_var8 = 0;
        cinematic_var10 = 0;
        cinematic_var5 = 0;
        cinematic_var6 = 256;
        DisableHdmaObjects();
        WaitUntilEndOfVblankAndClearHdma();
        ClearPaletteFXObjects();
        EnablePaletteFx();
        reg_MOSAIC = 129;
        SpawnPalfxObject(addr_kPalfx_E1A8);
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func87);
        EnableNMI();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
    }

    public static void CinematicFunction_Intro_Func87()  // 0x8BC79C
    {
        if ((cinematic_var12 & 3) == 0)
            reg_MOSAIC -= 16;
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func88);
        }
    }

    public static void CinematicFunction_Intro_Func88()  // 0x8BC7CA
    {
        if ((cinematic_var12 & 3) == 0)
        {
            reg_MOSAIC -= 16;
            if ((reg_MOSAIC & 0xF0) == 0)
            {
                reg_BGMODE = 7;
                reg_M7SEL = 0x80;
                reg_BG1SC = 0;
                reg_BG12NBA = 0;
                reg_TM = 17;
                cinematic_var8 = 128;
                cinematic_var10 = 0xff98;
                cinematic_var5 = 32;
                cinematic_var6 = 256;
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEA3, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEF7, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEFD, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF03, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCF09, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEAF, 0);
                cinematic_function = Low(Fn.nullsub_120);
            }
        }
    }

    public static void CinematicFunction_Intro_Func89(ushort j)  // 0x8BC83B
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 136;
        cinematicbg_arr8[v1] = 111;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func90(ushort k)  // 0x8BC84E
    {
        if (cinematic_function == Low(Fn.nullsub_124))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func91);
    }

    public static void CinematicFunction_Intro_Func91(ushort k)  // 0x8BC85D
    {
        int v1 = k >> 1;
        cinematicspr_goto_timer[v1] += 64;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)-((short)cinematicspr_goto_timer[v1] << 8));
        if (Sign16(cinematicbg_arr8[v1] + 128))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static void CinematicFunction_Intro_Func92(ushort j)  // 0x8BC897
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 127;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func93(ushort k)  // 0x8BC8AA
    {
        if (cinematic_function == Low(Fn.nullsub_124))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func94);
    }

    public static void CinematicFunction_Intro_Func94(ushort k)  // 0x8BC8B9
    {
        int v1 = k >> 1;
        cinematicspr_goto_timer[v1] += 32;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)-((short)cinematicspr_goto_timer[v1] << 8));
        if (Sign16(cinematicbg_arr8[v1] + 128))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func95);
        }
    }

    public static void CinematicFunction_Intro_Func96(ushort k)  // 0x8BC8F9
    {
        if (cinematic_function == Low(Fn.nullsub_124))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func97);
    }

    public static void CinematicFunction_Intro_Func97(ushort k)  // 0x8BC908
    {
        int v1 = k >> 1;
        cinematicspr_goto_timer[v1] += 32;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)-((short)cinematicspr_goto_timer[v1] << 8));
        if (Sign16(cinematicbg_arr8[v1] + 128))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BCE53;
        }
    }

    public static void CinematicFunction_Intro_Func98(ushort j)  // 0x8BC942
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 48;
        cinematicbg_arr8[v1] = 47;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func99(ushort j)  // 0x8BC956
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 208;
        cinematicbg_arr8[v1] = 47;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func100(ushort j)  // 0x8BC96A
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 48;
        cinematicbg_arr8[v1] = 207;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func101(ushort j)  // 0x8BC97E
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 208;
        cinematicbg_arr8[v1] = 207;
        cinematicbg_arr9[v1] = 2048;
    }

    public static void CinematicFunction_Intro_Func102(ushort j)  // 0x8BC992
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 186;
        cinematicbg_arr9[v1] = 0;
    }

    public static ushort CinematicSprInstr_C9A5(ushort k, ushort j)  // 0x8BC9A5
    {
        SpawnPalfxObject(addr_kPalfx_E1B0);
        return j;
    }

    public static ushort CinematicSprInstr_C9AF(ushort k, ushort j)  // 0x8BC9AF
    {
        if (japanese_text_flag != 0)
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BCEB5, japanese_text_flag);
        return j;
    }

    public static ushort CinematicSprInstr_C9BD(ushort k, ushort j)  // 0x8BC9BD
    {
        SpawnPalfxObject(addr_loc_8BE1B4);
        return j;
    }

    public static ushort CinematicSprInstr_C9C7(ushort k, ushort j)  // 0x8BC9C7
    {
        cinematic_var8 = 62;
        cinematic_var10 = 0xff90;
        cinematic_var5 = 32;
        cinematic_var6 = 16;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func105);
        return j;
    }

    public static void CinematicFunction_Intro_Func104(ushort j)  // 0x8BC9E6
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 204;
        cinematicbg_arr9[v1] = 0;
    }

    public static void CinematicFunction_Intro_Func105()  // 0x8BC9F9
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 0x2000);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0xffff8000u);
        if (Sign16(cinematic_var6 - 1152))
            cinematic_var6 += 4;
        else
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func106);
    }

    public static void CinematicFunction_Intro_Func106()  // 0x8BCA36
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 0x2000);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0xffff8000u);
        if (Sign16(cinematic_var8 + 128))
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func107);
        else
        {
            cinematic_var6 += 16;
            if (cinematic_var5 != 224)
                cinematic_var5 = (byte)(cinematic_var5 - 1);
        }
    }

    public static void CinematicFunction_Intro_Func107()  // 0x8BCA85
    {
        AddToHiLo(Ptr(ref cinematic_var10), Ptr(ref cinematic_var9), 0x2000);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), 0x2000);
        if (Sign16(cinematic_var6 - 0x2000))
            cinematic_var6 += 32;
        else
        {
            reg_TM = 16;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func108);
            cinematic_var4 = 64;
        }
    }

    public static void CinematicFunction_Intro_Func108()  // 0x8BCAD0
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
            cinematic_function = Low(Fn.nullsub_124);
    }

    public static void CinematicFunction_Intro_Func95()  // 0x8BCADF
    {
        reg_INIDISP = 0x80;
        for (int i = 656; i >= 0; i -= 2)
            *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)i) = 0;
        game_state = kGameState_6_LoadingGameData;
        samus_health = samus_max_health;
    }

    public static byte GameState_39_EndingAndCredits_()  // 0x8BD443
    {
        CallCinematicFunction((uint)(cinematic_function | 0x8B0000));
        if ((cinematic_var11 & 0x8000) == 0)
            ++cinematic_var11;
        ++cinematic_var12;
        HandleCinematicSprites();
        MaybeHandleCinematicBgObjects();
        CreditsObject_Process();
        PaletteFxHandler();
        DrawCinematicSpriteObjects_Ending();
        CinematicFunction_Intro_Func149();
        HandleMode7TransformationMatrix();
        return 0;
    }

    public static void MaybeHandleCinematicBgObjects()  // 0x8BD474
    {
        if (!Sign16(cinematic_function + 0x1AFC))
            HandleCinematicBgObjects();
    }

    private static readonly StartDmaCopy* unk_8BD4FC = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x8000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BD4FC);
    private static readonly StartDmaCopy* unk_8BD51C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x8000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BD51C);
    private static readonly StartDmaCopy* unk_8BD53C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x4000, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BD53C);
    private static readonly StartDmaCopy* unk_8BD55C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BD55C);
    public static void CinematicFunctionEscapeFromCebes()  // 0x8BD480
    {
        short j;
        cur_irq_handler = 0;
        irqhandler_next_handler = 0;
        SetupPpu_5_Mode7();
        for (j = 656; j >= 0; j -= 2)
            *(ushort*)((byte*)Ptr(ref cinematic_var5) + (ushort)j) = 0;
        ushort v2 = 0;
        do
        {
            palette_buffer[v2 >> 1] = kPalettes_Intro3[v2 >> 1];
            v2 += 2;
        }
        while ((short)(v2 - 512) < 0);
        DecompressToMem(0x98bcd6, g_ram + 0x10000);
        DecompressToMem(0x99a56f, g_ram + 0x14000);
        DecompressToMem(0x99d17e, g_ram + 0x18000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD4FC);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x20);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD51C);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD53C);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD55C);
        WriteReg(MDMAEN, 2);
        DecompressToMem(0x988304, g_ram + 0x18000);
        DecompressToMem(0x95a82f, g_ram + 0x10000);
        DecompressToMem(0x96fe69, g_ram + 0x14000);
        ushort v3 = 768;
        do
        {
            *(ushort*)(&g_ram[0x14000] + v3) = 0x8c8c;
            v3 += 2;
        }
        while ((short)(v3 - 0x4000) < 0);
        DecompressToMem(0x98b5c1, g_ram + 0x1e000);
        DecompressToMem(0x98b857, g_ram + 0x1e800);
        DecompressToMem(0x98baed, g_ram + 0x1f000);
        DecompressToMem(0x98bccd, g_ram + 0x1f800);
        DecompressToMem(0x97e7de, g_ram + 0xa000);
        DecompressToMem(0x99d65b, g_ram + 0x2000);
        DecompressToMem(0x99d932, g_ram + 0x6000);
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x80);
        reg_M7X = 128;
        WriteRegWord(M7Y, 0x80);
        reg_M7Y = 128;
        cinematic_var5 = 32;
        cinematic_var6 = 64;
        cinematic_var8 = 0;
        cinematic_var10 = 0;
        door_def_ptr = 0;
        layer1_x_pos = 0;
        layer1_y_pos = 0;
        ClearPaletteFXObjects();
        EnablePaletteFx();
        EnableNMI();
        eproj_pre_instr[1] = 0;
        reg_TM = 17;
        reg_TS = 1;
        reg_CGWSEL = 2;
        reg_CGADSUB = 17;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEEB, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEF1, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEEB, 1);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEF1, 1);
        screen_fade_delay = 0;
        screen_fade_counter = 2;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func109);
        QueueMusic_Delayed8(0);
        QueueMusic_Delayed8(0xFF33);
        QueueMusic_DelayedY(5, 0xE);
    }

    public static void CinematicFunction_Intro_Func109()  // 0x8BD6D7
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            SpawnPalfxObject(addr_kPalfx_E1D8);
            SpawnPalfxObject(addr_kPalfx_E1DC);
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func110);
        }
    }

    public static void CinematicFunction_Intro_Func110()  // 0x8BD6F2
    {
        CinematicFunction_Intro_Func111();
        if ((AdvanceFastScreenFadeIn() & 1) != 0)
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func111);
    }

    public static void CinematicFunction_Intro_Func111()  // 0x8BD701
    {
        if ((cinematic_var12 & 1) == 0)
            cinematic_var5 = (byte)(cinematic_var5 - 1);
        cinematic_var6 += 2;
        if (!Sign16(cinematic_var6 - 384))
            if ((AdvanceFastScreenFadeOut() & 1) != 0)
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func112);
    }

    private static readonly StartDmaCopy* unk_8BD746 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x2000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD746);
    private static readonly StartDmaCopy* unk_8BD766 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x2000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD766);
    private static readonly StartDmaCopy* unk_8BD79B = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x2000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD79B);
    public static void CinematicFunction_Intro_Func112()  // 0x8BD731
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD746);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x20);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD766);
        WriteReg(MDMAEN, 2);
        DecompressToMem(0x98ED4F, g_ram + 0x2000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD79B);
        WriteReg(MDMAEN, 2);
        ClearPaletteFXObjects();
        ClearCinematicSprites();
        SpawnPalfxObject(addr_kPalfx_E1E0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEED3, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEED9, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEDF, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEE5, 0);
        cinematic_var5 = 32;
        cinematic_var6 = 64;
        cinematic_var8 = 0;
        cinematic_var10 = 0;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func113);
    }

    public static void CinematicFunction_Intro_Func114()  // 0x8BD807
    {
        if ((cinematic_var12 & 1) == 0)
            cinematic_var5 = (byte)(cinematic_var5 - 1);
        cinematic_var6 += 3;
        if (!Sign16(cinematic_var6 - 384))
            if ((AdvanceFastScreenFadeOut() & 1) != 0)
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func115);
    }

    public static void CinematicFunction_Intro_Func113()  // 0x8BD7F8
    {
        CinematicFunction_Intro_Func114();
        if ((AdvanceFastScreenFadeIn() & 1) != 0)
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func114);
    }

    private static readonly StartDmaCopy* unk_8BD84C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x6000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD84C);
    private static readonly StartDmaCopy* unk_8BD86C = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x6000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD86C);
    private static readonly StartDmaCopy* unk_8BD8A1 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 0, bbad = 0x19, a1 = new LongPtr { addr = 0x6000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BD8A1);
    private static readonly StartDmaCopy* unk_8BD8C1 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x8000, bank = 0x7f }, das = 0x6000 }], 1, at: 0x8BD8C1);
    private static readonly StartDmaCopy* unk_8BD8E1 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BD8E1);
    private static readonly StartDmaCopy* unk_8BD901 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe800, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BD901);
    private static readonly StartDmaCopy* unk_8BD921 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xf000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BD921);
    private static readonly StartDmaCopy* unk_8BD941 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xf800, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BD941);
    private static readonly StartDmaCopy* unk_8BD961 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xa000, bank = 0x7e }, das = 0x1000 }], 1, at: 0x8BD961);
    public static void CinematicFunction_Intro_Func115()  // 0x8BD837
    {
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD84C);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x20);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD86C);
        WriteReg(MDMAEN, 2);
        DecompressToMem(0x999101, g_ram + 0x6000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD8A1);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x40);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD8C1);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x70);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD8E1);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x74);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD901);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x78);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD921);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x7C);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD941);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x50);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BD961);
        WriteReg(MDMAEN, 2);
        reg_OBSEL = 2;
        ClearPaletteFXObjects();
        ClearCinematicSprites();
        ushort v0 = 256;
        do
        {
            int v1 = v0 >> 1;
            ushort v2 = kPalettes_Intro6[v1];
            palette_buffer[v1] = v2;
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEE9D, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEAF, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEA3, 0);
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEA9, 0);
        cinematic_var5 = 0;
        cinematic_var6 = 64;
        reg_M7A = 256;
        reg_M7B = 0;
        reg_M7C = 0;
        reg_M7D = 256;
        reg_M7X = 128;
        reg_M7Y = 128;
        cinematic_var8 = 0;
        cinematic_var10 = 0;
        reg_TM = 1;
        reg_TS = 16;
        reg_CGWSEL = 2;
        reg_CGADSUB = 33;
        CopyPalettesToFadingPalettes();
        DecomposePaletteDataForFading();
        ClearYColorsFromIndexX(0x1A0, 0x10);
        ClearYColorsFromIndexX(0x1E0, 0x10);
        ComposeFadingPalettes();
        cinematic_var4 = 63;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func116);
    }

    public static void CinematicFunction_Intro_Func116()  // 0x8BDA02
    {
        CinematicFunction_Intro_Func117();
        if ((AdvanceFastScreenFadeIn() & 1) != 0)
        {
            screen_fade_delay = 2;
            screen_fade_counter = 2;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func117);
        }
    }

    public static void CinematicFunction_Intro_Func117()  // 0x8BDA1A
    {
        cinematic_var6 += 4;
        if ((cinematic_var4 & 1) == 0)
        {
            FadeOutYColorsFromIndexX(0xE0, 0x10);
            FadeInYColorsFromIndexX(0x1A0, 0x10);
            FadeInYColorsFromIndexX(0x1E0, 0x10);
            ComposeFadingPalettes();
        }
        if ((--cinematic_var4 & 0x8000) != 0)
        {
            ushort v0 = 0;
            do
            {
                palette_buffer[v0 >> 1] = kPalettes_Intro6[v0 >> 1];
                v0 += 2;
            }
            while ((short)(v0 - 256) < 0);
            reg_M7SEL = 0;
            reg_BG1SC = 112;
            reg_BG2SC = 120;
            reg_BG3SC = 0;
            reg_BG4SC = 0;
            reg_BG12NBA = 68;
            reg_BG34NBA = 0;
            reg_TM = 16;
            reg_TS = 0;
            reg_TMW = 0;
            reg_TSW = 0;
            next_gameplay_CGWSEL = 0;
            next_gameplay_CGADSUB = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            WriteReg(COLDATA, 0xE0);
            reg_COLDATA[0] = 32;
            reg_COLDATA[1] = 64;
            reg_COLDATA[2] = 0x80;
            reg_MOSAIC = 0;
            cinematic_var7 = 0;
            cinematic_var8 = 0;
            cinematic_var9 = 0;
            cinematic_var10 = 0;
            g_word_7E1999 = 0;
            g_word_7E199B = 0;
            g_word_7E199D = 0;
            g_word_7E199F = 0;
            fx_layer_blending_config_a = 0;
            reg_BG2HOFS = 0;
            reg_BG2VOFS = 0;
            screen_fade_delay = 0;
            screen_fade_counter = 2;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func118);
            cinematic_var4 = 0;
        }
    }

    public static void CinematicFunction_Intro_Func118()
    {
        uint v2;
        ushort v0 = cinematic_var4;
        ushort v1 = mode7_vram_write_queue_tail;
        v2 = mode7_vram_write_queue_tail;
        if (Sign16(cinematic_var4 - 8))
        {
            *(ushort*)(&mode7_write_queue[0].field_0 + mode7_vram_write_queue_tail) = 192;
            int v3 = v0;
            *(ushort*)((byte*)&mode7_write_queue[0].field_1 + v2) = kCinematicFunction_Intro_Func118_Tab0[v3];
            *(ushort*)&mode7_write_queue[0].gap3[v1] = 127;
            *(ushort*)&mode7_write_queue[0].gap3[v1 + 1] = 2048;
            *(ushort*)&mode7_write_queue[0].gap3[v1 + 3] = kCinematicFunction_Intro_Func118_Tab1[v3];
            *(ushort*)((byte*)&mode7_write_queue[1].field_1 + v1) = 128;
        }
        else
        {
            *(ushort*)(&mode7_write_queue[0].field_0 + mode7_vram_write_queue_tail) = 128;
            int v4 = v0;
            *(ushort*)((byte*)&mode7_write_queue[0].field_1 + v2) = kCinematicFunction_Intro_Func118_Tab0[v4];
            *(ushort*)&mode7_write_queue[0].gap3[v1] = 127;
            *(ushort*)&mode7_write_queue[0].gap3[v1 + 1] = 2048;
            *(ushort*)&mode7_write_queue[0].gap3[v1 + 3] = kCinematicFunction_Intro_Func118_Tab1[v4];
            *(ushort*)((byte*)&mode7_write_queue[1].field_1 + v1) = 0;
        }
        mode7_vram_write_queue_tail = (ushort)(v1 + 9);
        if (!Sign16(++cinematic_var4 - 16))
        {
            reg_BGMODE = 1;
            cinematic_var4 = 0;
            cinematic_function = Low(Fn.nullsub_125);
        }
    }

    public static void CinematicFunction_Intro_Func119()  // 0x8BDB9E
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8(0xFF3C);
            QueueMusic_DelayedY(5, 0xE);
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func120);
        }
    }

    public static void CinematicFunction_Intro_Func120()  // 0x8BDBC4
    {
        if ((HasQueuedMusic() & 1) == 0)
        {
            reg_BGMODE = 7;
            reg_M7SEL = 0x80;
            reg_TM = 17;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 48;
            reg_COLDATA[0] = 63;
            reg_COLDATA[1] = 95;
            reg_COLDATA[2] = 159;
            reg_BG1SC = 0;
            reg_BG12NBA = 0;
            palette_buffer[0] = 0;
            palette_buffer[16] = 0;
            palette_buffer[128] = 0;
            SpawnPalfxObject(addr_kPalfx_E1D4);
            SpawnPalfxObject(addr_kPalfx_E1E4);
            reg_M7X = 56;
            reg_M7Y = 24;
            cinematic_var8 = 0xffb8;
            cinematic_var10 = 0xff98;
            cinematic_var6 = 3072;
            cinematic_var5 = 0xff90;
            cinematic_var4 = 1;
            cinematic_var13 = 192;
            cinematic_var14 = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func121);
        }
    }

    public static void CinematicFunction_Intro_Func122()  // 0x8BDC4C
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            if (Sign8(--reg_COLDATA[0] - 32))
                reg_COLDATA[0] = 32;
            if (Sign8(--reg_COLDATA[1] - 64))
                reg_COLDATA[1] = 64;
            if (Sign8(--reg_COLDATA[2] + 0x80))
                reg_COLDATA[2] = 0x80;
            if (reg_COLDATA[0] == 32 && reg_COLDATA[1] == 64 && reg_COLDATA[2] == 0x80)
            {
                reg_CGWSEL = 0;
                reg_CGADSUB = 0;
            }
            cinematic_var4 = 8;
        }
    }

    public static void CinematicFunction_Intro_Func121()
    {
        if (cinematic_var13 != 0)
            --cinematic_var13;
        else
            CinematicFunction_Intro_Func122();
        cinematic_var5 = (byte)(cinematic_var5 - 4);
        int v0 = 2 * cinematic_var14;
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)kCinematicFunction_Intro_Func121_Tab0[v0] << 16 | kCinematicFunction_Intro_Func121_Tab0[v0 + 1]);
        cinematic_var14 = (ushort)(cinematic_var14 + 1 & 0xF);
        cinematic_var6 -= 8;
        if (Sign16(cinematic_var6 - 1456))
        {
            cinematic_var13 = 1;
            cinematic_var14 = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func123);
        }
    }

    public static void CinematicFunction_Intro_Func123()  // 0x8BDD42
    {
        CinematicFunction_Intro_Func122();
        if (cinematic_var5 != 224)
            cinematic_var5 = (byte)(cinematic_var5 - 1);
        int v0 = 2 * cinematic_var14;
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)kCinematicFunction_Intro_Func123_Tab0[v0] << 16 | kCinematicFunction_Intro_Func123_Tab0[v0 + 1]);
        cinematic_var14 = (ushort)(cinematic_var14 + 1 & 7);
        cinematic_var6 -= 2;
        if (Sign16(cinematic_var6 - 1184))
        {
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func124);
            cinematic_var14 = 0x8000;
            cinematic_var13 = 0;
            if (CheckEventHappened(0xF) != 0)
                SpawnCinematicSpriteObjectToR18(0xEF21, 4);
        }
    }

    public static void CinematicFunction_Intro_Func124()  // 0x8BDDCD
    {
        CinematicFunction_Intro_Func122();
        AddToHiLo(Ptr(ref cinematic_var13), Ptr(ref cinematic_var14), 0xffffff00u);
        AddToHiLo(Ptr(ref cinematic_var8), Ptr(ref cinematic_var7), (uint)cinematic_var13 << 16 | cinematic_var14);
        if (Sign16(cinematic_var6 - 384) && (cinematic_var12 & 3) == 0 && cinematic_var5 != 16)
            cinematic_var5 = (byte)(cinematic_var5 + 2);
        if (Sign16(cinematic_var6 - 32))
        {
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEC7, cinematic_var6);
            cinematic_function = Low(Fn.nullsub_126);
            for (int i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 80] = g_word_8BDE43[i >> 1];
        }
        else
            cinematic_var6 -= 4;
    }

    public static void CinematicFunction_Intro_Func125()  // 0x8BDE64
    {
        screen_fade_counter = 1;
        if ((AdvanceFastScreenFadeOut() & 1) != 0)
        {
            EnableNMI();
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func126);
        }
    }

    private static readonly StartDmaCopy* unk_8BDF39 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe800, bank = 0x7f }, das = 0x0100 }], 1, at: 0x8BDF39);
    private static readonly StartDmaCopy* unk_8BDF59 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xf000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BDF59);
    private static readonly StartDmaCopy* unk_8BDF79 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xc000, bank = 0x7f }, das = 0x1000 }], 1, at: 0x8BDF79);
    private static readonly StartDmaCopy* unk_8BDF99 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x6000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BDF99);
    private static readonly StartDmaCopy* unk_8BDFB9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x2000 }], 1, at: 0x8BDFB9);
    private static readonly StartDmaCopy* unk_8BDFD9 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0xe000, bank = 0x7f }, das = 0x0800 }], 1, at: 0x8BDFD9);
    private static readonly StartDmaCopy* unk_8BE027 = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x2000, bank = 0x7e }, das = 0x4000 }], 1, at: 0x8BE027);
    private static readonly StartDmaCopy* unk_8BE04B = Table<StartDmaCopy>([new StartDmaCopy { chan = 1, dmap = 1, bbad = 0x18, a1 = new LongPtr { addr = 0x0, bank = 0x7f }, das = 0x4000 }], 1, at: 0x8BE04B);
    public static void CinematicFunction_Intro_Func126()  // 0x8BDE80
    {
        SetupPpu_7_Mode1();
        ClearCinematicSprites();
        ClearPaletteFXObjects();
        ushort v0 = 0;
        do
        {
            palette_buffer[v0 >> 1] = kPalettes_Intro5[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 256) < 0);
        DecompressToMem(0x979803, g_ram + 0x10000);
        DecompressToMem(0x97B957, g_ram + 0x2000);
        DecompressToMem(0x97D7FC, g_ram + 0x6000);
        DecompressToMem(0x97E7DE, g_ram + 0x1c000);
        DecompressToMem(0x9796F4, g_ram + 0x1e000);
        DecompressToMem(0x97F987, g_ram + 0x14000);
        DecompressToMem(0x99DA9F, g_ram + 0x1e800);
        DecompressToMem(0x99DAB1, g_ram + 0x1f000);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x20);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDF39);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x24);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDF59);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x40);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDF79);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x60);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDF99);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x50);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDFB9);
        WriteReg(MDMAEN, 2);
        WriteReg(VMADDL, 0);
        WriteReg(VMADDH, 0x4C);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(unk_8BDFD9);
        WriteReg(MDMAEN, 2);
        DecompressToMem(0x99E089, g_ram + 0x6000);
        DecompressToMem(0x99ECC4, g_ram + 0x8000);
        if (Sign16(game_time_hours - 3))
        {
            WriteReg(VMADDL, 0);
            WriteReg(VMADDH, 0);
            WriteReg(VMAIN, 0x80);
            SetupDmaTransfer(unk_8BE027);
            WriteReg(MDMAEN, 2);
        }
        else
        {
            WriteReg(VMADDL, 0);
            WriteReg(VMADDH, 0);
            WriteReg(VMAIN, 0x80);
            SetupDmaTransfer(unk_8BE04B);
            WriteReg(MDMAEN, 2);
        }
        WriteRegWord(M7A, 0x100);
        reg_M7A = 256;
        WriteRegWord(M7B, 0);
        reg_M7B = 0;
        WriteRegWord(M7C, 0);
        reg_M7C = 0;
        WriteRegWord(M7D, 0x100);
        reg_M7D = 256;
        WriteRegWord(M7X, 0x68);
        reg_M7X = 104;
        WriteRegWord(M7Y, 0x70);
        reg_M7Y = 112;
        cinematic_var8 = 0xfff8;
        cinematic_var10 = 0xffe8;
        cinematic_var5 = 0;
        cinematic_var6 = 2304;
        EnableNMI();
        reg_INIDISP = 15;
        layer1_x_pos = 0;
        layer1_y_pos = 0;
        EnableHdmaObjects();
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 0;
        CinematicFunction_Intro_Func127();
        DecompressToMem(0x97EEFF, g_ram + 0x10000);
        ClearCinematicBgObjects(0x7F);
        CinematicFunction_Intro_Func128(0x7F);
        EnableTextGlowObjects_();
        screen_fade_delay = 3;
        screen_fade_counter = 3;
        CreditsObject_Init(addr_stru_8BF6F8);
        cinematic_function = Low(Fn.nullsub_125);
    }

    public static void CinematicFunction_Intro_Func129()  // 0x8BE0F4
    {
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func130);
            cinematic_var4 = 120;
            reg_TM = 16;
        }
    }

    public static void CinematicFunction_Intro_Func130()  // 0x8BE110
    {
        HandleFadeIn();
        if (reg_INIDISP == 15)
        {
            reg_TM = 2;
            reg_TS = 16;
            reg_CGWSEL = 2;
            reg_CGADSUB = 34;
            screen_fade_delay = 0;
            screen_fade_counter = 0;
            CopyPalettesToFadingPalettes();
            DecomposePaletteDataForFading();
            ClearYColorsFromIndexX(0x40, 0x10);
            ComposeFadingPalettes();
            cinematic_var4 = 32;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func131);
        }
    }

    public static void CinematicFunction_Intro_Func131()  // 0x8BE158
    {
        FadeInYColorsFromIndexX(0x40, 0x10);
        ComposeFadingPalettes();
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            reg_TM = 18;
            reg_TS = 4;
            reg_CGWSEL = 2;
            reg_CGADSUB = 2;
            cinematic_var4 = 180;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func132);
            CinematicFunction_Intro_Func133();
        }
    }

    public static void CinematicFunction_Intro_Func132()  // 0x8BE190
    {
        reg_BG3VOFS += 2;
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            ushort v1 = 0;
            do
            {
                ram3000.pause_menu_map_tilemap[v1 + 288] = g_word_8CDC9B[v1];
                ++v1;
            }
            while ((short)(v1 * 2 - 576) < 0);
            CinematicUpdateSomeBg();
            reg_TM = 1;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            cinematic_var4 = 180;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func134);
            g_word_7E0D9C = 0;
        }
    }

    public static void CinematicFunction_Intro_Func134()  // 0x8BE1D2
    {
        if (--cinematic_var4 == 0)
        {
            cinematic_var4 = 127;
            if (Sign16(game_time_hours - Code(0x8BE1E3, 3)))
            {
                CopyPalettesToFadingPalettes();
                DecomposePaletteDataForFading();
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF27, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF2D, 0);
            }
            else
            {
                if (!Sign16(game_time_hours - Code(0x8BE1E8, 10)))
                {
                    SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF4B, 0);
                    SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF45, 0);
                    cinematic_function = Low(Fn.CinematicFunction_Intro_Func135);
                    reg_TM = 16;
                    reg_TS = 0;
                    reg_CGWSEL = 0;
                    reg_CGADSUB = 0;
                    return;
                }
                CopyPalettesToFadingPalettes();
                DecomposePaletteDataForFading();
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF51, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF45, 0);
                ClearYColorsFromIndexX(0x1C0, 0x10);
            }
            ClearYColorsFromIndexX(0x1A0, 0x10);
            ComposeFadingPalettes();
            reg_TM = 2;
            reg_TS = 16;
            reg_CGWSEL = 2;
            reg_CGADSUB = 34;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func136);
        }
    }

    public static void CinematicFunction_Intro_Func136()  // 0x8BE265
    {
        if ((cinematic_var4 & 3) != 0)
            CinematicFunction_Intro_Func135();
        else
        {
            FadeOutYColorsFromIndexX(0x40, 0x10);
            if (!Sign16(game_time_hours - Code(0x8BE279, 3)))
                FadeInYColorsFromIndexX(0x1C0, 0x10);
            FadeInYColorsFromIndexX(0x1A0, 0x10);
            ComposeFadingPalettes();
            CinematicFunction_Intro_Func135();
        }
    }

    public static void CinematicFunction_Intro_Func135()  // 0x8BE293
    {
        if (Sign16(--cinematic_var4 - 65))
        {
            for (int i = 574; i >= 0; i -= 2)
                *(ushort*)((byte*)&ram3000.pause_menu_map_tilemap[288] + (ushort)i) = 127;
            ushort v1 = 0;
            do
            {
                ram3000.pause_menu_map_tilemap[v1 + 384] = g_word_8CDEDB[v1];
                ++v1;
            }
            while ((short)(v1 * 2 - 128) < 0);
            CinematicUpdateSomeBg();
            reg_TM = 1;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            cinematic_var13 = 180;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func137);
        }
    }

    public static void CinematicFunction_Intro_Func137()  // 0x8BE2DD
    {
        bool v0 = (--cinematic_var13 & 0x8000) != 0;
        if (cinematic_var13 == 0 || v0)
            if (Sign16(game_time_hours - Code(0x8BE2E7, 3)) || Sign16(game_time_hours - Code(0x8BE2EC, 10)))
            {
                reg_TM = 2;
                reg_TS = 16;
                reg_CGWSEL = 2;
                reg_CGADSUB = 34;
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func138);
            }
            else
                cinematic_function = Low(Fn.CinematicFunction_Intro_Func145);
    }

    public static void CinematicFunction_Intro_Func138()  // 0x8BE314
    {
        if ((cinematic_var4 & 3) != 0)
            CinematicFunction_Intro_Func145();
        else
        {
            FadeOutYColorsFromIndexX(0x40, 0x10);
            if (!Sign16(game_time_hours - Code(0x8BE328, 3)))
                FadeInYColorsFromIndexX(0x1C0, 0x10);
            FadeInYColorsFromIndexX(0x1A0, 0x10);
            ComposeFadingPalettes();
            CinematicFunction_Intro_Func145();
        }
    }

    public static void CinematicFunction_Intro_Func145()  // 0x8BE342
    {
        if ((--cinematic_var4 & 0x8000) != 0)
        {
            reg_TM = 16;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 0;
            reg_BGMODE = 7;
            reg_M7SEL = 0x80;
            reg_BG1SC = 0;
            reg_BG12NBA = 0;
            cinematic_function = Low(Fn.nullsub_125);
            cinematic_var14 = 0;
            if (Sign16(game_time_hours - Code(0x8BE36F, 3)))
            {
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF33, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF39, 0);
            }
            else
            {
                if (Sign16(game_time_hours - Code(0x8BE374, 10)))
                    SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF69, 0);
                else
                    SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF63, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF5D, 0);
                SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF57, 0);
            }
        }
    }

    public static void CinematicFunction_Intro_Func140()  // 0x8BE409
    {
        if (cinematic_var17 != 0)
        {
            --cinematic_var17;
            FadeOutYColorsFromIndexX(0x1E0, 0x10);
            ComposeFadingPalettes();
        }
    }

    public static void CinematicFunction_Intro_Func139()  // 0x8BE3AE
    {
        if (cinematic_var14 != 0)
        {
            --cinematic_var14;
            FadeOutYColorsFromIndexX(0x180, 0x10);
            if (cinematic_var4 != 0)
                ComposeFadingPalettes();
        }
        if (cinematic_var4 != 0)
            --cinematic_var4;
        else
            CinematicFunction_Intro_Func140();
        cinematic_var5 = (byte)(cinematic_var5 - 8);
        cinematic_var6 -= 64;
        if (Sign16(cinematic_var6 - 24))
        {
            cinematic_var6 = 24;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func141);
            cinematic_var4 = 180;
            cinematic_var14 = 0;
        }
    }

    public static void CinematicFunction_Intro_Func142()  // 0x8BE41F
    {
        if (cinematic_var17 == 0)
            if (Sign16(cinematic_var14 - 6))
            {
                ushort v0 = (ushort)(4 * cinematic_var14);
                ushort v1 = vram_write_queue_tail;
                int v2 = 8 * cinematic_var14 >> 1;
                gVramWriteEntry(vram_write_queue_tail)->size = kCinematicFunction_Intro_Func142_Tab0[v2];
                v1 += 2;
                gVramWriteEntry(v1)->size = kCinematicFunction_Intro_Func142_Tab0[v2 + 1];
                v1 += 2;
                Lo(ref gVramWriteEntry(v1++)->size) = (byte)kCinematicFunction_Intro_Func142_Tab0[v0 + 2];
                gVramWriteEntry(v1)->size = kCinematicFunction_Intro_Func142_Tab0[v2 + 3];
                vram_write_queue_tail = (ushort)(v1 + 2);
                ++cinematic_var14;
            }
    }

    public static void CinematicFunction_Intro_Func141()  // 0x8BE48A
    {
        CinematicFunction_Intro_Func140();
        CinematicFunction_Intro_Func142();
        if (--cinematic_var4 == 0)
        {
            reg_BGMODE = 1;
            reg_TM = 17;
            reg_TS = 0;
            reg_CGWSEL = 0;
            reg_CGADSUB = 49;
            reg_COLDATA[0] = 63;
            reg_COLDATA[1] = 95;
            reg_COLDATA[2] = 159;
            reg_M7SEL = 0;
            reg_BG1SC = 78;
            reg_BG12NBA = 84;
            ushort v0 = 384;
            do
            {
                palette_buffer[v0 >> 1] = kPalettes_Intro4[v0 >> 1];
                v0 += 2;
            }
            while ((short)(v0 - 416) < 0);
            cinematic_var8 = 0;
            cinematic_var10 = 0;
            cinematic_function = Low(Fn.CinematicFunction_Intro_Func143);
            cinematic_var4 = 32;
            EnableCinematicBgObjects();
            EnableCinematicBgTilemapUpdates();
            cinematicbg_var3 = 19456;
            for (int i = 126; i >= 0; i -= 2)
                *(ushort*)((byte*)&ram3000.pause_menu_map_tilemap[384] + (ushort)i) = 127;
            CinematicUpdateSomeBg();
        }
    }

    public static void CinematicFunction_Intro_Func143()  // 0x8BE504
    {
        ushort j;
        if (Sign8(--reg_COLDATA[0] - 32))
            reg_COLDATA[0] = 32;
        if (Sign8(--reg_COLDATA[1] - 64))
            reg_COLDATA[1] = 64;
        if (Sign8(--reg_COLDATA[2] + 0x80))
            reg_COLDATA[2] = 0x80;
        bool v0 = (--cinematic_var4 & 0x8000) != 0;
        if (cinematic_var4 == 0 || v0)
        {
            cinematic_function = Low(Fn.nullsub_127);
            cinematicbg_var3 = 20480;
            CinematicUpdateSomeBg();
            layer1_x_pos = 256;
            layer1_y_pos = 256;
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF81, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF87, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF8D, 0);
            SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF93, 0);
            for (int i = 30; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 16] = 0;
            for (j = 30; (j & 0x8000) == 0; j -= 2)
                palette_buffer[(j >> 1) + 240] = g_word_8CEFE9[j >> 1];
        }
    }

    public static void CinematicFunction_Intro_Func144()  // 0x8BE58A
    {
        ushort j;
        int v0 = (ushort)(4 * cinematic_var4) >> 1;
        ushort v5 = kCinematicFunction_Intro_Func144_Tab0[v0 + 1];
        ushort v1 = kCinematicFunction_Intro_Func144_Tab0[v0];
        for (int i = 30; i >= 0; i -= 2)
        {
            palette_buffer[(i >> 1) + 16] = *(ushort*)RomPtr(0x8C, v1);
            v1 -= 2;
        }
        ushort v3 = v5;
        for (j = 30; (j & 0x8000) == 0; j -= 2)
        {
            palette_buffer[(j >> 1) + 240] = *(ushort*)RomPtr(0x8C, v3);
            v3 -= 2;
        }
        if (!Sign16(++cinematic_var4 - 16))
        {
            cinematic_function = Low(Fn.nullsub_127);
            ClearCinematicSprites();
            SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BF74E, 0x4C00);
        }
    }

    public static ushort CalcItemPercentageCount(ushort k, ushort instrp)  // 0x8BE627
    {
        ushort j = 0;
        ushort v0 = 0;
        ushort r18 = 0;
        ushort* v1 = null;
        int i = 0;
        ushort RegWord = 0;
        ushort r22 = 0;
        ushort r20 = 0;
        int v5 = 0;
        ushort v6 = 0;
        int v7 = 0;
        int v8 = 0;
        v0 = 4;
        r18 = 0;
        do
        {
            v1 = (ushort*)RomPtr_RAM(g_off_8BE70D[v0]);
            r18 += SnesDivide(*v1, (byte)g_word_8BE717[v0]);
            --v0;
        }
        while ((v0 & 0x8000) == 0);
        for (i = 20; i >= 0; i -= 2)
            if ((g_word_8BE721[i >> 1] & collected_items) != 0)
                ++r18;
        for (j = 8; (j & 0x8000) == 0; j -= 2)
            if ((g_word_8BE737[j >> 1] & collected_beams) != 0)
                ++r18;
        RegWord = (ushort)(r18 / 10);
        r22 = (ushort)(r18 % 10);
        r18 = (ushort)(RegWord / 10);
        r20 = (ushort)(RegWord % 10);
        if (r18 != 0)
        {
            v5 = (ushort)(4 * r18) >> 1;
            ram3000.pause_menu_map_tilemap[462] = g_word_8BE741[v5];
            ram3000.pause_menu_map_tilemap[494] = g_word_8BE741[v5 + 1];
        }
        v6 = r20;
        if (r20 != 0)
            goto LABEL_16;
        if (r18 == 0)
            goto end_1;
        v6 = r20;
        LABEL_16:
        ;
        v7 = (ushort)(4 * v6) >> 1;
        ram3000.pause_menu_map_tilemap[463] = g_word_8BE741[v7];
        ram3000.pause_menu_map_tilemap[495] = g_word_8BE741[v7 + 1];
        end_1:
        ;
        v8 = (ushort)(4 * r22) >> 1;
        ram3000.pause_menu_map_tilemap[464] = g_word_8BE741[v8];
        ram3000.pause_menu_map_tilemap[496] = g_word_8BE741[v8 + 1];
        ram3000.pause_menu_map_tilemap[465] = 14442;
        ram3000.pause_menu_map_tilemap[497] = 14458;
        return instrp;
    }

    public static ushort CinematicFunction_Intro_Func146(ushort k, ushort j)  // 0x8BE769
    {
        if (japanese_text_flag != 0)
            for (int i = 63; i >= 0; --i)
                ram3000.pause_menu_map_tilemap[i + 736] = g_word_8CDF5B[i];
        return j;
    }

    public static ushort CinematicFunction_Intro_Func147(ushort k, ushort j)  // 0x8BE780
    {
        for (int i = 126; i >= 0; i -= 2)
            *(ushort*)((byte*)&ram3000.pause_menu_map_tilemap[736] + (ushort)i) = 127;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func148);
        return j;
    }

    public static void CinematicFunction_Intro_Func148()  // 0x8BE797
    {
        cinematic_var10 -= 2;
        if (Sign16(cinematic_var10 + 79))
        {
            SpawnCinematicBgObject(addr_kCinematicBgObjectDef_8BF748, 0x4C00);
            cinematic_function = Low(Fn.nullsub_127);
            CopySuperMetroidString();
        }
    }

    public static void CinematicFunction_Intro_Func127()  // 0x8BE7BB
    {
        short v1;
        short v4;
        ushort v0 = Addr16(g_byte_7E0E0C);
        v1 = 0;
        do
        {
            v4 = v1;
            byte* v2 = RomPtr_RAM(v0);
            *(ushort*)v2 = (ushort)v1;
            *((ushort*)v2 + 6) = 0;
            *((ushort*)v2 + 7) = 0;
            ushort v3 = g_word_8BE9CF[(8 * v1 >> 1) + 3];
            if (v3 != 0)
            {
                *((ushort*)v2 + 5) = v3;
                *(ushort*)v2 |= 0x8000;
            }
            else
                *((ushort*)v2 + 5) = 32;
            *((ushort*)v2 + 1) = 128;
            *((ushort*)v2 + 3) = 128;
            *((ushort*)v2 + 2) = 0;
            *((ushort*)v2 + 4) = 0;
            v0 += 16;
            ++v1;
        }
        while ((short)(v4 - 39) < 0);
    }

    public static void CinematicFunction_Intro_Func149()  // 0x8BE812
    {
        short v2;
        short v5;
        short v8;
        short v12;
        short v17;
        OamEnt* v18;
        short v19;
        short v20;
        short v22;
        if (eproj_pre_instr[1] != 0)
        {
            int n = 40;
            ushort v0 = 0xe0c;
            do
            {
                byte* v3 = RomPtr_RAM(v0);
                if (*(short*)v3 < 0)
                {
                    byte* v1 = v3;
                    v2 = (short)(Word(v1 + 10) - 1);
                    *((ushort*)v1 + 5) = (ushort)v2;
                    if (v2 < 0)
                    {
                        *((ushort*)v1 + 5) = 32;
                        *(ushort*)v1 = *v1;
                    }
                }
                else
                {
                    int v4 = 8 * (byte)*(ushort*)v3 >> 1;
                    if (Sign16((Word(v3) & 0xFF00) - 1024))
                    {
                        *((ushort*)v3 + 6) += g_word_8BE9CF[v4];
                        v5 = (short)Word(v3 + 14);
                    }
                    else
                    {
                        *((ushort*)v3 + 6) += (ushort)(g_word_8BE9CF[v4] + g_word_8BE9CF[v4]);
                        v5 = (short)(g_word_8BE9CF[v4 + 1] + *((ushort*)v3 + 7));
                    }
                    *((ushort*)v3 + 7) = (ushort)(g_word_8BE9CF[v4 + 1] + v5);
                    ushort v23 = Word(v3 + 12);
                    ushort r18 = (ushort)(sbyte)(byte)(v23 >> 8);
                    ushort r20 = (ushort)(v23 << 8 & 0xFF00);
                    v8 = (short)Word(v3 + 4);
                    bool v9 = __CFADD__uint16(r20, (ushort)v8);
                    *((ushort*)v3 + 2) = (ushort)(r20 + v8);
                    *((ushort*)v3 + 1) += (ushort)(r18 + (v9 ? 1 : 0));
                    ushort v24 = Word(v3 + 14);
                    r18 = (ushort)(sbyte)(byte)(v24 >> 8);
                    r20 = (ushort)(v24 << 8 & 0xFF00);
                    v12 = (short)Word(v3 + 8);
                    v9 = __CFADD__uint16(r20, (ushort)v12);
                    *((ushort*)v3 + 4) = (ushort)(r20 + v12);
                    *((ushort*)v3 + 3) += (ushort)(r18 + (v9 ? 1 : 0));
                }
                v0 += 16;
            }
            while (--n != 0);
            int n2 = 40;
            ushort v13 = oam_next_ptr;
            ushort v14 = 3596;
            do
            {
                byte* v15 = RomPtr_RAM(v14);
                byte* v16 = v15;
                if (*(short*)v15 >= 0)
                {
                    v17 = (short)Word(v15 + 2);
                    if (v15[3] != 0 || (v17 - 4 & 0xFF00) != 0 || After((nint)(v18 = gOamEnt(v13)), After(*(ushort*)&v18->xcoord = (ushort)(v17 - 4), After(v19 = (short)Word(v16 + 6), v16[7]))) != 0 || (v19 - 4 & 0xFF00) != 0)
                    {
                        byte* v21 = v15;
                        *((ushort*)v21 + 5) = 32;
                        *((ushort*)v21 + 1) = 128;
                        *((ushort*)v21 + 3) = 128;
                        *((ushort*)v21 + 2) = 0;
                        *((ushort*)v21 + 4) = 0;
                        *((ushort*)v21 + 6) = 0;
                        *((ushort*)v21 + 7) = 0;
                        *(ushort*)v21 = *v21;
                    }
                    else
                    {
                        *(ushort*)&v18->ycoord = (ushort)(v19 - 4);
                        v20 = (short)(Word(v16 + 10) - 1);
                        *((ushort*)v16 + 5) = (ushort)v20;
                        if (v20 <= 0)
                        {
                            v22 = (short)Word(v16);
                            *((ushort*)v16 + 5) = g_word_8BE9CF[(8 * (byte)*(ushort*)v16 >> 1) + 2];
                            *(ushort*)v16 = (ushort)(v22 + 512);
                        }
                        if (v16[1] != 0)
                        {
                            *(ushort*)&gOamEnt(v13)->charnum = g_word_8BE9A7[(ushort)((Word(v16) & 0xff00) >> 8) >> 1];
                            v13 += 4;
                        }
                    }
                }
                v14 += 16;
            }
            while (--n2 != 0);
            oam_next_ptr = v13;
        }
    }

    public static void CinematicFunction_Intro_Func150(ushort j)  // 0x8BEF99
    {
        int v1 = j >> 1;
        cinematicbg_arr8[v1] = 128;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr9[v1] = 3584;
        cinematicspr_goto_timer[v1] = 260;
    }

    public static void CinematicFunction_Intro_Func151(ushort k)  // 0x8BEFB2
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], 128);
        cinematicspr_arr6[v1] = cinematicspr_arr6[v1];
        if (!Sign16(++cinematicbg_arr7[v1] - 272))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BEE9B;
        }
    }

    public static void CinematicFunction_Intro_Func152(ushort j)  // 0x8BEFEA
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 128;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func153(ushort j)  // 0x8BEFFD
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 0xff80;
        cinematicbg_arr8[v1] = 128;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func154(ushort j)  // 0x8BF005
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 128;
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func155(ushort j)  // 0x8BF018
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 128;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void CinematicFunction_Intro_Func156(ushort j)  // 0x8BF02B
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 96;
        cinematicbg_arr9[v1] = 1024;
    }

    public static void CinematicFunction_Intro_Func157(ushort j)  // 0x8BF03E
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 128;
        cinematicbg_arr8[v1] = 160;
        cinematicbg_arr9[v1] = 512;
    }

    public static void CinematicFunction_Intro_Func158(ushort j)  // 0x8BF051
    {
        int v1 = j >> 1;
        cinematicbg_arr8[v1] = 160;
        cinematicbg_arr9[v1] = 0;
    }

    public static void CinematicFunction_Intro_Func159(ushort j)  // 0x8BF05E
    {
        CinematicFunction_Intro_Func160(j, substate);
        cinematicbg_arr7[j >> 1] = 156;
        CinematicFunction_Intro_Func158(j);
    }

    public static void CinematicFunction_Intro_Func161(ushort j)  // 0x8BF06D
    {
        CinematicFunction_Intro_Func160(j, suit_pickup_light_beam_pos);
        cinematicbg_arr7[j >> 1] = 164;
        CinematicFunction_Intro_Func158(j);
    }

    public static void CinematicFunction_Intro_Func162(ushort j)  // 0x8BF07C
    {
        cinematicbg_arr7[j >> 1] = 172;
        CinematicFunction_Intro_Func158(j);
    }

    public static void CinematicFunction_Intro_Func163(ushort j)  // 0x8BF085
    {
        CinematicFunction_Intro_Func160(j, *(ushort*)Ptr(ref suit_pickup_color_math_R));
        cinematicbg_arr7[j >> 1] = 180;
        CinematicFunction_Intro_Func158(j);
    }

    public static void CinematicFunction_Intro_Func164(ushort j)  // 0x8BF094
    {
        CinematicFunction_Intro_Func160(j, *(ushort*)Ptr(ref suit_pickup_color_math_B));
        cinematicbg_arr7[j >> 1] = 188;
        CinematicFunction_Intro_Func158(j);
    }

    public static void CinematicFunction_Intro_Func160(ushort j, ushort a)  // 0x8BF0A3
    {
        cinematicspr_instr_ptr[j >> 1] += (ushort)(8 * a);
    }

    public static void CinematicFunction_Intro_Func165(ushort j)  // 0x8BF0B2
    {
        cinematicbg_arr8[j >> 1] = 0xffa0;
        CinematicFunction_F0B8(j);
    }

    public static void CinematicFunction_F0B8(ushort j)  // 0x8BF0B8
    {
        int v1 = j >> 1;
        if (cinematic_spawn_param != 0)
        {
            cinematicbg_arr7[v1] = 384;
            cinematicbg_arr9[v1] = 2560;
            cinematicspr_instr_ptr[v1] += 4;
        }
        else
        {
            cinematicbg_arr7[v1] = 128;
            cinematicbg_arr9[v1] = 2560;
        }
    }

    public static void CinematicFunction_Intro_Func166(ushort j)  // 0x8BF0E1
    {
        cinematicbg_arr8[j >> 1] = 0xffe0;
        CinematicFunction_F0B8(j);
    }

    public static void CinematicFunction_Intro_Func167(ushort j)  // 0x8BF0E9
    {
        cinematicbg_arr8[j >> 1] = 288;
        CinematicFunction_F0B8(j);
    }

    public static void CinematicFunction_Intro_Func168(ushort j)  // 0x8BF0F1
    {
        cinematicbg_arr8[j >> 1] = 352;
        CinematicFunction_F0B8(j);
    }

    public static void CinematicFunction_Intro_Func169(ushort j)  // 0x8BF0F9
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 320;
        if (cinematic_spawn_param != 0)
            cinematicbg_arr8[v1] = 448;
        else
            cinematicbg_arr8[v1] = 192;
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func170(ushort j)  // 0x8BF11E
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 0xffc0;
        if (cinematic_spawn_param != 0)
            cinematicbg_arr8[v1] = 0xff40;
        else
            cinematicbg_arr8[v1] = 64;
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func171(ushort j)  // 0x8BF143
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 120;
        cinematicbg_arr8[v1] = 136;
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func172(ushort j)  // 0x8BF156
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 120;
        cinematicbg_arr8[v1] = 152;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void CinematicFunction_Intro_Func173(ushort j)  // 0x8BF169
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 124;
        cinematicbg_arr8[v1] = 108;
        cinematicbg_arr9[v1] = 3072;
    }

    public static void CinematicFunction_Intro_Func174(ushort j)  // 0x8BF17C
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 121;
        cinematicbg_arr8[v1] = 107;
        cinematicbg_arr9[v1] = 2560;
    }

    public static void CinematicFunction_Intro_Func175(ushort j)  // 0x8BF18F
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 530;
        cinematicbg_arr8[v1] = 231;
        cinematicbg_arr9[v1] = 3584;
        cinematicspr_goto_timer[v1] = 8;
    }

    public static void CinematicFunction_Intro_Func176(ushort j)  // 0x8BF1A8
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 246;
        cinematicbg_arr8[v1] = 519;
        cinematicbg_arr9[v1] = 3584;
        cinematicspr_goto_timer[v1] = 8;
    }

    public static void CinematicFunction_Intro_Func177(ushort j)  // 0x8BF1C1
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 385;
        cinematicbg_arr8[v1] = 366;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func178(ushort j)  // 0x8BF1D4
    {
        int v1 = j >> 1;
        cinematicbg_arr7[v1] = 391;
        cinematicbg_arr8[v1] = 384;
        cinematicbg_arr9[v1] = 3584;
    }

    public static void CinematicFunction_Intro_Func179(ushort k)  // 0x8BF1E7
    {
        int v1 = k >> 1;
        cinematicbg_arr8[v1] += cinematicspr_goto_timer[v1];
        ushort v2 = (ushort)(cinematicbg_arr7[v1] - cinematicspr_goto_timer[v1]);
        cinematicbg_arr7[v1] = v2;
        if (Sign16(v2 - 395))
        {
            cinematicbg_arr7[v1] = 394;
            cinematicbg_arr8[v1] = 367;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
            SpawnPalfxObject(addr_kPalfx_E200);
        }
        else
            cinematicspr_goto_timer[v1] += 2;
    }

    public static void CinematicFunction_Intro_Func180(ushort k)  // 0x8BF227
    {
        int v1 = k >> 1;
        cinematicbg_arr8[v1] -= cinematicspr_goto_timer[v1];
        ushort v2 = (ushort)(cinematicspr_goto_timer[v1] + cinematicbg_arr7[v1]);
        cinematicbg_arr7[v1] = v2;
        if (Sign16(v2 - 382))
            cinematicspr_goto_timer[v1] += 2;
        else
        {
            cinematicbg_arr7[v1] = 382;
            cinematicbg_arr8[v1] = 383;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
        }
    }

    public static ushort CinematicSprInstr_Func181(ushort k, ushort j)  // 0x8BF25E
    {
        reg_TM = 3;
        reg_TS = 16;
        reg_CGWSEL = 2;
        reg_CGADSUB = 34;
        reg_BG12NBA = 100;
        reg_BG2SC = 84;
        cinematic_var4 = 0;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func144);
        return j;
    }

    public static ushort CinematicSprInstr_Func182(ushort k, ushort j)  // 0x8BF284
    {
        SpawnPalfxObject(addr_kPalfx_E1C4);
        palette_buffer[254] = 1;
        return j;
    }

    public static ushort CinematicSprInstr_Func183(ushort k, ushort j)  // 0x8BF295
    {
        ushort v0 = 0;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEB5, v0);
        palette_buffer[0] = 0x7FFF;
        return j;
    }

    public static void CinematicFunction_Intro_Func184(ushort j)  // 0x8BF2A5
    {
        if (cinematicspr_instr_ptr[15] == 0)
        {
            int v2 = j >> 1;
            cinematicspr_instr_timer[v2] = 1;
            cinematicspr_instr_ptr[v2] = addr_off_8BEE9B;
        }
    }

    public static ushort CinematicSprInstr_Func185(ushort k, ushort j)  // 0x8BF2B7
    {
        ushort v0 = default;
        reg_TM = 17;
        reg_TS = 2;
        reg_CGWSEL = 2;
        reg_CGADSUB = 17;
        Lo(ref v0) = 124;
        reg_BG2SC = 124;
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEEBB, 0);
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEEF7, 2);
        SpawnPalfxObject(addr_kPalfx_E1C8);
        SpawnPalfxObject(addr_kPalfx_E1D0);
        SpawnPalfxObject(addr_kPalfx_E1E8);
        return j;
    }

    public static ushort CinematicSprInstr_Func186(ushort k, ushort j)  // 0x8BF2FA
    {
        reg_TM = 3;
        reg_TS = 18;
        reg_CGWSEL = 2;
        reg_CGADSUB = 51;
        reg_BG1SC = 116;
        reg_BG2SC = 120;
        SpawnPalfxObject(addr_kPalfx_E1CC);
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEEC1, 6);
        return j;
    }

    public static ushort CinematicSprInstr_Func187(ushort k, ushort j)  // 0x8BF32B
    {
        reg_TM = 0;
        reg_TS = 0;
        palette_buffer[0] = 0x7FFF;
        palette_buffer[128] = 0x7FFF;
        for (int i = 30; i >= 0; i -= 2)
            palette_buffer[(i >> 1) + 16] = 0x7FFF;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func119);
        cinematic_var4 = 120;
        return j;
    }

    public static void CinematicSprPreInstr_F35A(ushort k)  // 0x8BF35A
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Func121))
        {
            int v1 = k >> 1;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func189);
            cinematicspr_arr7[v1] = 0x4000;
            cinematicspr_goto_timer[v1] = 0;
        }
    }

    public static void CinematicFunction_Intro_Func189(ushort k)  // 0x8BF375
    {
        int v1 = k >> 1;
        AddToHiLo(&cinematicspr_goto_timer[v1], &cinematicspr_arr7[v1], 0xffffffe0u);
        AddToHiLo(&cinematicbg_arr7[v1], &cinematicspr_arr6[v1], (uint)cinematicspr_goto_timer[v1] << 16 | cinematicspr_arr7[v1]);
        CinematicFunction_Intro_Func189b(k);
    }

    public static void CinematicFunction_Intro_Func189b(ushort k)  // 0x8BF39B
    {
        if (cinematic_function == Low(Fn.nullsub_126))
        {
            int v5 = k >> 1;
            cinematicspr_instr_timer[v5] = 1;
            cinematicspr_instr_ptr[v5] = addr_off_8BEE9B;
        }
    }

    public static ushort CinematicSprInstr_Func190(ushort k, ushort j)  // 0x8BF3B0
    {
        ushort v0 = 0;
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEECD, v0);
        return j;
    }

    public static void CinematicFunction_Intro_Func191(ushort k)  // 0x8BF3B9
    {
        if (cinematic_function == Low(Fn.CinematicFunction_Intro_Func126))
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BEE9B;
        }
    }

    public static ushort CinematicSprInstr_Func192(ushort k, ushort j)  // 0x8BF3CE
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEEFD, 0);
        int hours1 = game_time_hours / 10;
        int hours2 = game_time_hours % 10;
        substate = (ushort)hours1;
        suit_pickup_light_beam_pos = (ushort)hours2;
        int min1 = game_time_minutes / 10;
        int min2 = game_time_minutes % 10;
        *(ushort*)Ptr(ref suit_pickup_color_math_R) = (ushort)min1;
        *(ushort*)Ptr(ref suit_pickup_color_math_B) = (ushort)min2;
        return j;
    }

    public static ushort CinematicSprInstr_Func193(ushort k, ushort j)  // 0x8BF41B
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF03, 0);
        return j;
    }

    public static ushort CinematicSprInstr_Func194(ushort k, ushort j)  // 0x8BF424
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF09, 0);
        return j;
    }

    public static ushort CinematicSprInstr_Func195(ushort k, ushort j)  // 0x8BF42D
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF0F, 0);
        return j;
    }

    public static ushort CinematicSprInstr_Func196(ushort k, ushort j)  // 0x8BF436
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF15, 0);
        return j;
    }

    public static ushort CinematicSprInstr_Func197(ushort k, ushort j)  // 0x8BF43F
    {
        SpawnCinematicSpriteObject(addr_kCinematicSpriteObjectDef_8BEF1B, 0);
        return j;
    }

    public static ushort CinematicSprInstr_Func198(ushort k, ushort j)  // 0x8BF448
    {
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func125);
        return j;
    }

    public static void CinematicFunction_Intro_Func199(ushort k)  // 0x8BF455
    {
        if (Sign16(cinematic_var6 - 176))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func200);
    }

    public static void CinematicFunction_Intro_Func200(ushort k)  // 0x8BF464
    {
        int v1 = k >> 1;
        cinematicspr_arr7[v1] = cinematicspr_arr7[v1];
        ++cinematicbg_arr8[v1];
    }

    public static void CinematicFunction_Intro_Func201(ushort k)  // 0x8BF478
    {
        if (Sign16(cinematic_var6 - 176))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func202);
    }

    public static void CinematicFunction_Intro_Func202(ushort k)  // 0x8BF487
    {
        int v1 = k >> 1;
        cinematicspr_arr7[v1] = cinematicspr_arr7[v1];
        --cinematicbg_arr8[v1];
    }

    public static void CinematicFunction_Intro_Func203(ushort k)  // 0x8BF49B
    {
        if (!Sign16(cinematic_var6 - 96))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func204);
    }

    public static void CinematicFunction_Intro_Func204(ushort k)  // 0x8BF4AA
    {
        int v1 = k >> 1;
        cinematicspr_arr7[v1] = cinematicspr_arr7[v1];
        cinematicbg_arr8[v1] -= 2;
        cinematicspr_arr6[v1] = cinematicspr_arr6[v1];
        --cinematicbg_arr7[v1];
    }

    public static void CinematicFunction_Intro_Func205(ushort k)  // 0x8BF4D1
    {
        if (!Sign16(cinematic_var6 - 96))
            cinematicspr_preinstr_func[k >> 1] = Low(Fn.CinematicFunction_Intro_Func206);
    }

    public static void CinematicFunction_Intro_Func206(ushort k)  // 0x8BF4E0
    {
        int v1 = k >> 1;
        cinematicspr_arr7[v1] = cinematicspr_arr7[v1];
        cinematicbg_arr8[v1] += 2;
        cinematicspr_arr6[v1] = cinematicspr_arr6[v1];
        ++cinematicbg_arr7[v1];
    }

    public static void CinematicFunction_Intro_Func207(ushort k)  // 0x8BF507
    {
        if (cinematic_function == Low(Fn.nullsub_125))
        {
            int v1 = k >> 1;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BEE9B;
        }
    }

    public static ushort CinematicSprInstr_Func208(ushort k, ushort j)  // 0x8BF51D
    {
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEF3F, 0);
        return j;
    }

    public static void CinematicSprPreInstr_F528(ushort k)  // 0x8BF528
    {
        CinematicFunction_Intro_Func210_EndingSamusFall(k);
        int v1 = k >> 1;
        if (Sign16(cinematicbg_arr8[v1] + 80))
        {
            reg_OBSEL = 3;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_word_8BED95;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_Intro_Func215);
            cinematicbg_arr9[v1] = 3072;
        }
    }

    public static ushort CinematicSprInstr_Func211(ushort k, ushort j)  // 0x8BF554
    {
        if (Sign16(game_time_hours - Code(0x8BF558, 10)))
            SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEF7B, 2);
        else
            SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEF75, 2);
        SpawnCinematicSpriteObjectToR18(addr_kCinematicSpriteObjectDef_8BEF6F, 0);
        return j;
    }

    public static void CinematicSprPreInstr_F57F(ushort k)  // 0x8BF57F
    {
        CinematicFunction_Intro_Func210_EndingSamusFall(k);
        int v1 = k >> 1;
        if (Sign16(cinematicbg_arr8[v1] + 80))
        {
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_off_8BEE9B;
        }
    }

    public static ushort CinematicSprInstr_Func213(ushort k, ushort j)  // 0x8BF597
    {
        int v1 = k >> 1;
        if (Sign16(game_time_hours - Code(0x8BF59A, 10)))
            cinematicbg_arr7[v1 + 1] = 120;
        else
            cinematicbg_arr7[v1 + 1] = 118;
        cinematicbg_arr8[v1 + 1] = 120;
        return j;
    }

    public static ushort CinematicSprInstr_Func214(ushort k, ushort j)  // 0x8BF5BA
    {
        int v1 = k >> 1;
        if (Sign16(game_time_hours - Code(0x8BF5BD, 10)))
        {
            cinematicbg_arr7[v1 + 1] = 121;
            cinematicbg_arr8[v1 + 1] = 116;
        }
        else
        {
            cinematicbg_arr7[v1 + 1] = 120;
            cinematicbg_arr8[v1 + 1] = 114;
        }
        return j;
    }

    public static void CinematicFunction_Intro_Func215(ushort k)  // 0x8BF5DD
    {
        CinematicFunction_Intro_Func216();
        CinematicFunction_Intro_Func210_EndingSamusFall(k);
        int v1 = k >> 1;
        if (!Sign16(cinematicbg_arr8[v1] - 136))
        {
            cinematicbg_arr8[v1] = 136;
            cinematicspr_instr_timer[v1] = 1;
            cinematicspr_instr_ptr[v1] = addr_word_8BED9D;
            cinematicspr_preinstr_func[v1] = Low(Fn.CinematicFunction_nullsub_116);
        }
    }

    public static ushort CinematicSprInstr_Func217(ushort k, ushort j)  // 0x8BF604
    {
        cinematicbg_arr9[k >> 1] = 3584;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func139);
        reg_TM = 17;
        reg_TS = 16;
        reg_CGWSEL = 2;
        reg_CGADSUB = 129;
        cinematic_var8 = 0xfffc;
        cinematic_var10 = 0xfff8;
        cinematic_var4 = 16;
        cinematic_var14 = 32;
        cinematic_var17 = 32;
        CopyPalettesToFadingPalettes();
        DecomposePaletteDataForFading();
        QueueSfx1_Max15(0x22);
        return j;
    }

    public static ushort CinematicSprInstr_Func218(ushort k, ushort j)  // 0x8BF651
    {
        samus_y_subspeed = 0;
        samus_y_speed = 0xfff0;
        return j;
    }

    public static void CinematicFunction_Intro_Func210_EndingSamusFall(ushort k)  // 0x8BF65B
    {
        AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), 0x3800);
        int v1 = k >> 1;
        AddToHiLo(&cinematicbg_arr8[v1], &cinematicspr_arr7[v1], (uint)samus_y_speed << 16 | samus_y_subspeed);
    }

    public static void CinematicFunction_Intro_Func216()  // 0x8BF682
    {
        if (Sign16(cinematic_var14 - 16))
        {
            ushort v0 = (ushort)(2 * cinematic_var14);
            ushort v1 = vram_write_queue_tail;
            gVramWriteEntry(vram_write_queue_tail)->size = 2048;
            v1 += 2;
            int v2 = v0 >> 1;
            gVramWriteEntry(v1)->size = g_word_8BF6B8[v2];
            v1 += 2;
            Lo(ref gVramWriteEntry(v1++)->size) = 127;
            gVramWriteEntry(v1)->size = g_word_8BF6D8[v2];
            vram_write_queue_tail = (ushort)(v1 + 2);
            ++cinematic_var14;
        }
    }

    public static ushort CinematicFunction_Intro_Func219(ushort k, ushort j)  // 0x8BF6FE
    {
        DisableTextGlowObjects_();
        ushort v0 = 8;
        do
        {
            palette_buffer[v0 >> 1] = kPalettes_Intro4[v0 >> 1];
            v0 += 2;
        }
        while ((short)(v0 - 512) < 0);
        reg_TM = 0;
        reg_INIDISP = 0x80;
        screen_fade_delay = 0;
        screen_fade_counter = 0;
        cinematic_var9 = 0;
        cinematic_var10 = 0;
        eproj_pre_instr[1] = 1;
        cinematic_function = Low(Fn.CinematicFunction_Intro_Func129);
        cinematic_var4 = Code(0x8BF73D, 60);
        return j;
    }

    public static void CallCinematicFunction(uint ea)
    {
        switch (ea)
        {
            case Fn.CinematicFunctionNone: CinematicFunctionNone(); return;
            case Fn.CinematicFunctionOpening: CinematicFunctionOpening(); return;
            case Fn.CinematicFunc_Func2: CinematicFunc_Func2(); return;
            case Fn.CinematicFunc_Func4: CinematicFunc_Func4(); return;
            case Fn.CinematicFunc_Func5: CinematicFunc_Func5(); return;
            case Fn.CinematicFunc_Func7: CinematicFunc_Func7(); return;
            case Fn.nullsub_117: return;
            case Fn.CinematicFunc_Func1: CinematicFunc_Func1(); return;
            case Fn.CinematicFunc_Func10: CinematicFunc_Func10(); return;
            case Fn.CinematicFunc_Func9: CinematicFunc_Func9(); return;
            case Fn.nullsub_120: return;
            case Fn.nullsub_121: return;
            case Fn.CinematicFunc_Nothing: CinematicFunc_Nothing(); return;
            case Fn.CinematicFunction_Intro_Initial: CinematicFunction_Intro_Initial(); return;
            case Fn.CinematicFunction_Intro_FadeIn: CinematicFunction_Intro_FadeIn(); return;
            case Fn.CinematicFunction_Intro_DrawInitJpn: CinematicFunction_Intro_DrawInitJpn(); return;
            case Fn.CinematicFunction_Intro_LastMetroidCaptivity: CinematicFunction_Intro_LastMetroidCaptivity(); return;
            case Fn.CinematicFunc_Intro_QueueGalaxyIsAtPeace: CinematicFunc_Intro_QueueGalaxyIsAtPeace(); return;
            case Fn.CinematicFunc_Intro_WaitForQueueWait4secs: CinematicFunc_Intro_WaitForQueueWait4secs(); return;
            case Fn.CinematicFunc_Intro_FadeOut: CinematicFunc_Intro_FadeOut(); return;
            case Fn.CinematicFunc_Intro_WaitForFadeOut: CinematicFunc_Intro_WaitForFadeOut(); return;
            case Fn.CinematicFunc_Intro_SetupTextPage2: CinematicFunc_Intro_SetupTextPage2(); return;
            case Fn.CinematicFunc_Intro_WaitFadeinShowText: CinematicFunc_Intro_WaitFadeinShowText(); return;
            case Fn.CinematicFunc_Intro_WaitForFadeinSleep: CinematicFunc_Intro_WaitForFadeinSleep(); return;
            case Fn.CinematicFunction_Intro_WaitInputSetupMotherBrainFight: CinematicFunction_Intro_WaitInputSetupMotherBrainFight(); return;
            case Fn.CinematicFunction_Intro_WaitInputSetupBabyMetroid: CinematicFunction_Intro_WaitInputSetupBabyMetroid(); return;
            case Fn.CinematicFunction_Intro_Func11: CinematicFunction_Intro_Func11(); return;
            case Fn.CinematicFunction_Intro_Func12: CinematicFunction_Intro_Func12(); return;
            case Fn.CinematicFunction_Intro_Func15: CinematicFunction_Intro_Func15(); return;
            case Fn.CinematicFunction_Intro_Func15b: CinematicFunction_Intro_Func15b(); return;
            case Fn.CinematicFunction_Intro_XfadeGameplayFade: CinematicFunction_Intro_XfadeGameplayFade(); return;
            case Fn.CinematicFunction_Intro_XfadeScientistFade: CinematicFunction_Intro_XfadeScientistFade(); return;
            case Fn.CinematicFunction_Intro_Page2: CinematicFunction_Intro_Page2(); return;
            case Fn.CinematicFunction_Intro_Page3: CinematicFunction_Intro_Page3(); return;
            case Fn.CinematicFunction_Intro_Page4: CinematicFunction_Intro_Page4(); return;
            case Fn.CinematicFunction_Intro_Page5: CinematicFunction_Intro_Page5(); return;
            case Fn.CinematicFunction_Intro_Fadestuff: CinematicFunction_Intro_Fadestuff(); return;
            case Fn.CinematicFunction_Intro_Fadestuff2: CinematicFunction_Intro_Fadestuff2(); return;
            case Fn.CinematicFunction_Intro_Func34: CinematicFunction_Intro_Func34(); return;
            case Fn.CinematicFunction_Intro_Func54: CinematicFunction_Intro_Func54(); return;
            case Fn.CinematicFunction_Intro_Func55: CinematicFunction_Intro_Func55(); return;
            case Fn.CinematicFunction_Intro_Func56: CinematicFunction_Intro_Func56(); return;
            case Fn.CinematicFunction_Intro_Func67: CinematicFunction_Intro_Func67(); return;
            case Fn.CinematicFunction_Intro_Func72: CinematicFunction_Intro_Func72(); return;
            case Fn.CinematicFunction_Intro_Func73: CinematicFunction_Intro_Func73(); return;
            case Fn.CinematicFunctionBlackoutFromCeres: CinematicFunctionBlackoutFromCeres(); return;
            case Fn.CinematicFunction_Intro_Func74: CinematicFunction_Intro_Func74(); return;
            case Fn.CinematicFunction_Intro_Func75: CinematicFunction_Intro_Func75(); return;
            case Fn.CinematicFunction_Intro_Func76: CinematicFunction_Intro_Func76(); return;
            case Fn.CinematicFunction_Intro_Func77: CinematicFunction_Intro_Func77(); return;
            case Fn.CinematicFunction_Intro_Func84: CinematicFunction_Intro_Func84(); return;
            case Fn.CinematicFunction_Intro_Func85: CinematicFunction_Intro_Func85(); return;
            case Fn.CinematicFunction_Intro_Func86: CinematicFunction_Intro_Func86(); return;
            case Fn.CinematicFunction_Intro_Func87: CinematicFunction_Intro_Func87(); return;
            case Fn.CinematicFunction_Intro_Func88: CinematicFunction_Intro_Func88(); return;
            case Fn.CinematicFunction_Intro_Func105: CinematicFunction_Intro_Func105(); return;
            case Fn.CinematicFunction_Intro_Func106: CinematicFunction_Intro_Func106(); return;
            case Fn.CinematicFunction_Intro_Func107: CinematicFunction_Intro_Func107(); return;
            case Fn.CinematicFunction_Intro_Func108: CinematicFunction_Intro_Func108(); return;
            case Fn.nullsub_124: return;
            case Fn.CinematicFunction_Intro_Func95: CinematicFunction_Intro_Func95(); return;
            case Fn.CinematicFunctionEscapeFromCebes: CinematicFunctionEscapeFromCebes(); return;
            case Fn.CinematicFunction_Intro_Func109: CinematicFunction_Intro_Func109(); return;
            case Fn.CinematicFunction_Intro_Func110: CinematicFunction_Intro_Func110(); return;
            case Fn.CinematicFunction_Intro_Func111: CinematicFunction_Intro_Func111(); return;
            case Fn.CinematicFunction_Intro_Func112: CinematicFunction_Intro_Func112(); return;
            case Fn.CinematicFunction_Intro_Func113: CinematicFunction_Intro_Func113(); return;
            case Fn.CinematicFunction_Intro_Func114: CinematicFunction_Intro_Func114(); return;
            case Fn.CinematicFunction_Intro_Func115: CinematicFunction_Intro_Func115(); return;
            case Fn.CinematicFunction_Intro_Func116: CinematicFunction_Intro_Func116(); return;
            case Fn.CinematicFunction_Intro_Func117: CinematicFunction_Intro_Func117(); return;
            case Fn.CinematicFunction_Intro_Func118: CinematicFunction_Intro_Func118(); return;
            case Fn.nullsub_125: return;
            case Fn.CinematicFunction_Intro_Func119: CinematicFunction_Intro_Func119(); return;
            case Fn.CinematicFunction_Intro_Func120: CinematicFunction_Intro_Func120(); return;
            case Fn.CinematicFunction_Intro_Func121: CinematicFunction_Intro_Func121(); return;
            case Fn.CinematicFunction_Intro_Func123: CinematicFunction_Intro_Func123(); return;
            case Fn.CinematicFunction_Intro_Func124: CinematicFunction_Intro_Func124(); return;
            case Fn.nullsub_126: return;
            case Fn.CinematicFunction_Intro_Func125: CinematicFunction_Intro_Func125(); return;
            case Fn.CinematicFunction_Intro_Func126: CinematicFunction_Intro_Func126(); return;
            case Fn.CinematicFunction_Intro_Func129: CinematicFunction_Intro_Func129(); return;
            case Fn.CinematicFunction_Intro_Func130: CinematicFunction_Intro_Func130(); return;
            case Fn.CinematicFunction_Intro_Func131: CinematicFunction_Intro_Func131(); return;
            case Fn.CinematicFunction_Intro_Func132: CinematicFunction_Intro_Func132(); return;
            case Fn.CinematicFunction_Intro_Func134: CinematicFunction_Intro_Func134(); return;
            case Fn.CinematicFunction_Intro_Func136: CinematicFunction_Intro_Func136(); return;
            case Fn.CinematicFunction_Intro_Func135: CinematicFunction_Intro_Func135(); return;
            case Fn.CinematicFunction_Intro_Func137: CinematicFunction_Intro_Func137(); return;
            case Fn.CinematicFunction_Intro_Func138: CinematicFunction_Intro_Func138(); return;
            case Fn.CinematicFunction_Intro_Func145: CinematicFunction_Intro_Func145(); return;
            case Fn.CinematicFunction_Intro_Func139: CinematicFunction_Intro_Func139(); return;
            case Fn.CinematicFunction_Intro_Func141: CinematicFunction_Intro_Func141(); return;
            case Fn.CinematicFunction_Intro_Func143: CinematicFunction_Intro_Func143(); return;
            case Fn.CinematicFunction_Intro_Func144: CinematicFunction_Intro_Func144(); return;
            case Fn.CinematicFunction_Intro_Func148: CinematicFunction_Intro_Func148(); return;
            case Fn.nullsub_127: return;
            default: Unreachable(); break;
        }
    }

    public static ushort CallCinematicSprInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicSprInstr_Delete: return CinematicSprInstr_Delete(k, j);
            case Fn.CinematicSprInstr_Sleep: return CinematicSprInstr_Sleep(k, j);
            case Fn.CinematicSprInstr_SetPreInstr: return CinematicSprInstr_SetPreInstr(k, j);
            case Fn.CinematicSprInstr_ClearPreInstr: return CinematicSprInstr_ClearPreInstr(k, j);
            case Fn.CinematicSprInstr_GotoRel: return CinematicSprInstr_GotoRel(k, j);
            case Fn.CinematicSprInstr_Goto: return CinematicSprInstr_Goto(k, j);
            case Fn.CinematicSprInstr_DecTimerGoto: return CinematicSprInstr_DecTimerGoto(k, j);
            case Fn.CinematicSprInstr_DecTimerGotoRel: return CinematicSprInstr_DecTimerGotoRel(k, j);
            case Fn.CinematicSprInstr_SetTimer: return CinematicSprInstr_SetTimer(k, j);
            case Fn.CinematicSprInstr_9CE1: return CinematicSprInstr_9CE1(k, j);
            case Fn.CinematicSprInstr_9D5D: return CinematicSprInstr_9D5D(k, j);
            case Fn.CinematicSprInstr_9DD6: return CinematicSprInstr_9DD6(k, j);
            case Fn.CinematicSprInstr_Func8: return CinematicSprInstr_Func8(k, j);
            case Fn.CinematicSprInstr_Func9: return CinematicSprInstr_Func9(k, j);
            case Fn.CinematicSprInstr_sub_8B9EF0: return CinematicSprInstr_sub_8B9EF0(k, j);
            case Fn.CinematicSprInstr_9F19: return CinematicSprInstr_9F19(k, j);
            case Fn.CinematicSprInstr_SpawnMetroidEggParticles: return CinematicSprInstr_SpawnMetroidEggParticles(k, j);
            case Fn.CinematicSprInstr_StartIntroPage2: return CinematicSprInstr_StartIntroPage2(k, j);
            case Fn.CinematicSprInstr_StartIntroPage3: return CinematicSprInstr_StartIntroPage3(k, j);
            case Fn.CinematicSprInstr_StartIntroPage4: return CinematicSprInstr_StartIntroPage4(k, j);
            case Fn.CinematicSprInstr_StartIntroPage5: return CinematicSprInstr_StartIntroPage5(k, j);
            case Fn.CinematicSprInstr_Func43: return CinematicSprInstr_Func43(k, j);
            case Fn.CinematicSprInstr_SpawnIntroRinkas01: return CinematicSprInstr_SpawnIntroRinkas01(k, j);
            case Fn.CinematicSprInstr_SpawnIntroRinkas23: return CinematicSprInstr_SpawnIntroRinkas23(k, j);
            case Fn.CinematicCommonInstr_Func69: return CinematicCommonInstr_Func69(k, j);
            case Fn.CinematicCommonInstr_Func70: return CinematicCommonInstr_Func70(k, j);
            case Fn.CinematicSprInstr_SpawnCeresExplosions1: return CinematicSprInstr_SpawnCeresExplosions1(k, j);
            case Fn.CinematicSprInstr_SpawnCeresExplosions3: return CinematicSprInstr_SpawnCeresExplosions3(k, j);
            case Fn.CinematicSprInstr_C9A5: return CinematicSprInstr_C9A5(k, j);
            case Fn.CinematicSprInstr_C9AF: return CinematicSprInstr_C9AF(k, j);
            case Fn.CinematicSprInstr_C9BD: return CinematicSprInstr_C9BD(k, j);
            case Fn.CinematicSprInstr_C9C7: return CinematicSprInstr_C9C7(k, j);
            case Fn.CinematicSprInstr_Func181: return CinematicSprInstr_Func181(k, j);
            case Fn.CinematicSprInstr_Func182: return CinematicSprInstr_Func182(k, j);
            case Fn.CinematicSprInstr_Func183: return CinematicSprInstr_Func183(k, j);
            case Fn.CinematicSprInstr_Func185: return CinematicSprInstr_Func185(k, j);
            case Fn.CinematicSprInstr_Func186: return CinematicSprInstr_Func186(k, j);
            case Fn.CinematicSprInstr_Func187: return CinematicSprInstr_Func187(k, j);
            case Fn.CinematicSprInstr_Func190: return CinematicSprInstr_Func190(k, j);
            case Fn.CinematicSprInstr_Func192: return CinematicSprInstr_Func192(k, j);
            case Fn.CinematicSprInstr_Func193: return CinematicSprInstr_Func193(k, j);
            case Fn.CinematicSprInstr_Func194: return CinematicSprInstr_Func194(k, j);
            case Fn.CinematicSprInstr_Func195: return CinematicSprInstr_Func195(k, j);
            case Fn.CinematicSprInstr_Func196: return CinematicSprInstr_Func196(k, j);
            case Fn.CinematicSprInstr_Func197: return CinematicSprInstr_Func197(k, j);
            case Fn.CinematicSprInstr_Func198: return CinematicSprInstr_Func198(k, j);
            case Fn.CinematicSprInstr_Func208: return CinematicSprInstr_Func208(k, j);
            case Fn.CinematicSprInstr_Func211: return CinematicSprInstr_Func211(k, j);
            case Fn.CinematicSprInstr_Func213: return CinematicSprInstr_Func213(k, j);
            case Fn.CinematicSprInstr_Func214: return CinematicSprInstr_Func214(k, j);
            case Fn.CinematicSprInstr_Func217: return CinematicSprInstr_Func217(k, j);
            case Fn.CinematicSprInstr_Func218: return CinematicSprInstr_Func218(k, j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void CallCinematicSprPreInstr(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicSprPreInstr_nullsub_300: return;
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicFunction_nullsub_298: return;
            case Fn.sub_8B9CCF: sub_8B9CCF(j); return;
            case Fn.nullsub_122: return;
            case Fn.SetSomeStuffForSpriteObject_4_MetroidEgg: SetSomeStuffForSpriteObject_4_MetroidEgg(j); return;
            case Fn.CinematicSprPreInstr_A903: CinematicSprPreInstr_A903(j); return;
            case Fn.SetSomeStuffForSpriteObject_7: SetSomeStuffForSpriteObject_7(j); return;
            case Fn.SetSomeStuffForSpriteObject_9: SetSomeStuffForSpriteObject_9(j); return;
            case Fn.SetSomeStuffForSpriteObject_11: SetSomeStuffForSpriteObject_11(j); return;
            case Fn.SetSomeStuffForSpriteObject_13: SetSomeStuffForSpriteObject_13(j); return;
            case Fn.SetSomeStuffForSpriteObject_18: SetSomeStuffForSpriteObject_18(j); return;
            case Fn.CinematicFunction_Intro_Func36: CinematicFunction_Intro_Func36(j); return;
            case Fn.CinematicFunction_Intro_Func39: CinematicFunction_Intro_Func39(j); return;
            case Fn.CinematicSprPreInstr_B82E: CinematicSprPreInstr_B82E(j); return;
            case Fn.CinematicFunction_Intro_Func44: CinematicFunction_Intro_Func44(j); return;
            case Fn.CinematicFunction_Intro_Func45: CinematicFunction_Intro_Func45(j); return;
            case Fn.CinematicFunction_Intro_Func48: CinematicFunction_Intro_Func48(j); return;
            case Fn.CinematicFunction_Intro_Func50: CinematicFunction_Intro_Func50(j); return;
            case Fn.CinematicFunction_Intro_Func51: CinematicFunction_Intro_Func51(j); return;
            case Fn.CinematicFunction_Intro_Func52: CinematicFunction_Intro_Func52(j); return;
            case Fn.CinematicFunction_Intro_Func53: CinematicFunction_Intro_Func53(j); return;
            case Fn.CinematicFunction_Intro_Func58: CinematicFunction_Intro_Func58(j); return;
            case Fn.CinematicFunction_Intro_Func60: CinematicFunction_Intro_Func60(j); return;
            case Fn.CinematicFunction_Intro_Func62: CinematicFunction_Intro_Func62(j); return;
            case Fn.CinematicFunction_Intro_Func64: CinematicFunction_Intro_Func64(j); return;
            case Fn.CinematicFunction_Intro_Func66: CinematicFunction_Intro_Func66(j); return;
            case Fn.CinematicSprPreInstr_C489: CinematicSprPreInstr_C489(j); return;
            case Fn.CinematicFunction_Intro_Func82: CinematicFunction_Intro_Func82(j); return;
            case Fn.CinematicFunction_Intro_Func90: CinematicFunction_Intro_Func90(j); return;
            case Fn.CinematicFunction_Intro_Func91: CinematicFunction_Intro_Func91(j); return;
            case Fn.CinematicFunction_Intro_Func93: CinematicFunction_Intro_Func93(j); return;
            case Fn.CinematicFunction_Intro_Func94: CinematicFunction_Intro_Func94(j); return;
            case Fn.CinematicFunction_Intro_Func96: CinematicFunction_Intro_Func96(j); return;
            case Fn.CinematicFunction_Intro_Func97: CinematicFunction_Intro_Func97(j); return;
            case Fn.CinematicFunction_Intro_Func151: CinematicFunction_Intro_Func151(j); return;
            case Fn.CinematicFunction_Intro_Func179: CinematicFunction_Intro_Func179(j); return;
            case Fn.CinematicFunction_Intro_Func180: CinematicFunction_Intro_Func180(j); return;
            case Fn.CinematicFunction_Intro_Func184: CinematicFunction_Intro_Func184(j); return;
            case Fn.CinematicSprPreInstr_F35A: CinematicSprPreInstr_F35A(j); return;
            case Fn.CinematicFunction_Intro_Func189: CinematicFunction_Intro_Func189(j); return;
            case Fn.CinematicFunction_Intro_Func189b: CinematicFunction_Intro_Func189b(j); return;
            case Fn.CinematicFunction_Intro_Func191: CinematicFunction_Intro_Func191(j); return;
            case Fn.CinematicFunction_Intro_Func199: CinematicFunction_Intro_Func199(j); return;
            case Fn.CinematicFunction_Intro_Func200: CinematicFunction_Intro_Func200(j); return;
            case Fn.CinematicFunction_Intro_Func201: CinematicFunction_Intro_Func201(j); return;
            case Fn.CinematicFunction_Intro_Func202: CinematicFunction_Intro_Func202(j); return;
            case Fn.CinematicFunction_Intro_Func203: CinematicFunction_Intro_Func203(j); return;
            case Fn.CinematicFunction_Intro_Func204: CinematicFunction_Intro_Func204(j); return;
            case Fn.CinematicFunction_Intro_Func205: CinematicFunction_Intro_Func205(j); return;
            case Fn.CinematicFunction_Intro_Func206: CinematicFunction_Intro_Func206(j); return;
            case Fn.CinematicFunction_Intro_Func207: CinematicFunction_Intro_Func207(j); return;
            case Fn.nullsub_128: return;
            case Fn.CinematicSprPreInstr_F528: CinematicSprPreInstr_F528(j); return;
            case Fn.CinematicSprPreInstr_F57F: CinematicSprPreInstr_F57F(j); return;
            case Fn.CinematicFunction_Intro_Func215: CinematicFunction_Intro_Func215(j); return;
            default: Unreachable(); break;
        }
    }

    public static void CallCinematicBgPreInstr(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicBgPreInstr_SamusBlink: CinematicBgPreInstr_SamusBlink(j); return;
            default: Unreachable(); break;
        }
    }

    public static ushort CallCinematicBgInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicBgInstr_Delete: return CinematicBgInstr_Delete(k, j);
            case Fn.CinematicBgInstr_Goto: return CinematicBgInstr_Goto(k, j);
            case Fn.CinematicBgInstr_SetSomeStuffForSpriteObject_14: return CinematicBgInstr_SetSomeStuffForSpriteObject_14(k, j);
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page1: return CinematicBgInstr_HandleCreateJpnText_Page1(k, j);
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page1: return CinematicBgInstr_SpawnMarkerWaitInput_Page1(k, j);
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page2: return CinematicBgInstr_HandleCreateJpnText_Page2(k, j);
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page2: return CinematicBgInstr_SpawnMarkerWaitInput_Page2(k, j);
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page3: return CinematicBgInstr_HandleCreateJpnText_Page3(k, j);
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page3: return CinematicBgInstr_SpawnMarkerWaitInput_Page3(k, j);
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page4: return CinematicBgInstr_HandleCreateJpnText_Page4(k, j);
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page4: return CinematicBgInstr_SpawnMarkerWaitInput_Page4(k, j);
            case Fn.CinematicBgInstr_HandleCreateJpnText_Page5: return CinematicBgInstr_HandleCreateJpnText_Page5(k, j);
            case Fn.CinematicBgInstr_SpawnMarkerWaitInput_Page5: return CinematicBgInstr_SpawnMarkerWaitInput_Page5(k, j);
            case Fn.CinematicBgInstr_Func16: return CinematicBgInstr_Func16(k, j);
            case Fn.CinematicBgInstr_Func17: return CinematicBgInstr_Func17(k, j);
            case Fn.CinematicCommonInstr_Func69: return CinematicCommonInstr_Func69(k, j);
            case Fn.CinematicCommonInstr_Func70: return CinematicCommonInstr_Func70(k, j);
            case Fn.CalcItemPercentageCount: return CalcItemPercentageCount(k, j);
            case Fn.CinematicFunction_Intro_Func146: return CinematicFunction_Intro_Func146(k, j);
            case Fn.CinematicFunction_Intro_Func147: return CinematicFunction_Intro_Func147(k, j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void CallCinematicSpriteObjectSetup(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicSpriteInit_7: CinematicSpriteInit_7(j); return;
            case Fn.CinematicSpriteInit_8: CinematicSpriteInit_8(j); return;
            case Fn.CinematicSpriteInit_9: CinematicSpriteInit_9(j); return;
            case Fn.CinematicSpriteInit_0: CinematicSpriteInit_0(j); return;
            case Fn.CinematicSpriteInit_1: CinematicSpriteInit_1(j); return;
            case Fn.CinematicSpriteInit_2: CinematicSpriteInit_2(j); return;
            case Fn.CinematicSpriteInit_3: CinematicSpriteInit_3(j); return;
            case Fn.CinematicSpriteInit_4: CinematicSpriteInit_4(j); return;
            case Fn.CinematicSpriteInit_5: CinematicSpriteInit_5(j); return;
            case Fn.CinematicSpriteInit_6: CinematicSpriteInit_6(j); return;
            case Fn.SetSomeStuffForSpriteObject_2: SetSomeStuffForSpriteObject_2(j); return;
            case Fn.SetSomeStuffForSpriteObject_3: SetSomeStuffForSpriteObject_3(j); return;
            case Fn.SetSomeStuffForSpriteObject_6: SetSomeStuffForSpriteObject_6(j); return;
            case Fn.SetSomeStuffForSpriteObject_8: SetSomeStuffForSpriteObject_8(j); return;
            case Fn.SetSomeStuffForSpriteObject_10: SetSomeStuffForSpriteObject_10(j); return;
            case Fn.SetSomeStuffForSpriteObject_12: SetSomeStuffForSpriteObject_12(j); return;
            case Fn.SetSomeStuffForSpriteObject_17: SetSomeStuffForSpriteObject_17(j); return;
            case Fn.CinematicFunction_Intro_Func35: CinematicFunction_Intro_Func35(j); return;
            case Fn.CinematicFunction_Intro_Func42: CinematicFunction_Intro_Func42(j); return;
            case Fn.CinematicFunction_Intro_Func46: CinematicFunction_Intro_Func46(j); return;
            case Fn.CinematicFunction_Intro_Func47: CinematicFunction_Intro_Func47(j); return;
            case Fn.CinematicFunction_Intro_Func49: CinematicFunction_Intro_Func49(j); return;
            case Fn.CinematicFunction_Intro_Func57: CinematicFunction_Intro_Func57(j); return;
            case Fn.CinematicFunction_Intro_Func59: CinematicFunction_Intro_Func59(j); return;
            case Fn.CinematicFunction_Intro_Func61: CinematicFunction_Intro_Func61(j); return;
            case Fn.CinematicFunction_Intro_Func63: CinematicFunction_Intro_Func63(j); return;
            case Fn.CinematicFunction_Intro_Func65: CinematicFunction_Intro_Func65(j); return;
            case Fn.CinematicFunction_Intro_Func68: CinematicFunction_Intro_Func68(j); return;
            case Fn.CinematicFunction_Intro_Func71: CinematicFunction_Intro_Func71(j); return;
            case Fn.CinematicFunction_Intro_Func78: CinematicFunction_Intro_Func78(j); return;
            case Fn.CinematicFunction_Intro_Func80: CinematicFunction_Intro_Func80(j); return;
            case Fn.CinematicFunction_Intro_Func81: CinematicFunction_Intro_Func81(j); return;
            case Fn.CinematicFunction_Intro_Func83: CinematicFunction_Intro_Func83(j); return;
            case Fn.CinematicFunction_Intro_Func89: CinematicFunction_Intro_Func89(j); return;
            case Fn.CinematicFunction_Intro_Func92: CinematicFunction_Intro_Func92(j); return;
            case Fn.CinematicFunction_Intro_Func98: CinematicFunction_Intro_Func98(j); return;
            case Fn.CinematicFunction_Intro_Func99: CinematicFunction_Intro_Func99(j); return;
            case Fn.CinematicFunction_Intro_Func100: CinematicFunction_Intro_Func100(j); return;
            case Fn.CinematicFunction_Intro_Func101: CinematicFunction_Intro_Func101(j); return;
            case Fn.CinematicFunction_Intro_Func102: CinematicFunction_Intro_Func102(j); return;
            case Fn.CinematicFunction_Intro_Func104: CinematicFunction_Intro_Func104(j); return;
            case Fn.CinematicFunction_Intro_Func150: CinematicFunction_Intro_Func150(j); return;
            case Fn.CinematicFunction_Intro_Func152: CinematicFunction_Intro_Func152(j); return;
            case Fn.CinematicFunction_Intro_Func153: CinematicFunction_Intro_Func153(j); return;
            case Fn.CinematicFunction_Intro_Func154: CinematicFunction_Intro_Func154(j); return;
            case Fn.CinematicFunction_Intro_Func155: CinematicFunction_Intro_Func155(j); return;
            case Fn.CinematicFunction_Intro_Func156: CinematicFunction_Intro_Func156(j); return;
            case Fn.CinematicFunction_Intro_Func157: CinematicFunction_Intro_Func157(j); return;
            case Fn.CinematicFunction_Intro_Func159: CinematicFunction_Intro_Func159(j); return;
            case Fn.CinematicFunction_Intro_Func161: CinematicFunction_Intro_Func161(j); return;
            case Fn.CinematicFunction_Intro_Func162: CinematicFunction_Intro_Func162(j); return;
            case Fn.CinematicFunction_Intro_Func163: CinematicFunction_Intro_Func163(j); return;
            case Fn.CinematicFunction_Intro_Func164: CinematicFunction_Intro_Func164(j); return;
            case Fn.CinematicFunction_Intro_Func165: CinematicFunction_Intro_Func165(j); return;
            case Fn.CinematicFunction_Intro_Func166: CinematicFunction_Intro_Func166(j); return;
            case Fn.CinematicFunction_Intro_Func167: CinematicFunction_Intro_Func167(j); return;
            case Fn.CinematicFunction_Intro_Func168: CinematicFunction_Intro_Func168(j); return;
            case Fn.CinematicFunction_Intro_Func169: CinematicFunction_Intro_Func169(j); return;
            case Fn.CinematicFunction_Intro_Func170: CinematicFunction_Intro_Func170(j); return;
            case Fn.CinematicFunction_Intro_Func171: CinematicFunction_Intro_Func171(j); return;
            case Fn.CinematicFunction_Intro_Func172: CinematicFunction_Intro_Func172(j); return;
            case Fn.CinematicFunction_Intro_Func173: CinematicFunction_Intro_Func173(j); return;
            case Fn.CinematicFunction_Intro_Func174: CinematicFunction_Intro_Func174(j); return;
            case Fn.CinematicFunction_Intro_Func175: CinematicFunction_Intro_Func175(j); return;
            case Fn.CinematicFunction_Intro_Func176: CinematicFunction_Intro_Func176(j); return;
            case Fn.CinematicFunction_Intro_Func177: CinematicFunction_Intro_Func177(j); return;
            case Fn.CinematicFunction_Intro_Func178: CinematicFunction_Intro_Func178(j); return;
            default: Unreachable(); break;
        }
    }

    public static ushort CallIntroObjectInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.IntroObject_Delete: return IntroObject_Delete(k, j);
            case Fn.IntroObject_Goto: return IntroObject_Goto(k, j);
            case Fn.IntroObject_DecTimerGoto: return IntroObject_DecTimerGoto(k, j);
            case Fn.IntroObject_SetTimer: return IntroObject_SetTimer(k, j);
            case Fn.CinematicFunction_Intro_Func219: return CinematicFunction_Intro_Func219(k, j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void CallCinematicSpriteInit(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.CinematicSpriteInit_7: CinematicSpriteInit_7(j); return;
            case Fn.CinematicSpriteInit_8: CinematicSpriteInit_8(j); return;
            case Fn.CinematicSpriteInit_9: CinematicSpriteInit_9(j); return;
            case Fn.CinematicSpriteInit_0: CinematicSpriteInit_0(j); return;
            case Fn.CinematicSpriteInit_1: CinematicSpriteInit_1(j); return;
            case Fn.CinematicSpriteInit_2: CinematicSpriteInit_2(j); return;
            case Fn.CinematicSpriteInit_3: CinematicSpriteInit_3(j); return;
            case Fn.CinematicSpriteInit_4: CinematicSpriteInit_4(j); return;
            case Fn.CinematicSpriteInit_5: CinematicSpriteInit_5(j); return;
            case Fn.CinematicSpriteInit_6: CinematicSpriteInit_6(j); return;
            case Fn.CinematicFunction_nullsub_116: return;
            default: Unreachable(); break;
        }
    }

    public static ushort CallMode7Instr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.Mode7Instr_Delete: return Mode7Instr_Delete(k, j);
            case Fn.Mode7Instr_SetPreInstr: return Mode7Instr_SetPreInstr(k, j);
            case Fn.Mode7Instr_ClearPreInstr: return Mode7Instr_ClearPreInstr(k, j);
            case Fn.Mode7Instr_Goto: return Mode7Instr_Goto(k, j);
            case Fn.Mode7Instr_DecTimerAndGoto: return Mode7Instr_DecTimerAndGoto(k, j);
            case Fn.Mode7Instr_SetTimer: return Mode7Instr_SetTimer(k, j);
            case Fn.PlayBabyMetroidCry1: return PlayBabyMetroidCry1(k, j);
            case Fn.PlayBabyMetroidCry2: return PlayBabyMetroidCry2(k, j);
            case Fn.PlayBabyMetroidCry3: return PlayBabyMetroidCry3(k, j);
            case Fn.CinematicSetPal1: return CinematicSetPal1(k, j);
            case Fn.CinematicSetPal2: return CinematicSetPal2(k, j);
            case Fn.CinematicSetPal3: return CinematicSetPal3(k, j);
            case Fn.CinematicSetPal4: return CinematicSetPal4(k, j);
            case Fn.sub_8BB51E: return sub_8BB51E(k, j);
            case Fn.EnableCinematicBgTilemapUpdates__0: return EnableCinematicBgTilemapUpdates__0(k, j);
            case Fn.CinematicFunction_Intro_Func21: return CinematicFunction_Intro_Func21(k, j);
            case Fn.CinematicFunction_Intro_ThenWaitInputSetupBabyMetroid: return CinematicFunction_Intro_ThenWaitInputSetupBabyMetroid(k, j);
            case Fn.CinematicFunction_Intro_Func23: return CinematicFunction_Intro_Func23(k, j);
            case Fn.CinematicFunction_Intro_Func25: return CinematicFunction_Intro_Func25(k, j);
            case Fn.CinematicFunction_Intro_Func26: return CinematicFunction_Intro_Func26(k, j);
            case Fn.CinematicFunction_Intro_Func28: return CinematicFunction_Intro_Func28(k, j);
            case Fn.CinematicFunction_Intro_Func29: return CinematicFunction_Intro_Func29(k, j);
            case Fn.CinematicFunction_Intro_Func31: return CinematicFunction_Intro_Func31(k, j);
            case Fn.CinematicFunction_Intro_Func32: return CinematicFunction_Intro_Func32(k, j);
            case Fn.EnableCinematicBgTilemapUpdates__: return EnableCinematicBgTilemapUpdates__(k, j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void CallMode7PreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.CinematicFunction_nullsub_116: return;
            case Fn.CinematicFunction_Intro_Func22: CinematicFunction_Intro_Func22(k); return;
            case Fn.CinematicFunction_Intro_Func24: CinematicFunction_Intro_Func24(k); return;
            case Fn.CinematicFunction_Intro_Func27: CinematicFunction_Intro_Func27(k); return;
            case Fn.CinematicFunction_Intro_Func30: CinematicFunction_Intro_Func30(k); return;
            default: Unreachable(); break;
        }
    }
}
