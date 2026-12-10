using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal interface ISceneVisibilityHost
{
    string CurrentScene { get; }
    ulong CurrentSceneId { get; }
    bool StreamsWholeScene { get; }
    Vector Position { get; }
    MissionManager Missions { get; }
    LevelScriptManager LevelScripts { get; }
    bool IsDungeonEntityAllowed(LvEntityBase entity);
    bool IsRetiredStoryEntity(LvEntityBase entity);
    bool IsCollectedSceneObject(ulong id);
    bool IsQuestLockBarrierCleared(LvInteractive item, MissionConfigLoader? catalog = null);
    bool TryGetInteractiveBool(ulong entityId, string key, out bool value);
    IEnumerable<LvInteractive> EnumerateSceneInteractives(SceneData scene);
    IEnumerable<ulong> EnumerateTrackedMissionAreas(SceneData scene);
    IEnumerable<ulong> EnumerateTravelPoleActors(SceneData scene);
    void PrepareInteractiveProperties(LvInteractive item);
    Dictionary<string, DynamicParameter> BuildInteractiveProperties(LvInteractive item);
}

/// <summary>
/// Tracks AOI streaming state, entity death/reveal/hide sets, and composes
/// transient population/quest demands, NPC transform overrides, and decision diagnostics.
/// </summary>
public sealed class EntityVisibilityTracker
{
    private const float EnterRadius = 80.0f;
    private const float LeaveRadius = 120.0f;
    private const float MinSweepMoveDelta = 3.0f;
    private const float PoweredCircuitArrivalRadius = 30.0f;

    private const float EnterRadiusSq = EnterRadius * EnterRadius;
    private const float LeaveRadiusSq = LeaveRadius * LeaveRadius;
    private const float MinSweepMoveDeltaSq = MinSweepMoveDelta * MinSweepMoveDelta;

    private readonly ISceneVisibilityHost _host;
    private readonly EntityDemandAndJournalTracker _demands = new();
    private readonly Dictionary<ulong, (int EntityType, LvVector3 Position)> _visible = [];
    private readonly HashSet<ulong> _deadEntities = [];
    private readonly HashSet<ulong> _revealedHiddenEntities = [];
    private readonly Dictionary<string, HashSet<ulong>> _hiddenEntitiesByScene = new(StringComparer.OrdinalIgnoreCase);
    // AOI membership is transient. Script visibility and actual destruction must
    // survive leaving a scene, without leaking numeric IDs into another scene.
    private readonly Dictionary<string, SavedSceneEntityState> _inactiveSceneEntities = new(StringComparer.OrdinalIgnoreCase);
    private const ulong EncounterMonsterIdStart = 1_900_000;
    private ulong _nextDynamicEntityId = 900_000;
    private readonly HashSet<ulong> _encounterMonsters = [];
    private readonly Dictionary<ulong, ulong> _temporaryInteractives = [];
    private readonly HashSet<ulong> _removedTemporaryInteractives = [];
    private readonly List<ulong> _queuedTemporaryInteractives = [];
    private readonly Dictionary<ulong, Vector> _enemyDropPositions = [];
    // Retained for replaying captures from before loot became a persistent world object.
    private readonly Dictionary<ulong, long> _enemyDropViews = [];
    private Vector _lastSweepPos = new();
    private bool _hasSwept;
    private HashSet<ulong> _streamingDependencies = [];

    internal EntityVisibilityTracker(ISceneVisibilityHost host) => _host = host;

    public List<string> PopulationIssues => _demands.PopulationIssues;
    public IReadOnlyDictionary<ulong, string> ReconstructedEntityDemands => _demands.GetPopulationDemands(_host.CurrentScene);
    public IReadOnlyDictionary<ulong, string> QuestEntityDemands => _demands.GetQuestDemands(_host.CurrentScene);
    public IReadOnlyList<NpcVisibilityDecision> EntityVisibilityDecisions => _demands.EntityVisibilityDecisions;
    public IReadOnlyList<NpcVisibilityDecision> NpcVisibilityDecisions => _demands.NpcVisibilityDecisions;

    internal ulong NextDynamicEntityId => _nextDynamicEntityId;
    internal Vector LastSweepPos => _lastSweepPos;
    internal bool HasSwept => _hasSwept;

    public bool IsEntityRevealed(ulong id) => _revealedHiddenEntities.Contains(id);
    public bool IsEntityVisible(ulong id) => _visible.ContainsKey(id);
    public bool IsEntityDead(ulong id) => _deadEntities.Contains(id);
    public void ForgetStreamedEntity(ulong id) => _visible.Remove(id);

    internal ScObjectEnterView? StreamScriptDependency(SceneData scene, ulong id)
    {
        if (_visible.ContainsKey(id) || !scene.InteractivesById.TryGetValue(id,out var actor) || !IsEligibleForStreaming(actor)) return null;
        _host.PrepareInteractiveProperties(actor);
        _visible[id]=(actor.EntityType,actor.Position);
        return new(){SceneName=_host.CurrentScene,Detail=new(){InteractiveList=[ToSceneInteractive(actor)]}};
    }

    internal bool HasPopulationDemand(ulong id) => _demands.HasPopulationDemand(_host.CurrentScene, id);
    internal bool HasQuestDemand(ulong id) => _demands.HasQuestDemand(_host.CurrentScene, id);
    private bool HasTemporaryDemand(ulong id) => HasPopulationDemand(id) || HasQuestDemand(id);

    internal void ClearAll(bool clearHiddenAndTransforms = true)
    {
        ClearEnemyDropView();
        RemoveEncounterMonsters();
        ClearTemporaryInteractives();
        _removedTemporaryInteractives.Clear();
        _deadEntities.Clear();
        _revealedHiddenEntities.Clear();
        _demands.ClearAll(clearHiddenAndTransforms);
        if (clearHiddenAndTransforms)
        {
            _hiddenEntitiesByScene.Clear();
            _inactiveSceneEntities.Clear();
        }
    }

    internal void OnTransitionScene(string destination)
    {
        ClearEnemyDropView();
        RemoveEncounterMonsters();
        ClearTemporaryInteractives();
        _removedTemporaryInteractives.Clear();
        SwitchEntityScene(destination);
        _visible.Clear();
        _hasSwept = false;
    }

    internal void ResetDungeonScene(string scene)
    {
        _inactiveSceneEntities.Remove(scene);
        _hiddenEntitiesByScene.Remove(scene);
        _demands.ResetDungeonScene(scene);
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
        ClearEnemyDropView();
        RemoveEncounterMonsters();
        ClearTemporaryInteractives();
        _removedTemporaryInteractives.Clear();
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
        _streamingDependencies = CollectStreamingDependencies(scene);
        bool full = _host.StreamsWholeScene;
        var deferredCircuitActors = DeferredCircuitActors(scene, spawnPos, out _);

        foreach (var enemy in scene.Enemies)
        {
            if (!IsEligibleForStreaming(enemy) || (!full && EntityDemandAndJournalTracker.DistanceSq(enemy.Position, spawnPos) > EnterRadiusSq))
                continue;
            _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
            monsters.Add(EntityDemandAndJournalTracker.ToSceneMonster(enemy));
        }

        foreach (var item in _host.EnumerateSceneInteractives(scene))
        {
            _host.PrepareInteractiveProperties(item);
            if (deferredCircuitActors?.Contains(item.LevelLogicId) == true ||
                !IsEligibleForStreaming(item) || _host.IsQuestLockBarrierCleared(item) ||
                (!full && !_streamingDependencies.Contains(item.LevelLogicId) && EntityDemandAndJournalTracker.DistanceSq(item.Position, spawnPos) > EnterRadiusSq))
                continue;
            _visible[item.LevelLogicId] = (item.EntityType, item.Position);
            interactives.Add(ToSceneInteractive(item));
        }

        foreach (var npc in scene.Npcs)
        {
            var pos = _demands.GetNpcPosition(_host.CurrentScene, npc);
            if (!IsEligibleForStreaming(npc) || (!full && EntityDemandAndJournalTracker.DistanceSq(pos, spawnPos) > EnterRadiusSq))
                continue;
            _visible[npc.LevelLogicId] = (npc.EntityType, pos);
            npcs.Add(_demands.ToSceneNpc(_host.CurrentScene, npc));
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
        !_host.IsCollectedSceneObject(entity.LevelLogicId) && !IsExplicitlyHidden(entity.LevelLogicId) && !IsReconstructedBarrierExcluded(entity) &&
        (!entity.DefaultHide || _revealedHiddenEntities.Contains(entity.LevelLogicId) || HasTemporaryDemand(entity.LevelLogicId));

    internal (LvVector3 Position, bool WithinEnterRange) GetNpcStreamingLocation(LvNpc npc, Vector observer)
    {
        var position = _demands.GetNpcPosition(_host.CurrentScene, npc);
        return (position, _host.StreamsWholeScene ||
            EntityDemandAndJournalTracker.DistanceSq(position, observer) <= EnterRadiusSq);
    }

    private bool IsReconstructedBarrierExcluded(LvEntityBase entity) =>
        entity is LvInteractive { ReconstructedBarrierExclusion: true } &&
        !_revealedHiddenEntities.Contains(entity.LevelLogicId);

    public string GetEntityVisibilityReason(LvEntityBase entity) =>
        !_host.IsDungeonEntityAllowed(entity) ? "dungeon-variant-ineligible" :
        _host.IsRetiredStoryEntity(entity) ? "retired-story-phase" :
        IsEntityDead(entity.LevelLogicId) ? "dead" :
        _host.IsCollectedSceneObject(entity.LevelLogicId) ? "collected" :
        IsExplicitlyHidden(entity.LevelLogicId) ? "explicitly-hidden" :
        IsReconstructedBarrierExcluded(entity) ? ReconstructedBarriers.Reason :
        entity.DefaultHide && !IsEntityRevealed(entity.LevelLogicId) && !HasTemporaryDemand(entity.LevelLogicId) ? "default-hidden-awaiting-show" :
        HasPopulationDemand(entity.LevelLogicId) ? "reconstructed-active-mission-demand" :
        HasQuestDemand(entity.LevelLogicId) && !IsEntityRevealed(entity.LevelLogicId) ? "active-quest-npc-demand" :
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
        _enemyDropPositions.Remove(id);
        _visible.Remove(id);
        _deadEntities.Add(id);
    }

    internal void ObserveEnemyDropPosition(ulong id, Vector position)
    {
        if (_visible.TryGetValue(id, out var known) && known.EntityType == 16 &&
            EntityDemandAndJournalTracker.DistanceSq(known.Position, position) <= LeaveRadiusSq)
            _enemyDropPositions[id] = new(position.X, position.Y, position.Z);
    }

    internal Vector GetEnemyDropPosition(LvEnemy enemy) => _enemyDropPositions.GetValueOrDefault(enemy.LevelLogicId)
        ?? new(enemy.Position.X, enemy.Position.Y, enemy.Position.Z);

    internal ScObjectLeaveView? ExpireEnemyDropViews(long nowMs)
    {
        if (_enemyDropViews.Count == 0) return null;
        var expired = _enemyDropViews.Where(entry => entry.Value <= nowMs).Select(entry => entry.Key).ToList();
        if (expired.Count == 0) return null;
        foreach (ulong id in expired) _enemyDropViews.Remove(id);
        return new()
        {
            SceneName = _host.CurrentScene,
            SceneId = _host.CurrentSceneId,
            ObjList = expired.Select(id => new LeaveObjectInfo { ObjId = id, ObjType = 8 }).ToList()
        };
    }

    private void ClearEnemyDropView()
    {
        _enemyDropPositions.Clear();
        _enemyDropViews.Clear();
    }

    internal void CaptureEnemyDropView(DiagnosticCheckpoint checkpoint)
    {
        if (_enemyDropPositions.Count > 0) checkpoint.EnemyDropPositions = new(_enemyDropPositions);
        if (_enemyDropViews.Count > 0) checkpoint.EnemyDropViews = new(_enemyDropViews);
    }

    internal void CaptureTemporaryInteractives(DiagnosticCheckpoint checkpoint)
    {
        if (_temporaryInteractives.Count > 0) checkpoint.TemporaryInteractives = new(_temporaryInteractives);
        if (_removedTemporaryInteractives.Count > 0) checkpoint.RemovedTemporaryInteractives = [.. _removedTemporaryInteractives];
        if (_queuedTemporaryInteractives.Count > 0) checkpoint.QueuedTemporaryInteractives = [.. _queuedTemporaryInteractives];
    }

    public ulong AllocateDynamicEntityId(ulong requestedId)
    {
        if (requestedId >= 1000 && !_visible.ContainsKey(requestedId) && !_deadEntities.Contains(requestedId))
            return requestedId;
        while (_visible.ContainsKey(_nextDynamicEntityId) || _deadEntities.Contains(_nextDynamicEntityId))
            _nextDynamicEntityId++;
        return _nextDynamicEntityId++;
    }

    internal bool TrySpawnEncounterMonster(SceneData scene, Vector position, out ulong id)
    {
        id = 0;
        if (_encounterMonsters.Count >= 32) return false;
        id = ReserveEncounterMonsterId(scene);
        return TrackEncounterMonster(id, position);
    }

    internal bool TryTrackTemporaryInteractive(SceneData scene, ulong originId, out ulong id)
    {
        if (_temporaryInteractives.TryGetValue(originId, out id)) return false;
        do { id = AllocateDynamicEntityId(0); }
        while (FindSceneEntity(scene, id) != null);
        _temporaryInteractives.Add(originId, id);
        return true;
    }

    internal bool IsKnownTemporaryInteractive(ulong id) => _temporaryInteractives.ContainsValue(id) || _removedTemporaryInteractives.Contains(id);

    internal bool HasQueuedTemporaryInteractives => _queuedTemporaryInteractives.Count > 0;

    internal void QueueTemporaryInteractive(ulong originId)
    {
        if (!_temporaryInteractives.ContainsKey(originId) && !_queuedTemporaryInteractives.Contains(originId))
            _queuedTemporaryInteractives.Add(originId);
    }

    internal ulong[] TakeQueuedTemporaryInteractives()
    {
        var origins = _queuedTemporaryInteractives.ToArray();
        _queuedTemporaryInteractives.Clear();
        return origins;
    }

    internal bool RemoveTemporaryInteractive(ulong id)
    {
        foreach (var (origin, instance) in _temporaryInteractives)
            if (instance == id)
            {
                _removedTemporaryInteractives.Add(id);
                return _temporaryInteractives.Remove(origin);
            }
        return false;
    }

    internal ulong[] ClearTemporaryInteractives()
    {
        _queuedTemporaryInteractives.Clear();
        var ids = _temporaryInteractives.Values.ToArray();
        _removedTemporaryInteractives.UnionWith(ids);
        _temporaryInteractives.Clear();
        return ids;
    }

    internal ulong ReserveEncounterMonsterId(SceneData scene)
    {
        _nextDynamicEntityId = Math.Max(_nextDynamicEntityId, EncounterMonsterIdStart);
        ulong id;
        do { id = AllocateDynamicEntityId(0); }
        while (FindSceneEntity(scene, id) != null);
        return id;
    }

    internal bool TrackEncounterMonster(ulong id, Vector position)
    {
        if (_visible.ContainsKey(id) || !_encounterMonsters.Add(id)) return false;
        _nextDynamicEntityId = Math.Max(_nextDynamicEntityId, id + 1);
        _visible[id] = (16, new LvVector3 { X = position.X, Y = position.Y, Z = position.Z });
        return true;
    }

    internal bool TryRemoveEncounterMonster(ulong id)
    {
        if (!_encounterMonsters.Remove(id)) return false;
        _visible.Remove(id);
        return true;
    }

    internal bool IsAllocatedEncounterMonsterId(ulong id) =>
        id >= EncounterMonsterIdStart && id < _nextDynamicEntityId;

    internal ulong[] RemoveEncounterMonsters()
    {
        var ids = _encounterMonsters.ToArray();
        foreach (ulong id in ids) _visible.Remove(id);
        _encounterMonsters.Clear();
        return ids;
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

    internal void DiscardLegacyQuestAreaReveals(SceneData scene)
    {
        if (scene.SceneId != _host.CurrentScene) return;

        _revealedHiddenEntities.RemoveWhere(id =>
        {
            if (scene.InteractivesById.GetValueOrDefault(id) is not
                    { IsQuestDemandArea: true, BelongLevelScriptId: 0 } area ||
                area.Properties.FirstOrDefault(p => p.Key == "mission_area_uid")
                    ?.Value?.ValueArray.FirstOrDefault()?.ValueString is not { Length: > 0 } areaId)
                return false;

            // Archived reveals have no provenance. Preserve script-owned areas and explicit
            // references to scriptless areas, including IDs supplied through script properties.
            return !scene.LevelScripts.Any(script =>
                script.GetParsedGraph() is { } graph &&
                    (graph.ReferencedLogicIds.Contains(id) || graph.BlackboardEntityRefIds.Contains(id)) ||
                script.EmbeddedActionMap?.Contains($"\"{areaId}\"", StringComparison.Ordinal) == true ||
                script.Properties.Any(property => property.Value?.ValueArray.Any(value =>
                    value.ValueBit64 == (long)id || value.ValueString == areaId) == true));
        });
    }

    public bool ResetSceneEntity(SceneData? scene, ulong id)
    {
        if (FindSceneEntity(scene, id) is not { } entity || _host.IsRetiredStoryEntity(entity) ||
            _host.IsCollectedSceneObject(id)) return false;
        // A collected rare gathering node stays depleted when its scene scripts restart during a session.
        if (_deadEntities.Contains(id) && entity is LvInteractive item && RareGatherables.GetDoodadId(item) != null) return false;
        _deadEntities.Remove(id);
        ClearExplicitHide(id);
        _revealedHiddenEntities.Add(id);
        return true;
    }

    internal void RefreshWorldDayDeaths(WorldSaveState world)
    {
        _deadEntities.IntersectWith(world.DeadEntities);
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in _inactiveSceneEntities)
                if (world.InactiveSceneEntityStates.TryGetValue(scene, out var archived))
                    state.Dead.IntersectWith(archived.Dead);
        _hasSwept = false;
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
            if (entity == null || !_host.IsDungeonEntityAllowed(entity) || _host.IsRetiredStoryEntity(entity) ||
                _host.IsCollectedSceneObject(id)) continue;
            ClearExplicitHide(id);
            _revealedHiddenEntities.Add(id);
            if (_deadEntities.Contains(id) || _visible.ContainsKey(id))
                continue;

            if (entity is LvEnemy enemy)
            {
                _visible[id] = (enemy.EntityType, enemy.Position);
                monsters.Add(EntityDemandAndJournalTracker.ToSceneMonster(enemy));
            }
            else if (entity is LvInteractive inter)
            {
                _host.PrepareInteractiveProperties(inter);
                _visible[id] = (inter.EntityType, inter.Position);
                interactives.Add(ToSceneInteractive(inter));
            }
            else if (entity is LvNpc npc)
            {
                _visible[id] = (npc.EntityType, _demands.GetNpcPosition(_host.CurrentScene, npc));
                npcs.Add(_demands.ToSceneNpc(_host.CurrentScene, npc));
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

        return leaveList.Count == 0 ? null : new ScObjectLeaveView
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

    internal ScObjectLeaveView? DetachFactoryActor(ulong actorId) => _visible.Remove(actorId, out var actor) ? new()
    {
        SceneName = _host.CurrentScene,
        SceneId = _host.CurrentSceneId,
        ObjList = [new() { ObjId = actorId, ObjType = actor.EntityType }]
    } : null;

    internal void RecoverFactoryActors(IEnumerable<SavedFactoryNode> nodes)
    {
        // Old move operations used the persistent story hide path on these actors.
        foreach (var node in nodes)
        {
            if (node.InteractiveObjectId != 1_000_000UL + node.NodeId || node.InteractiveTemplateId.Length == 0 ||
                !_hiddenEntitiesByScene.TryGetValue(node.SceneName, out var hidden)) continue;
            hidden.Remove(node.InteractiveObjectId);
            if (hidden.Count == 0) _hiddenEntitiesByScene.Remove(node.SceneName);
        }
    }

    private HashSet<ulong> CollectStreamingDependencies(SceneData scene)
    {
        var dependencies = ScriptReturnPointResolver.GetNativeDependencies(scene, _host.LevelScripts);
        // Entity-based navigation needs the original area transform even across the map.
        dependencies.UnionWith(_host.EnumerateTrackedMissionAreas(scene));
        // Native electric links need their original actors even when the AOI cuts across a gate circuit.
        dependencies.UnionWith(DoorStateSync.ElectricDoorStreamingDependencies(scene));
        // TravelPoleBrain builds its next destinations from the scene's live
        // pole wrappers on arrival, even while leader movement packets pause.
        dependencies.UnionWith(_host.EnumerateTravelPoleActors(scene));
        return dependencies;
    }

    internal void RestoreStreamingDependencies(SceneData scene)
    {
        _streamingDependencies = CollectStreamingDependencies(scene);
    }

    private HashSet<ulong>? DeferredCircuitActors(SceneData scene, Vector position, out bool circuitCanEnter)
    {
        circuitCanEnter = false;
        HashSet<ulong>? deferred = null;
        foreach (var circuit in DoorStateSync.QuarryArrivalCircuits(scene))
        {
            if (_visible.ContainsKey(circuit.Source) ||
                !_host.TryGetInteractiveBool(circuit.Source, "is_on", out bool powered) || !powered)
                continue;
            // Seed the three native actors together near the authored controller center.
            if (circuit.StartShapes.Any(shape =>
                    EntityDemandAndJournalTracker.DistanceSq(shape.Offset, position) <=
                    PoweredCircuitArrivalRadius * PoweredCircuitArrivalRadius))
            {
                circuitCanEnter = true;
                continue;
            }
            deferred ??= [];
            deferred.Add(circuit.Source);
            deferred.Add(circuit.Door);
            deferred.Add(circuit.Terminal);
        }
        foreach (var circuit in DoorStateSync.BatteryArrivalCircuits(scene))
        {
            if (_visible.ContainsKey(circuit.Door.LevelLogicId) ||
                !DoorStateSync.IsBatteryCircuitPowered(scene, circuit, IsEntityDead, _host.TryGetInteractiveBool))
                continue;
            if (EntityDemandAndJournalTracker.DistanceSq(circuit.Door.Position, position) <=
                PoweredCircuitArrivalRadius * PoweredCircuitArrivalRadius)
            {
                circuitCanEnter = true;
                continue;
            }

            deferred ??= [];
            deferred.UnionWith(circuit.Actors);
        }
        foreach (var (door, source, actors) in DoorStateSync.SwitchArrivalCircuits(scene))
        {
            if (_visible.ContainsKey(door.LevelLogicId) || IsEntityDead(source) ||
                !_host.TryGetInteractiveBool(source, "is_on", out bool powered) || !powered ||
                door.LevelLogicId == DoorStateSync.WarehouseGate &&
                (!_host.TryGetInteractiveBool(door.LevelLogicId, "is_opened", out bool open) || !open))
                continue;
            if (EntityDemandAndJournalTracker.DistanceSq(door.Position, position) <=
                PoweredCircuitArrivalRadius * PoweredCircuitArrivalRadius)
            {
                circuitCanEnter = true;
                continue;
            }
            deferred ??= [];
            deferred.UnionWith(actors);
        }
        return deferred;
    }

    public (ScObjectEnterView? EnterView, ScObjectLeaveView? LeaveView) UpdatePosition(SceneData? scene, Vector newPos)
    {
        if (scene == null)
            return (null, null);

        bool full = _host.StreamsWholeScene;
        var deferredCircuitActors = DeferredCircuitActors(scene, newPos, out bool circuitCanEnter);
        var dependencies = CollectStreamingDependencies(scene);
        bool staleEligibility = !_streamingDependencies.SetEquals(dependencies) ||
            _visible.Keys.Any(id => FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity)) ||
            circuitCanEnter;
        _streamingDependencies = dependencies;
        if (_hasSwept && EntityDemandAndJournalTracker.DistanceSq(newPos, _lastSweepPos) < MinSweepMoveDeltaSq && !staleEligibility)
            return (null, null);

        _lastSweepPos = new Vector(newPos.X, newPos.Y, newPos.Z);
        _hasSwept = true;

        var leaveList = new List<LeaveObjectInfo>();
        var toRemove = new List<ulong>();
        foreach (var (id, info) in _visible)
        {
            if (_encounterMonsters.Contains(id)) continue;
            if ((!full && !_streamingDependencies.Contains(id) && EntityDemandAndJournalTracker.DistanceSq(info.Position, newPos) > LeaveRadiusSq) ||
                (FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity)))
            {
                toRemove.Add(id);
                leaveList.Add(new LeaveObjectInfo { ObjId = id, ObjType = info.EntityType });
            }
        }
        foreach (ulong id in toRemove)
        {
            _visible.Remove(id);
            _enemyDropPositions.Remove(id);
        }

        var enterMonsters = new List<SceneMonster>();
        var enterInteractives = new List<SceneInteractive>();
        var enterNpcs = new List<SceneNpc>();

        foreach (var enemy in scene.Enemies)
        {
            if (!IsEligibleForStreaming(enemy) || _visible.ContainsKey(enemy.LevelLogicId)) continue;
            if (full || EntityDemandAndJournalTracker.DistanceSq(enemy.Position, newPos) <= EnterRadiusSq)
            {
                _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
                enterMonsters.Add(EntityDemandAndJournalTracker.ToSceneMonster(enemy));
            }
        }
        foreach (var item in _host.EnumerateSceneInteractives(scene))
        {
            if (deferredCircuitActors?.Contains(item.LevelLogicId) == true ||
                !IsEligibleForStreaming(item) || _visible.ContainsKey(item.LevelLogicId) || _host.IsQuestLockBarrierCleared(item)) continue;
            if (full || _streamingDependencies.Contains(item.LevelLogicId) || EntityDemandAndJournalTracker.DistanceSq(item.Position, newPos) <= EnterRadiusSq)
            {
                _visible[item.LevelLogicId] = (item.EntityType, item.Position);
                enterInteractives.Add(ToSceneInteractive(item));
            }
        }
        foreach (var npc in scene.Npcs)
        {
            var pos = _demands.GetNpcPosition(_host.CurrentScene, npc);
            if (!IsEligibleForStreaming(npc) || _visible.ContainsKey(npc.LevelLogicId)) continue;
            if (full || EntityDemandAndJournalTracker.DistanceSq(pos, newPos) <= EnterRadiusSq)
            {
                _visible[npc.LevelLogicId] = (npc.EntityType, pos);
                enterNpcs.Add(_demands.ToSceneNpc(_host.CurrentScene, npc));
            }
        }

        ScObjectEnterView? enterView = enterMonsters.Count > 0 || enterInteractives.Count > 0 || enterNpcs.Count > 0
            ? new ScObjectEnterView
            {
                SceneName = _host.CurrentScene,
                SceneId = _host.CurrentSceneId,
                Detail = new SceneObjectDetailContainer { MonsterList = enterMonsters, InteractiveList = enterInteractives, NpcList = enterNpcs },
                HasExtraObject = false
            }
            : null;
        ScObjectLeaveView? leaveView = leaveList.Count > 0
            ? new ScObjectLeaveView { SceneName = _host.CurrentScene, SceneId = _host.CurrentSceneId, ObjList = leaveList }
            : null;
        return (enterView, leaveView);
    }

    public List<MoveObjectMoveInfo> ApplyNpcTransforms(SceneData? scene, IReadOnlyDictionary<ulong, NpcTransform> transforms) =>
        _demands.ApplyNpcTransforms(scene, _host.CurrentScene, transforms, _visible);

    public List<MoveObjectMoveInfo> GetStreamedNpcTransformMoves(IEnumerable<ulong> ids) =>
        _demands.GetStreamedNpcTransformMoves(_host.CurrentScene, ids, IsEntityVisible);

    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshPopulation(SceneData scene,
        ReconstructedPopulation population, MissionConfigLoader catalog, bool stream)
    {
        if (scene.SceneId != _host.CurrentScene) return (null, null);
        PopulationIssues.Clear();
        var next = population.Resolve(scene, _host.Missions, catalog, PopulationIssues).GroupBy(d => d.Id)
            .ToDictionary(g => g.Key, g => string.Join(" | ", g.Select(d => d.Source)));
        var previous = _demands.ReplacePopulationDemands(_host.CurrentScene, next);
        if (!stream) return (null, null);

        var leaves = CollectExpiredDemandLeaves(scene, previous.Keys.Except(next.Keys));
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

    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshQuestDemands(SceneData scene,
        IReadOnlyDictionary<ulong, string> nextDemands, bool stream)
    {
        if (!string.Equals(scene.SceneId, _host.CurrentScene, StringComparison.OrdinalIgnoreCase)) return (null, null);
        var previous = _demands.ReplaceQuestDemands(_host.CurrentScene, nextDemands);
        if (!stream) return (null, null);

        var leaves = CollectExpiredDemandLeaves(scene, previous.Keys.Except(nextDemands.Keys));
        var enterNpcs = new List<SceneNpc>();
        var enterAreas = new List<SceneInteractive>();
        foreach (ulong id in nextDemands.Keys)
        {
            if (scene.InteractivesById.TryGetValue(id, out var area) && area.IsQuestDemandArea &&
                IsEligibleForStreaming(area) && !_visible.ContainsKey(id))
            {
                _host.PrepareInteractiveProperties(area);
                _visible[id] = (area.EntityType, area.Position);
                enterAreas.Add(ToSceneInteractive(area));
            }
            if (scene.NpcsById.TryGetValue(id, out var npc) && IsEligibleForStreaming(npc) && !_visible.ContainsKey(id))
            {
                _visible[id] = (npc.EntityType, _demands.GetNpcPosition(_host.CurrentScene, npc));
                enterNpcs.Add(_demands.ToSceneNpc(_host.CurrentScene, npc));
            }
        }

        ScObjectEnterView? enterView = enterNpcs.Count == 0 && enterAreas.Count == 0 ? null : new ScObjectEnterView
        {
            SceneName = _host.CurrentScene,
            SceneId = _host.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { NpcList = enterNpcs, InteractiveList = enterAreas },
            HasExtraObject = false
        };
        ScObjectLeaveView? leaveView = leaves.Count == 0 ? null : new ScObjectLeaveView
            { SceneName = _host.CurrentScene, SceneId = _host.CurrentSceneId, ObjList = leaves };

        foreach (ulong id in previous.Keys.Except(nextDemands.Keys))
            RecordNpcVisibilityDecision(scene, [id], false, "quest-demand-ended", leave: leaveView);
        foreach (var (id, source) in nextDemands)
            RecordNpcVisibilityDecision(scene, [id], true, source, enter: enterView);
        return (enterView, leaveView);
    }

    private List<LeaveObjectInfo> CollectExpiredDemandLeaves(SceneData scene, IEnumerable<ulong> removedIds)
    {
        var leaves = new List<LeaveObjectInfo>();
        foreach (ulong id in removedIds)
        {
            if (FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity) && _visible.Remove(id, out var visible))
                leaves.Add(new() { ObjId = id, ObjType = visible.EntityType });
        }
        return leaves;
    }

    /// <summary>Invalidate only interactive presentation after native revival resets.
    /// Durable Show/Hide/death/properties and script state are unchanged.</summary>
    public ScObjectLeaveView? InvalidateRevivalInteractives(SceneData? scene)
    {
        if (scene == null || scene.SceneId != _host.CurrentScene) return null;
        var ids = _visible.Keys.Where(id => FindSceneEntity(scene, id) is LvInteractive).ToList();
        var leave = new ScObjectLeaveView
        {
            SceneName = _host.CurrentScene,
            SceneId = _host.CurrentSceneId,
            ObjList = ids.Select(id => new LeaveObjectInfo { ObjId = id, ObjType = _visible[id].EntityType }).ToList()
        };
        foreach (ulong id in ids) _visible.Remove(id);
        _hasSwept = false; // Reconcile even if the player revives without moving.
        return ids.Count == 0 ? null : leave;
    }

    // Packet preparation is deliberately not labelled delivery/rendering. The
    // recording's outgoing frame list supplies the independent wire evidence.
    public void RecordNpcVisibilityDecision(SceneData? scene, IEnumerable<ulong> ids, bool show,
        string source, ScObjectEnterView? enter = null, ScObjectLeaveView? leave = null) =>
        _demands.RecordVisibilityDecision(scene, _host.CurrentScene, ids, show, source,
            id => FindSceneEntity(scene, id), IsEntityDead, IsEntityVisible, GetEntityVisibilityReason, enter, leave);

    internal void LoadFromSave(WorldSaveState world)
    {
        ClearEnemyDropView();
        RemoveEncounterMonsters();
        _demands.ClearDemands();
        _deadEntities.Clear();
        _inactiveSceneEntities.Clear();
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in world.InactiveSceneEntityStates)
                if (!string.Equals(scene, _host.CurrentScene, StringComparison.OrdinalIgnoreCase))
                    _inactiveSceneEntities[scene] = new() { Dead = [.. state.Dead], Revealed = [.. state.Revealed] };
        foreach (ulong deadId in world.DeadEntities) _deadEntities.Add(deadId);

        _revealedHiddenEntities.Clear();
        _hiddenEntitiesByScene.Clear();
        if (world.HiddenEntitiesByScene != null)
            foreach (var (scene, ids) in world.HiddenEntitiesByScene)
                _hiddenEntitiesByScene[scene] = [.. ids];
        foreach (ulong revId in world.RevealedEntities) _revealedHiddenEntities.Add(revId);
        _demands.LoadTransforms(world.NpcTransformsByScene);
    }

    internal void PopulateWorldSave(WorldSaveState world)
    {
        world.DeadEntities = [.. _deadEntities];
        world.RevealedEntities = [.. _revealedHiddenEntities];
        world.NpcTransformsByScene = _demands.ExportTransforms();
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
        ClearEnemyDropView();
        if (c.EnemyDropPositions != null)
            foreach (var (id, position) in c.EnemyDropPositions) _enemyDropPositions[id] = position;
        if (c.EnemyDropViews != null)
            foreach (var (id, expires) in c.EnemyDropViews) _enemyDropViews[id] = expires;
        _encounterMonsters.Clear();
        _temporaryInteractives.Clear();
        if (c.TemporaryInteractives != null)
            foreach (var (origin, id) in c.TemporaryInteractives) _temporaryInteractives.Add(origin, id);
        _removedTemporaryInteractives.Clear();
        if (c.RemovedTemporaryInteractives != null) _removedTemporaryInteractives.UnionWith(c.RemovedTemporaryInteractives);
        _queuedTemporaryInteractives.Clear();
        if (c.QueuedTemporaryInteractives != null) _queuedTemporaryInteractives.AddRange(c.QueuedTemporaryInteractives);
        _visible.Clear();
        foreach (var (id, v) in c.Visible) _visible[id] = (v.EntityType, v.Position);
        _nextDynamicEntityId = c.NextDynamicId;
        foreach (var (id, entity) in c.Visible)
            if (entity.EntityType == 16 && IsAllocatedEncounterMonsterId(id))
                _encounterMonsters.Add(id);
        _lastSweepPos = c.LastSweep;
        _hasSwept = c.HasSwept;
    }

    internal SceneInteractive ToSceneInteractive(LvInteractive item) =>
        EntityDemandAndJournalTracker.ToSceneInteractive(item, _host.BuildInteractiveProperties(item));
}
