using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ConstructionRegionTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void Context_ProjectsAllAuthoredScenesIntoNativeWorld_WithoutGrantingScannedAreas()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Private)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Private)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var interest = new SceneInterestManager();
        Assert.Equal(5, tables.FactoryRegions.Count);
        foreach (var source in tables.FactoryRegions.Values.OrderBy(r => r.RegionId))
        {
            interest.TransitionToScene(source.LevelId, tables.GetSceneId(source.LevelId), new(), new());
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, source.LevelId);
            uint storageId = interest.Inventory.AllocateFactoryNodeId();
            interest.Inventory.FactoryNodes.Add(new() { NodeId = storageId, TemplateId = "storager_1", SceneName = source.LevelId });
            var context = server.FactorySync.BuildClientBootstrapContext(interest);
            // Actual client snapshot selected test01 on lv002 even while context.CurrentRegion=region_301.
            var region = Assert.Single(context.Regions, r => r.Name == "test01");
            Assert.Single(context.Regions);
            Assert.Equal("test01", context.CurrentRegion);
            var scene = Assert.Single(region.Scenes, s => s.Name == source.LevelId);
            Assert.Equal(source.LevelId, scene.Name);
            if (source.LevelId == "map01_lv001") Assert.NotEmpty(scene.MainMesh);
            else Assert.Empty(scene.MainMesh); // External construction ranges are not protected main-base land.
            Assert.All(region.Nodes.Where(n => n.NodeId != 1 && n.NodeType != 2), n =>
                Assert.Equal(interest.Inventory.FactoryNodes.Single(s => s.NodeId == n.NodeId).SceneName, n.Transform!.SceneName));
            Assert.Contains(region.Nodes, n => n.NodeId == storageId && n.Transform!.SceneName == source.LevelId);
            Assert.Equal(region.Scenes.Count, region.Scenes.Select(s => s.Name).Distinct().Count());
            Assert.Equal(region.Nodes.Count, region.Nodes.Select(n => n.NodeId).Distinct().Count());
            Assert.Equal(1u, region.Blackboard!.InventoryNodeId);
            Assert.All(context.Quickbars, b => Assert.Equal(32, b.List.Count));
            var areas = server.WorldMechanics.BuildKnownSceneAreas(interest);
            if (source.LevelId == "map01_lv002")
                Assert.Equal(["areaId201"], Assert.Single(areas, a => a.SceneId == source.LevelId).UnlockAreaId);
            if (source.LevelId is "map01_lv003" or "map01_lv005" or "map01_lv006")
                Assert.DoesNotContain(areas, a => a.SceneId == source.LevelId);
        }
        Assert.Null(tables.GetFactoryRegion("missing_map"));
    }

    [Fact]
    public void DepositBox_WireLayoutMatchesNativeBindings_AndOriginalCapacity()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var node = FactoryNodeBuilder.Build(new() { NodeId = 17, TemplateId = "storager_1", SceneName = "map01_lv002" }, tables, false);
        using var stream = new MemoryStream(); Serializer.Serialize(stream, node); stream.Position = 0;
        node = Serializer.Deserialize<ScdFactorySyncNode>(stream);
        Assert.Equal(13, node.NodeType);
        var box = Assert.Single(node.Components, c => c.ComponentId == node.ComponentPos[81]);
        Assert.Equal(19, box.ComponentType);
        Assert.Equal(6, box.GridBox!.Items.Count);
        var transport = Assert.Single(node.Components, c => c.ComponentId == node.ComponentPos[26]);
        Assert.Equal(21, transport.ComponentType);
        Assert.Equal(18_000_000, transport.CacheTransport!.TotalProgress);
        Assert.Equal(transport.CacheTransport.TotalProgress, transport.CacheTransport.CurrentProgress);
        Assert.Equal(5, transport.CacheTransport.PowerCost);
        Assert.False(transport.CacheTransport.InPower);
    }

    [Fact]
    public void StorageQuest_UsesOriginalSphere_AndRejectsOtherMapsAndOutsidePoints()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var area = levels.GetScene("map01_lv002")!.InteractivesById[10020];
        // Radius50: these positions distinguish the source sphere from the former 40/10/20 box.
        Assert.True(SceneTriggerGeometry.Contains(area, new(area.Position.X, area.Position.Y, area.Position.Z + 30)));
        Assert.False(SceneTriggerGeometry.Contains(area, new(area.Position.X + 41, area.Position.Y, area.Position.Z + 31)));
        foreach (var (scene, offset, completed) in new[] { ("map01_lv002", 30f, true), ("map01_lv002", 51f, false), ("map01_lv001", 0f, false) })
        {
            var manager = new MissionManager();
            manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#4"), tables.Missions);
            var inventory = new InventoryManager();
            inventory.FactoryNodes.Add(new() { NodeId = 9, TemplateId = "storager_1", SceneName = scene,
                WorldPosition = new() { X = area.Position.X, Y = area.Position.Y, Z = area.Position.Z + offset } });
            manager.EvaluateBuildingConditions(inventory, tables.Missions, levels, null, tables);
            Assert.Equal(completed, manager.IsQuestProcessing("mission_mai_e1m5_q#5"));
            Assert.Equal(!completed, manager.IsQuestProcessing("mission_mai_e1m5_q#4"));
        }
    }

    [Fact]
    public async Task PlaceStorage_ConsumesOneItem_PersistsNode_AndAdvancesOnlyAfterSuccess()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Private)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Private)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-construction-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "construction" };
            var area = levels.GetScene("map01_lv002")!.InteractivesById[10020];
            interest.TransitionToScene("map01_lv002", tables.GetSceneId("map01_lv002"),
                new(area.Position.X, area.Position.Y, area.Position.Z), new());
            interest.BindMissionCatalog(tables.Missions);
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#4"), tables.Missions);
            interest.Inventory.LoadFromSave(new() { BagGrids = [new() { GridIndex = 0, Id = "item_port_storager_1", Count = 1 }] }, tables);
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, interest.CurrentScene);
            var request = new CsFactoryOp { Index = "storage", OpType = (int)FactoryOpType.Place, Name = "test01",
                Place = new() { TemplateId = "storager_1", SceneName = "map01_lv001", Position = new(-210, -210),
                    InteractiveParam = new() { Position = interest.Position } } };
            var rejected = await Execute(request);
            Assert.Equal((int)FactoryOpRetCode.Fail, Read<ScFactoryOpRet>(Assert.Single(rejected).Body).RetCode);
            Assert.Equal(1, interest.Inventory.GetTotalCount("item_port_storager_1"));
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m5_q#4"));
            request.Place.SceneName = interest.CurrentScene;
            request.Name = "region_102";
            var wrongRegion = await Execute(request);
            Assert.Equal((int)FactoryOpRetCode.Fail, Read<ScFactoryOpRet>(Assert.Single(wrongRegion).Body).RetCode);
            Assert.Equal(1, interest.Inventory.GetTotalCount("item_port_storager_1"));
            request.Name = "test01";
            var accepted = await Execute(request);
            var reply = Read<ScFactoryOpRet>(Assert.Single(accepted, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body);
            Assert.Equal(0, reply.RetCode);
            int nodes = accepted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionNodes);
            int capacity = accepted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionScene &&
                Read<ScFactoryModifyRegionScene>(f.Body).Bandwidth != null);
            int power = accepted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents);
            int flush = accepted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModify);
            int response = accepted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet);
            Assert.True(nodes >= 0 && capacity > nodes && power > capacity && flush > power && response > flush);
            Assert.Equal("test01", Read<ScFactoryModifyRegionNodes>(accepted[nodes].Body).Name);
            Assert.Equal(73UL, Assert.Single(accepted, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet).Head.UpSeqId);
            Assert.Equal(0, interest.Inventory.GetTotalCount("item_port_storager_1"));
            var saved = Assert.Single(PlayerSaveManager.LoadInventory(interest.Uid).FactoryNodes, n => n.TemplateId == "storager_1");
            Assert.Equal(reply.Place!.NodeId, saved.NodeId);
            Assert.Equal("map01_lv002", saved.SceneName);
            Assert.Equal(area.Position.X, saved.WorldPosition!.X);
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m5_q#5"));
            Assert.Contains(PlayerSaveManager.LoadMissions(interest.Uid).Quests, q => q.QuestId == "mission_mai_e1m5_q#5" && q.QuestState == 2);
            var retry = await Execute(request);
            Assert.Equal(saved.NodeId, Read<ScFactoryOpRet>(Assert.Single(retry).Body).Place!.NodeId);
            request.Index = "second-storage";
            var noItem = await Execute(request, 74);
            Assert.Equal((int)FactoryOpRetCode.NoBuildingItem, Read<ScFactoryOpRet>(Assert.Single(noItem).Body).RetCode);
            Assert.Single(interest.Inventory.FactoryNodes, n => n.TemplateId == "storager_1");

            async Task<List<(CsHead Head, byte[] Body)>> Execute(CsFactoryOp op, ulong sequence = 73)
            {
                using var body = new MemoryStream(); Serializer.Serialize(body, op);
                using var output = new MemoryStream();
                await server.FactoryCommands.HandleFactoryOpAsync(
                    server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = sequence });
                return Frames(output.ToArray());
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    [Fact]
    public async Task SceneLoad_PublishesNewRegionAfterReply_AndSwitchesExistingRegionOnRevisit()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Private)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Private)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-region-load-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "region-load" };
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, "map01_lv001");
            var spawn = SceneSpawnResolver.Resolve("map01_lv002", tables, levels);
            interest.TransitionToScene("map01_lv002", tables.GetSceneId("map01_lv002"), spawn.Position, spawn.Rotation);
            var first = await Load();
            int replyIndex = first.FindIndex(f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
            int contextIndex = first.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactorySyncContext);
            Assert.True(replyIndex >= 0 && contextIndex > replyIndex);
            Assert.Equal(91UL, first[replyIndex].Head.UpSeqId);
            Assert.Equal(["areaId201"], Read<ScSelfSceneInfo>(first[replyIndex].Body).UnlockArea);
            Assert.Equal("test01", Read<ScFactorySyncContext>(first[contextIndex].Body).CurrentRegion);
            var area = Read<ScSceneUnlockArea>(Assert.Single(first, f => f.Head.MsgId == (int)CmdId.ScSceneUnlockArea).Body);
            Assert.Equal("map01_lv002", area.SceneName); Assert.Equal("areaId201", area.AreaId);
            var second = await Load();
            Assert.DoesNotContain(second, f => f.Head.MsgId == (int)CmdId.ScFactorySyncContext);
            var switched = Read<ScFactoryModifyContext>(Assert.Single(second, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyContext).Body);
            Assert.Equal("test01", switched.CurrentRegion);
            Assert.Contains(second, f => f.Head.MsgId == (int)CmdId.ScFactoryModify);

            async Task<List<(CsHead Head, byte[] Body)>> Load()
            {
                using var body = new MemoryStream(); Serializer.Serialize(body, new CsSceneLoadFinish { SceneName = interest.CurrentScene });
                using var output = new MemoryStream();
                await (Task)typeof(GameServer).GetMethod("HandleSceneLoadFinishAsync", Private)!.Invoke(server,
                    [output, body.ToArray(), new CsHead { UpSeqId = 91 }, interest, CancellationToken.None])!;
                return Frames(output.ToArray());
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static List<(CsHead Head, byte[] Body)> Frames(byte[] bytes)
    {
        var result = new List<(CsHead, byte[])>();
        for (int offset = 0; offset < bytes.Length;)
        {
            int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
            result.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
            offset += 3 + h + b;
        }
        return result;
    }
}
