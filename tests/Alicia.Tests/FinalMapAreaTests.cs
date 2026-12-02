using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FinalMapAreaTests
{
    private const string Mission = "mission_mai_e2m5", Map = "map01_lv006";
    private const string First = "mission_mai_e2m5_q#02", Next = "mission_mai_e2m5_q#03";

    [Fact]
    public async Task RecordedLeaderPosition_EntersOriginalFirstArea_AndStartsNextUnfinishedGoal()
    {
        using var c = new Context(); c.Enter(First);
        var frames = await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new() { ObjId = c.Player.LeaderObjId,
            MotionInfo = new() { Position = new(689.9587f,66.54141f,140.93683f), Rotation = new() } }] });
        Assert.False(c.Player.Missions.IsQuestProcessing(First));
        Assert.True(c.Player.Missions.IsQuestProcessing(Next));
        Assert.False(c.Player.Missions.ActiveQuests[Next].Objectives["e72089d9"].IsComplete);
        var updates = frames.Where(f => f.Head.MsgId == 111).Select(f => Read<ScQuestStateUpdate>(f.Body)).ToList();
        Assert.Contains(updates, q => q.QuestId == First && q.QuestState == 3);
        Assert.Contains(updates, q => q.QuestId == Next && q.QuestState == 2);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46);
        c.Player.Missions.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        Assert.True(c.Player.Missions.IsQuestProcessing(Next));
    }

    [Fact]
    public void AllOriginalE2m5AreasBindUniquely_AndRealGeometryPreservesBoundaries()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene(Map)!;
        var mission = tables.Missions.Get(Mission)!;
        var areas = mission.Quests.SelectMany(q => q.Objectives).Select(o => o.Condition)
            .Where(c => c?.Type == "ReachDestination").Select(c => c!.AreaId!).Distinct().ToList();
        Assert.Equal(19, areas.Count);
        foreach (string id in areas)
        {
            var area = Assert.IsType<LvInteractive>(scene.FindInteractiveByMissionArea(id));
            Assert.Single(scene.Interactives, i => i.Properties.Any(p => p.Key == "mission_area_uid" &&
                p.Value?.ValueArray.FirstOrDefault()?.ValueString == id));
            Assert.True(area.ComponentProperties.ContainsKey("TriggerObserver"));
        }
        var first = scene.FindInteractiveByMissionArea("e2m5_1")!;
        Assert.Equal(50009UL, first.LevelLogicId);
        Assert.True(SceneTriggerGeometry.Contains(first, new(689.9587f,66.54141f,140.93683f)));
        Assert.False(SceneTriggerGeometry.Contains(first, new(683.75f,68.53f,120.48f)));
        Assert.False(SceneTriggerGeometry.Contains(first, new(689.9587f,100f,140.93683f)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OutsideAreaOrNonLeaderMovement_DoesNotCompleteFirstGoal(bool nonLeader)
    {
        using var c = new Context(); c.Enter(First);
        var before = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        await c.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove { MoveInfo = [new() { ObjId = nonLeader ? 50009UL : c.Player.LeaderObjId,
            MotionInfo = new() { Position = nonLeader ? new(689.9587f,66.54141f,140.93683f) : new(683.75f,68.53f,120.48f), Rotation = new() } }] });
        Assert.Equal(before, JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-final-map-areas-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "final-map-areas-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets();
        }
        public void Enter(string quest) => Player.LoadSaves(Player.Uid,
            new() { SceneName = Map, PosX = 683.75f, PosY = 68.53f, PosZ = 120.48f },
            new(), StoryNpcTrackingTests.At(Mission, quest), new(), Tables);
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "final-map-areas-test", Player, CancellationToken.None])!;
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
