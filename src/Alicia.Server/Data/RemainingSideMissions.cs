namespace Alicia.Server.Data;

internal static class RemainingSideMissions
{
    internal const string Hub = "map01_lv001";
    internal const string Pass = "map01_lv002";
    internal const string Park = "map01_lv005";
    internal const string Chasm = "map01_lv006";

    internal const string Duty = "mission_sid_e1m1";
    internal const string DutyInspect = Duty + "_q#692061";
    internal const string DutyMoveCarriage = Duty + "_q#245467";
    internal const string DutyReport = Duty + "_q#20c10c";
    internal const string Trader = "mission_sid_e1m4";
    internal const string Warehouse = "mission_sid_e1m9";
    internal const string WarehouseInspection = Warehouse + "_q#03";
    internal const string Memento = "mission_sid_e2m9";
    internal const string Trust = "mission_sid_e2m10";
    internal const string TrustSetup = Trust + "_q#init";
    internal const string TrustFindKenny = Trust + "_q#1";
    internal const string Box = "mission_sid_e2m202";
    internal const string TraderBattle = Trader + "#q0";
    internal const string TraderFind = Trader + "#q1";
    internal const string Headpiece = "item_quest_e2m5_headdress";
    internal const string TrustPrerequisite = "mai_e2m2_q#2_sid";
    internal const string WarehousePrerequisite = "mission_mai_e1m9_q#6049a3";

    private static readonly Dictionary<string, string> DialogTrunks = new(StringComparer.Ordinal)
    {
        ["0f79633a"] = "dlg_e1m41q1_13",
        ["cfbcbca3"] = "dlg_e1m41q2_12",
        ["3cacd314"] = "dlg_side1m1q2_7",
        ["4c459e98"] = "dlg_side1m9q1a_004",
        ["b6b06ea7"] = "dlg_side1m9q1a_004",
        ["42def17b"] = "dlg_side1m9q1b_003",
        ["535a715e"] = "dlg_side1m9q10_006",
        ["51ee03bb"] = "dlg_e2m2q4_007",
        ["f5cdd7ca"] = "dlg_e2m5q22_010",
        ["3afe5e30"] = "dlg_side2m202_026a",
        ["e23b0ea9"] = "dlg_side2m202_054a",
        ["21a31416"] = "dlg_side2m202_054",
        ["edb81fe7"] = "dlg_side2m202_054a",
        ["70f67583"] = "dlg_side2m202_054",
        ["58cec669"] = "dlg_side2m202_054a",
        ["3a528352"] = "dlg_side2m202_054",
        ["249120fd"] = "dlg_side2m202_054a",
        ["e656ceb2"] = "dlg_side2m202_009a"
    };

    internal static bool OwnsMission(string id) => id is Duty or Trader or Warehouse or Memento or Trust or Box;

    internal static bool OwnsQuest(string id) =>
        id.StartsWith(Duty + "_q#", StringComparison.Ordinal) || id.StartsWith(Trader + "#q", StringComparison.Ordinal) ||
        id.StartsWith("mission_fac_e2m5#", StringComparison.Ordinal) ||
        id.StartsWith(Warehouse + "_q#", StringComparison.Ordinal) || id.StartsWith(Memento + "_q#", StringComparison.Ordinal) ||
        id.StartsWith(Trust + "_q#", StringComparison.Ordinal) || id.StartsWith(Box + "_q#", StringComparison.Ordinal);

    internal static bool ConfirmDialog(ConditionDefinition condition, IReadOnlyList<string>? trunks) =>
        !DialogTrunks.TryGetValue(condition.ConditionId, out string? trunk) ||
        trunks?.Contains(trunk, StringComparer.Ordinal) == true;

    internal static bool UsesPersistedKills(string quest) => quest == Trader + "#q0_0" ||
        quest is Warehouse + "_q#04" or Warehouse + "_q#05" or Warehouse + "_q#06";

    internal static string? DialogEntry(string dialog, string? scene, IReadOnlyList<string> trunks) => (scene, dialog) switch
    {
        (Hub, "dlg_side1m1q1") when trunks.Contains("dlg_side1m1q1_11") => Duty,
        (Hub, "dlg_side1m9q0") when trunks.Contains("dlg_side1m9q1a_004") => Warehouse,
        _ => null
    };

    internal static bool IsPresentation(string scene, string quest) => (scene, quest) switch
    {
        (Hub, Duty + "_q#945c67" or Duty + "_q#115d40" or Duty + "_q#a58266" or
            Duty + "_q#f5325a" or Duty + "_q#2d6542" or
            Warehouse + "_q#04.1" or Warehouse + "_q#06.1") => true,
        (Chasm, Memento + "_q#0") => true,
        (Park, Box + "_q#default") => true,
        (Pass, Trader + "#q0_2") => true,
        (Hub, "mission_fac_e2m5#3") => true,
        _ => false
    };

    internal static void ApplyRoutes(MissionConfigLoader catalog)
    {
        if (catalog.GetQuest(TrustPrerequisite)?.Objectives.SingleOrDefault()?.Condition is
            { Type: "CheckTalkFinish", ConditionId: "51ee03bb", DialogId: "dlg_e2m2q4" } borrell)
            borrell.SceneId = Park;

        Apply(Duty, Hub, "_q#", ["945c67", "04b98f", "20c10c"],
            [("692061", "945c67"), ("245467", "945c67"), ("d646f3", "945c67"), ("a42ad6", "945c67"),
             ("7dc232", "945c67"), ("2fb929", "945c67"), ("115d40", "d646f3"),
             ("a58266", "a42ad6"), ("f5325a", "7dc232"), ("2d6542", "2fb929")]);

        Apply(Trader, Pass, "#", ["q996", "q0", "q1", "q2", "!mission_fac_e2m5#1", "!mission_fac_e2m5#2", "!mission_fac_e2m5#3"],
            [("q0_0", "q996"), ("q0_1", "q996"), ("q0_2", "q0_0")]);

        Apply(Warehouse, Hub, "_q#", ["00", "01", "02", "03", "04", "05", "05.5", "06", "07"],
            [("00.1", "00"), ("01.1", "01"), ("02.1", "01"), ("02.2", "02"), ("02.3", "02"),
             ("03.1", "03"), ("03.2", "03"), ("04.1", "04"), ("04.2", "04"), ("05.1", "05"),
             ("05.2", "05"), ("06.1", "06")]);

        Apply(Memento, Chasm, "_q#", ["0", "1", "3"], []);
        Apply(Trust, Hub, "_q#", ["init", "1", "2", "4"], [("3", "2")]);
        Apply(Box, Park, "_q#", ["default", "01", "02", "03", "04", "05"],
            [("01.1", "default"), ("01.2", "default"), ("01.3", "default"), ("05.1", "04")]);

        void Apply(string id, string scene, string separator, string[] main, (string Quest, string After)[] branches)
        {
            if (catalog.Get(id) is not { MissionType: 1, AcceptMode: 2 } mission ||
                !string.IsNullOrEmpty(mission.SceneId) && mission.SceneId != scene) return;
            string QuestId(string suffix) => suffix.StartsWith('!') ? suffix[1..] : id + separator + suffix;
            var route = new MissionRouteDefinition
            {
                MissionId = id,
                Provenance = "Reviewed mission export and managed-reference action maps.",
                MainQuestIds = main.Select(QuestId).ToList(),
                Branches = branches.Select(entry => new MissionRouteDefinition.Branch
                {
                    QuestId = QuestId(entry.Quest), StartAfterQuestId = QuestId(entry.After),
                    Rationale = "Authored side condition or presentation."
                }).ToList()
            };
            if (!route.IsValidFor(mission)) return;
            mission.SceneId = scene;
            mission.Route = route;
            foreach (var objective in mission.Quests.SelectMany(quest => quest.Objectives))
                SetConditionScene(objective.Condition, scene);

            if (id == Duty && catalog.GetQuest(Duty + "_q#04b98f")?.Objectives is
                [{ Condition.SubConditions: { Count: 4 } finds } collection])
                foreach (var find in finds)
                    if (find is { Type: "CheckInteractiveBool", TargetId: > 0 and var actor })
                        collection.Tracking.Add(new() { Type = "EntityTrackingInfo", SceneId = Hub, EntityId = (ulong)actor });
        }
    }

    private static void SetConditionScene(ConditionDefinition? condition, string scene)
    {
        if (condition == null) return;
        if (condition.Type is "CheckTalkFinish" or "KillSpecificEnemy" && string.IsNullOrEmpty(condition.SceneId))
            condition.SceneId = scene;
        foreach (var child in condition.SubConditions) SetConditionScene(child, scene);
    }
}
