using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task<bool> TryResumeStoryTravelAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        if (interest.PendingTeleportOnSceneLoad) return false;
        var candidates = _tables.Missions.TravelStages.Where(rule =>
            string.Equals(rule.SourceScene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.GetScriptMissionState(rule.MissionId) == 2 &&
            interest.Missions.IsQuestProcessing(rule.WaitingQuestId) &&
            interest.Missions.IsQuestCompletedOrPassed(rule.PrerequisiteQuestId, _tables.Missions)).ToList();
        if (candidates.Count != 1) return false;
        var travel = candidates[0];
        if (_tables.GetSceneId(travel.DestinationScene) == 0 || _levelData.GetScene(travel.DestinationScene) == null ||
            !_tables.SceneDefinitions.TryGetValue(travel.DestinationScene, out var scene) ||
            scene.PlayerInitPos is not { } position || scene.PlayerInitRot is not { } rotation ||
            !float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !float.IsFinite(rotation.X) || !float.IsFinite(rotation.Y) || !float.IsFinite(rotation.Z)) return false;
        // Use authored scene arrival, not cutscene-private actor poses, GM coords,
        // or a startup squad override. This transition preserves the current team.
        var spawn = new SceneSpawn(new Vector(position.X, position.Y, position.Z),
            new Vector(rotation.X, rotation.Y, rotation.Z), null);
        await TransitionToSceneForStoryWithSpawnAsync(stream, interest, travel.DestinationScene, travel.MissionId, spawn, ct);
        return true;
    }
}
