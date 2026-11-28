using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    // A default quest waits only until a real visible area stage starts. Keeping both
    // Processing makes native GetProcessingQuestId select the empty default entry.
    private List<QuestDefinition> GetPendingAreaStarts(MissionConfigLoader catalog, string sceneName)
    {
        var result = new List<QuestDefinition>();
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            if (definition == null) continue;
            if (!definition.Quests.Any(q => q.OrdinalKey == "default" && q.TriggerReason == 4 && q.Objectives.Count == 0))
                continue;
            var active = definition.Quests.Where(q => !q.Hidden && IsQuestProcessing(q.QuestId)).ToList();
            var concrete = active.Where(q => q.OrdinalKey != "default").ToList();
            foreach (var parent in concrete.Count > 0 ? concrete : active.Where(q =>
                         q.OrdinalKey == "default" && q.TriggerReason == 4 && q.Objectives.Count == 0).ToList())
            {
                int index = definition.Quests.IndexOf(parent);
                foreach (var candidate in definition.Quests.Skip(index + 1))
                {
                    // Concrete stages expose only their linked hidden entries. A default entry
                    // also exposes the first visible stage, without exposing later parts of the map.
                    if (!candidate.Hidden && parent.OrdinalKey != "default") break;
                    if (candidate.TriggerReason == 4 && !string.IsNullOrEmpty(candidate.EnterMissionAreaId) &&
                        string.Equals(candidate.MissionAreaLevelId ?? candidate.LevelId ?? definition.SceneId,
                            sceneName, StringComparison.OrdinalIgnoreCase) &&
                        !_curQuests.ContainsKey(candidate.QuestId) && !IsQuestCompletedOrPassed(candidate.QuestId, catalog))
                        result.Add(candidate);
                    if (!candidate.Hidden) break;
                }
            }
        }
        return result;
    }

    public MissionUpdateResult EvaluateAreaQuestStarts(string sceneName, Vector leaderPosition,
        SceneData? scene, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        if (scene == null || !string.Equals(scene.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return result;
        foreach (var definition in GetPendingAreaStarts(catalog, sceneName))
        {
            var area = scene.FindInteractiveByMissionArea(definition.EnterMissionAreaId!);
            if (area == null || !ContainsLeader(area, leaderPosition)) continue;
            var quest = BuildQuestProgress(definition);
            _curQuests[quest.QuestId] = quest;
            result.AbsorbChild(ReconcileAreaEntryQuests(catalog, roleInfo));
            result.StateUpdates.Add(new() { QuestId = quest.QuestId, QuestState = 2, RoleBaseInfo = roleInfo });
            result.NotifyObjectiveUpdates.Add(new() { QuestId = quest.QuestId, QuestObjectives = [.. quest.Objectives.Values] });

            // Only an actual entry satisfies ReachDestination. Other objectives (such as
            // script 10003.isDone) remain pending for the original client cutscene.
            result.AbsorbChild(EvaluateAreaEnteredConditions(sceneName, definition.EnterMissionAreaId!, catalog, roleInfo));
            if (definition.Hidden && quest.QuestState == 3)
                _curQuests[quest.QuestId] = quest; // Retain completion across reload; do not replay a one-shot radio entry.
        }
        return result;
    }

    private MissionUpdateResult ReconcileAreaEntryQuests(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            var entry = definition?.Quests.FirstOrDefault(q => q.OrdinalKey == "default" &&
                q.TriggerReason == 4 && q.AutoSucceed && q.Objectives.Count == 0);
            if (entry == null || !IsQuestProcessing(entry.QuestId) ||
                !definition!.Quests.Any(q => !q.Hidden && q.OrdinalKey != "default" && IsQuestProcessing(q.QuestId)))
                continue;
            // The real stage is already accepted. Retire only its empty setup entry;
            // do not advance, grant rewards, or touch any actual objective.
            _curQuests[entry.QuestId].QuestState = 3;
            result.StateUpdates.Add(new() { QuestId = entry.QuestId, QuestState = 3, RoleBaseInfo = roleInfo });
        }
        return result;
    }

    private static bool ContainsLeader(LvInteractive area, Vector position)
    {
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !area.ComponentProperties.TryGetValue("TriggerObserver", out var properties)) return false;
        var size = properties.FirstOrDefault(p => p.Key == "size")?.Value?.ValueArray;
        if (size == null || size.Count != 3) return false;
        float x = BitConverter.Int32BitsToSingle((int)size[0].ValueBit64) * Math.Abs(area.Scale.X) / 2;
        float y = BitConverter.Int32BitsToSingle((int)size[1].ValueBit64) * Math.Abs(area.Scale.Y) / 2;
        float z = BitConverter.Int32BitsToSingle((int)size[2].ValueBit64) * Math.Abs(area.Scale.Z) / 2;
        if (!float.IsFinite(x) || !float.IsFinite(y) || !float.IsFinite(z) || x <= 0 || y <= 0 || z <= 0) return false;
        double angle = area.Rotation.Y * Math.PI / 180;
        double dx = position.X - area.Position.X, dz = position.Z - area.Position.Z;
        return Math.Abs(dx * Math.Cos(angle) - dz * Math.Sin(angle)) <= x &&
            Math.Abs(position.Y - area.Position.Y) <= y &&
            Math.Abs(dx * Math.Sin(angle) + dz * Math.Cos(angle)) <= z;
    }
}
