using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FactoryGeometry
{
    internal static (long X, long Y) Rotate(long x, long y, int direction) => direction switch
    {
        1 => (y, -x),
        2 => (-x, -y),
        3 => (-y, x),
        _ => (x, y)
    };

    internal static (long Left, long Bottom, long Right, long Top) Footprint(
        int x, int y, int direction, FactoryBuildingRangeDef range)
    {
        // Rotation acts on cells around the placement pivot, so use the two
        // inclusive corners before converting back to exclusive bounds.
        var first = Rotate(range.X, range.Y, direction);
        var last = Rotate((long)range.X + range.Width - 1, (long)range.Y + range.Height - 1, direction);
        return (x + Math.Min(first.X, last.X), y + Math.Min(first.Y, last.Y),
            x + Math.Max(first.X, last.X) + 1, y + Math.Max(first.Y, last.Y) + 1);
    }
}
