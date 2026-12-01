using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DungeonDefeatTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData("dung01_exp01", 2)]
    [InlineData("dung01_exp02", 3)]
    [InlineData("dung01_exp03", 4)]
    [InlineData("dung01_exp04", 5)]
    [InlineData("dung01_skill01", 10)]
    [InlineData("dung01_skill04", 13)]
    [InlineData("dung01_challenge03", 16)]
    public void SharedScene_SelectsUniqueExactEnemyTemplateAndLevelSet(string id, int owner)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene(tables.Dungeons[id].SceneId)!;
        var variant = DungeonCombatVariant.Resolve(tables.Dungeons[id], scene, tables)!;
        Assert.NotNull(variant); Assert.Equal(owner, variant.SelectedScript); Assert.Equal(8, variant.ExcludedScripts.Count);
        var interest = new SceneInterestManager(); interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), new(), new());
        interest.Dungeons.ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId };
        interest.ConfigureDungeonVariant(scene, tables);
        var packed = interest.LevelScripts.PackedLevelScripts(scene.SceneId, scene);
        Assert.All(packed.Where(s => variant.ExcludedScripts.Contains(s.ScriptId)), s => Assert.Equal(1, s.State));
        foreach (int excluded in variant.ExcludedScripts)
        {
            Assert.False(interest.LevelScripts.SetClientActive(scene.SceneId, excluded, true, scene));
            Assert.False(interest.LevelScripts.ForceSetState(scene.SceneId, excluded, LevelScriptState.Active, scene));
        }
        var reveal = interest.RevealEntities(scene, scene.Enemies.Select(e => e.LevelLogicId));
        Assert.NotNull(reveal); Assert.All(reveal.Detail!.MonsterList,
            m => Assert.Equal(owner, scene.EnemiesById[m.CommonInfo!.Id].BelongLevelScriptId));
        Assert.All(scene.Enemies.Where(e => e.BelongLevelScriptId != owner), e => Assert.False(interest.IsEntityRevealed(e.LevelLogicId)));
        interest.TransitionToScene("map01_lv001", 21, new(), new());
        interest.ConfigureDungeonVariant(levels.GetScene("map01_lv001"), tables);
        Assert.Null(interest.DungeonVariant); // No cross-map ID policy leakage.
    }

    [Fact]
    public void AmbiguousOrIncompleteEnemyIdentity_DoesNotInventVariant()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene("map01_dg010")!;
        var definition = tables.Dungeons["dung01_exp01"];
        definition.EnemyLevels.Clear();
        Assert.Null(DungeonCombatVariant.Resolve(definition, scene, tables));
        definition.EnemyLevels.AddRange([15, 15]);
        tables.EnemyTemplateIds.Remove("eny_0030_lbmob2_dungeon");
        Assert.Null(DungeonCombatVariant.Resolve(definition, scene, tables));
    }

    [Fact]
    public async Task LastSquadDeath_SendsFailureOnce_ReconnectRestoresFailure_LeaveRecoversOnlyRunTeam()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!; tables.LoadFromAssets();
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!; levels.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "rift-defeat-test" };
        interest.OwnedChars.AddRange(["chr_0004_pelica", "chr_0005_chen"]); interest.TeamChars.AddRange(["chr_0004_pelica", "chr_0005_chen"]);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_lv001", 21, new(381, 107, 298), new()); interest.PendingTeleportOnSceneLoad = false;
        string root = Path.Combine(Path.GetTempPath(), "alicia-defeat-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, interest, new CsEnterDungeon { DungeonId = "dung01_exp01" });
            var arrival = await Call(server, "HandleSceneLoadFinishAsync", interest, new CsSceneLoadFinish { SceneName = "map01_dg010" });
            var spawned = arrival.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList).ToList();
            Assert.InRange(spawned.Count, 1, 15);
            Assert.All(spawned, m => Assert.Equal(2, levels.GetScene("map01_dg010")!.EnemiesById[m.CommonInfo!.Id].BelongLevelScriptId));
            foreach (ulong id in new ulong[] { 1, 3 })
                Assert.DoesNotContain(await Call(server, "HandleKillCharAsync", interest, new CsSceneKillChar { Id = id }, false), f => f.Head.MsgId == 309);
            var defeat = await Call(server, "HandleKillCharAsync", interest, new CsSceneKillChar { Id = 2 }, false);
            Assert.Equal(32, defeat[0].Head.MsgId);
            var status = Read<ScSyncDungeonChallengeStatus>(Assert.Single(defeat, f => f.Head.MsgId == 309).Body);
            Assert.Equal("dung01_exp01", status.DungeonId); Assert.False(status.IsPass); Assert.Equal(0, status.LeaveTs);
            Assert.DoesNotContain(defeat, f => f.Head.MsgId is 24 or 308 or 305);
            Assert.All(interest.CharStates.Where(p => p.Key <= 3), p => Assert.True(p.Value.IsDead));
            Assert.True(PlayerSaveManager.LoadDungeons(interest.Uid).ActiveRun!.Failed);
            Assert.DoesNotContain(await Call(server, "HandleKillCharAsync", interest, new CsSceneKillChar { Id = 2 }, false), f => f.Head.MsgId == 309);
            var reconnect = new SceneInterestManager(); reconnect.RestoreDiagnosticCheckpoint(interest.Uid, interest.CaptureDiagnosticCheckpoint(), tables);
            var recovered = await Call(server, "HandleSceneLoadFinishAsync", reconnect, new CsSceneLoadFinish { SceneName = "map01_dg010" });
            Assert.Contains(recovered, f => f.Head.MsgId == 309);
            Assert.True(Read<ScSelfSceneInfo>(Assert.Single(recovered, f => f.Head.MsgId == 25).Body).Dungeon!.IsCalc);
            Assert.Empty(recovered.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList));
            await CallDungeon(server, server.Dungeons.HandleLeaveDungeonAsync, reconnect, new CsLeaveDungeon { DungeonId = "dung01_exp01" });
            Assert.Equal("map01_lv001", reconnect.CurrentScene); Assert.Null(reconnect.Dungeons.ActiveRun);
            Assert.Empty(reconnect.Dungeons.PassedDungeonIds);
            foreach (ulong id in new ulong[] { 1, 2, 3 })
            { Assert.False(reconnect.CharStates[id].IsDead); Assert.Equal(reconnect.GetCharMaxHp(id, tables) * 0.5, reconnect.CharStates[id].Hp); }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private static Task<List<(CsHead Head, byte[] Body)>> CallDungeon<T>(
        GameServer server, Func<SessionContext, byte[], CsHead, Task> handler, SceneInterestManager interest, T request)
    {
        using var body = new MemoryStream(); Serializer.Serialize(body, request);
        return ReadOutput(output => handler(server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 90 }));
    }
    private static Task<List<(CsHead Head, byte[] Body)>> Call<T>(GameServer server, string method, SceneInterestManager interest, T request, bool head = true)
    {
        using var body = new MemoryStream(); Serializer.Serialize(body, request);
        return ReadOutput(output =>
        {
            object[] args = head ? [output, body.ToArray(), new CsHead { UpSeqId = 90 }, interest, CancellationToken.None]
                : [output, body.ToArray(), interest, CancellationToken.None];
            return (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(server, args)!;
        });
    }
    private static async Task<List<(CsHead Head, byte[] Body)>> ReadOutput(Func<MemoryStream, Task> exec)
    {
        using var output = new MemoryStream();
        await exec(output);
        var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
        for (int i = 0; i < bytes.Length;)
        { int h = bytes[i], b = bytes[i + 1] | bytes[i + 2] << 8; result.Add((Read<CsHead>(bytes[(i + 3)..(i + 3 + h)]), bytes[(i + 3 + h)..(i + 3 + h + b)])); i += 3 + h + b; }
        return result;
    }
}
