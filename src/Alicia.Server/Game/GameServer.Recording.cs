using System.Diagnostics;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task DispatchCommandAsync(Stream stream, int cmdId, byte[] bodyBuf, CsHead head,
        string endpoint, SceneInterestManager interest, CancellationToken ct, MergeDispatchTiming? timing = null)
    {
        // Merged frames are captured once as logical subcommands, preserving their original heads.
        // Login is deliberately outside captures: recordings begin after authentication.
        if (cmdId == (int)CmdId.CsMergeMsg)
        {
            await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
            return;
        }
        long queuedAt = Stopwatch.GetTimestamp();
        await interest.CommandGate.WaitAsync(ct);
        if (timing != null) timing.Queue += Stopwatch.GetElapsedTime(queuedAt);
        try
        {
            if (cmdId == (int)CmdId.CsLogin || !interest.IsAuthenticated)
            {
                await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
#if !ALICIA_PUBLIC
                if (_diagnosticsEnabled && cmdId == (int)CmdId.CsLogin && (interest.Recorder.StepCount > 0 || interest.Recorder.StoppedStepCount > 0))
                    interest.Recorder.Discontinue("Re-authentication boundary; preceding episode events were discarded.");
#endif
                return;
            }
            var step = NewDiagnosticStep("packet");
#if !ALICIA_PUBLIC
            step.CommandId = cmdId;
            if (_diagnosticsEnabled)
            {
                using var headBytes = new MemoryStream();
                Serializer.Serialize(headBytes, head);
                step.HeaderBase64 = Convert.ToBase64String(headBytes.ToArray());
                step.BodyBase64 = Convert.ToBase64String(bodyBuf);
            }
#endif
            await ExecuteCapturedAsync(interest, step,
                async () => { await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct); return null; },
                timing);
        }
        finally { interest.CommandGate.Release(); }
    }

#if ALICIA_PUBLIC
    private static DiagnosticStep NewDiagnosticStep(string kind)
        => new() { UtcTime = DateTimeOffset.UtcNow, RandomSeed = Random.Shared.Next() };

    private static async Task<string?> ExecuteCapturedAsync(SceneInterestManager interest, DiagnosticStep step,
        Func<Task<string?>> handler, MergeDispatchTiming? timing = null)
    {
        using var execution = new DiagnosticExecution(step);
        return await handler();
    }
#else
    private DiagnosticStep NewDiagnosticStep(string kind) => new()
    {
        Kind = kind, UtcTime = DateTimeOffset.UtcNow, RandomSeed = Random.Shared.Next(),
        NotifySequenceBefore = _serverNotifySeqId, GmCounterBefore = _gmSpawnEntityCounter
    };

    private async Task<string?> ExecuteCapturedAsync(SceneInterestManager interest, DiagnosticStep step,
        Func<Task<string?>> handler, MergeDispatchTiming? timing = null)
    {
        using var execution = new DiagnosticExecution(step);
        if (!_diagnosticsEnabled)
            return await handler();

        long traceGeneration = interest.LevelScripts.TraceGeneration;
        var recent = interest.LevelScripts.RecentExecutionTrace;
        long traceBefore = recent.Count > 0 ? recent[^1].Sequence : 0;
        long started = Stopwatch.GetTimestamp();
        bool capturing;
        try { capturing = interest.Recorder.Begin(interest, step); }
        catch (Exception ex) { interest.Recorder.Fail(ex.Message); capturing = false; OnLog?.Invoke("WARN", "Diagnostics", ex.Message); }
        long handling = Stopwatch.GetTimestamp();
        try
        {
            step.Result = await handler();
            return step.Result;
        }
        catch (Exception ex)
        {
            step.HandlerError = ex.GetType().Name + ": " + ex.Message;
            throw;
        }
        finally
        {
            long recording = Stopwatch.GetTimestamp();
            if (capturing)
            {
                try
                {
                    step.Trace = interest.LevelScripts.RecentExecutionTrace.Where(t => interest.LevelScripts.TraceGeneration != traceGeneration || t.Sequence > traceBefore).ToList();
                    interest.Recorder.End(interest, step);
                }
                catch (Exception ex) { interest.Recorder.Fail(ex.Message); OnLog?.Invoke("WARN", "Diagnostics", ex.Message); }
            }
            if (timing != null || capturing)
            {
                long finished = Stopwatch.GetTimestamp();
                var handlerTime = Stopwatch.GetElapsedTime(handling, recording);
                var captureTime = Stopwatch.GetElapsedTime(started, handling) + Stopwatch.GetElapsedTime(recording, finished);
                if (timing != null)
                {
                    timing.Handlers += handlerTime;
                    timing.Recording += captureTime;
                    if (handlerTime + captureTime > timing.Slowest)
                    {
                        timing.Slowest = handlerTime + captureTime;
                        timing.SlowestCommand = step.CommandId;
                    }
                }
                if (capturing && interest.Recorder.PauseExpensiveAutomaticCapture(timing?.Recording ?? captureTime))
                    OnLog?.Invoke("WARN", "Diagnostics", "Automatic full-state capture paused for this session after slow recording. Packet logs remain enabled. Use diag start for a full recording.");
            }
        }
    }
#endif

    private sealed class MergeDispatchTiming
    {
        public TimeSpan Queue { get; set; }
        public TimeSpan Handlers { get; set; }
        public TimeSpan Recording { get; set; }
        public TimeSpan Slowest { get; set; }
        public int SlowestCommand { get; set; }
    }
}
