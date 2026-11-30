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
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLoadFinish>(bodyMs);
        OnLog?.Invoke("SUCCESS", "Scene", $"Client scene load finish: '{req.SceneName}'");

        string sceneName = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        if (interest.PendingTeleportOnSceneLoad && !string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return; // Late completion from the previous scene cannot undo an in-flight story transfer.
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
        bool isDungeon = interest.Dungeons.ActiveRun?.SceneName == sceneName;

        // 1. Push ScObjectEnterView with active squad entities + nearby world entities
        var enterView = new ScObjectEnterView
        {
            SceneName = sceneName,
            SceneId = sceneId,
            Detail = new SceneObjectDetailContainer
            {
                CharList = sceneChars,
                MonsterList = isDungeon ? [] : monsters,
                InteractiveList = interactives,
                NpcList = npcs
            },
            HasExtraObject = false
        };
        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendEntityEnterAsync(stream, interest, enterView, seq, ct);
        interest.RecordNpcVisibilityDecision(sceneData, npcs.Select(n => n.CommonInfo!.Id), true,
            "scene-load-initial-stream", enter: enterView);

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
            UnlockArea = CurrentUnlockedAreas(interest),
            SelfInfoReason = 0,
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        };
        if (interest.Dungeons.ActiveRun is { } dungeon && dungeon.SceneName == sceneName)
        {
            selfScene.Empty = null;
            selfScene.Dungeon = new SceneImplDungeon { DungeonId = dungeon.DungeonId,
                IsCalc = dungeon.Failed || dungeon.Completed, IsPass = dungeon.Completed,
                IsReward = dungeon.RewardClaimed, LeaveDungeonTs = dungeon.RewardLeaveTs };
        }
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, head.UpSeqId, selfScene, ct);
        // DungeonManager.OnSelfSceneInfo clears enemy/ability actors natively.
        // Materialize the initial enemies after that packet, not just before it.
        if (isDungeon && monsters.Count > 0)
            await SendEntityEnterAsync(stream, interest, new ScObjectEnterView
            {
                SceneName = sceneName, SceneId = sceneId,
                Detail = new SceneObjectDetailContainer { MonsterList = monsters }
            }, Interlocked.Increment(ref _serverNotifySeqId), ct);

        OnLog?.Invoke("SUCCESS", "Scene", $"World spawned into '{sceneName}' (Id={sceneId}) at ({spawnPos.X:F1}, {spawnPos.Y:F1}, {spawnPos.Z:F1}) with {sceneChars.Count} operator(s), {monsters.Count} enemies, {interactives.Count} interactives, {npcs.Count} npc(s), {levelScripts.Count} levelScript(s).");

        // Unity scene prefabs (e.g., map01_lv001_damaged) override initial PlayerSpawn unless ScSceneTeleport runs post-load
        if (interest.PendingTeleportOnSceneLoad)
        {
            interest.PendingTeleportOnSceneLoad = false;
            await TeleportWithinCurrentSceneAsync(stream, interest, spawnPos, spawnRot, ct);
        }

        // A first visit can add a region inventory root. Publish the new region only
        // after scene-load completion, before construction/tutorial actions run.
        var factoryBootstrap = FactoryBootstrap.Ensure(interest.Inventory, _tables, _levelData, sceneName);
        if (factoryBootstrap.Changed)
        {
            Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            await SendPacketAsync(stream, CmdId.ScFactorySyncContext, Interlocked.Increment(ref _serverNotifySeqId),
                BuildFactorySyncContext(interest), ct);
        }
        else if (GetFactoryRegion(sceneName) is string loadedFactoryRegion)
        {
            // Revisiting an existing region still changes the client's active factory.
            await SyncFactoryPowerAsync(stream, interest, loadedFactoryRegion, ct);
        }
        await SyncCurrentSceneAreasAsync(stream, interest, ct);
        await ReconcileDungeonDefeatAsync(stream, interest, notifyExisting: true, ct);
        await ReconcileDungeonSuccessAsync(stream, interest, ct);
        await AdvanceRepairQuestsAsync(stream, interest, ct);

        var mapUpdate = interest.Missions.EvaluateMapEnteredConditions(sceneName, _tables.Missions, BuildRoleBaseInfo(interest));
        if (mapUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, mapUpdate, sendReplyAsNotify: true, ct);
            Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        // Include required triggers outside the initial AOI (warehouse longshot is
        // beyond the gate). Do this after ScSelfSceneInfo so client scene state exists.
        await SyncMiningFeedbackAsync(stream, interest, ct);
        await SyncActiveQuestRequirementsAsync(stream, interest, sceneName, ct);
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
        await TryResumeStoryTravelAsync(stream, interest, ct);
    }

    private Task TransitionToSceneForStoryAsync(Stream stream, SceneInterestManager interest,
        string targetScene, string? triggerMissionId, CancellationToken ct) =>
        TransitionToSceneForStoryWithSpawnAsync(stream, interest, targetScene, triggerMissionId, null, ct);

    private async Task TransitionToSceneForStoryWithSpawnAsync(
        Stream stream,
        SceneInterestManager interest,
        string targetScene,
        string? triggerMissionId,
        SceneSpawn? spawnOverride, CancellationToken ct)
    {
        ulong resolvedSceneId = _tables.GetSceneId(targetScene);
        if (resolvedSceneId == 0) resolvedSceneId = interest.CurrentSceneId;

        var (spawnPos, spawnRot, teamOverride) = spawnOverride ?? SceneSpawnResolver.ResolveStoryEntry(targetScene, triggerMissionId, _tables, _levelData);
        int prevOwnedCount = interest.OwnedChars.Count;
        var previousWeaponIds = interest.Inventory.Weapons.Keys.ToHashSet();
        bool teamChanged = teamOverride != null &&
            !interest.TeamChars.SequenceEqual(teamOverride, StringComparer.Ordinal);

        interest.TransitionToScene(targetScene, resolvedSceneId, spawnPos, spawnRot, teamOverride);
        // Reviewed arrivals preserve the live team and combat state. Reinitializing
        // unchanged owners here can replace live HP/SP with older profile values.
        if (spawnOverride == null || teamChanged || interest.OwnedChars.Count != prevOwnedCount)
            interest.EnsureCharProfilesAndTeams(_tables);

        if (teamChanged || interest.OwnedChars.Count != prevOwnedCount)
        {
            await SendStorySquadChangesAsync(stream, interest, prevOwnedCount, previousWeaponIds, ct);
            await GmHealSquadAsync(stream, interest, ct);
        }

        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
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
        Stream stream,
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
            ServerTime = (uint)(Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
            TeleportReason = 1
        }, ct);

        OnLog?.Invoke("INFO", "Scene", $"Story teleport inside '{interest.CurrentScene}' to ({targetPos.X:F1}, {targetPos.Y:F1}, {targetPos.Z:F1}).");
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
        interest.ConfigureDungeonVariant(sceneData, _tables);
        if (sceneData != null) interest.RefreshPopulation(sceneData, _tables.Population, _tables.Missions, stream: false);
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
        foreach (ulong id in initEffects.ResetEntityIds) interest.ResetSceneEntity(sceneData, id);
        interest.HideEntities(initEffects.HideEntityIds);
        interest.LevelScripts.RecordExecutionTrace(sceneName, initEffects);
        interest.ApplyNpcTransforms(sceneData, initEffects.NpcTransforms);
        if (SyncMissionNpcTalkProperties(sceneName, sceneData, interest).Count > 0)
            Data.PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        foreach (var (eid, props) in initEffects.UpdatedInteractiveProperties)
            interest.UpdateInteractiveProperties(eid, props);
        if (PreStartBattleBarriers.Restore(sceneData, interest) is { Count: > 0 } restored)
        {
            OnLog?.Invoke("INFO", "Story", "Restored original pre-start battle barrier defaults: " + string.Join(",", restored));
            Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }
        SyncCompletedStoryBarriers(sceneName, sceneData, interest);

        var revealIds = new List<ulong>(initEffects.ShowEntityIds);
        revealIds.AddRange(CollectMissionRequiredEntityIds(sceneName, sceneData, interest));
        var placement = interest.LevelScripts.ResolveTrackedNpcPlacement(sceneData, revealIds, interest.Missions.IsQuestProcessing);
        interest.LevelScripts.RecordExecutionTrace(sceneName, placement);
        interest.ApplyNpcTransforms(sceneData, placement.NpcTransforms);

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
            foreach (ulong id in effects.ResetEntityIds) interest.ResetSceneEntity(sceneData, id);
            interest.HideEntities(effects.HideEntityIds);
            revealIds.RemoveAll(effects.HideEntityIds.Contains);
        }

        if (revealIds.Count > 0)
            interest.MarkEntitiesRevealed(revealIds);
    }

    private ScSceneMapMarkSync BuildMapMarkSyncPacket(SceneInterestManager interest)
    {
        var list = new List<SceneMapMark>();
        foreach (var m in _tables.MapMarks.Values)
        {
            if (TryGetTeleportPoint(m, out _) && IsTeleportPointOpen(interest, m))
            {
                list.Add(BuildTeleportPointMark(interest, m));
                continue;
            }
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
            if (_tables.MapMarks.TryGetValue(dyn.MarkInstId, out var point) && TryGetTeleportPoint(point, out _))
                continue; // TP state is derived from persisted activation, not transient client mark updates.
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
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneMapMarkUpdateState>(ms);

        if (_tables.MapMarks.TryGetValue(req.MarkInstId, out var point) && TryGetTeleportPoint(point, out _))
        {
            await SendPacketAsync(stream, CmdId.ScSceneMapMarkModify, head.UpSeqId,
                new ScSceneMapMarkModify { ChangedList = [BuildTeleportPointMark(interest, point)] }, ct);
            return;
        }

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
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneMapMarkCreate>(ms);
        string instId = $"custom_{Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()}_{interest.DynamicMapMarks.Count + 1}";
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
        Stream stream,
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
