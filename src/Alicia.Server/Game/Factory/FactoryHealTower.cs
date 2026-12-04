using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryHealTower
{
    internal const int ComponentPosition = 25;
    // Keep the integer per-millisecond feedback rate exact at 60 simulation frames/sec.
    private const long ProgressPerFrame = 50;

    internal static bool IsInRange(Vector player, SavedVector3 tower, int width, int height, float radius)
    {
        // The server tracks the leader's position. A companion can trigger healing by the model's edge.
        double range = radius + Math.Sqrt((double)width * width + (double)height * height) / 2;
        double x = player.X - tower.X, z = player.Z - tower.Z;
        return radius > 0 && x * x + z * z <= range * range;
    }

    internal static bool Advance(SavedFactoryNode node, FactoryMedicDef definition, long poweredFrames)
    {
        if (poweredFrames <= 0 || definition.MaxEnergy <= 0 || definition.EnergyChargeTicks <= 0) return false;
        long capacity = (long)definition.MaxEnergy * definition.EnergyChargeTicks;
        long charge = Math.Clamp(node.HealChargeFrames, 0, capacity);
        long updatedCharge = charge + Math.Min(poweredFrames, capacity - charge);
        if (updatedCharge == node.HealChargeFrames) return false;
        node.HealChargeFrames = updatedCharge;
        return true;
    }

    internal static ScdFactorySyncComponentHealTower Component(SavedFactoryNode node, TableAssetsLoader tables,
        bool connected, long powerCost)
    {
        var (points, progress) = Charge(node, tables.FactoryMedics[node.TemplateId]);
        return new() { InPower = connected, PowerCost = powerCost, CurrentPoint = points, CurrentProgress = progress };
    }

    internal static ScdFactoryHsFbHealTower Feedback(SavedFactoryNode node, FactoryMedicDef definition, bool canRun)
    {
        var (points, progress) = Charge(node, definition);
        return new()
        {
            CurrentPoint = points,
            CurrentProgress = progress,
            ProgressIncrPerMs = canRun && !node.Disabled && definition.EnergyChargeTicks > 0 && points < definition.MaxEnergy
                ? ProgressPerFrame * FactoryPowerReserve.FramesPerSecond / 1000 : 0
        };
    }

    private static (int Points, long Progress) Charge(SavedFactoryNode node, FactoryMedicDef definition)
    {
        if (definition.MaxEnergy <= 0 || definition.EnergyChargeTicks <= 0) return default;
        long frames = Math.Clamp(node.HealChargeFrames, 0, (long)definition.MaxEnergy * definition.EnergyChargeTicks);
        return ((int)(frames / definition.EnergyChargeTicks), frames % definition.EnergyChargeTicks * ProgressPerFrame);
    }
}
