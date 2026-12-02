using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reconcile a pure, source-authored barrier opening branch without
/// replaying OnScriptActive, starting scripts, dialogs, waits or other effects.</summary>
public static class BarrierVisibilityProjection
{
    public static async Task SyncAsync(SessionContext ctx, SceneData? scene)
    {
        var player = ctx.Interest;
        if (scene == null || scene.SceneId != player.CurrentScene || player.PendingTeleportOnSceneLoad) return;
        var hide = new HashSet<ulong>();
        foreach (var owner in scene.LevelScripts)
        {
            if (player.LevelScripts.GetScriptState(scene.SceneId, owner.ScriptId) != LevelScriptState.Active ||
                !TryGetOpening(scene, owner, out int source, out string property, out var targets)) continue;
            var value = player.LevelScripts.GetProperty(scene.SceneId, source, property);
            if (value is not { ValueType: 1, ValueBoolList.Count: 1 } || !value.ValueBoolList[0]) continue;
            hide.UnionWith(targets);
        }
        if (hide.Count == 0) return;
        var world = player.ExportWorldSave();
        world.HiddenEntitiesByScene ??= new(StringComparer.OrdinalIgnoreCase);
        world.HiddenEntitiesByScene.TryGetValue(scene.SceneId, out var previous);
        hide.ExceptWith(previous ?? []);
        if (hide.Count == 0) return;
        world.HiddenEntitiesByScene[scene.SceneId] = [.. previous ?? [], .. hide];
        world.RevealedEntities.RemoveAll(hide.Contains);
        // Persist detached visibility before changing runtime or publishing22.
        if (!PlayerSaveManager.TrySaveWorld(player.Uid, world))
        {
            ctx.Log("WARN", "Barrier", "Could not persist source barrier opening; visibility unchanged.");
            return;
        }
        var leave = player.HideEntities(hide);
        if (leave != null) await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        ctx.Log("INFO", "Barrier", $"Applied pure authored opening in {scene.SceneId}: [{string.Join(',', hide)}].");
    }

    private static bool TryGetOpening(SceneData scene, LvLevelScript owner, out int source,
        out string property, out HashSet<ulong> targets)
    {
        source = 0; property = ""; targets = [];
        var graph = owner.GetParsedGraph();
        if (graph is not { HasDataMap: true, ParseError: null }) return false;
        var headers = graph.Headers.Where(h => h.Type == "OnScriptActive").ToList();
        if (headers.Count != 1 || !graph.ActionsById.TryGetValue(headers[0].NextId, out var branch) ||
            Type(branch) != "IfElseAction" || Int(branch, "_nextID") != -1 ||
            !branch.TryGetProperty("_condition", out var condition) || Int(condition, "paramSource") != -1 ||
            Int(condition, "idRef") is not int getterId || !graph.GettersById.TryGetValue(getterId, out var getter) ||
            Type(getter) != "GetLevelScriptPropertyBool" || !Literal(getter, "_target", out var target) ||
            Int(target, "scriptId") is not > 0 || !Literal(getter, "_path", out var path) ||
            path.ValueKind != JsonValueKind.String) return false;
        source = Int(target, "scriptId")!.Value; property = path.GetString()!;
        if (source == owner.ScriptId || string.IsNullOrEmpty(property) || !scene.ScriptsById.ContainsKey(source)) return false;
        int next = Int(branch, "_onTrueID") ?? -1;
        var seen = new HashSet<int>();
        bool hasBarrier = false;
        while (next != -1)
        {
            if (!seen.Add(next) || seen.Count > 32 || !graph.ActionsById.TryGetValue(next, out var action) ||
                Type(action) != "HideEntity" || !Literal(action, "_target", out var entity) ||
                Int(entity, "logicId") is not > 0 || !Literal(action, "_reason", out var reason) ||
                reason.ValueKind != JsonValueKind.Number || !reason.TryGetInt32(out int reasonId) || reasonId != 0 ||
                !Literal(action, "_waitForCallback", out var wait) || wait.ValueKind != JsonValueKind.False ||
                !action.TryGetProperty("_sceneId", out var sceneParam) || Int(sceneParam, "paramSource") != 2 ||
                !sceneParam.TryGetProperty("path", out var scenePath) || scenePath.ValueKind != JsonValueKind.String ||
                scenePath.GetString() != "current_scene_id") return false;
            ulong id = (ulong)Int(entity, "logicId")!.Value;
            if (!scene.InteractivesById.TryGetValue(id, out var actor) || actor.BelongLevelScriptId != owner.ScriptId) return false;
            bool barrier = actor.EntityDataIdKey.StartsWith("int_barrier", StringComparison.Ordinal);
            if (!barrier && actor.EntityDataIdKey != "int_trigger_volume") return false;
            hasBarrier |= barrier; targets.Add(id);
            if (Int(action, "_nextID") is not int successor) return false;
            next = successor;
        }
        return hasBarrier && targets.Count > 0;
    }

    private static bool Literal(JsonElement node, string key, out JsonElement value)
    {
        value = default;
        return node.TryGetProperty(key, out var parameter) && Int(parameter, "paramSource") == 0 &&
            parameter.TryGetProperty("constValue", out value);
    }
    private static int? Int(JsonElement value, string key) => value.ValueKind == JsonValueKind.Object &&
        value.TryGetProperty(key, out var number) && number.ValueKind == JsonValueKind.Number &&
        number.TryGetInt32(out int result) ? result : null;
    private static string Type(JsonElement value) => value.TryGetProperty("$type", out var type)
        ? (type.GetString() ?? "").Split(',')[0].Split('.')[^1] : "";
}
