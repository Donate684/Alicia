using System.Globalization;

namespace Alicia.Localization;

public sealed record ClipboardTranslationChange(int Number, string Original, string Previous, string Incoming,
    string Status, bool CanApply, IReadOnlyList<string> TargetIds);

public sealed class ClipboardTranslationReview
{
    public List<ClipboardTranslationChange> Changes { get; } = [];
    public int ImportedIds { get; internal set; }
    public int Ready => Changes.Count(change => change.CanApply);
    public int Errors => Changes.Count(change => change.Status.StartsWith("Ошибка", StringComparison.Ordinal));
    public string Summary => $"Изменений: {Ready}; без изменений/оригиналов: {Changes.Count - Ready - Errors}; ошибок: {Errors}. Пропущенные номера не меняются.";
}

public static partial class ChineseTxtExchange
{
    private static readonly System.Buffers.SearchValues<char> SentenceCharacters =
        System.Buffers.SearchValues.Create("<>[]{}\\.!?;,。！？；，…");
    public static string Identity(TextCatalog catalog, CatalogDisplayRow row)
    {
        string speaker = Speaker(row);
        return row.Occurrence.Id + "|" + CatalogJson.Hash(catalog.Entries[row.Occurrence.TextId].Original + "|" + speaker);
    }

    private static string Speaker(CatalogDisplayRow row)
    {
        string speaker = row.Occurrence.Speaker.Replace('\r', ' ').Replace('\n', ' ').Replace(':', '：');
        return speaker.Length == 0 ? "旁白" : speaker;
    }

    // Keep the legacy speaker in persistent identities; omit it only from presentation.
    public static string DisplaySpeaker(string speaker) => speaker == "旁白" ? "" : speaker;

    private static string NumberedText(int number, TxtSourceLine source, string original)
    {
        string speaker = DisplaySpeaker(source.Speaker);
        return "#" + number.ToString(CultureInfo.InvariantCulture) + " " +
            (speaker.Length > 0 ? speaker + ": " : "") + Escape(original);
    }

    private static string TranslationPayload(TxtSourceLine source, string value, bool translatedSpeaker)
    {
        if (value == Escape(source.Original)) return value;
        if (DisplaySpeaker(source.Speaker).Length == 0)
        {
            // Older copied/exported work remains valid; ordinary colons in nameless text are content.
            foreach (string prefix in new[] { "旁白: ", "旁白：", "旁白:" })
                if (value.StartsWith(prefix, StringComparison.Ordinal)) return value[prefix.Length..].TrimStart(' ');
            return value;
        }
        if (!translatedSpeaker)
        {
            string prefix = source.Speaker + ": ";
            if (!value.StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidDataException("изменено имя говорящего");
            return value[prefix.Length..];
        }
        int colon = value.AsSpan().IndexOfAny(':', '：');
        // Clipboard identity is the persistent number; the speaker label is optional.
        if (colon < 0) return value;
        string candidate = value[..colon];
        // A sentence or markup before a colon is part of a nameless reply, not a speaker label.
        if (candidate != source.Speaker && (candidate.Length > 64 || candidate.AsSpan().IndexOfAny(SentenceCharacters) >= 0))
            return value;
        string result = value[(colon + 1)..];
        return result.StartsWith(' ') ? result[1..] : result;
    }

    public static IReadOnlyDictionary<string, int> NumberIndex(LocalizationWorkspace workspace) =>
        Load(workspace).Lines.ToDictionary(pair => pair.Value.Identity, pair => pair.Key, StringComparer.Ordinal);

    public static string CopyRows(LocalizationWorkspace workspace, IEnumerable<CatalogDisplayRow> selection)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.");
        var mapping = Load(workspace);
        var known = mapping.Lines.ToDictionary(pair => pair.Value.Identity, pair => pair.Key, StringComparer.Ordinal);
        var targets = catalog.Entries.Values.GroupBy(entry => entry.Original, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Id).ToList(), StringComparer.Ordinal);
        int next = mapping.Lines.Keys.DefaultIfEmpty(0).Max();
        var output = new List<string>();
        string previousSection = "";
        bool previousMetadata = false;
        string previousRoute = "";
        // Story repetition is context, not dictionary noise: preserve it within complete scenes.
        foreach (var row in selection.DistinctBy(row => StorySequenceOrganizer.IsStorySection(row.Occurrence) ?
                     StorySequenceOrganizer.IsDialog(row.Occurrence) && !StorySequenceOrganizer.IsMetadata(row.Occurrence) ? row.Occurrence.Id : row.Occurrence.SectionKey + "|" + catalog.Entries[row.Occurrence.TextId].Original :
                     catalog.Entries[row.Occurrence.TextId].Original, StringComparer.Ordinal))
        {
            string original = catalog.Entries[row.Occurrence.TextId].Original;
            string identity = Identity(catalog, row);
            if (!known.TryGetValue(identity, out int number))
            {
                known[identity] = number = ++next;
                mapping.Lines[number] = new TxtSourceLine { Identity = identity, Original = original, Speaker = Speaker(row) };
            }
            var source = mapping.Lines[number];
            source.TargetIds = targets[original];
            if (StorySequenceOrganizer.IsStorySection(row.Occurrence))
            {
                bool metadata = StorySequenceOrganizer.IsMetadata(row.Occurrence);
                if (previousSection != row.Occurrence.SectionKey || previousMetadata != metadata)
                    output.Add(StorySequenceOrganizer.Header(row.Occurrence));
                previousSection = row.Occurrence.SectionKey;
                previousMetadata = metadata;
                string route = StorySequenceOrganizer.RouteHeader(row.Occurrence);
                if (route.Length > 0 && route != previousRoute) output.Add(route);
                previousRoute = route;
            }
            output.Add(NumberedText(number, source, original));
        }
        if (output.Count > 0) CatalogJson.WriteAtomic(MappingPath(workspace), mapping);
        return string.Join(Environment.NewLine, output);
    }

    public static ClipboardTranslationReview PreviewClipboard(LocalizationWorkspace workspace, string text)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.");
        var mapping = Load(workspace);
        var review = new ClipboardTranslationReview();
        var targets = catalog.Entries.Values.GroupBy(entry => entry.Original, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(entry => entry.Id).ToList(), StringComparer.Ordinal);
        var seen = new Dictionary<int, string>();
        var conflictingNumbers = new HashSet<int>();
        foreach (string raw in text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            string line = raw.TrimStart('\uFEFF', ' ', '\t');
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("```", StringComparison.Ordinal) || StorySequenceOrganizer.IsHeader(line)) continue;
            if (line.StartsWith("\\#", StringComparison.Ordinal)) line = line[1..];
            int number = 0;
            string original = "", previous = "", incoming = "";
            IReadOnlyList<string> ids = Array.Empty<string>();
            try
            {
                var match = NumberedLine().Match(line);
                if (!match.Success || !int.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, out number))
                    throw new InvalidDataException("ожидается #1 Текст или #1 Имя: Текст");
                if (!mapping.Lines.TryGetValue(number, out var source)) throw new InvalidDataException("неизвестный номер");
                original = source.Original;
                // Number is the identity. A model may translate the speaker's display name.
                string encoded = TranslationPayload(source, match.Groups[2].Value, translatedSpeaker: true);
                incoming = Unescape(encoded, allowMarkdownEscapes: true);
                if (seen.TryGetValue(number, out string? duplicate))
                {
                    if (duplicate != incoming) { conflictingNumbers.Add(number); throw new InvalidDataException("разные переводы одного номера"); }
                    continue;
                }
                seen[number] = incoming;
                ids = targets.GetValueOrDefault(original) ?? Array.Empty<string>();
                if (source.TargetIds.Any(id => !catalog.Entries.TryGetValue(id, out var entry) || entry.Original != original) || ids.Count == 0)
                    throw new InvalidDataException("китайский исходник изменился; скопируйте его заново");
                previous = string.Join(" / ", ids.Select(id => workspace.Translations.GetValueOrDefault(id)?.Text ?? "")
                    .Where(value => value.Length > 0).Distinct(StringComparer.Ordinal));
                if (string.IsNullOrWhiteSpace(incoming)) throw new InvalidDataException("пустой перевод");
                var before = AssExchange.Encode("", original, "").Protected.Values.Order(StringComparer.Ordinal);
                var after = AssExchange.Encode("", incoming, "").Protected.Values.Order(StringComparer.Ordinal);
                if (!before.SequenceEqual(after)) throw new InvalidDataException("изменены параметры или разметка");
                bool unchanged = ids.All(id => workspace.Translations.TryGetValue(id, out var saved) &&
                    saved.NotRequiredHash.Length == 0 && saved.Text == incoming && saved.OriginalHash == CatalogJson.Hash(original));
                bool isOriginal = incoming == original;
                review.Changes.Add(new(number, original, previous, incoming,
                    isOriginal ? "Оригинал — пропущено" : unchanged ? "Без изменений" : "Принять", !isOriginal && !unchanged, ids));
            }
            catch (Exception ex) when (ex is InvalidDataException or ArgumentException)
            {
                review.Changes.Add(new(number, original, previous, incoming, "Ошибка: " + ex.Message, false, ids));
            }
        }
        var conflictingSources = review.Changes.Where(change => !change.Status.StartsWith("Ошибка", StringComparison.Ordinal) && change.Incoming != change.Original)
            .GroupBy(change => change.Original, StringComparer.Ordinal)
            .Where(group => group.Select(change => change.Incoming).Distinct(StringComparer.Ordinal).Count() > 1)
            .Select(group => group.Key).ToHashSet(StringComparer.Ordinal);
        for (int i = 0; i < review.Changes.Count; i++)
        {
            var change = review.Changes[i];
            if (conflictingNumbers.Contains(change.Number) || conflictingSources.Contains(change.Original))
                review.Changes[i] = change with { Status = "Ошибка: конфликт переводов", CanApply = false };
        }
        return review;
    }

    public static ClipboardTranslationReview ApplyClipboard(LocalizationWorkspace workspace, string text)
    {
        // Revalidate against current saved state when accepting a preview.
        var review = PreviewClipboard(workspace, text);
        var updates = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        foreach (var change in review.Changes.Where(change => change.CanApply))
            foreach (string id in change.TargetIds)
                updates[id] = new TranslationRecord
                {
                    TextId = id, OriginalHash = CatalogJson.Hash(change.Original), Text = change.Incoming,
                    SourceFile = "UI clipboard", ImportedAt = DateTimeOffset.UtcNow
                };
        if (updates.Count > 0) workspace.SaveTranslations(updates);
        review.ImportedIds = updates.Count;
        CatalogJson.WriteAtomic(Path.Combine(workspace.ReportsDirectory, Guid.NewGuid().ToString("N") + "-clipboard.json"), review);
        return review;
    }
}
