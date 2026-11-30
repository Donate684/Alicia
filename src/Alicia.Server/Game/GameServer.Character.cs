using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SendErrorCodeAsync(Stream stream, ErrCode code, string details, CancellationToken ct)
    {
        await SendPacketAsync(stream, CmdId.ScNtfErrorCode, Interlocked.Increment(ref _serverNotifySeqId), new ScNtfErrorCode
        {
            ErrorCode = (int)code,
            Details = details
        }, ct);
    }

    private async Task HandleCharLevelUpAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharLevelUp>(ms);
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof == null || tpl == null)
        {
            await SendPacketAsync(stream, CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId }, ct);
            return;
        }

        int maxLevel = _tables.GetCharMaxLevel(tpl, prof.BreakStage, prof.Level);
        if (prof.Level >= maxLevel)
        {
            await SendPacketAsync(stream, CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId }, ct);
            return;
        }

        var expTable = _tables.CharacterConst.LevelUpExp;
        long cumAtCur = CumulativeExp(expTable, prof.Level);
        long totalExpGained = 0;
        var consumed = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var requested = new Dictionary<string, long>(StringComparer.Ordinal);
        var stages = _tables.CharacterConst.BreakData;
        bool valid = req.Items.Count > 0 && prof.BreakStage >= 0 && prof.BreakStage < stages.Count;
        foreach (var item in req.Items)
        {
            if (!valid || item.ResCount < 0 || !stages[prof.BreakStage].AvailableExpItems.Contains(item.ResId) ||
                !_tables.CharExpItems.TryGetValue(item.ResId, out long expPerUnit) || expPerUnit <= 0)
            {
                valid = false;
                break;
            }
            // TAlpha Auto Fill includes unselected cards with omitted count (=0).
            // Validate their identity/stage above, but do not consume or index them.
            if (item.ResCount == 0) continue;
            long count = requested.GetValueOrDefault(item.ResId);
            if (count > long.MaxValue - item.ResCount || expPerUnit > (long.MaxValue - totalExpGained) / item.ResCount)
            { valid = false; break; }
            requested[item.ResId] = count + item.ResCount;
            totalExpGained += expPerUnit * item.ResCount;
        }

        // Validate the complete transaction before consuming anything. Valuable
        // experience cards are counted only in their original SpecialItem depot.
        valid &= requested.Count > 0 && requested.All(p => interest.Inventory.SpecialItems.GetValueOrDefault(p.Key) >= p.Value);
        long existingExp = cumAtCur + prof.Exp;
        valid &= existingExp >= 0 && totalExpGained <= long.MaxValue - existingExp;
        (int plannedLevel, int plannedExp) = valid
            ? CalculateLevelFromTotalExp(expTable, prof.Level, existingExp + totalExpGained, maxLevel)
            : (prof.Level, prof.Exp);
        long goldCost = 0;
        for (int level = prof.Level; valid && level < plannedLevel; level++)
        {
            var costs = _tables.CharacterConst.LevelUpGold;
            if (level - 1 >= costs.Count || costs[level - 1] < 0) { valid = false; break; }
            goldCost += costs[level - 1];
        }
        valid &= goldCost <= interest.Wallet.Gold;
        if (!valid)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "invalid level-up materials, stage or insufficient resources", ct);
            await SendPacketAsync(stream, CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId }, ct);
            return;
        }
        foreach (var (id, count) in requested)
        {
            long remaining = interest.Inventory.SpecialItems[id] - count;
            if (remaining == 0) interest.Inventory.SpecialItems.Remove(id); else interest.Inventory.SpecialItems[id] = remaining;
            if (!consumed.TryGetValue(ItemDepotType.SpecialItem, out var map))
                consumed[ItemDepotType.SpecialItem] = map = new(StringComparer.Ordinal);
            map[id] = remaining;
        }
        interest.Wallet.Gold -= goldCost;

        if (totalExpGained > 0)
        {
            (int newLv, int remExp) = (plannedLevel, plannedExp);
            prof.Level = newLv;
            prof.Exp = newLv >= maxLevel ? 0 : remExp;
            if (_tables.GetCharStats(tpl, prof.Level, prof.BreakStage) is { } stats)
            {
                prof.Hp = stats.Hp;
                float sp = interest.CharStates.TryGetValue(req.CharObjId, out var st) ? st.Sp : prof.UltimateSp;
                interest.CharStates[req.CharObjId] = (prof.Hp, sp, prof.IsDead);
            }

            await SendPacketAsync(stream, CmdId.ScSyncAttr, Interlocked.Increment(ref _serverNotifySeqId), new ScSyncAttr
            {
                ObjId = req.CharObjId,
                AttrList = BuildAttributesForChar(interest, req.CharObjId)
            }, ct);

            await SendPacketAsync(stream, CmdId.ScCharSyncLevelExp, Interlocked.Increment(ref _serverNotifySeqId), new ScCharSyncLevelExp
            {
                CharObjId = req.CharObjId,
                Level = prof.Level,
                Exp = prof.Exp
            }, ct);

            if (consumed.Count > 0)
            {
                await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                    InventoryManager.BuildSyncModifyPacket(stackables: consumed), ct);
            }

            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            if (goldCost > 0)
            {
                await SendPacketAsync(stream, CmdId.ScSyncWallet, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScSyncWallet { MoneyList = [new MoneyInfo { Id = "item_gold", Amount = interest.Wallet.Gold }] }, ct);
                PlayerSaveManager.SaveWallet(interest.Uid, interest.Wallet);
            }
            OnLog?.Invoke("INFO", "Char", $"CharLevelUp objId={req.CharObjId} ({tpl}) -> Lv.{prof.Level} (exp={prof.Exp}).");
        }

        await SendPacketAsync(stream, CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId }, ct);
    }

    private async Task HandleCharBreakAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharBreak>(ms);
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof == null || tpl == null)
        {
            await SendPacketAsync(stream, CmdId.ScCharBreak, head.UpSeqId, new ScCharBreak { CharObjId = req.CharObjId, Stage = 0 }, ct);
            return;
        }

        if (req.Stage == prof.BreakStage)
        {
            prof.BreakStage += 1;
            if (_tables.GetCharStats(tpl, prof.Level, prof.BreakStage) is { } stats)
            {
                prof.Hp = stats.Hp;
                float sp = interest.CharStates.TryGetValue(req.CharObjId, out var st) ? st.Sp : prof.UltimateSp;
                interest.CharStates[req.CharObjId] = (prof.Hp, sp, prof.IsDead);
            }
            await SendPacketAsync(stream, CmdId.ScSyncAttr, Interlocked.Increment(ref _serverNotifySeqId), new ScSyncAttr
            {
                ObjId = req.CharObjId,
                AttrList = BuildAttributesForChar(interest, req.CharObjId)
            }, ct);
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            OnLog?.Invoke("INFO", "Char", $"CharBreak objId={req.CharObjId} ({tpl}) -> stage {prof.BreakStage}.");
        }

        await SendPacketAsync(stream, CmdId.ScCharBreak, head.UpSeqId, new ScCharBreak
        {
            CharObjId = req.CharObjId,
            Stage = prof.BreakStage
        }, ct);
    }

    private async Task HandleCharSetNormalSkillAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharSetNormalSkill>(ms);
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof != null && tpl != null && _tables.GetCharSkills(tpl).Count > 0 && !_tables.SkillExists(tpl, req.NormalSkillId))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "skill id does not belong to this character", ct);
            await SendPacketAsync(stream, CmdId.ScCharSetNormalSkill, head.UpSeqId, new ScCharSetNormalSkill
            {
                CharObjId = req.CharObjId,
                NormalSkillId = string.Empty
            }, ct);
            return;
        }

        if (prof != null)
        {
            prof.NormalSkill = req.NormalSkillId;
            if (!prof.SkillLevels.ContainsKey(req.NormalSkillId))
                prof.SkillLevels[req.NormalSkillId] = 1;
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }

        await SendPacketAsync(stream, CmdId.ScCharSetNormalSkill, head.UpSeqId, new ScCharSetNormalSkill
        {
            CharObjId = req.CharObjId,
            NormalSkillId = req.NormalSkillId
        }, ct);
    }

    private async Task HandleCharSkillLevelUpAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharSkillLevelUp>(ms);
        var prof = interest.GetCharProfileByObjId(req.ObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.ObjId);

        if (prof == null || tpl == null)
        {
            await SendPacketAsync(stream, CmdId.ScCharSkillLevelUp, head.UpSeqId, new ScCharSkillLevelUp { ObjId = req.ObjId }, ct);
            return;
        }

        int maxLv = _tables.GetSkillMaxLevel(tpl, req.SkillId);
        int cur = prof.SkillLevels.GetValueOrDefault(req.SkillId, 1);
        int next = Math.Min(cur + 1, Math.Max(1, maxLv));
        prof.SkillLevels[req.SkillId] = next;
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        await SendPacketAsync(stream, CmdId.ScCharSkillLevelUp, head.UpSeqId, new ScCharSkillLevelUp
        {
            ObjId = req.ObjId,
            LevelInfo = new SkillLevelInfo { SkillId = req.SkillId, SkillLevel = next, SkillMaxLevel = maxLv }
        }, ct);
    }

    private async Task HandleCharSetTeamSkillAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharSetTeamSkill>(ms);
        var prof = interest.GetCharProfileByObjId(req.ObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.ObjId);

        if (prof != null && tpl != null && _tables.GetCharSkills(tpl).Count > 0 && !_tables.SkillExists(tpl, req.NormalSkillId))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "skill id does not belong to this character", ct);
            await SendPacketAsync(stream, CmdId.ScCharSetTeamSkill, head.UpSeqId, new ScCharSetTeamSkill
            {
                ObjId = req.ObjId,
                TeamIdx = req.TeamIdx,
                NormalSkillId = string.Empty
            }, ct);
            return;
        }

        if (prof != null && !prof.SkillLevels.ContainsKey(req.NormalSkillId))
        {
            prof.SkillLevels[req.NormalSkillId] = 1;
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }

        await SendPacketAsync(stream, CmdId.ScCharSetTeamSkill, head.UpSeqId, new ScCharSetTeamSkill
        {
            ObjId = req.ObjId,
            TeamIdx = req.TeamIdx,
            NormalSkillId = req.NormalSkillId
        }, ct);
    }

    private async Task HandleCharBagSetTeamLeaderAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharBagSetTeamLeader>(ms);
        if (req.TeamIndex >= 0 && req.TeamIndex < interest.Teams.Count)
        {
            var team = interest.Teams[req.TeamIndex];
            if (team.CharTeam.Contains(req.LeaderId))
            {
                team.LeaderId = req.LeaderId;
                if (req.TeamIndex == interest.CurrTeamIndex)
                    interest.LeaderObjId = req.LeaderId;
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            }
        }
        await SendPacketAsync(stream, CmdId.ScCharBagSetTeamLeader, head.UpSeqId, new ScCharBagSetTeamLeader
        {
            TeamIndex = req.TeamIndex,
            LeaderId = req.LeaderId
        }, ct);
    }

    private async Task HandleCharBagSetCurrTeamIndexAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharBagSetCurrTeamIndex>(ms);
        if (req.CurrTeamIndex < 0 || req.CurrTeamIndex >= interest.Teams.Count)
        {
            await SendPacketAsync(stream, CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex { CurrTeamIndex = interest.CurrTeamIndex }, ct);
            return;
        }

        var oldIds = interest.Teams[interest.CurrTeamIndex].CharTeam.ToList();
        interest.CurrTeamIndex = req.CurrTeamIndex;
        interest.SyncActiveTeamFromTeams();
        var newIds = interest.Teams[interest.CurrTeamIndex].CharTeam.ToList();

        await SendPacketAsync(stream, CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex { CurrTeamIndex = req.CurrTeamIndex }, ct);
        await PushActiveTeamSceneSwapAsync(stream, interest, oldIds, newIds, ct);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    private async Task HandleCharBagSetTeamAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharBagSetTeam>(ms);

        if (req.TeamIndex < 0 || req.TeamIndex >= interest.Teams.Count)
        {
            await SendPacketAsync(stream, CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam { TeamIndex = req.TeamIndex }, ct);
            return;
        }

        foreach (ulong objId in req.CharTeam.Take(4))
        {
            if (objId != 0 && (int)objId - 1 >= interest.OwnedChars.Count)
            {
                await SendErrorCodeAsync(stream, ErrCode.ErrCharBagSetTeamFailed, $"objid {objId} is not owned by player", ct);
                await SendPacketAsync(stream, CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam
                {
                    TeamIndex = req.TeamIndex,
                    CharTeam = [.. interest.Teams[req.TeamIndex].CharTeam]
                }, ct);
                return;
            }
        }

        var team = interest.Teams[req.TeamIndex];
        var oldIds = team.CharTeam.ToList();
        var nextIds = req.CharTeam.Where(id => id != 0).Take(4).ToList();
        team.CharTeam = nextIds;
        if (!nextIds.Contains(team.LeaderId))
            team.LeaderId = nextIds.Count > 0 ? nextIds[0] : 0;

        bool isActive = req.TeamIndex == interest.CurrTeamIndex;
        if (isActive)
            interest.SyncActiveTeamFromTeams();

        await SendPacketAsync(stream, CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam
        {
            TeamIndex = req.TeamIndex,
            CharTeam = [.. req.CharTeam]
        }, ct);

        if (isActive)
            await PushActiveTeamSceneSwapAsync(stream, interest, oldIds, nextIds, ct);

        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    private async Task HandleCharBagSetTeamNameAsync(Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharBagSetTeamName>(ms);
        string sanitized = new string([.. req.TeamName.Where(c => !char.IsControl(c))]);
        if (sanitized.Length > 20) sanitized = sanitized[..20];

        if (req.TeamIndex >= 0 && req.TeamIndex < interest.Teams.Count)
        {
            interest.Teams[req.TeamIndex].TeamName = sanitized;
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }
        else
        {
            sanitized = string.Empty;
        }

        await SendPacketAsync(stream, CmdId.ScCharBagSetTeamName, head.UpSeqId, new ScCharBagSetTeamName
        {
            TeamIndex = req.TeamIndex,
            TeamName = sanitized
        }, ct);
    }

    private async Task PushActiveTeamSceneSwapAsync(Stream stream, SceneInterestManager interest, List<ulong> oldIds, List<ulong> newIds, CancellationToken ct)
    {
        var removed = oldIds.Where(id => !newIds.Contains(id)).Select(id => new LeaveObjectInfo { ObjType = 8, ObjId = id }).ToList();
        if (removed.Count > 0)
        {
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), new ScObjectLeaveView
            {
                SceneName = interest.CurrentScene,
                SceneId = interest.CurrentSceneId,
                ObjList = removed
            }, ct);
        }

        var sceneChars = CreateSceneCharacters(interest);
        await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), new ScObjectEnterView
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = sceneChars }
        }, ct);

        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, Interlocked.Increment(ref _serverNotifySeqId), new ScSelfSceneInfo
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = sceneChars },
            LastCampId = interest.LastCampId,
            UnlockArea = CurrentUnlockedAreas(interest),
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        }, ct);

        foreach (ulong id in newIds)
        {
            var st = interest.CharStates.TryGetValue(id, out var cur) ? cur : (Hp: 1500.0, Sp: 0.0f, IsDead: false);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, Interlocked.Increment(ref _serverNotifySeqId), new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = st.IsDead,
                BattleInfo = new BattleInfo { Hp = st.Hp, UltimateSp = st.Sp }
            }, ct);
        }
    }

    private List<AttrInfo> BuildAttributesForChar(SceneInterestManager interest, ulong objId)
    {
        string? tpl = interest.GetCharTemplateByObjId(objId);
        var prof = interest.GetCharProfileByObjId(objId);
        var a = tpl != null ? _tables.GetCharStats(tpl, prof?.Level ?? 1, prof?.BreakStage ?? 0) : null;
        if (a == null) return CreateDefaultAttributes();

        static AttrInfo A(AttributeType t, double v) => new() { AttrType = (int)t, BasicValue = v, Value = v };
        return
        [
            A(AttributeType.Level, a.Level),
            A(AttributeType.Hp, a.Hp),
            A(AttributeType.Atk, a.Atk),
            A(AttributeType.Def, a.Def),
            A(AttributeType.PhysicalResistance, a.PhysicalResistance),
            A(AttributeType.FireResistance, a.FireResistance),
            A(AttributeType.PulseResistance, a.PulseResistance),
            A(AttributeType.CrystResistance, a.CrystResistance),
            A(AttributeType.Weight, a.Weight),
            A(AttributeType.CriticalRate, a.CriticalRate),
            A(AttributeType.CriticalDamage, a.CriticalDamage),
            A(AttributeType.Hatred, a.Hatred),
            A(AttributeType.NormalAttackRange, a.NormalAttackRange),
            A(AttributeType.MoveSpeedMultiplier, 1.0),
            A(AttributeType.TurnRateMultiplier, 1.0),
            A(AttributeType.AttackRate, a.AttackRate),
            A(AttributeType.MaxUltimateSp, 100.0),
            A(AttributeType.MaxAp, 100.0),
            A(AttributeType.Pen, a.Pen),
            A(AttributeType.SpawnEnergyShardEfficiency, a.SpawnEnergyShardEfficiency)
        ];
    }

    private static long CumulativeExp(List<int> levelUpExp, int targetLevel)
    {
        long total = 0;
        for (int i = 0; i < targetLevel - 1 && i < levelUpExp.Count; i++)
        {
            if (levelUpExp[i] < 0) break;
            total += levelUpExp[i];
        }
        return total;
    }

    private static (int Level, int RemainingExp) CalculateLevelFromTotalExp(List<int> levelUpExp, int currentLevel, long newTotalExp, int maxLevel)
    {
        int lv = currentLevel;
        while (lv < maxLevel)
        {
            int idx = lv - 1;
            if (idx < 0 || idx >= levelUpExp.Count || levelUpExp[idx] < 0) break;
            if (newTotalExp >= CumulativeExp(levelUpExp, lv + 1)) lv++;
            else break;
        }
        long cumAtLv = CumulativeExp(levelUpExp, lv);
        return (lv, (int)Math.Max(0, newTotalExp - cumAtLv));
    }
}
