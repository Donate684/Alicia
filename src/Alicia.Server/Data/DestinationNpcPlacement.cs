using Alicia.Core.Network.Packets;
using Alicia.Server.Game;

namespace Alicia.Server.Data;

public static class DestinationNpcPlacement
{
    public static LvNpc? Resolve(SceneData scene, ConditionDefinition? condition)
    {
        if (condition is not { Type: "ReachDestination", AreaId: { Length: > 0 } areaId } ||
            condition.SceneId != scene.SceneId || scene.FindInteractiveByMissionArea(areaId) is not { } area ||
            !area.SourceFile.Contains("_lv_data_sub_mission_", StringComparison.Ordinal)) return null;

        // Reconstruct only a single placement at the authored objective centre (one metre tolerance).
        LvNpc? match = null;
        foreach (var npc in scene.Npcs.Where(n => n.SourceFile == area.SourceFile))
        {
            var point = new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z);
            if (EntityDemandAndJournalTracker.DistanceSq(area.Position, point) > 1 ||
                !SceneTriggerGeometry.Contains(area, point)) continue;
            if (match != null) return null;
            match = npc;
        }
        return match is { DefaultHide: true, BelongLevelScriptId: 0 } ? match : null;
    }
}
