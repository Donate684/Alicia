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
            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var map) ||
                    !map.TryGetProperty("headerList", out var headers)) continue;
                bool candidate = headers.EnumerateArray().Any(h => StateHeaderCouldMatch(h, ev));
                if (!candidate) continue;
                var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
                if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                {
                    activated.Add(script.ScriptId);
                    rt.InitialStartExecuted = true;
                }
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, ev.Kind, eventName: ev.Id,
                    stateContext: StateContext, stateEvent: ev));
            }
            catch (JsonException ex)
            {
                effects.Trace.Add(new(script.ScriptId, ev.Kind, -1, "graph", "error", ex.Message));
            }
        }
        return (activated, effects);
    }

    private static bool StateHeaderCouldMatch(JsonElement h, ScriptStateEvent ev)
    {
        if (ShortTypeName(h) != ev.Kind) return false;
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
