using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

public sealed class AssManifest
{
    public int Version { get; set; } = 2;
    public string Bundle { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Dictionary<string, AssLine> Lines { get; set; } = new(StringComparer.Ordinal);
    public List<AssFile> Files { get; set; } = [];
    public List<TextGroup> Groups { get; set; } = [];
}

public sealed class AssLine
{
    public string Token { get; set; } = "";
    public string TextId { get; set; } = "";
    public List<string> TargetIds { get; set; } = [];
    public string Original { get; set; } = "";
    public string Encoded { get; set; } = "";
    public string ExportedText { get; set; } = "";
    public List<string> ChineseEncoded { get; set; } = [];
    public Dictionary<string, string> Protected { get; set; } = new(StringComparer.Ordinal);
}

public sealed record AssSeparator(int Index, string Title);
public sealed record AssFile(string File, string Context, List<string> Tokens, string Key = "", List<AssSeparator>? Separators = null);
public sealed record ExportResult(string Directory, int Files, int Lines);

public static partial class AssExchange
{
    public const int ExportLayoutVersion = 17;
    internal const string SeparatorStyle = "AliciaSection";

    public static ExportResult Export(LocalizationWorkspace workspace, IEnumerable<TextGroup>? selection = null, bool pendingOnly = false)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не создан.");
        var groups = (selection ?? catalog.Groups).Where(g => g.Lines.Count > 0).ToList();
        string bundle = CatalogJson.Hash(ExportLayoutVersion + "|" + pendingOnly + "|" + string.Join("\n",
            groups.OrderBy(g => g.Id, StringComparer.Ordinal).SelectMany(g => g.Lines.Select(l =>
                g.Id + "|" + l.Id + "|" + string.Join(",", l.Aliases) + "|" + CatalogJson.Hash(catalog.Entries[l.TextId].Original) + "|" +
                string.Join(",", l.Aliases.Append(l.TextId).Select(id => CatalogJson.Hash(catalog.Entries[id].ChineseOriginal))) + "|" +
                (pendingOnly ? string.Join(",", l.Aliases.Append(l.TextId).Select(id => workspace.TranslationStatus(catalog.Entries[id]))) : "")))));
        string directory = workspace.OriginalsDirectory;
        var store = new AssOriginalStore(workspace);
        var contents = new Dictionary<string, string>(StringComparer.Ordinal);
        var manifest = new AssManifest { Bundle = bundle, Groups = groups };
        // A whole mission/location is a translation unit. Never split it by arbitrary line count.
        var partitions = groups.GroupBy(Partition).OrderBy(g => g.Key, StringComparer.Ordinal);
        foreach (var partition in partitions)
        {
            string fileKey = CatalogJson.Hash(partition.Key);
            var output = new StringBuilder(Header(bundle, partition.Key, fileKey));
            var tokens = new List<string>();
            var separators = new List<AssSeparator>();
            int index = 0;
            var orderedGroups = partition.OrderBy(g =>
                int.TryParse(g.Context.FirstOrDefault(c => c.Kind == "quest-order")?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int order) ? order : int.MaxValue)
                .ThenBy(g => g.Title, NaturalOrder.Instance).ToList();
            var rows = CatalogPresentation.Rows(catalog, orderedGroups)
                .Where(row => !pendingOnly || row.TargetIds.Any(id => workspace.TranslationStatus(catalog.Entries[id]) != "Переведено")).ToList();
            var sections = AssSectionHeaders.ForRows(orderedGroups, rows);
            string previousSection = "";
            foreach (var row in rows)
            {
                    var line = row.Occurrence;
                    var targets = row.TargetIds;
                    var entry = catalog.Entries[line.TextId];
                    if (sections.TryGetValue(line.Id, out var section) && section.Key != previousSection)
                    {
                        separators.Add(new AssSeparator(index, section.Title));
                        AppendEvent(output, index++, SeparatorStyle, "РАЗДЕЛ", section.Title);
                        previousSection = section.Key;
                    }
                    string token = line.Id;
                    var mapped = Encode(entry.Id, entry.Original, token);
                    mapped.TargetIds = targets.ToList();
                    if (entry.SourceLanguage == "EN")
                        mapped.ChineseEncoded = targets.Select(id => catalog.Entries[id].ChineseOriginal)
                            .Where(text => !string.IsNullOrWhiteSpace(text)).Distinct(StringComparer.Ordinal)
                            .Select(text => Encode(entry.Id, text, token).Encoded).ToList();
                    mapped.ExportedText = ChineseTranslationSource(mapped, targets.Select(id => catalog.Entries[id]));
                    manifest.Lines[token] = mapped;
                    tokens.Add(token);
                    AppendEvent(output, index++, "Default", line.Speaker, mapped.ExportedText);
            }
            if (tokens.Count == 0) continue;
            string[] segments = partition.Key.Split('/').Select(SafeName).ToArray();
            segments[^1] += "-" + CatalogJson.Hash(partition.Key)[..8] + ".ass";
            string file = Path.Combine(segments);
            contents[file] = output.ToString();
            manifest.Files.Add(new AssFile(file, partition.Key, tokens, fileKey, separators));
        }
        store.Commit(manifest, partitions.Select(p => p.Key), catalog, contents);
        AssOriginalStore.WriteText(Path.Combine(directory, "README.txt"),
            "Переводите только Text строк Dialogue. Effect пустой; привязка по номеру строки хранится в manifest.\r\n" +
            "В Text только китайский исходник. Замените его русским переводом без языковых меток. Английский хранится в базе для EN → RU.\r\n" +
            "Сохраняйте каждый токен ⟦P…⟧ один раз: при импорте он восстановит английское форматирование и параметры.\r\n" +
            "Разные китайские варианты перечислены внутри одной строки. 【中文缺失】 означает отсутствие китайского: оставьте эту строку без перевода.\r\n" +
            "Сохраните заголовки Alicia-Bundle и Alicia-File. Не меняйте порядок, число строк и времена.\r\n" +
            "Если редактор удаляет служебные комментарии (SONOKO), сохраняйте исходное имя файла: импорт восстановит текущую привязку по имени. Title можно менять или удалять.\r\n" +
            "Строки стиля AliciaSection — видимые разделители записей/разговоров, не перевод для игры. Их текст можно менять.\r\n" +
            "Не удаляйте разделители, не меняйте их стиль, порядок и времена. Импорт пропускает их по manifest.\r\n" +
            "Остальные строки переводимые. Name — говорящий. Время синтетическое, не тайминг игры.\r\n" +
            "Точные повторы исходного текста внутри файла объединены. Перевод применяется ко всем связанным ID; все использования сохранены в manifest.\r\n" +
            "Токены ⟦P…⟧ — форматирование/параметры: сохраняйте без изменений. Можно менять их положение.\r\n" +
            "Графовые ветки — альтернативы, не единая последовательность. manifest.json содержит полный граф и источники.\r\n" +
            "Положите переведённые .ass (с любыми именами) в: " + workspace.Settings.TranslatedDirectory + "\r\n" +
            "Оригиналы обновляются на месте. Устаревшие ASS удаляются; старые привязки сохраняются в базе для импорта.\r\n");
        return new ExportResult(directory, manifest.Files.Count, manifest.Files.Sum(f => f.Tokens.Count));
    }

    public static string Partition(TextGroup group)
    {
        if (group.ExportPartition.Length > 0) return group.ExportPartition;
        if (group.Category == "NPC и противники") return group.Category + "/" + group.Title;
        var missions = group.Context.Where(c => c.Kind == "mission").Select(c => c.Value).Distinct().Order(StringComparer.Ordinal).ToArray();
        var scenes = group.Context.Where(c => c.Kind == "scene").Select(c => c.Value).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (missions.Length > 0)
            return "Сюжет/" + string.Join("+", missions) + "/" + (scenes.Length > 0 ? string.Join("+", scenes) : "Локация не установлена");
        if (group.Category == "Сюжетные диалоги")
        {
            string chapter = group.Context.FirstOrDefault(c => c.Kind == "chapter-hint")?.Value ?? group.Key;
            return "Сюжет (связь по имени)/" + chapter + "/" + (scenes.Length > 0 ? string.Join("+", scenes) : "Локация не установлена");
        }
        return group.Category + "/" + group.Key;
    }

    private static string ChineseTranslationSource(AssLine english, IEnumerable<TextEntry> entries)
    {
        var sources = entries.Select(entry => entry.SourceLanguage == "CN" ? entry.Original : entry.ChineseOriginal)
            .Where(text => !string.IsNullOrWhiteSpace(text)).Distinct(StringComparer.Ordinal).ToList();
        if (sources.Count == 0)
            return "【中文缺失】" + string.Concat(english.Protected.Keys);

        var chinese = Encode(english.TextId, sources[0], english.Token);
        var available = english.Protected.Keys.ToList();
        var replacements = new Dictionary<string, string>(StringComparer.Ordinal);
        // Exact parameters retain their English identity even when Chinese reorders them.
        foreach (var part in chinese.Protected)
        {
            string? same = available.FirstOrDefault(key => english.Protected[key] == part.Value);
            if (same == null) continue;
            replacements[part.Key] = same;
            available.Remove(same);
        }
        foreach (string key in chinese.Protected.Keys.Where(key => !replacements.ContainsKey(key)))
        {
            replacements[key] = available.FirstOrDefault() ?? "";
            if (available.Count > 0) available.RemoveAt(0);
        }
        // One replacement pass avoids cascading marker substitutions.
        string primary = Marker().Replace(chinese.Encoded, match => replacements.GetValueOrDefault(match.Value, match.Value));
        primary += string.Concat(available);
        // Additional source variants remain visible without duplicating protected tokens.
        return string.Join("\\N", new[] { primary }.Concat(sources.Skip(1)
            .Select(text => Marker().Replace(Encode(english.TextId, text, english.Token).Encoded, ""))));
    }

    internal static AssLine Encode(string id, string original, string token)
    {
        var line = new AssLine { TextId = id, Original = original, Token = token };
        int index = 0;
        string encoded = ProtectedPart().Replace(original, match =>
        {
            string marker;
            do { marker = "⟦P" + index++ + "⟧"; } while (original.Contains(marker, StringComparison.Ordinal));
            line.Protected[marker] = match.Value;
            return marker;
        });
        line.Encoded = encoded.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Replace("\n", "\\N", StringComparison.Ordinal);
        return line;
    }

    internal static string Decode(AssLine line, string translated)
    {
        foreach (string marker in line.Protected.Keys)
            if (Count(translated, marker) != 1) throw new InvalidDataException($"Повреждён или повторён токен {marker} у {line.TextId}");
        foreach (Match marker in Marker().Matches(translated))
            if (!line.Protected.ContainsKey(marker.Value) && !line.Original.Contains(marker.Value, StringComparison.Ordinal))
                throw new InvalidDataException($"Неизвестный токен {marker.Value} у {line.TextId}");
        if (translated.Contains('{') || translated.Contains('}'))
            throw new InvalidDataException($"ASS override/новые скобки в {line.TextId}; исходные параметры представлены токенами.");
        string result = translated.Replace("\\N", "\n", StringComparison.Ordinal).Replace("\\n", "\n", StringComparison.Ordinal);
        foreach (var pair in line.Protected) result = result.Replace(pair.Key, pair.Value, StringComparison.Ordinal);
        return result;
    }

    private static int Count(string text, string part) => (text.Length - text.Replace(part, "", StringComparison.Ordinal).Length) / part.Length;
    private static string Field(string text) => text.Replace(',', ' ').Replace('\r', ' ').Replace('\n', ' ');
    private static void AppendEvent(StringBuilder output, int index, string style, string speaker, string text) =>
        output.Append("Dialogue: 0,").Append(Time(index * 5)).Append(',').Append(Time(index * 5 + 4))
            .Append(',').Append(style).Append(',').Append(Field(speaker)).Append(",0,0,0,,").AppendLine(text);
    private static string Time(int seconds) => $"{seconds / 3600}:{seconds / 60 % 60:D2}:{seconds % 60:D2}.00";
    private static string SafeName(string text)
    {
        var invalid = Path.GetInvalidFileNameChars().ToHashSet();
        string name = new string(text.Select(c => invalid.Contains(c) || c is '/' or '\\' ? '_' : c).ToArray()).Trim(' ', '.');
        if (name.Length == 0) name = "_";
        if (ReservedWindowsName().IsMatch(name)) name = "_" + name;
        return name[..Math.Min(140, name.Length)];
    }

    private static string Header(string bundle, string title, string fileKey) =>
        "[Script Info]\n; Alicia-Bundle: " + bundle + "\n; Alicia-File: " + fileKey + "\nTitle: " + Field(title) + "\nScriptType: v4.00+\nWrapStyle: 0\nScaledBorderAndShadow: yes\nPlayResX: 1920\nPlayResY: 1080\n\n" +
        "[V4+ Styles]\nFormat: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding\n" +
        "Style: Default,Arial,36,&H00FFFFFF,&H000000FF,&H00000000,&H00000000,0,0,0,0,100,100,0,0,1,2,0,2,20,20,20,1\n" +
        "Style: AliciaSection,Arial,26,&H0045C8FF,&H000000FF,&H00000000,&H00000000,-1,0,0,0,100,100,0,0,1,2,0,2,20,20,20,1\n\n" +
        "[Events]\nFormat: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text\n";

    [GeneratedRegex(@"<[^>\r\n]+>|\{[^{}\r\n]*\}|[{}]|\\[^\r\n]?")]
    private static partial Regex ProtectedPart();
    [GeneratedRegex("⟦P[0-9]+⟧")]
    private static partial Regex Marker();
    [GeneratedRegex("^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(?:\\.|$)", RegexOptions.IgnoreCase)]
    private static partial Regex ReservedWindowsName();
}
