using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Norforge.Snes;

/// <summary>What a background has beside the SNES's 256 columns: its own tile map again, the tiles of its two ends, other tiles, or nothing.</summary>
public enum SideKind { Repeats, Ends, Tiles, None }

public sealed class SideLayer
{
    public SideKind Kind;
    /// <summary>128 x 32 tiles, as in the chip's tile maps: all the columns that its scroll can say.</summary>
    public readonly ushort[] Map = new ushort[128 * 32];
}

/// <summary>
/// The SNES's picture chip, a line at a time. A port of sm's ppu.c (its "new" renderer), in the way of Triforge's Ppu:
/// each layer writes color and priority into a line buffer, the highest priority wins, then the color math is done.
/// Checked against the C pixel by pixel by tools/SmDiff.
/// </summary>
/// <remarks>
/// As in the C: modes 1 and 7 only (every other mode is drawn as mode 7), no mosaic, and a layer's two windows are
/// always joined with OR. The sides are the port's: columns past the SNES's 256, for widescreen (<see cref="SetSides"/>).
/// </remarks>
public sealed class Ppu
{
    public const int MaxExtraSide = 272;
    public const int BufferWidth = 256 + MaxExtraSide * 2;
    public const int Height = 224;

    private const int Backdrop = 0x0500;

    private struct BgLayer
    {
        public int HScroll, VScroll, TilemapAdr, TileAdr;
        public bool Wider, Higher;
    }

    private static ReadOnlySpan<byte> SpriteSizes => [8, 16, 8, 32, 8, 64, 16, 32, 16, 64, 32, 64, 16, 32, 16, 32];
    private static ReadOnlySpan<byte> ColorWindowBits => [0x00, 0xff, 0xff, 0x00, 0xff, 0x00, 0xff, 0x00];

    // Memories
    public readonly ushort[] Vram = new ushort[0x8000];
    public readonly ushort[] Cgram = new ushort[0x100];
    public readonly ushort[] Oam = new ushort[0x100];
    public readonly byte[] HighOam = new byte[0x20];

    private ushort _vramPointer;
    private int _vramIncrement = 1, _vramRemap;
    private bool _vramIncrementOnHigh;
    private ushort _vramReadAhead;
    private byte _cgramPointer, _cgramBuffer;
    private bool _cgramSecond;
    private byte _oamAdr, _oamAdrWritten, _oamBuffer;
    private bool _oamInHigh, _oamInHighWritten, _oamSecond;

    // Sprites
    private bool _objPriority, _objInterlace, _evenFrame, _lineHasSprites;
    private int _objTileAdr1, _objTileAdr2, _objSize;

    // Backgrounds
    private readonly BgLayer[] _bg = new BgLayer[4];
    private byte _scrollPrev, _scrollPrev2, _m7Prev;
    private readonly short[] _m7 = new short[8];   // a, b, c, d, x, y, h, v
    private bool _m7LargeField, _m7CharFill, _m7XFlip, _m7YFlip;

    // Windows, screens, color math
    private readonly int[] _screenEnabled = new int[2], _screenWindowed = new int[2];
    private uint _windowSel;
    private int _window1Left, _window1Right, _window2Left, _window2Right;
    private int _clipMode, _preventMathMode, _mathEnabled, _fixedR, _fixedG, _fixedB;
    private bool _addSubscreen, _subtractColor, _halfColor;

    // Line buffers: priority level in bits 12-15, layer in bits 8-11 (4 and 6 sprites, 5 backdrop), color in 0-7
    private readonly ushort[][] _lines = [new ushort[BufferWidth], new ushort[BufferWidth]];
    private readonly ushort[] _objLine = new ushort[BufferWidth];

    // 31 entries past the end: a sum of two colors needs no clamp
    private readonly byte[] _brightness = new byte[32 + 31], _brightnessHalf = new byte[64];
    private int _brightnessOf = -1;
    // Each of the chip's colors as it is seen, at each brightness so far; and those of this line
    private readonly uint[]?[] _shownAt = new uint[16][];
    private uint[] _shown = [];

    /// <summary>
    /// When set: for each pixel of the picture, what is seen there. The low four bits are the layer (0 to 2: BG1 to BG3,
    /// 4 and 6: sprites, 5: nothing), the high four its priority. With <see cref="Width"/> pixels a line.
    /// </summary>
    public byte[]? Layers { get; set; }

    /// <summary>
    /// When set: mode 7's picture (the title, Ceres, the ending) with 4 x 4 pixels for each of the SNES's, which its turned and
    /// stretched tiles are worth. Only where <see cref="FineShown"/> says so: elsewhere another layer is in front.
    /// </summary>
    public uint[]? Fine { get; set; }
    /// <summary>With <see cref="Fine"/>: for each pixel of the picture.</summary>
    public bool[] FineShown { get; set; } = [];

    private byte[] _pixels = [];
    private int _pitch, _width = 256, _left, _right, _origin;   // of the sides that are drawn; where the 256 begin
    private readonly ushort[] _shade = new ushort[BufferWidth];
    private (int First, int Last) _sideWindow;   // of this line

    public bool ForcedBlank { get; private set; } = true;
    public int Brightness { get; private set; }
    public int Mode { get; private set; }
    /// <summary>A picture of 239 lines: its end comes later.</summary>
    public bool Overscan { get; private set; }

    /// <summary>Of the picture: 256, or more for widescreen.</summary>
    public int Width
    {
        get => _width;
        set => _width = Math.Clamp(value, 256, 256 + MaxExtraSide);
    }

    /// <param name="origin">Where in the picture the SNES's 256 columns begin.</param>
    /// <param name="left">Columns drawn before them; what is left of the picture is black.</param>
    public void SetSides(int origin, int left, int right) => (_origin, _left, _right) = (origin, left, right);

    /// <summary>BG1 to BG3, beside the 256.</summary>
    public readonly SideLayer[] Sides = [new(), new(), new()];
    /// <summary>Where each sprite is, for those known: the chip's nine bits do not say on which side.</summary>
    public readonly short[] SpriteX = new short[128];
    public readonly bool[] SpriteXKnown = new bool[128];
    /// <summary>The first lines, with nothing beside the 256; or <see cref="SpreadsHud"/>: the energy at the left end, the map at the right.</summary>
    public int HudLines { get; set; }
    /// <summary>How much is seen of the sides, 0 to 256, for a line from 0.</summary>
    public Action<int, Span<ushort>>? SideShade { get; set; }
    public bool SpreadsHud { get; set; } = true;
    /// <summary>The second window as it goes on beside the 256, for a line from 0, when it is not straight there: the X-ray's beam. First and last column; none when the last is before the first.</summary>
    public Func<int, (int First, int Last)>? SideWindow { get; set; }
    /// <summary>
    /// The sprites as the chip has them: 32 and 34 of their tiles on a line, and those far away seen at the wrong side of the 256.
    /// False: all of them (none blinks), where they are.
    /// </summary>
    public bool ChipSprites { get; set; } = true;

    /// <summary>Where the next lines are drawn: 32 bits a pixel, blue first, the fourth byte 0.</summary>
    public void SetOutput(byte[] pixels, int pitch)
    {
        _pixels = pixels;
        _pitch = pitch;
    }

    // ------------------------------------------------------------------ a frame's events

    /// <summary>Draws a line, 1 to 224; 0 starts the frame.</summary>
    public void RunLine(int line)
    {
        if (line == 0)
        {
            _evenFrame = !_evenFrame;
            return;
        }
        // Read again on each line: Super Metroid changes it down the screen
        if (Brightness != _brightnessOf)
        {
            _brightnessOf = Brightness;
            for (int i = 0; i < 32; i++)
                _brightnessHalf[i * 2] = _brightnessHalf[i * 2 + 1] = _brightness[i] = (byte)((i << 3 | i >> 2) * Brightness / 15);
            _brightness.AsSpan(32).Fill(_brightness[31]);
            _shown = _shownAt[Brightness] ??= ShownColors();
        }
        _objLine.AsSpan().Fill(Backdrop);
        _lineHasSprites = !ForcedBlank && EvaluateSprites(line - 1);
        DrawLine(line);
    }

    private uint[] ShownColors()
    {
        var shown = new uint[0x8000];
        for (int c = 0; c < shown.Length; c++)
            shown[c] = (uint)(_brightness[c >> 10] | _brightness[c >> 5 & 0x1f] << 8 | _brightness[c & 0x1f] << 16);
        return shown;
    }

    /// <summary>The picture is over: the sprite memory's address goes back to the one the game set.</summary>
    public void Vblank()
    {
        if (ForcedBlank)
            return;
        _oamAdr = _oamAdrWritten;
        _oamInHigh = _oamInHighWritten;
        _oamSecond = false;
    }

    // ------------------------------------------------------------------ windows

    /// <summary>A line cut in spans by a layer's two windows: Edges[i] to Edges[i + 1], hidden where bit i is set.</summary>
    [System.Runtime.CompilerServices.InlineArray(6)]
    private struct EdgeList { private int _first; }

    private struct Spans
    {
        public EdgeList Edges;
        public int Count, Bits;
    }

    private Spans WholeLine(int layer)
    {
        var s = new Spans { Count = 1 };
        s.Edges[0] = -_left;
        s.Edges[1] = 256 + _right;
        return s;
    }

    private Spans LayerSpans(int screen, int layer) =>
        (_screenWindowed[screen] & 1 << layer) != 0 ? WindowSpans(layer) : WholeLine(layer);

    private Spans WindowSpans(int layer)
    {
        var s = WholeLine(layer);
        int right = s.Edges[1], n = 1;
        uint flags = _windowSel >> layer * 4;   // bits: 0 window 1 inverted, 1 enabled, 2 window 2 inverted, 3 enabled
        bool one = (flags & 2) != 0 && _window1Left <= _window1Right;
        bool two = (flags & 8) != 0 && _window2Left <= _window2Right;
        // A window up to the end of the 256 goes on beside them
        int left1 = _window1Left == 0 ? -_left : _window1Left, right1 = _window1Right == 255 ? 255 + _right : _window1Right;
        int left2 = _window2Left == 0 ? -_left : _window2Left, right2 = _window2Right == 255 ? 255 + _right : _window2Right;
        if (SideWindow != null && (flags & 8) != 0 && (_left | _right) != 0)
        {
            var (first, last) = _sideWindow;
            (first, last) = (Math.Max(first, -_left), Math.Min(last, 255 + _right));
            if (!two)
                (left2, right2) = last < 0 || first > 255 ? (first, last) : (0, -1);   // on one side only
            else
                (left2, right2) = (_window2Left == 0 && first < 0 ? first : _window2Left, _window2Right == 255 && last > 255 ? last : _window2Right);
            two = left2 <= right2;
        }
        if (one)
        {
            if (left1 > s.Edges[0])
            {
                s.Edges[n] = left1;
                s.Edges[++n] = right;
            }
            if (right1 + 1 < right)
            {
                s.Edges[n] = right1 + 1;
                s.Edges[++n] = right;
            }
        }
        if (two)
        {
            int i = Insert(ref s, ref n, 0, left2);
            Insert(ref s, ref n, i, right2 + 1);
        }
        s.Count = n;
        int bits1 = one ? Covered(s, left1, right1 + 1) : 0;
        int bits2 = two ? Covered(s, left2, right2 + 1) : 0;
        if ((flags & 3) == 3) bits1 = ~bits1;
        if ((flags & 12) == 12) bits2 = ~bits2;
        s.Bits = (bits1 | bits2) & 0xff;
        return s;
    }

    private static int Insert(ref Spans s, ref int n, int from, int edge)
    {
        int i = from;
        for (; i <= n && s.Edges[i] != edge; i++)
        {
            if (edge < s.Edges[i])
            {
                for (int j = n++; j >= i; j--)
                    s.Edges[j + 1] = s.Edges[j];
                s.Edges[i] = edge;
                break;
            }
        }
        return i;
    }

    private static int Covered(in Spans s, int left, int right)
    {
        int i = 0;
        while (s.Edges[i] != left) i++;
        int j = i;
        while (s.Edges[j] != right) j++;
        return (1 << j - i) - 1 << i;
    }

    // ------------------------------------------------------------------ layers

    private void DrawLayers(int y, int screen)
    {
        // Priority levels, high to low: BG3's front tiles (15), sprites 3 (14), BG1 front (12), BG2 front (11),
        // sprites 2 (10), BG1 (8), BG2 (7), sprites 1 (6), sprites 0 (2), BG3 (1), backdrop (0)
        if (Mode == 1)
        {
            if (_lineHasSprites)
                DrawSprites(screen);
            DrawTiles(y, screen, 0, 4, 0xc000, 0x8000);
            DrawTiles(y, screen, 1, 4, 0xb100, 0x7100);
            DrawTiles(y, screen, 2, 2, 0xf200, 0x1200);
        }
        else
        {
            DrawMode7(y, screen);
            if (_lineHasSprites)
                DrawSprites(screen);
        }
    }

    private void DrawTiles(int y, int screen, int layer, int depth, int front, int back)
    {
        if ((_screenEnabled[screen] & 1 << layer) == 0)
            return;
        var spans = LayerSpans(screen, layer);
        ref var bg = ref _bg[layer];
        ushort[] line = _lines[screen], vram = Vram;
        int paletteShift = depth == 4 ? 6 : 8, tileWords = depth * 4;
        y += bg.VScroll;
        int map = bg.TilemapAdr + ((y >> 3 & 0x1f) << 5);
        if ((y & 0x100) != 0 && bg.Higher)
            map += bg.Wider ? 0x800 : 0x400;
        SideLayer side = Sides[layer];
        bool own = side.Kind == SideKind.Tiles && (_left | _right) != 0;
        int row = bg.TileAdr + (y & 7), flippedRow = bg.TileAdr + 7 - (y & 7);

        for (int span = 0; span < spans.Count; span++)
        {
            if ((spans.Bits & 1 << span) != 0)
                continue;
            int at = spans.Edges[span], end = spans.Edges[span + 1];
            if (side.Kind == SideKind.None)
                (at, end) = (Math.Max(at, 0), Math.Min(end, 256));
            while (at < end)
            {
                int x = at + bg.HScroll, first = x & 7, count = Math.Min(8 - first, end - at);
                if (side.Kind == SideKind.Ends && (uint)at >= 256)
                    x = (at < 0 ? 0 : 255) + bg.HScroll;
                bool beside = own && (uint)at >= 256;
                if (own && at < 0)
                    count = Math.Min(count, -at);
                else if (own && at < 256)
                    count = Math.Min(count, 256 - at);
                int tile = beside ? side.Map[(y >> 3 & 0x1f) << 7 | x >> 3 & 0x7f]
                    : vram[map + (bg.Wider && (x & 0x100) != 0 ? 0x400 : 0) + (x >> 3 & 0x1f) & 0x7fff];
                int adr = ((tile & 0x8000) != 0 ? flippedRow : row) + (tile & 0x3ff) * tileWords & 0x7fff;
                uint bits = vram[adr];
                if (depth == 4)
                    bits |= (uint)vram[adr + 8 & 0x7fff] << 16;
                if (bits != 0)
                {
                    int z = ((tile & 0x2000) != 0 ? front : back) + ((tile & 0x1c00) >> paletteShift);
                    bool flip = (tile & 0x4000) != 0;
                    int to = at + MaxExtraSide;
                    if (count == 8)
                        LayTile(EightPixels(bits, flip), (ushort)z, line.AsSpan(to, 8));
                    else   // cut: at an end of the line, a window, or where the sides begin
                        for (int i = 0; i < count; i++)
                        {
                            int pixel = TilePixel(bits >> (flip ? first + i : 7 - first - i));
                            if (pixel != 0 && z > line[to + i])
                                line[to + i] = (ushort)(z + pixel);
                        }
                }
                at += count;
            }
        }
    }

    private static int TilePixel(uint bits) => (int)(bits & 1 | bits >> 7 & 2 | bits >> 14 & 4 | bits >> 21 & 8);

    // For each byte of a tile's row, its 8 bits as 8 bytes of 0 or 1: the first pixel in the lowest byte, and the same mirrored
    private static readonly ulong[] s_bitsToRight = SpreadBits(false), s_bitsToLeft = SpreadBits(true);

    private static ulong[] SpreadBits(bool flip)
    {
        var spread = new ulong[256];
        for (int b = 0; b < 256; b++)
            for (int i = 0; i < 8; i++)
                spread[b] |= (ulong)(b >> (flip ? i : 7 - i) & 1) << 8 * i;
        return spread;
    }

    /// <summary>A tile's row, 8 bits of each of its planes, as the numbers of its 8 pixels, a byte each: 8 times <see cref="TilePixel"/>.</summary>
    private static ulong EightPixels(uint bits, bool flip)
    {
        ulong[] spread = flip ? s_bitsToLeft : s_bitsToRight;
        return spread[bits & 0xff] | spread[bits >> 8 & 0xff] << 1 | spread[bits >> 16 & 0xff] << 2 | spread[bits >> 24] << 3;
    }

    /// <summary>Lays 8 pixels at once over those that are farther back; 0 is see-through.</summary>
    private static void LayTile(ulong pixels, ushort z, Span<ushort> line)
    {
        var under = Vector128.Create<ushort>(line);
        var over = Vector128.WidenLower(Vector128.CreateScalar(pixels).AsByte());
        var shows = Vector128.GreaterThan(over, Vector128<ushort>.Zero) & Vector128.GreaterThan(Vector128.Create(z), under);
        Vector128.ConditionalSelect(shows, over + Vector128.Create(z), under).CopyTo(line);
    }

    private void DrawMode7(int y, int screen)
    {
        if ((_screenEnabled[screen] & 1) == 0)
            return;
        var spans = LayerSpans(screen, 0);
        ushort[] line = _lines[screen];
        int h = Signed13(_m7[6]), v = Signed13(_m7[7]), cx = Signed13(_m7[4]), cy = Signed13(_m7[5]);
        int dh = Clip(h - cx), dv = Clip(v - cy);
        int ry = _m7YFlip ? 255 - y : y;
        int startX = (_m7[0] * dh & ~63) + (_m7[1] * ry & ~63) + (_m7[1] * dv & ~63) + (cx << 8);
        int startY = (_m7[2] * dh & ~63) + (_m7[3] * ry & ~63) + (_m7[3] * dv & ~63) + (cy << 8);
        int stepX = _m7XFlip ? -_m7[0] : _m7[0], stepY = _m7XFlip ? -_m7[2] : _m7[2];
        uint outside = _m7LargeField ? 0x3ffffu : uint.MaxValue;

        for (int span = 0; span < spans.Count; span++)
        {
            if ((spans.Bits & 1 << span) != 0)
                continue;
            int x = spans.Edges[span], end = spans.Edges[span + 1];
            int rx = _m7XFlip ? 255 - x : x;
            int px = startX + _m7[0] * rx, py = startY + _m7[2] * rx;
            for (; x < end; x++, px += stepX, py += stepY)
            {
                int tile = 0;
                if ((uint)(px | py) <= outside)
                    tile = Vram[(py >> 11 & 0x7f) * 128 + (px >> 11 & 0x7f)] & 0xff;
                else if (!_m7CharFill)
                    continue;
                int pixel = Vram[tile * 64 + (py >> 8 & 7) * 8 + (px >> 8 & 7)] >> 8;
                if (pixel != 0)
                    line[x + MaxExtraSide] = (ushort)(0x5000 + pixel);
            }
        }
    }

    private static int Signed13(short v) => (short)(v << 3) >> 3;
    private static int Clip(int v) => (v & 0x2000) != 0 ? v | ~1023 : v & 1023;

    private void DrawSprites(int screen)
    {
        if ((_screenEnabled[screen] & 0x10) == 0)
            return;
        var spans = LayerSpans(screen, 4);
        ushort[] line = _lines[screen];
        for (int span = 0; span < spans.Count; span++)
        {
            if ((spans.Bits & 1 << span) != 0)
                continue;
            int from = spans.Edges[span] + MaxExtraSide, count = spans.Edges[span + 1] - spans.Edges[span];
            ReadOnlySpan<ushort> sprites = _objLine.AsSpan(from, count);
            Span<ushort> to = line.AsSpan(from, count);
            for (int i = 0; i < sprites.Length; i++)
                if (sprites[i] > to[i])
                    to[i] = sprites[i];
        }
    }

    private bool EvaluateSprites(int line)
    {
        byte index = (byte)(_objPriority ? _oamAdr & 0xfe : 0);
        int sprites = 0, tiles = 0;
        bool sides = (_left | _right) != 0, full = false, any = false;
        for (int i = 0; i < 128; i++, index += 2)
        {
            int high = HighOam[index >> 3] >> (index & 7);
            int size = SpriteSizes[_objSize * 2 + (high >> 1 & 1)];
            int row = line - (Oam[index] >> 8) & 0xff;
            if (row >= (_objInterlace ? size / 2 : size))
                continue;
            int x = Oam[index] & 0xff | (high & 1) << 8;
            if (x >= 256)
                x -= 512;
            bool seen = x > -size;   // in the 256: only these count
            if (sides && !(ChipSprites && seen) && SpriteXKnown[index >> 1] && (byte)SpriteX[index >> 1] == (byte)x)
            {
                x = SpriteX[index >> 1];
                if (ChipSprites && x > -size && x < 256)
                    continue;   // the chip has it elsewhere
            }
            if (x <= -(size + _left) || x >= 256 + _right || full && (!sides || seen && x > -size && x < 256))
                continue;
            if (seen && ++sprites > 32 && ChipSprites)
            {
                full = true;
                if (!sides)
                    break;
                continue;
            }
            if (_objInterlace)
                row = row * 2 + (_evenFrame ? 0 : 1);
            int attr = Oam[index + 1];
            bool flip = (attr & 0x4000) != 0;
            if ((attr & 0x8000) != 0)
                row = size - 1 - row;
            int chars = (attr & 0x100) != 0 ? _objTileAdr2 : _objTileAdr1;
            // layer 4, or 6 for the first four palettes: those take no part in the color math
            int z = (attr >> 12 & 3) * 4 + 2 << 12 | ((attr & 0x800) == 0 ? 6 : 4) << 8 | 0x80 + 16 * (attr >> 9 & 7);

            for (int col = 0; col < size; col += 8)
            {
                int at = col + x;
                if (at <= -8 - _left || at >= 256 + _right)
                    continue;
                any = true;
                if (at > -8 && at < 256 && (full || ++tiles > 34 && ChipSprites))
                {
                    full = true;
                    if (!sides)
                        return true;
                    continue;
                }
                int usedCol = flip ? size - 1 - col : col;
                int tile = ((attr & 0xff) >> 4) + (row >> 3) << 4 | (attr & 0xf) + (usedCol >> 3) & 0xf;
                int adr = chars + tile * 16 + (row & 7) & 0x7fff;
                uint bits = Vram[adr] | (uint)Vram[adr + 8 & 0x7fff] << 16;
                if (bits == 0)
                    continue;
                int from = Math.Max(-(at + MaxExtraSide), 0), to = Math.Min(256 + MaxExtraSide - at, 8);
                for (int px = from; px < to; px++)
                {
                    int pixel = TilePixel(bits >> (flip ? px : 7 - px));
                    ref ushort dst = ref _objLine[at + MaxExtraSide + px];
                    if (pixel != 0 && (dst & 0xff) == 0)
                        dst = (ushort)(z + pixel);
                }
            }
        }
        return any;
    }

    // ------------------------------------------------------------------ the finished line

    private void DrawLine(int y)
    {
        var output = MemoryMarshal.Cast<byte, uint>(_pixels.AsSpan((y - 1) * _pitch, _width * 4));
        Span<byte> layerOf = Layers != null ? Layers.AsSpan((y - 1) * _width, _width) : default;
        if (Fine != null)
            FineShown.AsSpan((y - 1) * _width, _width).Clear();
        if (ForcedBlank)
        {
            output.Clear();
            layerOf.Fill(Backdrop >> 8);
            return;
        }
        if (SideWindow != null)
            _sideWindow = SideWindow(y - 1);
        ushort[] main = _lines[0], sub = _lines[1];
        main.AsSpan().Fill(Backdrop);
        DrawLayers(y, 0);

        if (_width != 256)
            output.Clear();
        if (!layerOf.IsEmpty)
        {
            layerOf.Fill(Backdrop >> 8);
            ReadOnlySpan<ushort> seen = main.AsSpan(MaxExtraSide - _left, 256 + _left + _right);
            Span<byte> told = layerOf.Slice(_origin - _left, seen.Length);
            for (int i = 0; i < seen.Length; i++)
                told[i] = (byte)(seen[i] >> 8);
        }

        bool subDrawn = false;
        if (_preventMathMode != 3 && _addSubscreen && _mathEnabled != 0)
        {
            sub.AsSpan().Fill(Backdrop);
            if (_screenEnabled[1] != 0)
            {
                DrawLayers(y, 1);
                subDrawn = true;
            }
        }

        var spans = WindowSpans(5);
        int clip = spans.Bits & ColorWindowBits[_clipMode] ^ ColorWindowBits[_clipMode + 4];
        int math = spans.Bits & ColorWindowBits[_preventMathMode] ^ ColorWindowBits[_preventMathMode + 4];
        int fixedColor = _fixedR | _fixedG << 5 | _fixedB << 10;
        byte[] full = _brightness, half = _halfColor ? _brightnessHalf : _brightness;
        uint[] shown = _shown;
        ushort[] colors = Cgram;

        for (int span = 0; span < spans.Count; span++)
        {
            int mask = (clip & 1 << span) != 0 ? 0x1f : 0;   // 0: the main screen is black here
            int layers = (math & 1 << span) != 0 ? _mathEnabled : 0;
            if (fixedColor == 0 && !_halfColor && !subDrawn)
                layers = 0;   // the math would change nothing
            int start = spans.Edges[span], count = spans.Edges[span + 1] - start;
            ReadOnlySpan<ushort> from = main.AsSpan(start + MaxExtraSide, count), under = sub.AsSpan(start + MaxExtraSide, count);
            var to = output.Slice(start + _origin, count);
            if (layers == 0 && mask != 0)
            {
                // Nothing mixed
                for (int i = 0; i < from.Length; i++)
                    to[i] = shown[colors[from[i] & 0xff] & 0x7fff];
                continue;
            }
            for (int i = 0; i < from.Length; i++)
            {
                int color = colors[from[i] & 0xff];
                int r = color & mask, g = color >> 5 & mask, b = color >> 10 & mask;
                byte[] map = full;
                if ((layers & 1 << (from[i] >> 8 & 0xf)) != 0)
                {
                    int other = fixedColor;
                    if (!_addSubscreen)
                        map = half;
                    else if ((under[i] & 0xff) != 0)   // (over the subscreen's backdrop: the fixed color, never halved)
                    {
                        other = colors[under[i] & 0xff];
                        map = half;
                    }
                    int r2 = other & 0x1f, g2 = other >> 5 & 0x1f, b2 = other >> 10 & 0x1f;
                    if (_subtractColor)
                    {
                        r = Math.Max(r - r2, 0);
                        g = Math.Max(g - g2, 0);
                        b = Math.Max(b - b2, 0);
                    }
                    else
                    {
                        r += r2;
                        g += g2;
                        b += b2;
                    }
                }
                to[i] = (uint)(map[b] | map[g] << 8 | map[r] << 16);
            }
        }
        if (Fine != null && Mode == 7 && (_screenEnabled[0] & 1) != 0 && (_screenWindowed[0] & 1) == 0)
            DrawFine(y, spans, clip, math, subDrawn, output);
        if (_width == 256)
            return;
        if (y <= HudLines)
        {
            if (SpreadsHud)
                SpreadHud(output, 0u);
            else
            {
                output[.._origin].Clear();
                output[(_origin + 256)..].Clear();
            }
            if (SpreadsHud && !layerOf.IsEmpty)
                SpreadHud(layerOf, layerOf[_origin]);
        }
        else if ((_left | _right) != 0 && SideShade != null)
        {
            var shade = _shade.AsSpan(0, _width);
            SideShade(y - 1, shade);
            for (int i = 0; i < output.Length; i++)
                if (shade[i] != 256)
                    output[i] = (output[i] & 0xff00ff) * shade[i] >> 8 & 0xff00ff | (output[i] & 0xff00) * shade[i] >> 8 & 0xff00;
        }
    }

    // The line's mode 7 again, between the SNES's pixels too, with the same color math
    private void DrawFine(int y, in Spans spans, int clip, int math, bool subDrawn, ReadOnlySpan<uint> output)
    {
        const int Part = 4;
        int h = Signed13(_m7[6]), v = Signed13(_m7[7]), cx = Signed13(_m7[4]), cy = Signed13(_m7[5]);
        int dh = Clip(h - cx), dv = Clip(v - cy), ry = _m7YFlip ? 255 - y : y;
        // In quarters of the chip's own steps
        int startX = ((_m7[0] * dh & ~63) + (_m7[1] * ry & ~63) + (_m7[1] * dv & ~63) + (cx << 8)) * Part;
        int startY = ((_m7[2] * dh & ~63) + (_m7[3] * ry & ~63) + (_m7[3] * dv & ~63) + (cy << 8)) * Part;
        uint outside = _m7LargeField ? 0x3ffffu : uint.MaxValue;
        bool sprites = _lineHasSprites && (_screenEnabled[0] & 0x10) != 0 && (_screenWindowed[0] & 0x10) == 0;
        ushort[] main = _lines[0];
        int pitch = _width * Part, top = (y - 1) * Part * pitch;

        for (int span = 0; span < spans.Count; span++)
        {
            int mask = (clip & 1 << span) != 0 ? 0x1f : 0, layers = (math & 1 << span) != 0 ? _mathEnabled : 0;
            for (int x = spans.Edges[span]; x < spans.Edges[span + 1]; x++)
            {
                int own = main[x + MaxExtraSide];
                if ((own >> 8 & 0xf) is not (0 or 5))
                    continue;   // a sprite is in front
                FineShown[(y - 1) * _width + x + _origin] = true;
                int behind = sprites ? Math.Max(Backdrop, (int)_objLine[x + MaxExtraSide]) : Backdrop, at = top + (x + _origin) * Part;
                int rx = (_m7XFlip ? 255 - x : x) * Part;
                uint plain = output[x + _origin], color = plain;
                int colorOf = own;
                for (int i = 0; i < Part * Part; i++)
                {
                    int partX = rx + (_m7XFlip ? Part - 1 - (i & 3) : i & 3), partY = _m7YFlip ? Part - 1 - (i >> 2) : i >> 2;
                    int px = startX + _m7[0] * partX + _m7[1] * partY >> 2, py = startY + _m7[2] * partX + _m7[3] * partY >> 2;
                    int pixel = Mode7Pixel(px, py, outside);
                    // Near a corner of the tile's pixel, where the two beside it are alike: the slanted edge goes through it
                    int cornerX = px & 0xff, cornerY = py & 0xff, towardsX = cornerX < 128 ? -256 : 256, towardsY = cornerY < 128 ? -256 : 256;
                    if (Math.Min(cornerX, 255 - cornerX) + Math.Min(cornerY, 255 - cornerY) < 128)
                    {
                        int besideX = Mode7Pixel(px + towardsX, py, outside);
                        if (besideX != pixel && besideX == Mode7Pixel(px, py + towardsY, outside)
                            && besideX != Mode7Pixel(px - towardsX, py, outside) && besideX != Mode7Pixel(px, py - towardsY, outside))
                            pixel = besideX;
                    }
                    int seen = pixel != 0 ? 0x5000 + pixel : behind;
                    if (seen != colorOf)
                    {
                        colorOf = seen;
                        color = seen == own ? plain : Finish(seen, x + MaxExtraSide, mask, layers, subDrawn);
                    }
                    Fine![at + (i >> 2) * pitch + (i & 3)] = color;
                }
            }
        }
    }

    private int Mode7Pixel(int x, int y, uint outside)
    {
        int tile = 0;
        if ((uint)(x | y) <= outside)
            tile = Vram[(y >> 11 & 0x7f) * 128 + (x >> 11 & 0x7f)] & 0xff;
        else if (!_m7CharFill)
            return 0;
        return Vram[tile * 64 + (y >> 8 & 7) * 8 + (x >> 8 & 7)] >> 8;
    }

    // One pixel as DrawLine finishes it
    private uint Finish(int seen, int i, int mask, int layers, bool subDrawn)
    {
        int color = Cgram[seen & 0xff], r = color & mask, g = color >> 5 & mask, b = color >> 10 & mask;
        byte[] map = _brightness;
        if ((layers & 1 << (seen >> 8 & 0xf)) != 0)
        {
            int other = _fixedR | _fixedG << 5 | _fixedB << 10;
            bool ofSub = _addSubscreen && subDrawn && (_lines[1][i] & 0xff) != 0;
            if (ofSub)
                other = Cgram[_lines[1][i] & 0xff];
            if (_halfColor && (ofSub || !_addSubscreen))
                map = _brightnessHalf;
            int sign = _subtractColor ? -1 : 1;
            r = Math.Max(r + sign * (other & 0x1f), 0);
            g = Math.Max(g + sign * (other >> 5 & 0x1f), 0);
            b = Math.Max(b + sign * (other >> 10 & 0x1f), 0);
        }
        return (uint)(map[b] | map[g] << 8 | map[r] << 16);
    }

    /// <summary>The energy and what Samus carries, 26 tiles, to the picture's left; the map to its right.</summary>
    private void SpreadHud<T>(Span<T> line, T empty) where T : unmanaged
    {
        const int Map = 26 * 8;
        Span<T> own = stackalloc T[256];
        line.Slice(_origin, 256).CopyTo(own);
        line.Fill(empty);
        own[..Map].CopyTo(line);
        own[Map..].CopyTo(line[(_width - 256 + Map)..]);
    }

    // ------------------------------------------------------------------ registers

    private int VramAddress
    {
        get
        {
            int a = _vramPointer;
            return 0x7fff & _vramRemap switch
            {
                1 => a & 0xff00 | (a & 0xe0) >> 5 | (a & 0x1f) << 3,
                2 => a & 0xfe00 | (a & 0x1c0) >> 6 | (a & 0x3f) << 3,
                3 => a & 0xfc00 | (a & 0x380) >> 7 | (a & 0x7f) << 3,
                _ => a,
            };
        }
    }

    /// <summary>Reads register 0x2100 + <paramref name="adr"/>. Of those that only count lines and dots, nothing.</summary>
    public byte Read(byte adr)
    {
        int value = 0;
        switch (adr)
        {
            case 0x34 or 0x35 or 0x36:   // a product, made by mode 7's matrix
                value = _m7[0] * (_m7[1] >> 8) >> 8 * (adr - 0x34);
                break;
            case 0x38:
                value = _oamInHigh ? HighOam[(_oamAdr & 0xf) << 1 | (_oamSecond ? 1 : 0)] : Oam[_oamAdr] >> (_oamSecond ? 8 : 0);
                if (_oamSecond && ++_oamAdr == 0)
                    _oamInHigh = !_oamInHigh;
                _oamSecond = !_oamSecond;
                break;
            case 0x39 or 0x3a:   // what was read ahead, when the address was set or by the last read
                value = _vramReadAhead >> (adr == 0x3a ? 8 : 0);
                if (_vramIncrementOnHigh == (adr == 0x3a))
                {
                    _vramReadAhead = Vram[VramAddress];
                    _vramPointer += (ushort)_vramIncrement;
                }
                break;
            case 0x3b:
                value = Cgram[_cgramPointer] >> (_cgramSecond ? 8 : 0);
                if (_cgramSecond) _cgramPointer++;
                _cgramSecond = !_cgramSecond;
                break;
        }
        return (byte)value;
    }

    /// <summary>Writes register 0x2100 + <paramref name="adr"/>.</summary>
    public void Write(byte adr, byte val)
    {
        switch (adr)
        {
            case 0x00:
                Brightness = val & 0xf;
                ForcedBlank = (val & 0x80) != 0;
                break;
            case 0x01:
                _objSize = val >> 5;
                _objTileAdr1 = (val & 7) << 13;
                _objTileAdr2 = _objTileAdr1 + ((val & 0x18) + 8 << 9);
                break;
            case 0x02:
                _oamAdr = _oamAdrWritten = val;
                _oamInHigh = _oamInHighWritten;
                _oamSecond = false;
                break;
            case 0x03:
                _objPriority = (val & 0x80) != 0;
                _oamInHigh = _oamInHighWritten = (val & 1) != 0;
                _oamAdr = _oamAdrWritten;
                _oamSecond = false;
                break;
            case 0x04:
                if (_oamInHigh)
                    HighOam[(_oamAdr & 0xf) << 1 | (_oamSecond ? 1 : 0)] = val;
                else if (!_oamSecond)
                    _oamBuffer = val;
                else
                    Oam[_oamAdr] = (ushort)(val << 8 | _oamBuffer);
                if (_oamSecond && ++_oamAdr == 0)
                    _oamInHigh = !_oamInHigh;
                _oamSecond = !_oamSecond;
                break;
            case 0x05:
                Mode = val & 7;
                break;
            case 0x07 or 0x08 or 0x09 or 0x0a:
                _bg[adr - 7].Wider = (val & 1) != 0;
                _bg[adr - 7].Higher = (val & 2) != 0;
                _bg[adr - 7].TilemapAdr = (val & 0xfc) << 8;
                break;
            case 0x0b or 0x0c:
                _bg[(adr - 0x0b) * 2].TileAdr = (val & 0xf) << 12;
                _bg[(adr - 0x0b) * 2 + 1].TileAdr = (val & 0xf0) << 8;
                break;
            case 0x0d or 0x0f or 0x11 or 0x13:
                if (adr == 0x0d)
                    WriteMode7(6, val, 0x1fff);
                _bg[(adr - 0x0d) / 2].HScroll = (val << 8 | _scrollPrev & 0xf8 | _scrollPrev2 & 7) & 0x3ff;
                _scrollPrev = _scrollPrev2 = val;
                break;
            case 0x0e or 0x10 or 0x12 or 0x14:
                if (adr == 0x0e)
                    WriteMode7(7, val, 0x1fff);
                _bg[(adr - 0x0e) / 2].VScroll = (val << 8 | _scrollPrev) & 0x3ff;
                _scrollPrev = val;
                break;
            case 0x15:
                _vramIncrement = (val & 3) switch { 0 => 1, 1 => 32, _ => 128 };
                _vramRemap = val >> 2 & 3;
                _vramIncrementOnHigh = (val & 0x80) != 0;
                break;
            case 0x16:
                _vramPointer = (ushort)(_vramPointer & 0xff00 | val);
                _vramReadAhead = Vram[VramAddress];
                break;
            case 0x17:
                _vramPointer = (ushort)(_vramPointer & 0x00ff | val << 8);
                _vramReadAhead = Vram[VramAddress];
                break;
            case 0x18:
                Vram[VramAddress] = (ushort)(Vram[VramAddress] & 0xff00 | val);
                if (!_vramIncrementOnHigh) _vramPointer += (ushort)_vramIncrement;
                break;
            case 0x19:
                Vram[VramAddress] = (ushort)(Vram[VramAddress] & 0x00ff | val << 8);
                if (_vramIncrementOnHigh) _vramPointer += (ushort)_vramIncrement;
                break;
            case 0x1a:
                _m7LargeField = (val & 0x80) != 0;
                _m7CharFill = (val & 0x40) != 0;
                _m7YFlip = (val & 2) != 0;
                _m7XFlip = (val & 1) != 0;
                break;
            case 0x1b or 0x1c or 0x1d or 0x1e:
                WriteMode7(adr - 0x1b, val, 0xffff);
                break;
            case 0x1f or 0x20:
                WriteMode7(adr - 0x1b, val, 0x1fff);
                break;
            case 0x21:
                _cgramPointer = val;
                _cgramSecond = false;
                break;
            case 0x22:
                if (_cgramSecond)
                    Cgram[_cgramPointer++] = (ushort)(val << 8 | _cgramBuffer);
                else
                    _cgramBuffer = val;
                _cgramSecond = !_cgramSecond;
                break;
            case 0x23 or 0x24 or 0x25:
                int shift = (adr - 0x23) * 8;
                _windowSel = _windowSel & ~(0xffu << shift) | (uint)val << shift;
                break;
            case 0x26: _window1Left = val; break;
            case 0x27: _window1Right = val; break;
            case 0x28: _window2Left = val; break;
            case 0x29: _window2Right = val; break;
            case 0x2c or 0x2d: _screenEnabled[adr - 0x2c] = val; break;
            case 0x2e or 0x2f: _screenWindowed[adr - 0x2e] = val; break;
            case 0x30:
                _addSubscreen = (val & 2) != 0;
                _preventMathMode = val >> 4 & 3;
                _clipMode = val >> 6;
                break;
            case 0x31:
                _subtractColor = (val & 0x80) != 0;
                _halfColor = (val & 0x40) != 0;
                _mathEnabled = val & 0x3f;
                break;
            case 0x32:
                if ((val & 0x80) != 0) _fixedB = val & 0x1f;
                if ((val & 0x40) != 0) _fixedG = val & 0x1f;
                if ((val & 0x20) != 0) _fixedR = val & 0x1f;
                break;
            case 0x33:
                _objInterlace = (val & 2) != 0;
                Overscan = (val & 4) != 0;
                break;
        }
    }

    private void WriteMode7(int i, byte val, int mask)
    {
        _m7[i] = (short)((val << 8 | _m7Prev) & mask);
        _m7Prev = val;
    }
}
