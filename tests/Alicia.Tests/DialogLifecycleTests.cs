using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using System.Text.Json;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData("mission_mai_e1m5_q#1", "dlg_e1m5q1", "mission_mai_e1m5_q#2", 0)]
    [InlineData("mission_mai_e1m5_q#2", "dlg_e1m5q3", "mission_mai_e1m5_q#3", 10035)]
    [InlineData("mission_mai_e1m5_q#3", "dlg_e1m5q6", "mission_mai_e1m5_q#4", 0)]
    public async Task DialogFinish_ClosesPreviousLifecycleBeforePublishingNextStage(
        string quest, string dialog, string nextQuest, int nextNpc)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv002", PosX = 287.92102f, PosY = 26.722029f, PosZ = 15.822613f,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m5", quest));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1, new CsLogin { Uid = _testUid, Token = "test_token" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv002" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var initial = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        if (quest == "mission_mai_e1m5_q#3")
        {
            var soth = Assert.Single(initial.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList), n => n.CommonInfo?.Id == 10035);
            Assert.Equal(267.21f, soth.CommonInfo!.Position!.X);
            Assert.Equal(0.18f, soth.CommonInfo.Position.Z);
        }
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == quest && q.QuestState == 2);

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4,
            new CsFinishDialog { DialogId = dialog, TrunkIdList = [dialog + "_test"] });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Equal((int)CmdId.ScFinishDialog, frames[0].Head.MsgId);
        Assert.Equal(4UL, frames[0].Head.UpSeqId);
        var ack = Deserialize<ScFinishDialog>(frames[0].Body);
        Assert.Equal(dialog, ack.DialogId);
        Assert.Equal([dialog + "_test"], ack.TrunkIdList);
        Assert.Contains(frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == nextQuest && q.QuestState == 2);
        Assert.DoesNotContain(frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == nextQuest && q.QuestState == 3);
        if (nextNpc != 0)
        {
            var soth = Assert.Single(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList),
                n => n.CommonInfo?.Id == (ulong)nextNpc);
            Assert.Equal(267.21f, soth.CommonInfo!.Position!.X);
            Assert.Equal(0.18f, soth.CommonInfo.Position.Z);
            int actorFrame = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView &&
                Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList.Any(n => n.CommonInfo?.Id == (ulong)nextNpc));
            int questFrame = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
                Deserialize<ScQuestStateUpdate>(f.Body).QuestId == nextQuest);
            Assert.True(actorFrame < questFrame, "The original client must have the actor before quest-start placement actions run.");
            Assert.Contains(Deserialize<ScObjectEnterView>(frames[actorFrame].Body).Detail!.InteractiveList,
                i => i.CommonInfo?.Id == 10061);
        }
    }
}

public sealed class DialogScenarioAssertionTests
{
    [Theory]
    [InlineData(341, 5)]
    [InlineData(9999, 131)]
    public async Task ScenarioRejectsWrongFirstResponseAndAbsentInput(int input, int output)
    {
        string file = ProtoSchemaGuardTests.ResolveRepoFile("tests", "Scenarios", "dialog.scenario.json");
        var scenario = JsonSerializer.Deserialize<DiagnosticScenario>(File.ReadAllText(file), DiagnosticJson.Options)!;
        scenario.ExpectedFirstOutgoingCommands = new() { [input] = output };
        var failures = await scenario.RunAsync(file);
        Assert.Contains(failures, f => f.Contains(input == 9999 ? "Missing input" : "before its effects", StringComparison.Ordinal));
    }
}
