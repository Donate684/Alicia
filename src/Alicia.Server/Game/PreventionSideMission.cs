using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class PreventionSideMission
{
    internal const string Mission = "mission_sid_e2m1";
    internal const string Map = "map01_lv005";
    internal const string Arrival = Mission + "_q#7";
    internal const string ReadTerminal = Mission + "_q#2";
    internal const string AlignPlatforms = Mission + "_q#3";
    internal const string ReadUpdatedTerminal = Mission + "_q#5";
    internal const string ReturnToRyan = Mission + "_q#6";
    internal const string Ending = Mission + "_q#8";
    internal const string IntroDialog = "dlg_lv005_Dn7_intro";
    internal const string IntroAcceptedTrunk = "dlg_lv005_Dn7_22";
    internal const string FinalDialog = "dlg_lv005_Dn8";
    internal const string ThirdPlatformPowerCondition = "3fa841d4";
    private const string TerminalArea = "terminal_area";
    private const ulong Terminal = 20013;
    private const float TerminalUseRangeSquared = 25f;
    internal const string FirstPage = "term_sid_e2m1_1_1";
    internal const string SecondPage = "term_sid_e2m1_2_1";

    // episode_sid_2 RID 1001, CheckTalkFinish with the accepted choice trunk.
    internal static bool IsAcceptance(string dialog, IReadOnlyList<string> trunks, string scene,
        MissionConfigLoader catalog) =>
        scene == Map && dialog == IntroDialog && trunks.Contains(IntroAcceptedTrunk, StringComparer.Ordinal) &&
        HasAuthoredEntry(catalog);

    internal static bool HasAuthoredEntry(MissionConfigLoader catalog) =>
        catalog.Get(Mission) is { SceneId: Map, MissionType: 1, AcceptMode: 2, RequirePrev: false } mission &&
        mission.ProgressionQuests.FirstOrDefault(q => !q.Hidden) is
            { QuestId: Arrival, Objectives: [{ Condition: { Type: "ReachDestination", SceneId: Map, AreaId: TerminalArea } }] };

    internal static bool UsesWorldEvidence(string questId) =>
        questId is AlignPlatforms or ReturnToRyan or Ending || IsPlatformHint(questId) || IsHintRadio(questId);

    internal static bool UsesTerminalCallback(string questId) => questId is Arrival or ReadTerminal or ReadUpdatedTerminal;

    internal static bool CanRecordTerminalCallback(string questId, SceneInterestManager player, SceneData? scene,
        MissionConfigLoader catalog, IReadOnlyList<ObjectiveValueOp> ops)
    {
        if (player.CurrentScene != Map || player.PendingTeleportOnSceneLoad || !player.Missions.IsQuestProcessing(questId) ||
            catalog.GetQuest(questId) is not { Objectives: [{ Condition: { SceneId: Map } condition }] } ||
            ops is not [{ Value: 1 } op] || op.ConditionId != condition.ConditionId)
            return false;

        // The placed area inherits the client template's geometry. The native
        // trigger can fire before the next leader movement reaches the server.
        return condition switch
        {
            { Type: "ReachDestination", AreaId: TerminalArea } =>
                scene?.FindInteractiveByMissionArea(TerminalArea) is { } area && player.IsEntityVisible(area.LevelLogicId),
            { Type: "OnInteract", TargetId: (int)Terminal } => IsNearTerminal(player, scene),
            _ => false
        };
    }

    internal static MissionUpdateResult EvaluateTerminalRead(SceneInterestManager player, SceneData? scene,
        TableAssetsLoader tables, RoleBaseInfo role, string? reportedPage = null)
    {
        var result = new MissionUpdateResult();
        var missions = player.Missions;
        if (player.CurrentScene != Map || player.PendingTeleportOnSceneLoad ||
            !(missions.IsQuestProcessing(Arrival) || missions.IsQuestProcessing(ReadTerminal) ||
              missions.IsQuestProcessing(ReadUpdatedTerminal)) || !IsNearTerminal(player, scene))
            return result;

        var catalog = tables.Missions;
        string? terminalId = player.GetInteractiveProperties(Terminal)?.GetValueOrDefault("terminal_id")?.ValueStringList.FirstOrDefault();
        if (terminalId == "term_sid_e2m1_1" && HasRead(FirstPage))
        {
            // The original client destroyed its one-use trigger after emitting
            // arrival. Pair that persisted fact with a real read of this page.
            if (missions.IsQuestProcessing(Arrival) && scene?.FindInteractiveByMissionArea(TerminalArea) is { } area &&
                player.IsEntityDead(area.LevelLogicId))
                result.AbsorbChild(missions.EvaluateAreaEnteredConditions(Map, TerminalArea, catalog, role));
            CompleteRead(ReadTerminal);
        }
        else if (terminalId == "term_sid_e2m1_2" && HasRead(SecondPage))
            CompleteRead(ReadUpdatedTerminal);
        return result;

        bool HasRead(string page) =>
            (reportedPage == null || reportedPage == page) && tables.PrtsTerminalIds.TryGetValue(page, out uint bit) &&
            player.Bitsets.Contains((int)BitsetType.PrtsTerminalContent, bit);

        void CompleteRead(string quest)
        {
            if (missions.IsQuestProcessing(quest) && catalog.GetQuest(quest) is
                { Objectives: [{ Condition: { Type: "OnInteract", SceneId: Map, TargetId: (int)Terminal } condition }] })
                result.AbsorbChild(missions.ApplyObjectiveOps(quest,
                    [new ObjectiveValueOp { ConditionId = condition.ConditionId, Value = 1 }], catalog, role));
        }
    }

    private static bool IsNearTerminal(SceneInterestManager player, SceneData? scene)
    {
        if (scene?.InteractivesById.GetValueOrDefault(Terminal) is not { EntityDataIdKey: "int_terminal_reading" } terminal ||
            !player.IsEntityVisible(Terminal) || player.IsEntityDead(Terminal)) return false;
        float dx = player.Position.X - terminal.Position.X;
        float dy = player.Position.Y - terminal.Position.Y;
        float dz = player.Position.Z - terminal.Position.Z;
        return dx * dx + dy * dy + dz * dz <= TerminalUseRangeSquared;
    }

    internal static string[] PlatformHints { get; } =
        [AlignPlatforms + "_1", AlignPlatforms + "_2", AlignPlatforms + "_3"];

    internal static bool IsPlatformHint(string questId) =>
        questId is AlignPlatforms + "_1" or AlignPlatforms + "_2" or AlignPlatforms + "_3";

    internal static bool IsHintRadio(string questId) =>
        questId is AlignPlatforms + "_1_1" or AlignPlatforms + "_2_1" or AlignPlatforms + "_3_1";
}
