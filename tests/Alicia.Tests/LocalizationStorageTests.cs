using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.LocalizationStorage", Guid.NewGuid().ToString("N"));
    private string Server => Path.Combine(_root, "server");
    private string Legacy => Path.Combine(_root, "appdata");
    private string Target => Path.Combine(Server, "localization-workspace");

    [Fact]
    public void Migration_PreservesAllDataAndBackups_ArchivesOldLocalCatalog_AndRebasesPaths()
    {
        Source();
        Write(Target, "catalog.json", "older local catalog");
        Write(Legacy, "originals/scene.txt", "#1 佩丽卡: 你好");
        Write(Legacy, "translated/scene.txt", "#1 佩丽卡: Привет");
        Write(Legacy, "backups/old/source.json", "precious history");
        string sourceCatalog = File.ReadAllText(Path.Combine(Legacy, "catalog.json"));
        var result = LocalizationStorage.EnsureLocalWorkspace(Server, Legacy);
        Assert.Equal(Target, result);
        Assert.Equal(sourceCatalog, File.ReadAllText(Path.Combine(Target, "catalog.json")));
        Assert.Equal(sourceCatalog, File.ReadAllText(Path.Combine(Legacy, "catalog.json")));
        Assert.Equal("precious history", File.ReadAllText(Path.Combine(Target, "backups/old/source.json")));
        Assert.Equal("#1 佩丽卡: 你好", File.ReadAllText(Path.Combine(Target, "originals/scene.txt")));
        Assert.Equal("#1 佩丽卡: Привет", File.ReadAllText(Path.Combine(Target, "translated/scene.txt")));
        string archive = Assert.Single(Directory.GetDirectories(Server, "localization-workspace.before-migration-*"));
        Assert.Equal("older local catalog", File.ReadAllText(Path.Combine(archive, "catalog.json")));
        var workspace = new LocalizationWorkspace(Target);
        Assert.Equal(Path.Combine(Target, "translated"), workspace.Settings.TranslatedDirectory);
        Assert.Equal("Привет", workspace.Translations["a"].Text);
        Assert.Equal(Path.GetFullPath(Path.Combine(Target, "translated/scene.txt")), workspace.Translations["a"].SourceFile);
    }

    [Fact]
    public void RepeatedStartup_NeverRecopiesOldAppDataOverNewLocalWork()
    {
        Source();
        LocalizationStorage.EnsureLocalWorkspace(Server, Legacy);
        var workspace = new LocalizationWorkspace(Target);
        workspace.SaveTranslations(new()
        {
            ["a"] = new TranslationRecord { TextId = "a", OriginalHash = CatalogJson.Hash("你好"), Text = "Новая редакция" }
        });
        string saved = File.ReadAllText(Path.Combine(Target, "translations.json"));
        LocalizationStorage.EnsureLocalWorkspace(Server, Legacy);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(Target, "translations.json")));
        Assert.Equal("Привет", CatalogJson.Read<Dictionary<string, TranslationRecord>>(Path.Combine(Legacy, "translations.json"))["a"].Text);
    }

    [Fact]
    public void ExistingLocalTranslations_TakePriority_AndBothCopiesRemain()
    {
        Source();
        Write(Target, "translations.json", "{\"local\":{\"TextId\":\"local\",\"Text\":\"Местный перевод\"}}");
        string saved = File.ReadAllText(Path.Combine(Target, "translations.json"));
        LocalizationStorage.EnsureLocalWorkspace(Server, Legacy);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(Target, "translations.json")));
        Assert.True(File.Exists(Path.Combine(Legacy, "translations.json")));
        Assert.Empty(Directory.GetDirectories(Server, "localization-workspace.before-migration-*"));
    }

    [Fact]
    public void CorruptLegacyCatalog_StopsMigration_WithoutTouchingOldOrLocalData()
    {
        Source();
        Write(Legacy, "catalog.json", "{broken");
        Write(Target, "catalog.json", "local data");
        Assert.ThrowsAny<JsonException>(() => LocalizationStorage.EnsureLocalWorkspace(Server, Legacy));
        Assert.Equal("local data", File.ReadAllText(Path.Combine(Target, "catalog.json")));
        Assert.Equal("{broken", File.ReadAllText(Path.Combine(Legacy, "catalog.json")));
        Assert.False(File.Exists(Path.Combine(Target, "storage-migration.json")));
    }

    [Fact]
    public void ExternalTranslatorDirectory_IsCopiedIntoTheServerWorkspace()
    {
        Source();
        string external = Path.Combine(_root, "external-translator");
        Write(external, "ready.txt", "#1 佩丽卡: Привет");
        CatalogJson.WriteAtomic(Path.Combine(Legacy, "settings.json"), new WorkspaceSettings { TranslatedDirectory = external });
        LocalizationStorage.EnsureLocalWorkspace(Server, Legacy);
        Assert.Equal("#1 佩丽卡: Привет", File.ReadAllText(Path.Combine(Target, "translated/ready.txt")));
        Assert.True(File.Exists(Path.Combine(external, "ready.txt")));
        Assert.Equal(Path.Combine(Target, "translated"), new LocalizationWorkspace(Target).Settings.TranslatedDirectory);
    }

    [Fact]
    public void FreshServer_KeepsItsWorkspaceBesideTheServerWithoutAppData()
    {
        Assert.Equal(Target, LocalizationStorage.EnsureLocalWorkspace(Server, Legacy));
        Assert.True(Directory.Exists(Target));
        Assert.False(Directory.Exists(Legacy));
        Assert.Equal(Path.Combine(Target, "translated"), new LocalizationWorkspace(Target).Settings.TranslatedDirectory);
    }

    private void Source()
    {
        Directory.CreateDirectory(Legacy);
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        catalog.Entries["a"] = new TextEntry { Id = "a", Original = "你好", ChineseOriginal = "你好", SourceLanguage = "CN" };
        CatalogJson.WriteAtomic(Path.Combine(Legacy, "catalog.json"), catalog);
        CatalogJson.WriteAtomic(Path.Combine(Legacy, "settings.json"), new WorkspaceSettings { TranslatedDirectory = Path.Combine(Legacy, "translated") });
        CatalogJson.WriteAtomic(Path.Combine(Legacy, "translations.json"), new Dictionary<string, TranslationRecord>
        {
            ["a"] = new() { TextId = "a", OriginalHash = CatalogJson.Hash("你好"), Text = "Привет", SourceFile = Path.Combine(Legacy, "translated/scene.txt") }
        });
    }

    private static void Write(string root, string relative, string text)
    {
        string path = Path.Combine(root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
