using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class E1m2ProgressionTests
{
    private static string ResolveAssetsRoot()
    {
        string? dir = AppContext.BaseDirectory;
        for (int i = 0; i < 8 && dir != null; i++)
        {
            string direct = Path.Combine(dir, "assets");
            if (Directory.Exists(Path.Combine(direct, "tables"))) return direct;
            string nested = Path.Combine(dir, "Alicia", "assets");
            if (Directory.Exists(Path.Combine(nested, "tables"))) return nested;
            dir = Directory.GetParent(dir)?.FullName;
        }
        throw new DirectoryNotFoundException("Could not locate Alicia/assets directory");
    }

    [Fact]
    public void E1m2_FullFlow_Gathering_Crafting_BatteryRepair_And_Persistence()
    {
        string assetsRoot = ResolveAssetsRoot();
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);

        Assert.True(tables.Doodads.Count > 0);
        Assert.True(tables.MapMarks.ContainsKey("camp_lv001_246"));
        Assert.True(tables.ManualCrafts.ContainsKey("handwork_plant_moss_powder_1"));

        var interest = new SceneInterestManager();
        interest.ResetToPrologue(tables);
        interest.Bitsets.Set((int)BitsetType.LevelHaveBeen, [(uint)tables.GetSceneId("map01_lv001")]);
        var lvBitWords = interest.Bitsets.BuildSyncPacket().Bitset.First(b => b.Type == (int)BitsetType.LevelHaveBeen).Value;
        Assert.Single(lvBitWords);
        Assert.Equal(1UL << 21, lvBitWords[0]);

        // Advance prologue + e1m1 -> e1m2_q#10
        interest.Missions.AdvancePrologueToQuestIfBehind("mission_mai_e0m1_q#99", tables.Missions, null);
        interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#99", tables.Missions, null);
        interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#17", tables.Missions, null);
        interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", tables.Missions, null);
        interest.Missions.EvaluateEnemyKilledConditions("map01_dg001", 43, tables.Missions, null);
        interest.Missions.EvaluateEnemyKilledConditions("map01_dg001", 44, tables.Missions, null);
        foreach (string area in new[] { "e1m1_1", "e1m1_2", "e1m1_3", "e1m1_4", "e1m1_5" })
            interest.Missions.EvaluateAreaEnteredConditions("map01_dg001", area, tables.Missions, null);
        interest.Missions.EvaluateEnemyKilledConditions("map01_dg001", 36, tables.Missions, null);
        interest.Missions.EvaluateEnemyKilledConditions("map01_dg001", 76, tables.Missions, null);
        interest.Missions.EvaluateEnemyKilledConditions("map01_dg001", 77, tables.Missions, null);
        interest.Missions.EvaluateAreaEnteredConditions("map01_dg001", "e1m1_6", tables.Missions, null);
        interest.Missions.EvaluateMapEnteredConditions("map01_lv001", tables.Missions, null);
        interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), new Vector(449.0f, 107.0f, 217.5f), new Vector());
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#10"));

        interest.Missions.EvaluateDialogConditions("dlg_e1m2q1", tables.Missions, null);
        interest.Missions.EvaluateDialogConditions("dlg_e1m2q2", tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#30"));
        Assert.DoesNotContain("guide_group_hdwork_medic",
            interest.Missions.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));

        var mossBundles = tables.ResolveDoodadBundles("picks_moss_1");
        var modStack = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInst = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBag = new List<ScdItemGrid>();
        var delBag = new List<int>();
        interest.Inventory.GrantToBagOrDepot(mossBundles[0].Id, mossBundles[0].Count, tables, modStack, addedInst, modBag);
        interest.Inventory.GrantToBagOrDepot(mossBundles[0].Id, mossBundles[0].Count, tables, modStack, addedInst, modBag);
        interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#31"));
        Assert.Contains("guide_group_hdwork_medic",
            interest.Missions.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));
        Assert.DoesNotContain("guide_group_hdwork_medic",
            interest.Missions.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_dg001"));
        var restored = new MissionManager();
        restored.LoadFromSave(interest.Missions.ExportSave(), tables.Missions);
        Assert.Contains("guide_group_hdwork_medic",
            restored.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));
        restored.MarkGuideGroupCompleted("guide_group_hdwork_medic");
        var completed = new MissionManager();
        completed.LoadFromSave(restored.ExportSave(), tables.Missions);
        Assert.DoesNotContain("guide_group_hdwork_medic",
            completed.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));

        var formula = tables.ManualCrafts["handwork_plant_moss_powder_1"];
        var ingList = formula.Ingredients.Select(i => (i.Id, i.Count)).ToList();
        Assert.True(interest.Inventory.ValidateAcrossBagAndDepots(ingList));
        interest.Inventory.ConsumeAcrossBagAndDepots(ingList, modStack, modBag, delBag);
        foreach (var o in formula.Outcomes)
            interest.Inventory.GrantToBagOrDepot(o.Id, o.Count, tables, modStack, addedInst, modBag);
        interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#40"));

        interest.Missions.EvaluateDialogConditions("dlg_e1m2q3", tables.Missions, null);
        interest.Missions.MarkGuideGroupCompleted("guide_group_use_item");
        interest.Missions.EvaluateGuideConditions("guide_group_use_item", tables.Missions, null);
        interest.Missions.EvaluateDialogConditions("dlg_e1m2q4", tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#45"));

        interest.Inventory.ConsumeAcrossBagAndDepots(ingList, modStack, modBag, delBag);
        foreach (var o in formula.Outcomes)
            interest.Inventory.GrantToBagOrDepot(o.Id, o.Count, tables, modStack, addedInst, modBag);
        interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#50"));

        interest.Missions.EvaluateDialogConditions("dlg_e1m2_terminal_opendoor", tables.Missions, null);
        interest.Missions.EvaluateDialogConditions("dlg_e1m2q4_end", tables.Missions, null);
        interest.Missions.EvaluateGuideConditions("guide_group_watchmap", tables.Missions, null);
        var campEnabled = new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        interest.UpdateInteractiveProperties(246, campEnabled);
        interest.Missions.EvaluateInteractiveConditions("map01_lv001", 246, interest.GetInteractiveProperties, tables.Missions, null);
        interest.Missions.EvaluateGuideConditions("guide_group_camp", tables.Missions, null);
        interest.Missions.EvaluateAreaEnteredConditions("map01_lv001", "ma_e1m2_10", tables.Missions, null);

        var q71Res = interest.Missions.EvaluateDialogConditions("dlg_e1m2q5", tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#74"));
        Assert.Contains("reward_quest_e1m2_bfix", q71Res.CompletedRewardIds);
        foreach (var b in tables.Rewards["reward_quest_e1m2_bfix"].ItemBundles)
            interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, tables, modStack, addedInst, modBag);

        var bfixReq = new List<(string Id, uint Count)> { ("item_quest_e1m2_bfix", 1) };
        var fixedProp = new Dictionary<string, DynamicParameter>
        {
            ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };

        foreach (ulong batteryId in new ulong[] { 70708, 70711, 70712 })
        {
            Assert.True(interest.Inventory.ValidateAcrossBagAndDepots(bfixReq));
            interest.Inventory.ConsumeAcrossBagAndDepots(bfixReq, modStack, modBag, delBag);
            interest.UpdateInteractiveProperties(batteryId, fixedProp);
            var upd = interest.Missions.EvaluateInteractiveConditions("map01_lv001", batteryId, interest.GetInteractiveProperties, tables.Missions, null);
            if (batteryId == 70708)
            {
                var q74Obj = upd.NotifyObjectiveUpdates.First().QuestObjectives.First();
                Assert.Equal(1, q74Obj.Values["ac7da331"]);
                Assert.Equal(1, q74Obj.Values["8d16ff6e"]);
                Assert.Equal(0, q74Obj.Values["0c1e11c8"]);
            }
        }

        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#75"));
        interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m2_q#75", tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#80"));

        // Verify interactive persistence across reload
        var lvData = new LevelDataLoader();
        lvData.LoadFromAssets(assetsRoot);
        var lv001 = lvData.GetScene("map01_lv001");
        Assert.NotNull(lv001);

        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves("smoke_test", interest.ExportWorldSave(), interest.ExportInventorySave(),
            interest.Missions.ExportSave(), interest.LevelScripts.ExportSave(), tables);
        reloaded.InitializeScene(lv001, "map01_lv001", tables.GetSceneId("map01_lv001"),
            new Vector(449.0f, 107.0f, 217.5f), new Vector(), resetDead: true);

        Assert.True(reloaded.TryGetInteractiveBool(246, "is_enabled", out bool campOn) && campOn);
        Assert.True(reloaded.TryGetInteractiveBool(70708, "is_broken", out bool b708) && !b708);
    }

    [Fact]
    public void Script20005_FirstBatteryRepair_UpdatesStageAndTriggersRepairGuide()
    {
        string assetsRoot = ResolveAssetsRoot();
        var lvData = new LevelDataLoader();
        lvData.LoadFromAssets(assetsRoot);
        var lv001 = lvData.GetScene("map01_lv001");
        Assert.NotNull(lv001);

        var mgr = new LevelScriptManager();
        mgr.ForceSetState("map01_lv001", 20005, LevelScriptState.Active, lv001);

        var repairedProp = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [false] };
        var effects = mgr.ExecuteOnActiveScripts(
            "map01_lv001", lv001, "OnPropertyChanged",
            entityId: 70708, propertyKey: "is_broken", newPropertyValue: repairedProp);

        Assert.True(effects.UpdatedScriptProperties.TryGetValue(20005, out var props));
        Assert.Equal(1L, props["batteryFixStage"].ValueIntList[0]);
        Assert.Contains((20005, "default"), effects.TriggeredServerEvents);
    }

    [Fact]
    public void Quest90_RevealsTargetEnemiesAndCompletesWhenBothKilled()
    {
        string assetsRoot = ResolveAssetsRoot();
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);
        var lvData = new LevelDataLoader();
        lvData.LoadFromAssets(assetsRoot);
        var lv001 = lvData.GetScene("map01_lv001");
        Assert.NotNull(lv001);

        var interest = new SceneInterestManager();
        interest.ResetToPrologue(tables);
        interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new SavedQuest { QuestId = "mission_mai_e1m2_q#80", QuestState = 2 }]
        }, tables.Missions);
        interest.InitializeScene(lv001, "map01_lv001", tables.GetSceneId("map01_lv001"),
            new Vector(429.26f, 106.06f, 258.09f), new Vector(), resetDead: true);

        Assert.False(interest.IsEntityVisible(70625));
        Assert.False(interest.IsEntityVisible(70626));

        // Finish q#80 dialog -> advances to q#90 (KillSpecificEnemy [70625, 70626])
        var dialogRes = interest.Missions.EvaluateDialogConditions("dlg_e1m2q8", tables.Missions, null);
        Assert.True(dialogRes.HasAnyChange);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#90"));

        var reqEnemies = interest.Missions.GetRequiredEnemyIds(tables.Missions, "map01_lv001");
        Assert.Contains(70625UL, reqEnemies);
        Assert.Contains(70626UL, reqEnemies);

        var enter = interest.RevealEntities(lv001, reqEnemies);
        Assert.NotNull(enter?.Detail);
        Assert.Equal(2, enter!.Detail!.MonsterList.Count);
        Assert.True(interest.IsEntityVisible(70625));
        Assert.True(interest.IsEntityVisible(70626));

        var kill1 = interest.Missions.EvaluateEnemyKilledConditions("map01_lv001", 70625, tables.Missions, null);
        Assert.True(kill1.HasAnyChange);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#90"));

        var kill2 = interest.Missions.EvaluateEnemyKilledConditions("map01_lv001", 70626, tables.Missions, null);
        Assert.True(kill2.HasAnyChange);
        Assert.True(interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m2_q#90", tables.Missions));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#100"));

        // Verify q#100 reveals hidden interactive 70717 (reward_quest_e1m2_pole) and completes on pickup
        Assert.False(interest.IsEntityVisible(70717));
        var reqItems = interest.Missions.GetRequiredItemIds(tables.Missions, "map01_lv001");
        Assert.Contains("item_port_power_pole_2", reqItems);
        var rewardInters = lv001.FindHiddenQuestRewardInteractives(reqItems, tables.Rewards);
        Assert.Contains(70717UL, rewardInters);

        var enterPole = interest.RevealEntities(lv001, rewardInters);
        Assert.NotNull(enterPole?.Detail);
        Assert.Contains(enterPole!.Detail!.InteractiveList, i => i.OriginId == 70717);
        Assert.True(interest.IsEntityVisible(70717));

        var modStack = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInst = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBag = new List<ScdItemGrid>();
        foreach (var b in tables.Rewards["reward_quest_e1m2_pole"].ItemBundles)
            interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, tables, modStack, addedInst, modBag);

        var itemRes = interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, null);
        Assert.True(itemRes.HasAnyChange);
        Assert.True(interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m2_q#100", tables.Missions));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#110"));
    }

    [Fact]
    public void Quest112h2_RequiresRealPowerConnectionToBuildingInArea()
    {
        string assetsRoot = ResolveAssetsRoot();
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);
        var lvData = new LevelDataLoader();
        lvData.LoadFromAssets(assetsRoot);

        Assert.True(tables.TryGetBuildingItemId("power_pole_2", out var poleItem));
        Assert.Equal("item_port_power_pole_2", poleItem);

        var interest = new SceneInterestManager();
        interest.ResetToPrologue(tables);
        interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new SavedQuest { QuestId = "mission_mai_e1m2_q#112h2", QuestState = 2 }]
        }, tables.Missions);
        FactoryBootstrap.Ensure(interest.Inventory, tables, lvData);
        var source = interest.Inventory.FactoryNodes.Single(n => n.TemplateId == "power_terminal_1");

        // Outside building_area_e1m2 -> does not complete
        interest.Inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = interest.Inventory.AllocateFactoryNodeId(),
            NodeType = 2,
            TemplateId = "power_pole_2",
            SceneName = "map01_lv001",
            WorldPosition = new SavedVector3 { X = 100f, Y = 100f, Z = 100f }
        });
        var outsideRes = interest.Missions.EvaluateBuildingConditions(interest.Inventory, tables.Missions, lvData, null, tables);
        Assert.False(outsideRes.HasAnyChange);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#112h2"));

        // A relay inside the area is still incomplete until actually connected to supply.
        interest.Inventory.FactoryNodes.Add(new SavedFactoryNode
        {
            NodeId = interest.Inventory.AllocateFactoryNodeId(),
            NodeType = 2,
            TemplateId = "power_pole_2",
            SceneName = "map01_lv001",
            WorldPosition = new SavedVector3 { X = 431.12f, Y = 106.04f, Z = 258.52f }
        });
        var insideRes = interest.Missions.EvaluateBuildingConditions(interest.Inventory, tables.Missions, lvData, null, tables);
        Assert.False(insideRes.HasAnyChange);
        var relay = interest.Inventory.FactoryNodes.Last();
        interest.Inventory.FactoryConnections.Add(new SavedFactoryConnection { Index = 1,
            SceneName = "map01_lv001", Type = 0, Ports = [
                new() { Type = 1, Id = source.NodeId * 100UL + 1 },
                new() { Type = 1, Id = relay.NodeId * 100UL + 1 }] });
        insideRes = interest.Missions.EvaluateBuildingConditions(interest.Inventory, tables.Missions, lvData, null, tables);
        Assert.True(insideRes.HasAnyChange);
        Assert.True(interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m2_q#112h2", tables.Missions));
    }
}
