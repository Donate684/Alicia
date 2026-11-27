using System.Text.RegularExpressions;

namespace Alicia.Localization;

public static partial class CatalogOrganizer
{
    // Combine small related translation units, keeping complete records and conversations.
    // Existing large packages (including the translated NPC, movie and prologue files)
    // retain their partition names and their editor import mappings.
    private static void ConsolidateSmallTopics(TextCatalog catalog)
    {
        var candidates = catalog.Groups.Select(group => (Group: group, Topic: SmallTopic(group, catalog)))
            .Where(item => item.Topic != null)
            .GroupBy(item => (item.Group.Category, Topic: item.Topic!)).ToList();
        foreach (var family in candidates)
        {
            var sources = family.Select(item => item.Group).OrderBy(group => group.Title, NaturalOrder.Instance).ToList();
            if (sources.Count < 2) continue;
            // Keep packages comfortable to edit without splitting any individual source group.
            var batches = new List<List<TextGroup>>();
            var batch = new List<TextGroup>();
            int count = 0;
            foreach (var source in sources)
            {
                int rows = CatalogPresentation.Rows(catalog, source).Count;
                if (count + rows > 320 && batch.Count > 0)
                {
                    batches.Add(batch);
                    batch = [];
                    count = 0;
                }
                batch.Add(source);
                count += rows;
            }
            if (batch.Count > 0) batches.Add(batch);
            for (int i = 0; i < batches.Count; i++)
            {
                if (batches[i].Count < 2) continue;
                string title = family.Key.Topic + (batches.Count > 1 ? $" — часть {i + 1}" : "");
                MergeSmallGroups(catalog, batches[i], family.Key.Category, title);
            }
        }
        catalog.Groups = catalog.Groups.OrderBy(group => group.Category, StringComparer.Ordinal)
            .ThenBy(group => group.Title, NaturalOrder.Instance).ToList();
    }

    private static string? SmallTopic(TextGroup group, TextCatalog catalog)
    {
        if (CatalogPresentation.Rows(catalog, group).Count > 120) return null;
        if (group.Category == "Персонажи и профили") return "Профили операторов";
        if (group.Category == "Архив и документы")
            return group.Title switch
            {
                "Документы" or "Книги и журналы" or "Записки и сообщения" => "Документы, книги и записки",
                "Коллекционные записи" or "Мультимедиа" or "Другие материалы архива" => "Коллекционные и прочие материалы",
                _ => null
            };
        if (group.Category == "Интерфейс")
            return group.Title switch
            {
                "Бой и характеристики" or "Характеристики" or "Условия и требования" => "Бой, характеристики и требования",
                "Настройки" or "Игровые системы" or "Подсказки загрузки" or "Обучение и инструкции" => "Настройки, системы и подсказки",
                _ => null
            };
        if (group.Category == "Локации" && group.Title is "Метки карты" or "Серии подземелий")
            return "Метки карты и подземелья";
        if (group.Category != "Сюжет") return null;
        // Mission-linked and filename-only evidence stay in separate families.
        if (group.Title.StartsWith("Основной сюжет ", StringComparison.Ordinal))
        {
            var missions = NormalizedMissions(group);
            if (missions.Count == 1) return "Основной сюжет " + missions[0][4..] + " / все локации";
        }
        if (group.Title.StartsWith("Диалоги ", StringComparison.Ordinal) &&
            group.Title.EndsWith(" — группировка по имени", StringComparison.Ordinal))
        {
            var episode = Regex.Match(group.Title, @"^Диалоги (e\d+)m\d+ —");
            if (episode.Success) return "Короткие диалоги " + episode.Groups[1].Value + " — связь по имени";
        }
        return null;
    }

    private static void MergeSmallGroups(TextCatalog catalog, List<TextGroup> sources, string category, string title)
    {
        foreach (var source in sources) catalog.Groups.Remove(source);
        var combined = catalog.Group(category, "small-topic/" + title, title);
        combined.ExportPartition = category + "/" + title;
        combined.OrderBasis = "Related small packages; complete source records and conversation order retained. Filename evidence is not chronology.";
        foreach (var source in sources)
        {
            combined.Context.AddRange(source.Context);
            combined.Context.Add(new ContextEvidence("source-collection", source.Title, "", source.Key));
            foreach (var line in source.Lines)
            {
                // Preserve IDs, aliases, graph nodes and all original context for import/export.
                combined.Lines.Add(new TextOccurrence
                {
                    Id = line.Id, TextId = line.TextId, Role = line.Role, Speaker = line.Speaker,
                    Node = line.Node, Source = line.Source, Details = line.Details,
                    Order = combined.Lines.Count + 1, Aliases = line.Aliases.ToList(),
                    SectionKey = line.SectionKey.Length > 0 ? line.SectionKey : source.Key,
                    SectionTitle = line.SectionTitle.Length > 0 ? line.SectionTitle : source.Title,
                    ContextLabel = line.ContextLabel.Length > 0 ? line.ContextLabel : source.Title
                });
            }
            combined.Edges.AddRange(source.Edges);
        }
        combined.Context = combined.Context.Distinct().ToList();
    }
}
