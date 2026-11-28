using System;
using System.Collections.Generic;
using System.Linq;
using Alicia.Localization;

namespace Alicia.App.ViewModels;

public sealed record LocalizationGroupViewModel(TextGroup Group, int RowCount, TranslationCoverage Coverage)
{
    public string Id => Group.Id;
    public string Title => Group.Title;
    public string Category => Group.Category;
    public double Percentage => Coverage.Percentage;
    public string ProgressText => $"{Coverage.Percentage:0.#}%";
    public string Summary => $"{RowCount:N0} строк · {Coverage.Ready:N0}/{Coverage.Total:N0} ID";
}

public sealed class LocalizationLineViewModel
{
    public CatalogDisplayRow Row { get; }
    public TextOccurrence Occurrence => Row.Occurrence;
    public TextEntry Entry { get; }
    public IReadOnlyList<TextEntry> Entries { get; }
    public TranslationCoverage Coverage { get; }
    public int Order { get; }
    public string Section => Occurrence.ContextLabel.Length > 0 && Occurrence.ContextLabel != Occurrence.SectionTitle
        ? Occurrence.ContextLabel + " · " + Occurrence.SectionTitle : Occurrence.SectionTitle;
    public string Speaker => ChineseTxtExchange.DisplaySpeaker(Occurrence.Speaker);
    public string Role => Occurrence.Role;
    public string Original => string.Join("\n", Entries.Select(entry => entry.SourceLanguage == "CN" ? entry.Original : entry.ChineseOriginal)
        .Where(text => !string.IsNullOrWhiteSpace(text)).Distinct(StringComparer.Ordinal)) is { Length: > 0 } chinese ? chinese : "【中文缺失】";
    public string Translation { get; }
    public string SearchText { get; }
    public bool HasConflicts { get; }
    public bool NotRequired { get; }
    public bool NeedsTranslation => Coverage.Pending > 0 || HasConflicts;
    public int TargetCount => Row.TargetIds.Count;
    public string ContextLabel => Row.Occurrences.Count > 1 ? $"{Row.Occurrences.Count} использований · {Section}" :
        Speaker.Length > 0 ? Speaker + " · " + Section : Section;
    public string Status => NotRequired ? "Не требует перевода" : HasConflicts ? "Разные переводы" : Coverage.Stale > 0 ? "Нужна проверка" :
        Coverage.Ready == Coverage.Total ? "Переведено" : Coverage.Ready > 0 ? $"Частично {Coverage.Ready}/{Coverage.Total}" : "Не переведено";

    public LocalizationLineViewModel(CatalogDisplayRow row, TextCatalog catalog,
        IReadOnlyDictionary<string, TranslationRecord> translations, int order)
    {
        Row = row;
        Order = order;
        Entry = catalog.Entries[row.Occurrence.TextId];
        Entries = row.TargetIds.Select(id => catalog.Entries[id]).ToList();
        Coverage = TranslationCoverage.Measure(catalog, translations, row.TargetIds);
        NotRequired = Entries.All(entry => translations.GetValueOrDefault(entry.Id)?.IsNotRequired(entry) == true);
        var variants = row.TargetIds.Select(id => translations.GetValueOrDefault(id)?.Text ?? "")
            .Where(text => !string.IsNullOrWhiteSpace(text)).Distinct(StringComparer.Ordinal).ToList();
        HasConflicts = !NotRequired && variants.Count > 1;
        Translation = HasConflicts ? string.Join(" / ", variants) : variants.FirstOrDefault() ?? "";
        SearchText = string.Join(" ", new[] { Original, Entry.Original, Translation, Section, Speaker, Role }.Concat(Row.TargetIds)
            .Concat(Row.Occurrences.SelectMany(o => new[] { o.SectionKey, o.SectionTitle, o.ContextLabel, o.Speaker, o.Node, o.Source })));
    }

    public bool Matches(string search) => SearchText.Contains(search, StringComparison.OrdinalIgnoreCase);
}
