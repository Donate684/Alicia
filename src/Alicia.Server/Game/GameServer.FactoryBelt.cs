using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryBeltAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        var inventory = interest.Inventory;
        SavedFactoryNode node;
        var before = inventory.ExportSave();
        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        var removed = new List<int>();
        var response = new ScFactoryOpRet { Index = req.Index, OpType = req.OpType };
        var delta = new ScFactoryModifyRegionNodes { Name = ToFactoryWireRegion(region),
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() };
        if (req.PlaceBoxConveyor is { } place)
        {
            var points = place.Points.Select(p => new FactoryCell(p.X, p.Y)).ToList();
            if ((place.SceneName.Length != 0 && place.SceneName != interest.CurrentScene) ||
                !_tables.FactoryBelts.TryGetValue(place.TemplateId, out var definition) ||
                place.DirectionIn is < 0 or > 3 || place.DirectionOut is < 0 or > 3 || points.Count == 0 ||
                inventory.NextFactoryNodeId > (uint.MaxValue - 9) / 100)
            {
                await RejectFactoryOpAsync(stream, head, req, "Invalid conveyor path or template.", ct);
                return;
            }
            var tile = _tables.GetFactoryNodeDefinition(place.TemplateId).Building.Range!;
            var seen = new HashSet<FactoryCell>();
            bool Fits(FactoryCell p) => FactoryFootprintFits(interest, region, tile, new(p.X, p.Y), 0, null);
            if (!points.All(Fits) || !FactoryConveyor.IsOrthogonal(points) ||
                !FactoryConveyor.Cells(points).All(p => seen.Add(p) && Fits(p)) ||
                !inventory.ValidateAcrossBagAndDepots([(definition.BeltData.ItemId, (uint)seen.Count)]))
            {
                await RejectFactoryOpAsync(stream, head, req, "Invalid, occupied or unaffordable conveyor path.", ct);
                return;
            }
            inventory.ConsumeAcrossBagAndDepots([(definition.BeltData.ItemId, (uint)seen.Count)], stackables, bag, removed);
            node = new() { NodeId = inventory.AllocateFactoryNodeId(), SceneName = interest.CurrentScene,
                TemplateId = place.TemplateId, NodeType = (int)FactoryNodeKind.BoxConveyor,
                GridX = points[0].X, GridY = points[0].Y, Belt = new() { Points = points,
                    DirectionIn = place.DirectionIn, DirectionOut = place.DirectionOut, PaidUnits = seen.Count } };
            inventory.FactoryNodes.Add(node);
            delta.Nodes.Add(FactoryNodeBuilder.Build(node, _tables, false));
            response.PlaceBoxConveyor = new() { NodeId = [node.NodeId] };
        }
        else
        {
            var cut = req.DismantleBoxConveyor!;
            var found = inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == cut.NodeId && n.SceneName == interest.CurrentScene);
            if (found?.Belt is not { } belt || belt.Cargo.Length > 0 || belt.PaidUnits <= 0 ||
                (cut.SceneName.Length != 0 && cut.SceneName != interest.CurrentScene) ||
                cut.From == null || cut.To == null ||
                !(Matches(cut.From, belt.Points[0]) && Matches(cut.To, belt.Points[^1]) ||
                  Matches(cut.To, belt.Points[0]) && Matches(cut.From, belt.Points[^1])))
            {
                await RejectFactoryOpAsync(stream, head, req, "Select the complete empty conveyor.", ct);
                return;
            }
            node = found;
            inventory.FactoryNodes.Remove(node);
            inventory.GrantToBagOrDepot(_tables.FactoryBelts[node.TemplateId].BeltData.ItemId, belt.PaidUnits,
                _tables, stackables, added, bag);
            delta.RemoveNodes.Add(node.NodeId);
            response.DismantleBoxConveyor = new();
        }
        if (!await CommitFactoryOperationAsync(stream, head, req, interest, before, ct, nodeId: node.NodeId)) return;
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: stackables, addedInsts: added, bagGrids: bag, delBagGrids: removed), ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId), delta, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, response, ct);

        static bool Matches(ScdFactoryVector2Int point, FactoryCell cell) => point.X == cell.X && point.Y == cell.Y;
    }
}
