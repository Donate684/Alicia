namespace Alicia.Server.Data;

internal static class FieldCultivationMission
{
    internal const string Mission = "mission_sid_e2m4";
    internal const string Map = "map01_lv005";
    internal const string ClearFarms = "mission_gpl_e1m3_q#10";
    internal const string InspectPlots = "mission_gpl_e1m3_q#20";
    internal const string Report = "mission_gpl_e1m3_q#30";
    internal const string Ending = "mission_gpl_e1m3_q#40";
    internal const string Guide = "guide_group_farmland_intro";
    internal const string ReportDialog = "dlg_lv005_Dn15_3";
    internal const string AcceptedTrunk = "dlg_lv005_Dn15_13";

    internal static bool HasRestoredEntry(MissionConfigLoader catalog) =>
        catalog.Get(Mission)?.ProgressionQuests.FirstOrDefault()?.QuestId == ClearFarms;

    internal static bool IsAcceptance(string dialog, IReadOnlyList<string> trunks, string scene,
        MissionConfigLoader catalog) =>
        scene == Map && dialog is "dlg_lv005_Dn15" or "dlg_lv005_Dn15_2" &&
        trunks.Contains(AcceptedTrunk, StringComparer.Ordinal) && HasRestoredEntry(catalog);

    internal static bool UsesAuthoredEvents(string questId) =>
        questId is ClearFarms or InspectPlots or Report or Ending || IsPlantQuest(questId);

    internal static bool IsPlantQuest(string questId) =>
        questId is "mission_hide_rabbit_#1" or "mission_hide_rabbit_#2" or "mission_hide_rabbit_#3";

    internal static bool IsPlotPlant(string scene, LvInteractive? actor) =>
        scene == Map && actor is { EntityDataIdKey: "int_doodad_orgplant_3",
            LevelLogicId: 140118 or 140121 or 140122 or 140136 or 140123 or 140124 };

    // Each original patrol checkpoint reveals its pair and sends this event.
    internal static ulong[] PlantsRevealedBy(int scriptId) => scriptId switch
    {
        140002 => [140118, 140121],
        140004 => [140122, 140136],
        140005 => [140123, 140124],
        _ => []
    };

    // The original mission_sid_e2m4 MonoBehaviour and tail own these four
    // visible stages despite their stale Rift-prefixed IDs.
    internal static void RestoreVisibleStages(MissionConfigLoader catalog)
    {
        if (catalog.Get(Mission) is not { SceneId: Map, MissionType: 1, AcceptMode: 2, RequirePrev: false } mission ||
            mission.Quests is not [{ QuestId: "mission_hide_rabbit_#1", Hidden: true },
                                   { QuestId: "mission_hide_rabbit_#2", Hidden: true },
                                   { QuestId: "mission_hide_rabbit_#3", Hidden: true }] ||
            catalog.All.SelectMany(definition => definition.Quests).Any(q => q.QuestId is ClearFarms or InspectPlots or Report or Ending))
            return;

        mission.Quests.InsertRange(0,
        [
            CreateStage(ClearFarms, 0, new ConditionDefinition
            {
                Type = "KillSpecificEnemy", ConditionId = "c2e0298a", SceneId = Map,
                TargetIds = [10013, 10015], TargetInt = 2
            }),
            CreateStage(InspectPlots, 1, new ConditionDefinition
            {
                Type = "CheckGuideGroupComplete", ConditionId = "4fa0de9e", SceneId = Map, GuideGroupId = Guide
            }, new QuestTrackingDefinition { Type = "EntityTrackingInfo", SceneId = Map, Radius = 15, EntityId = 10016 }),
            CreateStage(Report, 2, new ConditionDefinition
            {
                Type = "CheckTalkFinish", ConditionId = "ecaad313", SceneId = Map, DialogId = ReportDialog
            }, new QuestTrackingDefinition { Type = "NPCTrackingInfo", SceneId = Map, NpcId = "npc_lv005_LazyWorker_01" }),
            CreateStage(Ending, 3)
        ]);
    }

    private static QuestDefinition CreateStage(string id, int order, ConditionDefinition? condition = null,
        QuestTrackingDefinition? tracking = null)
    {
        var stage = new QuestDefinition
        {
            QuestId = id, OrderIndex = order, AutoSucceed = true,
            NextHiddenQuestNum = id == InspectPlots ? 3 : 0
        };
        if (condition != null)
        {
            stage.Objectives.Add(new QuestObjectiveDef
            {
                DescriptionKey = id + "_obj_0_description", Condition = condition,
                Tracking = tracking == null ? [] : [tracking]
            });
            stage.ObjectiveKeys.Add(condition.ConditionId);
        }
        return stage;
    }
}
