using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class WarehouseAreaStartTests
{
    internal static MissionsSaveState EntrySave() => new()
    {
        TrackMissionId = "mission_mai_e1m3",
        Missions = [new() { MissionId = "mission_mai_e1m3", MissionState = 2 }],
        Quests = [new() { QuestId = "mission_mai_e1m3_q#default", QuestState = 2 }]
    };

    [Fact]
    public void WarehouseEntry_RevealsOnlyInitialAreas_AndWaitsForActualEntryAndCutscene()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var mission = new MissionManager();
        mission.LoadFromSave(EntrySave(), tables.Missions);
        var scene = levels.GetScene("map01_lv001")!;
        var required = mission.GetRequiredMissionAreaIds(tables.Missions, scene.SceneId);
        Assert.Contains("mai_e1m3_hintMessage", required);
        Assert.Contains("mai_e1m3_longshot", required);
        Assert.DoesNotContain("mai_e1m3_battleArea", required);
        Assert.Empty(mission.GetRequiredMissionAreaIds(tables.Missions, "map01_dg003"));
        Assert.False(mission.EvaluateAreaQuestStarts(scene.SceneId, new Vector(544, 106, 286),
            scene, tables.Missions, null).HasAnyChange);
        Assert.True(mission.IsQuestProcessing("mission_mai_e1m3_q#default"));

        var hint = scene.FindInteractiveByMissionArea("mai_e1m3_hintMessage")!;
        var hintPosition = new Vector(hint.Position.X, hint.Position.Y, hint.Position.Z);
        var radio = mission.EvaluateAreaQuestStarts(scene.SceneId, hintPosition, scene, tables.Missions, null);
        Assert.Contains(radio.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#0" && q.QuestState == 2);
        Assert.Contains(radio.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#0" && q.QuestState == 3);
        var reloaded = new MissionManager();
        reloaded.LoadFromSave(mission.ExportSave(), tables.Missions);
        Assert.False(reloaded.EvaluateAreaQuestStarts(scene.SceneId, hintPosition, scene, tables.Missions, null).HasAnyChange);

        var longshot = scene.FindInteractiveByMissionArea("mai_e1m3_longshot")!;
        var position = new Vector(longshot.Position.X, longshot.Position.Y, longshot.Position.Z);
        Assert.False(reloaded.EvaluateAreaQuestStarts(scene.SceneId,
            new Vector(position.X, position.Y + 10, position.Z), scene, tables.Missions, null).HasAnyChange);
        var entered = reloaded.EvaluateAreaQuestStarts(scene.SceneId, position, scene, tables.Missions, null);
        Assert.Contains(entered.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#1" && q.QuestState == 2);
        Assert.DoesNotContain(entered.StateUpdates, q => q.QuestState == 3 && q.QuestId != "mission_mai_e1m3_q#default");
        Assert.True(reloaded.IsQuestProcessing("mission_mai_e1m3_q#1"));
        Assert.False(reloaded.IsQuestProcessing("mission_mai_e1m3_q#default"));
        Assert.Contains(entered.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#default" && q.QuestState == 3);
        Assert.Contains(10003, reloaded.GetRequiredActiveScriptIds(tables.Missions, scene.SceneId));
        Assert.Contains("mai_e1m3_q_1.52", reloaded.GetRequiredMissionAreaIds(tables.Missions, scene.SceneId));
        Assert.False(reloaded.EvaluateAreaQuestStarts(scene.SceneId, position, scene, tables.Missions, null).HasAnyChange);
        Assert.False(reloaded.IsQuestProcessing("mission_mai_e1m3_q#3"));
    }

    [Fact]
    public void WarehouseEntry_DoesNotStartBeforeMissionAcceptance_OrInAnotherScene()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var mission = new MissionManager();
        mission.LoadFromSave(new MissionsSaveState(), tables.Missions);
        Assert.False(mission.EvaluateAreaQuestStarts(scene.SceneId, new Vector(552.94f, 100.0225f, 374.54f),
            scene, tables.Missions, null).HasAnyChange);
        mission.LoadFromSave(EntrySave(), tables.Missions);
        Assert.False(mission.EvaluateAreaQuestStarts("map01_dg003", new Vector(552.94f, 100.0225f, 374.54f),
            scene, tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public void LongshotEntry_UsesTheOriginalRotatedBox_InsteadOfAnAxisAlignedRadius()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var area = scene.FindInteractiveByMissionArea("mai_e1m3_longshot")!;
        var mission = new MissionManager();
        mission.LoadFromSave(EntrySave(), tables.Missions);
        Assert.False(mission.EvaluateAreaQuestStarts(scene.SceneId,
            new Vector(area.Position.X + 9, area.Position.Y, area.Position.Z - 2), scene, tables.Missions, null).HasAnyChange);
        Assert.True(mission.EvaluateAreaQuestStarts(scene.SceneId,
            new Vector(area.Position.X + 9, area.Position.Y, area.Position.Z + 3), scene, tables.Missions, null).HasAnyChange);
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task WesternWasteland_LeavesThePreviousAreaAfterTheQuestTransition()
    {
        const string scene = "map01_lv001";
        const ulong previousArea = 50001;
        const ulong legacyArea = 50020;
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        // Use the normal login and scene-load path, including a legacy permanent reveal.
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var interest = Assert.Single(sessions.Values).Interest;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        interest.TransitionToScene(scene, 21, new Vector(300, 115, 352), new Vector());
        interest.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m4_q#2"), tables.Missions);
        interest.MarkEntitiesRevealed([legacyArea]);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = scene });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.IsEntityVisible(previousArea));
        Assert.DoesNotContain(previousArea, interest.ExportWorldSave().RevealedEntities);
        Assert.DoesNotContain(legacyArea, interest.ExportWorldSave().RevealedEntities);

        await SendFrameAsync(_stream, CmdId.CsMoveObjectMove, 4, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = interest.LeaderObjId, MotionInfo = new() { Position = new Vector(318.33f, 115.21f, 352.02f) } }]
        });
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScMoveObjectMove, TimeSpan.FromSeconds(5));
        int completed = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Deserialize<ScQuestStateUpdate>(frame.Body) is { QuestId: "mission_mai_e1m4_q#2", QuestState: 3 });
        int leave = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScObjectLeaveView &&
            Deserialize<ScObjectLeaveView>(frame.Body).ObjList.Any(actor => actor.ObjId == previousArea));
        Assert.True(completed >= 0 && leave > completed);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#3"));
        Assert.False(interest.IsEntityVisible(previousArea));
    }

    [Fact]
    public async Task WarehouseAreas_AreSentOnSceneLoad_AndOnlyLeaderMovementStartsLongshot()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var interest = Assert.Single(sessions.Values).Interest;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        interest.TransitionToScene("map01_lv001", 21, new Vector(544, 106, 286), new Vector());
        interest.Missions.LoadFromSave(WarehouseAreaStartTests.EntrySave(), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var load = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var areas = load.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList).ToList();
        Assert.Contains(areas, a => a.CommonInfo?.Id == 10000);
        Assert.Contains(areas, a => a.CommonInfo?.Id == 10019);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#default"));
        var destination = new Vector(552.94f, 100.0225f, 374.54f);
        await SendFrameAsync(_stream, CmdId.CsMoveObjectMove, 4, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = interest.LeaderObjId + 100000, MotionInfo = new() { Position = destination } }] });
        await ReadFramesUntilAsync(_stream, CmdId.ScMoveObjectMove, TimeSpan.FromSeconds(5));
        Assert.False(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#1"));
        await SendFrameAsync(_stream, CmdId.CsMoveObjectMove, 5, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = interest.LeaderObjId, MotionInfo = new() { Position = destination } }] });
        var moved = await ReadFramesUntilAsync(_stream, CmdId.ScMoveObjectMove, TimeSpan.FromSeconds(5));
        Assert.Contains(moved.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == "mission_mai_e1m3_q#1" && q.QuestState == 2);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#1"));
        Assert.Contains(moved.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == "mission_mai_e1m3_q#default" && q.QuestState == 3);
    }
}
