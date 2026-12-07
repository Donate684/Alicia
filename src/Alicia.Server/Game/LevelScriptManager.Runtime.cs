using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{
    public ScriptStateContext? StateContext { get; set; }

    public (List<int> Activated, ScriptExecutionOutput Effects) ActivateScriptsWithRuntime(
        string sceneName, IEnumerable<int> scriptIds, SceneData? sceneData,
        Func<ulong, string, bool?>? getEntityBool = null)
    {
        var effects = new ScriptExecutionOutput();
        if (sceneData == null) return ([], effects);
        SyncScene(sceneName, sceneData);

        var activated = new List<int>();
        foreach (int id in scriptIds.Distinct())
        {
            if (!sceneData.ScriptsById.TryGetValue(id, out var script))
                continue;
            if (!DialogQuestAllowsActivation(sceneName, script)) continue;

            var rt = GetOrCreateRuntime(sceneName, id);
            LevelScriptGraphExecutor.InitializeBlackboard(script, rt);

            if (SetState(sceneName, id, LevelScriptState.Active))
            {
                activated.Add(id);
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart", getEntityBool: getEntityBool, stateContext: StateContext, sceneName: sceneName));
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptActive", getEntityBool: getEntityBool, stateContext: StateContext, sceneName: sceneName));
            }
        }

        return (activated, effects);
    }

    public (List<int> Activated, ScriptExecutionOutput Effects) ActivateProximateScriptsWithRuntime(
        string sceneName, Vector playerPos, SceneData? sceneData, Func<string, bool>? isQuestProcessing = null,
        Func<ulong, string, bool?>? getEntityBool = null)
    {
        var activated = ActivateEligibleProximateScripts(sceneName, playerPos, sceneData, isQuestProcessing);
        var effects = new ScriptExecutionOutput();
        if (sceneData == null)
            return (activated, effects);

        foreach (int id in activated)
        {
            if (sceneData.ScriptsById.TryGetValue(id, out var script))
            {
                var rt = GetOrCreateRuntime(sceneName, id);
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart", getEntityBool: getEntityBool, stateContext: StateContext, playerPosition: playerPos, sceneName: sceneName));
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptActive", getEntityBool: getEntityBool, stateContext: StateContext, sceneName: sceneName));
            }
        }
        // An already prepared Active script may only now enter its smaller StartShape.
        foreach (var script in sceneData.LevelScripts)
        {
            if (activated.Contains(script.ScriptId) || GetState(sceneName, script.ScriptId) != LevelScriptState.Active ||
                !script.StartShapeList.Any(s => ShapeContains(s, playerPos)) ||
                !CanActivateScript(sceneName, script.ScriptId, sceneData, isQuestProcessing)) continue;
            var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
            if (rt.InitialStartExecuted) continue;
            rt.InitialStartExecuted = true;
            MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart", getEntityBool: getEntityBool, stateContext: StateContext, playerPosition: playerPos, sceneName: sceneName));
        }
        return (activated, effects);
    }

    public ScriptExecutionOutput ExecuteOnActiveScripts(
        string sceneName,
        SceneData? sceneData,
        string headerKind,
        string? eventName = null,
        string? guideGroupId = null,
        ulong entityId = 0,
        bool isMonster = false,
        string? propertyKey = null,
        DynamicParameter? newPropertyValue = null,
        Func<ulong, string, bool?>? getEntityBool = null,
        Func<string, bool>? isGuideCompleted = null,
        bool isCharacterDeath = false)
    {
        var effects = new ScriptExecutionOutput();
        if (sceneData == null || !_byScene.TryGetValue(sceneName, out var dict))
            return effects;

        foreach (var script in sceneData.LevelScripts)
        {
            if (!ScriptAllowed(sceneName, script.ScriptId) || !dict.TryGetValue(script.ScriptId, out var rt) || rt.State != LevelScriptState.Active)
                continue;

            var outPart = LevelScriptGraphExecutor.ExecuteTrigger(
                script, rt, headerKind, eventName, guideGroupId, entityId, isMonster, propertyKey, newPropertyValue, getEntityBool, isGuideCompleted, stateContext: StateContext, isCharacterDeath: isCharacterDeath, sceneName: sceneName);
            MergeOutput(effects, outPart);
        }

        return effects;
    }

    public ScriptExecutionOutput ExecuteTriggerOnNewlyActivated(
        string sceneName,
        SceneData? sceneData,
        IEnumerable<int> newlyActivated)
    {
        var effects = new ScriptExecutionOutput();
        if (sceneData == null || !_byScene.TryGetValue(sceneName, out var dict))
            return effects;

        foreach (int id in newlyActivated)
        {
            if (sceneData.ScriptsById.TryGetValue(id, out var script) && dict.TryGetValue(id, out var rt))
            {
                if (!ScriptAllowed(sceneName, id) || !DialogQuestAllowsActivation(sceneName, script)) continue;
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart", stateContext: StateContext, sceneName: sceneName));
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptActive", stateContext: StateContext, sceneName: sceneName));
            }
        }
        return effects;
    }

    public ScriptExecutionOutput EnsureActiveScriptGraphsInitialized(string sceneName, SceneData? sceneData,
        Func<ulong, string, bool?>? getEntityBool = null)
    {
        var effects = new ScriptExecutionOutput();
        if (sceneData == null) return effects;
        SyncScene(sceneName, sceneData);
        if (!_byScene.TryGetValue(sceneName, out var dict)) return effects;

        foreach (var script in sceneData.LevelScripts)
        {
            if (!dict.TryGetValue(script.ScriptId, out var rt)) continue;
            LevelScriptGraphExecutor.InitializeBlackboard(script, rt);

            // Run OnScriptStart & OnScriptActive once for scripts that spawn in Active state (e.g. 19->107, 20006->20012)
            if (ScriptAllowed(sceneName, script.ScriptId) && rt.State == LevelScriptState.Active && !rt.InitialStartExecuted && script.ScriptId != 10002 &&
                DialogQuestAllowsActivation(sceneName, script))
            {
                rt.InitialStartExecuted = true;
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart",
                    getEntityBool: getEntityBool, stateContext: StateContext, sceneName: sceneName));
                MergeOutput(effects, LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptActive",
                    getEntityBool: getEntityBool, stateContext: StateContext, sceneName: sceneName));
            }
        }
        return effects;
    }

    public DynamicParameter? GetProperty(string sceneName, int scriptId, string key) =>
        _byScene.TryGetValue(sceneName, out var dict) &&
        dict.TryGetValue(scriptId, out var rt) &&
        rt.Properties.TryGetValue(key, out var p)
            ? p
            : null;

    public bool TryRegisterExternalMonsterSpawn(string sceneName, int scriptId, ulong entityId, SceneData? sceneData)
    {
        if (scriptId <= 0 || sceneData == null) return false;
        SyncScene(sceneName, sceneData);
        if (!sceneData.ScriptsById.TryGetValue(scriptId, out var script)) return false;

        var rt = GetOrCreateRuntime(sceneName, scriptId);
        LevelScriptGraphExecutor.InitializeBlackboard(script, rt);
        if (!rt.SpawnedEntityIds.Add(entityId))
            return false;

        if (rt.Blackboard.TryGetValue("enemyCount", out var cnt))
        {
            long cur = cnt.ValueIntList.Count > 0 ? cnt.ValueIntList[0] : 0;
            rt.Blackboard["enemyCount"] = new DynamicParameter
            {
                ValueType = 3,
                RealType = 3,
                ValueIntList = [cur + 1]
            };
        }
        return true;
    }

    public DynamicParameter? SetBoolProperty(string sceneName, int scriptId, string key, bool value, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var rt = GetOrCreateRuntime(sceneName, scriptId);
        if (rt.Properties.TryGetValue(key, out var existing) && IsBoolTrue(existing) == value)
            return null;

        var param = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [value] };
        rt.Properties[key] = param;
        return param;
    }

    public List<int> DeactivateScripts(string sceneName, IEnumerable<int> scriptIds)
    {
        var changed = new List<int>();
        if (!_byScene.TryGetValue(sceneName, out var dict)) return changed;
        foreach (int sid in scriptIds)
        {
            Continuations.CancelScript(sceneName, sid);
            if (dict.TryGetValue(sid, out var rt) && rt.State != LevelScriptState.Disabled)
            {
                rt.State = LevelScriptState.Disabled;
                changed.Add(sid);
            }
        }
        return changed;
    }

    public ScriptExecutionOutput DrainDueContinuations(
        string sceneName,
        SceneData? sceneData,
        long utcNowMs,
        Func<ulong, string, bool?>? getEntityBool = null,
        Func<string, bool>? isGuideCompleted = null)
    {
        var effects = new ScriptExecutionOutput();
        if (sceneData == null || !_byScene.TryGetValue(sceneName, out var dict))
            return effects;

        var due = Continuations.TakeDue(sceneName, utcNowMs);
        if (due.Count == 0) return effects;

        foreach (var item in due)
        {
            if (!ScriptAllowed(sceneName, item.ScriptId) ||
                !dict.TryGetValue(item.ScriptId, out var rt) ||
                rt.State != LevelScriptState.Active ||
                !sceneData.ScriptsById.TryGetValue(item.ScriptId, out var script))
            {
                continue;
            }

            var outPart = LevelScriptGraphExecutor.ResumeContinuation(
                script, rt, item, stateContext: StateContext, utcNowMs: utcNowMs,
                getEntityBool: getEntityBool, isGuideCompleted: isGuideCompleted);
            MergeOutput(effects, outPart);
        }

        return effects;
    }

    private void MergeOutput(ScriptExecutionOutput dst, ScriptExecutionOutput src)
    {
        if (src.ScheduledContinuations.Count > 0)
        {
            Continuations.EnqueueRange(src.ScheduledContinuations);
            dst.ScheduledContinuations.AddRange(src.ScheduledContinuations);
        }
        dst.ResetEntityIds.UnionWith(src.ResetEntityIds);
        foreach (var (id, transform) in src.NpcTransforms) dst.NpcTransforms[id] = transform;
        foreach (ulong id in src.ShowEntityIds) dst.ShowEntity(id, src.VisibilityOrigins.GetValueOrDefault(id));
        foreach (ulong id in src.HideEntityIds) dst.HideEntity(id, src.VisibilityOrigins.GetValueOrDefault(id));
        dst.TriggeredServerEvents.AddRange(src.TriggeredServerEvents);
        dst.RaisedLevelEvents.AddRange(src.RaisedLevelEvents);
        dst.UnlockedPrtsIds.UnionWith(src.UnlockedPrtsIds);
        foreach (var entry in src.Trace)
        {
            if (dst.Trace.Count < 256) dst.Trace.Add(entry);
            else if (entry.Status is "blocked" or "error") dst.Trace[^1] = entry;
        }

        foreach (var (sid, props) in src.UpdatedScriptProperties)
        {
            if (!dst.UpdatedScriptProperties.TryGetValue(sid, out var map))
            {
                map = [];
                dst.UpdatedScriptProperties[sid] = map;
            }
            foreach (var (k, v) in props) map[k] = v;
        }

        foreach (var (eid, props) in src.UpdatedInteractiveProperties)
        {
            if (!dst.UpdatedInteractiveProperties.TryGetValue(eid, out var map))
            {
                map = [];
                dst.UpdatedInteractiveProperties[eid] = map;
            }
            foreach (var (k, v) in props) map[k] = v;
        }
    }
}
