using Alicia.Core.Network;
using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class WarehouseTutorialCircuitTests
{
    private const string Scene = "map01_lv001";
    private const string ConnectQuest = "mission_mai_e1m2_q#115";
    private const string SwitchQuest = "mission_mai_e1m2_q#120";
    private const string OutroQuest = "mission_mai_e1m2_q#140";
    private const ulong Gate = 70692;
    private const ulong Switch = 70693;
    private const int Owner = 70008;

    [Theory]
    [InlineData(ConnectQuest, false, LevelScriptState.Enabled, true)]
    [InlineData(SwitchQuest, false, LevelScriptState.Enabled, true)]
    [InlineData(SwitchQuest, true, LevelScriptState.Enabled, false)]
    [InlineData(SwitchQuest, false, LevelScriptState.Disabled, false)]
    [InlineData("mission_mai_e1m3_q#9", false, LevelScriptState.Enabled, false)]
    public async Task SceneLoadStartsTheWarehouseOwnerOnlyDuringTheDamagedHubTutorial(
        string quest, bool restored, LevelScriptState startingState, bool activates)
    {
        using var fixture = new Fixture();
        var player = fixture.Player;
        var missions = StoryCharacterRewardTests.AtQuest(quest);
        if (restored)
            missions.Quests.Add(new() { QuestId = "mission_mai_e1m8_q#9058d4", QuestState = 3 });
        player.Missions.LoadFromSave(missions, fixture.Context.Tables.Missions);
        player.LevelScripts.ForceSetState(Scene, Owner, startingState, fixture.SceneData);

        var frames = await fixture.LoadScene();
        int selfSceneIndex = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        Assert.True(selfSceneIndex >= 0);
        var activationFrames = frames.Select((frame, index) => (frame, index))
            .Where(x => x.frame.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify &&
                Read<ScSceneLevelScriptStateNotify>(x.frame.Body) is { ScriptId: Owner, State: (int)LevelScriptState.Active });
        if (activates)
        {
            Assert.True(Assert.Single(activationFrames).index > selfSceneIndex);
            Assert.True(player.Missions.IsQuestProcessing(quest));
            Assert.False(player.TryGetInteractiveBool(Switch, "is_on", out bool pressed) && pressed);
            Assert.True(player.TryGetInteractiveBool(Gate, "is_opened", out bool opened));
            Assert.False(opened);

            var reconnect = await fixture.LoadScene();
            var self = Read<ScSelfSceneInfo>(Assert.Single(reconnect, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
            Assert.Contains(self.LevelScripts, s => s.ScriptId == Owner && s.State == (int)LevelScriptState.Active);
        }
        else
        {
            Assert.Empty(activationFrames);
            Assert.Equal(startingState, player.LevelScripts.GetScriptState(Scene, Owner));
        }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    [Fact]
    public async Task ConnectingRealReceiverEnablesTheSwitch_ButGateRequiresTheSeparateClick()
    {
        using var fixture = new Fixture();
        var player = fixture.Player;
        var loaded = player.InitializeScene(fixture.SceneData, Scene, 21, new(538.58f, 106.025f, 278.73f), new());
        var view = new ScObjectEnterView { SceneName = Scene, Detail = new() { InteractiveList = loaded.Interactives } };
        DoorStateSync.ProjectSpawn(fixture.Context, fixture.SceneData, view);
        Assert.False(Assert.Single(loaded.Interactives, actor => actor.CommonInfo?.Id == Gate)
            .Properties["is_opened"].ValueBoolList.Single());

        await fixture.SendSwitchProperties(new() { ["is_enabled"] = Bool(true), ["is_on"] = Bool(true) });
        Assert.True(player.Missions.IsQuestProcessing(ConnectQuest));
        Assert.False(player.TryGetInteractiveBool(Switch, "is_enabled", out bool enabled) && enabled);
        Assert.False(player.TryGetInteractiveBool(Switch, "is_on", out bool pressed) && pressed);

        await fixture.LinkReceiver();
        Assert.True(player.Missions.IsQuestProcessing(SwitchQuest));
        Assert.False(player.Missions.IsQuestProcessing(OutroQuest));
        Assert.True(player.TryGetInteractiveBool(Switch, "is_enabled", out enabled) && enabled);
        Assert.True(player.TryGetInteractiveBool(Gate, "is_opened", out bool opened));
        Assert.False(opened);
        Assert.False(SavedBool(player.Uid, Gate, "is_opened"));
        Assert.True(SavedBool(player.Uid, Switch, "is_enabled"));

        await fixture.SendSwitchProperties(new() { ["is_on"] = Bool(true) });
        Assert.True(player.Missions.IsQuestProcessing(OutroQuest));
        Assert.True(player.TryGetInteractiveBool(Gate, "is_opened", out opened) && opened);
        Assert.True(SavedBool(player.Uid, Gate, "is_opened"));
        Assert.Contains(PlayerSaveManager.LoadMissions(player.Uid).Quests, q => q.QuestId == OutroQuest && q.QuestState == 2);
    }

    [Fact]
    public async Task ReconnectUsesAlreadySavedCircuit_AndDisconnectingItDisablesTheUnpressedSwitch()
    {
        using var fixture = new Fixture();
        var player = fixture.Player;
        player.Inventory.FactoryConnections.Add(new() { Index = 12, SceneName = Scene,
            Ports = [new() { Type = 1, Id = fixture.SourceEndpoint }, new() { Type = 1, Id = fixture.ReceiverEndpoint }] });

        await fixture.Server.FactorySync.SyncReceiverCircuitsAsync(fixture.Context);
        Assert.True(player.Missions.IsQuestProcessing(SwitchQuest));
        Assert.True(SavedBool(player.Uid, Switch, "is_enabled"));

        player.Inventory.FactoryConnections.Clear();
        await fixture.Server.FactorySync.SyncReceiverCircuitsAsync(fixture.Context);
        Assert.False(SavedBool(player.Uid, Switch, "is_enabled"));
        await fixture.SendSwitchProperties(new() { ["is_on"] = Bool(true) });
        Assert.True(player.Missions.IsQuestProcessing(SwitchQuest));

        player.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest("mission_mai_e1m3_q#9"), fixture.Context.Tables.Missions);
        Assert.Null(WarehouseTutorialCircuit.GateOpen(fixture.Context, fixture.SceneData));
        Assert.Null(WarehouseTutorialCircuit.SwitchPower(fixture.Context, fixture.SceneData));
    }

    [Fact]
    public async Task LogisticsReceiverNeedsPowerAndASeparatePressBeforeTheAuthoredBarrierDelay()
    {
        const ulong switchId = 70743;
        const ulong barrierId = 70463;
        using var fixture = new Fixture();
        var player = fixture.Player;
        var receiver = Assert.Single(player.Inventory.FactoryNodes, n => n.InstKey == "map01_lv001_power_port_2");
        Assert.Equal(70739UL, receiver.LogicTargetId);
        var spawn = player.InitializeScene(fixture.SceneData, Scene, 21, new(214.45f, 100.02f, 241.27f), new());
        Assert.Contains(spawn.Interactives, actor => actor.CommonInfo?.Id == receiver.InteractiveObjectId);
        player.LevelScripts.ForceSetState(Scene, 5, LevelScriptState.Active, fixture.SceneData);

        await fixture.SendSwitchProperties(new() { ["is_enabled"] = Bool(true), ["is_on"] = Bool(true) }, switchId);
        Assert.False(player.TryGetInteractiveBool(switchId, "is_enabled", out bool enabled) && enabled);
        Assert.False(player.TryGetInteractiveBool(switchId, "is_on", out bool pressed) && pressed);
        Assert.True(player.IsEntityVisible(barrierId));

        await fixture.LinkReceiver(receiver.NodeId * 100 + 1);
        Assert.Single(PlayerSaveManager.LoadInventory(player.Uid).FactoryConnections);
        Assert.True(SavedBool(player.Uid, switchId, "is_enabled"));
        Assert.True(player.IsEntityVisible(barrierId));
        Assert.Empty(player.LevelScripts.Continuations.Snapshot);

        long beforePress = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await fixture.SendSwitchProperties(new() { ["is_on"] = Bool(true) }, switchId);
        Assert.True(SavedBool(player.Uid, switchId, "is_on"));
        Assert.False(SavedBool(player.Uid, barrierId, "is_enabled"));
        Assert.True(player.IsEntityVisible(barrierId));
        var scheduled = Assert.Single(player.LevelScripts.Continuations.Snapshot);
        Assert.InRange(scheduled.DueUtcMs, beforePress + 5000, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + 5000);
        Assert.Empty(player.LevelScripts.DrainDueContinuations(Scene, fixture.SceneData, scheduled.DueUtcMs - 1).HideEntityIds);
        Assert.Contains(barrierId,
            player.LevelScripts.DrainDueContinuations(Scene, fixture.SceneData, scheduled.DueUtcMs).HideEntityIds);
    }

    private static bool SavedBool(string uid, ulong id, string key) =>
        PlayerSaveManager.LoadWorld(uid, out _).InteractivePropertiesByScene[Scene][id][key].ValueBoolList.Single();

    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    private sealed class Fixture : IDisposable
    {
        public GameServer Server { get; } = new();
        public SceneInterestManager Player { get; } = new() { Uid = "warehouse-circuit" };
        public SceneData SceneData { get; }
        public SessionContext Context { get; }
        public uint SourceEndpoint { get; }
        public uint ReceiverEndpoint { get; }

        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("alicia-warehouse-");
        private readonly IDisposable _isolated;
        private readonly MemoryStream _output = new();

        public Fixture()
        {
            _isolated = PlayerSaveManager.UseIsolatedRoot(_directory.FullName);
            var transport = (IServerTransport)Server;
            transport.Tables.LoadFromAssets();
            transport.LevelData.LoadFromAssets();
            SceneData = transport.LevelData.GetScene(Scene)!;
            Player.TransitionToScene(Scene, 21, new(538.58f, 106.025f, 278.73f), new());
            Player.PendingTeleportOnSceneLoad = false;
            Player.Missions.LoadFromSave(StoryCharacterRewardTests.AtQuest(ConnectQuest), transport.Tables.Missions);
            Player.BindMissionCatalog(transport.Tables.Missions);
            FactoryBootstrap.Ensure(Player.Inventory, transport.Tables, transport.LevelData, Scene);
            SourceEndpoint = Player.Inventory.FactoryNodes.Single(n => n.TemplateId == "power_terminal_1").NodeId * 100 + 1;
            ReceiverEndpoint = Player.Inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv001_power_port_1").NodeId * 100 + 1;
            Context = Server.CreateContext(_output, Player, CancellationToken.None);
        }

        public Task LinkReceiver(uint? receiverEndpoint = null) => Server.FactoryCommands.HandleFactoryOpAsync(Context, Encode(new CsFactoryOp
        {
            Index = "CHANNEL_CONNECTION", OpType = (int)FactoryOpType.AddConnection,
            AddConnection = new() { Type = 0, SceneName = Scene, Ports =
                [new() { Type = 1, Id = SourceEndpoint }, new() { Type = 1, Id = receiverEndpoint ?? ReceiverEndpoint }] }
        }), new() { UpSeqId = 4 });

        public Task SendSwitchProperties(Dictionary<string, DynamicParameter> properties, ulong switchId = Switch) =>
            Server.WorldInteraction.HandleUpdateInteractivePropertyAsync(Context, Encode(new CsSceneUpdateInteractiveProperty
            {
                SceneName = Scene, Id = switchId, Properties = properties
            }), new() { UpSeqId = 5 });

        public async Task<List<(CsHead Head, byte[] Body)>> LoadScene()
        {
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(Server, [stream, (int)CmdId.CsSceneLoadFinish, Encode(new CsSceneLoadFinish { SceneName = Scene }),
                    new CsHead { UpSeqId = 6 }, "warehouse-circuit-test", Player, CancellationToken.None])!;
            var frames = new List<(CsHead, byte[])>();
            byte[] wire = stream.ToArray();
            for (int offset = 0; offset < wire.Length;)
            {
                Assert.True(FrameCodec.TryDecode(wire.AsSpan(offset), out var head, out var body, out int consumed));
                frames.Add((head!, body));
                offset += consumed;
            }
            return frames;
        }

        private static byte[] Encode<T>(T value)
        {
            using var stream = new MemoryStream();
            Serializer.Serialize(stream, value);
            return stream.ToArray();
        }

        public void Dispose()
        {
            Server.Dispose();
            _output.Dispose();
            _isolated.Dispose();
            _directory.Delete(recursive: true);
        }
    }
}
