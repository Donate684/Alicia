using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Localization;

/// <summary>Server-local durable translator data with verified, non-destructive AppData migration.</summary>
public static class LocalizationStorage
{
    private const string WorkspaceName = "localization-workspace";
    private const string MarkerName = "storage-migration.json";

    public static string DefaultDirectory()
    {
        string legacy = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia", "localization");
        return EnsureLocalWorkspace(ServerDirectory(), legacy);
    }

    public static string ServerDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "Alicia.slnx"))) return directory.FullName;
        // Published servers keep their data beside the executable, independent of the shell's cwd.
        return Path.GetFullPath(AppContext.BaseDirectory);
    }

    public static string EnsureLocalWorkspace(string serverDirectory, string legacyDirectory)
    {
        string parent = Path.GetFullPath(serverDirectory);
        string target = Path.Combine(parent, WorkspaceName);
        string legacy = Path.GetFullPath(legacyDirectory);
        Directory.CreateDirectory(parent);
        if (File.Exists(Path.Combine(target, MarkerName))) return target;
        if (string.Equals(target, legacy, StringComparison.OrdinalIgnoreCase)) return target;
        // Serialize startup migration between CLI and GUI without locking the data during normal use.
        string lockPath = Path.Combine(parent, WorkspaceName + ".migration.lock");
        using var migrationLock = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (File.Exists(Path.Combine(target, MarkerName))) return target;
        bool hasLegacy = File.Exists(Path.Combine(legacy, "catalog.json"));
        if (!hasLegacy || IsEstablishedWorkspace(target))
        {
            Directory.CreateDirectory(target);
            WriteMarker(target, hasLegacy ? "existing local workspace retained" : "new local workspace", legacy);
            return target;
        }
        // Validate precious source data before touching an older local directory.
        foreach (string name in new[] { "catalog.json", "settings.json", "translations.json", "cn-txt-mapping.json" })
        {
            string path = Path.Combine(legacy, name);
            if (File.Exists(path)) ValidateJson(path);
        }
        string stage = Path.Combine(parent, WorkspaceName + ".migrating-" + Guid.NewGuid().ToString("N"));
        string archived = Path.Combine(parent, WorkspaceName + ".before-migration-" +
            DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture));
        CopyVerified(legacy, stage);
        string settingsPath = Path.Combine(stage, "settings.json");
        var settings = File.Exists(settingsPath) ? CatalogJson.Read<WorkspaceSettings>(settingsPath) : new WorkspaceSettings();
        string? external = string.IsNullOrWhiteSpace(settings.TranslatedDirectory) ? null : Path.GetFullPath(settings.TranslatedDirectory);
        if (external != null && !string.Equals(external, Path.Combine(legacy, "translated"), StringComparison.OrdinalIgnoreCase) && Directory.Exists(external))
            CopyVerified(external, Path.Combine(stage, "translated"));
        settings.TranslatedDirectory = Path.Combine(target, "translated");
        CatalogJson.WriteAtomic(settingsPath, settings);
        RebaseTranslationSources(stage, legacy, target);
        WriteMarker(stage, "verified copy; AppData source retained", legacy);
        try
        {
            if (Directory.Exists(target))
            {
                RejectLink(target);
                Directory.Move(target, archived);
            }
            Directory.Move(stage, target);
        }
        catch
        {
            if (!Directory.Exists(target) && Directory.Exists(archived)) Directory.Move(archived, target);
            // A failed staging copy is retained for diagnosis; no translator data is deleted.
            throw;
        }
        return target;
    }

    private static bool IsEstablishedWorkspace(string directory)
    {
        string translations = Path.Combine(directory, "translations.json");
        if (File.Exists(translations))
        {
            ValidateJson(translations);
            if (CatalogJson.Read<Dictionary<string, TranslationRecord>>(translations).Count > 0) return true;
        }
        return File.Exists(Path.Combine(directory, "catalog.json")) && File.Exists(Path.Combine(directory, "cn-txt-mapping.json"));
    }

    private static void CopyVerified(string source, string destination)
    {
        RejectLink(source);
        Directory.CreateDirectory(destination);
        foreach (string file in Directory.EnumerateFiles(source))
        {
            RejectLink(file);
            string output = Path.Combine(destination, Path.GetFileName(file));
            if (!File.Exists(output)) File.Copy(file, output);
            using var original = File.OpenRead(file);
            using var copy = File.OpenRead(output);
            if (!SHA256.HashData(original).AsSpan().SequenceEqual(SHA256.HashData(copy)))
                throw new InvalidDataException("Проверка переноса не прошла: " + file + ". Исходник сохранён.");
        }
        foreach (string directory in Directory.EnumerateDirectories(source))
            CopyVerified(directory, Path.Combine(destination, Path.GetFileName(directory)));
    }

    private static void RebaseTranslationSources(string stage, string legacy, string target)
    {
        string path = Path.Combine(stage, "translations.json");
        if (!File.Exists(path)) return;
        var translations = CatalogJson.Read<Dictionary<string, TranslationRecord>>(path);
        bool changed = false;
        foreach (var record in translations.Values)
        {
            if (!Path.IsPathFullyQualified(record.SourceFile) || !IsUnder(record.SourceFile, legacy)) continue;
            record.SourceFile = Path.Combine(target, Path.GetRelativePath(legacy, record.SourceFile));
            changed = true;
        }
        if (changed) CatalogJson.WriteAtomic(path, translations);
    }

    private static bool IsUnder(string path, string root) =>
        Path.GetFullPath(path).StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Path.GetFullPath(path), root, StringComparison.OrdinalIgnoreCase);

    private static void RejectLink(string path)
    {
        if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new InvalidDataException("Перенос базы не следует по ссылкам: " + path);
    }

    private static void ValidateJson(string path)
    {
        using var stream = File.OpenRead(path);
        using var document = JsonDocument.Parse(stream, new JsonDocumentOptions { MaxDepth = 256 });
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Некорректная база переводов: " + path);
        if (Path.GetFileName(path) == "catalog.json" &&
            (!document.RootElement.TryGetProperty("Entries", out var entries) || entries.ValueKind != JsonValueKind.Object))
            throw new InvalidDataException("В каталоге отсутствуют исходные строки: " + path);
    }

    private static void WriteMarker(string directory, string result, string legacy) =>
        CatalogJson.WriteAtomic(Path.Combine(directory, MarkerName), new { Result = result, LegacyDirectory = legacy, CompletedAt = DateTimeOffset.UtcNow });
}
