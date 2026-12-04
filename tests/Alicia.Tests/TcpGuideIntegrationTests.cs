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
    public async Task WarehouseFinalDialog_CompletesOnlyItsActiveQuest_AndAcceptsNextMission()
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
        interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new() { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new() { QuestId = "mission_mai_e1m2_q#140", QuestState = 2 }]
        }, tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 2, new CsFinishDialog { DialogId = "dlg_e1m2q7" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var unrelated = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#140"));
        Assert.DoesNotContain(unrelated, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4, new CsFinishDialog
            { DialogId = "dlg_e1m2q11", TrunkIdList = ["dlg_e1m2q11_004"] });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var finished = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Equal(4UL, Assert.Single(finished, f => f.Head.MsgId == (int)CmdId.ScFinishDialog).Head.UpSeqId);
        Assert.Contains(finished.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == "mission_mai_e1m2_q#140" && q.QuestState == 3);
        var updates = finished.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate)
            .Select(f => Deserialize<ScMissionStateUpdate>(f.Body)).ToList();
        Assert.Contains(updates, m => m.MissionId == "mission_mai_e1m2" && m.MissionState == 3);
        Assert.Contains(updates, m => m.MissionId == "mission_mai_e1m3" && m.MissionState == 2);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m3_q#default"));
        Assert.False(interest.Missions.EvaluateDialogConditions("dlg_e1m2q11", tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public void ActiveRepairScript_ReceivesGuideEvent_WithoutReplayingActivation()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001");
        Assert.NotNull(scene);
        var scripts = new LevelScriptManager();
        scripts.ActivateScriptsWithRuntime("map01_lv001", [20005], scene);

        var unrelated = scripts.ExecuteOnActiveScripts("map01_lv001", scene,
            "OnGuideGroupComplete", guideGroupId: "guide_group_ppole_place");
        Assert.Empty(unrelated.TriggeredServerEvents);
        Assert.Empty(unrelated.UpdatedScriptProperties);

        var repaired = scripts.ExecuteOnActiveScripts("map01_lv001", scene,
            "OnGuideGroupComplete", guideGroupId: "guide_group_repair_intro");
        Assert.Empty(repaired.TriggeredServerEvents);
        Assert.Equal(3L, Assert.Single(repaired.UpdatedScriptProperties[20005]["batteryFixStage"].ValueIntList));
        Assert.Equal(LevelScriptState.Active, scripts.GetScriptState("map01_lv001", 20005));
    }

    [Fact]
    public async Task RelayTowerTutorial_QuickbarSyncCommits_AndWaitsForActualGuideCompletion()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        Assert.Contains(121, Deserialize<ScSyncAllUnlock>(Assert.Single(login,
            f => f.Head.MsgId == (int)CmdId.ScSyncAllUnlock).Body).UnlockSystems);
        var context = Deserialize<ScFactorySyncContext>(Assert.Single(login,
            f => f.Head.MsgId == (int)CmdId.ScFactorySyncContext).Body);
        int regionNodesIndex = login.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactorySyncRegionNodes);
        Assert.InRange(regionNodesIndex,
            login.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactorySyncContext) + 1,
            login.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactorySyncCharacterWork) - 1);
        var regionNodes = Deserialize<ScFactorySyncRegionNodes>(login[regionNodesIndex].Body);
        var physicalHub = Assert.Single(regionNodes.Nodes);
        Assert.Equal(context.CurrentRegion, regionNodes.Name);
        Assert.Equal("sp_hub_1", physicalHub.TemplateId);
        Assert.Equal(3, physicalHub.NodeType);
        Assert.NotNull(physicalHub.InteractiveObject);
        Assert.DoesNotContain(context.Regions.SelectMany(r => r.Nodes), n => n.NodeId == physicalHub.NodeId);
        Assert.All(context.Quickbars, bar => Assert.Equal(32, bar.List.Count));
        Assert.Equal(Enumerable.Range(0, 2), context.Quickbars.Select(b => b.Type));
        var sourcePort = Assert.Single(context.Regions.SelectMany(r => r.Nodes), n => n.TemplateId == "power_terminal_1");
        Assert.Equal(18, sourcePort.NodeType);
        Assert.Equal(950001UL, sourcePort.InteractiveObject!.ObjectId);
        Assert.Equal("map01_lv001_power_terminal_1", sourcePort.DynamicProperty!.Values[2].StringValue);

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var session = Assert.Single(sessions.Values);
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        session.Interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"),
            new Vector(437.757f, 106.018f, 261.2f), new Vector());
        session.Interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new SavedQuest { QuestId = "mission_mai_e1m2_q#110", QuestState = 2 }]
        }, tables.Missions);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish());
        var accepted = await ReadFramesUntilAsync(_stream, CmdId.ScAcceptGuideGroup, TimeSpan.FromSeconds(5));
        Assert.Equal("guide_group_ppole_qkbar", Deserialize<ScAcceptGuideGroup>(Assert.Single(accepted,
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup).Body).GuideGroupId);
        Assert.DoesNotContain(accepted.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList),
            entity => entity.CommonInfo?.Id == 20078);

        await SendFrameAsync(_stream, CmdId.CsFactoryQuickbarSetOne, 3,
            new CsFactoryQuickbarSetOne { Type = 1, Index = 0, ItemId = "item_port_power_pole_2" });
        var changed = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryCommonRet, TimeSpan.FromSeconds(5));
        var bar = Assert.Single(Deserialize<ScFactoryModifyQuickbar>(Assert.Single(changed,
            f => f.Head.MsgId == (int)CmdId.ScFactoryModifyQuickbar).Body).Quickbars);
        Assert.Equal(1, bar.Type);
        Assert.Equal(32, bar.List.Count);
        Assert.Equal("item_port_power_pole_2", bar.List[0]);
        Assert.True(changed.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyQuickbar) <
                    changed.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModify));
        Assert.Equal(3UL, Assert.Single(changed, f => f.Head.MsgId == (int)CmdId.ScFactoryCommonRet).Head.UpSeqId);
        Assert.True(session.Interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#110"));
        Assert.False(session.Interest.Missions.IsGuideGroupCompleted("guide_group_ppole_qkbar"));

        await SendFrameAsync(_stream, CmdId.CsFactoryQuickbarSetOne, 31,
            new CsFactoryQuickbarSetOne { Type = 2, Index = 0, ItemId = "item_port_power_pole_2" });
        var invalid = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryCommonRet, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(invalid, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyQuickbar);
        Assert.False(Deserialize<ScFactoryCommonRet>(Assert.Single(invalid,
            f => f.Head.MsgId == (int)CmdId.ScFactoryCommonRet).Body).Success);
        Assert.Equal(31UL, Assert.Single(invalid, f => f.Head.MsgId == (int)CmdId.ScFactoryCommonRet).Head.UpSeqId);

        await SendFrameAsync(_stream, CmdId.CsCompleteGuideGroup, 4,
            new CsCompleteGuideGroup { GuideGroupId = "guide_group_ppole_qkbar" });
        // Drain through a subsequent request: completion is now the first response,
        // while the quest transition and next guide are subsequent notifications.
        await SendFrameAsync(_stream, CmdId.CsPing, 400, new CsPing());
        var complete = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Equal((int)CmdId.ScCompleteGuideGroup, complete[0].Head.MsgId);
        Assert.Equal(4UL, complete[0].Head.UpSeqId);
        Assert.Equal("guide_group_ppole_qkbar", Deserialize<ScCompleteGuideGroup>(complete[0].Body).GuideGroupId);
        Assert.Contains(complete, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Deserialize<ScQuestStateUpdate>(f.Body).QuestId == "mission_mai_e1m2_q#110" &&
            Deserialize<ScQuestStateUpdate>(f.Body).QuestState == 3);
        Assert.DoesNotContain(complete, f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
            Deserialize<ScSceneLevelScriptStateNotify>(f.Body).ScriptId is 20005 or 10004);
        Assert.Equal("guide_group_ppole_place", Deserialize<ScAcceptGuideGroup>(Assert.Single(complete,
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup).Body).GuideGroupId);
        Assert.True(session.Interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#111"));
        int areaFrame = complete.FindIndex(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView &&
            Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList.Any(e => e.CommonInfo?.Id == 20078));
        Assert.True(areaFrame >= 0, "Placement guide needs hidden mission area ma_e1m2_q1_07.");
        Assert.True(areaFrame < complete.FindIndex(f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup));
        Assert.DoesNotContain("ma_e1m2_q1_07",
            session.Interest.Missions.GetRequiredMissionAreaIds(tables.Missions, "map01_dg001", tables.Guides));

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 40, new CsSceneLoadFinish());
        await SendFrameAsync(_stream, CmdId.CsPing, 41, new CsPing());
        var restoredScene = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains(restoredScene.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList),
            entity => entity.CommonInfo?.Id == 20078);

        session.Interest.Inventory.FactoryItems["item_port_power_pole_2"] = 1;
        await SendFrameAsync(_stream, CmdId.CsFactoryOp, 44, new CsFactoryOp
        {
            Name = "test01", Index = "relay_actor", OpType = (int)FactoryOpType.Place,
            Place = new() { TemplateId = "power_pole_2", SceneName = "map01_lv001",
                InteractiveParam = new() { Position = new Vector(439, 106, 256) } }
        });
        var placement = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryOpRet, TimeSpan.FromSeconds(5));
        var relayNode = Assert.Single(Deserialize<ScFactoryModifyRegionNodes>(Assert.Single(placement,
            f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionNodes).Body).Nodes);
        var actorId = relayNode.InteractiveObject!.ObjectId;
        Assert.NotEqual(0UL, actorId);
        var relayActor = Assert.Single(placement.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList),
            entity => entity.CommonInfo?.Id == actorId && entity.CommonInfo.TemplateId == "int_fac_powerpole_large");
        var factoryId = relayActor.Properties["factory_inst_id"];
        Assert.Equal(17, factoryId.RealType);
        Assert.Equal((long)relayNode.NodeId, Assert.Single(factoryId.ValueIntList));
        Assert.True(session.Interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#111"));

        await SendFrameAsync(_stream, CmdId.CsCompleteGuideGroup, 5,
            new CsCompleteGuideGroup { GuideGroupId = "guide_group_ppole_place" });
        await SendFrameAsync(_stream, CmdId.CsPing, 500, new CsPing());
        var placed = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var discovery = Deserialize<ScBitsetAdd>(Assert.Single(placed, f => f.Head.MsgId == (int)CmdId.ScBitsetAdd &&
            Deserialize<ScBitsetAdd>(f.Body).Type == (int)BitsetType.FoundItem).Body);
        Assert.Equal((int)BitsetType.FoundItem, discovery.Type);
        Assert.Contains(tables.ItemNumericIds["item_port_power_pole_2"], discovery.Value);
        var guideReply = Assert.Single(placed, f => f.Head.MsgId == (int)CmdId.ScCompleteGuideGroup);
        Assert.Equal("guide_group_ppole_place", Deserialize<ScCompleteGuideGroup>(guideReply.Body).GuideGroupId);
        Assert.Equal(5UL, Assert.Single(placed,
            f => f.Head.MsgId == (int)CmdId.ScCompleteGuideGroup).Head.UpSeqId);
        Assert.Equal("guide_group_power_link", Deserialize<ScAcceptGuideGroup>(Assert.Single(placed,
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup).Body).GuideGroupId);
        Assert.DoesNotContain(placed, f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
            Deserialize<ScSceneLevelScriptStateNotify>(f.Body).ScriptId is 20005 or 10004);
        Assert.True(session.Interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#112"));
        Assert.DoesNotContain("ma_e1m2_q1_07",
            session.Interest.Missions.GetRequiredMissionAreaIds(tables.Missions, "map01_lv001", tables.Guides));
    }

    [Fact]
    public async Task TreatmentCraftGuide_IsSentOnce_AndCompletionSurvivesReload()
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
        var session = Assert.Single(sessions.Values);
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        session.Interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), new Vector(), new Vector());
        session.Interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new SavedQuest { QuestId = "mission_mai_e1m2_q#31", QuestState = 2 }]
        }, tables.Missions);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScAcceptGuideGroup, TimeSpan.FromSeconds(5));
        var guide = Deserialize<ScAcceptGuideGroup>(Assert.Single(frames,
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup).Body);
        Assert.Equal("guide_group_hdwork_medic", guide.GuideGroupId);

        // Ping is processed after scene load; all preceding notifications are included in this read.
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 3, new CsSceneLoadFinish());
        await SendFrameAsync(_stream, CmdId.CsPing, 4, new CsPing());
        var repeated = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(repeated, f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup);

        await SendFrameAsync(_stream, CmdId.CsCompleteGuideGroup, 5,
            new CsCompleteGuideGroup { GuideGroupId = guide.GuideGroupId });
        var finished = await ReadFramesUntilAsync(_stream, CmdId.ScCompleteGuideGroup, TimeSpan.FromSeconds(5));
        Assert.Equal(5UL, Assert.Single(finished, f => f.Head.MsgId == (int)CmdId.ScCompleteGuideGroup).Head.UpSeqId);
        var restored = new MissionManager();
        restored.LoadFromSave(session.Interest.Missions.ExportSave(), tables.Missions);
        Assert.DoesNotContain(guide.GuideGroupId,
            restored.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));
    }
}
