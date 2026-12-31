// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly delegate*<void>[] kSamusInputHandlers =
    [
        &Samus_Input_00_Standing, &Samus_Input_01_Running, &Samus_Input_02_NormalJumping, &Samus_Input_03_SpinJumping,
        &Samus_Input_04_MorphBallOnGround, &Samus_Input_05_Crouching, &Samus_Input_06_Falling, &Samus_Input_07_Unused,
        &Samus_Input_08_MorphBallFalling, &Samus_Input_09_Unused, &Samus_Input_0A_KnockbackOrCrystalFlashEnding,
        &Samus_Input_0B_Unused, &Samus_Input_0C_Unused, &Samus_Input_0D_Unused, &Samus_Input_0E_TurningAroundOnGround,
        &Samus_Input_0F_CrouchingEtcTransition, &Samus_Input_10_Moonwalking, &Samus_Input_11_SpringBallOnGround,
        &Samus_Input_12_SpringBallInAir, &Samus_Input_13_SpringBallFalling, &Samus_Input_14_WallJumping,
        &Samus_Input_15_RanIntoWall, &Samus_Input_16_Grappling, &Samus_Input_17_TurningAroundJumping,
        &Samus_Input_18_TurningAroundFalling, &Samus_Input_19_DamageBoost, &Samus_Input_1A_GrabbedByDraygon,
        &Samus_Input_1B_ShinesparkEtc,
    ];
    private static readonly ConstTable<byte> kSamus_Pose_Func2_Tab = Table<byte>([
        2, 1, 1, 0, 6, 2, 8, 2, 1, 6, 2, 2, 2, 6, 2, 2, 2, 6, 6, 6, 6, 2, 6, 2, 2, 2, 2, 2,
    ], at: 0x918332);
    private static readonly delegate*<void>[] kDemoSetFuncPtrs_0 =
    [
        &DemoSetFunc_0, &DemoSetFunc_1, &DemoSetFunc_1, &DemoSetFunc_2, &DemoSetFunc_1, &DemoSetFunc_3,
    ];
    private static readonly delegate*<void>[] kDemoSetFuncPtrs_1 =
    [
        &DemoSetFunc_2, &DemoSetFunc_2, &DemoSetFunc_1, &DemoSetFunc_2, &DemoSetFunc_1, &DemoSetFunc_4,
    ];
    private static readonly delegate*<void>[] kDemoSetFuncPtrs_2 =
    [
        &DemoSetFunc_2, &DemoSetFunc_5, &DemoSetFunc_1, &DemoSetFunc_1, &DemoSetFunc_1, &DemoSetFunc_1,
    ];
    private static readonly delegate*<void>[] kDemoSetFuncPtrs_3 =
    [
        &DemoSetFunc_6, &DemoSetFunc_2, &DemoSetFunc_2, &DemoSetFunc_1, &DemoSetFunc_7,
    ];
    private static readonly delegate*<void>[][] kDemoSetFuncPtrs =
    [
        kDemoSetFuncPtrs_0, kDemoSetFuncPtrs_1, kDemoSetFuncPtrs_2, kDemoSetFuncPtrs_3,
    ];
    private static readonly delegate*<byte>[] off_91D72D =
    [
        &Samus_HandleScrewAttackSpeedBoostingPals, &Samus_SpeedBoosterShinePals,
        (delegate*<byte>)&HandleMiscSamusPalette_NoResult, null, null, null, &Samus_HandleShinesparkingPals,
        &Samus_HandleCrystalFlashPals, &Samus_HandleXrayPals, &HandleVisorPalette, &nullsub_164,
    ];
    private static readonly delegate*<byte>[] kSomeMotherBrainScripts =
    [
        &SomeMotherBrainScripts_0, &SomeMotherBrainScripts_1, &SomeMotherBrainScripts_2,
        &SomeMotherBrainScripts_3_EnableHyperBeam, &SomeMotherBrainScripts_4,
    ];
    private static readonly delegate*<void>[] off_91E6E1 =
    [
        &SamusFunc_E633_0, &nullsub_17, &nullsub_17, &SamusFunc_E633_3, &SamusFunc_E633_4, &nullsub_17, &nullsub_17,
        &nullsub_17, &SamusFunc_E633_4, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17,
        &nullsub_17, &nullsub_17, &SamusFunc_E633_17, &SamusFunc_E633_17, &SamusFunc_E633_17, &SamusFunc_E633_20,
        &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17, &nullsub_17,
    ];
    private static readonly delegate*<void>[] kSamus_HandleTransFromBlockColl =
    [
        &nullsub_18, &Samus_HandleTransFromBlockColl_1, &Samus_HandleTransFromBlockColl_2,
        &Samus_HandleTransFromBlockColl_3, &Samus_HandleTransFromBlockColl_4, &Samus_HandleTransFromBlockColl_5,
    ];
    private static readonly delegate*<byte>[] off_91E951 =
    [
        &Samus_HandleTransFromBlockColl_1_0, &Samus_HandleTransFromBlockColl_1_1, &Samus_HandleTransFromBlockColl_1_2,
        &Samus_HandleTransFromBlockColl_1_3, &nullsub_18_U8, &Samus_HandleTransFromBlockColl_1_5,
    ];
    private static readonly delegate*<void>[] kSamus_HandleTransitionsA =
    [
        &nullsub_18, &Samus_HandleTransitionsA_1, &Samus_HandleTransitionsA_2, &nullsub_21, &nullsub_22,
        &Samus_HandleTransitionsA_5, &Samus_HandleTransitionsA_6, &Samus_HandleTransitionsA_7,
        &Samus_HandleTransitionsA_8,
    ];
    private static readonly delegate*<void>[] kSamus_HandleTransitionsB =
    [
        &nullsub_18, &Samus_HandleTransitionsB_1, &Samus_HandleTransitionsB_2, &Samus_HandleTransitionsB_3,
        &Samus_HandleTransitionsB_4, &Samus_HandleTransitionsB_5, &nullsub_19, &nullsub_20,
        &Samus_HandleTransitionsB_8, &Samus_HandleTransitionsB_9, &Samus_HandleTransitionsB_10,
    ];
    private static readonly delegate*<void>[] kSamus_HandleTransitionsC =
    [
        &nullsub_18, &Samus_HandleTransitionsC_1, &Samus_HandleTransitionsC_2, &Samus_HandleTransitionsC_3,
        &Samus_HandleTransitionsC_4, &Samus_HandleTransitionsC_5, &Samus_HandleTransitionsC_6,
        &Samus_HandleTransitionsC_7, &Samus_HandleTransitionsC_8,
    ];
    private static readonly ConstTable<ushort> word_91ED36 = Table<ushort>([5, 5, 9, 9, 0, 0, 0, 0, 0, 0, 0, 0], at: 0x91ED36);
    private static readonly delegate*<byte>[] kSamus_HandleTransitionsB_1 =
    [
        &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_0,
        &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_4, &Samus_HandleTransitionsB_1_0,
        &Samus_HandleTransitionsB_1_6, &Samus_HandleTransitionsB_1_7, &Samus_HandleTransitionsB_1_4,
        &Samus_HandleTransitionsB_1_4, &Samus_HandleTransitionsB_1_10, &Samus_HandleTransitionsB_1_11,
        &Samus_HandleTransitionsB_1_11, &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_11,
        &Samus_HandleTransitionsB_1_11, &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_4,
        &Samus_HandleTransitionsB_1_4, &Samus_HandleTransitionsB_1_4, &Samus_HandleTransitionsB_1_0,
        &Samus_HandleTransitionsB_1_0, &Samus_HandleTransitionsB_1_10, &Samus_HandleTransitionsB_1_11,
        &Samus_HandleTransitionsB_1_11, &Samus_HandleTransitionsB_1_11, &Samus_HandleTransitionsB_1_11,
        &Samus_HandleTransitionsB_1_11,
    ];
    private static readonly delegate*<void>[] kSamus_HandleTransitionsA_5 =
    [
        &sub_91EFC3, &Samus_HandleTransitionsA_5_1, &Samus_HandleTransitionsA_5_2, &nullsub_23,
        &Samus_HandleTransitionsA_5_4, &Samus_HandleTransitionsA_5_5, &Samus_HandleTransitionsA_5_6,
    ];
    private static readonly delegate*<byte>[] kSamus_HandleTransitionsA_5_1 =
    [
        &Samus_HandleTransitionsA_5_1_0, &Samus_MorphBallBounceNoSpringballTrans, &Samus_HandleTransitionsA_5_1_2,
        &Samus_MorphBallBounceSpringballTrans, &sub_91EFC3_rv, &Samus_HandleTransitionsA_5_1_5,
    ];
    private static readonly delegate*<void>[] off_91F0AE =
    [
        &HandleLandingGraphics_Crateria, &HandleLandingGraphics_Brinstar, &HandleLandingGraphics_Norfair,
        &HandleLandingGraphics_Norfair, &HandleLandingGraphics_Maridia, &HandleLandingGraphics_Tourian,
        &HandleLandingGraphics_Ceres, &HandleLandingGraphics_Ceres,
    ];
    private static readonly ConstTable<byte> g_byte_91F0F3 = Table<byte>([
        1, 0, 0, 0, 0, 2, 0, 4, 0, 4, 4, 4, 4, 0, 4, 0, 0,
    ], at: 0x91F0F3);
    private static readonly ushort g_word_909EB5 = 1;
    private static readonly ushort g_word_909EB7 = 0;
    private static readonly delegate*<byte>[] off_91F4A2 =
    [
        &SamusFunc_F468_Standing, &SamusFunc_F468_Running, &SamusFunc_F468_NormalJump, &SamusFunc_F468_SpinJump,
        &SamusFunc_F468_MorphBall, &SamusFunc_F468_Crouching, &SamusFunc_F468_Falling, &SamusFunc_F468_Unused,
        &SamusFunc_F468_MorphBall, &SamusFunc_F468_Unused, &SamusFunc_F468_Unused, &SamusFunc_F468_Unused,
        &SamusFunc_F468_Unused, &SamusFunc_F468_Unused, &SamusFunc_F468_TurningAroundOnGround,
        &SamusFunc_F468_CrouchTransEtc, &SamusFunc_F468_Moonwalking, &SamusFunc_F468_Springball,
        &SamusFunc_F468_Springball, &SamusFunc_F468_Springball, &SamusFunc_F468_WallJumping, &SamusFunc_F468_Unused,
        &SamusFunc_F468_Unused, &SamusFunc_F468_TurnAroundJumping, &SamusFunc_F468_TurnAroundFalling,
        &SamusFunc_F468_DamageBoost, &SamusFunc_F468_Unused, &SamusFunc_F468_Shinespark,
    ];
    private static readonly delegate*<byte>[] off_91F790 =
    [
        &Samus_CrouchTrans, &Samus_CrouchTrans, &Samus_MorphTrans, &Samus_MorphTrans, &MaybeUnused_sub_91F7F4,
        &MaybeUnused_sub_91F840, &Samus_StandOrUnmorphTrans, &Samus_StandOrUnmorphTrans, &Samus_StandOrUnmorphTrans,
        &Samus_StandOrUnmorphTrans, &Samus_StandOrUnmorphTrans, &Samus_StandOrUnmorphTrans,
    ];
    private static readonly delegate*<byte>[] off_91F7A8 =
    [
        &Samus_MorphTrans, &Samus_MorphTrans, &Samus_StandOrUnmorphTrans, &Samus_StandOrUnmorphTrans,
    ];
    private static readonly ConstTable<ushort> kSamusFunc_F468_Shinespark = Table<ushort>([
        0xd106, 0xd106, 0xd0ab, 0xd0ab, 0xd0d7, 0xd0d7,
    ], at: 0x91FAFC);
    private static readonly ushort Bank91_kSamusPhys_AnimDelayInWater = 3;
    private static readonly ushort Bank91_kSamusPhys_AnimDelayInAcid = 2;
    private static readonly delegate*<void>[] kHandleJumpTrans =
    [
        &nullsub_24, &nullsub_24, &HandleJumpTransition_NormalJump, &HandleJumpTransition_SpinJump, &nullsub_24,
        &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24,
        &UNUSED_sub_91FC42, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &HandleJumpTransition_SpringBallInAir,
        &nullsub_24, &HandleJumpTransition_WallJump, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_24, &nullsub_25,
        &nullsub_24, &nullsub_24,
    ];
    private static readonly delegate*<byte>[] off_91FE8A =
    [
        &HandleCollDueToChangedPose_Solid_NoColl, &HandleCollDueToChangedPose_Solid_CollAbove,
        &HandleCollDueToChangedPose_Solid_CollBelow, &HandleCollDueToChangedPose_Solid_CollBoth,
    ];
    private static readonly delegate*<byte>[] off_91FE92 =
    [
        &HandleCollDueToChangedPose_Block_NoColl, &HandleCollDueToChangedPose_Block_CollAbove,
        &HandleCollDueToChangedPose_Block_CollBelow, &HandleCollDueToChangedPose_Block_CollBoth,
    ];
    private static ushort* kDemoSetDefPtrs => (ushort*)RomPtr(0x918885);
    private static ushort* kPoseTransitionTable => (ushort*)RomPtr(0x919EE2);
    private static ushort* kSamusPal_ScrewAttack => (ushort*)RomPtr(0x91DA4A);
    private static ushort* kSamusPal_Shinespark => (ushort*)RomPtr(0x91DB75);
    private static ushort* kSamusPal_SpeedBoost => (ushort*)RomPtr(0x91DAA9);
    private static ushort* kSamusPal_SpeedBoostShine => (ushort*)RomPtr(0x91DB10);
    private static ushort* kSamusPalette_HyperBeam => (ushort*)RomPtr(0x91D829);
    private static ushort* kSamusPalette_NonPseudoScrew => (ushort*)RomPtr(0x91D7D5);
    private static ushort* kSamusPalette_PseudoScrew => (ushort*)RomPtr(0x91D7FF);
    private static byte* kSamusTurnPose_Crouching => RomPtr(0x91F9CC);
    private static byte* kSamusTurnPose_Falling => RomPtr(0x91F9E0);
    private static byte* kSamusTurnPose_Jumping => RomPtr(0x91F9D6);
    private static byte* kSamusTurnPose_Moonwalk => RomPtr(0x91F9EA);
    private static byte* kSamusTurnPose_Standing => RomPtr(0x91F9C2);
    private static ushort* kSamus_HyperBeamPalettes => (ushort*)RomPtr(0x91D99E);
    private static ushort* kSamus_SpeedBoostingPalettes => (ushort*)RomPtr(0x91D998);
    private static ushort* kTanTable => (ushort*)RomPtr(0x91C9D4);
    private static ushort* off_91D727 => (ushort*)RomPtr(0x91D727);
    private static ushort* off_91DC28 => (ushort*)RomPtr(0x91DC28);
    private static XrayBlockData* stru_91D2D6 => (XrayBlockData*)RomPtr(0x91D2D6);
    private static SamusCrystalFlashPalTable* stru_91DC00 => (SamusCrystalFlashPalTable*)RomPtr(0x91DC00);
    private static ref SpawnHdmaObject_Args unk_91CAF2 => ref *(SpawnHdmaObject_Args*)RomPtr(0x91CAF2);
    private static ushort* word_91E921 => (ushort*)RomPtr(0x91E921);
    private static ushort* word_91E9F3 => (ushort*)RomPtr(0x91E9F3);
    private static ushort* word_91EB74 => (ushort*)RomPtr(0x91EB74);
    private static ushort* word_9BA3C0 => (ushort*)RomPtr(0x9BA3C0);

    public static void Samus_InputHandler()  // 0x918000
    {
        kSamusInputHandlers[Within(samus_movement_type, kSamusInputHandlers.Length)]();
    }

    public static void Samus_Input_00_Standing()  // 0x91804D
    {
        if (samus_pose != 0 && samus_pose != kPose_9B_FaceF_VariaGravitySuit || elevator_status == 0)
            Samus_LookupTransitionTable();
    }

    public static void Samus_Input_01_Running()  // 0x918066
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_02_NormalJumping()  // 0x91806E
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_03_SpinJumping()  // 0x918076
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_04_MorphBallOnGround()  // 0x91807E
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_07_Unused()  // 0x918086
    {
    }

    public static void Samus_Input_05_Crouching()  // 0x918087
    {
        if (time_is_frozen_flag != 0)
            Samus_Func20();
        else
        {
            Samus_LookupTransitionTable();
            if (samus_movement_type == 0)
            {
                samus_y_pos -= 5;
                samus_prev_y_pos -= 5;
            }
        }
    }

    public static void Samus_Input_06_Falling()  // 0x9180B6
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_08_MorphBallFalling()  // 0x91810A
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_09_Unused()  // 0x918112
    {
    }

    public static void Samus_Input_0A_KnockbackOrCrystalFlashEnding()  // 0x918113
    {
        Samus_LookupTransitionTable();
        if (samus_movement_type != kMovementType_0A_KnockbackOrCrystalFlashEnding)
        {
            Samus_InitJump();
            samus_knockback_timer = 0;
        }
    }

    public static void Samus_Input_0B_Unused()  // 0x91812D
    {
    }

    public static void Samus_Input_0C_Unused()  // 0x918132
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_0D_Unused()  // 0x91813A
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_0E_TurningAroundOnGround()  // 0x918142
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_0F_CrouchingEtcTransition()  // 0x918146
    {
    }

    public static void Samus_Input_10_Moonwalking()  // 0x918147
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_11_SpringBallOnGround()  // 0x91814F
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_12_SpringBallInAir()  // 0x918157
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_13_SpringBallFalling()  // 0x91815F
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_14_WallJumping()  // 0x918167
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_15_RanIntoWall()  // 0x91816F
    {
        if (time_is_frozen_flag != 0)
            Samus_Func20();
        else
            Samus_LookupTransitionTable();
    }

    public static void Samus_Input_16_Grappling()  // 0x918181
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_17_TurningAroundJumping()  // 0x918189
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_18_TurningAroundFalling()  // 0x91818D
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_19_DamageBoost()  // 0x918191
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_1A_GrabbedByDraygon()  // 0x918199
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_Input_1B_ShinesparkEtc()  // 0x9181A1
    {
        Samus_LookupTransitionTable();
    }

    public static void Samus_LookupTransitionTable()  // 0x9181A9
    {
        if (joypad1_lastkeys != 0)
        {
            Pair_R18_R20 pair = TranslateCustomControllerBindingsToDefault();
            PoseEntry* pe = get_PoseEntry(kPoseTransitionTable[samus_pose]);
            if (pe->new_input == 0xFFFF)
                return;
            do
            {
                if ((pair.r18 & pe->new_input) == 0 && (pair.r20 & pe->cur_input) == 0)
                {
                    if (pe->new_pose != samus_pose)
                    {
                        samus_new_pose = pe->new_pose;
                        bomb_jump_dir = 0;
                    }
                    return;
                }
                pe++;
            }
            while (pe->new_input != 0xFFFF);
        }
        UNUSED_word_7E0A18 = 0;
        Samus_Pose_CancelGrapple();
    }

    public static Pair_R18_R20 TranslateCustomControllerBindingsToDefault()  // 0x9181F4
    {
        ushort r18 = (ushort)(joypad1_newkeys & (kButton_Up | kButton_Down | kButton_Left | kButton_Right));
        ushort r20 = (ushort)(joypad1_lastkeys & (kButton_Up | kButton_Down | kButton_Left | kButton_Right));
        ushort v0 = joypad1_newkeys;
        if ((button_config_shoot_x & joypad1_newkeys) != 0)
            r18 |= kButton_X;
        if ((button_config_jump_a & v0) != 0)
            r18 |= kButton_A;
        if ((button_config_run_b & v0) != 0)
            r18 |= kButton_B;
        if ((button_config_itemcancel_y & v0) != 0)
            r18 |= kButton_Y;
        if ((button_config_aim_up_R & v0) != 0)
            if ((button_config_aim_up_R & (kButton_L | kButton_R)) != 0)
                r18 |= kButton_R;
        if ((button_config_aim_down_L & v0) != 0 && (button_config_aim_down_L & (kButton_L | kButton_R)) != 0)
            r18 |= kButton_L;
        ushort v1 = joypad1_lastkeys;
        if ((button_config_shoot_x & joypad1_lastkeys) != 0)
            r20 |= kButton_X;
        if ((button_config_jump_a & v1) != 0)
            r20 |= kButton_A;
        if ((button_config_run_b & v1) != 0)
            r20 |= kButton_B;
        if ((button_config_itemcancel_y & v1) != 0)
            r20 |= kButton_Y;
        if ((button_config_aim_up_R & v1) != 0)
            if ((button_config_aim_up_R & (kButton_L | kButton_R)) != 0)
                r20 |= kButton_R;
        if ((button_config_aim_down_L & v1) != 0 && (button_config_aim_down_L & (kButton_L | kButton_R)) != 0)
            r20 |= kButton_L;
        return new Pair_R18_R20 { r18 = (ushort)~r18, r20 = (ushort)~r20 };
    }

    public static void Samus_Pose_CancelGrapple()  // 0x9182D9
    {
        if ((Samus_Pose_Func2() & 1) != 0 || kPoseParams[samus_pose].new_pose_unless_buttons == 255)
            samus_new_pose = samus_pose;
        else
            samus_new_pose = kPoseParams[samus_pose].new_pose_unless_buttons;
    }

    public static byte Samus_Pose_Func2()
    {
        ushort v0 = 0;
        v0 = kSamus_Pose_Func2_Tab[samus_movement_type];
        if (v0 != 1)
            goto LABEL_2;
        if (!(samus_x_base_speed == 0 && samus_x_base_subspeed == 0))
            goto end_1;
        v0 = 2;
        LABEL_2:
        samus_momentum_routine_index = v0;
        return 0;
        end_1:
        ;
        samus_momentum_routine_index = 1;
        return 1;
    }

    public static void EnableDemoInput()  // 0x91834E
    {
        samus_input_handler = Low(Fn.Samus_InputHandler_E91D);
        demo_enable |= 0x8000;
    }

    public static void DisableDemoInput()  // 0x91835F
    {
        samus_input_handler = Low(Fn.Samus_InputHandler_E913);
        demo_enable &= 0x7fff;
    }

    public static void ResetDemoData()  // 0x918370
    {
        demo_input_pre_instr = 0;
        demo_input_instr_timer = 0;
        demo_input_instr_ptr = 0;
        demo_timer_counter = 0;
        xray_angle = 0;
        demo_input = 0;
        demo_input_new = 0;
        demo_input_prev = 0;
        demo_input_prev_new = 0;
        demo_enable = 0;
    }

    public static void LoadDemoInputObject(ushort a, ushort j)  // 0x918395
    {
        DemoInputObject* dio;
        xray_angle = a;
        dio = get_DemoInputObject(j);
        demo_input_pre_instr = dio->pre_instr;
        demo_input_instr_ptr = dio->instr_ptr;
        demo_input_instr_timer = 1;
        demo_timer_counter = 0;
    }

    public static void DemoObjectInputHandler()  // 0x9183C0
    {
        if ((demo_enable & 0x8000) != 0)
            if (demo_input_instr_ptr != 0)
            {
                ProcessDemoInputObject();
                joypad1_input_samusfilter = demo_input_prev;
                joypad1_newinput_samusfilter = demo_input_prev_new;
                joypad1_lastkeys = demo_input;
                demo_input_prev = demo_input;
                joypad1_newkeys = demo_input_new;
                demo_input_prev_new = demo_input_new;
            }
    }

    public static void CallDemoPreInstr(uint ea)
    {
        switch (ea)
        {
            case Fn.DemoPreInstr_nullsub_162: return;
            case Fn.DemoPreInstr_864F: DemoPreInstr_864F(); return;
            case Fn.DemoPreInstr_866A: DemoPreInstr_866A(); return;
            case Fn.DemoPreInstr_CheckLeaveDemo: DemoPreInstr_CheckLeaveDemo(); return;
            case Fn.DemoPreInstr_8AB0: DemoPreInstr_8AB0(); return;
            default: Unreachable(); break;
        }
    }

    public static ushort CallDemoInstr(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.DemoInstr_Finish: return DemoInstr_Finish(k, j);
            case Fn.DemoInstr_SetPreInstr: return DemoInstr_SetPreInstr(k, j);
            case Fn.DemoInstr_ClearPreInstr: return DemoInstr_ClearPreInstr(k, j);
            case Fn.DemoInstr_Goto: return DemoInstr_Goto(k, j);
            case Fn.DemoInstr_DecTimerAndGoto: return DemoInstr_DecTimerAndGoto(k, j);
            case Fn.DemoInstr_SetTimer: return DemoInstr_SetTimer(k, j);
            case Fn.DemoInstr_Func2: return DemoInstr_Func2(k, j);
            case Fn.DemoInstr_Disable: return DemoInstr_Disable(k, j);
            case Fn.DemoInstr_Func3: return DemoInstr_Func3(k, j);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void ProcessDemoInputObject()  // 0x9183F2
    {
        CallDemoPreInstr((uint)(demo_input_pre_instr | 0x910000));
        if (--demo_input_instr_timer == 0)
        {
            ushort v0 = demo_input_instr_ptr;
            ushort* v1;
            while (true)
            {
                v1 = (ushort*)RomPtr(0x91, v0);
                ushort v2 = *v1;
                if ((*v1 & 0x8000) == 0)
                    break;
                v0 = CallDemoInstr((uint)(v2 | 0x910000), 0, (ushort)(v0 + 2));
                if (v0 == 0)
                    return;
            }
            demo_input_instr_timer = *v1;
            byte* v3 = RomPtr(0x91, v0);
            demo_input = Word(v3 + 2);
            demo_input_new = Word(v3 + 4);
            demo_input_instr_ptr = (ushort)(v0 + 6);
        }
    }

    public static ushort DemoInstr_Finish(ushort k, ushort j)  // 0x918427
    {
        demo_input_instr_ptr = 0;
        demo_input = 0;
        demo_input_new = 0;
        return 0;
    }

    public static ushort DemoInstr_SetPreInstr(ushort k, ushort j)  // 0x918434
    {
        demo_input_pre_instr = *(ushort*)RomPtr(0x91, j);
        return (ushort)(j + 2);
    }

    public static ushort DemoInstr_ClearPreInstr(ushort k, ushort j)  // 0x91843F
    {
        demo_input_pre_instr = 0x8447;
        return j;
    }

    public static ushort DemoInstr_Goto(ushort k, ushort j)  // 0x918448
    {
        return *(ushort*)RomPtr(0x91, j);
    }

    public static ushort DemoInstr_DecTimerAndGoto(ushort k, ushort j)  // 0x91844F
    {
        if (--demo_timer_counter != 0)
            return DemoInstr_Goto(k, j);
        else
            return (ushort)(j + 2);
    }

    public static ushort DemoInstr_SetTimer(ushort k, ushort j)  // 0x918459
    {
        demo_timer_counter = *(ushort*)RomPtr(0x91, j);
        return (ushort)(j + 2);
    }

    public static ushort DemoInstr_Func2(ushort k, ushort j)  // 0x9185FC
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func11);
        frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func17);
        DisableDemoInput();
        return j;
    }

    public static void DemoPreInstr_864F()  // 0x91864F
    {
        if (Sign16(samus_x_pos - 178))
        {
            demo_input_pre_instr = Low(Fn.DemoPreInstr_866A);
            demo_input_instr_ptr = 0x8623;
            demo_input_instr_timer = 1;
        }
    }

    public static void DemoPreInstr_866A()  // 0x91866A
    {
        if (eproj_x_pos[0] == 0)
        {
            demo_input_pre_instr = Low(Fn.DemoPreInstr_nullsub_162);
            demo_input_instr_ptr = addr_off_91864B;
            demo_input_instr_timer = 1;
        }
    }

    public static ushort DemoInstr_Disable(ushort k, ushort j)  // 0x918682
    {
        frame_handler_alfa = Low(Fn.EmptyFunction);
        frame_handler_beta = Low(Fn.EmptyFunction);
        DisableDemoInput();
        return j;
    }

    public static ushort DemoInstr_Func3(ushort k, ushort j)  // 0x918739
    {
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        samus_pose = kPose_02_FaceL_Normal;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        DisableDemoInput();
        samus_input_handler = Low(Fn.nullsub_152);
        return j;
    }

    public static void LoadDemoData()
    {
        DemoSetDef* DemoSetDef;
        ushort v0 = (ushort)(16 * demo_scene + kDemoSetDefPtrs[demo_set]);
        DemoSetDef = get_DemoSetDef(v0);
        collected_items = DemoSetDef->items;
        equipped_items = collected_items;
        samus_max_missiles = DemoSetDef->missiles;
        samus_missiles = samus_max_missiles;
        samus_max_super_missiles = DemoSetDef->super_missiles;
        samus_super_missiles = samus_max_super_missiles;
        samus_max_power_bombs = DemoSetDef->power_bombs;
        samus_power_bombs = samus_max_power_bombs;
        samus_max_health = DemoSetDef->health;
        samus_health = samus_max_health;
        collected_beams = DemoSetDef->beams;
        equipped_beams = DemoSetDef->equipped_beams_;
        samus_reserve_health = 0;
        ResetDemoData();
        EnableDemoInput();
        ushort demo_obj = get_DemoSetDef(v0)->demo_obj;
        LoadDemoInputObject(demo_obj, demo_obj);
        kDemoSetFuncPtrs[demo_set][demo_scene]();
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func12);
        frame_handler_beta = Low(Fn.Samus_FrameHandlerBeta_Func14);
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        Samus_LoadSuitPalette();
        UpdateBeamTilesAndPalette();
        button_config_up = kButton_Up;
        button_config_down = kButton_Down;
        button_config_left = kButton_Left;
        button_config_right = kButton_Right;
        button_config_shoot_x = kButton_X;
        button_config_jump_a = kButton_A;
        button_config_run_b = kButton_B;
        button_config_itemcancel_y = kButton_Y;
        button_config_itemswitch = kButton_Select;
        button_config_aim_up_R = kButton_R;
        button_config_aim_down_L = kButton_L;
        UNUSED_word_7E09E8 = 1;
        debug_flag = 1;
        moonwalk_flag = 0;
        UNUSED_word_7E0DF8 = 0;
        UNUSED_word_7E0DFA = 0;
        UNUSED_word_7E0DFC = 0;
    }

    public static void DemoSetFunc_0()  // 0x918A33
    {
        MakeSamusFaceForward();
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
    }

    public static void DemoSetFunc_3()  // 0x918A3E
    {
        DemoSetFunc_Common(0x1F);
    }

    public static void DemoSetFunc_7()  // 0x918A43
    {
        samus_health = 20;
        DemoSetFunc_2();
    }

    public static void DemoSetFunc_2()  // 0x918A49
    {
        DemoSetFunc_Common(2);
    }

    public static void DemoSetFunc_4()  // 0x918A4E
    {
        DemoSetFunc_Common(0x2A);
    }

    public static void DemoSetFunc_1()  // 0x918A53
    {
        DemoSetFunc_Common(1);
    }

    public static void DemoSetFunc_Common(ushort a)  // 0x918A56
    {
        samus_pose = a;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
    }

    public static void DemoSetFunc_5()  // 0x918A68
    {
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Projectile_Func7_Shinespark();
        samus_pose = kPose_CD_FaceR_Shinespark_Diag;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
    }

    public static void DemoSetFunc_6()  // 0x918A81
    {
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Projectile_Func7_Shinespark();
        samus_pose = kPose_CA_FaceL_Shinespark_Horiz;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
    }

    public static void DemoPreInstr_CheckLeaveDemo()  // 0x918A9B
    {
        if (game_state == kGameState_44_TransitionFromDemo)
        {
            demo_input_instr_ptr = addr_kDemoInstrs_LeaveDemo;
            demo_input_instr_timer = 1;
        }
    }

    public static void DemoPreInstr_8AB0()  // 0x918AB0
    {
        if (samus_movement_type != kMovementType_1A_GrabbedByDraygon)
        {
            demo_input_pre_instr = Low(Fn.DemoPreInstr_CheckLeaveDemo);
            demo_input_instr_ptr = addr_stru_919346;
            demo_input_instr_timer = 1;
        }
    }

    public static void XrayFillUp(ushort* dest, ushort fill_with, ushort v1)
    {
        do
            dest[v1 >> 1] = fill_with;
        while (!Sign16(v1 -= 2));
    }

    public static void XrayFillDown(ushort* dest, ushort fill_with, ushort v1)
    {
        do
            dest[v1 >> 1] = fill_with;
        while ((v1 += 2) < 460);
    }

    public static void XrayFillUpRamped(ushort* dest, int pos, uint left, uint left_step, uint right, uint right_step, int adjust)
    {
        do
        {
            left += left_step;
            right += right_step;
            uint left_val = (left & 0xffff0000u) != 0 ? (uint)((int)left < 0 ? 0 : 0xffff) : left;
            uint right_val = (right & 0xffff0000u) != 0 ? (uint)((int)right < 0 ? 0 : 0xffff) : right;
            bool finished = (left & 0xffff0000u) != 0 && (right & 0xffff0000u) != 0 && (left_step ^ left | right_step ^ right) >> 31 == 0;
            dest[pos >> 1] = (ushort)((int)right < 0 || (int)left >= 0x10000 ? 0xff : left_val >> 8 | right_val & 0xffffff00u);
            if (finished)
            {
                pos += adjust;
                while ((pos -= 2) >= 0)
                    dest[pos >> 1] = 0xff;
                return;
            }
        }
        while ((pos -= 2) >= 0);
    }

    public static void XrayFillDownRamped(ushort* dest, int pos, uint left, uint left_step, uint right, uint right_step, int adjust)
    {
        do
        {
            left += left_step;
            right += right_step;
            uint left_val = (left & 0xffff0000u) != 0 ? (uint)((int)left < 0 ? 0 : 0xffff) : left;
            uint right_val = (right & 0xffff0000u) != 0 ? (uint)((int)right < 0 ? 0 : 0xffff) : right;
            bool finished = (left & 0xffff0000u) != 0 && (right & 0xffff0000u) != 0 && (left_step ^ left | right_step ^ right) >> 31 == 0;
            dest[pos >> 1] = (ushort)((int)right < 0 || (int)left >= 0x10000 ? 0xff : left_val >> 8 | right_val & 0xffffff00u);
            if (finished)
            {
                pos += adjust;
                while ((pos += 2) < 460)
                    dest[pos >> 1] = 0xff;
                return;
            }
        }
        while ((pos += 2) < 460);
    }

    public static void XrayHdmaFunc_BeamAimedR(XrayHdmaCtx* ctx)  // 0x91BEC2
    {
        int p = 2 * ctx->r24;
        XrayFillUpRamped(ctx->dest, p - 2, (uint)(ctx->r22 - 0x10000), ctx->r30, 65535, 1, 2);
        XrayFillDownRamped(ctx->dest, p, (uint)(ctx->r22 - 0x10000), ctx->r32, 65535, 1, -2);
    }

    public static void XrayHdmaFunc_BeamAimedL(XrayHdmaCtx* ctx)  // 0x91BF72
    {
        int t = 2 * ctx->r24;
        XrayFillUpRamped(ctx->dest, t - 2, 0, 0xffffffffu, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r32, 2);
        XrayFillDownRamped(ctx->dest, t, 0, 0xffffffffu, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r30, -2);
    }

    public static void XrayHdmaFunc_BeamAimedU(XrayHdmaCtx* ctx)
    {
        int p = 2 * ctx->r24;
        if (Sign16(ctx->r26 - 192))
            XrayFillUpRamped(ctx->dest, p - 2, (uint)(ctx->r22 - 0x10000), ctx->r30, (uint)(ctx->r22 - 0x10000), ctx->r32, 0);
        else if (Sign16(ctx->r28 - 192))
            XrayFillUpRamped(ctx->dest, p - 2, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r30, (uint)(ctx->r22 - 0x10000), ctx->r32, 0);
        else
            XrayFillUpRamped(ctx->dest, p - 2, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r30, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r32, 2);
        XrayFillDown(ctx->dest, 0xff, (ushort)p);
    }

    public static void XrayHdmaFunc_BeamAimedD(XrayHdmaCtx* ctx)
    {
        int p = 2 * ctx->r24;
        if (Sign16(ctx->r28 - 128))
            XrayFillDownRamped(ctx->dest, p, (uint)(ctx->r22 - 0x10000), ctx->r32, (uint)(ctx->r22 - 0x10000), ctx->r30, 0);
        else if (Sign16(ctx->r26 - 128))
            XrayFillDownRamped(ctx->dest, p, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r32, (uint)(ctx->r22 - 0x10000), ctx->r30, 0);
        else
            XrayFillDownRamped(ctx->dest, p, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r32, (uint)(ctx->r22 + 0x10000), (uint)-ctx->r30, 0);
        XrayFillUp(ctx->dest, 0xff, (ushort)(p - 2));
    }

    public static void XrayHdmaFunc_BeamHoriz(XrayHdmaCtx* ctx)  // 0x91C505
    {
        ushort v0 = (ushort)(2 * (ctx->r24 - 1));
        ctx->dest[v0 >> 1] = 0xff00;
        XrayFillUp(ctx->dest, 0xff, (ushort)(v0 - 2));
        XrayFillDown(ctx->dest, 0xff, (ushort)(v0 + 2));
    }

    public static void XrayHdmaOnScreen_BeamAimedR(XrayHdmaCtx* ctx)  // 0x91C5FF
    {
        int p = 2 * ctx->r24;
        ctx->dest[p - 2 >> 1] = (ushort)(ctx->r22 >> 8 | 0xff00);
        XrayFillUpRamped(ctx->dest, p - 4, ctx->r22, ctx->r30, 65535, 1, 2);
        XrayFillDownRamped(ctx->dest, p, ctx->r22, ctx->r32, 65535, 1, -2);
    }

    public static void XrayHdmaOnScreen_BeamAimedL(XrayHdmaCtx* ctx)  // 0x91C660
    {
        int v0 = 2 * ctx->r24;
        ctx->dest[v0 - 2 >> 1] = (ushort)(ctx->r22 >> 8 << 8);
        XrayFillUpRamped(ctx->dest, v0 - 4, 0, 0xffffffffu, ctx->r22, (uint)-ctx->r32, 2);
        XrayFillDownRamped(ctx->dest, v0, 0, 0xffffffffu, ctx->r22, (uint)-ctx->r30, -2);
    }

    public static void XrayHdmaOnScreen_BeamAimedU(XrayHdmaCtx* ctx)  // 0x91C6C1
    {
        int v0 = 2 * ctx->r24;
        ctx->dest[v0 - 2 >> 1] = (ushort)((ctx->r22 >> 8) * 0x101);
        if (Sign16(ctx->r26 - 192))
            XrayFillUpRamped(ctx->dest, v0 - 4, ctx->r22, ctx->r30, ctx->r22, ctx->r32, 0);
        else if (Sign16(ctx->r28 - 192))
            XrayFillUpRamped(ctx->dest, v0 - 4, ctx->r22, (uint)-ctx->r30, ctx->r22, ctx->r32, 0);
        else
            XrayFillUpRamped(ctx->dest, v0 - 4, ctx->r22, (uint)-ctx->r30, ctx->r22, (uint)-ctx->r32, 2);
        XrayFillDown(ctx->dest, 0xff, (ushort)v0);
    }

    public static void XrayHdmaOnScreen_BeamAimedD(XrayHdmaCtx* ctx)  // 0x91C822
    {
        int v0 = 2 * ctx->r24;
        ctx->dest[v0 - 2 >> 1] = (ushort)((ctx->r22 >> 8) * 0x101);
        if (Sign16(ctx->r28 - 128))
            XrayFillDownRamped(ctx->dest, v0, ctx->r22, ctx->r32, ctx->r22, ctx->r30, 0);
        else if (Sign16(ctx->r26 - 128))
            XrayFillDownRamped(ctx->dest, v0, ctx->r22, (uint)-ctx->r32, ctx->r22, ctx->r30, 0);
        else
            XrayFillDownRamped(ctx->dest, v0, ctx->r22, (uint)-ctx->r32, ctx->r22, (uint)-ctx->r30, 0);
        XrayFillUp(ctx->dest, 0xff, (ushort)(v0 - 4));
    }

    public static void XrayHdmaOnScreen_BeamHoriz(XrayHdmaCtx* ctx)  // 0x91C998
    {
        ushort v0 = (ushort)(2 * (ctx->r24 - 1));
        uint t = (uint)(ctx->r22 >> 8);
        ctx->dest[v0 >> 1] = (ushort)(ctx->r18_avoid == 64 ? t | 0xFF00 : t << 8);
        XrayFillUp(ctx->dest, 0xff, (ushort)(v0 - 2));
        XrayFillDown(ctx->dest, 0xff, (ushort)(v0 + 2));
    }

    private static readonly delegate*<XrayHdmaCtx*, void>[] kXrayHdmaFuncs =
    [
        &XrayHdmaFunc_BeamAimedR, &XrayHdmaFunc_BeamAimedU, &XrayHdmaFunc_BeamAimedD, &XrayHdmaFunc_BeamAimedL,
        &XrayHdmaFunc_BeamHoriz,
    ];
    private static readonly delegate*<XrayHdmaCtx*, void>[] kXrayHdmaOnScreen_Funcs =
    [
        &XrayHdmaOnScreen_BeamAimedR, &XrayHdmaOnScreen_BeamAimedU, &XrayHdmaOnScreen_BeamAimedD,
        &XrayHdmaOnScreen_BeamAimedL, &XrayHdmaOnScreen_BeamHoriz,
    ];
    public static void CalculateXrayHdmaTableInner(ushort k, ushort j, ushort r18, ushort r20, bool off_screen, ushort* dest_addr)
    {
        int v3;
        XrayHdmaCtx* ctx = stackalloc XrayHdmaCtx[1];
        ctx->dest = dest_addr;
        ctx->r18_avoid = r18;
        ctx->r22 = (ushort)(k << 8);
        ctx->r24 = j;
        ctx->r26 = (ushort)(r18 - r20);
        ctx->r26 += (ushort)((ctx->r26 & 0x8000) != 0 ? 0x100 : 0);
        ctx->r28 = (ushort)(r20 + r18);
        if (!Sign16(r20 + r18 - 257))
            ctx->r28 = (ushort)(r20 + r18 - 256);
        ctx->r30 = kTanTable[Sign16(ctx->r26 - 128) ? ctx->r26 : ctx->r26 - 128];
        ctx->r32 = kTanTable[Sign16(ctx->r28 - 128) ? ctx->r28 : ctx->r28 - 128];
        if (r20 == 0 && (r18 == 64 || r18 == 192))
            v3 = 8;
        else if (Sign16(ctx->r26 - 128))
        {
            if (!Sign16(ctx->r26 - 64))
                v3 = 4;
            else if (!Sign16(ctx->r28 - 64))
                v3 = 0;
            else
                v3 = 2;
        }
        else if (!Sign16(ctx->r26 - 192))
            v3 = 2;
        else if (!Sign16(ctx->r28 - 192))
            v3 = 6;
        else
            v3 = 4;
        if (off_screen)
        {
            kXrayHdmaFuncs[Within(v3 >> 1, kXrayHdmaFuncs.Length)](ctx);
        }
        else
        {
            kXrayHdmaOnScreen_Funcs[Within(v3 >> 1, kXrayHdmaOnScreen_Funcs.Length)](ctx);
        }
    }

    public static void XrayRunHandler()  // 0x91CAD6
    {
        if (time_is_frozen_flag == 0 && (button_config_run_b & joypad1_lastkeys) != 0)
            if ((Xray_Initialize() & 1) != 0)
                SpawnHdmaObject(0x91, Ptr(ref unk_91CAF2));
    }

    public static void Xray_SetupStage1_FreezeTimeBackup(ushort k)  // 0x91CAF9
    {
        Lo(ref time_is_frozen_flag) = 1;
        *((byte*)hdma_object_A + (byte)k) = (byte)reg_BG2HOFS;
        *((byte*)hdma_object_A + (byte)k + 1) = (byte)(reg_BG2HOFS >> 8);
        *((byte*)hdma_object_B + (byte)k) = (byte)reg_BG2VOFS;
        *((byte*)hdma_object_B + (byte)k + 1) = (byte)(reg_BG2VOFS >> 8);
        *((byte*)hdma_object_C + (byte)k) = reg_BG2SC;
    }

    public static void Xray_SetupStage2_ReadBg1_2ndScreen()  // 0x91CB1C
    {
        ushort v0 = vram_read_queue_tail;
        *(ushort*)((byte*)&vram_read_queue[0].vram_target + v0) = (ushort)(((reg_BG1SC & 0xFC) << 8) + 1024);
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v0) = 129;
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v0 + 1) = 57;
        *(ushort*)((byte*)&vram_read_queue[0].src.addr + v0) = (ushort)(Addr16(Ptr(ref ram4000)) + 0x2800);
        *(ushort*)(&vram_read_queue[0].src.bank + v0) = 126;
        *(ushort*)((byte*)&vram_read_queue[0].size + v0) = 2048;
        vram_read_queue_tail = (ushort)(v0 + 9);
    }

    public static void Xray_SetupStage3_ReadBg1_1stScreen()  // 0x91CB57
    {
        ushort v0 = vram_read_queue_tail;
        *(ushort*)((byte*)&vram_read_queue[0].vram_target + v0) = (ushort)((reg_BG1SC & 0xFC) << 8);
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v0) = 129;
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v0 + 1) = 57;
        *(ushort*)((byte*)&vram_read_queue[0].src.addr + v0) = (ushort)(Addr16(Ptr(ref ram4000)) + 0x2000);
        *(ushort*)(&vram_read_queue[0].src.bank + v0) = 126;
        *(ushort*)((byte*)&vram_read_queue[0].size + v0) = 2048;
        vram_read_queue_tail = (ushort)(v0 + 9);
    }

    public static void Xray_SetupStage4()  // 0x91CB8E
    {
        ushort r24 = (ushort)(4 * (layer1_y_pos + bg1_y_offset & 0xF0));
        r24 += (ushort)((layer1_x_pos + bg1_x_offset & 0xF0) >> 3);
        r24 += (ushort)(4 * (layer1_x_pos + bg1_x_offset & 0x100));
        ushort r22 = 0;
        int m = 16;
        do
        {
            int n = 16;
            ushort r26 = (ushort)(r24 & 0x7E0);
            ushort r28 = (ushort)(r24 & 0x1F);
            ushort r30 = 0;
            do
            {
                if (!Sign16(r30 + r28 - 32))
                {
                    r26 = (ushort)(r26 + 1024 & 0x7E0);
                    r28 = 0;
                    r30 = 0;
                }
                ushort v0 = (ushort)(r30 + r28 + r26);
                ushort v11 = ram4000.xray_tilemaps[v0 + 4096];
                ushort v10 = ram4000.xray_tilemaps[v0 + 4097];
                ushort v9 = ram4000.xray_tilemaps[v0 + 4128];
                ushort v1 = ram4000.xray_tilemaps[v0 + 4129];
                *(ushort*)((byte*)&ram4000.xray_tilemaps[33] + r22) = v1;
                *(ushort*)((byte*)&ram4000.xray_tilemaps[32] + r22) = v9;
                *(ushort*)((byte*)&ram4000.xray_tilemaps[1] + r22) = v10;
                *(ushort*)((byte*)ram4000.xray_tilemaps + r22) = v11;
                r22 += 4;
                r30 += 2;
            }
            while (--n != 0);
            Xray_SetupStage4_Func1(r22, r26, r28, r30);
            r24 = (ushort)((r24 & 0x400) + (r24 + 64 & 0x3FF));
            r22 += 64;
        }
        while (--m != 0);
        ushort r34 = (ushort)(Mult8x8((byte)(layer1_y_pos >> 4), (byte)room_width_in_blocks) + (layer1_x_pos >> 4));
        r22 = 0;
        m = 16;
        do
        {
            Xray_SetupStage4_Func2(r22, r34);
            int n = 16;
            ushort r36 = r34;
            do
            {
                Xray_SetupStage4_Func3((ushort)n, r22, r36);
                r22 += 4;
                r36 += 1;
            }
            while (--n != 0);
            ushort v12 = r22;
            r22 += 1984;
            Xray_SetupStage4_Func3(0, r22, r36);
            r22 = (ushort)(v12 + 64);
            r34 += room_width_in_blocks;
        }
        while (--m != 0);
        LoadXrayBlocks();
        ushort v7 = vram_read_queue_tail;
        *(ushort*)((byte*)&vram_read_queue[0].vram_target + v7) = (ushort)((reg_BG2SC & 0xFC) << 8);
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v7) = 129;
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v7 + 1) = 57;
        *(ushort*)((byte*)&vram_read_queue[0].src.addr + v7) = 0x5000;
        *(ushort*)(&vram_read_queue[0].src.bank + v7) = 126;
        *(ushort*)((byte*)&vram_read_queue[0].size + v7) = 2048;
        vram_read_queue_tail = (ushort)(v7 + 9);
    }

    public static void Xray_SetupStage4_Func1(ushort dst_r22, ushort r26, ushort r28, ushort r30)  // 0x91CCF1
    {
        short v0;
        ushort R32 = r26;
        v0 = (short)(r30 + r28);
        if (!Sign16(r30 + r28 - 32))
        {
            R32 = (ushort)(R32 + 1024 & 0x7E0);
            v0 = 0;
        }
        ushort v1 = (ushort)(R32 + v0);
        ushort v6 = ram4000.xray_tilemaps[v1 + 4096];
        ushort v5 = ram4000.xray_tilemaps[v1 + 4097];
        ushort v4 = ram4000.xray_tilemaps[v1 + 4128];
        ushort v3 = ram4000.xray_tilemaps[v1 + 4129];
        ushort v2 = (ushort)(dst_r22 + 1984);
        *(ushort*)((byte*)&ram4000.xray_tilemaps[33] + v2) = v3;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[32] + v2) = v4;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[1] + v2) = v5;
        *(ushort*)((byte*)ram4000.xray_tilemaps + v2) = v6;
    }

    public static byte* Xray_GetXrayedBlock(ushort k)  // 0x91CDD6
    {
        ushort value;
        ushort bts = BTS[k];
        ushort r40 = (ushort)(level_data[k] & 0xF000);
        for (int i = 0; ; ++i)
        {
            value = stru_91D2D6[i].value;
            if (value == 0xFFFF)
                break;
            if (value == r40)
            {
                for (byte* p = RomPtr(0x91, stru_91D2D6[i].addr); ; p += 4)
                {
                    value = Word(p);
                    if (value == 0xFFFF)
                        break;
                    if (value == 0xFF00 || value == bts)
                        return RomPtr(0x91, Word(p + 2));
                }
                return null;
            }
        }
        return null;
    }

    public static void Xray_SetupStage4_Func2(ushort dst_r22, ushort r34)  // 0x91CD42
    {
        if (r34 == 0)
            return;
        byte* jp = Xray_GetXrayedBlock((ushort)(r34 - 1));
        ushort* dst = (ushort*)((byte*)ram4000.xray_tilemaps + dst_r22);
        if (jp == null)
            return;
        if (Word(jp) != Low(Fn.Xray_Func9))
        {
            if (Word(jp) != Low(Fn.Xray_Func11))
                return;
            TileTable* src_2 = tile_table.tables + Word(jp + 8);
            dst[64] = src_2->top_left;
            dst[65] = src_2->top_right;
            dst[96] = src_2->bottom_left;
            dst[97] = src_2->bottom_right;
        }
        TileTable* src = tile_table.tables + Word(jp + 4);
        dst[0] = src->top_left;
        dst[1] = src->top_right;
        dst[32] = src->bottom_left;
        dst[33] = src->bottom_right;
    }

    public static void Xray_CombinedMove(ushort dst_r22, ushort r36, bool which_dir)
    {
        ushort y = (ushort)(r36 / room_width_in_blocks);
        ushort x = (ushort)(r36 % room_width_in_blocks);
        ushort r48 = (ushort)(level_data[r36] & 0xF000);
        int step = (sbyte)BTS[r36];
        if (step != 0)
        {
            ushort* variable = which_dir ? &y : &x;
            for (; ; )
            {
                if ((short)(*variable + step) < 0)
                {
                    Xray_Func13(dst_r22, 0xFF);
                    return;
                }
                *variable += (ushort)step;
                int pos = y * room_width_in_blocks + x;
                step = (sbyte)BTS[pos];
                r48 = (ushort)(level_data[pos] & 0xF000);
                if (r48 == 0xd000)
                {
                    variable = &y;
                    continue;
                }
                if (r48 != 0x5000)
                    break;
                if (step < 0)
                    variable = &x;
            }
        }
        if (stru_91D2D6[1].value == r48)
        {
            ushort* t = (ushort*)RomPtr(0x91, stru_91D2D6[1].addr);
            for (; t[0] != 0xffff; t += 2)
                if (t[0] == 0xff00 || t[0] == (step & 0xff))
                {
                    Xray_Func12(dst_r22, RomPtr(0x91, (ushort)(t[1] + 2)));
                    return;
                }
        }
    }

    public static void Xray_Func7(ushort dst_r22, byte* jp)  // 0x91CF36
    {
        Xray_Func12(dst_r22, jp + 2);
    }

    public static void Xray_Func8(ushort dst_r22, byte* jp)  // 0x91CF3E
    {
        if (area_index == 1)
            Xray_Func12(dst_r22, jp + 2);
    }

    public static void Xray_Func9(ushort r18, ushort dst_r22, byte* jp)  // 0x91CF4E
    {
        Xray_Func12(dst_r22, jp + 2);
        if (r18 != 1)
            Xray_Func14(dst_r22, jp + 4);
    }

    public static void Xray_Func10(ushort dst_r22, byte* jp)  // 0x91CF62
    {
        Xray_Func12(dst_r22, jp + 2);
        Xray_Func15(dst_r22, jp + 2);
    }

    public static void Xray_Func11(ushort r18, ushort dst_r22, byte* jp)  // 0x91CF6F
    {
        Xray_Func12(dst_r22, jp + 2);
        if (r18 != 1)
            Xray_Func14(dst_r22, jp + 4);
        Xray_Func15(dst_r22, jp + 6);
        if (r18 != 1)
        {
            ushort v5 = Word(jp + 8);
            ushort top_left = tile_table.tables[v5].top_left;
            ushort top_right = tile_table.tables[v5].top_right;
            ushort bottom_left = tile_table.tables[v5].bottom_left;
            ushort bottom_right = tile_table.tables[v5].bottom_right;
            *(ushort*)((byte*)&ram4000.xray_tilemaps[99] + dst_r22) = bottom_right;
            *(ushort*)((byte*)&ram4000.xray_tilemaps[98] + dst_r22) = bottom_left;
            *(ushort*)((byte*)&ram4000.xray_tilemaps[67] + dst_r22) = top_right;
            *(ushort*)((byte*)&ram4000.xray_tilemaps[66] + dst_r22) = top_left;
        }
    }

    public static void CallXrayFunc(uint ea, byte* jp, ushort r18, ushort r22, ushort r36)
    {
        switch (ea)
        {
            case Fn.Xray_Func6: Xray_CombinedMove(r22, r36, true); return;
            case Fn.Xray_Func6B: Xray_CombinedMove(r22, r36, false); return;
            case Fn.Xray_Func7: Xray_Func7(r22, jp); return;
            case Fn.Xray_Func8: Xray_Func8(r22, jp); return;
            case Fn.Xray_Func9: Xray_Func9(r18, r22, jp); return;
            case Fn.Xray_Func10: Xray_Func10(r22, jp); return;
            case Fn.Xray_Func11: Xray_Func11(r18, r22, jp); return;
            default: Unreachable(); break;
        }
    }

    public static void Xray_SetupStage4_Func3(ushort r18, ushort r22, ushort r36)  // 0x91CDBE
    {
        byte* jp = Xray_GetXrayedBlock(r36);
        if (jp != null)
            CallXrayFunc((uint)(Word(jp) | 0x910000), jp, r18, r22, r36);
    }

    public static void Xray_Func12(ushort dst_r22, byte* jp)  // 0x91CFBF
    {
        Xray_Func13(dst_r22, Word(jp));
    }

    public static void Xray_Func13(ushort dst_r22, ushort a)  // 0x91CFC1
    {
        ushort top_left = tile_table.tables[a].top_left;
        ushort top_right = tile_table.tables[a].top_right;
        ushort bottom_left = tile_table.tables[a].bottom_left;
        ushort bottom_right = tile_table.tables[a].bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[33] + dst_r22) = bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[32] + dst_r22) = bottom_left;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[1] + dst_r22) = top_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[0] + dst_r22) = top_left;
    }

    public static void Xray_Func14(ushort dst_r22, byte* jp)  // 0x91CFEE
    {
        ushort a = Word(jp);
        ushort top_left = tile_table.tables[a].top_left;
        ushort top_right = tile_table.tables[a].top_right;
        ushort bottom_left = tile_table.tables[a].bottom_left;
        ushort bottom_right = tile_table.tables[a].bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[35] + dst_r22) = bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[34] + dst_r22) = bottom_left;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[3] + dst_r22) = top_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[2] + dst_r22) = top_left;
    }

    public static void Xray_Func15(ushort dst_r22, byte* jp)  // 0x91D01D
    {
        ushort a = Word(jp);
        ushort top_left = tile_table.tables[a].top_left;
        ushort top_right = tile_table.tables[a].top_right;
        ushort bottom_left = tile_table.tables[a].bottom_left;
        ushort bottom_right = tile_table.tables[a].bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[97] + dst_r22) = bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[96] + dst_r22) = bottom_left;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[65] + dst_r22) = top_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[64] + dst_r22) = top_left;
    }

    public static void Xray_Func16(ushort dst_r22, ushort a)  // 0x91D0A6
    {
        ushort top_left = tile_table.tables[a].top_left;
        ushort top_right = tile_table.tables[a].top_right;
        ushort bottom_left = tile_table.tables[a].bottom_left;
        ushort bottom_right = tile_table.tables[a].bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[1] + dst_r22) = bottom_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[0] + dst_r22) = bottom_left;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[33] + dst_r22) = top_right;
        *(ushort*)((byte*)&ram4000.xray_tilemaps[32] + dst_r22) = top_left;
    }

    public static void LoadBlockToXrayTilemap(ushort a, ushort k, ushort j)  // 0x91D04C
    {
        ushort R24 = (ushort)(k - (layer1_x_pos >> 4));
        ushort R26 = (ushort)(j - (layer1_y_pos >> 4));
        if (!Sign16(R24) && Sign16(R24 - 16) && !Sign16(R26) && Sign16(R26 - 16))
        {
            ushort R22 = (ushort)(4 * (R24 + 32 * R26));
            if ((a & 0x800) != 0)
                Xray_Func16(R22, (ushort)(a & 0x3FF));
            else
                Xray_Func13(R22, (ushort)(a & 0x3FF));
        }
    }

    public static void Xray_SetupStage5()  // 0x91D0D3
    {
        uint v1;
        if (CanXrayShowBlocks())
        {
            if (earthquake_timer != 0)
            {
                reg_BG1HOFS = (ushort)(layer1_x_pos + bg1_x_offset);
                reg_BG1VOFS = (ushort)(layer1_y_pos + bg1_y_offset);
            }
            reg_BG2HOFS = (ushort)(reg_BG1HOFS & 0xF);
            reg_BG2VOFS = (ushort)(reg_BG1VOFS & 0xF);
            reg_BG2SC = 73;
        }
        ushort v0 = vram_read_queue_tail;
        v1 = vram_read_queue_tail;
        *(ushort*)((byte*)&vram_read_queue[0].vram_target + vram_read_queue_tail) = (ushort)(((reg_BG2SC & 0xFC) << 8) + 1024);
        *(ushort*)((byte*)&vram_read_queue[0].dma_parameters + v1 + 1) = 57;
        *(ushort*)((byte*)&vram_read_queue[0].src.addr + v0) = 0x5800;
        *(ushort*)(&vram_read_queue[0].src.bank + v0) = 126;
        *(ushort*)((byte*)&vram_read_queue[0].size + v0) = 2048;
        vram_read_queue_tail = (ushort)(v0 + 9);
    }

    public static bool CanXrayShowBlocks()  // 0x91D143
    {
        if (room_ptr == addr_kRoom_a66a || room_ptr == addr_kRoom_cefb)
            return false;
        if (fx_type == 0x24)
            return false;
        if (boss_id == 3 || boss_id == 6 || boss_id == 7 || boss_id == 8 || boss_id == 10)
            return false;
        return true;
    }

    public static void Xray_SetupStage6()  // 0x91D173
    {
        VramWriteEntry* v1;
        if (CanXrayShowBlocks())
        {
            ushort v0 = vram_write_queue_tail;
            v1 = gVramWriteEntry(vram_write_queue_tail);
            v1->size = 2048;
            v1->src.addr = Addr16(Ptr(ref ram4000));
            *(ushort*)&v1->src.bank = 126;
            v1->vram_dst = (ushort)((reg_BG2SC & 0xFC) << 8);
            vram_write_queue_tail = (ushort)(v0 + 7);
        }
    }

    public static void Xray_SetupStage7()  // 0x91D1A0
    {
        VramWriteEntry* v1;
        if (CanXrayShowBlocks())
        {
            ushort v0 = vram_write_queue_tail;
            v1 = gVramWriteEntry(vram_write_queue_tail);
            v1->size = 2048;
            v1->src.addr = 0x4800;
            *(ushort*)&v1->src.bank = 126;
            v1->vram_dst = (ushort)(((reg_BG2SC & 0xFC) << 8) + 1024);
            vram_write_queue_tail = (ushort)(v0 + 7);
        }
        mov24(Ptr(ref hdma_ptr_1), 0x9800E4);
        mov24(Ptr(ref hdma_ptr_2), 0x98C8E4);
        mov24(Ptr(ref hdma_ptr_3), 0x999098);
        hdma_var_1 = 0;
        demo_input_pre_instr = 0;
        demo_input_instr_timer = 0;
        demo_input_instr_ptr = 0;
        demo_input = 0;
        demo_input_new = 0;
        if (samus_pose_x_dir == 4)
            xray_angle = 192;
        else
            xray_angle = 64;
    }

    public static void HdmaobjPreInstr_XraySetup(ushort k)  // 0x91D27F
    {
        ushort v1 = 0;
        v1 = 4096;
        if (fx_type == 36)
        {
            if (!Sign16((reg_COLDATA[0] & 0x1F) - 7))
                goto LABEL_5;
            goto LABEL_4;
        }
        v1 = 0x2000;
        if (!CanXrayShowBlocks())
            goto end_1;
        v1 = 0x4000;
        LABEL_4:
        *(ushort*)&reg_COLDATA[0] = 0x27;
        *(ushort*)&reg_COLDATA[1] = 0x47;
        *(ushort*)&reg_COLDATA[2] = 0x87;
        end_1:
        ;
        LABEL_5:
        fx_layer_blending_config_c |= v1;
    }

    public static void Xray_SetupStage8_SetBackdropColor()  // 0x91D2BC
    {
        palette_buffer[0] = 3171;
    }

    public static void GameState_28_Unused_()  // 0x91D4DA
    {
        Unreachable();
    }

    private static readonly SpawnHdmaObject_Args* unk_91D59B = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x41, field_1 = 0x26, addr = 0xd5a2 }], 1);
    public static void VariaSuitPickup()  // 0x91D4E4
    {
        suit_pickup_color_math_R = 48;
        suit_pickup_color_math_G = Code8(0x91D4EF, 80);
        suit_pickup_color_math_B = Code8(0x91D4F4, 0x80);
        suit_pickup_palette_transition_color = 0;
        Samus_CancelSpeedBoost();
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 0;
        used_for_ball_bounce_on_landing = 0;
        samus_x_accel_mode = 0;
        elevator_status = 0;
        substate = 0;
        suit_pickup_light_beam_pos = 0;
        suit_pickup_light_beam_widening_speed = 256;
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 255;
        if (samus_movement_type == 3 || samus_movement_type == 20)
            QueueSfx1_Max9(0x32);
        if ((equipped_items & 0x20) != 0)
            samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        else
            samus_pose = kPose_00_FaceF_Powersuit;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        CallSomeSamusCode(0x15);
        samus_x_pos = (ushort)(layer1_x_pos + 120);
        samus_prev_x_pos = (ushort)(layer1_x_pos + 120);
        samus_y_pos = (ushort)(layer1_y_pos + 136);
        samus_prev_y_pos = (ushort)(layer1_y_pos + 136);
        QueueSfx2_Max6(0x56);
        SpawnHdmaObject(0x91, unk_91D59B);
    }

    private static readonly SpawnHdmaObject_Args* unk_91D673 = Table<SpawnHdmaObject_Args>([new SpawnHdmaObject_Args { field_0 = 0x41, field_1 = 0x26, addr = 0xd67a }], 1);
    public static void GravitySuitPickup()  // 0x91D5BA
    {
        suit_pickup_color_math_R = 48;
        suit_pickup_color_math_G = 73;
        suit_pickup_color_math_B = 144;
        suit_pickup_palette_transition_color = 1;
        Samus_CancelSpeedBoost();
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 0;
        used_for_ball_bounce_on_landing = 0;
        samus_x_accel_mode = 0;
        elevator_status = 0;
        substate = 0;
        suit_pickup_light_beam_pos = 0;
        suit_pickup_light_beam_widening_speed = 256;
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 255;
        if (samus_movement_type == kMovementType_03_SpinJumping || samus_movement_type == kMovementType_14_WallJumping)
            QueueSfx1_Max9(0x32);
        if ((equipped_items & 1) != 0)
            samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        else
            samus_pose = kPose_00_FaceF_Powersuit;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        CallSomeSamusCode(0x15);
        samus_x_pos = (ushort)(layer1_x_pos + 120);
        samus_prev_x_pos = (ushort)(layer1_x_pos + 120);
        samus_y_pos = (ushort)(layer1_y_pos + 136);
        samus_prev_y_pos = (ushort)(layer1_y_pos + 136);
        QueueSfx2_Max6(0x56);
        SpawnHdmaObject(0x91, unk_91D673);
    }

    public static void InitializeSuitPickupHdma()  // 0x91D692
    {
        reg_TM = 19;
        reg_TMW = 19;
        reg_TS = 4;
        reg_TSW = 4;
        next_gameplay_CGWSEL = 16;
        reg_W12SEL = 0;
        reg_W34SEL = 2;
        reg_WOBJSEL = 32;
        next_gameplay_CGADSUB = 51;
        reg_COLDATA[0] = suit_pickup_color_math_R;
        reg_COLDATA[1] = suit_pickup_color_math_G;
        reg_COLDATA[2] = suit_pickup_color_math_B;
        mov24(Ptr(ref hdma_ptr_1), 0x9800E4);
        mov24(Ptr(ref hdma_ptr_2), 0x98C8E4);
        mov24(Ptr(ref hdma_ptr_3), 0x999098);
        hdma_var_1 = 0;
    }

    public static void Samus_HandlePalette()
    {
        if ((samus_special_super_palette_flags & 0x8000) == 0 && ((HandleBeamChargePalettes() & 1) != 0 || (off_91D72D[Within(timer_for_shine_timer, off_91D72D.Length)]() & 1) == 0))
            CopyToSamusSuitPalette(off_91D727[samus_suit_palette_index >> 1]);
        HandleMiscSamusPalette();
    }

    public static byte HandleBeamChargePalettes()  // 0x91D743
    {
        if (charged_shot_glow_timer != 0)
        {
            if (hyper_beam_flag != 0)
            {
                if ((charged_shot_glow_timer & 1) == 0)
                {
                    if ((charged_shot_glow_timer & 0x1E) == 0)
                    {
                        charged_shot_glow_timer = 0;
                        return 1;
                    }
                    CopyToSamusSuitPalette(kSamusPalette_HyperBeam[(charged_shot_glow_timer & 0x1E) >> 1]);
                }
                --charged_shot_glow_timer;
                return 0;
            }
            if (--charged_shot_glow_timer != 0)
            {
                for (int i = 28; i >= 0; i -= 2)
                    palette_buffer[(i >> 1) + 193] = Code(0x91D7A1, 1023);
                return 0;
            }
            else
                return 1;
        }
        else if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Inactive) && flare_counter != 0 && !Sign16(flare_counter - Code(0x91D755, 60)))
        {
            ushort R36;
            if (samus_contact_damage_index == 4)
                R36 = kSamusPalette_PseudoScrew[samus_suit_palette_index >> 1];
            else
                R36 = kSamusPalette_NonPseudoScrew[samus_suit_palette_index >> 1];
            CopyToSamusSuitPalette(*(ushort*)RomPtr(0x91, (ushort)(R36 + samus_charge_palette_index)));
            ushort v1 = (ushort)(samus_charge_palette_index + 2);
            if (!Sign16(samus_charge_palette_index - 10))
                v1 = 0;
            samus_charge_palette_index = v1;
            return 0;
        }
        else
        {
            samus_charge_palette_index = 0;
            return HandleVisorPalette();
        }
    }

    public static byte HandleVisorPalette()  // 0x91D83F
    {
        if (timer_for_shine_timer == 8)
            return 0;
        if (fx_layer_blending_config_a == 40 || fx_layer_blending_config_a == 42)
        {
            ushort v1 = (ushort)(samus_visor_palette_timer_index - 1);
            samus_visor_palette_timer_index = v1;
            if ((byte)v1 != 0)
                return 0;
            samus_visor_palette_timer_index = (ushort)(v1 | 5);
            palette_buffer[196] = word_9BA3C0[(byte)(v1 >> 8) >> 1];
            int v2 = (byte)(v1 >> 8) + 2;
            if (Sign16(v2 - 12))
                samus_visor_palette_timer_index = (ushort)(swap16((ushort)v2) | (byte)samus_visor_palette_timer_index);
            else
                samus_visor_palette_timer_index = (ushort)((byte)samus_visor_palette_timer_index | 0x600);
            return 0;
        }
        else
        {
            samus_visor_palette_timer_index = 1537;
            return 0;
        }
    }

    public static void HandleMiscSamusPalette()  // 0x91D8A5
    {
        if (samus_special_super_palette_flags == 0)
        {
            ushort v0 = samus_hurt_flash_counter;
            if (samus_hurt_flash_counter == 0)
                return;
            if (samus_hurt_flash_counter == 2)
            {
                if (cinematic_function == 0 && (frame_handler_beta != Low(Fn.j_HandleDemoRecorder_2_0) || samus_pose != kPose_54_FaceL_Knockback))
                {
                    QueueSfx1_Max6(0x35);
                    goto LABEL_14;
                }
                v0 = samus_hurt_flash_counter;
            }
            if (!Sign16(v0 - 7))
                goto LABEL_17;
            if ((v0 & 1) != 0)
            {
                CopyToSamusSuitPalette(addr_word_9BA380);
                goto LABEL_17;
            }
        LABEL_14:
            if (cinematic_function != 0)
                CopyToSamusSuitPalette(addr_word_9BA3A0);
            else
                Samus_LoadSuitPalette();
        LABEL_17:
            ;
            ushort v1 = (ushort)(samus_hurt_flash_counter + 1);
            samus_hurt_flash_counter = v1;
            if (v1 == 40)
            {
                if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Inactive))
                {
                    if (samus_movement_type == kMovementType_03_SpinJumping || samus_movement_type == kMovementType_14_WallJumping)
                        CallSomeSamusCode(0x1C);
                    else if (!Sign16(flare_counter - 16) && (button_config_shoot_x & joypad1_lastkeys) != 0)
                        play_resume_charging_beam_sfx = 1;
                }
                else if (Sign16(grapple_beam_function + 0x37AA))
                    QueueSfx1_Max9(6);
            }
            else if (!Sign16(v1 - 60))
                samus_hurt_flash_counter = 0;
            return;
        }
        if ((samus_special_super_palette_flags & 0x8000) != 0)
        {
            CopyToSamusSuitPalette(kSamus_HyperBeamPalettes[samus_charge_palette_index]);
            bool v2 = (--special_samus_palette_timer & 0x8000) != 0;
            if (special_samus_palette_timer == 0 || v2)
            {
                special_samus_palette_timer = special_samus_palette_frame;
                if (!Sign16(++samus_charge_palette_index - 10))
                    samus_charge_palette_index = 0;
            }
        }
        else
        {
            if ((samus_special_super_palette_flags & 1) != 0)
                CopyToSamusSuitPalette(kSamus_SpeedBoostingPalettes[samus_suit_palette_index >> 1]);
            else
                Samus_LoadSuitPalette();
            ++samus_special_super_palette_flags;
        }
    }

    public static byte Samus_HandleScrewAttackSpeedBoostingPals()  // 0x91D9B2
    {
        ushort r20 = 0;
        ushort R36 = 0;
        ushort v1 = 0;
        ushort v2 = 0;
        bool v3 = false;
        ushort v4 = 0;
        ushort v5 = 0;
        if ((samus_suit_palette_index & 4) == 0)
        {
            r20 = Samus_GetTop_R20();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r20))
                    return 1;
            }
            else if (Sign16(fx_y_pos - r20) && (fx_liquid_options & 4) == 0)
                return 1;
        }
        if (samus_movement_type == kMovementType_03_SpinJumping)
        {
            if ((equipped_items & 8) == 0)
                goto LABEL_10;
            if (samus_anim_frame != 0)
            {
                if (!Sign16(samus_anim_frame - 27))
                    return 0;
                goto LABEL_18;
            }
            goto LABEL_21;
        }
        if (!(samus_movement_type == kMovementType_14_WallJumping))
            goto end_2;
        if ((equipped_items & 8) == 0)
            return 1;
        if (!!Sign16(samus_anim_frame - 3))
            goto end_1;
        LABEL_18:
        ;
        R36 = kSamusPal_ScrewAttack[samus_suit_palette_index >> 1];
        v1 = *(ushort*)RomPtr(0x91, (ushort)(R36 + special_samus_palette_frame));
        CopyToSamusSuitPalette(v1);
        v2 = (ushort)(special_samus_palette_frame + 2);
        if (special_samus_palette_frame >= 10)
            v2 = 0;
        special_samus_palette_frame = v2;
        return 1;
        end_1:
        ;
        LABEL_21:
        special_samus_palette_frame = 0;
        return 1;
        end_2:
        ;
        LABEL_10:
        if ((speed_boost_counter & 0xFF00) != 1024)
            return 1;
        v3 = (--special_samus_palette_timer & 0x8000) != 0;
        if (special_samus_palette_timer == 0 || v3)
        {
            special_samus_palette_timer = 4;
            R36 = kSamusPal_SpeedBoost[samus_suit_palette_index >> 1];
            if (special_samus_palette_frame > 6)
                special_samus_palette_frame = 6;
            v4 = *(ushort*)RomPtr(0x91, (ushort)(R36 + special_samus_palette_frame));
            CopyToSamusSuitPalette(v4);
            v5 = (ushort)(special_samus_palette_frame + 2);
            if (special_samus_palette_frame >= 6)
                v5 = 6;
            special_samus_palette_frame = v5;
        }
        return 1;
    }

    public static byte Samus_SpeedBoosterShinePals()  // 0x91DAC7
    {
        ushort v0 = samus_shine_timer;
        if (samus_shine_timer == 170)
        {
            ushort v4 = samus_shine_timer;
            QueueSfx3_Max9(0xC);
            v0 = v4;
        }
        samus_shine_timer = (ushort)(v0 - 1);
        if ((short)(v0 - 1) <= 0)
        {
            special_samus_palette_frame = 0;
            timer_for_shine_timer = 0;
            return 0;
        }
        else
        {
            ushort R36 = kSamusPal_SpeedBoostShine[samus_suit_palette_index >> 1];
            ushort v1 = *(ushort*)RomPtr(0x91, (ushort)(R36 + special_samus_palette_frame));
            CopyToSamusSuitPalette(v1);
            ushort v2 = (ushort)(special_samus_palette_frame + 2);
            if (!Sign16(special_samus_palette_frame - 10))
                v2 = 0;
            special_samus_palette_frame = v2;
            return 1;
        }
    }

    public static byte Samus_HandleShinesparkingPals()  // 0x91DB3A
    {
        bool v0 = (--samus_shine_timer & 0x8000) != 0;
        if (samus_shine_timer == 0 || v0)
        {
            timer_for_shine_timer = 0;
            special_samus_palette_frame = 0;
            return 0;
        }
        else
        {
            ushort R36 = kSamusPal_Shinespark[samus_suit_palette_index >> 1];
            ushort v1 = *(ushort*)RomPtr(0x91, (ushort)(R36 + special_samus_palette_frame));
            CopyToSamusSuitPalette(v1);
            ushort v2 = (ushort)(special_samus_palette_frame + 2);
            if (!Sign16(special_samus_palette_frame - 6))
                v2 = 0;
            special_samus_palette_frame = v2;
            return 1;
        }
    }

    public static byte Samus_HandleCrystalFlashPals()  // 0x91DB93
    {
        if ((samus_shine_timer & 0x8000) != 0)
        {
            WriteBeamPalette_A(equipped_beams);
            timer_for_shine_timer = 0;
            special_samus_palette_frame = 0;
            special_samus_palette_timer = 0;
            samus_shine_timer = 0;
            return 0;
        }
        else
        {
            if ((short)--samus_shine_timer <= 0)
            {
                samus_shine_timer = 5;
                Samus_Copy6PalColors(off_91DC28[special_samus_palette_frame >> 1]);
                ushort v0 = (ushort)(special_samus_palette_frame + 2);
                if (!Sign16(special_samus_palette_frame - 10))
                    v0 = 0;
                special_samus_palette_frame = v0;
            }
            bool v1 = (short)--*(ushort*)Ptr(ref suit_pickup_color_math_B) < 0;
            if (*(ushort*)Ptr(ref suit_pickup_color_math_B) == 0 || v1)
            {
                *(ushort*)Ptr(ref suit_pickup_color_math_B) = *(ushort*)((byte*)&stru_91DC00[0].timer + special_samus_palette_timer);
                Samus_Copy10PalColors(*(ushort*)((byte*)&stru_91DC00[0].ptr + special_samus_palette_timer));
                ushort v2 = (ushort)(special_samus_palette_timer + 4);
                if (!Sign16(special_samus_palette_timer - 36))
                    v2 = 0;
                special_samus_palette_timer = v2;
            }
            return 1;
        }
    }

    public static void Samus_Copy10PalColors(ushort v0)  // 0x91DC34
    {
        Copy(&palette_buffer[224], RomPtr(0x9B, v0), 20);
    }

    public static void Samus_Copy6PalColors(ushort j)  // 0x91DC82
    {
        Copy(&palette_buffer[234], RomPtr(0x9B, j), 12);
    }

    public static byte Samus_HandleXrayPals()  // 0x91DCB4
    {
        if ((demo_timer_counter & 0x8000) != 0)
        {
            timer_for_shine_timer = 0;
            special_samus_palette_frame = 0;
            special_samus_palette_timer = 0;
            demo_timer_counter = 0;
            return 0;
        }
        else
        {
            if (demo_timer_counter == 0)
            {
                if (Sign16(demo_input_pre_instr - 2))
                {
                    bool v0 = (--special_samus_palette_timer & 0x8000) != 0;
                    if (special_samus_palette_timer == 0 || v0)
                    {
                        special_samus_palette_timer = 5;
                        palette_buffer[196] = word_9BA3C0[special_samus_palette_frame >> 1];
                        if (Sign16(special_samus_palette_frame - 4))
                            special_samus_palette_frame += 2;
                    }
                    return 1;
                }
                special_samus_palette_frame = 6;
                special_samus_palette_timer = 1;
                demo_timer_counter = 1;
            }
            bool v2 = (--special_samus_palette_timer & 0x8000) != 0;
            if (special_samus_palette_timer != 0 && !v2)
                return 1;
            special_samus_palette_timer = 5;
            palette_buffer[196] = word_9BA3C0[special_samus_palette_frame >> 1];
            ushort v3 = (ushort)(special_samus_palette_frame + 2);
            if (!Sign16(special_samus_palette_frame - 10))
                v3 = 6;
            special_samus_palette_frame = v3;
            return 1;
        }
    }

    public static byte nullsub_164()  // 0x91DD31
    {
        return 0;
    }

    public static void CopyToSamusSuitPalette(ushort k)  // 0x91DD5B
    {
        Copy(&palette_buffer[192], (ushort*)RomPtr(0x9B, k), 32);
    }

    public static void CopyToSamusSuitTargetPalette(ushort k)  // 0x91DDD7
    {
        Copy(&target_palettes[192], (ushort*)RomPtr(0x9B, k), 32);
    }

    public static void Samus_CancelSpeedBoost()  // 0x91DE53
    {
        if (samus_has_momentum_flag != 0)
        {
            samus_has_momentum_flag = 0;
            speed_boost_counter = 0;
            special_samus_palette_frame = 0;
            special_samus_palette_timer = 0;
            if ((equipped_items & 0x20) != 0)
                CopyToSamusSuitPalette(addr_kSamusPalette_GravitySuit);
            else if ((equipped_items & 1) != 0)
                CopyToSamusSuitPalette(addr_kSamusPalette_VariaSuit);
            else
                CopyToSamusSuitPalette(addr_kSamusPalette_PowerSuit);
        }
        if ((speed_echoes_index & 0x8000) == 0)
        {
            speed_echoes_index = 0xffff;
            if (samus_pose_x_dir == 4)
            {
                speed_echo_xspeed[0] = 0xfff8;
                speed_echo_xspeed[1] = 0xfff8;
            }
            else
            {
                speed_echo_xspeed[0] = 8;
                speed_echo_xspeed[1] = 8;
            }
        }
    }

    public static void Samus_LoadSuitPalette()  // 0x91DEBA
    {
        if ((equipped_items & 0x20) != 0)
            CopyToSamusSuitPalette(addr_kSamusPalette_GravitySuit);
        else if ((equipped_items & 1) != 0)
            CopyToSamusSuitPalette(addr_kSamusPalette_VariaSuit);
        else
            CopyToSamusSuitPalette(addr_kSamusPalette_PowerSuit);
    }

    public static void Samus_LoadSuitTargetPalette()  // 0x91DEE6
    {
        if ((equipped_items & 0x20) != 0)
            CopyToSamusSuitTargetPalette(addr_kSamusPalette_GravitySuit);
        else if ((equipped_items & 1) != 0)
            CopyToSamusSuitTargetPalette(addr_kSamusPalette_VariaSuit);
        else
            CopyToSamusSuitTargetPalette(addr_kSamusPalette_PowerSuit);
    }

    public static void Samus_RestoreHealth(ushort a)  // 0x91DF12
    {
        ushort v1 = (ushort)(a + samus_health);
        samus_health = v1;
        if ((short)(v1 - samus_max_health) >= 0)
        {
            ushort v2 = (ushort)(samus_reserve_health + v1 - samus_max_health);
            if ((short)(v2 - samus_max_reserve_health) >= 0)
                v2 = samus_max_reserve_health;
            samus_reserve_health = v2;
            if (v2 != 0)
                if (reserve_health_mode == 0)
                    reserve_health_mode = 1;
            samus_health = samus_max_health;
        }
    }

    public static void Samus_DealDamage(ushort a)  // 0x91DF51
    {
        if ((a & 0x8000) == 0)
        {
            if (a != 300 && time_is_frozen_flag == 0)
            {
                samus_health -= a;
                if ((samus_health & 0x8000) != 0)
                    samus_health = 0;
            }
        }
        else
            InvalidInterrupt_Crash();
    }

    public static void Samus_RestoreMissiles(ushort a)  // 0x91DF80
    {
        ushort v1 = (ushort)(samus_missiles + a);
        samus_missiles = v1;
        if ((short)(v1 - samus_max_missiles) >= 0)
        {
            if (Sign16(samus_max_missiles - 99))
            {
                samus_reserve_missiles += (ushort)(v1 - samus_max_missiles);
                if ((short)(samus_reserve_missiles - samus_max_missiles) >= 0)
                    samus_reserve_missiles = samus_max_missiles;
            }
            else
            {
                samus_reserve_missiles += (ushort)(v1 - samus_max_missiles);
                if (!Sign16(samus_reserve_missiles - 99))
                    samus_reserve_missiles = 99;
            }
            samus_missiles = samus_max_missiles;
        }
    }

    public static void Samus_RestoreSuperMissiles(ushort a)  // 0x91DFD3
    {
        ushort v1 = (ushort)(samus_super_missiles + a);
        samus_super_missiles = v1;
        if ((short)(v1 - samus_max_super_missiles) >= 0 && v1 != samus_max_super_missiles)
            samus_super_missiles = samus_max_super_missiles;
    }

    public static void Samus_RestorePowerBombs(ushort a)  // 0x91DFF0
    {
        ushort v1 = (ushort)(samus_power_bombs + a);
        samus_power_bombs = v1;
        if ((short)(v1 - samus_max_power_bombs) >= 0 && v1 != samus_max_power_bombs)
            samus_power_bombs = samus_max_power_bombs;
    }

    private static readonly ushort word_909EAF = 0;
    private static readonly ushort word_909EAD = 1;
    private static readonly ushort word_909EB3 = 0;
    private static readonly ushort word_909EB1 = 1;
    private static readonly ushort word_909EA1 = 0x1c00;
    private static readonly ushort word_909EA7 = 0;
    public static void Samus_Initialize()  // 0x91E00D
    {
        ushort r18 = debug_invincibility;
        ushort v0 = 0xE0B;
        do
            *RomPtr_RAM(v0--) = 0;
        while ((short)(v0 - 0xA02) >= 0);
        if (game_state != kGameState_40_TransitionToDemo)
        {
            frame_handler_alfa = Low(Fn.EmptyFunction);
            if (loading_game_state == kGameState_34_CeresGoesBoom)
            {
                frame_handler_beta = Low(Fn.SetContactDamageIndexAndUpdateMinimap);
                samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
                samus_momentum_routine_index = 0xffff;
                samus_special_transgfx_index = 0;
                samus_hurt_switch_index = 0;
                Samus_LoadSuitPalette();
                samus_input_handler = Low(Fn.Samus_InputHandler_E913);
            }
            else
            {
                frame_handler_beta = Low(Fn.Samus_Func16);
                samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
                samus_momentum_routine_index = 0;
                samus_special_transgfx_index = 0;
                samus_hurt_switch_index = 0;
                samus_input_handler = Low(Fn.Samus_InputHandler_E913);
                debug_invincibility = r18;
            }
        }
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        if (area_index == 6)
            frame_handler_gamma = Low(Fn.Samus_Func3);
        else
            frame_handler_gamma = Low(Fn.nullsub_152);
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        UNUSED_word_7E0A5E = 0xf534;
        samus_prev_health_for_flash = 50;
        samus_visor_palette_timer_index = 1537;
        ushort v1 = 0;
        do
        {
            projectile_bomb_pre_instructions[v1 >> 1] = Low(Fn.ProjPreInstr_Empty);
            v1 += 2;
        }
        while ((short)(v1 - 20) < 0);
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        enable_horiz_slope_coll = 3;
        samus_hurt_flash_counter = 0;
        samus_special_super_palette_flags = 0;
        absolute_moved_last_frame_x_fract = word_909EAF;
        absolute_moved_last_frame_x = word_909EAD;
        absolute_moved_last_frame_y_fract = word_909EB3;
        absolute_moved_last_frame_y = word_909EB1;
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 255;
        samus_y_subaccel = word_909EA1;
        samus_y_accel = word_909EA7;
        fx_y_pos = 0xffff;
        lava_acid_y_pos = 0xffff;
        UpdateBeamTilesAndPalette();
        cinematic_function = 0;
        samus_pose = kPose_00_FaceF_Powersuit;
        *(ushort*)Ptr(ref samus_pose_x_dir) = 0;
        samus_prev_pose = 0;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = 0;
        samus_last_different_pose = 0;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = 0;
        enemy_index_to_shake = 0xffff;
        hud_item_index = 0;
        samus_auto_cancel_hud_item_index = 0;
        samus_invincibility_timer = 0;
        samus_knockback_timer = 0;
        samus_hurt_flash_counter = 0;
        debug_invincibility = 0;
        if (game_state == kGameState_40_TransitionToDemo)
            LoadDemoData();
        samus_prev_health_for_flash = samus_health;
    }

    private static readonly ConstTable<byte> byte_91E291 = Table<byte>([
        1, 1, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0,
    ], at: 0x91E291);
    public static byte Xray_Initialize()  // 0x91E16D
    {
        if (cooldown_timer == 7 && bomb_counter == 5 && samus_x_speed_divisor == 2 || !Sign16(samus_pose - kPose_A4_FaceR_LandJump) && (Sign16(samus_pose - kPose_A8_FaceR_Grappling) || !Sign16(samus_pose - kPose_E0_FaceR_LandJump_AimU) && Sign16(samus_pose - kPose_E8_FaceR_Drained_CrouchFalling)) || game_state != 8 || power_bomb_explosion_status != 0 || samus_y_speed != 0 || samus_y_subspeed != 0 || byte_91E291[samus_prev_movement_type] == 0)
            return 0;
        if (byte_91E291[samus_movement_type] == 1)
        {
            if (samus_pose_x_dir == 4)
                samus_new_pose_interrupted = kPose_D6_FaceL_Xray_Stand;
            else
                samus_new_pose_interrupted = kPose_D5_FaceR_Xray_Stand;
        }
        else
        {
            if (byte_91E291[samus_movement_type] != 2)
                return 0;
            if (samus_pose_x_dir == 4)
                samus_new_pose_interrupted = kPose_DA_FaceL_Xray_Crouch;
            else
                samus_new_pose_interrupted = kPose_D9_FaceR_Xray_Crouch;
        }
        time_is_frozen_flag = 1;
        samus_special_transgfx_index = 5;
        for (int i = 510; i >= 0; i -= 2)
            hdma_table_1[i >> 1] = 255;
        DisableEprojs();
        DisablePLMs();
        DisableAnimtiles();
        DisablePaletteFx();
        mov24(Ptr(ref hdma_ptr_1), 0x980001);
        *(ushort*)((byte*)Ptr(ref demo_num_input_frames) + 1) = 0;
        demo_input_prev = 0x98c8;
        mov24(Ptr(ref hdma_ptr_3), 0x999098);
        hdma_var_1 = 0;
        demo_input_pre_instr = 0;
        demo_input_instr_timer = 0;
        demo_input_instr_ptr = 0;
        demo_input = 0;
        demo_input_new = 0;
        if (samus_pose_x_dir == 4)
            xray_angle = 192;
        else
            xray_angle = 64;
        return 1;
    }

    public static void ResponsibleForXrayStandupGlitch()  // 0x91E2AD
    {
        if (samus_movement_type == kMovementType_05_Crouching)
        {
            if (samus_pose_x_dir == 4)
                samus_pose = kPose_28_FaceL_Crouch;
            else
                samus_pose = kPose_27_FaceR_Crouch;
        }
        else if (samus_pose_x_dir == kPose_04_FaceL_AimU)
            samus_pose = kPose_02_FaceL_Normal;
        else
            samus_pose = kPose_01_FaceR_Normal;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        samus_input_handler = Low(Fn.Samus_InputHandler_E913);
        demo_timer_counter = 0xffff;
        ushort r18 = (ushort)(kPoseParams[samus_pose].y_radius - samus_y_radius);
        if ((r18 & 0x8000) == 0)
        {
            samus_y_pos -= r18;
            samus_prev_y_pos = samus_y_pos;
        }
        EnableEprojs();
        EnablePLMs();
        EnableAnimtiles();
        EnablePaletteFx();
    }

    public static void MakeSamusFaceForward()  // 0x91E3F6
    {
        if ((equipped_items & 0x20) != 0 || (equipped_items & 1) != 0)
            samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        else
            samus_pose = kPose_00_FaceF_Powersuit;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        if (samus_y_radius != 24)
        {
            samus_y_pos -= 3;
            samus_prev_y_pos = samus_y_pos;
        }
        frame_handler_alfa = Low(Fn.Samus_FrameHandlerAlfa_Func13);
        frame_handler_beta = Low(Fn.SetContactDamageIndexAndUpdateMinimap);
        samus_new_pose = 0xffff;
        samus_new_pose_interrupted = 0xffff;
        samus_new_pose_transitional = 0xffff;
        samus_momentum_routine_index = 0;
        samus_special_transgfx_index = 0;
        samus_hurt_switch_index = 0;
        CallSomeSamusCode(0x1F);
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 0;
        used_for_ball_bounce_on_landing = 0;
        samus_x_accel_mode = 0;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        Samus_LoadSuitPalette();
    }

    public static void SomeMotherBrainScripts(ushort a)
    {
        if ((kSomeMotherBrainScripts[Within(a, kSomeMotherBrainScripts.Length)]() & 1) != 0)
        {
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
    }

    public static byte SomeMotherBrainScripts_0()  // 0x91E4F8
    {
        samus_y_pos -= (ushort)(21 - samus_y_radius);
        samus_prev_y_pos = samus_y_pos;
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_E9_FaceL_Drained_CrouchFalling;
        else
            samus_pose = kPose_E8_FaceR_Drained_CrouchFalling;
        samus_anim_frame_skip = 2;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 2;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        Samus_LoadSuitPalette();
        return 1;
    }

    public static byte SomeMotherBrainScripts_1()  // 0x91E571
    {
        samus_anim_frame_timer = 16;
        samus_anim_frame = 0;
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_EB_FaceL_Drained_Stand;
        else
            samus_pose = kPose_EA_FaceR_Drained_Stand;
        frame_handler_gamma = Low(Fn.nullsub_152);
        return 1;
    }

    public static byte SomeMotherBrainScripts_2()  // 0x91E59B
    {
        if (samus_pose == kPose_E8_FaceR_Drained_CrouchFalling || samus_pose == kPose_E9_FaceL_Drained_CrouchFalling)
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 13;
        }
        else if (samus_pose == kPose_EA_FaceR_Drained_Stand || samus_pose == kPose_EB_FaceL_Drained_Stand)
        {
            samus_anim_frame_timer = 1;
            samus_anim_frame = 4;
        }
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 2;
        return 1;
    }

    public static byte SomeMotherBrainScripts_3_EnableHyperBeam()  // 0x91E5F0
    {
        equipped_beams = 4105;
        UpdateBeamTilesAndPalette();
        SpawnPalfxObject(addr_stru_8DE1F0);
        hyper_beam_flag = Low(Fn.Samus_InputHandler);
        play_resume_charging_beam_sfx = 0;
        return 0;
    }

    public static byte SomeMotherBrainScripts_4()  // 0x91E60C
    {
        samus_anim_frame_timer = 16;
        samus_anim_frame = 8;
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_E9_FaceL_Drained_CrouchFalling;
        else
            samus_pose = kPose_E8_FaceR_Drained_CrouchFalling;
        return 1;
    }

    public static void nullsub_17()
    {
    }

    public static void SamusFunc_E633()
    {
        off_91E6E1[Within(samus_movement_type, off_91E6E1.Length)]();
        if ((equipped_items & 0x2000) != 0)
        {
            if (samus_has_momentum_flag != 0 && speed_boost_counter == 0)
            {
                special_samus_palette_timer = speed_boost_counter;
                special_samus_palette_frame = 0;
                speed_boost_counter = kSpeedBoostToCtr[0];
            }
        }
        else
        {
            speed_echoes_index = 0;
            speed_echo_xspeed[0] = 0;
            speed_echo_xspeed[1] = 0;
            samus_has_momentum_flag = 0;
            speed_boost_counter = 0;
            special_samus_palette_frame = 0;
            special_samus_palette_timer = 0;
            speed_echo_xpos[0] = 0;
            speed_echo_xpos[1] = 0;
            speed_echo_ypos[0] = 0;
            speed_echo_ypos[1] = 0;
        }
        if (grapple_beam_function == Low(Fn.GrappleBeamFunc_Inactive))
        {
            if ((equipped_beams & 0x1000) != 0)
            {
                if (!Sign16(flare_counter - 16))
                    QueueSfx1_Max6(0x41);
            }
            else
            {
                flare_counter = 0;
                flare_animation_frame = 0;
                flare_slow_sparks_anim_frame = 0;
                flare_fast_sparks_anim_frame = 0;
                flare_animation_timer = 0;
                flare_slow_sparks_anim_timer = 0;
                flare_fast_sparks_anim_timer = 0;
            }
        }
        else
        {
            LoadProjectilePalette(2);
            QueueSfx1_Max6(6);
        }
        Samus_LoadSuitPalette();
        if (Sign16(samus_health - 31))
            QueueSfx3_Max6(2);
    }

    public static void Samus_UpdatePreviousPose_0()  // 0x91E719
    {
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
    }

    public static void SamusFunc_E633_0()  // 0x91E733
    {
        if (samus_pose == 0)
            goto else_2;
        if (samus_pose == kPose_9B_FaceF_VariaGravitySuit && (equipped_items & 1) == 0 && (equipped_items & 0x20) == 0)
        {
            samus_pose = kPose_00_FaceF_Powersuit;
            goto LABEL_10;
        }
        goto end_2;
        else_2:
        ;
        if (!((equipped_items & 1) != 0 || (equipped_items & 0x20) != 0))
            goto end_1;
        samus_pose = kPose_9B_FaceF_VariaGravitySuit;
        LABEL_10:
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        Samus_UpdatePreviousPose_0();
        end_1:
        ;
        end_2:
        ;
    }

    public static void SamusFunc_E633_3()  // 0x91E776
    {
        if (samus_pose_x_dir == 4)
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = 260;
        else
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = 264;
        if (samus_pose != kPose_81_FaceR_Screwattack && samus_pose != kPose_82_FaceL_Screwattack)
        {
            if (samus_pose != kPose_1B_FaceR_SpaceJump && samus_pose != kPose_1C_FaceL_SpaceJump)
                goto LABEL_18;
            if ((equipped_items & 8) != 0)
            {
                if (samus_pose_x_dir == 4)
                    samus_pose = kPose_82_FaceL_Screwattack;
                else
                    samus_pose = kPose_81_FaceR_Screwattack;
                goto LABEL_18;
            }
            goto LABEL_15;
        }
        if ((equipped_items & 8) != 0)
            goto end_1;
        LABEL_15:
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_1A_FaceL_SpinJump;
        else
            samus_pose = kPose_19_FaceR_SpinJump;
        end_1:
        ;
        LABEL_18:
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        if (samus_pose_x_dir == 4)
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = 772;
        else
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = 776;
        Samus_UpdatePreviousPose_0();
    }

    public static void SamusFunc_E633_4()  // 0x91E83A
    {
        if ((equipped_items & Code(0x91E83D, 2)) != 0)
        {
            if (samus_pose_x_dir == 4)
                samus_pose = kPose_7A_FaceL_Springball_Ground;
            else
                samus_pose = kPose_79_FaceR_Springball_Ground;
            SamusFunc_F433();
            Samus_SetAnimationFrameIfPoseChanged();
            Samus_UpdatePreviousPose_0();
        }
    }

    public static void SamusFunc_E633_17()  // 0x91E867
    {
        if ((equipped_items & Code(0x91E86A, 2)) == 0)
        {
            if (samus_pose_x_dir == 4)
                samus_pose = kPose_41_FaceL_Morphball_Ground;
            else
                samus_pose = kPose_1D_FaceR_Morphball_Ground;
            SamusFunc_F433();
            Samus_SetAnimationFrameIfPoseChanged();
            Samus_UpdatePreviousPose_0();
        }
    }

    public static void SamusFunc_E633_20()  // 0x91E894
    {
        if ((equipped_items & 8) != 0)
            samus_anim_frame = 23;
        else
            samus_anim_frame = 3;
    }

    public static void nullsub_18()
    {
    }

    public static void Samus_HandleTransFromBlockColl()
    {
        if (input_to_pose_calc != 0)
            kSamus_HandleTransFromBlockColl[Within((byte)input_to_pose_calc, kSamus_HandleTransFromBlockColl.Length)]();
    }

    public static void Samus_HandleTransFromBlockColl_3()  // 0x91E8D8
    {
        samus_new_pose = samus_pose;
        samus_momentum_routine_index = 5;
    }

    public static void Samus_HandleTransFromBlockColl_4()  // 0x91E8E5
    {
        samus_new_pose = samus_pose;
        samus_momentum_routine_index = 5;
    }

    public static byte nullsub_18_U8()
    {
        return 0;
    }

    public static void Samus_HandleTransFromBlockColl_2()
    {
        if ((byte)(input_to_pose_calc >> 8) != 4)
        {
            ushort v0 = (ushort)(4 * (byte)(input_to_pose_calc >> 8));
            if (samus_pose_x_dir == 4)
                samus_new_pose = word_91E921[(v0 >> 1) + 1];
            else
                samus_new_pose = word_91E921[v0 >> 1];
            samus_momentum_routine_index = 5;
        }
    }

    public static void Samus_HandleTransFromBlockColl_1()  // 0x91E931
    {
        if ((byte)(input_to_pose_calc >> 8) != 4)
            if ((off_91E951[Within((byte)(input_to_pose_calc >> 8), off_91E951.Length)]() & 1) != 0)
                samus_momentum_routine_index = 0;
            else
                samus_momentum_routine_index = 5;
    }

    public static byte Samus_HandleTransFromBlockColl_1_0()  // 0x91E95D
    {
        short v0 = 0;
        if (samus_prev_movement_type2 == kMovementType_03_SpinJumping || samus_prev_movement_type2 == kMovementType_14_WallJumping)
        {
            if (samus_pose_x_dir == 4)
                samus_new_pose = kPose_A7_FaceL_LandSpinJump;
            else
                samus_new_pose = kPose_A6_FaceR_LandSpinJump;
            return 0;
        }
        else
        {
            v0 = kPoseParams[samus_pose].direction_shots_fired;
            if (v0 == 255)
            {
                if (samus_pose_x_dir == 4)
                    samus_new_pose = kPose_A5_FaceL_LandJump;
                else
                    samus_new_pose = kPose_A4_FaceR_LandJump;
                return 0;
            }
            else
            {
                if (v0 != 2 && v0 != 7)
                    goto LABEL_6;
                if ((button_config_shoot_x & joypad1_lastkeys) != 0)
                    goto end_1;
                v0 = kPoseParams[samus_pose].direction_shots_fired;
            LABEL_6:
                samus_new_pose = word_91E9F3[v0];
                return 0;
            end_1:
                ;
                if (samus_pose_x_dir == 4)
                    samus_new_pose = kPose_E7_FaceL_LandJump_Fire;
                else
                    samus_new_pose = kPose_E6_FaceR_LandJump_Fire;
                return 0;
            }
        }
    }

    public static byte Samus_HandleTransFromBlockColl_1_1()  // 0x91EA07
    {
        short v0;
        v0 = (short)(2 * used_for_ball_bounce_on_landing);
        if (2 * used_for_ball_bounce_on_landing != 0)
        {
            if (v0 == 2)
            {
                samus_new_pose = samus_pose;
                return 0;
            }
            if (v0 != 4)
                Unreachable();
        }
        else if (!Sign16(samus_y_speed - 3))
        {
            samus_new_pose = samus_pose;
            return 0;
        }
        if (samus_pose_x_dir == 4)
            samus_new_pose = kPose_41_FaceL_Morphball_Ground;
        else
            samus_new_pose = kPose_1D_FaceR_Morphball_Ground;
        return 0;
    }

    public static byte Samus_HandleTransFromBlockColl_1_2()  // 0x91EA48
    {
        if (samus_pose_x_dir == 4)
            samus_new_pose = 66;
        else
            samus_new_pose = 32;
        return 0;
    }

    public static byte Samus_HandleTransFromBlockColl_1_3()  // 0x91EA63
    {
        short v1;
        if ((button_config_jump_a & joypad1_lastkeys) != 0)
        {
            samus_new_pose = samus_pose;
            return 0;
        }
        v1 = (short)(2 * (byte)used_for_ball_bounce_on_landing);
        if (v1 != 0)
        {
            if (v1 == 2)
            {
                samus_new_pose = samus_pose;
                return 0;
            }
            if (v1 != 4)
                Unreachable();
        }
        else if (!Sign16(samus_y_speed - 3))
        {
            samus_new_pose = samus_pose;
            return 0;
        }
        if (samus_pose_x_dir == 4)
            samus_new_pose = kPose_7A_FaceL_Springball_Ground;
        else
            samus_new_pose = 121;
        return 0;
    }

    public static byte Samus_HandleTransFromBlockColl_1_5()  // 0x91EAB6
    {
        samus_new_pose = samus_pose;
        return 0;
    }

    public static void Samus_HandleTransFromBlockColl_5()  // 0x91EABE
    {
        if (samus_pose_x_dir == 4)
            samus_new_pose = kPose_84_FaceL_Walljump;
        else
            samus_new_pose = kPose_83_FaceR_Walljump;
        samus_momentum_routine_index = 5;
    }

    public static void Samus_CheckWalkedIntoSomething()  // 0x91EADE
    {
        int amt = 0;
        CheckSolidEnemyColl_Result cres_2 = default;
        CheckSolidEnemyColl_Result cres = default;
        if (samus_collides_with_solid_enemy != 0 && samus_movement_type == 1)
        {
            samus_new_pose = word_91EB74[*(&kPoseParams[0].direction_shots_fired + 8 * samus_pose)];
            samus_collides_with_solid_enemy = 0;
            return;
        }
        if (samus_new_pose == 0xFFFF || kPoseParams[samus_new_pose].movement_type != 1)
        {
            samus_collides_with_solid_enemy = 0;
            return;
        }
        if (!(samus_pose_x_dir != 4))
            goto end_1;
        samus_collision_direction = 1;
        amt = 0x10000;
        cres_2 = Samus_CheckSolidEnemyColl(amt);
        if (cres_2.collision == 0)
        {
            samus_collision_direction = 1;
            amt = 0x10000;
            goto LABEL_10;
        }
        LABEL_11:
        samus_new_pose = word_91EB74[*(&kPoseParams[0].direction_shots_fired + 8 * samus_new_pose)];
        samus_collides_with_solid_enemy = 0;
        return;
        end_1:
        ;
        samus_collision_direction = 0;
        amt = 0x10000;
        cres = Samus_CheckSolidEnemyColl(amt);
        if (cres.collision != 0)
            goto LABEL_11;
        amt = -0x10000;
        samus_collision_direction = 0;
        LABEL_10:
        Samus_MoveRight_NoSolidColl(amt);
        if (samus_collision_flag != 0)
            goto LABEL_11;
        samus_collides_with_solid_enemy = 0;
    }

    public static void nullsub_19()
    {
    }

    public static void nullsub_20()
    {
    }

    public static void nullsub_21()
    {
    }

    public static void nullsub_22()
    {
    }

    public static void Samus_HandleTransitions()
    {
        if ((samus_new_pose_transitional & 0x8000) != 0)
            goto end_2;
        if (samus_hurt_switch_index != 3)
        {
            if (samus_hurt_switch_index == 1)
                goto LABEL_7;
            goto LABEL_6;
        }
        if (!(samus_special_transgfx_index != 9))
            goto end_1;
        LABEL_6:
        samus_pose = samus_new_pose_transitional;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        LABEL_7:
        kSamus_HandleTransitionsC[Within(samus_hurt_switch_index, kSamus_HandleTransitionsC.Length)]();
        LABEL_15:
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        goto LABEL_16;
        end_1:
        ;
        end_2:
        ;
        if ((samus_new_pose_interrupted & 0x8000) == 0)
        {
            samus_pose = samus_new_pose_interrupted;
            if ((SamusFunc_F404() & 1) == 0)
                kSamus_HandleTransitionsB[Within(samus_special_transgfx_index, kSamus_HandleTransitionsB.Length)]();
            goto LABEL_15;
        }
        Samus_CheckWalkedIntoSomething();
        if ((samus_new_pose & 0x8000) == 0)
        {
            samus_pose = samus_new_pose;
            if ((SamusFunc_F404() & 1) == 0)
                kSamus_HandleTransitionsA[Within(samus_momentum_routine_index, kSamus_HandleTransitionsA.Length)]();
            goto LABEL_15;
        }
        LABEL_16:
        input_to_pose_calc = 0;
    }

    public static void Samus_HandleTransitionsA_1()  // 0x91EC50
    {
        if (samus_x_base_speed != 0 || samus_x_base_subspeed != 0)
        {
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
            samus_x_accel_mode = 2;
            Samus_CancelSpeedBoost();
            SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
            SamusFunc_EC80();
        }
        else
            Samus_HandleTransitionsA_2();
    }

    public static void Samus_HandleTransitionsA_6()  // 0x91EC85
    {
        samus_x_accel_mode = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        Samus_HandleTransitionsA_8();
    }

    public static void Samus_HandleTransitionsA_8()  // 0x91EC8E
    {
        Samus_CancelSpeedBoost();
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        SamusFunc_EC80();
    }

    public static void Samus_HandleTransitionsA_2()  // 0x91ECD0
    {
        samus_x_accel_mode = 0;
        Samus_CancelSpeedBoost();
    }

    public static void Samus_HandleTransitionsA_7()
    {
        int amt = 0;
        if (!Sign16(samus_pose - kPose_DB))
            goto else_2;
        amt = (short)word_91ED36[samus_pose - 53] << 16;
        if (amt == 0)
            goto end_1;
        LABEL_4:
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        amt = Samus_CollDetectChangedPose(amt);
        end_1:
        ;
        samus_y_pos += (ushort)(amt >> 16);
        samus_prev_y_pos = samus_y_pos;
        if (used_for_ball_bounce_on_landing != 0)
        {
            used_for_ball_bounce_on_landing = 0;
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 0;
        }
        goto end_2;
        else_2:
        ;
        if (!Sign16(samus_pose - kPose_F1_FaceR_CrouchTrans_AimU) && Sign16(samus_pose - kPose_F7_FaceR_StandTrans_AimU))
        {
            amt = 0x50000;
            goto LABEL_4;
        }
        end_2:
        ;
    }

    public static void Samus_HandleTransitionsB_1()
    {
        kSamus_HandleTransitionsB_1[Within(samus_prev_movement_type2, kSamus_HandleTransitionsB_1.Length)]();
        Samus_SetSpeedForKnockback_Y();
        bomb_jump_dir = 0;
        samus_contact_damage_index = 0;
        samus_hurt_flash_counter = 1;
    }

    public static byte Samus_HandleTransitionsB_1_10()  // 0x91EDA2
    {
        return 0;
    }

    public static byte Samus_HandleTransitionsB_1_11()  // 0x91EDA4
    {
        return 0;
    }

    public static byte Samus_HandleTransitionsB_1_6()  // 0x91EDA6
    {
        if (frame_handler_gamma == Low(Fn.Samus_Func9))
            return 0;
        else
            return Samus_HandleTransitionsB_1_0();
    }

    public static byte Samus_HandleTransitionsB_1_0()  // 0x91EDB0
    {
        if (samus_pose_x_dir == 4)
        {
            if (knockback_x_dir != 0)
            {
                if ((joypad1_lastkeys & 0x200) != 0)
                    knockback_dir = 5;
                else
                    knockback_dir = 2;
            }
            else if ((joypad1_lastkeys & 0x200) != 0)
                knockback_dir = 4;
            else
                knockback_dir = 1;
        }
        else if (knockback_x_dir != 0)
        {
            if ((joypad1_lastkeys & 0x100) != 0)
                knockback_dir = 5;
            else
                knockback_dir = 2;
        }
        else if ((joypad1_lastkeys & 0x100) != 0)
            knockback_dir = 4;
        else
            knockback_dir = 1;
        samus_movement_handler = Low(Fn.Samus_MoveHandler_Knockback);
        return 1;
    }

    public static byte Samus_HandleTransitionsB_1_4()  // 0x91EE27
    {
        if (samus_pose_x_dir == 4)
            knockback_dir = 1;
        else
            knockback_dir = 2;
        samus_movement_handler = Low(Fn.Samus_MoveHandler_Knockback);
        return 0;
    }

    public static byte Samus_HandleTransitionsB_1_7()  // 0x91EE48
    {
        if (samus_pose_x_dir == 4)
            knockback_dir = 1;
        else
            knockback_dir = 2;
        samus_movement_handler = Low(Fn.Samus_MoveHandler_Knockback);
        return 1;
    }

    public static void Samus_HandleTransitionsB_2()  // 0x91EE69
    {
        knockback_dir = 0;
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        samus_y_speed = 0;
        samus_y_subspeed = 0;
        samus_y_dir = 0;
        Samus_AlignBottomWithPrevPose();
    }

    public static void Samus_HandleTransitionsB_3()  // 0x91EE80
    {
        bomb_jump_dir = (ushort)((byte)bomb_jump_dir | 0x800);
        samus_movement_handler = Low(Fn.Samus_MoveHandler_BombJumpStart);
        if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            samus_input_handler = Low(Fn.nullsub_152);
    }

    public static void Samus_HandleTransitionsB_4()  // 0x91EEA1
    {
        Samus_InitJump();
    }

    public static void Samus_HandleTransitionsB_5()  // 0x91EEA6
    {
        switch (samus_movement_type)
        {
            case kMovementType_00_Standing: goto LABEL_5;
            case kMovementType_05_Crouching:
                if (samus_pose_x_dir == 4)
                    xray_angle = 192;
                else
                    xray_angle = 64;
                goto LABEL_11;
            case kMovementType_15_RanIntoWall:
            case kMovementType_01_Running:
            LABEL_5:
                if (samus_pose_x_dir == 4)
                    xray_angle = 192;
                else
                    xray_angle = 64;
            LABEL_11:
                samus_anim_frame = 2;
                samus_anim_frame_timer = 63;
                samus_movement_handler = Low(Fn.SamusMovementType_Xray);
                samus_input_handler = Low(Fn.Samus_Func20_);
                timer_for_shine_timer = 8;
                special_samus_palette_timer = 1;
                special_samus_palette_frame = 0;
                samus_shine_timer = 0;
                flare_counter = 0;
                flare_animation_frame = 0;
                flare_slow_sparks_anim_frame = 0;
                flare_fast_sparks_anim_frame = 0;
                flare_animation_timer = 0;
                flare_slow_sparks_anim_timer = 0;
                flare_fast_sparks_anim_timer = 0;
                QueueSfx1_Max6(9);
                break;
        }
    }

    public static void Samus_HandleTransitionsB_8()  // 0x91EF3B
    {
        samus_y_pos -= 5;
        samus_prev_y_pos = samus_y_pos;
        frame_handler_alfa = Low(Fn.EmptyFunction);
    }

    public static void Samus_HandleTransitionsB_9()  // 0x91EF4F
    {
        short v0;
        short v1;
        GrappleBeamFunc_BD95();
        v0 = (short)(samus_x_pos - samus_prev_x_pos);
        if ((short)(samus_x_pos - samus_prev_x_pos) < 0)
        {
            if (Sign16(v0 + 12))
                samus_prev_x_pos = (ushort)(samus_x_pos + 12);
        }
        else if (!Sign16(v0 - 13))
            samus_prev_x_pos = (ushort)(samus_x_pos - 12);
        v1 = (short)(samus_y_pos - samus_prev_y_pos);
        if ((short)(samus_y_pos - samus_prev_y_pos) < 0)
        {
            if (Sign16(v1 + 12))
                samus_prev_y_pos = (ushort)(samus_y_pos + 12);
        }
        else if (!Sign16(v1 - 13))
            samus_prev_y_pos = (ushort)(samus_y_pos - 12);
        Samus_CancelSpeedBoost();
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
    }

    public static void Samus_HandleTransitionsB_10()  // 0x91EFBC
    {
        GrappleBeamFunc_BEEB();
        Samus_HandleTransitionsB_9B();
    }

    public static void Samus_HandleTransitionsB_9B()  // 0x91EF53
    {
        short v0;
        short v1;
        v0 = (short)(samus_x_pos - samus_prev_x_pos);
        if ((short)(samus_x_pos - samus_prev_x_pos) < 0)
        {
            if (Sign16(v0 + 12))
                samus_prev_x_pos = (ushort)(samus_x_pos + 12);
        }
        else if (!Sign16(v0 - 13))
            samus_prev_x_pos = (ushort)(samus_x_pos - 12);
        v1 = (short)(samus_y_pos - samus_prev_y_pos);
        if ((short)(samus_y_pos - samus_prev_y_pos) < 0)
        {
            if (Sign16(v1 + 12))
                samus_prev_y_pos = (ushort)(samus_y_pos + 12);
        }
        else if (!Sign16(v1 - 13))
            samus_prev_y_pos = (ushort)(samus_y_pos - 12);
        Samus_CancelSpeedBoost();
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
    }

    public static void nullsub_23()  // 0x91EFDE
    {
    }

    public static void Samus_HandleTransitionsA_5()
    {
        kSamus_HandleTransitionsA_5[Within((byte)input_to_pose_calc, kSamus_HandleTransitionsA_5.Length)]();
    }

    public static void Samus_HandleTransitionsA_5_4()  // 0x91EFDF
    {
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        UNUSED_word_7E0B1A = 0;
        samus_y_dir = 2;
    }

    public static void Samus_HandleTransitionsA_5_2()  // 0x91EFEF
    {
        if (samus_y_dir != 1)
        {
            used_for_ball_bounce_on_landing = 0;
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_is_falling_flag = 1;
            samus_y_dir = 2;
        }
        UNUSED_word_7E0A18 = 0;
    }

    public static void sub_91EFC3()
    {
    }

    public static byte sub_91EFC3_rv()
    {
        return 0;
    }

    public static void Samus_HandleTransitionsA_5_1()
    {
        HandleLandingSoundEffectsAndGfx();
        if ((byte)(input_to_pose_calc >> 8) == 4)
            SamusFunc_F1D3();
        else if ((kSamus_HandleTransitionsA_5_1[Within((byte)(input_to_pose_calc >> 8), kSamus_HandleTransitionsA_5_1.Length)]() & 1) == 0)
        {
            UNUSED_word_7E0A18 = 0;
            samus_x_accel_mode = 0;
            samus_x_base_speed = 0;
            samus_x_base_subspeed = 0;
            SamusFunc_F1D3();
        }
    }

    public static void HandleLandingSoundEffectsAndGfx()  // 0x91F046
    {
        if ((samus_prev_movement_type2 == kMovementType_03_SpinJumping || samus_prev_movement_type2 == kMovementType_14_WallJumping) && cinematic_function == 0)
            if (samus_prev_pose == kPose_81_FaceR_Screwattack || samus_prev_pose == kPose_82_FaceL_Screwattack)
                QueueSfx1_Max6(0x34);
            else
                QueueSfx1_Max6(0x32);
        if (samus_y_speed != 0 && !Sign16(samus_y_speed - 5))
        {
            if (cinematic_function == 0)
                QueueSfx3_Max6(4);
        }
        else
        {
            if (samus_y_subspeed == 0)
                return;
            if (cinematic_function == 0)
                QueueSfx3_Max6(5);
        }
        HandleLandingGraphics();
    }

    public static void HandleLandingGraphics()
    {
        off_91F0AE[Within(area_index, off_91F0AE.Length)]();
    }

    public static void HandleLandingGraphics_Ceres()  // 0x91F0BE
    {
        atmospheric_gfx_frame_and_type[2] = 0;
        atmospheric_gfx_frame_and_type[3] = 0;
    }

    public static void HandleLandingGraphics_Crateria()
    {
        if (cinematic_function != 0)
            goto LABEL_13;
        if (room_index == 28)
        {
            HandleLandingGraphics_Norfair();
            return;
        }
        if ((short)(room_index - 16) >= 0)
            goto LABEL_13;
        if ((g_byte_91F0F3[room_index] & 1) != 0)
            goto end_1;
        if ((g_byte_91F0F3[room_index] & 2) != 0)
        {
            if (!Sign16(samus_y_pos - 944))
                goto LABEL_14;
        }
        else if ((g_byte_91F0F3[room_index] & 4) != 0)
            goto LABEL_14;
        LABEL_13:
        HandleLandingGraphics_Ceres();
        return;
        end_1:
        ;
        if (fx_type != 10)
            goto LABEL_13;
        LABEL_14:
        HandleLandingGraphics_Maridia();
    }

    public static void HandleLandingGraphics_Maridia()  // 0x91F116
    {
        ushort bottom = 0;
        bottom = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
            goto end_1;
        if (Sign16(fx_y_pos - bottom) && (fx_liquid_options & 4) == 0)
            return;
        LABEL_7:
        atmospheric_gfx_frame_and_type[2] = 256;
        atmospheric_gfx_frame_and_type[3] = 256;
        atmospheric_gfx_anim_timer[2] = 3;
        atmospheric_gfx_anim_timer[3] = 3;
        atmospheric_gfx_x_pos[2] = (ushort)(samus_x_pos + 4);
        atmospheric_gfx_x_pos[3] = (ushort)(samus_x_pos - 3);
        atmospheric_gfx_y_pos[2] = (ushort)(bottom - 4);
        atmospheric_gfx_y_pos[3] = (ushort)(bottom - 4);
        return;
        end_1:
        ;
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - bottom))
            goto LABEL_7;
    }

    public static void HandleLandingGraphics_Norfair()  // 0x91F166
    {
        ushort bottom = 0;
        bottom = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
            goto end_1;
        if (Sign16(fx_y_pos - bottom) && (fx_liquid_options & 4) == 0)
            return;
        LABEL_7:
        atmospheric_gfx_frame_and_type[2] = 1536;
        atmospheric_gfx_frame_and_type[3] = 1536;
        atmospheric_gfx_anim_timer[2] = 3;
        atmospheric_gfx_anim_timer[3] = 3;
        atmospheric_gfx_x_pos[2] = (ushort)(samus_x_pos + 8);
        atmospheric_gfx_x_pos[3] = (ushort)(samus_x_pos - 8);
        atmospheric_gfx_y_pos[2] = bottom;
        atmospheric_gfx_y_pos[3] = bottom;
        return;
        end_1:
        ;
        if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - bottom))
            goto LABEL_7;
    }

    public static void HandleLandingGraphics_Brinstar()  // 0x91F1B2
    {
        if (room_index == 8)
            HandleLandingGraphics_Norfair();
        else
            HandleLandingGraphics_Tourian();
    }

    public static void HandleLandingGraphics_Tourian()  // 0x91F1BA
    {
        if (!Sign16(room_index - 5) && (Sign16(room_index - 9) || room_index == 11))
            HandleLandingGraphics_Norfair();
        else
        {
            atmospheric_gfx_frame_and_type[2] = 0;
            atmospheric_gfx_frame_and_type[3] = 0;
        }
    }

    public static void SamusFunc_F1D3()  // 0x91F1D3
    {
        samus_is_falling_flag = 0;
        UNUSED_word_7E0B1A = 0;
        UNUSED_word_7E0B2A = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_y_dir = 0;
        UNUSED_word_7E0B38 = 0;
        used_for_ball_bounce_on_landing = 0;
    }

    public static byte Samus_HandleTransitionsA_5_1_0()  // 0x91F1EC
    {
        if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            samus_input_handler = Low(Fn.HandleAutoJumpHack);
        return 0;
    }

    public static byte Samus_MorphBallBounceNoSpringballTrans()  // 0x91F1FC
    {
        short v0;
        v0 = (short)(2 * used_for_ball_bounce_on_landing);
        if (2 * used_for_ball_bounce_on_landing != 0)
        {
            if (v0 == 2)
            {
                ++used_for_ball_bounce_on_landing;
                samus_y_dir = 1;
                samus_y_subspeed = g_word_909EB7;
                samus_y_speed = (ushort)(g_word_909EB5 - 1);
                return 1;
            }
            if (v0 != 4)
                Unreachable();
        }
        else if (!Sign16(samus_y_speed - 3))
        {
            ++used_for_ball_bounce_on_landing;
            samus_y_dir = 1;
            samus_y_subspeed = g_word_909EB7;
            samus_y_speed = g_word_909EB5;
            return 1;
        }
        used_for_ball_bounce_on_landing = 0;
        samus_y_dir = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        return 0;
    }

    public static byte Samus_HandleTransitionsA_5_1_2()  // 0x91F253
    {
        used_for_ball_bounce_on_landing = 0;
        enable_horiz_slope_coll = 3;
        return 0;
    }

    public static byte Samus_MorphBallBounceSpringballTrans()  // 0x91F25E
    {
        short v1;
        if ((button_config_jump_a & joypad1_lastkeys) != 0)
        {
            used_for_ball_bounce_on_landing = 0;
            Samus_InitJump();
            return 1;
        }
        v1 = (short)(2 * (byte)used_for_ball_bounce_on_landing);
        if (v1 != 0)
        {
            if (v1 == 2)
            {
                used_for_ball_bounce_on_landing = 1538;
                samus_y_dir = 1;
                samus_y_subspeed = g_word_909EB7;
                samus_y_speed = (ushort)(g_word_909EB5 - 1);
                return 1;
            }
            if (v1 != 4)
                Unreachable();
        }
        else if (!Sign16(samus_y_speed - 3))
        {
            used_for_ball_bounce_on_landing = 1537;
            samus_y_dir = 1;
            samus_y_subspeed = g_word_909EB7;
            samus_y_speed = g_word_909EB5;
            return 1;
        }
        used_for_ball_bounce_on_landing = 0;
        samus_y_dir = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        return 0;
    }

    public static byte Samus_HandleTransitionsA_5_1_5()  // 0x91F2CE
    {
        used_for_ball_bounce_on_landing = 0;
        return 0;
    }

    public static void Samus_HandleTransitionsA_5_5()  // 0x91F2D3
    {
        samus_x_accel_mode = 0;
        samus_collides_with_solid_enemy = 0;
        samus_is_falling_flag = 0;
        UNUSED_word_7E0B1A = 0;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        UNUSED_word_7E0A18 = 0;
        QueueSfx3_Max6(Code(0x91F2E8, 5));
    }

    public static void Samus_HandleTransitionsA_5_6()  // 0x91F2F0
    {
        if (samus_collides_with_solid_enemy != 0)
            if (samus_prev_movement_type2 == 9)
            {
                enable_horiz_slope_coll = (ushort)(samus_pose_x_dir != 4 ? 1 : 0);
                UNUSED_word_7E0A18 = 0;
            }
    }

    public static void Samus_HandleTransitionsC_1()  // 0x91F31D
    {
        knockback_dir = 0;
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        used_for_ball_bounce_on_landing = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        samus_is_falling_flag = 1;
        samus_y_dir = 2;
        Samus_AlignBottomWithPrevPose();
        if (samus_input_handler != Low(Fn.Samus_InputHandler_E91D))
            samus_input_handler = Low(Fn.Samus_InputHandler_E913);
    }

    public static void Samus_HandleTransitionsC_2()  // 0x91F34E
    {
        Samus_AlignBottomWithPrevPose();
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        if (game_state == kGameState_42_PlayingDemo)
            samus_input_handler = Low(Fn.Samus_InputHandler_E91D);
        else
            samus_input_handler = Low(Fn.Samus_InputHandler_E913);
    }

    public static void Samus_HandleTransitionsC_3()  // 0x91F36E
    {
        used_for_ball_bounce_on_landing = 0;
        samus_anim_frame_timer += samus_anim_frame_buffer;
    }

    public static void Samus_HandleTransitionsC_4()  // 0x91F37C
    {
        samus_x_pos = (ushort)(layer1_x_pos + 128);
        samus_prev_x_pos = (ushort)(layer1_x_pos + 128);
        samus_y_pos = (ushort)(layer1_y_pos + 128);
        samus_prev_y_pos = (ushort)(layer1_y_pos + 128);
    }

    public static void Samus_HandleTransitionsC_5()  // 0x91F397
    {
        samus_y_pos += 5;
        samus_prev_y_pos = samus_y_pos;
    }

    public static void Samus_HandleTransitionsC_6()  // 0x91F3A5
    {
        HandleJumpTransition();
    }

    public static void Samus_HandleTransitionsC_7()  // 0x91F3AA
    {
        short v0;
        short v1;
        v0 = (short)(samus_x_pos - samus_prev_x_pos);
        if ((short)(samus_x_pos - samus_prev_x_pos) < 0)
        {
            if (Sign16(v0 + 12))
                samus_prev_x_pos = (ushort)(samus_x_pos + 12);
        }
        else if (!Sign16(v0 - 13))
            samus_prev_x_pos = (ushort)(samus_x_pos - 12);
        v1 = (short)(samus_y_pos - samus_prev_y_pos);
        if ((short)(samus_y_pos - samus_prev_y_pos) < 0)
        {
            if (Sign16(v1 + 12))
                samus_prev_y_pos = (ushort)(samus_y_pos + 12);
        }
        else if (!Sign16(v1 - 13))
            samus_prev_y_pos = (ushort)(samus_y_pos - 12);
    }

    public static void Samus_HandleTransitionsC_8()  // 0x91F3FD
    {
        Samus_HandleTransitionsC_1();
        Samus_HandleTransitionsC_3();
    }

    public static byte SamusFunc_F404()  // 0x91F404
    {
        int v1;
        v1 = samus_pose;
        if (samus_pose != samus_prev_pose)
        {
            HandleCollDueToChangedPose();
            SamusFunc_F433();
            HandleJumpTransition();
            Samus_SetAnimationFrameIfPoseChanged();
            samus_anim_frame_skip = 0;
        }
        return (byte)(v1 != samus_pose ? 1 : 0);
    }

    public static void SamusFunc_F433()  // 0x91F433
    {
        *(ushort*)Ptr(ref samus_pose_x_dir) = *(ushort*)(&kPoseParams[0].pose_x_dir + 8 * samus_pose);
        SamusFunc_F468();
        if ((samus_prev_movement_type2 == kMovementType_03_SpinJumping || samus_prev_movement_type2 == kMovementType_14_WallJumping) && (equipped_items & 8) != 0)
            Samus_LoadSuitPalette();
    }

    public static void SamusFunc_F468()
    {
        if ((off_91F4A2[Within(samus_movement_type, off_91F4A2.Length)]() & 1) != 0)
        {
            *(ushort*)Ptr(ref samus_pose_x_dir) = *(ushort*)(&kPoseParams[0].pose_x_dir + 8 * samus_pose);
            if ((*(ushort*)Ptr(ref samus_pose_x_dir) & 0xFF00) == 3584)
            {
                off_91F4A2[14]();
                *(ushort*)Ptr(ref samus_pose_x_dir) = *(ushort*)(&kPoseParams[0].pose_x_dir + 8 * samus_pose);
            }
        }
    }

    public static byte SamusFunc_F468_Unused()  // 0x91F4DA
    {
        return 0;
    }

    public static byte SamusFunc_F468_Standing()  // 0x91F4DC
    {
        if ((kPoseParams[samus_pose].direction_shots_fired == 0 || kPoseParams[samus_pose].direction_shots_fired == 9) && (kPoseParams[samus_prev_pose].direction_shots_fired == 0 || kPoseParams[samus_prev_pose].direction_shots_fired == 9))
            samus_anim_frame_skip = 1;
        return 0;
    }

    public static byte SamusFunc_F468_Running()  // 0x91F50C
    {
        if (samus_prev_movement_type2 == 1)
            samus_anim_frame_skip = Low(Fn.Samus_InputHandler);
        if (UNUSED_word_7E0DF8 == 0)
            return 0;
        if (samus_pose == (kPose_44_FaceL_Turn_Crouch | kPose_01_FaceR_Normal))
        {
            samus_pose = kPose_25_FaceR_Turn_Stand;
            return 1;
        }
        if (samus_pose == (kPose_44_FaceL_Turn_Crouch | kPose_02_FaceL_Normal))
        {
            samus_pose = kPose_26_FaceL_Turn_Stand;
            return 1;
        }
        return 0;
    }

    public static byte SamusFunc_F468_NormalJump()  // 0x91F543
    {
        if (!(samus_pose != kPose_4E_FaceL_Jump_NoAim_NoMove_NoGun))
            goto end_4;
        if (!(samus_pose == kPose_4D_FaceR_Jump_NoAim_NoMove_NoGun || samus_pose == kPose_15_FaceR_Jump_AimU))
            goto end_1;
        LABEL_7:
        ;
        if (samus_shine_timer == 0)
            goto end_2;
        samus_pose = kPose_C7_FaceR_ShinesparkWindup_Vert;
        LABEL_11:
        Projectile_Func7_Shinespark();
        if (samus_prev_movement_type2 == kMovementType_02_NormalJumping)
            samus_prev_y_pos = --samus_y_pos;
        return 1;
        end_2:
        ;
        goto LABEL_14;
        end_1:
        ;
        if (samus_pose != kPose_16_FaceL_Jump_AimU && samus_pose != kPose_6A_FaceL_Jump_AimUL)
        {
            if (samus_pose != kPose_69_FaceR_Jump_AimUR)
                goto LABEL_14;
            goto LABEL_7;
        }
        end_4:
        ;
        if (samus_shine_timer != 0)
        {
            samus_pose = kPose_C8_FaceL_ShinesparkWindup_Vert;
            goto LABEL_11;
        }
        LABEL_14:
        if (samus_x_extra_run_speed != 0 || samus_x_extra_run_subspeed != 0)
            samus_x_accel_mode = 2;
        else
            samus_x_accel_mode = 0;
        if ((samus_pose == kPose_15_FaceR_Jump_AimU || samus_pose == kPose_16_FaceL_Jump_AimU) && (samus_prev_pose == kPose_55_FaceR_Jumptrans_AimU || samus_prev_pose == kPose_56_FaceL_Jumptrans_AimU))
            samus_anim_frame_skip = 1;
        if ((button_config_shoot_x & joypad1_newkeys) != 0)
            new_projectile_direction_changed_pose = (ushort)(kPoseParams[samus_pose].direction_shots_fired | 0x8000);
        return 0;
    }

    public static byte SamusFunc_F468_Crouching()  // 0x91F5EB
    {
        if ((samus_pose == kPose_85_FaceR_Crouch_AimU || samus_pose == kPose_86_FaceL_Crouch_AimU) && (samus_prev_pose == kPose_F1_FaceR_CrouchTrans_AimU || samus_prev_pose == kPose_F2_FaceL_CrouchTrans_AimU))
            samus_anim_frame_skip = 1;
        return 0;
    }

    public static byte SamusFunc_F468_Falling()  // 0x91F60D
    {
        if (samus_x_extra_run_speed != 0 || samus_x_extra_run_subspeed != 0)
            samus_x_accel_mode = 2;
        else
            samus_x_accel_mode = 0;
        return 0;
    }

    public static byte SamusFunc_F468_SpinJump()  // 0x91F624
    {
        ushort r20 = 0;
        if (samus_prev_movement_type2 == kMovementType_03_SpinJumping || samus_prev_movement_type2 == kMovementType_14_WallJumping)
        {
            samus_anim_frame_skip = 1;
            if ((samus_prev_pose_x_dir & 0xF) == 8)
            {
                if (*(ushort*)Ptr(ref samus_pose_x_dir) != 772)
                    goto LABEL_9;
            }
            else if ((samus_prev_pose_x_dir & 0xF) != 4 || *(ushort*)Ptr(ref samus_pose_x_dir) != 776)
                goto LABEL_9;
            AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
            Samus_CancelSpeedBoost();
            SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
            samus_x_accel_mode = 1;
        }
        LABEL_9:
        ;
        if (!(samus_pose_x_dir == 4))
            goto end_3;
        if ((equipped_items & 0x20) == 0)
        {
            r20 = Samus_GetTop_R20();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r20))
                    return 0;
            }
            else if (Sign16(fx_y_pos - r20) && (fx_liquid_options & 4) == 0)
                return 0;
        }
        if ((equipped_items & 8) != 0)
        {
            samus_pose = kPose_82_FaceL_Screwattack;
            goto LABEL_40;
        }
        if ((equipped_items & 0x200) != 0)
        {
            QueueSfx1_Max6(0x3E);
            samus_pose = kPose_1C_FaceL_SpaceJump;
            return 0;
        }
        if (!(samus_anim_frame_skip == 0 && cinematic_function == 0))
            goto end_2;
        LABEL_22:
        QueueSfx1_Max6(0x31);
        return 0;
        end_2:
        ;
        return 0;
        end_3:
        ;
        if ((equipped_items & 0x20) == 0)
        {
            r20 = Samus_GetTop_R20();
            if ((fx_y_pos & 0x8000) != 0)
            {
                if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - r20))
                    return 0;
            }
            else if (Sign16(fx_y_pos - r20) && (fx_liquid_options & 4) == 0)
                return 0;
        }
        if ((equipped_items & 8) == 0)
            goto end_1;
        samus_pose = kPose_81_FaceR_Screwattack;
        LABEL_40:
        if (samus_anim_frame_skip == 0)
            QueueSfx1_Max6(0x33);
        return 0;
        end_1:
        ;
        if ((equipped_items & 0x200) == 0)
        {
            if (samus_anim_frame_skip != 0 || cinematic_function != 0)
                return 0;
            goto LABEL_22;
        }
        QueueSfx1_Max6(0x3E);
        samus_pose = kPose_1B_FaceR_SpaceJump;
        return 0;
    }

    public static byte SamusFunc_F468_CrouchTransEtc()
    {
        ushort v0 = 0;
        if (!Sign16(samus_pose - kPose_F1_FaceR_CrouchTrans_AimU))
            goto else_2;
        if (!Sign16(samus_pose - kPose_DB))
            goto end_1;
        v0 = (ushort)(2 * (samus_pose - 53));
        LABEL_4:
        samus_momentum_routine_index = 7;
        return off_91F790[Within(v0 >> 1, off_91F790.Length)]();
        end_1:
        ;
        return off_91F7A8[Within(samus_pose - 219, off_91F7A8.Length)]();
        goto end_2;
        else_2:
        ;
        if (Sign16(samus_pose - kPose_F7_FaceR_StandTrans_AimU))
        {
            v0 = 0;
            goto LABEL_4;
        }
        samus_momentum_routine_index = 7;
        end_2:
        ;
        return 0;
    }

    public static byte Samus_CrouchTrans()  // 0x91F7B0
    {
        if (!Sign16((speed_boost_counter & 0xFF00) - 1024))
        {
            samus_shine_timer = Code(0x91F7BB, 180);
            timer_for_shine_timer = 1;
            special_samus_palette_frame = 0;
        }
        return 0;
    }

    public static byte Samus_StandOrUnmorphTrans()  // 0x91F7CC
    {
        return 0;
    }

    public static byte Samus_MorphTrans()  // 0x91F7CE
    {
        if ((equipped_items & 4) != 0)
        {
            if (samus_prev_movement_type2 == kMovementType_03_SpinJumping)
                samus_x_accel_mode = 2;
            bomb_spread_charge_timeout_counter = 0;
            return 0;
        }
        else
        {
            samus_pose = samus_prev_pose;
            return 1;
        }
    }

    public static byte MaybeUnused_sub_91F7F4()  // 0x91F7F4
    {
        if (samus_prev_movement_type2 == kMovementType_08_MorphBallFalling || samus_prev_movement_type2 == kMovementType_13_SpringBallFalling)
        {
            if ((equipped_items & 2) != 0)
                samus_pose = kPose_7D_FaceR_Springball_Fall;
            else
                samus_pose = kPose_31_FaceR_Morphball_Air;
        }
        else if ((equipped_items & 2) != 0)
            samus_pose = kPose_79_FaceR_Springball_Ground;
        else
            samus_pose = kPose_1D_FaceR_Morphball_Ground;
        return 1;
    }

    public static byte MaybeUnused_sub_91F840()  // 0x91F840
    {
        if (samus_prev_movement_type2 == kMovementType_08_MorphBallFalling || samus_prev_movement_type2 == kMovementType_13_SpringBallFalling)
        {
            if ((equipped_items & 2) != 0)
                samus_pose = kPose_7E_FaceL_Springball_Fall;
            else
                samus_pose = kPose_32_FaceL_Morphball_Air;
        }
        else if ((equipped_items & 2) != 0)
            samus_pose = kPose_7A_FaceL_Springball_Ground;
        else
            samus_pose = kPose_41_FaceL_Morphball_Ground;
        return 1;
    }

    public static byte SamusFunc_F468_Moonwalking()  // 0x91F88C
    {
        if (moonwalk_flag != 0)
            return 0;
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_25_FaceR_Turn_Stand;
        else
            samus_pose = kPose_26_FaceL_Turn_Stand;
        return 1;
    }

    public static byte SamusFunc_F468_DamageBoost()  // 0x91F8AE
    {
        return SamusFunc_F468_DamageBoost_();
    }

    public static byte SamusFunc_F468_DamageBoost_()  // 0x91F8CB
    {
        samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
        return 0;
    }

    public static byte SamusFunc_F468_TurningAroundOnGround()  // 0x91F8D3
    {
        if (samus_prev_pose != 0 && samus_prev_pose != kPose_9B_FaceF_VariaGravitySuit)
        {
            ushort v0 = kPoseParams[samus_prev_pose].direction_shots_fired;
            if (samus_prev_movement_type2 == kMovementType_10_Moonwalking)
            {
                new_projectile_direction_changed_pose = (ushort)(v0 | 0x100);
                if ((button_config_jump_a & joypad1_lastkeys) != 0)
                    samus_pose = kSamusTurnPose_Moonwalk[v0];
                else
                    samus_pose = kSamusTurnPose_Standing[v0];
            }
            else if (samus_prev_movement_type2 == 5)
                samus_pose = kSamusTurnPose_Crouching[v0];
            else
                samus_pose = kSamusTurnPose_Standing[v0];
        }
        AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_accel_mode = 1;
        return 1;
    }

    public static byte SamusFunc_F468_TurnAroundJumping()  // 0x91F952
    {
        samus_pose = kSamusTurnPose_Jumping[kPoseParams[samus_prev_pose].direction_shots_fired];
        AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_accel_mode = 1;
        return 1;
    }

    public static byte SamusFunc_F468_TurnAroundFalling()  // 0x91F98A
    {
        samus_pose = kSamusTurnPose_Falling[kPoseParams[samus_prev_pose].direction_shots_fired];
        AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_accel_mode = 1;
        return 1;
    }

    public static byte SamusFunc_F468_MorphBall()  // 0x91F9F4
    {
        if (samus_prev_movement_type2 == kMovementType_04_MorphBallOnGround || samus_prev_movement_type2 == kMovementType_08_MorphBallFalling)
            samus_anim_frame_skip = Low(Fn.Samus_InputHandler);
        SamusFunc_FA0A();
        return 0;
    }

    public static void SamusFunc_FA0A()  // 0x91FA0F
    {
        if (samus_prev_pose_x_dir == 8)
        {
            if (samus_pose_x_dir != 4)
                return;
            goto LABEL_5;
        }
        if (!(samus_pose_x_dir == 8))
            goto end_1;
        LABEL_5:
        ;
        AddToHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), (uint)samus_x_extra_run_speed << 16 | samus_x_extra_run_subspeed);
        Samus_CancelSpeedBoost();
        SetHiLo(Ptr(ref samus_x_extra_run_speed), Ptr(ref samus_x_extra_run_subspeed), 0);
        samus_x_accel_mode = 1;
        end_1:
        ;
    }

    public static byte SamusFunc_F468_Springball()  // 0x91FA56
    {
        if (samus_prev_movement_type2 == kMovementType_11_SpringBallOnGround || samus_prev_movement_type2 == kMovementType_12_SpringBallInAir || samus_prev_movement_type2 == kMovementType_13_SpringBallFalling)
            samus_anim_frame_skip = Low(Fn.Samus_InputHandler);
        SamusFunc_FA0A();
        return 0;
    }

    public static byte SamusFunc_F468_WallJumping()  // 0x91FA76
    {
        ushort bottom = Samus_GetBottom_R18();
        if ((fx_y_pos & 0x8000) != 0)
        {
            if ((lava_acid_y_pos & 0x8000) == 0 && Sign16(lava_acid_y_pos - bottom))
                return 0;
        }
        else if (Sign16(fx_y_pos - bottom) && (fx_liquid_options & 4) == 0)
            return 0;
        atmospheric_gfx_frame_and_type[3] = 1536;
        atmospheric_gfx_anim_timer[3] = 3;
        atmospheric_gfx_y_pos[3] = bottom;
        if (samus_pose_x_dir != 8)
        {
            atmospheric_gfx_x_pos[3] = (ushort)(samus_x_pos + 6);
            return 0;
        }
        atmospheric_gfx_x_pos[3] = (ushort)(samus_x_pos - 6);
        return 0;
    }

    public static byte SamusFunc_F468_Shinespark()
    {
        if (Sign16(samus_pose - kPose_CF_FaceR_Ranintowall_AimUR))
        {
            samus_movement_handler = kSamusFunc_F468_Shinespark[samus_pose - 201];
            samus_input_handler = Low(Fn.nullsub_152);
            speed_echoes_index = 0;
            speed_echo_xspeed[0] = 0;
            speed_echo_xspeed[1] = 0;
            speed_echo_xpos[0] = 0;
            speed_echo_xpos[1] = 0;
            QueueSfx3_Max9(0xF);
        }
        return 0;
    }

    public static void Samus_SetAnimationFrameIfPoseChanged()  // 0x91FB08
    {
        ushort t;
        if ((equipped_items & 0x20) != 0)
            t = samus_x_speed_divisor;
        else
        {
            ushort r = (ushort)(samus_y_pos + kPoseParams[samus_pose].y_radius - 1);
            if ((fx_y_pos & 0x8000) == 0)
                t = Sign16(fx_y_pos - r) && (fx_liquid_options & 4) == 0 ? Bank91_kSamusPhys_AnimDelayInWater : samus_x_speed_divisor;
            else if ((lava_acid_y_pos & 0x8000) != 0 || !Sign16(lava_acid_y_pos - r))
                t = samus_x_speed_divisor;
            else
                t = Bank91_kSamusPhys_AnimDelayInAcid;
        }
        if ((samus_anim_frame_skip & 0x8000) == 0 && samus_pose != samus_prev_pose)
        {
            samus_anim_frame = samus_anim_frame_skip;
            samus_anim_frame_timer = (ushort)(t + *RomPtr(0x91, (ushort)(kSamusAnimationDelayData[samus_pose] + samus_anim_frame_skip)));
        }
    }

    public static void SamusFunc_EC80()  // 0x91FB8E
    {
        if (samus_prev_movement_type2 != kMovementType_06_Falling && samus_movement_type == kMovementType_06_Falling)
        {
            samus_y_subspeed = 0;
            samus_y_speed = 0;
            samus_y_dir = 2;
        }
    }

    public static void nullsub_24()
    {
    }

    public static void nullsub_25()
    {
    }

    public static void HandleJumpTransition()
    {
        kHandleJumpTrans[Within(samus_movement_type, kHandleJumpTrans.Length)]();
    }

    public static void HandleJumpTransition_WallJump()  // 0x91FC08
    {
        if (samus_prev_movement_type2 != kMovementType_14_WallJumping)
            Samus_InitWallJump();
    }

    public static void HandleJumpTransition_SpringBallInAir()  // 0x91FC18
    {
        if (!(samus_pose == kPose_7F_FaceR_Springball_Air))
            goto end_1;
        if (samus_prev_movement_type2 != kMovementType_11_SpringBallOnGround)
            return;
        LABEL_6:
        Samus_InitJump();
        return;
        end_1:
        ;
        if (samus_pose == kPose_80_FaceL_Springball_Air && samus_prev_movement_type2 == kMovementType_11_SpringBallOnGround)
            goto LABEL_6;
    }

    public static void UNUSED_sub_91FC42()  // 0x91FC42
    {
        if (!(samus_pose == (kPose_44_FaceL_Turn_Crouch | kPose_01_FaceR_Normal | 0x20)))
            goto end_1;
        if (samus_prev_pose != 100)
            return;
        LABEL_6:
        Samus_InitJump();
        return;
        end_1:
        ;
        if (samus_pose == (kPose_44_FaceL_Turn_Crouch | kPose_02_FaceL_Normal | 0x20) && samus_prev_pose == 99)
            goto LABEL_6;
    }

    public static void HandleJumpTransition_NormalJump()  // 0x91FC66
    {
        if (samus_pose == kPose_4B_FaceR_Jumptrans || samus_pose == kPose_4C_FaceL_Jumptrans || !Sign16(samus_pose - kPose_55_FaceR_Jumptrans_AimU) && Sign16(samus_pose - kPose_5B))
        {
            if (samus_prev_pose == kPose_27_FaceR_Crouch || samus_prev_pose == kPose_28_FaceL_Crouch)
                samus_y_pos -= 10;
            Samus_InitJump();
        }
    }

    public static void HandleJumpTransition_SpinJump()  // 0x91FC99
    {
        if (samus_prev_movement_type2 != kMovementType_03_SpinJumping && samus_prev_movement_type2 != kMovementType_14_WallJumping
            && !(SharedCode.Has(HackRule.SpinJumpAgain) && samus_prev_movement_type2 is kMovementType_02_NormalJumping or kMovementType_06_Falling))
            Samus_InitJump();
    }

    public static void Samus_Func20()  // 0x91FCAF
    {
        if (samus_movement_type == 14)
        {
            if (samus_anim_frame == 2 && samus_anim_frame_timer == 1)
            {
                if (samus_pose_x_dir == 4)
                {
                    if (samus_pose == kPose_25_FaceR_Turn_Stand)
                        samus_pose = kPose_D6_FaceL_Xray_Stand;
                    else
                        samus_pose = kPose_DA_FaceL_Xray_Crouch;
                }
                else if (samus_pose == kPose_26_FaceL_Turn_Stand)
                    samus_pose = kPose_D5_FaceR_Xray_Stand;
                else
                    samus_pose = kPose_D9_FaceR_Xray_Crouch;
                SamusFunc_F433();
                Samus_SetAnimationFrameIfPoseChanged();
                samus_last_different_pose = samus_prev_pose;
                *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
                samus_prev_pose = samus_pose;
                *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
            }
        }
        else
        {
            if (samus_pose_x_dir == 4)
            {
                if ((button_config_right & joypad1_lastkeys) == 0)
                    return;
                xray_angle = (ushort)(256 - xray_angle);
                if (samus_movement_type == 5)
                    samus_pose = kPose_44_FaceL_Turn_Crouch;
                else
                    samus_pose = kPose_26_FaceL_Turn_Stand;
            }
            else
            {
                if ((button_config_left & joypad1_lastkeys) == 0)
                    return;
                xray_angle = (ushort)(256 - xray_angle);
                if (samus_movement_type == kMovementType_05_Crouching)
                    samus_pose = kPose_43_FaceR_Turn_Crouch;
                else
                    samus_pose = kPose_25_FaceR_Turn_Stand;
            }
            SamusFunc_F433();
            Samus_SetAnimationFrameIfPoseChanged();
            samus_last_different_pose = samus_prev_pose;
            *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
            samus_prev_pose = samus_pose;
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        }
    }

    public static void HandleCollDueToChangedPose()
    {
        CheckSolidEnemyColl_Result cres;
        int amt;
        short v0;
        if (samus_pose == 0 || samus_pose == kPose_9B_FaceF_VariaGravitySuit)
            return;
        solid_enemy_collision_flags = 0;
        block_collision_flags = 0;
        v0 = kPoseParams[samus_prev_pose].y_radius;
        if (!Sign16(v0 - kPoseParams[samus_pose].y_radius))
            return;
        samus_y_radius = kPoseParams[samus_prev_pose].y_radius;
        samus_y_radius_diff = (ushort)(kPoseParams[samus_pose].y_radius - v0);
        samus_collision_direction = 2;
        cres = Samus_CheckSolidEnemyColl((short)samus_y_radius_diff << 16);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
            solid_enemy_collision_flags = 1;
        samus_space_to_move_up_enemy = (ushort)(amt >> 16);
        samus_collision_direction = 3;
        cres = Samus_CheckSolidEnemyColl((short)samus_y_radius_diff << 16);
        samus_collision_flag = cres.collision;
        amt = cres.amt;
        if (samus_collision_flag != 0)
            solid_enemy_collision_flags |= 2;
        samus_space_to_move_down_enemy = (ushort)(amt >> 16);
        if (off_91FE8A[Within(solid_enemy_collision_flags, off_91FE8A.Length)]() != 0)
        {
            samus_pose = samus_prev_pose;
            return;
        }
        amt = Samus_CollDetectChangedPose((short)-samus_y_radius_diff << 16);
        if (samus_collision_flag != 0)
            block_collision_flags = 1;
        samus_space_to_move_up_blocks = (ushort)(amt >> 16);
        amt = Samus_CollDetectChangedPose((short)samus_y_radius_diff << 16);
        if (samus_collision_flag != 0)
            block_collision_flags |= 2;
        samus_space_to_move_down_blocks = (ushort)(amt >> 16);
        if (off_91FE92[Within(block_collision_flags, off_91FE92.Length)]() != 0)
            samus_pose = samus_prev_pose;
    }

    public static byte HandleCollDueToChangedPose_Solid_NoColl()  // 0x91FE9A
    {
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Solid_CollBoth()  // 0x91FE9C
    {
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Solid_CollAbove()  // 0x91FE9E
    {
        ushort v1 = samus_y_radius;
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        samus_collision_direction = 3;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl((short)(samus_y_radius_diff - samus_space_to_move_up_enemy) << 16);
        samus_y_radius = v1;
        samus_collision_flag = cres.collision;
        if (samus_collision_flag != 0)
            return 1;
        samus_space_to_move_up_enemy = (ushort)(cres.amt >> 16);
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Solid_CollBelow()  // 0x91FEDF
    {
        ushort v1 = samus_y_radius;
        samus_y_radius = kPoseParams[samus_pose].y_radius;
        samus_collision_direction = 2;
        CheckSolidEnemyColl_Result cres = Samus_CheckSolidEnemyColl((short)(samus_y_radius_diff - samus_space_to_move_down_enemy) << 16);
        samus_y_radius = v1;
        samus_collision_flag = cres.collision;
        if (samus_collision_flag != 0)
            return 1;
        samus_space_to_move_down_enemy = (ushort)(cres.amt >> 16);
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Block_CollAbove()  // 0x91FF20
    {
        int amt = Samus_CollDetectChangedPose((short)(samus_y_radius_diff - samus_space_to_move_up_blocks) << 16);
        if (samus_collision_flag != 0)
            return 1;
        if ((solid_enemy_collision_flags & 2) != 0)
            return HandleCollDueToChangedPose_Block_CollBoth();
        samus_y_pos += (ushort)(amt >> 16);
        samus_prev_y_pos = samus_y_pos;
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Block_CollBelow()  // 0x91FF49
    {
        int amt = Samus_CollDetectChangedPose((short)(samus_space_to_move_down_blocks - samus_y_radius_diff) << 16);
        if (samus_collision_flag != 0)
            return 1;
        if ((solid_enemy_collision_flags & 1) != 0)
            return HandleCollDueToChangedPose_Block_CollBoth();
        samus_y_pos -= (ushort)(amt >> 16);
        samus_prev_y_pos = samus_y_pos;
        return 0;
    }

    public static byte HandleCollDueToChangedPose_Block_NoColl()  // 0x91FF76
    {
        switch (solid_enemy_collision_flags)
        {
            case 0: return 0;
            case 1:
                samus_y_pos += samus_space_to_move_up_enemy;
                samus_prev_y_pos = samus_y_pos;
                return 0;
            case 2:
                samus_y_pos -= samus_space_to_move_down_enemy;
                samus_prev_y_pos = samus_y_pos;
                return 0;
            case 3: return HandleCollDueToChangedPose_Block_CollBoth();
            default:
                Unreachable();
                return 0;
        }
    }

    public static byte HandleCollDueToChangedPose_Block_CollBoth()  // 0x91FFA7
    {
        if (Sign16(samus_y_radius - 8))
            return 1;
        samus_pose = (ushort)(samus_pose_x_dir == 4 ? kPose_28_FaceL_Crouch : kPose_27_FaceR_Crouch);
        ushort r18 = kPoseParams[samus_pose].y_radius;
        if (Sign16(samus_y_radius - r18))
        {
            samus_y_pos += (ushort)(samus_y_radius - r18);
            samus_prev_y_pos = samus_y_pos;
        }
        return 0;
    }
}
