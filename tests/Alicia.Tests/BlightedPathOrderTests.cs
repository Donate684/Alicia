using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class BlightedPathOrderTests
{
    private const string Mission = "mission_mai_e2m4", Next = "mission_mai_e2m5", Map = "map01_lv005";
    private const string Approach = "mission_mai_e2m4_q#40", Fight = "mission_mai_e2m4_q#45", Exit = "mission_mai_e2m4_q#50";

    [Fact]
    public async Task ApproachStartsThreeEnemyFight_BeforeExit_ThenRealArrivalStartsNextMission()
    {
        using var c = new Context(); c.Enter(Approach);
        // Exact request body from real event222, before the source-map exit.
        var entered = await c.Dispatch(CmdId.CsUpdateQuestObjective, Read<CsUpdateQuestObjective>(
            Convert.FromBase64String("ChVtaXNzaW9uX21haV9lMm00X3EjNDASDAoIMDMyODFlMzgQAQ==")));
        Assert.Equal((int)CmdId.ScQuestObjectivesUpdate, entered[0].Head.MsgId);
        Assert.Equal(661UL, entered[0].Head.UpSeqId);
        var reply = Read<ScQuestObjectivesUpdate>(entered[0].Body);
        Assert.Equal(Approach, reply.QuestId);
        Assert.True(Assert.Single(reply.QuestObjectives).IsComplete);
        Assert.Contains(entered.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)),
            q => q.QuestId == Fight && q.QuestState == 2);
        Assert.True(c.Player.Missions.IsQuestProcessing(Fight));
        Assert.False(c.Player.Missions.IsQuestProcessing(Exit));
        Assert.False(c.Player.Missions.EvaluateMapEnteredConditions("map01_lv006", c.Tables.Missions, new() { SceneName = "map01_lv006" }).HasAnyChange);
        Assert.False(c.Player.Missions.HasMission(Next));
        Assert.False(c.Player.Missions.ActiveQuests[Fight].Objectives["ac53434e"].IsComplete);
        Assert.Equal(0, c.Player.Missions.ActiveQuests[Fight].Objectives["ac53434e"].Values.GetValueOrDefault("ac53434e"));
        var savedArrival = PlayerSaveManager.LoadMissions(c.Player.Uid);
        Assert.DoesNotContain(savedArrival.Quests, q => q.QuestId == Approach);
        Assert.Contains(savedArrival.Quests, q => q.QuestId == Fight && q.QuestState == 2);
        await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 50427 });
        await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 50427 });
        Assert.True(c.Player.Missions.IsQuestProcessing(Fight));
        await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 50428 });
        Assert.True(c.Player.Missions.IsQuestProcessing(Fight));
        var finalKill = await c.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 50429 });
        Assert.True(c.Player.Missions.IsQuestProcessing(Exit));
        Assert.False(c.Player.Missions.HasMission(Next));
        Assert.Contains(finalKill.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)), q => q.QuestId == Exit && q.QuestState == 2);
        Assert.DoesNotContain(finalKill, f => f.Head.MsgId is 24 or 46);
        c.Player.Missions.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        Assert.True(c.Player.Missions.IsQuestProcessing(Exit));
        await c.Dispatch(CmdId.CsSceneTeleport, new CsSceneTeleport { SceneName = "map01_lv006", Position = new(683.75f,68.53f,120.48f), TeleportReason = 1 });
        var arrival = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv006" });
        Assert.Equal(3, c.Player.Missions.GetScriptMissionState(Mission));
        Assert.Equal(Next, c.Player.Missions.TrackMissionId);
        Assert.True(c.Player.Missions.IsQuestProcessing(Next + "_q#02"));
        Assert.False(c.Player.Missions.HasMission("mission_mai_e2m7"));
        Assert.False(c.Player.Missions.ActiveQuests[Next + "_q#02"].Objectives["10a6ec16"].IsComplete);
        Assert.DoesNotContain(arrival.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)), q => q.QuestId == Fight && q.QuestState == 2);
        Assert.Contains(arrival.Where(f => f.Head.MsgId == 112).Select(f => Read<ScMissionStateUpdate>(f.Body)), m => m.MissionId == Next && m.MissionState == 2);
        var inventory = JsonSerializer.Serialize(c.Player.ExportInventorySave());
        c.Player.Missions.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv006" });
        Assert.Equal(inventory, JsonSerializer.Serialize(c.Player.ExportInventorySave()));
        Assert.True(c.Player.Missions.IsQuestProcessing(Next + "_q#02"));
    }

    [Theory]
    [InlineData("map01_lv005")]
    [InlineData("map01_lv006")]
    public void ExistingLateFightOrEarlierStage_IsNotSkippedOrMigrated(string scene)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        foreach (string quest in new[] { Approach, Fight })
        {
            var missions = new MissionManager(); missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, quest), tables.Missions);
            string before = JsonSerializer.Serialize(missions.ExportSave());
            Assert.False(missions.ReconcileTerminalQuests(tables.Missions, new() { SceneName = scene }).HasAnyChange);
            Assert.False(missions.EvaluateMapEnteredConditions(scene, tables.Missions, new() { SceneName = scene }).HasAnyChange);
            Assert.Equal(before, JsonSerializer.Serialize(missions.ExportSave()));
        }
    }

    [Fact]
    public void ReviewedRoute_PreservesOriginalDictionaryAndForeignAliasDefinitions()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var mission = tables.Missions.Get(Mission)!;
        Assert.True(mission.Quests.FindIndex(q => q.QuestId == Exit) < mission.Quests.FindIndex(q => q.QuestId == Fight));
        Assert.Equal(["01", "05", "10", "20", "40", "45", "50"], mission.ProgressionQuests.Select(q => q.QuestId.Split("_q#")[1]));
        Assert.True(mission.Route!.IsValidFor(mission));
        Assert.Equal(5, tables.Missions.Get("mission_e2m4")!.Quests.Count);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-blighted-order-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "blighted-order-test" };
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
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "blighted-order-test", Player, CancellationToken.None])!;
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
