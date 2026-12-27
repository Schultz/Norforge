// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static readonly ConstTable<ushort> g_word_A98B5D = Table<ushort>([0x10, 0x10, 8, 8, 0x10]);
    private static readonly ConstTable<ushort> g_word_A98B67 = Table<ushort>([0x20, 0x20, 0x18, 0x18, 0x20]);
    private static readonly ConstTable<ushort> g_word_A98B71 = Table<ushort>([0xf8, 0xf8, 0xf0, 0xf0, 0xf6]);
    private static readonly ConstTable<ushort> g_word_A98C61 = Table<ushort>([0xfff8, 2, 0xfffc, 6]);
    private static readonly ConstTable<byte> g_byte_A98F7D = Table<byte>([9, 0x12]);
    private static readonly ConstTable<ushort> g_word_A98F7F = Table<ushort>([
        0x3d, 0x54, 0x20, 0x35, 0x5a, 0x43, 0x67, 0x29,
    ]);
    private static readonly ConstTable<short> g_word_A993BB = Table<short>([0, -1, 0, 1]);
    private static readonly ConstTable<short> g_word_A993C3 = Table<short>([0, 1, -1, 1]);
    private static readonly ConstTable<ushort> g_word_A99E0F = Table<ushort>([
        0x6f, 0x6f, 0x6f, 0x7e, 0x6f, 0x6f, 0x7e, 0x6f, 0x6f, 0x7e, 0x7e, 0x6f, 0x6f,
    ]);
    private static readonly ConstTable<ushort> g_word_A9B393 = Table<ushort>([
        8, 0x6c, 0x18, 0x80, 9, 0x90, 0x18, 0x74,
    ]);
    private static readonly ConstTable<byte> g_byte_A9B546 = Table<byte>([0, 1, 1, 0, 0, 0, 0, 0]);
    private static readonly ConstTable<byte> g_byte_A9B5A1 = Table<byte>([2, 1, 1, 0, 0, 0, 0, 0]);
    private static readonly ConstTable<short> g_word_A9B72C = Table<short>([
        -1, -17, 0, 0, -1, -1, 0, -1, 0, 0, -1, 0, 0, 0, -17, -1, -1, -1, 0, 0, 0, -17, -1, -1, -1, -1, -1, -1,
    ]);
    private static readonly ConstTable<short> g_word_A9BCA6 = Table<short>([-8, 6, -4, 2, 3, -6, 8, 0]);
    private static readonly ConstTable<short> g_word_A9BCB6 = Table<short>([-7, 2, 5, -4, 6, -2, -6, 7]);
    private static readonly ConstTable<byte> g_byte_A9BEEE = Table<byte>([
        2, 0, 2, 0, 6, 0, 6, 0, 8, 0, 8, 0, 10, 0, 10, 0,
    ]);
    private static readonly ConstTable<ushort> g_word_A9BEFE = Table<ushort>([
        0x500, 0x500, 0x200, 0x200, 0xc0, 0xc0, 0x40, 0x40,
    ]);
    private static readonly ConstTable<short> g_word_A9C049 = Table<short>([
        0x10, 0x10, 0x20, 0x20, 0x30, 0x30, 0x40, 0x40,
    ]);
    private static readonly ushort g_word_A9C544 = 1;
    private static readonly ConstTable<sbyte> g_byte_A9F56A = Table<sbyte>([
        0x10, 0xf, 0xe, 0xd, 0xc, 0xb, 0xa, 9, 8, 7, 6, 5, 4, 3, 2, 1,
    ]);
    private static readonly delegate*<void>[] off_A9B887 =
    [
        &MotherBomb_FiringDeathBeam_0, &MotherBomb_FiringDeathBeam_1, &MotherBomb_FiringDeathBeam_2,
        &MotherBomb_FiringDeathBeam_3,
    ];
    private static ushort* MotherBrain_RainbowBeamPalettes => (ushort*)RomPtr(0xADE434);
    private static ushort* g_off_A98B7B => (ushort*)RomPtr(0xA98B7B);
    private static ushort* g_off_A9B6D4 => (ushort*)RomPtr(0xA9B6D4);
    private static ushort* g_off_A9C61E => (ushort*)RomPtr(0xA9C61E);
    private static ushort* g_off_A9C664 => (ushort*)RomPtr(0xA9C664);
    private static ushort* g_off_A9D260 => (ushort*)RomPtr(0xA9D260);
    private static ushort* g_off_A9D86A => (ushort*)RomPtr(0xA9D86A);
    private static ushort* g_off_A9D870 => (ushort*)RomPtr(0xA9D870);
    private static ushort* g_off_A9D897 => (ushort*)RomPtr(0xA9D897);
    private static ushort* g_off_A9D89B => (ushort*)RomPtr(0xA9D89B);
    private static ushort* g_off_A9D8C0 => (ushort*)RomPtr(0xA9D8C0);
    private static ushort* g_off_A9D8C6 => (ushort*)RomPtr(0xA9D8C6);
    private static ushort* g_word_A98929 => (ushort*)RomPtr(0xA98929);
    private static ushort* g_word_A9B099 => (ushort*)RomPtr(0xA9B099);
    private static ushort* g_word_A9CDFC => (ushort*)RomPtr(0xA9CDFC);
    private static ushort* g_word_A9D549 => (ushort*)RomPtr(0xA9D549);
    private static ushort* g_word_A9D583 => (ushort*)RomPtr(0xA9D583);
    private static ushort* g_word_A9D67C => (ushort*)RomPtr(0xA9D67C);
    private static ushort* g_word_A9D69C => (ushort*)RomPtr(0xA9D69C);
    private static ushort* g_word_A9D951 => (ushort*)RomPtr(0xA9D951);
    private static ushort* g_word_A9D959 => (ushort*)RomPtr(0xA9D959);
    private static byte* kDeadMonsters_TileData => RomPtr(0xB7C000);
    private static ushort* kDeadTorizo_TileData => (ushort*)RomPtr(0xB7A800);
    private static ushort* kShitroid_FadingToBlack => (ushort*)RomPtr(0xADE8E2);
    private static ushort* kShitroid_HealthBasedPalettes_Innards => (ushort*)RomPtr(0xADE882);
    private static ushort* kShitroid_HealthBasedPalettes_Shell => (ushort*)RomPtr(0xADE7E2);

    public static void CallCorpseRottingMove(uint ea, ushort k, ushort j)
    {
        switch (ea)
        {
            case Fn.Torizo_CorpseRottingCopyFunc: Torizo_CorpseRottingCopyFunc(k, j); return;
            case Fn.Sidehopper_CorpseRottingCopyFunc_0: Sidehopper_CorpseRottingCopyFunc_0(k, j); return;
            case Fn.Sidehopper_CorpseRottingCopyFunc_2: Sidehopper_CorpseRottingCopyFunc_2(k, j); return;
            case Fn.Zoomer_CorpseRottingCopyFunc_0: Zoomer_CorpseRottingCopyFunc_0(k, j); return;
            case Fn.Zoomer_CorpseRottingCopyFunc_2: Zoomer_CorpseRottingCopyFunc_2(k, j); return;
            case Fn.Zoomer_CorpseRottingCopyFunc_4: Zoomer_CorpseRottingCopyFunc_4(k, j); return;
            case Fn.Ripper_CorpseRottingCopyFunc_0: Ripper_CorpseRottingCopyFunc_0(k, j); return;
            case Fn.Ripper_CorpseRottingCopyFunc_2: Ripper_CorpseRottingCopyFunc_2(k, j); return;
            case Fn.Skree_CorpseRottingCopyFunc_0: Skree_CorpseRottingCopyFunc_0(k, j); return;
            case Fn.Skree_CorpseRottingCopyFunc_2: Skree_CorpseRottingCopyFunc_2(k, j); return;
            case Fn.Skree_CorpseRottingCopyFunc_4: Skree_CorpseRottingCopyFunc_4(k, j); return;
            case Fn.MotherBrain_CorpseRottingCopyFunc: MotherBrain_CorpseRottingCopyFunc(k, j); return;
            case Fn.Torizo_CorpseRottingMoveFunc: Torizo_CorpseRottingMoveFunc(k, j); return;
            case Fn.Sidehopper_CorpseRottingMoveFunc_0: Sidehopper_CorpseRottingMoveFunc_0(k, j); return;
            case Fn.Sidehopper_CorpseRottingMoveFunc_2: Sidehopper_CorpseRottingMoveFunc_2(k, j); return;
            case Fn.Zoomer_CorpseRottingMoveFunc_0: Zoomer_CorpseRottingMoveFunc_0(k, j); return;
            case Fn.Zoomer_CorpseRottingMoveFunc_2: Zoomer_CorpseRottingMoveFunc_2(k, j); return;
            case Fn.Zoomer_CorpseRottingMoveFunc_4: Zoomer_CorpseRottingMoveFunc_4(k, j); return;
            case Fn.Ripper_CorpseRottingMoveFunc_0: Ripper_CorpseRottingMoveFunc_0(k, j); return;
            case Fn.Ripper_CorpseRottingMoveFunc_2: Ripper_CorpseRottingMoveFunc_2(k, j); return;
            case Fn.Skree_CorpseRottingMoveFunc_0: Skree_CorpseRottingMoveFunc_0(k, j); return;
            case Fn.Skree_CorpseRottingMoveFunc_2: Skree_CorpseRottingMoveFunc_2(k, j); return;
            case Fn.Skree_CorpseRottingMoveFunc_4: Skree_CorpseRottingMoveFunc_4(k, j); return;
            case Fn.MotherBrain_CorpseRottingMoveFunc: MotherBrain_CorpseRottingMoveFunc(k, j); return;
            default: Unreachable(); break;
        }
    }

    public static void CallCorpseRottingInit(uint ea)
    {
        switch (ea)
        {
            case Fn.Torizo_CorpseRottingInitFunc: Torizo_CorpseRottingInitFunc(); return;
            case Fn.Sidehopper_CorpseRottingInitFunc_0: Sidehopper_CorpseRottingInitFunc_0(); return;
            case Fn.Sidehopper_CorpseRottingInitFunc_2: Sidehopper_CorpseRottingInitFunc_2(); return;
            case Fn.Zoomer_CorpseRottingInitFunc_0: Zoomer_CorpseRottingInitFunc_0(); return;
            case Fn.Zoomer_CorpseRottingInitFunc_2: Zoomer_CorpseRottingInitFunc_2(); return;
            case Fn.Zoomer_CorpseRottingInitFunc_4: Zoomer_CorpseRottingInitFunc_4(); return;
            case Fn.Ripper_CorpseRottingInitFunc_0: Ripper_CorpseRottingInitFunc_0(); return;
            case Fn.Ripper_CorpseRottingInitFunc_2: Ripper_CorpseRottingInitFunc_2(); return;
            case Fn.Skree_CorpseRottingInitFunc_0: Skree_CorpseRottingInitFunc_0(); return;
            case Fn.Skree_CorpseRottingInitFunc_2: Skree_CorpseRottingInitFunc_2(); return;
            case Fn.Skree_CorpseRottingInitFunc_4: Skree_CorpseRottingInitFunc_4(); return;
            case Fn.MotherBrain_CorpseRottingInitFunc: MotherBrain_CorpseRottingInitFunc(); return;
            default: Unreachable(); break;
        }
    }

    public static void CallCorpseRottingFinish(uint ea)
    {
        switch (ea)
        {
            case Fn.MotherBrain_CorpseRottingFinished: MotherBrain_CorpseRottingFinished(); return;
            case Fn.DeadTorizo_CorpseRottingFinished: DeadTorizo_CorpseRottingFinished(); return;
            case Fn.CorpseRottingRotEntryFinishedHook: CorpseRottingRotEntryFinishedHook(); return;
            default: Unreachable(); break;
        }
    }

    public static void CallMotherBrainFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.MotherBrainsBrain_SetupBrainToDraw: MotherBrainsBrain_SetupBrainToDraw(); return;
            case Fn.MotherBrainsBody_FirstPhase_DoubleRet: Unreachable(); return;
            case Fn.MotherBrainBody_0_Wait: MotherBrainBody_0_Wait(); return;
            case Fn.MotherBrainBody_1_ClearBottomLeftTube: MotherBrainBody_1_ClearBottomLeftTube(); return;
            case Fn.MotherBrainBody_2_SpawnTopRightTubeFalling: MotherBrainBody_2_SpawnTopRightTubeFalling(); return;
            case Fn.MotherBrainBody_3_ClearCeilingBlock9: MotherBrainBody_3_ClearCeilingBlock9(); return;
            case Fn.MotherBrainBody_4_SpawnTopLeftTubeFalling: MotherBrainBody_4_SpawnTopLeftTubeFalling(); return;
            case Fn.MotherBrainBody_4_ClearCeilingBlock6: MotherBrainBody_4_ClearCeilingBlock6(); return;
            case Fn.MotherBrainBody_5_SpawnTubeFallingEnemy1: MotherBrainBody_5_SpawnTubeFallingEnemy1(); return;
            case Fn.MotherBrainBody_6_ClearBottomRightTube: MotherBrainBody_6_ClearBottomRightTube(); return;
            case Fn.MotherBrainBody_7_SpawnTubeFallingEnemy2: MotherBrainBody_7_SpawnTubeFallingEnemy2(); return;
            case Fn.MotherBrainBody_8_ClearBottomMiddleLeftTube: MotherBrainBody_8_ClearBottomMiddleLeftTube(); return;
            case Fn.MotherBrainBody_9_SpawnTopMiddleLeftFalling: MotherBrainBody_9_SpawnTopMiddleLeftFalling(); return;
            case Fn.MotherBrainBody_10_ClearCeilingTubeColumn7: MotherBrainBody_10_ClearCeilingTubeColumn7(); return;
            case Fn.MotherBrainBody_11_SpawnTopMiddleRightFalling: MotherBrainBody_11_SpawnTopMiddleRightFalling(); return;
            case Fn.MotherBrainBody_12_ClearCeilingTubeColumn8: MotherBrainBody_12_ClearCeilingTubeColumn8(); return;
            case Fn.MotherBrainBody_13_SpawnTubeFallingEnemy3: MotherBrainBody_13_SpawnTubeFallingEnemy3(); return;
            case Fn.MotherBrainBody_14_ClearBottomMiddleRightTube: MotherBrainBody_14_ClearBottomMiddleRightTube(); return;
            case Fn.MotherBrainBody_15_SpawnTubeFallingEnemy4: MotherBrainBody_15_SpawnTubeFallingEnemy4(); return;
            case Fn.MotherBrainBody_16_ClearBottomMiddleTubes: MotherBrainBody_16_ClearBottomMiddleTubes(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_0_Pause: MotherBrainBody_FakeDeath_Descent_0_Pause(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_1: MotherBrainBody_FakeDeath_Descent_1(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_2: MotherBrainBody_FakeDeath_Descent_2(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_3: MotherBrainBody_FakeDeath_Descent_3(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_4: MotherBrainBody_FakeDeath_Descent_4(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_5: MotherBrainBody_FakeDeath_Descent_5(); return;
            case Fn.MotherBrainBody_FakeDeath_Descent_6: MotherBrainBody_FakeDeath_Descent_6(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_0_DrawBG1Row23: MotherBrainBody_FakeDeath_Ascent_0_DrawBG1Row23(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_1_DrawBG1Row45: MotherBrainBody_FakeDeath_Ascent_1_DrawBG1Row45(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_2_DrawBG1Row67: MotherBrainBody_FakeDeath_Ascent_2_DrawBG1Row67(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_3_DrawBG1Row89: MotherBrainBody_FakeDeath_Ascent_3_DrawBG1Row89(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_4_DrawBG1RowAB: MotherBrainBody_FakeDeath_Ascent_4_DrawBG1RowAB(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_5_DrawBG1RowCD: MotherBrainBody_FakeDeath_Ascent_5_DrawBG1RowCD(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_6_SetupPhase2Gfx: MotherBrainBody_FakeDeath_Ascent_6_SetupPhase2Gfx(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_7_SetupPhase2Brain: MotherBrainBody_FakeDeath_Ascent_7_SetupPhase2Brain(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_8_Pause: MotherBrainBody_FakeDeath_Ascent_8_Pause(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_9_PrepareRise: MotherBrainBody_FakeDeath_Ascent_9_PrepareRise(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_10_LoadLegTiles: MotherBrainBody_FakeDeath_Ascent_10_LoadLegTiles(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_11_ContinuePause: MotherBrainBody_FakeDeath_Ascent_11_ContinuePause(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_12_StartMusic: MotherBrainBody_FakeDeath_Ascent_12_StartMusic(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_13_Raise: MotherBrainBody_FakeDeath_Ascent_13_Raise(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_14_WaitForUncouching: MotherBrainBody_FakeDeath_Ascent_14_WaitForUncouching(); return;
            case Fn.MotherBrainBody_FakeDeath_Ascent_15_TransitionFromGrey: MotherBrainBody_FakeDeath_Ascent_15_TransitionFromGrey(); return;
            case Fn.MotherBrainBody_2ndphase_16_ShakeHeadMenacingly: MotherBrainBody_2ndphase_16_ShakeHeadMenacingly(); return;
            case Fn.MotherBrainBody_2ndphase_17_BringHeadBackUp: MotherBrainBody_2ndphase_17_BringHeadBackUp(); return;
            case Fn.MotherBrainBody_2ndphase_18_FinishStretching: MotherBrainBody_2ndphase_18_FinishStretching(); return;
            case Fn.MotherBrain_Phase3_Death_0: MotherBrain_Phase3_Death_0(); return;
            case Fn.MotherBrain_Phase3_Death_1: MotherBrain_Phase3_Death_1(); return;
            case Fn.MotherBrain_Phase3_Death_2: MotherBrain_Phase3_Death_2(); return;
            case Fn.MotherBrain_Phase3_Death_3: MotherBrain_Phase3_Death_3(); return;
            case Fn.MotherBrain_Phase3_Death_4: MotherBrain_Phase3_Death_4(); return;
            case Fn.MotherBrain_Phase3_Death_5: MotherBrain_Phase3_Death_5(); return;
            case Fn.MotherBrain_Phase3_Death_6: MotherBrain_Phase3_Death_6(); return;
            case Fn.MotherBrain_Phase3_Death_7: MotherBrain_Phase3_Death_7(); return;
            case Fn.MotherBrain_Phase3_Death_8: MotherBrain_Phase3_Death_8(); return;
            case Fn.MotherBrain_Phase3_Death_9: MotherBrain_Phase3_Death_9(); return;
            case Fn.MotherBrain_Phase3_Death_10: MotherBrain_Phase3_Death_10(); return;
            case Fn.MotherBrain_Phase3_Death_11: MotherBrain_Phase3_Death_11(); return;
            case Fn.MotherBrain_Phase3_Death_12: MotherBrain_Phase3_Death_12(); return;
            case Fn.MotherBrain_Phase3_Death_13: MotherBrain_Phase3_Death_13(); return;
            case Fn.MotherBrain_Phase3_Death_14_20framedelay: MotherBrain_Phase3_Death_14_20framedelay(); return;
            case Fn.MotherBrain_Phase3_Death_15_LoadEscapeTimerTiles: MotherBrain_Phase3_Death_15_LoadEscapeTimerTiles(); return;
            case Fn.MotherBrain_Phase3_Death_16_StartEscape: MotherBrain_Phase3_Death_16_StartEscape(); return;
            case Fn.MotherBrain_Phase3_Death_17_SpawnTimeBomb: MotherBrain_Phase3_Death_17_SpawnTimeBomb(); return;
            case Fn.MotherBrain_Phase3_Death_18_TypesZebesText: MotherBrain_Phase3_Death_18_TypesZebesText(); return;
            case Fn.MotherBrain_Phase3_Death_19_EscapeDoorExploding: MotherBrain_Phase3_Death_19_EscapeDoorExploding(); return;
            case Fn.MotherBrain_Phase3_Death_20_BlowUpEscapeDoor: MotherBrain_Phase3_Death_20_BlowUpEscapeDoor(); return;
            case Fn.MotherBrain_Phase3_Death_21_KeepEarthquakeGoing: MotherBrain_Phase3_Death_21_KeepEarthquakeGoing(); return;
            case Fn.MotherBrain_Body_Phase2_Thinking: MotherBrain_Body_Phase2_Thinking(); return;
            case Fn.MotherBrain_Body_Phase2_TryAttack: MotherBrain_Body_Phase2_TryAttack(); return;
            case Fn.MotherBrain_FiringBomb_DecideOnWalking: MotherBrain_FiringBomb_DecideOnWalking(); return;
            case Fn.MotherBrain_FiringBomb_WalkingBackwards: MotherBrain_FiringBomb_WalkingBackwards(); return;
            case Fn.MotherBrain_FiringBomb_Crouch: MotherBrain_FiringBomb_Crouch(); return;
            case Fn.MotherBrain_FiringBomb_Fired: MotherBrain_FiringBomb_Fired(); return;
            case Fn.MotherBrain_FiringBomb_Standup: MotherBrain_FiringBomb_Standup(); return;
            case Fn.MotherBomb_FiringLaser_PositionHead: MotherBomb_FiringLaser_PositionHead(); return;
            case Fn.MotherBomb_FiringLaser_PositionHeadSlowlyFire: MotherBomb_FiringLaser_PositionHeadSlowlyFire(); return;
            case Fn.MotherBomb_FiringLaser_FinishAttack: MotherBomb_FiringLaser_FinishAttack(); return;
            case Fn.MotherBomb_FiringDeathBeam: MotherBomb_FiringDeathBeam(); return;
            case Fn.MotherBomb_FiringRainbowBeam_0: MotherBomb_FiringRainbowBeam_0(); return;
            case Fn.MotherBomb_FiringRainbowBeam_1_StartCharge: MotherBomb_FiringRainbowBeam_1_StartCharge(); return;
            case Fn.MotherBomb_FiringRainbowBeam_2_RetractNeck: MotherBomb_FiringRainbowBeam_2_RetractNeck(); return;
            case Fn.MotherBomb_FiringRainbowBeam_3_Wait: MotherBomb_FiringRainbowBeam_3_Wait(); return;
            case Fn.MotherBomb_FiringRainbowBeam_4_ExtendNeckDown: MotherBomb_FiringRainbowBeam_4_ExtendNeckDown(); return;
            case Fn.MotherBomb_FiringRainbowBeam_5_StartFiring: MotherBomb_FiringRainbowBeam_5_StartFiring(); return;
            case Fn.MotherBomb_FiringRainbowBeam_6_MoveSamusToWall: MotherBomb_FiringRainbowBeam_6_MoveSamusToWall(); return;
            case Fn.MotherBomb_FiringRainbowBeam_7_DelayFrame: MotherBomb_FiringRainbowBeam_7_DelayFrame(); return;
            case Fn.MotherBomb_FiringRainbowBeam_8_StartDrainSamus: MotherBomb_FiringRainbowBeam_8_StartDrainSamus(); return;
            case Fn.MotherBomb_FiringRainbowBeam_9_DrainingSamus: MotherBomb_FiringRainbowBeam_9_DrainingSamus(); return;
            case Fn.MotherBomb_FiringRainbowBeam_10_FinishFiringRainbow: MotherBomb_FiringRainbowBeam_10_FinishFiringRainbow(); return;
            case Fn.MotherBomb_FiringRainbowBeam_11_LetSamusFall: MotherBomb_FiringRainbowBeam_11_LetSamusFall(); return;
            case Fn.MotherBomb_FiringRainbowBeam_12_WaitForSamusHitGround: MotherBomb_FiringRainbowBeam_12_WaitForSamusHitGround(); return;
            case Fn.MotherBomb_FiringRainbowBeam_13_LowerHead: MotherBomb_FiringRainbowBeam_13_LowerHead(); return;
            case Fn.MotherBomb_FiringRainbowBeam_14_DecideNextAction: MotherBomb_FiringRainbowBeam_14_DecideNextAction(); return;
            case Fn.MotherBrain_Phase2Cut_0: MotherBrain_Phase2Cut_0(); return;
            case Fn.MotherBrain_Phase2Cut_1: MotherBrain_Phase2Cut_1(); return;
            case Fn.MotherBrain_Phase2Cut_2: MotherBrain_Phase2Cut_2(); return;
            case Fn.MotherBrain_Phase2Cut_3: MotherBrain_Phase2Cut_3(); return;
            case Fn.MotherBrain_Phase2Cut_4: MotherBrain_Phase2Cut_4(); return;
            case Fn.MotherBrain_Phase2Cut_5: MotherBrain_Phase2Cut_5(); return;
            case Fn.nullsub_364: return;
            case Fn.MotherBrain_DrainedByShitroid_0: MotherBrain_DrainedByShitroid_0(); return;
            case Fn.MotherBrain_DrainedByShitroid_1: MotherBrain_DrainedByShitroid_1(); return;
            case Fn.MotherBrain_DrainedByShitroid_2: MotherBrain_DrainedByShitroid_2(); return;
            case Fn.MotherBrain_DrainedByShitroid_3: MotherBrain_DrainedByShitroid_3(); return;
            case Fn.MotherBrain_DrainedByShitroid_4: MotherBrain_DrainedByShitroid_4(); return;
            case Fn.MotherBrain_DrainedByShitroid_5: MotherBrain_DrainedByShitroid_5(); return;
            case Fn.MotherBrain_DrainedByShitroid_6: MotherBrain_DrainedByShitroid_6(); return;
            case Fn.MotherBrain_DrainedByShitroid_7: MotherBrain_DrainedByShitroid_7(); return;
            case Fn.MotherBrain_Phase2_Revive_0: MotherBrain_Phase2_Revive_0(); return;
            case Fn.MotherBrain_Phase2_Revive_1: MotherBrain_Phase2_Revive_1(); return;
            case Fn.MotherBrain_Phase2_Revive_2: MotherBrain_Phase2_Revive_2(); return;
            case Fn.MotherBrain_Phase2_Revive_3: MotherBrain_Phase2_Revive_3(); return;
            case Fn.MotherBrain_Phase2_Revive_4: MotherBrain_Phase2_Revive_4(); return;
            case Fn.MotherBrain_Phase2_Revive_5: MotherBrain_Phase2_Revive_5(); return;
            case Fn.MotherBrain_Phase2_Revive_6: MotherBrain_Phase2_Revive_6(); return;
            case Fn.MotherBrain_Phase2_Revive_7: MotherBrain_Phase2_Revive_7(); return;
            case Fn.MotherBrain_Phase2_Revive_8: MotherBrain_Phase2_Revive_8(); return;
            case Fn.MotherBrain_Phase2_MurderShitroid_1: MotherBrain_Phase2_MurderShitroid_1(); return;
            case Fn.MotherBrain_Phase2_MurderShitroid_2: MotherBrain_Phase2_MurderShitroid_2(); return;
            case Fn.MotherBrain_Phase2_PrepareForFinalShitroid: MotherBrain_Phase2_PrepareForFinalShitroid(); return;
            case Fn.MotherBrain_Phase2_ExecuteFinalkShitroid: MotherBrain_Phase2_ExecuteFinalkShitroid(); return;
            case Fn.nullsub_363: return;
            case Fn.MotherBrain_Phase3_Recover_MakeDistance: MotherBrain_Phase3_Recover_MakeDistance(); return;
            case Fn.MotherBrain_Phase3_Recover_SetupForFight: MotherBrain_Phase3_Recover_SetupForFight(); return;
            case Fn.MotherBrain_Phase3_Fighting_Main: MotherBrain_Phase3_Fighting_Main(); return;
            case Fn.MotherBrain_Phase3_Fighting_Cooldown: MotherBrain_Phase3_Fighting_Cooldown(); return;
            case Fn.nullsub_365: return;
            case Fn.nullsub_367: return;
            case Fn.MotherBrainsBrain_SetupBrainAndNeckToDraw: MotherBrainsBrain_SetupBrainAndNeckToDraw(); return;
            default: Unreachable(); break;
        }
    }

    public static void Enemy_GrappleReact_CancelBeam_A9()  // 0xA9800F
    {
        Enemy_SwitchToFrozenAi();
    }

    public static void Enemy_NormalFrozenAI_A9()  // 0xA98041
    {
        NormalEnemyFrozenAI();
    }

    public static void MotherBrainsBody_Init()  // 0xA98687
    {
        for (int i = 4094; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 824;
        MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_9C13);
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.vram_tiles_index = 0;
        E->@base.properties |= kEnemyProps_BlockPlasmaBeam | kEnemyProps_Tangible | kEnemyProps_Invisible;
        E->@base.palette_index = 0;
        WriteColorsToTargetPalette(0xa9, 0x162, addr_kMotherBrainPalette_4 + 2, 0xF);
        WriteColorsToTargetPalette(0xa9, 0x1E2, addr_kMotherBrainPalette_3 + 2, 0xF);
        E->mbn_var_00 = 0;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_02 = 0;
        E->mbn_var_04 = 2;
        E1->mbn_var_A = Low(Fn.MotherBrainsBrain_SetupBrainToDraw);
        E->mbn_var_A = Low(Fn.MotherBrainsBody_FirstPhase_DoubleRet);
        LoadFxEntry(1);
        ushort v3 = 0;
        ushort v4;
        do
        {
            v4 = v3;
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainRoomTurrets, v3);
            v3 = (ushort)(v4 + 1);
        }
        while ((ushort)(v4 + 1) < 0xC);
    }

    public static void MotherBrainsBrain_Init()  // 0xA98705
    {
        InitializeEnemyCorpseRotting(0x40, addr_stru_A9DE08);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->@base.health = 3000;
        MotherBrain_SetBrainUnusedInstrs(addr_kMotherBrain_Ilist_9C13);
        E1->@base.vram_tiles_index = 0;
        E1->@base.properties |= 0x1100;
        E1->@base.palette_index = 512;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_0C = 512;
        E->mbn_var_0D = 512;
        MotherBrain_SetBrainInstrs(addr_stru_A99C21);
        MotherBrain_SetupBrainNormalPal();
    }

    public static void MotherBrainsBody_Hurt()  // 0xA9873E
    {
        MotherBrain_Pal_HandleRoomPal();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_A == 0x87e1)
        {
            MotherBrainsBody_FirstPhase_DoubleRet();
            return;
        }
        CallMotherBrainFunc((uint)(E->mbn_var_A | 0xA90000));
        MotherBrain_HandlePalette();
        MotherBrain_SamusCollDetect();
        MotherBrain_Pal_ProcessInvincibility();
        if (Get_MotherBrain(0x40)->mbn_var_02 != 0)
            mov24(Ptr(ref unpause_hook), Fn.MotherBrainsBody_UnpauseHook);
    }

    public static byte MotherBrainsBody_UnpauseHook()  // 0xA98763
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_16 != 0)
            QueueSfx1_Max6(0x40);
        if ((E->@base.extra_properties & 4) != 0)
        {
            enemy_bg2_tilemap_size = 2048;
            nmi_flag_bg2_enemy_vram_transfer = 1;
        }
        return 0;
    }

    public static void MotherBrainsBody_Powerbomb()  // 0xA98787
    {
        NormalEnemyPowerBombAiSkipDeathAnim_CurEnemy();
        MotherBrainsBrain_Hurt();
    }

    public static void MotherBrainsBrain_Hurt()  // 0xA9878B
    {
        mov24(Ptr(ref enemy_gfx_drawn_hook), 0xA98786);
        EnemyData* v0 = gEnemyData(0);
        if ((v0[1].properties & 0x100) != 0)
            CallMotherBrainFunc((uint)(v0[1].ai_var_A | 0xA90000));
    }

    public static void MotherBrainsBrain_SetupBrainAndNeckToDraw()  // 0xA987A2
    {
        if (time_is_frozen_flag == 0)
            MotherBrain_HandleNeck();
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->@base.x_pos = E1->mbn_var_2E;
        E1->@base.y_pos = (ushort)(E1->mbn_var_2F - 21);
        mov24(Ptr(ref enemy_gfx_drawn_hook), 0xA987C9);
    }

    public static void MotherBrain_DrawBrainNeck_EnemyGfxDrawHook()  // 0xA987C9
    {
        MotherBrain_DrawBrain();
        MotherBrain_DrawNeck();
    }

    public static void MotherBrainsBrain_SetupBrainToDraw()  // 0xA987D0
    {
        mov24(Ptr(ref enemy_gfx_drawn_hook), 0xA987DD);
    }

    public static void MotherBrainsBrain_GfxDrawHook()  // 0xA987DD
    {
        MotherBrain_DrawBrain();
    }

    public static void MotherBrainsBody_FirstPhase_DoubleRet()  // 0xA987E1
    {
        if (CheckEventHappened(2) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_00 = earthquake_timer;
            if (Sign16(samus_x_pos - 236))
                if (E1->@base.health == 0)
                {
                    Enemy_MotherBrain* E = Get_MotherBrain(0);
                    E->mbn_var_1D = 1;
                    E->mbn_var_00 = 1;
                    DisableMinimapAndMarkBossRoomAsExplored();
                    QueueMusic_Delayed8(6);
                    MotherBrain_SealWall();
                }
        }
        MotherBrain_SamusCollDetect();
    }

    public static void MotherBrainBody_FakeDeath_Descent_0_Pause()  // 0xA9881D
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0);
        E->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_1);
        E->mbby_var_F = 64;
        MotherBrainBody_FakeDeath_Descent_1();
    }

    public static void MotherBrainBody_FakeDeath_Descent_1()  // 0xA98829
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            CallSomeSamusCode(0);
            *(ushort*)scrolls = scrolls[0];
            E->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_2);
            E->mbby_var_F = 32;
            MotherBrainBody_FakeDeath_Descent_2();
        }
    }

    public static void MotherBrainBody_FakeDeath_Descent_2()  // 0xA9884D
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8(0xFF21);
            E->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_3);
            E->mbby_var_F = 12;
            MotherBrainBody_FakeDeath_Descent_3();
        }
    }

    public static void MotherBrainBody_FakeDeath_Descent_3()  // 0xA9886C
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            CallSomeSamusCode(1);
            E->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_4);
            E->mbby_var_F = 8;
            MotherBrainBody_FakeDeath_Descent_4();
        }
    }

    public static void MotherBrainBody_FakeDeath_Descent_4()  // 0xA98884
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_Pal_BeginScreenFlash();
            LoadFxEntry(2);
            Get_MotherBrain(0x40)->mbn_var_E = Low(Fn.MotherBrainBody_0_Wait);
            E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_5);
            E->mbn_var_F = 0;
            E->mbn_var_37 = 0;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0e, field_1 = 0x02, field_2 = 0xb6b3 });
        }
    }

    public static void MotherBrainBody_FakeDeath_Descent_5()  // 0xA988B2
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_F = 8;
            ushort v2 = (ushort)(E->mbn_var_37 + 1);
            E->mbn_var_37 = v2;
            if ((MotherBrain_FadeToGray_FakeDeath((ushort)(v2 - 1)) & 1) != 0)
                E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Descent_6);
        }
        MotherBrainBody_FakeDeath_Descent_6();
    }

    public static void MotherBrainBody_FakeDeath_Descent_6()  // 0xA988D3
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        CallMotherBrainFunc((uint)(E->mbby_var_E | 0xA90000));
        MotherBrain_HandleFakeDeathExplosions();
    }

    public static void MotherBrain_HandleFakeDeathExplosions()  // 0xA988DD
    {
        short v1;
        short v2;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v1 = (short)(E->mbn_var_38 - 1);
        if (v1 < 0)
        {
            E->mbn_var_38 = 8;
            v2 = (short)(E->mbn_var_39 - 1);
            if (v2 < 0)
                v2 = 7;
            E->mbn_var_39 = (ushort)v2;
            int v3 = (ushort)(4 * v2) >> 1;
            *eproj_spawn_pt = new Point16U { x = g_word_A98929[v3], y = g_word_A98929[v3 + 1] };
            ushort v4 = (ushort)(random_number < 0x4000 ? 12 : 3);
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v4);
            QueueSfx2_Max3(0x24);
        }
        else
            E->mbn_var_38 = (ushort)v1;
    }

    public static void MotherBrainBody_0_Wait()  // 0xA98949
    {
        short v1;
        ushort v0 = 0;
        v1 = 0;
        do
        {
            if (*(ushort*)((byte*)eproj_id + v0) == 0)
                ++v1;
            v0 += 2;
        }
        while ((short)(v0 - 36) < 0);
        if ((short)(v1 - 4) >= 0)
        {
            SpawnEnemy(0xA9, addr_stru_A98AE5);
            Get_MotherBrainBody(0x40)->mbby_var_E = Low(Fn.MotherBrainBody_1_ClearBottomLeftTube);
        }
    }

    public static void MotherBrainBody_1_ClearBottomLeftTube()  // 0xA9896E
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x05, field_1 = 0x09, field_2 = 0xb6c3 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_2_SpawnTopRightTubeFalling);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_2_SpawnTopRightTubeFalling()  // 0xA98983
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            *eproj_spawn_pt = new Point16U { x = 152, y = 47 };
            SpawnEprojWithRoomGfx(0xCC5B, 0x2F);
            E->mbby_var_E = 0x89a0;
        }
    }

    public static void MotherBrainBody_3_ClearCeilingBlock9()  // 0xA989A0
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x09, field_1 = 0x02, field_2 = 0xb6b3 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_4_SpawnTopLeftTubeFalling);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_4_SpawnTopLeftTubeFalling()  // 0xA989B5
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            *eproj_spawn_pt = new Point16U { x = 104, y = 47 };
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainTubeFalling_TopLeft, 0x2F);
            E->mbby_var_E = Low(Fn.MotherBrainBody_4_ClearCeilingBlock6);
        }
    }

    public static void MotherBrainBody_4_ClearCeilingBlock6()  // 0xA989D2
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x06, field_1 = 0x02, field_2 = 0xb6b3 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_5_SpawnTubeFallingEnemy1);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_5_SpawnTubeFallingEnemy1()  // 0xA989E7
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            SpawnEnemy(0xA9, addr_stru_A98AF5);
            E->mbby_var_E = Low(Fn.MotherBrainBody_6_ClearBottomRightTube);
        }
    }

    public static void MotherBrainBody_6_ClearBottomRightTube()  // 0xA989FA
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x0a, field_1 = 0x09, field_2 = 0xb6c7 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_7_SpawnTubeFallingEnemy2);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_7_SpawnTubeFallingEnemy2()  // 0xA98A0F
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            SpawnEnemy(0xA9, addr_stru_A98B05);
            E->mbby_var_E = Low(Fn.MotherBrainBody_8_ClearBottomMiddleLeftTube);
        }
    }

    public static void MotherBrainBody_8_ClearBottomMiddleLeftTube()  // 0xA98A22
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x06, field_1 = 0x0a, field_2 = 0xb6bb });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_9_SpawnTopMiddleLeftFalling);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_9_SpawnTopMiddleLeftFalling()  // 0xA98A37
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            *eproj_spawn_pt = new Point16U { x = 120, y = 59 };
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainTubeFalling_TopMiddleLeft, 0x3B);
            E->mbby_var_E = Low(Fn.MotherBrainBody_10_ClearCeilingTubeColumn7);
        }
    }

    public static void MotherBrainBody_10_ClearCeilingTubeColumn7()  // 0xA98A54
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x07, field_1 = 0x02, field_2 = 0xb6b7 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_11_SpawnTopMiddleRightFalling);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_11_SpawnTopMiddleRightFalling()  // 0xA98A69
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            *eproj_spawn_pt = new Point16U { x = 136, y = 59 };
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainTubeFalling_TopMiddleRight, 0x3B);
            E->mbby_var_E = Low(Fn.MotherBrainBody_12_ClearCeilingTubeColumn8);
        }
    }

    public static void MotherBrainBody_12_ClearCeilingTubeColumn8()  // 0xA98A86
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x08, field_1 = 0x02, field_2 = 0xb6b7 });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_13_SpawnTubeFallingEnemy3);
        E->mbby_var_F = 32;
    }

    public static void MotherBrainBody_13_SpawnTubeFallingEnemy3()  // 0xA98A9B
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            SpawnEnemy(0xA9, Low(Fn.Eproj_Init_0x8bde_SkreeDownLeft));
            E->mbby_var_E = Low(Fn.MotherBrainBody_14_ClearBottomMiddleRightTube);
        }
    }

    public static void MotherBrainBody_14_ClearBottomMiddleRightTube()  // 0xA98AAE
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x09, field_1 = 0x0a, field_2 = 0xb6bb });
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_E = Low(Fn.MotherBrainBody_15_SpawnTubeFallingEnemy4);
        E->mbby_var_F = 2;
    }

    public static void MotherBrainBody_15_SpawnTubeFallingEnemy4()  // 0xA98AC3
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            SpawnEnemy(0xA9, addr_stru_A98B25);
            E->mbby_var_E = Low(Fn.MotherBrainBody_16_ClearBottomMiddleTubes);
        }
    }

    public static void MotherBrainBody_16_ClearBottomMiddleTubes()  // 0xA98AD6
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x07, field_1 = 0x07, field_2 = 0xb6bf });
        Get_MotherBrainBody(0x40)->mbby_var_E = addr_locret_A98AE4;
    }

    public static void MotherBrainsTubesFalling_Init()  // 0xA98B35
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(cur_enemy_index);
        int v1 = E->mbtfg_parameter_1 >> 1;
        E->@base.x_width = g_word_A98B5D[v1];
        E->@base.y_height = g_word_A98B67[v1];
        E->mbtfg_var_B = g_word_A98B71[v1];
        E->mbtfg_var_D = 0;
        E->mbtfg_var_E = 0;
        E->mbtfg_var_C = 0;
        E->mbtfg_var_A = g_off_A98B7B[v1];
    }

    public static void CallMotherBrainsTubesFalling(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.MotherBrainsTubesFalling_Main_NonMain: MotherBrainsTubesFalling_Main_NonMain(k); return;
            case Fn.MotherBrainsTubesFalling_WaitToFall: MotherBrainsTubesFalling_WaitToFall(k); return;
            case Fn.MotherBrainsTubesFalling_Falling: MotherBrainsTubesFalling_Falling(k); return;
            default: Unreachable(); break;
        }
    }

    public static void MotherBrainsTubesFalling_Main(ushort k)  // 0xA98B85
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        CallMotherBrainsTubesFalling((uint)(E->mbtfg_var_A | 0xA90000), k);
    }

    public static void MotherBrainsTubesFalling_Main_NonMain(ushort k)  // 0xA98B88
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        ushort v2 = (ushort)(E->mbtfg_var_C + 6);
        E->mbtfg_var_C = v2;
        Enemy_IncreaseYpos(k, v2);
        if ((short)(E->@base.y_pos - E->mbtfg_var_B) < 0)
            MotherBrainsTubesFalling_HandleSmoke(k);
        else
            MotherBrainsTubesFalling_Explode(k);
    }

    public static void MotherBrainsTubesFalling_HandleSmoke(ushort k)  // 0xA98B9D
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        if ((--E->mbtfg_var_D & 0x8000) != 0)
            MotherBrainsTubesFalling_SpawnSmoke(k);
    }

    public static void MotherBrainsTubesFalling_Explode(ushort k)  // 0xA98BA6
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        E->@base.properties |= kEnemyProps_Deleted;
        *eproj_spawn_pt = new Point16U { x = E->@base.x_pos, y = E->@base.y_pos };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 3);
        QueueSfx2_Max3(0x24);
    }

    public static void MotherBrainsTubesFalling_WaitToFall(ushort k)  // 0xA98BCB
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        if ((--E->mbtfg_parameter_2 & 0x8000) != 0)
        {
            E->mbtfg_var_A = Low(Fn.MotherBrainsTubesFalling_Falling);
            MotherBrainsTubesFalling_Falling(k);
        }
    }

    public static void MotherBrainsTubesFalling_Falling(ushort k)  // 0xA98BD6
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        ushort v2 = (ushort)(E->mbtfg_var_C + 6);
        E->mbtfg_var_C = v2;
        Enemy_IncreaseYpos(k, v2);
        ushort ypos = E->@base.y_pos;
        if (!Sign16(ypos - 244))
            E->@base.properties |= kEnemyProps_Invisible;
        Enemy_MotherBrainsTubesFalling* E1 = Get_MotherBrainsTubesFalling(0x40);
        E1->@base.y_pos = (ushort)(ypos - 56);
        if (Sign16(E1->@base.y_pos - 0xc4))
            MotherBrainsTubesFalling_HandleSmoke(k);
        else
        {
            MotherBrain_Pal_EndScreenFlash();
            EnableEarthquakeAframes(0x19);
            hdma_object_channels_bitmask[0] = 0;
            hdma_object_channels_bitmask[1] = 0;
            E1->@base.y_pos = 196;
            Enemy_MotherBrainsTubesFalling* E0 = Get_MotherBrainsTubesFalling(0);
            E0->@base.x_pos = 59;
            E0->@base.y_pos = 279;
            MotherBrain_SetupNeckForFakeAscent();
            E0->mbtfg_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_0_DrawBG1Row23);
            MotherBrainsTubesFalling_Explode(cur_enemy_index);
        }
    }

    public static void MotherBrainsTubesFalling_SpawnSmoke(ushort k)  // 0xA98C36
    {
        Enemy_MotherBrainsTubesFalling* E = Get_MotherBrainsTubesFalling(k);
        E->mbtfg_var_D = 8;
        ushort v2 = (ushort)(E->mbtfg_var_E + 1 & 3);
        E->mbtfg_var_E = v2;
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + g_word_A98C61[v2]), y = 208 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_0_DrawBG1Row23()  // 0xA98C87
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x02, field_2 = 0xb67b });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x03, field_2 = 0xb67f });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_1_DrawBG1Row45);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_1_DrawBG1Row45()  // 0xA98C9E
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x04, field_2 = 0xb683 });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x05, field_2 = 0xb687 });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_2_DrawBG1Row67);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_2_DrawBG1Row67()  // 0xA98CB5
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x06, field_2 = 0xb68b });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x07, field_2 = 0xb68f });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_3_DrawBG1Row89);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_3_DrawBG1Row89()  // 0xA98CCC
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x08, field_2 = 0xb693 });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x09, field_2 = 0xb697 });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_4_DrawBG1RowAB);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_4_DrawBG1RowAB()  // 0xA98CE3
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x0a, field_2 = 0xb69b });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x0b, field_2 = 0xb69f });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_5_DrawBG1RowCD);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_5_DrawBG1RowCD()  // 0xA98CFA
    {
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x0c, field_2 = 0xb6a3 });
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x02, field_1 = 0x0d, field_2 = 0xb6a7 });
        Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_6_SetupPhase2Gfx);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_6_SetupPhase2Gfx()  // 0xA98D11
    {
        *(ushort*)Ptr(ref layer2_scroll_x) = 257;
        *(ushort*)Ptr(ref reg_BG2SC) &= 0xFFFC;
        WriteColorsToPalette(0x142, 0xa9, addr_kMotherBrainPalette_1 + 2, 0xF);
        WriteColorsToPalette(0x162, 0xa9, addr_kMotherBrainPalette_0 + 2, 0xF);
        Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_7_SetupPhase2Brain);
        nmi_flag_bg2_enemy_vram_transfer = 1;
        Get_MotherBrain(0x40)->mbn_var_02 = 1;
    }

    public static void MotherBrainBody_FakeDeath_Ascent_7_SetupPhase2Brain()  // 0xA98D49
    {
        fx_layer_blending_config_a = 52;
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0x40);
        E->mbby_var_A = Low(Fn.MotherBrainsBrain_SetupBrainAndNeckToDraw);
        Enemy_MotherBrainBody* E0 = Get_MotherBrainBody(0);
        E0->@base.properties &= 0xfbff;
        E->@base.properties &= 0xfbff;
        E->@base.health = 18000;
        E0->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_8_Pause);
        E0->mbby_var_F = 128;
        MotherBrainBody_FakeDeath_Ascent_8_Pause();
    }

    public static void MotherBrainBody_FakeDeath_Ascent_8_Pause()  // 0xA98D79
    {
        Enemy_MotherBrainBody* E = Get_MotherBrainBody(0);
        if ((--E->mbby_var_F & 0x8000) != 0)
        {
            E->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_9_PrepareRise);
            E->mbby_var_F = 32;
            MotherBrainBody_FakeDeath_Ascent_9_PrepareRise();
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_9_PrepareRise()  // 0xA98D8B
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_09 = MotherBrainRisingHdmaObject();
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->@base.properties |= 0x100;
            MotherBrain_SetBrainInstrs(addr_stru_A99C21);
            E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_10_LoadLegTiles);
            E->mbn_var_F = 256;
            MotherBrainBody_FakeDeath_Ascent_10_LoadLegTiles();
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_10_LoadLegTiles()  // 0xA98DB4
    {
        if (ProcessSpriteTilesTransfers(0xa9, addr_stru_A98F8F) != 0)
        {
            Get_MotherBrainBody(0)->mbby_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_11_ContinuePause);
            MotherBrainBody_FakeDeath_Ascent_11_ContinuePause();
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_11_ContinuePause()  // 0xA98DC3
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->@base.x_pos = 59;
            E->@base.y_pos = 279;
            reg_BG2HOFS = 0xffe5;
            reg_BG2VOFS = 0xff27;
            E->mbn_var_04 = 7;
            E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_12_StartMusic);
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_12_StartMusic()  // 0xA98DEC
    {
        MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_9A02);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->@base.instruction_timer = 1;
        Enemy_MotherBrain* E0 = Get_MotherBrain(0);
        E0->@base.properties &= 0xfeff;
        E0->@base.x_pos = 59;
        E0->@base.y_pos = 279;
        reg_BG2HOFS = 0xffe5;
        reg_BG2VOFS = 0xff27;
        QueueMusic_Delayed8(5);
        earthquake_type = 2;
        earthquake_timer = 256;
        E1->mbn_var_34 = 80;
        E1->mbn_var_31 = 1;
        E1->mbn_var_32 = 8;
        E1->mbn_var_33 = 6;
        E0->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_13_Raise);
    }

    public static void MotherBrainBody_FakeDeath_Ascent_13_Raise()  // 0xA98E4D
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort v1;
        if ((nmi_frame_counter_word & 3) != 0 || After(Do(&MotherBrain_SpawnDustCloudsForAscent), After(reg_BG2VOFS += 2, After(v1 = (ushort)(E->@base.y_pos - 2), After(E->@base.y_pos = v1, v1 >= 0xBD)))))
        {
        }
        else
        {
            enemy_bg2_tilemap_size = 320;
            E->@base.y_pos = 188;
            earthquake_timer = 0;
            hdma_object_channels_bitmask[E->mbn_var_09 >> 1] = 0;
            MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_99AA);
            E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_14_WaitForUncouching);
            MotherBrainBody_FakeDeath_Ascent_14_WaitForUncouching();
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_14_WaitForUncouching()  // 0xA98E95
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_02 == 0)
        {
            E->mbn_var_37 = 0;
            E->mbn_var_A = Low(Fn.MotherBrainBody_FakeDeath_Ascent_15_TransitionFromGrey);
            E->mbn_var_F = 0;
        }
    }

    public static void MotherBrainBody_FakeDeath_Ascent_15_TransitionFromGrey()  // 0xA98EAA
    {
        Enemy_MotherBrain* E0 = Get_MotherBrain(0);
        if ((--E0->mbn_var_F & 0x8000) != 0)
        {
            E0->mbn_var_F = 4;
            ushort v3 = (ushort)(E0->mbn_var_37 + 1);
            E0->mbn_var_37 = v3;
            if ((MotherBrain_FadeFromGray_FakeDeath((ushort)(v3 - 1)) & 1) != 0)
            {
                Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
                E1->mbn_var_10 = 1;
                E0->mbn_var_00 = 2;
                E1->mbn_var_12 = 1;
                E1->mbn_var_32 = 6;
                E1->mbn_var_33 = 6;
                E1->mbn_var_34 = 1280;
                E0->mbn_var_A = Low(Fn.MotherBrainBody_2ndphase_16_ShakeHeadMenacingly);
                E0->mbn_var_F = 23;
            }
        }
    }

    public static void MotherBrainBody_2ndphase_16_ShakeHeadMenacingly()  // 0xA98EF5
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9B7F);
            E->mbn_var_A = Low(Fn.MotherBrainBody_2ndphase_17_BringHeadBackUp);
            Get_MotherBrain(0x40)->mbn_var_34 = 64;
            E->mbn_var_F = 256;
            MotherBrainBody_2ndphase_17_BringHeadBackUp();
        }
    }

    public static void MotherBrainBody_2ndphase_17_BringHeadBackUp()  // 0xA98F14
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 2;
            E1->mbn_var_33 = 4;
            E->mbn_var_A = Low(Fn.MotherBrainBody_2ndphase_18_FinishStretching);
            E->mbn_var_F = 64;
            MotherBrainBody_2ndphase_18_FinishStretching();
        }
    }

    public static void MotherBrainBody_2ndphase_18_FinishStretching()  // 0xA98F33
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Get_MotherBrain(0x40)->mbn_var_14 = 1;
            E->mbn_var_A = Low(Fn.MotherBrain_Body_Phase2_Thinking);
        }
    }

    public static void MotherBrain_SpawnDustCloudsForAscent()  // 0xA98F46
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if ((--E->mbn_var_F & 0x8000) != 0)
            E->mbn_var_F = 7;
        *eproj_spawn_pt = new Point16U { x = g_word_A98F7F[E->mbn_var_F], y = 212 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, g_byte_A98F7D[(ushort)(random_number & 0x100) >> 8]);
        QueueSfx2_Max3(0x29);
    }

    public static void MotherBrain_SetupNeckForFakeAscent()  // 0xA9903F
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_24 = 2;
        E->mbn_var_27 = 10;
        E->mbn_var_2D = 10;
        E->mbn_var_2A = 20;
        E->mbn_var_30 = 20;
        E->mbn_var_20 = 18432;
        E->mbn_var_21 = 20480;
        E->mbn_var_34 = 256;
    }

    public static void MotherBrain_HandleNeckLower()  // 0xA99072
    {
        ushort mbn_var_32 = Get_MotherBrain(0x40)->mbn_var_32;
        if (mbn_var_32 != 0)
            switch (mbn_var_32)
            {
                case 2: MotherBrain_HandleNeckLower_2_BobDown(); break;
                case 4: MotherBrain_HandleNeckLower_4_BobUp(); break;
                case 6: MotherBrain_HandleNeckLower_6_Lower(); break;
                case 8: MotherBrain_HandleNeckLower_8_Raise(); break;
                default:
                    Unreachable();
                    while (true)
                    { }
            }
        else
            MotherBrain_HandleNeckLower_0();
    }

    public static void MotherBrain_HandleNeckLower_0()  // 0xA99084
    {
    }

    public static void MotherBrain_HandleNeckLower_2_BobDown()  // 0xA99085
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v1 = (short)(E->mbn_var_20 - E->mbn_var_34);
        if ((ushort)v1 < 0x2800)
        {
            E->mbn_var_32 = 4;
            v1 = 10240;
        }
        E->mbn_var_20 = (ushort)v1;
    }

    public static void MotherBrain_HandleNeckLower_4_BobUp()  // 0xA990A2
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if (Sign16(E->@base.y_pos - 60))
            E->mbn_var_32 = 2;
        else
        {
            v1 = (short)(E->mbn_var_34 + E->mbn_var_20);
            if ((ushort)v1 >= 0x9000)
            {
                E->mbn_var_32 = 2;
                v1 = -0x7000;
            }
            E->mbn_var_20 = (ushort)v1;
        }
    }

    public static void MotherBrain_HandleNeckLower_6_Lower()  // 0xA990CF
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v1 = (short)(E->mbn_var_20 - E->mbn_var_34);
        if ((ushort)v1 < 0x3000)
        {
            E->mbn_var_32 = 0;
            v1 = 12288;
        }
        E->mbn_var_20 = (ushort)v1;
    }

    public static void MotherBrain_HandleNeckLower_8_Raise()  // 0xA990EC
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v1 = (short)(E->mbn_var_34 + E->mbn_var_20);
        if ((ushort)v1 >= 0x9000)
        {
            E->mbn_var_32 = 0;
            v1 = -0x7000;
        }
        E->mbn_var_20 = (ushort)v1;
    }

    public static void MotherBrain_HandleNeckUpper()  // 0xA99109
    {
        short v2;
        short v6;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        ushort mbn_var_33 = E->mbn_var_33;
        if (mbn_var_33 != 0)
            switch (mbn_var_33)
            {
                case 2:
                    if ((short)(E->@base.y_pos + 4 - samus_y_pos) < 0)
                    {
                        v2 = (short)(E->mbn_var_21 - E->mbn_var_34);
                        if ((ushort)v2 < 0x2000)
                        {
                            E->mbn_var_33 = 4;
                            v2 = 0x2000;
                        }
                        E->mbn_var_21 = (ushort)v2;
                    }
                    else
                    {
                        E->mbn_var_32 = 4;
                        E->mbn_var_33 = 4;
                    }
                    break;
                case 4:
                {
                    ushort r18 = (ushort)(E->mbn_var_20 + 2048);
                    ushort v4 = (ushort)(E->mbn_var_34 + E->mbn_var_21);
                    if (v4 >= r18)
                    {
                        E->mbn_var_33 = 2;
                        v4 = r18;
                    }
                    E->mbn_var_21 = v4;
                    break;
                }
                case 6:
                    v6 = (short)(E->mbn_var_21 - E->mbn_var_34);
                    if ((ushort)v6 < 0x2000)
                    {
                        E->mbn_var_33 = 0;
                        v6 = 0x2000;
                    }
                    E->mbn_var_21 = (ushort)v6;
                    break;
                case 8:
                {
                    ushort r18 = (ushort)(E->mbn_var_20 + 2048);
                    ushort v8 = (ushort)(E->mbn_var_34 + E->mbn_var_21);
                    if (v8 >= r18)
                    {
                        E->mbn_var_33 = 0;
                        v8 = r18;
                    }
                    E->mbn_var_21 = v8;
                    break;
                }
                default:
                    Unreachable();
                    while (true)
                    { }
            }
    }

    public static void MotherBrain_HandleNeck()  // 0xA991B8
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_0A = (ushort)(E->@base.x_pos - 80);
        E->mbn_var_0B = (ushort)(E->@base.y_pos + 46);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        if (E1->mbn_var_31 != 0)
        {
            MotherBrain_HandleNeckLower();
            MotherBrain_HandleNeckUpper();
        }
        ushort r18 = (byte)(E1->mbn_var_20 >> 8);
        E1->mbn_var_22 = (ushort)(E->mbn_var_0A + ComputeSinMult(E1->mbn_var_24, r18) + 112);
        E1->mbn_var_23 = (ushort)(E->mbn_var_0B + ComputeCosMult(E1->mbn_var_24, r18) - 96);
        E1->mbn_var_25 = (ushort)(E->mbn_var_0A + ComputeSinMult(E1->mbn_var_27, r18) + 112);
        E1->mbn_var_26 = (ushort)(E->mbn_var_0B + ComputeCosMult(E1->mbn_var_27, r18) - 96);
        E1->mbn_var_28 = (ushort)(E->mbn_var_0A + ComputeSinMult(E1->mbn_var_2A, r18) + 112);
        E1->mbn_var_29 = (ushort)(E->mbn_var_0B + ComputeCosMult(E1->mbn_var_2A, r18) - 96);
        r18 = (byte)(E1->mbn_var_21 >> 8);
        E1->mbn_var_2B = (ushort)(E1->mbn_var_28 + ComputeSinMult(E1->mbn_var_2D, r18));
        E1->mbn_var_2C = (ushort)(E1->mbn_var_29 + ComputeCosMult(E1->mbn_var_2D, r18));
        E1->mbn_var_2E = (ushort)(E1->mbn_var_28 + ComputeSinMult(E1->mbn_var_30, r18));
        E1->mbn_var_2F = (ushort)(E1->mbn_var_29 + ComputeCosMult(E1->mbn_var_30, r18));
    }

    public static ushort CallMotherBrainInstr(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.MotherBrain_Instr_Goto: return MotherBrain_Instr_Goto(k);
            case Fn.MotherBrain_Instr_EnableNeckMovementGoto: return MotherBrain_Instr_EnableNeckMovementGoto(k);
            case Fn.MotherBrain_Instr_DisableNeckMovement: return MotherBrain_Instr_DisableNeckMovement(k);
            case Fn.MotherBrain_Instr_QueueSfx2: return MotherBrain_Instr_QueueSfx2(k);
            case Fn.MotherBrain_Instr_QueueSfx3: return MotherBrain_Instr_QueueSfx3(k);
            case Fn.MotherBrain_Instr_SpawnDroolEproj: return MotherBrain_Instr_SpawnDroolEproj(k);
            case Fn.MotherBrain_Instr_SpawnPurpleBreath: return MotherBrain_Instr_SpawnPurpleBreath(k);
            case Fn.MotherBrain_Instr_SetMainShakeTimer50: return MotherBrain_Instr_SetMainShakeTimer50(k);
            case Fn.MotherBrain_Instr_GotoEitherOr: return MotherBrain_Instr_GotoEitherOr(k);
            case Fn.MotherBrain_Instr_MaybeGoto: return MotherBrain_Instr_MaybeGoto(k);
            case Fn.MotherBrain_Instr_MaybeGoto2: return MotherBrain_Instr_MaybeGoto2(k);
            case Fn.MotherBrain_Instr_Goto2: return MotherBrain_Instr_Goto2(k);
            case Fn.MotherBrain_Instr_QueueShitroidAttackSfx: return MotherBrain_Instr_QueueShitroidAttackSfx(k);
            case Fn.MotherBrain_Instr_SpawnBlueRingEproj: return MotherBrain_Instr_SpawnBlueRingEproj(k);
            case Fn.MotherBrain_Instr_AimRingsAtShitroid: return MotherBrain_Instr_AimRingsAtShitroid(k);
            case Fn.MotherBrain_Instr_AimRingsAtSamus: return MotherBrain_Instr_AimRingsAtSamus(k);
            case Fn.MotherBrain_Instr_IncrShitroidAttackCtr: return MotherBrain_Instr_IncrShitroidAttackCtr(k);
            case Fn.MotherBrain_Instr_SetShitroidAttackCtr0: return MotherBrain_Instr_SetShitroidAttackCtr0(k);
            case Fn.MotherBrain_Instr_SpawnBombEproj: return MotherBrain_Instr_SpawnBombEproj(k);
            case Fn.MotherBrain_Instr_SpawnLaserEproj: return MotherBrain_Instr_SpawnLaserEproj(k);
            case Fn.MotherBrain_Instr_SpawnRainbowEproj: return MotherBrain_Instr_SpawnRainbowEproj(k);
            case Fn.MotherBrain_Instr_SetupFxForRainbowBeam: return MotherBrain_Instr_SetupFxForRainbowBeam(k);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static int MotherBrain_Func_1_DoubleRet()
    {
        ushort v5 = 0;
        Enemy_MotherBrain* E = null;
        ushort pc = 0;
        byte* p = null;
        E = Get_MotherBrain(0);
        pc = E->mbn_var_21;
        if (!Sign16(pc))
            return -1;
        p = RomPtr(0xA9, pc);
        if (time_is_frozen_flag != 0)
            return Word(p + 2);
        v5 = Word(p);
        if (Sign16(v5))
            goto LABEL_10;
        if ((short)(v5 - E->mbn_var_20) >= 0)
        {
            E->mbn_var_20++;
            return Word(p + 2);
        }
        pc += 4;
        again_1:
        ;
        p = RomPtr(0xA9, pc);
        v5 = Word(p);
        if (!Sign16(v5))
            goto end_1;
        LABEL_10:
        pc = CallMotherBrainInstr((uint)(v5 | 0xA90000), (ushort)(pc + 2));
        ;
        goto again_1;
        end_1:
        ;
        E->mbn_var_20 = 1;
        E->mbn_var_21 = pc;
        return Word(p + 2);
    }

    public static void MotherBrain_DrawNeck()  // 0xA99303
    {
        if ((Get_MotherBrain(0)->@base.properties & kEnemyProps_Invisible) == 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0x40);
            MotherBrain_DrawNeckSegment(E->mbn_var_2E, E->mbn_var_2F);
            MotherBrain_DrawNeckSegment(E->mbn_var_2B, E->mbn_var_2C);
            MotherBrain_DrawNeckSegment(E->mbn_var_28, E->mbn_var_29);
            MotherBrain_DrawNeckSegment(E->mbn_var_25, E->mbn_var_26);
            MotherBrain_DrawNeckSegment(E->mbn_var_22, E->mbn_var_23);
        }
    }

    public static void MotherBrain_DrawBrain()  // 0xA99357
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if (E->mbn_var_14 != 0 && E->mbn_var_15 == 0 && (random_number & 0x8000) == 0)
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainPurpleBreathSmall, random_number);
        int tt = MotherBrain_Func_1_DoubleRet();
        if (tt < 0)
            return;
        ushort v2 = (ushort)tt;
        ushort mbn_var_0D = Get_MotherBrain(0)->mbn_var_0D;
        if ((E->@base.flash_timer & 1) != 0)
            mbn_var_0D = 0;
        ushort r22 = mbn_var_0D;
        ushort mbn_var_00 = E->mbn_var_00;
        ushort flash_timer;
        if (mbn_var_00 != 0)
        {
            flash_timer = (ushort)(mbn_var_00 - 1);
            E->mbn_var_00 = flash_timer;
        }
        else
        {
            flash_timer = E->@base.flash_timer;
            if (flash_timer == 0)
                flash_timer = E->@base.shake_timer;
        }
        int v6 = (flash_timer & 6) >> 1;
        ushort r18 = (ushort)(E->@base.x_pos + g_word_A993BB[v6]);
        if ((short)(r18 + 32 - layer1_x_pos) >= 0)
        {
            ushort r20 = (ushort)(E->@base.y_pos + g_word_A993C3[v6]);
            MotherBrain_AddSpritemapToOam(v2, r18, r20, r22);
        }
    }

    public static void MotherBrain_DrawNeckSegment(ushort x, ushort y)  // 0xA993CB
    {
        int v0 = (Get_MotherBrain(0x40)->@base.flash_timer & 6) >> 1;
        MotherBrain_AddSpritemapToOam(addr_kMotherBrain_Sprmap_A694, (ushort)(x + g_word_A993BB[v0]), (ushort)(y + g_word_A993C3[v0]), Get_MotherBrain(0)->mbn_var_0C);
    }

    public static void MotherBrain_AddSpritemapToOam(ushort j, ushort r18, ushort r20, ushort r22)  // 0xA993EE
    {
        byte* p = RomPtr(0xA9, j);
        int n = Word(p);
        p += 2;
        int idx = oam_next_ptr;
        do
        {
            short y = (short)(r20 + (sbyte)p[2] - layer1_y_pos);
            if (y >= 0)
            {
                OamEnt* oam = gOamEnt(idx);
                ushort x = (ushort)(r18 + Word(p) - layer1_x_pos);
                oam->xcoord = (byte)x;
                View.Sprite(oam, x, Word(p));
                oam->ycoord = (byte)y;
                *(ushort*)&oam->charnum = (ushort)(r22 | Word(p + 3));
                oam_ext[idx >> 5] |= (ushort)(((x & 0x100) >> 8 | (*(short*)p < 0 ? 1 : 0) * 2) << 2 * (idx >> 2 & 7));
                idx = idx + 4 & 0x1FF;
            }
            p += 5;
        }
        while (--n != 0);
        oam_next_ptr = (ushort)idx;
    }

    public static void MotherBrain_CalculateRainbowBeamHdma()  // 0xA99466
    {
        MotherBrain_CalcHdma();
    }

    public static void MotherBrain_MoveBodyDownScrollLeft(ushort k, ushort a)  // 0xA99552
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.y_pos += a;
        reg_BG2VOFS -= a;
        reg_BG2HOFS = (ushort)(k + 34 - E->@base.x_pos);
    }

    public static void MotherBrain_MoveBodyDown(ushort a)  // 0xA99579
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.y_pos += a;
        reg_BG2VOFS -= a;
        reg_BG2HOFS = (ushort)(34 - E->@base.x_pos);
    }

    public static void MotherBrain_FootstepEffect()  // 0xA99599
    {
        earthquake_type = 1;
        earthquake_timer = 4;
        if (Get_MotherBrain(0)->mbn_var_00 == 3)
        { }
    }

    public static ushort* MotherBrain_Instr_MoveBodyUp10Left4(ushort k, ushort* jp)  // 0xA995B6
    {
        MotherBrain_MoveBodyDownScrollLeft(4, 0xFFF6);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveBodyUp16Left4(ushort k, ushort* jp)  // 0xA995C0
    {
        MotherBrain_MoveBodyDownScrollLeft(4, 0xFFF0);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveBodyUp12Right2(ushort k, ushort* jp)  // 0xA995CA
    {
        MotherBrain_MoveBodyDownScrollLeft(0xFFFE, 0xFFF4);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown12Left4(ushort k, ushort* jp)  // 0xA995DE
    {
        MotherBrain_MoveBodyDownScrollLeft(4, 0xC);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown16Right2(ushort k, ushort* jp)  // 0xA995E8
    {
        MotherBrain_MoveBodyDownScrollLeft(0xFFFE, 0x10);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown10Right2(ushort k, ushort* jp)  // 0xA995F2
    {
        MotherBrain_MoveBodyDownScrollLeft(0xFFFE, 0xA);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveUp2Right1(ushort k, ushort* jp)  // 0xA995FC
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ++E->@base.x_pos;
        MotherBrain_MoveBodyDown(0xFFFE);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveRight2(ushort k, ushort* jp)  // 0xA9960C
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos += 2;
        MotherBrain_MoveBodyDown(0);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveUp1(ushort k, ushort* jp)  // 0xA9961C
    {
        MotherBrain_MoveBodyDown(1);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveUp1Right3_Sfx(ushort k, ushort* jp)  // 0xA99622
    {
        MotherBrain_FootstepEffect();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos += 3;
        MotherBrain_MoveBodyDown(1);
        return jp;
    }

    public static ushort* MotherBrain_Instr_Down2Right15(ushort k, ushort* jp)  // 0xA99638
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos += 15;
        MotherBrain_MoveBodyDown(0xFFFE);
        return jp;
    }

    public static ushort* MotherBrain_Instr_Down4Right6(ushort k, ushort* jp)  // 0xA99648
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos += 6;
        MotherBrain_MoveBodyDown(0xFFFC);
        return jp;
    }

    public static ushort* MotherBrain_Instr_Up4Left2(ushort k, ushort* jp)  // 0xA99658
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos -= 2;
        MotherBrain_MoveBodyDown(4);
        return jp;
    }

    public static ushort* MotherBrain_Instr_Up2Left1_Sfx(ushort k, ushort* jp)  // 0xA99668
    {
        MotherBrain_FootstepEffect();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        --E->@base.x_pos;
        MotherBrain_MoveBodyDown(2);
        return jp;
    }

    public static ushort* MotherBrain_Instr_Up2Left1_Sfx2(ushort k, ushort* jp)  // 0xA9967E
    {
        MotherBrain_FootstepEffect();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        --E->@base.x_pos;
        MotherBrain_MoveBodyDown(2);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveLeft2(ushort k, ushort* jp)  // 0xA99694
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos -= 2;
        MotherBrain_MoveBodyDown(0);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown1(ushort k, ushort* jp)  // 0xA996A4
    {
        MotherBrain_MoveBodyDown(0xFFFF);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown1Left3(ushort k, ushort* jp)  // 0xA996AA
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos -= 3;
        MotherBrain_MoveBodyDown(0xFFFF);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveUp2Left15_Sfx(ushort k, ushort* jp)  // 0xA996BA
    {
        MotherBrain_FootstepEffect();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos -= 15;
        MotherBrain_MoveBodyDown(2);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveUp4Left6(ushort k, ushort* jp)  // 0xA996D0
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos -= 6;
        MotherBrain_MoveBodyDown(4);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown4Right2(ushort k, ushort* jp)  // 0xA996E0
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.x_pos += 2;
        MotherBrain_MoveBodyDown(0xFFFC);
        return jp;
    }

    public static ushort* MotherBrain_Instr_MoveDown2Right1(ushort k, ushort* jp)  // 0xA996F0
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ++E->@base.x_pos;
        MotherBrain_MoveBodyDown(0xFFFE);
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_Standing(ushort k, ushort* jp)  // 0xA99700
    {
        Get_MotherBrain(0)->mbn_var_02 = 0;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_Walking(ushort k, ushort* jp)  // 0xA99708
    {
        Get_MotherBrain(0)->mbn_var_02 = 1;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_Crouched(ushort k, ushort* jp)  // 0xA99710
    {
        Get_MotherBrain(0)->mbn_var_02 = 3;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_CrouchedTrans(ushort k, ushort* jp)  // 0xA99718
    {
        Get_MotherBrain(0)->mbn_var_02 = 2;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_DeathBeamMode(ushort k, ushort* jp)  // 0xA99720
    {
        Get_MotherBrain(0)->mbn_var_02 = 4;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SetPose_LeaningDown(ushort k, ushort* jp)  // 0xA99728
    {
        Get_MotherBrain(0)->mbn_var_02 = 6;
        return jp;
    }

    public static ushort* MotherBrain_Instr_SpawnEprojToOffset(ushort k, ushort* jp)  // 0xA99AC8
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + jp[0]), y = (ushort)(E->@base.y_pos + jp[1]) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, jp[2]);
        return jp + 3;
    }

    public static ushort* MotherBrain_Instr_SpawnDeathBeamEproj(ushort k, ushort* jp)  // 0xA99AEF
    {
        QueueSfx2_Max6(0x63);
        SpawnEprojWithGfx(0, 0x40, addr_kEproj_MotherBrainDeathBeamCharging);
        return jp;
    }

    public static ushort* MotherBrain_Instr_IncrBeamAttackPhase(ushort k, ushort* jp)  // 0xA99B05
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ++E->mbn_var_17;
        return jp;
    }

    public static ushort MotherBrain_Instr_Goto(ushort k)  // 0xA99B0F
    {
        return *(ushort*)RomPtr(0xA9, k);
    }

    public static ushort MotherBrain_Instr_EnableNeckMovementGoto(ushort k)  // 0xA99B14
    {
        Get_MotherBrain(0x40)->mbn_var_31 = 1;
        return *(ushort*)RomPtr(0xA9, k);
    }

    public static ushort MotherBrain_Instr_DisableNeckMovement(ushort k)  // 0xA99B20
    {
        Get_MotherBrain(0x40)->mbn_var_31 = 0;
        return k;
    }

    public static ushort MotherBrain_Instr_QueueSfx2(ushort k)  // 0xA99B28
    {
        ushort* v2 = (ushort*)RomPtr(0xA9, k);
        QueueSfx2_Max6(*v2);
        return (ushort)(k + 2);
    }

    public static ushort MotherBrain_Instr_QueueSfx3(ushort k)  // 0xA99B32
    {
        ushort* v2 = (ushort*)RomPtr(0xA9, k);
        QueueSfx3_Max6(*v2);
        return (ushort)(k + 2);
    }

    public static ushort MotherBrain_Instr_SpawnDroolEproj(ushort k)  // 0xA99B3C
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if (E->mbn_var_12 != 0)
        {
            ushort v2 = (ushort)(E->mbn_var_13 + 1);
            if (!Sign16(E->mbn_var_13 - 5))
                v2 = 0;
            E->mbn_var_13 = v2;
            ushort v3 = (ushort)(Sign16(E->mbn_var_34 - 128) ? addr_kEproj_MotherBrainDrool : addr_kEproj_MotherBrainDyingDrool);
            SpawnEprojWithRoomGfx(v3, E->mbn_var_13);
        }
        return k;
    }

    public static ushort MotherBrain_Instr_SpawnPurpleBreath(ushort k)  // 0xA99B6D
    {
        SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainPurpleBreathBig, 0);
        return k;
    }

    public static ushort MotherBrain_Instr_SetMainShakeTimer50(ushort k)  // 0xA99B77
    {
        Get_MotherBrain(0x40)->mbn_var_00 = 50;
        return k;
    }

    public static ushort MotherBrain_Instr_GotoEitherOr(ushort k)  // 0xA99C65
    {
        ushort result = addr_stru_A99C5F;
        if ((random_number & 0xFFF) >= 0xFE0)
            return addr_stru_A99C47;
        return result;
    }

    public static ushort MotherBrain_Instr_MaybeGoto(ushort k)  // 0xA99CAD
    {
        if (random_number < 0xF000)
            return addr_stru_A99C9F;
        return k;
    }

    public static ushort MotherBrain_Instr_MaybeGoto2(ushort k)  // 0xA99D0D
    {
        if ((random_number & 0xFFF) < 0xEC0)
            return MotherBrain_Instr_Goto2(k);
        return k;
    }

    public static ushort MotherBrain_Instr_QueueShitroidAttackSfx(ushort k)  // 0xA99DF7
    {
        if (Get_MotherBrain(0)->mbn_var_13 != 11)
            QueueSfx2_Max6(g_word_A99E0F[0]);
        return k;
    }

    public static ushort MotherBrain_Instr_Goto2(ushort k)  // 0xA99D21
    {
        return addr_stru_A99CD1;
    }

    public static ushort MotherBrain_Instr_SpawnBlueRingEproj(ushort k)  // 0xA99E29
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainBlueRingLasers, E->mbn_var_1A);
        return k;
    }

    public static ushort MotherBrain_Instr_AimRingsAtShitroid(ushort k)  // 0xA99E37
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        Enemy_MotherBrain* E1 = Get_MotherBrain(E->mbn_var_0A);
        MotherBrain_Instr_AimRings((ushort)(E1->@base.x_pos - E->@base.x_pos - 10), (ushort)(E1->@base.y_pos - E->@base.y_pos - 16));
        return k;
    }

    public static ushort MotherBrain_Instr_AimRingsAtSamus(ushort k)  // 0xA99E5B
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        MotherBrain_Instr_AimRings((ushort)(samus_x_pos - E->@base.x_pos - 10), (ushort)(samus_y_pos - E->@base.y_pos - 16));
        return k;
    }

    public static void MotherBrain_Instr_AimRings(ushort x, ushort y)  // 0xA99E77
    {
        ushort v0 = 0;
        v0 = (byte)-(CalculateAngleFromXY(x, y) + 0x80);
        if (!!Sign8(v0 - 16))
            goto end_1;
        if ((byte)v0 < 0x48)
            goto LABEL_6;
        LABEL_5:
        Lo(ref v0) = 72;
        goto LABEL_6;
        end_1:
        ;
        if (Sign8(v0 + 64))
            goto LABEL_5;
        Lo(ref v0) = 16;
        LABEL_6:
        Get_MotherBrain(0)->mbn_var_1A = v0;
    }

    public static ushort MotherBrain_Instr_IncrShitroidAttackCtr(ushort k)  // 0xA99EA3
    {
        short v3;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v3 = (short)(E->mbn_var_13 + 1);
        if ((ushort)v3 >= 0xC)
            v3 = 12;
        E->mbn_var_13 = (ushort)v3;
        return k;
    }

    public static ushort MotherBrain_Instr_SetShitroidAttackCtr0(ushort k)  // 0xA99EB5
    {
        Get_MotherBrain(0)->mbn_var_13 = 0;
        return k;
    }

    public static ushort MotherBrain_Instr_SpawnBombEproj(ushort k)  // 0xA99EBD
    {
        ushort* v2 = (ushort*)RomPtr(0xA9, k);
        SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainBomb, *v2);
        return (ushort)(k + 2);
    }

    public static ushort MotherBrain_Instr_SpawnLaserEproj(ushort k)  // 0xA99F46
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_31 = 0;
        eproj_spawn_r22 = 1;
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + 16), y = (ushort)(E->@base.y_pos + 4) };
        SpawnEprojWithRoomGfx(addr_stru_86A17B, 1);
        return k;
    }

    public static ushort MotherBrain_Instr_SpawnRainbowEproj(ushort k)  // 0xA99F84
    {
        SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainRainbowBeamCharging, 0);
        return k;
    }

    public static ushort MotherBrain_Instr_SetupFxForRainbowBeam(ushort k)  // 0xA99F8E
    {
        Get_MotherBrain(0x40)->mbn_var_14 = 0;
        MotherBrain_SetupBrainPalForLaser();
        QueueSfx2_Max6(0x7F);
        return k;
    }

    public static void MotherBrain_Phase3_Death_0()  // 0xA9AEE1
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.properties |= kEnemyProps_Tangible;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->@base.properties |= 0x400;
        E->mbn_var_04 = 0;
        if ((MotherBrain_MakeWalkBackwards(0x28, 6) & 1) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_1);
            E->mbn_var_F = 128;
            MotherBrain_Phase3_Death_1();
        }
    }

    public static void MotherBrain_Phase3_Death_1()  // 0xA9AF12
    {
        MotherBrain_GenerateSmokyExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_2);
    }

    public static void MotherBrain_Phase3_Death_2()  // 0xA9AF21
    {
        MotherBrain_GenerateSmokyExplosions();
        if ((MotherBrain_MakeWalkForwards(2, 0x60) & 1) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C39);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 6;
            E1->mbn_var_33 = 6;
            E1->mbn_var_34 = 1280;
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_3);
            E->mbn_var_F = 32;
        }
    }

    public static void MotherBrain_Phase3_Death_3()  // 0xA9AF54
    {
        MotherBrain_GenerateSmokyExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 0;
            E1->mbn_var_33 = 0;
            E1->mbn_var_12 = 0;
            E1->mbn_var_14 = 0;
            E1->mbn_var_10 = 0;
            E1->mbn_var_11 = 0;
            for (int i = 28; i >= 0; i -= 2)
                palette_buffer[(i >> 1) + 241] = palette_buffer[(i >> 1) + 145];
            MotherBrain_HealthBasedPaletteHandling();
            E->mbn_var_0D = 3584;
            E1->mbn_var_E = 0;
            E1->mbn_var_F = 0;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_4);
            MotherBrain_Phase3_Death_4();
        }
    }

    public static void MotherBrain_Phase3_Death_4()  // 0xA9AF9D
    {
        MotherBrain_GenerateMixedExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_37 = 0;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_5);
            E->mbn_var_F = 0;
            MotherBrain_Phase3_Death_5();
        }
    }

    public static void MotherBrain_Phase3_Death_5()  // 0xA9AFB6
    {
        HandleMotherBrainBodyFlickering();
        MotherBrain_GenerateMixedExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_F = 16;
            ushort v2 = (ushort)(E->mbn_var_37 + 1);
            E->mbn_var_37 = v2;
            if ((MotherBrain_FadePalToBlack((ushort)(v2 - 1)) & 1) != 0)
            {
                enemy_bg2_tilemap_size = 710;
                for (int i = 710; i >= 0; i -= 2)
                    tilemap_stuff[i >> 1] = 824;
                nmi_flag_bg2_enemy_vram_transfer = 1;
                E->@base.properties = (ushort)(E->@base.properties & 0xDEFF | 0x100);
                E->@base.extra_properties = 0;
                E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_6);
                E->mbn_var_F = 16;
            }
        }
    }

    public static void MotherBrain_Phase3_Death_6()  // 0xA9B013
    {
        MotherBrain_GenerateMixedExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_7);
    }

    public static void MotherBrain_GenerateSmokyExplosions()  // 0xA9B022
    {
        MotherBrain_GenerateExplosions(0x10, addr_word_A9B10F, 2);
    }

    public static void MotherBrain_GenerateMixedExplosions()  // 0xA9B031
    {
        MotherBrain_GenerateExplosions(8, addr_word_A9B109, 4);
    }

    public static void MotherBrain_GenerateExplosions(ushort a, ushort r22, ushort r24)  // 0xA9B03E
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        bool v2 = (--E->mbn_var_E & 0x8000) != 0;
        if (v2)
        {
            E->mbn_var_E = a;
            v2 = (--E->mbn_var_F & 0x8000) != 0;
            if (v2)
                E->mbn_var_F = 6;
            ushort v3 = (ushort)(16 * E->mbn_var_F);
            ushort v4 = r24;
            ushort v9;
            do
            {
                v9 = v4;
                int v5 = v3 >> 1;
                *eproj_spawn_pt = new Point16U { x = g_word_A9B099[v5], y = g_word_A9B099[v5 + 1] };
                ushort* v6 = (ushort*)RomPtr(0xA9, r22);
                ushort v7 = *v6;
                ushort Random = NextRandom();
                if (Random >= 0x4000)
                {
                    v7 = v6[1];
                    if (Random >= 0xE000)
                        v7 = v6[2];
                }
                SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainDeathExplosion, v7);
                v3 += 4;
                v4 = (ushort)(v9 - 1);
            }
            while (v9 != 1);
            QueueSfx3_Max3(0x13);
        }
    }

    public static void MotherBrain_Phase3_Death_7()  // 0xA9B115
    {
        MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C29);
        Get_MotherBrain(0x40)->mbn_var_A = Low(Fn.MotherBrainsBrain_SetupBrainToDraw);
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_F = 0;
        E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_8);
        MotherBrain_Phase3_Death_8();
    }

    public static void MotherBrain_Phase3_Death_8()  // 0xA9B12D
    {
        short v3;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort v1 = (ushort)(E->mbn_var_F + 32);
        E->mbn_var_F = v1;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        v3 = (short)(E1->@base.y_pos + (byte)(v1 >> 8));
        if ((ushort)v3 >= 0xC4)
        {
            EnableEarthquakeAframes(2);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_9);
            E->mbn_var_F = 256;
            v3 = 196;
        }
        E1->@base.y_pos = (ushort)v3;
    }

    public static void MotherBrain_Phase3_Death_9()  // 0xA9B15E
    {
        if (ProcessSpriteTilesTransfers(0xa9, addr_stru_A99003) != 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_10);
            E->mbn_var_F = 32;
        }
    }

    public static void MotherBrain_Phase3_Death_10()  // 0xA9B173
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_37 = 0;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_11);
            E->mbn_var_F = 0;
        }
    }

    public static void MotherBrain_Phase3_Death_11()  // 0xA9B189
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            ushort v2 = (ushort)(E->mbn_var_37 + 1);
            E->mbn_var_37 = v2;
            if ((MotherBrain_FadeToGray_RealDeath((ushort)(v2 - 1)) & 1) != 0)
            {
                MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9D25);
                E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_12);
                E->mbn_var_F = 256;
            }
            else
                E->mbn_var_F = 16;
        }
    }

    public static void MotherBrain_Phase3_Death_12()  // 0xA9B1B8
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_13);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->@base.properties |= 0x400;
            E->mbn_var_04 = 0;
        }
    }

    public static void MotherBrain_Phase3_Death_13()  // 0xA9B1D5
    {
        if ((ProcessCorpseRotting(0x40) & 1) != 0)
        {
            ushort dms_var_53 = Get_DeadMonsters(0x40)->dms_var_53;
            ProcessCorpseRottingVramTransfers(dms_var_53);
        }
        else
        {
            Enemy_DeadMonsters* E1 = Get_DeadMonsters(0x40);
            E1->@base.properties = (ushort)(E1->@base.properties & 0xDEFF | 0x100);
            E1->@base.extra_properties = 0;
            QueueMusic_Delayed8(0);
            QueueMusic_Delayed8(0xFF24);
            E1 = Get_DeadMonsters(0);
            E1->dms_var_A = Low(Fn.MotherBrain_Phase3_Death_14_20framedelay);
            E1->dms_var_F = 20;
            MotherBrain_Phase3_Death_14_20framedelay();
        }
    }

    public static void MotherBrain_Phase3_Death_14_20framedelay()  // 0xA9B211
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->@base.x_pos = 0;
            E1->@base.y_pos = 0;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_15_LoadEscapeTimerTiles);
        }
    }

    public static void MotherBrain_CorpseRottingFinished()  // 0xA9B223
    {
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E1->@base.x_pos + (random_number & 0x1F) - 16), y = (ushort)(E1->@base.y_pos + 16) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0xA);
        if ((random_enemy_counter & 7) == 0)
            QueueSfx2_Max3(0x10);
    }

    public static void MotherBrain_Phase3_Death_15_LoadEscapeTimerTiles()  // 0xA9B258
    {
        if (ProcessSpriteTilesTransfers(0xa6, addr_stru_A6C4CB) != 0)
        {
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_16_StartEscape);
            MotherBrain_Phase3_Death_16_StartEscape();
        }
    }

    public static void MotherBrain_Phase3_Death_16_StartEscape()  // 0xA9B26D
    {
        if (ProcessSpriteTilesTransfers(0xa9, addr_stru_A9902F) != 0)
        {
            WriteColorsToPalette(0x122, 0xa9, addr_kMotherBrainPalette_5 + 2, 0xE);
            QueueMusic_Delayed8(7);
            earthquake_type = 5;
            earthquake_timer = 0xffff;
            SpawnPalfxObject(addr_kPalfx_FFC9);
            SpawnPalfxObject(addr_kPalfx_FFCD);
            SpawnPalfxObject(addr_kPalfx_FFD1);
            SpawnPalfxObject(addr_kPalfx_FFD5);
            Get_MotherBrain(0x40)->mbn_var_02 = 0;
            SetupZebesEscapeTypewriter();
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_F = 32;
            ushort v1 = Low(Fn.MotherBrain_Phase3_Death_17_SpawnTimeBomb);
            if (japanese_text_flag == 0)
                v1 = Low(Fn.MotherBrain_Phase3_Death_18_TypesZebesText);
            E->mbn_var_A = v1;
        }
    }

    public static void MotherBrain_Phase3_Death_17_SpawnTimeBomb()  // 0xA9B2D1
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_18_TypesZebesText);
            SpawnEprojWithRoomGfx(addr_kEproj_TimeBombSetJapaneseText, Low(Fn.MotherBrain_Phase3_Death_18_TypesZebesText));
        }
        MotherBrain_Phase3_Death_18_TypesZebesText();
    }

    public static void MotherBrain_Phase3_Death_18_TypesZebesText()  // 0xA9B2E3
    {
        if ((HandleTypewriterText_Ext(0x2610) & 1) != 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_19_EscapeDoorExploding);
            E->mbn_var_F = 32;
        }
    }

    public static void MotherBrain_Phase3_Death_19_EscapeDoorExploding()  // 0xA9B2F9
    {
        MotherBrain_GenerateEscapeDoorExploding();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            CallSomeSamusCode(0xF);
            timer_status = 2;
            SetBossBitForCurArea(2);
            SetEventHappened(0xE);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_20_BlowUpEscapeDoor);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_E = 0;
            E1->mbn_var_F = 0;
        }
    }

    public static void MotherBrain_Phase3_Death_20_BlowUpEscapeDoor()  // 0xA9B32A
    {
        MotherBrain_ExplodeEscapeDoor();
        Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_21_KeepEarthquakeGoing);
        SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x00, field_1 = 0x06, field_2 = 0xb677 });
    }

    public static void MotherBrain_Phase3_Death_21_KeepEarthquakeGoing()  // 0xA9B33C
    {
        if (earthquake_timer == 0)
            --earthquake_timer;
    }

    public static void MotherBrain_GenerateEscapeDoorExploding()  // 0xA9B346
    {
        short v1;
        short v2;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v1 = (short)(E->mbn_var_E - 1);
        E->mbn_var_E = (ushort)v1;
        if (v1 < 0)
        {
            E->mbn_var_E = 4;
            v2 = (short)(E->mbn_var_F - 1);
            E->mbn_var_F = (ushort)v2;
            if (v2 < 0)
                E->mbn_var_F = 3;
            int v3 = (ushort)(4 * E->mbn_var_F) >> 1;
            *eproj_spawn_pt = new Point16U { x = g_word_A9B393[v3], y = g_word_A9B393[v3 + 1] };
            ushort v4 = 3;
            if (NextRandom() < 0x4000)
                v4 = 12;
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, v4);
            QueueSfx2_Max3(0x24);
        }
    }

    public static void MotherBrain_ExplodeEscapeDoor()  // 0xA9B3A3
    {
        ushort v0 = 0;
        ushort v1;
        do
        {
            v1 = v0;
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainExplodedEscapeDoor, v0);
            v0 = (ushort)(v1 + 1);
        }
        while ((ushort)(v1 + 1) < 8);
    }

    public static void MotherBrain_SamusCollDetect()  // 0xA9B3B6
    {
        sbyte v1;
        Enemy_MotherBrain* E0 = Get_MotherBrain(0);
        ushort R26 = E0->mbn_var_04;
        v1 = (sbyte)(R26 & 1);
        R26 >>= 1;
        if (v1 == 0 || (MotherBrain_SamusCollDetectPart(addr_word_A9B427, E0->@base.x_pos, E0->@base.y_pos) & 1) == 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0x40);
            v1 = (sbyte)(R26 & 1);
            R26 >>= 1;
            if (v1 == 0 || (MotherBrain_SamusCollDetectPart(0xB439, E->@base.x_pos, E->@base.y_pos) & 1) == 0)
            {
                v1 = (sbyte)(R26 & 1);
                R26 >>= 1;
                if (v1 != 0)
                    if ((MotherBrain_SamusCollDetectPart(0xB44B, E->mbn_var_25, E->mbn_var_26) & 1) == 0)
                        if ((MotherBrain_SamusCollDetectPart(0xB44B, E->mbn_var_28, E->mbn_var_29) & 1) == 0)
                            MotherBrain_SamusCollDetectPart(0xB44B, E->mbn_var_2B, E->mbn_var_2C);
            }
        }
    }

    public static byte MotherBrain_SamusCollDetectPart(ushort k, ushort r18, ushort r20)  // 0xA9B455
    {
        short v5;
        byte* p = RomPtr(0xA9, k);
        int n = Word(p);
        for (p += 2; n != 0; p += 8, n--)
        {
            ushort v3;
            ushort v4;
            ushort R24;
            if ((short)(samus_y_pos - r20) >= 0)
            {
                R24 = (ushort)(samus_y_pos - r20);
                v3 = Word(p + 6);
            }
            else
            {
                R24 = (ushort)(r20 - samus_y_pos);
                v3 = Word(p + 2);
            }
            if ((short)(samus_y_radius + abs16(v3) - R24) >= 0)
            {
                if ((short)(samus_x_pos - r18) >= 0)
                {
                    R24 = (ushort)(samus_x_pos - r18);
                    v4 = Word(p + 4);
                }
                else
                {
                    R24 = (ushort)(r18 - samus_x_pos);
                    v4 = Word(p);
                }
                v5 = (short)(samus_x_radius + abs16(v4) - R24);
                if (v5 >= 0)
                {
                    if (Sign16(v5 - 4))
                        v5 = 4;
                    extra_samus_x_displacement = (ushort)v5;
                    extra_samus_y_displacement = 4;
                    extra_samus_x_subdisplacement = 0;
                    extra_samus_y_subdisplacement = 0;
                    samus_invincibility_timer = 96;
                    samus_knockback_timer = 5;
                    knockback_x_dir = 1;
                    if (Sign16(samus_y_pos - 192))
                        samus_y_dir = 2;
                    if ((short)(Get_MotherBrain(0)->@base.x_pos + 24 - samus_x_pos) < 0)
                        MotherBrain_HurtSamus();
                    return 1;
                }
            }
        }
        return 0;
    }

    public static void MotherBrainsBody_Shot()  // 0xA9B503
    {
        CreateDudShot();
    }

    public static void MotherBrainsBrain_Shot()  // 0xA9B507
    {
        short v2;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_00 != 0)
        {
            MotherBrain_Phase23_ShotReaction();
            if (E->mbn_var_00 == 1)
                CreateDudShot();
            else
                NormalEnemyShotAiSkipDeathAnim_CurEnemy();
        }
        else
        {
            ushort v1 = (ushort)((byte)(projectile_type[collision_detection_index] >> 8) & 7);
            if (g_byte_A9B546[v1] != 0)
            {
                plm_room_arguments[39] += g_byte_A9B546[v1];
                QueueSfx2_Max6(0x6E);
                v2 = 13;
                Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
                ushort flash_timer = E1->@base.flash_timer;
                if (flash_timer != 0)
                    if ((flash_timer & 1) != 0)
                        v2 = 14;
                E1->@base.flash_timer = (ushort)v2;
                NormalEnemyShotAiSkipDeathAnim_CurEnemy();
            }
        }
    }

    public static void MotherBrain_Phase23_ShotReaction()  // 0xA9B562
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_00 == 4 && MotherBrain_DetermineShotReactionType() == 2)
            MotherBrain_Phase3_BeamShotReaction();
        else
        {
            if (MotherBrain_DetermineShotReactionType() == 1 || After(v1 = (short)(E->mbn_var_07 - 256), v1 < 0))
                v1 = 0;
            E->mbn_var_07 = (ushort)v1;
        }
    }

    public static ushort MotherBrain_DetermineShotReactionType()  // 0xA9B58E
    {
        return g_byte_A9B5A1[(byte)(projectile_type[collision_detection_index] >> 8) & 7];
    }

    public static void MotherBrain_Phase3_BeamShotReaction()  // 0xA9B5A9
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v1 = (short)(E->mbn_var_07 - 266);
        if (v1 < 0)
        {
            Get_MotherBrain(0x40)->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_SetupHyperBeamRecoil);
            v1 = 0;
            E->mbn_var_F = 0;
        }
        E->mbn_var_07 = (ushort)v1;
    }

    public static void MotherBrainsBrain_Touch()  // 0xA9B5C6
    {
        short v0;
        if (samus_movement_type == 3)
        {
            v0 = 13;
            EnemyData* v1 = gEnemyData(0);
            ushort flash_timer = v1[1].flash_timer;
            if (flash_timer != 0)
                if ((flash_timer & 1) != 0)
                    v0 = 14;
            v1[1].flash_timer = (ushort)v0;
        }
    }

    public static void MotherBrain_HurtSamus()  // 0xA9B5E1
    {
        Ridley_Func_98();
        samus_invincibility_timer = 96;
        samus_knockback_timer = 5;
        knockback_x_dir = (ushort)((short)(samus_x_pos - Get_MotherBrain(cur_enemy_index)->@base.x_pos) >= 0 ? 1 : 0);
    }

    public static void MotherBrain_Body_Phase2_Thinking()  // 0xA9B605
    {
        Enemy_MotherBrain* E = null;
        Enemy_MotherBrain* E1 = null;
        E = Get_MotherBrain(0);
        E1 = Get_MotherBrain(0x40);
        if (E1->@base.health == 0)
        {
            E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_0);
            MotherBomb_FiringRainbowBeam_0();
            return;
        }
        if (E->mbn_var_02 == 0)
        {
            if (!!Sign16(E1->@base.health - 4500))
                goto end_2;
            if (!(random_number >= 0x1000))
                goto end_1;
        LABEL_6:
            MotherBrain_HandleWalking();
            return;
        end_1:
            ;
        LABEL_7:
            E->mbn_var_A = Low(Fn.MotherBrain_Body_Phase2_TryAttack);
            return;
        end_2:
            ;
            if (random_number < 0x2000)
                goto LABEL_6;
            if (random_number >= 0xA000)
                goto LABEL_7;
            E->mbn_var_A = Low(Fn.MotherBomb_FiringDeathBeam);
        }
    }

    public static void MotherBrain_Body_Phase2_TryAttack()  // 0xA9B64B
    {
        short v0;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v0 = (short)(2 * E->mbn_var_18);
        if (v0 != 0)
        {
            if (v0 == 2)
                MotherBrain_Phase2_Attack_Cooldown();
            else
            {
                if (v0 != 4)
                {
                    Unreachable();
                    while (true)
                    { }
                }
                MotherBrain_Phase2_Attack_End();
            }
        }
        else
        {
            E->mbn_parameter_1 = 64;
            ++E->mbn_var_18;
            if (MotherBrain_Phase2_DecideAttackStrategy_DoubleRet() != 0)
                return;
            ushort v2 = addr_byte_A9B6DC;
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            if (abs16((ushort)(E1->@base.y_pos + 4 - samus_y_pos)) < 0x20)
                v2 = addr_byte_A9B6DF;
            ushort v4 = 0;
            byte* v5 = RomPtr(0xA9, v2);
            if ((byte)random_number >= *v5)
            {
                v4 = 2;
                if ((byte)random_number >= v5[1])
                {
                    v4 = 4;
                    if ((byte)random_number >= v5[2])
                        v4 = 6;
                }
            }
            ushort v6 = g_off_A9B6D4[v4 >> 1];
            if (v6 == addr_kMotherBrain_Ilist_9ECC)
            {
                if (Sign16(E1->mbn_var_05 - 1))
                {
                    E->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_DecideOnWalking);
                    MotherBrain_FiringBomb_DecideOnWalking();
                }
            }
            else if (v6 == addr_kMotherBrain_Ilist_9F34)
            {
                E->mbn_var_A = Low(Fn.MotherBomb_FiringLaser_PositionHead);
                MotherBomb_FiringLaser_PositionHead();
            }
            else
                MotherBrain_SetBrainInstrs(v6);
        }
    }

    public static byte MotherBrain_Phase2_DecideAttackStrategy_DoubleRet()  // 0xA9B6E2
    {
        if (g_word_A9B72C[samus_movement_type] != 0)
        {
            if (Sign16((byte)random_number - 128))
                return 0;
            else
            {
                Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
                if (Sign16(E1->mbn_var_05 - 1))
                {
                    Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_DecideOnWalking);
                    MotherBrain_FiringBomb_DecideOnWalking();
                    return 1;
                }
                return 0;
            }
        }
        else
        {
            if (Sign16((byte)random_number - 128))
            {
                Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBomb_FiringLaser_PositionHead);
                MotherBomb_FiringLaser_PositionHead();
            }
            else
                MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9D3D);
            return 1;
        }
    }

    public static void MotherBrain_Phase2_Attack_Cooldown()  // 0xA9B764
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_parameter_1-- == 1)
            ++E->mbn_var_18;
    }

    public static void MotherBrain_Phase2_Attack_End()  // 0xA9B773
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_18 = 0;
        E->mbn_var_A = Low(Fn.MotherBrain_Body_Phase2_Thinking);
    }

    public static void MotherBrain_FiringBomb_DecideOnWalking()  // 0xA9B781
    {
        if (random_number >= 0xFF80)
        {
            MotherBrain_FiringBomb_DecideOnCrouching();
            return;
        }
        ushort v0 = 64;
        if (random_number < 0x6000)
            v0 = 96;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((short)(v0 - E->@base.x_pos) >= 0 || After(E->mbn_var_F = v0, MotherBrain_MakeWalkBackwards(v0, 6) & 1) != 0)
            MotherBrain_FiringBomb_DecideOnCrouching();
        else
            E->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_WalkingBackwards);
    }

    public static void MotherBrain_FiringBomb_WalkingBackwards()  // 0xA9B7AC
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((MotherBrain_MakeWalkBackwards(E->mbn_var_F, 6) & 1) != 0)
            MotherBrain_FiringBomb_DecideOnCrouching();
    }

    public static void MotherBrain_FiringBomb_DecideOnCrouching()  // 0xA9B7B7
    {
        if (NextRandom() >= 0x8000)
        {
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_Crouch);
            MotherBrain_FiringBomb_Crouch();
        }
        else
            MotherBrain_B7CB();
    }

    public static void MotherBrain_FiringBomb_Crouch()  // 0xA9B7C6
    {
        if ((MotherBrain_MakeHerCrouch() & 1) != 0)
            MotherBrain_B7CB();
    }

    public static void MotherBrain_B7CB()  // 0xA9B7CB
    {
        ushort v0 = addr_kMotherBrain_Ilist_9ECC;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_1F != 0)
            v0 = addr_kMotherBrain_Ilist_9F00;
        MotherBrain_SetBrainInstrs(v0);
        E->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_Fired);
        E->mbn_var_F = 44;
    }

    public static void MotherBrain_FiringBomb_Fired()  // 0xA9B7E8
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
            if ((MotherBrain_MakeHerStandUp() & 1) != 0)
                MotherBrain_FiringBomb_Finish();
            else
            {
                E->mbn_var_A = Low(Fn.MotherBrain_FiringBomb_Standup);
                MotherBrain_FiringBomb_Standup();
            }
    }

    public static void MotherBrain_FiringBomb_Standup()  // 0xA9B7F8
    {
        if ((MotherBrain_MakeHerStandUp() & 1) != 0)
            MotherBrain_FiringBomb_Finish();
    }

    public static void MotherBrain_FiringBomb_Finish()  // 0xA9B7FD
    {
        ushort v0 = Low(Fn.MotherBrain_Body_Phase2_Thinking);
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_1F != 0)
            v0 = Low(Fn.MotherBrain_Phase2_MurderShitroid_1);
        E->mbn_var_A = v0;
    }

    public static void MotherBomb_FiringLaser_PositionHead()  // 0xA9B80E
    {
        short v0;
        v0 = 8;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        if ((short)(E1->@base.y_pos - samus_y_pos) < 0)
            v0 = 6;
        E1->mbn_var_32 = (ushort)v0;
        E1->mbn_var_33 = (ushort)v0;
        E1->mbn_var_34 = 512;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBomb_FiringLaser_PositionHeadSlowlyFire);
        E->mbn_var_F = 4;
    }

    public static void MotherBomb_FiringLaser_PositionHeadSlowlyFire()  // 0xA9B839
    {
        short v2;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            v2 = 256;
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            if ((E1->mbn_var_34 & 0x8000) != 0)
                v2 = -256;
            E1->mbn_var_34 = (ushort)v2;
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9F34);
            E->mbn_var_A = Low(Fn.MotherBomb_FiringLaser_FinishAttack);
            E->mbn_var_F = 16;
        }
    }

    public static void MotherBomb_FiringLaser_FinishAttack()  // 0xA9B863
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 4;
            E1->mbn_var_33 = 4;
            E->mbn_var_A = Low(Fn.MotherBrain_Body_Phase2_Thinking);
            MotherBrain_Body_Phase2_Thinking();
        }
    }

    public static void MotherBomb_FiringDeathBeam()
    {
        int v0 = Get_MotherBrain(0)->mbn_var_17;
        off_A9B887[v0]();
    }

    public static void MotherBomb_FiringDeathBeam_0()  // 0xA9B88F
    {
        if ((MotherBrain_MakeWalkBackwards(0x28, 8) & 1) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 8;
            E1->mbn_var_33 = 6;
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            ++E->mbn_var_17;
        }
    }

    public static void MotherBomb_FiringDeathBeam_1()  // 0xA9B8B2
    {
        if (Get_MotherBrain(0x40)->mbn_var_05 == 0)
        {
            MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_9A42);
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            ++E->mbn_var_17;
        }
    }

    public static void MotherBomb_FiringDeathBeam_2()  // 0xA9B8C8
    {
    }

    public static void MotherBomb_FiringDeathBeam_3()  // 0xA9B8C9
    {
        MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C87);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_32 = 2;
        E1->mbn_var_33 = 4;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_17 = 0;
        E->mbn_var_A = Low(Fn.MotherBrain_Body_Phase2_Thinking);
    }

    public static void MotherBomb_FiringRainbowBeam_0()  // 0xA9B8EB
    {
        MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C87);
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_34 = 64;
        E1->mbn_var_31 = 1;
        E1->mbn_var_32 = 2;
        E1->mbn_var_33 = 4;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_1_StartCharge);
        E->mbn_var_F = 256;
    }

    public static void MotherBomb_FiringRainbowBeam_1_StartCharge()  // 0xA9B91A
    {
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        if ((--E->mbb_var_F & 0x8000) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9F6C);
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_2_RetractNeck);
            MotherBomb_FiringRainbowBeam_2_RetractNeck();
        }
    }

    public static void MotherBomb_FiringRainbowBeam_2_RetractNeck()  // 0xA9B92B
    {
        if ((MotherBrain_WalkBackwardsSlowlyAndRetractHead(0x28) & 1) != 0)
        {
            Enemy_MotherBomb* E = Get_MotherBomb(0);
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_3_Wait);
            E->mbb_var_F = 256;
            MotherBomb_FiringRainbowBeam_3_Wait();
        }
    }

    public static void MotherBomb_FiringRainbowBeam_3_Wait()  // 0xA9B93F
    {
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        if ((--E->mbb_var_F & 0x8000) != 0)
        {
            QueueSfx2_Max6(0x71);
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_4_ExtendNeckDown);
            MotherBomb_FiringRainbowBeam_4_ExtendNeckDown();
        }
    }

    public static void MotherBomb_FiringRainbowBeam_4_ExtendNeckDown()  // 0xA9B951
    {
        cooldown_timer = 8;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_32 = 6;
        E1->mbn_var_33 = 6;
        E1->mbn_var_34 = 1280;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_5_StartFiring);
        E->mbn_var_F = 16;
        MotherBomb_FiringRainbowBeam_5_StartFiring();
    }

    public static void MotherBomb_FiringRainbowBeam_5_StartFiring()  // 0xA9B975
    {
        MotherBrain_AimBeamAndIncrWidth();
        if (power_bomb_flag == 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            if ((--E->mbn_var_F & 0x8000) != 0 && power_bomb_flag == 0)
            {
                cooldown_timer = 0;
                MotherBrain_BodyRainbowBeamPalAnimIndex0();
                MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C77);
                E->mbn_var_33 = 512;
                E->mbn_var_09 = SpawnMotherBrainRainbowBeamHdma();
                Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
                E1->mbn_var_34 = 64;
                E1->mbn_var_31 = 1;
                E1->mbn_var_32 = 2;
                E1->mbn_var_33 = 4;
                E->mbn_parameter_1 = 0;
                E->mbn_parameter_2 = 0;
                ushort v4 = 5;
                if ((short)(samus_health - 700) < 0)
                    v4 = 24;
                CallSomeSamusCode(v4);
                E->mbn_var_15 = 6;
                E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_6_MoveSamusToWall);
            }
        }
    }

    public static void MotherBomb_FiringRainbowBeam_6_MoveSamusToWall()  // 0xA9B9E5
    {
        MotherBrain_PlayRainbowBeamSfx();
        MotherBrain_HandleRainbowBeamPalette();
        MotherBrain_AimBeamAndIncrWidth();
        MotherBrain_HandleRainbowBeamExplosions();
        if ((MotherBrain_MoveSamusTowardsWallDueToBeam() & 1) != 0)
        {
            Enemy_MotherBomb* E = Get_MotherBomb(0);
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_7_DelayFrame);
            E->mbb_var_F = 0;
        }
    }

    public static void MotherBomb_FiringRainbowBeam_7_DelayFrame()  // 0xA9BA00
    {
        MotherBrain_PlayRainbowBeamSfx();
        MotherBrain_HandleRainbowBeamPalette();
        MotherBrain_AimBeamAndIncrWidth();
        MotherBrain_HandleRainbowBeamExplosions();
        MotherBrain_MoveSamusTowardsWallDueToBeam();
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        if ((--E->mbb_var_F & 0x8000) != 0)
        {
            earthquake_type = 8;
            earthquake_timer = 8;
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_8_StartDrainSamus);
        }
    }

    public static void MotherBomb_FiringRainbowBeam_8_StartDrainSamus()  // 0xA9BA27
    {
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_9_DrainingSamus);
        E->mbb_var_F = 299;
        earthquake_timer = 299;
        earthquake_type = 8;
        MotherBomb_FiringRainbowBeam_9_DrainingSamus();
    }

    public static void MotherBomb_FiringRainbowBeam_9_DrainingSamus()  // 0xA9BA3C
    {
        MotherBrain_PlayRainbowBeamSfx();
        MotherBrain_HandleRainbowBeamPalette();
        MotherBrain_AimBeamAndIncrWidth();
        MotherBrain_HandleRainbowBeamExplosions();
        Samus_DamageDueToRainbowBeam();
        Samus_DecrementAmmoDueToRainbowBeam();
        MotherBrain_MoveSamusTowardsMiddleOfWall();
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        if ((--E->mbb_var_F & 0x8000) != 0)
            E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_10_FinishFiringRainbow);
    }

    public static void MotherBomb_FiringRainbowBeam_10_FinishFiringRainbow()  // 0xA9BA5E
    {
        MotherBrain_PlayRainbowBeamSfx();
        MotherBrain_HandleRainbowBeamPalette();
        MotherBrain_AimBeam();
        MotherBrain_HandleRainbowBeamExplosions();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort v1 = (ushort)(E->mbn_var_33 - 384);
        E->mbn_var_33 = v1;
        if (Sign16(v1 - 512))
        {
            E->mbn_var_33 = 512;
            E->mbn_parameter_1 = 0xff00;
            E->mbn_parameter_2 = 0;
            hdma_object_channels_bitmask[E->mbn_var_09 >> 1] = 0;
            earthquake_timer = 0;
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C87);
            MotherBrain_SetupBrainNormalPal();
            MotherBrain_WriteDefaultPalette();
            QueueSfx1_Max6(2);
            E->mbn_var_16 = 0;
            CallSomeSamusCode(1);
            cooldown_timer = 8;
            E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_11_LetSamusFall);
        }
    }

    public static void MotherBomb_FiringRainbowBeam_11_LetSamusFall()  // 0xA9BAC4
    {
        SomeMotherBrainScripts(0);
        Get_MotherBomb(0)->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_12_WaitForSamusHitGround);
        MotherBomb_FiringRainbowBeam_12_WaitForSamusHitGround();
    }

    public static void MotherBomb_FiringRainbowBeam_12_WaitForSamusHitGround()  // 0xA9BAD1
    {
        if ((MotherBrain_MoveSamusForFallingAfterBeam() & 1) != 0)
            Get_MotherBomb(0)->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_13_LowerHead);
    }

    public static void MotherBomb_FiringRainbowBeam_13_LowerHead()  // 0xA9BADD
    {
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_34 = 64;
        E1->mbn_var_31 = 1;
        E1->mbn_var_32 = 2;
        E1->mbn_var_33 = 4;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_14_DecideNextAction);
        E->mbn_var_F = 128;
    }

    public static void MotherBomb_FiringRainbowBeam_14_DecideNextAction()  // 0xA9BB06
    {
        Enemy_MotherBomb* E = Get_MotherBomb(0);
        if ((--E->mbb_var_F & 0x8000) != 0)
            if (Sign16(samus_health - 400))
            {
                MotherBrain_MakeWalkForwards(0xA, (ushort)(E->@base.x_pos + 16));
                E->mbb_var_A = Low(Fn.MotherBrain_Phase2Cut_0);
            }
            else
                E->mbb_var_A = Low(Fn.MotherBomb_FiringRainbowBeam_0);
    }

    public static void MotherBrain_PlayRainbowBeamSfx()  // 0xA9BB2E
    {
        short mbn_var_15;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        mbn_var_15 = (short)E->mbn_var_15;
        if (mbn_var_15 >= 0)
        {
            E->mbn_var_15 = (ushort)(mbn_var_15 - 1);
            QueueSfx1_Max6(0x40);
            E->mbn_var_16 = 1;
        }
    }

    public static byte MotherBrain_WalkBackwardsSlowlyAndRetractHead(ushort a)  // 0xA9BB48
    {
        byte rv = MotherBrain_MakeWalkBackwards(a, 0xA);
        if (rv != 0)
            MotherBrain_RetractHead();
        return rv;
    }

    public static void MotherBrain_RetractHead()  // 0xA9BB51
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_34 = 80;
        E->mbn_var_31 = 1;
        E->mbn_var_32 = 8;
        E->mbn_var_33 = 6;
    }

    public static void MotherBrain_AimBeamAndIncrWidth()  // 0xA9BB6E
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v1 = (short)(E->mbn_var_33 + 384);
        if (!Sign16(E->mbn_var_33 - 2688))
            v1 = 3072;
        E->mbn_var_33 = (ushort)v1;
        MotherBrain_AimBeam();
    }

    public static void MotherBrain_AimBeam()  // 0xA9BB82
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        Get_MotherBrain(0)->mbn_var_31 = (byte)-(CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos - 16), (ushort)(samus_y_pos - E->@base.y_pos - 4)) + 0x80);
    }

    public static byte MotherBrain_MoveSamusTowardsWallDueToBeam()  // 0xA9BBB5
    {
        byte v0 = MotherBrain_MoveSamusHorizTowardsWall(0x1000);
        if (v0 == 0)
        {
            ushort v1 = Math_MultByCos(0x1000, Get_MotherBrain(0)->mbn_var_31);
            MotherBrain_MoveSamusVerticallyTowardsCeilingFloor(v1);
        }
        return v0;
    }

    public static void MotherBrain_MoveSamusTowardsMiddleOfWall()  // 0xA9BBCF
    {
        ushort v0 = 64;
        if ((short)(124 - samus_y_pos) < 0)
            v0 = 0xffc0;
        MotherBrain_MoveSamusVerticallyTowardsCeilingFloor(v0);
    }

    public static byte MotherBrain_MoveSamusForFallingAfterBeam()  // 0xA9BBE1
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        v1 = (short)(E->mbn_parameter_1 + 2);
        if (v1 >= 0)
            v1 = 0;
        E->mbn_parameter_1 = (ushort)v1;
        MotherBrain_MoveSamusHorizTowardsWall((ushort)v1);
        ushort v2 = (ushort)(E->mbn_parameter_2 + 24);
        E->mbn_parameter_2 = v2;
        return (byte)(MotherBrain_MoveSamusVerticallyTowardsCeilingFloor(v2) & 1);
    }

    public static byte MotherBrain_MoveSamusVerticallyTowardsCeilingFloor(ushort a)  // 0xA9BBFD
    {
        int carry = (byte)(samus_y_subpos >> 8) + (byte)a;
        Hi(ref samus_y_subpos) = (byte)carry;
        Hi(ref samus_prev_y_subpos) = (byte)carry;
        ushort v4 = (ushort)(samus_y_pos + (sbyte)(a >> 8) + (carry >> 8));
        ushort v6;
        if (Sign16(v4 - 48))
            v6 = 48;
        else
        {
            if (Sign16(v4 - 192))
            {
                samus_prev_y_pos = samus_y_pos = v4;
                return 0;
            }
            v6 = 192;
        }
        samus_prev_y_pos = samus_y_pos = v6;
        samus_y_subpos = 0;
        samus_prev_y_subpos = 0;
        return 1;
    }

    public static byte MotherBrain_MoveSamusHorizTowardsWall(ushort a)  // 0xA9BC3F
    {
        int carry = (byte)(samus_x_subpos >> 8) + (byte)a;
        Hi(ref samus_x_subpos) = (byte)carry;
        Hi(ref samus_prev_x_subpos) = (byte)carry;
        ushort v4 = (ushort)(samus_x_pos + (sbyte)(a >> 8) + (carry >> 8));
        if (Sign16(v4 - 235))
        {
            samus_x_pos = v4;
            samus_prev_x_pos = v4;
            return 0;
        }
        else
        {
            samus_x_pos = 235;
            samus_prev_x_pos = 235;
            samus_x_subpos = 0;
            samus_prev_x_subpos = 0;
            return 1;
        }
    }

    public static void MotherBrain_HandleRainbowBeamExplosions()  // 0xA9BC76
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_parameter_2 & 0x8000) != 0)
        {
            E->mbn_parameter_2 = 8;
            ++E->mbn_parameter_1;
            int v2 = E->mbn_parameter_1 & 7;
            *eproj_spawn_pt = new Point16U { x = (ushort)g_word_A9BCA6[v2], y = (ushort)g_word_A9BCB6[v2] };
            SpawnEprojWithRoomGfx(addr_kEproj_MotherBrainRainbowBeamExplosion, 0);
            QueueSfx2_Max6(0x24);
        }
    }

    public static void MotherBrain_BodyRainbowBeamPalAnimIndex0()  // 0xA9BCC6
    {
        Get_MotherBrain(0x40)->mbn_var_01 = 0;
    }

    public static void MotherBrain_WriteDefaultPalette()  // 0xA9BCCE
    {
        WriteColorsToPalette(0x82, 0xa9, addr_kMotherBrainsBrain_Palette + 2, 0xF);
        WriteColorsToPalette(0x122, 0xa9, addr_kMotherBrainsBrain_Palette + 2, 0xF);
        WriteColorsToPalette(0x162, 0xa9, addr_kMotherBrainPalette_0 + 2, 0xF);
    }

    public static void MotherBrain_WritePhase2DeathPalette()  // 0xA9BCF6
    {
        MotherBrain_WritePalette(MotherBrain_RainbowBeamPalettes[6]);
    }

    public static void MotherBrain_HandleRainbowBeamPalette()  // 0xA9BCFD
    {
        if ((Get_MotherBrain(0)->@base.frame_counter & 2) != 0)
        {
            ushort mbn_var_01 = Get_MotherBrain(0x40)->mbn_var_01;
            ushort v1;
            do
            {
                v1 = mbn_var_01;
                mbn_var_01 = MotherBrain_RainbowBeamPalettes[mbn_var_01 >> 1];
            }
            while (mbn_var_01 == 0);
            ushort v2 = (ushort)(v1 + 2);
            Get_MotherBrain(0x40)->mbn_var_01 = v2;
            MotherBrain_WritePalette(*(ushort*)((byte*)MotherBrain_RainbowBeamPalettes + v2 - 2));
        }
    }

    public static void MotherBrain_WritePalette(ushort j)  // 0xA9BD1D
    {
        WriteColorsToPalette(0x82, 0xad, j, 15);
        WriteColorsToPalette(0x122, 0xad, j, 15);
        WriteColorsToPalette(0x162, 0xad, (ushort)(j + 30), 15);
    }

    public static void MotherBrain_Phase2Cut_0()  // 0xA9BD45
    {
        ushort v0 = SuitDamageDivision(0x50);
        if ((short)(4 * v0 + 20 - samus_health) >= 0)
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_Phase2Cut_1);
        else if ((random_number & 0xFFF) < 0xFA0)
        {
            if ((Get_MotherBrain(0)->@base.frame_counter & 0x1F) == 0)
                MotherBrain_MaybeStandupOrLeanDown();
        }
        else
        {
            ushort v1;
            if ((short)(SuitDamageDivision(0xA0) + 20 - samus_health) >= 0 || After(v1 = addr_kMotherBrain_Ilist_9ECC, (random_number & 0xFFF) < 0xFF0))
                v1 = addr_kMotherBrain_Ilist_9D7F;
            MotherBrain_SetBrainInstrs(v1);
        }
    }

    public static void MotherBrain_Phase2Cut_1()  // 0xA9BD98
    {
        if ((MotherBrain_MakeHerStandUp() & 1) != 0)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2Cut_2);
            E->mbn_var_F = 16;
            MotherBrain_Phase2Cut_2();
        }
    }

    public static void MotherBrain_Phase2Cut_2()  // 0xA9BDA9
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9B7F);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2Cut_3);
            E->mbn_var_F = 256;
        }
    }

    public static void MotherBrain_Phase2Cut_3()  // 0xA9BDC1
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9F6C);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2Cut_4);
            MotherBrain_Phase2Cut_4();
        }
    }

    public static void MotherBrain_Phase2Cut_4()  // 0xA9BDD2
    {
        if (ProcessSpriteTilesTransfers(0xa9, addr_stru_A98FE5) != 0)
        {
            MotherBrain_RetractHead();
            MotherBrain_SpawnShitroidInCutscene();
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2Cut_5);
            E->mbn_var_F = 256;
        }
    }

    public static void MotherBrain_Phase2Cut_5()  // 0xA9BDED
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_BodyRainbowBeamPalAnimIndex0();
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C77);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 6;
            E1->mbn_var_33 = 6;
            E1->mbn_var_34 = 1280;
            QueueSfx2_Max6(0x71);
            E->mbn_var_A = Low(Fn.nullsub_364);
        }
    }

    public static void MotherBrain_SpawnShitroidInCutscene()  // 0xA9BE1B
    {
        Get_MotherBrain(0x40)->mbn_var_0A = SpawnEnemy(0xA9, addr_stru_A9BE28);
    }

    public static void MotherBrain_DrainedByShitroid_0()  // 0xA9BE38
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_00 = 3;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_32 = 8;
        E1->mbn_var_33 = 8;
        E1->mbn_var_34 = 1792;
        E->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_1);
        E->mbn_var_F = 48;
        MotherBrain_DrainedByShitroid_1();
    }

    public static void MotherBrain_DrainedByShitroid_1()  // 0xA9BE5D
    {
        MotherBrain_HandleRainbowBeamPalette();
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_2);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_08 = Low(Fn.MotherBrain_PainfulWalkForwards);
            E1->mbn_var_06 = 0;
            E1->mbn_var_07 = 2;
            E1->mbn_var_32 = 2;
            E1->mbn_var_33 = 4;
        }
    }

    public static void CallMotherBrainPainfulWalk(uint ea)
    {
        switch (ea)
        {
            case Fn.MotherBrain_PainfulWalkForwards: MotherBrain_PainfulWalkForwards(); return;
            case Fn.MotherBrain_PainfulWalkingForwards: MotherBrain_PainfulWalkingForwards(); return;
            case Fn.MotherBrain_PainfulWalkBackwards: MotherBrain_PainfulWalkBackwards(); return;
            case Fn.MotherBrain_PainfulWalkingBackwards: MotherBrain_PainfulWalkingBackwards(); return;
            default: Unreachable(); break;
        }
    }

    public static void MotherBrain_DrainedByShitroid_2()  // 0xA9BE96
    {
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        if (E1->mbn_var_00 == 0)
            E1->mbn_var_00 = 50;
        MotherBrain_HandleRainbowBeamPalette();
        CallMotherBrainPainfulWalk((uint)(E1->mbn_var_08 | 0xA90000));
        ushort v2 = (ushort)(2 * E1->mbn_var_06);
        E1->mbn_var_07 = g_byte_A9BEEE[v2];
        E1->mbn_var_34 = g_word_A9BEFE[v2 >> 1];
        if (E1->mbn_var_06 == 6)
        {
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_16 = 0;
            E1->mbn_var_10 = 0;
            MotherBrain_WritePhase2DeathPalette();
            QueueSfx1_Max6(2);
            E->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_3);
        }
    }

    public static void MotherBrain_DrainedByShitroid_3()  // 0xA9BF0E
    {
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        CallMotherBrainPainfulWalk((uint)(E1->mbn_var_08 | 0xA90000));
        if (Sign16(E1->mbn_var_06 - 8))
        {
        }
        else
        {
            E1->mbn_var_34 = 64;
            E1->mbn_var_32 = 8;
            E1->mbn_var_33 = 8;
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9C39);
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_4);
            MotherBrain_DrainedByShitroid_4();
        }
    }

    public static void MotherBrain_DrainedByShitroid_4()  // 0xA9BF41
    {
        if ((MotherBrain_MakeWalkBackwards(0x28, 0) & 1) != 0)
        {
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_5);
            Get_MotherBrain(0x40)->mbn_var_33 = 0;
            MotherBrain_DrainedByShitroid_5();
        }
    }

    public static void MotherBrain_DrainedByShitroid_5()  // 0xA9BF56
    {
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        if (*(uint*)&E1->mbn_var_32 == 0)
        {
            E1->mbn_var_12 = (ushort)(E1->mbn_var_33 | E1->mbn_var_32);
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            if (E->mbn_var_02 == 0)
            {
                MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_9A26);
                E->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_6);
                E->mbn_var_F = 64;
            }
        }
    }

    public static void MotherBrain_DrainedByShitroid_6()  // 0xA9BF7D
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_37 = 0;
            E->mbn_var_A = Low(Fn.MotherBrain_DrainedByShitroid_7);
            E->mbn_var_F = 16;
            MotherBrain_DrainedByShitroid_7();
        }
    }

    public static void MotherBrain_DrainedByShitroid_7()  // 0xA9BF95
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        bool v2 = (--E->mbn_var_F & 0x8000) != 0;
        ushort v3;
        if (v2 && After(E->mbn_var_F = 16, After(v3 = (ushort)(E->mbn_var_37 + 1), After(E->mbn_var_37 = v3, MotherBrain_FadeToGray_Drained((ushort)(v3 - 1)) & 1))) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->@base.health = 0x8ca0;
            E->mbn_var_1F = 1;
            E1->mbn_var_14 = 0;
            E->mbn_var_00 = 2;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_0);
        }
    }

    public static void MotherBrain_PainfulWalkForwards()  // 0xA9BFD0
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if ((MotherBrain_MakeWalkForwards(E->mbn_var_07, 0x48) & 1) != 0)
        {
            E->mbn_var_08 = Low(Fn.MotherBrain_PainfulWalkingForwards);
            MotherBrain_SetPainfulWalkingTimer();
        }
    }

    public static void MotherBrain_PainfulWalkingForwards()  // 0xA9BFE8
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        ushort v1 = (ushort)(E->mbn_var_09 - 1);
        E->mbn_var_09 = v1;
        if (v1 == 0)
        {
            ++E->mbn_var_06;
            E->mbn_var_08 = Low(Fn.MotherBrain_PainfulWalkBackwards);
        }
    }

    public static void MotherBrain_PainfulWalkBackwards()  // 0xA9C004
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if ((MotherBrain_MakeWalkBackwards(0x28, E->mbn_var_07) & 1) != 0)
        {
            E->mbn_var_08 = Low(Fn.MotherBrain_PainfulWalkingBackwards);
            MotherBrain_SetPainfulWalkingTimer();
        }
    }

    public static void MotherBrain_PainfulWalkingBackwards()  // 0xA9C01C
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        ushort v1 = (ushort)(E->mbn_var_09 - 1);
        E->mbn_var_09 = v1;
        if (v1 == 0)
        {
            ++E->mbn_var_06;
            E->mbn_var_08 = Low(Fn.MotherBrain_PainfulWalkForwards);
        }
    }

    public static void MotherBrain_SetPainfulWalkingTimer()  // 0xA9C038
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_09 = (byte)g_word_A9C049[E->mbn_var_06];
    }

    public static void MotherBrain_Phase2_Revive_0()  // 0xA9C059
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_1);
        E->mbn_var_F = 768;
    }

    public static void MotherBrain_Phase2_Revive_1()  // 0xA9C066
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_14 = 1;
            E1->mbn_var_12 = 1;
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_2);
            E->mbn_var_F = 224;
            MotherBrain_Phase2_Revive_2();
        }
    }

    public static void MotherBrain_Phase2_Revive_2()  // 0xA9C082
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_3);
        E->mbn_var_37 = 0;
        MotherBrain_Phase2_Revive_3();
    }

    public static void MotherBrain_Phase2_Revive_3()  // 0xA9C08F
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        bool v1 = (--E->mbn_var_F & 0x8000) != 0;
        ushort v2;
        if (v1 && After(E->mbn_var_F = 16, After(v2 = (ushort)(E->mbn_var_37 + 1), After(E->mbn_var_37 = v2, MotherBrain_FadeFromGray_Drained((ushort)(v2 - 1)) & 1))) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_4);
            Get_MotherBrain(0x40)->mbn_var_10 = 1;
            MotherBrain_SetupBrainNormalPal();
            MotherBrain_Phase2_Revive_4();
        }
    }

    public static void MotherBrain_Phase2_Revive_4()  // 0xA9C0BA
    {
        if ((MotherBrain_MakeHerStandUp() & 1) != 0)
        {
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_32 = 6;
            E1->mbn_var_33 = 6;
            E1->mbn_var_34 = 1280;
            E1->mbn_var_31 = 1;
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_5);
            E->mbn_var_F = 16;
            MotherBrain_Phase2_Revive_5();
        }
    }

    public static void MotherBrain_Phase2_Revive_5()  // 0xA9C0E4
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9BB3);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_6);
            E->mbn_var_F = 128;
            MotherBrain_Phase2_Revive_6();
        }
    }

    public static void MotherBrain_Phase2_Revive_6()  // 0xA9C0FB
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        bool v1 = (--E->mbn_var_F & 0x8000) != 0;
        if (v1 && (MotherBrain_MakeWalkForwards(4, 0x50) & 1) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_7);
            E->mbn_var_1F = 2;
            Get_MotherBrain(0x40)->mbn_var_11 = 1;
        }
    }

    public static void MotherBrain_Phase2_Revive_7()  // 0xA9C11E
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_13 = 0;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_31 = 1;
        E1->mbn_var_32 = 2;
        E1->mbn_var_33 = 4;
        E1->mbn_var_34 = 64;
        E->mbn_var_A = Low(Fn.MotherBrain_Phase2_Revive_8);
        MotherBrain_Phase2_Revive_8();
    }

    public static void MotherBrain_Phase2_Revive_8()  // 0xA9C147
    {
        if ((MotherBrain_MakeHerStandUp() & 1) != 0)
        {
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_Phase2_MurderShitroid_1);
            MotherBrain_MakeWalkForwards(0xA, 0x50);
            MotherBrain_Phase2_MurderShitroid_1();
        }
    }

    public static void MotherBrain_Phase2_MurderShitroid_1()  // 0xA9C15C
    {
        MotherBrain_MaybeStandupOrLeanDown();
        if ((random_number & 0x8000) != 0)
        {
            ushort v0 = addr_kMotherBrain_Ilist_9DBB;
            if (Get_MotherBrain(0x40)->mbn_var_0A != 0)
                v0 = addr_kMotherBrain_Ilist_9DB1;
            MotherBrain_SetBrainInstrs(v0);
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_MurderShitroid_2);
            E->mbn_var_F = 64;
        }
    }

    public static void MotherBrain_Phase2_MurderShitroid_2()  // 0xA9C182
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
            E->mbn_var_A = Low(Fn.MotherBrain_Phase2_MurderShitroid_1);
    }

    public static void MotherBrain_Phase2_PrepareForFinalShitroid()  // 0xA9C18E
    {
        MotherBrain_MakeHerStandUp();
        MotherBrain_MakeWalkBackwards(0x40, 4);
    }

    public static void MotherBrain_Phase2_ExecuteFinalkShitroid()  // 0xA9C19A
    {
        MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9DB1);
        Get_MotherBrain(0)->mbn_var_A = Low(Fn.nullsub_363);
    }

    public static void MotherBrain_MaybeStandupOrLeanDown()  // 0xA9C1A7
    {
        ushort mbn_var_02 = Get_MotherBrain(0)->mbn_var_02;
        if (mbn_var_02 != 0)
        {
            if (mbn_var_02 == 6 && (byte)random_number >= 0xC0)
                MotherBrain_MakeHerStandUp();
        }
        else if ((byte)random_number >= 0xC0)
            MotherBrain_MakeHerLeanDown();
    }

    public static void MotherBrain_Phase3_Recover_MakeDistance()  // 0xA9C1CF
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_00 = 4;
        E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Recover_SetupForFight);
        E->mbn_var_F = 32;
        MotherBrain_MakeWalkBackwards((ushort)(E->@base.x_pos - 14), 2);
    }

    public static void MotherBrain_Phase3_Recover_SetupForFight()  // 0xA9C1F0
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
        {
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Fighting_Main);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_Normal);
            E1->mbn_var_1A = Low(Fn.MotherBrain_Phase3_Walk_TryToInchForward);
            MotherBrain_Phase3_Fighting_Main();
        }
    }

    public static void MotherBrain_Phase3_Fighting_Main()  // 0xA9C209
    {
        if (Get_MotherBrain(0x40)->@base.health != 0)
        {
            MotherBrain_Phase3_NeckHandler();
            MotherBrain_Phase3_WalkHandler();
            Enemy_MotherBrain* E = Get_MotherBrain(0);
            if (E->mbn_var_02 == 0 && E->mbn_var_06 == 0 && (random_number & 0x8000) != 0)
            {
                ushort v1 = addr_kMotherBrain_Ilist_9F00;
                if ((byte)random_number >= 0x80)
                    v1 = addr_kMotherBrain_Ilist_9DBB;
                MotherBrain_SetBrainInstrs(v1);
                E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Fighting_Cooldown);
                E->mbn_var_F = 64;
            }
        }
        else
            Get_MotherBrain(0)->mbn_var_A = Low(Fn.MotherBrain_Phase3_Death_0);
    }

    public static void MotherBrain_Phase3_Fighting_Cooldown()  // 0xA9C24E
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((--E->mbn_var_F & 0x8000) != 0)
            E->mbn_var_A = Low(Fn.MotherBrain_Phase3_Fighting_Main);
    }

    public static void CallMotherBrainWallkFunc1A(uint ea)
    {
        switch (ea)
        {
            case Fn.MotherBrain_Phase3_Walk_TryToInchForward: MotherBrain_Phase3_Walk_TryToInchForward(); return;
            case Fn.MotherBrain_Phase3_Walk_RetreatQuickly: MotherBrain_Phase3_Walk_RetreatQuickly(); return;
            case Fn.MotherBrain_Phase3_Walk_RetreatSlowly: MotherBrain_Phase3_Walk_RetreatSlowly(); return;
            default: Unreachable(); break;
        }
    }

    public static void MotherBrain_Phase3_WalkHandler()  // 0xA9C25A
    {
        if (Get_MotherBrain(0)->mbn_var_02 == 0)
            CallMotherBrainWallkFunc1A((uint)(Get_MotherBrain(0x40)->mbn_var_1A | 0xA90000));
    }

    public static void MotherBrain_Phase3_Walk_TryToInchForward()  // 0xA9C26A
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort mbn_var_07 = E->mbn_var_07;
        if (mbn_var_07 != 0)
        {
            ushort v3 = (ushort)(mbn_var_07 + 32);
            E->mbn_var_07 = v3;
            if (v3 >= 0x100)
            {
                ushort v4 = (ushort)(E->@base.x_pos + 1);
                Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
                E1->mbn_var_1B = v4;
                if ((MotherBrain_MakeWalkForwards((ushort)((random_number & 2) + 4), E1->mbn_var_1B) & 1) != 0)
                    E->mbn_var_07 = 128;
            }
        }
        else
        {
            ushort v6 = (ushort)(E->@base.x_pos - 14);
            Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
            E1->mbn_var_1B = v6;
            E1->mbn_var_1A = Low(Fn.MotherBrain_Phase3_Walk_RetreatQuickly);
            MotherBrain_Phase3_Walk_RetreatQuickly();
        }
    }

    public static void MotherBrain_Phase3_Walk_RetreatQuickly()  // 0xA9C2B3
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if ((MotherBrain_MakeWalkBackwards(E->mbn_var_1B, 2) & 1) != 0)
        {
            E->mbn_var_1B = (ushort)(Get_MotherBrain(0)->@base.x_pos - 14);
            E->mbn_var_1A = Low(Fn.MotherBrain_Phase3_Walk_RetreatSlowly);
        }
    }

    public static void MotherBrain_Phase3_Walk_RetreatSlowly()  // 0xA9C2D2
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if ((MotherBrain_MakeWalkBackwards(E->mbn_var_1B, 4) & 1) != 0)
            MotherBrain_SetToTryToInchForward(0x40);
    }

    public static void MotherBrain_SetToTryToInchForward(ushort a)  // 0xA9C313
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_07 = a;
        Enemy_MotherBrain* E1 = Get_MotherBrain(0x40);
        E1->mbn_var_1A = Low(Fn.MotherBrain_Phase3_Walk_TryToInchForward);
        E1->mbn_var_1B = (ushort)(E->@base.x_pos + 1);
    }

    public static void CallMotherBrainNeckFunc(uint ea)
    {
        switch (ea)
        {
            case Fn.nullsub_369: return;
            case Fn.MotherBrain_Phase3_Neck_Normal: MotherBrain_Phase3_Neck_Normal(); return;
            case Fn.MotherBrain_Phase3_Neck_SetupRecoilRecovery: MotherBrain_Phase3_Neck_SetupRecoilRecovery(); return;
            case Fn.MotherBrain_Phase3_Neck_RecoilRecovery: MotherBrain_Phase3_Neck_RecoilRecovery(); return;
            case Fn.MotherBrain_Phase3_Neck_SetupHyperBeamRecoil: MotherBrain_Phase3_Neck_SetupHyperBeamRecoil(); return;
            case Fn.MotherBrain_Phase3_Neck_HyperBeamRecoil: MotherBrain_Phase3_Neck_HyperBeamRecoil(); return;
            default: Unreachable(); break;
        }
    }

    public static void MotherBrain_Phase3_NeckHandler()  // 0xA9C327
    {
        CallMotherBrainNeckFunc((uint)(Get_MotherBrain(0x40)->mbn_var_18 | 0xA90000));
    }

    public static void MotherBrain_Phase3_Neck_Normal()  // 0xA9C330
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_32 = 1;
        E->mbn_var_34 = 128;
        E->mbn_var_32 = 2;
        E->mbn_var_33 = 4;
        E->mbn_var_18 = addr_locret_A9C353;
    }

    public static void MotherBrain_Phase3_Neck_SetupRecoilRecovery()  // 0xA9C354
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_31 = 1;
        E->mbn_var_34 = 1280;
        E->mbn_var_32 = 6;
        E->mbn_var_33 = 6;
        E->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_RecoilRecovery);
        E->mbn_var_19 = 16;
        MotherBrain_Phase3_Neck_RecoilRecovery();
    }

    public static void MotherBrain_Phase3_Neck_RecoilRecovery()  // 0xA9C37B
    {
        short v1;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v1 = (short)(E->mbn_var_19 - 1);
        if (v1 < 0)
        {
            MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9DBB);
            E->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_Normal);
        }
        else
            E->mbn_var_19 = (ushort)v1;
    }

    public static void MotherBrain_Phase3_Neck_SetupHyperBeamRecoil()  // 0xA9C395
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->mbn_var_31 = 1;
        Get_MotherBrain(0)->mbn_var_06 = 1;
        MotherBrain_SetBrainInstrs(addr_kMotherBrain_Ilist_9BE7);
        E->mbn_var_00 = 50;
        E->mbn_var_34 = 2304;
        E->mbn_var_32 = 8;
        E->mbn_var_33 = 8;
        E->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_HyperBeamRecoil);
        E->mbn_var_19 = 11;
        MotherBrain_Phase3_Neck_HyperBeamRecoil();
    }

    public static void MotherBrain_Phase3_Neck_HyperBeamRecoil()  // 0xA9C3CD
    {
        short v2;
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        v2 = (short)(E->mbn_var_19 - 1);
        if (v2 < 0)
        {
            E->mbn_var_34 = 128;
            Get_MotherBrain(0)->mbn_var_06 = 0;
            E->mbn_var_18 = Low(Fn.MotherBrain_Phase3_Neck_SetupRecoilRecovery);
        }
        else
            E->mbn_var_19 = (ushort)v2;
    }

    public static void MoveEnemyWithVelocity()  // 0xA9C3EF
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        ushort ai_var_B = v0->ai_var_B;
        int carry = (byte)(v0->x_subpos >> 8) + (byte)ai_var_B;
        Hi(ref v0->x_subpos) = (byte)carry;
        v0->x_pos += (ushort)((sbyte)(ai_var_B >> 8) + (carry >> 8));
        ushort ai_var_C = v0->ai_var_C;
        carry = (byte)(v0->y_subpos >> 8) + (byte)ai_var_C;
        Hi(ref v0->y_subpos) = (byte)carry;
        v0->y_pos += (ushort)((sbyte)(ai_var_C >> 8) + (carry >> 8));
    }

    public static void MotherBrain_SetBodyInstrs(ushort a)  // 0xA9C42D
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->@base.current_instruction = a;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void MotherBrain_SetBrainUnusedInstrs(ushort a)  // 0xA9C43A
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        E->@base.current_instruction = a;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
    }

    public static void MotherBrain_SetBrainInstrs(ushort a)  // 0xA9C447
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_21 = a;
        E->mbn_var_20 = 1;
    }

    public static void Enemy_SetInstrList(ushort k, ushort a)  // 0xA9C453
    {
        EnemyData* v2 = gEnemyData(k);
        v2->current_instruction = a;
        v2->instruction_timer = 1;
        v2->timer = 0;
    }

    public static ushort ComputeSinMult(ushort a, ushort r18)  // 0xA9C460
    {
        return sub_A9C46C(r18, a);
    }

    public static ushort ComputeCosMult(ushort a, ushort r18)  // 0xA9C465
    {
        return sub_A9C46C((ushort)(r18 + 64), a);
    }

    public static ushort sub_A9C46C(ushort a, ushort j)  // 0xA9C46C
    {
        ushort v2 = (ushort)kSinCosTable8bit_Sext[(a & 0xff) + 64];
        WriteReg(M7A, v2);
        WriteReg(M7A, (byte)(v2 >> 8));
        WriteReg(M7B, j);
        return ReadRegWord(MPYM);
    }

    public static void Enemy_IncreaseYpos(ushort k, ushort a)  // 0xA9C4A9
    {
        EnemyData* v2 = gEnemyData(k);
        int carry = (byte)(v2->y_subpos >> 8) + (byte)a;
        Hi(ref v2->y_subpos) = (byte)carry;
        v2->y_pos += (ushort)((sbyte)(a >> 8) + (carry >> 8));
    }

    public static void Samus_DecrementAmmoDueToRainbowBeam()  // 0xA9C4C4
    {
        if ((random_enemy_counter & 3) == 0 && samus_missiles != 0)
        {
            ushort v0 = (ushort)(samus_missiles - g_word_A9C544);
            if (Sign16(samus_missiles - g_word_A9C544 - 1))
            {
                if (hud_item_index == 1)
                    hud_item_index = 0;
                v0 = 0;
                samus_auto_cancel_hud_item_index = 0;
            }
            samus_missiles = v0;
        }
        if ((random_enemy_counter & 3) == 0 && samus_super_missiles != 0)
        {
            ushort v1 = (ushort)(samus_super_missiles - g_word_A9C544);
            if (Sign16(samus_super_missiles - g_word_A9C544 - 1))
            {
                if (hud_item_index == 2)
                    hud_item_index = 0;
                v1 = 0;
                samus_auto_cancel_hud_item_index = 0;
            }
            samus_super_missiles = v1;
        }
        if (samus_power_bombs != 0)
        {
            ushort v2 = (ushort)(samus_power_bombs - g_word_A9C544);
            if (Sign16(samus_power_bombs - g_word_A9C544 - 1))
            {
                if (hud_item_index == 3)
                    hud_item_index = 0;
                v2 = 0;
                samus_auto_cancel_hud_item_index = 0;
            }
            samus_power_bombs = v2;
        }
    }

    public static void Samus_PlayGainingLosingHealthSfx()  // 0xA9C546
    {
        if (!Sign16(samus_health - 81) && (random_enemy_counter & 7) == 0)
            QueueSfx3_Max3(0x2D);
    }

    public static void Samus_DamageDueToShitroid()  // 0xA9C560
    {
        short v0;
        v0 = -4;
        if ((equipped_items & 1) != 0)
            v0 = -3;
        ushort v1 = (ushort)(samus_health + (equipped_items & 1) + v0);
        if (Sign16(v1 - 2))
            v1 = 1;
        samus_health = v1;
    }

    public static void Samus_DamageDueToRainbowBeam()  // 0xA9C57D
    {
        ushort v0 = (ushort)(samus_health + (equipped_items & 1) - 2);
        if (Sign16(v0 - 1))
            v0 = 0;
        samus_health = v0;
        Samus_PlayGainingLosingHealthSfx();
    }

    public static byte Samus_HealDueToShitroid()  // 0xA9C59F
    {
        if ((short)(samus_health + 1 - samus_max_health) < 0)
        {
            ++samus_health;
            Samus_PlayGainingLosingHealthSfx();
            return 1;
        }
        else
        {
            samus_health = samus_max_health;
            Samus_PlayGainingLosingHealthSfx();
            return 0;
        }
    }

    public static byte ProcessSpriteTilesTransfers(byte db, ushort k)  // 0xA9C5BE
    {
        VramWriteEntry* v7;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        ushort src = E->mbn_var_22;
        if (src == 0)
            src = k;
        ushort v4 = vram_write_queue_tail;
        byte* v5 = RomPtrWithBank(db, src);
        ushort v6 = Word(v5);
        if (v6 != 0)
        {
            v7 = gVramWriteEntry(vram_write_queue_tail);
            v7->size = v6;
            *(ushort*)((byte*)&v7->src.addr + 1) = Word(v5 + 3);
            v7->src.addr = Word(v5 + 2);
            v7->vram_dst = Word(v5 + 5);
            vram_write_queue_tail = (ushort)(v4 + 7);
            E->mbn_var_22 = (ushort)(src + 7);
            v6 = *(ushort*)RomPtrWithBank(db, E->mbn_var_22);
            if (v6 != 0)
                return 0;
        }
        E->mbn_var_22 = v6;
        return 1;
    }

    public static byte MotherBrain_MakeWalkForwards(ushort j, ushort a)  // 0xA9C601
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((short)(a - E->@base.x_pos) >= 0)
        {
            if (E->mbn_var_02 != 0)
                return 0;
            if (Sign16(E->@base.x_pos - 128))
            {
                MotherBrain_SetBodyInstrs(g_off_A9C61E[j >> 1]);
                return 0;
            }
        }
        return 1;
    }

    public static byte MotherBrain_MakeWalkBackwards(ushort a, ushort j)  // 0xA9C647
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if ((short)(a - E->@base.x_pos) < 0)
        {
            if (E->mbn_var_02 != 0)
                return 0;
            if (!Sign16(E->@base.x_pos - 48))
            {
                MotherBrain_SetBodyInstrs(g_off_A9C664[j >> 1]);
                return 0;
            }
        }
        return 1;
    }

    public static byte MotherBrain_MakeHerStandUp()  // 0xA9C670
    {
        ushort mbn_var_02 = Get_MotherBrain(0)->mbn_var_02;
        if (mbn_var_02 != 0)
        {
            ushort v1 = addr_kMotherBrain_Ilist_99C6;
            if (mbn_var_02 != 3)
            {
                if (mbn_var_02 != 6)
                    return 0;
                v1 = addr_kMotherBrain_Ilist_99E2;
            }
            MotherBrain_SetBodyInstrs(v1);
            return 0;
        }
        return 1;
    }

    public static byte MotherBrain_MakeHerCrouch()  // 0xA9C68E
    {
        ushort mbn_var_02 = Get_MotherBrain(0)->mbn_var_02;
        if (mbn_var_02 != 0)
        {
            if (mbn_var_02 == 3)
                return 1;
        }
        else
            MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_9A0A);
        return 0;
    }

    public static byte MotherBrain_MakeHerLeanDown()  // 0xA9C6A3
    {
        ushort mbn_var_02 = Get_MotherBrain(0)->mbn_var_02;
        if (mbn_var_02 != 0)
        {
            if (mbn_var_02 == 6)
                return 1;
        }
        else
            MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_99F2);
        return 0;
    }

    public static void MotherBrain_HandleWalking()  // 0xA9C6B8
    {
        Enemy_MotherBrain* E = null;
        ushort mbn_var_07 = 0;
        ushort v2 = 0;
        E = Get_MotherBrain(0);
        if (E->mbn_var_02 == 0)
        {
            mbn_var_07 = E->mbn_var_07;
            if (mbn_var_07 == 0)
                goto else_2;
            v2 = (ushort)(mbn_var_07 + 6);
            E->mbn_var_07 = v2;
            if (!(v2 >= 0x100))
                goto end_1;
        LABEL_4:
            E->mbn_var_07 = 128;
            if (Sign16(E->@base.x_pos - 128))
                MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_97A4);
            return;
        end_1:
            ;
            if (!Sign16(E->@base.x_pos - 48))
                return;
            goto end_2;
        else_2:
            ;
            E->mbn_var_07 = 1;
            if (!Sign16(E->@base.x_pos - 48))
            {
                MotherBrain_SetBodyInstrs(addr_kMotherBrain_Ilist_98C6);
                return;
            }
        end_2:
            ;
            if (Sign16((random_number & 0xFFF) - 4032))
                return;
            goto LABEL_4;
        }
    }

    public static void ShitroidInCutscene_Init()  // 0xA9C710
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_BlockPlasmaBeam;
        E->@base.palette_index = 3584;
        E->@base.current_instruction = addr_kShitroid_Ilist_CFA2;
        E->@base.instruction_timer = 1;
        E->sice_var_04 = 1;
        E->@base.timer = 0;
        E->sice_var_E = 10;
        E->@base.vram_tiles_index = 160;
        E->@base.x_pos = 320;
        E->@base.y_pos = 96;
        E->sice_var_B = 0;
        E->sice_var_C = 0;
        E->sice_var_09 = 0;
        E->sice_var_A = Low(Fn.ShitroidInCutscene_DashOntoScreen);
        E->sice_var_F = 248;
        E->sice_var_0F = Low(Fn.Shitroid_HandleCutscenePalette);
        WriteColorsToPalette(0x1E2, 0xa9, addr_kMotherBrainPalette_2 + 2, 0xF);
    }

    public static void CallShitroidCutsceneFuncA(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.nullsub_367: return;
            case Fn.ShitroidInCutscene_DashOntoScreen: ShitroidInCutscene_DashOntoScreen(k); return;
            case Fn.ShitroidInCutscene_CurveTowardsBrain: ShitroidInCutscene_CurveTowardsBrain(k); return;
            case Fn.ShitroidInCutscene_GetIntoFace: ShitroidInCutscene_GetIntoFace(k); return;
            case Fn.ShitroidInCutscene_LatchOntoBrain: ShitroidInCutscene_LatchOntoBrain(k); return;
            case Fn.ShitroidInCutscene_SetMotherBrainToStumbleBack: ShitroidInCutscene_SetMotherBrainToStumbleBack(k); return;
            case Fn.ShitroidInCutscene_ActivateRainbowBeam: ShitroidInCutscene_ActivateRainbowBeam(k); return;
            case Fn.ShitroidInCutscene_BrainTurnsToCorpse: ShitroidInCutscene_BrainTurnsToCorpse(k); return;
            case Fn.ShitroidInCutscene_StopDraining: ShitroidInCutscene_StopDraining(k); return;
            case Fn.ShitroidInCutscene_LetGoAndSpawnDust: ShitroidInCutscene_LetGoAndSpawnDust(k); return;
            case Fn.ShitroidInCutscene_MoveUpToCeiling: ShitroidInCutscene_MoveUpToCeiling(k); return;
            case Fn.ShitroidInCutscene_MoveToSamus: ShitroidInCutscene_MoveToSamus(k); return;
            case Fn.ShitroidInCutscene_LatchOntoSamus: ShitroidInCutscene_LatchOntoSamus(k); return;
            case Fn.ShitroidInCutscene_HealSamusToFullHealth: ShitroidInCutscene_HealSamusToFullHealth(k); return;
            case Fn.ShitroidInCutscene_IdleUntilToNoHealth: ShitroidInCutscene_IdleUntilToNoHealth(k); return;
            case Fn.ShitroidInCutscene_ReleaseSamus: ShitroidInCutscene_ReleaseSamus(k); return;
            case Fn.ShitroidInCutscene_StareDownMotherBrain: ShitroidInCutscene_StareDownMotherBrain(k); return;
            case Fn.ShitroidInCutscene_FlyOffScreen: ShitroidInCutscene_FlyOffScreen(k); return;
            case Fn.ShitroidInCutscene_MoveToFinalChargeStart: ShitroidInCutscene_MoveToFinalChargeStart(k); return;
            case Fn.ShitroidInCutscene_InitiateFinalCharge: ShitroidInCutscene_InitiateFinalCharge(k); return;
            case Fn.ShitroidInCutscene_FinalCharge: ShitroidInCutscene_FinalCharge(k); return;
            case Fn.ShitroidInCutscene_ShitroidFinalBelow: ShitroidInCutscene_ShitroidFinalBelow(k); return;
            case Fn.ShitroidInCutscene_PlaySamusTheme: ShitroidInCutscene_PlaySamusTheme(k); return;
            case Fn.ShitroidInCutscene_PrepareSamusHyperbeam: ShitroidInCutscene_PrepareSamusHyperbeam(k); return;
            case Fn.ShitroidInCutscene_DeathSequence: ShitroidInCutscene_DeathSequence(k); return;
            case Fn.ShitroidInCutscene_UnloadShitroid: ShitroidInCutscene_UnloadShitroid(k); return;
            case Fn.ShitroidInCutscene_LetSamusRainbowMore: ShitroidInCutscene_LetSamusRainbowMore(k); return;
            case Fn.ShitroidInCutscene_FinishCutscene: ShitroidInCutscene_FinishCutscene(k); return;
            default: Unreachable(); break;
        }
    }

    public static void CallShitroidCutsceneFunc0F(uint ea)
    {
        switch (ea)
        {
            case Fn.nullsub_368: return;
            case Fn.nullsub_338: return;
            case Fn.Shitroid_HandleCutscenePalette: Shitroid_HandleCutscenePalette(); return;
            case Fn.Shitroid_HandleCutscenePalette_LowHealth: Shitroid_HandleCutscenePalette_LowHealth(); return;
            default: Unreachable(); break;
        }
    }

    public static void ShitroidInCutscene_Main()  // 0xA9C779
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(cur_enemy_index);
        E->@base.shake_timer = 0;
        CallShitroidCutsceneFuncA((uint)(E->sice_var_A | 0xA90000), cur_enemy_index);
        MoveEnemyWithVelocity();
        ShitroidInCutscene_Flashing(cur_enemy_index);
        ShitroidInCutscene_HandleHealthBasedPalette(cur_enemy_index);
        ushort r18 = Get_ShitdroidInCutscene(cur_enemy_index)->sice_var_0F;
        CallShitroidCutsceneFunc0F((uint)(r18 | 0xA90000));
    }

    public static void ShitroidInCutscene_Flashing(ushort k)  // 0xA9C79C
    {
        short v1;
        v1 = 3584;
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        ushort sice_var_06 = E->sice_var_06;
        if (sice_var_06 != 0)
        {
            ushort v4 = (ushort)(sice_var_06 - 1);
            E->sice_var_06 = v4;
            if ((v4 & 2) != 0)
                v1 = 0;
        }
        E->@base.palette_index = (ushort)v1;
    }

    public static void ShitroidInCutscene_HandleCry()  // 0xA9C7B7
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(0);
        if (E->sice_var_14 != 0)
        {
            E->sice_var_14 = 0;
            QueueSfx2_Max6(0x72);
        }
    }

    public static void ShitroidInCutscene_DashOntoScreen(ushort k)  // 0xA9C7CC
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            E->sice_var_0A = 0xd800;
            E->sice_var_0B = 2560;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_CurveTowardsBrain);
            E->sice_var_F = 10;
            ShitroidInCutscene_CurveTowardsBrain(k);
        }
    }

    public static void ShitroidInCutscene_CurveTowardsBrain(ushort k)  // 0xA9C7EC
    {
        ShitroidInCutscene_UpdateSpeedAndAngle(k, 0xfe80, 0xb000, 2560);
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            E->sice_var_A = Low(Fn.ShitroidInCutscene_GetIntoFace);
            E->sice_var_F = 9;
        }
    }

    public static void ShitroidInCutscene_GetIntoFace(ushort k)  // 0xA9C811
    {
        bool v3;
        ShitroidInCutscene_UpdateSpeedAndAngle(k, 0xfa00, 0x8200, 3584);
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(0x40);
        Rect16U rect = new Rect16U { x = E->@base.x_pos, y = E->@base.y_pos, w = 4, h = 4 };
        if (Shitroid_Func_2(k, rect) == 0 || After((nint)(E = Get_ShitroidInCutscene(k)), After(v3 = (short)(E->sice_var_F - 1) < 0, After(--E->sice_var_F, v3))))
        {
            Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_LatchOntoBrain);
            SomeMotherBrainScripts(1);
        }
    }

    public static void ShitroidInCutscene_LatchOntoBrain(ushort k)  // 0xA9C851
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(0x40);
        Rect16U rect = new Rect16U { x = E->@base.x_pos, y = (ushort)(E->@base.y_pos - 24), w = 8, h = 8 };
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
            Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_SetMotherBrainToStumbleBack);
    }

    public static void ShitroidInCutscene_SetMotherBrainToStumbleBack(ushort k)  // 0xA9C879
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(0);
        MotherBrain_MakeWalkBackwards((ushort)(E->@base.x_pos - 1), 2);
        Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_ActivateRainbowBeam);
        ShitroidInCutscene_ActivateRainbowBeam(k);
    }

    public static void ShitroidInCutscene_ActivateRainbowBeam(ushort k)  // 0xA9C889
    {
        Enemy_ShitroidInCutscene* E1 = Get_ShitdroidInCutscene(0x40);
        if ((Shitroid_AccelerateTowardsPoint(k, 0x200, E1->@base.x_pos, (ushort)(E1->@base.y_pos - 24)) & 1) != 0)
        {
            Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
            E->sice_var_B = 0;
            E->sice_var_C = 0;
            E->@base.x_pos = E1->@base.x_pos;
            E->@base.y_pos = (ushort)(E1->@base.y_pos - 24);
            Enemy_SetInstrList(k, addr_kShitroid_Ilist_CFB8);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_BrainTurnsToCorpse);
            E->sice_var_E = 1;
            Enemy_ShitroidInCutscene* E0 = Get_ShitdroidInCutscene(0);
            E0->sice_var_A = Low(Fn.MotherBrain_DrainedByShitroid_0);
            QueueSfx1_Max6(0x40);
            E0->sice_var_16 = 1;
        }
    }

    public static void ShitroidInCutscene_BrainTurnsToCorpse(ushort k)  // 0xA9C8E2
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        Enemy_ShitroidInCutscene* E1 = Get_ShitdroidInCutscene(0x40);
        int v2 = (E->@base.frame_counter & 6) >> 1;
        E->@base.x_pos = (ushort)(E1->@base.x_pos + g_word_A993BB[v2]);
        E->@base.y_pos = (ushort)(E1->@base.y_pos + g_word_A993C3[v2] - 24);
        if (Get_ShitdroidInCutscene(0)->sice_var_1F != 0)
        {
            E->sice_var_A = Low(Fn.ShitroidInCutscene_StopDraining);
            E->sice_var_F = 64;
        }
    }

    public static void ShitroidInCutscene_StopDraining(ushort k)  // 0xA9C915
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        Enemy_ShitroidInCutscene* E1 = Get_ShitroidInCutscene(0x40);
        E->@base.x_pos = E1->@base.x_pos;
        E->@base.y_pos = (ushort)(E1->@base.y_pos - 24);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            Enemy_SetInstrList(k, addr_kShitroid_Ilist_CFA2);
            E->sice_var_E = 10;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_LetGoAndSpawnDust);
            E->sice_var_F = 32;
            E->sice_var_B = 0;
            E->sice_var_C = 0;
        }
    }

    public static void ShitroidInCutscene_LetGoAndSpawnDust(ushort k)  // 0xA9C94B
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            ShitroidInCutscene_SpawnThreeDustClouds();
            E->sice_var_A = addr_loc_A9C959;
        }
        ShitroidInCutscene_MoveUpToCeiling(k);
    }

    public static void ShitroidInCutscene_MoveUpToCeiling(ushort k)  // 0xA9C959
    {
        Rect16U rect = new Rect16U { x = Get_ShitdroidInCutscene(0x40)->@base.x_pos, y = 0, w = 4, h = 4 };
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
        {
            SomeMotherBrainScripts(4);
            Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_MoveToSamus);
            E->sice_var_0E = addr_stru_A9CA24;
        }
    }

    public static void ShitroidInCutscene_SpawnOneDustCloudAt(ushort xd, ushort yd)  // 0xA9C9AA
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(0x40);
        *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + xd), y = (ushort)(E->@base.y_pos + yd) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 9);
    }

    public static void ShitroidInCutscene_SpawnThreeDustClouds()  // 0xA9C98C
    {
        ShitroidInCutscene_SpawnOneDustCloudAt(0xfff0, 0xfff8);
        ShitroidInCutscene_SpawnOneDustCloudAt(0, 0xfff0);
        ShitroidInCutscene_SpawnOneDustCloudAt(16, 0xfff8);
    }

    public static void CallShitroidMoveFunc(uint ea, ushort k, ushort j, ushort r18, ushort r20)
    {
        switch (ea)
        {
            case Fn.Shitroid_GraduallyAccelerateTowards0x8: Shitroid_GraduallyAccelerateTowards0x8(k, j, r18, r20); return;
            case Fn.Shitroid_GraduallyAccelerateTowards0x10: Shitroid_GraduallyAccelerateTowards0x10(k, j, r18, r20); return;
            default: Unreachable(); break;
        }
    }

    public static void ShitroidInCutscene_MoveToSamus(ushort k)  // 0xA9C9C3
    {
        short v4;
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        E->sice_var_04 = 0;
        E->sice_var_09 = 1;
        if ((random_number & 0xFFF) >= 0xFA0)
            QueueSfx2_Max6(0x52);
        ushort sice_var_0E = E->sice_var_0E;
        ushort* v3 = (ushort*)RomPtr(0xA9, sice_var_0E);
        Rect16U rect = new Rect16U { x = v3[0], y = v3[1], w = 4, h = 4 };
        CallShitroidMoveFunc((uint)(v3[3] | 0xA90000), k, v3[2], rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
        {
            v4 = (short)*((ushort*)RomPtr(0xA9, sice_var_0E) + 4);
            if (v4 < 0)
                E->sice_var_A = (ushort)v4;
            else
                E->sice_var_0E += 8;
        }
    }

    public static void ShitroidInCutscene_LatchOntoSamus(ushort k)  // 0xA9CA66
    {
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0, samus_x_pos, (ushort)(samus_y_pos - 20));
    }

    public static void ShitroidInCutscene_HealSamusToFullHealth(ushort k)  // 0xA9CA7A
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        E->sice_var_04 = 0;
        ShitroidInCutscene_HandleCry();
        int v2 = (E->@base.frame_counter & 6) >> 1;
        E->@base.x_pos = (ushort)(samus_x_pos + g_word_A993BB[v2]);
        E->@base.y_pos = (ushort)(samus_y_pos + g_word_A993C3[v2] - 20);
        if ((Samus_HealDueToShitroid() & 1) == 0)
        {
            samus_reserve_health = samus_max_reserve_health;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_IdleUntilToNoHealth);
            E->sice_var_0F = Low(Fn.nullsub_368);
        }
    }

    public static void ShitroidInCutscene_IdleUntilToNoHealth(ushort k)  // 0xA9CABD
    {
        ShitroidInCutscene_HandleCry();
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        ushort sice_var_06 = E->sice_var_06;
        if (sice_var_06 != 0)
        {
            int v3 = (sice_var_06 & 6) >> 1;
            E->@base.x_pos = (ushort)(samus_x_pos + 2 * g_word_A993BB[v3]);
            E->@base.y_pos = (ushort)(samus_y_pos + 2 * g_word_A993C3[v3] - 20);
        }
        if (E->@base.health == 0)
        {
            E->@base.health = 320;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_ReleaseSamus);
            E->sice_var_E = 10;
            E->sice_var_D = 0;
            E->sice_var_0F = Low(Fn.Shitroid_HandleCutscenePalette_LowHealth);
            E->sice_var_04 = 1;
            E->sice_var_09 = 0;
        }
    }

    public static void ShitroidInCutscene_ReleaseSamus(ushort k)  // 0xA9CB13
    {
        QueueSfx2_Max6(0x72);
        Get_ShitdroidInCutscene(0x40)->sice_var_0B = 1;
        Get_ShitdroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_StareDownMotherBrain);
        Get_ShitdroidInCutscene(0)->sice_var_A = Low(Fn.MotherBrain_Phase2_PrepareForFinalShitroid);
        ShitroidInCutscene_StareDownMotherBrain(k);
    }

    public static void ShitroidInCutscene_StareDownMotherBrain(ushort k)  // 0xA9CB2D
    {
        Rect16U rect = new Rect16U { x = (ushort)(samus_x_pos - 4), y = 96, w = 4, h = 4 };
        Shitroid_GraduallyAccelerateTowards0x10(k, 0, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
            Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_FlyOffScreen);
    }

    public static void ShitroidInCutscene_FlyOffScreen(ushort k)  // 0xA9CB56
    {
        Rect16U rect = new Rect16U { x = 272, y = 64, w = 4, h = 4 };
        Shitroid_GraduallyAccelerateTowards0x10(k, 0, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
            Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_MoveToFinalChargeStart);
    }

    public static void ShitroidInCutscene_MoveToFinalChargeStart(ushort k)  // 0xA9CB7B
    {
        Rect16U rect = new Rect16U { x = 305, y = 160, w = 4, h = 4 };
        Shitroid_GraduallyAccelerateTowards0x10(k, 0, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
        {
            Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
            E->@base.health = 79;
            Get_ShitdroidInCutscene(0x40)->sice_var_0B = 0;
            Get_ShitdroidInCutscene(0)->sice_var_A = Low(Fn.MotherBrain_Phase2_ExecuteFinalkShitroid);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_InitiateFinalCharge);
        }
    }

    public static void ShitroidInCutscene_InitiateFinalCharge(ushort k)  // 0xA9CBB3
    {
        Rect16U rect = new Rect16U { x = 290, y = 128, w = 4, h = 4 };
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0xA, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
            Get_ShitroidInCutscene(k)->sice_var_A = Low(Fn.ShitroidInCutscene_FinalCharge);
    }

    public static void ShitroidInCutscene_FinalCharge(ushort k)  // 0xA9CBD8
    {
        Enemy_ShitroidInCutscene* E1 = Get_ShitdroidInCutscene(0x40);
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0xC, E1->@base.x_pos, (ushort)(E1->@base.y_pos - 32));
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if (E->@base.health == 0)
        {
            E->sice_var_0F = Low(Fn.nullsub_338);
            E->@base.vram_tiles_index = 4256;
            QueueSfx3_Max6(0x19);
            TurnOffLightsForShitroidDeath();
            Enemy_SetInstrList(k, addr_kShitroid_Ilist_CFCE);
            E->sice_var_B = 0;
            E->sice_var_C = 0;
            Get_ShitdroidInCutscene(0)->sice_var_A = addr_locret_A9C18D;
            QueueMusic_Delayed8(0);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_ShitroidFinalBelow);
            E->sice_var_F = 16;
            E->sice_var_10 = E->@base.x_pos;
            E->sice_var_11 = E->@base.y_pos;
            ShitroidInCutscene_ShitroidFinalBelow(k);
        }
    }

    public static void ShitroidInCutscene_ShitroidFinalBelow(ushort k)  // 0xA9CC3E
    {
        ShitroidInCutscene_Shake(k);
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            E->@base.x_pos = E->sice_var_10;
            E->@base.y_pos = E->sice_var_11;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_PlaySamusTheme);
            E->sice_var_F = 56;
            ShitroidInCutscene_PlaySamusTheme(k);
        }
    }

    public static void ShitroidInCutscene_PlaySamusTheme(ushort k)  // 0xA9CC60
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            QueueMusic_Delayed8(0xFF48);
            QueueMusic_Delayed8(5);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_PrepareSamusHyperbeam);
            E->sice_var_F = 12;
            ShitroidInCutscene_PrepareSamusHyperbeam(k);
        }
    }

    public static void ShitroidInCutscene_PrepareSamusHyperbeam(ushort k)  // 0xA9CC7F
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            CallSomeSamusCode(0x19);
            Get_ShitdroidInCutscene(0x40)->sice_var_16 = Low(Fn.SamusRainbowPaletteFunc_ActivateWhenEnemyLow);
            E->sice_var_A = Low(Fn.ShitroidInCutscene_DeathSequence);
        }
    }

    public static void ShitroidInCutscene_DeathSequence(ushort k)  // 0xA9CC99
    {
        HandleSamusRainbowPaletteAnimation(k);
        ShitroidInCutscene_AccelerateDownwards(k);
        if ((ShitroidInCutscene_FadeShitroidToBlack(k) & 1) != 0)
        {
            Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
            E->@base.properties |= kEnemyProps_Invisible;
            E->sice_var_A = Low(Fn.ShitroidInCutscene_UnloadShitroid);
            E->sice_var_F = 128;
        }
        else
        {
            ShitroidInCutscene_HandleShitroidDeathExplosions(k);
            ShitroidInCutscene_HandleEnemyBlinking(k);
        }
    }

    public static void ShitroidInCutscene_UnloadShitroid(ushort k)  // 0xA9CCC0
    {
        HandleSamusRainbowPaletteAnimation(k);
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        bool v2 = (--E->sice_var_F & 0x8000) != 0;
        if (v2 && ProcessSpriteTilesTransfers(0xa9, addr_stru_A98FC7) != 0)
        {
            E->sice_var_A = Low(Fn.ShitroidInCutscene_LetSamusRainbowMore);
            E->sice_var_F = 176;
            ShitroidInCutscene_LetSamusRainbowMore(k);
        }
    }

    public static void ShitroidInCutscene_LetSamusRainbowMore(ushort k)  // 0xA9CCDE
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if ((--E->sice_var_F & 0x8000) != 0)
        {
            E->sice_var_A = Low(Fn.ShitroidInCutscene_FinishCutscene);
            Get_ShitdroidInCutscene(0)->sice_var_37 = 0;
            ShitroidInCutscene_FinishCutscene(k);
        }
    }

    public static void ShitroidInCutscene_FinishCutscene(ushort k)  // 0xA9CCF0
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(0);
        ushort v2 = (ushort)(E->sice_var_37 + 1);
        E->sice_var_37 = v2;
        if ((MotherBrain_Phase3_TurnLightsBackOn((ushort)(v2 - 1)) & 1) != 0)
        {
            E->sice_var_A = Low(Fn.MotherBrain_Phase3_Recover_MakeDistance);
            CallSomeSamusCode(0x17);
            SomeMotherBrainScripts(3);
            Get_ShitdroidInCutscene(k)->@base.properties |= kEnemyProps_Deleted;
            Get_ShitdroidInCutscene(0x40)->sice_var_0A = 0;
        }
    }

    public static void CallSamusRainbowPaletteFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.SamusRainbowPaletteFunc_ActivateWhenEnemyLow: SamusRainbowPaletteFunc_ActivateWhenEnemyLow(k); return;
            case Fn.SamusRainbowPaletteFunc_GraduallySlowDown: SamusRainbowPaletteFunc_GraduallySlowDown(); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleSamusRainbowPaletteAnimation(ushort k)  // 0xA9CD27
    {
        ushort r18 = Get_ShitdroidInCutscene(0x40)->sice_var_16;
        CallSamusRainbowPaletteFunc((uint)(r18 | 0xA90000), k);
    }

    public static void SamusRainbowPaletteFunc_ActivateWhenEnemyLow(ushort k)  // 0xA9CD30
    {
        if ((short)(Get_ShitdroidInCutscene(k)->@base.y_pos + 16 - samus_y_pos) >= 0)
        {
            CallSomeSamusCode(0x16);
            Get_ShitdroidInCutscene(0x40)->sice_var_16 = Low(Fn.SamusRainbowPaletteFunc_GraduallySlowDown);
        }
    }

    public static void SamusRainbowPaletteFunc_GraduallySlowDown()  // 0xA9CD4B
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(0x40);
        ushort sice_var_1D = E->sice_var_1D;
        E->sice_var_1D = (ushort)(sice_var_1D + 768);
        if (sice_var_1D >= 0xFD00)
        {
            ushort v2 = (ushort)(special_samus_palette_frame + 1);
            if (!Sign16(special_samus_palette_frame - 9))
                v2 = 10;
            special_samus_palette_frame = v2;
        }
    }

    public static byte ShitroidInCutscene_FadeShitroidToBlack(ushort k)  // 0xA9CD69
    {
        short v2;
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if (Sign16(E->@base.y_pos - 128))
            return 0;
        v2 = (short)(E->sice_var_0C - 1);
        if (v2 >= 0)
        {
            E->sice_var_0C = (ushort)v2;
            return 0;
        }
        E->sice_var_0C = 8;
        ushort v4 = (ushort)(E->sice_var_0D + 1);
        if (!Sign16(E->sice_var_0D - 6))
            return 1;
        E->sice_var_0D = v4;
        WriteColorsToPalette(0x1E2, 0xad, kShitroid_FadingToBlack[v4], 0xE);
        return 0;
    }

    public static void ShitroidInCutscene_HandleShitroidDeathExplosions(ushort k)  // 0xA9CDB1
    {
        short v2;
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        v2 = (short)(E->sice_var_08 - 1);
        if (v2 < 0)
        {
            E->sice_var_08 = 4;
            ushort v3 = (ushort)(E->sice_var_07 + 1);
            if (!Sign16(E->sice_var_07 - 9))
                v3 = 0;
            E->sice_var_07 = v3;
            int v4 = (ushort)(4 * v3) >> 1;
            *eproj_spawn_pt = new Point16U { x = (ushort)(E->@base.x_pos + g_word_A9CDFC[v4]), y = (ushort)(E->@base.y_pos + g_word_A9CDFC[v4 + 1]) };
            SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 3);
            QueueSfx3_Max3(0x13);
        }
        else
            E->sice_var_08 = (ushort)v2;
    }

    public static void ShitroidInCutscene_HandleEnemyBlinking(ushort k)  // 0xA9CE24
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        if ((E->@base.frame_counter & 1) != 0)
            E->@base.properties &= 0xfeff;
        else
            E->@base.properties |= kEnemyProps_Invisible;
    }

    public static void ShitroidInCutscene_AccelerateDownwards(ushort k)  // 0xA9CE40
    {
        short v2;
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(k);
        v2 = (short)(abs16(E->sice_var_B) - 32);
        if (v2 < 0)
            v2 = 0;
        E->sice_var_B = (ushort)(Sign16(E->sice_var_B) ? -v2 : v2);
        E->sice_var_C += 2;
    }

    public static void ShitroidInCutscene_HandleHealthBasedPalette(ushort k)  // 0xA9CE69
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        if (E->sice_var_09 != 0)
        {
            ushort health = E->@base.health;
            if (Sign16(health - 2560))
            {
                ushort v3 = 2;
                if (Sign16(health - 2240))
                {
                    v3 = 4;
                    if (Sign16(health - 1920))
                    {
                        v3 = 6;
                        if (Sign16(health - 1600))
                        {
                            v3 = 8;
                            if (Sign16(health - 1280))
                            {
                                v3 = 10;
                                if (Sign16(health - 960))
                                {
                                    v3 = 12;
                                    if (Sign16(health - 640))
                                        v3 = 14;
                                }
                            }
                        }
                    }
                }
                ushort v5 = v3;
                ushort v4 = kShitroid_HealthBasedPalettes_Shell[v3 >> 1];
                WriteColorsToPalette(0x1E2, 0xad, v4, 4);
                WriteColorsToPalette(0x1F4, 0xad, (ushort)(v4 + 8), 5);
                WriteColorsToPalette(0x1EA, 0xad, kShitroid_HealthBasedPalettes_Innards[v5 >> 1], 5);
            }
        }
    }

    public static void ShitroidInCutscene_Shake(ushort k)  // 0xA9CEDB
    {
        Enemy_ShitroidInCutscene* E = Get_ShitdroidInCutscene(k);
        --E->sice_var_C;
        int v2 = (E->@base.frame_counter & 6) >> 1;
        E->@base.x_pos = (ushort)(E->sice_var_10 + g_word_A993BB[v2]);
        E->@base.y_pos = (ushort)(E->sice_var_11 + g_word_A993C3[v2]);
    }

    public static void ShitroidInCutscene_Touch()  // 0xA9CF03
    {
        Enemy_ShitroidInCutscene* E = Get_ShitroidInCutscene(cur_enemy_index);
        if (E->sice_var_A == Low(Fn.ShitroidInCutscene_LatchOntoSamus))
            if ((Shitroid_AccelerateTowardsPoint(cur_enemy_index, 0x10, samus_x_pos, (ushort)(samus_y_pos - 20)) & 1) != 0)
            {
                E->sice_var_B = 0;
                E->sice_var_C = 0;
                E->sice_var_A = Low(Fn.ShitroidInCutscene_HealSamusToFullHealth);
            }
    }

    public static void ShitroidInCutscene_UpdateSpeedAndAngle(ushort k, ushort r18, ushort r20, ushort r22)  // 0xA9CF31
    {
        Enemy_ShitroidInCutscene* E = null;
        ushort v3 = 0;
        ushort v2 = 0;
        ushort v4 = 0;
        E = Get_ShitdroidInCutscene(k);
        if (r22 != E->sice_var_0B)
            if ((short)(r22 - E->sice_var_0B) >= 0)
            {
                v3 = (ushort)(E->sice_var_0B + 32);
                if (!Sign16(v3 - r22))
                    v3 = r22;
                E->sice_var_0B = v3;
            }
            else
            {
                v2 = (ushort)(E->sice_var_0B - 32);
                if (Sign16(v2 - r22))
                    v2 = r22;
                E->sice_var_0B = v2;
            }
        if ((r18 & 0x8000) == 0)
            goto else_2;
        v4 = (ushort)(E->sice_var_0A + r18);
        if (!Sign16(v4 - r20))
            goto end_1;
        LABEL_13:
        v4 = r20;
        end_1:
        ;
        goto end_2;
        else_2:
        ;
        v4 = (ushort)(E->sice_var_0A + r18);
        if (!Sign16(v4 - r20))
            goto LABEL_13;
        end_2:
        ;
        E->sice_var_0A = v4;
        r18 = (byte)(v4 >> 8);
        E->sice_var_B = Math_MultBySin(E->sice_var_0B, r18);
        E->sice_var_C = Math_MultByCos(E->sice_var_0B, r18);
    }

    public static ushort* Shitroid_Instr_1(ushort k, ushort* jp)  // 0xA9CFB4
    {
        return (ushort*)(nuint)(addr_kShitroid_Ilist_CFA2);
    }

    public static ushort* Shitroid_Instr_2(ushort k, ushort* jp)  // 0xA9CFCA
    {
        return (ushort*)(nuint)(addr_kShitroid_Ilist_CFB8);
    }

    public static void MotherBrain_Pal_ProcessInvincibility()  // 0xA9CFD4
    {
        if (Get_MotherBrain(0)->mbn_var_00 == 4)
        {
            ushort flash_timer = Get_MotherBrain(0x40)->@base.flash_timer;
            if (flash_timer >> 1 != 0)
                if ((flash_timer & 1) == 0)
                    for (int i = 28; i >= 0; i -= 2)
                    {
                        int v2 = i >> 1;
                        ushort v3 = palette_buffer[v2 + 129];
                        palette_buffer[v2 + 145] = v3;
                        palette_buffer[v2 + 177] = v3;
                        palette_buffer[v2 + 65] = v3;
                    }
        }
    }

    public static void MotherBrain_Pal_BeginScreenFlash()  // 0xA9CFFD
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_0E = addr_stru_A9D046;
        E->mbn_var_0F = 1;
    }

    public static void MotherBrain_Pal_EndScreenFlash()  // 0xA9D00C
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        E->mbn_var_0E = 0;
        E->mbn_var_0F = 0;
        MotherBrain_Pal_WriteRoomPal(addr_word_A9D082);
    }

    public static void MotherBrain_Pal_HandleRoomPal()  // 0xA9D01C
    {
        ushort j = HandleMotherBrainInstructionList((ushort)(Addr16(enemy_ram7800) + 28));
        if (j != 0)
            MotherBrain_Pal_WriteRoomPal(j);
    }

    public static void MotherBrain_Pal_WriteRoomPal(ushort j)  // 0xA9D025
    {
        WriteColorsToPalette(0x68, 0xa9, j, 12);
        WriteColorsToPalette(0xA6, 0xa9, (ushort)(j + 24), 12);
        WriteColorsToPalette(0xE6, 0xa9, (ushort)(j + 24), 12);
    }

    public static ushort HandleMotherBrainInstructionList(ushort a)  // 0xA9D192
    {
        MotherBrainInstrExecState* st = null;
        ushort v2 = 0;
        ushort* v3 = null;
        st = (MotherBrainInstrExecState*)&g_ram[a];
        if ((st->ip & 0x8000) == 0)
            return 0;
        v2 = st->ip;
        v3 = (ushort*)RomPtr(0xA9, v2);
        if (Sign16(v3[0]))
            goto LABEL_8;
        if (st->timer != v3[0])
        {
            st->timer++;
            return v3[1];
        }
        v2 += 4;
        again_1:
        ;
        v3 = (ushort*)RomPtr(0xA9, v2);
        if (!Sign16(v3[0]))
            goto end_1;
        LABEL_8:
        v2 = CallMotherBrainInstr((uint)(v3[0] | 0xA90000), (ushort)(v2 + 2));
        ;
        goto again_1;
        end_1:
        ;
        if (v3[0] == 0)
        {
            st->ip = 0;
            st->timer = 0;
            return 0;
        }
        else
        {
            st->timer = 1;
            st->ip = v2;
            return v3[1];
        }
    }

    public static void MotherBrain_HandlePalette()  // 0xA9D1E4
    {
        Enemy_MotherBrain* E = Get_MotherBrain(0x40);
        if (E->mbn_var_10 != 0)
            MotherBrain_HandleBrainPal();
        if (E->mbn_var_11 != 0)
            MotherBrain_HealthBasedPaletteHandling();
    }

    public static void MotherBrain_SetupBrainNormalPal()  // 0xA9D1F8
    {
        Get_MotherBrain(0)->mbn_var_E = 10;
    }

    public static void MotherBrain_SetupBrainPalForLaser()  // 0xA9D1FF
    {
        Get_MotherBrain(0)->mbn_var_E = 514;
    }

    public static void MotherBrain_HandleBrainPal()  // 0xA9D206
    {
        sbyte mbn_var_D_high;
        sbyte mbn_var_D;
        Enemy_MotherBrain* E = Get_MotherBrain(0);
        if (E->mbn_var_00 != 1)
        {
            mbn_var_D_high = (sbyte)(byte)(E->mbn_var_D >> 8);
            if (mbn_var_D_high != 0)
                Hi(ref E->mbn_var_D) = (byte)(mbn_var_D_high - 1);
            else
            {
                ushort r18 = g_off_A9D260[(byte)(E->mbn_var_E >> 8) >> 1];
                Hi(ref E->mbn_var_D) = (byte)E->mbn_var_E;
                mbn_var_D = (sbyte)E->mbn_var_D;
                if (mbn_var_D != 0 || Get_MotherBrain(0x40)->mbn_var_A == Low(Fn.MotherBrainsBrain_SetupBrainAndNeckToDraw))
                {
                    byte v4 = (byte)(mbn_var_D + 1 & 7);
                    Lo(ref E->mbn_var_D) = v4;
                    ushort v5 = 290;
                    if (E->mbn_var_0D != 512)
                        v5 = 482;
                    WriteColorsToPalette(v5, 0xa9, (ushort)(r18 + 8 * v4), 3);
                }
            }
        }
    }

    public static void WriteColorsToPalette(ushort k, byte db, ushort j, ushort a)  // 0xA9D2E4
    {
        int n = a;
        do
        {
            palette_buffer[k >> 1] = *(ushort*)RomPtrWithBank(db, j);
            k += 2;
            j += 2;
        }
        while (--n != 0);
    }

    public static void WriteColorsToTargetPalette(byte db, ushort k, ushort j, ushort a)  // 0xA9D2F6
    {
        int n = a;
        do
        {
            target_palettes[k >> 1] = *(ushort*)RomPtrWithBank(db, j);
            k += 2;
            j += 2;
        }
        while (--n != 0);
    }

    public static void DeadTorizo_Init()  // 0xA9D308
    {
        for (int i = 4094; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 0;
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        E->dto_var_A = Low(Fn.DeadTorizo_WaitForSamusColl);
        E->@base.properties |= 0xA000;
        E->@base.current_instruction = addr_kDeadTorizo_Ilist_D6DC;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        E->@base.palette_index = 512;
        E->dto_var_B = 0;
        E->dto_var_C = 8;
        E->dto_var_04 = 0;
        E->dto_var_02 = 15;
        E->dto_var_03 = 0;
        InitializeEnemyCorpseRotting(0, addr_stru_A9DD58);
    }

    public static void CallDeadTorizoFuncA(uint ea)
    {
        switch (ea)
        {
            case Fn.DeadTorizo_WaitForSamusColl: DeadTorizo_WaitForSamusColl(cur_enemy_index); return;
            case Fn.DeadTorizo_Rotting: DeadTorizo_Rotting(); return;
            case Fn.DeadTorizo_PreRotDelay: DeadTorizo_PreRotDelay(); return;
            case Fn.nullsub_361: return;
            default: Unreachable(); break;
        }
    }

    public static void DeadTorizo_Main()  // 0xA9D368
    {
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        if ((E->@base.properties & kEnemyProps_Tangible) == 0 && (DeadTorizo_Func_0() & 1) != 0)
        {
            E->@base.properties |= kEnemyProps_Tangible;
            E->dto_var_A = Low(Fn.DeadTorizo_Rotting);
        }
        mov24(Ptr(ref enemy_gfx_drawn_hook), 0xA9D39A);
        CallDeadTorizoFuncA((uint)(E->dto_var_A | 0xA90000));
        DeadTorizo_Func_1();
    }

    public static void DeadTorizo_MainGfxHook()  // 0xA9D39A
    {
        MotherBrain_AddSpritemapToOam(addr_kDeadTorizo_Sprmap_D761, 296, 187, 0);
    }

    public static void DeadTorizo_WaitForSamusColl(ushort k)  // 0xA9D3AD
    {
        if (k == enemy_index_colliding_dirs[0] || k == enemy_index_colliding_dirs[1] || k == enemy_index_colliding_dirs[2] || k == enemy_index_colliding_dirs[3])
            Get_DeadTorizo(0)->dto_var_A = Low(Fn.DeadTorizo_PreRotDelay);
    }

    public static void DeadTorizo_PreRotDelay()  // 0xA9D3C8
    {
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        ushort v1 = (ushort)(E->dto_var_04 + 1);
        E->dto_var_04 = v1;
        if (v1 >= 0x10)
        {
            E->@base.properties |= kEnemyProps_Tangible;
            E->dto_var_A = Low(Fn.DeadTorizo_Rotting);
            DeadTorizo_Rotting();
        }
    }

    public static void DeadTorizo_Rotting()  // 0xA9D3E6
    {
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        ushort v1 = (ushort)(E->dto_var_03 + 1);
        E->dto_var_03 = v1;
        if (v1 >= 0xF)
        {
            E->dto_var_03 = 0;
            ushort dto_var_02 = E->dto_var_02;
            if (dto_var_02 != 0)
            {
                DeadTorizo_CopyLineOfSandHeapTileData(dto_var_02);
                --E->dto_var_02;
            }
        }
        ++E->dto_var_C;
        MoveEnemyWithVelocity();
        if ((ProcessCorpseRotting(0) & 1) == 0)
            E->dto_var_A = Low(Fn.nullsub_361);
    }

    public static void DeadTorizo_Powerbomb()  // 0xA9D42A
    {
        if ((Get_DeadTorizo(0)->@base.properties & kEnemyProps_Tangible) == 0)
            DeadTorizo_Shot();
    }

    public static void DeadTorizo_Shot()  // 0xA9D433
    {
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        E->@base.properties |= kEnemyProps_Tangible;
        E->dto_var_A = Low(Fn.DeadTorizo_Rotting);
    }

    public static byte DeadTorizo_Func_0()  // 0xA9D443
    {
        short v5;
        ushort v3;
        ushort v4;
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        ushort r18 = E->@base.x_pos;
        ushort r20 = E->@base.y_pos;
        byte* p = RomPtr(0xA9, addr_kDeadTorizo_Hitbox_D77C);
        int R22 = Word(p);
        ushort R24;
        for (p += 2; R22 != 0; p += 8, R22--)
        {
            if ((short)(samus_y_pos - r20) >= 0)
            {
                R24 = (ushort)(samus_y_pos - r20);
                v3 = Word(p + 6);
            }
            else
            {
                R24 = (ushort)(r20 - samus_y_pos);
                v3 = Word(p + 2);
            }
            if ((short)(samus_y_radius + abs16(v3) - R24) >= 0)
            {
                if ((short)(samus_x_pos - r18) >= 0)
                {
                    R24 = (ushort)(samus_x_pos - r18);
                    v4 = Word(p + 4);
                }
                else
                {
                    R24 = (ushort)(r18 - samus_x_pos);
                    v4 = Word(p);
                }
                v5 = (short)(samus_x_radius + abs16(v4) - R24);
                if (v5 >= 0)
                {
                    if (Sign16(v5 - 4))
                        v5 = 4;
                    extra_samus_x_displacement = (ushort)v5;
                    extra_samus_y_displacement = 4;
                    extra_samus_x_subdisplacement = 0;
                    extra_samus_y_subdisplacement = 0;
                    return 1;
                }
            }
        }
        return 0;
    }

    public static void DeadTorizo_Func_1()  // 0xA9D4CF
    {
        VramWriteEntry* v5;
        VramWriteEntry* v10;
        Enemy_DeadTorizo* E = Get_DeadTorizo(0);
        ushort v1 = (ushort)(E->dto_var_00 + 1);
        E->dto_var_00 = v1;
        ushort v3 = vram_write_queue_tail;
        if ((v1 & 1) != 0)
        {
            ushort v8 = 0;
            ushort v9 = g_word_A9D583[0];
            do
            {
                v10 = gVramWriteEntry(v3);
                v10->size = v9;
                int v11 = v8 >> 1;
                *(ushort*)((byte*)&v10->src.addr + 1) = g_word_A9D583[v11 + 1];
                v10->src.addr = g_word_A9D583[v11 + 2];
                v10->vram_dst = g_word_A9D583[v11 + 3];
                v3 += 7;
                v8 += 8;
                v9 = g_word_A9D583[v8 >> 1];
            }
            while (v9 != 0);
        }
        else
        {
            ushort v2 = 0;
            ushort v4 = g_word_A9D549[0];
            do
            {
                v5 = gVramWriteEntry(v3);
                v5->size = v4;
                int v6 = v2 >> 1;
                *(ushort*)((byte*)&v5->src.addr + 1) = g_word_A9D549[v6 + 1];
                v5->src.addr = g_word_A9D549[v6 + 2];
                v5->vram_dst = g_word_A9D549[v6 + 3];
                v3 += 7;
                v2 += 8;
                v4 = g_word_A9D549[v2 >> 1];
            }
            while (v4 != 0);
        }
        Get_DeadEnemy(0)->dey_var_22 = 0;
        vram_write_queue_tail = v3;
    }

    public static void DeadTorizo_CorpseRottingFinished()  // 0xA9D5BD
    {
        *eproj_spawn_pt = new Point16U { x = (ushort)((random_number & 0x1F) + 272), y = 188 };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0xA);
        if ((random_enemy_counter & 7) == 0)
            QueueSfx2_Max6(0x10);
    }

    public static void DeadTorizo_CopyLineOfSandHeapTileData(ushort a)  // 0xA9D5EA
    {
        ushort v1 = g_word_A9D67C[a];
        int v2 = g_word_A9D69C[a] >> 1;
        *(ushort*)(Ptr(ref g_byte_7E9500) + v1) = kDeadTorizo_TileData[v2];
        *(ushort*)(Ptr(ref g_byte_7E9510) + v1) = kDeadTorizo_TileData[v2 + 8];
        *(ushort*)(Ptr(ref g_byte_7E9520) + v1) = kDeadTorizo_TileData[v2 + 16];
        *(ushort*)(Ptr(ref g_byte_7E9530) + v1) = kDeadTorizo_TileData[v2 + 24];
        *(ushort*)(Ptr(ref g_byte_7E9540) + v1) = kDeadTorizo_TileData[v2 + 32];
        *(ushort*)(Ptr(ref g_byte_7E9550) + v1) = kDeadTorizo_TileData[v2 + 40];
        *(ushort*)(Ptr(ref g_byte_7E9560) + v1) = kDeadTorizo_TileData[v2 + 48];
        *(ushort*)(Ptr(ref g_byte_7E9570) + v1) = kDeadTorizo_TileData[v2 + 56];
        *(ushort*)(Ptr(ref g_byte_7E9580) + v1) = kDeadTorizo_TileData[v2 + 64];
        *(ushort*)(Ptr(ref g_byte_7E9590) + v1) = kDeadTorizo_TileData[v2 + 72];
        *(ushort*)(Ptr(ref g_byte_7E95A0) + v1) = kDeadTorizo_TileData[v2 + 80];
        *(ushort*)(Ptr(ref g_byte_7E95B0) + v1) = kDeadTorizo_TileData[v2 + 88];
        *(ushort*)(Ptr(ref g_byte_7E95C0) + v1) = kDeadTorizo_TileData[v2 + 96];
        *(ushort*)(Ptr(ref g_byte_7E95D0) + v1) = kDeadTorizo_TileData[v2 + 104];
        *(ushort*)(Ptr(ref g_byte_7E95E0) + v1) = kDeadTorizo_TileData[v2 + 112];
        *(ushort*)(Ptr(ref g_byte_7E95F0) + v1) = kDeadTorizo_TileData[v2 + 120];
        *(ushort*)(Ptr(ref g_byte_7E9600) + v1) = kDeadTorizo_TileData[v2 + 128];
        *(ushort*)(Ptr(ref g_byte_7E9610) + v1) = kDeadTorizo_TileData[v2 + 136];
    }

    public static void DeadSidehopper_Init()  // 0xA9D7B6
    {
        ushort dsr_parameter_1 = Get_DeadSidehopper(cur_enemy_index)->dsr_parameter_1;
        if (dsr_parameter_1 != 0)
        {
            if (dsr_parameter_1 != 2)
                Unreachable();
            DeadSidehopper_Init_1();
        }
        else
            DeadSidehopper_Init_0();
    }

    public static void DeadSidehopper_Init_0()  // 0xA9D7C4
    {
        Enemy_DeadSidehopper* E = Get_DeadSidehopper(cur_enemy_index);
        E->@base.properties = (ushort)(E->@base.properties & 0x77FF | kEnemyProps_ProcessedOffscreen);
        if ((Get_DeadSidehopper(0)->@base.properties & kEnemyProps_Invisible) != 0)
            E->@base.properties |= kEnemyProps_Deleted;
        E->dsr_var_08 = 0;
        E->dsr_var_0A = 96;
        E->dsr_var_0B = 256;
        E->@base.x_pos = 488;
        E->@base.y_pos = 184;
        E->dsr_var_A = Low(Fn.DeadSidehopper_Alive_WaitForActivate);
        E->@base.palette_index = 512;
        E->@base.y_height = 21;
        Enemy_SetInstrList(cur_enemy_index, addr_kDeadMonsters_Ilist_ECE3);
        InitializeEnemyCorpseRotting(cur_enemy_index, addr_stru_A9DD68);
    }

    public static void DeadSidehopper_Init_1()  // 0xA9D825
    {
        Enemy_DeadSidehopper* E = Get_DeadSidehopper(cur_enemy_index);
        E->dsr_var_08 = 0xffff;
        E->dsr_var_A = Low(Fn.DeadSidehopper_WaitForSamusColl);
        E->@base.palette_index = 3584;
        Enemy_SetInstrList(cur_enemy_index, addr_kDeadMonsters_Ilist_ECEF);
        InitializeEnemyCorpseRotting(cur_enemy_index, addr_stru_A9DD78);
    }

    public static void DeadZoomer_Init()  // 0xA9D849
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->palette_index = 3584;
        v1->ai_var_A = Low(Fn.DeadZoomer_WaitForSamusColl);
        int v2 = v1->parameter_1 >> 1;
        Enemy_SetInstrList(cur_enemy_index, g_off_A9D86A[v2]);
        InitializeEnemyCorpseRotting(cur_enemy_index, g_off_A9D870[v2]);
    }

    public static void DeadRipper_Init()  // 0xA9D876
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->palette_index = 3584;
        v1->ai_var_A = Low(Fn.DeadRipper_WaitForSamusColl);
        int v2 = v1->parameter_1 >> 1;
        Enemy_SetInstrList(cur_enemy_index, g_off_A9D897[v2]);
        InitializeEnemyCorpseRotting(cur_enemy_index, g_off_A9D89B[v2]);
    }

    public static void DeadSkree_Init()  // 0xA9D89F
    {
        EnemyData* v1 = gEnemyData(cur_enemy_index);
        v1->palette_index = 3584;
        v1->ai_var_A = Low(Fn.DeadSkree_WaitForSamusColl);
        int v2 = v1->parameter_1 >> 1;
        Enemy_SetInstrList(cur_enemy_index, g_off_A9D8C0[v2]);
        InitializeEnemyCorpseRotting(cur_enemy_index, g_off_A9D8C6[v2]);
    }

    public static void DeadSidehopper_Powerbomb()  // 0xA9D8CC
    {
        if (Get_DeadSidehopper(cur_enemy_index)->dsr_var_08 >= 8)
            DeadSidehopper_Shot();
        else
            DeadSidehopper_Main();
    }

    public static void CallDeadSidehopperFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.DeadSidehopper_Activated: DeadSidehopper_Activated(k); return;
            case Fn.DeadSidehopper_Alive_WaitForActivate: DeadSidehopper_Alive_WaitForActivate(k); return;
            case Fn.DeadSidehopper_WaitForSamusColl: DeadSidehopper_WaitForSamusColl(k); return;
            case Fn.DeadZoomer_WaitForSamusColl: DeadZoomer_WaitForSamusColl(k); return;
            case Fn.DeadSkree_WaitForSamusColl: DeadSkree_WaitForSamusColl(k); return;
            case Fn.DeadRipper_WaitForSamusColl: DeadRipper_WaitForSamusColl(k); return;
            case Fn.DeadSidehopper_PreRotDelay: DeadSidehopper_PreRotDelay(k); return;
            case Fn.DeadZoomer_PreRotDelay: DeadZoomer_PreRotDelay(k); return;
            case Fn.DeadSkree_PreRotDelay: DeadSkree_PreRotDelay(k); return;
            case Fn.DeadRipper_PreRotDelay: DeadRipper_PreRotDelay(k); return;
            case Fn.DeadSidehopper_Rotting: DeadSidehopper_Rotting(k); return;
            case Fn.DeadZoomer_Rotting: DeadZoomer_Rotting(k); return;
            case Fn.DeadSkree_Rotting: DeadSkree_Rotting(k); return;
            case Fn.DeadRipper_Rotting: DeadRipper_Rotting(k); return;
            case Fn.DeadMonsters_Func_1: DeadMonsters_Func_1(k); return;
            case Fn.DeadMonsters_Func_2: DeadMonsters_Func_2(k); return;
            case Fn.DeadMonsters_Func_5: DeadMonsters_Func_5(k); return;
            case Fn.nullsub_362: return;
            case Fn.nullsub_268: return;
            default: Unreachable(); break;
        }
    }

    public static void DeadSidehopper_Main()  // 0xA9D8DB
    {
        Enemy_DeadSidehopper* E = Get_DeadSidehopper(cur_enemy_index);
        CallDeadSidehopperFunc((uint)(E->dsr_var_A | 0xA90000), cur_enemy_index);
    }

    public static void DeadSidehopper_Alive_WaitForActivate(ushort k)  // 0xA9D8E2
    {
        if (Sign16(layer1_x_pos - 513))
        {
            Get_DeadSidehopper(k)->dsr_var_A = Low(Fn.DeadSidehopper_Activated);
            DeadSidehopper_Activated(k);
        }
    }

    public static void DeadSidehopper_Activated(ushort k)  // 0xA9D8F1
    {
        if ((DeadMonsters_Func_3(k) & 1) != 0)
        {
            Enemy_DeadSidehopper* E = Get_DeadSidehopper(k);
            E->dsr_var_06 = (ushort)(E->dsr_var_06 + 1 & 3);
            Enemy_SetInstrList(k, addr_kDeadMonsters_Ilist_ECAC);
            E->dsr_var_A = Low(Fn.nullsub_362);
        }
    }

    public static void DeadMonsters_Func_1(ushort k)  // 0xA9D910
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        E->dms_var_A = Low(Fn.DeadMonsters_Func_2);
        E->dms_var_F = 64;
    }

    public static void DeadMonsters_Func_2(ushort k)  // 0xA9D91D
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        if ((--E->dms_var_F & 0x8000) != 0)
            if (E->dms_var_08 != 0)
                E->dms_var_A = Low(Fn.DeadMonsters_Func_5);
            else
            {
                E->dms_var_A = Low(Fn.DeadSidehopper_Activated);
                Enemy_SetInstrList(k, addr_kDeadMonsters_Ilist_ECE3);
                int v3 = E->dms_var_06;
                E->dms_var_0B = g_word_A9D951[v3];
                E->dms_var_0A = g_word_A9D959[v3];
            }
    }

    public static byte DeadMonsters_Func_3(ushort k)  // 0xA9D961
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        DeadMonsters_Func_4(k, E->dms_var_0A);
        ushort v2 = 32;
        if ((E->dms_var_0B & 0x8000) == 0)
            v2 = 128;
        ushort v3 = (ushort)(E->dms_var_0B + v2);
        E->dms_var_0B = v3;
        if (Sign16(E->@base.x_pos - 544))
        {
            int full = (byte)(E->@base.y_subpos >> 8) + (byte)v3;
            Hi(ref E->@base.y_subpos) = (byte)full;
            ushort v12 = (ushort)(E->@base.y_pos + (sbyte)(v3 >> 8) + (full >> 8));
            E->@base.y_pos = v12;
            return (byte)((v12 - 184 & 0x8000) == 0 ? 1 : 0);
        }
        else
            return Enemy_MoveDown(k, (short)v3 << 8);
    }

    public static void DeadMonsters_Func_4(ushort k, ushort a)  // 0xA9D9C7
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        if (Sign16(E->@base.x_pos - 544))
        {
            int full = (byte)(E->@base.x_subpos >> 8) + (byte)a;
            Hi(ref E->@base.x_subpos) = (byte)full;
            E->@base.x_pos += (ushort)((sbyte)(a >> 8) + (full >> 8));
        }
        else
            Enemy_MoveRight_IgnoreSlopes(k, (short)a << 8);
    }

    public static void DeadMonsters_Func_5(ushort k)  // 0xA9DA08
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        ushort v2 = (ushort)(E->dms_var_07 + 1);
        E->dms_var_07 = v2;
        if (v2 >= 8)
        {
            E->dms_var_07 = 0;
            WriteColorsToPalette(0x122, 0xa9, (ushort)(32 * (E->dms_var_08 - 1) - 0x1434), 0xF);
            ushort v3 = cur_enemy_index;
            ushort v5 = (ushort)(E->dms_var_08 + 1);
            E->dms_var_08 = v5;
            if (v5 >= 8)
            {
                Enemy_SetInstrList(v3, addr_kDeadMonsters_Ilist_ECE9);
                E->dms_var_A = Low(Fn.DeadSidehopper_WaitForSamusColl);
                E->@base.properties |= 0x8000;
                E->@base.y_height = 12;
            }
        }
    }

    public static void DeadSidehopper_WaitForSamusColl(ushort k)  // 0xA9DA64
    {
        DeadMonsters_WaitForSamusColl(k, Low(Fn.DeadSidehopper_PreRotDelay));
    }

    public static void DeadZoomer_WaitForSamusColl(ushort k)  // 0xA9DA69
    {
        DeadMonsters_WaitForSamusColl(k, Low(Fn.DeadZoomer_PreRotDelay));
    }

    public static void DeadSkree_WaitForSamusColl(ushort k)  // 0xA9DA6E
    {
        DeadMonsters_WaitForSamusColl(k, Low(Fn.DeadSkree_PreRotDelay));
    }

    public static void DeadRipper_WaitForSamusColl(ushort k)  // 0xA9DA73
    {
        DeadMonsters_WaitForSamusColl(k, Low(Fn.DeadRipper_PreRotDelay));
    }

    public static void DeadMonsters_WaitForSamusColl(ushort k, ushort j)  // 0xA9DA76
    {
        if (k == enemy_index_colliding_dirs[0] || k == enemy_index_colliding_dirs[1] || k == enemy_index_colliding_dirs[2] || k == enemy_index_colliding_dirs[3])
            Get_DeadMonsters(k)->dms_var_A = j;
    }

    public static void DeadSidehopper_PreRotDelay(ushort k)  // 0xA9DA8F
    {
        DeadMonsters_PreRotDelay_Common(k, Low(Fn.DeadSidehopper_Rotting));
    }

    public static void DeadZoomer_PreRotDelay(ushort k)  // 0xA9DA94
    {
        DeadMonsters_PreRotDelay_Common(k, Low(Fn.DeadZoomer_Rotting));
    }

    public static void DeadRipper_PreRotDelay(ushort k)  // 0xA9DA99
    {
        DeadMonsters_PreRotDelay_Common(k, Low(Fn.DeadRipper_Rotting));
    }

    public static void DeadSkree_PreRotDelay(ushort k)  // 0xA9DA9E
    {
        DeadMonsters_PreRotDelay_Common(k, Low(Fn.DeadSkree_Rotting));
    }

    public static void DeadMonsters_PreRotDelay_Common(ushort k, ushort j)  // 0xA9DAA1
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        if (++E->dms_var_B >= 0x10)
        {
            E->dms_var_A = j;
            E->@base.properties |= kEnemyProps_Tangible;
        }
    }

    public static void DeadSidehopper_Rotting(ushort k)  // 0xA9DABA
    {
        byte v1 = ProcessCorpseRotting(k);
        if ((v1 & 1) == 0)
            Get_DeadMonsters(cur_enemy_index)->dms_var_A = Low(Fn.DeadSidehopper_WaitForSamusColl);
        ushort dms_var_53 = Get_DeadMonsters(cur_enemy_index)->dms_var_53;
        ProcessCorpseRottingVramTransfers(dms_var_53);
    }

    public static void DeadZoomer_Rotting(ushort k)  // 0xA9DAD0
    {
        byte v1 = ProcessCorpseRotting(k);
        if ((v1 & 1) == 0)
            Get_DeadMonsters(cur_enemy_index)->dms_var_A = Low(Fn.nullsub_268);
        ushort dms_var_53 = Get_DeadMonsters(cur_enemy_index)->dms_var_53;
        ProcessCorpseRottingVramTransfers(dms_var_53);
    }

    public static void DeadRipper_Rotting(ushort k)  // 0xA9DAE6
    {
        byte v1 = ProcessCorpseRotting(k);
        if ((v1 & 1) == 0)
            Get_DeadMonsters(cur_enemy_index)->dms_var_A = Low(Fn.nullsub_268);
        ushort dms_var_53 = Get_DeadMonsters(cur_enemy_index)->dms_var_53;
        ProcessCorpseRottingVramTransfers(dms_var_53);
    }

    public static void DeadSkree_Rotting(ushort k)  // 0xA9DAFC
    {
        byte v1 = ProcessCorpseRotting(k);
        if ((v1 & 1) == 0)
            Get_DeadMonsters(cur_enemy_index)->dms_var_A = Low(Fn.nullsub_268);
        ushort dms_var_53 = Get_DeadMonsters(cur_enemy_index)->dms_var_53;
        ProcessCorpseRottingVramTransfers(dms_var_53);
    }

    public static byte ProcessCorpseRotting(ushort k)  // 0xA9DB12
    {
        short* v5 = null;
        short v7 = 0;
        short v8 = 0;
        Enemy_DeadMonsters* EK = null;
        Enemy_DeadMonsters* E0 = null;
        ushort dms_var_52 = 0;
        ushort v4 = 0;
        ushort v15 = 0;
        ushort* v6 = null;
        ushort r18_2 = 0;
        Enemy_DeadMonsters* E = null;
        ushort r18 = 0;
        ushort* v11 = null;
        ushort v12 = 0;
        EK = Get_DeadMonsters(k);
        E0 = Get_DeadMonsters(0);
        E0->dms_var_45 = EK->dms_var_57;
        E0->dms_var_46 = EK->dms_var_58;
        E0->dms_var_47 = EK->dms_var_59;
        E0->dms_var_48 = EK->dms_var_5A;
        E0->dms_var_49 = EK->dms_var_5B;
        E0->dms_var_44 = EK->dms_var_56;
        E0->dms_var_42 = EK->dms_var_54;
        E0->dms_var_43 = EK->dms_var_55;
        dms_var_52 = EK->dms_var_52;
        v4 = 0;
        next_1:
        ;
        v15 = v4;
        v5 = (short*)(g_ram + dms_var_52);
        v6 = (ushort*)v5;
        if (*v5 >= 0)
            goto end_1;
        LABEL_12:
        dms_var_52 += 4;
        v4 = (ushort)(v15 + 1);
        E0 = Get_DeadMonsters(0);
        if ((short)(v15 + 1 - E0->dms_var_45) >= 0)
            return (byte)((ushort)(v15 + 1) >= E0->dms_var_45 ? 1 : 0);
        goto next_1;
        end_1:
        ;
        v7 = v5[1];
        if (v7 != 0)
        {
            v8 = (short)(v7 - 1);
            v5[1] = v8;
            if ((ushort)v8 < 4)
            {
                E0 = Get_DeadMonsters(0);
                r18_2 = E0->dms_var_42;
                if (v15 >= E0->dms_var_47)
                    r18_2 = E0->dms_var_43;
                CopyMoveCorpseRottingRotEntry((ushort*)RomPtr(0xA9, E0->dms_var_44), *v6, r18_2);
            }
            goto LABEL_12;
        }
        E = Get_DeadMonsters(0);
        r18 = E->dms_var_43;
        v11 = (ushort*)(g_ram + dms_var_52);
        CopyMoveCorpseRottingRotEntry((ushort*)RomPtr(0xA9, E->dms_var_44), *v11, r18);
        v12 = (ushort)(*v11 + 2);
        if (v12 < E->dms_var_46)
        {
            *v11 = v12;
            goto LABEL_12;
        }
        CallCorpseRottingFinish((uint)(E->dms_var_49 | 0xA90000));
        if (v15 < Get_DeadMonsters(0)->dms_var_46)
        {
            *v11 = 0xffff;
            goto LABEL_12;
        }
        return 0;
    }

    public static void CopyMoveCorpseRottingRotEntry(ushort* r20, ushort a, ushort r18)  // 0xA9DBE0
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        E->dms_var_41 = a;
        ushort v1 = (ushort)((ushort)(a & 0xFFF8) >> 2);
        ushort v2 = (ushort)(a & 7);
        ushort v6 = (ushort)(r20[v1 >> 1] + 2 * v2);
        if (v2 >= 6)
            CallCorpseRottingMove((uint)(r18 | 0xA90000), (ushort)(E->dms_var_48 + v6), v6);
        else
            CallCorpseRottingMove((uint)(r18 | 0xA90000), v6, v6);
    }

    public static void CorpseRottingRotEntryFinishedHook()  // 0xA9DC08
    {
        EnemyData* v0 = gEnemyData(cur_enemy_index);
        *eproj_spawn_pt = new Point16U { x = (ushort)(v0->x_pos + (random_number & 0x1A) - 14), y = (ushort)(v0->y_pos + 16) };
        SpawnEprojWithRoomGfx(addr_kEproj_DustCloudExplosion, 0xA);
        if ((random_enemy_counter & 7) == 0)
            QueueSfx2_Max3(0x10);
    }

    public static void InitializeCorpseRottingDataTable(ushort* table, ushort a)  // 0xA9DC40
    {
        short v2;
        v2 = (short)(a - 1);
        ushort r18 = 0;
        do
        {
            table[0] = (ushort)v2;
            table[1] = r18;
            table += 2;
            r18 += 2;
            --v2;
        }
        while (v2 >= 0);
    }

    public static void InitializeEnemyCorpseRotting(ushort k, ushort j)  // 0xA9DC5F
    {
        byte* v2 = RomPtr(0xA9, j);
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        E->dms_var_52 = Word(v2);
        E->dms_var_53 = Word(v2 + 2);
        E->dms_var_54 = Word(v2 + 4);
        E->dms_var_55 = Word(v2 + 6);
        E->dms_var_5B = Word(v2 + 14);
        ushort v4 = Word(v2 + 12);
        E->dms_var_56 = v4;
        E->dms_var_5A = (ushort)(*((ushort*)RomPtr(0xA9, v4) + 1) - 12);
        ushort* v5 = (ushort*)v2;
        ushort v6 = v5[4];
        E->dms_var_57 = v6--;
        E->dms_var_58 = v6;
        E->dms_var_59 = (ushort)(v6 - 1);
        InitializeCorpseRottingDataTable((ushort*)(g_ram + *v5), v5[4]);
        CallCorpseRottingInit((uint)(v5[5] | 0xA90000));
    }

    public static void ProcessCorpseRottingVramTransfers(ushort k)  // 0xA9DCB9
    {
        byte* p = RomPtr(0xA9, k);
        ushort v1 = vram_write_queue_tail;
        ushort v2 = *(ushort*)p;
        do
        {
            VramWriteEntry* v3 = gVramWriteEntry(v1);
            v3->size = v2;
            *(ushort*)((byte*)&v3->src.addr + 1) = *((ushort*)p + 1);
            v3->src.addr = *((ushort*)p + 2);
            v3->vram_dst = *((ushort*)p + 3);
            v1 += 7;
            p += 8;
            v2 = *(ushort*)p;
        }
        while (v2 != 0);
        Get_DeadEnemy(0)->dey_var_22 = 0;
        vram_write_queue_tail = v1;
    }

    public static void DeadZoomer_Powerbomb()  // 0xA9DCED
    {
        if ((gEnemyData(cur_enemy_index)->properties & kEnemyProps_Tangible) == 0)
            DeadZoomer_Shot();
    }

    public static void DeadZoomer_Shot()  // 0xA9DCF8
    {
        DeadSidehopper_DD34(Low(Fn.DeadZoomer_Rotting));
    }

    public static void DeadRipper_Powerbomb()  // 0xA9DCFD
    {
        if ((gEnemyData(cur_enemy_index)->properties & kEnemyProps_Tangible) == 0)
            DeadRipper_Shot();
    }

    public static void DeadRipper_Shot()  // 0xA9DD08
    {
        DeadSidehopper_DD34(Low(Fn.DeadRipper_Rotting));
    }

    public static void DeadSkree_Powerbomb()  // 0xA9DD0D
    {
        if ((gEnemyData(cur_enemy_index)->properties & kEnemyProps_Tangible) == 0)
            DeadSkree_Shot();
    }

    public static void DeadSkree_Shot()  // 0xA9DD18
    {
        DeadSidehopper_DD34(Low(Fn.DeadSkree_Rotting));
    }

    public static void DeadSidehopper_Shot()  // 0xA9DD1D
    {
        Enemy_DeadSidehopper* E = Get_DeadSidehopper(cur_enemy_index);
        if ((E->@base.properties & kEnemyProps_Tangible) != 0 || E->dsr_var_08 < 8)
        { }
        else
            DeadSidehopper_DD31();
    }

    public static void DeadSidehopper_DD31()  // 0xA9DD31
    {
        DeadSidehopper_DD34(Low(Fn.DeadSidehopper_Rotting));
    }

    public static void DeadSidehopper_DD34(ushort a)  // 0xA9DD34
    {
        Enemy_DeadSidehopper* E = Get_DeadSidehopper(cur_enemy_index);
        E->dsr_var_A = a;
        E->@base.properties |= kEnemyProps_ProcessedOffscreen | kEnemyProps_Tangible;
    }

    public static void DeadSidehopper_Touch()  // 0xA9DD44
    {
        if (Get_DeadSidehopper(cur_enemy_index)->dsr_var_08 < 8)
            NormalEnemyTouchAiSkipDeathAnim_CurEnemy();
        else
            DeadSidehopper_DD31();
    }

    public static void Torizo_CorpseRottingInitFunc()  // 0xA9DE18
    {
        byte* p = RomPtr(0xB7, addr_kDeadTorizo_TileData);
        Copy(&g_ram[0x2060], p + 288, 0xC0);
        Copy(&g_ram[0x21a0], p + 800, 0xC0);
        Copy(&g_ram[0x22c0], p + 1280, 0x100);
        Copy(&g_ram[0x2400], p + 1792, 0x100);
        Copy(&g_ram[0x2540], p + 2304, 0x100);
        Copy(&g_ram[0x2680], p + 2816, 0x100);
        Copy(&g_ram[0x27c0], p + 3328, 0x100);
        Copy(&g_ram[0x2900], p + 3840, 0x100);
        Copy(&g_ram[0x2a40], p + 4352, 0x100);
        Copy(&g_ram[0x2b60], p + 4832, 0x120);
        Copy(&g_ram[0x2c80], p + 5312, 0x140);
        Copy(&g_ram[0x2dc0], p + 5824, 0x140);
    }

    public static void Sidehopper_CorpseRottingInitFunc_0()  // 0xA9DEC1
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2040], p + 64, 0x60);
        Copy(&g_ram[0x20a0], p + 512, 0xA0);
        Copy(&g_ram[0x2140], p + 1024, 0xA0);
        Copy(&g_ram[0x21e0], p + 1536, 0xA0);
        Copy(&g_ram[0x2280], p + 2048, 0xA0);
    }

    public static void Sidehopper_CorpseRottingInitFunc_2()  // 0xA9DF08
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2320], p + 288, 0x40);
        Copy(&g_ram[0x23c0], p + 800, 0xA0);
        Copy(&g_ram[0x2460], p + 1312, 0xA0);
        Copy(&g_ram[0x2500], p + 1824, 0xA0);
        Copy(&g_ram[0x25a0], p + 2336, 0xA0);
    }

    public static void Zoomer_CorpseRottingInitFunc_0()  // 0xA9DF4F
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2940], p + 2656, 0x60);
        Copy(&g_ram[0x29a0], p + 3168, 0x60);
    }

    public static void Zoomer_CorpseRottingInitFunc_2()  // 0xA9DF6C
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2a00], p + 2752, 0x60);
        Copy(&g_ram[0x2a60], p + 3264, 0x60);
    }

    public static void Zoomer_CorpseRottingInitFunc_4()  // 0xA9DF89
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2ac0], p + 2848, 0x60);
        Copy(&g_ram[0x2b20], p + 3360, 0x60);
    }

    public static void Ripper_CorpseRottingInitFunc_0()  // 0xA9DFA6
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2b80], p + 2560, 0x60);
        Copy(&g_ram[0x2be0], p + 3072, 0x60);
    }

    public static void Ripper_CorpseRottingInitFunc_2()  // 0xA9DFC3
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2c40], p + 2944, 0x60);
        Copy(&g_ram[0x2ca0], p + 3456, 0x60);
    }

    public static void Skree_CorpseRottingInitFunc_0()  // 0xA9DFE0
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2640], p + 672, 0x40);
        Copy(&g_ram[0x2680], p + 1184, 0x40);
        Copy(&g_ram[0x26c0], p + 1696, 0x40);
        Copy(&g_ram[0x2700], p + 2208, 0x40);
    }

    public static void Skree_CorpseRottingInitFunc_2()  // 0xA9E019
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2740], p + 224, 0x40);
        Copy(&g_ram[0x2780], p + 736, 0x40);
        Copy(&g_ram[0x27c0], p + 1248, 0x40);
        Copy(&g_ram[0x2800], p + 1760, 0x40);
    }

    public static void Skree_CorpseRottingInitFunc_4()  // 0xA9E052
    {
        byte* p = kDeadMonsters_TileData;
        Copy(&g_ram[0x2840], p + 448, 0x40);
        Copy(&g_ram[0x2880], p + 960, 0x40);
        Copy(&g_ram[0x28c0], p + 1472, 0x40);
        Copy(&g_ram[0x2900], p + 1984, 0x40);
    }

    public static void MotherBrain_CorpseRottingInitFunc()  // 0xA9E08B
    {
        byte* @base = &g_ram[0x9000];
        byte* src = RomPtr(0xB7, addr_kMotherBrain_Misc_TileData);
        Copy(@base, src + 192, 0xC0);
        Copy(@base + 0xe0, src + 704, 0xC0);
        Copy(@base + 0x1C0, src + 1216, 0xC0);
        Copy(@base + 0x2a0, src + 1728, 0xC0);
        Copy(@base + 0x380, src + 2240, 0xE0);
        Copy(@base + 0x460, src + 2752, 0xE0);
    }

    public static void Torizo_CorpseRottingMoveFunc(ushort j, ushort k)  // 0xA9E272
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 0x50)
        {
            if (Sign16(E->dms_var_41 - 94))
            {
                int v3 = k >> 1;
                int v4 = j >> 1;
                tilemap_stuff[v4 + 1] = tilemap_stuff[v3];
                tilemap_stuff[v4 + 9] = tilemap_stuff[v3 + 8];
            }
            int v5 = k >> 1;
            tilemap_stuff[v5] = 0;
            tilemap_stuff[v5 + 8] = 0;
        }
        if (E->dms_var_41 >= 0x48)
        {
            if (Sign16(E->dms_var_41 - 94))
            {
                int v6 = k >> 1;
                int v7 = j >> 1;
                tilemap_stuff[v7 + 17] = tilemap_stuff[v6 + 16];
                tilemap_stuff[v7 + 25] = tilemap_stuff[v6 + 24];
            }
            int v8 = k >> 1;
            tilemap_stuff[v8 + 16] = 0;
            tilemap_stuff[v8 + 24] = 0;
        }
        if (E->dms_var_41 >= 0x10)
        {
            if (Sign16(E->dms_var_41 - 94))
            {
                int v9 = k >> 1;
                int v10 = j >> 1;
                tilemap_stuff[v10 + 33] = tilemap_stuff[v9 + 32];
                tilemap_stuff[v10 + 41] = tilemap_stuff[v9 + 40];
            }
            int v11 = k >> 1;
            tilemap_stuff[v11 + 32] = 0;
            tilemap_stuff[v11 + 40] = 0;
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v12 = k >> 1;
            int v13 = j >> 1;
            tilemap_stuff[v13 + 49] = tilemap_stuff[v12 + 48];
            tilemap_stuff[v13 + 57] = tilemap_stuff[v12 + 56];
        }
        int v14 = k >> 1;
        tilemap_stuff[v14 + 48] = 0;
        tilemap_stuff[v14 + 56] = 0;
        if (Sign16(E->dms_var_41 - 94))
        {
            int v15 = j >> 1;
            tilemap_stuff[v15 + 65] = tilemap_stuff[v14 + 64];
            tilemap_stuff[v15 + 73] = tilemap_stuff[v14 + 72];
        }
        tilemap_stuff[v14 + 64] = 0;
        tilemap_stuff[v14 + 72] = 0;
        if (Sign16(E->dms_var_41 - 94))
        {
            int v16 = j >> 1;
            tilemap_stuff[v16 + 81] = tilemap_stuff[v14 + 80];
            tilemap_stuff[v16 + 89] = tilemap_stuff[v14 + 88];
        }
        tilemap_stuff[v14 + 80] = 0;
        tilemap_stuff[v14 + 88] = 0;
        if (Sign16(E->dms_var_41 - 94))
        {
            int v17 = j >> 1;
            tilemap_stuff[v17 + 97] = tilemap_stuff[v14 + 96];
            tilemap_stuff[v17 + 105] = tilemap_stuff[v14 + 104];
        }
        tilemap_stuff[v14 + 96] = 0;
        tilemap_stuff[v14 + 104] = 0;
        if (Sign16(E->dms_var_41 - 94))
        {
            int v18 = j >> 1;
            tilemap_stuff[v18 + 113] = tilemap_stuff[v14 + 112];
            tilemap_stuff[v18 + 121] = tilemap_stuff[v14 + 120];
        }
        tilemap_stuff[v14 + 112] = 0;
        tilemap_stuff[v14 + 120] = 0;
        if (Sign16(E->dms_var_41 - 94))
        {
            int v19 = j >> 1;
            tilemap_stuff[v19 + 129] = tilemap_stuff[v14 + 128];
            tilemap_stuff[v19 + 137] = tilemap_stuff[v14 + 136];
        }
        tilemap_stuff[v14 + 128] = 0;
        tilemap_stuff[v14 + 136] = 0;
        if (E->dms_var_41 >= 0x10)
        {
            if (Sign16(E->dms_var_41 - 94))
            {
                int v20 = j >> 1;
                tilemap_stuff[v20 + 145] = tilemap_stuff[v14 + 144];
                tilemap_stuff[v20 + 153] = tilemap_stuff[v14 + 152];
            }
            tilemap_stuff[v14 + 144] = 0;
            tilemap_stuff[v14 + 152] = 0;
        }
    }

    public static void Torizo_CorpseRottingCopyFunc(ushort j, ushort k)  // 0xA9E38B
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 0x50 && Sign16(E->dms_var_41 - 94))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1] = tilemap_stuff[v3];
            tilemap_stuff[v4 + 9] = tilemap_stuff[v3 + 8];
        }
        if (E->dms_var_41 >= 0x48 && Sign16(E->dms_var_41 - 94))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 17] = tilemap_stuff[v5 + 16];
            tilemap_stuff[v6 + 25] = tilemap_stuff[v5 + 24];
        }
        if (E->dms_var_41 >= 0x10 && Sign16(E->dms_var_41 - 94))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 33] = tilemap_stuff[v7 + 32];
            tilemap_stuff[v8 + 41] = tilemap_stuff[v7 + 40];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v9 = k >> 1;
            int v10 = j >> 1;
            tilemap_stuff[v10 + 49] = tilemap_stuff[v9 + 48];
            tilemap_stuff[v10 + 57] = tilemap_stuff[v9 + 56];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v11 = k >> 1;
            int v12 = j >> 1;
            tilemap_stuff[v12 + 65] = tilemap_stuff[v11 + 64];
            tilemap_stuff[v12 + 73] = tilemap_stuff[v11 + 72];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v13 = k >> 1;
            int v14 = j >> 1;
            tilemap_stuff[v14 + 81] = tilemap_stuff[v13 + 80];
            tilemap_stuff[v14 + 89] = tilemap_stuff[v13 + 88];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v15 = k >> 1;
            int v16 = j >> 1;
            tilemap_stuff[v16 + 97] = tilemap_stuff[v15 + 96];
            tilemap_stuff[v16 + 105] = tilemap_stuff[v15 + 104];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v17 = k >> 1;
            int v18 = j >> 1;
            tilemap_stuff[v18 + 113] = tilemap_stuff[v17 + 112];
            tilemap_stuff[v18 + 121] = tilemap_stuff[v17 + 120];
        }
        if (Sign16(E->dms_var_41 - 94))
        {
            int v19 = k >> 1;
            int v20 = j >> 1;
            tilemap_stuff[v20 + 129] = tilemap_stuff[v19 + 128];
            tilemap_stuff[v20 + 137] = tilemap_stuff[v19 + 136];
        }
        if (E->dms_var_41 >= 0x10)
            if (Sign16(E->dms_var_41 - 94))
            {
                int v21 = k >> 1;
                int v22 = j >> 1;
                tilemap_stuff[v22 + 145] = tilemap_stuff[v21 + 144];
                tilemap_stuff[v22 + 153] = tilemap_stuff[v21 + 152];
            }
    }

    public static void Sidehopper_CorpseRottingMoveFunc_0(ushort j, ushort k)  // 0xA9E468
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 38))
            {
                int v3 = k >> 1;
                int v4 = j >> 1;
                tilemap_stuff[v4 + 1] = tilemap_stuff[v3];
                tilemap_stuff[v4 + 9] = tilemap_stuff[v3 + 8];
            }
            int v5 = k >> 1;
            tilemap_stuff[v5] = 0;
            tilemap_stuff[v5 + 8] = 0;
        }
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 38))
            {
                int v6 = k >> 1;
                int v7 = j >> 1;
                tilemap_stuff[v7 + 17] = tilemap_stuff[v6 + 16];
                tilemap_stuff[v7 + 25] = tilemap_stuff[v6 + 24];
            }
            int v8 = k >> 1;
            tilemap_stuff[v8 + 16] = 0;
            tilemap_stuff[v8 + 24] = 0;
        }
        if (Sign16(E->dms_var_41 - 38))
        {
            int v9 = k >> 1;
            int v10 = j >> 1;
            tilemap_stuff[v10 + 33] = tilemap_stuff[v9 + 32];
            tilemap_stuff[v10 + 41] = tilemap_stuff[v9 + 40];
        }
        int v11 = k >> 1;
        tilemap_stuff[v11 + 32] = 0;
        tilemap_stuff[v11 + 40] = 0;
        if (Sign16(E->dms_var_41 - 38))
        {
            int v12 = j >> 1;
            tilemap_stuff[v12 + 49] = tilemap_stuff[v11 + 48];
            tilemap_stuff[v12 + 57] = tilemap_stuff[v11 + 56];
        }
        tilemap_stuff[v11 + 48] = 0;
        tilemap_stuff[v11 + 56] = 0;
        if (Sign16(E->dms_var_41 - 38))
        {
            int v13 = j >> 1;
            tilemap_stuff[v13 + 65] = tilemap_stuff[v11 + 64];
            tilemap_stuff[v13 + 73] = tilemap_stuff[v11 + 72];
        }
        tilemap_stuff[v11 + 64] = 0;
        tilemap_stuff[v11 + 72] = 0;
    }

    public static void Sidehopper_CorpseRottingCopyFunc_0(ushort j, ushort k)  // 0xA9E4F5
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 38))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1] = tilemap_stuff[v3];
            tilemap_stuff[v4 + 9] = tilemap_stuff[v3 + 8];
        }
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 38))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 17] = tilemap_stuff[v5 + 16];
            tilemap_stuff[v6 + 25] = tilemap_stuff[v5 + 24];
        }
        if (Sign16(E->dms_var_41 - 38))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 33] = tilemap_stuff[v7 + 32];
            tilemap_stuff[v8 + 41] = tilemap_stuff[v7 + 40];
        }
        if (Sign16(E->dms_var_41 - 38))
        {
            int v9 = k >> 1;
            int v10 = j >> 1;
            tilemap_stuff[v10 + 49] = tilemap_stuff[v9 + 48];
            tilemap_stuff[v10 + 57] = tilemap_stuff[v9 + 56];
        }
        if (Sign16(E->dms_var_41 - 38))
        {
            int v11 = k >> 1;
            int v12 = j >> 1;
            tilemap_stuff[v12 + 65] = tilemap_stuff[v11 + 64];
            tilemap_stuff[v12 + 73] = tilemap_stuff[v11 + 72];
        }
    }

    public static void Sidehopper_CorpseRottingMoveFunc_2(ushort j, ushort k)  // 0xA9E564
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 38))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 401] = tilemap_stuff[v3 + 400];
            tilemap_stuff[v4 + 409] = tilemap_stuff[v3 + 408];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 400] = 0;
        tilemap_stuff[v5 + 408] = 0;
        if (Sign16(E->dms_var_41 - 38))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 417] = tilemap_stuff[v5 + 416];
            tilemap_stuff[v6 + 425] = tilemap_stuff[v5 + 424];
        }
        tilemap_stuff[v5 + 416] = 0;
        tilemap_stuff[v5 + 424] = 0;
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 38))
            {
                int v7 = j >> 1;
                tilemap_stuff[v7 + 433] = tilemap_stuff[v5 + 432];
                tilemap_stuff[v7 + 441] = tilemap_stuff[v5 + 440];
            }
            tilemap_stuff[v5 + 432] = 0;
            tilemap_stuff[v5 + 440] = 0;
        }
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 38))
            {
                int v8 = j >> 1;
                tilemap_stuff[v8 + 449] = tilemap_stuff[v5 + 448];
                tilemap_stuff[v8 + 457] = tilemap_stuff[v5 + 456];
            }
            tilemap_stuff[v5 + 448] = 0;
            tilemap_stuff[v5 + 456] = 0;
        }
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 38))
            {
                int v9 = j >> 1;
                tilemap_stuff[v9 + 465] = tilemap_stuff[v5 + 464];
                tilemap_stuff[v9 + 473] = tilemap_stuff[v5 + 472];
            }
            tilemap_stuff[v5 + 464] = 0;
            tilemap_stuff[v5 + 472] = 0;
        }
    }

    public static void Sidehopper_CorpseRottingCopyFunc_2(ushort j, ushort k)  // 0xA9E5F6
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 38))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 401] = tilemap_stuff[v3 + 400];
            tilemap_stuff[v4 + 409] = tilemap_stuff[v3 + 408];
        }
        if (Sign16(E->dms_var_41 - 38))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 417] = tilemap_stuff[v5 + 416];
            tilemap_stuff[v6 + 425] = tilemap_stuff[v5 + 424];
        }
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 38))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 433] = tilemap_stuff[v7 + 432];
            tilemap_stuff[v8 + 441] = tilemap_stuff[v7 + 440];
        }
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 38))
        {
            int v9 = k >> 1;
            int v10 = j >> 1;
            tilemap_stuff[v10 + 449] = tilemap_stuff[v9 + 448];
            tilemap_stuff[v10 + 457] = tilemap_stuff[v9 + 456];
        }
        if (E->dms_var_41 >= 8)
            if (Sign16(E->dms_var_41 - 38))
            {
                int v11 = k >> 1;
                int v12 = j >> 1;
                tilemap_stuff[v12 + 465] = tilemap_stuff[v11 + 464];
                tilemap_stuff[v12 + 473] = tilemap_stuff[v11 + 472];
            }
    }

    public static void Zoomer_CorpseRottingMoveFunc_0(ushort j, ushort k)  // 0xA9E66A
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1185] = tilemap_stuff[v3 + 1184];
            tilemap_stuff[v4 + 1193] = tilemap_stuff[v3 + 1192];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1184] = 0;
        tilemap_stuff[v5 + 1192] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1201] = tilemap_stuff[v5 + 1200];
            tilemap_stuff[v6 + 1209] = tilemap_stuff[v5 + 1208];
        }
        tilemap_stuff[v5 + 1200] = 0;
        tilemap_stuff[v5 + 1208] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = j >> 1;
            tilemap_stuff[v7 + 1217] = tilemap_stuff[v5 + 1216];
            tilemap_stuff[v7 + 1225] = tilemap_stuff[v5 + 1224];
        }
        tilemap_stuff[v5 + 1216] = 0;
        tilemap_stuff[v5 + 1224] = 0;
    }

    public static void Zoomer_CorpseRottingCopyFunc_0(ushort j, ushort k)  // 0xA9E6B9
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1185] = tilemap_stuff[v3 + 1184];
            tilemap_stuff[v4 + 1193] = tilemap_stuff[v3 + 1192];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1201] = tilemap_stuff[v5 + 1200];
            tilemap_stuff[v6 + 1209] = tilemap_stuff[v5 + 1208];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 1217] = tilemap_stuff[v7 + 1216];
            tilemap_stuff[v8 + 1225] = tilemap_stuff[v7 + 1224];
        }
    }

    public static void Zoomer_CorpseRottingMoveFunc_2(ushort j, ushort k)  // 0xA9E6F6
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1281] = tilemap_stuff[v3 + 1280];
            tilemap_stuff[v4 + 1289] = tilemap_stuff[v3 + 1288];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1280] = 0;
        tilemap_stuff[v5 + 1288] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1297] = tilemap_stuff[v5 + 1296];
            tilemap_stuff[v6 + 1305] = tilemap_stuff[v5 + 1304];
        }
        tilemap_stuff[v5 + 1296] = 0;
        tilemap_stuff[v5 + 1304] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = j >> 1;
            tilemap_stuff[v7 + 1313] = tilemap_stuff[v5 + 1312];
            tilemap_stuff[v7 + 1321] = tilemap_stuff[v5 + 1320];
        }
        tilemap_stuff[v5 + 1312] = 0;
        tilemap_stuff[v5 + 1320] = 0;
    }

    public static void Zoomer_CorpseRottingCopyFunc_2(ushort j, ushort k)  // 0xA9E745
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1281] = tilemap_stuff[v3 + 1280];
            tilemap_stuff[v4 + 1289] = tilemap_stuff[v3 + 1288];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1297] = tilemap_stuff[v5 + 1296];
            tilemap_stuff[v6 + 1305] = tilemap_stuff[v5 + 1304];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 1313] = tilemap_stuff[v7 + 1312];
            tilemap_stuff[v8 + 1321] = tilemap_stuff[v7 + 1320];
        }
    }

    public static void Zoomer_CorpseRottingMoveFunc_4(ushort j, ushort k)  // 0xA9E782
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1377] = tilemap_stuff[v3 + 1376];
            tilemap_stuff[v4 + 1385] = tilemap_stuff[v3 + 1384];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1376] = 0;
        tilemap_stuff[v5 + 1384] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1393] = tilemap_stuff[v5 + 1392];
            tilemap_stuff[v6 + 1401] = tilemap_stuff[v5 + 1400];
        }
        tilemap_stuff[v5 + 1392] = 0;
        tilemap_stuff[v5 + 1400] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = j >> 1;
            tilemap_stuff[v7 + 1409] = tilemap_stuff[v5 + 1408];
            tilemap_stuff[v7 + 1417] = tilemap_stuff[v5 + 1416];
        }
        tilemap_stuff[v5 + 1408] = 0;
        tilemap_stuff[v5 + 1416] = 0;
    }

    public static void Zoomer_CorpseRottingCopyFunc_4(ushort j, ushort k)  // 0xA9E7D1
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1377] = tilemap_stuff[v3 + 1376];
            tilemap_stuff[v4 + 1385] = tilemap_stuff[v3 + 1384];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1393] = tilemap_stuff[v5 + 1392];
            tilemap_stuff[v6 + 1401] = tilemap_stuff[v5 + 1400];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 1409] = tilemap_stuff[v7 + 1408];
            tilemap_stuff[v8 + 1417] = tilemap_stuff[v7 + 1416];
        }
    }

    public static void Ripper_CorpseRottingMoveFunc_0(ushort j, ushort k)  // 0xA9E80E
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1473] = tilemap_stuff[v3 + 1472];
            tilemap_stuff[v4 + 1481] = tilemap_stuff[v3 + 1480];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1472] = 0;
        tilemap_stuff[v5 + 1480] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1489] = tilemap_stuff[v5 + 1488];
            tilemap_stuff[v6 + 1497] = tilemap_stuff[v5 + 1496];
        }
        tilemap_stuff[v5 + 1488] = 0;
        tilemap_stuff[v5 + 1496] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = j >> 1;
            tilemap_stuff[v7 + 1505] = tilemap_stuff[v5 + 1504];
            tilemap_stuff[v7 + 1513] = tilemap_stuff[v5 + 1512];
        }
        tilemap_stuff[v5 + 1504] = 0;
        tilemap_stuff[v5 + 1512] = 0;
    }

    public static void Ripper_CorpseRottingCopyFunc_0(ushort j, ushort k)  // 0xA9E85D
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1473] = tilemap_stuff[v3 + 1472];
            tilemap_stuff[v4 + 1481] = tilemap_stuff[v3 + 1480];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1489] = tilemap_stuff[v5 + 1488];
            tilemap_stuff[v6 + 1497] = tilemap_stuff[v5 + 1496];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 1505] = tilemap_stuff[v7 + 1504];
            tilemap_stuff[v8 + 1513] = tilemap_stuff[v7 + 1512];
        }
    }

    public static void Ripper_CorpseRottingMoveFunc_2(ushort j, ushort k)  // 0xA9E89A
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1569] = tilemap_stuff[v3 + 1568];
            tilemap_stuff[v4 + 1577] = tilemap_stuff[v3 + 1576];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1568] = 0;
        tilemap_stuff[v5 + 1576] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1585] = tilemap_stuff[v5 + 1584];
            tilemap_stuff[v6 + 1593] = tilemap_stuff[v5 + 1592];
        }
        tilemap_stuff[v5 + 1584] = 0;
        tilemap_stuff[v5 + 1592] = 0;
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = j >> 1;
            tilemap_stuff[v7 + 1601] = tilemap_stuff[v5 + 1600];
            tilemap_stuff[v7 + 1609] = tilemap_stuff[v5 + 1608];
        }
        tilemap_stuff[v5 + 1600] = 0;
        tilemap_stuff[v5 + 1608] = 0;
    }

    public static void Ripper_CorpseRottingCopyFunc_2(ushort j, ushort k)  // 0xA9E8E9
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 14))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1569] = tilemap_stuff[v3 + 1568];
            tilemap_stuff[v4 + 1577] = tilemap_stuff[v3 + 1576];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1585] = tilemap_stuff[v5 + 1584];
            tilemap_stuff[v6 + 1593] = tilemap_stuff[v5 + 1592];
        }
        if (Sign16(E->dms_var_41 - 14))
        {
            int v7 = k >> 1;
            int v8 = j >> 1;
            tilemap_stuff[v8 + 1601] = tilemap_stuff[v7 + 1600];
            tilemap_stuff[v8 + 1609] = tilemap_stuff[v7 + 1608];
        }
    }

    public static void Skree_CorpseRottingMoveFunc_0(ushort j, ushort k)  // 0xA9E926
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 801] = tilemap_stuff[v3 + 800];
            tilemap_stuff[v4 + 809] = tilemap_stuff[v3 + 808];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 800] = 0;
        tilemap_stuff[v5 + 808] = 0;
        if (Sign16(E->dms_var_41 - 30))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 817] = tilemap_stuff[v5 + 816];
            tilemap_stuff[v6 + 825] = tilemap_stuff[v5 + 824];
        }
        tilemap_stuff[v5 + 816] = 0;
        tilemap_stuff[v5 + 824] = 0;
    }

    public static void Skree_CorpseRottingCopyFunc_0(ushort j, ushort k)  // 0xA9E95B
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 801] = tilemap_stuff[v3 + 800];
            tilemap_stuff[v4 + 809] = tilemap_stuff[v3 + 808];
        }
        if (Sign16(E->dms_var_41 - 30))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 817] = tilemap_stuff[v5 + 816];
            tilemap_stuff[v6 + 825] = tilemap_stuff[v5 + 824];
        }
    }

    public static void Skree_CorpseRottingMoveFunc_2(ushort j, ushort k)  // 0xA9E984
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 929] = tilemap_stuff[v3 + 928];
            tilemap_stuff[v4 + 937] = tilemap_stuff[v3 + 936];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 928] = 0;
        tilemap_stuff[v5 + 936] = 0;
        if (Sign16(E->dms_var_41 - 30))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 945] = tilemap_stuff[v5 + 944];
            tilemap_stuff[v6 + 953] = tilemap_stuff[v5 + 952];
        }
        tilemap_stuff[v5 + 944] = 0;
        tilemap_stuff[v5 + 952] = 0;
    }

    public static void Skree_CorpseRottingCopyFunc_2(ushort j, ushort k)  // 0xA9E9B9
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 929] = tilemap_stuff[v3 + 928];
            tilemap_stuff[v4 + 937] = tilemap_stuff[v3 + 936];
        }
        if (Sign16(E->dms_var_41 - 30))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 945] = tilemap_stuff[v5 + 944];
            tilemap_stuff[v6 + 953] = tilemap_stuff[v5 + 952];
        }
    }

    public static void Skree_CorpseRottingMoveFunc_4(ushort j, ushort k)  // 0xA9E9E2
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1057] = tilemap_stuff[v3 + 1056];
            tilemap_stuff[v4 + 1065] = tilemap_stuff[v3 + 1064];
        }
        int v5 = k >> 1;
        tilemap_stuff[v5 + 1056] = 0;
        tilemap_stuff[v5 + 1064] = 0;
        if (Sign16(E->dms_var_41 - 30))
        {
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1073] = tilemap_stuff[v5 + 1072];
            tilemap_stuff[v6 + 1081] = tilemap_stuff[v5 + 1080];
        }
        tilemap_stuff[v5 + 1072] = 0;
        tilemap_stuff[v5 + 1080] = 0;
    }

    public static void Skree_CorpseRottingCopyFunc_4(ushort j, ushort k)  // 0xA9EA17
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (Sign16(E->dms_var_41 - 30))
        {
            int v3 = k >> 1;
            int v4 = j >> 1;
            tilemap_stuff[v4 + 1057] = tilemap_stuff[v3 + 1056];
            tilemap_stuff[v4 + 1065] = tilemap_stuff[v3 + 1064];
        }
        if (Sign16(E->dms_var_41 - 30))
        {
            int v5 = k >> 1;
            int v6 = j >> 1;
            tilemap_stuff[v6 + 1073] = tilemap_stuff[v5 + 1072];
            tilemap_stuff[v6 + 1081] = tilemap_stuff[v5 + 1080];
        }
    }

    public static void MotherBrain_CorpseRottingMoveFunc(ushort j, ushort k)  // 0xA9EA40
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 0x10)
        {
            if (Sign16(E->dms_var_41 - 46))
            {
                *(ushort*)((byte*)Ptr(ref g_word_7E9002) + j) = *(ushort*)((byte*)Ptr(ref kraid_unk9000) + k);
                *(ushort*)((byte*)Ptr(ref g_word_7E9012) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E900F) + k + 1);
            }
            *(ushort*)((byte*)Ptr(ref kraid_unk9000) + k) = 0;
            *(ushort*)((byte*)Ptr(ref g_word_7E900F) + k + 1) = 0;
        }
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 46))
            {
                *(ushort*)((byte*)Ptr(ref g_word_7E9022) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9020) + k);
                *(ushort*)((byte*)Ptr(ref g_word_7E9032) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9030) + k);
            }
            *(ushort*)((byte*)Ptr(ref g_word_7E9020) + k) = 0;
            *(ushort*)((byte*)Ptr(ref g_word_7E9030) + k) = 0;
        }
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9042) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9040) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9052) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9050) + k);
        }
        *(ushort*)((byte*)Ptr(ref g_word_7E9040) + k) = 0;
        *(ushort*)((byte*)Ptr(ref g_word_7E9050) + k) = 0;
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9062) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9060) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9072) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9070) + k);
        }
        *(ushort*)((byte*)Ptr(ref g_word_7E9060) + k) = 0;
        *(ushort*)((byte*)Ptr(ref g_word_7E9070) + k) = 0;
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9082) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9080) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9092) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9090) + k);
        }
        *(ushort*)((byte*)Ptr(ref g_word_7E9080) + k) = 0;
        *(ushort*)((byte*)Ptr(ref g_word_7E9090) + k) = 0;
        if (E->dms_var_41 >= 8)
        {
            if (Sign16(E->dms_var_41 - 46))
            {
                *(ushort*)((byte*)Ptr(ref g_word_7E90A2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90A0) + k);
                *(ushort*)((byte*)Ptr(ref g_word_7E90B2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90B0) + k);
            }
            *(ushort*)((byte*)Ptr(ref g_word_7E90A0) + k) = 0;
            *(ushort*)((byte*)Ptr(ref g_word_7E90B0) + k) = 0;
        }
        if (E->dms_var_41 >= 0x20)
        {
            if (Sign16(E->dms_var_41 - 46))
            {
                *(ushort*)((byte*)Ptr(ref g_word_7E90C2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90C0) + k);
                *(ushort*)((byte*)Ptr(ref g_word_7E90D2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90D0) + k);
            }
            *(ushort*)((byte*)Ptr(ref g_word_7E90C0) + k) = 0;
            *(ushort*)((byte*)Ptr(ref g_word_7E90D0) + k) = 0;
        }
    }

    public static void MotherBrain_CorpseRottingCopyFunc(ushort j, ushort k)  // 0xA9EB0B
    {
        Enemy_DeadMonsters* E = Get_DeadMonsters(0);
        if (E->dms_var_41 >= 0x10 && Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9002) + j) = *(ushort*)((byte*)Ptr(ref kraid_unk9000) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9012) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E900F) + k + 1);
        }
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9022) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9020) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9032) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9030) + k);
        }
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9042) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9040) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9052) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9050) + k);
        }
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9062) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9060) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9072) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9070) + k);
        }
        if (Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E9082) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9080) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E9092) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E9090) + k);
        }
        if (E->dms_var_41 >= 8 && Sign16(E->dms_var_41 - 46))
        {
            *(ushort*)((byte*)Ptr(ref g_word_7E90A2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90A0) + k);
            *(ushort*)((byte*)Ptr(ref g_word_7E90B2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90B0) + k);
        }
        if (E->dms_var_41 >= 0x20)
            if (Sign16(E->dms_var_41 - 46))
            {
                *(ushort*)((byte*)Ptr(ref g_word_7E90C2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90C0) + k);
                *(ushort*)((byte*)Ptr(ref g_word_7E90D2) + j) = *(ushort*)((byte*)Ptr(ref g_word_7E90D0) + k);
            }
    }

    public static ushort* sub_A9ECD0(ushort k, ushort* jp)  // 0xA9ECD0
    {
        ushort v2 = Low(Fn.DeadMonsters_Func_1);
        Enemy_DeadMonsters* E = Get_DeadMonsters(k);
        if (E->dms_var_08 != 0)
            v2 = Low(Fn.DeadMonsters_Func_5);
        E->dms_var_A = v2;
        return jp;
    }

    public static byte Shitroid_Func_1(ushort k, ushort j)  // 0xA9EED1
    {
        Enemy_Shitroid* E = Get_Shitroid(j);
        Enemy_Shitroid* G = Get_Shitroid(k);
        ushort r18 = (ushort)(G->@base.x_width + E->@base.x_width + 1);
        ushort v4 = abs16((ushort)(E->@base.x_pos - G->@base.x_pos));
        bool v5 = v4 >= r18;
        if (v4 < r18)
        {
            r18 = (ushort)(G->@base.y_height + E->@base.y_height + 1);
            return (byte)(abs16((ushort)(E->@base.y_pos - G->@base.y_pos)) >= r18 ? 1 : 0);
        }
        return (byte)(v5 ? 1 : 0);
    }

    public static byte Shitroid_Func_2(ushort k, Rect16U rect)  // 0xA9EF06
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        ushort R26 = (ushort)(E->@base.x_width + rect.w + 1);
        ushort v2 = abs16((ushort)(rect.x - E->@base.x_pos));
        bool v3 = v2 >= R26;
        if (v2 < R26)
        {
            R26 = (ushort)(E->@base.y_height + rect.h + 1);
            return (byte)(abs16((ushort)(rect.y - E->@base.y_pos)) >= R26 ? 1 : 0);
        }
        return (byte)(v3 ? 1 : 0);
    }

    public static void Shitroid_Init()  // 0xA9EF37
    {
        for (int i = 4094; i >= 0; i -= 2)
            tilemap_stuff[i >> 1] = 0;
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        E->@base.properties |= kEnemyProps_DisableSamusColl | kEnemyProps_BlockPlasmaBeam;
        E->@base.palette_index = 1024;
        E->@base.current_instruction = addr_kShitroid_Ilist_F90E;
        E->@base.instruction_timer = 1;
        E->@base.timer = 0;
        ushort v2 = Low(Fn.Shitroid_Func_4);
        if ((layer1_x_pos & 0x8000) != 0)
        {
            E->@base.properties |= kEnemyProps_Tangible | kEnemyProps_Invisible;
            v2 = Low(Fn.Shitroid_Func_3);
        }
        E->shitr_var_A = v2;
        E->shitr_var_B = 0;
        E->shitr_var_C = 0;
        E->shitr_var_E = 10;
        E->shitr_parameter_2 = 0;
        WriteColorsToTargetPalette(0xa9, 0x120, addr_word_A9F8C6, 0x10);
        WriteColorsToTargetPalette(0xa9, 0x140, addr_kShitroidInCutscene_Palette, 0x10);
        WriteColorsToTargetPalette(0xa9, 0x1E0, addr_kDeadSidehopper_Palette_0, 0x10);
    }

    public static void Shitroid_Powerbomb()  // 0xA9EFBA
    {
        if (Get_Shitroid(cur_enemy_index)->shitr_parameter_2 != 0)
            Shitroid_Func_26(cur_enemy_index);
        Shitroid_Main();
    }

    public static void CallShitroidFunc(uint ea, ushort k)
    {
        switch (ea)
        {
            case Fn.Shitroid_Func_3: Shitroid_Func_3(k); return;
            case Fn.Shitroid_Func_4: Shitroid_Func_4(); return;
            case Fn.Shitroid_Func_5: Shitroid_Func_5(k); return;
            case Fn.Shitroid_Func_6: Shitroid_Func_6(k); return;
            case Fn.Shitroid_Func_7: Shitroid_Func_7(k); return;
            case Fn.Shitroid_Func_8: Shitroid_Func_8(k); return;
            case Fn.Shitroid_Func_9: Shitroid_Func_9(k); return;
            case Fn.Shitroid_Func_10: Shitroid_Func_10(k); return;
            case Fn.Shitroid_Func_11: Shitroid_Func_11(k); return;
            case Fn.Shitroid_Func_12: Shitroid_Func_12(k); return;
            case Fn.Shitroid_Func_13: Shitroid_Func_13(k); return;
            case Fn.Shitroid_Func_14: Shitroid_Func_14(k); return;
            case Fn.Shitroid_Func_15: Shitroid_Func_15(k); return;
            case Fn.Shitroid_Func_16: Shitroid_Func_16(k); return;
            case Fn.Shitroid_Func_17: Shitroid_Func_17(k); return;
            case Fn.Shitroid_Func_18: Shitroid_Func_18(k); return;
            case Fn.Shitroid_Func_19: Shitroid_Func_19(k); return;
            case Fn.Shitroid_Func_20: Shitroid_Func_20(); return;
            case Fn.Shitroid_Func_21: Shitroid_Func_21(); return;
            case Fn.Shitroid_Func_22: Shitroid_Func_22(k); return;
            case Fn.Shitroid_Func_23: Shitroid_Func_23(); return;
            case Fn.Shitroid_Func_24: Shitroid_Func_24(k); return;
            case Fn.Shitroid_Func_25: Shitroid_Func_25(k); return;
            default: Unreachable(); break;
        }
    }

    public static void Shitroid_Main()  // 0xA9EFC5
    {
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        E->@base.health = 0x7FFF;
        CallShitroidFunc((uint)(E->shitr_var_A | 0xA90000), cur_enemy_index);
        MoveEnemyWithVelocity();
        if (palette_change_num == 0)
            Shitroid_HandleNormalPalette();
    }

    public static void Shitroid_Func_3(ushort k)  // 0xA9EFDF
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        E->shitr_var_B = 0;
        E->shitr_var_C = 0;
    }

    public static void Shitroid_Func_4()  // 0xA9EFE6
    {
        if (Sign16(layer1_x_pos - 513))
        {
            layer1_x_pos = 512;
            *(ushort*)scrolls = scrolls[0];
            *(ushort*)&scrolls[2] = scrolls[2];
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x30, field_1 = 0x03, field_2 = 0xb767 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x1f, field_1 = 0x03, field_2 = 0xb767 });
            Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
            E->shitr_var_A = Low(Fn.Shitroid_Func_5);
            E->shitr_var_04 = 1;
        }
    }

    public static void Shitroid_Func_5(ushort k)  // 0xA9F02B
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        E->shitr_var_A = Low(Fn.Shitroid_Func_6);
        E->shitr_var_F = 464;
        Shitroid_Func_6(k);
    }

    public static void Shitroid_Func_6(ushort k)  // 0xA9F037
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            QueueMusic_Delayed8(5);
            E->shitr_var_A = Low(Fn.Shitroid_Func_7);
            Shitroid_Func_7(k);
        }
    }

    public static void Shitroid_Func_7(ushort k)  // 0xA9F049
    {
        Rect16U rect = new Rect16U { x = 584, y = 74, w = 1, h = 1 };
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0xF, rect.x, rect.y);
        if (Shitroid_Func_2(k, rect) == 0)
            Get_Shitroid(k)->shitr_var_A = Low(Fn.Shitroid_Func_8);
    }

    public static void Shitroid_Func_8(ushort k)  // 0xA9F06D
    {
        Enemy_Shitroid* E = Get_Shitroid(k + 64);
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0xF, E->@base.x_pos, (ushort)(E->@base.y_pos - 32));
        if ((Shitroid_Func_1(k, (ushort)(k + 64)) & 1) == 0)
            Get_Shitroid(k)->shitr_var_A = Low(Fn.Shitroid_Func_9);
    }

    public static void Shitroid_Func_9(ushort k)  // 0xA9F094
    {
        Enemy_Shitroid* E1 = Get_Shitroid(k + 64);
        if ((Shitroid_AccelerateTowardsPoint(k, 0x200, E1->@base.x_pos, (ushort)(E1->@base.y_pos - 32)) & 1) != 0)
        {
            Enemy_Shitroid* E = Get_Shitroid(k);
            E->shitr_var_B = 0;
            E->shitr_var_C = 0;
            E->@base.x_pos = E1->@base.x_pos;
            E->@base.y_pos = (ushort)(E1->@base.y_pos - 32);
            E->@base.current_instruction = addr_kShitroid_Ilist_F924;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->shitr_var_A = Low(Fn.Shitroid_Func_10);
            E->shitr_var_E = 1;
            E->shitr_parameter_2 = 0;
            E->shitr_var_F = 320;
        }
    }

    public static void Shitroid_Func_10(ushort k)  // 0xA9F0E6
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        int v2 = (E->@base.frame_counter & 6) >> 1;
        Enemy_Shitroid* E1 = Get_Shitroid(k + 64);
        E->@base.x_pos = (ushort)(E1->@base.x_pos + g_word_A993BB[v2]);
        E->@base.y_pos = (ushort)(E1->@base.y_pos + g_word_A993C3[v2] - 32);
        if (E->shitr_var_F-- == 1)
        {
            E->shitr_var_A = Low(Fn.Shitroid_Func_11);
            E->@base.current_instruction = addr_kShitroid_Ilist_F906;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            E->shitr_var_E = 10;
        }
    }

    public static void Shitroid_Func_11(ushort k)  // 0xA9F125
    {
        Get_Shitroid(0x40)->shitr_var_08 = 1;
        Enemy_Shitroid* E = Get_Shitroid(k);
        E->shitr_var_A = Low(Fn.Shitroid_Func_12);
        E->shitr_var_F = 192;
        Shitroid_Func_12(k);
    }

    public static void Shitroid_Func_12(ushort k)  // 0xA9F138
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0, E->@base.x_pos, 104);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            E->shitr_var_A = Low(Fn.Shitroid_Func_13);
            E->shitr_parameter_2 = 1;
            *(ushort*)scrolls |= 0x100;
            *(ushort*)&scrolls[2] |= 0x100;
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x30, field_1 = 0x03, field_2 = 0xb763 });
            SpawnHardcodedPlm(new SpawnHardcodedPlmArgs { field_0 = 0x1f, field_1 = 0x03, field_2 = 0xb763 });
        }
    }

    public static void Shitroid_Func_13(ushort k)  // 0xA9F180
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        ushort v2 = abs16((ushort)(E->@base.x_pos - samus_x_pos));
        ushort shitro_var_02;
        if (v2 >= 8)
        {
            shitro_var_02 = E->shitr_var_02;
            if (shitro_var_02 != 0)
                if ((--shitro_var_02 & 0x8000) != 0)
                    shitro_var_02 = 0;
        }
        else
            shitro_var_02 = (ushort)((v2 >= 8 ? 1 : 0) + E->shitr_var_02 + 2);
        E->shitr_var_02 = shitro_var_02;
        if (shitro_var_02 >= 0x100 || Sign16(samus_x_pos - 512))
            Get_Shitroid(cur_enemy_index)->shitr_var_A = Low(Fn.Shitroid_Func_14);
        else
        {
            ushort shitro_var_01 = E->shitr_var_01;
            ushort v5;
            if (shitro_var_01 != 0)
            {
                E->shitr_var_01 = (ushort)(shitro_var_01 - 1);
                v5 = samus_y_pos;
            }
            else
            {
                v5 = 80;
                if ((random_number & 0xFFF) >= 0xFE0)
                    E->shitr_var_01 = 32;
            }
            Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 0xA, samus_x_pos, v5);
        }
    }

    public static void Shitroid_Func_14(ushort k)  // 0xA9F1FA
    {
        Shitroid_Func_GraduallyAccelerateTowards0x400(k, 0xF, samus_x_pos, (ushort)(samus_y_pos - 32));
    }

    public static void Shitroid_Func_15(ushort k)  // 0xA9F20E
    {
        CallSomeSamusCode(0x12);
        Get_Shitroid(0)->shitr_var_A = Low(Fn.Shitroid_Func_16);
        Shitroid_Func_16(k);
    }

    public static void Shitroid_Func_16(ushort k)  // 0xA9F21B
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        if (samus_health < 2)
        {
            samus_x_speed_divisor = 0;
            bomb_counter = 0;
            E->shitr_var_A = Low(Fn.Shitroid_Func_17);
            E->shitr_var_B = 0;
            E->shitr_var_C = 0;
            Enemy_SetInstrList(k, addr_kShitroid_Ilist_F906);
            E->shitr_var_E = 10;
            CallSomeSamusCode(0x13);
            SomeMotherBrainScripts(0);
            E->shitr_var_04 = 0;
            QueueMusic_Delayed8(7);
        }
        else
        {
            cooldown_timer = 8;
            bomb_counter = 5;
            samus_x_speed_divisor = 2;
            if (!Sign16(samus_y_speed - 4))
                samus_y_speed = 2;
            int v2 = (E->@base.frame_counter & 6) >> 1;
            E->@base.x_pos = (ushort)(samus_x_pos + g_word_A993BB[v2]);
            E->@base.y_pos = (ushort)(samus_y_pos + g_word_A993C3[v2] - 20);
            Samus_DamageDueToShitroid();
        }
    }

    public static void Shitroid_Func_17(ushort k)  // 0xA9F2A2
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        E->shitr_var_A = Low(Fn.Shitroid_Func_18);
        E->shitr_var_F = 120;
        Shitroid_Func_18(k);
    }

    public static void Shitroid_Func_18(ushort k)  // 0xA9F2AE
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            E->shitr_var_A = Low(Fn.Shitroid_Func_19);
            E->shitr_var_F = 192;
            Shitroid_Func_19(k);
        }
    }

    public static void Shitroid_Func_19(ushort k)  // 0xA9F2C0
    {
        Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 0, samus_x_pos, 104);
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            QueueSfx2_Max6(0x7D);
            E->shitr_var_A = Low(Fn.Shitroid_Func_20);
            E->shitr_var_F = 88;
            E->@base.current_instruction = addr_kShitroid_Ilist_F924;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
            Shitroid_Func_20();
        }
    }

    public static void Shitroid_Func_20()  // 0xA9F2FB
    {
        Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 0, (ushort)(samus_x_pos - 64), 100);
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            E->shitr_var_A = Low(Fn.Shitroid_Func_21);
            E->shitr_var_F = 88;
            Shitroid_Func_21();
        }
    }

    public static void Shitroid_Func_21()  // 0xA9F324
    {
        Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 0, (ushort)(samus_x_pos + 96), 104);
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            E->shitr_var_A = Low(Fn.Shitroid_Func_24);
            E->shitr_var_F = 256;
            E->@base.current_instruction = addr_kShitroid_Ilist_F93A;
            E->@base.instruction_timer = 1;
            E->@base.timer = 0;
        }
    }

    public static void Shitroid_Func_22(ushort k)  // 0xA9F360
    {
        QueueSfx2_Max6(0x52);
        Get_Shitroid(k)->shitr_var_A = Low(Fn.Shitroid_Func_23);
        Shitroid_Func_23();
    }

    public static void Shitroid_Func_23()  // 0xA9F36D
    {
        Rect16U rect = new Rect16U { x = 0xff80, y = 64, w = 8, h = 8 };
        Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 0, rect.x, rect.y);
        if (Shitroid_Func_2(cur_enemy_index, rect) == 0)
        {
            Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
            E->shitr_var_B = 0;
            E->shitr_var_C = 0;
            E->@base.properties &= 0xdeff;
            E->shitr_var_A = Low(Fn.Shitroid_Func_3);
        }
    }

    public static void Shitroid_Func_24(ushort k)  // 0xA9F3A3
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        if ((--E->shitr_var_F & 0x8000) != 0)
        {
            SomeMotherBrainScripts(2);
            E->shitr_parameter_2 = 1;
            E->shitr_var_A = Low(Fn.Shitroid_Func_25);
            Shitroid_Func_25(k);
        }
        else
            Shitroid_Func_27(k);
    }

    public static void Shitroid_Func_25(ushort k)  // 0xA9F3BE
    {
        if ((Shitroid_Func_27(k) & 1) != 0)
            Shitroid_F3C4(k);
    }

    public static void Shitroid_F3C4(ushort k)  // 0xA9F3C4
    {
        Get_Shitroid(k)->shitr_var_A = Low(Fn.Shitroid_Func_22);
    }

    public static void Shitroid_Func_26(ushort k)  // 0xA9F3CB
    {
        if (Get_Shitroid(k)->shitr_var_A == Low(Fn.Shitroid_Func_25))
            Shitroid_F3C4(k);
    }

    public static byte Shitroid_Func_27(ushort k)  // 0xA9F3D4
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        ushort v2 = abs16((ushort)(E->@base.x_pos - samus_x_pos));
        ushort shitro_var_02;
        if (v2 >= 2)
        {
            shitro_var_02 = E->shitr_var_02;
            if (shitro_var_02 != 0)
                if ((--shitro_var_02 & 0x8000) != 0)
                    shitro_var_02 = 0;
        }
        else
            shitro_var_02 = (ushort)((v2 >= 2 ? 1 : 0) + E->shitr_var_02 + 2);
        E->shitr_var_02 = shitro_var_02;
        ushort shitro_var_01 = E->shitr_var_01;
        ushort v5;
        if (shitro_var_01 != 0)
        {
            E->shitr_var_01 = (ushort)(shitro_var_01 - 1);
            v5 = (ushort)(samus_y_pos - 18);
        }
        else
        {
            v5 = 80;
            if ((random_number & 0xFFF) >= 0xFE0)
                E->shitr_var_01 = 32;
        }
        Shitroid_Func_GraduallyAccelerateTowards0x400(cur_enemy_index, 8, samus_x_pos, v5);
        return (byte)(Get_Shitroid(cur_enemy_index)->shitr_var_02 >= 0x400 || Sign16(samus_x_pos - 128) ? 1 : 0);
    }

    public static void Shitroid_GraduallyAccelerateTowardsPt(ushort k, ushort j, ushort r18, ushort r20, ushort r26)  // 0xA9F46B
    {
        short v3;
        short v5;
        short v6;
        short shitr_var_C;
        short v9;
        ushort r24 = (ushort)g_byte_A9F56A[j];
        Shitroid_GraduallyAccelerateHoriz(k, r18, r24, r26);
        Enemy_Shitroid* E = Get_Shitroid(k);
        v3 = (short)(E->@base.y_pos - r20);
        if (v3 != 0)
            if (v3 >= 0)
            {
                ushort RegWord = SnesDivide((ushort)v3, (byte)r24);
                if (RegWord == 0)
                    RegWord = 1;
                ushort r22 = RegWord;
                shitr_var_C = (short)E->shitr_var_C;
                if (shitr_var_C >= 0)
                    shitr_var_C = (short)(shitr_var_C - 8 - r22);
                v9 = (short)(shitr_var_C - r22);
                if (Sign16(v9 + 1280))
                    v9 = -1280;
                E->shitr_var_C = (ushort)v9;
            }
            else
            {
                ushort v4 = SnesDivide((ushort)(r20 - E->@base.y_pos), (byte)r24);
                if (v4 == 0)
                    v4 = 1;
                ushort r22 = v4;
                v5 = (short)E->shitr_var_C;
                if (v5 < 0)
                    v5 += (short)(r22 + 8);
                v6 = (short)(r22 + v5);
                if (!Sign16(v6 - 1280))
                    v6 = 1280;
                E->shitr_var_C = (ushort)v6;
            }
    }

    public static void Shitroid_Func_GraduallyAccelerateTowards0x400(ushort k, ushort j, ushort r18, ushort r20)  // 0xA9F451
    {
        Shitroid_GraduallyAccelerateTowardsPt(k, j, r18, r20, 1024);
    }

    public static void Shitroid_GraduallyAccelerateTowards0x8(ushort k, ushort j, ushort r18, ushort r20)  // 0xA9F45F
    {
        Shitroid_GraduallyAccelerateTowardsPt(k, j, r18, r20, 8);
    }

    public static void Shitroid_GraduallyAccelerateTowards0x10(ushort k, ushort j, ushort r18, ushort r20)  // 0xA9F466
    {
        Shitroid_GraduallyAccelerateTowardsPt(k, j, r18, r20, 16);
    }

    public static void Shitroid_GraduallyAccelerateHoriz(ushort k, ushort r18, ushort r24, ushort r26)  // 0xA9F4E6
    {
        short v2;
        short v4;
        sbyte v5;
        short v7;
        short shitr_var_B;
        short v11;
        Enemy_Shitroid* E = Get_Shitroid(k);
        v2 = (short)(E->@base.x_pos - r18);
        if (v2 != 0)
            if (v2 >= 0)
            {
                ushort RegWord = SnesDivide((ushort)v2, (byte)r24);
                if (RegWord == 0)
                    RegWord = 1;
                ushort r22 = RegWord;
                shitr_var_B = (short)E->shitr_var_B;
                if (shitr_var_B >= 0)
                {
                    ushort v13 = E->shitr_var_B;
                    v5 = (sbyte)(Shitroid_CheckIfOnScreen(k) & 1);
                    ushort v10 = v13;
                    if (v5 != 0)
                        v10 = (ushort)(v13 - r26);
                    shitr_var_B = (short)(v10 - 8 - r22);
                }
                v11 = (short)(shitr_var_B - r22);
                if (Sign16(v11 + 2048))
                    v11 = -2048;
                E->shitr_var_B = (ushort)v11;
            }
            else
            {
                ushort v3 = SnesDivide((ushort)(r18 - E->@base.x_pos), (byte)r24);
                if (v3 == 0)
                    v3 = 1;
                ushort r22 = v3;
                v4 = (short)E->shitr_var_B;
                if (v4 < 0)
                {
                    ushort v12 = E->shitr_var_B;
                    v5 = (sbyte)(Shitroid_CheckIfOnScreen(k) & 1);
                    ushort v6 = v12;
                    if (v5 != 0)
                        v6 = (ushort)(r26 + v12);
                    v4 = (short)(r22 + v6 + 8);
                }
                v7 = (short)(r22 + v4);
                if (!Sign16(v7 - 2048))
                    v7 = 2048;
                E->shitr_var_B = (ushort)v7;
            }
    }

    public static byte Shitroid_CheckIfOnScreen(ushort k)  // 0xA9F57A
    {
        short y_pos;
        short v3;
        short x_pos;
        short v5;
        Enemy_Shitroid* E = Get_Shitroid(k);
        y_pos = (short)E->@base.y_pos;
        byte result = 1;
        if (y_pos >= 0)
        {
            v3 = (short)(y_pos + 96 - layer1_y_pos);
            if (v3 >= 0)
                if (Sign16(v3 - 416))
                {
                    x_pos = (short)E->@base.x_pos;
                    if (x_pos >= 0)
                    {
                        v5 = (short)(x_pos + 16 - layer1_x_pos);
                        if (v5 >= 0)
                            if (Sign16(v5 - 288))
                                return 0;
                    }
                }
        }
        return result;
    }

    public static byte Shitroid_AccelerateTowardsPoint(ushort k, ushort a, ushort r18, ushort r20)  // 0xA9F5A6
    {
        ushort R28 = 0;
        R28 += Shitroid_AccelerateTowardsX(k, r18, a);
        R28 += Shitroid_AccelerateTowardsY(k, r20, a);
        R28 >>= 1;
        return (byte)(R28 & 1);
    }

    public static ushort Shitroid_AccelerateTowardsY(ushort k, ushort r20, ushort r22)  // 0xA9F5B5
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        ushort result = 0;
        short v2 = (short)(E->@base.y_pos - r20);
        if (v2 == 0)
            ++result;
        else if (v2 >= 0)
        {
            ushort v7 = (ushort)(E->shitr_var_C - r22);
            if (Sign16(v7 + 1280))
                v7 = 0xfb00;
            E->shitr_var_C = v7;
            if ((short)(E->@base.y_pos + (sbyte)(v7 >> 8) - r20) <= 0)
            {
                E->shitr_var_C = 0;
                ++result;
            }
        }
        else
        {
            ushort v3 = (ushort)(r22 + E->shitr_var_C);
            if (!Sign16(v3 - 1280))
                v3 = 1280;
            E->shitr_var_C = v3;
            if ((short)(E->@base.y_pos + (sbyte)(v3 >> 8) - r20) >= 0)
            {
                E->shitr_var_C = 0;
                ++result;
            }
        }
        return result;
    }

    public static ushort Shitroid_AccelerateTowardsX(ushort k, ushort r18, ushort r22)  // 0xA9F615
    {
        Enemy_Shitroid* E = Get_Shitroid(k);
        ushort result = 0;
        if ((short)(E->@base.x_pos - r18) >= 0)
        {
            ushort v6 = (ushort)(E->shitr_var_B - r22);
            if (Sign16(v6 + 1280))
                v6 = 0xfb00;
            E->shitr_var_B = v6;
            if ((short)(E->@base.x_pos + (sbyte)(v6 >> 8) - r18) <= 0)
            {
                E->shitr_var_B = 0;
                ++result;
            }
        }
        else
        {
            ushort v2 = (ushort)(r22 + E->shitr_var_B);
            if (!Sign16(v2 - 1280))
                v2 = 1280;
            E->shitr_var_B = v2;
            if ((short)(E->@base.x_pos + (sbyte)(v2 >> 8) - r18) >= 0)
            {
                E->shitr_var_B = 0;
                ++result;
            }
        }
        return result;
    }

    public static void Shitroid_HandleNormalPalette()  // 0xA9F677
    {
        Shitroid_HandleCutscenePalette_Common(addr_word_A9F6D1, 330);
    }

    public static void Shitroid_HandleCutscenePalette()  // 0xA9F683
    {
        Shitroid_HandleCutscenePalette_Common(addr_word_A9F6D1, 490);
    }

    public static void Shitroid_HandleCutscenePalette_LowHealth()  // 0xA9F68F
    {
        Shitroid_HandleCutscenePalette_Common(addr_word_A9F711, 490);
    }

    public static void Shitroid_HandleCutscenePalette_Common(ushort r22, ushort r18)  // 0xA9F699
    {
        sbyte shitro_var_D_high;
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        shitro_var_D_high = (sbyte)(byte)(E->shitr_var_D >> 8);
        if (shitro_var_D_high != 0)
            Hi(ref E->shitr_var_D) = (byte)(shitro_var_D_high - 1);
        else
        {
            Hi(ref E->shitr_var_D) = (byte)E->shitr_var_E;
            byte v3 = (byte)((byte)E->shitr_var_D + 1 & 7);
            Lo(ref E->shitr_var_D) = v3;
            ushort v4 = Shitroid_HandleCrySoundEffect(cur_enemy_index, v3);
            WriteColorsToPalette(r18, 0xa9, (ushort)(r22 + 8 * v4), 4);
        }
    }

    public static ushort Shitroid_HandleCrySoundEffect(ushort k, ushort a)  // 0xA9F751
    {
        if (a == 5)
        {
            Enemy_Shitroid* E = Get_Shitroid(k);
            if (E->shitr_var_04 != 0)
            {
                ushort v3 = (ushort)(E->shitr_var_05 + 1);
                E->shitr_var_05 = v3;
                if (v3 >= 4)
                {
                    E->shitr_var_05 = 0;
                    ushort v4 = 114;
                    if (E->shitr_var_E < 0xA)
                        v4 = 120;
                    QueueSfx2_Max6(v4);
                }
            }
            return 5;
        }
        return a;
    }

    public static void Shitroid_Touch()  // 0xA9F789
    {
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        if (E->shitr_parameter_2 != 0)
        {
            Shitroid_Func_26(cur_enemy_index);
            if (samus_movement_type == 3 && !Sign16(samus_x_pos - 512))
            {
                ushort r18 = (byte)(0x80 - CalculateAngleFromXY((ushort)(samus_x_pos - E->@base.x_pos), (ushort)(samus_y_pos - E->@base.y_pos)) + 0x80);
                E->shitr_var_B += Math_MultBySin(0x40, r18);
                E->shitr_var_C += Math_MultByCos(0x40, r18);
            }
            else if (E->shitr_var_A == Low(Fn.Shitroid_Func_14))
            {
                if ((Shitroid_AccelerateTowardsPoint(cur_enemy_index, 0x200, samus_x_pos, (ushort)(samus_y_pos - 32)) & 1) != 0)
                {
                    E->@base.current_instruction = addr_kShitroid_Ilist_F924;
                    E->@base.instruction_timer = 1;
                    E->@base.timer = 0;
                    E->shitr_var_E = 1;
                    E->shitr_parameter_2 = 0;
                    E->shitr_var_B = 0;
                    E->shitr_var_C = 0;
                    E->shitr_var_A = Low(Fn.Shitroid_Func_15);
                }
            }
            else if (E->shitr_var_A == Low(Fn.Shitroid_Func_13))
                E->shitr_var_A = Low(Fn.Shitroid_Func_14);
        }
    }

    public static void Shitroid_Shot()  // 0xA9F842
    {
        Enemy_Shitroid* E = Get_Shitroid(cur_enemy_index);
        if (E->shitr_parameter_2 != 0)
        {
            Shitroid_Func_26(cur_enemy_index);
            ushort r18 = (byte)-CalculateAngleFromXY((ushort)(projectile_x_pos[0] - E->@base.x_pos), (ushort)(projectile_y_pos[0] - E->@base.y_pos));
            ushort v1 = (ushort)(8 * projectile_damage[collision_detection_index]);
            if (v1 >= 0xF0)
                v1 = 240;
            E->shitr_var_B += Math_MultBySin(v1, r18);
            E->shitr_var_C += Math_MultByCos(v1, r18);
        }
    }

    public static ushort* Shitroid_Instr_3(ushort k, ushort* jp)  // 0xA9F920
    {
        return (ushort*)(nuint)(addr_kShitroid_Ilist_F90E);
    }

    public static ushort* Shitroid_Instr_4(ushort k, ushort* jp)  // 0xA9F936
    {
        return (ushort*)(nuint)(addr_kShitroid_Ilist_F924);
    }

    public static ushort* Shitroid_Instr_6(ushort k, ushort* jp)  // 0xA9F990
    {
        return (ushort*)(nuint)(addr_kShitroid_Ilist_F93A);
    }

    public static ushort* Shitroid_Instr_5(ushort k, ushort* jp)  // 0xA9F994
    {
        if ((random_number & 0x8000) == 0)
            return (ushort*)(nuint)(jp[0]);
        QueueSfx2_Max6(0x52);
        return jp + 1;
    }
}
