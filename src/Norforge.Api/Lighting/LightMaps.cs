using Norforge.Snes;
using Norforge.SuperMetroid;

namespace Norforge.Api;

/// <summary>
/// Makes, from the game's picture and the <see cref="Lights"/>, the four pictures that the window lays over each other:
/// <see cref="Shaded"/> + <see cref="Unlit"/> x <see cref="Light"/> + <see cref="Haze"/>. The last two are of half the size
/// and smooth: the graphics card stretches them. All are red first, opaque.
/// </summary>
internal sealed class LightMaps
{
    public const int Height = Ppu.Height, HalfHeight = Height / 2;
    public readonly int Width, HalfWidth;
    /// <summary>Lines of the picture with the energy and the map.</summary>
    public const int HudLines = 31;

    // How far light goes in a wall (its face is seen, not its inside), and over how many pixels a shadow's edge fades
    private const float InWall = 13, Edge = 10;
    private const int Rays = 512;

    /// <summary>The picture in the room's own dark, the energy and messages as they are.</summary>
    public readonly uint[] Shaded;
    /// <summary>The picture without them.</summary>
    public readonly uint[] Unlit;
    public readonly uint[] Light;
    public readonly uint[] Haze;

    private readonly float[] _light, _haze;
    private readonly ushort[] _shade;
    private readonly float[] _reach = new float[Rays + 1];

    /// <param name="width">Of the picture, even.</param>
    public LightMaps(int width)
    {
        Width = width;
        HalfWidth = width / 2;
        Shaded = new uint[Width * Height];
        Unlit = new uint[Width * Height];
        Light = new uint[HalfWidth * HalfHeight];
        Haze = new uint[HalfWidth * HalfHeight];
        _light = new float[HalfWidth * HalfHeight * 3];
        _haze = new float[HalfWidth * HalfHeight * 3];
        _shade = new ushort[Width];
    }

    /// <param name="picture">The game's, blue first.</param>
    /// <param name="layers">What each pixel is of: <see cref="Ppu.Layers"/>.</param>
    /// <param name="message">A message box is there: its layer is not to be darkened.</param>
    public void Make(ReadOnlySpan<uint> picture, ReadOnlySpan<byte> layers, Lights lights, (int X, int Y) camera, Room room, bool message)
    {
        Shade(picture, layers, lights, message);
        Array.Clear(_light);
        Array.Clear(_haze);
        foreach (Light light in lights.All)
            Add(light, light.X - camera.X, light.Y - camera.Y, camera, room);
        Pack(_light, Light);
        // None over the energy, nor half of it from the smoothing
        Array.Clear(_haze, 0, (HudLines / 2 + 1) * HalfWidth * 3);
        if (Width != 256)
            HideHaze();
        Pack(_haze, Haze);
    }

    // The light in the air of what is not shown beside the game's 256 columns
    private void HideHaze()
    {
        for (int row = HudLines / 2 + 1; row < HalfHeight; row++)
        {
            View.ShadeLine(row * 2, _shade);
            for (int i = 0; i < HalfWidth; i++)
                if (_shade[i * 2] != 256)
                    for (int c = 0; c < 3; c++)
                        _haze[(row * HalfWidth + i) * 3 + c] *= _shade[i * 2] / 256f;
        }
    }

    private void Shade(ReadOnlySpan<uint> picture, ReadOnlySpan<byte> layers, Lights lights, bool message)
    {
        // For each of the chip's layers: BG1, BG2, BG3 (rain, fog, liquids), sprites (4, 6), the backdrop (5)
        Span<int> parts = stackalloc int[16 * 3];
        for (int layer = 0; layer < 16; layer++)
        {
            LightColor c = layer switch { 0 => lights.Walls, 1 or 2 or 5 => lights.Background, _ => lights.Sprites };
            parts[layer * 3] = Part(c.R);
            parts[layer * 3 + 1] = Part(c.G);
            parts[layer * 3 + 2] = Part(c.B);
        }
        for (int i = 0; i < Shaded.Length; i++)
        {
            uint p = picture[i];
            int r = (int)(p >> 16 & 0xff), g = (int)(p >> 8 & 0xff), b = (int)(p & 0xff), layer = layers[i] & 0xf;
            if (i < HudLines * Width || message && layer == 2)
            {
                Shaded[i] = Rgb(r, g, b);
                Unlit[i] = 0xff000000;
                continue;
            }
            Unlit[i] = Rgb(r, g, b);
            layer *= 3;
            Shaded[i] = Rgb(Math.Min(r * parts[layer] >> 8, 255), Math.Min(g * parts[layer + 1] >> 8, 255), Math.Min(b * parts[layer + 2] >> 8, 255));
        }
        static int Part(float c) => (int)(Math.Clamp(c, 0, 8) * 256);
    }

    private static uint Rgb(int r, int g, int b) => 0xff000000 | (uint)(r | g << 8 | b << 16);

    // x, y: on the screen
    private void Add(in Light light, float x, float y, (int X, int Y) camera, Room room)
    {
        float radius = Math.Min(light.Radius, 1024);
        if (!(radius > 0) || !float.IsFinite(x) || !float.IsFinite(y))
            return;
        int left = Math.Max((int)((x - radius) / 2), 0), right = Math.Min((int)((x + radius) / 2) + 1, HalfWidth);
        int top = Math.Max((int)((y - radius) / 2), 0), bottom = Math.Min((int)((y + radius) / 2) + 1, HalfHeight);
        if (left >= right || top >= bottom)
            return;

        bool beam = light.Spread < 360;
        float direction = light.Direction * MathF.PI / 180, half = light.Spread * MathF.PI / 360;
        float axisX = MathF.Cos(direction), axisY = MathF.Sin(direction);
        // The beam's side fades over its outer third
        float edge = MathF.Cos(half), full = MathF.Cos(half * 0.6f);
        if (light.Shadows)
            CastRays(light.X, light.Y, radius, room);

        float perRadius = 1 / (radius * radius);
        for (int row = top; row < bottom; row++)
        {
            float dy = row * 2 + 1 - y;
            for (int column = left; column < right; column++)
            {
                float dx = column * 2 + 1 - x, square = dx * dx + dy * dy, part = 1 - square * perRadius;
                if (part <= 0)
                    continue;
                part *= part;
                float distance = MathF.Sqrt(square);
                if (beam && distance > 4)
                {
                    float along = (dx * axisX + dy * axisY) / distance;
                    if (along <= edge)
                        continue;
                    float side = Math.Min((along - edge) / Math.Max(full - edge, 1e-4f), 1);
                    part *= side * side * (3 - 2 * side);
                }
                if (light.Shadows)
                {
                    float ray = (MathF.Atan2(dy, dx) + MathF.PI) * (Rays / MathF.Tau);
                    int first = Math.Clamp((int)ray, 0, Rays - 1);
                    float between = ray - first;
                    float seen = Seen(_reach[first], distance) * (1 - between) + Seen(_reach[first + 1], distance) * between;
                    if (seen <= 0)
                        continue;
                    part *= seen;
                }
                int at = (row * HalfWidth + column) * 3;
                float r = light.Color.R * part, g = light.Color.G * part, b = light.Color.B * part;
                _light[at] += r;
                _light[at + 1] += g;
                _light[at + 2] += b;
                if (light.Haze > 0)
                {
                    _haze[at] += r * light.Haze;
                    _haze[at + 1] += g * light.Haze;
                    _haze[at + 2] += b * light.Haze;
                }
            }
        }
    }

    private static float Seen(float reach, float distance) => Math.Clamp((reach - distance) / Edge + 1, 0, 1);

    /// <summary>How far each ray goes, from block to block, until a wall. A light in a wall first gets out of it.</summary>
    private void CastRays(float x, float y, float radius, Room room)
    {
        const int Size = 16;
        for (int i = 0; i < Rays; i++)
        {
            float angle = i * (MathF.Tau / Rays) - MathF.PI, dx = MathF.Cos(angle), dy = MathF.Sin(angle);
            int column = (int)MathF.Floor(x / Size), row = (int)MathF.Floor(y / Size);
            int stepX = dx < 0 ? -1 : 1, stepY = dy < 0 ? -1 : 1;
            float perX = Math.Abs(dx) < 1e-6f ? 1e9f : Size / Math.Abs(dx), perY = Math.Abs(dy) < 1e-6f ? 1e9f : Size / Math.Abs(dy);
            float nextX = perX * (dx < 0 ? x / Size - column : column + 1 - x / Size);
            float nextY = perY * (dy < 0 ? y / Size - row : row + 1 - y / Size);
            float at = 0;
            bool inWall = room.IsSolid(column, row);
            while (at < radius)
            {
                if (nextX < nextY) { at = nextX; nextX += perX; column += stepX; }
                else { at = nextY; nextY += perY; row += stepY; }
                bool solid = room.IsSolid(column, row);
                if (solid && !inWall)
                    break;
                inWall &= solid;
            }
            _reach[i] = at + InWall - Edge;
        }
        _reach[Rays] = _reach[0];
    }

    private static void Pack(float[] from, uint[] to)
    {
        for (int i = 0, at = 0; i < to.Length; i++, at += 3)
            to[i] = Rgb(Byte(from[at]), Byte(from[at + 1]), Byte(from[at + 2]));
        static int Byte(float c) => (int)(Math.Clamp(c, 0, 1) * 255 + 0.5f);
    }
}
