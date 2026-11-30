using Alicia.Server.Diagnostics;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>User-approved reconstruction, not recovered Alpha roll probabilities.</summary>
public static class ProcessorGemRoll
{
    public static List<string>? Create(string template, TableAssetsLoader tables)
    {
        if (!tables.ProcessorGemPools.TryGetValue(template, out var pool)) return null;
        // Return source IDs; the inventory serializes the verified "id:cost" wire
        // format. Use the source cost for its first-level data bundle (not always1).
        var valid = pool.Where(id => tables.ProcessorGemTerms.TryGetValue(id, out var term) && term is { Level: 1, Cost: > 0 }).ToList();
        var primary = valid.Where(id => tables.ProcessorGemTerms[id].EffectType == 1).ToList();
        var extra = valid.Where(id => tables.ProcessorGemTerms[id].EffectType == 0).ToList();
        if (primary.Count == 0 || extra.Count < 2) return null;
        string main = primary[DiagnosticExecution.NextRandom(0, primary.Count)];
        int first = DiagnosticExecution.NextRandom(0, extra.Count);
        string a = extra[first]; extra.RemoveAt(first);
        return [main, a, extra[DiagnosticExecution.NextRandom(0, extra.Count)]];
    }
}
