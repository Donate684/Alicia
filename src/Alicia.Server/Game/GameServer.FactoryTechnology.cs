using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryTechnologyAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        using var input = new MemoryStream(body);
        string id = Serializer.Deserialize<CsFactorySttUnlockNode>(input).NodeId;
        var before = JsonSerializer.Deserialize<InventorySaveState>(JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        if (!FactoryTechnology.TryUnlock(interest.Inventory, _tables, id, out var delta, out string error))
        {
            OnLog?.Invoke("WARN", "Technology", $"'{id}': {error}");
            await SendPacketAsync(stream, CmdId.ScFactoryModifyStt, head.UpSeqId, new ScFactoryModifyStt(), ct);
            return;
        }
        var formulas = interest.Inventory.UnlockOwnedBlueprintFormulas(_tables);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            OnLog?.Invoke("WARN", "Technology", "Research save failed; costs, rewards and unlock rolled back.");
            await SendPacketAsync(stream, CmdId.ScFactoryModifyStt, head.UpSeqId, new ScFactoryModifyStt(), ct);
            return;
        }
        if (delta != null)
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId), delta, ct);
        if (formulas.Count > 0)
            await SendPacketAsync(stream, CmdId.ScFactoryModifyFormulaMan, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyFormulaMan { NewUnlocked = formulas }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyStt, head.UpSeqId,
            new ScFactoryModifyStt { Nodes = FactoryTechnology.Project(interest.Inventory, _tables).Nodes.Where(n => n.Id == id).ToList() }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private Task SyncFactoryTechnologyAsync(Stream stream, SceneInterestManager interest, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScFactoryModifyStt, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyStt { Nodes = FactoryTechnology.Project(interest.Inventory, _tables).Nodes }, ct);
}
