using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    private readonly Dictionary<string, HashSet<ulong>> _hiddenEntitiesByScene = new(StringComparer.OrdinalIgnoreCase);

    private bool IsExplicitlyHidden(ulong id) =>
        _hiddenEntitiesByScene.TryGetValue(CurrentScene, out var hidden) && hidden.Contains(id);

    public string GetEntityVisibilityReason(LvEntityBase entity) =>
        !IsDungeonEntityAllowed(entity) ? "dungeon-variant-ineligible" :
        IsEntityDead(entity.LevelLogicId) ? "dead" :
        IsExplicitlyHidden(entity.LevelLogicId) ? "explicitly-hidden" :
        IsReconstructedBarrierExcluded(entity) ? ReconstructedBarriers.Reason :
        entity.DefaultHide && !IsEntityRevealed(entity.LevelLogicId) && !HasPopulationDemand(entity.LevelLogicId) ? "default-hidden-awaiting-show" :
        HasPopulationDemand(entity.LevelLogicId) ? "reconstructed-active-mission-demand" :
        IsEntityVisible(entity.LevelLogicId) ? "streamed" : "not-streamed";

    private void ClearExplicitHide(ulong id)
    {
        if (_hiddenEntitiesByScene.TryGetValue(CurrentScene, out var hidden))
        {
            hidden.Remove(id);
            if (hidden.Count == 0) _hiddenEntitiesByScene.Remove(CurrentScene);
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

    public bool IsEntityRevealed(ulong id) => _revealedHiddenEntities.Contains(id);
    public bool IsEntityVisible(ulong id) => _visible.ContainsKey(id);
    public bool IsEntityDead(ulong id) => _deadEntities.Contains(id);
    public void ForgetStreamedEntity(ulong id) => _visible.Remove(id);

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

    public ScObjectEnterView? RevealEntities(SceneData? scene, IEnumerable<ulong> entityIds)
    {
        if (scene == null || !string.Equals(scene.SceneId, CurrentScene, StringComparison.OrdinalIgnoreCase)) return null;

        var monsters = new List<SceneMonster>();
        var interactives = new List<SceneInteractive>();
        var npcs = new List<SceneNpc>();

        foreach (ulong id in entityIds)
        {
            if (id == 0) continue;
            var entity = FindSceneEntity(scene, id);
            if (entity == null) continue;
            if (!IsDungeonEntityAllowed(entity) || IsRetiredStoryEntity(entity)) continue;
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
                MergeDefaultInteractiveProperties(inter);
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
            SceneName = CurrentScene,
            SceneId = CurrentSceneId,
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
            if (!_hiddenEntitiesByScene.TryGetValue(CurrentScene, out var hidden))
                _hiddenEntitiesByScene[CurrentScene] = hidden = [];
            hidden.Add(id);
            _revealedHiddenEntities.Remove(id);
            if (_visible.Remove(id, out var info))
            {
                leaveList.Add(new LeaveObjectInfo { ObjType = info.EntityType, ObjId = id });
            }
        }

        if (leaveList.Count == 0)
            return null;

        return new ScObjectLeaveView
        {
            SceneName = CurrentScene,
            SceneId = CurrentSceneId,
            ObjList = leaveList
        };
    }

    public IReadOnlyDictionary<string, DynamicParameter> UpdateInteractiveProperties(
        ulong entityId,
        IReadOnlyDictionary<string, DynamicParameter> delta)
    {
        if (!_interactiveProps.TryGetValue(entityId, out var dict))
        {
            dict = [];
            _interactiveProps[entityId] = dict;
        }
        foreach (var (k, v) in delta)
            dict[k] = v;
        return dict;
    }

    public IReadOnlyDictionary<string, DynamicParameter>? GetInteractiveProperties(ulong entityId) =>
        _interactiveProps.TryGetValue(entityId, out var dict) ? dict : null;

    public IReadOnlyDictionary<string, DynamicParameter>? GetInteractiveProperties(string scene, ulong entityId) =>
        string.Equals(scene, CurrentScene, StringComparison.OrdinalIgnoreCase) ? GetInteractiveProperties(entityId) :
        _savedInteractivePropsByScene.GetValueOrDefault(scene)?.GetValueOrDefault(entityId);

    public IReadOnlyDictionary<ulong, Dictionary<string, DynamicParameter>> AllInteractiveProperties => _interactiveProps;

    public IReadOnlyList<ulong> GetCompletedQuestLockBarriers(SceneData? scene, MissionConfigLoader catalog)
    {
        if (scene == null) return [];
        var ids = new List<ulong>();
        foreach (var item in scene.Interactives)
        {
            if (!_visible.ContainsKey(item.LevelLogicId))
                continue;
            if (IsQuestLockBarrierCleared(item, catalog))
                ids.Add(item.LevelLogicId);
        }
        return ids;
    }

    private bool IsQuestLockBarrierCleared(LvInteractive item, MissionConfigLoader? catalog = null)
    {
        if (!string.Equals(item.EntityDataIdKey, "int_barrierwall_questlocknetwork", StringComparison.OrdinalIgnoreCase))
            return false;

        var questProp = item.Properties.FirstOrDefault(p => string.Equals(p.Key, "quest_id", StringComparison.Ordinal));
        string? lockQuestId = questProp?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (string.IsNullOrWhiteSpace(lockQuestId))
            return false;

        return _activeMissionCatalog != null
            ? Missions.IsQuestCompletedOrPassed(lockQuestId, _activeMissionCatalog)
            : (catalog != null && Missions.IsQuestCompletedOrPassed(lockQuestId, catalog));
    }

    public bool TryGetInteractiveBool(ulong entityId, string key, out bool value)
    {
        value = false;
        if (!_interactiveProps.TryGetValue(entityId, out var dict) || !dict.TryGetValue(key, out var p))
            return false;
        if (p.ValueBoolList.Count > 0) { value = p.ValueBoolList[0]; return true; }
        if (p.ValueIntList.Count > 0) { value = p.ValueIntList[0] != 0; return true; }
        return false;
    }
}
