using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // TAlpha CollectNpcSpawnData ignores CommonInfo.position/rotation. Its script
    // SetNpcPosRot needs a live actor/controller and silently does nothing if absent.
    // Materialize the next quest's actors/areas before publishing lifecycle events.
    private async Task PrepareQuestActorsBeforeNotificationsAsync(Stream stream, SceneInterestManager interest,
        SceneData scene, MissionUpdateResult update, CancellationToken ct)
    {
        if (!update.StateUpdates.Any(q => q.QuestState == 2) ||
            update.NewlyAcceptedMissions.Any(m => !string.IsNullOrEmpty(m.SceneId) &&
                !string.Equals(m.SceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))) return;

        await SyncReconstructedPopulationAsync(stream, interest, scene, ct);
        var ids = CollectMissionRequiredEntityIds(interest.CurrentScene, scene, interest)
            .Where(scene.NpcsById.ContainsKey).ToHashSet();
        // Client quest-start actions can subscribe to these areas immediately on
        // Processing. Do not expose unrelated interactives, enemies or story gates.
        foreach (string area in interest.Missions.GetRequiredMissionAreaIds(_tables.Missions, interest.CurrentScene))
            if (scene.FindInteractiveByMissionArea(area) is { } entity) ids.Add(entity.LevelLogicId);

        var placement = interest.LevelScripts.ResolveTrackedNpcPlacement(scene, ids, interest.Missions.IsQuestProcessing);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], placement, ct);
        var enter = interest.RevealEntities(scene, ids);
        interest.RecordNpcVisibilityDecision(scene, ids, true, "quest-actors-before-notifications", enter: enter);
        if (enter == null) return;
        await SendEntityEnterAsync(stream, interest, enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }
}
