using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class FactoryStaffHandler
{
    internal static async Task HandleAsync(SessionContext ctx, byte[] body, CsHead head, bool punchIn,
        FactorySyncAndSimulationService? factory = null)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad) return;

        var changes = new Dictionary<SavedFactoryNode, List<SavedFactoryWorker>>();
        if (punchIn)
        {
            var request = Serializer.Deserialize<CsFactoryCharacterWorkPunchIn>(body.AsSpan());
            string? region = ctx.Tables.GetFactoryRegion(player.CurrentScene, ctx.LevelData.GetScene(player.CurrentScene));
            var node = player.Inventory.FactoryNodes.Find(n => n.NodeId == request.NodeId && n.SceneName == player.CurrentScene);
            if (node == null || region == null ||
                request.Region != region && request.Region != FactorySyncAndSimulationService.ClientBootstrapRegionName ||
                !ctx.Tables.FactoryStaffSlots.TryGetValue(node.TemplateId, out var staff) ||
                request.CharIdSequence.Count > Slots(staff, node) ||
                !ValidateRoster(player, request.CharIdSequence.Where(id => id.Length != 0)))
            {
                await ctx.SendAsync(CmdId.ScFactoryModifyCharacterWork, head.UpSeqId, new ScFactoryModifyCharacterWork());
                return;
            }

            var selected = request.CharIdSequence.Select((id, index) => (id, index)).Where(p => p.id.Length != 0).ToList();
            RemoveFromOtherNodes(player, selected.Select(p => p.id).ToHashSet(StringComparer.Ordinal), changes);
            long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
            changes[node] = selected.Select(p =>
                node.Workers?.Find(w => w.CharacterId == p.id) is { } existing
                    ? existing with { Slot = p.index } : new SavedFactoryWorker(p.id, p.index, now)).ToList();
        }
        else
        {
            var request = Serializer.Deserialize<CsFactoryCharacterWorkPunchOut>(body.AsSpan());
            if (!ValidateRoster(player, request.CharIdList))
            {
                await ctx.SendAsync(CmdId.ScFactoryModifyCharacterWork, head.UpSeqId, new ScFactoryModifyCharacterWork());
                return;
            }
            RemoveFromOtherNodes(player, request.CharIdList.ToHashSet(StringComparer.Ordinal), changes);
        }

        var before = changes.Keys.ToDictionary(n => n, n => n.Workers);
        var oldBoards = BuildSkillBoards(player, ctx.Tables);
        double oldBonus = RecyclerSpeedBonus(player, ctx.Tables);
        foreach (var (node, workers) in changes)
            node.Workers = workers.Count == 0 ? null : workers;

        double newBonus = RecyclerSpeedBonus(player, ctx.Tables);
        var oldTimers = new Dictionary<SavedFactoryNode, SavedFactoryRecycler>();
        if (oldBonus != newBonus)
        {
            long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
            foreach (var node in player.Inventory.FactoryNodes.Where(FactoryRecyclerHandler.IsRecycler))
            {
                if (node.Recycler == null) continue;
                oldTimers.Add(node, node.Recycler);
                node.Recycler = FactoryRecyclerHandler.RebaseSpeed(node, ctx.Tables, now, newBonus);
            }
        }

        if (changes.Count > 0 &&
            !PlayerSaveManager.TrySaveBatch(player.Uid, new() { Inventory = player.ExportInventorySave() }))
        {
            foreach (var (node, workers) in before) node.Workers = workers;
            foreach (var (node, timer) in oldTimers) node.Recycler = timer;
            await ctx.SendAsync(CmdId.ScFactoryModifyCharacterWork, head.UpSeqId, new ScFactoryModifyCharacterWork());
            return;
        }

        var assigned = changes.Keys.SelectMany(n => Project(player, n, ctx.Tables)).ToList();
        var assignedIds = assigned.Select(w => w.CharId).ToHashSet(StringComparer.Ordinal);
        await ctx.SendAsync(CmdId.ScFactoryModifyCharacterWork, head.UpSeqId, new ScFactoryModifyCharacterWork
        {
            Characters = assigned,
            PunchOutList = before.Values.SelectMany(w => w ?? []).Select(w => w.CharacterId)
                .Where(id => !assignedIds.Contains(id)).ToList()
        });
        foreach (var node in changes.Keys.Where(n => FactoryManufacturing.IsStation(n.TemplateId, ctx.Tables)))
            await FactoryManufacturing.PublishAsync(ctx, node);
        foreach (var node in changes.Keys.Where(n => FactoryTrading.IsStation(n.TemplateId, ctx.Tables)))
            await FactoryTrading.PublishAsync(ctx, node);
        bool hubChanged = changes.Keys.Any(n => ctx.Tables.FactoryHubs.ContainsKey(n.TemplateId));
        if (oldBonus != newBonus || hubChanged)
        {
            var boards = BuildSkillBoards(player, ctx.Tables);
            await ctx.NotifyAsync(CmdId.ScFactoryModifySkillBoard, new ScFactoryModifySkillBoard
            {
                Machines = boards,
                DelList = oldBoards.Select(b => b.MachineId).Except(boards.Select(b => b.MachineId)).ToList()
            });
            foreach (var node in oldTimers.Keys.Where(n => n.SceneName == player.CurrentScene))
                await FactoryRecyclerHandler.NotifyAsync(ctx, node);
        }
        if (hubChanged && factory?.GetFactoryRegion(player.CurrentScene) is { } activeRegion)
            await factory.SyncFactoryPowerAsync(ctx, activeRegion);
    }

    internal static ScFactorySyncCharacterWork BuildSync(SceneInterestManager player, TableAssetsLoader tables) =>
        new() { Characters = player.Inventory.FactoryNodes.SelectMany(n => Project(player, n, tables)).ToList() };

    internal static List<ScdFactorySkillBoardMachine> BuildSkillBoards(SceneInterestManager player, TableAssetsLoader tables)
    {
        double bonus = RecyclerSpeedBonus(player, tables);
        var boards = BuildHubSkillBoards(player, tables).Values.ToList();
        if (bonus != 0) boards.Add(new() { MachineId = FactoryRecyclerHandler.TemplateId, SpeedDeltaScale = bonus });
        return boards;
    }

    internal static Dictionary<string, ScdFactorySkillBoardMachine> BuildHubSkillBoards(SceneInterestManager player, TableAssetsLoader tables)
    {
        var boards = new Dictionary<string, ScdFactorySkillBoardMachine>(StringComparer.Ordinal);
        var assigned = player.Inventory.FactoryNodes.Where(n => tables.FactoryHubs.ContainsKey(n.TemplateId))
            .SelectMany(n => n.Workers ?? []).Select(w => w.CharacterId).Distinct(StringComparer.Ordinal);
        foreach (string character in assigned.Where(id => player.OwnedChars.Contains(id, StringComparer.Ordinal)))
        foreach (string id in Skills(player, character, 1, tables))
        {
            var effect = tables.FactorySkills[id];
            double value = Math.Round(effect.ParamList.FirstOrDefault(), 5);
            foreach (string template in effect.EffectBuildingId)
            {
                if (!boards.TryGetValue(template, out var board))
                    boards[template] = board = new() { MachineId = template };
                if (id == "facskill_all_nor_power1_1") board.PowerCostDeltaScale += value;
                else if (id.StartsWith("facskill_miner_org_spd", StringComparison.Ordinal)) board.MinerOrgDeltaScale += value;
                else if (id.StartsWith("facskill_miner_uorg_spd", StringComparison.Ordinal)) board.MinerUorgDeltaScale += value;
            }
        }
        return boards;
    }

    internal static double RecyclerSpeedBonus(SceneInterestManager player, TableAssetsLoader tables) =>
        player.Inventory.FactoryNodes.Where(FactoryRecyclerHandler.IsRecycler)
            .SelectMany(n => n.Workers ?? [])
            .SelectMany(w => Skills(player, w.CharacterId, 12, tables))
            .Where(id => id == "facskill_rec_spd1_1")
            .Sum(id => tables.FactorySkills[id].ParamList.FirstOrDefault());

    internal static double ManufactureCostDelta(SceneInterestManager player, SavedFactoryNode node, TableAssetsLoader tables) =>
        Math.Round((node.Workers ?? [])
            .Where(w => player.OwnedChars.Contains(w.CharacterId, StringComparer.Ordinal))
            .SelectMany(w => Skills(player, w.CharacterId, 13, tables))
            .Where(id => id == "facskill_mfg_exp_cost1_1")
            .Sum(id => tables.FactorySkills[id].ParamList.FirstOrDefault()), 5);

    private static int Slots(FactoryStaffSlotsDef staff, SavedFactoryNode node) => staff.LevelData
        .Where(level => level.Key <= (node.Processor?.Level ?? 1)).OrderByDescending(level => level.Key)
        .Select(level => level.Value).FirstOrDefault();

    private static bool ValidateRoster(SceneInterestManager player, IEnumerable<string> ids)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return ids.All(id => player.OwnedChars.Contains(id, StringComparer.Ordinal) && seen.Add(id));
    }

    private static void RemoveFromOtherNodes(SceneInterestManager player, HashSet<string> remove,
        Dictionary<SavedFactoryNode, List<SavedFactoryWorker>> changes)
    {
        foreach (var node in player.Inventory.FactoryNodes)
            if (node.Workers?.Any(w => remove.Contains(w.CharacterId)) == true)
                changes[node] = node.Workers.Where(w => !remove.Contains(w.CharacterId)).ToList();
    }

    private static IEnumerable<ScdFactoryCharacterWorkCharacter> Project(SceneInterestManager player, SavedFactoryNode node,
        TableAssetsLoader tables)
    {
        if (node.Workers == null || !tables.FactoryBuildings.TryGetValue(node.TemplateId, out var def)) yield break;
        foreach (var worker in node.Workers.Where(w => player.OwnedChars.Contains(w.CharacterId, StringComparer.Ordinal)))
            yield return new()
            {
                CharId = worker.CharacterId, Region = FactorySyncAndSimulationService.ClientBootstrapRegionName,
                NodeId = node.NodeId, PunchInTs = worker.PunchInTs, IndexInNode = worker.Slot,
                ActiveSkills = Skills(player, worker.CharacterId, def.Type, tables).ToList()
            };
    }

    private static IEnumerable<string> Skills(SceneInterestManager player, string id, int buildingType, TableAssetsLoader tables)
    {
        if (!tables.Characters.TryGetValue(id, out var character)) return [];
        int stage = player.CharProfiles.GetValueOrDefault(id)?.BreakStage ?? 0;
        return character.FactorySkills.Where(s => s.BreakStage <= stage).GroupBy(s => s.SkillIndex)
            .Select(g => g.MaxBy(s => s.BreakStage)!.SkillId)
            .Where(skill => tables.FactorySkills.TryGetValue(skill, out var def) && def.BuildingType == buildingType);
    }
}
