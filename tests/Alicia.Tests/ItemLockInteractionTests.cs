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
        public async Task<List<(CsHead Head, byte[] Body)>> Trigger(ulong id, string ev = "Unlock", Dictionary<string, DynamicParameter>? properties = null)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, new CsSceneInteractiveEventTrigger
                { SceneName = Interest.CurrentScene, Id = id, EventName = ev, Properties = properties ?? [] });
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleInteractiveTriggerAsync", Private)!.Invoke(Server,
                [output, body.ToArray(), new CsHead { UpSeqId = 77 }, Interest, CancellationToken.None])!;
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
