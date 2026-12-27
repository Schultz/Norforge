using Norforge.Api.Loading;
using Norforge.SuperMetroid;

namespace Norforge.Api;

/// <summary>The game, for mods. Places are in pixels from the room's top left corner; <see cref="Camera"/> says what the screen shows.</summary>
public static class Game
{
    public static GameEvents Events { get; } = new();
    public static Samus Samus { get; } = new();
    /// <summary>The room Samus is in. Only of use when <see cref="InRoom"/>.</summary>
    public static Room Room { get; } = new();
    public static Lights Lights { get; } = new();
    /// <summary>Where the game shows a button, and which one that is on the player's controller.</summary>
    public static ButtonPrompts Prompts { get; } = new();
    public static GameMemory Memory { get; } = new();
    /// <summary>The levels, tiles, palettes, sounds: to read, or to replace.</summary>
    public static Assets Assets { get; } = new();

    internal static ScreenPictures Screen { get; } = new();

    /// <summary>The enemies in the room.</summary>
    public static IEnumerable<Enemy> Enemies
    {
        get
        {
            for (int i = 0; i < Enemy.Count; i++)
                if (new Enemy(i) is { Exists: true } enemy)
                    yield return enemy;
        }
    }

    /// <summary>Samus's shots and bombs, with their explosions.</summary>
    public static IEnumerable<Shot> Shots
    {
        get
        {
            for (int i = 0; i < Shot.Count; i++)
                if (new Shot(i) is { Exists: true } shot)
                    yield return shot;
        }
    }

    /// <summary>What the enemies and the room send out: their shots, but also dust, drops, pieces.</summary>
    public static IEnumerable<EnemyShot> EnemyShots
    {
        get
        {
            for (int i = 0; i < EnemyShot.Count; i++)
                if (new EnemyShot(i) is { Exists: true } shot)
                    yield return shot;
        }
    }

    public static GameStep Step => Ram.game_state switch
    {
        0 or 1 => GameStep.Title,
        2 or 4 or 5 => GameStep.Menu,
        3 or 6 or 31 or 40 => GameStep.Loading,
        7 or 8 or 27 or 32 or 35 or 36 => GameStep.Playing,
        9 or 10 or 11 => GameStep.Door,
        12 or 18 => GameStep.Pausing,
        >= 13 and <= 17 => GameStep.Paused,
        >= 19 and <= 26 => GameStep.Dying,
        42 => GameStep.Demo,
        _ => GameStep.Cinematic,
    };

    /// <summary>The picture shows a room: played, in a demo, through a door, or fading to or from the pause screen.</summary>
    public static bool InRoom => Step is GameStep.Playing or GameStep.Door or GameStep.Pausing or GameStep.Demo;

    /// <summary>A message is over the picture: an item found, a save.</summary>
    public static bool MessageShown => Ram.message_box_index != 0;

    /// <summary>The place in the room of the screen's top left corner.</summary>
    public static (int X, int Y) Camera => ((short)Ram.layer1_x_pos - View.Origin, (short)Ram.layer1_y_pos);
    /// <summary>Of the screen, in the game's pixels: 256, more in widescreen. It is always 224 high.</summary>
    public static int ScreenWidth => View.Width;
}

public enum GameStep { Title, Menu, Loading, Playing, Door, Pausing, Paused, Dying, Demo, Cinematic }

/// <summary>The controller's, as the console has them.</summary>
[Flags]
public enum Buttons
{
    None = 0, B = 1, Y = 2, Select = 4, Start = 8, Up = 0x10, Down = 0x20, Left = 0x40, Right = 0x80,
    A = 0x100, X = 0x200, L = 0x400, R = 0x800,
}

/// <summary>
/// The console's 128 KB of memory, for what the API has no name for. Addresses are from 0 to 0x1FFFF (0x7E0000 is 0).
/// </summary>
public sealed unsafe class GameMemory
{
    internal GameMemory() { }

    public byte this[int address]
    {
        get => *At(address, 1);
        set { Gameplay.Change(); *At(address, 1) = value; }
    }
    public ushort Word(int address) => *(ushort*)At(address, 2);
    public void SetWord(int address, int value) { Gameplay.Change(); *(ushort*)At(address, 2) = (ushort)value; }

    private static byte* At(int address, int size) =>
        address >= 0 && address <= 0x20000 - size ? Rtl.g_ram + address
        : throw new ArgumentOutOfRangeException(nameof(address), $"0x{address:X} is not in the console's memory");
}
