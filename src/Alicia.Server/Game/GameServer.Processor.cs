using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Transport retries are scoped to this session; UpSeqId can restart on reconnect.
    private readonly ConditionalWeakTable<SceneInterestManager, Dictionary<(int, ulong), (string Hash, ScFactoryProcessorRet Reply)>> _processorReplies = new();

    private async Task HandleProcessorCraftAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, int command, CancellationToken ct)
    {
        using var input = new MemoryStream(body);
        ProcessorCraftRequest request;
        switch ((CmdId)command)
        {
            case CmdId.CsFactoryProcessorMakeItem:
                var item = Serializer.Deserialize<CsFactoryProcessorMakeItem>(input);
                request = new(item.Region, item.NodeId, item.FormulaId, item.Count, 0, false, []);
                break;
            case CmdId.CsFactoryProcessorMakeEquip:
                var equip = Serializer.Deserialize<CsFactoryProcessorMakeEquip>(input);
                request = new(equip.Region, equip.NodeId, equip.FormulaId, equip.Count, 1, equip.UseRefinePoint, []);
                break;
            case CmdId.CsFactoryProcessorMakeGem:
                var gem = Serializer.Deserialize<CsFactoryProcessorMakeGem>(input);
                request = new(gem.Region, gem.NodeId, gem.FormulaId, gem.Count, 2, false, gem.CostGemInstIds);
                break;
            default:
                var recast = Serializer.Deserialize<CsFactoryProcessorRecastGem>(input);
                request = new(recast.Region, recast.NodeId, recast.FormulaId, recast.Count, 3, false, recast.CostGemInstIds);
                break;
        }
        string hash = Convert.ToHexString(SHA256.HashData(body));
        var cache = _processorReplies.GetOrCreateValue(interest);
        var key = (command, head.UpSeqId);
        if (head.UpSeqId != 0 && cache.TryGetValue(key, out var previous))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryProcessorRet, head.UpSeqId,
                previous.Hash == hash ? previous.Reply : new ScFactoryProcessorRet(), ct);
            return;
        }
        // ExportSave contains node references: deep-copy for rollback of processor points/state too.
        var before = JsonSerializer.Deserialize<InventorySaveState>(JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        if (!interest.Inventory.TryCraftProcessor(request, interest.CurrentScene, _tables, out var result, out string error))
        {
            OnLog?.Invoke("WARN", "Processor", error);
            await SendPacketAsync(stream, CmdId.ScFactoryProcessorRet, head.UpSeqId, new ScFactoryProcessorRet(), ct);
            return;
        }
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            OnLog?.Invoke("WARN", "Processor", "Craft save failed; materials, instances and processor state rolled back.");
            await SendPacketAsync(stream, CmdId.ScFactoryProcessorRet, head.UpSeqId, new ScFactoryProcessorRet(), ct);
            return;
        }
        if (head.UpSeqId != 0)
        {
            if (cache.Count >= 256) cache.Remove(cache.Keys.First());
            cache[key] = (hash, result!.Reply);
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId), result!.Inventory, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyProcessor, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyProcessor { Machines = [result.Machine] }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryProcessorRet, head.UpSeqId, result.Reply, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleProcessorReadAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        using var input = new MemoryStream(body);
        var request = Serializer.Deserialize<CsFactoryProcessorMarkUnlockFormulaRead>(input);
        var before = interest.ExportInventorySave();
        var ids = request.ReadFormulaIds.Where(id => _tables.ProcessorCrafts.ContainsKey(id) &&
            interest.Inventory.UnlockedFormulas.Contains(id)).Distinct(StringComparer.Ordinal).ToList();
        foreach (string id in ids) interest.Inventory.ReadProcessorFormulas.Add(id);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScFactoryModifyProcessor, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyProcessor { NewUnlockedFormulaRemove = ids }, ct);
    }
}
