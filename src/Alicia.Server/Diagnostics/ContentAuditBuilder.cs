using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

public sealed class ContentAuditBuilder
{
    public static ContentAuditReport Build(string assetsRoot) => BuildWithContext(assetsRoot).Report;

    internal static (ContentAuditReport Report, TableAssetsLoader Tables, LevelDataLoader Levels, ContentSupplementalTables Extra)
        BuildWithContext(string assetsRoot)
    {
        string fullRoot = Path.GetFullPath(assetsRoot);
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(fullRoot);

        var levels = new LevelDataLoader();
        levels.LoadFromAssets(fullRoot);

        var extra = ContentSupplementalTables.Load(fullRoot);
        var scriptFacts = ContentScriptExtractor.ExtractAll(levels);

        var (episodes, missions) = ContentMissionAuditor.Analyze(tables, extra, scriptFacts);
        var (scenes, dungeons, scripts, orphanedHidden) =
            ContentWorldAndScriptAuditor.Analyze(tables, levels, extra, missions, scriptFacts);
        var dialogs = ContentDialogAndTableAuditor.AnalyzeDialogs(fullRoot, tables, extra, missions, scripts);
        var allTableEntries = ContentDialogAndTableAuditor.AnalyzeTables(tables, levels, extra, missions, scripts);
        var unreferenced = allTableEntries.Where(t => t.Reachability == ContentReachability.OrphanedOrCut).ToList();

        var tableCats = allTableEntries
            .GroupBy(t => t.Category, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => Count(g.Select(x => x.Reachability)), StringComparer.Ordinal);

        var summary = new ContentAuditSummary(
            Count(episodes.Select(e => e.Reachability)),
            Count(missions.Select(m => m.Reachability)),
            Count(scenes.Select(s => s.Reachability)),
            Count(dungeons.Select(d => d.Reachability)),
            Count(scripts.Select(s => s.Reachability)),
            orphanedHidden.Count,
            Count(dialogs.Select(d => d.Reachability)),
            tableCats);

        var report = new ContentAuditReport
        {
            AssetsRoot = fullRoot,
            HasExtractedLua = extra.HasExtractedLua,
            HasExtractedGameData = extra.HasExtractedGameData,
            Summary = summary,
            Episodes = episodes,
            Missions = missions,
            Scenes = scenes,
            Dungeons = dungeons,
            Scripts = scripts,
            OrphanedHiddenEntities = orphanedHidden,
            Dialogs = dialogs,
            UnreferencedTableEntries = unreferenced,
            AllTableEntries = allTableEntries
        };

        return (report, tables, levels, extra);
    }

    private static CategoryCounts Count(IEnumerable<string> statuses)
    {
        int total = 0, main = 0, side = 0, orphaned = 0;
        foreach (string s in statuses)
        {
            total++;
            if (s == ContentReachability.MainStoryChain) main++;
            else if (s == ContentReachability.LinkedSideOrBranch) side++;
            else orphaned++;
        }
        return new(total, main, side, orphaned);
    }
}
