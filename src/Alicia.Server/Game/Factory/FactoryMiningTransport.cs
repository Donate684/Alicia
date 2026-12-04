using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryMiningTransport
{
    private const long WireUnitsPerFrame = 1000;

    // Interpret the authored cooldown in the factory simulation's 60 Hz frames.
    public static long Cooldown(SavedFactoryNode node, TableAssetsLoader tables) =>
        tables.FactoryMiners.GetValueOrDefault(node.TemplateId) is { HasDroneMode: true, TransferCD: > 0 } miner
            ? miner.TransferCD : 0;

    public static bool IsEnabled(SavedFactoryNode node, TableAssetsLoader tables) =>
        node.Machine?.WirelessEnabled == true && Cooldown(node, tables) > 0;

    private static long Progress(SavedFactoryNode node, long cooldown) =>
        cooldown > 0 ? Math.Clamp(node.Machine?.WirelessFrames ?? 0, 0, cooldown - 1) : 0;

    public static long FramesToTransfer(SavedFactoryNode node, TableAssetsLoader tables)
    {
        long cooldown = Cooldown(node, tables);
        return IsEnabled(node, tables) ? cooldown - Progress(node, cooldown) : long.MaxValue;
    }

    public static ScdFactorySyncComponentCacheTransport BuildComponent(
        SavedFactoryNode node, TableAssetsLoader tables, bool inPower)
    {
        long cooldown = Cooldown(node, tables);
        return new()
        {
            CurrentProgress = Progress(node, cooldown) * WireUnitsPerFrame,
            TotalProgress = cooldown * WireUnitsPerFrame,
            AutoTransport = cooldown > 0,
            InPower = inPower,
            InUse = IsEnabled(node, tables)
        };
    }

    public static ScdFactoryHsFbCacheTransport BuildFeedback(SavedFactoryNode node, TableAssetsLoader tables, bool canRun) =>
        new()
        {
            CurrentProgress = Progress(node, Cooldown(node, tables)) * WireUnitsPerFrame,
            ProgressIncrPerMs = canRun && !node.Disabled && IsEnabled(node, tables) ? FactoryPowerReserve.FramesPerSecond : 0
        };

    public static void Advance(SavedFactoryNode node, TableAssetsLoader tables, long frames, string ore,
        Action<string, long> record, Dictionary<string, long> depot, Dictionary<string, long?> previousDepot)
    {
        long cooldown = Cooldown(node, tables);
        var state = node.Machine!;
        state.WirelessFrames = Progress(node, cooldown);
        // Production precedes delivery at a cooldown boundary, as it does before conveyor movement.
        while (frames > 0)
        {
            long work = Math.Min(frames, cooldown - state.WirelessFrames);
            FactoryMining.Advance(node, tables, work, ore, record);
            state.WirelessFrames += work;
            frames -= work;
            if (state.WirelessFrames != cooldown) continue;

            state.WirelessFrames = 0;
            if (!state.Buffers.TryGetValue(51, out var buffer)) continue;
            foreach (var (item, amount) in buffer.ToArray())
            {
                if (amount <= 0 || !tables.Items.TryGetValue(item, out var def) || def.DepotType != ItemDepotType.Factory)
                    continue;
                bool hadStack = depot.TryGetValue(item, out long stored);
                if (stored < 0) continue;
                int delivered = (int)Math.Min(amount, long.MaxValue - stored);
                if (delivered <= 0) continue;
                previousDepot.TryAdd(item, hadStack ? stored : null);
                depot[item] = stored + delivered;
                if (delivered == amount) buffer.Remove(item);
                else buffer[item] -= delivered;
            }
        }
    }
}
