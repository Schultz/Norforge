using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Norforge.SuperMetroid;

/// <summary>
/// The buttons of each frame since the power came on, and what else the game goes by: the save it began with, and how wide the picture is
/// (<see cref="View"/>: who is awake). Played again, the same happens.
/// </summary>
/// <remarks>
/// As text, a line for each change: "100 4", the buttons as <see cref="SnesConsole.RunFrame"/> has them, and for how many frames; "width 398", from there on;
/// "wide" is the same as that one. "consolegame": <see cref="View.WidensGame"/> is off. "patched ...": <see cref="Patched"/>. "end ..." is <see cref="SumOf"/> after the last frame.
/// The save is in a .srm of the same name beside it. Both can be in a .zip: a report.
/// </remarks>
public sealed class RecordedRun
{
    public const int Wide = 398;   // 16:9

    /// <param name="Width">0: not told, as the console.</param>
    public readonly record struct Part(int Buttons, int Frames, int Width);

    public List<Part> Parts { get; } = [];
    /// <summary>Null: empty.</summary>
    public byte[]? Save { get; set; }
    public bool WidensGame { get; set; } = true;
    public string? End { get; set; }
    /// <summary>The MD5 of the ROM that a patch made (<see cref="GameAssets.RomHash"/>); null: the original game.</summary>
    public string? Patched { get; set; }
    /// <summary>It is a run of the game with this data.</summary>
    public bool IsFor(GameAssets assets) => Patched == (assets.Patch == null ? null : assets.RomHash);
    public int Frames => Parts.Sum(p => p.Frames);

    public void Add(int buttons, int width)
    {
        if (Parts.Count > 0 && Parts[^1] is var last && last.Buttons == buttons && last.Width == width)
            Parts[^1] = last with { Frames = last.Frames + 1 };
        else
            Parts.Add(new(buttons, 1, width));
    }

    /// <summary>Of all that the game remembers: two that are the same did the same.</summary>
    public static string SumOf(SnesConsole console)
    {
        using var sum = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        sum.AppendData(console.Memory);
        sum.AppendData(console.Save);
        return Convert.ToHexStringLower(sum.GetHashAndReset().AsSpan(0, 8));
    }

    public void Write(TextWriter to)
    {
        if (!WidensGame)
            to.Write("consolegame\n");
        if (Patched != null)
            to.Write($"patched {Patched}\n");
        int width = 0;
        foreach (Part part in Parts)
        {
            if (part.Width != width)
                to.Write(string.Create(CultureInfo.InvariantCulture, $"width {width = part.Width}\n"));
            to.Write(string.Create(CultureInfo.InvariantCulture, $"{part.Buttons:X3} {part.Frames}\n"));
        }
        if (End != null)
            to.Write($"end {End}\n");
    }

    /// <param name="file">A .run, or a report with one in it.</param>
    /// <exception cref="InvalidDataException">It is neither.</exception>
    public static RecordedRun Read(string file)
    {
        if (!Path.GetExtension(file).Equals(".zip", StringComparison.OrdinalIgnoreCase))
        {
            string beside = Path.ChangeExtension(file, ".srm");
            using var text = new StreamReader(file);
            return Read(text, File.Exists(beside) ? File.ReadAllBytes(beside) : null);
        }
        using ZipArchive zip = ZipFile.OpenRead(file);
        ZipArchiveEntry entry = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".run", StringComparison.Ordinal)) ?? throw new InvalidDataException("There is no run in that file");
        byte[]? save = null;
        if (zip.GetEntry(Path.ChangeExtension(entry.FullName, ".srm")) is { Length: SnesConsole.SaveSize } saved)
        {
            using Stream from = saved.Open();
            from.ReadExactly(save = new byte[SnesConsole.SaveSize]);
        }
        using var lines = new StreamReader(entry.Open());
        return Read(lines, save);
    }

    private static RecordedRun Read(TextReader text, byte[]? save)
    {
        if (save is { Length: not SnesConsole.SaveSize })
            throw new InvalidDataException("Its save is not one of Super Metroid");
        var run = new RecordedRun { Save = save };
        int width = 0;
        while (text.ReadLine() is { } line)
            switch (line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                case []: break;
                case ["wide"]: width = Wide; break;
                case ["consolegame"]: run.WidensGame = false; break;
                case ["width", var w] when int.TryParse(w, CultureInfo.InvariantCulture, out width): break;
                case ["patched", var rom]: run.Patched = rom; break;
                case ["end", var sum]: run.End = sum; break;
                case [var b, var n] when int.TryParse(b, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int buttons) && int.TryParse(n, CultureInfo.InvariantCulture, out int frames) && frames > 0:
                    run.Parts.Add(new(buttons, frames, width));
                    break;
                default: throw new InvalidDataException($"A run has no line '{line}'");
            }
        return run;
    }
}
