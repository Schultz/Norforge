using System.Runtime.InteropServices;
using Norforge.Snes;
using Norforge.SuperMetroid;

/// <summary>
/// The C# console with a wide picture: its middle must be the C's, whatever is drawn beside it, and the game must not notice.
/// </summary>
internal sealed class WideWatch
{
    private readonly Ppu _ppu;
    private readonly byte[] _pixels;
    private readonly int _every;
    private readonly string? _folder;
    private int _frames, _wide;

    /// <param name="game">The game reaches as far as the picture: then it is no longer the C's, and nothing is compared.</param>
    public WideWatch(Ppu ppu, bool game)
    {
        View.Width = int.TryParse(Environment.GetEnvironmentVariable("SMDIFF_WIDTH"), out int width) ? width : 398;
        View.WidensGame = View.SpreadsHud = game;
        ppu.ChipSprites = !game;
        _ppu = ppu;
        _pixels = new byte[View.Width * Ppu.Height * 4];
        ppu.SetOutput(_pixels, View.Width * 4);
        // SMDIFF_PICTURES=folder,n: the picture of every n-th frame there
        if (Environment.GetEnvironmentVariable("SMDIFF_PICTURES")?.Split(',') is [var folder, var every])
            (_folder, _every) = (folder, int.Parse(every));
    }

    /// <param name="middle">Gets the 256 columns of the console's own picture.</param>
    public void End(byte[] middle)
    {
        for (int y = 0; y < Ppu.Height; y++)
            _pixels.AsSpan((y * View.Width + View.Origin) * 4, 256 * 4).CopyTo(middle.AsSpan(y * 256 * 4));
        _frames++;
        if ((View.Left | View.Right) != 0)
            _wide++;
        // What is rarely there, more often
        string rare = (Ram.power_bomb_explosion_status != 0 ? "p" : "") + (Ram.time_is_frozen_flag != 0 ? "x" : "") + (Ram.message_box_index != 0 ? "m" : "") + (Ram.boss_id != 0 ? "b" : "");
        if (_folder != null && _frames % (rare == "" ? _every : Math.Max(_every / 8, 1)) == 0)
            Save($"{_frames:000000}-{Ram.game_state:00}{rare}-{Ram.room_ptr:X4}", _pixels, View.Width);
    }

    public void SaveDifference(ReadOnlySpan<byte> c, ReadOnlySpan<byte> middle)
    {
        if (_folder == null)
            return;
        Save("different-c", c, 256);
        Save("different-middle", middle, 256);
        Save("different-wide", _pixels, View.Width);
    }

    private void Save(string name, ReadOnlySpan<byte> pixels, int width)
    {
        string file = Path.Combine(_folder!, name + ".ppm");
        byte[] rgb = new byte[width * Ppu.Height * 3];
        var from = MemoryMarshal.Cast<byte, uint>(pixels)[..(width * Ppu.Height)];
        for (int i = 0; i < from.Length; i++)
            (rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2]) = ((byte)(from[i] >> 16), (byte)(from[i] >> 8), (byte)from[i]);
        using var stream = File.Create(file);
        stream.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {width} {Ppu.Height} 255\n"));
        stream.Write(rgb);
    }

    public void Report() => Console.WriteLine($"wide: {View.Width} columns, {_wide} of {_frames} frames with the room beside the 256");
}
