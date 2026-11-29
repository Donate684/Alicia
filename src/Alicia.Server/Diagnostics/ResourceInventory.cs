using System.Text.Json;

namespace Alicia.Server.Diagnostics;

public sealed record ResourceEntry(string Id, string ExportPath, string Sha256, IReadOnlyList<string> Dependencies);
public sealed class ResourceInventory
{
    public int Version { get; set; } = 1;
    public string Provenance { get; set; } = "";
    public string BuildId { get; set; } = "";
    public List<ResourceEntry> Resources { get; set; } = [];
    public List<string> Verify(string exportsRoot)
    {
        if (Version != 1 || string.IsNullOrWhiteSpace(Provenance) || string.IsNullOrWhiteSpace(BuildId))
            throw new InvalidDataException("Resource inventory requires version1, provenance and build identity.");
        var findings = new List<string>();
        if (Resources.Count == 0) findings.Add("No resources declared: extraction completeness cannot be established.");
        string root = Path.GetFullPath(exportsRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var ids = Resources.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var duplicate in Resources.GroupBy(r => r.Id).Where(g => g.Count() > 1)) findings.Add("Duplicate resource ID: " + duplicate.Key);
        foreach (var resource in Resources)
        {
            string path = Path.GetFullPath(Path.Combine(root, resource.ExportPath));
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            { findings.Add("Export path escapes declared root: " + resource.Id); continue; }
            if (!File.Exists(path)) findings.Add("Missing export: " + resource.Id + " -> " + resource.ExportPath);
            else if (DiagnosticJson.Hash(File.ReadAllBytes(path)) != resource.Sha256) findings.Add("Export fingerprint mismatch: " + resource.Id);
            foreach (string dependency in resource.Dependencies)
                if (!ids.Contains(dependency)) findings.Add("Missing declared dependency: " + resource.Id + " -> " + dependency);
        }
        return findings;
    }
    public static ResourceInventory FromExportedIndex(RestorationIndex index, string provenance) => new()
    {
        Provenance = provenance + "; exported JSON snapshot only, not proof of original-bundle extraction completeness.",
        BuildId = DiagnosticJson.Hash(System.Text.Encoding.UTF8.GetBytes(DiagnosticJson.Serialize(index.SourceSha256))),
        Resources = index.SourceSha256.Select(p => new ResourceEntry(p.Key, p.Key, p.Value, [])).ToList()
    };
}
