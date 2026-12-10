using System.Runtime.CompilerServices;
using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Recognizes reviewed native effects by data flow, independently of scene or node numbering.</summary>
internal sealed class ScriptGraphNativeCombat
{
    private static readonly ConditionalWeakTable<ParsedLevelScriptGraph, ScriptGraphNativeCombat> Plans = new();
    private static readonly HashSet<string> ReviewedBuffs = new(StringComparer.Ordinal)
    {
        "buff_common_undeadable", "buff_dung_healhp", "buff_dung_healhp_no_fx_no_sfx",
        "buff_common_atkup", "buff_common_maxhpup", "buff_dung_maxpoisesetone", "buff_common_maxpoiseadd",
        "buff_common_energy_shard_efficiency_up", "buff_common_ratiodamage", "buff_common_invincible",
        "buff_chr_0003_endmin_wind_move", "buff_common_full_immune"
    };
    private readonly HashSet<int> _combat = [];
    private readonly HashSet<int> _npcLoops = [];

    internal bool OwnsCombat(int id) => _combat.Contains(id);
    internal bool OwnsNpcLoop(int id) => _npcLoops.Contains(id);
    internal static ScriptGraphNativeCombat For(ParsedLevelScriptGraph graph) => Plans.GetValue(graph, Analyze);

    private static ScriptGraphNativeCombat Analyze(ParsedLevelScriptGraph graph)
    {
        var plan = new ScriptGraphNativeCombat();
        if (graph.ParseError != null || ConflictingNodes(graph.Actions) || ConflictingNodes(graph.Getters)) return plan;
        var actions = graph.ActionsById;
        var handles = new Dictionary<string, int>(StringComparer.Ordinal);
        var contexts = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (id, action) in actions)
        {
            string type = Type(action);
            if (type == "RepeatAction" && action.TryGetProperty("_doID", out var bodyId) &&
                bodyId.TryGetInt32(out int body) && actions.TryGetValue(body, out var npc) &&
                Type(npc) == "NpcSetCanTalk" && Next(npc) < 0)
                plan._npcLoops.Add(id);

            if (type is not ("AddBuffToTarget" or "AddBuffsToTargetSelves") ||
                !ReviewedBuffs.Contains(LiteralString(action, "_buffId")) ||
                LiteralBool(action, "_useBlackboard") is not bool useContext)
                continue;
            string handleField = type == "AddBuffToTarget" ? "_buff" : "_buffs";
            string targetField = type == "AddBuffToTarget" ? "_target" : "_targets";
            if (!action.TryGetProperty(targetField, out var target) || !ValidTarget(target, graph) ||
                !action.TryGetProperty(handleField, out var handleOutput) ||
                !handleOutput.TryGetProperty("paramTarget", out var destination) ||
                destination.ValueKind != JsonValueKind.Number) continue;
            string handlePath = Path(action, handleField);
            bool validHandle = destination.GetInt32() switch
            {
                0 => handlePath == $"${id}@{handleField}",
                1 => !string.IsNullOrEmpty(handlePath),
                _ => false
            };
            if (!validHandle) continue;
            string context = LiteralString(action, "_blackboardKey");
            if (useContext && string.IsNullOrEmpty(context)) continue;
            plan._combat.Add(id);
            handles.TryAdd(handlePath, id);
            if (useContext) contexts.Add(context);
        }

        foreach (var (id, action) in actions)
        {
            string type = Type(action);
            string field = type == "FinishBuff" ? "_buff" : "_buffs";
            if (type is "FinishBuff" or "FinishBuffs" && HasSource(action, field, 1) &&
                handles.TryGetValue(Path(action, field), out int producer) &&
                Type(actions[producer]) == (type == "FinishBuff" ? "AddBuffToTarget" : "AddBuffsToTargetSelves"))
                plan._combat.Add(id);
        }

        // A local context is safe to omit only when every consumer is a reviewed
        // native buff. Gameplay getters or unrecognized consumers retain diagnostics.
        foreach (string context in contexts)
        {
            var setters = actions.Where(kv => Type(kv.Value) == "SetFloat" &&
                Path(kv.Value, "_key").StartsWith(context + ".", StringComparison.Ordinal) &&
                HasNativeContextSource(kv.Value) && HasFiniteLiteralFloat(kv.Value)).Select(kv => kv.Key).ToHashSet();
            bool conflict = actions.Any(kv =>
                LiteralString(kv.Value, "_blackboardKey") == context &&
                LiteralBool(kv.Value, "_useBlackboard") != false && !plan._combat.Contains(kv.Key));
            if (conflict || graph.Headers.Any(n => ReadsContext(n.Element, context)) ||
                graph.Getters.Any(n => ReadsContext(n.Element, context)) ||
                actions.Any(kv => ReadsContext(kv.Value, context, setters.Contains(kv.Key) ? "_key" : null)))
                continue;
            plan._combat.UnionWith(setters);
            foreach (var (id, action) in actions)
                if (Type(action) == "PrepareSubBlackboard" && LiteralString(action, "_contextKey") == context)
                    plan._combat.Add(id);
        }

        // Only a terminal, exclusively reached buff-lifetime wait belongs to the
        // client. A shared wait or one leading to a server effect keeps its timing.
        foreach (var (handle, producer) in handles)
        {
            if (!actions.TryGetValue(Next(actions[producer]), out var wait) ||
                Type(wait) is not ("WaitForSeconds" or "WaitForOneFrame") ||
                !actions.TryGetValue(Next(wait), out var finish) ||
                !plan._combat.Contains(Id(finish)) || Next(finish) >= 0 ||
                (Path(finish, "_buffs") != handle && Path(finish, "_buff") != handle) ||
                graph.Headers.Concat(graph.Getters).Any(n => ContainsPath(n.Element, handle)) ||
                actions.Any(kv => kv.Key != producer && kv.Key != Id(finish) && ContainsPath(kv.Value, handle)) ||
                Incoming(graph, Id(wait)) != 1 || Incoming(graph, Id(finish)) != 1)
                continue;
            if (Type(wait) == "WaitForSeconds" && !HasFiniteLiteralFloat(wait, "_seconds")) continue;
            plan._combat.Add(Id(wait));
        }
        return plan;
    }

    private static bool ValidTarget(JsonElement target, ParsedLevelScriptGraph graph)
    {
        if (target.ValueKind != JsonValueKind.Object) return false;
        if (target.TryGetProperty("idRef", out var reference))
            return reference.ValueKind == JsonValueKind.Number && reference.TryGetInt32(out int id) && graph.GettersById.ContainsKey(id);
        if (target.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(path.GetString()))
            return target.TryGetProperty("paramSource", out var source) && source.ValueKind == JsonValueKind.Number && source.GetInt32() is 1 or 2 or 4 or 5;
        return IsLiteral(target) && target.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.Object &&
            value.TryGetProperty("logicId", out var logic) && logic.ValueKind == JsonValueKind.Number && logic.TryGetUInt64(out ulong entity) && entity > 0;
    }

    private static bool ContainsPath(JsonElement value, string path)
    {
        if (value.ValueKind == JsonValueKind.Object)
            return value.EnumerateObject().Any(p => p.Name == "path" && p.Value.ValueKind == JsonValueKind.String && p.Value.GetString() == path || ContainsPath(p.Value, path));
        if (value.ValueKind == JsonValueKind.Array) return value.EnumerateArray().Any(v => ContainsPath(v, path));
        return false;
    }

    private static bool ReadsContext(JsonElement value, string context, string? ignoredField = null)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            foreach (var p in value.EnumerateObject())
            {
                if (p.Name == ignoredField) continue;
                if (p.Name == "path" && p.Value.ValueKind == JsonValueKind.String &&
                    p.Value.GetString() is { } path &&
                    (path == context || path.StartsWith(context + ".", StringComparison.Ordinal) ||
                     path == "self_bb." + context || path.StartsWith("self_bb." + context + ".", StringComparison.Ordinal))) return true;
                if (ReadsContext(p.Value, context)) return true;
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var child in value.EnumerateArray()) if (ReadsContext(child, context)) return true;
        return false;
    }

    private static bool ConflictingNodes(IReadOnlyList<ParsedScriptNode> nodes) => nodes.GroupBy(n => n.Id)
        .Any(group => group.Select(n => n.Element.GetRawText()).Distinct(StringComparer.Ordinal).Skip(1).Any());

    private static int Incoming(ParsedLevelScriptGraph graph, int target) =>
        graph.Headers.Select(n => n.Element).Concat(graph.ActionsById.Values).Sum(node => CountEdges(node, target));

    private static int CountEdges(JsonElement node, int target)
    {
        int count = 0;
        foreach (var p in node.EnumerateObject())
        {
            if (p.Name is "_nextID" or "_doID" or "_onTrueID" or "_onFalseID" or "_oneID" or "_twoID" or "_threeID" or "_defaultID")
            { if (p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetInt32(out int id) && id == target) count++; }
            else if (p.Name is "_idList" or "_caseIDList" && p.Value.ValueKind == JsonValueKind.Array)
                count += p.Value.EnumerateArray().Count(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int id) && id == target);
        }
        return count;
    }

    private static bool HasNativeContextSource(JsonElement action) => action.GetProperty("_key").TryGetProperty("paramSource", out var source) &&
        source.ValueKind == JsonValueKind.Number && source.TryGetInt32(out int value) && value is 2 or 5;
    private static bool HasFiniteLiteralFloat(JsonElement action, string key = "_value") =>
        action.TryGetProperty(key, out var p) && IsLiteral(p) && p.TryGetProperty("constValue", out var v) &&
        v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out double number) && double.IsFinite(number) && (key != "_seconds" || number >= 0);
    private static bool IsLiteral(JsonElement p) => !p.TryGetProperty("paramSource", out var source) ||
        source.ValueKind == JsonValueKind.Number && source.TryGetInt32(out int value) && value == 0;
    private static bool HasSource(JsonElement action, string key, int expected) => action.TryGetProperty(key, out var p) &&
        p.ValueKind == JsonValueKind.Object && p.TryGetProperty("paramSource", out var s) &&
        s.ValueKind == JsonValueKind.Number && s.TryGetInt32(out int value) && value == expected;
    private static string LiteralString(JsonElement action, string key) =>
        action.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Object && IsLiteral(p) &&
        p.TryGetProperty("constValue", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
    private static bool? LiteralBool(JsonElement action, string key) =>
        action.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Object && IsLiteral(p) &&
        p.TryGetProperty("constValue", out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : null;
    private static string Path(JsonElement action, string key) =>
        action.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("path", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
    private static string Type(JsonElement action) => action.TryGetProperty("$type", out var t) ? (t.GetString() ?? "").Split(',')[0].Split('.')[^1] : "";
    private static int Id(JsonElement action) => action.GetProperty("_ID").GetInt32();
    private static int Next(JsonElement action) => action.TryGetProperty("_nextID", out var n) && n.TryGetInt32(out int id) ? id : -1;
}
