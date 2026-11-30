using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryRepairAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        using var input = new MemoryStream(body);
        var request = Serializer.Deserialize<CsFactoryRepairBuilding>(input);
        if (!_tables.FactoryRepairs.TryGetValue(request.RepairId, out var repair) || repair.LevelId != interest.CurrentScene ||
            FactoryRepair.FindNode(interest.Inventory, _tables, request.RepairId) is not { } node)
        {
            OnLog?.Invoke("WARN", "Factory", $"Rejected unbound/wrong-scene repair '{request.RepairId}'.");
            await SendPacketAsync(stream, CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair(), ct);
            return;
        }
        if (!interest.Inventory.FactoryRepairedBuildings.ContainsKey(request.RepairId))
        {
            var costs = repair.CostItems.GroupBy(c => c.Id, StringComparer.Ordinal)
                .Select(g => (Id: g.Key, Count: g.Sum(c => (long)c.Count))).ToList();
            if (costs.Any(c => c.Count > uint.MaxValue || string.IsNullOrEmpty(c.Id) || !_tables.Items.ContainsKey(c.Id)) ||
                !interest.Inventory.ValidateAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count))))
            {
                OnLog?.Invoke("WARN", "Factory", $"Repair '{request.RepairId}' lacks materials or has invalid costs.");
                await SendPacketAsync(stream, CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair(), ct);
                return;
            }
            var before = interest.ExportInventorySave();
            var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var grids = new List<ScdItemGrid>();
            var removed = new List<int>();
            interest.Inventory.ConsumeAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count)), depots, grids, removed);
            interest.Inventory.FactoryRepairedBuildings.Add(request.RepairId, node.NodeId);
            if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
            {
                interest.Inventory.LoadFromSave(before, _tables);
                OnLog?.Invoke("WARN", "Factory", $"Repair '{request.RepairId}' could not be saved; rolled back.");
                await SendPacketAsync(stream, CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair(), ct);
                return;
            }
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: depots, bagGrids: grids, delBagGrids: removed), ct);
        }
        // Buildings contains new BROKEN mappings; RepairIds removes repaired
        // mappings and raises the native FAC_ON_BUILDING_REPAIRED event.
        await SendPacketAsync(stream, CmdId.ScFactoryModifyRepair, head.UpSeqId,
            new ScFactoryModifyRepair { RepairIds = [request.RepairId] }, ct);
        await AdvanceRepairQuestsAsync(stream, interest, ct);
    }

    private async Task AdvanceRepairQuestsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var update = interest.Missions.EvaluateRepairConditions(interest.Inventory, _tables.Missions, BuildRoleBaseInfo(interest));
        if (!update.HasAnyChange) return;
        await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }
}
