using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryReceiverCircuit
{
    internal const ulong LogisticsSwitch = 70743;
    private const ulong LogisticsWire = 70739;
    internal const ulong QuarrySwitch = 1587;
    internal const ulong QuarryGate = 1514;
    internal const ulong QuarryWire = 1515;
    internal const ulong QuarryReceiverActor = 950012;
    internal const string QuarryReceiver = "map01_lv003_power_port_1";

    internal static bool MatchesQuarry(SceneData? scene) =>
        scene?.SceneId == "map01_lv003" &&
        scene.InteractivesById.GetValueOrDefault(QuarrySwitch) is { EntityDataIdKey: "int_eswitch_experbase_1" } control &&
        scene.InteractivesById.GetValueOrDefault(QuarryGate) is { EntityDataIdKey: "int_edoor_experbase_v1" } &&
        scene.InteractivesById.GetValueOrDefault(QuarryWire) is { EntityDataIdKey: "int_test_ewire_dynamic" } &&
        control.ComponentProperties.GetValueOrDefault("ElectricNode")?.Any(p => p.Key == "connected_node_list" &&
            p.Value is { Type: 14, ValueArray: [{ ValueBit64: (long)QuarryGate }, { ValueBit64: (long)QuarryWire }] }) == true;

    internal static bool? QuarryPower(SessionContext ctx, SceneData? scene) =>
        MatchesQuarry(scene) && ctx.Interest.CurrentScene == scene!.SceneId
            ? IsReceiverPowered(ctx, scene.SceneId, QuarryReceiver, QuarryWire) : null;

    internal static bool? LogisticsPower(SessionContext ctx, SceneData? scene)
    {
        if (scene?.SceneId != "map01_lv001" || ctx.Interest.CurrentScene != scene.SceneId ||
            scene.InteractivesById.GetValueOrDefault(LogisticsSwitch) is not { EntityDataIdKey: "int_eswitch_experbase_2" } ||
            scene.InteractivesById.GetValueOrDefault(LogisticsWire) is not { EntityDataIdKey: "int_test_ewire_dynamic" } wire ||
            wire.ComponentProperties.GetValueOrDefault("ElectricNode")?.Any(p => p.Key == "connected_node_list" &&
                p.Value is { Type: 14, ValueArray: [{ ValueBit64: (long)LogisticsSwitch }] }) != true)
            return null;

        return IsReceiverPowered(ctx, scene.SceneId, "map01_lv001_power_port_2", LogisticsWire);
    }

    internal static bool IsReceiverPowered(SessionContext ctx, string scene, string receiverKey, ulong wireId)
    {
        var inventory = ctx.Interest.Inventory;
        var receivers = inventory.FactoryNodes.Where(n => n.SceneName == scene && n.InstKey == receiverKey &&
            n.TemplateId == "power_port_1" && n.InteractiveTemplateId == "int_fac_power_port_1" &&
            n.LogicTargetId == wireId).Take(2).ToList();
        return receivers.Count == 1 && !receivers[0].Disabled && receivers[0].RepairId.Length == 0 &&
            FactoryPowerGraph.Evaluate(inventory.FactoryNodes, inventory.FactoryConnections, ctx.Tables)
                .PoweredNodes.Contains(receivers[0].NodeId);
    }

    internal static async Task SyncLogisticsAsync(SessionContext ctx, SceneData? scene, bool correctClient = false)
    {
        if (!ctx.Interest.PendingTeleportOnSceneLoad && LogisticsPower(ctx, scene) is bool supplied)
            await SyncSwitchPowerAsync(ctx, scene!.SceneId, LogisticsSwitch, supplied, correctClient);
    }

    internal static async Task SyncQuarryAsync(SessionContext ctx, SceneData? scene, bool correctClient = false)
    {
        if (!ctx.Interest.PendingTeleportOnSceneLoad && QuarryPower(ctx, scene) is bool supplied)
            await SyncSwitchPowerAsync(ctx, scene!.SceneId, QuarrySwitch, supplied, correctClient);
    }

    internal static async Task<(bool Changed, Dictionary<string, DynamicParameter> Properties)?> SyncSwitchPowerAsync(
        SessionContext ctx, string scene, ulong switchId, bool supplied, bool correctClient)
    {
        var player = ctx.Interest;
        var value = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [supplied] };
        var properties = new Dictionary<string, DynamicParameter> { ["is_enabled"] = value };
        bool changed = !DynamicParameterValues.Same(player.GetInteractiveProperties(switchId)?.GetValueOrDefault("is_enabled"), value);
        if (changed)
        {
            var before = player.SnapshotInteractiveProperties(switchId);
            player.UpdateInteractiveProperties(switchId, properties);
            if (!PlayerSaveManager.TrySaveWorld(player.Uid, player.ExportWorldSave()))
            {
                player.RestoreInteractiveProperties(switchId, before);
                return null;
            }
        }

        if ((changed || correctClient) && player.IsEntityVisible(switchId))
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
            {
                SceneName = scene, Id = switchId, Properties = properties, ClientOperate = false
            });

        return (changed, properties);
    }
}
