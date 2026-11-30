using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SyncRetiredStealthPhaseAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        if (!StoryScenePhases.IsRetiredStealth(interest.CurrentScene, StoryScenePhases.StealthController,
            interest.Missions.GetScriptMissionState(StoryScenePhases.StealthMission))) return;
        var scene = _levelData.GetScene(interest.CurrentScene);
        interest.LevelScripts.ForceSetState(interest.CurrentScene, StoryScenePhases.StealthController, LevelScriptState.Disabled, scene);
        await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, [StoryScenePhases.StealthController], ct);
        var update = interest.UpdatePosition(scene, interest.Position, interest.Rotation);
        if (update.LeaveView != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), update.LeaveView, ct);
        if (update.EnterView != null)
            await SendEntityEnterAsync(stream, interest, update.EnterView, Interlocked.Increment(ref _serverNotifySeqId), ct);
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
    }
}
