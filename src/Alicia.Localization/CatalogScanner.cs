using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

public sealed partial class CatalogScanner
{
    private readonly TextCatalog _catalog = new();
    private readonly Dictionary<string, List<ContextEvidence>> _uses = new(StringComparer.Ordinal);
    private readonly Dictionary<string, JsonElement> _tables = new(StringComparer.Ordinal);
    private readonly List<(string File, JsonDocument Document)> _documents = [];
    private readonly HashSet<string> _entities = new(StringComparer.Ordinal);
    private int _referenceOrder;

    public TextCatalog Scan(string root, IProgress<string>? progress = null)
    {
        _catalog.Root = Path.GetFullPath(root);
        string tables = Path.Combine(root, "extracted", "TableCfg_Json");
        if (!Directory.Exists(tables)) throw new DirectoryNotFoundException(tables);
        try
        {
            foreach (string file in Directory.EnumerateFiles(tables, "*.json").Order(StringComparer.Ordinal)) Load(file);
            foreach (var source in _documents)
                _tables[Path.GetFileNameWithoutExtension(source.File)] = source.Document.RootElement;
            LoadLanguages();
            var roots = new[] { Path.Combine(root, "extracted", "gameplay"), Path.Combine(root, "extracted", "gamedata"), Path.Combine(root, "Alicia", "assets", "config") };
            foreach (string directory in roots.Where(Directory.Exists))
                foreach (string file in Directory.EnumerateFiles(directory, "*.json", SearchOption.AllDirectories).Order(StringComparer.Ordinal)) Load(file);
            foreach (var (table, data) in _tables.Where(t => !t.Key.StartsWith("I18nTextTable_", StringComparison.Ordinal)))
                foreach (var row in Rows(data)) _entities.Add(row.Key);
            foreach (var source in _documents.Where(d => d.File.Contains("gameplay/dialog/", StringComparison.Ordinal)))
                _entities.Add(Path.GetFileNameWithoutExtension(source.File));
            int count = 0;
            foreach (var source in _documents)
            {
                if (++count % 50 == 0) progress?.Report($"Индексирование {count}/{_documents.Count}: {source.File}");
                if (Path.GetFileName(source.File).StartsWith("I18nTextTable_", StringComparison.Ordinal)) continue;
                _referenceOrder = 0;
                Walk(source.Document.RootElement, source.File, "", "", new Dictionary<string, string>());
            }
            BuildTableGroups();
            new DialogIndexer(_catalog, _tables, _uses).Build(_documents);
            ScanLua(root);
            AddUnclassified();
            CatalogOrganizer.Organize(_catalog);
            _catalog.Groups.RemoveAll(g => g.Lines.Count == 0);
            _catalog.Groups = _catalog.Groups.OrderBy(g => g.Category, StringComparer.Ordinal).ThenBy(g => g.Title, NaturalOrder.Instance).ToList();
            _catalog.CandidateEntries = _catalog.Entries.Values.Count(e => e.Kind != "localized");
            return _catalog;
        }
        finally
        {
            foreach (var source in _documents) source.Document.Dispose();
        }
    }

    private void Load(string file)
    {
        string relative = Path.GetRelativePath(_catalog.Root, file).Replace('\\', '/');
        try
        {
            _documents.Add((relative, JsonDocument.Parse(File.ReadAllText(file), new JsonDocumentOptions { MaxDepth = 256 })));
            _catalog.FilesScanned++;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            _catalog.Issues.Add(new ScanIssue(relative, ex.Message));
        }
    }

    private void LoadLanguages()
    {
        if (!_tables.TryGetValue("I18nTextTable_EN", out var english)) throw new InvalidDataException("Missing I18nTextTable_EN.json");
        foreach (var value in english.Properties())
        {
            _catalog.Entries[value.Name] = new TextEntry { Id = value.Name, Original = value.Value.GetString() ?? "" };
        }
        _catalog.EnglishEntries = _catalog.Entries.Count;
        // CN-only records remain visible, but never masquerade as English.
        if (_tables.TryGetValue("I18nTextTable_CN", out var chinese))
            foreach (var value in chinese.Properties())
            {
                _catalog.Entries.TryAdd(value.Name, new TextEntry { Id = value.Name, Original = value.Value.GetString() ?? "", SourceLanguage = "CN" });
                _catalog.Entries[value.Name].ChineseOriginal = value.Value.GetString() ?? "";
            }
    }

    internal static void RefreshChineseReferences(TextCatalog catalog)
    {
        if (string.IsNullOrEmpty(catalog.Root)) return;
        string path = Path.Combine(catalog.Root, "extracted", "TableCfg_Json", "I18nTextTable_CN.json");
        if (!File.Exists(path)) return; // Offline catalogs retain their cached reference text.
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var entry in catalog.Entries.Values)
            entry.ChineseOriginal = entry.Kind == "localized" ? document.RootElement.TextValue(entry.Id) : "";
    }

    private void Walk(JsonElement value, string file, string pointer, string entity, Dictionary<string, string> inherited)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var context = new Dictionary<string, string>(inherited);
            foreach (var p in value.Properties())
                if (ContextField().IsMatch(p.Name) && p.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
                    context[p.Name] = p.Value.ToString();
            var scene = ScenePattern().Match(file);
            if (scene.Success) context["sceneFromFile"] = scene.Value;
            foreach (var p in value.Properties())
            {
                string path = pointer + "/" + CatalogJson.JsonPath(p.Name);
                string row = _entities.Contains(p.Name) ? p.Name : entity;
                if (p.Value.ValueKind == JsonValueKind.String)
                {
                    string text = p.Value.GetString() ?? "";
                    if (_catalog.Resolve(text) is { } entry)
                        AddReference(entry, file, path, row, p.Name);
                    else if (p.Name.Equals("id", StringComparison.OrdinalIgnoreCase) && value.Child("text").ValueKind == JsonValueKind.String && text.Length > 0)
                    {
                        string original = value.TextValue("text");
                        var missing = new TextEntry { Id = text, Original = original, SourceLanguage = "unknown", Kind = "missing-localization" };
                        _catalog.Entries.TryAdd(text, missing);
                        AddReference(_catalog.Entries[text], file, path, row, "id");
                    }
                    else if (IsLiteralField(p.Name, text)) AddCandidate(text, file, path, row, p.Name, "literal-json");
                    if (text.TrimStart().StartsWith('{') && text.TrimEnd().EndsWith('}'))
                    {
                        try
                        {
                            using var embedded = JsonDocument.Parse(text, new JsonDocumentOptions { MaxDepth = 256 });
                            Walk(embedded.RootElement, file, path + "/@json", row, context);
                            IndexScriptScope(embedded.RootElement, file, path, context);
                        }
                        catch (JsonException) { /* Not every brace-delimited literal is JSON. */ }
                    }
                    if (_entities.Contains(text))
                    {
                        if (!_uses.TryGetValue(text, out var list)) _uses[text] = list = [];
                        list.Add(new ContextEvidence("reference", string.Join("; ", context.OrderBy(c => c.Key).Select(c => $"{c.Key}={c.Value}")), file, path));
                    }
                }
                else Walk(p.Value, file, path, row, context);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            int i = 0;
            foreach (var child in value.Items())
            {
                string path = pointer + "/" + i++;
                if (child.ValueKind == JsonValueKind.String)
                {
                    string text = child.GetString() ?? "";
                    if (_catalog.Resolve(text) is { } entry) AddReference(entry, file, path, entity, "array-reference");
                    if (_entities.Contains(text))
                    {
                        if (!_uses.TryGetValue(text, out var list)) _uses[text] = list = [];
                        list.Add(new ContextEvidence("reference", string.Join("; ", inherited.Select(c => $"{c.Key}={c.Value}")), file, path));
                    }
                }
                else Walk(child, file, path, entity, inherited);
            }
        }
    }

    private void AddReference(TextEntry entry, string file, string pointer, string entity, string field)
    {
        if (entry.References.Any(r => r.File == file && r.JsonPath == pointer)) return;
        entry.References.Add(new TextReference(file, pointer, entity, field, _referenceOrder++));
    }

    private void AddCandidate(string text, string file, string pointer, string entity, string field, string kind)
    {
        string id = "literal:" + CatalogJson.Hash(file + "#" + pointer);
        _catalog.Entries.TryAdd(id, new TextEntry { Id = id, Original = text, Kind = kind, SourceLanguage = "unknown" });
        AddReference(_catalog.Entries[id], file, pointer, entity, field);
    }

    private static bool IsLiteralField(string field, string text) => text.Length > 1 &&
        LiteralField().IsMatch(field) && !text.Contains('/') &&
        (text.Contains(' ') || text.Any(c => c >= 0x400 && char.IsLetter(c))) &&
        !field.StartsWith('_') && !text.StartsWith("Beyond.", StringComparison.Ordinal);

    private void ScanLua(string root)
    {
        string directory = Path.Combine(root, "extracted", "luascripts");
        if (!Directory.Exists(directory)) return;
        foreach (string file in Directory.EnumerateFiles(directory, "*.lua", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            string relative = Path.GetRelativePath(root, file).Replace('\\', '/');
            int lineNumber = 0;
            foreach (string line in File.ReadLines(file))
            {
                lineNumber++;
                if (line.TrimStart().StartsWith("--", StringComparison.Ordinal)) continue;
                foreach (Match match in LuaString().Matches(line))
                {
                    string value = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
                    if (_catalog.Resolve(value) is { } entry) AddReference(entry, relative, $"line:{lineNumber}:{match.Index}", "", "lua-reference");
                    else if (IsLiteralField("text", value)) AddCandidate(value, relative, $"line:{lineNumber}:{match.Index}", "", "lua-literal-candidate", "literal-lua");
                }
            }
            _catalog.FilesScanned++;
        }
    }

    [GeneratedRegex("^(MissionId|QuestId|SceneId|MissionAreaLevelId|DescriptionKey|QuestName|EpisodeId|SourceAsset|DialogId|ScriptId|LevelScriptId|TriggerType|ConditionId|LevelLogicId|EntityDataIdKey|\\$type)$", RegexOptions.IgnoreCase)]
    private static partial Regex ContextField();
    [GeneratedRegex("(?:map|tut)[0-9]+_(?:lv|dg|fc)[0-9]+")]
    private static partial Regex ScenePattern();
    [GeneratedRegex("^(?:text|name|desc|description|content|title|subtitle|label|hint|message|dialogText|subtitleText)$", RegexOptions.IgnoreCase)]
    private static partial Regex LiteralField();
    [GeneratedRegex("\"([^\"\\\\]*(?:\\\\.[^\"\\\\]*)*)\"|'([^'\\\\]*(?:\\\\.[^'\\\\]*)*)'")]
    private static partial Regex LuaString();
}
