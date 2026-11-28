using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

public sealed class TextCatalog
{
    public string SourceLanguage { get; set; } = "EN";
    public int Version { get; set; } = 1;
    public int GroupingVersion { get; set; }
    public string Root { get; set; } = "";
    public Dictionary<string, TextEntry> Entries { get; set; } = new(StringComparer.Ordinal);
    public List<TextGroup> Groups { get; set; } = [];
    public List<ScanIssue> Issues { get; set; } = [];
    public int FilesScanned { get; set; }
    public int EnglishEntries { get; set; }
    public int CandidateEntries { get; set; }
    public string Scope { get; set; } = "JSON tables, scenarios, level data and Lua. Binary assets, textures, FMV and runtime-only strings are not decoded.";

    public TextGroup Group(string category, string key, string title)
    {
        string id = CatalogJson.Hash(category + ":" + key);
        var existing = Groups.Find(g => g.Id == id);
        if (existing != null) return existing;
        var group = new TextGroup { Id = id, Category = category, Key = key, Title = title };
        Groups.Add(group);
        return group;
    }

    public TextEntry? Resolve(string id) => Entries.GetValueOrDefault(id);
    public string Text(string id) => Resolve(id)?.Original ?? id;
}

public sealed class TextEntry
{
    public string Id { get; set; } = "";
    public string Original { get; set; } = "";
    public string ChineseOriginal { get; set; } = "";
    public string SourceLanguage { get; set; } = "EN";
    public string Kind { get; set; } = "localized";
    public List<TextReference> References { get; set; } = [];
}

public sealed record TextReference(string File, string JsonPath, string Entity, string Field, int Order = 0);
public sealed record ScanIssue(string File, string Message);
public sealed record ContextEvidence(string Kind, string Value, string File, string JsonPath, string Confidence = "explicit");
public sealed record DialogEdge(string Source, string Target, string Data);

public sealed class TextGroup
{
    public string Id { get; set; } = "";
    public string Category { get; set; } = "";
    public string Key { get; set; } = "";
    public string Title { get; set; } = "";
    public string ExportPartition { get; set; } = "";
    public List<ContextEvidence> Context { get; set; } = [];
    public List<TextOccurrence> Lines { get; set; } = [];
    public List<DialogEdge> Edges { get; set; } = [];
    public string OrderBasis { get; set; } = "source order; not gameplay chronology";
    public string Display => $"{Title}  ·  {Lines.Count}";

    public void Add(string textId, string role, string source, string node = "", string speaker = "", string details = "")
    {
        string id = CatalogJson.Hash($"{Id}|{textId}|{role}|{source}|{node}");
        if (Lines.Any(l => l.Id == id)) return;
        Lines.Add(new TextOccurrence
        {
            Id = id, TextId = textId, Role = role, Source = source,
            Node = node, Speaker = speaker, Details = details, Order = Lines.Count + 1
        });
    }
}

public sealed class TextOccurrence
{
    public string SectionKey { get; set; } = "";
    public string SectionTitle { get; set; } = "";
    public string ContextLabel { get; set; } = "";
    public List<string> Aliases { get; set; } = [];
    public string Id { get; set; } = "";
    public string TextId { get; set; } = "";
    public string Role { get; set; } = "";
    public string Speaker { get; set; } = "";
    public string Node { get; set; } = "";
    public int Order { get; set; }
    public string Source { get; set; } = "";
    public string Details { get; set; } = "";
}

public static partial class CatalogJson
{
    public static JsonSerializerOptions Options { get; } = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)))[..24];
    public static string JsonPath(string value) => value.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);
    public static string TextValue(this JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(name, out var child) && child.ValueKind == JsonValueKind.String
            ? child.GetString() ?? "" : "";
    public static JsonElement Child(this JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(name, out var child) ? child : default;
    public static IEnumerable<JsonElement> Items(this JsonElement value) =>
        value.ValueKind == JsonValueKind.Array ? value.EnumerateArray() : [];
    public static IEnumerable<JsonProperty> Properties(this JsonElement value) =>
        value.ValueKind == JsonValueKind.Object ? value.EnumerateObject() : [];
    public static string Clean(string value) => Markup().Replace(value, "").Trim();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex Markup();

    public static void WriteAtomic<T>(string path, T value)
    {
        string full = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        string temporary = full + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(value, Options), new UTF8Encoding(false));
            File.Move(temporary, full, true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    public static T Read<T>(string path) => JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
        ?? throw new InvalidDataException($"Empty JSON: {path}");

    public static string FindRoot(string? start = null)
    {
        foreach (string seed in new[] { start ?? Environment.CurrentDirectory, AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(seed); dir != null; dir = dir.Parent)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "extracted", "TableCfg_Json"))) return dir.FullName;
            }
        }
        throw new DirectoryNotFoundException("Укажите папку Endfield Alpha с extracted/TableCfg_Json.");
    }
}
