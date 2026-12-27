using System.Buffers.Binary;
using System.IO.Compression;
using System.IO.Hashing;
using System.Runtime.InteropServices;
using System.Text;

namespace Norforge;

internal static class Png
{
    /// <param name="pixels">Red first, then green, blue and alpha.</param>
    public static byte[] Pack(uint[] pixels, int width)
    {
        int height = pixels.Length / width;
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
        return png.ToArray();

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
}
