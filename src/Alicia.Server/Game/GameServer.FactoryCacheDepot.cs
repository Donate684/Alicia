using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryCacheToDepotAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp request, string region, CancellationToken ct)
    {
        var op = request.MoveItemCacheToDepot!;
        var (node, position) = FindMachineBuffer(interest, op.ComponentId);
        if (node?.Machine == null || position is < 41 or > 54 ||
            !node.Machine.Buffers.TryGetValue(position, out var buffer) ||
            !buffer.TryGetValue(op.ItemId, out int count) || count <= 0 ||
            !_tables.Items.TryGetValue(op.ItemId, out var item) || item.DepotType != ItemDepotType.Factory ||
            interest.Inventory.FactoryItems.GetValueOrDefault(op.ItemId) > long.MaxValue - count)
        {
            await RejectFactoryOpAsync(stream, head, request, "Empty cache or invalid factory depot item.", ct);
            return;
        }
        var before = interest.ExportInventorySave();
        var old = node.Machine;
        node.Machine = old.Copy();
        node.Machine.Buffers[position].Remove(op.ItemId);
        var (_, total) = interest.Inventory.AddStackable(ItemDepotType.Factory, op.ItemId, count);
        if (!SaveFactoryRequest(interest, request, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, _tables);
            await RejectFactoryOpAsync(stream, head, request, "Cache to depot transfer could not be saved.", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: new()
            { [ItemDepotType.Factory] = new() { [op.ItemId] = total } }), ct);
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, MoveItemCacheToDepot = new() }, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }
}
