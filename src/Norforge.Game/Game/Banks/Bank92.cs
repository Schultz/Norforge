// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static ushort* kSamus_AnimationDefinitionPtrs => (ushort*)RomPtr(0x92D94E);
    private static ushort* kSamus_TileDefs_BottomHalf => (ushort*)RomPtr(0x92D938);
    private static ushort* kSamus_TileDefs_TopHalf => (ushort*)RomPtr(0x92D91E);

    public static void SetSamusTilesDefsForCurAnim()  // 0x928000
    {
        ushort v0 = (ushort)(4 * samus_anim_frame + kSamus_AnimationDefinitionPtrs[samus_pose]);
        SamusTileAnimationDefs* AD = get_SamusTileAnimationDefs(v0);
        nmi_copy_samus_top_half_src = (ushort)(7 * AD->top_half_pos + kSamus_TileDefs_TopHalf[AD->top_half_idx]);
        Lo(ref nmi_copy_samus_halves) = 1;
        if (AD->bottom_half_idx != 255)
        {
            nmi_copy_samus_bottom_half_src = (ushort)(7 * AD->bottom_half_pos + kSamus_TileDefs_BottomHalf[AD->bottom_half_idx]);
            Hi(ref nmi_copy_samus_halves) = 1;
        }
    }

    public static byte PlaySamusFanfare()  // 0x92ED24
    {
        if (substate != 0)
        {
            if (substate == 5)
                PlayRoomMusicTrackAfterAFrames(0x168);
        }
        else
            QueueMusic_DelayedY(1, 0xE);
        if (Sign16(substate - 359))
        {
            ++substate;
            return 0;
        }
        else
        {
            samus_last_different_pose = samus_prev_pose;
            *(ushort*)Ptr(ref samus_last_different_pose_x_dir) = *(ushort*)Ptr(ref samus_prev_pose_x_dir);
            samus_prev_pose = samus_pose;
            *(ushort*)Ptr(ref samus_prev_pose_x_dir) = *(ushort*)Ptr(ref samus_pose_x_dir);
            substate = 0;
            return 1;
        }
    }

    public static void DrawSamusSuitExploding()  // 0x92EDBE
    {
        ushort r18 = (ushort)(samus_pose_x_dir == 4 ? g_word_7E0DE4 + 2085 : g_word_7E0DE4 + 2076);
        DrawSamusSpritemap(r18, samus_x_pos, samus_y_pos);
    }
}
