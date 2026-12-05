using System.Collections.Concurrent;
using System.IO.Enumeration;
using System.Text;

namespace Alicia.Core.Server;

/// <summary>
/// Zstandard-compressed, SHA-256 verified archive of game server assets (config + tables).
/// </summary>
public sealed class AssetArchive
{
    public const string FileName = "assets.alice";
    private static ReadOnlySpan<byte> Magic => "ALICEAST"u8;

    private readonly Dictionary<string, byte[]> _files;
    private readonly HashSet<string> _directories;

    private AssetArchive(Dictionary<string, byte[]> files)
    {
        _files = files;
        _directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { string.Empty };
        foreach (string key in files.Keys)
        {
            int idx = key.LastIndexOf('/');
            while (idx > 0)
            {
                string dir = key[..idx];
                if (!_directories.Add(dir))
                    break;
                idx = dir.LastIndexOf('/');
            }
        }
    }

    public int FileCount => _files.Count;

    public bool FileExists(string relativePath) =>
        _files.ContainsKey(NormalizeRelative(relativePath));

    public bool DirectoryExists(string relativeDir) =>
        _directories.Contains(NormalizeRelative(relativeDir));

    public byte[] ReadAllBytes(string relativePath)
    {
        string key = NormalizeRelative(relativePath);
        if (!_files.TryGetValue(key, out byte[]? data))
            throw new FileNotFoundException($"Asset '{key}' was not found inside {FileName}.", key);
        return data;
    }

    public string ReadAllText(string relativePath) =>
        Encoding.UTF8.GetString(ReadAllBytes(relativePath));

    public IEnumerable<string> EnumerateFiles(
        string bundlePath,
        string relativeDir,
        string searchPattern,
        SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        string normDir = NormalizeRelative(relativeDir);
        string prefix = normDir.Length == 0 ? string.Empty : normDir + "/";

        foreach (string key in _files.Keys)
        {
            if (!key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                continue;

            string remainder = key[prefix.Length..];
            if (searchOption == SearchOption.TopDirectoryOnly && remainder.Contains('/', StringComparison.Ordinal))
                continue;

            int slash = remainder.LastIndexOf('/');
            string fileName = slash >= 0 ? remainder[(slash + 1)..] : remainder;
            if (!FileSystemName.MatchesSimpleExpression(searchPattern, fileName, ignoreCase: true))
                continue;

            yield return Path.Combine(bundlePath, key.Replace('/', Path.DirectorySeparatorChar));
        }
    }

    public static AssetArchive ReadFile(string path) =>
        new(AliceBundleCodec.Read(path, Magic, FileName));

    public static int PackDirectory(string assetsRoot, string outputFilePath)
    {
        string fullRoot = Path.GetFullPath(assetsRoot);
        var entries = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);

        foreach (string folder in new[] { "config", "tables" })
        {
            string dir = Path.Combine(fullRoot, folder);
            if (!Directory.Exists(dir))
                continue;

            foreach (string file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                string rel = Path.GetRelativePath(fullRoot, file).Replace('\\', '/');
                entries[rel] = File.ReadAllBytes(file);
            }
        }

        if (entries.Count == 0)
            throw new InvalidOperationException($"No config/tables assets found under '{fullRoot}'.");

        AliceBundleCodec.Write(outputFilePath, Magic, entries, FileName);
        return entries.Count;
    }

    internal static string NormalizeRelative(string path) =>
        path.Replace('\\', '/').Trim('/');
}

/// <summary>
/// Transparent filesystem adapter: reads either from a loose directory on disk
/// or from a packed <see cref="AssetArchive"/> (<c>assets.alice</c>) path.
/// </summary>
public static class AssetFs
{
    private static readonly ConcurrentDictionary<string, AssetArchive> BundleCache = new(StringComparer.OrdinalIgnoreCase);

    public static bool FileExists(string path) =>
        TryResolve(path, out var archive, out string rel)
            ? archive.FileExists(rel)
            : File.Exists(path);

    public static bool DirectoryExists(string path) =>
        TryResolve(path, out var archive, out string rel)
            ? archive.DirectoryExists(rel)
            : Directory.Exists(path);

    public static byte[] ReadAllBytes(string path) =>
        TryResolve(path, out var archive, out string rel)
            ? archive.ReadAllBytes(rel)
            : File.ReadAllBytes(path);

    public static string ReadAllText(string path) =>
        TryResolve(path, out var archive, out string rel)
            ? archive.ReadAllText(rel)
            : File.ReadAllText(path);

    public static IEnumerable<string> EnumerateFiles(
        string directory,
        string searchPattern = "*",
        SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        if (TryResolve(directory, out var archive, out string rel, out string bundlePath))
            return archive.EnumerateFiles(bundlePath, rel, searchPattern, searchOption);

        return Directory.EnumerateFiles(directory, searchPattern, searchOption);
    }

    public static string? GetParentPath(string path)
    {
        string trimmed = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return Path.GetDirectoryName(trimmed);
    }

    public static void ReleaseBundle(string assetsRoot)
    {
        if (TrySplitBundlePath(assetsRoot, out string bundlePath, out _))
            BundleCache.TryRemove(Path.GetFullPath(bundlePath), out _);
    }

    private static bool TryResolve(string path, out AssetArchive archive, out string relativePath) =>
        TryResolve(path, out archive, out relativePath, out _);

    private static bool TryResolve(string path, out AssetArchive archive, out string relativePath, out string bundlePath)
    {
        if (TrySplitBundlePath(path, out bundlePath, out relativePath))
        {
            string key = Path.GetFullPath(bundlePath);
            archive = BundleCache.GetOrAdd(key, static p => AssetArchive.ReadFile(p));
            return true;
        }

        archive = null!;
        relativePath = string.Empty;
        return false;
    }

    private static bool TrySplitBundlePath(string path, out string bundlePath, out string relativePath)
    {
        bundlePath = string.Empty;
        relativePath = string.Empty;
        if (string.IsNullOrWhiteSpace(path))
            return false;

        string normalized = path.Replace('/', '\\');
        int searchStart = 0;
        while (searchStart < normalized.Length)
        {
            int idx = normalized.IndexOf(AssetArchive.FileName, searchStart, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return false;

            bool boundaryBefore = idx == 0 || normalized[idx - 1] == '\\';
            int afterIdx = idx + AssetArchive.FileName.Length;
            bool boundaryAfter = afterIdx == normalized.Length || normalized[afterIdx] == '\\';

            if (boundaryBefore && boundaryAfter)
            {
                bundlePath = normalized[..afterIdx];
                relativePath = afterIdx < normalized.Length
                    ? AssetArchive.NormalizeRelative(normalized[(afterIdx + 1)..])
                    : string.Empty;
                return File.Exists(bundlePath);
            }

            searchStart = afterIdx;
        }

        return false;
    }
}
