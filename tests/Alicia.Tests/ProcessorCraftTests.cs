using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    [Fact]
    public void InitialRecipes_UseSourceItemGates_AndLevelOne_WithoutUnlockingBuildings()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new(), tables);
        var initial = tables.ProcessorCrafts.Values.Where(f => f.VisibleByItemId.Length == 0 && f.UsableLevel == 1).ToList();
        Assert.Equal(7, initial.Count);
        Assert.All(initial, f => Assert.Contains(f.Id, inventory.BuildFactorySyncPacket(tables).FormulaMan!.Unlocked));
        Assert.DoesNotContain("component_mc_1", inventory.UnlockedFormulas);
        var gated = tables.ProcessorCrafts.Values.First(f => f.VisibleByItemId.Length > 0);
        Assert.DoesNotContain(gated.Id, inventory.UnlockedFormulas);
        inventory.SpecialItems[gated.VisibleByItemId] = 1;
        Assert.Contains(gated.Id, inventory.UnlockProcessorFormulas(tables));
        inventory.SpecialItems.Clear();
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Contains(gated.Id, restored.UnlockedFormulas);
    }

    [Fact]
    public async Task Equipment_ConsumesExactMaterials_CreatesActualInstance_AndRetriesWithoutDuplicate()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_1"];
        f.Fund(recipe, 1);
        var request = f.Equip(recipe.Id);
        var frames = await f.Send(request, 231, 12);
        var created = Assert.Single(f.Interest.Inventory.Equips.Values);
        Assert.Equal(recipe.Outcome!.Id, created.TemplateId);
        Assert.NotEmpty(created.Attrs);
        var returned = Assert.Single(Read<ScFactoryProcessorRet>(Assert.Single(frames, p => p.Head.MsgId == 234).Body).NewItems);
        Assert.Equal(created.InstId, returned.Inst!.InstId);
        Assert.Equal(12UL, Assert.Single(frames, p => p.Head.MsgId == 234).Head.UpSeqId);
        Assert.True(frames.FindIndex(p => p.Head.MsgId == 101) < frames.FindIndex(p => p.Head.MsgId == 234));
        Assert.Contains(PlayerSaveManager.LoadInventory(f.Interest.Uid).Equips, e => e.InstId == created.InstId);
        Assert.All(recipe.Ingredients, i => Assert.Equal(0, f.Interest.Inventory.GetTotalCount(i.Id)));
        var retry = await f.Send(request, 231, 12);
        Assert.Single(retry);
        Assert.Single(f.Interest.Inventory.Equips);
        Assert.Equal(created.InstId, Assert.Single(Read<ScFactoryProcessorRet>(retry[0].Body).NewItems).Inst!.InstId);
    }

    [Theory]
    [InlineData(0)] // wrong scene
    [InlineData(1)] // wrong recipe operation
    [InlineData(2)] // insufficient second material
    [InlineData(3)] // nonpositive count
    [InlineData(4)] // unrepaired station
    [InlineData(5)] // wrong wire region
    [InlineData(6)] // optional refine with missing Alpha distributions
    public async Task EquipmentInvalidRequests_DoNotConsumeOrCreate(int variant)
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts["building_unit_1_1"];
        f.Fund(recipe, 1);
        var req = f.Equip(recipe.Id);
        if (variant == 0) f.Node.SceneName = "map01_lv002";
        if (variant == 2) f.Interest.Inventory.FactoryItems[recipe.Ingredients.Last().Id] = 0;
        if (variant == 3) req.Count = 0;
        if (variant == 4) f.Interest.Inventory.FactoryRepairedBuildings.Clear();
        if (variant == 5) req.Region = "region_103";
        if (variant == 6) req.UseRefinePoint = true;
        long before = recipe.Ingredients.Sum(i => f.Interest.Inventory.GetTotalCount(i.Id));
        object body = variant == 1 ? new CsFactoryProcessorMakeItem { Region = req.Region, NodeId = req.NodeId,
            FormulaId = req.FormulaId, Count = 1 } : req;
        var frames = await f.Send(body, variant == 1 ? 230 : 231, 20);
        Assert.Empty(Read<ScFactoryProcessorRet>(Assert.Single(frames).Body).NewItems);
        Assert.Empty(f.Interest.Inventory.Equips);
        Assert.Equal(before, recipe.Ingredients.Sum(i => f.Interest.Inventory.GetTotalCount(i.Id)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GemOperations_ConsumeOnlyExactUnlockedUnattachedSelectedInstances(bool recast)
    {
        using var f = new Fixture();
        int type = recast ? 3 : 2;
        var recipe = f.Tables.ProcessorCrafts.Values.First(r => r.ProcType == type);
        f.Node.Processor!.Level = 3;
        f.Interest.Inventory.SpecialItems[recipe.VisibleByItemId] = 1;
        f.Interest.Inventory.UnlockProcessorFormulas(f.Tables);
        var ingredient = recipe.Ingredients.First();
        var ids = new List<ulong>();
        for (int i = 0; i < ingredient.Count; i++) ids.Add(f.Interest.Inventory.AddGem(ingredient.Id, 0, 1).InstId);
        object request = recast ? new CsFactoryProcessorRecastGem { Region = "test01", NodeId = f.Node.NodeId,
            FormulaId = recipe.Id, Count = 1, CostGemInstIds = ids } : new CsFactoryProcessorMakeGem { Region = "test01", NodeId = f.Node.NodeId,
            FormulaId = recipe.Id, Count = 1, CostGemInstIds = ids };
        int command = recast ? 233 : 232;
        f.Interest.Inventory.Gems[ids[0]].IsLock = true;
        Assert.Empty(Read<ScFactoryProcessorRet>(Assert.Single(await f.Send(request, command, 40)).Body).NewItems);
        Assert.Equal(ids.Count, f.Interest.Inventory.Gems.Count);
        f.Interest.Inventory.Gems[ids[0]].IsLock = false;
        f.Interest.Inventory.Gems[ids[0]].AttachWeaponId = 99;
        Assert.Empty(Read<ScFactoryProcessorRet>(Assert.Single(await f.Send(request, command, 41)).Body).NewItems);
        f.Interest.Inventory.Gems[ids[0]].AttachWeaponId = 0;
        var frames = await f.Send(request, command, 42);
        var gem = Assert.Single(f.Interest.Inventory.Gems.Values);
        Assert.Equal(recipe.Outcome!.Id, gem.TemplateId);
        Assert.DoesNotContain(gem.InstId, ids);
        Assert.Equal(3, gem.TotalCost);
        Assert.Equal(3, gem.Terms.Distinct().Count());
        var termIds = gem.Terms.Select(term => term.Split(':')[0]).ToList();
        Assert.Single(termIds, id => f.Tables.ProcessorGemTerms[id].EffectType == 1);
        Assert.Equal(2, termIds.Count(id => f.Tables.ProcessorGemTerms[id].EffectType == 0));
        Assert.All(termIds, id => Assert.Contains(id, f.Tables.ProcessorGemPools[gem.TemplateId]));
        Assert.All(gem.Terms, term => Assert.EndsWith(":1", term));
        var delta = Read<ScItemBagSyncModify>(Assert.Single(frames, p => p.Head.MsgId == 101).Body);
        Assert.Equal(ids, delta.Depot[(int)ItemDepotType.WeaponGem].DelInstList);
        var saved = Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).Gems);
        Assert.Equal(gem.Terms, saved.Terms);
        var reload = new InventoryManager(); reload.LoadFromSave(PlayerSaveManager.LoadInventory(f.Interest.Uid), f.Tables);
        Assert.Equal(gem.Terms, Assert.Single(reload.BuildFullBagSync(f.Tables).Depot[(int)ItemDepotType.WeaponGem].InstList).Inst!.Gem!.Terms);
    }

    [Fact]
    public async Task ItemBatch_RespectsLevel_AndFailedSaveRollsBackEquipmentAndMaterial()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts.Values.First(r => r.ProcType == 0);
        f.Fund(recipe, 2);
        var request = new CsFactoryProcessorMakeItem { Region = "test01", NodeId = f.Node.NodeId, FormulaId = recipe.Id, Count = 2 };
        Assert.Empty(Read<ScFactoryProcessorRet>(Assert.Single(await f.Send(request, 230, 50)).Body).NewItems);
        f.Node.Processor!.Level = recipe.UsableLevel;
        await f.Send(request, 230, 51);
        Assert.Equal(2 * recipe.Outcome!.Count, f.Interest.Inventory.GetTotalCount(recipe.Outcome.Id));
        recipe = f.Tables.ProcessorCrafts["building_unit_1_1"];
        f.Fund(recipe, 1);
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "not a directory");
        var craft = f.Equip(recipe.Id);
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
        {
            var rejected = Assert.Single(await f.Send(craft, 231, 52));
            Assert.Equal((int)CmdId.ScFactoryProcessorRet, rejected.Head.MsgId);
            Assert.Equal(52UL, rejected.Head.UpSeqId);
            Assert.Empty(Read<ScFactoryProcessorRet>(rejected.Body).NewItems);
        }
        Assert.Empty(f.Interest.Inventory.Equips);
        Assert.All(recipe.Ingredients, i => Assert.Equal(i.Count, f.Interest.Inventory.GetTotalCount(i.Id)));
        var retried = await f.Send(craft, 231, 52);
        Assert.Contains(retried, frame => frame.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        Assert.Single(Read<ScFactoryProcessorRet>(Assert.Single(retried,
            frame => frame.Head.MsgId == (int)CmdId.ScFactoryProcessorRet).Body).NewItems);
        Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).Equips);
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));

    [Fact]
    public void ReconstructedGemRoll_ReplaysFromRecordedSeed_InsteadOfRerollingDuringReplay()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var step = new Alicia.Server.Diagnostics.DiagnosticStep { RandomSeed = 7183 };
        List<string>? first;
        using (new Alicia.Server.Diagnostics.DiagnosticExecution(step)) first = ProcessorGemRoll.Create("item_gem_0007_rarity4", tables);
        using (new Alicia.Server.Diagnostics.DiagnosticExecution(step))
            Assert.Equal(first, ProcessorGemRoll.Create("item_gem_0007_rarity4", tables));
    }

    [Fact]
    public void EveryOriginalProcessorRecipe_ExecutesAtItsAuthoredLevel_WithAllExactIngredients()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        Assert.Equal(200, tables.ProcessorCrafts.Count);
        foreach (var recipe in tables.ProcessorCrafts.Values)
        {
            var inventory = new InventoryManager(); inventory.LoadFromSave(new(), tables);
            FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
            var node = inventory.FactoryNodes.Single(n => n.TemplateId == "sp_proc_sta_1");
            node.Processor!.Level = Math.Max(recipe.UsableLevel, recipe.VisibleByLevel);
            inventory.FactoryRepairedBuildings[node.RepairId] = node.NodeId;
            if (recipe.VisibleByItemId.Length > 0) inventory.SpecialItems[recipe.VisibleByItemId] = 1;
            inventory.UnlockProcessorFormulas(tables);
            var gems = new List<ulong>();
            foreach (var ingredient in recipe.Ingredients)
            {
                if (InventoryManager.ResolveDepotType(ingredient.Id, tables) == ItemDepotType.WeaponGem)
                    for (int i = 0; i < ingredient.Count; i++) gems.Add(inventory.AddGem(ingredient.Id, 0, 1).InstId);
                else inventory.FactoryItems[ingredient.Id] = ingredient.Count;
            }
            var request = new ProcessorCraftRequest("test01", node.NodeId, recipe.Id, 1, recipe.ProcType, false, gems);
            Assert.True(inventory.TryCraftProcessor(request, "map01_lv001", tables, out var result, out string error), recipe.Id + ": " + error);
            Assert.Equal(recipe.Outcome!.Id, Assert.Single(result!.Reply.NewItems).Id);
            Assert.All(gems, id => Assert.DoesNotContain(id, inventory.Gems.Keys));
            if (recipe.ProcType >= 2)
            {
                var made = Assert.Single(inventory.Gems.Values);
                Assert.All(made.Terms, term => Assert.Equal(tables.ProcessorGemTerms[term.Split(':')[0]].Cost,
                    int.Parse(term.Split(':')[1], System.Globalization.CultureInfo.InvariantCulture)));
            }
        }
    }

    [Fact]
    public async Task RefinedAssembly_UsesOnePointAndApprovedFivePercent_AndReadMarkersPersist()
    {
        using var f = new Fixture();
        var recipe = f.Tables.ProcessorCrafts.Values.First(r => r.CanRefine && r.VisibleByItemId.Length == 0);
        f.Node.Processor!.Level = 4;
        f.Node.Processor.RefinePoints = 3;
        f.Fund(recipe, 1);
        var request = f.Equip(recipe.Id); request.UseRefinePoint = true;
        await f.Send(request, 231, 60);
        var equip = Assert.Single(f.Interest.Inventory.Equips.Values);
        var source = f.Tables.Equips[equip.TemplateId];
        Assert.Equal(EquipmentSlots.DefaultForPart(source.PartType), equip.Slot);
        Assert.Equal(source.AttrModifiers.Select(a => a.AttrValue * 1.05), equip.Attrs.Select(a => a.ModifierValue));
        Assert.Equal(2, f.Node.Processor.RefinePoints);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Equal(2, Assert.Single(saved.FactoryNodes, n => n.NodeId == f.Node.NodeId).Processor!.RefinePoints);
        var read = new CsFactoryProcessorMarkUnlockFormulaRead { ReadFormulaIds = [recipe.Id, "unknown"] };
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "not a directory");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Empty(await f.Send(read, 229, 61));
        Assert.DoesNotContain(recipe.Id, f.Interest.Inventory.ReadProcessorFormulas);
        Assert.DoesNotContain(recipe.Id, PlayerSaveManager.LoadInventory(f.Interest.Uid).ReadProcessorFormulas ?? []);

        var marked = Assert.Single(await f.Send(read, 229, 62));
        Assert.Equal((int)CmdId.ScFactoryModifyProcessor, marked.Head.MsgId);
        Assert.Equal(recipe.Id, Assert.Single(Read<ScFactoryModifyProcessor>(marked.Body).NewUnlockedFormulaRemove));
        Assert.Contains(recipe.Id, PlayerSaveManager.LoadInventory(f.Interest.Uid).ReadProcessorFormulas!);
        Assert.DoesNotContain(recipe.Id, f.Interest.Inventory.BuildFactorySyncPacket(f.Tables).Processor!.NewUnlockedFormula);
    }

    [Fact]
    public void PointRecovery_UsesSourceSecondsAndCap_WithoutMutatingSavedStateOnProjection()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        long interval = tables.ProcessorConst.RefinePointRecoverTime;
        var node = new SavedFactoryNode { Processor = new() { RefinePoints = 1, LastRefinePointRecoverTs = now - interval * 2 } };
        Assert.Equal(3, FactoryProcessor.Current(node, tables.ProcessorConst).RefinePoints);
        Assert.Equal(1, node.Processor.RefinePoints);
        node.Processor.LastRefinePointRecoverTs = now - interval * 100;
        Assert.Equal(tables.ProcessorConst.RefinePointMax, FactoryProcessor.Current(node, tables.ProcessorConst).RefinePoints);
    }

    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-processor-test-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _saves;
        private readonly GameServer _server = new();
        public SceneInterestManager Interest { get; } = new() { Uid = "processor" };
        public TableAssetsLoader Tables { get; }
        public GameServer Server => _server;
        public SavedFactoryNode Node => Interest.Inventory.FactoryNodes.Single(n => n.TemplateId == "sp_proc_sta_1");
        public Fixture()
        {
            _saves = PlayerSaveManager.UseIsolatedRoot(Root);
            Directory.CreateDirectory(Root);
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets();
            Interest.TransitionToScene("map01_lv001", Tables.GetSceneId("map01_lv001"), new(), new());
            Interest.Inventory.LoadFromSave(new(), Tables);
            FactoryBootstrap.Ensure(Interest.Inventory, Tables, levels, Interest.CurrentScene);
            Interest.Inventory.FactoryRepairedBuildings[Node.RepairId] = Node.NodeId;
        }
        public CsFactoryProcessorMakeEquip Equip(string formula) => new() { Region = "test01", NodeId = Node.NodeId, FormulaId = formula, Count = 1 };
        public void Fund(ProcessorCraftFormulaDef recipe, int count)
        {
            foreach (var cost in recipe.Ingredients) Interest.Inventory.FactoryItems[cost.Id] = cost.Count * count;
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Send(object request, int command, ulong seq)
        {
            using var body = new MemoryStream();
            if (request is byte[] raw) body.Write(raw); else Serializer.Serialize(body, request);
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(_server, [output, command, body.ToArray(), new CsHead { UpSeqId = seq }, "processor-test", Interest, CancellationToken.None])!;
            var bytes = output.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int o = 0; o < bytes.Length;)
            {
                int h = bytes[o], b = bytes[o + 1] | bytes[o + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(o + 3)..(o + 3 + h)]), bytes[(o + 3 + h)..(o + 3 + h + b)]));
                o += 3 + h + b;
            }
            return frames;
        }
        public void Dispose()
        {
            _server.Dispose(); _saves.Dispose();
            if (Directory.Exists(Root)) Directory.Delete(Root, true); else if (File.Exists(Root)) File.Delete(Root);
        }
    }
}
