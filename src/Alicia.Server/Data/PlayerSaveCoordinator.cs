using System.Text.Json.Serialization;
using System.Collections.Concurrent;
using System.Text.Json;
using Alicia.Core.Server;

namespace Alicia.Server.Data;

internal sealed record PositionSaveSample(string Scene, float X, float Y, float Z, float RotX, float RotY, float RotZ);

internal sealed record PassiveSaveUpdate(
    PositionSaveSample? Position = null, int? QuickBar = null, Dictionary<string, long>? Reserve = null, string? TrackedMission = null)
{
    public bool IsEmpty => Position == null && QuickBar == null && Reserve == null && TrackedMission == null;
    public PassiveSaveUpdate MergeNewer(PassiveSaveUpdate newer) =>
        new(newer.Position ?? Position, newer.QuickBar ?? QuickBar, newer.Reserve ?? Reserve, newer.TrackedMission ?? TrackedMission);
}

/// <summary>Coalesces independent gameplay updates without retaining any live session state.</summary>
internal sealed class PlayerSaveCoordinator(
    Func<string, Dictionary<string, JsonElement>> readDomains, JsonSerializerContext context)
{
    private const string Inventory = "inventory.json";
    private const string World = "world.json";
    private const string Missions = "missions.json";

    private sealed record Pending(PassiveSaveUpdate Update, Action<string> OnError, int Retries = 0);

    private sealed class Queue
    {
        public Pending? Latest;
        public bool Running;
    }

    private readonly ConcurrentDictionary<string, Queue> _queues = new(StringComparer.OrdinalIgnoreCase);

    public void Schedule(string directory, PassiveSaveUpdate update, Action<string> onError)
    {
        while (true)
        {
            var queue = _queues.GetOrAdd(directory, _ => new());
            lock (queue)
            {
                if (!_queues.TryGetValue(directory, out var current) || current != queue)
                    continue;
                queue.Latest = new(queue.Latest?.Update.MergeNewer(update) ?? update, onError);
                if (!queue.Running)
                {
                    queue.Running = true;
                    _ = WritePendingAsync(directory, queue);
                }
                return;
            }
        }
    }

    // Caller holds the archive gate and has committed the more recent domains.
    public void Supersede(string directory, bool world = true, bool inventory = true, bool missions = true)
    {
        if ((!world && !inventory && !missions) || !_queues.TryGetValue(directory, out var queue)) return;
        lock (queue)
        {
            if (queue.Latest is not { } pending) return;
            var update = pending.Update with
            {
                Position = world ? null : pending.Update.Position,
                QuickBar = inventory ? null : pending.Update.QuickBar,
                Reserve = inventory ? null : pending.Update.Reserve,
                TrackedMission = missions ? null : pending.Update.TrackedMission
            };
            queue.Latest = update.IsEmpty ? null : pending with { Update = update };
            if (queue.Latest == null)
                _queues.TryRemove(new KeyValuePair<string, Queue>(directory, queue));
        }
    }

    private async Task WritePendingAsync(string directory, Queue queue)
    {
        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
            Pending? pending = null;
            string? error = null;
            lock (SaveArchive.Gate(directory))
            {
                lock (queue)
                {
                    pending = queue.Latest;
                    queue.Latest = null;
                    if (pending == null)
                    {
                        _queues.TryRemove(new KeyValuePair<string, Queue>(directory, queue));
                        return;
                    }
                }

                try
                {
                    var domains = readDomains(directory);
                    if (Apply(domains, pending.Update))
                        new SaveArchive { Domains = domains }.WriteDirectory(directory);
                }
                catch (Exception ex)
                {
                    lock (queue)
                    {
                        if (pending.Retries < 2)
                        {
                            var newest = queue.Latest;
                            queue.Latest = newest == null
                                ? pending with { Retries = pending.Retries + 1 }
                                : newest with { Update = pending.Update.MergeNewer(newest.Update) };
                        }
                        else
                            error = $"Could not save queued profile updates: {ex.Message}";
                    }
                }
                lock (queue)
                {
                    if (queue.Latest == null)
                        _queues.TryRemove(new KeyValuePair<string, Queue>(directory, queue));
                }
            }

            if (error != null)
                pending.OnError(error);
            lock (queue)
            {
                if (!_queues.TryGetValue(directory, out var current) || current != queue)
                    return;
            }
        }
    }

    private bool Apply(Dictionary<string, JsonElement> domains, PassiveSaveUpdate update)
    {
        bool changed = false;
        if (update.Position is { } pos && domains.TryGetValue(World, out var worldJson) &&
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
        if ((update.QuickBar != null || update.Reserve != null) && domains.TryGetValue(Inventory, out var inventoryJson))
        {
            var inventory = (InventorySaveState?)inventoryJson.Deserialize(typeof(InventorySaveState), context)
                ?? throw new InvalidDataException("Invalid inventory domain.");
            if (update.QuickBar is int quickBar) inventory.QuickBarPos = quickBar;
            if (update.Reserve != null) inventory.FactoryPowerReserveFrames = update.Reserve;
            domains[Inventory] = JsonSerializer.SerializeToElement(inventory, typeof(InventorySaveState), context);
            changed = true;
        }
        if (update.TrackedMission is { } tracked && domains.TryGetValue(Missions, out var missionJson))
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
