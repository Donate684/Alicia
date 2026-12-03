using Alicia.Core.Server;

namespace Alicia.Server.Data;

/// <summary>Captures an already committed archive and writes rotating slots outside the command gate.</summary>
internal sealed class AutomaticSaveCheckpoints
{
    private const int Capacity = 16;
    private readonly object _gate = new();
    private readonly Queue<Request> _requests = new();
    private Task? _worker;
    private sealed record Request(string Uid, string DataDirectory, byte[] Snapshot, string Note, Action<string> Log);

    public void Queue(string uid, string note, Action<string> logError)
    {
        try
        {
            lock (_gate)
            {
                if (_requests.Count >= Capacity)
                {
                    logError("Automatic checkpoint queue is full.");
                    return;
                }

                var snapshot = PlayerSaveManager.CaptureCommittedCheckpoint(uid);
                if (snapshot == null) return;
                _requests.Enqueue(new(uid, SaveBackupManager.GetAliciaDataDir(), snapshot, note, logError));
                _worker ??= Task.Run(WriteQueue);
            }
        }
        catch (Exception ex)
        {
            logError($"Could not capture automatic checkpoint: {ex.Message}");
        }
    }

    private void WriteQueue()
    {
        while (true)
        {
            Request request;
            lock (_gate)
            {
                if (!_requests.TryDequeue(out request!))
                {
                    _worker = null;
                    return;
                }
            }

            using var root = SaveBackupManager.UseIsolatedRoot(request.DataDirectory);
            string result = SaveBackupManager.WriteAutomaticBackup(request.Uid, request.Snapshot, request.Note);
            if (result.StartsWith("ERROR:", StringComparison.Ordinal))
                request.Log(result);
        }
    }

    public void Drain()
    {
        Task? worker;
        lock (_gate) worker = _worker;
        worker?.GetAwaiter().GetResult();
    }
}
