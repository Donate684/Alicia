namespace Alicia.Server.Data;

public sealed class FactoryRepairDefinition
{
    public string Id { get; set; } = string.Empty;
    public string BuildingId { get; set; } = string.Empty;
    public string LevelId { get; set; } = string.Empty;
    public List<FactoryRepairCost> CostItems { get; set; } = [];
}

public sealed class FactoryRepairCost
{
    public string Id { get; set; } = string.Empty;
    public uint Count { get; set; }
}

public sealed class FactoryRepairPlacement
{
    public string InteractiveTemplateId { get; set; } = string.Empty;
    public string RepairId { get; set; } = string.Empty;
    public string RegionId { get; set; } = string.Empty;
    public int GridX { get; set; }
    public int GridY { get; set; }
    public int Direction { get; set; }
    public string Provenance { get; set; } = string.Empty;
}
