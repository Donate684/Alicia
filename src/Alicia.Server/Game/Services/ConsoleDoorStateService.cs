using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reviewed console-to-event recovery using the original door script's
/// pure resume branch. Does not replay the camera sequence or infer map-wide doors.</summary>
public static class ConsoleDoorStateService
{
    private const string Map = "map01_lv006";
    private const int Owner = 30007;
    private const string GraphHash = "EFFB1EC73FB44832F486EBF6B09CFB80E2F117E90FF33D9FFDA79FA0C22C9A8A";
    private static readonly Dictionary<ulong, string> TargetTemplates = new()
    {
        [30472] = "int_edoor_lbcamp_v3", [30542] = "int_edoor_experbase_v2",
        [30463] = "int_door_interactive_door", [30620] = "int_trigger_narrative_uber"
    };

    public static async Task SyncAsync(SessionContext ctx, SceneData? scene)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != Map || player.CurrentScene != Map || player.PendingTeleportOnSceneLoad ||
            !player.Missions.HasMission("mission_mai_e2m5") ||
            !scene.InteractivesById.TryGetValue(30471, out var console) || console.EntityDataIdKey != "int_console_union_spl" ||
            player.IsEntityDead(30471) || !player.TryGetInteractiveBool(30471, "is_on", out bool on) || !on ||
            !scene.ScriptsById.TryGetValue(Owner, out var script) || string.IsNullOrEmpty(script.EmbeddedActionMap) ||
            player.LevelScripts.GetScriptState(Map, Owner) != LevelScriptState.Enabled ||
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script.EmbeddedActionMap))) != GraphHash) return;
        var condition = ctx.Tables.Missions.Get("mission_mai_e2m5")?.Quests
            .SingleOrDefault(q => q.QuestId == "mission_mai_e2m5_q#17")?.Objectives.SingleOrDefault()?.Condition;
        if (condition is not { Type: "CheckInteractiveBool", TargetId: 30471, PropertyKey: "is_on", TargetBool: true } ||
            condition.SceneId != Map) return;

        // Original OnScriptStart35→36(doorOpened)→37..40 is the pure resume
        // branch: three doors and its linked narrative terminal, no waits/camera.
        var graph = script.GetParsedGraph()!;
        var updates = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
        int next = 37;
        while (next != -1)
        {
            var action = graph.ActionsById[next];
            ulong id = action.GetProperty("_target").GetProperty("constValue").GetProperty("logicId").GetUInt64();
            string key = action.GetProperty("_path").GetProperty("constValue").GetProperty("key0").GetString()!;
            if (!scene.InteractivesById.TryGetValue(id, out var actor) ||
                !TargetTemplates.TryGetValue(id, out string? expected) || actor.EntityDataIdKey != expected) return;
            if (player.IsEntityDead(id))
            {
                if (id == 30620) { next = action.GetProperty("_nextID").GetInt32(); continue; }
                return;
            }
            if (!player.TryGetInteractiveBool(id, key, out bool value) || !value)
                updates[id] = new() { [key] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } };
            next = action.GetProperty("_nextID").GetInt32();
        }
        bool flag = player.LevelScripts.GetProperty(Map, Owner, "doorOpened") is { } opened && LevelScriptManager.IsBoolTrue(opened);
        if (updates.Count == 0 && flag) return;
        var world = player.ExportWorldSave();
        if (!world.InteractivePropertiesByScene.TryGetValue(Map, out var properties))
            world.InteractivePropertiesByScene[Map] = properties = [];
        foreach (var (id, delta) in updates)
        {
            if (!properties.TryGetValue(id, out var target)) properties[id] = target = [];
            foreach (var (key, value) in delta) target[key] = SavedDynamicParam.FromDynamic(value);
        }
        var scripts = player.LevelScripts.ExportSave();
        if (!scripts.PropertiesByScene.TryGetValue(Map, out var byScript)) scripts.PropertiesByScene[Map] = byScript = [];
        if (!byScript.TryGetValue(Owner, out var scriptProps)) byScript[Owner] = scriptProps = [];
        var trueParam = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        scriptProps["doorOpened"] = SavedDynamicParam.FromDynamic(trueParam);
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { World = world, LevelScripts = scripts })) return;
        player.LevelScripts.UpdateProperties(Map, Owner, new() { ["doorOpened"] = trueParam }, scene);
        if (!flag)
            await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty
                { SceneName = Map, ScriptId = Owner, Properties = new() { ["doorOpened"] = trueParam }, ClientOperate = false });
        foreach (var (id, delta) in updates)
        {
            player.UpdateInteractiveProperties(id, delta);
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                { SceneName = Map, Id = id, Properties = delta, ClientOperate = false });
        }
        ctx.Log("INFO", "Door", "Reconciled original console30471 resume branch of script30007.");
    }
}
