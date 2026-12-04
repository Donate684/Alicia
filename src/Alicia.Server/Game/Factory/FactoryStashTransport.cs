using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryStashTransport
{
    private const long WireUnitsPerFrame = 1000;

    public static ScdFactorySyncComponentCacheTransport Component(SavedFactoryNode node, FactoryStoragerDef storage,
        bool inPower, long powerCost) => new()
    {
        TotalProgress = storage.TransferCd * WireUnitsPerFrame,
        CurrentProgress = WireProgress(node, storage),
        InPower = inPower,
        InUse = node.StashCooldownFrames > 0,
        PowerCost = powerCost
    };

    public static ScdFactoryHsFbCacheTransport Feedback(SavedFactoryNode node, FactoryStoragerDef storage, bool canRun) => new()
    {
        CurrentProgress = WireProgress(node, storage),
        ProgressIncrPerMs = canRun && !node.Disabled && node.StashCooldownFrames > 0 ? FactoryPowerReserve.FramesPerSecond : 0
    };

    private static long WireProgress(SavedFactoryNode node, FactoryStoragerDef storage) =>
        (storage.TransferCd - Math.Clamp(node.StashCooldownFrames, 0, storage.TransferCd)) * WireUnitsPerFrame;
}
