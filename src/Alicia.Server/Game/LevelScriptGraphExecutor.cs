using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed class ScriptExecutionOutput
{
    public HashSet<ulong> ShowEntityIds { get; } = [];
    public HashSet<ulong> HideEntityIds { get; } = [];
    public Dictionary<int, Dictionary<string, DynamicParameter>> UpdatedScriptProperties { get; } = [];
    public Dictionary<ulong, Dictionary<string, DynamicParameter>> UpdatedInteractiveProperties { get; } = [];
    public List<(int ScriptId, string EventName)> TriggeredServerEvents { get; } = [];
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
        public Dictionary<string, object?> HeaderLocals { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, int> LastShowListAddedCount { get; } = new(StringComparer.Ordinal);
        public Func<ulong, string, bool?>? GetEntityBool { get; init; }
        public Func<string, bool>? IsGuideCompleted { get; init; }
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
        Func<string, bool>? isGuideCompleted = null)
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
                GetEntityBool = getEntityBool,
                IsGuideCompleted = isGuideCompleted
            };

            RunMatchingHeaders(script.ScriptId, rt, headers, headerKind, ctx, propertyKey, newPropertyValue, actions, getters, output, customQueue);

            int guard = 0;
            while (customQueue.Count > 0 && guard++ < 16)
            {
                string ev = customQueue.Dequeue();
                var evCtx = new TriggerContext { EventName = ev };
                RunMatchingHeaders(script.ScriptId, rt, headers, "OnCustomEvent", evCtx, null, null, actions, getters, output, customQueue);
            }
        }
        catch { }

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
            if (nextId < 0)
                continue;

            if (!HeaderMatches(h, headerKind, hid, ctx, propertyKey, newPropertyValue, rt, getters))
                continue;

            if (h.TryGetProperty("_validate", out var valEl) && !EvalBoolParam(valEl, rt, getters, ctx))
                continue;

            int steps = 0;
            WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
        }
    }

    private static bool HeaderMatches(
        JsonElement h,
        string headerKind,
        int hid,
        TriggerContext ctx,
        string? propertyKey,
        DynamicParameter? newPropertyValue,
        ScriptRuntimeState rt,
        Dictionary<int, JsonElement> getters)
    {
        switch (headerKind)
        {
            case "OnCustomEvent":
            {
                string expected = ReadStringParam(h, "_eventKey", rt, getters, ctx);
                return string.Equals(expected, ctx.EventName, StringComparison.Ordinal);
            }
            case "OnAnyEntityDie":
            {
                bool wantMonster = !h.TryGetProperty("_isMonster", out var mEl) || EvalBoolParam(mEl, rt, getters, ctx);
                if (wantMonster && !ctx.IsMonster) return false;
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_entity"] = ctx.EntityId;
                return true;
            }
            case "OnEntityDie":
            case "OnSpecificEntityDie":
            {
                ulong target = ReadEntityIdParam(h, "_targetEntity");
                return target == 0 || target == ctx.EntityId;
            }
            case "OnGuideGroupComplete":
            {
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_guideId"] = ctx.GuideGroupId ?? string.Empty;
                return true;
            }
            case "OnPropertyChanged":
            {
                ulong target = ReadEntityIdParam(h, "_targetEntity");
                if (target != 0 && target != ctx.EntityId) return false;
                if (target == 0 && !MatchesTargetEntityList(h, ctx.EntityId)) return false;
                string key0 = h.TryGetProperty("_propertyPath", out var pp) &&
                              pp.TryGetProperty("constValue", out var cv) &&
                              cv.TryGetProperty("key0", out var k0)
                    ? k0.GetString() ?? string.Empty
                    : string.Empty;
                if (!string.IsNullOrEmpty(key0) && !string.Equals(key0, propertyKey, StringComparison.Ordinal))
                    return false;
                if (hid >= 0)
                    ctx.HeaderLocals[$"${hid}@_value"] = newPropertyValue != null && LevelScriptManager.IsBoolTrue(newPropertyValue);
                return true;
            }
            default:
                return true;
        }
    }

    private static void WalkAction(
        int scriptId,
        ScriptRuntimeState rt,
        int actionId,
        Dictionary<int, JsonElement> actions,
        Dictionary<int, JsonElement> getters,
        TriggerContext ctx,
        ScriptExecutionOutput output,
        Queue<string> customQueue,
        ref int steps)
    {
        if (actionId < 0 || steps >= MaxVisitedPerTrigger || !actions.TryGetValue(actionId, out var a))
            return;

        steps++;
        string type = ShortType(a);
        int nextId = a.TryGetProperty("_nextID", out var nEl) ? nEl.GetInt32() : -1;

        // Client-driven blocking nodes: stop server graph traversal and await client property update
        if (type is "PlayFmvAction" or "PlayCutsceneAction" or "MainCharMoveTo" or "StartDialogAction" or "ShowUIReadingPopPanel")
            return;

        if (type == "WaitForSeconds")
        {
            double secs = ReadFloatParam(a, "_seconds");
            if (secs >= 5.0)
                return;
            WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
            return;
        }

        switch (type)
        {
            case "Branch":
            case "Split":
            case "Split2Action":
            case "Split3Action":
                if (a.TryGetProperty("_idList", out var idList) && idList.ValueKind == JsonValueKind.Array)
                {
                    foreach (var child in idList.EnumerateArray())
                        WalkAction(scriptId, rt, child.GetInt32(), actions, getters, ctx, output, customQueue, ref steps);
                }
                break;

            case "CheckBoolIfTrue":
                if (a.TryGetProperty("_value", out var bt) && EvalBoolParam(bt, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "CheckBoolIfFalse":
                if (a.TryGetProperty("_value", out var bf) && !EvalBoolParam(bf, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "IfElseAction":
            {
                bool cond = a.TryGetProperty("_condition", out var cEl) && EvalBoolParam(cEl, rt, getters, ctx);
                int branch = cond
                    ? (a.TryGetProperty("_onTrueID", out var tEl) ? tEl.GetInt32() : -1)
                    : (a.TryGetProperty("_onFalseID", out var fEl) ? fEl.GetInt32() : -1);
                WalkAction(scriptId, rt, branch, actions, getters, ctx, output, customQueue, ref steps);
                break;
            }

            case "SwitchInt":
            {
                long val = a.TryGetProperty("_value", out var vEl) ? EvalIntParam(vEl, rt, getters, ctx) : 0;
                int branch = a.TryGetProperty("_defaultID", out var defEl) ? defEl.GetInt32() : -1;
                if (a.TryGetProperty("_caseValueList", out var cv) &&
                    a.TryGetProperty("_caseIDList", out var ci) &&
                    cv.ValueKind == JsonValueKind.Array && ci.ValueKind == JsonValueKind.Array)
                {
                    int len = Math.Min(cv.GetArrayLength(), ci.GetArrayLength());
                    for (int i = 0; i < len; i++)
                    {
                        if (cv[i].GetInt64() == val) { branch = ci[i].GetInt32(); break; }
                    }
                }
                if (branch > 0)
                    WalkAction(scriptId, rt, branch, actions, getters, ctx, output, customQueue, ref steps);
                break;
            }

            case "ShowEntity":
            {
                ulong tid = ReadEntityIdParam(a, "_target");
                if (tid > 0 && rt.SpawnedEntityIds.Add(tid)) output.ShowEntityIds.Add(tid);
                break;
            }

            case "ShowEntityList":
            {
                if (a.TryGetProperty("_targetList", out var tlEl) &&
                    tlEl.TryGetProperty("path", out var pathEl) &&
                    pathEl.GetString() is string listKey &&
                    rt.EntityLists.TryGetValue(listKey, out var ids))
                {
                    int added = 0;
                    foreach (ulong id in ids)
                    {
                        if (rt.SpawnedEntityIds.Add(id))
                        {
                            output.ShowEntityIds.Add(id);
                            added++;
                        }
                    }
                    ctx.LastShowListAddedCount[listKey] = added;
                }
                break;
            }

            case "HideEntity":
            case "DestroyEntity":
            {
                ulong tid = ReadEntityIdParam(a, "_target");
                if (tid > 0) output.HideEntityIds.Add(tid);
                break;
            }

            case "SetBool":
            case "BlackboardSetBool":
            {
                if (a.TryGetProperty("_key", out var kEl) && a.TryGetProperty("_value", out var vEl))
                {
                    bool val = EvalBoolParam(vEl, rt, getters, ctx);
                    WriteVariable(scriptId, rt, kEl, MakeBoolParam(val), type == "BlackboardSetBool", output);
                }
                break;
            }

            case "SetInt":
            case "BlackboardSetInt":
            case "SetIntIncrease":
            case "BlackboardSetIntIncrease":
            case "BlackboardSetIntInc":
            {
                if (a.TryGetProperty("_key", out var kEl) && a.TryGetProperty("_value", out var vEl))
                {
                    long delta = EvalIntParam(vEl, rt, getters, ctx);
                    bool isInc = type.Contains("Inc", StringComparison.Ordinal);
                    long cur = isInc ? ReadVariableInt(rt, kEl) : 0;
                    WriteVariable(scriptId, rt, kEl, MakeIntParam(cur + delta), type.StartsWith("Blackboard", StringComparison.Ordinal), output);
                }
                break;
            }

            case "SetTargetPropertyBool":
            {
                ulong tid = ReadEntityIdParam(a, "_target");
                string propKey = a.TryGetProperty("_path", out var pEl) &&
                                 pEl.TryGetProperty("constValue", out var cv) &&
                                 cv.TryGetProperty("key0", out var k0)
                    ? k0.GetString() ?? string.Empty
                    : string.Empty;
                if (tid > 0 && !string.IsNullOrEmpty(propKey) && a.TryGetProperty("_value", out var vEl))
                {
                    bool val = EvalBoolParam(vEl, rt, getters, ctx);
                    if (!output.UpdatedInteractiveProperties.TryGetValue(tid, out var map))
                    {
                        map = [];
                        output.UpdatedInteractiveProperties[tid] = map;
                    }
                    map[propKey] = MakeBoolParam(val);
                }
                break;
            }

            case "RaiseScriptEvent":
            {
                string evKey = ReadStringParam(a, "_eventKey", rt, getters, ctx);
                if (!string.IsNullOrEmpty(evKey)) customQueue.Enqueue(evKey);
                break;
            }

            case "TriggerServerEvent":
            {
                string evName = ReadStringParam(a, "_eventName", rt, getters, ctx);
                if (!string.IsNullOrEmpty(evName))
                    output.TriggeredServerEvents.Add((scriptId, evName));
                break;
            }
        }

        WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
    }
}
