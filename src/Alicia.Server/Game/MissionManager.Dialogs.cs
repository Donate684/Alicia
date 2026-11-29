using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public List<string> GetRequiredDialogIds(MissionConfigLoader catalog, string sceneName)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            if (definition == null) continue;
            foreach (var quest in definition.Quests.Where(q => IsQuestProcessing(q.QuestId)))
            {
                string? scene = quest.LevelId ?? quest.MissionAreaLevelId ?? definition.SceneId;
                if (!string.IsNullOrEmpty(scene) && !string.Equals(scene, sceneName, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var objective in quest.Objectives) CollectDialogIds(objective.Condition, ids);
                if (ResolveCompletionDialog(quest.QuestId, catalog, sceneName) is { Length: > 0 } completion)
                    ids.Add(completion);
            }
        }
        return [.. ids.Order(StringComparer.Ordinal)];
    }

    public string? ResolveCompletionDialog(string questId, MissionConfigLoader catalog, string? sceneName)
    {
        var owner = ResolveQuestOwner(questId, catalog);
        var quest = ResolveQuestDefinition(questId, catalog);
        if (owner == null || quest == null) return null;
        return quest.CompletionDialogId ?? catalog.DialogEvidence.Resolve(owner, quest, sceneName);
    }

    private static void CollectDialogIds(ConditionDefinition? condition, HashSet<string> ids)
    {
        if (condition == null) return;
        if (condition.Type is "CheckTalkFinish" or "CheckRepeatableTalkFinish" && !string.IsNullOrEmpty(condition.DialogId))
            ids.Add(condition.DialogId);
        foreach (var child in condition.SubConditions) CollectDialogIds(child, ids);
    }
}
