using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

public static partial class TxtExchange
{
    public static ImportReport Import(LocalizationWorkspace workspace)
    {
        if (workspace.Catalog?.SourceLanguage == "CN") return ChineseTxtExchange.Import(workspace);
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не создан.");
        var mapping = LoadMapping(workspace);
        var report = new ImportReport { Format = "TXT" };
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        var incoming = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        var conflicts = new HashSet<string>(StringComparer.Ordinal);
        foreach (string file in Directory.EnumerateFiles(workspace.Settings.TranslatedDirectory, "*.txt", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            if (Path.GetFileName(file).Equals("README.txt", StringComparison.OrdinalIgnoreCase)) continue;
            report.Files++;
            try
            {
                var seen = new HashSet<int>();
                var validated = new List<TranslationRecord>();
                int untranslated = 0;
                foreach (string raw in File.ReadAllLines(file))
                {
                    if (string.IsNullOrWhiteSpace(raw) || raw.StartsWith("=== ", StringComparison.Ordinal) && raw.EndsWith(" ===", StringComparison.Ordinal)) continue;
                    var match = NumberedLine().Match(raw);
                    if (!match.Success || !int.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, out int number))
                        throw new InvalidDataException("Ожидается строка вида 123# текст: " + raw[..Math.Min(70, raw.Length)]);
                    if (!seen.Add(number)) throw new InvalidDataException($"Повторён номер {number} в одном файле.");
                    if (!mapping.Lines.TryGetValue(number, out var source)) throw new InvalidDataException($"Неизвестный номер {number}. Нужен экспорт из этой базы.");
                    string text = match.Groups[2].Value;
                    if (source.Speaker.Length > 0)
                    {
                        string prefix = source.Speaker + " ";
                        if (!text.StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidDataException($"{number}#: изменено имя говорящего «{source.Speaker}».");
                        text = text[prefix.Length..];
                    }
                    text = Unescape(text);
                    foreach (string id in source.TargetIds)
                        if (!catalog.Entries.TryGetValue(id, out var entry) || entry.Original != source.Original)
                            throw new InvalidDataException($"{number}#: исходный текст {id} изменился или удалён. Нужен новый экспорт.");
                    if (text == source.Original) { untranslated++; continue; }
                    if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException($"{number}#: пустой перевод.");
                    // Keep raw game markup and placeholders readable; reject lost or added formatting.
                    var originalParts = AssExchange.Encode("", source.Original, "").Protected.Values.Order(StringComparer.Ordinal);
                    var translatedParts = AssExchange.Encode("", text, "").Protected.Values.Order(StringComparer.Ordinal);
                    if (!originalParts.SequenceEqual(translatedParts)) throw new InvalidDataException($"{number}#: изменены параметры или разметка.");
                    validated.AddRange(source.TargetIds.Select(id => new TranslationRecord
                    {
                        TextId = id, OriginalHash = CatalogJson.Hash(source.Original), Text = text,
                        SourceFile = file, ImportedAt = report.ImportedAt
                    }));
                }
                // Commit this file to the batch only after every numbered row has passed validation.
                report.SourceNotTranslated += untranslated;
                foreach (var record in validated)
                {
                    if (incoming.TryGetValue(record.TextId, out var previous) && previous.Text != record.Text)
                    {
                        conflicts.Add(record.TextId);
                        report.Conflicts.Add($"{record.TextId}: разные переводы в {previous.SourceFile} и {file}");
                    }
                    else incoming[record.TextId] = record;
                }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException or JsonException)
            {
                report.Errors.Add(file + ": " + ex.Message);
            }
        }
        var updates = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        foreach (var (id, record) in incoming)
        {
            if (conflicts.Contains(id)) continue;
            if (workspace.Translations.TryGetValue(id, out var old))
            {
                if (old.NotRequiredHash.Length == 0 && old.Text == record.Text && old.OriginalHash == record.OriginalHash) { report.Unchanged++; continue; }
            }
            updates[id] = record;
        }
        if (updates.Count > 0) workspace.SaveTranslations(updates);
        report.Imported = updates.Count;
        CatalogJson.WriteAtomic(Path.Combine(workspace.ReportsDirectory,
            DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture) + "-txt-import.json"), report);
        return report;
    }

    [GeneratedRegex("^([1-9][0-9]*)# (.*)$", RegexOptions.CultureInvariant)]
    private static partial Regex NumberedLine();
}
