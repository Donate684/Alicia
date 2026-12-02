using System.Globalization;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;

namespace Alicia.Inspect;

internal static class StoryAuditAndVerifyCommand
{
    public static int RunAudit(string[] args)
    {
        if (args.Length < 2)
            throw new ArgumentException("Usage: story-audit <output_directory> [--from <missionId>]");

        string outputDir = args[1];
        string fromMission = MissionManager.PrologueMissionId;

        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--from" && i + 1 < args.Length)
                fromMission = args[++i];
            else
                throw new ArgumentException($"Unknown or incomplete option '{args[i]}'. Usage: story-audit <output_directory> [--from <missionId>]");
        }

        string assetsRoot = InspectQueries.ResolveAssetsRoot();
        var report = StoryIntegrityAuditor.Build(assetsRoot, fromMission);
        var (mdPath, jsonPath) = StoryIntegrityReportWriter.Write(report, outputDir);
        var s = report.Summary;

        Console.WriteLine($"Story integrity audit complete (from={report.StartMissionId}):");
        Console.WriteLine($"  Missions: {s.ReachableMissionsCount} reachable, {s.GapMissionsCount} gap/unlinked");
        Console.WriteLine($"  Quests:   {s.TotalQuestsAnalyzed} analyzed (reconstructed={s.ReconstructedStepsCount})");
        Console.WriteLine($"  Routes:   {s.ReviewedRouteMissionsCount} MissionRouteDefinition, {s.OrderContradictionMissionsCount} order contradictions");
        Console.WriteLine($"  Risks:    AutoSkipRisk={s.AutoSkipRiskQuestsCount} (auto-close={s.AutoCloseOnReconcileQuestsCount}), SoftlockRisk={s.SoftlockRiskQuestsCount}, Findings={s.CriticalFindingsCount}");
        Console.WriteLine($"  Markdown: {mdPath}");
        Console.WriteLine($"  JSON:     {jsonPath}");
        return 0;
    }

    public static int RunVerify(string[] args)
    {
        string fromMission = MissionManager.PrologueMissionId;
        string? jsonOut = null;
        bool strict = false;

        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == "--from" && i + 1 < args.Length)
                fromMission = args[++i];
            else if (args[i] == "--json" && i + 1 < args.Length)
                jsonOut = args[++i];
            else if (args[i] == "--strict")
                strict = true;
            else
                throw new ArgumentException($"Unknown or incomplete option '{args[i]}'. Usage: story-verify [--from <missionId>] [--json <path>] [--strict]");
        }

        string assetsRoot = InspectQueries.ResolveAssetsRoot();
        var report = StoryWalkthroughVerifier.Run(assetsRoot, fromMission);

        Console.WriteLine($"Story walkthrough verification (from={report.StartMissionId}, furthest={report.FurthestVerifiedMissionId}/{report.FurthestVerifiedQuestId}):");

        foreach (var step in report.Steps)
        {
            bool ok = step.NoPrematureSkipPassed && step.SingleStepProgressionPassed && step.SaveReconnectPassed && step.HiddenLeakFreePassed;
            string tag = !ok ? "FAIL" : step.Status == StoryVerificationStatus.AutoSkipRisk ? "RISK" : "PASS";
            string extra = step.FailureReason ?? step.Note ?? "";
            if (!string.IsNullOrEmpty(extra)) extra = " — " + extra;
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  [{tag}] #{step.StepIndex + 1,3} {step.MissionId} / {step.QuestId} ({step.SceneId}) [{step.Status}]{extra}"));
        }

        if (report.Gaps.Count > 0)
        {
            Console.WriteLine("Unrestored / blocked frontier:");
            foreach (var gap in report.Gaps)
                Console.WriteLine($"  [{gap.Status}] {gap.MissionId} / {gap.QuestId ?? "*"} — {gap.Reason}");
        }

        var c = report.Coverage;
        Console.WriteLine($"Coverage (missions): total={c.TotalMissionsAnalyzed}, Verified={c.VerifiedMissions}, AutoSkipRisk={c.AutoSkipRiskMissions}, Blocked={c.BlockedMissions}, Untested={c.UntestedMissions}");
        Console.WriteLine($"Coverage (quests):   total={c.TotalQuestsAnalyzed}, Verified={c.VerifiedQuests}, AutoSkipRisk={c.AutoSkipRiskQuests}, Blocked={c.BlockedQuests}, Untested={c.UntestedQuests}");
        Console.WriteLine($"Result: PassedWithoutFailures={report.PassedWithoutFailures}, StrictPassed={report.StrictPassed}");

        if (!string.IsNullOrEmpty(jsonOut))
        {
            string full = Path.GetFullPath(jsonOut);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            string tmp = full + ".tmp";
            File.WriteAllText(tmp, DiagnosticJson.Serialize(report));
            File.Move(tmp, full, overwrite: true);
            Console.WriteLine($"JSON: {full}");
        }

        return (strict ? report.StrictPassed : report.PassedWithoutFailures) ? 0 : 1;
    }
}
