using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>
/// What only a patched game asks for: what the original has and never uses, so that sm left it out; and what to do where the patch
/// has a program of its own, which is not here.
/// </summary>
internal static class GamePatch
{
    /// <summary>A room's condition that the game's own C# does not have.</summary>
    /// <param name="at">Where it is, in bank 8F.</param>
    /// <returns>The next one's place; 0: the state is chosen.</returns>
    public static ushort StateSelect(ushort condition, ushort at)
    {
        ushort says = (ushort)(at + 2);
        switch (condition)
        {
            case 0xE5EB:   // the door it is entered by
                return door_def_ptr == RomWord(0x8F, says) ? GameCode.RoomDefStateSelect_Finish(RomWord(0x8F, says + 2)) : (ushort)(says + 4);
            case 0xE640:   // the Morph Ball
                return (collected_items & 4) != 0 ? GameCode.RoomDefStateSelect_Finish(RomWord(0x8F, says)) : (ushort)(says + 2);
            case 0xE678:   // the Speed Booster
                return (collected_items & 0x2000) != 0 ? GameCode.RoomDefStateSelect_Finish(RomWord(0x8F, says)) : (ushort)(says + 2);
        }
        // The patch's own. How long it is is not known: on to the room's usual state
        for (int i = says; i < at + 64 && i < 0xFFE4; i++)
            if (RomWord(0x8F, i) == 0xE5E6)
                return (ushort)i;
        return 0;
    }
}
