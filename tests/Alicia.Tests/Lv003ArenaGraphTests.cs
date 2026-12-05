using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class Lv003ArenaGraphTests
{
    [Theory]
    [InlineData(30024UL, false, false)]
    [InlineData(1557UL, true, true)]
    [InlineData(1UL, false, true)]
    public void OriginalDeathBranches_KeepBossAndSquadDefeatGates(ulong entity, bool monster, bool opens)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv003")!.ScriptsById[10];
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnAnyEntityDie",
            entityId: entity, isMonster: monster, isCharacterDeath: entity == 1,
            stateContext: new() { SquadAllDead = () => entity == 1 }, sceneName: "map01_lv003");

        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error");
        Assert.Equal(opens ? 2 : 0, result.UpdatedInteractiveProperties.Count);
        if (opens)
            foreach (ulong barrier in new ulong[] { 1560, 1561 })
                Assert.False(Assert.Single(result.UpdatedInteractiveProperties[barrier]["is_enabled"].ValueBoolList));
        else
            Assert.Contains(result.Trace, t => t.NodeId == 22 && t.Status == "empty-branch");
        Assert.Empty(result.ShowEntityIds);
        Assert.Empty(result.UpdatedScriptProperties);
    }

    [Theory]
    [InlineData(false, false, 7)]
    [InlineData(true, false, 7)]
    [InlineData(true, true, -1)]
    public void OriginalStart_LeavesShowCallbackToClient_AndHonorsCompletedFight(bool timeline, bool fight, int waitNode)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv003")!.ScriptsById[10];
        var runtime = new ScriptRuntimeState();
        runtime.Properties["timelineComplete"] = Bool(timeline);
        runtime.Properties["fightComplete"] = Bool(fight);
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart",
            playerPosition: new(485.32f, 118.7875f, 295.29f), sceneName: "map01_lv003",
            stateContext: new() { QuestState = id => id == (timeline ? "mission_mai_e2m1_q#16" : "mission_mai_e2m1_q#15") ? 2 : 0 });

        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Empty(result.ShowEntityIds);
        Assert.Empty(result.ScheduledContinuations);
        Assert.Empty(result.UpdatedScriptProperties);
        if (waitNode >= 0)
        {
            Assert.Contains(result.Trace, t => t.NodeId == waitNode && t.Status == "deferred");
            Assert.DoesNotContain(result.Trace, t => t.NodeId is 8 or 12 or 13 or 14);
            foreach (ulong barrier in new ulong[] { 1560, 1561 })
                Assert.True(Assert.Single(result.UpdatedInteractiveProperties[barrier]["is_enabled"].ValueBoolList));
        }
        else Assert.Empty(result.UpdatedInteractiveProperties);
    }

    [Fact]
    public void OriginalPostCutsceneShow_WaitsBeforeTeleport_AndEndStillClearsBarriers()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv003")!.ScriptsById[10];
        var graph = System.Text.Json.Nodes.JsonNode.Parse(script.EmbeddedActionMap!)!;
        // Enter exactly at the original continuation of PlayCutsceneAction.
        graph["dataMap"]!["headerList"]![0]!["_nextID"] = 13;
        script.EmbeddedActionMap = graph.ToJsonString();
        var shown = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart",
            playerPosition: new(485.32f, 118.7875f, 295.29f), sceneName: "map01_lv003");
        Assert.Contains(shown.Trace, t => t.NodeId == 13 && t.Status == "deferred");
        Assert.DoesNotContain(shown.Trace, t => t.NodeId is 14 or 15 or 16);
        Assert.Empty(shown.ShowEntityIds);
        Assert.Empty(shown.UpdatedScriptProperties);
        Assert.DoesNotContain(shown.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");

        var ended = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptEnd", sceneName: "map01_lv003");
        Assert.Contains(ended.Trace, t => t.NodeId == 49 && t.Status == "client-combat");
        Assert.Equal(2, ended.UpdatedInteractiveProperties.Count);
        Assert.All(ended.UpdatedInteractiveProperties.Values,
            properties => Assert.False(Assert.Single(properties["is_enabled"].ValueBoolList)));
        Assert.DoesNotContain(ended.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
    }

    [Theory]
    [InlineData(0, false, false)]
    [InlineData(0, true, false)]
    [InlineData(73, false, true)]
    public void IfElse_OnlyAnAbsentZeroPortIsEmpty(int branch, bool actualZero, bool blocked)
    {
        var zero = actualZero ? ",{\"$type\":\"SetBool\",\"_ID\":0,\"_key\":{\"path\":\"visited\"},\"_value\":{\"constValue\":true},\"_nextID\":-1}" : "";
        var script = new Alicia.Server.Data.LvLevelScript { ScriptId = 1, EmbeddedActionMap = $$$"""
            {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":10,"_nextID":1}],
            "actionList":[{"$type":"IfElseAction","_ID":1,"_condition":{"constValue":false},"_onFalseID":{{{branch}}},"_nextID":-1}{{{zero}}}]}}
            """ };
        var runtime = new ScriptRuntimeState();
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart");
        Assert.Equal(blocked, result.Trace.Any(t => t.Status == "blocked"));
        Assert.Equal(actualZero, runtime.Blackboard.ContainsKey("visited"));
    }

    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
}
