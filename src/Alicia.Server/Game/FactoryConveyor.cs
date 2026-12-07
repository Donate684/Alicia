using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryConveyor
{
    public static bool IsOrthogonal(List<FactoryCell> points) =>
        points.Zip(points.Skip(1)).All(pair => (pair.First.X == pair.Second.X) != (pair.First.Y == pair.Second.Y));

    public static IEnumerable<FactoryCell> Cells(List<FactoryCell> points)
    {
        var cell = points[0];
        yield return cell;
        foreach (var end in points.Skip(1))
        {
            int dx = end.X.CompareTo(cell.X), dy = end.Y.CompareTo(cell.Y);
            while (cell != end)
            {
                cell = new(cell.X + dx, cell.Y + dy);
                yield return cell;
            }
        }
    }

    public sealed record Port(SavedFactoryNode Node, int Buffer, long TravelFrames = 0, string DepotItem = "", bool ToDepot = false);
    public sealed record Route(SavedFactoryNode Node, Port? From, Port? To, long Frames,
        IReadOnlyList<Port>? Targets = null, SavedFactoryNode? Router = null)
    {
        internal IReadOnlyList<Port> EffectiveTargets => Targets ?? (To == null ? [] : [To]);
    }

    internal static IReadOnlyDictionary<(string Source, string Destination), int> CountBuildingConnections(
        List<SavedFactoryNode> nodes, TableAssetsLoader tables, IReadOnlyDictionary<string, uint> repairedBuildings)
    {
        var routes = Resolve(nodes, tables, repairedBuildings).ToDictionary(route => route.Node.NodeId);
        var pairs = new HashSet<(SavedFactoryNode Source, SavedFactoryNode Destination)>();
        foreach (var route in routes.Values)
        {
            if (route.From is not { Node: var source }) continue;
            var stack = new Stack<Port>(route.EffectiveTargets);
            var visited = new HashSet<uint> { route.Node.NodeId };
            while (stack.Count > 0)
            {
                var destination = stack.Pop().Node;
                if (destination.Belt != null)
                {
                    if (visited.Add(destination.NodeId) && routes.TryGetValue(destination.NodeId, out var nextRoute))
                        foreach (var nextTarget in nextRoute.EffectiveTargets)
                            stack.Push(nextTarget);
                }
                else if (source != destination)
                    pairs.Add((source, destination));
            }
        }

        return pairs.GroupBy(pair => (pair.Source.TemplateId, pair.Destination.TemplateId))
            .ToDictionary(group => group.Key, group => group.Count());
    }

    internal static long TravelFrames(SavedFactoryNode node, TableAssetsLoader tables)
    {
        var points = node.Belt!.Points;
        long cells = 1;
        for (int i = 1; i < points.Count; i++)
            cells += Math.Abs((long)points[i].X - points[i - 1].X) + Math.Abs((long)points[i].Y - points[i - 1].Y);

        int speed = tables.FactoryBelts[node.TemplateId].BeltData.Speed;
        return (tables.FactoryConstants.GridCargoMinDistance * cells + speed - 1) / speed;
    }

    public static List<Route> Resolve(List<SavedFactoryNode> nodes, TableAssetsLoader tables,
        IReadOnlyDictionary<string, uint>? repairedBuildings = null)
    {
        var routes = new List<Route>();
        foreach (var node in nodes.Where(n => n.Belt != null).OrderBy(n => n.NodeId))
        {
            var belt = node.Belt!;
            var sources = FindPorts(belt.Points[0], (IncomingTravelDirection(belt) + 2) % 4, false, new(), out _);
            var targets = FindPorts(belt.Points[^1], belt.DirectionOut, true, new(), out var router);
            routes.Add(new(node, sources.FirstOrDefault(), targets.FirstOrDefault(),
                TravelFrames(node, tables), targets.Count > 1 ? targets : null, router));

            List<Port> FindPorts(FactoryCell end, int direction, bool input, HashSet<(uint NodeId, int Dir)> visited,
                out SavedFactoryNode? matchedRouter)
            {
                matchedRouter = null;
                var (dx, dy) = direction switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
                long tx = (long)end.X + dx, ty = (long)end.Y + dy;

                foreach (var unit in nodes.Where(n => n.SceneName == node.SceneName && n.GridX == tx && n.GridY == ty))
                {
                    if (!tables.FactoryNodeDefinitions.TryGetValue(unit.TemplateId, out var unitDef)) continue;
                    if (unitDef.Kind == FactoryNodeKind.BoxBridge)
                    {
                        if (!visited.Add((unit.NodeId, direction))) return [];
                        return FindPorts(new(unit.GridX, unit.GridY), direction, input, visited, out matchedRouter);
                    }
                    if (unitDef.Kind == FactoryNodeKind.BoxRouterM1)
                    {
                        if (!visited.Add((unit.NodeId, direction))) return [];
                        if (input)
                        {
                            if (!unitDef.Building.InputPorts.Any(p => (unit.Direction + p.Side) % 4 == direction))
                                return [];
                            var results = new List<Port>();
                            foreach (var outPort in unitDef.Building.OutputPorts)
                            {
                                int outDir = (unit.Direction + outPort.Side) % 4;
                                results.AddRange(FindPorts(new(unit.GridX, unit.GridY), outDir, true, visited, out _));
                            }
                            if (unitDef.Building.OutputPorts.Count > 1) matchedRouter = unit;
                            return results;
                        }
                        else
                        {
                            int travelDir = (direction + 2) % 4;
                            if (!unitDef.Building.OutputPorts.Any(p => (unit.Direction + p.Side) % 4 == travelDir))
                                return [];
                            var results = new List<Port>();
                            foreach (var inPort in unitDef.Building.InputPorts)
                            {
                                int backDir = (unit.Direction + inPort.Side + 2) % 4;
                                results.AddRange(FindPorts(new(unit.GridX, unit.GridY), backDir, false, visited, out _));
                            }
                            return results;
                        }
                    }
                }

                Port? single = FindDirectPort(end, direction, input, dx, dy);
                return single == null ? [] : [single];
            }

            Port? FindDirectPort(FactoryCell end, int direction, bool input, int dx, int dy)
            {
                Port? match = null;
                foreach (var machine in nodes.Where(n => n.SceneName == node.SceneName &&
                    (tables.FactoryMachines.ContainsKey(n.TemplateId) || (input
                        ? tables.FactoryPowerStations.ContainsKey(n.TemplateId) : tables.FactoryMiners.ContainsKey(n.TemplateId)))))
                {
                    if (!input && FactoryMiningTransport.IsEnabled(machine, tables)) continue;
                    var building = tables.FactoryBuildings[machine.TemplateId];
                    var buffers = tables.FactoryMachines.TryGetValue(machine.TemplateId, out var def) ? def.Buffers() :
                        new[] { (Position: input ? FactoryBurnPower.FuelBuffer : 51,
                            Binding: new FactoryBufferBinding { BindingPortIndices = Enumerable.Range(0,
                                (input ? building.InputPorts : building.OutputPorts).Count).ToList() }) };
                    var ports = input ? building.InputPorts : building.OutputPorts;
                    foreach (var (pos, binding) in buffers.Where(b => (b.Position < 51) == input))
                    foreach (int index in binding.BindingPortIndices)
                    {
                        if (index < 0 || index >= ports.Count) continue;
                        if (!Connects(machine, building, ports[index])) continue;
                        if (match != null) return null;
                        match = new(machine, pos);
                    }
                }
                if (!input)
                {
                    foreach (var hub in nodes.Where(n => n.SceneName == node.SceneName && !n.Disabled && n.HubOutputItems != null))
                    {
                        var building = tables.FactoryBuildings[hub.TemplateId];
                        foreach (var (index, item) in hub.HubOutputItems!)
                        {
                            if (index < 0 || index >= building.OutputPorts.Count) continue;
                            if (!Connects(hub, building, building.OutputPorts[index])) continue;
                            if (match != null) return null;
                            match = new(hub, index, DepotItem: item);
                        }
                    }
                    return match;
                }
                foreach (var hub in nodes.Where(n => n.SceneName == node.SceneName && !n.Disabled &&
                    ((n.RepairId.Length > 0 && repairedBuildings?.GetValueOrDefault(n.RepairId) == n.NodeId &&
                      tables.FactoryHubs.ContainsKey(n.TemplateId)) ||
                     tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.BusLoader)))
                {
                    var building = tables.FactoryBuildings[hub.TemplateId];
                    if (!building.InputPorts.Any(port => Connects(hub, building, port))) continue;
                    if (match != null) return null;
                    match = new(hub, 0, ToDepot: true);
                }
                foreach (var adjacent in nodes.Where(n => n != node && n.SceneName == node.SceneName && n.Belt != null))
                {
                    var next = adjacent.Belt!;
                    var entrance = next.Points[0];
                    if (direction != IncomingTravelDirection(next) ||
                        (long)end.X + dx != entrance.X || (long)end.Y + dy != entrance.Y) continue;
                    if (match != null) return null;
                    match = new(adjacent, 19, TravelFrames(adjacent, tables));
                }
                return match;

                bool Connects(SavedFactoryNode buildingNode, FactoryBuildingDef building, FactoryBuildingPortDef port)
                {
                    if ((buildingNode.Direction + port.Side + (input ? 0 : 2)) % 4 != direction) return false;
                    var range = building.Range!;
                    var (x, y) = FactoryGeometry.Rotate((long)range.X + port.Point.X,
                        (long)range.Y + port.Point.Y, buildingNode.Direction);
                    return buildingNode.GridX + x == (long)end.X + dx && buildingNode.GridY + y == (long)end.Y + dy;
                }
            }
        }
        return routes;
    }

    // Alpha encodes both ends in the direction of travel. Older paid Alicia
    // layouts were simulated with an entrance pointing back to the source.
    private static int IncomingTravelDirection(SavedFactoryBelt belt) =>
        belt.PaidUnits > 0 ? (belt.DirectionIn + 2) % 4 : belt.DirectionIn;

    internal static long CargoSpacing(SavedFactoryNode node, TableAssetsLoader tables)
    {
        int speed = tables.FactoryBelts[node.TemplateId].BeltData.Speed;
        return Math.Max(1, (tables.FactoryConstants.GridCargoMinDistance + speed - 1) / speed);
    }

    internal static bool CanLoad(SavedFactoryBelt belt, long travelFrames, long spacing, long tms)
    {
        if (belt.CargoCount == 0) return true;
        var last = belt.CargoAt(belt.CargoCount - 1);
        return last.LoadedTms != tms && last.RemainingFrames <= travelFrames - spacing;
    }

    private static bool AdvanceCargo(SavedFactoryBelt belt, long spacing, long tms)
    {
        bool moved = belt.Cargo.Length > 0 && belt.LoadedTms != tms && belt.RemainingFrames > 0;
        if (moved) belt.RemainingFrames--;
        if (belt.FollowingCargo is not { } following) return moved;

        long leader = belt.RemainingFrames;
        for (int i = 0; i < following.Count; i++)
        {
            var item = following[i];
            if (item.LoadedTms != tms && item.RemainingFrames > leader + spacing)
            {
                item = item with { RemainingFrames = item.RemainingFrames - 1 };
                following[i] = item;
                moved = true;
            }
            leader = item.RemainingFrames;
        }
        return moved;
    }

    internal static bool VisibleCargoChanged(SavedFactoryBelt before, SavedFactoryBelt after)
    {
        if (before.CargoCount != after.CargoCount || before.LastPopTms != after.LastPopTms) return true;
        for (int index = 0; index < before.CargoCount; index++)
        {
            var old = before.CargoAt(index);
            var current = after.CargoAt(index);
            if (old.Id != current.Id || old.LoadedTms != current.LoadedTms) return true;
        }
        return false;
    }

    // Deliver and load independently. A blocked exit leaves room to load until the queue reaches the entrance.
    public static bool Step(Route route, TableAssetsLoader tables, long tms, HashSet<SavedFactoryNode> changed,
        IReadOnlySet<uint>? vacantAtStart = null, Dictionary<string, long>? depot = null,
        Dictionary<string, long?>? previousDepotCounts = null)
    {
        var belt = route.Node.Belt!;
        long spacing = CargoSpacing(route.Node, tables);
        bool moved = AdvanceCargo(belt, spacing, tms);
        bool delivered = belt.Cargo.Length > 0 && belt.LoadedTms != tms && belt.RemainingFrames == 0 && Deliver();
        bool loaded = route.To != null && route.From is { } from && CanLoad(belt, route.Frames, spacing, tms) && Load(from);
        if (moved || delivered || loaded) changed.Add(route.Node);
        return moved || delivered || loaded;

        bool Deliver()
        {
            var targets = route.EffectiveTargets;
            if (targets.Count == 0) return false;
            int start = route.Router != null ? route.Router.RouterCursor % targets.Count : 0;
            for (int offset = 0; offset < targets.Count; offset++)
            {
                int idx = (start + offset) % targets.Count;
                if (!TryDeliverTo(targets[idx])) continue;
                if (route.Router != null) route.Router.RouterCursor = (idx + 1) % targets.Count;
                belt.RemoveCargoAt(0);
                belt.LastPopTms = tms;
                return true;
            }
            return false;
        }

        bool TryDeliverTo(Port targetPort)
        {
            if (targetPort.ToDepot)
            {
                string cargo = belt.Cargo;
                if (depot == null || previousDepotCounts == null ||
                    !tables.FactoryItemStorage.ContainsKey(cargo)) return false;
                bool present = depot.TryGetValue(cargo, out long count);
                if (InventoryManager.FactoryDepotRoom(tables, cargo, count) == 0) return false;
                previousDepotCounts.TryAdd(cargo, present ? count : null);
                depot[cargo] = count + 1;
                if (tables.GetFactoryNodeDefinition(targetPort.Node.TemplateId).Kind == FactoryNodeKind.BusLoader)
                {
                    (targetPort.Node.Machine ??= new()).LastFormulaId = cargo;
                    changed.Add(targetPort.Node);
                }
            }
            else if (targetPort.Node.Belt is { } destinationBelt)
            {
                if (vacantAtStart?.Contains(targetPort.Node.NodeId) != true ||
                    !CanLoad(destinationBelt, targetPort.TravelFrames, CargoSpacing(targetPort.Node, tables), tms)) return false;
                destinationBelt.LoadCargo(new(belt.Cargo, targetPort.TravelFrames, tms));
                changed.Add(targetPort.Node);
            }
            else
            {
                if (tables.FactoryPowerStations.ContainsKey(targetPort.Node.TemplateId) && !FactoryBurnPower.IsFuel(belt.Cargo, tables))
                    return false;
                var sink = targetPort.Node.Machine ??= new();
                var target = sink.Buffers.GetValueOrDefault(targetPort.Buffer) ?? [];
                if (FactoryProduction.Room(target, belt.Cargo, tables) <= 0) return false;
                target[belt.Cargo] = target.GetValueOrDefault(belt.Cargo) + 1;
                sink.Buffers[targetPort.Buffer] = target;
                changed.Add(targetPort.Node);
            }
            return true;
        }

        bool Load(Port from)
        {
            string item = from.DepotItem;
            if (item.Length > 0)
            {
                if (depot == null || previousDepotCounts == null || depot.GetValueOrDefault(item) is not > 0) return false;
                long count = depot[item];
                previousDepotCounts.TryAdd(item, count);
                if (count == 1) depot.Remove(item); else depot[item] = count - 1;
            }
            else
            {
                if (from.Node.Machine?.Buffers.GetValueOrDefault(from.Buffer) is not { Count: > 0 } source) return false;
                item = source.Where(pair => pair.Value > 0).Select(pair => pair.Key)
                    .Min(StringComparer.Ordinal) ?? string.Empty;
                if (item.Length == 0) return false;
                if (--source[item] == 0) source.Remove(item);
                changed.Add(from.Node);
            }
            belt.LoadCargo(new(item, route.Frames, tms));
            return true;
        }
    }
}
