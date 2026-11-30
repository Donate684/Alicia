using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    private Dictionary<string, Quest> BuildClientQuestSnapshot(MissionConfigLoader? catalog)
    {
        var result = _curQuests.Where(kv => kv.Value.QuestState != 2 || !_serverConditionOnlyQuestIds.Contains(kv.Key))
            .ToDictionary(kv => kv.Key, kv => new Quest
            {
                QuestId = kv.Key, QuestState = kv.Value.QuestState,
                QuestObjectives = [.. kv.Value.Objectives.Values]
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
