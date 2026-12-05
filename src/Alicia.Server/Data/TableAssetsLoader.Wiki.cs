using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    public Dictionary<uint, string> ItemWikiEntries { get; } = [];

    private void LoadItemWiki(string tablesDir)
    {
        ItemWikiEntries.Clear();
        string wikiPath = Path.Combine(tablesDir, "Wiki.json");
        string idsPath = Path.Combine(tablesDir, "StrIdNumTable.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(wikiPath) || !Alicia.Core.Server.AssetFs.FileExists(idsPath)) return;
        using var wiki = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(wikiPath));
        using var ids = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(idsPath));
        var numericIds = ids.RootElement.GetProperty("wiki_id").GetProperty("dic");
        foreach (var entry in wiki.RootElement.GetProperty("wikiEntry").EnumerateObject())
        {
            string itemId = entry.Value.GetProperty("refItemId").GetString() ?? "";
            if (Items.ContainsKey(itemId) && numericIds.TryGetProperty(entry.Name, out var id) && id.TryGetUInt32(out uint value))
                ItemWikiEntries.TryAdd(value, itemId);
        }
    }
}
