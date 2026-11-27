using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationPresentationTests
{
    [Fact]
    public void RepeatedNpcNames_HaveOneDisplayRow_AndKeepAllIdsAliasesAndOccurrences()
    {
        var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("NPC и противники", "npc-names", "Названия NPC");
        Add(catalog, group, "andre_a", "Andre");
        Add(catalog, group, "andre_b", "Andre");
        Add(catalog, group, "zulu", "Zulu");
        catalog.Entries["andre_alias"] = new TextEntry { Id = "andre_alias", Original = "Andre" };
        group.Lines[1].Aliases.Add("andre_alias");
        string before = JsonSerializer.Serialize(catalog);
        var rows = CatalogPresentation.Rows(catalog, group);
        Assert.Equal(2, rows.Count);
        Assert.Equal(2, rows[0].Occurrences.Count);
        Assert.Collection(rows[0].TargetIds, id => Assert.Equal("andre_a", id),
            id => Assert.Equal("andre_b", id), id => Assert.Equal("andre_alias", id));
        Assert.Equal(before, JsonSerializer.Serialize(catalog));

        string folder = Path.Combine(Path.GetTempPath(), "Alicia.Presentation", Guid.NewGuid().ToString("N"));
        try
        {
            var workspace = new LocalizationWorkspace(folder);
            workspace.UpdateLegacyAss(catalog);
            var manifest = CatalogJson.Read<AssManifest>(Path.Combine(workspace.OriginalsDirectory, "manifest.json"));
            Assert.Equal(rows.Count, manifest.Lines.Count);
            Assert.True(rows[0].TargetIds.ToHashSet(StringComparer.Ordinal).SetEquals(
                Assert.Single(manifest.Lines.Values, line => line.Original == "Andre").TargetIds));
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    [Fact]
    public void RepeatedNpcDescriptions_ExportOnce_AndImportToEveryIdAndAlias()
    {
        var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("NPC и противники", "npc-details", "Подписи, фракции и описания");
        for (int i = 0; i < 5; i++) Add(catalog, group, "engineer_" + i, "AIC Engineer");
        catalog.Entries["engineer_alias"] = new TextEntry { Id = "engineer_alias", Original = "AIC Engineer" };
        group.Lines[3].Aliases.Add("engineer_alias");
        Add(catalog, group, "different_markup", "<b>AIC Engineer</b>");
        var rows = CatalogPresentation.Rows(catalog, group);
        Assert.Equal(2, rows.Count);
        Assert.Equal(6, Assert.Single(rows, row => row.Occurrence.TextId.StartsWith("engineer_", StringComparison.Ordinal)).TargetIds.Count);
        string folder = Path.Combine(Path.GetTempPath(), "Alicia.Presentation", Guid.NewGuid().ToString("N"));
        try
        {
            var workspace = new LocalizationWorkspace(folder);
            workspace.UpdateLegacyAss(catalog);
            string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
            string ass = File.ReadAllText(file);
            Assert.Equal(rows.Count, ass.Split('\n').Count(line => line.StartsWith("Dialogue:", StringComparison.Ordinal)));
            Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
            File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "translated.ass"),
                ass.Replace("AIC Engineer", "Инженер АПК", StringComparison.Ordinal));
            var imported = AssExchange.Import(workspace);
            Assert.Empty(imported.Errors);
            Assert.Empty(imported.Conflicts);
            Assert.Equal(7, imported.Imported);
            for (int i = 0; i < 5; i++) Assert.Equal("Инженер АПК", workspace.Translations["engineer_" + i].Text);
            Assert.Equal("Инженер АПК", workspace.Translations["engineer_alias"].Text);
            Assert.Equal("<b>Инженер АПК</b>", workspace.Translations["different_markup"].Text);
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    [Fact]
    public void Dialogue_ExactRepeatsShareOneTranslationUnit_WithoutMutatingSourceOccurrences()
    {
        var catalog = new TextCatalog();
        var group = catalog.Group("Сюжет", "mission/dialog", "Разговор");
        Add(catalog, group, "a", "Yes");
        Add(catalog, group, "b", "Yes");
        group.Add("a", "Реплика", "another source", node: "3");
        var rows = CatalogPresentation.Rows(catalog, group);
        var row = Assert.Single(rows);
        Assert.Equal(3, row.Occurrences.Count);
        Assert.Equal(2, row.TargetIds.Count);
        Assert.Equal(3, group.Lines.Count);
        Assert.Collection(group.Lines, line => Assert.Equal("a", line.TextId),
            line => Assert.Equal("b", line.TextId), line => Assert.Equal("a", line.TextId));
    }

    [Fact]
    public void Coverage_CountsUniqueIds_ExcludesEmptyText_AndReopensChangedOriginals()
    {
        var catalog = new TextCatalog();
        var group = catalog.Group("Интерфейс", "ui", "UI");
        Add(catalog, group, "ready", "Ready");
        Add(catalog, group, "stale", "Changed");
        Add(catalog, group, "missing", "Missing");
        Add(catalog, group, "blank_translation", "Blank translation");
        Add(catalog, group, "no_source", "");
        var translations = new Dictionary<string, TranslationRecord>
        {
            ["ready"] = new() { TextId = "ready", Text = "Готово", OriginalHash = CatalogJson.Hash("Ready") },
            ["stale"] = new() { TextId = "stale", Text = "Старый перевод", OriginalHash = CatalogJson.Hash("Before") },
            ["blank_translation"] = new() { TextId = "blank_translation", Text = " ", OriginalHash = CatalogJson.Hash("Blank translation") }
        };
        var coverage = TranslationCoverage.Measure(catalog, translations);
        Assert.Equal(new TranslationCoverage(4, 1, 1), coverage);
        Assert.Equal(25, coverage.Percentage);
        Assert.Equal(3, coverage.Pending);
        Assert.Equal(new TranslationCoverage(1, 1, 0),
            TranslationCoverage.Measure(catalog, translations, ["ready", "ready", "no_source"]));
        Assert.Equal(0, TranslationCoverage.Measure(new TextCatalog(), translations).Percentage);
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text };
        group.Add(id, "name", "fixture/" + id);
    }
}
