using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleGetMailAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetMail>(ms);

        await SendPacketAsync(stream, CmdId.ScGetMail, head.UpSeqId, new ScGetMail
        {
            MailList = interest.Mail.GetByIds(req.MailIdList),
            HasExtraAttachmentItem = false
        }, ct);
    }

    private async Task HandleReadMailAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsReadMail>(ms);
        if (interest.Mail.MarkRead(req.MailId))
            PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());

        await SendPacketAsync(stream, CmdId.ScReadMail, head.UpSeqId, new ScReadMail { MailId = req.MailId }, ct);
    }

    private async Task HandleDeleteMailAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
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

    private async Task HandleDeleteAllMailAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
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

    private async Task HandleGetMailAttachmentAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetMailAttachment>(ms);
        var stagedMail = StageMail(interest);
        var items = stagedMail.ClaimAttachment(req.MailId);

        if (items == null || !await CommitMailAttachmentsAsync(stream, interest, stagedMail, items, ct))
        {
            await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
            {
                FailedMailIdList = [req.MailId]
            }, ct);
            return;
        }

        await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
        {
            SuccessMailIdList = [req.MailId]
        }, ct);
    }

    private async Task HandleGetAllMailAttachmentAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsGetAllMailAttachment>(ms);
        var stagedMail = StageMail(interest);
        var (success, failed, items) = stagedMail.ClaimAllAttachments(req.MailTypeList);

        if (success.Count > 0 && !await CommitMailAttachmentsAsync(stream, interest, stagedMail, items, ct))
        {
            failed.AddRange(success);
            success.Clear();
        }

        await SendPacketAsync(stream, CmdId.ScGetMailAttachment, head.UpSeqId, new ScGetMailAttachment
        {
            SuccessMailIdList = success,
            FailedMailIdList = failed
        }, ct);
    }

    private static MailManager StageMail(SceneInterestManager interest)
    {
        var staged = new MailManager();
        staged.LoadFromSave(DiagnosticJson.Clone(interest.Mail.ExportSave()));
        return staged;
    }

    private async Task<bool> CommitMailAttachmentsAsync(Stream stream, SceneInterestManager interest,
        MailManager stagedMail, List<SavedMailItem> items, CancellationToken ct)
    {
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var wallet = DiagnosticJson.Clone(interest.Wallet);
        var stagedInventory = new InventoryManager();
        stagedInventory.LoadFromSave(interest.ExportInventorySave(), _tables);
        try
        {
            foreach (var item in items)
            {
                switch (item.Id.ToLowerInvariant())
                {
                    case RewardWallet.Gold: wallet.Gold = checked(wallet.Gold + item.Count); break;
                    case RewardWallet.Diamond: wallet.Diamond = checked(wallet.Diamond + item.Count); break;
                    case RewardWallet.FactionToken: wallet.FactionTokens = checked(wallet.FactionTokens + item.Count); break;
                    default: stagedInventory.GrantItem(item.Id, item.Count, _tables, modStackables, addedInsts); break;
                }
            }
        }
        catch (OverflowException)
        {
            return false;
        }

        bool inventoryChanged = modStackables.Count > 0 || addedInsts.Count > 0;
        bool walletChanged = wallet.Gold != interest.Wallet.Gold || wallet.Diamond != interest.Wallet.Diamond ||
            wallet.FactionTokens != interest.Wallet.FactionTokens;
        var mail = stagedMail.ExportSave();
        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new()
        {
            Mail = mail,
            Inventory = inventoryChanged ? stagedInventory.ExportSave() : null,
            Wallet = walletChanged ? wallet : null
        }))
            return false;

        interest.Mail.LoadFromSave(mail);
        if (inventoryChanged)
        {
            foreach (var item in items.Where(item => !RewardWallet.IsCurrency(item.Id)))
                interest.Inventory.GrantItem(item.Id, item.Count, _tables, [], []);
        }
        if (walletChanged)
        {
            interest.Wallet.Gold = wallet.Gold;
            interest.Wallet.Diamond = wallet.Diamond;
            interest.Wallet.FactionTokens = wallet.FactionTokens;
        }
        if (inventoryChanged)
        {
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true), ct);
        }
        if (walletChanged)
        {
            await SendPacketAsync(stream, CmdId.ScSyncWallet, Interlocked.Increment(ref _serverNotifySeqId),
                RewardWallet.BuildSync(interest.Wallet), ct);
        }
        return true;
    }
}
