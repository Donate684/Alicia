using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryRepairTests
{
    private const string Repair = "repair_sp_hub_1_1", Quest = "mission_mai_e1m9_q#6049a1";

    [Fact]
    public void AssemblyStation_UsesAuthoredPlacement_SpecialNodeAndProcessorRegistration_AcrossReload()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        const string repair = "repair_sp_proc_sta_1_1";
        var node = FactoryRepair.FindNode(inventory, fixture.Tables, repair);
        Assert.NotNull(node);
        Assert.Equal((21, -20, 2), (node.GridX, node.GridY, node.Direction));
        Assert.Equal("sp_proc_sta_1", node.TemplateId);
        Assert.NotNull(node.WorldPosition);
        var context = fixture.Server.FactorySync.BuildFactorySyncContext(fixture.Interest);
        var wire = Assert.Single(Assert.Single(context.Regions).Nodes, n => n.NodeId == node.NodeId);
        Assert.Equal(17, wire.NodeType);
        Assert.Equal(25, Assert.Single(wire.Components).ComponentType);
        Assert.Null(wire.InteractiveObject); // No invented Interactive wrapper for this original special building.
        var packet = inventory.BuildFactorySyncPacket(fixture.Tables);
        var processor = Assert.Single(packet.Processor!.Machines);
        Assert.Equal(node.NodeId, processor.NodeId);
        Assert.Equal("test01", processor.Region);
        Assert.Equal(1, processor.BuildingLevel);
        Assert.DoesNotContain(packet.Workshop!.Machines, n => n.NodeId == node.NodeId);
        Assert.Contains(packet.Repair!.Buildings, n => n.NodeId == node.NodeId && n.RepairId == repair);
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), fixture.Tables);
        var (_, levels) = WorldProgressionTests.LoadAssets();
        int count = restored.FactoryNodes.Count;
        FactoryBootstrap.Ensure(restored, fixture.Tables, levels, fixture.Interest.CurrentScene);
        Assert.Equal(count, restored.FactoryNodes.Count);
        Assert.Equal(node.NodeId, FactoryRepair.FindNode(restored, fixture.Tables, repair)!.NodeId);
    }

    [Fact]
    public async Task AssemblyRepair_RequiresOriginalPowderCost_AndAdvancesOnlyAfterCommittedRepair()
    {
        using var fixture = new Fixture();
        const string repair = "repair_sp_proc_sta_1_1", quest = "mission_mai_e1m9_q#d0d83f";
        var interest = fixture.Interest;
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), fixture.Tables.Missions);
        Assert.Equal(repair, fixture.Tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == quest)
            .Objectives.Single().Condition!.RepairId);
        interest.Inventory.FactoryItems["item_crystal_powder"] = 4;
        await fixture.Execute(repair, 90);
        Assert.True(interest.Missions.IsQuestProcessing(quest));
        Assert.Equal(4, interest.Inventory.GetTotalCount("item_crystal_powder"));
        interest.Inventory.FactoryItems["item_crystal_powder"] = 6;
        var packets = await fixture.Execute(repair, 91);
        var ack = Assert.Single(packets, p => p.Head.MsgId == 209);
        Assert.Equal(91UL, ack.Head.UpSeqId);
        Assert.Equal(repair, Assert.Single(Read<ScFactoryModifyRepair>(ack.Body).RepairIds));
        Assert.False(interest.Missions.IsQuestProcessing(quest));
        Assert.Equal(1, interest.Inventory.GetTotalCount("item_crystal_powder"));
        var restored = new InventoryManager();
        restored.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), fixture.Tables);
        Assert.Contains(repair, restored.FactoryRepairedBuildings.Keys);
        Assert.DoesNotContain(restored.BuildFactorySyncPacket(fixture.Tables).Repair!.Buildings, b => b.RepairId == repair);
        Assert.Single(restored.BuildFactorySyncPacket(fixture.Tables).Processor!.Machines);
        await fixture.Execute(repair, 92);
        Assert.Equal(1, interest.Inventory.GetTotalCount("item_crystal_powder"));
    }

    [Fact]
    public void BrokenMappingUsesExistingUniqueNodeAndCompletedRepairsStayAbsentAfterReload()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
        var node = FactoryRepair.FindNode(inventory, tables, Repair);
        Assert.NotNull(node);
        Assert.NotEqual(1u, node.NodeId);
        Assert.Equal((31, -21, 1), (node.GridX, node.GridY, node.Direction));
        Assert.Equal(302.12f, node.WorldPosition!.X, 2);
        Assert.Equal(376.52f, node.WorldPosition.Z, 2);
        var wire = FactoryNodeBuilder.Build(node, tables, true);
        Assert.Equal(3, wire.NodeType);
        Assert.Equal("map01_lv001", wire.Transform!.SceneName);
        Assert.Equal(13, wire.Components.Count);
        Assert.Contains(inventory.BuildFactorySyncPacket(tables).Repair!.Buildings,
            b => b.RepairId == Repair && b.NodeId == node.NodeId);
        inventory.FactoryRepairedBuildings.Add(Repair, node.NodeId);
        // Old saves kept the repair footprint corner as the wire wrapper position.
        node.WorldPosition.X = 306.62f;
        node.WorldPosition.Z = 373.02f;
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.True(FactoryBootstrap.Ensure(restored, tables, levels, "map01_lv001").Changed);
        var corrected = FactoryRepair.FindNode(restored, tables, Repair)!;
        Assert.Equal(302.12f, corrected.WorldPosition!.X, 2);
        Assert.Equal(376.52f, corrected.WorldPosition.Z, 2);
        Assert.False(FactoryBootstrap.Ensure(restored, tables, levels, "map01_lv001").Changed);
        Assert.DoesNotContain(restored.BuildFactorySyncPacket(tables).Repair!.Buildings, b => b.RepairId == Repair);
        Assert.Equal(node.NodeId, restored.FactoryRepairedBuildings[Repair]);
        restored.FactoryRepairedBuildings.Clear();
        restored.FactoryNodes.Add(new() { NodeId = 999, SceneName = node.SceneName, TemplateId = node.TemplateId, RepairId = Repair });
        Assert.Null(FactoryRepair.FindNode(restored, tables, Repair));
        Assert.Null(FactoryRepair.FindNode(restored, tables, "unknown"));
    }

    [Fact]
    public void MissionRepairConditionsUseExactOriginalRepairId()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var quest = tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == Quest);
        Assert.Equal(Repair, Assert.Single(quest.Objectives).Condition!.RepairId);
        var inventory = new InventoryManager();
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", Quest), tables.Missions);
        inventory.FactoryRepairedBuildings.Add("repair_sp_proc_sta_1_1", 99);
        Assert.False(missions.EvaluateRepairConditions(inventory, tables.Missions, null).HasAnyChange);
        Assert.True(missions.IsQuestProcessing(Quest));
        inventory.FactoryRepairedBuildings.Add(Repair, 1);
        Assert.True(missions.EvaluateRepairConditions(inventory, tables.Missions, null).HasAnyChange);
        Assert.False(missions.IsQuestProcessing(Quest));
    }

    [Fact]
    public void ClientContextContainsPhysicalHubAndSeparateInventorySentinelWithoutDoublingPower()
    {
        using var fixture = new Fixture();
        var context = fixture.Server.FactorySync.BuildFactorySyncContext(fixture.Interest);
        var world = Assert.Single(context.Regions);
        Assert.Equal("test01", world.Name);
        Assert.Equal(1, Assert.Single(world.Nodes, n => n.NodeId == 1).NodeType);
        var hub = Assert.Single(world.Nodes, n => n.NodeType == 3);
        Assert.NotEqual(1u, hub.NodeId);
        Assert.Equal("map01_lv001", hub.Transform!.SceneName);
        Assert.Equal(13, hub.Components.Count);
        for (int port = 0; port < 6; port++)
        {
            uint id = hub.ComponentPos[61 + port];
            var selector = Assert.Single(hub.Components, component => component.ComponentId == id).Selector;
            Assert.Equal(port, Assert.Single(selector!.Ports).Index);
        }
        Assert.Equal(hub.NodeId, Assert.Single(fixture.Interest.Inventory.BuildFactorySyncPacket(fixture.Tables).Repair!.Buildings,
            b => b.RepairId == Repair).NodeId);
        Assert.Equal(100, world.Blackboard!.Power!.PowerGen);
        Assert.Equal(100000, world.Blackboard.Power.PowerSaveMax);
        int count = fixture.Interest.Inventory.FactoryNodes.Count;
        fixture.Server.FactorySync.BuildFactorySyncContext(fixture.Interest);
        Assert.Equal(count, fixture.Interest.Inventory.FactoryNodes.Count);
    }

    [Fact]
    public async Task RepairConsumesKeyOncePersistsAndNotifiesBeforeAdvancingQuest()
    {
        using var fixture = new Fixture();
        var interest = fixture.Interest;
        var tables = fixture.Tables;
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", Quest), tables.Missions);
        Assert.DoesNotContain(await fixture.Execute("unknown", 61), f => f.Head.MsgId == 101);
        await fixture.Execute(Repair, 62); // no key
        Assert.True(interest.Missions.IsQuestProcessing(Quest));
        Assert.Empty(interest.Inventory.FactoryRepairedBuildings);
        interest.Inventory.MissionItems["item_hub_key"] = 2;
        var frames = await fixture.Execute(Repair, 63);
        Assert.Equal(1, interest.Inventory.GetTotalCount("item_hub_key"));
        var ack = Assert.Single(frames, f => f.Head.MsgId == 209);
        Assert.Equal(63UL, ack.Head.UpSeqId);
        var reply = Read<ScFactoryModifyRepair>(ack.Body);
        Assert.Empty(reply.Buildings);
        Assert.Equal(Repair, Assert.Single(reply.RepairIds));
        Assert.True(frames.FindIndex(f => f.Head.MsgId == 101) < frames.FindIndex(f => f.Head.MsgId == 209));
        Assert.True(frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate) > frames.FindIndex(f => f.Head.MsgId == 209));
        Assert.False(interest.Missions.IsQuestProcessing(Quest));
        Assert.Contains(Repair, PlayerSaveManager.LoadInventory(interest.Uid).FactoryRepairedBuildings.Keys);
        var repeat = await fixture.Execute(Repair, 64);
        Assert.DoesNotContain(repeat, f => f.Head.MsgId == 101);
        Assert.Equal(1, interest.Inventory.GetTotalCount("item_hub_key"));
        Assert.Single(interest.Inventory.FactoryRepairedBuildings);
        interest.TransitionToScene("map01_lv002", tables.GetSceneId("map01_lv002"), new(), new());
        Assert.Empty(Read<ScFactoryModifyRepair>(Assert.Single(await fixture.Execute(Repair, 65)).Body).RepairIds);
    }

    [Fact]
    public async Task RepairedHubAndStationCanMoveWithoutLosingBindings()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var hub = FactoryRepair.FindNode(inventory, fixture.Tables, Repair)!;
        const string stationRepair = "repair_sp_proc_sta_1_1";
        var station = FactoryRepair.FindNode(inventory, fixture.Tables, stationRepair)!;
        Assert.NotEqual(0u, hub.NodeId);
        Assert.NotEqual(0u, station.NodeId);
        station.Workers = [new("chr_0011_seraph", 0, 123)];
        station.Processor = new() { Level = 2, RefinePoints = 1 };
        hub.HubOutputItems = new() { [5] = "item_crystal_shell" };
        var hubWire = FactoryNodeBuilder.Build(hub, fixture.Tables, true);
        inventory.FactoryConnections.Add(new() { Index = 99, SceneName = hub.SceneName,
            Ports = [new() { Id = hubWire.ComponentPos[30] }, new() { Id = 9901, Type = 1 }] });

        Assert.Null(await Move(hub, 44, -8, 80));
        Assert.Null(await Move(station, 26, -21, 81));
        inventory.FactoryRepairedBuildings.Add(Repair, hub.NodeId);
        inventory.FactoryRepairedBuildings.Add(stationRepair, station.NodeId);
        Assert.NotNull(await Move(station, 26, -21, 82));
        Assert.Equal((26, -21), (station.GridX, station.GridY));
        Assert.Null(await Move(hub, 20, -18, 83)); // overlaps the relocated station
        Assert.NotNull(fixture.Interest.RevealFactoryInteractive(hub));
        Assert.NotNull(await Move(hub, 44, -8, 84));
        Assert.Equal((44, -8), (hub.GridX, hub.GridY));
        var sceneData = ((IServerTransport)fixture.Server).LevelData.GetScene(hub.SceneName)!;
        var sweep = fixture.Interest.UpdatePosition(sceneData, new Vector(302, 115, 370), null);
        Assert.DoesNotContain(sweep.LeaveView?.ObjList ?? [], actor => actor.ObjId == hub.InteractiveObjectId);
        Assert.True(fixture.Interest.IsEntityVisible(hub.InteractiveObjectId));

        var savedInventory = PlayerSaveManager.LoadInventory(fixture.Interest.Uid);
        var world = fixture.Interest.ExportWorldSave();
        const ulong storyHidden = 98765;
        world.HiddenEntitiesByScene = new() { [hub.SceneName] = [hub.InteractiveObjectId, storyHidden] };
        var reconnect = new SceneInterestManager();
        reconnect.LoadSaves(fixture.Interest.Uid, world, savedInventory, new(), new(), fixture.Tables);
        var initialSweep = reconnect.UpdatePosition(sceneData, new Vector(302, 115, 370), null);
        Assert.Contains(initialSweep.EnterView!.Detail!.InteractiveList, actor => actor.CommonInfo?.Id == hub.InteractiveObjectId);
        Assert.Equal(new ulong[] { storyHidden }, reconnect.ExportWorldSave().HiddenEntitiesByScene![hub.SceneName]);

        fixture.Interest.Inventory.LoadFromSave(savedInventory, fixture.Tables);
        var reloaded = fixture.Server.FactorySync.BuildFactorySyncContext(fixture.Interest).Regions.Single();
        var reloadedHub = Assert.Single(reloaded.Nodes, node => node.NodeId == hub.NodeId);
        Assert.Equal((44, -8), (reloadedHub.Transform!.Position!.X, reloadedHub.Transform.Position.Y));
        Assert.Equal(hubWire.ComponentPos[30], reloadedHub.ComponentPos[30]);
        Assert.Contains(reloaded.Scenes.Single(scene => scene.Name == hub.SceneName).Connections,
            link => link.Index == 99 && link.Ports[0].Id == reloadedHub.ComponentPos[30]);
        Assert.Contains(reloadedHub.Components, component => component.ComponentId == reloadedHub.ComponentPos[66] &&
            component.Selector?.SelectedItemId == "item_crystal_shell");
        var reloadedStation = FactoryRepair.FindNode(inventory, fixture.Tables, stationRepair)!;
        Assert.Equal((26, -21), (reloadedStation.GridX, reloadedStation.GridY));
        Assert.Equal(2, reloadedStation.Processor!.Level);
        Assert.Equal("chr_0011_seraph", Assert.Single(reloadedStation.Workers!).CharacterId);

        async Task<ScdFactoryOpRetMoveNode?> Move(SavedFactoryNode node, int x, int y, ulong seq)
        {
            var frames = await fixture.Send(new CsFactoryOp { OpType = 7, MoveNode = new()
            {
                NodeId = node.NodeId, Position = new(x, y), Direction = node.Direction,
                InteractiveParam = new() { Position = new(300, 115, 370), Rotation = new(0, 90, 0) }
            } }, CmdId.CsFactoryOp, seq);
            if (seq == 84)
            {
                int publish = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionNodes);
                int capacity = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionScene &&
                    Read<ScFactoryModifyRegionScene>(frame.Body).Bandwidth != null);
                int power = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents);
                int flush = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModify);
                int reveal = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView);
                int response = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet);
                Assert.True(publish >= 0 && capacity > publish && power > capacity && flush > power &&
                    reveal > flush && response > reveal);
            }
            return Read<ScFactoryOpRet>(Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body).MoveNode;
        }
    }

    [Fact]
    public async Task SaveFailureRollsBackMaterialsAndRepairWithoutSuccess()
    {
        using var fixture = new Fixture();
        fixture.Interest.Inventory.MissionItems["item_hub_key"] = 1;
        // Make the isolated save root unusable without touching the user's saves.
        Directory.Delete(fixture.Root, true);
        File.WriteAllText(fixture.Root, "blocked");
        var frames = await fixture.Execute(Repair, 77);
        Assert.Empty(fixture.Interest.Inventory.FactoryRepairedBuildings);
        Assert.Equal(1, fixture.Interest.Inventory.GetTotalCount("item_hub_key"));
        Assert.DoesNotContain(frames, f => f.Head.MsgId == 101);
        Assert.Empty(Read<ScFactoryModifyRepair>(Assert.Single(frames).Body).RepairIds);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-repair-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _saves;
        private readonly GameServer _server = new();
        public GameServer Server => _server;
        public SceneInterestManager Interest { get; } = new() { Uid = "repair-test" };
        public TableAssetsLoader Tables { get; }
        public Fixture()
        {
            _saves = PlayerSaveManager.UseIsolatedRoot(Root);
            Directory.CreateDirectory(Root);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets();
            Interest.BindMissionCatalog(Tables.Missions);
            Interest.TransitionToScene("map01_lv001", Tables.GetSceneId("map01_lv001"), new(), new());
            FactoryBootstrap.Ensure(Interest.Inventory, Tables, levels, Interest.CurrentScene);
        }
        public Task<List<(CsHead Head, byte[] Body)>> Execute(string repairId, ulong seq) =>
            Send(new CsFactoryRepairBuilding { RepairId = repairId }, CmdId.CsFactoryRepairBuilding, seq);

        public async Task<List<(CsHead Head, byte[] Body)>> Send<T>(T body, CmdId command, ulong seq)
        {
            using var request = new MemoryStream();
            Serializer.Serialize(request, body);
            using var output = new MemoryStream();
            var method = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
            await (Task)method.Invoke(_server, [output, (int)command, request.ToArray(),
                new CsHead { UpSeqId = seq }, "repair-test", Interest, CancellationToken.None])!;
            var bytes = output.ToArray();
            var frames = new List<(CsHead Head, byte[] Body)>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose()
        {
            _server.Dispose(); _saves.Dispose();
            if (Directory.Exists(Root)) Directory.Delete(Root, true);
            else if (File.Exists(Root)) File.Delete(Root);
        }
    }
}
