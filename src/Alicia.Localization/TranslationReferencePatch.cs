namespace Alicia.Localization;

public sealed record ReferencePatchChange(int Line, string Section, string Key, string Before, string After, string Status, bool IsError = false);

public sealed class ReferencePatchReview
{
    public TranslationReferenceBook Result { get; init; } = new();
    public string Revision { get; init; } = "";
    public List<ReferencePatchChange> Changes { get; } = [];
    public int Errors => Changes.Count(change => change.IsError);
    public int Updates => Changes.Count(change => !change.IsError && change.Before != change.After);
    public string Summary => $"Изменений: {Updates}; ошибок: {Errors}. " + (Errors > 0 ? "Патч не будет применён." : "Остальные записи сохраняются.");
}

/// <summary>Mimori-like reference deltas, validated as one transaction before changing durable data.</summary>
public static class TranslationReferencePatch
{
    public const string Instructions = """
        Подготовь патч справочника, а не полный пересказ. Не меняй записи без необходимости.
        Секции: [glossary], [cards], [style]. Не добавляй вымышленные сведения.
        + добавить; += дополнить; = заменить; - удалить; ~ старое -> новое — переименовать.
        Глоссарий: [tag] китайский_термин=алиас: русский перевод (примечание).
        Карточки: Имя: текст карточки. Для переносов используй \n, для обратного слеша \\.
        Стайлгид: Общий: правила. Карточки и стайлгид включаются в контекст всегда.
        Глоссарий копируется только при наличии термина или алиаса в исходнике/имени говорящего.
        Пример синтаксиса (значения условные):
        [glossary]
        + [term] 中文术语=中文别名: Русский термин (примечание)
        = 中文术语: Уточнённый перевод
        [cards]
        + Имя персонажа: Характер и манера речи.\nОбращения и примечания.
        [style]
        = Общий: Общие правила перевода.\nВторая строка правил.
        Возвращай только нужные изменения; отсутствие записи в патче ничего не удаляет.
        """;

    public static ReferencePatchReview Preview(TranslationReferenceBook current, string patch)
    {
        var review = new ReferencePatchReview { Result = TranslationReferenceLibrary.Clone(current), Revision = current.Revision };
        string section = "glossary";
        int number = 0;
        foreach (string raw in patch.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            number++;
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("```", StringComparison.Ordinal) || line.StartsWith("//", StringComparison.Ordinal)) continue;
            if (line.StartsWith('[') && line.EndsWith(']') && !line.Contains(':') && !line.Contains('：'))
            {
                section = line[1..^1].ToLowerInvariant() switch
                {
                    "glossary" or "terms" or "глоссарий" => "glossary",
                    "cards" or "characters" or "карточки" => "cards",
                    "style" or "styleguide" or "стайлгид" => "style",
                    _ => "unknown"
                };
                if (section == "unknown") review.Changes.Add(new(number, section, "", "", line, "Неизвестная секция", true));
                continue;
            }
            try
            {
                string operation = "+";
                if (line.StartsWith("+=", StringComparison.Ordinal)) { operation = "+="; line = line[2..].Trim(); }
                else if (line[0] is '+' or '=' or '~' or '-') { operation = line[..1]; line = line[1..].Trim(); }
                if (operation == "-" && Separator(line) >= 0) operation = "+"; // Mimori markdown bullet compatibility.
                string lookup = "", body = line;
                if (operation == "~")
                {
                    int arrow = line.IndexOf("->", StringComparison.Ordinal);
                    int length = 2;
                    if (arrow < 0) { arrow = line.IndexOf('→'); length = 1; }
                    if (arrow < 1) throw new InvalidDataException("Переименование: ~ старое -> новое");
                    lookup = line[..arrow].Trim();
                    body = line[(arrow + length)..].Trim();
                }
                var change = section switch
                {
                    "glossary" => ChangeTerm(review.Result, operation, lookup, body),
                    "cards" => ChangeCard(review.Result, operation, lookup, body),
                    "style" => ChangeStyle(review.Result, operation, body),
                    _ => throw new InvalidDataException("Неизвестная секция")
                };
                review.Changes.Add(new(number, section, change.Key, change.Before, change.After,
                    change.Before == change.After ? "Без изменений" : operation));
            }
            catch (Exception ex) when (ex is InvalidDataException or ArgumentException)
            {
                review.Changes.Add(new(number, section, line, "", "", ex.Message, true));
            }
        }
        return review;
    }

    public static TranslationReferenceBook Apply(TranslationReferenceLibrary library, string patch, string? expectedRevision = null)
    {
        var current = library.Load();
        if (expectedRevision != null && current.Revision != expectedRevision)
            throw new InvalidDataException("Справочник изменился после просмотра. Проверьте патч заново.");
        var review = Preview(current, patch);
        if (review.Errors > 0) throw new InvalidDataException(review.Summary + " " + review.Changes.First(change => change.IsError).Status);
        return review.Updates == 0 ? current : library.Save(review.Result, review.Revision);
    }

    public static TranslationTerm ParseTerm(string body)
    {
        int colon = Separator(body);
        if (colon < 1 || string.IsNullOrWhiteSpace(body[(colon + 1)..])) throw new InvalidDataException("Ожидается термин=алиас: перевод");
        string left = body[..colon].Trim(), tag = "";
        if (left.StartsWith('['))
        {
            int end = left.IndexOf(']');
            if (end < 1) throw new InvalidDataException("Повреждён тег термина");
            tag = left[1..end]; left = left[(end + 1)..].Trim();
        }
        var keys = left.Split('=', StringSplitOptions.TrimEntries);
        if (keys.Any(string.IsNullOrWhiteSpace)) throw new InvalidDataException("Пустой термин или алиас");
        return new TranslationTerm(keys[0], keys.Skip(1).Where(alias => alias != keys[0]).Distinct(StringComparer.Ordinal).ToList(), body[(colon + 1)..].Trim(), tag);
    }

    private static (string Key, string Before, string After) ChangeTerm(TranslationReferenceBook book, string operation, string lookup, string body)
    {
        string key = operation == "~" ? lookup : operation == "-" ? body : ParseTerm(body).Term;
        var old = book.Terms.Find(term => term.Term == key);
        if (operation == "-") { if (old != null) book.Terms.Remove(old); return (key, old?.Canonical ?? "", ""); }
        TranslationTerm next = operation == "~" && Separator(body) < 0 && old != null ? ParseTerm(body + ": " + old.Translation) : ParseTerm(body);
        if (operation is "=" or "~" && old == null) throw new InvalidDataException("Не найден термин: " + key);
        if (next.Term != key && book.Terms.Any(term => term.Term == next.Term)) throw new InvalidDataException("Новое имя термина уже существует");
        if (operation == "+" && old != null && old.Canonical != next.Canonical) throw new InvalidDataException("Термин существует: используйте = или +=");
        if (operation == "+=" && old != null)
            next = next with { Translation = string.Join(" | ", old.Translation.Split(" | ").Concat(next.Translation.Split(" | ")).Distinct(StringComparer.Ordinal)),
                Aliases = old.Aliases.Concat(next.Aliases).Distinct(StringComparer.Ordinal).ToList(), Tag = next.Tag.Length == 0 ? old.Tag : next.Tag };
        if (operation == "~" && old != null)
            next = next with { Aliases = old.Aliases.Concat(next.Aliases).Append(old.Term).Where(alias => alias != next.Term).Distinct(StringComparer.Ordinal).ToList(),
                Tag = next.Tag.Length == 0 ? old.Tag : next.Tag };
        if (old != null) book.Terms.Remove(old);
        book.Terms.Add(next);
        return (key, old?.Canonical ?? "", next.Canonical);
    }

    private static (string Key, string Before, string After) ChangeCard(TranslationReferenceBook book, string operation, string lookup, string body)
    {
        int colon = Separator(body);
        string name = colon < 0 ? body : body[..colon].Trim();
        string key = operation == "~" ? lookup : name;
        var old = book.Cards.Find(card => card.Name == key);
        if (operation == "-") { if (old != null) book.Cards.Remove(old); return (key, old?.Body ?? "", ""); }
        if (operation is "=" or "~" && old == null) throw new InvalidDataException("Не найдена карточка: " + key);
        if (name.Length == 0) throw new InvalidDataException("Пустое имя карточки");
        string text = colon < 0 && operation == "~" && old != null ? old.Body : colon < 0 ? "" : Decode(body[(colon + 1)..].Trim());
        if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException("Пустая карточка");
        if (operation == "+" && old != null && old.Body != text) throw new InvalidDataException("Карточка существует: используйте = или +=");
        if (name != key && book.Cards.Any(card => card.Name == name)) throw new InvalidDataException("Новое имя карточки уже существует");
        if (operation == "+=" && old != null) text = Append(old.Body, text);
        if (old != null) book.Cards.Remove(old);
        book.Cards.Add(new(name, text));
        return (key, old?.Body ?? "", text);
    }

    private static (string Key, string Before, string After) ChangeStyle(TranslationReferenceBook book, string operation, string body)
    {
        if (operation == "~") throw new InvalidDataException("Стайлгид не переименовывается");
        string old = book.Styleguide;
        int colon = Separator(body);
        string text = operation == "-" ? "" : Decode((colon < 0 ? body : body[(colon + 1)..]).Trim());
        if (operation == "+" && old.Length > 0 && old != text) throw new InvalidDataException("Для изменения стайлгида используйте = или +=");
        book.Styleguide = operation == "+=" ? Append(old, text) : text;
        return ("Общий", old, book.Styleguide);
    }

    private static string Append(string old, string text) => old.Split("\n\n").Contains(text, StringComparer.Ordinal) ? old : old.Length == 0 ? text : old + "\n\n" + text;
    private static int Separator(string text) => text.AsSpan().IndexOfAny(':', '：');
    private static string Decode(string text)
    {
        var result = new System.Text.StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\') { result.Append(text[i]); continue; }
            if (++i == text.Length) throw new InvalidDataException("Незавершённый обратный слеш");
            result.Append(text[i] switch { 'n' => '\n', 'r' => '\r', '\\' => '\\', _ => throw new InvalidDataException("Неизвестная escape-последовательность") });
        }
        return result.ToString();
    }
}
