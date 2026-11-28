using System.Globalization;

namespace Alicia.Localization;

/// <summary>Read-only translation units; the catalog retains every original occurrence and graph node.</summary>
public sealed record CatalogDisplayRow(
    TextOccurrence Occurrence, IReadOnlyList<TextOccurrence> Occurrences, IReadOnlyList<string> TargetIds);

public sealed record TranslationCoverage(int Total, int Ready, int Stale)
{
    public int Pending => Total - Ready;
    public double Percentage => Total == 0 ? 0 : 100.0 * Ready / Total;

    public static TranslationCoverage Measure(TextCatalog catalog, IReadOnlyDictionary<string, TranslationRecord> translations,
        IEnumerable<string>? selection = null)
    {
        int total = 0, ready = 0, stale = 0;
        foreach (string id in (selection ?? catalog.Entries.Keys).Distinct(StringComparer.Ordinal))
        {
            if (!catalog.Entries.TryGetValue(id, out var entry) || entry.Original.Length == 0) continue;
            total++;
            if (!translations.TryGetValue(id, out var translation)) continue;
            if (translation.IsNotRequired(entry)) { ready++; continue; }
            if (translation.NotRequiredHash.Length > 0) { stale++; continue; }
            if (string.IsNullOrWhiteSpace(translation.Text)) continue;
            if (translation.OriginalHash == CatalogJson.Hash(entry.Original)) ready++;
            else stale++;
        }
        return new(total, ready, stale);
    }
}

public static class CatalogPresentation
{
    public static List<CatalogDisplayRow> UniqueRows(TextCatalog catalog, TextGroup group) =>
        Rows(catalog, group).GroupBy(row => group.Category == "Сюжет" ?
                StorySequenceOrganizer.IsDialog(row.Occurrence) && !StorySequenceOrganizer.IsMetadata(row.Occurrence) ? row.Occurrence.Id :
                    row.Occurrence.SectionKey + "|" + catalog.Entries[row.Occurrence.TextId].Original : catalog.Entries[row.Occurrence.TextId].Original, StringComparer.Ordinal)
            .Select(unit => new CatalogDisplayRow(unit.First().Occurrence,
                unit.SelectMany(row => row.Occurrences).DistinctBy(line => line.Id).ToList(),
                unit.SelectMany(row => row.TargetIds).Distinct(StringComparer.Ordinal).ToList())).ToList();

    public static List<CatalogDisplayRow> Rows(TextCatalog catalog, TextGroup group) => Rows(catalog, [group]);

    public static List<CatalogDisplayRow> Rows(TextCatalog catalog, IEnumerable<TextGroup> selection)
    {
        var groups = selection.ToList();
        var lines = groups.SelectMany(group => group.Lines)
            .Where(line => catalog.Entries.TryGetValue(line.TextId, out var entry) && entry.Original.Length > 0);
        if (catalog.SourceLanguage == "CN")
            return lines.DistinctBy(line => line.Id).Select(line => new CatalogDisplayRow(line, new[] { line },
                line.Aliases.Prepend(line.TextId).Distinct(StringComparer.Ordinal).ToList())).ToList();
        if (groups.Count > 0 && groups.All(group => group.Category == "NPC и противники"))
        {
            lines = lines.OrderBy(line => CatalogJson.Clean(catalog.Entries[line.TextId].Original),
                    StringComparer.Create(CultureInfo.GetCultureInfo("en-US"), true))
                .ThenBy(line => line.TextId, StringComparer.Ordinal);
        }
        // Exact source equality only: do not trim, strip markup, normalize case or compare encoded ASS.
        // First occurrence sets the display position; all remaining contexts and IDs stay attached.
        var units = lines.GroupBy(line => catalog.Entries[line.TextId].Original, StringComparer.Ordinal);

        return units.Select(unit =>
        {
            var occurrences = unit.ToList();
            var targets = occurrences.SelectMany(line => line.Aliases.Prepend(line.TextId))
                .Where(catalog.Entries.ContainsKey).Distinct(StringComparer.Ordinal).ToList();
            return new CatalogDisplayRow(occurrences[0], occurrences, targets);
        }).ToList();
    }
}
