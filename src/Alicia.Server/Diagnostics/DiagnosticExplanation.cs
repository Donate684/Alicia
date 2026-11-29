using System.Globalization;
using System.Text;
using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

public sealed record DiagnosticFinding(string Certainty, string Subject, string Message);
public sealed class DiagnosticExplanation
{
    public string Target { get; set; } = "";
    public bool HasRecordedState { get; set; }
    public List<DiagnosticFinding> Findings { get; } = [];
    public List<RestorationLink> Links { get; set; } = [];
    public List<RestorationNode> Definitions { get; set; } = [];

    public static DiagnosticExplanation Explain(RestorationIndex index, string key, DiagnosticRecording? recording = null)
    {
        var result = new DiagnosticExplanation { Target = key, Links = index.Related(key, 3) .ToList() };
        var related = result.Links.SelectMany(l => new[] { l.From, l.To }).Append(key).ToHashSet(StringComparer.Ordinal);
        result.Definitions = index.Nodes.Values.Where(n => related.Contains(n.Id)).ToList();
        if (!index.Nodes.TryGetValue(key, out var definition))
            result.Findings.Add(new("unknown", key, "No exported definition found. A reference alone does not prove that an asset exists."));
        else result.Findings.Add(new("exported-fact", key, definition.Source + " / " + definition.Locator));
        var checkpoint = recording?.Final ?? recording?.Segments.LastOrDefault()?.Initial;
        result.HasRecordedState = checkpoint != null;
        if (recording != null && !recording.Manifest.AssetSha256.OrderBy(x => x.Key, StringComparer.Ordinal)
            .SequenceEqual(index.SourceSha256.OrderBy(x => x.Key, StringComparer.Ordinal)))
            result.Findings.Add(new("limitation", key, "Recording and current index use different asset fingerprints; source/state correlation is not authoritative."));
        if (checkpoint == null) result.Findings.Add(new("unknown", key, "No recording supplied: dependencies only, no claim about current gameplay state."));
        if (key.StartsWith("quest:", StringComparison.Ordinal) && definition != null)
        {
            var quest = definition.Data.Deserialize<QuestDefinition>(DiagnosticJson.Options)!;
            if (checkpoint?.QuestRuntime.TryGetValue(quest.QuestId, out var progress) == true)
                result.Findings.Add(new("recorded-fact", key, "Quest state=" + progress.QuestState));
            else result.Findings.Add(new("unknown", key, "Quest is absent from retained runtime state; absence alone does not identify its completion history."));
            foreach (var objective in quest.Objectives)
                if (objective.Condition != null) ExplainCondition(result, objective.Condition, checkpoint, recording, quest.QuestId);
        }
        if (result.Links.Count >= 500) result.Findings.Add(new("limitation", key, "Dependency expansion reached the 500-link limit; query narrower targets for the rest."));
        if (recording != null)
        {
            var steps = recording.Segments.SelectMany(s => s.Steps).ToList();
            foreach (var step in steps.Where(s => s.HandlerError != null))
                result.Findings.Add(new("recorded-fact", "event:" + step.Sequence, "Handler failed: " + step.HandlerError));
            foreach (var trace in steps.SelectMany(s => s.Trace).Where(t => related.Any(id => id == $"script:{t.Scene}/{t.Step.ScriptId}" || id.StartsWith($"script:{t.Scene}/{t.Step.ScriptId}/", StringComparison.Ordinal)))
                .Where(t => t.Step.Status is "blocked" or "error" or "unsupported-continued" or "deferred" or "condition" or "matched").DistinctBy(t => (t.Scene, t.Step.ScriptId, t.Step.NodeId, t.Step.Status)))
                result.Findings.Add(new("recorded-fact", $"{trace.Scene}/{trace.Step.ScriptId}/{trace.Step.NodeId}",
                    $"{trace.Step.Header}: {trace.Step.NodeType}, {trace.Step.Status}: {trace.Step.Message}"));
        }
        return result;
    }
    private static void ExplainCondition(DiagnosticExplanation result, ConditionDefinition condition, DiagnosticCheckpoint? state, DiagnosticRecording? recording, string questId)
    {
        string subject = condition.ConditionId + " " + condition.Type;
        result.Findings.Add(new("exported-fact", subject, JsonSerializer.Serialize(condition)));
        if (state != null)
        {
            if (state.QuestRuntime.TryGetValue(questId, out var questProgress) && questProgress.Objectives.TryGetValue(condition.ConditionId, out var objective))
                result.Findings.Add(new("recorded-fact", subject, "Persisted objective state=" + DiagnosticJson.Serialize(objective)));
            if (!string.IsNullOrEmpty(condition.ItemId))
            {
                long count = state.Inventory.BagGrids.Where(g => g.Id == condition.ItemId).Sum(g => g.Count);
                result.Findings.Add(new("recorded-fact", subject, $"Bag count of {condition.ItemId}={count}; exported target={condition.TargetInt ?? 1}, compareOp={condition.CompareOp ?? 0}. Depot items are separate."));
            }
            if (condition.Type == "CheckPlayerInMap")
                result.Findings.Add(new("recorded-fact", subject, $"Server scene={state.World.SceneName}; expected={condition.SceneId}; pending client-load teleport={state.PendingTeleport}. Server scene alone does not prove client load completion."));
            if (condition.ScriptId.HasValue)
            {
                string scene = condition.SceneId ?? state.World.SceneName;
                if (state.ScriptRuntime.TryGetValue(scene, out var scripts) && scripts.TryGetValue(condition.ScriptId.Value, out var script))
                {
                    result.Findings.Add(new("recorded-fact", subject, "Script state=" + script.State));
                    if (condition.PropertyKey != null && script.Properties.TryGetValue(condition.PropertyKey, out var property))
                        result.Findings.Add(new("recorded-fact", subject, "Property " + condition.PropertyKey + "=" + DiagnosticJson.Serialize(property)));
                }
                else result.Findings.Add(new("unknown", subject, "Script runtime was not present in this checkpoint."));
            }
            if (condition.TargetId.HasValue && condition.PropertyKey != null)
            {
                string scene = condition.SceneId ?? state.World.SceneName;
                if (state.World.InteractivePropertiesByScene.TryGetValue(scene, out var entities) && entities.TryGetValue((ulong)condition.TargetId.Value, out var properties) && properties.TryGetValue(condition.PropertyKey, out var property))
                    result.Findings.Add(new("recorded-fact", subject, "Interactive property=" + DiagnosticJson.Serialize(property)));
                else result.Findings.Add(new("unknown", subject, "Interactive property was not captured; do not substitute a false/zero value."));
            }
        }
        if (!string.IsNullOrEmpty(condition.DialogId) && recording != null)
            result.Findings.Add(new("limitation", subject, "Dialog requirement=" + condition.DialogId + "; inspect retained incoming events and persisted objective state. Missing events before the recording window cannot be inferred."));
        foreach (var child in condition.SubConditions) ExplainCondition(result, child, state, recording, questId);
    }
    public string ToMarkdown()
    {
        var text = new StringBuilder().AppendLine("# Explanation: " + Target).AppendLine();
        text.AppendLine("Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.").AppendLine();
        foreach (var finding in Findings) text.AppendLine(CultureInfo.InvariantCulture, $"- **{finding.Certainty}** [{finding.Subject}]: {finding.Message}");
        text.AppendLine().AppendLine("## Related dependencies").AppendLine();
        foreach (var link in Links) text.AppendLine(CultureInfo.InvariantCulture, $"- {link.From} --{link.Relation}--> {link.To} ({link.Source}; {link.Evidence})");
        return text.ToString();
    }
    public static string RecordingReport(DiagnosticRecording recording, RestorationIndex? index = null, ReplayResult? replay = null)
    {
        var text = new StringBuilder().AppendLine("# Server restoration episode report").AppendLine();
        text.AppendLine("## Recording identity").AppendLine();
        text.AppendLine(CultureInfo.InvariantCulture, $"Session: {recording.Manifest.SessionId}; UID: {recording.Manifest.Uid}; format: {recording.Manifest.Version}.");
        text.AppendLine(CultureInfo.InvariantCulture, $"Server fingerprint: {recording.Manifest.ServerSha256}; assets: {recording.Manifest.AssetSha256.Count}; segments: {recording.Segments.Count}; truncated: {recording.Manifest.Truncated}.");
        var steps = recording.Segments.SelectMany(s => s.Steps).ToList();
        text.AppendLine(CultureInfo.InvariantCulture, $"Recorded logical commands: {steps.Count}; first event: {steps.FirstOrDefault()?.Sequence}; last event: {steps.LastOrDefault()?.Sequence}.");
        text.AppendLine().AppendLine("## Final recorded state and recent changes").AppendLine();
        if (recording.Final != null)
        {
            var final = recording.Final;
            text.AppendLine(CultureInfo.InvariantCulture, $"Scene={final.World.SceneName} (ID={final.SceneId}), position=({final.World.PosX},{final.World.PosY},{final.World.PosZ}), pending teleport={final.PendingTeleport}.");
            text.AppendLine("Processing quests: " + string.Join(", ", final.QuestRuntime.Values.Where(q => q.QuestState == 2).Select(q => q.QuestId)));
        }
        foreach (var change in steps.SelectMany(s => s.StateChanges.Select(c => (Step: s.Sequence, Change: c))).TakeLast(20))
        {
            string value = change.Change.AfterJson ?? "absent";
            if (value.Length > 300) value = value[..300] + "...(see full events.jsonl)";
            text.AppendLine(CultureInfo.InvariantCulture, $"- Event {change.Step}: {change.Change.Path} -> {value}");
        }
        if (steps.Any(s => s.StateChangesTruncated)) text.AppendLine("- Some field-change lists reached their limit; full-state hashes remain available.");
        text.AppendLine().AppendLine("## Recorded failures and boundaries").AppendLine();
        foreach (var step in steps.Where(s => s.HandlerError != null)) text.AppendLine(CultureInfo.InvariantCulture, $"- Event {step.Sequence}: {step.HandlerError}");
        foreach (var group in steps.SelectMany(s => s.Trace).Where(t => t.Step.Status is "blocked" or "error" or "unsupported-continued" or "deferred")
            .GroupBy(t => (t.Scene, t.Step.ScriptId, t.Step.NodeType, t.Step.Status)))
            text.AppendLine(CultureInfo.InvariantCulture, $"- {group.Key.Scene}/{group.Key.ScriptId}: {group.Key.NodeType} [{group.Key.Status}], {group.Count()} retained observations.");
        if (replay != null)
        {
            text.AppendLine().AppendLine("## Replay comparison").AppendLine();
            text.AppendLine(CultureInfo.InvariantCulture, $"Assets compatible: {replay.Compatible}; recorded behavior matches: {replay.Matches}; executed steps: {replay.ExecutedSteps}.");
            foreach (var note in replay.Notes) text.AppendLine("- Note: " + note);
            foreach (var issue in replay.Issues) text.AppendLine("- " + issue);
        }
        text.AppendLine().AppendLine("## Limits and next investigation").AppendLine();
        foreach (var limit in recording.Manifest.Limitations) text.AppendLine("- " + limit);
        text.AppendLine("- A matching replay proves reproduction of recorded server behavior, including bugs; it does not prove original-client correctness.");
        text.AppendLine("- Events outside the retained window, client physics/UI state and unimplemented callbacks cannot be invented. Compare reference traces with provenance when available.");
        if (index != null && recording.Final != null)
            foreach (var quest in recording.Final.QuestRuntime.Values.Where(q => q.QuestState == 2))
                text.AppendLine().Append(Explain(index, "quest:" + quest.QuestId, recording).ToMarkdown());
        return text.ToString();
    }
}
