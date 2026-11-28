using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class HideoutEncounterTests
{
    [Fact]
    public void SupplyEncounter_IsQuestOwned_UsesExistingEnemies_AndDoesNotCompleteTheObjective()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#4"), tables.Missions);
        Assert.DoesNotContain(70689UL, manager.GetRequiredEnemyIds(tables.Missions, "map01_lv001"));
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#6"), tables.Missions);
        Assert.Equal(new ulong[] { 70689, 70690, 70691 }, manager.GetRequiredEnemyIds(tables.Missions, "map01_lv001"));
        Assert.Empty(manager.GetRequiredEnemyIds(tables.Missions, "map01_lv002"));
        var scene = levels.GetScene("map01_lv001")!;
        foreach (ulong id in manager.GetRequiredEnemyIds(tables.Missions, scene.SceneId))
        {
            var enemy = scene.EnemiesById[id];
            Assert.True(enemy.DefaultHide);
            Assert.Equal("eny_0029_lbmob", enemy.EntityDataIdKey);
            Assert.Equal(6, enemy.Level);
            Assert.False(manager.EvaluateEnemyKilledConditions(scene.SceneId, id, tables.Missions, null).HasAnyChange);
        }
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m4_q#6"));
        Assert.False(manager.ActiveQuests["mission_mai_e1m4_q#6"].Objectives.Values.Single().IsComplete);
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task HideoutOrder_LeaderEntersCombatArea_ThenEnemiesAppear_ThenChestCompletes()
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
        interest.TransitionToScene("map01_lv001", 21, new Vector(210, 115, 314), new Vector());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#5"), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#5"));
        Assert.False(interest.IsEntityRevealed(70689));
        var destination = new Vector(131.43f, 107.65f, 311.84f);
        await SendFrameAsync(_stream, CmdId.CsMoveObjectMove, 4, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = 70689, MotionInfo = new() { Position = destination } }] });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#5"));
        await SendFrameAsync(_stream, CmdId.CsMoveObjectMove, 6, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = interest.LeaderObjId, MotionInfo = new() { Position = destination } }] });
        await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
        var entered = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var spawned = entered.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.MonsterList).ToList();
        foreach (ulong id in new ulong[] { 70689, 70690, 70691 }) Assert.Contains(spawned, e => e.CommonInfo?.Id == id);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#6"));
        ulong sequence = 8;
        foreach (ulong id in new ulong[] { 70689, 70690, 70691 })
            await SendFrameAsync(_stream, CmdId.CsSceneKillMonster, sequence++, new CsSceneKillMonster { Id = id });
        await SendFrameAsync(_stream, CmdId.CsPing, sequence++, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#6"));
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, sequence++,
            new CsSceneInteractiveEventTrigger { SceneName = "map01_lv001", Id = 50052, EventName = "default" });
        await SendFrameAsync(_stream, CmdId.CsPing, sequence, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.False(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#6"));
        Assert.True(interest.TryGetInteractiveBool(50052, "is_collected", out bool collected) && collected);
    }

    [Theory]
    [InlineData("mission_mai_e1m4_q#5")]
    [InlineData("mission_mai_e1m4_q#6")]
    public async Task HideoutOrder_AlreadyCollectedChest_IsEvaluatedWithoutReopeningOrRepeatingRewards(string questId)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 210, PosY = 115, PosZ = 314,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica"], DeadEntities = [70689, 70690, 70691],
            InteractivePropertiesByScene = new()
            {
                ["map01_lv001"] = new()
                {
                    [50052] = new() { ["is_collected"] = SavedDynamicParam.FromDynamic(
                        new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] }) }
                }
            }
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4", questId));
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
        var loaded = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#6" && q.QuestState == 2);
        Assert.DoesNotContain(loaded, f => f.Head.MsgId == (int)CmdId.ScRewardToSceneBegin);
        Assert.All(new ulong[] { 70689, 70690, 70691 }, id =>
            Assert.Contains(id, PlayerSaveManager.LoadWorld(_testUid, out _).DeadEntities));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SupplyEncounter_SpawnsAtItsOriginalPositions_AndNeverResurrectsSavedKills(bool oneAlreadyDead)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 149, PosY = 113, PosZ = 303,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica"],
            DeadEntities = oneAlreadyDead ? [70690] : []
        });
        PlayerSaveManager.SaveMissions(_testUid,
            StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#6"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var (_, levels) = WorldProgressionTests.LoadAssets();
        for (ulong sequence = 2; sequence <= 4; sequence += 2)
        {
            await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, sequence,
                new CsSceneLoadFinish { SceneName = "map01_lv001" });
            await SendFrameAsync(_stream, CmdId.CsPing, sequence + 1, new CsPing());
            var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
            var self = Deserialize<ScSelfSceneInfo>(Assert.Single(frames,
                f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
            var enemies = self.Detail!.MonsterList.Concat(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.MonsterList)).ToList();
            foreach (ulong id in new ulong[] { 70689, 70690, 70691 })
            {
                if (oneAlreadyDead && id == 70690)
                {
                    Assert.DoesNotContain(enemies, e => e.CommonInfo?.Id == id);
                    continue;
                }
                var enemy = Assert.Single(enemies, e => e.CommonInfo?.Id == id);
                var original = levels.GetScene("map01_lv001")!.EnemiesById[id];
                Assert.Equal(6, enemy.Level);
                Assert.Equal(original.Position.X, enemy.CommonInfo!.Position!.X);
                Assert.Equal(original.Position.Y, enemy.CommonInfo.Position.Y);
                Assert.Equal(original.Position.Z, enemy.CommonInfo.Position.Z);
            }
            Assert.DoesNotContain(frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
                .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)),
                q => q.QuestId == "mission_mai_e1m4_q#6" && q.QuestState == 3);
        }
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#6" && q.QuestState == 2);
    }
}
