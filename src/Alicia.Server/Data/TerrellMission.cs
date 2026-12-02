namespace Alicia.Server.Data;

internal static class TerrellMission
{
    internal const string Mission = "mission_sid_e2m5";
    internal const string PlantMission = "mission_sid_e2m501";
    internal const string Map = "map01_lv005";
    internal const string Setup = Mission + "_q#00";
    internal const string Follow = Mission + "_q#10";
    internal const string PlantSetup = PlantMission + "_q#00";
    internal const string Collect = PlantMission + "_q#10";
    internal const string WaitForTerrell = PlantMission + "_q#20";
    internal const int PatrolOwner = 50022;
    internal static readonly int[] DiscoveryScripts = [140002, 140004, 140005];

    internal static bool IsAvailable(MissionConfigLoader catalog) =>
        catalog.Get(Mission)?.Route != null && catalog.Get(PlantMission)?.Route != null;

    internal static bool IsAcceptance(string dialog, IReadOnlyList<string> trunks, string scene, MissionConfigLoader catalog) =>
        scene == Map && IsAvailable(catalog) && (dialog == "dlg_lv005_Dn15_3" ||
            dialog is "dlg_lv005_Dn15" or "dlg_lv005_Dn15_2" &&
            trunks.Any(trunk => trunk is "dlg_lv005_Dn16_08" or "dlg_lv005_Dn16_10" or "dlg_lv005_Dn16_06_2"));

    internal static bool OwnsQuest(string questId) =>
        questId.StartsWith(Mission + "_q#", StringComparison.Ordinal) ||
        questId.StartsWith(PlantMission + "_q#", StringComparison.Ordinal);

    internal static bool UsesDiscoveryState(string questId) =>
        questId is Follow + "_1" or Follow + "_2" or Follow + "_3";

    internal static bool IsPlantCheck(string questId) =>
        questId is Collect or Collect + "_1" or Collect + "_2" or Collect + "_3";

    internal static bool IsPresentation(string questId) => questId is Setup or PlantSetup or
        Collect + "_1_1" or Collect + "_2_1" or Collect + "_3_1" or
        Follow + "_100_1" or Follow + "_200_1" or Follow + "_300_1" or
        Follow + "_4_1" or Follow + "_5_1" or Follow + "_6_1" or Follow + "_7_1" or
        Follow + "_8_1" or Follow + "_9_1" or Follow + "_10_1";

    // Source mission_sid_e2m5 declares six setup helpers and seven mutually
    // exclusive HUD predicates with no objective text. Its sole substantive
    // stage uses the three original collection checks from mission_sid_e2m501.
    internal static void ApplyRoutes(MissionConfigLoader catalog)
    {
        if (catalog.Get(Mission) is not { SceneId: Map, MissionType: 1, AcceptMode: 2 } mission ||
            catalog.Get(PlantMission) is not { SceneId: Map, MissionType: 4, AcceptMode: 2 } plants)
            return;

        var terrellRoute = new MissionRouteDefinition
        {
            MissionId = Mission, MainQuestIds = [Setup, Follow],
            Provenance = "Original mission_sid_e2m5 quest dictionary, objective targets and QuestSetObjectiveHUD actions.",
        };
        var plantRoute = new MissionRouteDefinition
        {
            MissionId = PlantMission, MainQuestIds = [PlantSetup, Collect, WaitForTerrell],
            Provenance = "Original mission_sid_e2m501 setup, three plant pairs and Terrell succeed-ID gate.",
        };
        for (int pair = 1; pair <= 3; pair++)
        {
            Add(terrellRoute, Follow + "_" + pair, Setup, "Original discovery property.");
            string monitor = Follow + "_" + pair * 100;
            Add(terrellRoute, monitor, Setup, "Watches the corresponding discovery check.", serverOnly: true);
            Add(terrellRoute, monitor + "_1", monitor, "Updates the corresponding HUD objective.");
            string plantCheck = Collect + "_" + pair;
            Add(plantRoute, plantCheck, PlantSetup, "Original plant pair.");
            Add(plantRoute, plantCheck + "_1", plantCheck, "Actionless acknowledgement of the collected pair.");
        }
        for (int index = 4; index <= 10; index++)
        {
            string monitor = Follow + "_" + index;
            Add(terrellRoute, monitor, Setup, "Original combination of the three discovery states.", serverOnly: true);
            Add(terrellRoute, monitor + "_1", monitor, "Runs the original HUD action for this combination.");
        }

        if (!terrellRoute.IsValidFor(mission) || !plantRoute.IsValidFor(plants)) return;
        mission.Route = terrellRoute;
        plants.Route = plantRoute;
    }

    private static void Add(MissionRouteDefinition route, string quest, string start, string rationale, bool serverOnly = false) =>
        route.Branches.Add(new MissionRouteDefinition.Branch
        {
            QuestId = quest, StartAfterQuestId = start, ServerConditionOnly = serverOnly, Rationale = rationale
        });
}
