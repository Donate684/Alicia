using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SideMissionScriptAcceptanceTests
{
    private const string Map = "map01_lv006";
    private const int Owner = 90000;
    private const string Mission = "mission_sid_e2m3";
    private const string FirstQuest = Mission + "_q#0";
    private const string Event = "acceptmission_sid_e2m3";
    private const string Flag = "missionaccepted";

    [Fact]
    public async Task AuthoredEventAcceptsOnceAndStartsTheOriginalTalkObjective()
    {
        using var session = new Session();
        await session.Dispatch(CmdId.CsSceneSetLevelScriptActive,
            new CsSceneSetLevelScriptActive { SceneName = Map, ScriptId = Owner, IsActive = true });
        Assert.Equal(LevelScriptState.Active, session.Player.LevelScripts.GetScriptState(Map, Owner));
        Assert.False(session.Player.Missions.HasMission(Mission));

        var frames = await session.Trigger();
        Assert.Equal((int)CmdId.ScSceneLevelScriptEventTrigger, frames[0].Head.MsgId);
        Assert.Equal(19UL, frames[0].Head.UpSeqId);
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate &&
            Read<ScMissionStateUpdate>(f.Body) is { MissionId: Mission, MissionState: 2 });
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScQuestObjectivesUpdate &&
            Read<ScQuestObjectivesUpdate>(f.Body) is { QuestId: FirstQuest });
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScSceneUpdateLevelScriptProperty &&
            Read<ScSceneUpdateLevelScriptProperty>(f.Body) is { ScriptId: Owner, ClientOperate: false } prop &&
            LevelScriptManager.IsBoolTrue(prop.Properties[Flag]));
        Assert.True(session.Player.Missions.IsQuestProcessing(FirstQuest));
        Assert.False(session.Player.Missions.ActiveQuests[FirstQuest].Objectives["643572f5"].IsComplete);
        Assert.Equal("mission_mai_e2m8", session.Player.Missions.TrackMissionId);

        Assert.Contains(PlayerSaveManager.LoadMissions(session.Player.Uid).Missions,
            m => m.MissionId == Mission && m.MissionState == 2);
        Assert.True(LevelScriptManager.IsBoolTrue(PlayerSaveManager.LoadLevelScripts(session.Player.Uid)
            .PropertiesByScene[Map][Owner][Flag].ToDynamic()));
        Assert.Single(await session.Trigger());

        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_sid_e2m3q2" });
        Assert.True(session.Player.Missions.IsQuestProcessing(Mission + "_q#2"));
        Assert.False(session.Player.Missions.ActiveQuests[Mission + "_q#2"].Objectives["2220a9d4"].IsComplete);
    }

    [Fact]
    public async Task CollectedRuinsFindsAreRestoredOnceAndCanBeHandedIn()
    {
        const string handIn = Mission + "_q#4";
        using var session = new Session(handIn);
        var request = new CsSceneSubmitItem
        {
            SubmitId = "submit_006_rubbishKing_1",
            SourceType = (int)SubmitSourceType.Mission,
            Mission = new() { QuestId = handIn },
            SubmitItemList =
            [
                new() { ItemId = "item_rubbishKing_tool1", Count = 1 },
                new() { ItemId = "item_rubbishKing_tool2", Count = 1 },
                new() { ItemId = "item_rubbishKing_tool3", Count = 1 }
            ]
        };

        var load = new CsSceneLoadFinish { SceneName = Map };
        for (ulong box = 90005; box <= 90007; box++)
        {
            session.Player.UpdateInteractiveProperties(box,
                new Dictionary<string, DynamicParameter>
                {
                    ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
                });
            var frames = await session.Dispatch(CmdId.CsSceneLoadFinish, load);
            int expected = box == 90007 ? 1 : 0;
            Assert.All(request.SubmitItemList, item => Assert.Equal(expected, session.Player.Inventory.GetTotalCount(item.ItemId)));
            if (expected == 1)
                Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        }

        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.All(request.SubmitItemList, item => Assert.Equal(1, session.Player.Inventory.GetTotalCount(item.ItemId)));
        var submitted = await session.Dispatch(CmdId.CsSceneSubmitItem, request);
        Assert.True(Read<ScSceneSubmitItem>(submitted.Single(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem).Body).Ret);
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.All(request.SubmitItemList, item => Assert.Equal(0, session.Player.Inventory.GetTotalCount(item.ItemId)));
        Assert.False(session.Player.Missions.IsQuestProcessing(handIn));
    }

    [Fact]
    public async Task SecondRuinsHandInRepairsPrematureEndingAndRequiresAllThreeSubmissions()
    {
        const string talk = Mission + "_q#6";
        const string ending = Mission + "_q#7";
        using var session = new Session(ending);
        var load = new CsSceneLoadFinish { SceneName = Map };
        var cancel = new CsFinishDialog { DialogId = "dlg_sid_e2m3q4", TrunkIdList = ["dlg_sid_e2m3q1_34", "dlg_sid_e2m3q1_61"] };
        var finish = new CsFinishDialog { DialogId = cancel.DialogId, TrunkIdList = ["dlg_sid_e2m3q1_56", "dlg_sid_e2m3q1_60"] };
        string[] names = ["compressor", "camera", "cd"];
        for (ulong id = 90009; id <= 90010; id++) session.MarkBoxCollected(id);
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.IsQuestProcessing(ending));
        Assert.All(names, name => Assert.Equal(0, session.Player.Inventory.GetTotalCount("item_rubbishKing_" + name)));
        session.MarkBoxCollected(90011);

        var frames = await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        var snapshot = Read<ScSyncAllMission>(frames.Last(f => f.Head.MsgId == (int)CmdId.ScSyncAllMission).Body);
        Assert.False(snapshot.CurQuests.ContainsKey(ending));
        Assert.Equal(2, snapshot.CurQuests[talk].QuestState);
        await session.Dispatch(CmdId.CsFinishDialog, cancel);
        await session.Dispatch(CmdId.CsFinishDialog, finish);
        Assert.True(session.Player.Missions.IsQuestProcessing(talk));

        for (int i = 0; i < names.Length; i++)
        {
            string quest = Mission + $"_q#4_{i + 1}_2";
            string name = names[i];
            string item = "item_rubbishKing_" + name;
            Assert.Equal(2, snapshot.CurQuests[quest].QuestState);
            Assert.Equal(1, session.Player.Inventory.GetTotalCount(item));
            var rejected = await session.Dispatch(CmdId.CsUpdateQuestObjective, new CsUpdateQuestObjective
            {
                QuestId = quest,
                ObjectiveValueOps = [new() { ConditionId = snapshot.CurQuests[quest].QuestObjectives.Single().ConditionId, Value = 1 }]
            });
            AssertEmptyObjectiveReply(rejected, quest);
            Assert.True(session.Player.Missions.IsQuestProcessing(quest));
            Assert.Contains(PlayerSaveManager.LoadMissions(session.Player.Uid).Quests,
                q => q.QuestId == quest && q.QuestState == 2 && q.Objectives.All(o => !o.IsComplete));
            Assert.Equal(1, session.Player.Inventory.GetTotalCount(item));
            var submitted = await session.Dispatch(CmdId.CsSceneSubmitItem, new CsSceneSubmitItem
            {
                SubmitId = "submit_006_rubbishKing_" + name,
                SourceType = (int)SubmitSourceType.Mission,
                Mission = new() { QuestId = quest },
                SubmitItemList = [new() { ItemId = item, Count = 1 }]
            });
            Assert.True(Read<ScSceneSubmitItem>(submitted.Single(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem).Body).Ret);
            Assert.Contains(submitted, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
                Read<ScQuestStateUpdate>(f.Body) is { QuestState: 3 } state && state.QuestId == quest);
            session.ReloadRuinsState();
            await session.Dispatch(CmdId.CsSceneLoadFinish, load);
            Assert.Equal(0, session.Player.Inventory.GetTotalCount(item));
            Assert.Equal(3, session.Player.Missions.ActiveQuests[quest].QuestState);
        }

        await session.Dispatch(CmdId.CsFinishDialog, cancel);
        Assert.True(session.Player.Missions.IsQuestProcessing(talk));
        var completion = await session.Dispatch(CmdId.CsFinishDialog, finish);
        int startIndex = completion.FindIndex(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestState: 2 } quest && quest.QuestId == ending);
        int completionIndex = completion.FindIndex(f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate &&
            Read<ScMissionStateUpdate>(f.Body) is { MissionId: Mission, MissionState: 3 });
        Assert.True(startIndex >= 0 && completionIndex > startIndex,
            $"Quest start index {startIndex}, mission completion index {completionIndex}.");
        Assert.Equal(3, PlayerSaveManager.LoadMissions(session.Player.Uid).Missions.Single(m => m.MissionId == Mission).MissionState);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FungusRadioStartsTheOriginalRouteAndAwardsTheMissionAfterThreeRealHandIns(bool collectBeforeIntro)
    {
        const int script = 110000;
        const string mission = "mission_sid_e2m2";
        const string intro = mission + "_q#0";
        const string collect = mission + "_q#1";
        const string handIn = mission + "_q#2";
        const string ending = mission + "_q#3";
        using var session = new Session(position: new(467.8f, 47.86f, 259.9f));
        var load = new CsSceneLoadFinish { SceneName = Map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        await session.Dispatch(CmdId.CsSceneSetLevelScriptActive,
            new CsSceneSetLevelScriptActive { SceneName = Map, ScriptId = script, IsActive = true });
        Assert.Equal(LevelScriptState.Active, session.Player.LevelScripts.GetScriptState(Map, script));
        Assert.False(session.Player.Missions.HasMission(mission));
        await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = mission });
        Assert.False(session.Player.Missions.HasMission(mission));

        var signal = new CsSceneLevelScriptEventTrigger { SceneName = Map, ScriptId = script, EventName = "acceptmission_sid_e2m2" };
        var start = await session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, signal);
        Assert.Equal((int)CmdId.ScSceneLevelScriptEventTrigger, start[0].Head.MsgId);
        Assert.True(session.Player.Missions.IsQuestProcessing(intro));
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#0_1"));
        Assert.True(LevelScriptManager.IsBoolTrue(session.Player.LevelScripts.GetProperty(Map, script, Flag)!));
        Assert.False(session.Player.IsEntityVisible(110003));
        Assert.Single(await session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, signal));

        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_sid_e2m2q2", TrunkIdList = ["dlg_sid_e2m2q1_42"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(intro));
        if (!collectBeforeIntro)
        {
            await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_sid_e2m2q2", TrunkIdList = ["dlg_sid_e2m2q1_27"] });
            Assert.True(session.Player.Missions.IsQuestProcessing(collect));
        }
        Assert.False(session.Player.IsEntityVisible(110003));

        for (int number = 1; number <= 3; number++)
        {
            ulong id = (ulong)(109999 + number);
            string item = $"item_databasefor006_{number}";
            var pos = session.Scene.InteractivesById[id].Position;
            await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(pos.X, pos.Y, pos.Z) } }]
            });
            Assert.True(session.Player.IsEntityVisible(id), $"Database {id} is not streamed.");
            Assert.True(session.Player.TryGetInteractiveBool(id, "is_collectable", out bool enabled) && enabled,
                $"Database {id} is not collectable.");
            await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
            {
                SceneName = Map, Id = id,
                Properties = new() { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
            });
            Assert.False(session.Player.TryGetInteractiveBool(id, "is_collected", out bool already) && already);
            var pickup = new CsSceneInteractiveEventTrigger { Id = id, SceneName = Map, EventName = "default_key" };
            await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, pickup);
            await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, pickup);
            Assert.Equal(1, session.Player.Inventory.GetTotalCount(item));
            Assert.Equal(!collectBeforeIntro && number < 3, session.Player.Missions.IsQuestProcessing(collect));
        }
        var finalDialog = new CsFinishDialog { DialogId = "dlg_sid_e2m2q3", TrunkIdList = ["dlg_sid_e2m2q1_33", "dlg_sid_e2m2q1_34"] };
        await session.Dispatch(CmdId.CsFinishDialog, finalDialog);
        Assert.True(session.Player.Missions.IsQuestProcessing(collectBeforeIntro ? intro : handIn));
        Assert.Equal(!collectBeforeIntro, session.Player.IsEntityVisible(110003));

        for (int number = 1; number <= 3; number++)
        {
            string quest = $"{mission}_q#0_{number + 1}";
            string item = $"item_databasefor006_{number}";
            var submitted = await session.Dispatch(CmdId.CsSceneSubmitItem, new CsSceneSubmitItem
            {
                SubmitId = $"submit_006_database_{number}", SourceType = (int)SubmitSourceType.Mission,
                Mission = new() { QuestId = quest }, SubmitItemList = [new() { ItemId = item, Count = 1 }]
            });
            Assert.True(Read<ScSceneSubmitItem>(submitted.Single(f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem).Body).Ret);
            session.ReloadRuinsState();
            await session.Dispatch(CmdId.CsSceneLoadFinish, load);
            Assert.Equal(0, session.Player.Inventory.GetTotalCount(item));
            Assert.Equal(3, session.Player.Missions.ActiveQuests[quest].QuestState);
        }

        if (collectBeforeIntro)
        {
            await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_sid_e2m2q2", TrunkIdList = finalDialog.TrunkIdList });
            Assert.True(session.Player.Missions.IsQuestProcessing(handIn));
        }

        const string weapon = "wpn_0026";
        long before = session.Player.Inventory.GetTotalCount(weapon);
        var finish = await session.Dispatch(CmdId.CsFinishDialog, finalDialog);
        Assert.Contains(finish, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestId: ending, QuestState: 2 });
        Assert.Equal(3, PlayerSaveManager.LoadMissions(session.Player.Uid).Missions.Single(m => m.MissionId == mission).MissionState);
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(weapon));
        await session.Dispatch(CmdId.CsFinishDialog, finalDialog);
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(weapon));
    }

    [Fact]
    public async Task RyansMissionUsesTheAcceptedTrunkAndCurrentPlatformPositions()
    {
        const string map = PreventionSideMission.Map;
        var ryan = new Vector(453.2f, 82.109f, 415.42f);
        using var session = new Session(position: ryan, sceneName: map);
        var available = session.ClientMissionSnapshot();
        Assert.Equal(1, available.Missions[PreventionSideMission.Mission].MissionState);
        Assert.DoesNotContain(PreventionSideMission.Arrival, available.CurQuests.Keys);
        Assert.NotEqual(PreventionSideMission.Mission, available.TrackMissionId);
        Assert.DoesNotContain(session.Player.Missions.ExportSave().Missions,
            mission => mission.MissionId == PreventionSideMission.Mission);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(20001));
        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = PreventionSideMission.Mission }));
        var intro = new CsFinishDialog { DialogId = PreventionSideMission.IntroDialog, TrunkIdList = [] };
        var declined = await session.Dispatch(CmdId.CsFinishDialog, intro);
        Assert.Equal((int)CmdId.ScFinishDialog, declined[0].Head.MsgId);
        Assert.DoesNotContain(declined, f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        Assert.False(session.Player.Missions.HasMission(PreventionSideMission.Mission));
        intro.TrunkIdList = [PreventionSideMission.IntroAcceptedTrunk];
        var started = await session.Dispatch(CmdId.CsFinishDialog, intro);
        Assert.Equal((int)CmdId.ScFinishDialog, started[0].Head.MsgId);
        Assert.Equal(2, session.ClientMissionSnapshot().Missions[PreventionSideMission.Mission].MissionState);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.Arrival));
        Assert.True(session.Player.IsEntityVisible(20005));

        var terminal = session.Scene.InteractivesById[20005].Position;
        // Native arrival may precede the next movement packet; the template
        // trigger can report while the last server position is outside 5 m.
        var arrived = await Objective(PreventionSideMission.Arrival, "676c3138", 1);
        Assert.Equal((int)CmdId.ScQuestObjectivesUpdate, arrived[0].Head.MsgId);
        Assert.Equal(19UL, arrived[0].Head.UpSeqId);
        var arrivalReply = Read<ScQuestObjectivesUpdate>(arrived[0].Body);
        Assert.Equal(PreventionSideMission.Arrival, arrivalReply.QuestId);
        Assert.True(Assert.Single(arrivalReply.QuestObjectives).IsComplete);
        Assert.Contains(arrived.Skip(1), f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestId: PreventionSideMission.ReadTerminal, QuestState: 2 });
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.ReadTerminal));
        await Move(ryan);
        AssertEmptyObjectiveReply(await Objective(PreventionSideMission.ReadTerminal, "0fbadd36", 1),
            PreventionSideMission.ReadTerminal);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.ReadTerminal));
        var savedTerminal = PlayerSaveManager.LoadMissions(session.Player.Uid);
        Assert.DoesNotContain(savedTerminal.Quests, q => q.QuestId == PreventionSideMission.Arrival);
        Assert.Contains(savedTerminal.Quests,
            q => q.QuestId == PreventionSideMission.ReadTerminal && q.QuestState == 2 && q.Objectives.All(o => !o.IsComplete));
        await Move(new Vector(terminal.X, terminal.Y, terminal.Z));
        var recordedRead = await ReadPage(PreventionSideMission.FirstPage);
        Assert.Contains(recordedRead, f => f.Head.MsgId == (int)CmdId.ScBitsetAdd);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.AlignPlatforms));
        Assert.All(PreventionSideMission.PlatformHints, quest => Assert.True(session.Player.Missions.IsQuestProcessing(quest)));

        await Objective(PreventionSideMission.AlignPlatforms, "e5c74b4b", 3);
        await Platform(50300, 0, true);
        await Platform(50319, 0, true);
        await Platform(50300, 1, false);
        var thirdAligned = await Platform(50320, 0, false);
        Assert.Contains(thirdAligned, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestId: "mission_sid_e2m1_q#3_3_1", QuestState: 2 });
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.AlignPlatforms));
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.AlignPlatforms));

        var lastAligned = await Platform(50300, 0, true);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.ReadUpdatedTerminal));
        Assert.Contains(lastAligned, f => f.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty &&
            Read<ScSceneUpdateInteractiveProperty>(f.Body) is { Id: 20013, ClientOperate: false } terminalUpdate &&
            terminalUpdate.Properties.GetValueOrDefault("terminal_id")?.ValueStringList.Single() == "term_sid_e2m1_2");
        await ReadPage(PreventionSideMission.FirstPage);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.ReadUpdatedTerminal));
        await ReadPage(PreventionSideMission.SecondPage);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.ReturnToRyan));

        const string weapon = "wpn_0024";
        long before = session.Player.Inventory.GetTotalCount(weapon);
        await Move(ryan);
        var finalDialog = new CsFinishDialog { DialogId = PreventionSideMission.FinalDialog };
        var ended = await session.Dispatch(CmdId.CsFinishDialog, finalDialog);
        Assert.Contains(ended, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestId: PreventionSideMission.Ending, QuestState: 2 });
        Assert.Equal(3, PlayerSaveManager.LoadMissions(session.Player.Uid).Missions
            .Single(m => m.MissionId == PreventionSideMission.Mission).MissionState);
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[PreventionSideMission.Mission].MissionState);
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(weapon));
        await session.Dispatch(CmdId.CsFinishDialog, finalDialog);
        await session.Dispatch(CmdId.CsFinishDialog, intro);
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(weapon));

        Task Move(Vector pos) => session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = pos } }]
        });
        Task<List<(CsHead Head, byte[] Body)>> Objective(string quest, string condition, int value) =>
            session.Dispatch(CmdId.CsUpdateQuestObjective,
            new CsUpdateQuestObjective
            {
                QuestId = quest,
                ObjectiveValueOps = [new() { ConditionId = condition, Value = value }]
            });
        Task<List<(CsHead Head, byte[] Body)>> ReadPage(string page) =>
            session.Dispatch(CmdId.CsPrtsMarkTerminalRead, new CsPrtsMarkTerminalRead { TerminalContentId = page });
        Task<List<(CsHead Head, byte[] Body)>> Platform(ulong id, int step, bool powered) =>
            session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
            {
                SceneName = map, Id = id,
                Properties = new()
                {
                    ["step"] = new() { ValueType = 3, RealType = 3, ValueIntList = [step] },
                    ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [powered] }
                }
            });
    }

    [Fact]
    public async Task RyansSavedReadAndConsumedAreaRecoverOnReturnToTerminal()
    {
        const string map = PreventionSideMission.Map;
        using var session = new Session(position: new(453.2f, 82.109f, 415.42f), sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
        {
            DialogId = PreventionSideMission.IntroDialog,
            TrunkIdList = [PreventionSideMission.IntroAcceptedTrunk]
        });
        await session.Dispatch(CmdId.CsPrtsMarkTerminalRead,
            new CsPrtsMarkTerminalRead { TerminalContentId = PreventionSideMission.FirstPage });
        await Move(new(461.056f, 74.679f, 479.106f));
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.Arrival));
        await session.Dispatch(CmdId.CsSceneDestroyEntity, new CsSceneDestroyEntity { SceneName = map, IdList = [20005] });
        await Move(new(453.2f, 82.109f, 415.42f));
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityDead(20005));
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.Arrival));

        var recovered = await Move(new(461.056f, 74.679f, 479.106f));
        var updates = recovered.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Read<ScQuestStateUpdate>(f.Body)).ToList();
        Assert.Contains(updates, state => state.QuestId == PreventionSideMission.Arrival && state.QuestState == 3);
        Assert.Contains(updates, state => state.QuestId == PreventionSideMission.ReadTerminal && state.QuestState == 3);
        Assert.True(session.Player.Missions.IsQuestProcessing(PreventionSideMission.AlignPlatforms));
        Assert.DoesNotContain(await Move(new(461.056f, 74.679f, 479.106f)),
            f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate);

        Task<List<(CsHead Head, byte[] Body)>> Move(Vector position) =>
            session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
            });
    }

    [Fact]
    public async Task FieldCultivationUsesOriginalFightGuideHarvestAndReport()
    {
        const string map = FieldCultivationMission.Map;
        var edel = new Vector(841.16f, 82.6241f, 316.52f);
        using var session = new Session(position: edel, sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(10000));
        Assert.Equal(1, session.ClientMissionSnapshot().Missions[FieldCultivationMission.Mission].MissionState);
        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = FieldCultivationMission.Mission }));
        await Dialog("dlg_lv005_Dn15_2", "dlg_lv005_Dn16_08");
        Assert.False(session.Player.Missions.HasMission(FieldCultivationMission.Mission));
        await Dialog("dlg_lv005_Dn15_2", FieldCultivationMission.AcceptedTrunk);
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.ClearFarms));
        Assert.Equal(2, session.ClientMissionSnapshot().Missions[FieldCultivationMission.Mission].MissionState);

        await Move(new(805.13f, 81.8f, 300.64f));
        Assert.True(session.Player.IsEntityVisible(10013));
        Assert.True(session.Player.IsEntityVisible(10015));
        await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 10013 });
        await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 10013 });
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.ClearFarms));
        var lastKill = await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 10015 });
        Assert.Contains(lastKill, f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup &&
            Read<ScAcceptGuideGroup>(f.Body).GuideGroupId == FieldCultivationMission.Guide);
        Assert.True(session.Player.IsEntityVisible(10016));
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.InspectPlots));

        await session.Dispatch(CmdId.CsCompleteGuideGroup, new CsCompleteGuideGroup { GuideGroupId = FieldCultivationMission.Guide });
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.Report));
        Assert.True(session.Player.Missions.IsQuestProcessing("mission_hide_rabbit_#1"));
        Assert.False(session.Player.IsEntityVisible(140118));
        await Move(new(792.6671f, 83.0643f, 322.640778f));
        await session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, new CsSceneLevelScriptEventTrigger
        {
            SceneName = map, ScriptId = 140002, EventName = "radio"
        });
        Assert.True(session.Player.IsEntityVisible(140118));
        Assert.True(session.Player.IsEntityVisible(140121));
        Assert.False(session.Player.IsEntityVisible(140122));
        await Pick(140118);
        Assert.True(session.Player.Missions.IsQuestProcessing("mission_hide_rabbit_#1"));
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.IsQuestProcessing("mission_hide_rabbit_#1"));
        await Pick(140121);
        Assert.Equal(3, session.Player.Missions.ActiveQuests["mission_hide_rabbit_#1"].QuestState);

        const string reward = "wpn_0024";
        long before = session.Player.Inventory.GetTotalCount(reward);
        await Move(edel);
        var finished = await Dialog(FieldCultivationMission.ReportDialog, "dlg_lv005_Dn16_02");
        Assert.Contains(finished, f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(f.Body) is { QuestId: FieldCultivationMission.Ending, QuestState: 2 });
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[FieldCultivationMission.Mission].MissionState);
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(reward));
        await Dialog(FieldCultivationMission.ReportDialog, "dlg_lv005_Dn16_02");
        Assert.Equal(before + 1, session.Player.Inventory.GetTotalCount(reward));

        Task<List<(CsHead Head, byte[] Body)>> Dialog(string name, string trunk) =>
            session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = name, TrunkIdList = [trunk] });
        Task Move(Vector position) => session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
        });
        Task Pick(ulong id) => session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
        {
            SceneName = map, Id = id, EventName = "gain_pickable"
        });
    }

    [Fact]
    public async Task FieldCultivationRecoversTheNativeInspectionWhenTheGuideSendsNoCompletion()
    {
        const string map = FieldCultivationMission.Map;
        using var session = new Session(FieldCultivationMission.InspectPlots,
            new Vector(841.16f, 82.6241f, 316.52f), map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(10016));

        var inside = new Vector(807.11f, 80.38f, 299.513f);
        await Move(inside);
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.InspectPlots));
        await Move(new(841.16f, 82.6241f, 316.52f));
        await session.Dispatch(CmdId.CsSceneDestroyEntity, new CsSceneDestroyEntity { SceneName = map, IdList = [10016] });
        PlayerSaveManager.SaveMissions(session.Player.Uid, session.Player.Missions.ExportSave());
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityDead(10016));
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.InspectPlots));

        await Move(inside);
        Assert.True(session.Player.Missions.IsQuestProcessing(FieldCultivationMission.Report));
        Assert.True(session.Player.Missions.IsQuestProcessing("mission_hide_rabbit_#1"));
        Assert.False(session.Player.Missions.IsGuideGroupCompleted(FieldCultivationMission.Guide));

        Task Move(Vector position) => session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
        });
    }

    [Fact]
    public async Task TerrellRequiresThreeAuthoredPlantPairsAndCompletesTheirSupportingMission()
    {
        const string map = TerrellMission.Map;
        using var session = new Session(position: new(841.16f, 82.6241f, 316.52f), sceneName: map, fieldReportCompleted: true);
        var load = new CsSceneLoadFinish { SceneName = map };
        Assert.Equal(1, session.ClientMissionSnapshot().Missions[TerrellMission.Mission].MissionState);
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.IsQuestProcessing(TerrellMission.Collect));
        Assert.NotEqual(TerrellMission.PlantMission, session.Player.Missions.TrackMissionId);
        Assert.Equal(LevelScriptState.Active, session.Player.LevelScripts.GetScriptState(map, TerrellMission.PatrolOwner));
        Assert.False(session.Player.IsEntityVisible(140118));
        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = TerrellMission.Mission }));

        await FinishDialog(FieldCultivationMission.AcceptedTrunk);
        Assert.False(session.Player.Missions.HasMission(TerrellMission.Mission));
        await FinishDialog("dlg_lv005_Dn16_06_2");
        Assert.True(session.Player.Missions.IsQuestProcessing(TerrellMission.Follow));

        await session.Dispatch(CmdId.CsUpdateQuestObjective, new CsUpdateQuestObjective
        {
            QuestId = TerrellMission.Follow,
            ObjectiveValueOps = [new() { ConditionId = "0e5016bf", Value = 1 }]
        });
        Assert.All(session.Player.Missions.ActiveQuests[TerrellMission.Follow].Objectives.Values, o => Assert.False(o.IsComplete));

        await Discover(140004, 140122);
        Assert.Equal(3, session.Player.Missions.ActiveQuests[TerrellMission.Follow + "_2"].QuestState);
        await Pick(140122);
        Assert.False(session.Player.Missions.ActiveQuests[TerrellMission.Follow].Objectives["ed3ae84d"].IsComplete);
        await Pick(140136);
        Assert.True(session.Player.Missions.ActiveQuests[TerrellMission.Follow].Objectives["ed3ae84d"].IsComplete);
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.ActiveQuests[TerrellMission.Follow].Objectives["ed3ae84d"].IsComplete);

        await Discover(140005, 140123);
        await Pick(140123);
        await Pick(140124);
        Assert.True(session.Player.Missions.IsQuestProcessing(TerrellMission.Follow));
        await Discover(140002, 140118);
        await Pick(140118);
        Assert.True(session.Player.Missions.IsQuestProcessing(TerrellMission.Follow));
        long before = session.Player.Wallet.Gold;
        await Pick(140121);
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[TerrellMission.Mission].MissionState);
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[TerrellMission.PlantMission].MissionState);
        Assert.True(session.Player.Wallet.Gold > before);
        long after = session.Player.Wallet.Gold;
        await Pick(140121);
        Assert.Equal(after, session.Player.Wallet.Gold);

        Task FinishDialog(string trunk) => session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
        {
            DialogId = "dlg_lv005_Dn15_2", TrunkIdList = [trunk]
        });
        async Task Discover(int scriptId, ulong plantId)
        {
            var pos = session.Scene.InteractivesById[plantId].Position;
            await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(pos.X, pos.Y, pos.Z) } }]
            });
            await session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, new CsSceneLevelScriptEventTrigger
            {
                SceneName = map, ScriptId = scriptId, EventName = "radio"
            });
            Assert.True(session.Player.IsEntityVisible(plantId));
        }
        Task Pick(ulong id) => session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
        {
            SceneName = map, Id = id, EventName = "gain_pickable"
        });
    }

    [Fact]
    public async Task RejectsInactiveAndForeignEventsAndDoesNotTrustTheClientFlag()
    {
        using var session = new Session();
        Assert.Single(await session.Trigger());
        session.Player.LevelScripts.ForceSetState(Map, Owner, LevelScriptState.Active, session.Scene);
        Assert.Single(await session.Trigger("map01_lv005"));
        Assert.Single(await session.Trigger(script: 90003));
        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = Mission }));

        var frames = await session.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty, new CsSceneUpdateLevelScriptProperty
        {
            SceneName = Map, ScriptId = Owner,
            Properties = new() { [Flag] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        var reply = Read<ScSceneUpdateLevelScriptProperty>(frames[0].Body);
        Assert.False(reply.ClientOperate);
        Assert.False(LevelScriptManager.IsBoolTrue(reply.Properties[Flag]));
        Assert.False(session.Player.Missions.HasMission(Mission));
    }

    [Fact]
    public async Task FailedSaveRollsBackBothStatesAndAllowsRetry()
    {
        using var session = new Session();
        session.Player.LevelScripts.ForceSetState(Map, Owner, LevelScriptState.Active, session.Scene);
        string blockedRoot = Path.Combine(session.Root, "blocked-save-root");
        File.WriteAllText(blockedRoot, "");
        using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
            Assert.Single(await session.Trigger());

        Assert.False(session.Player.Missions.HasMission(Mission));
        Assert.False(LevelScriptManager.IsBoolTrue(session.Player.LevelScripts.GetProperty(Map, Owner, Flag)!));
        Assert.Contains(await session.Trigger(), f => f.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    [Fact]
    public async Task ChipTreasureReconcilesEarlyNativeEventAndRequiresThreeOpenedCaches()
    {
        const string map = ChipTreasureMission.Map;
        const string mission = ChipTreasureMission.Mission;
        const string quest = ChipTreasureMission.Quest;
        using var session = new Session(position: new(765.19f, 83.87f, 287.69f), sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        session.Player.LevelScripts.ForceSetState(map, ChipTreasureMission.Owner, LevelScriptState.Active, session.Scene);

        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = mission }));
        var early = await Start(ChipTreasureMission.Owner);
        Assert.Contains(early, frame => frame.Head is { MsgId: (int)CmdId.ScSceneLevelScriptEventTrigger, UpSeqId: 19 });
        Assert.False(session.Player.Missions.HasMission(mission));
        await Open(50497);
        Assert.False(ChipTreasureMission.IsCollected(session.Player, 50497));

        await Pick(50361);
        Assert.True(session.Player.Missions.IsQuestProcessing(quest));
        Assert.DoesNotContain(await Start(ChipTreasureMission.Owner), frame => frame.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        await session.Dispatch(CmdId.CsUpdateQuestObjective, new CsUpdateQuestObjective
        {
            QuestId = quest,
            ObjectiveValueOps = [new() { ConditionId = "aa744df0", Value = 3, IsAdd = false }]
        });
        Assert.True(session.Player.Missions.IsQuestProcessing(quest));

        await Reveal(50372);
        await Open(50372);
        Assert.False(ChipTreasureMission.IsCollected(session.Player, 50372));
        await Reveal(50497);
        Assert.Contains(await Open(50497), frame => frame.Head.MsgId == (int)CmdId.ScRewardToSceneBegin);
        Assert.DoesNotContain(await Open(50497), frame => frame.Head.MsgId == (int)CmdId.ScRewardToSceneBegin);
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.Missions.IsQuestProcessing(quest));
        Assert.True(ChipTreasureMission.IsCollected(session.Player, 50497));

        await Move(new(813.77f, 93.06f, 357.35f));
        await Pick(50365);
        await Reveal(50631);
        await Open(50631);
        Assert.True(session.Player.Missions.IsQuestProcessing(quest));

        await Move(new(854.28f, 82.62f, 298.78f));
        await Pick(50364);
        await Reveal(50372);
        long goldBeforeFinalCache = session.Player.Wallet.Gold;
        var completed = await Open(50372);
        Assert.Contains(completed, frame => frame.Head.MsgId == (int)CmdId.ScMissionStateUpdate &&
            Read<ScMissionStateUpdate>(frame.Body) is { MissionId: mission, MissionState: 3 });
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[mission].MissionState);
        Assert.Equal(goldBeforeFinalCache + 304 + 726, session.Player.Wallet.Gold);
        Assert.DoesNotContain(await Open(50372), frame => frame.Head.MsgId == (int)CmdId.ScRewardToSceneBegin);
        Assert.Equal(goldBeforeFinalCache + 304 + 726, session.Player.Wallet.Gold);

        Task<List<(CsHead Head, byte[] Body)>> Start(int owner) =>
            session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, new CsSceneLevelScriptEventTrigger
                { SceneName = map, ScriptId = owner, EventName = mission });
        Task Pick(ulong id) => session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = map, Id = id,
            Properties = new() { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        Task Reveal(ulong id) => session.Dispatch(CmdId.CsSceneCreateEntity, new CsSceneCreateEntity
            { SceneName = map, EntityInfos = [new() { Id = id, EntityOpType = 2 }] });
        Task<List<(CsHead Head, byte[] Body)>> Open(ulong id) =>
            session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
                { SceneName = map, Id = id, EventName = "default" });
        Task Move(Vector position) => session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }] });
    }

    [Fact]
    public async Task ChipTreasureRestoresAnAuthoredPickupOnReconnect()
    {
        const string map = ChipTreasureMission.Map;
        using var session = new Session(position: new(841.16f, 82.62f, 316.52f), sceneName: map);
        session.Player.LevelScripts.ForceSetState(map, ChipTreasureMission.Owner, LevelScriptState.Active, session.Scene);
        session.MarkBoxCollected(50365);

        var unrelated = await session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, new CsSceneLevelScriptEventTrigger
            { SceneName = map, ScriptId = 50012, EventName = ChipTreasureMission.Mission });
        Assert.DoesNotContain(unrelated, frame => frame.Head.MsgId == (int)CmdId.ScMissionStateUpdate);
        Assert.False(session.Player.Missions.HasMission(ChipTreasureMission.Mission));

        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.True(session.Player.Missions.IsQuestProcessing(ChipTreasureMission.Quest));
        Assert.False(ChipTreasureMission.IsCollected(session.Player, 50631));
    }

    [Fact]
    public async Task ReadingStartsAtTassiaCountsEarlierPagesAcrossMapsAndPaysAfterTheReport()
    {
        const string map = ReadingSideMission.Map;
        const string mission = ReadingSideMission.Mission;
        var start = new Vector(509.66f, 105.81f, 221.55f);
        using var session = new Session(position: start, sceneName: map, readingUnlocked: true);
        var world = session.Player.ExportWorldSave();
        foreach (var (scene, id) in new (string, ulong)[]
            { ("map01_lv002", 50047), ("map01_lv003", 30025), ("map01_lv005", 120025), ("map01_lv006", 80032) })
            world.InteractivePropertiesByScene[scene] = new()
                { [id] = new() { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } } };
        session.LoadWorld(world);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(ReadingSideMission.Tassia));
        Assert.False(session.Player.IsEntityVisible(20056));
        Assert.False(session.Player.IsEntityVisible(20089));
        Assert.Equal(1, session.ClientMissionSnapshot().Missions[mission].MissionState);
        Assert.Empty(await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = mission }));
        await Dialog(ReadingSideMission.Intro, "dlg_lv001_dn4_1_1");
        Assert.False(session.Player.Missions.HasMission(mission));
        await Dialog(ReadingSideMission.Intro, "dlg_lv001_dn4_1_7");
        Assert.True(session.Player.Missions.IsQuestProcessing(ReadingSideMission.Collect));
        Assert.Equal(1, session.Player.Missions.ActiveQuests[ReadingSideMission.Collect].Objectives["6de90aae"].Values["92f27de1"]);

        await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                MotionInfo = new() { Position = new(571.96f, 123.61f, 274.79f) } }]
        });
        await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
            { SceneName = map, Id = 80016, EventName = "default_empty" });
        Assert.True(session.Player.Missions.IsQuestProcessing(ReadingSideMission.Report));
        Assert.True(session.Player.IsEntityVisible(ReadingSideMission.Tassia));
        await Dialog(ReadingSideMission.Outro, "dlg_lv001_dn4_2_6");
        Assert.True(session.Player.Missions.IsQuestProcessing(ReadingSideMission.Report));
        long gold = session.Player.Wallet.Gold;
        await Dialog(ReadingSideMission.Outro, "dlg_lv001_dn4_2_4");
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[mission].MissionState);
        long reward = session.Player.Wallet.Gold;
        Assert.True(reward > gold);
        await Dialog(ReadingSideMission.Outro, "dlg_lv001_dn4_2_4");
        Assert.Equal(reward, session.Player.Wallet.Gold);

        Task Dialog(string id, string trunk) => session.Dispatch(CmdId.CsFinishDialog,
            new CsFinishDialog { DialogId = id, TrunkIdList = [trunk] });
    }

    [Fact]
    public async Task CompletingE1m2RetiresTheWholeEarlyHubNpcFile()
    {
        const string map = "map01_lv001";
        var position = new Vector(421.181f, 106.056f, 235.337f);
        using var session = new Session(position: position, sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(20104));
        Assert.True(session.Player.IsEntityVisible(20124));
        var early = session.Scene.Npcs.Where(npc => HubStoryPlacements.IsEarlyPopulation(map, npc)).ToArray();
        Assert.Equal(14, early.Length);

        var save = session.Player.Missions.ExportSave();
        save.Missions.Add(new() { MissionId = HubStoryPlacements.EarlyPopulationMission, MissionState = 3 });
        session.LoadMissionState(save);
        var frames = await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
        });
        var removed = frames.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectLeaveView)
            .SelectMany(frame => Read<ScObjectLeaveView>(frame.Body).ObjList).Select(obj => obj.ObjId).ToHashSet();
        Assert.Contains(20104UL, removed);
        Assert.Contains(20124UL, removed);
        Assert.All(early, npc => Assert.True(session.Player.IsRetiredStoryEntity(npc)));
        Assert.All(session.Scene.Npcs.Except(early), npc => Assert.False(session.Player.IsRetiredStoryEntity(npc)));
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.All(early, npc => Assert.False(session.Player.IsEntityVisible(npc.LevelLogicId)));
    }

    [Fact]
    public async Task HubRebuildRetiresTheAuthoredBarrierListAndOldTassiaOnExistingSaves()
    {
        const string map = ReadingSideMission.Map;
        var position = new Vector(509.66f, 105.81f, 221.55f);
        using var session = new Session(position: position, sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(20056));
        Assert.True(session.Player.IsEntityVisible(20089));
        Assert.False(session.Player.IsEntityVisible(ReadingSideMission.Tassia));

        var save = session.Player.Missions.ExportSave();
        save.Missions.Add(new() { MissionId = HubStoryPlacements.RebuildMission, MissionState = 3 });
        session.LoadMissionState(save);
        var move = await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
        });
        var removed = move.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectLeaveView)
            .SelectMany(frame => Read<ScObjectLeaveView>(frame.Body).ObjList).Select(obj => obj.ObjId).ToHashSet();
        Assert.Contains(20056UL, removed);
        Assert.Contains(20089UL, removed);
        Assert.False(session.Player.IsEntityDead(20056));
        Assert.False(session.Player.IsEntityDead(20089));

        await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        Assert.True(session.Player.IsEntityVisible(ReadingSideMission.Tassia));
        Assert.True(session.Player.IsEntityVisible(20075));
        Assert.Equal(12, session.Scene.Interactives.Count(actor => actor.RetireAfterHubRebuild));
        Assert.Equal("retired-story-phase", session.Player.GetEntityVisibilityReason(session.Scene.NpcsById[20056]));
        Assert.DoesNotContain(20056UL, session.Player.ExportWorldSave().HiddenEntitiesByScene?.GetValueOrDefault(map) ?? []);
        var recreate = await session.Dispatch(CmdId.CsSceneCreateEntity, new CsSceneCreateEntity
            { SceneName = map, EntityInfos = [new() { Id = 20056, EntityOpType = 2 }] });
        Assert.DoesNotContain(recreate, frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView);
        Assert.False(session.Player.IsEntityVisible(20056));
    }

    [Fact]
    public async Task ScottKeepsEarlierFindsAndRequiresBothHandInsBeforeTheReward()
    {
        const string map = ScottSideMission.Map;
        using var session = new Session(position: new(387.814f, 102.538f, 377.17f), sceneName: map, scottUnlocked: true);
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.Equal(1, session.ClientMissionSnapshot().Missions[ScottSideMission.Mission].MissionState);
        await Find(30012);
        await Find(30012);
        Assert.Equal(1, session.Player.Inventory.GetTotalCount("item_003_chips_1"));
        await Move(new(269.13f, 132.80f, 314.99f));
        Assert.True(session.Player.IsEntityVisible(ScottSideMission.Scott));
        await Dialog(ScottSideMission.Intro, "dlg_lv003_dn1_10");
        Assert.True(session.Player.Missions.IsQuestProcessing(ScottSideMission.Collect));
        Assert.True(session.Player.Missions.ActiveQuests[ScottSideMission.Collect].Objectives["d6233a1b"].IsComplete);

        await Move(new(520.08f, 125.63f, 363.34f));
        await Find(30024);
        Assert.True(session.Player.Missions.IsQuestProcessing(ScottSideMission.Collect));
        await Move(new(479.56f, 129.11f, 453.91f));
        await Find(30017);
        Assert.True(session.Player.Missions.IsQuestProcessing(ScottSideMission.Report));

        await Move(new(269.13f, 132.80f, 314.99f));
        await Dialog(ScottSideMission.Outro, "dlg_lv003_dn2_9");
        Assert.True(session.Player.Missions.IsQuestProcessing(ScottSideMission.Report));
        await Submit(ScottSideMission.SubmitLetter, "submit_003_chips_3", "item_003_chips_3");
        await Dialog(ScottSideMission.Outro, "dlg_lv003_dn2_9");
        Assert.True(session.Player.Missions.IsQuestProcessing(ScottSideMission.Report));
        session.ReloadRuinsState();
        Assert.Equal(3, session.Player.Missions.ActiveQuests[ScottSideMission.SubmitLetter].QuestState);
        await Submit(ScottSideMission.SubmitChips, "submit_003_chips", "item_003_chips_1", "item_003_chips_2");
        long before = session.Player.Wallet.Gold;
        await Dialog("dlg_lv003_dn2", "dlg_lv003_dn2_9");
        Assert.Equal(3, session.ClientMissionSnapshot().Missions[ScottSideMission.Mission].MissionState);
        Assert.True(session.Player.Wallet.Gold > before);
        for (int number = 1; number <= 3; number++)
            Assert.Equal(0, session.Player.Inventory.GetTotalCount($"item_003_chips_{number}"));

        Task Dialog(string id, string trunk) => session.Dispatch(CmdId.CsFinishDialog,
            new CsFinishDialog { DialogId = id, TrunkIdList = [trunk] });
        Task Find(ulong id) => session.Dispatch(CmdId.CsSceneInteractiveEventTrigger,
            new CsSceneInteractiveEventTrigger { SceneName = map, Id = id, EventName = "default_key" });
        Task Move(Vector pos) => session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = pos } }] });
        Task Submit(string quest, string id, params string[] items) => session.Dispatch(CmdId.CsSceneSubmitItem, new CsSceneSubmitItem
        {
            SourceType = (int)SubmitSourceType.Mission, SubmitId = id, Mission = new() { QuestId = quest },
            SubmitItemList = items.Select(item => new SubmitItem { ItemId = item, Count = 1 }).ToList()
        });
    }

    [Fact]
    public async Task QuarryPowerSwitchPublishesDoorStateImmediatelyAndRecoversStaleSaves()
    {
        const string map = ScottSideMission.Map;
        using var session = new Session(position: new(280.147f, 133.456f, 405.334f), sceneName: map);
        var load = new CsSceneLoadFinish { SceneName = map };
        session.Player.FullStreamingScene = SceneStreamingExperiment.AllScenes;
        var initial = await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        var firstEnter = Read<ScObjectEnterView>(initial.First(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView).Body);
        Assert.Contains(firstEnter.Detail!.InteractiveList, actor => actor.CommonInfo?.Id == 1269);
        Assert.Contains(firstEnter.Detail.InteractiveList, actor => actor.CommonInfo?.Id == 1239);
        Assert.True(session.Player.IsEntityVisible(1239));
        var opened = await Toggle(true);
        Assert.Contains(opened, frame => frame.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty &&
            Read<ScSceneUpdateInteractiveProperty>(frame.Body) is { Id: 1239, ClientOperate: false } update &&
            update.Properties["is_opened"].ValueBoolList is [true]);
        Assert.True(session.Player.TryGetInteractiveBool(1239, "is_opened", out bool isOpen) && isOpen);
        var staleClose = await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty,
            new CsSceneUpdateInteractiveProperty { SceneName = map, Id = 1239, Properties = new() { ["is_opened"] = Bool(false) } });
        Assert.Contains(staleClose, frame => IsDoorUpdate(frame) &&
            Read<ScSceneUpdateInteractiveProperty>(frame.Body) is { ClientOperate: false } delta &&
            delta.Properties["is_opened"].ValueBoolList is [true]);
        Assert.True(session.Player.TryGetInteractiveBool(1239, "is_opened", out isOpen) && isOpen);
        Assert.DoesNotContain(await Toggle(true), IsDoorUpdate);
        Assert.Contains(await Toggle(false), IsDoorUpdate);

        session.Player.LevelScripts.ForceSetState(map, 10009, LevelScriptState.Active, session.Scene);
        var terminal = await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty,
            new CsSceneUpdateInteractiveProperty { SceneName = map, Id = 1403, Properties = new() { ["is_on"] = Bool(true) } });
        Assert.Contains(terminal, IsDoorUpdate);
        Assert.Contains(await Toggle(false), IsDoorUpdate);

        session.Player.UpdateInteractiveProperties(1269, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(true) });
        Assert.Contains(await session.Dispatch(CmdId.CsSceneLoadFinish, load), IsDoorUpdate);
        Assert.True(session.Player.TryGetInteractiveBool(1239, "is_opened", out isOpen) && isOpen);
        Assert.False(session.Player.TryGetInteractiveBool(1240, "is_opened", out bool otherOpen) && otherOpen);

        Task<List<(CsHead Head, byte[] Body)>> Toggle(bool on) => session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty,
            new CsSceneUpdateInteractiveProperty { SceneName = map, Id = 1269, Properties = new() { ["is_on"] = Bool(on) } });
        static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
        static bool IsDoorUpdate((CsHead Head, byte[] Body) frame) => frame.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty &&
            Read<ScSceneUpdateInteractiveProperty>(frame.Body).Id == 1239;
    }

    [Fact]
    public async Task HubRailcarConsoleStateArrivesBeforeLevelScriptsOnDistantLoad()
    {
        const string map = "map01_lv001";
        using var session = new Session(position: new(276.2f, 115.8f, 371.5f), sceneName: map);
        session.Player.UpdateInteractiveProperties(30277, new Dictionary<string, DynamicParameter>
        {
            ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        });
        var frames = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        int sceneInfo = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        Assert.True(sceneInfo > 0);
        var console = Assert.Single(frames.Take(sceneInfo)
            .Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList),
            actor => actor.CommonInfo?.Id == 30277);
        Assert.True(Assert.Single(console.Properties["is_on"].ValueBoolList));
    }

    [Fact]
    public async Task QuarryReceiverNeedsFactoryPowerBeforeItsSwitchOpensTheGate()
    {
        const string map = "map01_lv003";
        using var session = new Session(position: new(316.326f, 131.755f, 436.393f), sceneName: map);
        Assert.True(FactoryReceiverCircuit.MatchesQuarry(session.Scene));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        var inventory = session.Player.Inventory;
        var receiver = Assert.Single(inventory.FactoryNodes, node => node.InstKey == FactoryReceiverCircuit.QuarryReceiver);
        Assert.Equal(1515UL, receiver.LogicTargetId);
        Assert.Equal("int_fac_power_port_1", receiver.InteractiveTemplateId);
        var loaded = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.Contains(loaded.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList),
            actor => actor.CommonInfo?.Id == receiver.InteractiveObjectId);
        Assert.False(await Press());
        Assert.False(session.Player.TryGetInteractiveBool(1514, "is_opened", out bool open) && open);

        var root = Assert.Single(inventory.FactoryNodes, node => node.SceneName == "map01_lv001" &&
            node.TemplateId == "sp_hub_1" && node.RepairId.Length == 0);
        var hubGate = Assert.Single(inventory.FactoryNodes, node => node.InstKey == "map01_lv001_power_gate_2");
        var quarryGate = Assert.Single(inventory.FactoryNodes, node => node.InstKey == "map01_lv003_power_gate_1");
        inventory.FactoryConnections.Add(new()
        {
            Index = inventory.AllocateFactoryConnectionIndex(), SceneName = root.SceneName,
            Ports = [new() { Id = root.NodeId }, new() { Id = hubGate.NodeId * 100 + 1 }]
        });
        var link = await session.Dispatch(CmdId.CsFactoryOp, new CsFactoryOp
        {
            OpType = (int)FactoryOpType.AddConnection,
            AddConnection = new() { SceneName = map, Ports = [new() { Id = quarryGate.NodeId * 100 + 1 },
                new() { Id = receiver.NodeId * 100 + 1 }] }
        });
        Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(link, frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body).RetCode);
        Assert.Contains(inventory.FactoryConnections, edge => edge.SceneName == map &&
            edge.Ports.Any(port => port.Id == receiver.NodeId * 100 + 1));
        Assert.Contains(link.Where(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents)
            .SelectMany(frame => Read<ScFactoryModifyRegionComponents>(frame.Body).Components),
            component => component.ComponentId == receiver.NodeId * 100 + 1 && component.PowerPole?.InPower == true);
        Assert.True(session.Player.TryGetInteractiveBool(1587, "is_enabled", out bool enabled) && enabled);
        Assert.True(await Press());
        Assert.True(session.Player.TryGetInteractiveBool(1514, "is_opened", out open) && open);

        var door = session.Scene.InteractivesById[1514].Position;
        session.Player.Position = new(door.X + 160, door.Y, door.Z);
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        ulong[] circuit = [1514, 1587, 1515, receiver.InteractiveObjectId];
        await Move(31);
        Assert.All(circuit, id => Assert.False(session.Player.IsEntityVisible(id)));
        var approach = await Move(29);
        var arrival = Assert.Single(approach.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList),
            actors => actors.Any(actor => actor.CommonInfo?.Id == 1514));
        Assert.All(circuit, id => Assert.Contains(arrival, actor => actor.CommonInfo?.Id == id));
        Assert.Contains(arrival, actor => actor.CommonInfo?.Id == 1514 && actor.Properties["is_opened"].ValueBoolList is [true]);

        Task<List<(CsHead Head, byte[] Body)>> Move(float distance) =>
            session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                    MotionInfo = new() { Position = new(door.X + distance, door.Y, door.Z) } }]
            });

        async Task<bool> Press()
        {
            await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
            {
                SceneName = map, Id = 1587,
                Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
            });
            return session.Player.TryGetInteractiveBool(1587, "is_on", out bool on) && on;
        }
    }

    [Theory]
    [InlineData("map01_lv003", 745, 553)]
    [InlineData("map01_lv003", 1400, 1502)]
    [InlineData("map01_lv006", 40033, 40042)]
    [InlineData("map01_lv006", 40036, 40038)]
    public async Task DirectGateWaitsForApproachWithItsSavedOnSwitch(string map, ulong door, ulong source)
    {
        using var session = new Session(sceneName: map);
        var position = session.Scene.InteractivesById[door].Position;
        session.Player.Position = new(position.X + 160, position.Y, position.Z);
        session.Player.UpdateInteractiveProperties(source, new Dictionary<string, DynamicParameter>
        {
            ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        });
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.False(session.Player.IsEntityVisible(door));
        Assert.False(session.Player.IsEntityVisible(source));
        var approach = await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                MotionInfo = new() { Position = new(position.X + 29, position.Y, position.Z) } }]
        });
        var arrival = Assert.Single(approach.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList),
            actors => actors.Any(actor => actor.CommonInfo?.Id == door));
        Assert.Contains(arrival, actor => actor.CommonInfo?.Id == source);
        Assert.Contains(arrival, actor => actor.CommonInfo?.Id == door && actor.Properties["is_opened"].ValueBoolList is [true]);
    }

    [Fact]
    public async Task TurnedOnOneShotSwitchStreamsWithDoorAndRejectsStaleClose()
    {
        const string map = "map01_lv001";
        using var session = new Session(position: new(276, 116, 371), sceneName: map);
        var on = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        session.Player.UpdateInteractiveProperties(70447, new Dictionary<string, DynamicParameter> { ["is_on"] = on });
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.False(session.Player.IsEntityVisible(70428));
        Assert.False(session.Player.IsEntityVisible(70447));
        var frames = await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                MotionInfo = new() { Position = new(576, 118, 414) } }]
        });
        var circuit = Assert.Single(frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList),
            actors => actors.Any(actor => actor.CommonInfo?.Id == 70428));
        Assert.Contains(circuit, actor => actor.CommonInfo?.Id == 70447);
        Assert.Contains(circuit, actor => actor.CommonInfo?.Id == 70432);
        Assert.Contains(circuit, actor => actor.CommonInfo?.Id == 70428 && actor.Properties["is_opened"].ValueBoolList is [true]);
        await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = map, Id = 70428,
            Properties = new() { ["is_opened"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] } }
        });
        Assert.True(session.Player.TryGetInteractiveBool(70428, "is_opened", out bool open) && open);
    }

    [Theory]
    [InlineData(70528, 70433, 70546, 70555)]
    [InlineData(70573, 70556, 70531, 70567)]
    public async Task HubPoweredBatteryDoorEntersWithCircuitWhenApproachedFromFarAway(
        ulong source, ulong wire, ulong input, ulong door)
    {
        const string map = "map01_lv001";
        using var session = new Session(position: new(276.1f, 115.2f, 371.5f), sceneName: map);
        ulong[] sources = door == 70567 ? [source, 70562, 70569] : [source];
        ulong[] circuit = door == 70567 ? [source, wire, input, door, 70562, 70569, 70566, 70532] :
            [source, wire, input, door];
        foreach (ulong id in sources)
            session.Player.UpdateInteractiveProperties(id,
                new Dictionary<string, DynamicParameter> { ["is_locked"] = Bool(false), ["is_on"] = Bool(true) });
        var definition = Assert.Single(DoorStateSync.BatteryArrivalCircuits(session.Scene), group => group.Door.LevelLogicId == door);
        if (door == 70567)
        {
            session.Player.UpdateInteractiveProperties(70569, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(false) });
            Assert.False(DoorStateSync.IsBatteryCircuitPowered(session.Scene, definition, session.Player));
            session.Player.UpdateInteractiveProperties(70569, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(true) });
        }
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        foreach (ulong id in circuit)
            Assert.False(session.Player.IsEntityVisible(id));

        var center = session.Scene.InteractivesById[door].Position;
        await Move(center.X + 31);
        Assert.All(circuit, id => Assert.False(session.Player.IsEntityVisible(id)));
        var frames = await Move(center.X + 29);
        var packet = Assert.Single(frames.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(frame => Read<ScObjectEnterView>(frame.Body)),
            enter => enter.Detail!.InteractiveList.Any(actor => actor.CommonInfo?.Id == door));
        var actors = packet.Detail!.InteractiveList.ToDictionary(actor => actor.CommonInfo!.Id);
        Assert.All(circuit, id => Assert.Contains(id, actors.Keys));
        Assert.True(Assert.Single(actors[door].Properties["is_opened"].ValueBoolList));

        Task<List<(CsHead Head, byte[] Body)>> Move(float x) =>
            session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                    MotionInfo = new() { Position = new(x, center.Y, center.Z) } }]
            });

        static DynamicParameter Bool(bool value) => new() { ValueType = 1, ValueBoolList = [value] };
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public async Task QuarryPoweredCircuitEntersTogetherAtThirtyMeters(bool wholeScene, bool powered, bool second)
    {
        const string quarry = ScottSideMission.Map;
        (ulong door, ulong source, ulong terminal) = second ? (1240UL, 1270UL, 1423UL) : (1239UL, 1269UL, 1403UL);
        var center = second ? new Vector(400.05f, 99.78f, 329.48f) : new Vector(284.54f, 133.37f, 404.17f);
        Vector West(float distance) => new(center.X - distance, center.Y, center.Z);
        var spawn = West(33);
        using var session = new Session(position: spawn, sceneName: quarry);
        session.Player.UpdateInteractiveProperties(source, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(powered) });
        session.Player.UpdateInteractiveProperties(door, new Dictionary<string, DynamicParameter> { ["is_opened"] = Bool(powered) });
        session.Player.UpdateInteractiveProperties(terminal, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(powered) });
        session.Player.TransitionToScene("map01_lv001", 21, new(), new());
        if (wholeScene) session.Player.FullStreamingScene = SceneStreamingExperiment.AllScenes;
        await session.Dispatch(CmdId.CsSceneTeleport, new CsSceneTeleport { SceneName = quarry, Position = spawn });
        var frames = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = quarry });
        var enterPackets = EnterPackets(frames).ToList();
        if (powered)
        {
            Assert.DoesNotContain(enterPackets.SelectMany(actors => actors), IsCircuitActor);
            await Move(West(30.5f));
            Assert.False(session.Player.IsEntityVisible(door));
            enterPackets = EnterPackets(await Move(West(29.5f))).ToList();
        }
        var circuit = Assert.Single(enterPackets, actors => actors.Any(i => i.OriginId == door));
        Assert.Contains(circuit, i => i.OriginId == terminal && i.Properties["is_on"].ValueBoolList.Single() == powered);
        Assert.Contains(circuit, i => i.OriginId == source && i.Properties["is_on"].ValueBoolList.Single() == powered);
        Assert.Equal(powered, Assert.Single(circuit, i => i.OriginId == door).Properties["is_opened"].ValueBoolList.Single());
        Assert.True(session.Player.TryGetInteractiveBool(door, "is_opened", out bool opened) && opened == powered);
        Assert.DoesNotContain(EnterPackets(await Move(West(35))).SelectMany(actors => actors), IsCircuitActor);
        Assert.True(session.Player.IsEntityVisible(door));

        bool IsCircuitActor(SceneInteractive item) => item.OriginId == door || item.OriginId == source || item.OriginId == terminal;
        static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
        static IEnumerable<List<SceneInteractive>> EnterPackets(IEnumerable<(CsHead Head, byte[] Body)> packets) =>
            packets.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .Select(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList);
        Task<List<(CsHead Head, byte[] Body)>> Move(Vector position) =>
            session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            {
                MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = position } }]
            });
    }

    [Fact]
    public void RemainingSideMissionsRequireTheirOwnEntryConditions()
    {
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        foreach (string id in catalog.All.Where(x => RemainingSideMissions.OwnsMission(x.MissionId)).Select(x => x.MissionId))
        {
            Assert.NotNull(catalog.Get(id)!.Route);
            Assert.Null(manager.AcceptMission(id, catalog, null));
        }

        var hub = new RoleBaseInfo { SceneName = RemainingSideMissions.Hub };
        Assert.False(manager.AcceptSideMissionFromDialog("dlg_side1m1q1", ["dlg_side1m1q1_1"], catalog, hub).HasAnyChange);
        Assert.True(manager.AcceptSideMissionFromDialog("dlg_side1m1q1", ["dlg_side1m1q1_11"], catalog, hub).HasAnyChange);
        manager.ReconcilePresentationStages(RemainingSideMissions.Hub, catalog, hub);
        Assert.True(manager.IsQuestProcessing(RemainingSideMissions.Duty + "_q#04b98f"));
        Assert.False(manager.EvaluateDialogConditions("dlg_side1m1q2", catalog, hub, ["dlg_side1m1q2_7"]).HasAnyChange);

        Assert.False(manager.AcceptSideMissionFromDialog("dlg_side1m9q0", ["dlg_side1m9q1a_004"], catalog, hub).HasAnyChange);
        manager.LoadFromSave(new() { Missions = [new() { MissionId = "mission_mai_e1m9", MissionState = 3 }] }, catalog);
        Assert.False(manager.AcceptSideMissionFromDialog("dlg_side1m9q0", ["dlg_side1m9q1a_006"], catalog, hub).HasAnyChange);
        Assert.True(manager.AcceptSideMissionFromDialog("dlg_side1m9q0", ["dlg_side1m9q1a_004"], catalog, hub).HasAnyChange);
        Assert.Equal(3, manager.GetScriptQuestState(RemainingSideMissions.Warehouse + "_q#01", catalog));

        var pass = new RoleBaseInfo { SceneName = RemainingSideMissions.Pass };
        Assert.True(manager.ReconcileAutomaticSideMissions(catalog, pass).HasAnyChange);
        Assert.True(manager.IsQuestProcessing(RemainingSideMissions.Trader + "#q996"));
        Assert.False(manager.EvaluateDialogConditions("dlg_sid_e1m4q1", catalog, pass, ["dlg_e1m41q1_14"]).HasAnyChange);
        Assert.True(manager.EvaluateDialogConditions("dlg_sid_e1m4q1", catalog, pass, ["dlg_e1m41q1_13"]).HasAnyChange);
        Assert.True(manager.IsQuestProcessing(RemainingSideMissions.TraderBattle));
        Assert.False(manager.ReconcilePresentationStages(RemainingSideMissions.Pass, catalog, pass).HasAnyChange);
    }

    [Fact]
    public async Task HeroMementoRequiresTheAuthoredFindAndRichardHandIn()
    {
        const string scene = RemainingSideMissions.Chasm;
        const string mission = RemainingSideMissions.Memento;
        const string item = RemainingSideMissions.Headpiece;
        using var session = new Session(sceneName: scene, position: new(486.06f, 69.3f, 429.73f));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.False(session.Player.Missions.HasMission(mission));
        var collect = new CsSceneInteractiveEventTrigger { Id = 30620, SceneName = scene, EventName = "default_key" };
        await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, collect);
        Assert.Equal(0, session.Player.Inventory.GetTotalCount(item));

        session.Player.UpdateInteractiveProperties(30620, new Dictionary<string, DynamicParameter>
            { ["is_collectable"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } });
        var key = Assert.Single(session.Scene.InteractivesById[30620].Properties.Single(p => p.Key == "key").Value!.ValueArray);
        string? authoredKey = key.ValueString;
        key.ValueString = "unknown_reward";
        var rejected = await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
        {
            Id = collect.Id, SceneName = scene, EventName = collect.EventName,
            Properties = new()
            {
                ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
            }
        });
        key.ValueString = authoredKey;
        AssertPickupAck(Assert.Single(rejected).Head);
        Assert.False(session.Player.TryGetInteractiveBool(30620, "is_collected", out bool collected) && collected);
        Assert.Equal(0, session.Player.Inventory.GetTotalCount(item));
        Assert.False(session.Player.Missions.HasMission(mission));

        var accepted = await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, collect);
        Assert.Equal((int)CmdId.ScItemBagSyncModify, accepted[0].Head.MsgId);
        Assert.Equal((int)CmdId.ScSceneUpdateInteractiveProperty, accepted[1].Head.MsgId);
        var update = Read<ScSceneUpdateInteractiveProperty>(accepted[1].Body);
        Assert.Equal(30620UL, update.Id);
        Assert.True(Assert.Single(update.Properties["is_collected"].ValueBoolList));
        AssertPickupAck(accepted[2].Head);
        var persisted = PlayerSaveManager.LoadWorld(session.Player.Uid, out _);
        Assert.True(Assert.Single(persisted.InteractivePropertiesByScene[scene][30620]["is_collected"].ValueBoolList));
        AssertPickupAck(Assert.Single(await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, collect)).Head);
        Assert.Equal(1, session.Player.Inventory.GetTotalCount(item));
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#1"));
        await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(572.051f, 63.0976563f, 379.259f) } }]
        });
        Assert.True(session.Player.IsEntityVisible(50024));
        await session.Dispatch(CmdId.CsSceneSubmitItem, new CsSceneSubmitItem
        {
            SourceType = (int)SubmitSourceType.Mission, SubmitId = "submit_006_headdress_1",
            Mission = new() { QuestId = mission + "_q#1" }, SubmitItemList = [new() { ItemId = item, Count = 1 }]
        });
        Assert.Equal(0, session.Player.Inventory.GetTotalCount(item));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_e2m5q20", TrunkIdList = ["dlg_e2m5q20_002"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#3"));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_e2m5q20", TrunkIdList = ["dlg_e2m5q22_010"] });
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(mission));

        static void AssertPickupAck(CsHead head)
        {
            Assert.Equal((int)CmdId.ScSceneInteractiveEventTrigger, head.MsgId);
            Assert.Equal(19UL, head.UpSeqId);
        }
    }

    [Fact]
    public async Task CompletedParkTerminalMissionDoesNotReenableItsCutscenes()
    {
        const string scene = RemainingSideMissions.Park;
        using var session = new Session(sceneName: scene, position: new(559.3f, 87.8f, 481.7f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = StoryScenePhases.ParkTerminalMission, MissionState = 3 }] });
        var loaded = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        var snapshot = Read<ScSelfSceneInfo>(Assert.Single(loaded, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        foreach (int id in StoryScenePhases.ParkTerminalControllers)
        {
            Assert.Contains(snapshot.LevelScripts, s => s.ScriptId == id && s.State == (int)LevelScriptState.Disabled);
            var late = await session.Dispatch(CmdId.CsSceneSetLevelScriptActive, new CsSceneSetLevelScriptActive
                { SceneName = scene, ScriptId = id, IsActive = true });
            var state = Read<ScSceneLevelScriptStateNotify>(Assert.Single(late,
                f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify).Body);
            Assert.Equal((int)LevelScriptState.Disabled, state.State);
        }
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(StoryScenePhases.ParkTerminalMission));
    }

    [Fact]
    public async Task BoxUsesTheAuthoredAreaAndCounterBeforeRevealingItsFirstActor()
    {
        const string scene = RemainingSideMissions.Park;
        const string mission = RemainingSideMissions.Box;
        using var session = new Session(sceneName: scene, position: new(645, 102.2f, 428.81f));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.False(session.Player.Missions.HasMission(mission));
        Assert.False(session.Player.IsEntityVisible(100056));
        await Count(3);
        await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(612.93f, 102.196304f, 428.81f) } }]
        });
        Assert.False(session.Player.Missions.HasMission(mission));
        await Count(2);
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#01"));
        Assert.True(session.Player.IsEntityVisible(100056));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side2m202q1", TrunkIdList = ["dlg_side2m202_009a"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#02"));
        await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = scene, Id = 100071,
            Properties = new() { ["is_interacted"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#03"));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.IsEntityVisible(100056));
        Assert.False(session.Player.IsEntityVisible(100146));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
        {
            DialogId = "dlg_side2m202standby",
            TrunkIdList = ["dlg_side2m202_027", "dlg_e2m2q10_02", "dlg_e2m2q10_20"]
        });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#03"));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side2m202q2", TrunkIdList = ["dlg_side2m202_026a"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#04"));
        var terminal = await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
        {
            SceneName = scene, Id = 30195, EventName = "default",
            Properties = new()
            {
                ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] },
                ["is_enabled"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] },
                ["is_do_once"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] },
                ["is_locked"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
            }
        });
        Assert.DoesNotContain(terminal, p => p.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
            Read<ScSceneLevelScriptStateNotify>(p.Body).ScriptId == 100009);
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#05"));
        Assert.True(session.Player.IsEntityVisible(100056));
        Assert.False(session.Player.IsEntityVisible(100146));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side2m202q2", TrunkIdList = ["dlg_side2m202_054a"] });
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(mission));

        Task Count(int count) => session.Dispatch(CmdId.CsSceneUpdateLevelScriptProperty,
            new CsSceneUpdateLevelScriptProperty { SceneName = scene, ScriptId = 100013, Properties = new()
                { ["countEnemy"] = new() { ValueType = 3, RealType = 3, ValueIntList = [count] } } });
    }

    [Fact]
    public async Task TraderBattleRequiresAreaAndAllFiveOriginalEnemies()
    {
        const string scene = RemainingSideMissions.Pass;
        const string mission = RemainingSideMissions.Trader;
        using var session = new Session(sceneName: scene, position: new(207.87f, 30.2280388f, 119.806f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = "mission_mai_e1m9", MissionState = 3 }] });
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.IsEntityVisible(70040));
        await session.Dispatch(CmdId.CsTrackMission, new CsTrackMission { MissionId = mission });
        var afterIntro = await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_sid_e1m4q1", TrunkIdList = ["dlg_e1m41q1_13"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TraderBattle));
        var hud = Read<ScSyncAllMission>(Assert.Single(afterIntro,
            frame => frame.Head.MsgId == (int)CmdId.ScSyncAllMission).Body);
        Assert.Equal(mission, hud.TrackMissionId);
        Assert.Single(hud.CurQuests[RemainingSideMissions.TraderBattle + "_0"].QuestObjectives);
        var area = session.Scene.FindInteractiveByMissionArea("misision_sid_e1m4_fightarea")!;
        await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new()
                { Position = new(area.Position.X, area.Position.Y, area.Position.Z) } }]
        });
        foreach (ulong id in (ulong[])[87, 88, 93, 573])
            await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = id });
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TraderBattle));
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TraderBattle));
        Assert.True(session.Player.IsEntityVisible(92));
        Assert.False(session.Player.IsEntityDead(92));
        var restored = session.ClientMissionSnapshot().CurQuests[RemainingSideMissions.TraderBattle + "_0"];
        Assert.Equal(2, restored.QuestState);
        Assert.Equal(4, Assert.Single(restored.QuestObjectives).Values["42763dcb"]);
        await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 92 });
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TraderFind));
        await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
            { Id = 70045, SceneName = scene, EventName = "default_key" });
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "#q2"));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_sid_e1m4q2", TrunkIdList = ["dlg_e1m41q2_12"] });
        Assert.True(session.Player.Missions.IsQuestProcessing("mission_fac_e2m5#1"));
        Assert.Equal(1, session.Player.Inventory.GetTotalCount("item_port_sp_rec_sta_1"));

        const string hubScene = RemainingSideMissions.Hub;
        using var hub = new Session(sceneName: hubScene);
        hub.LoadMissionState(session.Player.Missions.ExportSave());
        LvInteractive yard = hub.Scene.Interactives.Single(actor => actor.EntityDataIdKey == "int_building_area" &&
            actor.Properties.Any(property => property.Key == "area_id" &&
                property.Value?.ValueArray.Any(value => value.ValueString == "side_buliding_factory") == true));
        hub.Player.Inventory.FactoryItems["item_port_sp_rec_sta_1"] = 1;
        await hub.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = hubScene });
        var placed = await hub.Dispatch(CmdId.CsFactoryOp, new CsFactoryOp
        {
            Name = "test01", OpType = (int)FactoryOpType.Place, Index = "quest-recycler",
            Place = new()
            {
                TemplateId = "sp_rec_sta_1", SceneName = hubScene, Position = new(21, -30), Direction = 2,
                InteractiveParam = new() { Position = new(yard.Position.X, yard.Position.Y, yard.Position.Z), Rotation = new() }
            }
        });
        var recycler = Read<ScFactoryModifyRecycler>(Assert.Single(placed,
            frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRecycler).Body);
        Assert.Equal("sp_rec_sta_1", Assert.Single(recycler.Machines).MachineId);
        Assert.True(hub.Player.Missions.IsQuestProcessing("mission_fac_e2m5#2"));
        await hub.Dispatch(CmdId.CsCompleteGuideGroup, new CsCompleteGuideGroup { GuideGroupId = "guide_group_open_sp_rec" });
        await hub.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = hub.Player.LeaderObjId, MotionInfo = new() { Position = new(yard.Position.X, yard.Position.Y, yard.Position.Z) } }] });
        Assert.Equal(3, hub.Player.Missions.GetScriptMissionState(mission));
    }

    [Fact]
    public async Task DutyBoundRequiresAllFourOriginalFinds()
    {
        const string scene = RemainingSideMissions.Hub;
        const string mission = RemainingSideMissions.Duty;
        using var session = new Session(sceneName: scene, position: new(219.55f, 100.8f, 248.95f));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        await Talk("dlg_side1m1q1", "dlg_side1m1q1_11");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#04b98f"));
        Assert.False(session.Player.IsEntityVisible(60019));
        Assert.Equal(LevelScriptState.Active, session.Player.LevelScripts.GetScriptState(scene, 30009));
        Assert.Equal(LevelScriptState.Enabled, session.Player.LevelScripts.GetScriptState(scene, 30001));
        await SetSwitch(30412);
        var inspectionTimers = session.Player.LevelScripts.Continuations.Snapshot.Where(timer => timer.ScriptId == 30009).ToList();
        Assert.NotEmpty(inspectionTimers);
        var inspection = session.Player.LevelScripts.DrainDueContinuations(scene, session.Scene,
            inspectionTimers.Max(timer => timer.DueUtcMs));
        Assert.Contains(inspection.Trace, step => step is { ScriptId: 30009, NodeId: 5, Status: "client-presentation" });
        Assert.Contains(inspection.Trace, step => step is { ScriptId: 30009, NodeId: 7, Status: "client-presentation" });
        Assert.False(session.Player.TryGetInteractiveBool(30277, "is_on", out bool moved) && moved);
        await MoveTo(30277);
        Assert.Equal(LevelScriptState.Active, session.Player.LevelScripts.GetScriptState(scene, 30001));
        await SetSwitch(30277);
        Assert.True(session.Player.TryGetInteractiveBool(1298, "is_enabled", out bool carControlEnabled));
        Assert.False(carControlEnabled);
        Assert.False(session.Player.IsEntityDead(30412));
        Assert.DoesNotContain(session.Player.LevelScripts.RecentExecutionTrace,
            entry => entry.Step.ScriptId is 30001 or 30009 && entry.Step.Status is "blocked" or "unsupported-continued");
        var removal = await session.Dispatch(CmdId.CsSceneDestroyEntity,
            new CsSceneDestroyEntity { SceneName = scene, IdList = [30412] });
        Assert.Contains(removal, frame => frame.Head.MsgId == (int)CmdId.ScSceneDestroyEntity &&
            Read<ScSceneDestroyEntity>(frame.Body).Id == 30412);
        Assert.Equal(3, session.Player.Missions.GetScriptQuestState(RemainingSideMissions.DutyMoveCarriage,
            session.Catalog));
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#04b98f"));
        Assert.False(Assert.Single((await Query(30058)).Value!.ValueBoolList));
        Assert.False(Assert.Single((await Query(30169)).Value!.ValueBoolList));
        Assert.Null((await Query(30169, "map01_lv006")).Value);
        foreach (ulong id in (ulong[])[30058, 30170, 30169]) await Find(id);
        Assert.True(Assert.Single((await Query(30058)).Value!.ValueBoolList));
        Assert.True(Assert.Single((await Query(30169)).Value!.ValueBoolList));
        await Talk("dlg_side1m1q2", "dlg_side1m1q2_7");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#04b98f"));
        await Find(30278);
        Assert.True(session.Player.IsEntityVisible(60019));
        session.ReloadRuinsState();
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.IsEntityVisible(60019));
        await Talk("dlg_side1m1q2", "dlg_side1m1q2_7");
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(mission));
        Assert.False(session.Player.IsEntityVisible(60019));

        async Task SetSwitch(ulong id)
        {
            var frames = await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty,
                new CsSceneUpdateInteractiveProperty
                {
                    SceneName = scene, Id = id,
                    Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
                });
            var reply = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty &&
                frame.Head.UpSeqId == 19);
            Assert.True(Read<ScSceneUpdateInteractiveProperty>(reply.Body).ClientOperate);
        }

        async Task<ScSceneQueryInteractiveProperty> Query(ulong id, string map = scene)
        {
            var frames = await session.Dispatch(CmdId.CsSceneQueryInteractiveProperty,
                new CsSceneQueryInteractiveProperty { SceneName = map, Id = id, Key = "is_collected" });
            var response = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScSceneQueryInteractiveProperty);
            Assert.Equal(19UL, response.Head.UpSeqId);
            var property = Read<ScSceneQueryInteractiveProperty>(response.Body);
            Assert.Equal(id, property.Id);
            Assert.Equal("is_collected", property.Key);
            return property;
        }

        async Task Find(ulong id)
        {
            await MoveTo(id);
            await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
                { Id = id, SceneName = scene, EventName = "default" });
        }

        Task MoveTo(ulong id)
        {
            var pos = session.Scene.InteractivesById[id].Position;
            return session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
                { MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(pos.X, pos.Y, pos.Z) } }] });
        }

        Task Talk(string dialog, string trunk) => session.Dispatch(CmdId.CsFinishDialog,
            new CsFinishDialog { DialogId = dialog, TrunkIdList = [trunk] });
    }

    [Fact]
    public async Task TrustCanStartFromTheOriginalBorrellConversationOnAnOldSave()
    {
        const string scene = RemainingSideMissions.Park;
        const string mission = RemainingSideMissions.Trust;
        using var session = new Session(sceneName: scene, position: new(461.08f, 87.1921158f, 327.17f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = "mission_mai_e2m2", MissionState = 3 }] });
        var load = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.IsEntityVisible(100160));
        Assert.Contains(load, frame => frame.Head.MsgId == (int)CmdId.ScQuestStateUpdate &&
            Read<ScQuestStateUpdate>(frame.Body) is { QuestId: RemainingSideMissions.TrustPrerequisite, QuestState: 2 });
        Assert.False(session.Player.Missions.HasMission(mission));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_e2m2q4", TrunkIdList = ["dlg_e2m2q4_001"] });
        Assert.False(session.Player.Missions.HasMission(mission));
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TrustPrerequisite));
        var finished = await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_e2m2q4", TrunkIdList = ["dlg_e2m2q4_007"] });
        Assert.True(session.Player.Missions.IsQuestProcessing(RemainingSideMissions.TrustFindKenny));
        Assert.Contains(finished, frame => frame.Head.MsgId == (int)CmdId.ScQuestObjectivesUpdate &&
            Read<ScQuestObjectivesUpdate>(frame.Body).QuestId == RemainingSideMissions.TrustFindKenny);
        Assert.Equal(3, session.Player.Missions.GetScriptQuestState(RemainingSideMissions.TrustPrerequisite, session.Catalog));
        Assert.Equal(scene, session.Player.CurrentScene);

        const string hubScene = RemainingSideMissions.Hub;
        using var hub = new Session(sceneName: hubScene, position: new(435.44f, 106.11f, 273.11f));
        hub.LoadMissionState(session.Player.Missions.ExportSave());
        await hub.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = hubScene });
        Assert.True(hub.Player.IsEntityVisible(80082));
        await hub.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side2m10q1", TrunkIdList = ["dlg_side2m10q1_004"] });
        var pos = hub.Scene.FindInteractiveByMissionArea("ma_msc_e2m10_001")!.Position;
        await hub.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
            { MoveInfo = [new() { ObjId = hub.Player.LeaderObjId, MotionInfo = new() { Position = new(pos.X, pos.Y, pos.Z) } }] });
        await hub.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side2m10q2", TrunkIdList = ["dlg_side2m10q2_010"] });
        Assert.True(hub.Player.Missions.IsQuestProcessing(mission + "_q#4"));
        await hub.Dispatch(CmdId.CsCompleteGuideGroup, new CsCompleteGuideGroup { GuideGroupId = "guide_group_bloc" });
        await hub.Dispatch(CmdId.CsCompleteGuideGroup, new CsCompleteGuideGroup { GuideGroupId = "guide_group_bloc_mission" });
        Assert.Equal(3, hub.Player.Missions.GetScriptMissionState(mission));
    }

    [Fact]
    public async Task SectorBoardOffersRealMissionsAndPaysTheDailyTerminalRewardOnce()
    {
        const string map = RemainingSideMissions.Hub;
        const string daily = "mission_blc_e1m100";
        using var session = new Session(sceneName: map, position: new(418.28f, 106.26f, 276.1f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = RemainingSideMissions.Trust, MissionState = 3 }] });
        var load = new CsSceneLoadFinish { SceneName = map };
        var loaded = await session.Dispatch(CmdId.CsSceneLoadFinish, load);
        var board = Read<ScSyncBlocMissionInfo>(Assert.Single(loaded, p => p.Head.MsgId == (int)CmdId.ScSyncBlocMissionInfo).Body);
        Assert.Equal(2, board.BlocMissions.Count);
        Assert.Equal(5, board.RollCount);
        Assert.Equal(0, board.CompletedNum);
        var first = board.BlocMissions.First();
        var rerolled = await session.Dispatch(CmdId.CsRollBlocMission, new CsRollBlocMission { BlocId = first.Key });
        var roll = Read<ScRollBlocMission>(Assert.Single(rerolled, p => p.Head.MsgId == (int)CmdId.ScRollBlocMission).Body);
        Assert.NotEqual(first.Value, roll.MissionId);
        Assert.Equal(4, roll.RollCount);
        var duplicate = await session.Dispatch(CmdId.CsRollBlocMission, new CsRollBlocMission { BlocId = first.Key });
        Assert.Equal(roll.MissionId, Read<ScRollBlocMission>(Assert.Single(duplicate).Body).MissionId);
        Assert.Equal(4, session.Player.Missions.BlocBoard!.Rolls);
        await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = first.Value });
        Assert.False(session.Player.Missions.HasMission(first.Value));
        await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = roll.MissionId });
        Assert.Equal(2, session.Player.Missions.GetScriptMissionState(roll.MissionId));
        Assert.True(session.Player.Missions.IsQuestProcessing(daily + "_q#1"));
        await session.Dispatch(CmdId.CsFailMission, new CsFailMission { MissionId = roll.MissionId });
        Assert.False(session.Player.Missions.HasMission(roll.MissionId));
        Assert.Equal(4, PlayerSaveManager.LoadMissions(session.Player.Uid).BlocBoard!.Rolls);

        const string encounter = "mission_blc_e1m3";
        var encounterSave = session.Player.Missions.ExportSave();
        encounterSave.BlocBoard!.Offers["tundra_bloc01_endfield"] = encounter;
        session.LoadMissionState(encounterSave);
        await session.Dispatch(CmdId.CsAcceptMission, new CsAcceptMission { MissionId = encounter });
        Assert.True(session.Player.IsEntityVisible(80038));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog { DialogId = "dlg_blc_e1m3q1" });
        var target = session.Scene.EnemiesById[30391].Position;
        await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(target.X, target.Y, target.Z) } }]
        });
        Assert.True(session.Player.IsEntityVisible(30391));
        foreach (ulong enemy in new ulong[] { 30391, 30404, 30405, 30406, 30407 })
            await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = enemy });
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(encounter));
        Assert.Contains(encounter, PlayerSaveManager.LoadMissions(session.Player.Uid).BlocBoard!.Paid);
        Assert.Equal(80, session.Player.Wallet.BlocExperience!["tundra_bloc01_endfield"]);
        Assert.Equal(1, session.Player.Missions.ActiveQuests[daily + "_q#1"].Objectives["1c5c56c9"].Values["1c5c56c9"]);

        var beforeClaim = session.Player.Missions.ExportSave();
        beforeClaim.BlocBoard!.Paid.UnionWith(["mission_blc_e1m3", "mission_blc_e1m4", "mission_blc_e1m5"]);
        beforeClaim.Quests.RemoveAll(q => q.QuestId == daily + "_q#1");
        beforeClaim.Quests.Add(new() { QuestId = daily + "_q#2", QuestState = 2 });
        session.LoadMissionState(beforeClaim);
        session.Player.Position = new(418.28f, 106.26f, 276.1f);
        long gold = session.Player.Wallet.Gold, diamond = session.Player.Wallet.Diamond;
        var claim = new CsFinishDialog { DialogId = "dlg_lv001_blocMission", TrunkIdList = ["dlg_lv001_blocMission_002"] };
        await session.Dispatch(CmdId.CsFinishDialog, claim);
        Assert.Equal(gold + 4000, session.Player.Wallet.Gold);
        Assert.Equal(diamond + 30, session.Player.Wallet.Diamond);
        Assert.Equal(2, session.Player.Inventory.GetTotalCount("item_ap_supply_nlt"));
        Assert.Contains(daily, PlayerSaveManager.LoadMissions(session.Player.Uid).BlocBoard!.Paid);
        await session.Dispatch(CmdId.CsFinishDialog, claim);
        Assert.Equal(gold + 4000, session.Player.Wallet.Gold);
    }

    [Fact]
    public void WarehouseOpeningDialogAdvancesOneAuthoredStagePerEvaluation()
    {
        const string mission = RemainingSideMissions.Warehouse;
        const string first = mission + "_q#00";
        const string second = mission + "_q#01";
        const string dialog = "dlg_side1m9q0";
        string[] trunks = ["dlg_side1m9q1a_004"];
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        var role = new RoleBaseInfo { SceneName = RemainingSideMissions.Hub };
        manager.LoadFromSave(new() { Missions = [new() { MissionId = "mission_mai_e1m9", MissionState = 3 }] }, catalog);
        manager.AcceptRemainingSideMission(mission, catalog, role);
        Assert.True(manager.IsQuestProcessing(first));

        var firstPass = manager.EvaluateDialogConditions(dialog, catalog, role, trunks);
        Assert.Contains(firstPass.StateUpdates, update => update.QuestId == first && update.QuestState == 3);
        Assert.DoesNotContain(firstPass.StateUpdates, update => update.QuestId == second && update.QuestState == 3);
        Assert.True(manager.IsQuestProcessing(second));

        var secondPass = manager.EvaluateDialogConditions(dialog, catalog, role, trunks);
        Assert.Contains(secondPass.StateUpdates, update => update.QuestId == second && update.QuestState == 3);
        Assert.True(manager.IsQuestProcessing(mission + "_q#02"));
        Assert.False(manager.ActiveQuests[mission + "_q#02"].Objectives["ec2ea452"].IsComplete);
        Assert.False(manager.EvaluateDialogConditions(dialog, catalog, role, trunks).HasAnyChange);
    }

    [Fact]
    public async Task WarehouseOpeningDialogAcknowledgesThenPublishesBothStagesOnce()
    {
        const string mission = RemainingSideMissions.Warehouse;
        const string first = mission + "_q#00";
        const string second = mission + "_q#01";
        const string gate = mission + "_q#02";
        using var session = new Session(sceneName: RemainingSideMissions.Hub, position: new(542.27f, 106.01f, 286.59f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = "mission_mai_e1m9", MissionState = 3 }] });
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = RemainingSideMissions.Hub });
        var dialog = new CsFinishDialog { DialogId = "dlg_side1m9q0", TrunkIdList = ["dlg_side1m9q1a_004"] };

        var accepted = await session.Dispatch(CmdId.CsFinishDialog, dialog);
        Assert.Equal((int)CmdId.ScFinishDialog, accepted[0].Head.MsgId);
        Assert.Equal(19UL, accepted[0].Head.UpSeqId);
        Assert.Equal(dialog.DialogId, Read<ScFinishDialog>(accepted[0].Body).DialogId);
        Assert.Equal(new[] { (first, 2), (first, 3), (second, 2), (second, 3), (gate, 2) },
            EntryStageUpdates(accepted).Select(update => (update.QuestId, update.QuestState)));
        var save = PlayerSaveManager.LoadMissions(session.Player.Uid);
        Assert.Contains(save.Missions,
            saved => saved.MissionId == mission && saved.MissionState == 2);
        Assert.Contains(save.Quests, saved => saved.QuestId == gate && saved.QuestState == 2 &&
            saved.Objectives is [{ ConditionId: "ec2ea452", IsComplete: false }]);

        var repeated = await session.Dispatch(CmdId.CsFinishDialog, dialog);
        Assert.Equal((int)CmdId.ScFinishDialog, repeated[0].Head.MsgId);
        Assert.Equal(19UL, repeated[0].Head.UpSeqId);
        Assert.Empty(EntryStageUpdates(repeated));
        Assert.DoesNotContain(repeated, frame => frame.Head.MsgId == (int)CmdId.ScMissionStateUpdate &&
            Read<ScMissionStateUpdate>(frame.Body).MissionId == mission);
        Assert.Equal(3, session.Player.Missions.GetScriptQuestState(second, session.Catalog));
        Assert.True(session.Player.Missions.IsQuestProcessing(gate));
        Assert.False(session.Player.Missions.ActiveQuests[gate].Objectives["ec2ea452"].IsComplete);

        static IEnumerable<ScQuestStateUpdate> EntryStageUpdates(IEnumerable<(CsHead Head, byte[] Body)> frames) =>
            frames.Where(frame => frame.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
                .Select(frame => Read<ScQuestStateUpdate>(frame.Body))
                .Where(update => update.QuestId is first or second or gate);
    }

    [Fact]
    public async Task WarehouseRebootUsesTheSwitchAndAllAuthoredEnemyGroups()
    {
        const string scene = RemainingSideMissions.Hub;
        const string mission = RemainingSideMissions.Warehouse;
        using var session = new Session(sceneName: scene, position: new(542.27f, 106.01f, 286.59f));
        session.LoadMissionState(new() { Missions = [new() { MissionId = "mission_mai_e1m9", MissionState = 3 }] });
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.True(session.Player.IsEntityVisible(30414));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side1m9q0", TrunkIdList = ["dlg_side1m9q1a_004"] });
        await Area("sid_e1m9_02");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#02"));
        var opened = await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = scene, Id = 70693,
            Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        var snapshot = Read<ScSyncAllMission>(Assert.Single(opened, f => f.Head.MsgId == (int)CmdId.ScSyncAllMission).Body);
        Assert.Equal(2, snapshot.CurQuests[RemainingSideMissions.WarehouseInspection].QuestState);
        Assert.Equal("d34278ba", Assert.Single(snapshot.CurQuests[RemainingSideMissions.WarehouseInspection].QuestObjectives).ConditionId);
        Assert.Equal(2, snapshot.CurQuests[mission + "_q#00.1"].QuestState);
        await Area("sid_e1m9_03");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#04"));
        var battleClose = Convert.FromHexString("0A0B6D617030315F6C7630303110A4A8041A140A0969735F6F70656E65641207080110011A0100");
        using var closePacket = new MemoryStream(battleClose);
        var closeGate = Serializer.Deserialize<CsSceneUpdateInteractiveProperty>(closePacket);
        await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, closeGate);
        Assert.True(session.Player.TryGetInteractiveBool(70692, "is_opened", out bool gateOpen));
        Assert.False(gateOpen);
        await Kill(30310, 30311, 30312, 30334, 30335);
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#05"));
        await Kill(30323, 30324, 30325, 30344, 30382);
        await Area("sid_e1m9_05.2");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#06"));
        await Kill(30368, 30379);
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#06"));
        Assert.True(session.Player.TryGetInteractiveBool(70692, "is_opened", out gateOpen) && !gateOpen);
        await Kill(30380);
        Assert.True(session.Player.TryGetInteractiveBool(70692, "is_opened", out gateOpen) && gateOpen);

        session.Player.Position = new(276, 116, 371);
        var distantLoad = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.Contains(DoorStateSync.SwitchArrivalCircuits(session.Scene), binding => binding.Door.LevelLogicId == 70692);
        Assert.True(session.Player.TryGetInteractiveBool(70693, "is_on", out bool switchOn) && switchOn);
        Assert.True(session.Player.Visibility.IsEligibleForStreaming(session.Scene.InteractivesById[70693]),
            session.Player.GetEntityVisibilityReason(session.Scene.InteractivesById[70693]));
        Assert.False(session.Player.IsEntityVisible(70692));
        var approach = await session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
        {
            MoveInfo = [new() { ObjId = session.Player.LeaderObjId,
                MotionInfo = new() { Position = new(549.6997f, 106.10541f, 289.36404f) } }]
        });
        var enters = distantLoad.Concat(approach).Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList).ToList();
        int gatePacket = enters.FindIndex(actors => actors.Any(actor => actor.CommonInfo?.Id == 70692));
        Assert.True(gatePacket >= 0);
        var actorsAtArrival = enters.Take(gatePacket + 1).SelectMany(actors => actors).ToList();
        Assert.Contains(actorsAtArrival, actor => actor.CommonInfo?.Id == 70693);
        Assert.Contains(actorsAtArrival, actor => actor.CommonInfo?.Id == 70737);

        // An older save can still have the arena's closed flag when the player returns.
        session.Player.UpdateInteractiveProperties(70692, closeGate.Properties);
        session.Player.Position = new(549.6997f, 106.10541f, 289.36404f);
        var returnFrames = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        Assert.Contains(returnFrames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList), actor =>
                actor.CommonInfo?.Id == 70692 && actor.Properties["is_opened"].ValueBoolList is [true]);
        Assert.True(session.Player.TryGetInteractiveBool(70692, "is_opened", out gateOpen) && gateOpen);
        var delayedClose = await session.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, closeGate);
        Assert.Contains(delayedClose, frame => frame.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty &&
            Read<ScSceneUpdateInteractiveProperty>(frame.Body) is { Id: 70692, ClientOperate: false } delta &&
            delta.Properties["is_opened"].ValueBoolList is [true]);
        await Area("sid_e1m9_07");
        Assert.True(session.Player.Missions.IsQuestProcessing(mission + "_q#07"));
        await session.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
            { DialogId = "dlg_side1m9q10", TrunkIdList = ["dlg_side1m9q10_006"] });
        Assert.Equal(3, session.Player.Missions.GetScriptMissionState(mission));

        Task Area(string id)
        {
            var pos = session.Scene.FindInteractiveByMissionArea(id)!.Position;
            return session.Dispatch(CmdId.CsMoveObjectMove, new CsMoveObjectMove
                { MoveInfo = [new() { ObjId = session.Player.LeaderObjId, MotionInfo = new() { Position = new(pos.X, pos.Y, pos.Z) } }] });
        }

        async Task Kill(params ulong[] ids)
        {
            foreach (ulong id in ids)
                await session.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = id });
        }
    }

    [Fact]
    public async Task SuspendedCrateTutorialTriggerStaysOffAfterResetAndReconnect()
    {
        const string scene = SuspendedCrateGuide.Map;
        const int script = SuspendedCrateGuide.Script;
        using var session = new Session(sceneName: scene, position: new(214.52f, 99.92f, 199.51f));
        var player = session.Player;
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        await Activate();
        Assert.Equal(LevelScriptState.Active, player.LevelScripts.GetScriptState(scene, script));
        await Trigger("unrelated");
        Assert.Equal(LevelScriptState.Active, player.LevelScripts.GetScriptState(scene, script));

        var frames = await Trigger("default");
        Assert.Equal((int)CmdId.ScSceneLevelScriptEventTrigger, frames[0].Head.MsgId);
        Assert.Equal(19UL, frames[0].Head.UpSeqId);
        var state = Read<ScSceneLevelScriptStateNotify>(Assert.Single(frames,
            frame => frame.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify).Body);
        Assert.Equal(script, state.ScriptId);
        Assert.Equal((int)LevelScriptState.Disabled, state.State);
        Assert.False(player.Missions.IsGuideGroupCompleted("guide_group_pushedbox1"));

        player.LevelScripts.LoadFromSave(PlayerSaveManager.LoadLevelScripts(player.Uid));
        await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = scene });
        await Activate();
        await session.Dispatch(CmdId.CsSceneResetLevelScript, new CsSceneResetLevelScript { SceneName = scene, ScriptId = script });
        await Trigger("default");
        Assert.Equal(LevelScriptState.Disabled, player.LevelScripts.GetScriptState(scene, script));

        Task Activate() => session.Dispatch(CmdId.CsSceneSetLevelScriptActive,
            new CsSceneSetLevelScriptActive { SceneName = scene, ScriptId = script, IsActive = true });
        Task<List<(CsHead Head, byte[] Body)>> Trigger(string name) => session.Dispatch(CmdId.CsSceneLevelScriptEventTrigger,
            new CsSceneLevelScriptEventTrigger { SceneName = scene, ScriptId = script, EventName = name });
    }

    private static void AssertEmptyObjectiveReply(List<(CsHead Head, byte[] Body)> frames, string quest)
    {
        var reply = Assert.Single(frames);
        Assert.Equal((int)CmdId.ScQuestObjectivesUpdate, reply.Head.MsgId);
        Assert.Equal(19UL, reply.Head.UpSeqId);
        var payload = Read<ScQuestObjectivesUpdate>(reply.Body);
        Assert.Equal(quest, payload.QuestId);
        Assert.Empty(payload.QuestObjectives);
    }

    private sealed class Session : IDisposable
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("alicia-side-script-");
        private readonly IDisposable _isolation;
        public SceneInterestManager Player { get; } = new() { Uid = "side-script-test", IsAuthenticated = true };
        public SceneData Scene { get; }
        public MissionConfigLoader Catalog => ((IServerTransport)_server).Tables.Missions;
        public string Root => _root.FullName;

        public ScSyncAllMission ClientMissionSnapshot() =>
            Player.Missions.BuildSyncMissionPacket(((IServerTransport)_server).Tables.Missions);

        public void LoadMissionState(MissionsSaveState save) =>
            Player.Missions.LoadFromSave(save, ((IServerTransport)_server).Tables.Missions);

        public void MarkBoxCollected(ulong id) => Player.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter>
        {
            ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        });

        public void ReloadRuinsState()
        {
            var tables = ((IServerTransport)_server).Tables;
            var world = Player.ExportWorldSave();
            Player.LoadSaves(Player.Uid, world, PlayerSaveManager.LoadInventory(Player.Uid),
                PlayerSaveManager.LoadMissions(Player.Uid), Player.LevelScripts.ExportSave(), tables,
                bitsets: PlayerSaveManager.LoadBitsets(Player.Uid));
        }

        public void LoadWorld(WorldSaveState world) =>
            Player.LoadSaves(Player.Uid, world, Player.ExportInventorySave(), Player.Missions.ExportSave(),
                Player.LevelScripts.ExportSave(), ((IServerTransport)_server).Tables);

        public Session(string? sideQuest = null, Vector? position = null, string sceneName = Map,
            bool fieldReportCompleted = false, bool readingUnlocked = false, bool scottUnlocked = false)
        {
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root.FullName);
            var transport = (IServerTransport)_server;
            transport.Tables.LoadFromAssets();
            transport.LevelData.LoadFromAssets();
            Scene = transport.LevelData.GetScene(sceneName)!;
            var save = sideQuest == null
                ? StoryNpcTrackingTests.At("mission_mai_e2m8", "mission_mai_e2m8_q#4")
                : StoryNpcTrackingTests.At(transport.Tables.Missions.GetQuestOwner(sideQuest)?.MissionId ?? Mission, sideQuest);
            if (fieldReportCompleted)
                save.Missions.Add(new() { MissionId = FieldCultivationMission.Mission, MissionState = 3 });
            if (readingUnlocked)
                save.Missions.Add(new() { MissionId = ReadingSideMission.StoryGate, MissionState = 3 });
            if (scottUnlocked)
                save.Missions.Add(new() { MissionId = ScottSideMission.StoryGate, MissionState = 3 });
            var spawn = position ?? new(660.2f, 53.44f, 404.7f);
            Player.LoadSaves(Player.Uid, new() { SceneName = sceneName, PosX = spawn.X, PosY = spawn.Y, PosZ = spawn.Z },
                new(), save, new(), transport.Tables);
            if (sceneName == Map)
                Player.LevelScripts.ForceSetState(Map, Owner, LevelScriptState.Enabled, Scene);
        }

        public Task<List<(CsHead Head, byte[] Body)>> Trigger(string scene = Map, int script = Owner) =>
            Dispatch(CmdId.CsSceneLevelScriptEventTrigger, new CsSceneLevelScriptEventTrigger
                { SceneName = scene, ScriptId = script, EventName = Event });

        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream();
            Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Private)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 19 }, Player.Uid, Player, CancellationToken.None])!;
            byte[] bytes = stream.ToArray();
            var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int headerLength = bytes[offset], bodyLength = bytes[offset + 1] | bytes[offset + 2] << 8;
                int header = offset + 3, payload = header + headerLength;
                frames.Add((Read<CsHead>(bytes[header..payload]), bytes[payload..(payload + bodyLength)]));
                offset = payload + bodyLength;
            }
            return frames;
        }

        public void Dispose()
        {
            _server.Dispose();
            _isolation.Dispose();
            _root.Delete(recursive: true);
        }
    }
}
