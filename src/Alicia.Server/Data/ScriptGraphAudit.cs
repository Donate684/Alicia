using System.Security.Cryptography;
using System.Text.Json;
using Alicia.Server.Game;

namespace Alicia.Server.Data;

public sealed record ScriptAuditNode(string Kind, int? Id, string Type, string Support, string Path);
public sealed record ScriptAuditIssue(string Kind, string Path, string Message);
public sealed class ScriptAuditGraph
{
    public string Source { get; init; } = "";
    public string Scene { get; init; } = "";
    public int ScriptId { get; init; }
    public string Sha256 { get; init; } = "";
    public bool Embedded { get; init; }
    public List<ScriptAuditNode> Nodes { get; } = [];
    public List<ScriptAuditIssue> Issues { get; } = [];
}
public sealed class ScriptAuditReport
{
    public int Version { get; init; } = 1;
    public string Scope { get; init; } = "Raw level_data exports; static handler coverage, not gameplay completeness.";
    public int SourceFiles { get; set; }
    public Dictionary<string, string> RuntimeSourceSha256 { get; } = new(StringComparer.Ordinal);
    public List<ScriptAuditGraph> Graphs { get; } = [];
    public List<ScriptAuditIssue> SourceIssues { get; } = [];
}

/// <summary>Read-only inventory of every export, including non-embedded and malformed graphs.
/// Never silently discard a source just because the runtime loader cannot use it.</summary>
public static class ScriptGraphAudit
{
    public static ScriptAuditReport AnalyzeDirectory(string levelDataDirectory)
    {
        var report = new ScriptAuditReport();
        foreach (string file in Alicia.Core.Server.AssetFs.EnumerateFiles(levelDataDirectory, "*lv_data*.json").Order(StringComparer.Ordinal))
        {
            report.SourceFiles++;
            try
            {
                using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(file));
                string scene = doc.RootElement.GetProperty("sceneId").GetString() ?? "";
                if (!doc.RootElement.TryGetProperty("levelScripts", out var scripts)) continue;
                foreach (var script in scripts.EnumerateArray())
                {
                    string json = script.TryGetProperty("embeddedActionMap", out var map) && map.ValueKind == JsonValueKind.String
                        ? map.GetString() ?? "" : "";
                    report.Graphs.Add(AnalyzeGraph(Path.GetFileName(file), scene, script.GetProperty("scriptId").GetInt32(), json));
                }
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException)
            {
                report.SourceIssues.Add(new("invalid-source", Path.GetFileName(file), ex.Message));
            }
        }
        foreach (var group in report.Graphs.GroupBy(g => (g.Scene, g.ScriptId)).Where(g => g.Count() > 1))
            foreach (var graph in group)
                graph.Issues.Add(new("duplicate-script", "$", "Same scene/script ID occurs in multiple exports; runtime indexing may override it."));
        return report;
    }

    public static ScriptAuditGraph AnalyzeGraph(string source, string scene, int scriptId, string json)
    {
        var result = new ScriptAuditGraph
        {
            Source = source, Scene = scene, ScriptId = scriptId, Embedded = !string.IsNullOrEmpty(json),
            Sha256 = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(json)))
        };
        if (!result.Embedded)
        {
            result.Issues.Add(new("external-or-empty", "$", "No embedded graph. External refActionMapPath needs separate extraction/resolution."));
            return result;
        }
        try
        {
            using var doc = JsonDocument.Parse(json);
            var map = doc.RootElement.GetProperty("dataMap");
            var actions = CollectIds(map, "actionList", result);
            var getters = CollectIds(map, "getterList", result);
            foreach (var (list, kind) in new[] { ("headerList", "header"), ("actionList", "action"), ("getterList", "getter") })
            {
                if (!map.TryGetProperty(list, out var nodes) || nodes.ValueKind != JsonValueKind.Array)
                {
                    result.Issues.Add(new("missing-list", list, "Expected node array is absent."));
                    continue;
                }
                int index = 0;
                foreach (var node in nodes.EnumerateArray())
                {
                    string path = $"dataMap.{list}[{index++}]";
                    AddNode(node, kind, path, result);
                    InspectReferences(node, path, actions, getters, result);
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException)
        {
            result.Issues.Add(new("invalid-graph", "$", ex.Message));
        }
        return result;
    }

    private static HashSet<int> CollectIds(JsonElement map, string list, ScriptAuditGraph result)
    {
        var ids = new HashSet<int>();
        if (!map.TryGetProperty(list, out var nodes) || nodes.ValueKind != JsonValueKind.Array) return ids;
        foreach (var node in nodes.EnumerateArray())
        {
            int? id = NodeId(node);
            if (!id.HasValue) result.Issues.Add(new("missing-node-id", list, "Node has no integer _ID/_id."));
            else if (!ids.Add(id.Value)) result.Issues.Add(new("duplicate-node-id", list, $"Duplicate node ID {id}."));
        }
        return ids;
    }

    private static int? NodeId(JsonElement n) =>
        (n.TryGetProperty("_ID", out var id) || n.TryGetProperty("_id", out id)) && id.TryGetInt32(out int value) ? value : null;

    private static void AddNode(JsonElement node, string kind, string path, ScriptAuditGraph result)
    {
        string full = node.TryGetProperty("$type", out var t) ? t.GetString() ?? "" : "";
        string type = full.Split(',')[0].Split('.').Last();
        result.Nodes.Add(new(kind, NodeId(node), type, ScriptGraphCapabilities.Describe(kind, type), path));
        foreach (var property in node.EnumerateObject())
            AddNestedNodes(property.Value, path + "." + property.Name, result);
    }

    private static void AddNestedNodes(JsonElement value, string path, ScriptAuditGraph result)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            if (value.TryGetProperty("$type", out _)) AddNode(value, "condition", path, result);
            else foreach (var property in value.EnumerateObject())
                AddNestedNodes(property.Value, path + "." + property.Name, result);
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (var item in value.EnumerateArray()) AddNestedNodes(item, path + $"[{index++}]", result);
        }
    }

    private static void InspectReferences(JsonElement node, string path, HashSet<int> actions, HashSet<int> getters, ScriptAuditGraph result)
    {
        if (node.ValueKind == JsonValueKind.Object)
        foreach (var prop in node.EnumerateObject())
        {
            string at = path + "." + prop.Name;
            if (prop.Name == "idRef" && prop.Value.TryGetInt32(out int id) && id >= 0 && !getters.Contains(id))
                result.Issues.Add(new("unresolved-getter", at, $"Getter {id} is absent; inspect paramSource before assuming corruption."));
            if (prop.Name is "_nextID" or "_onTrueID" or "_onFalseID" or "_oneID" or "_twoID" or "_threeID" or "_defaultID")
                CheckAction(prop.Value, at, actions, result);
            if (prop.Name is "_idList" or "_caseIDList" && prop.Value.ValueKind == JsonValueKind.Array)
                foreach (var entry in prop.Value.EnumerateArray()) CheckAction(entry, at, actions, result);
            InspectReferences(prop.Value, at, actions, getters, result);
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (var entry in node.EnumerateArray()) InspectReferences(entry, path + $"[{index++}]", actions, getters, result);
        }
    }

    private static void CheckAction(JsonElement value, string path, HashSet<int> actions, ScriptAuditGraph result)
    {
        if (value.TryGetInt32(out int target) && target >= 0 && !actions.Contains(target))
            result.Issues.Add(new("unresolved-action", path, $"Action {target} is absent."));
    }
}
