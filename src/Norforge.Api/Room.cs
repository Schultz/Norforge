using Norforge.SuperMetroid;

namespace Norforge.Api;

public enum Area { Crateria, Brinstar, Norfair, WreckedShip, Maridia, Tourian, Ceres, Debug }

/// <summary>What fills or crosses the room.</summary>
public enum RoomEffect { None, Lava, Acid, Water, Spores, Rain, Fog, Other }

public enum BlockKind
{
    Air, Slope, SpikeAir, SpecialAir, ShotAir, ExtendsSideways, Unused, BombAir, Solid, Door, Spike, Crumble, Shot, ExtendsUpDown, Grapple, Bomb,
}

/// <param name="X">The middle of its opening.</param>
/// <param name="FacesLeft">On the room's right side: one comes out of it to the left. Not for those in floors and ceilings.</param>
/// <param name="Upright">In a wall, not in a floor or a ceiling.</param>
public readonly record struct RoomDoor(int X, int Y, bool FacesLeft, bool Upright);

public sealed unsafe class Room
{
    internal Room() { }

    /// <summary>Its number in the game: where the ROM describes it (0x91F8 for the landing site).</summary>
    public int Id => Ram.room_ptr;
    public Area Area => (Area)Math.Min((int)Ram.area_index, 7);
    /// <summary>In blocks of 16 pixels.</summary>
    public int WidthInBlocks => Ram.room_width_in_blocks;
    public int HeightInBlocks => Ram.room_height_in_blocks;

    public RoomEffect Effect => Ram.fx_type switch
    {
        0 => RoomEffect.None, 2 => RoomEffect.Lava, 4 => RoomEffect.Acid, 6 => RoomEffect.Water, 8 => RoomEffect.Spores,
        10 => RoomEffect.Rain, 12 => RoomEffect.Fog, _ => RoomEffect.Other,
    };
    /// <summary>The surface of the lava, the acid or the water; null when there is none.</summary>
    public int? LiquidY => Effect is RoomEffect.Lava or RoomEffect.Acid && (Ram.lava_acid_y_pos & 0x8000) == 0 ? Ram.lava_acid_y_pos
        : Effect == RoomEffect.Water && (Ram.fx_y_pos & 0x8000) == 0 ? Ram.fx_y_pos : null;

    /// <summary>The kind of a block, those that extend another as the one they extend. Outside of the room: solid.</summary>
    public BlockKind BlockAt(int column, int row)
    {
        int width = WidthInBlocks, height = HeightInBlocks;
        for (int i = 0; i < 8; i++)
        {
            if ((uint)column >= (uint)width || (uint)row >= (uint)height)
                return BlockKind.Solid;
            int at = row * width + column;
            if (at >= 0x3200)
                return BlockKind.Solid;
            var kind = (BlockKind)(Ram.level_data[at] >> 12);
            int by = (sbyte)Ram.BTS[at];
            if (by == 0 || kind is not (BlockKind.ExtendsSideways or BlockKind.ExtendsUpDown))
                return kind;
            if (kind == BlockKind.ExtendsSideways) column += by;
            else row += by;
        }
        return BlockKind.Solid;
    }

    /// <summary>A block that nothing goes through as long as it is there: walls, but also those that a shot or a bomb breaks.</summary>
    public bool IsSolid(int column, int row) => BlockAt(column, row) is BlockKind.Solid or BlockKind.Door or BlockKind.Spike
        or BlockKind.Crumble or BlockKind.Shot or BlockKind.Grapple or BlockKind.Bomb;

    /// <summary>The room's doors, looked for once.</summary>
    public IReadOnlyList<RoomDoor> Doors
    {
        get
        {
            if (_doorsOf != Id)
                FindDoors();
            return _doors;
        }
    }
    private readonly List<RoomDoor> _doors = [];
    private int _doorsOf = -1;
    internal void Forget() => _doorsOf = -1;

    private void FindDoors()
    {
        _doorsOf = Id;
        _doors.Clear();
        int width = WidthInBlocks, height = HeightInBlocks;
        for (int row = 0; row < height; row++)
            for (int column = 0; column < width; column++)
            {
                // A run of four door blocks, from its first
                if (!Door(column, row))
                    continue;
                if (!Door(column, row - 1) && Door(column, row + 3) && !Door(column + 3, row))
                    _doors.Add(new(column * 16 + 8, row * 16 + 32, column % 16 >= 8, true));
                else if (!Door(column - 1, row) && Door(column + 3, row) && !Door(column, row - 1))
                    _doors.Add(new(column * 16 + 32, row * 16 + 8, false, false));
            }
        bool Door(int c, int r) => (uint)c < (uint)width && (uint)r < (uint)height && r * width + c < 0x3200
            && Ram.level_data[r * width + c] >> 12 == (int)BlockKind.Door;
    }
}
