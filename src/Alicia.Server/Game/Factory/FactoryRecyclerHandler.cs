using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class FactoryRecyclerHandler
{
    internal const int ProcessingSpeed = 30;
    internal const string TemplateId = "sp_rec_sta_1";

    internal static bool IsRecycler(SavedFactoryNode node) => node.TemplateId == TemplateId;

    internal static async Task CommitAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsFactoryRecyclerCommitMaterial>(body.AsSpan());
        var node = Resolve(ctx, request.Region, request.NodeId);
        bool success = node != null && await CommitSelectionAsync(ctx, node, request.Materials);
        await ctx.SendAsync(CmdId.ScFactoryRecyclerCommitMaterial, head.UpSeqId, new ScFactoryRecyclerCommitMaterial { Success = success });
    }

    internal static async Task<bool> FetchAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsFactoryRecyclerFetchProduct>(body.AsSpan());
        var reply = new ScFactoryRecyclerFetchProduct();
        if (Resolve(ctx, request.Region, request.NodeId) is { } node)
        {
            long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
            var current = AtTime(node, ctx.Tables, now);
            if (current.Products.Count > 0)
            {
                var gains = current.Products;
                long progress = ProgressAt(current, now);
                var next = Configure(current with { Products = [], Progress = progress }, node, ctx.Tables, now);
                if (TrySave(ctx, node, next, [], gains, out var delta))
                {
                    await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, delta);
                    await NotifyAsync(ctx, node);
                    reply.Items = gains.OrderBy(p => p.Key, StringComparer.Ordinal)
                        .Select(p => new ScdItemGrid { Id = p.Key, Count = p.Value }).ToList();
                }
            }
        }
        await ctx.SendAsync(CmdId.ScFactoryRecyclerFetchProduct, head.UpSeqId, reply);
        return reply.Items.Count > 0;
    }

    internal static async Task<bool> SyncAsync(SessionContext ctx, bool deferSave = false)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad) return true;
        long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        foreach (var node in player.Inventory.FactoryNodes.Where(n => n.SceneName == player.CurrentScene && n.Recycler != null && IsRecycler(n)))
        {
            var next = AtTime(node, ctx.Tables, now);
            if (ReferenceEquals(next, node.Recycler)) continue;
            if (deferSave)
            {
                node.Recycler = next;
                PlayerSaveManager.ScheduleFactoryState(player.Uid, player.Inventory);
            }
            else if (!TrySave(ctx, node, next, [], [], out _)) return false;
            await NotifyAsync(ctx, node);
        }
        return true;
    }

    private static SavedFactoryNode? Resolve(SessionContext ctx, string wireRegion, uint nodeId)
    {
        var player = ctx.Interest;
        string? region = ctx.Tables.GetFactoryRegion(player.CurrentScene, ctx.LevelData.GetScene(player.CurrentScene));
        return !player.IsAuthenticated || player.PendingTeleportOnSceneLoad || region == null ||
            wireRegion != FactorySyncAndSimulationService.ClientBootstrapRegionName && wireRegion != region
            ? null : player.Inventory.FactoryNodes.Find(n => n.NodeId == nodeId && n.SceneName == player.CurrentScene && IsRecycler(n));
    }

    private static async Task<bool> CommitSelectionAsync(SessionContext ctx, SavedFactoryNode node, List<SubmitItem> selection)
    {
        var tables = ctx.Tables;
        if (!HasConfig(tables)) return false;
        long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        var current = AtTime(node, tables, now);
        var target = new Dictionary<string, int>(StringComparer.Ordinal);
        var equipment = new Dictionary<ulong, SavedEquipInstance>();
        var inventory = ctx.Interest.Inventory;
        foreach (var item in selection)
        {
            if (item.Count is 0 or > int.MaxValue ||
                !tables.RecyclerMaterials.TryGetValue(item.ItemId, out var material) || material.NeedValue <= 0 ||
                !tables.Items.ContainsKey(item.ItemId)) return false;
            if (item.IsInst)
            {
                var equip = current.Equipment.GetValueOrDefault(item.InstId) ?? inventory.Equips.GetValueOrDefault(item.InstId);
                if (item.Count != 1 || item.InstId == 0 ||
                    equip is not { BagGridIndex: null, IsLock: false, EquipCharId: 0 } ||
                    equip.TemplateId != item.ItemId || !equipment.TryAdd(item.InstId, equip)) return false;
                continue;
            }
            if (item.InstId != 0 ||
                InventoryManager.ResolveDepotType(item.ItemId, tables) is ItemDepotType.Equip or ItemDepotType.Weapon or ItemDepotType.WeaponGem ||
                !target.TryAdd(item.ItemId, (int)item.Count)) return false;
        }
        var next = current with
        {
            Materials = target, Equipment = equipment, Progress = ProgressAt(current, now),
            SpeedBonus = FactoryStaffHandler.RecyclerSpeedBonus(ctx.Interest, tables)
        };
        long capacity = (long)(tables.FacRecyclerConst.RecTempStorageLength - current.Products.Values.Sum()) *
            tables.FacRecyclerConst.RecRoundNeedValue;
        long points = Value(next, tables) + current.Remainder;
        // The fill panel permits the final whole item when the meter is below capacity.
        if (points > capacity && !selection.Any(item =>
            points - tables.RecyclerMaterials[item.ItemId].NeedValue < capacity)) return false;

        var costs = new List<(string Id, uint Count)>();
        var returns = new Dictionary<string, int>();
        foreach (string id in current.Materials.Keys.Union(target.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            int added = target.GetValueOrDefault(id) - current.Materials.GetValueOrDefault(id);
            if (added > 0) costs.Add((id, (uint)added));
            if (added < 0) returns.Add(id, -added);
        }
        if (!inventory.ValidateAcrossBagAndDepots(costs)) return false;
        var loaded = equipment.Where(e => !current.Equipment.ContainsKey(e.Key)).Select(e => e.Value).ToList();
        var unloaded = current.Equipment.Where(e => !equipment.ContainsKey(e.Key)).Select(e => e.Value).ToList();
        bool changed = costs.Count != 0 || returns.Count != 0 || loaded.Count != 0 || unloaded.Count != 0;
        if (!changed && ReferenceEquals(current, node.Recycler)) return true;

        next = Configure(next, node, tables, now);
        if (!TrySave(ctx, node, next, costs, returns, out var delta, loaded, unloaded)) return false;
        if (changed)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, delta);
        await NotifyAsync(ctx, node);
        return true;
    }

    private static bool HasConfig(TableAssetsLoader tables) =>
        tables.RecyclerProducts.Count > 0 && tables.FacRecyclerConst is
            { RecRoundNeedValue: > 0, RecTempStorageLength: > 0, RecBasicGenerateTime: > 0 };

    private static int ItemValue(string id, TableAssetsLoader tables) =>
        tables.RecyclerMaterials.GetValueOrDefault(id)?.NeedValue ?? 0;

    private static long Value(SavedFactoryRecycler state, TableAssetsLoader tables) =>
        state.Materials.Sum(p => (long)p.Value * ItemValue(p.Key, tables)) +
        state.Equipment.Values.Sum(e => (long)ItemValue(e.TemplateId, tables));

    private static long ProgressAt(SavedFactoryRecycler state, long now) =>
        state.Progress + (state.Running ? (long)(Math.Max(0, now - state.UpdatedAt) * Speed(state)) : 0);

    internal static double Speed(SavedFactoryRecycler state) => ProcessingSpeed * (1 + state.SpeedBonus);

    internal static SavedFactoryRecycler RebaseSpeed(SavedFactoryNode node, TableAssetsLoader tables, long now, double bonus)
    {
        var state = AtTime(node, tables, now);
        return state with { SpeedBonus = bonus, Progress = ProgressAt(state, now), UpdatedAt = now };
    }

    private static SavedFactoryRecycler Configure(SavedFactoryRecycler state, SavedFactoryNode node, TableAssetsLoader tables, long now)
    {
        var settings = tables.FacRecyclerConst;
        bool run = !node.Disabled && state.Products.Values.Sum() < settings.RecTempStorageLength &&
            state.Remainder + Value(state, tables) >= settings.RecRoundNeedValue;
        return state with { Running = run, UpdatedAt = now, Progress = run ? state.Progress : 0 };
    }

    private static SavedFactoryRecycler AtTime(SavedFactoryNode node, TableAssetsLoader tables, long now)
    {
        var existing = node.Recycler ?? new SavedFactoryRecycler([], [], 0, now, 0, false);
        if (!HasConfig(tables)) return existing;
        if (!existing.Running)
        {
            var configured = Configure(existing, node, tables, now);
            return configured.Running ? configured : existing;
        }
        var settings = tables.FacRecyclerConst;
        long elapsed = ProgressAt(existing, now);
        if (!node.Disabled && elapsed < settings.RecBasicGenerateTime) return existing;
        var materials = new Dictionary<string, int>(existing.Materials, StringComparer.Ordinal);
        var products = new Dictionary<string, int>(existing.Products, StringComparer.Ordinal);
        var equipment = new Dictionary<ulong, SavedEquipInstance>(existing.Equipment);
        var next = existing with { Materials = materials, Products = products, Equipment = equipment };
        int points = existing.Remainder;
        int output = products.Values.Sum();
        while (elapsed >= settings.RecBasicGenerateTime && output < settings.RecTempStorageLength &&
            points + Value(next, tables) >= settings.RecRoundNeedValue)
        {
            foreach (string id in materials.Keys.Order(StringComparer.Ordinal).ToArray())
            {
                if (points >= settings.RecRoundNeedValue) break;
                int value = ItemValue(id, tables);
                if (value <= 0) continue;
                int use = Math.Min(materials[id], (settings.RecRoundNeedValue - points - 1) / value + 1);
                points += use * value;
                if (materials[id] == use) materials.Remove(id); else materials[id] -= use;
            }
            foreach (ulong id in equipment.Keys.Order().ToArray())
            {
                if (points >= settings.RecRoundNeedValue) break;
                int value = ItemValue(equipment[id].TemplateId, tables);
                if (value <= 0) continue;
                points += value;
                equipment.Remove(id);
            }
            points -= settings.RecRoundNeedValue;
            string result = tables.RecyclerProducts[DiagnosticExecution.NextRandom(0, tables.RecyclerProducts.Count)];
            products[result] = products.GetValueOrDefault(result) + 1;
            output++;
            elapsed -= settings.RecBasicGenerateTime;
        }
        return Configure(next with { Remainder = points, Progress = elapsed }, node, tables, now);
    }

    private static bool TrySave(SessionContext ctx, SavedFactoryNode node, SavedFactoryRecycler next,
        List<(string Id, uint Count)> costs, Dictionary<string, int> gains, out ScItemBagSyncModify delta,
        List<SavedEquipInstance>? load = null, List<SavedEquipInstance>? unload = null)
    {
        var inventory = ctx.Interest.Inventory;
        var snapshot = inventory.ExportSave();
        var staged = new InventoryManager();
        staged.LoadFromSave(snapshot, ctx.Tables);
        Apply(staged);
        var before = node.Recycler;
        node.Recycler = next;
        if (!PlayerSaveManager.TrySaveBatch(ctx.Interest.Uid, new() { Inventory = staged.ExportSave() }))
        {
            node.Recycler = before;
            delta = new();
            return false;
        }
        delta = Apply(inventory);
        return true;

        ScItemBagSyncModify Apply(InventoryManager target)
        {
            var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var grids = new List<ScdItemGrid>();
            var removed = new List<int>();
            var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
            Dictionary<ItemDepotType, List<ulong>>? deleted = null;
            if (load != null && unload != null)
            {
                target.MoveRecyclerEquipment(load, unload, instances);
                if (load.Count != 0) deleted = new() { [ItemDepotType.Equip] = load.Select(e => e.InstId).ToList() };
            }
            target.ConsumeAcrossBagAndDepots(costs, depots, grids, removed);
            foreach (var (id, count) in gains)
                target.GrantToBagOrDepot(id, count, ctx.Tables, depots, instances, grids);
            return target.BuildSyncModifyPacket(depots, instances, deleted, bagGrids: grids, delBagGrids: removed);
        }
    }

    internal static Task NotifyAsync(SessionContext ctx, SavedFactoryNode node) =>
        ctx.NotifyAsync(CmdId.ScFactoryModifyRecycler, new ScFactoryModifyRecycler
        {
            Machines = [FactoryNodeBuilder.BuildRecycler(node, FactorySyncAndSimulationService.ClientBootstrapRegionName)]
        });
}
