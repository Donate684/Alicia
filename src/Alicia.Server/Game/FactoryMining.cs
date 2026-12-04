using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>User-approved reconstruction: original mine anchors, one item/cycle, table speed,
/// original frame-based total progress. No density/depletion/drone policy is invented as Alpha fact.</summary>
public static class FactoryMining
{
    // TAlpha RemoteFactoryStaticDataQuery.get_generalTotalProgress2393E50 returns this literal.
    // Saved simulation remains in authored tickBasedTotalProgress units; only the wire is scaled.
    public const long NativeTotalProgress = 0x1EE62800;
    public static bool RequiresPower(string templateId, TableAssetsLoader tables) =>
        tables.FactoryBuildings[templateId].PowerConsume > 0;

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

    internal static int StaffSpeed(SavedFactoryNode node, TableAssetsLoader tables, string item,
        Alicia.Core.Network.Packets.ScdFactorySkillBoardMachine? board)
    {
        int speed = tables.FactoryMiners[node.TemplateId].Speed;
        double bonus = (item == "item_originium_ore" ? board?.MinerOrgDeltaScale : board?.MinerUorgDeltaScale) ?? 0;
        return (int)Math.Round(speed * (1 + bonus), MidpointRounding.AwayFromZero);
    }

    public static string ResolveItem(SavedFactoryNode node, TableAssetsLoader tables)
    {
        if (!tables.FactoryMiners.TryGetValue(node.TemplateId, out var miner)) return "";
        var footprint = FactoryGeometry.Footprint(node.GridX, node.GridY, node.Direction, tables.FactoryBuildings[node.TemplateId].Range!);
        var items = tables.FactoryMineAnchors.Where(m => m.Scene == node.SceneName && miner.Mineable.Contains(m.Item) &&
            m.X >= footprint.Left && m.X < footprint.Right &&
            m.Y >= footprint.Bottom && m.Y < footprint.Top).Select(m => m.Item).Distinct().ToList();
        return items.Count == 1 ? items[0] : "";
    }

    private static readonly Dictionary<string, int> EmptyBuffer = [];

    public static bool Advance(SavedFactoryNode node, TableAssetsLoader tables, long frames) =>
        Advance(node, tables, frames, ResolveItem(node, tables));

    public static bool Advance(SavedFactoryNode node, TableAssetsLoader tables, long frames, string resolvedItem,
        Action<string, long>? record = null, int? staffSpeed = null)
    {
        long total = tables.FactoryConstants.TickBasedTotalProgress;
        if (resolvedItem.Length == 0 || total <= 0 || frames <= 0 || !tables.FactoryMiners.TryGetValue(node.TemplateId, out var miner) || miner.Speed <= 0)
            return false;
        var state = node.Machine!;
        // Moving onto a different mineral cannot turn already-paid progress into another item.
        if (state.FormulaId.Length > 0 && state.FormulaId != resolvedItem && state.Progress > 0) return false;
        state.Buffers.TryGetValue(51, out var existing);
        int room = FactoryProduction.Room(existing ?? EmptyBuffer, resolvedItem, tables);
        if (room <= 0) return false;
        int speed = staffSpeed ?? miner.Speed;
        long work = Math.Min(Math.Min(frames, long.MaxValue / speed) * speed, (long)room * total - state.Progress);
        if (work <= 0) return false;
        long progress = state.Progress + work;
        int cycles = (int)(progress / total);
        state.Progress = progress % total;
        state.FormulaId = resolvedItem;
        if (cycles > 0)
        {
            existing ??= [];
            existing[resolvedItem] = existing.GetValueOrDefault(resolvedItem) + cycles;
            state.Buffers[51] = existing;
            record?.Invoke(resolvedItem, cycles);
        }
        else
        {
            state.Buffers[51] = existing ?? [];
        }
        return true;
    }

    public static long FramesToNextCycle(SavedFactoryNode node, TableAssetsLoader tables, string resolvedItem, int? staffSpeed = null)
    {
        long total = tables.FactoryConstants.TickBasedTotalProgress;
        if (resolvedItem.Length == 0 || total <= 0 || !tables.FactoryMiners.TryGetValue(node.TemplateId, out var miner) || miner.Speed <= 0)
            return long.MaxValue;
        var state = node.Machine;
        if (state == null) return long.MaxValue;
        if (state.FormulaId.Length > 0 && state.FormulaId != resolvedItem && state.Progress > 0) return long.MaxValue;
        state.Buffers.TryGetValue(51, out var existing);
        if (FactoryProduction.Room(existing ?? EmptyBuffer, resolvedItem, tables) <= 0) return long.MaxValue;
        long rem = total - state.Progress;
        int speed = staffSpeed ?? miner.Speed;
        return rem <= 0 ? 1 : (rem + speed - 1) / speed;
    }

    public static bool Blocked(SavedFactoryNode node, TableAssetsLoader tables)
    {
        string item = ResolveItem(node, tables);
        return item.Length == 0 || FactoryProduction.Room(node.Machine?.Buffers.GetValueOrDefault(51) ?? [], item, tables) <= 0;
    }
}
