using System;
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
    private async Task HandleLoginAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsLogin>(bodyMs);
        string uid = Alicia.Core.Server.SaveBackupManager.SanitizeUid(req.Uid);
        bool tracksLiveOwner = stream is NetworkStream;
        if (tracksLiveOwner)
        {
            bool changingProfile = interest.IsAuthenticated &&
                !string.Equals(Alicia.Core.Server.SaveBackupManager.SanitizeUid(interest.Uid), uid, StringComparison.OrdinalIgnoreCase);
            if (changingProfile ||
                _profileOwners.GetOrAdd(uid, interest) != interest)
            {
                await SendErrorCodeAsync(stream, ErrCode.ErrUnknown, "This connection or profile is already in use.", ct);
                return;
            }
        }

        try
        {
            if (tracksLiveOwner && interest.IsAuthenticated && !SaveAllPlayerState(interest))
            {
                await SendErrorCodeAsync(stream, ErrCode.ErrUnknown, "Failed to save the active player profile before re-login.", ct);
                return;
            }
            await LoadAndSendLoginAsync(stream, req, head, interest, ct);
        }
        finally
        {
            if (tracksLiveOwner && !interest.IsAuthenticated)
                _profileOwners.TryRemove(new KeyValuePair<string, SceneInterestManager>(uid, interest));
        }
    }

    private async Task LoadAndSendLoginAsync(Stream stream, CsLogin req, CsHead head, SceneInterestManager interest,
        CancellationToken ct)
    {
        interest.FactoryFrame = null;
        OnLog?.Invoke("SUCCESS", "Login", $"Player login request: UID='{req.Uid}', Ver='{req.ClientVersion}'");

        if (stream is NetworkStream && !Data.PlayerSaveManager.FlushPassiveUpdates(req.Uid))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrUnknown, "Failed to save pending changes from the previous session.", ct);
            return;
        }
        if (!Data.PlayerSaveManager.TryLoadProfile(req.Uid, out var loaded, out string? loadError))
        {
            OnLog?.Invoke("ERROR", "Save", $"Failed to load save profile for UID '{req.Uid}': {loadError}");
            await SendErrorCodeAsync(stream, ErrCode.ErrUnknown, $"Failed to load save profile: {loadError}", ct);
            return;
        }

        bool isNewPlayer = loaded!.IsNewPlayer;
        bool worldDirty = false;
        interest.LoadSaves(req.Uid, loaded.World, loaded.Inventory, loaded.Missions, loaded.LevelScripts, _tables, loaded.Wallet, loaded.Bitsets, loaded.Mail);
        interest.Dungeons = loaded.Dungeons;
        interest.IsAuthenticated = true;
        interest.AwaitingInitialSceneLoad = true;
        ValleyTreatment.Reconcile(interest, _tables);

        bool invDirty = interest.Inventory.Weapons.Count != loaded.Inventory.Weapons.Count;
        bool missionsDirty = false;
        bool scriptsDirty = false;

        invDirty |= interest.Inventory.ReconcileStorageRewards(_tables);
        invDirty |= interest.Inventory.ReconcileGemItemTemplates(_tables);
        RewardWallet.Settle(interest);
        MailManager.RecoverExchangeWelcome(interest);
        if (interest.Inventory.ReconcileEquipmentSlots(_tables))
            invDirty = true;
        invDirty |= interest.Inventory.ReconcileEquipmentBagLocations();
        if (interest.Inventory.ReconcileValuableBagItems(_tables))
            invDirty = true;
        if (interest.Inventory.UnlockOwnedBlueprintFormulas(_tables).Count > 0)
            invDirty = true;

        // Recover already-earned roster rewards in older saves before the full bag sync.
        if (StoryCharacterRewards.Reconcile(interest, _tables).Count > 0)
        {
            invDirty = true;
            worldDirty = true;
        }

        var recovery = interest.Missions.ReconcileSceneTransition(interest.CurrentScene, _tables.Missions, null);
        if (recovery.NewlyAcceptedMissions.FirstOrDefault() is { SceneId: { Length: > 0 } nextScene } next)
        {
            var spawn = SceneSpawnResolver.ResolveStoryEntry(nextScene, next.MissionId, _tables, _levelData);
            interest.TransitionToScene(nextScene, _tables.GetSceneId(nextScene), spawn.Position, spawn.Rotation, spawn.Team);
            interest.EnsureCharProfilesAndTeams(_tables);
            invDirty |= interest.Inventory.Weapons.Count != loaded.Inventory.Weapons.Count;
            worldDirty = true;
            missionsDirty = true;
            scriptsDirty = true;
        }
        if (isNewPlayer)
        {
            OnLog?.Invoke("INFO", "Prologue", $"Brand-new profile '{req.Uid}': starting from zero in '{interest.CurrentScene}' with [{string.Join(", ", interest.TeamChars)}].");
            worldDirty = true;
            missionsDirty = true;
        }

        if (invDirty || worldDirty || missionsDirty || scriptsDirty)
        {
            if (!Data.PlayerSaveManager.TrySaveBatch(req.Uid, new Data.PlayerSaveBatch
            {
                World = worldDirty ? interest.ExportWorldSave() : null,
                Inventory = invDirty || isNewPlayer ? interest.ExportInventorySave() : null,
                Wallet = isNewPlayer ? interest.Wallet : null,
                Missions = missionsDirty ? interest.Missions.ExportSave() : null,
                LevelScripts = scriptsDirty ? interest.LevelScripts.ExportSave() : null
            }))
            {
                OnLog?.Invoke("ERROR", "Save", $"Failed to persist initial login state for UID '{req.Uid}'.");
                if (isNewPlayer)
                {
                    interest.IsAuthenticated = false;
                    interest.AwaitingInitialSceneLoad = false;
                    await SendErrorCodeAsync(stream, ErrCode.ErrUnknown, "Failed to create the player profile.", ct);
                    return;
                }
            }
        }

        var rsp = new ScLogin
        {
            Uid = req.Uid,
            IsFirstLogin = false,
            IsReconnect = false,
            IsEnc = false,
            LastRecvUpSeqId = head.UpSeqId
        };

        await SendPacketAsync(stream, CmdId.ScLogin, head.UpSeqId, rsp, ct);
        OnLog?.Invoke("SUCCESS", "Login", $"[OUT] Sent ScLogin for UID '{req.Uid}'");

        await SendLoginSequenceAsync(stream, req.Uid, interest, ct);
        if (stream is NetworkStream) InitializeProfileAutosave(interest);
    }

    private async Task SendLoginSequenceAsync(Stream stream, string uid, SceneInterestManager interest, CancellationToken ct)
    {
        ulong serverSeqId = 2000;
        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        OnLog?.Invoke("INFO", "LoginSequence", $"Executing login state machine for UID '{uid}'...");

        // 1. ScSyncBaseData (CmdId: 2)
        await SendPacketAsync(stream, CmdId.ScSyncBaseData, ++serverSeqId, new ScSyncBaseData
        {
            RoleId = 1,
            RoleName = "AliciaPlayer",
            Level = (uint)Math.Max(1, interest.RoleLevel),
            Exp = (uint)Math.Max(0, interest.RoleExp),
            ServerTime = now,
            ServerTimeZone = 0
        }, ct);

        // 2. ScSyncWallet (CmdId: 70)
        await SendPacketAsync(stream, CmdId.ScSyncWallet, ++serverSeqId, RewardWallet.BuildSync(interest.Wallet), ct);

        await SendPacketAsync(stream, CmdId.ScSyncFullDungeonStatus, ++serverSeqId, _dungeons.BuildDungeonStatus(interest), ct);
        if (interest.Dungeons.ActiveRun is { } dungeon && dungeon.SceneName == interest.CurrentScene)
            await SendPacketAsync(stream, CmdId.ScEnterDungeon, ++serverSeqId, new ScEnterDungeon
            {
                DungeonId = dungeon.DungeonId, SceneId = dungeon.SceneName,
                CharTeam = [.. dungeon.CharTeam], TeamIdx = (ulong)dungeon.TeamIndex
            }, ct);

        // 3. ScItemBagSync (CmdId: 100) + QuickBar (CmdId: 103)
        await SendPacketAsync(stream, CmdId.ScItemBagSync, ++serverSeqId, interest.Inventory.BuildFullBagSync(_tables), ct);
        await SendPacketAsync(stream, CmdId.ScItemBagSyncQuickBar, ++serverSeqId, interest.Inventory.BuildSyncQuickBar(), ct);

        // 4. ScSyncCharBagInfo (CmdId: 60)
        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, ++serverSeqId, _charProgression.BuildCharBagSyncPacket(interest, now), ct);

        // 5. ScSyncAllUnlock (CmdId: 160)
        await SendPacketAsync(stream, CmdId.ScSyncAllBloc, ++serverSeqId,
            ExchangeHandler.BuildShopSync(_tables, interest.Wallet, interest.ManualWorldDays, interest.Missions), ct);
        await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, ++serverSeqId, ProgressionArchiveService.BuildClientUnlocks(interest.Inventory, _tables), ct);

        // 6. ScSyncAllGuide (CmdId: 140)
        await SendPacketAsync(stream, CmdId.ScSyncAllGuide, ++serverSeqId, interest.Missions.BuildSyncGuidePacket(), ct);

        // 7. ScSyncAllMission (CmdId: 110)
        await SendPacketAsync(stream, CmdId.ScSyncAllMission, ++serverSeqId, interest.Missions.BuildSyncMissionPacket(_tables.Missions), ct);
        if (interest.Missions.BlocBoard is { } board)
            await SendPacketAsync(stream, CmdId.ScSyncBlocMissionInfo, ++serverSeqId, BlocBoardService.Project(board, _tables), ct);

        // 8. ScSyncAttr (CmdId: 150) & ScCharSyncStatus (CmdId: 87)
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            await SendPacketAsync(stream, CmdId.ScSyncAttr, ++serverSeqId, new ScSyncAttr
            {
                ObjId = id,
                AttrList = _charProgression.BuildAttributesForChar(interest, id)
            }, ct);

            var st = interest.CharStates.TryGetValue(id, out var cur) ? cur : (Hp: 1500.0, Sp: 0.0f, IsDead: false);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, ++serverSeqId, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = st.IsDead,
                BattleInfo = new BattleInfo { Hp = st.Hp, UltimateSp = st.Sp }
            }, ct);
        }

        // 9. ScFactorySync (CmdId: 200) & ScFactorySyncContext (CmdId: 201)
        FactorySoil.SaveParkPlots(interest, _tables, _levelData);
        var (factoryContext, regionNodes) = _factorySync.BuildFactorySyncPackets(interest);
        await SendPacketAsync(stream, CmdId.ScFactorySync, ++serverSeqId, interest.Inventory.BuildFactorySyncPacket(_tables, interest), ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncContext, ++serverSeqId, factoryContext, ct);
        foreach (var nodes in regionNodes)
            await SendPacketAsync(stream, CmdId.ScFactorySyncRegionNodes, ++serverSeqId, nodes, ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncCharacterWork, ++serverSeqId, FactoryStaffHandler.BuildSync(interest, _tables), ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncSkillBoard, ++serverSeqId, new ScFactorySyncSkillBoard
        {
            Machines = FactoryStaffHandler.BuildSkillBoards(interest, _tables)
        }, ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncStatistic, ++serverSeqId,
            _factorySync.BuildNetworkStatistics(interest), ct);

        await _factorySync.SyncMachineFeedbackAsync(CreateContext(stream, interest, ct));
        _progression.ReconcileOwnedItemDiscovery(interest);
        _progression.ReconcilePrts(interest);

        // 10. ScSyncAllBitset (CmdId: 165)
        await SendPacketAsync(stream, CmdId.ScSyncAllBitset, ++serverSeqId, interest.Bitsets.BuildSyncPacket(), ct);
        if (interest.WikiPins.Count > 0)
            await SendPacketAsync(stream, CmdId.ScSyncWikiPin, ++serverSeqId, WikiPinHandler.BuildSync(interest), ct);

        // 11. ScSyncAllMail (CmdId: 400) — never emit duplicate ScNewMailNotify on login
        await SendPacketAsync(stream, CmdId.ScSyncAllMail, ++serverSeqId, interest.Mail.BuildSyncPacket(), ct);

        // 12. ScSyncAllRoleScene (CmdId: 20) & ScSceneMapMarkSync (CmdId: 44)
        await SendPacketAsync(stream, CmdId.ScSyncAllRoleScene, ++serverSeqId, BuildRoleSceneSync(interest), ct);
        await SendPacketAsync(stream, CmdId.ScSceneMapMarkSync, ++serverSeqId, BuildMapMarkSyncPacket(interest), ct);

        // 13. ScEnterSceneNotify (CmdId: 24)
        await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, ++serverSeqId, new ScEnterSceneNotify
        {
            RoleId = 1,
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Position = interest.Position
        }, ct);

        OnLog?.Invoke("SUCCESS", "LoginSequence", $"Login sequence dispatched successfully! Sent ScEnterSceneNotify for '{interest.CurrentScene}' (SceneId={interest.CurrentSceneId}).");
    }
    private ScSyncAllRoleScene BuildRoleSceneSync(SceneInterestManager interest) => new()
    {
        SubmitEtherLevel = interest.Collectibles.EtherLevel,
        SubmitEtherCount = interest.Collectibles.EtherCount,
        UnlockAreaInfo = _worldMechanics.BuildKnownSceneAreas(interest)
    };

}
