using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Tracks transient reconstructed/quest entity demands, NPC transform overrides,
/// entity packet DTO construction, and the bounded visibility decision journal.
/// </summary>
internal sealed class EntityDemandAndJournalTracker
{
    private readonly Dictionary<string, Dictionary<ulong, NpcTransform>> _npcTransforms = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, string>> _populationDemands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, string>> _questDemands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<NpcVisibilityDecision> _npcVisibilityDecisions = new();
    private long _npcVisibilityDecisionSequence;

    public List<string> PopulationIssues { get; } = [];

    public IReadOnlyDictionary<ulong, string> GetPopulationDemands(string scene) =>
        _populationDemands.GetValueOrDefault(scene) ?? new Dictionary<ulong, string>();

    public IReadOnlyDictionary<ulong, string> GetQuestDemands(string scene) =>
        _questDemands.GetValueOrDefault(scene) ?? new Dictionary<ulong, string>();

    public IReadOnlyList<NpcVisibilityDecision> EntityVisibilityDecisions => [.. _npcVisibilityDecisions];
    public IReadOnlyList<NpcVisibilityDecision> NpcVisibilityDecisions =>
        _npcVisibilityDecisions.Where(d => d.EntityType == 256).ToArray();

    public bool HasPopulationDemand(string scene, ulong id) =>
        _populationDemands.TryGetValue(scene, out var ids) && ids.ContainsKey(id);

    public bool HasQuestDemand(string scene, ulong id) =>
        _questDemands.TryGetValue(scene, out var ids) && ids.ContainsKey(id);

    public void ClearDemands()
    {
        _populationDemands.Clear();
        _questDemands.Clear();
    }

    public void ClearAll(bool clearTransforms)
    {
        ClearDemands();
        if (clearTransforms)
            _npcTransforms.Clear();
    }

    public void ResetDungeonScene(string scene) => _npcTransforms.Remove(scene);

    public IReadOnlyDictionary<ulong, string> ReplacePopulationDemands(string scene, IReadOnlyDictionary<ulong, string> next)
    {
        var previous = _populationDemands.GetValueOrDefault(scene) ?? [];
        _populationDemands[scene] = new Dictionary<ulong, string>(next);
        return previous;
    }

    public IReadOnlyDictionary<ulong, string> ReplaceQuestDemands(string scene, IReadOnlyDictionary<ulong, string> next)
    {
        var previous = _questDemands.GetValueOrDefault(scene) ?? [];
        _questDemands[scene] = new Dictionary<ulong, string>(next);
        return previous;
    }

    public void LoadTransforms(Dictionary<string, Dictionary<ulong, NpcTransform>>? transforms)
    {
        _npcTransforms.Clear();
        if (transforms == null) return;
        foreach (var (scene, map) in transforms)
            _npcTransforms[scene] = map.ToDictionary(p => p.Key, p => p.Value.Copy());
    }

    public Dictionary<string, Dictionary<ulong, NpcTransform>>? ExportTransforms() =>
        _npcTransforms.Count == 0
            ? null
            : _npcTransforms.ToDictionary(
                p => p.Key,
                p => p.Value.ToDictionary(t => t.Key, t => t.Value.Copy()),
                StringComparer.OrdinalIgnoreCase);

    public NpcTransform? GetNpcTransform(string scene, ulong id) =>
        _npcTransforms.GetValueOrDefault(scene)?.GetValueOrDefault(id);

    public LvVector3 GetNpcPosition(string scene, LvNpc npc) =>
        GetNpcTransform(scene, npc.LevelLogicId) is { } t
            ? new() { X = t.Position.X, Y = t.Position.Y, Z = t.Position.Z }
            : npc.Position;

    public List<MoveObjectMoveInfo> ApplyNpcTransforms(
        SceneData? scene,
        string currentScene,
        IReadOnlyDictionary<ulong, NpcTransform> transforms,
        IDictionary<ulong, (int EntityType, LvVector3 Position)> visible)
    {
        var moves = new List<MoveObjectMoveInfo>();
        if (scene == null) return moves;
        foreach (var (id, transform) in transforms)
        {
            if (!scene.NpcsById.TryGetValue(id, out var npc)) continue;
            if (!_npcTransforms.TryGetValue(scene.SceneId, out var map))
                _npcTransforms[scene.SceneId] = map = [];
            if (map.TryGetValue(id, out var old) && Same(old.Position, transform.Position) && Same(old.Rotation, transform.Rotation))
                continue;
            map[id] = transform.Copy();
            if (scene.SceneId.Equals(currentScene, StringComparison.OrdinalIgnoreCase) && visible.ContainsKey(id))
            {
                visible[id] = (npc.EntityType, GetNpcPosition(scene.SceneId, npc));
                moves.Add(new()
                {
                    ObjId = id,
                    MotionInfo = new() { Position = transform.Copy().Position, Rotation = transform.Copy().Rotation }
                });
            }
        }
        return moves;
    }

    public List<MoveObjectMoveInfo> GetStreamedNpcTransformMoves(
        string scene,
        IEnumerable<ulong> ids,
        Func<ulong, bool> isVisible) =>
        ids.Distinct()
            .Where(isVisible)
            .Select(id => (Id: id, Transform: GetNpcTransform(scene, id)))
            .Where(p => p.Transform != null)
            .Select(p => new MoveObjectMoveInfo
            {
                ObjId = p.Id,
                MotionInfo = new() { Position = p.Transform!.Copy().Position, Rotation = p.Transform.Copy().Rotation }
            })
            .ToList();

    public void RecordVisibilityDecision(
        SceneData? scene,
        string currentScene,
        IEnumerable<ulong> ids,
        bool show,
        string source,
        Func<ulong, LvEntityBase?> findEntity,
        Func<ulong, bool> isDead,
        Func<ulong, bool> isVisible,
        Func<LvEntityBase, string> getReason,
        ScObjectEnterView? enter = null,
        ScObjectLeaveView? leave = null)
    {
        if (scene == null) return;
        foreach (ulong id in ids.Distinct())
        {
            var entity = findEntity(id);
            if (entity == null) continue;
            string outcome = show
                ? enter?.Detail is { } detail && (detail.NpcList.Any(n => n.CommonInfo?.Id == id) ||
                    detail.MonsterList.Any(n => n.CommonInfo?.Id == id) ||
                    detail.InteractiveList.Any(n => n.CommonInfo?.Id == id)) ? "enter-prepared" :
                    isDead(id) ? "suppressed-dead" : isVisible(id) ? "already-streamed-no-duplicate" : "not-materialized"
                : leave?.ObjList.Any(o => o.ObjId == id) == true ? "leave-prepared" : "hidden-without-leave";
            _npcVisibilityDecisions.Enqueue(new(++_npcVisibilityDecisionSequence, currentScene, id, show,
                source.Length > 256 ? source[..256] : source, outcome, getReason(entity))
            { EntityType = entity.EntityType });
            while (_npcVisibilityDecisions.Count > 256) _npcVisibilityDecisions.Dequeue();
        }
    }

    public static SceneMonster ToSceneMonster(LvEnemy enemy) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = enemy.LevelLogicId,
            TemplateId = enemy.EntityDataIdKey,
            Position = new Vector(enemy.Position.X, enemy.Position.Y, enemy.Position.Z),
            Rotation = new Vector(enemy.Rotation.X, enemy.Rotation.Y, enemy.Rotation.Z),
            Type = enemy.EntityType,
            BelongLevelScriptId = enemy.BelongLevelScriptId
        },
        OriginId = enemy.LevelLogicId,
        Level = enemy.Level > 0 ? enemy.Level : 1
    };

    public static SceneInteractive ToSceneInteractive(LvInteractive item, Dictionary<string, DynamicParameter> props) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = item.LevelLogicId,
            TemplateId = item.EntityDataIdKey,
            Position = new Vector(item.Position.X, item.Position.Y, item.Position.Z),
            Rotation = new Vector(item.Rotation.X, item.Rotation.Y, item.Rotation.Z),
            Type = item.EntityType,
            BelongLevelScriptId = item.BelongLevelScriptId
        },
        OriginId = item.LevelLogicId,
        Properties = props
    };

    public SceneNpc ToSceneNpc(string scene, LvNpc npc) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = npc.LevelLogicId,
            TemplateId = npc.EntityDataIdKey,
            Position = GetNpcTransform(scene, npc.LevelLogicId)?.Copy().Position ?? new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z),
            Rotation = GetNpcTransform(scene, npc.LevelLogicId)?.Copy().Rotation ?? new Vector(npc.Rotation.X, npc.Rotation.Y, npc.Rotation.Z),
            Type = npc.EntityType,
            BelongLevelScriptId = npc.BelongLevelScriptId
        }
    };

    public static float DistanceSq(LvVector3 a, Vector b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }

    public static float DistanceSq(Vector a, Vector b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }

    private static bool Same(Vector a, Vector b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;
}
