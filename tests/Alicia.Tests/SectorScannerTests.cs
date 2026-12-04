using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SectorScannerTests
{
    private static readonly int[] ScannerPacketOrder = [39, 215, (int)CmdId.ScFactoryModify, 56, 28, 45];

    [Theory]
    [InlineData("map01_lv003", 20031UL, "areaId301")]
    [InlineData("map01_lv005", 140060UL, "areaId501")]
    [InlineData("map01_lv006", 70001UL, "areaId601")]
    [InlineData("map01_lv006", 70173UL, "areaId602")]
    public async Task RealUnlockRpc_OpensOnlyAuthoredArea_PersistsAndReplays(string scene, ulong id, string area)
    {
        using var c = new Context(); c.Enter(scene, id);
        string markId = c.Tables.MapMarks.Values.Single(mark => mark.LogicId == id && mark.LevelId == scene &&
            mark.MarkInfoId == "mark_fac_unlocker").MarkInsId;
        Assert.DoesNotContain(c.Areas(), a => a.UnlockAreaId.Contains(area));
        Assert.Equal(1, c.MapMark(markId).MarkState);
        var beforeInventory = JsonSerializer.Serialize(c.Player.ExportInventorySave());
        var request = new CsSceneInteractiveEventTrigger { SceneName = scene, Id = id, EventName = "unlock",
            Properties = new() { ["area_id"] = new() { ValueType = 3, ValueStringList = ["areaId101"] } } };
        var frames = await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, request);
        var opened = Read<ScSceneUnlockArea>(Assert.Single(frames, f => f.Head.MsgId == 39).Body);
        Assert.Equal(scene, opened.SceneName); Assert.Equal(area, opened.AreaId);
        Assert.Equal(77UL, Assert.Single(frames, f => f.Head.MsgId == 56).Head.UpSeqId);
        Assert.Equal(ScannerPacketOrder, frames.Select(f => f.Head.MsgId));
        var capacity = Read<ScFactoryModifyRegionScene>(Assert.Single(frames, f => f.Head.MsgId == 215).Body);
        Assert.Equal(scene, capacity.SceneName);
        Assert.Equal("test01", capacity.Name);
        Assert.Equal(c.Tables.SceneAreas[area].Bandwidth, capacity.Bandwidth!.Max);
        Assert.Equal(c.Tables.SceneAreas[area].SpecialBuildingCount, capacity.Bandwidth.SpMax);
        var scan = Read<ScSceneUpdateInteractiveProperty>(Assert.Single(frames, f => f.Head.MsgId == 28).Body);
        Assert.Equal(id, scan.Id);
        Assert.False(scan.ClientOperate);
        Assert.False(Assert.Single(scan.Properties["is_available"].ValueBoolList));
        var highlighted = Assert.Single(Read<ScSceneMapMarkModify>(frames[^1].Body).ChangedList);
        Assert.Equal(markId, highlighted.MarkInstId);
        Assert.Equal(2, highlighted.MarkState);
        Assert.Equal(new[] { area }, c.Player.UnlockedSceneAreas);
        Assert.Equal(beforeInventory, JsonSerializer.Serialize(c.Player.ExportInventorySave()));
        Assert.Equal(area, c.Player.GetInteractiveProperties(id)!["area_id"].ValueStringList.Single());
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, request), f => f.Head.MsgId == 28);
        Assert.Single(c.Player.UnlockedSceneAreas);
        var world = PlayerSaveManager.LoadWorld(c.Player.Uid, out _);
        Assert.Contains(area, world.UnlockedSceneAreas!);
        c.Player.LoadSaves(c.Player.Uid, world, c.Player.ExportInventorySave(), new(), new(), c.Tables);
        c.Enter(scene, id);
        Assert.True(c.Player.TryGetInteractiveBool(id, "is_available", out bool available));
        Assert.False(available);
        Assert.Contains(c.Areas(), a => a.SceneId == scene && a.UnlockAreaId.Contains(area));
        Assert.Contains(await c.SyncAreas(), f => f.Head.MsgId == 39 && Read<ScSceneUnlockArea>(f.Body).AreaId == area);
        c.Player.TransitionToScene("map01_lv001", c.Tables.GetSceneId("map01_lv001"), new(), new());
        Assert.Contains(c.Areas(), a => a.SceneId == scene && a.UnlockAreaId.Contains(area));
        Assert.Equal(2, c.MapMark(markId).MarkState);
        var staleRequest = await c.Dispatch(CmdId.CsSceneMapMarkUpdateState, new CsSceneMapMarkUpdateState
        {
            MarkInstId = markId,
            MarkState = 1
        });
        Assert.Equal(2, Assert.Single(Read<ScSceneMapMarkModify>(Assert.Single(staleRequest).Body).ChangedList).MarkState);
    }

    [Fact]
    public void FactoryContext_CountsPlacedBuildingsAndOnlyUnlockedAreasInTheirOwnScene()
    {
        using var c = new Context();
        const string park = "map01_lv005";
        const string center = "map01_lv006";
        c.Enter(center, 70173);
        SavedFactoryNode[] nodes =
        [
            new() { NodeId = 100, SceneName = park, TemplateId = "travel_pole_1" },
            new() { NodeId = 101, SceneName = center, TemplateId = "travel_pole_2", Disabled = true },
            new() { NodeId = 102, SceneName = center, TemplateId = "travel_pole_1" }
        ];
        c.Player.UnlockedSceneAreas.UnionWith(["areaId501", "areaId601"]);

        var parkCapacity = c.FactoryCapacity(park, nodes);
        var centerCapacity = c.FactoryCapacity(center, nodes);
        Assert.Equal((3, 50, 1, 12), (parkCapacity.Current, parkCapacity.Max, parkCapacity.SpCurrent, parkCapacity.SpMax));
        Assert.Equal((6, 50, 2, 6), (centerCapacity.Current, centerCapacity.Max, centerCapacity.SpCurrent, centerCapacity.SpMax));
        c.Player.UnlockedSceneAreas.Add("areaId602");
        centerCapacity = c.FactoryCapacity(center, nodes);
        Assert.Equal((100, 12), (centerCapacity.Max, centerCapacity.SpMax));
        c.Enter(park, 140060);
        Assert.Equal(0, c.FactoryContext().Regions.Single().Blackboard!.Power!.PowerSaveMax);
    }

    [Fact]
    public async Task LegacyArea_CanFinishScannerOnce_OnlyThroughItsOwnUnlockEvent()
    {
        using var c = new Context();
        const ulong id = 140060;
        const string scene = "map01_lv005";
        c.Enter(scene, id);
        c.Player.UnlockedSceneAreas.Add("areaId501");
        await c.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = id,
            Properties = new() { ["is_available"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] } }
        });
        Assert.False(c.Player.TryGetInteractiveBool(id, "is_available", out _));

        var request = new CsSceneInteractiveEventTrigger { SceneName = scene, Id = id, EventName = "unlock" };
        Assert.Contains(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, request), f => f.Head.MsgId == 28);
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, request), f => f.Head.MsgId == 28);
        Assert.Single(PlayerSaveManager.LoadWorld(c.Player.Uid, out _).UnlockedSceneAreas!);
    }

    [Fact]
    public async Task InvalidHiddenDeadForeignAndFailedSave_DoNotUnlock()
    {
        using var c = new Context(); c.Enter("map01_lv003", 20031);
        foreach (var request in new[] {
            new CsSceneInteractiveEventTrigger { SceneName = "map01_lv003", Id = 20031, EventName = "activate" },
            new CsSceneInteractiveEventTrigger { SceneName = "map01_lv006", Id = 70173, EventName = "unlock" },
            new CsSceneInteractiveEventTrigger { SceneName = "map01_lv003", Id = 999999, EventName = "unlock" } })
            Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, request), f => f.Head.MsgId == 39);
        var valid = new CsSceneInteractiveEventTrigger { SceneName = "map01_lv003", Id = 20031, EventName = "unlock" };
        File.WriteAllText(Path.Combine(c.Root, c.Player.Uid), "blocks save directory");
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, valid), f => f.Head.MsgId == 39);
        Assert.Empty(c.Player.UnlockedSceneAreas);
        Assert.False(c.Player.TryGetInteractiveBool(20031, "is_available", out _));
        c.Player.HideEntities([20031]);
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, valid), f => f.Head.MsgId == 39);
        c.Player.MarkEntityKilled(20031);
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, valid), f => f.Head.MsgId == 39);
        Assert.Empty(c.Player.UnlockedSceneAreas);
    }

    [Fact]
    public void OriginalCondition_RequiresExactSceneAndArea_AndDoesNotUnlockFromMapPresence()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var missions = new MissionManager();
        const string quest = "mission_mai_e2m1_q#22";
        missions.LoadFromSave(new() { Missions = [new() { MissionId = "mission_mai_e2m1", MissionState = 2 }],
            Quests = [new() { QuestId = quest, QuestState = 2 }] }, tables.Missions);
        var condition = tables.Missions.Get("mission_mai_e2m1")!.Quests.Single(q => q.QuestId == quest).Objectives[0].Condition!;
        Assert.Equal("map01_lv003", condition.SceneId); Assert.Equal("areaId301", condition.AreaId);
        Assert.False(missions.EvaluateSceneAreaConditions([new() { SceneId = "map01_lv003", UnlockAreaId = ["areaId501"] }], tables.Missions, null).HasAnyChange);
        Assert.False(missions.EvaluateSceneAreaConditions([new() { SceneId = "map01_lv005", UnlockAreaId = ["areaId301"] }], tables.Missions, null).HasAnyChange);
        Assert.True(missions.IsQuestProcessing(quest));
        Assert.True(missions.EvaluateSceneAreaConditions([new() { SceneId = "map01_lv003", UnlockAreaId = ["areaId301"] }], tables.Missions, null).HasAnyChange);
        Assert.False(missions.IsQuestProcessing(quest));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "scanner-test" };
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-scanner-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public List<AreaUnlockInfo> Areas() => _server.WorldMechanics.BuildKnownSceneAreas(Player);
        public ScFactorySyncContext FactoryContext() => _server.FactorySync.BuildClientBootstrapContext(Player);
        public ScdFactorySyncSceneBandwidth FactoryCapacity(string scene, IEnumerable<SavedFactoryNode> nodes) =>
            new FactorySceneCapacity(_server).BuildCapacity(Player, scene, nodes.Where(node => node.SceneName == scene));
        public SceneMapMark MapMark(string id) =>
            ((ScSceneMapMarkSync)typeof(GameServer).GetMethod("BuildMapMarkSyncPacket", Flags)!.Invoke(_server, [Player])!)
            .SceneMapMarkList.Single(mark => mark.MarkInstId == id);
        public async Task<List<(CsHead Head, byte[] Body)>> SyncAreas()
        {
            using var stream = new MemoryStream();
            await _server.WorldMechanics.SyncCurrentSceneAreasAsync(_server.CreateContext(stream, Player, CancellationToken.None));
            return ReadFrames(stream.ToArray());
        }
        public void Enter(string sceneName, ulong actorId)
        {
            var scene = Levels.GetScene(sceneName)!; var actor = scene.InteractivesById[actorId];
            Player.TransitionToScene(sceneName, Tables.GetSceneId(sceneName), new(actor.Position.X, actor.Position.Y, actor.Position.Z), new());
            Player.InitializeScene(scene, sceneName, Tables.GetSceneId(sceneName), Player.Position, new(), false);
            Player.RevealEntities(scene, [actorId]);
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Apply(ScriptExecutionOutput output)
        {
            using var stream = new MemoryStream();
            await _server.Story.ApplyScriptEffectsAsync(_server.CreateContext(stream, Player, CancellationToken.None), Player.CurrentScene, Array.Empty<int>(), output);
            return ReadFrames(stream.ToArray());
        }
        public Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            return Invoke("DispatchCommandCoreAsync", [(int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "scanner-test", Player, CancellationToken.None]);
        }
        private async Task<List<(CsHead Head, byte[] Body)>> Invoke(string method, object?[] args)
        {
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(_server, new object?[] { stream }.Concat(args).ToArray())!;
            return ReadFrames(stream.ToArray());
        }
        private static List<(CsHead Head, byte[] Body)> ReadFrames(byte[] bytes)
        {
            var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(Root, true); }
    }
}

