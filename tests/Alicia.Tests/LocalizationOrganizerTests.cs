using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationOrganizerTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.Localization.Organizer", Guid.NewGuid().ToString("N"));

    [Fact]
    public void Mail_IsOneSection_AndEachSubjectStaysNextToItsBody()
    {
        var catalog = new TextCatalog();
        for (int i = 19; i >= 1; i--)
        {
            var group = catalog.Group("Почта", "Mail/mail_" + i, "Mail " + i);
            Add(catalog, group, "subject_" + i, "Subject " + i, "subject");
            Add(catalog, group, "body_" + i, "Body " + i, "body");
        }
        CatalogOrganizer.Organize(catalog);
        var mail = Assert.Single(catalog.Groups);
        Assert.Equal("Вся почта", mail.Title);
        Assert.Equal(38, mail.Lines.Count);
        Assert.Equal("subject_1", mail.Lines[0].TextId);
        Assert.Equal("body_1", mail.Lines[1].TextId);
        Assert.Equal("Mail/mail_1", mail.Lines[0].SectionKey);
        Assert.Equal(mail.Lines[0].SectionKey, mail.Lines[1].SectionKey);
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(catalog);
        Assert.Single(CatalogJson.Read<AssManifest>(Path.Combine(workspace.OriginalsDirectory, "manifest.json")).Files);
    }

    [Fact]
    public void RepeatedOrderRecords_AreFoldedAsBlocks_AndAllAliasesReceiveTranslations()
    {
        var catalog = new TextCatalog();
        for (int i = 1; i <= 3; i++)
        {
            var group = catalog.Group("Другие таблицы", "Bloc/order_worker_1_1_" + i, "Food & Meds I " + i);
            Add(catalog, group, "name_" + i, "Food & Meds I", "name");
            Add(catalog, group, "desc_" + i, "Bring supplies", "description");
        }
        var before = catalog.Groups.SelectMany(g => g.Lines.Select(l => l.TextId)).ToHashSet(StringComparer.Ordinal);
        CatalogOrganizer.Organize(catalog);
        var groupResult = Assert.Single(catalog.Groups);
        Assert.Equal("Заказы", groupResult.Category);
        Assert.Equal(2, groupResult.Lines.Count);
        var after = groupResult.Lines.SelectMany(l => l.Aliases.Append(l.TextId)).ToHashSet(StringComparer.Ordinal);
        Assert.True(before.SetEquals(after));
        string organized = JsonSerializer.Serialize(catalog);
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(organized, JsonSerializer.Serialize(catalog));
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(catalog);
        string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "orders.ass"), File.ReadAllText(file)
            .Replace("Food & Meds I", "Еда и медикаменты I", StringComparison.Ordinal).Replace("Bring supplies", "Доставьте припасы", StringComparison.Ordinal));
        var imported = AssExchange.Import(workspace);
        Assert.Empty(imported.Errors);
        Assert.Equal(6, imported.Imported);
    }

    [Fact]
    public void Narrative_UsesMissionAndLocation_KeepsRepeatedDialogue_AndNamespacesGraphNodes()
    {
        var catalog = new TextCatalog();
        for (int i = 1; i <= 3; i++)
        {
            var group = catalog.Group("Сюжетные диалоги", "dlg_" + i, "Dialogue " + i);
            group.Context.Add(new ContextEvidence("mission", "mission_1", "source", ""));
            group.Context.Add(new ContextEvidence("scene", i == 3 ? "scene_b" : "scene_a", "source", ""));
            group.Edges.Add(new DialogEdge("0", "1", "{}"));
            Add(catalog, group, "line_" + i, "Yes", "Реплика");
            group.Lines[0].Node = "1";
        }
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(2, catalog.Groups.Count);
        var sameLocation = Assert.Single(catalog.Groups, g => g.Context.Any(c => c.Kind == "scene" && c.Value == "scene_a"));
        Assert.Equal(2, sameLocation.Lines.Count);
        Assert.Equal(2, sameLocation.Lines.Select(l => l.Node).Distinct().Count());
        Assert.All(sameLocation.Lines, l => Assert.Empty(l.Aliases));
        Assert.Equal(2, sameLocation.Edges.Count);
    }

    [Fact]
    public void ItemsKeepTheirDescriptions_WhileWeaponsAndEquipmentHaveSeparateFiles()
    {
        var catalog = new TextCatalog();
        foreach (string table in new[] { "Item", "Weapon", "Equip" })
            for (int i = 1; i <= 2; i++)
            {
                var group = catalog.Group("Предметы и навыки", table + "/" + i, table + " " + i);
                Add(catalog, group, table + "_name_" + i, table + " Name " + i, "name");
                Add(catalog, group, table + "_desc_" + i, table + " Description " + i, "description");
            }
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(3, catalog.Groups.Count);
        Assert.All(catalog.Groups, g =>
        {
            Assert.Equal(4, g.Lines.Count);
            Assert.Equal(g.Lines[0].SectionKey, g.Lines[1].SectionKey);
            Assert.Equal("name", g.Lines[0].Role);
            Assert.Equal("description", g.Lines[1].Role);
        });
    }

    [Fact]
    public void TinyInterfaceTopics_JoinGeneralInterface_WithoutLosingSourceReferences()
    {
        var catalog = new TextCatalog();
        var group = catalog.Group("Интерфейс", "TextTable", "TextTable");
        Add(catalog, group, "FACTORY_BUILD", "Build", "text");
        Add(catalog, group, "FACTORY_POWER", "Power", "text");
        Add(catalog, group, "BAG_OPEN", "Open bag", "text");
        CatalogOrganizer.Organize(catalog);
        var combined = Assert.Single(catalog.Groups);
        Assert.Equal("Общий интерфейс", combined.Title);
        Assert.Equal(3, combined.Lines.Count);
        Assert.All(combined.Lines, l => Assert.Equal("TextTable", l.SectionKey));
    }

    [Fact]
    public void TinyArchiveCollections_JoinBySubject_AndKeepRecordTitlesAndIds()
    {
        var catalog = new TextCatalog();
        foreach (string collection in new[] { "book_1", "book_2", "book_test", "collection_1", "collection_2", "doc_news", "doc_talos", "message_1", "message_2" })
        {
            var source = catalog.Group("Архив и документы", "PrtsRecord/" + collection, "Entry " + collection);
            source.Context.Add(new ContextEvidence("record", "firstLvId=" + collection, "fixture", ""));
            Add(catalog, source, collection, "Text " + collection, "content");
        }
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(2, catalog.Groups.Count);
        Assert.Contains(catalog.Groups, g => g.Title == "Документы, книги и записки" && g.Lines.Count == 7);
        Assert.Contains(catalog.Groups, g => g.Title == "Коллекционные записи" && g.Lines.Count == 2);
        Assert.Equal(9, catalog.Groups.SelectMany(g => g.Lines.Select(l => l.TextId)).Distinct().Count());
        Assert.All(catalog.Groups.SelectMany(g => g.Lines), l => Assert.StartsWith("Entry ", l.SectionTitle, StringComparison.Ordinal));
    }

    [Fact]
    public void ExistingCatalogUpgrade_MergesMetadata_AndLeavesNarrativeAndProfilesUntouched()
    {
        var catalog = new TextCatalog { GroupingVersion = 1 };
        foreach (string collection in new[] { "collection_1", "collection_2" })
        {
            var source = catalog.Group("Архив и документы", "collection/" + collection, "Сборник: " + collection);
            Add(catalog, source, collection, "Text " + collection, "content");
            source.Lines[0].SectionKey = "original/" + collection;
            source.Lines[0].SectionTitle = "Original " + collection;
        }
        var narrative = catalog.Group("Сюжет", "story", "Story");
        Add(catalog, narrative, "story", "Yes", "Реплика");
        var profile = catalog.Group("Персонажи и профили", "profile", "Profile");
        Add(catalog, profile, "profile", "Profile text", "content");
        string narrativeBefore = JsonSerializer.Serialize(narrative);
        string profileBefore = JsonSerializer.Serialize(profile);
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(narrativeBefore, JsonSerializer.Serialize(narrative));
        Assert.Equal(profileBefore, JsonSerializer.Serialize(profile));
        var merged = Assert.Single(catalog.Groups, g => g.Category == "Архив и документы");
        Assert.Equal(2, merged.Lines.Count);
        Assert.All(merged.Lines, l => Assert.StartsWith("Original ", l.SectionTitle, StringComparison.Ordinal));
        string upgraded = JsonSerializer.Serialize(catalog);
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(upgraded, JsonSerializer.Serialize(catalog));
    }

    [Fact]
    public void UnlinkedLocationDialogs_JoinOneFile_KeepingEachConversationAndGraph()
    {
        var catalog = new TextCatalog { GroupingVersion = 2 };
        foreach (string dialog in new[] { "dlg_lv005_dn6", "dlg_lv005_dn7", "dlg_lv005_dn7_intro", "dlg_lv005_dn9" })
        {
            var group = catalog.Group("Сюжет", "old/" + dialog, dialog);
            Add(catalog, group, dialog, "Yes", "Реплика");
            group.Lines[0].SectionKey = dialog;
            group.Lines[0].SectionTitle = dialog;
            group.Lines[0].Node = dialog + ":1";
            group.Edges.Add(new DialogEdge(dialog + ":0", dialog + ":1", "{}"));
        }
        CatalogOrganizer.Organize(catalog);
        var combined = Assert.Single(catalog.Groups);
        Assert.Equal("Диалоги lv005 — группировка по имени", combined.Title);
        Assert.Equal(4, combined.Lines.Count);
        Assert.Equal(4, combined.Lines.Select(l => l.SectionKey).Distinct().Count());
        Assert.Equal(4, combined.Edges.Count);
        Assert.All(combined.Lines, l => Assert.Empty(l.Aliases));
        Assert.DoesNotContain(combined.Context, c => c.Kind == "scene");
    }

    [Fact]
    public void SmallMissionSeries_JoinByFamily_WithoutLosingMissionAndLocationEvidence()
    {
        var catalog = new TextCatalog { GroupingVersion = 3 };
        for (int i = 1; i <= 6; i++)
        {
            string mission = "mission_blc_e1m" + i;
            var group = catalog.Group("Сюжет", mission, mission);
            group.Context.Add(new ContextEvidence("mission", mission, "source", ""));
            group.Context.Add(new ContextEvidence("scene", i <= 5 ? "map01_lv001" : "map01_lv002", "source", ""));
            Add(catalog, group, mission, "Objective " + i, "description");
        }
        CatalogOrganizer.Organize(catalog);
        var first = Assert.Single(catalog.Groups);
        Assert.Equal(6, first.Lines.Count);
        Assert.Equal(6, first.Context.Count(c => c.Kind == "mission"));
        Assert.Equal(2, first.Context.Count(c => c.Kind == "scene"));
        Assert.Equal(6, first.Lines.Select(l => l.SectionKey).Distinct().Count());
    }

    [Fact]
    public void MainMissionAliases_JoinTheLargeMission_InsteadOfCreatingATinyPackage()
    {
        var catalog = new TextCatalog { GroupingVersion = 3 };
        foreach (string mission in new[] { "mai_e2m2", "mission_mai_e2m2" })
        {
            var group = catalog.Group("Сюжет", mission, mission);
            group.Context.Add(new ContextEvidence("mission", mission, "source", ""));
            group.Context.Add(new ContextEvidence("scene", "map01_lv005", "source", ""));
            for (int i = 0; i < (mission.StartsWith("mission_", StringComparison.Ordinal) ? 30 : 3); i++)
                Add(catalog, group, mission + "_" + i, "Line " + i, "Реплика");
        }
        CatalogOrganizer.Organize(catalog);
        var combined = Assert.Single(catalog.Groups);
        Assert.Equal("Основной сюжет e2m2 / map01_lv005", combined.Title);
        Assert.Equal(33, combined.Lines.Count);
        Assert.All(combined.Lines, l => Assert.Empty(l.Aliases));
    }

    [Fact]
    public void SubtitleAndRadioChapters_JoinTheirOwnFiles_KeepingSourceConversationOrder()
    {
        var catalog = new TextCatalog { GroupingVersion = 5 };
        foreach (string chapter in new[] { "e0m1", "e1m7", "e2m10", "e2m202" })
        {
            var subtitles = catalog.Group("Субтитры и катсцены", chapter, chapter);
            Add(catalog, subtitles, "subtitle_" + chapter, "Subtitle " + chapter, "subtitleText");
            var radio = catalog.Group("Реплики вне диалогов", "RadioTable/" + chapter, "Радиопереговоры: " + chapter);
            Add(catalog, radio, "radio_" + chapter + "_1", "Yes", "radioText");
            Add(catalog, radio, "radio_" + chapter + "_2", "Yes", "radioText");
        }
        var ambient = catalog.Group("Реплики вне диалогов", "EnvTalkTable/other", "Разговоры окружения: прочее");
        Add(catalog, ambient, "env", "Environment", "text");
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(3, catalog.Groups.Count);
        Assert.Equal(4, Assert.Single(catalog.Groups, g => g.Title == "Все субтитры и катсцены").Lines.Count);
        var mergedRadio = Assert.Single(catalog.Groups, g => g.Title == "Все радиопереговоры");
        Assert.Equal(8, mergedRadio.Lines.Count);
        Assert.Equal("radio_e0m1_1", mergedRadio.Lines[0].TextId);
        Assert.Equal("radio_e0m1_2", mergedRadio.Lines[1].TextId);
        Assert.Equal(4, mergedRadio.Lines.Select(l => l.SectionKey).Distinct().Count());
        Assert.All(mergedRadio.Lines, l => Assert.Empty(l.Aliases));
        Assert.Single(Assert.Single(catalog.Groups, g => g.Title == "Все разговоры окружения").Lines);
    }

    [Fact]
    public void SmallTopicMigration_PreservesTranslatedFileMapping_AndAllMergedTargets()
    {
        var catalog = new TextCatalog { GroupingVersion = 6 };
        var original = catalog.Group("Субтитры и катсцены", "movies", "Все субтитры и катсцены");
        original.ExportPartition = "Субтитры и катсцены/Все субтитры и катсцены";
        Add(catalog, original, "movie", "Movie line", "subtitleText");
        foreach (string title in new[] { "Бой и характеристики", "Характеристики" })
        {
            var group = catalog.Group("Интерфейс", title, title);
            Add(catalog, group, title, "Text " + title, "text");
            group.Edges.Add(new DialogEdge(title, title + "_end", "graph"));
        }
        // Export the previous layout, simulating a file saved by SONOKO without metadata.
        catalog.GroupingVersion = CatalogOrganizer.Version;
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(catalog);
        string file = Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories)
            .Single(path => Path.GetFileName(path).StartsWith("Все субтитры", StringComparison.Ordinal));
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        string translated = string.Join("\n", File.ReadAllLines(file).Where(line => !line.StartsWith("; Alicia-", StringComparison.Ordinal)))
            .Replace("Movie line", "Переведённая реплика", StringComparison.Ordinal);
        File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(file)), translated);
        catalog.GroupingVersion = 6;
        workspace.UpdateLegacyAss(catalog);
        var combined = Assert.Single(catalog.Groups, group => group.Category == "Интерфейс");
        Assert.Equal(2, combined.Lines.Count);
        Assert.Equal(2, combined.Edges.Count);
        Assert.All(combined.Lines, line => Assert.NotEmpty(line.SectionTitle));
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Empty(report.Conflicts);
        Assert.Equal("Переведённая реплика", workspace.Translations["movie"].Text);
        string once = JsonSerializer.Serialize(catalog);
        CatalogOrganizer.Organize(catalog);
        Assert.Equal(once, JsonSerializer.Serialize(catalog));
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text, string role)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text };
        group.Add(id, role, "fixture/" + id);
    }

    public void Dispose()
    {
        string parent = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "Alicia.Localization.Organizer")) + Path.DirectorySeparatorChar;
        if (Path.GetFullPath(_root).StartsWith(parent, StringComparison.OrdinalIgnoreCase) && Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
