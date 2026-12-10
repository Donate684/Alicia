using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Server;
using Alicia.Server.Config;
using Alicia.Server.Game;

namespace Alicia.Server;

public class ServerHost : IServerHost
{
    private readonly ConfigServer _config = new();
    private readonly GameServer _game;

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
#if ALICIA_PUBLIC
    event Action<PacketSniffItem>? IServerHost.OnPacketSniffed { add { } remove { } }
#else
    public event Action<PacketSniffItem>? OnPacketSniffed;
#endif

    public bool IsRunning { get; private set; }

    public ServerHost() : this(diagnosticsEnabled: true) { }

    public ServerHost(bool diagnosticsEnabled)
    {
        _game = new GameServer(diagnosticsEnabled);
#if !ALICIA_PUBLIC
        if (diagnosticsEnabled)
        {
            _config.DebugStateProvider = _game.GetDebugStateJson;
            _game.OnPacketSniffed += item => OnPacketSniffed?.Invoke(item);
        }
#endif
        _config.OnLog += (level, src, msg) => OnLog?.Invoke(level, src, msg);
        _game.OnLog += (level, src, msg) => OnLog?.Invoke(level, src, msg);
        _game.OnPlayerCountChanged += count => OnPlayerCountChanged?.Invoke(count);
    }

    public void Start(int configPort, int gamePort)
    {
        _config.Start(configPort);
        _game.Start(gamePort);
        IsRunning = true;
    }

    public Task<string> ExecuteGmCommandAsync(string command) =>
        _game.ExecuteGmCommandAsync(command);

    // ── Save / Backup API ────────────────────────────────────────────────────

    public string GetActiveUid() => _game.GetActiveUid();

    public string CreateBackup(string uid, string slotName)
    {
        string targetUid = string.IsNullOrWhiteSpace(uid) ? _game.GetActiveUid() : uid;
        if (!_game.FlushPlayerState(targetUid))
            return $"ERROR: Could not flush the active profile '{targetUid}'.";
        return SaveBackupManager.CreateBackup(targetUid, slotName);
    }

    public Task<string> RestoreBackupAsync(string uid, string slotName)
    {
        string targetUid = string.IsNullOrWhiteSpace(uid) ? _game.GetActiveUid() : uid;
        return _game.RestoreBackupAndReloadAsync(targetUid, slotName);
    }

    public string DeleteBackup(string uid, string slotName)
    {
        string targetUid = string.IsNullOrWhiteSpace(uid) ? _game.GetActiveUid() : uid;
        return SaveBackupManager.DeleteBackup(targetUid, slotName);
    }

    public List<BackupSlotInfo> ListBackups(string uid)
    {
        string targetUid = string.IsNullOrWhiteSpace(uid) ? _game.GetActiveUid() : uid;
        return SaveBackupManager.ListBackups(targetUid);
    }

    // ── Lifecycle ─────────────────────────────────────────────────────────────

    public void Stop()
    {
        _config.Stop();
        _game.Stop();
        IsRunning = false;
    }

    public void Dispose()
    {
        Stop();
        GC.SuppressFinalize(this);
    }
}
