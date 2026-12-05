using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

public sealed record CapabilityRecord(string Kind, string Type, string Status, string Ownership,
    string ParameterCoverage, int Occurrences, IReadOnlyList<string> Locations, IReadOnlyList<string> Evidence)
{
    public static List<CapabilityRecord> Build(ScriptAuditReport report) => report.Graphs
        .SelectMany(g => g.Nodes.Select(n => (Graph: g, Node: n)))
        .GroupBy(x => (x.Node.Kind, x.Node.Type, x.Node.Support))
        .OrderBy(x => x.Key.Kind, StringComparer.Ordinal).ThenBy(x => x.Key.Type, StringComparer.Ordinal)
        .Select(g => new CapabilityRecord(g.Key.Kind, g.Key.Type, g.Key.Support,
            g.Key.Support switch
            {
                "client-boundary" => "client-boundary-observed",
                "client-presentation" or "client-input" => "client-owned",
                var status when status.StartsWith("unsupported", StringComparison.Ordinal) => "unclassified",
                _ => "server-handler-or-approximation"
            },
            g.Key.Type == "SetNpcTransform" ? "Constant logicId and finite constant position/rotation only; dynamic vector/target forms block with diagnostics. Per-player transforms persist across scene/save/checkpoint restoration."
                : "Partial: handler presence does not prove all parameter forms.", g.Count(),
            g.Select(x => $"{x.Graph.Source}:{x.Graph.Scene}/{x.Graph.ScriptId}/{x.Node.Path}").ToList(),
            EvidenceFor(g.Key.Kind, g.Key.Type))).ToList();
    private static List<string> EvidenceFor(string kind, string type)
    {
        var evidence = new List<string> { "Static exported-graph inventory; not a live gameplay coverage measurement." };
        if (kind == "action") evidence.Add("src/Alicia.Server/Game/LevelScriptGraphExecutor.Actions.cs");
        if (kind == "getter") evidence.Add("src/Alicia.Server/Game/LevelScriptGraphExecutor.Getters.cs");
        if (kind == "header") evidence.Add("src/Alicia.Server/Game/LevelScriptGraphExecutor.Headers.cs; LevelScriptManager.StateEvents.cs");
        if (type is "OnQuestStateChanged" or "OnMissionStateChanged") evidence.Add("Original 64 state headers covered by ScriptGraphAuditTests; branch effects remain partial.");
        if (type is "Split2Action" or "CompareQuestState" or "GetQuestState") evidence.Add("Original graph regression: ScriptGraphRuntimeTests (western script5 / prologue script2).");
        if (type is "GetQuestState") evidence.Add("Removed completed quests may use catalog-order inference; this is not an original historical ledger.");
        if (type == "WaitForSeconds") evidence.Add("Short waits are immediate; long waits stop without a generic continuation scheduler.");
        if (type == "SetNpcTransform") evidence.Add("NpcTransformTests + DialogLifecycleTests: original map01_lv002/10011 q#3 branch, late reveal, scene load, AOI, player isolation, world/checkpoint restoration, rejected dynamic forms. Client cutscene behavior remains unconfirmed.");
        return evidence;
    }
}
