using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class NestedScriptRequirementTests
{
    private const string Map = "map01_lv005";
    private const string Mission = "mission_mai_e2m2";
    private const string Quest = "mission_mai_e2m2_q#7";
    private static readonly ulong[] Enemies = [30038, 30041, 30042, 30169];

    [Fact]
    public void OriginalFourEnemyObjective_RequiresItsNestedOwnerOnce_OnlyInItsSceneAndStage()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, Quest), tables.Missions);
        var scene = levels.GetScene(Map)!;
        Assert.All(Enemies, id => Assert.Equal(30003, scene.EnemiesById[id].BelongLevelScriptId));
        Assert.Equal([30003], missions.GetRequiredActiveScriptIds(tables.Missions, Map));
        Assert.Empty(missions.GetRequiredActiveScriptIds(tables.Missions, "map01_lv003"));
        missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, "mission_mai_e2m2_q#6"), tables.Missions);
        Assert.DoesNotContain(30003, missions.GetRequiredActiveScriptIds(tables.Missions, Map));
        var completed = StoryNpcTrackingTests.At(Mission, Quest);
        completed.Quests[0].QuestState = 3;
        missions.LoadFromSave(completed, tables.Missions);
        Assert.DoesNotContain(30003, missions.GetRequiredActiveScriptIds(tables.Missions, Map));
    }

    [Fact]
    public void NestedRequirements_VisitAllDepths_Deduplicate_AndRetainEachLeafScene()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var quest = tables.Missions.Get(Mission)!.Quests.Single(q => q.QuestId == Quest);
        quest.Objectives.Clear();
        quest.Objectives.Add(new() { Condition = new() { Type = "CombineCondition", SubConditions = [
            new() { Type = "CheckLevelScriptPropertyBool", SceneId = Map, ScriptId = 11 },
            new() { Type = "CombineCondition", SubConditions = [
                new() { Type = "CheckLevelScriptPropertyBool", SceneId = Map, ScriptId = 11 },
                new() { Type = "CombineCondition", SubConditions = [
                    new() { Type = "CheckLevelScriptPropertyBool", SceneId = Map, ScriptId = 12 },
                    new() { Type = "CheckLevelScriptPropertyBool", SceneId = "other", ScriptId = 13 } ] } ] } ] } });
        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, Quest), tables.Missions);
        Assert.Equal([11, 12], missions.GetRequiredActiveScriptIds(tables.Missions, Map));
        Assert.Equal([13], missions.GetRequiredActiveScriptIds(tables.Missions, "other"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RealSceneLoadOrQuestTransition_StartsOwnerWithoutCompletingKills_ThenAcceptsFourRealPropertyReports(bool transition)
    {
        using var c = new Context();
        c.Player.Missions.LoadFromSave(StoryNpcTrackingTests.At(Mission,
            transition ? "mission_mai_e2m2_q#6" : Quest), c.Tables.Missions);
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = Map, PosX = transition ? 0 : 572.60065f,
                PosY = transition ? 0 : 96.90751f, PosZ = transition ? 0 : 526.7557f },
            new(), c.Player.Missions.ExportSave(), new(), c.Tables);
        var frames = await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        if (transition)
        {
            var previous = c.Tables.Missions.Get(Mission)!.Quests.Single(q => q.QuestId == "mission_mai_e2m2_q#6");
            frames = await c.Dispatch(CmdId.CsUpdateQuestObjective, new CsUpdateQuestObjective {
                QuestId = previous.QuestId, ObjectiveValueOps = [new() { ConditionId = previous.Objectives.Single().Condition!.ConditionId, Value = 1 }] });
            Assert.Contains(frames, f => f.Head.MsgId == 37 && Read<ScSceneLevelScriptStateNotify>(f.Body) is { ScriptId: 30003, State: 3 });
        }
        else
        {
            var self = Read<ScSelfSceneInfo>(Assert.Single(frames, f => f.Head.MsgId == 25).Body);
            Assert.Contains(self.LevelScripts, s => s.ScriptId == 30003 && s.State == 3);
            var entered = frames.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.MonsterList);
            Assert.All(Enemies, id => Assert.Contains(entered, e => e.CommonInfo!.Id == id));
        }
        Assert.Equal(LevelScriptState.Active, c.Player.LevelScripts.GetScriptState(Map, 30003));
        Assert.True(c.Player.Missions.IsQuestProcessing(Quest));
        Assert.All(Enemies, id => {
            Assert.False(c.Player.IsEntityDead(id));
            Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map, 30003, id + "Dead")!));
        });
        // Reload the exact saved runtime: owner activation must not grant kills.
        var restored = new LevelScriptManager();
        restored.LoadFromSave(c.Player.LevelScripts.ExportSave());
        Assert.Contains(restored.PackedLevelScripts(Map, c.Levels.GetScene(Map)), s => s.ScriptId == 30003 && s.State == 3);
        for (int i = 0; i < Enemies.Length; i++)
        {
            await c.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty, new CsSceneUpdateLevelScriptProperty {
                SceneName = Map, ScriptId = 30003, Properties = new() {
                    [Enemies[i] + "Dead"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } } });
            Assert.Equal(i < Enemies.Length - 1, c.Player.Missions.IsQuestProcessing(Quest));
        }
        Assert.True(c.Player.Missions.IsQuestCompletedOrPassed(Quest, c.Tables.Missions));
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m2_q#7_4"));
        Assert.False(c.Player.TryGetInteractiveBool(30202, "is_on", out bool opened) && opened);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46 or 32);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-nested-script-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "nested-script-test" };

        public Context()
        {
            Directory.CreateDirectory(_root);
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }

        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "nested-test", Player, CancellationToken.None])!;
            byte[] bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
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
