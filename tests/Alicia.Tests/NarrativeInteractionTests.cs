using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class NarrativeInteractionTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task RealClue_DefaultEmptyPersistsCollectionAndAdvancesOnlyItsObjective_Once()
    {
        using var context = new Context();
        context.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#dd7dhj"), context.Tables.Missions);
        string inventory = JsonSerializer.Serialize(context.Interest.Inventory.ExportSave());
        var frames = await context.Trigger(20030, "default_empty");
        Assert.True(context.Interest.TryGetInteractiveBool(20030, "is_collected", out bool collected) && collected);
        var changed = Read<ScSceneUpdateInteractiveProperty>(frames.First(f => f.Head.MsgId == 28).Body);
        Assert.Equal(20030UL, changed.Id);
        Assert.False(changed.ClientOperate);
        Assert.True(changed.Properties["is_collected"].ValueBoolList.Single());
        Assert.Equal(77UL, frames.Single(f => f.Head.MsgId == 56).Head.UpSeqId);
        Assert.False(context.Interest.Missions.IsQuestProcessing("mission_mai_e1m6_q#dd7dhj"));
        Assert.Equal(inventory, JsonSerializer.Serialize(context.Interest.Inventory.ExportSave()));
        var saved = PlayerSaveManager.LoadWorld(context.Interest.Uid, out _);
        Assert.True(saved.InteractivePropertiesByScene["map01_lv002"][20030]["is_collected"].ValueBoolList.Single());
        string missions = JsonSerializer.Serialize(context.Interest.Missions.ExportSave());
        var repeated = await context.Trigger(20030, "default_empty");
        Assert.DoesNotContain(repeated, f => f.Head.MsgId == 28);
        Assert.Equal(missions, JsonSerializer.Serialize(context.Interest.Missions.ExportSave()));
        Assert.Equal(inventory, JsonSerializer.Serialize(context.Interest.Inventory.ExportSave()));
    }

    [Fact]
    public async Task OtherMapAndArbitraryId_UseSameEventContract_WithoutCompletingUnrelatedQuest()
    {
        using var context = new Context();
        var scene = context.Levels.GetScene("map01_lv001")!;
        scene.Interactives.Add(new() { LevelLogicId = 987654, EntityType = 32,
            EntityDataIdKey = "int_trigger_narrative_uber", Properties = [new()
            { Key = "max_count", Value = new() { Type = 3, ValueArray = [new() { ValueBit64 = 3 }] } }] });
        scene.RebuildIndexes();
        context.Interest.TransitionToScene(scene.SceneId, 21, new(), new());
        context.Interest.InitializeScene(scene, scene.SceneId, 21, new(), new(), resetDead: false);
        context.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#dd7dhj"), context.Tables.Missions);
        string before = JsonSerializer.Serialize(context.Interest.Missions.ExportSave());
        await context.Trigger(987654, "default_empty"); // Client emits only after reaching count, not on each read.
        Assert.True(context.Interest.TryGetInteractiveBool(987654, "is_collected", out bool collected) && collected);
        Assert.Equal(before, JsonSerializer.Serialize(context.Interest.Missions.ExportSave()));
    }

    [Theory]
    [InlineData(-1, "", "default_empty")]
    [InlineData(1, "reward_for_other_contract", "default_empty")]
    [InlineData(1, "reward_for_other_contract", "default_key")]
    public async Task RepeatableAndKeyedNarratives_AreNotMistakenForFreeCollection(long limit, string key, string eventName)
    {
        using var context = new Context();
        context.Interest.UpdateInteractiveProperties(20030, new Dictionary<string, DynamicParameter>
        {
            ["max_count"] = new() { ValueType = 3, ValueIntList = [limit] },
            ["key"] = new() { ValueType = 7, ValueStringList = [key] }
        });
        string inventory = JsonSerializer.Serialize(context.Interest.Inventory.ExportSave());
        await context.Trigger(20030, eventName);
        Assert.False(context.Interest.TryGetInteractiveBool(20030, "is_collected", out bool value) && value);
        Assert.Equal(inventory, JsonSerializer.Serialize(context.Interest.Inventory.ExportSave()));
    }

    [Theory]
    [InlineData("default", false, false)]
    [InlineData("unknown", false, false)]
    [InlineData("default_empty", true, false)]
    [InlineData("default_empty", false, true)]
    public async Task UnrelatedEventsAndDeadOrDisabledTargets_DoNotCollect(string eventName, bool dead, bool disabled)
    {
        using var context = new Context();
        if (dead) context.Interest.MarkEntityKilled(20030);
        if (disabled) context.Interest.UpdateInteractiveProperties(20030, new Dictionary<string, DynamicParameter>
            { ["is_collectable"] = new() { ValueType = 1, ValueBoolList = [false] } });
        await context.Trigger(20030, eventName);
        Assert.False(context.Interest.TryGetInteractiveBool(20030, "is_collected", out bool value) && value);
    }

    private sealed class Context : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-narrative-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _scope;
        public GameServer Server { get; } = new();
        public SceneInterestManager Interest { get; } = new() { Uid = "isolated-narrative" };
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public Context()
        {
            _scope = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Private)!.GetValue(Server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Private)!.GetValue(Server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
            Interest.TransitionToScene("map01_lv002", 2, new(145, 36, 229), new());
            Interest.InitializeScene(Levels.GetScene("map01_lv002"), "map01_lv002", 2, Interest.Position, new(), resetDead: false);
            Interest.RevealEntities(Levels.GetScene("map01_lv002"), [20030]);
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Trigger(ulong id, string eventName)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, new CsSceneInteractiveEventTrigger { SceneName = Interest.CurrentScene, Id = id, EventName = eventName });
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
