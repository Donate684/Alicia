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

public sealed class WarehouseLetterTests
{
    [Fact]
    public void LetterScript_StopsAtTheActualClientReadingPanel()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var scripts = new LevelScriptManager();
        var (_, effects) = scripts.ActivateScriptsWithRuntime(scene.SceneId, [10007], scene);
        Assert.False(effects.UpdatedScriptProperties.TryGetValue(10007, out var properties) &&
            properties.TryGetValue("isDone", out var value) && LevelScriptManager.IsBoolTrue(value));
        Assert.False(LevelScriptManager.IsBoolTrue(scripts.GetProperty(scene.SceneId, 10007, "isDone")!));
    }

    [Fact]
    public void TerminalEntry_WaitsForTheLetterStage_AndDoesNotRestartOldBranches()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager();
        missions.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#12"), tables.Missions);
        Assert.False(missions.ReconcileTerminalQuests(tables.Missions, null).HasAnyChange);
        var changed = missions.EvaluatePropertyConditions("map01_lv001", 10007,
            new() { ["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }, tables.Missions, null);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m3_q#13"));
        var finished = missions.ReconcileTerminalQuests(tables.Missions, null);
        Assert.Contains(changed.StateUpdates, q => q.QuestId == "mission_mai_e1m3_q#13" && q.QuestState == 2);
        Assert.Contains(finished.MissionUpdates, m => m.MissionId == "mission_mai_e1m3" && m.MissionState == 3);
        Assert.Contains(finished.NewlyAcceptedMissions, m => m.MissionId == "mission_mai_e1m4");
        Assert.Single(finished.CompletedRewardIds, r => r == "reward_mission_main_e1m3");
        Assert.False(missions.IsQuestProcessing("mission_mai_e1m3_q#7.5"));
        Assert.False(missions.IsQuestProcessing("mission_mai_e1m3_q#8.2"));
        Assert.False(missions.ReconcileTerminalQuests(tables.Missions, null).HasAnyChange);
        var reloaded = new MissionManager();
        reloaded.LoadFromSave(missions.ExportSave(), tables.Missions);
        Assert.False(reloaded.ReconcileTerminalQuests(tables.Missions, null).HasAnyChange);
        Assert.Equal("mission_mai_e1m4", reloaded.TrackMissionId);
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WarehouseLetter_ClientCompletionOrLegacyTerminalSave_AdvancesOnce(bool legacyTerminal)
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
        interest.TransitionToScene("map01_lv001", 21, new Vector(546, 106, 280), new Vector());
        interest.LevelScripts.ResetAll();
        interest.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest(legacyTerminal
            ? "mission_mai_e1m3_q#13" : "mission_mai_e1m3_q#12"), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var loaded = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        if (!legacyTerminal)
        {
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#12"));
            Assert.False(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#13"));
            Assert.DoesNotContain(loaded.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate)
                .Select(f => Deserialize<ScMissionStateUpdate>(f.Body)), m => m.MissionId == "mission_mai_e1m3" && m.MissionState == 3);
            await SendFrameAsync(_stream, CmdId.CsSceneUpdateLevelScriptProperty, 4,
                new CsSceneUpdateLevelScriptProperty { SceneName = "map01_lv001", ScriptId = 10007,
                    Properties = new() { ["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } } });
            await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
            loaded = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        }
        Assert.Equal(3, interest.Missions.ActiveMissions["mission_mai_e1m3"].MissionState);
        Assert.Equal("mission_mai_e1m4", interest.Missions.TrackMissionId);
        Assert.Contains(loaded.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate)
            .Select(f => Deserialize<ScMissionStateUpdate>(f.Body)), m => m.MissionId == "mission_mai_e1m3" && m.MissionState == 3);
        Assert.Contains(loaded, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        await SendFrameAsync(_stream, CmdId.CsSceneUpdateLevelScriptProperty, 6,
            new CsSceneUpdateLevelScriptProperty { SceneName = "map01_lv001", ScriptId = 10007,
                Properties = new() { ["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } } });
        await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
        var repeated = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(repeated, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        Assert.DoesNotContain(repeated, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        Assert.Equal("mission_mai_e1m4", PlayerSaveManager.LoadMissions(_testUid).TrackMissionId);
    }
}
