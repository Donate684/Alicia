using System.Text.Json;

namespace Alicia.Server.Data;

/// <summary>User-authorized network-mode reconstruction, not an original lifetime rule.
/// Only visible enabled advanced walls with no exported owner/reference qualify.
/// Actual Show/Reset permission overrides this derived fallback in streaming.</summary>
public static class ReconstructedBarriers
{
    public const string Reason = "reconstructed-unowned-network-barrier";

    public static IReadOnlyList<ulong> Apply(SceneData scene)
    {
        foreach (var item in scene.Interactives) item.ReconstructedBarrierExclusion = false;
        if (!scene.Interactives.Any(i => i.EntityDataIdKey == "int_barrierwall_questlocknetwork")) return [];
        var referenced = new HashSet<ulong>();
        foreach (var script in scene.LevelScripts)
        {
            if (string.IsNullOrWhiteSpace(script.EmbeddedActionMap))
            {
                // An unavailable external owner is unknown. Do not remove walls
                // simply because that graph was not exported.
                if (!string.IsNullOrWhiteSpace(script.RefActionMapPath)) return [];
                continue;
            }
            var graph = script.GetParsedGraph();
            if (graph == null || graph.ParseError != null)
                return []; // Incomplete ownership evidence conservatively retains all walls.

            referenced.UnionWith(graph.ReferencedLogicIds);
            referenced.UnionWith(graph.BlackboardEntityRefIds);
        }
        var excluded = new List<ulong>();
        foreach (var item in scene.Interactives)
        {
            if (item.BelongLevelScriptId != 0 || item.DefaultHide || referenced.Contains(item.LevelLogicId) ||
                !item.EntityDataIdKey.StartsWith("int_barrierwall_adv", StringComparison.Ordinal) ||
                item.Properties.Any(p => p.Key is "quest_id" or "mission_id")) continue;
            var enabled = item.Properties.FirstOrDefault(p => p.Key == "is_enabled")?.Value;
            if (enabled?.Type != 1 || enabled.ValueArray.FirstOrDefault()?.ValueBit64 != 1) continue;
            item.ReconstructedBarrierExclusion = true;
            excluded.Add(item.LevelLogicId);
        }
        return excluded;
    }
}
