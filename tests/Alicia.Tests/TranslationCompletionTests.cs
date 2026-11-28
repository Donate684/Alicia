using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class TranslationCompletionTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Alicia.Completion", Guid.NewGuid().ToString("N"));

    [Fact]
    public void Mark_PersistsForAllExactDuplicates_CountsAsReady_WithoutGameReplacement()
    {
        var workspace = Workspace();
        Assert.Equal(2, TranslationCompletion.SetNotRequired(workspace, ["a"], true));
        Assert.Equal(0, TranslationCompletion.SetNotRequired(workspace, ["a"], true));
        workspace = new LocalizationWorkspace(_directory);
        var coverage = TranslationCoverage.Measure(workspace.Catalog!, workspace.Translations, ["a", "b"]);
        Assert.Equal(100, coverage.Percentage);
        Assert.Equal(0, coverage.Pending);
        Assert.Equal("Не требует перевода", workspace.TranslationStatus(workspace.Catalog!.Entries["a"]));
        Assert.False(workspace.IsComplete(workspace.Catalog.Entries["different"]));
        Assert.Empty(workspace.BuildReadyDictionary());
        Assert.Empty(ClientTranslationInstaller.BuildSnapshot(workspace).ByText);
        TranslationCompletion.SetNotRequired(workspace, ["different"], true);
        var completed = Assert.Single(workspace.Catalog.Groups, group => group.Lines.Any(line => line.TextId == "a"));
        Assert.Equal(0, TxtExchange.Export(workspace, [completed], pendingOnly: true).Files);
        Assert.Equal(2, TranslationCompletion.SetNotRequired(workspace, ["b"], false));
        Assert.Equal(0, TranslationCoverage.Measure(workspace.Catalog, workspace.Translations, ["a", "b"]).Ready);
        Assert.Equal("Не переведено", workspace.TranslationStatus(workspace.Catalog.Entries["a"]));
        Assert.Empty(workspace.BuildReadyDictionary());
    }

    [Fact]
    public void Mark_DoesNotDestroyExistingTranslation_AndUndoRestoresIt()
    {
        var workspace = Workspace();
        Save(workspace, "a", "Привет");
        string before = workspace.Translations["a"].OriginalHash;
        TranslationCompletion.SetNotRequired(workspace, ["a"], true);
        Assert.Equal("Привет", workspace.Translations["a"].Text);
        Assert.Empty(ClientTranslationInstaller.BuildSnapshot(workspace).ByText);
        workspace = new LocalizationWorkspace(_directory);
        TranslationCompletion.SetNotRequired(workspace, ["a"], false);
        Assert.Equal("Привет", workspace.BuildReadyDictionary()["a"]);
        Assert.Equal(before, workspace.Translations["a"].OriginalHash);
        Assert.Equal("Привет", ClientTranslationInstaller.BuildSnapshot(workspace).ByText["你好"]);
    }

    [Fact]
    public void ChangedOriginal_InvalidatesMark_AndRequiresAnotherReview()
    {
        var workspace = Workspace();
        TranslationCompletion.SetNotRequired(workspace, ["a"], true);
        workspace.Catalog!.Entries["a"].Original = "新原文";
        var coverage = TranslationCoverage.Measure(workspace.Catalog, workspace.Translations, ["a"]);
        Assert.Equal(0, coverage.Ready);
        Assert.Equal(1, coverage.Stale);
        Assert.False(workspace.IsComplete(workspace.Catalog.Entries["a"]));
        Assert.Equal("Оригинал изменился", workspace.TranslationStatus(workspace.Catalog.Entries["a"]));
        Assert.Empty(workspace.BuildReadyDictionary());
    }

    [Fact]
    public void ClipboardTranslation_ReplacesMark_EvenWhenSameSavedTranslationIsSubmitted()
    {
        var workspace = Workspace();
        Save(workspace, "a", "Привет");
        Save(workspace, "b", "Привет");
        var group = workspace.Catalog!.Groups.First(group => group.Lines.Any(line => line.TextId == "a"));
        string source = ChineseTxtExchange.CopyRows(workspace, CatalogPresentation.UniqueRows(workspace.Catalog, group)
            .Where(row => workspace.Catalog.Entries[row.Occurrence.TextId].Original == "你好"));
        TranslationCompletion.SetNotRequired(workspace, ["a"], true);
        string reply = source.Replace("你好", "Привет", StringComparison.Ordinal);
        var result = ChineseTxtExchange.ApplyClipboard(workspace, reply);
        Assert.Equal(0, result.Errors);
        Assert.Equal(2, result.ImportedIds);
        Assert.All(workspace.Translations.Values, record => Assert.Empty(record.NotRequiredHash));
        Assert.Equal("Привет", ClientTranslationInstaller.BuildSnapshot(workspace).ByText["你好"]);
    }

    [Fact]
    public void Unmark_PreservesStaleTranslationHash_WithoutMakingItFresh()
    {
        var workspace = Workspace();
        Save(workspace, "a", "Старый перевод");
        string hash = workspace.Translations["a"].OriginalHash;
        workspace.Catalog!.Entries["a"].Original = "修改";
        TranslationCompletion.SetNotRequired(workspace, ["a"], true);
        Assert.True(workspace.IsComplete(workspace.Catalog.Entries["a"]));
        TranslationCompletion.SetNotRequired(workspace, ["a"], false);
        Assert.Equal(hash, workspace.Translations["a"].OriginalHash);
        Assert.False(workspace.IsComplete(workspace.Catalog.Entries["a"]));
        Assert.DoesNotContain("a", workspace.BuildReadyDictionary().Keys);
    }

    private static void Save(LocalizationWorkspace workspace, string id, string text) =>
        workspace.SaveTranslations(new() { [id] = new TranslationRecord
        {
            TextId = id, Text = text, OriginalHash = CatalogJson.Hash(workspace.Catalog!.Entries[id].Original),
            SourceFile = "test", ImportedAt = DateTimeOffset.UtcNow
        } });

    private LocalizationWorkspace Workspace()
    {
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Интерфейс", "first", "First");
        foreach (string id in new[] { "a", "b", "different" })
        {
            string text = id == "different" ? "你好！" : "你好";
            catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text, SourceLanguage = "CN" };
            var owner = id == "different" ? catalog.Group("Другая категория", "other", "Other") : group;
            owner.Add(id, "text", "fixture/" + id);
            owner.Lines[^1].SectionKey = owner.Key;
        }
        var workspace = new LocalizationWorkspace(_directory);
        workspace.Update(catalog);
        return workspace;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
    }
}
