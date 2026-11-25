using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using Alicia.Core.Network;
using Alicia.Core.Server;

namespace Alicia.App.Services;

public class DynamicServerManager : IDisposable
{
    private AssemblyLoadContext? _alc;
    private IServerHost? _currentHost;

    public IServerHost? CurrentHost => _currentHost;
    public bool IsRunning => _currentHost?.IsRunning == true;

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
    public event Action<PacketSniffItem>? OnPacketSniffed;

    public void LoadAndStart(int configPort, int gamePort)
    {
        StopAndUnload();

        string dllPath = ResolveServerDllPath();
        string pdbPath = Path.ChangeExtension(dllPath, ".pdb");

        // Read bytes directly into memory without file locks
        byte[] dllBytes = File.ReadAllBytes(dllPath);
        byte[]? pdbBytes = File.Exists(pdbPath) ? File.ReadAllBytes(pdbPath) : null;

        string serverDir = Path.GetDirectoryName(dllPath) ?? AppDomain.CurrentDomain.BaseDirectory;
        _alc = new CollectibleServerLoadContext(serverDir);
        using var dllMs = new MemoryStream(dllBytes);
        using var pdbMs = pdbBytes != null ? new MemoryStream(pdbBytes) : null;

        var assembly = _alc.LoadFromStream(dllMs, pdbMs);
        var hostType = assembly.GetType("Alicia.Server.ServerHost")
            ?? throw new InvalidOperationException("Could not find Alicia.Server.ServerHost in assembly");

        _currentHost = (IServerHost)Activator.CreateInstance(hostType)!;
        _currentHost.OnLog += (lvl, src, msg) => OnLog?.Invoke(lvl, src, msg);
        _currentHost.OnPlayerCountChanged += c => OnPlayerCountChanged?.Invoke(c);
        _currentHost.OnPacketSniffed += p => OnPacketSniffed?.Invoke(p);

        _currentHost.Start(configPort, gamePort);
    }

    public System.Threading.Tasks.Task<string> ExecuteGmCommandAsync(string command)
    {
        if (_currentHost == null || !_currentHost.IsRunning)
            return System.Threading.Tasks.Task.FromResult("Server is not running.");

        return _currentHost.ExecuteGmCommandAsync(command);
    }

    public void StopAndUnload()
    {
        if (_currentHost != null)
        {
            try { _currentHost.Stop(); } catch { }
            try { _currentHost.Dispose(); } catch { }
            _currentHost = null;
        }

        if (_alc != null)
        {
            _alc.Unload();
            _alc = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    public void Dispose()
    {
        StopAndUnload();
        GC.SuppressFinalize(this);
    }

    public static string ResolveServerDllPath()
    {
        // 1. Check development source build directory
        string devPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\Alicia.Server\bin\Debug\net11.0\Alicia.Server.dll"));
        if (File.Exists(devPath)) return devPath;

        // 2. Check local application directory
        string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Alicia.Server.dll");
        if (File.Exists(localPath)) return localPath;

        throw new FileNotFoundException($"Cannot locate Alicia.Server.dll (checked {devPath} and {localPath})");
    }

    private sealed class CollectibleServerLoadContext : AssemblyLoadContext
    {
        private readonly string _serverDir;

        public CollectibleServerLoadContext(string serverDir) : base("AliciaServerLoadContext", isCollectible: true)
        {
            _serverDir = serverDir;
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            if (assemblyName.Name == "Alicia.Core" || (assemblyName.Name != null && assemblyName.Name.StartsWith("System", StringComparison.Ordinal)))
            {
                return null;
            }

            string targetPath = Path.Combine(_serverDir, $"{assemblyName.Name}.dll");
            if (File.Exists(targetPath))
            {
                byte[] bytes = File.ReadAllBytes(targetPath);
                return LoadFromStream(new MemoryStream(bytes));
            }

            return null;
        }
    }
}
