using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class DoorStateSync
{
    private const string SwitchTemplate = "int_eswitch_experbase_wpower";
    private const string AttackedAutoSwitchTemplate = "int_eswitch_attacked_auto";
    private const string DoorTemplate = "int_edoor_experbase_v1";
    private const string BatterySwitchTemplate = "int_eswitch_lock";
    private const string WireTemplate = "int_test_ewire_dynamic";
    private const string CampInputTemplate = "int_edoorinput_lbcamp";
    internal const ulong WarehouseGate = 70692;
    private const ulong WarehouseSwitch = WarehouseTutorialCircuit.SwitchId;

    internal static async Task SyncAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events,
        ulong? changedEntity = null, bool correctClient = false)
    {
        var player = ctx.Interest;
        if (scene == null || scene.SceneId != player.CurrentScene || player.PendingTeleportOnSceneLoad) return;

        IEnumerable<ulong> targets = changedEntity is { } changed
            ? changed == WarehouseSwitch ? [WarehouseGate] :
                scene.InteractivesById.TryGetValue(changed, out var actor)
                ? actor.EntityDataIdKey switch
                {
                    SwitchTemplate or AttackedAutoSwitchTemplate => ReachableDoors(scene, actor),
                    BatterySwitchTemplate => BatteryDoors(scene, actor, player),
                    _ => [changed]
                } : [changed]
            : scene.Interactives.Where(i => IsDoor(i.EntityDataIdKey)).Select(i => i.LevelLogicId);
        var expected = Resolve(ctx, scene, targets);
        if (!Persist(player, expected, out var changes)) return;
        foreach (var (id, open) in expected)
        {
            bool changedState = changes.TryGetValue(id, out var delta);
            bool campDoor = IsCampDoor(scene.InteractivesById[id].EntityDataIdKey);
            bool liveWarehouseSwitch = id == WarehouseGate && changedEntity == WarehouseSwitch;
            bool liveExperbaseSwitch = changedEntity is { } sw &&
                scene.InteractivesById.GetValueOrDefault(sw)?.EntityDataIdKey == SwitchTemplate &&
                !QuarryBindings.Any(b => b.Source == sw);
            // Camp gates, the live warehouse switch, and direct experbase levers use is_opened as a guard before animating OnElectricSignal.
            // Seed it on spawn/reconnect, so live switch presses can animate natively without racing.
            if (!campDoor && !liveWarehouseSwitch && !liveExperbaseSwitch && (changedState || correctClient) && player.IsEntityVisible(id))
                await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                    { SceneName = scene.SceneId, Id = id, Properties = delta ?? DoorProperties(open), ClientOperate = false });
            if (changedState || (changedEntity == null && open && campDoor))
                await events.ProcessInteractivePropertyChangedAsync(ctx, scene.SceneId, id, delta ?? DoorProperties(open));
        }
    }

    internal static void ProjectSpawn(SessionContext ctx, SceneData? scene, ScObjectEnterView enter)
    {
        if (scene == null || scene.SceneId != ctx.Interest.CurrentScene || enter.Detail?.InteractiveList is not { Count: > 0 } actors)
            return;
        foreach (var door in actors)
            if (door.CommonInfo is { } info && IsDoor(info.TemplateId) && DesiredState(ctx, scene, info.Id) is bool open)
                door.Properties["is_opened"] = DoorValue(open);
    }

    internal static bool? DesiredState(SessionContext ctx, SceneData? scene, ulong id)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != player.CurrentScene ||
            scene.InteractivesById.GetValueOrDefault(id) is not { } door || !IsDoor(door.EntityDataIdKey) ||
            player.IsEntityDead(id) || player.IsRetiredStoryEntity(door)) return null;

        if (IsCampDoor(door.EntityDataIdKey))
        {
            var sources = scene.Interactives.Where(candidate => candidate.EntityDataIdKey == BatterySwitchTemplate &&
                BatteryDoors(scene, candidate, player).Contains(id)).Take(2).ToArray();
            if (sources is not [var battery] || player.IsEntityDead(battery.LevelLogicId)) return null;
            return player.TryGetInteractiveBool(battery.LevelLogicId, "is_locked", out bool locked) && !locked &&
                player.TryGetInteractiveBool(battery.LevelLogicId, "is_on", out bool on) && on;
        }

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

        var source = DirectDoorSource(scene, id);
        return source != null && !player.IsEntityDead(source.LevelLogicId) &&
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

    private static bool IsCampDoor(string? template) => template is "int_edoor_lbcamp_v1" or "int_edoor_lbcamp_v2";
    private static bool IsDoor(string? template) => template == DoorTemplate || IsCampDoor(template);

    internal sealed record ArrivalCircuit(ulong Door, ulong Source, ulong Terminal, IReadOnlyList<LvShape> StartShapes);

    internal static IEnumerable<ArrivalCircuit> QuarryArrivalCircuits(SceneData scene)
    {
        if (scene.SceneId != "map01_lv003") yield break;
        // Authored OnScriptStart copies each terminal into its own direct source.
        foreach (var (door, source, terminal, script) in QuarryBindings)
            if (scene.InteractivesById.GetValueOrDefault(door)?.EntityDataIdKey == DoorTemplate &&
                DirectDoorSource(scene, door)?.LevelLogicId == source &&
                scene.InteractivesById.GetValueOrDefault(terminal)?.EntityDataIdKey == "int_eswitch_terminal_1" &&
                scene.ScriptsById.TryGetValue(script, out var owner) && owner.StartShapeList.Count > 0)
                yield return new(door, source, terminal, owner.StartShapeList);
    }

    private static readonly (ulong Door, ulong Source, ulong Terminal, int Script)[] QuarryBindings =
        [(1239, 1269, 1403, 10009), (1240, 1270, 1423, 10011)];

    // The camp batteries feed a wire and a door input before reaching the door.
    private static IEnumerable<ulong> BatteryDoors(SceneData scene, LvInteractive source, SceneInterestManager player) =>
        BatteryGatePaths(scene, source)
            .Where(path => !player.IsEntityDead(path.Wire) && !player.IsEntityDead(path.Input))
            .Select(path => path.Door);

    internal static IEnumerable<ulong> ElectricDoorStreamingDependencies(SceneData scene)
    {
        foreach (var circuit in QuarryArrivalCircuits(scene))
            yield return circuit.Terminal;
        var doors = new HashSet<ulong>();
        foreach (var source in scene.Interactives.Where(actor => actor.EntityDataIdKey == BatterySwitchTemplate))
        foreach (var (wire, input, door) in BatteryGatePaths(scene, source))
        {
            yield return source.LevelLogicId;
            yield return wire;
            yield return input;
            doors.Add(door);
        }
        foreach (ulong door in doors)
            yield return door;
        foreach (var input in scene.Interactives.Where(actor => actor.EntityDataIdKey == CampInputTemplate))
            if (Connections(input).Any(doors.Contains))
                yield return input.LevelLogicId;
        foreach (var door in scene.Interactives.Where(actor => actor.EntityDataIdKey == DoorTemplate))
            if (DirectDoorSource(scene, door.LevelLogicId) is { } source)
            {
                yield return source.LevelLogicId;
                yield return door.LevelLogicId;
            }
    }

    private static LvInteractive? DirectDoorSource(SceneData scene, ulong door)
    {
        var sources = scene.Interactives
            .Where(candidate => candidate.EntityDataIdKey is SwitchTemplate or AttackedAutoSwitchTemplate &&
                ReachableDoors(scene, candidate).Contains(door))
            .Take(2)
            .ToArray();
        if (sources is not [var source])
            return null;
        var power = source.ComponentProperties.GetValueOrDefault("ElectricNode")?
            .FirstOrDefault(p => p.Key == "power_generated")?.Value;
        return power is { Type: 3, ValueArray: [{ ValueBit64: <= 0 }] } ? null : source;
    }

    private static IEnumerable<ulong> ReachableDoors(SceneData scene, LvInteractive source)
    {
        foreach (ulong id in Connections(source))
        {
            if (scene.InteractivesById.GetValueOrDefault(id) is not { } target) continue;
            if (IsDoor(target.EntityDataIdKey))
                yield return id;
            else if (target.EntityDataIdKey == WireTemplate)
                foreach (ulong wireTargetId in Connections(target))
                    if (scene.InteractivesById.GetValueOrDefault(wireTargetId) is { } wireTarget &&
                        IsDoor(wireTarget.EntityDataIdKey))
                        yield return wireTargetId;
        }
    }

    private static IEnumerable<(ulong Wire, ulong Input, ulong Door)> BatteryGatePaths(SceneData scene, LvInteractive source)
    {
        if (source.ComponentProperties.GetValueOrDefault("ElectricNode")?
                .FirstOrDefault(p => p.Key == "power_generated")?.Value is not { Type: 3, ValueArray: [{ ValueBit64: > 0 }] })
            yield break;
        foreach (ulong wireId in Connections(source))
        {
            if (scene.InteractivesById.GetValueOrDefault(wireId) is not { EntityDataIdKey: WireTemplate } wire) continue;
            foreach (ulong inputId in Connections(wire))
            {
                if (scene.InteractivesById.GetValueOrDefault(inputId) is not { EntityDataIdKey: CampInputTemplate } input) continue;
                foreach (ulong target in Connections(input))
                    if (IsCampDoor(scene.InteractivesById.GetValueOrDefault(target)?.EntityDataIdKey))
                        yield return (wireId, inputId, target);
            }
        }
    }

    private static IEnumerable<ulong> Connections(LvInteractive source) =>
        source.ComponentProperties.GetValueOrDefault("ElectricNode")?.FirstOrDefault(p => p.Key == "connected_node_list")?.Value is { Type: 14 } links
            ? links.ValueArray.Where(entry => entry.ValueBit64 > 0).Select(entry => (ulong)entry.ValueBit64).Distinct()
            : [];
}
