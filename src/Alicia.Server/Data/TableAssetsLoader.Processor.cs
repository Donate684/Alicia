using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    internal string ResolveGemItemTemplate(string id)
    {
        int suffix = id.LastIndexOf("_level", StringComparison.Ordinal);
        if (suffix < 0 || Items.ContainsKey(id) || !ProcessorGemPools.TryGetValue(id, out var drops)) return id;
        string item = id[..suffix] + "_rarity3";
        // Level-band entries are loot tables. Use the lowest authored display rarity
        // for that family only when the actual item shares its original term pool.
        return Items.GetValueOrDefault(item) is { Type: 19 } &&
            ProcessorGemPools.TryGetValue(item, out var terms) && drops.ToHashSet(StringComparer.Ordinal).SetEquals(terms)
            ? item : id;
    }

    private void LoadProcessorGemTables(string root)
    {
        string path = Path.Combine(root, "tables", "Weapon.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
        var table = doc.RootElement;
        if (!table.TryGetProperty("DropGemTable", out var drops) || !table.TryGetProperty("GemItemTable", out var items) ||
            !table.TryGetProperty("GemTable", out var terms) || !table.TryGetProperty("GemTermTable", out var curves) ||
            !table.TryGetProperty("TermEffectTable", out var effects)) return;
        foreach (var term in terms.EnumerateObject())
        {
            string? curveId = term.Value.GetProperty("termEffect").GetString();
            if (curveId == null || !curves.TryGetProperty(curveId, out var curve)) continue;
            var entries = curve.GetProperty("dataBundle").EnumerateArray()
                .Where(p => p.GetProperty("level").GetInt32() == 1).OrderBy(p => p.GetProperty("cost").GetInt32()).ToList();
            if (entries.Count == 0) continue;
            var first = entries[0];
            string? effectId = first.GetProperty("effectId").GetString();
            if (effectId != null && effects.TryGetProperty(effectId, out var effect))
                ProcessorGemTerms[term.Name] = new(effect.GetProperty("effectType").GetInt32(), 1, first.GetProperty("cost").GetInt32());
        }
        foreach (var item in items.EnumerateObject())
        {
            string? dropId = item.Value.GetProperty("dropGemTypeId").GetString();
            if (dropId != null && drops.TryGetProperty(dropId, out var drop))
                ProcessorGemPools[item.Name] = drop.GetProperty("dropTerms").EnumerateArray()
                    .Select(p => p.GetString()).OfType<string>().Distinct(StringComparer.Ordinal).ToList();
        }
    }
}
