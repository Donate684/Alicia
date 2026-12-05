using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class AscensionRiftGraphTests
{
    private const string Scene = "map01_dg009";

    [Fact]
    public void OriginalStaticWaveGraphs_WaitForNativeCreationAcrossAllEightRanks()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene(Scene)!;
        foreach (int scriptId in Enumerable.Range(1, 8).Select(rank => rank * 10000))
        {
            var runtime = new ScriptRuntimeState();
            LevelScriptGraphExecutor.InitializeBlackboard(scene.ScriptsById[scriptId], runtime);
            runtime.Blackboard["waveCount"] = Int(2);
            var result = LevelScriptGraphExecutor.ExecuteTrigger(scene.ScriptsById[scriptId], runtime, "OnCustomEvent",
                eventName: "SpawnWait", sceneName: Scene);
            Assert.Contains(result.Trace, t => t.NodeType == "WaitForOneFrame" && t.Status == "deferred");
            Assert.DoesNotContain(result.Trace, t => t.NodeType == "RaiseScriptEvent" ||
                t.Status is "blocked" or "error" or "unsupported-continued");
            Assert.Empty(result.ShowEntityIds);
            Assert.Empty(result.ScheduledContinuations);
            Assert.Equal(2, Assert.Single(runtime.Blackboard["waveCount"].ValueIntList));
        }
    }

    [Theory]
    [InlineData(2, 2, false)]
    [InlineData(2, 1, false)]
    [InlineData(5, 1, true)]
    public void OriginalDeathGraph_LeavesHealingAndProtectionNative_AndDefersNextWave(int wave, int remaining, bool finished)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(Scene)!.ScriptsById[10000];
        var runtime = new ScriptRuntimeState();
        LevelScriptGraphExecutor.InitializeBlackboard(script, runtime);
        runtime.Blackboard["waveCount"] = Int(wave);
        runtime.Blackboard["waveLength"] = Int(remaining);

        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnAnyEntityDie",
            entityId: 10027, isMonster: true, sceneName: Scene);

        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Equal(finished ? 6 : 3, result.Trace.Count(t => t.Status == "client-combat"));
        foreach (int node in new[] { 33, 34, 35 })
            Assert.Contains(result.Trace, t => t.NodeId == node && t.Status == "client-combat");
        Assert.Equal(remaining - 1, Assert.Single(runtime.Blackboard["waveLength"].ValueIntList));
        Assert.Equal(wave, Assert.Single(runtime.Blackboard["waveCount"].ValueIntList));
        Assert.Equal(finished, result.UpdatedScriptProperties.ContainsKey(10000));
        if (finished)
        {
            Assert.True(Assert.Single(result.UpdatedScriptProperties[10000]["isMissionComplete"].ValueBoolList));
            Assert.Contains(61UL, result.ShowEntityIds);
            foreach (int node in new[] { 42, 43, 44 })
                Assert.Contains(result.Trace, t => t.NodeId == node && t.Status == "client-combat");
        }
        else Assert.Empty(result.ShowEntityIds);
        Assert.Empty(result.ScheduledContinuations); // Native frame and buff lifetime are not server timers.
        if (remaining == 1)
        {
            Assert.Contains(result.Trace, t => t.NodeId == 111 && t.Status == "deferred");
            Assert.DoesNotContain(result.Trace, t => t.NodeId == 112);
        }
    }

    [Fact]
    public void OriginalMonsterFilter_DoesNotHealOrAdvanceWavesOnCharacterDeath()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(Scene)!.ScriptsById[10000];
        var runtime = new ScriptRuntimeState();
        LevelScriptGraphExecutor.InitializeBlackboard(script, runtime);
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnAnyEntityDie",
            entityId: 1, isMonster: false, isCharacterDeath: true, sceneName: Scene);
        Assert.Empty(result.Trace);
        Assert.Empty(result.ShowEntityIds);
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.Equal(1, Assert.Single(runtime.Blackboard["waveCount"].ValueIntList));
    }

    private static DynamicParameter Int(int value) => new() { ValueType = 3, RealType = 3, ValueIntList = [value] };
}
