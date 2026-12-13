using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;


public enum LevelScriptState
{
    None = 0,
    Disabled = 1,
    Enabled = 2,
    Active = 3
}

public sealed class ScriptRuntimeState
{
    public LevelScriptState State { get; set; } = LevelScriptState.Enabled;
    public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
    public Dictionary<string, DynamicParameter> Blackboard { get; } = [];
    public Dictionary<string, List<ulong>> EntityLists { get; } = [];
    public HashSet<ulong> SpawnedEntityIds { get; } = [];
    public bool BlackboardInitialized { get; set; }
    public bool InitialStartExecuted { get; set; }
    public uint CommittedCacheSteps { get; set; }
    public HashSet<string> ConsumedProgressionFlags { get; } = new(StringComparer.Ordinal);
    public HashSet<string> ConsumedServerEvents { get; } = new(StringComparer.Ordinal);
}
public sealed partial class LevelScriptManager
{
    public Func<string, int, bool>? ScriptEligibility { get; set; }
    private bool ScriptAllowed(string scene, int script) => ScriptEligibility?.Invoke(scene, script) != false;
    private readonly Dictionary<string, Dictionary<int, ScriptRuntimeState>> _byScene = new(StringComparer.OrdinalIgnoreCase);
    public LevelScriptScheduler Continuations { get; } = new();

    public void ResetAll()
    {
        ScriptEligibility = null;
        _retiredDialogScripts.Clear();
        _byScene.Clear();
        Continuations.Clear();
        ClearExecutionTrace();
    }

    public void LoadFromSave(LevelScriptSaveState save)
    {
        ScriptEligibility = null;
        _retiredDialogScripts.Clear();
        ClearExecutionTrace();
        _byScene.Clear();
        Continuations.Clear();
        foreach (var (scene, states) in save.StatesByScene)
        {
            var dict = new Dictionary<int, ScriptRuntimeState>();
            foreach (var (scriptId, stateVal) in states)
            {
                dict[scriptId] = new ScriptRuntimeState { State = (LevelScriptState)stateVal };
            }
            _byScene[scene] = dict;
        }

        foreach (var (scene, scriptProps) in save.PropertiesByScene)
        {
            if (!_byScene.TryGetValue(scene, out var dict))
            {
                dict = [];
                _byScene[scene] = dict;
            }
            foreach (var (scriptId, propMap) in scriptProps)
            {
                if (!dict.TryGetValue(scriptId, out var rt))
                {
                    rt = new ScriptRuntimeState();
                    dict[scriptId] = rt;
                }
                foreach (var (k, sp) in propMap)
                    rt.Properties[k] = sp.ToDynamic();
            }
        }
    }

    public LevelScriptSaveState ExportSave()
    {
        var save = new LevelScriptSaveState();
        foreach (var (scene, dict) in _byScene)
        {
            save.StatesByScene[scene] = dict.ToDictionary(kv => kv.Key, kv => (int)kv.Value.State);
            var propsByScript = new Dictionary<int, Dictionary<string, SavedDynamicParam>>();
            foreach (var (sid, rt) in dict)
            {
                if (rt.Properties.Count == 0) continue;
                propsByScript[sid] = rt.Properties.ToDictionary(
                    p => p.Key,
                    p => SavedDynamicParam.FromDynamic(p.Value));
            }
            if (propsByScript.Count > 0)
                save.PropertiesByScene[scene] = propsByScript;
        }
        return save;
    }

    public void SyncScene(string sceneName, SceneData? sceneData)
    {
        if (sceneData == null) return;
        if (!_byScene.TryGetValue(sceneName, out var dict))
        {
            dict = [];
            _byScene[sceneName] = dict;
        }

        foreach (var script in sceneData.LevelScripts)
        {
            var initState = GetInitialState(sceneName, script.ScriptId);
            if (!dict.TryGetValue(script.ScriptId, out var rt))
            {
                dict[script.ScriptId] = new ScriptRuntimeState
                {
                    State = initState,
                    Properties = ConvertProperties(script.Properties)
                };
            }
            else
            {
                if (rt.Properties.Count == 0 && script.Properties.Count > 0)
                    rt.Properties = ConvertProperties(script.Properties);
                if (rt.State == LevelScriptState.None)
                    rt.State = initState;
            }
            RetireCompletedDialogScript(sceneName, script, dict[script.ScriptId]);
            if (IsRetiredStoryScript(sceneName, script.ScriptId)) dict[script.ScriptId].State = LevelScriptState.Disabled;
        }
    }

    public void ResetScene(string sceneName, SceneData? sceneData)
    {
        _byScene.Remove(sceneName);
        Continuations.CancelScene(sceneName);
        SyncScene(sceneName, sceneData);
    }

    public List<LevelScriptInfo> PackedLevelScripts(string sceneName, SceneData? sceneData)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var dict = _byScene[sceneName];

        // If intro FMV (script 10002) already completed in saved state, resume with awakening & dg003 passive scripts
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            dict.TryGetValue(10002, out var fmvScript) &&
            fmvScript.Properties.TryGetValue("isBeginFMVOver", out var fmvDone) &&
            IsBoolTrue(fmvDone))
        {
            foreach (int sid in new[] { 5, 15, 17, 18, 21, 22, 20006 })
            {
                if (dict.TryGetValue(sid, out var passive) && passive.State == LevelScriptState.Enabled)
                    passive.State = LevelScriptState.Active;
            }
        }

        return sceneData.LevelScripts.Select(script =>
        {
            var rt = dict[script.ScriptId];
            return new LevelScriptInfo
            {
                ScriptId = script.ScriptId,
                State = (int)GetState(sceneName, script.ScriptId),
                Properties = new Dictionary<string, DynamicParameter>(rt.Properties)
            };
        }).ToList();
    }

    public bool SetClientActive(string sceneName, int scriptId, bool isActive, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        if (GetState(sceneName, scriptId) == LevelScriptState.Disabled)
            return false;

        if (isActive && sceneData?.ScriptsById.TryGetValue(scriptId, out var script) == true &&
            !DialogQuestAllowsActivation(sceneName, script)) return false;

        return SetState(sceneName, scriptId, isActive ? LevelScriptState.Active : LevelScriptState.Enabled);
    }

    /// <summary>
    /// Transitions a client-deactivated or client-reset Active script back to Enabled and dispatches
    /// OnScriptEnd only if the script actually started (InitialStartExecuted) or has no OnScriptStart gate.
    /// Never fires for pre-start ActiveShape preparation scripts (preserving PreStartBattleBarriers).
    /// </summary>
    public (bool StateChanged, ScriptExecutionOutput Effects) EndClientActiveScript(
        string sceneName, int scriptId, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var current = GetState(sceneName, scriptId);
        if (current == LevelScriptState.Disabled)
            return (false, new ScriptExecutionOutput());

        var rt = GetOrCreateRuntime(sceneName, scriptId);
        var script = sceneData?.ScriptsById.TryGetValue(scriptId, out var s) == true ? s : null;
        var graph = script?.GetParsedGraph();
        bool canFireEnd = current == LevelScriptState.Active &&
                          script != null &&
                          graph is { ParseError: null, HasDataMap: true } &&
                          graph.HasHeader("OnScriptEnd") &&
                          (rt.InitialStartExecuted || !graph.HasHeader("OnScriptStart"));

        bool changed = SetState(sceneName, scriptId, LevelScriptState.Enabled);
        rt.InitialStartExecuted = false;
        Continuations.CancelScript(sceneName, scriptId);
        if (!canFireEnd)
            return (changed, new ScriptExecutionOutput());

        var effects = LevelScriptGraphExecutor.ExecuteTrigger(script!, rt, "OnScriptEnd", stateContext: StateContext, sceneName: sceneName);
        return (changed, effects);
    }

    public bool ForceSetState(string sceneName, int scriptId, LevelScriptState state, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        if (state == LevelScriptState.Disabled)
            Continuations.CancelScript(sceneName, scriptId);
        return SetState(sceneName, scriptId, state);
    }

    public LevelScriptState GetScriptState(string sceneName, int scriptId) => GetState(sceneName, scriptId);

    public IReadOnlyDictionary<int, ScriptRuntimeState>? GetSceneRuntimes(string sceneName) =>
        _byScene.TryGetValue(sceneName, out var dict) ? dict : null;

    public void UpdateProperties(string sceneName, int scriptId, Dictionary<string, DynamicParameter> props, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var rt = GetOrCreateRuntime(sceneName, scriptId);
        foreach (var (k, v) in props)
        {
            // Keep server-authoritative wave counter when active wave monsters are still tracked on server
            if (k == "enemyWave" &&
                rt.Blackboard.TryGetValue("enemyCount", out var cnt) &&
                cnt.ValueIntList.Count > 0 &&
                cnt.ValueIntList[0] > 0)
            {
                continue;
            }
            rt.Properties[k] = v;
        }
    }

    public static bool IsBoolTrue(DynamicParameter param) =>
        (param.ValueBoolList.Count > 0 && param.ValueBoolList[0])
        || (param.ValueIntList.Count > 0 && param.ValueIntList[0] != 0);

    public bool CommitCacheStep(string sceneName, int scriptId, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var rt = GetOrCreateRuntime(sceneName, scriptId);
        rt.CommittedCacheSteps++;
        if (rt.State == LevelScriptState.Disabled)
            return false;
        return SetState(sceneName, scriptId, LevelScriptState.Enabled);
    }

    public bool TryConsumeProgressionFlag(string sceneName, int scriptId, string flagKey)
    {
        var rt = GetOrCreateRuntime(sceneName, scriptId);
        return rt.ConsumedProgressionFlags.Add(flagKey);
    }

    public ScSceneLevelScriptStateNotify? BuildStateNotify(string sceneName, int scriptId)
    {
        if (!_byScene.TryGetValue(sceneName, out var dict) || !dict.TryGetValue(scriptId, out var rt))
            return null;

        return new ScSceneLevelScriptStateNotify
        {
            SceneName = sceneName,
            ScriptId = scriptId,
            State = (int)GetState(sceneName, scriptId)
        };
    }

    private ScriptRuntimeState GetOrCreateRuntime(string sceneName, int scriptId)
    {
        if (!_byScene.TryGetValue(sceneName, out var dict))
        {
            dict = [];
            _byScene[sceneName] = dict;
        }
        if (!dict.TryGetValue(scriptId, out var rt))
        {
            rt = new ScriptRuntimeState();
            dict[scriptId] = rt;
        }
        return rt;
    }

    private bool IsRetiredStoryScript(string sceneName, int scriptId) =>
        StoryScenePhases.IsRetiredStealth(sceneName, scriptId,
            StateContext?.MissionState?.Invoke(StoryScenePhases.StealthMission) ?? 0) ||
        StoryScenePhases.IsRetiredResearchBoss(sceneName, scriptId,
            StateContext?.MissionState?.Invoke(StoryScenePhases.ResearchBossMission) ?? 0) ||
        sceneName == RemainingSideMissions.Park && StoryScenePhases.ParkTerminalControllers.Contains(scriptId) &&
        StoryScenePhases.IsRetiredParkTerminal(sceneName, scriptId,
            StateContext?.MissionState?.Invoke(StoryScenePhases.ParkTerminalMission) ?? 0);

    private LevelScriptState GetState(string sceneName, int scriptId) =>
        !ScriptAllowed(sceneName, scriptId) || IsRetiredStoryScript(sceneName, scriptId) ? LevelScriptState.Disabled :
        _byScene.TryGetValue(sceneName, out var d) && d.TryGetValue(scriptId, out var r)
            ? r.State
            : LevelScriptState.Enabled;

    private bool SetState(string sceneName, int scriptId, LevelScriptState next)
    {
        if (next != LevelScriptState.Disabled && IsRetiredStoryScript(sceneName, scriptId)) return false;
        if (next != LevelScriptState.Disabled && !ScriptAllowed(sceneName, scriptId)) return false;
        if (next != LevelScriptState.Disabled && _retiredDialogScripts.Contains((sceneName, scriptId))) return false;
        var rt = GetOrCreateRuntime(sceneName, scriptId);
        if (rt.State == next) return false;
        rt.State = next;
        return true;
    }

    private static LevelScriptState GetInitialState(string sceneName, int scriptId) => (sceneName, scriptId) switch
    {
        ("map01_dg003", 10002) or ("map01_dg003", 19) => LevelScriptState.Active,
        ("map01_dg001", 1) or ("map01_dg001", 10000) => LevelScriptState.Active,
        ("map01_lv001", 70001) or ("map01_lv001", 70010) or ("map01_lv001", 30018) => LevelScriptState.Active,
        ("map01_lv002", 3) => LevelScriptState.Active,
        _ => LevelScriptState.Enabled
    };

    public static Dictionary<string, DynamicParameter> ConvertProperties(List<LvProperty> properties)
    {
        var map = new Dictionary<string, DynamicParameter>(StringComparer.Ordinal);
        foreach (var prop in properties)
        {
            if (prop.Value == null) continue;
            int realType = prop.Value.Type;
            var arr = prop.Value.ValueArray;
            var param = new DynamicParameter { RealType = realType };

            switch (realType)
            {
                case 1 or 2: // Bool / BoolList
                    param.ValueType = realType;
                    param.ValueBoolList.AddRange(arr.Select(x => x.ValueBit64 != 0));
                    break;
                case 5: // Float
                    long first = arr.Count > 0 ? arr[0].ValueBit64 : 0;
                    if (first < 0)
                    {
                        param.ValueType = 3;
                        param.ValueIntList.AddRange(arr.Select(x => x.ValueBit64));
                    }
                    else
                    {
                        param.ValueType = 5;
                        param.ValueFloatList.AddRange(arr.Select(x => BitConverter.Int32BitsToSingle((int)x.ValueBit64)));
                    }
                    break;
                case 6 or 11 or 12: // FloatList / Vector3 / Vector3List
                    param.ValueType = 6;
                    param.ValueFloatList.AddRange(arr.Select(x => BitConverter.Int32BitsToSingle((int)x.ValueBit64)));
                    break;
                case 7 or 9 or 15 or 28 or 34: // String scalar-ish
                    param.ValueType = 7;
                    param.ValueStringList.AddRange(arr.Select(x => x.ValueString ?? string.Empty));
                    break;
                case 8 or 10 or 16 or 29: // String lists
                    param.ValueType = 8;
                    param.ValueStringList.AddRange(arr.Select(x => x.ValueString ?? string.Empty));
                    break;
                case 0 or 35: // Invalid / ENum
                    param.ValueType = 0;
                    break;
                default: // Int / IntList / EntityPtr / LevelScriptPtr / UInt / etc.
                    param.ValueType = realType is 4 or 14 or 18 or 25 or 27 or 31 or 33 ? 4 : 3;
                    param.ValueIntList.AddRange(arr.Select(x => x.ValueBit64));
                    break;
            }
            map[prop.Key] = param;
        }
        return map;
    }
}
