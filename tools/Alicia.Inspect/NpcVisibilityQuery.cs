using System.Text;
using Alicia.Server.Diagnostics;

namespace Alicia.Inspect;

internal static class NpcVisibilityQuery
{
    public static int Run(string[] args)
    {
        string scene = args[1];
        string output = Option("--output") ?? Path.Combine("docs", "audits", "npc-visibility");
        var audit = NpcVisibilityAudit.Analyze(InspectQueries.ResolveAssetsRoot(), scene);
        string? recordingPath = Option("--recording");
        var recording = recordingPath == null ? null : audit.InspectRecording(DiagnosticBundle.Read(recordingPath));
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "npc-visibility.json"), DiagnosticJson.Serialize(new { Audit = audit, Recording = recording }));
        var md = new StringBuilder("# NPC show/hide audit\n\n").AppendLine(audit.Meaning).AppendLine();
        md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"Scope: {scene}; NPCs: {audit.Npcs.Count}; unresolved dynamic actions: {audit.UnresolvedTargets.Count}.");
        if (recording != null) md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"Recording session {recording.SessionId}, inputs {recording.Inputs}, truncated={recording.Truncated}. Observed original Alicia outputs; no live replay.");
        md.AppendLine().AppendLine("| Scene / NPC | Template | Default hidden | Show / hide paths | Recorded final state |")
            .AppendLine("|---|---|---|---|---|");
        foreach (var npc in audit.Npcs)
        {
            var state = recording?.FinalNpcs.FirstOrDefault(s => s.Scene == npc.Scene && s.Id == npc.Id);
            int show = npc.ScriptActions.Where(a => a.Action.StartsWith("Show", StringComparison.Ordinal)).Sum(a => a.Paths.Count);
            int hide = npc.ScriptActions.Where(a => !a.Action.StartsWith("Show", StringComparison.Ordinal)).Sum(a => a.Paths.Count);
            md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"| {npc.Scene}/{npc.Id} | {npc.Template} | {npc.DefaultHide} | {show} / {hide} | {state?.Eligibility ?? "unknown"}; streamed={state?.Streamed.ToString() ?? "unknown"} |");
        }
        foreach (var npc in audit.Npcs)
        {
            md.AppendLine().AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"## {npc.Scene}/{npc.Id}: {npc.Template}").AppendLine();
            foreach (string finding in npc.Findings) md.AppendLine("- " + finding);
            if (npc.PublicDialogs.Count > 0) md.AppendLine("- Non-script public participant demand: " + string.Join(", ", npc.PublicDialogs));
            if (npc.DialogHideActors.Count > 0) md.AppendLine("- Client dialog hideActors: " + string.Join(", ", npc.DialogHideActors));
            foreach (string candidate in npc.ReconstructedMissionCandidates)
                md.AppendLine("- User-authorized reconstruction candidate (only while its mission is active): " + candidate);
            foreach (var action in npc.ScriptActions)
            {
                md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"- {action.Source}, script {action.ScriptId}, action {action.NodeId} {action.Action} ({action.TargetResolution}).");
                foreach (var path in action.Paths)
                    md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"  - {path.Header}#{path.HeaderId} [{path.DispatchCoverage}] → {string.Join(" → ", path.Nodes)}; edges={string.Join(", ", path.Edges)}; boundaries={string.Join(", ", path.Boundaries)}.");
            }
            if (recording != null)
                foreach (var observation in recording.Observations.Where(o => o.Scene == npc.Scene && o.NpcId == npc.Id))
                    md.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"- Recorded segment {observation.Segment}, input {observation.Sequence}: {observation.Kind}: {observation.Evidence}");
        }
        md.AppendLine().AppendLine("## Limits / unresolved paths").AppendLine();
        foreach (string issue in audit.Issues.Concat(recording?.Issues ?? [])) md.AppendLine("- " + issue);
        md.AppendLine("- JSON includes exact header/action/getter parameters and bounded branch paths; runtime conditions must be checked against the recorded step, never inferred merely from static reachability.");
        File.WriteAllText(Path.Combine(output, "NPC_VISIBILITY.md"), md.ToString());
        Console.WriteLine($"NPC audit: {audit.Npcs.Count} NPCs, {audit.UnresolvedTargets.Count} unresolved actions. Output: {Path.GetFullPath(output)}");
        return 0;

        string? Option(string key)
        {
            int i = Array.IndexOf(args, key);
            return i < 0 ? null : i + 1 < args.Length ? args[i + 1] : throw new ArgumentException("Missing " + key + " value.");
        }
    }
}
