using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DungeonTravelTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task PlatformRift_StartsNativeControllersAndDoesNotResetSwitchesFromServer()
    {
        const string scene = "map01_dg006";
        using var server = new GameServer();
        var (_, player) = Prepare(server);
        var root = Directory.CreateTempSubdirectory("alicia-platform-rift-");
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        try
        {
            await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync,
                Bytes(new CsEnterDungeon { DungeonId = "dung01_puzzle03" }), 120, player);
            var arrival = await Call(server, "HandleSceneLoadFinishAsync",
                Bytes(new CsSceneLoadFinish { SceneName = scene }), 121, player);
            int snapshot = arrival.FindIndex(f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
            Assert.True(snapshot >= 0);
            var controllers = arrival.Skip(snapshot + 1).Where(frame => frame.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify)
                .Select(frame => Read<ScSceneLevelScriptStateNotify>(frame.Body)).ToArray();
            foreach (int id in new[] { 1, 3, 4, 5, 6 })
                Assert.Contains(controllers, controller => controller.ScriptId == id && controller.State == (int)LevelScriptState.Active);

            using var packets = new MemoryStream();
            var dispatch = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!;
            foreach (ulong id in new ulong[] { 8, 9, 17, 21, 29, 32 })
            {
                var toggle = new CsSceneUpdateInteractiveProperty { SceneName = scene, Id = id,
                    Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } } };
                await (Task)dispatch.Invoke(server, [packets, (int)CmdId.CsSceneUpdateInteractiveProperty, Bytes(toggle),
                    new CsHead { UpSeqId = id }, player.Uid, player, CancellationToken.None])!;
                Assert.False(player.TryGetInteractiveBool(id, "is_on", out bool on) && on);
            }
            Assert.DoesNotContain(player.LevelScripts.RecentExecutionTrace, trace => trace.Scene == scene &&
                trace.Step.Status == "unsupported-continued");
            Assert.False(player.Dungeons.ActiveRun!.Completed);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("dung01_puzzle01", "map01_dg005", 1, 2, 8, true)]
    [InlineData(JumpRiftLifts.Dungeon, JumpRiftLifts.Scene, 2, 4, 4, false)]
    public async Task PuzzleRifts_StartControllersAfterTheSceneSnapshot(
        string dungeonId, string scene, int first, int second, int intro, bool introScreenFinished)
    {
        using var server = new GameServer();
        var (tables, player) = Prepare(server);
        string root = Path.Combine(Path.GetTempPath(), "alicia-puzzle-rift-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync,
                Bytes(new CsEnterDungeon { DungeonId = dungeonId }), 120, player);
            var arrival = await Call(server, "HandleSceneLoadFinishAsync",
                Bytes(new CsSceneLoadFinish { SceneName = scene }), 121, player);
            int snapshot = arrival.FindIndex(f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
            Assert.True(snapshot >= 0);
            var started = arrival.Skip(snapshot + 1).Where(f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify)
                .Select(f => Read<ScSceneLevelScriptStateNotify>(f.Body)).ToList();
            Assert.Contains(started, f => f.ScriptId == first && f.State == (int)LevelScriptState.Active);
            Assert.Contains(started, f => f.ScriptId == second && f.State == (int)LevelScriptState.Active);
            Assert.False(player.Dungeons.ActiveRun!.Completed);
            Assert.Equal(introScreenFinished,
                LevelScriptManager.IsBoolTrue(player.LevelScripts.GetProperty(scene, intro, "isWScreenFinish")!));

            var reconnect = new SceneInterestManager();
            reconnect.RestoreDiagnosticCheckpoint(player.Uid, player.CaptureDiagnosticCheckpoint(), tables);
            var reload = await Call(server, "HandleSceneLoadFinishAsync",
                Bytes(new CsSceneLoadFinish { SceneName = scene }), 122, reconnect);
            var self = Read<ScSelfSceneInfo>(Assert.Single(reload, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
            Assert.Contains(self.LevelScripts, f => f.ScriptId == first && f.State == (int)LevelScriptState.Active);
            Assert.Contains(self.LevelScripts, f => f.ScriptId == second && f.State == (int)LevelScriptState.Active);
            Assert.DoesNotContain(reload.Where(f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify)
                .Select(f => Read<ScSceneLevelScriptStateNotify>(f.Body)), f => f.ScriptId == first || f.ScriptId == second);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(SceneStreamingExperiment.AllScenes)]
    public async Task CapturedEmptySquadRequest_EntersAuthoredScene_RetryKeepsOrigin_AndLeaveRestoresWorld(string? setting)
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server);
        interest.FullStreamingScene = setting;
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var before = interest.CaptureDiagnosticCheckpoint();
            byte[] captured = Convert.FromBase64String("EgxkdW5nMDFfZXhwMDE=");
            var entered = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, captured, 121, interest);
            Assert.Equal(301, entered[0].Head.MsgId);
            Assert.Equal(121UL, entered[0].Head.UpSeqId);
            var accepted = Read<ScEnterDungeon>(entered[0].Body);
            Assert.Equal("dung01_exp01", accepted.DungeonId);
            Assert.Equal("map01_dg010", accepted.SceneId);
            Assert.Equal(before.World.Teams[0].CharTeam, accepted.CharTeam);
            Assert.Equal(0UL, accepted.TeamIdx);
            Assert.Equal(24, entered[1].Head.MsgId);
            var notify = Read<ScEnterSceneNotify>(entered[1].Body);
            Assert.Equal("map01_dg010", notify.SceneName);
            Assert.Equal(16.25f, notify.Position!.Y);
            Assert.Equal(-254.75f, notify.Position.Z);
            Assert.Equal(5, interest.CharStates[1].Hp);
            Assert.Equal(before.World.OwnedChars, interest.OwnedChars);
            Assert.Empty(interest.Dungeons.PassedDungeonIds);
            Assert.Equal("map01_lv001", interest.Dungeons.ActiveRun!.ReturnScene);
            var repeated = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, captured, 122, interest);
            Assert.Single(repeated); Assert.Equal(301, repeated[0].Head.MsgId);
            Assert.Equal(381f, interest.Dungeons.ActiveRun.ReturnPosition.X);
            Assert.Equal("map01_dg010", PlayerSaveManager.LoadWorld(interest.Uid, out _).SceneName);

            var reload = new SceneInterestManager();
            var saved = interest.CaptureDiagnosticCheckpoint();
            saved.World.RevealedEntities.Add(648); // A nearby authored enemy to verify the native clear boundary.
            reload.RestoreDiagnosticCheckpoint(interest.Uid, saved, tables);
            Assert.Equal(setting == SceneStreamingExperiment.AllScenes, reload.StreamsWholeScene);
            var arrival = await Call(server, "HandleSceneLoadFinishAsync",
                Bytes(new CsSceneLoadFinish { SceneName = "map01_dg010" }), 123, reload);
            var self = Read<ScSelfSceneInfo>(Assert.Single(arrival, f => f.Head.MsgId == 25).Body);
            Assert.Null(self.Empty); Assert.Equal("dung01_exp01", self.Dungeon!.DungeonId);
            Assert.False(self.Dungeon.IsPass); Assert.False(self.Dungeon.IsReward);
            int selfIndex = arrival.FindIndex(f => f.Head.MsgId == 25);
            Assert.All(arrival.Take(selfIndex).Where(f => f.Head.MsgId == 21),
                f => Assert.Empty(Read<ScObjectEnterView>(f.Body).Detail!.MonsterList));
            Assert.Contains(arrival.Skip(selfIndex + 1).Where(f => f.Head.MsgId == 21)
                .SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList), m => m.CommonInfo!.Id == 648);
            Assert.False(reload.PendingTeleportOnSceneLoad);
            Assert.Contains("mission_gpl_e1m4_q#1", reload.Missions.ActiveQuests.Keys);
            var run = PlayerSaveManager.LoadDungeons(interest.Uid).ActiveRun!;
            Assert.Equal("map01_lv001", run.ReturnScene);
            var left = await CallDungeon(server, server.Dungeons.HandleLeaveDungeonAsync, Bytes(new CsLeaveDungeon { DungeonId = run.DungeonId }), 124, reload);
            Assert.Equal(303, left[0].Head.MsgId); Assert.Equal(124UL, left[0].Head.UpSeqId);
            Assert.Equal(24, left[1].Head.MsgId);
            Assert.Equal("map01_lv001", reload.CurrentScene);
            Assert.Equal(381f, reload.Position.X); Assert.Equal(107f, reload.Position.Y);
            Assert.Null(reload.Dungeons.ActiveRun);
            Assert.Empty(reload.Dungeons.PassedDungeonIds);
            Assert.False(reload.Missions.ActiveQuests["mission_gpl_e1m4_q#1"].Objectives["11219571"].IsComplete);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task WeaponAscensionD1_EmptySquadRequest_EntersWeaponScene()
    {
        using var server = new GameServer(); var (_, interest) = Prepare(server);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-weapon-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var entered = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync,
                Bytes(new CsEnterDungeon { DungeonId = "dung01_wpbreak01" }), 430, interest);
            var reply = Assert.Single(entered, f => f.Head.MsgId == 301);
            Assert.Equal(430UL, reply.Head.UpSeqId);
            Assert.Equal("map01_dg011", Read<ScEnterDungeon>(reply.Body).SceneId);
            var arrival = await Call(server, "HandleSceneLoadFinishAsync",
                Bytes(new CsSceneLoadFinish { SceneName = "map01_dg011" }), 431, interest);
            Assert.Equal("dung01_wpbreak01", Read<ScSelfSceneInfo>(Assert.Single(arrival, f => f.Head.MsgId == 25).Body).Dungeon!.DungeonId);
            Assert.Equal(9, interest.DungeonVariant!.SelectedScript);
            Assert.DoesNotContain(entered.Concat(arrival), f => f.Head.MsgId == 3);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task UnknownLockedWrongSquadAndWrongRun_RejectWithoutMutation()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server);
        foreach (var request in new[]
        {
            new CsEnterDungeon { DungeonId = "missing" },
            new CsEnterDungeon { DungeonId = "dung01_exp02" },
            new CsEnterDungeon { DungeonId = "dung01_exp01", CharTeam = [999] },
            new CsEnterDungeon { DungeonId = "dung01_exp01", CharTeam = [1, 1] }
        })
        {
            var result = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Bytes(request), 90, interest);
            Assert.DoesNotContain(result, f => f.Head.MsgId is 301 or 24);
            Assert.Null(interest.Dungeons.ActiveRun); Assert.Equal("map01_lv001", interest.CurrentScene);
        }
        var wrong = await CallDungeon(server, server.Dungeons.HandleLeaveDungeonAsync, Bytes(new CsLeaveDungeon { DungeonId = "dung01_exp01" }), 91, interest);
        Assert.DoesNotContain(wrong, f => f.Head.MsgId is 303 or 24);
        Assert.Equal(5, interest.CharStates[1].Hp);
        tables.Dungeons["dung01_exp01"].EnemyLevels.Clear();
        var ambiguous = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Bytes(new CsEnterDungeon { DungeonId = "dung01_exp01" }), 92, interest);
        Assert.DoesNotContain(ambiguous, f => f.Head.MsgId is 301 or 24);
        Assert.Null(interest.Dungeons.ActiveRun);
    }

    [Theory]
    [InlineData("dung01_exp01")]
    [InlineData("dung01_puzzle01")]
    public async Task ExplicitRestart_ResetsOnlyInstance_PreservesReturnAndOtherMapState(string dungeonId)
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-restart-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            Assert.True(tables.Dungeons.ContainsKey(dungeonId));
            var definition = tables.Dungeons[dungeonId];
            // This fixture exercises lifecycle independently of authored progression locks.
            definition.UnlockConditions.Clear();
            await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Bytes(new CsEnterDungeon { DungeonId = dungeonId }), 1, interest);
            interest.PendingTeleportOnSceneLoad = false;
            var checkpoint = interest.CaptureDiagnosticCheckpoint();
            checkpoint.World.DeadEntities.Add(648);
            checkpoint.World.InactiveSceneEntityStates = new() { ["map01_lv001"] = new() { Dead = [42] } };
            interest.RestoreDiagnosticCheckpoint(interest.Uid, checkpoint, tables);
            var restarted = await CallDungeon(server, server.Dungeons.HandleRestartDungeonAsync, Bytes(new CsRestartDungeon { DungeonId = dungeonId }), 2, interest);
            Assert.Equal(302, restarted[0].Head.MsgId); Assert.Equal(24, restarted[1].Head.MsgId);
            Assert.False(interest.IsEntityDead(648));
            Assert.Contains(42UL, interest.ExportWorldSave().InactiveSceneEntityStates!["map01_lv001"].Dead);
            Assert.Equal(381f, interest.Dungeons.ActiveRun!.ReturnPosition.X);
            Assert.Empty(interest.Dungeons.PassedDungeonIds);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task OverworldAfterRollback_ReplacesStaleRunOnlyOnValidEntry_WithoutOldRecoveryCredit()
    {
        using var server = new GameServer(); var (_, interest) = Prepare(server);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-stale-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var stale = new DungeonRunState { DungeonId = "dung01_exp01", SceneName = "map01_dg010",
                ReturnScene = "map01_lv001", ReturnPosition = new(999, 999, 999), CharTeam = [1], Failed = true };
            interest.Dungeons.ActiveRun = stale;
            var rejected = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Bytes(new CsEnterDungeon { DungeonId = "dung01_exp01", CharTeam = [999] }), 1, interest);
            Assert.DoesNotContain(rejected, f => f.Head.MsgId is 301 or 24);
            Assert.Same(stale, interest.Dungeons.ActiveRun);
            var entered = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Convert.FromBase64String("EgxkdW5nMDFfZXhwMDE="), 2, interest);
            Assert.Equal(301, entered[0].Head.MsgId); Assert.Equal(24, entered[1].Head.MsgId);
            Assert.NotSame(stale, interest.Dungeons.ActiveRun); Assert.False(interest.Dungeons.ActiveRun!.Failed);
            Assert.Equal(381f, interest.Dungeons.ActiveRun.ReturnPosition.X);
            Assert.Equal(5, interest.CharStates[1].Hp); Assert.Empty(interest.Dungeons.PassedDungeonIds);
            interest.PendingTeleportOnSceneLoad = false;
            var nested = await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, Bytes(new CsEnterDungeon { DungeonId = "dung01_exp01" }), 3, interest);
            Assert.DoesNotContain(nested, f => f.Head.MsgId is 301 or 24);
            Assert.Equal(381f, interest.Dungeons.ActiveRun.ReturnPosition.X);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static (TableAssetsLoader, SceneInterestManager) Prepare(GameServer server)
    {
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); ((LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!).LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "rift-test" };
        interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_lv001", 21, new(381, 107, 298), new(0, 45, 0));
        interest.PendingTeleportOnSceneLoad = false; interest.CharStates[1] = (5, 0.25f, false);
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_gpl_e1m4", "mission_gpl_e1m4_q#1"), tables.Missions);
        interest.BindMissionCatalog(tables.Missions);
        return (tables, interest);
    }

    private static byte[] Bytes<T>(T value) { using var m = new MemoryStream(); Serializer.Serialize(m, value); return m.ToArray(); }
    private static T Read<T>(byte[] value) => Serializer.Deserialize<T>(new MemoryStream(value));
    private static Task<List<(CsHead Head, byte[] Body)>> CallDungeon(
        GameServer server, Func<SessionContext, byte[], CsHead, Task> handler, byte[] body, ulong sequence, SceneInterestManager interest) =>
        RunFrames(output => handler(server.CreateContext(output, interest, CancellationToken.None), body, new CsHead { UpSeqId = sequence }));
    private static Task<List<(CsHead Head, byte[] Body)>> Call(GameServer server, string method, byte[] body, ulong sequence, SceneInterestManager interest) =>
        RunFrames(output => (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(server, [output, body, new CsHead { UpSeqId = sequence }, interest, CancellationToken.None])!);
    private static async Task<List<(CsHead Head, byte[] Body)>> RunFrames(Func<MemoryStream, Task> exec)
    {
        using var output = new MemoryStream();
        await exec(output);
        var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
        for (int i = 0; i < bytes.Length;)
        {
            int h = bytes[i], b = bytes[i + 1] | bytes[i + 2] << 8;
            result.Add((Read<CsHead>(bytes[(i + 3)..(i + 3 + h)]), bytes[(i + 3 + h)..(i + 3 + h + b)])); i += 3 + h + b;
        }
        return result;
    }
}
