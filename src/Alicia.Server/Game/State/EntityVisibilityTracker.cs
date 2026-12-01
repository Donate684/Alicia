using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal interface ISceneVisibilityHost
{
    string CurrentScene { get; }
    ulong CurrentSceneId { get; }
    Vector Position { get; }
    MissionManager Missions { get; }
    bool IsDungeonEntityAllowed(LvEntityBase entity);
    bool IsRetiredStoryEntity(LvEntityBase entity);
    bool IsQuestLockBarrierCleared(LvInteractive item, MissionConfigLoader? catalog = null);
    IEnumerable<LvInteractive> EnumerateSceneInteractives(SceneData scene);
    void PrepareInteractiveProperties(LvInteractive item);
    Dictionary<string, DynamicParameter> BuildInteractiveProperties(LvInteractive item);
}

/// <summary>
/// Tracks AOI streaming state, entity death/reveal/hide sets, NPC transform overrides,
/// reconstructed population demands, and visibility decision diagnostics.
/// </summary>
public sealed class EntityVisibilityTracker
{
    private const float EnterRadius = 80.0f;
    private const float LeaveRadius = 120.0f;
    private const float MinSweepMoveDelta = 3.0f;

    private const float EnterRadiusSq = EnterRadius * EnterRadius;
    private const float LeaveRadiusSq = LeaveRadius * LeaveRadius;
    private const float MinSweepMoveDeltaSq = MinSweepMoveDelta * MinSweepMoveDelta;

    private readonly ISceneVisibilityHost _host;
    private readonly Dictionary<ulong, (int EntityType, LvVector3 Position)> _visible = [];
    private readonly HashSet<ulong> _deadEntities = [];
    private readonly HashSet<ulong> _revealedHiddenEntities = [];
    private readonly Dictionary<string, HashSet<ulong>> _hiddenEntitiesByScene = new(StringComparer.OrdinalIgnoreCase);
    // AOI membership is transient. Script visibility and actual destruction must
    // survive leaving a scene, without leaking numeric IDs into another scene.
    private readonly Dictionary<string, SavedSceneEntityState> _inactiveSceneEntities = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, NpcTransform>> _npcTransforms = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, string>> _populationDemands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<NpcVisibilityDecision> _npcVisibilityDecisions = new();
    private long _npcVisibilityDecisionSequence;
    private ulong _nextDynamicEntityId = 900_000;
    private Vector _lastSweepPos = new();
    private bool _hasSwept;

    internal EntityVisibilityTracker(ISceneVisibilityHost host) => _host = host;

    public List<string> PopulationIssues { get; } = [];
    public IReadOnlyDictionary<ulong, string> ReconstructedEntityDemands =>
        _populationDemands.GetValueOrDefault(_host.CurrentScene) ?? new Dictionary<ulong, string>();
    public IReadOnlyList<NpcVisibilityDecision> EntityVisibilityDecisions => _npcVisibilityDecisions.ToArray();
    public IReadOnlyList<NpcVisibilityDecision> NpcVisibilityDecisions => _npcVisibilityDecisions.Where(d => d.EntityType == 256).ToArray();

    internal ulong NextDynamicEntityId => _nextDynamicEntityId;
    internal Vector LastSweepPos => _lastSweepPos;
    internal bool HasSwept => _hasSwept;

    public bool IsEntityRevealed(ulong id) => _revealedHiddenEntities.Contains(id);
    public bool IsEntityVisible(ulong id) => _visible.ContainsKey(id);
    public bool IsEntityDead(ulong id) => _deadEntities.Contains(id);
    public void ForgetStreamedEntity(ulong id) => _visible.Remove(id);

    internal bool HasPopulationDemand(ulong id) =>
        _populationDemands.TryGetValue(_host.CurrentScene, out var ids) && ids.ContainsKey(id);

    internal void ClearAll(bool clearHiddenAndTransforms = true)
    {
        _deadEntities.Clear();
        _revealedHiddenEntities.Clear();
        if (clearHiddenAndTransforms)
        {
            _hiddenEntitiesByScene.Clear();
            _inactiveSceneEntities.Clear();
            _npcTransforms.Clear();
        }
    }

    internal void OnTransitionScene(string destination)
    {
        SwitchEntityScene(destination);
        _visible.Clear();
        _hasSwept = false;
    }

    internal void ResetDungeonScene(string scene)
    {
        _inactiveSceneEntities.Remove(scene);
        _hiddenEntitiesByScene.Remove(scene);
        _npcTransforms.Remove(scene);
        if (_host.CurrentScene == scene)
        {
            _deadEntities.Clear();
            _revealedHiddenEntities.Clear();
        }
    }

    internal void SwitchEntityScene(string destination)
    {
        if (string.Equals(_host.CurrentScene, destination, StringComparison.OrdinalIgnoreCase)) return;
        if (_deadEntities.Count > 0 || _revealedHiddenEntities.Count > 0)
            _inactiveSceneEntities[_host.CurrentScene] = new()
            { Dead = [.. _deadEntities], Revealed = [.. _revealedHiddenEntities] };
        else _inactiveSceneEntities.Remove(_host.CurrentScene);
        _deadEntities.Clear();
        _revealedHiddenEntities.Clear();
        if (_inactiveSceneEntities.Remove(destination, out var saved))
        {
            _deadEntities.UnionWith(saved.Dead);
            _revealedHiddenEntities.UnionWith(saved.Revealed);
        }
    }

    internal (List<SceneMonster> Monsters, List<SceneInteractive> Interactives, List<SceneNpc> Npcs) InitializeVisibleScene(
        SceneData? scene, string sceneName, Vector spawnPos, bool resetDead)
    {
        _visible.Clear();
        if (resetDead)
        {
            _deadEntities.Clear();
            _revealedHiddenEntities.Clear();
        }
        _lastSweepPos = new Vector(spawnPos.X, spawnPos.Y, spawnPos.Z);
        _hasSwept = true;

        var monsters = new List<SceneMonster>();
        var interactives = new List<SceneInteractive>();
        var npcs = new List<SceneNpc>();
        if (scene == null)
            return (monsters, interactives, npcs);

        foreach (var enemy in scene.Enemies)
        {
            if (!IsEligibleForStreaming(enemy) || DistanceSq(enemy.Position, spawnPos) > EnterRadiusSq)
                continue;
            _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
            monsters.Add(ToSceneMonster(enemy));
        }

        foreach (var item in _host.EnumerateSceneInteractives(scene))
        {
            _host.PrepareInteractiveProperties(item);
            if (!IsEligibleForStreaming(item) || _host.IsQuestLockBarrierCleared(item) || DistanceSq(item.Position, spawnPos) > EnterRadiusSq)
                continue;
            _visible[item.LevelLogicId] = (item.EntityType, item.Position);
            interactives.Add(ToSceneInteractive(item));
        }

        foreach (var npc in scene.Npcs)
        {
            if (!IsEligibleForStreaming(npc) || DistanceSq(GetNpcPosition(npc), spawnPos) > EnterRadiusSq)
                continue;
            _visible[npc.LevelLogicId] = (npc.EntityType, GetNpcPosition(npc));
            npcs.Add(ToSceneNpc(npc));
        }

        return (monsters, interactives, npcs);
    }

    public LvEntityBase? FindSceneEntity(SceneData? scene, ulong id)
    {
        if (scene == null || !string.Equals(scene.SceneId, _host.CurrentScene, StringComparison.OrdinalIgnoreCase)) return null;
        if (scene.EnemiesById.TryGetValue(id, out var enemy)) return enemy;
        if (scene.NpcsById.TryGetValue(id, out var npc)) return npc;
        if (scene.InteractivesById.TryGetValue(id, out var item)) return item;
        return _host.EnumerateSceneInteractives(scene).FirstOrDefault(i => i.LevelLogicId == id);
    }

    internal bool IsExplicitlyHidden(ulong id) =>
        _hiddenEntitiesByScene.TryGetValue(_host.CurrentScene, out var hidden) && hidden.Contains(id);

    internal bool IsEligibleForStreaming(LvEntityBase entity) => !_deadEntities.Contains(entity.LevelLogicId) &&
        _host.IsDungeonEntityAllowed(entity) && !_host.IsRetiredStoryEntity(entity) &&
        !IsExplicitlyHidden(entity.LevelLogicId) && !IsReconstructedBarrierExcluded(entity) &&
        (!entity.DefaultHide || _revealedHiddenEntities.Contains(entity.LevelLogicId) || HasPopulationDemand(entity.LevelLogicId));

    private bool IsReconstructedBarrierExcluded(LvEntityBase entity) =>
        entity is LvInteractive { ReconstructedBarrierExclusion: true } &&
        !_revealedHiddenEntities.Contains(entity.LevelLogicId);

    public string GetEntityVisibilityReason(LvEntityBase entity) =>
        !_host.IsDungeonEntityAllowed(entity) ? "dungeon-variant-ineligible" :
        IsEntityDead(entity.LevelLogicId) ? "dead" :
        IsExplicitlyHidden(entity.LevelLogicId) ? "explicitly-hidden" :
        IsReconstructedBarrierExcluded(entity) ? ReconstructedBarriers.Reason :
        entity.DefaultHide && !IsEntityRevealed(entity.LevelLogicId) && !HasPopulationDemand(entity.LevelLogicId) ? "default-hidden-awaiting-show" :
        HasPopulationDemand(entity.LevelLogicId) ? "reconstructed-active-mission-demand" :
        IsEntityVisible(entity.LevelLogicId) ? "streamed" : "not-streamed";

    private void ClearExplicitHide(ulong id)
    {
        if (_hiddenEntitiesByScene.TryGetValue(_host.CurrentScene, out var hidden))
        {
            hidden.Remove(id);
            if (hidden.Count == 0) _hiddenEntitiesByScene.Remove(_host.CurrentScene);
        }
    }

    public void MarkEntityKilled(ulong id)
    {
        _visible.Remove(id);
        _deadEntities.Add(id);
    }

    public ulong AllocateDynamicEntityId(ulong requestedId)
    {
        if (requestedId >= 1000 && !_visible.ContainsKey(requestedId) && !_deadEntities.Contains(requestedId))
            return requestedId;
        while (_visible.ContainsKey(_nextDynamicEntityId) || _deadEntities.Contains(_nextDynamicEntityId))
            _nextDynamicEntityId++;
        return _nextDynamicEntityId++;
    }

    public void MarkEntitiesRevealed(IEnumerable<ulong> entityIds)
    {
        foreach (ulong id in entityIds)
        {
            if (id != 0)
            {
                ClearExplicitHide(id);
                _revealedHiddenEntities.Add(id);
            }
        }
    }

    public bool ResetSceneEntity(SceneData? scene, ulong id)
    {
        if (FindSceneEntity(scene, id) is not { } entity || _host.IsRetiredStoryEntity(entity)) return false;
        _deadEntities.Remove(id);
        ClearExplicitHide(id);
        _revealedHiddenEntities.Add(id);
        return true;
    }

    public ScObjectEnterView? RevealEntities(SceneData? scene, IEnumerable<ulong> entityIds)
    {
        if (scene == null || !string.Equals(scene.SceneId, _host.CurrentScene, StringComparison.OrdinalIgnoreCase)) return null;

        var monsters = new List<SceneMonster>();
        var interactives = new List<SceneInteractive>();
        var npcs = new List<SceneNpc>();

        foreach (ulong id in entityIds)
        {
            if (id == 0) continue;
            var entity = FindSceneEntity(scene, id);
            if (entity == null || !_host.IsDungeonEntityAllowed(entity) || _host.IsRetiredStoryEntity(entity)) continue;
            ClearExplicitHide(id);
            _revealedHiddenEntities.Add(id);
            if (_deadEntities.Contains(id) || _visible.ContainsKey(id))
                continue;

            if (entity is LvEnemy enemy)
            {
                _visible[id] = (enemy.EntityType, enemy.Position);
                monsters.Add(ToSceneMonster(enemy));
            }
            else if (entity is LvInteractive inter)
            {
                _host.PrepareInteractiveProperties(inter);
                _visible[id] = (inter.EntityType, inter.Position);
                interactives.Add(ToSceneInteractive(inter));
            }
            else if (entity is LvNpc npc)
            {
                _visible[id] = (npc.EntityType, GetNpcPosition(npc));
                npcs.Add(ToSceneNpc(npc));
            }
        }

        if (monsters.Count == 0 && interactives.Count == 0 && npcs.Count == 0)
            return null;

        return new ScObjectEnterView
        {
            SceneName = _host.CurrentScene,
            SceneId = _host.CurrentSceneId,
            Detail = new SceneObjectDetailContainer
            {
                MonsterList = monsters,
                InteractiveList = interactives,
                NpcList = npcs
            },
            HasExtraObject = false
        };
    }

    public ScObjectLeaveView? HideEntities(IEnumerable<ulong> entityIds)
    {
        var leaveList = new List<LeaveObjectInfo>();
        foreach (ulong id in entityIds)
        {
            if (id == 0) continue;
            if (!_hiddenEntitiesByScene.TryGetValue(_host.CurrentScene, out var hidden))
                _hiddenEntitiesByScene[_host.CurrentScene] = hidden = [];
            hidden.Add(id);
            _revealedHiddenEntities.Remove(id);
            if (_visible.Remove(id, out var info))
                leaveList.Add(new LeaveObjectInfo { ObjType = info.EntityType, ObjId = id });
        }

        if (leaveList.Count == 0)
            return null;

        return new ScObjectLeaveView
        {
            SceneName = _host.CurrentScene,
            SceneId = _host.CurrentSceneId,
            ObjList = leaveList
        };
    }

    internal bool TryAddFactoryActor(LvInteractive actor)
    {
        if (_visible.ContainsKey(actor.LevelLogicId)) return false;
        _visible[actor.LevelLogicId] = (actor.EntityType, actor.Position);
        return true;
    }

    public (ScObjectEnterView? EnterView, ScObjectLeaveView? LeaveView) UpdatePosition(SceneData? scene, Vector newPos)
    {
        if (scene == null)
            return (null, null);

        bool staleEligibility = _visible.Keys.Any(id => FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity));
        if (_hasSwept && DistanceSq(newPos, _lastSweepPos) < MinSweepMoveDeltaSq && !staleEligibility)
            return (null, null);

        _lastSweepPos = new Vector(newPos.X, newPos.Y, newPos.Z);
        _hasSwept = true;

        var leaveList = new List<LeaveObjectInfo>();
        var toRemove = new List<ulong>();

        foreach (var (id, info) in _visible)
        {
            if (DistanceSq(info.Position, newPos) > LeaveRadiusSq ||
                (FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity)))
            {
                toRemove.Add(id);
                leaveList.Add(new LeaveObjectInfo { ObjType = info.EntityType, ObjId = id });
            }
        }

        foreach (ulong id in toRemove)
            _visible.Remove(id);

        var enterMonsters = new List<SceneMonster>();
        var enterInteractives = new List<SceneInteractive>();
        var enterNpcs = new List<SceneNpc>();

        foreach (var enemy in scene.Enemies)
        {
            if (!IsEligibleForStreaming(enemy) || _visible.ContainsKey(enemy.LevelLogicId)) continue;
            if (DistanceSq(enemy.Position, newPos) <= EnterRadiusSq)
            {
                _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
                enterMonsters.Add(ToSceneMonster(enemy));
            }
        }

        foreach (var item in _host.EnumerateSceneInteractives(scene))
        {
            if (!IsEligibleForStreaming(item) || _visible.ContainsKey(item.LevelLogicId)) continue;
            if (_host.IsQuestLockBarrierCleared(item)) continue;
            if (DistanceSq(item.Position, newPos) <= EnterRadiusSq)
            {
                _visible[item.LevelLogicId] = (item.EntityType, item.Position);
                enterInteractives.Add(ToSceneInteractive(item));
            }
        }

        foreach (var npc in scene.Npcs)
        {
            if (!IsEligibleForStreaming(npc) || _visible.ContainsKey(npc.LevelLogicId)) continue;
            if (DistanceSq(GetNpcPosition(npc), newPos) <= EnterRadiusSq)
            {
                _visible[npc.LevelLogicId] = (npc.EntityType, GetNpcPosition(npc));
                enterNpcs.Add(ToSceneNpc(npc));
            }
        }

        ScObjectEnterView? enterView = enterMonsters.Count > 0 || enterInteractives.Count > 0 || enterNpcs.Count > 0
            ? new ScObjectEnterView
            {
                SceneName = _host.CurrentScene,
                SceneId = _host.CurrentSceneId,
                Detail = new SceneObjectDetailContainer
                {
                    MonsterList = enterMonsters,
                    InteractiveList = enterInteractives,
                    NpcList = enterNpcs
                },
                HasExtraObject = false
            }
            : null;

        ScObjectLeaveView? leaveView = leaveList.Count > 0
            ? new ScObjectLeaveView { SceneName = _host.CurrentScene, SceneId = _host.CurrentSceneId, ObjList = leaveList }
            : null;

        return (enterView, leaveView);
    }

    public List<MoveObjectMoveInfo> ApplyNpcTransforms(SceneData? scene, IReadOnlyDictionary<ulong, NpcTransform> transforms)
    {
        var moves = new List<MoveObjectMoveInfo>();
        if (scene == null) return moves;
        foreach (var (id, transform) in transforms)
        {
            if (!scene.NpcsById.TryGetValue(id, out var npc)) continue;
            if (!_npcTransforms.TryGetValue(scene.SceneId, out var map)) _npcTransforms[scene.SceneId] = map = [];
            if (map.TryGetValue(id, out var old) && Same(old.Position, transform.Position) && Same(old.Rotation, transform.Rotation)) continue;
            map[id] = transform.Copy();
            if (scene.SceneId.Equals(_host.CurrentScene, StringComparison.OrdinalIgnoreCase) && _visible.ContainsKey(id))
            {
                _visible[id] = (npc.EntityType, GetNpcPosition(npc));
                moves.Add(new() { ObjId = id, MotionInfo = new() { Position = transform.Copy().Position, Rotation = transform.Copy().Rotation } });
            }
        }
        return moves;
    }

    public List<MoveObjectMoveInfo> GetStreamedNpcTransformMoves(IEnumerable<ulong> ids) => ids.Distinct()
        .Where(IsEntityVisible).Select(id => (Id: id, Transform: GetNpcTransform(id)))
        .Where(p => p.Transform != null)
        .Select(p => new MoveObjectMoveInfo { ObjId = p.Id, MotionInfo = new()
            { Position = p.Transform!.Copy().Position, Rotation = p.Transform.Copy().Rotation } }).ToList();

    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshPopulation(SceneData scene,
        ReconstructedPopulation population, MissionConfigLoader catalog, bool stream)
    {
        if (scene.SceneId != _host.CurrentScene) return (null, null);
        var previous = _populationDemands.GetValueOrDefault(_host.CurrentScene) ?? [];
        PopulationIssues.Clear();
        var next = population.Resolve(scene, _host.Missions, catalog, PopulationIssues).GroupBy(d => d.Id)
            .ToDictionary(g => g.Key, g => string.Join(" | ", g.Select(d => d.Source)));
        _populationDemands[_host.CurrentScene] = next;
        if (!stream) return (null, null);
        var leaves = new List<LeaveObjectInfo>();
        foreach (ulong id in previous.Keys.Except(next.Keys))
            if (FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity) &&
                _visible.Remove(id, out var visible))
                leaves.Add(new() { ObjId = id, ObjType = visible.EntityType });
        // Recompute AOI immediately, even if the player stood still during a
        // mission transition. This does not grant persistent Show permission.
        _hasSwept = false;
        var update = UpdatePosition(scene, _host.Position);
        if (update.LeaveView != null) leaves.AddRange(update.LeaveView.ObjList);
        foreach (var (id, source) in next)
            RecordNpcVisibilityDecision(scene, [id], true, source, enter: update.EnterView);
        return (update.EnterView, leaves.Count == 0 ? null : new ScObjectLeaveView
            { SceneName = _host.CurrentScene, SceneId = _host.CurrentSceneId, ObjList = leaves });
    }

    /// <summary>Invalidate only interactive presentation after native revival resets.
    /// Durable Show/Hide/death/properties and script state are unchanged.</summary>
    public ScObjectLeaveView? InvalidateRevivalInteractives(SceneData? scene)
    {
        if (scene == null || scene.SceneId != _host.CurrentScene) return null;
        var ids = _visible.Keys.Where(id => FindSceneEntity(scene, id) is LvInteractive).ToList();
        var leave = new ScObjectLeaveView { SceneName = _host.CurrentScene, SceneId = _host.CurrentSceneId,
            ObjList = ids.Select(id => new LeaveObjectInfo { ObjId = id, ObjType = _visible[id].EntityType }).ToList() };
        foreach (ulong id in ids) _visible.Remove(id);
        _hasSwept = false; // Reconcile even if the player revives without moving.
        return ids.Count == 0 ? null : leave;
    }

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

    internal void LoadFromSave(WorldSaveState world)
    {
        _populationDemands.Clear();
        _deadEntities.Clear();
        _inactiveSceneEntities.Clear();
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in world.InactiveSceneEntityStates)
                if (!string.Equals(scene, _host.CurrentScene, StringComparison.OrdinalIgnoreCase))
                    _inactiveSceneEntities[scene] = new() { Dead = [.. state.Dead], Revealed = [.. state.Revealed] };
        foreach (ulong deadId in world.DeadEntities)
            _deadEntities.Add(deadId);

        _revealedHiddenEntities.Clear();
        _hiddenEntitiesByScene.Clear();
        if (world.HiddenEntitiesByScene != null)
            foreach (var (scene, ids) in world.HiddenEntitiesByScene)
                _hiddenEntitiesByScene[scene] = [.. ids];
        foreach (ulong revId in world.RevealedEntities)
            _revealedHiddenEntities.Add(revId);

        _npcTransforms.Clear();
        if (world.NpcTransformsByScene != null)
            foreach (var (scene, transforms) in world.NpcTransformsByScene)
                _npcTransforms[scene] = transforms.ToDictionary(p => p.Key, p => p.Value.Copy());
    }

    internal void PopulateWorldSave(WorldSaveState world)
    {
        world.DeadEntities = [.. _deadEntities];
        world.RevealedEntities = [.. _revealedHiddenEntities];
        world.NpcTransformsByScene = _npcTransforms.Count == 0 ? null :
            _npcTransforms.ToDictionary(p => p.Key, p => p.Value.ToDictionary(t => t.Key, t => t.Value.Copy()), StringComparer.OrdinalIgnoreCase);
        world.InactiveSceneEntityStates = _inactiveSceneEntities.Count == 0 ? null :
            _inactiveSceneEntities.ToDictionary(p => p.Key, p => new SavedSceneEntityState
                { Dead = [.. p.Value.Dead], Revealed = [.. p.Value.Revealed] }, StringComparer.OrdinalIgnoreCase);
        world.HiddenEntitiesByScene = _hiddenEntitiesByScene.Count == 0 ? null :
            _hiddenEntitiesByScene.ToDictionary(p => p.Key, p => new HashSet<ulong>(p.Value), StringComparer.OrdinalIgnoreCase);
    }

    internal Dictionary<ulong, VisibleReplayEntity> ExportVisibleForReplay() =>
        _visible.ToDictionary(x => x.Key, x => new VisibleReplayEntity(x.Value.EntityType, x.Value.Position));

    internal void RestoreFromCheckpoint(DiagnosticCheckpoint c)
    {
        _visible.Clear();
        foreach (var (id, v) in c.Visible) _visible[id] = (v.EntityType, v.Position);
        _nextDynamicEntityId = c.NextDynamicId;
        _lastSweepPos = c.LastSweep;
        _hasSwept = c.HasSwept;
    }

    private NpcTransform? GetNpcTransform(ulong id) => _npcTransforms.GetValueOrDefault(_host.CurrentScene)?.GetValueOrDefault(id);
    private LvVector3 GetNpcPosition(LvNpc npc) => GetNpcTransform(npc.LevelLogicId) is { } t
        ? new() { X = t.Position.X, Y = t.Position.Y, Z = t.Position.Z } : npc.Position;
    private static bool Same(Vector a, Vector b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;

    private static SceneMonster ToSceneMonster(LvEnemy enemy) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = enemy.LevelLogicId, TemplateId = enemy.EntityDataIdKey,
            Position = new Vector(enemy.Position.X, enemy.Position.Y, enemy.Position.Z),
            Rotation = new Vector(enemy.Rotation.X, enemy.Rotation.Y, enemy.Rotation.Z),
            Type = enemy.EntityType, BelongLevelScriptId = enemy.BelongLevelScriptId
        },
        OriginId = enemy.LevelLogicId,
        Level = enemy.Level > 0 ? enemy.Level : 1
    };

    internal SceneInteractive ToSceneInteractive(LvInteractive item) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = item.LevelLogicId, TemplateId = item.EntityDataIdKey,
            Position = new Vector(item.Position.X, item.Position.Y, item.Position.Z),
            Rotation = new Vector(item.Rotation.X, item.Rotation.Y, item.Rotation.Z),
            Type = item.EntityType, BelongLevelScriptId = item.BelongLevelScriptId
        },
        OriginId = item.LevelLogicId,
        Properties = _host.BuildInteractiveProperties(item)
    };

    private SceneNpc ToSceneNpc(LvNpc npc) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = npc.LevelLogicId, TemplateId = npc.EntityDataIdKey,
            Position = GetNpcTransform(npc.LevelLogicId)?.Copy().Position ?? new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z),
            Rotation = GetNpcTransform(npc.LevelLogicId)?.Copy().Rotation ?? new Vector(npc.Rotation.X, npc.Rotation.Y, npc.Rotation.Z),
            Type = npc.EntityType, BelongLevelScriptId = npc.BelongLevelScriptId
        }
    };

    private static float DistanceSq(LvVector3 a, Vector b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }

    private static float DistanceSq(Vector a, Vector b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }
}
