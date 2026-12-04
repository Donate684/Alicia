using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    private const string BasicTech = "tech_tundra_1_basic_1";
    private const string TechQuest = "mission_mai_e1m9_q#d0d92a";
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
        Assert.DoesNotContain(conveyorSystem, ProgressionArchiveService.BuildClientUnlocks(inventory).UnlockSystems);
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
        Assert.Contains(conveyorSystem, ProgressionArchiveService.BuildClientUnlocks(reloaded).UnlockSystems);
        Assert.DoesNotContain(await fixture.Send(request, 211, 842), packet => packet.Head.MsgId is 101 or 160);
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
