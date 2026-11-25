using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace Alicia.Server.HotReload;

/// <summary>
/// Loads assemblies directly into memory from byte streams so the physical DLL on disk
/// is NEVER locked by Windows. This allows dotnet build to succeed even while the server is running.
/// </summary>
public sealed class NonLockingAssemblyLoader : IDisposable
{
    private CollectibleContext? _context;

    public Assembly? LoadedAssembly { get; private set; }

    public Assembly LoadFromDisk(string dllPath)
    {
        Unload();

        if (!File.Exists(dllPath))
            throw new FileNotFoundException($"Cannot load module: {dllPath} not found.");

        string pdbPath = Path.ChangeExtension(dllPath, ".pdb");

        // Read all bytes and immediately close the file handle.
        // Windows file lock is 100% released!
        byte[] assemblyBytes = File.ReadAllBytes(dllPath);
        byte[]? pdbBytes = File.Exists(pdbPath) ? File.ReadAllBytes(pdbPath) : null;

        _context = new CollectibleContext();

        using var asmStream = new MemoryStream(assemblyBytes);
        using var pdbStream = pdbBytes != null ? new MemoryStream(pdbBytes) : null;

        LoadedAssembly = _context.LoadFromStream(asmStream, pdbStream);
        return LoadedAssembly;
    }

    public void Unload()
    {
        if (_context != null)
        {
            _context.Unload();
            _context = null;
            LoadedAssembly = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    public void Dispose()
    {
        Unload();
    }

    private sealed class CollectibleContext : AssemblyLoadContext
    {
        public CollectibleContext() : base(isCollectible: true)
        {
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // Resolve shared types from default context (Alicia.Core, Protobuf, etc.)
            return null;
        }
    }
}
