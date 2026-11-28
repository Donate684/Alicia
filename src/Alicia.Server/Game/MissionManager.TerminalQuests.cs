using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public MissionUpdateResult ReconcileTerminalQuests(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2).ToList())
        {
            string? questId = catalog.Get(mission.MissionId)?.CompletionQuestId;
            if (string.IsNullOrEmpty(questId) || !IsQuestProcessing(questId)) continue;
            var definition = FindQuestDef(questId, catalog);
            // Only explicitly reconstructed terminal entries without client actions.
            // Dialog/cutscene/guide stages and arbitrary empty quests are excluded.
            if (definition is not { AutoSucceed: true, Hidden: false, Objectives.Count: 0 }) continue;
            if (!string.IsNullOrEmpty(roleInfo?.SceneName) && !string.IsNullOrEmpty(definition.MissionAreaLevelId) &&
                !string.Equals(roleInfo.SceneName, definition.MissionAreaLevelId, StringComparison.OrdinalIgnoreCase)) continue;
            result.AbsorbChild(CompleteZeroObjectiveQuest(questId, catalog, roleInfo));
        }
        return result;
    }
}
