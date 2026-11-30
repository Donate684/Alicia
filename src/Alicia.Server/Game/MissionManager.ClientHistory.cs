using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    private List<QuestObjective> BuildClientObjectives(QuestProgressState state, MissionConfigLoader? catalog)
    {
        var definition = catalog == null ? null : FindQuestDef(state.QuestId, catalog);
        if (definition == null) return [.. state.Objectives.Values];
        // TAlpha MissionHudCtrl pairs objectiveList[index] with questObjectives[index].
        // Internal dictionaries are keyed/sorted by condition ID, not authored UI order.
        // Unknown legacy child entries stay in server state, never become extra HUD rows.
        return definition.Objectives.Where(o => !string.IsNullOrEmpty(o.Condition?.ConditionId))
            .Select(o => state.Objectives.TryGetValue(o.Condition!.ConditionId, out var objective) ? objective :
                MakeEmptyObjective(o.Condition.ConditionId)).ToList();
    }

    private Dictionary<string, Quest> BuildClientQuestSnapshot(MissionConfigLoader? catalog)
    {
        var result = _curQuests.Where(kv => kv.Value.QuestState != 2 || !_serverConditionOnlyQuestIds.Contains(kv.Key))
            .ToDictionary(kv => kv.Key, kv => new Quest
            {
                QuestId = kv.Key, QuestState = kv.Value.QuestState,
                QuestObjectives = BuildClientObjectives(kv.Value, catalog)
            });
        if (catalog == null) return result;
        // Native IsQuestCompleted first reads its quest dictionary; for an
        // absent quest it only falls back to completion of the WHOLE mission.
        // Server progression removes previous main stages, so a reconnect
        // must project passed main stages back into the client snapshot.
        // Do not activate/complete server quests or execute lifecycle effects.
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            if (definition == null) continue;
            var sequence = definition.ProgressionQuests;
            int firstActive = sequence.FindIndex(q => _curQuests.TryGetValue(q.QuestId, out var state) && state.QuestState == 2);
            if (firstActive < 0) continue;
            foreach (var previous in sequence.Take(firstActive).Where(q => !q.Hidden && !q.Optional))
            {
                if (!IsQuestCompletedOrPassed(previous.QuestId, catalog)) continue;
                result.TryAdd(previous.QuestId, new Quest { QuestId = previous.QuestId, QuestState = 3 });
            }
        }
        return result;
    }
}
