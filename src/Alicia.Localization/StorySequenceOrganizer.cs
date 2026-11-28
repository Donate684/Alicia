using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

/// <summary>Complete story scenes in quest order, with graph-ordered alternatives and explicit fallbacks.</summary>
public static partial class StorySequenceOrganizer
{
    private sealed record Rank(int Family, int Episode, int Chapter, int Quest, int Stage, string Evidence);
    private sealed record Scene(string Key, List<TextOccurrence> Lines, List<TextGroup> Owners, Rank Rank);

    public static bool IsDialog(TextOccurrence line) => line.SectionKey.StartsWith("dlg_", StringComparison.Ordinal);
    public static bool IsStorySection(TextOccurrence line) => IsDialog(line) || line.SectionKey.StartsWith("mission_", StringComparison.Ordinal);
    public static bool IsMetadata(TextOccurrence line) => line.Role is "Имя говорящего" or "Подпись / канал";
    public static string Header(TextOccurrence line) => "=== " + (IsMetadata(line) ? "Имена и подписи: " : IsDialog(line) ? "Сцена: " : "Задание: ") +
        line.SectionKey.Replace('\r', ' ').Replace('\n', ' ') + " ===";
    public static bool IsHeader(string line) => line.StartsWith("=== ", StringComparison.Ordinal) && line.EndsWith(" ===", StringComparison.Ordinal);
    public static string RouteHeader(TextOccurrence line)
    {
        if (IsMetadata(line)) return "";
        string label = line.ContextLabel.Contains("· общее продолжение", StringComparison.Ordinal) ? "Общее продолжение" :
            line.ContextLabel.Contains("· начало альтернативной ветки", StringComparison.Ordinal) ? "Альтернативная ветка" :
            line.ContextLabel.Contains("· выбор / альтернативные ветки", StringComparison.Ordinal) ? "Выбор" : "";
        return label.Length == 0 ? "" : "=== " + label + ": " + line.Node + " ===";
    }

    public static void Organize(TextCatalog catalog)
    {
        var old = catalog.Groups.Where(group => group.Category == "Сюжет").ToList();
        if (old.Count == 0) return;
        var quests = new Dictionary<string, Rank>(StringComparer.Ordinal);
        var dialogs = new Dictionary<string, Rank>(StringComparer.Ordinal);
        LoadQuestOrder(catalog.Root, quests, dialogs);
        var scenes = old.SelectMany(owner => owner.Lines.Select(line => (Owner: owner, Line: line)))
            .GroupBy(pair => pair.Line.SectionKey.Length > 0 ? pair.Line.SectionKey : pair.Owner.Key, StringComparer.Ordinal)
            .Select(group => new Scene(group.Key, group.Select(pair => pair.Line).DistinctBy(line => line.Id).ToList(),
                group.Select(pair => pair.Owner).DistinctBy(owner => owner.Id).ToList(), SceneRank(group.Key, quests, dialogs)))
            .OrderBy(scene => scene.Rank.Family).ThenBy(scene => scene.Rank.Episode).ThenBy(scene => scene.Rank.Chapter)
            .ThenBy(scene => scene.Rank.Quest).ThenBy(scene => scene.Rank.Stage).ThenBy(scene => scene.Key, NaturalOrder.Instance).ToList();
        foreach (var scene in scenes) OrderScene(catalog.Root, scene);
        int position = catalog.Groups.IndexOf(old[0]);
        foreach (var group in old) catalog.Groups.Remove(group);
        foreach (var family in scenes.GroupBy(scene => scene.Rank.Family))
        {
            var packages = new List<List<Scene>>();
            var pending = new List<Scene>();
            int count = 0;
            foreach (var scene in family)
            {
                pending.Add(scene);
                count += scene.Lines.Count(line => !IsMetadata(line)) + scene.Lines.Where(IsMetadata)
                    .Select(line => catalog.Entries[line.TextId].Original).Distinct(StringComparer.Ordinal).Count();
                if (count < 300) continue;
                packages.Add(pending); pending = []; count = 0;
            }
            if (pending.Count > 0)
            {
                if (count < 100 && packages.Count > 0) packages[^1].AddRange(pending);
                else packages.Add(pending);
            }
            int part = 0;
            foreach (var package in packages)
            {
                string familyName = family.Key switch
                {
                    0 => "Основной сюжет", 1 => "Побочные задания", 2 => "Фабричные задания",
                    3 => "Повторяемые задания", 5 => "Подземелья — порядок по имени", 6 => "Тестовые диалоги",
                    _ => "Дополнительные диалоги — порядок по имени"
                };
                string first = ChapterLabel(package[0].Rank), last = ChapterLabel(package[^1].Rank);
                string range = first == last ? first : first + "–" + last;
                string title = familyName + " " + range + " — " + (++part).ToString("D2", CultureInfo.InvariantCulture);
                var group = catalog.Group("Сюжет", "cn/story-order/" + family.Key + "/" + part, title);
                group.ExportPartition = "CN/" + title;
                group.OrderBasis = "Целые сцены: OrderIndex заданий, затем порядок графа. Ветки — альтернативы; общее продолжение после всех веток. Между диалогами одного задания и при неизвестной привязке — навигация по имени, не доказанная хронология.";
                group.Context = package.SelectMany(scene => scene.Owners).DistinctBy(owner => owner.Id)
                    .SelectMany(owner => owner.Context).Where(context => context.Kind != "story-order").Distinct().ToList();
                foreach (var scene in package)
                {
                    group.Context.Add(new ContextEvidence("story-order", scene.Key + ": " + scene.Rank.Evidence, "", scene.Key));
                    group.Lines.AddRange(scene.Lines);
                    group.Edges.AddRange(scene.Owners.SelectMany(owner => owner.Edges)
                        .Where(edge => edge.Source.StartsWith(scene.Key + ":", StringComparison.Ordinal)));
                }
                group.Edges = group.Edges.Distinct().ToList();
                catalog.Groups.Remove(group); catalog.Groups.Insert(position++, group);
            }
        }
    }

    private static void OrderScene(string root, Scene scene)
    {
        DialogFlowOrder? flow = null;
        if (scene.Key.StartsWith("dlg_", StringComparison.Ordinal) && Path.GetFileName(scene.Key) == scene.Key)
        {
            string file = Path.Combine(root, "extracted", "gameplay", "dialog", scene.Key + ".json");
            if (File.Exists(file))
            {
                using var document = JsonDocument.Parse(File.ReadAllText(file));
                flow = DialogFlowOrder.Read(document.RootElement);
            }
        }
        var ordered = scene.Lines.Select((line, index) => (Line: line, Index: index))
            .OrderBy(pair => IsMetadata(pair.Line) ? 1 : 0)
            .ThenBy(pair => flow?.Rank(pair.Line, scene.Key) ?? int.MaxValue).ThenBy(pair => pair.Index).Select(pair => pair.Line).ToList();
        scene.Lines.Clear(); scene.Lines.AddRange(ordered);
        foreach (var line in scene.Lines)
        {
            string node = DialogFlowOrder.LocalNode(line, scene.Key);
            string detail = flow?.Joins.Contains(node) == true ? " · общее продолжение" :
                flow?.Branches.Contains(node) == true ? " · выбор / альтернативные ветки" :
                flow?.BranchStarts.Contains(node) == true ? " · начало альтернативной ветки" : "";
            line.ContextLabel = (IsMetadata(line) ? "Имена и подписи · " : "Сцена · ") + scene.Key + detail;
        }
    }

    private static void LoadQuestOrder(string root, Dictionary<string, Rank> quests, Dictionary<string, Rank> dialogs)
    {
        if (string.IsNullOrWhiteSpace(root)) return;
        string path = Path.Combine(root, "Alicia", "assets", "config", "missions_catalog.json");
        if (!File.Exists(path)) path = Path.Combine(root, "assets", "config", "missions_catalog.json");
        if (!File.Exists(path)) return;
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var mission in document.RootElement.Child("Missions").Properties())
        {
            string id = mission.Value.TextValue("MissionId");
            var chapter = Chapter().Match(id);
            int episode = Number(chapter, "episode"), stage = Number(chapter, "chapter");
            int family = Family(id);
            int index = 0;
            foreach (var quest in mission.Value.Child("Quests").Items())
            {
                string key = quest.TextValue("QuestId");
                int order = quest.Child("OrderIndex").ValueKind == JsonValueKind.Number ? quest.Child("OrderIndex").GetInt32() : index;
                index++;
                var rank = new Rank(family, episode, stage, order, 0, "порядок задания " + key + " (OrderIndex=" + order + ")");
                quests[key] = rank;
                foreach (string dialog in CatalogScanner.Strings(quest).Select(text => text.Value).Where(value => value.StartsWith("dlg_", StringComparison.Ordinal)))
                    if (!dialogs.TryGetValue(dialog, out var previous) || Compare(rank, previous) < 0)
                        dialogs[dialog] = rank with { Stage = 1 };
            }
        }
    }

    private static Rank SceneRank(string key, Dictionary<string, Rank> quests, Dictionary<string, Rank> dialogs)
    {
        if (quests.TryGetValue(key, out var quest)) return quest;
        if (dialogs.TryGetValue(key, out var dialog)) return dialog;
        var chapter = Chapter().Match(key);
        int episode = Number(chapter, "episode"), stage = Number(chapter, "chapter");
        var number = QuestNumber().Match(key);
        int family = Family(key);
        if (TestName().IsMatch(key)) return new Rank(6, 999, 999, int.MaxValue, 2, "тестовое имя ассета");
        if (number.Success && chapter.Success)
        {
            if (!quests.Values.Any(rank => rank.Family == family && rank.Episode == episode && rank.Chapter == stage))
                return new Rank(4, episode, 999, int.MaxValue, 2, "метка имени не подтверждена каталогом заданий; порядок запуска не установлен");
            int q = int.Parse(number.Groups["quest"].Value, CultureInfo.InvariantCulture);
            var inferred = quests.Where(pair => pair.Value.Family == family && pair.Value.Episode == episode && pair.Value.Chapter == stage &&
                QuestNumber().Match(pair.Key) is { Success: true } match && match.Groups["quest"].Value == number.Groups["quest"].Value)
                .Select(pair => pair.Value).MinBy(rank => rank.Quest);
            return new Rank(family, episode, stage, inferred?.Quest ?? q, 2, "привязка по имени, не доказательство очередности запуска: " + key);
        }
        if (chapter.Success && !quests.Values.Any(rank => rank.Episode == episode && rank.Chapter == stage)) stage = 999;
        return new Rank(4, episode, stage, int.MaxValue, 2, "точная связь с заданием не установлена; навигация по имени");
    }

    private static int Compare(Rank first, Rank second) =>
        (first.Family, first.Episode, first.Chapter, first.Quest).CompareTo((second.Family, second.Episode, second.Chapter, second.Quest));
    private static int Family(string id) => id.Contains("_sid_", StringComparison.Ordinal) ? 1 : id.Contains("_fac_", StringComparison.Ordinal) ? 2 :
        id.Contains("_dgn_", StringComparison.Ordinal) ? 5 : id.Contains("_blc", StringComparison.Ordinal) ? 3 :
        id.Contains("_mai_", StringComparison.Ordinal) || id.StartsWith("mai_", StringComparison.Ordinal) ||
        id.StartsWith("mission_e", StringComparison.Ordinal) || id.StartsWith("dlg_e", StringComparison.Ordinal) ? 0 : 4;
    private static string ChapterLabel(Rank rank) => rank.Family == 5 || rank.Episode == 999 ? "без сюжетной главы" :
        rank.Chapter == 999 ? "e" + rank.Episode + " (глава не установлена)" : "e" + rank.Episode + "m" + rank.Chapter;
    private static int Number(Match match, string group) => match.Success ? int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture) : 999;
    [GeneratedRegex(@"e(?<episode>\d+)m(?<chapter>\d+)", RegexOptions.CultureInvariant)]
    private static partial Regex Chapter();
    [GeneratedRegex(@"(?:_q#?|q)(?<quest>\d+)", RegexOptions.CultureInvariant)]
    private static partial Regex QuestNumber();
    [GeneratedRegex(@"(?:^|_)(?:test|debug|demo)(?:_|$)", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex TestName();
}
