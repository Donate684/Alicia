using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryStorageTransferAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp request, string region, CancellationToken ct)
    {
        if (request.OpType != (request.MoveItemGridBoxToBag != null ? 34 : 33))
        {
            await RejectFactoryOpAsync(stream, head, request, "Storage operation does not match its payload.", ct);
            return;
        }
        uint component = request.MoveItemGridBoxToBag?.ComponentId ?? request.MoveItemBagToGridBox!.ComponentId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.SceneName == interest.CurrentScene &&
            GetFactoryRegion(n.SceneName) == region && _tables.FactoryStoragers.ContainsKey(n.TemplateId) &&
            FactoryNodeBuilder.Build(n, _tables, false).Components.Any(c => c.ComponentId == component && c.GridBox != null));
        if (node == null)
        {
            await RejectFactoryOpAsync(stream, head, request, "Unknown storage component.", ct);
            return;
        }
        var before = interest.ExportInventorySave();
        // ExportSave shares node objects. Copy cells before a transfer so rollback retains their original counts.
        var originalCells = node.GridBoxItems;
        node.GridBoxItems = originalCells?.Select(i => new SavedFactoryStorageItem { ItemId = i.ItemId, Count = i.Count }).ToList();
        var changed = new List<ScdItemGrid>(); var removed = new List<int>();
        bool success = (request.MoveItemGridBoxToBag is { } toBag
            ? interest.Inventory.TryMoveStorageToBag(node, toBag.GridBoxIndex, toBag.BagGridIndex, _tables, changed)
            : interest.Inventory.TryMoveBagToStorage(node, request.MoveItemBagToGridBox!.BagGridIndex,
                request.MoveItemBagToGridBox.GridBoxIndex, _tables, changed, removed));
        if (!success)
        {
            node.GridBoxItems = originalCells;
            await RejectFactoryOpAsync(stream, head, request, "Unknown storage component, empty source or unavailable destination slot.", ct);
            return;
        }
        if (!SaveFactoryRequest(interest, request, head))
        {
            node.GridBoxItems = originalCells;
            interest.Inventory.LoadFromSave(before, _tables);
            await RejectFactoryOpAsync(stream, head, request, "Storage transfer could not be saved.", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed), ct);
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = request.Index, OpType = request.OpType,
            MoveItemGridBoxToBag = request.MoveItemGridBoxToBag != null ? new() : null,
            MoveItemBagToGridBox = request.MoveItemBagToGridBox != null ? new() : null
        }, ct);
        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, ct);
    }
}
