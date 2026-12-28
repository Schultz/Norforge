using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Norforge.Api;

namespace Norforge;

/// <summary>What Norforge writes and draws over the game with: its font, its colors.</summary>
internal sealed class Pen : IDisposable
{
    public static readonly Color Ground = new(18, 12, 20, 235), Edge = new(255, 116, 52), Words = new(241, 232, 234), Dim = new(190, 172, 186);

    private readonly SpriteBatch _batch;
    private readonly PictureTextures _textures;
    private readonly FontSystem _font = new();
    private readonly Texture2D _white;

    public Pen(GraphicsDevice device, SpriteBatch batch, PictureTextures textures)
    {
        (_batch, _textures) = (batch, textures);
        _font.AddFont(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fonts", "Inter.ttf")));
        _white = new Texture2D(device, 1, 1);
        _white.SetData([Color.White]);
    }

    public SpriteFontBase Font(float size) => _font.GetFont(size);

    public void Fill(Rectangle place, Color color) => _batch.Draw(_white, place, Color.FromNonPremultiplied(color.R, color.G, color.B, 255) * (color.A / 255f));

    /// <param name="faint">Of what is not earned.</param>
    public void DrawPicture(Picture? picture, Rectangle place, float opacity, bool faint = false)
    {
        if (picture != null && _textures.Of(picture) is { } texture)
            _batch.Draw(texture, place, (faint ? new Color(95, 88, 98) : Color.White) * opacity);
        else
            Fill(place, new Color(70, 50, 74) * opacity);   // not there yet
    }

    /// <summary>As much of it as there is room for.</summary>
    public static string Cut(SpriteFontBase font, string text, int width)
    {
        if (font.MeasureString(text).X <= width)
            return text;
        int length = text.Length;
        while (length > 0 && font.MeasureString(text[..length] + "...").X > width)
            length--;
        return text[..length] + "...";
    }

    public static List<string> Lines(SpriteFontBase font, string text, int width, int most)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            string longer = line.Length == 0 ? word : $"{line} {word}";
            if (line.Length > 0 && font.MeasureString(longer).X > width)
            {
                lines.Add(line);
                line = word;
            }
            else
                line = longer;
        }
        if (line.Length > 0)
            lines.Add(line);
        if (lines.Count > most)
        {
            lines.RemoveRange(most, lines.Count - most);
            lines[^1] += "...";
        }
        return lines;
    }

    public void Dispose()
    {
        _font.Dispose();
        _white.Dispose();
    }
}
