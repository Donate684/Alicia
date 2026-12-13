using System.Runtime.CompilerServices;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class BlocBoardService
{
    internal const string TerminalDialog = "dlg_lv001_blocMission";
    private const string Endfield = "tundra_bloc01_endfield";
    private const string Ursus = "tundra_bloc02_ursus";
    private const int DaySeconds = 86_400;
    private static readonly ConditionalWeakTable<SceneInterestManager, Dictionary<ulong, ScRollBlocMission>> RollReplies = new();

    internal static bool CanClaim(SessionContext ctx, CsFinishDialog request)
    {
        var player = ctx.Interest;
        return player.IsAuthenticated && !player.PendingTeleportOnSceneLoad &&
            player.CurrentScene == RemainingSideMissions.Hub && request.DialogId == TerminalDialog &&
            request.TrunkIdList.Contains("dlg_lv001_blocMission_002", StringComparer.Ordinal) &&
            player.Missions.BlocBoard is { } board && board.Day == Day(ctx, Now) &&
            ctx.LevelData.GetScene(player.CurrentScene)?.NpcsById.GetValueOrDefault(80035UL) is { } terminal &&
            player.IsEntityVisible(80035) && EntityDemandAndJournalTracker.DistanceSq(terminal.Position, player.Position) <= 64;
    }

    internal static ScSyncBlocMissionInfo Project(BlocBoardSaveState board, TableAssetsLoader tables) => new()
    {
        BlocMissions = board.Offers, RewardGot = board.Paid.Contains(tables.BlocRules.LivenessMissionId),
        RollCount = board.Rolls, NextRefreshTime = board.RefreshAt,
        CompletedNum = Completed(board, tables)
    };

    internal static bool Owns(string id, TableAssetsLoader tables) =>
        tables.BlocMissionIds.Contains(id) || id == tables.BlocRules.LivenessMissionId ||
        tables.Missions.Get(id)?.MissionType == 3;

    internal static async Task SyncAsync(SessionContext ctx)
    {
        var missions = ctx.Interest.Missions;
        var previous = missions.BlocBoard;
        EnsureCurrent(ctx);
        var board = missions.BlocBoard;
        if (board != null && !ReferenceEquals(board, previous))
        {
            if (previous == null || previous.Day != board.Day)
                await ctx.NotifyAsync(CmdId.ScSyncAllMission, missions.BuildSyncMissionPacket(ctx.Tables.Missions));
            await ctx.NotifyAsync(CmdId.ScSyncBlocMissionInfo, Project(board, ctx.Tables));
        }
    }

    internal static void EnsureCurrent(SessionContext ctx)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        var missions = player.Missions;
        var rules = tables.BlocRules;
        if (!BoardAvailable(ctx)) return;

        long now = Now;
        long day = Day(ctx, now);
        var board = missions.BlocBoard;
        if (board == null || board.Day < day)
        {
            // Settle earned rewards before retiring yesterday's mission records.
            if (board != null && Unpaid(missions, tables).Count != 0) return;
            var before = missions.ExportSave();
            PrepareNewDay(ctx, ctx.Interest.ManualWorldDays, now);
            if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave() }))
                missions.LoadFromSave(before, tables.Missions);
            return;
        }
        if (now < board.RefreshAt || board.Rolls >= rules.MaxRefreshNum) return;
        long ticks = 1 + (now - board.RefreshAt) / rules.AddRefreshNumDuration;
        missions.BlocBoard = board with { Rolls = (int)Math.Min(rules.MaxRefreshNum, board.Rolls + ticks),
            RefreshAt = board.RefreshAt + ticks * rules.AddRefreshNumDuration };
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave() })) missions.BlocBoard = board;
    }

    internal static MissionUpdateResult Accept(SessionContext ctx, string id)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        var missions = player.Missions;
        var result = new MissionUpdateResult();
        if (!player.IsAuthenticated || missions.BlocBoard is not { } board || board.Day != Day(ctx, Now) ||
            player.PendingTeleportOnSceneLoad || Completed(board, tables) >= tables.BlocRules.MaxBlocMissionCompletedNum ||
            !board.Offers.ContainsValue(id) || missions.HasMission(id) ||
            board.Offers.Values.Any(offer => missions.GetScriptMissionState(offer) == 2))
            return result;
        var before = missions.ExportSave();
        var role = SessionContext.BuildRoleBaseInfo(player);
        string tracked = missions.TrackMissionId;
        result.AbsorbChild(missions.StartBlocMission(tables.BlocRules.LivenessMissionId, tables.Missions, role));
        missions.TrackMission(tracked);
        result.AbsorbChild(missions.StartBlocMission(id, tables.Missions, role));
        if (PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave() })) return result;
        missions.LoadFromSave(before, tables.Missions);
        return new();
    }

    internal static async Task RollAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsRollBlocMission>(body.AsSpan());
        var player = ctx.Interest;
        var missions = player.Missions;
        await SyncAsync(ctx);
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad || missions.BlocBoard is not { } board) return;
        var replies = RollReplies.GetOrCreateValue(player);
        if (head.UpSeqId != 0 && replies.TryGetValue(head.UpSeqId, out var previous))
        {
            if (previous.BlocId == request.BlocId)
                await ctx.SendAsync(CmdId.ScRollBlocMission, head.UpSeqId, previous);
            return;
        }
        var offer = board.Offers.GetValueOrDefault(request.BlocId);
        if (offer != null && board.Day == Day(ctx, Now) && board.Rolls > 0 &&
            Completed(board, ctx.Tables) < ctx.Tables.BlocRules.MaxBlocMissionCompletedNum && !missions.HasMission(offer) &&
            Choose(ctx, board, request.BlocId) is { } replacement)
        {
            var offers = new Dictionary<string, string>(board.Offers) { [request.BlocId] = replacement };
            missions.BlocBoard = board with { Offers = offers, Rolls = board.Rolls - 1,
                RefreshAt = board.Rolls == ctx.Tables.BlocRules.MaxRefreshNum ? Now + ctx.Tables.BlocRules.AddRefreshNumDuration : board.RefreshAt };
            if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave() })) missions.BlocBoard = board;
            else await ctx.NotifyAsync(CmdId.ScSyncAllMission, missions.BuildSyncMissionPacket(ctx.Tables.Missions));
        }
        var current = missions.BlocBoard!;
        var reply = new ScRollBlocMission { BlocId = request.BlocId,
            MissionId = current.Offers.GetValueOrDefault(request.BlocId) ?? "", RollCount = current.Rolls, NextRefreshTime = current.RefreshAt };
        if (head.UpSeqId != 0)
        {
            if (replies.Count >= 64) replies.Remove(replies.Keys.First());
            replies.Add(head.UpSeqId, reply);
        }
        await ctx.SendAsync(CmdId.ScRollBlocMission, head.UpSeqId, reply);
    }

    internal static async Task CancelAsync(SessionContext ctx, byte[] body)
    {
        var request = Serializer.Deserialize<CsFailMission>(body.AsSpan());
        var player = ctx.Interest;
        var missions = player.Missions;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad || missions.BlocBoard is not { } board ||
            !board.Offers.ContainsValue(request.MissionId) || missions.GetScriptMissionState(request.MissionId) != 2) return;
        var before = missions.ExportSave();
        missions.RemoveBlocMission(request.MissionId, ctx.Tables.Missions);
        missions.BlocBoard = board with { Prepared = board.Prepared.Where(q => !q.StartsWith(request.MissionId + "_q#", StringComparison.Ordinal)).ToHashSet() };
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave() }))
            missions.LoadFromSave(before, ctx.Tables.Missions);
        else await ctx.NotifyAsync(CmdId.ScSyncAllMission, missions.BuildSyncMissionPacket(ctx.Tables.Missions));
    }

    internal static List<string> Unpaid(MissionManager missions, TableAssetsLoader tables) =>
        missions.BlocBoard is { } board ? missions.ActiveMissions.Values.Where(m => m.MissionState == 3 &&
            Owns(m.MissionId, tables) && !board.Paid.Contains(m.MissionId)).Select(m => m.MissionId).ToList() : [];

    internal static async Task SettleAsync(SessionContext ctx, MissionUpdateResult update)
    {
        var player = ctx.Interest;
        var missions = player.Missions;
        var tables = ctx.Tables;
        var unpaid = Unpaid(missions, tables);
        if (missions.BlocBoard is not { } board || unpaid.Count == 0) return;

        var staged = new InventoryManager();
        staged.LoadFromSave(player.ExportInventorySave(), tables);
        var wallet = DiagnosticJson.Clone(player.Wallet);
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        foreach (string id in unpaid)
        {
            var rewardId = tables.Missions.Get(id)?.RewardId;
            if (rewardId == null || !tables.Rewards.TryGetValue(rewardId, out var reward)) return;
            update.CompletedRewardIds.Remove(rewardId);
            foreach (var item in reward.ItemBundles)
            {
                switch (item.Id)
                {
                    case "item_gold": wallet.Gold += item.Count; break;
                    case "item_diamond": wallet.Diamond += item.Count; break;
                    case RewardWallet.FactionToken: wallet.FactionTokens = checked(wallet.FactionTokens + item.Count); break;
                    case "item_bloc_endfield_exp":
                    case "item_bloc_ursus_exp":
                        string faction = item.Id == "item_bloc_endfield_exp" ? Endfield : Ursus;
                        wallet.BlocExperience ??= [];
                        wallet.BlocExperience[faction] = wallet.BlocExperience.GetValueOrDefault(faction) + (int)item.Count;
                        break;
                    default: staged.GrantToBagOrDepot(item.Id, item.Count, tables, stacks, added, grids); break;
                }
            }
        }

        var before = missions.ExportSave();
        var paid = board.Paid.Concat(unpaid).ToHashSet(StringComparer.Ordinal);
        var next = board with { Paid = paid, Offers = new(board.Offers) };
        int completed = Completed(next, tables);
        var progress = missions.UpdateBlocProgress(tables.BlocRules.LivenessMissionId, completed,
            tables.BlocRules.MaxBlocMissionCompletedNum, tables.Missions, SessionContext.BuildRoleBaseInfo(player));
        if (completed < tables.BlocRules.MaxBlocMissionCompletedNum)
            foreach (var offer in board.Offers.Where(offer => unpaid.Contains(offer.Value)))
                if (Choose(ctx, next, offer.Key) is { } replacement) next.Offers[offer.Key] = replacement;
        missions.BlocBoard = next;
        var inventory = staged.ExportSave();
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = missions.ExportSave(), Inventory = inventory, Wallet = wallet }))
        {
            missions.LoadFromSave(before, tables.Missions);
            return;
        }
        player.Inventory.LoadFromSave(inventory, tables);
        player.Wallet.Gold = wallet.Gold;
        player.Wallet.Diamond = wallet.Diamond;
        player.Wallet.FactionTokens = wallet.FactionTokens;
        player.Wallet.BlocExperience = wallet.BlocExperience;
        update.AbsorbChild(progress);
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, player.Inventory.BuildSyncModifyPacket(stacks, added, bagGrids: grids));
        await ctx.NotifyAsync(CmdId.ScSyncWallet, RewardWallet.BuildSync(wallet));
        await ctx.NotifyAsync(CmdId.ScSyncAllBloc, ExchangeHandler.BuildShopSync(tables, wallet, player.ManualWorldDays, player.Missions));
        foreach (string id in next.Offers.Values.Except(board.Offers.Values, StringComparer.Ordinal))
            await ctx.NotifyAsync(CmdId.ScMissionStateUpdate, new ScMissionStateUpdate { MissionId = id, MissionState = 1 });
        await ctx.NotifyAsync(CmdId.ScSyncBlocMissionInfo, Project(next, tables));
    }

    internal static string? Choose(SessionContext ctx, BlocBoardSaveState board, string faction)
    {
        var tables = ctx.Tables;
        string exp = faction == Endfield ? "item_bloc_endfield_exp" : "item_bloc_ursus_exp";
        if (faction is not (Endfield or Ursus)) return null;
        var options = tables.BlocMissionIds.Select(tables.Missions.Get).Where(m =>
            m is { MissionType: 3, SceneId.Length: > 0 } && !board.Paid.Contains(m.MissionId) &&
            !board.Offers.ContainsValue(m.MissionId) &&
            tables.Rewards.GetValueOrDefault(m.RewardId ?? "")?.ItemBundles.Any(i => i.Id == exp) == true &&
            HasAuthoredTargets(ctx, m)).Select(m => m!.MissionId).Order(StringComparer.Ordinal).ToArray();
        return options.Length == 0 ? null : options[(int)((board.Day + board.Paid.Count + board.Rolls) % options.Length)];
    }

    internal static async Task PrepareActorsAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events)
    {
        var player = ctx.Interest;
        var missions = player.Missions;
        if (scene == null || player.PendingTeleportOnSceneLoad || player.CurrentScene != scene.SceneId ||
            missions.BlocBoard is not { } board) return;
        foreach (string id in board.Offers.Values.Where(id => missions.GetScriptMissionState(id) == 2))
        {
            var definition = ctx.Tables.Missions.Get(id);
            if (definition?.SceneId != scene.SceneId) continue;
            foreach (var quest in definition.Quests.Where(q => missions.IsQuestProcessing(q.QuestId) && !board.Prepared.Contains(q.QuestId)))
            {
                var targets = quest.Objectives.SelectMany(o => Targets(o.Condition)).Distinct().ToList();
                if (targets.Count == 0) continue;
                var actors = targets.Select(target => player.FindSceneEntity(scene, target)).ToList();
                if (actors.Any(a => a == null || !a.DefaultHide || a.BelongLevelScriptId != 0 ||
                    player.IsRetiredStoryEntity(a) || player.Collectibles.Contains(scene.SceneId, a.LevelLogicId)) ||
                    !actors.Any(a => EntityDemandAndJournalTracker.DistanceSq(a!.Position, player.Position) <= 100 * 100))
                    continue;
                var world = player.ExportWorldSave();
                world.DeadEntities.RemoveAll(targets.Contains);
                world.RevealedEntities = world.RevealedEntities.Union(targets).ToList();
                if (world.HiddenEntitiesByScene?.GetValueOrDefault(scene.SceneId) is { } hidden)
                    hidden.ExceptWith(targets);
                board.Prepared.Add(quest.QuestId);
                if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { World = world, Missions = missions.ExportSave() }))
                {
                    board.Prepared.Remove(quest.QuestId);
                    continue;
                }
                foreach (ulong target in targets.Where(player.IsEntityDead))
                    player.ResetSceneEntity(scene, target);
                var enter = player.RevealEntities(scene, targets);
                if (enter != null) await events.SendEntityEnterAsync(ctx, enter, ctx.NextSeqId());
            }
        }

        static IEnumerable<ulong> Targets(ConditionDefinition? condition) => condition?.Type switch
        {
            "KillSpecificEnemy" => condition.TargetIds.Where(id => id > 0).Select(id => (ulong)id),
            "CheckInteractiveDestroyed" when condition.TargetId is > 0 and var id => [(ulong)id],
            "CombineCondition" => condition.SubConditions.SelectMany(Targets),
            _ => []
        };
    }

    private static bool HasAuthoredTargets(SessionContext ctx, MissionDefinition mission)
    {
        var scene = ctx.LevelData.GetScene(mission.SceneId!);
        return scene != null && mission.Quests.SelectMany(q => q.Objectives).All(o => Valid(o.Condition)) &&
            mission.Quests.SelectMany(q => q.Objectives).SelectMany(o => o.Tracking)
                .Where(t => t.Type == "EntityTrackingInfo").All(t => t.EntityId > 0 &&
                    (scene.NpcsById.ContainsKey(t.EntityId) || scene.InteractivesById.ContainsKey(t.EntityId) ||
                        ctx.LevelData.GetScene(t.SceneId ?? "")?.NpcsById.ContainsKey(t.EntityId) == true));

        bool Valid(ConditionDefinition? c) => c?.Type switch
        {
            "CheckRepeatableTalkFinish" => !string.IsNullOrEmpty(c.DialogId),
            "CheckKillEnemySinceStartById" => c.EnemyTemplates is { Count: > 0 } templates &&
                scene!.Enemies.Count(enemy => templates.Contains(enemy.EntityDataIdKey)) >= c.TargetInt,
            "KillSpecificEnemy" => c.TargetIds.Count > 0 && c.TargetIds.All(id => scene!.EnemiesById.ContainsKey((ulong)id)),
            "CheckInteractiveDestroyed" => c.TargetId is > 0 and var id && scene!.InteractivesById.ContainsKey((ulong)id),
            "CombineCondition" => c.SubConditions.Count > 0 && c.SubConditions.All(Valid),
            _ => false
        };
    }

    private static int Completed(BlocBoardSaveState board, TableAssetsLoader tables) => board.Paid.Count(tables.BlocMissionIds.Contains);
    private static long Now => DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
    private static long Day(SessionContext ctx, long now) => CalendarDay(ctx, now) + ctx.Interest.ManualWorldDays;

    private static long CalendarDay(SessionContext ctx, long now) => (now - ctx.Tables.BlocRefreshHourUtc * 3600) / DaySeconds;

    private static bool BoardAvailable(SessionContext ctx)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        var rules = tables.BlocRules;
        return player.IsAuthenticated && !player.PendingTeleportOnSceneLoad &&
            player.Missions.GetScriptMissionState(RemainingSideMissions.Trust) == 3 &&
            rules is { MaxBlocMissionCompletedNum: > 0, MaxRefreshNum: > 0, AddRefreshNumDuration: > 0 } &&
            tables.BlocLevels.ContainsKey(Endfield) && tables.BlocLevels.ContainsKey(Ursus) &&
            tables.Missions.Get(rules.LivenessMissionId) is { MissionType: 3 };
    }

    internal static bool PrepareNewDay(SessionContext ctx, long dayOffset, long now)
    {
        if (!BoardAvailable(ctx)) return false;
        var tables = ctx.Tables;
        var missions = ctx.Interest.Missions;
        foreach (string id in missions.ActiveMissions.Keys.Where(id => Owns(id, tables)).ToArray())
            missions.RemoveBlocMission(id, tables.Missions);
        var rules = tables.BlocRules;
        var board = new BlocBoardSaveState(CalendarDay(ctx, now) + dayOffset,
            now + rules.AddRefreshNumDuration, rules.MaxRefreshNum, [], [], []);
        foreach (string faction in tables.BlocLevels.Keys.Order(StringComparer.Ordinal))
            if (Choose(ctx, board, faction) is { } offer)
                board.Offers[faction] = offer;
        missions.BlocBoard = board;
        return true;
    }
}
