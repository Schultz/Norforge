using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Norforge;

/// <summary>
/// The game's data, made once from the player's ROM by <see cref="AssetBuilder"/>; the ROM is not needed after. A zip file with
/// a file for each thing: the levels, tile sets, palettes and scenes unpacked, the music, and in banks/ the tables that the
/// game's code reads by their address (rooms, enemies, animations, sprites' tiles).
/// </summary>
public sealed class GameAssets
{
    public const string FileName = "supermetroid_assets.dat";
    /// <summary>One more each time the builder makes something else: files made before are made again.</summary>
    public const int Version = 3;
    private const string IndexName = "index.json";

    /// <param name="Packed">Where the ROM has each unpacked thing: the game asks for them by these addresses.</param>
    /// <param name="Sound">The same for the blocks for the sound chip.</param>
    /// <param name="RomHash">The MD5 of the ROM without a copier's header: how RetroAchievements knows the game.</param>
    /// <param name="Patch">What is known of the patches it was made with; null: none.</param>
    /// <param name="PatchStamp"><see cref="PatchedGame.Stamp"/> of them.</param>
    /// <param name="Numbers"><see cref="GameAssets.Numbers"/>.</param>
    private sealed record Index(int Version, string RomHash, SortedDictionary<string, string> Packed, SortedDictionary<string, string> Sound,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PatchInfo? Patch = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? PatchStamp = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SortedDictionary<string, ushort>? Numbers = null);

    private readonly SortedDictionary<string, byte[]> _files;
    private readonly Dictionary<uint, string> _packed, _sound;

    internal GameAssets(string romHash, SortedDictionary<string, byte[]> files, Dictionary<uint, string> packed, Dictionary<uint, string> sound) =>
        (RomHash, _files, _packed, _sound) = (romHash, files, packed, sound);

    public string RomHash { get; }

    /// <summary>The patches on the player's ROM that this data was made with (<see cref="PatchedGame"/>); null: the original game.</summary>
    public PatchInfo? Patch { get; internal set; }
    internal string? PatchStamp { get; set; }

    /// <summary>The numbers in the game's program that the patches change, by their instructions' addresses: <see cref="SuperMetroid.Rtl.Code"/>. Null: none.</summary>
    internal Dictionary<uint, ushort>? Numbers { get; set; }

    public IEnumerable<string> Names => _files.Keys;

    /// <summary>"levels/91F8-0", "tilesets/00/tiles", "sound/05", "banks/8F"...</summary>
    public byte[] Get(string name) => _files.TryGetValue(name, out byte[]? data) ? data : throw new KeyNotFoundException($"There is no asset {name}");

    /// <summary>
    /// Another in its place, of any size that the game has room for. To be done before the game starts for banks/; for the
    /// others, seen the next time the game loads it.
    /// </summary>
    public void Replace(string name, byte[] data)
    {
        byte[] was = Get(name);
        if (name.StartsWith("banks/") && data.Length != was.Length)
            throw new ArgumentException($"{name} must stay {was.Length} bytes long", nameof(data));
        _files[name] = data;
    }

    /// <summary>The unpacked thing that the ROM has at this address; null: it is not known, and is read packed from its bank.</summary>
    public byte[]? Unpacked(uint address) => _packed.TryGetValue(address, out string? name) ? _files[name] : null;
    public byte[]? SoundBlock(uint address) => _sound.TryGetValue(address, out string? name) ? _files[name] : null;

    /// <summary>The name of what the ROM has at this address.</summary>
    public string? NameOf(uint address) => _packed.GetValueOrDefault(address);

    /// <summary>The banks at their places, 4 MB, the last one twice if there are no more than 3.</summary>
    public byte[] MakeImage()
    {
        byte[] image = new byte[0x400000];
        foreach (var (name, data) in _files)
            if (name.StartsWith("banks/"))
                data.CopyTo(image, (Convert.ToInt32(name["banks/".Length..], 16) & 0x7f) << 15);
        if (!_files.Keys.Any(name => string.CompareOrdinal(name, "banks/E0") >= 0 && name.StartsWith("banks/")))   // a patch can fill them
            image.AsSpan(0x200000, 0x100000).CopyTo(image.AsSpan(0x300000));
        return image;
    }

    /// <summary>Why the file cannot be used; null: it can.</summary>
    public static string? Problem(string path)
    {
        if (!File.Exists(path))
            return "it was not made yet";
        try
        {
            using ZipArchive zip = ZipFile.OpenRead(path);
            int version = ReadIndex(zip).Version;
            return version == Version ? null : $"it is of version {version}, not {Version}";
        }
        catch (Exception e) when (e is InvalidDataException or JsonException)
        {
            return $"it is damaged ({e.Message})";
        }
    }

    /// <summary>Of data that has no <see cref="Problem"/>, without reading the rest.</summary>
    public static PatchInfo? PatchOf(string path)
    {
        using ZipArchive zip = ZipFile.OpenRead(path);
        return ReadIndex(zip).Patch;
    }

    /// <summary>Which patches it was made with; null: none. As <see cref="PatchOf"/>.</summary>
    public static string? StampOf(string path)
    {
        using ZipArchive zip = ZipFile.OpenRead(path);
        return ReadIndex(zip).PatchStamp;
    }

    public static GameAssets Load(string path)
    {
        using ZipArchive zip = ZipFile.OpenRead(path);
        Index index = ReadIndex(zip);
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (ZipArchiveEntry entry in zip.Entries)
        {
            if (entry.FullName == IndexName)
                continue;
            byte[] data = new byte[entry.Length];
            using Stream stream = entry.Open();
            stream.ReadExactly(data);
            files[Path.ChangeExtension(entry.FullName, null)] = data;
        }
        return new(index.RomHash, files, ByAddress(index.Packed), ByAddress(index.Sound))
        {
            Patch = index.Patch,
            PatchStamp = index.PatchStamp,
            Numbers = index.Numbers?.ToDictionary(p => Convert.ToUInt32(p.Key, 16), p => p.Value),
        };

        static Dictionary<uint, string> ByAddress(SortedDictionary<string, string> from) => from.ToDictionary(p => Convert.ToUInt32(p.Key, 16), p => p.Value);
    }

    private static Index ReadIndex(ZipArchive zip)
    {
        using Stream stream = (zip.GetEntry(IndexName) ?? throw new InvalidDataException($"no {IndexName}")).Open();
        return JsonSerializer.Deserialize<Index>(stream) ?? throw new InvalidDataException($"{IndexName} is empty");
    }

    /// <summary>Whole before it takes the place of the one before.</summary>
    public void Save(string path)
    {
        string unfinished = path + ".new";
        using (var file = File.Create(unfinished))
        using (var zip = new ZipArchive(file, ZipArchiveMode.Create))
        {
            using (Stream stream = NewEntry(zip, IndexName))
                JsonSerializer.Serialize(stream, new Index(Version, RomHash, ByText(_packed), ByText(_sound), Patch, PatchStamp,
                    Numbers == null ? null : new(Numbers.ToDictionary(p => $"{p.Key:X6}", p => p.Value))), new JsonSerializerOptions { WriteIndented = true });
            foreach (var (name, data) in _files)
            {
                using Stream stream = NewEntry(zip, name + ".bin");
                stream.Write(data);
            }
        }
        File.Move(unfinished, path, true);

        // Without the hour, so that the same ROM always gives the same file
        static Stream NewEntry(ZipArchive zip, string name)
        {
            ZipArchiveEntry entry = zip.CreateEntry(name);
            entry.LastWriteTime = new DateTimeOffset(1994, 3, 19, 0, 0, 0, TimeSpan.Zero);
            return entry.Open();
        }
        static SortedDictionary<string, string> ByText(Dictionary<uint, string> from) => new(from.ToDictionary(p => $"{p.Key:X6}", p => p.Value));
    }
}
