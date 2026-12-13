using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    public Dictionary<string, FactorySeedDef> FactorySeeds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactorySoilDef> FactorySoils { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactoryRepairDefinition> FactoryRepairs { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactoryMinerDef> FactoryMiners { get; } = new();
    public List<FactoryMineAnchor> FactoryMineAnchors { get; private set; } = [];
    public ProcessorConstants ProcessorConst { get; private set; } = new();
    public Dictionary<string, List<string>> ProcessorGemPools { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, ProcessorGemTerm> ProcessorGemTerms { get; } = new(StringComparer.Ordinal);
    public List<FactoryRepairPlacement> FactoryRepairPlacements { get; private set; } = [];
    public Dictionary<string, SceneTableDef> SceneTable { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, SceneDefinition> SceneDefinitions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryRegionDef> FactoryRegions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryHubDef> FactoryHubs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryPowerStationDef> FactoryPowerStations { get; } = new(StringComparer.OrdinalIgnoreCase);
    public FactorySimulationConstants FactoryConstants { get; private set; } = new();
    public Dictionary<string, FactoryPoleDef> FactoryPoles { get; } = new();
    public Dictionary<string, FactoryBeltDef> FactoryBelts { get; } = new();
    public Dictionary<string, FactoryMachineDef> FactoryMachines { get; } = new();
    public Dictionary<string, FactoryRecipeDef> FactoryRecipes { get; } = new();
    // Reference-panel IDs only. Manufacture queue execution is a separate system.
    public HashSet<string> FactoryManufactFormulaIds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactoryStoragerDef> FactoryStoragers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryMedicDef> FactoryMedics { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryItemStorageDef> FactoryItemStorage { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, SceneAreaDef> SceneAreas { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryNodeDefinition> FactoryNodeDefinitions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryFuelDef> FactoryFuelItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<FactorySceneNodeDefinition> FactorySceneNodes { get; private set; } = [];
    public Dictionary<(string Scene, string InstKey), (string Scene, string InstKey)> FactoryRelayPeers { get; } = [];
    public Dictionary<string, ContractDef> Contracts { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactoryOrderDef> FactoryOrders { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, FactoryTraderDef> FactoryTraders { get; } = new(StringComparer.OrdinalIgnoreCase);

    private void LoadWorldTables(string root, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        ProcessorConst = LoadSingleton<ProcessorConstants>(Path.Combine(root, "tables", "FacProcessorConst.json"), options, log) ?? new();
        LoadProcessorGemTables(root);
        string repairs = Path.Combine(root, "tables", "Repair.json");
        using (var placements = typeof(TableAssetsLoader).Assembly.GetManifestResourceStream("Alicia.Server.Data.factory-repair-nodes.json"))
            if (placements != null) FactoryRepairPlacements = JsonSerializer.Deserialize<List<FactoryRepairPlacement>>(placements, options) ?? [];
        if (Alicia.Core.Server.AssetFs.FileExists(repairs))
        {
            using var repairDoc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(repairs));
            var rows = repairDoc.RootElement.GetProperty("RepairBuildingTable")
                .Deserialize<Dictionary<string, FactoryRepairDefinition>>(options);
            if (rows != null) foreach (var (id, row) in rows) FactoryRepairs[id] = row;
        }
        LoadDirect(Path.Combine(root, "tables", "SceneTable.json"), SceneTable, options, log);
        LoadDirect(Path.Combine(root, "tables", "SceneAreaTable.json"), SceneAreas, options, log);
        foreach (var (id, row) in SceneTable)
        {
            string path = Path.Combine(root, "config", "scenes", Path.GetFileName(row.ConfigPath) + ".json");
            var scene = LoadSingleton<SceneDefinition>(path, options, log);
            if (scene?.Id == id && scene.PlayerInitPos != null && scene.PlayerInitRot != null)
                SceneDefinitions[id] = scene;
        }

        string tablePath = Path.Combine(root, "tables", "FactoryTable.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(tablePath)) return;
        using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(tablePath));
        var table = doc.RootElement;
        ReadSection("fuelItemData", FactoryFuelItems);
        if (table.TryGetProperty("manufactCraftData", out var manufact))
            foreach (var formula in manufact.EnumerateObject()) FactoryManufactFormulaIds.Add(formula.Name);
        ReadSection("regionData", FactoryRegions);
        ReadSection("hubData", FactoryHubs);
        ReadSection("powerStationData", FactoryPowerStations);
        ReadSection("storagerData", FactoryStoragers);
        ReadSection("medicData", FactoryMedics);
        FactoryConstants = LoadSingleton<FactorySimulationConstants>(Path.Combine(root, "tables", "FactoryConst.json"), options, log) ?? new();
        ReadSection("powerPoleData", FactoryPoles);
        ReadSection("gridBeltData", FactoryBelts);
        foreach (var (id, belt) in FactoryBelts)
        {
            if (belt.BeltData.Speed <= 0 || string.IsNullOrEmpty(belt.BeltData.ItemId)) continue;
            var tile = new FactoryBuildingDef { Id = id, Range = new() { Width = 1, Height = 1 } };
            FactoryNodeDefinitions[id] = new(tile, FactoryNodeKind.BoxConveyor, 0);
        }
        LoadGridUnits("gridConnecterData", FactoryNodeKind.BoxBridge);
        LoadGridUnits("gridRouterData", FactoryNodeKind.BoxRouterM1);
        ReadSection("machineCrafterData", FactoryMachines);
        ReadSection("orderData", FactoryOrders);
        ReadSection("traderData", FactoryTraders);
        string contractsPath = Path.Combine(root, "tables", "ContractTable.json");
        if (Alicia.Core.Server.AssetFs.FileExists(contractsPath))
        {
            var contracts = JsonSerializer.Deserialize<Dictionary<string, ContractDef>>(Alicia.Core.Server.AssetFs.ReadAllText(contractsPath), options);
            if (contracts != null)
                foreach (var (id, c) in contracts) Contracts[id] = c;
        }
        ReadSection("minerData", FactoryMiners);
        ReadSection("seedItemData", FactorySeeds);
        ReadSection("soilData", FactorySoils);
        using (var mineData = typeof(TableAssetsLoader).Assembly.GetManifestResourceStream("Alicia.Server.Data.factory-mine-anchors.json"))
            if (mineData != null) FactoryMineAnchors = JsonSerializer.Deserialize<List<FactoryMineAnchor>>(mineData, options) ?? [];
        ReadSection("machineCraftData", FactoryRecipes);
        ReadSection("itemData", FactoryItemStorage);

        // Membership in specialized tables defines the runtime category. No template-name heuristics.
        AddDefinitions("hubData", FactoryNodeKind.Hub);
        AddDefinitions("minerData", FactoryNodeKind.Collector);
        AddDefinitions("machineCrafterData", FactoryNodeKind.Producer);
        AddDefinitions("powerStationData", FactoryNodeKind.BurnPower);
        AddDefinitions("powerPoleData", FactoryNodeKind.PowerPole);
        AddDefinitions("storagerData", FactoryNodeKind.DepositBox);
        AddDefinitions("medicData", FactoryNodeKind.HealTower);
        foreach (var (id, building) in FactoryBuildings.Where(p => p.Value.Type is 10 or 11))
            FactoryNodeDefinitions[id] = new(building,
                building.Type == 10 ? FactoryNodeKind.BusLoader : FactoryNodeKind.BusUnloader, 0);
        foreach (var (id, building) in FactoryBuildings.Where(p => p.Value.Type == 16))
            FactoryNodeDefinitions[id] = new(building, FactoryNodeKind.TravelPole, 0);
        // Workshop, Trading Station, Recycler, Manufacture and Processor use SpecialDesc nodes.
        foreach (var (id, building) in FactoryBuildings.Where(p => p.Value.Type is 7 or 9 or 12 or 13 or 20))
            FactoryNodeDefinitions[id] = new(building, FactoryNodeKind.Special, 0);
        foreach (string id in FactorySoils.Keys)
            if (FactoryBuildings.TryGetValue(id, out var soil))
                FactoryNodeDefinitions[id] = new(soil, FactoryNodeKind.Special, 0)
                    { InteractiveTemplateId = "int_fac_" + id };
        foreach (var (id, building) in FactoryBuildings.Where(p => p.Value.Type is 17 or 18 or 19))
            FactoryNodeDefinitions[id] = new FactoryNodeDefinition(building,
                building.Type == 17 ? FactoryNodeKind.PowerTerminal : building.Type == 18 ? FactoryNodeKind.PowerPort : FactoryNodeKind.PowerGate, 0);
        string actors = Path.Combine(root, "config", "factory_interactives.json");
        if (Alicia.Core.Server.AssetFs.FileExists(actors))
            foreach (var (id, template) in JsonSerializer.Deserialize<Dictionary<string, string>>(Alicia.Core.Server.AssetFs.ReadAllText(actors), options) ?? [])
                if (FactoryNodeDefinitions.TryGetValue(id, out var definition))
                    FactoryNodeDefinitions[id] = definition with { InteractiveTemplateId = template };
        string defaults = Path.Combine(root, "config", "factory_scene_nodes.json");
        if (Alicia.Core.Server.AssetFs.FileExists(defaults))
            FactorySceneNodes = JsonSerializer.Deserialize<List<FactorySceneNodeDefinition>>(Alicia.Core.Server.AssetFs.ReadAllText(defaults), options) ?? [];
        FactoryRelayPeers.Clear();
        foreach (string scene in FactoryRegions.Values.Select(region => region.LevelId).Distinct(StringComparer.Ordinal))
        {
            string path = Path.Combine(root, "config", "level_data", scene + "_lv_data_sub_factory.json");
            if (!Alicia.Core.Server.AssetFs.FileExists(path)) continue;
            using var level = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
            if (!level.RootElement.TryGetProperty("factoryPredefineData", out var factory) ||
                !factory.TryGetProperty("powerGates", out var gates)) continue;
            foreach (var gate in gates.EnumerateArray())
            {
                if (gate.GetProperty("instKey").GetString() is { Length: > 0 } key &&
                    gate.GetProperty("toScene").GetString() is { Length: > 0 } peerScene &&
                    gate.GetProperty("toInstKey").GetString() is { Length: > 0 } peerKey)
                    FactoryRelayPeers[(scene, key)] = (peerScene, peerKey);
            }
        }

        void ReadSection<T>(string name, Dictionary<string, T> target)
        {
            if (!table.TryGetProperty(name, out var section)) return;
            var values = section.Deserialize<Dictionary<string, T>>(options);
            if (values != null)
                foreach (var (id, value) in values) target[id] = value;
        }

        void AddDefinitions(string sectionName, FactoryNodeKind kind)
        {
            if (!table.TryGetProperty(sectionName, out var section)) return;
            foreach (var row in section.EnumerateObject())
            {
                if (!FactoryBuildings.TryGetValue(row.Name, out var building)) continue;
                long generation = FactoryHubs.GetValueOrDefault(row.Name)?.PowerGenerate ?? 0;
                FactoryNodeDefinitions[row.Name] = new FactoryNodeDefinition(building, kind, generation);
            }
        }

        void LoadGridUnits(string sectionName, FactoryNodeKind kind)
        {
            var units = new Dictionary<string, FactoryGridUnitDef>();
            ReadSection(sectionName, units);
            foreach (var (id, unit) in units)
            {
                if (unit.RangeW <= 0 || unit.RangeH <= 0 || string.IsNullOrEmpty(unit.GridUnitData.ItemId)) continue;
                var building = new FactoryBuildingDef
                {
                    Id = id,
                    CanDelete = true,
                    Range = new() { Width = unit.RangeW, Height = unit.RangeH },
                    InputPorts = unit.InputPorts,
                    OutputPorts = unit.OutputPorts
                };
                FactoryNodeDefinitions[id] = new(building, kind, 0);
                FactoryBuildingToItem[id] = unit.GridUnitData.ItemId;
            }
        }
    }

    public string? GetFactoryRegion(string sceneName, SceneData? level = null)
    {
        var authored = level?.FactoryRegions.OrderByDescending(r => r.IsMainRegion)
            .ThenBy(r => r.RegionId, StringComparer.Ordinal).FirstOrDefault();
        if (authored != null && FactoryRegions.TryGetValue(authored.RegionId, out var authoredRegion) &&
            authoredRegion.LevelId.Equals(sceneName, StringComparison.OrdinalIgnoreCase)) return authored.RegionId;
        string mapName = SceneTable.GetValueOrDefault(sceneName)?.MapName ?? string.Empty;
        return FactoryRegions.Values
            .Where(r => r.LevelId.Equals(sceneName, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrEmpty(mapName) && r.LevelId.Equals(mapName, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(r => r.RegionId, StringComparer.Ordinal)
            .Select(r => r.RegionId).FirstOrDefault();
    }

    public FactoryNodeDefinition GetFactoryNodeDefinition(string templateId) =>
        FactoryNodeDefinitions.TryGetValue(templateId, out var definition)
            ? definition : throw new NotSupportedException($"Factory template '{templateId}' has no implemented table category.");
}
