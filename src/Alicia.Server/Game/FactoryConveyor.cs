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

    public sealed record Port(SavedFactoryNode Node, int Buffer, long TravelFrames = 0);
    public sealed record Route(SavedFactoryNode Node, Port? From, Port? To, long Frames);

    public static List<Route> Resolve(List<SavedFactoryNode> nodes, TableAssetsLoader tables)
    {
        var routes = new List<Route>();
        foreach (var node in nodes.Where(n => n.Belt != null).OrderBy(n => n.NodeId))
        {
            var belt = node.Belt!;
            int speed = tables.FactoryBelts[node.TemplateId].BeltData.Speed;
            long travel = (tables.FactoryConstants.GridCargoMinDistance * belt.PaidUnits + speed - 1) / speed;
            routes.Add(new(node, FindPort(belt.Points[0], belt.DirectionIn, false),
                FindPort(belt.Points[^1], belt.DirectionOut, true), travel));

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
                        int x = port.Point.X, y = port.Point.Y;
                        var r = building.Range!;
                        var (px, py) = machine.Direction switch
                        {
                            1 => (y, r.Width - 1 - x), 2 => (r.Width - 1 - x, r.Height - 1 - y),
                            3 => (r.Height - 1 - y, x), _ => (x, y)
                        };
                        if ((long)machine.GridX + r.X + px != (long)end.X + dx ||
                            (long)machine.GridY + r.Y + py != (long)end.Y + dy) continue;
                        if (match != null) return null;
                        match = new(machine, pos);
                    }
                }
                if (!input) return match;
                foreach (var adjacent in nodes.Where(n => n != node && n.SceneName == node.SceneName && n.Belt != null))
                {
                    var next = adjacent.Belt!;
                    var entrance = next.Points[0];
                    if ((direction + 2) % 4 != next.DirectionIn ||
                        (long)end.X + dx != entrance.X || (long)end.Y + dy != entrance.Y) continue;
                    if (match != null) return null;
                    int nextSpeed = tables.FactoryBelts[adjacent.TemplateId].BeltData.Speed;
                    long frames = (tables.FactoryConstants.GridCargoMinDistance * next.PaidUnits + nextSpeed - 1) / nextSpeed;
                    match = new(adjacent, 19, frames);
                }
                return match;
            }
        }
        return routes;
    }

    // At most one item per run. A blocked delivery retains ownership on the belt.
    public static bool Step(Route route, TableAssetsLoader tables, long tms, HashSet<SavedFactoryNode> changed,
        IReadOnlySet<uint>? vacantAtStart = null)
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
            if (route.From?.Node.Machine?.Buffers.GetValueOrDefault(route.From.Buffer) is not { Count: > 0 } source ||
                route.To == null) return false;
            string? item = null;
            foreach (var (key, count) in source)
            {
                if (count > 0 && (item == null || StringComparer.Ordinal.Compare(key, item) < 0))
                    item = key;
            }
            if (item == null) return false;
            if (--source[item] == 0) source.Remove(item);
            belt.Cargo = item;
            belt.LoadedTms = tms;
            belt.RemainingFrames = route.Frames;
            changed.Add(route.From.Node);
        }
        changed.Add(route.Node);
        return true;
    }
}
