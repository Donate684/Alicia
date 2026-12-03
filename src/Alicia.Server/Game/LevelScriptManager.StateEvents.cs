using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{
    /// <summary>Deliver the actual event branch, including to an already active subscriber.
    /// A state event is not permission to replay OnScriptStart or unrelated OnScriptActive headers.</summary>
    public (List<int> Activated, ScriptExecutionOutput Effects) DispatchStateEvent(
        string sceneName, SceneData? sceneData, ScriptStateEvent ev, Func<string, bool>? isQuestProcessing = null)
    {
        var effects = new ScriptExecutionOutput();
        var activated = new List<int>();
        if (sceneData == null) return (activated, effects);
        SyncScene(sceneName, sceneData);
        foreach (var script in sceneData.LevelScripts)
        {
            if (!CanActivateScript(sceneName, script.ScriptId, sceneData, isQuestProcessing) ||
                string.IsNullOrEmpty(script.EmbeddedActionMap)) continue;
            var graph = script.GetParsedGraph();
            if (graph == null) continue;
            if (graph.ParseError != null)
            {
                effects.Trace.Add(new(script.ScriptId, ev.Kind, -1, "graph", "error", graph.ParseError));
                continue;
            }
            // An unwired state header must not activate the client script and arm its other triggers.
            if (!graph.HasDataMap || !graph.Headers.Any(h => h.NextId >= 0 &&
                graph.ActionsById.ContainsKey(h.NextId) && StateHeaderCouldMatch(h, ev))) continue;
            var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
            if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
            {
                activated.Add(script.ScriptId);
                rt.InitialStartExecuted = true;
            }
            MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, ev.Kind, eventName: ev.Id,
                stateContext: StateContext, stateEvent: ev, sceneName: sceneName));
        }
        return (activated, effects);
    }

    private static bool StateHeaderCouldMatch(ParsedScriptNode hNode, ScriptStateEvent ev)
    {
        if (hNode.Type != ev.Kind) return false;
        var h = hNode.Element;
        if (ev.Kind == "OnServerDialogExit")
        {
            string dialog = GetNestedConstString(h, "_filtedDialogId");
            return string.IsNullOrEmpty(dialog) || dialog == ev.Id;
        }
        bool filter = h.TryGetProperty("_filterMode", out var mode) && mode.ValueKind == JsonValueKind.True;
        if (!filter) return true;
        string key = ev.Kind == "OnQuestStateChanged" ? "_filtedQuestId" : "_filtedMissionId";
        string id = GetNestedConstString(h, key);
        int state = GetNestedConstInt(h, "_filtedNewState") ?? -2;
        if (!string.IsNullOrEmpty(id) && id != ev.Id || state != -2 && state != ev.NewState) return false;
        if (ev.Kind == "OnMissionStateChanged" && h.TryGetProperty("_filtedSucceedId", out _))
        {
            int succeed = GetNestedConstInt(h, "_filtedSucceedId") ?? -2;
            if (succeed != -2 && succeed != ev.SucceedId) return false;
        }
        return true;
    }
}
