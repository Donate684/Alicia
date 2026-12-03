namespace Alicia.Server.Game;

/// <summary>Energy accumulated in watt-frames on the factory's 60 Hz simulation clock.</summary>
internal static class FactoryPowerReserve
{
    public const int FramesPerSecond = 60;

    public static long Clamp(long stored, long capacity) =>
        (long)Int128.Clamp(stored, 0, CapacityInFrames(capacity));

    public static (long Stored, long PoweredFrames) Advance(
        long stored, long capacity, FactoryPowerState power, long elapsedFrames)
    {
        stored = Clamp(stored, capacity);
        long deficit = power.Consumption - power.Generation;
        long poweredFrames = deficit <= 0 ? elapsedFrames : Math.Min(elapsedFrames, stored / deficit);
        Int128 next = deficit <= 0
            ? (Int128)stored - (Int128)deficit * elapsedFrames
            : (Int128)stored - (Int128)deficit * poweredFrames;
        return ((long)Int128.Clamp(next, 0, CapacityInFrames(capacity)), poweredFrames);
    }

    public static bool CanRun(long stored, FactoryPowerState power) =>
        power.Consumption - power.Generation <= stored;

    public static int Percent(long stored, long capacity) =>
        capacity <= 0 ? 0 : (int)((Int128)Clamp(stored, capacity) * 100 / CapacityInFrames(capacity));

    private static Int128 CapacityInFrames(long capacity) =>
        Int128.Clamp((Int128)capacity * FramesPerSecond, 0, long.MaxValue);
}
