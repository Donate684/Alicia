using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationTxtTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "Alicia.TxtTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void PlainTxt_Deduplicates_PreservesSpeakerAndFormatting_AndImportsReorderedSplitFiles()
    {
        var workspace = Workspace();
        string text = Original(workspace);
        Assert.Contains("=== ", text, StringComparison.Ordinal);
        Assert.Contains("1# Вася Hello, {0}!\\nPath \\\\N", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Dialogue:", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Alicia-Bundle", text, StringComparison.Ordinal);
        Assert.Single(Rows(text), row => row.Contains("Hello,", StringComparison.Ordinal));
        string translated = Rows(text).Single(row => row.Contains("Hello,", StringComparison.Ordinal))
            .Replace("Hello,", "Привет,", StringComparison.Ordinal).Replace("Path", "Путь", StringComparison.Ordinal);
        Write(workspace, "renamed.txt", translated);
        Write(workspace, "split.txt", Rows(text).Single(row => row.EndsWith("Next", StringComparison.Ordinal)).Replace("Next", "Далее", StringComparison.Ordinal));
        var result = TxtExchange.Import(workspace);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Conflicts);
        Assert.Equal(3, result.Imported);
        Assert.Equal("Привет, {0}!\nПуть \\N", workspace.Translations["a"].Text);
        Assert.Equal(workspace.Translations["a"].Text, workspace.Translations["duplicate"].Text);
        Assert.Equal("Далее", workspace.Translations["b"].Text);
        Assert.Equal(3, TxtExchange.Import(workspace).Unchanged);
        File.Move(Path.Combine(workspace.Settings.TranslatedDirectory, "renamed.txt"),
            Path.Combine(workspace.Settings.TranslatedDirectory, "renamed-again.txt"));
        Write(workspace, "renamed-again.txt", translated.Replace("Привет,", "Здравствуйте,", StringComparison.Ordinal));
        var revised = TxtExchange.Import(workspace);
        Assert.Empty(revised.Conflicts);
        Assert.Equal(2, revised.Imported);
        Assert.StartsWith("Здравствуйте,", workspace.Translations["a"].Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("duplicate")]
    [InlineData("placeholder")]
    [InlineData("speaker")]
    [InlineData("invalid")]
    public void InvalidTxt_RejectsWholeFile_WithoutPartialTranslations(string kind)
    {
        var workspace = Workspace();
        string text = Original(workspace).Replace("Hello,", "Привет,", StringComparison.Ordinal).Replace("Next", "Далее", StringComparison.Ordinal);
        text = kind switch
        {
            "unknown" => text + "999999# Неизвестно\n",
            "duplicate" => text + Rows(text)[0] + "\n",
            "placeholder" => text.Replace("{0}", "", StringComparison.Ordinal),
            "speaker" => text.Replace("Вася", "Петя", StringComparison.Ordinal),
            _ => text + "сломанная строка\n"
        };
        Write(workspace, "broken.txt", text);
        Assert.NotEmpty(TxtExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void NumbersStayStableAcrossExportSelections_AndOldChangedSourceIsRejected()
    {
        var workspace = Workspace();
        var mapping = CatalogJson.Read<TxtMapping>(Path.Combine(_folder, "txt-mapping.json"));
        string before = Original(workspace);
        TxtExchange.Export(workspace, workspace.Catalog!.Groups.AsEnumerable().Reverse());
        Assert.Equal(before, Original(workspace));
        Assert.Equal(mapping.Lines.Keys, CatalogJson.Read<TxtMapping>(Path.Combine(_folder, "txt-mapping.json")).Lines.Keys);
        Write(workspace, "old.txt", before.Replace("Hello,", "Привет,", StringComparison.Ordinal));
        workspace.Catalog.Entries["a"].Original = "Changed";
        workspace.UpdateLegacyTxt(workspace.Catalog);
        Assert.NotEmpty(TxtExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void DifferentTranslationsForSameId_AreReportedWithoutSavingEither()
    {
        var workspace = Workspace();
        string row = Rows(Original(workspace))[0];
        Write(workspace, "first.txt", row.Replace("Hello,", "Привет,", StringComparison.Ordinal));
        Write(workspace, "second.txt", row.Replace("Hello,", "Здравствуйте,", StringComparison.Ordinal));
        var report = TxtExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.NotEmpty(report.Conflicts);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void LegacyAssUpdate_MigratesTxtToAss_WithBackupAndExistingTranslations()
    {
        var workspace = Workspace();
        string original = Original(workspace);
        string mapping = File.ReadAllText(Path.Combine(_folder, "txt-mapping.json"));
        Write(workspace, "unfinished.txt", original.Replace("Next", "Далее", StringComparison.Ordinal));
        Assert.Equal(1, TxtExchange.Import(workspace).Imported);

        workspace.UpdateLegacyAss(workspace.Catalog!);

        Assert.Equal(AssExchange.ExportLayoutVersion, workspace.Settings.OriginalsLayoutVersion);
        string ass = File.ReadAllText(Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories)));
        Assert.Contains("[Events]", ass, StringComparison.Ordinal);
        Assert.Contains(",Default,Вася,", ass, StringComparison.Ordinal);
        Assert.Single(ass.Split('\n'), row => row.Contains("Hello,", StringComparison.Ordinal));
        Assert.DoesNotContain(Directory.GetFiles(workspace.OriginalsDirectory, "*.txt", SearchOption.AllDirectories),
            path => Path.GetFileName(path) != "README.txt");
        Assert.Equal(mapping, File.ReadAllText(Path.Combine(_folder, "txt-mapping.json")));
        Assert.True(File.Exists(Path.Combine(workspace.Settings.TranslatedDirectory, "unfinished.txt")));
        Assert.Equal("Далее", workspace.Translations["b"].Text);
        string backup = Assert.Single(Directory.GetDirectories(Path.Combine(_folder, "backups"), "before-ass-*"));
        Assert.Contains(Directory.GetFiles(backup, "*.txt", SearchOption.AllDirectories), path => File.ReadAllText(path) == original);
        Assert.Equal(mapping, File.ReadAllText(Path.Combine(backup, "txt-mapping.json")));

        Write(workspace, "translated.ass", ass.Replace("Hello,", "Привет,", StringComparison.Ordinal));
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Empty(report.Conflicts);
        Assert.Equal(2, report.Imported);
        Assert.Equal("Далее", workspace.Translations["b"].Text);
        Assert.Equal(workspace.Translations["a"].Text, workspace.Translations["duplicate"].Text);
        Assert.Empty(workspace.UpdateLegacyAss(workspace.Catalog!).OriginalsExport);
        Assert.Single(Directory.GetDirectories(Path.Combine(_folder, "backups"), "before-ass-*"));
    }

    private LocalizationWorkspace Workspace()
    {
        var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Сюжет", "intro", "файл 001");
        foreach (var (id, original) in new[] { ("a", "Hello, {0}!\nPath \\N"), ("duplicate", "Hello, {0}!\nPath \\N"), ("b", "Next") })
        {
            catalog.Entries[id] = new TextEntry { Id = id, Original = original, ChineseOriginal = original };
            group.Add(id, "Реплика", "fixture/" + id);
            group.Lines[^1].Speaker = id == "b" ? "" : "Вася";
        }
        var workspace = new LocalizationWorkspace(_folder);
        workspace.UpdateLegacyTxt(catalog);
        return workspace;
    }

    private static string Original(LocalizationWorkspace workspace) => File.ReadAllText(Assert.Single(
        Directory.GetFiles(workspace.OriginalsDirectory, "*.txt", SearchOption.AllDirectories), path => Path.GetFileName(path) != "README.txt"));

    private static string[] Rows(string text) => text.Split('\n').Select(row => row.TrimEnd('\r'))
        .Where(row => row.Length > 0 && char.IsDigit(row[0])).ToArray();

    private static void Write(LocalizationWorkspace workspace, string name, string text)
    {
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, name), text);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
    }
}
