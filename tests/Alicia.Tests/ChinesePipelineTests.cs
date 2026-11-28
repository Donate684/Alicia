using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class ChinesePipelineTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.ChinesePipeline", Guid.NewGuid().ToString("N"));

    [Fact]
    public void DensePackages_NeverSplitScenes_KeepRepeats_AndHaveAtLeast100Rows()
    {
        var source = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        for (int scene = 0; scene < 12; scene++)
        {
            var group = source.Group("Сюжет", "scene_" + scene, "Scene " + scene);
            for (int line = 0; line < 40; line++)
                Add(source, group, scene + "_" + line, "英文", line == 1 ? "重复" : "中文" + scene + "_" + line, "scene_" + scene);
        }
        // A scene previously spread over two old collections is reunited before packaging.
        var extra = source.Group("Сюжет", "other", "Other");
        Add(source, extra, "extra", "Another", "同一场景的结尾", "scene_0");
        var catalog = ChineseCatalog.Create(source);
        Assert.All(catalog.Groups, group => Assert.True(CatalogPresentation.Rows(catalog, group).Count >= 100));
        Assert.Equal(481, catalog.Groups.Sum(group => CatalogPresentation.Rows(catalog, group).Count));
        Assert.Equal(12, catalog.Groups.SelectMany(group => group.Lines).Count(line => catalog.Entries[line.TextId].Original == "重复"));
        foreach (string scene in source.Groups.SelectMany(group => group.Lines).Select(line => line.SectionKey).Distinct())
            Assert.Single(catalog.Groups, group => group.Lines.Any(line => line.SectionKey == scene));
        Assert.All(catalog.Entries.Values, entry => Assert.Equal("CN", entry.SourceLanguage));
        Assert.Equal("英文", source.Entries["0_0"].Original); // Conversion does not mutate the old database.
    }

    [Fact]
    public void DefaultWorkflow_ExportsNumberNameText_AndInstallsOnlyChineseTextKeys()
    {
        var workspace = Workspace();
        Assert.Equal(TxtExchange.LayoutVersion, workspace.Settings.OriginalsLayoutVersion);
        Assert.Equal("CN", workspace.Catalog!.SourceLanguage);
        string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.txt"));
        string text = File.ReadAllText(file);
        Assert.Contains("#1 佩丽卡: 你好{0}", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Hello", text, StringComparison.Ordinal);
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(file)),
            text.Replace("你好{0}", "Привет {0}", StringComparison.Ordinal));
        var report = TxtExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal(2, report.Imported); // Same Chinese, different English: both game IDs are covered.
        var snapshot = ClientTranslationInstaller.BuildSnapshot(workspace);
        Assert.Empty(snapshot.ById);
        Assert.Equal("Привет {0}", snapshot.ByText["你好{0}"]);
        Assert.DoesNotContain("Hello {0}", snapshot.ByText.Keys);
        string client = Path.Combine(_root, "Client");
        Directory.CreateDirectory(client);
        File.WriteAllText(Path.Combine(client, "Endfield_TAlpha.exe"), "fixture");
        File.WriteAllText(Path.Combine(client, "version.dll"), "fixture loader");
        string patch = Path.Combine(_root, "ext.dll");
        File.WriteAllText(patch, "fixture patch");
        var installed = new ClientTranslationInstaller(_ => false).Install(workspace, client, patch);
        Assert.Equal(1, installed.Entries);
        var deployed = CatalogJson.Read<ClientTranslationSnapshot>(Path.Combine(client, "alicia_ru.json"));
        Assert.Empty(deployed.ById);
        Assert.Equal("Привет {0}", deployed.ByText["你好{0}"]);
        Assert.Equal(2, TxtExchange.Import(workspace).Unchanged);
        var mapping = CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json"));
        TxtExchange.Export(workspace);
        Assert.Equal(text, File.ReadAllText(file));
        Assert.Equal(mapping.Lines.Count, CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json")).Lines.Count);
        workspace.Update(workspace.Catalog);
        Assert.Equal(text, File.ReadAllText(file));
    }

    [Theory]
    [InlineData("parameter")]
    [InlineData("speaker")]
    [InlineData("number")]
    [InlineData("missing-row")]
    public void BrokenBatch_IsRejectedWithoutApplyingEvenTheOtherValidFile(string damage)
    {
        var workspace = Workspace();
        string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.txt"));
        string text = File.ReadAllText(file).Replace("你好{0}", "Привет {0}", StringComparison.Ordinal);
        text = damage switch
        {
            "parameter" => text.Replace("{0}", "", StringComparison.Ordinal),
            "speaker" => text.Replace("佩丽卡", "Имя", StringComparison.Ordinal),
            "number" => text + "#999999 旁白: Перевод\n",
            _ => text[..text.IndexOf('\n')]
        };
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(file)), text);
        string valid = File.ReadAllLines(file).First(row => row.Contains("你好", StringComparison.Ordinal))
            .Replace("你好{0}", "Привет {0}", StringComparison.Ordinal);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "valid.txt"), valid);
        Assert.NotEmpty(TxtExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void ChineseChanges_StaleTheTranslation_AndRejectTheOldNumberedSource()
    {
        var workspace = Workspace();
        string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.txt"));
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(file)),
            File.ReadAllText(file).Replace("你好{0}", "Привет {0}", StringComparison.Ordinal));
        Assert.Equal(2, TxtExchange.Import(workspace).Imported);
        var changed = ChineseCatalog.Create(workspace.Catalog!);
        changed.Entries["a"].Original = "再见{0}";
        changed.Entries["a"].ChineseOriginal = "再见{0}";
        workspace.Update(changed);
        Assert.Equal("Оригинал изменился", workspace.TranslationStatus(workspace.Catalog!.Entries["a"]));
        Assert.NotEmpty(TxtExchange.Import(workspace).Errors);
    }

    [Fact]
    public void ChineseSources_AreInstalledSeparatelyFromRussianPairs_AndRetainUntranslatedRows()
    {
        var workspace = Workspace();
        workspace.SaveTranslations(new() { ["a"] = new TranslationRecord
        {
            TextId = "a", OriginalHash = CatalogJson.Hash("你好{0}"), Text = "Привет {0}"
        } });
        TranslationCompletion.SetNotRequired(workspace, ["name"], true);
        string saved = File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json"));
        string client = Path.Combine(_root, "Client");
        Directory.CreateDirectory(client);
        File.WriteAllText(Path.Combine(client, ClientTranslationInstaller.ExecutableName), "test executable");
        File.WriteAllText(Path.Combine(client, "version.dll"), "test loader");
        string patch = Path.Combine(_root, "ext.dll");
        File.WriteAllText(patch, "test patch");
        var installer = new ClientTranslationInstaller(_ => false);
        installer.Install(workspace, client, patch);
        string sourceFile = Path.Combine(client, ClientTranslationInstaller.ChineseSourcesName);
        string languageFile = Path.Combine(client, ClientTranslationInstaller.LanguageSettingsName);
        Assert.Contains("ChineseSimplified", File.ReadAllText(languageFile), StringComparison.Ordinal);
        var sources = CatalogJson.Read<ClientChineseSources>(sourceFile);
        Assert.Equal("你好{0}", sources.ById["a"]);
        Assert.Equal("你好{0}", sources.ById["b"]);
        Assert.Equal("佩丽卡", sources.ById["name"]);
        Assert.DoesNotContain("missing", sources.ById.Keys);
        Assert.DoesNotContain("Привет {0}", sources.ById.Values);
        var russian = CatalogJson.Read<ClientTranslationSnapshot>(Path.Combine(client, ClientTranslationInstaller.SnapshotName));
        Assert.Empty(russian.ById);
        Assert.Equal("Привет {0}", russian.ByText["你好{0}"]);
        Assert.DoesNotContain("Hello {0}", russian.ByText.Keys);
        string previousSource = File.ReadAllText(sourceFile);
        File.WriteAllText(languageFile, "{\"TextLanguage\":\"Default\"}");
        installer.Install(workspace, client, patch);
        Assert.Contains("Default", File.ReadAllText(languageFile), StringComparison.Ordinal);
        Assert.Contains(Directory.GetFiles(Path.Combine(workspace.DirectoryPath, "backups"),
            ClientTranslationInstaller.ChineseSourcesName, SearchOption.AllDirectories), file => File.ReadAllText(file) == previousSource);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json")));
    }

    private LocalizationWorkspace Workspace()
    {
        var source = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = source.Group("Сюжет", "scene", "Scene");
        Add(source, group, "name", "Perlica", "佩丽卡", "scene");
        Add(source, group, "a", "Hello {0}", "你好{0}", "scene");
        Add(source, group, "b", "Different English {0}", "你好{0}", "scene");
        Add(source, group, "missing", "Only English", "", "scene");
        // Put the dialogue first so the exported format is explicit in the test.
        group.Lines = group.Lines.Skip(1).Concat(group.Lines.Take(1)).ToList();
        var workspace = new LocalizationWorkspace(_root);
        workspace.Update(source);
        Assert.DoesNotContain("missing", workspace.Catalog!.Entries.Keys);
        return workspace;
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string english, string chinese, string scene)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = english, ChineseOriginal = chinese };
        group.Add(id, "Реплика", "fixture/" + id, speaker: "Perlica");
        group.Lines[^1].SectionKey = scene;
        group.Lines[^1].SectionTitle = scene;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
