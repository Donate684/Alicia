using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Xunit;

namespace Alicia.Tests;

public sealed class StoryIntegrityAuditTests
{
    private static readonly Lazy<StoryIntegrityReport> RealAudit =
        new(() => StoryIntegrityAuditor.Build(LevelDataLoader.ResolveAssetsRoot()));

    [Fact]
    public void Build_TracesMainStoryChainAndGapFrontier_WithExplicitProvenance()
    {
        var report = RealAudit.Value;

        Assert.Equal("mission_mai_e0m1", report.StartMissionId);
        Assert.Equal(17, report.Summary.ReachableMissionsCount);
        Assert.Equal(3, report.Summary.GapMissionsCount);
        Assert.True(report.HasOriginalIndex);
        Assert.True(report.HasOriginalMissionExports);
        Assert.Contains(report.Missions, m => m.MissionId == "mission_mai_e2m5");
        Assert.Contains(report.Missions, m => m.MissionId == "mission_mai_e2m9");
        Assert.Equal(["mission_mai_e2m6", "mission_mai_e2m7", "mission_mai_e2m8"],
            report.GapMissions.Select(g => g.MissionId).Order(StringComparer.Ordinal).ToArray());

        var e1m1 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e1m1");
        Assert.Equal(StoryProvenanceTags.Catalog, e1m1.IncomingEdge?.Provenance);
        var e2m4 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e2m4");
        Assert.Equal(StoryProvenanceTags.RouteReconstruction, e2m4.OutgoingEdge?.Provenance);
        var e1m6 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e1m6");
        Assert.Contains(e1m6.ReconstructionMarkers, m => m.Contains(StoryProvenanceTags.EntryEvidence));
        var e2m9 = Assert.Single(report.Missions, m => m.MissionId == "mission_mai_e2m9");
        Assert.Equal(StoryProvenanceTags.MissingEdge, e2m9.OutgoingEdge?.Provenance);
    }

    [Fact]
    public void Build_FlagsKnownAutoSkipSoftlockOrderAndReconstructionFindings()
    {
        var report = RealAudit.Value;

        Assert.True(report.Summary.ReviewedRouteMissionsCount >= 3);
        Assert.True(report.Summary.OrderContradictionMissionsCount > 0);
        Assert.True(report.Summary.AutoSkipRiskQuestsCount > 0);
        Assert.True(report.Summary.AutoCloseOnReconcileQuestsCount > 0);
        Assert.True(report.Summary.SoftlockRiskQuestsCount > 0);

        Assert.True(report.Summary.AutoSkipRiskQuestsCount > 0);
        Assert.DoesNotContain(report.CriticalFindings, f =>
            f.MissionId == "mission_mai_e2m9" && f.QuestId == "mission_mai_e2m9_q#634bd2" &&
            f.Category == "AutoSkipRisk");
        Assert.DoesNotContain(report.CriticalFindings, f =>
            f.MissionId == "mission_mai_e1m9" && f.QuestId == "mission_mai_e1m9_q#6049a2" &&
            f.Category == "SoftlockRisk");
        Assert.Contains(report.Missions.SelectMany(m => m.ReconstructionMarkers),
            m => m.Contains("BarrierVisibilityProjection", StringComparison.Ordinal));
        Assert.Contains(report.Missions.SelectMany(m => m.ReconstructionMarkers),
            m => m.Contains("ConsoleDoorStateService", StringComparison.Ordinal));
        Assert.Contains(report.Missions.SelectMany(m => m.ReconstructionMarkers),
            m => m.Contains("QuestActorStartupService", StringComparison.Ordinal));
    }

    [Fact]
    public void ReportWriter_WritesValidMarkdownAndJsonArtifacts()
    {
        var report = RealAudit.Value;
        string tempDir = Path.Combine(Path.GetTempPath(), "alicia-story-audit-" + Guid.NewGuid().ToString("N"));
        try
        {
            var (mdPath, jsonPath) = StoryIntegrityReportWriter.Write(report, tempDir);
            Assert.True(File.Exists(mdPath));
            Assert.True(File.Exists(jsonPath));

            string md = File.ReadAllText(mdPath);
            Assert.Contains("Отчёт целостности основной сюжетной линии", md);
            Assert.Contains("mission_mai_e0m1", md);
            Assert.Contains("mission_mai_e2m5", md);
            Assert.Contains("mission_mai_e2m9_q#634bd2", md);

            using var json = JsonDocument.Parse(File.ReadAllText(jsonPath));
            Assert.Equal("mission_mai_e0m1", json.RootElement.GetProperty("StartMissionId").GetString());
            Assert.Equal(17, json.RootElement.GetProperty("Missions").GetArrayLength());
            Assert.Equal(3, json.RootElement.GetProperty("GapMissions").GetArrayLength());
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }
}
