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

        var worldSave = Data.PlayerSaveManager.LoadWorld(req.Uid);
        var invSave = Data.PlayerSaveManager.LoadInventory(req.Uid);
        interest.LoadSaves(req.Uid, worldSave, invSave);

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
            Level = 1,
            Exp = 0,
            ServerTime = now,
            ServerTimeZone = 0
        }, ct);

        // 2. ScSyncWallet (CmdId: 70)
        await SendPacketAsync(stream, CmdId.ScSyncWallet, ++serverSeqId, new ScSyncWallet
        {
            MoneyList =
            [
                new MoneyInfo { Id = "item_gold", Amount = 999999 },
                new MoneyInfo { Id = "item_diamond", Amount = 99999 }
            ]
        }, ct);

        // 3. ScItemBagSync (CmdId: 100)
        await SendPacketAsync(stream, CmdId.ScItemBagSync, ++serverSeqId, new ScItemBagSync
        {
            Depot = new Dictionary<int, ScdItemDepot>
            {
                [1] = new ScdItemDepot(),
                [2] = new ScdItemDepot(),
                [3] = new ScdItemDepot(),
                [4] = new ScdItemDepot { StackableItems = new Dictionary<string, long>(interest.StackableItems) },
                [5] = new ScdItemDepot()
            },
            Bag = new ScdItemBag { GridLimit = 30 }
        }, ct);

        // 4. ScSyncCharBagInfo (CmdId: 60)
        var chars = new List<CharInfo>
        {
            CreateCharInfo(1, "chr_0013_aglina", now),
            CreateCharInfo(2, "chr_0004_pelica", now),
            CreateCharInfo(3, "chr_0005_chen", now),
            CreateCharInfo(4, "chr_0006_wolfgd", now)
        };

        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, ++serverSeqId, new ScSyncCharBagInfo
        {
            CharInfo = chars,
            TeamInfo =
            [
                new CharTeamInfo
                {
                    TeamName = "Squad 1",
                    CharTeam = [1, 2, 3, 4],
                    LeaderId = 1,
                    MemberInfo = new Dictionary<ulong, CharTeamMemberInfo>
                    {
                        [1] = new CharTeamMemberInfo { NormalSkillId = "chr_0013_aglina_normal_skill" },
                        [2] = new CharTeamMemberInfo { NormalSkillId = "chr_0004_pelica_normal_skill" },
                        [3] = new CharTeamMemberInfo { NormalSkillId = "chr_0005_chen_normal_skill" },
                        [4] = new CharTeamMemberInfo { NormalSkillId = "chr_0006_wolfgd_normal_skill" }
                    }
                },
                new CharTeamInfo { TeamName = "Team 2", CharTeam = [], LeaderId = 0 },
                new CharTeamInfo { TeamName = "Team 3", CharTeam = [], LeaderId = 0 },
                new CharTeamInfo { TeamName = "Team 4", CharTeam = [], LeaderId = 0 },
                new CharTeamInfo { TeamName = "Team 5", CharTeam = [], LeaderId = 0 }
            ],
            CurrTeamIndex = 0,
            MaxCharTeamMemberCount = 4
        }, ct);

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
        await SendPacketAsync(stream, CmdId.ScSyncAllGuide, ++serverSeqId, new ScSyncAllGuide(), ct);

        // 7. ScSyncAllMission (CmdId: 110)
        await SendPacketAsync(stream, CmdId.ScSyncAllMission, ++serverSeqId, new ScSyncAllMission
        {
            TrackMissionId = "mission_mai_e0m1",
            Missions = new Dictionary<string, Mission>
            {
                ["mission_mai_e0m1"] = new Mission
                {
                    MissionId = "mission_mai_e0m1",
                    MissionState = 1,
                    SucceedId = 0
                }
            },
            CurQuests = new Dictionary<string, Quest>
            {
                ["mission_mai_e0m1_q#2"] = new Quest
                {
                    QuestId = "mission_mai_e0m1_q#2",
                    QuestState = 2,
                    QuestObjectives =
                    [
                        new QuestObjective { ConditionId = "obj_timeline_over", IsComplete = false }
                    ]
                }
            }
        }, ct);

        // 8. ScSyncAttr (CmdId: 150) & ScCharSyncStatus (CmdId: 87)
        for (ulong id = 1; id <= 4; id++)
        {
            await SendPacketAsync(stream, CmdId.ScSyncAttr, ++serverSeqId, new ScSyncAttr
            {
                ObjId = id,
                AttrList = CreateDefaultAttributes()
            }, ct);

            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, ++serverSeqId, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = 0.0f }
            }, ct);
        }

        // 9. ScFactorySyncContext (CmdId: 201)
        await SendPacketAsync(stream, CmdId.ScFactorySyncContext, ++serverSeqId, BuildFactorySyncContext(), ct);

        // 10. ScSyncAllBitset (CmdId: 165)
        var bitsets = new ScSyncAllBitset();
        for (int b = 1; b <= 19; b++)
        {
            bitsets.Bitset.Add(new BitsetData { Type = b, Value = [0] });
        }
        await SendPacketAsync(stream, CmdId.ScSyncAllBitset, ++serverSeqId, bitsets, ct);

        // 11. ScSyncAllMail (CmdId: 400) — empty list to avoid MailSystem key collision
        await SendPacketAsync(stream, CmdId.ScSyncAllMail, ++serverSeqId, new ScSyncAllMail(), ct);

        // 12. ScSyncAllRoleScene (CmdId: 20)
        await SendPacketAsync(stream, CmdId.ScSyncAllRoleScene, ++serverSeqId, new ScSyncAllRoleScene
        {
            SubmitEtherLevel = 1,
            SubmitEtherCount = 0,
            UnlockAreaInfo = [new AreaUnlockInfo { SceneId = "map01_lv001", UnlockAreaId = ["areaId101"] }]
        }, ct);

        // 13. ScEnterSceneNotify (CmdId: 24)
        await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, ++serverSeqId, new ScEnterSceneNotify
        {
            RoleId = 1,
            SceneName = interest.CurrentScene,
            SceneId = 21,
            Position = interest.Position
        }, ct);

        OnLog?.Invoke("SUCCESS", "LoginSequence", $"Login sequence dispatched successfully! Sent ScEnterSceneNotify for '{interest.CurrentScene}'.");
    }

    private static ScFactorySyncContext BuildFactorySyncContext() => new()
    {
        Tms = 0,
        CurrentRegion = "test01",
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
                    }
                ],
                Scenes =
                [
                    new ScdFactorySyncScene
                    {
                        Name = "map01_lv001",
                        Level = 1,
                        MainMesh = [new ScdFactoryRectInt { X = 17, Y = -36, W = 36, H = 36 }],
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

    private static CharInfo CreateCharInfo(ulong objId, string templateId, long now)
    {
        string normalSkill = $"{templateId}_normal_skill";
        return new CharInfo
        {
            ObjId = objId,
            TemplateId = templateId,
            Level = 1,
            Exp = 0,
            FinishBreakStage = 0,
            EquipCol = new Dictionary<int, ulong>(),
            EquipSuit = new Dictionary<string, int>(),
            NormalSkill = normalSkill,
            IsDead = false,
            WeaponId = 0,
            OwnTime = now,
            BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = 0.0f },
            SkillInfo = new SkillInfo
            {
                NormalSkill = normalSkill,
                LevelInfo =
                [
                    new SkillLevelInfo { SkillId = $"{templateId}_disp_attack", SkillLevel = 1, SkillMaxLevel = 10 },
                    new SkillLevelInfo { SkillId = normalSkill, SkillLevel = 1, SkillMaxLevel = 10 }
                ]
            }
        };
    }
}
