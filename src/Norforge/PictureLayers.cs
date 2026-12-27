using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Norforge.Api;
using Norforge.Snes;
using Game = Norforge.Api.Game;

namespace Norforge;

/// <summary>
/// Puts the game's picture on the screen, with the mods' lights when there are any: the dark picture, plus the picture
/// times the light, plus the light in the air. In HD the pictures are first made four times as large (<see cref="Smoother"/>).
/// All is laid at a whole number of times its size, then brought to the window's: so pixels stay even and sharp in any window.
/// </summary>
internal sealed class PictureLayers(GraphicsDevice device, SpriteBatch batch, PictureTextures textures, int width, bool hd) : IDisposable
{
    private static readonly BlendState s_times = new()
    {
        ColorSourceBlend = Blend.DestinationColor, ColorDestinationBlend = Blend.Zero,
        AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One,
    };
    private static readonly BlendState s_plus = new()
    {
        ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
        AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One,
    };

    private readonly LightMaps _maps = new(width);
    private readonly Smoother? _smoother = hd ? new(width, LightMaps.Height) : null;
    private readonly uint[] _plain = new uint[width * LightMaps.Height];
    private readonly uint[] _large = hd ? new uint[width * LightMaps.Height * Smoother.Scale * Smoother.Scale] : [];
    private readonly Texture2D _picture = Picture(device, width, hd), _unlit = Picture(device, width, hd);
    private readonly Texture2D _light = new(device, width / 2, LightMaps.HalfHeight), _haze = new(device, width / 2, LightMaps.HalfHeight);
    private RenderTarget2D? _lit;   // the picture times the light
    private RenderTarget2D? _all;   // all of it

    /// <summary>For the picture chip to fill: <see cref="Ppu.Layers"/>, <see cref="Ppu.Fine"/>.</summary>
    public byte[] LayerOfPixels { get; } = new byte[width * LightMaps.Height];
    public uint[]? Fine { get; } = hd ? new uint[width * LightMaps.Height * Smoother.Scale * Smoother.Scale] : null;
    public bool[] FineShown { get; } = new bool[width * LightMaps.Height];

    /// <summary>To be called before what is drawn on is cleared: it draws elsewhere first.</summary>
    /// <param name="pixels">The game's picture, blue first.</param>
    /// <param name="place">Where it will be drawn.</param>
    public void Prepare(byte[] pixels, Rectangle place)
    {
        var from = MemoryMarshal.Cast<byte, uint>(pixels.AsSpan());
        bool lights = Game.Lights.Used;
        if (lights)
            _maps.Make(from, LayerOfPixels, Game.Lights, Game.Camera, Game.Room, Game.MessageShown);
        if (!lights || hd)
            for (int i = 0; i < _plain.Length; i++)
                _plain[i] = 0xff000000 | from[i] & 0xff00 | from[i] >> 16 & 0xff | (from[i] & 0xff) << 16;
        // The edges are those of the picture without lights, for both: so they stay on each other
        _smoother?.Look(_plain);
        LightColor walls = lights ? Game.Lights.Walls : new(1, 1, 1);
        Fill(_picture, lights ? _maps.Shaded : _plain, walls);

        int times = Math.Max(1, (int)Math.Ceiling((double)place.Height / _picture.Height));
        var all = new Rectangle(0, 0, _picture.Width * times, _picture.Height * times);
        if (lights)
        {
            Fill(_unlit, _maps.Unlit, new(1, 1, 1));
            _light.SetData(_maps.Light);
            _haze.SetData(_maps.Haze);
            device.SetRenderTarget(Target(ref _lit, all));
            Lay(_unlit, all, BlendState.Opaque, SamplerState.PointClamp);
            Lay(_light, all, s_times, SamplerState.LinearClamp);
        }
        device.SetRenderTarget(Target(ref _all, all));
        Lay(_picture, all, BlendState.Opaque, SamplerState.PointClamp);
        if (lights)
        {
            Lay(_lit!, all, s_plus, SamplerState.PointClamp);
            Lay(_haze, all, s_plus, SamplerState.LinearClamp);
        }
        device.SetRenderTarget(null);
    }

    public void Draw(Rectangle place)
    {
        Lay(_all!, place, BlendState.Opaque, place.Width == _all!.Width && place.Height == _all.Height ? SamplerState.PointClamp : SamplerState.LinearClamp);
        if (Game.Screen.All.Count == 0)
            return;
        // The mods' pictures, straight at the window's size
        float across = (float)place.Width / width, down = (float)place.Height / LightMaps.Height;
        batch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.LinearClamp);
        foreach (ScreenPicture picture in Game.Screen.All)
            if (textures.Of(picture.Picture) is { } texture)
                batch.Draw(texture, new Vector2(place.X + picture.X * across, place.Y + picture.Y * down), null, Color.White * picture.Opacity, 0, Vector2.Zero,
                    new Vector2(picture.Width * across / texture.Width, picture.Height * down / texture.Height), SpriteEffects.None, 0);
        batch.End();
    }

    public void Dispose()
    {
        foreach (Texture2D? texture in (ReadOnlySpan<Texture2D?>)[_picture, _unlit, _light, _haze, _lit, _all])
            texture?.Dispose();
    }

    private static Texture2D Picture(GraphicsDevice device, int width, bool hd)
    {
        int size = hd ? Smoother.Scale : 1;
        return new(device, width * size, LightMaps.Height * size);
    }

    private void Fill(Texture2D texture, uint[] picture, LightColor mode7)
    {
        _smoother?.Draw(picture, _large, Fine, FineShown, Part(mode7.R), Part(mode7.G), Part(mode7.B));
        texture.SetData(hd ? _large : picture);
        static int Part(float c) => (int)(Math.Clamp(c, 0, 8) * 256);
    }

    private RenderTarget2D Target(ref RenderTarget2D? target, Rectangle size)
    {
        if (target == null || target.Width != size.Width || target.Height != size.Height)
        {
            target?.Dispose();
            target = new RenderTarget2D(device, size.Width, size.Height);
        }
        return target;
    }

    private void Lay(Texture2D what, Rectangle place, BlendState blend, SamplerState sampler)
    {
        batch.Begin(blendState: blend, samplerState: sampler);
        batch.Draw(what, place, Color.White);
        batch.End();
    }
}
