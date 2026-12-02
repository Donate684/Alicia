using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class CompositeObjectiveTests
{
    [Theory]
    [InlineData("02c38898")]
    [InlineData("eefdda6c")]
    public void JumpCore_ClientChildReport_CompletesOriginalOrAndShowsNextStage(string child)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#10-2"), tables.Missions);
        var result = manager.ApplyObjectiveOps("mission_mai_e1m5_q#10-2",
            [new() { ConditionId = child, Value = 1 }], tables.Missions, null);
        var objective = Assert.Single(result.ReplyObjectiveUpdate!.QuestObjectives);
        Assert.Equal("d1f4af52", objective.ConditionId);
        Assert.True(objective.IsComplete);
        Assert.Equal(1, objective.Values[child]);
        Assert.Contains(result.StateUpdates, q => q.QuestId == "mission_mai_e1m5_q#11" && q.QuestState == 2);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#11"));
        Assert.False(manager.ApplyObjectiveOps("mission_mai_e1m5_q#10-2",
            [new() { ConditionId = child, Value = 1 }], tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public void NestedAnd_AccumulatesDistinctChildrenAcrossSave_UnknownAndRepeatedIdsCannotCompleteIt()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var definition = tables.Missions.Get("mission_mai_e1m5")!.Quests.Single(q => q.OrdinalKey == "10-2");
        definition.Objectives.Clear();
        definition.Objectives.Add(new() { Condition = new() { Type = "CombineCondition", ConditionId = "d1f4af52", PropertyKey = "{0} and {1}",
            SubConditions = [new() { Type = "ReachDestination", ConditionId = "a" },
                new() { Type = "CombineCondition", ConditionId = "nested", PropertyKey = "{0} or {1}",
                    SubConditions = [new() { Type = "ReachDestination", ConditionId = "b" }, new() { Type = "ReachDestination", ConditionId = "c" }] }] } });
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", definition.QuestId), tables.Missions);
        Assert.False(manager.ApplyObjectiveOps(definition.QuestId, [new() { ConditionId = "unknown", Value = 100 }], tables.Missions, null).HasAnyChange);
        manager.ApplyObjectiveOps(definition.QuestId, [new() { ConditionId = "a", Value = 1, IsAdd = true }], tables.Missions, null);
        manager.ApplyObjectiveOps(definition.QuestId, [new() { ConditionId = "a", Value = 1, IsAdd = true }], tables.Missions, null);
        Assert.True(manager.IsQuestProcessing(definition.QuestId));
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        var result = restored.ApplyObjectiveOps(definition.QuestId, [new() { ConditionId = "c", Value = 1 }], tables.Missions, null);
        Assert.Contains(result.StateUpdates, q => q.QuestId == "mission_mai_e1m5_q#11" && q.QuestState == 2);
    }

    [Fact]
    public void ServerEvents_AccumulateAndAcrossDifferentEventKinds_WithoutErasingEarlierChildren()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var definition = tables.Missions.Get("mission_mai_e1m5")!.Quests.Single(q => q.OrdinalKey == "10-2");
        definition.Objectives.Clear();
        definition.Objectives.Add(new() { Condition = new() { Type = "CombineCondition", ConditionId = "d1f4af52", PropertyKey = "{0} and {1}",
            SubConditions = [new() { Type = "ReachDestination", ConditionId = "area", AreaId = "test-area", SceneId = "map01_lv002" },
                new() { Type = "CheckGuideGroupComplete", ConditionId = "guide", GuideGroupId = "test-guide" }] } });
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", definition.QuestId), tables.Missions);
        Assert.False(manager.EvaluateAreaEnteredConditions("map01_lv001", "test-area", tables.Missions, null).HasAnyChange);
        manager.EvaluateAreaEnteredConditions("map01_lv002", "test-area", tables.Missions, null);
        Assert.True(manager.IsQuestProcessing(definition.QuestId));
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        restored.EvaluateGuideConditions("test-guide", tables.Missions, null);
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m5_q#11"));
    }

    [Fact]
    public void LegacyOrphanChild_IsFoldedByActualAreaEntry_WithoutLoadTimeAdvancement()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var save = StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#10-2");
        save.Quests[0].Objectives.AddRange([new() { ConditionId = "d1f4af52" },
            new() { ConditionId = "02c38898", IsComplete = true, Value = 1 }]);
        var manager = new MissionManager();
        manager.LoadFromSave(save, tables.Missions);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#10-2"));
        manager.EvaluateAreaEnteredConditions("map01_lv002", "ma_e1m5_jumpcore", tables.Missions, null);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#11"));
    }

    [Fact]
    public void DestroyedInteractive_RequiresActualAuthoredActorAndScene_AndWorksForNewlyAcceptedStage()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        Assert.True(scene.InteractivesById.ContainsKey(1065));
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#10-2"), tables.Missions);
        Assert.False(manager.EvaluateDestroyedInteractives("map01_lv001", scene, _ => true, tables.Missions, null).HasAnyChange);
        Assert.False(manager.EvaluateDestroyedInteractives(scene.SceneId, scene, _ => false, tables.Missions, null).HasAnyChange);
        manager.EvaluateDestroyedInteractives(scene.SceneId, scene, id => id == 1065, tables.Missions, null);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#11"));
        // The successor watches the same object: it must see the already persisted death.
        manager.EvaluateDestroyedInteractives(scene.SceneId, scene, id => id == 1065, tables.Missions, null);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#11-1"));
        Assert.False(manager.EvaluateDestroyedInteractives(scene.SceneId, scene, _ => true, tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public void ItemAndCombine_E1m9Q6049a2_RequiresAllFiveChildrenAcrossSave_RespectsCompareOp()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#6049a2";
        var qDef = tables.Missions.GetQuest(quest)!;
        var root = Assert.Single(qDef.Objectives).Condition!;
        Assert.Equal("5c8bb174", root.ConditionId);
        Assert.Equal(5, root.SubConditions.Count);

        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        var inventory = new InventoryManager();
        var modStack = new Dictionary<Alicia.Core.Network.ItemDepotType, Dictionary<string, long>>();
        var addedInst = new List<(Alicia.Core.Network.ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBag = new List<ScdItemGrid>();

        // 1..4 items satisfied + partial 5th item (4 of 5): must stay Processing and track every child.
        (string ItemId, int Count)[] partialGrants =
        [
            ("item_originium_ore", 50),
            ("item_quartz_sand", 50),
            ("item_crystal_shell", 20),
            ("item_port_power_pole_1", 5),
            ("item_port_power_pole_2", 4)
        ];
        for (int i = 0; i < partialGrants.Length; i++)
        {
            inventory.GrantToBagOrDepot(partialGrants[i].ItemId, partialGrants[i].Count, tables, modStack, addedInst, modBag);
            var update = manager.EvaluateItemConditions(inventory, tables.Missions, null);
            Assert.True(update.HasAnyChange);
            Assert.True(manager.IsQuestProcessing(quest));

            var obj = manager.ActiveQuests[quest].Objectives[root.ConditionId];
            Assert.False(obj.IsComplete);
            int expectedCompleteChildren = Math.Min(i + 1, 4);
            Assert.Equal(expectedCompleteChildren, obj.Values[root.ConditionId]);
            Assert.Equal(partialGrants[i].Count, obj.Values[root.SubConditions[i].ConditionId]);
        }

        // Persist and reload across reconnect before granting the final unit.
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        var restoredInventory = new InventoryManager();
        restoredInventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.False(restored.EvaluateItemConditions(restoredInventory, tables.Missions, null).HasAnyChange);
        Assert.True(restored.IsQuestProcessing(quest));

        // 5th item reaches TargetInt=5 (CompareOp=3 >=): completes all 5 and finishes quest.
        restoredInventory.GrantToBagOrDepot("item_port_power_pole_2", 1, tables, modStack, addedInst, modBag);
        var finalUpdate = restored.EvaluateItemConditions(restoredInventory, tables.Missions, null);
        Assert.Contains(finalUpdate.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.False(restored.IsQuestProcessing(quest));
    }

    [Fact]
    public void ItemOrCombine_DepotHasItem_RespectsStrictGreaterThanCompareOp()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_msc_e1m7_q#4";
        var root = Assert.Single(tables.Missions.GetQuest(quest)!.Objectives).Condition!;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_msc_e1m7", quest), tables.Missions);
        var inventory = new InventoryManager();

        // CompareOp=2 (actual > 5000): exactly 5000 in depot must NOT complete the OR objective.
        inventory.FactoryItems["item_originium_ore"] = 5000;
        var atBoundary = manager.EvaluateItemConditions(inventory, tables.Missions, null);
        Assert.True(atBoundary.HasAnyChange);
        Assert.True(manager.IsQuestProcessing(quest));
        Assert.Equal(0, manager.ActiveQuests[quest].Objectives[root.ConditionId].Values[root.ConditionId]);

        inventory.FactoryItems["item_originium_ore"] = 5001;
        var overBoundary = manager.EvaluateItemConditions(inventory, tables.Missions, null);
        Assert.Contains(overBoundary.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.False(manager.IsQuestProcessing(quest));
    }
}
