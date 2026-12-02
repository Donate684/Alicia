using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class TeleportPointTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task RecordedQuarryActivation_PublishesActiveMark_AndOldSavedActivationSurvivesOtherMapLogin()
    {
        using var context = new Context();
        var point = context.Tables.MapMarks["camp_lv003_514"];
        var interest = context.At(point);
        Assert.Equal(1, Mark(context.Server, interest, point.MarkInsId).MarkState);
        // Exact command84 body from report6700246d event162/seq98.
        var frames = await CallTrigger(context.Server, interest,
            Convert.FromBase64String("CgttYXAwMV9sdjAwMxCCBBoIYWN0aXZhdGUiHwoHbWFya19pZBIUCAcQBzIOY2FtcF9sdjAwM181MTQ="));
        var changed = Read<ScSceneMapMarkModify>(Assert.Single(frames, f => f.Head.MsgId == 45).Body);
        Assert.Equal(2, Assert.Single(changed.ChangedList).MarkState);
        Assert.Equal(point.MarkInsId, changed.ChangedList[0].MarkInstId);
        Assert.Equal(98UL, Assert.Single(frames, f => f.Head.MsgId == 56).Head.UpSeqId);
        Assert.True(Read<ScSceneUpdateInteractiveProperty>(Assert.Single(frames, f => f.Head.MsgId == 28).Body).Properties["is_enabled"].ValueBoolList[0]);
        Assert.Empty(interest.DynamicMapMarks);
        var saved = PlayerSaveManager.LoadWorld(interest.Uid, out _);
        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves(interest.Uid, saved, new(), new(), new(), context.Tables);
        reloaded.TransitionToScene("map01_lv001", 21, new(469, 107, 217), new());
        Assert.Equal(2, Mark(context.Server, reloaded, point.MarkInsId).MarkState);
        Assert.DoesNotContain(Sync(context.Server, reloaded).SceneMapMarkList,
            m => m.MarkInstId == "camp_lv003_515"); // An undiscovered foreign point is not unlocked.
        // Client mark updates cannot undo a real activation or activate a closed point.
        var updates = await Call(context.Server, "HandleMapMarkUpdateStateAsync", reloaded,
            Bytes(new CsSceneMapMarkUpdateState { MarkInstId = point.MarkInsId, MarkState = 1 }));
        Assert.Equal(2, Read<ScSceneMapMarkModify>(Assert.Single(updates).Body).ChangedList[0].MarkState);
    }

    [Fact]
    public async Task EveryAuthoredCampfireMark_ActivatesThroughTheSameHandler_WithoutTrustingRequestMarkId()
    {
        using var context = new Context();
        var points = context.Tables.MapMarks.Values.Where(m => m.MarkInfoId == "mark_sp_campfire").ToList();
        Assert.Equal(14, points.Count);
        foreach (var point in points)
        {
            var interest = context.At(point);
            var request = new CsSceneInteractiveEventTrigger { SceneName = point.LevelId, Id = point.LogicId,
                EventName = "activate", Properties = new() { ["mark_id"] = new() { ValueType = 7, RealType = 7, ValueStringList = ["forged_point"] } } };
            var frames = await CallTrigger(context.Server, interest, Bytes(request));
            var mark = Assert.Single(Read<ScSceneMapMarkModify>(Assert.Single(frames, f => f.Head.MsgId == 45).Body).ChangedList);
            Assert.Equal(point.MarkInsId, mark.MarkInstId); Assert.Equal(2, mark.MarkState);
            Assert.False(interest.GetInteractiveProperties(point.LogicId)!.ContainsKey("mark_id") &&
                interest.GetInteractiveProperties(point.LogicId)!["mark_id"].ValueStringList.Contains("forged_point"));
            Assert.DoesNotContain(Sync(context.Server, interest).SceneMapMarkList, m => m.MarkInstId == "forged_point");
        }
    }

    [Theory]
    [InlineData("inactive")]
    [InlineData("dead")]
    [InlineData("not-visible")]
    public async Task InvalidActivationAndMapStateRequest_DoNotUnlockAPoint(string variant)
    {
        using var context = new Context();
        var point = context.Tables.MapMarks["camp_lv003_514"];
        var interest = context.At(point);
        if (variant == "dead") interest.MarkEntityKilled(point.LogicId);
        if (variant == "not-visible") interest.TransitionToScene(point.LevelId, 3, new(-1000, 0, -1000), new());
        var frames = await CallTrigger(context.Server, interest,
            Bytes(new CsSceneInteractiveEventTrigger { SceneName = point.LevelId, Id = point.LogicId,
                EventName = variant == "inactive" ? "other" : "activate" }));
        Assert.DoesNotContain(frames, f => f.Head.MsgId == 45);
        var updates = await Call(context.Server, "HandleMapMarkUpdateStateAsync", interest,
            Bytes(new CsSceneMapMarkUpdateState { MarkInstId = point.MarkInsId, MarkState = 2 }));
        Assert.Equal(1, Read<ScSceneMapMarkModify>(Assert.Single(updates).Body).ChangedList[0].MarkState);
        Assert.Equal(0, interest.LastCampId);
    }

    [Theory]
    [InlineData("camp_lv003_515", false)]
    [InlineData("camp_lv001_246", true)]
    public async Task MapTeleport_UsesAuthoredArrival_AndKeepsSceneLoadHandshake(string destination, bool crossMap)
    {
        using var context = new Context();
        var interest = context.At(context.Tables.MapMarks["camp_lv003_514"]);
        var point = context.Tables.MapMarks[destination];
        var actor = context.Levels.GetScene(point.LevelId)!.InteractivesById[point.LogicId];
        var properties = LevelScriptManager.ConvertProperties(actor.Properties);
        var pos = properties["position"].ValueFloatList;
        var rot = properties["rotation"].ValueFloatList;
        // Native TeleportToEntity reads level data and its position/rotation properties;
        // it does not require the destination actor to be in current AOI. Map reason=0.
        var frames = await Call(context.Server, "HandleSceneTeleportAsync", interest,
            Bytes(new CsSceneTeleport { SceneName = point.LevelId, Position = new(pos[0], pos[1], pos[2]),
                Rotation = new(rot[0], rot[1], rot[2]), TeleportReason = 0 }));
        var ack = Assert.Single(frames, f => f.Head.MsgId == 46);
        Assert.Equal(98UL, ack.Head.UpSeqId);
        Assert.Equal(pos[0], Read<ScSceneTeleport>(ack.Body).Position!.X);
        Assert.Equal(point.LevelId, interest.CurrentScene);
        Assert.Equal(context.Tables.GetSceneId(point.LevelId), interest.CurrentSceneId);
        Assert.Equal(crossMap, frames.Any(f => f.Head.MsgId == 24));
        Assert.Equal(crossMap, interest.PendingTeleportOnSceneLoad);
        if (crossMap) Assert.DoesNotContain(frames, f => f.Head.MsgId == 21);
    }

    [Theory]
    [InlineData("dgpoint_lv001_3")]
    [InlineData("dgpoint_lv006_6")]
    public async Task RiftQuickTravel_RequiresDiscovery_AndUsesEntranceWithoutStartingCombat(string id)
    {
        using var context = new Context();
        var point = context.Tables.MapMarks[id];
        var actor = context.Levels.GetScene(point.LevelId)!.InteractivesById[point.LogicId];
        var interest = context.At(point);
        var request = Bytes(new CsSceneTeleport { SceneName = point.LevelId,
            Position = new(actor.Position.X, actor.Position.Y, actor.Position.Z), Rotation = new(0, 321, 0) });
        var published = await Call(context.Server, "HandleMapMarkUpdateStateAsync", interest,
            Bytes(new CsSceneMapMarkUpdateState { MarkInstId = id, MarkState = 2 }));
        Assert.Equal(0, Assert.Single(Read<ScSceneMapMarkModify>(Assert.Single(published).Body).ChangedList).MarkState);
        Assert.DoesNotContain(Sync(context.Server, interest).SceneMapMarkList, m => m.MarkInstId == id);
        var denied = await Call(context.Server, "HandleSceneTeleportAsync", interest, request);
        Assert.Contains(denied, f => f.Head.MsgId == 3);

        var activated = await CallTrigger(context.Server, interest, Bytes(new CsSceneInteractiveEventTrigger
        {
            SceneName = point.LevelId, Id = point.LogicId, EventName = "activate",
            Properties = new() { ["mark_id"] = new() { ValueType = 7, RealType = 7, ValueStringList = ["fake"] } }
        }));
        var mark = Assert.Single(Read<ScSceneMapMarkModify>(Assert.Single(activated, f => f.Head.MsgId == 45).Body).ChangedList);
        Assert.Equal(id, mark.MarkInstId);
        Assert.Equal(2, mark.MarkState);
        Assert.Equal(0, interest.LastCampId);

        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves(interest.Uid, PlayerSaveManager.LoadWorld(interest.Uid, out _), new(), new(), new(), context.Tables);
        reloaded.TransitionToScene("map01_lv003", context.Tables.GetSceneId("map01_lv003"), new(300, 110, 250), new());
        reloaded.PendingTeleportOnSceneLoad = false;
        Assert.Equal(2, Mark(context.Server, reloaded, id).MarkState);
        var arrived = await Call(context.Server, "HandleSceneTeleportAsync", reloaded, request);
        var reply = Read<ScSceneTeleport>(Assert.Single(arrived, f => f.Head.MsgId == 46).Body);
        Assert.Equal(point.LevelId, reply.SceneName);
        Assert.Equal(actor.Position.Y, reply.Position!.Y);
        Assert.Equal(actor.Rotation.Y, reply.Rotation!.Y);
        Assert.Equal(point.LevelId, reloaded.CurrentScene);
        Assert.Null(reloaded.Dungeons.ActiveRun);
        Assert.Contains(arrived, f => f.Head.MsgId == 24);
        Assert.DoesNotContain(arrived, f => f.Head.MsgId is 3 or 21 or 301);
    }

    private static SceneMapMark Mark(GameServer server, SceneInterestManager interest, string id) =>
        Assert.Single(Sync(server, interest).SceneMapMarkList, m => m.MarkInstId == id);
    private static ScSceneMapMarkSync Sync(GameServer server, SceneInterestManager interest) =>
        (ScSceneMapMarkSync)typeof(GameServer).GetMethod("BuildMapMarkSyncPacket", Flags)!.Invoke(server, [interest])!;
    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
    private static byte[] Bytes<T>(T value) { using var stream = new MemoryStream(); Serializer.Serialize(stream, value); return stream.ToArray(); }
    private static Task<List<(CsHead Head, byte[] Body)>> CallTrigger(GameServer server, SceneInterestManager interest, byte[] input) =>
        RunFrame(output => server.WorldInteraction.HandleInteractiveTriggerAsync(
            server.CreateContext(output, interest, CancellationToken.None), input, new CsHead { UpSeqId = 98 }));
    private static Task<List<(CsHead Head, byte[] Body)>> Call(GameServer server, string method, SceneInterestManager interest, byte[] input) =>
        RunFrame(output => (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(server,
            [output, input, new CsHead { UpSeqId = 98 }, interest, CancellationToken.None])!);
    private static async Task<List<(CsHead Head, byte[] Body)>> RunFrame(Func<MemoryStream, Task> exec)
    {
        using var output = new MemoryStream();
        await exec(output);
        byte[] bytes = output.ToArray(); var frames = new List<(CsHead, byte[])>();
        for (int offset = 0; offset < bytes.Length;)
        {
            int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
            frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
            offset += 3 + h + b;
        }
        return frames;
    }

    private sealed class Context : IDisposable
    {
        public GameServer Server { get; } = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-tp-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(Server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(Server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public SceneInterestManager At(MapMarkInsDef point)
        {
            var interest = new SceneInterestManager { Uid = "point-" + point.MarkInsId };
            var pos = point.Pos!;
            interest.TransitionToScene(point.LevelId, Tables.GetSceneId(point.LevelId), new(pos.X, pos.Y, pos.Z), new());
            // Some original points are story-hidden; simulate the legitimate Show before interacting.
            interest.MarkEntitiesRevealed([point.LogicId]);
            interest.InitializeScene(Levels.GetScene(point.LevelId), point.LevelId, interest.CurrentSceneId, interest.Position, interest.Rotation, false);
            interest.RevealEntities(Levels.GetScene(point.LevelId), [point.LogicId]);
            Assert.True(interest.IsEntityVisible(point.LogicId), point.MarkInsId);
            interest.PendingTeleportOnSceneLoad = false;
            return interest;
        }
        public void Dispose() { Server.Dispose(); _isolation.Dispose(); if (Directory.Exists(_root)) Directory.Delete(_root, true); }
    }
}
