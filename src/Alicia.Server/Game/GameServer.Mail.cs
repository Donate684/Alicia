using System;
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
    private async Task HandleGetMailAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetMail>(ms);

        await SendPacketAsync(stream, CmdId.ScGetMail, head.UpSeqId, new ScGetMail
        {
            MailList = interest.Mail.GetByIds(req.MailIdList),
            HasExtraAttachmentItem = false
        }, ct);
    }

    private async Task HandleReadMailAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsReadMail>(ms);
        if (interest.Mail.MarkRead(req.MailId))
            PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScReadMail, head.UpSeqId, new ScReadMail { MailId = req.MailId }, ct);
    }

    private async Task HandleDeleteMailAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsDeleteMail>(ms);
        if (interest.Mail.DeleteMail(req.MailId))
            PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScDelMailNotify, head.UpSeqId, new ScDelMailNotify
        {
            MailIdList = [req.MailId]
        }, ct);
    }

    private async Task HandleDeleteAllMailAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsDeleteAllMail>(ms);
        var deleted = interest.Mail.DeleteByTypes(req.MailTypeList);
        if (deleted.Count > 0)
            PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScDelMailNotify, head.UpSeqId, new ScDelMailNotify
        {
            MailIdList = deleted
        }, ct);
    }

    private async Task HandleGetMailAttachmentAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetMailAttachment>(ms);
        var items = interest.Mail.ClaimAttachment(req.MailId);

        if (items == null)
        {
            await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
            {
                FailedMailIdList = [req.MailId]
            }, ct);
            return;
        }

        await GrantMailItemsAsync(stream, interest, items, ct);
        PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
        {
            SuccessMailIdList = [req.MailId]
        }, ct);
    }

    private async Task HandleGetAllMailAttachmentAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetAllMailAttachment>(ms);
        var (success, failed, items) = interest.Mail.ClaimAllAttachments(req.MailTypeList);

        if (items.Count > 0)
            await GrantMailItemsAsync(stream, interest, items, ct);
        if (success.Count > 0)
            PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
        {
            SuccessMailIdList = success,
            FailedMailIdList = failed
        }, ct);
    }

    private async Task GrantMailItemsAsync(NetworkStream stream, SceneInterestManager interest, List<SavedMailItem> items, CancellationToken ct)
    {
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();

        foreach (var item in items)
            interest.Inventory.GrantItem(item.Id, item.Count, _tables, modStackables, addedInsts);

        if (modStackables.Count > 0 || addedInsts.Count > 0)
        {
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true), ct);
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        }
    }
}
