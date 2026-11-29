using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed class FactoryItemStorageDef
{
    [JsonPropertyName("buildingBufferStackLimit")] public int BuildingBufferStackLimit { get; set; }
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
