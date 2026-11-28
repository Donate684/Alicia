using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationBilingualTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.BilingualTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void Scanner_PairsEnglishAndChineseById_AndRetainsChineseOnlyEntries()
    {
        Tables(new() { ["a"] = "Hello", ["b"] = "World" },
            new() { ["b"] = "世界", ["a"] = "你好", ["cn-only"] = "中文独有" });

        var catalog = new CatalogScanner().Scan(_root);

        Assert.Equal("Hello", catalog.Entries["a"].Original);
        Assert.Equal("你好", catalog.Entries["a"].ChineseOriginal);
        Assert.Equal("世界", catalog.Entries["b"].ChineseOriginal);
        Assert.Equal("CN", catalog.Entries["cn-only"].SourceLanguage);
        Assert.Equal("中文独有", catalog.Entries["cn-only"].Original);
    }

    [Fact]
    public void Export_ChineseOnly_ImportsRussian_AndRestoresEnglishMarkupAndRuntimeMapping()
    {
        var workspace = Workspace("<color=red>Hello {0}</color>", "<color=blue>你好{0}</color>");
        var source = SingleSource(workspace);
        Assert.Equal("⟦P0⟧你好⟦P1⟧⟦P2⟧", source.ExportedText);
        Assert.DoesNotContain("Hello", Original(workspace), StringComparison.Ordinal);
        Assert.Contains(source.ExportedText, Original(workspace), StringComparison.Ordinal);

        Translate(workspace, source.ExportedText, "⟦P0⟧Привет ⟦P1⟧⟦P2⟧");
        var report = AssExchange.Import(workspace);

        Assert.Empty(report.Errors);
        Assert.Empty(report.Conflicts);
        Assert.Equal(1, report.Imported);
        Assert.Equal("<color=red>Привет {0}</color>", workspace.Translations["a"].Text);
        Assert.Equal(workspace.Translations["a"].Text, workspace.BuildReadyDictionary()["a"]);
        var snapshot = ClientTranslationInstaller.BuildSnapshot(workspace);
        Assert.Equal("<color=red>Привет {0}</color>", snapshot.ByText["<color=red>Hello {0}</color>"]);
    }

    [Fact]
    public void UntouchedDoubleSource_IsNotImported_AndDoesNotRequireTokensTwice()
    {
        var workspace = Workspace("Hello {0}", "你好{0}");
        Translate(workspace, "never present", "unused");

        var report = AssExchange.Import(workspace);

        Assert.Empty(report.Errors);
        Assert.Empty(workspace.Translations);
        Assert.Equal(1, report.SourceNotTranslated);
    }

    [Theory]
    [InlineData("EN: Привет\\NCN: 你好")]
    [InlineData("Привет\\NCN: 你好")]
    [InlineData("EN: Привет")]
    [InlineData("CN: 你好")]
    public void PartlyTranslatedBilingualSource_IsRejected(string translated)
    {
        var workspace = Workspace("Hello", "你好");
        Translate(workspace, SingleSource(workspace).ExportedText, translated);

        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void SingleRussian_CanContainItsOwnLineBreaks()
    {
        var workspace = Workspace("Hello", "你好");
        Translate(workspace, SingleSource(workspace).ExportedText, "Привет\\Nмир");
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal("Привет\nмир", workspace.Translations["a"].Text);
    }

    [Fact]
    public void MissingChinese_DoesNotInventReferenceText()
    {
        var workspace = Workspace("Hello", "");
        var source = SingleSource(workspace);
        Assert.Empty(source.ChineseEncoded);
        Assert.Equal("【中文缺失】", source.ExportedText);
        Assert.DoesNotContain("Hello", Original(workspace), StringComparison.Ordinal);
        Translate(workspace, "never present", "unused");
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void ExactEnglishDuplicates_RetainDistinctChineseReferences_AndOneRussianResult()
    {
        var workspace = Workspace("Hello", "你好", duplicate: true);
        var source = SingleSource(workspace);
        Assert.Equal(2, source.ChineseEncoded.Count);
        Assert.Equal("你好\\N您好", source.ExportedText);
        Translate(workspace, source.ExportedText, "Привет");
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal(2, report.Imported);
        Assert.Equal(workspace.Translations["a"].Text, workspace.Translations["b"].Text);
    }

    [Fact]
    public void Regroup_RefreshesChineseInExistingCatalog_WithoutStalingRussianTranslations()
    {
        var workspace = Workspace("Hello", "你好");
        Translate(workspace, SingleSource(workspace).ExportedText, "Привет");
        Assert.Equal(1, AssExchange.Import(workspace).Imported);
        string oldBundle = Manifest(workspace).Bundle;
        Tables(new() { ["a"] = "Hello" }, new() { ["a"] = "您好" });

        var change = workspace.UpdateLegacyAss(workspace.Catalog!);

        Assert.Contains("a", change.ContextChanged);
        Assert.NotEmpty(change.OriginalsExport);
        Assert.NotEqual(oldBundle, Manifest(workspace).Bundle);
        Assert.Equal("您好", SingleSource(workspace).ExportedText);
        Assert.Equal("Переведено", workspace.TranslationStatus(workspace.Catalog!.Entries["a"]));
        Assert.Equal("Привет", workspace.BuildReadyDictionary()["a"]);
        // Historical bilingual files still import using their original persisted mapping.
        Assert.True(File.Exists(Path.Combine(workspace.AssManifestsDirectory, oldBundle + ".json")));
        var historical = AssExchange.Import(workspace);
        Assert.Empty(historical.Errors);
        Assert.Equal(1, historical.Unchanged);
        Assert.Empty(workspace.UpdateLegacyAss(workspace.Catalog!).OriginalsExport);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void EditorStripsMetadata_ResolvesActiveFilename_RegardlessOfTitle(bool keepBundle, bool removeTitle)
    {
        var workspace = Workspace("Hello", "你好");
        string original = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
        string translated = string.Join('\n', File.ReadAllLines(original).Where(line =>
            !line.StartsWith("; Alicia-File:", StringComparison.Ordinal) &&
            (keepBundle || !line.StartsWith("; Alicia-Bundle:", StringComparison.Ordinal))))
            .Replace(SingleSource(workspace).ExportedText, "Привет", StringComparison.Ordinal);
        translated = string.Join('\n', translated.Split('\n').Select(line => line.StartsWith("Title:", StringComparison.Ordinal)
            ? removeTitle ? "" : "Title: Перезаписано SONOKO" : line));
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(original)), translated);

        var report = AssExchange.Import(workspace);

        Assert.Empty(report.Errors);
        Assert.Equal(1, report.Imported);
        Assert.Equal("Привет", workspace.Translations["a"].Text);
    }

    [Theory]
    [InlineData("filename")]
    [InlineData("time")]
    public void EditorStripsMetadata_DoesNotGuessOrBypassStructureChecks(string damage)
    {
        var workspace = Workspace("Hello", "你好");
        string original = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
        string translated = string.Join('\n', File.ReadAllLines(original).Where(line => !line.StartsWith("; Alicia-", StringComparison.Ordinal)))
            .Replace(SingleSource(workspace).ExportedText, "Привет", StringComparison.Ordinal);
        if (damage == "time") translated = translated.Replace("0:00:04.00", "0:00:03.00", StringComparison.Ordinal);
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory,
            damage == "filename" ? "renamed.ass" : Path.GetFileName(original)), translated);

        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void ChineseSource_ReordersParameters_AndIncludesMissingEnglishTokensOnce()
    {
        var workspace = Workspace("Hello {0} and {1} <b>now</b>", "你好{1}与{0}");
        var source = SingleSource(workspace);
        Assert.Equal("你好⟦P1⟧与⟦P0⟧⟦P2⟧⟦P3⟧", source.ExportedText);
        Translate(workspace, source.ExportedText, "Привет ⟦P1⟧ и ⟦P0⟧ ⟦P2⟧сейчас⟦P3⟧");
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal("Привет {1} и {0} <b>сейчас</b>", workspace.Translations["a"].Text);
    }

    [Fact]
    public void Reexport_PinsEditorStrippedFileToOldSource_BeforeUpdatingActiveFilename()
    {
        var workspace = Workspace("Hello", "你好");
        string oldBundle = Manifest(workspace).Bundle;
        string original = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
        string edited = string.Join('\n', File.ReadAllLines(original).Where(line => !line.StartsWith("; Alicia-", StringComparison.Ordinal)));
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        string translated = Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(original));
        File.WriteAllText(translated, edited);
        Tables(new() { ["a"] = "Hello" }, new() { ["a"] = "您好" });
        workspace.UpdateLegacyAss(workspace.Catalog!);
        Assert.Contains("; Alicia-Bundle: " + oldBundle, File.ReadAllText(translated), StringComparison.Ordinal);
        Assert.NotEqual(oldBundle, Manifest(workspace).Bundle);
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal(1, report.SourceNotTranslated);
        Assert.Empty(workspace.Translations);
    }

    private LocalizationWorkspace Workspace(string english, string chinese, bool duplicate = false)
    {
        Tables(new() { ["a"] = english, ["b"] = english }, new() { ["a"] = chinese, ["b"] = "您好" });
        var catalog = new TextCatalog { Root = _root, GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Сюжет", "fixture", "Разговор");
        foreach (string id in duplicate ? new[] { "a", "b" } : new[] { "a" })
        {
            catalog.Entries[id] = new TextEntry { Id = id, Original = english };
            group.Add(id, "Реплика", "fixture/" + id, speaker: "Вася");
        }
        var workspace = new LocalizationWorkspace(Path.Combine(_root, "database"));
        workspace.UpdateLegacyAss(catalog);
        return workspace;
    }

    private void Tables(Dictionary<string, string> english, Dictionary<string, string> chinese)
    {
        string directory = Path.Combine(_root, "extracted", "TableCfg_Json");
        CatalogJson.WriteAtomic(Path.Combine(directory, "I18nTextTable_EN.json"), english);
        CatalogJson.WriteAtomic(Path.Combine(directory, "I18nTextTable_CN.json"), chinese);
    }

    private static AssManifest Manifest(LocalizationWorkspace workspace) =>
        CatalogJson.Read<AssManifest>(Path.Combine(workspace.OriginalsDirectory, "manifest.json"));

    private static AssLine SingleSource(LocalizationWorkspace workspace) => Assert.Single(Manifest(workspace).Lines.Values);

    private static string Original(LocalizationWorkspace workspace) => File.ReadAllText(Assert.Single(
        Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories)));

    private static void Translate(LocalizationWorkspace workspace, string source, string translation)
    {
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "answer.ass"),
            Original(workspace).Replace(source, translation, StringComparison.Ordinal));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
