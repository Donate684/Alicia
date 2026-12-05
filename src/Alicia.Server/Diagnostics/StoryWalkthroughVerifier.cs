using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public static class StoryWalkthroughVerifier
{
    public static StoryVerificationReport Run(
        string assetsRoot,
        string startMissionId = MissionManager.PrologueMissionId,
        StoryWalkthroughPlan? customPlan = null)
    {
        string fullRoot = Path.GetFullPath(assetsRoot);
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(fullRoot);
        var levels = new LevelDataLoader();
        levels.LoadFromAssets(fullRoot);

        var plan = customPlan ?? StoryWalkthroughPlanBuilder.Build(tables, startMissionId);
        var interest = new SceneInterestManager();
        InitializeStartState(interest, tables, plan.StartMissionId);

        var results = new List<StoryStepExecutionResult>();
        var failures = new List<string>();
        var warnings = new List<string>();

        for (int i = 0; i < plan.Steps.Count; i++)
        {
            var step = plan.Steps[i];
            var nextStep = i + 1 < plan.Steps.Count ? plan.Steps[i + 1] : null;
            var res = ExecuteStep(i, step, nextStep, interest, tables, levels);
            results.Add(res);

            if (!res.NoPrematureSkipPassed || !res.SingleStepProgressionPassed || !res.SaveReconnectPassed || !res.HiddenLeakFreePassed)
                failures.Add($"Step #{i + 1} {step.MissionId}/{step.QuestId}: {res.FailureReason}");
            if (step.Status == StoryVerificationStatus.AutoSkipRisk)
                warnings.Add($"AutoSkipRisk {step.MissionId}/{step.QuestId}: {step.Note}");
        }

        foreach (var gap in plan.GapEntries)
            warnings.Add($"{gap.Status} {gap.MissionId}/{gap.QuestId ?? "*"}: {gap.Reason}");

        var (missionCov, summary) = BuildCoverage(tables.Missions, plan, results);
        bool passed = failures.Count == 0;
        bool strictPassed = passed && summary.AutoSkipRiskQuests == 0 && summary.BlockedQuests == 0 && summary.BlockedMissions == 0;

        return new StoryVerificationReport
        {
            StartMissionId = plan.StartMissionId,
            FurthestVerifiedMissionId = plan.FurthestVerifiedMissionId,
            FurthestVerifiedQuestId = plan.FurthestVerifiedQuestId,
            PassedWithoutFailures = passed,
            StrictPassed = strictPassed,
            Coverage = summary,
            MissionCoverage = missionCov,
            Steps = results,
            Gaps = plan.GapEntries,
            Failures = failures,
            Warnings = warnings
        };
    }

    private static void InitializeStartState(SceneInterestManager interest, TableAssetsLoader tables, string startMissionId)
    {
        interest.ResetToPrologue(tables);
        interest.BindMissionCatalog(tables.Missions);
        if (string.Equals(startMissionId, MissionManager.PrologueMissionId, StringComparison.OrdinalIgnoreCase))
            return;

        var mission = tables.Missions.Get(startMissionId);
        var first = mission?.ProgressionQuests.FirstOrDefault(q => !q.Hidden) ?? mission?.ProgressionQuests.FirstOrDefault();
        if (mission != null && first != null)
        {
            string scene = mission.SceneId ?? "map01_lv001";
            ulong sid = tables.GetSceneId(scene);
            interest.TransitionToScene(scene, sid != 0 ? sid : 21, new(), new());
            interest.Missions.LoadFromSave(new MissionsSaveState
            {
                TrackMissionId = mission.MissionId,
                Missions = [new SavedMission { MissionId = mission.MissionId, MissionState = 2 }],
                Quests = [new SavedQuest { QuestId = first.QuestId, QuestState = 2 }]
            }, tables.Missions);
        }
    }

    private static StoryStepExecutionResult ExecuteStep(
        int idx, StoryWalkthroughStep step, StoryWalkthroughStep? nextStep,
        SceneInterestManager interest, TableAssetsLoader tables, LevelDataLoader levels)
    {
        var catalog = tables.Missions;
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var failReasons = new List<string>();
        var warnings = new List<string>();

        if (!interest.Missions.IsQuestProcessing(step.QuestId))
        {
            failReasons.Add($"Expected quest '{step.QuestId}' to be Processing before step, active=[{string.Join(',', interest.Missions.ActiveQuests.Keys)}].");
            return new(idx, step.MissionId, step.QuestId, step.SceneId, step.Status,
                false, false, false, false, string.Join(" ", failReasons), step.Note);
        }

        // Invariant 1: No-Premature-Skip
        bool noPrematureSkip = RunPrematureSkipProbes(step, interest, catalog, roleInfo, failReasons);

        // Invariant 2: Single-Step Legal Progression
        StoryWalkthroughActions.ExecuteAction(interest, tables, levels, step.Action);
        interest.Missions.ReconcileAutomaticSideMissions(catalog, roleInfo, interest.Inventory);
        interest.Missions.EvaluateStoryStateConditions(catalog, roleInfo);

        bool singleStep = true;
        if (interest.Missions.IsQuestProcessing(step.QuestId))
        {
            singleStep = false;
            failReasons.Add($"Quest '{step.QuestId}' did not complete after legal trigger '{step.Action.Kind}'.");
        }
        if (!string.IsNullOrEmpty(step.ExpectedNextQuestId) && !interest.Missions.IsQuestProcessing(step.ExpectedNextQuestId))
        {
            singleStep = false;
            failReasons.Add($"Expected next quest '{step.ExpectedNextQuestId}' not Processing; active=[{string.Join(',', interest.Missions.ActiveQuests.Keys)}].");
        }
        if (!string.IsNullOrEmpty(step.ExpectedNextMissionId) && !interest.Missions.HasMission(step.ExpectedNextMissionId))
        {
            singleStep = false;
            failReasons.Add($"Expected mission '{step.ExpectedNextMissionId}' not present after step.");
        }

        // Hidden-quest / blank-stub client leak check
        bool hiddenLeakFree = true;
        var snapshot = interest.Missions.BuildSyncMissionPacket(catalog);
        foreach (var (qid, q) in snapshot.CurQuests)
        {
            if (q.QuestState != 2) continue;
            var owner = interest.Missions.ResolveQuestOwner(qid, catalog);
            if (owner?.Route?.Branches.Any(b => b.QuestId == qid && b.ServerConditionOnly) == true)
            {
                hiddenLeakFree = false;
                failReasons.Add($"ServerConditionOnly quest '{qid}' leaked into visible CurQuests.");
                continue;
            }
            var def = interest.Missions.ResolveQuestDefinition(qid, catalog);
            if (def is { Hidden: false, Objectives.Count: 0 } && qid != step.ExpectedNextQuestId)
            {
                hiddenLeakFree = false;
                failReasons.Add($"Non-hidden 0-objective stub '{qid}' leaked into active CurQuests.");
            }
            else if (def is { Hidden: true, Objectives.Count: 0 })
            {
                warnings.Add($"Hidden 0-objective catalog quest '{qid}' remains active in CurQuests (NextHiddenQuestNum without auto-close).");
            }
        }

        // Invariant 3: Save / Reconnect Round-Trip
        bool savePassed = true;
        if (step.CheckpointSaveReload)
            savePassed = VerifySaveReconnect(interest, tables, nextStep, failReasons);

        string? note = step.Note;
        if (warnings.Count > 0)
        {
            string wText = string.Join(" | ", warnings.Distinct(StringComparer.Ordinal));
            note = string.IsNullOrEmpty(note) ? wText : $"{note} [{wText}]";
        }
        return new(idx, step.MissionId, step.QuestId, step.SceneId, step.Status,
            noPrematureSkip, singleStep, savePassed, hiddenLeakFree,
            failReasons.Count == 0 ? null : string.Join(" ", failReasons), note);
    }

    private static bool RunPrematureSkipProbes(
        StoryWalkthroughStep step, SceneInterestManager interest, MissionConfigLoader catalog,
        RoleBaseInfo roleInfo, List<string> failReasons)
    {
        bool ok = true;
        if (!string.IsNullOrEmpty(step.ProbeNextAreaId) &&
            !(step.Action.Kind == StoryActionKind.ReachArea && step.Action.StringArg == step.ProbeNextAreaId))
        {
            var areaProbe = interest.Missions.EvaluateAreaEnteredConditions(step.SceneId, step.ProbeNextAreaId, catalog, roleInfo);
            if (areaProbe.HasAnyChange || !interest.Missions.IsQuestProcessing(step.QuestId))
            {
                ok = false;
                failReasons.Add($"Premature area probe '{step.ProbeNextAreaId}' mutated/skipped '{step.QuestId}'.");
            }
        }

        if (!step.AllowsReconcilePresentation &&
            interest.Missions.ReconcilePresentationStages(step.SceneId, catalog, roleInfo).HasAnyChange)
        {
            ok = false;
            failReasons.Add($"ReconcilePresentationStages prematurely mutated '{step.QuestId}'.");
        }

        if (!step.AllowsReconcileTransition &&
            interest.Missions.ReconcileSceneTransition(step.SceneId, catalog, roleInfo).HasAnyChange)
        {
            ok = false;
            failReasons.Add($"ReconcileSceneTransition prematurely mutated '{step.QuestId}'.");
        }

        if (!step.AllowsReconcileTerminal &&
            interest.Missions.ReconcileTerminalQuests(catalog, roleInfo).HasAnyChange)
        {
            ok = false;
            failReasons.Add($"ReconcileTerminalQuests prematurely mutated '{step.QuestId}'.");
        }

        if (!string.IsNullOrEmpty(step.ProbeWrongSceneId) && step.Action.Kind != StoryActionKind.TravelToScene &&
            interest.Missions.EvaluateMapEnteredConditions(step.ProbeWrongSceneId, catalog, roleInfo).HasAnyChange)
        {
            ok = false;
            failReasons.Add($"Wrong-scene map probe '{step.ProbeWrongSceneId}' prematurely mutated '{step.QuestId}'.");
        }

        return ok;
    }

    private static bool VerifySaveReconnect(
        SceneInterestManager interest, TableAssetsLoader tables, StoryWalkthroughStep? nextStep, List<string> failReasons)
    {
        var world = interest.ExportWorldSave();
        var inv = interest.ExportInventorySave();
        var missions = interest.Missions.ExportSave();
        var scripts = interest.LevelScripts.ExportSave();

        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves("story-verify", world, inv, missions, scripts, tables);
        reloaded.BindMissionCatalog(tables.Missions);

        var expectedActive = interest.Missions.ActiveQuests.Where(q => q.Value.QuestState == 2).Select(q => q.Key).Order().ToList();
        var loadedActive = reloaded.Missions.ActiveQuests.Where(q => q.Value.QuestState == 2).Select(q => q.Key).Order().ToList();
        if (!expectedActive.SequenceEqual(loadedActive, StringComparer.Ordinal) ||
            reloaded.Missions.TrackMissionId != interest.Missions.TrackMissionId)
        {
            failReasons.Add($"Save/load mismatch: expected [{string.Join(',', expectedActive)}], got [{string.Join(',', loadedActive)}].");
            return false;
        }

        var role = SessionContext.BuildRoleBaseInfo(reloaded);
        var pres = reloaded.Missions.ReconcilePresentationStages(reloaded.CurrentScene, tables.Missions, role);
        var trans = reloaded.Missions.ReconcileSceneTransition(reloaded.CurrentScene, tables.Missions, role);

        bool nextAllowsReconcile = nextStep != null && (nextStep.AllowsReconcilePresentation || nextStep.AllowsReconcileTransition);
        if (!nextAllowsReconcile && (pres.HasAnyChange || trans.HasAnyChange))
        {
            failReasons.Add("Reconnect reconciliation unexpectedly skipped/mutated progress.");
            return false;
        }
        return true;
    }

    private static (List<StoryMissionCoverageEntry> Missions, StoryCoverageSummary Summary) BuildCoverage(
        MissionConfigLoader catalog, StoryWalkthroughPlan plan, List<StoryStepExecutionResult> results)
    {
        var entries = new List<StoryMissionCoverageEntry>();
        var missionOrder = results.Select(r => r.MissionId).Concat(plan.GapEntries.Select(g => g.MissionId)).Distinct(StringComparer.Ordinal).ToList();

        int vM = 0, aM = 0, bM = 0, uM = 0;
        int vQ = 0, aQ = 0, bQ = 0, uQ = 0;

        foreach (string mid in missionOrder)
        {
            var mSteps = results.Where(r => r.MissionId == mid).ToList();
            var mGaps = plan.GapEntries.Where(g => g.MissionId == mid).ToList();
            int v = mSteps.Count(s => s.Status == StoryVerificationStatus.Verified && s.NoPrematureSkipPassed && s.SingleStepProgressionPassed && s.SaveReconnectPassed);
            int a = mSteps.Count(s => s.Status == StoryVerificationStatus.AutoSkipRisk);
            int b = mSteps.Count(s => !s.NoPrematureSkipPassed || !s.SingleStepProgressionPassed || !s.SaveReconnectPassed) +
                    mGaps.Count(g => g.Status == StoryVerificationStatus.Blocked);
            int u = mGaps.Count(g => g.Status == StoryVerificationStatus.Untested);
            if (b > 0 && mGaps.Any(g => g.QuestId == null))
            {
                int gapVisible = catalog.Get(mid)?.Quests.Count(q => !q.Hidden) ?? 0;
                u += gapVisible;
            }

            string mStatus = b > 0 && v == 0 ? StoryVerificationStatus.Blocked
                : a > 0 ? StoryVerificationStatus.AutoSkipRisk
                : u > 0 && v == 0 ? StoryVerificationStatus.Untested
                : StoryVerificationStatus.Verified;

            if (mStatus == StoryVerificationStatus.Verified) vM++;
            else if (mStatus == StoryVerificationStatus.AutoSkipRisk) aM++;
            else if (mStatus == StoryVerificationStatus.Blocked) bM++;
            else uM++;

            vQ += v; aQ += a; bQ += b; uQ += u;
            entries.Add(new(mid, mStatus, v + a + b + u, v, a, b, u, mGaps.FirstOrDefault()?.Reason));
        }

        return (entries, new(entries.Count, vM, aM, bM, uM, vQ + aQ + bQ + uQ, vQ, aQ, bQ, uQ));
    }
}
