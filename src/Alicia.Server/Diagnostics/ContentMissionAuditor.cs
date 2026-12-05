using System.Globalization;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

internal static class ContentMissionAuditor
{
    public static (List<AuditEpisodeEntry> Episodes, List<AuditMissionEntry> Missions) Analyze(
        TableAssetsLoader tables,
        ContentSupplementalTables extra,
        IReadOnlyDictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scripts)
    {
        var catalog = tables.Missions;
        var allMissions = catalog.All.ToDictionary(m => m.MissionId, StringComparer.OrdinalIgnoreCase);

        // Index script-to-mission/quest references and dialog-to-script producers.
        var scriptByMission = new Dictionary<string, List<(string Scene, int ScriptId, string Kind)>>(StringComparer.OrdinalIgnoreCase);
        var scriptByDialog = new Dictionary<string, List<(string Scene, int ScriptId)>>(StringComparer.OrdinalIgnoreCase);
        foreach (var sf in scripts.Values)
        {
            foreach (string mid in sf.ReferencedMissions)
                AddToList(scriptByMission, mid, (sf.SceneId, sf.Script.ScriptId, "mission-ref"));
            foreach (string qid in sf.ReferencedQuests)
                if (catalog.GetQuestOwner(qid) is { } owner)
                    AddToList(scriptByMission, owner.MissionId, (sf.SceneId, sf.Script.ScriptId, "quest:" + qid));
            foreach (string dlg in sf.DialogIds)
                AddToList(scriptByDialog, dlg, (sf.SceneId, sf.Script.ScriptId));
        }

        // Index cross-mission references from quest conditions (CheckMissionState / CheckQuestState).
        var outgoingConditionLinks = new Dictionary<string, List<(string TargetMission, string Detail)>>(StringComparer.OrdinalIgnoreCase);
        var incomingConditionLinks = new Dictionary<string, List<(string SourceMission, string Detail)>>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in allMissions.Values)
        {
            foreach (var q in m.Quests)
                foreach (var obj in q.Objectives)
                    CollectConditionMissionRefs(m.MissionId, q.QuestId, obj.Condition, catalog, outgoingConditionLinks, incomingConditionLinks);
        }

        // Step 1: Build MainStoryChain reachability from mission_mai_e0m1 using explicit declared edges only.
        var mainReachable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var mainIncoming = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<string>();
        if (allMissions.ContainsKey("mission_mai_e0m1"))
        {
            mainReachable.Add("mission_mai_e0m1");
            AddLink(mainIncoming, "mission_mai_e0m1", new(ProvenanceTags.Catalog, "bootstrap-start", "episode_mai_0", "episode", "Starter mission in episode_mai_0"));
            queue.Enqueue("mission_mai_e0m1");
        }

        while (queue.Count > 0)
        {
            string curId = queue.Dequeue();
            var cur = allMissions[curId];
            foreach (string nextId in cur.NextMissions)
            {
                if (!allMissions.ContainsKey(nextId)) continue;
                AddLink(mainIncoming, nextId, new(ProvenanceTags.Catalog, "NextMissions", curId, "mission"));
                if (mainReachable.Add(nextId)) queue.Enqueue(nextId);
            }
            if (cur.Route?.NextMissionId is { Length: > 0 } routeNext && allMissions.ContainsKey(routeNext))
            {
                AddLink(mainIncoming, routeNext, new(ProvenanceTags.RouteReconstruction, "Route.NextMissionId", curId, "mission", cur.Route.Provenance));
                if (mainReachable.Add(routeNext)) queue.Enqueue(routeNext);
            }
            // Sequential episode entry with RequirePrev=true inside main episodes (episode_mai_*).
            if (!string.IsNullOrEmpty(cur.EpisodeId) && cur.EpisodeId.StartsWith("episode_mai_", StringComparison.OrdinalIgnoreCase) &&
                !cur.IsLastMission && catalog.GetEpisode(cur.EpisodeId) is { } ep)
            {
                int idx = ep.Missions.FindIndex(e => string.Equals(e.MissionId, curId, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0 && idx + 1 < ep.Missions.Count && ep.Missions[idx + 1].RequirePrev)
                {
                    string epNext = ep.Missions[idx + 1].MissionId;
                    if (allMissions.ContainsKey(epNext))
                    {
                        AddLink(mainIncoming, epNext, new(ProvenanceTags.Catalog, "Episode.RequirePrev", curId, "mission", $"episode={ep.EpisodeId}"));
                        if (mainReachable.Add(epNext)) queue.Enqueue(epNext);
                    }
                }
            }
        }

        // Step 2: Gather all incoming & outgoing provenance links for every mission.
        var missionEntries = new List<AuditMissionEntry>();
        var missionReachabilityMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // First pass computes structural incoming triggers so multi-hop side chains resolve cleanly.
        var incomingByMission = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in allMissions.Values)
        {
            var links = new List<ProvenanceLink>();
            if (mainIncoming.TryGetValue(m.MissionId, out var ml)) links.AddRange(ml);

            foreach (string prev in m.PrevMissions)
                if (!links.Any(l => l.TargetId == prev && l.Relation == "NextMissions"))
                    links.Add(new(ProvenanceTags.Catalog, "PrevMissions", prev, "mission"));

            if (catalog.AcceptanceEvidence.Resolve(m) is { } acc)
                links.Add(new(ProvenanceTags.AcceptanceEvidence, acc.Condition.Type, acc.Condition.TargetId,
                    acc.Condition.Type switch
                    {
                        "CheckQuestState" => "quest",
                        "CheckUnlockTech" => "technology",
                        _ => "mission"
                    }, $"AcceptMode={acc.AcceptMode}"));

            if (extra.BlocMissions.Contains(m.MissionId))
                links.Add(new(ProvenanceTags.Table, "Bloc.blocMissionTable", m.MissionId, "bloc-board", "Available via Bloc mission terminal"));

            if (string.Equals(tables.FactoryConst.WorkshopUpgradeMissionId, m.MissionId, StringComparison.OrdinalIgnoreCase))
                links.Add(new(ProvenanceTags.Table, "FactoryConst.workshopUpgradeMissionId", "FactoryConst", "table"));

            if (tables.Dungeons.Values.FirstOrDefault(d => d.UnlockConditions.Any(c =>
                    c.UnlockType == "CompleteMission" && string.Equals(c.UnlockArg, m.MissionId, StringComparison.OrdinalIgnoreCase))) != null)
            {
                // Mission unlocks dungeons, noted in outgoing; check if DungeonTable triggers mission? Not currently.
            }

            if (incomingConditionLinks.TryGetValue(m.MissionId, out var condIn))
                foreach (var (src, detail) in condIn)
                    links.Add(new(ProvenanceTags.Catalog, "RequiredByCondition", src, "mission", detail));

            if (outgoingConditionLinks.TryGetValue(m.MissionId, out var condOut))
                foreach (var (tgt, detail) in condOut)
                    if (allMissions.ContainsKey(tgt))
                        links.Add(new(ProvenanceTags.Catalog, "WaitsOnCondition", tgt, "mission", detail));

            if (scriptByMission.TryGetValue(m.MissionId, out var sRefs))
                foreach (var (sc, sid, kind) in sRefs.Distinct())
                    links.Add(new(ProvenanceTags.LevelData, "ScriptReference", $"{sc}/{sid}", "script", kind));

            foreach (var q in m.Quests)
            {
                foreach (var o in q.Objectives)
                {
                    if (!string.IsNullOrEmpty(o.Condition?.DialogId) && scriptByDialog.TryGetValue(o.Condition.DialogId, out var dScripts))
                        foreach (var (sc, sid) in dScripts.Distinct())
                            links.Add(new(ProvenanceTags.LevelData, "StartDialogAction", $"{sc}/{sid}", "script", $"dialog={o.Condition.DialogId}"));
                }
            }

            if (!string.IsNullOrEmpty(m.EpisodeId) && catalog.GetEpisode(m.EpisodeId) is { } epObj)
            {
                int idx = epObj.Missions.FindIndex(x => string.Equals(x.MissionId, m.MissionId, StringComparison.OrdinalIgnoreCase));
                if (idx > 0 && epObj.Missions[idx].RequirePrev)
                {
                    string prevEpMission = epObj.Missions[idx - 1].MissionId;
                    if (!links.Any(l => l.TargetId == prevEpMission))
                        links.Add(new(ProvenanceTags.Catalog, "Episode.RequirePrev", prevEpMission, "mission", $"episode={epObj.EpisodeId}"));
                }
            }

            incomingByMission[m.MissionId] = DeduplicateLinks(links);
        }

        // Propagate reachability: MainStoryChain -> LinkedSideOrBranch (if has valid incoming trigger from active/side/bloc/acceptance/script/episode-chain).
        foreach (string id in mainReachable) missionReachabilityMap[id] = ContentReachability.MainStoryChain;

        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (var m in allMissions.Values)
            {
                if (missionReachabilityMap.ContainsKey(m.MissionId)) continue;
                bool isLegacyEpisode = m.EpisodeId is "episode_0" or "episode_1" or "episode_2" or "episode_temp" || string.IsNullOrEmpty(m.EpisodeId);
                if (isLegacyEpisode) continue;

                var links = incomingByMission[m.MissionId];
                bool hasLiveIncoming = links.Any(l =>
                    l.SourceTag == ProvenanceTags.AcceptanceEvidence ||
                    l.SourceTag == ProvenanceTags.Table ||
                    (l.SourceTag == ProvenanceTags.LevelData && l.Relation is "ScriptReference" or "StartDialogAction") ||
                    (l.TargetKind == "mission" && missionReachabilityMap.ContainsKey(l.TargetId) &&
                     l.Relation is "PrevMissions" or "NextMissions" or "Episode.RequirePrev" or "WaitsOnCondition"));

                if (hasLiveIncoming)
                {
                    missionReachabilityMap[m.MissionId] = ContentReachability.LinkedSideOrBranch;
                    changed = true;
                }
            }
        }

        foreach (var m in allMissions.Values.OrderBy(x => x.MissionId, StringComparer.Ordinal))
        {
            string reachability = missionReachabilityMap.GetValueOrDefault(m.MissionId, ContentReachability.OrphanedOrCut);
            var incoming = incomingByMission[m.MissionId];
            string? note = null;
            if (m.MissionId is "mission_mai_e2m6" or "mission_mai_e2m7" or "mission_mai_e2m8")
            {
                note = reachability == ContentReachability.OrphanedOrCut
                    ? $"In episode_mai_2 (EndMissionId=mission_mai_e2m8), mutual CheckMissionState e2m6<->e2m7, no declared edge from e2m9 in catalog; {ProvenanceTags.Orphaned}"
                    : "In episode_mai_2 with script/condition links, but no declared NextMissions edge from e2m9 in missions_catalog.json";
            }
            else if (reachability == ContentReachability.OrphanedOrCut)
            {
                note = m.EpisodeId is "episode_0" or "episode_1" or "episode_2" or "episode_temp"
                    ? $"Legacy/alternate episode '{m.EpisodeId}'; {ProvenanceTags.Orphaned}"
                    : string.IsNullOrEmpty(m.EpisodeId)
                        ? $"Not in any episode; {ProvenanceTags.Orphaned}"
                        : ProvenanceTags.Orphaned;
            }

            var questSummaries = new List<AuditQuestSummary>();
            var outgoing = new List<ProvenanceLink>();
            if (!string.IsNullOrEmpty(m.SceneId))
                outgoing.Add(new(ProvenanceTags.Catalog, "SceneId", m.SceneId, "scene"));
            if (!string.IsNullOrEmpty(m.RewardId))
                outgoing.Add(new(ProvenanceTags.Catalog, "RewardId", m.RewardId, "reward"));
            foreach (string next in m.NextMissions)
                outgoing.Add(new(ProvenanceTags.Catalog, "NextMissions", next, "mission"));
            if (m.Route?.NextMissionId is { Length: > 0 } rn)
                outgoing.Add(new(ProvenanceTags.RouteReconstruction, "Route.NextMissionId", rn, "mission"));
            if (scriptByMission.TryGetValue(m.MissionId, out var mScripts))
                foreach (var (sc, sid, kind) in mScripts.Distinct())
                    outgoing.Add(new(ProvenanceTags.LevelData, "Script", $"{sc}/{sid}", "script", kind));
            foreach (var d in tables.Dungeons.Values.Where(d => d.UnlockConditions.Any(c =>
                         c.UnlockType == "CompleteMission" && string.Equals(c.UnlockArg, m.MissionId, StringComparison.OrdinalIgnoreCase))))
                outgoing.Add(new(ProvenanceTags.Table, "UnlocksDungeon", d.DungeonId, "dungeon"));

            foreach (var q in m.Quests)
            {
                var dlgs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var sids = new HashSet<int>();
                var npcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var eids = new HashSet<ulong>();
                var guides = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var items = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var prereqs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (!string.IsNullOrEmpty(q.CompletionDialogId)) dlgs.Add(q.CompletionDialogId);
                if (!string.IsNullOrEmpty(q.LevelId)) outgoing.Add(new(ProvenanceTags.Catalog, "Quest.LevelId", q.LevelId, "scene", q.QuestId));
                if (!string.IsNullOrEmpty(q.MissionAreaLevelId)) outgoing.Add(new(ProvenanceTags.Catalog, "Quest.MissionAreaLevelId", q.MissionAreaLevelId, "scene", q.QuestId));
                if (!string.IsNullOrEmpty(q.RewardId)) outgoing.Add(new(ProvenanceTags.Catalog, "Quest.RewardId", q.RewardId, "reward", q.QuestId));
                foreach (string ch in q.CharacterRewardIds) outgoing.Add(new(ProvenanceTags.Catalog, "CharacterReward", ch, "character", q.QuestId));
                foreach (ulong eid in q.RequiredEnemyIds) eids.Add(eid);

                foreach (var o in q.Objectives)
                {
                    CollectQuestAssets(o.Condition, dlgs, sids, eids, guides, items, prereqs);
                    foreach (var tr in o.Tracking)
                    {
                        if (!string.IsNullOrEmpty(tr.NpcId)) npcs.Add(tr.NpcId);
                        if (tr.EntityId > 0) eids.Add(tr.EntityId);
                    }
                }
                foreach (var g in tables.Guides.QuestTriggers.Where(gt => string.Equals(gt.QuestId, q.QuestId, StringComparison.OrdinalIgnoreCase)))
                    guides.Add(g.GuideGroupId);

                foreach (string d in dlgs) outgoing.Add(new(ProvenanceTags.Catalog, "Dialog", d, "dialog", q.QuestId));
                foreach (string n in npcs) outgoing.Add(new(ProvenanceTags.Catalog, "TrackingNpc", n, "npc", q.QuestId));
                foreach (int s in sids) outgoing.Add(new(ProvenanceTags.Catalog, "ConditionScript", $"{q.LevelId ?? m.SceneId ?? "?"}/{s}", "script", q.QuestId));

                questSummaries.Add(new(
                    q.QuestId, q.LevelId, q.EnterMissionAreaId, q.MissionAreaLevelId, q.CompletionDialogId, q.RewardId,
                    q.Hidden, q.Optional,
                    dlgs.Order(StringComparer.Ordinal).ToList(),
                    sids.Order().ToList(),
                    npcs.Order(StringComparer.Ordinal).ToList(),
                    eids.Order().ToList(),
                    guides.Order(StringComparer.Ordinal).ToList(),
                    items.Order(StringComparer.Ordinal).ToList(),
                    q.CharacterRewardIds.ToList(),
                    prereqs.Order(StringComparer.Ordinal).ToList()));
            }

            string display = extra.ResolveName(m.NameKey, m.MissionId);
            missionEntries.Add(new AuditMissionEntry(
                m.MissionId, m.EpisodeId, display, m.SceneId, m.MissionType, m.AcceptMode,
                m.RequirePrev, m.IsLastMission, reachability, note,
                incoming, DeduplicateLinks(outgoing), questSummaries,
                extra.GetLuaMentions(m.MissionId)));
        }

        var episodeEntries = new List<AuditEpisodeEntry>();
        foreach (var ep in catalog.AllEpisodes.OrderBy(e => e.EpisodeId, StringComparer.Ordinal))
        {
            var epMissions = ep.Missions.Select(x => x.MissionId).ToList();
            var epLinks = epMissions
                .Where(id => incomingByMission.ContainsKey(id))
                .SelectMany(id => incomingByMission[id])
                .Where(l => l.TargetKind != "mission" || !epMissions.Contains(l.TargetId, StringComparer.OrdinalIgnoreCase))
                .Distinct().Take(12).ToList();

            string epReach = epMissions.Any(id => missionReachabilityMap.GetValueOrDefault(id) == ContentReachability.MainStoryChain)
                ? ContentReachability.MainStoryChain
                : epMissions.Any(id => missionReachabilityMap.GetValueOrDefault(id) == ContentReachability.LinkedSideOrBranch)
                    ? ContentReachability.LinkedSideOrBranch
                    : ContentReachability.OrphanedOrCut;

            string? epNote = epReach == ContentReachability.OrphanedOrCut ? ProvenanceTags.Orphaned : null;
            episodeEntries.Add(new AuditEpisodeEntry(
                ep.EpisodeId, ep.Type, ep.SortId, ep.EndMode, ep.EndMissionId, epReach, epMissions, epLinks, epNote));
        }

        return (episodeEntries, missionEntries);
    }

    private static void CollectConditionMissionRefs(
        string sourceMission, string sourceQuest, ConditionDefinition? c, MissionConfigLoader catalog,
        Dictionary<string, List<(string, string)>> outgoing, Dictionary<string, List<(string, string)>> incoming)
    {
        if (c == null) return;
        if (!string.IsNullOrEmpty(c.TargetMissionId) &&
            !string.Equals(c.TargetMissionId, sourceMission, StringComparison.OrdinalIgnoreCase))
        {
            AddToList(outgoing, sourceMission, (c.TargetMissionId, $"{sourceQuest}: {c.Type} state={c.TargetInt}"));
            AddToList(incoming, c.TargetMissionId, (sourceMission, $"{sourceQuest}: {c.Type} state={c.TargetInt}"));
        }
        if (!string.IsNullOrEmpty(c.TargetQuestId) &&
            catalog.GetQuestOwner(c.TargetQuestId) is { } owner &&
            !string.Equals(owner.MissionId, sourceMission, StringComparison.OrdinalIgnoreCase))
        {
            AddToList(outgoing, sourceMission, (owner.MissionId, $"{sourceQuest}: {c.Type}({c.TargetQuestId})"));
            AddToList(incoming, owner.MissionId, (sourceMission, $"{sourceQuest}: {c.Type}({c.TargetQuestId})"));
        }
        foreach (var sub in c.SubConditions)
            CollectConditionMissionRefs(sourceMission, sourceQuest, sub, catalog, outgoing, incoming);
    }

    private static List<ProvenanceLink> DeduplicateLinks(List<ProvenanceLink> links)
    {
        return links
            .GroupBy(l => (l.SourceTag, l.Relation, l.TargetKind, l.TargetId))
            .Select(g =>
            {
                var first = g.First();
                var details = g.Select(x => x.Detail).Where(d => !string.IsNullOrEmpty(d)).Distinct(StringComparer.Ordinal).ToList();
                string merged = details.Count switch
                {
                    0 => "",
                    1 => details[0],
                    _ => $"{details[0]} (+{details.Count - 1} more)"
                };
                return first with { Detail = merged };
            })
            .ToList();
    }

    private static void CollectQuestAssets(
        ConditionDefinition? c, HashSet<string> dlgs, HashSet<int> sids, HashSet<ulong> eids,
        HashSet<string> guides, HashSet<string> items, HashSet<string> prereqs)
    {
        if (c == null) return;
        if (!string.IsNullOrEmpty(c.DialogId)) dlgs.Add(c.DialogId);
        if (c.ScriptId is int sid) sids.Add(sid);
        if (c.TargetId is int tid && tid > 0) eids.Add((ulong)tid);
        foreach (int id in c.TargetIds) if (id > 0) eids.Add((ulong)id);
        if (!string.IsNullOrEmpty(c.GuideGroupId)) guides.Add(c.GuideGroupId);
        if (!string.IsNullOrEmpty(c.ItemId)) items.Add(c.ItemId);
        if (!string.IsNullOrEmpty(c.TargetMissionId)) prereqs.Add(c.TargetMissionId);
        if (!string.IsNullOrEmpty(c.TargetQuestId)) prereqs.Add(c.TargetQuestId);
        foreach (var sub in c.SubConditions)
            CollectQuestAssets(sub, dlgs, sids, eids, guides, items, prereqs);
    }

    private static void AddToList<T>(Dictionary<string, List<T>> map, string key, T item)
    {
        if (!map.TryGetValue(key, out var list)) map[key] = list = [];
        list.Add(item);
    }

    private static void AddLink(Dictionary<string, List<ProvenanceLink>> map, string key, ProvenanceLink link) =>
        AddToList(map, key, link);
}
