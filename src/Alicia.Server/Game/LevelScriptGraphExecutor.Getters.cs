using System.Globalization;
using System.Text.Json;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    private static bool EvalBoolParam(JsonElement el, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (el.TryGetProperty("idRef", out var idRef) && getters.TryGetValue(idRef.GetInt32(), out var g))
            return EvalBoolGetter(g, rt, getters, ctx);

        if (el.TryGetProperty("idRef", out var unresolved) && unresolved.TryGetInt32(out int missing) && missing >= 0 &&
            el.TryGetProperty("paramSource", out var source) && source.TryGetInt32(out int sourceType) && sourceType == -1)
            throw new ScriptEvaluationException($"Missing getter reference: {missing}");

        if (el.TryGetProperty("path", out var pEl) && pEl.GetString() is string path && !string.IsNullOrEmpty(path))
        {
            if (ctx.HeaderLocals.TryGetValue(path, out var localVal) && localVal is bool lb)
                return lb;
            var param = ResolveVariable(rt, StripScopePrefix(path));
            if (param != null)
                return LevelScriptManager.IsBoolTrue(param);
        }

        return el.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.True;
    }

    private static bool EvalBoolGetter(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        EvaluationGuard(ctx);
        string type = ShortType(g);
        RecordGetter(ctx, g, type);
        return type switch
        {
            "BoolGetter" => g.TryGetProperty("_value", out var v) && EvalBoolParam(v, rt, getters, ctx),
            "BoolGetterInvert" => g.TryGetProperty("_value", out var vi) && !EvalBoolParam(vi, rt, getters, ctx),
            "BoolGetterAnd" => g.TryGetProperty("_valueA", out var a) && g.TryGetProperty("_valueB", out var b) &&
                               EvalBoolParam(a, rt, getters, ctx) && EvalBoolParam(b, rt, getters, ctx),
            "BoolGetterOr" => g.TryGetProperty("_valueA", out var ao) && g.TryGetProperty("_valueB", out var bo) &&
                              (EvalBoolParam(ao, rt, getters, ctx) || EvalBoolParam(bo, rt, getters, ctx)),
            "BoolGetterMultOr" => g.TryGetProperty("_list", out var listEl) && listEl.ValueKind == JsonValueKind.Array &&
                                  listEl.EnumerateArray().Any(item => EvalBoolParam(item, rt, getters, ctx)),
            "BooleanCompare" => EvalBoolCompare(g, rt, getters, ctx),
            "GetTargetPropertyBool" => EvalTargetPropertyBool(g, ctx),
            "GetConditionResult" => EvalConditionResult(g, ctx),
            "StringEqual" => string.Equals(
                ReadStringParam(g, "_valueA", rt, getters, ctx),
                ReadStringParam(g, "_valueB", rt, getters, ctx),
                StringComparison.Ordinal),
            "IntCompare" or "CompareQuestState" or "CompareMissionState" => EvalIntCompare(g, rt, getters, ctx),
            "FloatNewCompare" => EvalFloatCompare(g, rt, getters, ctx),
            "CheckMissionOrQuestIsProcessing" => CheckStoryState(g, 2, rt, getters, ctx),
            "CheckMissionOrQuestIsComplete" => CheckStoryState(g, 3, rt, getters, ctx),
            "CheckMissionQuestIdIsProcessing" => CheckQuestIdProcessing(g, rt, getters, ctx),
            "GetLevelScriptPropertyBool" => EvalScriptPropertyBool(g, rt, ctx),
            "GetEntityExist" => EvalEntityExist(g, ctx),
            "IntEqual" => (g.TryGetProperty("_valueA", out var ea) ? EvalIntParam(ea, rt, getters, ctx) : 0) ==
                          (g.TryGetProperty("_valueB", out var eb) ? EvalIntParam(eb, rt, getters, ctx) : 0),
            "IntNotEqual" => (g.TryGetProperty("_valueA", out var na) ? EvalIntParam(na, rt, getters, ctx) : 0) !=
                             (g.TryGetProperty("_valueB", out var nb) ? EvalIntParam(nb, rt, getters, ctx) : 0),
            "EntityCompare" => EvalEntityCompare(g, rt, getters, ctx),
            "GetCurSquadAllDead" => ctx.State?.SquadAllDead?.Invoke() ??
                throw new ScriptEvaluationException("Current squad death state is unavailable"),
            _ => throw new ScriptEvaluationException($"Unsupported bool getter: {type}")
        };
    }

    private static bool EvalBoolCompare(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        bool a = g.TryGetProperty("_valueA", out var va) && EvalBoolParam(va, rt, getters, ctx);
        bool b = g.TryGetProperty("_valueB", out var vb) && EvalBoolParam(vb, rt, getters, ctx);
        long cmp = g.TryGetProperty("_comparer", out var c) ? EvalIntParam(c, rt, getters, ctx) : 0;
        return cmp == 1 ? a != b : a == b;
    }

    private static (ulong TargetId, string Key) ReadTargetPropertyArgs(JsonElement g, TriggerContext ctx)
    {
        ulong tid = ReadEntityIdParam(g, "_target", ctx);
        if (tid == 0) return (0, string.Empty);
        string key0 = g.TryGetProperty("_path", out var pp) &&
                      pp.TryGetProperty("constValue", out var cv) &&
                      cv.TryGetProperty("key0", out var k0)
            ? k0.GetString() ?? string.Empty
            : string.Empty;
        return (tid, key0);
    }

    private static bool EvalTargetPropertyBool(JsonElement g, TriggerContext ctx)
    {
        if (ctx.GetEntityBool == null) return false;
        var (tid, key0) = ReadTargetPropertyArgs(g, ctx);
        if (tid == 0 || string.IsNullOrEmpty(key0)) return false;
        return ctx.GetEntityBool(tid, key0) ?? false;
    }

    private static long EvalTargetPropertyInt(JsonElement g, TriggerContext ctx)
    {
        var (tid, key0) = ReadTargetPropertyArgs(g, ctx);
        if (tid == 0 || string.IsNullOrEmpty(key0)) return 0;
        if (ctx.State?.GetEntityInt?.Invoke(tid, key0) is long value) return value;
        if (ctx.GetEntityBool?.Invoke(tid, key0) is bool b) return b ? 1 : 0;
        return 0;
    }

    private static bool EvalConditionResult(JsonElement g, TriggerContext ctx)
    {
        if (!g.TryGetProperty("_condition", out var cEl) || cEl.ValueKind != JsonValueKind.Object)
            return false;
        string type = ShortType(cEl);
        if (type == "CheckGuideGroupComplete")
        {
            string gid = cEl.TryGetProperty("_guideGroupId", out var gEl) &&
                         gEl.TryGetProperty("constValue", out var cv)
                ? cv.GetString() ?? string.Empty
                : string.Empty;
            return !string.IsNullOrEmpty(gid) && (ctx.IsGuideCompleted?.Invoke(gid) ?? false);
        }
        if (type == "CheckTalkFinish" &&
            TryReadLiteralString(cEl, "_dialogId", out string dialog) && dialog.Length > 0 &&
            TryReadLiteralString(cEl, "_trunkId", out string trunk))
        {
            if (ctx.StateEvent is not { Kind: "OnServerDialogExit" })
                return false;
            if (ctx.StateEvent is not { DialogTrunkIds: { } trunks } completion)
                throw new ScriptEvaluationException("CheckTalkFinish requires a dialog completion with its trunk list.");
            return string.Equals(dialog, completion.Id, StringComparison.Ordinal) &&
                (trunk.Length == 0 || trunks.Contains(trunk, StringComparer.Ordinal));
        }
        throw new ScriptEvaluationException($"Unsupported nested condition: {type}");
    }

    private static bool TryReadLiteralString(JsonElement condition, string field, out string value)
    {
        value = string.Empty;
        if (!condition.TryGetProperty(field, out var parameter) || parameter.ValueKind != JsonValueKind.Object ||
            !parameter.TryGetProperty("paramSource", out var source) || source.ValueKind != JsonValueKind.Number ||
            !source.TryGetInt32(out int kind) || kind != 0 ||
            !parameter.TryGetProperty("constValue", out var literal) || literal.ValueKind != JsonValueKind.String)
            return false;
        value = literal.GetString()!;
        return true;
    }

    private static bool MatchesEntityListParam(JsonElement header, string propName, ulong entityId, ScriptRuntimeState runtime)
    {
        if (!header.TryGetProperty(propName, out var listWrap)) return false;
        if (listWrap.TryGetProperty("path", out var path) && path.GetString() is { Length: > 0 } key)
        {
            if (!runtime.EntityLists.TryGetValue(StripScopePrefix(key), out var ids))
                throw new ScriptEvaluationException("Unresolved entity list: " + key);
            return ids.Contains(entityId);
        }
        if (!listWrap.TryGetProperty("constValue", out var arr) || arr.ValueKind != JsonValueKind.Array)
            throw new ScriptEvaluationException("Unsupported entity list.");
        foreach (var item in arr.EnumerateArray())
        {
            if (item.TryGetProperty("logicId", out var lid) && lid.TryGetUInt64(out ulong id) && id == entityId)
                return true;
        }
        return false;
    }

    private static bool EvalIntCompare(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        long a = g.TryGetProperty("_valueA", out var va) ? EvalIntParam(va, rt, getters, ctx) : 0;
        long b = g.TryGetProperty("_valueB", out var vb) ? EvalIntParam(vb, rt, getters, ctx) : 0;
        long cmp = g.TryGetProperty("_comparer", out var c) ? EvalIntParam(c, rt, getters, ctx) : 0;
        return CompareNumeric(a, b, cmp);
    }

    private static bool EvalFloatCompare(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        double a = g.TryGetProperty("_valueA", out var va) ? EvalFloatParam(va, rt, getters, ctx) : 0;
        double b = g.TryGetProperty("_valueB", out var vb) ? EvalFloatParam(vb, rt, getters, ctx) : 0;
        long cmp = g.TryGetProperty("_comparer", out var c) ? EvalIntParam(c, rt, getters, ctx) : 0;
        return CompareNumeric(a, b, cmp);
    }

    private static bool CompareNumeric<T>(T a, T b, long cmp) where T : IComparable<T>
    {
        int res = a.CompareTo(b);
        return cmp switch
        {
            0 => res == 0,
            1 => res != 0,
            2 => res > 0,
            3 => res >= 0,
            4 => res < 0,
            5 => res <= 0,
            _ => false
        };
    }

    private static bool CheckQuestIdProcessing(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        string id = ReadStringParam(g, "_missionId", rt, getters, ctx);
        var lookup = ctx.State?.QuestState ?? throw new ScriptEvaluationException("Story state provider is unavailable.");
        return !string.IsNullOrEmpty(id) && lookup(id) == 2;
    }

    private static bool EvalScriptPropertyBool(JsonElement g, ScriptRuntimeState rt, TriggerContext ctx)
    {
        int targetScriptId = g.TryGetProperty("_target", out var tEl) &&
                             tEl.TryGetProperty("constValue", out var cv) &&
                             cv.ValueKind == JsonValueKind.Object &&
                             cv.TryGetProperty("scriptId", out var sidEl) &&
                             sidEl.TryGetInt32(out int sid)
            ? sid
            : 0;
        string key = g.TryGetProperty("_path", out var pEl) &&
                     pEl.TryGetProperty("constValue", out var kcv) &&
                     kcv.ValueKind == JsonValueKind.String
            ? kcv.GetString() ?? string.Empty
            : string.Empty;
        if (string.IsNullOrEmpty(key)) return false;

        if (targetScriptId == 0 || targetScriptId == ctx.ScriptId)
        {
            var local = ResolveVariable(rt, StripScopePrefix(key));
            if (local != null) return LevelScriptManager.IsBoolTrue(local);
            if (ctx.State?.GetScriptPropertyBool != null)
                return ctx.State.GetScriptPropertyBool(ctx.ScriptId, StripScopePrefix(key)) ?? false;
            return false;
        }

        if (ctx.State?.GetScriptPropertyBool == null)
            throw new ScriptEvaluationException("Cross-script property state is unavailable.");
        return ctx.State.GetScriptPropertyBool(targetScriptId, StripScopePrefix(key)) ?? false;
    }

    private static bool EvalEntityExist(JsonElement g, TriggerContext ctx)
    {
        if (ctx.State?.EntityExists == null)
            throw new ScriptEvaluationException("Entity existence state is unavailable.");
        ulong tid = ReadEntityIdParam(g, "_target", ctx);
        if (tid == 0) return false;
        return ctx.State.EntityExists(tid) ?? false;
    }

    private static bool EvalEntityCompare(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        ulong a = ReadEntityIdParam(g, "_valueA", ctx);
        ulong b = ReadEntityIdParam(g, "_valueB", ctx);
        long cmp = g.TryGetProperty("_comparer", out var c) ? EvalIntParam(c, rt, getters, ctx) : 0;
        bool IsCharacter(JsonElement param) => ctx.IsCharacterDeath && param.TryGetProperty("path", out var path) &&
            path.GetString() is string key && key.EndsWith("@_entity", StringComparison.Ordinal) && ctx.HeaderLocals.ContainsKey(key);
        bool sameKind = IsCharacter(g.GetProperty("_valueA")) == IsCharacter(g.GetProperty("_valueB"));
        bool equal = a == b && sameKind;
        return cmp == 1 ? !equal : equal;
    }

    private static long EvalIntParam(JsonElement el, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (el.ValueKind == JsonValueKind.Number) return el.GetInt64();
        if (el.TryGetProperty("idRef", out var idRef) && getters.TryGetValue(idRef.GetInt32(), out var g))
        {
            EvaluationGuard(ctx);
            string type = ShortType(g);
            RecordGetter(ctx, g, type);
            return type switch
            {
                "GetQuestState" => ReadStoryState(g, true, rt, getters, ctx),
                "GetMissionState" => ReadStoryState(g, false, rt, getters, ctx),
                "IntGetterMinus" => (g.TryGetProperty("_valueA", out var ma) ? EvalIntParam(ma, rt, getters, ctx) : 0) -
                                    (g.TryGetProperty("_valueB", out var mb) ? EvalIntParam(mb, rt, getters, ctx) : 0),
                "IntGetter" => g.TryGetProperty("_value", out var v) ? EvalIntParam(v, rt, getters, ctx) : 0,
                "IntGetterPlus" => (g.TryGetProperty("_valueA", out var a) ? EvalIntParam(a, rt, getters, ctx) : 0) +
                                   (g.TryGetProperty("_valueB", out var b) ? EvalIntParam(b, rt, getters, ctx) : 0),
                "GetTargetPropertyInt" => EvalTargetPropertyInt(g, ctx),
                "EntityListGetLength" => g.TryGetProperty("_list", out var lEl) &&
                                         lEl.TryGetProperty("path", out var lp) &&
                                         lp.GetString() is string lk
                    ? (ctx.LastShowListAddedCount.TryGetValue(lk, out int added)
                        ? added
                        : rt.EntityLists.TryGetValue(lk, out var list) ? list.Count : 0)
                    : 0,
                _ => throw new ScriptEvaluationException($"Unsupported int getter: {type}")
            };
        }

        if (el.TryGetProperty("path", out var pEl) && pEl.GetString() is string path && !string.IsNullOrEmpty(path))
        {
            if (ctx.HeaderLocals.TryGetValue(path, out var local) && local is long number) return number;
            var param = ResolveVariable(rt, StripScopePrefix(path));
            if (param != null && param.ValueIntList.Count > 0)
                return param.ValueIntList[0];
        }

        return el.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.Number ? cv.GetInt64() : 0;
    }

    private static string ReadStringParam(JsonElement container, string propName, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (!container.TryGetProperty(propName, out var el)) return string.Empty;
        return EvalStringElement(el, rt, getters, ctx);
    }

    private static string EvalStringElement(JsonElement el, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (el.TryGetProperty("idRef", out var idRef) && getters.TryGetValue(idRef.GetInt32(), out var g))
        {
            EvaluationGuard(ctx);
            string gType = ShortType(g);
            RecordGetter(ctx, g, gType);
            if (gType == "StringGetter" && g.TryGetProperty("_value", out var gv))
                return EvalStringElement(gv, rt, getters, ctx);
            if (gType == "StringConcat")
                return ReadStringParam(g, "_valueA", rt, getters, ctx) + ReadStringParam(g, "_valueB", rt, getters, ctx);
            if (gType == "StringGetterFloatToString")
            {
                double v = ReadFloatParam(g, "_value", rt, getters, ctx);
                return v.ToString("G", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }
        if (el.TryGetProperty("path", out var pEl) && pEl.GetString() is string path)
        {
            if (ctx.HeaderLocals.TryGetValue(path, out var lv) && lv is string ls) return ls;
            var p = ResolveVariable(rt, StripScopePrefix(path));
            if (p != null && p.ValueStringList.Count > 0) return p.ValueStringList[0];
        }
        return el.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.String ? cv.GetString() ?? string.Empty : string.Empty;
    }

    private static ulong ReadEntityIdParam(JsonElement container, string propName, TriggerContext? ctx = null)
    {
        if (!container.TryGetProperty(propName, out var el)) return 0;
        if (ctx != null && el.TryGetProperty("path", out var pEl) && pEl.GetString() is string path &&
            ctx.HeaderLocals.TryGetValue(path, out var lv) && lv is ulong lid)
        {
            return lid;
        }
        if (el.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.Object &&
            cv.TryGetProperty("logicId", out var lEl) && lEl.TryGetUInt64(out ulong id))
        {
            return id;
        }
        return 0;
    }

    private static double ReadFloatParam(JsonElement container, string propName, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (!container.TryGetProperty(propName, out var el)) return 0;
        return EvalFloatParam(el, rt, getters, ctx);
    }

    private static double EvalFloatParam(JsonElement el, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        if (el.ValueKind == JsonValueKind.Number) return el.GetDouble();
        if (el.TryGetProperty("idRef", out var idRef) && getters.TryGetValue(idRef.GetInt32(), out var g))
        {
            EvaluationGuard(ctx);
            string type = ShortType(g);
            RecordGetter(ctx, g, type);
            return type switch
            {
                "FloatGetter" => g.TryGetProperty("_value", out var v) ? EvalFloatParam(v, rt, getters, ctx) : 0,
                "FloatGetterMinus" => (g.TryGetProperty("_valueA", out var ma) ? EvalFloatParam(ma, rt, getters, ctx) : 0) -
                                      (g.TryGetProperty("_valueB", out var mb) ? EvalFloatParam(mb, rt, getters, ctx) : 0),
                "FloatGetterMultiply" => (g.TryGetProperty("_valueA", out var xa) ? EvalFloatParam(xa, rt, getters, ctx) : 0) *
                                         (g.TryGetProperty("_valueB", out var xb) ? EvalFloatParam(xb, rt, getters, ctx) : 0),
                "FloatGetterDivide" => EvalFloatDivide(g, rt, getters, ctx),
                "FloatGetterIntToFloat" => g.TryGetProperty("_value", out var iv) ? EvalIntParam(iv, rt, getters, ctx) : 0,
                _ => throw new ScriptEvaluationException($"Unsupported float getter: {type}")
            };
        }

        if (el.TryGetProperty("path", out var pEl) && pEl.GetString() is string path && !string.IsNullOrEmpty(path))
        {
            if (ctx.HeaderLocals.TryGetValue(path, out var local))
            {
                if (local is double d) return d;
                if (local is float f) return f;
                if (local is long l) return l;
            }
            var param = ResolveVariable(rt, StripScopePrefix(path));
            if (param != null)
            {
                if (param.ValueFloatList.Count > 0) return param.ValueFloatList[0];
                if (param.ValueIntList.Count > 0) return param.ValueIntList[0];
            }
        }

        return el.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.Number ? cv.GetDouble() : 0;
    }

    private static double EvalFloatDivide(JsonElement g, ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        double a = g.TryGetProperty("_valueA", out var da) ? EvalFloatParam(da, rt, getters, ctx) : 0;
        double b = g.TryGetProperty("_valueB", out var db) ? EvalFloatParam(db, rt, getters, ctx) : 0;
        return Math.Abs(b) < 1e-12 ? 0 : a / b;
    }

    private static DynamicParameter? ResolveVariable(ScriptRuntimeState rt, string key)
    {
        if (string.IsNullOrEmpty(key)) return null;
        if (rt.Properties.TryGetValue(key, out var p)) return p;
        return rt.Blackboard.GetValueOrDefault(key);
    }

    private static long ReadVariableInt(ScriptRuntimeState rt, JsonElement keyEl)
    {
        string path = keyEl.TryGetProperty("path", out var p) ? p.GetString() ?? string.Empty : string.Empty;
        string name = StripScopePrefix(path);
        var val = ResolveVariable(rt, name);
        return val != null && val.ValueIntList.Count > 0 ? val.ValueIntList[0] : 0;
    }

    private static void WriteVariable(
        int scriptId, ScriptRuntimeState rt, JsonElement keyEl, DynamicParameter value, bool preferBlackboard, ScriptExecutionOutput output)
    {
        string rawPath = keyEl.TryGetProperty("path", out var p) ? p.GetString() ?? string.Empty : string.Empty;
        bool explicitPublic = rawPath.StartsWith("self_bb.", StringComparison.Ordinal);
        string name = StripScopePrefix(rawPath);
        if (string.IsNullOrEmpty(name)) return;

        if (explicitPublic || (!preferBlackboard && rt.Properties.ContainsKey(name)))
        {
            if (rt.Properties.TryGetValue(name, out var existing) &&
                existing.ValueType == 3 &&
                value.ValueType == 1 &&
                value.ValueBoolList.Count > 0)
            {
                value = MakeIntParam(value.ValueBoolList[0] ? 1 : 0);
            }
            if (rt.Properties.TryGetValue(name, out var previous) && DynamicParameterValues.Same(previous, value)) return;
            rt.Properties[name] = value;
            if (!output.UpdatedScriptProperties.TryGetValue(scriptId, out var dict))
            {
                dict = [];
                output.UpdatedScriptProperties[scriptId] = dict;
            }
            dict[name] = value;
        }
        else
        {
            rt.Blackboard[name] = value;
        }
    }

    private static string StripScopePrefix(string path) =>
        path.StartsWith("self_bb.", StringComparison.Ordinal) ? path["self_bb.".Length..] : path;

    private static string ShortType(JsonElement el)
    {
        if (!el.TryGetProperty("$type", out var tEl) || tEl.GetString() is not string full) return string.Empty;
        int comma = full.IndexOf(',', StringComparison.Ordinal);
        string typeName = comma >= 0 ? full[..comma] : full;
        int dot = typeName.LastIndexOf('.');
        return dot >= 0 ? typeName[(dot + 1)..] : typeName;
    }

    private static DynamicParameter MakeBoolParam(bool v) => new() { ValueType = 1, RealType = 1, ValueBoolList = [v] };
    private static DynamicParameter MakeIntParam(long v) => new() { ValueType = 3, RealType = 3, ValueIntList = [v] };
}
