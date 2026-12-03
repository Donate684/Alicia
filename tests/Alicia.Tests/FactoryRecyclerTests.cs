using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryRecyclerTests
{
    [Fact]
    public async Task RecordedStaffAssignmentPersistsAndRebasesAnActiveRecycler()
    {
        const string kholec = "chr_0008_kholec";
        const string uid = "staff-test";
        var root = Directory.CreateTempSubdirectory("alicia-staff-");
        using var saves = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var server = new GameServer();
        IServerTransport transport = server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var world = new WorldSaveState { SceneName = "map01_lv001", OwnedChars = [kholec] };
        var player = new SceneInterestManager { IsAuthenticated = true };
        var epoch = DateTimeOffset.FromUnixTimeSeconds(1796294107);
        player.LoadSaves(uid, world, new()
        {
            FactoryNodes =
            [
                new() { NodeId = 37, TemplateId = "sp_rec_sta_1", SceneName = world.SceneName,
                    Recycler = new(new() { ["item_trash_tundra_1"] = 5 }, [], 0, epoch.ToUnixTimeSeconds(), 0, true) },
                new() { NodeId = 38, TemplateId = "sp_workshop_1", SceneName = world.SceneName }
            ]
        }, new(), new(), transport.Tables);
        var request = Convert.FromHexString("0A0674657374303110251A0F6368725F303030385F6B686F6C6563");

        try
        {
            var rejected = (byte[])request.Clone();
            rejected[9] = 38;
            var withoutSlots = await Dispatch(server, player, epoch.AddSeconds(10), CmdId.CsFactoryCharacterWorkPunchIn, rejected);
            Assert.Empty(Read<ScFactoryModifyCharacterWork>(Assert.Single(withoutSlots).Body).Characters);

            var started = await Dispatch(server, player, epoch.AddSeconds(10), CmdId.CsFactoryCharacterWorkPunchIn, request);
            var worker = Assert.Single(Read<ScFactoryModifyCharacterWork>(started.Single(p => p.Id == 218).Body).Characters);
            Assert.Equal(kholec, worker.CharId);
            Assert.Equal(37U, worker.NodeId);
            Assert.Equal("facskill_rec_spd1_1", Assert.Single(worker.ActiveSkills));
            var bonus = Assert.Single(Read<ScFactoryModifySkillBoard>(started.Single(p => p.Id == 241).Body).Machines);
            Assert.Equal(0.2, bonus.SpeedDeltaScale, precision: 6);
            var machine = Assert.Single(Read<ScFactoryModifyRecycler>(started.Single(p => p.Id == 211).Body).Machines);
            Assert.Equal(300, machine.CurrentProgress);
            Assert.Equal(36, machine.CurrentSpeed, precision: 5);

            player.LoadSaves(uid, world, PlayerSaveManager.LoadInventory(uid), new(), new(), transport.Tables);
            var persisted = player.Inventory.FactoryNodes.First(n => n.NodeId == 37);
            Assert.Equal(kholec, Assert.Single(persisted.Workers!).CharacterId);
            Assert.Equal(0.2, persisted.Recycler!.SpeedBonus, precision: 6);
            using var punchOut = new MemoryStream();
            Serializer.Serialize(punchOut, new CsFactoryCharacterWorkPunchOut { CharIdList = [kholec] });
            var stopped = await Dispatch(server, player, epoch.AddSeconds(20), CmdId.CsFactoryCharacterWorkPunchOut, punchOut.ToArray());
            Assert.Equal(kholec, Assert.Single(Read<ScFactoryModifyCharacterWork>(stopped.Single(p => p.Id == 218).Body).PunchOutList));
            Assert.Equal("sp_rec_sta_1", Assert.Single(Read<ScFactoryModifySkillBoard>(stopped.Single(p => p.Id == 241).Body).DelList));
            Assert.Equal(660, persisted.Recycler!.Progress);
            Assert.Null(PlayerSaveManager.LoadInventory(uid).FactoryNodes.First(n => n.NodeId == 37).Workers);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task RecordedLoadProcessesTwoRoundsAndKeepsNinetyPointsAcrossReload()
    {
        const string mob = "item_drop_lbmob_1", scrap = "item_trash_tundra_1";
        const string basicHand = "item_unit_t05_suit_01_hand_01", tierOneHand = "item_unit_t1_suit_01_hand_01";
        var root = Directory.CreateTempSubdirectory("alicia-recycler-");
        using var saves = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var server = new GameServer();
        IServerTransport transport = server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var world = new WorldSaveState { SceneName = "map01_lv001" };
        var player = new SceneInterestManager { IsAuthenticated = true };
        const string uid = "recycler-test";
        const uint id = 37;
        player.LoadSaves(uid, world, new()
        {
            FactoryNodes = [new() { NodeId = id, TemplateId = "sp_rec_sta_1", SceneName = world.SceneName }],
            SpecialItems = new() { [mob] = 11 },
            FactoryItems = new() { [scrap] = 9 },
            Equips =
            [
                new() { InstId = 1, TemplateId = basicHand, OwnTime = 246 },
                new() { InstId = 3, TemplateId = tierOneHand },
                new() { InstId = 43, TemplateId = tierOneHand },
                new() { InstId = 44, TemplateId = tierOneHand, IsLock = true }
            ]
        }, new(), new(), transport.Tables);
        var node = player.Inventory.FactoryNodes.Single();
        var epoch = DateTimeOffset.FromUnixTimeSeconds(1796294107);
        byte[] exactCommit = Convert.FromHexString("0A0674657374303110251A150A116974656D5F64726F705F6C626D6F625F31100B1A170A136974656D5F74726173685F74756E6472615F311009");
        using var request = new MemoryStream();
        Serializer.Serialize(request, new CsFactoryRecyclerFetchProduct { Region = "test01", NodeId = id });
        byte[] fetch = request.ToArray();

        try
        {
            string blocked = Path.Combine(root.FullName, "blocked");
            File.WriteAllText(blocked, "");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.False(Read<ScFactoryRecyclerCommitMaterial>(Assert.Single(await Send(
                    CmdId.CsFactoryRecyclerCommitMaterial, exactCommit, 0)).Body).Success);
            Assert.Null(node.Recycler);
            Assert.Equal(11, player.Inventory.GetTotalCount(mob));
            Assert.Equal(9, player.Inventory.GetTotalCount(scrap));

            var started = await Send(CmdId.CsFactoryRecyclerCommitMaterial, exactCommit, 0);
            int[] startPackets = [101, 211, 239];
            Assert.Equal(startPackets, started.Select(p => p.Id));
            Assert.True(Read<ScFactoryRecyclerCommitMaterial>(started[2].Body).Success);
            Assert.Equal(314UL, started[2].Seq);
            var machine = Assert.Single(Read<ScFactoryModifyRecycler>(started[1].Body).Machines);
            Assert.Equal(30, machine.CurrentSpeed);
            Assert.Equal(epoch.ToUnixTimeSeconds(), machine.UpdateTs);
            Assert.Equal(20, machine.Materials.Sum(p => p.Count));
            Assert.Equal(0, player.Inventory.GetTotalCount(mob));
            Assert.Equal(0, player.Inventory.GetTotalCount(scrap));
            Assert.True(Read<ScFactoryRecyclerCommitMaterial>(Assert.Single(await Send(
                CmdId.CsFactoryRecyclerCommitMaterial, exactCommit, 1)).Body).Success);
            Assert.Empty(Read<ScFactoryRecyclerFetchProduct>(Assert.Single(await Send(
                CmdId.CsFactoryRecyclerFetchProduct, fetch, 59)).Body).Items);

            var first = await Send(CmdId.CsFactoryRecyclerFetchProduct, fetch, 60);
            Assert.Equal(1, Read<ScFactoryRecyclerFetchProduct>(first.Single(p => p.Id == 238).Body).Items.Sum(p => p.Count));
            player.LoadSaves(uid, world, PlayerSaveManager.LoadInventory(uid), new(), new(), transport.Tables);
            Assert.True(player.Inventory.FactoryNodes.Single().Recycler!.Running);
            var collected = await Send(CmdId.CsFactoryRecyclerFetchProduct, fetch, 120);
            int[] fetchPackets = [101, 211, 238];
            Assert.Equal(fetchPackets, collected.Take(3).Select(p => p.Id));
            Assert.Equal(1, Read<ScFactoryRecyclerFetchProduct>(collected[2].Body).Items.Sum(p => p.Count));
            var saved = PlayerSaveManager.LoadInventory(uid).FactoryNodes.Single().Recycler!;
            Assert.False(saved.Running);
            Assert.Empty(saved.Products);
            Assert.Equal(90, saved.Materials.Sum(p => p.Value * transport.Tables.RecyclerMaterials[p.Key].NeedValue) + saved.Remainder);
            Assert.Empty(Read<ScFactoryRecyclerFetchProduct>(Assert.Single(await Send(
                CmdId.CsFactoryRecyclerFetchProduct, fetch, 120)).Body).Items);

            var gear = new[] { Gear(basicHand, 1), Gear(tierOneHand, 3), Gear(tierOneHand, 43) };
            var retainedMaterials = saved.Materials.Select(p => new SubmitItem { ItemId = p.Key, Count = (uint)p.Value }).ToArray();
            var locked = await Commit(121, [.. retainedMaterials, .. gear, Gear(tierOneHand, 44)]);
            Assert.False(Read<ScFactoryRecyclerCommitMaterial>(Assert.Single(locked).Body).Success);
            var loaded = await Commit(121, [.. retainedMaterials, .. gear]);
            Assert.True(Read<ScFactoryRecyclerCommitMaterial>(loaded.Single(p => p.Id == 239).Body).Success);
            var loadDelta = Read<ScItemBagSyncModify>(loaded.Single(p => p.Id == 101).Body);
            Assert.Equal(gear.Select(i => i.InstId), loadDelta.Depot[(int)ItemDepotType.Equip].DelInstList);
            Assert.Equal(gear.Select(i => i.InstId), Assert.Single(Read<ScFactoryModifyRecycler>(
                loaded.Single(p => p.Id == 211).Body).Machines).Materials.Where(p => p.Inst != null).Select(p => p.Inst!.InstId));

            player.LoadSaves(uid, world, PlayerSaveManager.LoadInventory(uid), new(), new(), transport.Tables);
            Assert.DoesNotContain(1UL, player.Inventory.Equips.Keys);
            var returned = await Commit(122, retainedMaterials);
            Assert.Equal(3, Read<ScItemBagSyncModify>(returned.Single(p => p.Id == 101).Body)
                .Depot[(int)ItemDepotType.Equip].InstList.Count);
            Assert.Equal(246, player.Inventory.Equips[1].OwnTime);
            Assert.True(player.Inventory.Equips[44].IsLock);

            await Commit(123, [.. retainedMaterials, .. gear]);
            var processed = await Send(CmdId.CsFactoryRecyclerFetchProduct, fetch, 183);
            Assert.Equal(1, Read<ScFactoryRecyclerFetchProduct>(processed.Single(p => p.Id == 238).Body).Items.Sum(p => p.Count));
            Assert.Equal(43UL, Assert.Single(PlayerSaveManager.LoadInventory(uid).FactoryNodes.Single().Recycler!.Equipment).Key);
        }
        finally
        {
            root.Delete(recursive: true);
        }

        Task<List<(int Id, ulong Seq, byte[] Body)>> Commit(int seconds, SubmitItem[] materials)
        {
            using var packet = new MemoryStream();
            Serializer.Serialize(packet, new CsFactoryRecyclerCommitMaterial { Region = "test01", NodeId = id, Materials = [.. materials] });
            return Send(CmdId.CsFactoryRecyclerCommitMaterial, packet.ToArray(), seconds);
        }

        static SubmitItem Gear(string template, ulong instance) =>
            new() { ItemId = template, InstId = instance, IsInst = true, Count = 1 };

        async Task<List<(int Id, ulong Seq, byte[] Body)>> Send(CmdId cmd, byte[] payload, int seconds)
            => await Dispatch(server, player, epoch.AddSeconds(seconds), cmd, payload);
    }

    private static async Task<List<(int Id, ulong Seq, byte[] Body)>> Dispatch(GameServer server, SceneInterestManager player,
        DateTimeOffset when, CmdId cmd, byte[] payload)
    {
        using var clock = new DiagnosticExecution(new DiagnosticStep { UtcTime = when, RandomSeed = 9 });
        using var output = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(server, [output, (int)cmd, payload, new CsHead { UpSeqId = 314 }, "test", player, CancellationToken.None])!;
        var result = new List<(int, ulong, byte[])>();
        byte[] bytes = output.ToArray();
        for (int at = 0; at < bytes.Length;)
        {
            int headLength = bytes[at], bodyLength = bytes[at + 1] | bytes[at + 2] << 8;
            int start = at + 3, body = start + headLength;
            var head = Read<CsHead>(bytes[start..body]);
            result.Add((head.MsgId, head.UpSeqId, bytes[body..(body + bodyLength)]));
            at = body + bodyLength;
        }
        return result;
    }

    private static T Read<T>(byte[] data) => Serializer.Deserialize<T>(data.AsSpan());
}
