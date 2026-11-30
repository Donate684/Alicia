using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class EquipmentSlotTests
{
    [Theory]
    [InlineData("item_unit_t1_parts_body_01", 1)]
    [InlineData("item_unit_t1_parts_hand_01", 0)]
    [InlineData("item_unit_t1_parts_edc_01", 2)]
    public void RealGrants_UseCharacterSlot_NotShowingTypeOrPartType(string item, int expected)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.GrantToBagOrDepot(item, 1, tables, [], [], []);
        var equip = Assert.Single(inventory.Equips.Values);
        Assert.Equal(expected, equip.Slot);
        Assert.True(EquipmentSlots.IsCompatible(tables.Equips[item].PartType, equip.Slot));
    }

    [Fact]
    public void LegacyShowingTypeAndPartTypeBindings_RepairWithoutLosingItemsOrEnhancedAttributes()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { Equips = [
            new() { InstId = 1, TemplateId = "item_unit_t05_suit_01_hand_01", Slot = 8, EquipCharId = 1 },
            new() { InstId = 2, TemplateId = "item_unit_t1_suit_03_body_01", Slot = 0, EquipCharId = 1, Attrs = [new() { AttrType = 1, ModifierType = 7, ModifierValue = 123.456 }] },
            new() { InstId = 3, TemplateId = "item_unit_t1_suit_01_hand_01", Slot = 8, EquipCharId = 2 },
            new() { InstId = 4, TemplateId = "item_unit_t1_parts_body_01", Slot = 9 },
            new() { InstId = 5, TemplateId = "item_unit_t1_suit_03_body_01", Slot = 9 },
            new() { InstId = 6, TemplateId = "item_unit_t1_parts_edc_01", Slot = 10, EquipCharId = 1 },
            new() { InstId = 7, TemplateId = "item_unit_t1_parts_edc_02", Slot = 10, EquipCharId = 1 }] }, tables);
        Assert.Equal(2UL, inventory.GetEquippedCols(1)[0]); // Reproduces screenshot: armor occupies Gloves.
        Assert.True(inventory.ReconcileEquipmentSlots(tables));
        Assert.Equal(1UL, inventory.GetEquippedCols(1)[0]);
        Assert.Equal(2UL, inventory.GetEquippedCols(1)[1]);
        Assert.Equal(6UL, inventory.GetEquippedCols(1)[2]);
        Assert.Equal(7UL, inventory.GetEquippedCols(1)[3]);
        Assert.Equal(3UL, inventory.GetEquippedCols(2)[0]);
        Assert.Equal(7, inventory.Equips.Count);
        Assert.Equal(123.456, inventory.Equips[2].Attrs[0].ModifierValue);
        Assert.False(inventory.ReconcileEquipmentSlots(tables));
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Equal(inventory.GetEquippedCols(1), restored.GetEquippedCols(1));
        Assert.False(restored.ReconcileEquipmentSlots(tables));
    }

    [Fact]
    public void BothKitSlots_MoveSameCharacterAndTransferOwner_KeepBindingsAndSuitCountsConsistent()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        var first = inventory.AddEquip("item_unit_t1_suit_01_edc_01", 2, [], 0);
        var second = inventory.AddEquip("item_unit_t2_suit_01_edc_01", 2, [], 0);
        Assert.NotNull(inventory.EquipGear(1, 2, first.InstId, tables));
        Assert.NotNull(inventory.EquipGear(1, 3, second.InstId, tables));
        Assert.Equal(2, inventory.ComputeSuitInfo(1, tables)["suit_atkup_01"]);
        var move = inventory.EquipGear(1, 3, first.InstId, tables)!;
        Assert.Equal(1UL, move.PutOffCharId);
        Assert.False(inventory.GetEquippedCols(1).ContainsKey(2));
        Assert.Equal(first.InstId, inventory.GetEquippedCols(1)[3]);
        Assert.Equal(0UL, second.EquipCharId);
        var transfer = inventory.EquipGear(2, 2, first.InstId, tables)!;
        Assert.Equal(1UL, transfer.PutOffCharId);
        Assert.Empty(transfer.OldOwnerSuitInfo); Assert.Empty(inventory.GetEquippedCols(1));
        Assert.Equal(first.InstId, inventory.GetEquippedCols(2)[2]);
        inventory.UnequipGear(2, 2, tables); Assert.Equal(0UL, first.EquipCharId);
    }

    [Fact]
    public void ConflictingLegacyBodyBindings_PreserveValidSlotAndReturnExtraItemToDepot()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { Equips = [
            new() { InstId = 1, TemplateId = "item_unit_t1_parts_body_01", Slot = 9, EquipCharId = 1 },
            new() { InstId = 2, TemplateId = "item_unit_t1_suit_03_body_01", Slot = 1, EquipCharId = 1 }] }, tables);
        Assert.True(inventory.ReconcileEquipmentSlots(tables));
        Assert.Equal(2UL, inventory.GetEquippedCols(1)[1]); Assert.Equal(0UL, inventory.Equips[1].EquipCharId);
        Assert.Equal(2, inventory.Equips.Count);
        Assert.False(inventory.ReconcileEquipmentSlots(tables));
    }

    [Theory]
    [InlineData(0, 30)]
    [InlineData(8, 30)]
    [InlineData(1, 1)]
    [InlineData(1, 30)]
    public async Task ActualPuton_ValidatesBodySlotAndOriginalMinimumWearLevel(int slot, int level)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-gear-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var player = new SceneInterestManager { Uid = "gear-test" }; player.EnsureCharProfilesAndTeams(tables);
            player.GetCharProfileByObjId(1)!.Level = level;
            var armor = player.Inventory.AddEquip("item_unit_t1_parts_body_01", 1, [], 0);
            using var input = new MemoryStream();
            Serializer.Serialize(input, new CsEquipPuton { CharId = 1, SlotId = slot, EquipId = armor.InstId });
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleEquipPutonAsync", flags)!.Invoke(server,
                [output, input.ToArray(), new CsHead { UpSeqId = 45 }, player, CancellationToken.None])!;
            byte[] bytes = output.ToArray(); var frames = new List<(CsHead Head, byte[] Body)>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            var reply = Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScEquipPuton);
            Assert.Equal(45UL, reply.Head.UpSeqId);
            bool valid = slot == 1 && level >= 10;
            Assert.Equal(valid ? armor.InstId : 0UL, Read<ScEquipPuton>(reply.Body).EquipId);
            Assert.Equal(valid ? 1UL : 0UL, armor.EquipCharId);
            Assert.Equal(!valid, frames.Any(f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode));
            if (valid) Assert.Equal(1, Assert.Single(PlayerSaveManager.LoadInventory(player.Uid).Equips).Slot);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));

    [Fact]
    public async Task NormalLogin_RepairsLegacyArmorAndGlovesBeforeFullCharacterSync_AndPersistsOnce()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        ((LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!).LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-gear-login-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            const string uid = "gear-login";
            PlayerSaveManager.SaveWorld(uid, WorldSaveState.CreateNewStarter());
            PlayerSaveManager.SaveInventory(uid, new() { Equips = [
                new() { InstId = 1, TemplateId = "item_unit_t05_suit_01_hand_01", Slot = 8, EquipCharId = 1 },
                new() { InstId = 2, TemplateId = "item_unit_t1_suit_03_body_01", Slot = 0, EquipCharId = 1 }] });
            for (int attempt = 0; attempt < 2; attempt++)
            {
                using var input = new MemoryStream(); Serializer.Serialize(input, new CsLogin { Uid = uid });
                using var output = new MemoryStream();
                var player = new SceneInterestManager();
                await (Task)typeof(GameServer).GetMethod("HandleLoginAsync", flags)!.Invoke(server,
                    [output, input.ToArray(), new CsHead { UpSeqId = 1 }, player, CancellationToken.None])!;
                byte[] bytes = output.ToArray(); CharInfo? character = null;
                for (int offset = 0; offset < bytes.Length;)
                {
                    int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                    var head = Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]);
                    if (head.MsgId == (int)CmdId.ScSyncCharBagInfo)
                        character = Assert.Single(Read<ScSyncCharBagInfo>(bytes[(offset + 3 + h)..(offset + 3 + h + b)]).CharInfo, c => c.ObjId == 1);
                    offset += 3 + h + b;
                }
                Assert.NotNull(character);
                Assert.Equal(1UL, character.EquipCol[0]); Assert.Equal(2UL, character.EquipCol[1]);
                var saved = PlayerSaveManager.LoadInventory(uid);
                Assert.Equal(2, saved.Equips.Count);
                Assert.Equal(1, Assert.Single(saved.Equips, e => e.InstId == 2).Slot);
                Assert.False(player.Inventory.ReconcileEquipmentSlots(tables));
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
