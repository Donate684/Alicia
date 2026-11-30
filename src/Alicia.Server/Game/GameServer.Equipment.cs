using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleWeaponPutonAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsWeaponPuton>(ms);
        var rsp = interest.Inventory.EquipWeapon(req.CharId, req.WeaponId)
            ?? new ScWeaponPuton { CharId = req.CharId, WeaponId = 0 };

        if (rsp.WeaponId != 0)
        {
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            OnLog?.Invoke("INFO", "Weapon", $"Equipped weapon inst={req.WeaponId} on char={req.CharId}.");
        }

        await SendPacketAsync(stream, CmdId.ScWeaponPuton, head.UpSeqId, rsp, ct);
    }

    private async Task HandleWeaponAddExpAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsWeaponAddExp>(ms);
        var (rsp, consumed, removedFodder) = interest.Inventory.AddWeaponExp(req.WeaponId, req.CostItemId2Count, req.CostWeaponIds, _tables);

        if (rsp != null && (consumed.Count > 0 || removedFodder.Count > 0))
        {
            var delMap = removedFodder.Count > 0
                ? new Dictionary<ItemDepotType, List<ulong>> { [ItemDepotType.Weapon] = removedFodder }
                : null;
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: consumed, deletedInsts: delMap), ct);
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        }

        await SendPacketAsync(stream, CmdId.ScWeaponAddExp, head.UpSeqId,
            rsp ?? new ScWeaponAddExp { WeaponId = req.WeaponId, WeaponLv = 1 }, ct);
    }

    private async Task HandleWeaponBreakthroughAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsWeaponBreakthrough>(ms);
        var (success, newLv, goldCost, consumed, error) = interest.Inventory.BreakthroughWeapon(req.WeaponId, interest.Wallet, _tables);

        if (!success)
        {
            if (error == "insufficient gold")
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "insufficient gold", ct);
            await SendPacketAsync(stream, CmdId.ScWeaponBreakthrough, head.UpSeqId,
                new ScWeaponBreakthrough { WeaponId = req.WeaponId, BreakthroughLv = 0 }, ct);
            return;
        }

        if (goldCost > 0)
        {
            await SendPacketAsync(stream, CmdId.ScSyncWallet, Interlocked.Increment(ref _serverNotifySeqId), new ScSyncWallet
            {
                MoneyList = [new MoneyInfo { Id = "item_gold", Amount = interest.Wallet.Gold }]
            }, ct);
            PlayerSaveManager.SaveWallet(interest.Uid, interest.Wallet);
        }

        if (consumed.Count > 0)
        {
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: consumed), ct);
        }

        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        await SendPacketAsync(stream, CmdId.ScWeaponBreakthrough, head.UpSeqId,
            new ScWeaponBreakthrough { WeaponId = req.WeaponId, BreakthroughLv = newLv }, ct);
    }

    private async Task HandleWeaponAttachGemAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsWeaponAttachGem>(ms);
        var rsp = interest.Inventory.AttachGem(req.WeaponId, req.GemId);
        if (rsp != null) PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScWeaponAttachGem, head.UpSeqId,
            rsp ?? new ScWeaponAttachGem { WeaponId = req.WeaponId }, ct);
    }

    private async Task HandleWeaponDetachGemAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsWeaponDetachGem>(ms);
        var rsp = interest.Inventory.DetachGem(req.WeaponId);
        if (rsp != null) PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScWeaponDetachGem, head.UpSeqId,
            rsp ?? new ScWeaponDetachGem { WeaponId = req.WeaponId }, ct);
    }

    private async Task HandleEquipPutonAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsEquipPuton>(ms);
        var profile = interest.GetCharProfileByObjId(req.CharId);
        bool valid = profile != null && interest.Inventory.Equips.TryGetValue(req.EquipId, out var equip) &&
            _tables.Equips.TryGetValue(equip.TemplateId, out var definition) &&
            _tables.EquipTiers.TryGetValue(definition.TierId, out var tier) && profile.Level >= tier.MinWearLv;
        var rsp = valid ? interest.Inventory.EquipGear(req.CharId, req.SlotId, req.EquipId, _tables) : null;
        if (rsp == null)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "invalid gear, character, slot or required level", ct);
            rsp = new ScEquipPuton { CharId = req.CharId, SlotId = req.SlotId, EquipId = 0 };
        }

        if (rsp.EquipId != 0)
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScEquipPuton, head.UpSeqId, rsp, ct);
    }

    private async Task HandleEquipPutoffAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsEquipPutoff>(ms);
        var rsp = interest.Inventory.UnequipGear(req.CharId, req.SlotId, _tables);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScEquipPutoff, head.UpSeqId, rsp, ct);
    }

    private async Task HandleRemoveItemNewTagsAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsRemoveItemNewTags>(ms);
        interest.Inventory.ClearNewTags(req);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScRemoveItemNewTags, head.UpSeqId, new ScRemoveItemNewTags(), ct);
    }
}
