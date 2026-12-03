using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Alicia.Core.Network;

namespace Alicia.Core.Server;

public enum BackupSlotKind { Manual, Auto }

/// <summary>Serializable DTO for a backup slot shared between Server, Core, and App.</summary>
public sealed class BackupSlotInfo
{
    public string Uid          { get; set; } = string.Empty;
    public string SlotName     { get; set; } = string.Empty;
    public string Label        { get; set; } = string.Empty;
    public string SceneHint    { get; set; } = string.Empty;
    public string PositionHint { get; set; } = string.Empty;
    public string MissionHint  { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public BackupSlotKind Kind { get; set; }
    public bool IsPinned { get; set; }
    public string Note { get; set; } = string.Empty;
    public string AgeText      { get; set; } = string.Empty;
}

public interface IServerHost : IDisposable
{
    event Action<string, string, string>? OnLog;
    event Action<int>? OnPlayerCountChanged;
    event Action<PacketSniffItem>? OnPacketSniffed;

    bool IsRunning { get; }
    void Start(int configPort, int gamePort);

    Task<string> ExecuteGmCommandAsync(string command);

    // ── Save / Backup API ────────────────────────────────────────────────────
    string GetActiveUid();
    string CreateBackup(string uid, string slotName);
    Task<string> RestoreBackupAsync(string uid, string slotName);
    string DeleteBackup(string uid, string slotName);
    List<BackupSlotInfo> ListBackups(string uid);

    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords")]
    void Stop();
}
