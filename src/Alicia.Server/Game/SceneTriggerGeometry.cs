using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Authored TriggerObserver box/sphere geometry shared by area and building conditions.</summary>
public static class SceneTriggerGeometry
{
    public static bool Contains(LvInteractive area, Vector point, bool horizontalOnly = false)
    {
        if (!Finite(point.X, point.Y, point.Z, area.Position.X, area.Position.Y, area.Position.Z,
                area.Scale.X, area.Scale.Y, area.Scale.Z, area.Rotation.Y) ||
            !area.ComponentProperties.TryGetValue("TriggerObserver", out var props)) return false;
        var shapeValue = props.FirstOrDefault(p => p.Key == "shape")?.Value?.ValueArray;
        var radiusValue = props.FirstOrDefault(p => p.Key == "radius")?.Value?.ValueArray;
        var size = props.FirstOrDefault(p => p.Key == "size")?.Value?.ValueArray;
        // Original template data_int_mission_area_sphere (main/567bc7f274.ab) defaults to2.
        // Instance shape always overrides its template (including a sphere template used as a box).
        // A radius-only trigger volume, such as Crisis No. 1 actor 60, defines a sphere.
        bool hasSphereGeometry = area.EntityDataIdKey == "int_mission_area_sphere" ||
            (area.EntityDataIdKey == "int_trigger_volume" && radiusValue?.Count == 1 && size == null);
        long shape = shapeValue?.FirstOrDefault()?.ValueBit64 ??
            (hasSphereGeometry ? 2 : 1);
        var center = props.FirstOrDefault(p => p.Key == "center")?.Value?.ValueArray;
        float cx = 0, cy = 0, cz = 0;
        if (center != null)
        {
            if (center.Count != 3) return false;
            cx = Float(center[0]) * area.Scale.X;
            cy = Float(center[1]) * area.Scale.Y;
            cz = Float(center[2]) * area.Scale.Z;
        }
        if (!Finite(cx, cy, cz)) return false;
        double angle = area.Rotation.Y * Math.PI / 180;
        double dx = point.X - area.Position.X, dz = point.Z - area.Position.Z;
        double x = dx * Math.Cos(angle) - dz * Math.Sin(angle) - cx;
        double y = point.Y - area.Position.Y - cy;
        double z = dx * Math.Sin(angle) + dz * Math.Cos(angle) - cz;
        if (shape == 2)
        {
            if (radiusValue?.Count != 1) return false;
            float radius = Float(radiusValue[0]) * Math.Max(Math.Abs(area.Scale.X), Math.Max(Math.Abs(area.Scale.Y), Math.Abs(area.Scale.Z)));
            return float.IsFinite(radius) && radius > 0 && x * x + y * y + z * z <= (double)radius * radius;
        }
        if (shape != 1) return false;
        if (size?.Count != 3) return false;
        float sx = Float(size[0]) * Math.Abs(area.Scale.X) / 2;
        float sy = Float(size[1]) * Math.Abs(area.Scale.Y) / 2;
        float sz = Float(size[2]) * Math.Abs(area.Scale.Z) / 2;
        return Finite(sx, sy, sz) && sx > 0 && sy > 0 && sz > 0 &&
            Math.Abs(x) <= sx && (horizontalOnly || Math.Abs(y) <= sy) && Math.Abs(z) <= sz;
    }

    private static float Float(LvPropertyArrayItem value) => BitConverter.Int32BitsToSingle((int)value.ValueBit64);
    private static bool Finite(params float[] values) => values.All(float.IsFinite);
}
