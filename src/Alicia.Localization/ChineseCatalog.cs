using System.Text.Json;

namespace Alicia.Localization;

/// <summary>Chinese source identity and dense translation packages, independent of English text.</summary>
public static class ChineseCatalog
{
    public const int MinimumRows = 100;
    private const int TargetRows = 300;

    public static TextCatalog Create(TextCatalog source)
    {
        var catalog = JsonSerializer.Deserialize<TextCatalog>(JsonSerializer.Serialize(source, CatalogJson.Options), CatalogJson.Options)!;
        CatalogScanner.RefreshChineseReferences(catalog);
        var speakerNames = catalog.Entries.Values.Where(entry => entry.ChineseOriginal.Length > 0)
            .GroupBy(entry => entry.Original, StringComparer.Ordinal)
            .Where(group => group.Select(entry => entry.ChineseOriginal).Distinct(StringComparer.Ordinal).Count() == 1)
            .ToDictionary(group => group.Key, group => group.First().ChineseOriginal, StringComparer.Ordinal);
        foreach (var entry in catalog.Entries.Values)
        {
            string chinese = entry.SourceLanguage == "CN" && entry.ChineseOriginal.Length == 0 ? entry.Original : entry.ChineseOriginal;
            entry.Original = chinese;
            entry.ChineseOriginal = chinese;
            entry.SourceLanguage = "CN";
        }
        catalog.Entries = catalog.Entries.Where(pair => pair.Value.Kind == "localized" && !string.IsNullOrWhiteSpace(pair.Value.Original))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        catalog.SourceLanguage = "CN";
        catalog.GroupingVersion = CatalogOrganizer.Version;
        catalog.CandidateEntries = 0;
        catalog.Scope = "Chinese localization table. Exact Chinese text → Russian; English is not a translation source.";
        foreach (var line in catalog.Groups.SelectMany(group => group.Lines))
            if (line.Speaker == "旁白") line.Speaker = "";

        // An existing CN workspace already owns complete story scenes. A UI-only layout
        // migration must not rebuild or reorder those scenes or their persistent IDs.
        if (source.SourceLanguage == "CN" && source.Groups.All(group => group.ExportPartition.StartsWith("CN/", StringComparison.Ordinal)))
        {
            SplitInterface(catalog);
            SplitReferenceSections(catalog);
            StorySequenceOrganizer.Organize(catalog);
            return catalog;
        }

        var unitsByScene = new Dictionary<string, TextGroup>(StringComparer.Ordinal);
        var represented = new HashSet<string>(StringComparer.Ordinal);
        var copiedContexts = new HashSet<(string Scene, string Group)>();
        foreach (var sourceGroup in catalog.Groups)
        {
            foreach (var line in sourceGroup.Lines.Where(line => catalog.Entries.ContainsKey(line.TextId)))
            {
                line.Aliases = line.Aliases.Where(id => catalog.Entries.TryGetValue(id, out var alias) &&
                    alias.Original == catalog.Entries[line.TextId].Original).ToList();
                line.Speaker = line.Speaker.Length == 0 ? "" : speakerNames.GetValueOrDefault(line.Speaker) ??
                    (line.Speaker.Any(character => character is >= '\u3400' and <= '\u9fff') ? line.Speaker : "");
                string scene = line.SectionKey.Length > 0 ? line.SectionKey : sourceGroup.Key;
                line.SectionKey = scene;
                if (line.SectionTitle.Length == 0) line.SectionTitle = sourceGroup.Title;
                if (!unitsByScene.TryGetValue(scene, out var unit))
                {
                    unit = new TextGroup { Id = CatalogJson.Hash("cn-scene/" + scene), Key = scene,
                        Category = sourceGroup.Category, Title = line.SectionTitle.Length > 0 ? line.SectionTitle : sourceGroup.Title };
                    unitsByScene[scene] = unit;
                }
                if (copiedContexts.Add((scene, sourceGroup.Id)))
                {
                    unit.Context.AddRange(sourceGroup.Context);
                    unit.Edges.AddRange(sourceGroup.Edges);
                }
                if (unit.Lines.All(existing => existing.Id != line.Id)) unit.Lines.Add(line);
                represented.Add(line.TextId);
                represented.UnionWith(line.Aliases);
            }
        }
        var units = unitsByScene.Values.ToList();
        foreach (var unit in units)
        {
            unit.Context = unit.Context.Distinct().ToList();
            unit.Edges = unit.Edges.Distinct().ToList();
        }
        var missing = catalog.Entries.Values.Where(entry => !represented.Contains(entry.Id)).ToList();
        if (missing.Count > 0)
        {
            var other = new TextGroup { Id = "cn-unclassified", Category = "Прочие тексты", Title = "Прочие тексты" };
            foreach (var entry in missing) other.Add(entry.Id, "text", "CN/" + entry.Id);
            units.Add(other);
        }
        catalog.Groups = [];
        var small = new List<TextGroup>();
        foreach (var category in units.GroupBy(group => group.Category))
        {
            var packages = new List<List<TextGroup>>();
            var pending = new List<TextGroup>();
            int count = 0;
            foreach (var group in category)
            {
                pending.Add(group);
                count += CatalogPresentation.Rows(catalog, group).Count;
                if (count < TargetRows) continue;
                packages.Add(pending);
                pending = [];
                count = 0;
            }
            if (pending.Count > 0)
            {
                if (count >= MinimumRows) packages.Add(pending);
                else if (packages.Count > 0) packages[^1].AddRange(pending);
                else small.AddRange(pending);
            }
            int number = 0;
            foreach (var package in packages) AddPackage(catalog, category.Key, ++number, package);
        }
        if (small.Count > 0)
        {
            int rows = small.Sum(group => CatalogPresentation.Rows(catalog, group).Count);
            if (rows < MinimumRows && catalog.Groups.Count > 0)
            {
                var previous = catalog.Groups.OrderBy(group => CatalogPresentation.Rows(catalog, group).Count).First();
                catalog.Groups.Remove(previous);
                small.Insert(0, previous);
            }
            AddPackage(catalog, "Прочие разделы", 1, small);
        }
        SplitInterface(catalog);
        SplitReferenceSections(catalog);
        StorySequenceOrganizer.Organize(catalog);
        return catalog;
    }

    public static void SplitInterface(TextCatalog catalog)
    {
        var sources = catalog.Groups.Where(group => group.Category == "Интерфейс").ToList();
        if (sources.Count == 0) return;
        int position = catalog.Groups.IndexOf(sources[0]);
        // Identical Chinese originals and every occurrence/alias stay in the same part.
        var unique = sources.SelectMany(group => group.Lines).DistinctBy(line => line.Id)
            .Where(line => catalog.Entries.ContainsKey(line.TextId))
            .GroupBy(line => catalog.Entries[line.TextId].Original, StringComparer.Ordinal).ToList();
        var chunks = unique.Chunk(TargetRows).Select(chunk => chunk.ToList()).ToList();
        if (chunks.Count > 1 && chunks[^1].Count < MinimumRows)
        {
            var tail = chunks[^2].Concat(chunks[^1]).ToList();
            chunks.RemoveRange(chunks.Count - 2, 2);
            int half = (tail.Count + 1) / 2;
            chunks.Add(tail.Take(half).ToList());
            chunks.Add(tail.Skip(half).ToList());
        }
        var context = sources.SelectMany(group => group.Context).Distinct().ToList();
        var edges = sources.SelectMany(group => group.Edges).Distinct().ToList();
        foreach (var group in sources) catalog.Groups.Remove(group);
        int number = 0;
        foreach (var chunk in chunks)
        {
            string title = "Интерфейс — " + (++number).ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
            var group = catalog.Group("Интерфейс", "cn/Интерфейс/" + number, title);
            group.ExportPartition = "CN/" + title;
            group.OrderBasis = "Interface-only exception: at most 300 exact Chinese originals per part. All IDs/occurrences retained. Story scenes are unchanged.";
            group.Context = context.ToList();
            group.Edges = edges.ToList();
            group.Lines = chunk.SelectMany(lines => lines).ToList();
            catalog.Groups.Remove(group);
            catalog.Groups.Insert(position++, group);
        }
    }

    public static bool UsesUniqueTextParts(string category) =>
        category is "Интерфейс" or "Архив и документы" or "Без установленного контекста";

    public static void SplitReferenceSections(TextCatalog catalog)
    {
        // Explicitly requested non-story exceptions. Smaller existing sections retain their IDs.
        foreach (var source in catalog.Groups.Where(group => group.Category is "Архив и документы" or "Без установленного контекста").ToList())
        {
            var unique = source.Lines.DistinctBy(line => line.Id).Where(line => catalog.Entries.ContainsKey(line.TextId))
                .GroupBy(line => catalog.Entries[line.TextId].Original, StringComparer.Ordinal).ToList();
            if (unique.Count <= TargetRows) continue;
            var chunks = unique.Chunk(TargetRows).Select(chunk => chunk.ToList()).ToList();
            if (chunks[^1].Count < MinimumRows)
            {
                var tail = chunks[^2].Concat(chunks[^1]).ToList();
                chunks.RemoveRange(chunks.Count - 2, 2);
                int half = (tail.Count + 1) / 2;
                chunks.Add(tail.Take(half).ToList());
                chunks.Add(tail.Skip(half).ToList());
            }
            int position = catalog.Groups.IndexOf(source), number = 0;
            catalog.Groups.Remove(source);
            foreach (var chunk in chunks)
            {
                string title = source.Title + "." + (++number).ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
                var group = catalog.Group(source.Category, source.Key + "/part/" + number, title);
                group.ExportPartition = "CN/" + title;
                group.OrderBasis = "User-authorized reference-text split: at most 300 exact Chinese originals. All occurrences and aliases retained.";
                group.Context = source.Context.ToList();
                group.Edges = source.Edges.ToList();
                group.Lines = chunk.SelectMany(lines => lines).ToList();
                catalog.Groups.Remove(group);
                catalog.Groups.Insert(position++, group);
            }
        }
    }

    private static void AddPackage(TextCatalog catalog, string category, int number, List<TextGroup> sources)
    {
        string title = category + " — " + number.ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
        var group = catalog.Group(category, "cn/" + category + "/" + number, title);
        group.ExportPartition = "CN/" + title;
        group.OrderBasis = "Whole scenes only; no scene is split across packages. Chinese source and all repeated dialogue lines retained.";
        foreach (var source in sources)
        {
            group.Context.AddRange(source.Context);
            group.Context.Add(new ContextEvidence("source-section", source.Title, "", source.Key));
            group.Lines.AddRange(source.Lines);
            group.Edges.AddRange(source.Edges);
        }
        group.Context = group.Context.Distinct().ToList();
    }
}
