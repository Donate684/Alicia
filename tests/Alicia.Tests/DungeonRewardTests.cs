using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DungeonRewardTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly int[] RewardOrder = [260, 101, 261, 308];
    private static readonly int[] WalletRewardOrder = [260, 261, 308, 70];

    [Fact]
    public async Task BoxRift_ResetSwitchAcknowledgesInputWithoutInterruptingNativeReset()
    {
        const string sceneName = "map01_dg005";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(sceneName)!;
        var player = new SceneInterestManager { IsAuthenticated = true };
        player.InitializeScene(scene, sceneName, tables.GetSceneId(sceneName), new(-3, 0, -35), new(), resetDead: false);
        player.LevelScripts.ForceSetState(sceneName, 2, LevelScriptState.Active, scene);

        using var output = new MemoryStream();
        byte[] request = Convert.FromHexString("0A0B6D617030315F646730303510C6021A100A0569735F6F6E1207080110011A0101");
        await server.WorldInteraction.HandleUpdateInteractivePropertyAsync(
            server.CreateContext(output, player, CancellationToken.None), request, new CsHead { UpSeqId = 109 });

        var frame = Assert.Single(ReadFrames(output));
        Assert.Equal((int)CmdId.ScSceneUpdateInteractiveProperty, frame.Head.MsgId);
        Assert.Equal(109UL, frame.Head.UpSeqId);
        var reply = Read<ScSceneUpdateInteractiveProperty>(frame.Body);
        Assert.True(reply.ClientOperate);
        Assert.True(Assert.Single(reply.Properties["is_on"].ValueBoolList));
        Assert.False(player.TryGetInteractiveBool(326, "is_on", out bool serverValue) && serverValue);
    }

    [Fact]
    public async Task JumpRift_RecordedLiftSwitchesAcknowledgeRepeatedInputWithoutResettingTheClient()
    {
        const string sceneName = "map01_dg004";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(sceneName)!;
        var player = new SceneInterestManager { IsAuthenticated = true };
        var on = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        var oldSave = new WorldSaveState
        {
            SceneName = sceneName,
            InteractivePropertiesByScene = new()
            {
                [sceneName] = new()
                {
                    [30] = new() { ["is_on"] = SavedDynamicParam.FromDynamic(on) },
                    [31] = new() { ["is_on"] = SavedDynamicParam.FromDynamic(on) },
                    [101] = new() { ["is_on"] = SavedDynamicParam.FromDynamic(on) },
                    [107] = new() { ["is_collected"] = SavedDynamicParam.FromDynamic(on) }
                }
            }
        };
        player.LoadSaves("jump-rift-lifts", oldSave, new(), new(), new(), tables);
        player.InitializeScene(scene, sceneName, tables.GetSceneId(sceneName), new(-46, 4, -3), new(), resetDead: false);
        player.PendingTeleportOnSceneLoad = false;
        player.LevelScripts.ForceSetState(sceneName, 1, LevelScriptState.Active, scene);

        // Exact property requests from 23:28–23:29, including the repeated left-lift press.
        const string prefix = "0A0B6D617030315F646730303410";
        const string property = "1A100A0569735F6F6E1207080110011A01";
        foreach (var (id, wireId, enabled) in new[] { (101UL, "65", true), (31UL, "1F", true), (30UL, "1E", true),
                     (30UL, "1E", false), (30UL, "1E", true), (31UL, "1F", true) })
        {
            using var output = new MemoryStream();
            var request = Convert.FromHexString(prefix + wireId + property + (enabled ? "01" : "00"));
            await server.WorldInteraction.HandleUpdateInteractivePropertyAsync(
                server.CreateContext(output, player, CancellationToken.None), request, new CsHead { UpSeqId = 77 });

            var frame = Assert.Single(ReadFrames(output));
            Assert.Equal((int)CmdId.ScSceneUpdateInteractiveProperty, frame.Head.MsgId);
            Assert.Equal(77UL, frame.Head.UpSeqId);
            var reply = Read<ScSceneUpdateInteractiveProperty>(frame.Body);
            Assert.True(reply.ClientOperate);
            Assert.Equal(id, reply.Id);
            Assert.Equal(enabled, Assert.Single(reply.Properties["is_on"].ValueBoolList));
            Assert.False(player.TryGetInteractiveBool(id, "is_on", out bool serverValue) && serverValue);
        }
        var saved = player.ExportWorldSave().InteractivePropertiesByScene![sceneName];
        Assert.False(saved.ContainsKey(30) || saved.ContainsKey(31) || saved.ContainsKey(101));
        Assert.True(saved[107].ContainsKey("is_collected"));
    }

    [Theory]
    [InlineData(50000)]
    [InlineData(60000)]
    [InlineData(70000)]
    [InlineData(80000)]
    public void CreditsRift_FinalCombatBranchWaitsForTheEntireAuthoredRoster(int scriptId)
    {
        const string sceneName = "map01_dg009";
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene(sceneName)!;
        var script = scene.ScriptsById[scriptId];
        var runtime = new ScriptRuntimeState();
        var defeated = new HashSet<ulong>();
        var state = new ScriptStateContext { EntityIsDead = defeated.Contains };
        var start = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart", stateContext: state, sceneName: sceneName);
        Assert.Equal(3, start.Trace.Count(t => t.Status == "client-combat"));
        Assert.DoesNotContain(start.Trace, t => t.Status == "unsupported-continued");

        // The server wave counter had reached the last wave with enemies still alive.
        runtime.Blackboard["waveCount"] = new DynamicParameter { ValueType = 3, RealType = 3, ValueIntList = [5] };
        runtime.Blackboard["waveLength"] = new DynamicParameter { ValueType = 3, RealType = 3, ValueIntList = [0] };
        var roster = scene.Enemies.Where(e => e.BelongLevelScriptId == scriptId).Select(e => e.LevelLogicId).ToList();
        defeated.UnionWith(roster.SkipLast(1));
        var early = ExecuteDeath(roster[^2]);
        Assert.DoesNotContain(61UL, early.ShowEntityIds);
        Assert.DoesNotContain(scriptId, early.UpdatedScriptProperties.Keys);
        Assert.DoesNotContain(early.Trace, t => t.Status == "client-combat");
        Assert.Contains(early.Trace, t => t.Status == "condition" && t.Message.EndsWith("False", StringComparison.Ordinal));

        runtime.Blackboard["waveLength"].ValueIntList[0] = 2;
        defeated.Add(roster[^1]);
        var cleared = ExecuteDeath(roster[^1]);
        Assert.Contains(61UL, cleared.ShowEntityIds);
        Assert.True(LevelScriptManager.IsBoolTrue(cleared.UpdatedScriptProperties[scriptId]["isMissionComplete"]));
        Assert.Equal(4, cleared.Trace.Count(t => t.Status == "client-combat"));
        Assert.DoesNotContain(cleared.Trace, t => t.Status is "unsupported-continued" or "error" or "blocked");

        ScriptExecutionOutput ExecuteDeath(ulong id) => LevelScriptGraphExecutor.ExecuteTrigger(
            script, runtime, "OnAnyEntityDie", entityId: id, isMonster: true, stateContext: state, sceneName: sceneName);
    }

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
            foreach (var bundle in tables.Rewards[tables.Dungeons[id].RewardId].ItemBundles)
                Assert.Equal(bundle.Count, interest.Inventory.GetTotalCount(bundle.Id));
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
                    Assert.Equal(21, interest.Inventory.GetTotalCount("item_weapon_breakthrough_a1"));
                    Assert.Equal(21, interest.Inventory.GetTotalCount("item_weapon_breakthrough_b1"));
                }
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task RewardRequiresAllSelectedDeaths_GrantsBaseBundlesOnce_ReceiptsSurviveReconnect()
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
            foreach (var bundle in bundles) Assert.Equal(bundle.Count, interest.Inventory.GetTotalCount(bundle.Id));
            Assert.Equal(1, PlayerSaveManager.LoadInventory(interest.Uid).DungeonRewardMultipliers![interest.Dungeons.ActiveRun!.RewardClaimKey!]);
            var repeated = await Claim(server, interest);
            Assert.Equal(3, repeated.Count); Assert.DoesNotContain(repeated, f => f.Head.MsgId == 101);
            var display = Read<ScRewardToastEnd>(Assert.Single(repeated, f => f.Head.MsgId == 261).Body).RewardVirtualList;
            Assert.Equal(4, display.Count);
            foreach (var bundle in bundles)
                Assert.Equal(bundle.Count, Assert.Single(display, i => i.Id == bundle.Id).Count);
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
            foreach (var bundle in bundles) Assert.Equal(bundle.Count, reload.Inventory.GetTotalCount(bundle.Id));
            foreach (var bundle in bundles) Assert.Equal(bundle.Count,
                Assert.Single(Read<ScRewardToastEnd>(Assert.Single(retry, f => f.Head.MsgId == 261).Body).RewardVirtualList, i => i.Id == bundle.Id).Count);
            Assert.Single(PlayerSaveManager.LoadInventory(interest.Uid).DungeonRewardClaims!);
            Assert.True(PlayerSaveManager.LoadDungeons(interest.Uid).ActiveRun!.RewardClaimed);
            reload.Dungeons.ActiveRun!.Failed = true;
            Assert.DoesNotContain(await Claim(server, reload), f => f.Head.MsgId == 308);
            // New resource run is rewardable; the old receipt must not suppress it.
            reload.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            await Claim(server, reload);
            foreach (var bundle in bundles) Assert.Equal(bundle.Count * 2, reload.Inventory.GetTotalCount(bundle.Id));
            Assert.Equal(2, reload.Inventory.DungeonRewardClaims.Count);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task CreditsRift_ShowsWalletRewardAndCreditsItOnlyOnce()
    {
        const string id = "dung01_gold01";
        const string gold = "item_gold";
        const long initialGold = 1365;
        const long reward = 1667;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(tables.Dungeons[id].SceneId)!;
        var player = new SceneInterestManager { Uid = id, IsAuthenticated = true };
        player.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), new(), new());
        player.PendingTeleportOnSceneLoad = false;
        player.Dungeons.ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId };
        player.ConfigureDungeonVariant(scene, tables);
        player.Wallet.Gold = initialGold;
        foreach (var enemy in scene.Enemies.Where(e => e.BelongLevelScriptId == player.DungeonVariant!.SelectedScript))
            player.MarkEntityKilled(enemy.LevelLogicId);

        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-credits-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var first = await DispatchClaim();
            Assert.Equal(WalletRewardOrder, first.Where(f => f.Head.MsgId is 260 or 101 or 261 or 308 or 70).Select(f => f.Head.MsgId));
            AssertDisplay(first);
            var wallet = Read<ScSyncWallet>(Assert.Single(first, f => f.Head.MsgId == 70).Body);
            Assert.Equal(initialGold + reward, Assert.Single(wallet.MoneyList, m => m.Id == gold).Amount);
            Assert.Equal(initialGold + reward, PlayerSaveManager.LoadWallet(player.Uid).Gold);
            Assert.Equal(0, player.Inventory.GetTotalCount(gold));

            var retry = await DispatchClaim();
            AssertDisplay(retry);
            Assert.DoesNotContain(retry, f => f.Head.MsgId is 101 or 70);
            Assert.Equal(initialGold + reward, PlayerSaveManager.LoadWallet(player.Uid).Gold);
            Assert.Single(player.Inventory.DungeonRewardClaims);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }

        async Task<List<(CsHead Head, byte[] Body)>> DispatchClaim()
        {
            int command = (int)CmdId.CsDungeonReward;
            using var body = new MemoryStream();
            using var output = new MemoryStream();
            Serializer.Serialize(body, new CsDungeonReward { DungeonId = id });
            var dispatch = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!;
            await (Task)dispatch.Invoke(server,
                [output, command, body.ToArray(), new CsHead { MsgId = command, UpSeqId = 77 }, "test", player, CancellationToken.None])!;
            return ReadFrames(output);
        }

        static void AssertDisplay(List<(CsHead Head, byte[] Body)> frames)
        {
            var display = Read<ScRewardToastEnd>(Assert.Single(frames, f => f.Head.MsgId == 261).Body);
            var item = Assert.Single(display.RewardVirtualList);
            Assert.Equal(gold, item.Id);
            Assert.Equal(reward, item.Count);
        }
    }

    [Fact]
    public async Task QuickClear_RequiresPreviouslyClearedResourceRift_AndCommitsOneBaseRewardPerRequest()
    {
        const string exp = "dung01_exp01";
        const string gold = "dung01_gold01";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "quick-rift", IsAuthenticated = true };
        interest.TransitionToScene("map01_lv003", tables.GetSceneId("map01_lv003"), new(12, 34, 56), new());
        interest.PendingTeleportOnSceneLoad = false;
        interest.AwaitingInitialSceneLoad = false;
        string root = Path.Combine(Path.GetTempPath(), "alicia-quick-rift-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            string expRequest = QuickRequest(exp);
            string goldRequest = QuickRequest(gold);
            Assert.False(Reply(await Claim(server, interest, expRequest), expRequest));
            interest.Dungeons.PassedDungeonIds.UnionWith([exp, gold, JumpRiftLifts.Dungeon]);
            string once = QuickRequest(JumpRiftLifts.Dungeon);
            Assert.False(Reply(await Claim(server, interest, once), once));
            interest.Dungeons.ActiveRun = new() { DungeonId = exp, SceneName = "map01_dg010" };
            Assert.False(Reply(await Claim(server, interest, expRequest), expRequest));
            interest.Dungeons.ActiveRun = null;
            Assert.Empty(interest.Inventory.DungeonRewardClaims);

            string blocked = Path.Combine(root, interest.Uid, Alicia.Core.Server.SaveArchive.FileName);
            Directory.CreateDirectory(blocked);
            Assert.False(Reply(await Claim(server, interest, expRequest), expRequest));
            Assert.Empty(interest.Inventory.DungeonRewardClaims);
            Assert.Equal(0, interest.Inventory.GetTotalCount("item_expcard_1"));
            Directory.Delete(blocked);

            var items = await Claim(server, interest, expRequest);
            Assert.True(Reply(items, expRequest));
            Assert.Equal((int)CmdId.ScItemBagSyncModify, items[0].Head.MsgId);
            Assert.Equal(115, interest.Inventory.GetTotalCount("item_expcard_1"));
            var wallet = await Claim(server, interest, goldRequest);
            Assert.True(Reply(wallet, goldRequest));
            Assert.Equal((int)CmdId.ScSyncWallet, wallet[0].Head.MsgId);
            Assert.Equal(1667, interest.Wallet.Gold);
            Assert.Equal(1667, PlayerSaveManager.LoadWallet(interest.Uid).Gold);
            Assert.Null(interest.Dungeons.ActiveRun);
            Assert.Equal("map01_lv003", interest.CurrentScene);
            Assert.Equal(12, interest.Position.X);

            interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), tables);
            Assert.True(ReadReply(Assert.Single(await Claim(server, interest, expRequest)), expRequest));
            Assert.True(ReadReply(Assert.Single(await Claim(server, interest, goldRequest)), goldRequest));
            Assert.Equal(115, interest.Inventory.GetTotalCount("item_expcard_1"));
            Assert.Equal(1667, interest.Wallet.Gold);
            Assert.Equal(2, interest.Inventory.DungeonRewardClaims.Count);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }

        static string QuickRequest(string dungeon) => DungeonHandler.QuickRiftPrefix + dungeon + ":" + Guid.NewGuid().ToString("N");
        static bool Reply(IEnumerable<(CsHead Head, byte[] Body)> frames, string request) =>
            ReadReply(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScDungeonReward), request);
        static bool ReadReply((CsHead Head, byte[] Body) frame, string request)
        {
            Assert.Equal(77UL, frame.Head.UpSeqId);
            var response = Read<ScDungeonReward>(frame.Body);
            Assert.Equal(request, response.DungeonId);
            return response.IsPass;
        }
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
            string blocked = Path.Combine(root, interest.Uid, Alicia.Core.Server.SaveArchive.FileName); Directory.CreateDirectory(blocked);
            var failed = await Claim(server, interest);
            Assert.DoesNotContain(failed, f => f.Head.MsgId is 308 or 101 or 260);
            Assert.Empty(interest.Inventory.DungeonRewardClaims); Assert.Empty(interest.Inventory.DungeonRewardMultipliers);
            Assert.Equal(0, interest.Inventory.GetTotalCount("item_expcard_1"));
            Directory.Delete(blocked);
            Assert.Contains(await Claim(server, interest), f => f.Head.MsgId == 308);
            Assert.Equal(115, interest.Inventory.GetTotalCount("item_expcard_1"));
            tables.DungeonTypes["resource"].OnceReward = true;
            interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            await Claim(server, interest); Assert.Equal(230, interest.Inventory.GetTotalCount("item_expcard_1"));
            interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
            var once = await Claim(server, interest); Assert.DoesNotContain(once, f => f.Head.MsgId == 101);
            Assert.Equal(230, interest.Inventory.GetTotalCount("item_expcard_1"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("legacy-receipt")]
    [InlineData("tenfold-receipt")]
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
            if (variant is "legacy-receipt" or "tenfold-receipt")
            {
                const string key = "run:dung01_exp01:old";
                int oldMultiplier = variant == "legacy-receipt" ? 1 : 10;
                interest.Dungeons.ActiveRun.RewardClaimKey = key;
                interest.Inventory.LoadFromSave(new() { DungeonRewardClaims = [key],
                    DungeonRewardMultipliers = oldMultiplier == 10 ? new() { [key] = 10 } : null,
                    SpecialItems = original.ToDictionary(b => b.Id, b => b.Count * oldMultiplier) }, tables);
                var retry = await Claim(server, interest);
                Assert.DoesNotContain(retry, f => f.Head.MsgId == 101);
                var display = Read<ScRewardToastEnd>(Assert.Single(retry, f => f.Head.MsgId == 261).Body).RewardVirtualList;
                foreach (var bundle in original)
                {
                    Assert.Equal(bundle.Count * oldMultiplier, interest.Inventory.GetTotalCount(bundle.Id));
                    Assert.Equal(bundle.Count * oldMultiplier, Assert.Single(display, b => b.Id == bundle.Id).Count);
                }
                Assert.Equal(oldMultiplier, interest.Inventory.DungeonRewardMultipliers.GetValueOrDefault(key, 1));
                interest.Dungeons.ActiveRun = new() { DungeonId = "dung01_exp01", SceneName = "map01_dg010", CharTeam = [1] };
                await Claim(server, interest);
                foreach (var bundle in original) Assert.Equal(bundle.Count * (oldMultiplier + 1), interest.Inventory.GetTotalCount(bundle.Id));
                Assert.Equal(115, original.Single(b => b.Id == "item_expcard_1").Count); // Source reward stays unchanged.
            }
            else
            {
                if (variant == "bundle-overflow")
                    original.Add(new RewardBundle { Id = original[0].Id, Count = long.MaxValue });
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

    [Fact]
    public async Task CrisisOne_UsesAuthoredTriggerAndWaves_ResumesAndRevealsExitAfterLastKill()
    {
        const string id = "dung01_challenge02";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(tables.Dungeons[id].SceneId)!;
        var position = new Vector(0, 10, 0);

        SceneInterestManager Enter(DungeonSaveState save)
        {
            var player = new SceneInterestManager { Uid = id, LeaderObjId = 1 };
            player.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), position, new());
            player.PendingTeleportOnSceneLoad = false;
            player.Dungeons = save;
            player.ConfigureDungeonVariant(scene, tables);
            return player;
        }

        var interest = Enter(new() { ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId } });
        Assert.Equal(110000, interest.DungeonVariant?.SelectedScript);
        string root = Path.Combine(Path.GetTempPath(), "alicia-rift-crisis-" + Guid.NewGuid());
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        using var output = new MemoryStream();
        var dispatch = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!;
        var drain = typeof(GameServer).GetMethod("DrainGameplayTimersAsync", Flags)!;
        int seconds = 100;
        DungeonRunState Run() => interest.Dungeons.ActiveRun!;
        SessionContext Context() => server.CreateContext(output, interest, CancellationToken.None);

        async Task Send<T>(CmdId cmd, T packet)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, packet);
            using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddSeconds(seconds) });
            await (Task)dispatch.Invoke(server, [output, (int)cmd, body.ToArray(),
                new CsHead { UpSeqId = 77 }, "crisis-test", interest, CancellationToken.None])!;
        }

        Task Move(Vector target) => Send(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = interest.LeaderObjId, MotionInfo = new() { Position = target } }]
        });
        Task Kill(ulong enemy) => Send(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = enemy });

        async Task Tick()
        {
            using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddSeconds(seconds) });
            await (Task)drain.Invoke(server, [Context(), false])!;
        }

        List<SceneMonster> Monsters() => ReadFrames(output)
            .Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail?.MonsterList ?? [])
            .ToList();

        try
        {
            await Move(new(0, 10, -7));
            Assert.Null(Run().Crisis);
            await Move(position);
            Assert.Equal(0, Run().Crisis!.Wave);
            seconds = 102;
            await Tick();
            Assert.Empty(Monsters());
            seconds = 103;
            await Tick();
            Assert.Equal(1, Run().Crisis!.Wave);
            var first = Monsters();
            Assert.Equal(6, first.Count);
            foreach (var monster in first)
            {
                var source = scene.EnemiesById[monster.OriginId];
                Assert.Equal(source.EntityDataIdKey, monster.CommonInfo!.TemplateId);
                Assert.Equal(source.Position.X, monster.CommonInfo.Position!.X);
                Assert.Equal(53, monster.Level);
                Assert.NotEqual(source.LevelLogicId, monster.CommonInfo.Id);
            }

            var firstIds = Run().Crisis!.Alive.Keys.ToArray();
            await Kill(first[0].OriginId);
            await Send(CmdId.CsSceneDestroyEntity, new CsSceneDestroyEntity { IdList = [firstIds[0]] });
            Assert.Equal(6, Run().Crisis!.Alive.Count);
            Assert.True(interest.IsEntityVisible(firstIds[0]));
            await Kill(firstIds[0]);
            await Kill(firstIds[0]);
            Assert.Equal(5, Run().Crisis!.Alive.Count);
            foreach (ulong enemy in firstIds.Skip(1).Take(4))
                await Kill(enemy);
            Assert.Equal(2, Run().Crisis!.Wave);
            Assert.Equal(7, Run().Crisis!.Alive.Count);

            // A reconnect with an overdue timer restores survivors and issues one new wave.
            interest = Enter(PlayerSaveManager.LoadDungeons(id));
            var survivors = Run().Crisis!.Alive.Keys.ToArray();
            output.SetLength(0);
            seconds = 133;
            using (new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddSeconds(seconds) }))
                await server.Dungeons.UpdateCrisisAsync(Context(), restore: true);
            Assert.Equal(3, Run().Crisis!.Wave);
            Assert.Equal(13, Run().Crisis!.Alive.Count);
            var restoredIds = Monsters().Select(m => m.CommonInfo!.Id).ToArray();
            Assert.Equal(13, restoredIds.Distinct().Count());
            Assert.All(survivors, enemy => Assert.Contains(enemy, restoredIds));

            while (Run().Crisis!.Wave < 6)
            {
                var current = Run().Crisis!;
                foreach (ulong enemy in current.Alive.Keys.Take(current.Alive.Count - current.Wave))
                    await Kill(enemy);
                Assert.Equal(current.Wave + 1, Run().Crisis!.Wave);
            }
            var last = Run().Crisis!.Alive.Keys.ToArray();
            foreach (ulong enemy in last.SkipLast(1))
                await Kill(enemy);
            Assert.False(Run().Completed);
            Assert.False(interest.IsEntityRevealed(63));
            output.SetLength(0);
            await Kill(last[^1]);
            Assert.True(PlayerSaveManager.LoadDungeons(id).ActiveRun!.Completed);
            Assert.Single(ReadFrames(output), f => f.Head.MsgId == (int)CmdId.ScSyncDungeonPassStatus);
            var finish = Assert.IsType<DynamicParameter>(interest.LevelScripts.GetProperty(scene.SceneId, 110000, "isLevelFinish"));
            Assert.True(LevelScriptManager.IsBoolTrue(finish));
            seconds++;
            await Tick();
            Assert.False(interest.IsEntityRevealed(63));
            seconds++;
            await Tick();
            Assert.True(interest.IsEntityVisible(63));
            Assert.Single(ReadFrames(output), f => f.Head.MsgId == (int)CmdId.ScObjectEnterView &&
                Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList.Any(i => i.CommonInfo!.Id == 63));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task DangerZoneStartsAtArenaAndRestoresTheBossBranchesOnReconnect()
    {
        const string id = "dung01_challenge01";
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var scene = transport.LevelData.GetScene("map01_dg009")!;
        var root = Directory.CreateTempSubdirectory("alicia-danger-");
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var output = new MemoryStream();
        var dispatch = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!;
        var start = new Vector(0, 10, 0);
        var player = new SceneInterestManager { Uid = id, LeaderObjId = 1 };
        int seconds = 100;

        void Enter(DungeonSaveState save)
        {
            player = new SceneInterestManager { Uid = id, LeaderObjId = 1 };
            player.TransitionToScene(scene.SceneId, 13, start, new());
            player.PendingTeleportOnSceneLoad = false;
            player.Dungeons = save;
            player.ConfigureDungeonVariant(scene, transport.Tables);
        }

        async Task Send<T>(CmdId command, T packet)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, packet);
            using var clock = Clock();
            await (Task)dispatch.Invoke(server, [output, (int)command, body.ToArray(),
                new CsHead { UpSeqId = 77 }, id, player, CancellationToken.None])!;
        }

        Task Move(Vector position) => Send(CmdId.CsMoveObjectMove,
            new CsMoveObjectMove { MoveInfo = [new() { ObjId = 1, MotionInfo = new() { Position = position } }] });
        Task Kill(ulong target) => Send(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = target });
        DiagnosticExecution Clock() => new(new() { UtcTime = DateTimeOffset.UnixEpoch.AddSeconds(seconds) });
        async Task Tick(bool restore = false)
        {
            using var clock = Clock();
            await server.Dungeons.UpdateDangerAsync(server.CreateContext(output, player, CancellationToken.None), restore: restore);
        }

        DungeonRunState Run() => player.Dungeons.ActiveRun!;
        Dictionary<ulong, ulong> Alive() => Run().Danger!.Alive;

        try
        {
            Enter(new() { ActiveRun = new() { DungeonId = id, SceneName = scene.SceneId } });
            Assert.Equal(100000, player.DungeonVariant?.SelectedScript);
            await Move(new(0, 10, -20));
            Assert.Null(Run().Danger);
            await Move(start);
            Assert.False(Run().Danger!.Started);
            seconds++;
            await Tick();
            Assert.Empty(Alive());
            seconds++;
            await Tick();
            Assert.Equal(new ulong[] { 100000, 100001, 100002 }, Alive().Values.Order());
            var bosses = ReadFrames(output).Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail?.MonsterList ?? []).ToArray();
            Assert.Equal(3, bosses.Length);
            Assert.All(bosses, boss =>
            {
                Assert.Equal(boss.OriginId, boss.CommonInfo!.Id);
                Assert.Equal(0, boss.CommonInfo.BelongLevelScriptId);
                Assert.Equal("eny_0007_mimicw_dungeon", boss.CommonInfo.TemplateId);
            });
            ulong first = Alive().Single(pair => pair.Value == 100000).Key;
            await Kill(first);
            await Kill(first);
            Assert.Equal(new ulong[] { 100001, 100002, 100003, 100004, 100005, 100006 }, Alive().Values.Order());
            await Kill(Alive().Single(pair => pair.Value == 100001).Key);
            Assert.Equal(new ulong[] { 100002, 100003, 100003, 100004, 100004, 100005, 100006, 100011 },
                Alive().Values.Order());

            var saved = PlayerSaveManager.LoadDungeons(id);
            var legacy = saved.ActiveRun!.Danger!.Alive;
            legacy.Remove(100002);
            legacy.Add(1900010, 100002);
            Enter(saved);
            await Tick(restore: true);
            Assert.Contains(100002UL, Alive().Keys);
            Assert.DoesNotContain(1900010UL, Alive().Keys);
            Assert.All(Alive().Keys, monster => Assert.True(player.IsEntityVisible(monster)));
            foreach (ulong survivor in Alive().Keys.ToArray()) await Kill(survivor);
            Assert.True(Run().Completed);
            Assert.False(player.IsEntityRevealed(63));
            seconds += 2;
            await Tick();
            Assert.True(player.IsEntityVisible(63));
            Assert.Single(ReadFrames(output), frame => frame.Head.MsgId == (int)CmdId.ScSyncDungeonPassStatus);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
    private static async Task<List<(CsHead Head, byte[] Body)>> Claim(GameServer server, SceneInterestManager interest, string id = "dung01_exp01")
    {
        using var body = new MemoryStream(); Serializer.Serialize(body, new CsDungeonReward { DungeonId = id }); using var output = new MemoryStream();
        await server.Dungeons.HandleDungeonRewardAsync(
            server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 77 });
        return ReadFrames(output);
    }

    private static List<(CsHead Head, byte[] Body)> ReadFrames(MemoryStream output)
    {
        var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
        for (int i = 0; i < bytes.Length;)
        { int h = bytes[i], b = bytes[i + 1] | bytes[i + 2] << 8; result.Add((Read<CsHead>(bytes[(i + 3)..(i + 3 + h)]), bytes[(i + 3 + h)..(i + 3 + h + b)])); i += 3 + h + b; }
        return result;
    }
}
