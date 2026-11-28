using System.Globalization;

namespace Alicia.Localization;

public sealed record TranslationReviewCopy(string Text, int Lines, IReadOnlyList<CatalogDisplayRow> Rows);

public static partial class ChineseTxtExchange
{
    /// <summary>Plain numbered Chinese/Russian pairs, without prompts, labels or generated translations.</summary>
    public static TranslationReviewCopy CopyForReview(LocalizationWorkspace workspace, IEnumerable<CatalogDisplayRow> selection)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не загружен.");
        var translations = workspace.Translations.Values
            .Where(record => catalog.Entries.TryGetValue(record.TextId, out var entry) &&
                !record.IsNotRequired(entry) && !string.IsNullOrWhiteSpace(record.Text))
            .GroupBy(record => catalog.Entries[record.TextId].Original, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(record => record.Text).Distinct(StringComparer.Ordinal).ToList(), StringComparer.Ordinal);
        var rows = selection.Where(row => translations.ContainsKey(catalog.Entries[row.Occurrence.TextId].Original)).ToList();
        if (rows.Count == 0) return new("", 0, rows);
        // Use the same identity allocation and duplicate policy as ordinary source copying.
        string originals = CopyRows(workspace, rows);
        var mapping = Load(workspace);
        var output = new List<string>();
        int count = 0;
        foreach (string line in originals.Split(Environment.NewLine))
        {
            var match = NumberedLine().Match(line);
            if (!match.Success) continue;
            int number = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            var source = mapping.Lines[number];
            string prefix = "#" + number.ToString(CultureInfo.InvariantCulture) + " ";
            if (count++ > 0) output.Add("");
            output.Add(prefix + Escape(source.Original));
            foreach (string russian in translations[source.Original]) output.Add(prefix + Escape(russian));
        }
        return new(string.Join(Environment.NewLine, output), count, rows);
    }
}
