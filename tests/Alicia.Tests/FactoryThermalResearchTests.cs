using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    [Fact]
    public async Task ThermalFuelUpdatesResearchAndUnlocksTheAuthoredBaseExpansion()
    {
        const string scene = "map01_lv001", ore = "item_originium_ore", quartz = "item_quartz_sand";
        const string expansion = "tech_tundra_2_field_1", bus = "tech_tundra_3_bus_1";
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var input = inventory.ExportSave();
        input.BagGrids = [new() { GridIndex = 0, Id = ore, Count = 2 }, new() { GridIndex = 1, Id = quartz, Count = 1 }];
        inventory.LoadFromSave(input, f.Tables);
        var hub = inventory.FactoryNodes.Single(n => n.RepairId == "repair_sp_hub_1_1");
        inventory.FactoryRepairedBuildings[hub.RepairId] = hub.NodeId;
        var pole = new SavedFactoryNode { NodeId = 18, TemplateId = "power_pole_1", SceneName = scene, GridX = 30, GridY = -28, Direction = 1 };
        var burner = new SavedFactoryNode { NodeId = 47, TemplateId = "power_station_1", SceneName = scene, GridX = 34, GridY = -24 };
        var link = new SavedFactoryConnection { Index = 7, SceneName = scene, Ports = [new() { Id = hub.NodeId }, new() { Id = pole.NodeId }] };
        inventory.FactoryNodes.AddRange([pole, burner]);
        inventory.FactoryConnections.Add(link);

        var research = f.Tables.FactoryTechNodes[expansion];
        string previousLayer = f.Tables.FactoryTechPreviousLayers[research.Layer];
        inventory.UnlockedTechnologies.UnionWith(f.Tables.FactoryTechNodes.Values.Where(n => n.Layer == previousLayer).Select(n => n.TechId));
        inventory.UnlockedTechnologies.UnionWith(research.PreNode);
        inventory.FactoryItems["item_glass_cmpt"] = 51;
        Assert.Equal(100, Research(expansion).Values.Values.Single());
        Assert.False(Research(expansion).Flags.Values.Single());
        var unlock = new CsFactorySttUnlockNode { NodeId = expansion };
        Assert.Empty(Read<ScFactoryModifyStt>(Assert.Single(await Send(unlock, CmdId.CsFactorySttUnlockNode, 1)).Body).Nodes);

        var wire = FactoryNodeBuilder.Build(burner, f.Tables, true);
        var cache = wire.Components.Single(c => c.ComponentId == wire.ComponentPos[41]).Cache!;
        Assert.Equal([0, 1], cache.Ports.Select(p => p.Index));
        Assert.True(Assert.Single(wire.Components, c => c.BurnPower != null).BurnPower!.InPower);
        var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var time = new DiagnosticExecution(step);
        var insert = new CsFactoryOp { OpType = 11, MoveItemBagToCache = new() { ComponentId = wire.ComponentPos[41], GridIndex = 1 } };
        Assert.NotEqual(0, Read<ScFactoryOpRet>(Assert.Single(await Send(insert, CmdId.CsFactoryOp, 2)).Body).RetCode);
        Assert.Equal(1, inventory.GetBagCount(quartz));
        insert.MoveItemBagToCache.GridIndex = 0;
        var inserted = await Send(insert, CmdId.CsFactoryOp, 3);
        Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(inserted, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body).RetCode);
        Assert.Equal(2, burner.Machine!.Buffers[41][ore]);

        inventory.FactoryConnections.Remove(link);
        await Tick(1, 4);
        Assert.Empty(burner.CurrentBurnItemId);
        Assert.Equal(2, burner.Machine.Buffers[41][ore]);
        inventory.FactoryConnections.Add(link);
        var ignited = await Tick(1, 5);
        Assert.Equal(52_500, burner.RemainingBurnProgress);
        Assert.Equal(1, burner.Machine.Buffers[41][ore]);
        var power = Assert.Single(ignited.Where(f => f.Head.MsgId == (int)CmdId.ScFactoryHs)
            .Select(f => Read<ScFactoryHs>(f.Body)), h => h.Blackboard?.Power != null);
        Assert.Equal(200, power.Blackboard!.Power!.PowerGenLastSec);
        var feedback = Assert.Single(power.FbList, entry => entry.ComponentId == wire.ComponentPos[21]).BurnPower!;
        Assert.Equal(64_800, feedback.ProgressDecrPerMs);
        Assert.Equal(453_600_000, feedback.CurrentLeastProgress);
        var published = Read<ScFactoryModifyStt>(Assert.Single(ignited, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyStt).Body);
        Assert.True(published.Nodes.Single(n => n.Id == expansion).Flags.Values.Single());
        Assert.False(published.Nodes.Single(n => n.Id == bus).Flags.Values.Single());

        var paid = await Send(unlock, CmdId.CsFactorySttUnlockNode, 6);
        var expanded = Read<ScFactoryModifyRegionScene>(Assert.Single(paid, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionScene).Body);
        Assert.Equal(2, expanded.Level);
        Assert.Equal(48, Assert.Single(expanded.MainMesh).W);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Equal(1, saved.FactoryItems["item_glass_cmpt"]);
        Assert.Equal(52_500, saved.FactoryNodes.Single(n => n.NodeId == 47).RemainingBurnProgress);
        Assert.Contains(expansion, saved.UnlockedTechnologies!);
        Assert.Equal(2, FactoryTechnology.RegionLevel(inventory, f.Tables, scene));

        await Tick(7, 7);
        Assert.Equal(60_000, burner.RemainingBurnProgress);
        Assert.Empty(burner.Machine.Buffers[41]);
        var spent = await Tick(8, 8);
        Assert.Equal(0, burner.RemainingBurnProgress);
        Assert.Empty(burner.CurrentBurnItemId);
        Assert.Contains(spent.Where(f => f.Head.MsgId == (int)CmdId.ScFactoryHs).Select(f => Read<ScFactoryHs>(f.Body)),
            h => h.Blackboard?.Power?.PowerGenLastSec == 100);
        Assert.False(Research(expansion).Flags.Values.Single());
        Assert.Equal(1, Research(expansion).State);
        await Send(unlock, CmdId.CsFactorySttUnlockNode, 9);
        Assert.Equal(1, inventory.GetTotalCount("item_glass_cmpt"));

        ScdFactorySttNode Research(string id) => FactoryTechnology.Project(inventory, f.Tables).Nodes.Single(n => n.Id == id);
        Task<List<(CsHead Head, byte[] Body)>> Send(object request, CmdId cmd, ulong seq) => f.Send(request, (int)cmd, seq);
        Task<List<(CsHead Head, byte[] Body)>> Tick(int seconds, ulong seq)
        {
            step.UtcTime = step.UtcTime.AddSeconds(seconds);
            return Send(new CsPing(), CmdId.CsPing, seq);
        }
    }
}
