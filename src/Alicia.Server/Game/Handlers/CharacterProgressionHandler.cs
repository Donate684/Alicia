using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles character leveling, breakthrough, skill upgrades, and character packet/attribute projection.
/// </summary>
public sealed class CharacterProgressionHandler(IServerTransport transport)
{
    private readonly IServerTransport _transport = transport;

    public async Task HandleCharLevelUpAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsCharLevelUp>(new MemoryStream(bodyBuf));
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof == null || tpl == null)
        {
            await ctx.SendAsync(CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId });
            return;
        }

        int maxLevel = tables.GetCharMaxLevel(tpl, prof.BreakStage);
        if (prof.Level >= maxLevel)
        {
            await ctx.SendAsync(CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId });
            return;
        }

        var expTable = tables.CharacterConst.LevelUpExp;
        long cumAtCur = CumulativeExp(expTable, prof.Level);
        long totalExpGained = 0;
        var consumed = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var requested = new Dictionary<string, long>(StringComparer.Ordinal);
        var stages = tables.CharacterConst.BreakData;
        bool valid = req.Items.Count > 0 && prof.BreakStage >= 0 && prof.BreakStage < stages.Count;
        foreach (var item in req.Items)
        {
            if (!valid || item.ResCount < 0 || !stages[prof.BreakStage].AvailableExpItems.Contains(item.ResId) ||
                !tables.CharExpItems.TryGetValue(item.ResId, out long expPerUnit) || expPerUnit <= 0)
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
            var costs = tables.CharacterConst.LevelUpGold;
            if (level - 1 >= costs.Count || costs[level - 1] < 0) { valid = false; break; }
            goldCost += costs[level - 1];
        }
        valid &= goldCost <= interest.Wallet.Gold;
        if (!valid)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "invalid level-up materials, stage or insufficient resources");
            await ctx.SendAsync(CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId });
            return;
        }

        var beforeInv = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        long beforeGold = interest.Wallet.Gold;
        int beforeLevel = prof.Level;
        int beforeExp = prof.Exp;
        double beforeHp = prof.Hp;
        bool hadState = interest.CharStates.TryGetValue(req.CharObjId, out var beforeState);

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
            if (tables.GetCharStats(tpl, prof.Level, prof.BreakStage) is { } stats)
            {
                prof.Hp = stats.Hp;
                float sp = interest.CharStates.TryGetValue(req.CharObjId, out var st) ? st.Sp : prof.UltimateSp;
                interest.CharStates[req.CharObjId] = (prof.Hp, sp, prof.IsDead);
            }

            if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
            {
                World = interest.ExportWorldSave(),
                Inventory = interest.ExportInventorySave(),
                Wallet = goldCost > 0 ? interest.Wallet : null
            }))
            {
                interest.Inventory.LoadFromSave(beforeInv, tables);
                interest.Wallet.Gold = beforeGold;
                prof.Level = beforeLevel;
                prof.Exp = beforeExp;
                prof.Hp = beforeHp;
                if (hadState) interest.CharStates[req.CharObjId] = beforeState;
                else interest.CharStates.Remove(req.CharObjId);
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "character level-up could not be persisted");
                await ctx.SendAsync(CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId });
                return;
            }

            await ctx.NotifyAsync(CmdId.ScSyncAttr, new ScSyncAttr
            {
                ObjId = req.CharObjId,
                AttrList = BuildAttributesForChar(interest, req.CharObjId)
            });

            await ctx.NotifyAsync(CmdId.ScCharSyncLevelExp, new ScCharSyncLevelExp
            {
                CharObjId = req.CharObjId,
                Level = prof.Level,
                Exp = prof.Exp
            });

            if (consumed.Count > 0)
                await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, interest.Inventory.BuildSyncModifyPacket(stackables: consumed));

            if (goldCost > 0)
            {
                await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet
                {
                    MoneyList = [new MoneyInfo { Id = "item_gold", Amount = interest.Wallet.Gold }]
                });
            }
            ctx.Log("INFO", "Char", $"CharLevelUp objId={req.CharObjId} ({tpl}) -> Lv.{prof.Level} (exp={prof.Exp}).");
        }

        await ctx.SendAsync(CmdId.ScCharLevelUp, head.UpSeqId, new ScCharLevelUp { CharObjId = req.CharObjId });
    }

    public async Task HandleCharBreakAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsCharBreak>(new MemoryStream(bodyBuf));
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof == null || tpl == null)
        {
            await ctx.SendAsync(CmdId.ScCharBreak, head.UpSeqId, new ScCharBreak { CharObjId = req.CharObjId, Stage = 0 });
            return;
        }

        if (req.Stage == prof.BreakStage)
        {
            int beforeBreak = prof.BreakStage;
            double beforeHp = prof.Hp;
            bool hadState = interest.CharStates.TryGetValue(req.CharObjId, out var beforeState);
            prof.BreakStage += 1;
            if (tables.GetCharStats(tpl, prof.Level, prof.BreakStage) is { } stats)
            {
                prof.Hp = stats.Hp;
                float sp = interest.CharStates.TryGetValue(req.CharObjId, out var st) ? st.Sp : prof.UltimateSp;
                interest.CharStates[req.CharObjId] = (prof.Hp, sp, prof.IsDead);
            }
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
            {
                prof.BreakStage = beforeBreak;
                prof.Hp = beforeHp;
                if (hadState) interest.CharStates[req.CharObjId] = beforeState;
                else interest.CharStates.Remove(req.CharObjId);
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "character breakthrough could not be persisted");
            }
            else
            {
                await ctx.NotifyAsync(CmdId.ScSyncAttr, new ScSyncAttr
                {
                    ObjId = req.CharObjId,
                    AttrList = BuildAttributesForChar(interest, req.CharObjId)
                });
                ctx.Log("INFO", "Char", $"CharBreak objId={req.CharObjId} ({tpl}) -> stage {prof.BreakStage}.");
            }
        }

        await ctx.SendAsync(CmdId.ScCharBreak, head.UpSeqId, new ScCharBreak
        {
            CharObjId = req.CharObjId,
            Stage = prof.BreakStage
        });
    }

    public async Task HandleCharSetNormalSkillAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsCharSetNormalSkill>(new MemoryStream(bodyBuf));
        var prof = interest.GetCharProfileByObjId(req.CharObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.CharObjId);

        if (prof != null && tpl != null && tables.GetCharSkills(tpl).Count > 0 && !tables.SkillExists(tpl, req.NormalSkillId))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "skill id does not belong to this character");
            await ctx.SendAsync(CmdId.ScCharSetNormalSkill, head.UpSeqId, new ScCharSetNormalSkill
            {
                CharObjId = req.CharObjId,
                NormalSkillId = string.Empty
            });
            return;
        }

        string replySkillId = req.NormalSkillId;
        if (prof != null)
        {
            string prevSkill = prof.NormalSkill;
            bool hadSkillLv = prof.SkillLevels.TryGetValue(req.NormalSkillId, out int prevSkillLv);
            prof.NormalSkill = req.NormalSkillId;
            if (!hadSkillLv)
                prof.SkillLevels[req.NormalSkillId] = 1;
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
            {
                prof.NormalSkill = prevSkill;
                if (!hadSkillLv) prof.SkillLevels.Remove(req.NormalSkillId);
                else prof.SkillLevels[req.NormalSkillId] = prevSkillLv;
                replySkillId = prevSkill;
            }
        }

        await ctx.SendAsync(CmdId.ScCharSetNormalSkill, head.UpSeqId, new ScCharSetNormalSkill
        {
            CharObjId = req.CharObjId,
            NormalSkillId = replySkillId
        });
    }

    public async Task HandleCharSetTeamSkillAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsCharSetTeamSkill>(new MemoryStream(bodyBuf));
        var prof = interest.GetCharProfileByObjId(req.ObjId);
        string? tpl = interest.GetCharTemplateByObjId(req.ObjId);

        if (prof != null && tpl != null && tables.GetCharSkills(tpl).Count > 0 && !tables.SkillExists(tpl, req.NormalSkillId))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "skill id does not belong to this character");
            await ctx.SendAsync(CmdId.ScCharSetTeamSkill, head.UpSeqId, new ScCharSetTeamSkill
            {
                ObjId = req.ObjId,
                TeamIdx = req.TeamIdx,
                NormalSkillId = string.Empty
            });
            return;
        }

        if (prof != null && !prof.SkillLevels.ContainsKey(req.NormalSkillId))
        {
            prof.SkillLevels[req.NormalSkillId] = 1;
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
                prof.SkillLevels.Remove(req.NormalSkillId);
        }

        await ctx.SendAsync(CmdId.ScCharSetTeamSkill, head.UpSeqId, new ScCharSetTeamSkill
        {
            ObjId = req.ObjId,
            TeamIdx = req.TeamIdx,
            NormalSkillId = req.NormalSkillId
        });
    }

    public List<AttrInfo> BuildAttributesForChar(SceneInterestManager interest, ulong objId)
    {
        string? tpl = interest.GetCharTemplateByObjId(objId);
        var prof = interest.GetCharProfileByObjId(objId);
        var a = tpl != null ? _transport.Tables.GetCharStats(tpl, prof?.Level ?? 1, prof?.BreakStage ?? 0) : null;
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

    public static List<AttrInfo> CreateDefaultAttributes() =>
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

    public ScSyncCharBagInfo BuildCharBagSyncPacket(SceneInterestManager interest, long now)
    {
        interest.EnsureCharProfilesAndTeams(_transport.Tables);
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
                string skill = !string.IsNullOrEmpty(prof?.NormalSkill) ? prof.NormalSkill : _transport.Tables.GetNormalSkillId(tpl);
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

    public CharInfo CreateCharInfo(ulong objId, string templateId, SceneInterestManager interest, long now)
    {
        var tables = _transport.Tables;
        var prof = interest.GetCharProfileByObjId(objId);
        string normalSkill = !string.IsNullOrEmpty(prof?.NormalSkill) ? prof.NormalSkill : tables.GetNormalSkillId(templateId);
        var st = interest.CharStates.TryGetValue(objId, out var cur) ? cur : (Hp: prof?.Hp ?? 1500.0, Sp: prof?.UltimateSp ?? 0.0f, IsDead: prof?.IsDead ?? false);

        var levelInfos = new List<SkillLevelInfo>();
        var bundles = tables.GetCharSkills(templateId);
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
            EquipSuit = interest.Inventory.ComputeSuitInfo(objId, tables),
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
