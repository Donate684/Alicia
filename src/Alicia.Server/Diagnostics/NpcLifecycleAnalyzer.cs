using System.Globalization;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public static class NpcLifecycleAnalyzer
{
    public static NpcLifecycleReport Analyze(string assetsRoot, string sceneFilter = "all")
    {
        var levels = new LevelDataLoader();
        levels.LoadFromAssets(assetsRoot);
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);
        var extra = ContentSupplementalTables.Load(assetsRoot);
        var visibilityAudit = NpcVisibilityAudit.Analyze(assetsRoot, sceneFilter);
        var index = NpcLifecycleIndex.Build(assetsRoot, levels, tables);

        var allActiveMissions = new MissionManager();
        allActiveMissions.LoadFromSave(new()
        {
            Missions = tables.Missions.All.Select(m => new SavedMission { MissionId = m.MissionId, MissionState = 2 }).ToList()
        }, tables.Missions);

        var auditByKey = visibilityAudit.Npcs.ToDictionary(n => (n.Scene, n.Id));
        var entries = new List<NpcLifecycleEntry>();
        var sceneSummaries = new List<NpcLifecycleSceneSummary>();

        foreach (var scene in levels.Scenes.Values.OrderBy(s => s.SceneId, StringComparer.Ordinal))
        {
            if (!string.Equals(sceneFilter, "all", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(scene.SceneId, sceneFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            var (activeReconstructed, skippedReconstructed) = AnalyzeReconstructed(scene, tables, allActiveMissions);
            foreach (var quest in tables.Missions.All.SelectMany(m => m.Quests))
                foreach (var objective in quest.Objectives)
                    if (DestinationNpcPlacement.Resolve(scene, objective.Condition) is { } actor)
                        NpcLifecycleIndex.AddLink(activeReconstructed, actor.LevelLogicId,
                            $"reconstructed-destination:{quest.QuestId}/{objective.Condition!.AreaId}");
            var missionAreas = CollectMissionAreas(scene, index);
            var sceneCategories = NpcLifecycleCategory.Ordered.ToDictionary(c => c, _ => 0, StringComparer.Ordinal);
            var displayNamesById = scene.Npcs.ToDictionary(
                n => n.LevelLogicId,
                n => extra.ResolveName(extra.Npcs.GetValueOrDefault(n.EntityDataIdKey)?.NameId, string.Empty));

            foreach (var npc in scene.Npcs.OrderBy(n => n.LevelLogicId))
            {
                string displayName = displayNamesById[npc.LevelLogicId];
                extra.Npcs.TryGetValue(npc.EntityDataIdKey, out var npcTable);
                auditByKey.TryGetValue((scene.SceneId, npc.LevelLogicId), out var npcAudit);

                var scriptBindings = BuildScriptBindings(scene.SceneId, npc, npcAudit, index);
                var dialogBindings = BuildDialogBindings(npc.EntityDataIdKey, tables, index);
                var catalogBindings = BuildCatalogBindings(scene.SceneId, npc, index);
                var reconDemands = activeReconstructed.GetValueOrDefault(npc.LevelLogicId) ?? [];
                var reconSkips = skippedReconstructed.GetValueOrDefault(npc.LevelLogicId) ?? [];

                foreach (var dlg in dialogBindings.Where(d => d.Role == "hideActors"))
                {
                    if (reconDemands.Count == 0 && !reconSkips.Any(s => s.Contains($"dialog={dlg.DialogId}:", StringComparison.Ordinal)))
                        reconSkips.Add($"dialog={dlg.DialogId}: in hideActors (no active-mission ReconstructedPopulation replacement)");
                }

                var nearestAreas = FindNearestMissionAreas(npc, missionAreas);
                var nearbyShapes = FindNearbyScriptShapes(scene, npc, index);
                var duplicates = FindDuplicateSiblings(scene, npc, displayName, displayNamesById);
                var luaMentions = CollectLuaMentions(extra, npc.EntityDataIdKey, npcTable?.DialogSelector);

                var (classification, reason) = Classify(npc, scriptBindings, dialogBindings, catalogBindings, reconDemands, reconSkips);
                var clues = BuildIndirectClues(npc, npcTable?.DialogSelector ?? string.Empty, nearestAreas, nearbyShapes, luaMentions);

                sceneCategories[classification]++;
                entries.Add(new NpcLifecycleEntry
                {
                    SceneId = scene.SceneId, LevelLogicId = npc.LevelLogicId, EntityDataIdKey = npc.EntityDataIdKey,
                    DisplayName = displayName, X = npc.Position.X, Y = npc.Position.Y, Z = npc.Position.Z,
                    DefaultHide = npc.DefaultHide, BelongLevelScriptId = npc.BelongLevelScriptId, SourceFile = npc.SourceFile,
                    DialogSelector = npcTable?.DialogSelector ?? string.Empty, EnvTalkIds = npcTable?.EnvTalkIds ?? [],
                    Classification = classification, ClassificationReason = reason, IndirectClues = clues,
                    ScriptBindings = scriptBindings, DialogBindings = dialogBindings, CatalogBindings = catalogBindings,
                    ReconstructedDemands = reconDemands, ReconstructedSkipReasons = reconSkips,
                    NearestMissionAreas = nearestAreas, NearbyScriptShapes = nearbyShapes,
                    DuplicateSiblings = duplicates, LuaMentions = luaMentions
                });
            }

            sceneSummaries.Add(new NpcLifecycleSceneSummary(
                scene.SceneId,
                scene.Npcs.Count,
                scene.Npcs.Count(n => n.DefaultHide),
                sceneCategories));
        }

        var totals = NpcLifecycleCategory.Ordered.ToDictionary(
            c => c,
            c => entries.Count(e => e.Classification == c),
            StringComparer.Ordinal);

        return new NpcLifecycleReport
        {
            Scope = sceneFilter, AssetsRoot = Path.GetFullPath(assetsRoot), HasExtractedLua = extra.HasExtractedLua,
            TotalNpcs = entries.Count, DefaultHideNpcs = entries.Count(e => e.DefaultHide),
            CategoryCounts = totals, SceneSummaries = sceneSummaries, Npcs = entries,
            UnresolvedDynamicScriptActions = visibilityAudit.UnresolvedTargets
                .Select(u => $"{u.Scene}/script={u.ScriptId}/node={u.NodeId}:{u.Action} ({u.TargetResolution})").ToList(),
            Issues = visibilityAudit.Issues
        };
    }

    private static (Dictionary<ulong, List<string>> Active, Dictionary<ulong, List<string>> Skipped) AnalyzeReconstructed(
        SceneData scene, TableAssetsLoader tables, MissionManager allActiveMissions)
    {
        var active = tables.Population.ResolveReviewed(scene, allActiveMissions, tables.Missions)
            .GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.Select(d => d.Source).ToList());
        var skipped = new Dictionary<ulong, List<string>>();
        foreach (var mission in tables.Missions.All)
        {
            if (!string.IsNullOrEmpty(mission.SceneId) && !string.Equals(mission.SceneId, scene.SceneId, StringComparison.OrdinalIgnoreCase))
                continue;
            var dialogs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var quest in mission.Quests)
            {
                if (!string.IsNullOrEmpty(quest.CompletionDialogId)) dialogs.Add(quest.CompletionDialogId);
                foreach (var obj in quest.Objectives) CollectDialogs(obj.Condition, dialogs);
            }
            foreach (var rep in tables.Population.Replacements.Where(r => r.EntityType == 256 && dialogs.Contains(r.DialogId)))
            {
                var allMatches = scene.Npcs.Where(n => n.EntityDataIdKey == rep.ActorId).ToList();
                if (allMatches.Count == 0) continue;

                if (tables.Population.OriginalPublicActorDemands.Contains(rep.ActorId))
                {
                    foreach (var n in allMatches)
                        NpcLifecycleIndex.AddLink(skipped, n.LevelLogicId,
                            $"mission={mission.MissionId};dialog={rep.DialogId}: excluded (template in OriginalPublicActorDemands)");
                    continue;
                }

                foreach (var owned in allMatches.Where(n => n.BelongLevelScriptId != 0))
                    NpcLifecycleIndex.AddLink(skipped, owned.LevelLogicId,
                        $"mission={mission.MissionId};dialog={rep.DialogId}: excluded (BelongLevelScriptId={owned.BelongLevelScriptId})");

                var unowned = allMatches.Where(n => n.BelongLevelScriptId == 0).ToList();
                if (unowned.Count == 1)
                {
                    NpcLifecycleIndex.AddLink(active, unowned[0].LevelLogicId,
                        $"mission={mission.MissionId};dialog={rep.DialogId};unique-unowned");
                }
                else if (unowned.Count > 1)
                {
                    if (ReconstructedPopulation.TryDisambiguate(unowned, scene, mission.MissionId, mission, rep.DialogId, allActiveMissions, out var unique, out string method))
                    {
                        NpcLifecycleIndex.AddLink(active, unique.LevelLogicId,
                            $"mission={mission.MissionId};dialog={rep.DialogId};disambiguated={method}");
                        foreach (var other in unowned.Where(n => n.LevelLogicId != unique.LevelLogicId))
                            NpcLifecycleIndex.AddLink(skipped, other.LevelLogicId,
                                $"mission={mission.MissionId};dialog={rep.DialogId}: disambiguated to {unique.LevelLogicId} ({method})");
                    }
                    else
                    {
                        foreach (var n in unowned)
                            NpcLifecycleIndex.AddLink(skipped, n.LevelLogicId,
                                $"mission={mission.MissionId};dialog={rep.DialogId}: ambiguous duplicate (matches={unowned.Count})");
                    }
                }
            }
        }
        return (active, skipped);

        static void CollectDialogs(ConditionDefinition? c, HashSet<string> set)
        {
            if (c == null) return;
            if (!string.IsNullOrEmpty(c.DialogId)) set.Add(c.DialogId);
            foreach (var sub in c.SubConditions) CollectDialogs(sub, set);
        }
    }

    private static List<NpcScriptBinding> BuildScriptBindings(string sceneId, LvNpc npc, NpcVisibilityEntry? npcAudit, NpcLifecycleIndex index)
    {
        var list = new List<NpcScriptBinding>();
        if (npcAudit != null)
        {
            foreach (var act in npcAudit.ScriptActions)
            {
                index.ScriptToMissions.TryGetValue((sceneId, act.ScriptId), out var links);
                list.Add(new NpcScriptBinding(
                    act.ScriptId,
                    Path.GetFileName(act.Source),
                    "ScriptAction",
                    act.Action,
                    act.NodeId,
                    act.TargetResolution,
                    act.Paths.Select(p => $"{p.Header}#{p.HeaderId}").Distinct(StringComparer.Ordinal).ToList(),
                    links.Missions?.Order(StringComparer.Ordinal).ToList() ?? [],
                    links.Quests?.Order(StringComparer.Ordinal).ToList() ?? []));
            }
        }
        if (index.ResetScriptsByEntity.TryGetValue((sceneId, npc.LevelLogicId), out var resets))
        {
            foreach (var (sid, srcFile) in resets)
            {
                index.ScriptToMissions.TryGetValue((sceneId, sid), out var links);
                var headers = index.ScriptFacts.GetValueOrDefault((sceneId, sid))?.Headers.Select(h => $"{h.Type}#{h.HeaderId}").ToList() ?? [];
                list.Add(new NpcScriptBinding(sid, srcFile, "ResetAction", "ResetEntity", 0, "resolved", headers,
                    links.Missions?.Order(StringComparer.Ordinal).ToList() ?? [],
                    links.Quests?.Order(StringComparer.Ordinal).ToList() ?? []));
            }
        }
        if (npc.BelongLevelScriptId != 0)
        {
            index.ScriptToMissions.TryGetValue((sceneId, npc.BelongLevelScriptId), out var links);
            var headers = index.ScriptFacts.GetValueOrDefault((sceneId, npc.BelongLevelScriptId))?.Headers
                .Select(h => $"{h.Type}#{h.HeaderId}").ToList() ?? [];
            list.Add(new NpcScriptBinding(
                npc.BelongLevelScriptId,
                index.ScriptSourceFiles.GetValueOrDefault((sceneId, npc.BelongLevelScriptId), string.Empty),
                "BelongLevelScriptId",
                "Owner",
                0,
                "belongLevelScriptId",
                headers,
                links.Missions?.Order(StringComparer.Ordinal).ToList() ?? [],
                links.Quests?.Order(StringComparer.Ordinal).ToList() ?? []));
        }
        return list;
    }

    private static List<NpcDialogBinding> BuildDialogBindings(string templateId, TableAssetsLoader tables, NpcLifecycleIndex index)
    {
        if (!index.ActorDialogs.TryGetValue(templateId, out var raw)) return [];
        return raw.Select(entry =>
        {
            var links = index.DialogToMissions.GetValueOrDefault(entry.DialogId) ?? [];
            var callers = index.DialogCallers.GetValueOrDefault(entry.DialogId)?
                .Select(c => $"{c.SceneId}/{c.ScriptId}").Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList() ?? [];
            bool inDsa = tables.DialogSceneActors.TryGetValue(entry.DialogId, out var dsa) && dsa.NpcIds.Contains(templateId);
            return new NpcDialogBinding(
                entry.DialogId,
                entry.Role,
                inDsa,
                links.Select(l => l.MissionId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList(),
                links.Select(l => l.QuestId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList(),
                callers);
        }).OrderBy(d => d.DialogId, StringComparer.Ordinal).ThenBy(d => d.Role, StringComparer.Ordinal).ToList();
    }

    private static List<NpcCatalogBinding> BuildCatalogBindings(string sceneId, LvNpc npc, NpcLifecycleIndex index)
    {
        var result = new List<NpcCatalogBinding>();
        if (index.TrackingNpcRefs.TryGetValue((sceneId, npc.EntityDataIdKey), out var npcTrack)) result.AddRange(npcTrack);
        if (index.TrackingEntityRefs.TryGetValue((sceneId, npc.LevelLogicId), out var entTrack)) result.AddRange(entTrack);
        if (index.ConditionTargetRefs.TryGetValue((sceneId, npc.LevelLogicId), out var condRef)) result.AddRange(condRef);
        return result.Distinct().OrderBy(b => b.MissionId, StringComparer.Ordinal).ThenBy(b => b.QuestId, StringComparer.Ordinal).ToList();
    }

    private static List<(LvInteractive Entity, string Uid, List<string> Missions, List<string> Quests)> CollectMissionAreas(
        SceneData scene, NpcLifecycleIndex index)
    {
        var list = new List<(LvInteractive, string, List<string>, List<string>)>();
        foreach (var inter in scene.Interactives)
        {
            string? uid = inter.Properties.FirstOrDefault(p => p.Key == "mission_area_uid")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
            if (string.IsNullOrEmpty(uid) && !inter.EntityDataIdKey.Contains("mission_area", StringComparison.OrdinalIgnoreCase)) continue;
            string areaUid = uid ?? string.Empty;
            var links = string.IsNullOrEmpty(areaUid) ? [] : index.AreaToMissions.GetValueOrDefault(areaUid) ?? [];
            list.Add((inter, areaUid,
                links.Select(l => l.MissionId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList(),
                links.Select(l => l.QuestId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList()));
        }
        return list;
    }

    private static List<NpcMissionAreaProximity> FindNearestMissionAreas(
        LvNpc npc, List<(LvInteractive Entity, string Uid, List<string> Missions, List<string> Quests)> areas)
    {
        if (areas.Count == 0) return [];
        var pos = new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z);
        var scored = areas.Select(a =>
        {
            bool inside = SceneTriggerGeometry.Contains(a.Entity, pos);
            float dist = MathF.Round(NpcLifecycleIndex.Distance(npc.Position, a.Entity.Position), 2);
            return new NpcMissionAreaProximity(a.Entity.LevelLogicId, a.Entity.EntityDataIdKey, a.Uid, dist, inside, a.Missions, a.Quests);
        }).OrderByDescending(a => a.InsideArea).ThenBy(a => a.DistanceMeters).ToList();
        var filtered = scored.Where(a => a.InsideArea || a.DistanceMeters <= 50.0f).Take(5).ToList();
        return filtered.Count > 0 ? filtered : [scored[0]];
    }

    private static List<NpcScriptShapeProximity> FindNearbyScriptShapes(SceneData scene, LvNpc npc, NpcLifecycleIndex index)
    {
        var list = new List<NpcScriptShapeProximity>();
        foreach (var script in scene.LevelScripts)
        {
            index.ScriptToMissions.TryGetValue((scene.SceneId, script.ScriptId), out var links);
            var missions = links.Missions?.Order(StringComparer.Ordinal).ToList() ?? [];
            var quests = links.Quests?.Order(StringComparer.Ordinal).ToList() ?? [];
            void Check(IEnumerable<LvShape> shapes, string kind)
            {
                float best = float.MaxValue;
                bool insideAny = false;
                foreach (var s in shapes)
                {
                    float d = NpcLifecycleIndex.DistanceToShape(s, npc.Position);
                    if (d < best) best = d;
                    if (d == 0f) insideAny = true;
                }
                if (best <= 30.0f)
                    list.Add(new NpcScriptShapeProximity(script.ScriptId, kind, MathF.Round(best, 2), insideAny, missions, quests));
            }
            Check(script.StartShapeList, "StartShape");
            Check(script.ActiveShapeList, "ActiveShape");
        }
        return list.OrderBy(s => s.DistanceMeters).ThenBy(s => s.ScriptId).ToList();
    }

    private static List<NpcDuplicateSibling> FindDuplicateSiblings(
        SceneData scene, LvNpc npc, string displayName, Dictionary<ulong, string> displayNames)
    {
        var result = new List<NpcDuplicateSibling>();
        foreach (var other in scene.Npcs.Where(o => o.LevelLogicId != npc.LevelLogicId).OrderBy(o => o.LevelLogicId))
        {
            bool sameTemplate = string.Equals(other.EntityDataIdKey, npc.EntityDataIdKey, StringComparison.OrdinalIgnoreCase);
            string otherName = displayNames[other.LevelLogicId];
            bool sameName = !string.IsNullOrWhiteSpace(displayName) &&
                            string.Equals(otherName, displayName, StringComparison.OrdinalIgnoreCase);
            if (!sameTemplate && !sameName) continue;
            string reason = sameTemplate && sameName ? "same-template+name" : sameTemplate ? "same-template" : "same-display-name";
            result.Add(new NpcDuplicateSibling(other.LevelLogicId, other.EntityDataIdKey, otherName,
                other.DefaultHide, other.BelongLevelScriptId, other.SourceFile, reason));
        }
        return result;
    }

    private static List<string> CollectLuaMentions(ContentSupplementalTables extra, string templateId, string? dialogSelector)
    {
        var mentions = new List<string>();
        foreach (string f in extra.GetLuaMentions(templateId, 8))
            mentions.Add($"{templateId}: {f}");
        if (!string.IsNullOrWhiteSpace(dialogSelector))
            foreach (string f in extra.GetLuaMentions(dialogSelector, 8))
                mentions.Add($"{dialogSelector}: {f}");
        return mentions;
    }

    private static (string Category, string Reason) Classify(
        LvNpc npc,
        List<NpcScriptBinding> scripts,
        List<NpcDialogBinding> dialogs,
        List<NpcCatalogBinding> catalog,
        List<string> reconDemands,
        List<string> reconSkips)
    {
        if (!npc.DefaultHide)
            return (NpcLifecycleCategory.DefaultVisible, "defaultHide=false");
        if (scripts.Any(s => s.ActionType is "ShowEntity" or "ShowEntityList"))
            return (NpcLifecycleCategory.ScriptControlled,
                "LevelScript ShowEntity/ShowEntityList: " + string.Join(", ", scripts.Where(s => s.ActionType is "ShowEntity" or "ShowEntityList").Select(s => $"{s.ScriptId}#{s.NodeId}")));
        bool hasPublicDialogMission = dialogs.Any(d => d.InDialogSceneActors && (d.Missions.Count > 0 || d.Quests.Count > 0));
        bool hasTracking = catalog.Any(c => c.Kind is "Tracking.NpcId" or "Tracking.EntityId");
        if (hasPublicDialogMission || hasTracking)
        {
            var parts = new List<string>();
            if (hasTracking) parts.Add("Tracking=" + string.Join(",", catalog.Where(c => c.Kind is "Tracking.NpcId" or "Tracking.EntityId").Select(c => c.QuestId).Distinct()));
            if (hasPublicDialogMission) parts.Add("PublicDialog=" + string.Join(",", dialogs.Where(d => d.InDialogSceneActors && (d.Missions.Count > 0 || d.Quests.Count > 0)).Select(d => d.DialogId).Distinct()));
            return (NpcLifecycleCategory.QuestTrackingOrPublicDialog, string.Join("; ", parts));
        }
        if (reconDemands.Count > 0)
            return (NpcLifecycleCategory.ReconstructedPopulationActive, string.Join(" | ", reconDemands));
        if (reconSkips.Count > 0)
            return (NpcLifecycleCategory.ReconstructedAmbiguousOrSkipped, string.Join(" | ", reconSkips));
        return (NpcLifecycleCategory.UnownedNoSignal, "defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand");
    }

    private static List<string> BuildIndirectClues(
        LvNpc npc, string dialogSelector, List<NpcMissionAreaProximity> areas,
        List<NpcScriptShapeProximity> shapes, List<string> lua)
    {
        var clues = new List<string>();
        if (!string.IsNullOrEmpty(npc.SourceFile)) clues.Add($"SourceFile={npc.SourceFile}");
        if (npc.BelongLevelScriptId != 0) clues.Add($"BelongLevelScriptId={npc.BelongLevelScriptId}");
        if (!string.IsNullOrEmpty(dialogSelector)) clues.Add($"dialogSelector={dialogSelector}");
        if (areas.Count > 0)
        {
            var a = areas[0];
            string m = a.Missions.Count > 0 ? $" missions=[{string.Join(",", a.Missions)}]" : "";
            clues.Add(string.Create(CultureInfo.InvariantCulture, $"nearestArea={a.MissionAreaUid} ({a.DistanceMeters}m, inside={a.InsideArea}){m}"));
        }
        if (shapes.Count > 0)
        {
            var s = shapes[0];
            clues.Add(string.Create(CultureInfo.InvariantCulture, $"nearestShape=script {s.ScriptId} {s.ShapeKind} ({s.DistanceMeters}m)"));
        }
        if (lua.Count > 0) clues.Add($"lua=[{string.Join("; ", lua.Take(3))}]");
        return clues;
    }
}
