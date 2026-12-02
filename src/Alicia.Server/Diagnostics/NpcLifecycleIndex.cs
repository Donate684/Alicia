using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

internal sealed class NpcLifecycleIndex
{
    public Dictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> ScriptFacts { get; }
    public Dictionary<string, List<(string MissionId, string QuestId)>> DialogToMissions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<(string MissionId, string QuestId)>> AreaToMissions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<(string SceneId, int ScriptId), (HashSet<string> Missions, HashSet<string> Quests)> ScriptToMissions { get; } = [];
    public Dictionary<string, List<(string SceneId, int ScriptId)>> DialogCallers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<(string SceneId, string NpcId), List<NpcCatalogBinding>> TrackingNpcRefs { get; } = [];
    public Dictionary<(string SceneId, ulong EntityId), List<NpcCatalogBinding>> TrackingEntityRefs { get; } = [];
    public Dictionary<(string SceneId, ulong TargetId), List<NpcCatalogBinding>> ConditionTargetRefs { get; } = [];
    public Dictionary<string, List<(string DialogId, string Role)>> ActorDialogs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<(string SceneId, ulong EntityId), List<(int ScriptId, string SourceFile)>> ResetScriptsByEntity { get; } = [];
    public Dictionary<(string SceneId, int ScriptId), string> ScriptSourceFiles { get; } = [];

    private NpcLifecycleIndex(Dictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> scriptFacts) =>
        ScriptFacts = scriptFacts;

    public static NpcLifecycleIndex Build(string assetsRoot, LevelDataLoader levels, TableAssetsLoader tables)
    {
        var index = new NpcLifecycleIndex(ContentScriptExtractor.ExtractAll(levels));
        index.IndexScriptSourceFiles(assetsRoot);
        index.IndexMissions(tables);
        index.IndexScripts(tables);
        index.IndexDialogs(assetsRoot, tables);
        return index;
    }

    private void IndexScriptSourceFiles(string assetsRoot)
    {
        string levelDir = Path.Combine(assetsRoot, "config", "level_data");
        if (!Directory.Exists(levelDir)) return;
        foreach (string path in Directory.EnumerateFiles(levelDir, "*lv_data*.json").Order(StringComparer.Ordinal))
        {
            try
            {
                var file = JsonSerializer.Deserialize<LvDataFile>(File.ReadAllText(path));
                if (file == null || string.IsNullOrWhiteSpace(file.SceneId)) continue;
                string name = Path.GetFileName(path);
                foreach (var s in file.LevelScripts)
                    ScriptSourceFiles[(file.SceneId, s.ScriptId)] = name;
            }
            catch (JsonException) { }
        }
    }

    private void IndexMissions(TableAssetsLoader tables)
    {
        foreach (var mission in tables.Missions.All)
        {
            foreach (var quest in mission.Quests)
            {
                string questScene = quest.LevelId ?? quest.MissionAreaLevelId ?? mission.SceneId ?? string.Empty;
                if (!string.IsNullOrEmpty(quest.CompletionDialogId))
                    AddLink(DialogToMissions, quest.CompletionDialogId, (mission.MissionId, quest.QuestId));
                if (tables.Missions.DialogEvidence.Resolve(mission, quest, null) is { Length: > 0 } evDlg)
                    AddLink(DialogToMissions, evDlg, (mission.MissionId, quest.QuestId));
                if (!string.IsNullOrEmpty(quest.EnterMissionAreaId))
                    AddLink(AreaToMissions, quest.EnterMissionAreaId, (mission.MissionId, quest.QuestId));

                foreach (var obj in quest.Objectives)
                {
                    foreach (var tr in obj.Tracking)
                    {
                        string trScene = string.IsNullOrEmpty(tr.SceneId) ? questScene : tr.SceneId;
                        if (tr.Type == "NPCTrackingInfo" && !string.IsNullOrEmpty(tr.NpcId))
                            AddLink(TrackingNpcRefs, (trScene, tr.NpcId), new("Tracking.NpcId", mission.MissionId, quest.QuestId, $"scene={trScene}"));
                        else if (tr.Type == "EntityTrackingInfo" && tr.EntityId > 0)
                            AddLink(TrackingEntityRefs, (trScene, tr.EntityId), new("Tracking.EntityId", mission.MissionId, quest.QuestId, $"scene={trScene}"));
                    }
                    IndexCondition(obj.Condition, mission.MissionId, quest.QuestId, questScene);
                }
            }
        }
    }

    private void IndexCondition(ConditionDefinition? cond, string missionId, string questId, string fallbackScene)
    {
        if (cond == null) return;
        string scene = string.IsNullOrEmpty(cond.SceneId) ? fallbackScene : cond.SceneId;
        if (!string.IsNullOrEmpty(cond.DialogId))
            AddLink(DialogToMissions, cond.DialogId, (missionId, questId));
        if (!string.IsNullOrEmpty(cond.AreaId))
            AddLink(AreaToMissions, cond.AreaId, (missionId, questId));
        if (cond.ScriptId is int sid && !string.IsNullOrEmpty(scene))
            AddScriptLink(scene, sid, missionId, questId);
        if (cond.TargetId is > 0 && !string.IsNullOrEmpty(scene))
            AddLink(ConditionTargetRefs, (scene, (ulong)cond.TargetId.Value), new("Condition.TargetId", missionId, questId, cond.Type));
        foreach (int tid in cond.TargetIds)
            if (tid > 0 && !string.IsNullOrEmpty(scene))
                AddLink(ConditionTargetRefs, (scene, (ulong)tid), new("Condition.TargetId", missionId, questId, cond.Type));
        foreach (var child in cond.SubConditions)
            IndexCondition(child, missionId, questId, fallbackScene);
    }

    private void IndexScripts(TableAssetsLoader tables)
    {
        foreach (var ((sceneId, scriptId), sf) in ScriptFacts)
        {
            foreach (string mid in sf.ReferencedMissions)
                AddScriptLink(sceneId, scriptId, mid, null);
            foreach (string qid in sf.ReferencedQuests)
                AddScriptLink(sceneId, scriptId, tables.Missions.GetQuestOwner(qid)?.MissionId, qid);
            foreach (string dlg in sf.DialogIds)
            {
                AddLink(DialogCallers, dlg, (sceneId, scriptId));
                if (DialogToMissions.TryGetValue(dlg, out var links))
                    foreach (var (mid, qid) in links)
                        AddScriptLink(sceneId, scriptId, mid, qid);
            }
            string srcFile = ScriptSourceFiles.GetValueOrDefault((sceneId, scriptId), string.Empty);
            foreach (ulong eid in sf.ResetEntities)
                AddLink(ResetScriptsByEntity, (sceneId, eid), (scriptId, srcFile));
        }
    }

    private void IndexDialogs(string assetsRoot, TableAssetsLoader tables)
    {
        string dialogDir = Path.Combine(assetsRoot, "config", "dialog");
        if (Directory.Exists(dialogDir))
        {
            foreach (string path in Directory.EnumerateFiles(dialogDir, "*.json").Order(StringComparer.Ordinal))
            {
                string dialogId = Path.GetFileNameWithoutExtension(path);
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(path));
                    if (!doc.RootElement.TryGetProperty("derivedData", out var dd) || dd.ValueKind != JsonValueKind.Object) continue;
                    ReadActorList(dd, "actors", "actorId", dialogId, "actors");
                    ReadActorList(dd, "hideActors", "actorId", dialogId, "hideActors");
                    ReadActorList(dd, "privateActors", "templateId", dialogId, "privateActors");
                }
                catch (JsonException) { }
            }
        }
        foreach (var (dialogId, def) in tables.DialogSceneActors)
            foreach (string npcId in def.NpcIds)
                AddLink(ActorDialogs, npcId, (dialogId, "dialog_scene_actors"));
    }

    private void ReadActorList(JsonElement dd, string prop, string keyProp, string dialogId, string role)
    {
        if (!dd.TryGetProperty(prop, out var arr) || arr.ValueKind != JsonValueKind.Array) return;
        foreach (var item in arr.EnumerateArray())
            if (item.TryGetProperty(keyProp, out var idEl) && idEl.GetString() is { Length: > 0 } actorId)
                AddLink(ActorDialogs, actorId, (dialogId, role));
    }

    private void AddScriptLink(string sceneId, int scriptId, string? missionId, string? questId)
    {
        if (!ScriptToMissions.TryGetValue((sceneId, scriptId), out var set))
            ScriptToMissions[(sceneId, scriptId)] = set = (new(StringComparer.OrdinalIgnoreCase), new(StringComparer.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(missionId)) set.Missions.Add(missionId);
        if (!string.IsNullOrEmpty(questId)) set.Quests.Add(questId);
    }

    internal static void AddLink<TKey, TVal>(Dictionary<TKey, List<TVal>> map, TKey key, TVal val) where TKey : notnull
    {
        if (!map.TryGetValue(key, out var list)) map[key] = list = [];
        if (!list.Contains(val)) list.Add(val);
    }

    public static float Distance(LvVector3 a, LvVector3 b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public static float DistanceToShape(LvShape shape, LvVector3 pos)
    {
        if (LevelScriptManager.ShapeContains(shape, new Vector(pos.X, pos.Y, pos.Z)))
            return 0f;
        float dx = pos.X - shape.Offset.X, dy = pos.Y - shape.Offset.Y, dz = pos.Z - shape.Offset.Z;
        if (shape.ShapeType == 1 && shape.Size != null && (shape.Size.X > 0 || shape.Size.Z > 0))
        {
            float ex = MathF.Max(0f, MathF.Abs(dx) - shape.Size.X * 0.5f);
            float ey = shape.Size.Y > 0 ? MathF.Max(0f, MathF.Abs(dy) - shape.Size.Y * 0.5f) : 0f;
            float ez = MathF.Max(0f, MathF.Abs(dz) - shape.Size.Z * 0.5f);
            return MathF.Sqrt(ex * ex + ey * ey + ez * ez);
        }
        return MathF.Max(0f, MathF.Sqrt(dx * dx + dy * dy + dz * dz) - MathF.Max(0f, shape.Radius));
    }
}
