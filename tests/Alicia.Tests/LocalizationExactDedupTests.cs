using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class LocalizationExactDedupTests
{
    [Fact]
    public void RepeatedQuestInstructions_ExportOnce_AndTranslationReachesEveryId()
    {
        string folder = Path.Combine(Path.GetTempPath(), "Alicia.ExactDedup", Guid.NewGuid().ToString("N"));
        try
        {
            const string instruction = "Find a way to exit the Rift Space.";
            var catalog = new TextCatalog { GroupingVersion = CatalogOrganizer.Version };
            var group = catalog.Group("Сюжет", "mission/rift", "Rift Space");
            for (int i = 0; i < 100; i++)
                Add(catalog, group, "quest_" + i, instruction);
            catalog.Entries["alias"] = new TextEntry { Id = "alias", Original = instruction, ChineseOriginal = instruction };
            group.Lines[0].Aliases.Add("alias");
            string[] variants = [instruction + " ", instruction.ToLowerInvariant(), "<b>" + instruction + "</b>",
                instruction + " {0}", instruction + " {1}", "Interact with the Rift portal."];
            for (int i = 0; i < variants.Length; i++) Add(catalog, group, "variant_" + i, variants[i]);

            var rows = CatalogPresentation.Rows(catalog, group);
            Assert.Equal(7, rows.Count);
            Assert.Equal(100, rows[0].Occurrences.Count);
            Assert.Equal(101, rows[0].TargetIds.Count);
            Assert.Equal(106, group.Lines.Count);
            Assert.Equal(107, catalog.Entries.Count);

            var workspace = new LocalizationWorkspace(folder);
            workspace.UpdateLegacyAss(catalog);
            var manifest = CatalogJson.Read<AssManifest>(Path.Combine(workspace.OriginalsDirectory, "manifest.json"));
            var file = Assert.Single(manifest.Files);
            Assert.Equal(7, file.Tokens.Count);
            Assert.Equal(101, manifest.Lines[file.Tokens[0]].TargetIds.Count);
            string ass = File.ReadAllText(Path.Combine(workspace.OriginalsDirectory, file.File));
            Assert.Single(ass.Split('\n'), line => line.StartsWith("Dialogue:", StringComparison.Ordinal)
                && line.TrimEnd('\r').Split(',', 10)[9] == instruction);

            string translated = string.Join('\n', ass.Split('\n').Select(line =>
            {
                if (!line.StartsWith("Dialogue:", StringComparison.Ordinal)) return line;
                var fields = line.TrimEnd('\r').Split(',', 10);
                if (fields[3] == "Default" && fields[9] == instruction) fields[9] = "Найдите выход из Разлома.";
                return string.Join(',', fields);
            }));
            Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
            File.WriteAllText(Path.Combine(workspace.Settings.TranslatedDirectory, "rift.ass"), translated);
            var result = AssExchange.Import(workspace);
            Assert.Empty(result.Errors);
            Assert.Empty(result.Conflicts);
            Assert.Equal(101, result.Imported);
            Assert.Equal(101, workspace.Translations.Count);
            Assert.All(rows[0].TargetIds, id => Assert.Equal("Найдите выход из Разлома.", workspace.Translations[id].Text));
            Assert.DoesNotContain("variant_0", workspace.Translations.Keys);
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text)
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text };
        group.Add(id, "Цель", "fixture/" + id, node: id);
        group.Lines[^1].SectionKey = "mission/" + id;
        group.Lines[^1].SectionTitle = id;
    }
}
