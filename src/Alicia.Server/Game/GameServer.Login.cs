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
    private async Task HandleLoginAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsLogin>(bodyMs);
        OnLog?.Invoke("SUCCESS", "Login", $"Player login request: UID='{req.Uid}', Ver='{req.ClientVersion}'");

        var worldSave = Data.PlayerSaveManager.LoadWorld(req.Uid, out bool isNewPlayer);
        var invSave = Data.PlayerSaveManager.LoadInventory(req.Uid);
        var missionsSave = Data.PlayerSaveManager.LoadMissions(req.Uid);
        var scriptsSave = Data.PlayerSaveManager.LoadLevelScripts(req.Uid);
        var walletSave = Data.PlayerSaveManager.LoadWallet(req.Uid);
        var bitsetsSave = Data.PlayerSaveManager.LoadBitsets(req.Uid);
        var mailSave = Data.PlayerSaveManager.LoadMail(req.Uid);
        interest.LoadSaves(req.Uid, worldSave, invSave, missionsSave, scriptsSave, _tables, walletSave, bitsetsSave, mailSave);
        interest.IsAuthenticated = true;

        // Recover saves stuck on post-FMV void-fall step (e0m1_q#17 in map01_dg003) -> transition cleanly to East Passage (map01_dg001)
        if (string.Equals(interest.CurrentScene, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            var res = interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#17", _tables.Missions, null);
            if (res.NewlyAcceptedMissions.FirstOrDefault() is { MissionId: { } nextMissionId, SceneId: { } nextScene } &&
                !string.IsNullOrEmpty(nextScene))
            {
                ulong nextSceneId = _tables.GetSceneId(nextScene);
                var (pos, rot, team) = GetMissionSpawnConfig(nextScene, nextMissionId);
                interest.TransitionToScene(nextScene, nextSceneId, pos, rot, team);
                Data.PlayerSaveManager.SaveWorld(req.Uid, interest.ExportWorldSave());
                Data.PlayerSaveManager.SaveMissions(req.Uid, interest.Missions.ExportSave());
                Data.PlayerSaveManager.SaveLevelScripts(req.Uid, interest.LevelScripts.ExportSave());
                OnLog?.Invoke("INFO", "Mission", $"Recovered prologue tower save '{req.Uid}' directly into '{nextScene}' ({nextMissionId}).");
            }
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

    private async Task SendLoginSequenceAsync(NetworkStream stream, string uid, SceneInterestManager interest, CancellationToken ct)
    {
        ulong serverSeqId = 2000;
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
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

        // 3. ScItemBagSync (CmdId: 100) + QuickBar (CmdId: 103)
        await SendPacketAsync(stream, CmdId.ScItemBagSync, ++serverSeqId, interest.Inventory.BuildFullBagSync(_tables), ct);
        await SendPacketAsync(stream, CmdId.ScItemBagSyncQuickBar, ++serverSeqId, interest.Inventory.BuildSyncQuickBar(), ct);

        // 4. ScSyncCharBagInfo (CmdId: 60)
        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, ++serverSeqId, BuildCharBagSyncPacket(interest, now), ct);

        // 5. ScSyncAllUnlock (CmdId: 160)
        await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, ++serverSeqId, new ScSyncAllUnlock
        {
            UnlockSystems =
            [
                0, 1, 2, 3, 4, 51, 52, 53, 54, 55, 56, 57, 58, 59,
                101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114,
                201, 202, 203, 251, 252, 301, 302, 303
            ]
        }, ct);

        // 6. ScSyncAllGuide (CmdId: 140)
        await SendPacketAsync(stream, CmdId.ScSyncAllGuide, ++serverSeqId, interest.Missions.BuildSyncGuidePacket(), ct);

        // 7. ScSyncAllMission (CmdId: 110)
        await SendPacketAsync(stream, CmdId.ScSyncAllMission, ++serverSeqId, interest.Missions.BuildSyncMissionPacket(), ct);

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
        await SendPacketAsync(stream, CmdId.ScFactorySync, ++serverSeqId, interest.Inventory.BuildFactorySyncPacket(_tables), ct);
        await SendPacketAsync(stream, CmdId.ScFactorySyncContext, ++serverSeqId, BuildFactorySyncContext(interest), ct);

        // 10. ScSyncAllBitset (CmdId: 165)
        await SendPacketAsync(stream, CmdId.ScSyncAllBitset, ++serverSeqId, interest.Bitsets.BuildSyncPacket(), ct);

        // 11. ScSyncAllMail (CmdId: 400) — never emit duplicate ScNewMailNotify on login
        await SendPacketAsync(stream, CmdId.ScSyncAllMail, ++serverSeqId, interest.Mail.BuildSyncPacket(), ct);

        // 12. ScSyncAllRoleScene (CmdId: 20) & ScSceneMapMarkSync (CmdId: 44)
        await SendPacketAsync(stream, CmdId.ScSyncAllRoleScene, ++serverSeqId, new ScSyncAllRoleScene
        {
            SubmitEtherLevel = 1,
            SubmitEtherCount = 0,
            UnlockAreaInfo = [new AreaUnlockInfo { SceneId = "map01_lv001", UnlockAreaId = ["areaId101"] }]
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

    private static ScFactorySyncContext BuildFactorySyncContext(SceneInterestManager interest) => new()
    {
        Tms = 0,
        CurrentRegion = "test01",
        Quickbars = interest.Inventory.BuildFactoryQuickbars(),
        Regions =
        [
            new ScdFactorySyncRegion
            {
                Name = "test01",
                Blackboard = new ScdFactorySyncBlackboard
                {
                    InventoryNodeId = 1,
                    Power = new ScdFactorySyncBlackboardPower
                    {
                        PowerCost = 0,
                        PowerGen = 100,
                        PowerSaveMax = 100000,
                        PowerSaveCurrent = 100000,
                        IsStopByPower = false
                    }
                },
                Nodes =
                [
                    new ScdFactorySyncNode
                    {
                        NodeId = 1,
                        NodeType = 1,
                        TemplateId = "sp_hub_1",
                        Transform = new ScdFactorySyncTransform
                        {
                            Position = new ScdFactoryVector2Int(0, 0),
                            Direction = 0,
                            Mesh = new ScdFactorySyncMesh
                            {
                                MeshType = 0,
                                Points =
                                [
                                    new ScdFactoryVector2Int(0, 0),
                                    new ScdFactoryVector2Int(9, 0),
                                    new ScdFactoryVector2Int(9, 9),
                                    new ScdFactoryVector2Int(0, 9)
                                ]
                            },
                            SceneName = "test01",
                            WorldPosition = new Vector(480.0f, 107.11f, 217.83f),
                            WorldRotation = new Vector(0.0f, 60.0f, 0.0f),
                            BcPortIn = new ScdFactorySubPort { Position = new ScdFactoryVector2Int(1, 8), Direction = 2 },
                            BcPortOut = new ScdFactorySubPort { Position = new ScdFactoryVector2Int(8, 1), Direction = 1 }
                        },
                        IsDeactive = false
                    },
                    .. interest.Inventory.FactoryNodes.Select(BuildSyncNode)
                ],
                Scenes =
                [
                    new ScdFactorySyncScene
                    {
                        Name = "map01_lv001",
                        Level = 1,
                        MainMesh = [new ScdFactoryRectInt { X = 17, Y = -36, W = 36, H = 36 }],
                        Connections =
                        [
                            .. interest.Inventory.FactoryConnections
                                .Where(c => string.IsNullOrEmpty(c.SceneName) || string.Equals(c.SceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase))
                                .Select(BuildSyncConnection)
                        ],
                        Bandwidth = new ScdFactorySyncSceneBandwidth
                        {
                            Current = 0,
                            Max = 1000000,
                            SpCurrent = 0,
                            SpMax = 1000000
                        }
                    }
                ]
            }
        ]
    };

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
