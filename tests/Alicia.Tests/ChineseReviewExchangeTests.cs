using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class ChineseReviewExchangeTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Alicia.ReviewCopy", Guid.NewGuid().ToString("N"));

    [Fact]
    public void Review_ContainsOnlyNumberedChineseThenSavedRussian_AndPatchUsesTheSameNumber()
    {
        var workspace = Workspace();
        Save(workspace, "a", "Привет {0}");
        Save(workspace, "b", "До свидания");
        var rows = Rows(workspace);
        var first = rows.Single(row => row.Occurrence.TextId == "a");
        int number = ChineseTxtExchange.NumberIndex(workspace)[ChineseTxtExchange.Identity(workspace.Catalog!, first)];
        string saved = File.ReadAllText(Path.Combine(_directory, "translations.json"));
        var review = ChineseTxtExchange.CopyForReview(workspace, [first]);
        Assert.Equal(1, review.Lines);
        Assert.Equal($"#{number} 你好{{0}}{Environment.NewLine}#{number} Привет {{0}}", review.Text);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(_directory, "translations.json")));
        var patch = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Здравствуй {{0}}");
        Assert.Equal(0, patch.Errors);
        Assert.Equal("Здравствуй {0}", workspace.Translations["a"].Text);
        Assert.Equal("До свидания", workspace.Translations["b"].Text);
    }

    [Fact]
    public void Review_SkipsUntranslatedAndNotRequiredRows_AndDoesNotInventRussianText()
    {
        var workspace = Workspace();
        Save(workspace, "a", "Привет {0}");
        Save(workspace, "b", "До свидания");
        TranslationCompletion.SetNotRequired(workspace, ["b"], true);
        var review = ChineseTxtExchange.CopyForReview(workspace, Rows(workspace));
        Assert.Equal(1, review.Lines);
        Assert.DoesNotContain("До свидания", review.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("未翻译", review.Text, StringComparison.Ordinal);
        Assert.Empty(ChineseTxtExchange.CopyForReview(workspace, Rows(workspace).Where(row => row.Occurrence.TextId == "c")).Text);
    }

    [Fact]
    public void ConflictingSavedVariants_AreSeparateRussianLines_InsteadOfAnInventedMergedTranslation()
    {
        var workspace = Workspace();
        var catalog = workspace.Catalog!;
        catalog.Entries["b"].Original = catalog.Entries["a"].Original;
        catalog.Entries["b"].ChineseOriginal = catalog.Entries["a"].Original;
        Save(workspace, "a", "Привет {0}");
        Save(workspace, "b", "Здравствуйте {0}");
        var review = ChineseTxtExchange.CopyForReview(workspace, Rows(workspace));
        Assert.Equal(1, review.Lines);
        Assert.Equal(3, review.Text.Split(Environment.NewLine).Length);
        Assert.Contains("Привет {0}", review.Text, StringComparison.Ordinal);
        Assert.Contains("Здравствуйте {0}", review.Text, StringComparison.Ordinal);
        Assert.DoesNotContain(" / ", review.Text, StringComparison.Ordinal);
    }

    private static List<CatalogDisplayRow> Rows(LocalizationWorkspace workspace) =>
        CatalogPresentation.UniqueRows(workspace.Catalog!, workspace.Catalog!.Groups[0]);

    private LocalizationWorkspace Workspace()
    {
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Интерфейс", "fixture", "fixture");
        foreach (var (id, chinese) in new[] { ("a", "你好{0}"), ("b", "再见"), ("c", "未翻译") })
        {
            catalog.Entries[id] = new TextEntry { Id = id, Original = chinese, ChineseOriginal = chinese, SourceLanguage = "CN" };
            group.Add(id, "text", "fixture/" + id);
            group.Lines[^1].SectionKey = "fixture";
        }
        var workspace = new LocalizationWorkspace(_directory);
        workspace.Update(catalog);
        return workspace;
    }

    private static void Save(LocalizationWorkspace workspace, string id, string text) => workspace.SaveTranslations(new()
    {
        [id] = new TranslationRecord { TextId = id, Text = text, OriginalHash = CatalogJson.Hash(workspace.Catalog!.Entries[id].Original) }
    });

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
    }
}
