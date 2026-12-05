using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Alicia.Core.Server;

/// <summary>
/// Shared Zstandard-compressed, SHA-256 verified binary archive codec for Alicia bundles.
/// </summary>
internal static class AliceBundleCodec
{
    internal const int HeaderLength = 44;
    internal const int MaxPayloadBytes = 256 * 1024 * 1024;

    public static Dictionary<string, byte[]> Read(string path, ReadOnlySpan<byte> expectedMagic, string displayName)
    {
        byte[] bytes = File.ReadAllBytes(path);
        if (bytes.Length < HeaderLength || bytes.Length > MaxPayloadBytes + HeaderLength)
            throw new InvalidDataException($"Invalid {displayName} file length.");

        ReadOnlySpan<byte> header = bytes.AsSpan(0, HeaderLength);
        if (!header[..expectedMagic.Length].SequenceEqual(expectedMagic))
            throw new InvalidDataException($"Invalid {displayName} signature.");

        int length = BinaryPrimitives.ReadInt32LittleEndian(header[8..12]);
        if (length <= 0 || length > MaxPayloadBytes)
            throw new InvalidDataException($"Invalid {displayName} payload length.");

        if (!CryptographicOperations.FixedTimeEquals(header[12..44], SHA256.HashData(bytes.AsSpan(HeaderLength))))
            throw new InvalidDataException($"The {displayName} checksum does not match.");

        using var compressed = new MemoryStream(bytes, HeaderLength, bytes.Length - HeaderLength, writable: false);
        using var decoder = new ZstandardStream(compressed, CompressionMode.Decompress);
        byte[] raw = new byte[length];
        decoder.ReadExactly(raw);
        if (decoder.ReadByte() != -1)
            throw new InvalidDataException($"Unexpected trailing data in {displayName}.");

        return ParsePayload(raw, displayName);
    }

    public static void Write(
        string outputFilePath,
        ReadOnlySpan<byte> magic,
        IReadOnlyDictionary<string, byte[]> entries,
        string displayName)
    {
        if (magic.Length != 8)
            throw new ArgumentException("Bundle magic must be 8 bytes.", nameof(magic));

        var sorted = new SortedDictionary<string, byte[]>(entries is IDictionary<string, byte[]> d ? d : new Dictionary<string, byte[]>(entries), StringComparer.Ordinal);
        using var rawStream = new MemoryStream();
        using (var writer = new BinaryWriter(rawStream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(sorted.Count);
            foreach (var (rel, data) in sorted)
            {
                byte[] pathBytes = Encoding.UTF8.GetBytes(rel);
                writer.Write(pathBytes.Length);
                writer.Write(pathBytes);
                writer.Write(data.Length);
                writer.Write(data);
            }
        }

        if (rawStream.Length > MaxPayloadBytes)
            throw new InvalidDataException($"The {displayName} raw payload exceeds the size limit.");

        byte[] rawBytes = rawStream.GetBuffer();
        int rawLength = (int)rawStream.Length;

        using var compressed = new MemoryStream();
        using (var encoder = new ZstandardStream(compressed, CompressionMode.Compress, leaveOpen: true))
            encoder.Write(rawBytes, 0, rawLength);

        ReadOnlySpan<byte> compressedSpan = compressed.GetBuffer().AsSpan(0, (int)compressed.Length);
        Span<byte> header = stackalloc byte[HeaderLength];
        magic.CopyTo(header);
        BinaryPrimitives.WriteInt32LittleEndian(header[8..12], rawLength);
        SHA256.HashData(compressedSpan, header[12..44]);

        string fullOut = Path.GetFullPath(outputFilePath);
        string outDir = Path.GetDirectoryName(fullOut)!;
        Directory.CreateDirectory(outDir);
        string temp = Path.Combine(outDir, $".{Path.GetFileName(fullOut)}.{Guid.NewGuid():N}.tmp");
        try
        {
            using (var fs = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                fs.Write(header);
                fs.Write(compressedSpan);
                fs.Flush();
            }
            File.Move(temp, fullOut, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    private static Dictionary<string, byte[]> ParsePayload(byte[] raw, string displayName)
    {
        using var ms = new MemoryStream(raw, writable: false);
        using var reader = new BinaryReader(ms, Encoding.UTF8, leaveOpen: false);

        int count = reader.ReadInt32();
        if (count < 0)
            throw new InvalidDataException($"Invalid {displayName} entry count.");

        var files = new Dictionary<string, byte[]>(count, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < count; i++)
        {
            int pathLen = reader.ReadInt32();
            if (pathLen <= 0 || pathLen > 4096)
                throw new InvalidDataException($"Invalid {displayName} entry path length.");
            string rel = AssetArchive.NormalizeRelative(Encoding.UTF8.GetString(reader.ReadBytes(pathLen)));

            int dataLen = reader.ReadInt32();
            if (dataLen < 0 || dataLen > MaxPayloadBytes)
                throw new InvalidDataException($"Invalid {displayName} entry data length.");
            byte[] data = reader.ReadBytes(dataLen);
            if (data.Length != dataLen)
                throw new EndOfStreamException($"Unexpected end of {displayName} payload.");

            files[rel] = data;
        }

        return files;
    }
}
