// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<byte> kDeathAnimationFrames = Table<byte>([
        5, 5, 5, 5, 1, 5, 5, 0, 1, 0, 5, 5, 5, 5, 5, 5, 5, 1, 1, 1, 5, 5, 5, 5, 5, 5, 5, 5,
    ], at: 0x9BB420);
    private static readonly ushort g_word_9BC118 = 24;
    private static readonly ushort g_word_9BC11A = 0xc;
    private static readonly ushort g_word_9BC11C = 5;
    private static readonly ushort g_word_9BC11E = 0x480;
    private static readonly ushort g_word_9BC120 = 0x300;
    private static readonly ConstTable<ushort> g_word_9BB7BF = Table<ushort>([
        0x8400, 0x8800, 0x8c00, 0x9000, 0x8000,
    ], at: 0x9BB7BF);
    private static readonly ConstTable<ushort> g_word_9BB7C9 = Table<ushort>([
        0x6200, 0x6400, 0x6600, 0x6800, 0x6000,
    ], at: 0x9BB7C9);
    private static readonly ConstTable<ushort> kShadesOfWhite = Table<ushort>([
        0x421, 0xc63, 0x14a5, 0x1ce7, 0x2529, 0x2d6b, 0x35ad, 0x4210, 0x4a52, 0x4e73, 0x5294, 0x56b5, 0x5ad6, 0x5ef7,
        0x6318, 0x6739, 0x6b5a, 0x6f7b, 0x739c, 0x77bd, 0x7bde, 0x7fff,
    ], at: 0x9BB835);
    private static readonly ConstTable<byte> kIsGrappleBannedForMovementType = Table<byte>([
        0, 0, 0, 1, 1, 0, 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 0, 1,
    ], at: 0x9BB8B8);
    private static byte* g_byte_9BB823 => RomPtr(0x9BB823);
    private static byte* g_byte_9BC9BA => RomPtr(0x9BC9BA);
    private static byte* g_byte_9BC9C4 => RomPtr(0x9BC9C4);
    private static ushort* g_off_9BA4B3 => (ushort*)RomPtr(0x9BA4B3);
    private static ushort* g_off_9BA4CB => (ushort*)RomPtr(0x9BA4CB);
    private static ushort* g_off_9BA4E3 => (ushort*)RomPtr(0x9BA4E3);
    private static ushort* g_off_9BB5C8 => (ushort*)RomPtr(0x9BB5C8);
    private static ushort* g_off_9BB6D2 => (ushort*)RomPtr(0x9BB6D2);
    private static ref ushort g_off_9BC342 => ref *(ushort*)RomPtr(0x9BC342);
    private static ref ushort g_off_9BC344 => ref *(ushort*)RomPtr(0x9BC344);
    private static ushort* g_off_9BC346 => (ushort*)RomPtr(0x9BC346);
    private static ushort* g_off_9BC3C6 => (ushort*)RomPtr(0x9BC3C6);
    private static ushort* g_off_9BC3EE => (ushort*)RomPtr(0x9BC3EE);
    private static ushort* g_off_9BC416 => (ushort*)RomPtr(0x9BC416);
    private static ushort* g_word_93A225 => (ushort*)RomPtr(0x93A225);
    private static ushort* g_word_93A22B => (ushort*)RomPtr(0x93A22B);
    private static GrappleBeamSpecialAngles* grapple_beam_special_angles => (GrappleBeamSpecialAngles*)RomPtr(0x9BC43E);
    private static ushort* kDeathSequencePals_Suitless => (ushort*)RomPtr(0x9BB80F);
    private static byte* kFlareAnimDelays_Main => RomPtr(0x90C487);
    private static ushort* kGrappleBeam_0x0d1a_offs_NoRun => (ushort*)RomPtr(0x9BC14A);
    private static ushort* kGrappleBeam_0x0d1a_offs_Run => (ushort*)RomPtr(0x9BC19A);
    private static ushort* kGrappleBeam_0x0d1c_offs_NoRun => (ushort*)RomPtr(0x9BC15E);
    private static ushort* kGrappleBeam_0x0d1c_offs_Run => (ushort*)RomPtr(0x9BC1AE);
    private static ushort* kGrappleBeam_Ext_Xvel => (ushort*)RomPtr(0x9BC0DB);
    private static ushort* kGrappleBeam_Ext_Yvel => (ushort*)RomPtr(0x9BC0EF);
    private static ushort* kGrappleBeam_Init_EndAngle => (ushort*)RomPtr(0x9BC104);
    private static ushort* kGrappleBeam_OriginX_NoRun => (ushort*)RomPtr(0x9BC122);
    private static ushort* kGrappleBeam_OriginX_Run => (ushort*)RomPtr(0x9BC172);
    private static ushort* kGrappleBeam_OriginY_NoRun => (ushort*)RomPtr(0x9BC136);
    private static ushort* kGrappleBeam_OriginY_Run => (ushort*)RomPtr(0x9BC186);
    private static byte* kGrappleBeam_SwingingData => RomPtr(0x9BC1C2);
    private static byte* kGrappleBeam_SwingingData2 => RomPtr(0x9BC2C2);
    private static byte* kGrappleBeam_SwingingData3 => RomPtr(0x9BC302);

    public static void ProjectileTrail_Func5(ushort k, ushort j)  // 0x9BA3CC
    {
        ushort R22 = ProjectileInsts_GetValue(k);
        ushort r18;
        ushort r20;
        if ((ceres_status & 0x8000) == 0)
        {
            int v2 = k >> 1;
            r18 = projectile_x_pos[v2];
            r20 = projectile_y_pos[v2];
        }
        else
        {
            Point16U pt = CalcExplosion_Mode7(k);
            r18 = (ushort)(layer1_x_pos + pt.x);
            r20 = (ushort)(layer1_y_pos + pt.y);
        }
        int v3 = k >> 1;
        ushort v4 = projectile_type[v3];
        ushort v5;
        if ((v4 & 0x20) != 0)
            v5 = (ushort)(g_off_9BA4E3[projectile_type[v3] & 0xF] + 2 * (projectile_dir[v3] & 0xF));
        else if ((v4 & 0x10) != 0)
            v5 = (ushort)(g_off_9BA4CB[projectile_type[v3] & 0xF] + 2 * (projectile_dir[v3] & 0xF));
        else
            v5 = (ushort)(g_off_9BA4B3[projectile_type[v3] & 0xF] + 2 * (projectile_dir[v3] & 0xF));
        ushort v6 = (ushort)(*(ushort*)RomPtr(0x9B, v5) + 4 * R22);
        byte* p = RomPtr(0x9B, v6);
        int v7 = j >> 1;
        projectiletrail_left_y_pos[v7] = (ushort)(r20 + (sbyte)p[1] - 4);
        projectiletrail_left_x_pos[v7] = (ushort)(r18 + (sbyte)p[0] - 4);
        projectiletrail_right_y_pos[v7] = (ushort)(r20 + (sbyte)p[3] - 4);
        projectiletrail_right_x_pos[v7] = (ushort)(r18 + (sbyte)p[2] - 4);
    }

    public static void StartSamusDeathAnimation()  // 0x9BB3A7
    {
        ushort v0 = samus_movement_type;
        if (samus_movement_type == 3)
            QueueSfx1_Max6(0x32);
        ushort v1 = kDeathAnimationFrames[v0];
        if (samus_pose_x_dir == 4)
            samus_pose = kPose_D8_FaceL_CrystalFlashEnd;
        else
            samus_pose = kPose_D7_FaceR_CrystalFlashEnd;
        SamusFunc_F433();
        Samus_SetAnimationFrameIfPoseChanged();
        samus_last_different_pose = samus_prev_pose;
        *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
        samus_prev_pose = samus_pose;
        *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
        samus_anim_frame_skip = 0;
        samus_anim_frame = v1;
        samus_x_pos -= layer1_x_pos;
        samus_y_pos -= layer1_y_pos;
    }

    public static void DrawSamusStartingDeathAnim_()  // 0x9BB43C
    {
        Samus_DrawStartingDeathAnim();
    }

    public static ushort HandleSamusDeathSequence()  // 0x9BB441
    {
        if (Sign16(g_word_7E0DE6 - 4))
            QueueTransferOfSamusDeathSequence((ushort)(2 * g_word_7E0DE6));
        if (Sign16(++g_word_7E0DE6 - 60))
        {
            bool v0 = (--game_options_screen_index & 0x8000) != 0;
            if (game_options_screen_index == 0 || v0)
            {
                if (g_word_7E0DE4 != 0)
                {
                    g_word_7E0DE4 = 0;
                    game_options_screen_index = 3;
                }
                else
                {
                    g_word_7E0DE4 = 1;
                    game_options_screen_index = 1;
                }
                CopyPalettesForSamusDeath((ushort)(g_word_7E0DE4 * 2));
            }
            return 0;
        }
        else
        {
            HandleSamusDeathSequence_Helper2();
            substate = (ushort)((joypad2_last & 0xB0) == (kButton_A | kButton_L | kButton_R) ? 1 : 0);
            return 1;
        }
    }

    public static void HandleSamusDeathSequence_Helper2()  // 0x9BB4B6
    {
        ushort* v0 = (ushort*)RomPtr(0x9B, g_off_9BB5C8[samus_suit_palette_index >> 1]);
        Copy(&palette_buffer[192], RomPtr(0x9B, *v0), 32);
        Copy(&palette_buffer[240], RomPtr(0x9B, addr_word_9BA120), 32);
        QueueTransferOfSamusDeathSequence(8);
        game_options_screen_index = g_byte_9BB823[0];
        g_word_7E0DE4 = 0;
        g_word_7E0DE6 = 0;
        GameState_24_SamusNoHealth_Explosion_2();
    }

    public static void CopyPalettesForSamusDeath(ushort v0)  // 0x9BB5CE
    {
        int r20 = g_off_9BB6D2[samus_suit_palette_index >> 1];
        ushort* v1 = (ushort*)RomPtr(0x9B, (ushort)(r20 + v0));
        Copy(&palette_buffer[192], RomPtr(0x9B, *v1), 32);
        Copy(&palette_buffer[240], RomPtr(0x9B, kDeathSequencePals_Suitless[v0 >> 1]), 32);
    }

    public static void QueueTransferOfSamusDeathSequence(ushort v0)  // 0x9BB6D8
    {
        ushort v1 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 1024;
        v1 += 2;
        int v2 = v0 >> 1;
        gVramWriteEntry(v1)->size = g_word_9BB7BF[v2];
        v1 += 2;
        Lo(ref gVramWriteEntry(v1++)->size) = 0x9B;
        gVramWriteEntry(v1)->size = g_word_9BB7C9[v2];
        vram_write_queue_tail = (ushort)(v1 + 2);
    }

    public static ushort GameState_24_SamusNoHealth_Explosion_Helper()  // 0x9BB701
    {
        GameState_24_SamusNoHealth_Explosion_1();
        return GameState_24_SamusNoHealth_Explosion_2();
    }

    public static void GameState_24_SamusNoHealth_Explosion_1()  // 0x9BB710
    {
        if (substate == 0 && g_word_7E0DE4 != 0)
        {
            int v0 = g_word_7E0DE6;
            ushort* dst = (ushort*)(g_ram + 0xc000);
            for (int i = 0; i < 192; i++)
                dst[i] = kShadesOfWhite[v0];
            for (int i = 208; i < 240; i++)
                dst[i] = kShadesOfWhite[v0];
            if (Sign16(g_word_7E0DE6 - 20))
                ++g_word_7E0DE6;
        }
    }

    public static ushort GameState_24_SamusNoHealth_Explosion_2()  // 0x9BB758
    {
        bool v0 = (--game_options_screen_index & 0x8000) != 0;
        if (game_options_screen_index == 0 || v0)
        {
            if (!Sign16(++g_word_7E0DE4 - 9))
            {
                g_word_7E0DE6 = 21;
                GameState_24_SamusNoHealth_Explosion_1();
                substate = 0;
                return 1;
            }
            if (substate == 0 || Sign16(g_word_7E0DE4 - 2))
            {
                game_options_screen_index = g_byte_9BB823[2 * g_word_7E0DE4];
                CopyPalettesForSamusDeath((ushort)(2 * g_byte_9BB823[2 * g_word_7E0DE4 + 1]));
            }
            else
                game_options_screen_index = g_byte_9BB823[2 * g_word_7E0DE4];
        }
        DrawSamusSuitExploding();
        return 0;
    }

    public static void CancelGrappleBeamIfIncompatiblePose()  // 0x9BB861
    {
        short v0 = 0;
        if (kIsGrappleBannedForMovementType[samus_movement_type] == 0)
            goto end_1;
        LABEL_2:
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive))
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
        return;
        end_1:
        ;
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive) && Sign16(grapple_beam_function + 0x3882))
        {
            v0 = kPoseParams[samus_pose].direction_shots_fired;
            if ((v0 & 0xF0) == 0)
            {
                if (v0 == grapple_beam_direction)
                    return;
                if (grapple_varCF6 != 0)
                {
                    QueueSfx1_Max6(7);
                    grapple_beam_function = Low(Fn.GrappleBeamFunc_FireGoToCancel);
                    return;
                }
            }
            goto LABEL_2;
        }
    }

    public static byte CheckIfGrappleIsConnectedToBlock()  // 0x9BB8F1
    {
        grapple_beam_extension_x_velocity = 0;
        grapple_beam_extension_y_velocity = 0;
        if ((BlockReactGrapple() & 1) == 0)
            return 0;
        samus_grapple_flags = 1;
        return 1;
    }

    public static int ProcessEnemyGrappleBeamColl(ushort a, ushort r18)  // 0x9BB907
    {
        switch (a)
        {
            case 0:
            case 2: return -1;
            case 3: return 1;
            case 1:
            case 4:
            case 5: return 0;
            case 6:
                r18 = *((ushort*)RomPtr(0xA0, r18) + 3);
                if ((equipped_items & 0x20) != 0)
                    r18 >>= 2;
                else if ((equipped_items & 1) != 0)
                    r18 >>= 1;
                Samus_DealDamage(r18);
                samus_invincibility_timer = 96;
                samus_knockback_timer = 5;
                knockback_x_dir = (ushort)(samus_pose_x_dir == 4 ? 1 : 0);
                return 1;
            default:
                Unreachable();
                return 0;
        }
    }

    public static void CallGrappleNextFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.GrappleNext_SwingClockwise: GrappleNext_SwingClockwise(); return;
            case Fn.GrappleNext_SwingAntiClockwise: GrappleNext_SwingAntiClockwise(); return;
            case Fn.GrappleNext_StandAimRight: GrappleNext_StandAimRight(); return;
            case Fn.GrappleNext_StandAimDownRight: GrappleNext_StandAimDownRight(); return;
            case Fn.GrappleNext_StandAimDownLeft: GrappleNext_StandAimDownLeft(); return;
            case Fn.GrappleNext_StandAimLeft: GrappleNext_StandAimLeft(); return;
            case Fn.GrappleNext_CrouchAimRight: GrappleNext_CrouchAimRight(); return;
            case Fn.GrappleNext_CrouchAimDownRight: GrappleNext_CrouchAimDownRight(); return;
            case Fn.GrappleNext_CrouchAimDownLeft: GrappleNext_CrouchAimDownLeft(); return;
            case Fn.GrappleNext_CrouchAimLeft: GrappleNext_CrouchAimLeft(); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleConnectingGrapple()  // 0x9BB97C
    {
        if (samus_movement_type == kMovementType_1A_GrabbedByDraygon)
        {
            grapple_beam_function = Low(Fn.GrappleBeamFunc_ConnectedLockedInPlace);
            grapple_beam_length_delta = 0;
        }
        else
        {
            int v1 = 2 * grapple_beam_direction;
            if (samus_y_speed != 0 || samus_y_subspeed != 0)
            {
                grapple_beam_function = g_off_9BC3EE[v1];
                CallGrappleNextFunc((uint)(g_off_9BC3EE[v1 + 1] | 0x9B0000));
            }
            else if (samus_movement_type == 5)
            {
                grapple_beam_function = g_off_9BC416[v1];
                CallGrappleNextFunc((uint)(g_off_9BC416[v1 + 1] | 0x9B0000));
            }
            else
            {
                grapple_beam_function = g_off_9BC3C6[v1];
                CallGrappleNextFunc((uint)(g_off_9BC3C6[v1 + 1] | 0x9B0000));
            }
        }
    }

    public static void GrappleNext_SwingClockwise()  // 0x9BB9D9
    {
        samus_new_pose_interrupted = kPose_B2_FaceR_Grapple_Air;
        HandleConnectingGrapple_Swinging();
    }

    public static void GrappleNext_SwingAntiClockwise()  // 0x9BB9E2
    {
        samus_new_pose_interrupted = kPose_B3_FaceL_Grapple_Air;
        HandleConnectingGrapple_Swinging();
    }

    public static void GrappleNext_StandAimRight()  // 0x9BB9EA
    {
        samus_new_pose_interrupted = kPose_A8_FaceR_Grappling;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_StandAimDownRight()  // 0x9BB9F3
    {
        samus_new_pose_interrupted = kPose_AA_FaceR_Grappling_AimDR;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_StandAimDownLeft()  // 0x9BB9FC
    {
        samus_new_pose_interrupted = kPose_AB_FaceL_Grappling_AimDL;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_StandAimLeft()  // 0x9BBA05
    {
        samus_new_pose_interrupted = kPose_A9_FaceL_Grappling;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_CrouchAimRight()  // 0x9BBA0E
    {
        samus_new_pose_interrupted = kPose_B4_FaceR_Grappling_Crouch;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_CrouchAimDownRight()  // 0x9BBA17
    {
        samus_new_pose_interrupted = kPose_B6_FaceR_Grappling_Crouch_AimDR;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_CrouchAimDownLeft()  // 0x9BBA20
    {
        samus_new_pose_interrupted = kPose_B7_FaceL_Grappling_Crouch_AimDL;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void GrappleNext_CrouchAimLeft()  // 0x9BBA29
    {
        samus_new_pose_interrupted = kPose_B5_FaceL_Grappling_Crouch;
        HandleConnectingGrapple_StuckInPlace();
    }

    public static void HandleConnectingGrapple_Swinging()  // 0x9BBA61
    {
        samus_special_transgfx_index = 9;
        ushort v0 = swap16(CalculateAngleFromXY((ushort)(samus_x_pos - grapple_beam_end_x_pos), (ushort)(samus_y_pos - grapple_beam_end_y_pos)));
        grapple_beam_end_angle16 = v0;
        grapple_beam_end_angles_mirror = v0;
        grapple_beam_length_delta = 0;
        if (!Sign16(grapple_beam_length - 64))
            grapple_beam_length -= 24;
        BlockFunc_AC11();
    }

    public static void HandleConnectingGrapple_StuckInPlace()  // 0x9BBA9B
    {
        samus_special_transgfx_index = 10;
        ushort v0 = swap16(CalculateAngleFromXY((ushort)(samus_x_pos - grapple_beam_end_x_pos), (ushort)(samus_y_pos - grapple_beam_end_y_pos)));
        grapple_beam_end_angle16 = v0;
        grapple_beam_end_angles_mirror = v0;
        grapple_beam_length_delta = 0;
        if (!Sign16(grapple_beam_length - 64))
            grapple_beam_length -= 24;
        BlockFunc_AC11();
    }

    public static byte HandleSpecialGrappleBeamAngles()  // 0x9BBAD5
    {
        ushort v0 = 7;
        while (grapple_beam_end_angle16 != grapple_beam_special_angles[v0].field_0)
            if ((--v0 & 0x8000) != 0)
                return 0;
        samus_new_pose_interrupted = grapple_beam_special_angles[v0].field_2;
        samus_x_pos = (ushort)(grapple_beam_end_x_pos + grapple_beam_special_angles[v0].field_4);
        samus_y_pos = (ushort)(grapple_beam_end_y_pos + grapple_beam_special_angles[v0].field_6);
        grapple_beam_function = grapple_beam_special_angles[v0].field_8;
        samus_special_transgfx_index = 0;
        slow_grabble_scrolling_flag = 0;
        short v2 = (short)(samus_x_pos - samus_prev_x_pos);
        if ((short)(samus_x_pos - samus_prev_x_pos) < 0)
        {
            if (Sign16(v2 + 12))
                samus_prev_x_pos = (ushort)(samus_x_pos + 12);
        }
        else if (!Sign16(v2 - 13))
            samus_prev_x_pos = (ushort)(samus_x_pos - 12);
        short v3 = (short)(samus_y_pos - samus_prev_y_pos);
        if ((short)(samus_y_pos - samus_prev_y_pos) < 0)
        {
            if (Sign16(v3 + 12))
                samus_prev_y_pos = (ushort)(samus_y_pos + 12);
        }
        else if (!Sign16(v3 - 13))
            samus_prev_y_pos = (ushort)(samus_y_pos - 12);
        return 1;
    }

    public static void GrappleBeamFunc_BB64()  // 0x9BBB64
    {
        if ((joypad1_newkeys & kButton_Up) != 0)
        {
            if (grapple_beam_length != 0)
                grapple_beam_length_delta = 0xfffe;
        }
        else if ((joypad1_newkeys & kButton_Down) != 0)
            if (Sign16(grapple_beam_length - 64))
                grapple_beam_length_delta = 2;
            else
                grapple_beam_length = 64;
        if (Sign16((grapple_beam_end_angle_hi << 8) - 0x4000) || !Sign16((grapple_beam_end_angle_hi << 8) + 0x4000))
            goto LABEL_13;
        if ((joypad1_lastkeys & 0x200) == 0)
            goto else_2;
        if (grapple_beam_end_angle_hi << 8 == 0x8000 && grapple_beam_unkD26 == 0)
            grapple_beam_unkD26 = 256;
        if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
            grapple_beam_unkD2A = (ushort)(g_word_9BC11A >> 1);
        else
            grapple_beam_unkD2A = g_word_9BC11A;
        goto end_2;
        else_2:
        ;
        if ((joypad1_lastkeys & 0x100) != 0)
            goto end_1;
        LABEL_13:
        grapple_beam_unkD2A = 0;
        return;
        end_1:
        ;
        if (grapple_beam_end_angle_hi << 8 == 0x8000 && grapple_beam_unkD26 == 0)
            grapple_beam_unkD26 = 0xff00;
        if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
            grapple_beam_unkD2A = (ushort)-(g_word_9BC11A >> 1);
        else
            grapple_beam_unkD2A = (ushort)-g_word_9BC11A;
        end_2:
        ;
    }

    public static void GrappleBeamFunc_BC1F()  // 0x9BBC1F
    {
        if ((grapple_beam_end_angle16 & 0xC000) == 0xC000)
        {
            grapple_beam_unkD2C = (ushort)-(g_word_9BC11C >> 2);
            if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                grapple_beam_unkD28 = (ushort)-(g_word_9BC118 >> 3);
            else
                grapple_beam_unkD28 = (ushort)-(g_word_9BC118 >> 2);
        }
        else if (Sign16(grapple_beam_end_angle16))
        {
            if (grapple_beam_end_angle_hi << 8 == 0x8000)
            {
                grapple_beam_unkD28 = 0;
                grapple_beam_unkD2C = 0;
                ushort v0 = grapple_beam_unkD26;
                if ((grapple_beam_unkD26 & 0x8000) != 0)
                    v0 = (ushort)~(grapple_beam_unkD26 - 1);
                if (Sign16((byte)(v0 >> 8) - 1))
                    grapple_beam_unkD26 = 0;
            }
            else
            {
                grapple_beam_unkD2C = (ushort)-g_word_9BC11C;
                if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                    grapple_beam_unkD28 = (ushort)-(g_word_9BC118 >> 1);
                else
                    grapple_beam_unkD28 = (ushort)-g_word_9BC118;
            }
        }
        else if ((grapple_beam_end_angle16 & 0x4000) != 0)
        {
            grapple_beam_unkD2C = g_word_9BC11C;
            if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                grapple_beam_unkD28 = (ushort)(g_word_9BC118 >> 1);
            else
                grapple_beam_unkD28 = g_word_9BC118;
        }
        else
        {
            grapple_beam_unkD2C = (ushort)(g_word_9BC11C >> 2);
            if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                grapple_beam_unkD28 = (ushort)(g_word_9BC118 >> 3);
            else
                grapple_beam_unkD28 = (ushort)(g_word_9BC118 >> 2);
        }
    }

    public static void GrappleBeamFunc_BCFF()  // 0x9BBCFF
    {
        grapple_beam_unkD26 += (ushort)(grapple_beam_unkD2A + grapple_beam_unkD28);
        if (((grapple_beam_unkD26 ^ grapple_beam_end_angle16) & 0x8000) != 0)
            grapple_beam_unkD26 += grapple_beam_unkD2C;
        if ((grapple_beam_unkD26 & 0x8000) == 0)
        {
            if (grapple_beam_unkD26 >= g_word_9BC11E)
                grapple_beam_unkD26 = g_word_9BC11E;
        }
        else if ((ushort)-grapple_beam_unkD26 >= g_word_9BC11E)
            grapple_beam_unkD26 = (ushort)-g_word_9BC11E;
    }

    public static void GrappleBeamFunc_BD44()  // 0x9BBD44
    {
        if (grapple_beam_unkD30 != 0 && (button_config_jump_a & joypad1_newkeys) != 0)
            if (grapple_beam_unkD26 != 0)
            {
                if ((grapple_beam_unkD26 & 0x8000) != 0)
                {
                    if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                        grapple_beam_unkD2E = (ushort)-(g_word_9BC120 >> 1);
                    else
                        grapple_beam_unkD2E = (ushort)-g_word_9BC120;
                }
                else if (grapple_beam_flags != 0 && (grapple_beam_flags & 1) != 0)
                    grapple_beam_unkD2E = (ushort)(g_word_9BC120 >> 1);
                else
                    grapple_beam_unkD2E = g_word_9BC120;
            }
            else
                grapple_beam_unkD2E = 0;
    }

    public static void GrappleBeamFunc_BD95()  // 0x9BBD95
    {
        ushort v0 = 0;
        ushort v1 = 0;
        ushort v2 = 0;
        ushort v3 = 0;
        v0 = abs16(grapple_beam_unkD26);
        if (!!Sign16(v0 - 64))
            goto end_1;
        slow_grabble_scrolling_flag = 1;
        LABEL_7:
        samus_anim_frame_timer = 15;
        v1 = kGrappleBeam_SwingingData[(byte)(grapple_beam_end_angles_mirror >> 8)];
        samus_anim_frame = v1;
        goto LABEL_8;
        end_1:
        ;
        slow_grabble_scrolling_flag = 0;
        if (grapple_beam_end_angle_hi << 8 != 0x8000)
            goto LABEL_7;
        if (Sign16(samus_anim_frame - 64))
        {
            samus_anim_frame_timer = 8;
            samus_anim_frame = 64;
        }
        v1 = kGrappleBeam_SwingingData[(byte)(grapple_beam_end_angles_mirror >> 8)];
        LABEL_8:
        ;
        v2 = (ushort)(2 * v1);
        if ((abs16(grapple_beam_unkD2E) & 0xFF00) == 256)
        {
            v3 = samus_anim_frame;
            if (!Sign16(samus_anim_frame - 64))
                v3 = 16;
            samus_anim_frame = (ushort)(v3 + 32);
        }
        if (samus_pose_x_dir == 4)
        {
            samus_x_pos = (ushort)(x_pos_of_start_of_grapple_beam + (sbyte)kGrappleBeam_SwingingData2[v2]);
            samus_y_pos = (ushort)(y_pos_of_start_of_grapple_beam + (sbyte)kGrappleBeam_SwingingData2[v2 + 1]);
        }
        else
        {
            samus_x_pos = (ushort)(x_pos_of_start_of_grapple_beam + (sbyte)kGrappleBeam_SwingingData3[v2]);
            samus_y_pos = (ushort)(y_pos_of_start_of_grapple_beam + (sbyte)kGrappleBeam_SwingingData3[v2 + 1]);
        }
        x_pos_of_start_of_grapple_beam_prevframe = x_pos_of_start_of_grapple_beam;
        y_pos_of_start_of_grapple_beam_prevframe = y_pos_of_start_of_grapple_beam;
        GrappleBeamFunc_BE98();
    }

    public static void GrappleBeamFunc_BE98()  // 0x9BBE98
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

    public static void GrappleBeamFunc_BEEB()  // 0x9BBEEB
    {
        int v0 = grapple_beam_direction;
        samus_x_pos = (ushort)(x_pos_of_start_of_grapple_beam - kGrappleBeam_OriginX_NoRun[v0]);
        x_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1a_offs_NoRun[v0] + samus_x_pos);
        samus_y_pos = (ushort)(y_pos_of_start_of_grapple_beam - kGrappleBeam_OriginY_NoRun[v0]);
        y_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1c_offs_NoRun[v0] + samus_y_pos);
    }

    public static void GrappleBeamFunc_BF1B()  // 0x9BBF1B
    {
        ushort r22 = kPoseParams[samus_pose].y_offset_to_gfx;
        ushort v0 = (ushort)(2 * grapple_beam_direction);
        if (samus_pose == kPose_49_FaceL_Moonwalk || samus_pose == kPose_4A_FaceR_Moonwalk || samus_movement_type != 1)
        {
            int v1 = v0 >> 1;
            x_pos_of_start_of_grapple_beam = (ushort)(kGrappleBeam_OriginX_NoRun[v1] + samus_x_pos);
            x_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1a_offs_NoRun[v1] + samus_x_pos);
            y_pos_of_start_of_grapple_beam = (ushort)(kGrappleBeam_OriginY_NoRun[v1] + samus_y_pos - r22);
            y_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1c_offs_NoRun[v1] + samus_y_pos - r22);
        }
        else
        {
            int v2 = v0 >> 1;
            x_pos_of_start_of_grapple_beam = (ushort)(kGrappleBeam_OriginX_Run[v2] + samus_x_pos);
            x_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1a_offs_Run[v2] + samus_x_pos);
            y_pos_of_start_of_grapple_beam = (ushort)(kGrappleBeam_OriginY_Run[v2] + samus_y_pos - r22);
            y_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1c_offs_Run[v2] + samus_y_pos - r22);
        }
    }

    public static void UpdateGrappleBeamTilesAndIncrFlameCtr()  // 0x9BBFA5
    {
        UpdateGrappleBeamTiles();
        if (Sign16(flare_counter - 120))
            ++flare_counter;
    }

    public static void UpdateGrappleBeamTiles()  // 0x9BBFBD
    {
        if ((--grapple_point_anim_timer & 0x8000) != 0)
        {
            grapple_point_anim_timer = 5;
            grapple_point_anim_ptr += 512;
            if ((short)(grapple_point_anim_ptr - g_off_9BC344) >= 0)
                grapple_point_anim_ptr = g_off_9BC342;
        }
        ushort v0 = vram_write_queue_tail;
        gVramWriteEntry(vram_write_queue_tail)->size = 32;
        v0 += 2;
        gVramWriteEntry(v0)->size = grapple_point_anim_ptr;
        v0 += 2;
        Lo(ref gVramWriteEntry(v0++)->size) = 154;
        gVramWriteEntry(v0)->size = 25088;
        vram_write_queue_tail = (ushort)(v0 + 2);
        ushort v1 = (ushort)(grapple_beam_end_angle_hi >> 1 & 0xFE);
        v0 += 2;
        gVramWriteEntry(v0)->size = 128;
        v0 += 2;
        gVramWriteEntry(v0)->size = g_off_9BC346[v1 >> 1];
        v0 += 2;
        Lo(ref gVramWriteEntry(v0++)->size) = 154;
        gVramWriteEntry(v0)->size = 25104;
        vram_write_queue_tail = (ushort)(v0 + 2);
    }

    public static void HandleGrappleBeamFlare()  // 0x9BC036
    {
        if (flare_counter != 0)
        {
            if (flare_counter == 1)
            {
                flare_animation_frame = 16;
                flare_animation_timer = 3;
            }
            if ((--flare_animation_timer & 0x8000) != 0)
            {
                ushort v0 = ++flare_animation_frame;
                if (kFlareAnimDelays_Main[flare_animation_frame] == 254)
                {
                    flare_animation_frame -= kFlareAnimDelays_Main[(ushort)(flare_animation_frame + 1)];
                    v0 = flare_animation_frame;
                }
                flare_animation_timer = kFlareAnimDelays_Main[v0];
            }
            ushort r22;
            if (samus_pose_x_dir == 4)
                r22 = (ushort)(flare_animation_frame + g_word_93A22B[0]);
            else
                r22 = (ushort)(flare_animation_frame + g_word_93A225[0]);
            ushort r20 = (ushort)(x_pos_of_start_of_grapple_beam_prevframe - layer1_x_pos);
            ushort r18 = (ushort)(y_pos_of_start_of_grapple_beam_prevframe - layer1_y_pos);
            if ((y_pos_of_start_of_grapple_beam_prevframe - layer1_y_pos & 0xFF00) != 0)
            { }
            else
                DrawBeamGrappleSpritemap(r22, r20, r18);
        }
    }

    public static void GrappleBeamHandler()  // 0x9BC490
    {
        ushort r18;
        if (grapple_varCF6 != 0)
            --grapple_varCF6;
        samus_grapple_flags &= 0xfffe;
        CancelGrappleBeamIfIncompatiblePose();
        CallGrappleBeamFunc((uint)(grapple_beam_function | 0x9B0000));
        if (grapple_beam_function != Low(Fn.GrappleBeamFunc_Inactive) && Sign16(grapple_beam_function - Low(Fn.GrappleBeamFunc_Cancel)) && (samus_suit_palette_index & 4) == 0 && fx_type != 0 && After(r18 = Samus_GetBottom_R18(), (fx_y_pos & 0x8000) == 0) && Sign16(fx_y_pos - r18))
            grapple_beam_flags |= 1;
        else
            grapple_beam_flags &= 0xfffe;
    }

    public static void GrappleBeamFunc_Inactive()  // 0x9BC4F0
    {
        if ((button_config_shoot_x & joypad1_newkeys) != 0 || (button_config_shoot_x & joypad1_newinput_samusfilter) != 0)
            GrappleBeamFunc_FireGoToCancel();
        else if (flare_counter != 0)
        {
            flare_counter = 0;
            flare_animation_frame = 0;
            flare_slow_sparks_anim_frame = 0;
            flare_fast_sparks_anim_frame = 0;
            flare_animation_timer = 0;
            flare_slow_sparks_anim_timer = 0;
            flare_fast_sparks_anim_timer = 0;
            Samus_LoadSuitPalette();
        }
    }

    public static void GrappleBeamFunc_FireGoToCancel()  // 0x9BC51E
    {
        ushort r22;
        int v0;
        if (samus_pose == kPose_F0_FaceR_Draygon_Move || samus_pose == kPose_BE_FaceL_Draygon_Move)
        {
            v0 = CheckBannedDraygonGrappleDirs(samus_pose);
            r22 = 6;
        }
        else
        {
            r22 = kPoseParams[samus_pose].y_offset_to_gfx;
            v0 = kPoseParams[samus_pose].direction_shots_fired;
            if ((v0 & 0xF0) != 0)
            {
                grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
                return;
            }
        }
        grapple_beam_direction = (ushort)v0;
        int v1 = v0;
        grapple_beam_extension_x_velocity = kGrappleBeam_Ext_Xvel[v1];
        grapple_beam_extension_y_velocity = kGrappleBeam_Ext_Yvel[v1];
        grapple_beam_end_angle16 = kGrappleBeam_Init_EndAngle[v1];
        grapple_beam_end_angles_mirror = grapple_beam_end_angle16;
        grapple_varCF6 = 10;
        if (samus_pose == kPose_49_FaceL_Moonwalk || samus_pose == kPose_4A_FaceR_Moonwalk || samus_movement_type != 1)
        {
            grapple_beam_origin_x_offset = kGrappleBeam_OriginX_NoRun[v1];
            grapple_beam_origin_y_offset = (ushort)(kGrappleBeam_OriginY_NoRun[v1] - r22);
            grapple_beam_end_x_pos = (ushort)(kGrappleBeam_OriginX_NoRun[v1] + samus_x_pos);
            x_pos_of_start_of_grapple_beam = grapple_beam_end_x_pos;
            x_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1a_offs_NoRun[v1] + samus_x_pos);
            grapple_beam_end_y_pos = (ushort)(kGrappleBeam_OriginY_NoRun[v1] + samus_y_pos - r22);
            y_pos_of_start_of_grapple_beam = grapple_beam_end_y_pos;
            y_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1c_offs_NoRun[v1] + samus_y_pos - r22);
        }
        else
        {
            grapple_beam_origin_x_offset = kGrappleBeam_OriginX_Run[v1];
            grapple_beam_origin_y_offset = (ushort)(kGrappleBeam_OriginY_Run[v1] - r22);
            grapple_beam_end_x_pos = (ushort)(kGrappleBeam_OriginX_Run[v1] + samus_x_pos);
            x_pos_of_start_of_grapple_beam = grapple_beam_end_x_pos;
            x_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1a_offs_Run[v1] + samus_x_pos);
            grapple_beam_end_y_pos = (ushort)(kGrappleBeam_OriginY_Run[v1] + samus_y_pos - r22);
            y_pos_of_start_of_grapple_beam = grapple_beam_end_y_pos;
            y_pos_of_start_of_grapple_beam_prevframe = (ushort)(kGrappleBeam_0x0d1c_offs_Run[v1] + samus_y_pos - r22);
        }
        grapple_beam_end_x_subpos = 0;
        grapple_beam_end_y_subpos = 0;
        grapple_beam_end_x_suboffset = 0;
        grapple_beam_end_x_offset = 0;
        grapple_beam_end_y_suboffset = 0;
        grapple_beam_end_y_offset = 0;
        grapple_beam_flags = 0;
        grapple_beam_length_delta = 12;
        grapple_beam_length = 0;
        grapple_beam_unkD26 = 0;
        grapple_beam_unkD28 = 0;
        grapple_beam_unkD2A = 0;
        grapple_beam_unkD2C = 0;
        grapple_beam_unkD2E = 0;
        grapple_beam_unkD30 = 0;
        grapple_beam_unkD1E = 0;
        grapple_beam_unkD20 = 0;
        grapple_beam_unkD3A = 2;
        grapple_beam_unkD3C = 0;
        grapple_point_anim_timer = 5;
        grapple_point_anim_ptr = g_off_9BC342;
        grapple_beam_grapple_start_x = 0;
        grapple_beam_unkD38 = 0;
        grapple_beam_unkD36 = 0;
        slow_grabble_scrolling_flag = 0;
        GrappleFunc_AF87();
        samus_draw_handler = Low(Fn.sub_90EB86);
        grapple_walljump_timer = 0;
        LoadProjectilePalette(2);
        palette_buffer[223] = 32657;
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Firing);
        QueueSfx1_Max1(5);
        flare_counter = 1;
        play_resume_charging_beam_sfx = 0;
        if (samus_movement_handler == Low(Fn.Samus_MoveHandler_ReleaseFromGrapple))
            samus_movement_handler = Low(Fn.Samus_MovementHandler_Normal);
    }

    public static ushort CheckBannedDraygonGrappleDirs(ushort a)  // 0x9BC6B2
    {
        if (a == kPose_BE_FaceL_Draygon_Move)
        {
            if ((joypad1_lastkeys & kButton_Left) != 0)
            {
                if ((joypad1_lastkeys & kButton_Down) != 0)
                    return 6;
                if ((joypad1_lastkeys & kButton_Up) != 0)
                    return 8;
            }
            return 7;
        }
        if ((joypad1_lastkeys & kButton_Right) == 0)
            return 2;
        if ((joypad1_lastkeys & kButton_Down) != 0)
            return 3;
        if ((joypad1_lastkeys & kButton_Up) == 0)
            return 2;
        return 1;
    }

    public static void GrappleBeamFunc_Firing()  // 0x9BC703
    {
        if ((button_config_shoot_x & joypad1_lastkeys) == 0)
        {
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
            return;
        }
        grapple_beam_length += grapple_beam_length_delta;
        if (!Sign16(grapple_beam_length - 128))
        {
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
            return;
        }
        PairU16 pair = GrappleBeam_CollDetect_Enemy();
        int v1 = ProcessEnemyGrappleBeamColl(pair.k, pair.j);
        if (v1 >= 0)
        {
            if (v1 != 0)
            {
                grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
                return;
            }
        }
        else
        {
            byte v2 = BlockCollGrappleBeam();
            if ((v2 & 1) == 0)
                return;
            if ((v2 & 0x40) == 0)
            {
                grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
                return;
            }
        }
        QueueSfx1_Max6(6);
        HandleConnectingGrapple();
        grapple_beam_length_delta = 0xfff8;
        samus_grapple_flags |= 1;
    }

    public static void GrappleBeamFunc_ConnectedLockedInPlace()  // 0x9BC77E
    {
        if ((button_config_shoot_x & joypad1_lastkeys) != 0 && (GrappleBeam_CollDetect_Enemy().k != 0 || CheckIfGrappleIsConnectedToBlock() != 0))
        {
        }
        else
            grapple_beam_function = Low(Fn.GrappleBeamFunc_Cancel);
    }

    public static void GrappleBeamFunc_Connected_Swinging()  // 0x9BC79D
    {
        if ((button_config_shoot_x & joypad1_lastkeys) != 0)
        {
            GrappleBeamFunc_BB64();
            if (grapple_beam_length_delta != 0)
                BlockFunc_AC31();
            GrappleBeamFunc_BC1F();
            GrappleBeamFunc_BCFF();
            GrappleBeamFunc_BD44();
            HandleMovementAndCollForSamusGrapple();
            if ((grapple_beam_unkD36 & 0x8000) != 0 && (HandleSpecialGrappleBeamAngles() & 1) != 0)
                return;
            if (GrappleBeam_CollDetect_Enemy().k != 0)
                grapple_beam_flags |= 0x8000;
            else if ((CheckIfGrappleIsConnectedToBlock() & 1) == 0)
                goto LABEL_2;
            BlockFunc_AC11();
            GrappleBeamFunc_BD95();
            return;
        }
        LABEL_2:
        if (grapple_beam_unkD26 != 0 || grapple_beam_end_angle16 != 0x8000)
        {
            PropelSamusFromGrappleSwing();
            grapple_beam_function = Low(Fn.GrappleBeamFunc_ReleaseFromSwing);
            samus_movement_handler = Low(Fn.Samus_MoveHandler_ReleaseFromGrapple);
        }
        else
            grapple_beam_function = Low(Fn.GrappleBeam_Func2);
    }

    public static void GrappleBeamFunc_Wallgrab()  // 0x9BC814
    {
        if ((button_config_shoot_x & joypad1_lastkeys) != 0 && (CheckIfGrappleIsConnectedToBlock() & 1) != 0)
        {
        }
        else
        {
            grapple_walljump_timer = 30;
            grapple_beam_function = Low(Fn.GrappleBeamFunc_C832);
        }
    }

    public static void GrappleBeamFunc_C832()  // 0x9BC832
    {
        if ((--grapple_walljump_timer & 0x8000) == 0)
        {
            if (Samus_GrappleWallJumpCheck(0x100000) != 0)
                grapple_beam_function = Low(Fn.GrappleBeamFunc_C9CE);
        }
        else
            grapple_beam_function = Low(Fn.GrappleBeam_Func2);
    }

    public static void GrappleBeamFunc_Cancel()  // 0x9BC856
    {
        QueueSfx1_Max15(7);
        if (samus_movement_type == kMovementType_16_Grappling)
            Samus_Pose_CancelGrapple();
        else
            CallSomeSamusCode(0x1C);
        grapple_beam_unkD1E = 0;
        grapple_beam_unkD20 = 0;
        grapple_beam_direction = 0;
        grapple_beam_unkD36 = 0;
        grapple_walljump_timer = 0;
        slow_grabble_scrolling_flag = 0;
        grapple_varCF6 = 0;
        grapple_beam_flags = 0;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        LoadProjectilePalette(equipped_beams);
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Samus_PostGrappleCollisionDetect();
        if (samus_auto_cancel_hud_item_index != 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
    }

    public static void GrappleBeam_Func2()  // 0x9BC8C5
    {
        QueueSfx1_Max15(7);
        if (samus_pose == kPose_B2_FaceR_Grapple_Air)
            goto LABEL_5;
        if (!(samus_pose == kPose_B3_FaceL_Grapple_Air))
            goto end_3;
        LABEL_6:
        samus_new_pose_transitional = kPose_02_FaceL_Normal;
        goto LABEL_15;
        end_3:
        ;
        if (Sign16(samus_y_radius - 17))
        {
            if ((kPoseParams[samus_pose].direction_shots_fired & 0xF0) != 0)
            {
                if (samus_pose_x_dir == 4)
                    samus_new_pose_transitional = kPose_28_FaceL_Crouch;
                else
                    samus_new_pose_transitional = kPose_27_FaceR_Crouch;
            }
            else
                samus_new_pose_transitional = g_byte_9BC9C4[*(&kPoseParams[0].direction_shots_fired + 8 * samus_pose)];
            goto LABEL_15;
        }
        if ((kPoseParams[samus_pose].direction_shots_fired & 0xF0) == 0)
            goto end_2;
        if (!(samus_pose_x_dir != 4))
            goto end_1;
        LABEL_5:
        samus_new_pose_transitional = kPose_01_FaceR_Normal;
        goto LABEL_15;
        end_1:
        ;
        goto LABEL_6;
        end_2:
        ;
        samus_new_pose_transitional = g_byte_9BC9BA[*(&kPoseParams[0].direction_shots_fired + 8 * samus_pose)];
        LABEL_15:
        samus_hurt_switch_index = 0;
        input_to_pose_calc = 1;
        samus_x_base_speed = 0;
        samus_x_base_subspeed = 0;
        samus_y_subspeed = 0;
        samus_y_speed = 0;
        grapple_beam_unkD1E = 0;
        grapple_beam_unkD20 = 0;
        grapple_beam_direction = 0;
        grapple_beam_unkD36 = 0;
        grapple_walljump_timer = 0;
        slow_grabble_scrolling_flag = 0;
        grapple_varCF6 = 0;
        grapple_beam_flags = 0;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        LoadProjectilePalette(equipped_beams);
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Samus_PostGrappleCollisionDetect();
        if (samus_auto_cancel_hud_item_index != 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
    }

    public static void GrappleBeamFunc_C9CE()  // 0x9BC9CE
    {
        QueueSfx1_Max15(7);
        if (samus_pose_x_dir == 8)
            samus_new_pose_transitional = kPose_84_FaceL_Walljump;
        else
            samus_new_pose_transitional = kPose_83_FaceR_Walljump;
        samus_hurt_switch_index = 6;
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
        grapple_beam_unkD1E = 0;
        grapple_beam_unkD20 = 0;
        grapple_beam_direction = 0;
        grapple_beam_unkD36 = 0;
        grapple_walljump_timer = 0;
        slow_grabble_scrolling_flag = 0;
        grapple_varCF6 = 0;
        grapple_beam_flags = 0;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        LoadProjectilePalette(equipped_beams);
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Samus_PostGrappleCollisionDetect();
        if (samus_auto_cancel_hud_item_index != 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
    }

    public static void PropelSamusFromGrappleSwing()  // 0x9BCA65
    {
        short v1;
        short v2;
        ushort v0;
        if ((grapple_beam_unkD26 & 0x8000) == 0)
        {
            v0 = (ushort)(2 * grapple_beam_unkD26);
            v2 = kSinCosTable8bit_Sext[(byte)(grapple_beam_end_angle16 >> 8) + 64];
            if (v2 >= 0)
            {
                SetHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), Multiply16x16((ushort)v2, v0));
                samus_y_dir = 2;
            }
            else
            {
                SetHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), Multiply16x16((ushort)-v2, v0));
                samus_y_dir = 1;
            }
        }
        else
        {
            v0 = (ushort)(-2 * grapple_beam_unkD26);
            v1 = kSinCosTable8bit_Sext[(byte)(grapple_beam_end_angle16 >> 8) + 64];
            if (v1 < 0)
            {
                SetHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), Multiply16x16((ushort)-v1, v0));
                samus_y_dir = 2;
            }
            else
            {
                SetHiLo(Ptr(ref samus_y_speed), Ptr(ref samus_y_subspeed), Multiply16x16((ushort)v1, v0));
                samus_y_dir = 1;
            }
        }
        samus_x_accel_mode = 2;
        ushort r18 = (ushort)(3 * (v0 >> 9));
        r18 = (ushort)(64 - r18);
        ushort v3 = abs16((ushort)kSinCosTable8bit_Sext[(byte)(grapple_beam_end_angle_hi - r18) + 64]);
        SetHiLo(Ptr(ref samus_x_base_speed), Ptr(ref samus_x_base_subspeed), Multiply16x16(v3, v0));
    }

    public static void GrappleBeamFunc_ReleaseFromSwing()  // 0x9BCB8B
    {
        QueueSfx1_Max15(7);
        if ((grapple_beam_unkD26 & 0x8000) == 0)
            samus_new_pose_transitional = kPose_52_FaceL_Jump_NoAim_MoveF;
        else
            samus_new_pose_transitional = kPose_51_FaceR_Jump_NoAim_MoveF;
        samus_hurt_switch_index = 7;
        grapple_beam_unkD1E = 0;
        grapple_beam_unkD20 = 0;
        grapple_beam_direction = 0;
        grapple_beam_unkD36 = 0;
        grapple_walljump_timer = 0;
        slow_grabble_scrolling_flag = 0;
        grapple_varCF6 = 0;
        grapple_beam_flags = 0;
        flare_counter = 0;
        flare_animation_frame = 0;
        flare_slow_sparks_anim_frame = 0;
        flare_fast_sparks_anim_frame = 0;
        flare_animation_timer = 0;
        flare_slow_sparks_anim_timer = 0;
        flare_fast_sparks_anim_timer = 0;
        LoadProjectilePalette(equipped_beams);
        grapple_beam_function = Low(Fn.GrappleBeamFunc_Inactive);
        samus_draw_handler = Low(Fn.SamusDrawHandler_Default);
        Samus_PostGrappleCollisionDetect();
        if (samus_auto_cancel_hud_item_index != 0)
        {
            hud_item_index = 0;
            samus_auto_cancel_hud_item_index = 0;
        }
    }

    public static void CallGrappleBeamFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.GrappleBeamFunc_BB64: GrappleBeamFunc_BB64(); return;
            case Fn.GrappleBeamFunc_BC1F: GrappleBeamFunc_BC1F(); return;
            case Fn.GrappleBeamFunc_BCFF: GrappleBeamFunc_BCFF(); return;
            case Fn.GrappleBeamFunc_BD44: GrappleBeamFunc_BD44(); return;
            case Fn.GrappleBeamFunc_BD95: GrappleBeamFunc_BD95(); return;
            case Fn.GrappleBeamFunc_BE98: GrappleBeamFunc_BE98(); return;
            case Fn.GrappleBeamFunc_BEEB: GrappleBeamFunc_BEEB(); return;
            case Fn.GrappleBeamFunc_BF1B: GrappleBeamFunc_BF1B(); return;
            case Fn.GrappleBeamFunc_Inactive: GrappleBeamFunc_Inactive(); return;
            case Fn.GrappleBeamFunc_FireGoToCancel: GrappleBeamFunc_FireGoToCancel(); return;
            case Fn.GrappleBeamFunc_Firing: GrappleBeamFunc_Firing(); return;
            case Fn.GrappleBeamFunc_ConnectedLockedInPlace: GrappleBeamFunc_ConnectedLockedInPlace(); return;
            case Fn.GrappleBeamFunc_Connected_Swinging: GrappleBeamFunc_Connected_Swinging(); return;
            case Fn.GrappleBeamFunc_Wallgrab: GrappleBeamFunc_Wallgrab(); return;
            case Fn.GrappleBeamFunc_C832: GrappleBeamFunc_C832(); return;
            case Fn.GrappleBeamFunc_Cancel: GrappleBeamFunc_Cancel(); return;
            case Fn.GrappleBeamFunc_C9CE: GrappleBeamFunc_C9CE(); return;
            case Fn.GrappleBeamFunc_ReleaseFromSwing: GrappleBeamFunc_ReleaseFromSwing(); return;
            case Fn.GrappleBeam_Func2: GrappleBeam_Func2(); return;
            default: Unreachable(); break;
        }
    }
}
