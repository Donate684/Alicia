using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    private void ConfigureRouteVisibility(MissionConfigLoader catalog)
    {
        // Derived metadata, not a new save/checkpoint field. Recompute on save
        // loading and acceptance so diagnostic replay uses the same policy.
        _serverConditionOnlyQuestIds.Clear();
        foreach (string missionId in _missions.Keys)
        {
            var route = catalog.Get(missionId)?.Route;
            if (route == null) continue;
            foreach (var branch in route.Branches.Where(b => b.ServerConditionOnly))
                _serverConditionOnlyQuestIds.Add(branch.QuestId);
        }
    }

    private bool AdvanceReviewedRoute(MissionDefinition definition, string completedQuestId,
        out string? nextQuestId, out bool missionCompleted, List<string> activatedBranches)
    {
        nextQuestId = null; missionCompleted = false;
        var route = definition.Route!;
        bool main = route.IsMain(completedQuestId);
        if (main) _curQuests.Remove(completedQuestId);
        // Retain real branch completion in the existing save schema. It cannot
        // be inferred from a later main stage, nor from another parallel branch.
        foreach (var branch in route.Branches.Where(b => b.StartAfterQuestId == completedQuestId))
        {
            if (_curQuests.ContainsKey(branch.QuestId)) continue;
            var quest = definition.Quests.Single(q => q.QuestId == branch.QuestId);
            var progress = BuildQuestProgress(quest);
            _curQuests[quest.QuestId] = progress;
            if (!branch.ServerConditionOnly) activatedBranches.Add(quest.QuestId);
        }
        if (!main) return true;
        int index = route.MainQuestIds.IndexOf(completedQuestId);
        if (index + 1 < route.MainQuestIds.Count)
        {
            string next = route.MainQuestIds[index + 1];
            nextQuestId = next;
            _curQuests[next] = BuildQuestProgress(definition.Quests.Single(q => q.QuestId == next));
        }
        else if (_missions.TryGetValue(definition.MissionId, out var mission))
        {
            mission.MissionState = 3;
            missionCompleted = true;
            foreach (string id in definition.Quests.Select(q => q.QuestId)) _curQuests.Remove(id);
        }
        return true;
    }
}
