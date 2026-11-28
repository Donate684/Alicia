using System.Globalization;
using System.Text;

namespace Alicia.Localization;

public sealed class TxtMapping
{
    public int Version { get; set; } = 1;
    public Dictionary<int, TxtSourceLine> Lines { get; set; } = [];
    public Dictionary<string, string> Files { get; set; } = new(StringComparer.Ordinal);
}

public sealed class TxtSourceLine
{
    public string Identity { get; set; } = "";
    public string Original { get; set; } = "";
    public string Speaker { get; set; } = "";
    public List<string> TargetIds { get; set; } = [];
}

/// <summary>Plain text exchange. Numeric identities live in the database, never in editor-specific metadata.</summary>
public static partial class TxtExchange
{
    public const int LayoutVersion = 105;
    private static string MappingPath(LocalizationWorkspace workspace) => Path.Combine(workspace.DirectoryPath, "txt-mapping.json");

    private static TxtMapping LoadMapping(LocalizationWorkspace workspace)
    {
        string path = MappingPath(workspace);
        var mapping = File.Exists(path) ? CatalogJson.Read<TxtMapping>(path) : new TxtMapping();
        if (mapping.Version != 1) throw new InvalidDataException("Неизвестная версия привязок TXT.");
        return mapping;
    }

    public static ExportResult Export(LocalizationWorkspace workspace, IEnumerable<TextGroup>? selection = null, bool pendingOnly = false)
    {
        if (workspace.Catalog?.SourceLanguage == "CN") return ChineseTxtExchange.Export(workspace, selection, pendingOnly);
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не создан.");
        var groups = (selection ?? catalog.Groups).ToList();
        var mapping = LoadMapping(workspace);
        var known = mapping.Lines.ToDictionary(pair => (pair.Value.Original, pair.Value.Speaker), pair => pair.Key);
        int next = mapping.Lines.Keys.DefaultIfEmpty(0).Max();
        var allTargets = catalog.Entries.Values.Where(entry => entry.Original.Length > 0)
            .GroupBy(entry => entry.Original, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Id).ToList(), StringComparer.Ordinal);
        var contents = new Dictionary<string, string>(StringComparer.Ordinal);
        int count = 0;
        foreach (var partition in groups.Where(group => group.Lines.Count > 0).GroupBy(AssExchange.Partition))
        {
            var ordered = partition.OrderBy(group => int.TryParse(group.Context.FirstOrDefault(c => c.Kind == "quest-order")?.Value,
                NumberStyles.Integer, CultureInfo.InvariantCulture, out int order) ? order : int.MaxValue)
                .ThenBy(group => group.Title, NaturalOrder.Instance).ToList();
            var rows = CatalogPresentation.Rows(catalog, ordered).Where(row => !pendingOnly ||
                row.TargetIds.Any(id => !workspace.IsComplete(catalog.Entries[id]))).ToList();
            if (rows.Count == 0) continue;
            var sections = AssSectionHeaders.ForRows(ordered, rows);
            var output = new StringBuilder();
            string previous = "";
            int sectionNumber = 0;
            foreach (var row in rows)
            {
                var occurrence = row.Occurrence;
                string original = catalog.Entries[occurrence.TextId].Original;
                string speaker = occurrence.Speaker.Replace('\r', ' ').Replace('\n', ' ').Trim();
                if (!known.TryGetValue((original, speaker), out int number))
                {
                    number = ++next;
                    known[(original, speaker)] = number;
                    mapping.Lines[number] = new TxtSourceLine { Original = original, Speaker = speaker };
                }
                var source = mapping.Lines[number];
                source.TargetIds = source.TargetIds.Concat(allTargets[original]).Distinct(StringComparer.Ordinal).ToList();
                var section = sections.GetValueOrDefault(occurrence.Id, (partition.Key, ordered[0].Title));
                if (section.Item1 != previous)
                {
                    if (output.Length > 0) output.AppendLine();
                    output.Append("=== файл ").Append((++sectionNumber).ToString("D3", CultureInfo.InvariantCulture)).AppendLine(" ===");
                    previous = section.Item1;
                }
                output.Append(number.ToString(CultureInfo.InvariantCulture)).Append("# ");
                if (speaker.Length > 0) output.Append(speaker).Append(' ');
                output.AppendLine(Escape(original));
                count++;
            }
            string[] segments = partition.Key.Split('/').Select(SafeName).ToArray();
            segments[^1] += "-" + CatalogJson.Hash(partition.Key)[..8] + ".txt";
            string relative = Path.Combine(segments);
            contents[relative] = output.ToString();
            mapping.Files[partition.Key] = relative;
        }
        Directory.CreateDirectory(workspace.OriginalsDirectory);
        // Persist identities before making their files available to translators.
        CatalogJson.WriteAtomic(MappingPath(workspace), mapping);
        foreach (var (relative, text) in contents)
        {
            string path = Path.Combine(workspace.OriginalsDirectory, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            AssOriginalStore.WriteText(path, text);
        }
        var valid = catalog.Groups.Select(AssExchange.Partition).ToHashSet(StringComparer.Ordinal);
        foreach (var (partition, relative) in mapping.Files.ToList())
        {
            if (valid.Contains(partition)) continue;
            string root = Path.GetFullPath(workspace.OriginalsDirectory) + Path.DirectorySeparatorChar;
            string path = Path.GetFullPath(Path.Combine(root, relative));
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Путь TXT вне originals.");
            if (File.Exists(path)) File.Delete(path);
            mapping.Files.Remove(partition);
        }
        CatalogJson.WriteAtomic(MappingPath(workspace), mapping);
        AssOriginalStore.WriteText(Path.Combine(workspace.OriginalsDirectory, "README.txt"),
            "Переводите текст после N#. Если после номера указан говорящий, сохраните его имя и следующий пробел.\r\n" +
            "Заголовки === раздел === служат для чтения: их можно менять или удалять.\r\n" +
            "Номера постоянные: строки можно переставлять, файл можно переименовать или разделить. Не меняйте номера.\r\n" +
            "Точные повторы объединены; перевод применяется ко всем связанным ID.\r\n" +
            "Внутри строки: \\n = перенос, \\r = возврат каретки, \\\\ = обратный слеш. Параметры {0} и разметку сохраняйте.\r\n" +
            "Готовые TXT положите в: " + workspace.Settings.TranslatedDirectory + "\r\n");
        return new(workspace.OriginalsDirectory, contents.Count, count);
    }

    private static string SafeName(string value)
    {
        string result = string.Concat(value.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim().TrimEnd('.');
        return result.Length == 0 || result is "." or ".." ? "раздел" : result[..Math.Min(100, result.Length)];
    }

    private static string Escape(string value) => value.Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("\r", "\\r", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal);

    private static string Unescape(string value)
    {
        var result = new StringBuilder();
        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] != '\\') { result.Append(value[i]); continue; }
            if (++i >= value.Length) throw new InvalidDataException("Незавершённый обратный слеш.");
            result.Append(value[i] switch { 'n' => '\n', 'r' => '\r', '\\' => '\\', _ => throw new InvalidDataException("Неизвестная escape-последовательность: \\" + value[i]) });
        }
        return result.ToString();
    }
}
