using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record SceneSpawn(Vector Position, Vector Rotation, string[]? Team);

public static class SceneSpawnResolver
{
    public static SceneSpawn ResolveStoryEntry(string sceneName, string? missionId,
        TableAssetsLoader tables, LevelDataLoader levels)
    {
        var spawn = Resolve(sceneName, tables, levels);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var mission = missionId == null ? null : tables.Missions.Get(missionId);
        // The exit event may arrive before the target mission is accepted (e.g. a CheckMapEnter objective).
        while (mission != null && !string.Equals(mission.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
        {
            if (!visited.Add(mission.MissionId)) return spawn;
            string? next = tables.Missions.GetNextMissionId(mission.MissionId);
            mission = next == null ? null : tables.Missions.Get(next);
        }
        var firstQuest = mission?.Quests.Where(q => !q.Hidden && !q.Optional).OrderBy(q => q.OrderIndex).FirstOrDefault();
        if (string.IsNullOrEmpty(firstQuest?.EnterMissionAreaId) ||
            (!string.IsNullOrEmpty(firstQuest.MissionAreaLevelId) &&
             !string.Equals(firstQuest.MissionAreaLevelId, sceneName, StringComparison.OrdinalIgnoreCase))) return spawn;
        var entry = levels.GetScene(sceneName)?.FindInteractiveByMissionArea(firstQuest.EnterMissionAreaId);
        return entry == null ? spawn : spawn with { Position = new(entry.Position.X, entry.Position.Y, entry.Position.Z) };
    }

    public static SceneSpawn Resolve(string sceneName, TableAssetsLoader tables, LevelDataLoader levels)
    {
        if (!tables.SceneDefinitions.TryGetValue(sceneName, out var definition) ||
            definition.PlayerInitPos is not { } pos || definition.PlayerInitRot is not { } rot)
            throw new InvalidOperationException($"Scene '{sceneName}' has no exported player spawn configuration.");

        var position = new Vector(pos.X, pos.Y, pos.Z);
        var rotation = new Vector(rot.X, rot.Y, rot.Z);
        string[]? team = null;
        var scene = levels.GetScene(sceneName);
        if (scene != null)
        {
            foreach (var script in scene.LevelScripts.OrderBy(s => s.ScriptId))
            {
                if (script.DefaultDisabled || string.IsNullOrEmpty(script.EmbeddedActionMap)) continue;
                using var graph = JsonDocument.Parse(script.EmbeddedActionMap);
                if (!graph.RootElement.TryGetProperty("dataMap", out var map) ||
                    !map.TryGetProperty("headerList", out var headers) || !map.TryGetProperty("actionList", out var actions)) continue;
                var indexed = actions.EnumerateArray().Where(a => a.TryGetProperty("_ID", out _))
                    .GroupBy(a => a.GetProperty("_ID").GetInt32()).ToDictionary(g => g.Key, g => g.First());
                foreach (var header in headers.EnumerateArray())
                {
                    if (!IsType(header, "OnScriptStart") || header.TryGetProperty("_validate", out _) ||
                        !header.TryGetProperty("_nextID", out var next)) continue;
                    var queue = new Queue<int>();
                    var visited = new HashSet<int>();
                    queue.Enqueue(next.GetInt32());
                    while (queue.TryDequeue(out int id))
                    {
                        if (!visited.Add(id) || !indexed.TryGetValue(id, out var action)) continue;
                        if (IsType(action, "DebugSetTeamSquadMember") && action.TryGetProperty("_memberIds", out var memberIds) &&
                            memberIds.TryGetProperty("constValue", out var values) && values.ValueKind == JsonValueKind.Array)
                            team = values.EnumerateArray().Select(v => v.GetString()!).Where(tables.Characters.ContainsKey).ToArray();
                        if (IsType(action, "SetSquadMemberPosRot") && action.TryGetProperty("_slot", out var slot) &&
                            slot.TryGetProperty("constValue", out var slotValue) && slotValue.GetInt32() == 0)
                        {
                            position = ReadVector(action, "_position") ?? position;
                            rotation = ReadVector(action, "_rotation") ?? rotation;
                        }
                        // Evaluate startup branches using the exported public blackboard defaults.
                        if (IsType(action, "IfElseAction"))
                        {
                            var condition = action.GetProperty("_condition");
                            if (condition.TryGetProperty("idRef", out _)) continue;
                            bool value = condition.TryGetProperty("constValue", out var constant) && constant.ValueKind == JsonValueKind.True;
                            if (condition.TryGetProperty("path", out var path) && path.GetString() is { } key && key.StartsWith("self_bb.", StringComparison.Ordinal))
                                value = (script.Properties.FirstOrDefault(p => p.Key == key[8..])?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? 0) != 0;
                            if (action.TryGetProperty(value ? "_onTrueID" : "_onFalseID", out var branch)) queue.Enqueue(branch.GetInt32());
                        }
                        if (IsType(action, "SwitchInt")) continue;
                        if (action.TryGetProperty("_nextID", out var following)) queue.Enqueue(following.GetInt32());
                        if ((IsType(action, "Branch") || IsType(action, "Split")) && action.TryGetProperty("_idList", out var children))
                            foreach (var child in children.EnumerateArray()) queue.Enqueue(child.GetInt32());
                    }
                }
            }
        }
        return new SceneSpawn(position, rotation, team is { Length: > 0 } ? team : null);
    }

    private static Vector? ReadVector(JsonElement action, string key) =>
        action.TryGetProperty(key, out var parameter) && !parameter.TryGetProperty("idRef", out _) &&
        parameter.TryGetProperty("constValue", out var value) && value.ValueKind == JsonValueKind.Object
            ? new Vector(value.TryGetProperty("x", out var x) ? x.GetSingle() : 0,
                value.TryGetProperty("y", out var y) ? y.GetSingle() : 0,
                value.TryGetProperty("z", out var z) ? z.GetSingle() : 0) : null;

    private static bool IsType(JsonElement node, string name) =>
        node.TryGetProperty("$type", out var type) &&
        (type.GetString()?.Split(',')[0].EndsWith("." + name, StringComparison.Ordinal) ?? false);
}
