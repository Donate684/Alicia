using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    public Dictionary<string, PrtsEntryDef> PrtsEntries { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, uint> PrtsEntryIds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, uint> PrtsFirstLevelIds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, uint> PrtsTerminalIds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> PrtsTerminalEntries { get; } = new(StringComparer.Ordinal);

    private void LoadPrts(string directory, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        LoadDirect(Path.Combine(directory, "PrtsAllItem.json"), PrtsEntries, options, log);
        string idsPath = Path.Combine(directory, "StrIdNumTable.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(idsPath)) return;
        using var ids = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(idsPath));
        foreach (var (key, target) in new[] { ("prts_collect_id", PrtsEntryIds), ("prts_first_lv_id", PrtsFirstLevelIds), ("prts_terminal_content_id", PrtsTerminalIds) })
            if (ids.RootElement.TryGetProperty(key, out var section) && section.TryGetProperty("dic", out var map))
                foreach (var row in map.EnumerateObject())
                    if (row.Value.TryGetUInt32(out uint value)) target[row.Name] = value;
        string readings = Path.Combine(directory, "PrtsReading.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(readings)) return;
        using var table = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(readings));
        foreach (var reading in table.RootElement.EnumerateObject())
            foreach (var row in reading.Value.GetProperty("list").EnumerateObject())
            {
                string id = row.Value.GetProperty("uniqId").GetString() ?? "";
                if (PrtsTerminalIds.ContainsKey(id)) PrtsTerminalEntries[id] = row.Value.GetProperty("prtsId").GetString() ?? "";
            }
    }
}

public sealed class PrtsEntryDef
{
    public string Id { get; set; } = "";
    public string FirstLvId { get; set; } = "";
    public string ContentId { get; set; } = "";
    public string Type { get; set; } = "";
}
