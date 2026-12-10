using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class BlueprintCraftTests
{
    [Fact]
    public void ManualMedicinesUnlockFromTheirOwnMaterialAndStayUnlockedAfterItIsSpent()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new(), tables);
        Assert.Contains("handwork_plant_moss_powder_1", inventory.UnlockedFormulas);
        var gated = tables.ManualCrafts.Values.Where(formula => formula.UnlockItemId.Length > 0 &&
            formula.Ingredients.Any(item => item.Id == formula.UnlockItemId)).ToArray();
        Assert.Equal(8, gated.Length);
        foreach (var group in gated.GroupBy(formula => formula.UnlockItemId))
        {
            inventory.FactoryItems[group.Key] = 1;
            Assert.Equal(group.Select(formula => formula.Id).Order(), inventory.UnlockOwnedBlueprintFormulas(tables).Order());
            Assert.Equal(1, inventory.GetDepotCount(group.Key));
            inventory.FactoryItems.Remove(group.Key);
        }

        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.All(gated, formula => Assert.Contains(formula.Id, restored.BuildFactorySyncPacket(tables).FormulaMan!.Unlocked));
        Assert.DoesNotContain("handwork_unit_05_1", restored.UnlockedFormulas);
    }

    [Fact]
    public void BlueprintOwnership_UnlocksOnlyItsThreeRecipes_AndSurvivesReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { FactoryItems = new() { ["item_originium_ore"] = 10 } }, tables);
        Assert.Empty(inventory.UnlockOwnedBlueprintFormulas(tables));
        inventory.FactoryItems["item_bp_handwork_equip_1"] = 1;
        var unlocked = inventory.UnlockOwnedBlueprintFormulas(tables);
        Assert.Equal(3, unlocked.Count);
        Assert.Contains("handwork_crystal_shell_1", unlocked);
        Assert.Contains("handwork_unit_05_1", unlocked);
        Assert.Contains("handwork_unit_05_2", unlocked);
        Assert.Equal(1, inventory.GetDepotCount("item_bp_handwork_equip_1"));
        Assert.Empty(inventory.UnlockOwnedBlueprintFormulas(tables));
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Empty(restored.UnlockOwnedBlueprintFormulas(tables));
        Assert.Contains("handwork_unit_05_2", restored.BuildFactorySyncPacket(tables).FormulaMan!.Unlocked);
    }
}

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GearBlueprint_LiveRewardOrLegacySave_UnlocksBeforeGuide_AndCraftsRealGear(bool alreadyOwned)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 250, PosY = 100, PosZ = 283,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveInventory(_testUid, new InventorySaveState
        {
            FactoryItems = new()
            {
                ["item_plant_tundra_wood"] = 5, ["item_crystal_shell"] = 5,
                ["item_bp_handwork_equip_1"] = alreadyOwned ? 1 : 0
            }
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4",
            alreadyOwned ? "mission_mai_e1m4_q#10-1" : "mission_mai_e1m4_q#10"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var inventory = Deserialize<ScItemBagSync>(Assert.Single(login, f => f.Head.MsgId == (int)CmdId.ScItemBagSync).Body);
        Assert.False(inventory.FactoryDepot!.StackableItems.ContainsKey("item_bp_handwork_equip_1"));
        var formulas = Deserialize<ScFactorySync>(Assert.Single(login, f => f.Head.MsgId == (int)CmdId.ScFactorySync).Body)
            .FormulaMan!.Unlocked;
        if (alreadyOwned) Assert.Contains("handwork_unit_05_2", formulas);
        else Assert.DoesNotContain("handwork_unit_05_2", formulas);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        if (!alreadyOwned)
        {
            await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4,
                new CsFinishDialog { DialogId = "dlg_e1m4q10", TrunkIdList = ["dlg_e1m4q10_001"] });
            await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
            var granted = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
            int formulaIndex = granted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyFormulaMan);
            int guideIndex = granted.FindIndex(f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup &&
                Deserialize<ScAcceptGuideGroup>(f.Body).GuideGroupId == "guide_group_hdwork_equip");
            Assert.True(formulaIndex >= 0 && guideIndex > formulaIndex);
            Assert.Contains("handwork_unit_05_2", Deserialize<ScFactoryModifyFormulaMan>(granted[formulaIndex].Body).NewUnlocked);
            Assert.Contains(granted.Skip(formulaIndex + 1).Take(guideIndex - formulaIndex - 1),
                f => f.Head.MsgId == (int)CmdId.ScFactoryModify);
        }
        await SendFrameAsync(_stream, CmdId.CsFactoryManuallyWorkAppend, 6,
            new CsFactoryManuallyWorkAppend { FormulaId = "handwork_unit_05_2", Count = 1 });
        await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
        var crafted = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains(crafted, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var queued = Deserialize<ScFactoryModifyManuallyWork>(
            Assert.Single(crafted, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyManuallyWork && f.Head.UpSeqId == 6).Body);
        Assert.Equal("handwork_unit_05_2", Assert.Single(queued.Queue).Id);
        Assert.Empty(PlayerSaveManager.LoadInventory(_testUid).Equips);

        var finished = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryModifyManuallyWork, TimeSpan.FromSeconds(6));
        Assert.Empty(Deserialize<ScFactoryModifyManuallyWork>(finished.Last().Body).Queue);
        Assert.Contains(finished, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var saved = PlayerSaveManager.LoadInventory(_testUid);
        var gear = Assert.Single(saved.Equips);
        Assert.Equal("item_unit_t05_suit_01_hand_01", gear.TemplateId);
        Assert.True(gear.InstId > 0);
        Assert.Equal(0, saved.FactoryItems.GetValueOrDefault("item_plant_tundra_wood"));
        Assert.Equal(0, saved.FactoryItems.GetValueOrDefault("item_crystal_shell"));
        Assert.Equal(1, saved.SpecialItems.GetValueOrDefault("item_bp_handwork_equip_1"));
        Assert.DoesNotContain("item_bp_handwork_equip_1", saved.FactoryItems.Keys);
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#10-1" && q.QuestState == 2);
        await SendFrameAsync(_stream, CmdId.CsFactoryManuallyWorkAppend, 8,
            new CsFactoryManuallyWorkAppend { FormulaId = "handwork_unit_05_2", Count = 1 });
        await SendFrameAsync(_stream, CmdId.CsPing, 9, new CsPing());
        var insufficient = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(insufficient, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        Assert.Single(PlayerSaveManager.LoadInventory(_testUid).Equips);
    }
}
