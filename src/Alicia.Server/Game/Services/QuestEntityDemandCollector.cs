using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class QuestEntityDemandCollector
{
    internal static Dictionary<ulong, string> Collect(string sceneName, SceneData sceneData,
        SceneInterestManager interest, TableAssetsLoader tables)
    {
        var demands = new Dictionary<ulong, string>();
        void AddDemand(ulong id, string source)
        {
            if (interest.IsEntityDead(id) || !sceneData.NpcsById.ContainsKey(id)) return;
            if (sceneName == FungusSideMission.Map && id == 110003 &&
                !interest.Missions.IsQuestProcessing(FungusSideMission.FinalTalk)) return;
            demands[id] = demands.TryGetValue(id, out string? existing) && !existing.Contains(source, StringComparison.Ordinal)
                ? $"{existing} | {source}"
                : source;
        }

        foreach (string dialogId in interest.Missions.GetRequiredDialogIds(tables.Missions, sceneName))
        {
            if (!tables.DialogSceneActors.TryGetValue(dialogId, out var participants)) continue;
            foreach (var npc in sceneData.Npcs.Where(n => participants.NpcIds.Contains(n.EntityDataIdKey)))
                AddDemand(npc.LevelLogicId, $"quest-dialog:{dialogId}");
        }

        foreach (ulong id in interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, sceneName, sceneData))
            AddDemand(id, "quest-tracking");
        foreach (var quest in interest.Missions.ActiveQuests.Values.Where(q => q.QuestState == 2))
        {
            var definition = interest.Missions.ResolveQuestDefinition(quest.QuestId, tables.Missions);
            if (definition == null) continue;
            foreach (var objective in definition.Objectives)
            {
                var condition = objective.Condition;
                if (condition != null && quest.Objectives.GetValueOrDefault(condition.ConditionId)?.IsComplete != true &&
                    DestinationNpcPlacement.Resolve(sceneData, condition) is { } npc)
                    AddDemand(npc.LevelLogicId, $"reconstructed-destination:{quest.QuestId}/{condition.AreaId}");
            }
        }
        foreach (ulong id in RemainingSideMissionWorld.Demands(sceneName, interest, tables.Missions))
        {
            AddDemand(id, "side-mission-placement");
            AddAreaDemand(id);
        }

        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(tables.Missions, sceneName, tables.Guides))
            if (sceneData.FindInteractiveByMissionArea(areaId) is { } area)
                AddAreaDemand(area.LevelLogicId);
        foreach (ulong id in interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, sceneName, sceneData))
            AddAreaDemand(id);

        void AddAreaDemand(ulong id)
        {
            if (sceneData.InteractivesById.GetValueOrDefault(id) is { IsQuestDemandArea: true })
                demands.TryAdd(id, "quest-area");
        }

        // The native invitation radio is gated by completion of e1m8 in script 80000.
        // The exported graph shows the radio trigger, but omits who reveals its NPC.
        if (sceneName == ReadingSideMission.Map && ReadingSideMission.HasAuthoredEntry(tables.Missions) &&
            interest.Missions.GetScriptMissionState(ReadingSideMission.StoryGate) == 3 &&
            interest.Missions.GetScriptMissionState(ReadingSideMission.Mission) is 0 or 2 &&
            sceneData.NpcsById.GetValueOrDefault(ReadingSideMission.Tassia) is { EntityDataIdKey: "npc_3009_male01_g01_i002" })
            AddDemand(ReadingSideMission.Tassia, "reading-side-mission");

        // The native invitation radio is guarded by e2m1 in the Quarry's script 30000.
        if (sceneName == ScottSideMission.Map && ScottSideMission.IsAvailable(tables.Missions) &&
            interest.Missions.GetScriptMissionState(ScottSideMission.StoryGate) == 3 &&
            interest.Missions.GetScriptMissionState(ScottSideMission.Mission) is 0 or 2 &&
            sceneData.NpcsById.GetValueOrDefault(ScottSideMission.Scott) is { EntityDataIdKey: "npc_0043_scout_g01_i011" })
            AddDemand(ScottSideMission.Scott, "scott-side-mission");

        return demands;
    }
}
