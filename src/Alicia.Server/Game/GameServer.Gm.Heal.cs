using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task<string> GmHealAllOperatorsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        if (interest.PendingTeleportOnSceneLoad) return "Wait for the scene to finish loading before heal/revive.";
        // Native dungeon25 clears encounter actors. Do not silently reset a Rift
        // fight through a convenience GM command without encounter-safe refresh.
        if (interest.Dungeons.ActiveRun?.SceneName == interest.CurrentScene)
            return "Heal/revive currently requires leaving the Rift; native squad refresh would reset its encounter actors.";
        if (interest.OwnedChars.Count == 0) return "No owned operators to heal.";
        var before = interest.CharStates.ToDictionary(p => p.Key, p => p.Value);
        var profiles = interest.CharProfiles.ToDictionary(p => p.Key, p => (p.Value.Hp, p.Value.UltimateSp, p.Value.IsDead));
        var revived = new List<ulong>();
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            if (interest.CharStates.TryGetValue(id, out var state) && state.IsDead) revived.Add(id);
            interest.CharStates[id] = (interest.GetCharMaxHp(id, _tables), 1.0f, false);
            interest.SyncCharStateToProfile(id);
        }
        if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            interest.CharStates.Clear();
            foreach (var (id, state) in before) interest.CharStates[id] = state;
            foreach (var (id, state) in profiles)
            {
                var profile = interest.CharProfiles[id];
                profile.Hp = state.Hp; profile.UltimateSp = state.UltimateSp; profile.IsDead = state.IsDead;
            }
            return "Could not save healed operators; no changes applied.";
        }
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, Interlocked.Increment(ref _serverNotifySeqId),
                new ScCharSyncStatus { ObjId = id, IsDead = false,
                    BattleInfo = new() { Hp = interest.CharStates[id].Hp, UltimateSp = 1.0f } }, ct);
        await RefreshRevivedOperatorsAsync(stream, interest, revived, reason: 2, ct);
        return $"Healed all {interest.OwnedChars.Count} owned operators to full HP and SP; revived {revived.Count}.";
    }

    private async Task RefreshRevivedOperatorsAsync(Stream stream, SceneInterestManager interest, List<ulong> revived, int reason, CancellationToken ct)
    {
        // TAlpha SELF_INFO_REASON_TYPE selects separate native branches for
        // SlrReviveRest (2) and SlrReviveByItem (4) after the status records.
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSelfSceneInfo { SceneName = interest.CurrentScene, SceneId = interest.CurrentSceneId,
                Detail = new() { CharList = SquadAndEquipmentHandler.CreateSceneCharacters(interest) }, ReviveChars = revived,
                LastCampId = interest.LastCampId, RevivalMode = interest.RevivalMode, SelfInfoReason = reason,
                LevelScripts = interest.LevelScripts.PackedLevelScripts(interest.CurrentScene, _levelData.GetScene(interest.CurrentScene)),
                UnlockArea = _worldMechanics.CurrentUnlockedAreas(interest), Empty = new() }, ct);
    }
}
