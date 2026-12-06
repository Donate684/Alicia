using System.Text.Json;

namespace Alicia.Server.Game;

public sealed class ScriptStateContext
{
    public Func<Alicia.Core.Network.Packets.Vector>? PlayerPosition { get; init; }
    public Func<bool?>? SquadAllDead { get; init; }
    public Func<string, int>? QuestState { get; init; }
    public Func<string, int>? MissionState { get; init; }
    public Func<int, string, bool?>? GetScriptPropertyBool { get; init; }
    public Func<ulong, string, long?>? GetEntityInt { get; init; }
    public Func<ulong, bool?>? EntityExists { get; init; }
    public Func<ulong, bool>? EntityIsDead { get; init; }
}

public sealed record ScriptStateEvent(string Kind, string Id, int NewState, int? OldState = null, int SucceedId = 0,
    IReadOnlyList<string>? DialogTrunkIds = null);
public sealed record ScriptTraceEntry(int ScriptId, string Header, int NodeId, string NodeType, string Status, string Message);
internal sealed class ScriptEvaluationException(string message) : Exception(message);

public static partial class LevelScriptGraphExecutor
{
    private static void Record(TriggerContext ctx, int nodeId, string type, string status, string message = "")
    {
        var entry = new ScriptTraceEntry(ctx.ScriptId, ctx.Header, nodeId, type, status, message);
        if (ctx.Output.Trace.Count < 256) ctx.Output.Trace.Add(entry);
        else if (status is "blocked" or "error") ctx.Output.Trace[^1] = entry;
    }

    private static void RecordGetter(TriggerContext ctx, JsonElement getter, string type)
    {
        int id = (getter.TryGetProperty("_ID", out var key) || getter.TryGetProperty("_id", out key)) && key.TryGetInt32(out int value)
            ? value : -1;
        Record(ctx, id, type, "getter");
    }

    private static void EvaluationGuard(TriggerContext ctx)
    {
        if (++ctx.Evaluations > 512)
            throw new ScriptEvaluationException("Getter evaluation budget exceeded (possible cycle).");
    }

    private static bool MatchStateHeader(JsonElement h, string kind, int hid, TriggerContext ctx,
        ScriptRuntimeState rt, IReadOnlyDictionary<int, JsonElement> getters)
    {
        var ev = ctx.StateEvent;
        if (ev == null || ev.Kind != kind) return false;
        bool filter = h.TryGetProperty("_filterMode", out var mode) && mode.ValueKind == JsonValueKind.True;
        if (filter)
        {
            string key = kind == "OnQuestStateChanged" ? "_filtedQuestId" : "_filtedMissionId";
            string wanted = ReadStringParam(h, key, rt, getters, ctx);
            if (!string.IsNullOrEmpty(wanted) && wanted != ev.Id) return false;
            int state = h.TryGetProperty("_filtedNewState", out var stateEl)
                ? (int)EvalIntParam(stateEl, rt, getters, ctx) : -2;
            if (state != -2 && state != ev.NewState) return false;
            if (kind == "OnMissionStateChanged" && h.TryGetProperty("_filtedSucceedId", out var succeed))
            {
                long wantedSucceed = EvalIntParam(succeed, rt, getters, ctx);
                if (wantedSucceed != -2 && wantedSucceed != ev.SucceedId) return false;
            }
        }
        if (hid >= 0)
        {
            ctx.HeaderLocals[$"${hid}@_questId"] = ev.Id;
            ctx.HeaderLocals[$"${hid}@_missionId"] = ev.Id;
            ctx.HeaderLocals[$"${hid}@_newState"] = (long)ev.NewState;
            ctx.HeaderLocals[$"${hid}@_succeedId"] = (long)ev.SucceedId;
            if (ev.OldState.HasValue) ctx.HeaderLocals[$"${hid}@_oldState"] = (long)ev.OldState.Value;
        }
        return true;
    }

    private static long ReadStoryState(JsonElement g, bool quest, ScriptRuntimeState rt,
        IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        string id = ReadStringParam(g, quest ? "_questId" : "_missionId", rt, getters, ctx);
        var lookup = quest ? ctx.State?.QuestState : ctx.State?.MissionState;
        if (lookup == null) throw new ScriptEvaluationException("Story state provider is unavailable.");
        return lookup(id);
    }

    private static bool CheckStoryState(JsonElement g, int expected, ScriptRuntimeState rt,
        IReadOnlyDictionary<int, JsonElement> getters, TriggerContext ctx)
    {
        bool quest = g.TryGetProperty("_isQuest", out var q) && EvalBoolParam(q, rt, getters, ctx);
        string id = ReadStringParam(g, "_missionId", rt, getters, ctx);
        var lookup = quest ? ctx.State?.QuestState : ctx.State?.MissionState;
        if (lookup == null) throw new ScriptEvaluationException("Story state provider is unavailable.");
        return lookup(id) == expected;
    }
}
