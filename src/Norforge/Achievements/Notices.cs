using System.Diagnostics;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Norforge.Api;

namespace Norforge;

/// <param name="Badge">Asked for as it is drawn: it may come later.</param>
internal sealed record Notice(string Title, string Text, Func<Picture?>? Badge = null, bool Chimes = false);

/// <summary>
/// Words of Norforge's own over the game: one at a time at the bottom right, each a few seconds. Above them, small, the
/// badges of what is being tried, and how far something has come.
/// </summary>
internal sealed class Notices(GraphicsDevice device, SpriteBatch batch, Pen pen, int volume) : IDisposable
{
    private const double Shown = 5, Slides = 0.25, ProgressShown = 2;   // seconds

    private readonly Queue<Notice> _next = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly Dictionary<uint, Func<Picture?>> _tried = [];
    private Notice? _now;
    private double _since, _progressSince = -ProgressShown;
    private (string Text, Func<Picture?> Badge)? _progress;
    private SoundEffect? _chime;

    public void Say(Notice notice) => _next.Enqueue(notice);
    public void Say(string title, string text) => Say(new Notice(title, text));

    public void ShowTried(uint id, Func<Picture?> badge) => _tried[id] = badge;
    public void HideTried(uint id) => _tried.Remove(id);
    public void HideAllTried() => _tried.Clear();
    public void ShowProgress(string text, Func<Picture?> badge) => (_progress, _progressSince) = ((text, badge), _clock.Elapsed.TotalSeconds);

    /// <param name="still">For a picture: the last one, whole, not on its way.</param>
    public void Draw(bool still = false)
    {
        double time = _clock.Elapsed.TotalSeconds;
        if (_now != null && time - _since > Shown)
            _now = null;
        while (still && _next.Count > 1)
            _next.Dequeue();
        if (_now == null && _next.TryDequeue(out _now))
        {
            _since = time;
            if (_now.Chimes)
                Chime();
        }
        bool progress = _progress != null && time - _progressSince < ProgressShown;
        if (_now == null && !progress && _tried.Count == 0)
            return;

        int height = device.Viewport.Height, right = device.Viewport.Width, unit = Math.Max(1, height / 100), edge = unit * 2;
        batch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.LinearClamp);
        int bottom = height - edge;
        if (_now != null)
        {
            double from = Math.Min(time - _since, Shown - (time - _since));
            float there = still ? 1 : (float)Math.Clamp(from / Slides, 0, 1);
            bottom = DrawNotice(_now, right - edge, bottom, unit, there) - unit;
        }
        int badge = unit * 6, x = right - edge;
        if (progress)
        {
            var (text, of) = _progress!.Value;
            SpriteFontBase font = pen.Font(unit * 2.6f);
            int width = (int)font.MeasureString(text).X + badge + unit * 3;
            pen.Fill(new(x - width, bottom - badge, width, badge), Pen.Ground);
            pen.DrawPicture(of(), new(x - width, bottom - badge, badge, badge), 1);
            batch.DrawString(font, text, new Vector2(x - width + badge + unit, bottom - badge / 2 - font.LineHeight / 2), Pen.Words);
            x -= width + unit;
        }
        foreach (Func<Picture?> of in _tried.Values)
        {
            pen.DrawPicture(of(), new(x - badge, bottom - badge, badge, badge), 0.85f);
            x -= badge + unit;
        }
        batch.End();
    }

    /// <returns>Its top.</returns>
    private int DrawNotice(Notice notice, int right, int bottom, int unit, float there)
    {
        SpriteFontBase title = pen.Font(unit * 3), text = pen.Font(unit * 2.4f);
        int badge = notice.Badge != null ? unit * 10 : 0, widest = Math.Min(unit * 62, device.Viewport.Width - unit * 6 - badge);
        List<string> titles = Pen.Lines(title, notice.Title, widest, 1), texts = Pen.Lines(text, notice.Text, widest, 3);
        int words = (int)Math.Ceiling(Math.Max(titles.Max(l => title.MeasureString(l).X), texts.Count == 0 ? 0 : texts.Max(l => text.MeasureString(l).X)));
        int height = Math.Max(badge, titles.Count * title.LineHeight + texts.Count * text.LineHeight) + unit * 3;
        int width = badge + words + unit * (badge > 0 ? 5 : 4);
        int top = bottom - height, left = right - width + (int)((1 - there) * unit * 8);
        pen.Fill(new(left, top, width, height), Pen.Ground * there);
        pen.Fill(new(left, top, Math.Max(2, unit / 2), height), Pen.Edge * there);
        int x = left + unit * 2;
        if (badge > 0)
        {
            pen.DrawPicture(notice.Badge!(), new(x, top + (height - badge) / 2, badge, badge), there);
            x += badge + unit;
        }
        int y = top + (height - titles.Count * title.LineHeight - texts.Count * text.LineHeight) / 2;
        foreach (string line in titles)
        {
            batch.DrawString(title, line, new Vector2(x, y), Pen.Words * there);
            y += title.LineHeight;
        }
        foreach (string line in texts)
        {
            batch.DrawString(text, line, new Vector2(x, y), Pen.Dim * there);
            y += text.LineHeight;
        }
        return top;
    }

    // Two notes that fade
    private void Chime()
    {
        const int Rate = 44100;
        try
        {
            if (_chime == null)
            {
                byte[] sound = new byte[Rate * 9 / 10 * 2];
                for (int i = 0; i < sound.Length / 2; i++)
                {
                    double t = (double)i / Rate, second = t - 0.12;
                    double v = Note(t, 880) + (second > 0 ? Note(second, 1318.5) : 0);
                    BitConverter.TryWriteBytes(sound.AsSpan(i * 2), (short)(v * 6000));
                }
                _chime = new SoundEffect(sound, Rate, AudioChannels.Mono);
            }
            _chime.Play(volume / 100f, 0, 0);
        }
        catch (NoAudioHardwareException) { }

        static double Note(double t, double pitch) => Math.Min(1, t * 200) * Math.Exp(-6 * t) * (Math.Sin(2 * Math.PI * pitch * t) + 0.3 * Math.Sin(4 * Math.PI * pitch * t));
    }

    public void Dispose()
    {
        _chime?.Dispose();
    }
}
