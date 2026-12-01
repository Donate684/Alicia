using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{
    internal void CaptureDiagnosticRuntime(DiagnosticCheckpoint checkpoint)
    {
        checkpoint.ScriptRuntime = _byScene.ToDictionary(x => x.Key, x => new Dictionary<int, ScriptRuntimeState>(x.Value));
        checkpoint.PendingScriptContinuations = Continuations.CaptureForCheckpoint();
    }

    internal void RestoreDiagnosticRuntime(DiagnosticCheckpoint checkpoint)
    {
        _byScene.Clear();
        foreach (var (scene, scripts) in checkpoint.ScriptRuntime) _byScene[scene] = scripts;
        Continuations.RestoreFromCheckpoint(checkpoint.PendingScriptContinuations);
        ClearExecutionTrace();
    }
}
