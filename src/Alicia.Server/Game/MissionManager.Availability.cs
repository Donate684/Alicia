using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public MissionUpdateResult ReconcileAutomaticSideMissions(MissionConfigLoader catalog, RoleBaseInfo? role)
    {
        var result = new MissionUpdateResult();
        foreach (var definition in catalog.All)
        {
            if (_missions.ContainsKey(definition.MissionId) || !CanAcceptSourceSideMission(definition, catalog)) continue;
            string tracked = TrackMissionId;
            AcceptMissionInternal(definition.MissionId, catalog, role, result, setTrack: false);
            TrackMissionId = tracked; // Availability never starts tracking/travel, even with no tracked mission.
        }
        return result;
    }

    private bool CanAcceptSourceSideMission(MissionDefinition definition, MissionConfigLoader catalog)
    {
        var entry = catalog.AcceptanceEvidence.Resolve(definition);
        if (entry == null) return false;
        return entry.Condition.Type switch
        {
            "CheckQuestState" => GetScriptQuestState(entry.Condition.TargetId, catalog) == 3,
            "CheckMissionState" => GetScriptMissionState(entry.Condition.TargetId) == 3,
            _ => false
        };
    }

    // Cross-mission objectives react to actual persisted state; completing a side
    // mission is distinct from satisfying it because the story needs that mission.
    public MissionUpdateResult EvaluateStoryStateConditions(MissionConfigLoader catalog, RoleBaseInfo? role)
    {
        var aggregate = new MissionUpdateResult();
        for (int pass = 0; pass < 32; pass++)
        {
            var update = EvaluateMatchingConditions(catalog, role, condition =>
            {
                int? actual = condition.Type switch
                {
                    "CheckMissionState" when !string.IsNullOrEmpty(condition.TargetMissionId) => GetScriptMissionState(condition.TargetMissionId),
                    "CheckQuestState" when !string.IsNullOrEmpty(condition.TargetQuestId) => GetScriptQuestState(condition.TargetQuestId, catalog),
                    _ => null
                };
                if (actual == null || condition.TargetInt == null) return null;
                bool? matches = condition.CompareOp switch
                {
                    null or 0 => actual == condition.TargetInt,
                    1 => actual != condition.TargetInt,
                    2 => actual > condition.TargetInt,
                    3 => actual >= condition.TargetInt,
                    4 => actual < condition.TargetInt,
                    5 => actual <= condition.TargetInt,
                    _ => null
                };
                return matches == true ? 1 : null;
            });
            if (!update.HasAnyChange) break;
            aggregate.AbsorbChild(update);
        }
        return aggregate;
    }
}
