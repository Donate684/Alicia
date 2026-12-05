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

    [Theory]
    [InlineData("map01_dg009", 10, "charbreak", 10000, 20000, 30000, 40000)]
    [InlineData("map01_dg009", 10, "gold", 50000, 60000, 70000, 80000)]
    [InlineData("map01_dg009", 10, "challenge", 100000, 110000)]
    [InlineData("map01_dg010", 8, "exp", 2, 3, 4, 5)]
    [InlineData("map01_dg010", 8, "skill", 10, 11, 12, 13)]
    [InlineData("map01_dg011", 7, "wpbreak", 9, 10, 11, 12)]
    [InlineData("map01_dg011", 7, "wpexp", 4, 6, 7, 8)]
    public void CombatFamilies_SelectExpectedOwners(string sceneId, int excluded, string family, params int[] owners)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene(sceneId)!;
        for (int i = 0; i < owners.Length; i++)
        {
            var definition = tables.Dungeons[$"dung01_{family}{i + 1:D2}"];
            var variant = Assert.IsType<DungeonCombatVariant>(DungeonCombatVariant.Resolve(definition, scene, tables));
            Assert.Equal(owners[i], variant.SelectedScript);
            Assert.Equal(excluded, variant.ExcludedScripts.Count);
        }
        if (sceneId == "map01_dg009")
            Assert.Equal(90000, DungeonCombatVariant.Resolve(tables.Dungeons["dung01_embedding"], scene, tables)!.SelectedScript);
    }

    [Fact]
    public void WeaponVariant_RejectsChangedPreviewOrDuplicateOwner()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_dg011")!;
        var definition = tables.Dungeons["dung01_wpbreak01"];
        int level = definition.EnemyLevels[0];
        definition.EnemyLevels[0] = level + 1;
        Assert.Null(DungeonCombatVariant.Resolve(definition, scene, tables));
        definition.EnemyLevels[0] = level;
        var duplicate = scene.Enemies.Where(e => e.BelongLevelScriptId == 9).Select(e => new LvEnemy
        {
            BelongLevelScriptId = 999, EntityDataIdKey = e.EntityDataIdKey, Level = e.Level
        }).ToList();
        scene.Enemies.AddRange(duplicate);
        Assert.Null(DungeonCombatVariant.Resolve(definition, scene, tables));
    }

    [Theory]
    [InlineData(9, 94)]
    [InlineData(10, 91)]
    [InlineData(11, 91)]
    [InlineData(12, 91)]
    public void WeaponAscension_LeavesCombatBuffsToNativeGraph(int scriptId, int buffNode)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_dg011")!;
        var script = scene.ScriptsById[scriptId];
        var runtime = new ScriptRuntimeState();

        var active = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptActive", sceneName: scene.SceneId);
        Assert.Collection(active.Trace.Where(t => t.Status == "client-combat"),
            t => Assert.Equal(123, t.NodeId), t => Assert.Equal(124, t.NodeId));
        Assert.NotEmpty(active.ShowEntityIds);
        Assert.DoesNotContain(active.Trace, t => t.Status is "unsupported-continued" or "blocked" or "error");

        var heal = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnCustomEvent",
            eventName: "BuffOn", sceneName: scene.SceneId);
        Assert.Equal(new[] { buffNode, buffNode + 2, buffNode + 1 },
            heal.Trace.Where(t => t.Status == "client-combat").Select(t => t.NodeId));
        Assert.DoesNotContain(heal.Trace, t => t.Status is "unsupported-continued" or "blocked" or "error");

        var finalWave = runtime.EntityLists["Group04"].Concat(runtime.EntityLists["Group04++"])
            .Concat(runtime.EntityLists["Group04+"]).ToArray();
        ScriptExecutionOutput Kill(ulong id) => LevelScriptGraphExecutor.ExecuteTrigger(script, runtime,
            "OnEntityDie", entityId: id, isMonster: true, sceneName: scene.SceneId);
        foreach (ulong id in finalWave.SkipLast(1))
            Assert.DoesNotContain(scriptId, Kill(id).UpdatedScriptProperties.Keys);

        var final = Kill(finalWave[^1]);
        Assert.True(LevelScriptManager.IsBoolTrue(final.UpdatedScriptProperties[scriptId]["isLevelClear"]));
        Assert.Contains(final.Trace, t => t.NodeId == 41 && t.Status == "client-combat");
        Assert.Contains(final.Trace, t => t.NodeId == 42 && t.Status == "client-combat");
        Assert.Contains(final.Trace, t => t.NodeId == 43 && t.Status == "client-combat");
        Assert.DoesNotContain(final.Trace, t => t.Status is "unsupported-continued" or "blocked" or "error");
    }

    [Fact]
    public async Task WeaponAscension_AuthoredDeathsRevealReinforcements()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var definition = tables.Dungeons["dung01_wpbreak01"];
        var interest = new SceneInterestManager { Uid = "rift-weapon-waves" };
        interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_lv001", 21, new(), new());
        interest.PendingTeleportOnSceneLoad = false;
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-wave-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            await CallDungeon(server, server.Dungeons.HandleEnterDungeonAsync, interest, new CsEnterDungeon { DungeonId = definition.DungeonId });
            await Call(server, "HandleSceneLoadFinishAsync", interest, new CsSceneLoadFinish { SceneName = definition.SceneId });
            Assert.False(interest.IsEntityRevealed(656));
            var early = await Call(server, "HandleKillMonsterAsync", interest, new CsSceneKillMonster { Id = 656 }, false);
            Assert.Empty(early);
            Assert.False(interest.IsEntityDead(656));
            await Call(server, "HandleSetLevelScriptActiveAsync", interest,
                new CsSceneSetLevelScriptActive { SceneName = definition.SceneId, ScriptId = 9, IsActive = true }, false);
            Assert.True(interest.IsEntityVisible(525));
            Assert.True(interest.IsEntityVisible(526));
            await Call(server, "HandleKillMonsterAsync", interest, new CsSceneKillMonster { Id = 525 }, false);
            Assert.False(interest.IsEntityRevealed(656));
            var wave = await Call(server, "HandleKillMonsterAsync", interest, new CsSceneKillMonster { Id = 526 }, false);
            var actors = wave.Where(f => f.Head.MsgId == 21)
                .SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList).Select(m => m.CommonInfo!.Id);
            Assert.Contains(656UL, actors);
            Assert.Contains(657UL, actors);
            Assert.DoesNotContain(wave, f => f.Head.MsgId is 305 or 309);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(4, 426UL)]
    [InlineData(6, 472UL)]
    [InlineData(7, 491UL)]
    [InlineData(8, 518UL)]
    public void WeaponExperience_AuthoredFinalKillKeepsServerExitAndClientProtection(int scriptId, ulong finalEnemy)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_dg011")!;
        var script = scene.ScriptsById[scriptId];

        var final = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnEntityDie",
            entityId: finalEnemy, isMonster: true, sceneName: scene.SceneId);

        Assert.Collection(final.Trace.Where(t => t.Status == "client-combat"),
            t => Assert.Equal(3, t.NodeId), t => Assert.Equal(4, t.NodeId), t => Assert.Equal(5, t.NodeId));
        Assert.False(LevelScriptManager.IsBoolTrue(final.UpdatedInteractiveProperties[615]["is_enabled"]));
        Assert.DoesNotContain(final.Trace, t => t.Status is "unsupported-continued" or "blocked" or "error");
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
