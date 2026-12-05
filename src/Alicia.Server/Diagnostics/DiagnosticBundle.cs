using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace Alicia.Server.Diagnostics;

public static class DiagnosticBundle
{
    private const long MaxEntryBytes = 128L * 1024 * 1024;
    public static Dictionary<string, string> FingerprintAssets(string assetsRoot)
    {
        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string folder in new[] { "config", "tables" })
        {
            string dir = Path.Combine(assetsRoot, folder);
            if (!Alicia.Core.Server.AssetFs.DirectoryExists(dir)) continue;
            foreach (string file in Alicia.Core.Server.AssetFs.EnumerateFiles(dir, "*.json", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
                hashes[Path.GetRelativePath(assetsRoot, file).Replace('\\', '/')] = DiagnosticJson.Hash(Alicia.Core.Server.AssetFs.ReadAllBytes(file));
        }
        return hashes;
    }
    public static string Write(string destination, DiagnosticRecording recording, string stateDump, IReadOnlyDictionary<string, string>? attachments = null)
    {
        destination = Path.GetFullPath(destination);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        string temporary = destination + ".tmp-" + Guid.NewGuid().ToString("N");
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal) { ["state-dump.json"] = Encoding.UTF8.GetBytes(stateDump) };
        recording.Manifest.SegmentCount = recording.Segments.Count;
        for (int i = 0; i < recording.Segments.Count; i++)
        {
            string prefix = $"segments/{i:D4}/";
            files[prefix + "checkpoint.json"] = Encoding.UTF8.GetBytes(DiagnosticJson.Serialize(recording.Segments[i].Initial));
            files[prefix + "events.jsonl"] = Encoding.UTF8.GetBytes(string.Join("\n", recording.Segments[i].Steps.Select(s => JsonSerializer.Serialize(s))) + "\n");
        }
        if (recording.Final != null) files["final-state.json"] = Encoding.UTF8.GetBytes(DiagnosticJson.Serialize(recording.Final));
        if (attachments != null) foreach (var (name, text) in attachments) files[(name.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ? "reports/" : "logs/") + Path.GetFileName(name)] = Encoding.UTF8.GetBytes(text);
        recording.Manifest.FileSha256 = files.ToDictionary(p => p.Key, p => DiagnosticJson.Hash(p.Value), StringComparer.Ordinal);
        files["manifest.json"] = Encoding.UTF8.GetBytes(DiagnosticJson.Serialize(recording.Manifest));
        try
        {
            using (var archive = ZipFile.Open(temporary, ZipArchiveMode.Create))
                foreach (var (name, bytes) in files)
                { using var stream = archive.CreateEntry(name, CompressionLevel.Fastest).Open(); stream.Write(bytes); }
            File.Move(temporary, destination, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
        return destination;
    }
    public static DiagnosticRecording Read(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        if (archive.Entries.Sum(e => e.Length) > 256L * 1024 * 1024) throw new InvalidDataException("Bundle is too large.");
        var manifest = JsonSerializer.Deserialize<DiagnosticManifest>(ReadBytes(archive, "manifest.json"), DiagnosticJson.Options) ?? throw new InvalidDataException("Manifest missing.");
        if (manifest.Version != 1 || manifest.SegmentCount is < 0 or > 128) throw new InvalidDataException("Unsupported recording version/segment count.");
        foreach (var (name, hash) in manifest.FileSha256)
            if (DiagnosticJson.Hash(ReadBytes(archive, name)) != hash) throw new InvalidDataException("Integrity mismatch: " + name);
        var recording = new DiagnosticRecording { Manifest = manifest };
        for (int i = 0; i < manifest.SegmentCount; i++)
        {
            string prefix = $"segments/{i:D4}/";
            foreach (string required in new[] { prefix + "checkpoint.json", prefix + "events.jsonl" })
                if (!manifest.FileSha256.ContainsKey(required)) throw new InvalidDataException("Unhashed required file: " + required);
            var segment = new DiagnosticSegment { Initial = JsonSerializer.Deserialize<DiagnosticCheckpoint>(ReadBytes(archive, prefix + "checkpoint.json"), DiagnosticJson.Options)! };
            foreach (string line in Encoding.UTF8.GetString(ReadBytes(archive, prefix + "events.jsonl")).Split('\n', StringSplitOptions.RemoveEmptyEntries))
                segment.Steps.Add(JsonSerializer.Deserialize<DiagnosticStep>(line, DiagnosticJson.Options)!);
            recording.Segments.Add(segment);
        }
        if (manifest.FileSha256.ContainsKey("final-state.json")) recording.Final = JsonSerializer.Deserialize<DiagnosticCheckpoint>(ReadBytes(archive, "final-state.json"), DiagnosticJson.Options);
        long previous = 0;
        foreach (var step in recording.Segments.SelectMany(s => s.Steps))
        {
            if (step.Sequence <= previous) throw new InvalidDataException("Non-monotonic event sequence.");
            previous = step.Sequence;
            if (step.CommandId == 1 && step.Kind == "packet") throw new InvalidDataException("Login packets are not replayable recordings.");
        }
        return recording;
    }
    private static byte[] ReadBytes(ZipArchive archive, string name)
    {
        var entry = archive.GetEntry(name) ?? throw new InvalidDataException("Missing bundle entry: " + name);
        if (entry.Length > MaxEntryBytes) throw new InvalidDataException("Oversized entry: " + name);
        using var stream = entry.Open(); using var buffer = new MemoryStream(); stream.CopyTo(buffer); return buffer.ToArray();
    }
}
