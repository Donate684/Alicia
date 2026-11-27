using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationSeparatorTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "Alicia.AssSeparators", Guid.NewGuid().ToString("N"));

    [Fact]
    public void MergedConversations_UseVisibleDialogueHeaders_AndImportOnlyTheirTextRows()
    {
        var workspace = Workspace();
        string ass = File.ReadAllText(AssFilePath(workspace));
        var events = Events(ass);
        Assert.Equal(4, events.Count);
        Assert.Equal("AliciaSection", events[0][3]);
        Assert.Contains("Пробуждение", events[0][9], StringComparison.Ordinal);
        Assert.Contains("dlg_intro", events[0][9], StringComparison.Ordinal);
        Assert.Equal("AliciaSection", events[2][3]);
        Assert.Equal("Yes", events[1][9]);
        var manifest = CatalogJson.Read<AssManifest>(Path.Combine(workspace.OriginalsDirectory, "manifest.json"));
        Assert.Equal(2, Assert.Single(manifest.Files).Tokens.Count);
        Assert.Collection(manifest.Files[0].Separators!, separator => Assert.Equal(0, separator.Index), separator => Assert.Equal(2, separator.Index));

        WriteTranslation(workspace, ass, fields =>
        {
            fields[9] = fields[3] == "AliciaSection" ? "Свой заголовок, не перевод для игры" : fields[9] == "Yes" ? "Да" : "Далее";
        });
        var result = AssExchange.Import(workspace);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Conflicts);
        Assert.Equal(3, result.Imported);
        Assert.Equal("Да", workspace.Translations["line_1"].Text);
        Assert.Equal("Да", workspace.Translations["line_2"].Text);
        Assert.Equal("Далее", workspace.Translations["line_3"].Text);
        Assert.Equal(3, workspace.Translations.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MissingHeaderOrChangedStyle_RejectsWholeFileWithoutShiftingIds(bool removeHeader)
    {
        var workspace = Workspace();
        string original = File.ReadAllText(AssFilePath(workspace));
        WriteTranslation(workspace, original, fields =>
        {
            if (fields[3] == "AliciaSection" && !removeHeader) fields[3] = "Default";
            else fields[9] = "Перевод";
        }, removeHeader);
        var result = AssExchange.Import(workspace);
        Assert.NotEmpty(result.Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void SubtitlePhrases_ShareAClipHeader_InsteadOfGettingOneHeadingPerLine()
    {
        var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Субтитры и катсцены", "subtitles", "Все субтитры");
        Add(catalog, group, "a", "First", "SubtitleTable/fmv_e0m0_1_01", "Запись 01");
        Add(catalog, group, "b", "Second", "SubtitleTable/fmv_e0m0_1_02", "Запись 02");
        Add(catalog, group, "c", "Third", "SubtitleTable/fmv_e0m1_3_05-1", "Запись 05-1");
        Add(catalog, group, "d", "Fourth", "SubtitleTable/fmv_e0m1_3_05-2", "Запись 05-2");
        var workspace = new LocalizationWorkspace(_folder);
        workspace.UpdateLegacyAss(catalog);
        var events = Events(File.ReadAllText(AssFilePath(workspace)));
        Assert.Equal(6, events.Count);
        var headers = events.Where(row => row[3] == "AliciaSection").ToList();
        Assert.Equal(2, headers.Count);
        Assert.Contains("fmv_e0m0_1", headers[0][9], StringComparison.Ordinal);
        Assert.Contains("fmv_e0m1_3", headers[1][9], StringComparison.Ordinal);
        Assert.Equal("First", events[1][9]);
        Assert.Equal("Second", events[2][9]);
    }

    [Fact]
    public void PreviouslyExportedFileWithoutHeaders_StillImportsAfterMergedFileIsReexported()
    {
        var workspace = Workspace(singleSection: true);
        string oldAss = File.ReadAllText(AssFilePath(workspace));
        Assert.Single(Events(oldAss));
        var catalog = workspace.Catalog!;
        Add(catalog, catalog.Groups[0], "line_2", "Next", "dlg_next", "Следующий разговор");
        AssExchange.Export(workspace);
        Assert.Equal(4, Events(File.ReadAllText(AssFilePath(workspace))).Count);
        WriteTranslation(workspace, oldAss, fields => fields[9] = "Да");
        var result = AssExchange.Import(workspace);
        Assert.Empty(result.Errors);
        Assert.Equal(1, result.Imported);
        Assert.Equal("Да", workspace.Translations["line_1"].Text);
    }

    private LocalizationWorkspace Workspace(bool singleSection = false)
    {
        var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Сюжет", "mission/intro", "Начало");
        Add(catalog, group, "line_1", "Yes", "dlg_intro", "Пробуждение");
        if (!singleSection)
        {
            Add(catalog, group, "line_2", "Yes", "dlg_intro", "Пробуждение");
            Add(catalog, group, "line_3", "Next", "dlg_next", "Следующий разговор");
        }
        var workspace = new LocalizationWorkspace(_folder);
        workspace.UpdateLegacyAss(catalog);
        return workspace;
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text, string section, string title)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text };
        group.Add(id, "Реплика", "fixture/" + id, node: id);
        group.Lines[^1].SectionKey = section;
        group.Lines[^1].SectionTitle = title;
    }

    private static string AssFilePath(LocalizationWorkspace workspace) =>
        Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));

    private static List<string[]> Events(string text) => text.Split('\n').Where(line => line.StartsWith("Dialogue:", StringComparison.Ordinal))
        .Select(line => line.TrimEnd('\r').Split(',', 10)).ToList();

    private static void WriteTranslation(LocalizationWorkspace workspace, string ass, Action<string[]> edit, bool removeHeaders = false)
    {
        var lines = new List<string>();
        foreach (string line in ass.Split('\n'))
        {
            if (!line.StartsWith("Dialogue:", StringComparison.Ordinal)) { lines.Add(line); continue; }
            var fields = line.TrimEnd('\r').Split(',', 10);
            if (removeHeaders && fields[3] == "AliciaSection") continue;
            edit(fields);
            lines.Add(string.Join(',', fields));
        }
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "translated.ass"), string.Join('\n', lines));
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
    }
}
