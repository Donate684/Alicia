using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    private static void WalkAction(
        int scriptId,
        ScriptRuntimeState rt,
        int actionId,
        IReadOnlyDictionary<int, JsonElement> actions,
        IReadOnlyDictionary<int, JsonElement> getters,
        TriggerContext ctx,
        ScriptExecutionOutput output,
        Queue<string> customQueue,
        ref int steps)
    {
        if (actionId < 0) return;
        if (steps >= MaxVisitedPerTrigger)
        {
            Record(ctx, actionId, "action", "blocked", "Action budget exceeded (possible cycle).");
            return;
        }
        if (!actions.TryGetValue(actionId, out var a))
        {
            Record(ctx, actionId, "action", "blocked", "Missing action reference.");
            return;
        }

        steps++;
        string type = ShortType(a);
        int nextId = a.TryGetProperty("_nextID", out var nEl) ? nEl.GetInt32() : -1;

        Record(ctx, actionId, type, "action", "visited");

        // The client owns these complete presentation chains and their timing.
        if (ctx.Header == "OnServerDialogExit" &&
            (ctx.SceneName, scriptId, actionId, type) is
                ("map01_lv001", 10003, 10, "SetEnablePlayerMove") or
                ("map01_lv002", 10014, 2, "NpcPlayMontage") or
                ("map01_lv006", 120001, 4 or 14, "BlackScreenSpecAction"))
        {
            Record(ctx, actionId, type, "deferred", "The native dialog-exit sequence owns this continuation.");
            return;
        }

        // Both material checks only gate a native radio hint and its one-shot flag.
        if (ctx.Header == "OnScriptStart" &&
            (ctx.SceneName, scriptId, actionId, type) is ("map01_lv001", 40010, 1, "CheckBoolIfFalse"))
        {
            Record(ctx, actionId, type, "client-presentation", "The native resource hint reads the bag and owns its one-shot flag.");
            return;
        }

        if (ctx.NativeCombat?.OwnsCombat(actionId) == true)
        {
            Record(ctx, actionId, type, "client-combat", "Reviewed native buff/context or terminal buff lifetime.");
            WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
            return;
        }
        if (ctx.NativeCombat?.OwnsNpcLoop(actionId) == true)
        {
            Record(ctx, actionId, type, "client-owned", "The native loop applies talk state to its NPCs.");
            WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
            return;
        }

        if (type == "WaitForOneFrame" && ctx.Header == "OnCustomEvent" && ctx.EventName == "SpawnWait" &&
            actions.TryGetValue(nextId, out var afterFrame) && IsNativeWaveEvent(afterFrame))
        {
            // The client resumes this frame, then creates the authored wave through the normal RPC.
            Record(ctx, actionId, type, "deferred", "The native frame and subsequent create request own the next wave.");
            return;
        }

        if (CreditsRiftCompletionContinuation(rt, ctx, actionId, type, nextId) is int creditsNext)
        {
            WalkAction(scriptId, rt, creditsNext, actions, getters, ctx, output, customQueue, ref steps);
            return;
        }

        // Client-driven blocking nodes: stop server graph traversal and await client property update
        if (ScriptGraphCapabilities.Boundaries.Contains(type))
        {
            Record(ctx, actionId, type, "deferred", "Client-owned blocking action.");
            return;
        }

        if (type == "TeleportToPosition" && (nextId < 0 ||
            ctx.SceneName == "map01_lv005" && scriptId == 100025 &&
            ctx.Header == "OnCustomEvent" && ctx.EventName == "startDlgQ3" && actionId == 22))
        {
            Record(ctx, actionId, type, "deferred", nextId < 0
                ? "Client-owned terminal teleport."
                : "The native transition requests teleport before starting its dialog.");
            return;
        }

        if (type == "WhileAction" &&
            ((ctx.SceneName == "map01_lv005" && scriptId == 100022 &&
              ctx.Header == "OnCustomEvent" && (ctx.EventName, actionId) is ("beforeTalk", 1) or ("afterTalk", 20)) ||
             (ctx.SceneName == "map01_lv001" && scriptId == 10008 &&
              ctx.Header == "OnCustomEvent" && ctx.EventName == "AndreaRadio" && actionId == 21)))
        {
            // Voice loops depend on native dialog lifecycle, actor visibility and waits.
            Record(ctx, actionId, type, "client-presentation", "The native graph runs this ambient voice loop.");
            return;
        }

        if (ScriptGraphCapabilities.ClientInputActions.Contains(type))
        {
            Record(ctx, actionId, type, "client-input", "The native graph controls local player input.");
            WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
            return;
        }

        if (type == "WaitForSeconds")
        {
            double secs = ReadFloatParam(a, "_seconds", rt, getters, ctx);
            // This mixed camera/gate intro must keep its authored short delays;
            // otherwise it closes all gates and completes PlayCamera on arrival.
            bool exactIntroWait = ctx.SceneName == "map01_dg010" && scriptId == 15 &&
                double.IsFinite(secs) && secs >= 0;
            if (!double.IsFinite(secs) || secs < 5.0 && !exactIntroWait)
            {
                // Keep short/non-positive delays (< 5s) synchronous for compatibility with existing flows.
                Record(ctx, actionId, type, "approximate", "Short delay (< 5s) executed immediately.");
                WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;
            }

            if (nextId < 0)
            {
                Record(ctx, actionId, type, "deferred", "WaitForSeconds >= 5s has no continuation target.");
                return;
            }

            long delayMs = Math.Clamp((long)Math.Round(secs * 1000.0), exactIntroWait ? 0L : 5000L, 3_600_000L);
            long dueUtcMs = ctx.UtcNowMs + delayMs;
            output.ScheduledContinuations.Add(new PendingScriptContinuation(
                ctx.SceneName,
                scriptId,
                nextId,
                dueUtcMs,
                ctx.Header,
                CaptureHeaderLocals(ctx.HeaderLocals),
                actionId,
                Math.Max(0, MaxVisitedPerTrigger - steps)));
            Record(ctx, actionId, type, "scheduled", $"Scheduled continuation node={nextId} after {secs:0.##}s (due={dueUtcMs}).");
            return;
        }

        switch (type)
        {
            case "SpawnTempEntity" when ctx.SceneName == GameServer.DexascoScene && scriptId == GameServer.DexascoScript &&
                ctx.Header == "OnScriptStart" && actionId is >= 3 and <= 6 && GameServer.IsDexascoWall(LiteralEntityId(a, "_entity")):
                Record(ctx, actionId, type, "deferred", "The client requests the temporary arena wall through CsSceneSpawnInteractive.");
                break;
            case "SetBool" when ctx.SceneName == "map01_lv005" && scriptId == 100028 &&
                ctx.Header == "OnScriptStart" && actionId == 2:
                // The native OnScriptStart reads and sets isDone before playing the timeline.
                // Publishing true here can take the client's already-played branch.
                Record(ctx, actionId, type, "deferred", "The native timeline owns its one-shot start flag.");
                return;
            case "SetBool" when ctx.SceneName == "map01_dg010" && scriptId == 15 &&
                ctx.Header == "OnCustomEvent" && actionId == 27:
                Record(ctx, actionId, type, "deferred", "The native camera sequence reports PlayCamera after completion.");
                return;

            case "SetTargetForceInFight":
                ValidateVisibilityContext(a, ctx.SceneName);
                if (LiteralEntityId(a, "_target") == 0 || !HasLiteralBool(a, "_forceInFight"))
                    throw new ScriptEvaluationException("Native force-in-fight requires a resolved local target and literal flag.");
                Record(ctx, actionId, type, "client-combat", "The native arena graph controls the actor's combat state.");
                break;

            case "RefreshSkillCooldown":
                Record(ctx, actionId, type, "client-combat", "Client-owned skill cooldown reset.");
                break;

            case "FillCharacterUsp":
                Record(ctx, actionId, type, "client-combat", "Client-owned character USP gauge fill.");
                break;

            case "SpawnEnergyShared":
                Record(ctx, actionId, type, "client-combat", "Client-owned combat energy shard spawn.");
                break;

            case "DestroyAbilityEntity":
                Record(ctx, actionId, type, "client-combat", "Client-owned ability entity cleanup.");
                break;

            case "WaitForOneFrame":
                Record(ctx, actionId, type, "client-presentation", "Client-owned single-frame yield.");
                break;

            case "SetCheckpoint":
                Record(ctx, actionId, type, "client-owned", "Client sends CsSceneSetCheckPoint.");
                break;

            case "TeleportToTarget":
                Record(ctx, actionId, type, "client-presentation", "Client-owned local target teleport.");
                break;
            case "PushableBoxReset":
                ValidateVisibilityContext(a, ctx.SceneName);
                if (LiteralEntityId(a, "_source") == 0)
                    throw new ScriptEvaluationException("Native box reset requires a literal source logicId.");
                Record(ctx, actionId, type, "client-owned", "The native graph resets the box's physics state.");
                break;

            case "BlackboardSetFloat" when ctx.SceneName == JumpRiftLifts.Scene && scriptId == 4 &&
                ctx.Header == "OnPropertyChanged" && actionId == 4:
                Record(ctx, actionId, type, "client-presentation", "The native graph uses this timestamp for a debug display.");
                break;

            case "SetEntityPosition" when LiteralEntityId(a, "_target") > 0:
                Record(ctx, actionId, type, "client-presentation", "The native graph positions the local scene prop.");
                break;

            case "PlayAudioOnTarget" when ctx.SceneName == "map01_lv001" && scriptId == 30001 &&
                ctx.Header == "OnPropertyChanged" && actionId == 17:
                Record(ctx, actionId, type, "client-presentation", "The native railcar graph plays the movement sound.");
                break;

            case string presentation when ScriptGraphCapabilities.ClientPresentationActions.Contains(presentation):
                Record(ctx, actionId, type, "client-presentation", "Presentation is handled by the client.");
                break;

            case "SetNpcTransform":
            {
                if (!a.TryGetProperty("_target", out var target) || !target.TryGetProperty("paramSource", out var source) || source.GetInt32() != 0)
                    throw new ScriptEvaluationException("SetNpcTransform requires a constant target.");
                ulong id = ReadEntityIdParam(a, "_target");
                if (id == 0) throw new ScriptEvaluationException("SetNpcTransform requires a constant target logicId.");
                output.NpcTransforms[id] = new NpcTransform
                {
                    Position = ReadConstantVector(a, "_position"),
                    Rotation = ReadConstantVector(a, "_rotation")
                };
                break;
            }
            case "Branch":
            case "Split":

                if (a.TryGetProperty("_idList", out var idList) && idList.ValueKind == JsonValueKind.Array)
                {
                    foreach (var child in idList.EnumerateArray())
                        WalkAction(scriptId, rt, child.GetInt32(), actions, getters, ctx, output, customQueue, ref steps);
                }
                break;

            case "Split2Action":
            case "Split3Action":
                foreach (string key in new[] { "_oneID", "_twoID", "_threeID" })
                    if (a.TryGetProperty(key, out var child))
                        WalkAction(scriptId, rt, child.GetInt32(), actions, getters, ctx, output, customQueue, ref steps);
                break;

            case "CheckBoolIfTrue":
                if (a.TryGetProperty("_value", out var bt) && EvalBoolParam(bt, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "CheckBoolIfFalse":
                if (a.TryGetProperty("_value", out var bf) && !EvalBoolParam(bf, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "BoolCompare":
            case "CheckBool":
                if (EvalBoolCompare(a, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "CheckInt":
                if (EvalIntCompare(a, rt, getters, ctx))
                    WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
                return;

            case "IfElseAction":
            {
                bool cond = a.TryGetProperty("_condition", out var cEl) && EvalBoolParam(cEl, rt, getters, ctx);
                Record(ctx, actionId, type, "condition", cond.ToString());
                int branch = cond
                    ? (a.TryGetProperty("_onTrueID", out var tEl) ? tEl.GetInt32() : -1)
                    : (a.TryGetProperty("_onFalseID", out var fEl) ? fEl.GetInt32() : -1);
                // Exported optional IfElse outputs use zero for an unconnected
                // port. Still execute a real action 0, and diagnose other bad IDs.
                if (branch == 0 && !actions.ContainsKey(0))
                    Record(ctx, actionId, type, "empty-branch", "Selected output is unconnected.");
                else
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
                ValidateVisibilityContext(a, ctx.SceneName, allowCallback: true);
                ulong tid = ReadEntityIdParam(a, "_target", ctx);
                if (tid == 0) throw new ScriptEvaluationException("Unresolved ShowEntity target.");
                if (WaitsForVisibilityCallback(a))
                {
                    Record(ctx, actionId, type, "deferred", "Client-owned entity visibility callback and continuation.");
                    return;
                }
                if (tid > 0)
                {
                    rt.SpawnedEntityIds.Add(tid);
                    output.ShowEntity(tid, new(scriptId, ctx.Header, actionId));
                    Record(ctx, actionId, type, "visibility-request", $"show id={tid}");
                }
                break;
            }

            case "ShowEntityList":
            {
                var ids = ReadVisibilityEntityList(a, rt, ctx.SceneName, out string listKey, allowCallback: true);
                if (WaitsForVisibilityCallback(a))
                {
                    Record(ctx, actionId, type, "deferred", "Client-owned entity-list visibility callback and continuation.");
                    return;
                }
                int added = 0;
                foreach (ulong id in ids)
                {
                    if (rt.SpawnedEntityIds.Add(id)) added++;
                    output.ShowEntity(id, new(scriptId, ctx.Header, actionId));
                }
                ctx.LastShowListAddedCount[listKey] = added;
                Record(ctx, actionId, type, "visibility-request", "show ids=" + string.Join(',', ids));
                break;
            }

            case "HideEntityList":
            {
                var ids = ReadVisibilityEntityList(a, rt, ctx.SceneName, out _);
                foreach (ulong id in ids)
                {
                    rt.SpawnedEntityIds.Remove(id);
                    output.HideEntity(id, new(scriptId, ctx.Header, actionId));
                }
                Record(ctx, actionId, type, "visibility-request", "hide ids=" + string.Join(',', ids));
                break;
            }

            case "HideEntity":
            case "DestroyEntity":
            {
                // Terminal _waitForCallback hides (e.g. railcar prop 30412, quest props) have no
                // server continuation (_nextID < 0) and are driven by client visibility callbacks.
                ValidateVisibilityContext(a, ctx.SceneName, allowCallback: nextId < 0);
                ulong tid = ReadEntityIdParam(a, "_target", ctx);
                if (tid == 0) throw new ScriptEvaluationException("Unresolved HideEntity target.");
                if (WaitsForVisibilityCallback(a))
                {
                    Record(ctx, actionId, type, "deferred", "Client-owned terminal entity visibility callback.");
                    return;
                }
                if (tid > 0)
                {
                    rt.SpawnedEntityIds.Remove(tid);
                    output.HideEntity(tid, new(scriptId, ctx.Header, actionId));
                    Record(ctx, actionId, type, "visibility-request", $"hide id={tid}");
                }
                break;
            }

            case "ResetEntity":
            case "ResetEntityList":
            {
                ValidateVisibilityContext(a, ctx.SceneName);
                var ids = type == "ResetEntityList" ? ReadVisibilityEntityList(a, rt, ctx.SceneName, out _) :
                    new List<ulong> { ReadEntityIdParam(a, "_target", ctx) };
                if (ids.Any(id => id == 0)) throw new ScriptEvaluationException("Unresolved ResetEntity target.");
                foreach (ulong id in ids)
                {
                    output.ResetEntityIds.Add(id);
                    output.ShowEntity(id, new(scriptId, ctx.Header, actionId));
                }
                Record(ctx, actionId, type, "visibility-request", "reset ids=" + string.Join(',', ids));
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
                if (a.TryGetProperty("_key", out var kEl) &&
                    (a.TryGetProperty("_value", out var vEl) ||
                     (type == "BlackboardSetIntInc" && a.TryGetProperty("_incValue", out vEl))))
                {
                    long delta = EvalIntParam(vEl, rt, getters, ctx);
                    bool isInc = type.Contains("Inc", StringComparison.Ordinal);
                    long cur = isInc ? ReadVariableInt(rt, kEl) : 0;
                    WriteVariable(scriptId, rt, kEl, MakeIntParam(cur + delta), type.StartsWith("Blackboard", StringComparison.Ordinal), output);
                }
                break;
            }

            case "SetTargetPropertyInt":
            case "SetTargetPropertyString":
            {
                if (!a.TryGetProperty("_target", out var target) ||
                    !target.TryGetProperty("paramSource", out var source) || source.GetInt32() != 0 ||
                    !target.TryGetProperty("constValue", out var targetValue) ||
                    !targetValue.TryGetProperty("logicId", out var logic) || !logic.TryGetUInt64(out ulong tid) || tid == 0 ||
                    !a.TryGetProperty("_path", out var path) ||
                    !path.TryGetProperty("paramSource", out var pathSource) || pathSource.GetInt32() != 0 ||
                    !path.TryGetProperty("constValue", out var key) ||
                    !key.TryGetProperty("lengthMinusOne", out var length) || length.GetInt32() != 0 ||
                    !key.TryGetProperty("key0", out var name) || string.IsNullOrEmpty(name.GetString()) ||
                    !a.TryGetProperty("_value", out var value) ||
                    !value.TryGetProperty("paramSource", out var valueSource) || valueSource.GetInt32() != 0 ||
                    !value.TryGetProperty("constValue", out var literal))
                {
                    Record(ctx, actionId, type, "blocked", "Only literal local target, single property key and literal value are supported.");
                    return;
                }
                DynamicParameter? property = type switch
                {
                    "SetTargetPropertyInt" when literal.ValueKind == JsonValueKind.Number && literal.TryGetInt64(out long number)
                        => MakeIntParam(number),
                    "SetTargetPropertyString" when literal.ValueKind == JsonValueKind.String
                        => new DynamicParameter { ValueType = 7, RealType = 7, ValueStringList = [literal.GetString()!] },
                    _ => null
                };
                if (property == null)
                {
                    Record(ctx, actionId, type, "blocked", "The literal does not match the property action type.");
                    return;
                }
                if (!output.UpdatedInteractiveProperties.TryGetValue(tid, out var values))
                    output.UpdatedInteractiveProperties[tid] = values = [];
                values[name.GetString()!] = property;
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
            case "RaiseLevelEvent":
            {
                string evKey = ReadStringParam(a, "_eventKey", rt, getters, ctx);
                if (!string.IsNullOrEmpty(evKey)) output.RaisedLevelEvents.Add(evKey);
                break;
            }

            case "UnlockPrts":
            {
                if (!a.TryGetProperty("_prtsId", out var parameter) ||
                    !parameter.TryGetProperty("paramSource", out var source) || source.GetInt32() != 0)
                { Record(ctx, actionId, type, "blocked", "Only literal original PRTS entry IDs are supported"); return; }
                string entry = ReadStringParam(a, "_prtsId", rt, getters, ctx);
                if (string.IsNullOrEmpty(entry))
                { Record(ctx, actionId, type, "blocked", "Empty PRTS entry ID"); return; }
                output.UnlockedPrtsIds.Add(entry);
                break;
            }
            case "TriggerServerEvent":
            {
                string evName = ReadStringParam(a, "_eventName", rt, getters, ctx);
                if (!string.IsNullOrEmpty(evName))
                    output.TriggeredServerEvents.Add((scriptId, evName));
                break;
            }
            default:
                Record(ctx, actionId, type, "unsupported-continued", "Legacy pass-through; no server effect was applied.");
                break;
        }

        WalkAction(scriptId, rt, nextId, actions, getters, ctx, output, customQueue, ref steps);
    }

    private static bool IsNativeWaveEvent(JsonElement action) =>
        ShortType(action) == "RaiseScriptEvent" &&
        action.TryGetProperty("_nextID", out var next) && next.ValueKind == JsonValueKind.Number && next.GetInt32() == -1 &&
        action.TryGetProperty("_eventKey", out var key) && key.ValueKind == JsonValueKind.Object &&
        key.TryGetProperty("paramSource", out var source) && source.ValueKind == JsonValueKind.Number && source.GetInt32() == 0 &&
        key.TryGetProperty("constValue", out var name) && name.ValueKind == JsonValueKind.String && name.GetString() == "SpawnEnemy" &&
        HasLiteralBool(action, "_withEmptyContext") && action.GetProperty("_withEmptyContext").GetProperty("constValue").GetBoolean() &&
        IsSelfScriptReference(action, "_sender") && IsSelfScriptReference(action, "_receiver");

    private static bool IsSelfScriptReference(JsonElement action, string field) =>
        action.TryGetProperty(field, out var reference) && reference.ValueKind == JsonValueKind.Object &&
        reference.TryGetProperty("paramSource", out var source) && source.ValueKind == JsonValueKind.Number && source.GetInt32() == 2 &&
        reference.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.String && path.GetString() == "self";
}
