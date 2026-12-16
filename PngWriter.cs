using System.IO.Compression;

namespace PerlinNoiseTset;


public static class PngWriter
{
    private static readonly uint[] CrcTable = BuildCrcTable();

    private static uint[] BuildCrcTable()
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[n] = c;
        }
        return table;
    }

    private static uint Crc(byte[] type, byte[] data)
    {
        uint c = 0xFFFFFFFFu;
        foreach (byte b in type) c = CrcTable[(c ^ b) & 0xFF] ^ (c >> 8);
        foreach (byte b in data) c = CrcTable[(c ^ b) & 0xFF] ^ (c >> 8);
        return c ^ 0xFFFFFFFFu;
    }

    private static void WriteChunk(Stream s, string type, byte[] data)
    {
        byte[] typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        WriteBE(s, (uint)data.Length);
        s.Write(typeBytes, 0, 4);
        s.Write(data, 0, data.Length);
        WriteBE(s, Crc(typeBytes, data));
    }

    private static void WriteBE(Stream s, uint v)
    {
        s.WriteByte((byte)(v >> 24));
        s.WriteByte((byte)(v >> 16));
        s.WriteByte((byte)(v >> 8));
        s.WriteByte((byte)v);
    }

  
    public static void Save(string path, byte[] rgba, int width, int height, bool keepAlpha)
    {
        int channels = keepAlpha ? 4 : 3;
        int stride = width * channels;

        byte[] raw = new byte[(stride + 1) * height];
        for (int y = 0; y < height; y++)
        {
            int dst = y * (stride + 1);
            raw[dst++] = 0; // filter type: none
            int src = y * width * 4;
            if (keepAlpha)
            {
                Buffer.BlockCopy(rgba, src, raw, dst, stride);
            }
            else
            {
                for (int x = 0; x < width; x++)
                {
                    raw[dst++] = rgba[src];
                    raw[dst++] = rgba[src + 1];
                    raw[dst++] = rgba[src + 2];
                    src += 4;
                }
            }
        }

        byte[] compressed;
        using (var ms = new MemoryStream())
        {
            using (var z = new ZLibStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                z.Write(raw, 0, raw.Length);
            compressed = ms.ToArray();
        }

        byte[] ihdr = new byte[13];
        ihdr[0] = (byte)(width >> 24); ihdr[1] = (byte)(width >> 16); ihdr[2] = (byte)(width >> 8); ihdr[3] = (byte)width;
        ihdr[4] = (byte)(height >> 24); ihdr[5] = (byte)(height >> 16); ihdr[6] = (byte)(height >> 8); ihdr[7] = (byte)height;
        ihdr[8] = 8;                          // bit depth
        ihdr[9] = (byte)(keepAlpha ? 6 : 2);  // colour type: RGBA / RGB
        ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;

        using var file = File.Create(path);
        file.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, 0, 8);
        WriteChunk(file, "IHDR", ihdr);
        WriteChunk(file, "IDAT", compressed);
        WriteChunk(file, "IEND", Array.Empty<byte>());
    }
}
