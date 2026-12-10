using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Original local TeleportToPosition → GetTargetPropertyVector3 dependencies.
/// Service-only save groups must remain available outside spatial AOI.</summary>
public static class ScriptReturnPointResolver
{
    public sealed record Reference(int Owner, ulong Actor);

    public static List<Reference> GetReferences(SceneData scene, LevelScriptManager scripts)
    {
        var result = new List<Reference>();
        var runtimes = scripts.GetSceneRuntimes(scene.SceneId);
        if (runtimes == null) return result;
        foreach (var (owner, runtime) in runtimes)
        {
            if (runtime.State != LevelScriptState.Active || !scene.ScriptsById.TryGetValue(owner, out var script) ||
                script.GetParsedGraph() is not { } graph || !string.IsNullOrEmpty(graph.ParseError) ||
                graph.HasDuplicateGetterIds) continue;
            foreach (var node in graph.Actions)
            {
                var action=node.Element;
                if (!IsType(action, "TeleportToPosition") || graph.Actions.Count(n=>n.Id==node.Id)!=1) continue;
                if (!action.TryGetProperty("_sceneId", out var sceneParam) ||
                    !IsCurrentScene(sceneParam, scene.SceneId) || !action.TryGetProperty("_position", out var position) ||
                    !IsSource(position, -1) || !position.TryGetProperty("idRef", out var rid) || !rid.TryGetInt32(out int id) ||
                    !graph.GettersById.TryGetValue(id, out var getter) || !IsType(getter, "GetTargetPropertyVector3") ||
                    !getter.TryGetProperty("_path", out var property) || !IsPositionPath(property) ||
                    !getter.TryGetProperty("_target", out var target) || ResolveTarget(target, runtime) is not { } actorId ||
                    !scene.InteractivesById.TryGetValue(actorId, out var actor) || actor.EntityDataIdKey != "int_save_group" ||
                    actor.BelongLevelScriptId != owner || actor.DefaultHide) continue;
                result.Add(new(owner, actorId));
            }
        }
        return result.Distinct().ToList();
    }

    public static bool TryResolve(SceneData? scene, SceneInterestManager player, out Vector position)
    {
        position = new();
        if (scene == null || scene.SceneId != player.CurrentScene) return false;
        var references = GetReferences(scene, player.LevelScripts).Where(r => !player.IsEntityDead(r.Actor) &&
            // A consumed controller may remain Active after its cinematic.
            !(player.LevelScripts.GetProperty(scene.SceneId, r.Owner, "Used") is { } used && LevelScriptManager.IsBoolTrue(used)))
            .Where(r => player.Visibility.IsEligibleForStreaming(scene.InteractivesById[r.Actor]))
            .ToList();
        if (references.Count != 1) return false;
        var value = player.GetInteractiveProperties(references[0].Actor)?.GetValueOrDefault("position");
        if (value is not { ValueType: 6, RealType: 11, ValueFloatList.Count: 3 } || value.ValueFloatList.Any(v => !float.IsFinite(v))) return false;
        var v = value.ValueFloatList;
        if (v.All(n => n == 0)) return false;
        position = new(v[0], v[1], v[2]);
        return true;
    }

    public static HashSet<ulong> GetNativeDependencies(SceneData scene, LevelScriptManager scripts)
    {
        var ids=GetReferences(scene,scripts).Select(r=>r.Actor).ToHashSet();
        // Native Hub script 5 reads the saved console state on activation to choose the railcar decoration.
        if (scene.SceneId == "map01_lv001" &&
            scene.InteractivesById.GetValueOrDefault(30277UL) is { EntityDataIdKey: "int_console_union", DefaultHide: false } &&
            scene.ScriptsById.GetValueOrDefault(5)?.GetParsedGraph() is { } hub &&
            hub.HasHeader("OnScriptActive") && hub.GettersById.TryGetValue(72, out var console) &&
            IsType(console, "GetTargetPropertyBool") &&
            console.TryGetProperty("_target", out var targetParam) && IsSource(targetParam, 0) &&
            targetParam.TryGetProperty("constValue", out var targetValue) && targetValue.ValueKind == JsonValueKind.Object &&
            targetValue.TryGetProperty("logicId", out var consoleId) &&
            consoleId.TryGetUInt64(out ulong railcarConsole) && railcarConsole == 30277)
            ids.Add(railcarConsole);
        foreach(var (owner,runtime) in scripts.GetSceneRuntimes(scene.SceneId) ?? new Dictionary<int,ScriptRuntimeState>())
        {
            if(runtime.State!=LevelScriptState.Active ||
                runtime.Properties.GetValueOrDefault("Used") is { } used && LevelScriptManager.IsBoolTrue(used) ||
                !scene.ScriptsById.TryGetValue(owner,out var script) || script.GetParsedGraph() is not { } graph ||
                !string.IsNullOrEmpty(graph.ParseError) || graph.HasDuplicateGetterIds) continue;
            // The music beat drives the scan. Its trigger volumes can extend well beyond
            // their AOI centers and the charge plays on a separate, distant emitter.
            if (graph.HasHeader("OnMusicBeatEvent") && graph.HasHeader("OnSafeZoneScanHit"))
            {
                foreach (ulong id in graph.ReferencedLogicIds)
                {
                    if (scene.InteractivesById.TryGetValue(id, out var actor) &&
                        actor.BelongLevelScriptId == owner && !actor.DefaultHide &&
                        actor.EntityDataIdKey is "int_gameplay_anchorwave" or "int_gameplay_anchorwave_securityzone")
                        ids.Add(id);
                }
            }
            foreach(var getter in graph.GettersById.Values)
            {
                if(!IsType(getter,"GetTargetPropertyBool") || !getter.TryGetProperty("_target",out var target) ||
                    ResolveTarget(target,runtime) is not { } id || !scene.InteractivesById.TryGetValue(id,out var actor) ||
                    actor.BelongLevelScriptId!=owner || actor.DefaultHide || actor.EntityDataIdKey!="int_attacked_WaveCore" ||
                    !getter.TryGetProperty("_path",out var property) || !IsSource(property,0) ||
                    !property.TryGetProperty("constValue",out var path) || path.ValueKind!=JsonValueKind.Object || !path.TryGetProperty("key0",out var key) ||
                    key.GetString()!="is_on" || !path.TryGetProperty("lengthMinusOne",out var length) || !length.TryGetInt32(out int size) || size!=0) continue;
                ids.Add(id);
            }
        }
        return ids;
    }

    private static bool IsType(JsonElement node, string name) =>
        node.TryGetProperty("$type", out var type) && type.GetString()?.Split(',')[0].EndsWith("." + name, StringComparison.Ordinal) == true;
    private static bool IsSource(JsonElement node, int expected) =>
        node.TryGetProperty("paramSource", out var source) && source.TryGetInt32(out int value) && value == expected;
    private static bool IsCurrentScene(JsonElement node, string scene) =>
        IsSource(node, 2) && node.TryGetProperty("path", out var path) && path.GetString() == "current_scene_id" ||
        IsSource(node, 0) && node.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.String && value.GetString() == scene;
    private static bool IsPositionPath(JsonElement node) => IsSource(node, 0) &&
        node.TryGetProperty("constValue", out var path) && path.ValueKind == JsonValueKind.Object &&
        path.TryGetProperty("lengthMinusOne", out var length) && length.TryGetInt32(out int size) && size == 0 &&
        path.TryGetProperty("key0", out var key) && key.GetString() == "position";

    private static ulong? ResolveTarget(JsonElement target, ScriptRuntimeState runtime)
    {
        if (IsSource(target, 0) && target.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.Object &&
            value.TryGetProperty("logicId", out var logic) && logic.TryGetUInt64(out ulong id) && id != 0) return id;
        if (!IsSource(target, 1) || !target.TryGetProperty("path", out var path) ||
            !runtime.Blackboard.TryGetValue(path.GetString() ?? "", out var parameter) ||
            parameter.RealType != 13 || parameter.ValueIntList.Count != 1 || parameter.ValueIntList[0] <= 0) return null;
        return (ulong)parameter.ValueIntList[0];
    }
}
