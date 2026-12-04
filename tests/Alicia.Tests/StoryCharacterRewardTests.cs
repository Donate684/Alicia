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

public sealed class StoryCharacterRewardTests
{
    internal const string Wulfgard = "chr_0006_wolfgd";

    internal static MissionsSaveState AtWulfgardQuest(string stage = "3") => new()
    {
        TrackMissionId = "mission_mai_e1m4",
        Missions = [new() { MissionId = "mission_mai_e1m4", MissionState = 2 }],
        Quests = [new() { QuestId = $"mission_mai_e1m4_q#{stage}", QuestState = 2 }]
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WulfgardRewardRecoversAfterTheConversationAndPreservesTheSquad(bool full)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        List<string> original = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"];
        if (full) original.Add("chr_0013_aglina");
        var interest = new SceneInterestManager();
        interest.TransitionToScene("map01_lv001", 21, new(), new(), original);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.Missions.LoadFromSave(AtWulfgardQuest(), tables.Missions);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));
        interest.Missions.LoadFromSave(AtWulfgardQuest("3-2"), tables.Missions);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));

        interest.Missions.LoadFromSave(AtWulfgardQuest("4"), tables.Missions);
        Assert.Equal(Wulfgard, Assert.Single(StoryCharacterRewards.Reconcile(interest, tables)).TemplateId);
        Assert.Equal(original, interest.TeamChars);
        Assert.Equal(1UL, interest.LeaderObjId);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));
    }

    internal static MissionsSaveState AtQuest(string questId) => new()
    {
        TrackMissionId = "mission_mai_e1m3",
        Missions = [new() { MissionId = "mission_mai_e1m3", MissionState = 2 }],
        Quests = [new() { QuestId = questId, QuestState = 2 },
            new() { QuestId = "mission_mai_e1m3_q#8.2", QuestState = 2 }]
    };

    [Fact]
    public void ChenReward_WaitsForMainStoryMilestone_PreservesTeamAndLiveState_AndSurvivesReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var interest = new SceneInterestManager();
        interest.TransitionToScene("map01_lv001", 21, new Vector(), new Vector(), ["chr_0003_endmin", "chr_0004_pelica"]);
        var failed = AtQuest("mission_mai_e1m3_q#10_2");
        failed.Missions[0].MissionState = 4;
        interest.Missions.LoadFromSave(failed, tables.Missions);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));
        foreach (string quest in new[] { "mission_mai_e1m3_q#8", "mission_mai_e1m3_q#9" })
        {
            interest.Missions.LoadFromSave(AtQuest(quest), tables.Missions);
            Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));
        }
        interest.Missions.LoadFromSave(AtQuest("mission_mai_e1m3_q#10_2"), tables.Missions);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.CharStates[1] = (0, 17, true);
        var team = interest.Teams[0].CharTeam.ToArray();
        int weaponCount = interest.Inventory.Weapons.Count;
        var grant = Assert.Single(StoryCharacterRewards.Reconcile(interest, tables));
        Assert.Equal("chr_0005_chen", grant.TemplateId);
        Assert.Equal(3UL, grant.ObjectId);
        Assert.Equal((0.0, 17.0f, true), interest.CharStates[1]);
        Assert.Equal(team, interest.Teams[0].CharTeam);
        Assert.Equal(["chr_0003_endmin", "chr_0004_pelica"], interest.TeamChars);
        Assert.DoesNotContain("chr_0006_wolfgd", interest.OwnedChars);
        Assert.True(interest.CharProfiles[grant.TemplateId].Hp > 0);
        Assert.NotEmpty(interest.CharProfiles[grant.TemplateId].NormalSkill);
        Assert.NotEqual(0UL, interest.Inventory.GetEquippedWeaponId(grant.ObjectId));
        Assert.Equal(weaponCount + 1, interest.Inventory.Weapons.Count);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));
        Assert.Equal(weaponCount + 1, interest.Inventory.Weapons.Count);
        var restored = new SceneInterestManager();
        restored.LoadSaves("test_story_reward", interest.ExportWorldSave(), interest.ExportInventorySave(),
            interest.Missions.ExportSave(), interest.LevelScripts.ExportSave(), tables);
        Assert.Empty(StoryCharacterRewards.Reconcile(restored, tables));
        Assert.Equal(3, restored.OwnedChars.Count);
        Assert.Equal(weaponCount + 1, restored.Inventory.Weapons.Count);
        Assert.True(restored.Missions.IsQuestProcessing("mission_mai_e1m3_q#10_2"));
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task QuarryConversationGrantsKholecAndRemovesOnlyTheMeetingActors()
    {
        const string scene = "map01_lv003", mission = "mission_mai_e2m1", dialog = "dlg_e2m1q1";
        ulong[] meetingActors = [10021, 10022];
        string[] team = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen", StoryCharacterRewardTests.Wulfgard];
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = scene, PosX = 271.197f, PosY = 132.847f, PosZ = 315.155f,
            OwnedChars = [.. team], TeamChars = [.. team]
        });
        PlayerSaveManager.SaveMissions(_testUid, new MissionsSaveState
        {
            TrackMissionId = mission,
            Missions = [new() { MissionId = mission, MissionState = 2 }],
            Quests = [new() { QuestId = mission + "_q#1", QuestState = 2 }]
        });
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var roster = Deserialize<ScSyncCharBagInfo>(Assert.Single(login, f => f.Head.MsgId == (int)CmdId.ScSyncCharBagInfo).Body);
        Assert.DoesNotContain(roster.CharInfo, c => c.TemplateId == StoryCharacterRewards.Kholec);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = scene });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var arrival = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var entered = arrival.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList).Select(npc => npc.CommonInfo!.Id).ToList();
        Assert.All(meetingActors, id => Assert.Contains(id, entered));

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4, new CsFinishDialog { DialogId = dialog });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var grant = Deserialize<ScCharBagAddChar>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar).Body).Character!;
        Assert.Equal(StoryCharacterRewards.Kholec, grant.TemplateId);
        Assert.NotEqual(0UL, grant.WeaponId);
        var removed = frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectLeaveView)
            .SelectMany(f => Deserialize<ScObjectLeaveView>(f.Body).ObjList).Select(actor => actor.ObjId).ToList();
        Assert.All(meetingActors, id => Assert.Contains(id, removed));
        Assert.DoesNotContain(10044UL, removed);
        var saved = PlayerSaveManager.LoadWorld(_testUid, out _);
        Assert.Single(saved.OwnedChars, id => id == StoryCharacterRewards.Kholec);
        Assert.Equal(team, saved.TeamChars);

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 6, new CsFinishDialog { DialogId = dialog });
        await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
        Assert.DoesNotContain(await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5)),
            f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar);
    }

    [Fact]
    public async Task WulfgardUnlocksAfterTheConversationWithoutChangingTheActiveSquad()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001",
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryCharacterRewardTests.AtWulfgardQuest("3-2"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var roster = Deserialize<ScSyncCharBagInfo>(Assert.Single(login, f => f.Head.MsgId == (int)CmdId.ScSyncCharBagInfo).Body);
        Assert.DoesNotContain(roster.CharInfo, c => c.TemplateId == StoryCharacterRewardTests.Wulfgard);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4, new CsFinishDialog { DialogId = "dlg_e1m4q15" });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var grant = Deserialize<ScCharBagAddChar>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar).Body).Character!;
        Assert.Equal(StoryCharacterRewardTests.Wulfgard, grant.TemplateId);
        Assert.NotEqual(0UL, grant.WeaponId);
        Assert.DoesNotContain(frames, f => f.Head.MsgId == (int)CmdId.ScCharBagSetTeam);
        var saved = PlayerSaveManager.LoadWorld(_testUid, out _);
        Assert.Contains(StoryCharacterRewardTests.Wulfgard, saved.OwnedChars);
        Assert.Equal(["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"], saved.TeamChars);

        await SendFrameAsync(_stream, CmdId.CsFinishDialog, 6, new CsFinishDialog { DialogId = "dlg_e1m4q15" });
        await SendFrameAsync(_stream, CmdId.ScPing, 7, new CsPing());
        Assert.DoesNotContain(await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5)),
            f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar);
    }

    [Fact]
    public async Task StoryChenGrant_IsSentBeforeTeamGuide_WithValidGearAndCharacterContracts()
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
        interest.TransitionToScene("map01_lv001", 21, new Vector(547, 106, 281), new Vector(),
            ["chr_0003_endmin", "chr_0004_pelica"]);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#9"), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneUpdateLevelScriptProperty, 2,
            new CsSceneUpdateLevelScriptProperty { SceneName = "map01_lv001", ScriptId = 10002,
                Properties = new() { ["isDone"] = new() { RealType = 1, ValueType = 1, ValueBoolList = [true] } } });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var added = Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar);
        var character = Deserialize<ScCharBagAddChar>(added.Body).Character!;
        Assert.Equal("chr_0005_chen", character.TemplateId);
        Assert.Equal(3UL, character.ObjId);
        Assert.NotNull(character.BattleInfo);
        Assert.NotNull(character.SkillInfo);
        Assert.NotEmpty(character.NormalSkill);
        Assert.NotEqual(0UL, character.WeaponId);
        int gearIndex = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        int charIndex = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar);
        int guideIndex = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup &&
            Deserialize<ScAcceptGuideGroup>(f.Body).GuideGroupId == "guide_group_team");
        Assert.True(gearIndex >= 0 && gearIndex < charIndex && guideIndex > charIndex);
        Assert.Contains(frames.Where(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify)
            .SelectMany(f => Deserialize<ScItemBagSyncModify>(f.Body).Depot.Values).SelectMany(d => d.InstList),
            i => i.Inst?.InstId == character.WeaponId);
        Assert.Equal(["chr_0003_endmin", "chr_0004_pelica"], interest.TeamChars);
        var saved = PlayerSaveManager.LoadWorld(_testUid, out _);
        Assert.Contains("chr_0005_chen", saved.OwnedChars);
        Assert.Empty(StoryCharacterRewards.Reconcile(interest, tables));

        // Deployment still belongs to the actual team-edit RPC used by the tutorial.
        await SendFrameAsync(_stream, CmdId.CsCharBagSetTeam, 4,
            new CsCharBagSetTeam { TeamIndex = 0, CharTeam = [1, 2, 3] });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var deployed = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains("chr_0005_chen", interest.TeamChars);
        Assert.Contains(deployed.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.CharList),
            c => c.CommonInfo?.Id == 3 && c.CommonInfo.TemplateId == "chr_0005_chen");
    }

    [Fact]
    public async Task Login_RecoversEarnedMissingChen_InFullRosterSync_WithoutChangingQuest()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState { SceneName = "map01_lv001",
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"], TeamChars = ["chr_0003_endmin", "chr_0004_pelica"] });
        PlayerSaveManager.SaveMissions(_testUid, StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#10_2"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var roster = Deserialize<ScSyncCharBagInfo>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSyncCharBagInfo).Body);
        Assert.Single(roster.CharInfo, c => c.TemplateId == "chr_0005_chen");
        Assert.Equal(3, roster.CharInfo.Count);
        Assert.Equal(new ulong[] { 1, 2 }, roster.TeamInfo[0].CharTeam);
        var missions = PlayerSaveManager.LoadMissions(_testUid);
        Assert.Contains(missions.Quests, q => q.QuestId == "mission_mai_e1m3_q#10_2" && q.QuestState == 2);
    }
}
