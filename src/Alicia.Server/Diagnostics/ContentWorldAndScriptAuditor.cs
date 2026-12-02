using System.Globalization;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

internal static class ContentWorldAndScriptAuditor
{
    public static (
        List<AuditSceneEntry> Scenes,
        List<AuditDungeonEntry> Dungeons,
        List<AuditScriptEntry> Scripts,
        List<AuditHiddenEntityEntry> OrphanedHidden) Analyze(
        TableAssetsLoader tables,
        LevelDataLoader levels,
        ContentSupplementalTables extra,
        IReadOnlyList<AuditMissionEntry> missions,
        IReadOnlyDictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scriptFacts)
    {
        var missionMap = missions.ToDictionary(m => m.MissionId, StringComparer.OrdinalIgnoreCase);

        // 1. Collect all teleports across all loaded scenes.
        var teleportsBySource = new Dictionary<string, List<AuditTeleportEntry>>(StringComparer.OrdinalIgnoreCase);
        var incomingTeleports = new Dictionary<string, List<AuditTeleportEntry>>(StringComparer.OrdinalIgnoreCase);
        foreach (var sc in levels.Scenes.Values)
        {
            foreach (var zone in sc.Interactives.Where(i => i.EntityDataIdKey == "int_teleport_zone"))
            {
                string? targetScene = zone.Properties.FirstOrDefault(p => p.Key == "scene_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
                long targetLogic = zone.Properties.FirstOrDefault(p => p.Key == "target_logic_id")?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? 0;
                if (string.IsNullOrEmpty(targetScene)) continue;
                var tp = new AuditTeleportEntry(sc.SceneId, zone.LevelLogicId, zone.Position.X, zone.Position.Y, zone.Position.Z, targetScene, (ulong)Math.Max(0, targetLogic));
                Add(teleportsBySource, sc.SceneId, tp);
                Add(incomingTeleports, targetScene, tp);
            }
        }

        // 2. Map missions -> scenes and scripts -> missions.
        var missionsByScene = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        var bindingsByScript = new Dictionary<(string Scene, int ScriptId), List<ProvenanceLink>>();
        var entitiesInMissions = new Dictionary<(string Scene, ulong EntityId), List<string>>();
        var npcsInMissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var dialogsInMissions = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in missions)
        {
            if (!string.IsNullOrEmpty(m.SceneId)) AddSet(missionsByScene, m.SceneId, m.MissionId);
            foreach (var q in m.Quests)
            {
                string qScene = q.LevelId ?? q.MissionAreaLevelId ?? m.SceneId ?? "";
                if (!string.IsNullOrEmpty(qScene)) AddSet(missionsByScene, qScene, m.MissionId);
                if (!string.IsNullOrEmpty(q.LevelId)) AddSet(missionsByScene, q.LevelId, m.MissionId);
                if (!string.IsNullOrEmpty(q.MissionAreaLevelId)) AddSet(missionsByScene, q.MissionAreaLevelId, m.MissionId);

                foreach (int sid in q.ScriptIds)
                    if (!string.IsNullOrEmpty(qScene))
                        Add(bindingsByScript, (qScene, sid), new(ProvenanceTags.Catalog, "QuestCondition.ScriptId", m.MissionId, "mission", q.QuestId));

                foreach (string dlg in q.DialogIds) Add(dialogsInMissions, dlg, m.MissionId);
                foreach (string npc in q.NpcIds) npcsInMissions.Add(npc);
                foreach (ulong eid in q.EntityIds)
                    if (!string.IsNullOrEmpty(qScene))
                        Add(entitiesInMissions, (qScene, eid), m.MissionId);
            }
        }

        // 3. Scenes reachability & entries.
        var allSceneIds = tables.SceneTable.Keys
            .Concat(levels.Scenes.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s, StringComparer.Ordinal)
            .ToList();

        var dungeonByScene = tables.Dungeons.Values.GroupBy(d => d.SceneId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var seriesByDungeon = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var ser in extra.DungeonSeries.Values)
            foreach (string did in ser.IncludeDungeonIds) seriesByDungeon[did] = ser.SeriesId;

        var sceneReachability = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var sceneEntryPaths = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);

        foreach (string sid in allSceneIds)
        {
            var entries = new List<ProvenanceLink>();
            if (string.Equals(sid, "map01_dg003", StringComparison.OrdinalIgnoreCase))
                entries.Add(new(ProvenanceTags.Catalog, "starter-scene", "mission_mai_e0m1", "mission", "WorldSaveState.CreateNewStarter"));

            foreach (var tp in incomingTeleports.GetValueOrDefault(sid) ?? [])
                entries.Add(new(ProvenanceTags.LevelData, "int_teleport_zone",
                    $"{tp.SourceScene}/{tp.SourceLogicId}", "entity",
                    string.Create(CultureInfo.InvariantCulture, $"at ({tp.X:F1},{tp.Y:F1},{tp.Z:F1}) -> targetLogic={tp.TargetLogicId}")));

            foreach (var travel in tables.Missions.TravelStages.Where(t => string.Equals(t.DestinationScene, sid, StringComparison.OrdinalIgnoreCase)))
                entries.Add(new(ProvenanceTags.RouteReconstruction, "TravelStage", travel.WaitingQuestId, "quest", $"{travel.SourceScene} -> {sid}"));

            foreach (string mid in missionsByScene.GetValueOrDefault(sid) ?? [])
                entries.Add(new(ProvenanceTags.Catalog, "MissionScene", mid, "mission", missionMap.GetValueOrDefault(mid)?.Reachability ?? ""));

            foreach (var d in dungeonByScene.GetValueOrDefault(sid) ?? [])
            {
                if (tables.MapMarks.TryGetValue(d.MarkInstId, out var mark))
                    entries.Add(new(ProvenanceTags.Table, "DungeonEntry", d.DungeonId, "dungeon",
                        $"mark={mark.LevelId}/{mark.LogicId} ({mark.Pos?.X:F1},{mark.Pos?.Y:F1},{mark.Pos?.Z:F1})"));
                else
                    entries.Add(new(ProvenanceTags.Table, "DungeonTable", d.DungeonId, "dungeon"));
            }

            sceneEntryPaths[sid] = entries;
            var linkedMissions = (missionsByScene.GetValueOrDefault(sid) ?? []).ToList();
            bool hasMain = string.Equals(sid, "map01_dg003", StringComparison.OrdinalIgnoreCase) ||
                           linkedMissions.Any(mid => missionMap.GetValueOrDefault(mid)?.Reachability == ContentReachability.MainStoryChain);
            bool hasSide = !hasMain && (
                linkedMissions.Any(mid => missionMap.GetValueOrDefault(mid)?.Reachability == ContentReachability.LinkedSideOrBranch) ||
                (incomingTeleports.GetValueOrDefault(sid)?.Count > 0) ||
                (dungeonByScene.GetValueOrDefault(sid)?.Any(d => tables.MapMarks.ContainsKey(d.MarkInstId)) == true));

            sceneReachability[sid] = hasMain ? ContentReachability.MainStoryChain
                : hasSide ? ContentReachability.LinkedSideOrBranch
                : ContentReachability.OrphanedOrCut;
        }

        // Propagate TP reachability if a scene only had TP from an OrphanedOrCut scene (e.g. map01_fc001 <-> map01_lv001).
        var sceneEntries = new List<AuditSceneEntry>();
        foreach (string sid in allSceneIds)
        {
            tables.SceneTable.TryGetValue(sid, out var stDef);
            var lv = levels.GetScene(sid);
            string display = extra.ResolveName(extra.SceneShowNameIds.GetValueOrDefault(sid), stDef?.Name ?? sid);
            string reach = sceneReachability[sid];
            string? note = reach == ContentReachability.OrphanedOrCut ? ProvenanceTags.Orphaned : null;
            if (sid == "未在关卡表中配置") note = "Unregistered sceneId from map01_fc001_lv_data.json (linked via TP from map01_lv001/70580)";

            int facMapCount = tables.FactoryMapRegions.TryGetValue(sid, out var fmr) ? fmr.List.Count : 0;
            sceneEntries.Add(new AuditSceneEntry(
                sid, display, stDef != null, lv != null, reach, note,
                lv?.Enemies.Count ?? 0, lv?.Interactives.Count ?? 0, lv?.Npcs.Count ?? 0,
                lv?.LevelScripts.Count ?? 0, lv?.FactoryRegions.Count ?? 0, facMapCount,
                sceneEntryPaths[sid],
                teleportsBySource.GetValueOrDefault(sid) ?? [],
                (dungeonByScene.GetValueOrDefault(sid) ?? []).Select(d => d.DungeonId).Order(StringComparer.Ordinal).ToList(),
                (missionsByScene.GetValueOrDefault(sid) ?? []).Order(StringComparer.Ordinal).ToList(),
                (extra.SceneGameDataTags.GetValueOrDefault(sid) ?? []).Order(StringComparer.Ordinal).ToList(),
                extra.GetLuaMentions(sid)));
        }

        // 4. Dungeons.
        var dungeonEntries = new List<AuditDungeonEntry>();
        foreach (var d in tables.Dungeons.Values.OrderBy(x => x.DungeonId, StringComparer.Ordinal))
        {
            tables.MapMarks.TryGetValue(d.MarkInstId, out var mark);
            var triggers = new List<ProvenanceLink>();
            if (mark != null)
                triggers.Add(new(ProvenanceTags.Table, "MapMarkInsTable", $"{mark.LevelId}/{mark.LogicId}", "mark",
                    $"id={mark.MarkInsId} pos=({mark.Pos?.X:F1},{mark.Pos?.Y:F1},{mark.Pos?.Z:F1})"));
            foreach (var uc in d.UnlockConditions.Where(u => !string.IsNullOrWhiteSpace(u.UnlockType)))
                triggers.Add(new(ProvenanceTags.Table, uc.UnlockType, uc.UnlockArg, uc.UnlockType == "CompleteMission" ? "mission" : "dungeon"));

            string reach = mark != null && sceneReachability.GetValueOrDefault(mark.LevelId) != ContentReachability.OrphanedOrCut
                ? ContentReachability.LinkedSideOrBranch
                : d.UnlockConditions.Any(u => u.UnlockType == "CompleteMission" && missionMap.ContainsKey(u.UnlockArg))
                    ? ContentReachability.LinkedSideOrBranch
                    : ContentReachability.OrphanedOrCut;

            dungeonEntries.Add(new AuditDungeonEntry(
                d.DungeonId,
                extra.ResolveName(extra.DungeonNameIds.GetValueOrDefault(d.DungeonId), d.DungeonId),
                d.SceneId, d.DungeonType, seriesByDungeon.GetValueOrDefault(d.DungeonId),
                d.MarkInstId, mark?.LevelId, mark?.LogicId ?? 0, mark?.Pos?.X, mark?.Pos?.Y, mark?.Pos?.Z,
                d.RewardId, d.CostStamina, reach, triggers, d.EnemyIds,
                extra.DungeonProbRewards.GetValueOrDefault(d.DungeonId) ?? []));
        }

        // 5. LevelScripts & orphaned DefaultHide entities.
        var raisedEventsByScene = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var sf in scriptFacts.Values)
            foreach (string ev in sf.RaisedEvents)
                if (ev.StartsWith("script:", StringComparison.Ordinal))
                    AddSet(raisedEventsByScene, sf.SceneId, ev["script:".Length..]);

        var scriptEntries = new List<AuditScriptEntry>();
        var orphanedHidden = new List<AuditHiddenEntityEntry>();
        var shownOrResetByScene = new Dictionary<string, HashSet<ulong>>(StringComparer.OrdinalIgnoreCase);

        foreach (var sf in scriptFacts.Values)
        {
            foreach (ulong id in sf.ShowEntities) AddSet(shownOrResetByScene, sf.SceneId, id);
            foreach (ulong id in sf.ResetEntities) AddSet(shownOrResetByScene, sf.SceneId, id);

            var bound = new List<ProvenanceLink>(bindingsByScript.GetValueOrDefault((sf.SceneId, sf.Script.ScriptId)) ?? []);
            foreach (string mid in sf.ReferencedMissions)
                bound.Add(new(ProvenanceTags.LevelData, "ScriptChecksMission", mid, "mission"));
            foreach (string qid in sf.ReferencedQuests)
            {
                string owner = tables.Missions.GetQuestOwner(qid)?.MissionId ?? qid;
                bound.Add(new(ProvenanceTags.LevelData, "ScriptChecksQuest", owner, "mission", qid));
            }
            foreach (string dlg in sf.DialogIds)
                if (dialogsInMissions.TryGetValue(dlg, out var dMids))
                    foreach (string mid in dMids)
                        bound.Add(new(ProvenanceTags.LevelData, "StartDialogForMission", mid, "mission", dlg));

            if (levels.GetScene(sf.SceneId) is { } scData)
            {
                foreach (var ent in scData.Interactives.Cast<LvEntityBase>().Concat(scData.Npcs).Concat(scData.Enemies)
                             .Where(e => e.BelongLevelScriptId == sf.Script.ScriptId))
                {
                    if (entitiesInMissions.TryGetValue((sf.SceneId, ent.LevelLogicId), out var eMids))
                        foreach (string mid in eMids)
                            bound.Add(new(ProvenanceTags.LevelData, "OwnedEntityInMission", mid, "mission", $"entity={ent.LevelLogicId}"));
                }
            }
            bound = bound.Distinct().ToList();

            var boundMissionReaches = bound.Where(b => b.TargetKind == "mission")
                .Select(b => missionMap.GetValueOrDefault(b.TargetId)?.Reachability)
                .Where(r => r != null).ToList();

            string scReach = sceneReachability.GetValueOrDefault(sf.SceneId, ContentReachability.OrphanedOrCut);
            bool hasLocalSpatialOrEventTrigger =
                sf.StartShapes.Count > 0 || sf.ActiveShapes.Count > 0 ||
                sf.Headers.Any(h => h.Type is "OnScriptStart" or "OnScriptActive" or "OnLeaderEnterTrigger" or "OnPropertyChanged" or "OnEntityDie" or "OnSpecificEntityDie" or "OnSpecificEntityListDie") ||
                sf.Headers.Any(h => h.Type == "OnCustomEvent" && h.FilterDetail.StartsWith("eventKey=", StringComparison.Ordinal) &&
                    (raisedEventsByScene.GetValueOrDefault(sf.SceneId)?.Contains(h.FilterDetail["eventKey=".Length..]) == true));

            string reach;
            if (boundMissionReaches.Contains(ContentReachability.MainStoryChain))
                reach = ContentReachability.MainStoryChain;
            else if (boundMissionReaches.Contains(ContentReachability.LinkedSideOrBranch) ||
                     (scReach != ContentReachability.OrphanedOrCut && !sf.Script.DefaultDisabled && hasLocalSpatialOrEventTrigger))
                reach = ContentReachability.LinkedSideOrBranch;
            else
                reach = ContentReachability.OrphanedOrCut;

            string? note = reach == ContentReachability.OrphanedOrCut
                ? (sf.Script.DefaultDisabled ? $"DefaultDisabled with no active mission/event trigger; {ProvenanceTags.Orphaned}" : ProvenanceTags.Orphaned)
                : (bound.Count == 0 ? "No direct mission binding (world/scene trigger)" : null);

            scriptEntries.Add(new AuditScriptEntry(
                sf.SceneId, sf.Script.ScriptId, sf.Script.DefaultDisabled, sf.Script.AllowTick,
                !string.IsNullOrEmpty(sf.Script.EmbeddedActionMap), sf.Script.RefActionMapPath,
                reach, note, bound, sf.StartShapes, sf.ActiveShapes, sf.Headers,
                sf.ShowEntities, sf.HideEntities, sf.ResetEntities,
                sf.DialogIds, sf.RadioIds, sf.CutsceneIds, sf.FmvPaths,
                sf.GuideGroupIds, sf.PrtsIds, sf.RaisedEvents, sf.ServerSupport));
        }

        // Check DefaultHide entities with no ShowEntity/ResetEntity, no dialog actor ref, and no mission ref.
        var dialogActorTemplates = tables.DialogSceneActors.Values.SelectMany(d => d.NpcIds)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var sc in levels.Scenes.Values.OrderBy(s => s.SceneId, StringComparer.Ordinal))
        {
            var revealed = shownOrResetByScene.GetValueOrDefault(sc.SceneId);
            void CheckEntities(IEnumerable<LvEntityBase> list, string kind)
            {
                foreach (var e in list)
                {
                    if (!e.DefaultHide) continue;
                    bool hasShow = revealed?.Contains(e.LevelLogicId) == true;
                    bool hasDlg = dialogActorTemplates.Contains(e.EntityDataIdKey);
                    bool hasMission = entitiesInMissions.ContainsKey((sc.SceneId, e.LevelLogicId)) || npcsInMissions.Contains(e.EntityDataIdKey);
                    if (hasShow || hasDlg || hasMission) continue;

                    string name = kind switch
                    {
                        "Npc" => extra.ResolveName(extra.Npcs.GetValueOrDefault(e.EntityDataIdKey)?.NameId, e.EntityDataIdKey),
                        "Enemy" => extra.ResolveName(extra.Enemies.GetValueOrDefault(e.EntityDataIdKey)?.NameId, e.EntityDataIdKey),
                        _ => e.EntityDataIdKey
                    };
                    orphanedHidden.Add(new AuditHiddenEntityEntry(
                        sc.SceneId, e.LevelLogicId, kind, e.EntityDataIdKey, name, e.BelongLevelScriptId,
                        e.Position.X, e.Position.Y, e.Position.Z, hasShow, hasDlg, hasMission,
                        $"DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref ({ProvenanceTags.Orphaned})"));
                }
            }
            CheckEntities(sc.Npcs, "Npc");
            CheckEntities(sc.Enemies, "Enemy");
            CheckEntities(sc.Interactives, "Interactive");
        }

        return (sceneEntries, dungeonEntries, scriptEntries, orphanedHidden);
    }

    private static void Add<TKey, TVal>(Dictionary<TKey, List<TVal>> dict, TKey key, TVal val) where TKey : notnull
    {
        if (!dict.TryGetValue(key, out var list)) dict[key] = list = [];
        list.Add(val);
    }

    private static void AddSet<TKey, TVal>(Dictionary<TKey, HashSet<TVal>> dict, TKey key, TVal val) where TKey : notnull
    {
        if (!dict.TryGetValue(key, out var set)) dict[key] = set = [];
        set.Add(val);
    }
}
