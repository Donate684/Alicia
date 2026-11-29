namespace Alicia.Server.Game;

public sealed record SceneScriptTraceEntry(long Sequence, string Scene, ScriptTraceEntry Step);

public sealed partial class LevelScriptManager
{
    private readonly Queue<SceneScriptTraceEntry> _recentTrace = new();
    private long _traceSequence;
    public long TraceGeneration { get; private set; }

    public IReadOnlyList<SceneScriptTraceEntry> RecentExecutionTrace
    {
        get { lock (_recentTrace) return _recentTrace.ToArray(); }
    }

    public void RecordExecutionTrace(string sceneName, ScriptExecutionOutput effects)
    {
        lock (_recentTrace)
        {
            foreach (var entry in effects.Trace)
            {
                _recentTrace.Enqueue(new(++_traceSequence, sceneName, entry));
                while (_recentTrace.Count > 512) _recentTrace.Dequeue();
            }
        }
    }

    private void ClearExecutionTrace()
    {
        lock (_recentTrace)
        {
            _recentTrace.Clear();
            _traceSequence = 0;
            TraceGeneration++;
        }
    }
}
