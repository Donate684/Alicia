using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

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
    public List<string> RaisedLevelEvents { get; } = [];
    public List<ScriptTraceEntry> Trace { get; } = [];
    public HashSet<string> UnlockedPrtsIds { get; } = new(StringComparer.Ordinal);
    public List<PendingScriptContinuation> ScheduledContinuations { get; } = [];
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
        public string SceneName { get; init; } = string.Empty;
        public long UtcNowMs { get; init; }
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
        public ScriptGraphNativeCombat? NativeCombat { get; init; }
    }

    public static void InitializeBlackboard(LvLevelScript script, ScriptRuntimeState rt)
    {
        if (rt.BlackboardInitialized || string.IsNullOrEmpty(script.EmbeddedActionMap))
            return;
        rt.BlackboardInitialized = true;

        var graph = script.GetParsedGraph();
        if (graph == null || graph.ParseError != null)
            return;

        foreach (var entry in graph.EntityListDefaults)
            rt.EntityLists[entry.Key] = [.. entry.Ids];

        foreach (var entry in graph.BlackboardDefaults)
            rt.Blackboard.TryAdd(entry.Key, ParsedLevelScriptGraph.CloneParameter(entry.Value));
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
        bool isCharacterDeath = false,
        string sceneName = "",
        long? utcNowMs = null)
    {
        var output = new ScriptExecutionOutput();
        if (string.IsNullOrEmpty(script.EmbeddedActionMap))
            return output;

        // The native puzzle graphs own the platform and box reset timing.
        // Mirroring their short waits server-side releases switches mid-cycle.
        if (JumpRiftLifts.OwnsTrigger(sceneName, script.ScriptId, headerKind) ||
            PuzzleRiftStartup.OwnsPlatformTrigger(sceneName, script.ScriptId, headerKind) ||
            (sceneName == PuzzleRiftStartup.BoxScene && script.ScriptId == 2 && headerKind == "OnPropertyChanged"))
            return output;

        InitializeBlackboard(script, rt);
        long nowMs = utcNowMs ?? DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();

        try
        {
            var graph = script.GetParsedGraph();
            if (graph == null)
                return output;
            if (graph.ParseError != null)
            {
                output.Trace.Add(new ScriptTraceEntry(script.ScriptId, headerKind, -1, "graph", "error", graph.ParseError));
                return output;
            }
            if (!graph.HasDataMap)
                return output;

            // This hazard reads the native main character's HP and applies local damage.
            // The client reports the resulting squad HP through CsCharSetBattleInfo.
            if (sceneName == "map01_lv001" && script.ScriptId == 20008 && headerKind == "OnScriptActive")
            {
                output.Trace.Add(new(script.ScriptId, headerKind, 0, headerKind, "client-owned",
                    "The native hazard graph owns the HP threshold and damage."));
                return output;
            }

            if (headerKind == "OnScriptStart" && script.StartShapeList.Count > 0 && graph.HasHeader("OnScriptStart"))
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
            if (!graph.DataMap.TryGetProperty("headerList", out var hl) || hl.ValueKind != JsonValueKind.Array ||
                !graph.DataMap.TryGetProperty("actionList", out var al) || al.ValueKind != JsonValueKind.Array)
                return output;

            var headers = graph.Headers;
            var actions = graph.ActionsById;
            var getters = graph.GettersById;
            var customQueue = new Queue<string>();

            var ctx = new TriggerContext
            {
                SceneName = sceneName,
                UtcNowMs = nowMs,
                EventName = eventName,
                GuideGroupId = guideGroupId,
                EntityId = entityId,
                IsMonster = isMonster,
                IsCharacterDeath = isCharacterDeath,
                GetEntityBool = getEntityBool,
                IsGuideCompleted = isGuideCompleted, State = stateContext, StateEvent = stateEvent,
                Output = output, ScriptId = script.ScriptId, NativeCombat = ScriptGraphNativeCombat.For(graph)
            };

            RunMatchingHeaders(script.ScriptId, rt, headers, headerKind, ctx, propertyKey, newPropertyValue, actions, getters, output, customQueue);
            DrainCustomEvents(script.ScriptId, sceneName, nowMs, rt, headers, actions, getters, stateContext, getEntityBool, isGuideCompleted, output, customQueue, ctx);
        }
        catch (Exception ex)
        {
            var entry = new ScriptTraceEntry(script.ScriptId, headerKind, -1, "graph", "error", ex.Message);
            if (output.Trace.Count < 256) output.Trace.Add(entry);
            else output.Trace[^1] = entry;
        }

        return output;
    }

    public static ScriptExecutionOutput ResumeContinuation(
        LvLevelScript script,
        ScriptRuntimeState rt,
        PendingScriptContinuation pending,
        ScriptStateContext? stateContext = null,
        long? utcNowMs = null,
        Func<ulong, string, bool?>? getEntityBool = null,
        Func<string, bool>? isGuideCompleted = null)
    {
        var output = new ScriptExecutionOutput();
        if (string.IsNullOrEmpty(script.EmbeddedActionMap))
            return output;

        InitializeBlackboard(script, rt);
        long nowMs = utcNowMs ?? DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();

        try
        {
            var graph = script.GetParsedGraph();
            if (graph == null || graph.ParseError != null || !graph.HasDataMap)
                return output;

            var ctx = new TriggerContext
            {
                SceneName = pending.SceneName,
                UtcNowMs = nowMs,
                GetEntityBool = getEntityBool,
                IsGuideCompleted = isGuideCompleted,
                State = stateContext,
                Output = output,
                ScriptId = script.ScriptId,
                Header = pending.HeaderKind,
                NativeCombat = ScriptGraphNativeCombat.For(graph)
            };
            RestoreHeaderLocals(pending.HeaderLocals, ctx.HeaderLocals);

            var customQueue = new Queue<string>();
            int steps = Math.Max(0, MaxVisitedPerTrigger - pending.RemainingSteps);
            Record(ctx, pending.WaitNodeId, "WaitForSeconds", "resumed", $"Resumed continuation at node={pending.NextActionId}.");
            try
            {
                WalkAction(script.ScriptId, rt, pending.NextActionId, graph.ActionsById, graph.GettersById, ctx, output, customQueue, ref steps);
                DrainCustomEvents(script.ScriptId, pending.SceneName, nowMs, rt, graph.Headers, graph.ActionsById, graph.GettersById,
                    stateContext, getEntityBool, isGuideCompleted, output, customQueue, ctx);
            }
            catch (ScriptEvaluationException ex)
            {
                Record(ctx, pending.NextActionId, "WaitForSeconds", "blocked", ex.Message);
            }
        }
        catch (Exception ex)
        {
            var entry = new ScriptTraceEntry(script.ScriptId, pending.HeaderKind, pending.NextActionId, "graph", "error", ex.Message);
            if (output.Trace.Count < 256) output.Trace.Add(entry);
            else output.Trace[^1] = entry;
        }

        return output;
    }

    private static void DrainCustomEvents(
        int scriptId,
        string sceneName,
        long nowMs,
        ScriptRuntimeState rt,
        IReadOnlyList<ParsedScriptNode> headers,
        IReadOnlyDictionary<int, JsonElement> actions,
        IReadOnlyDictionary<int, JsonElement> getters,
        ScriptStateContext? stateContext,
        Func<ulong, string, bool?>? getEntityBool,
        Func<string, bool>? isGuideCompleted,
        ScriptExecutionOutput output,
        Queue<string> customQueue,
        TriggerContext guardCtx)
    {
        int guard = 0;
        while (customQueue.Count > 0 && guard++ < 16)
        {
            string ev = customQueue.Dequeue();
            var evCtx = new TriggerContext
            {
                SceneName = sceneName,
                UtcNowMs = nowMs,
                EventName = ev,
                State = stateContext,
                Output = output,
                ScriptId = scriptId,
                GetEntityBool = getEntityBool,
                IsGuideCompleted = isGuideCompleted,
                NativeCombat = guardCtx.NativeCombat
            };
            RunMatchingHeaders(scriptId, rt, headers, "OnCustomEvent", evCtx, null, null, actions, getters, output, customQueue);
        }
        if (customQueue.Count > 0) Record(guardCtx, -1, "OnCustomEvent", "blocked", "Custom event budget exceeded.");
    }

    private static Dictionary<string, ScriptLocalValue>? CaptureHeaderLocals(Dictionary<string, object?> locals)
    {
        if (locals.Count == 0) return null;
        var captured = new Dictionary<string, ScriptLocalValue>(StringComparer.Ordinal);
        foreach (var (key, val) in locals)
        {
            captured[key] = val switch
            {
                string s => new ScriptLocalValue("string", StringValue: s),
                long l => new ScriptLocalValue("long", IntValue: l),
                ulong u => new ScriptLocalValue("ulong", EntityIdValue: u),
                bool b => new ScriptLocalValue("bool", BoolValue: b),
                _ => new ScriptLocalValue("null")
            };
        }
        return captured;
    }

    private static void RestoreHeaderLocals(Dictionary<string, ScriptLocalValue>? source, Dictionary<string, object?> target)
    {
        if (source == null) return;
        foreach (var (key, val) in source)
        {
            target[key] = val.Kind switch
            {
                "string" => val.StringValue,
                "long" => val.IntValue ?? 0L,
                "ulong" => val.EntityIdValue ?? 0UL,
                "bool" => val.BoolValue ?? false,
                _ => null
            };
        }
    }

    private static void RunMatchingHeaders(
        int scriptId,
        ScriptRuntimeState rt,
        IReadOnlyList<ParsedScriptNode> headers,
        string headerKind,
        TriggerContext ctx,
        string? propertyKey,
        DynamicParameter? newPropertyValue,
        IReadOnlyDictionary<int, JsonElement> actions,
        IReadOnlyDictionary<int, JsonElement> getters,
        ScriptExecutionOutput output,
        Queue<string> customQueue)
    {
        foreach (var hNode in headers)
        {
            if (!string.Equals(hNode.Type, headerKind, StringComparison.Ordinal))
                continue;

            var h = hNode.Element;
            int hid = hNode.Id;
            int nextId = hNode.NextId;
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
