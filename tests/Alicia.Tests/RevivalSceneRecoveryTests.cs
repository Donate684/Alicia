using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class RevivalSceneRecoveryTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData("map01_lv003", 12, 1552, 1268)]
    [InlineData("map01_lv001", 20005, 70708, 70711)]
    public async Task Revival_RecreatesSurvivingInteractivesAndSendsSavedScripts_WithoutResettingStory(string sceneName, int owner, ulong actorId, ulong hiddenId)
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var scene = levels.GetScene(sceneName)!; var actor = scene.InteractivesById[actorId];
        var position = new Vector(actor.Position.X, actor.Position.Y, actor.Position.Z);
        var interest = new SceneInterestManager { Uid = "revival-" + sceneName, RevivalMode = 2,
            CheckpointScene = sceneName, CheckpointPos = position };
        interest.BindMissionCatalog(tables.Missions);
        interest.OwnedChars.Clear(); interest.OwnedChars.AddRange(["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene(sceneName, tables.GetSceneId(sceneName), position, new());
        interest.InitializeScene(scene, sceneName, interest.CurrentSceneId, position, new(), false);
        interest.RevealEntities(scene, [actorId, hiddenId]);
        interest.HideEntities([hiddenId]);
        var dead = scene.Interactives.First(i => i.LevelLogicId != actorId && i.LevelLogicId != hiddenId);
        interest.MarkEntityKilled(dead.LevelLogicId);
        var enemy = scene.Enemies.First(); interest.MarkEntityKilled(enemy.LevelLogicId);
        interest.LevelScripts.ForceSetState(sceneName, owner, LevelScriptState.Active, scene);
        interest.LevelScripts.UpdateProperties(sceneName, owner, new() { ["saved_counter"] = new() { ValueType = 3, RealType = 3, ValueIntList = [7] } }, scene);
        if (sceneName == "map01_lv003")
            interest.LevelScripts.UpdateProperties(sceneName, 10, new() { ["timelineComplete"] = Bool(true) }, scene);
        interest.UpdateInteractiveProperties(actorId, new Dictionary<string, DynamicParameter> { ["preserved_flag"] = Bool(true) });
        string missions = JsonSerializer.Serialize(interest.Missions.ExportSave());
        string scripts = JsonSerializer.Serialize(interest.LevelScripts.ExportSave());
        for (ulong id = 1; id <= 3; id++) interest.CharStates[id] = (0, 0.25f, true);
        string root = Path.Combine(Path.GetTempPath(), "alicia-revival-" + Guid.NewGuid().ToString("N"));
        using var isolation = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                using var output = new MemoryStream();
                // Exact command119 has no body; retained report event188 UpSeq125.
                await (Task)typeof(GameServer).GetMethod("HandleRevivalAsync", Flags)!.Invoke(server,
                    [output, new CsHead { UpSeqId = 125 }, interest, CancellationToken.None])!;
                var frames = Frames(output.ToArray());
                int selfIndex = frames.FindIndex(f => f.Head.MsgId == 25);
                int reviveIndex = frames.FindIndex(f => f.Head.MsgId == 30);
                var self = Read<ScSelfSceneInfo>(frames[selfIndex].Body);
                Assert.Equal(1, self.SelfInfoReason);
                var ownerInfo = Assert.Single(self.LevelScripts, s => s.ScriptId == owner);
                Assert.Equal(3, ownerInfo.State); Assert.Equal(7, ownerInfo.Properties["saved_counter"].ValueIntList[0]);
                Assert.Contains(frames.Take(selfIndex).Where(f => f.Head.MsgId == 22)
                    .SelectMany(f => Read<ScObjectLeaveView>(f.Body).ObjList), i => i.ObjId == actorId);
                int enterIndex = frames.FindIndex(f => f.Head.MsgId == 21 && Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList.Any(i => i.CommonInfo!.Id == actorId));
                Assert.True(enterIndex > reviveIndex && reviveIndex > selfIndex);
                var entered = frames.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList).ToList();
                Assert.True(Assert.Single(entered, i => i.CommonInfo!.Id == actorId).Properties["preserved_flag"].ValueBoolList[0]);
                Assert.DoesNotContain(entered, i => i.CommonInfo!.Id == hiddenId || i.CommonInfo.Id == dead.LevelLogicId);
                Assert.DoesNotContain(frames.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList), m => m.CommonInfo!.Id == enemy.LevelLogicId);
                Assert.Equal(125UL, frames.Last().Head.UpSeqId);
                Assert.Equal(missions, JsonSerializer.Serialize(interest.Missions.ExportSave()));
                Assert.Equal(scripts, JsonSerializer.Serialize(interest.LevelScripts.ExportSave()));
                Assert.Equal(position.X, PlayerSaveManager.LoadWorld(interest.Uid, out _).PosX);
                Assert.Empty(interest.UpdatePosition(scene, position, new()).EnterView?.Detail?.InteractiveList ?? []);
                Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46 or 111 or 37); // No synthetic script restart or quest step.
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void InteractivePresentationInvalidation_DoesNotDropLiveEnemyOrNpcMembership()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene("map01_lv003")!;
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, 3, new(428.199f, 120.221f, 395.999f), new());
        var enemy = scene.Enemies.First(); var npc = scene.Npcs.First();
        interest.RevealEntities(scene, [enemy.LevelLogicId, npc.LevelLogicId, 1552]);
        var leave = interest.InvalidateRevivalInteractives(scene)!;
        Assert.DoesNotContain(leave.ObjList, i => i.ObjId == enemy.LevelLogicId || i.ObjId == npc.LevelLogicId);
        Assert.True(interest.IsEntityVisible(enemy.LevelLogicId)); Assert.True(interest.IsEntityVisible(npc.LevelLogicId));
        Assert.False(interest.IsEntityVisible(1552));
    }

    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
    private static List<(CsHead Head, byte[] Body)> Frames(byte[] bytes)
    {
        var frames = new List<(CsHead, byte[])>();
        for (int offset = 0; offset < bytes.Length;)
        {
            int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
            frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
            offset += 3 + h + b;
        }
        return frames;
    }
}
