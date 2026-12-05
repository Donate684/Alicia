using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Source-verified, nonblocking quest-start chains and actionless setup entries.
/// This is deliberately not
/// inferred from an empty objective list or from ClientStartTriggerType flags.
/// Add entries only after recovering the entire original chain and checking its
/// native Execute contract; dialogs, waits, callbacks and unknown actions block.
/// </summary>
internal static class MissionPresentationStages
{
    internal const string ResearchEntranceRadio = "mission_mai_e2m2_q#0_2";

    // Reviewed linkage: q#0_1 reaches ma_e2m2q0 and declares one hidden
    // successor. The adjacent q#0_2 OnStart is action 96, PlayRadio(radio_e2m2q1_001).
    public static bool StartsResearchEntranceRadio(MissionDefinition mission, QuestDefinition quest) =>
        mission is { MissionId: "mission_mai_e2m2", SceneId: "map01_lv005" } &&
        quest is { QuestId: "mission_mai_e2m2_q#0_1", Hidden: true, NextHiddenQuestNum: 1 };

    // Original mission bundle 242ab61d9e.ab, clientActionMap OnStart ->55:
    // ref1008 PlayAudio(55 ->56, au_music_002_cs_tense_ending),
    // ref1019 PlayRadio(56 ->-1, radio_e1m5q11_3).
    // Native Execute23EDC10 and2411090 both return true immediately.
    public static bool IsVerified(string questId, string sceneName) =>
        (questId == "mission_mai_e1m5_q#11-1" &&
         string.Equals(sceneName, "map01_lv002", StringComparison.OrdinalIgnoreCase)) ||
        // Original belt and mobility OnStart ports each contain one terminal PlayRadio.
        (sceneName == "map01_lv001" && questId is "mission_fac_e2m1#20" or "mission_fac_e2m3#1") ||
        // Both factory outros have no action ports or required start area in their original exports.
        (sceneName == "map01_lv001" && questId is "mission_fac_e2m1#170" or "mission_fac_e2m3#7") ||
        (questId == PreventionSideMission.Ending && sceneName == PreventionSideMission.Map) ||
        (questId == FieldCultivationMission.Ending && sceneName == FieldCultivationMission.Map);

    // Original side-mission OnStart tails contain one nonblocking PlayRadio apiece.
    public static bool IsHiddenRadio(string questId, string sceneName) =>
        (sceneName == PreventionSideMission.Map && PreventionSideMission.IsHintRadio(questId)) ||
        (sceneName == "map01_lv005" && questId == ResearchEntranceRadio);

    // Mining starts with a single terminal PlayRadio. Its second step has no
    // client actions and opens the two authored building monitor branches.
    public static bool IsFactorySetup(QuestDefinition quest, string scene, MissionDefinition? owner) =>
        scene == "map01_lv001" && owner?.SceneId == scene &&
        (quest.QuestId switch
        {
            "mission_fac_e2m2#1" => owner is { MissionId: "mission_fac_e2m2", Route: not null } && quest.NextHiddenQuestNum == 0,
            "mission_fac_e2m2#2" => owner is { MissionId: "mission_fac_e2m2", Route: not null } && quest.NextHiddenQuestNum == 2,
            "mission_fac_e2m2_2#1" => owner.MissionId == "mission_fac_e2m202" && quest.NextHiddenQuestNum == 2 &&
                owner.Quests.Count(q => q.Hidden) == 2 &&
                owner.Quests.Any(q => q is { QuestId: "mission_fac_e2m2_2#2", Hidden: true, Objectives.Count: 1 }) &&
                owner.Quests.Any(q => q is { QuestId: "mission_fac_e2m2_2#3", Hidden: true, Objectives.Count: 1 }),
            _ => false
        });

    // Both follow-ups end with a single native BlackScreenSpecAction, which
    // schedules its own fade and returns without a completion callback.
    public static bool IsMiningFollowupEnding(string questId, string scene, MissionDefinition? owner) =>
        scene == "map01_lv001" &&
        (questId, owner?.MissionId) is ("mission_fac_e2m2_1#13", "mission_fac_e2m201") or
            ("mission_fac_e2m2_2#7", "mission_fac_e2m202");

    // Original mission_sid_e2m3 q#1 follows the first talk and has no
    // objectives, action ports, area, reward, failure condition or hidden links.
    public static bool IsRuinsSetup(QuestDefinition quest, string sceneName) =>
        sceneName == "map01_lv006" &&
        quest is { QuestId: "mission_sid_e2m3_q#1", TriggerReason: 4, NextHiddenQuestNum: 0 } &&
        string.IsNullOrEmpty(quest.LevelId) && string.IsNullOrEmpty(quest.EnterMissionAreaId) &&
        string.IsNullOrEmpty(quest.RewardId);

    // Norbert's final OnStart action 17 is a terminal BlackScreenSpecAction.
    // Native Execute (241B3D0) schedules the fade and returns true without a callback.
    public static bool IsRuinsEnding(QuestDefinition quest, string sceneName) =>
        sceneName == RuinsQuestFinds.Map &&
        quest is { QuestId: RuinsQuestFinds.Ending, TriggerReason: 1, NextHiddenQuestNum: 0, Objectives.Count: 0 } &&
        string.IsNullOrEmpty(quest.LevelId) && string.IsNullOrEmpty(quest.EnterMissionAreaId) &&
        string.IsNullOrEmpty(quest.RewardId);

    // Pure empty auxiliary hidden quests (isHidden=1, autoSucceed=1, objectiveList=[],
    // clientActionMap=NONE, no enterMissionAreaId/levelId/rewardId, no script/dialog refs).
    // Never generalize to hidden quests that carry clientActionMap radios/cutscenes.
    public static bool IsVerifiedEmptyHidden(string questId) =>
        questId is "mission_mai_e1m5_q#1-2" or "mission_mai_e1m5_q#2-1" or "mission_mai_e2m2_q#5_1";
}
