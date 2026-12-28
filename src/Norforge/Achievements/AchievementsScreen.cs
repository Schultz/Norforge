using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Norforge;

/// <summary>The list of the achievements over the game, which waits meanwhile: the parts at the left, those of the one chosen at the right.</summary>
internal sealed class AchievementsScreen(GraphicsDevice device, SpriteBatch batch, Pen pen, PlayerAchievements achievements)
{
    private static readonly Color s_shade = new(8, 5, 10, 225), s_card = new(36, 24, 40, 255), s_earned = new(44, 64, 32, 255), s_full = new(168, 224, 104);

    private readonly List<AchievementSection> _sections = achievements.List();
    private int _section, _row, _rows = 1, _columns = 1;   // the first row shown; as many as there was room for

    public void Choose(int section) => (_section, _row) = (Math.Clamp(section, 0, _sections.Count - 1), 0);

    public void Move(int sections, int rows)
    {
        if (sections != 0)
            Choose((_section + sections + _sections.Count) % _sections.Count);
        _row += rows;   // kept inside when it is drawn: that depends on the window
    }

    public void Draw(string closeKey)
    {
        int width = device.Viewport.Width, height = device.Viewport.Height, unit = Math.Max(1, Math.Min(height / 100, width / 130)), edge = unit * 4;
        SpriteFontBase large = pen.Font(unit * 5), title = pen.Font(unit * 3), text = pen.Font(unit * 2.4f);
        batch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.LinearClamp);
        pen.Fill(new(0, 0, width, height), s_shade);
        batch.DrawString(large, "Achievements", new Vector2(edge, edge), Pen.Edge);
        string all = achievements.On ? $"{_sections.Sum(Earned)} of {_sections.Sum(s => s.Lines.Count)} earned" : "Turned off for this profile";
        batch.DrawString(title, all, new Vector2(width - edge - title.MeasureString(all).X, edge + unit), Pen.Dim);

        // The parts, those around the chosen one when there are many
        int top = edge + unit * 9, bottom = height - edge - unit * 4, side = unit * 34, line = unit * 6;
        int shown = Math.Max(1, (bottom - top) / line), first = Math.Clamp(_section - shown / 2, 0, Math.Max(0, _sections.Count - shown));
        for (int i = first; i < Math.Min(_sections.Count, first + shown); i++)
        {
            var place = new Rectangle(edge, top + (i - first) * line, side, line - unit);
            if (i == _section)
            {
                pen.Fill(place, s_card);
                pen.Fill(new(place.X, place.Y, Math.Max(2, unit / 2), place.Height), Pen.Edge);
            }
            string count = $"{Earned(_sections[i])}/{_sections[i].Lines.Count}";
            int countWidth = (int)text.MeasureString(count).X, y = place.Y + (place.Height - title.LineHeight) / 2;
            string name = Pen.Cut(title, _sections[i].Name, side - countWidth - unit * 5);
            batch.DrawString(title, name, new Vector2(place.X + unit * 2, y), i == _section ? Pen.Words : Pen.Dim);
            batch.DrawString(text, count, new Vector2(place.Right - unit - countWidth, place.Y + (place.Height - text.LineHeight) / 2), Pen.Dim);
        }

        // Those of the chosen one
        List<AchievementLine> lines = _sections[_section].Lines;
        int left = edge + side + unit * 3, room = width - edge - left - unit * 2, card = unit * 14, step = card + unit;
        _columns = room > unit * 110 ? 2 : 1;
        _rows = Math.Max(1, (bottom - top + unit) / step);
        int rows = (lines.Count + _columns - 1) / _columns, across = (room - unit * (_columns - 1)) / _columns;
        _row = Math.Clamp(_row, 0, Math.Max(0, rows - _rows));
        for (int i = _row * _columns; i < Math.Min(lines.Count, (_row + _rows) * _columns); i++)
            DrawCard(lines[i], new(left + i % _columns * (across + unit), top + (i / _columns - _row) * step, across, card), unit, title, text);
        if (rows > _rows)
        {
            int whole = _rows * step - unit, bar = Math.Max(unit * 3, whole * _rows / rows), x = width - edge - unit;
            pen.Fill(new(x, top, unit, whole), s_card);
            pen.Fill(new(x, top + (whole - bar) * _row / (rows - _rows), unit, bar), Pen.Edge);
        }
        batch.DrawString(text, $"Left and right: the parts.   Up and down: the list.   {closeKey}: back to the game", new Vector2(edge, height - edge - text.LineHeight + unit), Pen.Dim);
        batch.End();
    }

    private static int Earned(AchievementSection section) => section.Lines.Count(l => l.Earned != null);

    private void DrawCard(AchievementLine of, Rectangle place, int unit, SpriteFontBase title, SpriteFontBase text)
    {
        bool earned = of.Earned != null;
        pen.Fill(place, earned ? s_earned : s_card);
        int picture = place.Height - unit * 4, x = place.X + unit * 2 + picture + unit * 2, right = place.Right - unit * 2;
        pen.DrawPicture(of.Picture(), new(place.X + unit * 2, place.Y + unit * 2, picture, picture), 1, !earned);
        string side = of.Earned?.ToString("d") ?? of.Progress;
        int sideWidth = (int)text.MeasureString(side).X;
        List<string> texts = Pen.Lines(text, of.Text, right - x, 2);
        int y = place.Y + (place.Height - title.LineHeight - texts.Count * text.LineHeight) / 2;
        batch.DrawString(title, Pen.Cut(title, of.Title, right - x - sideWidth - unit), new Vector2(x, y), Pen.Words);
        batch.DrawString(text, side, new Vector2(right - sideWidth, y + (title.LineHeight - text.LineHeight) / 2), Pen.Dim);
        y += title.LineHeight;
        foreach (string line in texts)
        {
            batch.DrawString(text, line, new Vector2(x, y), Pen.Dim);
            y += text.LineHeight;
        }
        if (!earned && of.Progress.Length > 0)
            pen.Fill(new(place.X, place.Bottom - Math.Max(2, unit / 2), (int)(place.Width * Math.Clamp(of.Part, 0, 1)), Math.Max(2, unit / 2)), s_full);
    }
}
