using System.Text.RegularExpressions;

namespace Alicia.Localization;

public static partial class CatalogOrganizer
{
    private static string? StoryPackageTopic(TextGroup group, TextCatalog catalog)
    {
        var missions = NormalizedMissions(group);
        if (missions.Count == 0) return UnlinkedStoryTopic(group);
        string location = SceneSignature(group);
        var kinds = missions.Select(MissionKind).Distinct(StringComparer.Ordinal).ToList();
        string episodes = string.Join(", ", missions.Select(m => Regex.Match(m, "(?:^|_)(e[0-9]+)m").Groups[1].Value)
            .Where(e => e.Length > 0).Distinct(StringComparer.Ordinal).Order(NaturalOrder.Instance));
        if (kinds.All(k => k == "mai"))
        {
            string signature = string.Join("|", missions);
            // Different source assets use both mai_e2m2 and mission_mai_e2m2.
            // Evaluate their combined size before deciding whether the mission is a short record.
            int size = catalog.Groups.Where(g => g.Category == "Сюжет" &&
                SceneSignature(g) == location && string.Join("|", NormalizedMissions(g)) == signature).Sum(g => g.Lines.Count);
            if (size >= 25 && !group.Title.Contains("короткие задания", StringComparison.Ordinal))
                return "Основной сюжет " + string.Join(", ", missions.Select(m => m[4..])) + " / " + location;
            return "Основной сюжет " + episodes + " — короткие задания разных локаций";
        }
        string family = kinds.Contains("fac", StringComparer.Ordinal) ? "Фабрика и связанные задания" :
            kinds.Contains("sid", StringComparer.Ordinal) ? "Побочные задания" :
            kinds.Contains("blc", StringComparer.Ordinal) ? "Серия заданий blc" :
            kinds.Contains("dgn", StringComparer.Ordinal) ? "Задания подземелий" :
            kinds.Any(k => k is "gpl" or "msc") ? "Игровые активности и прочие задания" : "Прочие задания";
        string episodeLabel = kinds.Contains("dgn", StringComparer.Ordinal) || episodes.Length == 0 ? "" : " " + episodes;
        bool sharedSeries = kinds.Any(k => k is "blc" or "dgn" or "gpl" or "msc");
        return family + episodeLabel + (sharedSeries ? " / все локации" : " / " + location);
    }

    private static List<string> NormalizedMissions(TextGroup group) => group.Context.Where(c => c.Kind == "mission")
        .Select(c => c.Value.StartsWith("mission_", StringComparison.Ordinal) ? c.Value[8..] : c.Value)
        .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

    private static string MissionKind(string mission)
    {
        int separator = mission.IndexOf('_');
        return separator < 0 ? mission : mission[..separator];
    }

    private static string SceneSignature(TextGroup group)
    {
        var scenes = group.Context.Where(c => c.Kind == "scene").Select(c => c.Value)
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        return scenes.Count == 0 ? "локация не установлена" : string.Join(", ", scenes);
    }
}
