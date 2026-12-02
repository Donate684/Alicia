using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DungeonRewardTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly int[] RewardOrder = [260, 101, 261, 308];

    [Theory]
    [InlineData("dung01_puzzle01", 513UL)]
    [InlineData("dung01_puzzle02", 105UL)]
    [InlineData("dung01_puzzle03", 511UL)]
    public async Task PuzzleReward_RequiresAnExplicitClaimAtItsAuthoredExit(string id, ulong exitId)
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(tables.Dungeons[id].SceneId)!;
        var exit = scene.InteractivesById[exitId];
        var position = new Vector(exit.Position.X, exit.Position.Y, exit.Position.Z);
        var tooHigh = new Vector(position.X, position.Y + 3, position.Z);
        var interest = new SceneInterestManager { Uid = id };
        interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), tooHigh, new());
        interest.PendingTeleportOnSceneLoad = false;
        interest.Dungeons.ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId };
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-puzzle-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            interest.RevealEntities(scene, [exitId]);
            Assert.True(interest.IsEntityVisible(exitId));
            Assert.DoesNotContain(await Claim(server, interest, id), f => f.Head.MsgId == 308);
            Assert.False(interest.Dungeons.ActiveRun.Completed);
            interest.UpdatePosition(scene, position, null);
            Assert.False(interest.Dungeons.ActiveRun.Completed);
            var claimed = await Claim(server, interest, id);
            Assert.Contains(claimed, f => f.Head.MsgId == 305);
            Assert.Contains(claimed, f => f.Head.MsgId == 308);
            Assert.True(PlayerSaveManager.LoadDungeons(id).ActiveRun!.Completed);
            Assert.Contains($"once:{id}", interest.Inventory.DungeonRewardClaims);
            Assert.DoesNotContain(await Claim(server, interest, id), f => f.Head.MsgId == 101);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task StaticRosterDeaths_OnlyCompleteFiniteRifts()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-completion-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            foreach (var (id, finite) in new[] { ("dung01_wpbreak01", true), ("dung01_charbreak01", true),
                ("dung01_challenge01", false), ("dung01_challenge02", false), ("dung01_puzzle01", false) })
            {
                var definition = tables.Dungeons[id];
                var scene = levels.GetScene(definition.SceneId)!;
                var interest = new SceneInterestManager { Uid = id };
                interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), new(), new());
                interest.PendingTeleportOnSceneLoad = false;
                interest.Dungeons.ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId };
                interest.ConfigureDungeonVariant(scene, tables);
                foreach (var enemy in scene.Enemies.Where(e => e.BelongLevelScriptId == interest.DungeonVariant?.SelectedScript))
                    interest.MarkEntityKilled(enemy.LevelLogicId);
                using var output = new MemoryStream();
                await server.Dungeons.ReconcileDungeonSuccessAsync(server.CreateContext(output, interest, CancellationToken.None));
                Assert.Equal(finite, interest.Dungeons.ActiveRun.Completed);
                Assert.Equal(finite, interest.Dungeons.PassedDungeonIds.Contains(id));
                if (id == "dung01_wpbreak01")
                {
                    Assert.Contains(await Claim(server, interest, id), f => f.Head.MsgId == 308);
                    Assert.Equal(210, interest.Inventory.GetTotalCount("item_weapon_breakthrough_a1"));
                    Assert.Equal(210, interest.Inventory.GetTotalCount("item_weapon_breakthrough_b1"));
                }
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task RewardRequiresAllSelectedDeaths_GrantsTenfoldBundlesOnce_ReceiptsSurviveReconnect()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!; tables.LoadFromAssets();
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!; levels.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "reward-test" }; interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_dg010", 20, new(), new()); interest.PendingTeleportOnSceneLoad = false;
        interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
        interest.ConfigureDungeonVariant(levels.GetScene("map01_dg010"), tables);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-reward-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var wrong = await Claim(server, interest, "dung01_skill01"); Assert.DoesNotContain(wrong, f => f.Head.MsgId == 308);
            var early = await Claim(server, interest); Assert.DoesNotContain(early, f => f.Head.MsgId == 308);
            Assert.Empty(interest.Inventory.DungeonRewardClaims); Assert.Empty(interest.Dungeons.PassedDungeonIds);
            var enemies = levels.GetScene("map01_dg010")!.Enemies.Where(e => e.BelongLevelScriptId == 2).ToList();
            foreach (var enemy in enemies.SkipLast(1)) interest.MarkEntityKilled(enemy.LevelLogicId);
            Assert.DoesNotContain(await Claim(server, interest), f => f.Head.MsgId == 308);
            interest.MarkEntityKilled(enemies[^1].LevelLogicId);
            var result = await Claim(server, interest);
            Assert.Contains(result, f => f.Head.MsgId == 305); Assert.Contains(result, f => f.Head.MsgId == 309);
            Assert.Equal(RewardOrder, result.Where(f => f.Head.MsgId is 260 or 101 or 261 or 308).Select(f => f.Head.MsgId));
            var pack = Read<ScRewardToastBegin>(Assert.Single(result, f => f.Head.MsgId == 260).Body);
            Assert.Equal(6, pack.RewardSourceType);
            var reply = Assert.Single(result, f => f.Head.MsgId == 308); Assert.Equal(77UL, reply.Head.UpSeqId);
            Assert.True(Read<ScDungeonReward>(reply.Body).IsPass);
            var bundles = tables.Rewards["reward_dung_exp_20"].ItemBundles;
            foreach (var bundle in bundles) Assert.Equal(bundle.Count * 10, interest.Inventory.GetTotalCount(bundle.Id));
            Assert.Equal(10, PlayerSaveManager.LoadInventory(interest.Uid).DungeonRewardMultipliers![interest.Dungeons.ActiveRun!.RewardClaimKey!]);
            var repeated = await Claim(server, interest);
            Assert.Equal(3, repeated.Count); Assert.DoesNotContain(repeated, f => f.Head.MsgId == 101);
            var display = Read<ScRewardToastEnd>(Assert.Single(repeated, f => f.Head.MsgId == 261).Body).RewardVirtualList;
            Assert.Equal(4, display.Count);
            foreach (var bundle in bundles)
                Assert.Equal(bundle.Count * 10, Assert.Single(display, i => i.Id == bundle.Id).Count);
            using (var clock = new Alicia.Server.Diagnostics.DiagnosticExecution(new()
                { UtcTime = DateTimeOffset.FromUnixTimeSeconds(interest.Dungeons.ActiveRun!.RewardLeaveTs + 2) }))
            {
                var expired = await Claim(server, interest);
                Assert.True(Read<ScDungeonReward>(Assert.Single(expired, f => f.Head.MsgId == 308).Body).LeaveTs >
                    Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds());
                Assert.DoesNotContain(expired, f => f.Head.MsgId == 101);
            }
            var savedRun = interest.Dungeons.ActiveRun!; savedRun.RewardClaimed = false; // Cross-file crash after inventory receipt persisted.
            var reload = new SceneInterestManager(); reload.RestoreDiagnosticCheckpoint(interest.Uid, interest.CaptureDiagnosticCheckpoint(), tables);
            var retry = await Claim(server, reload); Assert.Equal(3, retry.Count); Assert.DoesNotContain(retry, f => f.Head.MsgId == 101);
            foreach (var bundle in bundles) Assert.Equal(bundle.Count * 10, reload.Inventory.GetTotalCount(bundle.Id));
            foreach (var bundle in bundles) Assert.Equal(bundle.Count * 10,
                Assert.Single(Read<ScRewardToastEnd>(Assert.Single(retry, f => f.Head.MsgId == 261).Body).RewardVirtualList, i => i.Id == bundle.Id).Count);
            Assert.Single(PlayerSaveManager.LoadInventory(interest.Uid).DungeonRewardClaims!);
            Assert.True(PlayerSaveManager.LoadDungeons(interest.Uid).ActiveRun!.RewardClaimed);
            reload.Dungeons.ActiveRun!.Failed = true;
            Assert.DoesNotContain(await Claim(server, reload), f => f.Head.MsgId == 308);
            // New resource run is rewardable; the old receipt must not suppress it.
            reload.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            await Claim(server, reload);
            foreach (var bundle in bundles) Assert.Equal(bundle.Count * 20, reload.Inventory.GetTotalCount(bundle.Id));
            Assert.Equal(2, reload.Inventory.DungeonRewardClaims.Count);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task InventoryPersistenceFailure_DoesNotGrantOrAcknowledgeSuccess_ThenRetryWorks()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!; tables.LoadFromAssets();
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!; levels.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "disk-failure" }; interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_dg010", 20, new(), new()); interest.PendingTeleportOnSceneLoad = false;
        interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
        foreach (var enemy in levels.GetScene("map01_dg010")!.Enemies.Where(e => e.BelongLevelScriptId == 2)) interest.MarkEntityKilled(enemy.LevelLogicId);
        string root = Path.Combine(Path.GetTempPath(), "alicia-reward-io-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            string blocked = Path.Combine(root, interest.Uid, "inventory.json"); Directory.CreateDirectory(blocked);
            var failed = await Claim(server, interest);
            Assert.DoesNotContain(failed, f => f.Head.MsgId is 308 or 101 or 260);
            Assert.Empty(interest.Inventory.DungeonRewardClaims); Assert.Empty(interest.Inventory.DungeonRewardMultipliers);
            Assert.Equal(0, interest.Inventory.GetTotalCount("item_expcard_1"));
            Directory.Delete(blocked);
            Assert.Contains(await Claim(server, interest), f => f.Head.MsgId == 308);
            Assert.Equal(1150, interest.Inventory.GetTotalCount("item_expcard_1"));
            tables.DungeonTypes["resource"].OnceReward = true;
            interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            await Claim(server, interest); Assert.Equal(2300, interest.Inventory.GetTotalCount("item_expcard_1"));
            interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            var once = await Claim(server, interest); Assert.DoesNotContain(once, f => f.Head.MsgId == 101);
            Assert.Equal(2300, interest.Inventory.GetTotalCount("item_expcard_1"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("legacy-receipt")]
    [InlineData("bundle-overflow")]
    [InlineData("inventory-overflow")]
    public async Task LegacyClaimsKeepOriginalAmount_AndOverflowNeverGrantsPartialRewards(string variant)
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!; tables.LoadFromAssets();
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!; levels.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "reward-policy-test" }; interest.EnsureCharProfilesAndTeams(tables);
        interest.TransitionToScene("map01_dg010", 20, new(), new()); interest.PendingTeleportOnSceneLoad = false;
        interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
        foreach (var enemy in levels.GetScene("map01_dg010")!.Enemies.Where(e => e.BelongLevelScriptId == 2)) interest.MarkEntityKilled(enemy.LevelLogicId);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-policy-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var original = tables.Rewards["reward_dung_exp_20"].ItemBundles;
            if (variant == "legacy-receipt")
            {
                const string key = "run:dung01_exp01:old";
                interest.Dungeons.ActiveRun.RewardClaimKey = key;
                interest.Inventory.LoadFromSave(new() { DungeonRewardClaims = [key],
                    SpecialItems = original.ToDictionary(b => b.Id, b => b.Count) }, tables);
                var retry = await Claim(server, interest);
                Assert.DoesNotContain(retry, f => f.Head.MsgId == 101);
                var display = Read<ScRewardToastEnd>(Assert.Single(retry, f => f.Head.MsgId == 261).Body).RewardVirtualList;
                foreach (var bundle in original)
                {
                    Assert.Equal(bundle.Count, interest.Inventory.GetTotalCount(bundle.Id));
                    Assert.Equal(bundle.Count, Assert.Single(display, b => b.Id == bundle.Id).Count);
                }
                Assert.Empty(interest.Inventory.DungeonRewardMultipliers);
                interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
                await Claim(server, interest);
                foreach (var bundle in original) Assert.Equal(bundle.Count * 11, interest.Inventory.GetTotalCount(bundle.Id));
                Assert.Equal(115, original.Single(b => b.Id == "item_expcard_1").Count); // Source reward stays unchanged.
            }
            else
            {
                if (variant == "bundle-overflow") original[0].Count = long.MaxValue;
                else interest.Inventory.SpecialItems[original[0].Id] = long.MaxValue;
                var before = interest.Inventory.ExportSave();
                var failed = await Claim(server, interest);
                Assert.DoesNotContain(failed, f => f.Head.MsgId is 101 or 260 or 261 or 308);
                Assert.Empty(interest.Inventory.DungeonRewardClaims);
                Assert.Empty(interest.Inventory.DungeonRewardMultipliers);
                Assert.Equal(before.SpecialItems, interest.Inventory.ExportSave().SpecialItems);
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
    private static async Task<List<(CsHead Head, byte[] Body)>> Claim(GameServer server, SceneInterestManager interest, string id = "dung01_exp01")
    {
        using var body = new MemoryStream(); Serializer.Serialize(body, new CsDungeonReward { DungeonId = id }); using var output = new MemoryStream();
        await server.Dungeons.HandleDungeonRewardAsync(
            server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 77 });
        var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
        for (int i = 0; i < bytes.Length;)
        { int h = bytes[i], b = bytes[i + 1] | bytes[i + 2] << 8; result.Add((Read<CsHead>(bytes[(i + 3)..(i + 3 + h)]), bytes[(i + 3 + h)..(i + 3 + h + b)])); i += 3 + h + b; }
        return result;
    }
}
