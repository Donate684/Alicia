using Alicia.Core.Server;
using System.Security.Cryptography;

namespace Alicia.Server.Data;

/// <summary>Captures an already committed archive and writes rotating slots outside the command gate.</summary>
internal sealed class AutomaticSaveCheckpoints
{
    internal const long IntervalMs = 300_000;
    private const int Capacity = 16;
    private readonly object _gate = new();
    private readonly Queue<Request> _requests = new();
    private Task? _worker;
    private sealed record Request(string Uid, string DataDirectory, byte[] Snapshot, string Note, Action<string> Log, Action? OnSuccess);

    internal sealed class Schedule
    {
        public long NextSaveAt { get; set; }
        public byte[]? BackupHash;
    }

    internal static Schedule StartSchedule(string uid, long now, Action<string> logError)
    {
        var schedule = new Schedule { NextSaveAt = now + IntervalMs };
        try
        {
            if (PlayerSaveManager.CaptureCommittedCheckpoint(uid) is { } snapshot)
                schedule.BackupHash = SHA256.HashData(snapshot);
        }
        catch (Exception ex)
        {
            logError($"Could not read autosave baseline: {ex.Message}");
        }
        return schedule;
    }

    // The live timer holds the same command gate as disconnect and restore.
    internal void SaveIfDue(string uid, Schedule schedule, long now, Action<string> logError)
    {
        if (now < schedule.NextSaveAt) return;
        if (!PlayerSaveManager.FlushPassiveUpdates(uid))
        {
            schedule.NextSaveAt = now + 15_000;
            logError($"Could not autosave profile '{uid}'. Will retry.");
            return;
        }

        schedule.NextSaveAt = now + IntervalMs;
        try
        {
            if (PlayerSaveManager.CaptureCommittedCheckpoint(uid) is not { } snapshot) return;
            var hash = SHA256.HashData(snapshot);
            if (Volatile.Read(ref schedule.BackupHash) is { } previous && previous.AsSpan().SequenceEqual(hash))
                return;

            Queue(uid, "Five-minute autosave", logError, snapshot, () => Volatile.Write(ref schedule.BackupHash, hash));
        }
        catch (Exception ex)
        {
            logError($"Could not back up autosaved profile '{uid}': {ex.Message}");
        }
    }

    public void Queue(string uid, string note, Action<string> logError, byte[]? snapshot = null, Action? onSuccess = null)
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

                snapshot ??= PlayerSaveManager.CaptureCommittedCheckpoint(uid);
                if (snapshot == null) return;
                _requests.Enqueue(new(uid, SaveBackupManager.GetAliciaDataDir(), snapshot, note, logError, onSuccess));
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
            else
                request.OnSuccess?.Invoke();
        }
    }

    public void Drain()
    {
        Task? worker;
        lock (_gate) worker = _worker;
        worker?.GetAwaiter().GetResult();
    }
}
