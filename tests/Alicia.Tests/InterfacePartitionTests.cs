using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class InterfacePartitionTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.InterfaceParts", Guid.NewGuid().ToString("N"));
    private static readonly int[] ExpectedPartSizes = [300, 175, 175];

    [Fact]
    public void InterfaceIsSplitByUniqueChinese_WhileStoryAndAllOccurrencesRemainIntact()
    {
        var catalog = Source();
        var story = Assert.Single(catalog.Groups, group => group.Category == "Сюжет");
        string storyBefore = JsonSerializer.Serialize(story);
        var occurrenceIds = catalog.Groups.SelectMany(group => group.Lines).Select(line => line.Id).Order(StringComparer.Ordinal).ToList();
        ChineseCatalog.SplitInterface(catalog);
        var parts = catalog.Groups.Where(group => group.Category == "Интерфейс").ToList();
        Assert.Equal(ExpectedPartSizes, parts.Select(group => CatalogPresentation.UniqueRows(catalog, group).Count));
        Assert.Equal(storyBefore, JsonSerializer.Serialize(story));
        Assert.Equal(450, story.Lines.Count);
        Assert.Equal(occurrenceIds, catalog.Groups.SelectMany(group => group.Lines).Select(line => line.Id).Order(StringComparer.Ordinal));
        foreach (var source in parts.SelectMany(group => group.Lines).GroupBy(line => catalog.Entries[line.TextId].Original))
            Assert.Single(parts, part => part.Lines.Any(line => catalog.Entries[line.TextId].Original == source.Key));
        string once = JsonSerializer.Serialize(catalog);
        ChineseCatalog.SplitInterface(catalog);
        Assert.Equal(once, JsonSerializer.Serialize(catalog));
    }

    [Fact]
    public void LayoutUpgrade_KeepsClipboardNumbersTranslationsAndReferenceData_AndExportsAtMost300Rows()
    {
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyTxt(Source()); // Simulate the former oversized interface package.
        var catalog = workspace.Catalog!;
        var original = catalog.Groups.First(group => group.Category == "Интерфейс");
        var rows = CatalogPresentation.UniqueRows(catalog, original);
        string copied = ChineseTxtExchange.CopyRows(workspace, rows.Take(1));
        var oldNumbers = ChineseTxtExchange.NumberIndex(workspace);
        var identity = ChineseTxtExchange.Identity(catalog, rows[0]);
        workspace.SaveTranslations(new()
        {
            ["ui_0"] = new TranslationRecord { TextId = "ui_0", Text = "Сохранённый перевод", OriginalHash = CatalogJson.Hash("界面0") }
        });
        var library = new TranslationReferenceLibrary(_root);
        var book = library.Load();
        book.Styleguide = "Не терять правила";
        book.Cards.Add(new("Персонаж", "Не терять карточку"));
        library.Save(book, book.Revision);
        string references = library.Load().Revision;
        string translations = File.ReadAllText(Path.Combine(_root, "translations.json"));
        var storyIds = catalog.Groups.Single(group => group.Category == "Сюжет").Lines.Select(line => line.Id).ToList();

        workspace.Update(catalog);

        Assert.Equal(translations, File.ReadAllText(Path.Combine(_root, "translations.json")));
        Assert.Equal(references, library.Load().Revision);
        Assert.Equal(storyIds, workspace.Catalog!.Groups.Single(group => group.Category == "Сюжет").Lines.Select(line => line.Id));
        Assert.Equal(oldNumbers[identity], ChineseTxtExchange.NumberIndex(workspace)[identity]);
        var mapping = CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json"));
        foreach (var part in workspace.Catalog.Groups.Where(group => group.Category == "Интерфейс"))
        {
            string file = Path.Combine(workspace.OriginalsDirectory, mapping.ActiveFiles[part.Id]);
            int count = File.ReadAllLines(file).Count(line => line.StartsWith('#'));
            Assert.InRange(count, 100, 300);
            Assert.Equal(count, CatalogPresentation.UniqueRows(workspace.Catalog, part).Count);
        }
        var imported = ChineseTxtExchange.ApplyClipboard(workspace, copied.Replace("界面0", "Новый перевод", StringComparison.Ordinal));
        Assert.Equal(0, imported.Errors);
        Assert.Equal("Новый перевод", workspace.Translations["ui_0"].Text);
        Assert.Equal("Новый перевод", workspace.Translations["duplicate_0"].Text);
    }

    private static TextCatalog Source()
    {
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        var first = catalog.Group("Интерфейс", "old-interface", "Интерфейс — старый");
        first.ExportPartition = "CN/old-interface";
        for (int i = 0; i < 650; i++) Add(catalog, first, "ui_" + i, "界面" + i, "TextTable");
        for (int i = 0; i < 200; i++) Add(catalog, first, "duplicate_" + i, "界面" + i, "TextTable");
        var story = catalog.Group("Сюжет", "story", "Длинная целая сцена");
        story.ExportPartition = "CN/story";
        for (int i = 0; i < 450; i++) Add(catalog, story, "story_" + i, "剧情" + i, "dlg_whole");
        return catalog;
    }

    [Theory]
    [InlineData("Архив и документы")]
    [InlineData("Без установленного контекста")]
    public void ReferenceSectionsAreSplit_WithoutChangingSmallSectionsOrStory(string category)
    {
        var catalog = Source();
        var large = catalog.Groups.First(group => group.Category == "Интерфейс");
        large.Category = category;
        var small = catalog.Group(category, "small", "Небольшой раздел");
        Add(catalog, small, "small", "小节", "small");
        string smallBefore = JsonSerializer.Serialize(small);
        string storyBefore = JsonSerializer.Serialize(catalog.Groups.Single(group => group.Category == "Сюжет"));
        var ids = large.Lines.Select(line => line.Id).Order(StringComparer.Ordinal).ToList();
        ChineseCatalog.SplitReferenceSections(catalog);
        var parts = catalog.Groups.Where(group => group.Category == category && group.Id != small.Id).ToList();
        Assert.Equal(ExpectedPartSizes, parts.Select(group => CatalogPresentation.UniqueRows(catalog, group).Count));
        Assert.Equal(ids, parts.SelectMany(group => group.Lines).Select(line => line.Id).Order(StringComparer.Ordinal));
        Assert.Equal(smallBefore, JsonSerializer.Serialize(small));
        Assert.Equal(storyBefore, JsonSerializer.Serialize(catalog.Groups.Single(group => group.Category == "Сюжет")));
        string once = JsonSerializer.Serialize(catalog);
        ChineseCatalog.SplitReferenceSections(catalog);
        Assert.Equal(once, JsonSerializer.Serialize(catalog));
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text, string section)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text, SourceLanguage = "CN" };
        group.Add(id, "text", "fixture/" + id, speaker: "佩丽卡");
        group.Lines[^1].SectionKey = section;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
