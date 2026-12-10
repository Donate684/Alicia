using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private static readonly JsonSerializerOptions DebugDumpJsonOptions = new()
    {
        WriteIndented = true
    };

    public string GetDebugStateJson()
    {
        if (_sessions.IsEmpty)
        {
            return JsonSerializer.Serialize(new
            {
                timestamp = DateTimeOffset.Now.ToString("O"),
                activeSessions = 0,
                sessions = Array.Empty<object>()
            }, DebugDumpJsonOptions);
        }

        var list = _sessions.Select(kv => BuildSessionSnapshotObject(kv.Key, kv.Value.Interest)).ToList();
        return JsonSerializer.Serialize(new
        {
            timestamp = DateTimeOffset.Now.ToString("O"),
            activeSessions = list.Count,
            sessions = list
        }, DebugDumpJsonOptions);
    }

    public string DumpStateToDisk(SceneInterestManager interest, string endpoint = "local")
    {
        string logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Alicia",
            "logs");
        Directory.CreateDirectory(logDir);

        string dumpPath = Path.Combine(logDir, "state_dump.json");
        string tmpPath = Path.Combine(logDir, "state_dump.json.tmp");
        string json = JsonSerializer.Serialize(BuildSessionSnapshotObject(endpoint, interest), DebugDumpJsonOptions);
        File.WriteAllText(tmpPath, json);
        File.Move(tmpPath, dumpPath, overwrite: true);
        return dumpPath;
    }

    private object BuildSessionSnapshotObject(string endpoint, SceneInterestManager interest)
    {
        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeQuests = BuildQuestSnapshots(interest);
        var scriptSnapshots = BuildScriptSnapshots(interest);
        var nearby = BuildNearbyEntitySnapshots(interest, sceneData, radius: 35.0f);

        return new
        {
            timestamp = DateTimeOffset.Now.ToString("O"),
            endpoint,
            uid = interest.Uid,
            authenticated = interest.IsAuthenticated,
            scene = interest.CurrentScene,
            sceneId = interest.CurrentSceneId,
            position = new { x = Math.Round(interest.Position.X, 3), y = Math.Round(interest.Position.Y, 3), z = Math.Round(interest.Position.Z, 3) },
            rotation = new { x = Math.Round(interest.Rotation.X, 2), y = Math.Round(interest.Rotation.Y, 2), z = Math.Round(interest.Rotation.Z, 2) },
            leaderObjId = interest.LeaderObjId,
            teamChars = interest.TeamChars,
            trackMissionId = interest.Missions.TrackMissionId,
            activeMissions = interest.Missions.ActiveMissions.Values
                .Where(m => m.MissionState == 2)
                .Select(m => new { m.MissionId, m.MissionState, m.SucceedId })
                .ToList(),
            activeQuests,
            scripts = scriptSnapshots,
            scriptGraphTrace = interest.LevelScripts.RecentExecutionTrace,
            nearbyEntities = nearby,
            npcSceneLoading = interest.AwaitingInitialSceneLoad,
            npcPlacements = BuildNpcPlacementSnapshots(interest, sceneData),
            npcVisibilityDecisions = interest.NpcVisibilityDecisions,
            entityVisibilityDecisions = interest.EntityVisibilityDecisions,
            dungeons = interest.Dungeons,
            dungeonVariant = interest.DungeonVariant,
            reconstructedEntityDemands = interest.ReconstructedEntityDemands,
            questEntityDemands = interest.QuestEntityDemands,
            reconstructionIssues = interest.PopulationIssues,
            inventory = new
            {
                bagGrids = interest.Inventory.BagGrids
                    .OrderBy(kv => kv.Key)
                    .Select(kv => new { slot = kv.Key, id = kv.Value.Id, count = kv.Value.Count })
                    .ToList(),
                quickBar = interest.Inventory.QuickBarItems,
                specialItems = interest.Inventory.SpecialItems,
                missionItems = interest.Inventory.MissionItems,
                factoryItems = interest.Inventory.FactoryItems
            }
        };
    }

    private List<object> BuildQuestSnapshots(SceneInterestManager interest)
    {
        var result = new List<object>();
        foreach (var q in interest.Missions.ActiveQuests.Values.Where(q => q.QuestState == 2))
        {
            var qDef = interest.Missions.ResolveQuestDefinition(q.QuestId, _tables.Missions);

            var objectives = q.Objectives.Values.Select(o =>
            {
                var cond = qDef?.Objectives.FirstOrDefault(od => od.Condition?.ConditionId == o.ConditionId)?.Condition;
                return new
                {
                    o.ConditionId,
                    o.IsComplete,
                    value = o.Values.GetValueOrDefault(o.ConditionId),
                    condType = cond?.Type,
                    scene = cond?.SceneId,
                    scriptId = cond?.ScriptId,
                    targetId = cond?.TargetId,
                    targetIds = cond?.TargetIds.Count > 0 ? cond.TargetIds : null,
                    propertyKey = cond?.PropertyKey,
                    targetBool = cond?.TargetBool,
                    targetInt = cond?.TargetInt,
                    dialogId = cond?.DialogId,
                    itemId = cond?.ItemId,
                    areaId = cond?.AreaId,
                    guideGroupId = cond?.GuideGroupId
                };
            }).ToList();

            result.Add(new
            {
                q.QuestId,
                q.QuestState,
                rewardId = qDef?.RewardId,
                objectives
            });
        }
        return result;
    }

    private static List<object> BuildScriptSnapshots(SceneInterestManager interest)
    {
        var runtimes = interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene);
        if (runtimes == null) return [];

        return runtimes
            .Where(kv => kv.Value.State is LevelScriptState.Active or LevelScriptState.Disabled || kv.Value.Blackboard.Count > 0)
            .OrderBy(kv => kv.Key)
            .Select(kv => new
            {
                scriptId = kv.Key,
                state = kv.Value.State.ToString(),
                committedSteps = kv.Value.CommittedCacheSteps,
                properties = FormatDynamicMap(kv.Value.Properties),
                blackboard = FormatDynamicMap(kv.Value.Blackboard)
            })
            .Cast<object>()
            .ToList();
    }

    private static List<object> BuildNearbyEntitySnapshots(SceneInterestManager interest, SceneData? sceneData, float radius)
    {
        if (sceneData == null) return [];
        float maxDistSq = radius * radius;
        var pos = interest.Position;
        var list = new List<(float DistSq, object Item)>();

        void AddIfNear(LvEntityBase entity, string kind, Dictionary<string, object>? props)
        {
            float dx = entity.Position.X - pos.X;
            float dy = entity.Position.Y - pos.Y;
            float dz = entity.Position.Z - pos.Z;
            float dSq = dx * dx + dy * dy + dz * dz;
            if (dSq > maxDistSq) return;

            list.Add((dSq, new
            {
                id = entity.LevelLogicId,
                kind,
                template = entity.EntityDataIdKey,
                dist = Math.Round(MathF.Sqrt(dSq), 2),
                visible = interest.IsEntityVisible(entity.LevelLogicId),
                visibilityReason = interest.GetEntityVisibilityReason(entity),
                dead = interest.IsEntityDead(entity.LevelLogicId),
                defaultHide = entity.DefaultHide,
                scriptId = entity.BelongLevelScriptId,
                props
            }));
        }

        foreach (var i in sceneData.Interactives)
        {
            var runtimeProps = interest.GetInteractiveProperties(i.LevelLogicId);
            AddIfNear(i, "Interactive", runtimeProps != null ? FormatDynamicMap(runtimeProps) : null);
        }
        foreach (var e in sceneData.Enemies)
            AddIfNear(e, "Enemy", null);
        foreach (var n in sceneData.Npcs)
            AddIfNear(n, "Npc", null);

        return list.OrderBy(x => x.DistSq).Take(40).Select(x => x.Item).ToList();
    }

    private static List<object> BuildNpcPlacementSnapshots(SceneInterestManager interest, SceneData? sceneData)
    {
        if (sceneData == null) return [];
        var observer = interest.Position;
        return sceneData.Npcs.Select(npc =>
        {
            var (position, withinEnterRange) = interest.Visibility.GetNpcStreamingLocation(npc, observer);
            return (object)new
            {
                id = npc.LevelLogicId,
                template = npc.EntityDataIdKey,
                position = new { x = position.X, y = position.Y, z = position.Z },
                withinEnterRange,
                eligible = interest.Visibility.IsEligibleForStreaming(npc),
                streamed = interest.IsEntityVisible(npc.LevelLogicId),
                reason = interest.GetEntityVisibilityReason(npc)
            };
        }).ToList();
    }

    private static Dictionary<string, object> FormatDynamicMap(IReadOnlyDictionary<string, DynamicParameter> map)
    {
        var result = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var (k, p) in map)
        {
            if (p.ValueBoolList.Count > 0) result[k] = p.ValueBoolList.Count == 1 ? p.ValueBoolList[0] : p.ValueBoolList;
            else if (p.ValueIntList.Count > 0) result[k] = p.ValueIntList.Count == 1 ? p.ValueIntList[0] : p.ValueIntList;
            else if (p.ValueFloatList.Count > 0) result[k] = p.ValueFloatList.Count == 1 ? p.ValueFloatList[0] : p.ValueFloatList;
            else if (p.ValueStringList.Count > 0) result[k] = p.ValueStringList.Count == 1 ? p.ValueStringList[0] : p.ValueStringList;
            else result[k] = $"type:{p.ValueType}";
        }
        return result;
    }
}
