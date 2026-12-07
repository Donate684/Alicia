using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed class FactoryItemStorageDef
{
    [JsonPropertyName("buildingBufferStackLimit")] public int BuildingBufferStackLimit { get; set; }
    [JsonPropertyName("repoStackLimit")] public int RepoStackLimit { get; set; }
}

public sealed class FactoryMedicDef
{
    public int EnergyChargeTicks { get; set; }
    public int MaxEnergy { get; set; }
    public uint HealingCost { get; set; }
    public uint ChargeNum { get; set; }
    public float HealingRadius { get; set; }
}

public sealed class FactoryStoragerDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("capacity")] public int Capacity { get; set; }
    [JsonPropertyName("transferCD")] public long TransferCd { get; set; }
}

public sealed class SceneAreaDef
{
    [JsonPropertyName("areaId")] public string AreaId { get; set; } = string.Empty;
    [JsonPropertyName("sceneId")] public string SceneId { get; set; } = string.Empty;
    [JsonPropertyName("areaIndex")] public int AreaIndex { get; set; }
    [JsonPropertyName("bandwidth")] public int Bandwidth { get; set; }
    [JsonPropertyName("spBuildingCnt")] public int SpecialBuildingCount { get; set; }
    [JsonPropertyName("uiAreaNode")] public string UiAreaNode { get; set; } = string.Empty;
}

public sealed class FactoryMachineDef
{
    public int Speed { get; set; }
    public List<string> CraftList { get; set; } = [];
    public List<FactoryBufferBinding> IngredientBufferBinding { get; set; } = [];
    public List<FactoryBufferBinding> OutcomeBufferBinding { get; set; } = [];

    public IEnumerable<(int Position, FactoryBufferBinding Binding)> Buffers() =>
        IngredientBufferBinding.Select((binding, i) => (41 + i, binding))
            .Concat(OutcomeBufferBinding.Select((binding, i) => (51 + i, binding)))
            .Where(entry => entry.binding.BindingPortIndices.Count > 0);
}

public sealed class FactorySimulationConstants
{
    public long TickBasedTotalProgress { get; set; }
    public int MachineCrafterBufferSlotCount { get; set; }
    public long GridCargoMinDistance { get; set; }
}

public sealed class FactoryPoleDef
{
    public int RangeExtendW { get; set; }
    public int RangeExtendH { get; set; }
}

public sealed class FactoryBeltDef
{
    public FactoryBeltData BeltData { get; set; } = new();
}

public sealed class FactoryBeltData
{
    public string ItemId { get; set; } = "";
    public int Speed { get; set; }
}

public sealed class FactoryGridUnitDef
{
    public string Id { get; set; } = "";
    public FactoryGridUnitData GridUnitData { get; set; } = new();
    public List<FactoryBuildingPortDef> InputPorts { get; set; } = [];
    public List<FactoryBuildingPortDef> OutputPorts { get; set; } = [];
    public int RangeW { get; set; }
    public int RangeH { get; set; }
}

public sealed class FactoryGridUnitData
{
    public string ItemId { get; set; } = "";
    public int Speed { get; set; }
}

public sealed class FactoryBufferBinding
{
    public List<int> BindingPortIndices { get; set; } = [];
}

public sealed class FactoryRecipeDef
{
    public string Id { get; set; } = string.Empty;
    public string MachineId { get; set; } = string.Empty;
    public int TotalProgress { get; set; }
    public List<FactoryRecipeGroup> Ingredients { get; set; } = [];
    public List<FactoryRecipeGroup> Outcomes { get; set; } = [];
}

public sealed class FactoryRecipeGroup
{
    public List<ItemCountDef> Group { get; set; } = [];
}
