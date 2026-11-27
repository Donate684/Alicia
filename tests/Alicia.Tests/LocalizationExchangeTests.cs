using System.Text;
using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationExchangeTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.Localization.Tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void AssRoundtrip_PreservesIds_Commas_Newlines_AndProtectedFormatting()
    {
        var workspace = Workspace("<color=red>Hello, {player}!\nPower {atk:0%} \\N</color>");
        string original = SingleAss(workspace);
        Assert.DoesNotContain("Comment:", File.ReadAllText(original), StringComparison.Ordinal);
        string destination = TranslateFile(workspace, original, text => text.Replace("Hello,", "Привет,", StringComparison.Ordinal).Replace("Power", "Сила", StringComparison.Ordinal));
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Empty(report.Conflicts);
        Assert.Equal(1, report.Imported);
        Assert.Equal("<color=red>Привет, {player}!\nСила {atk:0%} \\N</color>", workspace.Translations["text_a"].Text);
        Assert.Equal(destination, workspace.Translations["text_a"].SourceFile);
        Assert.Single(workspace.BuildReadyDictionary());
        Assert.Equal(1, AssExchange.Import(workspace).Unchanged);
    }

    [Fact]
    public void MissingLine_OrDamagedPlaceholder_RejectsTheWholeFile()
    {
        var workspace = Workspace("Hello {0}", "Next");
        string source = SingleAss(workspace);
        TranslateFile(workspace, source, text => text.Replace("Hello", "Привет", StringComparison.Ordinal).Replace("⟦P0⟧", "", StringComparison.Ordinal).Replace("Next", "Далее", StringComparison.Ordinal));
        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
        TranslateFile(workspace, source, text => string.Join('\n', text.Split('\n').Where(line => !line.Contains(",Next", StringComparison.Ordinal))));
        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void ConflictingOccurrences_AreReported_AndDoNotOverwriteDatabase()
    {
        var workspace = Workspace("Hello");
        var catalog = workspace.Catalog!;
        var other = catalog.Group("Интерфейс", "other", "Other");
        other.Add("text_a", "Text", "fixture-other");
        workspace.UpdateLegacyAss(catalog);
        var export = AssExchange.Export(workspace);
        var files = Directory.GetFiles(export.Directory, "*.ass", SearchOption.AllDirectories);
        TranslateFile(workspace, files[0], text => text.Replace(",Hello", ",Привет", StringComparison.Ordinal), "first.ass");
        TranslateFile(workspace, files[1], text => text.Replace(",Hello", ",Здравствуйте", StringComparison.Ordinal), "second.ass");
        var report = AssExchange.Import(workspace);
        Assert.NotEmpty(report.Conflicts);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void Update_ReportsAddChangeRemove_RetainsStaleTranslations_AndCreatesNewOriginals()
    {
        var workspace = Workspace("Hello", "Next");
        TranslateFile(workspace, SingleAss(workspace), text => text.Replace(",Hello", ",Привет", StringComparison.Ordinal));
        Assert.Equal(1, AssExchange.Import(workspace).Imported);
        string originalSnapshot = SingleAss(workspace);
        var next = Catalog("Changed", "Added");
        next.Entries.Remove("text_b");
        next.Groups[0].Lines.RemoveAll(l => l.TextId == "text_b");
        next.Entries["text_c"] = new TextEntry { Id = "text_c", Original = "New line" };
        next.Groups[0].Add("text_c", "Text", "fixture-c");
        var change = workspace.UpdateLegacyAss(next);
        Assert.Contains("text_a", change.Changed);
        Assert.Contains("text_b", change.Removed);
        Assert.Contains("text_c", change.Added);
        Assert.Equal(1, change.StaleTranslations);
        Assert.True(File.Exists(originalSnapshot));
        Assert.True(Directory.Exists(change.OriginalsExport));
        Assert.Equal("Привет", workspace.Translations["text_a"].Text);
        Assert.Empty(workspace.BuildReadyDictionary());
        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.UpdateLegacyAss(next).OriginalsExport);
        var reopened = new LocalizationWorkspace(workspace.DirectoryPath);
        Assert.Equal("Привет", reopened.Translations["text_a"].Text);
        Assert.Contains("text_c", reopened.Catalog!.Entries.Keys);
    }

    [Fact]
    public void CorruptDatabase_IsNotSilentlyReplaced()
    {
        Directory.CreateDirectory(_root);
        string file = Path.Combine(_root, "catalog.json");
        File.WriteAllText(file, "{broken");
        Assert.Throws<InvalidDataException>(() => new LocalizationWorkspace(_root));
        Assert.Equal("{broken", File.ReadAllText(file));
    }

    [Fact]
    public void Scanner_RestoresSpeakers_Branches_InlineNodes_EmbeddedJson_AndUnreferencedText()
    {
        string tables = Path.Combine(_root, "extracted", "TableCfg_Json");
        Write(tables, "I18nTextTable_EN.json", """
            {"speaker":"Perlica","line":"Hello","other":"Bye","orphan":"Unused original"}
            """);
        Write(tables, "Dialog.json", """
            {"DialogTextTable":{"dlg_test_001":{"actorName":{"id":"speaker"},"dialogText":{"id":"line"}},
              "dlg_test_002":{"actorName":{"id":"speaker"},"dialogText":{"id":"other"}}},"DialogOptionTable":{},"DialogTrunkCfgs":{}}
            """);
        Write(Path.Combine(_root, "extracted", "gameplay", "dialog"), "dlg_test.json", """
            {"nodes":[{"$id":"0","$type":"Start"},{"$id":"1","_actorNodeData":{"_trunkId":"dlg_test_001"}},
              {"_actorNodeData":{"_trunkId":"dlg_test_002"}}],
              "connections":[{"_sourceNode":{"$ref":"0"},"_targetNode":{"$ref":"1"}},
                {"_sourceNode":{"$ref":"0"},"_targetNode":{"_actorNodeData":{"_trunkId":"dlg_test_002"}}}],"derivedData":{}}
            """);
        string graph = JsonSerializer.Serialize(new { action = "dlg_test", quest = "mission_test_q#1" });
        Write(Path.Combine(_root, "Alicia", "assets", "config", "level_data"), "map01_lv001_test.json",
            JsonSerializer.Serialize(new { sceneId = "map01_lv001", levelScripts = new[] { new { scriptId = 42, embeddedActionMap = graph } } }));
        var catalog = new CatalogScanner().Scan(_root);
        var dialog = Assert.Single(catalog.Groups, g => g.Lines.Any(l => l.SectionKey == "dlg_test"));
        Assert.Equal(2, dialog.Lines.Count(l => l.Role == "Реплика"));
        Assert.All(dialog.Lines.Where(l => l.Role == "Реплика"), l => Assert.Equal("Perlica", l.Speaker));
        Assert.Equal(2, dialog.Edges.Count);
        Assert.Contains(dialog.Context, c => c.Kind == "scene" && c.Value == "map01_lv001");
        Assert.Contains(dialog.Context, c => c.Kind == "quest-in-script" && c.Value == "mission_test_q#1");
        Assert.Contains(catalog.Groups, g => g.Category == "Без установленного контекста" && g.Lines.Any(l => l.TextId == "orphan"));
        Assert.Empty(catalog.Issues);
    }

    [Fact]
    public void Export_KeepsWholeMissionAndLocationTogether_AndSeparatesOtherLocations()
    {
        var workspace = Workspace("Hello");
        var catalog = workspace.Catalog!;
        catalog.Groups.Clear();
        foreach (string key in new[] { "quest-1", "dialog-1", "dialog-2" })
        {
            var group = catalog.Group("Сюжетные диалоги", key, key);
            group.Context.Add(new ContextEvidence("mission", "mission_1", "fixture", ""));
            group.Context.Add(new ContextEvidence("scene", key == "dialog-2" ? "scene_b" : "scene_a", "fixture", ""));
            group.Add("text_a", "Реплика", key);
        }
        workspace.UpdateLegacyAss(catalog);
        var export = AssExchange.Export(workspace);
        Assert.Equal(2, export.Files);
        var manifest = CatalogJson.Read<AssManifest>(Path.Combine(export.Directory, "manifest.json"));
        Assert.Single(manifest.Files.Single(f => f.Context.EndsWith("scene_a", StringComparison.Ordinal)).Tokens);
    }

    [Fact]
    public void NpcNames_ExportAsOneAlphabeticalDictionary_WithoutDuplicatesOrServiceRows()
    {
        var catalog = new TextCatalog();
        for (int i = 205; i >= 1; i--)
        {
            string id = "npc_" + i;
            catalog.Entries[id] = new TextEntry { Id = id, Original = $"Name {i:D3}", ChineseOriginal = $"Name {i:D3}" };
            var group = catalog.Group("NPC и противники", id, "NPC " + i);
            group.Add(id, "name", id);
        }
        catalog.Groups[0].Add("npc_1", "name", "duplicate");
        catalog.Entries["description"] = new TextEntry { Id = "description", Original = "Not a name" };
        catalog.Groups[0].Add("description", "description", "description");
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(catalog);
        var names = Assert.Single(workspace.Catalog!.Groups, g => g.Key == "npc-names");
        Assert.Equal(205, names.Lines.Count);
        Assert.Equal("npc_1", names.Lines[0].TextId);
        Assert.Equal("npc_205", names.Lines[^1].TextId);
        var export = AssExchange.Export(workspace, [names]);
        Assert.Equal(1, export.Files);
        Assert.Equal(205, export.Lines);
        var exportedFile = Assert.Single(CatalogJson.Read<AssManifest>(Path.Combine(export.Directory, "manifest.json")).Files);
        string file = Path.Combine(export.Directory, exportedFile.File);
        string text = File.ReadAllText(file);
        Assert.DoesNotContain("Comment:", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Not a name", text, StringComparison.Ordinal);
        Assert.DoesNotContain("npc-dictionary:", text, StringComparison.Ordinal);
        var events = File.ReadLines(file).Where(l => l.StartsWith("Dialogue:", StringComparison.Ordinal))
            .Select(l => l.Split(',', 10)[^1]).ToArray();
        Assert.Equal("Name 001", events[0]);
        Assert.Equal("Name 205", events[^1]);
        TranslateFile(workspace, file, t => t.Replace("Name 001", "Имя 001", StringComparison.Ordinal));
        Assert.Equal(1, AssExchange.Import(workspace).Imported);
        Assert.Equal("Имя 001", workspace.Translations["npc_1"].Text);
    }

    [Fact]
    public void IdenticalNpcNames_UseOneAssRow_AndTranslationReachesEveryGameId()
    {
        var catalog = new TextCatalog();
        foreach (string id in new[] { "andre_1", "andre_2", "andre_3" })
        {
            catalog.Entries[id] = new TextEntry { Id = id, Original = "Andre", ChineseOriginal = "Andre" };
            catalog.Group("NPC и противники", id, id).Add(id, "name", id);
        }
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(catalog);
        string file = SingleAss(workspace);
        string row = Assert.Single(File.ReadLines(file), l => l.StartsWith("Dialogue:", StringComparison.Ordinal));
        Assert.Empty(row.Split(',', 10)[8]);
        Assert.DoesNotContain("alicia:", File.ReadAllText(file), StringComparison.Ordinal);
        TranslateFile(workspace, file, t => t.Replace(",Andre", ",Андре", StringComparison.Ordinal));
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal(3, report.Imported);
        Assert.All(workspace.Translations.Values, t => Assert.Equal("Андре", t.Text));
    }

    [Fact]
    public void PositionalImport_RejectsReorderedRows_EvenWhenCountMatches()
    {
        var workspace = Workspace("First", "Second");
        string source = SingleAss(workspace);
        TranslateFile(workspace, source, t =>
        {
            string[] lines = t.Replace(",First", ",Первый", StringComparison.Ordinal).Split('\n');
            int[] rows = lines.Select((line, i) => (line, i)).Where(x => x.line.StartsWith("Dialogue:", StringComparison.Ordinal)).Select(x => x.i).ToArray();
            (lines[rows[0]], lines[rows[1]]) = (lines[rows[1]], lines[rows[0]]);
            return string.Join('\n', lines);
        });
        Assert.NotEmpty(AssExchange.Import(workspace).Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void LegacyEffectBasedAss_IsStillAccepted()
    {
        var workspace = Workspace("Hello");
        string source = SingleAss(workspace);
        string manifestFile = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "manifest.json", SearchOption.AllDirectories));
        var manifest = CatalogJson.Read<AssManifest>(manifestFile);
        manifest.Version = 1;
        CatalogJson.WriteAtomic(manifestFile, manifest);
        string token = Assert.Single(manifest.Files).Tokens[0];
        TranslateFile(workspace, source, t => t.Replace(",0,0,0,,Hello", ",0,0,0,alicia:" + token + ",Привет", StringComparison.Ordinal));
        var report = AssExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal(1, report.Imported);
    }

    [Fact]
    public void RepeatedExport_UsesStablePaths_AndKeepsUnchangedAssBytes()
    {
        var workspace = Workspace("Hello");
        var first = AssExchange.Export(workspace);
        string file = SingleAss(workspace);
        string contents = File.ReadAllText(file);
        DateTime written = File.GetLastWriteTimeUtc(file);
        var second = AssExchange.Export(workspace);
        Assert.Equal(workspace.OriginalsDirectory, first.Directory);
        Assert.Equal(first.Directory, second.Directory);
        Assert.Equal(contents, File.ReadAllText(file));
        Assert.Equal(written, File.GetLastWriteTimeUtc(file));
        Assert.Single(Directory.GetFiles(workspace.AssManifestsDirectory, "*.json"));
    }

    [Fact]
    public void Migration_RemovesOldSnapshotAss_ButPreservesTheirTranslationMappings()
    {
        var workspace = Workspace("Hello");
        string source = SingleAss(workspace);
        TranslateFile(workspace, source, t => t.Replace(",Hello", ",Привет", StringComparison.Ordinal));
        string legacyDirectory = Path.Combine(workspace.OriginalsDirectory, "20261127-120000-abcdef12");
        Directory.CreateDirectory(legacyDirectory);
        File.Copy(source, Path.Combine(legacyDirectory, "old.ass"));
        File.Copy(Path.Combine(workspace.OriginalsDirectory, "manifest.json"), Path.Combine(legacyDirectory, "manifest.json"));
        // Export a different selection so the current root manifest no longer contains the old file.
        var catalog = workspace.Catalog!;
        catalog.Entries["other"] = new TextEntry { Id = "other", Original = "Other" };
        var group = catalog.Group("Интерфейс", "other", "Other");
        group.Add("other", "Text", "other");
        AssExchange.Export(workspace, [group]);
        Assert.False(Directory.Exists(legacyDirectory));
        Assert.Equal(1, AssExchange.Import(workspace).Imported);
        Assert.Equal("Привет", workspace.Translations["text_a"].Text);
        var next = new TextCatalog();
        workspace.UpdateLegacyAss(next);
        Assert.Empty(Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories));
        Assert.Equal("Привет", workspace.Translations["text_a"].Text);
    }

    private LocalizationWorkspace Workspace(string first, string? second = null)
    {
        var workspace = new LocalizationWorkspace(_root);
        workspace.UpdateLegacyAss(Catalog(first, second));
        return workspace;
    }

    private static TextCatalog Catalog(string first, string? second)
    {
        var catalog = new TextCatalog();
        // Language-neutral wire fixtures deliberately use the same reference in both languages.
        catalog.Entries["text_a"] = new TextEntry { Id = "text_a", Original = first, ChineseOriginal = first };
        var group = catalog.Group("Интерфейс", "fixture", "Fixture");
        group.Add("text_a", "Text", "fixture");
        if (second != null)
        {
            catalog.Entries["text_b"] = new TextEntry { Id = "text_b", Original = second, ChineseOriginal = second };
            group.Add("text_b", "Text", "fixture-b");
        }
        return catalog;
    }

    private static string SingleAss(LocalizationWorkspace workspace) => Directory.GetFiles(workspace.OriginalsDirectory, "*.ass", SearchOption.AllDirectories).Order(StringComparer.Ordinal).Last();

    private static string TranslateFile(LocalizationWorkspace workspace, string original, Func<string, string> translate, string name = "translated.ass")
    {
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        string destination = Path.Combine(workspace.Settings.TranslatedDirectory, name);
        File.WriteAllText(destination, translate(File.ReadAllText(original)), new UTF8Encoding(true));
        return destination;
    }

    private static void Write(string directory, string name, string text)
    {
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, name), text);
    }

    public void Dispose()
    {
        string parent = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "Alicia.Localization.Tests")) + Path.DirectorySeparatorChar;
        string target = Path.GetFullPath(_root);
        if (target.StartsWith(parent, StringComparison.OrdinalIgnoreCase) && Directory.Exists(target)) Directory.Delete(target, true);
    }
}
