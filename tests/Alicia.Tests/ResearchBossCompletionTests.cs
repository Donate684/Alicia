using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ResearchBossCompletionTests
{
    private const string Mission = "mission_mai_e2m3", Next = "mission_mai_e2m4", Map = "map01_lv005";
    private const string Fight = "mission_mai_e2m3_q25", Radio = "mission_mai_e2m3_q26";

    [Fact]
    public async Task CompletedFightRejectsRecordedResetAndCreateAndRetiresArenaOnLoad()
    {
        using var c = new Context();
        c.Enter(Fight);
        var before = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        Assert.Contains(before.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList),
            actor => actor.CommonInfo?.Id == 40323);

        c.Player.Missions.LoadFromSave(new()
        {
            Missions = [new() { MissionId = Mission, MissionState = 3 }]
        }, c.Tables.Missions);
        var load = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        var snapshot = Read<ScSelfSceneInfo>(Assert.Single(load, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        Assert.Equal((int)LevelScriptState.Disabled, Assert.Single(snapshot.LevelScripts, s => s.ScriptId == 40007).State);
        foreach (ulong id in new ulong[] { 40281, 40321, 40322, 40323 })
            Assert.False(c.Player.IsEntityVisible(id));

        byte[] reset = Convert.FromHexString("0A0B6D617030315F6C763030351203D9BA02");
        byte[] create = Convert.FromHexString("0A0B6D617030315F6C76303035120418D9BA02");
        var resetFrames = await c.Dispatch(CmdId.CsSceneResetEntity, Read<CsSceneResetEntity>(reset));
        var createFrames = await c.Dispatch(CmdId.CsSceneCreateEntity, Read<CsSceneCreateEntity>(create));
        Assert.DoesNotContain(resetFrames.Concat(createFrames),
            f => f.Head.MsgId is (int)CmdId.ScSceneResetEntity or (int)CmdId.ScSceneCreateEntity or (int)CmdId.ScObjectEnterView);
        Assert.False(c.Player.IsEntityVisible(40281));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ActualBossKillOrSavedRadioStage_CompletesMission_AndStartsNextRealArea(bool reconnect)
    {
        using var c = new Context(); c.Enter(reconnect ? Radio : Fight);
        if (reconnect) c.Player.MarkEntityKilled(40281);
        var position = c.Player.Position;
        var frames = reconnect
            ? await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map })
            : await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 40281 });
        Assert.Equal(3, c.Player.Missions.GetScriptMissionState(Mission));
        Assert.Equal(2, c.Player.Missions.GetScriptMissionState(Next));
        Assert.Equal(Next, c.Player.Missions.TrackMissionId);
        Assert.True(c.Player.Missions.IsQuestProcessing(Next + "_q#01"));
        Assert.False(c.Player.Missions.ActiveQuests[Next + "_q#01"].Objectives["415a1216"].IsComplete);
        Assert.Equal(position, c.Player.Position);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46);
        var quests = frames.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)).ToList();
        Assert.Contains(quests, q => q.QuestId == Radio && q.QuestState == 3);
        if (!reconnect)
        {
            int start = quests.FindIndex(q => q.QuestId == Radio && q.QuestState == 2);
            Assert.True(start >= 0 && start < quests.FindIndex(q => q.QuestId == Radio && q.QuestState == 3));
        }
        else
        {
            Assert.DoesNotContain(quests, q => q.QuestId == Fight);
            Assert.DoesNotContain(quests, q => q.QuestId == Radio && q.QuestState == 2);
        }
        Assert.DoesNotContain(quests, q => q.QuestId == "mission_mai_e2m3_q13" && q.QuestState == 2);
        Assert.Contains(frames.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate).Select(f => Read<ScMissionStateUpdate>(f.Body)),
            m => m.MissionId == Next && m.MissionState == 2);
        Assert.Contains(frames.Where(f => f.Head.MsgId == 116).Select(f => Read<ScQuestObjectivesUpdate>(f.Body)),
            q => q.QuestId == Next + "_q#01" && q.QuestObjectives.Any(o => o.ConditionId == "415a1216"));
        var rewards = c.Tables.Rewards["reward_mission_main_e2m3"].ItemBundles.GroupBy(b => b.Id)
            .ToDictionary(g => g.Key, g => c.Player.Inventory.GetTotalCount(g.Key));
        foreach (var group in c.Tables.Rewards["reward_mission_main_e2m3"].ItemBundles.GroupBy(b => b.Id))
            Assert.Equal(group.Sum(b => b.Count), rewards[group.Key]);
        c.Player.Missions.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        Assert.Equal(3, c.Player.Missions.GetScriptMissionState(Mission));
        await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 40281 });
        await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        foreach (var (id, count) in rewards) Assert.Equal(count, c.Player.Inventory.GetTotalCount(id));
        Assert.True(c.Player.Missions.IsQuestProcessing(Next + "_q#01"));
    }

    [Theory]
    [InlineData(Fight, Map)]
    [InlineData("mission_mai_e2m3_q24", Map)]
    [InlineData("mission_mai_e2m3_q13", Map)]
    [InlineData(Radio, "map01_lv003")]
    public void ReconciliationDoesNotSkipOtherStagesOrWrongScene(string quest, string scene)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, quest), tables.Missions);
        string before = JsonSerializer.Serialize(missions.ExportSave());
        var update = missions.ReconcileTerminalQuests(tables.Missions, new() { SceneName = scene });
        Assert.False(update.HasAnyChange);
        Assert.Equal(before, JsonSerializer.Serialize(missions.ExportSave()));
    }

    [Fact]
    public async Task DifferentEnemyDoesNotCompleteBossFight()
    {
        using var c = new Context(); c.Enter(Fight);
        await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 40154 });
        Assert.True(c.Player.Missions.IsQuestProcessing(Fight));
        Assert.False(c.Player.Missions.HasMission(Next));
    }

    [Fact]
    public void AmbiguousParallelMainStageCannotFinishRadioBoundary()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var save = StoryNpcTrackingTests.At(Mission, Radio);
        save.Quests.Add(new() { QuestId = Fight, QuestState = 2 });
        var missions = new MissionManager(); missions.LoadFromSave(save, tables.Missions);
        string before = JsonSerializer.Serialize(missions.ExportSave());
        Assert.False(missions.ReconcileTerminalQuests(tables.Missions, new() { SceneName = Map }).HasAnyChange);
        Assert.Equal(before, JsonSerializer.Serialize(missions.ExportSave()));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-research-boss-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "research-boss-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets();
        }
        public void Enter(string quest) => Player.LoadSaves(Player.Uid,
            new() { SceneName = Map, PosX = 736.6647f, PosY = 116.50755f, PosZ = 450.81113f },
            new(), StoryNpcTrackingTests.At(Mission, quest), new(), Tables);
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "research-boss-test", Player, CancellationToken.None])!;
            var bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(_root, true); }
    }
}
