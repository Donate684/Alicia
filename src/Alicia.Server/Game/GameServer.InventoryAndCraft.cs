using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task EvaluateAndNotifyItemConditionsAsync(
        Stream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var ctx = CreateContext(stream, interest, ct);
        await _progression.SyncOwnedItemDiscoveryAsync(ctx);
        await _progression.SyncOwnedBlueprintFormulasAsync(ctx);
        var update = interest.Missions.EvaluateItemConditions(interest.Inventory, _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (interest.CurrentScene == RemainingSideMissions.Chasm &&
            interest.Inventory.GetTotalCount(RemainingSideMissions.Headpiece) > 0)
            update.AbsorbChild(interest.Missions.AcceptRemainingSideMission(RemainingSideMissions.Memento, _tables.Missions,
                SessionContext.BuildRoleBaseInfo(interest)));
        if (!update.HasAnyChange)
            return;

        await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private bool TryCommitInventory(SceneInterestManager interest, InventorySaveState before)
    {
        if (PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
            return true;
        interest.Inventory.LoadFromSave(before, _tables);
        return false;
    }

    private async Task HandleItemBagUseItemAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagUseItem>(ms);
        long count = Math.Max(1, req.Count);
        var beforeInv = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());

        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        if (!interest.Inventory.TryConsumeBagGrid(req.GridIndex, count, out string itemId, out var usedGrid, modBagGrids, delBagGrids))
        {
            await SendPacketAsync(stream, CmdId.ScItemBagUseItem, head.UpSeqId, new ScItemBagUseItem
            {
                Result = (int)EUseItemResult.ConditionFail,
                UsedItem = new ScdItemGrid { GridIndex = req.GridIndex, Count = 0 }
            }, ct);
            return;
        }

        _tables.ItemUses.TryGetValue(itemId, out var useDef);
        var targetIds = ResolveUseItemTargets(interest, useDef, req.CharInstIdList);
        var charUpdates = new List<(ulong Cid, double NextHp, float Sp, bool NextDead)>();
        var charBackups = new List<(ulong Cid, bool HadState, (double Hp, float Sp, bool IsDead) State, double ProfHp, bool ProfDead)>();
        bool worldChanged = false;

        if (useDef != null && targetIds.Count > 0)
        {
            double healEach = useDef.GetBlackboardValue("value");
            if (healEach <= 0) healEach = useDef.GetBlackboardValue("hp");
            double totalHeal = healEach * count;
            bool canRevive = useDef.UseType == 4;

            if (totalHeal > 0 || canRevive)
            {
                worldChanged = true;
                foreach (ulong cid in targetIds)
                {
                    double maxHp = interest.GetCharMaxHp(cid, _tables);
                    bool hadState = interest.CharStates.TryGetValue(cid, out var cur);
                    var st = hadState ? cur : (Hp: maxHp, Sp: 0.0f, IsDead: false);
                    var prof = interest.GetCharProfileByObjId(cid);
                    charBackups.Add((cid, hadState, cur, prof?.Hp ?? st.Hp, prof?.IsDead ?? st.IsDead));

                    bool nextDead = canRevive ? false : st.IsDead;
                    double baseHp = st.IsDead && canRevive && totalHeal <= 0 ? maxHp * 0.5 : st.Hp;
                    double nextHp = st.IsDead && !canRevive ? 0.0 : Math.Clamp(baseHp + totalHeal, 0.0, maxHp);

                    interest.CharStates[cid] = (nextHp, st.Sp, nextDead);
                    interest.SyncCharStateToProfile(cid);
                    charUpdates.Add((cid, nextHp, st.Sp, nextDead));
                }
            }
        }

        var bbPatch = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        if (useDef != null && !string.IsNullOrEmpty(useDef.CdGroup))
        {
            long nowMs = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
            interest.Inventory.RecordItemUseTime(useDef.CdGroup, nowMs);
            bbPatch[useDef.CdGroup] = nowMs;
        }

        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            Inventory = interest.ExportInventorySave(),
            World = worldChanged ? interest.ExportWorldSave() : null
        }))
        {
            interest.Inventory.LoadFromSave(beforeInv, _tables);
            foreach (var (cid, hadState, prevState, profHp, profDead) in charBackups)
            {
                if (hadState) interest.CharStates[cid] = prevState;
                else interest.CharStates.Remove(cid);
                if (interest.GetCharProfileByObjId(cid) is { } prof)
                {
                    prof.Hp = profHp;
                    prof.IsDead = profDead;
                }
            }
            await SendPacketAsync(stream, CmdId.ScItemBagUseItem, head.UpSeqId, new ScItemBagUseItem
            {
                Result = (int)EUseItemResult.UnknownFail,
                UsedItem = new ScdItemGrid { GridIndex = req.GridIndex, Count = 0 }
            }, ct);
            return;
        }

        foreach (var (cid, nextHp, sp, nextDead) in charUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, Interlocked.Increment(ref _serverNotifySeqId), new ScCharSyncStatus
            {
                ObjId = cid,
                IsDead = nextDead,
                BattleInfo = new BattleInfo { Hp = nextHp, UltimateSp = sp }
            }, ct);
        }

        OnLog?.Invoke("INFO", "Inventory", $"UseItem '{itemId}' x{count} (grid={req.GridIndex}, targets=[{string.Join(',', targetIds)}]).");

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(bagGrids: modBagGrids, delBagGrids: delBagGrids, useBlackboard: bbPatch), ct);

        await SendPacketAsync(stream, CmdId.ScItemBagUseItem, head.UpSeqId, new ScItemBagUseItem
        {
            Result = (int)EUseItemResult.Ok,
            UsedItem = usedGrid,
            CharInstIdList = targetIds
        }, ct);

        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private static List<ulong> ResolveUseItemTargets(
        SceneInterestManager interest,
        ItemUseDef? useDef,
        List<ulong> requested)
    {
        if (requested.Count > 0 && useDef is not { TargetType: 0 })
            return requested;

        if (interest.CurrTeamIndex >= 0 &&
            interest.CurrTeamIndex < interest.Teams.Count &&
            interest.Teams[interest.CurrTeamIndex].CharTeam.Count > 0)
            return [.. interest.Teams[interest.CurrTeamIndex].CharTeam];

        return Enumerable.Range(1, interest.OwnedChars.Count).Select(i => (ulong)i).ToList();
    }

    private async Task HandleFactoryManuallyWorkAppendAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryManuallyWorkAppend>(ms);
        int mult = Math.Max(1, req.Count);

        await _progression.SyncOwnedBlueprintFormulasAsync(CreateContext(stream, interest, ct));
        if (!_tables.ManualCrafts.TryGetValue(req.FormulaId, out var formula) ||
            !interest.Inventory.UnlockedFormulas.Contains(req.FormulaId))
        {
            OnLog?.Invoke("WARN", "Craft", $"Unavailable manual craft formula '{req.FormulaId}'.");
            await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, head.UpSeqId,
                new ScFactoryModifyManuallyWork(), ct);
            return;
        }

        var ingredients = formula.Ingredients.Select(i => (i.Id, (uint)(i.Count * mult))).ToList();
        if (!interest.Inventory.ValidateAcrossBagAndDepots(ingredients))
        {
            OnLog?.Invoke("WARN", "Craft", $"Insufficient ingredients for manual craft '{req.FormulaId}' x{mult}.");
            await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, head.UpSeqId,
                new ScFactoryModifyManuallyWork(), ct);
            return;
        }

        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();

        interest.Inventory.ConsumeAcrossBagAndDepots(ingredients, modStackables, modBagGrids, delBagGrids);
        foreach (var outItem in formula.Outcomes)
            interest.Inventory.GrantToBagOrDepot(outItem.Id, (long)outItem.Count * mult, _tables, modStackables, addedInsts, modBagGrids);

        if (!TryCommitInventory(interest, before))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, head.UpSeqId,
                new ScFactoryModifyManuallyWork(), ct);
            return;
        }
        OnLog?.Invoke("INFO", "Craft",
            $"ManualCraft '{req.FormulaId}' x{mult} -> [{string.Join(", ", formula.Outcomes.Select(o => $"{o.Id}x{o.Count * mult}"))}].");

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(
                stackables: modStackables,
                addedInsts: addedInsts,
                isNew: true,
                bagGrids: modBagGrids,
                delBagGrids: delBagGrids), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, head.UpSeqId,
            new ScFactoryModifyManuallyWork(), ct);

        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleFactoryManuallyWorkCancelAsync(
        Stream stream,
        CsHead head,
        CancellationToken ct)
    {
        await SendPacketAsync(stream, CmdId.ScFactoryManuallyWorkCancel, head.UpSeqId, new ScFactoryManuallyWorkCancel(), ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyManuallyWork(), ct);
    }

    private async Task HandleFactoryManuallyWorkPauseResumeAsync(
        Stream stream,
        CsHead head,
        bool isPause,
        CancellationToken ct)
    {
        await SendPacketAsync(stream, CmdId.ScFactoryModifyManuallyWork, head.UpSeqId,
            new ScFactoryModifyManuallyWork
            {
                PauseTms = isPause ? Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() : 0
            }, ct);
    }

    private async Task HandleFactoryWorkshopMakeAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryWorkshopMake>(ms);
        int mult = Math.Max(1, req.Multi);

        if (!_tables.WorkshopCrafts.TryGetValue(req.FormulaId, out var formula))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false, ErrMessage = $"Unknown formula {req.FormulaId}" }, ct);
            return;
        }

        var ingredients = formula.Ingredients.Select(i => (i.Id, (uint)(i.Count * mult))).ToList();
        if (!interest.Inventory.ValidateAcrossBagAndDepots(ingredients))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false, ErrMessage = "Insufficient ingredients" }, ct);
            return;
        }

        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        var newItems = new List<ScdItemGrid>();

        interest.Inventory.ConsumeAcrossBagAndDepots(ingredients, modStackables, modBagGrids, delBagGrids);
        foreach (var outItem in formula.Outcomes)
        {
            long qty = (long)outItem.Count * mult;
            interest.Inventory.GrantToBagOrDepot(outItem.Id, qty, _tables, modStackables, addedInsts, modBagGrids);
            newItems.Add(new ScdItemGrid { Id = outItem.Id, Count = qty });
        }

        if (!TryCommitInventory(interest, before))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false, ErrMessage = "Workshop craft could not be persisted" }, ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
            new ScFactoryCommonRet { Success = true, NewItems = newItems }, ct);

        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleFactoryQuickbarSetOneAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryQuickbarSetOne>(ms);
        if (!InventoryManager.IsValidFactoryQuickbarSlot(req.Type, req.Index))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false }, ct);
            return;
        }
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var qb = interest.Inventory.SetFactoryQuickbarOne(req.Type, req.Index, req.ItemId);
        if (!TryCommitInventory(interest, before))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false }, ct);
            return;
        }
        OnLog?.Invoke("INFO", "Factory", $"QuickBar set type={req.Type}, index={req.Index}, item='{req.ItemId}'.");

        await SendPacketAsync(stream, CmdId.ScFactoryModifyQuickbar, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyQuickbar { Quickbars = [qb] }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);
        await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
            new ScFactoryCommonRet { Success = true }, ct);

    }

    private async Task HandleFactoryQuickbarMoveOneAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryQuickbarMoveOne>(ms);
        if (!InventoryManager.IsValidFactoryQuickbarSlot(req.Type, req.FromIndex) ||
            !InventoryManager.IsValidFactoryQuickbarSlot(req.Type, req.ToIndex))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false }, ct);
            return;
        }
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var qb = interest.Inventory.MoveFactoryQuickbarOne(req.Type, req.FromIndex, req.ToIndex);
        if (!TryCommitInventory(interest, before))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
                new ScFactoryCommonRet { Success = false }, ct);
            return;
        }
        OnLog?.Invoke("INFO", "Factory", $"QuickBar move type={req.Type}, {req.FromIndex} -> {req.ToIndex}.");

        await SendPacketAsync(stream, CmdId.ScFactoryModifyQuickbar, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyQuickbar { Quickbars = [qb] }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);
        await SendPacketAsync(stream, CmdId.ScFactoryCommonRet, head.UpSeqId,
            new ScFactoryCommonRet { Success = true }, ct);
    }

    private async Task HandleItemBagTidyInBagAsync(Stream stream, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        interest.Inventory.TidyBag(_tables, modBagGrids, delBagGrids);
        if (!TryCommitInventory(interest, before))
        {
            modBagGrids.Clear();
            delBagGrids.Clear();
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);
    }

    private async Task HandleItemBagMoveInBagAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagMoveInBag>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        interest.Inventory.MoveInBag(req.FromGrid, req.ToGrid, _tables, modBagGrids, delBagGrids);
        if (!TryCommitInventory(interest, before))
        {
            modBagGrids.Clear();
            delBagGrids.Clear();
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);
    }

    private async Task HandleItemBagSplitInBagAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagSplitInBag>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.SplitInBag(req.FromGrid, req.ToGrid, req.MoveCount, modBagGrids);
        if (!TryCommitInventory(interest, before))
            modBagGrids.Clear();
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(bagGrids: modBagGrids), ct);
    }

    private async Task HandleItemBagFactoryDepotToBagAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagFactoryDepotToBag>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.MoveFactoryDepotToBag(req.Items, _tables, modStackables, modBagGrids);
        if (!TryCommitInventory(interest, before))
        {
            modStackables.Clear();
            modBagGrids.Clear();
        }
        OnLog?.Invoke("INFO", "Inventory", $"FactoryDepotToBag items={req.Items.Count}, modGrids={modBagGrids.Count}");
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleItemBagFactoryDepotToBagGridAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagFactoryDepotToBagGrid>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.MoveFactoryDepotToBagGrid(req.GridIndex, req.Id, req.Count, _tables, modStackables, modBagGrids);
        if (!TryCommitInventory(interest, before))
        {
            modStackables.Clear();
            modBagGrids.Clear();
        }
        OnLog?.Invoke("INFO", "Inventory", $"FactoryDepotToBagGrid '{req.Id}' x{req.Count} -> grid={req.GridIndex}, modGrids={modBagGrids.Count}");
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleItemBagBagToFactoryDepotAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagBagToFactoryDepot>(ms);
        var before = System.Text.Json.JsonSerializer.Deserialize<InventorySaveState>(
            System.Text.Json.JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        var addedInstances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        bool notAll = interest.Inventory.MoveBagToFactoryDepot(req.GridList, _tables, modStackables, modBagGrids, delBagGrids, addedInstances);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            await SendPacketAsync(stream, CmdId.ScItemBagBagToFactoryDepot, head.UpSeqId,
                new ScItemBagBagToFactoryDepot { NotAllSuccess = true }, ct);
            return;
        }
        OnLog?.Invoke(notAll ? "WARN" : "INFO", "Inventory", $"BagToFactoryDepot grids=[{string.Join(',', req.GridList)}], moved={delBagGrids.Count}, notAll={notAll}");
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInstances, bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);
        await SendPacketAsync(stream, CmdId.ScItemBagBagToFactoryDepot, Interlocked.Increment(ref _serverNotifySeqId),
            new ScItemBagBagToFactoryDepot { NotAllSuccess = notAll }, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleItemBagDestroyInBagAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagDestroyInBag>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        interest.Inventory.DestroyInBag(req.GridCut, modBagGrids, delBagGrids);
        if (!TryCommitInventory(interest, before))
        {
            modBagGrids.Clear();
            delBagGrids.Clear();
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleItemBagDestroyInDepotAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagDestroyInDepot>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        interest.Inventory.DestroyInDepot(req.Depot, req.Items, modStackables);
        if (!TryCommitInventory(interest, before))
            modStackables.Clear();
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, head.UpSeqId,
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleItemBagSetQuickBarAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagSetQuickBar>(ms);
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        interest.Inventory.SetQuickBar(req.ItemId);
        TryCommitInventory(interest, before);
        await SendPacketAsync(stream, CmdId.ScItemBagSetQuickBar, head.UpSeqId,
            new ScItemBagSetQuickBar { ItemId = [.. interest.Inventory.QuickBarItems] }, ct);
    }

    private async Task HandleItemBagSetQuickBarPosAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagSetQuickBarPos>(ms);
        if (stream is NetworkStream && interest.IsAuthenticated)
        {
            interest.Inventory.SetQuickBarPos(req.Pos);
            PlayerSaveManager.ScheduleQuickBarPosition(interest.Uid, interest.Inventory.QuickBarPos,
                message => OnLog?.Invoke("WARN", "Save", message));
        }
        else
        {
            var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
            interest.Inventory.SetQuickBarPos(req.Pos);
            TryCommitInventory(interest, before);
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSetQuickBarPos, head.UpSeqId,
            new ScItemBagSetQuickBarPos { Pos = interest.Inventory.QuickBarPos }, ct);
    }

    private async Task HandleItemBagSetItemLockAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsItemBagSetItemLock>(ms);
        var before = System.Text.Json.JsonSerializer.Deserialize<InventorySaveState>(
            System.Text.Json.JsonSerializer.Serialize(interest.ExportInventorySave()))!;
        var applied = interest.Inventory.SetInstanceLocks(req.LockInfoList);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, _tables);
            applied.Clear();
        }
        await SendPacketAsync(stream, CmdId.ScItemBagSetItemLock, head.UpSeqId,
            new ScItemBagSetItemLock { LockInfoList = applied }, ct);
    }
}
