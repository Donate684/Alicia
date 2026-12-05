using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Xunit;

namespace Alicia.Tests;

public sealed class AssetArchiveTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "Alicia.AssetArchiveTests", Guid.NewGuid().ToString("N"));

    public AssetArchiveTests()
    {
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void PackAndLoadBundle_MatchesLooseAssetsDirectory()
    {
        string diskRoot = LevelDataLoader.ResolveAssetsRoot();
        Assert.True(Directory.Exists(Path.Combine(diskRoot, "config", "level_data")), $"Expected loose assets directory at '{diskRoot}'.");

        string bundlePath = Path.Combine(_tempDir, AssetArchive.FileName);
        int packedCount = AssetArchive.PackDirectory(diskRoot, bundlePath);
        Assert.True(packedCount > 100);
        Assert.True(File.Exists(bundlePath));

        try
        {
            var diskLevels = new LevelDataLoader();
            diskLevels.LoadFromAssets(diskRoot);
            var diskTables = new TableAssetsLoader();
            diskTables.LoadFromAssets(diskRoot);
            var diskHashes = DiagnosticBundle.FingerprintAssets(diskRoot);

            var bundleLevels = new LevelDataLoader();
            bundleLevels.LoadFromAssets(bundlePath);
            var bundleTables = new TableAssetsLoader();
            bundleTables.LoadFromAssets(bundlePath);
            var bundleHashes = DiagnosticBundle.FingerprintAssets(bundlePath);

            Assert.Equal(diskLevels.Scenes.Count, bundleLevels.Scenes.Count);
            Assert.Equal(diskTables.Characters.Count, bundleTables.Characters.Count);
            Assert.Equal(diskTables.Items.Count, bundleTables.Items.Count);
            Assert.Equal(diskTables.Missions.Count, bundleTables.Missions.Count);
            Assert.Equal(diskTables.Missions.EntryEvidence.Entries.Count, bundleTables.Missions.EntryEvidence.Entries.Count);
            Assert.Equal(diskHashes, bundleHashes);
        }
        finally
        {
            AssetFs.ReleaseBundle(bundlePath);
        }
    }

    [Fact]
    public void CorruptedBundle_ThrowsInvalidDataException()
    {
        string srcDir = Path.Combine(_tempDir, "src");
        Directory.CreateDirectory(Path.Combine(srcDir, "config"));
        File.WriteAllText(Path.Combine(srcDir, "config", "sample.json"), "{\"ok\":true}");

        string bundlePath = Path.Combine(_tempDir, AssetArchive.FileName);
        Assert.Equal(1, AssetArchive.PackDirectory(srcDir, bundlePath));

        byte[] bytes = File.ReadAllBytes(bundlePath);
        bytes[^1] ^= 0xFF;
        File.WriteAllBytes(bundlePath, bytes);

        Assert.Throws<InvalidDataException>(() => AssetArchive.ReadFile(bundlePath));
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
        catch
        {
            // Ignore temp cleanup failures on teardown.
        }
    }
}
