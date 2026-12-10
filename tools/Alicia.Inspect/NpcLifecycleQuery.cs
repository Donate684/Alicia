using System.Globalization;
using System.Text;
using Alicia.Server.Diagnostics;

namespace Alicia.Inspect;

internal static partial class NpcLifecycleQuery
{
    public static int Run(string[] args)
    {
        string scene = args[1];
        string output = Option(args, "--output") ?? Path.Combine("docs", "audits", "npc-lifecycle");
        string? near = Option(args, "--near");
        if (near != null)
            return PrintNearby(scene, near, Option(args, "--radius") ?? "40");

        var report = NpcLifecycleAnalyzer.Analyze(InspectQueries.ResolveAssetsRoot(), scene);

        Directory.CreateDirectory(output);
        string jsonPath = Path.Combine(output, "npc-lifecycle.json");
        string mdPath = Path.Combine(output, "NPC_LIFECYCLE.md");

        File.WriteAllText(jsonPath, DiagnosticJson.Serialize(report));
        File.WriteAllText(mdPath, BuildMarkdown(report));

        PrintConsoleSummary(report, output);
        return 0;
    }

    private static string? Option(string[] args, string key)
    {
        int i = Array.IndexOf(args, key);
        return i < 0 ? null : i + 1 < args.Length ? args[i + 1] : throw new ArgumentException("Missing " + key + " value.");
    }

    private static int PrintNearby(string scene, string point, string range)
    {
        var coordinates = point.Split(',');
        if (scene == "all" || coordinates.Length != 3 ||
            !TryReadNumber(coordinates[0], out float x) || !TryReadNumber(coordinates[1], out float y) ||
            !TryReadNumber(coordinates[2], out float z) || !TryReadNumber(range, out float radius) || radius <= 0)
        {
            Console.Error.WriteLine("Expected a scene and --near x,y,z [--radius meters] with finite coordinates and a positive radius.");
            return 2;
        }

        var report = NpcLifecycleAnalyzer.Analyze(InspectQueries.ResolveAssetsRoot(), scene);
        if (report.SceneSummaries.Count == 0)
        {
            Console.Error.WriteLine($"Unknown scene: {scene}");
            return 2;
        }

        var nearby = report.Npcs.Select(n => (Npc: n, Distance: Math.Sqrt(
                Math.Pow(n.X - (double)x, 2) + Math.Pow(n.Y - (double)y, 2) + Math.Pow(n.Z - (double)z, 2))))
            .Where(row => row.Distance <= radius).OrderBy(row => row.Distance).ToList();
        Console.WriteLine(FormattableString.Invariant($"{scene} at ({x}, {y}, {z}), radius {radius} m, {nearby.Count} original placements."));
        foreach (var (npc, distance) in nearby)
        {
            Console.WriteLine(FormattableString.Invariant(
                $"{distance,6:F1} m  {npc.LevelLogicId,-7} {npc.EntityDataIdKey}  {npc.Classification}"));
            Console.WriteLine($"         {npc.SourceFile} | {npc.ClassificationReason}");
            if (npc.DialogSelector.Length > 0 || npc.EnvTalkIds.Count > 0)
                Console.WriteLine($"         selector={npc.DialogSelector} | envTalk={string.Join(", ", npc.EnvTalkIds)}");
        }
        return 0;
    }

    private static bool TryReadNumber(string value, out float number) =>
        float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && float.IsFinite(number);

    private static void PrintConsoleSummary(NpcLifecycleReport report, string output)
    {
        Console.WriteLine($"NPC lifecycle audit: scope={report.Scope}, total={report.TotalNpcs}, defaultHide={report.DefaultHideNpcs}, extractedLua={report.HasExtractedLua}");
        Console.WriteLine("By category:");
        foreach (string cat in NpcLifecycleCategory.Ordered)
            Console.WriteLine($"  {cat,-32} {report.CategoryCounts.GetValueOrDefault(cat)}");

        Console.WriteLine("By scene:");
        foreach (var sc in report.SceneSummaries.Where(s => s.TotalNpcs > 0))
        {
            string cats = string.Join(", ", NpcLifecycleCategory.Ordered
                .Where(c => sc.CategoryCounts.GetValueOrDefault(c) > 0)
                .Select(c => $"{c}={sc.CategoryCounts[c]}"));
            Console.WriteLine($"  {sc.SceneId,-20} total={sc.TotalNpcs,3} defaultHide={sc.DefaultHideNpcs,3} | {cats}");
        }
        Console.WriteLine($"Output: {Path.GetFullPath(output)}");
    }

    private static string BuildMarkdown(NpcLifecycleReport report)
    {
        var md = new StringBuilder();
        md.AppendLine("# NPC Lifecycle Audit").AppendLine();
        md.AppendLine(CultureInfo.InvariantCulture,
            $"Scope: `{report.Scope}` | Total NPCs: **{report.TotalNpcs}** | `defaultHide=true`: **{report.DefaultHideNpcs}** | `extracted/luascripts`: **{report.HasExtractedLua}** | Unresolved dynamic script actions: **{report.UnresolvedDynamicScriptActions.Count}**");
        md.AppendLine();

        md.AppendLine("## Summary by Category").AppendLine();
        md.AppendLine("| Category | Count | Share of Total |")
            .AppendLine("|---|---|---|");
        foreach (string cat in NpcLifecycleCategory.Ordered)
        {
            int count = report.CategoryCounts.GetValueOrDefault(cat);
            double pct = report.TotalNpcs > 0 ? count * 100.0 / report.TotalNpcs : 0.0;
            md.AppendLine(CultureInfo.InvariantCulture, $"| `{cat}` | {count} | {pct:F1}% |");
        }

        md.AppendLine().AppendLine("## Summary by Scene").AppendLine();
        md.AppendLine("| Scene | Total | defaultHide | DefaultVisible | ScriptControlled | QuestTrackingOrPublicDialog | ReconstructedActive | ReconstructedSkipped | UnownedNoSignal |")
            .AppendLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var sc in report.SceneSummaries.Where(s => s.TotalNpcs > 0))
        {
            md.AppendLine(CultureInfo.InvariantCulture,
                $"| `{sc.SceneId}` | {sc.TotalNpcs} | {sc.DefaultHideNpcs} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.DefaultVisible)} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.ScriptControlled)} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.QuestTrackingOrPublicDialog)} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.ReconstructedPopulationActive)} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.ReconstructedAmbiguousOrSkipped)} | " +
                $"{sc.CategoryCounts.GetValueOrDefault(NpcLifecycleCategory.UnownedNoSignal)} |");
        }

        var investigationTargets = report.Npcs
            .Where(n => n.Classification is NpcLifecycleCategory.UnownedNoSignal or NpcLifecycleCategory.ReconstructedAmbiguousOrSkipped)
            .ToList();
        md.AppendLine().AppendLine(CultureInfo.InvariantCulture, $"## Unowned / Skipped DefaultHide NPCs ({investigationTargets.Count})").AppendLine();
        md.AppendLine("| Scene / ID | Name | Template | SourceFile | Classification | Clues / Skip Reason |")
            .AppendLine("|---|---|---|---|---|---|");
        foreach (var n in investigationTargets)
        {
            string name = string.IsNullOrEmpty(n.DisplayName) ? "-" : n.DisplayName;
            string detail = n.Classification == NpcLifecycleCategory.ReconstructedAmbiguousOrSkipped
                ? string.Join("; ", n.ReconstructedSkipReasons.Concat(n.IndirectClues))
                : string.Join("; ", n.IndirectClues);
            md.AppendLine(CultureInfo.InvariantCulture,
                $"| `{n.SceneId}/{n.LevelLogicId}` | {Escape(name)} | `{n.EntityDataIdKey}` | `{n.SourceFile}` | `{n.Classification}` | {Escape(detail)} |");
        }

        md.AppendLine().AppendLine("## Full NPC Dossiers").AppendLine();
        foreach (var n in report.Npcs)
        {
            string name = string.IsNullOrEmpty(n.DisplayName) ? n.EntityDataIdKey : $"{n.DisplayName} (`{n.EntityDataIdKey}`)";
            md.AppendLine(CultureInfo.InvariantCulture, $"### {n.SceneId}/{n.LevelLogicId} — {name}").AppendLine();
            md.AppendLine(CultureInfo.InvariantCulture,
                $"- **Classification:** `{n.Classification}` ({Escape(n.ClassificationReason)})");
            md.AppendLine(CultureInfo.InvariantCulture,
                $"- **Placement:** pos=({n.X:F2}, {n.Y:F2}, {n.Z:F2}), `defaultHide={n.DefaultHide}`, `belongLevelScriptId={n.BelongLevelScriptId}`, `sourceFile={n.SourceFile}`");
            if (!string.IsNullOrEmpty(n.DialogSelector) || n.EnvTalkIds.Count > 0)
                md.AppendLine(CultureInfo.InvariantCulture, $"- **NpcTable:** `dialogSelector={n.DialogSelector}`, `envTalkIds=[{string.Join(", ", n.EnvTalkIds)}]`");
            foreach (var sb in n.ScriptBindings)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **Script:** `{sb.ScriptId}` ({sb.SourceFile}) {sb.Relation}/{sb.ActionType}#{sb.NodeId} ({sb.TargetResolution}); headers=[{string.Join(", ", sb.Headers)}]; missions=[{string.Join(", ", sb.BoundMissions)}]; quests=[{string.Join(", ", sb.BoundQuests)}]");
            foreach (var db in n.DialogBindings)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **Dialog:** `{db.DialogId}` role=`{db.Role}` dialog_scene_actors={db.InDialogSceneActors}; missions=[{string.Join(", ", db.Missions)}]; quests=[{string.Join(", ", db.Quests)}]; callers=[{string.Join(", ", db.ScriptCallers)}]");
            foreach (var cb in n.CatalogBindings)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **Catalog:** `{cb.Kind}` mission=`{cb.MissionId}` quest=`{cb.QuestId}` ({cb.Detail})");
            foreach (var rd in n.ReconstructedDemands)
                md.AppendLine(CultureInfo.InvariantCulture, $"- **ReconstructedActive:** {rd}");
            foreach (var rs in n.ReconstructedSkipReasons)
                md.AppendLine(CultureInfo.InvariantCulture, $"- **ReconstructedSkipped:** {rs}");
            foreach (var ma in n.NearestMissionAreas)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **MissionArea:** `{ma.MissionAreaUid}` (`{ma.EntityDataIdKey}`#{ma.EntityId}) dist={ma.DistanceMeters:F2}m inside={ma.InsideArea}; missions=[{string.Join(", ", ma.Missions)}]; quests=[{string.Join(", ", ma.Quests)}]");
            foreach (var sh in n.NearbyScriptShapes)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **NearbyShape (<=30m):** script `{sh.ScriptId}` {sh.ShapeKind} dist={sh.DistanceMeters:F2}m inside={sh.InsideShape}; missions=[{string.Join(", ", sh.BoundMissions)}]");
            foreach (var dup in n.DuplicateSiblings)
                md.AppendLine(CultureInfo.InvariantCulture,
                    $"- **DuplicateSibling:** `{dup.LevelLogicId}` (`{dup.EntityDataIdKey}`, name=`{dup.DisplayName}`, defaultHide={dup.DefaultHide}, script={dup.BelongLevelScriptId}, file=`{dup.SourceFile}`, reason={dup.MatchReason})");
            if (n.LuaMentions.Count > 0)
                md.AppendLine(CultureInfo.InvariantCulture, $"- **[lua]:** {string.Join("; ", n.LuaMentions)}");
            md.AppendLine();
        }

        if (report.UnresolvedDynamicScriptActions.Count > 0 || report.Issues.Count > 0)
        {
            md.AppendLine("## Unresolved Dynamic Actions & Issues").AppendLine();
            foreach (string u in report.UnresolvedDynamicScriptActions) md.AppendLine("- " + u);
            foreach (string i in report.Issues) md.AppendLine("- " + i);
        }

        return md.ToString();
    }

    private static string Escape(string s) => s.Replace("|", "\\|", StringComparison.Ordinal).Replace("\r", "", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
}
