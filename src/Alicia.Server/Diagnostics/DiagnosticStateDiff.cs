using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Alicia.Server.Diagnostics;

public sealed record DiagnosticStateChange(string Path, string? BeforeJson, string? AfterJson);

public static class DiagnosticStateDiff
{
    public static List<DiagnosticStateChange> Compare(JsonElement before, JsonElement after, out bool truncated, int limit = 1024)
    {
        var changes = new List<DiagnosticStateChange>(); bool overflow = false;
        Visit(before, after, "", changes, Math.Max(1, limit), ref overflow);
        truncated = overflow; return changes;
    }
    private static void Visit(JsonElement before, JsonElement after, string path, List<DiagnosticStateChange> changes, int limit, ref bool overflow)
    {
        if (changes.Count >= limit) { overflow = true; return; }
        if (path.Length > 0 && before.ValueKind == after.ValueKind &&
            before.ValueKind is JsonValueKind.Object or JsonValueKind.Array &&
            before.GetRawText() == after.GetRawText()) return;
        if (before.ValueKind == JsonValueKind.Object && after.ValueKind == JsonValueKind.Object)
        {
            var left = before.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
            var right = after.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
            foreach (string key in left.Keys.Union(right.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal))
            {
                bool hasBefore = left.TryGetValue(key, out var oldValue), hasAfter = right.TryGetValue(key, out var newValue);
                string at = path + "/" + Escape(key);
                if (hasBefore && hasAfter) Visit(oldValue, newValue, at, changes, limit, ref overflow);
                else if (changes.Count < limit) changes.Add(new(at, hasBefore ? oldValue.GetRawText() : null, hasAfter ? newValue.GetRawText() : null));
                else overflow = true;
            }
        }
        else if (before.ValueKind == JsonValueKind.Array && after.ValueKind == JsonValueKind.Array && before.GetArrayLength() == after.GetArrayLength())
        {
            var right = after.EnumerateArray();
            int index = 0;
            foreach (var item in before.EnumerateArray())
            {
                right.MoveNext();
                Visit(item, right.Current, path + "/" + index.ToString(CultureInfo.InvariantCulture), changes, limit, ref overflow);
                index++;
            }
        }
        else if (before.ValueKind != after.ValueKind || before.GetRawText() != after.GetRawText())
            changes.Add(new(path, before.GetRawText(), after.GetRawText()));
    }
    private static string Escape(string key) => key.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);
    public static string Hash(JsonElement state) => DiagnosticJson.Hash(Encoding.UTF8.GetBytes(DiagnosticJson.Canonical(state)));

    public static bool TryRead(JsonElement root, string jsonPath, out JsonElement value)
    {
        value = root;
        if (jsonPath == "") return true;
        if (!jsonPath.StartsWith('/', StringComparison.Ordinal)) return false;
        foreach (string key in jsonPath[1..].Split('/').Select(p => p.Replace("~1", "/", StringComparison.Ordinal).Replace("~0", "~", StringComparison.Ordinal)))
        {
            if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty(key, out var child)) value = child;
            else if (value.ValueKind == JsonValueKind.Array && int.TryParse(key, CultureInfo.InvariantCulture, out int index) && index >= 0 && index < value.GetArrayLength()) value = value[index];
            else return false;
        }
        return true;
    }

    public static JsonNode Apply(JsonNode state, IEnumerable<DiagnosticStateChange> changes)
    {
        foreach (var change in changes)
        {
            if (change.Path == "") { state = JsonNode.Parse(change.AfterJson ?? "null") ?? throw new InvalidDataException("Null state root."); continue; }
            if (!change.Path.StartsWith('/', StringComparison.Ordinal)) throw new InvalidDataException("Invalid state-change path.");
            string[] parts = change.Path[1..].Split('/').Select(p => p.Replace("~1", "/", StringComparison.Ordinal).Replace("~0", "~", StringComparison.Ordinal)).ToArray();
            JsonNode parent = state;
            foreach (string part in parts[..^1])
                parent = parent is JsonArray array ? array[int.Parse(part, CultureInfo.InvariantCulture)]! : parent[part]!;
            string key = parts[^1];
            if (parent is JsonObject obj)
            {
                if (change.AfterJson == null) obj.Remove(key); else obj[key] = JsonNode.Parse(change.AfterJson);
            }
            else if (parent is JsonArray array) array[int.Parse(key, CultureInfo.InvariantCulture)] = JsonNode.Parse(change.AfterJson ?? "null");
            else throw new InvalidDataException("State-change parent is not a container.");
        }
        return state;
    }
}
