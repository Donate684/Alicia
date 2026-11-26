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

/// <summary>
/// Manages per-scene LevelScript state machines, property blackboards, spatial proximity activation,
/// and quest/dialog/event triggers.
/// </summary>
public sealed partial class LevelScriptManager
{
    private readonly Dictionary<string, Dictionary<int, ScriptRuntimeState>> _byScene = new(StringComparer.OrdinalIgnoreCase);

    public void ResetAll() => _byScene.Clear();

    public void LoadFromSave(LevelScriptSaveState save)
    {
        _byScene.Clear();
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
                {
                    rt.Properties[k] = new DynamicParameter
                    {
                        ValueType = sp.ValueType,
                        RealType = sp.RealType,
                        ValueBoolList = [.. sp.ValueBoolList],
                        ValueIntList = [.. sp.ValueIntList],
                        ValueFloatList = [.. sp.ValueFloatList],
                        ValueStringList = [.. sp.ValueStringList]
                    };
                }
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
                    p => new SavedDynamicParam
                    {
                        ValueType = p.Value.ValueType,
                        RealType = p.Value.RealType,
                        ValueBoolList = [.. p.Value.ValueBoolList],
                        ValueIntList = [.. p.Value.ValueIntList],
                        ValueFloatList = [.. p.Value.ValueFloatList],
                        ValueStringList = [.. p.Value.ValueStringList]
                    });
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
        }
    }

    public void ResetScene(string sceneName, SceneData? sceneData)
    {
        _byScene.Remove(sceneName);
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
                State = (int)rt.State,
                Properties = new Dictionary<string, DynamicParameter>(rt.Properties)
            };
        }).ToList();
    }

    public bool SetClientActive(string sceneName, int scriptId, bool isActive, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        if (GetState(sceneName, scriptId) == LevelScriptState.Disabled)
            return false;

        return SetState(sceneName, scriptId, isActive ? LevelScriptState.Active : LevelScriptState.Enabled);
    }

    public bool ForceSetState(string sceneName, int scriptId, LevelScriptState state, SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        return SetState(sceneName, scriptId, state);
    }

    public LevelScriptState GetScriptState(string sceneName, int scriptId) => GetState(sceneName, scriptId);

    public bool CanActivateScript(
        string sceneName, int scriptId, SceneData? sceneData, Func<string, bool>? isQuestProcessing)
    {
        SyncScene(sceneName, sceneData);
        if (GetState(sceneName, scriptId) == LevelScriptState.Disabled)
            return false;

        if (isQuestProcessing == null || sceneData == null || !sceneData.ScriptsById.TryGetValue(scriptId, out var script))
            return true;
        if (string.IsNullOrEmpty(script.EmbeddedActionMap))
            return true;

        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap))
                return true;
            var getters = dataMap.TryGetProperty("getterList", out var gProp) ? gProp : default;
            return RequiredProcessingQuestsPass(getters, isQuestProcessing);
        }
        catch
        {
            return true;
        }
    }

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

    public List<int> OnPropertyUpdated(
        string sceneName,
        int scriptId,
        Dictionary<string, DynamicParameter> props,
        SceneData? sceneData)
    {
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        // Once prologue intro FMV (10002) finishes, start the White Space awakening timeline (script 5)
        // and passive level trigger scripts in map01_dg003 that lack explicit spatial Start/Active shapes
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            scriptId == 10002 &&
            props.TryGetValue("isBeginFMVOver", out var fmvOver) &&
            IsBoolTrue(fmvOver))
        {
            foreach (int sid in new[] { 5, 15, 17, 18, 21, 22, 20006 })
            {
                if (SetState(sceneName, sid, LevelScriptState.Active))
                    activated.Add(sid);
            }
        }

        return activated;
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
            State = (int)rt.State
        };
    }

    public List<int> ActivateEligibleProximateScripts(
        string sceneName,
        Vector playerPos,
        SceneData? sceneData,
        Func<string, bool>? isQuestProcessing = null)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (GetState(sceneName, script.ScriptId) != LevelScriptState.Enabled)
                continue;

            bool inZone = script.StartShapeList.Any(s => ShapeContains(s, playerPos))
                       || script.ActiveShapeList.Any(s => ShapeContains(s, playerPos));
            if (!inZone || string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;

            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap))
                    continue;

                var headers = dataMap.TryGetProperty("headerList", out var hProp) ? hProp : default;
                var getters = dataMap.TryGetProperty("getterList", out var gProp) ? gProp : default;

                if (!HasRootHeader(headers, "OnScriptStart", out var rootStart))
                    continue;

                var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
                if (!ValidatePasses(rootStart, getters, rt.Properties))
                    continue;
                if (isQuestProcessing != null && !RequiredProcessingQuestsPass(getters, isQuestProcessing))
                    continue;

                if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                    activated.Add(script.ScriptId);
            }
            catch { }
        }

        return activated;
    }

    private static bool RequiredProcessingQuestsPass(JsonElement getters, Func<string, bool> isQuestProcessing)
    {
        if (getters.ValueKind != JsonValueKind.Array) return true;
        foreach (var g in getters.EnumerateArray())
        {
            if (ShortTypeName(g) != "CheckMissionQuestIdIsProcessing")
                continue;
            string? qid = GetNestedConstString(g, "_missionId");
            if (!string.IsNullOrEmpty(qid) && !isQuestProcessing(qid))
                return false;
        }
        return true;
    }

    public List<int> ActivateServerTriggeredScripts(string sceneName, SceneData? sceneData)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (GetState(sceneName, script.ScriptId) != LevelScriptState.Enabled)
                continue;
            if (script.StartShapeList.Count > 0 || script.ActiveShapeList.Count > 0 || string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;

            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap) ||
                    !dataMap.TryGetProperty("headerList", out var headers))
                    continue;

                if (!HasRootHeader(headers, "OnScriptActive", out _))
                    continue;

                var rt = GetOrCreateRuntime(sceneName, script.ScriptId);
                if (rt.Properties.TryGetValue("isOver", out var isOver) &&
                    isOver.ValueBoolList.Count > 0 && isOver.ValueBoolList[0])
                    continue;

                if (SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                    activated.Add(script.ScriptId);
            }
            catch { }
        }

        return activated;
    }

    public List<int> OnCustomEvent(string sceneName, string eventName, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            ShortTypeName(h) == "OnCustomEvent" &&
            GetNestedConstString(h, "_eventKey") == eventName);

    public List<int> OnDialogFinished(string sceneName, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h => ShortTypeName(h) == "OnServerDialogExit");

    public List<int> OnGuideGroupCompleted(string sceneName, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h => ShortTypeName(h) == "OnGuideGroupComplete");

    public List<int> OnQuestStateChanged(string sceneName, string questId, int newState, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            ShortTypeName(h) == "OnQuestStateChanged" &&
            GetNestedConstString(h, "_filtedQuestId") == questId &&
            GetNestedConstInt(h, "_filtedNewState") == newState);

    public List<int> OnMissionStateChanged(string sceneName, string missionId, int newState, SceneData? sceneData) =>
        MatchAndActivate(sceneName, sceneData, h =>
            ShortTypeName(h) == "OnMissionStateChanged" &&
            GetNestedConstString(h, "_filtedMissionId") == missionId &&
            GetNestedConstInt(h, "_filtedNewState") == newState);

    private List<int> MatchAndActivate(string sceneName, SceneData? sceneData, Func<JsonElement, bool> predicate)
    {
        if (sceneData == null) return [];
        SyncScene(sceneName, sceneData);
        var activated = new List<int>();

        foreach (var script in sceneData.LevelScripts)
        {
            if (string.IsNullOrEmpty(script.EmbeddedActionMap))
                continue;
            try
            {
                using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!doc.RootElement.TryGetProperty("dataMap", out var dataMap) ||
                    !dataMap.TryGetProperty("headerList", out var headers) ||
                    headers.ValueKind != JsonValueKind.Array)
                    continue;

                bool matched = false;
                foreach (var h in headers.EnumerateArray())
                {
                    if (predicate(h)) { matched = true; break; }
                }

                if (matched && SetState(sceneName, script.ScriptId, LevelScriptState.Active))
                    activated.Add(script.ScriptId);
            }
            catch { }
        }

        return activated;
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

    private LevelScriptState GetState(string sceneName, int scriptId) =>
        _byScene.TryGetValue(sceneName, out var d) && d.TryGetValue(scriptId, out var r)
            ? r.State
            : LevelScriptState.Enabled;

    private bool SetState(string sceneName, int scriptId, LevelScriptState next)
    {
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
        _ => LevelScriptState.Enabled
    };

    private static bool ShapeContains(LvShape shape, Vector pos)
    {
        float dx = pos.X - shape.Offset.X;
        float dy = pos.Y - shape.Offset.Y;
        float dz = pos.Z - shape.Offset.Z;

        if (shape.ShapeType == 1 && shape.Size != null && (shape.Size.X > 0 || shape.Size.Z > 0))
        {
            float halfX = shape.Size.X * 0.5f;
            float halfY = shape.Size.Y > 0 ? shape.Size.Y * 0.5f : 50f;
            float halfZ = shape.Size.Z * 0.5f;
            return MathF.Abs(dx) <= halfX && MathF.Abs(dy) <= halfY && MathF.Abs(dz) <= halfZ;
        }

        return dx * dx + dy * dy + dz * dz <= shape.Radius * shape.Radius;
    }

    private static bool HasRootHeader(JsonElement headers, string expectedType, out JsonElement matched)
    {
        matched = default;
        if (headers.ValueKind != JsonValueKind.Array) return false;
        foreach (var h in headers.EnumerateArray())
        {
            if (ShortTypeName(h) == expectedType &&
                h.TryGetProperty("_ID", out var idProp) && idProp.TryGetInt64(out long idVal) && idVal == 0)
            {
                matched = h;
                return true;
            }
        }
        return false;
    }

    private static bool ValidatePasses(JsonElement header, JsonElement getters, Dictionary<string, DynamicParameter> props)
    {
        if (!header.TryGetProperty("_validate", out var valProp) ||
            valProp.ValueKind != JsonValueKind.Object ||
            !valProp.TryGetProperty("idRef", out var refProp) ||
            !refProp.TryGetInt32(out int idRef))
            return true;

        return EvalGetter(idRef, getters, props);
    }

    private static bool EvalGetter(int id, JsonElement getters, Dictionary<string, DynamicParameter> props)
    {
        if (getters.ValueKind != JsonValueKind.Array) return true;
        foreach (var g in getters.EnumerateArray())
        {
            if (!g.TryGetProperty("_ID", out var idProp) || !idProp.TryGetInt32(out int gId) || gId != id)
                continue;

            string gType = ShortTypeName(g);
            if (gType == "BoolGetter")
            {
                string path = GetNestedPath(g, "_value");
                if (path.StartsWith("self_bb.", StringComparison.Ordinal))
                {
                    string key = path["self_bb.".Length..];
                    return props.TryGetValue(key, out var p) && p.ValueBoolList.Count > 0 && p.ValueBoolList[0];
                }
                return true;
            }
            if (gType == "BoolGetterInvert")
            {
                int innerId = g.TryGetProperty("_value", out var v) && v.TryGetProperty("idRef", out var ir) && ir.TryGetInt32(out int refId)
                    ? refId : id - 1;
                return !EvalGetter(innerId, getters, props);
            }
            return true;
        }
        return true;
    }

    private static string ShortTypeName(JsonElement elem)
    {
        if (!elem.TryGetProperty("$type", out var tProp)) return string.Empty;
        string raw = tProp.GetString() ?? string.Empty;
        int comma = raw.IndexOf(',');
        if (comma >= 0) raw = raw[..comma];
        int dot = raw.LastIndexOf('.');
        return dot >= 0 ? raw[(dot + 1)..] : raw;
    }

    private static string GetNestedConstString(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.String
            ? cv.GetString() ?? string.Empty : string.Empty;

    private static int? GetNestedConstInt(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.TryGetInt32(out int v)
            ? v : null;

    private static string GetNestedPath(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.String
            ? path.GetString() ?? string.Empty : string.Empty;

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
