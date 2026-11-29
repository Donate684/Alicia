using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Original int_eswitch_lock: PlayerHasItem(item_id,count) -> Unlock RPC.
    // Unlock only installs the item. Later UI interaction toggles is_on locally
    // and ElectricNodeSetIsOnline propagates power; do not force doors/power here.
    private async Task HandleItemLockUnlockAsync(Stream stream, CsHead head,
        SceneInterestManager interest, LvInteractive entity, CancellationToken ct)
    {
        ulong id = entity.LevelLogicId;
        if (interest.IsEntityDead(id) || !interest.IsEntityVisible(id))
        {
            await RejectAsync("Item lock is not a live streamed object");
            return;
        }
        if (interest.TryGetInteractiveBool(id, "is_locked", out bool locked) && !locked)
        {
            await ReplyAsync(); // Stale/double click never spends another battery.
            return;
        }

        var properties = interest.GetInteractiveProperties(id);
        string item = properties?.GetValueOrDefault("item_id")?.ValueStringList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "item_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString ??
            "item_quest_common_battery";
        long count = properties?.GetValueOrDefault("count")?.ValueIntList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "count")?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? 1;
        // Defaults above come from the original template, not from request.Properties.
        if (count <= 0 || count > uint.MaxValue || string.IsNullOrWhiteSpace(item) || !_tables.Items.ContainsKey(item))
        {
            await RejectAsync("Item lock has an invalid authored item/count");
            return;
        }
        var cost = new[] { (item, (uint)count) };
        if (!interest.Inventory.ValidateAcrossBagAndDepots(cost))
        {
            await RejectAsync($"Not enough {item}: need {count}, have {interest.Inventory.GetTotalCount(item)}");
            return;
        }

        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var bag = new List<ScdItemGrid>(); var deleted = new List<int>();
        interest.Inventory.ConsumeAcrossBagAndDepots(cost, stackables, bag, deleted);
        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_locked"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        interest.UpdateInteractiveProperties(id, delta);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: stackables, bagGrids: bag, delBagGrids: deleted), ct);
        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSceneUpdateInteractiveProperty { SceneName = interest.CurrentScene, Id = id,
                Properties = delta, ClientOperate = false }, ct);
        await ReplyAsync();
        OnLog?.Invoke("INFO", "ItemLock", $"Unlocked scene={interest.CurrentScene} id={id}, consumed {count} {item}; power unchanged.");
        await ProcessInteractivePropertyChangedAsync(stream, interest, interest.CurrentScene, id, delta, ct);

        async Task ReplyAsync() => await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger,
            head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
        async Task RejectAsync(string reason)
        {
            OnLog?.Invoke("WARN", "ItemLock", $"Rejected scene={interest.CurrentScene} id={id}: {reason}.");
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, reason, ct);
            await ReplyAsync();
        }
    }
}
