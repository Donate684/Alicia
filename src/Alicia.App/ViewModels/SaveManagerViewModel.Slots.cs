using System;
using System.IO;
using System.Threading.Tasks;
using Alicia.Core.Server;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class SaveManagerViewModel
{
    [ObservableProperty]
    private string _slotNote = string.Empty;

    [ObservableProperty]
    private bool _slotPinned;

    public bool CanEditDetails => SelectedSlot != null && !IsBusy;
    public bool CanDeleteSelected => CanEditDetails && SelectedSlot?.IsPinned == false;
    public bool CanOverwriteSelected => CanDeleteSelected && SelectedSlot?.IsAutomatic == false;

    partial void OnSelectedSlotChanged(BackupSlotViewModel? value)
    {
        SlotNote = value?.Note ?? string.Empty;
        SlotPinned = value?.IsPinned == true;
        OnPropertyChanged(nameof(CanEditDetails));
        OnPropertyChanged(nameof(CanDeleteSelected));
        OnPropertyChanged(nameof(CanOverwriteSelected));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditDetails));
        OnPropertyChanged(nameof(CanDeleteSelected));
        OnPropertyChanged(nameof(CanOverwriteSelected));
    }

    [RelayCommand]
    private async Task SaveSlotDetailsAsync()
    {
        if (IsBusy || SelectedSlot is not { } slot) return;
        string uid = ResolveTargetUid();
        string note = SlotNote;
        bool pinned = SlotPinned;
        await RunBackupOpAsync($"Saving details for '{slot.SlotName}'…", () =>
            Task.FromResult(SaveBackupManager.UpdateBackupDetails(uid, slot.SlotName, note, pinned)));
    }

    public Task ImportSlotAsync(string path)
    {
        if (IsBusy) return Task.CompletedTask;
        string uid = ResolveTargetUid();
        string label = $"import_{Path.GetFileNameWithoutExtension(path)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}";
        return RunBackupOpAsync("Importing Alicia backup…", () =>
            Task.FromResult(SaveBackupManager.ImportBackup(uid, label, path)));
    }

    public Task ExportSlotAsync(string slotName, string path)
    {
        if (IsBusy) return Task.CompletedTask;
        string uid = ResolveTargetUid();
        return RunBackupOpAsync($"Exporting '{slotName}'…", () =>
            Task.FromResult(SaveBackupManager.ExportBackup(uid, slotName, path)));
    }

    public void ReportPickerError(string message) => SetStatus(message, isError: true);
}
