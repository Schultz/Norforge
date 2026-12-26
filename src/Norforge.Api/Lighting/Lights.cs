namespace Norforge.Api;

/// <summary>A color of light: 1 is full. More than 1 is allowed for what is very bright.</summary>
public readonly record struct LightColor(float R, float G, float B)
{
    public static LightColor White => new(1, 1, 1);
    public static LightColor Black => default;

    /// <summary>"#FFD090".</summary>
    public static LightColor FromHex(string hex)
    {
        int c = Convert.ToInt32(hex.TrimStart('#'), 16);
        return new((c >> 16 & 0xff) / 255f, (c >> 8 & 0xff) / 255f, (c & 0xff) / 255f);
    }

    public static LightColor operator *(LightColor c, float k) => new(c.R * k, c.G * k, c.B * k);
    public static LightColor operator +(LightColor a, LightColor b) => new(a.R + b.R, a.G + b.G, a.B + b.B);
    public LightColor MixedWith(LightColor other, float part) => this * (1 - part) + other * part;
}

/// <summary>A light in the room, for one frame.</summary>
/// <param name="X">In pixels from the room's left, as everything of <see cref="Game"/>.</param>
/// <param name="Radius">Where it ends, in pixels; it is at its strongest in the middle.</param>
public readonly record struct Light(float X, float Y, float Radius, LightColor Color)
{
    /// <summary>For a beam: which way, in degrees, 0 to the right, 90 down.</summary>
    public float Direction { get; init; }
    /// <summary>How wide the beam opens, in degrees; 360: all around.</summary>
    public float Spread { get; init; } = 360;
    /// <summary>How much of it is seen in the air itself, over what it lights: 0 none, 1 as bright as the light.</summary>
    public float Haze { get; init; } = 0;
    /// <summary>The room's walls stop it.</summary>
    public bool Shadows { get; init; } = true;
}

/// <summary>
/// The light in the room, set anew each frame in <see cref="GameEvents.Lighting"/>: how dark it is where nothing lights,
/// and the lights. Where no mod sets anything the picture is the game's own. The energy, the map and messages stay lit.
/// </summary>
public sealed class Lights
{
    internal readonly List<Light> All = [];

    internal Lights() => Reset();

    /// <summary>What walls and floors have of light without any lamp. White: as the game draws them.</summary>
    public LightColor Walls { get; set; }
    /// <summary>The same for what is behind them.</summary>
    public LightColor Background { get; set; }
    /// <summary>The same for Samus, enemies, shots.</summary>
    public LightColor Sprites { get; set; }

    /// <summary>All three at once.</summary>
    public void SetAmbient(LightColor color) => Walls = Background = Sprites = color;

    public void Add(Light light) => All.Add(light);

    internal bool Used => All.Count > 0 || Walls != LightColor.White || Background != LightColor.White || Sprites != LightColor.White;

    internal void Reset()
    {
        All.Clear();
        SetAmbient(LightColor.White);
    }
}
