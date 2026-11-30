using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class BuildingCompositeTests
{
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
