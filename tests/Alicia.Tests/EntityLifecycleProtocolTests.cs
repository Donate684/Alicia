using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class EntityLifecycleProtocolTests
{
    [Theory]
    [InlineData(20008UL, 0)]
    [InlineData(20008UL, 2)]
    [InlineData(20004UL, 0)]
    [InlineData(20004UL, 2)]
    [InlineData(258UL, 0)]
    [InlineData(258UL, 2)]
    public async Task AuthoredCreate_MaterializesEveryEntityKind_WithStableIdentityAndNoDuplicate(ulong id, int operation)
    {
        using var context = new Context();
        context.Interest.HideEntities([id]);
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var frames = await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity
            { SceneName = "map01_lv002", EntityInfos = [new() { Id = id, EntityOpType = operation }] });
            Assert.Equal((int)CmdId.ScSceneCreateEntity, frames[0].Head.MsgId);
            Assert.Equal(77UL, frames[0].Head.UpSeqId);
            Assert.Equal(id, Read<ScSceneCreateEntity>(frames[0].Body).Id);
            Assert.True(context.Interest.IsEntityVisible(id));
            if (attempt == 0)
            {
                var enter = Read<ScObjectEnterView>(frames.Single(f => f.Head.MsgId == 21).Body);
                var ids = enter.Detail!.NpcList.Select(n => n.CommonInfo!.Id)
                    .Concat(enter.Detail.InteractiveList.Select(n => n.CommonInfo!.Id))
                    .Concat(enter.Detail.MonsterList.Select(n => n.CommonInfo!.Id));
                Assert.Equal(id, Assert.Single(ids));
            }
            else Assert.DoesNotContain(frames, f => f.Head.MsgId == 21);
        }
        Assert.Contains(id, PlayerSaveManager.LoadWorld(context.Interest.Uid, out _).RevealedEntities);
    }

    [Fact]
    public async Task CreateValidation_RejectsForeignUnknownWrongTypeAndMixedBatchesWithoutMutation()
    {
        using var context = new Context();
        context.Interest.HideEntities([20008]);
        foreach (var request in new CsSceneCreateEntity[]
        {
            new() { SceneName = "map01_lv001", EntityInfos = [new() { Id = 20008 }] },
            new() { EntityInfos = [new() { Id = 20008 }, new() { Id = 999999999 }] },
            new() { EntityInfos = [new() { Id = 20008, Type = 16 }] },
            new() { EntityInfos = [new() { Id = 20008, EntityOpType = 99 }] }
        })
        {
            string before = JsonSerializer.Serialize(context.Interest.ExportWorldSave());
            var frames = await context.Execute("HandleCreateEntityAsync", request);
            Assert.DoesNotContain(frames, f => f.Head.MsgId is 21 or 31);
            Assert.Equal(before, JsonSerializer.Serialize(context.Interest.ExportWorldSave()));
        }
    }

    [Theory]
    [InlineData(20008UL)]
    [InlineData(258UL)]
    public async Task GenericRemoval_IsReversibleHide_NotCombatDeath(ulong id)
    {
        using var context = new Context();
        await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity { EntityInfos = [new() { Id = id }] });
        string missions = JsonSerializer.Serialize(context.Interest.Missions.ExportSave());
        var removed = await context.Execute("HandleDestroyEntityAsync", new CsSceneDestroyEntity { IdList = [id] }, hasHead: false);
        Assert.False(context.Interest.IsEntityDead(id));
        Assert.False(context.Interest.IsEntityVisible(id));
        Assert.Equal(0, Read<ScSceneDestroyEntity>(removed.Single(f => f.Head.MsgId == 32).Body).Reason);
        Assert.Equal(missions, JsonSerializer.Serialize(context.Interest.Missions.ExportSave()));
        var recreated = await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity { EntityInfos = [new() { Id = id }] });
        Assert.Contains(recreated, f => f.Head.MsgId == 21);
        context.Interest.MarkEntityKilled(id);
        var dead = await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity { EntityInfos = [new() { Id = id }] });
        Assert.DoesNotContain(dead, f => f.Head.MsgId == 21); // Ordinary Show cannot resurrect a true death.
        var reset = await context.Execute("HandleResetEntityAsync", new CsSceneResetEntity { IdList = [id] });
        Assert.Equal(50, reset[0].Head.MsgId);
        Assert.Equal(77UL, reset[0].Head.UpSeqId);
        Assert.Contains(reset, f => f.Head.MsgId == 21);
        Assert.False(context.Interest.IsEntityDead(id));
        Assert.True(context.Interest.IsEntityVisible(id));
    }

    [Fact]
    public async Task NpcTransform_IsAppliedAfterEveryMaterialization_IncludingReentry()
    {
        using var context = new Context();
        context.Interest.HideEntities([20008]);
        context.Interest.ApplyNpcTransforms(context.Scene, new Dictionary<ulong, NpcTransform>
        { [20008] = new() { Position = new(205, 30, 120), Rotation = new(0, 80, 0) } });
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var frames = await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity { EntityInfos = [new() { Id = 20008 }] });
            Assert.Equal([31, 21, (int)CmdId.ScMoveObjectMove], frames.Select(f => f.Head.MsgId));
            var move = Read<ScMoveObjectMove>(frames[2].Body);
            Assert.True(move.ServerNotify);
            Assert.Equal(205, Assert.Single(move.MoveInfo).MotionInfo!.Position!.X);
            context.Interest.UpdatePosition(context.Scene, new(500, 30, 120), null);
        }
    }

    [Fact]
    public void ResetActions_HonorFinalHide_AndRejectUnknownSingleTargets()
    {
        var script = new LvLevelScript { ScriptId = 1, EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],"actionList":[
        {"$type":"ResetEntityList","_ID":1,"_targetList":{"paramSource":0,"constValue":[{"logicId":99}]},"_nextID":2},
        {"$type":"HideEntity","_ID":2,"_target":{"constValue":{"logicId":99}},"_nextID":-1}],"getterList":[]}}
        """ };
        var effects = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Contains(99UL, effects.ResetEntityIds);
        Assert.Contains(99UL, effects.HideEntityIds);
        Assert.Empty(effects.ShowEntityIds);
        script.EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],"actionList":[
        {"$type":"ShowEntity","_ID":1,"_target":{"paramSource":4,"path":"unknown"},"_nextID":-1}],"getterList":[]}}
        """;
        effects = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Empty(effects.ShowEntityIds);
        Assert.Contains(effects.Trace, t => t.Status == "blocked");
    }

    [Fact]
    public async Task InteractiveReset_UsesNativeResetForLiveActor_AndEnterWhenAbsent()
    {
        using var context = new Context();
        await context.Execute("HandleCreateEntityAsync", new CsSceneCreateEntity { EntityInfos = [new() { Id = 20004 }] });
        var live = await context.Execute("HandleResetEntityAsync", new CsSceneResetEntity { IdList = [20004] });
        Assert.Equal(50, Assert.Single(live).Head.MsgId);
        context.Interest.MarkEntityKilled(20004);
        var absent = await context.Execute("HandleResetEntityAsync", new CsSceneResetEntity { IdList = [20004] });
        Assert.Equal([50, 21], absent.Select(f => f.Head.MsgId));
        Assert.False(context.Interest.IsEntityDead(20004));
        string before = JsonSerializer.Serialize(context.Interest.ExportWorldSave());
        var invalid = await context.Execute("HandleResetEntityAsync", new CsSceneResetEntity { IdList = [20004, 999999999] });
        Assert.DoesNotContain(invalid, f => f.Head.MsgId is 50 or 21);
        Assert.Equal(before, JsonSerializer.Serialize(context.Interest.ExportWorldSave()));
    }

    [Fact]
    public void EntityState_SurvivesTravelAndReload_WithoutCrossSceneIdLeakage()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var first = new SceneData { SceneId = "first" };
        first.Npcs.Add(new() { LevelLogicId = 99, EntityType = 256, DefaultHide = true });
        first.Enemies.Add(new() { LevelLogicId = 100, EntityType = 16 });
        first.Interactives.Add(new() { LevelLogicId = 101, EntityType = 32 });
        first.RebuildIndexes();
        var interest = new SceneInterestManager();
        interest.InitializeScene(first, "first", 1, new(), new(), resetDead: false);
        interest.RevealEntities(first, [99]);
        interest.MarkEntityKilled(100);
        interest.HideEntities([101]);
        interest.TransitionToScene("second", 2, new(), new());
        Assert.False(interest.IsEntityRevealed(99));
        Assert.False(interest.IsEntityDead(100));
        var saved = JsonSerializer.Deserialize<WorldSaveState>(JsonSerializer.Serialize(interest.ExportWorldSave()))!;
        var restored = new SceneInterestManager();
        restored.LoadSaves("test", saved, new(), new(), new(), tables);
        restored.TransitionToScene("first", 1, new(), new());
        restored.InitializeScene(first, "first", 1, new(), new(), resetDead: false);
        Assert.True(restored.IsEntityVisible(99));
        Assert.True(restored.IsEntityDead(100));
        Assert.False(restored.IsEntityVisible(101));
        Assert.Equal("explicitly-hidden", restored.GetEntityVisibilityReason(first.InteractivesById[101]));
        Assert.Null(restored.RevealEntities(new SceneData { SceneId = "foreign" }, [888]));
        Assert.False(restored.IsEntityRevealed(888));
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));

    private sealed class Context : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-entities-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolated;
        public GameServer Server { get; } = new();
        public SceneInterestManager Interest { get; } = new() { Uid = "entities-test" };
        public SceneData Scene { get; }
        public Context()
        {
            _isolated = PlayerSaveManager.UseIsolatedRoot(_root);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(Server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(Server)!;
            tables.LoadFromAssets(); levels.LoadFromAssets(); Interest.EnsureCharProfilesAndTeams(tables);
            Scene = levels.GetScene("map01_lv002")!;
            Interest.TransitionToScene(Scene.SceneId, 2, new(210, 30, 120), new());
            Interest.InitializeScene(Scene, Scene.SceneId, 2, Interest.Position, Interest.Rotation, resetDead: false);
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Execute<T>(string method, T request, bool hasHead = true)
        {
            using var input = new MemoryStream(); Serializer.Serialize(input, request);
            using var output = new MemoryStream();
            object[] args = hasHead ? [output, input.ToArray(), new CsHead { UpSeqId = 77 }, Interest, CancellationToken.None]
                : [output, input.ToArray(), Interest, CancellationToken.None];
            await (Task)typeof(GameServer).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Server, args)!;
            var bytes = output.ToArray(); var frames = new List<(CsHead, byte[])>();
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
            Server.Dispose(); _isolated.Dispose();
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }
    }
}
