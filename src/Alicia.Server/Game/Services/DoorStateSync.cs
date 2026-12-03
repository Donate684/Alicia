using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class DoorStateSync
{
    private const string SwitchTemplate = "int_eswitch_experbase_wpower";
    private const string DoorTemplate = "int_edoor_experbase_v1";
    internal const ulong WarehouseGate = 70692;
    private const ulong WarehouseSwitch = WarehouseTutorialCircuit.SwitchId;

    internal static async Task SyncAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events,
        ulong? changedEntity = null, bool correctClient = false)
    {
        var player = ctx.Interest;
        if (scene == null || scene.SceneId != player.CurrentScene || player.PendingTeleportOnSceneLoad) return;

        IEnumerable<ulong> targets = changedEntity is { } changed
            ? changed == WarehouseSwitch ? [WarehouseGate] :
                scene.InteractivesById.TryGetValue(changed, out var actor) && actor.EntityDataIdKey == SwitchTemplate
                ? Connections(actor) : [changed]
            : scene.Interactives.Where(i => i.EntityDataIdKey == DoorTemplate).Select(i => i.LevelLogicId);
        var expected = Resolve(ctx, scene, targets);
        if (!Persist(player, expected, out var changes)) return;
        foreach (var (id, open) in expected)
        {
            bool changedState = changes.TryGetValue(id, out var delta);
            if ((changedState || correctClient) && player.IsEntityVisible(id))
                await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                    { SceneName = scene.SceneId, Id = id, Properties = delta ?? DoorProperties(open), ClientOperate = false });
            if (changedState)
                await events.ProcessInteractivePropertyChangedAsync(ctx, scene.SceneId, id, delta!);
        }
    }

    internal static void ProjectSpawn(SessionContext ctx, SceneData? scene, ScObjectEnterView enter)
    {
        if (scene == null || scene.SceneId != ctx.Interest.CurrentScene || enter.Detail?.InteractiveList is not { Count: > 0 } actors)
            return;
        foreach (var door in actors)
            if (door.CommonInfo is { TemplateId: DoorTemplate } info && DesiredState(ctx, scene, info.Id) is bool open)
                door.Properties["is_opened"] = DoorValue(open);
    }

    internal static bool? DesiredState(SessionContext ctx, SceneData? scene, ulong id)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != player.CurrentScene ||
            scene.InteractivesById.GetValueOrDefault(id) is not { EntityDataIdKey: DoorTemplate } door ||
            player.IsEntityDead(id) || player.IsRetiredStoryEntity(door)) return null;

        if (id == WarehouseGate && WarehouseTutorialCircuit.GateOpen(ctx, scene) is bool tutorialOpen)
            return tutorialOpen;

        if (scene.SceneId == RemainingSideMissions.Hub && id == WarehouseGate &&
            door.BelongLevelScriptId == 70008 &&
            scene.InteractivesById.GetValueOrDefault(WarehouseSwitch) is { EntityDataIdKey: "int_eswitch_experbase_2",
                BelongLevelScriptId: 70008 } warehouseSwitch &&
            warehouseSwitch.Properties.Any(p => p.Key == "target" &&
                p.Value is { Type: 13, ValueArray: [{ ValueBit64: (long)WarehouseGate }] }) &&
            !player.IsEntityDead(WarehouseSwitch) &&
            player.TryGetInteractiveBool(WarehouseSwitch, "is_on", out bool activated) && activated &&
            player.Missions.IsQuestCompletedOrPassed(RemainingSideMissions.Warehouse + "_q#06", ctx.Tables.Missions))
            return true;

        LvInteractive? source = null;
        foreach (var candidate in scene.Interactives)
        {
            if (!Connections(candidate).Contains(id)) continue;
            if (source != null || candidate.EntityDataIdKey != SwitchTemplate) return null;
            source = candidate;
        }
        return source != null && !player.IsEntityDead(source.LevelLogicId) &&
            source.ComponentProperties.GetValueOrDefault("ElectricNode") is { } node &&
            node.FirstOrDefault(p => p.Key == "power_generated")?.Value is { Type: 3, ValueArray: [{ ValueBit64: > 0 }] } &&
            player.TryGetInteractiveBool(source.LevelLogicId, "is_on", out bool powered) ? powered : null;
    }

    private static Dictionary<ulong, bool> Resolve(SessionContext ctx, SceneData scene, IEnumerable<ulong> targets)
    {
        var expected = new Dictionary<ulong, bool>();
        foreach (ulong id in targets)
            if (DesiredState(ctx, scene, id) is bool open) expected[id] = open;
        return expected;
    }

    private static bool Persist(SceneInterestManager player, Dictionary<ulong, bool> expected,
        out Dictionary<ulong, Dictionary<string, DynamicParameter>> changes)
    {
        changes = expected.Where(p =>
        {
            bool known = player.TryGetInteractiveBool(p.Key, "is_opened", out bool open);
            return (known && open) != p.Value || (!known && p.Key == WarehouseGate);
        }).ToDictionary(p => p.Key, p => DoorProperties(p.Value));
        if (changes.Count == 0) return true;
        var before = changes.Keys.ToDictionary(id => id, player.SnapshotInteractiveProperties);
        foreach (var (id, delta) in changes)
            player.UpdateInteractiveProperties(id, delta);
        if (PlayerSaveManager.TrySaveWorld(player.Uid, player.ExportWorldSave())) return true;
        foreach (var (id, previous) in before)
            player.RestoreInteractiveProperties(id, previous);
        return false;
    }

    private static DynamicParameter DoorValue(bool open) =>
        new() { ValueType = 1, RealType = 1, ValueBoolList = [open] };

    private static Dictionary<string, DynamicParameter> DoorProperties(bool open) => new() { ["is_opened"] = DoorValue(open) };

    private static IEnumerable<ulong> Connections(LvInteractive source) =>
        source.ComponentProperties.GetValueOrDefault("ElectricNode")?.FirstOrDefault(p => p.Key == "connected_node_list")?.Value is { Type: 14 } links
            ? links.ValueArray.Where(entry => entry.ValueBit64 > 0).Select(entry => (ulong)entry.ValueBit64).Distinct()
            : [];
}
