using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionRouteTests
{
    private const string Mission = "mission_mai_e1m7";
    private const string Scene = "map01_lv002";
    private static string Q(string suffix) => Mission + "_q" + suffix;
    private static RoleBaseInfo Role => new() { SceneName = Scene };
    private static Dictionary<string, DynamicParameter> Enabled(string key, bool value) => new()
    { [key] = new() { ValueType = 1, RealType = 1, ValueBoolList = [value] } };

    [Fact]
    public void RestoredRoute_RequiresRealEarlyKills_BossSurvivorsChestExit_ThenAcceptsNextMission()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var catalog = tables.Missions;
        var manager = new MissionManager(); manager.AcceptMission(Mission, catalog, Role);
        manager.ReconcilePresentationStages(Scene, catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("1")));
        manager.EvaluateEnemyKilledConditions(Scene, 959, catalog, Role); // Before activation: no credit.
        manager.EvaluateDialogConditions("dlg_e1m7q1", catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("2")));
        Assert.Equal(0, manager.ActiveQuests[Q("2")].Objectives["f62f118a"].Values["f62f118a"]);
        manager.EvaluateAreaEnteredConditions(Scene, "ma_e1m7_05", catalog, Role);
        Assert.False(manager.IsQuestProcessing(Q("6"))); // Walking ahead cannot bypass the fight.
        ulong[] camp = [482, 959, 960, 964, 965];
        Assert.All(camp, id => Assert.Contains(levels.GetScene(Scene)!.Enemies, e => e.LevelLogicId == id));
        foreach (ulong id in camp.Take(4)) manager.EvaluateEnemyKilledConditions(Scene, id, catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("2")));
        manager.EvaluateEnemyKilledConditions(Scene, camp[^1], catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("3")));
        Assert.True(manager.IsQuestCompletedOrPassed(Q("2"), catalog));
        foreach (string stage in new[] { "03", "04", "05" })
            manager.EvaluateAreaEnteredConditions(Scene, "ma_e1m7_" + stage, catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("6")));
        manager.EvaluateEnemyKilledConditions(Scene, 975, catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("7")));
        Assert.False(manager.ReconcilePresentationStages(Scene, catalog, Role).HasAnyChange);
        manager.EvaluateDialogConditions("dlg_e1m7q7", catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("8")));
        Assert.False(manager.IsQuestProcessing(Q("10")));
        Assert.False(manager.ActiveQuests[Q("8")].Objectives["bcbf2e44"].IsComplete);
        manager.EvaluateAreaEnteredConditions(Scene, "ma_e1m7_08", catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("10")));
        Assert.False(manager.ActiveQuests[Q("10")].Objectives["5752813a"].IsComplete);
        Assert.Contains(1056UL, manager.GetRequiredTrackingEntityIds(catalog, Scene, levels.GetScene(Scene)!));
        manager.EvaluateInteractiveConditions(Scene, 1056, _ => Enabled("is_collected", true), catalog, Role);
        Assert.True(manager.IsQuestProcessing(Q("11")));
        Assert.False(manager.HasMission("mission_mai_e1m8"));
        Assert.False(manager.EvaluateDialogConditions("unrelated", catalog, Role).HasAnyChange);
        var exit = manager.EvaluateDialogConditions("dlg_e1m7q9", catalog, Role);
        Assert.Equal(3, manager.ActiveMissions[Mission].MissionState);
        Assert.Single(exit.CompletedRewardIds, "reward_mission_main_e1m7");
        Assert.Contains(exit.NewlyAcceptedMissions, m => m.MissionId == "mission_mai_e1m8");
        Assert.DoesNotContain(manager.ActiveQuests.Values, q => q.QuestState == 2 && q.QuestId.StartsWith(Mission, StringComparison.Ordinal));
        manager.ReconcilePresentationStages(Scene, catalog, Role);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m8_q#5a8fff"));
        Assert.False(manager.ActiveQuests["mission_mai_e1m8_q#5a8fff"].Objectives["59087d30"].IsComplete);
        Assert.Contains(40041UL, manager.GetRequiredTrackingEntityIds(catalog, Scene, levels.GetScene(Scene)!));
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m7q9", catalog, Role).HasAnyChange);
    }

    [Fact]
    public void HiddenContent_IsActivatedByItsOwnCondition_DoesNotAdvanceMainQuest_AndPersists()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var catalog = tables.Missions;
        var manager = new MissionManager(); manager.AcceptMission(Mission, catalog, Role);
        manager.ReconcilePresentationStages(Scene, catalog, Role);
        string observer = Q("#70ce10");
        Assert.True(manager.IsQuestProcessing(observer));
        Assert.DoesNotContain(observer, manager.BuildSyncMissionPacket().CurQuests.Keys); // No blank HUD stage.
        var restored = new MissionManager(); restored.LoadFromSave(manager.ExportSave(), catalog);
        Assert.DoesNotContain(observer, restored.BuildSyncMissionPacket().CurQuests.Keys);
        var dialogue = restored.EvaluateDialogConditions("dlg_e1m7q1", catalog, Role);
        Assert.Contains(dialogue.StateUpdates, q => q.QuestId == observer && q.QuestState == 3);
        Assert.True(restored.IsQuestCompletedOrPassed(observer, catalog));
        Assert.True(restored.IsQuestProcessing(Q("2_1")));
        Assert.True(restored.IsQuestProcessing(Q("2")));
        Assert.False(restored.IsQuestCompletedOrPassed(Q("3"), catalog)); // Side quests are not a main-path ordinal.
        Assert.False(restored.IsQuestProcessing(Q("2_2")));
        Assert.False(restored.EvaluateInteractiveConditions(Scene, 1027, _ => Enabled("is_enabled", false), catalog, Role).HasAnyChange);
        var enabled = restored.EvaluateInteractiveConditions(Scene, 1027, _ => Enabled("is_enabled", true), catalog, Role);
        Assert.Contains(enabled.StateUpdates, q => q.QuestId == Q("2_2") && q.QuestState == 2);
        Assert.True(restored.IsQuestProcessing(Q("2")));
        Assert.Equal(0, restored.ActiveQuests[Q("2")].Objectives["f62f118a"].Values["f62f118a"]);
        Assert.False(restored.ReconcilePresentationStages(Scene, catalog, Role).HasAnyChange); // Native wait/radio stays intact.
        var reloaded = new MissionManager(); reloaded.LoadFromSave(restored.ExportSave(), catalog);
        Assert.True(reloaded.IsQuestCompletedOrPassed(Q("2_1"), catalog));
        Assert.True(reloaded.IsQuestProcessing(Q("2_2")));
        Assert.True(reloaded.IsQuestProcessing(Q("2")));
        Assert.False(reloaded.EvaluateInteractiveConditions(Scene, 1027, _ => Enabled("is_enabled", true), catalog, Role).HasAnyChange);
    }

    [Fact]
    public void RouteValidation_RejectsDroppedContent_UnknownIdsAndBranchCycles()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var mission = tables.Missions.Get(Mission)!;
        var route = Assert.IsType<MissionRouteDefinition>(mission.Route);
        Assert.True(route.IsValidFor(mission));
        Assert.Equal(14, mission.Quests.Count); // Source dictionary preserved, not sorted/rewritten.
        Assert.Equal(Q("3"), mission.Quests[2].QuestId);
        Assert.Equal(Q("2"), mission.ProgressionQuests[2].QuestId);
        Assert.False(new MissionRouteDefinition { MissionId = Mission, Provenance = "test", MainQuestIds = route.MainQuestIds }.IsValidFor(mission));
        Assert.False(new MissionRouteDefinition { MissionId = Mission, Provenance = "test", MainQuestIds = [.. route.MainQuestIds, "unknown"], Branches = route.Branches }.IsValidFor(mission));
        Assert.False(new MissionRouteDefinition { MissionId = Mission, Provenance = "test", MainQuestIds = route.MainQuestIds,
            Branches = route.Branches.Select(b => new MissionRouteDefinition.Branch { QuestId = b.QuestId, StartAfterQuestId = b.QuestId, Rationale = "cycle" }).ToList() }.IsValidFor(mission));
    }
}
