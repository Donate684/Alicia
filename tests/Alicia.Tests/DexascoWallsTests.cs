using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DexascoWallsTests
{
    private static readonly int[] SpawnNodes = [3, 4, 5, 6];
    private static readonly ulong[] WallOrigins = [937, 935, 933, 973];

    [Fact]
    public async Task ClientWallRequestsWaitForTheFirstLeaderMovementIntoTheStartShape()
    {
        const string scene = GameServer.DexascoScene;
        using var context = new AnchorCoreStartupTests.Context();
        var outside = new Vector(182f, 43f, 287f);
        var inside = new Vector(186.819f, 43.005596f, 287.44885f);
        context.Enter("mission_mai_e1m7_q5", scene, outside);
        context.Player.IsAuthenticated = true;
        context.Player.PendingTeleportOnSceneLoad = false;
        context.Player.LevelScripts.SyncScene(scene, context.Scene);
        var shape = Assert.Single(context.Scene.ScriptsById[1].StartShapeList);
        Assert.False(LevelScriptManager.ShapeContains(shape, outside));
        Assert.True(LevelScriptManager.ShapeContains(shape, inside));
        await context.Dispatch(CmdId.CsSceneSetLevelScriptActive, new CsSceneSetLevelScriptActive
            { SceneName = scene, ScriptId = 1, IsActive = true });
        Assert.Equal(LevelScriptState.Active, context.Player.LevelScripts.GetScriptState(scene, 1));

        foreach (ulong origin in WallOrigins.Append(WallOrigins[0]))
            Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnInteractive, new GameServer.SpawnInteractiveRequest
                { SpawnType = 1, SourceScriptId = 1, BaseId = origin }));
        var checkpoint = context.Player.CaptureDiagnosticCheckpoint();
        Assert.Equal(WallOrigins, checkpoint.QueuedTemporaryInteractives);
        context.Player.RestoreDiagnosticCheckpoint(context.Player.Uid, checkpoint, context.Tables);
        Assert.Empty(Walls(await Move(outside)));
        Assert.Equal(WallOrigins, Walls(await Move(inside)).Select(wall => wall.OriginId));
        Assert.Empty(Walls(await Move(inside)));

        Task<List<(CsHead Head, byte[] Body)>> Move(Vector position) => context.Dispatch(CmdId.CsMoveObjectMove,
            new CsMoveObjectMove { MoveInfo = [new() { ObjId = context.Player.LeaderObjId, MotionInfo = new() { Position = position } }] });

        static IEnumerable<SceneInteractive> Walls(IEnumerable<(CsHead Head, byte[] Body)> frames) => frames
            .Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail?.InteractiveList ?? [])
            .Where(wall => wall.CommonInfo?.TemplateId == "int_enemy_0017_wall");
    }

    [Fact]
    public async Task NativeWallRequestsSpawnTemporaryCopiesAndResetRemovesThem()
    {
        const string scene = GameServer.DexascoScene;
        using var context = new AnchorCoreStartupTests.Context();
        context.Enter("mission_mai_e1m7_q5", scene, new(186.33463f, 42.972275f, 286.7905f));
        context.Player.IsAuthenticated = true;
        context.Player.PendingTeleportOnSceneLoad = false;
        context.Player.LevelScripts.SyncScene(scene, context.Scene);
        var request = new GameServer.SpawnInteractiveRequest { SpawnType = 1, BaseId = 937, SourceScriptId = 1 };
        Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnInteractive, request));
        context.Player.LevelScripts.ForceSetState(scene, 1, LevelScriptState.Active, context.Scene);
        var script = context.Scene.ScriptsById[1];
        var graph = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart",
            playerPosition: context.Player.Position, sceneName: scene, stateContext: context.Player.LevelScripts.StateContext);
        Assert.Equal(SpawnNodes, graph.Trace.Where(t => t.NodeType == "SpawnTempEntity" && t.Status == "deferred").Select(t => t.NodeId));

        var spawned = new List<ulong>();
        foreach (ulong origin in WallOrigins)
        {
            request.BaseId = origin;
            var frames = await context.Dispatch(CmdId.CsSceneSpawnInteractive, request);
            var wall = Assert.Single(Read<ScObjectEnterView>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScObjectEnterView).Body).Detail!.InteractiveList);
            var source = context.Scene.InteractivesById[origin];
            Assert.Equal(origin, wall.OriginId);
            Assert.Equal(source.EntityDataIdKey, wall.CommonInfo!.TemplateId);
            Assert.Equal(1, wall.CommonInfo.BelongLevelScriptId);
            Assert.Equal(source.Position.X, wall.CommonInfo.Position!.X);
            Assert.NotEqual(origin, wall.CommonInfo.Id);
            Assert.False(context.Player.IsEntityRevealed(origin));
            spawned.Add(wall.CommonInfo.Id);
            Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnInteractive, request));
        }
        Assert.Equal(4, spawned.Distinct().Count());
        var checkpoint = context.Player.CaptureDiagnosticCheckpoint();
        context.Player.RestoreDiagnosticCheckpoint(context.Player.Uid, checkpoint, context.Tables);
        Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnInteractive, request));
        request.Position = new();
        Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnInteractive, request));

        var reset = await context.Dispatch(CmdId.CsSceneResetLevelScript, new CsSceneResetLevelScript { SceneName = scene, ScriptId = 1 });
        Assert.Equal(spawned, reset.Where(f => f.Head.MsgId == (int)CmdId.ScSceneDestroyEntity)
            .Select(f => Read<ScSceneDestroyEntity>(f.Body).Id));
        Assert.Empty(await context.Dispatch(CmdId.CsSceneDestroyEntity, new CsSceneDestroyEntity { SceneName = scene, IdList = spawned }));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
}
