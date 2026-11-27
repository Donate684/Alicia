using System.Text.RegularExpressions;

namespace Alicia.Localization;

internal static partial class AssSectionHeaders
{
    public static Dictionary<string, (string Key, string Title)> ForRows(
        IReadOnlyList<TextGroup> groups, IReadOnlyList<CatalogDisplayRow> rows)
    {
        // Dictionaries are sorted alphabetically, not grouped by source NPC record.
        if (groups.All(group => group.Category == "NPC и противники")) return [];
        var owners = groups.SelectMany(group => group.Lines.Select(line => (line.Id, Group: group)))
            .GroupBy(pair => pair.Id, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Group, StringComparer.Ordinal);
        var sections = new Dictionary<string, (string Key, string Title)>(StringComparer.Ordinal);
        bool hasSharedContexts = false;
        foreach (var row in rows)
        {
            var line = row.Occurrence;
            var owner = owners[line.Id];
            string key = line.SectionKey.Length > 0 ? line.SectionKey : owner.Id;
            string title = line.ContextLabel.Length > 0 ? line.ContextLabel : line.SectionTitle.Length > 0 ? line.SectionTitle : owner.Title;
            string sectionTitle = line.SectionTitle;
            if (sectionTitle.Length > 0 && sectionTitle != title) title += " · " + sectionTitle;
            if (line.SectionKey.Length > 0 && !title.Contains(line.SectionKey, StringComparison.Ordinal)) title += " [" + line.SectionKey + "]";
            if (line.SectionKey.StartsWith("SubtitleTable/", StringComparison.Ordinal))
            {
                // SubtitleTable stores one record per phrase. Its numeric suffix is not a new conversation.
                string sourceName = line.SectionKey["SubtitleTable/".Length..];
                string family = SubtitlePhraseSuffix().Replace(sourceName, "");
                key = "SubtitleTable/" + family;
                title = "Субтитры · " + family;
            }
            if (row.Occurrences.Select(occurrence => occurrence.SectionKey.Length > 0 ? occurrence.SectionKey : owners[occurrence.Id].Id)
                .Distinct(StringComparer.Ordinal).Skip(1).Any())
            {
                // One shared instruction must not produce a page of repeated quest headings.
                key = "shared/" + owner.Category;
                title = "Общие строки · " + owner.Category;
                hasSharedContexts = true;
            }
            title = title.Replace('\r', ' ').Replace('\n', ' ').Replace('\\', '/').Replace('{', '(').Replace('}', ')');
            sections[line.Id] = (key, "════ " + title + " ════");
        }
        // Add headings only when a file actually joins multiple records/conversations.
        return hasSharedContexts || sections.Values.Select(section => section.Key).Distinct(StringComparer.Ordinal).Skip(1).Any() ? sections : [];
    }

    [GeneratedRegex("_?[0-9]+(?:-[0-9]+)?$", RegexOptions.CultureInvariant)]
    private static partial Regex SubtitlePhraseSuffix();
}
