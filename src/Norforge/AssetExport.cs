using System.Buffers.Binary;
using System.IO.Compression;
using System.IO.Hashing;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Norforge.Api;
using Norforge.SuperMetroid;

namespace Norforge;

/// <summary>
/// --export: the game's data in files that any program opens. The rooms and tile sets as pictures, the sounds as WAV, the rooms
/// as JSON, and under raw/ the assets themselves, as a mod gets and replaces them.
/// </summary>
internal static unsafe class AssetExport
{
    private sealed record Tiles(byte[] Pixels, uint[] Colors, ushort[] Blocks);

    public static void Write(GameAssets assets, string folder, Action<string> say)
    {
        // For the names of the enemies, which are found by the banks
        _ = new SnesConsole(assets, null);
        foreach (string name in assets.Names)
            Save(Path.Combine(folder, "raw", name + ".bin"), assets.Get(name));

        byte[] banks = assets.MakeImage();
        var sets = new Tiles?[AssetBuilder.TileSets];
        for (int i = 0; i < sets.Length; i++)
        {
            sets[i] = ReadTiles(assets, banks, i);
            if (sets[i] is { } tiles)
                SavePicture(Path.Combine(folder, "tilesets", $"{i:X2}.png"), 32 * 16, 32 * 16, (pixels, width) =>
                {
                    for (int block = 0; block < 0x400; block++)
                        DrawBlock(tiles, block, pixels, width, block % 32 * 16, block / 32 * 16);
                });
        }

        int pictures = 0;
        var rooms = new List<object>();
        foreach (int room in AssetBuilder.Rooms(banks))
        {
            byte* header = Rtl.RomPtr(0x8F, (ushort)room);
            var states = new List<object>();
            var drawn = new HashSet<(string?, int)>();
            foreach (int at in AssetBuilder.States(banks, room))
            {
                byte* state = Rtl.RomPtr(0x8F, (ushort)at);
                string? level = assets.NameOf((uint)(Rtl.Word(state) | state[2] << 16));
                int set = state[3];
                states.Add(new { state = $"{at:X4}", level, tileset = $"{set:X2}", music = $"{state[4]:X2} {state[5]:X2}", enemies = Enemies(Rtl.Word(state + 8)) });
                if (level != null && drawn.Add((level, set)) && set < sets.Length && sets[set] is { } tiles)
                {
                    SaveRoom(Path.Combine(folder, "rooms", $"{room:X4}{(drawn.Count > 1 ? $"-{drawn.Count}" : "")}.png"), assets.Get(level), tiles, header[4] * 16, header[5] * 16);
                    pictures++;
                }
            }
            rooms.Add(new
            {
                room = $"{room:X4}", area = ((Area)header[1]).ToString(), mapX = header[2], mapY = header[3], widthInScreens = header[4], heightInScreens = header[5],
                doorsTo = AssetBuilder.Doors(banks, room).Select(d => $"{Rtl.RomWord(0x83, d):X4}"), states,
            });
        }
        Save(Path.Combine(folder, "rooms.json"), JsonSerializer.SerializeToUtf8Bytes(rooms, new JsonSerializerOptions { WriteIndented = true }));
        int sounds = SaveSamples(assets, Path.Combine(folder, "samples"));
        say($"{rooms.Count} rooms ({pictures} pictures), {sets.Count(s => s != null)} tile sets, {sounds} sound samples, {assets.Names.Count()} raw assets in {folder}");
    }

    private static IEnumerable<object> Enemies(int at)
    {
        var enemies = new List<object>();
        for (; at >= 0x8000 && Rtl.RomWord(0xA1, at) is var kind && kind != 0xffff && enemies.Count < 32; at += 16)
            enemies.Add(new { kind = new EnemyKind(kind).Name, x = Rtl.RomWord(0xA1, at + 2), y = Rtl.RomWord(0xA1, at + 4) });
        return enemies;
    }

    // Null: Ceres's turning rooms, whose tiles are of another form
    private static Tiles? ReadTiles(GameAssets assets, byte[] banks, int set)
    {
        int at = BitConverter.ToUInt16(banks, 0x7E7A7 + set * 2);
        byte[] Part(int i) => assets.Unpacked((uint)(BitConverter.ToUInt16(banks, 0x78000 | at + i & 0x7fff) | banks[0x78000 | at + i + 2 & 0x7fff] << 16))
            ?? throw new InvalidDataException($"Tile set {set:X2} is not among the assets");
        byte[] own = Part(3), palette = Part(6), table = Part(0);
        if (own.Length > 0x5000 && set is >= 0x11 and <= 0x14)
            return null;

        // As the game puts them in the picture chip's memory: the room's own tiles, then those that all share
        byte[] vram = new byte[0x8000];
        own.AsSpan(0, Math.Min(own.Length, vram.Length)).CopyTo(vram);
        byte[] common = assets.Get("tilesets/common/tiles");
        common.AsSpan(0, Math.Min(common.Length, 0x3000)).CopyTo(vram.AsSpan(0x5000));
        byte[] pixels = new byte[0x400 * 64];
        for (int i = 0; i < pixels.Length; i++)
        {
            int row = i / 64 * 32 + (i >> 3 & 7) * 2, bit = 7 - (i & 7);
            pixels[i] = (byte)(vram[row] >> bit & 1 | (vram[row + 1] >> bit & 1) << 1 | (vram[row + 16] >> bit & 1) << 2 | (vram[row + 17] >> bit & 1) << 3);
        }
        uint[] colors = new uint[128];
        for (int i = 0; i < colors.Length && i * 2 + 1 < palette.Length; i++)
        {
            int c = BitConverter.ToUInt16(palette, i * 2);
            colors[i] = 0xff000000 | (uint)((c & 0x1f) << 3 | (c >> 5 & 0x1f) << 11 | (c >> 10 & 0x1f) << 19);
        }
        ushort[] blocks = new ushort[0x400 * 4];
        MemoryMarshal.Cast<byte, ushort>(assets.Get("tilesets/common/table"))[..0x400].CopyTo(blocks);
        var ownBlocks = MemoryMarshal.Cast<byte, ushort>(table);
        ownBlocks[..Math.Min(ownBlocks.Length, 0xC00)].CopyTo(blocks.AsSpan(0x400));
        return new(pixels, colors, blocks);
    }

    /// <param name="block">Its number, and in bits 10 and 11 whether it is turned over.</param>
    private static void DrawBlock(Tiles tiles, int block, uint[] pixels, int width, int x, int y)
    {
        int turned = (block & 0x400) != 0 ? 15 : 0, over = (block & 0x800) != 0 ? 15 : 0;
        for (int i = 0; i < 256; i++)
        {
            int px = i & 15 ^ turned, py = i >> 4 ^ over;
            int tile = tiles.Blocks[(block & 0x3ff) * 4 + (py >> 3) * 2 + (px >> 3)];
            int tx = (px & 7) ^ ((tile & 0x4000) != 0 ? 7 : 0), ty = (py & 7) ^ ((tile & 0x8000) != 0 ? 7 : 0);
            int color = tiles.Pixels[(tile & 0x3ff) * 64 + ty * 8 + tx];
            if (color != 0)
                pixels[(y + (i >> 4)) * width + x + (i & 15)] = tiles.Colors[(tile >> 10 & 7) * 16 + color];
        }
    }

    // A level: the size of its blocks, the blocks, a byte more for each, then those behind, when there are any
    private static void SaveRoom(string file, byte[] level, Tiles tiles, int columns, int rows) =>
        SavePicture(file, columns * 16, rows * 16, (pixels, width) =>
        {
            Array.Fill(pixels, 0xff000000);
            int size = BitConverter.ToUInt16(level), behind = 2 + size + size / 2;
            foreach (int layer in (ReadOnlySpan<int>)[behind, 2])
                for (int i = 0; i < columns * rows && i < size / 2 && layer + i * 2 + 1 < level.Length; i++)
                    DrawBlock(tiles, BitConverter.ToUInt16(level, layer + i * 2) & 0xfff, pixels, width, i % columns * 16, i / columns * 16);
        });

    // The chip's samples are where a table at 0x6D00 of its memory says; each music brings its own over the engine's
    private static int SaveSamples(GameAssets assets, string folder)
    {
        var done = new HashSet<ulong>();
        foreach (string name in assets.Names.Where(n => n.StartsWith("sound/")).OrderByDescending(n => n == "sound/engine"))
        {
            byte[] memory = new byte[0x10000];
            LoadBlock(assets.Get("sound/engine"), memory);
            LoadBlock(assets.Get(name), memory);
            for (int i = 0; i < 0x28; i++)
            {
                int start = BitConverter.ToUInt16(memory, 0x6D00 + i * 4);
                if (start < 0x6E00 || start == 0xffff)
                    continue;
                short[] sound = Decode(memory, start);
                ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(sound.AsSpan());
                if (sound.Length >= 32 && done.Add(XxHash3.HashToUInt64(bytes)))
                    SaveWave(Path.Combine(folder, $"{Path.GetFileName(name)}-{i:X2}.wav"), bytes);
            }
        }
        return done.Count;
    }

    private static void LoadBlock(byte[] block, byte[] memory)
    {
        for (int at = 0; BitConverter.ToUInt16(block, at) is var size && size != 0; at += size + 4)
            for (int i = 0, to = BitConverter.ToUInt16(block, at + 2); i < size; i++)
                memory[to + i & 0xffff] = block[at + 4 + i];
    }

    // Blocks of nine bytes: how loud and by which rule, then sixteen steps from what came before
    private static short[] Decode(byte[] memory, int at)
    {
        var sound = new List<short>();
        int before = 0, old = 0;
        for (; at + 9 <= memory.Length; at += 9)
        {
            int header = memory[at], shift = header >> 4, rule = header >> 2 & 3;
            for (int i = 0; i < 16; i++)
            {
                int step = (sbyte)(memory[at + 1 + i / 2] << (i & 1) * 4) >> 4;
                step = shift <= 12 ? step << shift >> 1 : step < 0 ? -2048 : 0;
                step += rule switch
                {
                    1 => before * 15 / 16, 2 => before * 61 / 32 - old * 15 / 16, 3 => before * 115 / 64 - old * 13 / 16, _ => 0,
                };
                old = before;
                before = (short)(Math.Clamp(step, -0x8000, 0x7fff) * 2) >> 1;
                sound.Add((short)(before * 2));
            }
            if ((header & 1) != 0)
                break;
        }
        return [.. sound];
    }

    private static void SaveWave(string file, ReadOnlySpan<byte> sound)
    {
        const int Rate = 16000;   // the game plays each at many pitches: one in between
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8); writer.Write(36 + sound.Length); writer.Write("WAVEfmt "u8); writer.Write(16);
        writer.Write((short)1); writer.Write((short)1); writer.Write(Rate); writer.Write(Rate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write("data"u8); writer.Write(sound.Length); writer.Write(sound);
        Save(file, stream.ToArray());
    }

    private static void SavePicture(string file, int width, int height, Action<uint[], int> draw)
    {
        uint[] pixels = new uint[width * height];
        draw(pixels, width);
        using var packed = new MemoryStream();
        using (var zlib = new ZLibStream(packed, CompressionLevel.Fastest, true))
            for (int y = 0; y < height; y++)
            {
                zlib.WriteByte(0);
                zlib.Write(MemoryMarshal.AsBytes(pixels.AsSpan(y * width, width)));
            }
        using var png = new MemoryStream();
        png.Write([0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10]);
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;   // bits
        header[9] = 6;   // red, green, blue, alpha
        Chunk("IHDR", header);
        Chunk("IDAT", packed.ToArray());
        Chunk("IEND", []);
        Save(file, png.ToArray());

        void Chunk(string kind, byte[] data)
        {
            byte[] all = [.. Encoding.ASCII.GetBytes(kind), .. data], number = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
            png.Write(number);
            png.Write(all);
            BinaryPrimitives.WriteUInt32BigEndian(number, Crc32.HashToUInt32(all));
            png.Write(number);
        }
    }

    private static void Save(string file, byte[] data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllBytes(file, data);
    }
}
