using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    // Called after quest-start notifications (or login sync) reached the client.
    // Verified presentation-only chains and actionless setup entries have no
    // server objective or client completion RPC. Unknown empty stages still wait.
    public MissionUpdateResult ReconcilePresentationStages(string sceneName,
        MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var quest in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var definition = FindQuestDef(quest.QuestId, catalog);
            if (definition is not { AutoSucceed: true, Hidden: false, Objectives.Count: 0 } ||
                !string.IsNullOrEmpty(definition.CompletionDialogId)) continue;
            bool entry = MissionPresentationStages.IsVerifiedEmptyEntry(quest.QuestId, sceneName) &&
                definition.TriggerReason == 4 && definition.NextHiddenQuestNum == 0 &&
                string.IsNullOrEmpty(definition.LevelId) && string.IsNullOrEmpty(definition.EnterMissionAreaId) &&
                string.IsNullOrEmpty(definition.RewardId) && catalog.All.Any(m =>
                    m.Quests.FirstOrDefault(q => !q.Hidden) == definition);
            if (!entry && !MissionPresentationStages.IsVerified(quest.QuestId, sceneName)) continue;
            result.AbsorbChild(CompleteZeroObjectiveQuest(quest.QuestId, catalog, roleInfo));
        }
        return result;
    }
}
