using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class FactoryTechParameter
{
    public List<string>? ValueStringList { get; set; }
    public List<int>? ValueIntList { get; set; }
}
public sealed class FactoryTechCondition
{
    public string ConditionId { get; set; } = "";
    public int ConditionType { get; set; }
    public List<FactoryTechParameter> Parameters { get; set; } = [];
}
public sealed class FactoryTechAction
{
    public int ActionType { get; set; }
    public List<FactoryTechParameter> Parameters { get; set; } = [];
}
public sealed class FactoryTechReward
{
    public string ItemId { get; set; } = "";
    public int Count { get; set; }
}
public sealed class FactoryTechCost
{
    public string Id { get; set; } = "";
    public int Count { get; set; }
}
public sealed class FactoryTechNode
{
    public string TechId { get; set; } = "";
    public string Layer { get; set; } = "";
    public List<string> PreNode { get; set; } = [];
    public List<FactoryTechCondition> Conditions { get; set; } = [];
    public FactoryTechAction? Action { get; set; }
    public List<FactoryTechCost> CostItems { get; set; } = [];
    public List<FactoryTechReward> UnlockReward { get; set; } = [];
}
public sealed partial class TableAssetsLoader
{
    public Dictionary<string, FactoryTechNode> FactoryTechNodes { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> FactoryTechPreviousLayers { get; } = new(StringComparer.Ordinal);
    private void LoadFactoryTechnology(string tablesDir, JsonSerializerOptions options)
    {
        FactoryTechNodes.Clear();
        FactoryTechPreviousLayers.Clear();
        string path = Path.Combine(tablesDir, "FactorySTTree.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
        foreach (var entry in doc.RootElement.GetProperty("facSTTLayerTable").EnumerateObject())
            FactoryTechPreviousLayers[entry.Name] = entry.Value.GetProperty("preLayer").GetString() ?? "";
        foreach (string table in new[] { "facSTTNodeTable", "facSTTSpNodeTable" })
            foreach (var entry in doc.RootElement.GetProperty(table).EnumerateObject())
            {
                var node = entry.Value.Deserialize<FactoryTechNode>(options)!;
                node.TechId = entry.Name;
                FactoryTechNodes.Add(entry.Name, node);
            }
    }
}
