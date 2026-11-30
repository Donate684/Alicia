using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SyncFactoryStoryProvisionsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        // Original English line3D255CE8C33B9B6F explicitly says the CON-Term
        // FABPORT beacon is already in the Bag. Restore that missing provision,
        // not arbitrary items requested by CheckBuildingStateInArea objectives.
        const string quest = "mission_mai_e1m9_q#d0d80g", item = "item_port_sp_workshop_1";
        const string claim = "story-provision:3D255CE8C33B9B6F:" + item;
        if (!interest.Missions.IsQuestProcessing(quest) || interest.CurrentScene != "map01_lv001" ||
            interest.Inventory.FactorySupplyClaims.Contains(claim)) return;
        var before = interest.ExportInventorySave();
        var grids = new List<ScdItemGrid>();
        bool alreadyOwned = interest.Inventory.GetTotalCount(item) > 0 || interest.Inventory.FactoryNodes.Any(n =>
            _tables.TryGetBuildingItemId(n.TemplateId, out var buildingItem) && buildingItem == item);
        if (!alreadyOwned && !interest.Inventory.TryAddStoryBeacon(item, _tables, grids)) return;
        interest.Inventory.FactorySupplyClaims.Add(claim);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            return;
        }
        if (grids.Count > 0)
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(bagGrids: grids, isNew: true), ct);
    }
}

public sealed partial class InventoryManager
{
    internal bool TryAddStoryBeacon(string item, TableAssetsLoader tables, List<ScdItemGrid> grids) =>
        tables.Items.TryGetValue(item, out var definition) && definition.MaxBackpackStackCount > 0 &&
        AddToBagSlots(item, 1, definition.MaxBackpackStackCount, grids) == 0;
}
