using System.Globalization;
using System.Text;
using System.Text.Json;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;

namespace Alicia.Inspect;

internal static class DiagnosticQueries
{
    public static async Task<int> RunAsync(string[] args)
    {
        try
        {
            string op = args[0].ToLowerInvariant();
            return op switch
            {
                "replay" => await ReplayAsync(args),
                "recording" => Recording(args),
                "index" => Index(args),
                "explain" => Explain(args),
                "reference" => Reference(args),
                "scenario" => await ScenarioAsync(args),
                "resources" => Resources(args),
                _ => throw new ArgumentException("Unknown diagnostic command.")
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        { Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message); return 2; }
    }
    private static string Require(string[] args, int index) => args.Length > index ? args[index] : throw new ArgumentException("Missing argument; see docs/RESTORATION_TOOLS.md.");
    private static string? Option(string[] args, string key)
    {
        int index = Array.IndexOf(args, key);
        return index >= 0 ? Require(args, index + 1) : null;
    }
    private static void Write(string path, string text)
    {
        path = Path.GetFullPath(path); Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp"; File.WriteAllText(temporary, text); File.Move(temporary, path, overwrite: true);
    }
    private static RestorationIndex LoadIndex() => RestorationIndex.Build(InspectQueries.ResolveAssetsRoot());
    private static async Task<int> ReplayAsync(string[] args)
    {
        string path = Require(args, 1); var recording = DiagnosticBundle.Read(path);
        using var server = new GameServer(); using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var result = await server.ReplayAsync(recording, args.Contains("--allow-assets", StringComparer.Ordinal), timeout.Token);
        string output = Option(args, "--output") ?? Path.GetFullPath(path) + ".replay";
        Write(Path.Combine(output, "replay-result.json"), DiagnosticJson.Serialize(result));
        Write(Path.Combine(output, "EPISODE_REPORT.md"), DiagnosticExplanation.RecordingReport(recording, LoadIndex(), result));
        Console.WriteLine($"Replay: compatible={result.Compatible}, matches={result.Matches}, steps={result.ExecutedSteps}. Output: {Path.GetFullPath(output)}");
        return result.Matches ? 0 : 1;
    }
    private static int Recording(string[] args)
    {
        string op = Require(args, 1); string path = Require(args, 2); var recording = DiagnosticBundle.Read(path);
        if (op == "inspect")
        {
            Console.WriteLine(DiagnosticJson.Serialize(new { recording.Manifest, Steps = recording.Segments.Sum(s => s.Steps.Count), InitialScene = recording.Segments.FirstOrDefault()?.Initial.World.SceneName, FinalScene = recording.Final?.World.SceneName }));
        }
        else if (op == "report")
        {
            string output = Option(args, "--output") ?? path + ".report";
            Write(Path.Combine(output, "EPISODE_REPORT.md"), DiagnosticExplanation.RecordingReport(recording, LoadIndex()));
            Console.WriteLine(Path.GetFullPath(output));
        }
        else throw new ArgumentException("recording inspect|report <bundle.zip> [--output directory]");
        return 0;
    }
    private static int Index(string[] args)
    {
        string output = Require(args, 1); var index = LoadIndex();
        Write(Path.Combine(output, "restoration-index.json"), DiagnosticJson.Serialize(index));
        Write(Path.Combine(output, "capabilities.json"), DiagnosticJson.Serialize(index.Capabilities));
        var text = new StringBuilder().AppendLine("# Resource and implementation findings").AppendLine();
        text.AppendLine("Unresolved references are investigation candidates, not proof of broken extraction. Graph entity links assume the local scene unless explicitly resolved. Node handlers remain partial. Full findings and source hashes are in restoration-index.json.").AppendLine();
        foreach (string finding in index.Findings.Take(1000)) text.AppendLine("- " + finding);
        Write(Path.Combine(output, "RESOURCE_FINDINGS.md"), text.ToString());
        text.Clear().AppendLine("# AI handoff: server restoration capabilities").AppendLine();
        text.AppendLine("Implemented tooling: bounded versioned recording/export with checkpoints and state changes; isolated production-handler replay with packet/state divergence reports; evidence-labelled explanations; bidirectional dependency/resource indexing; parameter/ownership capability registry; pinned scenario regressions; neutral provenance-bearing reference import/comparison. See docs/RESTORATION_TOOLS.md for commands and operational limits. These tools do not restore missing gameplay handlers.").AppendLine();
        text.AppendLine(CultureInfo.InvariantCulture, $"Indexed nodes: {index.Nodes.Count}; links: {index.Links.Count}; findings: {index.Findings.Count}; source fingerprints: {index.SourceSha256.Count}.");
        text.AppendLine("Use restoration-index.json for bidirectional dependencies and exact exported node payloads. Use capabilities.json for handler status, parameter limitations, ownership classification, source locations and regression evidence. Static references to tests are not complete execution coverage.");
        text.AppendLine().AppendLine("## Batch priorities").AppendLine();
        text.AppendLine("1. Confirm structural findings against source exports and resolve external graph links before changing gameplay data.");
        text.AppendLine("2. Use a recorded episode and replay-result.json to identify the first packet/state divergence. Matching a recording can reproduce a bug; it is not original-server correctness.");
        text.AppendLine("3. Resolve high-frequency blocked getters and missing event producers. Classify unsupported action ownership before replacing legacy pass-through.");
        text.AppendLine("4. Implement and test timers/callback continuations and durable recovery. Do not skip cutscenes, guides or quests.");
        text.AppendLine("5. Import original reference traces only with provenance and scope. Semantic comparison ignores only packet header sequence and ServerTime/Tms/ServerTs; entity IDs, transforms, quantities and ordering remain meaningful.");
        text.AppendLine().AppendLine("## Capability status").AppendLine();
        text.AppendLine("| Kind | Type | Status | Occurrences |").AppendLine("|---|---|---|---:|");
        foreach (var c in index.Capabilities) text.AppendLine(CultureInfo.InvariantCulture, $"| {c.Kind} | {c.Type} | {c.Status} | {c.Occurrences} |");
        Write(Path.Combine(output, "NEURAL_HANDOFF.md"), text.ToString());
        Console.WriteLine($"Index: {index.Nodes.Count} nodes, {index.Links.Count} links, {index.Findings.Count} findings. Output: {Path.GetFullPath(output)}");
        return 0;
    }
    private static int Explain(string[] args)
    {
        string kind = Require(args, 1); string target = Require(args, 2);
        string key = kind switch
        {
            "quest" or "mission" or "item" or "reward" or "formula" => kind + ":" + target,
            "entity" or "script" => kind + ":" + target + "/" + Require(args, 3),
            _ => throw new ArgumentException("explain quest|mission|item|reward|formula <id>, or entity|script <scene> <id>")
        };
        string? recordingPath = Option(args, "--recording");
        var explanation = DiagnosticExplanation.Explain(LoadIndex(), key, recordingPath == null ? null : DiagnosticBundle.Read(recordingPath));
        string? output = Option(args, "--output");
        if (output == null) Console.WriteLine(explanation.ToMarkdown());
        else
        {
            Write(Path.Combine(output, "EXPLANATION.md"), explanation.ToMarkdown());
            Write(Path.Combine(output, "explanation.json"), DiagnosticJson.Serialize(explanation));
            Console.WriteLine(Path.GetFullPath(output));
        }
        return 0;
    }
    private static ReferenceTrace ReadReference(string path)
    {
        var trace = JsonSerializer.Deserialize<ReferenceTrace>(File.ReadAllText(path), DiagnosticJson.Options) ?? throw new InvalidDataException("Empty reference.");
        trace.Validate(); return trace;
    }
    private static int Reference(string[] args)
    {
        string op = Require(args, 1); string source = Require(args, 2); string target = Require(args, 3);
        if (op == "import") Write(target, DiagnosticJson.Serialize(ReadReference(source)));
        else if (op == "from-recording") Write(target, DiagnosticJson.Serialize(ReferenceTrace.FromRecording(DiagnosticBundle.Read(source), Option(args, "--provenance") ?? "Locally recorded Alicia server episode")));
        else if (op == "compare")
        {
            var expected = ReadReference(source);
            var actual = target.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
                ? ReferenceTrace.FromRecording(DiagnosticBundle.Read(target), "Current Alicia recording") : ReadReference(target);
            bool semantic = args.Contains("--semantic", StringComparer.Ordinal);
            var issues = ReferenceTrace.Compare(expected, actual, semantic);
            string report = DiagnosticJson.Serialize(new { ExpectedProvenance = expected.Provenance, ExpectedScope = expected.Scope, ActualProvenance = actual.Provenance, Mode = semantic ? "semantic-limited" : "exact", Matches = issues.Count == 0, Issues = issues });
            string? output = Option(args, "--output");
            if (output != null) Write(output, report); else Console.WriteLine(report);
            return issues.Count == 0 ? 0 : 1;
        }
        else throw new ArgumentException("reference import|from-recording <source> <target>, or compare <reference.json> <actual.zip|json> [--semantic]");
        return 0;
    }
    private static int Resources(string[] args)
    {
        string op = Require(args, 1), path = Require(args, 2);
        if (op == "from-index")
        {
            Write(path, DiagnosticJson.Serialize(ResourceInventory.FromExportedIndex(LoadIndex(), Option(args, "--provenance") ?? "Local Alicia export inventory")));
            return 0;
        }
        if (op != "verify") throw new ArgumentException("resources from-index <output.json>, or verify <inventory.json> [--root directory] [--output result.json]");
        var inventory = JsonSerializer.Deserialize<ResourceInventory>(File.ReadAllText(path), DiagnosticJson.Options)!;
        var findings = inventory.Verify(Option(args, "--root") ?? InspectQueries.ResolveAssetsRoot());
        string report = DiagnosticJson.Serialize(new { inventory.Provenance, inventory.BuildId, DeclaredResources = inventory.Resources.Count, Findings = findings });
        string? output = Option(args, "--output");
        if (output == null) Console.WriteLine(report); else Write(output, report);
        return findings.Count == 0 ? 0 : 1;
    }
    private static async Task<int> ScenarioAsync(string[] args)
    {
        string op = Require(args, 1); string target = Require(args, 2);
        if (op == "create")
        {
            string output = Require(args, 3); var recording = DiagnosticBundle.Read(target);
            var scenario = DiagnosticScenario.FromRecording(target, recording, Option(args, "--label") ?? Path.GetFileNameWithoutExtension(output));
            scenario.RecordingFile = Path.GetRelativePath(Path.GetDirectoryName(Path.GetFullPath(output))!, Path.GetFullPath(target));
            Write(output, DiagnosticJson.Serialize(scenario)); Console.WriteLine(Path.GetFullPath(output)); return 0;
        }
        IEnumerable<string> paths = op == "run" ? [target] : op == "suite"
            ? Directory.EnumerateFiles(target, "*.scenario.json", SearchOption.AllDirectories).Order(StringComparer.Ordinal)
            : throw new ArgumentException("scenario create <bundle> <scenario.json>, run <scenario.json>, or suite <directory>");
        int count = 0, failed = 0;
        foreach (string path in paths)
        {
            count++; var scenario = JsonSerializer.Deserialize<DiagnosticScenario>(File.ReadAllText(path), DiagnosticJson.Options)!;
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            var failures = await scenario.RunAsync(path, timeout.Token);
            Console.WriteLine((failures.Count == 0 ? "PASS " : "FAIL ") + scenario.Label);
            foreach (string failure in failures) Console.WriteLine("  " + failure);
            if (failures.Count > 0) failed++;
        }
        if (count == 0) throw new InvalidDataException("No scenario files found; empty suites are not success.");
        return failed == 0 ? 0 : 1;
    }
}
