using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicia.Localization;

public sealed record TranslationTerm(string Term, List<string> Aliases, string Translation, string Tag = "")
{
    [JsonIgnore] public string Canonical => (Tag.Length > 0 ? "[" + Tag + "] " : "") + Term +
        string.Concat(Aliases.Select(alias => "=" + alias)) + ": " + Translation;
}

public sealed record TranslationCard(string Name, string Body);

public sealed class TranslationReferenceBook
{
    public string Styleguide { get; set; } = "";
    public List<TranslationTerm> Terms { get; set; } = [];
    public List<TranslationCard> Cards { get; set; } = [];
    [JsonIgnore] public string Revision { get; set; } = "";
}

public sealed record TranslationContext(string Text, int Cards, int MatchedTerms, int TotalTerms);

/// <summary>Durable styleguide, glossary and individual character cards beside translator data.</summary>
public sealed class TranslationReferenceLibrary(string workspaceDirectory)
{
    private string DirectoryPath => Path.Combine(workspaceDirectory, "reference-data");

    public TranslationReferenceBook Load()
    {
        var book = new TranslationReferenceBook();
        if (Directory.Exists(DirectoryPath))
        {
            string style = Path.Combine(DirectoryPath, "styleguide.md");
            string terms = Path.Combine(DirectoryPath, "glossary.json");
            if (File.Exists(style)) book.Styleguide = File.ReadAllText(style);
            if (File.Exists(terms)) book.Terms = CatalogJson.Read<List<TranslationTerm>>(terms);
            string cards = Path.Combine(DirectoryPath, "characters");
            if (Directory.Exists(cards))
                book.Cards = Directory.EnumerateFiles(cards, "*.json").Select(CatalogJson.Read<TranslationCard>).ToList();
        }
        Validate(book);
        book.Terms = book.Terms.OrderBy(term => term.Term, StringComparer.Ordinal).ToList();
        book.Cards = book.Cards.OrderBy(card => card.Name, StringComparer.Ordinal).ToList();
        book.Revision = Fingerprint(book);
        return book;
    }

    public TranslationReferenceBook Save(TranslationReferenceBook book, string expectedRevision)
    {
        Validate(book);
        Directory.CreateDirectory(workspaceDirectory);
        using var writeLock = new FileStream(Path.Combine(workspaceDirectory, "reference-data.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (Load().Revision != expectedRevision)
            throw new InvalidDataException("Справочник изменился. Перезагрузите его и повторите правку.");
        string stage = Path.Combine(workspaceDirectory, "reference-data.staging-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(stage, "characters"));
        File.WriteAllText(Path.Combine(stage, "styleguide.md"), book.Styleguide);
        CatalogJson.WriteAtomic(Path.Combine(stage, "glossary.json"), book.Terms.OrderBy(term => term.Term, StringComparer.Ordinal).ToList());
        foreach (var card in book.Cards)
            CatalogJson.WriteAtomic(Path.Combine(stage, "characters", CatalogJson.Hash(card.Name) + ".json"), card);
        string backup = Path.Combine(workspaceDirectory, "backups", "references-" + Guid.NewGuid().ToString("N"));
        bool previous = Directory.Exists(DirectoryPath);
        try
        {
            if (previous)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                Directory.Move(DirectoryPath, backup);
            }
            Directory.Move(stage, DirectoryPath);
        }
        catch
        {
            if (previous && !Directory.Exists(DirectoryPath) && Directory.Exists(backup)) Directory.Move(backup, DirectoryPath);
            throw;
        }
        return Load();
    }

    public static TranslationContext BuildFullContext(TranslationReferenceBook book) => BuildContext(book, [], includeAllTerms: true);

    public static TranslationContext BuildContext(TranslationReferenceBook book, IEnumerable<string> sourceTexts, bool includeAllTerms = false)
    {
        var texts = sourceTexts.Where(text => !string.IsNullOrEmpty(text)).ToList();
        var matched = book.Terms.Where(term => includeAllTerms || term.Aliases.Prepend(term.Term)
            .Any(key => texts.Any(text => ContainsTerm(text, key)))).OrderBy(term => term.Term, StringComparer.Ordinal).ToList();
        var blocks = new List<string>();
        if (!string.IsNullOrWhiteSpace(book.Styleguide)) blocks.Add("## Стайлгид\n" + book.Styleguide);
        // Character cards are intentionally unconditional, per the user's explicit workflow.
        if (book.Cards.Count > 0)
            blocks.Add("## Карточки персонажей\n" + string.Join("\n\n", book.Cards.OrderBy(card => card.Name, StringComparer.Ordinal)
                .Select(card => "### " + card.Name + "\n" + card.Body)));
        if (matched.Count > 0) blocks.Add((includeAllTerms ? "## Глоссарий\n" : "## Глоссарий для выбранного текста\n") + string.Join("\n", matched.Select(term => term.Canonical)));
        return new TranslationContext(string.Join("\n\n", blocks), book.Cards.Count, matched.Count, book.Terms.Count);
    }

    private static bool ContainsTerm(string text, string key)
    {
        for (int start = 0; start < text.Length;)
        {
            int index = text.IndexOf(key, start, StringComparison.OrdinalIgnoreCase);
            if (index < 0) return false;
            int end = index + key.Length;
            bool left = !AsciiWord(key[0]) || index == 0 || !AsciiWord(text[index - 1]);
            bool right = !AsciiWord(key[^1]) || end == text.Length || !AsciiWord(text[end]);
            if (left && right) return true;
            start = index + 1;
        }
        return false;
    }

    private static bool AsciiWord(char value) => char.IsAsciiLetterOrDigit(value) || value == '_';

    public static TranslationReferenceBook Clone(TranslationReferenceBook book) =>
        JsonSerializer.Deserialize<TranslationReferenceBook>(JsonSerializer.Serialize(book, CatalogJson.Options), CatalogJson.Options)!;

    private static string Fingerprint(TranslationReferenceBook book) => CatalogJson.Hash(JsonSerializer.Serialize(book, CatalogJson.Options));

    private static void Validate(TranslationReferenceBook book)
    {
        if (book.Terms.Any(term => string.IsNullOrWhiteSpace(term.Term) || string.IsNullOrWhiteSpace(term.Translation) ||
            term.Term.Contains('\n') || term.Aliases.Any(string.IsNullOrWhiteSpace)))
            throw new InvalidDataException("Термин и перевод должны быть непустыми; алиасы не могут быть пустыми.");
        if (book.Terms.Select(term => term.Term).Distinct(StringComparer.Ordinal).Count() != book.Terms.Count)
            throw new InvalidDataException("Повторён китайский термин.");
        if (book.Cards.Any(card => string.IsNullOrWhiteSpace(card.Name) || string.IsNullOrWhiteSpace(card.Body)) ||
            book.Cards.Select(card => card.Name).Distinct(StringComparer.Ordinal).Count() != book.Cards.Count)
            throw new InvalidDataException("Карточки должны иметь уникальные имена и непустой текст.");
    }
}
