using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SpatialMechanismTests
{
    private static readonly Vector QuarryPosition = new(352.276f, 118.508f, 271.301f);

    [Fact]
    public void OriginalQuarryMechanism_ActivatesItsActiveOnlyGraph_OnceInsideItsAuthoredArea()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv003")!;
        var script = scene.ScriptsById[11];
        using var graph = JsonDocument.Parse(script.EmbeddedActionMap!);
        Assert.DoesNotContain(graph.RootElement.GetProperty("dataMap").GetProperty("headerList").EnumerateArray(),
            h => h.GetProperty("$type").GetString()!.Contains("OnScriptStart,"));
        var manager = new LevelScriptManager();
        Assert.Empty(manager.ActivateEligibleProximateScripts(scene.SceneId, new(-1000, 0, -1000), scene));
        var result = manager.ActivateProximateScriptsWithRuntime(scene.SceneId, QuarryPosition, scene, _ => false);
        Assert.Contains(11, result.Activated);
        Assert.Equal(LevelScriptState.Active, manager.GetScriptState(scene.SceneId, 11));
        Assert.True(result.Effects.UpdatedInteractiveProperties.ContainsKey(1551), JsonSerializer.Serialize(result.Effects.Trace));
        Assert.Equal(1, result.Effects.UpdatedInteractiveProperties[1551]["current_floor"].ValueIntList[0]);
        Assert.Equal(0, result.Effects.UpdatedInteractiveProperties[1549]["current_floor"].ValueIntList[0]);
        Assert.False(result.Effects.UpdatedInteractiveProperties[580]["is_on"].ValueBoolList[0]);
        Assert.False(result.Effects.UpdatedInteractiveProperties[588]["is_on"].ValueBoolList[0]);
        Assert.Empty(manager.ActivateProximateScriptsWithRuntime(scene.SceneId, QuarryPosition, scene).Activated);
        Assert.DoesNotContain(result.Effects.Trace, t => t.ScriptId == 11 && t.Status is "blocked" or "error");
        var restored = new LevelScriptManager(); restored.LoadFromSave(manager.ExportSave());
        Assert.Empty(restored.ActivateProximateScriptsWithRuntime(scene.SceneId, QuarryPosition, scene).Activated);
        Assert.Equal(LevelScriptState.Active, restored.GetScriptState(scene.SceneId, 11));
        restored.UpdateProperties(scene.SceneId, 11, new() { ["stage"] = new() { ValueType = 3, RealType = 3, ValueIntList = [1] } }, scene);
        restored.SetClientActive(scene.SceneId, 11, false, scene);
        var resumed = restored.ActivateProximateScriptsWithRuntime(scene.SceneId, QuarryPosition, scene);
        Assert.Equal(0, resumed.Effects.UpdatedInteractiveProperties[1551]["current_floor"].ValueIntList[0]);
        Assert.Equal(1, resumed.Effects.UpdatedInteractiveProperties[1549]["current_floor"].ValueIntList[0]);
        Assert.True(resumed.Effects.UpdatedInteractiveProperties[580]["is_on"].ValueBoolList[0]);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public void IntegerTargetSetter_RejectsDynamicValueAndNestedPath_WithoutWritingZero(int source, int length)
    {
        var script = new LvLevelScript { ScriptId = 42, EmbeddedActionMap = $$$$"""
            {"dataMap":{"headerList":[{"$type":"OnScriptActive","_ID":0,"_nextID":1}],
            "actionList":[{"$type":"SetTargetPropertyInt","_ID":1,"_nextID":-1,
            "_target":{"paramSource":0,"constValue":{"logicId":1551}},
            "_path":{"paramSource":0,"constValue":{"lengthMinusOne":{{{{length}}}},"key0":"target_floor"}},
            "_value":{"paramSource":{{{{source}}}},"constValue":0,"path":"unknown"}}],"getterList":[]}}
            """ };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptActive");
        Assert.Empty(result.UpdatedInteractiveProperties);
        Assert.Contains(result.Trace, t => t.NodeType == "SetTargetPropertyInt" && t.Status == "blocked");
    }

    [Fact]
    public void SpatialActiveOnly_StillRespectsQuestAndDisabledGates_AndDoesNotRunUnrelatedStartup()
    {
        var script = new LvLevelScript { ScriptId = 42, StartShapeList = [new() { ShapeType = 2, Radius = 10, Offset = new() }],
            EmbeddedActionMap = """
            {"dataMap":{"headerList":[{"$type":"OnScriptActive","_triggerTarget":0,"_ID":0,"_nextID":-1}],
              "actionList":[],"getterList":[{"$type":"CheckMissionQuestIdIsProcessing","_ID":1,"_missionId":{"constValue":"q"}}]}}
            """ };
        var scene = new SceneData { SceneId = "test" };
        scene.LevelScripts.Add(script); scene.RebuildIndexes();
        var manager = new LevelScriptManager();
        Assert.Empty(manager.ActivateEligibleProximateScripts("test", new(), scene, _ => false));
        Assert.Contains(42, manager.ActivateEligibleProximateScripts("test", new(), scene, _ => true));
        manager.ForceSetState("test", 42, LevelScriptState.Disabled, scene);
        Assert.Empty(manager.ActivateEligibleProximateScripts("test", new(), scene, _ => true));
    }

    [Fact]
    public async Task ActualLeaderMove_PublishesOwnerActiveBeforeProperties_AndPersistsWithoutQuestOrPositionJump()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var scene = levels.GetScene("map01_lv003")!;
        var interest = new SceneInterestManager { Uid = "quarry-mechanism" };
        interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), QuarryPosition, new());
        interest.InitializeScene(scene, scene.SceneId, interest.CurrentSceneId, interest.Position, interest.Rotation, false);
        interest.PendingTeleportOnSceneLoad = false; // Fixture represents movement after the scene-load handshake.
        var missionsBefore = JsonSerializer.Serialize(interest.Missions.ExportSave());
        string root = Path.Combine(Path.GetTempPath(), "alicia-mechanism-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var input = new MemoryStream();
            Serializer.Serialize(input, new CsMoveObjectMove {
                MoveInfo = [new() { ObjId = interest.LeaderObjId, MotionInfo = new() { Position = QuarryPosition, Rotation = new() } }] });
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleMoveObjectMoveAsync", flags)!.Invoke(server,
                [output, input.ToArray(), new CsHead { UpSeqId = 77 }, interest, CancellationToken.None])!;
            var frames = Frames(output.ToArray());
            int active = frames.FindIndex(f => f.Head.MsgId == 37 && Read<ScSceneLevelScriptStateNotify>(f.Body).ScriptId == 11 && Read<ScSceneLevelScriptStateNotify>(f.Body).State == 3);
            Assert.True(active >= 0);
            Assert.All(frames.Select((frame, index) => (frame, index)).Where(f => f.frame.Head.MsgId == 28),
                f => Assert.True(f.index > active));
            Assert.Equal(3, PlayerSaveManager.LoadLevelScripts(interest.Uid).StatesByScene[scene.SceneId][11]);
            Assert.Equal(QuarryPosition.X, interest.Position.X);
            Assert.Equal(missionsBefore, JsonSerializer.Serialize(interest.Missions.ExportSave()));
            Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private static List<(CsHead Head, byte[] Body)> Frames(byte[] bytes)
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
}
