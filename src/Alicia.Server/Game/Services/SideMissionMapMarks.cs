using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class SideMissionMapMarks
{
    private const string Prefix = "alicia_side_";
    private const string Template = "mark_mis_branch";

    private static readonly Dictionary<string, (string Scene, ulong Npc)> Offers = new(StringComparer.Ordinal)
    {
        [PreventionSideMission.Mission] = (PreventionSideMission.Map, 20001),
        [FieldCultivationMission.Mission] = (FieldCultivationMission.Map, 10000),
        [TerrellMission.Mission] = (TerrellMission.Map, 10000),
        [ReadingSideMission.Mission] = (ReadingSideMission.Map, ReadingSideMission.Tassia),
        [ScottSideMission.Mission] = (ScottSideMission.Map, ScottSideMission.Scott),
        [RemainingSideMissions.Duty] = (RemainingSideMissions.Hub, 60019),
        [RemainingSideMissions.Warehouse] = (RemainingSideMissions.Hub, 30414)
    };

    internal static bool Owns(string id) => id.StartsWith(Prefix, StringComparison.Ordinal);

    internal static Dictionary<string, SceneMapMark> Build(MissionManager missions, MissionConfigLoader catalog,
        LevelDataLoader levels)
    {
        var marks = new Dictionary<string, SceneMapMark>(StringComparer.Ordinal);
        foreach (string id in missions.GetAvailableSideMissionIds(catalog))
            if (Offers.TryGetValue(id, out var entry) &&
                levels.GetScene(entry.Scene)?.NpcsById.GetValueOrDefault(entry.Npc) is { } npc)
                Add(entry.Scene, ToVector(npc.Position));

        var chasm = levels.GetScene(RemainingSideMissions.Chasm);
        foreach (var trigger in SideMissionScriptAcceptance.GetAvailableMapEntries(chasm, missions, catalog))
            Add(chasm!.SceneId, ToVector(trigger.Position));

        if (missions.GetScriptMissionState("mission_mai_e2m2") == 3 &&
            !missions.HasMission(RemainingSideMissions.Trust) && catalog.Get(RemainingSideMissions.Trust)?.Route != null &&
            levels.GetScene(RemainingSideMissions.Park)?.NpcsById.GetValueOrDefault(100160UL) is
                { EntityDataIdKey: "npc_2040_e2m2_borrell_g01_i001" } borrell)
            Add(RemainingSideMissions.Park, ToVector(borrell.Position));

        foreach (var progress in missions.ActiveQuests.Values)
        {
            if (progress.QuestState != 2 ||
                missions.ResolveQuestOwner(progress.QuestId, catalog) is not { MissionType: 1 } owner ||
                !owner.MissionId.StartsWith("mission_sid_", StringComparison.Ordinal) ||
                missions.GetScriptMissionState(owner.MissionId) != 2 || missions.TrackMissionId == owner.MissionId)
                continue;

            var quest = owner.Quests.First(q => q.QuestId == progress.QuestId);
            if (quest.Hidden) continue;

            bool located = false;
            foreach (var objective in quest.Objectives)
            {
                if (objective.Condition is not { } condition ||
                    progress.Objectives.GetValueOrDefault(condition.ConditionId)?.IsComplete == true)
                    continue;

                foreach (var tracking in objective.Tracking)
                {
                    var scene = levels.GetScene(tracking.SceneId);
                    if (scene != null && ResolvePosition(scene, tracking) is { } position)
                        located |= Add(scene.SceneId, position);
                }
            }

            if (!located && quest.EnterMissionAreaId is { } area &&
                levels.GetScene(quest.MissionAreaLevelId ?? quest.LevelId ?? owner.SceneId ?? "") is { } areaScene &&
                areaScene.FindInteractiveByMissionArea(area) is { } target)
                Add(areaScene.SceneId, ToVector(target.Position));
        }
        return marks;

        bool Add(string scene, Vector position)
        {
            if (!scene.StartsWith("map01_lv", StringComparison.Ordinal) ||
                !float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z))
                return false;
            string id = FormattableString.Invariant($"{Prefix}{scene}_{position.X:R}_{position.Y:R}_{position.Z:R}");
            marks.TryAdd(id, new SceneMapMark
            {
                MarkInstId = id, MarkInfoId = Template, MarkState = 1, SceneName = scene, Position = position
            });
            return true;
        }
    }

    private static Vector? ResolvePosition(SceneData scene, QuestTrackingDefinition tracking)
    {
        LvEntityBase? entity = tracking.Type switch
        {
            "EntityTrackingInfo" => (LvEntityBase?)scene.InteractivesById.GetValueOrDefault(tracking.EntityId) ??
                (LvEntityBase?)scene.NpcsById.GetValueOrDefault(tracking.EntityId) ??
                scene.EnemiesById.GetValueOrDefault(tracking.EntityId),
            "NPCTrackingInfo" when !string.IsNullOrEmpty(tracking.NpcId) =>
                ResolveUniqueNpc(scene, tracking.NpcId),
            _ => null
        };
        return entity != null ? ToVector(entity.Position) :
            tracking.Type == "PositionTrackingInfo" ? tracking.Position : null;
    }

    private static LvNpc? ResolveUniqueNpc(SceneData scene, string npcId)
    {
        var placements = scene.Npcs.Where(n => n.EntityDataIdKey == npcId).Take(2).ToArray();
        return placements.Length == 1 ? placements[0] : null;
    }

    private static Vector ToVector(LvVector3 p) => new(p.X, p.Y, p.Z);

    internal static ScSceneMapMarkModify Difference(IReadOnlyDictionary<string, SceneMapMark> previous,
        IReadOnlyDictionary<string, SceneMapMark> next) => new()
    {
        ChangedList = [.. next.Values.Where(mark => !previous.ContainsKey(mark.MarkInstId))],
        DeletedInstIdList = [.. previous.Keys.Where(id => !next.ContainsKey(id))]
    };

    internal static async Task SyncAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        if (interest.PublishedSideMissionMapMarks is not { } previous) return;

        var next = Build(interest.Missions, ctx.Tables.Missions, ctx.LevelData);
        var changes = Difference(previous, next);
        if (changes.ChangedList.Count == 0 && changes.DeletedInstIdList.Count == 0) return;

        await ctx.NotifyAsync(CmdId.ScSceneMapMarkModify, changes);
        interest.PublishedSideMissionMapMarks = next;
    }
}
