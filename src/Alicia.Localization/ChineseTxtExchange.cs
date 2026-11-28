using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

public sealed class ChineseTxtMapping
{
    public int Version { get; set; } = 1;
    public Dictionary<int, TxtSourceLine> Lines { get; set; } = [];
    public Dictionary<string, List<int>> Files { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> ActiveFiles { get; set; } = new(StringComparer.Ordinal);
}

/// <summary>Stable numbered Chinese text, with mappings kept outside translator files.</summary>
public static partial class ChineseTxtExchange
{
    private static string MappingPath(LocalizationWorkspace workspace) => Path.Combine(workspace.DirectoryPath, "cn-txt-mapping.json");
    private static ChineseTxtMapping Load(LocalizationWorkspace workspace)
    {
        string path = MappingPath(workspace);
        var mapping = File.Exists(path) ? CatalogJson.Read<ChineseTxtMapping>(path) : new ChineseTxtMapping();
        if (mapping.Version != 1) throw new InvalidDataException("Неизвестная версия китайского TXT.");
        return mapping;
    }

    public static ExportResult Export(LocalizationWorkspace workspace, IEnumerable<TextGroup>? selection = null, bool pendingOnly = false)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.");
        var mapping = Load(workspace);
        var known = mapping.Lines.ToDictionary(pair => pair.Value.Identity, pair => pair.Key, StringComparer.Ordinal);
        int next = mapping.Lines.Keys.DefaultIfEmpty(0).Max();
        var targets = catalog.Entries.Values.GroupBy(entry => entry.Original, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Id).ToList(), StringComparer.Ordinal);
        int files = 0, lines = 0;
        Directory.CreateDirectory(workspace.OriginalsDirectory);
        foreach (var group in selection ?? catalog.Groups)
        {
            var rows = ChineseCatalog.UsesUniqueTextParts(group.Category) ? CatalogPresentation.UniqueRows(catalog, group) : CatalogPresentation.Rows(catalog, group);
            // Export whole packages even for the pending filter: never produce a tiny remainder file.
            if (rows.Count == 0 || pendingOnly && !rows.Any(row => row.TargetIds.Any(id => !workspace.IsComplete(catalog.Entries[id])))) continue;
            var output = new StringBuilder();
            var numbers = new List<int>();
            string previousScene = "";
            bool previousMetadata = false;
            string previousRoute = "";
            foreach (var row in rows)
            {
                string original = catalog.Entries[row.Occurrence.TextId].Original;
                string speaker = row.Occurrence.Speaker.Replace('\r', ' ').Replace('\n', ' ').Replace(':', '：');
                if (speaker.Length == 0) speaker = "旁白";
                string identity = row.Occurrence.Id + "|" + CatalogJson.Hash(original + "|" + speaker);
                if (!known.TryGetValue(identity, out int number))
                {
                    known[identity] = number = ++next;
                    mapping.Lines[number] = new TxtSourceLine { Identity = identity, Original = original, Speaker = speaker };
                }
                var source = mapping.Lines[number];
                source.TargetIds = targets[original];
                numbers.Add(number);
                if (output.Length > 0 && row.Occurrence.SectionKey != previousScene) output.AppendLine();
                bool metadata = StorySequenceOrganizer.IsMetadata(row.Occurrence);
                if (StorySequenceOrganizer.IsStorySection(row.Occurrence) && (previousScene != row.Occurrence.SectionKey || previousMetadata != metadata))
                    output.AppendLine(StorySequenceOrganizer.Header(row.Occurrence));
                string route = StorySequenceOrganizer.RouteHeader(row.Occurrence);
                if (route.Length > 0 && route != previousRoute) output.AppendLine(route);
                previousRoute = route;
                previousScene = row.Occurrence.SectionKey;
                previousMetadata = metadata;
                output.AppendLine(NumberedText(number, source, original));
            }
            string name = group.Title + "-" + CatalogJson.Hash(string.Join(",", numbers))[..8] + ".txt";
            name = string.Concat(name.Select(character => Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
            if (mapping.ActiveFiles.TryGetValue(group.Id, out string? old) && old != name) RetireOriginal(workspace, old);
            mapping.Files[name] = numbers;
            mapping.ActiveFiles[group.Id] = name;
            // Save identities before exposing the generated text.
            CatalogJson.WriteAtomic(MappingPath(workspace), mapping);
            AssOriginalStore.WriteText(Path.Combine(workspace.OriginalsDirectory, name), output.ToString());
            files++;
            lines += numbers.Count;
        }
        var valid = catalog.Groups.Select(group => group.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var (id, file) in mapping.ActiveFiles.ToList())
            if (!valid.Contains(id)) { RetireOriginal(workspace, file); mapping.ActiveFiles.Remove(id); }
        CatalogJson.WriteAtomic(MappingPath(workspace), mapping);
        return new ExportResult(workspace.OriginalsDirectory, files, lines);
    }

    private static void RetireOriginal(LocalizationWorkspace workspace, string name)
    {
        if (Path.GetFileName(name) != name) throw new InvalidDataException("Недопустимый путь TXT.");
        string source = Path.Combine(workspace.OriginalsDirectory, name);
        if (!File.Exists(source)) return;
        string backup = Path.Combine(workspace.DirectoryPath, "backups", "cn-originals-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(backup);
        File.Move(source, Path.Combine(backup, name));
    }

    public static ImportReport Import(LocalizationWorkspace workspace)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.");
        var mapping = Load(workspace);
        var report = new ImportReport { Format = "TXT CN → RU" };
        var incoming = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        foreach (string file in Directory.EnumerateFiles(workspace.Settings.TranslatedDirectory, "*.txt", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            if (Path.GetFileName(file).Equals("README.txt", StringComparison.OrdinalIgnoreCase)) continue;
            report.Files++;
            try
            {
                var seen = new HashSet<int>();
                var validated = new List<TranslationRecord>();
                foreach (string raw in File.ReadAllLines(file))
                {
                    if (string.IsNullOrWhiteSpace(raw) || StorySequenceOrganizer.IsHeader(raw)) continue;
                    var match = NumberedLine().Match(raw);
                    if (!match.Success || !int.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, out int number))
                        throw new InvalidDataException("Ожидается #1 Текст или #1 Имя: Текст.");
                    if (!seen.Add(number)) throw new InvalidDataException($"Повторён номер #{number}.");
                    if (!mapping.Lines.TryGetValue(number, out var source)) throw new InvalidDataException($"Неизвестный номер #{number}.");
                    string text = Unescape(TranslationPayload(source, match.Groups[2].Value, translatedSpeaker: false));
                    foreach (string id in source.TargetIds)
                        if (!catalog.Entries.TryGetValue(id, out var entry) || entry.Original != source.Original)
                            throw new InvalidDataException($"#{number}: китайский исходник изменился. Нужен новый экспорт.");
                    if (text == source.Original) { report.SourceNotTranslated++; continue; }
                    if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException($"#{number}: пустой перевод.");
                    var before = AssExchange.Encode("", source.Original, "").Protected.Values.Order(StringComparer.Ordinal);
                    var after = AssExchange.Encode("", text, "").Protected.Values.Order(StringComparer.Ordinal);
                    if (!before.SequenceEqual(after)) throw new InvalidDataException($"#{number}: изменены параметры или разметка.");
                    validated.AddRange(source.TargetIds.Select(id => new TranslationRecord
                    {
                        TextId = id, OriginalHash = CatalogJson.Hash(source.Original), Text = text,
                        SourceFile = file, ImportedAt = report.ImportedAt
                    }));
                }
                // Full exported files must retain their rows. Renamed/split work still uses stable numbers.
                if (mapping.Files.TryGetValue(Path.GetFileName(file), out var expected) && !seen.SetEquals(expected))
                    throw new InvalidDataException("Изменён набор строк исходного файла.");
                foreach (var record in validated)
                {
                    if (incoming.TryGetValue(record.TextId, out var previous) && previous.Text != record.Text)
                        report.Conflicts.Add($"{record.TextId}: разные переводы в {previous.SourceFile} и {file}.");
                    else incoming[record.TextId] = record;
                }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException)
            {
                report.Errors.Add(file + ": " + ex.Message);
            }
        }
        // A broken batch never partially modifies the translator database.
        if (report.Errors.Count + report.Conflicts.Count == 0)
        {
            var updates = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
            foreach (var (id, record) in incoming)
            {
                if (workspace.Translations.TryGetValue(id, out var old) && old.NotRequiredHash.Length == 0 && old.Text == record.Text && old.OriginalHash == record.OriginalHash)
                    report.Unchanged++;
                else updates[id] = record;
            }
            if (updates.Count > 0) workspace.SaveTranslations(updates);
            report.Imported = updates.Count;
        }
        CatalogJson.WriteAtomic(Path.Combine(workspace.ReportsDirectory, Guid.NewGuid().ToString("N") + "-cn-txt-import.json"), report);
        return report;
    }

    private static string Escape(string text) => text.Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("\r", "\\r", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal);

    private static string Unescape(string text, bool allowMarkdownEscapes = false)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\') { result.Append(text[i]); continue; }
            if (++i == text.Length) throw new InvalidDataException("Незавершённый обратный слеш.");
            result.Append(text[i] switch
            {
                'n' => '\n', 'r' => '\r', '\\' => '\\',
                var c when allowMarkdownEscapes && "<>#*_[]()!`-.:/".Contains(c) => c,
                _ => throw new InvalidDataException($"Неизвестная escape-последовательность: \\{text[i]}.")
            });
        }
        return result.ToString();
    }

    [GeneratedRegex("^#([1-9][0-9]*) (.*)$", RegexOptions.CultureInvariant)]
    private static partial Regex NumberedLine();
}
