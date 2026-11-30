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
        interest.FactoryFrame = null;
        OnLog?.Invoke("SUCCESS", "Login", $"Player login request: UID='{req.Uid}', Ver='{req.ClientVersion}'");

        var worldSave = Data.PlayerSaveManager.LoadWorld(req.Uid, out bool isNewPlayer);
        var invSave = Data.PlayerSaveManager.LoadInventory(req.Uid);
        var missionsSave = Data.PlayerSaveManager.LoadMissions(req.Uid);
        var scriptsSave = Data.PlayerSaveManager.LoadLevelScripts(req.Uid);
        var walletSave = Data.PlayerSaveManager.LoadWallet(req.Uid);
        var bitsetsSave = Data.PlayerSaveManager.LoadBitsets(req.Uid);
        var mailSave = Data.PlayerSaveManager.LoadMail(req.Uid);
        interest.LoadSaves(req.Uid, worldSave, invSave, missionsSave, scriptsSave, _tables, walletSave, bitsetsSave, mailSave);
        interest.Dungeons = Data.PlayerSaveManager.LoadDungeons(req.Uid);
        interest.IsAuthenticated = true;
        if (interest.Inventory.ReconcileEquipmentSlots(_tables))
            Data.PlayerSaveManager.SaveInventory(req.Uid, interest.ExportInventorySave());
        if (interest.Inventory.ReconcileValuableBagItems(_tables))
            Data.PlayerSaveManager.SaveInventory(req.Uid, interest.ExportInventorySave());
        if (interest.Inventory.UnlockOwnedBlueprintFormulas(_tables).Count > 0)
            Data.PlayerSaveManager.SaveInventory(req.Uid, interest.ExportInventorySave());

        // Recover already-earned roster rewards in older saves before the full bag sync.
        if (StoryCharacterRewards.Reconcile(interest, _tables).Count > 0)
        {
            Data.PlayerSaveManager.SaveInventory(req.Uid, interest.ExportInventorySave());
            Data.PlayerSaveManager.SaveWorld(req.Uid, interest.ExportWorldSave());
        }

        var recovery = interest.Missions.ReconcileSceneTransition(interest.CurrentScene, _tables.Missions, null);
        if (recovery.NewlyAcceptedMissions.FirstOrDefault() is { SceneId: { Length: > 0 } nextScene } next)
        {
            var spawn = SceneSpawnResolver.ResolveStoryEntry(nextScene, next.MissionId, _tables, _levelData);
            interest.TransitionToScene(nextScene, _tables.GetSceneId(nextScene), spawn.Position, spawn.Rotation, spawn.Team);
            interest.EnsureCharProfilesAndTeams(_tables);
            Data.PlayerSaveManager.SaveWorld(req.Uid, interest.ExportWorldSave());
            Data.PlayerSaveManager.SaveMissions(req.Uid, interest.Missions.ExportSave());
            Data.PlayerSaveManager.SaveLevelScripts(req.Uid, interest.LevelScripts.ExportSave());
        }
        if (isNewPlayer)
        {
            OnLog?.Invoke("INFO", "Prologue", $"Brand-new profile '{req.Uid}': starting from zero in '{interest.CurrentScene}' with [{string.Join(", ", interest.TeamChars)}].");
            Data.PlayerSaveManager.SaveWorld(req.Uid, interest.ExportWorldSave());
            Data.PlayerSaveManager.SaveMissions(req.Uid, interest.Missions.ExportSave());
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
        await SendPacketAsync(stream, CmdId.ScSyncWallet, ++serverSeqId, new ScSyncWallet
        {
            MoneyList =
            [
                new MoneyInfo { Id = "item_gold", Amount = interest.Wallet.Gold },
                new MoneyInfo { Id = "item_diamond", Amount = interest.Wallet.Diamond }
            ]
        }, ct);

        await SendPacketAsync(stream, CmdId.ScSyncFullDungeonStatus, ++serverSeqId, BuildDungeonStatus(interest), ct);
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
        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, ++serverSeqId, BuildCharBagSyncPacket(interest, now), ct);

        // 5. ScSyncAllUnlock (CmdId: 160)
        await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, ++serverSeqId, BuildClientUnlocks(), ct);

        // 6. ScSyncAllGuide (CmdId: 140)
        await SendPacketAsync(stream, CmdId.ScSyncAllGuide, ++serverSeqId, interest.Missions.BuildSyncGuidePacket(), ct);

        // 7. ScSyncAllMission (CmdId: 110)
        await SendPacketAsync(stream, CmdId.ScSyncAllMission, ++serverSeqId, interest.Missions.BuildSyncMissionPacket(_tables.Missions), ct);

        // 8. ScSyncAttr (CmdId: 150) & ScCharSyncStatus (CmdId: 87)
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            await SendPacketAsync(stream, CmdId.ScSyncAttr, ++serverSeqId, new ScSyncAttr
            {
                ObjId = id,
                AttrList = BuildAttributesForChar(interest, id)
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
        var factoryContext = BuildFactorySyncContext(interest);
        await SendPacketAsync(stream, CmdId.ScFactorySync, ++serverSeqId, interest.Inventory.BuildFactorySyncPacket(_tables), ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncContext, ++serverSeqId, factoryContext, ct);

        await SyncMiningFeedbackAsync(stream, interest, ct);
        ReconcileOwnedItemDiscovery(interest);
        ReconcilePrts(interest);

        // 10. ScSyncAllBitset (CmdId: 165)
        await SendPacketAsync(stream, CmdId.ScSyncAllBitset, ++serverSeqId, interest.Bitsets.BuildSyncPacket(), ct);

        // 11. ScSyncAllMail (CmdId: 400) — never emit duplicate ScNewMailNotify on login
        await SendPacketAsync(stream, CmdId.ScSyncAllMail, ++serverSeqId, interest.Mail.BuildSyncPacket(), ct);

        // 12. ScSyncAllRoleScene (CmdId: 20) & ScSceneMapMarkSync (CmdId: 44)
        await SendPacketAsync(stream, CmdId.ScSyncAllRoleScene, ++serverSeqId, new ScSyncAllRoleScene
        {
            SubmitEtherLevel = 1,
            SubmitEtherCount = 0,
            UnlockAreaInfo = BuildKnownSceneAreas(interest)
        }, ct);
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

    private ScSyncCharBagInfo BuildCharBagSyncPacket(SceneInterestManager interest, long now)
    {
        interest.EnsureCharProfilesAndTeams(_tables);
        var chars = new List<CharInfo>();
        for (int i = 0; i < interest.OwnedChars.Count; i++)
            chars.Add(CreateCharInfo((ulong)(i + 1), interest.OwnedChars[i], interest, now));

        var teams = new List<CharTeamInfo>(interest.Teams.Count);
        foreach (var t in interest.Teams)
        {
            var memberInfo = new Dictionary<ulong, CharTeamMemberInfo>();
            foreach (ulong id in t.CharTeam)
            {
                string? tpl = interest.GetCharTemplateByObjId(id);
                if (tpl == null) continue;
                var prof = interest.GetCharProfileByObjId(id);
                string skill = !string.IsNullOrEmpty(prof?.NormalSkill) ? prof.NormalSkill : _tables.GetNormalSkillId(tpl);
                memberInfo[id] = new CharTeamMemberInfo { NormalSkillId = skill };
            }
            teams.Add(new CharTeamInfo
            {
                TeamName = t.TeamName,
                CharTeam = [.. t.CharTeam],
                LeaderId = t.LeaderId,
                MemberInfo = memberInfo
            });
        }

        return new ScSyncCharBagInfo
        {
            CharInfo = chars,
            TeamInfo = teams,
            CurrTeamIndex = interest.CurrTeamIndex,
            MaxCharTeamMemberCount = 4
        };
    }

    private CharInfo CreateCharInfo(ulong objId, string templateId, SceneInterestManager interest, long now)
    {
        var prof = interest.GetCharProfileByObjId(objId);
        string normalSkill = !string.IsNullOrEmpty(prof?.NormalSkill) ? prof.NormalSkill : _tables.GetNormalSkillId(templateId);
        var st = interest.CharStates.TryGetValue(objId, out var cur) ? cur : (Hp: prof?.Hp ?? 1500.0, Sp: prof?.UltimateSp ?? 0.0f, IsDead: prof?.IsDead ?? false);

        var levelInfos = new List<SkillLevelInfo>();
        var bundles = _tables.GetCharSkills(templateId);
        if (bundles.Count > 0)
        {
            foreach (var bundle in bundles)
            {
                var first = bundle.Entries.FirstOrDefault();
                if (first == null) continue;
                int lv = prof != null && prof.SkillLevels.TryGetValue(first.SkillId, out int savedLv) ? savedLv : 1;
                int maxLv = bundle.Entries.Max(e => e.Level);
                var matched = bundle.Entries.FirstOrDefault(e => e.Level == lv) ?? first;
                levelInfos.Add(new SkillLevelInfo
                {
                    SkillId = matched.SkillId,
                    SkillLevel = matched.Level,
                    SkillMaxLevel = Math.Max(1, maxLv)
                });
            }
        }
        else
        {
            levelInfos.Add(new SkillLevelInfo { SkillId = $"{templateId}_disp_attack", SkillLevel = 1, SkillMaxLevel = 10 });
            levelInfos.Add(new SkillLevelInfo { SkillId = normalSkill, SkillLevel = 1, SkillMaxLevel = 10 });
        }

        return new CharInfo
        {
            ObjId = objId,
            TemplateId = templateId,
            Level = prof?.Level ?? 1,
            Exp = prof?.Exp ?? 0,
            FinishBreakStage = prof?.BreakStage ?? 0,
            EquipCol = interest.Inventory.GetEquippedCols(objId),
            EquipSuit = interest.Inventory.ComputeSuitInfo(objId, _tables),
            NormalSkill = normalSkill,
            IsDead = st.IsDead,
            WeaponId = interest.Inventory.GetEquippedWeaponId(objId),
            OwnTime = prof?.OwnTime > 0 ? prof.OwnTime : now,
            BattleInfo = new BattleInfo { Hp = st.Hp, UltimateSp = st.Sp },
            SkillInfo = new SkillInfo
            {
                NormalSkill = normalSkill,
                LevelInfo = levelInfos
            }
        };
    }
}
