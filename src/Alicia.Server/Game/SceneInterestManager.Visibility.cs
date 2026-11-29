using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{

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
            if (IsExplicitlyHidden(enemy.LevelLogicId) || (enemy.DefaultHide && !_revealedHiddenEntities.Contains(enemy.LevelLogicId)))
                continue;

            if (DistanceSq(enemy.Position, newPos) <= EnterRadiusSq)
            {
                _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
                enterMonsters.Add(ToSceneMonster(enemy));
            }
        }

        foreach (var item in EnumerateSceneInteractives(scene))
        {
            if (_deadEntities.Contains(item.LevelLogicId) || _visible.ContainsKey(item.LevelLogicId))
                continue;
            if (IsExplicitlyHidden(item.LevelLogicId) || (item.DefaultHide && !_revealedHiddenEntities.Contains(item.LevelLogicId)))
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
            if (IsExplicitlyHidden(npc.LevelLogicId) || (npc.DefaultHide && !_revealedHiddenEntities.Contains(npc.LevelLogicId)))
                continue;

            if (DistanceSq(GetNpcPosition(npc), newPos) <= EnterRadiusSq)
            {
                _visible[npc.LevelLogicId] = (npc.EntityType, GetNpcPosition(npc));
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

    private SceneNpc ToSceneNpc(LvNpc npc) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = npc.LevelLogicId,
            TemplateId = npc.EntityDataIdKey,
            Position = GetNpcTransform(npc.LevelLogicId)?.Copy().Position ?? new Vector(npc.Position.X, npc.Position.Y, npc.Position.Z),
            Rotation = GetNpcTransform(npc.LevelLogicId)?.Copy().Rotation ?? new Vector(npc.Rotation.X, npc.Rotation.Y, npc.Rotation.Z),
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
