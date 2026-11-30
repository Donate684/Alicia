using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class MiningUiContractTests
{
    [Fact]
    public void NativeLuaDurationAndProgress_AgreeWithActualFourSecondMiningCycle()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var miner = new SavedFactoryNode { NodeId = 19, TemplateId = "miner_1", SceneName = "map01_lv001", GridX = -72, GridY = 68,
            Machine = new() { Progress = 30000 } };
        var wire = FactoryNodeBuilder.Build(miner, tables, true);
        using var bytes = new MemoryStream(); Serializer.Serialize(bytes, wire); bytes.Position = 0;
        var actual = Serializer.Deserialize<ScdFactorySyncNode>(bytes);
        long current = actual.Components.Single(c => c.Collector != null).Collector!.CurrentProgress;
        long nativeTotal = 518400000; // Verified literal mov eax,1EE62800 at2393E69 in the original native getter.
        long rate = FactoryMining.WireRate(tables.FactoryMiners["miner_1"].Speed, tables);
        // Exact FacMinerCtrl._InitProcessInfo / FacProgressNode consumer equations.
        Assert.Equal(4, Math.Ceiling((double)nativeTotal / (rate * 1000)));
        Assert.Equal(0.5, (double)current / nativeTotal);
        Assert.Equal(34560, nativeTotal / (15 * 1000)); // Previous wire unit error reproduces screenshot.
        Assert.Equal(30000, miner.Machine.Progress); // Save/work math is deliberately untouched.
        Assert.Equal(0, FactoryMining.WireProgress(0, tables));
        Assert.Equal(nativeTotal, FactoryMining.WireProgress(60000, tables));
    }

    [Fact]
    public void MinerFormulaVisibility_FollowsNativeFoundBeaconPredicate_OnlyForOwnedOrPlacedItems()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager(); var bits = new BitsetManager();
        uint miner1 = tables.ItemNumericIds["item_port_miner_1"], miner2 = tables.ItemNumericIds["item_port_miner_2"];
        Assert.Empty(OwnedItemDiscovery.Reconcile(inventory, bits, tables));
        inventory.FactoryNodes.Add(new() { NodeId = 19, TemplateId = "miner_1", SceneName = "map01_lv001" });
        Assert.Contains(miner1, OwnedItemDiscovery.Reconcile(inventory, bits, tables));
        Assert.False(bits.Contains((int)BitsetType.FoundItem, miner2));
        inventory.UnlockFormula("miner_2");
        Assert.Empty(OwnedItemDiscovery.Reconcile(inventory, bits, tables));
        var encoded = bits.BuildSyncPacket(); using var output = new MemoryStream(); Serializer.Serialize(output, encoded); output.Position = 0;
        var native = Serializer.Deserialize<ScSyncAllBitset>(output);
        var words = native.Bitset.Single(b => b.Type == (int)BitsetType.FoundItem).Value;
        Assert.True((words[(int)(miner1 / 64)] & (1UL << (int)(miner1 % 64))) != 0);
        // Original getBuildingCrafts(Miner) checks IsItemFound(beacon), then lists source mineable entries.
        Assert.Equal("item_originium_ore", Assert.Single(tables.FactoryMiners["miner_1"].Mineable));
        var restored = new BitsetManager(); restored.LoadFromSave(bits.ExportSave());
        inventory.FactoryNodes.Clear();
        Assert.Empty(OwnedItemDiscovery.Reconcile(inventory, restored, tables));
        Assert.True(restored.Contains((int)BitsetType.FoundItem, miner1)); // Discovery persists after consuming/stashing.
    }

    [Fact]
    public async Task DiscoveryDelta_IsPersistedBefore166_AndFailedSaveDoesNotClaimDiscovery()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-discovery-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        Directory.CreateDirectory(root);
        var interest = new SceneInterestManager { Uid = "discovery" };
        interest.Inventory.FactoryNodes.Add(new() { NodeId = 19, TemplateId = "miner_1" });
        uint beacon = tables.ItemNumericIds["item_port_miner_1"];
        try
        {
            string blocked = Path.Combine(root, "blocked"); File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked)) Assert.Empty(await Sync());
            Assert.False(interest.Bitsets.Contains((int)BitsetType.FoundItem, beacon));
            byte[] bytes = await Sync();
            Assert.NotEmpty(bytes);
            var header = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, 3, bytes[0]));
            Assert.Equal(166, header.MsgId);
            var delta = Serializer.Deserialize<ScBitsetAdd>(new MemoryStream(bytes, 3 + bytes[0], bytes[1] | bytes[2] << 8));
            Assert.Equal((int)BitsetType.FoundItem, delta.Type); Assert.Contains(beacon, delta.Value);
            Assert.Contains(beacon, PlayerSaveManager.LoadBitsets(interest.Uid).Bits[(int)BitsetType.FoundItem]);
            Assert.Empty(await Sync());
            Assert.Empty(interest.Inventory.BagGrids);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
        async Task<byte[]> Sync()
        {
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("SyncOwnedItemDiscoveryAsync", flags)!.Invoke(server,
                [output, interest, CancellationToken.None])!;
            return output.ToArray();
        }
    }
    [Fact]
    public async Task InitialRateNotification_PreparesFirstPanelBeforeAsynchronousFocusReply()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        var interest = new SceneInterestManager();
        interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), new(), new());
        interest.Inventory.FactoryNodes.AddRange([new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = "map01_lv001" },
            new() { NodeId = 19, TemplateId = "miner_1", SceneName = "map01_lv001", GridX = -72, GridY = 68,
                Machine = new() { Progress = 30000 } },
            new() { NodeId = 22, TemplateId = "power_pole_1", SceneName = "map01_lv001", GridX = -68, GridY = 69 }]);
        interest.Inventory.FactoryConnections.Add(new() { SceneName = "map01_lv001", Ports = [new() { Id = 1 }, new() { Id = 2201 }] });
        using var output = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("SyncMiningFeedbackAsync", flags)!.Invoke(server,
            [output, interest, CancellationToken.None])!;
        byte[] bytes = output.ToArray();
        var header = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, 3, bytes[0]));
        Assert.Equal(221, header.MsgId);
        var feedback = Serializer.Deserialize<ScFactoryHs>(new MemoryStream(bytes, 3 + bytes[0], bytes[1] | bytes[2] << 8));
        var collector = feedback.FbList.Single(f => f.Collector != null).Collector!;
        Assert.Equal(129600, collector.ProgressIncrPerMs);
        Assert.Equal(259200000, collector.CurrentProgress);
        Assert.Equal(30000, interest.Inventory.FactoryNodes.Single(n => n.NodeId == 19).Machine!.Progress);
        Assert.Empty(interest.Inventory.FactoryNodes.Single(n => n.NodeId == 19).Machine!.Buffers);
    }

}
