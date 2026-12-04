using System.Text.Json.Serialization;
using System.Collections.Concurrent;
using System.Text.Json;
using Alicia.Core.Server;

namespace Alicia.Server.Data;

internal sealed record PositionSaveSample(string Scene, float X, float Y, float Z, float RotX, float RotY, float RotZ);

internal sealed record PassiveSaveUpdate(
    PositionSaveSample? Position = null, int? QuickBar = null, string? TrackedMission = null, FactorySimulationSave? Factory = null)
{
    public PassiveSaveUpdate MergeNewer(PassiveSaveUpdate newer) =>
        new(newer.Position ?? Position, newer.QuickBar ?? QuickBar,
            newer.TrackedMission ?? TrackedMission, newer.Factory ?? Factory);
}

internal sealed record FactorySimulationNode(SavedFactoryMachine? Machine, SavedFactoryBelt? Belt,
    SavedFactoryRecycler? Recycler, string Fuel, long BurnProgress, long HealChargeFrames, long StashCooldownFrames)
{
    internal static FactorySimulationNode Snapshot(SavedFactoryNode node) =>
        new(node.Machine?.Copy(), node.Belt?.Copy(), node.Recycler, node.CurrentBurnItemId, node.RemainingBurnProgress, node.HealChargeFrames, node.StashCooldownFrames);

    internal void ApplyTo(SavedFactoryNode node) =>
        (node.Machine, node.Belt, node.Recycler, node.CurrentBurnItemId, node.RemainingBurnProgress, node.HealChargeFrames, node.StashCooldownFrames) =
        (Machine, Belt, Recycler, Fuel, BurnProgress, HealChargeFrames, StashCooldownFrames);
}

internal sealed record FactorySimulationSave(
    Dictionary<uint, FactorySimulationNode> Nodes,
    Dictionary<string, long> Depot, Dictionary<string, long> Reserve);

/// <summary>Coalesces detached gameplay updates under the same gate as explicit archive commits.</summary>
internal sealed class PlayerSaveCoordinator(JsonSerializerContext context)
{
    private const string Inventory = "inventory.json";
    private const string World = "world.json";
    private const string Missions = "missions.json";

    private readonly ConcurrentDictionary<string, PassiveSaveUpdate> _pending = new(StringComparer.OrdinalIgnoreCase);

    public void Schedule(string directory, PassiveSaveUpdate update)
    {
        lock (SaveArchive.Gate(directory))
            _pending[directory] = _pending.TryGetValue(directory, out var current) ? current.MergeNewer(update) : update;
    }

    // Callers hold the archive gate until the combined commit or restore succeeds.
    public PassiveSaveUpdate? Get(string directory) => _pending.GetValueOrDefault(directory);
    public void Clear(string directory) => _pending.TryRemove(directory, out _);

    public bool Apply(Dictionary<string, JsonElement> domains, PassiveSaveUpdate update, Dictionary<string, object> explicitDomains)
    {
        bool changed = false;
        if (!explicitDomains.ContainsKey(World) && update.Position is { } pos && domains.TryGetValue(World, out var worldJson) &&
            worldJson.TryGetProperty(nameof(WorldSaveState.SceneName), out var scene) &&
            string.Equals(scene.GetString(), pos.Scene, StringComparison.OrdinalIgnoreCase))
        {
            var world = (WorldSaveState?)worldJson.Deserialize(typeof(WorldSaveState), context)
                ?? throw new InvalidDataException("Invalid world domain.");
            (world.PosX, world.PosY, world.PosZ) = (pos.X, pos.Y, pos.Z);
            (world.RotX, world.RotY, world.RotZ) = (pos.RotX, pos.RotY, pos.RotZ);
            domains[World] = JsonSerializer.SerializeToElement(world, typeof(WorldSaveState), context);
            changed = true;
        }
        if (!explicitDomains.ContainsKey(Inventory) && (update.QuickBar != null || update.Factory != null) &&
            domains.TryGetValue(Inventory, out var inventoryJson))
        {
            var inventory = (InventorySaveState?)inventoryJson.Deserialize(typeof(InventorySaveState), context)
                ?? throw new InvalidDataException("Invalid inventory domain.");
            if (update.QuickBar is int quickBar) inventory.QuickBarPos = quickBar;
            if (update.Factory is { } factory)
            {
                inventory.FactoryItems = factory.Depot;
                inventory.FactoryPowerReserveFrames = factory.Reserve.Count == 0 ? null : factory.Reserve;
                foreach (var node in inventory.FactoryNodes)
                    if (factory.Nodes.TryGetValue(node.NodeId, out var state))
                        state.ApplyTo(node);
            }
            domains[Inventory] = JsonSerializer.SerializeToElement(inventory, typeof(InventorySaveState), context);
            changed = true;
        }
        if (!explicitDomains.ContainsKey(Missions) && update.TrackedMission is { } tracked && domains.TryGetValue(Missions, out var missionJson))
        {
            var missions = (MissionsSaveState?)missionJson.Deserialize(typeof(MissionsSaveState), context)
                ?? throw new InvalidDataException("Invalid missions domain.");
            if (tracked.Length == 0 || missions.Missions.Any(m => m.MissionId == tracked && m.MissionState != 3))
            {
                missions.TrackMissionId = tracked;
                domains[Missions] = JsonSerializer.SerializeToElement(missions, typeof(MissionsSaveState), context);
                changed = true;
            }
        }
        return changed;
    }
}
