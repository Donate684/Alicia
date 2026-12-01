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
        var graphs = new Dictionary<int, ParsedLevelScriptGraph>();
        try
        {
            foreach (var script in scene.LevelScripts)
            {
                if (string.IsNullOrEmpty(script.EmbeddedActionMap))
                {
                    if (!string.IsNullOrEmpty(script.RefActionMapPath)) return changed;
                    continue;
                }
                var parsed = script.GetParsedGraph();
                if (parsed == null || parsed.ParseError != null) return changed;
                graphs[script.ScriptId] = parsed;
            }
            foreach (var script in scene.LevelScripts)
            {
                if (script.StartShapeList.Count == 0 || script.StartShapeList.Any(s => LevelScriptManager.ShapeContains(s, interest.Position)) ||
                    !runtimes.TryGetValue(script.ScriptId, out var runtime) || runtime.InitialStartExecuted ||
                    !graphs.TryGetValue(script.ScriptId, out var graph) || !graph.HasDataMap) continue;
                var initial = LevelScriptManager.ConvertProperties(script.Properties);
                // Progressed retries require the separate source-proven defeat cleanup below.
                bool initialProperties = initial.Count > 0 && initial.All(p => DynamicParameterValues.Same(runtime.Properties.GetValueOrDefault(p.Key), p.Value));
                var defeatCleanup = !initialProperties && runtime.State is LevelScriptState.Enabled or LevelScriptState.Active
                    ? SquadDefeatWalls(graph) : [];
                if (!initialProperties && defeatCleanup.Count == 0) continue;
                var on = Setters(graph, "OnScriptStart", true);
                var off = Setters(graph, "OnScriptEnd", false);
                foreach (ulong id in on.Intersect(off))
                {
                    if (!initialProperties && (!defeatCleanup.Contains(id) || !OnlyStartEnables(graph, id))) continue;
                    if (!scene.InteractivesById.TryGetValue(id, out var actor) || actor.EntityDataIdKey != "int_barrierwall_battle" ||
                        graphs.Any(g => g.Key != script.ScriptId && g.Value.ReferencedLogicIds.Contains(id))) continue;
                    var defaults = LevelScriptManager.ConvertProperties(actor.Properties);
                    if (defaults.GetValueOrDefault("is_enabled") is not { ValueType: 1 } value || value.ValueBoolList.FirstOrDefault() ||
                        !interest.TryGetInteractiveBool(id, "is_enabled", out bool enabled) || !enabled) continue;
                    planned[id] = value;
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException)
        { return changed; } // Unavailable ownership does not authorize a wall removal.
        foreach (var (id, value) in planned)
        {
            interest.UpdateInteractiveProperties(id, new Dictionary<string, Alicia.Core.Network.Packets.DynamicParameter> { ["is_enabled"] = value });
            changed.Add(id);
        }
        return changed;
    }

    // Legacy retry recovery is narrower than resetting a battle: prove the source
    // has a squad-defeat opening chain and no other header may close these walls.
    private static HashSet<ulong> SquadDefeatWalls(ParsedLevelScriptGraph graph)
    {
        var data = graph.DataMap;
        if (!data.TryGetProperty("getterList", out var getterList)) return [];
        if (!graph.Getters.Any(g => g.Type == "GetCurSquadAllDead")) return [];
        var actions = new Dictionary<int, ParsedScriptNode>(); var getters = new Dictionary<int, ParsedScriptNode>();
        foreach (var action in graph.Actions)
            if (!actions.TryAdd(action.Element.GetProperty("_ID").GetInt32(), action)) return [];
        foreach (var getter in graph.Getters)
            if (!getters.TryAdd(getter.Element.GetProperty("_ID").GetInt32(), getter)) return [];
        bool AllDeadGuaranteesTrue(JsonElement param, HashSet<int> visited)
        {
            if (!param.TryGetProperty("idRef", out var reference) || !getters.TryGetValue(reference.GetInt32(), out var getter)) return false;
            if (!visited.Add(reference.GetInt32()) || visited.Count > 256) throw new InvalidOperationException("Cyclic defeat predicate");
            return getter.Type == "GetCurSquadAllDead" || getter.Type == "BoolGetterOr" &&
                AllDeadGuaranteesTrue(getter.Element.GetProperty("_valueA"), new(visited)); // Proven short-circuit; unknown left operands cannot be bypassed.
        }
        var result = new HashSet<ulong>();
        foreach (var hNode in graph.Headers)
        {
            var header = hNode.Element;
            if (hNode.Type != "OnAnyEntityDie" || header.TryGetProperty("_validate", out _) ||
                !header.TryGetProperty("_isMonster", out var monster) ||
                !monster.TryGetProperty("paramSource", out var monsterSource) || monsterSource.GetInt32() != 0 ||
                !monster.TryGetProperty("constValue", out var monsterValue) ||
                monsterValue.ValueKind != JsonValueKind.False ||
                !actions.TryGetValue(header.GetProperty("_nextID").GetInt32(), out var branch) || branch.Type != "IfElseAction" ||
                !AllDeadGuaranteesTrue(branch.Element.GetProperty("_condition"), [])) continue;
            int id = branch.Element.GetProperty("_onTrueID").GetInt32();
            var chain = new HashSet<ulong>(); var visited = new HashSet<int>();
            while (id >= 0 && actions.TryGetValue(id, out var actionNode))
            {
                var action = actionNode.Element;
                if (!visited.Add(id) || visited.Count > 256) throw new InvalidOperationException("Cyclic defeat chain");
                if (actionNode.Type != "SetTargetPropertyBool" ||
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

    private static bool OnlyStartEnables(ParsedLevelScriptGraph graph, ulong actor)
    {
        foreach (var actionNode in graph.Actions.Where(a => References(a.Element, actor)))
        {
            var action = actionNode.Element;
            if (actionNode.Type != "SetTargetPropertyBool" ||
                action.GetProperty("_target").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("constValue").GetProperty("lengthMinusOne").GetInt32() != 0 ||
                action.GetProperty("_path").GetProperty("constValue").GetProperty("key0").GetString() != "is_enabled" ||
                action.GetProperty("_value").GetProperty("paramSource").GetInt32() != 0 ||
                action.GetProperty("_value").GetProperty("constValue").ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
        }
        return !graph.Headers.Select(h => h.Type).Distinct()
            .Where(h => h != "OnScriptStart").Any(h => Setters(graph, h, true).Contains(actor));
    }

    private static HashSet<ulong> Setters(ParsedLevelScriptGraph graph, string header, bool enabled)
    {
        var result = new HashSet<ulong>();
        var actions = graph.Actions.ToDictionary(a => a.Element.GetProperty("_ID").GetInt32());
        var pending = new Stack<int>(graph.Headers
            .Where(h => h.Type == header).Select(h => h.Element.GetProperty("_nextID").GetInt32()));
        var visited = new HashSet<int>();
        while (pending.TryPop(out int id))
        {
            if (id < 0 || !visited.Add(id)) continue;
            if (visited.Count > 256) throw new InvalidOperationException("Unbounded start graph.");
            if (!actions.TryGetValue(id, out var actionNode))
            {
                if (id == 0) continue; // Exported graphs also use the root0 reference as an empty branch.
                throw new InvalidOperationException("Unknown start graph edge.");
            }
            var action = actionNode.Element;
            if (actionNode.Type == "SetTargetPropertyBool" && action.GetProperty("_value").GetProperty("paramSource").GetInt32() == 0 &&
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

    private static bool References(JsonElement element, ulong id)
    {
        if (element.ValueKind == JsonValueKind.Array) return element.EnumerateArray().Any(e => References(e, id));
        return element.ValueKind == JsonValueKind.Object &&
            (element.TryGetProperty("logicId", out var logic) && logic.TryGetUInt64(out ulong number) && number == id ||
             element.EnumerateObject().Any(p => References(p.Value, id)));
    }
}
