using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task ReconcileDungeonSuccessAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.Failed || run.Completed || run.SceneName != interest.CurrentScene || interest.PendingTeleportOnSceneLoad ||
            !_tables.Dungeons.TryGetValue(run.DungeonId, out var definition)) return;
        var scene = _levelData.GetScene(run.SceneName);
        var variant = scene == null ? null : DungeonCombatVariant.Resolve(definition, scene, _tables);
        if (variant == null) return; // Puzzle/dynamic/special completion contracts are not inferred.
        var targets = scene!.Enemies.Where(e => e.BelongLevelScriptId == variant.SelectedScript).ToList();
        if (targets.Count == 0 || targets.Any(e => !interest.IsEntityDead(e.LevelLogicId))) return;
        // Reconstructed finite-combat completion: every authored enemy of the
        // unique selected variant must have a real persisted death.
        run.Completed = true;
        interest.Dungeons.PassedDungeonIds.Add(run.DungeonId);
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await SendPacketAsync(stream, CmdId.ScSyncDungeonPassStatus, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSyncDungeonPassStatus { DungeonId = run.DungeonId, IsPass = true }, ct);
        await SendPacketAsync(stream, CmdId.ScSyncDungeonChallengeStatus, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSyncDungeonChallengeStatus { DungeonId = run.DungeonId, IsPass = true }, ct);
    }

    private async Task HandleDungeonRewardAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsDungeonReward>(new MemoryStream(body));
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            run.Failed || interest.PendingTeleportOnSceneLoad || !_tables.Dungeons.TryGetValue(run.DungeonId, out var definition) ||
            !_tables.DungeonTypes.TryGetValue(definition.DungeonType, out var type) ||
            !_tables.Rewards.TryGetValue(definition.RewardId, out var reward) || reward.ItemBundles.Count == 0 ||
            reward.ItemBundles.Any(b => b.Count <= 0 || !_tables.Items.ContainsKey(b.Id)))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "no eligible rift reward", ct);
            return;
        }
        await ReconcileDungeonSuccessAsync(stream, interest, ct);
        if (!run.Completed)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift combat is not completed", ct);
            return;
        }
        if (run.RewardClaimKey == null)
        {
            run.RewardClaimKey = type.OnceReward ? "once:" + run.DungeonId :
                "run:" + run.DungeonId + ":" + DiagnosticExecution.UtcNow.UtcTicks + ":" + DiagnosticExecution.NextRandom(0, int.MaxValue);
            if (!PlayerSaveManager.TrySaveDungeons(interest.Uid, interest.Dungeons))
            {
                run.RewardClaimKey = null;
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift claim could not be persisted", ct);
                return;
            }
        }
        bool alreadyGranted = interest.Inventory.DungeonRewardClaims.Contains(run.RewardClaimKey);
        if (!alreadyGranted)
        {
            var before = interest.Inventory.ExportSave();
            var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
            var bag = new List<ScdItemGrid>();
            foreach (var bundle in reward.ItemBundles)
                interest.Inventory.GrantToBagOrDepot(bundle.Id, bundle.Count, _tables, stackables, instances, bag);
            interest.Inventory.DungeonRewardClaims.Add(run.RewardClaimKey);
            // Items and claim receipt share the same atomic inventory file. If
            // saving fails, restore memory and send no reward-success packet.
            if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.Inventory.ExportSave()))
            {
                interest.Inventory.LoadFromSave(before, _tables);
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift inventory could not be persisted", ct);
                return;
            }
            await SendPacketAsync(stream, CmdId.ScRewardToastBegin, Interlocked.Increment(ref _serverNotifySeqId),
                new ScRewardToastBegin { RewardSourceType = 6 }, ct);
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: stackables, addedInsts: instances, isNew: true, bagGrids: bag), ct);
            await SendPacketAsync(stream, CmdId.ScRewardToastEnd, Interlocked.Increment(ref _serverNotifySeqId), new ScRewardToastEnd(), ct);
        }
        else
        {
            // GetLatestRewardPack consumes the client dictionary entry. Retry or
            // reconnect must reconstruct display-only data, never regrant items.
            await SendPacketAsync(stream, CmdId.ScRewardToastBegin, Interlocked.Increment(ref _serverNotifySeqId),
                new ScRewardToastBegin { RewardSourceType = 6 }, ct);
            await SendPacketAsync(stream, CmdId.ScRewardToastEnd, Interlocked.Increment(ref _serverNotifySeqId),
                new ScRewardToastEnd { RewardVirtualList = reward.ItemBundles.Select(b =>
                    new RewardItem { Id = b.Id, Count = b.Count }).ToList() }, ct);
        }
        run.RewardClaimed = true;
        // Original Lua auto-leaves when this timestamp expires. Allow review of
        // rewards with an explicit bounded60s policy, not a recovered original duration.
        if (run.RewardLeaveTs <= DiagnosticExecution.UtcNow.ToUnixTimeSeconds())
            run.RewardLeaveTs = DiagnosticExecution.UtcNow.ToUnixTimeSeconds() + 60;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await SendPacketAsync(stream, CmdId.ScDungeonReward, head.UpSeqId,
            new ScDungeonReward { DungeonId = run.DungeonId, IsPass = true, LeaveTs = run.RewardLeaveTs }, ct);
    }
}
