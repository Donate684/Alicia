using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class FactorySoil
{
    private const string Plot = "soil_1";
    private const string ParkPlot = "map01_lv005_field_cultivation_soil";
    private const int PlotsPerRow = 5;
    private const int ParkPlotCount = 2 * PlotsPerRow;
    private const int RowSpacing = 4;
    private const int ParkPlotSpacing = 3;
    private const ulong InspectionArea = 10016;
    private const float InteractionDistanceSquared = 8 * 8;
    private const int WildSeedChancePercent = 20;

    internal static List<SavedFactoryNode> SaveParkPlots(SceneInterestManager player, TableAssetsLoader tables, LevelDataLoader levels)
    {
        const string scene = FieldCultivationMission.Map;
        if (player.CurrentScene != scene ||
            !player.Missions.IsQuestCompletedOrPassed(FieldCultivationMission.ClearFarms, tables.Missions) ||
            !tables.FactoryNodeDefinitions.TryGetValue(Plot, out var definition) ||
            definition.Building.Range is not { } range ||
            levels.GetScene(scene)?.InteractivesById.GetValueOrDefault(InspectionArea) is not { } area)
            return [];

        int x = (int)MathF.Round(area.Position.X) - 1;
        int z = (int)MathF.Round(area.Position.Z) - 1;
        var nodes = player.Inventory.FactoryNodes;
        var placements = Enumerable.Range(0, ParkPlotCount).Select(index =>
        {
            string key = index == 0 ? ParkPlot : $"{ParkPlot}_{index + 1}";
            var node = nodes.Find(n => n.SceneName == scene && n.TemplateId == Plot && n.InstKey == key);
            return (Key: key, Node: node, X: x - index % PlotsPerRow * ParkPlotSpacing, Z: z - index / PlotsPerRow * RowSpacing);
        }).ToList();
        var changes = placements.Where(p => p.Node == null || p.Node.GridX != p.X || p.Node.GridY != p.Z).ToList();
        if (changes.Count == 0) return [];

        // Check the full layout before moving any bed. Existing installations outside the garden stay in place.
        var gardenNodes = placements.Select(p => p.Node).OfType<SavedFactoryNode>().ToHashSet();
        var occupied = nodes.Where(n => n.SceneName == scene && n.InteractiveObjectId != 0 && !gardenNodes.Contains(n))
            .Select(n => (Node: n, Range: tables.GetFactoryNodeDefinition(n.TemplateId).Building.Range))
            .Where(n => n.Range != null)
            .Select(n => FactoryGeometry.Footprint(n.Node.GridX, n.Node.GridY, n.Node.Direction, n.Range!))
            .ToList();
        foreach (var placement in placements)
        {
            var footprint = FactoryGeometry.Footprint(placement.X, placement.Z, 0, range);
            if (occupied.Any(other => footprint.Left < other.Right && footprint.Right > other.Left &&
                footprint.Bottom < other.Top && footprint.Top > other.Bottom))
                return [];
        }

        var before = DiagnosticJson.Clone(player.ExportInventorySave());
        var changed = new List<SavedFactoryNode>(changes.Count);
        foreach (var placement in changes)
        {
            var node = placement.Node;
            if (node == null)
            {
                uint id = player.Inventory.AllocateFactoryNodeId();
                node = new SavedFactoryNode
                {
                    NodeId = id, NodeType = (int)definition.Kind, TemplateId = Plot, SceneName = scene, InstKey = placement.Key,
                    Width = range.Width, Height = range.Height,
                    InteractiveObjectId = 1_000_000UL + id, InteractiveTemplateId = definition.InteractiveTemplateId
                };
                nodes.Add(node);
            }

            node.GridX = placement.X;
            node.GridY = placement.Z;
            node.WorldPosition = new() { X = placement.X + 1, Y = 80.4f, Z = placement.Z + 1 };
            changed.Add(node);
        }

        if (PlayerSaveManager.TrySaveInventory(player.Uid, player.ExportInventorySave())) return changed;
        player.Inventory.LoadFromSave(before, tables);
        return [];
    }

    internal static async Task SyncNewPlotsAsync(SessionContext ctx)
    {
        var player = ctx.Interest;
        var added = SaveParkPlots(player, ctx.Tables, ctx.LevelData);
        if (added.Count == 0) return;

        foreach (var node in added)
            if (player.Visibility.DetachFactoryActor(node.InteractiveObjectId) is { } leave)
                await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        await ctx.NotifyAsync(CmdId.ScFactoryModifySoil, new ScFactoryModifySoil
        {
            Machines = added.Select(node => Project(node, ctx.Tables, now)).ToList()
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
        {
            Name = FactorySyncAndSimulationService.ClientBootstrapRegionName,
            Tms = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Nodes = added.Select(node => FactoryNodeBuilder.Build(node, ctx.Tables, inPower: false)).ToList()
        });
        foreach (var node in added)
            if (player.RevealFactoryInteractive(node) is { } enter)
                await ctx.NotifyAsync(CmdId.ScObjectEnterView, enter);
    }

    internal static ScdFactorySoilMachine Project(SavedFactoryNode node, TableAssetsLoader tables, long now) => new()
    {
        Region = FactorySyncAndSimulationService.ClientBootstrapRegionName,
        NodeId = node.NodeId, MachineId = node.TemplateId, UpdateTs = now,
        SeedItemId = node.Crop?.SeedItemId ?? string.Empty, CurrentProgress = Progress(node, tables, now)
    };

    private static long Progress(SavedFactoryNode node, TableAssetsLoader tables, long now)
    {
        if (node.Crop is not { } crop || tables.FactorySeeds.GetValueOrDefault(crop.SeedItemId) is not { GrowTotalProgress: > 0 } seed ||
            tables.FactorySoils.GetValueOrDefault(node.TemplateId) is not { GrowSpeed: > 0 } soil) return 0;
        long seconds = Math.Max(0, now - Math.Max(0, crop.PlantedAt));
        return seconds > seed.GrowTotalProgress / soil.GrowSpeed
            ? seed.GrowTotalProgress : seconds * soil.GrowSpeed;
    }

    internal static string? RollWildSeed(TableAssetsLoader tables, string doodadId)
    {
        if (!doodadId.StartsWith("picks_", StringComparison.Ordinal)) return null;
        int suffix = doodadId.LastIndexOf('_');
        if (suffix <= "picks_".Length) return null;
        string seedId = "item_plant_" + doodadId["picks_".Length..suffix] + "_seed" + doodadId[suffix..];
        return tables.FactorySeeds.ContainsKey(seedId) && DiagnosticExecution.NextRandom(0, 100) < WildSeedChancePercent
            ? seedId : null;
    }

    internal static Task PlantAsync(SessionContext ctx, byte[] body, CsHead head, ISessionEventDispatcher events)
    {
        var req = Serializer.Deserialize<CsFactorySoilPlant>(body.AsSpan());
        return ApplyAsync(ctx, head, req.Region, req.NodeId, CmdId.ScFactorySoilPlant, events, req.SeedItemId);
    }

    internal static Task CancelAsync(SessionContext ctx, byte[] body, CsHead head, ISessionEventDispatcher events)
    {
        var req = Serializer.Deserialize<CsFactorySoilCancel>(body.AsSpan());
        return ApplyAsync(ctx, head, req.Region, req.NodeId, CmdId.ScFactorySoilCancel, events);
    }

    internal static Task HarvestAsync(SessionContext ctx, byte[] body, CsHead head, ISessionEventDispatcher events)
    {
        var req = Serializer.Deserialize<CsFactorySoilHarvest>(body.AsSpan());
        return req.HarvestType is 1 or 2
            ? ApplyAsync(ctx, head, req.Region, req.NodeId, CmdId.ScFactorySoilHarvest, events)
            : ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Unknown harvest type.");
    }

    private static async Task ApplyAsync(SessionContext ctx, CsHead head, string wireRegion, uint nodeId, CmdId reply,
        ISessionEventDispatcher events, string seedItemId = "")
    {
        var player = ctx.Interest;
        var inventory = player.Inventory;
        var tables = ctx.Tables;
        string? region = tables.GetFactoryRegion(player.CurrentScene, ctx.LevelData.GetScene(player.CurrentScene));
        var node = inventory.FactoryNodes.Find(n => n.NodeId == nodeId && n.SceneName == player.CurrentScene);
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad || region == null ||
            wireRegion != region && wireRegion != FactorySyncAndSimulationService.ClientBootstrapRegionName ||
            node?.WorldPosition is not { } p || !tables.FactorySoils.ContainsKey(node.TemplateId) ||
            node.Disabled || !player.IsEntityVisible(node.InteractiveObjectId) ||
            !((p.X - player.Position.X) * (p.X - player.Position.X) + (p.Y - player.Position.Y) * (p.Y - player.Position.Y) +
              (p.Z - player.Position.Z) * (p.Z - player.Position.Z) <= InteractionDistanceSquared))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Soil plot is unavailable.");
            return;
        }

        long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var before = inventory.ExportSave();
        var previousCrop = node.Crop;
        if (reply == CmdId.ScFactorySoilPlant)
        {
            if (previousCrop != null || !tables.FactorySeeds.TryGetValue(seedItemId, out var seed) ||
                seed.GrowTotalProgress <= 0 || Yield(tables, seed).Count == 0)
            {
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "The plot needs an empty bed and a seed in the bag.");
                return;
            }
            var slot = inventory.BagGrids.FirstOrDefault(g => g.Value.Id == seedItemId && g.Value.Count > 0);
            if (slot.Value.Count == 0 || !inventory.TryConsumeBagGrid(slot.Key, 1, out _, out _, grids, removed))
            {
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "The seed is missing from the bag.");
                return;
            }
            node.Crop = new(seedItemId, now);
        }
        else
        {
            if (previousCrop == null)
            {
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "The plot is empty.");
                return;
            }
            if (reply == CmdId.ScFactorySoilHarvest)
            {
                if (tables.FactorySeeds.GetValueOrDefault(previousCrop.SeedItemId) is not { } seed ||
                    Progress(node, tables, now) < seed.GrowTotalProgress || Yield(tables, seed) is not { Count: > 0 } yield)
                {
                    await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "The crop has not matured.");
                    return;
                }
                foreach (var item in yield)
                    inventory.GrantToBagOrDepot(item.Id, item.Count, tables, stackables, instances, grids);
            }
            node.Crop = null;
        }

        if (!PlayerSaveManager.TrySaveInventory(player.Uid, inventory.ExportSave()))
        {
            node.Crop = previousCrop;
            inventory.LoadFromSave(before, tables);
            await ctx.SendErrorAsync(ErrCode.ErrUnknown, "The soil change could not be saved.");
            return;
        }

        if (grids.Count > 0 || removed.Count > 0 || stackables.Count > 0 || instances.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                inventory.BuildSyncModifyPacket(stackables, instances, bagGrids: grids, delBagGrids: removed));
        await NotifyAsync(ctx, node);
        switch (reply)
        {
            case CmdId.ScFactorySoilPlant:
                await ctx.SendAsync(reply, head.UpSeqId, new ScFactorySoilPlant());
                break;
            case CmdId.ScFactorySoilCancel:
                await ctx.SendAsync(reply, head.UpSeqId, new ScFactorySoilCancel());
                break;
            case CmdId.ScFactorySoilHarvest:
                await ctx.SendAsync(reply, head.UpSeqId, new ScFactorySoilHarvest());
                break;
        }
        if (reply != CmdId.ScFactorySoilCancel)
            await events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static List<RewardBundle> Yield(TableAssetsLoader tables, FactorySeedDef seed)
    {
        if (!seed.DoodadId.StartsWith("picks_plant_", StringComparison.Ordinal) ||
            !seed.DoodadId.Contains("_seed_", StringComparison.Ordinal)) return [];
        if (tables.Doodads.GetValueOrDefault(seed.DoodadId) is { BreakedDropRewardId.Length: > 0 } doodad &&
            tables.Rewards.TryGetValue(doodad.BreakedDropRewardId, out var authored))
            return authored.ItemBundles;
        string plant = seed.DoodadId["picks_plant_".Length..].Replace("_seed_", "_", StringComparison.Ordinal);
        return tables.ResolveDoodadBundles("picks_" + plant);
    }

    private static Task NotifyAsync(SessionContext ctx, SavedFactoryNode node) =>
        ctx.NotifyAsync(CmdId.ScFactoryModifySoil, new ScFactoryModifySoil
        {
            Machines = [Project(node, ctx.Tables, DiagnosticExecution.UtcNow.ToUnixTimeSeconds())]
        });
}
