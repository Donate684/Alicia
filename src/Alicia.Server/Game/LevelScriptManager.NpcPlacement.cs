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
            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var map) ||
                    !map.TryGetProperty("actionList", out var actions) ||
                    !actions.EnumerateArray().Any(a => ShortTypeName(a) == "SetNpcTransform") ||
                    actions.EnumerateArray().Any(a => ShortTypeName(a) is not ("SetNpcTransform" or "IfElseAction" or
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
            catch (JsonException ex) { result.Trace.Add(new(owner, "OnScriptActive", -1, "placement", "error", ex.Message)); }
        }
        return result;
    }
}
