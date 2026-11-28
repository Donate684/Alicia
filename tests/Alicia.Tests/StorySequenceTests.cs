using System.Text.Json;
using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class StorySequenceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.StorySequence", Guid.NewGuid().ToString("N"));

    [Fact]
    public void GraphJoin_FollowsBothAlternatives_InsteadOfInterruptingTheSecondBranch()
    {
        var edges = new List<DialogEdge>
        {
            new("0", "1", ""), new("1", "2", ""), new("1", "3", ""),
            new("2", "4", ""), new("3", "4", ""), new("4", "5", "")
        };
        var order = DialogFlowOrder.Order(["0", "1", "2", "3", "4", "5"], edges);
        Assert.Equal(6, order.Distinct().Count());
        Assert.True(order.ToList().IndexOf("4") > order.ToList().IndexOf("3"));
        Assert.True(order.ToList().IndexOf("4") > order.ToList().IndexOf("2"));
        Assert.Equal("5", order[^1]);
        edges.Add(new("5", "1", ""));
        Assert.Equal(6, DialogFlowOrder.Order(["0", "1", "2", "3", "4", "5"], edges).Distinct().Count());
    }

    [Fact]
    public void CompleteScenes_UseActualQuestOrder_PreserveRepetitions_AndSeparateUnlinkedMaterial()
    {
        var catalog = Source();
        var ids = catalog.Groups.SelectMany(group => group.Lines).Select(line => line.Id).Order(StringComparer.Ordinal).ToList();
        StorySequenceOrganizer.Organize(catalog);
        var main = catalog.Groups.First(group => group.Title.StartsWith("Основной сюжет", StringComparison.Ordinal));
        Assert.Equal("dlg_e0m1q100", main.Lines[0].SectionKey); // OrderIndex beats numeric quest/name sorting.
        int firstLater = main.Lines.FindIndex(line => line.SectionKey == "dlg_e0m1q13");
        Assert.True(firstLater > 0);
        Assert.All(main.Lines.Take(firstLater), line => Assert.Equal("dlg_e0m1q100", line.SectionKey));
        var scene = main.Lines.Where(line => line.SectionKey == "dlg_e0m1q100" && line.Role == "Реплика").ToList();
        Assert.True(scene.FindIndex(line => line.Node.EndsWith(":4", StringComparison.Ordinal)) > scene.FindIndex(line => line.Node.EndsWith(":3", StringComparison.Ordinal)));
        Assert.Equal("Имя говорящего", main.Lines[firstLater - 1].Role);
        var rows = CatalogPresentation.UniqueRows(catalog, main);
        Assert.Equal(2, rows.Count(row => catalog.Entries[row.Occurrence.TextId].Original == "相同的回答"));
        Assert.Equal(ids, catalog.Groups.SelectMany(group => group.Lines).Select(line => line.Id).Order(StringComparer.Ordinal));
        Assert.Contains(catalog.Groups, group => group.Title.StartsWith("Дополнительные диалоги", StringComparison.Ordinal));
        Assert.Single(catalog.Groups, group => group.Lines.Any(line => line.SectionKey == "dlg_e0m1q100"));
    }

    [Fact]
    public void ExistingTranslationsNumbersAndOldClipboardRemainValid_AfterReorderingScenes()
    {
        var workspace = new LocalizationWorkspace(Path.Combine(_root, "database"));
        workspace.UpdateLegacyTxt(Source());
        var originalRow = CatalogPresentation.Rows(workspace.Catalog!, workspace.Catalog!.Groups[0]).First();
        string oldCopy = ChineseTxtExchange.CopyRows(workspace, [originalRow]);
        var oldNumbers = ChineseTxtExchange.NumberIndex(workspace);
        workspace.SaveTranslations(new()
        {
            ["join"] = new TranslationRecord { TextId = "join", OriginalHash = CatalogJson.Hash("共同的结尾"), Text = "Сохранённый конец" }
        });
        string saved = File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json"));
        StorySequenceOrganizer.Organize(workspace.Catalog);
        ChineseTxtExchange.Export(workspace);
        Assert.Equal(saved, File.ReadAllText(Path.Combine(workspace.DirectoryPath, "translations.json")));
        var newNumbers = ChineseTxtExchange.NumberIndex(workspace);
        foreach (var (identity, number) in oldNumbers) Assert.Equal(number, newNumbers[identity]);
        var main = workspace.Catalog.Groups.First(group => group.Title.StartsWith("Основной сюжет", StringComparison.Ordinal));
        string copied = ChineseTxtExchange.CopyRows(workspace, CatalogPresentation.UniqueRows(workspace.Catalog, main));
        Assert.Contains("=== Сцена: dlg_e0m1q100 ===", copied, StringComparison.Ordinal);
        Assert.Contains("=== Имена и подписи: dlg_e0m1q100 ===", copied, StringComparison.Ordinal);
        Assert.Contains("=== Альтернативная ветка:", copied, StringComparison.Ordinal);
        Assert.Contains("=== Общее продолжение:", copied, StringComparison.Ordinal);
        Assert.Equal(0, ChineseTxtExchange.PreviewClipboard(workspace, copied).Errors);
        var applied = ChineseTxtExchange.ApplyClipboard(workspace, oldCopy.Replace("共同的结尾", "Новая концовка", StringComparison.Ordinal));
        Assert.Equal(0, applied.Errors);
        Assert.Equal("Новая концовка", workspace.Translations["join"].Text);
    }

    private TextCatalog Source()
    {
        var catalog = new TextCatalog { SourceLanguage = "CN", GroupingVersion = CatalogOrganizer.Version, Root = _root };
        var first = catalog.Group("Сюжет", "old1", "Смешанный пакет 1");
        first.ExportPartition = "CN/old1";
        var second = catalog.Group("Сюжет", "old2", "Смешанный пакет 2");
        second.ExportPartition = "CN/old2";
        Add(catalog, first, "join", "共同的结尾", "dlg_e0m1q100", "4");
        Add(catalog, first, "later", "后来的场景", "dlg_e0m1q13", "0");
        Add(catalog, first, "start", "开始", "dlg_e0m1q100", "0");
        Add(catalog, first, "branchA", "相同的回答", "dlg_e0m1q100", "2");
        Add(catalog, first, "name", "佩丽卡", "dlg_e0m1q100", "0", "Имя говорящего");
        Add(catalog, second, "branchB", "相同的回答", "dlg_e0m1q100", "3");
        Add(catalog, second, "choice", "选择", "dlg_e0m1q100", "1");
        Add(catalog, second, "finish", "结束", "dlg_e0m1q100", "5");
        Add(catalog, second, "unlinked", "另一段对话", "dlg_unlinked", "0");
        string config = Path.Combine(_root, "assets/config");
        Directory.CreateDirectory(config);
        File.WriteAllText(Path.Combine(config, "missions_catalog.json"), """
            {"Missions":{"main":{"MissionId":"mission_mai_e0m1","Quests":[
              {"QuestId":"mission_mai_e0m1_q#100","OrderIndex":0,"DialogId":"dlg_e0m1q100"},
              {"QuestId":"mission_mai_e0m1_q#13","OrderIndex":1,"DialogId":"dlg_e0m1q13"}]}}}
            """);
        string graphs = Path.Combine(_root, "extracted/gameplay/dialog");
        Directory.CreateDirectory(graphs);
        File.WriteAllText(Path.Combine(graphs, "dlg_e0m1q100.json"), """
            {"nodes":[{"$id":"0"},{"$id":"1"},{"$id":"2"},{"$id":"3"},{"$id":"4"},{"$id":"5"}],"connections":[
              {"_sourceNode":{"$ref":"0"},"_targetNode":{"$ref":"1"}},
              {"_sourceNode":{"$ref":"1"},"_targetNode":{"$ref":"2"}},
              {"_sourceNode":{"$ref":"1"},"_targetNode":{"$ref":"3"}},
              {"_sourceNode":{"$ref":"2"},"_targetNode":{"$ref":"4"}},
              {"_sourceNode":{"$ref":"3"},"_targetNode":{"$ref":"4"}},
              {"_sourceNode":{"$ref":"4"},"_targetNode":{"$ref":"5"}}]}
            """);
        return catalog;
    }

    private static void Add(TextCatalog catalog, TextGroup group, string id, string text, string scene, string node, string role = "Реплика")
    {
        catalog.Entries[id] = new TextEntry { Id = id, Original = text, ChineseOriginal = text, SourceLanguage = "CN" };
        group.Add(id, role, "extracted/gameplay/dialog/" + scene + ".json#" + id, scene + ":" + node, "佩丽卡");
        group.Lines[^1].SectionKey = scene;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
