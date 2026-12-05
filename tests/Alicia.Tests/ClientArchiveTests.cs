using Alicia.App.Services;
using Alicia.Core.Server;
using Xunit;

namespace Alicia.Tests;

public sealed class ClientArchiveTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "Alicia.ClientArchiveTests", Guid.NewGuid().ToString("N"));
    private readonly IDisposable _isolatedRoot;

    public ClientArchiveTests()
    {
        Directory.CreateDirectory(_tempDir);
        _isolatedRoot = SaveBackupManager.UseIsolatedRoot(Path.Combine(_tempDir, "user"));
    }

    [Fact]
    public void PackInstallUpdateAndGameRunningGuard_WorkEndToEnd()
    {
        string distDir = Path.Combine(_tempDir, "dist");
        Directory.CreateDirectory(distDir);
        File.WriteAllBytes(Path.Combine(distDir, "version.dll"), "version-v1"u8.ToArray());
        File.WriteAllBytes(Path.Combine(distDir, "ext.dll"), "ext-v1"u8.ToArray());
        File.WriteAllBytes(Path.Combine(distDir, "ru_font.ttf"), "font-v1"u8.ToArray());
        string translationPath = Path.Combine(_tempDir, "alicia_ru.json");
        File.WriteAllText(translationPath, "{\"1\":\"Привет\"}");

        string bundlePath = Path.Combine(_tempDir, ClientArchive.FileName);
        Assert.Equal(4, ClientArchive.PackFiles(distDir, translationPath, bundlePath));

        var archive = ClientArchive.ReadFile(bundlePath);
        string clientDir = Path.Combine(_tempDir, "Game", "Client");
        Directory.CreateDirectory(clientDir);

        Assert.Equal(ClientSyncState.ClientNotSelected, archive.InspectClient(clientDir));
        File.WriteAllText(Path.Combine(clientDir, ClientArchive.ClientExecutable), "exe");

        Assert.Equal(ClientSyncState.NeedsInstall, archive.InspectClient(clientDir));
        var blocked = archive.SyncToClient(clientDir, isGameRunning: true);
        Assert.Equal(ClientSyncState.GameRunning, blocked.State);
        Assert.False(File.Exists(Path.Combine(clientDir, "ext.dll")));

        var installed = archive.SyncToClient(clientDir, isGameRunning: false);
        Assert.Equal(ClientSyncState.UpToDate, installed.State);
        Assert.Equal(4, installed.UpdatedFiles.Count);
        Assert.Equal(ClientSyncState.UpToDate, archive.InspectClient(clientDir));

        File.WriteAllText(Path.Combine(clientDir, "alicia_ru.json"), "{\"1\":\"Old\"}");
        Assert.Equal(ClientSyncState.NeedsUpdate, archive.InspectClient(clientDir));

        var updated = archive.SyncToClient(clientDir, isGameRunning: false);
        Assert.Equal(ClientSyncState.UpToDate, updated.State);
        Assert.Equal(["alicia_ru.json"], updated.UpdatedFiles);
        Assert.Equal("{\"1\":\"Привет\"}", File.ReadAllText(Path.Combine(clientDir, "alicia_ru.json")));
    }

    [Fact]
    public void SaveClientDirectory_ResolvesParentGameRootAndDirectClientFolder()
    {
        string gameRoot = Path.Combine(_tempDir, "Endfield");
        string clientDir = Path.Combine(gameRoot, "Client");
        Directory.CreateDirectory(clientDir);
        File.WriteAllText(Path.Combine(clientDir, ClientArchive.ClientExecutable), "exe");

        string resolvedFromRoot = GameLanguagePreferences.SaveClientDirectory(gameRoot);
        Assert.Equal(Path.GetFullPath(clientDir), resolvedFromRoot);
        Assert.Equal(resolvedFromRoot, GameLanguagePreferences.FindClientDirectory());

        string resolvedFromExe = GameLanguagePreferences.SaveClientDirectory(Path.Combine(clientDir, ClientArchive.ClientExecutable));
        Assert.Equal(Path.GetFullPath(clientDir), resolvedFromExe);
    }

    [Fact]
    public void CorruptedClientBundle_ThrowsInvalidDataException()
    {
        string distDir = Path.Combine(_tempDir, "dist");
        Directory.CreateDirectory(distDir);
        File.WriteAllBytes(Path.Combine(distDir, "version.dll"), [1, 2, 3]);
        File.WriteAllBytes(Path.Combine(distDir, "ext.dll"), [4, 5, 6]);
        File.WriteAllBytes(Path.Combine(distDir, "ru_font.ttf"), [7, 8, 9]);
        string translationPath = Path.Combine(_tempDir, "alicia_ru.json");
        File.WriteAllText(translationPath, "{}");

        string bundlePath = Path.Combine(_tempDir, ClientArchive.FileName);
        ClientArchive.PackFiles(distDir, translationPath, bundlePath);
        byte[] bytes = File.ReadAllBytes(bundlePath);
        bytes[^1] ^= 0xFF;
        File.WriteAllBytes(bundlePath, bytes);

        Assert.Throws<InvalidDataException>(() => ClientArchive.ReadFile(bundlePath));
    }

    public void Dispose()
    {
        _isolatedRoot.Dispose();
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
        catch
        {
            // Ignore temp cleanup errors on teardown.
        }
    }
}
