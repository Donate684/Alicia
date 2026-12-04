using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    [Fact]
    public async Task ActivePpeCraft_IsActualBagInstance_AdvancesOriginalQuest_AfterReply_AndSurvivesMoveTidyStash()
    {
        using var f = new Fixture();
        const string quest = "mission_mai_e1m9_q#d0d86f";
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"];
        f.Fund(recipe, 1);
        f.Interest.BindMissionCatalog(f.Tables.Missions);
        f.Interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), f.Tables.Missions);
        // The old wrongly routed piece is not physical possession; keep it intact in its depot.
        var legacy = f.Interest.Inventory.AddEquip(recipe.Outcome!.Id, 0, [], 1);
        f.Interest.Missions.EvaluateItemConditions(f.Interest.Inventory, f.Tables.Missions, null);
        Assert.True(f.Interest.Missions.IsQuestProcessing(quest));
        var frames = await f.Send(f.Equip(recipe.Id), 231, 299);
        var equip = Assert.Single(f.Interest.Inventory.Equips.Values, e => e.BagGridIndex != null);
        var delta = Read<ScItemBagSyncModify>(frames.First(p => p.Head.MsgId == 101).Body);
        var grid = Assert.Single(delta.Bag!.Grids, g => g.Id == equip.TemplateId);
        Assert.Equal(equip.InstId, grid.Inst!.InstId);
        Assert.Equal(equip.Attrs.Select(a => a.ModifierValue), grid.Inst.Equip!.Attrs.Select(a => a.ModifierValue));
        Assert.DoesNotContain(delta.Bag.DelList, i => i == grid.GridIndex);
        Assert.False(delta.Depot.ContainsKey((int)ItemDepotType.Equip));
        int reply = frames.FindIndex(p => p.Head.MsgId == 234);
        Assert.True(frames.FindIndex(p => p.Head.MsgId == 116) > reply);
        Assert.False(f.Interest.Missions.IsQuestProcessing(quest));
        Assert.DoesNotContain(PlayerSaveManager.LoadMissions(f.Interest.Uid).Quests, q => q.QuestId == quest && q.QuestState == 2);
        Assert.Equal(1, f.Interest.Inventory.GetBagCount(equip.TemplateId));
        Assert.Equal(2, f.Interest.Inventory.GetTotalCount(equip.TemplateId));
        Assert.Equal(1, f.Interest.Inventory.GetDepotCount(equip.TemplateId));
        var inventory = new InventoryManager(); inventory.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        var full = inventory.BuildFullBagSync(f.Tables);
        Assert.Equal(equip.InstId, Assert.Single(full.Bag!.Grids).Inst!.InstId);
        Assert.Equal(legacy.InstId, Assert.Single(full.Depot[(int)ItemDepotType.Equip].InstList).Inst!.InstId);
        var changed = new List<ScdItemGrid>(); var removed = new List<int>();
        inventory.MoveInBag(grid.GridIndex, inventory.BagGridLimit - 1, f.Tables, changed, removed);
        Assert.Equal(equip.InstId, Assert.Single(changed).Inst!.InstId);
        inventory.TidyBag(f.Tables, [], []);
        Assert.Equal(equip.InstId, Assert.Single(inventory.BuildFullBagSync(f.Tables).Bag!.Grids).Inst!.InstId);
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), f.Tables);
        int index = restored.Equips[equip.InstId].BagGridIndex!.Value;
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        Assert.False(restored.MoveBagToFactoryDepot([index], f.Tables, new(), [], [], added));
        Assert.Equal(equip.InstId, Assert.Single(added).Grid.Inst!.InstId);
        Assert.Equal(0, restored.GetBagCount(equip.TemplateId));
        Assert.Equal(2, restored.GetDepotCount(equip.TemplateId));
        Assert.Equal(2, restored.GetTotalCount(equip.TemplateId));
        Assert.Empty(restored.BuildFullBagSync(f.Tables).Bag!.Grids);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EquipmentBagCapacity_IsCheckedBeforeCost_AndConsumedMaterialSlotCanBeReused(bool freesSlot)
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"];
        var state = f.Interest.ExportInventorySave();
        state.BagGrids = Enumerable.Range(0, 30).Select(i => new SavedBagGrid
            { GridIndex = i, Id = "item_quartz_sand", Count = 50 }).ToList();
        if (freesSlot) state.BagGrids[29] = new() { GridIndex = 29, Id = recipe.Ingredients[0].Id, Count = recipe.Ingredients[0].Count };
        f.Interest.Inventory.LoadFromSave(state, f.Tables);
        f.Fund(recipe, 1);
        var before = recipe.Ingredients.Sum(i => f.Interest.Inventory.GetTotalCount(i.Id));
        var frames = await f.Send(f.Equip(recipe.Id), 231, 1);
        var reply = Read<ScFactoryProcessorRet>(frames.Single(p => p.Head.MsgId == 234).Body);
        if (!freesSlot)
        {
            Assert.Empty(reply.NewItems);
            Assert.Empty(f.Interest.Inventory.Equips);
            Assert.Equal(before, recipe.Ingredients.Sum(i => f.Interest.Inventory.GetTotalCount(i.Id)));
            return;
        }
        var equip = Assert.Single(f.Interest.Inventory.Equips.Values);
        Assert.Equal(29, equip.BagGridIndex);
        var delta = Read<ScItemBagSyncModify>(frames.Single(p => p.Head.MsgId == 101).Body);
        Assert.DoesNotContain(29, delta.Bag!.DelList);
        Assert.Equal(equip.InstId, delta.Bag.Grids.Single(g => g.GridIndex == 29).Inst!.InstId);
        // No identity loss when swapping the piece with an occupied ordinary resource slot.
        f.Interest.Inventory.MoveInBag(29, 0, f.Tables, [], []);
        Assert.Equal(0, equip.BagGridIndex);
        Assert.Equal(equip.InstId, f.Interest.Inventory.BuildFullBagSync(f.Tables).Bag!.Grids.Single(g => g.GridIndex == 0).Inst!.InstId);
        equip.IsLock = true;
        f.Interest.Inventory.DestroyInBag(new() { [0] = 1 }, [], []);
        Assert.Contains(equip.InstId, f.Interest.Inventory.Equips.Keys);
        equip.IsLock = false;
        f.Interest.Inventory.DestroyInBag(new() { [0] = 1 }, [], []);
        Assert.DoesNotContain(equip.InstId, f.Interest.Inventory.Equips.Keys);
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(equip.TemplateId));
    }
    [Fact]
    public async Task EquipmentLockAndStash_UseActualInstance_AndRollbackFailedWrites()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_5"]; f.Fund(recipe, 1);
        await f.Send(f.Equip(recipe.Id), 231, 1);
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
