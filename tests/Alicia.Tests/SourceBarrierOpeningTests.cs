using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SourceBarrierOpeningTests
{
    private const string Mission = "mission_mai_e2m5", Map = "map01_lv006";
    private static readonly ulong[] Targets = [21292,21593,21598,21599,21600,21601];

    [Fact]
    public async Task ActualSwitchProperty_OpensOnlyOriginalBarrierGroup_AfterCorrelatedAck()
    {
        using var c = new Context(); c.Prepare();
        string missions = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        c.Player.RevealEntities(c.Scene, [21419]);
        var frames = await c.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty,
            Read<CsSceneUpdateLevelScriptProperty>(Convert.FromBase64String("CgttYXAwMV9sdjAwNhC2nAEaEQoGaXNEb25lEgcIARABGgEB")));
        Assert.Equal((int)CmdId.ScSceneUpdateLevelScriptProperty, frames[0].Head.MsgId); Assert.Equal(661UL, frames[0].Head.UpSeqId);
        var removed = frames.Where(f => f.Head.MsgId == 22).SelectMany(f => Read<ScObjectLeaveView>(f.Body).ObjList).Select(o => o.ObjId).ToHashSet();
        Assert.Subset(removed, Targets.ToHashSet());
        AssertOpened(c);
        Assert.Equal(missions, JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46 or 111 or 131);
        var world = PlayerSaveManager.LoadWorld(c.Player.Uid, out _);
        Assert.True(Targets.All(id => world.HiddenEntitiesByScene![Map].Contains(id)));
        Assert.DoesNotContain(21419UL, world.HiddenEntitiesByScene![Map]);
        Assert.False(c.Player.IsEntityDead(21599));
        var repeat = await c.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty,
            Read<CsSceneUpdateLevelScriptProperty>(Convert.FromBase64String("CgttYXAwMV9sdjAwNhC2nAEaEQoGaXNEb25lEgcIARABGgEB")));
        Assert.DoesNotContain(repeat, f => f.Head.MsgId == 22);
    }

    [Fact]
    public async Task AlreadyCompletedSwitch_ReconcilesOnRealMovement_AndPersistsAcrossReload()
    {
        using var c = new Context(); c.Prepare(done: true);
        await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new() { ObjId = c.Player.LeaderObjId,
            MotionInfo = new() { Position = new(571.6945f,54.23699f,327.55618f), Rotation = new() } }] });
        AssertOpened(c);
        var loaded = new SceneInterestManager { Uid = c.Player.Uid };
        loaded.LoadSaves(loaded.Uid, PlayerSaveManager.LoadWorld(loaded.Uid, out _), new(), c.Player.Missions.ExportSave(), c.Player.LevelScripts.ExportSave(), c.Tables);
        Assert.True(Targets.All(id => loaded.ExportWorldSave().HiddenEntitiesByScene![Map].Contains(id)));
        await c.Sync(); AssertOpened(c);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UnfinishedSwitchOrDisabledOwner_DoesNotOpen(bool disabled)
    {
        using var c = new Context(); c.Prepare(done: disabled, disabled: disabled);
        string before = JsonSerializer.Serialize(c.Player.ExportWorldSave());
        await c.Sync();
        Assert.Equal(before, JsonSerializer.Serialize(c.Player.ExportWorldSave()));
    }

    [Fact]
    public async Task DestroyedMudCore_AloneDoesNotReplaceTheSwitchCondition()
    {
        using var c = new Context(); c.Prepare();
        c.Player.MarkEntityKilled(20610); c.Player.MarkEntityKilled(20915);
        await c.Sync();
        Assert.False(c.Player.ExportWorldSave().HiddenEntitiesByScene?.GetValueOrDefault(Map)?.Contains(21599) == true);
    }

    [Fact]
    public async Task FailedWorldSave_DoesNotChangeRuntimeVisibility_ValidRetryWorks()
    {
        using var c = new Context(); c.Prepare(done: true);
        PlayerSaveManager.SaveWorld(c.Player.Uid,c.Player.ExportWorldSave());
        string before = JsonSerializer.Serialize(c.Player.ExportWorldSave());
        string file = Path.Combine(c.Root,c.Player.Uid,Alicia.Core.Server.SaveArchive.FileName);
        byte[] saved = File.ReadAllBytes(file);
        using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read)) await c.Sync();
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.ExportWorldSave()));
        Assert.Equal(saved,File.ReadAllBytes(file));
        await c.Sync(); AssertOpened(c);
    }

    private static void AssertOpened(Context c) => Assert.True(Targets.All(id =>
        c.Player.ExportWorldSave().HiddenEntitiesByScene?.GetValueOrDefault(Map)?.Contains(id) == true));

    [Theory]
    [InlineData("callback")]
    [InlineData("foreign-target")]
    [InlineData("side-effect")]
    [InlineData("cycle")]
    [InlineData("dynamic-getter")]
    public async Task UnprovenOpeningShapes_DoNotHideAnything(string variant)
    {
        using var c = new Context(); c.Prepare(done: true);
        var owner = c.Scene.ScriptsById[20026];
        var graph = JsonNode.Parse(owner.EmbeddedActionMap!)!;
        var map = graph["dataMap"]!;
        var action = map["actionList"]!.AsArray().Single(n => (int)n!["_ID"]! == 2)!;
        switch (variant)
        {
            case "callback": action["_waitForCallback"]!["constValue"] = true; break;
            case "foreign-target": action["_target"]!["constValue"]!["logicId"] = 21419; break;
            case "side-effect": action["$type"] = "Beyond.Gameplay.Actions.PlayRadio, Gameplay.Beyond"; break;
            case "cycle": action["_nextID"] = 2; break;
            case "dynamic-getter": map["getterList"]!.AsArray()[0]!["_target"]!["paramSource"] = 4; break;
        }
        owner.EmbeddedActionMap = graph.ToJsonString();
        string before = JsonSerializer.Serialize(c.Player.ExportWorldSave());
        await c.Sync();
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.ExportWorldSave()));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-source-barrier-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneData Scene { get; private set; } = null!;
        public string Root => _root;
        public SceneInterestManager Player { get; } = new() { Uid = "source-barrier-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets(); Scene = levels.GetScene(Map)!;
        }
        public void Enter(string quest) => Player.LoadSaves(Player.Uid,
            new() { SceneName = Map, PosX = 683.75f, PosY = 68.53f, PosZ = 120.48f },
            new(), StoryNpcTrackingTests.At(Mission, quest), new(), Tables);
        public async Task Sync()
        {
            using var stream = new MemoryStream();
            await BarrierVisibilityProjection.SyncAsync(new(stream, Player, (IServerTransport)_server), Scene);
        }
        public void Prepare(bool done = false, bool disabled = false)
        {
            Enter("mission_mai_e2m5_q#085");
            Player.LevelScripts.SyncScene(Map, Scene);
            Player.LevelScripts.SetClientActive(Map, 20022, true, Scene);
            Player.LevelScripts.SetClientActive(Map, 20026, true, Scene);
            Player.LevelScripts.UpdateProperties(Map, 20022, new() { ["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [done] } }, Scene);
            if (disabled) Player.LevelScripts.DeactivateScripts(Map, [20026]);
            Player.RevealEntities(Scene, Targets);
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "source-barrier-test", Player, CancellationToken.None])!;
            var bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(_root, true); }
    }
}
