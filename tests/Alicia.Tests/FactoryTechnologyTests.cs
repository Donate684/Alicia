using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    private const string BasicTech = "tech_tundra_1_basic_1";
    private const string TechQuest = "mission_mai_e1m9_q#d0d92a";

    [Fact]
    public async Task AdvancedMiningResearch_AcceptsMissionAfterTheCommittedTechnologyReply()
    {
        const string tech = "tech_tundra_2_miner_2";
        const string mission = "mission_fac_e2m2";
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var definition = f.Tables.FactoryTechNodes[tech];
        string previousLayer = f.Tables.FactoryTechPreviousLayers[definition.Layer];
        inventory.UnlockedTechnologies.UnionWith(f.Tables.FactoryTechNodes.Values
            .Where(n => n.Layer == previousLayer).Select(n => n.TechId).Concat(definition.PreNode));
        inventory.FactoryItems["item_glass_cmpt"] = 10;
        var request = new CsFactorySttUnlockNode { NodeId = tech };

        var frames = await f.Send(request, (int)Alicia.Core.Network.CmdId.CsFactorySttUnlockNode, 900);
        int acknowledgement = frames.FindIndex(f => f.Head.MsgId == 204 && f.Head.UpSeqId == 900);
        int acceptedAt = frames.FindIndex(f => f.Head.MsgId == 112 &&
            Read<ScMissionStateUpdate>(f.Body) is { MissionId: mission, MissionState: 2 });
        Assert.True(acknowledgement >= 0 && acceptedAt > acknowledgement);
        Assert.Contains(PlayerSaveManager.LoadInventory(f.Interest.Uid).UnlockedTechnologies!, id => id == tech);
        Assert.Contains(PlayerSaveManager.LoadMissions(f.Interest.Uid).Missions, m => m.MissionId == mission && m.MissionState == 2);
        Assert.DoesNotContain(await f.Send(request, (int)Alicia.Core.Network.CmdId.CsFactorySttUnlockNode, 901),
            f => f.Head.MsgId == 112 && Read<ScMissionStateUpdate>(f.Body).MissionId == mission);
    }

    [Fact]
    public async Task AssemblyResearchCommitsStationLevelAndCostsTogether()
    {
        const string tech = "tech_tundra_2_proc_1", cost = "item_glass_cmpt";
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var request = new CsFactorySttUnlockNode { NodeId = tech };
        inventory.FactoryItems[cost] = 30;
        Assert.Single(await f.Send(request, 211, 91));
        Assert.Equal(1, f.Node.Processor!.Level);
        Assert.Equal(30, inventory.FactoryItems[cost]);

        var definition = f.Tables.FactoryTechNodes[tech];
        string layer = f.Tables.FactoryTechPreviousLayers[definition.Layer];
        inventory.UnlockedTechnologies.UnionWith(f.Tables.FactoryTechNodes.Values
            .Where(n => n.Layer == layer).Select(n => n.TechId).Concat(definition.PreNode));
        var blocked = Path.Combine(f.Root, "blocked-assembly");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Empty(Read<ScFactoryModifyStt>(Assert.Single(await f.Send(request, 211, 92)).Body).Nodes);
        Assert.DoesNotContain(tech, inventory.UnlockedTechnologies);
        Assert.Equal(1, f.Node.Processor!.Level);
        Assert.Equal(30, inventory.FactoryItems[cost]);

        var frames = await f.Send(request, 211, 93);
        var machine = Assert.Single(Read<ScFactoryModifyProcessor>(Assert.Single(frames, f => f.Head.MsgId == 217).Body).Machines);
        Assert.Equal(f.Node.NodeId, machine.NodeId);
        Assert.Equal(2, machine.BuildingLevel);
        Assert.Equal(1, Assert.Single(Read<ScFactoryModifyStt>(Assert.Single(frames, f => f.Head.MsgId == 204).Body).Nodes).State);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Contains(tech, saved.UnlockedTechnologies!);
        Assert.Equal(5, saved.FactoryItems[cost]);
        Assert.Equal(2, saved.FactoryNodes.Single(n => n.NodeId == machine.NodeId).Processor!.Level);
        inventory.LoadFromSave(saved, f.Tables);
        Assert.Equal(2, Assert.Single(inventory.BuildFactorySyncPacket(f.Tables).Processor!.Machines).BuildingLevel);
        Assert.DoesNotContain(await f.Send(request, 211, 94), f => f.Head.MsgId is 101 or 217);
        Assert.Equal(5, inventory.FactoryItems[cost]);
    }

    [Fact]
    public async Task SmartManufacturingResearchChargesBottlesAndGrantsOneStation()
    {
        const string tech = "tech_tundra_2_mfg_1", cost = "item_bottled_rec_hp_1", station = "item_port_sp_mfg_sta_1";
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var request = new CsFactorySttUnlockNode { NodeId = tech };
        inventory.FactoryItems[cost] = 50;
        Assert.Empty(Read<ScFactoryModifyStt>(Assert.Single(await f.Send(request, 211, 351)).Body).Nodes);
        Assert.Equal(50, inventory.FactoryItems[cost]);

        var definition = f.Tables.FactoryTechNodes[tech];
        string prerequisiteLayer = f.Tables.FactoryTechPreviousLayers[definition.Layer];
        inventory.UnlockedTechnologies.UnionWith(f.Tables.FactoryTechNodes.Values
            .Where(node => node.Layer == prerequisiteLayer).Select(node => node.TechId).Concat(definition.PreNode));
        var blocked = Path.Combine(f.Root, "blocked-manufacturing");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Empty(Read<ScFactoryModifyStt>(Assert.Single(await f.Send(request, 211, 352)).Body).Nodes);
        Assert.Equal(50, inventory.FactoryItems[cost]);
        Assert.Equal(0, inventory.GetTotalCount(station));

        var frames = await f.Send(request, 211, 353);
        var ack = Assert.Single(frames, frame => frame.Head.MsgId == 204);
        Assert.Equal(353UL, ack.Head.UpSeqId);
        Assert.Equal(1, Assert.Single(Read<ScFactoryModifyStt>(ack.Body).Nodes).State);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        inventory.LoadFromSave(saved, f.Tables);
        Assert.Contains(tech, inventory.UnlockedTechnologies);
        Assert.Equal(0, inventory.GetTotalCount(cost));
        Assert.Equal(1, inventory.GetTotalCount(station));
        Assert.DoesNotContain(await f.Send(request, 211, 354), frame => frame.Head.MsgId == 101);
        Assert.Equal(1, inventory.GetTotalCount(station));
    }

    [Fact]
    public async Task CapturedManufacturingPlacementRegistersStationForPanelAndReconnect()
    {
        using var f = new Fixture();
        const string item = "item_port_sp_mfg_sta_1", template = "sp_mfg_sta_1";
        f.Interest.Inventory.FactoryItems[item] = 1;
        var request = Convert.FromHexString(
            "0A104348414E4E4C455F4255494C44494E4710015A460A0C73705F6D66675F7374615F31120D083A10DAFFFFFFFFFFFFFFFF011803220B6D617030315F6C763030312A180A0F0D5C4F8C4315EF6CE6421D8F82C143120515FFFFB342");
        var frames = await f.Send(request, 203, 69);
        var reply = Read<ScFactoryOpRet>(Assert.Single(frames, frame => frame.Head.MsgId == 223).Body);
        Assert.Equal("", reply.ErrMessage);
        uint id = reply.Place!.NodeId;
        var node = Assert.Single(Read<ScFactoryModifyRegionNodes>(Assert.Single(frames, frame => frame.Head.MsgId == 213).Body).Nodes);
        Assert.Equal(id, node.NodeId);
        Assert.Equal((int)FactoryNodeKind.Special, node.NodeType);
        var live = Assert.Single(Read<ScFactoryModifyManufacture>(Assert.Single(frames, frame => frame.Head.MsgId == 207).Body).Machines);
        Assert.Equal(id, live.NodeId);
        Assert.Equal(template, live.MachineId);
        Assert.Equal(1, live.BuildingLevel);
        Assert.DoesNotContain(frames, frame => frame.Head.MsgId == 210);

        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        f.Interest.Inventory.LoadFromSave(saved, f.Tables);
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(item));
        var restored = Assert.Single(f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).Manufacture!.Machines);
        Assert.Equal((live.Region, id, template, 1), (restored.Region, restored.NodeId, restored.MachineId, restored.BuildingLevel));
        frames = await f.Send(new CsFactoryOp { OpType = 3, Dismantle = new() { NodeId = id } }, 203, 70);
        var removal = Read<ScFactoryModifyManufacture>(Assert.Single(frames, frame => frame.Head.MsgId == 207).Body);
        Assert.Equal(id, Assert.Single(removal.DelList).NodeId);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(item));
    }

    [Fact]
    public async Task ManufacturingReservesAuthoredMaterialsThenCollectsAndRefundsAfterReconnect()
    {
        using var f = new Fixture();
        const string formulaId = "mfg_exp_1", material = "item_crystal_powder", output = "item_expcard_1";
        const uint stationId = 101;
        var inventory = f.Interest.Inventory;
        inventory.FactoryNodes.Add(new()
        {
            NodeId = stationId, NodeType = (int)FactoryNodeKind.Special, TemplateId = "sp_mfg_sta_1",
            SceneName = f.Interest.CurrentScene
        });
        inventory.FactoryItems[material] = 60;
        var request = new CsFactoryManufactureRequest { Region = "test01", NodeId = stationId, FormulaId = formulaId, Count = 3 };
        var epoch = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);
        IReadOnlyList<(CsHead Head, byte[] Body)> frames;
        using (new DiagnosticExecution(new DiagnosticStep { UtcTime = epoch }))
            frames = await f.Send(request, 220, 401);
        Assert.Equal(401UL, Assert.Single(frames, f => f.Head.MsgId == 232).Head.UpSeqId);
        var running = Assert.Single(Read<ScFactoryModifyManufacture>(Assert.Single(frames, f => f.Head.MsgId == 207).Body).Machines);
        Assert.Equal((formulaId, 3, 0), (running.Formula, running.LeastMulti, running.CurrentSaved));
        Assert.Equal(15, inventory.GetTotalCount(material));
        Assert.Equal(0, inventory.GetTotalCount(output));
        Assert.Equal(epoch.ToUnixTimeSeconds(), running.UpdateTs);
        Assert.True(running.CurrentSpeed > 0);

        inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        long duration = f.Tables.ManufactureCrafts[formulaId].TotalProgress / running.CurrentSpeed;
        using (new DiagnosticExecution(new DiagnosticStep { UtcTime = epoch.AddSeconds(duration) }))
        {
            var restored = Assert.Single(inventory.BuildFactorySyncPacket(f.Tables).Manufacture!.Machines);
            Assert.Equal((2, 1), (restored.LeastMulti, restored.CurrentSaved));
            var blocked = Path.Combine(f.Root, "blocked-manufacturing-settle");
            File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.DoesNotContain(await f.Send(request, 221, 402), f => f.Head.MsgId == 233);
            Assert.Equal(0, inventory.GetTotalCount(output));

            frames = await f.Send(request, 221, 403);
            Assert.Equal(1, Read<ScFactoryManufactureSettle>(Assert.Single(frames, f => f.Head.MsgId == 233).Body).SettleCount);
            Assert.Equal(1, inventory.GetTotalCount(output));
            frames = await f.Send(request, 221, 404);
            Assert.Equal(0, Read<ScFactoryManufactureSettle>(Assert.Single(frames, f => f.Head.MsgId == 233).Body).SettleCount);
            await f.Send(request, 226, 405);
        }
        inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        Assert.Equal(45, inventory.GetTotalCount(material));
        Assert.Equal(1, inventory.GetTotalCount(output));
        Assert.Null(inventory.FactoryNodes.Single(n => n.NodeId == stationId).Manufacture);
    }

    [Fact]
    public async Task AdministratorDiscountMatchesClientAndReservedCosts()
    {
        using var f = new Fixture();
        f.Interest.IsAuthenticated = true;
        f.Interest.PendingTeleportOnSceneLoad = false;
        const string material = "item_crystal_powder";
        const string endmin = "chr_0003_endmin";
        var inventory = f.Interest.Inventory;
        var station = new SavedFactoryNode
        {
            NodeId = 101, TemplateId = "sp_mfg_sta_1", SceneName = f.Interest.CurrentScene
        };
        inventory.FactoryNodes.Add(station);
        var request = new CsFactoryManufactureRequest
        {
            Region = "test01", NodeId = station.NodeId, FormulaId = "mfg_exp_1", Count = 1
        };
        inventory.FactoryItems[material] = 13;
        Assert.DoesNotContain(await f.Send(request, 220, 410), frame => frame.Head.MsgId == 232);
        Assert.Equal(13, inventory.GetTotalCount(material));

        var frames = await f.Send(new CsFactoryCharacterWorkPunchIn
        {
            Region = request.Region, NodeId = station.NodeId, CharIdSequence = [endmin]
        }, 234, 411);
        var update = Assert.Single(Read<ScFactoryModifyManufacture>(Assert.Single(frames, f => f.Head.MsgId == 207).Body).Machines);
        Assert.Equal(-0.15, update.CostDeltaScale);
        inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        Assert.Equal(-0.15, Assert.Single(inventory.BuildFactorySyncPacket(f.Tables, f.Interest).Manufacture!.Machines).CostDeltaScale);
        frames = await f.Send(request, 220, 412);
        Assert.Contains(frames, f => f.Head.MsgId == 232);
        Assert.Equal(0, inventory.GetTotalCount(material));

        frames = await f.Send(new CsFactoryCharacterWorkPunchOut { CharIdList = [endmin] }, 235, 413);
        update = Assert.Single(Read<ScFactoryModifyManufacture>(Assert.Single(frames, f => f.Head.MsgId == 207).Body).Machines);
        Assert.Equal(-0.15, update.CurrentRoundCostDeltaScale);
        frames = await f.Send(request, 226, 414);
        update = Assert.Single(Read<ScFactoryModifyManufacture>(Assert.Single(frames, f => f.Head.MsgId == 207).Body).Machines);
        Assert.Equal(0, update.CostDeltaScale);
        Assert.Equal(13, inventory.GetTotalCount(material));
    }

    [Fact]
    public async Task WindingResearchUnlocksRelayRecipeForNewAndExistingProfiles()
    {
        using var f = new Fixture();
        const string tech = "tech_tundra_1_winder_1", relay = "item_port_power_pole_2";
        const string coil = "item_glass_coil", formula = "power_pole_2";
        var inventory = f.Interest.Inventory;
        inventory.FactoryItems[coil] = 20;
        var craft = new CsFactoryWorkshopMake { FormulaId = formula, Multi = 1 };
        var frames = await f.Send(craft, 210, 421);
        Assert.False(Read<ScFactoryCommonRet>(Assert.Single(frames, f => f.Head.MsgId == 230).Body).Success);
        Assert.Equal(20, inventory.GetTotalCount(coil));

        var definition = f.Tables.FactoryTechNodes[tech];
        var previousLayer = f.Tables.FactoryTechPreviousLayers[definition.Layer];
        inventory.UnlockedTechnologies.UnionWith(f.Tables.FactoryTechNodes.Values
            .Where(n => n.Layer == previousLayer).Select(n => n.TechId).Concat(definition.PreNode));
        foreach (var cost in definition.CostItems) inventory.FactoryItems[cost.Id] = cost.Count;
        frames = await f.Send(new CsFactorySttUnlockNode { NodeId = tech }, 211, 422);
        Assert.Contains(formula, Read<ScFactoryModifyFormulaMan>(Assert.Single(frames, f => f.Head.MsgId == 205).Body).NewUnlocked);
        Assert.Equal(10, inventory.GetTotalCount(relay));

        var older = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        older.UnlockedFormulas.Remove(formula);
        inventory.LoadFromSave(older, f.Tables);
        Assert.Contains(formula, inventory.UnlockOwnedBlueprintFormulas(f.Tables));
        Assert.DoesNotContain(formula, inventory.UnlockOwnedBlueprintFormulas(f.Tables));
        Assert.Contains(formula, inventory.BuildFactorySyncPacket(f.Tables).FormulaMan!.Unlocked);
        Assert.Equal(10, inventory.GetTotalCount(relay));
        frames = await f.Send(craft, 210, 423);
        Assert.True(Read<ScFactoryCommonRet>(Assert.Single(frames, f => f.Head.MsgId == 230).Body).Success);
        Assert.Equal(11, inventory.GetTotalCount(relay));
        Assert.Equal(0, inventory.GetTotalCount(coil));
    }

    [Fact]
    public async Task CapturedTravelPolePlacementCommitsActorAndNativeComponent()
    {
        using var f = new Fixture();
        const string item = "item_port_travel_pole_1";
        f.Interest.Inventory.FactoryItems[item] = 1;
        var request = Convert.FromHexString(
            "0A104348414E4E4C455F4255494C44494E4710015A3E0A0D74726176656C5F706F6C655F311204081F10091803220B6D617030315F6C763030312A180A0F0D5C8F9943150FCCE6421D8FC2AA43120515FFFFB342");
        var frames = await f.Send(request, 203, 141);
        var ack = Read<ScFactoryOpRet>(Assert.Single(frames, frame => frame.Head.MsgId == 223).Body);
        Assert.Equal(0, ack.RetCode);
        uint id = ack.Place!.NodeId;
        var placed = Read<ScFactoryModifyRegionNodes>(Assert.Single(frames, frame => frame.Head.MsgId == 213).Body).Nodes.Single();
        Assert.Equal(id, placed.NodeId);
        Assert.Equal(15, placed.NodeType);
        var component = Assert.Single(placed.Components);
        Assert.Equal(placed.ComponentPos[28], component.ComponentId);
        Assert.Equal(23, component.ComponentType);
        Assert.Equal(5, component.TravelPole!.PowerCost);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        var node = Assert.Single(saved.FactoryNodes, n => n.NodeId == id);
        Assert.Equal("int_fac_travel_pole_1", node.InteractiveTemplateId);
        Assert.Equal(node.InteractiveObjectId, placed.InteractiveObject!.ObjectId);
        Assert.Equal((31, 9, 3), (node.GridX, node.GridY, node.Direction));
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(item));
    }

    [Fact]
    public async Task CapturedMedicalTowerPlacementCommitsActorAndNativeComponent()
    {
        using var f = new Fixture();
        const string item = "item_port_medic_1";
        f.Interest.Inventory.FactoryItems[item] = 2;
        var request = Convert.FromHexString(
            "0A104348414E4E4C455F4255494C44494E4710015A410A076D656469635F31120D082510DDFFFFFFFFFFFFFFFF011802220B6D617030315F6C763030312A180A0F0D5C8F964315EF6CE6421D8FC2C1431205159B122837");
        var frames = await f.Send(request, 203, 65);
        var ack = Read<ScFactoryOpRet>(Assert.Single(frames, frame => frame.Head.MsgId == 223).Body);
        Assert.Equal("", ack.ErrMessage);
        uint id = ack.Place!.NodeId;
        var placed = Read<ScFactoryModifyRegionNodes>(Assert.Single(frames, frame => frame.Head.MsgId == 213).Body).Nodes.Single();
        Assert.Equal(id, placed.NodeId);
        Assert.Equal(14, placed.NodeType);
        var component = Assert.Single(placed.Components);
        Assert.Equal(placed.ComponentPos[25], component.ComponentId);
        Assert.Equal(20, component.ComponentType);
        Assert.Equal(5, component.HealTower!.PowerCost);
        Assert.False(component.HealTower.InPower);

        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        var node = Assert.Single(saved.FactoryNodes, n => n.NodeId == id);
        Assert.Equal("int_fac_medic_1", node.InteractiveTemplateId);
        Assert.Equal(node.InteractiveObjectId, placed.InteractiveObject!.ObjectId);
        Assert.Equal((37, -35, 2), (node.GridX, node.GridY, node.Direction));
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(item));

        var hub = new SavedFactoryNode { NodeId = 1, TemplateId = "sp_hub_1", SceneName = node.SceneName };
        var pole = new SavedFactoryNode
        {
            NodeId = id + 1, TemplateId = "power_pole_1", SceneName = node.SceneName,
            GridX = node.GridX + 4, GridY = node.GridY
        };
        var connection = new SavedFactoryConnection
        {
            SceneName = node.SceneName, Ports = [new() { Id = hub.NodeId }, new() { Id = pole.NodeId }]
        };
        var power = FactoryPowerGraph.Evaluate([hub, node, pole], [connection], f.Tables);
        Assert.Contains(id, power.PoweredNodes);
        Assert.Equal(5, power.Consumption);
    }

    [Fact]
    public async Task MedicalTowerChargesOnlyWithPowerAndPreservesPartialCharge()
    {
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var hub = inventory.FactoryNodes.Single(n => n.NodeId == 1);
        uint id = inventory.AllocateFactoryNodeId();
        var tower = new SavedFactoryNode
        {
            NodeId = id, TemplateId = "medic_1", SceneName = hub.SceneName, GridX = 37, GridY = -35
        };
        var pole = new SavedFactoryNode
        {
            NodeId = inventory.AllocateFactoryNodeId(), TemplateId = "power_pole_1", SceneName = hub.SceneName,
            GridX = 41, GridY = -35
        };
        inventory.FactoryNodes.AddRange([tower, pole]);
        var powerLink = new SavedFactoryConnection
        {
            SceneName = hub.SceneName, Ports = [new() { Id = hub.NodeId }, new() { Id = pole.NodeId }]
        };
        inventory.FactoryConnections.Add(powerLink);
        Assert.True(PlayerSaveManager.TrySaveInventory(f.Interest.Uid, f.Interest.ExportInventorySave()));

        var clock = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var execution = new DiagnosticExecution(clock);
        await Advance(0);
        await Advance(5);
        var feedback = await Focus();
        Assert.Equal(0, feedback.CurrentPoint);
        Assert.Equal(feedback.ProgressIncrPerMs * 5000, feedback.CurrentProgress);
        Assert.True(feedback.ProgressIncrPerMs > 0);

        inventory.FactoryConnections.Remove(powerLink);
        await Advance(20);
        Assert.Equal(300, tower.HealChargeFrames);
        Assert.Equal(0, (await Focus()).ProgressIncrPerMs);

        inventory.FactoryConnections.Add(powerLink);
        await Advance(5);
        Assert.Equal(1, (await Focus()).CurrentPoint);
        Assert.True(PlayerSaveManager.FlushPassiveUpdates(f.Interest.Uid));
        Assert.Equal(600, PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes.Single(n => n.NodeId == id).HealChargeFrames);

        await Advance(600);
        feedback = await Focus();
        Assert.Equal(50, feedback.CurrentPoint);
        Assert.Equal(0, feedback.CurrentProgress);
        Assert.Equal(0, feedback.ProgressIncrPerMs);

        async Task Advance(int seconds)
        {
            clock.UtcTime = clock.UtcTime.AddSeconds(seconds);
            Assert.True(await f.Server.FactorySync.AdvanceFactoryAsync(
                f.Server.CreateContext(Stream.Null, f.Interest, CancellationToken.None), deferSave: true));
        }

        async Task<ScdFactoryHsFbHealTower> Focus()
        {
            var frames = await f.Send(new CsFactoryHsFb { Name = "test01", NodeIdList = [id] }, 202, 680);
            return Assert.Single(Read<ScFactoryHs>(Assert.Single(frames, frame => frame.Head.MsgId == 221).Body).FbList).HealTower!;
        }
    }

    [Fact]
    public async Task CapturedMedicalTowerUsesSpendAuthoredPointsAndAcknowledgeWithoutDoubleSpend()
    {
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        var hub = inventory.FactoryNodes.Single(n => n.NodeId == 1);
        var tower = new SavedFactoryNode
        {
            NodeId = 57, TemplateId = "medic_1", SceneName = hub.SceneName,
            GridX = 37, GridY = -36, Width = 3, Height = 3,
            WorldPosition = new() { X = 301.12f, Y = 115.21f, Z = 388.52f }, HealChargeFrames = 2450
        };
        var pole = new SavedFactoryNode
        {
            NodeId = 58, TemplateId = "power_pole_1", SceneName = hub.SceneName, GridX = 41, GridY = -36
        };
        inventory.FactoryNodes.AddRange([tower, pole]);
        inventory.FactoryConnections.Add(new()
        {
            SceneName = hub.SceneName, Ports = [new() { Id = hub.NodeId }, new() { Id = pole.NodeId }]
        });
        var request = Convert.FromHexString("0A104348414E4E4C455F4255494C44494E471013EA010508C52C1001");
        using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) });

        Assert.NotEqual(0, (await Use(227)).RetCode);
        Assert.Equal(2450, tower.HealChargeFrames);
        f.Interest.Position = new(299.752f, 115.23f, 380.973f);
        string blocked = Path.Combine(f.Root, "blocked-heal");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.NotEqual(0, (await Use(228)).RetCode);
        Assert.Equal(2450, tower.HealChargeFrames);

        Assert.Equal(1U, (await Use(228)).UseHealTowerPoint!.UsedCount);
        Assert.Equal(1850, tower.HealChargeFrames);
        Assert.Equal(1U, (await Use(228)).UseHealTowerPoint!.UsedCount);
        request[^1] = 2;
        Assert.Equal(2U, (await Use(229)).UseHealTowerPoint!.UsedCount);
        Assert.Equal(2U, (await Use(229)).UseHealTowerPoint!.UsedCount);
        Assert.NotEqual(0, (await Use(230)).RetCode);
        Assert.Equal(650, tower.HealChargeFrames);
        Assert.Equal(650, PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes.Single(n => n.NodeId == 57).HealChargeFrames);

        async Task<ScFactoryOpRet> Use(ulong sequence)
        {
            var frames = await f.Send(request, 203, sequence);
            var frame = Assert.Single(frames, frame => frame.Head.MsgId == 223);
            Assert.Equal(sequence, frame.Head.UpSeqId);
            return Read<ScFactoryOpRet>(frame.Body);
        }
    }

    private static void PlaceTechRigs(InventoryManager inventory)
    {
        inventory.FactoryNodes.Add(new() { NodeId = 19, TemplateId = "miner_1", SceneName = "map01_lv001", GridX = -72, GridY = 68 });
        inventory.FactoryNodes.Add(new() { NodeId = 21, TemplateId = "miner_1", SceneName = "map01_lv001", GridX = -85, GridY = 60 });
    }

    [Fact]
    public void TechnologyObjectives_CountDistinctCompositeLeaves_AndResumeFromPersistedUnlocks()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var quest = tables.Missions.Get("mission_mai_e1m9")!.Quests.Single(q => q.QuestId == TechQuest);
        quest.Objectives.Clear();
        quest.Objectives.Add(new() { Condition = new() { Type = "CombineCondition", ConditionId = "156725d3", PropertyKey = "and",
            SubConditions = [new() { Type = "CheckUnlockTech", ConditionId = "first", PropertyKey = BasicTech },
                new() { Type = "CheckUnlockTech", ConditionId = "second", PropertyKey = "tech_tundra_1_winder_1" }] } });
        var manager = new MissionManager(); manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", TechQuest), tables.Missions);
        var inventory = new InventoryManager(); inventory.UnlockedTechnologies.Add(BasicTech);
        manager.EvaluateItemConditions(inventory, tables.Missions, null);
        Assert.True(manager.IsQuestProcessing(TechQuest));
        Assert.False(manager.EvaluateItemConditions(inventory, tables.Missions, null).HasAnyChange);
        manager.LoadFromSave(manager.ExportSave(), tables.Missions);
        inventory.UnlockedTechnologies.Add("tech_tundra_1_winder_1");
        var result = manager.EvaluateItemConditions(inventory, tables.Missions, null);
        Assert.Contains(result.StateUpdates, q => q.QuestId == TechQuest && q.QuestState == 3);
    }

    [Fact]
    public async Task TechnologyDismantle_PublishesReducedRequirementBeforeNextResearchAttempt()
    {
        using var f = new Fixture(); PlaceTechRigs(f.Interest.Inventory);
        f.Interest.Inventory.FactoryItems["item_crystal_powder"] = 26;
        var frames = await f.Send(new CsFactoryOp { OpType = 3, Name = "test01", Index = "tech-test",
            Dismantle = new() { NodeId = 21, SceneName = "map01_lv001" } }, 203, 830);
        var criteria = Read<ScFactoryModifyStt>(frames.Single(frame => frame.Head.MsgId == 204).Body).Nodes.Single(n => n.Id == BasicTech);
        Assert.Equal(1, criteria.Values.Values.Single()); Assert.False(criteria.Flags.Values.Single());
        Assert.DoesNotContain(f.Interest.Inventory.FactoryNodes, n => n.NodeId == 21);
        Assert.Empty(Read<ScFactoryModifyStt>(Assert.Single(await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 831)).Body).Nodes);
        Assert.Equal(26, f.Interest.Inventory.GetTotalCount("item_crystal_powder"));
    }

    [Fact]
    public void TechnologyCriteria_UseActualPlacedRigs_AcrossReloadAndRemoval_UnknownPredicatesStayClosed()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        Assert.Equal(32, inventory.BuildFactorySyncPacket(tables).Stt!.Nodes.Count);
        Assert.False(Basic().Flags.Values.Single());
        PlaceTechRigs(inventory);
        Assert.Equal(2, Basic().Values.Values.Single()); Assert.True(Basic().Flags.Values.Single());
        inventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Equal(2, Basic().Values.Values.Single());
        inventory.FactoryNodes.RemoveAll(n => n.NodeId == 21);
        Assert.Equal(1, Basic().Values.Values.Single()); Assert.False(Basic().Flags.Values.Single());
        inventory.FactoryNodes.Add(new() { NodeId = 22, TemplateId = "miner_1", SceneName = "unknown" });
        inventory.FactoryItems["item_port_miner_1"] = 99;
        Assert.Equal(1, Basic().Values.Values.Single());
        Assert.False(FactoryTechnology.Project(inventory, tables).Nodes.Single(n => n.Id == "tech_tundra_2_field_1").Flags.Values.Single());
        ScdFactorySttNode Basic() => inventory.BuildFactorySyncPacket(tables).Stt!.Nodes.Single(n => n.Id == BasicTech);
    }

    [Fact]
    public async Task TechnologyUnlock_CommitsCostRewardsBlueprintAndQuest_ThenRetryAndReconnectDoNotGrantAgain()
    {
        using var f = new Fixture();
        PlaceTechRigs(f.Interest.Inventory);
        f.Interest.Inventory.FactoryItems["item_crystal_powder"] = 26;
        f.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", TechQuest), f.Tables.Missions);
        long poles = f.Interest.Inventory.GetTotalCount("item_port_power_pole_1");
        long diamonds = f.Interest.Inventory.GetTotalCount("item_diamond");
        var frames = await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 811);
        var changed = frames.Single(frame => frame.Head.MsgId == 204);
        Assert.Equal(811UL, changed.Head.UpSeqId);
        Assert.Equal(1, Read<ScFactoryModifyStt>(changed.Body).Nodes.Single().State);
        Assert.True(frames.FindIndex(frame => frame.Head.MsgId == 101) < frames.IndexOf(changed));
        var formulas = Read<ScFactoryModifyFormulaMan>(Assert.Single(frames, frame => frame.Head.MsgId == 205).Body);
        Assert.Contains("power_pole_1", formulas.NewUnlocked);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount("item_crystal_powder"));
        Assert.Equal(poles + 10, f.Interest.Inventory.GetTotalCount("item_port_power_pole_1"));
        Assert.Equal(diamonds + 30, f.Interest.Inventory.GetTotalCount("item_diamond"));
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount("item_bp_power_pole_1"));
        Assert.False(f.Interest.Missions.IsQuestProcessing(TechQuest));
        Assert.Contains(BasicTech, PlayerSaveManager.LoadInventory(f.Interest.Uid).UnlockedTechnologies!);
        Assert.DoesNotContain(await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 812), frame => frame.Head.MsgId == 101);
        f.Interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 813);
        Assert.Equal(diamonds + 30, f.Interest.Inventory.GetTotalCount("item_diamond"));
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount("item_crystal_powder"));
        Assert.Equal(1, f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).Stt!.Nodes.Single(n => n.Id == BasicTech).State);
    }

    [Fact]
    public void ExistingBuildingBlueprintsUnlockOnlyTheirWorkshopOutputs()
    {
        using var f = new Fixture();
        var inventory = f.Interest.Inventory;
        inventory.FactoryItems["item_port_cmpt_mc_1"] = 1;
        Assert.DoesNotContain("component_mc_1", inventory.UnlockOwnedBlueprintFormulas(f.Tables));

        inventory.SpecialItems["item_bp_cmpt_mc_1"] = 1;
        inventory.SpecialItems["item_bp_miner_2"] = 1;
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), f.Tables);
        var unlocked = restored.UnlockOwnedBlueprintFormulas(f.Tables);
        Assert.Contains("component_mc_1", unlocked);
        Assert.Contains("miner_2", unlocked);
        Assert.DoesNotContain("miner_3", unlocked);
        Assert.Contains("component_mc_1", restored.BuildFactorySyncPacket(f.Tables).FormulaMan!.Unlocked);
        Assert.Empty(restored.UnlockOwnedBlueprintFormulas(f.Tables));
        Assert.Equal(1, restored.GetTotalCount("item_bp_cmpt_mc_1"));
    }

    [Fact]
    public async Task TechnologySaveFailure_RollsBackEntireTransaction_AndAllowsRealRetry()
    {
        using var f = new Fixture(); PlaceTechRigs(f.Interest.Inventory);
        f.Interest.Inventory.FactoryItems["item_crystal_powder"] = 26;
        string blocked = Path.Combine(f.Root, "blocked-tech"); File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
        {
            var reply = Assert.Single(await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 820));
            Assert.Equal(204, reply.Head.MsgId); Assert.Empty(Read<ScFactoryModifyStt>(reply.Body).Nodes);
        }
        Assert.Empty(f.Interest.Inventory.UnlockedTechnologies);
        Assert.Equal(26, f.Interest.Inventory.GetTotalCount("item_crystal_powder"));
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount("item_bp_power_pole_1"));
        Assert.Contains(await f.Send(new CsFactorySttUnlockNode { NodeId = BasicTech }, 211, 820), frame => frame.Head.MsgId == 101);
    }

    [Fact]
    public async Task ConveyorResearch_KeepsLayerGateAndPublishesTheUnlockOnlyAfterSave()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;
        const int conveyorSystem = 107;
        string research = FactoryTechnology.ConveyorResearch;
        var request = new CsFactorySttUnlockNode { NodeId = research };
        var tech = tables.FactoryTechNodes[research];
        inventory.FactoryItems["item_glass_coil"] = 10;
        inventory.UnlockedTechnologies.Add(BasicTech);
        Assert.DoesNotContain(conveyorSystem, ProgressionArchiveService.BuildClientUnlocks(inventory, tables).UnlockSystems);
        Assert.DoesNotContain(await fixture.Send(request, 211, 840), packet => packet.Head.MsgId == 160);
        Assert.Equal(10, inventory.GetTotalCount("item_glass_coil"));
        var previousLayer = tables.FactoryTechPreviousLayers[tech.Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values.Where(node => node.Layer == previousLayer).Select(node => node.TechId));
        long diamonds = inventory.GetTotalCount("item_diamond");

        var frames = await fixture.Send(request, 211, 841);
        var unlocks = Read<ScSyncAllUnlock>(Assert.Single(frames, packet => packet.Head.MsgId == 160).Body);
        Assert.Contains(conveyorSystem, unlocks.UnlockSystems);
        Assert.Equal(0, inventory.GetTotalCount("item_glass_coil"));
        Assert.Equal(diamonds + 30, inventory.GetTotalCount("item_diamond"));
        Assert.Equal(0, inventory.GetTotalCount("item_log_belt_01"));
        var saved = PlayerSaveManager.LoadInventory(fixture.Interest.Uid);
        var reloaded = new InventoryManager();
        reloaded.LoadFromSave(saved, tables);
        Assert.Contains(conveyorSystem, ProgressionArchiveService.BuildClientUnlocks(reloaded, tables).UnlockSystems);
        Assert.DoesNotContain(await fixture.Send(request, 211, 842), packet => packet.Head.MsgId is 101 or 160);
    }

    [Theory]
    [InlineData("tech_tundra_2_splitter_1", 110)]
    [InlineData("tech_tundra_3_connector_1", 109)]
    [InlineData("tech_tundra_3_converger_1", 111)]
    public async Task LogisticsResearchPublishesOnlyResearchedSystems(string id, int system)
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;
        int[] logisticsSystems = [107, 109, 110, 111];
        inventory.UnlockedTechnologies.Add(FactoryTechnology.ConveyorResearch);
        Assert.Equal(107, Assert.Single(ClientLogistics(inventory)));

        var research = tables.FactoryTechNodes[id];
        var cost = Assert.Single(research.CostItems);
        inventory.FactoryItems[cost.Id] = cost.Count;
        var request = new CsFactorySttUnlockNode { NodeId = id };
        Assert.DoesNotContain(await fixture.Send(request, 211, 850), frame => frame.Head.MsgId == 160);
        Assert.Equal(cost.Count, inventory.GetTotalCount(cost.Id));

        var previousLayer = tables.FactoryTechPreviousLayers[research.Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values
            .Where(node => node.Layer == previousLayer).Select(node => node.TechId));
        inventory.UnlockedTechnologies.UnionWith(research.PreNode.Where(pre => !string.IsNullOrEmpty(pre)));
        var existing = ClientLogistics(inventory);
        Assert.DoesNotContain(system, existing);

        var frames = await fixture.Send(request, 211, 851);
        var unlock = Read<ScSyncAllUnlock>(Assert.Single(frames, frame => frame.Head.MsgId == 160).Body);
        var expected = existing.Append(system).Order().ToArray();
        Assert.Equal(expected, unlock.UnlockSystems.Intersect(logisticsSystems).Order().ToArray());
        Assert.Equal(0, inventory.GetTotalCount(cost.Id));

        var restored = new InventoryManager();
        restored.LoadFromSave(PlayerSaveManager.LoadInventory(fixture.Interest.Uid), tables);
        Assert.Equal(expected, ClientLogistics(restored));

        int[] ClientLogistics(InventoryManager state) => ProgressionArchiveService.BuildClientUnlocks(state, tables)
            .UnlockSystems.Intersect(logisticsSystems).Order().ToArray();
    }

    [Fact]
    public void TechnologyValidation_RejectsMissingRigsCostsPrerequisitesAndUnsupportedActions_WithoutMutation()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        inventory.FactoryItems["item_crystal_powder"] = 26;
        Reject(BasicTech);
        PlaceTechRigs(inventory); inventory.FactoryItems["item_crystal_powder"] = 24;
        Reject(BasicTech); Reject("tech_tundra_1_winder_1"); Reject("tech_tundra_2_belt_1"); Reject("unknown");
        Assert.Empty(inventory.UnlockedTechnologies);
        Assert.Equal(24, inventory.GetTotalCount("item_crystal_powder"));
        void Reject(string id) { Assert.False(FactoryTechnology.TryUnlock(inventory, tables, id, out var delta, out _)); Assert.Null(delta); }
    }

    [Fact]
    public async Task UnlockingTradingStationTech_GrantsItemAndRegistersSpecialBuilding()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;
        Assert.True(tables.FactoryNodeDefinitions.TryGetValue("sp_trd_sta_1", out var def));
        Assert.Equal(FactoryNodeKind.Special, def.Kind);

        var research = tables.FactoryTechNodes["tech_tundra_3_tra_1"];
        var prevLayer = tables.FactoryTechPreviousLayers[research.Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values
            .Where(node => node.Layer == prevLayer).Select(node => node.TechId));
        var cost = Assert.Single(research.CostItems);
        inventory.FactoryItems[cost.Id] = cost.Count;

        var frames = await fixture.Send(new CsFactorySttUnlockNode { NodeId = "tech_tundra_3_tra_1" }, 211, 860);
        Assert.Contains("tech_tundra_3_tra_1", inventory.UnlockedTechnologies);
        Assert.Equal(1, inventory.GetTotalCount("item_port_sp_trd_sta_1"));
        Assert.NotEmpty(frames);
        Assert.Equal(0, inventory.GetTotalCount(cost.Id));
    }

    [Fact]
    public async Task TradingStation_SetContract_GeneratesOrder_CashesAndDeletesOrder()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;
        long now = DiagnosticExecution.UtcNow.ToUnixTimeSeconds();

        inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = 10,
            NodeType = (int)FactoryNodeKind.Special,
            TemplateId = "sp_trd_sta_1",
            SceneName = "map01_lv001",
            GridX = 0,
            GridY = 0,
            Width = 6,
            Height = 4
        });

        var sync = inventory.BuildFactorySyncPacket(tables, fixture.Interest);
        var syncedMachine = Assert.Single(sync.Trade!.Machines);
        Assert.Equal(1, syncedMachine.BuildingLevel);
        Assert.Equal(1, syncedMachine.CurrentSpeed);

        var setFrames = await fixture.Send(
            new CsFactoryTradeSetContract { Region = "test01", NodeId = 10, ContractId = "contract_worker_1_1" }, 222, 870);
        var mod = Read<ScFactoryModifyTrade>(Assert.Single(setFrames, f => f.Head.MsgId == 208).Body);
        Assert.Equal("contract_worker_1_1", Assert.Single(mod.Machines).ContractId);

        var station = inventory.FactoryNodes.Single(n => n.NodeId == 10);
        Assert.True(FactoryTrading.Advance(station, tables, inventory, now + 180));
        var order = Assert.Single(station.Trade!.Orders);
        var orderDef = tables.FactoryOrders[order.OrderId];
        var contract = tables.Contracts[order.ContractId];
        var valueDef = contract.ItemValueGroup[0];
        long neededCount = (orderDef.NeedValue + valueDef.Value - 1) / valueDef.Value;
        inventory.FactoryItems[valueDef.ItemId] = neededCount;
        fixture.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_gpl_e1m2", "mission_gpl_e1m2_q#2"), tables.Missions);

        var cashFrames = await fixture.Send(new CsFactoryTradeCashOrder
        {
            Region = "test01",
            NodeId = 10,
            InstId = order.InstId,
            Items = new Dictionary<string, long> { [valueDef.ItemId] = neededCount }
        }, 223, 871);
        var cashResp = Read<ScFactoryTradeCashOrder>(Assert.Single(cashFrames, f => f.Head.MsgId == 235).Body);
        Assert.True(cashResp.Success);
        Assert.Empty(station.Trade.Orders);
        Assert.Equal(0, inventory.GetTotalCount(valueDef.ItemId));
        Assert.False(fixture.Interest.Missions.IsQuestProcessing("mission_gpl_e1m2_q#2"));

        Assert.True(FactoryTrading.Advance(station, tables, inventory, now + 360));
        var order2 = Assert.Single(station.Trade.Orders);
        await fixture.Send(new CsFactoryTradeDeleteOrder { Region = "test01", NodeId = 10, InstId = order2.InstId }, 224, 872);
        Assert.Empty(station.Trade.Orders);
    }

    [Fact]
    public async Task TradingStationUpgrades_UnlockLevel2AndLevel3ContractsAndPersistLevel()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;

        string prevLayer = tables.FactoryTechPreviousLayers[tables.FactoryTechNodes["tech_tundra_3_tra_2"].Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values
            .Where(n => n.Layer == prevLayer).Select(n => n.TechId));
        inventory.UnlockedTechnologies.Add("tech_tundra_3_tra_1");
        inventory.FactoryItems["item_iron_cmpt"] = 500;
        inventory.FactoryItems["item_iron_enr_cmpt"] = 500;
        inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = 10,
            NodeType = (int)FactoryNodeKind.Special,
            TemplateId = "sp_trd_sta_1",
            SceneName = "map01_lv001",
            Width = 6,
            Height = 4
        });

        // Level 2 contract rejected at station level 1.
        await fixture.Send(new CsFactoryTradeSetContract { Region = "test01", NodeId = 10, ContractId = "contract_worker_1_2" }, 222, 910);
        Assert.Null(inventory.FactoryNodes.Single(n => n.NodeId == 10).Trade);

        // Upgrade to level 2.
        var lv2Frames = await fixture.Send(new CsFactorySttUnlockNode { NodeId = "tech_tundra_3_tra_2" }, 211, 911);
        Assert.Contains("tech_tundra_3_tra_2", inventory.UnlockedTechnologies);
        var lv2Trade = Read<ScFactoryModifyTrade>(Assert.Single(lv2Frames, f => f.Head.MsgId == 208).Body);
        Assert.Equal(2, Assert.Single(lv2Trade.Machines).BuildingLevel);

        await fixture.Send(new CsFactoryTradeSetContract { Region = "test01", NodeId = 10, ContractId = "contract_worker_1_2" }, 222, 912);
        Assert.Equal("contract_worker_1_2", inventory.FactoryNodes.Single(n => n.NodeId == 10).Trade!.ContractId);

        // Level 3 contract rejected at station level 2.
        await fixture.Send(new CsFactoryTradeSetContract { Region = "test01", NodeId = 10, ContractId = "contract_worker_1_3" }, 222, 913);
        Assert.Equal("contract_worker_1_2", inventory.FactoryNodes.Single(n => n.NodeId == 10).Trade!.ContractId);

        // Upgrade to level 3.
        var lv3Frames = await fixture.Send(new CsFactorySttUnlockNode { NodeId = "tech_tundra_3_tra_3" }, 211, 914);
        Assert.Contains("tech_tundra_3_tra_3", inventory.UnlockedTechnologies);
        var lv3Trade = Read<ScFactoryModifyTrade>(Assert.Single(lv3Frames, f => f.Head.MsgId == 208).Body);
        Assert.Equal(3, Assert.Single(lv3Trade.Machines).BuildingLevel);

        await fixture.Send(new CsFactoryTradeSetContract { Region = "test01", NodeId = 10, ContractId = "contract_worker_1_3" }, 222, 915);
        Assert.Equal("contract_worker_1_3", inventory.FactoryNodes.Single(n => n.NodeId == 10).Trade!.ContractId);

        var saved = PlayerSaveManager.LoadInventory(fixture.Interest.Uid);
        inventory.LoadFromSave(saved, tables);
        Assert.Equal(3, Assert.Single(inventory.BuildFactorySyncPacket(tables, fixture.Interest).Trade!.Machines).BuildingLevel);
    }

    [Fact]
    public async Task ManufacturingStationUpgrades_UnlockLevel2AndLevel3RecipesAndPersistLevel()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;

        string prevLayer = tables.FactoryTechPreviousLayers[tables.FactoryTechNodes["tech_tundra_3_mfg_2"].Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values
            .Where(n => n.Layer == prevLayer).Select(n => n.TechId));
        inventory.FactoryItems["item_iron_cmpt"] = 500;
        inventory.FactoryItems["item_iron_enr_cmpt"] = 500;
        inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = 11,
            NodeType = (int)FactoryNodeKind.Special,
            TemplateId = "sp_mfg_sta_1",
            SceneName = "map01_lv001",
            Width = 6,
            Height = 4
        });

        var lv2Formula = tables.ManufactureCrafts["mfg_exp_2_2"];
        var lv3Formula = tables.ManufactureCrafts["mfg_exp_2_3"];
        foreach (var ing in lv2Formula.Ingredients.Concat(lv3Formula.Ingredients))
            inventory.FactoryItems[ing.Id] = 500;

        // Level 2 recipe rejected at station level 1.
        await fixture.Send(new CsFactoryManufactureRequest { Region = "test01", NodeId = 11, FormulaId = "mfg_exp_2_2", Count = 1 },
            (int)Alicia.Core.Network.CmdId.CsFactoryManufactureStart, 920);
        Assert.Null(inventory.FactoryNodes.Single(n => n.NodeId == 11).Manufacture);

        // Upgrade to level 2.
        var lv2Frames = await fixture.Send(new CsFactorySttUnlockNode { NodeId = "tech_tundra_3_mfg_2" }, 211, 921);
        Assert.Contains("tech_tundra_3_mfg_2", inventory.UnlockedTechnologies);
        var lv2Mfg = Read<ScFactoryModifyManufacture>(Assert.Single(lv2Frames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryModifyManufacture).Body);
        Assert.Equal(2, Assert.Single(lv2Mfg.Machines).BuildingLevel);

        await fixture.Send(new CsFactoryManufactureRequest { Region = "test01", NodeId = 11, FormulaId = "mfg_exp_2_2", Count = 1 },
            (int)Alicia.Core.Network.CmdId.CsFactoryManufactureStart, 922);
        Assert.Equal("mfg_exp_2_2", inventory.FactoryNodes.Single(n => n.NodeId == 11).Manufacture!.Formula);

        // Level 3 recipe rejected at station level 2.
        await fixture.Send(new CsFactoryManufactureRequest { Region = "test01", NodeId = 11, FormulaId = "mfg_exp_2_3", Count = 1 },
            (int)Alicia.Core.Network.CmdId.CsFactoryManufactureStart, 923);
        Assert.Equal("mfg_exp_2_2", inventory.FactoryNodes.Single(n => n.NodeId == 11).Manufacture!.Formula);

        // Upgrade to level 3.
        var lv3Frames = await fixture.Send(new CsFactorySttUnlockNode { NodeId = "tech_tundra_3_mfg_3" }, 211, 924);
        Assert.Contains("tech_tundra_3_mfg_3", inventory.UnlockedTechnologies);
        var lv3Mfg = Read<ScFactoryModifyManufacture>(Assert.Single(lv3Frames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryModifyManufacture).Body);
        Assert.Equal(3, Assert.Single(lv3Mfg.Machines).BuildingLevel);

        await fixture.Send(new CsFactoryManufactureRequest { Region = "test01", NodeId = 11, FormulaId = "mfg_exp_2_3", Count = 1 },
            (int)Alicia.Core.Network.CmdId.CsFactoryManufactureStart, 925);
        Assert.Equal("mfg_exp_2_3", inventory.FactoryNodes.Single(n => n.NodeId == 11).Manufacture!.Formula);

        var saved = PlayerSaveManager.LoadInventory(fixture.Interest.Uid);
        inventory.LoadFromSave(saved, tables);
        Assert.Equal(3, Assert.Single(inventory.BuildFactorySyncPacket(tables, fixture.Interest).Manufacture!.Machines).BuildingLevel);
    }

    [Theory]
    [InlineData("log_connector", (int)FactoryNodeKind.BoxBridge, 24, 71, 40, -27)]
    [InlineData("log_converger", (int)FactoryNodeKind.BoxRouterM1, 11, 20, 41, -27)]
    [InlineData("log_splitter", (int)FactoryNodeKind.BoxRouterM1, 11, 20, 42, -27)]
    public async Task LogisticUnits_CanBePlacedMovedAndDismantledWithoutBagItems(
        string templateId, int expectedNodeType, int expectedComponentType, int expectedComponentPos, int x, int y)
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;

        var placeFrames = await fixture.Send(new CsFactoryOp
        {
            Index = "CHANNLE_BUILDING",
            OpType = (int)FactoryOpType.Place,
            Place = new CsdFactoryOpPlace
            {
                TemplateId = templateId,
                SceneName = "map01_lv001",
                Position = new ScdFactoryVector2Int(x, y),
                Direction = 0
            }
        }, (int)Alicia.Core.Network.CmdId.CsFactoryOp, 930);

        var opRet = Read<ScFactoryOpRet>(Assert.Single(placeFrames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryOpRet).Body);
        Assert.Equal(0, opRet.RetCode);
        uint nodeId = opRet.Place!.NodeId;

        var regionNodes = Read<ScFactoryModifyRegionNodes>(Assert.Single(placeFrames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryModifyRegionNodes).Body);
        var wireNode = Assert.Single(regionNodes.Nodes);
        Assert.Equal(expectedNodeType, wireNode.NodeType);
        Assert.Equal(templateId, wireNode.TemplateId);
        var component = Assert.Single(wireNode.Components);
        Assert.Equal(expectedComponentType, component.ComponentType);
        Assert.Equal(component.ComponentId, wireNode.ComponentPos[expectedComponentPos]);

        // Feedback (CsFactoryHsFb) when clicking the unit
        var fbFrames = await fixture.Send(new CsFactoryHsFb
        {
            Name = "test01",
            NodeIdList = [nodeId]
        }, (int)Alicia.Core.Network.CmdId.CsFactoryHsFb, 929);
        var hs = Read<ScFactoryHs>(Assert.Single(fbFrames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryHs).Body);
        var fb = Assert.Single(hs.FbList);
        Assert.Equal(component.ComponentId, fb.ComponentId);
        if (expectedNodeType == (int)FactoryNodeKind.BoxBridge)
            Assert.NotNull(fb.BoxBridge);
        else
            Assert.NotNull(fb.BoxRouterM1);

        // Move
        var moveFrames = await fixture.Send(new CsFactoryOp
        {
            Index = "CHANNLE_BUILDING",
            OpType = (int)FactoryOpType.MoveNode,
            MoveNode = new CsdFactoryOpMoveNode
            {
                NodeId = nodeId,
                Position = new ScdFactoryVector2Int(x, y + 1),
                Direction = 1
            }
        }, (int)Alicia.Core.Network.CmdId.CsFactoryOp, 931);
        Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(moveFrames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryOpRet).Body).RetCode);
        Assert.Equal(y + 1, inventory.FactoryNodes.Single(n => n.NodeId == nodeId).GridY);

        // Dismantle (must not grant a free logistics item)
        var dismantleFrames = await fixture.Send(new CsFactoryOp
        {
            Index = "CHANNLE_BUILDING",
            OpType = (int)FactoryOpType.Dismantle,
            Dismantle = new CsdFactoryOpDismantle { NodeId = nodeId, SceneName = "map01_lv001" }
        }, (int)Alicia.Core.Network.CmdId.CsFactoryOp, 932);
        Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(dismantleFrames, f => f.Head.MsgId == (int)Alicia.Core.Network.CmdId.ScFactoryOpRet).Body).RetCode);
        Assert.DoesNotContain(inventory.FactoryNodes, n => n.NodeId == nodeId);
        Assert.True(fixture.Tables.TryGetBuildingItemId(templateId, out string itemId));
        Assert.Equal(0, inventory.GetTotalCount(itemId));
    }

    [Fact]
    public void LogisticUnits_RouteBridgeSplitterAndMergerInSimulation()
    {
        using var fixture = new Fixture();
        var tables = fixture.Tables;

        // 1. Bridge (log_connector) at (10, 10): vertical belt (10,11)->(10,10)->(10,9) & horizontal belt (9,10)->(10,10)->(11,10)
        var bridge = new SavedFactoryNode { NodeId = 100, TemplateId = "log_connector", SceneName = "map01_lv001", GridX = 10, GridY = 10 };
        var vIn = new SavedFactoryNode
        {
            NodeId = 101, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(10, 11)], DirectionIn = 2, DirectionOut = 2, Cargo = "item_iron_ore", RemainingFrames = 0 }
        };
        var vOut = new SavedFactoryNode
        {
            NodeId = 102, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(10, 9)], DirectionIn = 2, DirectionOut = 2 }
        };
        var hIn = new SavedFactoryNode
        {
            NodeId = 103, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(9, 10)], DirectionIn = 1, DirectionOut = 1, Cargo = "item_quartz_sand", RemainingFrames = 0 }
        };
        var hOut = new SavedFactoryNode
        {
            NodeId = 104, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(11, 10)], DirectionIn = 1, DirectionOut = 1 }
        };

        var bridgeNodes = new List<SavedFactoryNode> { bridge, vIn, vOut, hIn, hOut };
        var bridgeRoutes = FactoryConveyor.Resolve(bridgeNodes, tables);
        var vacant = new HashSet<uint> { 102, 104 };
        var changed = new HashSet<SavedFactoryNode>();
        foreach (var r in bridgeRoutes)
            FactoryConveyor.Step(r, tables, 1000, changed, vacant);

        Assert.Equal("item_iron_ore", vOut.Belt!.Cargo);
        Assert.Equal("item_quartz_sand", hOut.Belt!.Cargo);

        // 2. Splitter (log_splitter) at (20, 20), Direction=0 (in=South from (20,21), outs=East(21,20), South(20,19), West(19,20))
        var splitter = new SavedFactoryNode { NodeId = 200, TemplateId = "log_splitter", SceneName = "map01_lv001", GridX = 20, GridY = 20, Direction = 0 };
        var sIn = new SavedFactoryNode
        {
            NodeId = 201, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(20, 21)], DirectionIn = 2, DirectionOut = 2 }
        };
        var sOutEast = new SavedFactoryNode
        {
            NodeId = 202, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(21, 20)], DirectionIn = 1, DirectionOut = 1 }
        };
        var sOutWest = new SavedFactoryNode
        {
            NodeId = 203, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(19, 20)], DirectionIn = 3, DirectionOut = 3 }
        };
        var splitRoutes = FactoryConveyor.Resolve([splitter, sIn, sOutEast, sOutWest], tables);
        var splitInRoute = splitRoutes.Single(r => r.Node.NodeId == 201);
        Assert.Equal(2, splitInRoute.EffectiveTargets.Count);

        sIn.Belt!.LoadCargo(new("item_iron_ore", 0, 100));
        FactoryConveyor.Step(splitInRoute, tables, 200, changed, new HashSet<uint> { 202, 203 });
        sIn.Belt!.LoadCargo(new("item_iron_ore", 0, 300));
        FactoryConveyor.Step(splitInRoute, tables, 400, changed, new HashSet<uint> { 202, 203 });

        Assert.Equal(1, sOutEast.Belt!.CargoCount);
        Assert.Equal(1, sOutWest.Belt!.CargoCount);

        // 3. Merger (log_converger) at (30, 30), Direction=0 (ins=side 1,2,3; out=side 2 -> (30,29) going South)
        var merger = new SavedFactoryNode { NodeId = 300, TemplateId = "log_converger", SceneName = "map01_lv001", GridX = 30, GridY = 30, Direction = 0 };
        var mInWest = new SavedFactoryNode
        {
            NodeId = 301, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(29, 30)], DirectionIn = 1, DirectionOut = 1, Cargo = "item_iron_ore", RemainingFrames = 0 }
        };
        var mInEast = new SavedFactoryNode
        {
            NodeId = 302, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(31, 30)], DirectionIn = 3, DirectionOut = 3, Cargo = "item_quartz_sand", RemainingFrames = 0 }
        };
        var mOut = new SavedFactoryNode
        {
            NodeId = 303, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
            Belt = new SavedFactoryBelt { Points = [new(30, 29), new(30, 27)], DirectionIn = 2, DirectionOut = 2 }
        };
        var mergeRoutes = FactoryConveyor.Resolve([merger, mInWest, mInEast, mOut], tables);
        var mOutRoute = mergeRoutes.Single(r => r.Node.NodeId == 303);
        FactoryConveyor.Step(mergeRoutes.Single(r => r.Node.NodeId == 301), tables, 500, changed, new HashSet<uint> { 303 });
        long spacing = FactoryConveyor.CargoSpacing(mOut, tables);
        for (long f = 1; f <= spacing; f++)
            FactoryConveyor.Step(mOutRoute, tables, 500 + f, changed);
        FactoryConveyor.Step(mergeRoutes.Single(r => r.Node.NodeId == 302), tables, 500 + spacing + 1, changed, new HashSet<uint> { 303 });
        Assert.Equal(2, mOut.Belt!.CargoCount);
    }

    [Fact]
    public async Task BusExpansion_UnlocksLoaderAndUnloaderWorkshopCrafts_AndSupportsSelection()
    {
        using var fixture = new Fixture();
        var inventory = fixture.Interest.Inventory;
        var tables = fixture.Tables;

        string prevLayer = tables.FactoryTechPreviousLayers[tables.FactoryTechNodes["tech_tundra_3_bus_1"].Layer];
        inventory.UnlockedTechnologies.UnionWith(tables.FactoryTechNodes.Values
            .Where(n => n.Layer == prevLayer).Select(n => n.TechId));
        inventory.UnlockedTechnologies.Add("tech_tundra_2_field_1");
        inventory.FactoryItems["item_iron_cmpt"] = 500;
        var physicalHub = inventory.FactoryNodes.FirstOrDefault(n => n.RepairId == "repair_sp_hub_1_1");
        if (physicalHub == null)
        {
            physicalHub = new SavedFactoryNode
            {
                NodeId = 9, NodeType = (int)FactoryNodeKind.Hub, TemplateId = tables.FactoryHubs.Keys.First(),
                SceneName = "map01_lv001", RepairId = "repair_sp_hub_1_1", GridX = 0, GridY = 0, Width = 9, Height = 9
            };
            inventory.FactoryNodes.Add(physicalHub);
        }
        inventory.FactoryRepairedBuildings[physicalHub.RepairId] = physicalHub.NodeId;
        inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = 20, NodeType = (int)FactoryNodeKind.PowerPole, TemplateId = "power_pole_1",
            SceneName = "map01_lv001", GridX = physicalHub.GridX, GridY = physicalHub.GridY, Width = 2, Height = 2
        });
        inventory.FactoryConnections.Add(new SavedFactoryConnection
        {
            Index = 1, SceneName = "map01_lv001", Type = 0,
            Ports = [new() { Type = 0, Id = physicalHub.NodeId }, new() { Type = 1, Id = 20 }]
        });
        string powerStationTemplate = tables.FactoryPowerStations.Keys.First();
        string fuelItem = tables.Items.Keys.First(id => FactoryBurnPower.IsFuel(id, tables));
        for (uint i = 10; i <= 18; i++)
        {
            inventory.FactoryNodes.Add(new SavedFactoryNode
            {
                NodeId = i, NodeType = (int)FactoryNodeKind.BurnPower, TemplateId = powerStationTemplate,
                SceneName = "map01_lv001", GridX = physicalHub.GridX, GridY = physicalHub.GridY, Width = 2, Height = 2,
                RemainingBurnProgress = 100, CurrentBurnItemId = fuelItem
            });
        }
        long gen = FactoryPowerGraph.EvaluateRegion(inventory, tables, tables.GetFactoryRegion("map01_lv001")!).Generation;
        Assert.True(gen >= 400, $"Expected >= 400 generation, got {gen}");

        Assert.True(FactoryTechnology.TryUnlock(inventory, tables, "tech_tundra_3_bus_1", out _, out var err), err);
        var unlocked = inventory.UnlockOwnedBlueprintFormulas(tables);
        Assert.Contains("loader_1", unlocked);
        Assert.Contains("unloader_1", unlocked);

        // Craft both loader_1 and unloader_1 via Workshop
        await fixture.Send(new CsFactoryWorkshopMake { FormulaId = "loader_1", Multi = 1 }, 210, 950);
        await fixture.Send(new CsFactoryWorkshopMake { FormulaId = "unloader_1", Multi = 1 }, 210, 951);
        Assert.True(inventory.GetTotalCount("item_port_loader_1") >= 1);
        Assert.True(inventory.GetTotalCount("item_port_unloader_1") >= 1);

        // Build nodes & verify BusUnloader item selection
        var loader = new SavedFactoryNode
        {
            NodeId = 50, NodeType = (int)FactoryNodeKind.BusLoader, TemplateId = "loader_1",
            SceneName = "map01_lv001", GridX = 0, GridY = 0, Width = 3, Height = 1
        };
        var unloader = new SavedFactoryNode
        {
            NodeId = 51, NodeType = (int)FactoryNodeKind.BusUnloader, TemplateId = "unloader_1",
            SceneName = "map01_lv001", GridX = 0, GridY = 5, Width = 3, Height = 1
        };
        inventory.FactoryNodes.Add(loader);
        inventory.FactoryNodes.Add(unloader);

        var loaderWire = FactoryNodeBuilder.Build(loader, tables, false);
        Assert.Equal((int)FactoryNodeKind.BusLoader, loaderWire.NodeType);
        Assert.True(loaderWire.ComponentPos.ContainsKey(32));

        var unloaderWire = FactoryNodeBuilder.Build(unloader, tables, false);
        Assert.Equal((int)FactoryNodeKind.BusUnloader, unloaderWire.NodeType);
        uint selectorCompId = unloaderWire.ComponentPos[15];

        await fixture.Send(new CsFactoryOp
        {
            OpType = (int)FactoryOpType.SetSelectTarget,
            SetSelectTarget = new CsdFactoryOpSetSelectTarget { ComponentId = selectorCompId, ItemId = "item_iron_ore" }
        }, 203, 952);
        Assert.Equal("item_iron_ore", unloader.HubOutputItems?[0]);
    }
}
