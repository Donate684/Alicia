using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class InventoryPersistence
{
    internal static bool TryCommit(SceneInterestManager player, InventorySaveState before, TableAssetsLoader tables)
    {
        if (PlayerSaveManager.TrySaveInventory(player.Uid, player.ExportInventorySave()))
            return true;

        player.Inventory.LoadFromSave(before, tables);
        return false;
    }
}
