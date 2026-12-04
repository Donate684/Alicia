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

public sealed class StoryNpcTrackingTests
{
    internal static MissionsSaveState At(string missionId, string questId) => new()
    {
        TrackMissionId = missionId,
        Missions = [new() { MissionId = missionId, MissionState = 2 }],
        Quests = [new() { QuestId = questId, QuestState = 2 }]
    };

    [Fact]
    public void OriginalNpcTracking_ResolvesExistingActorsAcrossMaps_AndAllQuestNameFormats()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        int resolved = 0, nonstandard = 0;
        var missing = new List<string>();
        foreach (var mission in tables.Missions.All)
        foreach (var quest in mission.Quests)
        foreach (var tracking in quest.Objectives.SelectMany(o => o.Tracking).Where(t => t.Type == "NPCTrackingInfo"))
        {
            var scene = levels.GetScene(tracking.SceneId);
            Assert.NotNull(scene);
            var manager = new MissionManager();
            manager.LoadFromSave(At(mission.MissionId, quest.QuestId), tables.Missions);
            var ids = manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene);
            var actors = scene.Npcs.Where(n => n.EntityDataIdKey == tracking.NpcId).ToList();
            if (actors.Count == 0)
            {
                missing.Add(quest.QuestId + ":" + tracking.NpcId);
                Assert.Empty(ids);
                continue;
            }
            foreach (var actor in actors) Assert.Contains(actor.LevelLogicId, ids);
            resolved++;
            if (!quest.QuestId.Contains("_q#", StringComparison.Ordinal)) nonstandard++;
        }
        Assert.Equal(95, resolved);
        Assert.True(nonstandard > 0);
        Assert.Empty(missing);
    }

    [Fact]
    public void WesternWildlands_ExposesOnlyTheCurrentNpc_InTheOriginalScene()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var manager = new MissionManager();
        manager.LoadFromSave(At("mission_mai_e1m4", "mission_mai_e1m4_q#0"), tables.Missions);
        Assert.Equal(new ulong[] { 50034 }, manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
        Assert.False(manager.IsQuestProcessing("mission_mai_e1m4_q#3-2"));
        manager.LoadFromSave(At("mission_mai_e1m4", "mission_mai_e1m4_q#3-2"), tables.Missions);
        Assert.Equal(new ulong[] { 50037 }, manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
        Assert.True(scene.NpcsById[50037].DefaultHide);
        Assert.Equal("npc_0014_wolfgd_g01_i001", scene.NpcsById[50037].EntityDataIdKey);
        Assert.Empty(manager.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv002", scene));
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m4q14", tables.Missions, null).HasAnyChange);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m4_q#3-2"));
        Assert.True(manager.EvaluateDialogConditions("dlg_e1m4q15", tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public void ValleyQuestMarkers_ExpireOnStageChange_AndDiscardArchivedReveals()
    {
        const string map = "map01_lv002";
        const string oldMission = "mission_mai_e1m6";
        const string nextMission = "mission_mai_e1m7";
        const ulong dialogueArea = 20004;
        const ulong suppliesArea = 20005;
        const ulong nextArea = 30027;
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var scene = transport.LevelData.GetScene(map)!;
        var catalog = transport.Tables.Missions;
        var world = new WorldSaveState { SceneName = map, PosX = 207.045f, PosY = 30.239f, PosZ = 122.317f };
        var player = new SceneInterestManager();
        player.LoadSaves("valley-markers", world, new(), At(oldMission, oldMission + "_q#5b7f97"), new(), transport.Tables);

        (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) Sync() => player.RefreshQuestDemands(
            scene, server.QuestSync.CollectQuestDemands(map, scene, player), stream: true);

        Assert.Contains(Sync().Enter!.Detail!.InteractiveList, actor => actor.CommonInfo?.Id == dialogueArea);
        player.Missions.LoadFromSave(At(oldMission, oldMission + "_q#dd7bea"), catalog);
        var supplies = Sync();
        Assert.Contains(supplies.Leave!.ObjList, actor => actor.ObjId == dialogueArea);
        Assert.Contains(supplies.Enter!.Detail!.InteractiveList, actor => actor.CommonInfo?.Id == suppliesArea);
        Assert.DoesNotContain(suppliesArea, player.ExportWorldSave().RevealedEntities);

        var next = At(nextMission, nextMission + "_q3");
        player.Missions.LoadFromSave(next, catalog);
        var advanced = Sync();
        Assert.Contains(advanced.Leave!.ObjList, actor => actor.ObjId == suppliesArea);
        Assert.Contains(advanced.Enter!.Detail!.InteractiveList, actor => actor.CommonInfo?.Id == nextArea);

        world.RevealedEntities = [dialogueArea, suppliesArea, 20037];
        player.LoadSaves("valley-markers", world, new(), next, new(), transport.Tables);
        player.Visibility.DiscardLegacyQuestAreaReveals(scene);
        Sync();
        Assert.False(player.Visibility.IsEligibleForStreaming(scene.InteractivesById[dialogueArea]));
        Assert.False(player.Visibility.IsEligibleForStreaming(scene.InteractivesById[suppliesArea]));
        Assert.True(player.IsEntityVisible(nextArea));
        Assert.Equal(new ulong[] { 20037 }, player.ExportWorldSave().RevealedEntities);
    }

    [Fact]
    public void SharedQuestNpcRemainsVisibleWhenOneDemandEnds_AndIsRestoredFromSave()
    {
        const string map = "map01_lv001";
        const string mission = "mission_mai_e1m4";
        const string first = mission + "_q#3";
        const string second = mission + "_q#3-2";
        const ulong wulfgard = 50037;
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var scene = transport.LevelData.GetScene(map)!;
        var player = new SceneInterestManager();
        var world = new WorldSaveState { SceneName = map, PosX = 318.33f, PosY = 115.21f, PosZ = 352.02f };
        var both = At(mission, first);
        both.Quests.Add(new() { QuestId = second, QuestState = 2 });
        player.LoadSaves("quest-demands", world, new(), both, new(), transport.Tables);

        var initial = server.QuestSync.CollectQuestDemands(map, scene, player);
        Assert.Contains(wulfgard, initial.Keys);
        player.RefreshQuestDemands(scene, initial, stream: true);
        Assert.True(player.IsEntityVisible(wulfgard));

        player.Missions.LoadFromSave(At(mission, second), transport.Tables.Missions);
        var remaining = server.QuestSync.CollectQuestDemands(map, scene, player);
        Assert.Contains(wulfgard, remaining.Keys);
        var (_, leave) = player.RefreshQuestDemands(scene, remaining, stream: true);
        Assert.DoesNotContain(leave?.ObjList ?? [], actor => actor.ObjId == wulfgard);
        Assert.True(player.IsEntityVisible(wulfgard));

        var reconnected = new SceneInterestManager();
        reconnected.LoadSaves(player.Uid, player.ExportWorldSave(), new(), player.Missions.ExportSave(), new(), transport.Tables);
        var recovered = server.QuestSync.CollectQuestDemands(map, scene, reconnected);
        Assert.Equal(remaining, recovered);
        reconnected.RefreshQuestDemands(scene, recovered, stream: true);
        Assert.True(reconnected.IsEntityVisible(wulfgard));
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData("mission_mai_e1m4_q#0", 50034)]
    [InlineData("mission_mai_e1m4_q#3-2", 50037)]
    public async Task WesternWildlands_SendsTheActualTrackedNpc_OnSceneLoadAndQuestSync(string questId, int actorId)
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
        interest.TransitionToScene("map01_lv001", 21, new Vector(179, 112, 379), new Vector());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", questId), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var self = Deserialize<ScSelfSceneInfo>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        var npcs = self.Detail!.NpcList.Concat(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList));
        Assert.Contains(npcs, n => n.CommonInfo?.Id == (ulong)actorId);
        Assert.True(interest.IsEntityVisible((ulong)actorId));
        Assert.False(interest.IsEntityRevealed((ulong)actorId));
        Assert.True(interest.Missions.IsQuestProcessing(questId));
        Assert.DoesNotContain(frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)), q => q.QuestId == questId && q.QuestState == 3);
    }
}
