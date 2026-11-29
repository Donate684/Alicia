using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleEnterDungeonAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsEnterDungeon>(new MemoryStream(body));
        if (!_tables.Dungeons.TryGetValue(request.DungeonId, out var definition) ||
            definition.DungeonId != request.DungeonId || _tables.GetSceneId(definition.SceneId) == 0 ||
            !_tables.SceneDefinitions.TryGetValue(definition.SceneId, out var scene) ||
            _levelData.GetScene(definition.SceneId) == null || !DungeonUnlocked(definition, interest))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "unknown, locked or unavailable rift", ct);
            return;
        }
        var combatScene = _levelData.GetScene(definition.SceneId)!;
        if (combatScene.Enemies.Where(e => e.BelongLevelScriptId > 0).Select(e => e.BelongLevelScriptId).Distinct().Count() > 1 &&
            DungeonCombatVariant.Resolve(definition, combatScene, _tables) == null)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift combat variant has no unique source match", ct);
            return; // Unknown configuration must not start every competing combat script.
        }
        if (interest.Dungeons.ActiveRun is { } active)
        {
            if (active.DungeonId == request.DungeonId && interest.PendingTeleportOnSceneLoad &&
                interest.CurrentScene == active.SceneName &&
                (request.CharTeam.Count == 0 || request.CharTeam.SequenceEqual(active.CharTeam)))
            {
                await ReplyEnterDungeonAsync(stream, head, active, ct); // Retry cannot reset the run or its return location.
                return;
            }
            if (active.SceneName == interest.CurrentScene || interest.PendingTeleportOnSceneLoad ||
                _tables.Dungeons.Values.Any(d => d.SceneId == interest.CurrentScene))
            {
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift run already active; leave or restart it", ct);
                return;
            }
            // Overworld after rollback/external travel: validate the new request
            // below before replacing stale context. Never revive/credit the old run.
        }
        if (interest.PendingTeleportOnSceneLoad || _tables.Dungeons.Values.Any(d => d.SceneId == interest.CurrentScene))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "cannot enter a rift during transport or from an untracked instance", ct);
            return;
        }
        var requestedTeam = request.CharTeam.Count == 0 && interest.CurrTeamIndex >= 0 && interest.CurrTeamIndex < interest.Teams.Count
            ? interest.Teams[interest.CurrTeamIndex].CharTeam : request.CharTeam;
        int index = interest.Teams.FindIndex(t => t.CharTeam.SequenceEqual(requestedTeam));
        if (index < 0 || requestedTeam.Count is < 1 or > 4 || requestedTeam.Distinct().Count() != requestedTeam.Count ||
            requestedTeam.Any(id => interest.GetCharTemplateByObjId(id) == null))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "rift requires an owned configured squad", ct);
            return;
        }
        var run = new DungeonRunState
        {
            DungeonId = request.DungeonId, SceneName = definition.SceneId,
            ReturnScene = interest.CurrentScene,
            ReturnPosition = new(interest.Position.X, interest.Position.Y, interest.Position.Z),
            ReturnRotation = new(interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
            CharTeam = [.. requestedTeam], TeamIndex = index
        };
        interest.Dungeons.ActiveRun = run;
        interest.CurrTeamIndex = index;
        interest.TeamChars.Clear();
        interest.TeamChars.AddRange(requestedTeam.Select(id => interest.GetCharTemplateByObjId(id)!));
        interest.LeaderObjId = interest.Teams[index].LeaderId;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await ReplyEnterDungeonAsync(stream, head, run, ct);
        await TravelToDungeonAsync(stream, interest, scene, ct);
    }

    private Task ReplyEnterDungeonAsync(Stream stream, CsHead head, DungeonRunState run, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScEnterDungeon, head.UpSeqId, new ScEnterDungeon
        {
            DungeonId = run.DungeonId, SceneId = run.SceneName,
            CharTeam = [.. run.CharTeam], TeamIdx = (ulong)run.TeamIndex
        }, ct);

    private bool DungeonUnlocked(DungeonDefinition definition, SceneInterestManager interest) =>
        definition.UnlockConditions.All(condition => condition.UnlockType switch
        {
            "" => string.IsNullOrEmpty(condition.UnlockArg),
            "PassDungeon" => interest.Dungeons.PassedDungeonIds.Contains(condition.UnlockArg),
            "CompleteMission" => interest.Missions.GetScriptMissionState(condition.UnlockArg) == 3,
            "CompleteQuest" => interest.Missions.GetScriptQuestState(condition.UnlockArg, _tables.Missions) == 3,
            _ => false
        });

    private async Task TravelToDungeonAsync(Stream stream, SceneInterestManager interest, SceneDefinition scene, CancellationToken ct)
    {
        // Instance state is fresh per explicit run/restart; ordinary map state is untouched.
        interest.ResetDungeonInstance(scene.Id, _levelData.GetScene(scene.Id));
        await TransitionToSceneForStoryWithSpawnAsync(stream, interest, scene.Id, null,
            new SceneSpawn(new(scene.PlayerInitPos!.X, scene.PlayerInitPos.Y, scene.PlayerInitPos.Z),
                new(scene.PlayerInitRot!.X, scene.PlayerInitRot.Y, scene.PlayerInitRot.Z), null), ct);
    }

    private async Task HandleLeaveDungeonAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsLeaveDungeon>(new MemoryStream(body));
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            _tables.GetSceneId(run.ReturnScene) == 0 || _levelData.GetScene(run.ReturnScene) == null)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "no matching rift run or return scene", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScLeaveDungeon, head.UpSeqId,
            new ScLeaveDungeon { DungeonId = run.DungeonId }, ct);
        ReviveFailedDungeonTeam(interest, run);
        interest.Dungeons.ActiveRun = null;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await TransitionToSceneForStoryWithSpawnAsync(stream, interest, run.ReturnScene, null,
            new SceneSpawn(run.ReturnPosition, run.ReturnRotation, null), ct);
    }

    private async Task HandleRestartDungeonAsync(Stream stream, byte[] body, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsRestartDungeon>(new MemoryStream(body));
        var run = interest.Dungeons.ActiveRun;
        if (run == null || run.DungeonId != request.DungeonId || run.SceneName != interest.CurrentScene ||
            interest.PendingTeleportOnSceneLoad || !_tables.SceneDefinitions.TryGetValue(run.SceneName, out var scene))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "no loaded matching rift to restart", ct);
            return;
        }
        await SendPacketAsync(stream, CmdId.ScRestartDungeon, head.UpSeqId,
            new ScRestartDungeon { DungeonId = run.DungeonId }, ct);
        ReviveFailedDungeonTeam(interest, run);
        run.Failed = false;
        run.Completed = false;
        run.RewardClaimed = false;
        run.RewardClaimKey = null;
        run.RewardLeaveTs = 0;
        PlayerSaveManager.SaveDungeons(interest.Uid, interest.Dungeons);
        await TravelToDungeonAsync(stream, interest, scene, ct);
    }
}
