using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class QuestOwnershipTests
{
    [Fact]
    public void SharedFactoryQuest_UsesTheAcceptedMissionsOwnSetupEvidence()
    {
        const string quest = "mission_fac_e2m2_1#1";
        const string successor = "mission_fac_e2m2_1#2";
        const string current = "mission_fac_e2m201";
        const string alternate = "mission_fac_e2m2_1";
        const string scene = "map01_lv001";
        var catalog = new MissionConfigLoader();
        var messages = new List<(string Level, string Message)>();
        catalog.LoadFromAssetsRoot(LevelDataLoader.ResolveAssetsRoot(), (level, _, message) => messages.Add((level, message)));
        var manager = new MissionManager();

        Assert.Contains(messages, entry => entry.Level == "INFO" && entry.Message.Contains($"'{quest}'", StringComparison.Ordinal));
        Assert.DoesNotContain(messages, entry => entry.Level == "WARN" && entry.Message.Contains($"'{quest}'", StringComparison.Ordinal));
        Assert.Null(catalog.GetQuestOwner(quest));
        manager.LoadFromSave(StoryNpcTrackingTests.At(alternate, quest), catalog);
        Assert.Equal(alternate, manager.ResolveQuestOwner(quest, catalog)!.MissionId);
        Assert.False(manager.ReconcilePresentationStages(scene, catalog, null).HasAnyChange);

        var save = StoryNpcTrackingTests.At(current, quest);
        save.Missions.Add(new() { MissionId = alternate, MissionState = 2 });
        manager.LoadFromSave(save, catalog);
        Assert.False(manager.ReconcilePresentationStages(scene, catalog, null).HasAnyChange);

        save.Missions.Single(m => m.MissionId == alternate).MissionState = 3;
        manager.LoadFromSave(save, catalog);
        Assert.False(manager.ReconcilePresentationStages("map01_lv005", catalog, null).HasAnyChange);
        var transition = manager.ReconcilePresentationStages(scene, catalog, null);
        Assert.Contains(transition.StateUpdates, update => update.QuestId == quest && update.QuestState == 3);
        Assert.Contains(transition.StateUpdates, update => update.QuestId == successor && update.QuestState == 2);
        Assert.False(manager.ActiveQuests[successor].Objectives["0dcf8abb"].IsComplete);
        Assert.Empty(transition.CompletedRewardIds);
        Assert.False(manager.ReconcilePresentationStages(scene, catalog, null).HasAnyChange);
    }

    [Fact]
    public void EveryCatalogQuest_ResolvesThroughDeclaredOwner_RegardlessOfIdFormat()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var groups = tables.Missions.All.SelectMany(m => m.Quests.Select(q => (m, q))).GroupBy(p => p.q.QuestId).ToList();
        Assert.True(groups.Count(g => !g.Key.Contains("_q#", StringComparison.Ordinal)) > 100);
        foreach (var group in groups)
        {
            if (group.Count() > 1) { Assert.Null(tables.Missions.GetQuestOwner(group.Key)); continue; }
            var pair = group.Single();
            Assert.Same(pair.m, tables.Missions.GetQuestOwner(pair.q.QuestId));
            Assert.Same(pair.q, tables.Missions.GetQuest(pair.q.QuestId));
        }
        Assert.Null(tables.Missions.GetQuestOwner("mission_mai_e1m7_q999999"));
    }

    [Theory]
    [InlineData("mission_mai_e1m6", "mission_mai_e1m6_q#680ddd", "mission_mai_e1m6_q#5b7f97", "map01_lv002")]
    [InlineData("mission_mai_e1m7", "mission_mai_e1m7_q0", "mission_mai_e1m7_q1", "map01_lv002")]
    [InlineData("mission_mai_e1m8", "mission_mai_e1m8_q#f88e35", "mission_mai_e1m8_q#5a8fff", "map01_lv002")]
    [InlineData("mission_mai_e2m3", "mission_mai_e2m3_q0", "mission_mai_e2m3_q1", "map01_lv005")]
    [InlineData("mission_mai_e1m9", "mission_mai_e1m9_q#680dde", "mission_mai_e1m9_q#cf0c57", "map01_lv001")]
    [InlineData("mission_mai_e2m5", "mission_mai_e2m5_q#01", "mission_mai_e2m5_q#02", "map01_lv006")]
    public void SourceVerifiedSetup_AdvancesAcrossMaps_WithoutCompletingRealDialogOrDestination(
        string missionId, string entry, string next, string scene)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        Assert.True(tables.Missions.EntryEvidence.Entries.Count >= 3);
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(missionId, entry), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("wrong-map", tables.Missions, null).HasAnyChange);
        var result = manager.ReconcilePresentationStages(scene, tables.Missions, null);
        Assert.True(manager.IsQuestProcessing(next));
        Assert.True(manager.IsQuestCompletedOrPassed(entry, tables.Missions));
        Assert.Contains(result.StateUpdates, s => s.QuestId == next && s.QuestState == 2);
        Assert.All(manager.ActiveQuests[next].Objectives.Values, o => Assert.False(o.IsComplete));
        Assert.Empty(result.CompletedRewardIds);
        Assert.False(manager.ReconcilePresentationStages(scene, tables.Missions, null).HasAnyChange);
        if (missionId == "mission_mai_e1m7")
        {
            Assert.Contains("ma_e1m7_01", manager.GetRequiredMissionAreaIds(tables.Missions, scene));
            Assert.NotNull(levels.GetScene(scene)!.FindInteractiveByMissionArea("ma_e1m7_01"));
            Assert.False(manager.EvaluateDialogConditions("unrelated-dialog", tables.Missions, null).HasAnyChange);
        }
        if (missionId == "mission_mai_e1m9")
        {
            Assert.Contains(40035UL, manager.GetRequiredTrackingEntityIds(tables.Missions, scene, levels.GetScene(scene)!));
            var reload = new MissionManager(); reload.LoadFromSave(manager.ExportSave(), tables.Missions);
            Assert.True(reload.IsQuestProcessing(next));
            Assert.False(reload.ReconcilePresentationStages(scene, tables.Missions, null).HasAnyChange);
            Assert.False(reload.EvaluateDialogConditions("unrelated-dialog", tables.Missions, null).HasAnyChange);
            Assert.False(reload.ActiveQuests[next].Objectives["af609050"].IsComplete);
        }
    }

    [Fact]
    public void NonHashQuest_GetsEnemyRequirements_DialogProgressionAndCompletedStateAfterReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q6"), tables.Missions);
        Assert.Contains(975UL, manager.GetRequiredEnemyIds(tables.Missions, "map01_lv002"));
        Assert.Empty(manager.GetRequiredEnemyIds(tables.Missions, "map01_lv001"));
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q1"), tables.Missions);
        var update = manager.EvaluateDialogConditions("dlg_e1m7q1", tables.Missions, null);
        Assert.Contains(update.StateUpdates, q => q.QuestId == "mission_mai_e1m7_q1" && q.QuestState == 3);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m7_q2"));
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.True(restored.IsQuestCompletedOrPassed("mission_mai_e1m7_q1", tables.Missions));
        Assert.False(restored.IsQuestCompletedOrPassed("mission_mai_e1m7_q6", tables.Missions));
    }

    [Fact]
    public void AmbiguousOrUnknownOwnerAndStaleEvidence_FailClosed()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-quest-owner-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "config"));
        try
        {
            File.WriteAllText(Path.Combine(root, "config", "missions_catalog.json"), """
                {"Missions":{"owner-a":{"Quests":[{"QuestId":"arbitrary-shared","Objectives":[]}]},
                "owner-b":{"Quests":[{"QuestId":"arbitrary-shared","Objectives":[]},
                {"QuestId":"not-prefixed-by-owner","AutoSucceed":true,"Objectives":[]}]}}}
                """);
            var catalog = new MissionConfigLoader(); var warnings = new List<string>();
            catalog.LoadFromAssetsRoot(root, (_, _, message) => warnings.Add(message));
            Assert.Null(catalog.GetQuestOwner("arbitrary-shared"));
            Assert.Equal("owner-b", catalog.GetQuestOwner("not-prefixed-by-owner")!.MissionId);
            var manager = new MissionManager();
            manager.LoadFromSave(StoryNpcTrackingTests.At("owner-a", "arbitrary-shared"), catalog);
            Assert.Equal("owner-a", manager.ResolveQuestOwner("arbitrary-shared", catalog)!.MissionId);
            manager.LoadFromSave(new() { Missions = [new() { MissionId = "owner-a", MissionState = 2 },
                new() { MissionId = "owner-b", MissionState = 2 }] }, catalog);
            Assert.Null(manager.ResolveQuestOwner("arbitrary-shared", catalog));
            Assert.Empty(catalog.EntryEvidence.Entries);
            Assert.Contains(warnings, w => w.Contains("stale", StringComparison.Ordinal));
            Assert.Contains(warnings, w => w.Contains("Ambiguous", StringComparison.Ordinal));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
