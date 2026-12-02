using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class OldMinesGateRepairTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PaidRepairSendsNativeCompletionWithoutOpeningTheGate(bool alreadyPaid)
    {
        using var context = new AnchorCoreStartupTests.Context();
        const string quest = "mission_mai_e2m6_q#a32515";
        const string board = "item_quest_e2m6_fixboard";
        const string map = "map01_lv006";
        context.Enter(quest);
        var player = context.Player;
        player.Position = new Vector(568.112f, 55.542f, 606.619f);
        player.RevealEntities(context.Scene, [10020]);
        player.UpdateInteractiveProperties(10020, new Dictionary<string, DynamicParameter>
        {
            ["lock_dialog_id"] = Bool(true),
            ["is_broken"] = Bool(!alreadyPaid)
        });
        foreach (ulong id in new ulong[] { 30454, 30455 })
            player.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter> { ["is_collected"] = Bool(true) });

        var submit = new CsSceneSubmitItem
        {
            SubmitId = "submit_006_1",
            SourceType = (int)SubmitSourceType.Interactive,
            Interactive = new() { ObjId = 10020 }
        };
        if (!alreadyPaid)
        {
            player.Inventory.MissionItems[board] = 1;
            var invalid = await context.Dispatch(CmdId.CsSceneSubmitItem, submit);
            Assert.Contains(invalid, f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem &&
                !Serializer.Deserialize<ScSceneSubmitItem>(new MemoryStream(f.Body)).Ret);
            Assert.Equal(1, player.Inventory.GetTotalCount(board));
        }
        submit.SubmitItemList = [new() { ItemId = board, Count = 1 }];
        var frames = alreadyPaid ? await context.Dispatch(CmdId.CsSceneInteractiveEventTrigger,
                new CsSceneInteractiveEventTrigger { SceneName = map, Id = 10020, EventName = "consume_battery" })
            : await context.Dispatch(CmdId.CsSceneSubmitItem, submit);
        Assert.Contains(frames, frame =>
        {
            if (frame.Head.MsgId != (int)CmdId.ScSceneUpdateInteractiveProperty) return false;
            var property = Serializer.Deserialize<ScSceneUpdateInteractiveProperty>(new MemoryStream(frame.Body));
            return property.Id == 10020 && !property.ClientOperate &&
                property.Properties.TryGetValue("submit_success", out var success) && success.ValueBoolList.Single();
        });
        Assert.True(PlayerSaveManager.LoadWorld(player.Uid, out _).InteractivePropertiesByScene[map][10020]
            ["submit_success"].ValueBoolList.Single());
        Assert.Equal(0, player.Inventory.GetTotalCount(board));
        Assert.True(player.Missions.IsQuestProcessing(quest));
        Assert.False(player.TryGetInteractiveBool(10012, "is_opened", out bool open) && open);
        var retry = await context.Dispatch(CmdId.CsSceneSubmitItem, submit);
        Assert.Contains(retry, f => f.Head.MsgId == (int)CmdId.ScSceneSubmitItem &&
            Serializer.Deserialize<ScSceneSubmitItem>(new MemoryStream(f.Body)).Ret);
        Assert.DoesNotContain(retry, f => f.Head.MsgId is (int)CmdId.ScItemBagSyncModify or (int)CmdId.ScSceneUpdateInteractiveProperty);
    }

    private static DynamicParameter Bool(bool value) =>
        new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    [Theory]
    [InlineData(2, true, true)]
    [InlineData(0, true, true)]
    [InlineData(0, false, false)]
    [InlineData(1, true, false)]
    public async Task GateRepairRequiresBatteryPaymentOrBothCollectedReceipts(
        int batteries, bool bothCollected, bool repairEnabled)
    {
        using var context = new AnchorCoreStartupTests.Context();
        const string quest = "mission_mai_e2m6_q#a32515";
        const string map = "map01_lv006";
        const string battery = "item_quest_e2m6_battery";
        const string board = "item_quest_e2m6_fixboard";
        context.Enter(quest);
        var player = context.Player;
        player.Position = new Vector(567.726f, 55.385f, 606.698f);
        player.RevealEntities(context.Scene, [10020]);
        player.Inventory.MissionItems[board] = 1;
        if (batteries > 0)
            player.Inventory.MissionItems[battery] = batteries;
        foreach (ulong id in bothCollected ? new ulong[] { 30454, 30455 } : [30454])
            player.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter>
            {
                ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
            });

        var trigger = new CsSceneInteractiveEventTrigger { SceneName = map, Id = 10020, EventName = "consume_battery" };
        var frames = batteries == 0
            ? await context.MoveWave(player.Position)
            : await context.Dispatch(CmdId.CsSceneInteractiveEventTrigger, trigger);

        Assert.Equal(repairEnabled, player.TryGetInteractiveBool(10020, "lock_dialog_id", out bool enabled) && enabled);
        Assert.Equal(repairEnabled, frames.Where(f => f.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty)
            .Select(f => Serializer.Deserialize<ScSceneUpdateInteractiveProperty>(new MemoryStream(f.Body)))
            .Any(packet => packet.Id == 10020 && packet.Properties.ContainsKey("lock_dialog_id")));
        Assert.Equal(repairEnabled ? 0 : batteries, player.Inventory.GetTotalCount(battery));
        Assert.Equal(1, player.Inventory.GetTotalCount(board));
        Assert.True(player.Missions.IsQuestProcessing(quest));
        if (repairEnabled)
        {
            Assert.True(PlayerSaveManager.LoadWorld(player.Uid, out _).InteractivePropertiesByScene[map][10020]
                ["lock_dialog_id"].ValueBoolList.Single());
            var retry = await context.Dispatch(CmdId.CsSceneInteractiveEventTrigger, trigger);
            Assert.DoesNotContain(retry, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        }
    }
}
