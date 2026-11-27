using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

/// <summary>Translation units organized by subject while retaining each source record and its order.</summary>
public static partial class CatalogOrganizer
{
    public const int Version = 7;
    private sealed record Section(TextGroup Source, List<TextOccurrence> Lines, string Category, string Key, string Title);

    public static void Organize(TextCatalog catalog)
    {
        if (catalog.GroupingVersion >= Version) return;
        if (catalog.GroupingVersion == 6)
        {
            ConsolidateSmallTopics(catalog);
            catalog.GroupingVersion = Version;
            return;
        }
        if (catalog.GroupingVersion is >= 1 and <= 5)
        {
            ConsolidateMetadata(catalog);
            ConsolidateSmallTopics(catalog);
            catalog.GroupingVersion = Version;
            return;
        }
        CatalogScanner.ConsolidateNpcDictionary(catalog);
        var buckets = new Dictionary<(string Category, string Key, string Title), List<Section>>();
        foreach (var source in catalog.Groups)
        {
            if (source.Category == "Интерфейс" && source.Key == "TextTable")
            {
                foreach (var section in source.Lines.GroupBy(l => InterfaceTopic(l.TextId)))
                    Add(new Section(source, section.ToList(), "Интерфейс", "ui/" + section.Key, section.Key));
            }
            else
            {
                var destination = Destination(source);
                Add(new Section(source, source.Lines, destination.Category, destination.Key, destination.Title));
            }
        }
        catalog.Groups = [];
        foreach (var (destination, sections) in buckets)
        {
            var group = catalog.Group(destination.Category, destination.Key, destination.Title);
            group.ExportPartition = destination.Category == "Сюжет" ? destination.Key : destination.Category + "/" + destination.Title;
            group.OrderBasis = "Source records kept together; narrative order uses quest order where available. Graph branches remain alternatives.";
            var duplicates = new Dictionary<string, List<TextOccurrence>>(StringComparer.Ordinal);
            foreach (var section in sections.OrderBy(s => QuestOrder(s.Source)).ThenBy(s => s.Source.Title, NaturalOrder.Instance))
            {
                var source = section.Source;
                group.Context.AddRange(source.Context);
                group.Context.Add(new ContextEvidence("source-section", source.Title, "", source.Key));
                // Only identical complete records are folded, never isolated lines in different conversations.
                string signature = JsonSerializer.Serialize(section.Lines.Select(l => new
                {
                    l.Role, l.Speaker, Text = catalog.Text(l.TextId)
                }));
                bool fold = source.Category is not "Сюжетные диалоги" and not "Задания" and not "Реплики вне диалогов" and not "Субтитры и катсцены";
                if (fold && duplicates.TryGetValue(signature, out var previous))
                {
                    for (int i = 0; i < section.Lines.Count; i++)
                        previous[i].Aliases = previous[i].Aliases.Concat(section.Lines[i].Aliases).Append(section.Lines[i].TextId)
                            .Where(id => id != previous[i].TextId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
                    continue;
                }
                var copied = new List<TextOccurrence>();
                foreach (var line in section.Lines)
                {
                    string node = source.Edges.Count > 0 ? source.Key + ":" + line.Node : line.Node;
                    var copy = new TextOccurrence
                    {
                        Id = line.Id, TextId = line.TextId, Role = line.Role, Speaker = line.Speaker, Node = node,
                        Source = line.Source, Details = line.Details, Order = group.Lines.Count + 1,
                        SectionKey = source.Key, SectionTitle = source.Title, ContextLabel = source.Title, Aliases = line.Aliases.ToList()
                    };
                    group.Lines.Add(copy);
                    copied.Add(copy);
                }
                if (fold) duplicates[signature] = copied;
                foreach (var edge in source.Edges)
                    group.Edges.Add(new DialogEdge(source.Key + ":" + edge.Source, source.Key + ":" + edge.Target, edge.Data));
            }
            group.Context = group.Context.Distinct().ToList();
            if (group.Category == "NPC и противники") group.OrderBasis = "Alphabetical by source text; dictionary";
        }
        ConsolidateMetadata(catalog);
        ConsolidateSmallTopics(catalog);
        catalog.GroupingVersion = Version;

        void Add(Section section)
        {
            var key = (section.Category, section.Key, section.Title);
            if (!buckets.TryGetValue(key, out var list)) buckets[key] = list = [];
            list.Add(section);
        }
    }

    private static (string Category, string Key, string Title) Destination(TextGroup group)
    {
        string table = group.Key.Split('/')[0];
        switch (group.Category)
        {
            case "NPC и противники":
            case "Персонажи и профили": return (group.Category, group.Key, group.Title);
            case "Почта": return ("Почта", "mail", "Вся почта");
            case "Сюжетные диалоги":
            case "Задания":
                string partition = AssExchange.Partition(group);
                bool linked = group.Context.Any(c => c.Kind == "mission");
                string chapter = group.Context.FirstOrDefault(c => c.Kind == "chapter-hint")?.Value ?? group.Key;
                string mission = string.Join(", ", group.Context.Where(c => c.Kind == "mission").Select(c => c.Value).Distinct());
                string scene = string.Join(", ", group.Context.Where(c => c.Kind == "scene").Select(c => c.Value).Distinct());
                // Unlinked talks are grouped by chapter hints, explicitly labelled as such.
                return ("Сюжет", partition, (linked ? mission : chapter + " — связь по имени") + (scene.Length > 0 ? " / " + scene : " / локация не установлена"));
            case "Предметы и навыки":
                string subject = table switch { "Weapon" => "Оружие", "Equip" => "Экипировка", "Item" => "Предметы и материалы", _ => "Навыки и эффекты" };
                return (group.Category, subject, subject);
            case "Локации": return ("Локации", table.Contains("MapMark", StringComparison.Ordinal) ? "map-marks" : "places",
                table.Contains("MapMark", StringComparison.Ordinal) ? "Метки карты" : "Локации, области и подземелья");
            case "Архив и документы":
                string collection = group.Context.FirstOrDefault(c => c.Kind == "record" && c.Value.StartsWith("firstLvId=", StringComparison.Ordinal))?.Value[10..] ?? "";
                if (collection.Length > 0) return (group.Category, "collection/" + collection, "Сборник: " + collection);
                string archive = table switch
                {
                    "Wiki" => "Справочник", "PrtsAllItem" => "Каталог коллекций", "PrtsFirstLv" => "Разделы архива",
                    "PrtsDocument" => "Документы", "PrtsRecord" => "Коллекционные записи", "PrtsMultimedia" => "Мультимедиа",
                    _ => "Тексты архива"
                };
                return (group.Category, archive, archive);
            case "Реплики вне диалогов":
                var chapterMatch = Chapter().Match(group.Key);
                string topic = chapterMatch.Success ? chapterMatch.Value : "Прочее — сюжетная связь не установлена";
                return (group.Category, table + "/" + topic, (table == "RadioTable" ? "Радиопереговоры: " : "Разговоры окружения: ") + topic);
            case "Субтитры и катсцены":
                string movie = Chapter().Match(group.Key) is { Success: true } match ? match.Value : "Прочие катсцены";
                return (group.Category, movie, movie);
            case "Интерфейс":
                string label = table switch
                {
                    "ErrorCodeTable" => "Ошибки и уведомления", "GameSetting" => "Настройки", "GameSystem" => "Игровые системы",
                    "LoadingTipsTable" => "Подсказки загрузки", "InstructionBook" => "Обучение и инструкции", _ => "Общий интерфейс"
                };
                return (group.Category, "ui/" + label, label);
            case "Другие таблицы": return OtherTable(table);
            case "Без установленного контекста": return (group.Category, "unclassified", "Строки без установленного контекста");
            case "Литералы — требуют проверки":
                string area = group.Key.Contains("luascripts", StringComparison.Ordinal) ? "Lua — проверка литералов" : "JSON — проверка литералов";
                return (group.Category, area, area);
            default: return (group.Category, group.Key, group.Title);
        }
    }

    private static (string Category, string Key, string Title) OtherTable(string table) => table switch
    {
        "FactoryTable" => ("Фабрика", "buildings", "Постройки и производство"),
        "FactorySTTree" => ("Фабрика", "research", "Исследования"),
        "Bloc" => ("Заказы", "orders", "Все заказы"),
        "PrtsAllItem" or "PrtsCategory" => ("Архив и документы", "catalog", "Каталог коллекций"),
        "MapMarkTempTable" or "MapMarkTypeTable" or "MapMarkCategoryTable" => ("Локации", "map-marks", "Метки карты"),
        "SceneCollectableItemTable" => ("Локации", "collectables", "Сбор ресурсов и объектов"),
        "DungeonSeriesTable" => ("Локации", "dungeon-series", "Серии подземелий"),
        "AttributeShowConfigTable" => ("Интерфейс", "attributes", "Характеристики"),
        "ContractTable" or "ContractTypeTable" => ("Контракты", "contracts", "Все контракты"),
        "ConditionTable" => ("Интерфейс", "conditions", "Условия и требования"),
        "Doodad" => ("Предметы и навыки", "interactives", "Интерактивные объекты"),
        _ => ("Другие таблицы", table, table)
    };

    private static int QuestOrder(TextGroup group) => int.TryParse(group.Context.FirstOrDefault(c => c.Kind == "quest-order")?.Value,
        NumberStyles.Integer, CultureInfo.InvariantCulture, out int order) ? order : int.MaxValue;

    private static string InterfaceTopic(string key)
    {
        if (Regex.IsMatch(key, "FAC|FACTORY|QUICKBAR|CRAFT", RegexOptions.IgnoreCase)) return "Фабрика и крафт";
        if (Regex.IsMatch(key, "BAG|ITEM|DEPOT|INVENTORY", RegexOptions.IgnoreCase)) return "Инвентарь и склад";
        if (Regex.IsMatch(key, "CHAR|SQUAD|TEAM|OPERATOR", RegexOptions.IgnoreCase)) return "Персонажи и отряд";
        if (Regex.IsMatch(key, "EQUIP|WEAPON", RegexOptions.IgnoreCase)) return "Оружие и экипировка";
        if (Regex.IsMatch(key, "MISSION|QUEST|GUIDE", RegexOptions.IgnoreCase)) return "Задания и обучение";
        if (Regex.IsMatch(key, "MAP|SCENE|DUNGEON", RegexOptions.IgnoreCase)) return "Карта и локации";
        if (Regex.IsMatch(key, "SKILL|BUFF|BATTLE|COMBAT|ATTRIBUTE", RegexOptions.IgnoreCase)) return "Бой и характеристики";
        if (Regex.IsMatch(key, "SHOP|GACHA|RECRUIT|PAY", RegexOptions.IgnoreCase)) return "Магазин и найм";
        if (Regex.IsMatch(key, "MAIL", RegexOptions.IgnoreCase)) return "Почта";
        if (Regex.IsMatch(key, "LOGIN|ACCOUNT|SERVER|NETWORK", RegexOptions.IgnoreCase)) return "Вход и подключение";
        if (Regex.IsMatch(key, "SETTING|AUDIO|GRAPHIC|LANGUAGE", RegexOptions.IgnoreCase)) return "Настройки";
        return "Общий интерфейс";
    }

    [GeneratedRegex("e[0-9]+m[0-9]+")]
    private static partial Regex Chapter();
}
