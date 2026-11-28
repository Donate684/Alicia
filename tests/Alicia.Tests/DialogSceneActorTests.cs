using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class DialogSceneActorTests
{
    [Fact]
    public void RefugeeDialog_RequiresBothOriginalBrothers_SeparatelyFromItsSingleTrackingTarget()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var participants = tables.DialogSceneActors["dlg_e1m4q7"];
        Assert.Equal("main/ae7b7c3349.ab", participants.SourceBundle);
        Assert.Collection(participants.NpcIds,
            id => Assert.Equal("npc_0035_bigbro_g01_i001", id),
            id => Assert.Equal("npc_0036_littlebro_g01_i001", id));
        Assert.DoesNotContain("chr_0004_pelica", participants.NpcIds); // Squad character, not a server NPC to duplicate.
        var scene = levels.GetScene("map01_lv001")!;
        Assert.All(participants.NpcIds, id => Assert.Single(scene.Npcs, npc => npc.EntityDataIdKey == id));
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#6"), tables.Missions);
        Assert.Empty(missions.GetRequiredDialogIds(tables.Missions, scene.SceneId));
        missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#7"), tables.Missions);
        Assert.Equal("dlg_e1m4q7", Assert.Single(missions.GetRequiredDialogIds(tables.Missions, scene.SceneId)));
        Assert.Empty(missions.GetRequiredDialogIds(tables.Missions, "map01_lv002"));
        Assert.Equal(new ulong[] { 50013 }, missions.GetRequiredTrackingEntityIds(tables.Missions, scene.SceneId, scene));
        Assert.False(missions.EvaluateDialogConditions("dlg_e1m4q6", tables.Missions, null).HasAnyChange);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m4_q#7"));
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task RefugeeDialog_LoadsBothPublicActors_AndStillRequiresRealDialogFinish()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 190.91f, PosY = 116.41f, PosZ = 415.99f,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            RevealedEntities = [50013] // Legacy save exposed only the tracked speaker.
        });
        PlayerSaveManager.SaveMissions(_testUid,
            StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#7"));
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
        var actors = self.Detail!.NpcList.Concat(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList)).ToList();
        Assert.Single(actors, actor => actor.CommonInfo?.Id == 50013 && actor.CommonInfo.TemplateId == "npc_0035_bigbro_g01_i001");
        Assert.Single(actors, actor => actor.CommonInfo?.Id == 50024 && actor.CommonInfo.TemplateId == "npc_0036_littlebro_g01_i001");
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#7" && q.QuestState == 2);
        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4,
            new CsFinishDialog { DialogId = "dlg_e1m4q7", TrunkIdList = ["dlg_e1m4q7_001"] });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var finished = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains(finished.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == "mission_mai_e1m4_q#7" && q.QuestState == 3);
    }
}
