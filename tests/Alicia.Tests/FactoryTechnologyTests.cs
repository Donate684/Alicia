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
}
