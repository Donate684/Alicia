using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class CharacterSkillUpgradeTests
{
    private const string Template = "chr_0004_pelica";
    private const string Skill = "chr_0004_pelica_normal_skill";
    private const string Ultimate = "chr_0004_pelica_ultimate_skill";
    private const string Flower = "item_plant_orgplant_2";
    private const string Book = "item_mtl_skillup_normal_02";

    [Fact]
    public async Task CapturedTwoSkillUpgrades_SpendBagThenDepotFlowers_BooksAndGold_AndPersistBeforeReply()
    {
        using var c = new Context();
        var first = await c.Upgrade(Skill, 1);
        Assert.Equal(4, c.Profile.SkillLevels[Skill]);
        Assert.Equal(0, c.Player.Inventory.GetBagCount(Flower));
        Assert.Equal(1, c.Player.Inventory.FactoryItems[Flower]);
        Assert.Equal(62, c.Player.Inventory.GetTotalCount(Book));
        Assert.Equal(693, c.Player.Wallet.Gold);
        Assert.True(first.FindIndex(f => f.Head.MsgId == 101) < first.FindIndex(f => f.Head.MsgId == 84));
        Assert.Contains(first, f => f.Head.MsgId == 70);
        Assert.Equal(762UL, Assert.Single(first, f => f.Head.MsgId == 84).Head.UpSeqId);
        var second = await c.Upgrade(Ultimate, 2);
        Assert.Equal(4, c.Profile.SkillLevels[Ultimate]);
        Assert.Equal(0, c.Player.Inventory.GetTotalCount(Flower));
        Assert.Equal(24, c.Player.Inventory.GetTotalCount(Book));
        Assert.Equal(386, c.Player.Wallet.Gold);
        Assert.Equal(4, Read<ScCharSkillLevelUp>(Assert.Single(second, f => f.Head.MsgId == 84).Body).LevelInfo!.SkillLevel);
        Assert.Equal(4, PlayerSaveManager.LoadWorld(c.Player.Uid, out _).CharProfiles[Template].SkillLevels[Ultimate]);
        Assert.Equal(24, PlayerSaveManager.LoadInventory(c.Player.Uid).SpecialItems[Book]);
        Assert.False(PlayerSaveManager.LoadInventory(c.Player.Uid).FactoryItems.ContainsKey(Flower));
        Assert.Equal(386, PlayerSaveManager.LoadWallet(c.Player.Uid).Gold);
        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves(c.Player.Uid, PlayerSaveManager.LoadWorld(c.Player.Uid, out _), PlayerSaveManager.LoadInventory(c.Player.Uid),
            new(), new(), c.Tables, PlayerSaveManager.LoadWallet(c.Player.Uid));
        Assert.Equal(0, reloaded.Inventory.GetTotalCount(Flower)); Assert.Equal(386, reloaded.Wallet.Gold);
        Assert.Equal(4, reloaded.GetCharProfileByObjId(2)!.SkillLevels[Ultimate]);
    }

    [Theory]
    [InlineData("flower")]
    [InlineData("books")]
    [InlineData("gold")]
    [InlineData("wrong-type")]
    [InlineData("foreign-skill")]
    [InlineData("empty-id")]
    [InlineData("unknown-char")]
    [InlineData("max")]
    [InlineData("missing-cost")]
    [InlineData("duplicate-cost")]
    [InlineData("overflow")]
    [InlineData("duplicate-item-shortage")]
    public async Task InvalidOrUnaffordableRequest_DoesNotGrantLevelOrSpendAnything(string variant)
    {
        using var c = new Context();
        var costs = c.Tables.Characters[Template].SkillLevelUp;
        if (variant == "flower") { c.Player.Inventory.FactoryItems.Remove(Flower); c.Player.Inventory.TryConsumeBagGrid(2, 1, out _, out _, [], []); }
        if (variant == "books") c.Player.Inventory.SpecialItems[Book] = 37;
        if (variant == "gold") c.Player.Wallet.Gold = 306;
        if (variant == "max") c.Profile.SkillLevels[Skill] = 6;
        if (variant == "missing-cost") costs.RemoveAll(row => row.SkillId == Skill && row.Level == 4);
        if (variant == "duplicate-cost") costs.Add(costs.Single(row => row.SkillId == Skill && row.Level == 4));
        if (variant == "overflow") costs.Single(row => row.SkillId == Skill && row.Level == 4).Items[0].Count = long.MaxValue;
        if (variant == "duplicate-item-shortage")
        {
            costs.Single(row => row.SkillId == Skill && row.Level == 4).Items.Add(new() { Id = Book, Count = 1 });
            c.Player.Inventory.SpecialItems[Book] = 38;
        }
        string before = c.State();
        var frames = await c.Upgrade(variant == "foreign-skill" ? "chr_0003_endmin_normal_skill" : variant == "empty-id" ? "" : Skill,
            variant == "wrong-type" ? 2 : 1, variant == "unknown-char" ? 99UL : 2UL);
        Assert.Equal(before, c.State());
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is 101 or 70);
        Assert.DoesNotContain(frames, f => f.Head.MsgId == 84 && Read<ScCharSkillLevelUp>(f.Body).LevelInfo != null);
    }

    [Fact]
    public async Task RankSix_UsesItsOwnRareMaterialsAndTwoFlowers_SpendingAcrossBagAndDepot()
    {
        using var c = new Context();
        c.Profile.SkillLevels[Skill] = 5; c.Profile.BreakStage = 4;
        c.Player.Inventory.SpecialItems["item_mtl_skillup_rare_02"] = 50;
        var frames = await c.Upgrade(Skill, 1);
        Assert.Equal(6, c.Profile.SkillLevels[Skill]);
        Assert.Equal(0, c.Player.Inventory.GetTotalCount(Flower));
        Assert.Equal(7, c.Player.Inventory.GetTotalCount("item_mtl_skillup_rare_02"));
        Assert.Equal(100, c.Player.Inventory.GetTotalCount(Book));
        Assert.Equal(109, c.Player.Wallet.Gold);
        var delta = Read<ScItemBagSyncModify>(Assert.Single(frames, f => f.Head.MsgId == 101).Body);
        Assert.Contains(2, delta.Bag!.DelList);
    }

    [Fact]
    public async Task FailedSave_PreservesArchive_AndValidRetrySpendsOnce()
    {
        using var c = new Context();
        string before = c.State();
        string archive = Path.Combine(c.Root, c.Player.Uid, Alicia.Core.Server.SaveArchive.FileName);
        byte[] original = File.ReadAllBytes(archive);
        using (var blocker = File.Open(archive, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var failed = await c.Upgrade(Skill, 1);
            Assert.Equal(before, c.State());
            Assert.DoesNotContain(failed, f => f.Head.MsgId is 101 or 70);
            Assert.DoesNotContain(failed, f => f.Head.MsgId == 84 && Read<ScCharSkillLevelUp>(f.Body).LevelInfo != null);
            Assert.Equal(original, File.ReadAllBytes(archive));
        }
        await c.Upgrade(Skill, 1);
        Assert.Equal(4, c.Profile.SkillLevels[Skill]); Assert.Equal(693, c.Player.Wallet.Gold);
        Assert.Equal(1, c.Player.Inventory.GetTotalCount(Flower)); Assert.Equal(62, c.Player.Inventory.GetTotalCount(Book));
    }

    [Fact]
    public async Task EndminSharedActiveSkill_EmptySkillId_UpgradesBothNormalSkills()
    {
        using var c = new Context();
        c.Player.Inventory.SpecialItems["item_mtl_skillup_normal_01"] = 10;
        c.Player.Inventory.SpecialItems["item_plant_orgplant_1"] = 2;
        var frames = await c.Upgrade("", 1, id: 1UL);
        var endmin = c.Player.GetCharProfileByObjId(1)!;
        Assert.Equal(2, endmin.SkillLevels["chr_0003_endmin_normal_skill"]);
        Assert.Equal(2, endmin.SkillLevels["chr_0003_endmin_normal_skill02"]);
        Assert.Equal(937, c.Player.Wallet.Gold);
        Assert.Equal(2, c.Player.Inventory.GetTotalCount("item_mtl_skillup_normal_01"));
        Assert.Equal(1, c.Player.Inventory.GetTotalCount("item_plant_orgplant_1"));
        var reply = Read<ScCharSkillLevelUp>(Assert.Single(frames, f => f.Head.MsgId == 84).Body);
        Assert.Equal(2, reply.LevelInfo!.SkillLevel);
        var saved = PlayerSaveManager.LoadWorld(c.Player.Uid, out _).CharProfiles["chr_0003_endmin"];
        Assert.Equal(2, saved.SkillLevels["chr_0003_endmin_normal_skill"]);
        Assert.Equal(2, saved.SkillLevels["chr_0003_endmin_normal_skill02"]);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly IDisposable _isolation;
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-skill-" + Guid.NewGuid().ToString("N"));
        public TableAssetsLoader Tables { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "skill-upgrade-test" };
        public SavedCharProfile Profile => Player.GetCharProfileByObjId(2)!;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets();
            Player.LoadSaves(Player.Uid, new() { SceneName = "map01_lv005", OwnedChars = ["chr_0003_endmin", Template], TeamChars = ["chr_0003_endmin", Template] },
                new() { BagGrids = [new() { GridIndex = 2, Id = Flower, Count = 1 }], FactoryItems = { [Flower] = 1 }, SpecialItems = { [Book] = 100 } },
                new(), new(), Tables, new() { Gold = 1000, Diamond = 7 });
            Profile.Level = 40; Profile.BreakStage = 2;
            Profile.SkillLevels[Skill] = 3; Profile.SkillLevels[Ultimate] = 3;
            PlayerSaveManager.SaveWorld(Player.Uid, Player.ExportWorldSave());
            PlayerSaveManager.SaveInventory(Player.Uid, Player.ExportInventorySave());
            PlayerSaveManager.SaveWallet(Player.Uid, Player.Wallet);
        }
        public string State() => JsonSerializer.Serialize(new { World = Player.ExportWorldSave(), Inventory = Player.ExportInventorySave(), Player.Wallet });
        public async Task<List<(CsHead Head, byte[] Body)>> Upgrade(string skill, int type, ulong id = 2)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, new CsCharSkillLevelUp { ObjId = id, SkillId = skill, SkillType = type });
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)CmdId.CsCharSkillLevelUp, body.ToArray(), new CsHead { UpSeqId = 762 }, "skill-upgrade-test", Player, CancellationToken.None])!;
            var bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(Root, true); }
    }
}
