using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Alicia.Server.HotReload;

public sealed class HotReloadEngine : IDisposable
{
    private readonly NonLockingAssemblyLoader _loader = new();
    private FileSystemWatcher? _watcher;
    private Timer? _debounceTimer;
    private string? _watchedPath;

    public event Action<Assembly>? OnModuleReloaded;
    public event Action<string>? OnLog;

    public bool IsWatching => _watcher != null && _watcher.EnableRaisingEvents;

    public void WatchModule(string dllPath)
    {
        _watchedPath = dllPath;
        string directory = Path.GetDirectoryName(Path.GetFullPath(dllPath))!;
        string fileName = Path.GetFileName(dllPath);

        Directory.CreateDirectory(directory);

        _watcher?.Dispose();
        _watcher = new FileSystemWatcher(directory, fileName)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
        };

        _watcher.Changed += (_, _) => DebounceReload();
        _watcher.Created += (_, _) => DebounceReload();
        _watcher.EnableRaisingEvents = true;

        OnLog?.Invoke($"[HotReload] File watcher active on: {fileName} (Non-locking mode)");

        // Initial in-memory load if file exists
        if (File.Exists(dllPath))
        {
            ReloadNow();
        }
    }

    private void DebounceReload()
    {
        _debounceTimer?.Dispose();
        // Wait 250ms after file writes complete (ensures MSBuild finished writing the output)
        _debounceTimer = new Timer(_ =>
        {
            try
            {
                ReloadNow();
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"[HotReload] Auto-reload failed: {ex.Message}");
            }
        }, null, 250, Timeout.Infinite);
    }

    public void ReloadNow()
    {
        if (string.IsNullOrEmpty(_watchedPath) || !File.Exists(_watchedPath)) return;

        var start = DateTime.UtcNow;
        var asm = _loader.LoadFromDisk(_watchedPath);
        var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;

        OnLog?.Invoke($"[HotReload] In-memory reload successful ({elapsed:F1}ms). 0 locks held on disk.");
        OnModuleReloaded?.Invoke(asm);
    }

    public void Dispose()
    {
        _debounceTimer?.Dispose();
        _watcher?.Dispose();
        _loader.Dispose();
    }
}
