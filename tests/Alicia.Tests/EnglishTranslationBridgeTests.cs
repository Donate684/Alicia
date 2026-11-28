using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class EnglishTranslationBridgeTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.EnBridge", Guid.NewGuid().ToString("N"));

    [Fact]
    public void EnglishDictionary_UsesExactIds_AndPreservesChineseTranslatorState()
    {
        var workspace = Workspace(new() { ["a"] = "Hello {0}", ["b"] = "Greetings {0}" });
        Save(workspace, "a", "你好{0}", "Привет {0}");
        Add(workspace.Catalog!, "b", "你好{0}");
        string saved = File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json"));
        var result = EnglishTranslationBridge.Build(workspace);
        Assert.Equal("Привет {0}", result.Snapshot.ById["a"]);
        Assert.Equal("Привет {0}", result.Snapshot.ById["b"]);
        Assert.Equal("Привет {0}", result.Snapshot.ByText["Hello {0}"]);
        Assert.Equal("Привет {0}", result.Snapshot.ByText["Greetings {0}"]);
        Assert.DoesNotContain("你好{0}", result.Snapshot.ByText.Keys);
        Assert.Equal(0, result.UnsafeFormatting);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json")));
        Assert.Equal("你好{0}", workspace.Catalog!.Entries["a"].Original);
    }

    [Fact]
    public void ConflictingOrPartiallyCoveredEnglishDuplicates_UseIdsWithoutTextFallback()
    {
        var workspace = Workspace(new() { ["a"] = "Exit", ["b"] = "Exit", ["c"] = "Open", ["d"] = "Open" });
        Save(workspace, "a", "退出", "Выход");
        Save(workspace, "b", "离开", "Выйти");
        Save(workspace, "c", "打开", "Открыть");
        var result = EnglishTranslationBridge.Build(workspace);
        Assert.Equal("Выход", result.Snapshot.ById["a"]);
        Assert.Equal("Выйти", result.Snapshot.ById["b"]);
        Assert.Equal("Открыть", result.Snapshot.ById["c"]);
        Assert.Empty(result.Snapshot.ByText);
        Assert.Equal(2, result.AmbiguousTexts);
    }

    [Fact]
    public void MissingEnglish_ChangedParameters_AndExplicitNoTranslation_AreNotInstalled()
    {
        var workspace = Workspace(new() { ["a"] = "Value {1}", ["c"] = "Name" });
        Save(workspace, "a", "值{0}", "Значение {0}");
        Save(workspace, "missing", "缺失", "Нет");
        Save(workspace, "c", "名字", "Имя");
        TranslationCompletion.SetNotRequired(workspace, ["c"], true);
        var result = EnglishTranslationBridge.Build(workspace);
        Assert.Empty(result.Snapshot.ById);
        Assert.Empty(result.Snapshot.ByText);
        Assert.Equal(1, result.UnsafeFormatting);
        Assert.Equal(1, result.MissingEnglish);
    }

    private LocalizationWorkspace Workspace(Dictionary<string, string> english)
    {
        string table = Path.Combine(_root, "extracted", "TableCfg_Json", "I18nTextTable_EN.json");
        CatalogJson.WriteAtomic(table, english);
        var catalog = new TextCatalog { Root = _root, SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version };
        var group = catalog.Group("Интерфейс", "fixture", "fixture");
        Add(catalog, "fixture", "测试");
        group.Add("fixture", "text", "fixture");
        var workspace = new LocalizationWorkspace(Path.Combine(_root, "database"));
        workspace.Update(catalog);
        return workspace;
    }

    private static void Add(TextCatalog catalog, string id, string chinese) => catalog.Entries[id] = new()
    {
        Id = id, SourceLanguage = "CN", Original = chinese, ChineseOriginal = chinese
    };

    private static void Save(LocalizationWorkspace workspace, string id, string chinese, string translated)
    {
        Add(workspace.Catalog!, id, chinese);
        workspace.SaveTranslations(new() { [id] = new()
        {
            TextId = id, OriginalHash = CatalogJson.Hash(chinese), Text = translated
        } });
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
