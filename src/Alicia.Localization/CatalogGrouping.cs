using System.Text.Json;

namespace Alicia.Localization;

public sealed partial class CatalogScanner
{
    public static void ConsolidateNpcDictionary(TextCatalog catalog)
    {
        var sources = catalog.Groups.Where(g => g.Category == "NPC и противники").ToList();
        if (sources.Count == 0) return;
        catalog.Groups.RemoveAll(g => g.Category == "NPC и противники");
        foreach (bool names in new[] { true, false })
        {
            var entries = sources.SelectMany(g => g.Lines).Where(l =>
                l.Role.Equals("name", StringComparison.OrdinalIgnoreCase) == names)
                .DistinctBy(l => l.TextId)
                .OrderBy(l => CatalogJson.Clean(catalog.Entries[l.TextId].Original), StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("en-US"), true))
                .ThenBy(l => l.TextId, StringComparer.Ordinal).ToList();
            if (entries.Count == 0) continue;
            var group = catalog.Group("NPC и противники", names ? "npc-names" : "npc-details",
                names ? "Названия NPC и противников" : "Подписи, фракции и описания");
            group.OrderBasis = "Alphabetical by source text; shared dictionary, not dialogue chronology";
            group.Context = sources.SelectMany(g => g.Context).Distinct().ToList();
            foreach (var line in entries)
                group.Add(line.TextId, line.Role, "npc-dictionary:" + line.TextId, line.TextId);
        }
    }

    internal static IEnumerable<KeyValuePair<string, JsonElement>> Rows(JsonElement data)
    {
        foreach (var property in data.Properties())
        {
            if (property.Value.ValueKind != JsonValueKind.Object) continue;
            bool isRow = property.Value.Properties().Any(p => p.Value.ValueKind != JsonValueKind.Object ||
                p.Value.Child("id").ValueKind == JsonValueKind.String);
            if (isRow) yield return new(property.Name, property.Value);
            else
                foreach (var child in property.Value.Properties())
                    if (child.Value.ValueKind == JsonValueKind.Object) yield return new(child.Name, child.Value);
        }
    }

    private void BuildTableGroups()
    {
        var references = _catalog.Entries.Values
            .SelectMany(e => e.References.Select(r => (Entry: e, Reference: r)))
            .GroupBy(x => (x.Reference.File, x.Reference.Entity))
            .ToDictionary(g => g.Key, g => g.ToList());
        foreach (var (table, data) in _tables.OrderBy(t => t.Key, StringComparer.Ordinal))
        {
            if (table.StartsWith("I18nTextTable_", StringComparison.Ordinal) || table == "Dialog") continue;
            string file = $"extracted/TableCfg_Json/{table}.json";
            string category = Category(table);
            foreach (var (key, row) in Rows(data))
            {
                if (!references.TryGetValue((file, key), out var found)) continue;
                string name = ResolveName(row);
                string groupKey = category == "Интерфейс" ? table : table + "/" + key;
                var group = _catalog.Group(category, groupKey, category == "Интерфейс" ? table : $"{name} [{key}]");
                foreach (var item in found.OrderBy(x => x.Reference.Order))
                    group.Add(item.Entry.Id, FriendlyRole(item.Reference.JsonPath), file + "#" + item.Reference.JsonPath, key,
                        category == "Персонажи и профили" && item.Reference.JsonPath.Contains("/profileVoice/", StringComparison.Ordinal) ? name : "");
                if (_uses.TryGetValue(key, out var uses))
                    foreach (var use in uses.Distinct())
                        if (!group.Context.Contains(use)) group.Context.Add(use);
                // Retain immediate row information: profile owner, document IDs, unlocks, etc.
                foreach (var p in row.Properties().Where(p => p.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False))
                    group.Context.Add(new ContextEvidence("record", $"{p.Name}={p.Value}", file, "/" + key + "/" + p.Name));
            }
        }
        JoinDocumentBodies();
        BuildMissionGroups();
    }

    private void BuildMissionGroups()
    {
        foreach (var source in _documents.Where(d => Path.GetFileName(d.File) == "missions_catalog.json"))
        {
            foreach (var mission in source.Document.RootElement.Child("Missions").Properties())
            {
                string missionId = mission.Value.TextValue("MissionId");
                string scene = mission.Value.TextValue("SceneId");
                foreach (var quest in mission.Value.Child("Quests").Items())
                {
                    string questId = quest.TextValue("QuestId");
                    var group = _catalog.Group("Задания", questId, $"{missionId} / {questId}");
                    group.Context.Add(new ContextEvidence("mission", missionId, source.File, "/Missions/" + mission.Name));
                    group.Context.Add(new ContextEvidence("quest", questId, source.File, "/Missions/" + mission.Name + "/Quests"));
                    if (quest.Child("OrderIndex").ValueKind == JsonValueKind.Number)
                        group.Context.Add(new ContextEvidence("quest-order", quest.Child("OrderIndex").ToString(), source.File, "/Missions/" + mission.Name + "/Quests"));
                    string questScene = quest.TextValue("MissionAreaLevelId");
                    if (questScene.Length > 0 || scene.Length > 0)
                        group.Context.Add(new ContextEvidence("scene", questScene.Length > 0 ? questScene : scene, source.File, ""));
                    foreach (var text in Strings(quest))
                    {
                        if (_catalog.Resolve(text.Value) != null)
                            group.Add(text.Value, FriendlyRole(text.Path), source.File + "#" + questId + text.Path, questId);
                    }
                }
            }
        }
    }

    internal static IEnumerable<(string Path, string Value)> Strings(JsonElement data, string pointer = "")
    {
        if (data.ValueKind == JsonValueKind.String) yield return (pointer, data.GetString() ?? "");
        else if (data.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in data.Properties())
                foreach (var pair in Strings(property.Value, pointer + "/" + CatalogJson.JsonPath(property.Name))) yield return pair;
        }
        else if (data.ValueKind == JsonValueKind.Array)
        {
            int i = 0;
            foreach (var child in data.Items())
                foreach (var pair in Strings(child, pointer + "/" + i++)) yield return pair;
        }
    }

    private string ResolveName(JsonElement row)
    {
        foreach (string field in new[] { "name", "charName", "title", "displayName", "Name" })
        {
            string id = row.Child(field).TextValue("id");
            if (id.Length > 0 && _catalog.Resolve(id) is { } entry) return CatalogJson.Clean(entry.Original);
        }
        return "Запись";
    }

    private void JoinDocumentBodies()
    {
        if (!_tables.TryGetValue("RichContentTable", out var content)) return;
        var merged = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (table, data) in _tables.Where(t => t.Key.StartsWith("Prts", StringComparison.Ordinal)))
            foreach (var (key, row) in Rows(data))
            {
                string contentId = row.TextValue("contentId");
                if (content.Child(contentId).ValueKind != JsonValueKind.Object) continue;
                var owner = _catalog.Groups.Find(g => g.Key == table + "/" + key) ??
                    _catalog.Group("Архив и документы", table + "/" + key, $"{ResolveName(row)} [{key}]");
                var body = _catalog.Groups.Find(g => g.Key == "RichContentTable/" + contentId);
                if (body == null) continue;
                foreach (var line in body.Lines)
                    owner.Add(line.TextId, line.Role, line.Source, line.Node, line.Speaker, line.Details);
                owner.Context.Add(new ContextEvidence("content-link", contentId, $"extracted/TableCfg_Json/{table}.json", "/" + key + "/contentId"));
                merged.Add(body.Id);
            }
        _catalog.Groups.RemoveAll(g => merged.Contains(g.Id));
    }

    private static string Category(string table) => table switch
    {
        "Character" => "Персонажи и профили",
        "ResponsiveDialog" or "RadioTable" or "EnvTalkTable" => "Реплики вне диалогов",
        "SubtitleTable" => "Субтитры и катсцены",
        "Item" or "Weapon" or "Equip" or "GemSkillModifierTable" or "BuffTable" or "SkillPatchTable" => "Предметы и навыки",
        "SceneTable" or "SceneAreaTable" or "MapMarkInsTable" or "DungeonTable" => "Локации",
        "NpcTable" or "NpcGroupTable" or "Enemy" => "NPC и противники",
        "PrtsDocument" or "PrtsReading" or "PrtsRecord" or "PrtsMultimedia" or "PrtsFirstLv" or "RichContentTable" or "Wiki" => "Архив и документы",
        "TextTable" or "ErrorCodeTable" or "GameSetting" or "LoadingTipsTable" or "InstructionBook" or "GameSystem" => "Интерфейс",
        "Mail" => "Почта",
        _ => "Другие таблицы"
    };

    private static string FriendlyRole(string pointer)
    {
        if (pointer.Contains("/actorName/", StringComparison.Ordinal)) return "Имя говорящего";
        if (pointer.Contains("/dialogText/", StringComparison.Ordinal)) return "Реплика";
        if (pointer.Contains("/optionText/", StringComparison.Ordinal)) return "Вариант ответа";
        return pointer.Split('/').Reverse().FirstOrDefault(s => s is not "id" and not "text" and not "") ?? "Текст";
    }

    private void AddUnclassified()
    {
        var used = _catalog.Groups.SelectMany(g => g.Lines.Select(l => l.TextId)).ToHashSet(StringComparer.Ordinal);
        foreach (var entry in _catalog.Entries.Values.Where(e => !used.Contains(e.Id)).OrderBy(e => e.Id, StringComparer.Ordinal))
        {
            string category = entry.Kind.StartsWith("literal-", StringComparison.Ordinal) ? "Литералы — требуют проверки" : "Без установленного контекста";
            var reference = entry.References.FirstOrDefault();
            string key = reference?.File ?? (entry.SourceLanguage + " / " + entry.Id[..Math.Min(2, entry.Id.Length)]);
            var group = _catalog.Group(category, key, key);
            group.Add(entry.Id, entry.Kind, reference == null ? "I18nTextTable_" + entry.SourceLanguage : reference.File + "#" + reference.JsonPath);
        }
    }

    private void IndexScriptScope(JsonElement graph, string file, string pointer, Dictionary<string, string> inherited)
    {
        var strings = Strings(graph).Select(s => s.Value).Distinct(StringComparer.Ordinal).ToList();
        var quests = strings.Where(s => s.Contains("_q#", StringComparison.Ordinal)).ToList();
        var dialogs = strings.Where(s => s.StartsWith("dlg_", StringComparison.Ordinal) && _entities.Contains(s)).ToList();
        foreach (string dialog in dialogs)
        {
            if (!_uses.TryGetValue(dialog, out var list)) _uses[dialog] = list = [];
            foreach (string quest in quests)
                list.Add(new ContextEvidence("quest-in-script", quest, file, pointer, "shared-script; exact trigger must be checked"));
            list.Add(new ContextEvidence("script", string.Join("; ", inherited.Select(p => $"{p.Key}={p.Value}")), file, pointer));
        }
    }
}

internal sealed class NaturalOrder : IComparer<string>
{
    public static NaturalOrder Instance { get; } = new();
    public int Compare(string? x, string? y) => string.CompareOrdinal(Key(x ?? ""), Key(y ?? ""));
    private static string Key(string text) => System.Text.RegularExpressions.Regex.Replace(text, "[0-9]+", m => m.Value.PadLeft(12, '0'));
}
