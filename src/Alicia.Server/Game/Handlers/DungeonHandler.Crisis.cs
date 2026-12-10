using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class DungeonHandler
{
    private const string CrisisDungeon = "dung01_challenge02";
    private const string CrisisScene = "map01_dg009";
    private const int CrisisController = 110000;
    private const ulong CrisisTrigger = 60;
    private const ulong CrisisExit = 63;
    private const int CrisisLastWave = 6;
    private const string CrisisGraphHash = "8D712A0E535B47411D402903DFAA629BBB7523E6D35CCE6EB4ED4AC9B7991EAA";
    private static readonly ulong[] CrisisSlots = [110000, 110001, 110002, 110003, 110004, 110005];

    private static DungeonRunState? GetCrisisRun(SceneInterestManager player) =>
        player.CurrentScene == CrisisScene &&
        player.Dungeons.ActiveRun is { DungeonId: CrisisDungeon, SceneName: CrisisScene } run ? run : null;

    private static bool CrisisReady(SceneInterestManager player) =>
        !player.PendingTeleportOnSceneLoad && !player.AwaitingInitialSceneLoad &&
        player.DungeonVariant?.SelectedScript == CrisisController;

    internal static bool IsCrisisMonster(SceneInterestManager player, ulong id) =>
        GetCrisisRun(player)?.Crisis?.Alive.ContainsKey(id) == true;

    internal static bool NormalizeCrisisFinish(SceneInterestManager player, string scene, int script,
        Dictionary<string, DynamicParameter> properties)
    {
        if (scene != CrisisScene || script != CrisisController || GetCrisisRun(player) is not { } run ||
            !properties.ContainsKey("isLevelFinish"))
            return false;
        properties["isLevelFinish"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [run.Completed] };
        return true;
    }

    internal static bool IsCrisisTimerDue(SceneInterestManager player, long now)
    {
        if (GetCrisisRun(player) is not { Failed: false, Crisis: { } progress } run || !CrisisReady(player))
            return false;

        if (progress.Wave == CrisisLastWave)
            return progress.Alive.Count == 0 &&
                (!run.Completed || (now >= progress.DueAt && !player.Visibility.IsEntityRevealed(CrisisExit)));

        return now >= progress.DueAt || (progress.Wave > 0 && progress.Alive.Count <= progress.Wave);
    }

    internal async Task UpdateCrisisAsync(SessionContext ctx, bool allowStart = false, bool restore = false)
    {
        var player = ctx.Interest;
        if (GetCrisisRun(player) is not { Failed: false } run || !CrisisReady(player)) return;

        long now = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        bool due = IsCrisisTimerDue(player, now);
        if (!restore && !due && !(allowStart && !run.Completed && run.Crisis == null)) return;

        var scene = ctx.LevelData.GetScene(CrisisScene);
        if (scene == null || !scene.InteractivesById.TryGetValue(CrisisTrigger, out var trigger) ||
            trigger is not { BelongLevelScriptId: 1, EntityDataIdKey: "int_trigger_volume" })
            return;

        if (run.Crisis == null && (run.Completed || !allowStart || !SceneTriggerGeometry.Contains(trigger, player.Position)))
            return;
        if (!HasCrisisSource(scene)) return;

        if (run.Crisis is not { } progress)
        {
            if (TrySaveCrisis(player, run, new CrisisRiftProgress(0, now + 3_000, [])))
                ctx.Log("INFO", "Dungeon", "Crisis No. 1 arena trigger entered. Wave 1 starts in three seconds.");
            return;
        }

        if (restore)
            await PublishRiftMonstersAsync(ctx, scene, progress.Alive);

        // In-flight waves use the same arena slots but each actor has its own ID.
        if (due && progress.Wave < CrisisLastWave)
        {
            var alive = new Dictionary<ulong, ulong>(progress.Alive);
            foreach (ulong slot in CrisisSlots)
                alive.Add(player.Visibility.ReserveEncounterMonsterId(scene), slot);
            var next = new CrisisRiftProgress(progress.Wave + 1, now + 30_000, alive);
            if (TrySaveCrisis(player, run, next))
            {
                progress = next;
                ctx.Log("INFO", "Dungeon", $"Crisis No. 1 wave {progress.Wave}/{CrisisLastWave}: {progress.Alive.Count} living enemies.");
                await PublishRiftMonstersAsync(ctx, scene, progress.Alive);
            }
        }

        if (progress.Wave == CrisisLastWave && progress.Alive.Count == 0)
            await FinishCrisisAsync(ctx, scene, run, progress, now);
    }

    private static bool HasCrisisSource(SceneData scene) =>
        scene.ScriptsById.GetValueOrDefault(CrisisController)?.EmbeddedActionMap is { Length: > 0 } graph &&
        DiagnosticJson.Hash(Encoding.UTF8.GetBytes(graph)) == CrisisGraphHash &&
        scene.InteractivesById.GetValueOrDefault(CrisisExit) is
            { BelongLevelScriptId: 1, DefaultHide: true, EntityDataIdKey: "int_dungeon_exit_hard" } &&
        CrisisSlots.All(id => scene.EnemiesById.GetValueOrDefault(id) is
            { BelongLevelScriptId: CrisisController, DefaultHide: true, EntityType: 16 });

    private async Task PublishRiftMonstersAsync(SessionContext ctx, SceneData scene, IReadOnlyDictionary<ulong, ulong> alive,
        bool serverOwned = false)
    {
        var monsters = new List<SceneMonster>();
        foreach (var (id, slot) in alive)
        {
            if (!scene.EnemiesById.TryGetValue(slot, out var enemy)) continue;
            var monster = EntityDemandAndJournalTracker.ToSceneMonster(enemy);
            var common = monster.CommonInfo!;
            common.Id = id;
            if (serverOwned) common.BelongLevelScriptId = 0;
            if (ctx.Interest.Visibility.TrackEncounterMonster(id, common.Position!))
                monsters.Add(monster);
        }

        if (monsters.Count > 0)
            await _events.SendEntityEnterAsync(ctx, new ScObjectEnterView
            {
                SceneName = scene.SceneId,
                SceneId = ctx.Interest.CurrentSceneId,
                Detail = new() { MonsterList = monsters }
            }, ctx.NextSeqId());
    }

    internal async Task HandleCrisisKillAsync(SessionContext ctx, ulong id)
    {
        var player = ctx.Interest;
        if (GetCrisisRun(player) is not { Failed: false, Completed: false, Crisis: { } progress } run ||
            !CrisisReady(player) || !player.IsEntityVisible(id) || !progress.Alive.ContainsKey(id))
            return;

        var alive = new Dictionary<ulong, ulong>(progress.Alive);
        alive.Remove(id);
        long dueAt = progress.Wave == CrisisLastWave && alive.Count == 0
            ? DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() + 2_000 : progress.DueAt;
        if (!TrySaveCrisis(player, run, progress with { Alive = alive, DueAt = dueAt })) return;

        player.Visibility.TryRemoveEncounterMonster(id);
        await NotifyRiftMonsterRemovalAsync(ctx, id, reason: 1);
        await UpdateCrisisAsync(ctx);
    }

    private async Task FinishCrisisAsync(SessionContext ctx, SceneData scene, DungeonRunState run,
        CrisisRiftProgress progress, long now)
    {
        if (!run.Completed) await CompleteDungeonAsync(ctx, run);
        if (!run.Completed) return;

        var player = ctx.Interest;
        var effects = new ScriptExecutionOutput();
        if (player.LevelScripts.SetBoolProperty(CrisisScene, CrisisController, "isLevelFinish", true, scene) is { } finished)
            effects.UpdatedScriptProperties[CrisisController] = new() { ["isLevelFinish"] = finished };
        if (now >= progress.DueAt && !player.Visibility.IsEntityRevealed(CrisisExit))
            effects.ShowEntity(CrisisExit, new(CrisisController, "OnAnyEntityDie", 54));

        if (effects.ShowEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
            await _events.ApplyScriptEffectsAsync(ctx, CrisisScene, [], effects);
    }

    private static bool TrySaveCrisis(SceneInterestManager player, DungeonRunState run, CrisisRiftProgress next)
    {
        var previous = run.Crisis;
        run.Crisis = next;
        if (PlayerSaveManager.TrySaveDungeons(player.Uid, player.Dungeons)) return true;
        run.Crisis = previous;
        return false;
    }

    private static Task NotifyRiftMonsterRemovalAsync(SessionContext ctx, ulong id, int reason) =>
        ctx.NotifyAsync(CmdId.ScSceneDestroyEntity, new ScSceneDestroyEntity
        {
            SceneName = ctx.Interest.CurrentScene,
            Id = id,
            Reason = reason
        });
}
