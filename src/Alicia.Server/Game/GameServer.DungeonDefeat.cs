using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task ReconcileDungeonDefeatAsync(Stream stream, SceneInterestManager interest,
        bool notifyExisting, CancellationToken ct)
    {
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.SceneName != interest.CurrentScene || interest.PendingTeleportOnSceneLoad) return;
        bool changed = !run.Failed && !run.Completed && run.CharTeam.Count > 0 && run.CharTeam.All(id =>
            interest.CharStates.TryGetValue(id, out var character) && character.IsDead);
        if (changed)
        {
            run.Failed = true;
            interest.ConfigureDungeonVariant(_levelData.GetScene(interest.CurrentScene), _tables);
            PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }
        if (!run.Failed || !changed && !notifyExisting) return;
        // Original Lua FailDungeon enables LeaveDungeon on status309. Its timer
        // does not leave automatically. Zero avoids inventing a server timeout.
        await SendPacketAsync(stream, CmdId.ScSyncDungeonChallengeStatus,
            Interlocked.Increment(ref _serverNotifySeqId), new ScSyncDungeonChallengeStatus
            {
                DungeonId = run.DungeonId, IsPass = false, LeaveTs = 0
            }, ct);
        OnLog?.Invoke("INFO", "Dungeon", $"Rift '{run.DungeonId}' defeated; exit available, no pass or reward.");
    }

    private void ReviveFailedDungeonTeam(SceneInterestManager interest, DungeonRunState run)
    {
        if (!run.Failed) return;
        // Reuse the existing ordinary revival ratio; this is a bounded recovery
        // policy, not a recovered original Rift reward/respawn specification.
        foreach (ulong id in run.CharTeam)
        {
            if (!interest.CharStates.TryGetValue(id, out var state) || !state.IsDead) continue;
            interest.CharStates[id] = (interest.GetCharMaxHp(id, _tables) * 0.5, state.Sp, false);
            interest.SyncCharStateToProfile(id);
        }
    }
}
