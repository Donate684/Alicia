using System.Globalization;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Bounded reconstruction for actionless owners whose declared per-enemy bools
/// are the current quest's death-state predicates. This is not kill-count credit
/// and does not execute or replace authored graphs. See PERIPHERAL_PARK_ENEMIES.md.
/// </summary>
public sealed class EnemyDeathPropertyService(ISessionEventDispatcher events)
{
    private static readonly string[] GraphLists = ["headerList", "actionList", "getterList"];

    public async Task SyncAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        if (interest.PendingTeleportOnSceneLoad) return;
        var scene = ctx.LevelData.GetScene(interest.CurrentScene);
        if (scene == null) return;

        var predicates = interest.Missions.ActiveQuests.Values.Where(q => q.QuestState == 2)
            .SelectMany(q => interest.Missions.ResolveQuestDefinition(q.QuestId, ctx.Tables.Missions)?.Objectives ?? [])
            .SelectMany(o => Leaves(o.Condition)).ToList();
        foreach (var script in scene.LevelScripts)
        {
            if (interest.LevelScripts.GetScriptState(scene.SceneId, script.ScriptId) != LevelScriptState.Active ||
                !IsActionlessOwner(script)) continue;
            var bindings = BindDeathProperties(script, scene, predicates);
            if (bindings == null) continue;

            var observed = new Dictionary<string, DynamicParameter>();
            var changed = new Dictionary<string, DynamicParameter>();
            foreach (var (id, key) in bindings)
            {
                if (!interest.IsEntityDead(id)) continue; // Hide/AOI absence is never death.
                var current = interest.LevelScripts.GetProperty(scene.SceneId, script.ScriptId, key);
                if (current is not { RealType: 1, ValueBoolList.Count: 1 }) continue;
                var value = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
                observed[key] = value;
                if (!current.ValueBoolList[0]) changed[key] = value;
            }
            if (observed.Count == 0) continue;

            if (changed.Count > 0)
            {
                // Save a detached candidate before publishing either properties or
                // quest progress. A failure leaves runtime predicates untouched.
                var candidate = interest.LevelScripts.ExportSave();
                if (!candidate.PropertiesByScene.TryGetValue(scene.SceneId, out var properties))
                    candidate.PropertiesByScene[scene.SceneId] = properties = [];
                if (!properties.TryGetValue(script.ScriptId, out var values))
                    properties[script.ScriptId] = values = [];
                foreach (var (key, value) in changed) values[key] = SavedDynamicParam.FromDynamic(value);
                if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()) ||
                    !PlayerSaveManager.TrySaveLevelScripts(interest.Uid, candidate))
                {
                    ctx.Log("WARN", "Combat", "Could not persist reconstructed enemy death properties; will retry on requirement sync.");
                    continue;
                }
                interest.LevelScripts.UpdateProperties(scene.SceneId, script.ScriptId, changed, scene);
                await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty {
                    SceneName = scene.SceneId, ScriptId = script.ScriptId, Properties = changed, ClientOperate = false });
                ctx.Log("INFO", "Combat", $"Reconstructed declared death properties: scene={scene.SceneId}, owner={script.ScriptId}, keys=[{string.Join(',', changed.Keys)}].");
            }

            // Re-evaluate persisted true values too, covering a reconnect between
            // the property save and mission save without granting twice.
            var update = interest.Missions.EvaluatePropertyConditions(scene.SceneId, script.ScriptId, observed,
                ctx.Tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
            if (!update.HasAnyChange) continue;
            await events.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    /// <summary>
    /// Admission uses the entire source declaration/ownership set, never just a
    /// suffix on a live property. The recovered client graph has no producer;
    /// interpreting these exact predicates as current death state is an explicit
    /// reconstruction, not evidence of an original server action graph.
    /// </summary>
    private static Dictionary<ulong, string>? BindDeathProperties(
        LvLevelScript script,
        SceneData scene,
        IReadOnlyList<ConditionDefinition> predicates)
    {
        var owned = scene.Enemies.Where(e => e.BelongLevelScriptId == script.ScriptId).ToList();
        if (owned.Count == 0 || owned.Any(e => e.Respawnable) || script.Properties.Count != owned.Count ||
            owned.Select(e => e.LevelLogicId).Distinct().Count() != owned.Count) return null;

        // Every declaration must bind exactly one authored owned enemy and
        // an explicit true bool predicate of a currently processing quest.
        // Other property names/types and ambiguous sets remain unsupported.
        var bindings = new Dictionary<ulong, string>();
        foreach (var enemy in owned)
        {
            string key = enemy.LevelLogicId.ToString(CultureInfo.InvariantCulture) + "Dead";
            var declarations = script.Properties.Where(p => p.Key == key).ToList();
            if (declarations.Count != 1 || declarations[0].Value is not { Type: 1, ValueArray.Count: 1 } declaration ||
                declaration.ValueArray[0].ValueBit64 != 0 ||
                !predicates.Any(c => c.Type == "CheckLevelScriptPropertyBool" && c.TargetBool == true &&
                    c.ScriptId == script.ScriptId && c.PropertyKey == key &&
                    string.Equals(c.SceneId, scene.SceneId, StringComparison.OrdinalIgnoreCase))) return null;
            bindings.Add(enemy.LevelLogicId, key);
        }
        return bindings;
    }

    private static IEnumerable<ConditionDefinition> Leaves(ConditionDefinition? condition)
    {
        if (condition == null) yield break;
        if (condition.SubConditions.Count == 0) yield return condition;
        else foreach (var child in condition.SubConditions)
            foreach (var leaf in Leaves(child)) yield return leaf;
    }

    private static bool IsActionlessOwner(LvLevelScript script)
    {
        if (script.DefaultDisabled || script.StartShapeList.Count != 0 || script.ActiveShapeList.Count != 0 ||
            !string.IsNullOrEmpty(script.RefActionMapPath) || string.IsNullOrEmpty(script.EmbeddedActionMap)) return false;
        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("dataMap", out var map) ||
                map.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("paramBlackboard", out var blackboard) ||
                blackboard.ValueKind != JsonValueKind.Object ||
                !blackboard.TryGetProperty("value", out var parameters) ||
                parameters.ValueKind != JsonValueKind.Array || parameters.GetArrayLength() != 0) return false;
            return GraphLists.All(key =>
                map.TryGetProperty(key, out var list) && list.ValueKind == JsonValueKind.Array && list.GetArrayLength() == 0);
        }
        catch (JsonException) { return false; }
    }
}
