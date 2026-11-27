using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

internal sealed record ActiveAssFile(string File, string Context, string Bundle);

internal sealed partial class AssOriginalStore
{
    private readonly LocalizationWorkspace _workspace;
    private readonly Dictionary<string, ActiveAssFile> _active;
    private string IndexPath => Path.Combine(_workspace.OriginalsDirectory, "index.json");

    public AssOriginalStore(LocalizationWorkspace workspace)
    {
        _workspace = workspace;
        Directory.CreateDirectory(workspace.OriginalsDirectory);
        Directory.CreateDirectory(workspace.AssManifestsDirectory);
        _active = File.Exists(IndexPath) ? CatalogJson.Read<Dictionary<string, ActiveAssFile>>(IndexPath) : new(StringComparer.Ordinal);
        // Preserve import mappings before removing any old snapshot files.
        foreach (string file in Directory.EnumerateFiles(workspace.OriginalsDirectory, "manifest.json", SearchOption.AllDirectories))
        {
            var manifest = CatalogJson.Read<AssManifest>(file);
            SaveMapping(manifest);
        }
    }

    private void SaveMapping(AssManifest manifest)
    {
        if (!Regex.IsMatch(manifest.Bundle, "^[A-Fa-f0-9]{24,32}$", RegexOptions.CultureInvariant))
            throw new InvalidDataException("Invalid ASS bundle key: " + manifest.Bundle);
        string path = Path.Combine(_workspace.AssManifestsDirectory, manifest.Bundle + ".json");
        if (File.Exists(path)) return;
        // Historical mappings need source rows and target IDs; context remains in the catalog.
        CatalogJson.WriteAtomic(path, new AssManifest
        {
            Version = manifest.Version, Bundle = manifest.Bundle, CreatedAt = manifest.CreatedAt,
            Lines = manifest.Lines, Files = manifest.Files
        });
    }

    public void Write(string relativeFile, string text)
    {
        string path = SafePath(relativeFile);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteText(path, text);
    }

    public void Commit(AssManifest manifest, IEnumerable<string> selectedPartitions, TextCatalog catalog, Dictionary<string, string> contents)
    {
        PreserveEditorMappings();
        var retiredTxt = BackupTxtOriginals();
        SaveMapping(manifest);
        foreach (var file in contents) Write(file.Key, file.Value);
        var selected = selectedPartitions.ToHashSet(StringComparer.Ordinal);
        var valid = catalog.Groups.Where(g => g.Lines.Count > 0).Select(AssExchange.Partition).ToHashSet(StringComparer.Ordinal);
        var produced = manifest.Files.Select(f => f.Context).ToHashSet(StringComparer.Ordinal);
        foreach (var pair in _active.ToList())
        {
            if (!valid.Contains(pair.Key) || selected.Contains(pair.Key) && !produced.Contains(pair.Key))
            {
                string path = SafePath(pair.Value.File);
                if (File.Exists(path)) File.Delete(path);
                _active.Remove(pair.Key);
            }
        }
        foreach (var file in manifest.Files)
        {
            if (_active.TryGetValue(file.Context, out var previous) && previous.File != file.File)
            {
                string oldPath = SafePath(previous.File);
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }
            _active[file.Context] = new ActiveAssFile(file.File, file.Context, manifest.Bundle);
        }
        CatalogJson.WriteAtomic(IndexPath, _active);
        CatalogJson.WriteAtomic(Path.Combine(_workspace.OriginalsDirectory, "manifest.json"), manifest);
        foreach (string path in retiredTxt) File.Delete(path);
        RemoveLegacySnapshots();
        RemoveEmptyDirectories(_workspace.OriginalsDirectory);
    }

    private void PreserveEditorMappings()
    {
        if (!Directory.Exists(_workspace.Settings.TranslatedDirectory)) return;
        string backup = Path.Combine(_workspace.DirectoryPath, "backups", "before-ass-mapping-" + Guid.NewGuid().ToString("N"));
        foreach (string path in Directory.EnumerateFiles(_workspace.Settings.TranslatedDirectory, "*.ass", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(path);
            var lines = text.Split('\n').Select(line => line.Trim('\r', '\uFEFF')).ToList();
            string bundle = lines.FirstOrDefault(line => line.StartsWith("; Alicia-Bundle: ", StringComparison.Ordinal))?[17..].Trim() ?? "";
            string key = lines.FirstOrDefault(line => line.StartsWith("; Alicia-File: ", StringComparison.Ordinal))?[15..].Trim() ?? "";
            if (bundle.Length > 0 && key.Length > 0) continue;
            var matches = _active.Values.Where(entry =>
                Path.GetFileName(entry.File).Equals(Path.GetFileName(path), StringComparison.OrdinalIgnoreCase) &&
                (bundle.Length == 0 || entry.Bundle == bundle))
                .Select(entry => (Entry: entry, Key: CatalogJson.Hash(entry.Context)))
                .Where(entry => key.Length == 0 || entry.Key == key).ToList();
            if (matches.Count != 1) continue;
            string relative = Path.GetRelativePath(_workspace.Settings.TranslatedDirectory, path);
            string saved = Path.Combine(backup, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(saved)!);
            File.Copy(path, saved);
            // Pin the pre-migration mapping before the active filename points to a new source layout.
            // Import still validates every source, time, separator and formatting token.
            string headers = (bundle.Length == 0 ? "; Alicia-Bundle: " + matches[0].Entry.Bundle + "\r\n" : "") +
                (key.Length == 0 ? "; Alicia-File: " + matches[0].Key + "\r\n" : "");
            WriteText(path, headers + text.TrimStart('\uFEFF'));
        }
    }

    private List<string> BackupTxtOriginals()
    {
        string mappingPath = Path.Combine(_workspace.DirectoryPath, "txt-mapping.json");
        if (!File.Exists(mappingPath)) return [];
        var mapping = CatalogJson.Read<TxtMapping>(mappingPath);
        var files = mapping.Files.Values.Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(SafePath).Where(File.Exists).ToList();
        if (files.Count == 0) return [];
        if (files.Any(path => !Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Привязка TXT содержит файл другого формата.");
        string backup = Path.Combine(_workspace.DirectoryPath, "backups", "before-ass-" + Guid.NewGuid().ToString("N"));
        // Back up generated TXT before replacing originals. Keep the persistent mapping
        // and all translated files in place so unfinished TXT work remains recoverable.
        foreach (string path in files.Append(Path.Combine(_workspace.OriginalsDirectory, "README.txt")).Where(File.Exists))
        {
            CheckPath(path);
            string target = Path.Combine(backup, "originals", Path.GetRelativePath(_workspace.OriginalsDirectory, path));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(path, target);
        }
        foreach (string name in new[] { "txt-mapping.json", "settings.json", "translations.json" })
        {
            string source = Path.Combine(_workspace.DirectoryPath, name);
            if (File.Exists(source)) File.Copy(source, Path.Combine(backup, name));
        }
        return files;
    }

    private void RemoveLegacySnapshots()
    {
        foreach (string directory in Directory.EnumerateDirectories(_workspace.OriginalsDirectory))
        {
            if (!SnapshotName().IsMatch(Path.GetFileName(directory))) continue;
            CheckPath(directory);
            foreach (string file in EnumerateSafeFiles(directory))
                if (Path.GetExtension(file).Equals(".ass", StringComparison.OrdinalIgnoreCase) ||
                    Path.GetFileName(file) is "manifest.json" or "README.txt") File.Delete(file);
        }
    }

    private IEnumerable<string> EnumerateSafeFiles(string directory)
    {
        CheckPath(directory);
        foreach (string file in Directory.EnumerateFiles(directory)) { CheckPath(file); yield return file; }
        foreach (string child in Directory.EnumerateDirectories(directory))
            foreach (string file in EnumerateSafeFiles(child)) yield return file;
    }

    private void RemoveEmptyDirectories(string directory)
    {
        foreach (string child in Directory.EnumerateDirectories(directory).ToList())
        {
            CheckPath(child);
            RemoveEmptyDirectories(child);
            if (!Directory.EnumerateFileSystemEntries(child).Any()) Directory.Delete(child);
        }
    }

    private string SafePath(string relative)
    {
        if (Path.IsPathRooted(relative)) throw new InvalidDataException("Absolute ASS path in index.");
        string path = Path.GetFullPath(Path.Combine(_workspace.OriginalsDirectory, relative));
        CheckPath(path);
        return path;
    }

    private void CheckPath(string path)
    {
        string root = Path.GetFullPath(_workspace.OriginalsDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(path);
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("ASS path escapes originals: " + full);
        for (string? current = full; current != null && current.Length >= root.Length; current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                throw new InvalidDataException("ASS cleanup does not follow links: " + current);
    }

    internal static void WriteText(string path, string text)
    {
        if (File.Exists(path) && File.ReadAllText(path) == text) return;
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, text, new UTF8Encoding(true));
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    [GeneratedRegex("^[0-9]{8}-[0-9]{6}-[A-Fa-f0-9]{8}$")]
    private static partial Regex SnapshotName();
}
