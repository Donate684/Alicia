using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryBurnPower
{
    internal const int FuelBuffer = 41;
    internal const int BurnerComponent = 21;
    private const long CraftProgressMultiplier = 86400; // RemoteFactoryUtil .cctor, TAlpha.

    internal static bool IsFuel(string item, TableAssetsLoader tables) =>
        tables.FactoryFuelItems.GetValueOrDefault(item)?.FuelEnergy > 0;

    internal static long Generation(SavedFactoryNode node, TableAssetsLoader tables) =>
        !node.Disabled && node.RemainingBurnProgress > 0 && IsFuel(node.CurrentBurnItemId, tables)
            ? tables.FactoryPowerStations[node.TemplateId].PowerProvide : 0;

    internal static bool TryIgnite(SavedFactoryNode node, TableAssetsLoader tables, Action<string, long> record)
    {
        long fuelWork = tables.FactoryConstants.TickBasedTotalProgress;
        if (node.Disabled || fuelWork <= 0 || tables.FactoryPowerStations[node.TemplateId].BurnSpeed <= 0 ||
            Generation(node, tables) > 0 ||
            node.Machine?.Buffers.GetValueOrDefault(FuelBuffer) is not { Count: > 0 } buffer) return false;

        string? item = buffer.Where(p => p.Value > 0 && IsFuel(p.Key, tables)).Select(p => p.Key).Min(StringComparer.Ordinal);
        if (item == null) return false;
        if (--buffer[item] == 0) buffer.Remove(item);
        node.CurrentBurnItemId = item;
        // The Alpha recipe UI uses tickBasedTotalProgress / burnSpeed / LogicFrameRate.
        node.RemainingBurnProgress = fuelWork;
        record(item, -1);
        return true;
    }

    internal static long FramesRemaining(SavedFactoryNode node, TableAssetsLoader tables)
    {
        int speed = tables.FactoryPowerStations[node.TemplateId].BurnSpeed;
        return speed > 0 && Generation(node, tables) > 0 ? (node.RemainingBurnProgress - 1) / speed + 1 : long.MaxValue;
    }

    internal static void Burn(SavedFactoryNode node, TableAssetsLoader tables, long frames)
    {
        long speed = tables.FactoryPowerStations[node.TemplateId].BurnSpeed;
        node.RemainingBurnProgress = Math.Max(0, node.RemainingBurnProgress - frames * speed);
        if (node.RemainingBurnProgress == 0) node.CurrentBurnItemId = "";
    }

    private static long WireProgress(SavedFactoryNode node, TableAssetsLoader tables, long work)
    {
        var fuel = tables.FactoryFuelItems.GetValueOrDefault(node.CurrentBurnItemId);
        long totalWork = tables.FactoryConstants.TickBasedTotalProgress;
        return fuel == null || totalWork <= 0 ? 0 :
            (long)((decimal)work / totalWork * fuel.FuelEnergy * CraftProgressMultiplier);
    }

    internal static ScdFactorySyncComponentBurnPower Component(SavedFactoryNode node, TableAssetsLoader tables, bool connected) => new()
    {
        InPower = connected,
        CurrentLeastProgress = WireProgress(node, tables, node.RemainingBurnProgress),
        CurrentBurnItemId = node.CurrentBurnItemId,
        PowerGenPerSec = connected ? Generation(node, tables) : 0
    };

    internal static ScdFactoryHsFbBurnPower Feedback(SavedFactoryNode node, TableAssetsLoader tables, bool connected) => new()
    {
        CurrentLeastProgress = WireProgress(node, tables, node.RemainingBurnProgress),
        ProgressDecrPerMs = connected && Generation(node, tables) > 0
            ? WireProgress(node, tables, tables.FactoryPowerStations[node.TemplateId].BurnSpeed * (long)FactoryPowerReserve.FramesPerSecond) / 1000
            : 0
    };
}
