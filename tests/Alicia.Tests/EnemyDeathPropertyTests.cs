using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class EnemyDeathPropertyTests
{
    private const string Map = "map01_lv005";
    private const string Quest = "mission_mai_e2m2_q#7";
    private static readonly ulong[] Enemies = [30038, 30041, 30042, 30169];

    [Fact]
    public async Task RealKillPackets_CountEachDeathOnce_ReloadTwoOfFour_ThenWaitForActualGateSwitch()
    {
        using var c = new Context();
        for (int i = 0; i < 2; i++)
        {
            var frames = await c.Kill(Enemies[i]);
            AssertProgress(c, i + 1);
            var property = Read<ScSceneUpdateLevelScriptProperty>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSceneUpdateLevelScriptProperty).Body);
            Assert.False(property.ClientOperate);
            Assert.True(property.Properties[Enemies[i] + "Dead"].ValueBoolList.Single());
            Assert.Equal(i + 1, Read<ScQuestObjectivesUpdate>(Assert.Single(frames, f => f.Head.MsgId == 116).Body)
                .QuestObjectives.Single().Values["1874c736"]);
        }
        var repeated = await c.Kill(Enemies[0]);
        AssertProgress(c, 2);
        Assert.DoesNotContain(repeated, f => f.Head.MsgId is 49 or 116 or 111);
        var before = c.Player.ExportWorldSave();
        c.Reload();
        var load = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        AssertProgress(c, 2);
        var after = c.Player.ExportWorldSave();
        Assert.Equal(before.DeadEntities, after.DeadEntities);
        Assert.Equal((before.SceneName, before.PosX, before.PosY, before.PosZ), (after.SceneName, after.PosX, after.PosY, after.PosZ));
        var spawned = load.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList).ToList();
        Assert.DoesNotContain(spawned, e => e.CommonInfo!.Id is 30038 or 30041);
        await c.Kill(Enemies[2]); AssertProgress(c, 3);
        await c.Kill(Enemies[3]);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m2_q#7_4"));
        Assert.False(c.Player.TryGetInteractiveBool(30202, "is_on", out bool opened) && opened);
        Assert.All(Enemies, id => Assert.True(c.Player.IsEntityDead(id)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExistingActiveOwnerWithTwoPersistedDeaths_RecoversFlagsAndTwoOfFourOnLoad_WithoutRespawning(bool propertiesAlreadySaved)
    {
        using var c = new Context();
        c.Player.MarkEntityKilled(30038); c.Player.MarkEntityKilled(30041);
        if (propertiesAlreadySaved)
            foreach (var id in Enemies.Take(2)) c.Player.LevelScripts.SetBoolProperty(Map, 30003, id + "Dead", true, c.Levels.GetScene(Map));
        PlayerSaveManager.SaveWorld(c.Player.Uid, c.Player.ExportWorldSave());
        PlayerSaveManager.SaveLevelScripts(c.Player.Uid, c.Player.LevelScripts.ExportSave());
        PlayerSaveManager.SaveMissions(c.Player.Uid, c.Player.Missions.ExportSave());
        c.Reload();
        Assert.Equal(0, c.Player.Missions.ActiveQuests[Quest].Objectives["1874c736"].Values["1874c736"]); // Generic loading itself is faithful.
        var frames = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        AssertProgress(c, 2);
        Assert.True(PlayerSaveManager.LoadLevelScripts(c.Player.Uid).PropertiesByScene[Map][30003]["30038Dead"].ValueBoolList.Single());
        Assert.True(PlayerSaveManager.LoadLevelScripts(c.Player.Uid).PropertiesByScene[Map][30003]["30041Dead"].ValueBoolList.Single());
        Assert.All(frames.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList),
            e => Assert.DoesNotContain(e.CommonInfo!.Id, Enemies.Take(2)));
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46 or 50);
        await c.Sync(); AssertProgress(c, 2);
    }

    [Theory]
    [InlineData("living")]
    [InlineData("hidden")]
    [InlineData("wrong-quest")]
    [InlineData("disabled")]
    [InlineData("authored-graph")]
    [InlineData("wrong-owner")]
    [InlineData("wrong-type")]
    [InlineData("wrong-property")]
    [InlineData("wrong-scene-predicate")]
    [InlineData("loading")]
    [InlineData("respawnable")]
    [InlineData("malformed-graph")]
    [InlineData("save-failure")]
    public async Task UnknownOrIneligibleBindingOrFailedSave_DoesNotInventPropertiesOrProgress(string variant)
    {
        using var c = new Context();
        var scene = c.Levels.GetScene(Map)!;
        if (variant is not ("living" or "hidden")) c.Player.MarkEntityKilled(30038);
        if (variant == "hidden") c.Player.HideEntities([30038]);
        if (variant == "wrong-quest") c.Player.Missions.LoadFromSave(
            StoryNpcTrackingTests.At("mission_mai_e2m2", "mission_mai_e2m2_q#6"), c.Tables.Missions);
        if (variant == "disabled") c.Player.LevelScripts.DeactivateScripts(Map, [30003]);
        if (variant == "authored-graph") scene.ScriptsById[30003].EmbeddedActionMap = """
            {"paramBlackboard":{"value":[]},"dataMap":{"headerList":[{"$type":"OnAnyEntityDie","_ID":0,"_nextID":-1}],"actionList":[],"getterList":[]}}
            """;
        if (variant == "wrong-owner") scene.EnemiesById[30038].BelongLevelScriptId = 0;
        if (variant == "wrong-type") scene.ScriptsById[30003].Properties[0].Value!.Type = 3;
        if (variant == "wrong-property") scene.ScriptsById[30003].Properties[0].Key = "unrelatedFlag";
        if (variant == "wrong-scene-predicate") c.Tables.Missions.Get("mission_mai_e2m2")!.Quests.Single(q => q.QuestId == Quest)
            .Objectives.Single().Condition!.SubConditions[0].SceneId = "map01_lv003";
        if (variant == "loading") c.Player.PendingTeleportOnSceneLoad = true;
        if (variant == "respawnable") scene.EnemiesById[30038].Respawnable = true;
        if (variant == "malformed-graph") scene.ScriptsById[30003].EmbeddedActionMap = "[]";
        string archive = Path.Combine(c.Root, c.Player.Uid, Alicia.Core.Server.SaveArchive.FileName);
        // Allow the writer to read the old snapshot and fail when it tries to replace it.
        using var blocker = variant == "save-failure"
            ? File.Open(archive, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
        string properties = JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave());
        string missions = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames = await c.SyncDeathProperties();
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map, 30003, "30038Dead")!));
        Assert.Equal(properties, JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave()));
        Assert.Equal(missions, JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 49 or 116 or 111);
    }

    private static void AssertProgress(Context c, int count)
    {
        var objective = c.Player.Missions.ActiveQuests[Quest].Objectives["1874c736"];
        Assert.Equal(count, objective.Values["1874c736"]);
        Assert.True(c.Player.Missions.IsQuestProcessing(Quest));
        Assert.Equal(count, Enemies.Count(id => LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map, 30003, id + "Dead")!)));
    }
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly IDisposable _isolation;
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-enemy-properties-" + Guid.NewGuid().ToString("N"));
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "enemy-properties-test" };
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
            Player.LoadSaves(Player.Uid, new() { SceneName = Map, PosX = 572.6f, PosY = 96.9f, PosZ = 526.75f },
                new(), StoryNpcTrackingTests.At("mission_mai_e2m2", Quest), new(), Tables);
            Player.InitializeScene(Levels.GetScene(Map), Map, Tables.GetSceneId(Map), Player.Position, new(), false);
            Player.LevelScripts.ForceSetState(Map, 30003, LevelScriptState.Active, Levels.GetScene(Map));
            PlayerSaveManager.SaveWorld(Player.Uid, Player.ExportWorldSave());
        }
        public void Reload() => Player.LoadSaves(Player.Uid, PlayerSaveManager.LoadWorld(Player.Uid, out _), new(),
            PlayerSaveManager.LoadMissions(Player.Uid), PlayerSaveManager.LoadLevelScripts(Player.Uid), Tables);
        public Task<List<(CsHead Head, byte[] Body)>> Kill(ulong id) => Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = id });
        public Task<List<(CsHead Head, byte[] Body)>> Sync() => Run(s =>
            _server.QuestSync.SyncActiveQuestRequirementsAsync(_server.CreateContext(s, Player, CancellationToken.None), Map));
        public Task<List<(CsHead Head, byte[] Body)>> SyncDeathProperties() => Run(s =>
            new EnemyDeathPropertyService(_server).SyncAsync(_server.CreateContext(s, Player, CancellationToken.None)));
        public Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            return Run(s => (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [s, (int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "enemy-properties", Player, CancellationToken.None])!);
        }
        private static async Task<List<(CsHead Head, byte[] Body)>> Run(Func<Stream, Task> action)
        {
            using var stream = new MemoryStream(); await action(stream);
            byte[] bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(Root, true); }
    }
}
