using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alicia.App.Services;
using Alicia.Core.Server;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

/// <summary>
/// ViewModel for the Save Manager tab (tab index 6).
/// Works both offline (directly via SaveBackupManager in Alicia.Core) and online
/// (flushing live memory &amp; reloading active sessions via IServerHost).
/// </summary>
public partial class SaveManagerViewModel : ObservableObject
{
    private readonly DynamicServerManager _serverManager;
    private readonly Action<string, string, string> _log;
    private bool _suppressUidRefresh;

    public ObservableCollection<string> AvailableUids { get; } = [];
    public ObservableCollection<BackupSlotViewModel> Slots { get; } = [];

    [ObservableProperty]
    private string _selectedUid = "default";

    [ObservableProperty]
    private BackupSlotViewModel? _selectedSlot;

    [ObservableProperty]
    private string _newSlotName = string.Empty;

    [ObservableProperty]
    private string _liveSaveSummary = "No live save detected yet.";

    [ObservableProperty]
    private string _masterSlotSummary = "Master backup: not created yet";

    [ObservableProperty]
    private bool _hasMasterBackup;

    [ObservableProperty]
    private string _statusMessage = "Ready.";

    [ObservableProperty]
    private bool _statusIsError;

    [ObservableProperty]
    private bool _isBusy;

    public SaveManagerViewModel(DynamicServerManager serverManager, Action<string, string, string> log)
    {
        _serverManager = serverManager;
        _log = log;
    }

    partial void OnSelectedUidChanged(string value)
    {
        if (_suppressUidRefresh || string.IsNullOrWhiteSpace(value))
            return;
        RefreshSlotsForCurrentUid();
    }

    // ── Master Backup (1-click) ──────────────────────────────────────────────

    [RelayCommand]
    private async Task MasterBackupAsync()
    {
        string uid = ResolveTargetUid();
        await RunBackupOpAsync($"Saving master backup for '{uid}'…", () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return Task.FromResult(host.CreateBackup(uid, SaveBackupManager.MasterSlotName));

            return Task.FromResult(SaveBackupManager.CreateBackup(uid, SaveBackupManager.MasterSlotName));
        });
    }

    [RelayCommand]
    private async Task RestoreMasterAsync()
    {
        string uid = ResolveTargetUid();
        await RestoreInternalAsync(uid, SaveBackupManager.MasterSlotName);
    }

    // ── Named / Quick Snapshots ──────────────────────────────────────────────

    [RelayCommand]
    private async Task QuickSnapshotAsync()
    {
        string uid = ResolveTargetUid();
        string slotName = $"snap_{DateTime.Now:yyyyMMdd_HHmmss}";
        await RunBackupOpAsync($"Creating snapshot '{slotName}'…", () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return Task.FromResult(host.CreateBackup(uid, slotName));

            return Task.FromResult(SaveBackupManager.CreateBackup(uid, slotName));
        });
    }

    [RelayCommand]
    private async Task CreateBackupAsync()
    {
        string uid = ResolveTargetUid();
        string name = NewSlotName.Trim();
        if (string.IsNullOrWhiteSpace(name))
            name = $"slot_{DateTime.Now:yyyyMMdd_HHmmss}";

        await RunBackupOpAsync($"Saving backup '{name}'…", () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return Task.FromResult(host.CreateBackup(uid, name));

            return Task.FromResult(SaveBackupManager.CreateBackup(uid, name));
        });
        NewSlotName = string.Empty;
    }

    [RelayCommand]
    private async Task RestoreBackupAsync(BackupSlotViewModel? slot)
    {
        var target = slot ?? SelectedSlot;
        if (target is null)
        {
            SetStatus("Select a backup slot first.", isError: true);
            return;
        }

        await RestoreInternalAsync(ResolveTargetUid(), target.SlotName);
    }

    [RelayCommand]
    private async Task OverwriteBackupAsync(BackupSlotViewModel? slot)
    {
        var target = slot ?? SelectedSlot;
        if (target is null)
        {
            SetStatus("Select a backup slot to overwrite.", isError: true);
            return;
        }

        string uid = ResolveTargetUid();
        string slotName = target.SlotName;
        await RunBackupOpAsync($"Overwriting '{slotName}'…", () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return Task.FromResult(host.CreateBackup(uid, slotName));

            return Task.FromResult(SaveBackupManager.CreateBackup(uid, slotName));
        });
    }

    [RelayCommand]
    private async Task DeleteBackupAsync(BackupSlotViewModel? slot)
    {
        var target = slot ?? SelectedSlot;
        if (target is null)
        {
            SetStatus("Select a backup slot to delete.", isError: true);
            return;
        }

        string uid = ResolveTargetUid();
        string slotName = target.SlotName;
        await RunBackupOpAsync($"Deleting '{slotName}'…", () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return Task.FromResult(host.DeleteBackup(uid, slotName));

            return Task.FromResult(SaveBackupManager.DeleteBackup(uid, slotName));
        });
    }

    [RelayCommand]
    private void OpenBackupsFolder()
    {
        try
        {
            string dir = SaveBackupManager.GetBackupRootDir(ResolveTargetUid());
            if (!Directory.Exists(dir))
                dir = SaveBackupManager.GetAliciaDataDir();
            Directory.CreateDirectory(dir);
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus($"Could not open folder: {ex.Message}", isError: true);
        }
    }

    [RelayCommand]
    public void RefreshList()
    {
        Dispatcher.UIThread.Post(() =>
        {
            string? activeUid = _serverManager.CurrentHost is { IsRunning: true } host
                ? host.GetActiveUid()
                : null;

            var uids = SaveBackupManager.ListAvailableUids();
            if (!string.IsNullOrWhiteSpace(activeUid) &&
                !uids.Contains(activeUid, StringComparer.OrdinalIgnoreCase))
            {
                uids.Insert(0, activeUid);
            }

            string prevUid = SelectedUid;
            _suppressUidRefresh = true;
            try
            {
                AvailableUids.Clear();
                foreach (string u in uids)
                    AvailableUids.Add(u);

                if (!string.IsNullOrWhiteSpace(activeUid) &&
                    (string.IsNullOrWhiteSpace(prevUid) || prevUid == "default"))
                {
                    SelectedUid = activeUid;
                }
                else if (uids.Contains(prevUid, StringComparer.OrdinalIgnoreCase))
                {
                    SelectedUid = prevUid;
                }
                else
                {
                    SelectedUid = uids[0];
                }
            }
            finally
            {
                _suppressUidRefresh = false;
            }

            RefreshSlotsForCurrentUid();
        });
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private void RefreshSlotsForCurrentUid()
    {
        string uid = ResolveTargetUid();
        string? prevSlotName = SelectedSlot?.SlotName;

        LiveSaveSummary = SaveBackupManager.GetLiveSaveSummary(uid);

        var list = _serverManager.CurrentHost is { IsRunning: true } host
            ? host.ListBackups(uid)
            : SaveBackupManager.ListBackups(uid);

        Slots.Clear();
        foreach (var info in list)
            Slots.Add(new BackupSlotViewModel(info));

        var master = Slots.FirstOrDefault(s =>
            string.Equals(s.SlotName, SaveBackupManager.MasterSlotName, StringComparison.OrdinalIgnoreCase));
        HasMasterBackup = master != null;
        MasterSlotSummary = master != null
            ? $"Master: {master.SceneDisplay} | {master.MissionDisplay} ({master.Age})"
            : "Master backup: not created yet — click 'Save Master' to capture a checkpoint.";

        if (!string.IsNullOrEmpty(prevSlotName))
        {
            SelectedSlot = Slots.FirstOrDefault(s =>
                string.Equals(s.SlotName, prevSlotName, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedSlot == null && Slots.Count > 0)
            SelectedSlot = Slots[0];
    }

    private Task RestoreInternalAsync(string uid, string slotName)
    {
        return RunBackupOpAsync($"Restoring '{slotName}' for '{uid}'…", async () =>
        {
            if (_serverManager.CurrentHost is { IsRunning: true } host)
                return await host.RestoreBackupAsync(uid, slotName);

            return SaveBackupManager.RestoreBackup(uid, slotName);
        });
    }

    private string ResolveTargetUid() =>
        string.IsNullOrWhiteSpace(SelectedUid) ? "default" : SelectedUid.Trim();

    private async Task RunBackupOpAsync(string busyMsg, Func<Task<string>> op)
    {
        IsBusy = true;
        SetStatus(busyMsg, isError: false);

        string result;
        try
        {
            result = await Task.Run(op);
        }
        catch (Exception ex)
        {
            result = $"ERROR: {ex.Message}";
        }

        bool isError = result.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase) ||
                       result.StartsWith("No save data", StringComparison.OrdinalIgnoreCase);
        SetStatus(result, isError);
        _log(isError ? "WARN" : "SUCCESS", "SaveManager", result);

        RefreshList();
        IsBusy = false;
    }

    private void SetStatus(string msg, bool isError)
    {
        Dispatcher.UIThread.Post(() =>
        {
            StatusMessage = msg;
            StatusIsError = isError;
        });
    }
}

/// <summary>Row ViewModel for a single backup slot entry in the DataGrid.</summary>
public sealed class BackupSlotViewModel
{
    public string SlotName     { get; }
    public string Label        { get; }
    public string SceneHint    { get; }
    public string PositionHint { get; }
    public string MissionHint  { get; }
    public string CreatedAt    { get; }
    public string Age          { get; }

    public string SceneDisplay   => string.IsNullOrWhiteSpace(SceneHint) ? "-" : SceneHint;
    public string MissionDisplay => string.IsNullOrWhiteSpace(MissionHint) ? "-" : MissionHint;
    public string PosDisplay     => string.IsNullOrWhiteSpace(PositionHint) ? "-" : PositionHint;

    public BackupSlotViewModel(BackupSlotInfo info)
    {
        SlotName     = info.SlotName;
        Label        = string.IsNullOrWhiteSpace(info.Label) ? info.SlotName : info.Label;
        SceneHint    = info.SceneHint;
        PositionHint = info.PositionHint;
        MissionHint  = info.MissionHint;
        CreatedAt    = info.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        Age          = info.AgeText;
    }
}
