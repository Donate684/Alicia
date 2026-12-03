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

    public sealed record Port(SavedFactoryNode Node, int Buffer, long TravelFrames = 0, string DepotItem = "");
    public sealed record Route(SavedFactoryNode Node, Port? From, Port? To, long Frames);

    private static long TravelFrames(SavedFactoryNode node, TableAssetsLoader tables)
    {
        var points = node.Belt!.Points;
        long cells = 1;
        for (int i = 1; i < points.Count; i++)
            cells += Math.Abs((long)points[i].X - points[i - 1].X) + Math.Abs((long)points[i].Y - points[i - 1].Y);

        int speed = tables.FactoryBelts[node.TemplateId].BeltData.Speed;
        return (tables.FactoryConstants.GridCargoMinDistance * cells + speed - 1) / speed;
    }

    public static List<Route> Resolve(List<SavedFactoryNode> nodes, TableAssetsLoader tables)
    {
        var routes = new List<Route>();
        foreach (var node in nodes.Where(n => n.Belt != null).OrderBy(n => n.NodeId))
        {
            var belt = node.Belt!;
            routes.Add(new(node, FindPort(belt.Points[0], (IncomingTravelDirection(belt) + 2) % 4, false),
                FindPort(belt.Points[^1], belt.DirectionOut, true), TravelFrames(node, tables)));

            Port? FindPort(FactoryCell end, int direction, bool input)
            {
                var (dx, dy) = direction switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
                Port? match = null;
                foreach (var machine in nodes.Where(n => n.SceneName == node.SceneName && (tables.FactoryMachines.ContainsKey(n.TemplateId) || (!input && tables.FactoryMiners.ContainsKey(n.TemplateId)))))
                {
                    var building = tables.FactoryBuildings[machine.TemplateId];
                    var buffers = tables.FactoryMachines.TryGetValue(machine.TemplateId, out var def) ? def.Buffers() :
                        new[] { (Position: 51, Binding: new FactoryBufferBinding { BindingPortIndices = Enumerable.Range(0, building.OutputPorts.Count).ToList() }) };
                    var ports = input ? building.InputPorts : building.OutputPorts;
                    foreach (var (pos, binding) in buffers.Where(b => (b.Position < 51) == input))
                    foreach (int index in binding.BindingPortIndices)
                    {
                        if (index < 0 || index >= ports.Count) continue;
                        var port = ports[index];
                        int facing = (machine.Direction + port.Side + (input ? 0 : 2)) % 4;
                        if (facing != direction) continue;
                        var r = building.Range!;
                        var (px, py) = FactoryGeometry.Rotate((long)r.X + port.Point.X, (long)r.Y + port.Point.Y, machine.Direction);
                        if (machine.GridX + px != (long)end.X + dx ||
                            machine.GridY + py != (long)end.Y + dy) continue;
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
                            var port = building.OutputPorts[index];
                            if ((hub.Direction + port.Side + 2) % 4 != direction) continue;
                            var range = building.Range!;
                            var (x, y) = FactoryGeometry.Rotate((long)range.X + port.Point.X,
                                (long)range.Y + port.Point.Y, hub.Direction);
                            if (hub.GridX + x != (long)end.X + dx || hub.GridY + y != (long)end.Y + dy) continue;
                            if (match != null) return null;
                            match = new(hub, index, DepotItem: item);
                        }
                    }
                    return match;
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
            }
        }
        return routes;
    }

    // Alpha encodes both ends in the direction of travel. Older paid Alicia
    // layouts were simulated with an entrance pointing back to the source.
    private static int IncomingTravelDirection(SavedFactoryBelt belt) =>
        belt.PaidUnits > 0 ? (belt.DirectionIn + 2) % 4 : belt.DirectionIn;

    // At most one item per run. A blocked delivery retains ownership on the belt.
    public static bool Step(Route route, TableAssetsLoader tables, long tms, HashSet<SavedFactoryNode> changed,
        IReadOnlySet<uint>? vacantAtStart = null, Dictionary<string, long>? depot = null,
        Dictionary<string, long>? previousDepotCounts = null)
    {
        var belt = route.Node.Belt!;
        if (belt.Cargo.Length > 0)
        {
            if (belt.LoadedTms == tms) return false;
            if (belt.RemainingFrames > 0)
            {
                belt.RemainingFrames--;
                changed.Add(route.Node);
                if (belt.RemainingFrames > 0) return true;
            }
            if (route.To == null) return false;
            if (route.To.Node.Belt is { } destinationBelt)
            {
                if (destinationBelt.Cargo.Length != 0 || vacantAtStart?.Contains(route.To.Node.NodeId) != true) return false;
                destinationBelt.Cargo = belt.Cargo;
                destinationBelt.RemainingFrames = route.To.TravelFrames;
                destinationBelt.LoadedTms = tms;
            }
            else
            {
                var sink = route.To.Node.Machine ??= new();
                var target = sink.Buffers.GetValueOrDefault(route.To.Buffer) ?? [];
                if (FactoryProduction.Room(target, belt.Cargo, tables) <= 0) return false;
                target[belt.Cargo] = target.GetValueOrDefault(belt.Cargo) + 1;
                sink.Buffers[route.To.Buffer] = target;
            }
            belt.Cargo = "";
            belt.LastPopTms = tms;
            changed.Add(route.To.Node);
        }
        else
        {
            if (route.From is not { } from || route.To == null) return false;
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
            belt.Cargo = item;
            belt.LoadedTms = tms;
            belt.RemainingFrames = route.Frames;
        }
        changed.Add(route.Node);
        return true;
    }
}
