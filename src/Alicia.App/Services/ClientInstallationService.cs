using System;
using System.Diagnostics;
using System.IO;
using Alicia.Core.Server;

namespace Alicia.App.Services;

public sealed record ClientInstallInspection(
    string? ClientDirectory,
    ClientSyncState State,
    bool HasBundle,
    bool IsGameRunning);

/// <summary>
/// Manages client folder selection, SHA-256 verified unpacking/updating from <c>client.alice</c>,
/// and launching <c>Endfield_TAlpha.exe</c>.
/// </summary>
public static class ClientInstallationService
{
    public static bool IsGameRunning()
    {
        var processes = Process.GetProcessesByName("Endfield_TAlpha");
        try
        {
            return processes.Length > 0;
        }
        finally
        {
            foreach (var p in processes)
                p.Dispose();
        }
    }

    public static string? TryFindClientDirectory()
    {
        try
        {
            return GameLanguagePreferences.FindClientDirectory();
        }
        catch
        {
            return null;
        }
    }

    public static ClientInstallInspection Inspect()
    {
        string? clientDir = TryFindClientDirectory();
        string? bundlePath = ClientArchive.ResolveBundlePath();
        bool gameRunning = IsGameRunning();

        if (string.IsNullOrWhiteSpace(clientDir))
            return new(null, ClientSyncState.ClientNotSelected, bundlePath != null, gameRunning);

        if (bundlePath == null)
            return new(clientDir, ClientSyncState.BundleMissing, false, gameRunning);

        try
        {
            var archive = ClientArchive.ReadFile(bundlePath);
            var state = archive.InspectClient(clientDir);
            return new(clientDir, state, true, gameRunning);
        }
        catch
        {
            return new(clientDir, ClientSyncState.BundleMissing, false, gameRunning);
        }
    }

    public static ClientSyncResult SyncConfiguredClient()
    {
        string? clientDir = TryFindClientDirectory();
        if (string.IsNullOrWhiteSpace(clientDir))
            return new(ClientSyncState.ClientNotSelected, []);

        string? bundlePath = ClientArchive.ResolveBundlePath();
        if (bundlePath == null)
            return new(ClientSyncState.BundleMissing, []);

        try
        {
            var archive = ClientArchive.ReadFile(bundlePath);
            return archive.SyncToClient(clientDir, IsGameRunning());
        }
        catch (Exception ex)
        {
            return new(ClientSyncState.BundleMissing, [], ex.Message);
        }
    }

    public static string SelectClientDirectory(string selectedPath) =>
        GameLanguagePreferences.SaveClientDirectory(selectedPath);

    public static void LaunchGame(string clientDirectory)
    {
        string exePath = Path.Combine(clientDirectory, ClientArchive.ClientExecutable);
        if (!File.Exists(exePath))
            throw new FileNotFoundException($"Не найден {ClientArchive.ClientExecutable}.", exePath);

        Process.Start(new ProcessStartInfo
        {
            FileName = exePath,
            WorkingDirectory = clientDirectory,
            UseShellExecute = true
        });
    }
}
