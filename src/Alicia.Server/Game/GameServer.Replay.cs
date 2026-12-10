using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    /// <summary>Offline execution: no listening socket, no active sessions, and a fresh async-local save root.</summary>
    public async Task<ReplayResult> ReplayAsync(DiagnosticRecording recording, bool allowAssetMismatch = false, CancellationToken ct = default)
    {
        if (IsRunning || !_sessions.IsEmpty) throw new InvalidOperationException("Replay requires a separate offline GameServer instance.");
        if (_diagnosticAssetHashes.Count == 0) InitializeDiagnosticAssets();
        var result = new ReplayResult
        { EngineFingerprintMatches = BuildDiagnosticManifest(recording.Manifest.Uid).ServerSha256 == recording.Manifest.ServerSha256 };
        if (!result.EngineFingerprintMatches) result.Notes.Add("Server build differs from the recorded build; this may be an intentional fix comparison.");
        if (recording.Manifest.Truncated) result.Notes.Add("Only the retained window is replayed; earlier events were evicted.");
        if (recording.Manifest.Version != 1 || recording.Segments.Count == 0)
        { result.Issues.Add("Unsupported version or empty recording: no replayable checkpoint/events."); return result; }
        bool sameAssets = recording.Manifest.AssetSha256.Count == _diagnosticAssetHashes.Count &&
            recording.Manifest.AssetSha256.All(kv => _diagnosticAssetHashes.GetValueOrDefault(kv.Key) == kv.Value);
        result.Compatible = sameAssets;
        if (!sameAssets && !allowAssetMismatch)
        { result.Issues.Add("Asset fingerprints differ. Use the explicit allow-assets option only for intentional migration experiments."); return result; }
        string sandboxParent = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "AliciaReplay"));
        string sandbox = Path.Combine(sandboxParent, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sandbox);
        using var saveRoot = PlayerSaveManager.UseIsolatedRoot(sandbox);
        try
        {
            var interest = new SceneInterestManager();
            var firstStep = recording.Segments.SelectMany(s => s.Steps).FirstOrDefault();
            using (var restoreClock = new DiagnosticExecution(firstStep ?? new() { UtcTime = DateTimeOffset.UnixEpoch }))
                interest.RestoreDiagnosticCheckpoint(recording.Manifest.Uid, recording.Segments[0].Initial, _tables);
                interest.ConfigureDungeonVariant(_levelData.GetScene(interest.CurrentScene), _tables);
            if (_levelData.GetScene(interest.CurrentScene) is { } populationScene)
            {
                interest.RefreshPopulation(populationScene, _tables.Population, _tables.Missions, stream: false);
                interest.Visibility.DiscardLegacyQuestAreaReveals(populationScene);
                interest.RefreshQuestDemands(populationScene, _questSync.CollectQuestDemands(interest.CurrentScene, populationScene, interest), stream: false);
                if (interest.Visibility.HasSwept)
                    interest.Visibility.RestoreStreamingDependencies(populationScene);
            }
            JsonNode? expectedState = JsonSerializer.SerializeToNode(recording.Segments[0].Initial, DiagnosticJson.Options);
            foreach (var expected in recording.Segments.SelectMany(s => s.Steps))
            {
                ct.ThrowIfCancellationRequested();
                var actual = new DiagnosticStep
                {
                    Sequence = expected.Sequence, UtcTime = expected.UtcTime, RandomSeed = expected.RandomSeed,
                    Kind = expected.Kind, CommandId = expected.CommandId, GmCommand = expected.GmCommand,
                    HeaderBase64 = expected.HeaderBase64, BodyBase64 = expected.BodyBase64,
                    NotifySequenceBefore = expected.NotifySequenceBefore, GmCounterBefore = expected.GmCounterBefore
                };
                _serverNotifySeqId = expected.NotifySequenceBefore; _gmSpawnEntityCounter = expected.GmCounterBefore;
                long traceGeneration = interest.LevelScripts.TraceGeneration;
                var recent = interest.LevelScripts.RecentExecutionTrace;
                long beforeTrace = recent.Count == 0 ? 0 : recent[^1].Sequence;
                var stateBefore = JsonSerializer.SerializeToElement(interest.CaptureDiagnosticCheckpoint(), DiagnosticJson.Options);
                using var execution = new DiagnosticExecution(actual);
                using var sink = new MemoryStream();
                try
                {
                    if (expected.Kind == "packet")
                    {
                        if (expected.CommandId is (int)CmdId.CsLogin or (int)CmdId.CsMergeMsg)
                            throw new InvalidDataException("Recordings must contain authenticated flattened commands, not login/merge envelopes.");
                        using var headStream = new MemoryStream(Convert.FromBase64String(expected.HeaderBase64));
                        var head = Serializer.Deserialize<CsHead>(headStream);
                        if (head.MsgId != expected.CommandId) throw new InvalidDataException("Command/head mismatch.");
                        await DispatchCommandCoreAsync(sink, expected.CommandId, Convert.FromBase64String(expected.BodyBase64), head, "replay", interest, ct);
                    }
                    else if (expected.Kind == "gm")
                    {
                        string op = expected.GmCommand.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
                        if (!new[] { "tp", "give", "level", "setlevel", "heal", "spawn", "unlock", "quest", "prologue", "freeroam", "save" }.Contains(op, StringComparer.OrdinalIgnoreCase))
                            throw new InvalidOperationException("GM operation cannot run in an isolated replay: " + op);
                        actual.Result = await ExecuteSessionGmCoreAsync(sink, interest, "replay", expected.GmCommand, ct);
                    }
                    else if (expected.Kind == "timer")
                    {
                        await DrainGameplayTimersAsync(CreateContext(sink, interest, ct, "replay"));
                    }
                    else throw new InvalidDataException("Unknown event kind: " + expected.Kind);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                { actual.HandlerError = ex.GetType().Name + ": " + ex.Message; }
                actual.Trace = interest.LevelScripts.RecentExecutionTrace.Where(t => interest.LevelScripts.TraceGeneration != traceGeneration || t.Sequence > beforeTrace).ToList();
                var checkpoint = interest.CaptureDiagnosticCheckpoint();
                var stateAfter = JsonSerializer.SerializeToElement(checkpoint, DiagnosticJson.Options);
                actual.StateSha256 = DiagnosticStateDiff.Hash(stateAfter);
                actual.StateChanges = DiagnosticStateDiff.Compare(stateBefore, stateAfter, out bool truncated);
                actual.StateChangesTruncated = truncated;
                expectedState = expected.StateChangesTruncated ? null : expectedState == null ? null : DiagnosticStateDiff.Apply(expectedState, expected.StateChanges);
                result.Actual.Add(actual); result.ExecutedSteps++;
                if (!actual.OutgoingFramesBase64.SequenceEqual(expected.OutgoingFramesBase64))
                {
                    var reference = new ReferenceTrace { Provenance = "Recorded Alicia output", Scope = "One event", Packets = expected.OutgoingFramesBase64.Select(f => new ReferencePacket("OUT", f)).ToList() };
                    var observed = new ReferenceTrace { Provenance = "Replay output", Scope = "One event", Packets = actual.OutgoingFramesBase64.Select(f => new ReferencePacket("OUT", f)).ToList() };
                    foreach (string issue in ReferenceTrace.Compare(reference, observed)) result.Issues.Add($"Event {expected.Sequence}: {issue}");
                }
                if (actual.StateSha256 != expected.StateSha256)
                {
                    result.Issues.Add($"Event {expected.Sequence}: server state differs.");
                    if (expectedState != null && DiagnosticStateDiff.Hash(JsonSerializer.SerializeToElement(expectedState)) == expected.StateSha256)
                    {
                        var differences = DiagnosticStateDiff.Compare(JsonSerializer.SerializeToElement(expectedState), stateAfter, out _, 5);
                        foreach (var diff in differences) result.Issues.Add($"  {diff.Path}: expected {diff.BeforeJson ?? "absent"}, actual {diff.AfterJson ?? "absent"}");
                    }
                    else result.Issues.Add("  Complete expected field-level state is unavailable (legacy/truncated changes).");
                }
                if (actual.HandlerError != expected.HandlerError) result.Issues.Add($"Event {expected.Sequence}: handler outcome differs ({actual.HandlerError ?? "no error"}).");
            }
            result.FinalState = interest.CaptureDiagnosticCheckpoint();
            result.Matches = result.Issues.Count == 0;
            return result;
        }
        finally
        {
            string resolved = Path.GetFullPath(sandbox);
            if (resolved.StartsWith(sandboxParent + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                Directory.Delete(resolved, recursive: true);
        }
    }
}
