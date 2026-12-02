using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

internal static class StoryIntegrityChecks
{
    private static readonly HashSet<string> SupportedConditionTypes = new(StringComparer.Ordinal)
    {
        "ReachDestination", "CheckPlayerInMap", "KillSpecificEnemy", "CheckTalkFinish", "CheckRepeatableTalkFinish",
        "CheckGuideGroupComplete", "CheckLevelScriptPropertyBool", "CheckLevelScriptPropertyInt",
        "CheckInteractiveBool", "CheckInteractiveDestroyed", "PlayerHasItem", "PlayerHasItemInItemBag",
        "DepotHasItem", "CheckBuildingStateInArea", "CheckRepairBuilding", "CheckUnlockTech",
        "CheckSceneAreaUnlocked", "CheckMissionState", "CheckMissionSucceedId", "CheckQuestState",
        "CheckQuestSubmitItem", "CombineCondition"
    };

    // Conditions evaluated locally on the client (Lua UI / Beyond.Gameplay.Conditions)
    // and reported to the server via CsUpdateQuestObjective (CmdId 315).
    private static readonly HashSet<string> ClientReportedConditionTypes = new(StringComparer.Ordinal)
    {
        "OnBuildingPanelOpen", "OnFacChooseItemInUnloader"
    };

    public static StoryAutoSkipAssessment AssessAutoSkip(
        MissionDefinition mission, QuestDefinition q, string placement,
        MissionConfigLoader catalog, MissionArrivalEvidence.Entry? arrival)
    {
        string? effectiveScene = !string.IsNullOrEmpty(mission.SceneId) ? mission.SceneId : (q.MissionAreaLevelId ?? q.LevelId);
        bool zeroObj = q.Objectives.Count == 0;
        bool missingCompDlg = string.IsNullOrEmpty(q.CompletionDialogId);
        bool entryVerified = !string.IsNullOrEmpty(mission.SceneId) && catalog.EntryEvidence.IsVerified(q.QuestId, mission.SceneId, catalog);
        bool presVerified = !string.IsNullOrEmpty(effectiveScene) && MissionPresentationStages.IsVerified(q.QuestId, effectiveScene);
        bool isArrivalTerminal = arrival?.TerminalQuestId == q.QuestId;
        bool dialogVerified = catalog.DialogEvidence.Resolve(mission, q, effectiveScene) != null;
        bool isDefaultAreaEntry = q.OrdinalKey == "default" && q.TriggerReason == 4 && q.AutoSucceed && zeroObj;
        bool isCompletionQuest = string.Equals(mission.CompletionQuestId, q.QuestId, StringComparison.Ordinal);

        var reasons = new List<string>();
        bool autoClose = false;
        string? mechanism = null;
        string risk = StoryRiskSeverity.None;

        if (q.QuestId == "mission_mai_e0m1_q#17")
        {
            autoClose = true;
            mechanism = "ReconcileSceneTransition(map01_dg003)";
            risk = StoryRiskSeverity.Medium;
            reasons.Add("Completed by ReconcileSceneTransition in map01_dg003 (post-FMV corridor workaround).");
        }
        else if (zeroObj && q.AutoSucceed && !q.Hidden)
        {
            bool firstVisible = mission.ProgressionQuests.FirstOrDefault(x => !x.Hidden) == q;
            bool entryEligible = entryVerified && q.TriggerReason is 1 or 3 or 4 && missingCompDlg &&
                string.IsNullOrEmpty(q.LevelId) && string.IsNullOrEmpty(q.EnterMissionAreaId) &&
                string.IsNullOrEmpty(q.RewardId) && firstVisible;

            if (entryEligible)
            {
                autoClose = true;
                mechanism = "ReconcilePresentationStages(EntryEvidence)";
                risk = StoryRiskSeverity.Low;
                reasons.Add($"Verified empty setup entry (TriggerReason={q.TriggerReason}) closed on ReconcilePresentationStages.");
            }
            else if (presVerified && missingCompDlg)
            {
                autoClose = true;
                mechanism = "ReconcilePresentationStages(MissionPresentationStages)";
                risk = StoryRiskSeverity.Low;
                reasons.Add("Source-verified nonblocking presentation stage closed on ReconcilePresentationStages.");
            }
            else if (isArrivalTerminal && !string.IsNullOrEmpty(arrival?.TerminalRadioId))
            {
                autoClose = true;
                mechanism = "ReconcileTerminalQuests(ArrivalRadio)";
                risk = StoryRiskSeverity.Low;
                reasons.Add("Reviewed nonblocking radio terminal closed by ReconcileTerminalQuests on arrival scene.");
            }
            else if (isCompletionQuest)
            {
                autoClose = true;
                mechanism = "ReconcileTerminalQuests(CompletionQuestId)";
                risk = StoryRiskSeverity.Medium;
                reasons.Add("CompletionQuestId with AutoSucceed & 0 objectives auto-closes immediately inside DispatchMissionUpdateNotificationsAsync when in matching scene.");
            }
            else if (isDefaultAreaEntry)
            {
                mechanism = "ReconcileAreaEntryQuests(default)";
                risk = StoryRiskSeverity.Low;
                reasons.Add("Empty 'default' TriggerReason=4 area-entry stage; retires only when real stage starts.");
            }
            else if (dialogVerified || !missingCompDlg || q.QuestId == "mission_mai_e1m2_q#75")
            {
                mechanism = dialogVerified ? "DialogEvidence" : !missingCompDlg ? "CompletionDialogId" : "DialogAndGuideHandler(dlg_e1m2q7)";
                risk = StoryRiskSeverity.Low;
                reasons.Add($"0-objective AutoSucceed stage gated on dialog via {mechanism}.");
            }
            else if (placement == "LegacyAfterTerminal")
            {
                risk = StoryRiskSeverity.Low;
                reasons.Add("Legacy post-terminal 0-objective stage; unreachable unless save already stalled there.");
            }
            else
            {
                risk = StoryRiskSeverity.High;
                mechanism = "UnprotectedZeroObjectiveAutoSucceed";
                reasons.Add($"0-objective AutoSucceed visible stage (TriggerReason={q.TriggerReason}, EntryVerified={entryVerified}, CompletionDialogId=none) has no safe producer or guard.");
            }
        }
        else if (zeroObj && q.Hidden && q.AutoSucceed)
        {
            risk = StoryRiskSeverity.Low;
            reasons.Add("Hidden 0-objective AutoSucceed branch/auxiliary stage.");
        }

        return new(risk, zeroObj, q.AutoSucceed, q.TriggerReason, q.Hidden, missingCompDlg,
            entryVerified, presVerified, isArrivalTerminal, dialogVerified, autoClose, mechanism, reasons);
    }

    public static StorySoftlockAssessment AssessSoftlock(
        MissionDefinition mission, QuestDefinition q, string placement, StoryTransitionEdge? outEdge,
        MissionConfigLoader catalog, TableAssetsLoader tables, LevelDataLoader levels,
        ContentSupplementalTables extra, IReadOnlyDictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scriptFacts,
        HashSet<string> dialogIdsOnDisk)
    {
        var missing = new List<string>();
        var unsupported = new List<string>();
        var scriptIssues = new List<string>();
        var gaps = new List<string>();
        var reasons = new List<string>();

        string? qScene = q.LevelId ?? q.MissionAreaLevelId ?? mission.SceneId;
        if (placement != "LegacyAfterTerminal")
        {
            if (q.Objectives.Count == 0 && !q.Hidden && q.OrdinalKey != "default" &&
                string.IsNullOrEmpty(q.CompletionDialogId) &&
                q.QuestId is not ("mission_mai_e1m1_q#1" or "mission_mai_e1m2_q#75") &&
                !(mission.SceneId != null && catalog.EntryEvidence.IsVerified(q.QuestId, mission.SceneId, catalog)) &&
                !(qScene != null && MissionPresentationStages.IsVerified(q.QuestId, qScene)) &&
                catalog.DialogEvidence.Resolve(mission, q, qScene) == null &&
                mission.CompletionQuestId != q.QuestId)
            {
                gaps.Add($"Zero-objective visible quest '{q.QuestId}' has no completion producer (stalls progression).");
            }

            if (!string.IsNullOrEmpty(q.EnterMissionAreaId))
            {
                string areaScene = q.MissionAreaLevelId ?? qScene ?? "";
                if (levels.GetScene(areaScene)?.FindInteractiveByMissionArea(q.EnterMissionAreaId) == null)
                    missing.Add($"EnterMissionAreaId '{q.EnterMissionAreaId}' missing in scene '{areaScene}'.");
            }

            if (!string.IsNullOrEmpty(q.CompletionDialogId) && !DialogExists(q.CompletionDialogId, dialogIdsOnDisk, extra))
                missing.Add($"CompletionDialogId '{q.CompletionDialogId}' not found.");

            foreach (var obj in q.Objectives)
                InspectConditionTree(obj.Condition, qScene, mission, catalog, tables, levels, extra, scriptFacts, dialogIdsOnDisk,
                    missing, unsupported, scriptIssues, gaps);

            if (outEdge?.Provenance == StoryProvenanceTags.MissingEdge &&
                mission.ProgressionQuests.LastOrDefault(x => !x.Hidden) == q)
                gaps.Add($"Terminal quest '{q.QuestId}' has no outgoing mission edge ([missing-edge]).");
        }

        reasons.AddRange(missing);
        reasons.AddRange(unsupported);
        reasons.AddRange(scriptIssues);
        reasons.AddRange(gaps);

        string risk = missing.Count > 0 || gaps.Count > 0 || unsupported.Count > 0
            ? StoryRiskSeverity.High
            : scriptIssues.Count > 0 ? StoryRiskSeverity.Medium : StoryRiskSeverity.None;

        return new(risk, missing, unsupported, scriptIssues, gaps, reasons);
    }

    private static void InspectConditionTree(
        ConditionDefinition? cond, string? fallbackScene, MissionDefinition mission,
        MissionConfigLoader catalog, TableAssetsLoader tables, LevelDataLoader levels,
        ContentSupplementalTables extra, IReadOnlyDictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scriptFacts,
        HashSet<string> dialogIdsOnDisk, List<string> missing, List<string> unsupported,
        List<string> scriptIssues, List<string> gaps)
    {
        if (cond == null) return;
        string sceneId = cond.SceneId ?? fallbackScene ?? "";
        var scene = string.IsNullOrEmpty(sceneId) ? null : levels.GetScene(sceneId);

        if (!SupportedConditionTypes.Contains(cond.Type) && !ClientReportedConditionTypes.Contains(cond.Type))
            unsupported.Add($"Condition '{cond.Type}' ({cond.ConditionId}) has no server evaluator.");

        switch (cond.Type)
        {
            case "ReachDestination":
                if (scene == null || string.IsNullOrEmpty(cond.AreaId) || scene.FindInteractiveByMissionArea(cond.AreaId) == null)
                    missing.Add($"ReachDestination area '{cond.AreaId}' missing in scene '{sceneId}'.");
                break;
            case "CheckPlayerInMap":
                if (!tables.SceneTable.ContainsKey(cond.SceneId ?? ""))
                    missing.Add($"CheckPlayerInMap target scene '{cond.SceneId}' missing from SceneTable.");
                break;
            case "CheckInteractiveBool" or "CheckInteractiveDestroyed":
                if (scene == null || cond.TargetId is not > 0 || !scene.InteractivesById.ContainsKey((ulong)cond.TargetId.Value))
                    missing.Add($"{cond.Type} entity '{cond.TargetId}' missing in scene '{sceneId}'.");
                break;
            case "KillSpecificEnemy":
                if (scene != null)
                {
                    foreach (int id in (cond.TargetId is > 0 ? [cond.TargetId.Value] : cond.TargetIds))
                        if (id > 0 && !scene.EnemiesById.ContainsKey((ulong)id))
                            missing.Add($"KillSpecificEnemy '{id}' missing in scene '{sceneId}'.");
                }
                break;
            case "CheckTalkFinish" or "CheckRepeatableTalkFinish":
                if (!string.IsNullOrEmpty(cond.DialogId) && !DialogExists(cond.DialogId, dialogIdsOnDisk, extra))
                    missing.Add($"Dialog '{cond.DialogId}' not found on disk or Dialog.json.");
                break;
            case "CheckLevelScriptPropertyBool" or "CheckLevelScriptPropertyInt":
                if (cond.ScriptId is not int sid || scene == null || !scene.ScriptsById.ContainsKey(sid))
                {
                    missing.Add($"Script '{sceneId}/{cond.ScriptId}' missing.");
                }
                else if (scriptFacts.TryGetValue((sceneId, sid), out var sf))
                {
                    if (sf.ServerSupport.NotDispatched > 0)
                        scriptIssues.Add($"Script {sceneId}/{sid} uses {sf.ServerSupport.NotDispatched} client-physics TriggerObserver header(s).");
                    if (sf.ServerSupport.Unsupported > 0)
                        scriptIssues.Add($"Script {sceneId}/{sid} has unsupported nodes: {string.Join(", ", sf.ServerSupport.UnsupportedTypes)}.");
                }
                break;
            case "CheckBuildingStateInArea":
                if (scene == null || (!string.IsNullOrEmpty(cond.AreaId) && scene.FindInteractiveByMissionArea(cond.AreaId) == null &&
                    !scene.Interactives.Any(i => i.EntityDataIdKey == "int_building_area" &&
                        i.Properties.Any(p => p.Key == "area_id" && p.Value?.ValueArray.Any(v => v.ValueString == cond.AreaId) == true))))
                    missing.Add($"Building area '{cond.AreaId}' missing in scene '{sceneId}'.");
                break;
            case "CheckRepairBuilding":
                if (string.IsNullOrEmpty(cond.RepairId))
                    missing.Add($"CheckRepairBuilding '{cond.ConditionId}' missing RepairId.");
                break;
            case "CheckSceneAreaUnlocked":
                if (string.IsNullOrEmpty(cond.SceneId) || string.IsNullOrEmpty(cond.AreaId))
                    missing.Add($"CheckSceneAreaUnlocked '{cond.ConditionId}' missing SceneId/AreaId.");
                break;
            case "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem":
                if (string.IsNullOrEmpty(cond.ItemId) || !tables.Items.ContainsKey(cond.ItemId))
                    missing.Add($"Item '{cond.ItemId}' missing from ItemTable.");
                break;
            case "CheckGuideGroupComplete":
                if (string.IsNullOrEmpty(cond.GuideGroupId))
                    missing.Add($"CheckGuideGroupComplete '{cond.ConditionId}' has empty GuideGroupId.");
                break;
            case "CheckMissionState":
                if (string.IsNullOrEmpty(cond.TargetMissionId) || catalog.Get(cond.TargetMissionId) == null)
                    missing.Add($"TargetMissionId '{cond.TargetMissionId}' missing from catalog.");
                else if (mission.MissionId is "mission_mai_e2m6" or "mission_mai_e2m7")
                    gaps.Add($"Mutual/external gate on '{cond.TargetMissionId}' without incoming main edge.");
                break;
        }

        foreach (var sub in cond.SubConditions)
            InspectConditionTree(sub, fallbackScene, mission, catalog, tables, levels, extra, scriptFacts, dialogIdsOnDisk,
                missing, unsupported, scriptIssues, gaps);
    }

    private static bool DialogExists(string dialogId, HashSet<string> diskIds, ContentSupplementalTables extra) =>
        diskIds.Contains(dialogId) || extra.DialogTrunkPrefixes.Contains(dialogId) || extra.DialogOptionPrefixes.Contains(dialogId);
}
