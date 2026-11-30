using System.Text.Json;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public sealed class DiagnosticScenario
{
    public int Version { get; set; } = 1;
    public string Label { get; set; } = "";
    public string RecordingFile { get; set; } = "";
    public string RecordingSha256 { get; set; } = "";
    public bool RequireExactReplay { get; set; } = true;
    public bool AllowAssetMismatch { get; set; }
    public string? ExpectedScene { get; set; }
    public Dictionary<string, int> ExpectedQuestStates { get; set; } = [];
    public Dictionary<string, long> BagAtLeast { get; set; } = [];
    public List<int> RequiredOutgoingCommands { get; set; } = [];
    public Dictionary<string, string> ExpectedStatePointers { get; set; } = [];
    public Dictionary<int, int> ExpectedFirstOutgoingCommands { get; set; } = [];

    public static DiagnosticScenario FromRecording(string path, DiagnosticRecording recording, string label) => new()
    {
        Label = label, RecordingFile = Path.GetFileName(path), RecordingSha256 = DiagnosticJson.Hash(File.ReadAllBytes(path)),
        ExpectedScene = recording.Final?.World.SceneName,
        ExpectedQuestStates = recording.Final?.QuestRuntime.ToDictionary(p => p.Key, p => p.Value.QuestState) ?? [],
        BagAtLeast = recording.Final?.Inventory.BagGrids.GroupBy(g => g.Id).ToDictionary(g => g.Key, g => g.Sum(v => v.Count)) ?? [],
        RequiredOutgoingCommands = recording.Segments.SelectMany(s => s.Steps).SelectMany(s => s.OutgoingFramesBase64)
            .Select(f => ReferenceTrace.Decode(f).Head.MsgId).Distinct().ToList()
    };
    public async Task<List<string>> RunAsync(string scenarioFile, CancellationToken ct = default)
    {
        if (Version != 1 || string.IsNullOrWhiteSpace(Label)) throw new InvalidDataException("Scenario version/label is invalid.");
        string recordingPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(scenarioFile))!, RecordingFile));
        if (DiagnosticJson.Hash(File.ReadAllBytes(recordingPath)) != RecordingSha256) throw new InvalidDataException("Scenario recording fingerprint differs.");
        var recording = DiagnosticBundle.Read(recordingPath);
        using var server = new GameServer(); var result = await server.ReplayAsync(recording, allowAssetMismatch: AllowAssetMismatch, ct: ct);
        var failures = new List<string>();
        if (RequireExactReplay) failures.AddRange(result.Issues);
        if (result.FinalState == null)
        {
            failures.AddRange(result.Issues);
            failures.Add("Replay did not produce a final state."); return failures;
        }
        if (ExpectedScene != null && ExpectedScene != result.FinalState.World.SceneName) failures.Add("Final scene differs: " + result.FinalState.World.SceneName);
        foreach (var (quest, state) in ExpectedQuestStates)
            if (result.FinalState.QuestRuntime.GetValueOrDefault(quest)?.QuestState != state) failures.Add("Quest state differs: " + quest);
        foreach (var (item, count) in BagAtLeast)
            if (result.FinalState.Inventory.BagGrids.Where(g => g.Id == item).Sum(g => g.Count) < count) failures.Add("Bag requirement unmet: " + item);
        var stateElement = JsonSerializer.SerializeToElement(result.FinalState, DiagnosticJson.Options);
        foreach (var (pointer, expected) in ExpectedStatePointers)
        {
            if (!DiagnosticStateDiff.TryRead(stateElement, pointer, out var observed)) failures.Add("State pointer missing: " + pointer);
            else using (var expectedJson = JsonDocument.Parse(expected))
                if (DiagnosticJson.Canonical(observed) != DiagnosticJson.Canonical(expectedJson.RootElement)) failures.Add("State assertion differs: " + pointer);
        }
        var outgoing = result.Actual.SelectMany(s => s.OutgoingFramesBase64).Select(f => ReferenceTrace.Decode(f).Head.MsgId).ToHashSet();
        foreach (int command in RequiredOutgoingCommands) if (!outgoing.Contains(command)) failures.Add("Missing outgoing command: " + command);
        foreach (var (input, response) in ExpectedFirstOutgoingCommands)
        {
            var steps = result.Actual.Where(s => s.Kind == "packet" && s.CommandId == input).ToList();
            if (steps.Count == 0) failures.Add("Missing input for first-response assertion: " + input);
            foreach (var step in steps)
                if (step.OutgoingFramesBase64.Count == 0 || ReferenceTrace.Decode(step.OutgoingFramesBase64[0]).Head.MsgId != response)
                    failures.Add($"Event {step.Sequence}: input {input} must send {response} before its effects.");
        }
        return failures;
    }
}
