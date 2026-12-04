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

public sealed class MissionTrackingTests
{
    [Fact]
    public void LegacyDefaultEntry_CannotShadowTheNextRealObjective_AfterReloadOrTransition()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var save = StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#5.5");
        save.Quests.Insert(0, new() { QuestId = "mission_mai_e1m3_q#default", QuestState = 2 });
        var manager = new MissionManager();
        manager.LoadFromSave(save, tables.Missions);
        Assert.Equal(3, manager.ActiveQuests["mission_mai_e1m3_q#default"].QuestState);
        Assert.False(manager.ActiveQuests["mission_mai_e1m3_q#5.5"].Objectives.Values.Single().IsComplete);
        var next = manager.EvaluateAreaEnteredConditions("map01_lv001", "mai_e1m3_q5.5", tables.Missions, null);
        Assert.Contains(next.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#7" && q.QuestState == 2);
        Assert.Empty(next.MissionUpdates);
        Assert.Empty(next.CompletedRewardIds);
        // Native GetProcessingQuestId returns the first Processing, non-hidden quest.
        // The empty default entry must never win that selection in any insertion order.
        var packet = manager.BuildSyncMissionPacket();
        var visible = packet.CurQuests.Values.Where(q => q.QuestState == 2 &&
            !tables.Missions.Get("mission_mai_e1m3")!.Quests.Single(d => d.QuestId == q.QuestId).Hidden).ToList();
        Assert.Equal("mission_mai_e1m3_q#7", Assert.Single(visible).QuestId);
        Assert.False(manager.ActiveQuests["mission_mai_e1m3_q#7"].Objectives.Values.Single().IsComplete);
        var reloaded = new MissionManager();
        reloaded.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.False(reloaded.IsQuestProcessing("mission_mai_e1m3_q#default"));
        Assert.True(reloaded.IsQuestProcessing("mission_mai_e1m3_q#7"));
    }

    [Fact]
    public void WarehouseTracking_UsesOriginalMarkerActor_SeparatelyFromReachDestination()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#7"), tables.Missions);
        Assert.Equal(new ulong[] { 70724 }, manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
        var next = manager.EvaluateInteractiveConditions(scene.SceneId, 70724,
            _ => new Dictionary<string, DynamicParameter>
            {
                ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
            }, tables.Missions, null);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m3_q#8"));
        Assert.Contains(next.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#8" && q.QuestState == 2);
        Assert.Empty(next.MissionUpdates); // Must not tell the HUD this is another New Mission.
        var ids = manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene);
        Assert.Equal(new ulong[] { 10044 }, ids);
        Assert.Equal("doorFront01forInfo", scene.FindInteractiveByMissionArea("doorFront01forInfo")!
            .Properties.Single(p => p.Key == "mission_area_uid").Value!.ValueArray.Single().ValueString);
        Assert.NotEqual(10044UL, scene.FindInteractiveByMissionArea("doorFront01")!.LevelLogicId);
        Assert.False(manager.ActiveQuests["mission_mai_e1m3_q#8"].Objectives.Values.Single().IsComplete);
        Assert.Empty(manager.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv002", scene));
        Assert.DoesNotContain(10012UL, ids); // Do not expose the later conversation early.
    }

    [Fact]
    public void WarehouseConversation_RequiresTheOriginalNpc_AndActualDialogFinish()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#11"), tables.Missions);
        Assert.Equal(new ulong[] { 10012 }, manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
        Assert.Equal("npc_0001_andrew_g01_i002", scene.NpcsById[10012].EntityDataIdKey);
        Assert.True(scene.NpcsById[10012].DefaultHide);
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m3q11", tables.Missions, null).HasAnyChange);
        var update = manager.EvaluateDialogConditions("dlg_e1m3q12", tables.Missions, null);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m3_q#12"));
        Assert.Empty(update.MissionUpdates);
        Assert.Empty(manager.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task EmitterShutdown_SendsMissingDoorMarker_WithoutReacceptingMission()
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
        interest.TransitionToScene("map01_lv001", 21, new Vector(505, 118, 428), new Vector());
        interest.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#7"), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneUpdateInteractiveProperty, 2,
            new CsSceneUpdateInteractiveProperty { SceneName = "map01_lv001", Id = 70724,
                Properties = new() { ["is_on"] = new() { RealType = 1, ValueType = 1, ValueBoolList = [false] } } });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#8"));
        Assert.DoesNotContain(frames, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        var actors = frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList).ToList();
        Assert.Contains(actors, a => a.CommonInfo?.Id == 10044);
        Assert.True(interest.IsEntityVisible(10044));
        Assert.Contains(10044UL, interest.Visibility.QuestEntityDemands.Keys);
        Assert.False(interest.IsEntityRevealed(10044));
        Assert.False(interest.IsEntityRevealed(10012));
    }

    [Fact]
    public async Task WarehouseConversation_OnReloadSendsAndrew_AndKeepsQuestPending()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState { SceneName = "map01_lv001",
            PosX = 549, PosY = 106, PosZ = 281, OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica"] });
        PlayerSaveManager.SaveMissions(_testUid, StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#11"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var self = Deserialize<ScSelfSceneInfo>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        var npcs = self.Detail!.NpcList.Concat(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList));
        Assert.Contains(npcs, n => n.CommonInfo?.Id == 10012 &&
            n.CommonInfo.TemplateId == "npc_0001_andrew_g01_i002");
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m3_q#11" && q.QuestState == 2);
    }
}
