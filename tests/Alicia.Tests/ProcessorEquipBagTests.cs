using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    [Fact]
    public async Task ActivePpeCraft_GoesToGearDepotAndUnlocksAndrewsDialogueAfterReply()
    {
        using var f = new Fixture();
        const string quest = "mission_mai_e1m9_q#d0d86f";
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"];
        f.Fund(recipe, 1);
        f.Interest.BindMissionCatalog(f.Tables.Missions);
        f.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), f.Tables.Missions);
        f.Interest.Inventory.AddEquip("item_unit_t1_parts_body_01", 1, [], 1);
        f.Interest.Missions.EvaluateItemConditions(f.Interest.Inventory, f.Tables.Missions, null);
        Assert.True(f.Interest.Missions.IsQuestProcessing(quest));
        var frames = await f.Send(f.Equip(recipe.Id), 231, 299);
        var equip = Assert.Single(f.Interest.Inventory.Equips.Values, e => e.TemplateId == recipe.Outcome!.Id);
        var delta = Read<ScItemBagSyncModify>(frames.First(p => p.Head.MsgId == 101).Body);
        var grid = Assert.Single(delta.Depot[(int)ItemDepotType.Equip].InstList);
        Assert.Null(equip.BagGridIndex);
        Assert.DoesNotContain(delta.Bag?.Grids ?? [], g => g.Id == equip.TemplateId);
        Assert.Equal(equip.InstId, grid.Inst!.InstId);
        Assert.Equal(equip.Attrs.Select(a => a.ModifierValue), grid.Inst.Equip!.Attrs.Select(a => a.ModifierValue));
        int reply = frames.FindIndex(p => p.Head.MsgId == 234);
        Assert.True(frames.FindIndex(p => p.Head.MsgId == 116) > reply);
        Assert.False(f.Interest.Missions.IsQuestProcessing(quest));
        Assert.True(f.Interest.Missions.IsQuestProcessing("mission_mai_e1m9_q#d0d87f"));
        Assert.DoesNotContain(PlayerSaveManager.LoadMissions(f.Interest.Uid).Quests, q => q.QuestId == quest && q.QuestState == 2);
        Assert.Equal(0, f.Interest.Inventory.GetBagCount(equip.TemplateId));
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(equip.TemplateId));
        Assert.Equal(1, f.Interest.Inventory.GetDepotCount(equip.TemplateId));
        var inventory = new InventoryManager(); inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        var full = inventory.BuildFullBagSync(f.Tables);
        Assert.Equal(equip.InstId, Assert.Single(full.Depot[(int)ItemDepotType.Equip].InstList,
            g => g.Id == equip.TemplateId).Inst!.InstId);
    }

    [Fact]
    public async Task EquipmentCraftUsesGearDepotEvenWithFullBackpack()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"];
        var state = f.Interest.ExportInventorySave();
        state.BagGrids = Enumerable.Range(0, 30).Select(i => new SavedBagGrid
            { GridIndex = i, Id = "item_quartz_sand", Count = 50 }).ToList();
        f.Interest.Inventory.LoadFromSave(state, f.Tables);
        f.Fund(recipe, 1);
        var frames = await f.Send(f.Equip(recipe.Id), 231, 1);
        var reply = Read<ScFactoryProcessorRet>(frames.Single(p => p.Head.MsgId == 234).Body);
        var equip = Assert.Single(f.Interest.Inventory.Equips.Values);
        Assert.Equal(equip.InstId, Assert.Single(reply.NewItems).Inst!.InstId);
        Assert.Null(equip.BagGridIndex);
        var delta = Read<ScItemBagSyncModify>(frames.Single(p => p.Head.MsgId == 101).Body);
        Assert.Equal(equip.InstId, Assert.Single(delta.Depot[(int)ItemDepotType.Equip].InstList).Inst!.InstId);
        Assert.Equal(30, f.Interest.Inventory.BuildFullBagSync(f.Tables).Bag!.Grids.Count);
    }
    [Fact]
    public async Task EquipmentLockAndStash_UseActualInstance_AndRollbackFailedWrites()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"]; f.Fund(recipe, 1);
        await f.Send(f.Equip(recipe.Id), 231, 1);
        var legacy = f.Interest.ExportInventorySave();
        Assert.Single(legacy.Equips).BagGridIndex = 0;
        f.Interest.Inventory.LoadFromSave(legacy, f.Tables);
        var e = Assert.Single(f.Interest.Inventory.Equips.Values);
        var locked = await f.Send(new CsItemBagSetItemLock { LockInfoList = [new()
            { ItemId = e.TemplateId, InstId = e.InstId, IsLock = true }] }, 72, 2);
        Assert.True(Assert.Single(Read<ScItemBagSetItemLock>(Assert.Single(locked).Body).LockInfoList).IsLock);
        Assert.True(Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).Equips).IsLock);
        int grid = e.BagGridIndex!.Value;
        f.Interest.Inventory.DestroyInBag(new() { [grid] = 1 }, [], []);
        Assert.Single(f.Interest.Inventory.Equips);
        string blocked = Path.Combine(f.Root, "blocked"); File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
        {
            var fail = await f.Send(new CsItemBagBagToFactoryDepot { GridList = [grid] }, 65, 3);
            Assert.True(Read<ScItemBagBagToFactoryDepot>(Assert.Single(fail).Body).NotAllSuccess);
            Assert.Equal(1, f.Interest.Inventory.GetBagCount(e.TemplateId));
            Assert.Equal(0, f.Interest.Inventory.GetDepotCount(e.TemplateId));
        }
        var stash = await f.Send(new CsItemBagBagToFactoryDepot { GridList = [grid] }, 65, 4);
        var delta = Read<ScItemBagSyncModify>(stash.First(p => p.Head.MsgId == 101).Body);
        Assert.Equal(e.InstId, Assert.Single(delta.Depot[(int)ItemDepotType.Equip].InstList).Inst!.InstId);
        Assert.Contains(grid, delta.Bag!.DelList);
        Assert.Equal(0, f.Interest.Inventory.GetBagCount(e.TemplateId));
        Assert.True(Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).Equips).IsLock);
    }

    [Fact]
    public void LegacyBackpackGearMovesToDepotWithSameIdentityAndAttributes()
    {
        using var f = new Fixture();
        const string template = "item_unit_t1_suit_03_body_01";
        var inventory = f.Interest.Inventory;
        var original = inventory.AddEquip(template, 1, [new() { AttrType = 1, ModifierValue = 118 }], 50);
        original.BagGridIndex = 3;
        original.IsLock = true;
        inventory.LoadFromSave(inventory.ExportSave(), f.Tables);
        Assert.Equal(1, inventory.GetBagCount(template));
        Assert.True(inventory.ReconcileEquipmentBagLocations());
        Assert.False(inventory.ReconcileEquipmentBagLocations());
        Assert.Equal(0, inventory.GetBagCount(template));
        Assert.Equal(1, inventory.GetDepotCount(template));
        var moved = Assert.Single(inventory.ExportSave().Equips);
        Assert.Equal(original.InstId, moved.InstId);
        Assert.Equal(118, Assert.Single(moved.Attrs).ModifierValue);
        Assert.True(moved.IsLock);
        Assert.Equal(50, moved.OwnTime);
    }
    [Fact]
    public async Task WeaponSwapRestoresThePreviousEquipmentOnFailedSave_AndCanBeRetried()
    {
        using var f = new Fixture();
        const ulong character = 1;
        var previous = f.Interest.Inventory.AddWeapon("wpn_0024", 1);
        var replacement = f.Interest.Inventory.AddWeapon("wpn_0024", 2);
        f.Interest.Inventory.EquipWeapon(character, previous.InstId);
        Assert.True(PlayerSaveManager.TrySaveInventory(f.Interest.Uid, f.Interest.ExportInventorySave()));
        var request = new CsWeaponPuton { CharId = character, WeaponId = replacement.InstId };

        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
        {
            var rejected = Assert.Single(await f.Send(request, (int)CmdId.CsWeaponPuton, 31));
            Assert.Equal((int)CmdId.ScWeaponPuton, rejected.Head.MsgId);
            Assert.Equal(31UL, rejected.Head.UpSeqId);
            Assert.Equal(0UL, Read<ScWeaponPuton>(rejected.Body).WeaponId);
            Assert.Equal(previous.InstId, f.Interest.Inventory.GetEquippedWeaponId(character));
        }

        Assert.Contains(PlayerSaveManager.LoadInventory(f.Interest.Uid).Weapons,
            weapon => weapon.InstId == previous.InstId && weapon.EquipCharId == character);
        var accepted = Assert.Single(await f.Send(request, (int)CmdId.CsWeaponPuton, 32));
        Assert.Equal(32UL, accepted.Head.UpSeqId);
        var reply = Read<ScWeaponPuton>(accepted.Body);
        Assert.Equal(previous.InstId, reply.OffWeaponId);
        Assert.Equal(replacement.InstId, reply.WeaponId);
        Assert.Contains(PlayerSaveManager.LoadInventory(f.Interest.Uid).Weapons,
            weapon => weapon.InstId == replacement.InstId && weapon.EquipCharId == character);
    }
}
