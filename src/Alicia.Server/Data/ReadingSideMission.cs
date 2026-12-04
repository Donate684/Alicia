namespace Alicia.Server.Data;

internal static class ReadingSideMission
{
    internal const string Mission = "mission_sid_e2m7";
    internal const string Collect = Mission + "_q#10";
    internal const string Report = Mission + "_q#20";
    internal const string Map = "map01_lv001";
    internal const string StoryGate = HubStoryPlacements.RebuildMission;
    internal const string Intro = "dlg_lv001_dn4";
    internal const string Outro = "dlg_lv001_dn6";
    internal const ulong Tassia = 80066;

    internal static bool IsAcceptance(string dialog, IReadOnlyList<string> trunks, string scene,
        bool storyGateCompleted, MissionConfigLoader catalog) =>
        scene == Map && dialog == Intro &&
        trunks.Contains("dlg_lv001_dn4_1_7", StringComparer.Ordinal) &&
        storyGateCompleted && HasAuthoredEntry(catalog);

    internal static bool HasAuthoredEntry(MissionConfigLoader catalog) =>
        catalog.Get(Mission) is { EpisodeId: "episode_sid_2", MissionType: 1, AcceptMode: 2 } mission &&
        mission.ProgressionQuests is
        [
            { QuestId: Collect, Objectives: [{ Condition: { Type: "CombineCondition", ConditionId: "6de90aae", SubConditions.Count: 5 } }] },
            { QuestId: Report, Objectives: [{ Condition: { Type: "CheckTalkFinish", DialogId: Outro } }] }
        ];

    internal static bool MatchesBook(string scene, ulong id) => (scene, id) is
        (Map, 80016) or ("map01_lv002", 50047) or ("map01_lv003", 30025) or ("map01_lv005", 120025) or ("map01_lv006", 80032);

    internal static bool IsBook(string scene, LvInteractive? actor) =>
        actor is { EntityDataIdKey: "int_trigger_narrative_uber" } && MatchesBook(scene, actor.LevelLogicId);
}
