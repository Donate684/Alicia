using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class TranslationReferenceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Alicia.References", Guid.NewGuid().ToString("N"));
    private TranslationReferenceLibrary Library => new(_root);

    [Fact]
    public void FullContext_IncludesAllTermsAliasesNotesCardsAndRules_WithoutSourceFiltering()
    {
        var book = new TranslationReferenceBook
        {
            Styleguide = "Сохранённые правила",
            Cards = [new("Первый", "Полный текст первой карточки"), new("Другой", "Полный текст другой карточки")],
            Terms = [new("源石", ["源石矿"], "Ориджиний"), new("工厂", [], "Фабрика")]
        };
        var context = TranslationReferenceLibrary.BuildFullContext(book);
        Assert.Equal(book.Cards.Count, context.Cards);
        Assert.Equal(book.Terms.Count, context.MatchedTerms);
        Assert.Equal(context.TotalTerms, context.MatchedTerms);
        Assert.Contains(book.Styleguide, context.Text, StringComparison.Ordinal);
        foreach (var card in book.Cards) Assert.Contains(card.Body, context.Text, StringComparison.Ordinal);
        foreach (var term in book.Terms) Assert.Contains(term.Canonical, context.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void Context_AlwaysIncludesEveryCardAndRules_ButOnlyTermsPresentInTheSource()
    {
        var book = new TranslationReferenceBook
        {
            Styleguide = "Общее правило",
            Cards = [new("佩丽卡", "Спокойная речь"), new("Другой персонаж", "Редкое обращение")],
            Terms = [new("源石", ["源石矿"], "Ориджиний"), new("工厂", [], "Фабрика"), new("AIC", [], "Комплекс")]
        };
        var context = TranslationReferenceLibrary.BuildContext(book, ["寻找源石矿", "进入AIC基地"]);
        Assert.Equal(2, context.Cards);
        Assert.Equal(2, context.MatchedTerms);
        Assert.Contains("Редкое обращение", context.Text, StringComparison.Ordinal);
        Assert.Contains("Общее правило", context.Text, StringComparison.Ordinal);
        Assert.Contains("Ориджиний", context.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("工厂", context.Text, StringComparison.Ordinal);
        var none = TranslationReferenceLibrary.BuildContext(book, ["别的文本"]);
        Assert.Equal(0, none.MatchedTerms);
        Assert.DoesNotContain("## Глоссарий", none.Text, StringComparison.Ordinal);
        Assert.Contains("Другой персонаж", none.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void GlossarySlicing_UsesAliasesAndAsciiBoundaries_WithoutJoiningDifferentLines()
    {
        var book = new TranslationReferenceBook
        {
            Terms = [new("AIC", [], "Комплекс"), new("终末地", ["终末"], "Эндфилд"), new("甲乙", [], "Не совпадает")]
        };
        Assert.Equal(0, TranslationReferenceLibrary.BuildContext(book, ["PAICK", "甲", "乙"]).MatchedTerms);
        Assert.Equal(2, TranslationReferenceLibrary.BuildContext(book, ["aic", "这是终末的世界"]).MatchedTerms);
    }

    [Fact]
    public void Patch_UpdatesAllReferenceTypes_AndKeepsUnmentionedRecords()
    {
        var saved = TranslationReferencePatch.Apply(Library, """
            [glossary]
            + [term] 源石=源石矿: Ориджиний (минерал)
            + 工厂: Фабрика
            [cards]
            + 佩丽卡: Спокойная речь\nВторая строка
            + Другой: Останется целиком
            [style]
            = Общий: Правило один\nПравило два
            """);
        Assert.Equal(2, saved.Cards.Count);
        Assert.Equal("Спокойная речь\nВторая строка", saved.Cards.Single(card => card.Name == "佩丽卡").Body);
        saved = TranslationReferencePatch.Apply(Library, """
            [glossary]
            += 源石=原矿: Руда
            ~ 工厂 -> 工业区: Промышленный район
            [cards]
            += 佩丽卡: Примечание
            [style]
            += Общий: Дополнение
            """);
        Assert.Equal(2, saved.Terms.Count);
        Assert.Contains("原矿", saved.Terms.Single(term => term.Term == "源石").Aliases);
        Assert.Contains("минерал", saved.Terms.Single(term => term.Term == "源石").Translation, StringComparison.Ordinal);
        Assert.Equal("Останется целиком", saved.Cards.Single(card => card.Name == "Другой").Body);
        Assert.Contains("Дополнение", saved.Styleguide, StringComparison.Ordinal);
        Assert.Equal(2, Directory.GetFiles(Path.Combine(_root, "reference-data/characters"), "*.json").Length);
        Assert.Single(Directory.GetDirectories(Path.Combine(_root, "backups"), "references-*"));
    }

    [Fact]
    public void Preview_IsReadOnly_AndMalformedPatchCannotPartiallyWriteValidEntries()
    {
        var current = TranslationReferencePatch.Apply(Library, "+ 中文: Перевод");
        string revision = current.Revision;
        string patch = "+ 新词: Новое слово\n= 不存在: Нет такой записи";
        var preview = TranslationReferencePatch.Preview(current, patch);
        Assert.Equal(1, preview.Errors);
        Assert.Equal(revision, Library.Load().Revision);
        Assert.Throws<InvalidDataException>(() => TranslationReferencePatch.Apply(Library, patch));
        Assert.Equal(revision, Library.Load().Revision);
        Assert.Single(Library.Load().Terms);
    }

    [Fact]
    public void ExplicitDeleteRenameAndIdempotentAdds_DoNotAffectOtherCardsOrTerms()
    {
        const string create = "[glossary]\n+ 中文: Перевод\n+ 保留: Сохранить\n[cards]\n+ A: Текст\n+ B: Сохранить";
        var book = TranslationReferencePatch.Apply(Library, create);
        Assert.Equal(book.Revision, TranslationReferencePatch.Apply(Library, create).Revision);
        book = TranslationReferencePatch.Apply(Library, "[glossary]\n- 中文\n[cards]\n~ A -> C\n- Неизвестный");
        Assert.Single(book.Terms);
        Assert.Equal("保留", book.Terms[0].Term);
        Assert.Equal(2, book.Cards.Count);
        Assert.Contains(book.Cards, card => card.Name == "C" && card.Body == "Текст");
    }

    [Fact]
    public void StalePreviewOrDirectEditorCannotOverwriteNewerReferenceData()
    {
        var old = TranslationReferencePatch.Apply(Library, "+ 中文: Старый перевод");
        var edited = TranslationReferenceLibrary.Clone(old);
        edited.Styleguide = "Несохранённые правила";
        TranslationReferencePatch.Apply(Library, "= 中文: Новый перевод");
        Assert.Throws<InvalidDataException>(() => Library.Save(edited, old.Revision));
        Assert.Throws<InvalidDataException>(() => TranslationReferencePatch.Apply(Library, "- 中文", old.Revision));
        Assert.Equal("Новый перевод", Library.Load().Terms[0].Translation);
    }

    [Fact]
    public void CardNamesCannotEscapeStorage_AndEscapedBackslashesSurvive()
    {
        var book = TranslationReferencePatch.Apply(Library, "[cards]\n+ ../外部: Путь C:\\\\data\\nВторая строка");
        Assert.Equal("Путь C:\\data\nВторая строка", book.Cards[0].Body);
        Assert.Single(Directory.GetFiles(Path.Combine(_root, "reference-data/characters"), "*.json"));
        Assert.False(File.Exists(Path.Combine(_root, "外部.json")));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
