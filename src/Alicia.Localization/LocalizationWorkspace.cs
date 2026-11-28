using System.Text.Json;
using System.Globalization;

namespace Alicia.Localization;

public sealed class WorkspaceSettings
{
    public int OriginalsLayoutVersion { get; set; }
    public string GameRoot { get; set; } = "";
    public string TranslatedDirectory { get; set; } = "";
    public string ClientDirectory { get; set; } = "";
}

public sealed class TranslationRecord
{
    public string NotRequiredHash { get; set; } = "";
    public bool IsNotRequired(TextEntry entry) => NotRequiredHash == CatalogJson.Hash(entry.Original);
    public string TextId { get; set; } = "";
    public string OriginalHash { get; set; } = "";
    public string Text { get; set; } = "";
    public string SourceFile { get; set; } = "";
    public DateTimeOffset ImportedAt { get; set; }
}

public sealed class CatalogChange
{
    public DateTimeOffset ScannedAt { get; set; } = DateTimeOffset.UtcNow;
    public List<string> Added { get; set; } = [];
    public List<string> Changed { get; set; } = [];
    public List<string> Removed { get; set; } = [];
    public List<string> ContextChanged { get; set; } = [];
    public int StaleTranslations { get; set; }
    public string OriginalsExport { get; set; } = "";
    public string Summary => $"Новых: {Added.Count}; изменено: {Changed.Count}; исчезло: {Removed.Count}; контекст: {ContextChanged.Count}; переводов на проверку: {StaleTranslations}";
}

public sealed class LocalizationWorkspace
{
    public string DirectoryPath { get; }
    public string OriginalsDirectory => Path.Combine(DirectoryPath, "originals");
    public string AssManifestsDirectory => Path.Combine(DirectoryPath, "ass-manifests");
    public string ReportsDirectory => Path.Combine(DirectoryPath, "reports");
    public WorkspaceSettings Settings { get; private set; }
    public Dictionary<string, TranslationRecord> Translations { get; private set; }
    public TextCatalog? Catalog { get; private set; }

    public LocalizationWorkspace(string? directory = null)
    {
        DirectoryPath = Path.GetFullPath(directory ?? LocalizationStorage.DefaultDirectory());
        Directory.CreateDirectory(DirectoryPath);
        Settings = ReadOrDefault<WorkspaceSettings>("settings.json") ?? new WorkspaceSettings();
        Translations = ReadOrDefault<Dictionary<string, TranslationRecord>>("translations.json") ?? new(StringComparer.Ordinal);
        Catalog = ReadOrDefault<TextCatalog>("catalog.json");
        if (Catalog != null) CatalogOrganizer.Organize(Catalog);
        if (directory == null || string.IsNullOrWhiteSpace(Settings.TranslatedDirectory))
            Settings.TranslatedDirectory = Path.Combine(DirectoryPath, "translated");
    }

    private T? ReadOrDefault<T>(string name)
    {
        string path = Path.Combine(DirectoryPath, name);
        if (!File.Exists(path)) return default;
        try { return CatalogJson.Read<T>(path); }
        catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException)
        {
            // A corrupt database is never silently replaced with an empty one.
            throw new InvalidDataException($"Не удалось прочитать {path}. Файл сохранён без изменений; восстановите его из backups. {ex.Message}", ex);
        }
    }

    public void SaveSettings() => CatalogJson.WriteAtomic(Path.Combine(DirectoryPath, "settings.json"), Settings);

    public CatalogChange Update(TextCatalog catalog) => Update(ChineseCatalog.Create(catalog), legacyAss: false);

    // Historical exchange APIs remain explicit; the app and CLI use Chinese TXT.
    public CatalogChange UpdateLegacyAss(TextCatalog catalog) => Update(catalog, legacyAss: true);

    public CatalogChange UpdateLegacyTxt(TextCatalog catalog) => Update(catalog, legacyAss: false);

    private CatalogChange Update(TextCatalog catalog, bool legacyAss)
    {
        var previousChinese = ReferenceEquals(Catalog, catalog)
            ? catalog.Entries.ToDictionary(pair => pair.Key, pair => pair.Value.ChineseOriginal, StringComparer.Ordinal) : null;
        // Also enrich existing catalogs during regroup/layout migration without rescanning assets.
        CatalogScanner.RefreshChineseReferences(catalog);
        CatalogOrganizer.Organize(catalog);
        var change = Compare(Catalog, catalog);
        if (previousChinese != null)
            foreach (var entry in catalog.Entries.Values)
                if (previousChinese.GetValueOrDefault(entry.Id) != entry.ChineseOriginal && !change.ContextChanged.Contains(entry.Id))
                    change.ContextChanged.Add(entry.Id);
        change.StaleTranslations = Translations.Values.Count(t => !catalog.Entries.TryGetValue(t.TextId, out var e) ||
            (t.NotRequiredHash.Length > 0 ? !t.IsNotRequired(e) : CatalogJson.Hash(e.Original) != t.OriginalHash));
        var affectedIds = change.Added.Concat(change.Changed).Concat(change.ContextChanged).ToHashSet(StringComparer.Ordinal);
        var affectedPartitions = catalog.Groups.Where(g => g.Lines.Any(l => affectedIds.Contains(l.TextId) || l.Aliases.Any(affectedIds.Contains)))
            .Select(AssExchange.Partition).ToHashSet(StringComparer.Ordinal);
        int layoutVersion = legacyAss ? AssExchange.ExportLayoutVersion : TxtExchange.LayoutVersion;
        if (Settings.OriginalsLayoutVersion != layoutVersion || !Directory.Exists(OriginalsDirectory) ||
            (legacyAss ? !File.Exists(Path.Combine(OriginalsDirectory, "manifest.json")) :
                !File.Exists(Path.Combine(DirectoryPath, catalog.SourceLanguage == "CN" ? "cn-txt-mapping.json" : "txt-mapping.json"))))
            affectedPartitions.UnionWith(catalog.Groups.Select(AssExchange.Partition));
        var previous = Catalog;
        Catalog = catalog;
        try
        {
            if (affectedPartitions.Count > 0 || change.Removed.Count > 0)
            {
                var selection = catalog.Groups.Where(g => affectedPartitions.Contains(AssExchange.Partition(g)));
                change.OriginalsExport = (legacyAss ? AssExchange.Export(this, selection) : TxtExchange.Export(this, selection)).Directory;
            }
            Backup("catalog.json");
            CatalogJson.WriteAtomic(Path.Combine(DirectoryPath, "catalog.json"), catalog);
        }
        catch { Catalog = previous; throw; }
        Settings.GameRoot = catalog.Root;
        Settings.OriginalsLayoutVersion = layoutVersion;
        SaveSettings();
        CatalogJson.WriteAtomic(Path.Combine(ReportsDirectory, DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture) + "-scan.json"), change);
        CatalogJson.WriteAtomic(Path.Combine(ReportsDirectory, "coverage.json"), new
        {
            catalog.Scope, catalog.FilesScanned, catalog.EnglishEntries, TotalEntries = catalog.Entries.Count,
            catalog.CandidateEntries, Groups = catalog.Groups.GroupBy(g => g.Category).ToDictionary(g => g.Key, g => g.Count()),
            DialogsWithExactMission = catalog.Groups.Count(g => g.Category == "Сюжетные диалоги" && g.Context.Any(c => c.Kind == "mission")),
            Unclassified = catalog.Groups.Where(g => g.Category == "Без установленного контекста").SelectMany(g => g.Lines.Select(l => l.TextId)).Distinct().ToList(),
            catalog.Issues
        });
        return change;
    }

    public static CatalogChange Compare(TextCatalog? previous, TextCatalog current)
    {
        var change = new CatalogChange();
        foreach (var (id, entry) in current.Entries)
        {
            if (previous == null || !previous.Entries.TryGetValue(id, out var old)) change.Added.Add(id);
            else if (entry.Original != old.Original || entry.SourceLanguage != old.SourceLanguage) change.Changed.Add(id);
            else if (entry.ChineseOriginal != old.ChineseOriginal || ReferenceSignature(entry) != ReferenceSignature(old)) change.ContextChanged.Add(id);
        }
        if (previous != null)
        {
            change.Removed = previous.Entries.Keys.Where(id => !current.Entries.ContainsKey(id)).ToList();
            var oldContexts = ContextSignatures(previous);
            var newContexts = ContextSignatures(current);
            foreach (string id in current.Entries.Keys)
                if (previous.Entries.ContainsKey(id) && oldContexts.GetValueOrDefault(id) != newContexts.GetValueOrDefault(id) &&
                    !change.ContextChanged.Contains(id)) change.ContextChanged.Add(id);
        }
        return change;
    }

    private static string ReferenceSignature(TextEntry entry) => CatalogJson.Hash(JsonSerializer.Serialize(
        entry.References.OrderBy(r => r.File, StringComparer.Ordinal).ThenBy(r => r.JsonPath, StringComparer.Ordinal)));

    private static Dictionary<string, string> ContextSignatures(TextCatalog catalog)
    {
        var signatures = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var group in catalog.Groups)
        {
            string shared = group.Id + CatalogJson.Hash(JsonSerializer.Serialize(group.Context)) + CatalogJson.Hash(JsonSerializer.Serialize(group.Edges));
            foreach (var line in group.Lines)
            {
                foreach (string id in line.Aliases.Append(line.TextId))
                {
                    if (!signatures.TryGetValue(id, out var values)) signatures[id] = values = [];
                    values.Add(shared + CatalogJson.Hash(JsonSerializer.Serialize(line)));
                }
            }
        }
        return signatures.ToDictionary(p => p.Key, p => CatalogJson.Hash(string.Join("\n", p.Value.Order(StringComparer.Ordinal))), StringComparer.Ordinal);
    }

    public string TranslationStatus(TextEntry entry) => !Translations.TryGetValue(entry.Id, out var translation) ? "Не переведено" :
        translation.IsNotRequired(entry) ? "Не требует перевода" :
        translation.NotRequiredHash.Length > 0 ? "Оригинал изменился" :
        string.IsNullOrWhiteSpace(translation.Text) ? "Не переведено" :
        translation.OriginalHash != CatalogJson.Hash(entry.Original) ? "Оригинал изменился" : "Переведено";

    public bool IsComplete(TextEntry entry) => TranslationStatus(entry) is "Переведено" or "Не требует перевода";

    public void SaveTranslations(Dictionary<string, TranslationRecord> updates)
    {
        var merged = new Dictionary<string, TranslationRecord>(Translations, StringComparer.Ordinal);
        foreach (var (key, value) in updates) merged[key] = value;
        Backup("translations.json");
        CatalogJson.WriteAtomic(Path.Combine(DirectoryPath, "translations.json"), merged);
        Translations = merged;
    }

    private void Backup(string name)
    {
        string source = Path.Combine(DirectoryPath, name);
        if (!File.Exists(source)) return;
        string target = Path.Combine(DirectoryPath, "backups", DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture), name);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(source, target);
    }

    public Dictionary<string, string> BuildReadyDictionary()
    {
        if (Catalog == null) throw new InvalidOperationException("Сначала просканируйте ресурсы.");
        return Translations.Values.Where(t => Catalog.Entries.TryGetValue(t.TextId, out var e) &&
                e.Kind == "localized" && t.NotRequiredHash.Length == 0 && !string.IsNullOrWhiteSpace(t.Text) &&
                t.OriginalHash == CatalogJson.Hash(e.Original))
            .OrderBy(t => t.TextId, StringComparer.Ordinal).ToDictionary(t => t.TextId, t => t.Text, StringComparer.Ordinal);
    }
}
