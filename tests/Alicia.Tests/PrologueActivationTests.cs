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

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task Prologue_PatriotVistaEvent_DoesNotStartLaterArenaQuestOrSkipObjectives()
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
        interest.Missions.AdvancePrologueToQuestIfBehind("mission_mai_e0m1_q#5", tables.Missions, null);
        interest.Position = new Vector(650.5f, 22f, 546.6f);

        await SendFrameAsync(_stream, CmdId.CsSceneLevelScriptEventTrigger, 2,
            new CsSceneLevelScriptEventTrigger { SceneName = "map01_dg003", ScriptId = 20000,
                EventName = "dg003_enterspline_patriot_over" });
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScSceneLevelScriptEventTrigger, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(frames, frame => frame.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
            Deserialize<ScSceneLevelScriptStateNotify>(frame.Body).ScriptId == 14);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#5"));
        Assert.NotEqual(LevelScriptState.Active, interest.LevelScripts.GetScriptState("map01_dg003", 14));

        // A client request from the arena's large streaming sphere cannot skip the pre-battle quests either.
        await SendFrameAsync(_stream, CmdId.CsSceneSetLevelScriptActive, 3,
            new CsSceneSetLevelScriptActive { SceneName = "map01_dg003", ScriptId = 10000, IsActive = true });
        await SendFrameAsync(_stream, CmdId.CsPing, 4, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.NotEqual(LevelScriptState.Active, interest.LevelScripts.GetScriptState("map01_dg003", 10000));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#5"));
    }
}

public sealed class PrologueActivationTests
{
    [Fact]
    public void ArenaAndStatue_StillStartAtTheirRealQuestStages()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_dg003");
        Assert.NotNull(scene);
        var interest = new SceneInterestManager();
        interest.ResetToPrologue(tables);
        interest.LevelScripts.ActivateServerTriggeredScripts("map01_dg003", scene);
        Assert.NotEqual(LevelScriptState.Active, interest.LevelScripts.GetScriptState("map01_dg003", 14));
        interest.Missions.AdvancePrologueToQuestIfBehind("mission_mai_e0m1_q#100", tables.Missions, null);
        Assert.True(interest.LevelScripts.CanActivateScript("map01_dg003", 10000, scene, interest.Missions.IsQuestProcessing));
        Assert.Contains(10000, interest.LevelScripts.ActivateEligibleProximateScripts("map01_dg003",
            new Vector(561.48f, 20.38f, 581.75f), scene, interest.Missions.IsQuestProcessing));
        interest.Missions.AdvancePrologueToQuestIfBehind("mission_mai_e0m1_q#13", tables.Missions, null);
        var required = interest.Missions.GetRequiredActiveScriptIds(tables.Missions, "map01_dg003");
        Assert.Contains(14, required);
        var result = interest.LevelScripts.ActivateScriptsWithRuntime("map01_dg003", required, scene);
        Assert.Contains(14, result.Activated);
        Assert.False(interest.LevelScripts.CanActivateScript("map01_dg003", 10000, scene, interest.Missions.IsQuestProcessing));
    }
}
