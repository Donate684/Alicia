using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public sealed record RestorationNode(string Id, string Kind, string Source, string Locator, JsonElement Data);
public sealed record RestorationLink(string From, string Relation, string To, string Source, string Evidence);
public sealed class RestorationIndex
{
    public int Version { get; init; } = 1;
    public Dictionary<string, RestorationNode> Nodes { get; } = new(StringComparer.Ordinal);
    public List<RestorationLink> Links { get; } = [];
    public List<string> Findings { get; } = [];
    public Dictionary<string, string> SourceSha256 { get; set; } = [];
    public List<CapabilityRecord> Capabilities { get; set; } = [];

    public static RestorationIndex Build(string assetsRoot)
    {
        var index = new RestorationIndex { SourceSha256 = DiagnosticBundle.FingerprintAssets(assetsRoot) };
        var tables = new TableAssetsLoader(); tables.LoadFromAssets(assetsRoot);
        var levels = new LevelDataLoader(); levels.LoadFromAssets(assetsRoot);
        foreach (var (id, item) in tables.Items) index.Add("item:" + id, "item", "tables/Item.json", id, item);
        foreach (var (id, reward) in tables.Rewards)
        {
            index.Add("reward:" + id, "reward", "tables/RewardTable.json", id, reward);
            foreach (var bundle in reward.ItemBundles) index.Link("reward:" + id, "grants", "item:" + bundle.Id, "tables/RewardTable.json", "count=" + bundle.Count);
        }
        foreach (var (id, doodad) in tables.Doodads)
        {
            index.Add("doodad:" + id, "doodad", "tables/Doodad.json", id, doodad);
            if (!string.IsNullOrEmpty(doodad.BreakedDropRewardId))
                index.Link("doodad:" + id, "grants", "reward:" + doodad.BreakedDropRewardId, "tables/Doodad.json");
            else foreach (var drop in tables.ResolveDoodadBundles(id))
                index.Link("doodad:" + id, "resolved-drop", "item:" + drop.Id, "runtime:TableAssetsLoader.ResolveDoodadBundles", "runtime fallback resolution, not an explicit original reward reference");
        }
        foreach (var guide in tables.Guides.QuestTriggers)
        {
            index.Add("guide:" + guide.GuideGroupId, "guide", "config/guides_catalog.json", guide.GuideGroupId, guide);
            index.Link("quest:" + guide.QuestId, "accepts-guide", "guide:" + guide.GuideGroupId, "config/guides_catalog.json", "server acceptance rule, not full client guide steps");
        }
        foreach (var (id, formula) in tables.ManualCrafts)
        {
            index.Add("formula:" + id, "formula", "tables/FactoryTable.json", id, formula);
            if (!string.IsNullOrEmpty(formula.UnlockItemId)) index.Link("formula:" + id, "requires-blueprint", "item:" + formula.UnlockItemId, "tables/FactoryTable.json");
            foreach (var item in formula.Ingredients) index.Link("formula:" + id, "consumes", "item:" + item.Id, "tables/FactoryTable.json", "count=" + item.Count);
            foreach (var item in formula.Outcomes) index.Link("formula:" + id, "produces", "item:" + item.Id, "tables/FactoryTable.json", "count=" + item.Count);
        }
        foreach (var (id, actors) in tables.DialogSceneActors)
        {
            index.Add("dialog:" + id, "dialog", "config/dialog_scene_actors.json", id, actors);
            foreach (string npcId in actors.NpcIds)
            foreach (var map in levels.Scenes.Values)
            foreach (var npc in map.Npcs.Where(n => n.EntityDataIdKey == npcId))
                index.Link("dialog:" + id, "candidate-public-actor", $"entity:{map.SceneId}/{npc.LevelLogicId}", "config/dialog_scene_actors.json", "template binding; resolve the scene using quest/dialog context");
        }
        foreach (var mission in tables.Missions.All)
        {
            string mid = "mission:" + mission.MissionId;
            index.Add(mid, "mission", "config/missions_catalog.json", mission.MissionId, new { mission.MissionId, mission.SceneId, mission.RewardId });
            if (!string.IsNullOrEmpty(mission.RewardId)) index.Link(mid, "grants", "reward:" + mission.RewardId, "config/missions_catalog.json");
            foreach (var quest in mission.Quests)
            {
                string qid = "quest:" + quest.QuestId;
                index.Add(qid, "quest", "config/missions_catalog.json", quest.QuestId, quest);
                index.Link(mid, "contains", qid, "config/missions_catalog.json");
                if (!string.IsNullOrEmpty(quest.RewardId)) index.Link(qid, "grants", "reward:" + quest.RewardId, "config/missions_catalog.json");
                string scene = quest.LevelId ?? mission.SceneId ?? "";
                foreach (var objective in quest.Objectives)
                {
                    if (objective.Condition != null) index.AddCondition(qid, scene, objective.Condition);
                    foreach (var tracking in objective.Tracking)
                    {
                        if (!string.IsNullOrEmpty(tracking.NpcId))
                            foreach (var map in levels.Scenes.Values.Where(s => s.SceneId == tracking.SceneId))
                            foreach (var npc in map.Npcs.Where(n => n.EntityDataIdKey == tracking.NpcId))
                                index.Link(qid, "tracks-npc", $"entity:{map.SceneId}/{npc.LevelLogicId}", "config/missions_catalog.json");
                    }
                }
            }
        }
        foreach (var scene in levels.Scenes.Values)
        {
            foreach (var entity in scene.Interactives.Cast<LvEntityBase>().Concat(scene.Npcs).Concat(scene.Enemies))
            {
                string id = $"entity:{scene.SceneId}/{entity.LevelLogicId}";
                index.Add(id, "entity", "config/level_data", scene.SceneId + "/" + entity.LevelLogicId, entity);
                if (entity.BelongLevelScriptId > 0) index.Link(id, "owned-by", $"script:{scene.SceneId}/{entity.BelongLevelScriptId}", "config/level_data");
                if (entity is LvInteractive zone && entity.EntityDataIdKey == "int_teleport_zone")
                {
                    string? targetScene = zone.Properties.FirstOrDefault(p => p.Key == "scene_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
                    long targetLogic = zone.Properties.FirstOrDefault(p => p.Key == "target_logic_id")?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? 0;
                    if (targetScene != null && targetLogic > 0) index.Link(id, "travels-to", $"entity:{targetScene}/{targetLogic}", "config/level_data", "scene_id + target_logic_id");
                }
                if (entity is LvInteractive interactive)
                    foreach (var property in interactive.Properties)
                    foreach (var value in property.Value?.ValueArray ?? [])
                    {
                        string? reference = value.ValueString;
                        if (reference?.StartsWith("picks_", StringComparison.Ordinal) == true) index.Link(id, "has-doodad", "doodad:" + reference, "config/level_data");
                        if (reference?.StartsWith("reward_", StringComparison.Ordinal) == true) index.Link(id, "grants", "reward:" + reference, "config/level_data");
                    }
            }
            foreach (var script in scene.LevelScripts)
            {
                string id = $"script:{scene.SceneId}/{script.ScriptId}";
                index.Add(id, "script", "config/level_data", scene.SceneId + "/" + script.ScriptId,
                    new { script.ScriptId, script.RefActionMapPath, script.StartShapeList, script.ActiveShapeList });
                if (string.IsNullOrEmpty(script.EmbeddedActionMap)) { index.Findings.Add(id + ": external/empty graph needs resolution."); continue; }
                try
                {
                    using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
                    var map = doc.RootElement.GetProperty("dataMap");
                    foreach (string list in new[] { "headerList", "actionList", "getterList" })
                    {
                        if (!map.TryGetProperty(list, out var nodes)) continue;
                        int ordinal = 0;
                        foreach (var node in nodes.EnumerateArray())
                        {
                            string nid = id + "/" + list + "/" + ordinal++;
                            index.Add(nid, "graph-node", "config/level_data", nid, node);
                            index.Link(id, "contains-node", nid, "config/level_data");
                            index.ScanGraphReferences(nid, scene.SceneId, node);
                        }
                    }
                }
                catch (JsonException ex) { index.Findings.Add(id + ": " + ex.Message); }
            }
        }
        foreach (var link in index.Links.Where(l => !index.Nodes.ContainsKey(l.To)).ToList())
        {
            // Dialog IDs and runtime-only nodes are references, not proof of missing source assets.
            if (!link.To.StartsWith("dialog:", StringComparison.Ordinal)) index.Findings.Add("Unresolved reference: " + link.From + " -> " + link.To + " (" + link.Evidence + ")");
        }
        var audit = ScriptGraphAudit.AnalyzeDirectory(Path.Combine(assetsRoot, "config", "level_data"));
        index.Findings.AddRange(audit.SourceIssues.Select(i => i.Path + ": " + i.Message));
        index.Findings.AddRange(audit.Graphs.SelectMany(g => g.Issues.Select(i => $"{g.Source}/{g.ScriptId}/{i.Path}: {i.Message}")));
        index.Capabilities = CapabilityRecord.Build(audit);
        return index;
    }
    private void Add(string id, string kind, string source, string locator, object data) =>
        Nodes[id] = new(id, kind, source, locator, JsonSerializer.SerializeToElement(data, data.GetType(), DiagnosticJson.Options));
    private void Link(string from, string relation, string to, string source, string evidence = "exported-reference") => Links.Add(new(from, relation, to, source, evidence));
    private void AddCondition(string owner, string scene, ConditionDefinition c)
    {
        string source = "config/missions_catalog.json";
        if (c.ScriptId.HasValue) Link(owner, "checks-script", $"script:{c.SceneId ?? scene}/{c.ScriptId}", source);
        if (c.TargetId.HasValue) Link(owner, "checks-entity", $"entity:{c.SceneId ?? scene}/{c.TargetId}", source);
        foreach (int target in c.TargetIds) Link(owner, "checks-entity", $"entity:{c.SceneId ?? scene}/{target}", source);
        if (!string.IsNullOrEmpty(c.DialogId)) Link(owner, "requires-dialog", "dialog:" + c.DialogId, source);
        if (!string.IsNullOrEmpty(c.GuideGroupId)) Link(owner, "requires-guide", "guide:" + c.GuideGroupId, source);
        if (!string.IsNullOrEmpty(c.ItemId)) Link(owner, "requires-item", "item:" + c.ItemId, source);
        if (!string.IsNullOrEmpty(c.TargetQuestId)) Link(owner, "requires-quest", "quest:" + c.TargetQuestId, source);
        if (!string.IsNullOrEmpty(c.TargetMissionId)) Link(owner, "requires-mission", "mission:" + c.TargetMissionId, source);
        foreach (var child in c.SubConditions) AddCondition(owner, scene, child);
    }
    private void ScanGraphReferences(string owner, string scene, JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            if (value.TryGetProperty("logicId", out var id) && id.TryGetUInt64(out ulong logic) && logic > 0)
                Link(owner, "references-entity", $"entity:{scene}/{logic}", "config/level_data", "scene-local-assumption; verify cross-scene parameters");
            foreach (var property in value.EnumerateObject()) ScanGraphReferences(owner, scene, property.Value);
        }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var child in value.EnumerateArray()) ScanGraphReferences(owner, scene, child);
        else if (value.ValueKind == JsonValueKind.String)
        {
            string text = value.GetString()!;
            string? kind = text.StartsWith("mission_", StringComparison.Ordinal) ? (Nodes.ContainsKey("quest:" + text) || text.Contains("_q#", StringComparison.Ordinal) ? "quest" : "mission") :
                text.StartsWith("dlg_", StringComparison.Ordinal) ? "dialog" : text.StartsWith("item_", StringComparison.Ordinal) ? "item" :
                text.StartsWith("reward_", StringComparison.Ordinal) ? "reward" : null;
            if (kind != null) Link(owner, "references", kind + ":" + text, "config/level_data");
        }
    }
    public IReadOnlyList<RestorationLink> Related(string id, int depth = 2, int limit = 500)
    {
        var frontier = new HashSet<string>(StringComparer.Ordinal) { id }; var seen = new HashSet<string>(frontier, StringComparer.Ordinal);
        var result = new HashSet<RestorationLink>();
        for (int i = 0; i < Math.Clamp(depth, 1, 4) && result.Count < limit; i++)
        {
            var next = new HashSet<string>(StringComparer.Ordinal);
            foreach (var edge in Links.Where(l => frontier.Contains(l.From) || frontier.Contains(l.To)))
            {
                result.Add(edge); if (result.Count >= limit) break;
                if (seen.Add(edge.From)) next.Add(edge.From); if (seen.Add(edge.To)) next.Add(edge.To);
            }
            frontier = next;
        }
        return result.OrderBy(l => l.From, StringComparer.Ordinal).ThenBy(l => l.To, StringComparer.Ordinal).ToList();
    }
}
