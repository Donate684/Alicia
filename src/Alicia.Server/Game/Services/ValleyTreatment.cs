using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class ValleyTreatment
{
    internal const string Scene = "map01_lv002";
    internal const int ScriptId = 10016;
    internal const string Finished = "isdone";
    private const string Item = "item_quest_e1m5_inhibit";
    private const string TreatmentQuest = "mission_mai_e1m5_q#6";

    internal static ScItemBagSyncModify? Reconcile(SceneInterestManager player, TableAssetsLoader tables, bool persistScript = false)
    {
        var inventory = player.Inventory;
        var missions = player.Missions;
        // The original encounter sets isdone after dlg_e1m5q7 returns.
        if (inventory.AjiTreatmentSettled ||
            player.LevelScripts.GetProperty(Scene, ScriptId, Finished) is not { } flag ||
            !LevelScriptManager.IsBoolTrue(flag) ||
            !missions.IsQuestCompletedOrPassed("mission_mai_e1m5_q#5", tables.Missions) ||
            !missions.IsQuestProcessing(TreatmentQuest) &&
            !missions.IsQuestCompletedOrPassed(TreatmentQuest, tables.Missions))
            return null;

        var before = inventory.ExportSave();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        var slot = inventory.BagGrids.OrderBy(entry => entry.Key)
            .FirstOrDefault(entry => entry.Value.Id == Item && entry.Value.Count > 0);
        if (slot.Value.Count > 0 && !inventory.TryConsumeBagGrid(slot.Key, 1, out _, out _, grids, removed))
            return null;

        inventory.AjiTreatmentSettled = true;
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new()
            {
                Inventory = player.ExportInventorySave(),
                LevelScripts = persistScript ? player.LevelScripts.ExportSave() : null
            }))
        {
            inventory.LoadFromSave(before, tables);
            return null;
        }

        return slot.Value.Count > 0 ? inventory.BuildSyncModifyPacket(bagGrids: grids, delBagGrids: removed) : null;
    }
}
