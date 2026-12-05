using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class SkillRiftGraphTests
{
    private const string Scene = "map01_dg010";
    private static readonly int[] ContextNodes = [2, 3];
    private static readonly string[] FirstGroupNames = ["Group01", "Group02", "Group03", "Group04"];
    private static readonly string[] FinalGroupNames = ["Group04", "Group04+", "Group04++", "Group04+++"];

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    public void OriginalSkillRanks_KeepEnemyBuffsAndFinalProtectionOnClient(int scriptId)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(Scene)!.ScriptsById[scriptId];
        var runtime = new ScriptRuntimeState();
        var start = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart", sceneName: Scene);
        Assert.Equal(ContextNodes, start.Trace.Where(t => t.Status == "client-combat").Select(t => t.NodeId));
        var firstGroups = FirstGroupNames
            .SelectMany(key => runtime.EntityLists[key]).ToHashSet();
        Assert.True(firstGroups.SetEquals(start.ShowEntityIds));
        Clean(start);

        var nativeSpawn = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnAnyEntityStart",
            entityId: runtime.EntityLists["Group01"][0], isMonster: true, sceneName: Scene);
        int firstBuff = scriptId == 10 ? 22 : 10;
        Assert.Equal(new[] { firstBuff, firstBuff + 1 }, nativeSpawn.Trace.Where(t => t.Status == "client-combat").Select(t => t.NodeId));
        Clean(nativeSpawn);

        var finalGroup = FinalGroupNames
            .Where(runtime.EntityLists.ContainsKey).SelectMany(key => runtime.EntityLists[key]).ToArray();
        ScriptExecutionOutput Kill(ulong id) => LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnEntityDie",
            entityId: id, isMonster: true, sceneName: Scene);
        foreach (ulong id in finalGroup.SkipLast(1))
        {
            var early = Kill(id);
            Assert.False(early.UpdatedInteractiveProperties.ContainsKey(730));
            Clean(early);
        }
        var finish = Kill(finalGroup[^1]);
        Assert.True(Assert.Single(finish.UpdatedInteractiveProperties[730]["is_opened"].ValueBoolList));
        int protection = scriptId == 10 ? 18 : 33;
        Assert.Equal(new[] { protection, protection + 1, protection + 2 },
            finish.Trace.Where(t => t.Status == "client-combat").Select(t => t.NodeId));
        Assert.Empty(finish.ScheduledContinuations); // The three-second buff lifetime belongs to the native graph.
        Clean(finish);
    }

    [Fact]
    public void OriginalCameraIntro_KeepsEveryDelayAndGate_WithoutFinishingNativeCamera()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(Scene)!.ScriptsById[15];
        var runtime = new ScriptRuntimeState();
        runtime.Properties["PlayCamera"] = Bool(true);
        const long t0 = 1_700_000_000_000;
        var start = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart",
            playerPosition: new(0, 16.2f, -254.8f), sceneName: Scene, utcNowMs: t0);
        Clean(start);
        Assert.Empty(start.UpdatedInteractiveProperties);
        Assert.Empty(start.UpdatedScriptProperties);
        Assert.Empty(start.HideEntityIds);
        Assert.Equal(t0 + 4000, Assert.Single(start.ScheduledContinuations).DueUtcMs);

        var pending = new LevelScriptScheduler();
        pending.EnqueueRange(start.ScheduledContinuations);
        Assert.False(pending.HasDue(Scene, t0 + 3999));
        var gates = new List<(ulong Id, long Ms, bool Open)>();
        var cameras = new List<(int Node, long Ms)>();
        var hidden = new List<(ulong Id, long Ms)>();
        bool nativeCompletion = false;
        int steps = 0;
        while (pending.Count > 0 && steps++ < 20)
        {
            long now = pending.Snapshot.Min(p => p.DueUtcMs);
            foreach (var continuation in pending.TakeDue(Scene, now))
            {
                var result = LevelScriptGraphExecutor.ResumeContinuation(script, runtime, continuation, utcNowMs: now);
                Clean(result);
                Assert.DoesNotContain(result.Trace, t => t.Status == "approximate");
                Assert.Empty(result.UpdatedScriptProperties);
                foreach (var (id, properties) in result.UpdatedInteractiveProperties)
                    gates.Add((id, now - t0, Assert.Single(properties["is_opened"].ValueBoolList)));
                cameras.AddRange(result.Trace.Where(t => t.Status == "client-presentation" &&
                    t.NodeType is "BlendIntoCameraNoReturn" or "BlendOutFromCamera").Select(t => (t.NodeId, now - t0)));
                hidden.AddRange(result.HideEntityIds.Select(id => (id, now - t0)));
                nativeCompletion |= result.Trace.Any(t => t.NodeId == 27 && t.Status == "deferred");
                pending.EnqueueRange(result.ScheduledContinuations);
            }
        }
        Assert.Empty(pending.Snapshot);
        Assert.Equal(new (ulong, long, bool)[] { (619,4200,true), (730,4700,false), (626,4700,false),
            (625,5200,false), (624,5200,false), (623,5700,false), (622,5700,false),
            (621,6200,false), (620,6200,false) }, gates);
        Assert.Equal(new (int,long)[] { (6,4200), (29,5200), (23,7200) }, cameras);
        Assert.Equal(new (ulong,long)[] { (687,4200) }, hidden);
        Assert.True(nativeCompletion);
        Assert.True(Assert.Single(runtime.Properties["PlayCamera"].ValueBoolList));

        runtime.Properties["PlayCamera"] = Bool(false);
        var repeat = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart",
            playerPosition: new(0,16.2f,-254.8f), sceneName: Scene, utcNowMs: t0 + 10_000);
        Assert.Empty(repeat.ScheduledContinuations);
        Assert.Empty(repeat.UpdatedInteractiveProperties);
        Clean(repeat);
    }

    private static void Clean(ScriptExecutionOutput result) =>
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
}
