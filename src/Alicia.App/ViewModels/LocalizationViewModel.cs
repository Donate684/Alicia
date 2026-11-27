using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alicia.Localization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class LocalizationViewModel : ObservableObject
{
    private LocalizationWorkspace? _workspace;
    private readonly DispatcherTimer _watchTimer;
    private string _translatedFingerprint = "";
    private bool _initialized;
    private List<LocalizationGroupViewModel> _allGroups = [];
    private readonly Dictionary<string, List<LocalizationLineViewModel>> _rows = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _searchIndex = new(StringComparer.Ordinal);

    [ObservableProperty] private string _gameRoot = "";
    [ObservableProperty] private string _translatedDirectory = "";
    [ObservableProperty] private string _clientDirectory = "";
    [ObservableProperty] private string _translationRuntimeStatus = "Перевод ещё не установлен в игру.";
    [ObservableProperty] private string _search = "";
    [ObservableProperty] private string _selectedCategory = "Все категории";
    [ObservableProperty] private LocalizationGroupViewModel? _selectedGroup;
    [ObservableProperty] private LocalizationLineViewModel? _selectedLine;
    [ObservableProperty] private string _status = "Просканируйте ресурсы, чтобы создать базу переводов.";
    [ObservableProperty] private string _statistics = "Каталог ещё не загружен";
    [ObservableProperty] private string _context = "Выберите разговор, задание, профиль или раздел интерфейса.";
    [ObservableProperty] private string _lineDetails = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _pendingOnly;
    [ObservableProperty] private bool _autoImport = true;
    [ObservableProperty] private double _completionPercentage;
    [ObservableProperty] private string _completionText = "0%";
    [ObservableProperty] private string _readyCount = "0";
    [ObservableProperty] private string _pendingCount = "0";
    [ObservableProperty] private string _reviewCount = "0";
    [ObservableProperty] private string _coverageText = "Каталог ещё не загружен";
    [ObservableProperty] private string _selectionStatistics = "Нет выбранного раздела";
    public ObservableCollection<string> Categories { get; } = ["Все категории"];
    public ObservableCollection<LocalizationGroupViewModel> Groups { get; } = [];
    public ObservableCollection<LocalizationLineViewModel> Lines { get; } = [];

    public LocalizationViewModel()
    {
        _watchTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
        _watchTimer.Tick += async (_, _) =>
        {
            if (IsBusy || _workspace?.Catalog == null) return;
            try
            {
                TranslationRuntimeStatus = await Task.Run(() => ClientTranslationInstaller.DescribeStatus(ClientDirectory));
                if (!AutoImport) return;
                string fingerprint = await Task.Run(() => Fingerprint(TranslatedDirectory));
                if (fingerprint == _translatedFingerprint) return;
                _translatedFingerprint = fingerprint;
                await ImportAsync();
            }
            catch (Exception ex) { Status = "Проверка папки переводов: " + ex.Message; }
        };
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;
        await WorkAsync(async () =>
        {
            _workspace = await Task.Run(() => new LocalizationWorkspace());
            if (_workspace.Catalog != null && _workspace.Settings.OriginalsLayoutVersion != AssExchange.ExportLayoutVersion)
                await Task.Run(() => _workspace.Update(_workspace.Catalog));
            GameRoot = _workspace.Settings.GameRoot;
            if (GameRoot.Length == 0)
            {
                try { GameRoot = CatalogJson.FindRoot(); }
                catch (DirectoryNotFoundException) { }
            }
            TranslatedDirectory = _workspace.Settings.TranslatedDirectory;
            ClientDirectory = _workspace.Settings.ClientDirectory.Length > 0 ? _workspace.Settings.ClientDirectory :
                GameRoot.Length > 0 ? ClientTranslationInstaller.InferClientDirectory(GameRoot) : "";
            TranslationRuntimeStatus = await Task.Run(() => ClientTranslationInstaller.DescribeStatus(ClientDirectory));
            RefreshCatalog();
            if (_workspace.Catalog != null) Status = "Каталог загружен. Выберите раздел или найдите строку по тексту и ID.";
            _watchTimer.Start();
        });
    }

    [RelayCommand]
    private async Task ScanAsync() => await WorkAsync(async () =>
    {
        var workspace = RequireWorkspace();
        SaveSettings();
        string root = GameRoot;
        Status = "Чтение таблиц, диалогов, заданий и сцен…";
        var progress = new Progress<string>(message => Status = message);
        var change = await Task.Run(() => workspace.Update(new CatalogScanner().Scan(root, progress)));
        RefreshCatalog();
        Status = change.Summary + (change.OriginalsExport.Length > 0 ? ". Оригинальные ASS обновлены на месте." : ". ASS без изменений.");
    });

    [RelayCommand]
    private async Task ExportAsync() => await ExportGroupsAsync(false);
    [RelayCommand]
    private async Task ExportSelectedAsync() => await ExportGroupsAsync(true);

    private async Task ExportGroupsAsync(bool selected) => await WorkAsync(async () =>
    {
        var workspace = RequireWorkspace();
        SaveSettings();
        var groups = selected ? SelectedGroup == null ? [] : new List<TextGroup> { SelectedGroup.Group } : Groups.Select(g => g.Group).ToList();
        if (groups.Count == 0) { Status = "Нет выбранных разделов для экспорта."; return; }
        bool pending = PendingOnly;
        var result = await Task.Run(() => AssExchange.Export(workspace, groups, pending));
        Status = $"Экспорт: {result.Files} ASS, {result.Lines} строк. {result.Directory}";
    });

    [RelayCommand]
    private async Task ImportAsync() => await WorkAsync(async () =>
    {
        var workspace = RequireWorkspace();
        SaveSettings();
        var report = await Task.Run(() => AssExchange.Import(workspace));
        RefreshCatalog();
        Status = report.Summary + (report.Errors.Count + report.Conflicts.Count > 0 ? ". Откройте reports для подробностей." : "");
    });

    [RelayCommand]
    private async Task DictionaryAsync() => await WorkAsync(async () =>
    {
        var workspace = RequireWorkspace();
        string file = Path.Combine(workspace.DirectoryPath, "ru_RU.json");
        await Task.Run(() => CatalogJson.WriteAtomic(file, workspace.BuildReadyDictionary()));
        Status = "Словарь по ID сохранён: " + file + ". Для установки перевода нажмите «Применить в игре».";
    });

    [RelayCommand]
    private async Task ApplyTranslationAsync() => await WorkAsync(async () =>
    {
        var workspace = RequireWorkspace();
        SaveSettings();
        var report = await Task.Run(() => AssExchange.Import(workspace));
        RefreshCatalog();
        if (report.Errors.Count + report.Conflicts.Count > 0)
        {
            Status = "Установка остановлена: исправьте ошибки импорта. " + report.Errors.Concat(report.Conflicts).First();
            return;
        }
        var result = await Task.Run(() => new ClientTranslationInstaller().Install(workspace, ClientDirectory));
        TranslationRuntimeStatus = await Task.Run(() => ClientTranslationInstaller.DescribeStatus(ClientDirectory));
        Status = result.Summary;
    });

    [RelayCommand]
    private async Task DisableTranslationAsync() => await WorkAsync(async () =>
    {
        await Task.Run(() => ClientTranslationInstaller.Disable(RequireWorkspace(), ClientDirectory));
        TranslationRuntimeStatus = "Перевод отключён. Открытые экраны обновятся после повторного открытия или перезапуска игры.";
        Status = "Перевод отключён в игре. База переводов и ASS сохранены.";
    });

    [RelayCommand]
    private void OpenFolder(string? folder)
    {
        try
        {
            var workspace = RequireWorkspace();
            string path = folder switch { "translated" => TranslatedDirectory, "originals" => workspace.OriginalsDirectory,
                "reports" => workspace.ReportsDirectory, _ => workspace.DirectoryPath };
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex) { Status = ex.Message; }
    }

    private LocalizationWorkspace RequireWorkspace() => _workspace ?? throw new InvalidOperationException("База ещё загружается.");

    private void SaveSettings()
    {
        var workspace = RequireWorkspace();
        if (!Path.IsPathFullyQualified(GameRoot)) throw new InvalidDataException("Укажите полный путь к Endfield Alpha.");
        if (!Path.IsPathFullyQualified(TranslatedDirectory)) throw new InvalidDataException("Укажите полный путь к папке переведённых ASS.");
        workspace.Settings.GameRoot = GameRoot;
        workspace.Settings.TranslatedDirectory = TranslatedDirectory;
        workspace.Settings.ClientDirectory = ClientDirectory;
        workspace.SaveSettings();
    }

    private async Task WorkAsync(Func<Task> operation)
    {
        if (IsBusy) return;
        IsBusy = true;
        try { await operation(); }
        catch (Exception ex) { Status = ex.Message; }
        finally { IsBusy = false; }
    }

    private void RefreshCatalog()
    {
        var catalog = _workspace?.Catalog;
        if (catalog == null) return;
        _rows.Clear();
        _allGroups = [];
        foreach (var group in catalog.Groups)
        {
            var rows = CatalogPresentation.Rows(catalog, group).Select((row, index) =>
                new LocalizationLineViewModel(row, catalog, _workspace!.Translations, index + 1)).ToList();
            _rows[group.Id] = rows;
            _allGroups.Add(new LocalizationGroupViewModel(group, rows.Count,
                TranslationCoverage.Measure(catalog, _workspace!.Translations, rows.SelectMany(row => row.Row.TargetIds))));
        }
        _searchIndex.Clear();
        foreach (var item in _allGroups)
        {
            var group = item.Group;
            _searchIndex[group.Id] = group.Title + " " + group.Key + " " +
                string.Join(" ", group.Context.Where(c => c.Kind is "mission" or "quest" or "scene" or "record" or "chapter-hint").Select(c => c.Value)) + " " +
                string.Join(" ", _rows[group.Id].Select(row => row.SearchText));
        }
        string category = SelectedCategory;
        Categories.Clear();
        Categories.Add("Все категории");
        foreach (string name in _allGroups.Select(g => g.Category).Distinct().Order(StringComparer.Ordinal)) Categories.Add(name);
        SelectedCategory = Categories.Contains(category) ? category : "Все категории";
        ApplyFilter();
        UpdateStatistics();
    }

    partial void OnSearchChanged(string value) => ApplyFilter();
    partial void OnSelectedCategoryChanged(string value) => ApplyFilter();
    partial void OnPendingOnlyChanged(bool value) => ApplyFilter();
    private void ApplyFilter()
    {
        var catalog = _workspace?.Catalog;
        if (catalog == null) return;
        string search = Search.Trim();
        string? selectedId = SelectedGroup?.Id;
        var found = _allGroups.Where(g => SelectedCategory == "Все категории" || g.Category == SelectedCategory)
            .Where(g => search.Length == 0 || _searchIndex[g.Id].Contains(search, StringComparison.OrdinalIgnoreCase))
            .Where(g => VisibleRows(g).Any())
            .OrderBy(g => g.Coverage.Ready > 0).ToList();
        Groups.Clear();
        foreach (var group in found) Groups.Add(group);
        SelectedGroup = Groups.FirstOrDefault(g => g.Id == selectedId) ?? Groups.FirstOrDefault();
        RefreshLines();
    }

    partial void OnSelectedGroupChanged(LocalizationGroupViewModel? value)
    {
        Context = value == null ? "Нет выбранного раздела." : value.Category + " / " + value.Title + "\n" + value.Group.OrderBasis + "\n" +
            string.Join("\n", value.Group.Context.Select(c => $"{c.Kind} [{c.Confidence}]: {c.Value}\n  {c.File}#{c.JsonPath}"));
        RefreshLines();
    }

    private void RefreshLines()
    {
        string? selectedId = SelectedLine?.Occurrence.Id;
        Lines.Clear();
        if (_workspace?.Catalog == null || SelectedGroup == null)
        {
            SelectedLine = null;
            SelectionStatistics = "Нет строк по выбранным фильтрам";
            return;
        }
        foreach (var row in VisibleRows(SelectedGroup)) Lines.Add(row);
        SelectionStatistics = $"{SelectedGroup.Title} · показано {Lines.Count:N0} из {SelectedGroup.RowCount:N0} строк · {SelectedGroup.Coverage.Ready:N0}/{SelectedGroup.Coverage.Total:N0} ID · {SelectedGroup.ProgressText}";
        SelectedLine = Lines.FirstOrDefault(l => l.Occurrence.Id == selectedId) ?? Lines.FirstOrDefault();
    }

    private IEnumerable<LocalizationLineViewModel> VisibleRows(LocalizationGroupViewModel group)
    {
        string search = Search.Trim();
        bool groupMatches = search.Length == 0 || (group.Title + " " + group.Group.Key + " " +
            string.Join(" ", group.Group.Context.Select(c => c.Value))).Contains(search, StringComparison.OrdinalIgnoreCase);
        return _rows[group.Id].Where(row => !PendingOnly || row.NeedsTranslation)
            .Where(row => groupMatches || row.Matches(search))
            .OrderBy(row => !row.NeedsTranslation);
    }

    partial void OnSelectedLineChanged(LocalizationLineViewModel? value)
    {
        if (value == null) { LineDetails = ""; return; }
        var text = new StringBuilder($"Запись: {value.Section}\nID: {string.Join(", ", value.Row.TargetIds)}\nТип: {value.Entry.Kind}; язык: {value.Entry.SourceLanguage}; {value.Status}\nИспользований в разделе: {value.Row.Occurrences.Count}; роль: {value.Role}\n\nОРИГИНАЛ:\n{value.Original}\n\nПЕРЕВОД:\n{value.Translation}\n\nИСПОЛЬЗОВАНИЯ:\n");
        foreach (var entry in value.Entries)
        {
            text.AppendLine($"\n{entry.Id}: {_workspace!.TranslationStatus(entry)}");
            foreach (var reference in entry.References) text.AppendLine($"{reference.File}#{reference.JsonPath} [{reference.Entity}]");
        }
        text.AppendLine("\nГРАФ / ДЕЙСТВИЯ:\n" + string.Join("\n", value.Row.Occurrences.Select(o => o.Details).Distinct()));
        if (SelectedGroup != null)
            foreach (var edge in SelectedGroup.Group.Edges.Where(e => value.Row.Occurrences.Any(o => e.Source == o.Node || e.Target == o.Node))) text.AppendLine(edge.Data);
        LineDetails = text.ToString();
    }

    private void UpdateStatistics()
    {
        var catalog = _workspace?.Catalog;
        if (catalog == null) return;
        var coverage = TranslationCoverage.Measure(catalog, _workspace!.Translations);
        CompletionPercentage = coverage.Percentage;
        CompletionText = $"{coverage.Percentage:0.0}%";
        ReadyCount = $"{coverage.Ready:N0}";
        PendingCount = $"{coverage.Pending:N0}";
        ReviewCount = $"{coverage.Stale:N0}";
        CoverageText = $"{coverage.Ready:N0} из {coverage.Total:N0} ID";
        Statistics = $"EN: {catalog.EnglishEntries:N0} · разделов: {catalog.Groups.Count:N0} · замечаний при сканировании: {catalog.Issues.Count:N0}";
    }

    private static string Fingerprint(string folder) => !Directory.Exists(folder) ? "" : string.Join("|",
        Directory.EnumerateFiles(folder, "*.ass", SearchOption.AllDirectories).Order(StringComparer.Ordinal)
            .Select(path => { var file = new FileInfo(path); return $"{path}:{file.Length}:{file.LastWriteTimeUtc.Ticks}"; }));
}

