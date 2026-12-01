using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryProvisionsTests
{
    private const string Quest = "mission_mai_e1m9_q#d0d80g", Item = "item_port_sp_workshop_1";

    [Fact]
    public async Task StoryBeaconArrivesOnceInBagWithoutCompletingPlacementAndSurvivesReload()
    {
        using var f = new Fixture();
        Assert.Empty(await f.Provision());
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(Item));
        f.Activate();
        var frames = await f.Provision();
        Assert.Equal(101, Assert.Single(frames).Head.MsgId);
        Assert.Equal(1, f.Interest.Inventory.GetBagCount(Item));
        Assert.True(f.Interest.Missions.IsQuestProcessing(Quest));
        Assert.Single(f.Interest.Inventory.FactorySupplyClaims);
        Assert.Empty(await f.Provision());
        f.Interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        Assert.Empty(await f.Provision());
        Assert.Equal(1, f.Interest.Inventory.GetBagCount(Item));
    }

    [Fact]
    public async Task ExistingBeaconIsNotDuplicatedAndFullBagWaits()
    {
        using var f = new Fixture();
        f.Activate();
        f.Interest.Inventory.FactoryItems[Item] = 1;
        Assert.Empty(await f.Provision());
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(Item));
        f.Interest.Inventory.Clear();
        var save = new InventorySaveState { BagGrids = Enumerable.Range(0, 30).Select(i =>
            new SavedBagGrid { GridIndex = i, Id = "item_port_power_pole_1", Count = 99999 }).ToList() };
        f.Interest.Inventory.LoadFromSave(save, f.Tables);
        Assert.Empty(await f.Provision());
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(Item));
        Assert.Empty(f.Interest.Inventory.FactorySupplyClaims);
    }

    [Fact]
    public async Task FailedProvisionSaveRestoresBagAndReceipt()
    {
        using var f = new Fixture();
        f.Activate();
        Directory.Delete(f.Root, true);
        File.WriteAllText(f.Root, "blocked");
        Assert.Empty(await f.Provision());
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(Item));
        Assert.Empty(f.Interest.Inventory.FactorySupplyClaims);
    }

    [Fact]
    public async Task WorkshopPlacesWithSpecialComponentAndMachineSyncBeforeReply()
    {
        using var f = new Fixture();
        f.Interest.Inventory.FactoryItems[Item] = 1;
        var nodeDef = f.Tables.GetFactoryNodeDefinition("sp_workshop_1");
        Assert.Equal(FactoryNodeKind.Special, nodeDef.Kind);
        var request = new CsFactoryOp { Name = "test01", Index = "workshop-place", OpType = (int)FactoryOpType.Place,
            Place = new() { TemplateId = "sp_workshop_1", SceneName = "map01_lv001", Position = new(21, -30), Direction = 2,
                InteractiveParam = new() { Position = new(316.62f, 115.21f, 382.02f), Rotation = new() } } };
        using var body = new MemoryStream(); Serializer.Serialize(body, request);
        var frames = await Fixture.Exec(o => f.Server.FactoryCommands.HandleFactoryOpAsync(
            f.Server.CreateContext(o, f.Interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 77 }));
        var reply = Read<ScFactoryOpRet>(Assert.Single(frames, p => p.Head.MsgId == 223).Body);
        Assert.Equal(0, reply.RetCode);
        Assert.NotNull(reply.Place);
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(Item));
        var node = Assert.Single(f.Interest.Inventory.FactoryNodes, n => n.TemplateId == "sp_workshop_1");
        var wire = FactoryNodeBuilder.Build(node, f.Tables, false);
        Assert.Equal(17, wire.NodeType);
        Assert.Equal(25, Assert.Single(wire.Components).ComponentType);
        Assert.True(frames.FindIndex(p => p.Head.MsgId == 210) < frames.FindIndex(p => p.Head.MsgId == 223));
        var machine = Assert.Single(Read<ScFactoryModifyWorkshop>(Assert.Single(frames, p => p.Head.MsgId == 210).Body).Machines);
        Assert.Equal(node.NodeId, machine.NodeId);
        Assert.Equal("test01", machine.Region);
        Assert.Equal(1, machine.BuildingLevel);
        var initial = Assert.Single(f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).Workshop!.Machines);
        Assert.Equal(machine.BuildingLevel, initial.BuildingLevel);
        foreach (string formulaId in new[] { "furnance_1", "grinder_1" })
        {
            var formula = f.Tables.WorkshopCrafts[formulaId];
            Assert.True(formula.DefaultUnlock);
            Assert.True(formula.UsableLevel <= initial.BuildingLevel);
            Assert.Contains(formulaId, f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).FormulaMan!.Unlocked);
        }
        Assert.DoesNotContain("component_mc_1", f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).FormulaMan!.Unlocked);
        Assert.Contains(PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes, n => n.NodeId == node.NodeId);
        request = new() { Name = "test01", Index = "workshop-remove", OpType = (int)FactoryOpType.Dismantle,
            Dismantle = new() { NodeId = node.NodeId, SceneName = "map01_lv001" } };
        using var removeBody = new MemoryStream(); Serializer.Serialize(removeBody, request);
        var removed = await Fixture.Exec(o => f.Server.FactoryCommands.HandleFactoryOpAsync(
            f.Server.CreateContext(o, f.Interest, CancellationToken.None), removeBody.ToArray(), new CsHead { UpSeqId = 78 }));
        Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(removed, p => p.Head.MsgId == 223).Body).RetCode);
        Assert.Equal(node.NodeId, Assert.Single(Read<ScFactoryModifyWorkshop>(Assert.Single(removed, p => p.Head.MsgId == 210).Body).DelList).NodeId);
        Assert.Empty(f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).Workshop!.Machines);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(Item));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-provisions-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _saves;
        private readonly GameServer _server = new();
        public GameServer Server => _server;
        public SceneInterestManager Interest { get; } = new() { Uid = "provisions-test" };
        public TableAssetsLoader Tables { get; }
        public Fixture()
        {
            _saves = PlayerSaveManager.UseIsolatedRoot(Root); Directory.CreateDirectory(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(_server)!;
            Tables.LoadFromAssets();
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(_server)!;
            levels.LoadFromAssets();
            Interest.BindMissionCatalog(Tables.Missions);
            Interest.TransitionToScene("map01_lv001", Tables.GetSceneId("map01_lv001"), new(), new());
            FactoryBootstrap.Ensure(Interest.Inventory, Tables, levels, Interest.CurrentScene);
        }
        public void Activate() => Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", Quest), Tables.Missions);
        public Task<List<(CsHead Head, byte[] Body)>> Provision() => Exec(o => _server.FactorySync.SyncFactoryStoryProvisionsAsync(_server.CreateContext(o, Interest, CancellationToken.None)));
        public static async Task<List<(CsHead Head, byte[] Body)>> Exec(Func<MemoryStream, Task> action)
        {
            using var output = new MemoryStream();
            await action(output);
            var bytes = output.ToArray(); var result = new List<(CsHead Head, byte[] Body)>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                result.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return result;
        }
        public void Dispose()
        {
            _server.Dispose(); _saves.Dispose();
            if (Directory.Exists(Root)) Directory.Delete(Root, true); else if (File.Exists(Root)) File.Delete(Root);
        }
    }
}
