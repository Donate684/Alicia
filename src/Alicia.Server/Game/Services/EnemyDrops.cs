using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class EnemyDrops
{
    // Alicia balance. The Alpha tables contain candidates, without quantities or odds.
    private const int GemChancePercent = 10;
    private const int CoreChancePercent = 5;

    internal static bool TrySaveDeath(SessionContext ctx, LvEnemy enemy, IReadOnlyList<string> candidates)
    {
        var player = ctx.Interest;
        var loot = player.GroundLoot;
        var tables = ctx.Tables;
        var items = new List<SavedGroundLootItem>();
        foreach (string id in candidates)
        {
            if (id.StartsWith("item_gem_", StringComparison.Ordinal))
            {
                if (player.Inventory.NextGemInstId == ulong.MaxValue || DiagnosticExecution.NextRandom(0, 100) >= GemChancePercent ||
                    ProcessorGemRoll.Create(id, tables) is not { } terms) continue;
                items.Add(new(id, 1, "int_drop_gem", terms));
                continue;
            }

            if (!tables.Items.ContainsKey(id)) continue;
            if (id.StartsWith("item_core_", StringComparison.Ordinal) &&
                (player.Inventory.GetTotalCount(id) > 0 || loot.HasItem(id) ||
                 DiagnosticExecution.NextRandom(0, 100) >= CoreChancePercent)) continue;
            items.Add(GroundLoot.Item(tables, id, 1));
        }

        var drop = items.Count == 0 ? null : GroundLoot.Create(player.CurrentScene, GroundLoot.Monster,
            enemy.EntityDataIdKey, player.Visibility.GetEnemyDropPosition(enemy), items);
        if (drop != null) loot.Add(drop);
        var world = player.ExportWorldSave();
        world.DeadEntities.Add(enemy.LevelLogicId);
        if (PlayerSaveManager.TrySaveWorld(player.Uid, world)) return true;
        if (drop != null) loot.Remove(drop);
        return false;
    }
}
