using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{

    public bool CanActivateScript(
        string sceneName, int scriptId, SceneData? sceneData, Func<string, bool>? isQuestProcessing)
    {
        SyncScene(sceneName, sceneData);
        if (GetState(sceneName, scriptId) == LevelScriptState.Disabled)
            return false;

        // Arena ActiveShapeList describes monster streaming ranges, not a quest start trigger.
        // Start combat only after the pre-battle sequence has advanced to an actual wave quest.
        if (isQuestProcessing != null && scriptId == 10000 &&
            string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            !Enumerable.Range(100, 6).Any(wave => isQuestProcessing($"mission_mai_e0m1_q#{wave}")))
            return false;

        if (sceneData == null || !sceneData.ScriptsById.TryGetValue(scriptId, out var script))
            return true;
        if (!DialogQuestAllowsActivation(sceneName, script)) return false;
        if (isQuestProcessing == null) return true;
        if (string.IsNullOrEmpty(script.EmbeddedActionMap))
            return true;

        var graph = script.GetParsedGraph();
        if (graph == null || graph.ParseError != null || !graph.HasDataMap)
            return true;
        return RequiredProcessingQuestsPass(graph, isQuestProcessing);
    }

    public List<int> ActivateEligibleProximateScripts(
        string sceneName,
        Vector playerPos,
        SceneData? sceneData,
        Func<string, bool>? isQuestProcessing = null)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (GetState(sceneName, script.ScriptId) != LevelScriptState.Enabled)
                continue;

            bool inZone = script.StartShapeList.Any(s => ShapeContains(s, playerPos))
                       || script.ActiveShapeList.Any(s => ShapeContains(s, playerPos));
            if (!inZone || string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;
            if (!CanActivateScript(sceneName, script.ScriptId, sceneData, isQuestProcessing))
                continue;

            var graph = script.GetParsedGraph();
            if (graph == null || graph.ParseError != null || !graph.HasDataMap)
                continue;

            // Persistent mechanisms may initialize only from OnScriptActive,
            // while StartShapeList still defines their original spatial gate.
            // Requiring a nonexistent OnScriptStart leaves their owned actors
            // unable to start on the native client (AllowEntityToStart).
            // Duty Bound's carriage controller only listens to its console.
            // Its authored start sphere still gates activation.
            if (!graph.TryGetFirstHeader("OnScriptStart", out var rootStart) &&
                !graph.TryGetFirstHeader("OnScriptActive", out rootStart) &&
                !(sceneName == PuzzleRiftStartup.PlatformScene && script.ScriptId is 3 or 4 or 5 &&
                  graph.TryGetFirstHeader("OnPropertyChanged", out rootStart)) &&
                !TryGetResearchDoorHeader(sceneName, script.ScriptId, graph, isQuestProcessing, out rootStart) &&
                !(sceneName == RemainingSideMissions.Hub && script.ScriptId == 30001 &&
                  isQuestProcessing?.Invoke(RemainingSideMissions.DutyMoveCarriage) == true &&
                  graph.TryGetFirstHeader("OnPropertyChanged", out rootStart)))
                continue;

            var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
            if (!ValidatePasses(rootStart.Element, graph.Getters, rt.Properties))
                continue;
            if (isQuestProcessing != null && !RequiredProcessingQuestsPass(graph, isQuestProcessing))
                continue;

            if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                activated.Add(script.ScriptId);
        }

        return activated;
    }

    // These scripts use the authored start sphere to prepare the native listener.
    // The subsequent trigger entry or UI interaction is dispatched by the client.
    private static bool TryGetResearchDoorHeader(string sceneName, int scriptId, ParsedLevelScriptGraph graph,
        Func<string, bool>? isQuestProcessing, out ParsedScriptNode header)
    {
        header = default!;
        if (sceneName != "map01_lv005") return false;
        return scriptId switch
        {
            100019 => graph.TryGetFirstHeader("OnUIInteract", out header),
            100021 => isQuestProcessing?.Invoke("mission_mai_e2m2_q#2_1") == true &&
                      graph.TryGetFirstHeader("OnLeaderEnterTrigger", out header),
            _ => false
        };
    }

    private static bool RequiredProcessingQuestsPass(ParsedLevelScriptGraph graph, Func<string, bool> isQuestProcessing)
    {
        foreach (string qid in graph.RequiredProcessingQuests)
        {
            if (!isQuestProcessing(qid))
                return false;
        }
        return true;
    }

    internal static bool ShapeContains(LvShape shape, Vector pos)
    {
        float dx = pos.X - shape.Offset.X;
        float dy = pos.Y - shape.Offset.Y;
        float dz = pos.Z - shape.Offset.Z;

        if (shape.ShapeType == 1 && shape.Size != null && (shape.Size.X > 0 || shape.Size.Z > 0))
        {
            if (shape.EulerAngles is { } e && (e.X != 0 || e.Y != 0 || e.Z != 0))
            {
                const float degToRad = MathF.PI / 180f;
                var q = System.Numerics.Quaternion.CreateFromYawPitchRoll(e.Y * degToRad, e.X * degToRad, e.Z * degToRad);
                var local = System.Numerics.Vector3.Transform(new System.Numerics.Vector3(dx, dy, dz), System.Numerics.Quaternion.Conjugate(q));
                dx = local.X;
                dy = local.Y;
                dz = local.Z;
            }
            float halfX = shape.Size.X * 0.5f;
            float halfY = shape.Size.Y > 0 ? shape.Size.Y * 0.5f : 50f;
            float halfZ = shape.Size.Z * 0.5f;
            return MathF.Abs(dx) <= halfX && MathF.Abs(dy) <= halfY && MathF.Abs(dz) <= halfZ;
        }

        return dx * dx + dy * dy + dz * dz <= shape.Radius * shape.Radius;
    }

    private static bool ValidatePasses(JsonElement header, IReadOnlyList<ParsedScriptNode> getters, Dictionary<string, DynamicParameter> props)
    {
        if (!header.TryGetProperty("_validate", out var valProp) ||
            valProp.ValueKind != JsonValueKind.Object ||
            !valProp.TryGetProperty("idRef", out var refProp) ||
            !refProp.TryGetInt32(out int idRef))
            return true;

        return EvalGetter(idRef, getters, props);
    }

    private static bool EvalGetter(int id, IReadOnlyList<ParsedScriptNode> getters, Dictionary<string, DynamicParameter> props)
    {
        foreach (var gNode in getters)
        {
            var g = gNode.Element;
            if (!g.TryGetProperty("_ID", out var idProp) || !idProp.TryGetInt32(out int gId) || gId != id)
                continue;

            string gType = gNode.Type;
            if (gType == "BoolGetter")
            {
                string path = GetNestedPath(g, "_value");
                if (path.StartsWith("self_bb.", StringComparison.Ordinal))
                {
                    string key = path["self_bb.".Length..];
                    return props.TryGetValue(key, out var p) && p.ValueBoolList.Count > 0 && p.ValueBoolList[0];
                }
                return true;
            }
            if (gType == "BoolGetterInvert")
            {
                int innerId = g.TryGetProperty("_value", out var v) && v.TryGetProperty("idRef", out var ir) && ir.TryGetInt32(out int refId)
                    ? refId : id - 1;
                return !EvalGetter(innerId, getters, props);
            }
            return true;
        }
        return true;
    }

    private static string GetNestedConstString(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.String
            ? cv.GetString() ?? string.Empty : string.Empty;

    private static int? GetNestedConstInt(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.TryGetInt32(out int v)
            ? v : null;

    private static string GetNestedPath(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.String
            ? path.GetString() ?? string.Empty : string.Empty;
}
