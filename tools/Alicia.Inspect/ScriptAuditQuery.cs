using System.Security.Cryptography;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Inspect;

internal static class ScriptAuditQuery
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    public static int Run(string outputDirectory)
    {
        string? root = Directory.GetCurrentDirectory();
        while (root != null && !Directory.Exists(Path.Combine(root, "assets", "config", "level_data")))
        {
            if (Directory.Exists(Path.Combine(root, "Alicia", "assets", "config", "level_data")))
            {
                root = Path.Combine(root, "Alicia");
                break;
            }
            root = Directory.GetParent(root)?.FullName;
        }
        if (root == null) throw new DirectoryNotFoundException("Cannot locate Alicia assets/config/level_data.");
        var report = ScriptGraphAudit.AnalyzeDirectory(Path.Combine(root, "assets", "config", "level_data"));
        string runtimeDir = Path.Combine(root, "src", "Alicia.Server", "Game");
        string[] explicitRuntimeFiles =
        [
            "ScriptStateContext.cs",
            "Handlers/DialogAndGuideHandler.cs",
            "Services/StoryProgressionService.cs",
            "Services/QuestSyncService.cs",
            "GameServer.Scene.cs",
            "GameServer.Debug.cs",
            "SceneInterestManager.cs",
            "MissionManager.cs"
        ];
        foreach (var item in Directory.EnumerateFiles(runtimeDir, "*.cs", SearchOption.AllDirectories)
            .Select(path => (FullPath: path, RelPath: Path.GetRelativePath(runtimeDir, path).Replace('\\', '/')))
            .Where(item => Path.GetFileName(item.FullPath).StartsWith("LevelScript", StringComparison.Ordinal) ||
                Path.GetFileName(item.FullPath).StartsWith("ScriptGraph", StringComparison.Ordinal) ||
                explicitRuntimeFiles.Contains(item.RelPath, StringComparer.Ordinal))
            .OrderBy(item => item.RelPath, StringComparer.Ordinal))
            report.RuntimeSourceSha256[item.RelPath] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(item.FullPath)));
        Directory.CreateDirectory(outputDirectory);
        string json = JsonSerializer.Serialize(report, JsonOptions);
        File.WriteAllText(Path.Combine(outputDirectory, "script-graph-audit.json"), json);
        var md = new StringBuilder();
        md.AppendLine("# Script graph audit and runtime status");
        md.AppendLine();
        md.AppendLine("This report is intended for an AI engineer planning batch repairs. It inventories the local exported assets, not the original server implementation. Static handler presence is NOT proof of correct gameplay. Counts include unused/unreachable nodes and are not counts of live bugs. Regenerate after runtime or asset changes.");
        md.AppendLine();
        md.AppendLine("## Reproduction and evidence");
        md.AppendLine();
        md.AppendLine("Run from Alicia: dotnet run --project tools/Alicia.Inspect -c Debug -- script-audit docs/audits");
        md.AppendLine("The companion JSON contains every source/scene/script, graph SHA256, runtime source SHA256 fingerprints, node kind/type/ID/path/support and structural issue. Negative action targets are normal terminators. Unresolved getter references need inspection of paramSource; they are findings, not automatically corrupt data.");
        md.AppendLine(CultureInfo.InvariantCulture, $"Companion JSON SHA256: {Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)))}");
        md.AppendLine();
        md.AppendLine("## Inventory");
        md.AppendLine();
        md.AppendLine(CultureInfo.InvariantCulture, $"- Source level_data files: {report.SourceFiles}");
        md.AppendLine(CultureInfo.InvariantCulture, $"- Script entries: {report.Graphs.Count}; embedded graphs: {report.Graphs.Count(g => g.Embedded)}; scenes: {report.Graphs.Select(g => g.Scene).Distinct().Count()}");
        md.AppendLine(CultureInfo.InvariantCulture, $"- Source parse issues: {report.SourceIssues.Count}; graph/structural findings: {report.Graphs.Sum(g => g.Issues.Count)}");
        var nodes = report.Graphs.SelectMany(g => g.Nodes.Select(n => (Graph: g, Node: n))).ToList();
        md.AppendLine();
        md.AppendLine("| Category | Status | Occurrences | Distinct types |");
        md.AppendLine("|---|---|---:|---:|");
        foreach (var group in nodes.GroupBy(n => (n.Node.Kind, n.Node.Support)).OrderBy(g => g.Key.Kind).ThenBy(g => g.Key.Support))
            md.AppendLine(CultureInfo.InvariantCulture, $"| {group.Key.Kind} | {group.Key.Support} | {group.Count()} | {group.Select(n => n.Node.Type).Distinct().Count()} |");
        md.AppendLine();
        md.AppendLine("## Runtime changes delivered in this audit");
        md.AppendLine();
        md.AppendLine("- Quest/mission state events execute their matching header branch, including when a subscriber is already active. They no longer replay unrelated OnScriptStart/OnScriptActive as a substitute for the event.");
        md.AppendLine("- Filtered quest/mission ID, new state and mission succeed ID are respected. Disabled scripts and existing prologue/quest activation gates are preserved. Event locals carry IDs/new state; old state is supplied only when known (production notifications currently do not provide it).");
        md.AppendLine("- Server dialog-exit dispatch supplies the actual dialog ID; graph StringEqual conditions can distinguish dialogues.");
        md.AppendLine("- Split2Action/Split3Action follow _oneID/_twoID/_threeID instead of the unrelated _idList field.");
        md.AppendLine("- Story getters read live quest/mission state. Completed removed quests use the existing catalog-order inference; this is a compatibility approximation, not an original quest-history ledger.");
        md.AppendLine("- Unknown bool/int getter types stop the current header with a diagnostic instead of becoming false/zero and potentially taking a wrong branch. Getter recursion and action traversal are bounded.");
        md.AppendLine("- Execution output records bounded header/action/condition/boundary/problem traces. Server logs report blocked/error/unsupported action steps with scene/script/header/node/type. The last 512 steps are available in /debug/state and Dump State under scriptGraphTrace; warnings are deduplicated and bounded per server instance. These diagnostics are NOT an execution replay scheduler.");
        md.AppendLine();
        md.AppendLine("## Important remaining gaps and compatibility behavior");
        md.AppendLine();
        md.AppendLine("1. Unsupported actions still use the historical pass-through behavior, now explicitly diagnosed. They are not implemented or proven client-owned. Do not count them as successful server actions. Stopping all of them globally needs an ownership audit first.");
        md.AppendLine("2. WaitForSeconds >= 5s now schedules deterministic DiagnosticExecution.UtcNow continuations drained under CommandGate and recorded in DiagnosticCheckpoint; short delays (< 5s) still traverse immediately for compatibility. Client-boundary nodes stop traversal.");
        md.AppendLine("3. OnEntityDie, OnSpecificEntityDie, and OnSpecificEntityListDie are dispatched by combat/destruction (excluding Reason=0 NPC/enemy hides and character deaths). OnScriptEnd is dispatched only on client reset/deactivation of started or Active-only scripts (never pre-start ActiveShape preparation or server DeactivateScripts). OnLeaderEnterTrigger (213, incl. 34 without server geometry in map01_dg005/1, map01_dg010/1, map01_dg011/4..13, map01_lv002/10016,40006, map01_lv006/30001..30003,50000,90007..90012) and OnLeaderLeaveTrigger (44) remain client TriggerObserver events.");
        md.AppendLine("4. Story-state providers are wired through LevelScriptManager; direct executor callers must supply context. Cross-script bool property getters, entity existence checks, float comparisons and arithmetic, and string concatenation are supported; vector/entity list operations and client UI/camera nodes remain partial or unsupported.");
        md.AppendLine("5. ShowSceneDecoration remains unsupported: GroupCar may remain visible after barrier70793 is disabled. Do not remove the proven barrier recovery until generic replay/state synchronization is verified.");
        md.AppendLine("6. Event delivery is per current scene; there is no global gameplay history reconstruction or durable wait scheduler. Separate offline diagnostic replay now captures private runtime/checkpoints and authenticated command episodes; see docs/RESTORATION_TOOLS.md. It reproduces recorded server behavior, not missing callbacks or original-server correctness.");
        md.AppendLine("7. This audit does not prove extraction completeness, protocol correctness, UI/native action behavior or spawn correctness. The map01_lv002 wrong-entry-position bug remains a separate unresolved live issue.");
        md.AppendLine();
        md.AppendLine("## Batch repair order");
        md.AppendLine();
        md.AppendLine("P0: inspect structural findings and unsupported predicates used by quest/mission branches. P1: classify server/client ownership of high-frequency unsupported actions, starting with entity state and decoration. P2: implement waits/callback continuations and durable recovery semantics. P3: add event producers for unsupported headers, then scenario replay tests using original graphs. Preserve existing protocol/prologue invariants throughout.");
        md.AppendLine();
        md.AppendLine("## Unsupported and approximate types, with source examples");
        md.AppendLine();
        md.AppendLine("| Kind | Type | Status | Count | Graphs | Examples (scene/script/node) |");
        md.AppendLine("|---|---|---|---:|---:|---|");
        foreach (var group in nodes.Where(n => n.Node.Support.Contains("unsupported") || n.Node.Support.Contains("not-dispatched") || n.Node.Support.Contains("approximate") || n.Node.Support.Contains("handler-only"))
            .GroupBy(n => (n.Node.Kind, n.Node.Type, n.Node.Support)).OrderByDescending(g => g.Count()).ThenBy(g => g.Key.Type))
        {
            string examples = string.Join("; ", group.Take(3).Select(n => $"{n.Graph.Scene}/{n.Graph.ScriptId}/{n.Node.Id}"));
            md.AppendLine(CultureInfo.InvariantCulture, $"| {group.Key.Kind} | {group.Key.Type} | {group.Key.Support} | {group.Count()} | {group.Select(n => (n.Graph.Scene, n.Graph.ScriptId)).Distinct().Count()} | {examples} |");
        }
        md.AppendLine();
        md.AppendLine("## Structural findings for batch triage");
        md.AppendLine();
        md.AppendLine("| Finding | Count | Examples (source: scene/script/path) |");
        md.AppendLine("|---|---:|---|");
        foreach (var group in report.Graphs.SelectMany(g => g.Issues.Select(i => (Graph: g, Issue: i)))
            .GroupBy(x => x.Issue.Kind).OrderByDescending(g => g.Count()))
        {
            string examples = string.Join("; ", group.Take(3).Select(x => $"{x.Graph.Source}: {x.Graph.Scene}/{x.Graph.ScriptId}/{x.Issue.Path}"));
            md.AppendLine(CultureInfo.InvariantCulture, $"| {group.Key} | {group.Count()} | {examples} |");
        }
        md.AppendLine();
        md.AppendLine("Repeated getter/action IDs are ambiguous because runtime IndexById retains the last definition. Missing action0 can be an exported default sentinel; inspect the original node and runtime action semantics before treating it as a broken edge. Full findings are in the JSON; no assets were rewritten to silence them.");
        md.AppendLine();
        md.AppendLine("## Per-scene overview");
        md.AppendLine();
        md.AppendLine("| Scene | Script entries | Nodes | Unsupported action occurrences | Unsupported getter occurrences | Structural findings |");
        md.AppendLine("|---|---:|---:|---:|---:|---:|");
        foreach (var group in report.Graphs.GroupBy(g => g.Scene).OrderBy(g => g.Key))
            md.AppendLine(CultureInfo.InvariantCulture, $"| {group.Key} | {group.Count()} | {group.Sum(g => g.Nodes.Count)} | {group.Sum(g => g.Nodes.Count(n => n.Kind == "action" && n.Support.StartsWith("unsupported", StringComparison.Ordinal)))} | {group.Sum(g => g.Nodes.Count(n => n.Kind == "getter" && n.Support.StartsWith("unsupported", StringComparison.Ordinal)))} | {group.Sum(g => g.Issues.Count)} |");
        File.WriteAllText(Path.Combine(outputDirectory, "SCRIPT_GRAPH_AUDIT.md"), md.ToString());
        Console.WriteLine($"Audited {report.Graphs.Count} scripts across {report.SourceFiles} files. Reports: {Path.GetFullPath(outputDirectory)}");
        return report.SourceIssues.Count > 0 ? 2 : 0;
    }
}
