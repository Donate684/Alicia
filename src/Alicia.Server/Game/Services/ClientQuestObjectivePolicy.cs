using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class ClientQuestObjectivePolicy
{
    internal static bool Allows(CsUpdateQuestObjective request, SceneInterestManager interest,
        LevelDataLoader levels, MissionConfigLoader catalog)
    {
        string quest = request.QuestId;

        // These objectives advance through their own dialog, hand-in, or world events.
        if (quest == RuinsQuestFinds.SecondTalk || RuinsQuestFinds.IsSecondSubmitQuest(quest) ||
            FungusSideMission.UsesAuthoredEvents(quest) || FieldCultivationMission.UsesAuthoredEvents(quest) ||
            PreventionSideMission.UsesWorldEvidence(quest) || TerrellMission.OwnsQuest(quest) ||
            ScottSideMission.UsesAuthoredEvents(quest) || RemainingSideMissions.OwnsQuest(quest) ||
            quest is ChipTreasureMission.Quest or ReadingSideMission.Collect or ReadingSideMission.Report or
                "mission_gpl_e2m1_#0" or "mission_gpl_e2m2_q#0" or "mission_gpl_e2m3_q#0" or
                "mission_gpl_e2m4_q#0" or "mission_gpl_e2m5_q#0")
            return false;

        return !PreventionSideMission.UsesTerminalCallback(quest) ||
            PreventionSideMission.CanRecordTerminalCallback(quest, interest,
                levels.GetScene(interest.CurrentScene), catalog, request.ObjectiveValueOps);
    }
}
