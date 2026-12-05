namespace Alicia.Server.Game;

public sealed record ScriptLocalValue(
    string Kind,
    string? StringValue = null,
    long? IntValue = null,
    ulong? EntityIdValue = null,
    bool? BoolValue = null);

public sealed record PendingScriptContinuation(
    string SceneName,
    int ScriptId,
    int NextActionId,
    long DueUtcMs,
    string HeaderKind,
    Dictionary<string, ScriptLocalValue>? HeaderLocals = null,
    int WaitNodeId = -1,
    int RemainingSteps = 128);

/// <summary>
/// Bounded, deterministic scheduler of deferred LevelScript continuations (long waits and reviewed short waits),
/// keyed by DiagnosticExecution.UtcNow timestamps and preserved in diagnostic checkpoints.
/// </summary>
public sealed class LevelScriptScheduler
{
    public const int MaxPendingPerSession = 128;

    private readonly List<PendingScriptContinuation> _pending = [];
    private readonly Lock _lock = new();

    public IReadOnlyList<PendingScriptContinuation> Snapshot
    {
        get { lock (_lock) return [.. _pending]; }
    }

    public int Count
    {
        get { lock (_lock) return _pending.Count; }
    }

    public void EnqueueRange(IEnumerable<PendingScriptContinuation> items)
    {
        lock (_lock)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrEmpty(item.SceneName) || item.NextActionId < 0 || item.RemainingSteps <= 0)
                    continue;

                int existing = _pending.FindIndex(p =>
                    string.Equals(p.SceneName, item.SceneName, StringComparison.OrdinalIgnoreCase) &&
                    p.ScriptId == item.ScriptId &&
                    p.NextActionId == item.NextActionId &&
                    p.WaitNodeId == item.WaitNodeId);
                if (existing >= 0)
                {
                    _pending[existing] = item;
                    continue;
                }

                if (_pending.Count >= MaxPendingPerSession)
                    continue;

                _pending.Add(item);
            }
        }
    }

    public bool HasDue(string sceneName, long utcNowMs)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
        lock (_lock)
        {
            foreach (var item in _pending)
            {
                if (item.DueUtcMs <= utcNowMs &&
                    string.Equals(item.SceneName, sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public List<PendingScriptContinuation> TakeDue(string sceneName, long utcNowMs)
    {
        var due = new List<PendingScriptContinuation>();
        if (string.IsNullOrEmpty(sceneName)) return due;
        lock (_lock)
        {
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                var item = _pending[i];
                if (item.DueUtcMs <= utcNowMs &&
                    string.Equals(item.SceneName, sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    due.Add(item);
                    _pending.RemoveAt(i);
                }
            }
        }
        due.Sort(static (a, b) =>
        {
            int c = a.DueUtcMs.CompareTo(b.DueUtcMs);
            if (c != 0) return c;
            c = a.ScriptId.CompareTo(b.ScriptId);
            if (c != 0) return c;
            c = a.WaitNodeId.CompareTo(b.WaitNodeId);
            return c != 0 ? c : a.NextActionId.CompareTo(b.NextActionId);
        });
        return due;
    }

    public void CancelScene(string sceneName)
    {
        lock (_lock)
            _pending.RemoveAll(p => string.Equals(p.SceneName, sceneName, StringComparison.OrdinalIgnoreCase));
    }

    public void CancelOtherScenes(string activeSceneName)
    {
        lock (_lock)
            _pending.RemoveAll(p => !string.Equals(p.SceneName, activeSceneName, StringComparison.OrdinalIgnoreCase));
    }

    public void CancelScript(string sceneName, int scriptId)
    {
        lock (_lock)
            _pending.RemoveAll(p =>
                p.ScriptId == scriptId &&
                string.Equals(p.SceneName, sceneName, StringComparison.OrdinalIgnoreCase));
    }

    public void Clear()
    {
        lock (_lock) _pending.Clear();
    }

    public List<PendingScriptContinuation>? CaptureForCheckpoint()
    {
        lock (_lock)
            return _pending.Count == 0 ? null : [.. _pending];
    }

    public void RestoreFromCheckpoint(List<PendingScriptContinuation>? items)
    {
        lock (_lock)
        {
            _pending.Clear();
            if (items != null) _pending.AddRange(items);
        }
    }
}
