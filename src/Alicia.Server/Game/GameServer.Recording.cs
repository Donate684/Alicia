using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task DispatchCommandAsync(Stream stream, int cmdId, byte[] bodyBuf, CsHead head,
        string endpoint, SceneInterestManager interest, CancellationToken ct)
    {
        // Merged frames are captured once as logical subcommands, preserving their original heads.
        // Login is deliberately outside captures: recordings begin after authentication.
        if (cmdId == (int)CmdId.CsMergeMsg)
        {
            await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
            return;
        }
        await interest.CommandGate.WaitAsync(ct);
        try
        {
            if (cmdId == (int)CmdId.CsLogin || !interest.IsAuthenticated)
            {
                await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
                if (cmdId == (int)CmdId.CsLogin && (interest.Recorder.StepCount > 0 || interest.Recorder.StoppedStepCount > 0))
                    interest.Recorder.Discontinue("Re-authentication boundary; preceding episode events were discarded.");
                return;
            }
            using var headBytes = new MemoryStream(); Serializer.Serialize(headBytes, head);
            var step = NewDiagnosticStep("packet");
            step.CommandId = cmdId; step.HeaderBase64 = Convert.ToBase64String(headBytes.ToArray());
            step.BodyBase64 = Convert.ToBase64String(bodyBuf);
            await ExecuteCapturedAsync(interest, step,
                async () => { await DispatchCommandCoreAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct); return null; });
        }
        finally { interest.CommandGate.Release(); }
    }

    private DiagnosticStep NewDiagnosticStep(string kind) => new()
    {
        Kind = kind, UtcTime = DateTimeOffset.UtcNow, RandomSeed = Random.Shared.Next(),
        NotifySequenceBefore = _serverNotifySeqId, GmCounterBefore = _gmSpawnEntityCounter
    };

    private async Task<string?> ExecuteCapturedAsync(SceneInterestManager interest, DiagnosticStep step, Func<Task<string?>> handler)
    {
        long traceGeneration = interest.LevelScripts.TraceGeneration;
        var recent = interest.LevelScripts.RecentExecutionTrace;
        long traceBefore = recent.Count > 0 ? recent[^1].Sequence : 0;
        using var execution = new DiagnosticExecution(step);
        bool capturing;
        try { capturing = interest.Recorder.Begin(interest, step); }
        catch (Exception ex) { interest.Recorder.Fail(ex.Message); capturing = false; OnLog?.Invoke("WARN", "Diagnostics", ex.Message); }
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
            if (capturing)
            {
                try
                {
                    step.Trace = interest.LevelScripts.RecentExecutionTrace.Where(t => interest.LevelScripts.TraceGeneration != traceGeneration || t.Sequence > traceBefore).ToList();
                    interest.Recorder.End(interest, step);
                }
                catch (Exception ex) { interest.Recorder.Fail(ex.Message); OnLog?.Invoke("WARN", "Diagnostics", ex.Message); }
            }
        }
    }
}
