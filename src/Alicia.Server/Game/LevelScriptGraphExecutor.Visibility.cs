using System.Text.Json;

namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    // Authored lists use either [{logicId:...}], a script input list, or self_bb.
    // Resolve the complete list before emitting any effect; malformed input must
    // not partially show/hide a group or silently behave as an empty list.
    private static List<ulong> ReadVisibilityEntityList(JsonElement action,
        ScriptRuntimeState runtime, string currentScene, out string key, bool allowCallback = false)
    {
        key = string.Empty;
        ValidateVisibilityContext(action, currentScene, allowCallback);
        if (!action.TryGetProperty("_targetList", out var target))
            throw new ScriptEvaluationException("Entity visibility is missing _targetList.");
        int source = target.TryGetProperty("paramSource", out var sourceValue) ? sourceValue.GetInt32() : 0;
        if (source == 0 && target.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.Array)
        {
            var ids = new List<ulong>();
            foreach (var item in value.EnumerateArray())
            {
                if (!item.TryGetProperty("logicId", out var idValue) || !idValue.TryGetUInt64(out ulong id) || id == 0)
                    throw new ScriptEvaluationException("Entity visibility list contains an invalid logicId.");
                if (!ids.Contains(id)) ids.Add(id);
            }
            return ids;
        }
        if (source is 1 or 4 && target.TryGetProperty("path", out var path))
        {
            key = path.GetString() ?? string.Empty;
            string resolved = key.StartsWith("self_bb.", StringComparison.Ordinal) ? key[8..] : key;
            if (runtime.EntityLists.TryGetValue(resolved, out var ids)) return ids;
        }
        throw new ScriptEvaluationException($"Unresolved entity visibility list: source={source}, path={key}.");
    }

    private static bool HasLiteralBool(JsonElement action, string key) =>
        action.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Object &&
        (!p.TryGetProperty("paramSource", out var source) || source.ValueKind == JsonValueKind.Number && source.GetInt32() == 0) &&
        p.TryGetProperty("constValue", out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False;

    private static ulong LiteralEntityId(JsonElement action, string key) =>
        action.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Object &&
        (!p.TryGetProperty("paramSource", out var source) || source.ValueKind == JsonValueKind.Number && source.GetInt32() == 0)
            ? ReadEntityIdParam(action, key) : 0;

    private static bool WaitsForVisibilityCallback(JsonElement action) =>
        action.TryGetProperty("_waitForCallback", out var p) &&
        p.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.True;

    private static void ValidateVisibilityContext(JsonElement action, string currentScene, bool allowCallback = false)
    {
        if (action.TryGetProperty("_waitForCallback", out _) &&
            (!HasLiteralBool(action, "_waitForCallback") || WaitsForVisibilityCallback(action) && !allowCallback))
            throw new ScriptEvaluationException("Entity visibility callback continuation is not implemented.");
        if (!action.TryGetProperty("_sceneId", out var scene)) return;
        if (scene.TryGetProperty("path", out var path) && path.GetString() == "current_scene_id") return;
        if (scene.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.String)
        {
            string? name = value.GetString();
            if (string.IsNullOrEmpty(name)) return;
            bool literal = !scene.TryGetProperty("paramSource", out var source) || source.GetInt32() == 0;
            if (literal && string.Equals(name, currentScene, StringComparison.Ordinal)) return;
        }
        throw new ScriptEvaluationException("Entity visibility cannot target another scene.");
    }
}
