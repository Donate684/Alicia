using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryStorageTransferAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp request, string region, CancellationToken ct)
    {
        // The typed protobuf oneof identifies the transfer. Preserve/echo the
        // client's OpType; do not guess its enum value from field tags43/44.
        int payloadCount = (request.MoveItemGridBoxToBag != null ? 1 : 0) + (request.MoveItemBagToGridBox != null ? 1 : 0) +
            (request.Place != null ? 1 : 0) + (request.Dismantle != null ? 1 : 0) +
            (request.AddConnection != null ? 1 : 0) + (request.DelConnection != null ? 1 : 0);
        if (payloadCount != 1 || request.OpType <= 0)
        {
            await RejectFactoryOpAsync(stream, head, request, "Invalid storage transfer payload.", ct); return;
        }
        uint component = request.MoveItemGridBoxToBag?.ComponentId ?? request.MoveItemBagToGridBox!.ComponentId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.SceneName == interest.CurrentScene &&
            GetFactoryRegion(n.SceneName) == region && _tables.FactoryStoragers.ContainsKey(n.TemplateId) &&
            FactoryNodeBuilder.Build(n, _tables, false).Components.Any(c => c.ComponentId == component && c.GridBox != null));
        var changed = new List<ScdItemGrid>(); var removed = new List<int>();
        bool success = node != null && (request.MoveItemGridBoxToBag is { } toBag
            ? interest.Inventory.TryMoveStorageToBag(node, toBag.GridBoxIndex, toBag.BagGridIndex, _tables, changed)
            : interest.Inventory.TryMoveBagToStorage(node, request.MoveItemBagToGridBox!.BagGridIndex,
                request.MoveItemBagToGridBox.GridBoxIndex, _tables, changed, removed));
        if (!success)
        {
            await RejectFactoryOpAsync(stream, head, request, "Unknown storage component, empty source or unavailable destination slot.", ct);
            return;
        }
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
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
