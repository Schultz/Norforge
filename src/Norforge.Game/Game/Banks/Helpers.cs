// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    public static ushort abs16(ushort t)
    {
        return (ushort)(Sign16(t) ? -t : t);
    }

    public static ushort swap16(ushort v)
    {
        return (ushort)(v << 8 | v >> 8);
    }

    public static bool __CFADD__uint16(ushort x, ushort y)
    {
        return x > (ushort)(x + y);
    }

    public static bool __CFADD__uint8(byte x, byte y)
    {
        return x > (byte)(x + y);
    }

    public static void SetHiLo(ushort* hi, ushort* lo, uint t)
    {
        *lo = (ushort)t;
        *hi = (ushort)(t >> 16);
    }

    public static void AddToHiLo(ushort* hi, ushort* lo, uint v)
    {
        uint t = (uint)(*lo + (*hi << 16)) + v;
        *lo = (ushort)t;
        *hi = (ushort)(t >> 16);
    }

    public static OamEnt* gOamEnt(int v)
    {
        return (OamEnt*)&g_ram[0x370 + v];
    }

    public static VramWriteEntry* gVramWriteEntry(int a)
    {
        return (VramWriteEntry*)&g_ram[0xd0 + a];
    }

    public static DoorDef* get_DoorDef(ushort a)
    {
        return (DoorDef*)RomPtr((uint)(0x830000 | a));
    }

    public static RoomDefHeader* get_RoomDefHeader(ushort a)
    {
        return (RoomDefHeader*)RomPtr((uint)(0x8F0000 | a));
    }

    public static RoomDefRoomstate* get_RoomDefRoomstate(ushort a)
    {
        return (RoomDefRoomstate*)RomPtr((uint)(0x8F0000 | a));
    }

    public static TileSet* get_TileSet(ushort a)
    {
        return (TileSet*)RomPtr((uint)(0x8F0000 | a));
    }

    public static EnemyDef* get_EnemyDef_A2(ushort a)
    {
        return (EnemyDef*)RomPtr((uint)(0xA00000 | a));
    }

    public static EnemyTileset* get_EnemyTileset(ushort a)
    {
        return (EnemyTileset*)RomPtr((uint)(0xB40000 | a));
    }

    public static RoomPlmEntry* get_RoomPlmEntry(ushort a)
    {
        return (RoomPlmEntry*)RomPtr((uint)(0x8F0000 | a));
    }

    public static EprojDef* get_EprojDef(ushort a)
    {
        return (EprojDef*)RomPtr((uint)(0x860000 | a));
    }

    public static Vulnerability* get_Vulnerability(ushort a)
    {
        return (Vulnerability*)RomPtr((uint)(0xB40000 | a));
    }

    public static ExtendedSpriteMap* get_ExtendedSpriteMap(byte db, ushort a)
    {
        return (ExtendedSpriteMap*)RomPtr((uint)(db << 16 | a));
    }

    public static PoseEntry* get_PoseEntry(ushort a)
    {
        return (PoseEntry*)RomPtr((uint)(0x910000 | a));
    }

    public static ProjectileDataTable* get_ProjectileDataTable(ushort a)
    {
        return (ProjectileDataTable*)RomPtr((uint)(0x930000 | a));
    }

    public static DemoInputObject* get_DemoInputObject(ushort a)
    {
        return (DemoInputObject*)RomPtr((uint)(0x910000 | a));
    }

    public static DemoRoomData* get_DemoRoomData(ushort a)
    {
        return (DemoRoomData*)RomPtr((uint)(0x820000 | a));
    }

    public static DemoSetDef* get_DemoSetDef(ushort a)
    {
        return (DemoSetDef*)RomPtr((uint)(0x910000 | a));
    }

    public static EnemyPopulation* get_EnemyPopulation(byte db, ushort a)
    {
        return (EnemyPopulation*)RomPtr((uint)(db << 16 | a));
    }

    public static FxDef* get_FxDef(ushort a)
    {
        return (FxDef*)RomPtr((uint)(0x830000 | a));
    }

    public static LoadBg_E* get_LoadBg_E(ushort a)
    {
        return (LoadBg_E*)RomPtr((uint)(0x8F0000 | a));
    }

    public static ProjectileInstr* get_ProjectileInstr(ushort a)
    {
        return (ProjectileInstr*)RomPtr((uint)(0x930000 | a));
    }

    public static PlmHeader_Size4* get_PlmHeader_Size4(ushort a)
    {
        return (PlmHeader_Size4*)RomPtr((uint)(0x840000 | a));
    }

    public static PlmHeader_Size6* get_PlmHeader_Size6(ushort a)
    {
        return (PlmHeader_Size6*)RomPtr((uint)(0x840000 | a));
    }

    public static RoomDefStateSelect_E6E5_Finish* get_RoomDefStateSelect_E6E5_Finish(ushort a)
    {
        return (RoomDefStateSelect_E6E5_Finish*)RomPtr((uint)(0x8F0000 | a));
    }

    public static SamusSpeedTableEntry* get_SamusSpeedTableEntry(ushort a)
    {
        return (SamusSpeedTableEntry*)RomPtr((uint)(0x900000 | a));
    }

    public static SamusTileAnimationDefs* get_SamusTileAnimationDefs(ushort a)
    {
        return (SamusTileAnimationDefs*)RomPtr((uint)(0x920000 | a));
    }

    public static Mode7ObjectDef* get_Mode7ObjectDef(ushort a)
    {
        return (Mode7ObjectDef*)RomPtr((uint)(0x8B0000 | a));
    }

    public static Ram7800_Default* gRam7800_Default(ushort a)
    {
        return (Ram7800_Default*)&g_ram[0x7800 + a];
    }

    public static EnemyData* gEnemyData(int o)
    {
        return (EnemyData*)(g_ram + 0xF78 + o);
    }

    public static EnemySpawnData* gEnemySpawnData(int o)
    {
        return (EnemySpawnData*)(g_ram + 0x7000 + o);
    }

    public static ExtraEnemyRam7800* gExtraEnemyRam7800(int o)
    {
        return (ExtraEnemyRam7800*)(g_ram + 0x7800 + o);
    }

    public static ExtraEnemyRam8000* gExtraEnemyRam8000(int o)
    {
        return (ExtraEnemyRam8000*)(g_ram + 0x8000 + o);
    }

    public static Ram8000_Default* gRam8000_Default(int o)
    {
        return (Ram8000_Default*)(g_ram + 0x8000 + o);
    }

    public static Ram8800_Default* gRam8800_Default(int o)
    {
        return (Ram8800_Default*)(g_ram + 0x8800 + o);
    }

    public static Enemy_Bang* Get_Bang(int o)
    {
        return (Enemy_Bang*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Beetom* Get_Beetom(int o)
    {
        return (Enemy_Beetom*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Botwoon* Get_Botwoon(int o)
    {
        return (Enemy_Botwoon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Boulder* Get_Boulder(int o)
    {
        return (Enemy_Boulder*)(g_ram + 0xF78 + o);
    }

    public static Enemy_BouncingGoofball* Get_BouncingGoofball(int o)
    {
        return (Enemy_BouncingGoofball*)(g_ram + 0xF78 + o);
    }

    public static Enemy_CeresDoor* Get_CeresDoor(int o)
    {
        return (Enemy_CeresDoor*)(g_ram + 0xF78 + o);
    }

    public static Enemy_CeresRidley* Get_CeresRidley(int o)
    {
        return (Enemy_CeresRidley*)(g_ram + 0xF78 + o);
    }

    public static Enemy_CeresSteam* Get_CeresSteam(int o)
    {
        return (Enemy_CeresSteam*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Crocomire* Get_Crocomire(int o)
    {
        return (Enemy_Crocomire*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Dachora* Get_Dachora(int o)
    {
        return (Enemy_Dachora*)(g_ram + 0xF78 + o);
    }

    public static Enemy_DeadEnemy* Get_DeadEnemy(int o)
    {
        return (Enemy_DeadEnemy*)(g_ram + 0xF78 + o);
    }

    public static Enemy_DeadMonsters* Get_DeadMonsters(int o)
    {
        return (Enemy_DeadMonsters*)(g_ram + 0xF78 + o);
    }

    public static Enemy_DeadSidehopper* Get_DeadSidehopper(int o)
    {
        return (Enemy_DeadSidehopper*)(g_ram + 0xF78 + o);
    }

    public static Enemy_DeadTorizo* Get_DeadTorizo(int o)
    {
        return (Enemy_DeadTorizo*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Draygon* Get_Draygon(int o)
    {
        return (Enemy_Draygon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Elevator* Get_Elevator(int o)
    {
        return (Enemy_Elevator*)(g_ram + 0xF78 + o);
    }

    public static Enemy_EscapeDachora* Get_EscapeDachora(int o)
    {
        return (Enemy_EscapeDachora*)(g_ram + 0xF78 + o);
    }

    public static Enemy_EscapeEtecoon* Get_EscapeEtecoon(int o)
    {
        return (Enemy_EscapeEtecoon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Etecoon* Get_Etecoon(int o)
    {
        return (Enemy_Etecoon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_FakeKraid* Get_FakeKraid(int o)
    {
        return (Enemy_FakeKraid*)(g_ram + 0xF78 + o);
    }

    public static Enemy_FireFlea* Get_FireFlea(int o)
    {
        return (Enemy_FireFlea*)(g_ram + 0xF78 + o);
    }

    public static Enemy_FireGeyser* Get_FireGeyser(int o)
    {
        return (Enemy_FireGeyser*)(g_ram + 0xF78 + o);
    }

    public static Enemy_FireZoomer* Get_FireZoomer(int o)
    {
        return (Enemy_FireZoomer*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Flies* Get_Flies(int o)
    {
        return (Enemy_Flies*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Fune* Get_Fune(int o)
    {
        return (Enemy_Fune*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Gripper* Get_Gripper(int o)
    {
        return (Enemy_Gripper*)(g_ram + 0xF78 + o);
    }

    public static Enemy_GunshipBottom* Get_GunshipBottom(int o)
    {
        return (Enemy_GunshipBottom*)(g_ram + 0xF78 + o);
    }

    public static Enemy_GunshipTop* Get_GunshipTop(int o)
    {
        return (Enemy_GunshipTop*)(g_ram + 0xF78 + o);
    }

    public static Enemy_HirisingSlowfalling* Get_HirisingSlowfalling(int o)
    {
        return (Enemy_HirisingSlowfalling*)(g_ram + 0xF78 + o);
    }

    public static Enemy_HorizontalShootableShutter* Get_HorizontalShootableShutter(int o)
    {
        return (Enemy_HorizontalShootableShutter*)(g_ram + 0xF78 + o);
    }

    public static Enemy_JetPowerRipper* Get_JetPowerRipper(int o)
    {
        return (Enemy_JetPowerRipper*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Kago* Get_Kago(int o)
    {
        return (Enemy_Kago*)(g_ram + 0xF78 + o);
    }

    public static Enemy_KiHunter* Get_KiHunter(int o)
    {
        return (Enemy_KiHunter*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Kraid* Get_Kraid(int o)
    {
        return (Enemy_Kraid*)(g_ram + 0xF78 + o);
    }

    public static Enemy_LavaSeahorse* Get_LavaSeahorse(int o)
    {
        return (Enemy_LavaSeahorse*)(g_ram + 0xF78 + o);
    }

    public static Enemy_LavaquakeRocks* Get_LavaquakeRocks(int o)
    {
        return (Enemy_LavaquakeRocks*)(g_ram + 0xF78 + o);
    }

    public static Enemy_LowerNorfairRio* Get_LowerNorfairRio(int o)
    {
        return (Enemy_LowerNorfairRio*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaBeybladeTurtle* Get_MaridiaBeybladeTurtle(int o)
    {
        return (Enemy_MaridiaBeybladeTurtle*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaFish* Get_MaridiaFish(int o)
    {
        return (Enemy_MaridiaFish*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaFloater* Get_MaridiaFloater(int o)
    {
        return (Enemy_MaridiaFloater*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaLargeSnail* Get_MaridiaLargeSnail(int o)
    {
        return (Enemy_MaridiaLargeSnail*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaPuffer* Get_MaridiaPuffer(int o)
    {
        return (Enemy_MaridiaPuffer*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaRefillCandy* Get_MaridiaRefillCandy(int o)
    {
        return (Enemy_MaridiaRefillCandy*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaSnail* Get_MaridiaSnail(int o)
    {
        return (Enemy_MaridiaSnail*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaSpikeyShell* Get_MaridiaSpikeyShell(int o)
    {
        return (Enemy_MaridiaSpikeyShell*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MaridiaTurtle* Get_MaridiaTurtle(int o)
    {
        return (Enemy_MaridiaTurtle*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Metalee* Get_Metalee(int o)
    {
        return (Enemy_Metalee*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Metroid* Get_Metroid(int o)
    {
        return (Enemy_Metroid*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MiniCrocomire* Get_MiniCrocomire(int o)
    {
        return (Enemy_MiniCrocomire*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MiniDraygon* Get_MiniDraygon(int o)
    {
        return (Enemy_MiniDraygon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MiniMaridiaBeybladeTurtle* Get_MiniMaridiaBeybladeTurtle(int o)
    {
        return (Enemy_MiniMaridiaBeybladeTurtle*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MiniMaridiaTurtle* Get_MiniMaridiaTurtle(int o)
    {
        return (Enemy_MiniMaridiaTurtle*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Mochtroid* Get_Mochtroid(int o)
    {
        return (Enemy_Mochtroid*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MorphBallEye* Get_MorphBallEye(int o)
    {
        return (Enemy_MorphBallEye*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MotherBomb* Get_MotherBomb(int o)
    {
        return (Enemy_MotherBomb*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MotherBrain* Get_MotherBrain(int o)
    {
        return (Enemy_MotherBrain*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MotherBrainBody* Get_MotherBrainBody(int o)
    {
        return (Enemy_MotherBrainBody*)(g_ram + 0xF78 + o);
    }

    public static Enemy_MotherBrainsTubesFalling* Get_MotherBrainsTubesFalling(int o)
    {
        return (Enemy_MotherBrainsTubesFalling*)(g_ram + 0xF78 + o);
    }

    public static Enemy_NorfairErraticFireball* Get_NorfairErraticFireball(int o)
    {
        return (Enemy_NorfairErraticFireball*)(g_ram + 0xF78 + o);
    }

    public static Enemy_NorfairLavaMan* Get_NorfairLavaMan(int o)
    {
        return (Enemy_NorfairLavaMan*)(g_ram + 0xF78 + o);
    }

    public static Enemy_NorfairLavajumpingEnemy* Get_NorfairLavajumpingEnemy(int o)
    {
        return (Enemy_NorfairLavajumpingEnemy*)(g_ram + 0xF78 + o);
    }

    public static Enemy_NorfairRio* Get_NorfairRio(int o)
    {
        return (Enemy_NorfairRio*)(g_ram + 0xF78 + o);
    }

    public static Enemy_NuclearWaffle* Get_NuclearWaffle(int o)
    {
        return (Enemy_NuclearWaffle*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Phantoon* Get_Phantoon(int o)
    {
        return (Enemy_Phantoon*)(g_ram + 0xF78 + o);
    }

    public static Enemy_PipeBug* Get_PipeBug(int o)
    {
        return (Enemy_PipeBug*)(g_ram + 0xF78 + o);
    }

    public static Enemy_PlatformThatFallsWithSamus* Get_PlatformThatFallsWithSamus(int o)
    {
        return (Enemy_PlatformThatFallsWithSamus*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Reflec* Get_Reflec(int o)
    {
        return (Enemy_Reflec*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Ridley* Get_Ridley(int o)
    {
        return (Enemy_Ridley*)(g_ram + 0xF78 + o);
    }

    public static Enemy_RidleysExplosion* Get_RidleysExplosion(int o)
    {
        return (Enemy_RidleysExplosion*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Rinka* Get_Rinka(int o)
    {
        return (Enemy_Rinka*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Rio* Get_Rio(int o)
    {
        return (Enemy_Rio*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Ripper* Get_Ripper(int o)
    {
        return (Enemy_Ripper*)(g_ram + 0xF78 + o);
    }

    public static Enemy_RisingFallingPlatform* Get_RisingFallingPlatform(int o)
    {
        return (Enemy_RisingFallingPlatform*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Roach* Get_Roach(int o)
    {
        return (Enemy_Roach*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Shaktool* Get_Shaktool(int o)
    {
        return (Enemy_Shaktool*)(g_ram + 0xF78 + o);
    }

    public static Enemy_ShitroidInCutscene* Get_ShitdroidInCutscene(int o)
    {
        return (Enemy_ShitroidInCutscene*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Shitroid* Get_Shitroid(int o)
    {
        return (Enemy_Shitroid*)(g_ram + 0xF78 + o);
    }

    public static Enemy_ShitroidInCutscene* Get_ShitroidInCutscene(int o)
    {
        return (Enemy_ShitroidInCutscene*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Sidehopper* Get_Sidehopper(int o)
    {
        return (Enemy_Sidehopper*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Skree* Get_Skree(int o)
    {
        return (Enemy_Skree*)(g_ram + 0xF78 + o);
    }

    public static Enemy_SpacePirates* Get_SpacePirates(int o)
    {
        return (Enemy_SpacePirates*)(g_ram + 0xF78 + o);
    }

    public static Enemy_SpikeShootingPlant* Get_SpikeShootingPlant(int o)
    {
        return (Enemy_SpikeShootingPlant*)(g_ram + 0xF78 + o);
    }

    public static Enemy_SpikeyPlatform* Get_SpikeyPlatform(int o)
    {
        return (Enemy_SpikeyPlatform*)(g_ram + 0xF78 + o);
    }

    public static Enemy_SporeSpawn* Get_SporeSpawn(int o)
    {
        return (Enemy_SporeSpawn*)(g_ram + 0xF78 + o);
    }

    public static Enemy_StoneZoomer* Get_StoneZoomer(int o)
    {
        return (Enemy_StoneZoomer*)(g_ram + 0xF78 + o);
    }

    public static Enemy_ThinHoppingBlobs* Get_ThinHoppingBlobs(int o)
    {
        return (Enemy_ThinHoppingBlobs*)(g_ram + 0xF78 + o);
    }

    public static Enemy_TimedShutter* Get_TimedShutter(int o)
    {
        return (Enemy_TimedShutter*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Torizo* Get_Torizo(int o)
    {
        return (Enemy_Torizo*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WalkingLavaSeahorse* Get_WalkingLavaSeahorse(int o)
    {
        return (Enemy_WalkingLavaSeahorse*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Waver* Get_Waver(int o)
    {
        return (Enemy_Waver*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WreckedShipGhost* Get_WreckedShipGhost(int o)
    {
        return (Enemy_WreckedShipGhost*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WreckedShipOrangeZoomer* Get_WreckedShipOrangeZoomer(int o)
    {
        return (Enemy_WreckedShipOrangeZoomer*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WreckedShipOrbs* Get_WreckedShipOrbs(int o)
    {
        return (Enemy_WreckedShipOrbs*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WreckedShipRobot* Get_WreckedShipRobot(int o)
    {
        return (Enemy_WreckedShipRobot*)(g_ram + 0xF78 + o);
    }

    public static Enemy_WreckedShipSpark* Get_WreckedShipSpark(int o)
    {
        return (Enemy_WreckedShipSpark*)(g_ram + 0xF78 + o);
    }

    public static Enemy_YappingMaw* Get_YappingMaw(int o)
    {
        return (Enemy_YappingMaw*)(g_ram + 0xF78 + o);
    }

    public static Enemy_Zebetites* Get_Zebetites(int o)
    {
        return (Enemy_Zebetites*)(g_ram + 0xF78 + o);
    }
}
