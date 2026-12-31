// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> kUnchargedProjectile_Sfx = Table<ushort>([
        0xb, 0xd, 0xc, 0xe, 0xf, 0x12, 0x10, 0x11, 0x13, 0x16, 0x14, 0x15,
    ], at: 0x90C28F);
    private static readonly ConstTable<ushort> kChargedProjectile_Sfx = Table<ushort>([
        0x17, 0x19, 0x18, 0x1a, 0x1b, 0x1e, 0x1c, 0x1d, 0x1f, 0x22, 0x20, 0x21,
    ], at: 0x90C2A7);
    private static readonly ConstTable<ushort> kNonBeamProjectile_Sfx = Table<ushort>([0, 3, 4, 0, 0, 0, 0, 0, 0], at: 0x90C2BF);
    private static readonly ConstTable<byte> kProjectileCooldown_Uncharged = Table<byte>([
        15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 12, 15, 0, 0, 0, 0, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0,
    ], at: 0x90C254);
    private static readonly ConstTable<byte> kNonBeamProjectileCooldowns = Table<byte>([
        0, 0xa, 0x14, 0x28, 0, 0x10, 0, 0, 0,
    ], at: 0x90C27A);
    private static readonly ConstTable<byte> kBeamAutoFireCooldowns = Table<byte>([
        0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19, 0x19,
    ], at: 0x90C283);
    private static readonly delegate*<void>[] kSamusFxHandlers =
    [
        &Samus_Animate_NoFx, &Samus_Animate_LavaFx, &Samus_Animate_AcidFx, &Samus_Animate_WaterFx, &nullsub_12,
        &nullsub_12, &nullsub_12, &nullsub_12,
    ];
    private static readonly delegate*<byte*, bool>[] kAnimDelayFuncs =
    [
        &Samus_AnimDelayFunc_0to5, &Samus_AnimDelayFunc_0to5, &Samus_AnimDelayFunc_0to5, &Samus_AnimDelayFunc_0to5,
        &Samus_AnimDelayFunc_0to5, &Samus_AnimDelayFunc_0to5, &Samus_AnimDelayFunc_6_GotoStartIfLittleHealth,
        &Samus_AnimDelayFunc_7, &Samus_AnimDelayFunc_8_AutoJumpHack, &Samus_AnimDelayFunc_9_TransToPose,
        &UNUSED_Samus_AnimDelayFunc_10, &Samus_AnimDelayFunc_11_SelectDelaySequenceWalljump,
        &Samus_AnimDelayFunc_12_TransToPose, &Samus_AnimDelayFunc_13_TransToPose, &Samus_AnimDelayFunc_14_Goto,
        &Samus_AnimDelayFunc_15_GotoStart,
    ];
    private static readonly delegate*<byte>[] kSamusIsBottomDrawnFuncs =
    [
        &SamusBottomDrawn_0_Standing, &SamusBottomDrawn_1, &SamusBottomDrawn_1, &SamusBottomDrawn_3_SpinJump,
        &SamusBottomDrawn_4, &SamusBottomDrawn_1, &SamusBottomDrawn_1, &SamusBottomDrawn_4, &SamusBottomDrawn_4,
        &SamusBottomDrawn_4, &SamusBottomDrawn_A_Knockback, &SamusBottomDrawn_1, &SamusBottomDrawn_1,
        &UNUSED_SamusBottomDrawn_D, &SamusBottomDrawn_1, &SamusBottomDrawn_F_Transitions, &SamusBottomDrawn_1,
        &SamusBottomDrawn_4, &SamusBottomDrawn_4, &SamusBottomDrawn_4, &SamusBottomDrawn_14_WallJump,
        &SamusBottomDrawn_1, &SamusBottomDrawn_1, &SamusBottomDrawn_1, &SamusBottomDrawn_1,
        &SamusBottomDrawn_19_DamageBoost, &SamusBottomDrawn_1, &SamusBottomDrawn_1B,
    ];
    private static readonly delegate*<ushort, ushort, void>[] kAtmosphericTypeFuncs =
    [
        null, &AtmosphericTypeFunc_1_FootstepSplash, &AtmosphericTypeFunc_1_FootstepSplash,
        &AtmosphericTypeFunc_3_DivingSplash, &AtmosphericTypeFunc_4_LavaSurfaceDmg, &AtmosphericTypeFunc_5_Bubbles,
        &AtmosphericTypeFunc_67_Dust, &AtmosphericTypeFunc_67_Dust,
    ];
    private static readonly delegate*<ushort, PairU16>[] kSamus_CalcSpritemapPos =
    [
        &Samus_CalcSpritemapPos_Standing, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Crouch, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default, &Samus_CalcSpritemapPos_Default,
        &Samus_CalcSpritemapPos_Special,
    ];
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab0 = Table<ushort>([0, 0, 0]);
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab1 = Table<ushort>([
        0x1000, 0x400, 0x400,
    ], at: 0x909F07);
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab2 = Table<ushort>([7, 4, 4], at: 0x909F0D);
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab3 = Table<ushort>([0, 0, 0]);
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab4 = Table<ushort>([2, 1, 0], at: 0x909F19);
    private static readonly ConstTable<ushort> kSamus_HandleExtraRunspeedX_Tab5 = Table<ushort>([0, 0, 0]);
    private static readonly ConstTable<ushort> kSamus_SetSpeedForKnockback_Y_Speed = Table<ushort>([5, 2, 2], at: 0x909EE9);
    private static readonly ConstTable<ushort> kSamus_SetSpeedForKnockback_Y_Subspeed = Table<ushort>([0, 0, 0]);
    private static readonly delegate*<void>[] kSamusMovementHandlers =
    [
        &Samus_Movement_00_Standing, &Samus_Movement_01_Running, &Samus_Movement_02_NormalJumping,
        &Samus_Movement_03_SpinJumping, &Samus_Movement_04_MorphBallOnGround, &Samus_Movement_05_Crouching,
        &Samus_Movement_06_Falling, &Samus_Movement_07_Unused, &Samus_Movement_08_MorphBallFalling,
        &Samus_Movement_09_Unused, &Samus_Movement_0A_KnockbackOrCrystalFlashEnding, &Samus_Movement_0B_Unused,
        &Samus_Movement_0C_Unused, &Samus_Movement_0D_Unused, &Samus_Movement_0E_TurningAroundOnGround,
        &Samus_Movement_0F_CrouchingEtcTransition, &Samus_Movement_10_Moonwalking,
        &Samus_Movement_11_SpringBallOnGround, &Samus_Movement_12_SpringBallInAir,
        &Samus_Movement_13_SpringBallFalling, &Samus_Movement_14_WallJumping, &Samus_Movement_15_RanIntoWall,
        &Samus_Movement_16_Grappling, &Samus_Movement_17_TurningAroundJumping,
        &Samus_Movement_18_TurningAroundFalling, &Samus_Movement_19_DamageBoost, &Samus_Movement_1A_GrabbedByDraygon,
        &Samus_Movement_1B_ShinesparkEtc,
    ];
    private static readonly delegate*<void>[] kSamusCrouchingEtcFuncs =
    [
        &nullsub_13, &nullsub_13, &nullsub_13, &nullsub_13, &SamusCrouchingEtcFunc, &SamusCrouchingEtcFunc,
        &nullsub_13, &nullsub_13, &nullsub_13, &nullsub_13, &SamusCrouchingEtcFunc, &SamusCrouchingEtcFunc,
    ];
    private static readonly ConstTable<byte> kShr0x80 = Table<byte>([0x80, 0x40, 0x20, 0x10, 8, 4, 2, 1], at: 0x90AC04);
    private static readonly ConstTable<ushort> kShr0xFc00 = Table<ushort>([
        0xfc00, 0x7e00, 0x3f00, 0x1f80, 0xfc0, 0x7e0, 0x3f0, 0x1f8,
    ], at: 0x90AC0C);
    private static readonly delegate*<ushort, void>[] kKillProjectileFuncs =
    [
        &KillProjectileFunc_0, &KillProjectileFunc_1, &KillProjectileFunc_2, &KillProjectileFunc_3,
        &KillProjectileFunc_4, &KillProjectileFunc_4, &KillProjectileFunc_6, &KillProjectileFunc_7,
        &KillProjectileFunc_8, &KillProjectileFunc_0,
    ];
    private static readonly ConstTable<short> kDirToVelMult16_X = Table<short>([
        0, 16, 16, 16, 0, 0, -16, -16, -16, 0,
    ], at: 0x90C353);
    private static readonly ConstTable<short> kDirToVelMult16_Y = Table<short>([
        -16, -16, 0, 16, 16, 16, 16, 0, -16, -16,
    ], at: 0x90C367);
    private static readonly delegate*<ushort, void>[] kProjPreInstr_Beam_Funcs =
    [
        &ProjPreInstr_Dir0459, &ProjPreInstr_Dir1368, &ProjPreInstr_Dir27, &ProjPreInstr_Dir1368,
        &ProjPreInstr_Dir0459, &ProjPreInstr_Dir0459, &ProjPreInstr_Dir1368, &ProjPreInstr_Dir27,
        &ProjPreInstr_Dir1368, &ProjPreInstr_Dir0459,
    ];
    private static readonly delegate*<ushort, void>[] kProjPreInstr_Missile_Funcs =
    [
        &ProjPreInstr_Missile_Func0459, &ProjPreInstr_Missile_Func1368, &ProjPreInstr_Missile_Func27,
        &ProjPreInstr_Missile_Func1368, &ProjPreInstr_Missile_Func0459, &ProjPreInstr_Missile_Func0459,
        &ProjPreInstr_Missile_Func1368, &ProjPreInstr_Missile_Func27, &ProjPreInstr_Missile_Func1368,
        &ProjPreInstr_Missile_Func0459,
    ];
    private static readonly delegate*<ushort, void>[] kProjPreInstr_SuperMissile_Funcs =
    [
        &ProjPreInstr_SuperMissile_Func0459, &ProjPreInstr_SuperMissile_Func1368, &ProjPreInstr_SuperMissile_Func27,
        &ProjPreInstr_SuperMissile_Func1368, &ProjPreInstr_SuperMissile_Func0459, &ProjPreInstr_SuperMissile_Func0459,
        &ProjPreInstr_SuperMissile_Func1368, &ProjPreInstr_SuperMissile_Func27, &ProjPreInstr_SuperMissile_Func1368,
        &ProjPreInstr_SuperMissile_Func0459,
    ];
    private static readonly delegate*<ushort, void>[] kProjPreInstr_WavePlasmaEtcFuncs =
    [
        &ProjPreInstr_WavePlasmaEtc_0459, &ProjPreInstr_WavePlasmaEtc_1368, &ProjPreInstr_WavePlasmaEtc_27,
        &ProjPreInstr_WavePlasmaEtc_1368, &ProjPreInstr_WavePlasmaEtc_0459, &ProjPreInstr_WavePlasmaEtc_0459,
        &ProjPreInstr_WavePlasmaEtc_1368, &ProjPreInstr_WavePlasmaEtc_27, &ProjPreInstr_WavePlasmaEtc_1368,
        &ProjPreInstr_WavePlasmaEtc_0459,
    ];
    private static readonly ConstTable<ushort> kInitializeProjectileSpeed_XY_Diag = Table<ushort>([
        0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400,
        0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab, 0x400, 0x2ab,
    ], at: 0x90C2D1);
    private static readonly ConstTable<ushort> kProjectileBombPreInstr = Table<ushort>([
        0xaef3, 0xb0e4, 0xaef3, 0xb0e4, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3,
    ], at: 0x90B96E);
    private static readonly ConstTable<ushort> kFireChargedBeam_Funcs = Table<ushort>([
        0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3, 0xaef3, 0xb0c3,
    ], at: 0x90BA3E);
    private static readonly ConstTable<short> kProjectileOriginOffsets3_X = Table<short>([
        2, 13, 11, 13, 2, -5, -14, -11, -19, -2,
    ], at: 0x90C204);
    private static readonly ConstTable<short> kProjectileOriginOffsets3_Y = Table<short>([
        -8, -13, 1, 4, 13, 13, 4, 1, -19, -8,
    ], at: 0x90C218);
    private static readonly ConstTable<short> kProjectileOriginOffsets4_X = Table<short>([
        2, 15, 15, 13, 2, -5, -13, -13, -15, -2,
    ], at: 0x90C22C);
    private static readonly ConstTable<short> kProjectileOriginOffsets4_Y = Table<short>([
        -8, -16, -2, 1, 13, 13, 1, -2, -16, -8,
    ], at: 0x90C240);
    private static readonly ConstTable<short> kProjectileOriginOffsets_X = Table<short>([
        2, 18, 15, 17, 3, -4, -17, -15, -18, -2, -4, -4, -4,
    ], at: 0x90C1A8);
    private static readonly ConstTable<short> kProjectileOriginOffsets_Y = Table<short>([
        -28, -19, 1, 6, 17, 17, 6, 1, -20, -28, -20, -2, 8,
    ], at: 0x90C1C2);
    private static readonly ConstTable<short> kProjectileOriginOffsets2_X = Table<short>([
        2, 19, 20, 18, 3, -4, -18, -20, -19, -2,
    ], at: 0x90C1DC);
    private static readonly ConstTable<short> kProjectileOriginOffsets2_Y = Table<short>([
        -32, -22, -3, 6, 25, 25, 6, -3, -20, -32,
    ], at: 0x90C1F0);
    private static readonly delegate*<void>[] kCheckBeamCollByDir =
    [
        &CheckBeamCollByDir_0459, &CheckBeamCollByDir_1368, &CheckBeamCollByDir_2, &CheckBeamCollByDir_1368,
        &CheckBeamCollByDir_0459, &CheckBeamCollByDir_0459, &CheckBeamCollByDir_1368, &CheckBeamCollByDir_7,
        &CheckBeamCollByDir_1368, &CheckBeamCollByDir_0459,
    ];
    private static readonly delegate*<void>[] kWaveBeam_CheckColl_Funcs =
    [
        &WaveBeam_CheckColl_0459, &WaveBeam_CheckColl_1368, &WaveBeam_CheckColl_2, &WaveBeam_CheckColl_1368,
        &WaveBeam_CheckColl_0459, &WaveBeam_CheckColl_0459, &WaveBeam_CheckColl_1368, &WaveBeam_CheckColl_7,
        &WaveBeam_CheckColl_1368, &WaveBeam_CheckColl_0459,
    ];
    private static readonly delegate*<byte>[] kRunSwitchedToHudHandler =
    [
        &SwitchToHudHandler_Nothing, &SwitchToHudHandler_Missiles, &SwitchToHudHandler_SuperMissiles,
        &SwitchToHudHandler_PowerBombs, &SwitchToHudHandler_Grapple, &SwitchToHudHandler_Xray,
    ];
    private static readonly ConstTable<ushort> kCostOfSbaInPowerBombs = Table<ushort>([
        0, 1, 1, 0, 1, 0, 0, 0, 1, 0, 0, 0,
    ], at: 0x90CC21);
    private static readonly delegate*<byte>[] kFireSbaFuncs =
    [
        &FireSba_ClearCarry, &FireSba_FireWave, &FireSba_FireIce, &FireSba_ClearCarry, &FireSba_FireSpazer,
        &FireSba_ClearCarry, &FireSba_ClearCarry, &FireSba_ClearCarry, &FireSba_FirePlasma, &FireSba_ClearCarry,
        &FireSba_ClearCarry, &FireSba_ClearCarry,
    ];
    private static readonly delegate*<void>[] kSamus_MoveHandler_ShinesparkCrash =
    [
        &Samus_MoveHandler_ShinesparkCrash_0, &Samus_MoveHandler_ShinesparkCrash_1,
        &Samus_MoveHandler_ShinesparkCrash_2,
    ];
    private static readonly delegate*<void>[] kSamusMoveHandler_CrystalFlashMainFuncs =
    [
        &SamusMoveHandler_CrystalFlashMain_0, &SamusMoveHandler_CrystalFlashMain_1,
        &SamusMoveHandler_CrystalFlashMain_2,
    ];
    private static readonly ConstTable<ushort> kBombSpread_Tab0 = Table<ushort>([0x78, 0x6e, 0x64, 0x6e, 0x78], at: 0x90D8CF);
    private static readonly ConstTable<ushort> kBombSpread_Tab1 = Table<ushort>([0x8100, 0x8080, 0, 0x80, 0x100], at: 0x90D8D9);
    private static readonly ConstTable<ushort> kBombSpread_Tab2 = Table<ushort>([0, 1, 2, 1, 0], at: 0x90D8E3);
    private static readonly ConstTable<ushort> kBombSpread_Tab3 = Table<ushort>([0, 0, 0x8000, 0, 0], at: 0x90D8ED);
    private static readonly delegate*<ushort, ushort, void>[] kProjPreInstr_SpazerSba_FuncsB =
    [
        &ProjPreInstr_SpazerSba_FuncB_0, &ProjPreInstr_SpazerSba_FuncB_1, &ProjPreInstr_SpazerSba_FuncB_2,
    ];
    private static readonly delegate*<ushort, void>[] kProjPreInstr_SpazerSba_FuncsA =
    [
        &ProjPreInstr_SpazerSba_FuncA_0, &ProjPreInstr_SpazerSba_FuncA_1, &ProjPreInstr_SpazerSba_FuncA_2,
        &ProjPreInstr_SpazerSba_FuncA_3,
    ];
    private static readonly delegate*<void>[] kHandleHudSpecificBehaviorAndProjs =
    [
        &HudSelectionHandler_Normal, &HudSelectionHandler_Normal, &HudSelectionHandler_Normal,
        &HudSelectionHandler_JumpEtc, &HudSelectionHandler_MorphBall, &HudSelectionHandler_Normal,
        &HudSelectionHandler_Normal, &HudSelectionHandler_MorphBall, &HudSelectionHandler_MorphBall,
        &HudSelectionHandler_MorphBall, &HudSelectionHandler_JumpEtc, &HudSelectionHandler_Grappling,
        &HudSelectionHandler_Grappling, &HudSelectionHandler_JumpEtc, &HudSelectionHandler_TurningAround,
        &HudSelectionHandler_CrouchEtcTrans, &HudSelectionHandler_Normal, &HudSelectionHandler_MorphBall,
        &HudSelectionHandler_MorphBall, &HudSelectionHandler_MorphBall, &HudSelectionHandler_JumpEtc,
        &HudSelectionHandler_Normal, &HudSelectionHandler_Grappling, &HudSelectionHandler_TurningAround,
        &HudSelectionHandler_TurningAround, &HudSelectionHandler_JumpEtc, &HudSelectionHandler_GrabbedByDraygon,
        &HudSelectionHandler_JumpEtc,
    ];
    private static readonly delegate*<byte>[] kSamusHitInterrupts =
    [
        &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Stand,
        &Samus_HitInterrupt_Ball, &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Falling, &Samus_HitInterrupt_Unused,
        &Samus_HitInterrupt_Ball, &Samus_HitInterrupt_Ball, &Samus_HitInterrupt_KnockbackGrapple,
        &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Stand,
        &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Ball,
        &Samus_HitInterrupt_Ball, &Samus_HitInterrupt_Ball, &Samus_HitInterrupt_Stand, &Samus_HitInterrupt_Stand,
        &Samus_HitInterrupt_KnockbackGrapple, &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Turning,
        &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Turning, &Samus_HitInterrupt_Shinespark,
    ];
    private static readonly delegate*<void>[] kSamus_MoveHandler_Knockback =
    [
        &Samus_MoveHandler_Knockback_0, &Samus_MoveHandler_Knockback_Up, &Samus_MoveHandler_Knockback_Up,
        &Samus_MoveHandler_Knockback_3, &Samus_MoveHandler_Knockback_Down, &Samus_MoveHandler_Knockback_Down,
    ];
    private static readonly delegate*<byte>[] kSetupBombJump =
    [
        &SetupBombJump_StandCrouch, &SetupBombJump_1, &SetupBombJump_2, &SetupBombJump_2, &SetupBombJump_4,
        &SetupBombJump_StandCrouch, &SetupBombJump_1, &SetupBombJump_4, &SetupBombJump_4, &SetupBombJump_4,
        &SetupBombJump_4, &SetupBombJump_1, &SetupBombJump_1, &SetupBombJump_1, &SetupBombJump_2, &SetupBombJump_2,
        &SetupBombJump_1, &SetupBombJump_4, &SetupBombJump_4, &SetupBombJump_4, &SetupBombJump_1, &SetupBombJump_1,
        &SetupBombJump_1, &SetupBombJump_2, &SetupBombJump_2, &SetupBombJump_2, &SetupBombJump_1A, &SetupBombJump_1A,
    ];
    private static readonly delegate*<void>[] kSamus_MoveHandler_BombJumpMain =
    [
        &Samus_MoveHandler_Knockback_0, &Samus_HorizontalBombJump, &Samus_VerticalBombJump, &Samus_HorizontalBombJump,
    ];
    private static readonly ConstTable<byte> kSamus_MoveDown_SetPoseCalcInput_Tab0 = Table<byte>([
        0, 0, 4, 4, 1, 0, 4, 2, 4, 4, 0, 0, 0, 0, 4, 4, 0, 3, 4, 4, 4, 0, 4, 4, 4, 4, 4, 4,
    ], at: 0x90E65A);
    private static readonly ConstTable<byte> kSamus_MoveDown_SetPoseCalcInput_Tab1 = Table<byte>([
        4, 4, 0, 0, 4, 4, 0, 4, 1, 2, 0, 4, 4, 0, 4, 4, 4, 4, 3, 3, 0, 4, 4, 4, 4, 0, 4, 4,
    ], at: 0x90E676);
    private static readonly delegate*<void>[] kSamus_FootstepGraphics =
    [
        &Samus_FootstepGraphics_Crateria, &Samus_FootstepGraphics_1, &Samus_FootstepGraphics_1,
        &Samus_FootstepGraphics_1, &Samus_FootstepGraphics_Maridia, &Samus_FootstepGraphics_1,
        &Samus_FootstepGraphics_1, &Samus_FootstepGraphics_1,
    ];
    private static readonly ConstTable<byte> byte_90EDC9 = Table<byte>([
        1, 0, 0, 0, 0, 2, 0, 4, 0, 4, 4, 4, 4, 0, 4, 0,
    ], at: 0x90EDC9);
    private static readonly delegate*<byte>[] kSamusCodeHandlers =
    [
        &SamusCode_00_LockSamus, &SamusCode_01_UnlockSamus, &SamusCode_02_ReachCeresElevator, &SamusCode_03,
        &SamusCode_04, &SamusCode_05_SetupDrained, &SamusCode_06_LockToStation, &SamusCode_07_SetupForElevator,
        &SamusCode_08_SetupForCeresStart, &SamusCode_08_SetupForZebesStart, &SamusCode_0A_ClearDrawHandler,
        &SamusCode_0B_DrawHandlerDefault, &SamusCode_0C_UnlockFromMapStation, &SamusCode_0D_IsGrappleActive,
        &SamusCode_0E, &SamusCode_0F_EnableTimerHandling, &SamusCode_10, &SamusCode_11_SetupForDeath,
        &SamusCode_12_SetSuperPaletteFlag1, &SamusCode_12_SetSuperPaletteFlag0, &SamusCode_14,
        &SamusCode_15_CalledBySuitAcquision, &SamusCode_16, &SamusCode_17_DisableRainbowSamusAndStandUp,
        &SamusCode_18, &SamusCode_17_FreezeDrainedSamus, &SamusCode_1A, &SamusCode_1B_CheckedLockSamus, &SamusCode_1C,
        &SamusCode_1D_ClearSoundInDoor, &SamusCode_1E, &SamusCode_1F,
    ];
    private static ushort* g_off_908BFF => (ushort*)RomPtr(0x908BFF);
    private static DisableMinimapAndMarkBossRoomAsExploredEnt* g_stru_90A83A => (DisableMinimapAndMarkBossRoomAsExploredEnt*)RomPtr(0x90A83A);
    private static ushort* kAtmosphericGraphicAnimationTimers => (ushort*)RomPtr(0x908B93);
    private static ushort* kAtmosphericTypeNumFrames => (ushort*)RomPtr(0x908BEF);
    private static ushort* kBeamPalettePtrs => (ushort*)RomPtr(0x90C3C9);
    private static ushort* kBeamTilePtrs => (ushort*)RomPtr(0x90C3B1);
    private static ushort* kDefaultAnimFramePtr => (ushort*)RomPtr(0x91B5D1);
    private static ushort* kDrawArmCannon_Tab2 => (ushort*)RomPtr(0x90C7A5);
    private static ushort* kFlareAnimDelays => (ushort*)RomPtr(0x90C481);
    private static ushort* kPlayerPoseToPtr => (ushort*)RomPtr(0x90C7DF);
    private static SamusPoseParams* kPoseParams => (SamusPoseParams*)RomPtr(0x91B629);
    private static ushort* kSamusAnimationDelayData => (ushort*)RomPtr(0x91B010);
    private static byte* kSamusFramesForUnderwaterSfx => RomPtr(0x90A514);
    private static ushort* kSamusPoseToBaseSpritemapIndexBottom => (ushort*)RomPtr(0x92945D);
    private static ushort* kSamusPoseToBaseSpritemapIndexTop => (ushort*)RomPtr(0x929263);
    private static ushort* kSpeedBoostToAnimFramePtr => (ushort*)RomPtr(0x91B5DE);
    private static ushort* kSpeedBoostToCtr => (ushort*)RomPtr(0x91B61F);
    private static ushort* off_90B5BB => (ushort*)RomPtr(0x90B5BB);
    private static ushort* off_90B609 => (ushort*)RomPtr(0x90B609);

    public static void nullsub_12()
    {
    }

    public static void Samus_Animate()  // 0x908000
    {
        kSamusFxHandlers[Within((fx_type & 0xF) >> 1, kSamusFxHandlers.Length)]();
        if (samus_pose == kPose_4D_FaceR_Jump_NoAim_NoMove_NoGun || samus_pose == kPose_4E_FaceL_Jump_NoAim_NoMove_NoGun)
        {
            if (samus_y_dir != 2 && samus_anim_frame == 1 && samus_anim_frame_timer == 1)
                samus_anim_frame_timer = 4;
            bool v1 = (--samus_anim_frame_timer & 0x8000) != 0;
            if (samus_anim_frame_timer == 0 || v1)
            {
                ++samus_anim_frame;
                Samus_HandleAnimDelay();
            }
        }
        else
        {
            bool v0 = (--samus_anim_frame_timer & 0x8000) != 0;
            if (samus_anim_frame_timer == 0 || v0)
            {
                ++samus_anim_frame;
                Samus_HandleAnimDelay();
            }
        }
    }

    public static void Samus_Animate_NoFx()  // 0x908078
    {
        ushort r18 = Samus_GetBottom_R18();
        samus_anim_frame_buffer = samus_x_speed_divisor;
        if (liquid_physics_type != 0)
            if ((liquid_physics_type & 1) != 0)
            {
                liquid_physics_type = 0;
                QueueSfx2_Max6(0xE);
                if ((samus_suit_palette_index & 4) == 0 && (samus_movement_type == 3 || samus_movement_type == 20))
                    QueueSfx1_Max6(Code(0x9080AE, 0x30));
                Samus_SpawnWaterSplash(r18);
            }
            else
                liquid_physics_type = 0;
    }

    private static readonly ushort kSamusPhys_AnimDelayInWater = 3;
    public static void Samus_Animate_WaterFx()  // 0x9080B8
    {
        ushort r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) == 0 && Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
        {
            samus_anim_frame_buffer = kSamusPhys_AnimDelayInWater;
            if (liquid_physics_type == kLiquidPhysicsType_Water)
                Samus_SpawnAirBubbles();
            else
            {
                liquid_physics_type = kLiquidPhysicsType_Water;
                QueueSfx2_Max6(0xD);
                Samus_SpawnWaterSplash(r18);
            }
        }
        else
            Samus_Animate_NoFx();
    }

    private static readonly ConstTable<byte> kWaterSplashTypeTable = Table<byte>([
        1, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0,
    ], at: 0x9081A4);
    public static void Samus_SpawnWaterSplash(ushort r18)  // 0x9080E6
    {
        if (kWaterSplashTypeTable[samus_movement_type] != 0)
        {
            atmospheric_gfx_frame_and_type[0] = 256;
            atmospheric_gfx_frame_and_type[1] = 256;
            atmospheric_gfx_anim_timer[0] = 3;
            atmospheric_gfx_anim_timer[1] = 3;
            atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos + 4);
            atmospheric_gfx_x_pos[1] = (ushort)(samus_x_pos - 3);
            atmospheric_gfx_y_pos[0] = (ushort)(r18 - 4);
            atmospheric_gfx_y_pos[1] = (ushort)(r18 - 4);
        }
        else
        {
            atmospheric_gfx_frame_and_type[0] = 768;
            atmospheric_gfx_anim_timer[0] = 2;
            atmospheric_gfx_x_pos[0] = samus_x_pos;
            atmospheric_gfx_y_pos[0] = fx_y_pos;
        }
        Samus_SpawnAirBubbles();
    }

    public static void Samus_SpawnAirBubbles()  // 0x90813E
    {
        ushort r20 = Samus_GetTop_R20();
        if ((short)(r20 - 24 - fx_y_pos) >= 0 && (nmi_frame_counter_word & 0x7F) == 0 && atmospheric_gfx_frame_and_type[2] == 0)
        {
            atmospheric_gfx_frame_and_type[2] = 1280;
            atmospheric_gfx_anim_timer[2] = 3;
            atmospheric_gfx_x_pos[2] = samus_x_pos;
            atmospheric_gfx_y_pos[2] = (ushort)(samus_y_pos - samus_y_radius + 6);
            QueueSfx2_Max6((ushort)((NextRandom() & 1) != 0 ? 15 : 17));
        }
        if (samus_pose == kPose_00_FaceF_Powersuit || samus_pose == kPose_9B_FaceF_VariaGravitySuit || (equipped_items & 0x20) != 0)
            samus_anim_frame_buffer = 0;
    }

    private static readonly ushort kSamusPhys_LavaDamagePerFrame = 0;
    private static readonly ushort kSamusPhys_LavaSubdamagePerFrame = 0x8000;
    public static void Samus_Animate_LavaFx()  // 0x9081C0
    {
        ushort r18 = Samus_GetBottom_R18();
        if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
        {
            if (speed_boost_counter != 0)
            {
                Samus_CancelSpeedBoost();
                samus_x_extra_run_speed = 0;
                samus_x_extra_run_subspeed = 0;
            }
            if ((equipped_items & 0x20) != 0)
            {
                samus_anim_frame_buffer = 0;
                liquid_physics_type = 2;
            }
            else
            {
                if ((game_time_frames & 7) == 0 && !Sign16(samus_health - 71))
                    QueueSfx3_Max3(0x2D);
                AddToHiLo(Ptr(ref samus_periodic_damage), Ptr(ref samus_periodic_subdamage), (uint)kSamusPhys_LavaDamagePerFrame << 16 | kSamusPhys_LavaSubdamagePerFrame);
                Samus_Animate_SubmergedLavaAcid();
            }
        }
        else
            Samus_Animate_NoFx();
    }

    private static readonly ushort kSamusPhys_AcidSubdamagePerFrame = 0x8000;
    private static readonly ushort kSamusPhys_AcidDamagePerFrame = 1;
    public static void Samus_Animate_AcidFx()  // 0x908219
    {
        ushort r18 = Samus_GetBottom_R18();
        if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
        {
            if ((game_time_frames & 7) == 0 && !Sign16(samus_health - 71))
                QueueSfx3_Max3(0x2D);
            AddToHiLo(Ptr(ref samus_periodic_damage), Ptr(ref samus_periodic_subdamage), (uint)kSamusPhys_AcidDamagePerFrame << 16 | kSamusPhys_AcidSubdamagePerFrame);
            Samus_Animate_SubmergedLavaAcid();
        }
        else
            Samus_Animate_NoFx();
    }

    private static readonly ushort kSamusPhys_AnimDelayInAcid = 2;
    public static void Samus_Animate_SubmergedLavaAcid()  // 0x90824C
    {
        ushort r20 = Samus_GetTop_R20();
        samus_anim_frame_buffer = kSamusPhys_AnimDelayInAcid;
        liquid_physics_type = 2;
        if ((short)(r20 - lava_acid_y_pos) < 0 && (atmospheric_gfx_frame_and_type[0] & 0x400) == 0)
        {
            atmospheric_gfx_frame_and_type[0] = 1024;
            atmospheric_gfx_frame_and_type[1] = 1024;
            atmospheric_gfx_frame_and_type[2] = 1024;
            atmospheric_gfx_frame_and_type[3] = 1024;
            atmospheric_gfx_anim_timer[0] = 3;
            atmospheric_gfx_anim_timer[3] = 3;
            atmospheric_gfx_anim_timer[1] = 0x8002;
            atmospheric_gfx_anim_timer[2] = 0x8002;
            atmospheric_gfx_y_pos[0] = lava_acid_y_pos;
            atmospheric_gfx_y_pos[1] = lava_acid_y_pos;
            atmospheric_gfx_y_pos[2] = lava_acid_y_pos;
            atmospheric_gfx_y_pos[3] = lava_acid_y_pos;
            atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos + 6);
            atmospheric_gfx_x_pos[1] = samus_x_pos;
            atmospheric_gfx_x_pos[2] = samus_x_pos;
            atmospheric_gfx_x_pos[3] = (ushort)(samus_x_pos - 6);
            if ((game_time_frames & 1) == 0)
                QueueSfx2_Max6(0x10);
        }
        if (samus_pose == kPose_00_FaceF_Powersuit || samus_pose == kPose_9B_FaceF_VariaGravitySuit || (equipped_items & 0x20) != 0)
            samus_anim_frame_buffer = 0;
    }

    public static bool Samus_AnimDelayFunc_0to5(byte* jp)  // 0x908344
    {
        return false;
    }

    public static bool Samus_AnimDelayFunc_6_GotoStartIfLittleHealth(byte* jp)  // 0x908346
    {
        samus_anim_frame = (ushort)(Sign16(samus_health - Code(0x908349, 30)) ? samus_anim_frame + 1 : 0);
        return true;
    }

    public static bool Samus_AnimDelayFunc_7(byte* jp)  // 0x908360
    {
        samus_movement_handler = Low(Fn.Samus_HandleMovement_DrainedCrouching);
        samus_anim_frame++;
        return true;
    }

    public static bool Samus_AnimDelayFunc_13_TransToPose(byte* jp)  // 0x9084B6
    {
        samus_new_pose_transitional = jp[1];
        samus_hurt_switch_index = 3;
        return false;
    }

    public static bool Samus_AnimDelayFunc_8_AutoJumpHack(byte* jp)  // 0x908370
    {
        if (samus_input_handler == Low(Fn.Samus_InputHandler_E91D))
            return Samus_AnimDelayFunc_13_TransToPose(jp);
        if (samus_new_pose != kPose_4B_FaceR_Jumptrans && samus_new_pose != kPose_4C_FaceL_Jumptrans && samus_new_pose != kPose_19_FaceR_SpinJump && samus_new_pose != kPose_1A_FaceL_SpinJump)
        {
            samus_input_handler = Low(Fn.HandleAutoJumpHack);
            return Samus_AnimDelayFunc_13_TransToPose(jp);
        }
        return false;
    }

    public static bool Samus_AnimDelayFunc_9_TransToPose(byte* jp)  // 0x90839A
    {
        if ((Word(jp + 1) & equipped_items) != 0)
        {
            if (samus_y_speed != 0 || samus_y_subspeed != 0)
                samus_new_pose_transitional = jp[6];
            else
                samus_new_pose_transitional = jp[5];
        }
        else if (samus_y_speed != 0 || samus_y_subspeed != 0)
            samus_new_pose_transitional = jp[4];
        else
            samus_new_pose_transitional = jp[3];
        samus_hurt_switch_index = 3;
        return false;
    }

    public static bool UNUSED_Samus_AnimDelayFunc_10(byte* jp)  // 0x9083F6
    {
        if (samus_y_speed != 0 || samus_y_subspeed != 0)
            samus_new_pose_transitional = jp[2];
        else
            samus_new_pose_transitional = jp[1];
        samus_hurt_switch_index = 3;
        return false;
    }

    public static bool Samus_AnimDelayFunc_11_SelectDelaySequenceWalljump(byte* jp)  // 0x90841D
    {
        ushort r20 = 0;
        if ((equipped_items & 0x20) == 0)
        {
            r20 = Samus_GetTop_R20();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r20))
                    goto LABEL_10;
            }
            else if (Sign16(fx_y_pos - r20) && (fx_liquid_options & 4) == 0)
                goto LABEL_10;
        }
        if ((equipped_items & 8) == 0)
            goto else_2;
        QueueSfx1_Max6(0x33);
        samus_anim_frame += 21;
        goto end_2;
        else_2:
        ;
        if ((equipped_items & 0x200) != 0)
            goto else_1;
        LABEL_10:
        QueueSfx1_Max6(Code(0x908452, 0x31));
        samus_anim_frame += 1;
        goto end_1;
        else_1:
        ;
        QueueSfx1_Max6(0x3E);
        samus_anim_frame += 11;
        end_1:
        ;
        end_2:
        ;
        return true;
    }

    public static bool Samus_AnimDelayFunc_12_TransToPose(byte* jp)  // 0x90848B
    {
        if ((Word(jp + 1) & equipped_items) != 0)
            samus_new_pose_transitional = jp[4];
        else
            samus_new_pose_transitional = jp[3];
        samus_hurt_switch_index = 3;
        return false;
    }

    public static bool Samus_AnimDelayFunc_14_Goto(byte* jp)  // 0x9084C7
    {
        samus_anim_frame -= jp[1];
        return true;
    }

    public static bool Samus_AnimDelayFunc_15_GotoStart(byte* jp)  // 0x9084DB
    {
        samus_anim_frame = 0;
        return true;
    }

    public static byte Samus_HandleSpeedBoosterAnimDelay(byte* jp)  // 0x90852C
    {
        if (samus_has_momentum_flag == 0 || (button_config_run_b & joypad1_lastkeys) == 0 || samus_movement_type != 1)
            return jp[0];
        if ((equipped_items & 0x2000) == 0)
        {
            samus_anim_frame = 0;
            samus_anim_frame_timer = (ushort)(samus_anim_frame_buffer + RomPtr(0x91, *kDefaultAnimFramePtr)[0]);
            return 0;
        }
        if ((byte)--speed_boost_counter != 0)
            return jp[0];
        ushort v2 = speed_boost_counter;
        if ((speed_boost_counter & 0x400) == 0)
        {
            v2 = (ushort)(speed_boost_counter + Code(0x908592, 256));
            speed_boost_counter = v2;
            if ((v2 & 0x400) != 0)
            {
                samus_echoes_sound_flag = 1;
                QueueSfx3_Max6(Code(0x9085A3, 3));
            }
        }
        int v3 = (byte)(v2 >> 8);
        speed_boost_counter = (ushort)(kSpeedBoostToCtr[v3] | speed_boost_counter & 0xFF00);
        samus_anim_frame = 0;
        samus_anim_frame_timer = (ushort)(samus_anim_frame_buffer + RomPtr(0x91, kSpeedBoostToAnimFramePtr[v3])[0]);
        return 0;
    }

    public static void Samus_HandleAnimDelay()
    {
        byte* p = RomPtr(0x91, kSamusAnimationDelayData[samus_pose]);
        if ((p[samus_anim_frame] & 0x80) != 0)
        {
            byte v1 = Samus_HandleSpeedBoosterAnimDelay(p + samus_anim_frame);
            if (kAnimDelayFuncs[v1 & 0xF](p + samus_anim_frame))
                samus_anim_frame_timer = (ushort)(samus_anim_frame_buffer + p[samus_anim_frame]);
        }
        else
        {
            if (samus_has_momentum_flag != 0 && samus_movement_type == 1)
            {
                ushort addr = (equipped_items & 0x2000) != 0 ? kSpeedBoostToAnimFramePtr[(byte)(speed_boost_counter >> 8)] : *kDefaultAnimFramePtr;
                p = RomPtr(0x91, addr);
            }
            samus_anim_frame_timer = (ushort)(samus_anim_frame_buffer + p[samus_anim_frame]);
        }
    }

    public static void Samus_Draw()
    {
        PairU16 v0;
        if (samus_knockback_timer != 0 || samus_invincibility_timer == 0 || samus_shine_timer != 0 || (nmi_frame_counter_word & 1) == 0)
        {
            ushort v2 = (ushort)(2 * samus_pose);
            samus_top_half_spritemap_index = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexTop[samus_pose]);
            ushort a = samus_top_half_spritemap_index;
            v0 = Samus_CalcSpritemapPos((ushort)(2 * samus_pose));
            DrawSamusSpritemap(a, v0.k, v0.j);
            ushort R36 = v2;
            if ((kSamusIsBottomDrawnFuncs[Within(samus_movement_type, kSamusIsBottomDrawnFuncs.Length)]() & 1) != 0)
            {
                samus_bottom_half_spritemap_index = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexBottom[R36 >> 1]);
                DrawSamusSpritemap(samus_bottom_half_spritemap_index, samus_spritemap_x_pos, samus_spritemap_y_pos);
            }
        }
        SetSamusTilesDefsForCurAnim();
    }

    public static byte SamusBottomDrawn_1()  // 0x908686
    {
        return 1;
    }

    public static byte SamusBottomDrawn_4()  // 0x908688
    {
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_0_Standing()  // 0x90868D
    {
        OamEnt* v1;
        if (samus_pose == kPose_00_FaceF_Powersuit)
        {
            ushort v0 = oam_next_ptr;
            v1 = gOamEnt(oam_next_ptr);
            *(ushort*)&v1->xcoord = (ushort)(samus_x_pos - 7 - layer1_x_pos);
            View.Sprite(v1, (samus_x_pos - 7 - layer1_x_pos));
            *(ushort*)&v1->ycoord = (ushort)(samus_y_pos - 17 - layer1_y_pos);
            *(ushort*)&v1->charnum = 14369;
            oam_next_ptr = (ushort)(v0 + 4);
        }
        return 1;
    }

    public static byte SamusBottomDrawn_3_SpinJump()  // 0x9086C6
    {
        if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack || samus_pose == kPose_1B_FaceR_SpaceJump || samus_pose == kPose_1C_FaceL_SpaceJump || samus_anim_frame == 0 || !Sign16(samus_anim_frame - kPose_0B_MoveR_Gun))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_A_Knockback()  // 0x9086EE
    {
        if (samus_pose != kPose_D7_FaceR_CrystalFlashEnd && samus_pose != kPose_D8_FaceL_CrystalFlashEnd || !Sign16(samus_anim_frame - 3))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_F_Transitions()  // 0x90870C
    {
        if (!Sign16(samus_pose - kPose_F1_FaceR_CrouchTrans_AimU))
            return 1;
        if (!Sign16(samus_pose - 219))
        {
            if (Sign16(samus_pose - 221))
            {
                if (samus_anim_frame != 0)
                    goto LABEL_8;
            }
            else if (samus_anim_frame != 2)
                goto LABEL_8;
            return 1;
        }
        if (samus_pose == kPose_35_FaceR_CrouchTrans || samus_pose == kPose_36_FaceL_CrouchTrans || samus_pose == kPose_3B_FaceR_StandTrans || samus_pose == kPose_3C_FaceL_StandTrans)
            return 1;
        LABEL_8:
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte UNUSED_SamusBottomDrawn_D()  // 0x90874C
    {
        if (samus_pose != (kPose_44_FaceL_Turn_Crouch | kPose_01_FaceR_Normal | 0x20) && samus_pose != (kPose_44_FaceL_Turn_Crouch | kPose_02_FaceL_Normal | 0x20) || Sign16(samus_anim_frame - 1))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_14_WallJump()  // 0x908768
    {
        if (Sign16(samus_anim_frame - 3) || !Sign16(samus_anim_frame - 13))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_19_DamageBoost()  // 0x90877C
    {
        if (Sign16(samus_anim_frame - 2) || !Sign16(samus_anim_frame - 9))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static byte SamusBottomDrawn_1B()  // 0x908790
    {
        if (Sign16(samus_pose - kPose_CF_FaceR_Ranintowall_AimUR))
        {
            if (samus_pose != kPose_CB_FaceR_Shinespark_Vert && samus_pose != kPose_CC_FaceL_Shinespark_Vert)
                return 1;
        }
        else if (samus_pose != kPose_E8_FaceR_Drained_CrouchFalling && samus_pose != kPose_E9_FaceL_Drained_CrouchFalling || !Sign16(samus_anim_frame - 2))
            return 1;
        samus_bottom_half_spritemap_index = 0;
        return 0;
    }

    public static void Samus_DrawEchoes()  // 0x9087BD
    {
        if ((speed_echoes_index & 0x8000) == 0)
        {
            if ((speed_boost_counter & 0xFF00) == 1024)
            {
                if (speed_echo_xpos[1] != 0)
                    Samus_DrawEcho(2);
                if (speed_echo_xpos[0] != 0)
                    Samus_DrawEcho(0);
            }
            return;
        }
        for (int i = 2; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (speed_echo_xpos[v1] == 0)
                continue;
            ushort v2 = speed_echo_ypos[v1];
            ushort v3;
            if (v2 != samus_y_pos)
            {
                if ((short)(v2 - samus_y_pos) < 0)
                    v3 = (ushort)(v2 + 2);
                else
                    v3 = (ushort)(v2 - 2);
                speed_echo_ypos[v1] = v3;
            }
            if ((speed_echo_xspeed[v1] & 0x8000) != 0)
            {
                ushort v5 = (ushort)(speed_echo_xspeed[v1] + speed_echo_xpos[v1]);
                speed_echo_xpos[v1] = v5;
                if ((short)(v5 - samus_x_pos) < 0)
                {
                    speed_echo_xpos[v1] = 0;
                    continue;
                }
            }
            else
            {
                ushort v4 = (ushort)(speed_echo_xspeed[v1] + speed_echo_xpos[v1]);
                speed_echo_xpos[v1] = v4;
                if ((short)(v4 - samus_x_pos) >= 0)
                {
                    speed_echo_xpos[v1] = 0;
                    continue;
                }
            }
            Samus_DrawEcho((ushort)i);
        }
        if (speed_echo_xpos[1] == 0 && speed_echo_xpos[0] == 0)
            speed_echoes_index = 0;
    }

    public static void Samus_DrawEcho(ushort j)  // 0x908855
    {
        int v1 = j >> 1;
        short v2 = (short)(speed_echo_ypos[v1] - kPoseParams[samus_pose].y_offset_to_gfx - layer1_y_pos);
        if (v2 >= 0 && Sign16(v2 - 248))
        {
            DrawSamusSpritemap(samus_top_half_spritemap_index, (ushort)(speed_echo_xpos[v1] - layer1_x_pos), (ushort)v2);
            if (samus_bottom_half_spritemap_index != 0)
                DrawSamusSpritemap(samus_bottom_half_spritemap_index, (ushort)(speed_echo_xpos[v1] - layer1_x_pos), (ushort)v2);
        }
    }

    public static void Samus_DrawShinesparkCrashEchoes(ushort k)  // 0x9088BA
    {
        if ((nmi_frame_counter_word & 1) != 0)
        {
            ushort a = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexTop[samus_pose]);
            short v2 = (short)(speed_echo_ypos[k >> 1] - kPoseParams[samus_pose].y_offset_to_gfx - layer1_y_pos);
            if (v2 >= 0 && Sign16(v2 - 248))
            {
                DrawSamusSpritemap(a, (ushort)(speed_echo_xpos[k >> 1] - layer1_x_pos), (ushort)v2);
                if ((kSamusIsBottomDrawnFuncs[Within(samus_movement_type, kSamusIsBottomDrawnFuncs.Length)]() & 1) != 0)
                {
                    ushort v5 = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexBottom[samus_pose]);
                    DrawSamusSpritemap(v5, (ushort)(speed_echo_xpos[k >> 1] - layer1_x_pos), (ushort)v2);
                }
            }
        }
    }

    public static void Samus_DrawShinesparkCrashEchoProjectiles()  // 0x908953
    {
        if ((nmi_frame_counter_word & 1) != 0)
        {
            if (speed_echo_xspeed[3] != 0)
                Samus_DrawEcho(6);
            if (speed_echo_xspeed[2] != 0)
                Samus_DrawEcho(4);
        }
    }

    public static void Samus_DrawStartingDeathAnim()  // 0x908976
    {
        bool v0 = (--samus_anim_frame_timer & 0x8000) != 0;
        if (samus_anim_frame_timer == 0 || v0)
        {
            ++samus_anim_frame;
            Samus_HandleAnimDelay();
        }
        Samus_DrawDuringDeathAnim();
    }

    public static void Samus_DrawDuringDeathAnim()  // 0x908998
    {
        ushort v1 = (ushort)(2 * samus_pose);
        ushort a = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexTop[samus_pose]);
        Samus_CalcSpritemapPos((ushort)(2 * samus_pose));
        DrawSamusSpritemap(a, (ushort)(layer1_x_pos + samus_spritemap_x_pos), (ushort)(layer1_y_pos + samus_spritemap_y_pos));
        ushort R36 = v1;
        if ((kSamusIsBottomDrawnFuncs[Within(samus_movement_type, kSamusIsBottomDrawnFuncs.Length)]() & 1) != 0)
            DrawSamusSpritemap((ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexBottom[R36 >> 1]), (ushort)(layer1_x_pos + samus_spritemap_x_pos), (ushort)(layer1_y_pos + samus_spritemap_y_pos));
        SetSamusTilesDefsForCurAnim();
    }

    public static void Samus_DrawWhenNotAnimatingOrDying()  // 0x908A00
    {
        PairU16 v0;
        ushort v2 = (ushort)(2 * samus_pose);
        ushort a = (ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexTop[samus_pose]);
        v0 = Samus_CalcSpritemapPos((ushort)(2 * samus_pose));
        DrawSamusSpritemap(a, v0.k, v0.j);
        ushort R36 = v2;
        if ((kSamusIsBottomDrawnFuncs[Within(samus_movement_type, kSamusIsBottomDrawnFuncs.Length)]() & 1) != 0)
            DrawSamusSpritemap((ushort)(samus_anim_frame + kSamusPoseToBaseSpritemapIndexBottom[R36 >> 1]), samus_spritemap_x_pos, samus_spritemap_y_pos);
        SetSamusTilesDefsForCurAnim();
    }

    public static void HandleAtmosphericEffects()
    {
        short v4;
        for (int i = 6; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            ushort v2 = atmospheric_gfx_frame_and_type[v1];
            if (v2 == 0)
                continue;
            ushort r18 = (ushort)(2 * (byte)v2);
            ushort v3 = (ushort)(2 * (byte)(v2 >> 8));
            v4 = (short)(atmospheric_gfx_anim_timer[v1] - 1);
            atmospheric_gfx_anim_timer[v1] = (ushort)v4;
            if (v4 != 0)
            {
                if (v4 < 0)
                {
                    if (v4 != -0x8000)
                        continue;
                    atmospheric_gfx_anim_timer[v1] = *(ushort*)RomPtr(0x90, (ushort)(r18 + kAtmosphericGraphicAnimationTimers[v3 >> 1]));
                }
            }
            else
            {
                atmospheric_gfx_anim_timer[v1] = *(ushort*)RomPtr(0x90, (ushort)(r18 + kAtmosphericGraphicAnimationTimers[v3 >> 1]));
                ushort v5 = (ushort)(atmospheric_gfx_frame_and_type[v1] + 1);
                atmospheric_gfx_frame_and_type[v1] = v5;
                if ((short)((byte)v5 - kAtmosphericTypeNumFrames[v3 >> 1]) >= 0)
                {
                    atmospheric_gfx_frame_and_type[v1] = 0;
                    continue;
                }
            }
            kAtmosphericTypeFuncs[Within(v3 >> 1, kAtmosphericTypeFuncs.Length)](v3, (ushort)i);
        }
    }

    public static void AtmosphericTypeFunc_1_FootstepSplash(ushort k, ushort j)  // 0x908AC5
    {
        short v4;
        OamEnt* v5;
        short v6;
        int v2 = j >> 1;
        ushort r18 = (ushort)(2 * (byte)atmospheric_gfx_frame_and_type[v2]);
        ushort v3 = oam_next_ptr;
        v4 = (short)(atmospheric_gfx_x_pos[v2] - layer1_x_pos - 4);
        if (v4 >= 0)
            if (Sign16(atmospheric_gfx_x_pos[v2] - layer1_x_pos - 260))
            {
                v5 = gOamEnt(oam_next_ptr);
                v5->xcoord = (byte)v4;
                View.Sprite(v5, v4);
                v6 = (short)(atmospheric_gfx_y_pos[v2] - layer1_y_pos - 4);
                if (v6 >= 0)
                    if (Sign16(atmospheric_gfx_y_pos[v2] - layer1_y_pos - 260))
                    {
                        v5->ycoord = (byte)v6;
                        *(ushort*)&v5->charnum = *(ushort*)RomPtr(0x90, (ushort)(r18 + g_off_908BFF[k >> 1]));
                        oam_next_ptr = (ushort)(v3 + 4);
                    }
            }
    }

    public static void AtmosphericTypeFunc_Common(ushort j, ushort a)  // 0x908B74
    {
        int v1 = j >> 1;
        if ((atmospheric_gfx_y_pos[v1] - layer1_y_pos & 0xFF00) == 0)
            DrawSamusSpritemap(a, (ushort)(atmospheric_gfx_x_pos[v1] - layer1_x_pos), (ushort)(atmospheric_gfx_y_pos[v1] - layer1_y_pos));
    }

    public static void AtmosphericTypeFunc_3_DivingSplash(ushort k, ushort j)  // 0x908B16
    {
        int v2 = j >> 1;
        ushort r18 = (byte)atmospheric_gfx_frame_and_type[v2];
        atmospheric_gfx_y_pos[v2] = fx_y_pos;
        AtmosphericTypeFunc_Common(j, (ushort)(r18 + 399));
    }

    public static void AtmosphericTypeFunc_4_LavaSurfaceDmg(ushort k, ushort j)  // 0x908B2E
    {
        int v2 = j >> 1;
        ushort v3;
        if ((j & 4) != 0)
            v3 = (ushort)(atmospheric_gfx_x_pos[v2] - 1);
        else
            v3 = (ushort)(atmospheric_gfx_x_pos[v2] + 1);
        atmospheric_gfx_x_pos[v2] = v3;
        --atmospheric_gfx_y_pos[j >> 1];
        AtmosphericTypeFunc_1_FootstepSplash(k, j);
    }

    public static void AtmosphericTypeFunc_67_Dust(ushort k, ushort j)  // 0x908B57
    {
        --atmospheric_gfx_y_pos[j >> 1];
        AtmosphericTypeFunc_1_FootstepSplash(k, j);
    }

    public static void AtmosphericTypeFunc_5_Bubbles(ushort k, ushort j)  // 0x908B64
    {
        ushort r18 = (byte)atmospheric_gfx_frame_and_type[j >> 1];
        AtmosphericTypeFunc_Common(j, (ushort)(r18 + 390));
    }

    public static PairU16 Samus_CalcSpritemapPos(ushort k)
    {
        PairU16 v1;
        if ((ceres_status & 0x8000) == 0)
            v1 = kSamus_CalcSpritemapPos[Within(samus_movement_type, kSamus_CalcSpritemapPos.Length)](k);
        else
        {
            ushort old_x = samus_x_pos;
            ushort old_y = samus_y_pos;
            Samus_CalcPos_Mode7();
            v1 = kSamus_CalcSpritemapPos[Within(samus_movement_type, kSamus_CalcSpritemapPos.Length)](k);
            samus_y_pos = old_y;
            samus_x_pos = old_x;
        }
        return MakePairU16(v1.k, v1.j);
    }

    public static PairU16 Samus_CalcSpritemapPos_Default(ushort j)  // 0x908C94
    {
        int v1 = (sbyte)*(&kPoseParams[0].y_offset_to_gfx + 4 * j);
        samus_spritemap_y_pos = (ushort)(samus_y_pos - v1 - layer1_y_pos);
        samus_spritemap_x_pos = (ushort)(samus_x_pos - layer1_x_pos);
        return MakePairU16(samus_spritemap_x_pos, samus_spritemap_y_pos);
    }

    private static readonly ConstTable<byte> g_byte_908D28 = Table<byte>([
        3, 6, 0, 0, 3, 6, 0, 0, 3, 3, 6, 0, 3, 3, 6, 0,
    ], at: 0x908D28);
    public static PairU16 Samus_CalcSpritemapPos_Standing(ushort j)  // 0x908CC3
    {
        short v1;
        PairU16 v3;
        v1 = (short)(j >> 1);
        if (j >> 1 == 0 || v1 == kPose_9B_FaceF_VariaGravitySuit)
        {
            if (!Sign16(samus_anim_frame - 2))
            {
                samus_spritemap_y_pos = (ushort)(samus_y_pos - 1 - layer1_y_pos);
                samus_spritemap_x_pos = (ushort)(samus_x_pos - layer1_x_pos);
                return MakePairU16((ushort)(samus_x_pos - layer1_x_pos), (ushort)(samus_y_pos - 1 - layer1_y_pos));
            }
        }
        else if (!Sign16(v1 - kPose_A4_FaceR_LandJump) && Sign16(v1 - kPose_A8_FaceR_Grappling))
        {
            ushort r18 = *(ushort*)g_byte_908D28.Bytes((ushort)(samus_anim_frame + 4 * (v1 - 164)));
            samus_spritemap_y_pos = (ushort)(samus_y_pos - r18 - layer1_y_pos);
            samus_spritemap_x_pos = (ushort)(samus_x_pos - layer1_x_pos);
            return MakePairU16((ushort)(samus_x_pos - layer1_x_pos), (ushort)(samus_y_pos - r18 - layer1_y_pos));
        }
        v3 = Samus_CalcSpritemapPos_Default(j);
        return MakePairU16(v3.k, v3.j);
    }

    private static readonly ConstTable<sbyte> byte_908D80 = Table<sbyte>([
        -8, 0, -8, 0, -4, -2, -4, -2, 0, 0, 0, 0, -4, 0, -4, 0, 5, 4, 5, 4, 0, 0, 0, 0,
    ], at: 0x908D80);
    public static PairU16 Samus_CalcSpritemapPos_Crouch(ushort j)  // 0x908D3C
    {
        short v1;
        v1 = (short)(j >> 1);
        if (Sign16((j >> 1) - kPose_35_FaceR_CrouchTrans) || !Sign16(v1 - kPose_41_FaceL_Morphball_Ground))
            return Samus_CalcSpritemapPos_Default(j);
        else
        {
            int v4 = byte_908D80[(ushort)(samus_anim_frame + 2 * (v1 - 53))];
            samus_spritemap_y_pos = (ushort)(v4 + samus_y_pos - layer1_y_pos);
            samus_spritemap_x_pos = (ushort)(samus_x_pos - layer1_x_pos);
            return MakePairU16((ushort)(samus_x_pos - layer1_x_pos), samus_spritemap_y_pos);
        }
    }

    private static readonly ConstTable<sbyte> byte_908DEF = Table<sbyte>([
        7, 5, -8, -8, -8, -8, -8, -5, 4, 4, 4, 4, 0, 0, 4, -3, -5, 0, 0, 4, -3, -5, -3, 4, 0, 0, 4, 0, 0, 4, 0, 0,
    ], at: 0x908DEF);
    public static PairU16 Samus_CalcSpritemapPos_Special(ushort j)  // 0x908D98
    {
        int v1;
        int v2;
        v1 = j >> 1;
        if (v1 == kPose_E8_FaceR_Drained_CrouchFalling || v1 == kPose_E9_FaceL_Drained_CrouchFalling)
            v2 = byte_908DEF[samus_anim_frame];
        else
        {
            if (v1 != kPose_EA_FaceR_Drained_Stand && v1 != kPose_EB_FaceL_Drained_Stand || (short)(samus_anim_frame - 5) < 0)
                return Samus_CalcSpritemapPos_Default(j);
            v2 = -3;
        }
        samus_spritemap_y_pos = (ushort)(v2 + samus_y_pos - layer1_y_pos);
        samus_spritemap_x_pos = (ushort)(samus_x_pos - layer1_x_pos);
        return MakePairU16((ushort)(samus_x_pos - layer1_x_pos), (ushort)(v2 + samus_y_pos - layer1_y_pos));
    }

    public static void SetLiquidPhysicsType()
    {
        ushort r18 = Samus_GetBottom_R18();
        switch ((fx_type & 0xF) >> 1)
        {
            case 1:
            case 2:
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                    liquid_physics_type = kLiquidPhysicsType_LavaAcid;
                else
                    liquid_physics_type = 0;
                break;
            case 3:
                if ((fx_y_pos & 0x8000) == 0 && Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
                    liquid_physics_type = kLiquidPhysicsType_Water;
                else
                    liquid_physics_type = 0;
                break;
            default: liquid_physics_type = 0; break;
        }
    }

    public static void Samus_HandleMovement_X()  // 0x908E64
    {
        Samus_HandleExtraRunspeedX();
        Samus_MoveX(Samus_CalcBaseSpeed_X(Samus_DetermineSpeedTableEntryPtr_X()));
    }

    public static void Samus_MoveX(int amt)  // 0x908EA9
    {
        if (!(samus_x_accel_mode == 0 || samus_x_accel_mode == 2))
            goto else_2;
        if (!(samus_pose_x_dir != 4))
            goto end_1;
        LABEL_6:
        amt = Samus_CalcDisplacementMoveRight(amt);
        goto LABEL_8;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        if (samus_pose_x_dir != 8)
            goto LABEL_6;
        end_2:
        ;
        amt = Samus_CalcDisplacementMoveLeft(amt);
        LABEL_8:
        if (amt < 0)
            Samus_MoveLeft(amt);
        else
            Samus_MoveRight(amt);
    }

    public static void Samus_BombJumpRisingXMovement_()
    {
        int amt = 0;
        if (knockback_dir == 0)
            goto end_1;
        amt = Samus_CalcBaseSpeed_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (knockback_x_dir == 0)
            goto LABEL_6;
        LABEL_5:
        amt = Samus_CalcDisplacementMoveRight(amt);
        goto LABEL_7;
        end_1:
        ;
        amt = Samus_CalcBaseSpeed_X(addr_stru_909F25);
        if ((byte)bomb_jump_dir != 1)
            goto LABEL_5;
        LABEL_6:
        amt = Samus_CalcDisplacementMoveLeft(amt);
        LABEL_7:
        if (amt < 0)
            Samus_MoveLeft(amt);
        else
            Samus_MoveRight(amt);
    }

    public static void Samus_BombJumpRisingYMovement_()
    {
        if (samus_y_dir == 1)
            if ((samus_y_speed & 0x8000) != 0)
            {
                samus_y_subspeed = 0;
                samus_y_speed = 0;
                samus_y_dir = 2;
                if ((byte)bomb_jump_dir != 2)
                    samus_x_accel_mode = 2;
            }
            else if (Sign16(samus_y_speed - 1))
                if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
                    samus_input_handler = Low(Fn.Samus_InputHandler_E913);
    }

    public static void Samus_BombJumpFallingXMovement_()
    {
        int amt = Samus_CalcBaseSpeed_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (samus_var62 == 1)
            amt = Samus_CalcDisplacementMoveLeft(amt);
        else
            amt = Samus_CalcDisplacementMoveRight(amt);
        if (amt < 0)
            Samus_MoveLeft(amt);
        else
            Samus_MoveRight(amt);
    }

    public static void Samus_BombJumpFallingYMovement_()
    {
        if (Sign16(samus_y_speed - 5))
            AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), (uint)samus_y_accel << 16 | samus_y_subaccel);
        Samus_MoveDown((int)((uint)samus_y_speed << 16 | samus_y_subspeed));
    }

    public static void Samus_JumpingMovement()  // 0x908FB3
    {
        Pair_Bool_Amt pair = default;
        Samus_HandleExtraRunspeedX();
        if (samus_pose == kPose_4B_FaceR_Jumptrans || samus_pose == kPose_4C_FaceL_Jumptrans || !Sign16(samus_pose - kPose_55_FaceR_Jumptrans_AimU) && Sign16(samus_pose - kPose_5B))
        {
            samus_x_accel_mode = 0;
            Samus_Move_NoBaseSpeed_X();
            Samus_MoveExtraY();
            return;
        }
        if (samus_y_dir == 1 && ((button_config_jump_a & joypad1_lastkeys) == 0 || (samus_y_speed & 0x8000) != 0))
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 2;
        }
        pair = Samus_CalcBaseSpeed_NoDecel_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (samus_movement_type == 20)
        {
            if (samus_x_accel_mode == 0)
                samus_x_accel_mode = 2;
            goto LABEL_17;
        }
        if (!(samus_x_accel_mode != 0 || (joypad1_lastkeys & 0x100) != 0 || (joypad1_lastkeys & 0x200) != 0))
            goto end_1;
        LABEL_17:
        Samus_MoveX(pair.amt);
        goto LABEL_18;
        end_1:
        ;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_collision_flag = 0;
        LABEL_18:
        Samus_MoveY_WithSpeedCalc();
    }

    private static readonly ushort g_word_909E9F = 8;
    public static void Samus_SpinJumpMovement()  // 0x909040
    {
        Pair_Bool_Amt pair = default;
        Samus_HandleExtraRunspeedX();
        if (samus_y_dir == 1 && ((button_config_jump_a & joypad1_lastkeys) == 0 || (samus_y_speed & 0x8000) != 0))
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 2;
        }
        pair = Samus_CalcBaseSpeed_NoDecel_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (pair.flag || samus_x_accel_mode == 1)
            goto LABEL_12;
        if (!(samus_pose_x_dir == 4))
            goto end_1;
        if ((joypad1_lastkeys & kButton_Left) != 0)
            goto LABEL_12;
        LABEL_11:
        pair.amt = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_collision_flag = 0;
        samus_x_accel_mode = 0;
        goto LABEL_14;
        end_1:
        ;
        if ((joypad1_lastkeys & kButton_Right) == 0)
            goto LABEL_11;
        LABEL_12:
        if (samus_x_accel_mode == 0)
            samus_x_accel_mode = 2;
        LABEL_14:
        Samus_MoveX(pair.amt);
        if (Samus_WallJumpCheck((short)g_word_909E9F << 16) == 0)
            Samus_MoveY_WithSpeedCalc();
    }

    public static void Samus_CheckStartFalling()  // 0x9090C4
    {
        if (samus_y_dir == 1 && (samus_y_speed & 0x8000) != 0)
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 2;
        }
    }

    public static void Samus_MoveY_WithSpeedCalc()  // 0x9090E2
    {
        int amt = (int)((uint)samus_y_speed << 16 | samus_y_subspeed);
        if (samus_y_dir == 2)
        {
            if (samus_y_speed != Code(0x90910F, 5))
                AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), (uint)samus_y_accel << 16 | samus_y_subaccel);
        }
        else
            AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), (uint)-(samus_y_accel << 16 | samus_y_subaccel));
        if (samus_y_dir != 2)
            amt = -amt;
        amt += (int)((uint)extra_samus_y_displacement << 16 | extra_samus_y_subdisplacement);
        if (amt < 0)
            Samus_MoveUp(amt);
        else
            Samus_MoveDown(amt);
    }

    public static void Samus_FallingMovement()  // 0x909168
    {
        Samus_HandleExtraRunspeedX();
        Pair_Bool_Amt pair = Samus_CalcBaseSpeed_NoDecel_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (samus_x_accel_mode != 0 || (joypad1_lastkeys & kButton_Right) != 0 || (joypad1_lastkeys & kButton_Left) != 0)
            Samus_MoveX(pair.amt);
        else
        {
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_collision_flag = 0;
        }
        Samus_CheckStartFalling();
        Samus_MoveY_WithSpeedCalc();
    }

    public static void Samus_MorphedFallingMovement()  // 0x90919F
    {
        Pair_Bool_Amt pair = Samus_CalcBaseSpeed_NoDecel_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (samus_x_accel_mode == 0 && (joypad1_lastkeys & kButton_Right) == 0 && (joypad1_lastkeys & kButton_Left) == 0)
        {
            pair.amt = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_collision_flag = 0;
        }
        Samus_MoveX(pair.amt);
        Samus_CheckStartFalling();
        Samus_MoveY_WithSpeedCalc();
    }

    public static void Samus_MorphedBouncingMovement()  // 0x9091D1
    {
        Pair_Bool_Amt pair = Samus_CalcBaseSpeed_NoDecel_X(Samus_DetermineSpeedTableEntryPtr_X());
        if (samus_x_accel_mode == 0 && (joypad1_lastkeys & kButton_Right) == 0 && (joypad1_lastkeys & kButton_Left) == 0)
        {
            pair.amt = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_collision_flag = 0;
        }
        Samus_MoveX(pair.amt);
        if (knockback_dir == 0)
            if (extra_samus_y_displacement != 0 || extra_samus_y_subdisplacement != 0)
            {
                samus_y_dir = 2;
                samus_y_subspeed = 0;
                samus_y_speed = 0;
                int amt = (int)((uint)extra_samus_y_displacement << 16 | extra_samus_y_subdisplacement);
                if (amt < 0)
                    Samus_MoveUp(amt);
                else
                    Samus_MoveDown(amt + 0x10000);
            }
            else
            {
                Samus_CheckStartFalling();
                Samus_MoveY_WithSpeedCalc();
            }
    }

    public static void Samus_Move_NoSpeedCalc_Y()  // 0x90923F
    {
        int amt = (int)((uint)extra_samus_y_displacement << 16 | extra_samus_y_subdisplacement);
        if (amt == 0)
        {
            if (samus_pos_adjusted_by_slope_flag == 0)
                amt = (int)((uint)samus_total_x_speed << 16 | samus_total_x_subspeed);
            Samus_MoveDown(amt + 0x10000);
        }
        else if (amt < 0)
            Samus_MoveUp(amt);
        else
            Samus_MoveDown(amt + 0x10000);
    }

    public static void Samus_MoveExtraY()  // 0x909288
    {
        int amt = (int)((uint)extra_samus_y_displacement << 16 | extra_samus_y_subdisplacement);
        if (amt != 0)
            if (amt < 0)
                Samus_MoveUp(amt);
            else
                Samus_MoveDown(amt + 0x10000);
    }

    public static byte Samus_CheckAndMoveY()  // 0x9092B8
    {
        if (samus_y_dir == 0)
            return 0;
        Samus_CheckStartFalling();
        Samus_MoveY_WithSpeedCalc();
        return 1;
    }

    public static byte Samus_MoveY_Simple_()  // 0x9092C7
    {
        if (samus_y_dir == 0)
            return 0;
        Samus_CheckStartFalling();
        Samus_MoveY_WithSpeedCalc();
        return 1;
    }

    public static void Samus_Move_NoBaseSpeed_X()  // 0x909348
    {
        Samus_MoveX(0);
    }

    public static void Samus_MoveLeft(int amt)  // 0x909350
    {
        amt = -amt;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
        {
            Samus_ClearXSpeedIfColl();
            Samus_MoveLeft_NoColl(amt);
            Samus_AlignYPosSlope();
        }
        else
        {
            amt = Samus_MoveRight_NoSolidColl(-amt);
            SetHiLo(Ptr(ref projectile_init_speed_samus_moved_left), Ptr(ref projectile_init_speed_samus_moved_left_fract), (uint)amt);
            if ((samus_collision_direction & 1) != 0)
                samus_collision_flag = 0;
            Samus_ClearXSpeedIfColl();
            Samus_AlignYPosSlope();
        }
    }

    public static void Samus_MoveRight(int amt)  // 0x9093B1
    {
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
        {
            Samus_ClearXSpeedIfColl();
            Samus_MoveRight_NoColl(amt);
            Samus_AlignYPosSlope();
        }
        else
        {
            amt = Samus_MoveRight_NoSolidColl(amt);
            SetHiLo(Ptr(ref projectile_init_speed_samus_moved_right), Ptr(ref projectile_init_speed_samus_moved_right_fract), (uint)amt);
            if ((samus_collision_direction & 1) == 0)
                samus_collision_flag = 0;
            Samus_ClearXSpeedIfColl();
            Samus_AlignYPosSlope();
        }
    }

    public static void Samus_MoveUp(int amt)  // 0x9093EC
    {
        samus_collision_direction = 2;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(-amt);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
        {
            Samus_MoveUp_SetPoseCalcInput();
            Samus_MoveUp_NoColl(amt);
        }
        else
        {
            amt = Samus_MoveDown_NoSolidColl(-amt);
            SetHiLo(Ptr(ref projectile_init_speed_samus_moved_up), Ptr(ref projectile_init_speed_samus_moved_up_fract), (uint)amt);
            Samus_MoveUp_SetPoseCalcInput();
        }
    }

    public static void Samus_MoveDown(int amt)  // 0x909440
    {
        samus_collision_direction = 3;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
        {
            Samus_MoveDown_SetPoseCalcInput();
            Samus_MoveDown_NoColl(amt);
        }
        else
        {
            amt = Samus_MoveDown_NoSolidColl(amt);
            projectile_init_speed_samus_moved_down_fract = (ushort)amt;
            projectile_init_speed_samus_moved_down = (ushort)(amt >> 16);
            Samus_MoveDown_SetPoseCalcInput();
        }
    }

    public static void Samus_MoveHandler_ReleaseFromGrapple()  // 0x90946E
    {
        if (samus_y_dir == 1 && (samus_y_speed & 0x8000) != 0)
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 2;
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        }
        samus_x_accel_mode = 2;
        int amt = Samus_CalcBaseSpeed_X(Samus_DetermineGrappleSwingSpeed_X());
        if (samus_x_accel_mode != 0 || (joypad1_lastkeys & kButton_Right) != 0 || (joypad1_lastkeys & kButton_Left) != 0)
            Samus_MoveX(amt);
        else
        {
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_collision_flag = 0;
        }
        Samus_MoveY_WithSpeedCalc();
        if (input_to_pose_calc != 0)
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
    }

    public static void Samus_HandleMovement_DrainedCrouching()  // 0x9094CB
    {
        Samus_MoveY_WithSpeedCalc();
        if (samus_collision_flag != 0)
        {
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
            samus_anim_frame_timer = 8;
            samus_anim_frame = 7;
            samus_y_subspeed = 0;
            samus_y_speed = 0;
        }
    }

    public static void CallScrollingFinishedHook(uint ea)
    {
        switch (ea)
        {
            case Fn.Samus_ScrollFinishedHook_SporeSpawnFight: Samus_ScrollFinishedHook_SporeSpawnFight(); return;
            default: Unreachable(); break;
        }
    }

    public static void MainScrollingRoutine()  // 0x9094EC
    {
        ushort v0 = 0;
        ushort v1 = 0;
        if (slow_grabble_scrolling_flag != 0)
        {
            if ((samus_x_pos & 0x8000) != 0)
                goto LABEL_14;
            v0 = (ushort)(samus_x_pos - layer1_x_pos);
            if (samus_x_pos < layer1_x_pos)
                goto LABEL_7;
            if (v0 >= 0xA0)
            {
                layer1_x_pos += 3;
                goto LABEL_8;
            }
            if (!(v0 < 0x60))
                goto end_1;
        LABEL_7:
            layer1_x_pos -= 3;
        end_1:
            ;
        LABEL_8:
            if ((samus_y_pos & 0x8000) == 0)
            {
                v1 = (ushort)(samus_y_pos - layer1_y_pos);
                if (samus_y_pos >= layer1_y_pos)
                {
                    if (v1 >= 0x90)
                    {
                        layer1_y_pos += 3;
                        goto LABEL_14;
                    }
                    if (v1 >= 0x70)
                        goto LABEL_14;
                }
                layer1_y_pos -= 3;
            }
        LABEL_14:
            HandleAutoscrolling_X();
            HandleAutoscrolling_Y();
            goto LABEL_16;
        }
        Samus_CalcDistanceMoved_X();
        Samus_HandleScroll_X();
        Samus_CalcDistanceMoved_Y();
        Samus_HandleScroll_Y();
        LABEL_16:
        if (scrolling_finished_hook != 0)
            CallScrollingFinishedHook((uint)(scrolling_finished_hook | 0x900000));
        samus_prev_x_pos = samus_x_pos;
        samus_prev_x_subpos = samus_x_subpos;
        samus_prev_y_pos = samus_y_pos;
        samus_prev_y_subpos = samus_y_subpos;
    }

    public static void Samus_ScrollFinishedHook_SporeSpawnFight()  // 0x909589
    {
        if (layer1_y_pos <= 0x1D0)
            layer1_y_pos = 464;
    }

    private static readonly ConstTable<ushort> kSamus_HandleScroll_X_FaceLeft = Table<ushort>([
        0xa0, 0x50, 0x20, 0xe0,
    ], at: 0x909647);
    private static readonly ConstTable<ushort> kSamus_HandleScroll_X_FaceRight = Table<ushort>([
        0x60, 0x40, 0x20, 0xe0,
    ], at: 0x90963F);
    public static void Samus_HandleScroll_X()  // 0x9095A0
    {
        if (samus_prev_x_pos == samus_x_pos)
        {
            HandleAutoscrolling_X();
            return;
        }
        if (((knockback_dir != 0 || samus_movement_type == 16 || samus_x_accel_mode == 1 ? 1 : 0) ^ (samus_pose_x_dir != 4 ? 1 : 0)) != 0)
            ideal_layer1_xpos = (ushort)(samus_x_pos - kSamus_HandleScroll_X_FaceRight[camera_distance_index >> 1]);
        else
            ideal_layer1_xpos = (ushort)(samus_x_pos - kSamus_HandleScroll_X_FaceLeft[camera_distance_index >> 1]);
        if (ideal_layer1_xpos != layer1_x_pos)
            if ((short)(ideal_layer1_xpos - layer1_x_pos) < 0)
            {
                AddToHiLo(Ptr(ref layer1_x_pos), Ptr(ref layer1_x_subpos), (uint)-(absolute_moved_last_frame_x << 16 | absolute_moved_last_frame_x_fract));
                HandleScrollingWhenTriggeringScrollLeft();
            }
            else
            {
                AddToHiLo(Ptr(ref layer1_x_pos), Ptr(ref layer1_x_subpos), (uint)absolute_moved_last_frame_x << 16 | absolute_moved_last_frame_x_fract);
                HandleScrollingWhenTriggeringScrollRight();
            }
    }

    public static void Samus_HandleScroll_Y()  // 0x90964F
    {
        if (samus_prev_y_pos == samus_y_pos)
            HandleAutoscrolling_Y();
        else
        {
            if (samus_y_dir == 1)
                ideal_layer1_ypos = (ushort)(samus_y_pos - down_scroller);
            else
                ideal_layer1_ypos = (ushort)(samus_y_pos - up_scroller);
            if (ideal_layer1_ypos != layer1_y_pos)
                if ((short)(ideal_layer1_ypos - layer1_y_pos) < 0)
                {
                    AddToHiLo(Ptr(ref layer1_y_pos), Ptr(ref layer1_y_subpos), (uint)-(absolute_moved_last_frame_y << 16 | absolute_moved_last_frame_y_fract));
                    HandleScrollingWhenTriggeringScrollUp();
                }
                else
                {
                    AddToHiLo(Ptr(ref layer1_y_pos), Ptr(ref layer1_y_subpos), (uint)absolute_moved_last_frame_y << 16 | absolute_moved_last_frame_y_fract);
                    HandleScrollingWhenTriggeringScrollDown();
                }
        }
    }

    public static void Samus_CalcDistanceMoved_X()  // 0x9096C0
    {
        if ((short)(samus_x_pos - samus_prev_x_pos) >= 0)
            SetHiLo(Ptr(ref absolute_moved_last_frame_x), Ptr(ref absolute_moved_last_frame_x_fract), ((uint)samus_x_pos << 16 | samus_x_subpos) - ((uint)samus_prev_x_pos << 16 | samus_prev_x_subpos) + 0x10000);
        else
            SetHiLo(Ptr(ref absolute_moved_last_frame_x), Ptr(ref absolute_moved_last_frame_x_fract), ((uint)samus_prev_x_pos << 16 | samus_prev_x_subpos) - ((uint)samus_x_pos << 16 | samus_x_subpos) + 0x10000);
    }

    public static void Samus_CalcDistanceMoved_Y()  // 0x9096FF
    {
        if ((short)(samus_y_pos - samus_prev_y_pos) >= 0)
            SetHiLo(Ptr(ref absolute_moved_last_frame_y), Ptr(ref absolute_moved_last_frame_y_fract), ((uint)samus_y_pos << 16 | samus_y_subpos) - ((uint)samus_prev_y_pos << 16 | samus_prev_y_subpos) + 0x10000);
        else
            SetHiLo(Ptr(ref absolute_moved_last_frame_y), Ptr(ref absolute_moved_last_frame_y_fract), ((uint)samus_prev_y_pos << 16 | samus_prev_y_subpos) - ((uint)samus_y_pos << 16 | samus_y_subpos) + 0x10000);
    }

    public static void Samus_HandleExtraRunspeedX()  // 0x90973E
    {
        ushort r18 = 0;
        if ((equipped_items & 0x20) != 0)
            goto end_3;
        r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) == 0)
            goto else_2;
        if (!((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18)))
            goto end_1;
        LABEL_24:
        if (samus_has_momentum_flag == 0)
        {
            samus_x_extra_run_speed = 0;
            samus_x_extra_run_subspeed = 0;
        }
        goto LABEL_26;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
            goto LABEL_24;
        end_2:
        ;
        end_3:
        ;
        if (samus_movement_type != 1 || (button_config_run_b & joypad1_lastkeys) == 0)
            goto LABEL_24;
        if ((equipped_items & 0x2000) != 0)
        {
            if (samus_has_momentum_flag == 0)
            {
                samus_has_momentum_flag = 1;
                special_samus_palette_timer = 1;
                special_samus_palette_frame = 0;
                speed_boost_counter = kSpeedBoostToCtr[0];
            }
            if ((short)(samus_x_extra_run_speed - kSamus_HandleExtraRunspeedX_Tab2[0]) >= 0 && (short)(samus_x_extra_run_subspeed - kSamus_HandleExtraRunspeedX_Tab3[0]) >= 0)
            {
                samus_x_extra_run_speed = kSamus_HandleExtraRunspeedX_Tab2[0];
                samus_x_extra_run_subspeed = kSamus_HandleExtraRunspeedX_Tab3[0];
                goto LABEL_26;
            }
        }
        else
        {
            if (samus_has_momentum_flag == 0)
            {
                samus_has_momentum_flag = 1;
                speed_boost_counter = 0;
            }
            if ((short)(samus_x_extra_run_speed - kSamus_HandleExtraRunspeedX_Tab4[0]) >= 0 && (short)(samus_x_extra_run_subspeed - kSamus_HandleExtraRunspeedX_Tab5[0]) >= 0)
            {
                samus_x_extra_run_speed = kSamus_HandleExtraRunspeedX_Tab4[0];
                samus_x_extra_run_subspeed = kSamus_HandleExtraRunspeedX_Tab5[0];
                goto LABEL_26;
            }
        }
        AddToHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), (uint)kSamus_HandleExtraRunspeedX_Tab0[0] << 16 | kSamus_HandleExtraRunspeedX_Tab1[0]);
        LABEL_26:
        if ((speed_boost_counter & 0xFF00) == 1024)
            samus_contact_damage_index = 1;
    }

    public static void Samus_MoveRight_NoColl(int amt)  // 0x909826
    {
        AddToHiLo(Ptr(ref samus_x_pos), Ptr(ref samus_x_subpos), (uint)amt);
        SetHiLo(Ptr(ref projectile_init_speed_samus_moved_right), Ptr(ref projectile_init_speed_samus_moved_right_fract), (uint)amt);
    }

    public static void Samus_MoveLeft_NoColl(int amt)  // 0x909842
    {
        AddToHiLo(Ptr(ref samus_x_pos), Ptr(ref samus_x_subpos), (uint)-amt);
        SetHiLo(Ptr(ref projectile_init_speed_samus_moved_left), Ptr(ref projectile_init_speed_samus_moved_left_fract), (uint)-amt);
    }

    public static void Samus_MoveDown_NoColl(int amt)  // 0x909871
    {
        AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)amt);
        SetHiLo(Ptr(ref projectile_init_speed_samus_moved_down), Ptr(ref projectile_init_speed_samus_moved_down_fract), (uint)amt);
    }

    public static void Samus_MoveUp_NoColl(int amt)  // 0x90988D
    {
        AddToHiLo(Ptr(ref samus_y_pos), Ptr(ref samus_y_subpos), (uint)-amt);
        SetHiLo(Ptr(ref projectile_init_speed_samus_moved_up), Ptr(ref projectile_init_speed_samus_moved_up_fract), (uint)-amt);
    }

    private static readonly ConstTable<ushort> kSamus_InitJump_Speed_Y = Table<ushort>([4, 1, 2], at: 0x909EB9);
    private static readonly ConstTable<ushort> kSamus_InitJump_Subspeed_Y = Table<ushort>([0xe000, 0xc000, 0xc000], at: 0x909EBF);
    private static readonly ConstTable<ushort> kSamus_InitJump_Tab2 = Table<ushort>([6, 2, 3], at: 0x909EC5);
    private static readonly ConstTable<ushort> kSamus_InitJump_Tab3 = Table<ushort>([0, 0x8000, 0x8000], at: 0x909ECB);
    public static void Samus_InitJump()  // 0x9098BC
    {
        ushort v0 = 0;
        ushort r18 = 0;
        int v1 = 0;
        if ((equipped_items & 0x20) != 0)
            goto LABEL_7;
        r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
            goto end_1;
        if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
        {
            v0 = 2;
            goto LABEL_11;
        }
        LABEL_7:
        v0 = 0;
        goto LABEL_11;
        end_1:
        ;
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - r18))
            goto LABEL_7;
        v0 = 4;
        LABEL_11:
        ;
        v1 = v0 >> 1;
        if ((equipped_items & 0x100) != 0)
        {
            samus_y_subspeed = kSamus_InitJump_Tab3[v1];
            samus_y_speed = kSamus_InitJump_Tab2[v1];
        }
        else
        {
            samus_y_subspeed = kSamus_InitJump_Subspeed_Y[v1];
            samus_y_speed = kSamus_InitJump_Speed_Y[v1];
        }
        if ((equipped_items & 0x2000) != 0)
        {
            if (!SharedCode.Has(HackRule.RunAddsNoSmallSpeed))
                samus_y_subspeed += samus_x_extra_run_subspeed;
            samus_y_speed += (ushort)(samus_x_extra_run_speed >> 1);
        }
        grapple_walljump_timer = 0;
        reached_ceres_elevator_fade_timer = 0;
        samus_y_dir = 1;
    }

    private static readonly ConstTable<ushort> kSamus_InitWallJump_0 = Table<ushort>([4, 0, 2], at: 0x909ED1);
    private static readonly ConstTable<ushort> kSamus_InitWallJump_1 = Table<ushort>([0xa000, 0x4000, 0xa000], at: 0x909ED7);
    private static readonly ConstTable<ushort> kSamus_InitWallJump_2 = Table<ushort>([5, 0, 3], at: 0x909EDD);
    private static readonly ConstTable<ushort> kSamus_InitWallJump_3 = Table<ushort>([0x8000, 0x8000, 0x8000], at: 0x909EE3);
    public static void Samus_InitWallJump()  // 0x909949
    {
        ushort v0 = 0;
        ushort r18 = 0;
        int v1 = 0;
        if ((equipped_items & 0x20) != 0)
            goto LABEL_7;
        r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
            goto end_1;
        if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
        {
            v0 = 2;
            goto LABEL_11;
        }
        LABEL_7:
        v0 = 0;
        goto LABEL_11;
        end_1:
        ;
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - r18))
            goto LABEL_7;
        v0 = 4;
        LABEL_11:
        ;
        v1 = v0 >> 1;
        if ((equipped_items & 0x100) != 0)
        {
            samus_y_subspeed = kSamus_InitWallJump_3[v1];
            samus_y_speed = kSamus_InitWallJump_2[v1];
        }
        else
        {
            samus_y_subspeed = kSamus_InitWallJump_1[v1];
            samus_y_speed = kSamus_InitWallJump_0[v1];
        }
        if ((equipped_items & 0x2000) != 0)
        {
            r18 = (ushort)(samus_x_extra_run_speed >> 1);
            samus_y_subspeed += samus_x_extra_run_subspeed;
            samus_y_speed += (ushort)(samus_x_extra_run_speed >> 1);
        }
        grapple_walljump_timer = 0;
        reached_ceres_elevator_fade_timer = 0;
        samus_y_dir = 1;
    }

    public static void Samus_SetSpeedForKnockback_Y()  // 0x9099D6
    {
        ushort v0;
        if ((equipped_items & 0x20) == 0)
        {
            ushort r18 = Samus_GetBottom_R18();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                {
                    v0 = 4;
                    goto LABEL_11;
                }
            }
            else if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
            {
                v0 = 2;
                goto LABEL_11;
            }
        }
        v0 = 0;
        LABEL_11:
        ;
        int v1 = v0 >> 1;
        samus_y_subspeed = kSamus_SetSpeedForKnockback_Y_Subspeed[v1];
        samus_y_speed = kSamus_SetSpeedForKnockback_Y_Speed[v1];
        grapple_walljump_timer = 0;
        reached_ceres_elevator_fade_timer = 0;
        samus_y_dir = 1;
    }

    private static readonly ConstTable<ushort> kSamus_InitBombJump_Speed = Table<ushort>([2, 0, 0], at: 0x909EF5);
    private static readonly ConstTable<ushort> kSamus_InitBombJump_Subspeed = Table<ushort>([0xc000, 0x1000, 0x1000], at: 0x909EFB);
    public static void Samus_InitBombJump()  // 0x909A2C
    {
        ushort v0;
        if ((equipped_items & 0x20) == 0)
        {
            ushort r18 = Samus_GetBottom_R18();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                {
                    v0 = 4;
                    goto LABEL_11;
                }
            }
            else if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
            {
                v0 = 2;
                goto LABEL_11;
            }
        }
        v0 = 0;
        LABEL_11:
        ;
        int v1 = v0 >> 1;
        samus_y_subspeed = kSamus_InitBombJump_Subspeed[v1];
        samus_y_speed = kSamus_InitBombJump_Speed[v1];
        grapple_walljump_timer = 0;
        reached_ceres_elevator_fade_timer = 0;
        samus_y_dir = 1;
    }

    public static bool IsGreaterThanQuirked(ushort vhi, ushort vlo, ushort cmphi, ushort cmplo)
    {
        if ((short)(vhi - cmphi) >= 0)
            if (vhi != cmphi || (short)(vlo - cmplo) >= 0 && vlo != cmplo)
                return true;
        return false;
    }

    public static int Samus_CalcBaseSpeed_X(ushort k)  // 0x909A7E
    {
        SamusSpeedTableEntry* sste = get_SamusSpeedTableEntry(k);
        if (samus_x_accel_mode != 0)
        {
            int delta = (int)(samus_x_decel_mult != 0 ? (uint)(Mult8x8(samus_x_decel_mult, (byte)sste->decel) >> 8) << 16 | Mult8x8(samus_x_decel_mult, (byte)(sste->decel_sub >> 8)) : (uint)sste->decel << 16 | sste->decel_sub);
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)-delta);
            if ((short)samus_x_base_speed < 0)
            {
                samus_x_base_speed = 0;
                samus_x_base_subspeed = 0;
                samus_x_accel_mode = 0;
            }
        }
        else
        {
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)sste->accel << 16 | sste->accel_sub);
            if (IsGreaterThanQuirked(samus_x_base_speed, samus_x_base_subspeed, sste->max_speed, sste->max_speed_sub))
            {
                samus_x_base_speed = sste->max_speed;
                samus_x_base_subspeed = sste->max_speed_sub;
            }
        }
        return (int)((uint)samus_x_base_speed << 16 | samus_x_base_subspeed);
    }

    public static Pair_Bool_Amt Samus_CalcBaseSpeed_NoDecel_X(ushort k)  // 0x909B1F
    {
        SamusSpeedTableEntry* sste = get_SamusSpeedTableEntry(k);
        bool rv = false;
        if ((samus_x_accel_mode & 1) != 0)
        {
            int delta = (int)(samus_x_decel_mult != 0 ? (uint)(Mult8x8(samus_x_decel_mult, (byte)sste->decel) >> 8) << 16 | Mult8x8(samus_x_decel_mult, (byte)(sste->decel_sub >> 8)) : (uint)sste->decel << 16 | sste->decel_sub);
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)-delta);
            if ((short)samus_x_base_speed < 0)
            {
                samus_x_base_speed = 0;
                samus_x_base_subspeed = 0;
                samus_x_accel_mode = 0;
            }
        }
        else
        {
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)sste->accel << 16 | sste->accel_sub);
            if (IsGreaterThanQuirked(samus_x_base_speed, samus_x_base_subspeed, sste->max_speed, sste->max_speed_sub))
            {
                samus_x_base_speed = sste->max_speed;
                samus_x_base_subspeed = sste->max_speed_sub;
                rv = true;
            }
        }
        return new Pair_Bool_Amt { flag = rv, amt = (int)((uint)samus_x_base_speed << 16 | samus_x_base_subspeed) };
    }

    public static ushort Samus_DetermineSpeedTableEntryPtr_X()  // 0x909BD1
    {
        if ((equipped_items & 0x20) == 0)
        {
            ushort r18 = Samus_GetBottom_R18();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                    samus_x_speed_table_pointer = addr_kSamusSpeedTable_LavaAcid_X;
            }
            else if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
                samus_x_speed_table_pointer = addr_kSamusSpeedTable_Water_X;
        }
        return (ushort)(samus_x_speed_table_pointer + 12 * samus_movement_type);
    }

    public static ushort Samus_DetermineGrappleSwingSpeed_X()  // 0x909C21
    {
        if ((equipped_items & 0x20) != 0)
            return addr_stru_909F31;
        ushort r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) == 0)
        {
            if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
                return addr_stru_909F3D;
            return addr_stru_909F31;
        }
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - r18))
            return addr_stru_909F31;
        return addr_kSamusSpeedTable_Normal_X;
    }

    private static readonly ushort g_word_909EA1 = 0x1c00;
    private static readonly ushort g_word_909EA3 = 0x800;
    private static readonly ushort g_word_909EA5 = 0x900;
    private static readonly ushort g_word_909EA7 = 0;
    private static readonly ushort g_word_909EA9 = 0;
    private static readonly ushort g_word_909EAB = 0;
    public static void Samus_DetermineAccel_Y()  // 0x909C5B
    {
        ushort r18 = 0;
        if ((equipped_items & 0x20) != 0)
            goto LABEL_7;
        r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
            goto end_1;
        if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
        {
            samus_y_subaccel = g_word_909EA3;
            samus_y_accel = g_word_909EA9;
            return;
        }
        LABEL_7:
        samus_y_subaccel = g_word_909EA1;
        samus_y_accel = g_word_909EA7;
        return;
        end_1:
        ;
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - r18))
            goto LABEL_7;
        samus_y_subaccel = g_word_909EA5;
        samus_y_accel = g_word_909EAB;
    }

    public static byte Samus_GrappleWallJumpCheck(int amt)  // 0x909CAC
    {
        enemy_index_to_shake = 0xffff;
        if (samus_pose_x_dir != 4)
        {
            if (samus_pose_x_dir != 8)
                return 0;
            samus_collision_direction = 1;
        }
        else
            samus_collision_direction = 0;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
        if (cres.collision == 0)
        {
            amt = WallJumpBlockCollDetect(cres.amt);
            return (byte)(samus_collision_flag != 0 && (button_config_jump_a & joypad1_newkeys) != 0 ? 1 : 0);
        }
        if ((button_config_jump_a & joypad1_newkeys) == 0)
            return 0;
        enemy_index_to_shake = collision_detection_index;
        return 1;
    }

    public static byte Samus_WallJumpCheck(int amt)  // 0x909D35
    {
        CheckSolidEnemyColl_Result cres = default;
        if (samus_last_different_pose_movement_type != 3 && samus_last_different_pose_movement_type != 20)
            return 0;
        if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack)
        {
            if (!Sign16(samus_anim_frame - 27))
                goto LABEL_22;
            goto LABEL_8;
        }
        if (!Sign16(samus_anim_frame - 11))
            goto end_1;
        LABEL_8:
        if ((joypad1_lastkeys & kButton_Left) == 0)
        {
            if ((joypad1_lastkeys & kButton_Right) == 0)
                return 0;
            samus_collision_direction = 0;
            cres = Samus_CheckSolidEnemyColl(amt);
            amt = cres.amt;
            if (cres.collision == 0)
            {
                amt = WallJumpBlockCollDetect(-amt);
                if (samus_collision_flag == 0)
                    return 0;
            }
        }
        else
        {
            samus_collision_direction = 1;
            cres = Samus_CheckSolidEnemyColl(amt);
            amt = cres.amt;
            if (cres.collision == 0)
            {
                amt = WallJumpBlockCollDetect(amt);
                if (samus_collision_flag == 0)
                    return 0;
            }
        }
        if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack)
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 26;
        }
        else
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 10;
        }
        return 0;
        end_1:
        ;
        LABEL_22:
        enemy_index_to_shake = 0xffff;
        if ((joypad1_lastkeys & kButton_Left) == 0)
            goto else_2;
        samus_collision_direction = 1;
        cres = Samus_CheckSolidEnemyColl(amt);
        amt = cres.amt;
        if (cres.collision == 0)
        {
            amt = WallJumpBlockCollDetect(amt);
            if (samus_collision_flag != 0 && (button_config_jump_a & joypad1_newkeys) != 0)
                goto LABEL_40;
            return 0;
        }
        if ((button_config_jump_a & joypad1_newkeys) == 0)
            return 0;
        goto LABEL_38;
        goto end_2;
        else_2:
        ;
        if ((joypad1_lastkeys & kButton_Right) == 0)
            return 0;
        samus_collision_direction = 0;
        cres = Samus_CheckSolidEnemyColl(amt);
        amt = cres.amt;
        if (cres.collision == 0)
        {
            amt = -amt;
            WallJumpBlockCollDetect(amt);
            if (samus_collision_flag != 0 && (button_config_jump_a & joypad1_newkeys) != 0)
                goto LABEL_40;
            return 0;
        }
        if ((button_config_jump_a & joypad1_newkeys) == 0)
            return 0;
        goto LABEL_38;
        LABEL_40:
        if (Sign16((amt >> 16) - 8))
        {
            input_to_pose_calc = 5;
            return 1;
        }
        return 0;
        LABEL_38:
        if (Sign16((amt >> 16) - 8))
        {
            input_to_pose_calc = 5;
            enemy_index_to_shake = collision_detection_index;
            return 1;
        }
        return 0;
        end_2:
        ;
    }

    public static void Samus_Movement_07_Unused()  // 0x90A32D
    {
        input_to_pose_calc = 0;
    }

    public static void Samus_MovementHandler_Normal()
    {
        if (time_is_frozen_flag == 0)
        {
            kSamusMovementHandlers[Within(samus_movement_type, kSamusMovementHandlers.Length)]();
            Samus_UpdateSpeedEchoPos();
        }
    }

    public static void Samus_Movement_00_Standing()  // 0x90A383
    {
        if (samus_pose != 0 && samus_pose != kPose_9B_FaceF_VariaGravitySuit)
        {
            if ((samus_pose == kPose_01_FaceR_Normal || samus_pose == kPose_02_FaceL_Normal) && (button_config_shoot_x & joypad1_lastkeys) != 0)
            {
                samus_anim_frame_timer = 16;
                samus_anim_frame = 0;
            }
            Samus_Move_NoBaseSpeed_X();
            Samus_Move_NoSpeedCalc_Y();
            Samus_CancelSpeedBoost();
            samus_x_extra_run_speed = 0;
            samus_x_extra_run_subspeed = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_x_accel_mode = 0;
        }
        else
        {
            if (elevator_status != 0)
            {
                samus_collision_direction = 2;
                Samus_MoveDown_NoSolidColl(0x10000);
            }
            input_to_pose_calc = 0;
        }
    }

    private static readonly ConstTable<byte> kSamusFootstepFrame = Table<byte>([0, 0, 1, 0, 0, 0, 0, 1, 0, 0], at: 0x90A424);
    public static void Samus_Movement_01_Running()  // 0x90A3E5
    {
        Samus_HandleMovement_X();
        Samus_Move_NoSpeedCalc_Y();
        if (samus_anim_frame_timer == 1)
            if (kSamusFootstepFrame[samus_anim_frame] != 0)
            {
                Samus_FootstepGraphics();
                if (cinematic_function == 0 && boss_id == 0 && samus_shine_timer == 0 && (speed_boost_counter & 0x400) == 0)
                    QueueSfx3_Max6(6);
            }
    }

    public static void Samus_Movement_02_NormalJumping()  // 0x90A42E
    {
        Samus_JumpingMovement();
    }

    private static readonly ushort kSamusPhys_JumpMinYVelAir = 0x280;
    private static readonly ushort kSamusPhys_JumpMaxYVelAir = 0x500;
    private static readonly ushort kSamusPhys_JumpMinYVelWater = 0x80;
    private static readonly ushort kSamusPhys_JumpMaxYVelWater = 0x500;
    public static void Samus_Movement_03_SpinJumping()  // 0x90A436
    {
        ushort r18 = 0;
        if ((samus_suit_palette_index & 4) == 0)
        {
            ushort r20 = Samus_GetTop_R20();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r20))
                    r18 = 1;
            }
            else if (Sign16(fx_y_pos - r20) && (fx_liquid_options & 4) == 0)
                r18 = 1;
        }
        if (r18 == 0)
        {
            if ((equipped_items & 0x200) != 0)
            {
                if (samus_y_dir != 2)
                    goto LABEL_24;
                if (liquid_physics_type != 0)
                {
                    if ((short)(*(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1) - kSamusPhys_JumpMinYVelWater) < 0 || (short)(*(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1) - kSamusPhys_JumpMaxYVelWater) >= 0)
                        goto LABEL_24;
                }
                else if ((short)(*(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1) - kSamusPhys_JumpMinYVelAir) < 0 || (short)(*(ushort*)((byte*)Ptr(ref samus_y_subspeed) + 1) - kSamusPhys_JumpMaxYVelAir) >= 0)
                    goto LABEL_24;
                UNUSED_word_7E0DFA = (ushort)(UNUSED_word_7E0DFA & 0xFF00 | 1);
                if ((button_config_jump_a & joypad1_newkeys) != 0)
                    Samus_InitJump();
            }
        LABEL_24:
            ;
            if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack)
                samus_contact_damage_index = 3;
            else if (!Sign16(flare_counter - 60))
                samus_contact_damage_index = 4;
        }
        else if (samus_anim_frame_timer == 1 && kSamusFramesForUnderwaterSfx[samus_anim_frame] != 0)
            QueueSfx1_Max6(Code(0x90A4EE, 0x2F));
        Samus_SpinJumpMovement();
    }

    public static void Samus_Movement_04_MorphBallOnGround()  // 0x90A521
    {
        if (samus_x_accel_mode == 0)
        {
            if (!(samus_pose_x_dir == 4))
                goto else_2;
            if (samus_pose == kPose_41_FaceL_Morphball_Ground)
                goto LABEL_6;
            goto end_2;
        else_2:
            ;
            if (!(samus_pose == kPose_1D_FaceR_Morphball_Ground))
                goto end_1;
        LABEL_6:
            Samus_Move_NoBaseSpeed_X();
            if ((Samus_CheckAndMoveY() & 1) == 0)
            {
                Samus_Move_NoSpeedCalc_Y();
                Samus_CancelSpeedBoost();
                samus_x_extra_run_speed = 0;
                samus_x_extra_run_subspeed = 0;
                samus_x_base_speed = 0;
                samus_x_base_subspeed = 0;
                samus_x_accel_mode = 0;
            }
            return;
        end_1:
            ;
        end_2:
            ;
        }
        Samus_HandleMovement_X();
        if ((Samus_CheckAndMoveY() & 1) == 0)
            Samus_Move_NoSpeedCalc_Y();
    }

    public static void Samus_Movement_05_Crouching()  // 0x90A573
    {
        Samus_Move_NoBaseSpeed_X();
        Samus_Move_NoSpeedCalc_Y();
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_x_accel_mode = 0;
    }

    public static void Samus_Movement_06_Falling()  // 0x90A58D
    {
        Samus_FallingMovement();
        if ((samus_pose == kPose_29_FaceR_Fall || samus_pose == kPose_2A_FaceL_Fall || samus_pose == kPose_67_FaceR_Fall_Gun || samus_pose == kPose_68_FaceL_Fall_Gun) && !Sign16(samus_y_speed - 5))
            if (Sign16(samus_anim_frame - 5))
            {
                samus_anim_frame_timer = 8;
                samus_anim_frame = 5;
            }
    }

    public static void Samus_Movement_08_MorphBallFalling()  // 0x90A5CA
    {
        if ((joypad1_lastkeys & (kButton_Left | kButton_Right)) == 0 && samus_x_accel_mode == 0)
        {
            Samus_CancelSpeedBoost();
            samus_x_extra_run_speed = 0;
            samus_x_extra_run_subspeed = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_x_accel_mode = 0;
        }
        if (used_for_ball_bounce_on_landing != 0)
            Samus_MorphedBouncingMovement();
        else
            Samus_MorphedFallingMovement();
    }

    public static void Samus_Movement_09_Unused()  // 0x90A5FB
    {
    }

    public static void Samus_Movement_0A_KnockbackOrCrystalFlashEnding()  // 0x90A5FC
    {
        input_to_pose_calc = 0;
        Samus_Move_NoSpeedCalc_Y();
    }

    public static void Samus_Movement_0B_Unused()  // 0x90A607
    {
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_0C_Unused()  // 0x90A60F
    {
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_0D_Unused()  // 0x90A617
    {
    }

    public static void nullsub_13()
    {
    }

    public static void Samus_Movement_0F_CrouchingEtcTransition()
    {
        if (Sign16(samus_pose - kPose_F1_FaceR_CrouchTrans_AimU))
        {
            if (!Sign16(samus_pose - kPose_DB))
                goto LABEL_6;
            kSamusCrouchingEtcFuncs[Within(samus_pose - 53, kSamusCrouchingEtcFuncs.Length)]();
        }
        Samus_Move_NoBaseSpeed_X();
        if ((Samus_MoveY_Simple_() & 1) == 0)
            Samus_Move_NoSpeedCalc_Y();
        LABEL_6:
        if (input_to_pose_calc == 1025)
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 0;
            used_for_ball_bounce_on_landing = 0;
        }
        input_to_pose_calc = 0;
    }

    public static void SamusCrouchingEtcFunc()  // 0x90A672
    {
        enable_horiz_slope_coll = 3;
        UNUSEDword_7E0AA4 = 0;
    }

    public static void Samus_Movement_0E_TurningAroundOnGround()  // 0x90A67C
    {
        Samus_HandleMovement_X();
        Samus_Move_NoSpeedCalc_Y();
        Samus_CancelSpeedBoost();
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_10_Moonwalking()  // 0x90A694
    {
        Samus_HandleMovement_X();
        Samus_Move_NoSpeedCalc_Y();
    }

    public static void Samus_Movement_11_SpringBallOnGround()  // 0x90A69F
    {
        if (samus_x_accel_mode == 0)
        {
            if (!(samus_pose_x_dir == 4))
                goto else_2;
            if (samus_pose == kPose_7A_FaceL_Springball_Ground)
                goto LABEL_6;
            goto end_2;
        else_2:
            ;
            if (!(samus_pose == kPose_79_FaceR_Springball_Ground))
                goto end_1;
        LABEL_6:
            Samus_Move_NoBaseSpeed_X();
            if ((Samus_CheckAndMoveY() & 1) == 0)
            {
                Samus_Move_NoSpeedCalc_Y();
                Samus_CancelSpeedBoost();
                samus_x_extra_run_speed = 0;
                samus_x_extra_run_subspeed = 0;
                samus_x_base_speed = 0;
                samus_x_base_subspeed = 0;
                samus_x_accel_mode = 0;
            }
            return;
        end_1:
            ;
        end_2:
            ;
        }
        Samus_HandleMovement_X();
        if ((Samus_CheckAndMoveY() & 1) == 0)
            Samus_Move_NoSpeedCalc_Y();
    }

    public static void Samus_Movement_12_SpringBallInAir()  // 0x90A6F1
    {
        if (used_for_ball_bounce_on_landing != 0)
            Samus_MorphedBouncingMovement();
        else
            Samus_JumpingMovement();
    }

    public static void Samus_Movement_13_SpringBallFalling()  // 0x90A703
    {
        if ((joypad1_lastkeys & (kButton_Left | kButton_Right)) == 0 && samus_x_accel_mode == 0)
        {
            Samus_CancelSpeedBoost();
            samus_x_extra_run_speed = 0;
            samus_x_extra_run_subspeed = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_x_accel_mode = 0;
        }
        if (used_for_ball_bounce_on_landing != 0)
            Samus_MorphedBouncingMovement();
        else
            Samus_MorphedFallingMovement();
    }

    public static void Samus_Movement_14_WallJumping()  // 0x90A734
    {
        if (Sign16(samus_anim_frame - 23))
        {
            if (!Sign16(samus_anim_frame - 3) && !Sign16(flare_counter - 60))
                samus_contact_damage_index = 4;
        }
        else
            samus_contact_damage_index = 3;
        Samus_JumpingMovement();
    }

    public static void Samus_Movement_15_RanIntoWall()  // 0x90A75F
    {
        Samus_Move_NoBaseSpeed_X();
        Samus_Move_NoSpeedCalc_Y();
        Samus_CancelSpeedBoost();
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_x_accel_mode = 0;
    }

    public static void Samus_Movement_16_Grappling()  // 0x90A780
    {
        if (input_to_pose_calc != 5)
            input_to_pose_calc = 0;
    }

    public static void Samus_Movement_17_TurningAroundJumping()  // 0x90A790
    {
        Samus_HandleMovement_X();
        if ((Samus_CheckAndMoveY() & 1) == 0)
            Samus_Move_NoSpeedCalc_Y();
        Samus_CancelSpeedBoost();
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_18_TurningAroundFalling()  // 0x90A7AD
    {
        Samus_HandleMovement_X();
        if ((Samus_CheckAndMoveY() & 1) == 0)
            Samus_Move_NoSpeedCalc_Y();
        Samus_CancelSpeedBoost();
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_19_DamageBoost()  // 0x90A7CA
    {
        Samus_JumpingMovement();
    }

    public static void Samus_Movement_1A_GrabbedByDraygon()  // 0x90A7D2
    {
        input_to_pose_calc = 0;
    }

    public static void Samus_Movement_1B_ShinesparkEtc()  // 0x90A7DA
    {
        input_to_pose_calc = 0;
    }

    public static void MarkMapTileAsExplored(ushort r18, ushort r24)  // 0x90A8A6
    {
        byte v0 = (byte)((ushort)(r18 & 0xFF00) >> 8);
        ushort R34 = (ushort)(room_x_coordinate_on_map + v0 & 0x20);
        ushort r20 = (ushort)((room_x_coordinate_on_map + v0 & 0x1F) >> 3);
        ushort R22 = (ushort)(room_y_coordinate_on_map + ((r24 & 0xFF00) >> 8) + 1);
        map_tiles_explored[(ushort)(r20 + 4 * (R34 + R22))] |= kShr0x80[room_x_coordinate_on_map + v0 & 7];
    }

    public static void DisableMinimapAndMarkBossRoomAsExplored()  // 0x90A7E2
    {
        debug_disable_minimap = 1;
        ushort v0 = 0;
        do
        {
            int v1 = v0 >> 1;
            hud_tilemap[v1 + 26] = 11295;
            hud_tilemap[v1 + 58] = 11295;
            hud_tilemap[v1 + 90] = 11295;
            v0 += 2;
        }
        while ((short)(v0 - 10) < 0);
        ushort v2 = 5;
        while (boss_id != g_stru_90A83A[v2].boss_id_)
            if ((--v2 & 0x8000) != 0)
                return;
        for (int i = g_stru_90A83A[v2].ptrs; ; i += 4)
        {
            ushort* v4 = (ushort*)RomPtr(0x90, (ushort)i);
            if ((*v4 & 0x8000) != 0)
                break;
            MarkMapTileAsExplored(v4[0], v4[1]);
        }
    }

    public static void InitializeMiniMapBroken()  // 0x90A8EF
    {
    }

    public static void UpdateMinimap()  // 0x90A91B
    {
        short v4;
        short v10;
        if (debug_disable_minimap != 0 || samus_x_pos >> 4 >= room_width_in_blocks || samus_y_pos >> 4 >= room_height_in_blocks)
            return;
        ushort r46 = 0;
        byte v0 = (byte)((ushort)(samus_x_pos & 0xFF00) >> 8);
        ushort r34 = (ushort)(room_x_coordinate_on_map + v0 & 0x20);
        ushort r18 = (ushort)(room_x_coordinate_on_map + v0 & 0x1F);
        ushort v1 = (ushort)(room_x_coordinate_on_map + v0 & 7);
        ushort r20 = (ushort)((room_x_coordinate_on_map + v0 & 0x1F) >> 3);
        ushort r22 = (ushort)(room_y_coordinate_on_map + ((samus_y_pos & 0xFF00) >> 8) + 1);
        ushort v2 = (ushort)(r20 + 4 * (r34 + r22));
        map_tiles_explored[v2] |= kShr0x80[room_x_coordinate_on_map + v0 & 7];
        ushort r32 = v1;
        ushort r30 = v2;
        ushort v3 = (ushort)(v2 - 4);
        v4 = (short)(v1 - 2);
        if ((short)(v1 - 2) < 0)
        {
            v4 &= 7;
            --v3;
            ++r46;
        }
        ushort R50 = v3;
        int r52 = 2 * v4;
        int v6 = r52 >> 1;
        ushort r24 = (ushort)(kShr0xFc00[v6] & swap16(*(ushort*)&map_tiles_explored[v3]));
        ushort r26 = (ushort)(kShr0xFc00[v6] & swap16(*(ushort*)&map_tiles_explored[v3 + 4]));
        ushort r28 = (ushort)(kShr0xFc00[v6] & swap16(*(ushort*)&map_tiles_explored[v3 + 8]));
        byte* r9 = RomPtr(0x82, kPauseMenuMapData[area_index]);
        byte* r15 = r9;
        r9 += v3;
        ushort r38 = swap16(Word(r9));
        r9 += 4;
        ushort r40 = swap16(Word(r9));
        r9 += 4;
        ushort r42 = swap16(Word(r9));
        if ((R50 & 3) == 3)
        {
            v10 = (short)(r46 != 0 ? r52 >> 1 : r32);
            if (!Sign16(v10 - 6))
            {
                byte R48 = (byte)(r34 != 0 ? R50 - 124 : R50 + 125);
                ushort v0_2 = R48;
                ushort r44 = 0;
                r9 = r15 + R48;
                Lo(ref r44) = map_tiles_explored[R48];
                Hi(ref r44) = *r9;
                if ((byte)r34 == 32)
                {
                    Hi(ref r38) = (byte)(r44 >> 8);
                    Hi(ref r24) = (byte)r44;
                }
                else
                {
                    Lo(ref r38) = (byte)(r44 >> 8);
                    Lo(ref r24) = (byte)r44;
                }
                Lo(ref r44) = map_tiles_explored[v0_2 + 4];
                r9 += 4;
                Hi(ref r44) = *r9;
                if ((byte)r34 == 32)
                {
                    Hi(ref r40) = (byte)(r44 >> 8);
                    Hi(ref r26) = (byte)r44;
                }
                else
                {
                    Lo(ref r40) = (byte)(r44 >> 8);
                    Lo(ref r26) = (byte)r44;
                }
                Lo(ref r44) = map_tiles_explored[v0_2 + 8];
                r9 += 4;
                Hi(ref r44) = *r9;
                if ((byte)r34 == 32)
                {
                    Hi(ref r42) = (byte)(r44 >> 8);
                    Hi(ref r28) = (byte)r44;
                }
                else
                {
                    Lo(ref r42) = (byte)(r44 >> 8);
                    Lo(ref r28) = (byte)r44;
                }
            }
        }
        for (int n = r52 >> 1; n != 0; n--)
        {
            r24 *= 2;
            r38 *= 2;
            r26 *= 2;
            r40 *= 2;
            r28 *= 2;
            r42 *= 2;
        }
        UpdateMinimapInside(r18, r22, r34, r30, r32, r38, r24, r40, r26, r42, r28);
    }

    public static void UpdateMinimapInside(ushort r18, ushort r22, ushort r34, ushort r30, ushort r32, ushort r38, ushort r24, ushort r40, ushort r26, ushort r42, ushort r28)  // 0x90AA43
    {
        ushort v0 = default;
        short v1 = default;
        short v5 = default;
        short v7 = default;
        short v8 = default;
        Lo(ref v0) = (byte)((ushort)(r34 + r22) >> 8);
        Hi(ref v0) = (byte)(r34 + r22);
        ushort t = (ushort)(r18 + (v0 >> 3));
        if (r34 != 0 && Sign16((t & 0x1F) - 2))
            v1 = (short)(t - 1026);
        else
            v1 = (short)(t - 34);
        ushort v2 = (ushort)(2 * v1);
        ushort* r0 = (ushort*)RomPtr(Load24(&kPauseMenuMapTilemaps[area_index]));
        ushort* r3 = r0 + 32;
        ushort* r6 = r0 + 64;
        int n = 5;
        ushort v3 = 0;
        do
        {
            bool v4 = r38 >> 15 != 0;
            r38 *= 2;
            if (!v4 || After(v5 = (short)r0[v2 >> 1], has_area_map == 0))
                v5 = 31;
            int v6 = v3 >> 1;
            hud_tilemap[v6 + 26] = (ushort)(v5 & 0xC3FF | 0x2C00);
            v4 = r24 >> 15 != 0;
            r24 *= 2;
            if (v4)
                hud_tilemap[v6 + 26] = (ushort)(r0[v2 >> 1] & 0xC3FF | 0x2800);
            v4 = r40 >> 15 != 0;
            r40 *= 2;
            if (!v4 || After(v7 = (short)r3[v2 >> 1], has_area_map == 0))
                v7 = 31;
            hud_tilemap[v6 + 58] = (ushort)(v7 & 0xC3FF | 0x2C00);
            v4 = r26 >> 15 != 0;
            r26 *= 2;
            if (v4)
            {
                hud_tilemap[v6 + 58] = (ushort)(r3[v2 >> 1] & 0xC3FF | 0x2800);
                if (n == 3 && (hud_tilemap[v6 + 58] & 0x1FF) == 40)
                    *((byte*)Ptr(ref music_data_index) + r30) |= kShr0x80[r32];
            }
            v4 = r42 >> 15 != 0;
            r42 *= 2;
            if (!v4 || After(v8 = (short)r6[v2 >> 1], has_area_map == 0))
                v8 = 31;
            hud_tilemap[v6 + 90] = (ushort)(v8 & 0xC3FF | 0x2C00);
            v4 = r28 >> 15 != 0;
            r28 *= 2;
            if (v4)
                hud_tilemap[v6 + 90] = (ushort)(r6[v2 >> 1] & 0xC3FF | 0x2800);
            v3 += 2;
            v2 += 2;
            if ((v2 & 0x3F) == 0)
                v2 += 1984;
        }
        while (--n != 0);
        if ((nmi_frame_counter_byte & 8) == 0)
            hud_tilemap[60] |= 0x1C00;
    }

    public static void Samus_HandleCooldown()  // 0x90AC1C
    {
        if (time_is_frozen_flag != 0)
            cooldown_timer = 32;
        else if (cooldown_timer != 0)
            if ((cooldown_timer & 0x8000) != 0 || After(--cooldown_timer, (cooldown_timer & 0x8000) != 0))
                cooldown_timer = 0;
    }

    public static byte Samus_CanFireBeam()  // 0x90AC39
    {
        if (!Sign16(projectile_counter - 5) || (byte)cooldown_timer != 0)
            return 0;
        cooldown_timer = 1;
        ++projectile_counter;
        return 1;
    }

    public static byte Samus_CanFireSuperMissile()  // 0x90AC5A
    {
        if (!(hud_item_index != 2))
            goto end_1;
        if (!Sign16(projectile_counter - Code(0x90AC65, 5)))
            return 0;
        LABEL_3:
        if ((byte)cooldown_timer == 0)
        {
            cooldown_timer = 1;
            ++projectile_counter;
            return 1;
        }
        return 0;
        end_1:
        ;
        if (Sign16(projectile_counter - 4))
            goto LABEL_3;
        return 0;
    }

    public static void UpdateBeamTilesAndPalette()  // 0x90AC8D
    {
        ushort v0 = (ushort)(2 * (equipped_beams & Code(0x90AC96, 0xFFF)));
        ushort v1 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 256;
        v1 += 2;
        gVramWriteEntry(v1)->size = kBeamTilePtrs[v0 >> 1];
        v1 += 2;
        Lo(ref gVramWriteEntry(v1++)->size) = 154;
        gVramWriteEntry(v1)->size = addr_unk_606300;
        vram_write_queue_tail = (ushort)(v1 + 2);
        WriteBeamPalette_Y(v0);
    }

    public static void WriteBeamPalette_A(ushort a)  // 0x90ACC2
    {
        WriteBeamPalette_Y((ushort)(2 * (a & Code(0x90ACC8, 0xFFF))));
    }

    public static void WriteBeamPalette_Y(ushort j)  // 0x90ACCD
    {
        ushort r0 = kBeamPalettePtrs[j >> 1];
        ushort v1 = 0;
        ushort v2 = 0;
        do
        {
            palette_buffer[(v2 >> 1) + 224] = Word(RomPtr(0x90, (ushort)(r0 + v1)));
            v2 += 2;
            v1 += 2;
        }
        while ((short)(v1 - 32) < 0);
    }

    public static void LoadProjectilePalette(ushort a)  // 0x90ACFC
    {
        ushort r0 = kBeamPalettePtrs[a & 0xFFF];
        ushort v1 = 0;
        ushort v2 = 0;
        do
        {
            palette_buffer[(v2 >> 1) + 224] = Word(RomPtr(0x90, (ushort)(r0 + v1)));
            v2 += 2;
            v1 += 2;
        }
        while ((short)(v1 - 32) < 0);
    }

    public static void ResetProjectileData()  // 0x90AD22
    {
        ushort v0 = 0;
        do
        {
            int v1 = v0 >> 1;
            projectile_timers[v1] = 0;
            projectile_x_pos[v1] = 0;
            projectile_y_pos[v1] = 0;
            projectile_dir[v1] = 0;
            projectile_bomb_x_speed[v1] = 0;
            projectile_bomb_y_speed[v1] = 0;
            projectile_x_radius[v1] = 0;
            projectile_y_radius[v1] = 0;
            projectile_type[v1] = 0;
            projectile_damage[v1] = 0;
            projectile_bomb_instruction_ptr[v1] = 0;
            projectile_bomb_instruction_timers[v1] = 0;
            projectile_variables[v1] = 0;
            projectile_spritemap_pointers[v1] = 0;
            projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Empty);
            v0 += 2;
        }
        while ((short)(v0 - 20) < 0);
        bomb_counter = 0;
        cooldown_timer = 0;
        projectile_counter = 0;
        power_bomb_flag = 0;
        if (hud_auto_cancel_flag != 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
        speed_echo_xpos[0] = 0;
        speed_echo_xpos[1] = 0;
        speed_echo_xpos[2] = 0;
        speed_echo_xpos[3] = 0;
        speed_echo_ypos[0] = 0;
        speed_echo_ypos[1] = 0;
        speed_echo_ypos[2] = 0;
        speed_echo_ypos[3] = 0;
        speed_echo_xspeed[0] = 0;
        speed_echo_xspeed[1] = 0;
        speed_echo_xspeed[2] = 0;
        speed_echo_xspeed[3] = 0;
        speed_echoes_index = 0;
        if (samus_special_super_palette_flags != 0)
        {
            samus_special_super_palette_flags = 0;
            Samus_LoadSuitTargetPalette();
        }
        if (hyper_beam_flag != 0)
            SpawnPalfxObject(addr_stru_8DE1F0);
    }

    public static void ClearProjectile(ushort k)  // 0x90ADB7
    {
        int v1 = k >> 1;
        projectile_x_pos[v1] = 0;
        projectile_y_pos[v1] = 0;
        projectile_bomb_x_subpos[v1] = 0;
        projectile_bomb_y_subpos[v1] = 0;
        projectile_dir[v1] = 0;
        projectile_bomb_x_speed[v1] = 0;
        projectile_bomb_y_speed[v1] = 0;
        projectile_x_radius[v1] = 0;
        projectile_y_radius[v1] = 0;
        projectile_type[v1] = 0;
        projectile_damage[v1] = 0;
        projectile_bomb_instruction_ptr[v1] = 0;
        projectile_bomb_instruction_timers[v1] = 0;
        projectile_variables[v1] = 0;
        projectile_spritemap_pointers[v1] = 0;
        projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Empty);
        if ((short)(k - 10) >= 0)
        {
            if ((--bomb_counter & 0x8000) != 0)
                bomb_counter = 0;
        }
        else if ((--projectile_counter & 0x8000) != 0)
            projectile_counter = 0;
    }

    public static void KillProjectile(ushort k)
    {
        int v1 = k >> 1;
        if ((projectile_type[v1] & 0xF00) != 0)
        {
            if (!Sign16(((byte)(projectile_type[v1] >> 8) & 0xF) - 3))
            {
                ClearProjectile(k);
                return;
            }
        }
        else
            kKillProjectileFuncs[projectile_dir[v1] & 0xF](k);
        KillProjectileInner(k);
        projectile_bomb_pre_instructions[k >> 1] = Low(Fn.ProjPreInstr_Empty);
    }

    public static void KillProjectileFunc_0(ushort j)  // 0x90AE4E
    {
        projectile_y_pos[j >> 1] -= projectile_y_radius[j >> 1];
    }

    public static void KillProjectileFunc_1(ushort j)  // 0x90AE59
    {
        int v1 = j >> 1;
        projectile_x_pos[v1] += projectile_x_radius[v1];
        projectile_y_pos[v1] -= projectile_y_radius[v1];
    }

    public static void KillProjectileFunc_2(ushort j)  // 0x90AE6E
    {
        projectile_x_pos[j >> 1] += projectile_x_radius[j >> 1];
    }

    public static void KillProjectileFunc_3(ushort j)  // 0x90AE79
    {
        int v1 = j >> 1;
        projectile_x_pos[v1] += projectile_x_radius[v1];
        projectile_y_pos[v1] += projectile_y_radius[v1];
    }

    public static void KillProjectileFunc_4(ushort j)  // 0x90AE8E
    {
        projectile_y_pos[j >> 1] += projectile_y_radius[j >> 1];
    }

    public static void KillProjectileFunc_6(ushort j)  // 0x90AE99
    {
        int v1 = j >> 1;
        projectile_x_pos[v1] -= projectile_x_radius[v1];
        projectile_y_pos[v1] += projectile_y_radius[v1];
    }

    public static void KillProjectileFunc_7(ushort j)  // 0x90AEAE
    {
        projectile_x_pos[j >> 1] -= projectile_x_radius[j >> 1];
    }

    public static void KillProjectileFunc_8(ushort j)  // 0x90AEB9
    {
        int v1 = j >> 1;
        projectile_x_pos[v1] -= projectile_x_radius[v1];
        projectile_y_pos[v1] -= projectile_y_radius[v1];
    }

    public static void CallProjPreInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.ProjPreInstr_Empty: return;
            case Fn.ProjPreInstr_Beam_NoWaveBeam: ProjPreInstr_Beam_NoWaveBeam(k); return;
            case Fn.ProjPreInstr_Dir0459: ProjPreInstr_Dir0459(k); return;
            case Fn.ProjPreInstr_Dir1368: ProjPreInstr_Dir1368(k); return;
            case Fn.ProjPreInstr_Dir27: ProjPreInstr_Dir27(k); return;
            case Fn.ProjPreInstr_Missile: ProjPreInstr_Missile(k); return;
            case Fn.ProjPreInstr_Missile_Func0459: ProjPreInstr_Missile_Func0459(k); return;
            case Fn.ProjPreInstr_Missile_Func1368: ProjPreInstr_Missile_Func1368(k); return;
            case Fn.ProjPreInstr_Missile_Func27: ProjPreInstr_Missile_Func27(k); return;
            case Fn.ProjPreInstr_SuperMissile: ProjPreInstr_SuperMissile(k); return;
            case Fn.ProjPreInstr_SuperMissile_Func0459: ProjPreInstr_SuperMissile_Func0459(k); return;
            case Fn.ProjPreInstr_SuperMissile_Func1368: ProjPreInstr_SuperMissile_Func1368(k); return;
            case Fn.ProjPreInstr_SuperMissile_Func27: ProjPreInstr_SuperMissile_Func27(k); return;
            case Fn.ProjPreInstr_Func1: ProjPreInstr_Func1(k); return;
            case Fn.ProjPreInstr_Bomb: ProjPreInstr_Bomb(k); return;
            case Fn.ProjPreInstr_PowerBomb: ProjPreInstr_PowerBomb(k); return;
            case Fn.ProjPreInstr_WavePlasmaEtc: ProjPreInstr_WavePlasmaEtc(k); return;
            case Fn.ProjPreInstr_BeamOrIceWave: ProjPreInstr_BeamOrIceWave(k); return;
            case Fn.ProjPreInstr_Wave_Shared: ProjPreInstr_Wave_Shared(k); return;
            case Fn.ProjPreInstr_WavePlasmaEtc_0459: ProjPreInstr_WavePlasmaEtc_0459(k); return;
            case Fn.ProjPreInstr_WavePlasmaEtc_1368: ProjPreInstr_WavePlasmaEtc_1368(k); return;
            case Fn.ProjPreInstr_WavePlasmaEtc_27: ProjPreInstr_WavePlasmaEtc_27(k); return;
            case Fn.ProjPreInstr_HyperBeam: ProjPreInstr_HyperBeam(k); return;
            case Fn.ProjPreInstr_IceSba: ProjPreInstr_IceSba(k); return;
            case Fn.ProjPreInstr_IceSba2: ProjPreInstr_IceSba2(k); return;
            case Fn.ProjPreInstr_SpeedEcho: ProjPreInstr_SpeedEcho(k); return;
            case Fn.ProjPreInstr_PlasmaSba: ProjPreInstr_PlasmaSba(k); return;
            case Fn.ProjPreInstr_PlasmaSbaFunc_0: ProjPreInstr_PlasmaSbaFunc_0(k); return;
            case Fn.ProjPreInstr_PlasmaSbaFunc_1: ProjPreInstr_PlasmaSbaFunc_1(k); return;
            case Fn.ProjPreInstr_PlasmaSbaFunc_2: ProjPreInstr_PlasmaSbaFunc_2(k); return;
            case Fn.ProjPreInstr_SpreadBomb: ProjPreInstr_SpreadBomb(k); return;
            case Fn.ProjPreInstr_WaveSba: ProjPreInstr_WaveSba(k); return;
            case Fn.ProjPreInstr_SpazerSba: ProjPreInstr_SpazerSba(k); return;
            case Fn.ProjPreInstr_EndOfSpazerSba: ProjPreInstr_EndOfSpazerSba(k); return;
            case Fn.ProjPreInstr_UnknownProj8027: ProjPreInstr_UnknownProj8027(k); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleProjectile()  // 0x90AECE
    {
        projectile_index = 18;
        for (int i = 18; i >= 0; projectile_index = (ushort)i)
        {
            int v1 = i >> 1;
            if (projectile_bomb_instruction_ptr[v1] != 0)
            {
                CallProjPreInstr((uint)(projectile_bomb_pre_instructions[v1] | 0x900000), (ushort)i);
                RunProjectileInstructions();
                i = projectile_index;
            }
            i -= 2;
        }
    }

    public static void ProjPreInstr_Beam_NoWaveBeam(ushort k)
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            ClearProjectile(k);
        else
        {
            if (projectile_timers[v1]-- == 1)
            {
                projectile_timers[v1] = 4;
                SpawnProjectileTrail(k);
                k = projectile_index;
            }
            int v3 = k >> 1;
            ushort v4 = (ushort)(2 * (projectile_dir[v3] & 0xF));
            int v5 = v4 >> 1;
            projectile_bomb_x_speed[v3] += (ushort)kDirToVelMult16_X[v5];
            projectile_bomb_y_speed[v3] += (ushort)kDirToVelMult16_Y[v5];
            kProjPreInstr_Beam_Funcs[Within(v5, kProjPreInstr_Beam_Funcs.Length)](v4);
            DeleteProjectileIfFarOffScreen();
        }
    }

    public static void ProjPreInstr_Dir0459(ushort k)  // 0x90AF4A
    {
        BlockCollNoWaveBeamVert(projectile_index);
    }

    public static void ProjPreInstr_Dir1368(ushort k)  // 0x90AF52
    {
        ushort v1 = projectile_index;
        if ((BlockCollNoWaveBeamHoriz(projectile_index) & 1) == 0)
            BlockCollNoWaveBeamVert(v1);
    }

    public static void ProjPreInstr_Dir27(ushort k)  // 0x90AF60
    {
        BlockCollNoWaveBeamHoriz(projectile_index);
    }

    public static void ProjPreInstr_Missile(ushort k)
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            ClearProjectile(k);
        else
        {
            if (projectile_timers[v1]-- == 1)
            {
                projectile_timers[v1] = 4;
                SpawnProjectileTrail(k);
                k = projectile_index;
            }
            int v3 = k >> 1;
            ushort v4 = (ushort)(2 * (projectile_dir[v3] & 0xF));
            int v5 = v4 >> 1;
            projectile_bomb_x_speed[v3] += (ushort)kDirToVelMult16_X[v5];
            projectile_bomb_y_speed[v3] += (ushort)kDirToVelMult16_Y[v5];
            Missile_Func1(k);
            kProjPreInstr_Missile_Funcs[Within(v4 >> 1, kProjPreInstr_Missile_Funcs.Length)](v4);
            DeleteProjectileIfFarOffScreen();
        }
    }

    public static void ProjPreInstr_Missile_Func0459(ushort k)  // 0x90AFC7
    {
        BlockCollMissileVert(projectile_index);
    }

    public static void ProjPreInstr_Missile_Func1368(ushort k)  // 0x90AFCF
    {
        ushort v1 = projectile_index;
        if (BlockCollMissileHoriz(projectile_index) == 0)
            BlockCollMissileVert(v1);
    }

    public static void ProjPreInstr_Missile_Func27(ushort k)  // 0x90AFDD
    {
        BlockCollMissileHoriz(projectile_index);
    }

    public static void ProjPreInstr_SuperMissile(ushort k)
    {
        short v3 = 0;
        int v1 = 0;
        int i = 0;
        v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) == 0)
            goto end_1;
        ClearProjectile(k);
        LABEL_7:
        for (i = 8; i >= 0; i -= 2)
            if ((projectile_type[i >> 1] & 0xFFF) == 512)
                ClearProjectile((ushort)i);
        return;
        end_1:
        ;
        if (projectile_timers[v1]-- == 1)
        {
            projectile_timers[v1] = 2;
            SpawnProjectileTrail(k);
            k = projectile_index;
        }
        v3 = (short)(projectile_dir[k >> 1] & 0xF);
        Missile_Func1(k);
        kProjPreInstr_SuperMissile_Funcs[Within(v3, kProjPreInstr_SuperMissile_Funcs.Length)]((ushort)v3);
        if ((DeleteProjectileIfFarOffScreen() & 1) != 0)
            goto LABEL_7;
    }

    public static void ProjPreInstr_SuperMissile_Func0459(ushort k)  // 0x90B047
    {
        BlockCollMissileVert(projectile_index);
        SuperMissileBlockCollDetect_Y();
    }

    public static void ProjPreInstr_SuperMissile_Func1368(ushort k)  // 0x90B052
    {
        ushort v1 = projectile_index;
        if (BlockCollMissileHoriz(projectile_index) != 0)
            SuperMissileBlockCollDetect_X();
        else
        {
            SuperMissileBlockCollDetect_X();
            BlockCollMissileVert(v1);
            SuperMissileBlockCollDetect_Y();
        }
    }

    public static void ProjPreInstr_SuperMissile_Func27(ushort k)  // 0x90B06A
    {
        BlockCollMissileHoriz(projectile_index);
        SuperMissileBlockCollDetect_X();
    }

    public static void ProjPreInstr_Func1(ushort k)  // 0x90B075
    {
        if ((projectile_dir[k >> 1] & 0xF0) != 0)
        {
            ClearProjectile(k);
            for (int i = 8; i >= 0; i -= 2)
                if ((projectile_type[i >> 1] & 0xFFF) == 512)
                    ClearProjectile((ushort)i);
        }
    }

    public static void ProjPreInstr_Bomb(ushort k)  // 0x90B099
    {
        if ((projectile_dir[k >> 1] & 0xF0) != 0)
            ClearProjectile(k);
        else
        {
            Bomb_Func2();
            BombOrPowerBomb_Func1(k);
        }
    }

    public static void ProjPreInstr_PowerBomb(ushort k)  // 0x90B0AE
    {
        if ((projectile_dir[k >> 1] & 0xF0) != 0)
            ClearProjectile(k);
        else
        {
            PowerBomb_Func3();
            BombOrPowerBomb_Func1(k);
        }
    }

    public static void ProjPreInstr_WavePlasmaEtc(ushort k)  // 0x90B0C3
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            ClearProjectile(k);
        else if (projectile_timers[v1]-- == 1)
        {
            projectile_timers[v1] = 4;
            SpawnProjectileTrail(k);
            ProjPreInstr_Wave_Shared(projectile_index);
        }
        else
            ProjPreInstr_Wave_Shared(k);
    }

    public static void ProjPreInstr_BeamOrIceWave(ushort k)  // 0x90B0E4
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            ClearProjectile(k);
        else if (projectile_timers[v1]-- == 1)
        {
            projectile_timers[v1] = 3;
            SpawnProjectileTrail(k);
            ProjPreInstr_Wave_Shared(projectile_index);
        }
        else
            ProjPreInstr_Wave_Shared(k);
    }

    public static void ProjPreInstr_Wave_Shared(ushort k)
    {
        int v1 = k >> 1;
        ushort v2 = (ushort)(2 * (projectile_dir[v1] & 0xF));
        int v3 = v2 >> 1;
        projectile_bomb_x_speed[v1] += (ushort)kDirToVelMult16_X[v3];
        projectile_bomb_y_speed[v1] += (ushort)kDirToVelMult16_Y[v3];
        kProjPreInstr_WavePlasmaEtcFuncs[Within(v3, kProjPreInstr_WavePlasmaEtcFuncs.Length)](v2);
        DeleteProjectileIfFarOffScreen();
    }

    public static void ProjPreInstr_WavePlasmaEtc_0459(ushort k)  // 0x90B13B
    {
        BlockCollWaveBeamVert(projectile_index);
    }

    public static void ProjPreInstr_WavePlasmaEtc_1368(ushort k)  // 0x90B143
    {
        ushort v1 = projectile_index;
        if ((BlockCollWaveBeamHoriz(projectile_index) & 1) == 0)
            BlockCollWaveBeamVert(v1);
    }

    public static void ProjPreInstr_WavePlasmaEtc_27(ushort k)  // 0x90B151
    {
        BlockCollWaveBeamHoriz(projectile_index);
    }

    public static void ProjPreInstr_HyperBeam(ushort k)  // 0x90B159
    {
        if ((projectile_dir[k >> 1] & 0xF0) != 0)
            ClearProjectile(k);
        else
            ProjPreInstr_Wave_Shared(k);
    }

    public static byte DeleteProjectileIfFarOffScreen()  // 0x90B16A
    {
        short v0;
        short v2;
        v0 = (short)(projectile_x_pos[projectile_index >> 1] - layer1_x_pos);
        if (!Sign16(v0 + 64 + View.ReachLeft))
            if (Sign16(v0 - 320 - View.ReachRight))
            {
                v2 = (short)(projectile_y_pos[projectile_index >> 1] - layer1_y_pos);
                if (!Sign16(v2 + 64))
                    if (Sign16(v2 - 320))
                        return 0;
            }
        ClearProjectile(projectile_index);
        return 1;
    }

    public static void SetInitialProjectileSpeed(ushort r20)
    {
        int v0 = r20 >> 1;
        ushort v1 = (ushort)(4 * (projectile_type[v0] & 0xF));
        ushort v2 = (ushort)(2 * (projectile_dir[v0] & 0xF));
        ushort r22;
        if (v2 == 0 || v2 == 4 || v2 == 8 || v2 == 10 || v2 == 14 || v2 == 18)
            r22 = kInitializeProjectileSpeed_XY_Diag[v1 >> 1];
        else
        {
            if (v2 != 2 && v2 != 6 && v2 != 12 && v2 != 16)
                Unreachable();
            r22 = kInitializeProjectileSpeed_XY_Diag[(v1 >> 1) + 1];
        }
        InitializeProjectileSpeed(r20, r22);
    }

    public static void InitializeProjectileSpeedOfType(ushort r20)  // 0x90B1DD
    {
        InitializeProjectileSpeed(r20, 0);
    }

    public static void InitializeProjectileSpeed(ushort k, ushort r22)  // 0x90B1F3
    {
        ushort r18;
        int kh = k >> 1;
        projectile_bomb_x_subpos[kh] = 0;
        projectile_bomb_y_subpos[kh] = 0;
        switch (2 * (projectile_dir[kh] & 0xF))
        {
            case 0:
            case 18:
                if ((byte)projectile_init_speed_samus_moved_up != 0)
                    r18 = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_right_fract) + 1) >> 2 | 0xC000);
                else
                    r18 = 0;
                projectile_bomb_y_speed[kh] = (ushort)(r18 - r22);
                projectile_bomb_x_speed[kh] = 0;
                break;
            case 2:
                if ((byte)projectile_init_speed_samus_moved_up != 0)
                    r18 = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_right_fract) + 1) >> 2 | 0xC000);
                else
                    r18 = 0;
                projectile_bomb_y_speed[kh] = (ushort)(r18 - r22);
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_left_fract) + 1) + r22);
                break;
            case 4:
                projectile_bomb_y_speed[kh] = 0;
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_left_fract) + 1) + r22);
                break;
            case 6:
                projectile_bomb_y_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_up_fract) + 1) + r22);
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_left_fract) + 1) + r22);
                break;
            case 8:
            case 10:
                projectile_bomb_y_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_up_fract) + 1) + r22);
                projectile_bomb_x_speed[kh] = 0;
                break;
            case 12:
                projectile_bomb_y_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_up_fract) + 1) + r22);
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref absolute_moved_last_frame_y_fract) + 1) - r22);
                break;
            case 14:
                projectile_bomb_y_speed[kh] = 0;
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref absolute_moved_last_frame_y_fract) + 1) - r22);
                break;
            case 16:
                if ((byte)projectile_init_speed_samus_moved_up != 0)
                    r18 = (ushort)(*(ushort*)((byte*)Ptr(ref projectile_init_speed_samus_moved_right_fract) + 1) >> 2 | 0xC000);
                else
                    r18 = 0;
                projectile_bomb_y_speed[kh] = (ushort)(r18 - r22);
                projectile_bomb_x_speed[kh] = (ushort)(*(ushort*)((byte*)Ptr(ref absolute_moved_last_frame_y_fract) + 1) - r22);
                break;
            default: Unreachable(); break;
        }
    }

    private static readonly ushort word_90C301 = 0x100;
    public static void Missile_Func1(ushort k)  // 0x90B2F6
    {
        ushort v3;
        int v1 = k >> 1;
        if ((projectile_variables[v1] & 0xFF00) != 0)
        {
            if ((projectile_type[v1] & 0x200) != 0)
                v3 = addr_kSuperMissileAccelerations2;
            else
                v3 = addr_kSuperMissileAccelerations;
            byte* v4 = RomPtr(0x90, (ushort)(v3 + 4 * (projectile_dir[v1] & 0xF)));
            projectile_bomb_x_speed[v1] += Word(v4);
            projectile_bomb_y_speed[v1] += Word(v4 + 2);
        }
        else
        {
            ushort v2 = (ushort)(word_90C301 + projectile_variables[v1]);
            projectile_variables[v1] = v2;
            if ((v2 & 0xFF00) != 0)
            {
                InitializeProjectileSpeed(k, projectile_variables[v1]);
                if ((projectile_type[v1] & 0x200) != 0)
                    Missile_Func2();
            }
        }
    }

    public static void SuperMissileBlockCollDetect_Y()  // 0x90B366
    {
        int v0 = projectile_index >> 1;
        if ((projectile_type[v0] & 0xF00) == 512 || (projectile_type[v0] & 0xF00) == 2048)
        {
            byte v5 = (byte)projectile_variables[v0];
            if (*((byte*)projectile_variables + projectile_index + 1) != 0)
            {
                ushort v1 = (ushort)(abs16(projectile_bomb_y_speed[v0]) & 0xFF00);
                if (Sign16(v1 - 2816))
                {
                    int v4 = projectile_index >> 1;
                    if ((projectile_type[v4] & 0xF00) != 2048)
                    {
                        projectile_y_pos[v5 >> 1] = projectile_y_pos[v4];
                        return;
                    }
                }
                else
                {
                    ushort r18 = (ushort)((v1 >> 8) - 10);
                    if ((projectile_bomb_y_speed[v0] & 0x8000) == 0)
                    {
                        ushort v6 = projectile_index;
                        projectile_y_pos[v5 >> 1] = (ushort)(projectile_y_pos[v0] - r18);
                        projectile_index = v5;
                        BlockCollMissileVert(v5);
                        projectile_index = v6;
                        if ((projectile_type[v6 >> 1] & 0xF00) == 2048)
                            ClearProjectile(v5);
                        return;
                    }
                    ushort v7 = projectile_index;
                    projectile_y_pos[v5 >> 1] = (ushort)(r18 + projectile_y_pos[projectile_index >> 1]);
                    projectile_index = v5;
                    BlockCollMissileVert(v5);
                    projectile_index = v7;
                    if ((projectile_type[v7 >> 1] & 0xF00) != 2048)
                        return;
                }
                ClearProjectile(v5);
            }
        }
    }

    public static void SuperMissileBlockCollDetect_X()  // 0x90B406
    {
        int v0 = projectile_index >> 1;
        if ((projectile_type[v0] & 0xF00) == 512 || (projectile_type[v0] & 0xF00) == 2048)
        {
            byte v5 = (byte)projectile_variables[v0];
            if (*((byte*)projectile_variables + projectile_index + 1) != 0)
            {
                ushort v1 = (ushort)(abs16(projectile_bomb_x_speed[v0]) & 0xFF00);
                if (Sign16(v1 - 2816))
                {
                    int v4 = projectile_index >> 1;
                    if ((projectile_type[v4] & 0xF00) != 2048)
                    {
                        projectile_x_pos[v5 >> 1] = projectile_x_pos[v4];
                        return;
                    }
                }
                else
                {
                    ushort r18 = (ushort)((v1 >> 8) - 10);
                    if ((projectile_bomb_x_speed[v0] & 0x8000) == 0)
                    {
                        ushort v6 = projectile_index;
                        projectile_x_pos[v5 >> 1] = (ushort)(projectile_x_pos[v0] - r18);
                        projectile_index = v5;
                        BlockCollMissileHoriz(v5);
                        projectile_index = v6;
                        if ((projectile_type[v6 >> 1] & 0xF00) == 2048)
                            ClearProjectile(v5);
                        return;
                    }
                    ushort v7 = projectile_index;
                    projectile_x_pos[v5 >> 1] = (ushort)(r18 + projectile_x_pos[projectile_index >> 1]);
                    projectile_index = v5;
                    BlockCollMissileHoriz(v5);
                    projectile_index = v7;
                    if ((projectile_type[v7 >> 1] & 0xF00) != 2048)
                        return;
                }
                ClearProjectile(v5);
            }
        }
    }

    public static void ProjInstr_MoveLeftProjectileTrailDown(ushort j)  // 0x90B525
    {
        ++projectiletrail_left_y_pos[j >> 1];
    }

    public static void ProjInstr_MoveRightProjectileTrailDown(ushort j)  // 0x90B587
    {
        ++projectiletrail_right_y_pos[j >> 1];
    }

    public static void ProjInstr_MoveLeftProjectileTrailUp(ushort j)  // 0x90B5B3
    {
        --projectiletrail_left_y_pos[j >> 1];
    }

    public static void SpawnProjectileTrail(ushort k)  // 0x90B657
    {
        short v2;
        ushort v1 = projectile_type[k >> 1];
        if ((v1 & 0xF00) != 0)
        {
            ushort v3 = (ushort)((byte)(v1 >> 8) & 0xF);
            if (v3 >= 3)
                return;
            v2 = (short)(v3 + 31);
        }
        else
            v2 = (short)(projectile_type[k >> 1] & 0x3F);
        ushort v4 = 34;
        while (projectiletrail_left_instr_timer[v4 >> 1] != 0)
        {
            v4 -= 2;
            if ((v4 & 0x8000) != 0)
                return;
        }
        int v5 = v4 >> 1;
        projectiletrail_left_instr_timer[v5] = 1;
        projectiletrail_right_instr_timer[v5] = 1;
        int v6 = v2;
        projectiletrail_left_instr_list_ptr[v5] = off_90B5BB[v6];
        projectiletrail_right_instr_list_ptr[v5] = off_90B609[v6];
        ProjectileTrail_Func5(projectile_index, v4);
    }

    public static void CallProjInstr(uint ea, ushort j)
    {
        switch (ea)
        {
            case Fn.ProjInstr_MoveLeftProjectileTrailDown: ProjInstr_MoveLeftProjectileTrailDown(j); return;
            case Fn.ProjInstr_MoveRightProjectileTrailDown: ProjInstr_MoveRightProjectileTrailDown(j); return;
            case Fn.ProjInstr_MoveLeftProjectileTrailUp: ProjInstr_MoveLeftProjectileTrailUp(j); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleProjectileTrails()  // 0x90B6A9
    {
        int i = 0;
        short v10 = 0;
        OamEnt* v11 = null;
        short v12 = 0;
        ushort j = 0;
        short v22 = 0;
        OamEnt* v23 = null;
        short v24 = 0;
        ushort k = 0;
        short v28 = 0;
        OamEnt* v29 = null;
        short v30 = 0;
        short v33 = 0;
        OamEnt* v34 = null;
        short v35 = 0;
        ushort v6 = 0;
        ushort v18 = 0;
        int v7 = 0;
        ushort v0 = 0;
        ushort v2 = 0;
        int v1 = 0;
        ushort v3 = 0;
        ushort* v5 = null;
        int v13 = 0;
        ushort v14 = 0;
        ushort v15 = 0;
        ushort* v17 = null;
        int v19 = 0;
        ushort v20 = 0;
        int v21 = 0;
        ushort v8 = 0;
        int v9 = 0;
        ushort v26 = 0;
        int v27 = 0;
        ushort v31 = 0;
        int v32 = 0;
        if (time_is_frozen_flag == 0)
        {
            v0 = 34;
        next_2:
            ;
            v1 = v0 >> 1;
            v2 = projectiletrail_left_instr_timer[v1];
            if (v2 != 0)
            {
                v3 = (ushort)(v2 - 1);
                projectiletrail_left_instr_timer[v1] = v3;
                if (v3 != 0)
                    goto LABEL_10;
                for (i = projectiletrail_left_instr_list_ptr[v1]; ; i += 2)
                {
                    v5 = (ushort*)RomPtr(0x90, (ushort)i);
                    v6 = *v5;
                    if ((*v5 & 0x8000) == 0)
                        break;
                    CallProjInstr((uint)(v6 | 0x900000), v0);
                }
                v7 = v0 >> 1;
                projectiletrail_left_instr_timer[v7] = v6;
                if (v6 != 0)
                    goto end_2;
            }
        LABEL_14:
            ;
            v13 = v0 >> 1;
            v14 = projectiletrail_right_instr_timer[v13];
            if (v14 != 0)
            {
                v15 = (ushort)(v14 - 1);
                projectiletrail_right_instr_timer[v13] = v15;
                if (v15 != 0)
                    goto LABEL_21;
                for (j = projectiletrail_right_instr_list_ptr[v13]; ; j += 2)
                {
                    v17 = (ushort*)RomPtr(0x90, j);
                    v18 = *v17;
                    if ((*v17 & 0x8000) == 0)
                        break;
                    CallProjInstr((uint)(v18 | 0x900000), v0);
                }
                v19 = v0 >> 1;
                projectiletrail_right_instr_timer[v19] = v18;
                if (v18 == 0)
                    goto end_1;
                projectiletrail_right_tile_and_attribs[v19] = *((ushort*)RomPtr(0x90, j) + 1);
                projectiletrail_right_instr_list_ptr[v19] = (ushort)(j + 4);
            LABEL_21:
                ;
                v20 = oam_next_ptr;
                if ((short)(oam_next_ptr - 512) < 0)
                {
                    v21 = v0 >> 1;
                    v22 = (short)(projectiletrail_right_x_pos[v21] - layer1_x_pos);
                    if (View.Shows(v22))
                    {
                        v23 = gOamEnt(oam_next_ptr);
                        *(ushort*)&v23->xcoord = (ushort)v22;
                        View.Sprite(v23, v22);
                        v24 = (short)(projectiletrail_right_y_pos[v21] - layer1_y_pos);
                        if ((v24 & 0xFF00) == 0)
                        {
                            *(ushort*)&v23->ycoord = (ushort)v24;
                            *(ushort*)&v23->charnum = projectiletrail_right_tile_and_attribs[v21];
                            oam_next_ptr = (ushort)(v20 + 4);
                        }
                    }
                }
            end_1:
                ;
            }
            v0 -= 2;
            if ((v0 & 0x8000) != 0)
                return;
            goto next_2;
        end_2:
            ;
            projectiletrail_left_tile_and_attribs[v7] = *((ushort*)RomPtr(0x90, (ushort)i) + 1);
            projectiletrail_left_instr_list_ptr[v7] = (ushort)(i + 4);
        LABEL_10:
            ;
            v8 = oam_next_ptr;
            if ((short)(oam_next_ptr - 512) < 0)
            {
                v9 = v0 >> 1;
                v10 = (short)(projectiletrail_left_x_pos[v9] - layer1_x_pos);
                if (View.Shows(v10))
                {
                    v11 = gOamEnt(oam_next_ptr);
                    *(ushort*)&v11->xcoord = (ushort)v10;
                    View.Sprite(v11, v10);
                    v12 = (short)(projectiletrail_left_y_pos[v9] - layer1_y_pos);
                    if ((v12 & 0xFF00) == 0)
                    {
                        *(ushort*)&v11->ycoord = (ushort)v12;
                        *(ushort*)&v11->charnum = projectiletrail_left_tile_and_attribs[v9];
                        oam_next_ptr = (ushort)(v8 + 4);
                    }
                }
            }
            goto LABEL_14;
        }
        for (k = 34; (k & 0x8000) == 0; k -= 2)
        {
            v26 = oam_next_ptr;
            if ((short)(oam_next_ptr - 512) < 0)
            {
                v27 = k >> 1;
                if (projectiletrail_left_instr_timer[v27] != 0)
                {
                    v28 = (short)(projectiletrail_left_x_pos[v27] - layer1_x_pos);
                    if (View.Shows(v28))
                    {
                        v29 = gOamEnt(oam_next_ptr);
                        *(ushort*)&v29->xcoord = (ushort)v28;
                        View.Sprite(v29, v28);
                        v30 = (short)(projectiletrail_left_y_pos[v27] - layer1_y_pos);
                        if ((v30 & 0xFF00) == 0)
                        {
                            *(ushort*)&v29->ycoord = (ushort)v30;
                            *(ushort*)&v29->charnum = projectiletrail_left_tile_and_attribs[v27];
                            oam_next_ptr = (ushort)(v26 + 4);
                        }
                    }
                }
            }
            v31 = oam_next_ptr;
            if ((short)(oam_next_ptr - 512) < 0)
            {
                v32 = k >> 1;
                if (projectiletrail_right_instr_timer[v32] != 0)
                {
                    v33 = (short)(projectiletrail_right_x_pos[v32] - layer1_x_pos);
                    if (View.Shows(v33))
                    {
                        v34 = gOamEnt(oam_next_ptr);
                        *(ushort*)&v34->xcoord = (ushort)v33;
                        View.Sprite(v34, v33);
                        v35 = (short)(projectiletrail_right_y_pos[v32] - layer1_y_pos);
                        if ((v35 & 0xFF00) == 0)
                        {
                            *(ushort*)&v34->ycoord = (ushort)v35;
                            *(ushort*)&v34->charnum = projectiletrail_right_tile_and_attribs[v32];
                            oam_next_ptr = (ushort)(v31 + 4);
                        }
                    }
                }
            }
        }
    }

    public static void HudSelectionHandler_NothingOrPowerBombs()  // 0x90B80D
    {
        prev_beam_charge_counter = flare_counter;
        if (hyper_beam_flag != 0 || (equipped_beams & 0x1000) == 0)
        {
            if ((button_config_shoot_x & joypad1_lastkeys) != 0)
                FireUnchargedBeam();
            return;
        }
        if (new_projectile_direction_changed_pose == 0)
            goto end_2;
        if (!Sign16(flare_counter - 60))
            goto end_1;
        LABEL_14:
        flare_counter = 0;
        ClearFlareAnimationState();
        FireUnchargedBeam();
        return;
        end_1:
        ;
        LABEL_15:
        flare_counter = 0;
        ClearFlareAnimationState();
        FireChargedBeam();
        return;
        end_2:
        ;
        if ((button_config_shoot_x & joypad1_lastkeys) == 0)
        {
            if (flare_counter == 0)
                return;
            if (Sign16(flare_counter - Code(0x90B85F, 60)))
                goto LABEL_14;
            goto LABEL_15;
        }
        if (Sign16(flare_counter - Code(0x90B846, 120)))
        {
            if (++flare_counter == 1)
            {
                ClearFlareAnimationState();
                FireUnchargedBeam();
            }
        }
        else if ((FireSba() & 1) != 0)
        {
            flare_counter = 0;
            ClearFlareAnimationState();
            Samus_LoadSuitPalette();
        }
    }

    public static void FireUnchargedBeam()
    {
        sbyte v3 = 0;
        ushort v0 = 0;
        ushort v1 = 0;
        int v2 = 0;
        ushort v6 = 0;
        ushort v5 = 0;
        int v4 = 0;
        if (hyper_beam_flag != 0)
        {
            FireHyperBeam();
            return;
        }
        if ((Samus_CanFireBeam() & 1) != 0)
        {
            v0 = 0;
            while (projectile_damage[v0 >> 1] != 0)
            {
                v0 += 2;
                if ((short)(v0 - 10) >= 0)
                {
                    v0 -= 2;
                    break;
                }
            }
            if ((InitProjectilePositionDirection(v0) & 1) == 0)
            {
                projectile_invincibility_timer = 10;
                v1 = v0;
                v2 = v0 >> 1;
                projectile_timers[v2] = 4;
                v3 = (sbyte)equipped_beams;
                projectile_type[v2] = (ushort)(equipped_beams | 0x8000);
                QueueSfx1_Max15(kUnchargedProjectile_Sfx[v3 & 0xF]);
                play_resume_charging_beam_sfx = 0;
                InitializeProjectile(v1);
                if (!((equipped_beams & 0x1000) != 0 || (button_config_shoot_x & joypad1_newkeys) != 0 || (button_config_shoot_x & joypad1_newinput_samusfilter) != 0))
                    goto else_2;
                v6 = projectile_type[v2];
                cooldown_timer = kProjectileCooldown_Uncharged[v6 & 0x3F];
                if ((v6 & 1) == 0)
                    goto LABEL_17;
                goto end_2;
            else_2:
                ;
                v5 = projectile_type[v2];
                cooldown_timer = kBeamAutoFireCooldowns[v5 & 0x3F];
                if ((v5 & 1) != 0)
                    goto end_1;
            LABEL_17:
                projectile_bomb_x_speed[v2] = 0;
                projectile_bomb_y_speed[v2] = 0;
                projectile_index = v1;
                CheckBeamCollByDir(v1);
                v1 = projectile_index;
                if ((projectile_type[projectile_index >> 1] & 0xF00) != 0)
                    return;
                goto LABEL_20;
            end_1:
                ;
            end_2:
                ;
                v4 = v1 >> 1;
                projectile_bomb_x_speed[v4] = 0;
                projectile_bomb_y_speed[v4] = 0;
                projectile_index = v1;
                WaveBeam_CheckColl(v1);
            LABEL_20:
                projectile_bomb_pre_instructions[v1 >> 1] = kProjectileBombPreInstr[projectile_type[v1 >> 1] & 0xF];
                SetInitialProjectileSpeed(v1);
                return;
            }
        }
        if (!Sign16(prev_beam_charge_counter - 16))
        {
            play_resume_charging_beam_sfx = 0;
            QueueSfx1_Max15(2);
        }
    }

    public static void FireChargedBeam()
    {
        ushort v0 = 0;
        ushort r20 = 0;
        ushort v1 = 0;
        int v2 = 0;
        ushort v3 = 0;
        ushort v5 = 0;
        int v4 = 0;
        if ((Samus_CanFireBeam() & 1) != 0)
        {
            v0 = 0;
            while (projectile_damage[v0 >> 1] != 0)
            {
                v0 += 2;
                if ((short)(v0 - 10) >= 0)
                {
                    v0 -= 2;
                    break;
                }
            }
            r20 = v0;
            if ((InitProjectilePositionDirection(r20) & 1) == 0)
            {
                projectile_invincibility_timer = 10;
                v1 = r20;
                v2 = r20 >> 1;
                projectile_timers[v2] = 4;
                v3 = (ushort)(equipped_beams & 0x100F | 0x8010);
                projectile_type[v2] = v3;
                QueueSfx1_Max15(kChargedProjectile_Sfx[v3 & 0xF]);
                play_resume_charging_beam_sfx = 0;
                InitializeProjectile(v1);
                v5 = projectile_type[v2];
                cooldown_timer = kProjectileCooldown_Uncharged[v5 & 0x3F];
                if ((v5 & 1) == 0)
                    goto else_2;
                v4 = v1 >> 1;
                projectile_bomb_x_speed[v4] = 0;
                projectile_bomb_y_speed[v4] = 0;
                projectile_index = v1;
                WaveBeam_CheckColl(v1);
                goto end_2;
            else_2:
                ;
                projectile_bomb_x_speed[v2] = 0;
                projectile_bomb_y_speed[v2] = 0;
                projectile_index = v1;
                CheckBeamCollByDir(v1);
                v1 = projectile_index;
                if ((projectile_type[projectile_index >> 1] & 0xF00) == 0)
                    goto end_1;
            LABEL_14:
                charged_shot_glow_timer = 4;
                return;
            end_1:
                ;
            end_2:
                ;
                r20 = v1;
                projectile_bomb_pre_instructions[v1 >> 1] = kFireChargedBeam_Funcs[projectile_type[v1 >> 1] & 0xF];
                SetInitialProjectileSpeed(r20);
                goto LABEL_14;
            }
        }
        if (!Sign16(prev_beam_charge_counter - 16))
        {
            play_resume_charging_beam_sfx = 0;
            QueueSfx1_Max15(2);
        }
    }

    public static byte InitProjectilePositionDirection(ushort r20)  // 0x90BA56
    {
        ushort v0 = samus_pose;
        ushort direction_shots_fired;
        if (new_projectile_direction_changed_pose != 0)
        {
            direction_shots_fired = (byte)new_projectile_direction_changed_pose;
            new_projectile_direction_changed_pose = 0;
        }
        else
        {
            direction_shots_fired = kPoseParams[v0].direction_shots_fired;
            if ((direction_shots_fired & 0xF0) != 0)
            {
                if (direction_shots_fired != 16 || After(Lo(ref direction_shots_fired) = kPoseParams[samus_last_different_pose].direction_shots_fired, (direction_shots_fired & 0xF0) != 0))
                {
                    --projectile_counter;
                    return 1;
                }
                direction_shots_fired = (byte)direction_shots_fired;
                v0 = samus_pose;
            }
        }
        int v2 = r20 >> 1;
        projectile_dir[v2] = direction_shots_fired;
        ushort r22 = kPoseParams[v0].y_offset_to_gfx;
        ushort v3 = (ushort)(2 * (projectile_dir[v2] & 0xF));
        if (samus_pose == kPose_75_FaceL_Moonwalk_AimUL || samus_pose == kPose_76_FaceR_Moonwalk_AimUR || samus_movement_type == 1)
        {
            int v6 = v3 >> 1;
            projectile_x_pos[v2] = (ushort)(samus_x_pos + kProjectileOriginOffsets4_X[v6]);
            projectile_y_pos[v2] = (ushort)(samus_y_pos + kProjectileOriginOffsets4_Y[v6] - r22);
            return 0;
        }
        else
        {
            int v4 = v3 >> 1;
            projectile_x_pos[v2] = (ushort)(samus_x_pos + kProjectileOriginOffsets3_X[v4]);
            projectile_y_pos[v2] = (ushort)(samus_y_pos + kProjectileOriginOffsets3_Y[v4] - r22);
            return 0;
        }
    }

    public static void HandleChargingBeamGfxAudio()  // 0x90BAFC
    {
        short v1;
        short v4;
        ushort v9;
        if (hyper_beam_flag != 0)
        {
            if (flare_counter != 0)
                for (int i = 4; i >= 0; i -= 2)
                {
                    bool v7 = *(ushort*)((byte*)Ptr(ref flare_animation_timer) + i) == 1;
                    bool v8 = (--*(ushort*)((byte*)Ptr(ref flare_animation_timer) + i) & 0x8000) != 0;
                    if (v7 || v8)
                    {
                        v7 = (*(ushort*)((byte*)Ptr(ref flare_animation_frame) + i))-- == 1;
                        if (v7)
                        {
                            if (i == 4)
                                flare_counter = 0;
                        }
                        else
                            *(ushort*)((byte*)Ptr(ref flare_animation_timer) + i) = 3;
                    }
                    DrawFlareAnimationComponent((ushort)i);
                }
        }
        else if ((short)flare_counter > 0)
        {
            if (flare_counter == 1)
            {
                flare_animation_frame = 0;
                flare_slow_sparks_anim_frame = 0;
                flare_fast_sparks_anim_frame = 0;
                flare_animation_timer = 3;
                flare_slow_sparks_anim_timer = 5;
                flare_fast_sparks_anim_timer = 4;
            }
            if (!Sign16(flare_counter - 15))
            {
                if (flare_counter == 16)
                    QueueSfx1_Max9(Code(0x90BB40, 8));
                ushort v0 = 0;
                do
                {
                    v1 = (short)(*(ushort*)((byte*)Ptr(ref flare_animation_timer) + v0) - 1);
                    *(ushort*)((byte*)Ptr(ref flare_animation_timer) + v0) = (ushort)v1;
                    if (v1 < 0)
                    {
                        ushort v2 = (ushort)(*(ushort*)((byte*)Ptr(ref flare_animation_frame) + v0) + 1);
                        *(ushort*)((byte*)Ptr(ref flare_animation_frame) + v0) = v2;
                        ushort v3 = v2;
                        byte* r0 = RomPtr(0x90, kFlareAnimDelays[v0 >> 1]);
                        v4 = r0[v2];
                        if (v4 == 255)
                        {
                            *(ushort*)((byte*)Ptr(ref flare_animation_frame) + v0) = 0;
                            v3 = 0;
                        }
                        else if (v4 == 254)
                        {
                            ushort v5 = (ushort)(*(ushort*)((byte*)Ptr(ref flare_animation_frame) + v0) - r0[v3 + 1]);
                            *(ushort*)((byte*)Ptr(ref flare_animation_frame) + v0) = v5;
                            v3 = v5;
                        }
                        *(ushort*)((byte*)Ptr(ref flare_animation_timer) + v0) = r0[v3];
                    }
                    v9 = v0;
                    DrawFlareAnimationComponent(v0);
                    if (Sign16(flare_counter - 30))
                        break;
                    v0 += 2;
                }
                while ((short)(v9 - 4) < 0);
            }
        }
    }

    private static readonly ConstTable<ushort> word_93A225 = Table<ushort>([0, 0x1e, 0x24]);
    private static readonly ConstTable<ushort> word_93A22B = Table<ushort>([0, 0x2a, 0x30]);
    public static void DrawFlareAnimationComponent(ushort k)  // 0x90BBE1
    {
        short v2;
        ushort v1;
        ushort r20;
        ushort r18 = *((byte*)Ptr(ref flare_animation_frame) + k);
        if (samus_pose_x_dir == 4)
            v1 = word_93A22B[k >> 1];
        else
            v1 = word_93A225[k >> 1];
        ushort r22 = (ushort)(r18 + v1);
        ushort r24 = kPoseParams[samus_pose].y_offset_to_gfx;
        v2 = kPoseParams[samus_pose].direction_shots_fired;
        if (v2 != 255 && v2 != 16)
        {
            ushort v3 = (ushort)(2 * (v2 & 0xF));
            ushort old_x = samus_x_pos;
            ushort old_y = samus_y_pos;
            if ((ceres_status & 0x8000) != 0)
                Samus_CalcPos_Mode7();
            int v4 = v3 >> 1;
            ushort v5;
            if (samus_movement_type == 1)
            {
                r20 = (ushort)(samus_x_pos + kProjectileOriginOffsets2_X[v4] - layer1_x_pos);
                v5 = (ushort)(samus_y_pos + kProjectileOriginOffsets2_Y[v4] - r24 - layer1_y_pos);
            }
            else
            {
                r20 = (ushort)(samus_x_pos + kProjectileOriginOffsets_X[v4] - layer1_x_pos);
                v5 = (ushort)(samus_y_pos + kProjectileOriginOffsets_Y[v4] - r24 - layer1_y_pos);
            }
            r18 = v5;
            if ((v5 & 0xFF00) == 0)
                DrawBeamGrappleSpritemap(r22, r20, r18);
            if ((ceres_status & 0x8000) != 0)
            {
                samus_y_pos = old_y;
                samus_x_pos = old_x;
            }
        }
    }

    public static void ClearFlareAnimationState()  // 0x90BCBE
    {
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
    }

    public static void FireHyperBeam()  // 0x90BCD1
    {
        if ((Samus_CanFireBeam() & 1) != 0)
        {
            ushort v0 = 0;
            while (projectile_damage[v0 >> 1] != 0)
            {
                v0 += 2;
                if ((short)(v0 - 10) >= 0)
                {
                    v0 -= 2;
                    break;
                }
            }
            ushort r20 = v0;
            if ((InitProjectilePositionDirection(r20) & 1) == 0)
            {
                projectile_invincibility_timer = 10;
                ushort k = r20;
                projectile_type[r20 >> 1] = Code(0x90BCF9, 0x9018);
                QueueSfx1_Max15(kChargedProjectile_Sfx[8]);
                play_resume_charging_beam_sfx = 0;
                InitializeProjectile(k);
                int v1 = k >> 1;
                projectile_bomb_x_speed[v1] = 0;
                projectile_bomb_y_speed[v1] = 0;
                projectile_index = k;
                WaveBeam_CheckColl(k);
                ushort v2 = projectile_index;
                int v3 = projectile_index >> 1;
                projectile_damage[v3] = 1000;
                projectile_bomb_pre_instructions[v3] = Low(Fn.ProjPreInstr_HyperBeam);
                r20 = v2;
                SetInitialProjectileSpeed(r20);
                cooldown_timer = 21;
                charged_shot_glow_timer = 0x8014;
                flare_animation_frame = 29;
                flare_slow_sparks_anim_frame = 5;
                flare_fast_sparks_anim_frame = 5;
                flare_animation_timer = 3;
                flare_slow_sparks_anim_timer = 3;
                flare_fast_sparks_anim_timer = 3;
                flare_counter = 0x8000;
            }
        }
    }

    public static void CheckBeamCollByDir(ushort k)
    {
        kCheckBeamCollByDir[projectile_dir[k >> 1] & 0xF]();
    }

    public static void CheckBeamCollByDir_0459()  // 0x90BD86
    {
        BlockCollNoWaveBeamVert(projectile_index);
    }

    public static void CheckBeamCollByDir_1368()  // 0x90BD8E
    {
        ushort v0 = projectile_index;
        if ((BlockCollNoWaveBeamHoriz(projectile_index) & 1) == 0)
            BlockCollNoWaveBeamVert(v0);
    }

    public static void CheckBeamCollByDir_2()  // 0x90BD9C
    {
        BlockCollNoWaveBeamHoriz(projectile_index);
    }

    public static void CheckBeamCollByDir_7()  // 0x90BDA4
    {
        ushort v0 = projectile_index;
        projectile_bomb_x_speed[projectile_index >> 1] = 0xffff;
        BlockCollNoWaveBeamHoriz(v0);
    }

    public static void WaveBeam_CheckColl(ushort k)
    {
        kWaveBeam_CheckColl_Funcs[projectile_dir[k >> 1] & 0xF]();
    }

    public static void WaveBeam_CheckColl_0459()  // 0x90BDD4
    {
        BlockCollWaveBeamVert(projectile_index);
    }

    public static void WaveBeam_CheckColl_1368()  // 0x90BDDC
    {
        ushort v0 = projectile_index;
        if ((BlockCollWaveBeamHoriz(projectile_index) & 1) == 0)
            BlockCollWaveBeamVert(v0);
    }

    public static void WaveBeam_CheckColl_2()  // 0x90BDEA
    {
        BlockCollWaveBeamHoriz(projectile_index);
    }

    public static void WaveBeam_CheckColl_7()  // 0x90BDF2
    {
        ushort v0 = projectile_index;
        projectile_bomb_x_speed[projectile_index >> 1] = 0xffff;
        BlockCollWaveBeamHoriz(v0);
    }

    public static void ProjectileReflection(ushort r20)  // 0x90BE00
    {
        ushort v0 = r20;
        int v1 = r20 >> 1;
        ushort v2 = projectile_type[v1];
        if ((v2 & 0x100) != 0)
        {
            InitializeProjectile(r20);
            projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Missile);
            projectile_variables[v1] = 240;
        }
        else if ((v2 & 0x200) != 0)
        {
            ushort k = r20;
            ClearProjectile((byte)projectile_variables[v1]);
            InitializeProjectile(k);
            int v3 = k >> 1;
            projectile_bomb_pre_instructions[v3] = Low(Fn.ProjPreInstr_SuperMissile);
            projectile_variables[v3] = 240;
        }
        else
        {
            SetInitialProjectileSpeed(r20);
            InitializeProjectile(v0);
            projectile_bomb_pre_instructions[v1] = kFireChargedBeam_Funcs[projectile_type[v1] & 0xF];
        }
    }

    public static void HudSelectionHandler_MissilesOrSuperMissiles()  // 0x90BE62
    {
        ushort v0 = 0;
        ushort r20 = 0;
        int v1 = 0;
        ushort v3 = 0;
        ushort r18 = 0;
        ushort v4 = 0;
        ushort v7 = 0;
        if ((button_config_shoot_x & joypad1_newkeys) == 0 && (button_config_shoot_x & joypad1_newinput_samusfilter) == 0 || (Samus_CanFireSuperMissile() & 1) == 0)
            return;
        if (!(hud_item_index != 2))
            goto end_1;
        if (samus_missiles != 0)
            goto LABEL_10;
        LABEL_5:
        --projectile_counter;
        return;
        end_1:
        ;
        if (samus_super_missiles == 0)
            goto LABEL_5;
        LABEL_10:
        ;
        v0 = 0;
        while (projectile_damage[v0 >> 1] != 0)
        {
            v0 += 2;
            if ((short)(v0 - 10) >= 0)
                goto LABEL_5;
        }
        r20 = v0;
        if ((InitProjectilePositionDirection(r20) & 1) == 0)
        {
            projectile_invincibility_timer = 20;
            if (hud_item_index == 2)
                --samus_super_missiles;
            else
                --samus_missiles;
            v1 = r20 >> 1;
            projectile_timers[v1] = 4;
            v3 = hud_item_index;
            r18 = swap16(hud_item_index);
            projectile_type[v1] |= (ushort)(r18 | 0x8000);
            v4 = (ushort)(2 * (v3 & 0xF));
            if (cinematic_function == 0)
                QueueSfx1_Max6(kNonBeamProjectile_Sfx[v4 >> 1]);
            InitializeProjectileSpeedOfType(r20);
            InitializeProjectile(r20);
            v7 = projectile_type[v1];
            if ((v7 & 0x200) != 0)
                projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_SuperMissile);
            else
                projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Missile);
            cooldown_timer = kNonBeamProjectileCooldowns[(byte)(v7 >> 8) & 0xF];
            if (samus_auto_cancel_hud_item_index != 0)
            {
                hud_item_index = 0;
                samus_auto_cancel_hud_item_index = 0;
                return;
            }
            if (hud_item_index == 2)
            {
                if (samus_super_missiles != 0)
                    return;
            }
            else if (samus_missiles != 0)
                return;
            hud_item_index = 0;
        }
    }

    public static void Missile_Func2()  // 0x90BF46
    {
        ushort v0 = 0;
        while (projectile_damage[v0 >> 1] != 0)
        {
            v0 += 2;
            if ((short)(v0 - 10) >= 0)
                return;
        }
        ushort r20 = v0;
        int v1 = v0 >> 1;
        projectile_type[v1] |= 0x8200;
        int v2 = projectile_index >> 1;
        projectile_x_pos[v1] = projectile_x_pos[v2];
        projectile_y_pos[v1] = projectile_y_pos[v2];
        projectile_dir[v1] = projectile_dir[v2];
        InitProjectilePositionDirection(r20);
        InitializeInstrForSuperMissile(v0);
        projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Func1);
        projectile_variables[projectile_index >> 1] = (ushort)(v0 + (projectile_variables[projectile_index >> 1] & 0xFF00));
        ++projectile_counter;
    }

    public static void HudSelectionHandler_MorphBall()  // 0x90BF9D
    {
        if ((button_config_shoot_x & joypad1_lastkeys) != 0)
        {
            if (hud_item_index == 3)
            {
                if ((power_bomb_flag & 0x8000) == 0)
                    if ((HudSelectionHandler_MorphBall_Helper2() & 1) != 0)
                        if (samus_power_bombs != 0)
                            if ((--samus_power_bombs & 0x8000) == 0)
                            {
                                power_bomb_flag = 0xffff;
                                ushort v2 = 10;
                                while (projectile_type[v2 >> 1] != 0)
                                {
                                    v2 += 2;
                                    if ((short)(v2 - 20) >= 0)
                                    {
                                        v2 -= 2;
                                        break;
                                    }
                                }
                                ushort r18 = swap16(hud_item_index);
                                int v4 = v2 >> 1;
                                ushort v5 = (ushort)(r18 | projectile_type[v4]);
                                projectile_type[v4] = v5;
                                byte v6 = (byte)(v5 >> 8);
                                projectile_dir[v4] = 0;
                                projectile_x_pos[v4] = samus_x_pos;
                                projectile_y_pos[v4] = samus_y_pos;
                                projectile_variables[v4] = 60;
                                InitializeInstrForMissile(v2);
                                projectile_bomb_pre_instructions[v4] = Low(Fn.ProjPreInstr_PowerBomb);
                                cooldown_timer = kNonBeamProjectileCooldowns[v6 & 0xF];
                                if (samus_auto_cancel_hud_item_index != 0)
                                {
                                    hud_item_index = 0;
                                    samus_auto_cancel_hud_item_index = 0;
                                }
                                else if (hud_item_index == 3 && samus_power_bombs == 0)
                                    hud_item_index = 0;
                            }
            }
            else if ((HudSelectionHandler_MorphBall_Helper() & 1) != 0)
            {
                ushort v0 = 10;
                while (projectile_type[v0 >> 1] != 0)
                {
                    v0 += 2;
                    if ((short)(v0 - 20) >= 0)
                    {
                        v0 -= 2;
                        break;
                    }
                }
                int v1 = v0 >> 1;
                projectile_type[v1] = 1280;
                projectile_dir[v1] = 0;
                projectile_x_pos[v1] = samus_x_pos;
                projectile_y_pos[v1] = samus_y_pos;
                projectile_variables[v1] = 60;
                InitializeInstrForMissile(v0);
                projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_Bomb);
                cooldown_timer = kNonBeamProjectileCooldowns[5];
            }
        }
        else if (flare_counter != 0)
        {
            QueueSfx1_Max9(2);
            flare_counter = 0;
            ClearFlareAnimationState();
            Samus_LoadSuitPalette();
        }
    }

    public static byte HudSelectionHandler_MorphBall_Helper()  // 0x90C0AB
    {
        if ((equipped_items & 0x1000) != 0)
        {
            if (Sign16(flare_counter - 60) || bomb_counter != 0)
                return HudSelectionHandler_MorphBall_Helper2();
            if ((joypad1_lastkeys & kButton_Down) != 0 && Sign16((bomb_spread_charge_timeout_counter & 0xC0) - 192))
                ++bomb_spread_charge_timeout_counter;
            else
            {
                BombSpread();
                Samus_LoadSuitPalette();
                QueueSfx1_Max9(2);
            }
        }
        return 0;
    }

    public static byte HudSelectionHandler_MorphBall_Helper2()  // 0x90C0E7
    {
        if ((button_config_shoot_x & joypad1_newkeys) == 0 || bomb_counter != 0 && (!Sign16(bomb_counter - Code(0x90C0F3, 5)) || (byte)cooldown_timer != 0))
        {
            if (flare_counter != 0)
            {
                QueueSfx1_Max9(2);
                flare_counter = 0;
                ClearFlareAnimationState();
                Samus_LoadSuitPalette();
            }
            return 0;
        }
        else
        {
            ++cooldown_timer;
            ++bomb_counter;
            return 1;
        }
    }

    public static void Bomb_Func2()  // 0x90C128
    {
        ushort v0 = projectile_index;
        int v1 = projectile_index >> 1;
        ushort v2 = projectile_variables[v1];
        if (v2 != 0)
        {
            ushort v3 = (ushort)(v2 - 1);
            projectile_variables[v1] = v3;
            if (v3 != 0)
            {
                if (v3 == 15)
                    projectile_bomb_instruction_ptr[v1] += 28;
            }
            else
            {
                QueueSfx2_Max6(Code(0x90C14A, 8));
                InitializeBombExplosion(v0);
            }
        }
    }

    public static void PowerBomb_Func3()  // 0x90C157
    {
        ushort v0 = projectile_index;
        int v1 = projectile_index >> 1;
        ushort v2 = projectile_variables[v1];
        if (v2 != 0)
        {
            ushort v3 = (ushort)(v2 - 1);
            projectile_variables[v1] = v3;
            if (v3 != 0)
            {
                if (v3 == 15)
                    projectile_bomb_instruction_ptr[v1] += 28;
            }
            else
            {
                power_bomb_explosion_x_pos = projectile_x_pos[v1];
                power_bomb_explosion_y_pos = projectile_y_pos[v1];
                EnableHdmaObjects();
                SpawnPowerBombExplosion();
                projectile_variables[v0 >> 1] = 0xffff;
            }
        }
        else if (power_bomb_flag == 0)
            ClearProjectile(projectile_index);
    }

    public static void HandleSwitchingHudSelection()
    {
        ushort v0 = 0;
        ushort r22 = 0;
        ushort r18 = 0;
        ushort v1 = 0;
        r22 = 0;
        r18 = hud_item_index;
        if ((button_config_itemcancel_y & joypad1_newkeys) == 0)
            goto end_1;
        samus_auto_cancel_hud_item_index = 0;
        LABEL_5:
        v0 = 0;
        goto LABEL_6;
        end_1:
        ;
        r22 = (ushort)((button_config_itemcancel_y & joypad1_lastkeys) != 0 ? 1 : 0);
        if ((button_config_itemswitch & joypad1_newkeys) == 0)
            goto LABEL_13;
        v0 = (ushort)(hud_item_index + 1);
        if (!Sign16(hud_item_index - 5))
            goto LABEL_5;
        LABEL_6:
        hud_item_index = v0;
        while ((kRunSwitchedToHudHandler[Within(v0, kRunSwitchedToHudHandler.Length)]() & 1) != 0)
        {
            v0 = (ushort)(hud_item_index + 1);
            hud_item_index = v0;
            if (!Sign16(v0 - 6))
            {
                v0 = 0;
                hud_item_index = 0;
            }
        }
        if (r22 != 0)
            samus_auto_cancel_hud_item_index = hud_item_index;
        else
            samus_auto_cancel_hud_item_index = 0;
        LABEL_13:
        if (hud_item_index == r18)
        {
            v1 = (ushort)(hud_item_changed_this_frame + 1);
            if (!Sign16(hud_item_changed_this_frame - 2))
                v1 = 2;
            hud_item_changed_this_frame = v1;
        }
        else
            hud_item_changed_this_frame = 1;
    }

    public static byte SwitchToHudHandler_Nothing()  // 0x90C545
    {
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SwitchToHudHandler_Missiles()  // 0x90C551
    {
        if (samus_missiles == 0)
            return 1;
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SwitchToHudHandler_SuperMissiles()  // 0x90C564
    {
        if (samus_super_missiles == 0)
            return 1;
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SwitchToHudHandler_PowerBombs()  // 0x90C577
    {
        if (samus_power_bombs == 0)
            return 1;
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SwitchToHudHandler_Grapple()  // 0x90C58A
    {
        if ((equipped_items & 0x4000) == 0)
            return 1;
        if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Inactive))
        {
            Samus_LoadSuitPalette();
            flare_counter = 0;
            ClearFlareAnimationState();
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        }
        return 0;
    }

    public static byte SwitchToHudHandler_Xray()  // 0x90C5AE
    {
        if ((equipped_items & 0x8000) == 0)
            return 1;
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static void HandleArmCannonOpenState()  // 0x90C5C4
    {
        if (flag_arm_cannon_opening_or_closing != 0 || (UpdateArmCannonIsOpenFlag() & 1) != 0)
            AdvanceArmCannonFrame();
        arm_cannon_drawing_mode = RomPtr(0x90, kPlayerPoseToPtr[samus_pose])[1];
    }

    private static readonly ConstTable<sbyte> kFlagShouldArmCannonBeOpen = Table<sbyte>([0, 1, 1, 0, 1, 0], at: 0x90C7D9);
    public static byte UpdateArmCannonIsOpenFlag()  // 0x90C5EB
    {
        if (Sign16(hud_item_changed_this_frame - 2))
            return 0;
        ushort r18 = (ushort)kFlagShouldArmCannonBeOpen[hud_item_index];
        if (flag_arm_cannon_open_or_opening == r18)
            return 0;
        if (r18 != 0)
            arm_cannon_frame = 0;
        else
            arm_cannon_frame = 4;
        *(ushort*)Ptr(ref flag_arm_cannon_open_or_opening) = (ushort)(r18 | 0x100);
        return 1;
    }

    public static void AdvanceArmCannonFrame()  // 0x90C627
    {
        if (flag_arm_cannon_open_or_opening != 0)
        {
            if (Sign16(arm_cannon_frame - 2))
            {
                ++arm_cannon_frame;
                return;
            }
            arm_cannon_frame = 3;
        }
        else
        {
            if (arm_cannon_frame != 1 && (short)(arm_cannon_frame - 1) >= 0)
            {
                --arm_cannon_frame;
                return;
            }
            arm_cannon_frame = 0;
        }
        *(ushort*)Ptr(ref flag_arm_cannon_open_or_opening) = flag_arm_cannon_open_or_opening;
    }

    private static readonly ConstTable<ushort> kDrawArmCannon_Char = Table<ushort>([
        0x281f, 0x281f, 0x281f, 0x681f, 0xa81f, 0xe81f, 0x281f, 0x681f, 0x681f, 0x681f,
    ], at: 0x90C791);
    public static void Samus_ArmCannon_Draw()  // 0x90C663
    {
        ushort v3;
        ushort r22;
        if (arm_cannon_frame != 0 && (samus_invincibility_timer == 0 || (nmi_frame_counter_word & 1) == 0))
        {
            ushort v0 = kPlayerPoseToPtr[samus_pose];
            byte* v1 = RomPtr(0x90, v0);
            short v2 = *v1;
            if ((v2 & 0x80) != 0)
            {
                if (samus_anim_frame != 0)
                    v3 = (ushort)(2 * (v1[2] & 0x7F));
                else
                    v3 = (ushort)(2 * (*v1 & 0x7F));
                r22 = (ushort)(v0 + 4);
            }
            else
            {
                v3 = (ushort)(2 * v2);
                r22 = (ushort)(v0 + 2);
            }
            ushort r24 = kDrawArmCannon_Char[v3 >> 1];
            byte* v4 = RomPtr(0x90, (ushort)(r22 + 2 * samus_anim_frame));
            ushort r18 = (ushort)(sbyte)v4[0];
            ushort r20 = (ushort)(sbyte)v4[1];
            r22 = kPoseParams[samus_pose].y_offset_to_gfx;
            ushort v7 = oam_next_ptr;
            short v8 = (short)(r18 + samus_x_pos - layer1_x_pos);
            if (v8 >= 0)
                if (Sign16(v8 - 256))
                {
                    OamEnt* v9 = gOamEnt(oam_next_ptr);
                    v9->xcoord = (byte)v8;
                    View.Sprite(v9, v8);
                    short v10 = (short)(r20 + samus_y_pos - r22 - layer1_y_pos);
                    if (v10 >= 0)
                        if (Sign16(v10 - 256))
                        {
                            v9->ycoord = (byte)v10;
                            *(ushort*)&v9->charnum = r24;
                            oam_next_ptr = (ushort)(v7 + 4);
                        }
                }
            byte* v11 = RomPtr(0x90, kPlayerPoseToPtr[samus_pose]);
            byte v12 = *v11;
            if ((v12 & 0x80) != 0)
                v12 = samus_anim_frame != 0 ? v11[2] : v11[0];
            ushort v13 = (ushort)(kDrawArmCannon_Tab2[v12 & 0x7F] + 2 * arm_cannon_frame);
            ushort v14 = vram_write_queue_tail;
            gVramWriteEntry(vram_write_queue_tail)->size = 32;
            v14 += 2;
            ushort v15 = *(ushort*)RomPtr(0x90, v13);
            gVramWriteEntry(v14)->size = v15;
            v14 += 2;
            Lo(ref gVramWriteEntry(v14++)->size) = 154;
            gVramWriteEntry(v14)->size = addr_unk_6061F0;
            vram_write_queue_tail = (ushort)(v14 + 2);
        }
    }

    public static ushort Projectile_SinLookup_Inner(ushort k, ushort r24)  // 0x90CC8A
    {
        ushort prod = Mult8x8(*(kSinCosTable8bit_Sext.Bytes(128 + k)), (byte)r24);
        ushort r18 = (ushort)(prod >> 8);
        prod = Mult8x8(*(kSinCosTable8bit_Sext.Bytes(128 + k + 1)), (byte)r24);
        return (ushort)(r18 + prod);
    }

    public static Point16U Projectile_SinLookup(ushort j, ushort a)  // 0x90CC39
    {
        ushort v2;
        ushort v4;
        ushort r24 = a;
        ushort r26 = j;
        if (Sign16(j - 128))
            v2 = Projectile_SinLookup_Inner((ushort)(2 * j), r24);
        else
            v2 = (ushort)-Projectile_SinLookup_Inner((ushort)(2 * (byte)(j + 0x80)), r24);
        short v3 = (byte)(r26 - 64);
        if (Sign16(v3 - 128))
            v4 = Projectile_SinLookup_Inner((ushort)(2 * v3), r24);
        else
            v4 = (ushort)-Projectile_SinLookup_Inner((ushort)(2 * (byte)(v3 + 0x80)), r24);
        return new Point16U { x = v2, y = v4 };
    }

    public static byte FireSba()
    {
        short v2;
        if (hud_item_index != 3)
            return 0;
        ushort v1 = (ushort)(2 * (equipped_beams & 0xF));
        v2 = (short)(samus_power_bombs - kCostOfSbaInPowerBombs[v1 >> 1]);
        if (v2 < 0)
            v2 = 0;
        samus_power_bombs = (ushort)v2;
        byte rv = kFireSbaFuncs[Within(v1 >> 1, kFireSbaFuncs.Length)]();
        if (samus_power_bombs == 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
        return rv;
    }

    public static byte FireSba_ClearCarry()  // 0x90CD18
    {
        return 0;
    }

    private static readonly ConstTable<short> kFireSba_FireWave_X = Table<short>([128, 128, -128, -128]);
    private static readonly ConstTable<short> kFireSba_FireWave_Y = Table<short>([128, -128, -128, 128], at: 0x90CD93);
    public static byte FireSba_FireWave()  // 0x90CD1A
    {
        for (int i = 6; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            projectile_timers[v1] = 4;
            projectile_type[v1] = (ushort)(equipped_beams & 0x100F | 0x8010);
            projectile_dir[v1] = 0;
            projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_WaveSba);
            projectile_bomb_y_speed[v1] = 600;
            projectile_bomb_x_speed[v1] = 0;
            projectile_variables[v1] = 0;
            projectile_bomb_x_subpos[v1] = 0;
            projectile_bomb_y_subpos[v1] = 0;
            projectile_x_pos[v1] = (ushort)(kFireSba_FireWave_X[v1] + samus_x_pos);
            projectile_y_pos[v1] = (ushort)(kFireSba_FireWave_Y[v1] + samus_y_pos);
            InitializeSbaProjectile((ushort)i);
        }
        projectile_counter = 4;
        cooldown_timer = kProjectileCooldown_Uncharged[projectile_type[0] & 0x3F];
        used_for_sba_attacksB60 = 4;
        QueueSfx1_Max6(0x28);
        return 1;
    }

    private static readonly ConstTable<ushort> kIcePlasmaSbaProjectileOriginAngles = Table<ushort>([
        0, 0x40, 0x80, 0xc0, 0x20, 0x60, 0xa0, 0xe0,
    ], at: 0x90CD08);
    public static byte FireSba_FireIce()  // 0x90CD9B
    {
        if (projectile_bomb_pre_instructions[0] == Low(Fn.ProjPreInstr_IceSba2) || projectile_bomb_pre_instructions[0] == Low(Fn.ProjPreInstr_IceSba))
            return 0;
        for (int i = 6; i >= 0; i -= 2)
        {
            int v2 = i >> 1;
            projectile_timers[v2] = 4;
            projectile_type[v2] = (ushort)(equipped_beams & 0x100F | 0x8010);
            projectile_dir[v2] = 0;
            projectile_bomb_pre_instructions[v2] = Low(Fn.ProjPreInstr_IceSba);
            projectile_variables[v2] = kIcePlasmaSbaProjectileOriginAngles[v2];
            projectile_bomb_y_speed[v2] = 600;
            InitializeProjectile((ushort)i);
        }
        projectile_counter = 4;
        cooldown_timer = kProjectileCooldown_Uncharged[projectile_type[0] & 0x3F];
        if (samus_pose_x_dir == 4)
            used_for_sba_attacksB60 = 0xfffc;
        else
            used_for_sba_attacksB60 = 4;
        QueueSfx1_Max6(0x23);
        return 1;
    }

    private static readonly ConstTable<short> kFireSpazer_Timer = Table<short>([0, 0, 4, 4], at: 0x90CE88);
    private static readonly ConstTable<short> kFireSpazer_Yspeed = Table<short>([4, -4, 4, -4], at: 0x90CE90);
    public static byte FireSba_FireSpazer()  // 0x90CE14
    {
        for (int i = 6; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            projectile_timers[v1] = (ushort)kFireSpazer_Timer[v1];
            projectile_dir[v1] = 5;
            projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_SpazerSba);
            projectile_bomb_x_speed[v1] = 40;
            projectile_bomb_y_speed[v1] = (ushort)kFireSpazer_Yspeed[v1];
            projectile_variables[v1] = 0;
            projectile_unk_A[v1] = 0;
            projectile_bomb_x_subpos[v1] = 0;
            projectile_bomb_y_subpos[v1] = 0;
            if ((short)(i - 4) >= 0)
            {
                projectile_type[i >> 1] = 0x8024;
                InitializeShinesparkEchoOrSpazerSba((ushort)i);
            }
            else
            {
                projectile_type[i >> 1] = (ushort)(equipped_beams & 0x100F | 0x8010);
                InitializeSbaProjectile((ushort)i);
            }
        }
        projectile_counter = 4;
        cooldown_timer = kProjectileCooldown_Uncharged[projectile_type[0] & 0x3F];
        used_for_sba_attacksB60 = 0;
        QueueSfx1_Max6(0x25);
        return 1;
    }

    private static readonly ConstTable<ushort> FireSba_FirePlasma_kIcePlasmaSbaProjectileOriginAngles = Table<ushort>([
        0, 0x40, 0x80, 0xc0, 0x20, 0x60, 0xa0, 0xe0,
    ], at: 0x90CD08);
    public static byte FireSba_FirePlasma()  // 0x90CE98
    {
        if (projectile_bomb_pre_instructions[0] == Low(Fn.ProjPreInstr_PlasmaSba))
            return 0;
        for (int i = 6; i >= 0; i -= 2)
        {
            int v2 = i >> 1;
            projectile_type[v2] = (ushort)(equipped_beams & 0x100F | 0x8010);
            projectile_dir[v2] = 0;
            projectile_bomb_pre_instructions[v2] = Low(Fn.ProjPreInstr_PlasmaSba);
            projectile_variables[v2] = FireSba_FirePlasma_kIcePlasmaSbaProjectileOriginAngles[v2];
            projectile_bomb_x_speed[v2] = 40;
            projectile_bomb_y_speed[v2] = 0;
            InitializeSbaProjectile((ushort)i);
        }
        projectile_counter = 4;
        cooldown_timer = kProjectileCooldown_Uncharged[projectile_type[0] & 0x3F];
        if (samus_pose_x_dir == 4)
            used_for_sba_attacksB60 = 0xfffc;
        else
            used_for_sba_attacksB60 = 4;
        QueueSfx1_Max6(0x27);
        return 1;
    }

    public static void ProjPreInstr_IceSba(ushort k)  // 0x90CF09
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
        {
            QueueSfx1_Max6(0x24);
            ClearProjectile(k);
        }
        else
        {
            bool v2 = projectile_timers[v1]-- == 1;
            if (v2)
            {
                projectile_timers[v1] = 4;
                SpawnProjectileTrail(k);
                k = projectile_index;
            }
            int v3 = k >> 1;
            Point16U pt = Projectile_SinLookup(projectile_variables[v3], Code(0x90CF33, 0x20));
            projectile_x_pos[v3] = (ushort)(pt.x + samus_x_pos);
            projectile_y_pos[v3] = (ushort)(pt.y + samus_y_pos);
            projectile_variables[v3] = (byte)(used_for_sba_attacksB60 + projectile_variables[v3]);
            v2 = projectile_bomb_y_speed[v3]-- == 1;
            if (v2)
            {
                projectile_bomb_pre_instructions[v3] = Low(Fn.ProjPreInstr_IceSba2);
                projectile_bomb_x_speed[v3] = 40;
                QueueSfx1_Max6(0x24);
            }
            cooldown_timer = Code(0x90CF70, 2);
            flare_counter = 0;
        }
    }

    public static void ProjPreInstr_IceSba2(ushort k)  // 0x90CF7A
    {
        short v5 = 0;
        short v6 = 0;
        short v7 = 0;
        int v1 = 0;
        int v3 = 0;
        Point16U pt = default;
        v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            goto LABEL_9;
        if (projectile_timers[v1]-- == 1)
        {
            projectile_timers[v1] = 4;
            SpawnProjectileTrail(k);
            k = projectile_index;
        }
        v3 = k >> 1;
        pt = Projectile_SinLookup(projectile_variables[v3], projectile_bomb_x_speed[v3]);
        pt.x += samus_x_pos;
        projectile_x_pos[v3] = pt.x;
        v5 = (short)(pt.x - layer1_x_pos);
        if (!(Sign16(v5 + 32) || !Sign16(v5 - 288) || After(v6 = (short)(pt.y + samus_y_pos), After(projectile_y_pos[v3] = (ushort)(pt.y + samus_y_pos), After(v7 = (short)(v6 - layer1_y_pos), Sign16(v7 - 16)))) || !Sign16(v7 - 256)))
            goto else_1;
        LABEL_9:
        ClearProjectile(k);
        goto end_1;
        else_1:
        ;
        projectile_variables[v3] = (byte)(used_for_sba_attacksB60 + projectile_variables[v3]);
        projectile_bomb_x_speed[v3] = (byte)(projectile_bomb_x_speed[v3] + 8);
        cooldown_timer = 2;
        flare_counter = 0;
        end_1:
        ;
    }

    public static void Projectile_Func7_Shinespark()  // 0x90CFFA
    {
        samus_movement_handler = Low(Fn.Samus_MoveHandlerShinesparkWindup);
        samus_y_dir = 1;
        speed_boost_counter = 1024;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        knockback_dir = 0;
        samus_x_extra_run_speed = 8;
        samus_x_extra_run_subspeed = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        substate = 7;
        suit_pickup_light_beam_pos = 0;
        cooldown_timer = 0;
        timer_for_shinesparks_startstop = Code(0x90D036, 30);
        samus_shine_timer = 60;
        timer_for_shine_timer = 6;
        special_samus_palette_frame = 0;
        bomb_jump_dir = 0;
        if (flare_counter != 0)
        {
            if (!Sign16(flare_counter - 16))
                QueueSfx1_Max9(2);
            flare_counter = 0;
            ClearFlareAnimationState();
        }
    }

    public static void Samus_MoveHandlerShinesparkWindup()  // 0x90D068
    {
        bool v0 = (--timer_for_shinesparks_startstop & 0x8000) != 0;
        if (timer_for_shinesparks_startstop == 0 || v0)
        {
            if (samus_pose_x_dir == 4)
                samus_new_pose_interrupted = 204;
            else
                samus_new_pose_interrupted = 203;
            samus_movement_handler = Low(Fn.Samus_MoveHandlerVerticalShinespark);
            samus_input_handler = Low(Fn.nullsub_152);
            speed_echoes_index = 0;
            speed_echo_xspeed[0] = 0;
            speed_echo_xspeed[1] = 0;
            speed_echo_xpos[0] = 0;
            speed_echo_xpos[1] = 0;
            QueueSfx3_Max9(Code(0x90D0A3, 0xF));
        }
    }

    public static void Samus_MoveHandlerVerticalShinespark()  // 0x90D0AB
    {
        samus_contact_damage_index = 2;
        samus_hurt_flash_counter = 8;
        Samus_UpdateSpeedEchoPos();
        Samus_ShinesparkMove_Y();
        Samus_EndSuperJump();
        if (!SharedCode.Has(HackRule.FreeShinespark) && !Sign16(samus_health - 30) && (--samus_health & 0x8000) != 0)
            samus_health = 0;
    }

    public static void Samus_MoveHandler_Shinespark_Diag()  // 0x90D0D7
    {
        samus_contact_damage_index = 2;
        samus_hurt_flash_counter = 8;
        Samus_UpdateSpeedEchoPos();
        Samus_ShinesparkMove_X();
        Samus_ShinesparkMove_Y();
        Samus_EndSuperJump();
        if (!SharedCode.Has(HackRule.FreeShinespark) && !Sign16(samus_health - 30) && (--samus_health & 0x8000) != 0)
            samus_health = 0;
    }

    public static void Samus_MoveHandler_Shinespark_Horiz()  // 0x90D106
    {
        samus_contact_damage_index = 2;
        samus_hurt_flash_counter = 8;
        Samus_UpdateSpeedEchoPos();
        Samus_ShinesparkMove_X();
        Samus_EndSuperJump();
        if (!SharedCode.Has(HackRule.FreeShinespark) && !Sign16(samus_health - 30) && (--samus_health & 0x8000) != 0)
            samus_health = 0;
    }

    public static uint Samus_ClampSpeedHi(int amt, int val)
    {
        if (!Sign16((amt >> 16) - val))
            amt = val << 16 | amt & 0xffff;
        return (uint)amt;
    }

    public static void Samus_ShinesparkMove_X()  // 0x90D132
    {
        short v4;
        samus_shine_timer = 15;
        AddToHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), (uint)samus_y_accel << 16 | samus_y_subaccel);
        if (!Sign16(samus_x_extra_run_speed - 15))
            SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0xf0000);
        int amt = 0;
        if (samus_pose_x_dir == 4)
        {
            amt = (int)Samus_ClampSpeedHi(-Samus_CalcDisplacementMoveLeft(amt), 15);
            CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
            amt = cres.amt;
            if (cres.collision != 0)
            {
                samus_collision_flag = cres.collision;
                goto LABEL_18;
            }
            amt = -amt;
        }
        else
        {
            amt = (int)Samus_ClampSpeedHi(Samus_CalcDisplacementMoveRight(amt), 25);
            CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl(amt);
            amt = cres.amt;
            if (cres.collision != 0)
            {
                samus_collision_flag = cres.collision;
                goto LABEL_18;
            }
        }
        Samus_MoveRight_NoSolidColl(amt);
        Samus_AlignYPosSlope();
        LABEL_18:
        v4 = (short)(samus_x_pos - samus_prev_x_pos);
        if ((short)(samus_x_pos - samus_prev_x_pos) < 0)
        {
            if (Sign16(v4 + 15))
                samus_prev_x_pos = (ushort)(samus_x_pos + 15);
        }
        else if (!Sign16(v4 - 16))
            samus_prev_x_pos = (ushort)(samus_x_pos - 15);
    }

    public static void Samus_ShinesparkMove_Y()  // 0x90D1FF
    {
        samus_shine_timer = 15;
        AddToHiLo(Ptr(ref substate), Ptr(ref suit_pickup_light_beam_pos), (uint)samus_y_accel << 16 | samus_y_subaccel);
        AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), (uint)substate << 16 | suit_pickup_light_beam_pos);
        int amt = (int)Samus_ClampSpeedHi((int)((uint)samus_y_speed << 16 | samus_y_subspeed), Code(0x90D22F, 14));
        amt -= (int)((uint)extra_samus_y_displacement << 16 | extra_samus_y_subdisplacement);
        samus_collision_direction = 2;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl((int)Samus_ClampSpeedHi(amt, 15));
        amt = cres.amt;
        if (cres.collision != 0)
            samus_collision_flag = cres.collision;
        else
            Samus_MoveDown_NoSolidColl(-amt);
        if (Sign16(samus_y_pos - samus_prev_y_pos + Code(0x90D234, 14)))
            samus_prev_y_pos = (ushort)(samus_y_pos + 14);
    }

    public static byte Samus_EndSuperJump()  // 0x90D2BA
    {
        if (!Sign16(samus_health - Code(0x90D2BD, 30)) && samus_collision_flag == 0)
            return 0;
        if (samus_pose_x_dir == 4)
        {
            speed_echo_xspeed[0] = 32;
            speed_echo_xspeed[1] = 160;
            speed_echo_xpos[2] = 4;
        }
        else
        {
            speed_echo_xspeed[0] = 224;
            speed_echo_xspeed[1] = 96;
            speed_echo_xpos[2] = 0xfffc;
        }
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_x_extra_run_speed = 0;
        samus_x_extra_run_subspeed = 0;
        speed_boost_counter = 0;
        UNUSED_word_7E0B1A = 0;
        samus_y_dir = 0;
        samus_movement_handler = Low(Fn.Samus_MoveHandler_ShinesparkCrash);
        samus_draw_handler = Low(Fn.Samus_DrawHandler_EndOfShinespark);
        speed_echoes_index = 0;
        speed_echo_xpos[0] = samus_x_pos;
        speed_echo_xpos[1] = samus_x_pos;
        speed_echo_ypos[0] = samus_y_pos;
        speed_echo_ypos[1] = samus_y_pos;
        speed_echo_xspeed[2] = 0;
        samus_hurt_flash_counter = 0;
        QueueSfx1_Max6(Code(0x90D336, 0x35));
        QueueSfx3_Max6(Code(0x90D33D, 0x10));
        return 1;
    }

    public static void Samus_MoveHandler_ShinesparkCrash()
    {
        samus_shine_timer = 15;
        kSamus_MoveHandler_ShinesparkCrash[Within((byte)(speed_echoes_index >> 8), kSamus_MoveHandler_ShinesparkCrash.Length)]();
        for (int i = 2; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            Point16U pt = Projectile_SinLookup(speed_echo_xspeed[v1], (byte)speed_echoes_index);
            speed_echo_xpos[v1] = (ushort)(pt.x + samus_x_pos);
            speed_echo_ypos[v1] = (ushort)(pt.y + samus_y_pos);
        }
    }

    public static void Samus_MoveHandler_ShinesparkCrash_0()  // 0x90D383
    {
        ushort v0 = (ushort)(speed_echoes_index + 4);
        if (!Sign16(speed_echoes_index - 12))
            v0 |= 0x100;
        speed_echoes_index = v0;
    }

    public static void Samus_MoveHandler_ShinesparkCrash_1()  // 0x90D396
    {
        if (SharedCode.Has(HackRule.ShortShinesparkCrash))
        {
            speed_echoes_index = (ushort)((byte)speed_echoes_index | 0x200);
            return;
        }
        speed_echo_xspeed[0] = (byte)((byte)speed_echo_xpos[2] + (byte)speed_echo_xspeed[0]);
        speed_echo_xspeed[1] = (byte)((byte)speed_echo_xpos[2] + (byte)speed_echo_xspeed[1]);
        speed_echo_ypos[2] += 4;
        if (!Sign16(speed_echo_ypos[2] - 128))
            speed_echoes_index = (ushort)((byte)speed_echoes_index | 0x200);
    }

    public static void Samus_MoveHandler_ShinesparkCrash_2()  // 0x90D3CC
    {
        speed_echoes_index -= 4;
        if ((byte)speed_echoes_index == 0)
        {
            samus_movement_handler = Low(Fn.Samus_MoveHandler_ShinesparkCrashEchoCircle);
            timer_for_shinesparks_startstop = 30;
            speed_echoes_index = 0;
            speed_echo_xspeed[0] = 0;
            speed_echo_xspeed[1] = 0;
        }
    }

    public static void Samus_MoveHandler_ShinesparkCrashEchoCircle()  // 0x90D3F3
    {
        samus_shine_timer = 15;
        bool v0 = (--timer_for_shinesparks_startstop & 0x8000) != 0;
        if (timer_for_shinesparks_startstop == 0 || v0)
        {
            samus_movement_handler = Low(Fn.Samus_MoveHandler_ShinesparkCrashFinish);
            samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        }
    }

    private static readonly ConstTable<byte> kShinesparkCrashFinish_Tab0 = Table<byte>([
        0, 0x80, 0, 0x80, 0x40, 0xc0, 0x40, 0xc0, 0xe0, 0x60, 0x20, 0xa0,
    ], at: 0x90D4C6);
    public static void Samus_MoveHandler_ShinesparkCrashFinish()  // 0x90D40D
    {
        speed_echoes_index = 0;
        if (Sign16(projectile_counter - 5))
        {
            if (Sign16(projectile_counter - 4))
            {
                ++projectile_counter;
                speed_echo_xspeed[2] = 64;
                speed_echo_xpos[2] = samus_x_pos;
                speed_echo_ypos[2] = samus_y_pos;
                projectile_type[3] = addr_loc_908029;
                InitializeShinesparkEchoOrSpazerSba(6);
                projectile_bomb_pre_instructions[3] = Low(Fn.ProjPreInstr_SpeedEcho);
                projectile_variables[3] = kShinesparkCrashFinish_Tab0[(ushort)(2 * (samus_pose - 201))];
                projectile_bomb_x_speed[3] = 0;
            }
            ++projectile_counter;
            speed_echo_xspeed[3] = 64;
            speed_echo_xpos[3] = samus_x_pos;
            speed_echo_ypos[3] = samus_y_pos;
            projectile_type[4] = addr_loc_908029;
            InitializeShinesparkEchoOrSpazerSba(8);
            projectile_bomb_pre_instructions[4] = Low(Fn.ProjPreInstr_SpeedEcho);
            projectile_variables[4] = kShinesparkCrashFinish_Tab0[(ushort)(2 * (samus_pose - 201)) + 1];
            projectile_bomb_x_speed[4] = 0;
        }
        cooldown_timer = 0;
        samus_shine_timer = 1;
        if (samus_pose_x_dir == 4)
            samus_new_pose_transitional = 2;
        else
            samus_new_pose_transitional = 1;
        samus_hurt_switch_index = 2;
        substate = 0;
        suit_pickup_light_beam_pos = 0;
    }

    public static void ProjPreInstr_SpeedEcho(ushort k)  // 0x90D4D2
    {
        short v3;
        ushort v4;
        short v5;
        int v1 = k >> 1;
        projectile_bomb_x_speed[v1] += 8;
        Point16U pt = Projectile_SinLookup(projectile_variables[v1], (byte)projectile_bomb_x_speed[v1]);
        ushort v2 = (ushort)(pt.x + samus_x_pos);
        *(ushort*)((byte*)Ptr(ref speed_echoes_index) + k) = (ushort)(pt.x + samus_x_pos);
        projectile_x_pos[v1] = v2;
        v3 = (short)(v2 - layer1_x_pos);
        if (v3 < 0 || !Sign16(v3 - 256) || After(v4 = (ushort)(pt.y + samus_y_pos), After(speed_echo_xpos[v1 + 3] = (ushort)(pt.y + samus_y_pos), After(projectile_y_pos[v1] = v4, After(v5 = (short)(v4 - layer1_y_pos), v5 < 0)))) || !Sign16(v5 - 256))
        {
            speed_echo_ypos[v1 + 3] = 0;
            *(ushort*)((byte*)Ptr(ref speed_echoes_index) + k) = 0;
            speed_echo_xpos[v1 + 3] = 0;
            ClearProjectile(k);
        }
    }

    public static byte Hdmaobj_CrystalFlash()  // 0x90D5A2
    {
        int v1;
        if (Sign16(game_state - 40))
            if (joypad1_lastkeys != (button_config_shoot_x | 0x430))
                return 1;
        if (samus_y_speed != 0 || samus_y_subspeed != 0 || !Sign16(samus_health - 51) || samus_reserve_health != 0 || Sign16(samus_missiles - 10) || Sign16(samus_super_missiles - 10) || Sign16(samus_power_bombs - 10))
            return 1;
        v1 = samus_pose_x_dir == 4 ? kPose_D4_FaceL_CrystalFlash : kPose_D3_FaceR_CrystalFlash;
        samus_pose = (ushort)v1;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        if (samus_movement_type != 27)
            return 1;
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_movement_handler = Low(Fn.SamusMoveHandler_CrystalFlashStart);
        if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            samus_input_handler = Low(Fn.nullsub_152);
        timer_for_shinesparks_startstop = 9;
        which_item_to_pickup = 0;
        substate = 10;
        suit_pickup_light_beam_pos = 0;
        *(ushort*)Ptr(ref suit_pickup_color_math_R) = 0;
        timer_for_shine_timer = 7;
        special_samus_palette_frame = 0;
        samus_shine_timer = 1;
        *(ushort*)Ptr(ref suit_pickup_color_math_B) = 1;
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        knockback_dir = 0;
        return 0;
    }

    public static void SamusMoveHandler_CrystalFlashStart()  // 0x90D678
    {
        samus_y_pos -= 2;
        if ((--timer_for_shinesparks_startstop & 0x8000) != 0)
        {
            samus_anim_frame_timer = 3;
            samus_anim_frame = 6;
            *(ushort*)Ptr(ref suit_pickup_color_math_R) = samus_y_pos;
            samus_movement_handler = Low(Fn.SamusMoveHandler_CrystalFlashMain);
            samus_invincibility_timer = 0;
            samus_knockback_timer = 0;
            QueueSfx3_Max15(1);
            power_bomb_flag = 0;
            power_bomb_explosion_x_pos = samus_x_pos;
            power_bomb_explosion_y_pos = samus_y_pos;
            EnableHdmaObjects();
            SpawnCrystalFlashHdmaObjs();
        }
    }

    public static void SamusMoveHandler_CrystalFlashMain()
    {
        kSamusMoveHandler_CrystalFlashMainFuncs[Within(which_item_to_pickup, kSamusMoveHandler_CrystalFlashMainFuncs.Length)]();
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
    }

    public static void SamusMoveHandler_CrystalFlashMain_0()  // 0x90D6E3
    {
        if ((nmi_frame_counter_word & 7) == 0)
        {
            --samus_missiles;
            Samus_RestoreHealth(0x32);
            bool v0 = (short)(substate - 1) < 0;
            if (--substate == 0 || v0)
            {
                substate = 10;
                ++which_item_to_pickup;
            }
        }
    }

    public static void SamusMoveHandler_CrystalFlashMain_1()  // 0x90D706
    {
        if ((nmi_frame_counter_word & 7) == 0)
        {
            --samus_super_missiles;
            Samus_RestoreHealth(0x32);
            bool v0 = (short)(substate - 1) < 0;
            if (--substate == 0 || v0)
            {
                substate = 10;
                ++which_item_to_pickup;
            }
        }
    }

    public static void SamusMoveHandler_CrystalFlashMain_2()  // 0x90D729
    {
        if ((nmi_frame_counter_word & 7) == 0)
        {
            --samus_power_bombs;
            Samus_RestoreHealth(0x32);
            bool v0 = (short)(substate - 1) < 0;
            if (--substate == 0 || v0)
            {
                samus_movement_handler = Low(Fn.kSamusMoveHandler_CrystalFlashFinish);
                samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
                samus_anim_frame_timer = 3;
                samus_anim_frame = 12;
            }
        }
    }

    public static void kSamusMoveHandler_CrystalFlashFinish()  // 0x90D75B
    {
        if (samus_y_pos != *(ushort*)Ptr(ref suit_pickup_color_math_R))
            ++samus_y_pos;
        if (samus_movement_type == 0)
        {
            power_bomb_flag = 0;
            samus_shine_timer = 0xffff;
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
            if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            {
                samus_input_handler = Low(Fn.Samus_InputHandler_E913);
                samus_invincibility_timer = 0;
                samus_knockback_timer = 0;
            }
        }
    }

    public static void ProjPreInstr_PlasmaSba(ushort k)  // 0x90D793
    {
        short v3;
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            ClearProjectile(k);
        else
        {
            cooldown_timer = 2;
            flare_counter = 0;
            Point16U pt = Projectile_SinLookup(projectile_variables[v1], projectile_bomb_x_speed[v1]);
            projectile_x_pos[v1] = (ushort)(pt.x + samus_x_pos);
            projectile_y_pos[v1] = (ushort)(pt.y + samus_y_pos);
            projectile_variables[v1] = (byte)(used_for_sba_attacksB60 + projectile_variables[v1]);
            v3 = (short)(2 * projectile_bomb_y_speed[v1]);
            if (v3 != 0)
            {
                if (v3 == 2)
                    ProjPreInstr_PlasmaSbaFunc_1(k);
                else
                {
                    if (v3 != 4)
                    {
                        Unreachable();
                        while (true)
                        { }
                    }
                    ProjPreInstr_PlasmaSbaFunc_2(k);
                }
            }
            else
                ProjPreInstr_PlasmaSbaFunc_0(k);
        }
    }

    public static void ProjPreInstr_PlasmaSbaFunc_0(ushort j)  // 0x90D7E1
    {
        int v1 = j >> 1;
        ushort v2 = (byte)(projectile_bomb_x_speed[v1] + 4);
        projectile_bomb_x_speed[v1] = v2;
        if (!Sign16(v2 - 192))
            projectile_bomb_y_speed[v1] = 1;
    }

    public static void ProjPreInstr_PlasmaSbaFunc_1(ushort j)  // 0x90D7FA
    {
        int v1 = j >> 1;
        ushort v2 = (byte)(projectile_bomb_x_speed[v1] - 4);
        projectile_bomb_x_speed[v1] = v2;
        if (Sign16(v2 - 45))
            projectile_bomb_y_speed[v1] = 2;
    }

    public static void ProjPreInstr_PlasmaSbaFunc_2(ushort j)  // 0x90D813
    {
        int v1 = j >> 1;
        if (Sign16(projectile_x_pos[v1] - layer1_x_pos + 32) || !Sign16(projectile_x_pos[v1] - layer1_x_pos - 288) || Sign16(projectile_y_pos[v1] - layer1_y_pos - 16) || !Sign16(projectile_y_pos[v1] - layer1_y_pos - 256))
            ClearProjectile(j);
        else
            projectile_bomb_x_speed[v1] = (byte)(projectile_bomb_x_speed[v1] + 4);
    }

    public static void ProjPreInstr_SpreadBomb(ushort k)  // 0x90D8F7
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
        {
            ClearProjectile(k);
            return;
        }
        Bomb_Func2();
        if (projectile_variables[v1] != 0)
        {
            AddToHiLo(&projectile_bomb_y_speed[v1], &projectile_timers[v1], (uint)samus_y_accel << 16 | samus_y_subaccel);
            AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)projectile_bomb_y_speed[v1] << 16 | projectile_timers[v1]);
            if ((BlockCollSpreadBomb(k) & 1) != 0)
            {
                AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)-(projectile_bomb_y_speed[v1] << 16 | projectile_timers[v1]));
                if ((projectile_bomb_y_speed[v1] & 0x8000) != 0)
                {
                    projectile_bomb_y_speed[v1] = 0;
                    projectile_y_radius[v1] = 0;
                }
                else
                {
                    projectile_timers[v1] = kBombSpread_Tab3[v1 - 5];
                    projectile_bomb_y_speed[v1] = projectile_unk_A[v1];
                }
                return;
            }
            ushort t = projectile_bomb_x_speed[v1];
            if ((t & 0x8000) != 0)
                AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)-((short)(t & 0x7fff) << 8));
            else
                AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)((short)t << 8));
        }
        if ((BlockCollSpreadBomb(k) & 1) != 0)
        {
            ushort t = projectile_bomb_x_speed[v1];
            projectile_bomb_x_speed[v1] ^= 0x8000;
            if ((t & 0x8000) == 0)
                AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)-((short)t << 8));
            else
                AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)((short)(t & 0x7fff) << 8));
        }
    }

    public static void ProjPreInstr_WaveSba(ushort k)  // 0x90DA08
    {
        int v1 = k >> 1;
        bool v2;
        bool v3;
        if ((projectile_dir[v1] & 0xF0) != 0 || After(v2 = projectile_bomb_y_speed[v1] == 1, After(v3 = (short)(projectile_bomb_y_speed[v1] - 1) < 0, After(--projectile_bomb_y_speed[v1], v2))) || v3)
        {
            QueueSfx1_Max6(0x29);
            ClearProjectile(k);
            return;
        }
        ushort R34 = projectile_bomb_x_speed[v1];
        v2 = projectile_timers[v1]-- == 1;
        if (v2)
        {
            projectile_timers[v1] = 4;
            SpawnProjectileTrail(k);
            k = projectile_index;
        }
        if ((short)(samus_x_pos - projectile_x_pos[v1]) < 0)
        {
            if (!Sign16(projectile_bomb_x_speed[v1] + 2047))
                projectile_bomb_x_speed[v1] -= 64;
        }
        else if (Sign16(projectile_bomb_x_speed[v1] - 2048))
            projectile_bomb_x_speed[v1] += 64;
        AddToHiLo(&projectile_x_pos[v1], &projectile_bomb_x_subpos[v1], (uint)((short)projectile_bomb_x_speed[v1] << 8));
        if ((short)(samus_y_pos - projectile_y_pos[v1]) < 0)
        {
            if (!Sign16(projectile_variables[v1] + 2047))
                projectile_variables[v1] -= 64;
        }
        else if (Sign16(projectile_variables[v1] - 2048))
            projectile_variables[v1] += 64;
        AddToHiLo(&projectile_y_pos[v1], &projectile_bomb_y_subpos[v1], (uint)((short)projectile_variables[v1] << 8));
        if (k == 6)
            if ((projectile_bomb_x_speed[3] & 0x8000) != 0)
            {
                if ((R34 & 0x8000) == 0)
                    QueueSfx1_Max6(0x28);
            }
            else if ((R34 & 0x8000) != 0)
                QueueSfx1_Max6(0x28);
        cooldown_timer = 2;
        flare_counter = 0;
    }

    public static void BombSpread()  // 0x90D849
    {
        if (bomb_functions[0] != Low(Fn.ProjPreInstr_SpreadBomb))
        {
            ushort v0 = 10;
            do
            {
                int v1 = v0 >> 1;
                projectile_type[v1] = 0x8500;
                projectile_dir[v1] = 0;
                projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_SpreadBomb);
                InitializeInstrForMissile(v0);
                projectile_x_pos[v1] = samus_x_pos;
                projectile_bomb_x_subpos[v1] = 0;
                projectile_y_pos[v1] = samus_y_pos;
                projectile_bomb_y_subpos[v1] = 0;
                int v2 = (ushort)(v0 - 10) >> 1;
                projectile_bomb_x_speed[v1] = kBombSpread_Tab1[v2];
                projectile_timers[v1] = kBombSpread_Tab3[v2];
                ushort v3 = (ushort)-(short)(kBombSpread_Tab2[v2] + (bomb_spread_charge_timeout_counter >> 6 & 3));
                projectile_bomb_y_speed[v1] = v3;
                projectile_unk_A[v1] = v3;
                projectile_variables[v1] = kBombSpread_Tab0[v2];
                v0 += 2;
            }
            while ((short)(v0 - 20) < 0);
            bomb_counter = 5;
            cooldown_timer = kNonBeamProjectileCooldowns[(byte)(projectile_type[5] >> 8) & 0xF];
            bomb_spread_charge_timeout_counter = 0;
            flare_counter = 0;
        }
    }

    public static void ProjPreInstr_SpazerSba(ushort k)
    {
        int v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            kProjPreInstr_SpazerSba_FuncsA[Within(v1, kProjPreInstr_SpazerSba_FuncsA.Length)](k);
        else
        {
            int v2 = k >> 1;
            if (projectile_timers[v2]-- == 1)
            {
                projectile_timers[v2] = 4;
                SpawnProjectileTrail(k);
                k = projectile_index;
            }
            int v4 = k >> 1;
            Point16U pt = Projectile_SinLookup(projectile_variables[v4], projectile_bomb_x_speed[v4]);
            projectile_x_pos[v4] = (ushort)(pt.x + samus_x_pos);
            kProjPreInstr_SpazerSba_FuncsB[Within(projectile_unk_A[v4] >> 1, kProjPreInstr_SpazerSba_FuncsB.Length)](k, pt.y);
            cooldown_timer = 2;
            flare_counter = 0;
        }
    }

    public static void ProjPreInstr_SpazerSba_FuncA_0(ushort k)  // 0x90DB57
    {
        ClearProjectile(k);
        ClearProjectile(4);
    }

    public static void ProjPreInstr_SpazerSba_FuncA_1(ushort k)  // 0x90DB66
    {
        ClearProjectile(k);
        ClearProjectile(6);
    }

    public static void ProjPreInstr_SpazerSba_FuncA_2(ushort k)  // 0x90DB75
    {
        ClearProjectile(k);
        ClearProjectile(0);
    }

    public static void ProjPreInstr_SpazerSba_FuncA_3(ushort k)  // 0x90DB84
    {
        ClearProjectile(k);
        ClearProjectile(2);
    }

    private static readonly ConstTable<short> kProjPreInstr_SpazerSba_Yspeed = Table<short>([2, -2, 2, -2], at: 0x90DBC7);
    public static void ProjPreInstr_SpazerSba_FuncB_0(ushort j, ushort r22)  // 0x90DB93
    {
        int v1 = j >> 1;
        projectile_y_pos[v1] = (ushort)(r22 + samus_y_pos);
        ushort v2 = (byte)((byte)projectile_bomb_y_speed[v1] + (byte)projectile_variables[v1]);
        projectile_variables[v1] = v2;
        if (v2 == 128)
        {
            projectile_bomb_x_speed[v1] = 160;
            projectile_bomb_y_speed[v1] = (ushort)kProjPreInstr_SpazerSba_Yspeed[v1];
            projectile_dir[v1] = 0;
            projectile_unk_A[v1] = 2;
        }
    }

    private static readonly ConstTable<short> kSpazerProjectileYSpeed = Table<short>([-2, 2, -2, 2], at: 0x90DC28);
    public static void ProjPreInstr_SpazerSba_FuncB_1(ushort j, ushort r22)  // 0x90DBCF
    {
        ushort v1 = (ushort)(r22 + samus_y_pos - 114);
        int v2 = j >> 1;
        projectile_y_pos[v2] = v1;
        if (Sign16(v1 - layer1_y_pos - 16))
            FireEndOfSpazerSba(j);
        else
        {
            projectile_variables[v2] = (byte)((byte)projectile_bomb_y_speed[v2] + (byte)projectile_variables[v2]);
            ushort v3 = (ushort)(projectile_bomb_x_speed[v2] - 5);
            projectile_bomb_x_speed[v2] = v3;
            if (v3 == 0)
            {
                projectile_bomb_y_speed[v2] = (ushort)kSpazerProjectileYSpeed[v2];
                projectile_variables[v2] = (byte)(projectile_variables[v2] + 0x80);
                projectile_unk_A[v2] = 4;
                if (j == 0)
                    QueueSfx1_Max6(0x26);
            }
        }
    }

    public static void ProjPreInstr_SpazerSba_FuncB_2(ushort j, ushort r22)  // 0x90DC30
    {
        int v2;
        ushort v3;
        ushort v1 = (ushort)(r22 + samus_y_pos - 114);
        projectile_y_pos[j >> 1] = v1;
        if (Sign16(v1 - layer1_y_pos - 16) || After(v2 = j >> 1, After(projectile_variables[v2] = (byte)((byte)projectile_bomb_y_speed[v2] + (byte)projectile_variables[v2]), After(v3 = (ushort)(projectile_bomb_x_speed[v2] + 5), After(projectile_bomb_x_speed[v2] = v3, !Sign16(v3 - 96))))))
            FireEndOfSpazerSba(j);
    }

    private static readonly ConstTable<short> kFireEndOfSpazerSba = Table<short>([16, 16, -16, -16], at: 0x90DC94);
    public static void FireEndOfSpazerSba(ushort j)  // 0x90DC67
    {
        int v1 = j >> 1;
        projectile_x_pos[v1] += (ushort)kFireEndOfSpazerSba[v1];
        projectile_dir[v1] = 5;
        projectile_timers[v1] = 4;
        projectile_bomb_pre_instructions[v1] = Low(Fn.ProjPreInstr_EndOfSpazerSba);
        if ((short)(j - 4) < 0)
        {
            projectile_type[j >> 1] = 0x8024;
            InitializeShinesparkEchoOrSpazerSba(j);
        }
    }

    public static void ProjPreInstr_EndOfSpazerSba(ushort k)  // 0x90DC9C
    {
        int v1 = 0;
        int v3 = 0;
        ushort v4 = 0;
        v1 = k >> 1;
        if ((projectile_dir[v1] & 0xF0) != 0)
            goto LABEL_2;
        if (projectile_timers[v1]-- == 1)
        {
            projectile_timers[v1] = 4;
            SpawnProjectileTrail(k);
            k = projectile_index;
        }
        v3 = k >> 1;
        v4 = (ushort)(projectile_y_pos[v3] + 8);
        projectile_y_pos[v3] = v4;
        if (!!Sign16(v4 - layer1_y_pos - 248))
            goto else_1;
        LABEL_2:
        ClearProjectile(k);
        goto end_1;
        else_1:
        ;
        cooldown_timer = 2;
        flare_counter = 0;
        end_1:
        ;
    }

    public static void Samus_HandleHudSpecificBehaviorAndProjs()
    {
        if (samus_pose == kPose_00_FaceF_Powersuit || samus_pose == kPose_9B_FaceF_VariaGravitySuit || After(Do(&Samus_HandleCooldown), After(Do(&HandleSwitchingHudSelection), After(Do(kHandleHudSpecificBehaviorAndProjs[samus_movement_type]), time_is_frozen_flag == 0))))
            HandleProjectile();
    }

    private static readonly delegate*<void>[] kHudSelectionHandler_Normal =
    [
        &HudSelectionHandler_NothingOrPowerBombs, &HudSelectionHandler_MissilesOrSuperMissiles,
        &HudSelectionHandler_MissilesOrSuperMissiles, &HudSelectionHandler_NothingOrPowerBombs,
        &HudSelectionHandler_Grappling, &HudSelectionHandler_Xray, &HudSelectionHandler_TurningAround,
    ];
    public static void HudSelectionHandler_Normal()  // 0x90DD3D
    {
        ushort v0;
        if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Inactive))
        {
            if (time_is_frozen_flag != 0)
                v0 = 10;
            else
                v0 = (ushort)(2 * hud_item_index);
        }
        else
            v0 = 8;
        kHudSelectionHandler_Normal[Within(v0 >> 1, kHudSelectionHandler_Normal.Length)]();
    }

    public static void HudSelectionHandler_Grappling()  // 0x90DD6F
    {
        GrappleBeamHandler();
    }

    public static void HudSelectionHandler_TurningAround()  // 0x90DD74
    {
        if (new_projectile_direction_changed_pose != 0)
            HudSelectionHandler_Normal();
        else if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive))
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
    }

    private static readonly ConstTable<byte> byte_90DDAA = Table<byte>([0, 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 1], at: 0x90DDAA);
    public static void HudSelectionHandler_CrouchEtcTrans()  // 0x90DD8C
    {
        if (!Sign16(samus_pose - kPose_F1_FaceR_CrouchTrans_AimU))
            goto LABEL_4;
        if (!Sign16(samus_pose - kPose_DB))
            return;
        if (byte_90DDAA[(ushort)(samus_pose - 53)] == 0)
            goto else_1;
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive))
        {
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
            HudSelectionHandler_Normal();
        }
        goto end_1;
        else_1:
        ;
        LABEL_4:
        HudSelectionHandler_Normal();
        end_1:
        ;
    }

    public static void HudSelectionHandler_JumpEtc()  // 0x90DDB6
    {
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive))
        {
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
            HudSelectionHandler_Normal();
        }
    }

    public static void HudSelectionHandler_Xray()  // 0x90DDC8
    {
        if ((button_config_run_b & joypad1_lastkeys) != 0)
            XrayRunHandler();
        else
            HudSelectionHandler_NothingOrPowerBombs();
    }

    public static void HudSelectionHandler_GrabbedByDraygon()  // 0x90DDD8
    {
        if (samus_pose == (kPose_DB | kPose_04_FaceL_AimU))
            HudSelectionHandler_MorphBall();
        else
            HudSelectionHandler_Normal();
    }

    public static void Samus_HitInterruption()
    {
        if (samus_knockback_timer != 0)
        {
            if (Sign16(debug_invincibility - 7))
            {
                if (time_is_frozen_flag == 0 && knockback_dir == 0)
                    if ((kSamusHitInterrupts[Within(samus_movement_type, kSamusHitInterrupts.Length)]() & 1) != 0)
                        samus_special_transgfx_index = 1;
            }
            else
            {
                samus_invincibility_timer = 0;
                samus_knockback_timer = 0;
            }
        }
        else if (knockback_dir != 0)
        {
            if (samus_movement_type == kPose_0A_MoveL_NoAim)
            {
                if (!Sign16(flare_counter - 16))
                    QueueSfx1_Max6(0x41);
                if (samus_pose_x_dir == 4)
                    samus_new_pose_transitional = kPose_2A_FaceL_Fall;
                else
                    samus_new_pose_transitional = kPose_29_FaceR_Fall;
            }
            else
            {
                if (samus_hurt_switch_index == 3)
                {
                    samus_hurt_switch_index = 8;
                    return;
                }
                samus_new_pose_transitional = samus_pose;
            }
            samus_hurt_switch_index = 1;
        }
        else if (bomb_jump_dir != 0)
            SetupBombJump();
    }

    public static byte Samus_HitInterrupt_Shinespark()  // 0x90DEBA
    {
        if (samus_pose == kPose_E8_FaceR_Drained_CrouchFalling || samus_pose == kPose_E9_FaceL_Drained_CrouchFalling)
        {
            samus_anim_frame_timer = 17;
            samus_anim_frame = 26;
        }
        samus_special_transgfx_index = 0;
        knockback_dir = 0;
        return 0;
    }

    public static byte Samus_HitInterrupt_KnockbackGrapple()  // 0x90DEDD
    {
        samus_special_transgfx_index = 0;
        return 0;
    }

    public static byte Samus_HitInterrupt_Turning()  // 0x90DEE2
    {
        samus_special_transgfx_index = 0;
        knockback_dir = 0;
        return 0;
    }

    public static byte Samus_HitInterrupt_Falling()  // 0x90DEEA
    {
        if (frame_handler_gamma != Low(Fn.Samus_Func9))
            return Samus_HitInterrupt_Stand();
        samus_special_transgfx_index = 0;
        knockback_dir = 0;
        return 0;
    }

    public static byte Samus_HitInterrupt_Stand()  // 0x90DEFA
    {
        if (samus_pose_x_dir == 4)
            samus_new_pose_interrupted = 84;
        else
            samus_new_pose_interrupted = 83;
        return 1;
    }

    public static byte Samus_HitInterrupt_Ball()  // 0x90DF15
    {
        samus_new_pose_interrupted = samus_pose;
        return 1;
    }

    public static byte Samus_HitInterrupt_Unused()  // 0x90DF1D
    {
        if (samus_pose_x_dir == 4)
            samus_new_pose_interrupted = 52;
        else
            samus_new_pose_interrupted = 51;
        return 1;
    }

    public static void Samus_MoveHandler_Knockback()
    {
        kSamus_MoveHandler_Knockback[Within(knockback_dir, kSamus_MoveHandler_Knockback.Length)]();
        input_to_pose_calc = 0;
    }

    public static void Samus_MoveHandler_Knockback_0()  // 0x90DF50
    {
        InvalidInterrupt_Crash();
    }

    public static void Samus_MoveHandler_Knockback_Up()  // 0x90DF53
    {
        Samus_BombJumpRisingXMovement_();
        Samus_MoveY_WithSpeedCalc();
        Samus_ClearMoveVars();
    }

    public static void Samus_MoveHandler_Knockback_3()  // 0x90DF5D
    {
        Samus_MoveY_WithSpeedCalc();
        Samus_ClearMoveVars();
    }

    public static void Samus_MoveHandler_Knockback_Down()  // 0x90DF64
    {
        Samus_BombJumpRisingXMovement_();
        Samus_Move_NoSpeedCalc_Y();
        Samus_ClearMoveVars();
    }

    public static void Samus_ClearMoveVars()  // 0x90DF6E
    {
        if (samus_collision_flag != 0)
        {
            samus_x_accel_mode = 0;
            samus_collides_with_solid_enemy = 0;
            samus_is_falling_flag = 0;
            UNUSED_word_7E0B1A = 0;
            UNUSED_word_7E0B2A = 0;
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 0;
            UNUSED_word_7E0B38 = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            Samus_AlignBottomWithPrevPose();
        }
    }

    public static void SetupBombJump()
    {
        if ((byte)(bomb_jump_dir >> 8) == 0)
            if ((kSetupBombJump[Within(samus_movement_type, kSetupBombJump.Length)]() & 1) != 0)
                samus_special_transgfx_index = 3;
    }

    public static byte SetupBombJump_StandCrouch()  // 0x90DFED
    {
        if (time_is_frozen_flag == 0)
            return SetupBombJump_1();
        bomb_jump_dir = 0;
        return 0;
    }

    public static byte SetupBombJump_1()  // 0x90DFF7
    {
        if (samus_pose_x_dir == 4)
            samus_new_pose_interrupted = kPose_52_FaceL_Jump_NoAim_MoveF;
        else
            samus_new_pose_interrupted = kPose_51_FaceR_Jump_NoAim_MoveF;
        return 1;
    }

    public static byte SetupBombJump_4()  // 0x90E012
    {
        samus_new_pose_interrupted = samus_pose;
        return 1;
    }

    public static byte SetupBombJump_2()  // 0x90E01A
    {
        samus_input_handler = Low(Fn.Samus_InputHandler_E913);
        return SetupBombJump_1A();
    }

    public static byte SetupBombJump_1A()  // 0x90E020
    {
        bomb_jump_dir = 0;
        return 0;
    }

    public static void Samus_MoveHandler_BombJumpStart()  // 0x90E025
    {
        Samus_InitBombJump();
        samus_movement_handler = Low(Fn.Samus_MoveHandler_BombJumpMain);
        input_to_pose_calc = 0;
    }

    public static void Samus_MoveHandler_BombJumpMain()
    {
        if (bomb_jump_dir != 0)
            kSamus_MoveHandler_BombJumpMain[Within((byte)bomb_jump_dir, kSamus_MoveHandler_BombJumpMain.Length)]();
        else
            Samus_MoveHandler_BombJumpFunc1();
    }

    public static void Samus_HorizontalBombJump()  // 0x90E04C
    {
        Samus_BombJumpRisingXMovement_();
        Samus_BombJumpRisingYMovement_();
        if (samus_y_dir == Code(0x90E055, 2) || After(Do(&Samus_MoveY_WithSpeedCalc), samus_collision_flag) != 0)
            Samus_MoveHandler_BombJumpFunc1();
    }

    public static void Samus_VerticalBombJump()  // 0x90E066
    {
        Samus_BombJumpRisingYMovement_();
        if (samus_y_dir == 2 || After(Do(&Samus_MoveY_WithSpeedCalc), samus_collision_flag) != 0)
            Samus_MoveHandler_BombJumpFunc1();
    }

    public static void Samus_MoveHandler_BombJumpFunc1()  // 0x90E07D
    {
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            samus_input_handler = Low(Fn.Samus_InputHandler_E913);
        bomb_jump_dir = 0;
    }

    public static void CallFrameHandlerGamma(uint ea)
    {
        switch (ea)
        {
            case Fn.Samus_Func1: Samus_Func1(); return;
            case Fn.Samus_Func2: Samus_Func2(); return;
            case Fn.Samus_Func3: Samus_Func3(); return;
            case Fn.DrawTimer_: DrawTimer_(); return;
            case Fn.Samus_PushOutOfRidleysWay: Samus_PushOutOfRidleysWay(); return;
            case Fn.Samus_Func4: Samus_Func4(); return;
            case Fn.Samus_GrabbedByDraygonFrameHandler: Samus_GrabbedByDraygonFrameHandler(); return;
            case Fn.nullsub_151: return;
            case Fn.Samus_Func7: Samus_Func7(); return;
            case Fn.Samus_Func9: Samus_Func9(); return;
            case Fn.nullsub_152: return;
            default: Unreachable(); break;
        }
    }

    public static void RunFrameHandlerGamma()  // 0x90E097
    {
        CallFrameHandlerGamma((uint)(frame_handler_gamma | 0x900000));
    }

    public static void Samus_Func1()  // 0x90E09B
    {
        if (samus_pose == kPose_E9_FaceL_Drained_CrouchFalling && !Sign16(samus_anim_frame - 8) && (joypad1_newkeys & kButton_Up) != 0)
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 13;
            frame_handler_gamma = Low(Fn.nullsub_152);
        }
    }

    public static void Samus_Func2()  // 0x90E0C5
    {
        if (!Sign16(samus_anim_frame - 8) && Sign16(samus_anim_frame - 12) && (joypad1_newkeys & kButton_Up) != 0)
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 18;
        }
    }

    public static void Samus_Func3()  // 0x90E0E6
    {
        if ((ProcessTimer() & 1) != 0)
        {
            game_state = kGameState_35_TimeUp;
            for (int i = 510; i >= 0; i -= 2)
                target_palettes[i >> 1] = 0x7FFF;
            frame_handler_gamma = Low(Fn.DrawTimer_);
            DisablePaletteFx();
        }
        if (timer_status != 0)
            DrawTimer();
    }

    public static void DrawTimer_()  // 0x90E114
    {
        DrawTimer();
    }

    public static void Samus_SetPushedOutOfCeresRidley()  // 0x90E119
    {
        samus_movement_handler = Low(Fn.nullsub_152);
        frame_handler_gamma = Low(Fn.Samus_PushOutOfRidleysWay);
    }

    public static void Samus_PushOutOfRidleysWay()  // 0x90E12E
    {
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_54_FaceL_Knockback;
        else
            samus_pose = kPose_53_FaceR_Knockback;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_y_pos -= (ushort)(21 - samus_y_radius);
        if (Sign16(samus_x_pos - layer1_x_pos - 128))
            samus_var62 = 1;
        else
            samus_var62 = 2;
        samus_y_speed = 5;
        samus_y_subspeed = 0;
        bomb_jump_dir = 0;
        frame_handler_gamma = Low(Fn.Samus_Func4);
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        ProcessTimer();
        if (timer_status != 0)
            DrawTimer();
    }

    private static readonly delegate*<void>[] off_90E1F7 = [null, &Samus_Func5, &Samus_Func6];
    public static void Samus_Func4()  // 0x90E1C8
    {
        if (samus_new_pose == kPose_4F_FaceL_Dmgboost || samus_new_pose == kPose_50_FaceR_Dmgboost)
        {
            samus_new_pose = 0xffff;
            samus_momentum_routine_index = 0;
        }
        off_90E1F7[Within(samus_var62, off_90E1F7.Length)]();
        input_to_pose_calc = 0;
        ProcessTimer();
        if (timer_status != 0)
            DrawTimer();
    }

    public static void Samus_Func5()  // 0x90E1FD
    {
        Samus_BombJumpFallingXMovement_();
        if (samus_collision_flag != 0)
        {
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
            frame_handler_gamma = Low(Fn.Samus_Func3);
            samus_var62 = 0;
            Samus_ClearMoveVars();
        }
        else
            Samus_BombJumpFallingYMovement_();
    }

    public static void Samus_Func6()  // 0x90E21C
    {
        Samus_BombJumpFallingXMovement_();
        if (samus_collision_flag != 0)
        {
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
            frame_handler_gamma = Low(Fn.Samus_Func3);
            samus_var62 = 0;
            Samus_ClearMoveVars();
        }
        else
            Samus_BombJumpFallingYMovement_();
    }

    public static void Samus_GrabbedByDraygonFrameHandler()  // 0x90E2A1
    {
        if (grapple_beam_function == Low(Fn.GrappleBeamFunc_ConnectedLockedInPlace))
        {
            samus_new_pose = 0xffff;
            samus_momentum_routine_index = 0;
        }
        if ((joypad1_newkeys & (kButton_Up | kButton_Down | kButton_Left | kButton_Right)) != 0 && (joypad1_newkeys & (kButton_Up | kButton_Down | kButton_Left | kButton_Right)) != suit_pickup_light_beam_pos)
        {
            suit_pickup_light_beam_pos = (ushort)(joypad1_newkeys & (kButton_Up | kButton_Down | kButton_Left | kButton_Right));
            if ((short)(++substate - 60) >= 0)
                Samus_ReleaseFromDraygon();
        }
    }

    public static void Samus_SetGrabbedByDraygonPose(ushort a)  // 0x90E23B
    {
        if ((a & 1) != 0)
            samus_pose = kPose_EC_FaceR_Draygon_NoMove_NoAim;
        else
            samus_pose = kPose_BA_FaceL_Draygon_NoMove_NoAim;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        frame_handler_gamma = Low(Fn.Samus_GrabbedByDraygonFrameHandler);
        samus_movement_handler = Low(Fn.nullsub_152);
        substate = 0;
        suit_pickup_light_beam_pos = 0;
        *(ushort*)Ptr(ref suit_pickup_color_math_R) = 0;
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
    }

    public static void Samus_ReleaseFromDraygon_()  // 0x90E2D4
    {
        Samus_ReleaseFromDraygon();
    }

    public static void Samus_ReleaseFromDraygon()  // 0x90E2DE
    {
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_02_FaceL_Normal;
        else
            samus_pose = kPose_01_FaceR_Normal;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        frame_handler_gamma = Low(Fn.nullsub_152);
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        samus_y_speed = 0;
        samus_y_subspeed = 0;
        samus_y_dir = 0;
        used_for_ball_bounce_on_landing = 0;
        samus_x_accel_mode = 0;
        samus_grapple_flags = (ushort)(samus_grapple_flags & 0xFFFD | 2);
    }

    public static void Samus_Func7()  // 0x90E3A3
    {
        Samus_BombJumpFallingXMovement_();
        if (samus_collision_flag != 0 || After(Do(&Samus_BombJumpFallingYMovement_), samus_collision_flag) != 0)
        {
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
            frame_handler_gamma = Low(Fn.nullsub_152);
            samus_var62 = 0;
            Samus_ClearMoveVars();
            samus_new_pose_interrupted = 65;
            samus_special_transgfx_index = 0;
        }
    }

    public static void Samus_Func9()  // 0x90E41B
    {
        if (Sign16(samus_y_speed - 5))
            AddToHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), (uint)samus_y_accel << 16 | samus_y_subaccel);
        if ((samus_pose == kPose_29_FaceR_Fall || samus_pose == kPose_2A_FaceL_Fall || samus_pose == kPose_67_FaceR_Fall_Gun || samus_pose == kPose_68_FaceL_Fall_Gun) && !Sign16(samus_y_speed - 5))
        {
            samus_anim_frame_timer = 16;
            samus_anim_frame = 4;
        }
    }

    public static int Samus_ClampSpeed(int amt)
    {
        ushort r18 = (ushort)(amt >> 16);
        ushort r20 = (ushort)amt;
        short v0 = (short)r18;
        if (v0 < 0)
        {
            if (Sign16(v0 + 15))
                r18 = 0xfff1;
        }
        else if (!Sign16(v0 - 16))
            r18 = 15;
        return r18 << 16 | r20;
    }

    public static int Samus_CalcDisplacementMoveLeft(int amt)  // 0x90E464
    {
        amt = (int)Samus_CalcSpeed_X((uint)amt);
        samus_collision_direction = 0;
        amt = (int)(((uint)extra_samus_x_displacement << 16 | extra_samus_x_subdisplacement) - (uint)amt);
        return Samus_ClampSpeed(amt);
    }

    public static int Samus_CalcDisplacementMoveRight(int amt)  // 0x90E4AD
    {
        amt = (int)Samus_CalcSpeed_X((uint)amt);
        samus_collision_direction = 1;
        amt += (int)((uint)extra_samus_x_displacement << 16 | extra_samus_x_subdisplacement);
        return Samus_ClampSpeed(amt);
    }

    public static uint Samus_CalcSpeed_X(uint amt)  // 0x90E4E6
    {
        amt += (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed;
        amt >>= samus_x_speed_divisor <= 4 ? samus_x_speed_divisor : 4;
        SetHiLo(Ptr(ref samus_total_x_speed), Ptr(ref samus_total_x_subspeed), amt);
        return amt;
    }

    public static void Samus_ClearXSpeedIfColl()  // 0x90E5CE
    {
        if (samus_collision_flag != 0)
        {
            if (samus_collision_direction != 0)
                samus_collides_with_solid_enemy = 8;
            else
                samus_collides_with_solid_enemy = 4;
            Samus_CancelSpeedBoost();
            samus_x_extra_run_speed = 0;
            samus_x_extra_run_subspeed = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            samus_x_accel_mode = 0;
        }
        else
        {
            input_to_pose_calc = 0;
            samus_collides_with_solid_enemy = 0;
        }
    }

    public static void Samus_MoveUp_SetPoseCalcInput()  // 0x90E606
    {
        if (samus_collision_flag != 0)
            input_to_pose_calc = 4;
        else
            input_to_pose_calc = 0;
    }

    public static void Samus_MoveDown_SetPoseCalcInput()
    {
        if (samus_collision_flag != 0)
        {
            input_to_pose_calc = 1;
            Hi(ref input_to_pose_calc) = kSamus_MoveDown_SetPoseCalcInput_Tab1[samus_movement_type];
        }
        else if ((byte)input_to_pose_calc != 5)
        {
            input_to_pose_calc = 2;
            Hi(ref input_to_pose_calc) = kSamus_MoveDown_SetPoseCalcInput_Tab0[samus_movement_type];
        }
    }

    public static void CallFrameHandlerAlfa(uint ea)
    {
        switch (ea)
        {
            case Fn.Samus_FrameHandlerAlfa_Func11: Samus_FrameHandlerAlfa_Func11(); return;
            case Fn.Samus_FrameHandlerAlfa_Func12: Samus_FrameHandlerAlfa_Func12(); return;
            case Fn.Samus_FrameHandlerAlfa_Func13: Samus_FrameHandlerAlfa_Func13(); return;
            case Fn.EmptyFunction: return;
            default: Unreachable(); break;
        }
    }

    public static void HandleControllerInputForGamePhysics()  // 0x90E692
    {
        CallFrameHandlerAlfa((uint)(frame_handler_alfa | 0x900000));
    }

    public static void Samus_FrameHandlerAlfa_Func11()  // 0x90E695
    {
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        Samus_SetRadius();
        Samus_CallInputHandler();
        Samus_UpdateSuitPaletteIndex();
        Samus_DetermineAccel_Y();
        BlockInsideDetection();
        Samus_HandleHudSpecificBehaviorAndProjs();
        Samus_Func10();
    }

    public static void Samus_FrameHandlerAlfa_Func12()  // 0x90E6C9
    {
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        controller1_input_for_demo = joypad1_lastkeys;
        controller1_new_input_for_demo = joypad1_newkeys;
        demo_backup_prev_controller_input = joypad1_input_samusfilter;
        demo_backup_prev_controller_input_new = joypad1_newinput_samusfilter;
        Samus_SetRadius();
        Samus_UpdateSuitPaletteIndex();
        Samus_CallInputHandler();
        Samus_DetermineAccel_Y();
        BlockInsideDetection();
        Samus_HandleHudSpecificBehaviorAndProjs();
        Samus_Func10();
    }

    public static void Samus_FrameHandlerAlfa_Func13()  // 0x90E713
    {
        HandleProjectile();
        Samus_Func10();
    }

    public static void CallFrameHandlerBeta(uint ea)
    {
        switch (ea)
        {
            case Fn.Samus_FrameHandlerBeta_Func17: Samus_FrameHandlerBeta_Func17(); return;
            case Fn.HandleDemoRecorder_3: HandleDemoRecorder_3(); return;
            case Fn.Samus_FrameHandlerBeta_Func14: Samus_FrameHandlerBeta_Func14(); return;
            case Fn.Samus_Func15: Samus_Func15(); return;
            case Fn.Samus_Func16: Samus_Func16(); return;
            case Fn.Samus_Func18: Samus_Func18(); return;
            case Fn.EmptyFunction: return;
            case Fn.j_HandleDemoRecorder_2: return;
            case Fn.j_HandleDemoRecorder_2_0: return;
            case Fn.SetContactDamageIndexAndUpdateMinimap: SetContactDamageIndexAndUpdateMinimap(); return;
            case Fn.Samus_Func19: Samus_Func19(); return;
            case Fn.Samus_LowHealthCheck: Samus_LowHealthCheck(); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleSamusMovementAndPause()  // 0x90E722
    {
        CallFrameHandlerBeta((uint)(frame_handler_beta | 0x900000));
    }

    public static void Samus_FrameHandlerBeta_Func17()  // 0x90E725
    {
        samus_contact_damage_index = 0;
        RunSamusMovementHandler();
        UpdateMinimap();
        RunFrameHandlerGamma();
        Samus_Animate();
        Samus_HitInterruption();
        Samus_HandleTransFromBlockColl();
        Samus_HandleTransitions();
        Samus_HandlePalette();
        Samus_HandlePeriodicDamage();
        Samus_PauseCheck();
        Samus_LowHealthCheck_();
    }

    public static void HandleDemoRecorder_3()  // 0x90E7D2
    {
        if ((joypad2_new_keys & 0x80) != 0)
        {
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
            EnableEprojs();
            time_is_frozen_flag = 0;
        }
    }

    public static void Samus_FrameHandlerBeta_Func14()  // 0x90E7F5
    {
        samus_contact_damage_index = 0;
        RunSamusMovementHandler();
        UpdateMinimap();
        Samus_Animate();
        Samus_HitInterruption();
        Samus_HandleTransFromBlockColl();
        Samus_HandleTransitions();
        Samus_HandlePalette();
        joypad1_lastkeys = controller1_input_for_demo;
        joypad1_newkeys = controller1_new_input_for_demo;
        joypad1_input_samusfilter = demo_backup_prev_controller_input;
        joypad1_newinput_samusfilter = demo_backup_prev_controller_input_new;
    }

    public static void Samus_Func15()  // 0x90E833
    {
        samus_contact_damage_index = 0;
        RunSamusMovementHandler();
        Samus_Animate();
        Samus_HitInterruption();
        Samus_HandleTransFromBlockColl();
        Samus_HandleTransitions();
        Samus_HandlePalette();
        joypad1_lastkeys = controller1_input_for_demo;
        joypad1_newkeys = controller1_new_input_for_demo;
        joypad1_input_samusfilter = demo_backup_prev_controller_input;
        joypad1_newinput_samusfilter = demo_backup_prev_controller_input_new;
    }

    public static void Samus_Func16()  // 0x90E86A
    {
        Samus_SetRadius();
        UpdateMinimap();
        Samus_Animate();
        elevator_status = 0;
        samus_prev_y_pos = samus_y_pos;
        if ((PlaySamusFanfare() & 1) != 0)
        {
            if (Sign16(debug_invincibility - 7) || (joypad2_last & 0x8000) == 0)
                debug_invincibility = 0;
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
        }
    }

    public static void Samus_Func18()  // 0x90E8AA
    {
        Samus_FrameHandlerBeta_Func17();
        if (frame_handler_gamma == Low(Fn.DrawTimer_) && game_state != kGameState_35_TimeUp)
            game_state = kGameState_35_TimeUp;
    }

    public static void SetContactDamageIndexAndUpdateMinimap()  // 0x90E8DC
    {
        samus_contact_damage_index = 0;
        UpdateMinimap();
    }

    public static void Samus_Func19()  // 0x90E8EC
    {
        samus_contact_damage_index = 0;
        RunSamusMovementHandler();
        UpdateMinimap();
        Samus_Animate();
    }

    public static void Samus_LowHealthCheck()  // 0x90E902
    {
        Samus_LowHealthCheck_();
    }

    public static void CallSamusInputHandler(uint ea)
    {
        switch (ea)
        {
            case Fn.nullsub_152: return;
            case Fn.Samus_InputHandler_E913: Samus_InputHandler_E913(); return;
            case Fn.Samus_Func20_: Samus_Func20_(); return;
            case Fn.Samus_InputHandler_E91D: Samus_InputHandler_E91D(); return;
            case Fn.HandleAutoJumpHack: HandleAutoJumpHack(); return;
            default: Unreachable(); break;
        }
    }

    public static void Samus_CallInputHandler()  // 0x90E90F
    {
        CallSamusInputHandler((uint)(samus_input_handler | 0x900000));
    }

    public static void Samus_InputHandler_E913()  // 0x90E913
    {
        Samus_InputHandler();
    }

    public static void Samus_Func20_()  // 0x90E918
    {
        Samus_Func20();
    }

    public static void Samus_InputHandler_E91D()  // 0x90E91D
    {
        DemoObjectInputHandler();
        Samus_InputHandler();
    }

    public static void HandleAutoJumpHack()  // 0x90E926
    {
        ushort v0 = joypad1_newkeys;
        if (autojump_timer != 0 && Sign16(autojump_timer - 9))
        {
            joypad1_newkeys |= button_config_jump_a;
            autojump_timer = 0;
        }
        Samus_InputHandler();
        joypad1_newkeys = v0;
        samus_input_handler = Low(Fn.Samus_InputHandler_E913);
    }

    public static void CallSamusMovementHandler(uint ea)
    {
        switch (ea)
        {
            case Fn.Samus_MoveHandler_ReleaseFromGrapple: Samus_MoveHandler_ReleaseFromGrapple(); return;
            case Fn.Samus_HandleMovement_DrainedCrouching: Samus_HandleMovement_DrainedCrouching(); return;
            case Fn.Samus_MovementHandler_Normal: Samus_MovementHandler_Normal(); return;
            case Fn.Samus_MoveHandlerShinesparkWindup: Samus_MoveHandlerShinesparkWindup(); return;
            case Fn.Samus_MoveHandlerVerticalShinespark: Samus_MoveHandlerVerticalShinespark(); return;
            case Fn.Samus_MoveHandler_Shinespark_Diag: Samus_MoveHandler_Shinespark_Diag(); return;
            case Fn.Samus_MoveHandler_Shinespark_Horiz: Samus_MoveHandler_Shinespark_Horiz(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrash: Samus_MoveHandler_ShinesparkCrash(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrash_0: Samus_MoveHandler_ShinesparkCrash_0(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrash_1: Samus_MoveHandler_ShinesparkCrash_1(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrash_2: Samus_MoveHandler_ShinesparkCrash_2(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrashEchoCircle: Samus_MoveHandler_ShinesparkCrashEchoCircle(); return;
            case Fn.Samus_MoveHandler_ShinesparkCrashFinish: Samus_MoveHandler_ShinesparkCrashFinish(); return;
            case Fn.SamusMoveHandler_CrystalFlashStart: SamusMoveHandler_CrystalFlashStart(); return;
            case Fn.SamusMoveHandler_CrystalFlashMain: SamusMoveHandler_CrystalFlashMain(); return;
            case Fn.kSamusMoveHandler_CrystalFlashFinish: kSamusMoveHandler_CrystalFlashFinish(); return;
            case Fn.Samus_MoveHandler_Knockback: Samus_MoveHandler_Knockback(); return;
            case Fn.Samus_MoveHandler_Knockback_0: Samus_MoveHandler_Knockback_0(); return;
            case Fn.Samus_MoveHandler_Knockback_Up: Samus_MoveHandler_Knockback_Up(); return;
            case Fn.Samus_MoveHandler_Knockback_3: Samus_MoveHandler_Knockback_3(); return;
            case Fn.Samus_MoveHandler_Knockback_Down: Samus_MoveHandler_Knockback_Down(); return;
            case Fn.Samus_MoveHandler_BombJumpStart: Samus_MoveHandler_BombJumpStart(); return;
            case Fn.Samus_MoveHandler_BombJumpMain: Samus_MoveHandler_BombJumpMain(); return;
            case Fn.Samus_MoveHandler_BombJumpFunc1: Samus_MoveHandler_BombJumpFunc1(); return;
            case Fn.nullsub_152: return;
            case Fn.SamusMovementType_Xray: SamusMovementType_Xray(); return;
            case Fn.Samus_Func25_ShineSpark: Samus_Func25_ShineSpark(); return;
            case Fn.Samus_MoveHandler_F072: Samus_MoveHandler_F072(); return;
            default: Unreachable(); break;
        }
    }

    public static void RunSamusMovementHandler()  // 0x90E94B
    {
        CallSamusMovementHandler((uint)(samus_movement_handler | 0x900000));
    }

    public static void SamusMovementType_Xray()  // 0x90E94F
    {
        ushort v0;
        if (samus_movement_type != kMovementType_0E_TurningAroundOnGround)
        {
            samus_anim_frame_timer = 15;
            if (samus_pose_x_dir == 4)
            {
                if (Sign16(xray_angle - 153))
                    v0 = 4;
                else if (Sign16(xray_angle - 178))
                    v0 = 3;
                else if (Sign16(xray_angle - 203))
                    v0 = 2;
                else
                    v0 = (ushort)((xray_angle - 228 & 0x8000) != 0 ? 1 : 0);
            }
            else if (Sign16(xray_angle - 25))
                v0 = 0;
            else if (Sign16(xray_angle - 50))
                v0 = 1;
            else if (Sign16(xray_angle - 75))
                v0 = 2;
            else if (Sign16(xray_angle - 100))
                v0 = 3;
            else
                v0 = 4;
            samus_anim_frame = v0;
        }
    }

    public static void Samus_HandlePeriodicDamage()  // 0x90E9CE
    {
        if (time_is_frozen_flag != 0)
        {
            samus_periodic_damage = samus_periodic_subdamage = 0;
            return;
        }
        int t = (int)((uint)samus_periodic_damage << 16 | samus_periodic_subdamage);
        if (t < 0)
        {
            InvalidInterrupt_Crash();
            return;
        }
        if ((equipped_items & 0x20) != 0)
            t = t >> 2 & 0xffff00;
        else if ((equipped_items & 1) != 0)
            t = t >> 1 & 0xffff00;
        AddToHiLo(Ptr(ref samus_health), Ptr(ref samus_subunit_health), (uint)-t);
        if ((short)samus_health < 0)
            samus_health = samus_subunit_health = 0;
        samus_periodic_damage = samus_periodic_subdamage = 0;
    }

    public static void Samus_PauseCheck()  // 0x90EA45
    {
        if (power_bomb_flag == 0 && time_is_frozen_flag == 0 && door_transition_flag_enemies == 0 && area_index != Code(0x90EA5A, 6) && game_state == kGameState_8_MainGameplay && (joypad1_newkeys & kButton_Start) != 0)
        {
            screen_fade_delay = 1;
            screen_fade_counter = 1;
            game_state = kGameState_12_Pausing;
        }
    }

    public static void Samus_LowHealthCheck_()  // 0x90EA7F
    {
        if (Sign16(samus_health - 31))
        {
            if (samus_health_warning == 0)
            {
                QueueSfx3_Max6(2);
                samus_health_warning = 1;
            }
        }
        else if (samus_health_warning != 0)
        {
            samus_health_warning = 0;
            QueueSfx3_Max6(1);
        }
    }

    public static void Samus_LowHealthCheck_0()  // 0x90EAAB
    {
        Samus_LowHealthCheck_();
    }

    public static void Samus_JumpCheck()  // 0x90EAB3
    {
        if ((button_config_jump_a & joypad1_lastkeys) != 0 && (button_config_jump_a & joypad1_input_samusfilter) != 0)
            ++autojump_timer;
        else
            autojump_timer = 0;
        joypad1_input_samusfilter = joypad1_lastkeys;
        joypad1_newinput_samusfilter = joypad1_newkeys;
        if ((short)(samus_health - samus_prev_health_for_flash) >= 0)
            goto LABEL_10;
        if (samus_hurt_flash_counter == 0)
            samus_hurt_flash_counter = 1;
        if (!Sign16(debug_invincibility - 7))
            goto else_1;
        LABEL_10:
        samus_prev_health_for_flash = samus_health;
        goto end_1;
        else_1:
        ;
        samus_health = samus_prev_health_for_flash;
        end_1:
        ;
    }

    public static void Samus_Func10()  // 0x90EB02
    {
        projectile_init_speed_samus_moved_left = 0;
        projectile_init_speed_samus_moved_left_fract = 0;
        projectile_init_speed_samus_moved_right = 0;
        projectile_init_speed_samus_moved_right_fract = 0;
        projectile_init_speed_samus_moved_up = 0;
        projectile_init_speed_samus_moved_up_fract = 0;
        projectile_init_speed_samus_moved_down = 0;
        projectile_init_speed_samus_moved_down_fract = 0;
        samus_anim_frame_skip = 0;
        new_projectile_direction_changed_pose = 0;
        UNUSED_word_7E0DFA <<= 8;
        *(ushort*)&g_ram[0xa10] = *(ushort*)Ptr(ref samus_pose_x_dir);
    }

    public static void DrawSamusAndProjectiles()  // 0x90EB35
    {
        SamusDrawSprites();
        DrawPlayerExplosions2();
        Samus_JumpCheck();
        Samus_ShootCheck();
    }

    public static void CallSamusDrawHandler(uint ea)
    {
        switch (ea)
        {
            case Fn.SamusDrawHandler_Default: SamusDrawHandler_Default(); return;
            case Fn.sub_90EB86: sub_90EB86(); return;
            case Fn.nullsub_152:
            case Fn.nullsub_156: return;
            case Fn.Samus_DrawHandler_EndOfShinespark: Samus_DrawHandler_EndOfShinespark(); return;
            case Fn.SamusDisplayHandler_UsingElevator: SamusDisplayHandler_UsingElevator(); return;
            case Fn.SamusDisplayHandler_SamusReceivedFatal: SamusDisplayHandler_SamusReceivedFatal(); return;
            default: Unreachable(); break;
        }
    }

    public static void SamusDrawSprites()  // 0x90EB4B
    {
        HandleArmCannonOpenState();
        CallSamusDrawHandler((uint)(samus_draw_handler | 0x900000));
    }

    public static void SamusDrawHandler_Default()  // 0x90EB52
    {
        HandleChargingBeamGfxAudio();
        sub_90EB55();
    }

    public static void sub_90EB55()  // 0x90EB55
    {
        if ((arm_cannon_drawing_mode & 0xF) != 0)
        {
            if ((arm_cannon_drawing_mode & 0xF) == 2)
            {
                HandleAtmosphericEffects();
                Samus_Draw();
                Samus_ArmCannon_Draw();
            }
            else
            {
                HandleAtmosphericEffects();
                Samus_ArmCannon_Draw();
                Samus_Draw();
            }
            Samus_DrawEchoes();
        }
        else
        {
            HandleAtmosphericEffects();
            Samus_Draw();
            Samus_DrawEchoes();
        }
    }

    public static void sub_90EB86()  // 0x90EB86
    {
        if (!Sign16(grapple_beam_function + 0x37AA))
        {
            sub_90EB55();
            return;
        }
        if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Firing) || grapple_beam_function == Low(Fn.UNUSED_sub_9BC759))
            GrappleBeamFunc_BF1B();
        HandleGrappleBeamFlare();
        if ((arm_cannon_drawing_mode & 0xF) != 0)
        {
            if ((arm_cannon_drawing_mode & 0xF) == 2)
            {
                HandleAtmosphericEffects();
                Samus_Draw();
                Samus_ArmCannon_Draw();
                UpdateGrappleBeamTilesAndIncrFlameCtr();
                if (grapple_beam_length == 0)
                    return;
            }
            else
            {
                HandleAtmosphericEffects();
                Samus_ArmCannon_Draw();
                Samus_Draw();
                UpdateGrappleBeamTilesAndIncrFlameCtr();
                if (grapple_beam_length == 0)
                    return;
            }
        }
        else
        {
            HandleAtmosphericEffects();
            Samus_Draw();
            UpdateGrappleBeamTilesAndIncrFlameCtr();
            if (grapple_beam_length == 0)
                return;
        }
        HandleGrappleBeamGfx();
    }

    public static void Samus_DrawHandler_EndOfShinespark()  // 0x90EBF3
    {
        Samus_Draw();
        for (int i = 2; i >= 0; i -= 2)
            Samus_DrawShinesparkCrashEchoes((ushort)i);
    }

    public static void SamusDisplayHandler_UsingElevator()  // 0x90EC14
    {
        if ((nmi_frame_counter_word & Code(0x90EC17, 1)) == 0)
            SamusDisplayHandler_SamusReceivedFatal();
    }

    public static void SamusDisplayHandler_SamusReceivedFatal()  // 0x90EC1D
    {
        Samus_DrawWhenNotAnimatingOrDying();
    }

    public static void Samus_SetRadius()  // 0x90EC22
    {
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        samus_x_radius = 5;
    }

    public static ushort Samus_GetBottom_R18()
    {
        return (ushort)(samus_y_pos + kPoseParams[samus_pose].y_radius - 1);
    }

    public static ushort Samus_GetTop_R20()
    {
        return (ushort)(samus_y_pos - kPoseParams[samus_pose].y_radius);
    }

    public static void Samus_AlignBottomWithPrevPose()  // 0x90EC7E
    {
        ushort r18 = kPoseParams[samus_pose].y_radius;
        r18 = (ushort)(kPoseParams[samus_prev_pose].y_radius - r18);
        samus_y_pos += r18;
        samus_prev_y_pos += r18;
    }

    public static void Samus_UpdateSuitPaletteIndex()  // 0x90ECB6
    {
        if ((equipped_items & 0x20) != 0)
            samus_suit_palette_index = 4;
        else if ((equipped_items & 1) != 0)
            samus_suit_palette_index = 2;
        else
            samus_suit_palette_index = 0;
    }

    public static void Samus_FootstepGraphics()
    {
        kSamus_FootstepGraphics[Within(area_index, kSamus_FootstepGraphics.Length)]();
    }

    public static void Samus_FootstepGraphics_Crateria()
    {
        if (cinematic_function != 0 || (short)(room_index - 16) >= 0)
            goto LABEL_11;
        if ((byte_90EDC9[room_index] & 1) != 0)
            goto end_1;
        if ((byte_90EDC9[room_index] & 2) != 0)
        {
            if (!Sign16(samus_y_pos - 944))
                goto LABEL_12;
        }
        else if ((byte_90EDC9[room_index] & 4) != 0)
            goto LABEL_12;
        LABEL_11:
        Samus_FootstepGraphics_1();
        return;
        end_1:
        ;
        if (fx_type != 10)
            goto LABEL_11;
        LABEL_12:
        Samus_FootstepGraphics_Maridia();
    }

    public static void Samus_FootstepGraphics_Maridia()  // 0x90EDEC
    {
        ushort r18 = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
        {
            if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                return;
        }
        else if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
            return;
        if (samus_pose_x_dir == 4)
        {
            atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos - 12);
            atmospheric_gfx_x_pos[1] = (ushort)(samus_x_pos + 8);
        }
        else
        {
            atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos + 12);
            atmospheric_gfx_x_pos[1] = (ushort)(samus_x_pos - 8);
        }
        atmospheric_gfx_y_pos[0] = (ushort)(samus_y_pos + 16);
        atmospheric_gfx_y_pos[1] = (ushort)(samus_y_pos + 16);
        atmospheric_gfx_frame_and_type[0] = 256;
        atmospheric_gfx_frame_and_type[1] = 256;
        atmospheric_gfx_anim_timer[0] = 0x8002;
        atmospheric_gfx_anim_timer[1] = 3;
    }

    public static void Samus_FootstepGraphics_1()  // 0x90EE64
    {
        if ((speed_boost_counter & 0xFF00) == 1024)
        {
            ushort r18 = Samus_GetBottom_R18();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r18))
                    return;
            }
            else if (Sign16(fx_y_pos - r18) && (fx_liquid_options & 4) == 0)
                return;
            if (samus_pose_x_dir == 4)
            {
                atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos - 12);
                atmospheric_gfx_x_pos[1] = (ushort)(samus_x_pos + 8);
            }
            else
            {
                atmospheric_gfx_x_pos[0] = (ushort)(samus_x_pos + 12);
                atmospheric_gfx_x_pos[1] = (ushort)(samus_x_pos - 8);
            }
            atmospheric_gfx_y_pos[0] = (ushort)(samus_y_pos + 16);
            atmospheric_gfx_y_pos[1] = (ushort)(samus_y_pos + 16);
            atmospheric_gfx_frame_and_type[0] = 1792;
            atmospheric_gfx_frame_and_type[1] = 1792;
            atmospheric_gfx_anim_timer[0] = 0x8002;
            atmospheric_gfx_anim_timer[1] = 3;
        }
    }

    public static void Samus_UpdateSpeedEchoPos()  // 0x90EEE7
    {
        if ((speed_boost_counter & 0xFF00) == 1024 && (speed_echoes_index & 0x8000) == 0 && (game_time_frames & 3) == 0)
        {
            ushort v0 = speed_echoes_index;
            int v1 = speed_echoes_index >> 1;
            speed_echo_xpos[v1] = samus_x_pos;
            speed_echo_ypos[v1] = samus_y_pos;
            ushort v2 = (ushort)(v0 + 2);
            if ((short)(v2 - Code(0x90EF10, 4)) >= 0)
                v2 = 0;
            speed_echoes_index = v2;
        }
    }

    public static void Samus_PostGrappleCollisionDetect()  // 0x90EF22
    {
        PostGrappleCollisionDetect_X();
        PostGrappleCollisionDetect_Y();
        if (distance_to_eject_samus_down == 0 || distance_to_eject_samus_up == 0)
            if (distance_to_eject_samus_up != 0)
            {
                samus_y_pos -= distance_to_eject_samus_up;
                if (!Sign16(samus_y_radius - 16))
                {
                    PostGrappleCollisionDetect_Y();
                    samus_y_pos -= distance_to_eject_samus_up;
                }
            }
    }

    private static readonly ConstTable<short> kProjPreInstr_UnknownProj8027_X = Table<short>([-4, -4, 4, 4], at: 0x90F02B);
    private static readonly ConstTable<short> kProjPreInstr_UnknownProj8027_Y = Table<short>([4, -4, -4, 4], at: 0x90F033);
    private static readonly ConstTable<short> kProjPreInstr_UnknownProj8027_X2 = Table<short>([
        0x80, 0x80, -128, -128,
    ]);
    private static readonly ConstTable<short> kProjPreInstr_UnknownProj8027_Y2 = Table<short>([
        -128, 0x80, 0x80, -128,
    ], at: 0x90F043);
    public static void ProjPreInstr_UnknownProj8027(ushort k)  // 0x90EFD3
    {
        int v1 = k >> 1;
        projectile_x_pos[v1] += (ushort)kProjPreInstr_UnknownProj8027_X[v1];
        ushort v2 = (ushort)(kProjPreInstr_UnknownProj8027_Y[v1] + projectile_y_pos[v1]);
        projectile_y_pos[v1] = v2;
        if (v2 == samus_y_pos)
            if (projectile_variables[v1] == 1)
            {
                if (k == 6)
                    samus_movement_handler = Low(Fn.Samus_Func25_ShineSpark);
                ClearProjectile(k);
            }
            else
            {
                int v3 = k >> 1;
                ++projectile_variables[v3];
                samus_shine_timer = 180;
                timer_for_shine_timer = 1;
                special_samus_palette_frame = 0;
                projectile_x_pos[v3] = (ushort)(kProjPreInstr_UnknownProj8027_X2[v3] + samus_x_pos);
                projectile_y_pos[v3] = (ushort)(kProjPreInstr_UnknownProj8027_Y2[v3] + samus_y_pos);
            }
    }

    public static void Samus_Func25_ShineSpark()  // 0x90F04B
    {
        if (samus_shine_timer == 0)
        {
            special_samus_palette_frame = 6;
            special_samus_palette_timer = 1;
            demo_timer_counter = 1;
            timer_for_shine_timer = 10;
            samus_shine_timer = 120;
            samus_movement_handler = Low(Fn.Samus_MoveHandler_F072);
        }
    }

    public static void Samus_MoveHandler_F072()  // 0x90F072
    {
        if (samus_shine_timer == 0)
        {
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        }
    }

    public static ushort CallSomeSamusCode(ushort a)
    {
        ushort code = kSamusCodeHandlers[a & 0x1F]();
        if ((code & 1) == 0)
            return (ushort)(code >> 1);
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        return 0xffff;
    }

    public static void Samus_UpdatePreviousPose()  // 0x90F0EE
    {
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
    }

    public static byte SamusCode_00_LockSamus()  // 0x90F109
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        frame_handler_beta = Low(Fn.SetContactDamageIndexAndUpdateMinimap);
        return 1;
    }

    public static byte SamusCode_01_UnlockSamus()  // 0x90F117
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
        frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
        return 1;
    }

    public static byte SamusCode_02_ReachCeresElevator()  // 0x90F125
    {
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_02_FaceL_Normal;
        else
            samus_pose = kPose_01_FaceR_Normal;
        samus_anim_frame_skip = 0;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        reached_ceres_elevator_fade_timer = 60;
        return SamusCode_00_LockSamus();
    }

    public static byte SamusCode_03()  // 0x90F152
    {
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive))
        {
            grapple_beam_function = Low(Fn.GrappleBeam_Func2);
            return 0;
        }
        if (samus_movement_type != kMovementType_03_SpinJumping && samus_movement_type != kMovementType_14_WallJumping)
            return 0;
        if (samus_pose_x_dir == kMovementType_04_MorphBallOnGround)
            samus_pose = kPose_02_FaceL_Normal;
        else
            samus_pose = kPose_01_FaceR_Normal;
        samus_anim_frame_skip = 0;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        Samus_UpdatePreviousPose();
        return 1;
    }

    public static byte SamusCode_04_06_Common()  // 0x90F19E
    {
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SamusCode_04()  // 0x90F19B
    {
        samus_charge_palette_index = 0;
        return SamusCode_04_06_Common();
    }

    public static byte SamusCode_06_LockToStation()  // 0x90F1AA
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        frame_handler_beta = Low(Fn.j_HandleDemoRecorder_2);
        if (!Sign16(flare_counter - 15))
            QueueSfx1_Max15(2);
        return SamusCode_04_06_Common();
    }

    public static byte SamusCode_07_SetupForElevator()  // 0x90F1C8
    {
        MakeSamusFaceForward();
        frame_handler_beta = Low(Fn.Samus_Func19);
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        samus_draw_handler = Low(Fn.SamusDisplayHandler_UsingElevator);
        samus_input_handler = Low(Fn.Samus_InputHandler_E913);
        bomb_jump_dir = 0;
        return 1;
    }

    public static byte SamusCode_08_SetupForCeresStart()  // 0x90F1E9
    {
        frame_handler_alfa = Low(Fn.EmptyFunction);
        frame_handler_beta = Low(Fn.SetContactDamageIndexAndUpdateMinimap);
        samus_pose = kPose_00_FaceF_Powersuit;
        samus_anim_frame_skip = 0;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        Samus_LoadSuitPalette();
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        samus_prev_pose = samus_pose;
        samus_last_different_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_y_pos = 0;
        SpawnEprojWithGfx(0, 0, addr_kEproj_CeresElevatorPad);
        SpawnEprojWithGfx(0, 0, addr_kEproj_CeresElevatorPlatform);
        debug_disable_minimap = 0;
        PlayRoomMusicTrackAfterAFrames(0x20);
        return 1;
    }

    public static byte SamusCode_08_SetupForZebesStart()  // 0x90F23C
    {
        if ((equipped_items & 0x20) != 0)
        {
            SpawnPalfxObject(addr_stru_8DE1FC);
            samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        }
        else if ((equipped_items & 1) != 0)
        {
            SpawnPalfxObject(addr_stru_8DE1F8);
            samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        }
        else
        {
            SpawnPalfxObject(addr_stru_8DE1F4);
            samus_pose = kPose_00_FaceF_Powersuit;
        }
        Samus_LoadSuitPalette();
        SamusFunc_F433();
        samus_anim_frame_timer = 3;
        samus_anim_frame = 2;
        substate = 0;
        return 1;
    }

    public static byte SamusCode_0A_ClearDrawHandler()  // 0x90F28D
    {
        samus_draw_handler = Low(Fn.nullsub_152);
        return 0;
    }

    public static byte SamusCode_0B_DrawHandlerDefault()  // 0x90F295
    {
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        return SamusCode_01_UnlockSamus();
    }

    public static byte SamusCode_0C_UnlockFromMapStation()  // 0x90F29E
    {
        SamusFunc_E633();
        if (frame_handler_beta == Low(Fn.j_HandleDemoRecorder_2))
        {
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
        }
        return 1;
    }

    public static byte SamusCode_0D_IsGrappleActive()  // 0x90F2B8
    {
        return (byte)(grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive) ? 2 : 0);
    }

    public static byte SamusCode_0D_IsGrappleActive_A()
    {
        return (byte)(grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive) ? 1 : 0);
    }

    public static byte SamusCode_0E()  // 0x90F2CA
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
        frame_handler_beta = Low(Fn.Samus_Func18);
        return 1;
    }

    public static byte SamusCode_0F_EnableTimerHandling()  // 0x90F2D8
    {
        frame_handler_gamma = Low(Fn.Samus_Func3);
        return 0;
    }

    public static byte SamusCode_10()  // 0x90F2E0
    {
        if (frame_handler_beta != Low(Fn.j_HandleDemoRecorder_2_0))
        {
            frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
            frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
        }
        return 1;
    }

    public static byte SamusCode_11_15_Common()  // 0x90F2FC
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        frame_handler_beta = Low(Fn.EmptyFunction);
        samus_draw_handler = Low(Fn.SamusDisplayHandler_SamusReceivedFatal);
        return 1;
    }

    public static byte SamusCode_11_SetupForDeath()  // 0x90F2F8
    {
        DisablePaletteFx();
        return SamusCode_11_15_Common();
    }

    public static byte SamusCode_15_CalledBySuitAcquision()  // 0x90F310
    {
        Samus_UpdatePreviousPose();
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        return SamusCode_11_15_Common();
    }

    public static byte SamusCode_12_SetSuperPaletteFlag1()  // 0x90F320
    {
        samus_special_super_palette_flags = 1;
        return 0;
    }

    public static byte SamusCode_12_SetSuperPaletteFlag0()  // 0x90F328
    {
        samus_special_super_palette_flags = 0;
        Samus_LoadSuitPalette();
        return 0;
    }

    public static byte SamusCode_14()  // 0x90F331
    {
        if (Sign16(samus_health - 31))
            QueueSfx3_Max6(2);
        if (SamusCode_0D_IsGrappleActive_A() == 0)
        {
            if (samus_pose_x_dir == 3)
                if (samus_pose == kPose_81_FaceR_Screwattack || samus_pose == kPose_82_FaceL_Screwattack)
                    QueueSfx1_Max6(0x33);
                else if (samus_pose == kPose_1B_FaceR_SpaceJump || samus_pose == kPose_1C_FaceL_SpaceJump)
                    QueueSfx1_Max6(0x3E);
                else
                    QueueSfx1_Max6(0x31);
        }
        else
            QueueSfx1_Max6(6);
        return 0;
    }

    public static byte SamusCode_05_SetupDrained()  // 0x90F38E
    {
        frame_handler_gamma = Low(Fn.Samus_Func1);
        return Samus_SetupForBeingDrained();
    }

    public static byte Samus_SetupForBeingDrained()  // 0x90F394
    {
        samus_pose = kPose_54_FaceL_Knockback;
        samus_anim_frame_skip = 0;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        Samus_UpdatePreviousPose();
        flare_counter = 0;
        ClearFlareAnimationState();
        Samus_LoadSuitPalette();
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        frame_handler_beta = Low(Fn.j_HandleDemoRecorder_2_0);
        return 1;
    }

    public static byte SamusCode_18()  // 0x90F3C0
    {
        frame_handler_gamma = Low(Fn.Samus_Func2);
        return Samus_SetupForBeingDrained();
    }

    public static byte SamusCode_16()  // 0x90F3C9
    {
        samus_special_super_palette_flags = 0x8000;
        special_samus_palette_frame = 1;
        special_samus_palette_timer = 1;
        samus_charge_palette_index = 0;
        return 0;
    }

    public static byte SamusCode_17_DisableRainbowSamusAndStandUp()  // 0x90F3DD
    {
        samus_special_super_palette_flags = 0;
        special_samus_palette_frame = 0;
        special_samus_palette_timer = 0;
        samus_charge_palette_index = 0;
        Samus_LoadSuitPalette();
        samus_anim_frame_timer = 1;
        samus_anim_frame = 13;
        return 0;
    }

    public static byte SamusCode_17_FreezeDrainedSamus()  // 0x90F3FB
    {
        samus_anim_frame_timer = 1;
        samus_anim_frame = 28;
        return 1;
    }

    public static byte SamusCode_1A()  // 0x90F409
    {
        frame_handler_beta = Low(Fn.Samus_LowHealthCheck);
        return 0;
    }

    public static byte SamusCode_1B_CheckedLockSamus()  // 0x90F411
    {
        if (frame_handler_beta == Low(Fn.j_HandleDemoRecorder_2_0))
            return 1;
        else
            return SamusCode_00_LockSamus();
    }

    public static byte SamusCode_1C()  // 0x90F41E
    {
        if (!(samus_movement_type == kMovementType_14_WallJumping))
            goto else_2;
        if (!Sign16(samus_anim_frame - 23))
            goto end_4;
        if (!Sign16(samus_anim_frame - 13))
            goto end_3;
        LABEL_11:
        QueueSfx1_Max9(Code(0x90F456, 0x31));
        return 0;
        end_3:
        ;
        goto LABEL_12;
        end_4:
        ;
        goto end_2;
        else_2:
        ;
        if (samus_movement_type != kMovementType_03_SpinJumping)
            return 0;
        if (!(samus_pose != kPose_81_FaceR_Screwattack && samus_pose != kPose_82_FaceL_Screwattack))
            goto end_1;
        if (samus_pose != kPose_1B_FaceR_SpaceJump && samus_pose != kPose_1C_FaceL_SpaceJump)
            goto LABEL_11;
        LABEL_12:
        QueueSfx1_Max9(0x3E);
        return 0;
        end_1:
        ;
        end_2:
        ;
        QueueSfx1_Max9(0x33);
        return 0;
    }

    public static byte SamusCode_1D_ClearSoundInDoor()  // 0x90F471
    {
        if (samus_movement_type == 3 || samus_movement_type == 20)
        {
            QueueSfx1_Max15(0x32);
            return 0;
        }
        else
        {
            if ((button_config_shoot_x & joypad1_lastkeys) == 0)
                if (Sign16(flare_counter - 16))
                    QueueSfx1_Max15(2);
            return 0;
        }
    }

    public static byte SamusCode_1E()  // 0x90F4A2
    {
        if (game_state == 8)
        {
            if (samus_movement_type == 3 || samus_movement_type == 20)
            {
                SamusCode_1C();
                return 0;
            }
            if (!Sign16(flare_counter - 16))
                QueueSfx1_Max9(0x41);
        }
        return 0;
    }

    public static byte SamusCode_1F()  // 0x90F4D0
    {
        if (grapple_beam_function != addr_loc_90C4F0)
        {
            grapple_beam_unkD1E = 0;
            grapple_beam_unkD20 = 0;
            grapple_beam_direction = 0;
            grapple_beam_unkD36 = 0;
            grapple_walljump_timer = 0;
            slow_grabble_scrolling_flag = 0;
            grapple_varCF6 = 0;
            grapple_beam_flags = 0;
            LoadProjectilePalette(equipped_beams);
            grapple_beam_function = 0xc4f0;
            samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        }
        return 0;
    }

    public static void Samus_ShootCheck()  // 0x90F576
    {
        if ((play_resume_charging_beam_sfx & 0x8000) != 0)
            goto LABEL_15;
        if (play_resume_charging_beam_sfx != 0)
        {
            if ((button_config_shoot_x & joypad1_lastkeys) != 0)
                QueueSfx1_Max9(Code(0x90F587, 0x41));
            play_resume_charging_beam_sfx = 0;
        }
        if (samus_echoes_sound_flag != 0 && (speed_boost_counter & 0x400) == 0)
        {
            samus_echoes_sound_flag = 0;
            QueueSfx3_Max15(0x25);
        }
        if (!((samus_prev_movement_type == 3 || samus_prev_movement_type == 20) && samus_movement_type != kMovementType_03_SpinJumping && samus_movement_type != kMovementType_14_WallJumping))
            goto end_2;
        QueueSfx1_Max15(0x32);
        if (!(!Sign16(flare_counter - 16) && (button_config_shoot_x & joypad1_lastkeys) != 0))
            goto end_1;
        LABEL_15:
        play_resume_charging_beam_sfx = 1;
        end_1:
        ;
        end_2:
        ;
        if (enable_debug != 0)
            if (samus_pose == kPose_00_FaceF_Powersuit || samus_pose == kPose_9B_FaceF_VariaGravitySuit)
            {
                if ((joypad2_last & 0x30) == 48 && (joypad2_new_keys & 0x80) != 0)
                    debug_invincibility = 7;
            }
            else
            {
                if (!Sign16(debug_invincibility - 7))
                    return;
                debug_invincibility = 0;
            }
        if ((CheckEventHappened(0xE) & 1) != 0 && frame_handler_gamma == Low(Fn.DrawTimer_) && game_state != kGameState_35_TimeUp)
            game_state = kGameState_35_TimeUp;
    }
}
