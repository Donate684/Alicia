using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryNodeBuilder
{
    internal const int FirstHubSelectorPosition = 61;
    internal static ScdFactoryRecyclerMachine BuildRecycler(SavedFactoryNode node, string region) => new()
    {
        Region = region, NodeId = node.NodeId, MachineId = node.TemplateId, BuildingLevel = 1,
        UpdateTs = node.Recycler?.UpdatedAt ?? 0,
        PauseTs = node.Recycler is { Running: false } idle ? idle.UpdatedAt : 0,
        CurrentProgress = node.Recycler?.Progress ?? 0,
        CurrentSpeed = node.Recycler is { Running: true } running ? FactoryRecyclerHandler.Speed(running) : 0,
        RemainderValue = node.Recycler?.Remainder ?? 0,
        Materials = node.Recycler?.Materials.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => new ScdItemGrid { Id = p.Key, Count = p.Value })
            .Concat(node.Recycler.Equipment.Values.OrderBy(e => e.InstId).Select(InventoryManager.ToGrid)).ToList() ?? [],
        Products = node.Recycler?.Products.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => new RecyclerItemBundle { Id = p.Key, Count = p.Value }).ToList() ?? []
    };

    public static ScdFactorySyncNode Build(SavedFactoryNode saved, TableAssetsLoader tables, bool inPower, long? powerCost = null)
    {
        var definition = tables.GetFactoryNodeDefinition(saved.TemplateId);
        var building = definition.Building;
        var range = building.Range ?? throw new InvalidDataException($"Missing footprint for '{saved.TemplateId}'.");
        var footprint = FactoryGeometry.Footprint(saved.GridX, saved.GridY, saved.Direction, range);
        var node = new ScdFactorySyncNode
        {
            IsDeactive = saved.Disabled,
            NodeId = saved.NodeId,
            NodeType = (int)definition.Kind,
            TemplateId = saved.TemplateId,
            Transform = new ScdFactorySyncTransform
            {
                Position = new(saved.GridX, saved.GridY), Direction = saved.Direction, SceneName = saved.SceneName,
                // FCMeshType.Rect is encoded by two opposite corners. Native
                // _FillBuildingInfo reads only points[0..1], and GridMath adds1
                // on each axis: both corner cells are inclusive.
                Mesh = new ScdFactorySyncMesh { Points = [
                    new((int)footprint.Left, (int)footprint.Bottom), new((int)(footprint.Right - 1), (int)(footprint.Top - 1))
                ] },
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
            case FactoryNodeKind.Special:
                Add(10, 25, new()); // SpecialDesc has no protobuf component payload.
                break;
            case FactoryNodeKind.BoxConveyor:
                var belt = saved.Belt ?? throw new InvalidDataException("Missing conveyor path.");
                node.Transform.Mesh = new() { MeshType = 1, Points = belt.Points.Select(p => new ScdFactoryVector2Int(p.X, p.Y)).ToList() };
                node.Transform.BcPortIn = new() { Position = node.Transform.Mesh.Points[0], Direction = belt.DirectionIn };
                node.Transform.BcPortOut = new() { Position = node.Transform.Mesh.Points[^1], Direction = belt.DirectionOut };
                Add(19, 10, new() { BoxConveyor = new() { LastPopTms = belt.LastPopTms,
                    Items = Enumerable.Range(0, belt.CargoCount).Select(belt.CargoAt)
                        .Select(item => new ScdFactorySyncItem { Id = item.Id, Count = 1, Tms = item.LoadedTms }).ToList() } });
                break;
            case FactoryNodeKind.BoxRouterM1:
                Add(20, 11, new() { BoxRouterM1 = new() { HoldItem = new() } });
                break;
            case FactoryNodeKind.BoxBridge:
                Add(71, 24, new() { BoxBridge = new() { HoldItem = new() } });
                break;
            case FactoryNodeKind.DepositBox:
                var storage = tables.FactoryStoragers[saved.TemplateId];
                Add(81, 19, new ScdFactorySyncComponent { GridBox = new()
                { Items = Enumerable.Range(0, storage.Capacity).Select(i =>
                    saved.GridBoxItems is { } cells && i < cells.Count && cells[i].Count > 0
                        ? new ScdFactorySyncItem { Id = cells[i].ItemId, Count = cells[i].Count }
                        : new ScdFactorySyncItem()).ToList() } });
                Add(26, 21, new() { CacheTransport = FactoryStashTransport.Component(saved, storage, inPower, building.PowerConsume) });
                break;
            case FactoryNodeKind.BusLoader:
                Add(32, 14, new() { BusLoader = new()
                {
                    LastPutinItemId = saved.Machine?.LastFormulaId ?? string.Empty,
                    Ports = [new() { Index = 0 }]
                } });
                break;
            case FactoryNodeKind.BusUnloader:
                Add(15, 6, new() { Selector = new()
                {
                    SelectedItemId = saved.HubOutputItems?.GetValueOrDefault(0) ?? string.Empty,
                    Ports = [new() { Index = 0 }]
                } });
                break;
            case FactoryNodeKind.Hub:
                if (saved.RepairId.Length > 0)
                {
                    // Physical Hub is distinct from the compatibility inventory
                    // sentinel. FCComponentPos/Type and payload tags are original.
                    Add(30, 15, new());
                    Add(32, 14, new() { BusLoader = new() });
                    Add(22, 17, new() { PowerPole = new() { InPower = inPower } });
                    Add(23, 18, new() { PowerSave = new() { InPower = inPower } });
                    Add(27, 22, new() { StablePower = new() { InPower = inPower,
                        PowerGenPerSec = tables.FactoryHubs[saved.TemplateId].PowerGenerate } });
                    Add(15, 6, new() { Selector = new() });
                    Add(11, 4, new() { Inventory = new() });
                    for (int port = 0; port < building.OutputPorts.Count; port++)
                        Add(FirstHubSelectorPosition + port, 6, new() { Selector = new()
                        {
                            SelectedItemId = saved.HubOutputItems?.GetValueOrDefault(port) ?? string.Empty,
                            Ports = [new() { Index = port }]
                        } });
                    break;
                }
                // The Alpha inventory root is carried by the region blackboard, not standalone components.
                // Preserve the baseline Hub wire shape; synthesizing Inventory/StablePower payloads here
                // does not describe the client's actual component layout.
                node.Transform.SceneName = tables.GetFactoryRegion(saved.SceneName) ?? saved.SceneName;
                break;
            case FactoryNodeKind.Collector:
                // Native BuildingUIInfo_Collector.OnUpdateBuilding234C460 always requests cache51
                // and CacheTransport26; FacMinerCtrl dereferences transport even on non-drone rigs.
                Add(16, 7, new ScdFactorySyncComponent { Collector = new() {
                    InPower = inPower || !FactoryMining.RequiresPower(saved.TemplateId, tables), PowerCost = powerCost ?? building.PowerConsume,
                    CurrentProgress = FactoryMining.WireProgress(saved.Machine?.Progress ?? 0, tables), InBlock = FactoryMining.Blocked(saved, tables),
                    ItemsRound = FactoryMining.ResolveItem(saved, tables) is { Length: > 0 } ore
                        ? [new() { Id = ore, Count = 1 }] : [] } });
                Add(51, 5, new() { Cache = new() { Items = saved.Machine?.Buffers.GetValueOrDefault(51)?.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new ScdFactorySyncItem
                        { Id = p.Key, Count = p.Value }).ToList() ?? [],
                    Ports = building.OutputPorts.Select((_, i) => new ScdFactorySyncComponentSubPort { Index = i }).ToList() } });
                Add(26, 21, new() { CacheTransport = FactoryMiningTransport.BuildComponent(saved, tables, inPower) });
                break;
            case FactoryNodeKind.Producer:
                var status = FactoryProduction.Describe(saved.Machine, saved.TemplateId, tables);
                Add(17, 8, new ScdFactorySyncComponent { Producer = new() { InPower = inPower, PowerCost = powerCost ?? building.PowerConsume,
                    FormulaId = status.Formula, InBlock = status.Blocked, CurrentProgress = status.Progress,
                    LastFormulaId = status.Formula.Length > 0 ? status.Formula : saved.Machine?.LastFormulaId ?? "" } });
                foreach (var (position, binding) in tables.FactoryMachines[saved.TemplateId].Buffers())
                {
                    var items = saved.Machine?.Buffers.GetValueOrDefault(position);
                    Add(position, 5, new() { Cache = new()
                    {
                        Items = items?.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p =>
                            new ScdFactorySyncItem { Id = p.Key, Count = p.Value }).ToList() ?? [],
                        Ports = binding.BindingPortIndices.Select(i => new ScdFactorySyncComponentSubPort { Index = i }).ToList()
                    } });
                }
                break;
            case FactoryNodeKind.BurnPower:
                Add(FactoryBurnPower.BurnerComponent, 16, new() { BurnPower = FactoryBurnPower.Component(saved, tables, inPower) });
                Add(FactoryBurnPower.FuelBuffer, 5, new() { Cache = new()
                {
                    Items = saved.Machine?.Buffers.GetValueOrDefault(FactoryBurnPower.FuelBuffer)?.OrderBy(p => p.Key, StringComparer.Ordinal)
                        .Select(p => new ScdFactorySyncItem { Id = p.Key, Count = p.Value }).ToList() ?? [],
                    Ports = Enumerable.Range(0, building.InputPorts.Count)
                        .Select(index => new ScdFactorySyncComponentSubPort { Index = index }).ToList()
                } });
                break;
            case FactoryNodeKind.PowerGate:
            case FactoryNodeKind.PowerPole:
                // The native wire builder reads PowerPole position 22 on non-Hub endpoints.
                Add(22, 17, new ScdFactorySyncComponent { PowerPole = new() { InPower = inPower } });
                break;
            case FactoryNodeKind.TravelPole:
                Add(28, 23, new() { TravelPole = new() { InPower = inPower, PowerCost = building.PowerConsume } });
                break;
            case FactoryNodeKind.HealTower:
                Add(FactoryHealTower.ComponentPosition, 20, new()
                    { HealTower = FactoryHealTower.Component(saved, tables, inPower, building.PowerConsume) });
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
