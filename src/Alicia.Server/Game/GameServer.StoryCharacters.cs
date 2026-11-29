using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SyncStoryCharacterRewardsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var previousWeapons = interest.Inventory.Weapons.Keys.ToHashSet();
        var grants = StoryCharacterRewards.Reconcile(interest, _tables);
        if (grants.Count == 0) return;
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        // A CharInfo's weapon instance must already exist on the receiving client.
        var weapons = interest.Inventory.BuildAddedWeaponSync(previousWeapons);
        if (weapons.Depot.Count > 0)
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId), weapons, ct);
        foreach (var grant in grants)
        {
            await SendPacketAsync(stream, CmdId.ScCharBagAddChar, Interlocked.Increment(ref _serverNotifySeqId),
                new ScCharBagAddChar { Character = CreateCharInfo(grant.ObjectId, grant.TemplateId, interest,
                    Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()) }, ct);
            await SendPacketAsync(stream, CmdId.ScSyncAttr, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSyncAttr { ObjId = grant.ObjectId, AttrList = BuildAttributesForChar(interest, grant.ObjectId) }, ct);
            var state = interest.CharStates[grant.ObjectId];
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, Interlocked.Increment(ref _serverNotifySeqId),
                new ScCharSyncStatus { ObjId = grant.ObjectId, IsDead = state.IsDead,
                    BattleInfo = new() { Hp = state.Hp, UltimateSp = state.Sp } }, ct);
        }
        OnLog?.Invoke("INFO", "Story", $"Granted story character(s) [{string.Join(',', grants.Select(g => g.TemplateId))}] to UID '{interest.Uid}'.");
    }
}
