using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class ScriptGraphAuditTests
{
    [Fact]
    public void Audit_FindsUnknownNodesAndStructuralProblems_WithoutExecutingAnything()
    {
        var result = ScriptGraphAudit.AnalyzeGraph("source.json", "test", 42, """
        {"dataMap":{"headerList":[{"$type":"OnQuestStateChanged","_ID":0,"_nextID":1}],
         "actionList":[{"$type":"UnknownAction","_ID":1,"_nextID":999},{"$type":"IfElseAction","_ID":2,"_condition":{"idRef":88}}],
         "getterList":[{"$type":"UnknownGetter","_ID":4},{"$type":"BoolGetter","_ID":4,"_value":{"constValue":true}}]}}
        """);
        Assert.Contains(result.Nodes, n => n.Type == "UnknownAction" && n.Support == "unsupported-legacy-pass-through");
        Assert.Contains(result.Nodes, n => n.Type == "UnknownGetter" && n.Support == "unsupported-blocks-evaluation");
        Assert.Contains(result.Issues, i => i.Kind == "duplicate-node-id");
        Assert.Contains(result.Issues, i => i.Kind == "unresolved-action" && i.Message.Contains("999", StringComparison.Ordinal));
        Assert.Contains(result.Issues, i => i.Kind == "unresolved-getter" && i.Message.Contains("88", StringComparison.Ordinal));
        Assert.Equal(result.Sha256, ScriptGraphAudit.AnalyzeGraph("other-path", "other-scene", 1, """
        {"dataMap":{"headerList":[{"$type":"OnQuestStateChanged","_ID":0,"_nextID":1}],
         "actionList":[{"$type":"UnknownAction","_ID":1,"_nextID":999},{"$type":"IfElseAction","_ID":2,"_condition":{"idRef":88}}],
         "getterList":[{"$type":"UnknownGetter","_ID":4},{"$type":"BoolGetter","_ID":4,"_value":{"constValue":true}}]}}
        """).Sha256);
    }

    [Fact]
    public void Audit_PreservesMalformedAndExternalGraphEntries()
    {
        Assert.Contains(ScriptGraphAudit.AnalyzeGraph("bad", "test", 1, "{").Issues, i => i.Kind == "invalid-graph");
        Assert.Contains(ScriptGraphAudit.AnalyzeGraph("external", "test", 2, "").Issues, i => i.Kind == "external-or-empty");
    }

    [Fact]
    public void Audit_CoversAllRawExportedGraphs_AndMatchesHandlerNames()
    {
        string? root = AppContext.BaseDirectory;
        while (root != null && !Directory.Exists(Path.Combine(root, "assets", "config", "level_data")))
            root = Directory.GetParent(root)?.FullName;
        Assert.NotNull(root);
        var report = ScriptGraphAudit.AnalyzeDirectory(Path.Combine(root, "assets", "config", "level_data"));
        Assert.Empty(report.SourceIssues);
        Assert.True(report.Graphs.Count >= 250);
        Assert.Contains(report.Graphs, g => g.Scene == "map01_lv001" && g.ScriptId == 5);
        Assert.Contains(report.Graphs.SelectMany(g => g.Nodes), n => n.Type == "CompareQuestState" && n.Support == "implemented-partial-parameters");
        // The switch contains server handlers and explicit client-owned continuations.
        string source = File.ReadAllText(Path.Combine(root, "src", "Alicia.Server", "Game", "LevelScriptGraphExecutor.Actions.cs"));
        var cases = System.Text.RegularExpressions.Regex.Matches(source, "case \"([^\"]+)\":")
            .Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.Empty(ScriptGraphCapabilities.Actions.Except(cases));
        Assert.DoesNotContain(cases, type => ScriptGraphCapabilities.Describe("action", type) == "unsupported-legacy-pass-through");
        Assert.DoesNotContain("RefreshSkillCooldown", ScriptGraphCapabilities.Actions);
        Assert.Equal("client-combat", ScriptGraphCapabilities.Describe("action", "RefreshSkillCooldown"));
        Assert.Equal("client-presentation", ScriptGraphCapabilities.Describe("action", "TeleportToTarget"));
        Assert.Equal("client-owned", ScriptGraphCapabilities.Describe("action", "SetCheckpoint"));
    }

    [Fact]
    public void AllOriginalStateHeaders_AreEvaluatedOrDiagnosed_WithTheirOwnContext()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        int checkedHeaders = 0;
        foreach (var scene in levels.Scenes.Values)
        foreach (var script in scene.LevelScripts)
        {
            if (string.IsNullOrEmpty(script.EmbeddedActionMap)) continue;
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            foreach (var h in doc.RootElement.GetProperty("dataMap").GetProperty("headerList").EnumerateArray())
            {
                string type = h.GetProperty("$type").GetString()!.Split(',')[0].Split('.').Last();
                if (type is not ("OnQuestStateChanged" or "OnMissionStateChanged")) continue;
                string idKey = type == "OnQuestStateChanged" ? "_filtedQuestId" : "_filtedMissionId";
                string id = h.TryGetProperty(idKey, out var idEl) && idEl.ValueKind == JsonValueKind.Object ? idEl.GetProperty("constValue").GetString() ?? "" : "";
                int state = h.TryGetProperty("_filtedNewState", out var stateEl) && stateEl.ValueKind == JsonValueKind.Object ? stateEl.GetProperty("constValue").GetInt32() : 3;
                int succeed = h.TryGetProperty("_filtedSucceedId", out var su) && su.ValueKind == JsonValueKind.Object ? su.GetProperty("constValue").GetInt32() : 0;
                var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), type,
                    stateContext: new() { QuestState = _ => state, MissionState = _ => state },
                    stateEvent: new(type, id, state, SucceedId: succeed));
                Assert.DoesNotContain(result.Trace, t => t.Status == "error");
                Assert.Contains(result.Trace, t => t.Header == type);
                checkedHeaders++;
            }
        }
        Assert.Equal(64, checkedHeaders);
    }
}
