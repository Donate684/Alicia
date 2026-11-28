using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class ChineseClipboardTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.ChineseClipboard", Guid.NewGuid().ToString("N"));

    [Fact]
    public void UniqueRows_CollapseExactChinese_KeepAllIdsAndContext_WithoutCuttingStoredScenes()
    {
        var workspace = Workspace();
        var catalog = workspace.Catalog!;
        var group = Assert.Single(catalog.Groups);
        Assert.Equal(4, CatalogPresentation.Rows(catalog, group).Count);
        var unique = CatalogPresentation.UniqueRows(catalog, group);
        Assert.Equal(3, unique.Count);
        var repeated = Assert.Single(unique, row => catalog.Entries[row.Occurrence.TextId].Original == "你好{0}");
        Assert.Equal(2, repeated.Occurrences.Count);
        Assert.Equal(2, repeated.TargetIds.Count);
        string copied = ChineseTxtExchange.CopyRows(workspace, unique);
        Assert.Equal(3, copied.Split(Environment.NewLine).Length);
        Assert.Single(copied.Split(Environment.NewLine), line => line.EndsWith(": 你好{0}", StringComparison.Ordinal));
        Assert.Equal(copied, ChineseTxtExchange.CopyRows(workspace, unique));
        // The file/source representation still contains both original scene occurrences.
        Assert.Equal(4, CatalogPresentation.Rows(catalog, group).Count);
    }

    [Fact]
    public void PartialReorderedReply_AppliesByNumber_ToEveryDuplicate_AndPreservesOmittedTranslations()
    {
        var workspace = Workspace();
        var rows = CatalogPresentation.UniqueRows(workspace.Catalog!, workspace.Catalog!.Groups[0]);
        var copied = ChineseTxtExchange.CopyRows(workspace, rows).Split(Environment.NewLine);
        string greeting = copied.Single(line => line.EndsWith(": 你好{0}", StringComparison.Ordinal));
        string goodbye = copied.Single(line => line.Contains("再见", StringComparison.Ordinal));
        workspace.SaveTranslations(new()
        {
            ["punctuation"] = new TranslationRecord { TextId = "punctuation", Text = "Готово!", OriginalHash = CatalogJson.Hash("你好{0}！") }
        });
        string reply = goodbye.Replace("再见", "До свидания", StringComparison.Ordinal) + "\n" +
            greeting.Replace("佩丽卡", "Перлика", StringComparison.Ordinal).Replace("你好{0}", "Привет {0}", StringComparison.Ordinal);
        string before = File.ReadAllText(Path.Combine(_root, "translations.json"));
        var preview = ChineseTxtExchange.PreviewClipboard(workspace, reply);
        Assert.Equal(2, preview.Ready);
        Assert.Equal(before, File.ReadAllText(Path.Combine(_root, "translations.json")));
        var applied = ChineseTxtExchange.ApplyClipboard(workspace, reply);
        Assert.Equal(3, applied.ImportedIds);
        Assert.Equal("Привет {0}", workspace.Translations["a"].Text);
        Assert.Equal(workspace.Translations["a"].Text, workspace.Translations["b"].Text);
        Assert.Equal("До свидания", workspace.Translations["goodbye"].Text);
        Assert.Equal("Готово!", workspace.Translations["punctuation"].Text);
        Assert.Equal(0, ChineseTxtExchange.ApplyClipboard(workspace, reply).ImportedIds);
    }

    [Fact]
    public void OmittedUntranslatedRows_StayUntranslated_AndOriginalCopiesAreSkipped()
    {
        var workspace = Workspace();
        string copied = Copy(workspace);
        Assert.Equal(0, ChineseTxtExchange.ApplyClipboard(workspace, copied).ImportedIds);
        Assert.Empty(workspace.Translations);
        string greeting = copied.Split(Environment.NewLine).Single(line => line.EndsWith(": 你好{0}", StringComparison.Ordinal));
        Assert.Equal(2, ChineseTxtExchange.ApplyClipboard(workspace,
            greeting.Replace("你好{0}", "Привет {0}", StringComparison.Ordinal)).ImportedIds);
        Assert.DoesNotContain("goodbye", workspace.Translations.Keys);
        Assert.DoesNotContain("punctuation", workspace.Translations.Keys);
    }

    [Fact]
    public void InvalidParameterAndUnknownNumber_AreShownAndSkipped_WhileValidRowsAreSaved()
    {
        var workspace = Workspace();
        var lines = Copy(workspace).Split(Environment.NewLine);
        string bad = lines.Single(line => line.EndsWith(": 你好{0}", StringComparison.Ordinal)).Replace("你好{0}", "Без параметра", StringComparison.Ordinal);
        string valid = lines.Single(line => line.Contains("再见", StringComparison.Ordinal)).Replace("再见", "До свидания", StringComparison.Ordinal);
        var review = ChineseTxtExchange.ApplyClipboard(workspace, bad + "\n#999999 Имя: Неизвестно\n" + valid);
        Assert.Equal(2, review.Errors);
        Assert.Equal(1, review.ImportedIds);
        Assert.Single(workspace.Translations);
        Assert.Equal("До свидания", workspace.Translations["goodbye"].Text);
    }

    [Fact]
    public void ConflictingReplyNumbers_RejectBothVariants_AndMarkdownEscapedHashIsAccepted()
    {
        var workspace = Workspace();
        string greeting = Copy(workspace).Split(Environment.NewLine).Single(line => line.EndsWith(": 你好{0}", StringComparison.Ordinal));
        string first = greeting.Replace("你好{0}", "Привет {0}", StringComparison.Ordinal);
        string second = greeting.Replace("你好{0}", "Здравствуйте {0}", StringComparison.Ordinal);
        var conflict = ChineseTxtExchange.ApplyClipboard(workspace, first + "\n" + second);
        Assert.Equal(0, conflict.ImportedIds);
        Assert.NotEqual(0, conflict.Errors);
        Assert.Empty(workspace.Translations);
        Assert.Equal(2, ChineseTxtExchange.ApplyClipboard(workspace, "```txt\n\\" + first + "\n```").ImportedIds);
    }

    [Fact]
    public void DifferentNumbersForSameChinese_CannotApplyConflictingTranslations()
    {
        var workspace = Workspace();
        var mapping = CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json"));
        var duplicates = mapping.Lines.Where(pair => pair.Value.Original == "你好{0}").Select(pair => pair.Key).ToList();
        Assert.Equal(2, duplicates.Count);
        string reply = $"#{duplicates[0]} Имя: Привет {{0}}\n#{duplicates[1]} Имя: Здравствуйте {{0}}";
        var review = ChineseTxtExchange.ApplyClipboard(workspace, reply);
        Assert.Equal(2, review.Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void UnknownSpeaker_IsOmitted_WithoutChangingPersistentNumber_AndColonsRemainContent()
    {
        var workspace = Workspace();
        var catalog = workspace.Catalog!;
        var row = CatalogPresentation.UniqueRows(catalog, catalog.Groups[0]).First();
        row.Occurrence.Speaker = "旁白";
        string legacyIdentity = ChineseTxtExchange.Identity(catalog, row);
        string copied = ChineseTxtExchange.CopyRows(workspace, [row]);
        Assert.DoesNotContain("旁白:", copied, StringComparison.Ordinal);
        Assert.EndsWith(" 你好{0}", copied, StringComparison.Ordinal);
        int number = ChineseTxtExchange.NumberIndex(workspace)[legacyIdentity];
        row.Occurrence.Speaker = "";
        Assert.Equal(legacyIdentity, ChineseTxtExchange.Identity(catalog, row));
        Assert.Equal(copied, ChineseTxtExchange.CopyRows(workspace, [row]));
        var review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Примечание: привет {{0}}");
        Assert.Equal(0, review.Errors);
        Assert.Equal("Примечание: привет {0}", workspace.Translations["a"].Text);
        review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} 旁白: Старый формат {{0}}");
        Assert.Equal(0, review.Errors);
        Assert.Equal("Старый формат {0}", workspace.Translations["a"].Text);
    }

    [Fact]
    public void NamelessTxt_RoundtripsNewAndLegacyFormat_WithoutDroppingColons()
    {
        var workspace = Workspace();
        foreach (var line in workspace.Catalog!.Groups.SelectMany(group => group.Lines)) line.Speaker = "";
        workspace.Update(workspace.Catalog);
        TxtExchange.Export(workspace);
        string file = Assert.Single(Directory.GetFiles(workspace.OriginalsDirectory, "*.txt"));
        string original = File.ReadAllText(file);
        Assert.DoesNotContain("旁白:", original, StringComparison.Ordinal);
        Directory.CreateDirectory(workspace.Settings.TranslatedDirectory);
        string target = Path.Combine(workspace.Settings.TranslatedDirectory, Path.GetFileName(file));
        File.WriteAllText(target, original.Replace("再见", "Примечание: до свидания", StringComparison.Ordinal));
        var report = TxtExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal("Примечание: до свидания", workspace.Translations["goodbye"].Text);
        File.WriteAllText(target, original.Replace("再见", "旁白: Старый формат", StringComparison.Ordinal));
        report = TxtExchange.Import(workspace);
        Assert.Empty(report.Errors);
        Assert.Equal("Старый формат", workspace.Translations["goodbye"].Text);
    }

    [Fact]
    public void ChangedChineseSource_RejectsOldNumber_WithoutReplacingStoredWork()
    {
        var workspace = Workspace();
        string greeting = Copy(workspace).Split(Environment.NewLine).Single(line => line.EndsWith(": 你好{0}", StringComparison.Ordinal));
        workspace.Catalog!.Entries["a"].Original = "变更{0}";
        var review = ChineseTxtExchange.ApplyClipboard(workspace, greeting.Replace("你好{0}", "Привет {0}", StringComparison.Ordinal));
        Assert.Equal(1, review.Errors);
        Assert.Empty(workspace.Translations);
    }

    [Fact]
    public void KnownSpeaker_CanBeOmitted_WhileNumbersTokensAndDuplicateTargetsStillApply()
    {
        var workspace = Workspace();
        var mapping = CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json"));
        int number = mapping.Lines.First(pair => pair.Value.Original == "你好{0}").Key;
        var review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Привет {{0}}");
        Assert.Equal(0, review.Errors);
        Assert.Equal(2, review.ImportedIds);
        Assert.Equal("Привет {0}", workspace.Translations["a"].Text);
        Assert.Equal("Привет {0}", workspace.Translations["b"].Text);
        review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Привет");
        Assert.Equal(1, review.Errors);
        Assert.Equal("Привет {0}", workspace.Translations["a"].Text);
        review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Перлика: Примечание: привет {{0}}");
        Assert.Equal(0, review.Errors);
        Assert.Equal("Примечание: привет {0}", workspace.Translations["a"].Text);
    }

    [Fact]
    public void NamelessKnownSpeakerReply_PreservesSentenceColons_AndAcceptsMarkdownEscapedTags()
    {
        var workspace = Workspace();
        var entry = workspace.Catalog!.Entries["goodbye"];
        entry.Original = "这就是<@qu.key>协议核心</>了。";
        entry.ChineseOriginal = entry.Original;
        workspace.Update(workspace.Catalog);
        TxtExchange.Export(workspace);
        var mapping = CatalogJson.Read<ChineseTxtMapping>(Path.Combine(_root, "cn-txt-mapping.json"));
        int number = mapping.Lines.First(pair => pair.Value.Original == entry.Original).Key;
        string text = "Вот и <@qu.key>Ядро протокола\\</>, сейчас быстро гляну. Хорошая новость: починить можно. Плохая новость: хлопот много.";
        var review = ChineseTxtExchange.ApplyClipboard(workspace, $"\\#{number} {text}");
        Assert.Equal(0, review.Errors);
        Assert.Equal(text.Replace("\\</>", "</>", StringComparison.Ordinal), workspace.Translations["goodbye"].Text);
        review = ChineseTxtExchange.ApplyClipboard(workspace, $"#{number} Вот и Ядро протокола, хорошая новость: починить можно.");
        Assert.Equal(1, review.Errors);
        Assert.Contains("разметка", review.Changes[0].Status, StringComparison.Ordinal);
    }

    private static string Copy(LocalizationWorkspace workspace) => ChineseTxtExchange.CopyRows(workspace,
        CatalogPresentation.UniqueRows(workspace.Catalog!, workspace.Catalog!.Groups[0]));

    private LocalizationWorkspace Workspace()
    {
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Сюжет", "scene", "Scene");
        foreach (var (id, text) in new[] { ("a", "你好{0}"), ("b", "你好{0}"), ("goodbye", "再见"), ("punctuation", "你好{0}！") })
        {
            catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text, SourceLanguage = "CN" };
            group.Add(id, "text", "fixture/" + id, speaker: "佩丽卡");
            group.Lines[^1].SectionKey = "scene";
        }
        var workspace = new LocalizationWorkspace(_root);
        workspace.Update(catalog);
        return workspace;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
