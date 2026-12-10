using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed class BitsetManager
{
    private readonly Dictionary<int, HashSet<uint>> _bits = [];

    public void LoadFromSave(BitsetSaveState save)
    {
        _bits.Clear();
        foreach (var (type, list) in save.Bits)
            _bits[type] = [.. list];
    }

    public BitsetSaveState ExportSave() => new()
    {
        Bits = _bits.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.OrderBy(x => x).ToList())
    };

    public void Set(int type, IEnumerable<uint> values)
    {
        if (!_bits.TryGetValue(type, out var set))
        {
            set = [];
            _bits[type] = set;
        }
        foreach (uint v in values) set.Add(v);
    }

    public void Unset(int type, IEnumerable<uint> values)
    {
        if (!_bits.TryGetValue(type, out var set)) return;
        foreach (uint v in values) set.Remove(v);
    }

    public void RemoveAll(int type) => _bits.Remove(type);

    public bool Contains(int type, uint value) =>
        _bits.TryGetValue(type, out var set) && set.Contains(value);

    public ScSyncAllBitset BuildSyncPacket()
    {
        var msg = new ScSyncAllBitset();
        for (int t = 1; t <= 19; t++)
        {
            msg.Bitset.Add(new BitsetData
            {
                Type = t,
                Value = BuildBitsetWords(_bits.GetValueOrDefault(t))
            });
        }
        return msg;
    }

    private static List<ulong> BuildBitsetWords(HashSet<uint>? set)
    {
        if (set == null || set.Count == 0)
            return [0UL];

        uint maxBit = set.Max();
        var words = new ulong[(maxBit / 64) + 1];
        foreach (uint bit in set)
            words[bit / 64] |= 1UL << (int)(bit % 64);
        return [.. words];
    }
}

public sealed class MailManager
{
    private readonly List<SavedMail> _mails = [];
    private ulong _nextMailId = 1;
    private bool _exchangeWelcomeSent;

    public void LoadFromSave(MailSaveState save)
    {
        _mails.Clear();
        _nextMailId = Math.Max(1, save.NextMailId);
        _exchangeWelcomeSent = save.ExchangeWelcomeSent;
        foreach (var m in save.Mails)
        {
            _mails.Add(m);
            if (m.MailId >= _nextMailId) _nextMailId = m.MailId + 1;
        }
    }

    public MailSaveState ExportSave() => new()
    {
        NextMailId = _nextMailId,
        Mails = [.. _mails],
        ExchangeWelcomeSent = _exchangeWelcomeSent
    };

    internal (MailSaveState Save, ulong Id)? PrepareExchangeWelcome()
    {
        if (_exchangeWelcomeSent) return null;
        var save = ExportSave();
        ulong id = save.NextMailId++;
        save.ExchangeWelcomeSent = true;
        save.Mails.Add(new SavedMail
        {
            MailId = id,
            Title = "300 ороберила для пункта обмена",
            Content = "Заберите 300 ороберила из вложения. Чтобы потратить их, нажмите ESC и откройте «Временный пункт обмена техтеста». Там можно купить оружие и операторов.",
            SendTime = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds(),
            Items = [new() { Id = RewardWallet.Diamond, Count = 300 }]
        });
        return (save, id);
    }

    internal const string ExchangeWelcomeScene = "map01_lv001";
    internal static bool IsExchangeWelcomeCamp(ulong id) => id is 61 or 246;

    internal static void RecoverExchangeWelcome(SceneInterestManager player)
    {
        if (!(IsActive(61) || IsActive(246)) || player.Mail.PrepareExchangeWelcome() is not { } mail)
            return;
        if (PlayerSaveManager.TrySaveMail(player.Uid, mail.Save))
            player.Mail.LoadFromSave(mail.Save);

        bool IsActive(ulong id) =>
            player.TryGetInteractiveBool(ExchangeWelcomeScene, id, "is_enabled", out bool enabled) && enabled;
    }

    public ulong AddMail(SavedMail mail)
    {
        mail.MailId = _nextMailId++;
        _mails.Add(mail);
        return mail.MailId;
    }

    public ScSyncAllMail BuildSyncPacket()
    {
        long nowSec = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        return new ScSyncAllMail
        {
            MailIdList = [.. _mails.Select(m => m.MailId)],
            NewMailTag = _mails.Any(m => !m.IsRead && (m.ExpireTime < 0 || m.ExpireTime > nowSec))
        };
    }

    public List<CsMailDef> GetByIds(IEnumerable<ulong> ids)
    {
        var set = ids.ToHashSet();
        return [.. _mails.Where(m => set.Contains(m.MailId)).Select(ToDef)];
    }

    public bool MarkRead(ulong mailId)
    {
        var m = _mails.FirstOrDefault(x => x.MailId == mailId);
        if (m == null) return false;
        m.IsRead = true;
        return true;
    }

    public bool DeleteMail(ulong mailId) => _mails.RemoveAll(m => m.MailId == mailId) > 0;

    public List<ulong> DeleteByTypes(IReadOnlyCollection<int> types)
    {
        var deleted = _mails
            .Where(m => types.Count == 0 || types.Contains(m.MailType))
            .Select(m => m.MailId)
            .ToList();
        var delSet = deleted.ToHashSet();
        _mails.RemoveAll(m => delSet.Contains(m.MailId));
        return deleted;
    }

    public List<SavedMailItem>? ClaimAttachment(ulong mailId)
    {
        var m = _mails.FirstOrDefault(x => x.MailId == mailId);
        if (m == null || m.IsAttachmentGot) return null;
        m.IsAttachmentGot = true;
        return [.. m.Items];
    }

    public (List<ulong> SuccessIds, List<ulong> FailedIds, List<SavedMailItem> Items) ClaimAllAttachments(IReadOnlyCollection<int> types)
    {
        var success = new List<ulong>();
        var failed = new List<ulong>();
        var items = new List<SavedMailItem>();

        foreach (var m in _mails)
        {
            if (types.Count > 0 && !types.Contains(m.MailType)) continue;
            if (m.Items.Count == 0) continue;
            if (m.IsAttachmentGot)
            {
                failed.Add(m.MailId);
            }
            else
            {
                m.IsAttachmentGot = true;
                success.Add(m.MailId);
                items.AddRange(m.Items);
            }
        }
        return (success, failed, items);
    }

    private static CsMailDef ToDef(SavedMail m) => new()
    {
        MailType = m.MailType,
        MailId = m.MailId,
        ExpireTime = m.ExpireTime < 0 ? 0 : m.ExpireTime,
        IsRead = m.IsRead,
        IsAttachmentGot = m.IsAttachmentGot,
        SendTime = m.SendTime,
        MailContent = new MailContent
        {
            TemplateId = m.TemplateId,
            Title = m.Title,
            Content = m.Content,
            // With no template, Alpha resolves SenderName as a key in mailSenderTable.
            SenderName = string.IsNullOrEmpty(m.TemplateId) && m.SenderName is "Endfield" or "" ? "system" : m.SenderName,
            SenderIcon = m.SenderIcon
        },
        ItemList = [.. m.Items.Select(i => new RewardItem { Id = i.Id, Count = i.Count })]
    };
}
