using System.Security.Cryptography;
using System.Text;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Projects the authored warehouse receiver circuit during the E1m2 tutorial.</summary>
internal static class WarehouseTutorialCircuit
{
    internal const string ConnectQuest = "mission_mai_e1m2_q#115";
    private const string SwitchQuest = "mission_mai_e1m2_q#120";
    private const string OutroQuest = "mission_mai_e1m2_q#140";
    internal const ulong SwitchId = 70693;
    private const int OwnerId = 70008;
    private const ulong WireId = 70737;
    private const string ReceiverKey = "map01_lv001_power_port_1";
    // map01_lv001.sceneStateConditions selects "damaged" until this quest is completed.
    private const string HubRestoredQuest = "mission_mai_e1m8_q#9058d4";
    private const string OwnerGraphSha256 = "6FAC59AD2618BDB056E3B8296920CA945AB7C2BFE70DD53E7B4108E2738FAC55";

    private static bool MatchesLayout(SessionContext ctx, SceneData? scene) =>
        scene?.SceneId == RemainingSideMissions.Hub && ctx.Interest.CurrentScene == scene.SceneId &&
        ctx.Interest.Missions.GetScriptQuestState(HubRestoredQuest, ctx.Tables.Missions) != 3 &&
        scene.InteractivesById.GetValueOrDefault(DoorStateSync.WarehouseGate) is
            { EntityDataIdKey: "int_edoor_experbase_v1", BelongLevelScriptId: OwnerId } &&
        scene.InteractivesById.GetValueOrDefault(SwitchId) is
            { EntityDataIdKey: "int_eswitch_experbase_2", BelongLevelScriptId: OwnerId } control &&
        control.Properties.Any(p => p.Key == "target" &&
            p.Value is { Type: 13, ValueArray: [{ ValueBit64: (long)DoorStateSync.WarehouseGate }] }) &&
        control.ComponentProperties.GetValueOrDefault("ElectricNode")?.Any(p => p.Key == "connected_node_list" &&
            p.Value is { Type: 14, ValueArray: [{ ValueBit64: (long)WireId }] }) == true &&
        scene.InteractivesById.GetValueOrDefault(WireId) is { EntityDataIdKey: "int_test_ewire_dynamic" } &&
        !ctx.Interest.IsEntityDead(SwitchId) && !ctx.Interest.IsEntityDead(DoorStateSync.WarehouseGate);

    internal static async Task StartOwnerAsync(SessionContext ctx, SceneData? scene, StoryProgressionService story)
    {
        var player = ctx.Interest;
        if (player.PendingTeleportOnSceneLoad || player.AwaitingInitialSceneLoad || scene == null ||
            (!player.Missions.IsQuestProcessing(ConnectQuest) && !player.Missions.IsQuestProcessing(SwitchQuest)) ||
            !MatchesLayout(ctx, scene) ||
            player.LevelScripts.GetScriptState(scene.SceneId, OwnerId) != LevelScriptState.Enabled ||
            !scene.ScriptsById.TryGetValue(OwnerId, out var owner) ||
            owner.StartShapeList.Count != 0 || owner.ActiveShapeList.Count != 0 ||
            string.IsNullOrEmpty(owner.EmbeddedActionMap) ||
            !player.LevelScripts.CanActivateScript(scene.SceneId, OwnerId, scene, player.Missions.IsQuestProcessing) ||
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.EmbeddedActionMap))) != OwnerGraphSha256)
            return;

        // The client initializes these two interactives under Enabled and starts them under Active.
        // The original OnScriptActive branch only resets the switch after the later E1m3 milestone.
        var (activated, effects) = player.LevelScripts.ActivateScriptsWithRuntime(scene.SceneId, [OwnerId], scene,
            (id, key) => player.TryGetInteractiveBool(id, key, out bool value) ? value : null);
        if (activated.Count > 0)
            await story.ApplyScriptEffectsAsync(ctx, scene.SceneId, activated, effects);
    }

    internal static bool? SwitchPower(SessionContext ctx, SceneData? scene)
    {
        var player = ctx.Interest;
        if ((!player.Missions.IsQuestProcessing(ConnectQuest) && !player.Missions.IsQuestProcessing(SwitchQuest)) ||
            !MatchesLayout(ctx, scene))
            return null;

        return FactoryReceiverCircuit.IsReceiverPowered(ctx, player.CurrentScene, ReceiverKey, WireId);
    }

    internal static bool? GateOpen(SessionContext ctx, SceneData? scene)
    {
        var player = ctx.Interest;
        bool connecting = player.Missions.IsQuestProcessing(ConnectQuest);
        if ((!connecting && !player.Missions.IsQuestProcessing(SwitchQuest) && !player.Missions.IsQuestProcessing(OutroQuest)) ||
            !MatchesLayout(ctx, scene))
            return null;

        return !connecting && player.TryGetInteractiveBool(SwitchId, "is_on", out bool pressed) && pressed;
    }

    internal static async Task SyncAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events,
        bool correctClient = false)
    {
        var player = ctx.Interest;
        if (player.PendingTeleportOnSceneLoad || SwitchPower(ctx, scene) is not bool supplied)
            return;

        if (await FactoryReceiverCircuit.SyncSwitchPowerAsync(ctx, scene!.SceneId, SwitchId, supplied, correctClient)
            is not { } power)
            return;

        // Also recover a disconnect between the power-property commit and the quest commit.
        if (power.Changed || supplied && player.Missions.IsQuestProcessing(ConnectQuest))
            await events.ProcessInteractivePropertyChangedAsync(ctx, scene.SceneId, SwitchId, power.Properties);
        await DoorStateSync.SyncAsync(ctx, scene, events, DoorStateSync.WarehouseGate);
    }
}
