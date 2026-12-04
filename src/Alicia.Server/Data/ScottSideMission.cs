namespace Alicia.Server.Data;

internal static class ScottSideMission
{
    internal const string Mission = "mission_sid_e2m8";
    internal const string Map = "map01_lv003";
    internal const string StoryGate = "mission_mai_e2m1";
    internal const string Intro = "dlg_lv003_Dn1";
    internal const string Outro = "dlg_lv003_Dn2";
    internal const string Setup = Mission + "_q#0";
    internal const string Collect = Mission + "_q#10";
    internal const string Report = Mission + "_q#20";
    internal const string SubmitChips = Collect + "_1";
    internal const string SubmitLetter = Collect + "_2";
    internal const ulong Scott = 10044;

    // Managed references from mission_sid_e2m8.tail, in objective order.
    private static readonly (ulong Actor, int Item, string MainCondition, string HiddenCondition)[] Finds =
    [
        (30012, 1, "d6233a1b", "860e3836"),
        (30024, 3, "09f1f9fb", "9129b41e"),
        (30017, 2, "77b933d7", "ba6db081")
    ];

    internal static bool UsesAuthoredEvents(string quest) => quest.StartsWith(Mission + "_q#", StringComparison.Ordinal);
    internal static bool IsSubmit(string quest) => quest is SubmitChips or SubmitLetter;
    internal static bool IsAvailable(MissionConfigLoader catalog) => catalog.Get(Mission)?.Route is not null;

    internal static bool IsAcceptance(string dialog, IReadOnlyList<string> trunks, string scene,
        bool storyGateCompleted, MissionConfigLoader catalog) =>
        scene == Map && string.Equals(dialog, Intro, StringComparison.OrdinalIgnoreCase) &&
        trunks.Contains("dlg_lv003_dn1_10", StringComparer.Ordinal) &&
        storyGateCompleted && IsAvailable(catalog);

    internal static bool IsPresentation(string quest) => quest is Setup or
        Collect + "_3_1" or Collect + "_4_1" or Collect + "_5_1";

    internal static bool IsFind(string scene, LvInteractive? actor) => scene == Map &&
        actor is { EntityDataIdKey: "int_trigger_narrative_uber" } && Finds.Any(find => find.Actor == actor.LevelLogicId);

    internal static RewardDef? ResolveFindReward(TableAssetsLoader tables, LvInteractive actor)
    {
        int number = Finds.FirstOrDefault(find => find.Actor == actor.LevelLogicId).Item;
        if (number == 0) return null;
        string key = FormattableString.Invariant($"reward_item_pack_003_chips_{number}");
        string item = FormattableString.Invariant($"item_003_chips_{number}");
        return actor.Properties.FirstOrDefault(p => p.Key == "key")?.Value?.ValueArray.FirstOrDefault()?.ValueString == key &&
            tables.Rewards.TryGetValue(key, out var reward) && reward.ItemBundles is [{ Count: 1 } bundle] && bundle.Id == item
            ? reward : null;
    }

    internal static void ApplyRoute(MissionConfigLoader catalog)
    {
        if (catalog.Get(Mission) is not { SceneId: Map, MissionType: 1, AcceptMode: 2 } mission ||
            catalog.GetQuest(Setup) is not { AutoSucceed: true, NextHiddenQuestNum: 5, Objectives.Count: 0 }) return;

        var route = new MissionRouteDefinition
        {
            MissionId = Mission,
            MainQuestIds = [Setup, Collect, Report],
            Provenance = "Original mission_sid_e2m8 managed references and Scott's two dialog submit branches."
        };
        AddBranch(SubmitChips, Setup, "Scott consumes the two chips.");
        AddBranch(SubmitLetter, Setup, "Scott consumes the letter.");
        for (int i = 0; i < Finds.Length; i++)
        {
            string hidden = Collect + "_" + (i + 3);
            AddBranch(hidden, Setup, "Original collection check for this find.");
            AddBranch(hidden + "_1", hidden, "Original nonblocking radio for this find.");
        }
        if (!route.IsValidFor(mission)) return;

        var collect = mission.Quests.Single(q => q.QuestId == Collect);
        var report = mission.Quests.Single(q => q.QuestId == Report);
        var chipSubmit = mission.Quests.Single(q => q.QuestId == SubmitChips);
        var letterSubmit = mission.Quests.Single(q => q.QuestId == SubmitLetter);
        var discoveries = Enumerable.Range(3, 3).Select(i => mission.Quests.Single(q => q.QuestId == Collect + "_" + i)).ToArray();
        if (collect.Objectives.Count != 3 || new[] { report, chipSubmit, letterSubmit }.Concat(discoveries)
            .Any(q => q.Objectives.Count != 1) || new[] { collect, report, chipSubmit, letterSubmit }.Concat(discoveries)
            .Any(q => q.Objectives.Any(o => o.Condition != null))) return;

        Replace(report, 0, new() { Type = "CheckTalkFinish", ConditionId = "21fcec4e", DialogId = Outro, SceneId = Map });
        // The two submit nodes belong to Scott's dialogue. Their exported tracker
        // points at another NPC on a different map; bind the runtime objectives to Scott.
        Replace(chipSubmit, 0, new() { Type = "CheckQuestSubmitItem", ConditionId = "4371b520", SubmitId = "submit_003_chips", SceneId = Map }, trackScott: true);
        Replace(letterSubmit, 0, new() { Type = "CheckQuestSubmitItem", ConditionId = "81a4a76d", SubmitId = "submit_003_chips_3", SceneId = Map }, trackScott: true);
        for (int i = 0; i < Finds.Length; i++)
        {
            var find = Finds[i];
            Replace(collect, i, CollectionCondition(find.Actor, find.MainCondition));
            Replace(discoveries[i], 0, CollectionCondition(find.Actor, find.HiddenCondition));
        }
        mission.Route = route;

        void AddBranch(string quest, string after, string rationale) =>
            route.Branches.Add(new() { QuestId = quest, StartAfterQuestId = after, Rationale = rationale });
    }

    private static ConditionDefinition CollectionCondition(ulong actor, string id) => new()
    {
        Type = "CheckInteractiveBool", ConditionId = id, SceneId = Map,
        TargetId = (int)actor, PropertyKey = "is_collected", TargetBool = true
    };

    private static void Replace(QuestDefinition quest, int index, ConditionDefinition condition, bool trackScott = false)
    {
        var original = quest.Objectives[index];
        if (index == 0) quest.ObjectiveKeys.Clear();
        quest.ObjectiveKeys.Add(condition.ConditionId);
        quest.Objectives[index] = new()
        {
            Condition = condition, ProgressType = original.ProgressType, DescriptionKey = original.DescriptionKey,
            Tracking = trackScott
                ? [new() { Type = "NPCTrackingInfo", SceneId = Map, NpcId = "npc_0043_scout_g01_i011" }]
                : original.Tracking
        };
    }
}
