namespace Alicia.Localization;

/// <summary>Explicit review completion without adding a replacement to the game dictionary.</summary>
public static class TranslationCompletion
{
    public static int SetNotRequired(LocalizationWorkspace workspace, IEnumerable<string> selectedIds, bool value)
    {
        var catalog = workspace.Catalog ?? throw new InvalidOperationException("Каталог ещё не загружен.");
        var originals = selectedIds.Where(catalog.Entries.ContainsKey)
            .Select(id => catalog.Entries[id].Original).ToHashSet(StringComparer.Ordinal);
        var updates = new Dictionary<string, TranslationRecord>(StringComparer.Ordinal);
        foreach (var entry in catalog.Entries.Values.Where(entry => originals.Contains(entry.Original)))
        {
            workspace.Translations.TryGetValue(entry.Id, out var previous);
            string marker = value ? CatalogJson.Hash(entry.Original) : "";
            if ((previous?.NotRequiredHash ?? "") == marker) continue;
            // Keep an existing translation intact so removing the mark restores its state.
            updates[entry.Id] = new TranslationRecord
            {
                TextId = entry.Id,
                OriginalHash = previous?.OriginalHash ?? CatalogJson.Hash(entry.Original),
                Text = previous?.Text ?? "",
                SourceFile = previous?.SourceFile ?? "UI: не требует перевода",
                ImportedAt = previous?.ImportedAt ?? DateTimeOffset.UtcNow,
                NotRequiredHash = marker
            };
        }
        if (updates.Count > 0) workspace.SaveTranslations(updates);
        return updates.Count;
    }
}
