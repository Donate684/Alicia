using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class BuildingCompositeTests
{
    [Fact]
    public void MobilityObjectiveCountsThePoweredPoleOnTheAuthoredPlantGridAtTerrainHeight()
    {
        const string scene = "map01_lv001", mission = "mission_fac_e2m3", quest = mission + "#5";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, quest), catalog);
        var inventory = new InventoryManager();
        var position = new SavedVector3 { X = 383.12f, Y = 124.916466f, Z = 406.52f };
        var travelPole = new SavedFactoryNode { NodeId = 196, TemplateId = "travel_pole_1", SceneName = scene,
            GridX = -47, GridY = -54, Direction = 1, WorldPosition = position };
        inventory.FactoryNodes.AddRange([
            new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = scene },
            new() { NodeId = 197, TemplateId = "power_pole_1", SceneName = scene, GridX = -49, GridY = -50, Direction = 1 },
            travelPole]);
        var area = levels.GetScene(scene)!.InteractivesById[60012];
        Assert.False(SceneTriggerGeometry.Contains(area, new(position.X, position.Y, position.Z)));
        Assert.False(manager.EvaluateBuildingConditions(inventory, catalog, levels, null, tables).HasAnyChange);

        inventory.FactoryConnections.Add(new() { Index = 77, SceneName = scene,
            Ports = [new() { Id = 1 }, new() { Id = 19701 }] });
        Assert.Contains(196u, FactoryPowerGraph.Evaluate(inventory.FactoryNodes, inventory.FactoryConnections, tables).PoweredNodes);
        travelPole.WorldPosition = new() { X = position.X + 30, Y = position.Y, Z = position.Z };
        Assert.False(manager.EvaluateBuildingConditions(inventory, catalog, levels, null, tables).HasAnyChange);
        travelPole.WorldPosition = position;

        var result = manager.EvaluateBuildingConditions(inventory, catalog, levels, null, tables);
        Assert.Contains(result.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.True(manager.IsQuestProcessing(mission + "#6"));
    }

    [Fact]
    public void AuthoredPair_CountsDistinctBuildingsInTheirAreas_AcrossReconnect()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#d0d80l";
        var definition = tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == quest);
        var root = definition.Objectives.Single().Condition!;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        var inventory = new InventoryManager();
        var furnace = Node(root.SubConditions[0], 14);
        furnace.WorldPosition = new() { X = 299.12f, Y = 115.21f, Z = 375.52f }; // Captured node14.
        inventory.FactoryNodes.Add(furnace);
        var first = manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        var objective = Assert.Single(Assert.Single(first.NotifyObjectiveUpdates).QuestObjectives);
        Assert.Equal(1, objective.Values[root.ConditionId]);
        Assert.False(objective.IsComplete);
        inventory.FactoryNodes.Add(Node(root.SubConditions[0], 16)); // A duplicate furnace cannot replace the grinder.
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(manager.IsQuestProcessing(quest));
        var grinder = Node(root.SubConditions[1], 15);
        grinder.WorldPosition = new() { X = 299.12f, Y = 115.21f, Z = 379.52f }; // Captured node15.
        inventory.FactoryNodes.Add(grinder);
        grinder.SceneName = "map01_lv002";
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(manager.IsQuestProcessing(quest));
        grinder.SceneName = "map01_lv001";
        var position = grinder.WorldPosition!;
        grinder.WorldPosition = new() { X = position.X + 1000, Y = position.Y, Z = position.Z };
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(manager.IsQuestProcessing(quest));
        grinder.WorldPosition = position;
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        var restoredInventory = new InventoryManager();
        restoredInventory.LoadFromSave(inventory.ExportSave(), tables);
        var result = restored.EvaluateBuildingConditions(restoredInventory, tables.Missions, levels, null, tables);
        Assert.Contains(result.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.False(restored.IsQuestProcessing(quest));

        SavedFactoryNode Node(ConditionDefinition condition, uint id)
        {
            var area = levels.GetScene(condition.SceneId!)!.Interactives.First(i => i.EntityDataIdKey == "int_building_area" &&
                i.Properties.Any(p => p.Key == "area_id" && p.Value!.ValueArray.Any(v => v.ValueString == condition.AreaId)));
            return new() { NodeId = id, TemplateId = condition.PropertyKey!, SceneName = condition.SceneId!,
                WorldPosition = new() { X = area.Position.X, Y = area.Position.Y, Z = area.Position.Z } };
        }
    }

    [Fact]
    public void NestedOr_RespectsLeafTargetCount_AndPreservesUnrelatedGuide()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#d0d80l";
        var definition = tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == quest);
        definition.Objectives.Clear();
        definition.Objectives.Add(new() { Condition = new() { Type = "CombineCondition", ConditionId = "c57e5506", PropertyKey = "and",
            SubConditions = [new() { Type = "CheckGuideGroupComplete", ConditionId = "guide", GuideGroupId = "test-guide" },
                new() { Type = "CombineCondition", ConditionId = "either", PropertyKey = "or", SubConditions = [
                    new() { Type = "CheckBuildingStateInArea", ConditionId = "two", PropertyKey = "furnance_1", TargetInt = 2 },
                    new() { Type = "CheckBuildingStateInArea", ConditionId = "other", PropertyKey = "grinder_1" }] }] } });
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        var inventory = new InventoryManager();
        inventory.FactoryNodes.Add(new() { NodeId = 1, TemplateId = "furnance_1" });
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        manager.EvaluateGuideConditions("test-guide", tables.Missions, null);
        Assert.True(manager.IsQuestProcessing(quest));
        inventory.FactoryNodes.Add(new() { NodeId = 2, TemplateId = "furnance_1" });
        var result = manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(result.StateUpdates.Any(q => q.QuestId == quest && q.QuestState == 3), System.Text.Json.JsonSerializer.Serialize(manager.ExportSave()));
    }
}
