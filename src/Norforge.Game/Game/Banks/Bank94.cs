// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static int* cur_coll_amt32;
    private static readonly ConstTable<byte> Bank94_kAlignPos_Tab1 = Table<byte>([
        16, 16, 16, 16, 16, 16, 16, 16, 0, 0, 0, 0, 0, 0, 0, 0, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 16,
        16, 16, 16, 16, 16, 16, 16, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16, 15, 14, 13, 12, 11, 10, 9, 9, 10, 11, 12, 13, 14, 15, 16, 16, 14,
        12, 10, 8, 6, 4, 2, 2, 4, 6, 8, 10, 12, 14, 16, 16, 16, 16, 16, 16, 16, 16, 16, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 12, 12, 12, 12, 8, 8, 8, 8, 4, 4, 4, 4, 0, 0, 0,
        0, 14, 14, 12, 12, 10, 10, 8, 8, 6, 6, 4, 4, 2, 2, 0, 0, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        16, 16, 16, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 16, 16, 16, 16, 15, 14, 13, 12, 11, 10, 9, 8,
        7, 6, 5, 4, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16, 16, 16, 16, 16, 16, 16, 16, 16, 15,
        14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 16, 16, 16, 16, 16, 16, 16, 16, 16, 14,
        12, 10, 8, 6, 4, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 4, 6, 8, 10, 12, 14, 16, 16, 16, 15, 15, 15, 14, 14, 14, 13,
        13, 13, 12, 12, 12, 11, 11, 11, 10, 10, 10, 9, 9, 9, 8, 8, 8, 7, 7, 7, 6, 6, 6, 5, 5, 5, 4, 4, 4, 3, 3, 3, 2,
        2, 2, 1, 1, 1, 20, 20, 20, 20, 20, 20, 20, 20, 16, 14, 12, 10, 8, 6, 4, 2, 16, 14, 12, 10, 8, 6, 4, 2, 0, 0,
        0, 0, 0, 0, 0, 0, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 15, 12, 9, 6, 3, 20, 20, 20, 20, 20, 20, 14, 11,
        8, 5, 2, 0, 0, 0, 0, 0, 16, 13, 10, 7, 4, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x94892B);
    private static readonly ConstTable<byte> Bank94_kAlignYPos_Tab0 = Table<byte>([
        8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 16, 16, 16, 16, 16, 16, 16, 16, 0, 0, 0, 0, 0, 0, 0, 0, 16,
        16, 16, 16, 16, 16, 16, 16, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16, 15, 14, 13, 12, 11, 10, 9, 9, 10, 11, 12, 13, 14, 15, 16, 16, 14,
        12, 10, 8, 6, 4, 2, 2, 4, 6, 8, 10, 12, 14, 16, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 12, 12, 12, 12, 8, 8, 8, 8, 4, 4, 4, 4, 0, 0, 0, 0, 14, 14,
        12, 12, 10, 10, 8, 8, 6, 6, 4, 4, 2, 2, 0, 0, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 16, 16, 16, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4,
        3, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16, 16, 16, 16, 16, 16, 16, 16, 16, 15, 14, 13, 12,
        11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 16, 16, 15, 15, 14, 14, 13, 13, 12, 12, 11, 11, 10,
        10, 9, 9, 8, 8, 7, 7, 6, 6, 5, 5, 4, 4, 3, 3, 2, 2, 1, 1, 16, 16, 16, 15, 15, 15, 14, 14, 14, 13, 13, 13, 12,
        12, 12, 11, 11, 11, 10, 10, 10, 9, 9, 9, 8, 8, 8, 7, 7, 7, 6, 6, 6, 5, 5, 5, 4, 4, 4, 3, 3, 3, 2, 2, 2, 1, 1,
        1, 20, 20, 20, 20, 20, 20, 20, 20, 16, 14, 12, 10, 8, 6, 4, 2, 16, 14, 12, 10, 8, 6, 4, 2, 0, 0, 0, 0, 0, 0,
        0, 0, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 15, 12, 9, 6, 3, 20, 20, 20, 20, 20, 20, 14, 11, 8, 5, 2, 0,
        0, 0, 0, 0, 16, 13, 10, 7, 4, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x948B2B);
    private static readonly ConstTable<byte> kTab948E54 = Table<byte>([
        0, 0, 0x80, 0x80, 0, 0x80, 0, 0x80, 0, 0, 0, 0x80, 0, 0x80, 0x80, 0x80, 0x80, 0x80, 0x80, 0x80,
    ], at: 0x948E54);
    private static readonly ConstTable<ushort> kBlockColl_Horiz_Slope_NonSquare_Tab = Table<ushort>([
        0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100, 0, 0x100,
        0, 0x100, 0, 0x100, 0, 0x100, 0x1000, 0xb0, 0x1000, 0xb0, 0, 0x100, 0, 0x100, 0x1000, 0xc0, 0, 0x100, 0x1000,
        0xc0, 0x1000, 0xc0, 0x800, 0xd8, 0x800, 0xd8, 0x600, 0xf0, 0x600, 0xf0, 0x600, 0xf0, 0x4000, 0x80, 0x4000,
        0x80, 0x6000, 0x50, 0x6000, 0x50, 0x6000, 0x50,
    ], at: 0x948586);
    private static readonly delegate*<PostGrappleCollInfo*, ushort>[] kPostGrappleColl_Horiz =
    [
        &ClearCarry_0, &PostGrappleColl_Horiz_Slope, &ClearCarry_0, &ClearCarry_0, &ClearCarry_0, &ClearCarry_0,
        &ClearCarry_0, &ClearCarry_0, &PostGrappleColl_Horiz_Solid, &PostGrappleColl_Horiz_Solid,
        &PostGrappleColl_Horiz_Solid, &PostGrappleColl_Horiz_Solid, &PostGrappleColl_Horiz_Solid,
        &PostGrappleColl_Horiz_Solid, &PostGrappleColl_Horiz_Solid, &PostGrappleColl_Horiz_Solid,
    ];
    private static readonly delegate*<PostGrappleCollInfo*, ushort>[] kPostGrappleColl_Vert =
    [
        &ClearCarry_0, &PostGrappleColl_Vert_Slope, &ClearCarry_0, &ClearCarry_0, &ClearCarry_0, &ClearCarry_0,
        &ClearCarry_0, &ClearCarry_0, &PostGrappleColl_Vert_Solid, &PostGrappleColl_Vert_Solid,
        &PostGrappleColl_Vert_Solid, &PostGrappleColl_Vert_Solid, &PostGrappleColl_Vert_Solid,
        &PostGrappleColl_Vert_Solid, &PostGrappleColl_Vert_Solid, &PostGrappleColl_Vert_Solid,
    ];
    private static readonly delegate*<void>[] kBlockColl_SpikeBlock =
    [
        &BlockColl_SpikeBlock_BTS0, &BlockColl_SpikeBlock_BTS1, &SetCarry_Spikeblk, &BlockColl_SpikeBlock_BTS3,
        &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk,
        &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk, &SetCarry_Spikeblk,
        &SetCarry_Spikeblk, &SetCarry_Spikeblk,
    ];
    private static readonly delegate*<CollInfo*, byte>[] kBlockColl_Horiz_CheckColl =
    [
        &ClearCarry_4, &BlockColl_Horiz_Slope, &ClearCarry_5, &BlockColl_Horiz_SpecialAir, &ClearCarry_4,
        &BlockReact_HorizExt, &ClearCarry_4, &BlockColl_Horiz_BombableAir, &BlockColl_Horiz_SolidShootGrappleBlock,
        &BlockColl_Horiz_Door, &BlockColl_Horiz_SpikeBlock, &BlockColl_Horiz_SpecialBlock,
        &BlockColl_Horiz_SolidShootGrappleBlock, &BlockReact_VertExt, &BlockColl_Horiz_SolidShootGrappleBlock,
        &BlockColl_Horiz_BombBlock,
    ];
    private static readonly delegate*<CollInfo*, byte>[] kBlockColl_Vert_CheckColl =
    [
        &ClearCarry_4, &BlockColl_Vert_Slope, &BlockColl_Vert_SpikeAir, &BlockColl_Vert_SpecialAir, &ClearCarry_4,
        &BlockReact_HorizExt, &ClearCarry_4, &BlockColl_Vert_BombableAir, &BlockColl_Vert_SolidShootGrappleBlock,
        &BlockColl_Vert_Door, &BlockColl_Vert_SpikeBlock, &BlockColl_Vert_SpecialBlock,
        &BlockColl_Vert_SolidShootGrappleBlock, &BlockReact_VertExt, &BlockColl_Vert_SolidShootGrappleBlock,
        &BlockColl_Vert_BombBlock,
    ];
    private static readonly delegate*<void>[] kBlockInsideReact_SpikeAir =
    [
        &ClearCarry_8, &ClearCarry_8, &BlockInsideReact_SpikeAir_BTS2, &nullsub_165, &nullsub_165, &nullsub_165,
        &nullsub_165, &nullsub_165, &nullsub_165, &nullsub_165, &nullsub_165, &nullsub_165, &nullsub_165,
        &nullsub_165, &nullsub_165, &nullsub_165,
    ];
    private static readonly ConstTable<ushort> g_off_949B06 = Table<ushort>([
        0x9a06, 0x9a26, 0x9a46, 0x9a66, 0x9a86, 0x9aa6, 0x9ac6, 0x9ae6,
    ], at: 0x949B06);
    private static readonly delegate*<void>[] off_949966 =
    [
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_8,
        &BlockInsideReact_SpecialAir_9, &BlockInsideReact_SpecialAir_10, &BlockInsideReact_SpecialAir_11,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_70,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default, &BlockInsideReact_SpecialAir_Default,
        &BlockInsideReact_SpecialAir_Default,
    ];
    private static readonly ConstTable<byte> kBlockFunc_9C73_Tab0 = Table<byte>([
        3, 20, 0, 10, 40, 1, 5, 30, 0, 10, 40, 1, 20, 80, 0, 20, 80, 1, 20, 80, 0, 20, 80, 1, 30, 100, 0, 30, 100, 1,
        30, 100, 0, 30, 100, 1,
    ]);
    private static readonly ConstTable<sbyte> kBlockFunc_9C73_Tab1 = Table<sbyte>([
        0, 0, 10, 0, 50, 0, 50, 3, 0, -1, 10, 2, 0, -1, 0, -1, 0, -1,
    ]);
    private static readonly delegate*<CollInfo*, byte>[] kBlockBombedReact =
    [
        &ClearCarry_9, &ClearCarry_9, &ClearCarry_9, &ClearCarry_9, &BlockReact_ShootableAir, &BlockReact_HorizExt,
        &ClearCarry_9, &BlockReact_BombableAir, &SetCarry_0, &SetCarry_0, &SetCarry_0, &BlockBombedReact_Special,
        &BlockReact_Shootable, &BlockReact_VertExt, &SetCarry_0, &BlockReact_BombableBlock,
    ];
    private static readonly ConstTable<short> kSinCosTable8bit_Sext = Table<short>([
        -256, -255, -255, -255, -254, -254, -253, -252, -251, -249, -248, -246, -244, -243, -241, -238, -236, -234,
        -231, -228, -225, -222, -219, -216, -212, -209, -205, -201, -197, -193, -189, -185, -181, -176, -171, -167,
        -162, -157, -152, -147, -142, -136, -131, -126, -120, -115, -109, -103, -97, -92, -86, -80, -74, -68, -62,
        -56, -49, -43, -37, -31, -25, -18, -12, -6, 0, 6, 12, 18, 25, 31, 37, 43, 49, 56, 62, 68, 74, 80, 86, 92, 97,
        103, 109, 115, 120, 126, 131, 136, 142, 147, 152, 157, 162, 167, 171, 176, 181, 185, 189, 193, 197, 201, 205,
        209, 212, 216, 219, 222, 225, 228, 231, 234, 236, 238, 241, 243, 244, 246, 248, 249, 251, 252, 253, 254, 254,
        255, 255, 255, 256, 255, 255, 255, 254, 254, 253, 252, 251, 249, 248, 246, 244, 243, 241, 238, 236, 234, 231,
        228, 225, 222, 219, 216, 212, 209, 205, 201, 197, 193, 189, 185, 181, 176, 171, 167, 162, 157, 152, 147, 142,
        136, 131, 126, 120, 115, 109, 103, 97, 92, 86, 80, 74, 68, 62, 56, 49, 43, 37, 31, 25, 18, 12, 6, 0, -6, -12,
        -18, -25, -31, -37, -43, -49, -56, -62, -68, -74, -80, -86, -92, -97, -103, -109, -115, -120, -126, -131,
        -136, -142, -147, -152, -157, -162, -167, -171, -176, -181, -185, -189, -193, -197, -201, -205, -209, -212,
        -216, -219, -222, -225, -228, -231, -234, -236, -238, -241, -243, -244, -246, -248, -249, -251, -252, -253,
        -254, -254, -255, -255, -255, -256, -255, -255, -255, -254, -254, -253, -252, -251, -249, -248, -246, -244,
        -243, -241, -238, -236, -234, -231, -228, -225, -222, -219, -216, -212, -209, -205, -201, -197, -193, -189,
        -185, -181, -176, -171, -167, -162, -157, -152, -147, -142, -136, -131, -126, -120, -115, -109, -103, -97,
        -92, -86, -80, -74, -68, -62, -56, -49, -43, -37, -31, -25, -18, -12, -6,
    ]);
    private static readonly ConstTable<ushort> g_word_94AAF7 = Table<ushort>([
        0, 0, 0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x94AAF7);
    private static readonly ConstTable<ushort> g_word_94AB70 = Table<ushort>([
        60, 16, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x94AB70);
    private static readonly delegate*<CollInfo*, byte>[] kBlockReactLut_AB90 =
    [
        &ClearCarry_10, &SetCarry_3, &BlockReact_AA64_SpikeAir, &ClearCarry_10, &ClearCarry_10, &BlockReact_HorizExt,
        &ClearCarry_10, &ClearCarry_10, &SetCarry_3, &SetCarry_3, &BlockReact_AA64_SpikeBlock, &SetCarry_3,
        &SetCarry_3, &BlockReact_VertExt, &SetCarry_3, &SetCarry_3,
    ];
    private static ushort* kBlockShotBombedReactionShootablePlm => (ushort*)RomPtr(0x949EA6);
    private static ushort* kPlmHeaderDefPtrs => (ushort*)RomPtr(0x949139);
    private static ushort* off_9492D9 => (ushort*)RomPtr(0x9492D9);
    private static ushort* off_9492E9 => (ushort*)RomPtr(0x9492E9);
    private static ushort* off_94936B => (ushort*)RomPtr(0x94936B);

    public static ushort PostGrappleColl_Horiz_Slope_NonSquare(PostGrappleCollInfo* pgci, ushort k)  // 0x948000
    {
        if ((samus_collision_direction & 1) == 0)
        {
            if (samus_x_pos >> 4 != SnesModulus(cur_block_index, (byte)room_width_in_blocks))
                return 0xffff;
            if ((BTS[k] & 0x40) == 0)
                return PostGrappleColl_Horiz_Solid(pgci);
            ushort v3 = (ushort)(samus_y_pos ^ ((BTS[k] & 0x80) != 0 ? 0xF : 0));
            ushort v4 = (ushort)(16 * (BTS[k] & 0x1F) + (v3 & 0xF));
            short result = (short)((Bank94_kAlignPos_Tab1[v4] & 0x1F) - (pgci->pgci_r32 & 0xF) - 1);
            return (ushort)(result >= 0 ? result : -1);
        }
        else
        {
            if (samus_x_pos >> 4 != SnesModulus(cur_block_index, (byte)room_width_in_blocks))
                return 0xffff;
            if ((BTS[k] & 0x40) != 0)
                return PostGrappleColl_Horiz_Solid(pgci);
            ushort v6 = (ushort)(samus_y_pos ^ ((BTS[k] & 0x80) != 0 ? 0xF : 0));
            ushort v7 = (ushort)(16 * (BTS[k] & 0x1F) + (v6 & 0xF));
            short result = (short)((Bank94_kAlignPos_Tab1[v7] & 0x1F) - (pgci->pgci_r32 & 0xF) - 1);
            return (ushort)(result <= 0 ? ~result : -1);
        }
    }

    public static ushort PostGrappleColl_Vert_Slope_NonSquare(PostGrappleCollInfo* pgci, ushort k)  // 0x9480E0
    {
        if ((samus_collision_direction & 1) == 0)
        {
            ushort mod_2 = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
            if (samus_x_pos >> 4 != mod_2)
                return 0xffff;
            ushort temp_collision_DD4_2 = (ushort)(pgci->pgci_r32 & 0xF);
            if ((BTS[k] & 0x80) == 0)
                return PostGrappleColl_Vert_Solid(pgci);
            ushort v4 = (ushort)(samus_x_pos ^ ((BTS[k] & 0x40) != 0 ? 0xf : 0));
            ushort v5 = (ushort)(16 * (BTS[k] & 0x1F) + (v4 & 0xF));
            ushort result = (ushort)((Bank94_kAlignYPos_Tab0[v5] & 0x1F) - temp_collision_DD4_2 - 1);
            return (ushort)((short)result >= 0 ? result : -1);
        }
        ushort mod = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
        if (samus_x_pos >> 4 != mod)
            return 0xffff;
        ushort temp_collision_DD4 = (ushort)(pgci->pgci_r32 & 0xF);
        if ((BTS[k] & 0x80) != 0)
            return PostGrappleColl_Vert_Solid(pgci);
        ushort v8 = (ushort)(samus_x_pos ^ ((BTS[k] & 0x40) != 0 ? 0xf : 0));
        ushort v9 = (ushort)(16 * (BTS[k] & 0x1F) + (v8 & 0xF));
        ushort v10 = (ushort)((Bank94_kAlignYPos_Tab0[v9] & 0x1F) - temp_collision_DD4 - 1);
        return (ushort)((short)v10 <= 0 ? ~v10 : -1);
    }

    public static ushort PostGrappleColl_Horiz_Slope_Square(PostGrappleCollInfo* pgci, ushort k)  // 0x9481B8
    {
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v1 = 0;
        temp_collision_DD4 = (ushort)(4 * (BTS[k] & 0x1F));
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v1 = (ushort)(temp_collision_DD4 + (temp_collision_DD6 ^ (pgci->pgci_r32 & 8) >> 3));
        if (pgci->pgci_r26 == 0)
        {
            if ((samus_y_radius + samus_y_pos - 1 & 8) == 0)
            {
                if (kTab948E54[v1] == 0)
                    return 0xffff;
                goto LABEL_10;
            }
            goto LABEL_7;
        }
        if (!(pgci->pgci_r26 != pgci->pgci_r28 || (samus_y_pos - samus_y_radius & 8) == 0))
            goto end_1;
        LABEL_7:
        if (kTab948E54[v1] != 0)
            goto LABEL_10;
        end_1:
        ;
        if (kTab948E54[v1 ^ 2] == 0)
            return 0xffff;
        LABEL_10:
        if ((samus_collision_direction & 1) != 0)
            return (ushort)(pgci->pgci_r32 & 7);
        else
            return (ushort)(pgci->pgci_r32 & 7 ^ 7);
    }

    public static ushort PostGrappleColl_Vertical_Slope_Square(PostGrappleCollInfo* pgci, ushort k)  // 0x948230
    {
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v1 = 0;
        temp_collision_DD4 = (ushort)(4 * (BTS[k] & 0x1F));
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v1 = (ushort)(temp_collision_DD4 + (temp_collision_DD6 ^ (pgci->pgci_r32 & 8) >> 2));
        if (pgci->pgci_r26 == 0)
        {
            if ((samus_x_radius + samus_x_pos - 1 & 8) == 0)
            {
                if (kTab948E54[v1] == 0)
                    return 0xffff;
                goto LABEL_10;
            }
            goto LABEL_7;
        }
        if (!(pgci->pgci_r26 != pgci->pgci_r28 || (samus_x_pos - samus_x_radius & 8) == 0))
            goto end_1;
        LABEL_7:
        if (kTab948E54[v1] != 0)
            goto LABEL_10;
        end_1:
        ;
        if (kTab948E54[v1 ^ 1] == 0)
            return 0xffff;
        LABEL_10:
        if ((samus_collision_direction & 1) != 0)
            return (ushort)(pgci->pgci_r32 & 7);
        else
            return (ushort)(pgci->pgci_r32 & 7 ^ 7);
    }

    public static ushort ClearCarry_0(PostGrappleCollInfo* pgci)  // 0x9482A7
    {
        return 0xffff;
    }

    public static ushort PostGrappleColl_Horiz_Slope(PostGrappleCollInfo* pgci)  // 0x9482A9
    {
        if ((BTS[cur_block_index] & 0x1F) < 5)
            return PostGrappleColl_Horiz_Slope_Square(pgci, cur_block_index);
        else
            return PostGrappleColl_Horiz_Slope_NonSquare(pgci, cur_block_index);
    }

    public static ushort PostGrappleColl_Horiz_Solid(PostGrappleCollInfo* pgci)  // 0x9482BE
    {
        return (ushort)(pgci->pgci_r32 & 0xF);
    }

    public static ushort PostGrappleColl_Vert_Slope(PostGrappleCollInfo* pgci)  // 0x9482C5
    {
        if ((BTS[cur_block_index] & 0x1F) < 5)
            return PostGrappleColl_Vertical_Slope_Square(pgci, cur_block_index);
        else
            return PostGrappleColl_Vert_Slope_NonSquare(pgci, cur_block_index);
    }

    public static ushort PostGrappleColl_Vert_Solid(PostGrappleCollInfo* pgci)  // 0x9482DA
    {
        return (ushort)(pgci->pgci_r32 & 0xF);
    }

    public static ushort PostGrappleColl_Horiz(PostGrappleCollInfo* pgci, ushort k)
    {
        cur_block_index = (ushort)(k >> 1);
        return kPostGrappleColl_Horiz[(level_data[k >> 1] & 0xF000) >> 12](pgci);
    }

    public static ushort PostGrappleColl_Vert(PostGrappleCollInfo* pgci, ushort k)  // 0x948338
    {
        cur_block_index = (ushort)(k >> 1);
        return kPostGrappleColl_Vert[(level_data[k >> 1] & 0xF000) >> 12](pgci);
    }

    public static void PostGrappleCollisionDetect_Right()  // 0x94834F
    {
        short v0;
        short v2;
        samus_collision_direction = 1;
        distance_to_eject_samus_left = 0;
        ushort r28 = Samus_GetYposSpan();
        ushort prod = Mult8x8((byte)((ushort)(samus_y_pos - samus_y_radius) >> 4), (byte)room_width_in_blocks);
        ushort r24 = samus_x_pos;
        ushort R32 = (ushort)(samus_x_radius + samus_x_pos - 1);
        v0 = (short)(R32 >> 4);
        cur_block_index = (ushort)(prod + v0);
        ushort v1 = (ushort)(2 * cur_block_index);
        PostGrappleCollInfo pgci = new PostGrappleCollInfo { pgci_r26 = r28, pgci_r28 = r28, pgci_r32 = R32 };
        do
        {
            v2 = (short)PostGrappleColl_Horiz(&pgci, v1);
            if (v2 >= 0)
            {
                ushort v3 = (ushort)(v2 + 1);
                if (v3 >= distance_to_eject_samus_left)
                    distance_to_eject_samus_left = v3;
            }
            v1 += (ushort)(room_width_in_blocks * 2);
            --pgci.pgci_r26;
        }
        while ((pgci.pgci_r26 & 0x8000) == 0);
    }

    public static void PostGrappleCollisionDetect_Left()  // 0x9483B1
    {
        short v0;
        short v2;
        samus_collision_direction = 0;
        distance_to_eject_samus_right = 0;
        ushort r28 = Samus_GetYposSpan();
        ushort prod = Mult8x8((byte)((ushort)(samus_y_pos - samus_y_radius) >> 4), (byte)room_width_in_blocks);
        ushort r24 = samus_x_pos;
        ushort R32 = (ushort)(samus_x_pos - samus_x_radius);
        v0 = (short)((ushort)(samus_x_pos - samus_x_radius) >> 4);
        cur_block_index = (ushort)(prod + v0);
        ushort v1 = (ushort)(2 * cur_block_index);
        PostGrappleCollInfo pgci = new PostGrappleCollInfo { pgci_r26 = r28, pgci_r28 = r28, pgci_r32 = R32 };
        do
        {
            v2 = (short)PostGrappleColl_Horiz(&pgci, v1);
            if (v2 >= 0)
            {
                ushort v3 = (ushort)(v2 + 1);
                if (v3 >= distance_to_eject_samus_right)
                    distance_to_eject_samus_right = v3;
            }
            v1 += (ushort)(room_width_in_blocks * 2);
            --pgci.pgci_r26;
        }
        while ((pgci.pgci_r26 & 0x8000) == 0);
    }

    public static void PostGrappleCollisionDetect_Down()  // 0x94840F
    {
        short v0;
        short v2;
        samus_collision_direction = 3;
        distance_to_eject_samus_up = 0;
        ushort r28 = Samus_GetXposSpan();
        ushort r24 = samus_y_pos;
        ushort R32 = (ushort)(samus_y_radius + samus_y_pos - 1);
        ushort prod = Mult8x8((byte)(R32 >> 4), (byte)room_width_in_blocks);
        v0 = (short)((ushort)(samus_x_pos - samus_x_radius) >> 4);
        cur_block_index = (ushort)(prod + v0);
        ushort v1 = (ushort)(2 * cur_block_index);
        PostGrappleCollInfo pgci = new PostGrappleCollInfo { pgci_r26 = r28, pgci_r28 = r28, pgci_r32 = R32 };
        do
        {
            v2 = (short)PostGrappleColl_Vert(&pgci, v1);
            if (v2 >= 0)
            {
                ushort v3 = (ushort)(v2 + 1);
                if (v3 >= distance_to_eject_samus_up)
                    distance_to_eject_samus_up = v3;
            }
            v1 += 2;
            --pgci.pgci_r26;
        }
        while ((pgci.pgci_r26 & 0x8000) == 0);
    }

    public static void PostGrappleCollisionDetect_Up()  // 0x94846A
    {
        short v0;
        short v2;
        samus_collision_direction = 2;
        distance_to_eject_samus_down = 0;
        ushort r28 = Samus_GetXposSpan();
        ushort r24 = samus_y_pos;
        ushort R32 = (ushort)(samus_y_pos - samus_y_radius);
        ushort prod = Mult8x8((byte)((ushort)(samus_y_pos - samus_y_radius) >> 4), (byte)room_width_in_blocks);
        v0 = (short)((ushort)(samus_x_pos - samus_x_radius) >> 4);
        cur_block_index = (ushort)(prod + v0);
        ushort v1 = (ushort)(2 * cur_block_index);
        PostGrappleCollInfo pgci = new PostGrappleCollInfo { pgci_r26 = r28, pgci_r28 = r28, pgci_r32 = R32 };
        do
        {
            v2 = (short)PostGrappleColl_Vert(&pgci, v1);
            if (v2 >= 0)
            {
                ushort v3 = (ushort)(v2 + 1);
                if (v3 >= distance_to_eject_samus_down)
                    distance_to_eject_samus_down = v3;
            }
            v1 += 2;
            --pgci.pgci_r26;
        }
        while ((pgci.pgci_r26 & 0x8000) == 0);
    }

    public static void PostGrappleCollisionDetect_X()  // 0x9484C4
    {
        PostGrappleCollisionDetect_Right();
        PostGrappleCollisionDetect_Left();
    }

    public static void PostGrappleCollisionDetect_Y()  // 0x9484CD
    {
        PostGrappleCollisionDetect_Down();
        PostGrappleCollisionDetect_Up();
    }

    public static byte BlockColl_Horiz_Slope_NonSquare(CollInfo* ci)  // 0x9484D6
    {
        if ((current_slope_bts & 0x80) != 0 || ((uint)samus_y_speed << 16 | samus_y_subspeed) != 0)
            return 0;
        ushort v1 = (ushort)(4 * (current_slope_bts & 0x1F));
        ushort v2 = (ushort)(ci->ci_r18_r20 >> 8);
        if (ci->ci_r18_r20 >= 0)
            ci->ci_r18_r20 = (int)Multiply16x16(v2, kBlockColl_Horiz_Slope_NonSquare_Tab[(v1 >> 1) + 1]);
        else
            ci->ci_r18_r20 = -(int)Multiply16x16((ushort)-v2, kBlockColl_Horiz_Slope_NonSquare_Tab[(v1 >> 1) + 1]);
        return 0;
    }

    public static byte BlockColl_Vert_Slope_NonSquare(CollInfo* ci, ushort k)  // 0x9486FE
    {
        if ((samus_collision_direction & 1) != 0)
        {
            if (samus_x_pos >> 4 != SnesModulus(cur_block_index, (byte)room_width_in_blocks))
                return 0;
            if ((BTS[k] & 0x80) != 0)
                return 0;
            ushort v10 = (ushort)((BTS[k] & 0x40) != 0 ? samus_x_pos ^ 0xF : samus_x_pos);
            ushort v11 = (ushort)(16 * (BTS[k] & 0x1F) + (v10 & 0xF));
            short v12 = (short)((Bank94_kAlignYPos_Tab0[v11] & 0x1F) - (samus_y_radius + ci->ci_r24 - 1 & 0xF) - 1);
            if (v12 <= 0)
            {
                short v13 = (short)((ci->ci_r18_r20 >> 16) + v12);
                if (v13 < 0)
                    v13 = 0;
                ci->ci_r18_r20 = v13 << 16;
                return 1;
            }
            else
                return 0;
        }
        else
        {
            if (samus_x_pos >> 4 != SnesModulus(cur_block_index, (byte)room_width_in_blocks))
                return 0;
            if ((BTS[k] & 0x80) == 0)
                return 0;
            ushort v4 = (ushort)((BTS[k] & 0x40) != 0 ? samus_x_pos ^ 0xF : samus_x_pos);
            ushort v5 = (ushort)(16 * (BTS[k] & 0x1F) + (v4 & 0xF));
            short v6 = (short)((Bank94_kAlignYPos_Tab0[v5] & 0x1F) - (ci->ci_r24 - samus_y_radius & 0xF ^ 0xF) - 1);
            if (v6 <= 0)
            {
                short v7 = (short)((ci->ci_r18_r20 >> 16) + v6);
                if (v7 < 0)
                    v7 = 0;
                ci->ci_r18_r20 = v7 << 16;
                return 1;
            }
            else
                return 0;
        }
    }

    public static void Samus_AlignYPosSlope()  // 0x9487F4
    {
        if ((enable_horiz_slope_coll & 2) == 0)
            return;
        ushort r26 = samus_x_pos;
        ushort R28 = (ushort)(samus_y_radius + samus_y_pos - 1);
        CalculateBlockAt(r26, R28, 0, 0);
        if ((level_data[cur_block_index] & 0xF000) == 4096 && (BTS[cur_block_index] & 0x1F) >= 5)
        {
            ushort temp_collision_DD4 = (ushort)(samus_y_radius + samus_y_pos - 1 & 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[cur_block_index] & 0x1F));
            byte v0 = BTS[cur_block_index];
            if ((v0 & 0x80) == 0)
            {
                ushort v1 = (ushort)((v0 & 0x40) != 0 ? samus_x_pos ^ 0xF : samus_x_pos);
                ushort v2 = (ushort)((Bank94_kAlignYPos_Tab0[temp_collision_DD6 + (v1 & 0xF)] & 0x1F) - temp_collision_DD4 - 1);
                if ((short)v2 < 0)
                {
                    samus_y_pos += v2;
                    samus_pos_adjusted_by_slope_flag = 1;
                }
            }
        }
        r26 = samus_x_pos;
        R28 = (ushort)(samus_y_pos - samus_y_radius);
        CalculateBlockAt(r26, R28, 0, 0);
        if ((level_data[cur_block_index] & 0xF000) == 4096 && (BTS[cur_block_index] & 0x1F) >= 5)
        {
            ushort temp_collision_DD4 = (ushort)(samus_y_pos - samus_y_radius & 0xF ^ 0xF);
            ushort temp_collision_DD6 = (ushort)(16 * (BTS[cur_block_index] & 0x1F));
            byte v3 = BTS[cur_block_index];
            if ((v3 & 0x80) != 0)
            {
                ushort v4 = (ushort)((v3 & 0x40) != 0 ? samus_x_pos ^ 0xF : samus_x_pos);
                ushort v6 = (ushort)((Bank94_kAlignYPos_Tab0[temp_collision_DD6 + (v4 & 0xF)] & 0x1F) - temp_collision_DD4 - 1);
                if ((short)v6 <= 0)
                {
                    samus_y_pos -= v6;
                    samus_pos_adjusted_by_slope_flag = 1;
                }
            }
        }
    }

    public static byte BlockColl_Horiz_Slope_Square(CollInfo* ci, ushort a, ushort k)  // 0x948D2B
    {
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v2 = 0;
        short v5 = 0;
        short v4 = 0;
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v2 = (ushort)(4 * a + (temp_collision_DD6 ^ (ci->ci_r32 & 8) >> 3));
        if (ci->ci_r26 == 0)
        {
            if ((samus_y_radius + samus_y_pos - 1 & 8) == 0)
            {
                if (kTab948E54[v2] == 0)
                    return 0;
                goto LABEL_10;
            }
            goto LABEL_7;
        }
        if (!(ci->ci_r26 != ci->ci_r28 || (samus_y_pos - samus_y_radius & 8) == 0))
            goto end_1;
        LABEL_7:
        if (kTab948E54[v2] != 0)
            goto LABEL_10;
        end_1:
        ;
        if (kTab948E54[v2 ^ 2] == 0)
            return 0;
        LABEL_10:
        if (ci->ci_r18_r20 < 0)
        {
            v5 = (short)(samus_x_radius + (ci->ci_r32 | 7) + 1 - samus_x_pos);
            if (v5 >= 0)
                v5 = 0;
            ci->ci_r18_r20 = v5 << 16;
            samus_x_subpos = 0;
        }
        else
        {
            v4 = (short)((ci->ci_r32 & 0xFFF8) - samus_x_radius - samus_x_pos);
            if (v4 < 0)
                v4 = 0;
            ci->ci_r18_r20 = v4 << 16;
            samus_x_subpos = 0xffff;
        }
        return 1;
    }

    public static byte BlockColl_Vert_Slope_Square(CollInfo* ci, ushort a, ushort k)  // 0x948DBD
    {
        ushort temp_collision_DD4 = 0;
        ushort temp_collision_DD6 = 0;
        ushort v2 = 0;
        short v5 = 0;
        short v4 = 0;
        temp_collision_DD4 = (ushort)(4 * a);
        temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        v2 = (ushort)(4 * a + (temp_collision_DD6 ^ (ci->ci_r32 & 8) >> 2));
        if (ci->ci_r26 == 0)
        {
            if ((samus_x_radius + samus_x_pos - 1 & 8) == 0)
            {
                if (kTab948E54[v2] == 0)
                    return 0;
                goto LABEL_10;
            }
            goto LABEL_7;
        }
        if (!(ci->ci_r26 != ci->ci_r28 || (samus_x_pos - samus_x_radius & 8) == 0))
            goto end_1;
        LABEL_7:
        if (kTab948E54[v2] != 0)
            goto LABEL_10;
        end_1:
        ;
        if (kTab948E54[v2 ^ 1] == 0)
            return 0;
        LABEL_10:
        if (ci->ci_r18_r20 < 0)
        {
            v5 = (short)(samus_y_radius + (ci->ci_r32 | 7) + 1 - samus_y_pos);
            if (v5 >= 0)
                v5 = 0;
            ci->ci_r18_r20 = v5 << 16;
            samus_y_subpos = 0;
            return 1;
        }
        else
        {
            v4 = (short)((ci->ci_r32 & 0xFFF8) - samus_y_radius - samus_y_pos);
            if (v4 < 0)
                v4 = 0;
            ci->ci_r18_r20 = v4 << 16;
            samus_y_subpos = 0xffff;
            samus_pos_adjusted_by_slope_flag = 1;
            return 1;
        }
    }

    public static void BlockColl_SpikeBlock_BTS0()  // 0x948E83
    {
        if ((area_index != 3 || (CheckBossBitForCurArea(1) & 1) != 0) && samus_invincibility_timer == 0)
        {
            samus_invincibility_timer = Code(0x948E99, 60);
            samus_knockback_timer = Code(0x948E9F, 10);
            samus_periodic_damage += Code(0x948EB2, 60);
            knockback_x_dir = (ushort)(((samus_pose_x_dir ^ 0xC) & 8) != 0 ? 1 : 0);
        }
    }

    public static void BlockColl_SpikeBlock_BTS1()  // 0x948ECF
    {
        if (samus_invincibility_timer == 0)
        {
            samus_invincibility_timer = Code(0x948ED4, 60);
            samus_knockback_timer = Code(0x948EDA, 10);
            samus_periodic_damage += 16;
            knockback_x_dir = (ushort)(((samus_pose_x_dir ^ 0xC) & 8) != 0 ? 1 : 0);
        }
    }

    public static void BlockColl_SpikeBlock_BTS3()  // 0x948F0A
    {
        if (samus_invincibility_timer == 0)
        {
            samus_invincibility_timer = Code(0x948F0F, 60);
            samus_knockback_timer = Code(0x948F15, 10);
            samus_periodic_damage += Code(0x948F28, 16);
            knockback_x_dir = (ushort)(((samus_pose_x_dir ^ 0xC) & 8) != 0 ? 1 : 0);
        }
    }

    public static byte ClearCarry_4(CollInfo* ci)  // 0x948F47
    {
        return 0;
    }

    public static byte BlockColl_Horiz_SolidShootGrappleBlock(CollInfo* ci)  // 0x948F49
    {
        if (ci->ci_r18_r20 < 0)
        {
            short v2 = (short)(samus_x_radius + (ci->ci_r32 | 0xF) + 1 - samus_x_pos);
            if (v2 >= 0)
                v2 = 0;
            ci->ci_r18_r20 = v2 << 16;
            samus_x_subpos = 0;
            return 1;
        }
        else
        {
            short v0 = (short)((ci->ci_r32 & 0xFFF0) - samus_x_radius - samus_x_pos);
            if (v0 < 0)
                v0 = 0;
            ci->ci_r18_r20 = v0 << 16;
            samus_x_subpos = 0xffff;
            return 1;
        }
    }

    public static byte BlockColl_Vert_SolidShootGrappleBlock(CollInfo* ci)  // 0x948F82
    {
        if (ci->ci_r18_r20 < 0)
        {
            short v2 = (short)(samus_y_radius + (ci->ci_r32 | 0xF) + 1 - samus_y_pos);
            if (v2 >= 0)
                v2 = 0;
            ci->ci_r18_r20 = v2 << 16;
            samus_y_subpos = 0;
            return 1;
        }
        else
        {
            short v0 = (short)((ci->ci_r32 & 0xFFF0) - samus_y_radius - samus_y_pos);
            if (v0 < 0)
                v0 = 0;
            ci->ci_r18_r20 = v0 << 16;
            samus_y_subpos = 0xffff;
            return 1;
        }
    }

    public static byte BlockColl_Horiz_Slope(CollInfo* ci)  // 0x948FBB
    {
        ushort v0 = (ushort)(BTS[cur_block_index] & 0x1F);
        if (v0 < 5)
            return BlockColl_Horiz_Slope_Square(ci, v0, cur_block_index);
        current_slope_bts = BTS[cur_block_index];
        return BlockColl_Horiz_Slope_NonSquare(ci);
    }

    public static byte BlockColl_Vert_Slope(CollInfo* ci)  // 0x948FDA
    {
        ushort v0 = (ushort)(BTS[cur_block_index] & 0x1F);
        if (v0 < 5)
            return BlockColl_Vert_Slope_Square(ci, v0, cur_block_index);
        current_slope_bts = BTS[cur_block_index];
        return BlockColl_Vert_Slope_NonSquare(ci, cur_block_index);
    }

    public static byte ClearCarry_5(CollInfo* ci)  // 0x949018
    {
        return 0;
    }

    public static byte BlockColl_Vert_SpikeAir(CollInfo* ci)  // 0x94901A
    {
        return 0;
    }

    public static void SetCarry_Spikeblk()
    {
    }

    public static byte BlockColl_Horiz_SpikeBlock(CollInfo* ci)
    {
        if (BTS[cur_block_index] < kBlockColl_SpikeBlock.Length)
            kBlockColl_SpikeBlock[BTS[cur_block_index]]();
        return BlockColl_Horiz_SolidShootGrappleBlock(ci);
    }

    public static byte BlockColl_Vert_SpikeBlock(CollInfo* ci)  // 0x94905D
    {
        if (BTS[cur_block_index] < kBlockColl_SpikeBlock.Length)
            kBlockColl_SpikeBlock[BTS[cur_block_index]]();
        return BlockColl_Vert_SolidShootGrappleBlock(ci);
    }

    public static byte BlockColl_Horiz_SpecialAir(CollInfo* ci)  // 0x94906F
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* v2 = (ushort*)RomPtr(0x94, off_9492D9[area_index]);
            return (byte)(SpawnPLM(v2[v0 & 0x7f]) & 1);
        }
        else
        {
            SpawnPLM(kPlmHeaderDefPtrs[v0]);
            return 0;
        }
    }

    public static byte BlockColl_Vert_SpecialAir(CollInfo* ci)  // 0x94909D
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* v2 = (ushort*)RomPtr(0x94, off_9492D9[area_index]);
            return (byte)(SpawnPLM(v2[v0 & 0x7f]) & 1);
        }
        else
        {
            SpawnPLM(kPlmHeaderDefPtrs[v0]);
            return 0;
        }
    }

    public static byte BlockColl_Horiz_SpecialBlock(CollInfo* ci)  // 0x9490CB
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* v2 = (ushort*)RomPtr(0x94, off_9492E9[area_index]);
            byte v4 = (byte)(SpawnPLM(v2[v0 & 0x7f]) & 1);
            if (v4 != 0)
                return BlockColl_Horiz_SolidShootGrappleBlock(ci);
            return v4;
        }
        else
        {
            byte v1 = (byte)(SpawnPLM(kPlmHeaderDefPtrs[v0]) & 1);
            if (v1 != 0)
                return BlockColl_Horiz_SolidShootGrappleBlock(ci);
            return v1;
        }
    }

    public static byte BlockColl_Vert_SpecialBlock(CollInfo* ci)  // 0x949102
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* v3 = (ushort*)RomPtr(0x94, off_9492E9[area_index]);
            byte v4 = (byte)(SpawnPLM(v3[v0 & 0x7F]) & 1);
            if (v4 != 0)
                return BlockColl_Vert_SolidShootGrappleBlock(ci);
            return v4;
        }
        else
        {
            byte v1 = (byte)(SpawnPLM(kPlmHeaderDefPtrs[v0]) & 1);
            if (v1 != 0)
                return BlockColl_Vert_SolidShootGrappleBlock(ci);
            return v1;
        }
    }

    public static byte BlockColl_Horiz_BombableAir(CollInfo* ci)  // 0x9492F9
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) == 0)
            SpawnPLM(off_94936B[v0]);
        return 0;
    }

    public static byte BlockColl_Vert_BombableAir(CollInfo* ci)  // 0x949313
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) == 0)
            SpawnPLM(off_94936B[v0]);
        return 0;
    }

    public static byte BlockColl_Horiz_BombBlock(CollInfo* ci)  // 0x94932D
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
            return BlockColl_Horiz_SolidShootGrappleBlock(ci);
        byte v1 = (byte)(SpawnPLM(off_94936B[v0]) & 1);
        if (v1 != 0)
            return BlockColl_Horiz_SolidShootGrappleBlock(ci);
        else
            return v1;
    }

    public static byte BlockColl_Vert_BombBlock(CollInfo* ci)  // 0x94934C
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
            return BlockColl_Vert_SolidShootGrappleBlock(ci);
        byte v1 = (byte)(SpawnPLM(off_94936B[v0]) & 1);
        if (v1 != 0)
            return BlockColl_Vert_SolidShootGrappleBlock(ci);
        else
            return v1;
    }

    public static byte BlockColl_Horiz_Door(CollInfo* ci)  // 0x94938B
    {
        door_transition_function = Low(Fn.DoorTransitionFunction_HandleElevator);
        byte door_bts = BTS[cur_block_index];
        ushort v0 = *(ushort*)RomPtr(0x8F, (ushort)(door_list_pointer + 2 * (door_bts & 0x7F)));
        if ((get_DoorDef(v0)->room_definition_ptr & 0x8000) == 0)
        {
            if (samus_pose < kGameState_9_HitDoorBlock)
                elevator_flags = 1;
            return BlockColl_Horiz_SolidShootGrappleBlock(ci);
        }
        else
        {
            door_def_ptr = v0;
            game_state = kGameState_9_HitDoorBlock;
            return 0;
        }
    }

    public static byte BlockColl_Vert_Door(CollInfo* ci)  // 0x9493CE
    {
        door_transition_function = Low(Fn.DoorTransitionFunction_HandleElevator);
        byte door_bts = BTS[cur_block_index];
        ushort v0 = *(ushort*)RomPtr(0x8F, (ushort)(door_list_pointer + 2 * (door_bts & 0x7F)));
        if ((get_DoorDef(v0)->room_definition_ptr & 0x8000) == 0)
        {
            if (samus_pose < kPose_09_MoveR_NoAim)
                elevator_flags = 1;
            return BlockColl_Vert_SolidShootGrappleBlock(ci);
        }
        else
        {
            door_def_ptr = v0;
            game_state = kPose_09_MoveR_NoAim;
            return 0;
        }
    }

    public static byte BlockReact_HorizExt(CollInfo* ci)  // 0x949411
    {
        if (BTS[cur_block_index] != 0)
        {
            cur_block_index += (ushort)(sbyte)BTS[cur_block_index];
            return 0xff;
        }
        return 0;
    }

    public static byte BlockReact_VertExt(CollInfo* ci)  // 0x949447
    {
        if (BTS[cur_block_index] != 0)
        {
            cur_block_index += (ushort)((sbyte)BTS[cur_block_index] * room_width_in_blocks);
            return 0xff;
        }
        return 0;
    }

    public static ushort Samus_GetYposSpan()  // 0x949495
    {
        ushort r26 = (ushort)(samus_y_pos - samus_y_radius & 0xFFF0);
        r26 = (ushort)((ushort)(samus_y_radius + samus_y_pos - 1 - r26) >> 4);
        return r26;
    }

    public static ushort Samus_GetXposSpan()  // 0x9494B5
    {
        ushort r26 = (ushort)(samus_x_pos - samus_x_radius & 0xFFF0);
        r26 = (ushort)((ushort)(samus_x_radius + samus_x_pos - 1 - r26) >> 4);
        return r26;
    }

    public static byte BlockColl_Horiz_CheckColl(CollInfo* ci, ushort k)
    {
        byte rv;
        cur_block_index = (ushort)(k >> 1);
        cur_coll_amt32 = &ci->ci_r18_r20;
        do
            rv = kBlockColl_Horiz_CheckColl[(level_data[cur_block_index] & 0xF000) >> 12](ci);
        while ((rv & 0x80) != 0);
        cur_coll_amt32 = null;
        return rv;
    }

    public static byte BlockColl_Vert_CheckColl(CollInfo* ci, ushort k)  // 0x94952C
    {
        byte rv;
        cur_block_index = (ushort)(k >> 1);
        cur_coll_amt32 = &ci->ci_r18_r20;
        do
            rv = kBlockColl_Vert_CheckColl[(level_data[cur_block_index] & 0xF000) >> 12](ci);
        while ((rv & 0x80) != 0);
        cur_coll_amt32 = null;
        return rv;
    }

    public static Pair_Bool_Amt BlockColl_Handle_Horiz(int amt)  // 0x949543
    {
        ushort r28 = Samus_GetYposSpan();
        ushort prod = Mult8x8((byte)((ushort)(samus_y_pos - samus_y_radius) >> 4), (byte)room_width_in_blocks);
        ushort v1;
        ushort v0 = (ushort)((uint)amt + ((uint)samus_x_pos << 16 | samus_x_subpos) >> 16);
        ushort r24 = v0;
        if (amt >= 0)
            v1 = (ushort)(samus_x_radius + v0 - 1);
        else
            v1 = (ushort)(v0 - samus_x_radius);
        ushort v2 = (ushort)(2 * (prod + (v1 >> 4)));
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = r28, ci_r28 = r28, ci_r32 = v1 };
        while ((BlockColl_Horiz_CheckColl(&ci, v2) & 1) == 0)
        {
            v2 += (ushort)(room_width_in_blocks * 2);
            if ((--ci.ci_r26 & 0x8000) != 0)
                return new Pair_Bool_Amt { flag = false, amt = ci.ci_r18_r20 };
        }
        return new Pair_Bool_Amt { flag = true, amt = ci.ci_r18_r20 };
    }

    public static Pair_Bool_Amt BlockColl_Handle_Vert_LeftToRight(int amt)  // 0x94959E
    {
        ushort r28 = Samus_GetXposSpan();
        ushort v0 = (ushort)((uint)amt + ((uint)samus_y_pos << 16 | samus_y_subpos) >> 16);
        ushort v1;
        ushort r24 = v0;
        if (amt >= 0)
            v1 = (ushort)(samus_y_radius + v0 - 1);
        else
            v1 = (ushort)(v0 - samus_y_radius);
        ushort prod = Mult8x8((byte)(v1 >> 4), (byte)room_width_in_blocks);
        ushort v2 = (ushort)((ushort)(samus_x_pos - samus_x_radius) >> 4);
        cur_block_index = (ushort)(prod + v2);
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = r28, ci_r28 = r28, ci_r32 = v1 };
        for (int i = 2 * cur_block_index; (BlockColl_Vert_CheckColl(&ci, (ushort)i) & 1) == 0; i += 2)
            if ((--ci.ci_r26 & 0x8000) != 0)
                return new Pair_Bool_Amt { flag = false, amt = ci.ci_r18_r20 };
        return new Pair_Bool_Amt { flag = true, amt = ci.ci_r18_r20 };
    }

    public static Pair_Bool_Amt BlockColl_Handle_Vert_RightToLeft(int amt)  // 0x9495F5
    {
        ushort r28 = Samus_GetXposSpan();
        ushort r26 = 0;
        ushort v0 = (ushort)((uint)amt + ((uint)samus_y_pos << 16 | samus_y_subpos) >> 16);
        ushort v1;
        ushort r24 = v0;
        if (amt >= 0)
            v1 = (ushort)(samus_y_radius + v0 - 1);
        else
            v1 = (ushort)(v0 - samus_y_radius);
        ushort prod = Mult8x8((byte)(v1 >> 4), (byte)room_width_in_blocks);
        ushort v2 = (ushort)((ushort)(samus_x_radius + samus_x_pos - 1) >> 4);
        cur_block_index = (ushort)(prod + v2);
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = r26, ci_r28 = r28, ci_r32 = v1 };
        for (int i = 2 * cur_block_index; (BlockColl_Vert_CheckColl(&ci, (ushort)i) & 1) == 0; i -= 2)
            if (ci.ci_r28 < ++ci.ci_r26)
                return new Pair_Bool_Amt { flag = false, amt = ci.ci_r18_r20 };
        return new Pair_Bool_Amt { flag = true, amt = ci.ci_r18_r20 };
    }

    public static int WallJumpBlockCollDetect(int amt)  // 0x94967F
    {
        samus_collision_direction |= 0xF;
        flag_samus_in_quicksand = 0;
        Pair_Bool_Amt pair = BlockColl_Handle_Horiz(amt);
        samus_collision_flag = (ushort)(pair.flag ? 1 : 0);
        return pair.amt >= 0 ? pair.amt : -pair.amt;
    }

    public static int CollDetectDueToPoseChange_SingleBlock(int amt)  // 0x9496E3
    {
        samus_collision_direction |= 0xF;
        flag_samus_in_quicksand = 0;
        Pair_Bool_Amt pair = (nmi_frame_counter_word & 1) == 0 ? BlockColl_Handle_Vert_LeftToRight(amt) : BlockColl_Handle_Vert_RightToLeft(amt);
        samus_collision_flag = (ushort)(pair.flag ? 1 : 0);
        return pair.amt >= 0 ? pair.amt : -pair.amt;
    }

    public static int Samus_CollDetectChangedPose(int amt)  // 0x9496AB
    {
        if ((abs16((ushort)(amt >> 16)) & 0xFFF8) == 0)
            return CollDetectDueToPoseChange_SingleBlock(amt);
        int amt_backup = amt;
        amt = CollDetectDueToPoseChange_SingleBlock((short)(amt >> 16 & 0xFFF0 | 8) << 16);
        if (samus_collision_flag != 0)
            return amt;
        return CollDetectDueToPoseChange_SingleBlock(amt_backup);
    }

    public static int Samus_MoveRight_NoSolidColl(int amt)  // 0x94971E
    {
        Pair_Bool_Amt pair;
        samus_collision_flag = (ushort)(amt != 0 && After(flag_samus_in_quicksand = 0, After(pair = BlockColl_Handle_Horiz(amt), After(amt = pair.amt, pair.flag))) ? 1 : 0);
        AddToHiLo(Ptr(ref samus_x_pos), Ptr(ref samus_x_subpos), (uint)amt);
        return amt;
    }

    public static int Samus_MoveDown_NoSolidColl(int amt)  // 0x949763
    {
        if (amt != 0)
        {
            samus_pos_adjusted_by_slope_flag = 0;
            flag_samus_in_quicksand = 0;
            Pair_Bool_Amt pair = (nmi_frame_counter_word & 1) == 0 ? BlockColl_Handle_Vert_LeftToRight(amt) : BlockColl_Handle_Vert_RightToLeft(amt);
            amt = pair.amt;
            if (pair.flag)
            {
                samus_collision_flag = 1;
                AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)amt);
                return amt;
            }
        }
        samus_collision_flag = (ushort)(flag_samus_in_quicksand != 0 ? 1 : 0);
        AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)amt);
        return amt;
    }

    public static byte BlockInsideReact_Slope(CollInfo* ci)  // 0x9497BF
    {
        return 0;
    }

    public static byte BlockInsideReact_ShootableAir(CollInfo* ci)  // 0x9497D0
    {
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
        return 0;
    }

    public static void ClearCarry_8()  // 0x9497D8
    {
    }

    public static void nullsub_165()  // 0x9497D7
    {
    }

    public static void BlockInsideReact_SpikeAir_BTS2()  // 0x949866
    {
        if (samus_contact_damage_index == 0 && samus_invincibility_timer == 0)
        {
            samus_invincibility_timer = Code(0x949870, 60);
            samus_knockback_timer = Code(0x949876, 10);
            samus_periodic_damage += Code(0x949889, 16);
            knockback_x_dir = (ushort)(((*(ushort*)Ptr(ref samus_pose_x_dir) ^ 0xC) & 8) != 0 ? 1 : 0);
        }
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static byte BlockInsideReact_SpikeAir(CollInfo* ci)
    {
        if (BTS[cur_block_index] < kBlockInsideReact_SpikeAir.Length)
            kBlockInsideReact_SpikeAir[BTS[cur_block_index]]();
        return 0;
    }

    public static byte BlockInsideReact_Special_(CollInfo* ci)  // 0x9498DC
    {
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
        return 0;
    }

    public static void BlockInsideReact_SpecialAir_Default()  // 0x9498E3
    {
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static void BlockInsideReact_SpecialAir_8()  // 0x9498EA
    {
        if ((area_index != 3 || (CheckBossBitForCurArea(1) & 1) != 0) && samus_y_speed == 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 2;
        }
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static void BlockInsideReact_SpecialAir_9()  // 0x949910
    {
        if ((area_index != 3 || (CheckBossBitForCurArea(1) & 1) != 0) && samus_y_speed == 0)
        {
            extra_samus_x_subdisplacement = 0;
            extra_samus_x_displacement = 0xfffe;
        }
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static void BlockInsideReact_SpecialAir_10()  // 0x949936
    {
        extra_samus_x_subdisplacement = 0;
        extra_samus_x_displacement = 2;
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static void BlockInsideReact_SpecialAir_11()  // 0x949946
    {
        extra_samus_x_subdisplacement = 0;
        extra_samus_x_displacement = 0xfffe;
        samus_x_speed_table_pointer = addr_kSamusSpeedTable_Normal_X + 12;
    }

    public static void BlockInsideReact_SpecialAir_70()  // 0x949956
    {
        if (inside_block_reaction_samus_point == 1)
            SpawnPLM(addr_kPlmHeader_B6FF);
    }

    public static byte BlockInsideReact_SpecialAir(CollInfo* ci)
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            byte* v3 = RomPtr(0x94, g_off_949B06[area_index]);
            SpawnPLM(*(ushort*)&v3[2 * (v0 & 0x7F)]);
        }
        else
            off_949966[Within(v0, off_949966.Length)]();
        return 0;
    }

    private static readonly delegate*<CollInfo*, byte>[] kSamus_BlockInsideDetection =
    [
        &BlockInsideReact_ShootableAir, &BlockInsideReact_Slope, &BlockInsideReact_SpikeAir,
        &BlockInsideReact_SpecialAir, &BlockInsideReact_ShootableAir, &BlockReact_HorizExt,
        &BlockInsideReact_ShootableAir, &BlockInsideReact_ShootableAir, &BlockInsideReact_Special_,
        &BlockInsideReact_Special_, &BlockInsideReact_Special_, &BlockInsideReact_Special_,
        &BlockInsideReact_Special_, &BlockReact_VertExt, &BlockInsideReact_Special_, &BlockInsideReact_Special_,
    ];
    public static void BlockInsideDetection()  // 0x949B60
    {
        *(ushort*)Ptr(ref samus_x_decel_mult) = 0;
        extra_samus_x_subdisplacement = 0;
        extra_samus_x_displacement = 0;
        extra_samus_y_subdisplacement = 0;
        extra_samus_y_displacement = 0;
        inside_block_reaction_samus_point = 0;
        ushort r26 = samus_x_pos;
        ushort samus_bottom_boundary_position = (ushort)(samus_y_radius + samus_y_pos - 1);
        ushort r28 = (ushort)(samus_y_radius + samus_y_pos - 1);
        CalculateBlockAt(r26, r28, 0, 0);
        CollInfo ci = new CollInfo { ci_r24 = 0, ci_r26 = r26, ci_r28 = r28 };
        byte rv;
        do
            rv = kSamus_BlockInsideDetection[((byte)(level_data[cur_block_index] >> 8) & 0xF0) >> 4](&ci);
        while ((rv & 0x80) != 0);
        inside_block_reaction_samus_point = 1;
        if (((samus_bottom_boundary_position ^ samus_y_pos) & 0xFFF0) != 0)
        {
            r26 = samus_x_pos;
            r28 = samus_y_pos;
            CalculateBlockAt(r26, r28, 0, 0);
            CollInfo ci_2 = new CollInfo { ci_r24 = 0, ci_r26 = r26, ci_r28 = r28 };
            do
                rv = kSamus_BlockInsideDetection[((byte)(level_data[cur_block_index] >> 8) & 0xF0) >> 4](&ci_2);
            while ((rv & 0x80) != 0);
        }
        inside_block_reaction_samus_point = 2;
        if (((samus_bottom_boundary_position ^ (ushort)(samus_y_pos - samus_y_radius)) & 0xFFF0) != 0 && ((samus_y_pos ^ (samus_bottom_boundary_position ^ (ushort)(samus_y_pos - samus_y_radius)) & 0xFFF0) & 0xFFF0) != 0)
        {
            r26 = samus_x_pos;
            r28 = (ushort)(samus_y_pos - samus_y_radius);
            CalculateBlockAt(r26, r28, 0, 0);
            CollInfo ci_3 = new CollInfo { ci_r24 = 0, ci_r26 = r26, ci_r28 = r28 };
            do
                rv = kSamus_BlockInsideDetection[((byte)(level_data[cur_block_index] >> 8) & 0xF0) >> 4](&ci_3);
            while ((rv & 0x80) != 0);
        }
    }

    public static void CalculateBlockAt(ushort r26, ushort r28, ushort r30, ushort r32)  // 0x949C1D
    {
        short v0;
        short v1;
        ushort temp_collision_DD4;
        v0 = (short)(r30 + r26);
        if ((short)(r30 + r26) >= 0 && Sign16(v0 - 4096) && After(temp_collision_DD4 = (ushort)((ushort)(v0 & 0xFFF0) >> 4), After(v1 = (short)(r32 + r28), (short)(r32 + r28) >= 0)) && Sign16(v1 - 4096))
        {
            ushort RegWord = (ushort)((ushort)(v1 & 0xFFF0) >> 4);
            RegWord = Mult8x8((byte)RegWord, (byte)room_width_in_blocks);
            cur_block_index = (ushort)(temp_collision_DD4 + RegWord);
        }
        else
            cur_block_index = 0xffff;
    }

    public static ushort BlockFunc_9C73(ushort v0)
    {
        int v1 = v0 >> 1;
        if ((projectile_type[v1] & 0xF00) != 0)
            return (ushort)kBlockFunc_9C73_Tab1[2 * ((byte)(projectile_type[v1] >> 8) & 0xF) + 1];
        else
        {
            int r18 = projectile_type[v1] & 0xF;
            return kBlockFunc_9C73_Tab0[3 * r18 + 2];
        }
    }

    public static void BombOrPowerBomb_Func1(ushort v0)  // 0x949CAC
    {
        short v2;
        short v3;
        ushort temp_collision_DD2 = BlockFunc_9C73(v0);
        int v1 = v0 >> 1;
        v2 = (short)projectile_x_pos[v1];
        if (v2 >= 0)
        {
            ushort r26 = projectile_x_pos[v1];
            if ((short)((byte)((ushort)v2 >> 8) - room_width_in_scrolls) < 0)
            {
                v3 = (short)projectile_y_pos[v1];
                if (v3 >= 0)
                {
                    ushort R28 = projectile_y_pos[v1];
                    if ((short)((byte)((ushort)v3 >> 8) - room_height_in_scrolls) < 0)
                    {
                        cur_block_index = 0;
                        CalculateBlockAt(r26, R28, 0, 0);
                        CollInfo ci = new CollInfo { ci_r24 = 0, ci_r26 = r26, ci_r28 = R28 };
                        if (temp_collision_DD2 == 2)
                            BlockColl_BombExplosion(&ci, v0);
                        else
                            BlockFunc_A06A(v0);
                    }
                }
            }
        }
    }

    public static ushort BlockColl_GetBlockIndexAbove(ushort k)  // 0x949D34
    {
        return (ushort)(k - room_width_in_blocks - room_width_in_blocks);
    }

    public static ushort BlockColl_GetBlockIndexRight(ushort k)  // 0x949D3E
    {
        return (ushort)(room_width_in_blocks * 2 + k + 1 + 1);
    }

    public static ushort BlockColl_GetBlockIndexLeft(ushort k)  // 0x949D49
    {
        return (ushort)(k - 4);
    }

    public static ushort BlockColl_GetBlockIndexBelow(ushort k)  // 0x949D4E
    {
        return (ushort)(room_width_in_blocks * 2 + k + 1 + 1);
    }

    public static void BlockColl_BombExplosion(CollInfo* ci, ushort k)  // 0x949CF4
    {
        short v2;
        int v1 = k >> 1;
        if (projectile_variables[v1] == 0)
        {
            v2 = (short)projectile_type[v1];
            if ((v2 & 1) == 0)
            {
                projectile_type[v1] = (ushort)(v2 | 1);
                if (cur_block_index != 0xFFFF)
                {
                    ushort v3 = (ushort)(2 * cur_block_index);
                    BlockBombedReact(ci, (ushort)(2 * cur_block_index));
                    ushort idx = BlockColl_GetBlockIndexAbove(v3);
                    BlockBombedReact(ci, idx);
                    ushort idx2 = BlockColl_GetBlockIndexRight(idx);
                    BlockBombedReact(ci, idx2);
                    idx = BlockColl_GetBlockIndexLeft(idx2);
                    BlockBombedReact(ci, idx);
                    idx = BlockColl_GetBlockIndexBelow(idx);
                    BlockBombedReact(ci, idx);
                }
            }
        }
    }

    public static byte ClearCarry_9(CollInfo* ci)  // 0x949D59
    {
        return 0;
    }

    public static byte SetCarry_0(CollInfo* ci)  // 0x949D5B
    {
        return 1;
    }

    public static byte sub_949D5D(CollInfo* ci)  // 0x949D5D
    {
        if ((BTS[cur_block_index] & 0x1F) < 5)
            return 1;
        else
            return BlockShotReactVert_Slope_NonSquare(ci);
    }

    public static byte BlockBombedReact_Special(CollInfo* ci)  // 0x949D71
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* kBlockBombedReact_Region_Plm = (ushort*)RomPtr(0x94, 0x9e44);
            ushort* v2 = (ushort*)RomPtr(0x94, kBlockBombedReact_Region_Plm[area_index]);
            SpawnPLM(v2[v0 & 0x7F]);
        }
        else
        {
            ushort* kBlockBombedReact_Special_Plm = (ushort*)RomPtr(0x94, 0x9dA4);
            SpawnPLM(kBlockBombedReact_Special_Plm[v0]);
        }
        return 1;
    }

    public static byte BlockReact_ShootableAir(CollInfo* ci)  // 0x949E55
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) == 0)
        {
            ushort t = kBlockShotBombedReactionShootablePlm[v0];
            if (t == 0xb974)
            {
                ci->ci_r38 = 0;
                ci->ci_r40 = 0xffff;
            }
            SpawnPLM(t);
        }
        return 0;
    }

    public static byte BlockReact_Shootable(CollInfo* ci)  // 0x949E73
    {
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) != 0)
        {
            ushort* kBlockShotBombGrappleReaction_ShootableBlock_RegionPlm = (ushort*)RomPtr(0x94, 0x9FC6);
            ushort* v2 = (ushort*)RomPtr(0x94, kBlockShotBombGrappleReaction_ShootableBlock_RegionPlm[area_index]);
            SpawnPLM(v2[v0 & 0x7f]);
        }
        else
        {
            ushort t = kBlockShotBombedReactionShootablePlm[v0];
            if (t == 0xb974)
            {
                ci->ci_r38 = 0;
                ci->ci_r40 = 0xffff;
            }
            SpawnPLM(t);
        }
        return 1;
    }

    public static byte BlockReact_BombableAir(CollInfo* ci)  // 0x949FD6
    {
        ushort* kBlockShotBombGrappleReact_BombableBlockPlm = (ushort*)RomPtr(0x94, 0xA012);
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) == 0)
            SpawnPLM(kBlockShotBombGrappleReact_BombableBlockPlm[v0]);
        return 0;
    }

    public static byte BlockReact_BombableBlock(CollInfo* ci)  // 0x949FF4
    {
        ushort* kBlockShotBombGrappleReact_BombableBlockPlm = (ushort*)RomPtr(0x94, 0xA012);
        byte v0 = BTS[cur_block_index];
        if ((v0 & 0x80) == 0)
            SpawnPLM(kBlockShotBombGrappleReact_BombableBlockPlm[v0]);
        return 1;
    }

    public static void BlockBombedReact(CollInfo* ci, ushort v0)
    {
        cur_block_index = (ushort)(v0 >> 1);
        while ((kBlockBombedReact[(level_data[cur_block_index] & 0xF000) >> 12](ci) & 0x80) != 0)
        {
        }
    }

    public static void BlockFunc_A06A(ushort k)  // 0x94A06A
    {
        short v2;
        short v3;
        int v1 = k >> 1;
        v2 = (short)projectile_variables[v1];
        if (v2 != 0)
        {
            if (v2 < 0)
                projectile_variables[v1] = 0;
        }
        else
        {
            ushort r18 = (byte)(power_bomb_explosion_radius >> 8);
            ushort r20 = (ushort)((ushort)(3 * (byte)(power_bomb_explosion_radius >> 8)) >> 2);
            v3 = (short)(power_bomb_explosion_x_pos - (byte)(power_bomb_explosion_radius >> 8));
            if (v3 < 0)
                v3 = 0;
            ushort r22 = (ushort)((ushort)v3 >> 4);
            ushort v4 = (ushort)((ushort)(r18 + power_bomb_explosion_x_pos) >> 4);
            if (v4 >= room_width_in_blocks)
                v4 = (ushort)(room_width_in_blocks - 1);
            ushort r24 = v4;
            ushort v5 = (ushort)(power_bomb_explosion_y_pos - r20);
            if ((short)v5 < 0)
                v5 = 0;
            ushort r26 = (ushort)(v5 >> 4);
            ushort v6 = (ushort)((ushort)(r20 + power_bomb_explosion_y_pos) >> 4);
            if (v6 >= room_height_in_blocks)
                v6 = (ushort)(room_height_in_blocks - 1);
            ushort R28 = v6;
            ushort a = (ushort)(r26 | r22 << 8);
            BlockFunc_A0F4(a, r22, r24, r26, R28);
            BlockFunc_A11A(a, r24, r26, R28);
            BlockFunc_A0F4((ushort)(R28 | r22 << 8), r22, r24, r26, R28);
            BlockFunc_A11A((ushort)(r26 | r24 << 8), r24, r26, R28);
        }
    }

    public static void BlockFunc_A0F4(ushort a, ushort r22, ushort r24, ushort r26, ushort r28)  // 0x94A0F4
    {
        ushort RegWord = Mult8x8((byte)a, (byte)room_width_in_blocks);
        ushort v3 = (ushort)(2 * (RegWord + (byte)(a >> 8)));
        short v4 = (short)(r24 - r22);
        CollInfo ci = new CollInfo { ci_r24 = r24, ci_r26 = r26, ci_r28 = r28 };
        do
        {
            BlockBombedReact(&ci, v3);
            v3 += 2;
        }
        while (--v4 >= 0);
    }

    public static void BlockFunc_A11A(ushort a, ushort r24, ushort r26, ushort r28)  // 0x94A11A
    {
        ushort RegWord = Mult8x8((byte)a, (byte)room_width_in_blocks);
        ushort v3 = (ushort)(2 * (RegWord + (byte)(a >> 8)));
        short v4 = (short)(r28 - r26);
        CollInfo ci = new CollInfo { ci_r24 = r24, ci_r26 = r26, ci_r28 = r28 };
        do
        {
            BlockBombedReact(&ci, v3);
            v3 += (ushort)(room_width_in_blocks * 2);
        }
        while (--v4 >= 0);
    }

    public static byte BlockShotReactHoriz_Slope(CollInfo* ci)  // 0x94A147
    {
        if ((BTS[cur_block_index] & 0x1F) < 5)
            return BlockShotReactVert_Slope_Square(ci, (ushort)(BTS[cur_block_index] & 0x1F), cur_block_index);
        else
            return BlockShotReactVert_Slope_NonSquare(ci);
    }

    public static byte BlockShotReactVert_Slope(CollInfo* ci)  // 0x94A15E
    {
        if ((BTS[cur_block_index] & 0x1F) < 5)
            return BlockShotReactHoriz_Slope_Square(ci, (ushort)(BTS[cur_block_index] & 0x1F), cur_block_index);
        else
            return BlockShotReactHoriz_Slope_NonSquare(ci);
    }

    private static readonly delegate*<CollInfo*, byte>[] kBlockShotReactHoriz =
    [
        &ClearCarry_9, &BlockShotReactHoriz_Slope, &ClearCarry_9, &ClearCarry_9, &BlockReact_ShootableAir,
        &BlockReact_HorizExt, &ClearCarry_9, &BlockReact_BombableAir, &SetCarry_0, &SetCarry_0, &SetCarry_0,
        &SetCarry_0, &BlockReact_Shootable, &BlockReact_VertExt, &SetCarry_0, &BlockReact_BombableBlock,
    ];
    public static byte BlockShotReactHoriz(CollInfo* ci, ushort k)  // 0x94A1B5
    {
        byte v1;
        if (k >= room_size_in_blocks)
            return 1;
        cur_block_index = (ushort)(k >> 1);
        do
            v1 = kBlockShotReactHoriz[(level_data[cur_block_index] & 0xF000) >> 12](ci);
        while ((v1 & 0x80) != 0);
        if (v1 != 0)
            ci->ci_r40--;
        return v1;
    }

    private static readonly delegate*<CollInfo*, byte>[] kBlockShotReactVert =
    [
        &ClearCarry_9, &BlockShotReactVert_Slope, &ClearCarry_9, &ClearCarry_9, &BlockReact_ShootableAir,
        &BlockReact_HorizExt, &ClearCarry_9, &BlockReact_BombableAir, &SetCarry_0, &SetCarry_0, &SetCarry_0,
        &SetCarry_0, &BlockReact_Shootable, &BlockReact_VertExt, &SetCarry_0, &BlockReact_BombableBlock,
    ];
    public static byte BlockShotReactVert(CollInfo* ci, ushort k)  // 0x94A1D6
    {
        byte v1;
        if (k >= room_size_in_blocks)
            return 1;
        cur_block_index = (ushort)(k >> 1);
        do
            v1 = kBlockShotReactVert[(level_data[cur_block_index] & 0xF000) >> 12](ci);
        while ((v1 & 0x80) != 0);
        if (v1 != 0)
            --ci->ci_r40;
        return v1;
    }

    public static ushort BlockGetSomePos1(ushort k)  // 0x94A1F7
    {
        int v1 = k >> 1;
        ushort r38 = (ushort)(projectile_y_pos[v1] - projectile_y_radius[v1] & 0xFFF0);
        return (ushort)((ushort)(projectile_y_radius[v1] + projectile_y_pos[v1] - 1 - r38) >> 4);
    }

    public static ushort BlockGetSomePos2(ushort k)  // 0x94A219
    {
        int v1 = k >> 1;
        ushort r38 = (ushort)(projectile_x_pos[v1] - projectile_x_radius[v1] & 0xFFF0);
        return (ushort)((ushort)(projectile_x_radius[v1] + projectile_x_pos[v1] - 1 - r38) >> 4);
    }

    public static byte BlockCollNoWaveBeamHoriz(ushort k)  // 0x94A23B
    {
        ushort v7;
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_x_speed[v1] << 8;
        ushort some_pos = BlockGetSomePos1(k);
        ushort prod = Mult8x8((byte)((ushort)(projectile_y_pos[v1] - projectile_y_radius[v1]) >> 4), (byte)room_width_in_blocks);
        AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)amt);
        ushort r24 = projectile_x_pos[v1];
        if (amt < 0)
            v7 = (ushort)(projectile_x_pos[v1] - projectile_x_radius[v1]);
        else
            v7 = (ushort)(projectile_x_radius[v1] + projectile_x_pos[v1] - 1);
        ushort R28 = v7;
        ushort v8 = (ushort)(2 * (prod + (v7 >> 4)));
        if (!Sign16(some_pos - 16) || (short)((byte)(R28 >> 8) - room_width_in_scrolls) >= 0)
            return 0;
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = some_pos, ci_r28 = R28, ci_r30 = 0, ci_r38 = some_pos, ci_r40 = some_pos };
        do
        {
            BlockShotReactHoriz(&ci, v8);
            v8 += (ushort)(room_width_in_blocks * 2);
        }
        while ((--ci.ci_r38 & 0x8000) == 0);
        if ((ci.ci_r40 & 0x8000) == 0)
            return 0;
        KillProjectile(k);
        return 1;
    }

    public static byte BlockCollNoWaveBeamVert(ushort k)  // 0x94A2CA
    {
        ushort v7;
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_y_speed[v1] << 8;
        ushort some_pos = BlockGetSomePos2(k);
        AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)amt);
        ushort r24 = projectile_y_pos[v1];
        if (amt < 0)
            v7 = (ushort)(projectile_y_pos[v1] - projectile_y_radius[v1]);
        else
            v7 = (ushort)(projectile_y_radius[v1] + projectile_y_pos[v1] - 1);
        ushort R28 = v7;
        ushort v8 = (ushort)((ushort)(projectile_x_pos[v1] - projectile_x_radius[v1]) >> 4);
        ushort v9 = (ushort)(2 * (Mult8x8((byte)(v7 >> 4), (byte)room_width_in_blocks) + v8));
        if (!Sign16(some_pos - 16) || (short)((byte)(R28 >> 8) - room_height_in_scrolls) >= 0)
            return 0;
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = some_pos, ci_r28 = R28, ci_r30 = 0, ci_r38 = some_pos, ci_r40 = some_pos };
        do
        {
            BlockShotReactVert(&ci, v9);
            v9 += 2;
        }
        while ((--ci.ci_r38 & 0x8000) == 0);
        if ((ci.ci_r40 & 0x8000) == 0)
            return 0;
        KillProjectile(k);
        return 1;
    }

    public static byte BlockCollWaveBeamHoriz(ushort k)  // 0x94A352
    {
        ushort v7;
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_x_speed[v1] << 8;
        ushort some_pos = BlockGetSomePos1(k);
        ushort prod = Mult8x8((byte)((ushort)(projectile_y_pos[v1] - projectile_y_radius[v1]) >> 4), (byte)room_width_in_blocks);
        AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)amt);
        ushort r24 = projectile_x_pos[v1];
        if (amt < 0)
            v7 = (ushort)(projectile_x_pos[v1] - projectile_x_radius[v1]);
        else
            v7 = (ushort)(projectile_x_radius[v1] + projectile_x_pos[v1] - 1);
        ushort R28 = v7;
        ushort v8 = (ushort)(2 * (prod + (v7 >> 4)));
        if (!Sign16(some_pos - 16))
            return 0;
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = some_pos, ci_r28 = R28, ci_r30 = 0, ci_r38 = some_pos, ci_r40 = some_pos };
        byte v9 = (byte)(projectile_y_pos[v1] >> 8);
        if (!Sign8(v9) && (short)(v9 - room_height_in_scrolls) < 0 && (short)((byte)(R28 >> 8) - room_width_in_scrolls) < 0)
            do
            {
                BlockShotReactHoriz(&ci, v8);
                v8 += (ushort)(room_width_in_blocks * 2);
            }
            while ((--ci.ci_r38 & 0x8000) == 0);
        return 0;
    }

    public static byte BlockCollWaveBeamVert(ushort k)  // 0x94A3E4
    {
        ushort v7;
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_y_speed[v1] << 8;
        ushort some_pos = BlockGetSomePos2(k);
        AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)amt);
        ushort r24 = projectile_y_pos[v1];
        if (amt < 0)
            v7 = (ushort)(projectile_y_pos[v1] - projectile_y_radius[v1]);
        else
            v7 = (ushort)(projectile_y_radius[v1] + projectile_y_pos[v1] - 1);
        ushort R28 = v7;
        ushort prod = Mult8x8((byte)(v7 >> 4), (byte)room_width_in_blocks);
        ushort v8 = (ushort)((ushort)(projectile_x_pos[v1] - projectile_x_radius[v1]) >> 4);
        ushort v9 = (ushort)(2 * (prod + v8));
        if (!Sign16(some_pos - 16))
            return 0;
        byte v10 = (byte)(projectile_x_pos[v1] >> 8);
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = some_pos, ci_r28 = R28, ci_r30 = 0, ci_r38 = some_pos, ci_r40 = some_pos };
        if (!Sign8(v10) && (short)(v10 - room_width_in_scrolls) < 0 && (short)((byte)(R28 >> 8) - room_height_in_scrolls) < 0)
            do
            {
                BlockShotReactVert(&ci, v9);
                v9 += 2;
            }
            while ((--ci.ci_r38 & 0x8000) == 0);
        return 0;
    }

    public static byte BlockCollMissileHoriz(ushort k)  // 0x94A46F
    {
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_x_speed[v1] << 8;
        ushort prod = Mult8x8((byte)(projectile_y_pos[v1] >> 4), (byte)room_width_in_blocks);
        AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)amt);
        ushort v3 = projectile_bomb_x_subpos[v1];
        ushort r24 = projectile_x_pos[v1];
        ushort r28 = r24;
        ushort v7 = (ushort)(2 * (prod + (projectile_x_pos[v1] >> 4)));
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = 0, ci_r28 = r28, ci_r30 = 1, ci_r38 = 0 };
        if ((short)((byte)(r24 >> 8) - room_width_in_scrolls) >= 0 || BlockShotReactHoriz(&ci, v7) == 0)
            return 0;
        KillProjectile(k);
        return 1;
    }

    public static byte BlockCollMissileVert(ushort k)  // 0x94A4D9
    {
        int v1 = k >> 1;
        int amt = (short)projectile_bomb_y_speed[v1] << 8;
        AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)amt);
        ushort r24 = projectile_y_pos[v1];
        ushort r28 = r24;
        ushort prod = Mult8x8((byte)(projectile_y_pos[v1] >> 4), (byte)room_width_in_blocks);
        ushort v7 = (ushort)(projectile_x_pos[v1] >> 4);
        ushort v8 = (ushort)(2 * (prod + v7));
        CollInfo ci = new CollInfo { ci_r18_r20 = amt, ci_r24 = r24, ci_r26 = 0, ci_r28 = r28, ci_r30 = 1, ci_r38 = 0 };
        if ((short)((byte)(r24 >> 8) - room_height_in_scrolls) >= 0 || BlockShotReactVert(&ci, v8) == 0)
            return 0;
        KillProjectile(k);
        return 1;
    }

    public static byte BlockShotReact_Slope_NonSquare(CollInfo* ci, ushort j, ushort k)  // 0x94A58F
    {
        ushort v2 = (ushort)(projectile_x_pos[j >> 1] & 0xf ^ ((BTS[k] & 0x40) != 0 ? 0xf : 0));
        ushort v4 = (ushort)(projectile_y_pos[j >> 1] & 0xf ^ ((BTS[k] & 0x80) != 0 ? 0xf : 0));
        ushort v5 = (ushort)(Bank94_kAlignYPos_Tab0[16 * (BTS[k] & 0x1F) + (v2 & 0xF)] & 0x1F);
        if ((short)(v5 - v4) <= 0)
        {
            ci->ci_r38 = 0;
            ci->ci_r40 = 0;
            return 1;
        }
        else
            return 0;
    }

    public static byte BlockShotReactVert_Slope_NonSquare(CollInfo* ci)  // 0x94A543
    {
        ushort v0 = cur_block_index;
        ushort v1 = projectile_index;
        ushort div = SnesDivide(cur_block_index, (byte)room_width_in_blocks);
        if (projectile_y_pos[v1 >> 1] >> 4 == div)
            return BlockShotReact_Slope_NonSquare(ci, v1, v0);
        else
            return 0;
    }

    public static byte BlockShotReactHoriz_Slope_NonSquare(CollInfo* ci)  // 0x94A569
    {
        ushort v0 = cur_block_index;
        ushort v1 = projectile_index;
        ushort mod = SnesModulus(cur_block_index, (byte)room_width_in_blocks);
        if (projectile_x_pos[v1 >> 1] >> 4 == mod)
            return BlockShotReact_Slope_NonSquare(ci, v1, v0);
        else
            return 0;
    }

    private static readonly delegate*<CollInfo*, byte>[] kBlockCollSpreadBomb =
    [
        &ClearCarry_9, &sub_949D5D, &ClearCarry_9, &ClearCarry_9, &SetCarry_0, &BlockReact_HorizExt, &ClearCarry_9,
        &ClearCarry_9, &SetCarry_0, &SetCarry_0, &SetCarry_0, &SetCarry_0, &SetCarry_0, &BlockReact_VertExt,
        &SetCarry_0, &SetCarry_0,
    ];
    public static byte BlockCollSpreadBomb(ushort k)  // 0x94A621
    {
        int v1 = k >> 1;
        ushort r26 = projectile_x_pos[v1];
        ushort r28 = projectile_y_pos[v1];
        cur_block_index = 0;
        CalculateBlockAt(r26, r28, 0, 0);
        CollInfo ci = new CollInfo { ci_r24 = 0, ci_r26 = r26, ci_r28 = r28, ci_r30 = 0, ci_r32 = 0 };
        if (projectile_variables[v1] == 0)
        {
            BlockColl_BombExplosion(&ci, k);
            return 0;
        }
        if (cur_block_index == 0xFFFF)
            return 1;
        byte rv;
        do
            rv = kBlockCollSpreadBomb[(level_data[cur_block_index] & 0xF000) >> 12](&ci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static byte BlockShotReactVert_Slope_Square(CollInfo* ci, ushort a, ushort k)  // 0x94A66A
    {
        ushort temp_collision_DD4 = (ushort)(4 * a);
        ushort temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        ushort v2 = (ushort)(4 * a + (temp_collision_DD6 ^ (ci->ci_r28 & 8) >> 3));
        int v3 = projectile_index >> 1;
        if (ci->ci_r30 == 0)
        {
            if (ci->ci_r26 == 0)
            {
                if ((projectile_y_pos[v3] - projectile_y_radius[v3] & 8) != 0 || kTab948E54[v2] == 0)
                {
                    ushort v4 = (ushort)(v2 ^ 2);
                    if (((byte)projectile_y_radius[v3] + (byte)projectile_y_pos[v3] - 1 & 8) == 0 || kTab948E54[v4] == 0)
                        return 0;
                }
                return 1;
            }
            if (ci->ci_r38 != 0)
            {
                if (ci->ci_r38 == ci->ci_r26 && (projectile_y_pos[v3] - projectile_y_radius[v3] & 8) != 0)
                    return (byte)(kTab948E54[v2 ^ 2] != 0 ? 1 : 0);
            }
            else if (((byte)projectile_y_radius[v3] + (byte)projectile_y_pos[v3] - 1 & 8) == 0)
                return (byte)(kTab948E54[v2] != 0 ? 1 : 0);
            if (kTab948E54[v2] != 0)
                return 1;
            return (byte)(kTab948E54[v2 ^ 2] != 0 ? 1 : 0);
        }
        if ((projectile_y_pos[v3] & 8) != 0)
            v2 ^= 2;
        return (byte)(kTab948E54[v2] != 0 ? 1 : 0);
    }

    public static byte BlockShotReactHoriz_Slope_Square(CollInfo* ci, ushort a, ushort k)  // 0x94A71A
    {
        ushort temp_collision_DD4 = (ushort)(4 * a);
        ushort temp_collision_DD6 = (ushort)(BTS[k] >> 6);
        ushort v2 = (ushort)(4 * a + (temp_collision_DD6 ^ (ci->ci_r28 & 8) >> 2));
        if (ci->ci_r30 == 0)
        {
            if (ci->ci_r26 == 0)
            {
                int v3 = projectile_index >> 1;
                if ((projectile_x_pos[v3] - projectile_x_radius[v3] & 8) != 0 || kTab948E54[v2] == 0)
                {
                    ushort v4 = (ushort)(v2 ^ 1);
                    if (((byte)projectile_x_radius[v3] + (byte)projectile_x_pos[v3] - 1 & 8) == 0 || kTab948E54[v4] == 0)
                        return 0;
                }
                return 1;
            }
            if (ci->ci_r38 != 0)
            {
                if (ci->ci_r38 == ci->ci_r26 && (projectile_x_pos[projectile_index >> 1] - projectile_x_radius[projectile_index >> 1] & 8) != 0)
                    return (byte)(kTab948E54[v2 ^ 1] != 0 ? 1 : 0);
            }
            else if (((byte)projectile_x_radius[projectile_index >> 1] + (byte)projectile_x_pos[projectile_index >> 1] - 1 & 8) == 0)
                return (byte)(kTab948E54[v2] != 0 ? 1 : 0);
            if (kTab948E54[v2] != 0)
                return 1;
            return (byte)(kTab948E54[v2 ^ 1] != 0 ? 1 : 0);
        }
        if ((projectile_x_pos[projectile_index >> 1] & 8) != 0)
            v2 ^= 1;
        return (byte)(kTab948E54[v2] != 0 ? 1 : 0);
    }

    public static byte ClearCarryZero(CollInfo* ci)  // 0x94A7C9
    {
        return 0;
    }

    public static byte SetCarryClearOvf(CollInfo* ci)  // 0x94A7CD
    {
        return 1;
    }

    private static readonly ConstTable<ushort> kBlockReactGrapple_GrappleBlockPlm = Table<ushort>([
        0xd0d8, 0xd0dc, 0xd0e0, 0xd0d8,
    ], at: 0x94A7F5);
    public static byte BlockReactGrapple_GrappleBlock(CollInfo* ci)  // 0x94A7D1
    {
        grapple_beam_flags &= 0x7fff;
        if ((BTS[cur_block_index] & 0x80) != 0)
            return 0;
        else
            return SpawnPLM(kBlockReactGrapple_GrappleBlockPlm[BTS[cur_block_index]]);
    }

    private static readonly ConstTable<ushort> kBlockReactGrapple_SpikeBlockPlm = Table<ushort>([
        0xd0e4, 0xd0e4, 0xd0e4, 0xd0e8, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4, 0xd0e4,
        0xd0e4, 0xd0e4, 0xd0e4,
    ], at: 0x94A81B);
    public static byte BlockReactGrapple_SpikeBlock(CollInfo* ci)  // 0x94A7FD
    {
        if ((BTS[cur_block_index] & 0x80) != 0)
            return 0;
        else
            return SpawnPLM(kBlockReactGrapple_SpikeBlockPlm[BTS[cur_block_index]]);
    }

    public static byte BlockCollGrappleBeam()  // 0x94A85B
    {
        int grapple_vel_x = (short)grapple_beam_extension_x_velocity << 6;
        int grapple_vel_y = (short)grapple_beam_extension_y_velocity << 6;
        byte result = 0;
        for (int i = 0; i < 4; i++)
        {
            AddToHiLo(Ptr(ref grapple_beam_end_x_offset), Ptr(ref grapple_beam_end_x_suboffset), (uint)grapple_vel_x);
            AddToHiLo(Ptr(ref grapple_beam_end_y_offset), Ptr(ref grapple_beam_end_y_suboffset), (uint)grapple_vel_y);
            SetHiLo(Ptr(ref grapple_beam_end_x_pos), Ptr(ref grapple_beam_end_x_subpos), ((uint)grapple_beam_end_x_offset << 16 | grapple_beam_end_x_suboffset) + ((uint)samus_x_pos << 16 | samus_x_subpos) + (uint)(grapple_beam_origin_x_offset << 16));
            SetHiLo(Ptr(ref grapple_beam_end_y_pos), Ptr(ref grapple_beam_end_y_subpos), ((uint)grapple_beam_end_y_offset << 16 | grapple_beam_end_y_suboffset) + ((uint)samus_y_pos << 16 | samus_y_subpos) + (uint)(grapple_beam_origin_y_offset << 16));
            result = BlockReactGrapple();
            if ((result & 0x40) != 0 && (result & 1) != 0)
            {
                grapple_beam_end_x_pos = (ushort)(grapple_beam_end_x_pos & 0xFFF0 | 8);
                grapple_beam_end_y_pos = (ushort)(grapple_beam_end_y_pos & 0xFFF0 | 8);
                return result;
            }
        }
        return result;
    }

    private static readonly delegate*<CollInfo*, byte>[] kBlockReactGrapple =
    [
        &ClearCarryZero, &SetCarryClearOvf, &ClearCarryZero, &ClearCarryZero, &BlockReact_ShootableAir,
        &BlockReact_HorizExt, &ClearCarryZero, &BlockReact_BombableAir, &SetCarryClearOvf, &SetCarryClearOvf,
        &BlockReactGrapple_SpikeBlock, &SetCarryClearOvf, &BlockReact_Shootable, &BlockReact_VertExt,
        &BlockReactGrapple_GrappleBlock, &BlockReact_BombableBlock,
    ];
    public static byte BlockReactGrapple()  // 0x94A91F
    {
        short v0;
        ushort prod = Mult8x8((byte)(grapple_beam_end_y_pos >> 4), (byte)room_width_in_blocks);
        v0 = (short)(grapple_beam_end_x_pos >> 4);
        cur_block_index = (ushort)(prod + v0);
        CollInfo ci = new CollInfo { ci_r18_r20 = 0 };
        byte rv;
        do
            rv = kBlockReactGrapple[(level_data[cur_block_index] & 0xF000) >> 12](&ci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static void BlockFunc_A957(ushort tmpD82, ushort tmpD84)
    {
        short v5;
        short v7;
        ushort v0 = tmpD82;
        ushort v2;
        ushort v3;
        if ((grapple_beam_flags & 0x8000) == 0)
        {
            int v1 = tmpD82 >> 1;
            if ((kSinCosTable8bit_Sext[v1 + 64] & 0x8000) != 0)
                v2 = (ushort)(grapple_beam_end_x_pos & 0xFFF0 | 7);
            else
                v2 = (ushort)(grapple_beam_end_x_pos & 0xFFF0 | 8);
            grapple_beam_end_x_pos = v2;
            if ((kSinCosTable8bit_Sext[v1] & 0x8000) != 0)
                v3 = (ushort)(grapple_beam_end_y_pos & 0xFFF0 | 7);
            else
                v3 = (ushort)(grapple_beam_end_y_pos & 0xFFF0 | 8);
            grapple_beam_end_y_pos = v3;
        }
        int v4 = v0 >> 1;
        v5 = kSinCosTable8bit_Sext[v4 + 64];
        ushort v6;
        ushort v8;
        if (v5 < 0)
        {
            if (v5 == -256)
                v6 = (ushort)(grapple_beam_end_x_pos - tmpD84);
            else
            {
                ushort prod = Mult8x8((byte)tmpD84, (byte)-(sbyte)v5);
                v6 = (ushort)(grapple_beam_end_x_pos - (prod >> 8));
            }
        }
        else if (v5 == 256)
            v6 = (ushort)(tmpD84 + grapple_beam_end_x_pos);
        else
        {
            ushort prod = Mult8x8((byte)tmpD84, (byte)kSinCosTable8bit_Sext[v4 + 64]);
            v6 = (ushort)(grapple_beam_end_x_pos + (prod >> 8));
        }
        grapple_beam_grapple_start_x = v6;
        grapple_beam_grapple_start_block_x = (byte)(v6 >> 4);
        v7 = kSinCosTable8bit_Sext[v4];
        if (v7 < 0)
        {
            if (v7 == -256)
                v8 = (ushort)(grapple_beam_end_y_pos - tmpD84);
            else
            {
                ushort prod = Mult8x8((byte)tmpD84, (byte)-v7);
                v8 = (ushort)(grapple_beam_end_y_pos - (prod >> 8));
            }
        }
        else if (v7 == 256)
            v8 = (ushort)(tmpD84 + grapple_beam_end_y_pos);
        else
        {
            ushort prod = Mult8x8((byte)tmpD84, (byte)kSinCosTable8bit_Sext[v4]);
            v8 = (ushort)(grapple_beam_end_y_pos + (prod >> 8));
        }
        grapple_beam_grapple_start_y = v8;
        grapple_beam_grapple_start_block_y = (byte)(v8 >> 4);
    }

    public static byte ClearCarry_10(CollInfo* ci)  // 0x94AA9A
    {
        return 0;
    }

    public static byte SetCarry_3(CollInfo* ci)  // 0x94AA9C
    {
        return 1;
    }

    private static readonly delegate*<CollInfo*, byte>[] BlockReact_AA64_kBlockReactLut_AB90 =
    [
        &ClearCarry_10, &SetCarry_3, &BlockReact_AA64_SpikeAir, &ClearCarry_10, &ClearCarry_10, &BlockReact_HorizExt,
        &ClearCarry_10, &ClearCarry_10, &SetCarry_3, &SetCarry_3, &BlockReact_AA64_SpikeBlock, &SetCarry_3,
        &SetCarry_3, &BlockReact_VertExt, &SetCarry_3, &SetCarry_3,
    ];
    public static byte BlockReact_AA64()  // 0x94AA64
    {
        ushort v0 = grapple_beam_grapple_start_block_x;
        ushort RegWord = Mult8x8((byte)grapple_beam_grapple_start_block_y, (byte)room_width_in_blocks);
        cur_block_index = (ushort)(RegWord + v0);
        CollInfo ci = new CollInfo { ci_r18_r20 = 0 };
        byte rv;
        do
            rv = BlockReact_AA64_kBlockReactLut_AB90[(level_data[cur_block_index] & 0xF000) >> 12](&ci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static byte BlockReact_AA64_SpikeAir(CollInfo* ci)
    {
        if (samus_invincibility_timer != 0)
            return 0;
        short v0 = (short)*(ushort*)&BTS[cur_block_index];
        if (v0 >= 0)
        {
            uint v = (uint)((short)g_word_94AAF7[v0] << 16);
            if (v != 0)
            {
                AddToHiLo(Ptr(ref samus_periodic_damage), Ptr(ref samus_periodic_subdamage), v);
                samus_invincibility_timer = 60;
                samus_knockback_timer = 10;
            }
        }
        return 0;
    }

    public static byte BlockReact_AA64_SpikeBlock(CollInfo* ci)
    {
        if (samus_invincibility_timer != 0)
            return 1;
        short v0 = (short)*(ushort*)&BTS[cur_block_index];
        if (v0 >= 0)
        {
            uint v = (uint)((short)g_word_94AB70[v0] << 16);
            if (v != 0)
            {
                AddToHiLo(Ptr(ref samus_periodic_damage), Ptr(ref samus_periodic_subdamage), v);
                samus_invincibility_timer = 60;
                samus_knockback_timer = 10;
            }
        }
        return 1;
    }

    public static byte BlockFunc_ABB0()
    {
        byte rv;
        ushort v0 = grapple_beam_grapple_start_block_x;
        ushort RegWord = Mult8x8((byte)grapple_beam_grapple_start_block_y, (byte)room_width_in_blocks);
        cur_block_index = (ushort)(RegWord + v0);
        CollInfo ci = new CollInfo { ci_r18_r20 = 0 };
        do
            rv = kBlockReactLut_AB90[(level_data[cur_block_index] & 0xF000) >> 12](&ci);
        while ((rv & 0x80) != 0);
        return rv;
    }

    public static byte BlockFunc_ABE6(ushort tmpD82)  // 0x94ABE6
    {
        byte v0;
        g_word_7E0D98 = 6;
        ushort grapple_beam_tmpD84 = (ushort)(grapple_beam_length + 8);
        while (true)
        {
            BlockFunc_A957(tmpD82, grapple_beam_tmpD84);
            v0 = (byte)(BlockFunc_ABB0() & 1);
            if (v0 != 0)
                break;
            grapple_beam_tmpD84 += 8;
            if (--g_word_7E0D98 == 0)
                return 0;
        }
        return v0;
    }

    public static void BlockFunc_AC11()  // 0x94AC11
    {
        ushort grapple_beam_tmpD82 = (ushort)(2 * grapple_beam_end_angle_hi);
        ushort grapple_beam_tmpD84 = grapple_beam_length;
        BlockFunc_A957(grapple_beam_tmpD82, grapple_beam_tmpD84);
        x_pos_of_start_of_grapple_beam = grapple_beam_grapple_start_x;
        y_pos_of_start_of_grapple_beam = grapple_beam_grapple_start_y;
    }

    public static byte BlockFunc_AC31()  // 0x94AC31
    {
        if (grapple_beam_length_delta == 0)
            return 0;
        ushort end = (ushort)(grapple_beam_length_delta + grapple_beam_length);
        if ((grapple_beam_length_delta & 0x8000) != 0)
        {
            if (end < 8)
            {
                grapple_beam_length_delta = 0;
                end = 8;
            }
            int increment = 8;
            ushort grapple_beam_tmpD82 = (ushort)(2 * grapple_beam_end_angle_hi);
            for (ushort v1 = grapple_beam_length; v1 != end; v1--)
            {
                ushort grapple_beam_tmpD84 = (ushort)(increment + v1 - 1);
                BlockFunc_A957(grapple_beam_tmpD82, grapple_beam_tmpD84);
                if (BlockReact_AA64() != 0)
                {
                    grapple_beam_length = v1;
                    return 1;
                }
            }
            grapple_beam_length = end;
            return 0;
        }
        else
        {
            if (end >= 63)
            {
                grapple_beam_length_delta = 0;
                end = 63;
            }
            int increment = 56;
            ushort grapple_beam_tmpD82 = (ushort)(2 * grapple_beam_end_angle_hi);
            for (ushort v1 = grapple_beam_length; v1 != end; v1++)
            {
                ushort grapple_beam_tmpD84 = (ushort)(increment + v1 + 1);
                BlockFunc_A957(grapple_beam_tmpD82, grapple_beam_tmpD84);
                if (BlockReact_AA64() != 0)
                {
                    grapple_beam_length = v1;
                    return 1;
                }
            }
            grapple_beam_length = end;
            return 0;
        }
    }

    public static byte HandleMovementAndCollForSamusGrapple()  // 0x94ACFE
    {
        ushort prod16 = 0;
        short v4 = 0;
        short v7 = 0;
        ushort v3 = 0;
        ushort v6 = 0;
        ushort grapple_beam_tmpD86 = 0;
        ushort grapple_beam_tmpD88 = 0;
        ushort tmpD9C = 0;
        ushort v0 = 0;
        ushort v1 = 0;
        ushort v2 = 0;
        ushort grapple_beam_tmpD82 = 0;
        ushort v5 = 0;
        v0 = 256;
        if ((grapple_beam_flags & 1) != 0)
            v0 = 160;
        v1 = (ushort)(grapple_beam_unkD2E + grapple_beam_unkD26);
        if (!((short)(grapple_beam_unkD2E + grapple_beam_unkD26) >= 0))
            goto end_7;
        prod16 = (ushort)(Multiply16x16(v1, v0) >> 8);
        if (prod16 == 0)
            return 0;
        tmpD9C = prod16;
        grapple_beam_tmpD88 = (ushort)(2 * ((ushort)(grapple_beam_end_angle16 + prod16) >> 8));
        v2 = (ushort)(2 * grapple_beam_end_angle_hi);
        if (!(v2 != grapple_beam_tmpD88))
            goto end_6;
        while (true)
        {
            grapple_beam_tmpD86 = v2;
            grapple_beam_tmpD82 = (ushort)(v2 + 2 & 0x1FF);
            if ((BlockFunc_ABE6(grapple_beam_tmpD82) & 1) != 0)
                break;
            v2 = (ushort)(grapple_beam_tmpD86 + 2 & 0x1FF);
            if (v2 == grapple_beam_tmpD88)
                goto LABEL_12;
        }
        ((byte*)&v4)[0] = 0;
        ((byte*)&v4)[1] = (byte)(grapple_beam_tmpD86 >> 1);
        grapple_beam_end_angle16 = (ushort)(v4 | 0x80);
        grapple_beam_end_angles_mirror = (ushort)(v4 | 0x80);
        if (g_word_7E0D98 != 6 && g_word_7E0D98 != 5 || grapple_beam_length != 8)
            goto LABEL_39;
        LABEL_23:
        grapple_beam_unkD36 |= 0x8000;
        grapple_beam_unkD26 = 0;
        grapple_beam_unkD2E = 0;
        return 1;
        end_6:
        ;
        LABEL_12:
        grapple_beam_end_angle16 += tmpD9C;
        grapple_beam_end_angles_mirror = grapple_beam_end_angle16;
        grapple_beam_unkD36 &= 0x7fff;
        if ((--grapple_beam_unkD30 & 0x8000) != 0)
            grapple_beam_unkD30 = 0;
        if ((grapple_beam_unkD2E & 0x8000) != 0)
            goto else_2;
        v3 = (ushort)(grapple_beam_unkD2E - 6);
        if (!((short)(grapple_beam_unkD2E - 6) >= 0))
            goto end_1;
        LABEL_19:
        grapple_beam_unkD2E = v3;
        return 0;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        v3 = (ushort)(grapple_beam_unkD2E + 6);
        if ((short)(grapple_beam_unkD2E + 6) < 0)
            goto LABEL_19;
        end_2:
        ;
        v3 = 0;
        goto LABEL_19;
        end_7:
        ;
        prod16 = (ushort)(Multiply16x16((ushort)-v1, v0) >> 8);
        if (prod16 == 0)
            return 0;
        tmpD9C = (ushort)-prod16;
        grapple_beam_tmpD88 = (ushort)(2 * ((ushort)(grapple_beam_end_angle16 - prod16) >> 8));
        v5 = (ushort)(2 * grapple_beam_end_angle_hi);
        if (!(v5 == grapple_beam_tmpD88))
            goto end_5;
        LABEL_28:
        grapple_beam_end_angle16 += tmpD9C;
        grapple_beam_end_angles_mirror = grapple_beam_end_angle16;
        grapple_beam_unkD36 &= 0x7fff;
        if ((--grapple_beam_unkD30 & 0x8000) != 0)
            grapple_beam_unkD30 = 0;
        if ((grapple_beam_unkD2E & 0x8000) != 0)
            goto else_4;
        v6 = (ushort)(grapple_beam_unkD2E - 6);
        if (!((short)(grapple_beam_unkD2E - 6) >= 0))
            goto end_3;
        LABEL_35:
        grapple_beam_unkD2E = v6;
        return 0;
        end_3:
        ;
        goto end_4;
        else_4:
        ;
        v6 = (ushort)(grapple_beam_unkD2E + 6);
        if ((short)(grapple_beam_unkD2E + 6) < 0)
            goto LABEL_35;
        end_4:
        ;
        v6 = 0;
        goto LABEL_35;
        end_5:
        ;
        while (true)
        {
            grapple_beam_tmpD86 = v5;
            grapple_beam_tmpD82 = (ushort)(v5 - 2 & 0x1FF);
            if ((BlockFunc_ABE6(grapple_beam_tmpD82) & 1) != 0)
                break;
            v5 = (ushort)(grapple_beam_tmpD86 - 2 & 0x1FF);
            if (v5 == grapple_beam_tmpD88)
                goto LABEL_28;
        }
        ((byte*)&v7)[0] = 0;
        ((byte*)&v7)[1] = (byte)(grapple_beam_tmpD86 >> 1);
        grapple_beam_end_angle16 = (ushort)(v7 | 0x80);
        grapple_beam_end_angles_mirror = (ushort)(v7 | 0x80);
        if ((g_word_7E0D98 == 6 || g_word_7E0D98 == 5) && grapple_beam_length == 8)
            goto LABEL_23;
        LABEL_39:
        grapple_beam_unkD30 = 16;
        grapple_beam_unkD26 = (ushort)-((short)grapple_beam_unkD26 >> 1);
        grapple_beam_unkD2E = (ushort)-((short)grapple_beam_unkD2E >> 1);
        return 1;
    }

    public static void GrappleFunc_AF87()  // 0x94AF87
    {
        for (int i = 30; i >= 0; i -= 8)
        {
            int v1 = i >> 1;
            grapple_segment_anim_instr_ptrs[v1] = addr_word_94B197;
            grapple_segment_anim_instr_timers[v1 + 15] = addr_word_94B193;
            grapple_segment_anim_instr_timers[v1 + 14] = addr_word_94B18F;
            grapple_segment_anim_instr_timers[v1 + 13] = addr_word_94B18B;
            grapple_segment_anim_instr_timers[v1] = 1;
            *(ushort*)((byte*)Ptr(ref grapple_point_anim_ptr) + i) = 1;
            *(ushort*)((byte*)Ptr(ref grapple_point_anim_timer) + i) = 1;
            *(ushort*)((byte*)Ptr(ref grapple_beam_unkD3C) + i) = 1;
        }
    }

    public static ushort GrappleInstr_Goto(ushort j)  // 0x94B0F4
    {
        return *(ushort*)RomPtr(0x94, j);
    }

    public static ushort CallGrappleInstr(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.GrappleInstr_Goto: return GrappleInstr_Goto(j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void HandleGrappleBeamGfx()  // 0x94AFBA
    {
        int v1 = CalculateAngleFromXY((ushort)(grapple_beam_end_x_pos - x_pos_of_start_of_grapple_beam_prevframe), (ushort)(grapple_beam_end_y_pos - y_pos_of_start_of_grapple_beam_prevframe));
        uint r28_r26 = (uint)(kSinCosTable8bit_Sext[v1 + 64] << 11);
        uint r32_r30 = (uint)(kSinCosTable8bit_Sext[v1] << 11);
        ushort chr = (ushort)((grapple_beam_end_angle_hi & 0x80) >> 1);
        chr |= (ushort)(2 * ((grapple_beam_end_angle_hi ^ chr) & 0x40 ^ 0x40));
        chr <<= 8;
        uint r20_r18 = (uint)(x_pos_of_start_of_grapple_beam_prevframe - layer1_x_pos - 4 << 16);
        uint r24_r22 = (uint)(y_pos_of_start_of_grapple_beam_prevframe - layer1_y_pos - 4 << 16);
        if ((grapple_beam_length & 0x8000) != 0)
            return;
        int n = (grapple_beam_length / 8 & 0xF) - 1;
        int q = 15;
        do
        {
            int i;
            if (grapple_segment_anim_instr_timers[q]-- == 1)
            {
                ushort* v9;
                for (i = grapple_segment_anim_instr_ptrs[q]; ; )
                {
                    v9 = (ushort*)RomPtr(0x94, (ushort)i);
                    if ((*v9 & 0x8000) == 0)
                        break;
                    i = CallGrappleInstr((uint)(*v9 | 0x940000), (ushort)(i + 2));
                }
                grapple_segment_anim_instr_timers[q] = *v9;
                grapple_segment_anim_instr_ptrs[q] = (ushort)(i + 4);
            }
            if (((r24_r22 | r20_r18) & 0xff000000u) != 0)
                break;
            ushort v12 = *(ushort*)RomPtr(0x94, (ushort)(grapple_segment_anim_instr_ptrs[q] - 2));
            DrawGrappleOams((ushort)(r20_r18 >> 16), (ushort)(r24_r22 >> 16), (ushort)(chr | v12));
            r20_r18 += r28_r26;
            r24_r22 += r32_r30;
        }
        while (After(q--, --n >= 0));
        if (samus_pose == kPose_B2_FaceR_Grapple_Air || samus_pose == kPose_B3_FaceL_Grapple_Air)
            DrawGrappleOams3();
        else if ((grapple_beam_end_y_pos - layer1_y_pos & 0xFF00) == 0)
            DrawGrappleOams3();
    }

    public static void DrawGrappleOams(ushort x_r20, ushort y_r24, ushort chr_r38)  // 0x94B0AA
    {
        ushort v1 = oam_next_ptr;
        OamEnt* v2 = gOamEnt(oam_next_ptr);
        v2->xcoord = (byte)x_r20;
        View.Sprite(v2, x_r20);
        v2->ycoord = (byte)y_r24;
        *(ushort*)&v2->charnum = chr_r38;
        oam_next_ptr = (ushort)(v1 + 4);
    }

    public static void DrawGrappleOams3()  // 0x94B14B
    {
        ushort idx = oam_next_ptr;
        OamEnt* v2 = gOamEnt(idx);
        ushort x = (ushort)(grapple_beam_end_x_pos - layer1_x_pos - 4);
        v2->xcoord = (byte)x;
        View.Sprite(v2, x);
        v2->ycoord = (byte)(grapple_beam_end_y_pos - layer1_y_pos - 4);
        *(ushort*)&v2->charnum = 14880;
        oam_ext[idx >> 5] |= (ushort)((x & 0x100) >> 8 << 2 * (idx >> 2 & 7));
        oam_next_ptr = (ushort)(idx + 4);
    }
}
