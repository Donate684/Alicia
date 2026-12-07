using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles processor item/equip/gem crafting, formula read markers,
/// factory technology research, and preplaced factory building repairs.
/// </summary>
public sealed class FactoryCraftAndTechHandler(IServerTransport transport, ISessionEventDispatcher events,
    FactorySyncAndSimulationService sync)
{
    private readonly IServerTransport _transport = transport;
    private readonly ISessionEventDispatcher _events = events;

    // Transport retries are scoped to this session; UpSeqId can restart on reconnect.
    private readonly ConditionalWeakTable<SceneInterestManager, Dictionary<(int, ulong), (string Hash, ScFactoryProcessorRet Reply)>> _processorReplies = new();

    public async Task HandleProcessorCraftAsync(SessionContext ctx, byte[] body, CsHead head, int command)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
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
            await ctx.SendAsync(CmdId.ScFactoryProcessorRet, head.UpSeqId,
                previous.Hash == hash ? previous.Reply : new ScFactoryProcessorRet());
            return;
        }

        // ExportSave contains node references: deep-copy for rollback of processor points/state too.
        var before = JsonSerializer.Deserialize<InventorySaveState>(JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        if (!interest.Inventory.TryCraftProcessor(request, interest.CurrentScene, tables, out var result, out string error))
        {
            ctx.Log("WARN", "Processor", error);
            await ctx.SendAsync(CmdId.ScFactoryProcessorRet, head.UpSeqId, new ScFactoryProcessorRet());
            return;
        }
        if (!InventoryPersistence.TryCommit(interest, before, tables))
        {
            ctx.Log("WARN", "Processor", "Craft save failed; materials, instances and processor state rolled back.");
            await ctx.SendAsync(CmdId.ScFactoryProcessorRet, head.UpSeqId, new ScFactoryProcessorRet());
            return;
        }
        if (head.UpSeqId != 0)
        {
            if (cache.Count >= 256) cache.Remove(cache.Keys.First());
            cache[key] = (hash, result!.Reply);
        }
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, result!.Inventory);
        await ctx.NotifyAsync(CmdId.ScFactoryModifyProcessor, new ScFactoryModifyProcessor { Machines = [result.Machine] });
        await ctx.SendAsync(CmdId.ScFactoryProcessorRet, head.UpSeqId, result.Reply);
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public static async Task HandleProcessorReadAsync(SessionContext ctx, byte[] body)
    {
        var interest = ctx.Interest;
        var tables = ctx.Tables;
        var request = Serializer.Deserialize<CsFactoryProcessorMarkUnlockFormulaRead>(new MemoryStream(body));
        var before = interest.ExportInventorySave();
        var ids = request.ReadFormulaIds.Where(id => tables.ProcessorCrafts.ContainsKey(id) &&
            interest.Inventory.UnlockedFormulas.Contains(id)).Distinct(StringComparer.Ordinal).ToList();
        foreach (string id in ids) interest.Inventory.ReadProcessorFormulas.Add(id);
        if (!InventoryPersistence.TryCommit(interest, before, tables)) return;
        await ctx.NotifyAsync(CmdId.ScFactoryModifyProcessor, new ScFactoryModifyProcessor { NewUnlockedFormulaRemove = ids });
    }

    public async Task HandleFactoryTechnologyAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        string id = Serializer.Deserialize<CsFactorySttUnlockNode>(new MemoryStream(body)).NodeId;
        var before = JsonSerializer.Deserialize<InventorySaveState>(JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        if (!FactoryTechnology.TryUnlock(interest.Inventory, tables, id, out var delta, out string error))
        {
            ctx.Log("WARN", "Technology", $"'{id}': {error}");
            await ctx.SendAsync(CmdId.ScFactoryModifyStt, head.UpSeqId, new ScFactoryModifyStt());
            return;
        }
        var formulas = interest.Inventory.UnlockOwnedBlueprintFormulas(tables);
        if (!InventoryPersistence.TryCommit(interest, before, tables))
        {
            ctx.Log("WARN", "Technology", "Research save failed; costs, rewards and unlock rolled back.");
            await ctx.SendAsync(CmdId.ScFactoryModifyStt, head.UpSeqId, new ScFactoryModifyStt());
            return;
        }
        if (delta != null)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, delta);
        if (formulas.Count > 0)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyFormulaMan, new ScFactoryModifyFormulaMan { NewUnlocked = formulas });
        if (before.UnlockedTechnologies?.Contains(id) != true &&
            FactoryTechnology.StationUpgrade(tables.FactoryTechNodes[id], tables) is { } upgrade)
        {
            int? buildingType = tables.FactoryBuildings.GetValueOrDefault(upgrade.Template)?.Type;
            if (buildingType == 20)
            {
                var machines = interest.Inventory.FactoryNodes.Where(n => n.TemplateId == upgrade.Template)
                    .Select(n => FactoryProcessor.Project(n, tables.ProcessorConst)).ToList();
                if (machines.Count > 0)
                    await ctx.NotifyAsync(CmdId.ScFactoryModifyProcessor, new ScFactoryModifyProcessor { Machines = machines });
            }
            else if (buildingType == 13)
            {
                var machines = interest.Inventory.FactoryNodes.Where(n => n.TemplateId == upgrade.Template)
                    .Select(n => FactoryManufacturing.Project(n, FactorySyncAndSimulationService.ClientBootstrapRegionName,
                        FactoryStaffHandler.ManufactureCostDelta(interest, n, tables),
                        FactoryTechnology.StationLevel(interest.Inventory, tables, n.TemplateId)))
                    .ToList();
                if (machines.Count > 0)
                    await ctx.NotifyAsync(CmdId.ScFactoryModifyManufacture, new ScFactoryModifyManufacture { Machines = machines });
            }
            else if (buildingType == 9)
            {
                var machines = interest.Inventory.FactoryNodes.Where(n => n.TemplateId == upgrade.Template)
                    .Select(n => FactoryTrading.Project(n, FactorySyncAndSimulationService.ClientBootstrapRegionName, tables,
                        FactoryTechnology.StationLevel(interest.Inventory, tables, n.TemplateId)))
                    .ToList();
                if (machines.Count > 0)
                    await ctx.NotifyAsync(CmdId.ScFactoryModifyTrade, new ScFactoryModifyTrade { Machines = machines });
            }
        }
        await ctx.SendAsync(CmdId.ScFactoryModifyStt, head.UpSeqId,
            new ScFactoryModifyStt { Nodes = FactoryTechnology.Project(interest.Inventory, tables).Nodes.Where(n => n.Id == id).ToList() });
        if (before.UnlockedTechnologies?.Contains(id) != true &&
            FactoryTechnology.Expansion(tables.FactoryTechNodes[id], tables) is { } expansion &&
            sync.GetFactoryRegion(expansion.Scene) is { } region)
            await sync.SyncFactoryCapacityAsync(ctx, region);
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        if (before.UnlockedTechnologies?.Contains(id) != true && FactoryTechnology.LogisticsUnlock(tables.FactoryTechNodes[id]) != null)
            await ctx.NotifyAsync(CmdId.ScSyncAllUnlock, ProgressionArchiveService.BuildClientUnlocks(interest.Inventory, tables));
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public static Task SyncFactoryTechnologyAsync(SessionContext ctx) =>
        ctx.NotifyAsync(CmdId.ScFactoryModifyStt,
            new ScFactoryModifyStt { Nodes = FactoryTechnology.Project(ctx.Interest.Inventory, ctx.Tables).Nodes });

    internal static Task SyncPowerResearchAsync(SessionContext ctx, string scene)
    {
        var nodes = FactoryTechnology.ProjectPower(ctx.Interest.Inventory, ctx.Tables, scene);
        return nodes.Count == 0 ? Task.CompletedTask : ctx.NotifyAsync(CmdId.ScFactoryModifyStt, new ScFactoryModifyStt { Nodes = nodes });
    }

    public async Task HandleFactoryRepairAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var request = Serializer.Deserialize<CsFactoryRepairBuilding>(new MemoryStream(body));
        if (!tables.FactoryRepairs.TryGetValue(request.RepairId, out var repair) || repair.LevelId != interest.CurrentScene ||
            FactoryRepair.FindNode(interest.Inventory, tables, request.RepairId) is not { } node)
        {
            ctx.Log("WARN", "Factory", $"Rejected unbound/wrong-scene repair '{request.RepairId}'.");
            await ctx.SendAsync(CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair());
            return;
        }
        if (!interest.Inventory.FactoryRepairedBuildings.ContainsKey(request.RepairId))
        {
            var costs = repair.CostItems.GroupBy(c => c.Id, StringComparer.Ordinal)
                .Select(g => (Id: g.Key, Count: g.Sum(c => (long)c.Count))).ToList();
            if (costs.Any(c => c.Count > uint.MaxValue || string.IsNullOrEmpty(c.Id) || !tables.Items.ContainsKey(c.Id)) ||
                !interest.Inventory.ValidateAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count))))
            {
                ctx.Log("WARN", "Factory", $"Repair '{request.RepairId}' lacks materials or has invalid costs.");
                await ctx.SendAsync(CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair());
                return;
            }
            var before = interest.ExportInventorySave();
            var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var grids = new List<ScdItemGrid>();
            var removed = new List<int>();
            interest.Inventory.ConsumeAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count)), depots, grids, removed);
            interest.Inventory.FactoryRepairedBuildings.Add(request.RepairId, node.NodeId);
            if (!InventoryPersistence.TryCommit(interest, before, tables))
            {
                ctx.Log("WARN", "Factory", $"Repair '{request.RepairId}' could not be saved; rolled back.");
                await ctx.SendAsync(CmdId.ScFactoryModifyRepair, head.UpSeqId, new ScFactoryModifyRepair());
                return;
            }
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                interest.Inventory.BuildSyncModifyPacket(stackables: depots, bagGrids: grids, delBagGrids: removed));
        }
        // Buildings contains new BROKEN mappings; RepairIds removes repaired
        // mappings and raises the native FAC_ON_BUILDING_REPAIRED event.
        await ctx.SendAsync(CmdId.ScFactoryModifyRepair, head.UpSeqId,
            new ScFactoryModifyRepair { RepairIds = [request.RepairId] });
        await AdvanceRepairQuestsAsync(ctx);
    }

    public async Task AdvanceRepairQuestsAsync(SessionContext ctx)
    {
        var update = ctx.Interest.Missions.EvaluateRepairConditions(
            ctx.Interest.Inventory, _transport.Tables.Missions, SessionContext.BuildRoleBaseInfo(ctx.Interest));
        if (!update.HasAnyChange) return;
        await _events.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        PlayerSaveManager.SaveMissions(ctx.Interest.Uid, ctx.Interest.Missions.ExportSave());
    }
}
