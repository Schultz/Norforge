using System.Security.Cryptography;

namespace Norforge;

/// <summary>The player's ROM, checked before anything runs it.</summary>
public static class RomFile
{
    /// <summary>SHA-1 of Super Metroid (Japan, USA), the only version sm knows, without a copier's header.</summary>
    public const string Sha1 = "da957f0d63d14cb441d215462904c4fa8519c613";
    public const int Size = 0x300000;
    private const int HeaderSize = 0x200;

    /// <summary>The ROM as the console sees it: 4 MB, the last one twice.</summary>
    public static byte[] Load(string path)
    {
        byte[] data = File.ReadAllBytes(path), rom = new byte[0x400000];
        data.AsSpan(data.Length - Size).CopyTo(rom);
        rom.AsSpan(0x200000, 0x100000).CopyTo(rom.AsSpan(0x300000));
        return rom;
    }

    /// <summary>Why the file cannot be played; null: it can.</summary>
    public static string? Problem(string path)
    {
        if (!File.Exists(path))
            return $"There is no file {path}";
        long length = new FileInfo(path).Length;
        if (length != Size && length != Size + HeaderSize)
            return $"{Path.GetFileName(path)} is not a Super Metroid ROM (its size is not 3 MB)";
        byte[] data = File.ReadAllBytes(path);
        string sha1 = Convert.ToHexStringLower(SHA1.HashData(data.AsSpan(data.Length - Size)));
        return sha1 == Sha1 ? null : $"{Path.GetFileName(path)} is not the original Super Metroid (Japan, USA) ROM: a hack, a patch or another version";
    }
}
