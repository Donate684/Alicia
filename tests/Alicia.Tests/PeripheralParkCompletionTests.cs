using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class PeripheralParkCompletionTests
{
    private const string Mission = "mission_mai_e2m2";
    private const string NextMission = "mission_mai_e2m3";
    private const string Map = "map01_lv005";
    private const string Terminal = "mission_mai_e2m2_q#11";
    private const string Legacy = "mission_mai_e2m2_q#1_3";
    private static readonly string[] HiddenIds = ["2_2", "2_5", "5_44"];

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ActualDialogOrExactLegacyReconnect_EndsMission_ThenStartsOriginalNextAreaGoal(bool legacy)
    {
        using var c = new Context();
        c.Enter(legacy ? Legacy : Terminal, Map);
        if (legacy) c.Player.Position = new(623.095f, 100.835f, 542.531f); // Fresh read-only snapshot after the dialogue.
        var hidden = c.Player.Missions.ExportSave();
        hidden.Quests.AddRange(HiddenIds.Select(id => new SavedQuest { QuestId = Mission + "_q#" + id, QuestState = 2 }));
        c.Player.Missions.LoadFromSave(hidden, c.Tables.Missions);
        Assert.Equal(2, c.Player.Missions.GetScriptMissionState(Mission)); // Loading never repairs progress itself.
        var frames = legacy
            ? await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map })
            : await c.Dispatch(CmdId.CsFinishDialog, Dialog());
        if (!legacy)
        {
            Assert.Equal(131, frames[0].Head.MsgId);
            Assert.Equal(473UL, frames[0].Head.UpSeqId);
            Assert.Equal("dlg_e2m2q11", Read<ScFinishDialog>(frames[0].Body).DialogId);
        }
        else Assert.DoesNotContain(frames, f => f.Head.MsgId == 131);
        Assert.Equal(3, c.Player.Missions.GetScriptMissionState(Mission));
        Assert.Equal(2, c.Player.Missions.GetScriptMissionState(NextMission));
        Assert.Equal(NextMission, c.Player.Missions.TrackMissionId);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m3_q1"));
        Assert.False(c.Player.Missions.ActiveQuests["mission_mai_e2m3_q1"].Objectives["69275694"].IsComplete);
        Assert.Contains(frames.Where(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate).Select(f => Read<ScMissionStateUpdate>(f.Body)),
            m => m.MissionId == NextMission && m.MissionState == 2);
        Assert.Contains(frames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestObjectivesUpdate).Select(f => Read<ScQuestObjectivesUpdate>(f.Body)),
            q => q.QuestId == "mission_mai_e2m3_q1" && q.QuestObjectives.Any(o => o.ConditionId == "69275694"));
        Assert.DoesNotContain(c.Player.Missions.ActiveQuests.Keys, q => c.Tables.Missions.GetQuestOwner(q)?.MissionId == Mission);
        Assert.DoesNotContain(frames.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)),
            q => q.QuestState == 2 && q.QuestId is Terminal or Legacy);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46); // Same-map mission acceptance cannot teleport.
        var reward = c.Tables.Rewards["reward_mission_main_e2m2"].ItemBundles;
        foreach (var group in reward.GroupBy(b => b.Id)) Assert.Equal(group.Sum(b => b.Count), c.Player.Inventory.GetTotalCount(group.Key));
        var rewardCounts = reward.GroupBy(b => b.Id).ToDictionary(g => g.Key, g => c.Player.Inventory.GetTotalCount(g.Key));
        var missions = PlayerSaveManager.LoadMissions(c.Player.Uid);
        c.Player.Missions.LoadFromSave(missions, c.Tables.Missions);
        await c.Dispatch(CmdId.CsFinishDialog, Dialog());
        await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        foreach (var (id, count) in rewardCounts) Assert.Equal(count, c.Player.Inventory.GetTotalCount(id));
        Assert.Equal(NextMission, c.Player.Missions.TrackMissionId);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m3_q1"));
    }

    [Theory]
    [InlineData("earlier")]
    [InlineData("wrong-map")]
    [InlineData("parallel-main")]
    [InlineData("unknown-later")]
    [InlineData("unfinished-dialog")]
    public void RecoveryRejectsOtherStagesMapsOrParallelMainQuests_AndDoesNotSkipDialogue(string variant)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        string stage = variant switch { "earlier" => "mission_mai_e2m2_q#8", "unknown-later" => "mission_mai_e2m2_q#5_6",
            "unfinished-dialog" => Terminal, _ => Legacy };
        var save = StoryNpcTrackingTests.At(Mission, stage);
        if (variant == "parallel-main") save.Quests.Add(new() { QuestId = "mission_mai_e2m2_q#8", QuestState = 2 });
        var missions = new MissionManager(); missions.LoadFromSave(save, tables.Missions);
        string before = JsonSerializer.Serialize(missions.ExportSave());
        var update = missions.ReconcileTerminalQuests(tables.Missions, new() { SceneName = variant == "wrong-map" ? "map01_lv003" : Map });
        Assert.False(update.HasAnyChange);
        Assert.Equal(before, JsonSerializer.Serialize(missions.ExportSave()));
        Assert.Equal(2, missions.GetScriptMissionState(Mission));
        Assert.False(missions.HasMission(NextMission));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WrongDialogOrWrongMap_DoesNotCompleteTerminalOrAcceptNextMission(bool wrongMap)
    {
        using var c = new Context(); c.Enter(Terminal, wrongMap ? "map01_lv003" : Map);
        await c.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = wrongMap ? "dlg_e2m2q11" : "dlg_e2m2q2" });
        Assert.True(c.Player.Missions.IsQuestProcessing(Terminal));
        Assert.False(c.Player.Missions.HasMission(NextMission));
    }

    private static CsFinishDialog Dialog() => new() { DialogId = "dlg_e2m2q11", TrunkIdList =
        ["dlg_e2m2q11_013", "dlg_e2m2q11_015", "dlg_e2m2q11_016", "dlg_e2m2q11_017", "dlg_e2m2q11_018",
         "dlg_e2m2q11_019", "dlg_e2m2q11_020", "dlg_e2m2q11_021", "dlg_e2m2q11_002", "dlg_e2m2q11_004",
         "dlg_e2m2q11_005", "dlg_e2m2q11_008", "dlg_e2m2q11_009", "dlg_e2m2q11_011", "dlg_e2m2q11_012"] };
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-park-terminal-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "park-terminal-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets();
        }
        public void Enter(string quest, string scene) => Player.LoadSaves(Player.Uid,
            new() { SceneName = scene, PosX = 604.97125f, PosY = 97.69627f, PosZ = 532.41864f },
            new(), StoryNpcTrackingTests.At(Mission, quest), new(), Tables);
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 473 }, "park-terminal-test", Player, CancellationToken.None])!;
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
