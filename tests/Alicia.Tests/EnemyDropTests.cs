using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class EnemyDropTests
{
    private static readonly string[] DropModels = ["int_drop_gem", "int_drop_ergori", "int_drop_monstercore"];
    private static readonly int[] SpawnPackets = [263, 21, 264, 32];

    [Fact]
    public void LegacyDroppedGem_KeepsInstanceTermsAndWeaponLinkWithVisibleItemTemplate()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        var weapon = inventory.AddWeapon("wpn_0015", 0);
        var gem = inventory.AddGem("item_gem_0021_level11_20", 0, 0);
        InventoryManager.SetGemTerms(gem, ["gst3", "GAT_BaseMultiplier_Def_Extra_All"], tables);
        Assert.NotNull(inventory.AttachGem(weapon.InstId, gem.InstId));
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.True(restored.ReconcileGemItemTemplates(tables));
        Assert.False(restored.ReconcileGemItemTemplates(tables));
        var wire = Assert.Single(restored.BuildFullBagSync(tables).Depot[(int)ItemDepotType.WeaponGem].InstList);
        Assert.Equal("item_gem_0021_rarity3", wire.Id);
        Assert.Equal(wire.Id, wire.Inst!.Gem!.TemplateId);
        Assert.Equal(gem.InstId, wire.Inst.InstId);
        Assert.Equal(gem.Terms, wire.Inst.Gem.Terms);
        Assert.Equal(weapon.InstId, wire.Inst.Gem.WeaponId);
        Assert.Equal(gem.InstId, restored.DetachGem(weapon.InstId)!.DetachGemId);
        Assert.NotNull(restored.AttachGem(weapon.InstId, gem.InstId));
    }

    [Fact]
    public async Task MonsterAndChestLootSurvivesReloadAndIsGrantedOnlyOnInteraction()
    {
        const ulong id = 21455;
        const string map = "map01_lv006";
        const string material = "item_drop_ergori_1";
        const string gem = "item_gem_0042_rarity3";
        const string core = "item_core_0042";
        var root = Directory.CreateTempSubdirectory("alicia-enemy-drops-");
        using var isolation = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var player = new SceneInterestManager { Uid = "enemy-drop-test", IsAuthenticated = true };

        void Load(WorldSaveState world, InventorySaveState inventory)
        {
            player.LoadSaves(player.Uid, world, inventory, new(), new(), transport.Tables);
            player.InitializeScene(transport.LevelData.GetScene(world.SceneName), world.SceneName,
                transport.Tables.GetSceneId(world.SceneName), player.Position, new(), false);
        }

        async Task<List<(int Cmd, byte[] Body)>> Dispatch<T>(CmdId command, T packet)
        {
            using var request = new MemoryStream();
            Serializer.Serialize(request, packet);
            using var output = new MemoryStream();
            using var roll = new DiagnosticExecution(new DiagnosticStep { RandomSeed = 35, UtcTime = DateTimeOffset.UnixEpoch });
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(server, [output, (int)command, request.ToArray(), new CsHead { UpSeqId = 37 },
                    player.Uid, player, CancellationToken.None])!;
            var frames = new List<(int, byte[])>();
            byte[] raw = output.ToArray();
            for (int at = 0; at < raw.Length;)
            {
                int headerSize = raw[at], bodySize = raw[at + 1] | (raw[at + 2] << 8);
                int header = at + 3, body = header + headerSize;
                frames.Add((Serializer.Deserialize<CsHead>(raw.AsSpan(header, headerSize)).MsgId, raw[body..(body + bodySize)]));
                at = body + bodySize;
            }
            return frames;
        }

        Task<List<(int Cmd, byte[] Body)>> Kill() => Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = id });
        Task<List<(int Cmd, byte[] Body)>> Move(Vector pos, ulong? actor = null) =>
            Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
                { MoveInfo = [new() { ObjId = actor ?? player.LeaderObjId, MotionInfo = new() { Position = pos } }] });
        SceneInteractive[] Drops(List<(int Cmd, byte[] Body)> packets) => packets
            .Where(f => f.Cmd == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Serializer.Deserialize<ScObjectEnterView>(f.Body.AsSpan()).Detail!.InteractiveList)
            .Where(v => v.Properties.ContainsKey("item_id") &&
                v.CommonInfo!.TemplateId.StartsWith("int_drop_", StringComparison.Ordinal)).ToArray();
        Task<List<(int Cmd, byte[] Body)>> Pick(ulong objectId, string eventName = "pick_normal") =>
            Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
                { Id = objectId, SceneName = player.CurrentScene, EventName = eventName });

        try
        {
            Load(new() { SceneName = map, PosX = 634, PosY = 51, PosZ = 384 }, new());
            Assert.True(player.IsEntityVisible(id));
            string blockedRoot = Path.Combine(root.FullName, "blocked");
            File.WriteAllText(blockedRoot, "");
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
                Assert.Empty(await Kill());
            Assert.True(player.IsEntityVisible(id));
            Assert.False(player.IsEntityDead(id));
            Assert.Equal(0, player.Inventory.GetTotalCount(material));

            player.Visibility.ObserveEnemyDropPosition(id, new(632, 51, 380));
            var frames = await Kill();
            Assert.Equal(SpawnPackets, frames.Take(4).Select(f => f.Cmd));
            Assert.DoesNotContain(frames, f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            var source = Serializer.Deserialize<ScRewardToSceneBegin>(frames[0].Body.AsSpan());
            Assert.Equal(2, source.RewardSourceType);
            Assert.Equal("eny_0042_erhedge", source.SourceTemplateId);
            var visuals = Serializer.Deserialize<ScObjectEnterView>(frames[1].Body.AsSpan()).Detail!.InteractiveList;
            Assert.Equal(DropModels, visuals.Select(v => v.CommonInfo!.TemplateId));
            Assert.Equal(new[] { gem, material, core }, visuals.Select(v => Assert.Single(v.Properties["item_id"].ValueStringList)));
            Assert.All(visuals, v => Assert.Equal(1, Assert.Single(v.Properties["count"].ValueIntList)));
            Assert.All(visuals, v => Assert.Equal(632, v.CommonInfo!.Position!.X));
            Assert.Equal(0, player.Inventory.GetTotalCount(material));
            Assert.Single(PlayerSaveManager.LoadWorld(player.Uid, out _).GroundLoot!);

            Load(PlayerSaveManager.LoadWorld(player.Uid, out _), PlayerSaveManager.LoadInventory(player.Uid));
            Assert.True(player.IsEntityDead(id));
            Assert.DoesNotContain(await Kill(), f => f.Cmd is 263 or 264);
            var restored = await Move(new(633, 51, 384));
            Assert.Contains(restored, f => f.Cmd == 263);
            Assert.DoesNotContain(restored, f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            ulong originalViewId = Drops(restored)[0].CommonInfo!.Id;
            Assert.DoesNotContain(await Pick(originalViewId), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Contains(await Move(new(690, 51, 384)), f => f.Cmd == (int)CmdId.ScObjectLeaveView);
            var visible = Drops(await Move(new(633, 51, 384)));
            ulong visibleId = visible[0].CommonInfo!.Id;
            Assert.DoesNotContain(await Move(new(632, 51, 380), actor: id), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.DoesNotContain(await Move(new(632, 51, 380)), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.DoesNotContain(await Pick(originalViewId), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.DoesNotContain(await Pick(visibleId, "unsupported"), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
                Assert.DoesNotContain(await Pick(visibleId), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Equal(0, player.Inventory.GetTotalCount(material));
            var pickedUp = await Pick(visibleId);
            Assert.Contains(pickedUp, f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Contains(pickedUp, f => f.Cmd == (int)CmdId.ScObjectLeaveView);
            Assert.DoesNotContain(await Pick(visibleId), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Equal(0, player.Inventory.GetTotalCount(material));
            Assert.Equal(1, player.Inventory.GetTotalCount(gem));
            Assert.Equal(2, Assert.Single(PlayerSaveManager.LoadWorld(player.Uid, out _).GroundLoot!).Items.Count);
            var pickedGem = Assert.Single(pickedUp.Where(f => f.Cmd == (int)CmdId.ScItemBagSyncModify)
                .SelectMany(f => Serializer.Deserialize<ScItemBagSyncModify>(f.Body.AsSpan()).Depot[(int)ItemDepotType.WeaponGem].InstList));
            Assert.Equal(gem, pickedGem.Id);
            Assert.Equal(gem, pickedGem.Inst!.Gem!.TemplateId);
            Assert.True(transport.Tables.Items.ContainsKey(gem));
            foreach (var other in visible.Skip(1))
                Assert.Contains(await Pick(other.CommonInfo!.Id), f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Equal(1, player.Inventory.GetTotalCount(material));
            Assert.Equal(1, player.Inventory.GetTotalCount(core));
            Assert.Null(PlayerSaveManager.LoadWorld(player.Uid, out _).GroundLoot);
            Load(PlayerSaveManager.LoadWorld(player.Uid, out _), PlayerSaveManager.LoadInventory(player.Uid));
            Assert.DoesNotContain(await Move(new(632.3f, 51, 380)), f => f.Cmd is 263 or (int)CmdId.ScItemBagSyncModify);

            var chest = transport.LevelData.GetScene("map01_lv005")!.InteractivesById[60125];
            var position = chest.Position;
            Load(new() { SceneName = "map01_lv005", PosX = position.X + 3.5f, PosY = position.Y, PosZ = position.Z }, new());
            Assert.True(player.IsEntityVisible(chest.LevelLogicId));
            var open = new CsSceneInteractiveEventTrigger
                { Id = chest.LevelLogicId, SceneName = "map01_lv005", EventName = "default" };
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
                Assert.DoesNotContain(await Dispatch(CmdId.CsSceneInteractiveEventTrigger, open), f => f.Cmd is 263 or 101);
            var opened = await Dispatch(CmdId.CsSceneInteractiveEventTrigger, open);
            Assert.Contains(opened, f => f.Cmd == 263);
            Assert.DoesNotContain(opened, f => f.Cmd == (int)CmdId.ScSceneCollectionSync);
            var chestCollection = Serializer.Deserialize<ScSceneCollectionModify>(
                Assert.Single(opened, f => f.Cmd == (int)CmdId.ScSceneCollectionModify).Body.AsSpan());
            Assert.Equal(("map01_lv005", chest.EntityDataIdKey, 1),
                (chestCollection.SceneName, chestCollection.PrefabId, chestCollection.Count));
            Assert.DoesNotContain(opened, f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.DoesNotContain(await Dispatch(CmdId.CsSceneInteractiveEventTrigger, open), f => f.Cmd is 263 or 101);
            var chestDrop = Assert.Single(PlayerSaveManager.LoadWorld(player.Uid, out _).GroundLoot!);
            Assert.Equal(GroundLoot.Interactive, chestDrop.SourceType);
            Assert.Equal(chest.LevelLogicId, chestDrop.SourceEntityId);
            var legacyOpen = PlayerSaveManager.LoadWorld(player.Uid, out _);
            legacyOpen.GroundLoot = [chestDrop with { SourceEntityId = 0 }];
            var legacyInventory = PlayerSaveManager.LoadInventory(player.Uid);
            Load(legacyOpen, legacyInventory);
            var loadedChest = await Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = legacyOpen.SceneName });
            var chestLoot = Drops(loadedChest);
            Assert.True(player.IsEntityVisible(chest.LevelLogicId));
            Assert.DoesNotContain(await Dispatch(CmdId.CsSceneInteractiveEventTrigger, open), f => f.Cmd is 263 or 101);
            Assert.DoesNotContain(await Move(new(position.X + 2, position.Y, position.Z)),
                f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
                Assert.DoesNotContain(await Pick(chestLoot[0].CommonInfo!.Id),
                    f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.True(player.IsEntityVisible(chest.LevelLogicId));
            var chestPickup = new List<(int Cmd, byte[] Body)>();
            foreach (var reward in chestLoot)
                chestPickup.AddRange(await Pick(reward.CommonInfo!.Id));
            Assert.Contains(chestPickup, f => f.Cmd == (int)CmdId.ScItemBagSyncModify);
            Assert.Contains(chestPickup.Where(f => f.Cmd == (int)CmdId.ScObjectLeaveView)
                .SelectMany(f => Serializer.Deserialize<ScObjectLeaveView>(f.Body.AsSpan()).ObjList),
                entry => entry.ObjId == chest.LevelLogicId);
            Assert.False(player.IsEntityVisible(chest.LevelLogicId));
            foreach (var item in chestDrop.Items.GroupBy(item => item.ItemId))
            {
                long received = item.Key switch
                {
                    RewardWallet.Gold => player.Wallet.Gold,
                    RewardWallet.Diamond => player.Wallet.Diamond,
                    _ => player.Inventory.GetTotalCount(item.Key)
                };
                Assert.Equal(item.Sum(x => x.Count), received);
            }
            Assert.Contains(chestPickup, f => f.Cmd == (int)CmdId.ScSyncWallet);
            Assert.Null(PlayerSaveManager.LoadWorld(player.Uid, out _).GroundLoot);
            var looted = PlayerSaveManager.LoadWorld(player.Uid, out _);
            Assert.Contains(chest.LevelLogicId, looted.HiddenEntitiesByScene![looted.SceneName]);
            Load(looted, PlayerSaveManager.LoadInventory(player.Uid));
            Assert.False(player.IsEntityVisible(chest.LevelLogicId));

            looted.HiddenEntitiesByScene = null;
            Load(looted, legacyInventory);
            await Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = looted.SceneName });
            Assert.False(player.IsEntityVisible(chest.LevelLogicId));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
