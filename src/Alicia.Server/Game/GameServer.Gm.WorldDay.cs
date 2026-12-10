using Alicia.Core.Network;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task<string> GmAdvanceWorldDayAsync(SessionContext ctx, Guid requestId)
    {
        var player = ctx.Interest;
        if (player.LastWorldDayRequest == requestId) return "Этот запрос уже выполнен.";
        if (player.PendingTeleportOnSceneLoad || player.AwaitingInitialSceneLoad || player.Dungeons.ActiveRun != null ||
            _levelData.GetScene(player.CurrentScene) is not { } scene || !IsOverworld(scene.SceneId))
            return "Обновление дня доступно после загрузки открытой карты и выхода из Разлома.";
        if (BlocBoardService.Unpaid(player.Missions, _tables).Count != 0)
            return "Сначала забери заработанные награды доски заданий. День и состояние мира сохранены без изменений.";

        var world = player.ExportWorldSave();
        world.ManualWorldDays = checked(world.ManualWorldDays + 1);
        world.LastWorldDayRequest = requestId;
        var restored = RestoreDailyWorldEntities(world);
        var previousMissions = player.Missions.ExportSave();
        var previousRuntime = new DiagnosticCheckpoint();
        player.Missions.CaptureDiagnosticRuntime(previousRuntime);
        bool boardUpdated = BlocBoardService.PrepareNewDay(ctx, world.ManualWorldDays, DiagnosticExecution.UtcNow.ToUnixTimeSeconds());
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { World = world, Missions = boardUpdated ? player.Missions.ExportSave() : null }))
        {
            if (boardUpdated)
            {
                player.Missions.LoadFromSave(previousMissions, _tables.Missions);
                player.Missions.RestoreDiagnosticRuntime(previousRuntime);
            }
            return "Не удалось сохранить новый день. Изменения не применены.";
        }

        player.ManualWorldDays = world.ManualWorldDays;
        player.LastWorldDayRequest = requestId;
        player.Visibility.RefreshWorldDayDeaths(world);
        var (enter, leave) = player.UpdatePosition(scene, player.Position, player.Rotation);
        if (leave != null) await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        if (enter != null) await SendEntityEnterAsync(ctx.Stream, player, enter, ctx.NextSeqId(), ctx.Ct);
        if (boardUpdated && player.Missions.BlocBoard is { } board)
        {
            await ctx.NotifyAsync(CmdId.ScSyncAllMission, player.Missions.BuildSyncMissionPacket(_tables.Missions));
            await ctx.NotifyAsync(CmdId.ScSyncBlocMissionInfo, BlocBoardService.Project(board, _tables));
        }
        await ExchangeHandler.SyncRestockedFactionShopsAsync(ctx);
        string boardStatus = boardUpdated ? "Доска заданий обновлена." : "Доска заданий ещё недоступна.";
        return $"Новый день сохранён. Восстановлено противников — {restored.Enemies}, точек сбора — {restored.Resources}. {boardStatus}";
    }

    internal (int Enemies, int Resources) RestoreDailyWorldEntities(WorldSaveState world)
    {
        var protectedTargets = new HashSet<(string? Scene, ulong Id)>();
        foreach (var mission in _tables.Missions.All.Where(m => !BlocBoardService.Owns(m.MissionId, _tables)))
        foreach (var quest in mission.Quests)
        {
            string? scene = quest.LevelId ?? mission.SceneId;
            foreach (ulong id in quest.RequiredEnemyIds) protectedTargets.Add((scene, id));
            foreach (var objective in quest.Objectives)
                AddTargets(objective.Condition, scene);
        }
        int enemies = 0, resources = 0;
        world.DeadEntities.RemoveAll(id => Restores(world.SceneName, id));
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in world.InactiveSceneEntityStates)
                state.Dead.RemoveWhere(id => Restores(scene, id));
        return (enemies, resources);

        void AddTargets(ConditionDefinition? condition, string? scene)
        {
            if (condition == null) return;
            scene = condition.SceneId ?? scene;
            if (condition.TargetId is > 0 and var id) protectedTargets.Add((scene, (ulong)id));
            foreach (int target in condition.TargetIds.Where(id => id > 0)) protectedTargets.Add((scene, (ulong)target));
            foreach (var child in condition.SubConditions) AddTargets(child, scene);
        }

        bool Restores(string sceneName, ulong id)
        {
            if (!IsOverworld(sceneName) || _levelData.GetScene(sceneName) is not { } scene ||
                protectedTargets.Contains((sceneName, id)) || protectedTargets.Contains((null, id)) ||
                world.HiddenEntitiesByScene?.GetValueOrDefault(sceneName)?.Contains(id) == true ||
                world.SceneCollectibles?.Pickups.GetValueOrDefault(sceneName)?.Contains(id) == true)
                return false;
            if (scene.EnemiesById.GetValueOrDefault(id) is { Respawnable: true, DefaultHide: false, BelongLevelScriptId: 0 })
            {
                enemies++;
                return true;
            }
            if (scene.InteractivesById.GetValueOrDefault(id) is not { DefaultHide: false, BelongLevelScriptId: 0 } actor ||
                FieldCultivationMission.IsPlotPlant(sceneName, actor) ||
                world.InteractivePropertiesByScene.GetValueOrDefault(sceneName)?.GetValueOrDefault(id)?.ContainsKey("is_collected") == true)
                return false;
            string? doodad = actor.Properties.FirstOrDefault(p => p.Key == "doodad_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
            if (doodad == null || !_tables.Doodads.ContainsKey(doodad) || !IsRenewableResource(doodad)) return false;
            resources++;
            return true;
        }
    }

    private static bool IsOverworld(string scene) => scene.StartsWith("map01_lv", StringComparison.Ordinal);

    private static bool IsRenewableResource(string doodad) =>
        doodad.EndsWith("_cluster_1", StringComparison.Ordinal) || doodad is "picks_bbflower_1" ||
        doodad.StartsWith("picks_moss_", StringComparison.Ordinal) || doodad.StartsWith("picks_orgplant_", StringComparison.Ordinal) ||
        doodad.StartsWith("picks_mushroom_", StringComparison.Ordinal);
}
