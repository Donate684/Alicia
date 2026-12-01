using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Plans source-priced skill upgrades before consuming or publishing state.
/// </summary>
public static class CharacterSkillUpgradeHandler
{
    public static async Task HandleAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsCharSkillLevelUp>(new MemoryStream(body));
        var plan = Plan(ctx, request);
        if (plan == null)
        {
            await RejectAsync(ctx, request, head, "invalid skill, rank, cost or insufficient upgrade resources");
            return;
        }

        var interest = ctx.Interest;
        var before = new SaveState(interest.ExportWorldSave(), interest.ExportInventorySave(),
            new() { Gold = interest.Wallet.Gold, Diamond = interest.Wallet.Diamond });
        var staged = new InventoryManager(); staged.LoadFromSave(before.Inventory, ctx.Tables);
        staged.ConsumeAcrossBagAndDepots(plan.Materials, [], [], []);
        var world = interest.ExportWorldSave();
        // ExportWorldSave preserves profile references. Replace only the target
        // with a detached copy so failed writes cannot alter its runtime rank.
        var profile = plan.Profile;
        world.CharProfiles[plan.Template] = CopyWithLevel(profile, request.SkillId, plan.NextLevel);
        var after = new SaveState(world, staged.ExportSave(),
            new() { Gold = before.Wallet.Gold - plan.GoldCost, Diamond = before.Wallet.Diamond });
        if (!Commit(ctx, before, after))
        {
            await RejectAsync(ctx, request, head, "skill upgrade could not be persisted");
            return;
        }

        // No awaits or mutation occur between planning, commit and applying the
        // same validated costs. Preserve unrelated factory runtime identities.
        var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var grids = new List<ScdItemGrid>();
        var deleted = new List<int>();
        interest.Inventory.ConsumeAcrossBagAndDepots(plan.Materials, depots, grids, deleted);
        interest.Wallet.Gold = after.Wallet.Gold;
        profile.SkillLevels[request.SkillId] = plan.NextLevel;

        var delta = depots.Count > 0 || grids.Count > 0 || deleted.Count > 0
            ? InventoryManager.BuildSyncModifyPacket(stackables: depots, bagGrids: grids, delBagGrids: deleted) : null;
        await PublishAsync(ctx, request, head, plan, delta);
    }

    private static async Task PublishAsync(SessionContext ctx, CsCharSkillLevelUp request, CsHead head,
        UpgradePlan plan, ScItemBagSyncModify? delta)
    {
        // Refresh resource counts before the rank-success event refreshes the UI.
        if (delta != null) await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, delta);
        if (plan.GoldCost > 0)
            await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet {
                MoneyList = [new() { Id = "item_gold", Amount = ctx.Interest.Wallet.Gold }] });
        await ctx.SendAsync(CmdId.ScCharSkillLevelUp, head.UpSeqId, new ScCharSkillLevelUp {
            ObjId = request.ObjId, LevelInfo = new() { SkillId = request.SkillId,
                SkillLevel = plan.NextLevel, SkillMaxLevel = plan.MaxLevel } });
        ctx.Log("INFO", "Char", $"Skill upgrade {plan.Template}/{request.SkillId} -> {plan.NextLevel}; spent {plan.GoldCost} gold and {plan.Materials.Count} material types.");
    }

    /// <summary>Only the skill dictionary changes in a successful profile candidate.</summary>
    private static SavedCharProfile CopyWithLevel(SavedCharProfile profile, string skill, int level)
    {
        var levels = new Dictionary<string, int>(profile.SkillLevels, StringComparer.Ordinal);
        levels[skill] = level;
        return new SavedCharProfile
        {
            Level = profile.Level,
            Exp = profile.Exp,
            BreakStage = profile.BreakStage,
            Hp = profile.Hp,
            UltimateSp = profile.UltimateSp,
            IsDead = profile.IsDead,
            OwnTime = profile.OwnTime,
            NormalSkill = profile.NormalSkill,
            SkillLevels = levels
        };
    }

    private static UpgradePlan? Plan(SessionContext ctx, CsCharSkillLevelUp request)
    {
        var interest = ctx.Interest;
        var profile = interest.GetCharProfileByObjId(request.ObjId);
        string? template = interest.GetCharTemplateByObjId(request.ObjId);
        if (profile == null || template == null || string.IsNullOrWhiteSpace(request.SkillId) ||
            !ctx.Tables.Characters.TryGetValue(template, out var character) ||
            !ctx.Tables.SkillExists(template, request.SkillId)) return null;
        int maxLevel = ctx.Tables.GetSkillMaxLevel(template, request.SkillId);
        int current = profile.SkillLevels.GetValueOrDefault(request.SkillId, 1);
        if (current < 1 || current >= maxLevel) return null;
        var rows = character.SkillLevelUp.Where(r => r.SkillId == request.SkillId &&
            r.SkillType == request.SkillType && r.Level == current + 1).ToList();
        if (rows.Count != 1 || rows[0].GoldCost < 0 || rows[0].GoldCost > interest.Wallet.Gold ||
            rows[0].Items.Any(item => item.Count <= 0 || !ctx.Tables.Items.ContainsKey(item.Id))) return null;
        try
        {
            // Aggregate duplicate IDs before validating/spending any entry. The
            // shared bag/depot consumer takes uint quantities; reject overflow.
            var materials = rows[0].Items.GroupBy(item => item.Id, StringComparer.Ordinal)
                .Select(group => (Id: group.Key, Count: checked((uint)group.Sum(item => item.Count)))).ToList();
            if (!interest.Inventory.ValidateAcrossBagAndDepots(materials)) return null;
            return new(profile, template, current + 1, maxLevel, rows[0].GoldCost, materials);
        }
        catch (OverflowException) { return null; }
    }

    private static bool Commit(SessionContext ctx, SaveState before, SaveState after)
    {
        // Each file uses the existing atomic replacement. On an ordinary I/O
        // failure roll back files already written; publish no success or costs.
        // This does not claim a crash-atomic multi-file filesystem transaction.
        bool inventoryWritten = PlayerSaveManager.TrySaveInventory(ctx.Interest.Uid, after.Inventory);
        bool walletWritten = inventoryWritten && PlayerSaveManager.TrySaveWallet(ctx.Interest.Uid, after.Wallet);
        if (walletWritten && PlayerSaveManager.TrySaveWorld(ctx.Interest.Uid, after.World)) return true;
        bool restored = true;
        if (walletWritten) restored &= PlayerSaveManager.TrySaveWallet(ctx.Interest.Uid, before.Wallet);
        if (inventoryWritten) restored &= PlayerSaveManager.TrySaveInventory(ctx.Interest.Uid, before.Inventory);
        ctx.Log(restored ? "WARN" : "ERROR", "Char", restored
            ? "Skill save failed; prior committed resource files restored."
            : "Skill save and resource-file rollback failed; no success published.");
        return false;
    }

    private static async Task RejectAsync(SessionContext ctx, CsCharSkillLevelUp request, CsHead head, string reason)
    {
        await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, reason);
        // Keep the existing correlated no-level-info failure response shape.
        await ctx.SendAsync(CmdId.ScCharSkillLevelUp, head.UpSeqId, new ScCharSkillLevelUp { ObjId = request.ObjId });
    }

    private sealed record UpgradePlan(
        SavedCharProfile Profile,
        string Template,
        int NextLevel,
        int MaxLevel,
        long GoldCost,
        List<(string Id, uint Count)> Materials);

    private sealed record SaveState(
        WorldSaveState World,
        InventorySaveState Inventory,
        WalletSaveState Wallet);
}
