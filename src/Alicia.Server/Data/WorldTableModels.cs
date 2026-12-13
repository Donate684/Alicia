using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed class SceneTableDef
{
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("configPath")] public string ConfigPath { get; set; } = string.Empty;
    [JsonPropertyName("mapName")] public string MapName { get; set; } = string.Empty;
}

public sealed class SceneDefinition
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("playerInitPos")] public LvVector3? PlayerInitPos { get; set; }
    [JsonPropertyName("playerInitRot")] public LvVector3? PlayerInitRot { get; set; }
}

public sealed class FactoryRegionDef
{
    [JsonPropertyName("regionId")] public string RegionId { get; set; } = string.Empty;
    [JsonPropertyName("levelId")] public string LevelId { get; set; } = string.Empty;
}

public sealed class FactoryHubDef
{
    [JsonPropertyName("powerGenerate")] public long PowerGenerate { get; set; }
    [JsonPropertyName("powerStorageCapacity")] public long PowerStorageCapacity { get; set; }
}

public sealed class FactoryPowerStationDef
{
    [JsonPropertyName("powerProvide")] public long PowerProvide { get; set; }
    [JsonPropertyName("burnSpeed")] public int BurnSpeed { get; set; }
}

public sealed class FactoryFuelDef
{
    [JsonPropertyName("fuelEnergy")] public int FuelEnergy { get; set; }
}

/// <summary>Wire categories, distinct from FactoryTable.buildingData.type (FacBuildingType).</summary>
public enum FactoryNodeKind
{
    Hub = 3,
    Collector = 4,
    Producer = 5,
    BoxConveyor = 6,
    BoxRouterM1 = 7,
    BusUnloader = 8,
    BusLoader = 9,
    BurnPower = 10,
    PowerPole = 11,
    DepositBox = 13,
    HealTower = 14,
    TravelPole = 15,
    BoxBridge = 16,
    Special = 17,
    PowerTerminal = 18,
    PowerPort = 19,
    PowerGate = 20
}

public sealed record FactorySeedDef(string Id, string DoodadId, long GrowTotalProgress);
public sealed record FactorySoilDef(long GrowSpeed);

public sealed record FactoryNodeDefinition(FactoryBuildingDef Building, FactoryNodeKind Kind, long PowerGeneration)
{
    public string InteractiveTemplateId { get; init; } = string.Empty;
}

public sealed class FactorySceneNodeDefinition
{
    // Explicit correction of an immutable reconstructed preset, never player buildings.
    public bool ReconcilePlacement { get; set; }
    public int Direction { get; set; }
    public string SceneId { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public string InstKey { get; set; } = string.Empty;
    public ulong InteractiveObjectId { get; set; }
    public string InteractiveTemplateId { get; set; } = string.Empty;
    public ulong AnchorId { get; set; }
    public ulong LogicTargetId { get; set; }
    public LvVector3 Offset { get; set; } = new();
    public string Provenance { get; set; } = string.Empty;
}

public sealed class FactoryBuildingPortDef
{
    [JsonPropertyName("point")] public FactoryBuildingRangeDef Point { get; set; } = new();
    [JsonPropertyName("side")] public int Side { get; set; }
}

public sealed class LvFactoryRegion : LvEntityBase
{
    [JsonPropertyName("regionId")] public string RegionId { get; set; } = string.Empty;
    [JsonPropertyName("isMainRegion")] public bool IsMainRegion { get; set; }
    [JsonPropertyName("powerStorageCapacity")] public long PowerStorageCapacity { get; set; }
    [JsonPropertyName("buildableRange")] public List<LvFactoryBuildableRange> BuildableRange { get; set; } = [];
}

public sealed class LvFactoryBuildableRange
{
    [JsonPropertyName("rangeX")] public int X { get; set; }
    [JsonPropertyName("rangeY")] public int Y { get; set; }
    [JsonPropertyName("rangeW")] public int Width { get; set; }
    [JsonPropertyName("rangeH")] public int Height { get; set; }
    [JsonPropertyName("regionLevel")] public int Level { get; set; }
}
