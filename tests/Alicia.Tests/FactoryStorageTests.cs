using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryStorageTests
{
    internal const string Medicine = "item_quest_e1m5_inhibit";

    internal static SavedFactoryNode Storage(LevelDataLoader levels, uint id = 7)
    {
        var area = levels.GetScene("map01_lv002")!.InteractivesById[10020];
        return new() { NodeId = id, TemplateId = "storager_1", SceneName = "map01_lv002",
            WorldPosition = new() { X = area.Position.X, Y = area.Position.Y, Z = area.Position.Z } };
    }

    [Fact]
    public void StorySupply_IsInAuthoredBox_NotBag_OncePerProfileAcrossReloadAndRebuild()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#5"), tables.Missions);
        var inventory = new InventoryManager(); inventory.FactoryNodes.Add(Storage(levels));
        Assert.True(FactoryQuestSupplies.Ensure(inventory, missions, tables, levels));
        Assert.Equal(0, inventory.GetBagCount(Medicine));
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m5_q#5"));
        var cell = Assert.Single(inventory.FactoryNodes[0].GridBoxItems!, i => i.Count > 0);
        Assert.Equal(Medicine, cell.ItemId); Assert.Equal(1, cell.Count);
        Assert.Equal(cell.Count, tables.Missions.All.SelectMany(m => m.Quests).Single(q => q.QuestId == "mission_mai_e1m5_q#5")
            .Objectives.Single(o => o.Condition?.ItemId == Medicine).Condition!.TargetInt);
        Assert.False(FactoryQuestSupplies.Ensure(inventory, missions, tables, levels));
        var wire = FactoryNodeBuilder.Build(inventory.FactoryNodes[0], tables, false);
        Assert.Equal(Medicine, Assert.Single(wire.Components, c => c.GridBox != null).GridBox!.Items[0].Id);
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Single(restored.FactorySupplyClaims);
        Assert.True(restored.TryMoveStorageToBag(restored.FactoryNodes[0], 0, -1, tables, []));
        restored.FactoryNodes.Clear(); restored.FactoryNodes.Add(Storage(levels, 9));
        Assert.False(FactoryQuestSupplies.Ensure(restored, missions, tables, levels));
        Assert.Null(restored.FactoryNodes[0].GridBoxItems);
        Assert.Equal(1, restored.GetBagCount(Medicine));
    }

    [Fact]
    public void FullBox_DoesNotConsumeSupplyClaim_AndCanRetryAfterSpaceIsAvailable()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager(); missions.LoadFromSave(
            StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#5"), tables.Missions);
        var inventory = new InventoryManager(); var node = Storage(levels); inventory.FactoryNodes.Add(node);
        node.GridBoxItems = Enumerable.Range(0, 6).Select(_ => new SavedFactoryStorageItem
            { ItemId = "item_originium_ore", Count = 1 }).ToList();
        Assert.False(FactoryQuestSupplies.Ensure(inventory, missions, tables, levels));
        Assert.Empty(inventory.FactorySupplyClaims);
        node.GridBoxItems[2] = new();
        Assert.True(FactoryQuestSupplies.Ensure(inventory, missions, tables, levels));
        Assert.Equal(Medicine, node.GridBoxItems[2].ItemId);
        Assert.Equal(5, node.GridBoxItems.Count(i => i.ItemId == "item_originium_ore"));
    }

    [Theory]
    [InlineData("mission_mai_e1m5_q#4", "map01_lv002", false)]
    [InlineData("mission_mai_e1m5_q#6", "map01_lv002", false)]
    [InlineData("mission_mai_e1m5_q#5", "map01_lv001", false)]
    [InlineData("mission_mai_e1m5_q#5", "map01_lv002", true)]
    public void Supplies_RespectStageSceneAreaAndProfile(string quest, string scene, bool outside)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager(); missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", quest), tables.Missions);
        var inventory = new InventoryManager(); var node = Storage(levels); node.SceneName = scene;
        if (outside) node.WorldPosition!.X += 100;
        inventory.FactoryNodes.Add(node);
        Assert.False(FactoryQuestSupplies.Ensure(inventory, missions, tables, levels));
        Assert.Empty(inventory.FactorySupplyClaims); Assert.Null(node.GridBoxItems);
    }

    [Fact]
    public void Transfers_RespectStackLimits_AndRejectFullInvalidOrDifferentSlotsWithoutMutation()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var node = Storage(levels);
        node.GridBoxItems = Enumerable.Range(0, 6).Select(_ => new SavedFactoryStorageItem()).ToList();
        node.GridBoxItems[0] = new() { ItemId = Medicine, Count = 2 };
        var inventory = new InventoryManager(); inventory.FactoryNodes.Add(node);
        inventory.LoadFromSave(new() { FactoryNodes = [node], BagGrids = Enumerable.Range(0, InventoryManager.BagGridLimit)
            .Select(i => new SavedBagGrid { GridIndex = i, Id = "item_glass_bottle", Count = 50 }).ToList() }, tables);
        Assert.False(inventory.TryMoveStorageToBag(node, 0, -1, tables, []));
        Assert.False(inventory.TryMoveStorageToBag(node, 6, 0, tables, []));
        Assert.False(inventory.TryMoveStorageToBag(node, -1, 0, tables, []));
        Assert.False(inventory.TryMoveStorageToBag(node, 0, 30, tables, []));
        Assert.Equal(2, node.GridBoxItems[0].Count);
        inventory.DestroyInBag(new() { [3] = 50 }, [], []);
        Assert.True(inventory.TryMoveStorageToBag(node, 0, 3, tables, []));
        Assert.Equal(1, inventory.GetBagCount(Medicine)); Assert.Equal(1, node.GridBoxItems[0].Count);
        Assert.False(inventory.TryMoveStorageToBag(node, 0, 3, tables, []));
        Assert.True(inventory.TryMoveBagToStorage(node, 3, 0, tables, [], []));
        Assert.Equal(0, inventory.GetBagCount(Medicine)); Assert.Equal(2, node.GridBoxItems[0].Count);
        var other = new InventoryManager();
        Assert.Empty(other.FactoryNodes); Assert.Equal(0, other.GetBagCount(Medicine));
    }
}
