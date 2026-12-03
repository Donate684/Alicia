using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Core.Server;

/// <summary>A versioned snapshot of the persisted domains, with optional slot metadata.</summary>
public sealed class SaveArchive
{
    public const string FileName = "profile.alice";
    private const int MaxJsonBytes = 64 * 1024 * 1024;
    private const int HeaderLength = 44;
    private static ReadOnlySpan<byte> Magic => "ALICE\0\r\n"u8;
    private static readonly object[] WriteLocks = Enumerable.Range(0, 64).Select(_ => new object()).ToArray();

    // Windows can reject a replacement while an open reader still holds the previous file.
    // Retain bytes after closing the handle and do validation/decompression outside this gate.
    private static readonly object FileAccessGate = new();

    public const int CurrentVersion = 1;
    public int SchemaVersion { get; init; } = CurrentVersion;
    public required Dictionary<string, JsonElement> Domains { get; init; }
    public BackupSlotInfo? Slot { get; init; }

    public static object Gate(string directory) =>
        WriteLocks[(uint)StringComparer.OrdinalIgnoreCase.GetHashCode(Path.GetFullPath(directory)) % WriteLocks.Length];

    public static SaveArchive? ReadDirectory(string directory) =>
        CaptureDirectorySnapshot(directory) is { } bytes ? ReadSnapshot(bytes) : null;

    public static byte[]? CaptureDirectorySnapshot(string directory) =>
        CaptureFile(Path.Combine(directory, FileName));

    public static SaveArchive ReadFile(string path) =>
        ReadSnapshot(CaptureFile(path) ?? throw new FileNotFoundException("No .alice file was found.", path));

    private static byte[]? CaptureFile(string path)
    {
        lock (FileAccessGate)
        {
            try
            {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                if (file.Length < HeaderLength || file.Length > MaxJsonBytes + HeaderLength)
                    throw new InvalidDataException("Invalid .alice file length.");
                byte[] bytes = new byte[(int)file.Length];
                file.ReadExactly(bytes);
                return bytes;
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }
    }

    internal static SaveArchive ReadSnapshot(byte[] bytes)
    {
        if (bytes.Length < HeaderLength || bytes.Length > MaxJsonBytes + HeaderLength)
            throw new InvalidDataException("Invalid .alice file length.");
        ReadOnlySpan<byte> header = bytes.AsSpan(0, HeaderLength);
        if (!header[..Magic.Length].SequenceEqual(Magic))
            throw new InvalidDataException("Invalid .alice signature.");

        int length = BinaryPrimitives.ReadInt32LittleEndian(header[8..12]);
        if (length <= 0 || length > MaxJsonBytes)
            throw new InvalidDataException("Invalid .alice payload length.");

        // Verify every compressed byte, including the frame trailer, before decoding.
        // A streaming decompressor can supply all JSON before seeing a truncated trailer.
        if (!CryptographicOperations.FixedTimeEquals(header[12..44], SHA256.HashData(bytes.AsSpan(HeaderLength))))
            throw new InvalidDataException("The .alice checksum does not match.");

        using var payload = new MemoryStream(bytes, HeaderLength, bytes.Length - HeaderLength, writable: false);
        using var decoder = new ZstandardStream(payload, CompressionMode.Decompress);
        byte[] json = new byte[length];
        decoder.ReadExactly(json);
        if (decoder.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after the .alice payload.");

        var archive = JsonSerializer.Deserialize<SaveArchive>(json)
            ?? throw new InvalidDataException("Missing .alice payload.");
        archive.Validate();
        return archive;
    }

    private void Validate()
    {
        if (SchemaVersion != CurrentVersion)
            throw new InvalidDataException($"Unsupported .alice schema {SchemaVersion}.");
        if (Domains == null || Domains.Count == 0)
            throw new InvalidDataException("The .alice snapshot has no save domains.");
        foreach (var (name, value) in Domains)
            if (value.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Invalid .alice domain '{name}'.");
    }

    public void WriteDirectory(string directory, bool overwrite = true) => WriteFile(Path.Combine(directory, FileName), overwrite);

    public void WriteFile(string path, bool overwrite = true)
    {
        Validate();
        byte[] json = JsonSerializer.SerializeToUtf8Bytes(this);
        if (json.Length > MaxJsonBytes)
            throw new InvalidDataException("The .alice payload exceeds the size limit.");

        using var compressed = new MemoryStream();
        using (var encoder = new ZstandardStream(compressed, CompressionMode.Compress, leaveOpen: true))
            encoder.Write(json);
        if (compressed.Length > MaxJsonBytes)
            throw new InvalidDataException("The compressed .alice payload exceeds the size limit.");

        ReadOnlySpan<byte> data = compressed.GetBuffer().AsSpan(0, (int)compressed.Length);
        Span<byte> header = stackalloc byte[HeaderLength];
        Magic.CopyTo(header);
        BinaryPrimitives.WriteInt32LittleEndian(header[8..12], json.Length);
        SHA256.HashData(data, header[12..44]);

        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(directory);
        string temp = Path.Combine(directory, $".{FileName}.{Guid.NewGuid():N}.tmp");
        bool created = false;
        try
        {
            using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                created = true;
                file.Write(header);
                file.Write(data);
                file.Flush(flushToDisk: true);
            }

            lock (FileAccessGate)
                File.Move(temp, path, overwrite);
            created = false;
        }
        finally
        {
            if (created)
            {
                try { File.Delete(temp); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
