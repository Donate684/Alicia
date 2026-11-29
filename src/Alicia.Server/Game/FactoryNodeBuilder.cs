using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryNodeBuilder
{
    public static ScdFactorySyncNode Build(SavedFactoryNode saved, TableAssetsLoader tables, bool inPower)
    {
        var definition = tables.GetFactoryNodeDefinition(saved.TemplateId);
        var building = definition.Building;
        var range = building.Range ?? throw new InvalidDataException($"Missing footprint for '{saved.TemplateId}'.");
        int x = saved.GridX + range.X, y = saved.GridY + range.Y;
        int width = saved.Direction % 2 == 0 ? range.Width : range.Height;
        int height = saved.Direction % 2 == 0 ? range.Height : range.Width;
        var node = new ScdFactorySyncNode
        {
            NodeId = saved.NodeId,
            NodeType = (int)definition.Kind,
            TemplateId = saved.TemplateId,
            Transform = new ScdFactorySyncTransform
            {
                Position = new(saved.GridX, saved.GridY), Direction = saved.Direction, SceneName = saved.SceneName,
                // FCMeshType.Rect is encoded by two opposite corners. Native
                // _FillBuildingInfo reads only points[0..1], and GridMath adds1
                // on each axis: both corner cells are inclusive.
                Mesh = new ScdFactorySyncMesh { Points = [new(x, y), new(x + width - 1, y + height - 1)] },
                WorldPosition = ToVector(saved.WorldPosition), WorldRotation = ToVector(saved.WorldRotation),
                BcPortIn = ToPort(building.InputPorts.FirstOrDefault()),
                BcPortOut = ToPort(building.OutputPorts.FirstOrDefault())
            }
        };
        if (saved.InteractiveObjectId != 0)
            node.InteractiveObject = new() { ObjectId = saved.InteractiveObjectId };
        if (!string.IsNullOrEmpty(saved.InstKey))
            node.DynamicProperty = new() { Values = new() { [2] = new() { StringValue = saved.InstKey } } };
        if (saved.LogicTargetId != 0)
        {
            node.DynamicProperty ??= new();
            node.DynamicProperty.Values[3] = new() { UintValue = saved.LogicTargetId };
        }
        switch (definition.Kind)
        {
            case FactoryNodeKind.DepositBox:
                var storage = tables.FactoryStoragers[saved.TemplateId];
                Add(81, 19, new ScdFactorySyncComponent { GridBox = new()
                { Items = Enumerable.Range(0, storage.Capacity).Select(i =>
                    saved.GridBoxItems is { } cells && i < cells.Count && cells[i].Count > 0
                        ? new ScdFactorySyncItem { Id = cells[i].ItemId, Count = cells[i].Count }
                        : new ScdFactorySyncItem()).ToList() } });
                Add(26, 21, new ScdFactorySyncComponent { CacheTransport = new()
                { TotalProgress = storage.TransferCd, InPower = inPower, PowerCost = building.PowerConsume } });
                break;
            case FactoryNodeKind.Hub:
                // The Alpha inventory root is carried by the region blackboard, not standalone components.
                // Preserve the baseline Hub wire shape; synthesizing Inventory/StablePower payloads here
                // does not describe the client's actual component layout.
                node.Transform.SceneName = tables.GetFactoryRegion(saved.SceneName) ?? saved.SceneName;
                break;
            case FactoryNodeKind.Collector:
                Add(16, 7, new ScdFactorySyncComponent { Collector = new() { InPower = inPower, PowerCost = building.PowerConsume } });
                break;
            case FactoryNodeKind.Producer:
                Add(17, 8, new ScdFactorySyncComponent { Producer = new() { InPower = inPower, PowerCost = building.PowerConsume } });
                break;
            case FactoryNodeKind.BurnPower:
                Add(21, 16, new ScdFactorySyncComponent { BurnPower = new() { InPower = inPower,
                    CurrentLeastProgress = saved.RemainingBurnProgress, CurrentBurnItemId = saved.CurrentBurnItemId,
                    PowerGenPerSec = FactoryPowerGraph.GetGeneration(saved, tables) } });
                break;
            case FactoryNodeKind.PowerPole:
                Add(22, 17, new ScdFactorySyncComponent { PowerPole = new() { InPower = inPower } });
                break;
            case FactoryNodeKind.PowerPort:
            case FactoryNodeKind.PowerTerminal:
                Add(22, 17, new ScdFactorySyncComponent { PowerPole = new() { InPower = inPower } });
                Add(27, 22, new ScdFactorySyncComponent { StablePower = new() { InPower = inPower } });
                break;
            default: throw new NotSupportedException($"Unsupported factory kind {definition.Kind}.");
        }
        return node;

        void Add(int position, int componentType, ScdFactorySyncComponent component)
        {
            component.ComponentId = checked(saved.NodeId * 100 + (uint)node.Components.Count + 1);
            component.ComponentType = componentType;
            node.ComponentPos.Add(position, component.ComponentId);
            node.Components.Add(component);
        }
    }

    private static Vector? ToVector(SavedVector3? value) => value == null ? null : new(value.X, value.Y, value.Z);
    private static ScdFactorySubPort? ToPort(FactoryBuildingPortDef? port) => port == null ? null :
        new() { Position = new(port.Point.X, port.Point.Y), Direction = port.Side };
}
