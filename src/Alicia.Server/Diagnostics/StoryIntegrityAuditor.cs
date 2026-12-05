using System.Security.Cryptography;
using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public static class StoryIntegrityAuditor
{
    public static StoryIntegrityReport Build(string assetsRoot, string startMissionId = MissionManager.PrologueMissionId)
    {
        string fullRoot = Path.GetFullPath(assetsRoot);
        var (_, tables, levels, extra) = ContentAuditBuilder.BuildWithContext(fullRoot);
        var scriptFacts = ContentScriptExtractor.ExtractAll(levels);
        var catalog = tables.Missions;
        string catalogPath = Path.Combine(fullRoot, "config", "missions_catalog.json");
        string catalogSha = File.Exists(catalogPath) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(catalogPath))) : string.Empty;

        var originalIndex = LoadOriginalIndex(fullRoot);
        string? originalSourceDir = ResolveOriginalMissionSourceDir(fullRoot);
        var dialogIdsOnDisk = LoadDialogIdsOnDisk(fullRoot);
        var findings = new List<StoryCriticalFinding>();

        var (chain, gapIds) = BuildMainChain(catalog, startMissionId);
        var missionEntries = new List<StoryMissionAuditEntry>();
        int totalQuests = 0, reviewedRoutes = 0, orderDisagreements = 0, autoSkipQuests = 0, autoCloseQuests = 0, softlockQuests = 0, reconstructedSteps = 0;

        for (int i = 0; i < chain.Count; i++)
        {
            var (mission, inEdge, outEdge) = chain[i];
            var entry = AuditMission(i, mission, "Reachable", inEdge, outEdge, catalog, tables, levels, extra,
                scriptFacts, originalIndex, originalSourceDir, dialogIdsOnDisk, findings);
            missionEntries.Add(entry);
            Accumulate(entry);
        }

        var gapEntries = new List<StoryMissionAuditEntry>();
        foreach (string gapId in gapIds)
        {
            var mission = catalog.Get(gapId);
            if (mission == null) continue;
            var inEdge = new StoryTransitionEdge("(unlinked)", gapId, StoryProvenanceTags.MissingEdge, "MissingIncomingEdge",
                $"In episode '{mission.EpisodeId}' with no incoming edge from reachable chain.");
            var outEdge = ResolveOutgoingEdge(mission, catalog);
            var entry = AuditMission(-1, mission, "GapUnlinked", inEdge, outEdge, catalog, tables, levels, extra,
                scriptFacts, originalIndex, originalSourceDir, dialogIdsOnDisk, findings);
            gapEntries.Add(entry);
            findings.Add(new(StoryRiskSeverity.High, "MissingEdge", mission.MissionId, null,
                $"Unlinked episode mission '{mission.MissionId}'",
                $"Present in '{mission.EpisodeId}' (EndMissionId={catalog.GetEpisode(mission.EpisodeId ?? "")?.EndMissionId}) without a declared incoming transition from the main chain."));
            Accumulate(entry);
        }

        return new StoryIntegrityReport
        {
            AssetsRoot = fullRoot,
            StartMissionId = startMissionId,
            CatalogSha256 = catalogSha,
            HasOriginalIndex = originalIndex.Count > 0,
            HasOriginalMissionExports = originalSourceDir != null,
            Summary = new(missionEntries.Count, gapEntries.Count, totalQuests, reviewedRoutes, orderDisagreements,
                autoSkipQuests, autoCloseQuests, softlockQuests, reconstructedSteps, findings.Count),
            Missions = missionEntries,
            GapMissions = gapEntries,
            CriticalFindings = findings
        };

        void Accumulate(StoryMissionAuditEntry entry)
        {
            totalQuests += entry.Quests.Count;
            if (entry.RoutingMode == "ReviewedRoute") reviewedRoutes++;
            if (entry.Sequence.HasOrderDisagreement) orderDisagreements++;
            autoSkipQuests += entry.AutoSkipRiskCount;
            autoCloseQuests += entry.Quests.Count(q => q.AutoSkip.PotentialAutoCloseOnAcceptOrReconcile);
            softlockQuests += entry.SoftlockRiskCount;
            reconstructedSteps += entry.Quests.Count(q => q.ReconstructionMarkers.Count > 0);
        }
    }

    private static (List<(MissionDefinition Mission, StoryTransitionEdge? In, StoryTransitionEdge? Out)> Chain, List<string> Gaps)
        BuildMainChain(MissionConfigLoader catalog, string startMissionId)
    {
        var chain = new List<(MissionDefinition, StoryTransitionEdge?, StoryTransitionEdge?)>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var reachedEpisodes = new List<string>();
        var current = catalog.Get(startMissionId);
        StoryTransitionEdge? incoming = current != null
            ? new("episode_mai_0", current.MissionId, StoryProvenanceTags.Catalog, "bootstrap-start", "Starter entry")
            : null;

        while (current != null && visited.Add(current.MissionId))
        {
            if (!string.IsNullOrEmpty(current.EpisodeId) && !reachedEpisodes.Contains(current.EpisodeId, StringComparer.OrdinalIgnoreCase))
                reachedEpisodes.Add(current.EpisodeId);

            var outEdge = ResolveOutgoingEdge(current, catalog);
            chain.Add((current, incoming, outEdge));
            if (outEdge.ToMissionId == null) break;
            incoming = outEdge;
            current = catalog.Get(outEdge.ToMissionId);
        }

        var gaps = new List<string>();
        foreach (string epId in reachedEpisodes.Where(e => e.StartsWith("episode_mai_", StringComparison.OrdinalIgnoreCase)))
        {
            if (catalog.GetEpisode(epId) is not { } ep) continue;
            foreach (var m in ep.Missions)
                if (!visited.Contains(m.MissionId) && !gaps.Contains(m.MissionId, StringComparer.OrdinalIgnoreCase))
                    gaps.Add(m.MissionId);
        }
        return (chain, gaps);
    }

    private static StoryTransitionEdge ResolveOutgoingEdge(MissionDefinition mission, MissionConfigLoader catalog)
    {
        if (mission.Route?.NextMissionId is { Length: > 0 } reviewedNext && catalog.Get(reviewedNext) != null)
            return new(mission.MissionId, reviewedNext, StoryProvenanceTags.RouteReconstruction, "Route.NextMissionId", mission.Route.Provenance);

        foreach (string candidate in mission.NextMissions)
            if (catalog.Get(candidate) != null)
                return new(mission.MissionId, candidate, StoryProvenanceTags.Catalog, "NextMissions", "");

        if (!string.IsNullOrEmpty(mission.EpisodeId) && !mission.IsLastMission && catalog.GetEpisode(mission.EpisodeId) is { } ep)
        {
            int idx = ep.Missions.FindIndex(m => string.Equals(m.MissionId, mission.MissionId, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && idx + 1 < ep.Missions.Count && catalog.Get(ep.Missions[idx + 1].MissionId) != null)
            {
                var nextEntry = ep.Missions[idx + 1];
                return new(mission.MissionId, nextEntry.MissionId, StoryProvenanceTags.Catalog,
                    nextEntry.RequirePrev ? "Episode.RequirePrev" : "Episode.Order", $"episode={ep.EpisodeId}");
            }
        }

        return new(mission.MissionId, null, StoryProvenanceTags.MissingEdge, "MissingNextEdge",
            $"No NextMissions, Route.NextMissionId, or non-terminal Episode successor (IsLastMission={mission.IsLastMission}).");
    }

    private static StoryMissionAuditEntry AuditMission(
        int chainIndex, MissionDefinition mission, string chainStatus,
        StoryTransitionEdge? inEdge, StoryTransitionEdge? outEdge,
        MissionConfigLoader catalog, TableAssetsLoader tables, LevelDataLoader levels,
        ContentSupplementalTables extra, IReadOnlyDictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scriptFacts,
        IReadOnlyList<(string Key, string Owner)> originalIndex, string? originalSourceDir,
        HashSet<string> dialogIdsOnDisk, List<StoryCriticalFinding> findings)
    {
        var sequence = CompareSequence(mission, originalIndex, originalSourceDir);
        if (sequence.HasOrderDisagreement)
        {
            findings.Add(new(StoryRiskSeverity.Medium, "OrderContradiction", mission.MissionId, null,
                $"Visible quest order contradiction in '{mission.MissionId}'",
                sequence.Note ?? "Catalog storage order disagrees with original index/dictionary order."));
        }

        if (chainStatus == "Reachable" && outEdge?.Provenance == StoryProvenanceTags.MissingEdge)
        {
            string epEnd = catalog.GetEpisode(mission.EpisodeId ?? "")?.EndMissionId ?? "";
            findings.Add(new(StoryRiskSeverity.High, "MissingEdge", mission.MissionId, null,
                $"Main story chain terminates at '{mission.MissionId}' without outgoing link",
                string.IsNullOrEmpty(epEnd) || string.Equals(epEnd, mission.MissionId, StringComparison.OrdinalIgnoreCase)
                    ? outEdge.Detail
                    : $"{outEdge.Detail} Episode '{mission.EpisodeId}' declares EndMissionId='{epEnd}'."));
        }

        var progression = mission.ProgressionQuests;
        int terminalIdx = ResolveTerminalIndex(mission, catalog);
        var arrival = catalog.ArrivalEvidence.Entries.FirstOrDefault(e => e.MissionId == mission.MissionId);
        var missionMarkers = new HashSet<string>(StringComparer.Ordinal);
        if (mission.Route != null) missionMarkers.Add("mission-routes.json");
        if (arrival != null) missionMarkers.Add("mission-arrival-evidence.json");
        if (catalog.TravelStages.Any(t => t.MissionId == mission.MissionId)) missionMarkers.Add("TravelStage");

        var questEntries = new List<StoryQuestAuditEntry>();
        for (int idx = 0; idx < mission.Quests.Count; idx++)
        {
            var q = mission.Quests[idx];
            int progIdx = progression.FindIndex(x => x.QuestId == q.QuestId);
            string placement = ResolvePlacement(mission, q, idx, terminalIdx, arrival);
            var qMarkers = CollectQuestReconstructionMarkers(mission, q, catalog, arrival);
            foreach (string m in qMarkers) missionMarkers.Add(m);

            var autoSkip = StoryIntegrityChecks.AssessAutoSkip(mission, q, placement, catalog, arrival);
            var softlock = StoryIntegrityChecks.AssessSoftlock(mission, q, placement, outEdge, catalog, tables, levels, extra, scriptFacts, dialogIdsOnDisk);
            var condTypes = q.Objectives.SelectMany(o => CollectConditionTypes(o.Condition)).Distinct(StringComparer.Ordinal).ToList();

            questEntries.Add(new(
                q.QuestId, progIdx, placement, q.LevelId ?? q.MissionAreaLevelId ?? mission.SceneId,
                q.Hidden, q.Optional, q.AutoSucceed, q.TriggerReason, q.EnterMissionAreaId, q.CompletionDialogId,
                q.Objectives.Count, condTypes, qMarkers, autoSkip, softlock));

            if (autoSkip.RiskLevel is StoryRiskSeverity.High or StoryRiskSeverity.Medium)
                findings.Add(new(autoSkip.RiskLevel, "AutoSkipRisk", mission.MissionId, q.QuestId,
                    $"Auto-skip / auto-close risk on '{q.QuestId}' ({autoSkip.AutoCloseMechanism ?? "zero-objectives"})",
                    string.Join("; ", autoSkip.Reasons)));

            if (softlock.RiskLevel is StoryRiskSeverity.High or StoryRiskSeverity.Medium)
                findings.Add(new(softlock.RiskLevel, "SoftlockRisk", mission.MissionId, q.QuestId,
                    $"Softlock / missing-producer risk on '{q.QuestId}'",
                    string.Join("; ", softlock.Reasons)));
        }

        return new StoryMissionAuditEntry(
            chainIndex, mission.MissionId, extra.ResolveName(mission.NameKey, mission.MissionId),
            mission.EpisodeId, mission.SceneId, chainStatus,
            mission.Route != null ? "ReviewedRoute" : "CatalogFallback",
            inEdge, outEdge, sequence,
            missionMarkers.Order(StringComparer.Ordinal).ToList(),
            questEntries,
            questEntries.Count(q => q.AutoSkip.RiskLevel != StoryRiskSeverity.None),
            questEntries.Count(q => q.Softlock.RiskLevel != StoryRiskSeverity.None));
    }

    private static StorySequenceComparison CompareSequence(
        MissionDefinition mission, IReadOnlyList<(string Key, string Owner)> originalIndex, string? originalSourceDir)
    {
        var visibleSet = mission.Quests.Where(q => !q.Hidden).Select(q => q.QuestId).ToHashSet(StringComparer.Ordinal);
        var catalogVisible = mission.Quests.Where(q => !q.Hidden).Select(q => q.QuestId).ToList();
        var progVisible = mission.ProgressionQuests.Where(q => !q.Hidden).Select(q => q.QuestId).ToList();
        var indexVisible = originalIndex
            .Where(e => string.Equals(e.Owner, mission.MissionId, StringComparison.OrdinalIgnoreCase) && visibleSet.Contains(e.Key))
            .Select(e => e.Key).ToList();

        List<string> dictVisible = [];
        bool hasOrigFile = false;
        if (originalSourceDir != null)
        {
            string path = Path.Combine(originalSourceDir, mission.MissionId + ".json");
            if (File.Exists(path))
            {
                hasOrigFile = true;
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(path));
                    if (doc.RootElement.TryGetProperty("questDic", out var qd) &&
                        qd.TryGetProperty("_keyData", out var keys) && keys.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in keys.EnumerateArray())
                            if (el.GetString() is { Length: > 0 } qid && visibleSet.Contains(qid))
                                dictVisible.Add(qid);
                    }
                }
                catch (JsonException) { }
            }
        }

        bool idxDisagrees = originalIndex.Count > 0 && !catalogVisible.SequenceEqual(indexVisible, StringComparer.Ordinal);
        bool dictDisagrees = hasOrigFile && dictVisible.Count > 0 && !catalogVisible.SequenceEqual(dictVisible, StringComparer.Ordinal);
        bool disagrees = idxDisagrees || dictDisagrees;
        string? note = disagrees
            ? $"Route={(mission.Route != null ? "ReviewedRoute" : "CatalogFallback")}; IndexDisagrees={idxDisagrees}; DictDisagrees={dictDisagrees}"
            : null;

        return new(originalIndex.Count > 0, hasOrigFile, disagrees, catalogVisible, progVisible, indexVisible, dictVisible, note);
    }

    private static List<string> CollectQuestReconstructionMarkers(
        MissionDefinition mission, QuestDefinition q, MissionConfigLoader catalog, MissionArrivalEvidence.Entry? arrival)
    {
        var markers = new List<string>();
        if (mission.Route != null) markers.Add("mission-routes.json");
        if (!string.IsNullOrEmpty(mission.SceneId) && catalog.EntryEvidence.IsVerified(q.QuestId, mission.SceneId, mission))
            markers.Add($"{StoryProvenanceTags.EntryEvidence} mission-entry-evidence.json");
        if (catalog.DialogEvidence.Resolve(mission, q, mission.SceneId) != null) markers.Add("mission-dialog-evidence.json");
        if (arrival?.TerminalQuestId == q.QuestId) markers.Add("mission-arrival-evidence.json");
        if (!string.IsNullOrEmpty(mission.SceneId) && MissionPresentationStages.IsVerified(q.QuestId, mission.SceneId))
            markers.Add("MissionPresentationStages");
        if (catalog.TravelStages.Any(t => t.WaitingQuestId == q.QuestId)) markers.Add("TravelStage");
        if (q.QuestId == "mission_mai_e0m1_q#17") markers.Add("ReconcileSceneTransition");
        if (q.QuestId == "mission_mai_e2m2_q#7") markers.Add("EnemyDeathPropertyService");
        if (q.QuestId == "mission_mai_e2m5_q#085") markers.Add("BarrierVisibilityProjection");
        if (q.QuestId == "mission_mai_e2m5_q#14") markers.Add("QuestActorStartupService");
        if (q.QuestId == "mission_mai_e2m5_q#17") markers.Add("ConsoleDoorStateService");
        return markers;
    }

    private static string ResolvePlacement(
        MissionDefinition mission, QuestDefinition q, int rawIdx, int terminalIdx, MissionArrivalEvidence.Entry? arrival)
    {
        if (mission.Route != null) return mission.Route.IsMain(q.QuestId) ? "Main" : "Branch";
        if (arrival?.LegacyPostTerminalQuestIds.Contains(q.QuestId) == true) return "LegacyAfterTerminal";
        if (terminalIdx >= 0 && rawIdx > terminalIdx) return "LegacyAfterTerminal";
        return q.Hidden ? "Branch" : "Main";
    }

    private static int ResolveTerminalIndex(MissionDefinition mission, MissionConfigLoader catalog)
    {
        if (!string.IsNullOrEmpty(mission.CompletionQuestId))
            return mission.Quests.FindIndex(q => q.QuestId == mission.CompletionQuestId);
        var arr = catalog.ArrivalEvidence.Entries.FirstOrDefault(e => e.MissionId == mission.MissionId);
        return arr != null ? mission.Quests.FindIndex(q => q.QuestId == arr.TerminalQuestId) : -1;
    }

    private static IEnumerable<string> CollectConditionTypes(ConditionDefinition? c)
    {
        if (c == null) yield break;
        yield return c.Type;
        foreach (var sub in c.SubConditions)
            foreach (string t in CollectConditionTypes(sub)) yield return t;
    }

    private static HashSet<string> LoadDialogIdsOnDisk(string assetsRoot)
    {
        string dir = Path.Combine(assetsRoot, "config", "dialog");
        return Directory.Exists(dir)
            ? Directory.EnumerateFiles(dir, "*.json").Select(Path.GetFileNameWithoutExtension).OfType<string>()
                .ToHashSet(StringComparer.OrdinalIgnoreCase)
            : new(StringComparer.OrdinalIgnoreCase);
    }

    private static List<(string Key, string Owner)> LoadOriginalIndex(string assetsRoot)
    {
        string idxPath = Path.Combine(assetsRoot, "tables", "Index.json");
        if (File.Exists(idxPath))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(idxPath));
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
                return doc.RootElement.EnumerateObject()
                    .Select(p => (p.Name, p.Value.GetString() ?? ""))
                    .ToList();
        }
        string? repoDir = Directory.GetParent(assetsRoot)?.FullName;
        string wrapperPath = repoDir == null ? "" : Path.Combine(repoDir, "docs", "audits", "mission-sequence", "original-mission-index-textasset.json");
        if (File.Exists(wrapperPath))
        {
            using var wrap = JsonDocument.Parse(File.ReadAllText(wrapperPath));
            if (wrap.RootElement.TryGetProperty("m_Script", out var ms) && ms.GetString() is { Length: > 0 } inner)
            {
                using var doc = JsonDocument.Parse(inner);
                return doc.RootElement.EnumerateObject().Select(p => (p.Name, p.Value.GetString() ?? "")).ToList();
            }
        }
        return [];
    }

    private static string? ResolveOriginalMissionSourceDir(string assetsRoot)
    {
        string? repoDir = Directory.GetParent(assetsRoot)?.FullName;
        if (repoDir == null) return null;
        string candidate = Path.Combine(repoDir, "docs", "audits", "mission-entries", "source");
        return Directory.Exists(candidate) ? candidate : null;
    }
}
