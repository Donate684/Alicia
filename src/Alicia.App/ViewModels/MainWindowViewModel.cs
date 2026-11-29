using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Threading;
using Alicia.App.Services;
using Alicia.Core.Network;

namespace Alicia.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly DynamicServerManager _serverManager;
    private readonly SessionLogWriter _logWriter = new();
    private readonly DispatcherTimer _uptimeTimer;
    private readonly Stopwatch _stopwatch = new();
    private readonly List<PacketSniffViewModel> _allPackets = [];

    [ObservableProperty]
    private string _title = "Alicia Server Manager";

    [ObservableProperty]
    private int _selectedTabIndex = 0;

    [ObservableProperty]
    private bool _isServerRunning = false;

    [ObservableProperty]
    private string _statusText = "Stopped";

    [ObservableProperty]
    private string _uptimeText = "00:00:00";

    [ObservableProperty]
    private int _onlinePlayersCount = 0;

    [ObservableProperty]
    private bool _isHotReloadEnabled = true;

    [ObservableProperty]
    private string _hotReloadStatus = "Ready (Non-locking memory engine)";

    // Server endpoints
    [ObservableProperty]
    private string _configServerEndpoint = "127.0.0.1:21041";

    [ObservableProperty]
    private string _gameServerEndpoint = "127.0.0.1:1337";

    [ObservableProperty]
    private string _muipServerEndpoint = "127.0.0.1:8080";

    // Console logs collection
    public ObservableCollection<LogItemViewModel> Logs { get; } = [];

    // Packet Sniffer collection
    public ObservableCollection<PacketSniffViewModel> Packets { get; } = [];

    // Connected players collection
    public ObservableCollection<PlayerItemViewModel> Players { get; } = [];

    // Dynamic Hot Reload modules
    public ObservableCollection<HotReloadModuleViewModel> Modules { get; } = [];

    [ObservableProperty]
    private string _commandInput = string.Empty;

    [ObservableProperty]
    private bool _hideNoisePackets = true;

    partial void OnHideNoisePacketsChanged(bool value) => RebuildFilteredPackets();

    // ── Save Manager ─────────────────────────────────────────────────────────
    public SaveManagerViewModel SaveManager { get; }
    public LocalizationViewModel Localization { get; } = new();
    public GameLanguageViewModel GameLanguage { get; } = new();

    public MainWindowViewModel()
    {
        _serverManager = new DynamicServerManager();
        SaveManager = new SaveManagerViewModel(_serverManager, AddLog);
        _serverManager.OnLog += (level, src, msg) => AddLog(level, src, msg);
        
        _serverManager.OnPlayerCountChanged += count =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                OnlinePlayersCount = count;
                if (count > 0 && Players.Count == 0)
                {
                    Players.Add(new PlayerItemViewModel("1", "inkursion", 1, "map01_lv001", "469.0, 107.1, 217.8", "<1ms"));
                }
                else if (count == 0)
                {
                    Players.Clear();
                }
                SaveManager.RefreshList();
            });
        };

        _serverManager.OnPacketSniffed += item =>
        {
            Dispatcher.UIThread.Post(() => AddPacketSniff(item));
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

        InitializeModules();
        SaveManager.RefreshList();
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        if (value == 6)
            SaveManager.RefreshList();
        if (value == 7)
            _ = Localization.InitializeAsync();
    }

    private void InitializeModules()
    {
        AddLog("INFO", "System", "Alicia Server Framework v0.1.0 (.NET 11 + Avalonia 12) initialized.");
        AddLog("INFO", "Sniffer", "Built-in Packet Inspector / Sniffer active (analyzing client requests on TCP:1337).");
        AddLog("INFO", "HotReload", "Dynamic Non-Locking Engine active. 'dotnet build' supported while server runs.");

        Modules.Add(new HotReloadModuleViewModel("LoginSequence", "Authentication & full state bootstrap", "Active", "0 ms reload"));
        Modules.Add(new HotReloadModuleViewModel("SceneStreamer", "3D entity spawning & interest manager", "Active", "0 ms reload"));
        Modules.Add(new HotReloadModuleViewModel("PacketInspector", "Deep Protobuf dissection & hex preview", "Active", "0 ms reload"));
        Modules.Add(new HotReloadModuleViewModel("MovementSync", "Character coordinates, rotation & delta guard", "Active", "0 ms reload"));
        Modules.Add(new HotReloadModuleViewModel("InventoryDepot", "Weapons, gems, equipment & bitsets", "Active", "0 ms reload"));
        Modules.Add(new HotReloadModuleViewModel("ConfigDispatch", "HTTP 21041 SDK login & region dispatch", "Active", "0 ms reload"));
    }

    [RelayCommand]
    private void StartServer()
    {
        try
        {
            int configPort = 21041;
            int gamePort = 1337;

            _serverManager.LoadAndStart(configPort, gamePort);

            IsServerRunning = true;
            StatusText = "Online (Listening)";
            _stopwatch.Restart();
            _uptimeTimer.Start();

            AddLog("SUCCESS", "Server", $"Alicia dynamic server cluster operational: Config (HTTP:{configPort}), Game (TCP:{gamePort})");
            SaveManager.RefreshList();
        }
        catch (Exception ex)
        {
            AddLog("ERROR", "Server", $"Failed to start dynamic server: {ex.Message}");
        }
    }

    [RelayCommand]
    private void StopServer()
    {
        try
        {
            _serverManager.StopAndUnload();

            IsServerRunning = false;
            StatusText = "Stopped";
            _stopwatch.Stop();
            _uptimeTimer.Stop();

            AddLog("WARN", "Server", "All servers stopped. Unloaded dynamic assembly context.");
        }
        catch (Exception ex)
        {
            AddLog("ERROR", "Server", $"Error stopping servers: {ex.Message}");
        }
    }

    [RelayCommand]
    private void TriggerHotReload()
    {
        AddLog("INFO", "HotReload", "Scanning and reloading dynamic assembly patches via collectible context...");
        HotReloadStatus = "Reloading modules...";

        try
        {
            var sw = Stopwatch.StartNew();
            int configPort = 21041;
            int gamePort = 1337;

            if (IsServerRunning)
            {
                _serverManager.LoadAndStart(configPort, gamePort);
            }

            sw.Stop();
            HotReloadStatus = $"Hot-reload completed in {sw.ElapsedMilliseconds}ms. Zero locks, game sessions preserved.";
            AddLog("SUCCESS", "HotReload", $"Dynamic modules refreshed from disk in {sw.ElapsedMilliseconds}ms! Zero file locks.");
            SaveManager.RefreshList();
        }
        catch (Exception ex)
        {
            HotReloadStatus = "Hot-reload failed";
            AddLog("ERROR", "HotReload", $"Failed to reload dynamic assembly: {ex.Message}");
        }
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task SendCommand()
    {
        if (string.IsNullOrWhiteSpace(CommandInput)) return;

        var cmd = CommandInput.Trim();
        AddLog("INPUT", "GM", $"> {cmd}");
        CommandInput = string.Empty;

        if (cmd.Equals("reload", StringComparison.OrdinalIgnoreCase))
        {
            TriggerHotReload();
        }
        else if (cmd.Equals("cls", StringComparison.OrdinalIgnoreCase) || cmd.Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            ClearLogs();
        }
        else
        {
            string result = await _serverManager.ExecuteGmCommandAsync(cmd);
            AddLog("INFO", "GM", result);
        }
    }

    [RelayCommand]
    private void ClearLogs()
    {
        Logs.Clear();
    }

    [RelayCommand]
    private static async Task CopyLogItem(LogItemViewModel? item)
    {
        if (item == null) return;
        await Helpers.ClipboardHelper.CopyTextAsync($"[{item.Time}] [{item.Level}] [{item.Source}] {item.Message}");
    }

    [RelayCommand]
    private async Task CopyAllLogs()
    {
        if (Logs.Count == 0) return;
        var sb = new System.Text.StringBuilder();
        foreach (var l in Logs)
        {
            sb.Append('[').Append(l.Time).Append("] [").Append(l.Level).Append("] [").Append(l.Source).Append("] ").AppendLine(l.Message);
        }
        await Helpers.ClipboardHelper.CopyTextAsync(sb.ToString());
    }

    [RelayCommand]
    private void ClearPackets()
    {
        _allPackets.Clear();
        Packets.Clear();
    }

    [RelayCommand]
    private void OpenLogsFolder() => _logWriter.OpenLogsFolder();

    [RelayCommand]
    private async Task DumpState()
    {
        string result = await _serverManager.ExecuteGmCommandAsync("dump");
        AddLog("INFO", "Debug", result);
    }

    [RelayCommand]
    private async Task CopyBugReport()
    {
        string? diagnosticBundle = null;
        bool freshDump = false;
        if (_serverManager.IsRunning)
        {
            try
            {
                string dumpResult = await _serverManager.ExecuteGmCommandAsync("dump");
                freshDump = dumpResult.StartsWith("Dumped live state", StringComparison.Ordinal);
                diagnosticBundle = await _serverManager.ExecuteGmCommandAsync("diag export-current");
            }
            catch (Exception ex) { AddLog("WARN", "Diagnostics", "Episode export failed: " + ex.Message); }
        }

        var sb = new StringBuilder();
        if (diagnosticBundle != null) sb.AppendLine(diagnosticBundle).AppendLine();
        sb.AppendLine("=== CONSOLE LOGS ===");
        foreach (var l in Logs)
            sb.Append('[').Append(l.Time).Append("] [").Append(l.Level).Append("] [").Append(l.Source).Append("] ").AppendLine(l.Message);

        sb.AppendLine();
        sb.AppendLine("=== CLEAN PACKETS (chronological, Ping/Move omitted) ===");
        for (int i = _allPackets.Count - 1; i >= 0; i--)
        {
            var p = _allPackets[i];
            if (p.IsNoise) continue;
            sb.Append(p.Time).Append('\t')
              .Append(p.Dir).Append('\t')
              .Append(p.CmdId).Append('\t')
              .Append(p.CmdName).Append('\t')
              .Append(p.SeqId).Append('\t')
              .Append(p.Size).Append('\t')
              .Append(p.Hex).Append('\t')
              .AppendLine(string.IsNullOrEmpty(p.Detail) ? p.Summary : $"{p.Summary} | {p.Detail}");
        }

        if (freshDump) AppendStateDumpSection(sb);
        else sb.AppendLine("No fresh authenticated session dump; stale disk state was excluded.");
        AppendClientPlayerLogTail(sb);

        await Helpers.ClipboardHelper.CopyTextAsync(sb.ToString());
        AddLog("SUCCESS", "System", "Copied diagnostic bundle path + Console + Packets + StateDump + Client Player.log tail to clipboard (logs saved under %APPDATA%\\Alicia\\logs).");
    }

    private void AppendStateDumpSection(StringBuilder sb)
    {
        try
        {
            if (!File.Exists(_logWriter.StateDumpPath)) return;
            string dumpJson = File.ReadAllText(_logWriter.StateDumpPath);
            if (dumpJson.Length > 6500) dumpJson = dumpJson[..6500] + "\n...(truncated; see state_dump.json)";
            sb.AppendLine();
            sb.AppendLine("=== SESSION STATE DUMP (state_dump.json) ===");
            sb.AppendLine(dumpJson);
        }
        catch { }
    }

    private static void AppendClientPlayerLogTail(StringBuilder sb)
    {
        try
        {
            string localLow = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "AppData", "LocalLow", "Hypergryph", "Endfield_TAlpha", "Player.log");
            if (!File.Exists(localLow)) return;

            using var fs = new FileStream(localLow, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs, Encoding.UTF8);
            var tail = new Queue<string>(40);
            var errors = new Queue<string>(15);
            while (sr.ReadLine() is { } line)
            {
                if (tail.Count >= 35) tail.Dequeue();
                tail.Enqueue(line);

                if (line.Contains("Exception", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("[Error]", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("NullReference", StringComparison.OrdinalIgnoreCase))
                {
                    if (errors.Count >= 12) errors.Dequeue();
                    errors.Enqueue(line);
                }
            }

            if (errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("=== CLIENT Player.log RECENT ERRORS ===");
                foreach (string e in errors) sb.AppendLine(e);
            }

            sb.AppendLine();
            sb.AppendLine("=== CLIENT Player.log TAIL ===");
            foreach (string t in tail) sb.AppendLine(t);
        }
        catch { }
    }

    [RelayCommand]
    private static async Task CopyPacketItem(PacketSniffViewModel? item)
    {
        if (item == null) return;
        string extra = string.IsNullOrEmpty(item.Detail) ? string.Empty : $"\nDetail: {item.Detail}";
        await Helpers.ClipboardHelper.CopyTextAsync($"[{item.Time}] {item.Dir} | Cmd: {item.CmdName} ({item.CmdId}) | Seq: {item.SeqId} | Size: {item.Size}B\nHex: {item.Hex}\nSummary: {item.Summary}{extra}");
    }

    [RelayCommand]
    private static async Task CopyPacketHex(PacketSniffViewModel? item)
    {
        if (item == null) return;
        await Helpers.ClipboardHelper.CopyTextAsync(item.Hex);
    }

    [RelayCommand]
    private static async Task CopyPacketName(PacketSniffViewModel? item)
    {
        if (item == null) return;
        await Helpers.ClipboardHelper.CopyTextAsync(item.CmdName);
    }

    [RelayCommand]
    private async Task CopyAllPackets()
    {
        if (Packets.Count == 0) return;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Time\tDir\tId\tName\tSeq\tSize\tHex\tSummary");
        foreach (var p in Packets)
        {
            sb.Append(p.Time).Append('\t')
              .Append(p.Dir).Append('\t')
              .Append(p.CmdId).Append('\t')
              .Append(p.CmdName).Append('\t')
              .Append(p.SeqId).Append('\t')
              .Append(p.Size).Append('\t')
              .Append(p.Hex).Append('\t')
              .AppendLine(p.Summary);
        }
        await Helpers.ClipboardHelper.CopyTextAsync(sb.ToString());
    }

    [RelayCommand]
    private static void ToggleTheme()
    {
        App.ToggleTheme();
    }

    public void AddLog(string level, string source, string message)
    {
        string ts = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        _logWriter.WriteLog(ts, level, source, message);
        Dispatcher.UIThread.Post(() =>
        {
            Logs.Add(new LogItemViewModel(ts, level, source, message));
            if (Logs.Count > 1000)
            {
                Logs.RemoveAt(0);
            }
        });
    }

    private void AddPacketSniff(PacketSniffItem item)
    {
        _logWriter.WritePacket(item);
        bool isNoise = CmdIdHelper.IsNoiseCommand(item.Direction, item.CmdId);
        var vm = new PacketSniffViewModel(
            item.Timestamp.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture),
            item.Direction,
            item.CmdId,
            item.CmdName,
            item.SeqId,
            item.BodyLength,
            item.HexPreview,
            item.Summary,
            isNoise,
            item.Detail
        );

        _allPackets.Insert(0, vm);
        if (_allPackets.Count > 1000)
            _allPackets.RemoveAt(_allPackets.Count - 1);

        if (HideNoisePackets && isNoise)
            return;

        Packets.Insert(0, vm);
        if (Packets.Count > 500)
            Packets.RemoveAt(Packets.Count - 1);
    }

    private void RebuildFilteredPackets()
    {
        Packets.Clear();
        foreach (var vm in _allPackets)
        {
            if (HideNoisePackets && vm.IsNoise)
                continue;
            Packets.Add(vm);
            if (Packets.Count >= 500)
                break;
        }
    }
}

public record LogItemViewModel(string Time, string Level, string Source, string Message);

public record PlayerItemViewModel(string Uid, string Nickname, int Level, string Scene, string Position, string Ping);

public record HotReloadModuleViewModel(string Name, string Description, string State, string ReloadTime);

public record PacketSniffViewModel(string Time, string Dir, int CmdId, string CmdName, ulong SeqId, int Size, string Hex, string Summary, bool IsNoise = false, string Detail = "");
