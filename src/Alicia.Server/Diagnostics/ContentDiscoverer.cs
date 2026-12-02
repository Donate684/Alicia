using System.Globalization;
using System.Text;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

public sealed record DiscoverTreeNode(int Level, string ProvenanceTag, string Relation, string NodeKind, string NodeId, string Detail);

public sealed record DiscoverMatch(
    string Kind,
    string Id,
    string Reachability,
    string DisplayName,
    string? SceneId,
    string? Coordinates,
    string? StatusNote,
    IReadOnlyList<DiscoverTreeNode> TriggeredBy,
    IReadOnlyList<DiscoverTreeNode> Triggers,
    AuditScriptSupportSummary? ServerSupport,
    IReadOnlyList<string> LuaMentions);

public static class ContentDiscoverer
{
    public static IReadOnlyList<DiscoverMatch> Discover(string assetsRoot, string query, int depth = 2)
    {
        var (report, _, levels, extra) = ContentAuditBuilder.BuildWithContext(assetsRoot);
        return DiscoverInternal(report, levels, extra, query, depth);
    }

    public static IReadOnlyList<DiscoverMatch> Discover(ContentAuditReport report, string query, int depth = 2) =>
        DiscoverInternal(report, null, null, query, depth);

    private static List<DiscoverMatch> DiscoverInternal(
        ContentAuditReport report,
        LevelDataLoader? levels,
        ContentSupplementalTables? extra,
        string query,
        int depth)
    {
        int maxDepth = Math.Clamp(depth, 1, 4);
        string q = query.Trim();
        if (string.IsNullOrEmpty(q)) return [];

        var missionById = report.Missions.ToDictionary(m => m.MissionId, StringComparer.OrdinalIgnoreCase);
        var episodeById = report.Episodes.ToDictionary(e => e.EpisodeId, StringComparer.OrdinalIgnoreCase);
        var sceneById = report.Scenes.ToDictionary(s => s.SceneId, StringComparer.OrdinalIgnoreCase);
        var dungeonById = report.Dungeons.ToDictionary(d => d.DungeonId, StringComparer.OrdinalIgnoreCase);
        var dialogById = report.Dialogs.ToDictionary(d => d.DialogId, StringComparer.OrdinalIgnoreCase);
        var scriptByKey = report.Scripts.ToDictionary(s => $"{s.SceneId}/{s.ScriptId}", StringComparer.OrdinalIgnoreCase);
        var tableEntries = report.AllTableEntries.Count > 0 ? report.AllTableEntries : report.UnreferencedTableEntries;

        var entityScriptActions = new Dictionary<(string Scene, ulong EntityId), List<(AuditScriptEntry Script, string Relation)>>();
        foreach (var sc in report.Scripts)
        {
            foreach (ulong id in sc.ShowEntities) AddEntityRef(entityScriptActions, sc.SceneId, id, (sc, "ShowEntity"));
            foreach (ulong id in sc.ResetEntities) AddEntityRef(entityScriptActions, sc.SceneId, id, (sc, "ResetEntity"));
            foreach (ulong id in sc.HideEntities) AddEntityRef(entityScriptActions, sc.SceneId, id, (sc, "HideEntity"));
        }
        var entityMissionRefs = new Dictionary<(string Scene, ulong EntityId), List<(AuditMissionEntry Mission, string QuestId)>>();
        foreach (var m in report.Missions)
        {
            foreach (var quest in m.Quests)
            {
                string qScene = quest.LevelId ?? quest.MissionAreaLevelId ?? m.SceneId ?? "";
                if (string.IsNullOrEmpty(qScene)) continue;
                foreach (ulong id in quest.EntityIds) AddEntityRef(entityMissionRefs, qScene, id, (m, quest.QuestId));
            }
        }
        var npcDialogRefs = new Dictionary<string, List<AuditDialogEntry>>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in report.Dialogs)
            foreach (string nid in d.NpcIds)
            {
                if (!npcDialogRefs.TryGetValue(nid, out var dList)) npcDialogRefs[nid] = dList = [];
                dList.Add(d);
            }

        var candidates = new List<(int Score, Func<DiscoverMatch> Build)>();
        void AddCand(string id, string name, Func<DiscoverMatch> factory)
        {
            int s = ScoreMatch(id, name, q);
            if (s > 0) candidates.Add((s, factory));
        }

        foreach (var e in report.Episodes) AddCand(e.EpisodeId, e.EpisodeId, () => BuildEpisodeMatch(e));
        foreach (var m in report.Missions) AddCand(m.MissionId, m.DisplayName, () => BuildMissionMatch(m));
        foreach (var s in report.Scenes) AddCand(s.SceneId, s.DisplayName, () => BuildSceneMatch(s));
        foreach (var d in report.Dungeons) AddCand(d.DungeonId, d.DisplayName, () => BuildDungeonMatch(d));
        foreach (var d in report.Dialogs) AddCand(d.DialogId, string.Join(", ", d.NpcDisplayNames), () => BuildDialogMatch(d));
        foreach (var sc in report.Scripts)
        {
            string key = $"{sc.SceneId}/{sc.ScriptId}";
            int score = Math.Max(ScoreMatch(key, "", q), ScoreMatch(sc.ScriptId.ToString(CultureInfo.InvariantCulture), "", q));
            if (score > 0) candidates.Add((score, () => BuildScriptMatch(sc)));
        }
        foreach (var t in tableEntries) AddCand(t.Id, t.DisplayName, () => BuildTableMatch(t));

        if (levels != null)
        {
            foreach (var sc in levels.Scenes.Values)
            {
                foreach (var ent in sc.Interactives.Cast<LvEntityBase>().Concat(sc.Npcs).Concat(sc.Enemies))
                {
                    string lid = ent.LevelLogicId.ToString(CultureInfo.InvariantCulture);
                    string full = $"{sc.SceneId}/{lid}";
                    int s = Math.Max(ScoreMatch(full, ent.EntityDataIdKey, q), ScoreMatch(lid, "", q));
                    if (s > 0) candidates.Add((s - 1, () => BuildEntityMatch(sc.SceneId, ent)));
                }
            }
        }

        return candidates
            .OrderByDescending(c => c.Score)
            .Take(10)
            .Select(c => c.Build())
            .ToList();

        DiscoverMatch BuildEpisodeMatch(AuditEpisodeEntry e) => new(
            "Episode", e.EpisodeId, e.Reachability, e.EpisodeId, null, null, e.StatusNote,
            ExpandIncoming("episode", e.EpisodeId, maxDepth),
            e.MissionIds.Select(mid => new DiscoverTreeNode(1, ProvenanceTags.Catalog, "contains-mission", "mission", mid,
                missionById.GetValueOrDefault(mid)?.Reachability ?? "")).ToList(),
            null, extra?.GetLuaMentions(e.EpisodeId) ?? []);

        DiscoverMatch BuildMissionMatch(AuditMissionEntry m)
        {
            var scriptSupports = m.TriggersOrContains
                .Where(l => l.TargetKind == "script" && scriptByKey.ContainsKey(l.TargetId))
                .Select(l => scriptByKey[l.TargetId].ServerSupport)
                .ToList();
            return new("Mission", m.MissionId, m.Reachability, m.DisplayName, m.SceneId, null, m.StatusNote,
                ExpandIncoming("mission", m.MissionId, maxDepth),
                ExpandOutgoing("mission", m.MissionId, maxDepth),
                AggregateSupport(scriptSupports), m.LuaMentions);
        }

        DiscoverMatch BuildSceneMatch(AuditSceneEntry s) => new(
            "Scene", s.SceneId, s.Reachability, s.DisplayName, s.SceneId,
            $"scripts={s.ScriptsCount}, npcs={s.NpcsCount}, enemies={s.EnemiesCount}, interactives={s.InteractivesCount}",
            s.StatusNote,
            ExpandIncoming("scene", s.SceneId, maxDepth),
            ExpandOutgoing("scene", s.SceneId, maxDepth),
            AggregateSupport(report.Scripts.Where(sc => string.Equals(sc.SceneId, s.SceneId, StringComparison.OrdinalIgnoreCase)).Select(sc => sc.ServerSupport)),
            s.LuaMentions);

        DiscoverMatch BuildDungeonMatch(AuditDungeonEntry d)
        {
            string? coords = d.MarkX.HasValue
                ? string.Create(CultureInfo.InvariantCulture, $"mark {d.MarkSceneId}/{d.MarkLogicId} at ({d.MarkX:F1},{d.MarkY:F1},{d.MarkZ:F1})")
                : null;
            return new("Dungeon", d.DungeonId, d.Reachability, d.DisplayName, d.SceneId, coords,
                d.TriggeredBy.Count == 0 ? ProvenanceTags.Orphaned : null,
                ExpandIncoming("dungeon", d.DungeonId, maxDepth),
                ExpandOutgoing("dungeon", d.DungeonId, maxDepth),
                AggregateSupport(report.Scripts.Where(sc => string.Equals(sc.SceneId, d.SceneId, StringComparison.OrdinalIgnoreCase)).Select(sc => sc.ServerSupport)),
                extra?.GetLuaMentions(d.DungeonId) ?? []);
        }

        DiscoverMatch BuildDialogMatch(AuditDialogEntry d)
        {
            var scriptSupports = d.ReferencedBy
                .Where(r => r.TargetKind == "script" && scriptByKey.ContainsKey(r.TargetId))
                .Select(r => scriptByKey[r.TargetId].ServerSupport);
            return new("Dialog", d.DialogId, d.Reachability,
                d.NpcDisplayNames.Count > 0 ? $"NPCs: {string.Join(", ", d.NpcDisplayNames)}" : d.FileName,
                null, null, d.StatusNote,
                ExpandIncoming("dialog", d.DialogId, maxDepth),
                d.NpcIds.Select(n => new DiscoverTreeNode(1, ProvenanceTags.DialogFile, "actor", "npc", n, "")).ToList(),
                AggregateSupport(scriptSupports), d.LuaMentions);
        }

        DiscoverMatch BuildScriptMatch(AuditScriptEntry sc)
        {
            string coords = string.Join("; ", sc.StartShapes.Concat(sc.ActiveShapes)
                .Select(sh => string.Create(CultureInfo.InvariantCulture, $"{sh.Kind}({sh.X:F1},{sh.Y:F1},{sh.Z:F1} r={sh.Radius:F1})")));
            return new("LevelScript", $"{sc.SceneId}/{sc.ScriptId}", sc.Reachability,
                $"disabled={sc.DefaultDisabled}, tick={sc.AllowTick}, headers=[{string.Join(", ", sc.Headers.Select(h => h.Type))}]",
                sc.SceneId, string.IsNullOrEmpty(coords) ? null : coords, sc.StatusNote,
                ExpandIncoming("script", $"{sc.SceneId}/{sc.ScriptId}", maxDepth),
                ExpandOutgoing("script", $"{sc.SceneId}/{sc.ScriptId}", maxDepth),
                sc.ServerSupport, []);
        }

        DiscoverMatch BuildTableMatch(AuditTableContentEntry t) => new(
            t.Category, t.Id, t.Reachability, t.DisplayName, null, null, t.StatusNote,
            t.Sources.Select(s => new DiscoverTreeNode(1, s.SourceTag, s.Relation, s.TargetKind, s.TargetId, s.Detail)).ToList(),
            t.UsedBy.Select(u => new DiscoverTreeNode(1, u.SourceTag, u.Relation, u.TargetKind, u.TargetId, u.Detail)).ToList(),
            null, t.LuaMentions);

        DiscoverMatch BuildEntityMatch(string sceneId, LvEntityBase ent)
        {
            string kind = ent switch { LvNpc => "Npc", LvEnemy => "Enemy", _ => "Interactive" };
            string coords = string.Create(CultureInfo.InvariantCulture, $"({ent.Position.X:F2},{ent.Position.Y:F2},{ent.Position.Z:F2}) defaultHide={ent.DefaultHide}");
            var trig = new List<DiscoverTreeNode>();
            var relatedScripts = new List<AuditScriptEntry>();

            if (ent.BelongLevelScriptId > 0)
            {
                string ownerKey = $"{sceneId}/{ent.BelongLevelScriptId}";
                trig.Add(new(1, ProvenanceTags.LevelData, "belongLevelScriptId", "script", ownerKey, ""));
                if (scriptByKey.TryGetValue(ownerKey, out var ownerSc))
                {
                    relatedScripts.Add(ownerSc);
                    foreach (var n in ExpandIncoming("script", ownerKey, maxDepth))
                        trig.Add(n with { Level = n.Level + 1 });
                }
            }

            if (entityScriptActions.TryGetValue((sceneId, ent.LevelLogicId), out var scriptActions))
            {
                foreach (var (sc, rel) in scriptActions)
                {
                    string sKey = $"{sc.SceneId}/{sc.ScriptId}";
                    trig.Add(new(1, ProvenanceTags.LevelData, rel, "script", sKey, sc.Reachability));
                    if (rel is "ShowEntity" or "ResetEntity") relatedScripts.Add(sc);
                    foreach (var n in ExpandIncoming("script", sKey, maxDepth))
                        trig.Add(n with { Level = n.Level + 1 });
                }
            }

            bool hasActiveMissionRef = false;
            if (entityMissionRefs.TryGetValue((sceneId, ent.LevelLogicId), out var missionRefs))
            {
                foreach (var (m, qid) in missionRefs)
                {
                    trig.Add(new(1, ProvenanceTags.Catalog, "QuestReference", "mission", m.MissionId, $"{qid} ({m.Reachability})"));
                    if (m.Reachability != ContentReachability.OrphanedOrCut) hasActiveMissionRef = true;
                }
            }

            bool hasActiveDialogRef = false;
            if (npcDialogRefs.TryGetValue(ent.EntityDataIdKey, out var dlgRefs))
            {
                foreach (var d in dlgRefs)
                {
                    trig.Add(new(1, ProvenanceTags.DialogFile, "DialogActor", "dialog", d.DialogId, d.Reachability));
                    if (d.Reachability != ContentReachability.OrphanedOrCut) hasActiveDialogRef = true;
                }
            }

            string reach = relatedScripts.Any(s => s.Reachability == ContentReachability.MainStoryChain)
                ? ContentReachability.MainStoryChain
                : relatedScripts.Any(s => s.Reachability == ContentReachability.LinkedSideOrBranch) || hasActiveMissionRef || hasActiveDialogRef
                    ? ContentReachability.LinkedSideOrBranch
                    : ent.DefaultHide
                        ? ContentReachability.OrphanedOrCut
                        : sceneById.GetValueOrDefault(sceneId)?.Reachability ?? ContentReachability.OrphanedOrCut;

            string? statusNote = null;
            if (reach == ContentReachability.OrphanedOrCut)
            {
                statusNote = relatedScripts.Count > 0
                    ? $"Controlled by OrphanedOrCut script(s) [{string.Join(", ", relatedScripts.Select(s => $"{s.SceneId}/{s.ScriptId}").Distinct())}] ({ProvenanceTags.Orphaned})"
                    : ent.DefaultHide ? ProvenanceTags.Orphaned : null;
            }

            return new($"Entity:{kind}", $"{sceneId}/{ent.LevelLogicId}", reach, ent.EntityDataIdKey, sceneId, coords,
                statusNote, trig.Distinct().Take(40).ToList(), [], AggregateSupport(relatedScripts.Select(s => s.ServerSupport)), []);
        }

        List<DiscoverTreeNode> ExpandIncoming(string rootKind, string rootId, int limitDepth)
        {
            var nodes = new List<DiscoverTreeNode>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { $"{rootKind}:{rootId}" };
            void Visit(string kind, string id, int level)
            {
                if (level > limitDepth || nodes.Count >= 40) return;
                IEnumerable<ProvenanceLink> links = kind switch
                {
                    "mission" when missionById.TryGetValue(id, out var m) => m.TriggeredBy,
                    "episode" when episodeById.TryGetValue(id, out var e) => e.TriggeredBy,
                    "scene" when sceneById.TryGetValue(id, out var s) => s.EntryPaths,
                    "dungeon" when dungeonById.TryGetValue(id, out var d) => d.TriggeredBy,
                    "dialog" when dialogById.TryGetValue(id, out var dl) => dl.ReferencedBy,
                    "script" when scriptByKey.TryGetValue(id, out var sc) =>
                        sc.BoundMissions.Concat(sc.Headers.Select(h => new ProvenanceLink(ProvenanceTags.LevelData, "Header:" + h.Type, h.FilterDetail, "trigger", h.ServerSupport))),
                    _ => []
                };
                foreach (var l in links)
                {
                    nodes.Add(new(level, l.SourceTag, l.Relation, l.TargetKind, l.TargetId, l.Detail));
                    if (level < limitDepth && !string.IsNullOrEmpty(l.TargetId) && visited.Add($"{l.TargetKind}:{l.TargetId}"))
                        Visit(l.TargetKind, l.TargetId, level + 1);
                }
            }
            Visit(rootKind, rootId, 1);
            return nodes;
        }

        List<DiscoverTreeNode> ExpandOutgoing(string rootKind, string rootId, int limitDepth)
        {
            var nodes = new List<DiscoverTreeNode>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { $"{rootKind}:{rootId}" };
            void Visit(string kind, string id, int level)
            {
                if (level > limitDepth || nodes.Count >= 40) return;
                IEnumerable<ProvenanceLink> links = kind switch
                {
                    "mission" when missionById.TryGetValue(id, out var m) => m.TriggersOrContains,
                    "scene" when sceneById.TryGetValue(id, out var s) =>
                        s.OutgoingTeleports.Select(tp => new ProvenanceLink(ProvenanceTags.LevelData, "TeleportTo", tp.TargetScene, "scene", $"targetLogic={tp.TargetLogicId}"))
                        .Concat(s.LinkedDungeons.Select(did => new ProvenanceLink(ProvenanceTags.Table, "HasDungeon", did, "dungeon")))
                        .Concat(s.LinkedMissions.Select(mid => new ProvenanceLink(ProvenanceTags.Catalog, "HostsMission", mid, "mission"))),
                    "dungeon" when dungeonById.TryGetValue(id, out var d) =>
                        [new ProvenanceLink(ProvenanceTags.Table, "Reward", d.RewardId, "reward", $"stamina={d.CostStamina}")],
                    "script" when scriptByKey.TryGetValue(id, out var sc) =>
                        sc.ShowEntities.Select(e => new ProvenanceLink(ProvenanceTags.LevelData, "ShowEntity", $"{sc.SceneId}/{e}", "entity"))
                        .Concat(sc.DialogIds.Select(dl => new ProvenanceLink(ProvenanceTags.LevelData, "StartDialog", dl, "dialog")))
                        .Concat(sc.RadioIds.Select(r => new ProvenanceLink(ProvenanceTags.LevelData, "PlayRadio", r, "radio")))
                        .Concat(sc.GuideGroupIds.Select(g => new ProvenanceLink(ProvenanceTags.LevelData, "StartGuide", g, "guide")))
                        .Concat(sc.CutsceneIds.Select(c => new ProvenanceLink(ProvenanceTags.LevelData, "PlayCutscene", c, "cutscene")))
                        .Concat(sc.FmvPaths.Select(f => new ProvenanceLink(ProvenanceTags.LevelData, "PlayFmv", f, "fmv"))),
                    _ => []
                };
                foreach (var l in links)
                {
                    nodes.Add(new(level, l.SourceTag, l.Relation, l.TargetKind, l.TargetId, l.Detail));
                    if (level < limitDepth && !string.IsNullOrEmpty(l.TargetId) && visited.Add($"{l.TargetKind}:{l.TargetId}"))
                        Visit(l.TargetKind, l.TargetId, level + 1);
                }
            }
            Visit(rootKind, rootId, 1);
            return nodes;
        }
    }

    public static string FormatConsoleReport(string query, IReadOnlyList<DiscoverMatch> matches)
    {
        if (matches.Count == 0) return $"No matches found for '{query}'.";
        var sb = new StringBuilder();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Discover '{query}': {matches.Count} match(es)");
        foreach (var m in matches)
        {
            sb.AppendLine();
            sb.AppendLine(CultureInfo.InvariantCulture, $"=== [{m.Kind}] {m.Id} ({m.Reachability}) ===");
            if (!string.IsNullOrEmpty(m.DisplayName) && m.DisplayName != m.Id) sb.AppendLine("  Name: " + m.DisplayName);
            if (!string.IsNullOrEmpty(m.SceneId)) sb.AppendLine("  Scene: " + m.SceneId);
            if (!string.IsNullOrEmpty(m.Coordinates)) sb.AppendLine("  Coords/Shapes: " + m.Coordinates);
            if (!string.IsNullOrEmpty(m.StatusNote)) sb.AppendLine("  Status: " + m.StatusNote);

            sb.AppendLine("  Triggered By (up):");
            if (m.TriggeredBy.Count == 0)
                sb.AppendLine("    - " + ProvenanceTags.Orphaned);
            else
                foreach (var n in m.TriggeredBy)
                    sb.AppendLine(CultureInfo.InvariantCulture, $"    {new string(' ', (n.Level - 1) * 2)}<- {n.ProvenanceTag} {n.Relation} -> {n.NodeKind}:{n.NodeId} {(string.IsNullOrEmpty(n.Detail) ? "" : $"({n.Detail})")}");

            if (m.Triggers.Count > 0)
            {
                sb.AppendLine("  Triggers / Unlocks (down):");
                foreach (var n in m.Triggers.Take(20))
                    sb.AppendLine(CultureInfo.InvariantCulture, $"    {new string(' ', (n.Level - 1) * 2)}-> {n.ProvenanceTag} {n.Relation} -> {n.NodeKind}:{n.NodeId} {(string.IsNullOrEmpty(n.Detail) ? "" : $"({n.Detail})")}");
            }

            if (m.ServerSupport != null)
            {
                var s = m.ServerSupport;
                sb.AppendLine(CultureInfo.InvariantCulture, $"  Alicia Server Support: implemented={s.Implemented}, partial={s.Partial}, client-boundary={s.ClientBoundary}, not-dispatched={s.NotDispatched}, unsupported={s.Unsupported}");
                if (s.UnsupportedTypes.Count > 0)
                    sb.AppendLine("    Unsupported nodes: " + string.Join(", ", s.UnsupportedTypes));
            }
            if (m.LuaMentions.Count > 0)
                sb.AppendLine("  [lua] Mentions: " + string.Join(", ", m.LuaMentions));
        }
        return sb.ToString();
    }

    private static void AddEntityRef<T>(Dictionary<(string, ulong), List<T>> dict, string scene, ulong entityId, T item)
    {
        var key = (scene.ToLowerInvariant(), entityId);
        if (!dict.TryGetValue(key, out var list)) dict[key] = list = [];
        list.Add(item);
    }

    private static int ScoreMatch(string id, string name, string query)
    {
        if (string.Equals(id, query, StringComparison.OrdinalIgnoreCase)) return 100;
        if (id.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 80;
        if (id.Contains(query, StringComparison.OrdinalIgnoreCase)) return 60;
        if (!string.IsNullOrEmpty(name) && name.Contains(query, StringComparison.OrdinalIgnoreCase)) return 40;
        return 0;
    }

    private static AuditScriptSupportSummary? AggregateSupport(IEnumerable<AuditScriptSupportSummary> items)
    {
        int impl = 0, part = 0, bnd = 0, nd = 0, uns = 0, count = 0;
        var unsTypes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var s in items)
        {
            count++;
            impl += s.Implemented; part += s.Partial; bnd += s.ClientBoundary; nd += s.NotDispatched; uns += s.Unsupported;
            foreach (string t in s.UnsupportedTypes) unsTypes.Add(t);
        }
        return count == 0 ? null : new(impl, part, bnd, nd, uns, unsTypes.Order(StringComparer.Ordinal).ToList());
    }
}
