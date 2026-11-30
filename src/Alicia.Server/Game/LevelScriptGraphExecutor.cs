using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record VisibilityRequestOrigin(int ScriptId, string Header, int NodeId);

public sealed class ScriptExecutionOutput
{
    public void ShowEntity(ulong id, VisibilityRequestOrigin? origin = null)
    { HideEntityIds.Remove(id); ShowEntityIds.Add(id); SetOrigin(id, origin); }
    public void HideEntity(ulong id, VisibilityRequestOrigin? origin = null)
    { ShowEntityIds.Remove(id); HideEntityIds.Add(id); SetOrigin(id, origin); }
    private void SetOrigin(ulong id, VisibilityRequestOrigin? origin)
    { if (origin == null) VisibilityOrigins.Remove(id); else VisibilityOrigins[id] = origin; }
    public Dictionary<ulong, VisibilityRequestOrigin> VisibilityOrigins { get; } = [];
    public HashSet<ulong> ResetEntityIds { get; } = [];
    public HashSet<ulong> ShowEntityIds { get; } = [];
    public HashSet<ulong> HideEntityIds { get; } = [];
    public Dictionary<int, Dictionary<string, DynamicParameter>> UpdatedScriptProperties { get; } = [];
    public Dictionary<ulong, Dictionary<string, DynamicParameter>> UpdatedInteractiveProperties { get; } = [];
    public Dictionary<ulong, NpcTransform> NpcTransforms { get; } = [];
    public List<(int ScriptId, string EventName)> TriggeredServerEvents { get; } = [];
    public List<ScriptTraceEntry> Trace { get; } = [];
    public HashSet<string> UnlockedPrtsIds { get; } = new(StringComparer.Ordinal);
}

/// <summary>
/// Universal action-graph interpreter for LvLevelScript.EmbeddedActionMap.
/// Executes script headers (OnScriptStart, OnScriptActive, OnCustomEvent, OnAnyEntityDie,
/// OnGuideGroupComplete, OnPropertyChanged) and traverses control-flow/blackboard/entity actions.
/// </summary>
public static partial class LevelScriptGraphExecutor
{
    private const int MaxVisitedPerTrigger = 128;

    private sealed class TriggerContext
    {
        public string? EventName { get; init; }
        public string? GuideGroupId { get; init; }
        public ulong EntityId { get; init; }
        public bool IsMonster { get; init; }
        public bool IsCharacterDeath { get; init; }
        public Dictionary<string, object?> HeaderLocals { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, int> LastShowListAddedCount { get; } = new(StringComparer.Ordinal);
        public Func<ulong, string, bool?>? GetEntityBool { get; init; }
        public Func<string, bool>? IsGuideCompleted { get; init; }
        public ScriptStateContext? State { get; init; }
        public ScriptStateEvent? StateEvent { get; init; }
        public ScriptExecutionOutput Output { get; init; } = new();
        public int ScriptId { get; init; }
        public string Header { get; set; } = string.Empty;
        public int Evaluations { get; set; }
    }

    public static void InitializeBlackboard(LvLevelScript script, ScriptRuntimeState rt)
    {
        if (rt.BlackboardInitialized || string.IsNullOrEmpty(script.EmbeddedActionMap))
            return;
        rt.BlackboardInitialized = true;

        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            if (!doc.RootElement.TryGetProperty("paramBlackboard", out var pbb) ||
                !pbb.TryGetProperty("value", out var arr) ||
                arr.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var entry in arr.EnumerateArray())
            {
                string key = entry.TryGetProperty("key", out var kEl) ? kEl.GetString() ?? string.Empty : string.Empty;
                if (string.IsNullOrEmpty(key) || !entry.TryGetProperty("value", out var vEl))
                    continue;

                int realType = vEl.TryGetProperty("type", out var tEl) ? tEl.GetInt32() : 0;
                if (realType == 14 && vEl.TryGetProperty("valueArray", out var vArr) && vArr.ValueKind == JsonValueKind.Array)
                {
                    var ids = new List<ulong>();
                    foreach (var item in vArr.EnumerateArray())
                    {
                        if (item.TryGetProperty("valueBit64", out var bit) && bit.TryGetInt64(out long raw) && raw > 0)
                            ids.Add((ulong)raw);
                    }
                    rt.EntityLists[key] = ids;
                    continue;
                }

                var param = ParseBlackboardParam(realType, vEl);
                rt.Blackboard.TryAdd(key, param);
            }
        }
        catch { }
    }

    public static ScriptExecutionOutput ExecuteTrigger(
        LvLevelScript script,
        ScriptRuntimeState rt,
        string headerKind,
        string? eventName = null,
        string? guideGroupId = null,
        ulong entityId = 0,
        bool isMonster = false,
        string? propertyKey = null,
        DynamicParameter? newPropertyValue = null,
        Func<ulong, string, bool?>? getEntityBool = null,
        Func<string, bool>? isGuideCompleted = null,
        ScriptStateContext? stateContext = null,
        ScriptStateEvent? stateEvent = null,
        Vector? playerPosition = null,
        bool isCharacterDeath = false)
    {
        var output = new ScriptExecutionOutput();
        if (string.IsNullOrEmpty(script.EmbeddedActionMap))
            return output;

        InitializeBlackboard(script, rt);

        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap))
                return output;

            var headers = dataMap.TryGetProperty("headerList", out var hl) && hl.ValueKind == JsonValueKind.Array ? hl : default;
            if (headerKind == "OnScriptStart" && script.StartShapeList.Count > 0 &&
                headers.ValueKind == JsonValueKind.Array && headers.EnumerateArray().Any(h => ShortType(h) == "OnScriptStart"))
            {
                var position = playerPosition ?? stateContext?.PlayerPosition?.Invoke();
                if (position == null || !script.StartShapeList.Any(s => LevelScriptManager.ShapeContains(s, position)))
                {
                    rt.InitialStartExecuted = false;
                    output.Trace.Add(new(script.ScriptId, headerKind, -1, "spatial-start", "deferred", "Awaiting original StartShape; ActiveShape alone only prepares the script."));
                    return output;
                }
                rt.InitialStartExecuted = true;
            }
            var actionsEl = dataMap.TryGetProperty("actionList", out var al) && al.ValueKind == JsonValueKind.Array ? al : default;
            var gettersEl = dataMap.TryGetProperty("getterList", out var gl) && gl.ValueKind == JsonValueKind.Array ? gl : default;
            if (headers.ValueKind != JsonValueKind.Array || actionsEl.ValueKind != JsonValueKind.Array)
                return output;

            var actions = IndexById(actionsEl, "_ID");
            var getters = gettersEl.ValueKind == JsonValueKind.Array ? IndexById(gettersEl, "_id", "_ID") : [];
            var customQueue = new Queue<string>();

            var ctx = new TriggerContext
            {
                EventName = eventName,
                GuideGroupId = guideGroupId,
                EntityId = entityId,
                IsMonster = isMonster,
                IsCharacterDeath = isCharacterDeath,
                GetEntityBool = getEntityBool,
                IsGuideCompleted = isGuideCompleted, State = stateContext, StateEvent = stateEvent,
                Output = output, ScriptId = script.ScriptId
            };

            RunMatchingHeaders(script.ScriptId, rt, headers, headerKind, ctx, propertyKey, newPropertyValue, actions, getters, output, customQueue);

            int guard = 0;
            while (customQueue.Count > 0 && guard++ < 16)
            {
                string ev = customQueue.Dequeue();
                var evCtx = new TriggerContext { EventName = ev, State = stateContext, Output = output,
                    ScriptId = script.ScriptId, GetEntityBool = getEntityBool, IsGuideCompleted = isGuideCompleted };
                RunMatchingHeaders(script.ScriptId, rt, headers, "OnCustomEvent", evCtx, null, null, actions, getters, output, customQueue);
            }
            if (customQueue.Count > 0) Record(ctx, -1, "OnCustomEvent", "blocked", "Custom event budget exceeded.");
        }
        catch (Exception ex)
        {
            var entry = new ScriptTraceEntry(script.ScriptId, headerKind, -1, "graph", "error", ex.Message);
            if (output.Trace.Count < 256) output.Trace.Add(entry);
            else output.Trace[^1] = entry;
        }

        return output;
    }

    private static void RunMatchingHeaders(
        int scriptId,
        ScriptRuntimeState rt,
        JsonElement headers,
        string headerKind,
        TriggerContext ctx,
        string? propertyKey,
        DynamicParameter? newPropertyValue,
        Dictionary<int, JsonElement> actions,
        Dictionary<int, JsonElement> getters,
        ScriptExecutionOutput output,
        Queue<string> customQueue)
    {
        foreach (var h in headers.EnumerateArray())
        {
            string typeName = ShortType(h);
            if (!string.Equals(typeName, headerKind, StringComparison.Ordinal))
                continue;

            int hid = h.TryGetProperty("_ID", out var idEl) ? idEl.GetInt32() : -1;
            int nextId = h.TryGetProperty("_nextID", out var nEl) ? nEl.GetInt32() : -1;
            ctx.Header = headerKind;
            ctx.Evaluations = 0;
            ctx.HeaderLocals.Clear();
            try
            {
                if (!HeaderMatches(h, headerKind, hid, ctx, propertyKey, newPropertyValue, rt, getters))
                    continue;

                if (h.TryGetProperty("_validate", out var valEl) && !EvalBoolParam(valEl, rt, getters, ctx))
                {
                    Record(ctx, hid, headerKind, "condition", "Header validation returned false.");
                    continue;
                }

                Record(ctx, hid, headerKind, "matched", ctx.StateEvent is { } ev ? $"id={ev.Id} newState={ev.NewState} succeedId={ev.SucceedId}" : ctx.EventName ?? string.Empty);
                int steps = 0;
                WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
            }
            catch (ScriptEvaluationException ex)
            {
                Record(ctx, hid, headerKind, "blocked", ex.Message);
            }
        }
    }

}
