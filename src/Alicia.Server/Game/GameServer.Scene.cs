using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleSceneLoadFinishAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLoadFinish>(bodyMs);
        OnLog?.Invoke("SUCCESS", "Scene", $"Client scene load finish: '{req.SceneName}'");

        string sceneName = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        ulong sceneId = _tables.GetSceneId(sceneName);
        if (sceneId == 0) sceneId = interest.CurrentSceneId;

        var sceneData = _levelData.GetScene(sceneName);
        interest.BindMissionCatalog(_tables.Missions);
        PrepareSceneForActiveQuests(sceneName, sceneData, interest);
        var spawnPos = interest.Position;
        var spawnRot = interest.Rotation;
        var (monsters, interactives, npcs) = interest.InitializeScene(sceneData, sceneName, sceneId, spawnPos, spawnRot, resetDead: false);
        var sceneChars = CreateSceneCharacters(interest);
        var levelScripts = interest.LevelScripts.PackedLevelScripts(sceneName, sceneData);

        // 1. Push ScObjectEnterView with active squad entities + nearby world entities
        var enterView = new ScObjectEnterView
        {
            SceneName = sceneName,
            SceneId = sceneId,
            Detail = new SceneObjectDetailContainer
            {
                CharList = sceneChars,
                MonsterList = monsters,
                InteractiveList = interactives,
                NpcList = npcs
            },
            HasExtraObject = false
        };
        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScObjectEnterView, seq, enterView, ct);

        // 2. Push character status & attributes for owned operators
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSyncAttr, seq, new ScSyncAttr
            {
                ObjId = id,
                AttrList = BuildAttributesForChar(interest, id)
            }, ct);

            var st = interest.CharStates.TryGetValue(id, out var cur) ? cur : (Hp: 1500.0, Sp: 0.0f, IsDead: false);
            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = st.IsDead,
                BattleInfo = new BattleInfo { Hp = st.Hp, UltimateSp = st.Sp }
            }, ct);
        }

        // 3. Reply to CsSceneLoadFinish with ScSelfSceneInfo carrying the request's UpSeqId
        var selfScene = new ScSelfSceneInfo
        {
            SceneName = sceneName,
            SceneId = sceneId,
            Detail = new SceneObjectDetailContainer
            {
                CharList = sceneChars
            },
            LastCampId = interest.LastCampId,
            LevelScripts = levelScripts,
            UnlockArea = [sceneName],
            SelfInfoReason = 0,
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        };
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, head.UpSeqId, selfScene, ct);

        OnLog?.Invoke("SUCCESS", "Scene", $"World spawned into '{sceneName}' (Id={sceneId}) at ({spawnPos.X:F1}, {spawnPos.Y:F1}, {spawnPos.Z:F1}) with {sceneChars.Count} operator(s), {monsters.Count} enemies, {interactives.Count} interactives, {npcs.Count} npc(s), {levelScripts.Count} levelScript(s).");

        // Unity scene prefabs (e.g., map01_lv001_damaged) override initial PlayerSpawn unless ScSceneTeleport runs post-load
        if (interest.PendingTeleportOnSceneLoad)
        {
            interest.PendingTeleportOnSceneLoad = false;
            await TeleportWithinCurrentSceneAsync(stream, interest, spawnPos, spawnRot, ct);
        }

        // Recover saves that fell into the collisionless InnerTower void on q#17 -> immediately advance to map01_dg001
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            var towerFinish = interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#17", _tables.Missions, BuildRoleBaseInfo(interest));
            if (towerFinish.HasAnyChange)
            {
                OnLog?.Invoke("INFO", "Mission", "Auto-completing post-FMV prologue step e0m1_q#17 to transition into map01_dg001.");
                await DispatchMissionUpdateNotificationsAsync(stream, interest, towerFinish, sendReplyAsNotify: true, ct);
                Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                return;
            }
        }

        var mapUpdate = interest.Missions.EvaluateMapEnteredConditions(sceneName, _tables.Missions, BuildRoleBaseInfo(interest));
        if (mapUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, mapUpdate, sendReplyAsNotify: true, ct);
            Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
        await AcceptRequiredGuideGroupsAsync(stream, interest, ct);

        if (sceneId > 0 && !interest.Bitsets.Contains((int)BitsetType.LevelHaveBeen, (uint)sceneId))
        {
            uint bit = (uint)sceneId;
            interest.Bitsets.Set((int)BitsetType.LevelHaveBeen, [bit]);
            Data.PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
            await SendPacketAsync(stream, CmdId.ScBitsetAdd, Interlocked.Increment(ref _serverNotifySeqId), new ScBitsetAdd
            {
                Type = (int)BitsetType.LevelHaveBeen,
                Value = [bit]
            }, ct);
        }
    }

    private async Task TransitionToSceneForStoryAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string targetScene,
        string? triggerMissionId,
        CancellationToken ct)
    {
        ulong resolvedSceneId = _tables.GetSceneId(targetScene);
        if (resolvedSceneId == 0) resolvedSceneId = interest.CurrentSceneId;

        var (spawnPos, spawnRot, teamOverride) = GetMissionSpawnConfig(targetScene, triggerMissionId);
        int prevOwnedCount = interest.OwnedChars.Count;
        bool teamChanged = teamOverride != null &&
            !interest.TeamChars.SequenceEqual(teamOverride, StringComparer.Ordinal);

        interest.TransitionToScene(targetScene, resolvedSceneId, spawnPos, spawnRot, teamOverride);
        interest.EnsureCharProfilesAndTeams(_tables);

        if (teamChanged || interest.OwnedChars.Count != prevOwnedCount)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, Interlocked.Increment(ref _serverNotifySeqId),
                BuildCharBagSyncPacket(interest, now), ct);
            await GmHealSquadAsync(stream, interest, ct);
        }

        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        Data.PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId), new ScEnterSceneNotify
        {
            RoleId = 1,
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Position = spawnPos
        }, ct);

        OnLog?.Invoke("SUCCESS", "Mission", $"Transitioning player to '{targetScene}' (Id={interest.CurrentSceneId}) for '{triggerMissionId ?? "story"}' at ({spawnPos.X:F1}, {spawnPos.Y:F1}, {spawnPos.Z:F1}).");
    }

    private async Task TeleportWithinCurrentSceneAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        Vector targetPos,
        Vector targetRot,
        CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var (enterView, leaveView) = interest.UpdatePosition(sceneData, targetPos, targetRot);
        if (enterView != null)
            await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enterView, ct);
        if (leaveView != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leaveView, ct);

        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        await SendPacketAsync(stream, CmdId.ScSceneTeleport, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneTeleport
        {
            ObjIdList = [.. Enumerable.Range(1, interest.TeamChars.Count).Select(i => (ulong)i)],
            SceneName = interest.CurrentScene,
            Position = targetPos,
            Rotation = targetRot,
            ServerTime = (uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
            TeleportReason = 1
        }, ct);

        OnLog?.Invoke("INFO", "Scene", $"Story teleport inside '{interest.CurrentScene}' to ({targetPos.X:F1}, {targetPos.Y:F1}, {targetPos.Z:F1}).");
    }

    private static (Vector Pos, Vector Rot, string[]? Team) GetMissionSpawnConfig(string sceneName, string? missionId)
    {
        if (string.Equals(sceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase))
            return (new Vector(756.4719f, 95.8784f, 137.0851f), new Vector(0.0f, -17.0f, 0.0f), ["chr_0003_endmin", "chr_0004_pelica"]);

        if (string.Equals(sceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase))
            return (new Vector(536.25f, 105.75f, 218.21f), new Vector(0.0f, 267.87f, 0.0f), null);

        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase))
            return (new Vector(825.11f, 14.602f, 421.61f), new Vector(0.0f, -101.1418f, 0.0f), ["chr_0003_endmin"]);

        return (new Vector(0.0f, 100.0f, 0.0f), new Vector(0.0f, 0.0f, 0.0f), null);
    }

    private static List<AttrInfo> CreateDefaultAttributes() =>
    [
        new() { AttrType = 0, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 1, BasicValue = 1500.0, Value = 1500.0 },
        new() { AttrType = 2, BasicValue = 250.0, Value = 250.0 },
        new() { AttrType = 3, BasicValue = 120.0, Value = 120.0 },
        new() { AttrType = 4, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 5, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 6, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 7, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 8, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 9, BasicValue = 0.05, Value = 0.05 },
        new() { AttrType = 10, BasicValue = 1.5, Value = 1.5 },
        new() { AttrType = 11, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 12, BasicValue = 2.0, Value = 2.0 },
        new() { AttrType = 13, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 14, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 15, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 24, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 26, BasicValue = 100.0, Value = 100.0 }
    ];

    private static List<SceneCharacter> CreateSceneCharacters(SceneInterestManager interest)
    {
        var activeTeam = interest.Teams.Count > 0 && interest.CurrTeamIndex >= 0 && interest.CurrTeamIndex < interest.Teams.Count
            ? interest.Teams[interest.CurrTeamIndex].CharTeam
            : [];

        if (activeTeam.Count > 0)
        {
            var result = new List<SceneCharacter>(activeTeam.Count);
            foreach (ulong id in activeTeam)
            {
                string? tpl = interest.GetCharTemplateByObjId(id);
                if (tpl == null) continue;
                int lv = interest.GetCharProfileByObjId(id)?.Level ?? 1;
                result.Add(CreateSceneCharacter(id, tpl, interest.Position, interest.Rotation, lv));
            }
            return result;
        }

        return CreateSceneCharacters(interest.TeamChars, interest.Position, interest.Rotation);
    }

    private static List<SceneCharacter> CreateSceneCharacters(List<string> teamChars, Vector spawnPos, Vector spawnRot)
    {
        var list = new List<SceneCharacter>(teamChars.Count);
        for (int i = 0; i < teamChars.Count; i++)
            list.Add(CreateSceneCharacter((ulong)(i + 1), teamChars[i], spawnPos, spawnRot));
        return list;
    }

    private static SceneCharacter CreateSceneCharacter(ulong id, string templateId, Vector pos, Vector rot, int level = 1) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = id,
            TemplateId = templateId,
            Position = new Vector(pos.X, pos.Y, pos.Z),
            Rotation = new Vector(rot.X, rot.Y, rot.Z),
            Type = 8
        },
        Level = level,
        Name = "Player"
    };

    private void PrepareSceneForActiveQuests(string sceneName, Data.SceneData? sceneData, SceneInterestManager interest)
    {
        if (sceneData == null) return;

        // If player is past q#13 in prologue, ensure barrier/arena scripts 19 & 10000 stay disabled so exit trigger 189 does not loop teleport
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            (interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#14") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#15") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#16") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#99") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17")))
        {
            interest.LevelScripts.DeactivateScripts(sceneName, [19, 10000, 13]);
        }

        if (string.Equals(sceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase))
        {
            // Once courtyard fight q#8 completes, keep gate-entry script 10001 Disabled so dlg_e1m1q3 never re-triggers
            if (interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m1_q#8", _tables.Missions))
                interest.LevelScripts.DeactivateScripts(sceneName, [10001]);

            if (interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#8") ||
                interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#9") ||
                interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#810"))
            {
                // Keep exit dialog script 10002 Enabled until post-load sync / q#810 triggers so dlg_e1m1q4 runs reliably
                interest.LevelScripts.ForceSetState(sceneName, 10002, LevelScriptState.Enabled, sceneData);
            }
        }

        if (string.Equals(sceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            (interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#8") ||
             interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#9") ||
             interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#810")) &&
            interest.Position.X > 578.0f)
        {
            interest.Position = new Vector(574.0f, 106.1f, 203.0f);
            interest.Rotation = new Vector(0.0f, -90.0f, 0.0f);
            interest.PendingTeleportOnSceneLoad = true;
            Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }

        var initEffects = interest.LevelScripts.EnsureActiveScriptGraphsInitialized(sceneName, sceneData);
        if (SyncMissionNpcTalkProperties(sceneName, sceneData, interest).Count > 0)
            Data.PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        foreach (var (eid, props) in initEffects.UpdatedInteractiveProperties)
            interest.UpdateInteractiveProperties(eid, props);

        var revealIds = new List<ulong>(initEffects.ShowEntityIds);
        revealIds.AddRange(CollectMissionRequiredEntityIds(sceneName, sceneData, interest));

        // Restore East Passage ambush encounter (43, 44 + barrier 90) if reloading during e1m1_q#2 after guide completed
        if (string.Equals(sceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#2") &&
            (!interest.IsEntityDead(43) || !interest.IsEntityDead(44)))
        {
            revealIds.AddRange([43UL, 44UL, 90UL]);
        }

        var reqScripts = interest.Missions.GetRequiredActiveScriptIds(_tables.Missions, sceneName);
        if (string.Equals(sceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase))
            reqScripts.Remove(10002); // Deferred until after ScSelfSceneInfo so Unity transitions Enabled -> Active cleanly

        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && reqScripts.Contains(10001))
        {
            var p20006 = interest.LevelScripts.GetProperty(sceneName, 20006, "isOver");
            if (p20006 != null && LevelScriptManager.IsBoolTrue(p20006))
                reqScripts.Remove(10001);
            else
                interest.LevelScripts.DeactivateScripts(sceneName, [20006]);
        }
        if (reqScripts.Count > 0)
        {
            var (_, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, reqScripts, sceneData);
            foreach (var (eid, props) in effects.UpdatedInteractiveProperties)
                interest.UpdateInteractiveProperties(eid, props);
            revealIds.AddRange(effects.ShowEntityIds);
        }

        if (revealIds.Count > 0)
            interest.MarkEntitiesRevealed(revealIds);
    }

    private ScSceneMapMarkSync BuildMapMarkSyncPacket(SceneInterestManager interest)
    {
        var list = new List<SceneMapMark>();
        foreach (var m in _tables.MapMarks.Values)
        {
            if (m.DefaultState == 0 && m.VisibleMethod != 0) continue;
            if (!string.Equals(m.LevelId, "map01_lv001", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(m.LevelId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            list.Add(new SceneMapMark
            {
                MarkInstId = m.MarkInsId,
                IsStatic = true,
                MarkInfoId = m.MarkInfoId,
                MarkState = m.DefaultState > 0 ? m.DefaultState : 1,
                SceneName = m.LevelId,
                Position = m.Pos != null ? new Vector(m.Pos.X, m.Pos.Y, m.Pos.Z) : new Vector()
            });
        }

        foreach (var dyn in interest.DynamicMapMarks.Values)
        {
            int idx = list.FindIndex(x => string.Equals(x.MarkInstId, dyn.MarkInstId, StringComparison.Ordinal));
            if (idx >= 0) list[idx] = dyn; else list.Add(dyn);
        }

        return new ScSceneMapMarkSync
        {
            SceneMapMarkList = list,
            TrackPoint = string.IsNullOrEmpty(interest.TrackPointMarkInstId)
                ? null
                : new SceneTrackPoint { MarkInstId = interest.TrackPointMarkInstId }
        };
    }

    private async Task HandleMapMarkUpdateStateAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneMapMarkUpdateState>(ms);

        SceneMapMark mark;
        if (interest.DynamicMapMarks.TryGetValue(req.MarkInstId, out var existing))
        {
            existing.MarkState = req.MarkState;
            mark = existing;
        }
        else if (_tables.MapMarks.TryGetValue(req.MarkInstId, out var def))
        {
            mark = new SceneMapMark
            {
                MarkInstId = def.MarkInsId,
                IsStatic = true,
                MarkInfoId = def.MarkInfoId,
                MarkState = req.MarkState,
                SceneName = def.LevelId,
                Position = def.Pos != null ? new Vector(def.Pos.X, def.Pos.Y, def.Pos.Z) : new Vector()
            };
            interest.DynamicMapMarks[mark.MarkInstId] = mark;
        }
        else
        {
            mark = new SceneMapMark
            {
                MarkInstId = req.MarkInstId,
                MarkState = req.MarkState,
                SceneName = interest.CurrentScene
            };
        }

        await SendPacketAsync(stream, CmdId.ScSceneMapMarkModify, head.UpSeqId,
            new ScSceneMapMarkModify { ChangedList = [mark] }, ct);
    }

    private async Task HandleMapMarkCreateAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneMapMarkCreate>(ms);
        string instId = $"custom_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{interest.DynamicMapMarks.Count + 1}";
        var mark = new SceneMapMark
        {
            MarkInstId = instId,
            IsStatic = false,
            MarkInfoId = req.MarkInfoId,
            MarkState = req.MarkState,
            SceneName = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName,
            Position = req.Position ?? new Vector()
        };
        interest.DynamicMapMarks[instId] = mark;

        await SendPacketAsync(stream, CmdId.ScSceneMapMarkModify, head.UpSeqId,
            new ScSceneMapMarkModify { ChangedList = [mark] }, ct);
    }

    private async Task HandleSetTrackPointAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetTrackPoint>(ms);
        interest.TrackPointMarkInstId = req.TrackPoint?.MarkInstId ?? string.Empty;

        await SendPacketAsync(stream, CmdId.ScSceneSetTrackPoint, head.UpSeqId, new ScSceneSetTrackPoint
        {
            TrackPoint = new SceneTrackPoint { MarkInstId = interest.TrackPointMarkInstId }
        }, ct);
    }
}
