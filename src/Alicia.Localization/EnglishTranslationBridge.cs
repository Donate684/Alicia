namespace Alicia.Localization;

public sealed record EnglishBridgeResult(ClientTranslationSnapshot Snapshot, int MissingEnglish, int UnsafeFormatting, int AmbiguousTexts);

/// <summary>Build an English-client dictionary from reviewed Chinese translations via exact game IDs.</summary>
public static class EnglishTranslationBridge
{
    public static EnglishBridgeResult Build(LocalizationWorkspace workspace)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.");
        if (catalog.SourceLanguage != "CN") throw new InvalidOperationException("Нужен китайский каталог переводчика.");
        string root = catalog.Root;
        var candidates = new[]
        {
            Path.Combine(root, "extracted", "TableCfg_Json", "I18nTextTable_EN.json"),
            Path.Combine(root, "Alicia", "assets", "tables", "I18nTextTable_EN.json"),
            Path.Combine(root, "assets", "tables", "I18nTextTable_EN.json")
        };
        string table = candidates.FirstOrDefault(File.Exists) ?? throw new FileNotFoundException("Не найдена исходная таблица I18nTextTable_EN.json.");
        var english = CatalogJson.Read<Dictionary<string, string>>(table);
        var ready = workspace.BuildReadyDictionary();
        var snapshot = new ClientTranslationSnapshot();
        int missing = 0, formatting = 0, ambiguous = 0;
        foreach (var group in catalog.Entries.Values.GroupBy(entry => entry.Original, StringComparer.Ordinal))
        {
            var variants = group.Where(entry => ready.ContainsKey(entry.Id)).Select(entry => ready[entry.Id]).Distinct(StringComparer.Ordinal).ToList();
            foreach (var entry in group)
            {
                if (workspace.Translations.TryGetValue(entry.Id, out var record) && record.IsNotRequired(entry)) continue;
                string? translated = ready.GetValueOrDefault(entry.Id) ?? (variants.Count == 1 ? variants[0] : null);
                if (translated == null) continue;
                if (!english.TryGetValue(entry.Id, out string? source) || source.Length == 0) { missing++; continue; }
                if (!Tokens(source).SequenceEqual(Tokens(translated))) { formatting++; continue; }
                if (source != translated) snapshot.ById[entry.Id] = translated;
            }
        }
        foreach (var group in english.GroupBy(pair => pair.Value, StringComparer.Ordinal))
        {
            var values = group.Select(pair => snapshot.ById.GetValueOrDefault(pair.Key)).Distinct(StringComparer.Ordinal).ToList();
            // Ambiguous and partially covered English duplicates use their exact IDs only.
            if (values.Count == 1 && values[0] is { } translated && group.Key != translated)
                snapshot.ByText[group.Key] = translated;
            else if (values.Any(value => value != null)) ambiguous++;
        }
        return new(snapshot, missing, formatting, ambiguous);
    }

    private static IEnumerable<string> Tokens(string text) => AssExchange.Encode("", text, "").Protected.Values.Order(StringComparer.Ordinal);
}
