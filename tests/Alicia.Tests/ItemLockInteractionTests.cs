using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ItemLockInteractionTests
{
    private const string Battery = "item_quest_common_battery";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task RealTwoSockets_ConsumeOneEach_PersistUnlockAndKeepPowerDoorGates()
    {
        using var c = new Context();
        c.Interest.Inventory.MissionItems[Battery] = 2;
        c.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#e1be4f"), c.Tables.Missions);
        foreach (ulong id in new ulong[] { 1025, 369 })
        {
            var frames = await c.Trigger(id);
            Assert.False(c.Interest.GetInteractiveProperties(id)!["is_locked"].ValueBoolList.Single());
            Assert.Equal(id == 1025 ? 1 : 0, c.Interest.Inventory.GetTotalCount(Battery));
            Assert.Contains(frames, f => f.Head.MsgId == 101);
            var property = Read<ScSceneUpdateInteractiveProperty>(frames.First(f => f.Head.MsgId == 28).Body);
            Assert.False(property.ClientOperate);
            Assert.False(property.Properties["is_locked"].ValueBoolList.Single());
            Assert.False(property.Properties.ContainsKey("is_on")); // Installation never switches power automatically.
            Assert.Equal(77UL, frames.Single(f => f.Head.MsgId == 56).Head.UpSeqId);
            Assert.True(c.Interest.Missions.IsQuestProcessing("mission_mai_e1m6_q#25f7d8"));
            Assert.False(c.Interest.TryGetInteractiveBool(72, "is_opened", out bool opened) && opened);
            var saved = PlayerSaveManager.LoadWorld(c.Interest.Uid, out _);
            Assert.False(saved.InteractivePropertiesByScene["map01_lv002"][id]["is_locked"].ValueBoolList.Single());
            var inventory = PlayerSaveManager.LoadInventory(c.Interest.Uid);
            Assert.Equal(id == 1025 ? 1 : 0, inventory.MissionItems.GetValueOrDefault(Battery));
            string before = JsonSerializer.Serialize(c.Interest.Inventory.ExportSave());
            var repeat = await c.Trigger(id);
            Assert.DoesNotContain(repeat, f => f.Head.MsgId is 101 or 28);
            Assert.Equal(before, JsonSerializer.Serialize(c.Interest.Inventory.ExportSave()));
        }
    }

    [Fact]
    public async Task PoweredCampGate_FollowsItsBatteryCircuit_AndRecoversAfterReconnect()
    {
        const string map = "map01_lv002";
        const string mission = "mission_mai_e1m6";
        using var c = new Context();
        c.Interest.Inventory.MissionItems[Battery] = 2;
        c.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "_q#e1be4f"), c.Tables.Missions);
        c.Interest.PendingTeleportOnSceneLoad = false;

        Assert.DoesNotContain(await c.SetPower(1025, true), f => IsGateDelta(f, 72));
        await c.SetPower(1025, false);
        await c.Trigger(1025);
        Assert.True(c.Interest.Missions.IsQuestProcessing(mission + "_q#25f7d8"));
        var switched = await c.SetPower(1025, true);
        Assert.Equal(77UL, switched[0].Head.UpSeqId);
        Assert.True(c.Interest.TryGetInteractiveBool(1025, "is_locked", out bool locked) && !locked);
        Assert.True(c.Interest.TryGetInteractiveBool(1025, "is_on", out bool powered) && powered);
        using var stream = new MemoryStream();
        var ctx = c.Server.CreateContext(stream, c.Interest, CancellationToken.None);
        var scene = c.Levels.GetScene(map)!;
        Assert.True(DoorStateSync.DesiredState(ctx, scene, 72));
        Assert.True(c.Interest.IsEntityVisible(72));
        Assert.DoesNotContain(switched, f => IsGateDelta(f, 72));
        Assert.True(c.Interest.TryGetInteractiveBool(72, "is_opened", out bool lowerOpen) && lowerOpen);
        Assert.True(c.Interest.Missions.IsQuestProcessing(mission + "_q#1778bc"));
        Assert.Equal(1, c.Interest.Inventory.GetTotalCount(Battery));
        Assert.False(c.Interest.TryGetInteractiveBool(81, "is_opened", out bool other) && other);
        Assert.DoesNotContain(await c.SetPower(1025, true), f => IsGateDelta(f, 72));
        Assert.DoesNotContain(await c.SetPower(1025, false), f => IsGateDelta(f, 72));
        Assert.True(c.Interest.TryGetInteractiveBool(72, "is_opened", out lowerOpen) && !lowerOpen);

        c.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "_q#9e4172"), c.Tables.Missions);
        await c.Trigger(369);
        Assert.DoesNotContain(await c.SetPower(369, true), f => IsGateDelta(f, 81));
        Assert.DoesNotContain(await c.SetPower(369, true), f => IsGateDelta(f, 81));
        var stale = Assert.Single(await c.SetInteractiveBool(81, "is_opened", false));
        Assert.Equal(77UL, stale.Head.UpSeqId);
        Assert.True(Read<ScSceneUpdateInteractiveProperty>(stale.Body).ClientOperate);
        var native = Assert.Single(await c.SetInteractiveBool(81, "is_opened", true));
        Assert.True(Read<ScSceneUpdateInteractiveProperty>(native.Body).ClientOperate);

        var saved = PlayerSaveManager.LoadWorld(c.Interest.Uid, out _);
        var properties = saved.InteractivePropertiesByScene[map];
        Assert.True(properties[81]["is_opened"].ValueBoolList.Single());
        properties[1025]["is_on"].ValueBoolList = [true];
        properties.Remove(72);
        c.Interest.LoadSaves(c.Interest.Uid, saved, c.Interest.Inventory.ExportSave(),
            StoryNpcTrackingTests.At(mission, mission + "_q#25f7d8"), new(), c.Tables);
        c.Interest.InitializeScene(scene, map, 2, c.Interest.Position, new(), resetDead: false);
        c.Interest.PendingTeleportOnSceneLoad = false;
        var enter = new ScObjectEnterView
        {
            Detail = new()
            {
                InteractiveList = [c.Interest.Visibility.ToSceneInteractive(scene.InteractivesById[72])]
            }
        };
        DoorStateSync.ProjectSpawn(ctx, scene, enter);
        Assert.True(Assert.Single(enter.Detail.InteractiveList).Properties["is_opened"].ValueBoolList.Single());
        await DoorStateSync.SyncAsync(ctx, scene, c.Server);
        Assert.True(c.Interest.Missions.IsQuestProcessing(mission + "_q#1778bc"));
        Assert.True(PlayerSaveManager.LoadWorld(c.Interest.Uid, out _).InteractivePropertiesByScene[map][72]["is_opened"].ValueBoolList.Single());

        static bool IsGateDelta((CsHead Head, byte[] Body) frame, ulong gate)
        {
            if (frame.Head.MsgId != (int)CmdId.ScSceneUpdateInteractiveProperty) return false;
            var packet = Read<ScSceneUpdateInteractiveProperty>(frame.Body);
            return packet.Id == gate && !packet.ClientOperate && packet.Properties.ContainsKey("is_opened");
        }
    }

    [Fact]
    public void CampGateCircuits_EnterTogetherAndStayLoadedOutsideNormalInterestRadius()
    {
        using var c = new Context();
        const string map = "map01_lv002";
        var scene = c.Levels.GetScene(map)!;
        ulong[] circuit = [72, 81, 359, 369, 1025, 1058, 1061, 1086, 1098];
        var far = new Vector(900, 30, 900);
        c.Interest.TransitionToScene(map, 2, far, new());
        var initial = c.Interest.InitializeScene(scene, map, 2, far, new(), resetDead: false);
        var streamed = initial.Interactives.Select(actor => actor.CommonInfo!.Id).ToHashSet();
        Assert.All(circuit, id => Assert.Contains(id, streamed));
        Assert.DoesNotContain(20037UL, streamed);

        c.Interest.UpdatePosition(scene, new Vector(102.616f, 30.844f, 195.039f), null);
        var (_, leave) = c.Interest.UpdatePosition(scene, far, null);
        Assert.All(circuit, id => Assert.True(c.Interest.IsEntityVisible(id)));
        Assert.DoesNotContain(leave?.ObjList ?? [], actor => circuit.Contains(actor.ObjId));
    }

    [Fact]
    public async Task AnyMapAuthoredCost_ConsumesAcrossSplitStores_AndDoesNotTrustRequestCost()
    {
        using var c = new Context();
        var scene = c.Levels.GetScene("map01_lv001")!;
        scene.Interactives.Add(new() { LevelLogicId = 987654, EntityType = 32, EntityDataIdKey = "int_eswitch_lock",
            Properties = [new() { Key = "count", Value = new() { Type = 3, ValueArray = [new() { ValueBit64 = 4 }] } }] });
        scene.RebuildIndexes();
        c.Interest.TransitionToScene(scene.SceneId, 21, new(), new());
        c.Interest.InitializeScene(scene, scene.SceneId, 21, new(), new(), resetDead: false);
        c.Interest.Inventory.LoadFromSave(new()
        {
            MissionItems = new() { [Battery] = 1 }, FactoryItems = new() { [Battery] = 1 },
            SpecialItems = new() { [Battery] = 1 }, BagGrids = [new() { GridIndex = 0, Id = Battery, Count = 1 }]
        }, c.Tables);
        await c.Trigger(987654, properties: new() { ["count"] = new() { ValueType = 3, ValueIntList = [0] } });
        Assert.Equal(0, c.Interest.Inventory.GetTotalCount(Battery));
        Assert.False(c.Interest.GetInteractiveProperties(987654)!["is_locked"].ValueBoolList.Single());
    }

    [Theory]
    [InlineData(0, false, "Unlock")]
    [InlineData(2, true, "Unlock")]
    [InlineData(2, false, "unlock")]
    public async Task InsufficientOrDeadOrWrongEvent_KeepInventoryAndLock(long count, bool dead, string ev)
    {
        using var c = new Context();
        c.Interest.Inventory.MissionItems[Battery] = count;
        if (dead) c.Interest.MarkEntityKilled(1025);
        string before = JsonSerializer.Serialize(c.Interest.Inventory.ExportSave());
        await c.Trigger(1025, ev);
        Assert.True(c.Interest.GetInteractiveProperties(1025)!["is_locked"].ValueBoolList.Single());
        Assert.Equal(before, JsonSerializer.Serialize(c.Interest.Inventory.ExportSave()));
    }

    private sealed class Context : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-itemlock-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _scope;
        public GameServer Server { get; } = new();
        public SceneInterestManager Interest { get; } = new() { Uid = "isolated-itemlock" };
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public Context()
        {
            _scope = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Private)!.GetValue(Server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Private)!.GetValue(Server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
            Interest.TransitionToScene("map01_lv002", 2, new(110, 32, 175), new());
            Interest.InitializeScene(Levels.GetScene("map01_lv002"), "map01_lv002", 2, Interest.Position, new(), resetDead: false);
        }
        public Task<List<(CsHead Head, byte[] Body)>> Trigger(ulong id, string ev = "Unlock", Dictionary<string, DynamicParameter>? properties = null) =>
            Dispatch(new CsSceneInteractiveEventTrigger
                { SceneName = Interest.CurrentScene, Id = id, EventName = ev, Properties = properties ?? [] },
                Server.WorldInteraction.HandleInteractiveTriggerAsync);

        public Task<List<(CsHead Head, byte[] Body)>> SetPower(ulong id, bool on) =>
            SetInteractiveBool(id, "is_on", on);

        public Task<List<(CsHead Head, byte[] Body)>> SetInteractiveBool(ulong id, string key, bool value) =>
            Dispatch(new CsSceneUpdateInteractiveProperty
            {
                SceneName = Interest.CurrentScene, Id = id,
                Properties = new() { [key] = new() { ValueType = 1, RealType = 1, ValueBoolList = [value] } }
            }, Server.WorldInteraction.HandleUpdateInteractivePropertyAsync);

        private async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(T request, Func<SessionContext, byte[], CsHead, Task> handler)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, request);
            using var output = new MemoryStream();
            await handler(Server.CreateContext(output, Interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 77 });
            var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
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
            Server.Dispose(); _scope.Dispose();
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }
    }
    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
}
