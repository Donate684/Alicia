using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    internal long? FactoryFrame { get; set; }
}

public sealed partial class GameServer
{
    private async Task<bool> AdvanceFactoryAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        // Reconstructed simulation rate; all wire timestamps remain epoch milliseconds.
        long now = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() * 60 / 1000;
        long previous = interest.FactoryFrame ?? now;
        if (now < previous) return true;
        interest.FactoryFrame = now;
        if (previous == now) return true;
        var previousStates = new List<(SavedFactoryNode Node, SavedFactoryMachine? Machine, SavedFactoryBelt? Belt)>();
        var changes = new Dictionary<string, List<ScdFactorySyncComponent>>();
        foreach (var group in interest.Inventory.FactoryNodes.GroupBy(n => GetFactoryRegion(n.SceneName)))
        {
            if (group.Key == null || !group.Any(n => n.Machine != null || n.Belt?.Cargo.Length > 0 || _tables.FactoryMiners.ContainsKey(n.TemplateId))) continue;
            var nodes = group.ToList();
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
            var machines = nodes.Where(n => (_tables.FactoryMachines.ContainsKey(n.TemplateId) || _tables.FactoryMiners.ContainsKey(n.TemplateId)) &&
                !n.Disabled && power.PoweredNodes.Contains(n.NodeId) && power.Consumption <= power.Generation).ToList();
            var routes = FactoryConveyor.Resolve(nodes, _tables);
            var changed = new HashSet<SavedFactoryNode>();
            var initialBelts = routes.ToDictionary(r => r.Node.NodeId, r => (r.Node.Belt!.Cargo, r.Node.Belt.LoadedTms, r.Node.Belt.LastPopTms));
            foreach (var node in nodes.Where(n => n.Belt != null || _tables.FactoryMachines.ContainsKey(n.TemplateId) || _tables.FactoryMiners.ContainsKey(n.TemplateId)))
            {
                previousStates.Add((node, node.Machine, node.Belt));
                node.Machine = node.Machine?.Copy() ?? (_tables.FactoryMiners.ContainsKey(node.TemplateId) ? new() : null);
                node.Belt = node.Belt?.Copy();
            }
            // With no transport events all complete cycles can be settled arithmetically.
            // With belts, production precedes transport on each frame. Sorting routes by
            // stable ID arbitrates competition independently of save dictionary ordering.
            long frames = routes.Count == 0 ? now - previous : 1;
            for (long frame = previous + frames; frame <= now; frame += frames)
            {
                bool active = false;
                foreach (var node in machines)
                {
                    if (node.Machine == null || !(_tables.FactoryMiners.ContainsKey(node.TemplateId)
                        ? FactoryMining.Advance(node, _tables, frames)
                        : FactoryProduction.Advance(node.Machine, node.TemplateId, _tables, frames))) continue;
                    changed.Add(node);
                    active = true;
                }
                var vacant = routes.Where(r => r.Node.Belt!.Cargo.Length == 0).Select(r => r.Node.NodeId).ToHashSet();
                foreach (var route in routes)
                    active |= FactoryConveyor.Step(route, _tables, frame * 1000 / 60, changed, vacant);
                if (!active) break;
            }
            if (changed.Count > 0)
                changes[group.Key] = changed.Where(n => n.Belt == null ||
                    initialBelts[n.NodeId] != (n.Belt.Cargo, n.Belt.LoadedTms, n.Belt.LastPopTms)).OrderBy(n => n.NodeId).SelectMany(n =>
                    FactoryNodeBuilder.Build(n, _tables, power.PoweredNodes.Contains(n.NodeId)).Components).ToList();
        }
        if (changes.Count == 0) return true;
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            foreach (var (node, machine, belt) in previousStates) (node.Machine, node.Belt) = (machine, belt);
            interest.FactoryFrame = previous;
            return false;
        }
        if (changes.Values.All(c => c.Count == 0)) return true;
        foreach (var (region, components) in changes.Where(p => p.Value.Count > 0))
            await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionComponents, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyRegionComponents { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                    Name = ToFactoryWireRegion(region), Components = components }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
        return true;
    }

    private (SavedFactoryNode? Node, int Position) FindMachineBuffer(SceneInterestManager interest, uint component)
    {
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == component / 100 &&
            n.SceneName == interest.CurrentScene && (_tables.FactoryMachines.ContainsKey(n.TemplateId) || _tables.FactoryMiners.ContainsKey(n.TemplateId)));
        if (node == null) return (null, 0);
        var wire = FactoryNodeBuilder.Build(node, _tables, false);
        return (node, wire.ComponentPos.FirstOrDefault(p => p.Value == component).Key);
    }

    private async Task HandleFactoryEnableAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        var op = req.EnableNode!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == op.NodeId && n.SceneName == interest.CurrentScene &&
            (_tables.FactoryMachines.ContainsKey(n.TemplateId) || _tables.FactoryMiners.ContainsKey(n.TemplateId)));
        if (node == null)
        {
            await RejectFactoryOpAsync(stream, head, req, "Unknown production machine.", ct);
            return;
        }
        if (node.Disabled == op.Enable)
        {
            node.Disabled = !op.Enable;
            if (!SaveFactoryRequest(interest, req, head))
            {
                node.Disabled = op.Enable;
                await RejectFactoryOpAsync(stream, head, req, "Machine setting could not be saved.", ct);
                return;
            }
            var group = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region);
            var power = FactoryPowerGraph.Evaluate(group, interest.Inventory.FactoryConnections, _tables);
            await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyRegionNodes { Name = ToFactoryWireRegion(region), Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                    Nodes = [FactoryNodeBuilder.Build(node, _tables, power.PoweredNodes.Contains(node.NodeId))] }, ct);
            await SyncFactoryPowerAsync(stream, interest, region, ct);
        }
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, EnableNode = new() }, ct);
    }

    private async Task HandleFactoryBeltPickupAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        var op = req.MoveItemConveyorToBag!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.Belt != null && n.SceneName == interest.CurrentScene &&
            (ulong)n.NodeId * 100 + 1 == op.ComponentId);
        var old = node?.Belt;
        var changed = new List<ScdItemGrid>();
        var before = interest.ExportInventorySave();
        if (node == null || old == null || old.Cargo.Length == 0 || (!op.All && op.Index != 0) ||
            !interest.Inventory.TryCollectBeltItem(old.Cargo, _tables, changed))
        {
            await RejectFactoryOpAsync(stream, head, req, "No transferable belt item or bag capacity.", ct);
            return;
        }
        node.Belt = old.Copy();
        node.Belt.Cargo = "";
        node.Belt.RemainingFrames = 0;
        node.Belt.LastPopTms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        if (!SaveFactoryRequest(interest, req, head))
        {
            node.Belt = old;
            interest.Inventory.LoadFromSave(before, _tables);
            await RejectFactoryOpAsync(stream, head, req, "Belt pickup could not be saved.", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(bagGrids: changed), ct);
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, MoveItemConveyorToBag = new() }, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleFactoryCacheTransferAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        var move = req.MoveItemCacheToCache!;
        var (from, source) = FindMachineBuffer(interest, move.FromComponentId);
        var (to, target) = FindMachineBuffer(interest, move.ToComponentId);
        if (from?.Machine == null || to == null || move.FromComponentId == move.ToComponentId ||
            target is < 41 or > 44 || !from.Machine.Buffers.TryGetValue(source, out var original) ||
            !original.TryGetValue(move.ItemId, out int count))
        {
            await RejectFactoryOpAsync(stream, head, req, "Invalid cache transfer.", ct);
            return;
        }
        var oldFrom = from.Machine;
        var oldTo = to.Machine;
        var nextFrom = oldFrom.Copy();
        var nextTo = from == to ? nextFrom : oldTo?.Copy() ?? new();
        if (!nextTo.Buffers.TryGetValue(target, out var destination)) nextTo.Buffers[target] = destination = [];
        int amount = Math.Min(count, FactoryProduction.Room(destination, move.ItemId, _tables));
        if (amount <= 0)
        {
            await RejectFactoryOpAsync(stream, head, req, "No capacity in destination buffer.", ct);
            return;
        }
        if (amount == count) nextFrom.Buffers[source].Remove(move.ItemId);
        else nextFrom.Buffers[source][move.ItemId] -= amount;
        destination[move.ItemId] = destination.GetValueOrDefault(move.ItemId) + amount;
        from.Machine = nextFrom;
        to.Machine = nextTo;
        if (!SaveFactoryRequest(interest, req, head))
        {
            from.Machine = oldFrom;
            to.Machine = oldTo;
            await RejectFactoryOpAsync(stream, head, req, "Cache transfer could not be saved.", ct);
            return;
        }
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, MoveItemCacheToCache = new() }, ct);
    }

    private async Task HandleFactoryMachineTransferAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        uint component = req.MoveItemBagToCache?.ComponentId ?? req.MoveItemCacheToBag!.ComponentId;
        var (node, position) = FindMachineBuffer(interest, component);
        bool insert = req.MoveItemBagToCache != null;
        if (node == null || position is < 41 or > 54 || (insert && position >= 51))
        {
            await RejectFactoryOpAsync(stream, head, req, "Invalid machine buffer.", ct);
            return;
        }
        var before = interest.ExportInventorySave();
        var old = node.Machine;
        var next = old?.Copy() ?? new();
        if (!next.Buffers.TryGetValue(position, out var buffer)) next.Buffers[position] = buffer = [];
        var changed = new List<ScdItemGrid>();
        var removed = new List<int>();
        if (!interest.Inventory.TryTransferMachineBuffer(req, buffer, _tables, changed, removed))
        {
            await RejectFactoryOpAsync(stream, head, req, "Empty source or unavailable buffer space.", ct);
            return;
        }
        node.Machine = next;
        if (!SaveFactoryRequest(interest, req, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, _tables);
            await RejectFactoryOpAsync(stream, head, req, "Machine transfer could not be saved.", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed), ct);
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index, OpType = req.OpType, MoveItemBagToCache = insert ? new() : null,
            MoveItemCacheToBag = insert ? null : new()
        }, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }
}

public sealed partial class InventoryManager
{
    internal bool TryCollectBeltItem(string item, TableAssetsLoader tables, List<ScdItemGrid> changed) =>
        tables.Items.TryGetValue(item, out var definition) && definition.MaxBackpackStackCount > 0 &&
        AddToBagSlots(item, 1, definition.MaxBackpackStackCount, changed) == 0;

    internal bool TryTransferMachineBuffer(CsFactoryOp req, Dictionary<string, int> buffer, TableAssetsLoader tables,
        List<ScdItemGrid> changed, List<int> removed)
    {
        if (req.MoveItemBagToCache is { } input)
        {
            if (EquipInBag(input.GridIndex) != null || !_bagGrids.TryGetValue(input.GridIndex, out var slot)) return false;
            int amount = (int)Math.Min(slot.Count, FactoryProduction.Room(buffer, slot.Id, tables));
            if (amount <= 0 || !TryConsumeBagGrid(input.GridIndex, amount, out _, out _, changed, removed)) return false;
            buffer[slot.Id] = buffer.GetValueOrDefault(slot.Id) + amount;
            return true;
        }
        string id = req.MoveItemCacheToBag!.ItemId;
        if (!buffer.TryGetValue(id, out int count) || count <= 0 || !tables.Items.TryGetValue(id, out var definition) ||
            definition.MaxBackpackStackCount <= 0) return false;
        int left = (int)AddToBagSlots(id, count, definition.MaxBackpackStackCount, changed);
        if (left == count) return false;
        if (left == 0) buffer.Remove(id);
        else buffer[id] = left;
        return true;
    }
}
