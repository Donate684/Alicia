using System.Security.Cryptography;

namespace Alicia.Core.Server;

public enum ClientSyncState
{
    ClientNotSelected,
    BundleMissing,
    UpToDate,
    NeedsInstall,
    NeedsUpdate,
    GameRunning
}

public sealed record ClientSyncResult(
    ClientSyncState State,
    IReadOnlyList<string> UpdatedFiles,
    string? ErrorMessage = null);

/// <summary>
/// Zstandard-compressed, SHA-256 verified archive of the Endfield client patch and localization
/// (<c>version.dll</c>, <c>ext.dll</c>, <c>ru_font.ttf</c>, <c>alicia_ru.json</c>).
/// </summary>
public sealed class ClientArchive
{
    public const string FileName = "client.alice";
    public const string ClientExecutable = "Endfield_TAlpha.exe";
    private static ReadOnlySpan<byte> Magic => "ALICECLT"u8;

    public static readonly IReadOnlyList<string> RequiredFiles =
    [
        "version.dll",
        "ext.dll",
        "ru_font.ttf",
        "alicia_ru.json"
    ];

    private readonly Dictionary<string, byte[]> _files;
    private readonly Dictionary<string, string> _hashes;

    private ClientArchive(Dictionary<string, byte[]> files)
    {
        foreach (string required in RequiredFiles)
        {
            if (!files.ContainsKey(required))
                throw new InvalidDataException($"The {FileName} bundle is missing '{required}'.");
        }

        _files = files;
        _hashes = new Dictionary<string, string>(files.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (name, bytes) in files)
            _hashes[name] = Convert.ToHexString(SHA256.HashData(bytes));
    }

    public IReadOnlyDictionary<string, byte[]> Files => _files;
    public IReadOnlyDictionary<string, string> FileSha256 => _hashes;

    public static ClientArchive ReadFile(string path) =>
        new(AliceBundleCodec.Read(path, Magic, FileName));

    public static int PackFiles(string distDirectory, string translationJsonPath, string outputFilePath)
    {
        string fullDist = Path.GetFullPath(distDirectory);
        string fullTranslation = Path.GetFullPath(translationJsonPath);

        var entries = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (string dllOrFont in new[] { "version.dll", "ext.dll", "ru_font.ttf" })
        {
            string source = Path.Combine(fullDist, dllOrFont);
            if (!File.Exists(source))
                throw new FileNotFoundException($"Missing required client patch file '{source}'.", source);
            entries[dllOrFont] = File.ReadAllBytes(source);
        }

        if (!File.Exists(fullTranslation))
            throw new FileNotFoundException($"Missing exported translation file '{fullTranslation}'.", fullTranslation);
        entries["alicia_ru.json"] = File.ReadAllBytes(fullTranslation);

        AliceBundleCodec.Write(outputFilePath, Magic, entries, FileName);
        return entries.Count;
    }

    public ClientSyncState InspectClient(string clientDirectory)
    {
        if (string.IsNullOrWhiteSpace(clientDirectory) ||
            !File.Exists(Path.Combine(clientDirectory, ClientExecutable)))
            return ClientSyncState.ClientNotSelected;

        bool anyMissing = false;
        bool anyDifferent = false;

        foreach (var (name, expectedHash) in _hashes)
        {
            string targetPath = Path.Combine(clientDirectory, name);
            if (!File.Exists(targetPath))
            {
                anyMissing = true;
                continue;
            }

            string currentHash = ComputeFileSha256(targetPath);
            if (!string.Equals(currentHash, expectedHash, StringComparison.OrdinalIgnoreCase))
                anyDifferent = true;
        }

        if (!anyMissing && !anyDifferent)
            return ClientSyncState.UpToDate;
        return anyDifferent ? ClientSyncState.NeedsUpdate : ClientSyncState.NeedsInstall;
    }

    public ClientSyncResult SyncToClient(string clientDirectory, bool isGameRunning)
    {
        var state = InspectClient(clientDirectory);
        if (state == ClientSyncState.ClientNotSelected)
            return new(ClientSyncState.ClientNotSelected, []);
        if (state == ClientSyncState.UpToDate)
            return new(ClientSyncState.UpToDate, []);
        if (isGameRunning)
            return new(ClientSyncState.GameRunning, []);

        var updated = new List<string>();
        foreach (var (name, bytes) in _files)
        {
            string targetPath = Path.Combine(clientDirectory, name);
            string expectedHash = _hashes[name];
            if (File.Exists(targetPath) &&
                string.Equals(ComputeFileSha256(targetPath), expectedHash, StringComparison.OrdinalIgnoreCase))
                continue;

            string tempPath = Path.Combine(clientDirectory, $".{name}.{Guid.NewGuid():N}.tmp");
            try
            {
                File.WriteAllBytes(tempPath, bytes);
                File.Move(tempPath, targetPath, overwrite: true);
                if (!string.Equals(ComputeFileSha256(targetPath), expectedHash, StringComparison.OrdinalIgnoreCase))
                    throw new IOException($"Readback SHA-256 verification failed for '{name}'.");
                updated.Add(name);
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        return new(ClientSyncState.UpToDate, updated);
    }

    public static string? ResolveBundlePath()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            string candidate = Path.Combine(dir.FullName, FileName);
            if (File.Exists(candidate))
                return candidate;
        }
        return null;
    }

    private static string ComputeFileSha256(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}
