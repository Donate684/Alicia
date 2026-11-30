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

        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap))
                return true;
            var getters = dataMap.TryGetProperty("getterList", out var gProp) ? gProp : default;
            return RequiredProcessingQuestsPass(getters, isQuestProcessing);
        }
        catch
        {
            return true;
        }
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

            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap))
                    continue;

                var headers = dataMap.TryGetProperty("headerList", out var hProp) ? hProp : default;
                var getters = dataMap.TryGetProperty("getterList", out var gProp) ? gProp : default;

                // Persistent mechanisms may initialize only from OnScriptActive,
                // while StartShapeList still defines their original spatial gate.
                // Requiring a nonexistent OnScriptStart leaves their owned actors
                // unable to start on the native client (AllowEntityToStart).
                if (!HasRootHeader(headers, "OnScriptStart", out var rootStart) &&
                    !HasRootHeader(headers, "OnScriptActive", out rootStart))
                    continue;

                var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
                if (!ValidatePasses(rootStart, getters, rt.Properties))
                    continue;
                if (isQuestProcessing != null && !RequiredProcessingQuestsPass(getters, isQuestProcessing))
                    continue;

                if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                    activated.Add(script.ScriptId);
            }
            catch { }
        }

        return activated;
    }

    private static bool RequiredProcessingQuestsPass(JsonElement getters, Func<string, bool> isQuestProcessing)
    {
        if (getters.ValueKind != JsonValueKind.Array) return true;
        foreach (var g in getters.EnumerateArray())
        {
            if (ShortTypeName(g) != "CheckMissionQuestIdIsProcessing")
                continue;
            string? qid = GetNestedConstString(g, "_missionId");
            if (!string.IsNullOrEmpty(qid) && !isQuestProcessing(qid))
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
            float halfX = shape.Size.X * 0.5f;
            float halfY = shape.Size.Y > 0 ? shape.Size.Y * 0.5f : 50f;
            float halfZ = shape.Size.Z * 0.5f;
            return MathF.Abs(dx) <= halfX && MathF.Abs(dy) <= halfY && MathF.Abs(dz) <= halfZ;
        }

        return dx * dx + dy * dy + dz * dz <= shape.Radius * shape.Radius;
    }

    private static bool HasRootHeader(JsonElement headers, string expectedType, out JsonElement matched)
    {
        matched = default;
        if (headers.ValueKind != JsonValueKind.Array) return false;
        foreach (var h in headers.EnumerateArray())
        {
            // Header IDs are graph-local identifiers, not priorities. An OnScriptStart can follow
            // an OnScriptActive in the export and therefore have any nonzero ID.
            if (ShortTypeName(h) == expectedType)
            {
                matched = h;
                return true;
            }
        }
        return false;
    }

    private static bool ValidatePasses(JsonElement header, JsonElement getters, Dictionary<string, DynamicParameter> props)
    {
        if (!header.TryGetProperty("_validate", out var valProp) ||
            valProp.ValueKind != JsonValueKind.Object ||
            !valProp.TryGetProperty("idRef", out var refProp) ||
            !refProp.TryGetInt32(out int idRef))
            return true;

        return EvalGetter(idRef, getters, props);
    }

    private static bool EvalGetter(int id, JsonElement getters, Dictionary<string, DynamicParameter> props)
    {
        if (getters.ValueKind != JsonValueKind.Array) return true;
        foreach (var g in getters.EnumerateArray())
        {
            if (!g.TryGetProperty("_ID", out var idProp) || !idProp.TryGetInt32(out int gId) || gId != id)
                continue;

            string gType = ShortTypeName(g);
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

    private static string ShortTypeName(JsonElement elem)
    {
        if (!elem.TryGetProperty("$type", out var tProp)) return string.Empty;
        string raw = tProp.GetString() ?? string.Empty;
        int comma = raw.IndexOf(',');
        if (comma >= 0) raw = raw[..comma];
        int dot = raw.LastIndexOf('.');
        return dot >= 0 ? raw[(dot + 1)..] : raw;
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
