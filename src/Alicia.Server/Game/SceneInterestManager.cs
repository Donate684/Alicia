using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Manages per-session player position and spatial entity visibility (AOI streaming)
/// with enter/leave hysteresis to prevent flickering at range boundaries.
/// </summary>
public sealed partial class SceneInterestManager
{
    private const float EnterRadius = 80.0f;
    private const float LeaveRadius = 120.0f;
    private const float MinSweepMoveDelta = 3.0f;

    private const float EnterRadiusSq = EnterRadius * EnterRadius;
    private const float LeaveRadiusSq = LeaveRadius * LeaveRadius;
    private const float MinSweepMoveDeltaSq = MinSweepMoveDelta * MinSweepMoveDelta;

    private readonly Dictionary<ulong, (int EntityType, LvVector3 Position)> _visible = [];
    private readonly HashSet<ulong> _deadEntities = [];
    private readonly HashSet<ulong> _revealedHiddenEntities = [];
    private readonly Dictionary<ulong, Dictionary<string, DynamicParameter>> _interactiveProps = [];
    private readonly Dictionary<string, Dictionary<ulong, Dictionary<string, DynamicParameter>>> _savedInteractivePropsByScene =
        new(StringComparer.OrdinalIgnoreCase);
    private ulong _nextDynamicEntityId = 900_000;
    private Vector _lastSweepPos = new();
    private bool _hasSwept;

    public string Uid { get; set; } = "default";
    public string CurrentScene { get; private set; } = "map01_dg003";
    public ulong CurrentSceneId { get; private set; } = 11;
    public ulong LeaderObjId { get; set; } = 1;
    public bool PendingTeleportOnSceneLoad { get; set; }
    public Vector Position { get; set; } = new(825.11f, 14.602f, 421.61f);
    public Vector Rotation { get; set; } = new(0.0f, -101.1418f, 0.0f);
    public List<string> OwnedChars { get; } = ["chr_0003_endmin"];
    public List<string> TeamChars { get; } = ["chr_0003_endmin"];
    public MissionManager Missions { get; } = new();
    public LevelScriptManager LevelScripts { get; } = new();
    public HashSet<string> AcceptedGuideGroups { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, SceneMapMark> DynamicMapMarks { get; } = new(StringComparer.Ordinal);
    public string TrackPointMarkInstId { get; set; } = string.Empty;

    public void ResetToPrologue(TableAssetsLoader tables)
    {
        CurrentScene = "map01_dg003";
        ulong sid = tables.GetSceneId("map01_dg003");
        CurrentSceneId = sid != 0 ? sid : 11;
        Position = new Vector(825.11f, 14.602f, 421.61f);
        Rotation = new Vector(0.0f, -101.1418f, 0.0f);
        LastCampId = 0;
        RevivalMode = 0;
        CheckpointScene = string.Empty;
        CheckpointPos = new Vector();
        OwnedChars.Clear();
        OwnedChars.Add("chr_0003_endmin");
        TeamChars.Clear();
        TeamChars.Add("chr_0003_endmin");
        Teams.Clear();
        CharProfiles.Clear();
        Inventory.Clear();
        EnsureCharProfilesAndTeams(tables);
        _deadEntities.Clear();
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
        AcceptedGuideGroups.Clear();
        LevelScripts.ResetAll();
        Missions.ResetToStarter(tables.Missions);
    }

    public void TransitionToScene(
        string sceneName,
        ulong sceneId,
        Vector position,
        Vector rotation,
        IEnumerable<string>? teamOverride = null)
    {
        SyncCurrentInteractivePropsToSaved();
        CurrentScene = sceneName;
        CurrentSceneId = sceneId != 0 ? sceneId : CurrentSceneId;
        Position = position;
        Rotation = rotation;
        PendingTeleportOnSceneLoad = true;
        _visible.Clear();
        _deadEntities.Clear();
        _revealedHiddenEntities.Clear();
        _interactiveProps.Clear();
        RestoreInteractivePropsForScene(sceneName);
        _hasSwept = false;

        if (teamOverride != null)
        {
            var nextTeam = teamOverride.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).ToList();
            foreach (string id in nextTeam)
            {
                if (!OwnedChars.Contains(id, StringComparer.Ordinal))
                    OwnedChars.Add(id);
            }
            var teamIds = new List<ulong>();
            for (int i = 0; i < OwnedChars.Count; i++)
            {
                ulong objId = (ulong)(i + 1);
                if (!CharStates.ContainsKey(objId))
                    CharStates[objId] = (1500.0, 0.0f, false);
            }
            if (nextTeam.Count > 0)
            {
                TeamChars.Clear();
                TeamChars.AddRange(nextTeam);
                foreach (string tpl in nextTeam)
                {
                    int idx = OwnedChars.FindIndex(o => string.Equals(o, tpl, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0) teamIds.Add((ulong)(idx + 1));
                }
                if (Teams.Count > 0 && CurrTeamIndex >= 0 && CurrTeamIndex < Teams.Count)
                {
                    Teams[CurrTeamIndex].CharTeam = teamIds;
                    Teams[CurrTeamIndex].LeaderId = teamIds.Count > 0 ? teamIds[0] : 1;
                }
            }
            LeaderObjId = teamIds.Count > 0 ? teamIds[0] : 1;
        }
    }

    public void ResetToFreeroam(TableAssetsLoader tables)
    {
        CurrentScene = "map01_lv001";
        ulong sid = tables.GetSceneId("map01_lv001");
        CurrentSceneId = sid != 0 ? sid : 21;
        Position = new Vector(469.0f, 107.11f, 217.83f);
        Rotation = new Vector(0.0f, 0.0f, 0.0f);
        OwnedChars.Clear();
        OwnedChars.AddRange(["chr_0013_aglina", "chr_0004_pelica", "chr_0005_chen", "chr_0006_wolfgd"]);
        TeamChars.Clear();
        TeamChars.AddRange(OwnedChars);
        Teams.Clear();
        CharProfiles.Clear();
        EnsureCharProfilesAndTeams(tables);
        _deadEntities.Clear();
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
    }

    public Dictionary<ulong, (double Hp, float Sp, bool IsDead)> CharStates { get; } = new()
    {
        [1] = (1500.0, 0.0f, false)
    };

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

    public void MarkEntitiesRevealed(IEnumerable<ulong> entityIds)
    {
        foreach (ulong id in entityIds)
        {
            if (id != 0) _revealedHiddenEntities.Add(id);
        }
    }

    public ScObjectEnterView? RevealEntities(SceneData? scene, IEnumerable<ulong> entityIds)
    {
        if (scene == null) return null;

        var monsters = new List<SceneMonster>();
        var interactives = new List<SceneInteractive>();
        var npcs = new List<SceneNpc>();

        foreach (ulong id in entityIds)
        {
            if (id == 0) continue;
            _revealedHiddenEntities.Add(id);
            if (_deadEntities.Contains(id) || _visible.ContainsKey(id))
                continue;

            if (scene.EnemiesById.TryGetValue(id, out var enemy))
            {
                _visible[id] = (enemy.EntityType, enemy.Position);
                monsters.Add(ToSceneMonster(enemy));
            }
            else if (scene.InteractivesById.TryGetValue(id, out var inter))
            {
                MergeDefaultInteractiveProperties(inter);
                _visible[id] = (inter.EntityType, inter.Position);
                interactives.Add(ToSceneInteractive(inter));
            }
            else if (scene.NpcsById.TryGetValue(id, out var npc))
            {
                _visible[id] = (npc.EntityType, npc.Position);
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

    private MissionConfigLoader? _activeMissionCatalog;
    public void BindMissionCatalog(MissionConfigLoader catalog) => _activeMissionCatalog = catalog;

    public bool TryGetInteractiveBool(ulong entityId, string key, out bool value)
    {
        value = false;
        if (!_interactiveProps.TryGetValue(entityId, out var dict) || !dict.TryGetValue(key, out var p))
            return false;
        if (p.ValueBoolList.Count > 0) { value = p.ValueBoolList[0]; return true; }
        if (p.ValueIntList.Count > 0) { value = p.ValueIntList[0] != 0; return true; }
        return false;
    }

    public (List<SceneMonster> Monsters, List<SceneInteractive> Interactives, List<SceneNpc> Npcs) InitializeScene(
        SceneData? scene, string sceneName, ulong sceneId, Vector spawnPos, Vector spawnRot, bool resetDead = true)
    {
        CurrentScene = sceneName;
        CurrentSceneId = sceneId;
        Position = spawnPos;
        Rotation = spawnRot;
        _visible.Clear();
        if (resetDead)
        {
            SyncCurrentInteractivePropsToSaved();
            _deadEntities.Clear();
            _revealedHiddenEntities.Clear();
            _interactiveProps.Clear();
            RestoreInteractivePropsForScene(sceneName);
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
            if (_deadEntities.Contains(enemy.LevelLogicId))
                continue;
            if (enemy.DefaultHide && !_revealedHiddenEntities.Contains(enemy.LevelLogicId))
                continue;

            if (DistanceSq(enemy.Position, spawnPos) > EnterRadiusSq)
                continue;

            _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
            monsters.Add(ToSceneMonster(enemy));
        }

        foreach (var item in scene.Interactives)
        {
            MergeDefaultInteractiveProperties(item);

            if (_deadEntities.Contains(item.LevelLogicId))
                continue;
            if (item.DefaultHide && !_revealedHiddenEntities.Contains(item.LevelLogicId))
                continue;
            if (IsQuestLockBarrierCleared(item))
                continue;

            if (DistanceSq(item.Position, spawnPos) > EnterRadiusSq)
                continue;

            _visible[item.LevelLogicId] = (item.EntityType, item.Position);
            interactives.Add(ToSceneInteractive(item));
        }

        foreach (var npc in scene.Npcs)
        {
            if (_deadEntities.Contains(npc.LevelLogicId))
                continue;
            if (npc.DefaultHide && !_revealedHiddenEntities.Contains(npc.LevelLogicId))
                continue;

            if (DistanceSq(npc.Position, spawnPos) > EnterRadiusSq)
                continue;

            _visible[npc.LevelLogicId] = (npc.EntityType, npc.Position);
            npcs.Add(ToSceneNpc(npc));
        }

        return (monsters, interactives, npcs);
    }

    public (ScObjectEnterView? EnterView, ScObjectLeaveView? LeaveView) UpdatePosition(
        SceneData? scene, Vector newPos, Vector? newRot)
    {
        Position = newPos;
        if (newRot != null)
            Rotation = newRot;

        if (scene == null)
            return (null, null);

        if (_hasSwept && DistanceSq(newPos, _lastSweepPos) < MinSweepMoveDeltaSq)
            return (null, null);

        _lastSweepPos = new Vector(newPos.X, newPos.Y, newPos.Z);
        _hasSwept = true;

        var leaveList = new List<LeaveObjectInfo>();
        var toRemove = new List<ulong>();

        foreach (var (id, info) in _visible)
        {
            if (DistanceSq(info.Position, newPos) > LeaveRadiusSq)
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
            if (_deadEntities.Contains(enemy.LevelLogicId) || _visible.ContainsKey(enemy.LevelLogicId))
                continue;
            if (enemy.DefaultHide && !_revealedHiddenEntities.Contains(enemy.LevelLogicId))
                continue;

            if (DistanceSq(enemy.Position, newPos) <= EnterRadiusSq)
            {
                _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
                enterMonsters.Add(ToSceneMonster(enemy));
            }
        }

        foreach (var item in scene.Interactives)
        {
            if (_deadEntities.Contains(item.LevelLogicId) || _visible.ContainsKey(item.LevelLogicId))
                continue;
            if (item.DefaultHide && !_revealedHiddenEntities.Contains(item.LevelLogicId))
                continue;
            if (IsQuestLockBarrierCleared(item))
                continue;

            if (DistanceSq(item.Position, newPos) <= EnterRadiusSq)
            {
                _visible[item.LevelLogicId] = (item.EntityType, item.Position);
                enterInteractives.Add(ToSceneInteractive(item));
            }
        }

        foreach (var npc in scene.Npcs)
        {
            if (_deadEntities.Contains(npc.LevelLogicId) || _visible.ContainsKey(npc.LevelLogicId))
                continue;
            if (npc.DefaultHide && !_revealedHiddenEntities.Contains(npc.LevelLogicId))
                continue;

            if (DistanceSq(npc.Position, newPos) <= EnterRadiusSq)
            {
                _visible[npc.LevelLogicId] = (npc.EntityType, npc.Position);
                enterNpcs.Add(ToSceneNpc(npc));
            }
        }

        ScObjectEnterView? enterView = enterMonsters.Count > 0 || enterInteractives.Count > 0 || enterNpcs.Count > 0
            ? new ScObjectEnterView
            {
                SceneName = CurrentScene,
                SceneId = CurrentSceneId,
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
            ? new ScObjectLeaveView
            {
                SceneName = CurrentScene,
                SceneId = CurrentSceneId,
                ObjList = leaveList
            }
            : null;

        return (enterView, leaveView);
    }

    private static SceneMonster ToSceneMonster(LvEnemy enemy) => new()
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

    private SceneInteractive ToSceneInteractive(LvInteractive item) => new()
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
        Properties = _interactiveProps.TryGetValue(item.LevelLogicId, out var props)
            ? new Dictionary<string, DynamicParameter>(props)
            : LevelScriptManager.ConvertProperties(item.Properties)
    };

    private static SceneNpc ToSceneNpc(LvNpc npc) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = npc.LevelLogicId,
            TemplateId = npc.EntityDataIdKey,
            Position = new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z),
            Rotation = new Vector(npc.Rotation.X, npc.Rotation.Y, npc.Rotation.Z),
            Type = npc.EntityType,
            BelongLevelScriptId = npc.BelongLevelScriptId
        }
    };

    private static float DistanceSq(LvVector3 a, Vector b)
    {
        float dx = a.X - b.X;
        float dy = a.Y - b.Y;
        float dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }

    private static float DistanceSq(Vector a, Vector b)
    {
        float dx = a.X - b.X;
        float dy = a.Y - b.Y;
        float dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }
}
