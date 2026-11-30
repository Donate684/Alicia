using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reprojects source-false encounter walls before their actual spatial start.
/// Repairs premature server Start effects; never advances or ends an encounter.</summary>
public static class PreStartBattleBarriers
{
    public static IReadOnlyList<ulong> Restore(SceneData scene, SceneInterestManager interest)
    {
        var changed = new List<ulong>();
        var planned = new Dictionary<ulong, Alicia.Core.Network.Packets.DynamicParameter>();
        var runtimes = interest.LevelScripts.GetSceneRuntimes(scene.SceneId);
        if (runtimes == null) return changed;
        var graphs = new Dictionary<int, JsonDocument>();
        try
        {
            foreach (var script in scene.LevelScripts)
            {
                if (string.IsNullOrEmpty(script.EmbeddedActionMap))
                {
                    if (!string.IsNullOrEmpty(script.RefActionMapPath)) return changed;
                    continue;
                }
                graphs[script.ScriptId] = JsonDocument.Parse(script.EmbeddedActionMap);
            }
            foreach (var script in scene.LevelScripts)
            {
                if (script.StartShapeList.Count == 0 || script.StartShapeList.Any(s => LevelScriptManager.ShapeContains(s, interest.Position)) ||
                    !runtimes.TryGetValue(script.ScriptId, out var runtime) || runtime.InitialStartExecuted ||
                    !graphs.TryGetValue(script.ScriptId, out var graph)) continue;
                var initial = LevelScriptManager.ConvertProperties(script.Properties);
                // Progressed retries require the separate source-proven defeat cleanup below.
                bool initialProperties = initial.Count > 0 && initial.All(p => DynamicParameterValues.Same(runtime.Properties.GetValueOrDefault(p.Key), p.Value));
                var defeatCleanup = !initialProperties && runtime.State is LevelScriptState.Enabled or LevelScriptState.Active
                    ? SquadDefeatWalls(graph.RootElement) : [];
                if (!initialProperties && defeatCleanup.Count == 0) continue;
                var on = Setters(graph.RootElement, "OnScriptStart", true);
                var off = Setters(graph.RootElement, "OnScriptEnd", false);
                foreach (ulong id in on.Intersect(off))
                {
                    if (!initialProperties && (!defeatCleanup.Contains(id) || !OnlyStartEnables(graph.RootElement, id))) continue;
                    if (!scene.InteractivesById.TryGetValue(id, out var actor) || actor.EntityDataIdKey != "int_barrierwall_battle" ||
                        graphs.Any(g => g.Key != script.ScriptId && References(g.Value.RootElement, id))) continue;
                    var defaults = LevelScriptManager.ConvertProperties(actor.Properties);
                    if (defaults.GetValueOrDefault("is_enabled") is not { ValueType: 1 } value || value.ValueBoolList.FirstOrDefault() ||
                        !interest.TryGetInteractiveBool(id, "is_enabled", out bool enabled) || !enabled) continue;
                    planned[id] = value;
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException)
        { return changed; } // Unavailable ownership does not authorize a wall removal.
        finally { foreach (var graph in graphs.Values) graph.Dispose(); }
        foreach (var (id, value) in planned)
        {
            interest.UpdateInteractiveProperties(id, new Dictionary<string, Alicia.Core.Network.Packets.DynamicParameter> { ["is_enabled"] = value });
            changed.Add(id);
        }
        return changed;
    }

    // Legacy retry recovery is narrower than resetting a battle: prove the source
    // has a squad-defeat opening chain and no other header may close these walls.
    private static HashSet<ulong> SquadDefeatWalls(JsonElement root)
    {
        var data = root.GetProperty("dataMap");
        if (!data.TryGetProperty("getterList", out var getterList)) return [];
        if (!getterList.EnumerateArray().Any(g => Type(g) == "GetCurSquadAllDead")) return [];
        var actions = new Dictionary<int, JsonElement>(); var getters = new Dictionary<int, JsonElement>();
        foreach (var action in data.GetProperty("actionList").EnumerateArray())
            if (!actions.TryAdd(action.GetProperty("_ID").GetInt32(), action)) return [];
        foreach (var getter in getterList.EnumerateArray())
            if (!getters.TryAdd(getter.GetProperty("_ID").GetInt32(), getter)) return [];
        bool AllDeadGuaranteesTrue(JsonElement param, HashSet<int> visited)
        {
            if (!param.TryGetProperty("idRef", out var reference) || !getters.TryGetValue(reference.GetInt32(), out var getter)) return false;
            if (!visited.Add(reference.GetInt32()) || visited.Count > 256) throw new InvalidOperationException("Cyclic defeat predicate");
            return Type(getter) == "GetCurSquadAllDead" || Type(getter) == "BoolGetterOr" &&
                AllDeadGuaranteesTrue(getter.GetProperty("_valueA"), new(visited)); // Proven short-circuit; unknown left operands cannot be bypassed.
        }
        var result = new HashSet<ulong>();
        foreach (var header in data.GetProperty("headerList").EnumerateArray())
        {
            if (Type(header) != "OnAnyEntityDie" || header.TryGetProperty("_validate", out _) ||
                !header.TryGetProperty("_isMonster", out var monster) ||
                !monster.TryGetProperty("paramSource", out var monsterSource) || monsterSource.GetInt32() != 0 ||
                !monster.TryGetProperty("constValue", out var monsterValue) ||
                monsterValue.ValueKind != JsonValueKind.False ||
                !actions.TryGetValue(header.GetProperty("_nextID").GetInt32(), out var branch) || Type(branch) != "IfElseAction" ||
                !AllDeadGuaranteesTrue(branch.GetProperty("_condition"), [])) continue;
            int id = branch.GetProperty("_onTrueID").GetInt32();
            var chain = new HashSet<ulong>(); var visited = new HashSet<int>();
            while (id >= 0 && actions.TryGetValue(id, out var action))
            {
                if (!visited.Add(id) || visited.Count > 256) throw new InvalidOperationException("Cyclic defeat chain");
                if (Type(action) != "SetTargetPropertyBool" ||
                    action.GetProperty("_target").GetProperty("paramSource").GetInt32() != 0 ||
                    action.GetProperty("_path").GetProperty("paramSource").GetInt32() != 0 ||
                    action.GetProperty("_path").GetProperty("constValue").GetProperty("lengthMinusOne").GetInt32() != 0 ||
                    action.GetProperty("_path").GetProperty("constValue").GetProperty("key0").GetString() != "is_enabled" ||
                    action.GetProperty("_value").GetProperty("paramSource").GetInt32() != 0 ||
                    action.GetProperty("_value").GetProperty("constValue").ValueKind != JsonValueKind.False)
                { chain.Clear(); break; }
                chain.Add(action.GetProperty("_target").GetProperty("constValue").GetProperty("logicId").GetUInt64());
                id = action.GetProperty("_nextID").GetInt32();
            }
            if (id >= 0 && id != 0) chain.Clear();
            result.UnionWith(chain);
        }
        return result;
    }

    private static bool OnlyStartEnables(JsonElement root, ulong actor)
    {
        var data = root.GetProperty("dataMap");
        foreach (var action in data.GetProperty("actionList").EnumerateArray().Where(a => References(a, actor)))
        {
            if (Type(action) != "SetTargetPropertyBool" ||
                action.GetProperty("_target").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("constValue").GetProperty("lengthMinusOne").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("constValue").GetProperty("key0").GetString() != "is_enabled" ||
                action.GetProperty("_value").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_value").GetProperty("constValue").ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
        }
        return !data.GetProperty("headerList").EnumerateArray().Select(Type).Distinct()
            .Where(h => h != "OnScriptStart").Any(h => Setters(root, h, true).Contains(actor));
    }

    private static HashSet<ulong> Setters(JsonElement root, string header, bool enabled)
    {
        var result = new HashSet<ulong>();
        var data = root.GetProperty("dataMap");
        var actions = data.GetProperty("actionList").EnumerateArray().ToDictionary(a => a.GetProperty("_ID").GetInt32());
        var pending = new Stack<int>(data.GetProperty("headerList").EnumerateArray()
            .Where(h => Type(h) == header).Select(h => h.GetProperty("_nextID").GetInt32()));
        var visited = new HashSet<int>();
        while (pending.TryPop(out int id))
        {
            if (id < 0 || !visited.Add(id)) continue;
            if (visited.Count > 256) throw new InvalidOperationException("Unbounded start graph.");
            if (!actions.TryGetValue(id, out var action))
            {
                if (id == 0) continue; // Exported graphs also use the root0 reference as an empty branch.
                throw new InvalidOperationException("Unknown start graph edge.");
            }
            if (Type(action) == "SetTargetPropertyBool" && action.GetProperty("_value").GetProperty("paramSource").GetInt32() == 0 &&
                action.GetProperty("_target").GetProperty("paramSource").GetInt32() == 0 &&
                action.GetProperty("_path").GetProperty("paramSource").GetInt32() == 0 &&
                action.GetProperty("_path").GetProperty("constValue").GetProperty("lengthMinusOne").GetInt32() == 0 &&
                action.GetProperty("_value").GetProperty("constValue").ValueKind == (enabled ? JsonValueKind.True : JsonValueKind.False) &&
                action.GetProperty("_path").GetProperty("constValue").GetProperty("key0").GetString() == "is_enabled" &&
                action.GetProperty("_target").TryGetProperty("constValue", out var target) && target.ValueKind == JsonValueKind.Object &&
                target.TryGetProperty("logicId", out var logic) && logic.TryGetUInt64(out ulong actorId)) result.Add(actorId);
            foreach (var edge in action.EnumerateObject())
            {
                if (edge.Name is "_nextID" or "_onTrueID" or "_onFalseID" or "_defaultID" or "_oneID" or "_twoID" or "_threeID")
                { if (edge.Value.TryGetInt32(out int next)) pending.Push(next); }
                else if (edge.Name is "_idList" or "_caseIDList")
                    foreach (var next in edge.Value.EnumerateArray()) pending.Push(next.GetInt32());
            }
        }
        return result;
    }

    private static string Type(JsonElement value) => value.TryGetProperty("$type", out var type) && type.ValueKind == JsonValueKind.String
        ? (type.GetString() ?? string.Empty).Split(',')[0].Split('.').Last() : string.Empty;
    private static bool References(JsonElement element, ulong id)
    {
        if (element.ValueKind == JsonValueKind.Array) return element.EnumerateArray().Any(e => References(e, id));
        return element.ValueKind == JsonValueKind.Object &&
            (element.TryGetProperty("logicId", out var logic) && logic.TryGetUInt64(out ulong number) && number == id ||
             element.EnumerateObject().Any(p => References(p.Value, id)));
    }
}
