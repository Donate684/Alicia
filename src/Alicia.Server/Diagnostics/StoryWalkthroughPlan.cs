using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public static class StoryWalkthroughPlanBuilder
{
    private static readonly string[] RestoredMissionIds =
    [
        "mission_mai_e0m1", "mission_mai_e1m1", "mission_mai_e1m2", "mission_mai_e1m3",
        "mission_mai_e1m4", "mission_mai_e1m5", "mission_mai_e1m6", "mission_mai_e1m7",
        "mission_mai_e1m8", "mission_mai_e1m10", "mission_mai_e1m9", "mission_mai_e2m1",
        "mission_mai_e2m2", "mission_mai_e2m3", "mission_mai_e2m4", "mission_mai_e2m5"
    ];

    public static StoryWalkthroughPlan Build(TableAssetsLoader tables, string startMissionId = MissionManager.PrologueMissionId)
    {
        var catalog = tables.Missions;
        int startIdx = Array.FindIndex(RestoredMissionIds, id => string.Equals(id, startMissionId, StringComparison.OrdinalIgnoreCase));
        if (startIdx < 0)
            return new StoryWalkthroughPlan { StartMissionId = startMissionId, GapEntries = BuildUnrestoredGaps(catalog) };

        var steps = new List<StoryWalkthroughStep>();
        var missionChains = new List<(string MissionId, List<QuestDefinition> Quests, string? NextMissionId)>();
        for (int i = startIdx; i < RestoredMissionIds.Length; i++)
        {
            string mid = RestoredMissionIds[i];
            var def = catalog.Get(mid) ?? throw new InvalidOperationException($"Missing mission '{mid}' in catalog.");
            var mainQuests = ResolveWalkableMainQuests(def, catalog);
            string? nextMid = i + 1 < RestoredMissionIds.Length ? RestoredMissionIds[i + 1] : null;
            missionChains.Add((mid, mainQuests, nextMid));
        }

        string currentScene = ResolveInitialScene(RestoredMissionIds[startIdx], catalog);
        for (int mIdx = 0; mIdx < missionChains.Count; mIdx++)
        {
            var (mid, quests, nextMid) = missionChains[mIdx];
            string? nextMissionFirstQuest = mIdx + 1 < missionChains.Count && missionChains[mIdx + 1].Quests.Count > 0
                ? missionChains[mIdx + 1].Quests[0].QuestId : null;

            for (int qIdx = 0; qIdx < quests.Count; qIdx++)
            {
                var q = quests[qIdx];
                bool isLastInMission = qIdx == quests.Count - 1;
                string expectedNextQuest = !isLastInMission
                    ? quests[qIdx + 1].QuestId
                    : mid == "mission_mai_e2m5" ? "mission_mai_e2m5_q#19" : nextMissionFirstQuest ?? string.Empty;
                string expectedNextMission = !isLastInMission ? mid : (mid == "mission_mai_e2m5" ? mid : nextMid ?? mid);
                string? probeArea = !isLastInMission ? FindProbeAreaId(q, quests[qIdx + 1]) : null;

                var step = BuildStep(mid, q, currentScene, expectedNextQuest, expectedNextMission,
                    probeArea, isLastInMission || qIdx % 8 == 0, catalog);
                steps.Add(step);

                if (step.Action.Kind == StoryActionKind.TravelToScene && !string.IsNullOrEmpty(step.Action.StringArg))
                    currentScene = step.Action.StringArg;
                else if (mid == "mission_mai_e0m1" && isLastInMission)
                    currentScene = "map01_dg001";
            }
        }

        var gaps = BuildUnrestoredGaps(catalog);
        return new StoryWalkthroughPlan
        {
            StartMissionId = startMissionId,
            FurthestVerifiedMissionId = "mission_mai_e2m5",
            FurthestVerifiedQuestId = "mission_mai_e2m5_q#18",
            Steps = steps,
            GapEntries = gaps
        };
    }

    private static List<QuestDefinition> ResolveWalkableMainQuests(MissionDefinition mission, MissionConfigLoader catalog)
    {
        var visible = mission.ProgressionQuests.Where(q => !q.Hidden).ToList();
        if (mission.MissionId == "mission_mai_e2m5")
        {
            int idx18 = visible.FindIndex(q => q.QuestId == "mission_mai_e2m5_q#18");
            return idx18 >= 0 ? visible.Take(idx18 + 1).ToList() : visible;
        }
        string? terminal = !string.IsNullOrEmpty(mission.CompletionQuestId)
            ? mission.CompletionQuestId
            : catalog.ArrivalEvidence.Entries.FirstOrDefault(e => e.MissionId == mission.MissionId)?.TerminalQuestId;
        if (string.IsNullOrEmpty(terminal)) return visible;
        int termIdx = visible.FindIndex(q => q.QuestId == terminal);
        return termIdx >= 0 ? visible.Take(termIdx + 1).ToList() : visible;
    }

    private static StoryWalkthroughStep BuildStep(
        string missionId, QuestDefinition q, string scene,
        string expectedNextQuest, string expectedNextMission,
        string? probeArea, bool checkpoint, MissionConfigLoader catalog)
    {
        var mission = catalog.Get(missionId)!;
        string wrongScene = scene == "map01_lv006" ? "map01_lv005" : "map01_lv006";

        if (q.QuestId == "mission_mai_e0m1_q#17")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.AutoSkipRisk,
                new(StoryActionKind.ReconcileTransition, SceneId: scene),
                AllowsReconcileTransition: true, CheckpointSaveReload: true,
                Note: "Post-FMV corridor workaround via ReconcileSceneTransition(map01_dg003).");

        if (q.QuestId == "mission_mai_e1m1_q#1")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.CompleteZeroObjective, SceneId: scene, StringArg: q.QuestId),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "Completed by DialogAndGuideHandler (dlg_e1m1q1) or MonsterAppear event.");

        if (q.QuestId == "mission_mai_e1m2_q#75")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.CompleteZeroObjective, SceneId: scene, StringArg: q.QuestId),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "Completed by DialogAndGuideHandler on dlg_e1m2q7 / dlg_e1m2q7_2.");

        if (q.QuestId == "mission_mai_e1m3_q#default")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.AreaQuestStart, SceneId: scene, StringArg: "mai_e1m3_longshot"),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "Area-entry setup quest retired when EvaluateAreaQuestStarts starts q#1.");

        if (q.QuestId == "mission_mai_e1m5_q#default")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.AreaQuestStart, SceneId: scene, StringArg: "ma_e1m5_start"),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "Area-entry setup quest retired when EvaluateAreaQuestStarts starts q#1.");

        if (q.QuestId is "mission_mai_e1m3_q#13" or "mission_mai_e2m3_q26")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.AutoSkipRisk,
                new(StoryActionKind.ReconcileTerminal, SceneId: scene),
                AllowsReconcileTerminal: true, CheckpointSaveReload: true,
                Note: "0-objective terminal stage closed via ReconcileTerminalQuests.");

        if (MissionPresentationStages.IsVerified(q.QuestId, scene) ||
            (!string.IsNullOrEmpty(mission.SceneId) && catalog.EntryEvidence.IsVerified(q.QuestId, mission.SceneId, catalog)))
        {
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.AutoSkipRisk,
                new(StoryActionKind.ReconcilePresentation, SceneId: scene),
                probeArea, wrongScene, AllowsReconcilePresentation: true, CheckpointSaveReload: checkpoint,
                Note: "Source-verified 0-objective entry/presentation stage closed via ReconcilePresentationStages.");
        }

        if (catalog.DialogEvidence.Resolve(mission, q, scene) is { Length: > 0 } evDlg)
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.FinishDialog, SceneId: scene, StringArg: evDlg),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "DialogEvidence-gated 0-objective stage.");

        if (q.QuestId == "mission_mai_e1m10_q#40")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.SideMissionPrerequisite, SceneId: scene, StringArg: "mission_gpl_e1m3", StringArg2: "guide_group_dungeon"),
                probeArea, wrongScene, CheckpointSaveReload: true,
                Note: "Requires side mission mission_gpl_e1m3 completion -> EvaluateStoryStateConditions.");

        if (q.QuestId == "mission_mai_e2m2_q#7")
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.EnemyDeathProperties, SceneId: scene, IntArg: 30003,
                    StringList: ["30038Dead", "30041Dead", "30042Dead", "30169Dead"]),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint,
                Note: "Reconstructed via EnemyDeathPropertyService on script 30003.");

        if (q.Objectives.Count == 0 && !string.IsNullOrEmpty(q.CompletionDialogId))
            return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, StoryVerificationStatus.Verified,
                new(StoryActionKind.FinishDialog, SceneId: scene, StringArg: q.CompletionDialogId),
                probeArea, wrongScene, CheckpointSaveReload: checkpoint);

        var subActions = q.Objectives
            .Where(o => o.Condition != null)
            .Select(o => BuildActionForCondition(o.Condition!, scene, q.QuestId))
            .ToList();
        var action = subActions.Count == 1
            ? subActions[0]
            : new StoryStepAction(StoryActionKind.Composite, SceneId: scene, SubActions: subActions);

        string status = StoryVerificationStatus.Verified;
        string? note = q.QuestId switch
        {
            "mission_mai_e1m5_q#5" => "Includes OnBuildingPanelOpen client objective (ApplyObjectiveOps) + item bag check.",
            "mission_mai_e1m9_q#6049a2" => "AND CombineCondition with 5 items evaluated across all children.",
            "mission_mai_e2m5_q#14" => "WaveCore 30462 startup uses QuestActorStartupService reconstruction.",
            "mission_mai_e2m5_q#17" => "Upper console 30471 doors use ConsoleDoorStateService reconstruction.",
            _ => null
        };

        return new(missionId, q.QuestId, scene, expectedNextQuest, expectedNextMission, status, action,
            probeArea, wrongScene, CheckpointSaveReload: checkpoint || action.Kind == StoryActionKind.TravelToScene, Note: note);
    }

    private static StoryStepAction BuildActionForCondition(ConditionDefinition cond, string currentScene, string questId)
    {
        string scene = string.IsNullOrEmpty(cond.SceneId) ? currentScene : cond.SceneId;
        switch (cond.Type)
        {
            case "CombineCondition":
                bool isOr = !string.IsNullOrEmpty(cond.PropertyKey) && cond.PropertyKey.Contains("or", StringComparison.OrdinalIgnoreCase) &&
                            !cond.PropertyKey.Contains("and", StringComparison.OrdinalIgnoreCase);
                if (isOr && cond.SubConditions.Count > 0)
                    return BuildActionForCondition(cond.SubConditions[0], scene, questId);
                return new(StoryActionKind.Composite, SceneId: scene,
                    SubActions: cond.SubConditions.Select(s => BuildActionForCondition(s, scene, questId)).ToList());
            case "ReachDestination":
                return new(StoryActionKind.ReachArea, SceneId: scene, StringArg: cond.AreaId ?? "");
            case "CheckPlayerInMap":
                return new(StoryActionKind.TravelToScene, SceneId: scene, StringArg: cond.SceneId ?? scene);
            case "KillSpecificEnemy":
                var enemies = cond.TargetId is > 0 ? [(ulong)cond.TargetId.Value] : cond.TargetIds.Where(id => id > 0).Select(id => (ulong)id).ToList();
                return new(StoryActionKind.KillEnemies, SceneId: scene, EntityIds: enemies);
            case "CheckTalkFinish" or "CheckRepeatableTalkFinish":
                return new(StoryActionKind.FinishDialog, SceneId: scene, StringArg: cond.DialogId ?? "");
            case "CheckGuideGroupComplete":
                return new(StoryActionKind.CompleteGuide, SceneId: scene, StringArg: cond.GuideGroupId ?? "");
            case "CheckLevelScriptPropertyBool":
                return new(StoryActionKind.ScriptPropBool, SceneId: scene, IntArg: cond.ScriptId ?? 0,
                    StringArg: cond.PropertyKey ?? "", BoolArg: cond.TargetBool ?? true);
            case "CheckLevelScriptPropertyInt":
                return new(StoryActionKind.ScriptPropInt, SceneId: scene, IntArg: cond.ScriptId ?? 0,
                    StringArg: cond.PropertyKey ?? "", StringArg2: IntArg2Placeholder(cond.TargetInt ?? 1));
            case "CheckInteractiveBool":
                return new(StoryActionKind.InteractiveBool, SceneId: scene, EntityIds: [(ulong)(cond.TargetId ?? 0)],
                    StringArg: cond.PropertyKey ?? "", BoolArg: cond.TargetBool ?? true);
            case "CheckInteractiveDestroyed":
                return new(StoryActionKind.InteractiveDestroyed, SceneId: scene, EntityIds: [(ulong)(cond.TargetId ?? 0)]);
            case "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem":
                return new(StoryActionKind.GrantItems, SceneId: scene, Items: [(cond.ItemId ?? "", Math.Max(1, cond.TargetInt ?? 1))],
                    BoolArg: cond.Type == "PlayerHasItemInItemBag");
            case "CheckBuildingStateInArea":
                return new(StoryActionKind.PlaceBuilding, SceneId: scene, StringArg: cond.PropertyKey ?? "",
                    StringArg2: cond.AreaId ?? "", IntArg: Math.Max(1, cond.TargetInt ?? 1), BoolArg: cond.BuildingState == 0);
            case "CheckRepairBuilding":
                return new(StoryActionKind.RepairBuilding, SceneId: scene, StringArg: cond.RepairId ?? "");
            case "CheckUnlockTech":
                return new(StoryActionKind.UnlockTech, SceneId: scene, StringArg: cond.PropertyKey ?? "");
            case "CheckSceneAreaUnlocked":
                return new(StoryActionKind.UnlockSceneArea, SceneId: scene, StringArg: cond.AreaId ?? "");
            case "OnBuildingPanelOpen":
                return new(StoryActionKind.ClientObjective, SceneId: scene, StringArg: questId, StringArg2: cond.ConditionId, IntArg: 1);
            default:
                throw new NotSupportedException($"Unhandled walkthrough condition '{cond.Type}' on quest '{questId}'.");
        }
    }

    private static string IntArg2Placeholder(int target) => target.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string? FindProbeAreaId(QuestDefinition current, QuestDefinition next)
    {
        var currentAreas = current.Objectives.SelectMany(o => CollectAreaIds(o.Condition)).ToHashSet(StringComparer.Ordinal);
        return next.Objectives.SelectMany(o => CollectAreaIds(o.Condition)).FirstOrDefault(a => !currentAreas.Contains(a));
    }

    private static IEnumerable<string> CollectAreaIds(ConditionDefinition? cond)
    {
        if (cond == null) yield break;
        if (cond.Type == "ReachDestination" && !string.IsNullOrEmpty(cond.AreaId))
            yield return cond.AreaId;
        foreach (var sub in cond.SubConditions)
            foreach (string id in CollectAreaIds(sub)) yield return id;
    }

    private static string ResolveInitialScene(string missionId, MissionConfigLoader catalog) => missionId switch
    {
        "mission_mai_e0m1" => "map01_dg003",
        "mission_mai_e1m1" => "map01_dg001",
        "mission_mai_e1m2" or "mission_mai_e1m3" or "mission_mai_e1m4" or "mission_mai_e1m10" or "mission_mai_e1m9" => "map01_lv001",
        "mission_mai_e1m5" or "mission_mai_e1m6" or "mission_mai_e1m7" or "mission_mai_e1m8" => "map01_lv002",
        "mission_mai_e2m1" => "map01_lv003",
        "mission_mai_e2m2" or "mission_mai_e2m3" or "mission_mai_e2m4" => "map01_lv005",
        _ => catalog.Get(missionId)?.SceneId ?? "map01_lv006"
    };

    private static List<StoryPlanGapEntry> BuildUnrestoredGaps(MissionConfigLoader catalog)
    {
        var gaps = new List<StoryPlanGapEntry>
        {
            new("mission_mai_e2m5", "mission_mai_e2m5_q#19", StoryVerificationStatus.Untested, "PendingVerification: post-console exit path not yet live-confirmed."),
            new("mission_mai_e2m5", "mission_mai_e2m5_q#1901", StoryVerificationStatus.Untested, "PendingVerification: dlg_e2m5q6 terminal dialogue not yet live-confirmed."),
            new("mission_mai_e2m9", "mission_mai_e2m9_q#634bd2", StoryVerificationStatus.Blocked, "Blocked: 0-objective AutoSucceed TriggerReason=4 entry lacks EntryEvidence (linked-hidden-entry) and stalls."),
            new("mission_mai_e2m9", "mission_mai_e2m9_q#473cbd", StoryVerificationStatus.Untested, "Blocked behind mission_mai_e2m9_q#634bd2; also lacks outgoing NextMissions ([missing-edge]).")
        };
        foreach (string mid in new[] { "mission_mai_e2m6", "mission_mai_e2m7", "mission_mai_e2m8" })
        {
            var m = catalog.Get(mid);
            if (m == null) continue;
            gaps.Add(new(mid, null, StoryVerificationStatus.Blocked,
                $"Unlinked episode_mai_2 mission ({m.Quests.Count(q => !q.Hidden)} visible quests); no incoming edge from e2m5/e2m9."));
        }
        return gaps;
    }
}
