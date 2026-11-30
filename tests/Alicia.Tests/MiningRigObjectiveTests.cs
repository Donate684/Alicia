using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MiningRigObjectiveTests
{
    [Fact]
    public void AuthoredMiningArea_RecognizesBothCapturedPlacements_AndPreservesTwoTargetAcrossReload()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#d0d87a";
        var cond = tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == quest).Objectives.Single().Condition!;
        Assert.Equal(2, cond.TargetInt);
        Assert.Null(cond.BuildingState); // Original tail explicitly Any10; no extra power/production gate.
        var area = levels.GetScene("map01_lv001")!.FindInteractiveByMissionArea(cond.AreaId!)!;
        Assert.Equal(40016UL, area.LevelLogicId);
        Assert.Equal("int_mission_area_sphere", area.EntityDataIdKey);
        var one = Miner(19, -72, 68, 408.12f, 103.02913f, 282.52f);
        var two = Miner(21, -85, 60, 423.12f, 102.21013f, 290.52f);
        Assert.True(SceneTriggerGeometry.Contains(area, Position(one)));
        // x+9.49 is outside the old default box half-width5, but within the original sphere15.
        Assert.True(SceneTriggerGeometry.Contains(area, Position(two)));
        Assert.False(SceneTriggerGeometry.Contains(area, new(area.Position.X + 16, area.Position.Y, area.Position.Z)));
        var inventory = new InventoryManager(); inventory.FactoryNodes.Add(one);
        var manager = new MissionManager(); manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        var first = manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        var progress = Assert.Single(first.NotifyObjectiveUpdates).QuestObjectives.Single();
        Assert.Equal(1, progress.Values[cond.ConditionId]);
        Assert.False(progress.IsComplete);
        var outside = Miner(30, 0, 0, 500, 101, 286);
        inventory.FactoryNodes.Add(outside);
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(manager.IsQuestProcessing(quest));
        inventory.FactoryNodes.Add(two); two.SceneName = "map01_lv002";
        manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
        Assert.True(manager.IsQuestProcessing(quest));
        two.SceneName = "map01_lv001";
        var restored = new MissionManager(); restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        var reloaded = new InventoryManager(); reloaded.LoadFromSave(inventory.ExportSave(), tables);
        var result = restored.EvaluateBuildingConditions(reloaded, tables.Missions, levels, null, tables);
        Assert.Contains(result.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.False(restored.IsQuestProcessing(quest));
        Assert.Empty(restored.EvaluateBuildingConditions(reloaded, tables.Missions, levels, null, tables).StateUpdates);
    }

    [Fact]
    public void PoweredPole_CoversCollectorFootprint_WithoutPoweringRemoteOrOutOfRangeCollectors()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var root = new SavedFactoryNode { NodeId = 1, TemplateId = "sp_hub_1", SceneName = "map01_lv001" };
        var pole = new SavedFactoryNode { NodeId = 22, TemplateId = "power_pole_1", SceneName = root.SceneName, GridX = -68, GridY = 69 };
        var one = Miner(19, -72, 68, 408.12f, 103.02913f, 282.52f);
        var two = Miner(21, -85, 60, 423.12f, 102.21013f, 290.52f);
        var remote = Miner(23, -72, 68, 408, 103, 282); remote.SceneName = "map01_lv002";
        List<SavedFactoryNode> nodes = [root, pole, one, two, remote];
        var wire = new SavedFactoryConnection { SceneName = root.SceneName, Ports = [new() { Id = 1 }, new() { Id = 2201 }] };
        var power = FactoryPowerGraph.Evaluate(nodes, [wire], tables);
        Assert.Contains(one.NodeId, power.PoweredNodes);
        Assert.DoesNotContain(two.NodeId, power.PoweredNodes);
        Assert.DoesNotContain(remote.NodeId, power.PoweredNodes);
        Assert.Equal(tables.FactoryBuildings["miner_1"].PowerConsume, power.Consumption);
        var collector = FactoryNodeBuilder.Build(one, tables, true).Components.Single(c => c.Collector != null).Collector!;
        Assert.True(collector.InPower);
        Assert.DoesNotContain(one.NodeId, FactoryPowerGraph.Evaluate(nodes, [], tables).PoweredNodes);
    }

    [Fact]
    public void SphereTemplate_DefaultDoesNotOverrideExplicitBoxShape()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var area = levels.GetScene("map01_lv001")!.FindInteractiveByMissionArea("e1m9_13")!;
        var point = new Vector(area.Position.X + 9, area.Position.Y, area.Position.Z);
        Assert.True(SceneTriggerGeometry.Contains(area, point));
        area.ComponentProperties["TriggerObserver"].Add(new() { Key = "shape", Value = new()
            { Type = 2, ValueArray = [new() { ValueBit64 = 1 }] } });
        Assert.False(SceneTriggerGeometry.Contains(area, point));
    }

    private static SavedFactoryNode Miner(uint id, int x, int y, float wx, float wy, float wz) => new()
    { NodeId = id, TemplateId = "miner_1", SceneName = "map01_lv001", GridX = x, GridY = y,
        WorldPosition = new() { X = wx, Y = wy, Z = wz } };
    private static Vector Position(SavedFactoryNode node) => new(node.WorldPosition!.X, node.WorldPosition.Y, node.WorldPosition.Z);
}
