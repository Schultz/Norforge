using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Norforge.Api;

namespace Norforge;

/// <summary>PNG pictures as textures, each made once, with smaller ones in it: a large picture stays clean when it is drawn small.</summary>
internal sealed class PictureTextures(GraphicsDevice device)
{
    private readonly ConditionalWeakTable<Picture, Texture2D> _made = [];

    /// <summary>Null: it cannot be read.</summary>
    public Texture2D? Of(Picture picture)
    {
        if (_made.TryGetValue(picture, out Texture2D? texture))
            return texture.IsDisposed ? null : texture;
        texture = Make(picture.Png);
        _made.Add(picture, texture);
        return texture.IsDisposed ? null : texture;
    }

    private Texture2D Make(byte[] png)
    {
        try
        {
            using Texture2D whole = Texture2D.FromStream(device, new MemoryStream(png), DefaultColorProcessors.PremultiplyAlpha);
            var texture = new Texture2D(device, whole.Width, whole.Height, true, SurfaceFormat.Color);
            var pixels = new Color[whole.Width * whole.Height];
            whole.GetData(pixels);
            int width = whole.Width, height = whole.Height;
            for (int level = 0; level < texture.LevelCount; level++)
            {
                texture.SetData(level, null, pixels, 0, width * height);
                (pixels, width, height) = Half(pixels, width, height);
            }
            return texture;
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException or NotSupportedException or IOException)
        {
            Console.Error.WriteLine($"A picture cannot be read: {e.Message}");
            var none = new Texture2D(device, 1, 1);
            none.Dispose();
            return none;
        }
    }

    private static (Color[], int, int) Half(Color[] from, int width, int height)
    {
        int w = Math.Max(1, width / 2), h = Math.Max(1, height / 2);
        var to = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int right = Math.Min(x * 2 + 1, width - 1), under = Math.Min(y * 2 + 1, height - 1);
                Color a = from[y * 2 * width + x * 2], b = from[y * 2 * width + right], c = from[under * width + x * 2], d = from[under * width + right];
                to[y * w + x] = new Color((a.R + b.R + c.R + d.R + 2) / 4, (a.G + b.G + c.G + d.G + 2) / 4, (a.B + b.B + c.B + d.B + 2) / 4, (a.A + b.A + c.A + d.A + 2) / 4);
            }
        return (to, w, h);
    }
}
