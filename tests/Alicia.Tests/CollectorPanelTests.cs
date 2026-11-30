using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class CollectorPanelTests
{
    [Fact]
    public void EveryCollector_FullSnapshotHasAllOriginalUiDependencies_AndStableIds()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var collectors = tables.FactoryNodeDefinitions.Values.Where(d => d.Kind == FactoryNodeKind.Collector).ToList();
        Assert.NotEmpty(collectors);
        foreach (var definition in collectors)
        {
            var saved = new SavedFactoryNode { NodeId = 19, TemplateId = definition.Building.Id,
                SceneName = "map01_lv001", Machine = new() { Buffers = new() { [51] = new() { ["item_originium_ore"] = 3 } } } };
            var first = FactoryNodeBuilder.Build(saved, tables, true);
            using var bytes = new MemoryStream(); Serializer.Serialize(bytes, first); bytes.Position = 0;
            var actual = Serializer.Deserialize<ScdFactorySyncNode>(bytes);
            // Native234C460 requests cache51, collector16 and cacheTransport26 unconditionally.
            var cache = Component(51).Cache;
            var collector = Component(16).Collector;
            var transport = Component(26).CacheTransport;
            Assert.NotNull(cache); Assert.NotNull(collector); Assert.NotNull(transport);
            Assert.Equal(1901U, actual.ComponentPos[16]); // Keep the already deployed collector's ID.
            Assert.Equal(3, Assert.Single(cache!.Items).Count);
            Assert.True(collector!.InPower); Assert.True(transport!.InPower);
            Assert.False(transport.InUse); // Do not fabricate a drone mode unsupported by miner_1.
            Assert.Equal(5, Component(51).ComponentType);
            Assert.Equal(21, Component(26).ComponentType);
            Assert.Equal(actual.ComponentPos, FactoryNodeBuilder.Build(saved, tables, false).ComponentPos);
            Assert.Equal(3, saved.Machine.Buffers[51]["item_originium_ore"]);
            ScdFactorySyncComponent Component(int position) => actual.Components.Single(c => c.ComponentId == actual.ComponentPos[position]);
        }
    }

    [Fact]
    public void OpeningPanel_DoesNotFabricateGuideCompletionOrOre_OnReconnect()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#d0d890c";
        var inventory = new InventoryManager();
        var miner = new SavedFactoryNode { NodeId = 21, TemplateId = "miner_1", SceneName = "map01_lv001" };
        inventory.FactoryNodes.Add(miner);
        var manager = new MissionManager(); manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        for (int i = 0; i < 2; i++)
        {
            var wire = FactoryNodeBuilder.Build(miner, tables, false);
            Assert.NotNull(wire.Components.Single(c => c.ComponentId == wire.ComponentPos[26]).CacheTransport);
            Assert.Empty(wire.Components.Single(c => c.ComponentId == wire.ComponentPos[51]).Cache!.Items);
        }
        Assert.True(manager.IsQuestProcessing(quest));
        Assert.Equal(0, inventory.GetTotalCount("item_originium_ore"));
        // Only the real client tutorial completion can finish the authored stage.
        var update = manager.EvaluateGuideConditions("guide_group_open_miner", tables.Missions, null);
        Assert.Contains(update.StateUpdates, q => q.QuestId == quest && q.QuestState == 3);
        Assert.False(manager.IsQuestProcessing(quest));
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Equal(21U, Assert.Single(restored.FactoryNodes).NodeId);
        Assert.Null(Assert.Single(restored.FactoryNodes).Machine);
    }
}
