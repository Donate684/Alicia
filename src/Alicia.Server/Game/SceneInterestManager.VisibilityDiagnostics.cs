using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record NpcVisibilityDecision(long Sequence, string Scene, ulong Id, bool RequestedVisible,
    string Source, string Outcome, string Eligibility)
{
    public int EntityType { get; init; }
}

public sealed partial class SceneInterestManager
{
    private readonly Queue<NpcVisibilityDecision> _npcVisibilityDecisions = new();
    private long _npcVisibilityDecisionSequence;
    public IReadOnlyList<NpcVisibilityDecision> EntityVisibilityDecisions => _npcVisibilityDecisions.ToArray();
    public IReadOnlyList<NpcVisibilityDecision> NpcVisibilityDecisions => _npcVisibilityDecisions.Where(d => d.EntityType == 256).ToArray();

    // Packet preparation is deliberately not labelled delivery/rendering. The
    // recording's outgoing frame list supplies the independent wire evidence.
    public void RecordNpcVisibilityDecision(SceneData? scene, IEnumerable<ulong> ids, bool show,
        string source, ScObjectEnterView? enter = null, ScObjectLeaveView? leave = null)
    {
        if (scene == null) return;
        foreach (ulong id in ids.Distinct())
        {
            var entity = FindSceneEntity(scene, id);
            if (entity == null) continue;
            string outcome = show
                ? enter?.Detail is { } detail && (detail.NpcList.Any(n => n.CommonInfo?.Id == id) ||
                    detail.MonsterList.Any(n => n.CommonInfo?.Id == id) || detail.InteractiveList.Any(n => n.CommonInfo?.Id == id)) ? "enter-prepared" :
                    IsEntityDead(id) ? "suppressed-dead" : IsEntityVisible(id) ? "already-streamed-no-duplicate" : "not-materialized"
                : leave?.ObjList.Any(o => o.ObjId == id) == true ? "leave-prepared" : "hidden-without-leave";
            _npcVisibilityDecisions.Enqueue(new(++_npcVisibilityDecisionSequence, scene.SceneId, id, show,
                source.Length > 256 ? source[..256] : source, outcome, GetEntityVisibilityReason(entity))
                { EntityType = entity.EntityType });
            while (_npcVisibilityDecisions.Count > 256) _npcVisibilityDecisions.Dequeue();
        }
    }
}
