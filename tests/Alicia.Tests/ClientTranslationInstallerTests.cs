using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class ClientTranslationInstallerTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.ClientTranslations", Guid.NewGuid().ToString("N"));
    private string Client => Path.Combine(_root, "Client");
    private string Patch => Path.Combine(_root, "new-ext.dll");

    [Fact]
    public void Install_DeploysPatchAndSnapshot_AndBacksUpOldClientFiles()
    {
        var workspace = Workspace();
        File.WriteAllText(Path.Combine(Client, "ext.dll"), "previous patch");
        File.WriteAllText(Path.Combine(Client, ClientTranslationInstaller.SnapshotName), "previous dictionary");
        var result = new ClientTranslationInstaller(_ => false).Install(workspace, Client, Patch);

        Assert.True(result.PatchUpdated);
        Assert.Equal(1, result.Entries);
        Assert.Equal("new patch", File.ReadAllText(Path.Combine(Client, "ext.dll")));
        var snapshot = Snapshot();
        Assert.Equal("<color=red>Привет {0}</color>", snapshot.ById["a"]);
        Assert.Equal(snapshot.ById["a"], snapshot.ByText["<color=red>Hello {0}</color>"]);
        Assert.Equal(snapshot.ById["a"], snapshot.ByText["你好{0}"]);
        string backup = Assert.Single(Directory.GetDirectories(Path.Combine(workspace.DirectoryPath, "backups"), "client-install-*"));
        Assert.Equal("previous patch", File.ReadAllText(Path.Combine(backup, "ext.dll")));
        Assert.Equal("previous dictionary", File.ReadAllText(Path.Combine(backup, ClientTranslationInstaller.SnapshotName)));
        Assert.Equal(Client, new LocalizationWorkspace(workspace.DirectoryPath).Settings.ClientDirectory);
    }

    [Fact]
    public void RunningGame_RejectsPatchReplacement_BeforeWritingAnything()
    {
        var workspace = Workspace();
        File.WriteAllText(Path.Combine(Client, "ext.dll"), "previous patch");

        Assert.Throws<InvalidOperationException>(() => new ClientTranslationInstaller(_ => true).Install(workspace, Client, Patch));

        Assert.Equal("previous patch", File.ReadAllText(Path.Combine(Client, "ext.dll")));
        Assert.False(File.Exists(Path.Combine(Client, ClientTranslationInstaller.SnapshotName)));
    }

    [Fact]
    public void RunningGame_UpdatesSnapshot_WhenInstalledPatchAlreadyMatches()
    {
        var workspace = Workspace();
        var installer = new ClientTranslationInstaller(_ => false);
        installer.Install(workspace, Client, Patch);
        var next = workspace.Translations["a"];
        next.Text = "Новый перевод {0}";
        workspace.SaveTranslations(new() { ["a"] = next });

        var result = new ClientTranslationInstaller(_ => true).Install(workspace, Client, Patch);

        Assert.False(result.PatchUpdated);
        Assert.True(result.GameRunning);
        Assert.Equal(next.Text, Snapshot().ById["a"]);
    }

    [Fact]
    public void ExactDuplicates_ShareTranslation_WhileConflictingTranslationsRemainSeparate()
    {
        var workspace = Workspace();
        workspace.Catalog!.Entries["b"] = new TextEntry
        {
            Id = "b", Original = workspace.Catalog.Entries["a"].Original, ChineseOriginal = "另一个意思"
        };
        var partial = ClientTranslationInstaller.BuildSnapshot(workspace);
        Assert.Contains(workspace.Catalog.Entries["a"].Original, partial.ByText.Keys);
        Assert.Equal(2, partial.ById.Count);
        Assert.Equal(partial.ById["a"], partial.ById["b"]);
        Assert.Single(workspace.Translations); // Runtime propagation does not rewrite the translator's database.

        workspace.SaveTranslations(new()
        {
            ["b"] = new TranslationRecord { TextId = "b", OriginalHash = CatalogJson.Hash(workspace.Catalog.Entries["b"].Original), Text = "Другой смысл" }
        });
        var ambiguous = ClientTranslationInstaller.BuildSnapshot(workspace);
        Assert.DoesNotContain(workspace.Catalog.Entries["a"].Original, ambiguous.ByText.Keys);
        Assert.Equal(2, ambiguous.ById.Count);
    }

    [Fact]
    public void StaleTranslations_AreExcludedFromBothIdAndTextMappings()
    {
        var workspace = Workspace();
        workspace.Catalog!.Entries["a"].Original = "Changed";
        var snapshot = ClientTranslationInstaller.BuildSnapshot(workspace);
        Assert.Empty(snapshot.ById);
        Assert.Empty(snapshot.ByText);
        Assert.Throws<InvalidOperationException>(() => new ClientTranslationInstaller(_ => false).Install(workspace, Client, Patch));
    }

    [Fact]
    public void Disable_EmitsEmptySnapshot_WithoutTouchingUserTranslationsOrPatch()
    {
        var workspace = Workspace();
        var installer = new ClientTranslationInstaller(_ => false);
        installer.Install(workspace, Client, Patch);
        string savedTranslations = File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json"));

        ClientTranslationInstaller.Disable(workspace, Client);

        Assert.Empty(Snapshot().ById);
        Assert.Empty(Snapshot().ByText);
        Assert.Equal(savedTranslations, File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json")));
        Assert.Equal("new patch", File.ReadAllText(Path.Combine(Client, "ext.dll")));
    }

    [Fact]
    public void MissingLoaderOrExecutable_RejectsInstallation()
    {
        var workspace = Workspace();
        File.Delete(Path.Combine(Client, "version.dll"));
        Assert.Throws<FileNotFoundException>(() => new ClientTranslationInstaller(_ => false).Install(workspace, Client, Patch));
        Assert.False(File.Exists(Path.Combine(Client, ClientTranslationInstaller.SnapshotName)));
        File.Delete(Path.Combine(Client, ClientTranslationInstaller.ExecutableName));
        Assert.Throws<FileNotFoundException>(() => new ClientTranslationInstaller(_ => false).Install(workspace, Client, Patch));
    }

    private LocalizationWorkspace Workspace()
    {
        Directory.CreateDirectory(Client);
        File.WriteAllText(Path.Combine(Client, ClientTranslationInstaller.ExecutableName), "fixture executable");
        File.WriteAllText(Path.Combine(Client, "version.dll"), "fixture loader");
        File.WriteAllText(Patch, "new patch");
        var catalog = new TextCatalog { Root = _root, GroupingVersion = CatalogOrganizer.Version };
        catalog.Entries["a"] = new TextEntry { Id = "a", Original = "<color=red>Hello {0}</color>", ChineseOriginal = "你好{0}" };
        catalog.Group("Интерфейс", "fixture", "fixture").Add("a", "Text", "fixture");
        var workspace = new LocalizationWorkspace(Path.Combine(_root, "database"));
        workspace.UpdateLegacyAss(catalog);
        workspace.SaveTranslations(new()
        {
            ["a"] = new TranslationRecord
            {
                TextId = "a", OriginalHash = CatalogJson.Hash(catalog.Entries["a"].Original), Text = "<color=red>Привет {0}</color>"
            }
        });
        return workspace;
    }

    private ClientTranslationSnapshot Snapshot() => CatalogJson.Read<ClientTranslationSnapshot>(Path.Combine(Client, ClientTranslationInstaller.SnapshotName));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
