using System;
using System.Threading.Tasks;
#if !ALICIA_PUBLIC
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using Alicia.Core.Network;
#endif
using Alicia.Core.Server;

namespace Alicia.App.Services;

public class DynamicServerManager : IDisposable
{
#if ALICIA_PUBLIC
    private Alicia.Server.ServerHost? _currentHost;
#else
    private AssemblyLoadContext? _alc;
    private IServerHost? _currentHost;
#endif

    public IServerHost? CurrentHost => _currentHost;
    public bool IsRunning => _currentHost?.IsRunning == true;

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
#if !ALICIA_PUBLIC
    public event Action<PacketSniffItem>? OnPacketSniffed;
#endif

    public void LoadAndStart(int configPort, int gamePort)
    {
        StopAndUnload();

#if ALICIA_PUBLIC
        _currentHost = new Alicia.Server.ServerHost(diagnosticsEnabled: false);
#else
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
        _currentHost.OnPacketSniffed += p => OnPacketSniffed?.Invoke(p);
#endif
        _currentHost.OnLog += (lvl, src, msg) => OnLog?.Invoke(lvl, src, msg);
        _currentHost.OnPlayerCountChanged += c => OnPlayerCountChanged?.Invoke(c);

        _currentHost.Start(configPort, gamePort);
    }

    public Task<string> ExecuteGmCommandAsync(string command)
    {
        if (_currentHost == null || !_currentHost.IsRunning)
            return Task.FromResult("Server is not running.");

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

#if !ALICIA_PUBLIC
        if (_alc != null)
        {
            _alc.Unload();
            _alc = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
#endif
    }

    public void Dispose()
    {
        StopAndUnload();
        GC.SuppressFinalize(this);
    }

#if !ALICIA_PUBLIC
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
#endif
}
