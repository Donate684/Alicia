using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Alicia.Core.Server;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicia.App.Services;

public enum UiLanguageMode
{
    Russian = 0,
    English = 1
}

/// <summary>
/// Reactive RU/EN localization dictionary for the player-facing Alicia launcher UI.
/// </summary>
public sealed partial class UiLocalizationService : ObservableObject
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static string SettingsPath => Path.Combine(SaveBackupManager.GetAliciaDataDir(), "ui_language.json");

    public IReadOnlyList<string> Options { get; } = ["Русский", "English"];

    [ObservableProperty]
    private int _selectedIndex;

    public bool IsRussian => SelectedIndex == (int)UiLanguageMode.Russian;

    public UiLocalizationService()
    {
        _selectedIndex = (int)LoadInitialMode();
    }

    partial void OnSelectedIndexChanged(int value)
    {
        if (value is < 0 or > 1) return;
        SaveMode((UiLanguageMode)value);
        OnPropertyChanged(string.Empty);
    }

    private string Pick(string ru, string en) => IsRussian ? ru : en;

    // ── Window & TitleBar ────────────────────────────────────────────────────
    public string WindowTitle => Pick("Alicia — Локальный сервер Endfield", "Alicia — Endfield Local Server");
    public string BrandBadge => Pick("Локальный сервер", "Local Server");
    public string StatusOnlinePill => Pick("В СЕТИ", "ONLINE");
    public string StatusOfflinePill => Pick("ОФФЛАЙН", "OFFLINE");
    public string ThemeTooltip => Pick("Переключить светлую / тёмную тему", "Toggle Light / Dark Theme");

    // ── Sidebar Actions & Languages ──────────────────────────────────────────
    public string StartServer => Pick("Запустить сервер", "Start Server");
    public string StopServer => Pick("Остановить сервер", "Stop Server");
    public string LaunchGame => Pick("Запустить игру", "Launch Game");
    public string LaunchGameTooltip => Pick(
        "Запустить сервер, проверить патч/перевод и открыть Endfield_TAlpha.exe",
        "Start server, sync patch/translation, and launch Endfield_TAlpha.exe");
    public string NewWorldDay => Pick("Новый игровой день", "New Game Day");
    public string NewWorldDayTooltip => Pick(
        "Восстановить руды, растения и обычных врагов без сброса сюжета",
        "Respawn ores, plants, and regular enemies without resetting story progress");

    public string NavHome => Pick("Главная", "Home");
    public string NavSaves => Pick("Сохранения", "Saves");
    public string SidebarServerHeader => Pick("СЕРВЕР", "SERVER");
    public string SidebarMenuHeader => Pick("РАЗДЕЛЫ", "MENU");

    public string LanguagesHeader => Pick("ЯЗЫКИ", "LANGUAGES");
    public string UiLanguageLabel => Pick("Интерфейс", "Interface");
    public string GameLanguageLabel => Pick("Язык игры", "Game text");
    public string GameLanguageTooltip => Pick(
        "Русский — локализация, English — оригинальный текст. Применится при следующем запуске игры.",
        "Russian — community translation, English — original text. Takes effect on next game launch.");

    // ── Home Tab ─────────────────────────────────────────────────────────────
    public string HomeOnlineTitle => Pick("Сервер готов к игре", "Server is ready");
    public string HomeOfflineTitle => Pick("Сервер остановлен", "Server is stopped");
    public string HomeOnlineSubtitle => Pick(
        "Можно запускать Endfield_TAlpha.exe и входить в игру.",
        "You can now launch Endfield_TAlpha.exe and enter the game.");
    public string HomeOfflineSubtitle => Pick(
        "Нажмите «Запустить сервер» слева, затем откройте игру.",
        "Click \"Start Server\" on the left, then launch the game.");
    public string UptimeLabel => Pick("Время работы", "Uptime");
    public string ActiveSaveCardTitle => Pick("Текущее сохранение", "Active Save");
    public string OpenSavesButton => Pick("Открыть сохранения", "Manage Saves");
    public string WorldDayCardTitle => Pick("Мировой цикл", "World Cycle");
    public string WorldDayCardDescription => Pick(
        "Обновляет возобновляемую руду, растения, обычных врагов и доску заданий, сохраняя сюжет и постройки.",
        "Refreshes renewable ores, plants, regular enemies, and commissions while keeping your story and factory.");
    public string QuickStartTitle => Pick("Как играть", "Quick Start");
    public string QuickStartStep1 => Pick("1. Запустите сервер", "1. Start the server");
    public string QuickStartStep2 => Pick("2. Выберите язык игры", "2. Pick game language");
    public string QuickStartStep3 => Pick("3. Откройте Endfield_TAlpha.exe", "3. Launch Endfield_TAlpha.exe");
    public string GameClientTitle => Pick("Клиент игры и патч", "Game Client & Patch");
    public string BrowseClientFolder => Pick("Выбрать папку", "Browse Folder");
    public string BrowseClientFolderTooltip => Pick(
        "Укажите папку с игрой (Endfield_TAlpha.exe)",
        "Select the game folder containing Endfield_TAlpha.exe");
    public string SyncPatchButton => Pick("Обновить", "Sync Patch");
    public string SelectGameFolderDialogTitle => Pick(
        "Выберите папку с игрой (где находится Endfield_TAlpha.exe)",
        "Select game folder (containing Endfield_TAlpha.exe)");
    public string ClientFolderNotSelected => Pick(
        "Папка игры не выбрана — укажите путь к Endfield_TAlpha.exe, чтобы установить патч и перевод.",
        "Game folder not selected — browse to Endfield_TAlpha.exe to install the patch and translation.");
    public string PatchBadgeReady => Pick("УСТАНОВЛЕНО", "READY");
    public string PatchBadgeUpdate => Pick("ЕСТЬ ОБНОВЛЕНИЕ", "UPDATE");
    public string PatchBadgeMissing => Pick("НЕ УСТАНОВЛЕНО", "NOT INSTALLED");
    public string PatchBadgeNoFolder => Pick("НЕ ВЫБРАНО", "NOT SET");
    public string ErrorBannerTitle => Pick("Уведомление", "Notice");
    public string DismissErrorTooltip => Pick("Скрыть", "Dismiss");

    // ── World Day Dialog ─────────────────────────────────────────────────────
    public string WorldDayDialogTitle => Pick("Новый игровой день", "New Game Day");
    public string WorldDayDialogPrompt => Pick(
        "Восстановить возобновляемые руды, растения и обычных противников, а также обновить доступную доску заданий? Сюжетный прогресс, постройки и одноразовые находки сохранятся.",
        "Respawn renewable ores, plants, and regular enemies, and refresh available commissions? Story progress, buildings, and one-time pickups will be preserved.");
    public string Cancel => Pick("Отмена", "Cancel");
    public string Close => Pick("Закрыть", "Close");
    public string ConfirmNewDay => Pick("Начать новый день", "Start New Day");
    public string SavingNewDay => Pick("Сохраняю новый игровой день…", "Advancing world day…");
    public string WorldDayFailedFallback => Pick(
        "Сервер не подтвердил обновление дня.",
        "Server did not confirm advancing the world day.");

    // ── Save Manager Tab ─────────────────────────────────────────────────────
    public string SavesHeader => Pick("Сохранения", "Saves");
    public string RefreshTooltip => Pick("Обновить список", "Refresh list");
    public string OpenFolderTooltip => Pick("Открыть папку сохранений", "Open saves folder");
    public string SlotNamePlaceholder => Pick(
        "Название нового слота (например, перед_башней)...",
        "New slot name (e.g. before_tower)...");
    public string SaveSlot => Pick("Сохранить", "Save");
    public string QuickSnap => Pick("Снимок", "Quick Snap");
    public string QuickSnapTooltip => Pick("Создать быстрый снимок с текущей датой", "Create timestamped snapshot");
    public string ImportAlice => Pick("Импорт", "Import");
    public string ImportAliceTooltip => Pick("Импортировать сохранение (.alice)", "Import backup (.alice)");
    public string ExportAlice => Pick("Экспорт", "Export");
    public string ExportAliceTooltip => Pick("Экспортировать выбранный слот (.alice)", "Export selected slot (.alice)");
    public string SlotNotePlaceholder => Pick("Заметка для выбранного слота...", "Note for selected slot...");
    public string PinnedLabel => Pick("Закреплён", "Pinned");
    public string SaveDetails => Pick("Применить", "Save Note");
    public string NoSavesYet => Pick("Сохранённых слотов пока нет", "No save slots yet");

    public string RestoreSelected => Pick("Восстановить", "Restore");
    public string OverwriteSelected => Pick("Перезаписать", "Overwrite");
    public string DeleteSelected => Pick("Удалить", "Delete");
    public string CtxRestore => Pick("Восстановить слот", "Restore Slot");
    public string CtxOverwrite => Pick("Перезаписать текущим состоянием", "Overwrite with Current State");
    public string CtxDelete => Pick("Удалить слот", "Delete Slot");

    public string ImportDialogTitle => Pick("Импорт сохранения Alicia", "Import Alicia backup");
    public string ExportDialogTitle => Pick("Экспорт сохранения Alicia", "Export Alicia backup");
    public string ImportPathError => Pick("Выберите локальный файл .alice.", "Choose a local .alice file.");
    public string ExportPathError => Pick("Выберите локальный путь для сохранения.", "Choose a local export destination.");

    private static UiLanguageMode LoadInitialMode()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(SettingsPath));
                if (doc.RootElement.TryGetProperty("Mode", out var mode))
                {
                    return mode.GetString() switch
                    {
                        "en" => UiLanguageMode.English,
                        "ru" => UiLanguageMode.Russian,
                        _ => UiLanguageMode.Russian
                    };
                }
            }

            var gameMode = GameLanguagePreferences.Read(GameLanguagePreferences.FindClientDirectory());
            if (gameMode == GameLanguageMode.English)
                return UiLanguageMode.English;
        }
        catch
        {
            // Fall back to default Russian UI if settings or client directory are unavailable.
        }

        return UiLanguageMode.Russian;
    }

    private static void SaveMode(UiLanguageMode mode)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(new
            {
                Mode = mode == UiLanguageMode.English ? "en" : "ru"
            }, JsonOptions));
        }
        catch
        {
            // Non-fatal if persistence fails.
        }
    }
}
