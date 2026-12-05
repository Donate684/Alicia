using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ResearchArrivalTests
{
    [Fact]
    public async Task SourceMovementDuringSceneLoad_CannotReplaceDestinationOrRunTargetAoi_AndMovementResumesAfterLoad()
    {
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = "map01_lv003", PosX = 506.8242f, PosY = 138.4f, PosZ = 329.5373f }, new(), new(), new(), c.Tables);
        await c.Dispatch(CmdId.CsSceneTeleport, new CsSceneTeleport { SceneName = "map01_lv005", Position = new(387.5f,96.6f,296.3f), Rotation = new(), TeleportReason = 1 });
        Assert.True(c.Player.PendingTeleportOnSceneLoad);
        var missions = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var scripts = JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave());
        var frames = await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new() { ObjId = c.Player.LeaderObjId,
            MotionInfo = new() { Position = new(506.8242f,138.4f,329.5373f), Rotation = new(0,85,0) } }] });
        var ack = Assert.Single(frames); Assert.Equal((int)CmdId.ScMoveObjectMove, ack.Head.MsgId);
        Assert.Equal(77UL, ack.Head.UpSeqId); Assert.False(Read<ScMoveObjectMove>(ack.Body).ServerNotify);
        Assert.Equal((387.5f,96.6f,296.3f), (c.Player.Position.X,c.Player.Position.Y,c.Player.Position.Z));
        Assert.Equal(missions, JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.Equal(scripts, JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave()));
        var loaded = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        Assert.False(c.Player.PendingTeleportOnSceneLoad);
        var self = Read<ScSelfSceneInfo>(Assert.Single(loaded, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        Assert.Equal(96.6f, c.Player.Position.Y, 3);
        Assert.Contains(loaded, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport && Read<ScSceneTeleport>(f.Body).Position!.Y == 96.6f);
        await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new() { ObjId = c.Player.LeaderObjId,
            MotionInfo = new() { Position = new(390,96,298) } }] });
        Assert.Equal((390f,96f,298f), (c.Player.Position.X,c.Player.Position.Y,c.Player.Position.Z));
    }

    [Theory]
    [InlineData("mission_mai_e2m1_q#20")]
    [InlineData("mission_mai_e2m1_q#002")]
    public async Task ActualSceneLoad_CompletesQuarry_TracksResearchAndStartsRealObjective_WithoutDuplicateRewards(string active)
    {
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = "map01_lv005", PosX = 395.87064f, PosY = 95.66866f, PosZ = 295.18268f },
            new(), new() { TrackMissionId = "mission_mai_e2m1", Missions = [new() { MissionId = "mission_mai_e2m1", MissionState = 2 }],
                Quests = [new() { QuestId = active, QuestState = 2 }] }, new(), c.Tables);
        var frames = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        Assert.Equal("mission_mai_e2m2", c.Player.Missions.TrackMissionId);
        Assert.Contains(c.Player.Missions.ExportSave().Missions, m => m.MissionId == "mission_mai_e2m1" && m.MissionState == 3);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m2_q#1"));
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate && Read<ScQuestStateUpdate>(f.Body).QuestId == "mission_mai_e2m2_q#0_1" && Read<ScQuestStateUpdate>(f.Body).QuestState == 2);
        Assert.DoesNotContain(c.Player.Missions.ExportSave().Quests, q => q.QuestId == "mission_mai_e2m1_q#002");
        var updates = frames.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate).Select(f => Read<ScMissionStateUpdate>(f.Body)).ToList();
        Assert.Contains(updates, u => u.MissionId == "mission_mai_e2m1" && u.MissionState == 3);
        Assert.Contains(updates, u => u.MissionId == "mission_mai_e2m2" && u.MissionState == 2);
        var inventory = JsonSerializer.Serialize(c.Player.ExportInventorySave());
        var missions = PlayerSaveManager.LoadMissions(c.Player.Uid);
        c.Player.Missions.LoadFromSave(missions, c.Tables.Missions);
        var repeat = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        Assert.DoesNotContain(repeat, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        Assert.Equal(inventory, JsonSerializer.Serialize(c.Player.ExportInventorySave()));
    }

    [Theory]
    [InlineData("mission_mai_e2m1_q#19", "map01_lv005")]
    [InlineData("mission_mai_e2m1_q#002", "map01_lv003")]
    [InlineData("mission_mai_e2m1_q#20", "map01_lv003")]
    public void OtherStageOrWrongMap_DoesNotCompleteMission(string quest, string scene)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var missions = new MissionManager();
        missions.LoadFromSave(new() { TrackMissionId = "mission_mai_e2m1", Missions = [new() { MissionId = "mission_mai_e2m1", MissionState = 2 }],
            Quests = [new() { QuestId = quest, QuestState = 2 }] }, tables.Missions);
        missions.EvaluateMapEnteredConditions(scene, tables.Missions, null);
        Assert.DoesNotContain(missions.ExportSave().Missions, m => m.MissionId == "mission_mai_e2m1" && m.MissionState == 3);
        Assert.DoesNotContain(missions.ExportSave().Missions, m => m.MissionId == "mission_mai_e2m2");
    }

    [Fact]
    public async Task ReachingResearchEntrance_StartsNativeRadioOnceAndKeepsMainObjective()
    {
        const string destination = "mission_mai_e2m2_q#0_1";
        const string radio = "mission_mai_e2m2_q#0_2";
        const string main = "mission_mai_e2m2_q#1";
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = "map01_lv005", PosX = 387.54f, PosY = 96.6f, PosZ = 296.26f },
            new(), new() { TrackMissionId = "mission_mai_e2m2",
                Missions = [new() { MissionId = "mission_mai_e2m2", MissionState = 2 }],
                Quests = [new() { QuestId = destination, QuestState = 2 }, new() { QuestId = main, QuestState = 2 }] },
            new(), c.Tables);

        var frames = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        var updates = frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Read<ScQuestStateUpdate>(f.Body))
            .Where(update => update.QuestId == destination || update.QuestId == radio)
            .Select(update => (update.QuestId, update.QuestState));
        Assert.Equal(new[] { (destination, 3), (radio, 2), (radio, 3) }, updates);
        Assert.True(c.Player.Missions.IsQuestProcessing(main));

        c.Player.Missions.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        var repeat = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        Assert.DoesNotContain(repeat, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body).QuestId == radio);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    [Fact]
    public async Task MainDoorApproach_StreamsNativeListenersBeforeEnteringTheQuestArea()
    {
        const string scene = "map01_lv005";
        const string approach = "mission_mai_e2m2_q#2_1";
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = scene, PosX = 519.38f, PosY = 97.81f, PosZ = 386 },
            new(), new() { TrackMissionId = "mission_mai_e2m2",
                Missions = [new() { MissionId = "mission_mai_e2m2", MissionState = 2 }],
                Quests = [new() { QuestId = approach, QuestState = 2 }] }, new(), c.Tables);
        var loaded = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.Equal(LevelScriptState.Enabled, c.Player.LevelScripts.GetScriptState(scene, 100021));

        var frames = await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new()
        {
            ObjId = c.Player.LeaderObjId,
            MotionInfo = new() { Position = new(519.38f, 97.81f, 395), Rotation = new() }
        }] });
        var states = frames.Where(f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify)
            .Select(f => Read<ScSceneLevelScriptStateNotify>(f.Body)).ToList();
        Assert.Contains(states, s => s.ScriptId == 100021 && s.State == (int)LevelScriptState.Active);
        Assert.Contains(states, s => s.ScriptId == 100019 && s.State == (int)LevelScriptState.Active);
        Assert.Contains(loaded.Concat(frames), f => f.Head.MsgId == (int)CmdId.ScObjectEnterView &&
            Read<ScObjectEnterView>(f.Body).Detail?.InteractiveList.Any(entity => entity.CommonInfo?.Id == 100158) == true);
        Assert.True(c.Player.Missions.IsQuestProcessing(approach));

        var otherQuest = new LevelScriptManager().ActivateEligibleProximateScripts(scene,
            new(519.38f, 97.81f, 395), c.Levels.GetScene(scene), _ => false);
        Assert.DoesNotContain(100021, otherQuest);
    }

    [Fact]
    public async Task ResearchTimelineActivation_LeavesStartFlagToTheNativeClient()
    {
        const string scene = "map01_lv005";
        const int timeline = 100028;
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = scene, PosX = 484, PosY = 88, PosZ = 350 },
            new(), new(), new(), c.Tables);
        await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        var activation = await c.Dispatch(CmdId.CsSceneSetLevelScriptActive,
            new CsSceneSetLevelScriptActive { SceneName = scene, ScriptId = timeline, IsActive = true });
        Assert.Contains(activation, f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
            Read<ScSceneLevelScriptStateNotify>(f.Body).ScriptId == timeline);
        Assert.DoesNotContain(activation, f => f.Head.MsgId == (int)CmdId.ScSceneUpdateLevelScriptProperty &&
            Read<ScSceneUpdateLevelScriptProperty>(f.Body).ScriptId == timeline);
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(scene, timeline, "isDone")!));

        var reported = await c.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty, new CsSceneUpdateLevelScriptProperty
        {
            SceneName = scene, ScriptId = timeline,
            Properties = new() { ["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        Assert.Contains(reported, f => f.Head.MsgId == (int)CmdId.ScSceneUpdateLevelScriptProperty &&
            Read<ScSceneUpdateLevelScriptProperty>(f.Body).ClientOperate);
        Assert.True(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(scene, timeline, "isDone")!));
    }

    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "arrival-test" };
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-arrival-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Sync(IEnumerable<string>? entries = null)
        {
            using var stream = new MemoryStream();
            await _server.Progression.SyncPrtsAsync(_server.CreateContext(stream, Player, CancellationToken.None), entries);
            return ReadFrames(stream.ToArray());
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
            return Invoke("DispatchCommandCoreAsync", [(int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "arrival-test", Player, CancellationToken.None]);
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
