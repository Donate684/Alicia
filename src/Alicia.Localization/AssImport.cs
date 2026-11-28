using System.Text.Json;
using System.Globalization;

namespace Alicia.Localization;

public sealed class ImportReport
{
    public string Format { get; set; } = "ASS";
    public DateTimeOffset ImportedAt { get; set; } = DateTimeOffset.UtcNow;
    public int Files { get; set; }
    public int Imported { get; set; }
    public int Unchanged { get; set; }
    public int SourceNotTranslated { get; set; }
    public List<string> Errors { get; set; } = [];
    public List<string> Conflicts { get; set; } = [];
    public string Summary => $"{Format}: {Files}; новых/обновлённых переводов: {Imported}; без изменений: {Unchanged}; оригиналов: {SourceNotTranslated}; ошибок: {Errors.Count}; конфликтов: {Conflicts.Count}";
}

public static partial class AssExchange
{
    public static ImportReport Import(LocalizationWorkspace workspace)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не создан.");
        var report = new ImportReport();
        var manifests = new Dictionary<string, AssManifest>(StringComparer.Ordinal);
        var manifestFiles = Directory.Exists(workspace.AssManifestsDirectory)
            ? Directory.EnumerateFiles(workspace.AssManifestsDirectory, "*.json").ToList() : [];
        if (Directory.Exists(workspace.OriginalsDirectory))
            manifestFiles.AddRange(Directory.EnumerateFiles(workspace.OriginalsDirectory, "manifest.json", SearchOption.AllDirectories));
        foreach (string file in manifestFiles)
            {
                try
                {
                    var manifest = CatalogJson.Read<AssManifest>(file);
                    if (manifest.Version is not 1 and not 2) throw new InvalidDataException("Unsupported manifest version");
                    manifests[manifest.Bundle] = manifest;
                }
                catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException or ArgumentException)
                {
                    report.Errors.Add(file + ": " + ex.Message);
                }
            }
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        var incoming = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        var conflicted = new HashSet<string>(StringComparer.Ordinal);
        foreach (string file in Directory.EnumerateFiles(workspace.Settings.TranslatedDirectory, "*.ass", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            report.Files++;
            try
            {
                var lines = File.ReadAllLines(file);
                string bundle = lines.FirstOrDefault(l => l.StartsWith("; Alicia-Bundle: ", StringComparison.Ordinal))?[17..].Trim() ?? "";
                string fileKey = lines.FirstOrDefault(l => l.StartsWith("; Alicia-File: ", StringComparison.Ordinal))?[15..].Trim() ?? "";
                if (bundle.Length == 0)
                    (bundle, fileKey) = ResolveEditorFile(workspace, manifests, file, fileKey);
                if (!manifests.TryGetValue(bundle, out var manifest)) throw new InvalidDataException("Нет сохранённого manifest или удалена строка Alicia-Bundle.");
                var parsed = ParseEvents(lines);
                List<string> orderedTokens;
                if (manifest.Version == 2)
                {
                    if (fileKey.Length == 0)
                        (_, fileKey) = ResolveEditorFile(workspace, manifests, file, fileKey, bundle);
                    var sourceFile = manifest.Files.SingleOrDefault(f => f.Key == fileKey);
                    if (sourceFile == null) throw new InvalidDataException("Нет привязки файла Alicia-File в manifest.");
                    orderedTokens = sourceFile.Tokens;
                    var separators = sourceFile.Separators ?? [];
                    var separatorIndices = separators.Select(separator => separator.Index).ToHashSet();
                    if (separatorIndices.Count != separators.Count || separatorIndices.Any(i => i < 0 || i >= parsed.Count))
                        throw new InvalidDataException("Некорректная привязка разделителей в manifest.");
                    if (orderedTokens.Count + separators.Count != parsed.Count) throw new InvalidDataException("Число строк или разделителей отличается от оригинала. Файл не импортирован.");
                    for (int i = 0; i < parsed.Count; i++)
                    {
                        if (Seconds(parsed[i].Start) != i * 5 || Seconds(parsed[i].End) != i * 5 + 4)
                            throw new InvalidDataException($"Строка {i + 1}: изменён порядок или время. Привязка по номеру строки нарушена.");
                        if (separatorIndices.Contains(i) && parsed[i].Style != SeparatorStyle)
                            throw new InvalidDataException($"Строка {i + 1}: изменён стиль служебного разделителя {SeparatorStyle}.");
                    }
                    parsed = parsed.Where((_, index) => !separatorIndices.Contains(index)).ToList();
                }
                else
                {
                    orderedTokens = parsed.Select(l => l.Token).ToList();
                    var tokens = orderedTokens.ToHashSet(StringComparer.Ordinal);
                    if (tokens.Count != parsed.Count) throw new InvalidDataException("Повторён Effect/ID строки.");
                    if (!manifest.Files.Any(f => f.Tokens.ToHashSet(StringComparer.Ordinal).SetEquals(tokens)))
                        throw new InvalidDataException("Набор ID отличается от оригинального ASS: потеряны/добавлены строки. Файл не импортирован.");
                }
                // Validate the entire file before accepting any of its lines.
                var validated = new List<TranslationRecord>();
                for (int i = 0; i < parsed.Count; i++)
                {
                    var row = parsed[i];
                    string token = orderedTokens[i];
                    if (!manifest.Lines.TryGetValue(token, out var source)) throw new InvalidDataException("Неизвестный ID " + token);
                    var targetIds = source.TargetIds.Count > 0 ? source.TargetIds : [source.TextId];
                    foreach (string id in targetIds)
                        if (!catalog.Entries.TryGetValue(id, out var current) || current.Original != source.Original)
                            throw new InvalidDataException($"Оригинал {id} изменился или удалён. Нужен новый экспорт.");
                    if (source.Encoded == row.Text || source.ExportedText == row.Text || source.ChineseEncoded.Contains(row.Text, StringComparer.Ordinal))
                    { report.SourceNotTranslated++; continue; }
                    if (source.ChineseEncoded.Count > 0 && BilingualLabel().IsMatch(row.Text))
                        throw new InvalidDataException($"{source.TextId}: замените EN:/CN: одним русским текстом без языковых меток.");
                    string translated = Decode(source, row.Text);
                    if (translated == source.Original) { report.SourceNotTranslated++; continue; }
                    if (string.IsNullOrWhiteSpace(translated)) throw new InvalidDataException("Пустой перевод " + source.TextId);
                    foreach (string id in targetIds) validated.Add(new TranslationRecord
                    {
                        TextId = id, OriginalHash = CatalogJson.Hash(source.Original), Text = translated,
                        SourceFile = file, ImportedAt = report.ImportedAt
                    });
                }
                foreach (var translation in validated)
                {
                    if (incoming.TryGetValue(translation.TextId, out var other) && other.Text != translation.Text)
                    {
                        conflicted.Add(translation.TextId);
                        report.Conflicts.Add($"{translation.TextId}: разные переводы в {other.SourceFile} и {file}");
                    }
                    else incoming[translation.TextId] = translation;
                }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException)
            {
                report.Errors.Add(file + ": " + ex.Message);
            }
        }
        foreach (string id in conflicted) incoming.Remove(id);
        var updates = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        foreach (var (id, record) in incoming)
        {
            if (workspace.Translations.TryGetValue(id, out var old))
            {
                if (old.NotRequiredHash.Length == 0 && old.Text == record.Text && old.OriginalHash == record.OriginalHash) { report.Unchanged++; continue; }
                if (old.SourceFile != record.SourceFile && old.OriginalHash == record.OriginalHash)
                {
                    report.Conflicts.Add($"{id}: новый перевод отличается от сохранённого ({old.SourceFile}). Сохранённый перевод оставлен.");
                    continue;
                }
            }
            updates[id] = record;
        }
        if (updates.Count > 0) workspace.SaveTranslations(updates);
        report.Imported = updates.Count;
        CatalogJson.WriteAtomic(Path.Combine(workspace.ReportsDirectory, DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture) + "-import.json"), report);
        return report;
    }

    private sealed record AssEvent(string Token, string Text, string Start, string End, string Style);

    private static (string Bundle, string FileKey) ResolveEditorFile(LocalizationWorkspace workspace,
        Dictionary<string, AssManifest> manifests, string path, string fileKey, string bundle = "")
    {
        // SONOKO strips comment metadata. Resolve only the active export by
        // its unchanged filename; editors may freely rewrite or remove Title.
        // Never guess a historical mapping by row count.
        string indexPath = Path.Combine(workspace.OriginalsDirectory, "index.json");
        if (!File.Exists(indexPath))
            throw new InvalidDataException("Редактор удалил Alicia-Bundle/Alicia-File. Для поиска по имени файла нужен индекс оригиналов originals/index.json.");
        var active = CatalogJson.Read<Dictionary<string, ActiveAssFile>>(indexPath);
        var candidates = new List<(string Bundle, string FileKey)>();
        foreach (var entry in active.Values)
        {
            if (!Path.GetFileName(entry.File).Equals(Path.GetFileName(path), StringComparison.OrdinalIgnoreCase) ||
                bundle.Length > 0 && entry.Bundle != bundle ||
                !manifests.TryGetValue(entry.Bundle, out var mapping) || mapping.Version != 2) continue;
            foreach (var source in mapping.Files.Where(source => source.File == entry.File && source.Context == entry.Context &&
                         (fileKey.Length == 0 || source.Key == fileKey)))
                candidates.Add((entry.Bundle, source.Key));
        }
        if (candidates.Count != 1)
            throw new InvalidDataException("Не удалось однозначно восстановить ASS-привязку по исходному имени файла. Сохраните исходное имя либо Alicia-Bundle/Alicia-File из оригинала.");
        return candidates[0];
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"(?:^|\\[Nn])\s*(?:EN|CN):", System.Text.RegularExpressions.RegexOptions.IgnoreCase)]
    private static partial System.Text.RegularExpressions.Regex BilingualLabel();

    private static decimal Seconds(string value)
    {
        string[] parts = value.Trim().Split(':');
        if (parts.Length != 3 || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int hours) ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minutes) || minutes >= 60 ||
            !decimal.TryParse(parts[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal seconds) || seconds >= 60)
            throw new InvalidDataException("Некорректное время ASS: " + value);
        return hours * 3600m + minutes * 60m + seconds;
    }

    private static List<AssEvent> ParseEvents(IEnumerable<string> lines)
    {
        var result = new List<AssEvent>();
        string[]? format = null;
        bool events = false;
        foreach (string raw in lines)
        {
            string line = raw.TrimStart('\uFEFF');
            if (line.StartsWith('[')) { events = line.Equals("[Events]", StringComparison.OrdinalIgnoreCase); continue; }
            if (!events) continue;
            if (line.StartsWith("Format:", StringComparison.OrdinalIgnoreCase))
            {
                format = line[7..].Split(',').Select(s => s.Trim()).ToArray();
                if (!format[^1].Equals("Text", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Text должен быть последним полем ASS.");
                continue;
            }
            if (!line.StartsWith("Dialogue:", StringComparison.OrdinalIgnoreCase)) continue;
            if (format == null) throw new InvalidDataException("Нет Events Format.");
            string[] fields = line[9..].TrimStart().Split(',', format.Length);
            if (fields.Length != format.Length) throw new InvalidDataException("Некорректная строка Dialogue.");
            int effect = Array.FindIndex(format, f => f.Equals("Effect", StringComparison.OrdinalIgnoreCase));
            int start = Array.FindIndex(format, f => f.Equals("Start", StringComparison.OrdinalIgnoreCase));
            int end = Array.FindIndex(format, f => f.Equals("End", StringComparison.OrdinalIgnoreCase));
            int style = Array.FindIndex(format, f => f.Equals("Style", StringComparison.OrdinalIgnoreCase));
            if (effect < 0 || start < 0 || end < 0) throw new InvalidDataException("Нет обязательных полей ASS.");
            string token = fields[effect].StartsWith("alicia:", StringComparison.Ordinal) ? fields[effect][7..] : "";
            result.Add(new AssEvent(token, fields[^1], fields[start], fields[end], style >= 0 ? fields[style] : ""));
        }
        if (result.Count == 0) throw new InvalidDataException("В ASS нет строк Dialogue.");
        return result;
    }
}
