using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Alicia.App.Services;
using Alicia.Core.Server;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

/// <summary>
/// Streamlined ViewModel for the player-facing Alicia launcher (single-profile, no dev tooling).
/// </summary>
public partial class PublicMainWindowViewModel : ObservableObject
{
    private const int DefaultConfigPort = 21041;
    private const int DefaultGamePort = 1337;

    private readonly DynamicServerManager _serverManager;
    private readonly DispatcherTimer _uptimeTimer;
    private readonly Stopwatch _stopwatch = new();

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private bool _isServerRunning;

    [ObservableProperty]
    private string _uptimeText = "00:00:00";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNotice))]
    private string _noticeMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasClientDirectory))]
    [NotifyPropertyChangedFor(nameof(CanLaunchGame))]
    [NotifyPropertyChangedFor(nameof(ClientDirectoryDisplay))]
    private string? _clientDirectory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPatchReady))]
    [NotifyPropertyChangedFor(nameof(IsPatchPending))]
    [NotifyPropertyChangedFor(nameof(IsClientMissing))]
    [NotifyPropertyChangedFor(nameof(CanSyncPatch))]
    [NotifyPropertyChangedFor(nameof(PatchBadgeText))]
    [NotifyPropertyChangedFor(nameof(ClientSyncNoteText))]
    private ClientSyncState _clientSyncState = ClientSyncState.ClientNotSelected;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanLaunchGame))]
    [NotifyPropertyChangedFor(nameof(CanSyncPatch))]
    private bool _isClientBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ClientSyncNoteText))]
    private int _lastUpdatedFileCount;

    public bool HasNotice => !string.IsNullOrWhiteSpace(NoticeMessage);
    public bool HasClientDirectory => !string.IsNullOrWhiteSpace(ClientDirectory);
    public bool CanLaunchGame => HasClientDirectory && !IsClientBusy;
    public bool IsPatchReady => HasClientDirectory && (ClientSyncState == ClientSyncState.UpToDate || ClientSyncState == ClientSyncState.BundleMissing);
    public bool IsPatchPending => HasClientDirectory && ClientSyncState is ClientSyncState.NeedsInstall or ClientSyncState.NeedsUpdate or ClientSyncState.GameRunning;
    public bool IsClientMissing => !HasClientDirectory;
    public bool CanSyncPatch => HasClientDirectory && !IsClientBusy && ClientSyncState is ClientSyncState.NeedsInstall or ClientSyncState.NeedsUpdate or ClientSyncState.GameRunning;

    public string ClientDirectoryDisplay => HasClientDirectory ? ClientDirectory! : Text.ClientFolderNotSelected;
    public string PatchBadgeText => ClientSyncState switch
    {
        ClientSyncState.ClientNotSelected => Text.PatchBadgeNoFolder,
        ClientSyncState.NeedsInstall => Text.PatchBadgeMissing,
        ClientSyncState.NeedsUpdate or ClientSyncState.GameRunning => Text.PatchBadgeUpdate,
        _ => Text.PatchBadgeReady
    };

    public string ClientSyncNoteText => BuildClientSyncNote();

    public UiLocalizationService Text { get; } = new();
    public SaveManagerViewModel SaveManager { get; }
    public GameLanguageViewModel GameLanguage { get; } = new();

    public string GameLanguageStatusText => ResolveGameLanguageStatus();
    public string ActiveSaveSummaryText => FormatPlayerSaveSummary(SaveManager.LiveSaveSummary);
    public string SaveStatusText => FormatSaveStatus(SaveManager.StatusMessage);

    public PublicMainWindowViewModel()
    {
        _serverManager = new DynamicServerManager();
        SaveManager = new SaveManagerViewModel(_serverManager, HandleServiceLog);

        _serverManager.OnLog += HandleServiceLog;
        _serverManager.OnPlayerCountChanged += _ => SaveManager.RefreshList();

        Text.PropertyChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(GameLanguageStatusText));
            OnPropertyChanged(nameof(ActiveSaveSummaryText));
            OnPropertyChanged(nameof(SaveStatusText));
            OnPropertyChanged(nameof(ClientDirectoryDisplay));
            OnPropertyChanged(nameof(PatchBadgeText));
            OnPropertyChanged(nameof(ClientSyncNoteText));
        };
        GameLanguage.PropertyChanged += (_, _) => OnPropertyChanged(nameof(GameLanguageStatusText));
        SaveManager.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(SaveManagerViewModel.LiveSaveSummary) or null or "")
                OnPropertyChanged(nameof(ActiveSaveSummaryText));
            if (e.PropertyName is nameof(SaveManagerViewModel.StatusMessage) or null or "")
                OnPropertyChanged(nameof(SaveStatusText));
        };

        _uptimeTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _uptimeTimer.Tick += (_, _) =>
        {
            if (_stopwatch.IsRunning)
            {
                var ts = _stopwatch.Elapsed;
                UptimeText = $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
            }
        };

        SaveManager.RefreshList();
        _ = InitializeClientStatusAsync();
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        if (value == 1)
            SaveManager.RefreshList();
    }

    private async Task InitializeClientStatusAsync()
    {
        var inspection = await Task.Run(ClientInstallationService.Inspect);
        ClientDirectory = inspection.ClientDirectory;
        ClientSyncState = inspection.State;

        if (inspection.ClientDirectory != null &&
            inspection.HasBundle &&
            inspection.State is ClientSyncState.NeedsInstall or ClientSyncState.NeedsUpdate &&
            !inspection.IsGameRunning)
        {
            await SyncClientInternalAsync();
        }
    }

    public async Task ApplySelectedClientFolderAsync(string folderPath)
    {
        try
        {
            NoticeMessage = string.Empty;
            string resolved = ClientInstallationService.SelectClientDirectory(folderPath);
            ClientDirectory = resolved;
            GameLanguage.ReloadFromClient();
            GameLanguage.EnsureDefaultIfUnset();
            await SyncClientInternalAsync();
        }
        catch (Exception ex)
        {
            NoticeMessage = ex.Message;
        }
    }

    [RelayCommand]
    private Task<bool> SyncPatchAsync() => SyncClientInternalAsync();

    private async Task<bool> SyncClientInternalAsync()
    {
        if (IsClientBusy)
            return false;

        IsClientBusy = true;
        try
        {
            var result = await Task.Run(ClientInstallationService.SyncConfiguredClient);
            ClientDirectory = ClientInstallationService.TryFindClientDirectory();
            ClientSyncState = result.State;
            LastUpdatedFileCount = result.UpdatedFiles.Count;

            if (result.State == ClientSyncState.GameRunning)
            {
                NoticeMessage = Text.IsRussian
                    ? "Закройте игру (Endfield_TAlpha.exe), чтобы обновить файлы патча и перевода."
                    : "Close the game (Endfield_TAlpha.exe) to update patch and translation files.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
            {
                NoticeMessage = Text.IsRussian
                    ? $"Не удалось обновить файлы клиента: {result.ErrorMessage}"
                    : $"Failed to update client files: {result.ErrorMessage}";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            NoticeMessage = ex.Message;
            return false;
        }
        finally
        {
            IsClientBusy = false;
        }
    }

    [RelayCommand]
    private async Task LaunchGameAsync()
    {
        if (IsClientBusy)
            return;

        NoticeMessage = string.Empty;
        string? clientDir = ClientInstallationService.TryFindClientDirectory();
        ClientDirectory = clientDir;
        if (string.IsNullOrWhiteSpace(clientDir))
        {
            NoticeMessage = Text.ClientFolderNotSelected;
            return;
        }

        if (ClientInstallationService.IsGameRunning())
        {
            NoticeMessage = Text.IsRussian
                ? "Игра уже запущена."
                : "The game is already running.";
            return;
        }

        if (!IsServerRunning)
        {
            StartServer();
            if (!IsServerRunning)
                return;
        }

        bool synced = await SyncClientInternalAsync();
        if (!synced && ClientSyncState == ClientSyncState.GameRunning)
            return;

        GameLanguage.EnsureDefaultIfUnset();

        try
        {
            ClientInstallationService.LaunchGame(clientDir);
        }
        catch (Exception ex)
        {
            NoticeMessage = Text.IsRussian
                ? $"Не удалось запустить игру: {ex.Message}"
                : $"Failed to launch game: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StartServer()
    {
        try
        {
            NoticeMessage = string.Empty;
            _serverManager.LoadAndStart(DefaultConfigPort, DefaultGamePort);
            IsServerRunning = true;
            UptimeText = "00:00:00";
            _stopwatch.Restart();
            _uptimeTimer.Start();
            SaveManager.RefreshList();
        }
        catch (Exception ex)
        {
            IsServerRunning = false;
            NoticeMessage = Text.IsRussian
                ? $"Не удалось запустить сервер: {ex.Message}"
                : $"Failed to start server: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopServer()
    {
        try
        {
            _serverManager.StopAndUnload();
            IsServerRunning = false;
            _stopwatch.Stop();
            _uptimeTimer.Stop();
            UptimeText = "00:00:00";
        }
        catch (Exception ex)
        {
            NoticeMessage = Text.IsRussian
                ? $"Ошибка при остановке сервера: {ex.Message}"
                : $"Error stopping server: {ex.Message}";
        }
    }

    [RelayCommand]
    private void OpenSavesTab()
    {
        SelectedTabIndex = 1;
    }

    [RelayCommand]
    private void DismissNotice()
    {
        NoticeMessage = string.Empty;
    }

    [RelayCommand]
    private static void ToggleTheme()
    {
        App.ToggleTheme();
    }

    internal async Task<string> AdvanceWorldDayAsync(Guid requestId)
    {
        try
        {
            return await _serverManager.ExecuteGmCommandAsync($"newday {requestId:D}");
        }
        catch (Exception ex)
        {
            NoticeMessage = ex.Message;
            return Text.WorldDayFailedFallback;
        }
    }

    private void HandleServiceLog(string level, string source, string message)
    {
        if (!string.Equals(level, "ERROR", StringComparison.OrdinalIgnoreCase))
            return;

        Dispatcher.UIThread.Post(() => NoticeMessage = $"[{source}] {message}");
    }

    private string BuildClientSyncNote()
    {
        if (!HasClientDirectory)
            return string.Empty;

        return ClientSyncState switch
        {
            ClientSyncState.UpToDate when LastUpdatedFileCount > 0 => Text.IsRussian
                ? $"Файлы патча и перевода синхронизированы (обновлено: {LastUpdatedFileCount})."
                : $"Patch and translation synced (updated {LastUpdatedFileCount} file(s)).",
            ClientSyncState.UpToDate => Text.IsRussian
                ? "Патч и перевод актуальны (проверено по SHA-256)."
                : "Patch and translation are up to date (SHA-256 verified).",
            ClientSyncState.NeedsInstall => Text.IsRussian
                ? "В папке игры ещё не установлены файлы патча или перевода."
                : "Patch or translation files are not yet installed in the game folder.",
            ClientSyncState.NeedsUpdate => Text.IsRussian
                ? "Доступно обновление патча или перевода из client.alice."
                : "A patch or translation update is available from client.alice.",
            ClientSyncState.GameRunning => Text.IsRussian
                ? "Доступно обновление — закройте игру для применения."
                : "Update available — close the game to apply.",
            ClientSyncState.BundleMissing => Text.IsRussian
                ? "Клиент найден (пакет client.alice рядом не обнаружен)."
                : "Client found (client.alice bundle not present nearby).",
            _ => string.Empty
        };
    }

    private string ResolveGameLanguageStatus()
    {
        string raw = GameLanguage.Status;
        if (Text.IsRussian)
            return raw;

        if (raw.StartsWith("Сохранено.", StringComparison.Ordinal))
            return "Saved. Restart the game.";
        if (raw.StartsWith("Для следующего запуска", StringComparison.Ordinal))
            return "Applies on next game launch.";
        if (raw.Contains("не найден", StringComparison.OrdinalIgnoreCase))
            return "Game client not found.";
        if (raw.StartsWith("Не удалось сохранить:", StringComparison.Ordinal))
            return "Failed to save language preference.";
        return raw;
    }

    private string FormatPlayerSaveSummary(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) ||
            raw.Contains("No live save detected", StringComparison.OrdinalIgnoreCase) ||
            raw.Contains("no live save files", StringComparison.OrdinalIgnoreCase))
        {
            return Text.IsRussian
                ? "Сохранений пока нет — запустите игру, чтобы создать профиль."
                : "No live save yet — launch the game to start.";
        }

        if (raw.Contains("no scene/mission metadata yet", StringComparison.OrdinalIgnoreCase))
        {
            return Text.IsRussian
                ? "Сохранение создано (ожидание первого входа в мир)."
                : "Save initialized (waiting for world entry).";
        }

        int dashIdx = raw.IndexOf(" — ", StringComparison.Ordinal);
        if (dashIdx >= 0)
            raw = raw[(dashIdx + 3)..];
        else
        {
            int colonIdx = raw.IndexOf(": ", StringComparison.Ordinal);
            if (colonIdx >= 0 && raw.StartsWith("UID ", StringComparison.OrdinalIgnoreCase))
                raw = raw[(colonIdx + 2)..];
        }

        return raw.Replace(" | Mission: ", "  ·  ", StringComparison.Ordinal);
    }

    private string FormatSaveStatus(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw == "Ready.")
            return Text.IsRussian ? "Готово." : "Ready.";
        return raw;
    }
}
