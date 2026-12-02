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
        Assert.Equal(94, resolved); // Includes Edel's restored field report step.
        Assert.True(nonstandard > 0);
        Assert.Equal(["mission_sid_e2m9_q#1:npc_2025_richard_g01_i001"], missing);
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
