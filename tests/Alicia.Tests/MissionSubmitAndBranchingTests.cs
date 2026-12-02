using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionSubmitAndBranchingTests
{
    [Fact]
    public async Task CheckQuestSubmitItem_E1m10Q21_ValidatesConsumesCompletes_ThenAllowsDialogFinish()
    {
        using var c = new ServerContext("map01_lv001");
        c.Player.LoadSaves(c.Player.Uid,
            new() { SceneName = "map01_lv001", PosX = 469, PosY = 107.11f, PosZ = 217.83f },
            new(), new(), new(), c.Tables);
        c.Player.Missions.AcceptMission("mission_mai_e1m10", c.Tables.Missions, null);
        c.Player.Missions.ReconcilePresentationStages("map01_lv001", c.Tables.Missions, null);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#20"));
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#21"));

        var req = new CsSceneSubmitItem
        {
            SubmitId = "submit_e1m10_stolenitems_1",
            SourceType = (int)SubmitSourceType.Mission,
            Mission = new SubmitSourceParamMission { QuestId = "mission_mai_e1m10_q#21" },
            SubmitItemList =
            [
                new() { ItemId = "item_quest_e1m6_drug", Count = 1 },
                new() { ItemId = "item_quest_e1m6_tool", Count = 1 },
                new() { ItemId = "item_quest_e1m6_battery", Count = 1 },
                new() { ItemId = "item_quest_e1m6_needle", Count = 1 }
            ]
        };

        // Missing items: rejected without mutating quest.
        var missingFrames = await c.Dispatch(CmdId.CsSceneSubmitItem, req);
        var missingAck = Assert.Single(missingFrames.Where(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem), f => true);
        Assert.False(Read<ScSceneSubmitItem>(missingAck.Body).Ret);
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#21"));

        // Grant items, then verify forged empty SubmitItemList is also rejected.
        var modStack = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInst = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBag = new List<ScdItemGrid>();
        foreach (var item in req.SubmitItemList)
            c.Player.Inventory.GrantToBagOrDepot(item.ItemId, item.Count, c.Tables, modStack, addedInst, modBag);

        var forgedAck = await c.Dispatch(CmdId.CsSceneSubmitItem, new CsSceneSubmitItem
        {
            SubmitId = req.SubmitId,
            SourceType = (int)SubmitSourceType.Mission,
            Mission = req.Mission
        });
        Assert.False(Read<ScSceneSubmitItem>(forgedAck.Single(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem).Body).Ret);
        Assert.Equal(1, c.Player.Inventory.GetTotalCount("item_quest_e1m6_drug"));

        // Valid submit consumes items, notifies bag + ScSceneSubmitItem(Ret=true) + ScQuestStateUpdate(3).
        var okFrames = await c.Dispatch(CmdId.CsSceneSubmitItem, req);
        Assert.True(Read<ScSceneSubmitItem>(okFrames.Single(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem).Body).Ret);
        Assert.Contains(okFrames, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var qStates = okFrames.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate).Select(f => Read<ScQuestStateUpdate>(f.Body)).ToList();
        Assert.Contains(qStates, q => q.QuestId == "mission_mai_e1m10_q#21" && q.QuestState == 3);
        Assert.All(req.SubmitItemList, item => Assert.Equal(0, c.Player.Inventory.GetTotalCount(item.ItemId)));
        Assert.False(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#21"));
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#20"));

        // Persisted across reload, then finishing dlg_e1m10q1 advances q#20 -> q#30.
        var reloaded = new MissionManager();
        reloaded.LoadFromSave(PlayerSaveManager.LoadMissions(c.Player.Uid), c.Tables.Missions);
        Assert.True(reloaded.IsQuestCompletedOrPassed("mission_mai_e1m10_q#21", c.Tables.Missions));
        await c.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_e1m10q1", TrunkIdList = ["dlg_e1m10q1_009"] });
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e1m10_q#30"));
    }

    [Fact]
    public void ClientUiAndSubmitConditions_AreNotFlaggedAsUnsupportedServerBlockers()
    {
        var report = StoryIntegrityAuditor.Build(LevelDataLoader.ResolveAssetsRoot());
        foreach (var (mid, qid) in new[]
                 {
                     ("mission_mai_e1m5", "mission_mai_e1m5_q#5"),
                     ("mission_mai_e1m9", "mission_mai_e1m9_q#5dcc0d"),
                     ("mission_mai_e1m10", "mission_mai_e1m10_q#21")
                 })
        {
            var quest = report.Missions.Single(m => m.MissionId == mid).Quests.Single(q => q.QuestId == qid);
            Assert.Empty(quest.Softlock.UnsupportedConditions);
            if (qid != "mission_mai_e1m5_q#5")
                Assert.Equal(StoryRiskSeverity.None, quest.Softlock.RiskLevel);
        }
    }

    [Fact]
    public void ThreePureEmptyHiddenQuests_RetireSafely_WithoutTouchingClientActionHiddenQuests()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var e1m5 = new MissionManager();
        e1m5.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#1"), tables.Missions);
        var q1 = e1m5.EvaluateDialogConditions("dlg_e1m5q1", tables.Missions, null);
        Assert.Contains(q1.StateUpdates, s => s.QuestId == "mission_mai_e1m5_q#1-2" && s.QuestState == 3);
        Assert.False(e1m5.IsQuestProcessing("mission_mai_e1m5_q#1-2"));

        var q2 = e1m5.EvaluateDialogConditions("dlg_e1m5q3", tables.Missions, null);
        Assert.Contains(q2.StateUpdates, s => s.QuestId == "mission_mai_e1m5_q#2-1" && s.QuestState == 3);
        Assert.False(e1m5.IsQuestProcessing("mission_mai_e1m5_q#2-1"));

        // Hidden quest WITH clientActionMap (e1m5_q#5-1) must NOT auto-complete.
        var e1m5q5 = new MissionManager();
        e1m5q5.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#5"), tables.Missions);
        e1m5q5.CompleteQuestDirect("mission_mai_e1m5_q#5", tables.Missions, null);
        Assert.True(e1m5q5.IsQuestProcessing("mission_mai_e1m5_q#5-1"));

        // Stuck legacy e2m2_q#5_1 retires via ReconcilePresentationStages; e2m2_q#2_5 (PlayRadio) does not.
        var e2m2 = new MissionManager();
        var save = StoryNpcTrackingTests.At("mission_mai_e2m2", "mission_mai_e2m2_q#5");
        save.Quests.Add(new SavedQuest { QuestId = "mission_mai_e2m2_q#5_1", QuestState = 2 });
        save.Quests.Add(new SavedQuest { QuestId = "mission_mai_e2m2_q#2_5", QuestState = 2 });
        e2m2.LoadFromSave(save, tables.Missions);
        var rec = e2m2.ReconcilePresentationStages("map01_lv005", tables.Missions, null);
        Assert.Contains(rec.StateUpdates, s => s.QuestId == "mission_mai_e2m2_q#5_1" && s.QuestState == 3);
        Assert.False(e2m2.IsQuestProcessing("mission_mai_e2m2_q#5_1"));
        Assert.True(e2m2.IsQuestProcessing("mission_mai_e2m2_q#2_5"));
    }

    [Fact]
    public void E2m7Areas_LoadUniquely_AndE2m9EntryActivatesBothChoicesWithoutAutoSkip()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv006")!;
        string[] expectedE2m7Uids = ["1", "2", "3", "4", "5", "6", "7", "talk1", "up", "gaotai", "battle", "hidden5"];
        foreach (string uid in expectedE2m7Uids)
        {
            var area = Assert.IsType<LvInteractive>(scene.FindInteractiveByMissionArea(uid));
            Assert.True(area.LevelLogicId is >= 60000 and <= 60031);
            Assert.True(area.ComponentProperties.ContainsKey("TriggerObserver"));
        }

        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e2m9", "mission_mai_e2m9_q#634bd2"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv005", tables.Missions, null).HasAnyChange);
        var entry = manager.ReconcilePresentationStages("map01_lv006", tables.Missions, new() { SceneName = "map01_lv006" });
        Assert.Contains(entry.StateUpdates, q => q.QuestId == "mission_mai_e2m9_q#634bd2" && q.QuestState == 3);
        Assert.True(manager.IsQuestProcessing("mission_mai_e2m9_q#473cbd"));
        Assert.True(manager.IsQuestProcessing("mission_mai_e2m9_q#d11590"));
        Assert.True(manager.IsQuestProcessing("mission_mai_e2m9_q#1b7afe"));
        Assert.True(manager.IsQuestProcessing("mission_mai_e2m9_q#1c1c03"));

        // Choosing "I'll think about it." (_003) must NOT complete e2m9.
        Assert.False(manager.EvaluateDialogConditions("dlg_e2m9q1", tables.Missions, null, ["dlg_e2m9q1_001", "dlg_e2m9q1_003"]).HasAnyChange);
        Assert.False(manager.EvaluateDialogConditions("dlg_e2m9q2", tables.Missions, null, ["dlg_e2m9q2_001", "dlg_e2m9q2_003"]).HasAnyChange);
        Assert.Equal(2, manager.ActiveMissions["mission_mai_e2m9"].MissionState);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void E2m9Branching_BothChenAndPerlicaOrders_RequireBothBranchesBeforeE2m8(bool chenFirst)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e2m9", "mission_mai_e2m9_q#634bd2"), tables.Missions);
        manager.ReconcilePresentationStages("map01_lv006", tables.Missions, new() { SceneName = "map01_lv006" });

        string firstDlg = chenFirst ? "dlg_e2m9q1" : "dlg_e2m9q2";
        string firstTrunk = chenFirst ? "dlg_e2m9q1_002" : "dlg_e2m9q2_002";
        string firstMission = chenFirst ? "mission_mai_e2m7" : "mission_mai_e2m6";
        string secondMission = chenFirst ? "mission_mai_e2m6" : "mission_mai_e2m7";

        var choice = manager.EvaluateDialogConditions(firstDlg, tables.Missions, null, [firstTrunk]);
        Assert.Equal(3, manager.ActiveMissions["mission_mai_e2m9"].MissionState);
        Assert.Equal(chenFirst ? 1 : 0, manager.ActiveMissions["mission_mai_e2m9"].SucceedId);
        Assert.Contains(choice.NewlyAcceptedMissions, m => m.MissionId == firstMission);
        Assert.False(manager.HasMission(secondMission));
        Assert.False(manager.HasMission("mission_mai_e2m8"));

        // Persist across reload, complete first branch -> must open second branch, NOT e2m8 yet.
        var reloaded = new MissionManager();
        reloaded.LoadFromSave(manager.ExportSave(), tables.Missions);
        CompleteMissionVisibleQuests(reloaded, firstMission, tables.Missions);
        Assert.Equal(3, reloaded.ActiveMissions[firstMission].MissionState);
        Assert.True(reloaded.HasMission(secondMission));
        Assert.False(reloaded.HasMission("mission_mai_e2m8"));

        // Complete second branch -> now both e2m6 & e2m7 are done, so e2m8 is accepted.
        CompleteMissionVisibleQuests(reloaded, secondMission, tables.Missions);
        Assert.Equal(3, reloaded.ActiveMissions[secondMission].MissionState);
        Assert.True(reloaded.HasMission("mission_mai_e2m8"));
    }

    private static void CompleteMissionVisibleQuests(MissionManager manager, string missionId, MissionConfigLoader catalog)
    {
        for (int i = 0; i < 64 && manager.ActiveMissions[missionId].MissionState == 2; i++)
        {
            var next = manager.ActiveQuests.Values.First(q =>
                q.QuestState == 2 && manager.ResolveQuestOwner(q.QuestId, catalog)?.MissionId == missionId &&
                manager.ResolveQuestDefinition(q.QuestId, catalog)?.Hidden == false);
            manager.CompleteQuestDirect(next.QuestId, catalog, null);
        }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    private sealed class ServerContext : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-submit-branch-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "submit-branch-test" };

        public ServerContext(string scene)
        {
            Directory.CreateDirectory(_root);
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets();
            levels.LoadFromAssets();
            Player.LoadSaves(Player.Uid, new() { SceneName = scene }, new(), new(), new(), Tables);
        }

        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 101 }, "submit-branch-test", Player, CancellationToken.None])!;
            var bytes = stream.ToArray();
            var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }

        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(_root, true); }
    }
}
