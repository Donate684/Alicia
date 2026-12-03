using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles squad formation/leader/team switching, story squad reward sync,
/// weapon leveling/gems, equipment slots, and new-item tag clearing.
/// </summary>
public sealed class SquadAndEquipmentHandler(
    IServerTransport transport,
    WorldMechanicsService worldMechanics,
    CharacterProgressionHandler charProgression)
{
    private readonly IServerTransport _transport = transport;
    private readonly WorldMechanicsService _worldMechanics = worldMechanics;
    private readonly CharacterProgressionHandler _charProgression = charProgression;

    // ── Squad & Team Management ──────────────────────────────────────────────

    public static async Task HandleCharBagSetTeamLeaderAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCharBagSetTeamLeader>(new MemoryStream(bodyBuf));
        ulong replyLeaderId = req.LeaderId;
        if (req.TeamIndex >= 0 && req.TeamIndex < interest.Teams.Count)
        {
            var team = interest.Teams[req.TeamIndex];
            if (team.CharTeam.Contains(req.LeaderId))
            {
                ulong prevTeamLeader = team.LeaderId;
                ulong prevLeaderObjId = interest.LeaderObjId;
                team.LeaderId = req.LeaderId;
                if (req.TeamIndex == interest.CurrTeamIndex)
                    interest.LeaderObjId = req.LeaderId;
                if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
                {
                    team.LeaderId = prevTeamLeader;
                    interest.LeaderObjId = prevLeaderObjId;
                    replyLeaderId = prevTeamLeader;
                }
            }
        }
        await ctx.SendAsync(CmdId.ScCharBagSetTeamLeader, head.UpSeqId, new ScCharBagSetTeamLeader
        {
            TeamIndex = req.TeamIndex,
            LeaderId = replyLeaderId
        });
    }

    public async Task HandleCharBagSetCurrTeamIndexAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCharBagSetCurrTeamIndex>(new MemoryStream(bodyBuf));
        if (req.CurrTeamIndex < 0 || req.CurrTeamIndex >= interest.Teams.Count)
        {
            await ctx.SendAsync(CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex { CurrTeamIndex = interest.CurrTeamIndex });
            return;
        }

        int prevTeamIndex = interest.CurrTeamIndex;
        var oldIds = interest.Teams[prevTeamIndex].CharTeam.ToList();
        interest.CurrTeamIndex = req.CurrTeamIndex;
        interest.SyncActiveTeamFromTeams();
        var newIds = interest.Teams[interest.CurrTeamIndex].CharTeam.ToList();

        if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            interest.CurrTeamIndex = prevTeamIndex;
            interest.SyncActiveTeamFromTeams();
            await ctx.SendAsync(CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex { CurrTeamIndex = prevTeamIndex });
            return;
        }

        await ctx.SendAsync(CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex { CurrTeamIndex = req.CurrTeamIndex });
        await PushActiveTeamSceneSwapAsync(ctx, oldIds, newIds);
    }

    public async Task HandleCharBagSetTeamAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCharBagSetTeam>(new MemoryStream(bodyBuf));

        if (req.TeamIndex < 0 || req.TeamIndex >= interest.Teams.Count)
        {
            await ctx.SendAsync(CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam { TeamIndex = req.TeamIndex });
            return;
        }

        foreach (ulong objId in req.CharTeam.Take(4))
        {
            if (objId != 0 && (int)objId - 1 >= interest.OwnedChars.Count)
            {
                await ctx.SendErrorAsync(ErrCode.ErrCharBagSetTeamFailed, $"objid {objId} is not owned by player");
                await ctx.SendAsync(CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam
                {
                    TeamIndex = req.TeamIndex,
                    CharTeam = [.. interest.Teams[req.TeamIndex].CharTeam]
                });
                return;
            }
        }

        var team = interest.Teams[req.TeamIndex];
        var oldIds = team.CharTeam.ToList();
        ulong oldLeader = team.LeaderId;
        var nextIds = req.CharTeam.Where(id => id != 0).Take(4).ToList();
        team.CharTeam = nextIds;
        if (!nextIds.Contains(team.LeaderId))
            team.LeaderId = nextIds.Count > 0 ? nextIds[0] : 0;

        bool isActive = req.TeamIndex == interest.CurrTeamIndex;
        if (isActive)
            interest.SyncActiveTeamFromTeams();

        if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            team.CharTeam = oldIds;
            team.LeaderId = oldLeader;
            if (isActive)
                interest.SyncActiveTeamFromTeams();
            await ctx.SendAsync(CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam
            {
                TeamIndex = req.TeamIndex,
                CharTeam = [.. oldIds]
            });
            return;
        }

        await ctx.SendAsync(CmdId.ScCharBagSetTeam, head.UpSeqId, new ScCharBagSetTeam
        {
            TeamIndex = req.TeamIndex,
            CharTeam = [.. req.CharTeam]
        });

        if (isActive)
            await PushActiveTeamSceneSwapAsync(ctx, oldIds, nextIds);
    }

    public static async Task HandleCharBagSetTeamNameAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCharBagSetTeamName>(new MemoryStream(bodyBuf));
        string sanitized = new string([.. req.TeamName.Where(c => !char.IsControl(c))]);
        if (sanitized.Length > 20) sanitized = sanitized[..20];

        if (req.TeamIndex >= 0 && req.TeamIndex < interest.Teams.Count)
        {
            string prevName = interest.Teams[req.TeamIndex].TeamName;
            interest.Teams[req.TeamIndex].TeamName = sanitized;
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
            {
                interest.Teams[req.TeamIndex].TeamName = prevName;
                sanitized = prevName;
            }
        }
        else
        {
            sanitized = string.Empty;
        }

        await ctx.SendAsync(CmdId.ScCharBagSetTeamName, head.UpSeqId, new ScCharBagSetTeamName
        {
            TeamIndex = req.TeamIndex,
            TeamName = sanitized
        });
    }

    private async Task PushActiveTeamSceneSwapAsync(SessionContext ctx, List<ulong> oldIds, List<ulong> newIds)
    {
        var interest = ctx.Interest;
        var removed = oldIds.Where(id => !newIds.Contains(id)).Select(id => new LeaveObjectInfo { ObjType = 8, ObjId = id }).ToList();
        if (removed.Count > 0)
        {
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, new ScObjectLeaveView
            {
                SceneName = interest.CurrentScene,
                SceneId = interest.CurrentSceneId,
                ObjList = removed
            });
        }

        var sceneChars = CreateSceneCharacters(interest);
        await ctx.NotifyAsync(CmdId.ScObjectEnterView, new ScObjectEnterView
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = sceneChars }
        });

        await ctx.NotifyAsync(CmdId.ScSelfSceneInfo, new ScSelfSceneInfo
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = sceneChars },
            LastCampId = interest.LastCampId,
            UnlockArea = _worldMechanics.CurrentUnlockedAreas(interest),
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        });

        foreach (ulong id in newIds)
        {
            var st = interest.CharStates.TryGetValue(id, out var cur) ? cur : (Hp: 1500.0, Sp: 0.0f, IsDead: false);
            await ctx.NotifyAsync(CmdId.ScCharSyncStatus, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = st.IsDead,
                BattleInfo = new BattleInfo { Hp = st.Hp, UltimateSp = st.Sp }
            });
        }
    }

    public async Task SendStorySquadChangesAsync(SessionContext ctx, int previousOwnedCount, IReadOnlySet<ulong> previousWeaponIds)
    {
        var interest = ctx.Interest;
        // Gear must exist on the client before the new CharInfo references its instance ID.
        var gear = interest.Inventory.BuildAddedWeaponSync(previousWeaponIds);
        if (gear.Depot.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, gear);

        long now = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        for (int index = previousOwnedCount; index < interest.OwnedChars.Count; index++)
        {
            await ctx.NotifyAsync(CmdId.ScCharBagAddChar, new ScCharBagAddChar
            {
                Character = _charProgression.CreateCharInfo((ulong)index + 1, interest.OwnedChars[index], interest, now)
            });
        }

        var team = interest.Teams[interest.CurrTeamIndex];
        await ctx.NotifyAsync(CmdId.ScCharBagSetTeam,
            new ScCharBagSetTeam { TeamIndex = interest.CurrTeamIndex, CharTeam = [.. team.CharTeam] });
        await ctx.NotifyAsync(CmdId.ScCharBagSetTeamLeader,
            new ScCharBagSetTeamLeader { TeamIndex = interest.CurrTeamIndex, LeaderId = team.LeaderId });
        await ctx.NotifyAsync(CmdId.ScCharBagSetCurrTeamIndex,
            new ScCharBagSetCurrTeamIndex { CurrTeamIndex = interest.CurrTeamIndex });
    }

    public static List<SceneCharacter> CreateSceneCharacters(SceneInterestManager interest)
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

    public static List<SceneCharacter> CreateSceneCharacters(List<string> teamChars, Vector spawnPos, Vector spawnRot)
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

    // ── Weapons, Equipment & Item Tags ───────────────────────────────────────

    private static bool TryCommitInventory(SceneInterestManager interest, InventorySaveState before, TableAssetsLoader tables)
    {
        if (PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
            return true;
        interest.Inventory.LoadFromSave(before, tables);
        return false;
    }

    public async Task HandleWeaponPutonAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsWeaponPuton>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var rsp = interest.Inventory.EquipWeapon(req.CharId, req.WeaponId)
            ?? new ScWeaponPuton { CharId = req.CharId, WeaponId = 0 };

        if (rsp.WeaponId != 0)
        {
            if (!TryCommitInventory(interest, before, _transport.Tables))
                rsp = new ScWeaponPuton { CharId = req.CharId, WeaponId = 0 };
            else
                ctx.Log("INFO", "Weapon", $"Equipped weapon inst={req.WeaponId} on char={req.CharId}.");
        }

        await ctx.SendAsync(CmdId.ScWeaponPuton, head.UpSeqId, rsp);
    }

    public async Task HandleWeaponAddExpAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsWeaponAddExp>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var (rsp, consumed, removedFodder) = interest.Inventory.AddWeaponExp(req.WeaponId, req.CostItemId2Count, req.CostWeaponIds, _transport.Tables);

        if (rsp != null && (consumed.Count > 0 || removedFodder.Count > 0))
        {
            if (!TryCommitInventory(interest, before, _transport.Tables))
            {
                await ctx.SendAsync(CmdId.ScWeaponAddExp, head.UpSeqId,
                    new ScWeaponAddExp { WeaponId = req.WeaponId, WeaponLv = 1 });
                return;
            }
            var delMap = removedFodder.Count > 0
                ? new Dictionary<ItemDepotType, List<ulong>> { [ItemDepotType.Weapon] = removedFodder }
                : null;
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                interest.Inventory.BuildSyncModifyPacket(stackables: consumed, deletedInsts: delMap));
        }

        await ctx.SendAsync(CmdId.ScWeaponAddExp, head.UpSeqId,
            rsp ?? new ScWeaponAddExp { WeaponId = req.WeaponId, WeaponLv = 1 });
    }

    public async Task HandleWeaponBreakthroughAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsWeaponBreakthrough>(new MemoryStream(bodyBuf));
        var beforeInv = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        long beforeGold = interest.Wallet.Gold;
        var (success, newLv, goldCost, consumed, error) = interest.Inventory.BreakthroughWeapon(req.WeaponId, interest.Wallet, _transport.Tables);

        if (!success)
        {
            if (error == "insufficient gold")
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "insufficient gold");
            await ctx.SendAsync(CmdId.ScWeaponBreakthrough, head.UpSeqId,
                new ScWeaponBreakthrough { WeaponId = req.WeaponId, BreakthroughLv = 0 });
            return;
        }

        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            Inventory = interest.ExportInventorySave(),
            Wallet = goldCost > 0 ? interest.Wallet : null
        }))
        {
            interest.Inventory.LoadFromSave(beforeInv, _transport.Tables);
            interest.Wallet.Gold = beforeGold;
            await ctx.SendAsync(CmdId.ScWeaponBreakthrough, head.UpSeqId,
                new ScWeaponBreakthrough { WeaponId = req.WeaponId, BreakthroughLv = 0 });
            return;
        }

        if (goldCost > 0)
        {
            await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet
            {
                MoneyList = [new MoneyInfo { Id = "item_gold", Amount = interest.Wallet.Gold }]
            });
        }

        if (consumed.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, interest.Inventory.BuildSyncModifyPacket(stackables: consumed));

        await ctx.SendAsync(CmdId.ScWeaponBreakthrough, head.UpSeqId,
            new ScWeaponBreakthrough { WeaponId = req.WeaponId, BreakthroughLv = newLv });
    }

    public async Task HandleWeaponAttachGemAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsWeaponAttachGem>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var rsp = interest.Inventory.AttachGem(req.WeaponId, req.GemId);
        if (rsp != null && !TryCommitInventory(interest, before, _transport.Tables))
            rsp = null;

        await ctx.SendAsync(CmdId.ScWeaponAttachGem, head.UpSeqId,
            rsp ?? new ScWeaponAttachGem { WeaponId = req.WeaponId });
    }

    public async Task HandleWeaponDetachGemAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsWeaponDetachGem>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var rsp = interest.Inventory.DetachGem(req.WeaponId);
        if (rsp != null && !TryCommitInventory(interest, before, _transport.Tables))
            rsp = null;

        await ctx.SendAsync(CmdId.ScWeaponDetachGem, head.UpSeqId,
            rsp ?? new ScWeaponDetachGem { WeaponId = req.WeaponId });
    }

    public async Task HandleEquipPutonAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsEquipPuton>(new MemoryStream(bodyBuf));
        var profile = interest.GetCharProfileByObjId(req.CharId);
        bool valid = profile != null && interest.Inventory.Equips.TryGetValue(req.EquipId, out var equip) &&
            tables.Equips.TryGetValue(equip.TemplateId, out var definition) &&
            tables.EquipTiers.TryGetValue(definition.TierId, out var tier) && profile.Level >= tier.MinWearLv;
        var before = valid ? Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave()) : null;
        var rsp = valid ? interest.Inventory.EquipGear(req.CharId, req.SlotId, req.EquipId, tables) : null;
        if (rsp == null)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "invalid gear, character, slot or required level");
            rsp = new ScEquipPuton { CharId = req.CharId, SlotId = req.SlotId, EquipId = 0 };
        }
        else if (rsp.EquipId != 0 && before != null && !TryCommitInventory(interest, before, tables))
        {
            rsp = new ScEquipPuton { CharId = req.CharId, SlotId = req.SlotId, EquipId = 0 };
        }

        await ctx.SendAsync(CmdId.ScEquipPuton, head.UpSeqId, rsp);
    }

    public async Task HandleEquipPutoffAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsEquipPutoff>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var rsp = interest.Inventory.UnequipGear(req.CharId, req.SlotId, _transport.Tables);
        if (!TryCommitInventory(interest, before, _transport.Tables))
            rsp = new ScEquipPutoff { CharId = req.CharId, SlotId = req.SlotId };

        await ctx.SendAsync(CmdId.ScEquipPutoff, head.UpSeqId, rsp);
    }

    public async Task HandleRemoveItemNewTagsAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsRemoveItemNewTags>(new MemoryStream(bodyBuf));
        var before = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        interest.Inventory.ClearNewTags(req);
        TryCommitInventory(interest, before, _transport.Tables);

        await ctx.SendAsync(CmdId.ScRemoveItemNewTags, head.UpSeqId, new ScRemoveItemNewTags());
    }
}
