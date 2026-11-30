using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    private static bool IsObsoleteArrivalCondition(ConditionDefinition condition, MissionConfigLoader catalog) =>
        catalog.ArrivalEvidence.Entries.Any(entry => catalog.Get(entry.MissionId)!.Quests
            .Where(q => entry.LegacyPostTerminalQuestIds.Contains(q.QuestId))
            .Any(q => q.Objectives.Any(o => ReferenceEquals(o.Condition, condition))));

    private MissionUpdateResult RestoreReviewedArrivalObjective(string sceneName, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var entry in catalog.ArrivalEvidence.Entries.Where(e => e.ArrivalScene == sceneName))
        {
            if (!_missions.TryGetValue(entry.MissionId, out var mission) || mission.MissionState != 2 ||
                IsQuestProcessing(entry.TerminalQuestId)) continue;
            var definition = catalog.Get(entry.MissionId)!;
            var active = _curQuests.Values.Where(q => q.QuestState == 2 &&
                catalog.GetQuestOwner(q.QuestId) == definition && FindQuestDef(q.QuestId, catalog)?.Hidden == false).ToList();
            // This exact legacy successor proves the old linear server passed the
            // terminal objective. Earlier/parallel/unknown main stages never recover.
            if (active.Count != 1 || !entry.LegacyPostTerminalQuestIds.Contains(active[0].QuestId)) continue;
            var terminal = definition.Quests.Single(q => q.QuestId == entry.TerminalQuestId);
            var quest = BuildQuestProgress(terminal);
            _curQuests[quest.QuestId] = quest;
            result.StateUpdates.Add(new() { QuestId = quest.QuestId, QuestState = 2, RoleBaseInfo = roleInfo });
            // Normal CheckPlayerInMap evaluation consumes actual arrival below.
            // The obsolete successor is removed by mission completion, not faked complete.
        }
        return result;
    }
}
