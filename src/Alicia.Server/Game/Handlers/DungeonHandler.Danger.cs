using System.Text;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class DungeonHandler
{
    private const string DangerDungeon = "dung01_challenge01";
    private const int DangerController = 100000;
    private const string DangerGraphHash = "D51EC9297E16C29EEF350980B818335DE5A768AA48BD38EBA291A13BF23210C2";
    private static readonly ulong[] DangerBossSlots = [100000, 100001, 100002];

    private static DungeonRunState? GetDangerRun(SceneInterestManager player) =>
        player.CurrentScene == CrisisScene &&
        player.Dungeons.ActiveRun is { DungeonId: DangerDungeon, SceneName: CrisisScene } run ? run : null;

    private static bool DangerReady(SceneInterestManager player) =>
        !player.PendingTeleportOnSceneLoad && !player.AwaitingInitialSceneLoad &&
        player.DungeonVariant?.SelectedScript == DangerController;

    internal static bool IsDangerMonster(SceneInterestManager player, ulong id) =>
        GetDangerRun(player)?.Danger?.Alive.ContainsKey(id) == true;

    internal static bool IsServerDangerController(SceneInterestManager player, string scene, int script) =>
        scene == CrisisScene && script == DangerController && GetDangerRun(player) != null;

    internal static bool IsDangerTimerDue(SceneInterestManager player, long now) =>
        GetDangerRun(player) is { Failed: false, Danger: { } progress } run && DangerReady(player) &&
        (progress.Started && progress.Alive.Count == 0 && !run.Completed ||
         now >= progress.DueAt && (!progress.Started ||
             progress.Alive.Count == 0 && !player.Visibility.IsEntityRevealed(CrisisExit)));

    internal static bool NormalizeDangerProperties(SceneInterestManager player, string scene, int script,
        Dictionary<string, DynamicParameter> properties)
    {
        if (!IsServerDangerController(player, scene, script) ||
            GetDangerRun(player) is not { } run || !properties.ContainsKey("isLevelComplete"))
            return false;
        properties["isLevelComplete"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [run.Completed] };
        return true;
    }

    internal async Task UpdateDangerAsync(SessionContext ctx, bool allowStart = false, bool restore = false)
    {
        var player = ctx.Interest;
        if (GetDangerRun(player) is not { Failed: false } run || !DangerReady(player)) return;
        long now = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        bool due = IsDangerTimerDue(player, now);
        if (!due && !restore && !(allowStart && !run.Completed && run.Danger == null)) return;

        var scene = ctx.LevelData.GetScene(CrisisScene);
        if (scene == null || !scene.InteractivesById.TryGetValue(CrisisTrigger, out var trigger) ||
            trigger is not { BelongLevelScriptId: 1, EntityDataIdKey: "int_trigger_volume" } ||
            !HasDangerSource(scene)) return;

        if (run.Danger is not { } progress)
        {
            if (allowStart && !run.Completed && SceneTriggerGeometry.Contains(trigger, player.Position) &&
                TrySaveDanger(player, run, new(false, now + 2_000, [])))
                ctx.Log("INFO", "Dungeon", "Danger Zone arena entered. The first enemies arrive in two seconds.");
            return;
        }

        if (!progress.Started && due)
        {
            var alive = new Dictionary<ulong, ulong>();
            AddDangerMonsters(player, scene, alive, DangerBossSlots);
            if (TrySaveDanger(player, run, new(true, 0, alive)))
                await PublishRiftMonstersAsync(ctx, scene, alive, serverOwned: true);
            return;
        }
        if (restore && progress.Alive.Count > 0)
        {
            // Early builds allocated dynamic IDs even for authored ShowEntity placements.
            // Restore only the surviving placements and keep all actual temporary IDs.
            if (progress.Alive.Any(entry => IsDangerAuthoredSpawn(entry.Value) && entry.Key != entry.Value))
            {
                var restored = progress.Alive.ToDictionary(
                    entry => IsDangerAuthoredSpawn(entry.Value) ? entry.Value : entry.Key, entry => entry.Value);
                var updated = progress with { Alive = restored };
                if (!TrySaveDanger(player, run, updated)) return;
                progress = updated;
            }
            await PublishRiftMonstersAsync(ctx, scene, progress.Alive, serverOwned: true);
        }
        if (progress.Started && progress.Alive.Count == 0)
            await FinishDangerAsync(ctx, scene, run, progress, now);
    }

    internal async Task HandleDangerKillAsync(SessionContext ctx, ulong id)
    {
        var player = ctx.Interest;
        if (GetDangerRun(player) is not { Failed: false, Completed: false, Danger: { Started: true } progress } run ||
            !DangerReady(player) || !player.IsEntityVisible(id) || !progress.Alive.TryGetValue(id, out ulong slot) ||
            ctx.LevelData.GetScene(CrisisScene) is not { } scene || !HasDangerSource(scene))
            return;

        var alive = new Dictionary<ulong, ulong>(progress.Alive);
        alive.Remove(id);
        if (DangerBossSlots.Contains(slot))
        {
            var remainingBosses = alive.Values.Where(DangerBossSlots.Contains).ToArray();
            // The first death summons the two pairs belonging to the survivors.
            // The second summons the surviving pair again and its elite.
            foreach (ulong boss in remainingBosses)
            {
                ulong first = 100007 - 2 * (boss - 100000);
                AddDangerMonsters(player, scene, alive, [first, first + 1]);
            }
            if (remainingBosses is [var survivor])
                AddDangerMonsters(player, scene, alive, [100009 + survivor - 100000]);
        }
        long now = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        var next = new DangerRiftProgress(true, alive.Count == 0 ? now + 2_000 : 0, alive);
        if (!TrySaveDanger(player, run, next)) return;

        player.Visibility.TryRemoveEncounterMonster(id);
        await NotifyRiftMonsterRemovalAsync(ctx, id, reason: 1);
        await PublishRiftMonstersAsync(ctx, scene, alive, serverOwned: true);
        if (alive.Count == 0)
            await FinishDangerAsync(ctx, scene, run, next, now);
    }

    private async Task FinishDangerAsync(SessionContext ctx, SceneData scene, DungeonRunState run,
        DangerRiftProgress progress, long now)
    {
        if (!run.Completed) await CompleteDungeonAsync(ctx, run);
        if (!run.Completed) return;
        var player = ctx.Interest;
        var effects = new ScriptExecutionOutput();
        if (player.LevelScripts.SetBoolProperty(CrisisScene, DangerController, "isLevelComplete", true, scene) is { } finished)
            effects.UpdatedScriptProperties[DangerController] = new() { ["isLevelComplete"] = finished };
        if (now >= progress.DueAt && !player.Visibility.IsEntityRevealed(CrisisExit))
            effects.ShowEntity(CrisisExit, new(DangerController, "OnAnyEntityDie", 47));
        if (effects.ShowEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
            await _events.ApplyScriptEffectsAsync(ctx, CrisisScene, [], effects);
    }

    private static bool HasDangerSource(SceneData scene) =>
        scene.ScriptsById.GetValueOrDefault(DangerController)?.EmbeddedActionMap is { Length: > 0 } graph &&
        DiagnosticJson.Hash(Encoding.UTF8.GetBytes(graph)) == DangerGraphHash &&
        scene.InteractivesById.GetValueOrDefault(CrisisExit) is
            { BelongLevelScriptId: 1, DefaultHide: true, EntityDataIdKey: "int_dungeon_exit_hard" } &&
        Enumerable.Range(100000, 12).All(id => scene.EnemiesById.GetValueOrDefault((ulong)id) is
            { BelongLevelScriptId: DangerController, DefaultHide: true, EntityType: 16 });

    private static void AddDangerMonsters(SceneInterestManager player, SceneData scene,
        Dictionary<ulong, ulong> alive, IEnumerable<ulong> slots)
    {
        foreach (ulong slot in slots)
            alive.Add(IsDangerAuthoredSpawn(slot) ? slot : player.Visibility.ReserveEncounterMonsterId(scene), slot);
    }

    private static bool IsDangerAuthoredSpawn(ulong slot) => slot is >= 100000 and <= 100002 or >= 100009 and <= 100011;

    private static bool TrySaveDanger(SceneInterestManager player, DungeonRunState run, DangerRiftProgress next)
    {
        var previous = run.Danger;
        run.Danger = next;
        if (PlayerSaveManager.TrySaveDungeons(player.Uid, player.Dungeons)) return true;
        run.Danger = previous;
        return false;
    }
}
