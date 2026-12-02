using System.Globalization;
using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Xunit;

namespace Alicia.Tests;

public sealed class ContentAuditTests
{
    private static readonly Lazy<ContentAuditReport> RealReport = new(() => ContentAuditBuilder.Build(ResolveAssetsRoot()));

    private static string ResolveAssetsRoot() => LevelDataLoader.ResolveAssetsRoot();

    [Fact]
    public void Build_CoversAllRealAssets_WithoutExceptions()
    {
        var report = RealReport.Value;

        Assert.Equal(28, report.Summary.Episodes.Total);
        Assert.Equal(164, report.Summary.Missions.Total);
        Assert.True(report.Summary.Scenes.Total >= 32);
        Assert.Equal(31, report.Summary.Dungeons.Total);
        Assert.True(report.Summary.Scripts.Total >= 250);
        Assert.True(report.Summary.Dialogs.Total >= 370);
        Assert.NotEmpty(report.Summary.TableCategories);
        Assert.NotEmpty(report.OrphanedHiddenEntities);
        Assert.NotEmpty(report.UnreferencedTableEntries);
    }

    [Fact]
    public void Classification_DistinguishesMainBranchAndOrphanedContent()
    {
        var report = RealReport.Value;

        var e0m1 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e0m1");
        var e1m2 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e1m2");
        Assert.Equal(ContentReachability.MainStoryChain, e0m1.Reachability);
        Assert.Equal(ContentReachability.MainStoryChain, e1m2.Reachability);
        Assert.Contains(e1m2.TriggeredBy, l => l.SourceTag == ProvenanceTags.Catalog && l.TargetId == "mission_mai_e1m1");

        var ep0 = Assert.Single(report.Episodes, e => e.EpisodeId == "episode_0");
        var ep1 = Assert.Single(report.Episodes, e => e.EpisodeId == "episode_1");
        var ep2 = Assert.Single(report.Episodes, e => e.EpisodeId == "episode_2");
        Assert.Equal(ContentReachability.OrphanedOrCut, ep0.Reachability);
        Assert.Equal(ContentReachability.OrphanedOrCut, ep1.Reachability);
        Assert.Equal(ContentReachability.OrphanedOrCut, ep2.Reachability);

        var july = Assert.Single(report.Missions, m => m.MissionId == "mission_e1m10_July");
        Assert.Equal(ContentReachability.OrphanedOrCut, july.Reachability);
        Assert.Contains(ProvenanceTags.Orphaned, july.StatusNote, StringComparison.Ordinal);

        var dlgAudioTest = Assert.Single(report.Dialogs, d => d.DialogId == "dlg_audio_test");
        var dlgBlackTest = Assert.Single(report.Dialogs, d => d.DialogId == "dlg_blackscreen_test");
        Assert.Equal(ContentReachability.OrphanedOrCut, dlgAudioTest.Reachability);
        Assert.Equal(ContentReachability.OrphanedOrCut, dlgBlackTest.Reachability);
        Assert.Contains(ProvenanceTags.Orphaned, dlgAudioTest.StatusNote, StringComparison.Ordinal);

        var blc1 = Assert.Single(report.Missions, m => m.MissionId == "mission_blc_e1m1");
        Assert.Equal(ContentReachability.LinkedSideOrBranch, blc1.Reachability);
        Assert.Contains(blc1.TriggeredBy, l => l.SourceTag == ProvenanceTags.Table && l.Relation == "Bloc.blocMissionTable");
        Assert.Contains(blc1.TriggersOrContains, l => l.TargetKind == "dialog" && l.TargetId == "dlg_blc_e1m1q1");

        var fac1 = Assert.Single(report.Missions, m => m.MissionId == "mission_fac_e2m1");
        Assert.NotEmpty(fac1.Quests);
        Assert.Contains(fac1.TriggersOrContains, l => l.TargetKind == "scene" && l.TargetId == "map01_lv001");

        var sidE2m5 = Assert.Single(report.Missions, m => m.MissionId == "mission_sid_e2m5");
        Assert.DoesNotContain(sidE2m5.TriggeredBy, l => l.TargetKind == "mission" && l.TargetId == "mission_sid_e2m5");
        Assert.Equal(sidE2m5.TriggeredBy.Count,
            sidE2m5.TriggeredBy.Select(l => (l.SourceTag, l.Relation, l.TargetKind, l.TargetId)).Distinct().Count());

        var e2m6 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e2m6");
        Assert.Contains("episode_mai_2", e2m6.StatusNote, StringComparison.Ordinal);
    }

    [Fact]
    public void Discover_TracesMissionScriptDialogAndDungeonChains()
    {
        string assetsRoot = ResolveAssetsRoot();
        var report = RealReport.Value;

        var blcMatches = ContentDiscoverer.Discover(assetsRoot, "mission_blc_e1m1", depth: 2);
        var blc = Assert.Single(blcMatches, m => m.Kind == "Mission" && m.Id == "mission_blc_e1m1");
        Assert.Equal(ContentReachability.LinkedSideOrBranch, blc.Reachability);
        Assert.Contains(blc.TriggeredBy, n => n.ProvenanceTag == ProvenanceTags.Table);
        Assert.Contains(blc.Triggers, n => n.NodeKind == "dialog" && n.NodeId == "dlg_blc_e1m1q1");

        var shapeScript = report.Scripts.First(s => s.StartShapes.Count > 0);
        string scriptKey = $"{shapeScript.SceneId}/{shapeScript.ScriptId}";
        var scriptMatches = ContentDiscoverer.Discover(report, scriptKey, depth: 2);
        var scriptMatch = Assert.Single(scriptMatches, m => m.Kind == "LevelScript" && m.Id == scriptKey);
        Assert.NotNull(scriptMatch.Coordinates);
        Assert.Contains("StartShape(", scriptMatch.Coordinates, StringComparison.Ordinal);
        Assert.NotNull(scriptMatch.ServerSupport);

        var dlgMatches = ContentDiscoverer.Discover(report, "dlg_crestfallen1", depth: 2);
        var dlg = Assert.Single(dlgMatches, m => m.Kind == "Dialog" && m.Id == "dlg_crestfallen1");
        Assert.Contains(dlg.Triggers, n => n.NodeKind == "npc" && n.NodeId == "npc_2002_crestfallen_g01_i001");

        var dg12Matches = ContentDiscoverer.Discover(assetsRoot, "map01_dg012", depth: 2);
        var dg12 = Assert.Single(dg12Matches, m => m.Kind == "Scene" && m.Id == "map01_dg012");
        Assert.Equal(ContentReachability.OrphanedOrCut, dg12.Reachability);
        var dg12Ent22 = Assert.Single(dg12Matches, m => m.Id == "map01_dg012/22");
        Assert.Contains(dg12Ent22.TriggeredBy, n => n.ProvenanceTag == ProvenanceTags.LevelData && n.Relation == "ShowEntity" && n.NodeId == "map01_dg012/1");

        var challengeMatches = ContentDiscoverer.Discover(report, "dung01_challenge01", depth: 2);
        var ch1 = Assert.Single(challengeMatches, m => m.Kind == "Dungeon" && m.Id == "dung01_challenge01");
        Assert.Contains(ch1.TriggeredBy, n => n.ProvenanceTag == ProvenanceTags.Table && n.NodeId == "mission_mai_e2m8");
    }

    [Fact]
    public void ReportWriter_GeneratesMarkdownAndJson_AndHandlesMissingExtractedDirectory()
    {
        string realAssets = ResolveAssetsRoot();
        string tempRoot = Path.Combine(Path.GetTempPath(), "alicia-content-audit-" + Guid.NewGuid().ToString("N"));
        string fakeRepo = Path.Combine(tempRoot, "IsolatedRepo");
        string isolatedAssets = Path.Combine(fakeRepo, "Alicia", "assets");
        string outputDir = Path.Combine(tempRoot, "out");

        try
        {
            CopyDirectory(Path.Combine(realAssets, "tables"), Path.Combine(isolatedAssets, "tables"));
            CopyDirectory(Path.Combine(realAssets, "config"), Path.Combine(isolatedAssets, "config"));

            var report = ContentAuditBuilder.Build(isolatedAssets);
            Assert.False(report.HasExtractedLua);
            Assert.False(report.HasExtractedGameData);
            Assert.Equal(164, report.Summary.Missions.Total);

            var (mdPath, jsonPath, filtered) = ContentAuditReportWriter.Write(report, outputDir, kind: "missions", filter: "mission_e1m10_July");
            Assert.True(File.Exists(mdPath));
            Assert.True(File.Exists(jsonPath));
            Assert.Contains("mission_e1m10_July", File.ReadAllText(mdPath), StringComparison.Ordinal);

            using var parsed = JsonDocument.Parse(File.ReadAllText(jsonPath));
            Assert.Equal(1, parsed.RootElement.GetProperty("Version").GetInt32());
            Assert.Single(filtered.Missions);
            Assert.Equal("mission_e1m10_July", filtered.Missions[0].MissionId);
            Assert.Empty(filtered.Scenes);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        foreach (string file in Directory.EnumerateFiles(sourceDir))
            File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), overwrite: true);
        foreach (string dir in Directory.EnumerateDirectories(sourceDir))
            CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
    }
}
