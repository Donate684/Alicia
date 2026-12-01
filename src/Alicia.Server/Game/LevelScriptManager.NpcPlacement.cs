using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{
    // A tracked actor can be revealed after its OnScriptActive already ran on the
    // client. Recompute only pure placement graphs; never replay gameplay actions
    // or change script state just to materialize a tracking actor.
    public ScriptExecutionOutput ResolveTrackedNpcPlacement(SceneData scene, IEnumerable<ulong> ids,
        Func<string, bool> isQuestProcessing)
    {
        var result = new ScriptExecutionOutput();
        var required = ids.ToHashSet();
        foreach (int owner in required.Where(scene.NpcsById.ContainsKey)
                     .Select(id => scene.NpcsById[id].BelongLevelScriptId).Distinct())
        {
            if (owner == 0 || !scene.ScriptsById.TryGetValue(owner, out var script) ||
                string.IsNullOrEmpty(script.EmbeddedActionMap) ||
                !CanActivateScript(scene.SceneId, owner, scene, isQuestProcessing)) continue;
            var graph = script.GetParsedGraph();
            if (graph == null) continue;
            if (graph.ParseError != null)
            {
                result.Trace.Add(new(owner, "OnScriptActive", -1, "placement", "error", graph.ParseError));
                continue;
            }
            if (!graph.HasDataMap ||
                !graph.DataMap.TryGetProperty("actionList", out var actionsEl) || actionsEl.ValueKind != JsonValueKind.Array ||
                !graph.Actions.Any(a => a.Type == "SetNpcTransform") ||
                graph.Actions.Any(a => a.Type is not ("SetNpcTransform" or "IfElseAction" or
                    "Branch" or "Split" or "Split2Action" or "Split3Action" or "CheckBoolIfTrue" or "CheckBoolIfFalse"))) continue;
            var runtime = DiagnosticJson.Clone(GetOrCreateRuntime(scene.SceneId, owner));
            var output = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptActive", stateContext: StateContext);
            // A failed predicate must not leave a partial derived placement.
            if (output.Trace.Any(t => t.Status is "blocked" or "error"))
            {
                result.Trace.AddRange(output.Trace);
                continue;
            }
            foreach (var (id, transform) in output.NpcTransforms)
                if (required.Contains(id)) result.NpcTransforms[id] = transform;
            result.Trace.AddRange(output.Trace);
        }
        return result;
    }
}
