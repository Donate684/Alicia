using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>User-approved reconstruction: original mine anchors, one item/cycle, table speed,
/// original frame-based total progress. No density/depletion/drone policy is invented as Alpha fact.</summary>
public static class FactoryMining
{
    // TAlpha RemoteFactoryStaticDataQuery.get_generalTotalProgress2393E50 returns this literal.
    // Saved simulation remains in authored tickBasedTotalProgress units; only the wire is scaled.
    public const long NativeTotalProgress = 0x1EE62800;
    public static long WireProgress(long progress, TableAssetsLoader tables)
    {
        long total = tables.FactoryConstants.TickBasedTotalProgress;
        return total > 0 ? (long)((decimal)Math.Clamp(progress, 0, total) * NativeTotalProgress / total) : 0;
    }
    public static long WireRate(int speed, TableAssetsLoader tables)
    {
        long total = tables.FactoryConstants.TickBasedTotalProgress;
        return total > 0 && speed > 0 ? (long)((decimal)speed * 60 * NativeTotalProgress / total / 1000) : 0;
    }

    public static string ResolveItem(SavedFactoryNode node, TableAssetsLoader tables)
    {
        if (!tables.FactoryMiners.TryGetValue(node.TemplateId, out var miner)) return "";
        var r = tables.FactoryBuildings[node.TemplateId].Range!;
        int width = node.Direction % 2 == 0 ? r.Width : r.Height;
        int height = node.Direction % 2 == 0 ? r.Height : r.Width;
        var items = tables.FactoryMineAnchors.Where(m => m.Scene == node.SceneName && miner.Mineable.Contains(m.Item) &&
            m.X >= (long)node.GridX + r.X && m.X < (long)node.GridX + r.X + width &&
            m.Y >= (long)node.GridY + r.Y && m.Y < (long)node.GridY + r.Y + height).Select(m => m.Item).Distinct().ToList();
        return items.Count == 1 ? items[0] : "";
    }

    public static bool Advance(SavedFactoryNode node, TableAssetsLoader tables, long frames)
    {
        string item = ResolveItem(node, tables);
        long total = tables.FactoryConstants.TickBasedTotalProgress;
        if (item.Length == 0 || total <= 0 || frames <= 0 || tables.FactoryMiners[node.TemplateId].Speed <= 0) return false;
        var state = node.Machine!;
        // Moving onto a different mineral cannot turn already-paid progress into another item.
        if (state.FormulaId.Length > 0 && state.FormulaId != item && state.Progress > 0) return false;
        var output = state.Buffers.GetValueOrDefault(51) ?? [];
        int room = FactoryProduction.Room(output, item, tables);
        if (room <= 0) return false;
        int speed = tables.FactoryMiners[node.TemplateId].Speed;
        long work = Math.Min(Math.Min(frames, long.MaxValue / speed) * speed, (long)room * total - state.Progress);
        if (work <= 0) return false;
        long progress = state.Progress + work;
        int cycles = (int)(progress / total);
        state.Progress = progress % total;
        state.FormulaId = item;
        if (cycles > 0) output[item] = output.GetValueOrDefault(item) + cycles;
        state.Buffers[51] = output;
        return true;
    }

    public static bool Blocked(SavedFactoryNode node, TableAssetsLoader tables)
    {
        string item = ResolveItem(node, tables);
        return item.Length == 0 || FactoryProduction.Room(node.Machine?.Buffers.GetValueOrDefault(51) ?? [], item, tables) <= 0;
    }
}
