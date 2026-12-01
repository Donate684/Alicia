using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class StoryReturnTravelTests
{
    private static SceneData SetStealthPhase(GameServer server, SceneInterestManager interest, TableAssetsLoader tables, int state)
    {
        interest.TransitionToScene("map01_lv001", 21, new(374.15607f, 117.61993f, 383.6944f), new(0, 90, 0));
        interest.PendingTeleportOnSceneLoad = false;
        var save = StoryNpcTrackingTests.At("mission_mai_e2m1", "mission_mai_e2m1_q#001");
        save.Missions.Add(new() { MissionId = "mission_mai_e1m3", MissionState = state });
        interest.Missions.LoadFromSave(save, tables.Missions);
        interest.BindMissionCatalog(tables.Missions);
        return ((LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!).GetScene("map01_lv001")!;
    }

    [Fact]
    public void StealthController_RetiresOnlyAfterItsMission_AndPersistsWithoutErasingCheckpointProperties()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        var scene = SetStealthPhase(server, interest, tables, 2);
        Assert.True(interest.LevelScripts.CanActivateScript(scene.SceneId, 70004, scene, interest.Missions.IsQuestProcessing));
        Assert.True(interest.LevelScripts.ForceSetState(scene.SceneId, 70004, LevelScriptState.Active, scene));
        interest.LevelScripts.UpdateProperties(scene.SceneId, 70004, new() { ["pos"] = new() { ValueType = 3, RealType = 3, ValueIntList = [4] } }, scene);
        var missions = interest.Missions.ExportSave(); missions.Missions.Single(m => m.MissionId == "mission_mai_e1m3").MissionState = 3;
        interest.Missions.LoadFromSave(missions, tables.Missions);
        var packed = interest.LevelScripts.PackedLevelScripts(scene.SceneId, scene);
        Assert.Equal((int)LevelScriptState.Disabled, packed.Single(s => s.ScriptId == 70004).State);
        Assert.False(interest.LevelScripts.CanActivateScript(scene.SceneId, 70004, scene, interest.Missions.IsQuestProcessing));
        Assert.False(interest.LevelScripts.ForceSetState(scene.SceneId, 70004, LevelScriptState.Active, scene));
        var scripts = interest.LevelScripts.ExportSave();
        interest.LevelScripts.LoadFromSave(scripts); interest.BindMissionCatalog(tables.Missions);
        Assert.Equal(LevelScriptState.Disabled, interest.LevelScripts.GetScriptState(scene.SceneId, 70004));
        Assert.Equal(4, interest.LevelScripts.GetProperty(scene.SceneId, 70004, "pos")!.ValueIntList.Single());
    }

    [Fact]
    public async Task CompletedStealthPhase_RemovesOldOwnedActors_ButDoesNotRetireOrdinaryMobsOrQin()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        var scene = SetStealthPhase(server, interest, tables, 2);
        var old = scene.Enemies.Where(e => e.BelongLevelScriptId == 70004).Select(e => e.LevelLogicId).ToArray();
        Assert.NotEmpty(old); Assert.NotNull(interest.RevealEntities(scene, old));
        var save = interest.Missions.ExportSave(); save.Missions.Single(m => m.MissionId == "mission_mai_e1m3").MissionState = 3;
        interest.Missions.LoadFromSave(save, tables.Missions);
        string root = Path.Combine(Path.GetTempPath(), "alicia-stealth-phase-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var completion = new MissionUpdateResult();
            completion.MissionUpdates.Add(new() { MissionId = "mission_mai_e1m3", MissionState = 3 });
            using var output = new MemoryStream();
            await server.QuestSync.DispatchMissionUpdateNotificationsAsync(
                server.CreateContext(output, interest, CancellationToken.None), completion, sendReplyAsNotify: true);
            var frames = Frames(output.ToArray());
            int retired = frames.FindIndex(f => f.Head.MsgId == 37 && Read<ScSceneLevelScriptStateNotify>(f.Body).ScriptId == 70004);
            Assert.True(frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate) < retired);
            Assert.Equal((int)LevelScriptState.Disabled, Read<ScSceneLevelScriptStateNotify>(frames[retired].Body).State);
            var removed = frames.Where(f => f.Head.MsgId == 22).SelectMany(f => Read<ScObjectLeaveView>(f.Body).ObjList).Select(e => e.ObjId).ToArray();
            Assert.All(old, id => Assert.Contains(id, removed));
            Assert.Null(interest.RevealEntities(scene, old));
            Assert.All(old, id => Assert.False(interest.ResetSceneEntity(scene, id)));
            var ordinary = scene.Enemies.First(e => e.BelongLevelScriptId != 70004);
            Assert.False(interest.IsRetiredStoryEntity(ordinary));
            Assert.NotNull(interest.RevealEntities(scene, [ordinary.LevelLogicId, 40037]));
            Assert.False(interest.IsRetiredStoryEntity(scene.NpcsById[40037]));
            interest.TransitionToScene("map01_lv002", 2, new(), new());
            Assert.False(interest.IsRetiredStoryEntity(new LvEnemy { BelongLevelScriptId = 70004 }));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task RecordedStaleZeroTeleport_AcknowledgesCurrentTransform_AndStaleResetCannotRespawnStealthEnemies()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        var scene = SetStealthPhase(server, interest, tables, 3);
        var before = interest.Position;
        string root = Path.Combine(Path.GetTempPath(), "alicia-stealth-teleport-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var output = new MemoryStream();
            // Exact report717c23b6 event371, seq253, explicit empty Vector2/3 messages.
            await Invoke(server, "HandleSceneTeleportAsync", output, Convert.FromBase64String("CgttYXAwMV9sdjAwMRIAGgAgAQ=="),
                new CsHead { UpSeqId = 253 }, interest, CancellationToken.None);
            var teleport = Frames(output.ToArray()).Single(f => f.Head.MsgId == 46);
            Assert.Equal(253UL, teleport.Head.UpSeqId);
            var reply = Read<ScSceneTeleport>(teleport.Body);
            Assert.Equal(before.X, reply.Position!.X); Assert.Equal(before.Y, reply.Position.Y); Assert.Equal(before.Z, reply.Position.Z);
            Assert.Equal(before.X, interest.Position.X); Assert.False(interest.PendingTeleportOnSceneLoad);
            using var reset = new MemoryStream();
            await Invoke(server, "HandleResetEntityAsync", reset, Serialize(new CsSceneResetEntity { SceneName = scene.SceneId,
                IdList = [.. scene.Enemies.Where(e => e.BelongLevelScriptId == 70004).Select(e => e.LevelLogicId)] }),
                new CsHead { UpSeqId = 254 }, interest, CancellationToken.None);
            Assert.DoesNotContain(Frames(reset.ToArray()), f => f.Head.MsgId is 21 or 50);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task ActiveStealthStage_StillAcceptsAuthoredCheckpointPosition_WithoutCompletingMission()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        var scene = SetStealthPhase(server, interest, tables, 2);
        var checkpoint = scene.InteractivesById[70746].Position;
        string root = Path.Combine(Path.GetTempPath(), "alicia-stealth-checkpoint-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var output = new MemoryStream();
            await Invoke(server, "HandleSceneTeleportAsync", output, Serialize(new CsSceneTeleport { SceneName = scene.SceneId,
                Position = new(checkpoint.X, checkpoint.Y, checkpoint.Z), Rotation = new(), TeleportReason = 1 }),
                new CsHead { UpSeqId = 255 }, interest, CancellationToken.None);
            Assert.Equal(checkpoint.X, Read<ScSceneTeleport>(Frames(output.ToArray()).Single(f => f.Head.MsgId == 46).Body).Position!.X);
            Assert.Equal(2, interest.Missions.GetScriptMissionState("mission_mai_e1m3"));
            Assert.True(interest.LevelScripts.CanActivateScript(scene.SceneId, 70004, scene, interest.Missions.IsQuestProcessing));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
