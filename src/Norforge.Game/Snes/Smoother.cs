namespace Norforge.Snes;

/// <summary>
/// Draws a picture four times as large with its slanted edges smooth, in the way of the xBR filters: where the colors around a
/// pixel's corner say that an edge crosses it, the corner takes the color of the other side, along the edge's slope. Nothing
/// else changes: flat parts and straight edges stay sharp.
/// </summary>
/// <remarks>
/// What it finds in one picture (<see cref="Look"/>) can be used for others of the same scene: the same one in the dark,
/// without its lights (<see cref="Draw"/>).
/// </remarks>
public sealed class Smoother(int width, int height)
{
    public const int Scale = 4;

    // How much of each of the 16 small pixels a corner takes, for the bottom right one, by the edge's slope: 45 degrees,
    // flat (two pixels along for one down), steep, both. Of 256
    private static readonly byte[][] s_corner =
    [
        [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 128, 0, 0, 128, 255],
        [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 64, 192, 64, 192, 255, 255],
        [0, 0, 0, 64, 0, 0, 0, 192, 0, 0, 64, 255, 0, 0, 192, 255],
        [0, 0, 0, 64, 0, 0, 0, 192, 0, 0, 144, 255, 64, 192, 255, 255],
    ];

    private readonly byte[] _shape = new byte[width * height * 4];   // for each corner: 0, or 1 + the slope, and 8: the color is the pixel's below or above, not beside
    private readonly int[] _light = new int[width * height];   // the picture as brightness and two colors, for what the eye sees as near

    /// <summary>Finds the edges.</summary>
    public void Look(ReadOnlySpan<uint> picture)
    {
        for (int i = 0; i < _light.Length; i++)
        {
            uint p = picture[i];
            int r = (int)(p & 0xff), g = (int)(p >> 8 & 0xff), b = (int)(p >> 16 & 0xff);
            _light[i] = (r * 77 + g * 150 + b * 29 >> 8) | (((r - b) >> 1) + 128) << 8 | ((g - ((r + b) >> 1) >> 1) + 128) << 16;
        }
        Parallel.For(0, height, LookAtRow);
    }

    private static int Apart(int a, int b)
    {
        if (a == b)
            return 0;
        int y = (a & 0xff) - (b & 0xff), u = (a >> 8 & 0xff) - (b >> 8 & 0xff), v = (a >> 16 & 0xff) - (b >> 16 & 0xff);
        return Math.Abs(y) * 4 + Math.Abs(u) * 2 + Math.Abs(v) * 2;
    }

    private void LookAtRow(int row)
    {
        int[] c = _light;
        for (int x = 0; x < width; x++)
        {
            int at = row * width + x, e = c[at];
            // Most pixels are like all four beside them: no edge
            if (At(1, 0) == e && At(-1, 0) == e && At(0, 1) == e && At(0, -1) == e)
            {
                _shape.AsSpan(at * 4, 4).Clear();
                continue;
            }
            for (int corner = 0; corner < 4; corner++)
            {
                // Seen as if it were the bottom right one
                int sx = (corner & 1) == 0 ? 1 : -1, sy = (corner & 2) == 0 ? 1 : -1;
                int f = At(sx, 0), h = At(0, sy);
                byte shape = 0;
                if (e != f && e != h)
                {
                    int i = At(sx, sy), b = At(0, -sy), d = At(-sx, 0), g = At(-sx, sy), k = At(sx, -sy);
                    int f4 = At(2 * sx, 0), i4 = At(2 * sx, sy), h5 = At(0, 2 * sy), i5 = At(sx, 2 * sy);
                    // Across the corner, against along it
                    int along = Apart(e, k) + Apart(e, g) + Apart(i, f4) + Apart(i, h5) + 4 * Apart(h, f);
                    int across = Apart(h, d) + Apart(h, i5) + Apart(f, i4) + Apart(f, b) + 4 * Apart(e, i);
                    if (along < across && (!(Apart(f, b) < 60 && Apart(h, d) < 60) || Apart(e, i) < 60 || Apart(e, g) < 60 || Apart(e, k) < 60))
                    {
                        int flat = Apart(f, g), steep = Apart(h, k);
                        bool isFlat = flat * 2 <= steep && e != g && d != g, isSteep = steep * 2 <= flat && e != k && b != k;
                        shape = (byte)(1 + (isFlat ? 1 : 0) + (isSteep ? 2 : 0) | (Apart(e, f) <= Apart(e, h) ? 0 : 8));
                    }
                }
                _shape[at * 4 + corner] = shape;
            }

            int At(int dx, int dy) => c[Math.Clamp(row + dy, 0, height - 1) * width + Math.Clamp(x + dx, 0, width - 1)];
        }
    }

    /// <summary>Draws a picture with the edges found, four times as wide and as high.</summary>
    /// <param name="fine">What is known in that size already, where <paramref name="known"/> says so: <see cref="Ppu.Fine"/>, blue first.</param>
    /// <param name="red">How bright that is to be, of 256.</param>
    public void Draw(uint[] picture, uint[] to, uint[]? fine = null, bool[]? known = null, int red = 256, int green = 256, int blue = 256) => Parallel.For(0, height, row =>
    {
        const int Large = Scale;
        int pitch = width * Large;
        for (int x = 0; x < width; x++)
        {
            int at = row * width + x, start = row * Large * pitch + x * Large;
            uint own = picture[at];
            for (int y = 0; y < Large; y++)
                to.AsSpan(start + y * pitch, Large).Fill(own);
            bool isFine = fine != null && known![at];
            for (int i = 0; isFine && i < Large * Large; i++)
            {
                int small = start + (i >> 2) * pitch + (i & 3);
                uint p = fine![small];
                to[small] = 0xff000000 | (uint)(Math.Min((p >> 16 & 0xff) * red >> 8, 255) | Math.Min((p >> 8 & 0xff) * green >> 8, 255) << 8 | Math.Min((p & 0xff) * blue >> 8, 255) << 16);
            }
            for (int corner = 0; corner < 4; corner++)
            {
                int shape = _shape[at * 4 + corner];
                if (shape == 0)
                    continue;
                int sx = (corner & 1) == 0 ? 1 : -1, sy = (corner & 2) == 0 ? 1 : -1;
                int other = (shape & 8) == 0 ? row * width + Math.Clamp(x + sx, 0, width - 1) : Math.Clamp(row + sy, 0, height - 1) * width + x;
                if (isFine && known![other])
                    continue;
                uint color = picture[other];
                byte[] part = s_corner[(shape & 7) - 1];
                for (int i = 3; i < 16; i++)
                {
                    int much = part[i];
                    if (much == 0)
                        continue;
                    int px = sx > 0 ? i & 3 : 3 - (i & 3), py = sy > 0 ? i >> 2 : 3 - (i >> 2);
                    ref uint pixel = ref to[start + py * pitch + px];
                    pixel = much == 255 ? color : Mix(pixel, color, much);
                }
            }
        }
    });

    private static uint Mix(uint a, uint b, int much)
    {
        uint low = (a & 0xff00ff) * (uint)(256 - much) + (b & 0xff00ff) * (uint)much >> 8 & 0xff00ff;
        uint middle = (a >> 8 & 0xff) * (uint)(256 - much) + (b >> 8 & 0xff) * (uint)much & 0xff00;
        return 0xff000000 | low | middle;
    }
}
