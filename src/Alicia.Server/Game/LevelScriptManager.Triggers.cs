using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{

    public List<int> OnPropertyUpdated(
        string sceneName,
        int scriptId,
        Dictionary<string, DynamicParameter> props,
        SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        // Once prologue intro FMV (10002) finishes, start the White Space awakening timeline (script 5)
        // and passive level trigger scripts in map01_dg003 that lack explicit spatial Start/Active shapes
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            scriptId == 10002 &&
            props.TryGetValue("isBeginFMVOver", out var fmvOver) &&
            IsBoolTrue(fmvOver))
        {
            foreach (int sid in new[] { 5, 15, 17, 18, 21, 22, 20006 })
            {
                if (SetState(sceneName, sid, LevelScriptState.Active))
                    activated.Add(sid);
            }
        }

        return activated;
    }

    public List<int> ActivateServerTriggeredScripts(string sceneName, SceneData? sceneData)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (GetState(sceneName, script.ScriptId) != LevelScriptState.Enabled)
                continue;
            if (script.StartShapeList.Count > 0 || script.ActiveShapeList.Count > 0 || string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;

            var graph = script.GetParsedGraph();
            if (graph == null || graph.ParseError != null || !graph.HasDataMap)
                continue;

            if (!graph.HasHeader("OnScriptActive"))
                continue;
            // OnScriptActive also exists on quest-owned scripts as a resume handler.
            // It does not authorize starting their OnScriptStart graph on an unrelated event.
            // In particular, prologue script 14 teleports to the arena and belongs to q#13.
            if (graph.HasHeader("OnScriptStart"))
                continue;

            var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
            if (rt.Properties.TryGetValue("isOver", out var isOver) &&
                isOver.ValueBoolList.Count > 0 && isOver.ValueBoolList[0])
                continue;

            if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                activated.Add(script.ScriptId);
        }

        return activated;
    }

    public List<int> OnCustomEvent(string sceneName, string eventName, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            h.Type == "OnCustomEvent" &&
            GetNestedConstString(h.Element, "_eventKey") == eventName);

    public List<int> OnDialogFinished(string sceneName, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h => h.Type == "OnServerDialogExit");

    public List<int> OnQuestStateChanged(string sceneName, string questId, int newState, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            h.Type == "OnQuestStateChanged" &&
            GetNestedConstString(h.Element, "_filtedQuestId") == questId &&
            GetNestedConstInt(h.Element, "_filtedNewState") == newState);

    public List<int> OnMissionStateChanged(string sceneName, string missionId, int newState, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            h.Type == "OnMissionStateChanged" &&
            GetNestedConstString(h.Element, "_filtedMissionId") == missionId &&
            GetNestedConstInt(h.Element, "_filtedNewState") == newState);

    private List<int> MatchAndActivate(string sceneName, SceneData? sceneData, Func<ParsedScriptNode, bool> predicate)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;
            var graph = script.GetParsedGraph();
            if (graph == null || graph.ParseError != null || !graph.HasDataMap ||
                !graph.DataMap.TryGetProperty("headerList", out var hl) || hl.ValueKind != JsonValueKind.Array)
                continue;

            bool matched = false;
            foreach (var h in graph.Headers)
            {
                if (predicate(h)) { matched = true; break; }
            }

            if (matched && SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                activated.Add(script.ScriptId);
        }

        return activated;
    }
}
