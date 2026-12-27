using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Norforge.Api;
using Norforge.Snes;
using Game = Norforge.Api.Game;

namespace Norforge;

/// <summary>
/// Puts the game's picture on the screen, with the mods' lights when there are any: the dark picture, plus the picture
/// times the light, plus the light in the air. The light is stretched smoothly to the screen's own size.
/// </summary>
internal sealed class PictureLayers(GraphicsDevice device, SpriteBatch batch, int width) : IDisposable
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
    private readonly uint[] _plain = new uint[width * LightMaps.Height];
    private readonly Texture2D _picture = new(device, width, LightMaps.Height), _unlit = new(device, width, LightMaps.Height);
    private readonly Texture2D _light = new(device, width / 2, LightMaps.HalfHeight), _haze = new(device, width / 2, LightMaps.HalfHeight);
    private RenderTarget2D? _lit;   // the picture times the light, at the screen's size
    private bool _lights;

    /// <summary>For the picture chip to fill: <see cref="Ppu.Layers"/>.</summary>
    public byte[] LayerOfPixels { get; } = new byte[width * LightMaps.Height];

    /// <summary>To be called before what is drawn on is cleared: it draws elsewhere first.</summary>
    /// <param name="pixels">The game's picture, blue first.</param>
    public void Prepare(byte[] pixels, Rectangle place)
    {
        var from = MemoryMarshal.Cast<byte, uint>(pixels.AsSpan());
        _lights = Game.Lights.Used;
        if (!_lights)
        {
            for (int i = 0; i < _plain.Length; i++)
                _plain[i] = 0xff000000 | from[i] & 0xff00 | from[i] >> 16 & 0xff | (from[i] & 0xff) << 16;
            _picture.SetData(_plain);
            return;
        }
        _maps.Make(from, LayerOfPixels, Game.Lights, Game.Camera, Game.Room, Game.MessageShown);
        _picture.SetData(_maps.Shaded);
        _unlit.SetData(_maps.Unlit);
        _light.SetData(_maps.Light);
        _haze.SetData(_maps.Haze);

        if (_lit == null || _lit.Width != place.Width || _lit.Height != place.Height)
        {
            _lit?.Dispose();
            _lit = new RenderTarget2D(device, place.Width, place.Height);
        }
        device.SetRenderTarget(_lit);
        var all = new Rectangle(0, 0, place.Width, place.Height);
        Lay(_unlit, all, BlendState.Opaque, SamplerState.PointClamp);
        Lay(_light, all, s_times, SamplerState.LinearClamp);
        device.SetRenderTarget(null);
    }

    public void Draw(Rectangle place)
    {
        Lay(_picture, place, BlendState.Opaque, SamplerState.PointClamp);
        if (!_lights)
            return;
        Lay(_lit!, place, s_plus, SamplerState.PointClamp);
        Lay(_haze, place, s_plus, SamplerState.LinearClamp);
    }

    public void Dispose()
    {
        foreach (Texture2D? texture in (ReadOnlySpan<Texture2D?>)[_picture, _unlit, _light, _haze, _lit])
            texture?.Dispose();
    }

    private void Lay(Texture2D what, Rectangle place, BlendState blend, SamplerState sampler)
    {
        batch.Begin(blendState: blend, samplerState: sampler);
        batch.Draw(what, place, Color.White);
        batch.End();
    }
}
