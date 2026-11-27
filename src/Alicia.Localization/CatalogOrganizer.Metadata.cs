namespace Alicia.Localization;

public static partial class CatalogOrganizer
{
    private static void ConsolidateMetadata(TextCatalog catalog)
    {
        var buckets = new Dictionary<(string Category, string Title), List<TextGroup>>();
        var untouched = new List<TextGroup>();
        foreach (var group in catalog.Groups)
        {
            string? title = group.Category switch
            {
                "Архив и документы" => ArchiveTopic(group),
                "Субтитры и катсцены" => "Все субтитры и катсцены",
                "Реплики вне диалогов" => AmbientTopic(group),
                "Сюжет" => StoryPackageTopic(group, catalog),
                "Интерфейс" when group.Lines.Count < 5 => "Общий интерфейс",
                "Интерфейс" when group.Title == "Общий интерфейс" => "Общий интерфейс",
                "Локации" when group.Lines.Count < 5 => "Локации, области и подземелья",
                "Локации" when group.Title == "Локации, области и подземелья" => "Локации, области и подземелья",
                _ => null
            };
            if (title == null) { untouched.Add(group); continue; }
            var key = (group.Category, title);
            if (!buckets.TryGetValue(key, out var groups)) buckets[key] = groups = [];
            groups.Add(group);
        }
        catalog.Groups = untouched;
        foreach (var (destination, sources) in buckets)
        {
            if (sources.Count == 1 && sources[0].Title == destination.Title)
            {
                catalog.Groups.Add(sources[0]);
                continue;
            }
            var combined = catalog.Group(destination.Category, "topic/" + destination.Title, destination.Title);
            combined.ExportPartition = destination.Category + "/" + destination.Title;
            combined.OrderBasis = "Related reference material grouped by topic. Source records and their internal order are retained.";
            if (destination.Category is "Сюжет" or "Реплики вне диалогов" or "Субтитры и катсцены")
            {
                combined.OrderBasis = "Conversations stay contiguous. Grouping uses scene references or filename families; chronology between conversations is not established.";
                combined.Context.Add(new ContextEvidence("organization-rule", destination.Title, "", "", "navigation grouping; see individual conversation evidence"));
            }
            foreach (var source in sources.OrderBy(g => g.Title, NaturalOrder.Instance))
            {
                combined.Context.AddRange(source.Context);
                combined.Context.Add(new ContextEvidence("source-collection", source.Title, "", source.Key));
                foreach (var line in source.Lines)
                {
                    combined.Lines.Add(new TextOccurrence
                    {
                        Id = line.Id, TextId = line.TextId, Role = line.Role, Speaker = line.Speaker, Node = line.Node,
                        Source = line.Source, Details = line.Details, Order = combined.Lines.Count + 1,
                        SectionKey = line.SectionKey.Length > 0 ? line.SectionKey : source.Key,
                        SectionTitle = line.SectionTitle.Length > 0 ? line.SectionTitle : source.Title,
                        ContextLabel = line.ContextLabel.Length > 0 ? line.ContextLabel : source.Title,
                        Aliases = line.Aliases.ToList()
                    });
                }
                combined.Edges.AddRange(source.Edges);
            }
            combined.Context = combined.Context.Distinct().ToList();
        }
        catalog.Groups = catalog.Groups.OrderBy(g => g.Category, StringComparer.Ordinal)
            .ThenBy(g => g.Title, NaturalOrder.Instance).ToList();
    }

    private static string ArchiveTopic(TextGroup group)
    {
        if (group.Key.StartsWith("collection/book", StringComparison.Ordinal)) return "Книги и журналы";
        if (group.Key.StartsWith("collection/doc_", StringComparison.Ordinal)) return "Документы";
        if (group.Key.StartsWith("collection/message", StringComparison.Ordinal)) return "Записки и сообщения";
        if (group.Key.StartsWith("collection/collection_", StringComparison.Ordinal)) return "Коллекционные записи";
        if (group.Key == "collection/media") return "Мультимедиа";
        // Display names are intentional here: older catalogs had two different technical keys
        // for the same collection index, which should appear as one translation section.
        return group.Title switch
        {
            "Каталог коллекций" => "Каталог коллекций",
            "Коллекционные записи" => "Коллекционные записи",
            "Документы" => "Документы",
            "Мультимедиа" => "Мультимедиа",
            "Справочник" => "Справочник",
            "Книги и журналы" => "Книги и журналы",
            "Записки и сообщения" => "Записки и сообщения",
            _ => "Другие материалы архива"
        };
    }

    private static string AmbientTopic(TextGroup group)
    {
        if (group.Key.StartsWith("RadioTable/", StringComparison.Ordinal) || group.Title.Contains("радиопереговоры", StringComparison.OrdinalIgnoreCase))
            return "Все радиопереговоры";
        if (group.Key.StartsWith("EnvTalkTable/", StringComparison.Ordinal) || group.Title.Contains("разговоры окружения", StringComparison.OrdinalIgnoreCase))
            return "Все разговоры окружения";
        return "Прочие реплики вне диалогов";
    }

    private static string? UnlinkedStoryTopic(TextGroup group)
    {
        if (group.Context.Any(c => c.Kind == "mission")) return null;
        string dialog = group.Lines.Select(l => l.SectionKey).FirstOrDefault(k => k.StartsWith("dlg_", StringComparison.Ordinal)) ?? "";
        if (dialog.Length == 0) return null;
        var scenes = group.Context.Where(c => c.Kind == "scene").Select(c => c.Value).Distinct(StringComparer.Ordinal).ToList();
        if (scenes.Count == 1) return "Диалоги локации " + scenes[0];
        if (scenes.Count > 1) return "Общие диалоги нескольких локаций";
        var chapter = group.Context.FirstOrDefault(c => c.Kind == "chapter-hint");
        if (chapter != null)
        {
            if (group.Lines.Count < 25)
            {
                var chapterEpisode = System.Text.RegularExpressions.Regex.Match(chapter.Value, "^e[0-9]+");
                return "Короткие диалоги " + (chapterEpisode.Success ? chapterEpisode.Value : "без эпизода") + " — группировка по имени";
            }
            return "Диалоги " + chapter.Value + " — группировка по имени";
        }
        var location = System.Text.RegularExpressions.Regex.Match(dialog, "(?:^|_)(lv[0-9]+)(?:_|$)");
        if (location.Success) return "Диалоги " + location.Groups[1].Value + " — группировка по имени";
        var episode = System.Text.RegularExpressions.Regex.Match(dialog, "^dlg_(ep[0-9]+)");
        if (episode.Success) return "Диалоги " + episode.Groups[1].Value + " — группировка по имени";
        if (dialog.Contains("test", StringComparison.OrdinalIgnoreCase)) return "Тестовые диалоги";
        return "Разговоры без установленной привязки";
    }
}
