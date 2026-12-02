using Alicia.Server.Diagnostics;

namespace Alicia.Inspect;

internal static class ContentAuditCommand
{
    public static int RunAudit(string[] args)
    {
        string outputDir = args[1];
        string kind = "all";
        string? filter = null;

        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--kind" && i + 1 < args.Length)
            {
                kind = args[++i];
            }
            else if (args[i] == "--filter" && i + 1 < args.Length)
            {
                filter = args[++i];
            }
            else
            {
                throw new ArgumentException($"Unknown or incomplete option '{args[i]}'. Usage: content-audit <output_directory> [--kind all|missions|scenes|scripts|dialogs|tables] [--filter <substring>]");
            }
        }

        string assetsRoot = InspectQueries.ResolveAssetsRoot();
        var report = ContentAuditBuilder.Build(assetsRoot);
        var (mdPath, jsonPath, _) = ContentAuditReportWriter.Write(report, outputDir, kind, filter);

        var s = report.Summary;
        Console.WriteLine($"Content audit complete (extracted/luascripts={report.HasExtractedLua}, extracted/gamedata={report.HasExtractedGameData}):");
        Console.WriteLine($"  Episodes: {s.Episodes.Total} (main={s.Episodes.MainStoryChain}, branch={s.Episodes.LinkedSideOrBranch}, orphaned={s.Episodes.OrphanedOrCut})");
        Console.WriteLine($"  Missions: {s.Missions.Total} (main={s.Missions.MainStoryChain}, branch={s.Missions.LinkedSideOrBranch}, orphaned={s.Missions.OrphanedOrCut})");
        Console.WriteLine($"  Scenes:   {s.Scenes.Total} (main={s.Scenes.MainStoryChain}, branch={s.Scenes.LinkedSideOrBranch}, orphaned={s.Scenes.OrphanedOrCut})");
        Console.WriteLine($"  Dungeons: {s.Dungeons.Total} (branch={s.Dungeons.LinkedSideOrBranch}, orphaned={s.Dungeons.OrphanedOrCut})");
        Console.WriteLine($"  Scripts:  {s.Scripts.Total} (main={s.Scripts.MainStoryChain}, branch={s.Scripts.LinkedSideOrBranch}, orphaned={s.Scripts.OrphanedOrCut})");
        Console.WriteLine($"  Dialogs:  {s.Dialogs.Total} (main={s.Dialogs.MainStoryChain}, branch={s.Dialogs.LinkedSideOrBranch}, orphaned={s.Dialogs.OrphanedOrCut})");
        Console.WriteLine($"  DefaultHide without Show/Reset/Dialog/Mission: {s.OrphanedDefaultHideEntities}");
        Console.WriteLine($"  Unreferenced table entries: {report.UnreferencedTableEntries.Count}");
        Console.WriteLine($"  Markdown: {mdPath}");
        Console.WriteLine($"  JSON:     {jsonPath}");
        return 0;
    }

    public static int RunDiscover(string[] args)
    {
        string query = args[1];
        int depth = 2;

        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--depth" && i + 1 < args.Length && int.TryParse(args[i + 1], out int parsed))
            {
                depth = Math.Clamp(parsed, 1, 4);
                i++;
            }
            else
            {
                throw new ArgumentException($"Unknown or incomplete option '{args[i]}'. Usage: discover <query> [--depth <1..4>]");
            }
        }

        string assetsRoot = InspectQueries.ResolveAssetsRoot();
        var matches = ContentDiscoverer.Discover(assetsRoot, query, depth);
        Console.WriteLine(ContentDiscoverer.FormatConsoleReport(query, matches));
        return matches.Count > 0 ? 0 : 1;
    }
}
