using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed record ProcessorGemTerm(int EffectType, int Level, int Cost);

public sealed class ProcessorConstants
{
    [JsonPropertyName("buildingLevelGemRecast")] public int BuildingLevelGemRecast { get; set; }
    [JsonPropertyName("buildingLevelWeaponRefine")] public int BuildingLevelWeaponRefine { get; set; }
    [JsonPropertyName("refinePointMax")] public int RefinePointMax { get; set; }
    [JsonPropertyName("refinePointRecoverTime")] public long RefinePointRecoverTime { get; set; }
}
