using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles Rift (dungeon) entry, leave, restart, defeat/success reconciliation,
/// reward claims, and unlimited sanity/stamina synchronization.
/// </summary>
public sealed partial class DungeonHandler(IServerTransport transport, ISessionEventDispatcher events)
{
    private readonly IServerTransport _transport = transport;
    private readonly ISessionEventDispatcher _events = events;

    // ── Stamina & Full Dungeon Status ────────────────────────────────────────

    // User-selected unlimited Sanity for development. This is a fixed policy,
    // not a saved currency: do not consume syrup or write artificial wallet items.
    // Dungeon entry/completion and rewards have their own protocol lifecycle.
    public ScSyncFullDungeonStatus BuildDungeonStatus(SceneInterestManager? interest = null) => new()
    {
        CurStamina = _transport.Tables.DungeonConst.InitStaminaLimit,
        MaxStamina = _transport.Tables.DungeonConst.InitStaminaLimit,
        NextRecoverTime = 0,
        PassedDungeonIds = interest?.Dungeons.PassedDungeonIds.Order(StringComparer.Ordinal).ToList() ?? []
    };

    public static Task SyncUnlimitedStaminaAsync(SessionContext ctx, CsHead head) =>
        ctx.SendAsync(CmdId.ScSyncStamina, head.UpSeqId, new ScSyncStamina
        {
            CurStamina = ctx.Tables.DungeonConst.InitStaminaLimit,
            MaxStamina = ctx.Tables.DungeonConst.InitStaminaLimit,
            NextRecoverTime = 0,
            Delta = 0
        });

    // ── Rift Entry, Leave & Restart ──────────────────────────────────────────

    public async Task HandleEnterDungeonAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var levelData = _transport.LevelData;
        var request = Serializer.Deserialize<CsEnterDungeon>(new MemoryStream(body));
        if (!tables.Dungeons.TryGetValue(request.DungeonId, out var definition) ||
            definition.DungeonId != request.DungeonId || tables.GetSceneId(definition.SceneId) == 0 ||
            !tables.SceneDefinitions.TryGetValue(definition.SceneId, out var scene) ||
            levelData.GetScene(definition.SceneId) == null || !DungeonUnlocked(definition, interest))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "unknown, locked or unavailable rift");
            return;
        }
        var combatScene = levelData.GetScene(definition.SceneId)!;
        if ((definition.EnemyIds.Count > 0 || combatScene.Enemies.Count > 0) &&
            DungeonCombatVariant.Resolve(definition, combatScene, tables) == null)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift combat variant has no unique source match");
            return; // Unknown configuration must not start every competing combat script.
        }
        if (interest.Dungeons.ActiveRun is { } active)
        {
            if (active.DungeonId == request.DungeonId && interest.PendingTeleportOnSceneLoad &&
                interest.CurrentScene == active.SceneName &&
                (request.CharTeam.Count == 0 || request.CharTeam.SequenceEqual(active.CharTeam)))
            {
                await ReplyEnterDungeonAsync(ctx, head, active); // Retry cannot reset the run or its return location.
                return;
            }
            if (active.SceneName == interest.CurrentScene || interest.PendingTeleportOnSceneLoad ||
                tables.Dungeons.Values.Any(d => d.SceneId == interest.CurrentScene))
            {
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift run already active; leave or restart it");
                return;
            }
            // Overworld after rollback/external travel: validate the new request
            // below before replacing stale context. Never revive/credit the old run.
        }
        if (interest.PendingTeleportOnSceneLoad || tables.Dungeons.Values.Any(d => d.SceneId == interest.CurrentScene))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "cannot enter a rift during transport or from an untracked instance");
            return;
        }
        var requestedTeam = request.CharTeam.Count == 0 && interest.CurrTeamIndex >= 0 && interest.CurrTeamIndex < interest.Teams.Count
            ? interest.Teams[interest.CurrTeamIndex].CharTeam : request.CharTeam;
        int index = interest.Teams.FindIndex(t => t.CharTeam.SequenceEqual(requestedTeam));
        if (index < 0 || requestedTeam.Count is < 1 or > 4 || requestedTeam.Distinct().Count() != requestedTeam.Count ||
            requestedTeam.Any(id => interest.GetCharTemplateByObjId(id) == null))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift requires an owned configured squad");
            return;
        }
        var run = new DungeonRunState
        {
            DungeonId = request.DungeonId,
            SceneName = definition.SceneId,
            ReturnScene = interest.CurrentScene,
            ReturnPosition = new(interest.Position.X, interest.Position.Y, interest.Position.Z),
            ReturnRotation = new(interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
            CharTeam = [.. requestedTeam],
            TeamIndex = index
        };
        if (_transport is GameServer game)
            game.QueueAutomaticCheckpoint(ctx.Stream, interest, $"Before entering {run.DungeonId}");
        interest.Dungeons.ActiveRun = run;
        interest.CurrTeamIndex = index;
        interest.TeamChars.Clear();
        interest.TeamChars.AddRange(requestedTeam.Select(id => interest.GetCharTemplateByObjId(id)!));
        interest.LeaderObjId = interest.Teams[index].LeaderId;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await ReplyEnterDungeonAsync(ctx, head, run);
        await TravelToDungeonAsync(ctx, scene);
    }

    private static Task ReplyEnterDungeonAsync(SessionContext ctx, CsHead head, DungeonRunState run) =>
        ctx.SendAsync(CmdId.ScEnterDungeon, head.UpSeqId, new ScEnterDungeon
        {
            DungeonId = run.DungeonId,
            SceneId = run.SceneName,
            CharTeam = [.. run.CharTeam],
            TeamIdx = (ulong)run.TeamIndex
        });

    private bool DungeonUnlocked(DungeonDefinition definition, SceneInterestManager interest) =>
        definition.UnlockConditions.All(condition => condition.UnlockType switch
        {
            "" => string.IsNullOrEmpty(condition.UnlockArg),
            "PassDungeon" => interest.Dungeons.PassedDungeonIds.Contains(condition.UnlockArg),
            "CompleteMission" => interest.Missions.GetScriptMissionState(condition.UnlockArg) == 3,
            "CompleteQuest" => interest.Missions.GetScriptQuestState(condition.UnlockArg, _transport.Tables.Missions) == 3,
            _ => false
        });

    private async Task TravelToDungeonAsync(SessionContext ctx, SceneDefinition scene)
    {
        // Instance state is fresh per explicit run/restart; ordinary map state is untouched.
        ctx.Interest.ResetDungeonInstance(scene.Id, _transport.LevelData.GetScene(scene.Id));
        await _events.TransitionToSceneForStoryWithSpawnAsync(ctx, scene.Id, null,
            new SceneSpawn(new(scene.PlayerInitPos!.X, scene.PlayerInitPos.Y, scene.PlayerInitPos.Z),
                new(scene.PlayerInitRot!.X, scene.PlayerInitRot.Y, scene.PlayerInitRot.Z), null));
    }

    public async Task HandleLeaveDungeonAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var request = Serializer.Deserialize<CsLeaveDungeon>(new MemoryStream(body));
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            _transport.Tables.GetSceneId(run.ReturnScene) == 0 || _transport.LevelData.GetScene(run.ReturnScene) == null)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "no matching rift run or return scene");
            return;
        }
        await ctx.SendAsync(CmdId.ScLeaveDungeon, head.UpSeqId, new ScLeaveDungeon { DungeonId = run.DungeonId });
        if (_transport is GameServer game)
            game.QueueAutomaticCheckpoint(ctx.Stream, interest, $"Before leaving {run.DungeonId}");
        ReviveFailedDungeonTeam(interest, run);
        interest.Dungeons.ActiveRun = null;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await _events.TransitionToSceneForStoryWithSpawnAsync(ctx, run.ReturnScene, null,
            new SceneSpawn(run.ReturnPosition, run.ReturnRotation, null));
    }

    public async Task HandleRestartDungeonAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var request = Serializer.Deserialize<CsRestartDungeon>(new MemoryStream(body));
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            interest.PendingTeleportOnSceneLoad || !_transport.Tables.SceneDefinitions.TryGetValue(run.SceneName, out var scene))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "no loaded matching rift to restart");
            return;
        }
        await ctx.SendAsync(CmdId.ScRestartDungeon, head.UpSeqId, new ScRestartDungeon { DungeonId = run.DungeonId });
        ReviveFailedDungeonTeam(interest, run);
        run.Failed = false;
        run.Completed = false;
        run.RewardClaimed = false;
        run.RewardClaimKey = null;
        run.RewardLeaveTs = 0;
        run.Crisis = null;
        run.Danger = null;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await TravelToDungeonAsync(ctx, scene);
    }

    // ── Defeat, Completion & Rewards ─────────────────────────────────────────

    public async Task ReconcileDungeonDefeatAsync(SessionContext ctx, bool notifyExisting)
    {
        var interest = ctx.Interest;
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.SceneName != interest.CurrentScene || interest.PendingTeleportOnSceneLoad) return;
        bool changed = !run.Failed && !run.Completed && run.CharTeam.Count > 0 && run.CharTeam.All(id =>
            interest.CharStates.TryGetValue(id, out var character) && character.IsDead);
        if (changed)
        {
            run.Failed = true;
            interest.ConfigureDungeonVariant(_transport.LevelData.GetScene(interest.CurrentScene), _transport.Tables);
            PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            if (run.Crisis != null || run.Danger != null)
                foreach (ulong id in interest.Visibility.RemoveEncounterMonsters())
                    await NotifyRiftMonsterRemovalAsync(ctx, id, reason: 0);
        }
        if (!run.Failed || (!changed && !notifyExisting)) return;
        // Original Lua FailDungeon enables LeaveDungeon on status309. Its timer
        // does not leave automatically. Zero avoids inventing a server timeout.
        await ctx.NotifyAsync(CmdId.ScSyncDungeonChallengeStatus, new ScSyncDungeonChallengeStatus
        {
            DungeonId = run.DungeonId,
            IsPass = false,
            LeaveTs = 0
        });
        ctx.Log("INFO", "Dungeon", $"Rift '{run.DungeonId}' defeated; exit available, no pass or reward.");
    }

    private void ReviveFailedDungeonTeam(SceneInterestManager interest, DungeonRunState run)
    {
        if (!run.Failed) return;
        // Reuse the existing ordinary revival ratio; this is a bounded recovery
        // policy, not a recovered original Rift reward/respawn specification.
        foreach (ulong id in run.CharTeam)
        {
            if (!interest.CharStates.TryGetValue(id, out var state) || !state.IsDead) continue;
            interest.CharStates[id] = (interest.GetCharMaxHp(id, _transport.Tables) * 0.5, state.Sp, false);
            interest.SyncCharStateToProfile(id);
        }
    }

    public async Task ReconcileDungeonSuccessAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.Failed || run.Completed || run.SceneName != interest.CurrentScene || interest.PendingTeleportOnSceneLoad ||
            !tables.Dungeons.TryGetValue(run.DungeonId, out var definition)) return;
        var scene = _transport.LevelData.GetScene(run.SceneName);
        var variant = scene == null ? null : DungeonCombatVariant.Resolve(definition, scene, tables);
        if (variant == null) return;
        var graph = scene!.LevelScripts.FirstOrDefault(s => s.ScriptId == variant.SelectedScript)?.GetParsedGraph();
        // Temporary enemies are absent from the level's authored roster.
        if (graph is not { HasDataMap: true } || graph.Actions.Any(a => a.Type == "SpawnTempEnemy")) return;
        var targets = scene.Enemies.Where(e => e.BelongLevelScriptId == variant.SelectedScript).ToList();
        if (targets.Count == 0 || targets.Any(e => !interest.IsEntityDead(e.LevelLogicId))) return;
        // Reconstructed finite-combat completion: every authored enemy of the
        // unique selected variant must have a real persisted death.
        await CompleteDungeonAsync(ctx, run);
    }

    private async Task CompleteDungeonAsync(SessionContext ctx, DungeonRunState run)
    {
        var interest = ctx.Interest;
        run.Completed = true;
        bool added = interest.Dungeons.PassedDungeonIds.Add(run.DungeonId);
        if (!PlayerSaveManager.TrySaveDungeons(interest.Uid, interest.Dungeons))
        {
            run.Completed = false;
            if (added) interest.Dungeons.PassedDungeonIds.Remove(run.DungeonId);
            return;
        }
        await ctx.NotifyAsync(CmdId.ScSyncDungeonPassStatus, new ScSyncDungeonPassStatus { DungeonId = run.DungeonId, IsPass = true });
        await ctx.NotifyAsync(CmdId.ScSyncDungeonChallengeStatus, new ScSyncDungeonChallengeStatus { DungeonId = run.DungeonId, IsPass = true });
        if (added && interest.Missions.IsQuestProcessing("mission_gpl_e2m2_q#0") &&
            run.DungeonId is "dung01_challenge01" or "dung01_challenge02" or "dung01_challenge03")
            await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static bool IsAtPuzzleExit(DungeonDefinition definition, SceneData? scene, SceneInterestManager interest)
    {
        if (scene == null || scene.SceneId != definition.SceneId || scene.Enemies.Count != 0 || definition.EnemyIds.Count != 0)
            return false;
        ulong exitId = (definition.DungeonId, definition.SceneId) switch
        {
            ("dung01_puzzle01", "map01_dg005") => 513,
            ("dung01_puzzle02", "map01_dg004") => 105,
            ("dung01_puzzle03", "map01_dg006") => 511,
            _ => 0
        };
        if (exitId == 0 || !scene.InteractivesById.TryGetValue(exitId, out var exit) || exit.EntityDataIdKey != "int_dungeon_exit" ||
            !interest.IsEntityVisible(exitId) || interest.IsEntityDead(exitId)) return false;

        // In the original exit template, GainDungeonReward is an interaction
        // offered inside a radius-two TriggerObserver sphere around the actor.
        if (exit.ComponentProperties.ContainsKey("TriggerObserver"))
            return SceneTriggerGeometry.Contains(exit, interest.Position);
        float radius = 2 * Math.Max(Math.Abs(exit.Scale.X), Math.Max(Math.Abs(exit.Scale.Y), Math.Abs(exit.Scale.Z)));
        double x = (double)interest.Position.X - exit.Position.X;
        double y = (double)interest.Position.Y - exit.Position.Y;
        double z = (double)interest.Position.Z - exit.Position.Z;
        return float.IsFinite(radius) && radius > 0 && x * x + y * y + z * z <= (double)radius * radius;
    }

    public async Task HandleDungeonRewardAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var request = Serializer.Deserialize<CsDungeonReward>(new MemoryStream(body));
        if (request.DungeonId.StartsWith(QuickRiftPrefix, StringComparison.Ordinal))
        {
            await HandleQuickRewardAsync(ctx, request.DungeonId, head.UpSeqId);
            return;
        }
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            run.Failed || interest.PendingTeleportOnSceneLoad || !tables.Dungeons.TryGetValue(run.DungeonId, out var definition) ||
            !tables.DungeonTypes.TryGetValue(definition.DungeonType, out var type) ||
            !tables.Rewards.TryGetValue(definition.RewardId, out var reward) || reward.ItemBundles.Count == 0 ||
            reward.ItemBundles.Any(b => b.Count <= 0 || !tables.Items.ContainsKey(b.Id)))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "no eligible rift reward");
            return;
        }
        await ReconcileDungeonSuccessAsync(ctx);
        if (!run.Completed && IsAtPuzzleExit(definition, _transport.LevelData.GetScene(run.SceneName), interest))
            await CompleteDungeonAsync(ctx, run);
        if (!run.Completed)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift is not completed");
            return;
        }
        if (run.RewardClaimKey == null)
        {
            run.RewardClaimKey = type.OnceReward ? "once:" + run.DungeonId :
                "run:" + run.DungeonId + ":" + DiagnosticExecution.UtcNow.UtcTicks + ":" + DiagnosticExecution.NextRandom(0, int.MaxValue);
            if (!PlayerSaveManager.TrySaveDungeons(interest.Uid, interest.Dungeons))
            {
                run.RewardClaimKey = null;
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift claim could not be persisted");
                return;
            }
        }
        bool alreadyGranted = interest.Inventory.DungeonRewardClaims.Contains(run.RewardClaimKey);
        // Retries keep the quantity recorded before the switch to base rewards.
        int multiplier = alreadyGranted ? interest.Inventory.DungeonRewardMultipliers.GetValueOrDefault(run.RewardClaimKey, 1) : 1;
        List<RewardBundle> bundles;
        try
        {
            bundles = AggregateRewards(reward.ItemBundles, multiplier);
            if (!alreadyGranted)
                foreach (var bundle in bundles)
                    _ = checked(interest.Inventory.GetTotalCount(bundle.Id) + bundle.Count);
        }
        catch (OverflowException)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift reward quantity overflow");
            return;
        }
        ScItemBagSyncModify? inventoryDelta = null;
        if (!alreadyGranted)
        {
            var before = interest.Inventory.ExportSave();
            var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
            var bag = new List<ScdItemGrid>();
            foreach (var bundle in bundles)
                interest.Inventory.GrantToBagOrDepot(bundle.Id, bundle.Count, tables, stackables, instances, bag);
            interest.Inventory.DungeonRewardClaims.Add(run.RewardClaimKey);
            interest.Inventory.DungeonRewardMultipliers[run.RewardClaimKey] = multiplier;
            // Items and claim receipt share the same atomic inventory file. If
            // saving fails, restore memory and send no reward-success packet.
            if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.Inventory.ExportSave()))
            {
                interest.Inventory.LoadFromSave(before, tables);
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "rift inventory could not be persisted");
                return;
            }
            if (bundles.Any(b => !RewardWallet.IsCurrency(b.Id)))
                inventoryDelta = interest.Inventory.BuildSyncModifyPacket(
                    stackables: stackables, addedInsts: instances, isNew: true, bagGrids: bag);
        }

        await ctx.NotifyAsync(CmdId.ScRewardToastBegin, new ScRewardToastBegin { RewardSourceType = 6 });
        if (inventoryDelta != null)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, inventoryDelta);
        // Wallet amounts are excluded from bag deltas. The native reward pack
        // needs their display entries here, or all entries on a receipted retry.
        await ctx.NotifyAsync(CmdId.ScRewardToastEnd, new ScRewardToastEnd
        {
            RewardVirtualList = bundles.Where(b => alreadyGranted || RewardWallet.IsCurrency(b.Id))
                .Select(b => new RewardItem { Id = b.Id, Count = b.Count }).ToList()
        });
        run.RewardClaimed = true;
        // Original Lua auto-leaves when this timestamp expires. Allow review of
        // rewards with an explicit bounded60s policy, not a recovered original duration.
        if (run.RewardLeaveTs <= DiagnosticExecution.UtcNow.ToUnixTimeSeconds())
            run.RewardLeaveTs = DiagnosticExecution.UtcNow.ToUnixTimeSeconds() + 60;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await ctx.SendAsync(CmdId.ScDungeonReward, head.UpSeqId,
            new ScDungeonReward { DungeonId = run.DungeonId, IsPass = true, LeaveTs = run.RewardLeaveTs });
    }
}
