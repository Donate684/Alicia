using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Manages factory region projection, wire-world compatibility contexts, power/mining sync,
/// simulation ticks, story provisions, and session-scoped factory operation receipts.
/// </summary>
public sealed class FactorySyncAndSimulationService(
    IServerTransport transport,
    ProgressionArchiveService progression,
    ISessionEventDispatcher events)
{
    // TAlpha's native bootstrap was verified with this wire-world identifier.
    // Non-main authored regions share this fallback wire world; logical region IDs stay server-side.
    public const string ClientBootstrapRegionName = "test01";
    public const long MaxBeltFramesPerCall = 216_000;

    private readonly IServerTransport _transport = transport;
    private readonly ProgressionArchiveService _progression = progression;
    private readonly ISessionEventDispatcher _events = events;

    // Index is a reusable UI channel (e.g. CHANNEL_ITEM_TRANSFER), not a transaction ID.
    // Transport sequences restart on reconnect, so receipts belong to this session only.
    private readonly ConditionalWeakTable<SceneInterestManager,
        Dictionary<ulong, (string Hash, SavedFactoryReceipt Receipt)>> _factoryReplies = new();

    public string? GetFactoryRegion(string sceneName) =>
        _transport.Tables.GetFactoryRegion(sceneName, _transport.LevelData.GetScene(sceneName));

    public string? HomeFactoryRegion => _transport.Tables.FactoryRegions.Values
        .Where(r => _transport.Tables.FactoryMapRegions.ContainsKey(r.LevelId))
        .OrderBy(r => r.RegionId, StringComparer.Ordinal).Select(r => r.RegionId).FirstOrDefault();

    public string ToFactoryWireRegion(string region) => _transport.Tables.FactoryRegions.ContainsKey(region)
        ? ClientBootstrapRegionName : throw new InvalidDataException($"Unknown logical factory region '{region}'.");

    internal Dictionary<ulong, (string Hash, SavedFactoryReceipt Receipt)> GetReceiptCache(SceneInterestManager interest) =>
        _factoryReplies.GetOrCreateValue(interest);

    // ── Context & Power Projection ───────────────────────────────────────────

    public ScFactorySyncContext BuildFactorySyncContext(SceneInterestManager interest)
    {
        var bootstrap = FactoryBootstrap.Ensure(interest.Inventory, _transport.Tables, _transport.LevelData, interest.CurrentScene);
        bool suppliesChanged = FactoryQuestSupplies.Ensure(interest.Inventory, interest.Missions, _transport.Tables, _transport.LevelData);
        if (bootstrap.Changed || suppliesChanged)
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        return BuildClientBootstrapContext(interest);
    }

    public ScFactorySyncContext BuildClientBootstrapContext(SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var levelData = _transport.LevelData;
        var context = BuildHomeFactoryCompatibilityContext(interest);
        // SyncFactoryContext force-calibrates the native factory timer. Its origin
        // must match the epoch-millisecond timestamps on queued modify packets.
        context.Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        // TAlpha selects the fallback world test01 for these non-main regions,
        // independently of context.CurrentRegion. Project scenes into that one
        // wire world; retain logical regions for server validation/power/saves.
        var world = context.Regions[0];
        // Per-region inventory roots are server bookkeeping, not physical hubs.
        var physical = interest.Inventory.FactoryNodes.Where(n => n.RepairId.Length > 0).Select(n => n.NodeId).ToHashSet();
        world.Nodes.RemoveAll(n => n.NodeId != 1 && !physical.Contains(n.NodeId) && tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub);

        var regions = interest.Inventory.FactoryNodes.Select(n => GetFactoryRegion(n.SceneName))
            .Where(r => r != null && r != HomeFactoryRegion).Distinct().Order(StringComparer.Ordinal);
        foreach (string? region in regions)
        {
            var source = tables.FactoryRegions[region!];
            var authored = levelData.GetScene(source.LevelId)?.FactoryRegions.FirstOrDefault(r => r.RegionId == region);
            if (authored == null) throw new InvalidDataException($"Missing factory geometry for {region}.");
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            world.Scenes.Add(new()
            {
                Name = source.LevelId,
                Level = authored.BuildableRange.Select(r => r.Level).DefaultIfEmpty(1).Min(),
                // MainMesh is protected main-base land: original enemy AI uses
                // it to force return/heal. External construction bounds belong
                // to the scene's authored terrain and must not become main land.
                MainMesh = authored.BuildableRange.Where(r => authored.IsMainRegion && r.Level <= 1).Select(r => new ScdFactoryRectInt
                    { X = r.X, Y = r.Y, W = r.Width, H = r.Height }).ToList(),
                Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == source.LevelId).Select(BuildSyncConnection).ToList(),
                Bandwidth = new() { Current = nodes.Sum(n => tables.GetFactoryNodeDefinition(n.TemplateId).Building.Bandwidth) }
            });
        }

        var activeNodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) ==
            (GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion)).ToList();
        world.Blackboard = BuildFactoryBlackboard(activeNodes,
            FactoryPowerGraph.Evaluate(activeNodes, interest.Inventory.FactoryConnections, tables));
        return context;
    }

    private ScFactorySyncContext BuildHomeFactoryCompatibilityContext(SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var powered = FactoryPowerGraph.Evaluate(interest.Inventory.FactoryNodes, interest.Inventory.FactoryConnections, tables).PoweredNodes;
        return new()
        {
            Tms = 0,
            CurrentRegion = ClientBootstrapRegionName,
            Quickbars = interest.Inventory.BuildFactoryQuickbars(),
            Regions =
            [
                new ScdFactorySyncRegion
                {
                    Name = ClientBootstrapRegionName,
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
                                SceneName = ClientBootstrapRegionName,
                                WorldPosition = new Vector(480.0f, 107.11f, 217.83f),
                                WorldRotation = new Vector(0.0f, 60.0f, 0.0f),
                                BcPortIn = new ScdFactorySubPort { Position = new ScdFactoryVector2Int(1, 8), Direction = 2 },
                                BcPortOut = new ScdFactorySubPort { Position = new ScdFactoryVector2Int(8, 1), Direction = 1 }
                            },
                            IsDeactive = false
                        },
                        .. interest.Inventory.FactoryNodes.Where(n => n.NodeId != 1).Select(n => FactoryNodeBuilder.Build(n, tables, powered.Contains(n.NodeId)))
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
    }

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(List<SavedFactoryNode> nodes, FactoryPowerState power) => new()
    {
        // TAlpha's single wire world has one virtual inventory root; logical
        // scene roots remain in server saves but must not replace this ID.
        InventoryNodeId = 1,
        Power = new()
        {
            PowerGen = power.Generation,
            PowerCost = power.Consumption,
            PowerSaveMax = nodes.Where(n => n.RepairId.Length == 0).Sum(n => _transport.Tables.FactoryHubs.GetValueOrDefault(n.TemplateId)?.PowerStorageCapacity ?? 0),
            PowerSaveCurrent = 0,
            IsStopByPower = power.Consumption > power.Generation
        }
    };

    public async Task SyncFactoryPowerAsync(SessionContext ctx, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
        var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, tables);
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = ToFactoryWireRegion(region),
            Components = nodes.SelectMany(n => FactoryNodeBuilder.Build(n, tables, power.PoweredNodes.Contains(n.NodeId)).Components).ToList()
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModifyContext, new ScFactoryModifyContext
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            CurrentRegion = ToFactoryWireRegion(region),
            Regions = [new() { Name = ToFactoryWireRegion(region), Blackboard = BuildFactoryBlackboard(nodes, power) }]
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await SyncMiningFeedbackAsync(ctx);
    }

    public static ScdFactorySyncSceneConnection BuildSyncConnection(SavedFactoryConnection connection) => new()
    {
        Index = connection.Index,
        Type = connection.Type,
        Ports = connection.Ports.Select(p => new ScdFactorySyncSceneConnectionPort { Type = p.Type, Id = p.Id }).ToList()
    };

    // ── Mining Focus & Simulation ────────────────────────────────────────────

    public async Task HandleFactoryFocusAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsFactoryHsFb>(new MemoryStream(body));
        var reply = BuildMiningFeedback(ctx.Interest, request);
        await ctx.SendAsync(CmdId.ScFactoryHs, head.UpSeqId, reply);
        // UI initialization emits the real client guide event; focus alone must never complete it.
    }

    private ScFactoryHs BuildMiningFeedback(SceneInterestManager interest, CsFactoryHsFb request)
    {
        var tables = _transport.Tables;
        var reply = new ScFactoryHs { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() };
        string? region = GetFactoryRegion(interest.CurrentScene);
        if (!request.Undo && region != null && (request.Name.Length == 0 || request.Name == region || request.Name == ClientBootstrapRegionName))
        {
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, tables);
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryMiners.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId));
                bool active = !node.Disabled && power.PoweredNodes.Contains(node.NodeId) && power.Consumption <= power.Generation &&
                    !FactoryMining.Blocked(node, tables);
                reply.FbList.Add(new()
                {
                    ComponentId = wire.ComponentPos[16],
                    Collector = new()
                    {
                        // Reconstructed simulation remains60 frames/s; native UI consumes work per millisecond.
                        ProgressIncrPerMs = active ? FactoryMining.WireRate(tables.FactoryMiners[node.TemplateId].Speed, tables) : 0,
                        CurrentProgress = FactoryMining.WireProgress(node.Machine?.Progress ?? 0, tables)
                    }
                });
                reply.FbList.Add(new() { ComponentId = wire.ComponentPos[26], CacheTransport = new() });
            }
        }
        return reply;
    }

    public async Task SyncMiningFeedbackAsync(SessionContext ctx)
    {
        var ids = ctx.Interest.Inventory.FactoryNodes.Where(n => n.SceneName == ctx.Interest.CurrentScene &&
            _transport.Tables.FactoryMiners.ContainsKey(n.TemplateId)).Select(n => n.NodeId).ToList();
        if (ids.Count == 0) return;
        var reply = BuildMiningFeedback(ctx.Interest, new() { NodeIdList = ids });
        await ctx.NotifyAsync(CmdId.ScFactoryHs, reply);
    }

    private readonly record struct SimMachine(SavedFactoryNode Node, bool IsMiner, string ResolvedMinerItem);

    public async Task<bool> AdvanceFactoryAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        // Reconstructed simulation rate; all wire timestamps remain epoch milliseconds.
        long now = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() * 60 / 1000;
        long previous = interest.FactoryFrame ?? now;
        if (now < previous) return true;
        if (previous == now)
        {
            interest.FactoryFrame = now;
            return true;
        }

        var activeGroups = new List<(string Region, List<SavedFactoryNode> Nodes, FactoryPowerState Power, List<FactoryConveyor.Route> Routes)>();
        bool anyBelts = false;
        foreach (var group in interest.Inventory.FactoryNodes.GroupBy(n => GetFactoryRegion(n.SceneName)))
        {
            if (group.Key == null || !group.Any(n => n.Machine != null || n.Belt?.Cargo.Length > 0 || tables.FactoryMiners.ContainsKey(n.TemplateId)))
                continue;
            var nodes = group.ToList();
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, tables);
            var routes = FactoryConveyor.Resolve(nodes, tables);
            if (routes.Count > 0) anyBelts = true;
            activeGroups.Add((group.Key, nodes, power, routes));
        }

        long targetNow = anyBelts && now - previous > MaxBeltFramesPerCall
            ? previous + MaxBeltFramesPerCall
            : now;
        if (targetNow < now)
        {
            _transport.Log("WARN", "Factory",
                $"Factory catch-up capped at {MaxBeltFramesPerCall} frames ({previous} -> {targetNow}, target={now}); remaining {now - targetNow} frames will catch up gradually.");
        }
        interest.FactoryFrame = targetNow;

        var previousStates = new List<(SavedFactoryNode Node, SavedFactoryMachine? Machine, SavedFactoryBelt? Belt)>();
        var changes = new Dictionary<string, List<ScdFactorySyncComponent>>();
        foreach (var (region, nodes, power, routes) in activeGroups)
        {
            var machines = new List<SimMachine>(nodes.Count);
            foreach (var node in nodes)
            {
                bool isMiner = tables.FactoryMiners.ContainsKey(node.TemplateId);
                bool isMachine = !isMiner && tables.FactoryMachines.ContainsKey(node.TemplateId);
                if (node.Belt != null || isMiner || isMachine)
                {
                    previousStates.Add((node, node.Machine, node.Belt));
                    node.Machine = node.Machine?.Copy() ?? (isMiner ? new() : null);
                    node.Belt = node.Belt?.Copy();
                }

                if ((!isMiner && !isMachine) || node.Disabled ||
                    !power.PoweredNodes.Contains(node.NodeId) || power.Consumption > power.Generation)
                {
                    continue;
                }

                string minerItem = isMiner ? FactoryMining.ResolveItem(node, tables) : string.Empty;
                if (!isMiner || minerItem.Length > 0)
                    machines.Add(new SimMachine(node, isMiner, minerItem));
            }

            var changed = new HashSet<SavedFactoryNode>();
            var initialBelts = routes.Count > 0
                ? routes.ToDictionary(r => r.Node.NodeId, r => (r.Node.Belt!.Cargo, r.Node.Belt.LoadedTms, r.Node.Belt.LastPopTms))
                : null;

            // With no transport events all complete cycles can be settled arithmetically.
            // With belts, production precedes transport on each frame. Sorting routes by
            // stable ID arbitrates competition independently of save dictionary ordering.
            if (routes.Count == 0)
            {
                long frames = targetNow - previous;
                for (int i = 0; i < machines.Count; i++)
                {
                    var m = machines[i];
                    if (AdvanceSimMachine(m, tables, frames))
                        changed.Add(m.Node);
                }
            }
            else
            {
                var vacant = new HashSet<uint>(routes.Count);
                for (long frame = previous + 1; frame <= targetNow;)
                {
                    if (!CanBeltActNow(routes))
                    {
                        long nextOutput = ComputeMinFramesToNextOutput(machines, tables);
                        if (nextOutput == long.MaxValue)
                            break;
                        if (nextOutput > 1)
                        {
                            long skip = Math.Min(targetNow - frame + 1, nextOutput - 1);
                            for (int i = 0; i < machines.Count; i++)
                            {
                                var m = machines[i];
                                if (AdvanceSimMachine(m, tables, skip))
                                    changed.Add(m.Node);
                            }
                            frame += skip;
                            continue;
                        }
                    }

                    bool active = false;
                    for (int i = 0; i < machines.Count; i++)
                    {
                        var m = machines[i];
                        if (!AdvanceSimMachine(m, tables, 1))
                            continue;
                        changed.Add(m.Node);
                        active = true;
                    }

                    vacant.Clear();
                    for (int i = 0; i < routes.Count; i++)
                    {
                        var beltNode = routes[i].Node;
                        if (beltNode.Belt!.Cargo.Length == 0)
                            vacant.Add(beltNode.NodeId);
                    }

                    long tms = frame * 1000 / 60;
                    for (int i = 0; i < routes.Count; i++)
                        active |= FactoryConveyor.Step(routes[i], tables, tms, changed, vacant);

                    if (!active)
                        break;
                    frame++;
                }
            }

            if (changed.Count > 0)
                changes[region] = changed.Where(n => n.Belt == null ||
                    initialBelts![n.NodeId] != (n.Belt.Cargo, n.Belt.LoadedTms, n.Belt.LastPopTms)).OrderBy(n => n.NodeId).SelectMany(n =>
                    FactoryNodeBuilder.Build(n, tables, power.PoweredNodes.Contains(n.NodeId)).Components).ToList();
        }
        if (changes.Count == 0) return true;
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            foreach (var (node, machine, belt) in previousStates) (node.Machine, node.Belt) = (machine, belt);
            interest.FactoryFrame = previous;
            return false;
        }
        if (changes.Values.All(c => c.Count == 0)) return true;
        foreach (var (region, components) in changes.Where(p => p.Value.Count > 0))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
            {
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(region),
                Components = components
            });
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        return true;
    }

    private static bool AdvanceSimMachine(SimMachine m, TableAssetsLoader tables, long frames)
    {
        if (m.Node.Machine == null) return false;
        return m.IsMiner
            ? FactoryMining.Advance(m.Node, tables, frames, m.ResolvedMinerItem)
            : FactoryProduction.Advance(m.Node.Machine, m.Node.TemplateId, tables, frames);
    }

    private static bool CanBeltActNow(List<FactoryConveyor.Route> routes)
    {
        for (int i = 0; i < routes.Count; i++)
        {
            var r = routes[i];
            if (r.Node.Belt!.Cargo.Length > 0)
                return true;
            if (r.To != null && r.From?.Node.Machine?.Buffers.GetValueOrDefault(r.From.Buffer) is { Count: > 0 } src)
            {
                foreach (var kv in src)
                {
                    if (kv.Value > 0)
                        return true;
                }
            }
        }
        return false;
    }

    private static long ComputeMinFramesToNextOutput(List<SimMachine> machines, TableAssetsLoader tables)
    {
        long minFrames = long.MaxValue;
        for (int i = 0; i < machines.Count; i++)
        {
            var m = machines[i];
            if (m.Node.Machine == null) continue;
            long frames = m.IsMiner
                ? FactoryMining.FramesToNextCycle(m.Node, tables, m.ResolvedMinerItem)
                : FactoryProduction.FramesToNextCycle(m.Node.Machine, m.Node.TemplateId, tables);
            if (frames < minFrames)
            {
                minFrames = frames;
                if (minFrames <= 1)
                    return 1;
            }
        }
        return minFrames;
    }

    public (SavedFactoryNode? Node, int Position) FindMachineBuffer(SceneInterestManager interest, uint component)
    {
        var tables = _transport.Tables;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == component / 100 &&
            n.SceneName == interest.CurrentScene && (tables.FactoryMachines.ContainsKey(n.TemplateId) || tables.FactoryMiners.ContainsKey(n.TemplateId)));
        if (node == null) return (null, 0);
        var wire = FactoryNodeBuilder.Build(node, tables, false);
        return (node, wire.ComponentPos.FirstOrDefault(p => p.Value == component).Key);
    }

    // ── Shared Operation Plumbing & Story Provisions ─────────────────────────

    public async Task SyncFactoryStoryProvisionsAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        // Original English line3D255CE8C33B9B6F explicitly says the CON-Term
        // FABPORT beacon is already in the Bag. Restore that missing provision,
        // not arbitrary items requested by CheckBuildingStateInArea objectives.
        const string quest = "mission_mai_e1m9_q#d0d80g", item = "item_port_sp_workshop_1";
        const string claim = "story-provision:3D255CE8C33B9B6F:" + item;
        if (!interest.Missions.IsQuestProcessing(quest) || interest.CurrentScene != "map01_lv001" ||
            interest.Inventory.FactorySupplyClaims.Contains(claim))
            return;
        var before = interest.ExportInventorySave();
        var grids = new List<ScdItemGrid>();
        bool alreadyOwned = interest.Inventory.GetTotalCount(item) > 0 || interest.Inventory.FactoryNodes.Any(n =>
            tables.TryGetBuildingItemId(n.TemplateId, out var buildingItem) && buildingItem == item);
        if (!alreadyOwned && !interest.Inventory.TryAddStoryBeacon(item, tables, grids)) return;
        interest.Inventory.FactorySupplyClaims.Add(claim);
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            interest.Inventory.LoadFromSave(before, tables);
            return;
        }
        if (grids.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                InventoryManager.BuildSyncModifyPacket(bagGrids: grids, isNew: true));
    }

    public static Task RejectFactoryOpAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string message) =>
        ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = request.Index,
            OpType = request.OpType,
            RetCode = (int)FactoryOpRetCode.Fail,
            ErrMessage = message
        });

    public bool SaveFactoryRequest(SceneInterestManager interest, CsFactoryOp request, CsHead head,
        uint nodeId = 0, ulong connectionIndex = 0)
    {
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave())) return false;
        if (head.UpSeqId == 0) return true;
        using var bytes = new MemoryStream();
        Serializer.Serialize(bytes, request);
        string hash = Convert.ToHexString(SHA256.HashData(bytes.ToArray()));
        var cache = _factoryReplies.GetOrCreateValue(interest);
        if (cache.Count >= 256) cache.Remove(cache.Keys.First());
        cache[head.UpSeqId] = (hash, new SavedFactoryReceipt(hash, nodeId, connectionIndex));
        return true;
    }

    public async Task<bool> CommitFactoryOperationAsync(SessionContext ctx, CsHead head, CsFactoryOp request,
        InventorySaveState before, uint nodeId = 0, ulong connectionIndex = 0)
    {
        if (SaveFactoryRequest(ctx.Interest, request, head, nodeId, connectionIndex)) return true;
        ctx.Interest.Inventory.LoadFromSave(before, _transport.Tables);
        await RejectFactoryOpAsync(ctx, head, request, "Factory inventory could not be saved.");
        return false;
    }

    public async Task AdvanceQuestsAfterFactoryOpAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        await FactoryCraftAndTechHandler.SyncFactoryTechnologyAsync(ctx);
        await _progression.SyncOwnedItemDiscoveryAsync(ctx);
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var aggregate = new MissionUpdateResult();

        aggregate.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory, tables.Missions, _transport.LevelData, roleInfo, tables));
        aggregate.AbsorbChild(interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, roleInfo));
        aggregate.AbsorbChild(interest.Missions.EvaluateRepairConditions(interest.Inventory, tables.Missions, roleInfo));

        if (FactoryQuestSupplies.Ensure(interest.Inventory, interest.Missions, tables, _transport.LevelData))
        {
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            if (GetFactoryRegion(interest.CurrentScene) is { } region)
                await SyncFactoryPowerAsync(ctx, region);
        }
        if (aggregate.HasAnyChange)
        {
            await _events.DispatchMissionUpdateNotificationsAsync(ctx, aggregate, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    public bool FactoryFootprintFits(SceneInterestManager interest, string region, FactoryBuildingRangeDef range,
        ScdFactoryVector2Int grid, int direction, SavedFactoryNode? moving)
    {
        var bounds = _transport.LevelData.GetScene(interest.CurrentScene)?.FactoryRegions.FirstOrDefault(r => r.RegionId == region);
        var target = Rect(grid.X, grid.Y, direction, range);
        if (bounds == null || !bounds.BuildableRange.Any(r => target.Left >= r.X && target.Bottom >= r.Y &&
            target.Right <= (long)r.X + r.Width && target.Top <= (long)r.Y + r.Height)) return false;
        foreach (var other in interest.Inventory.FactoryNodes)
        {
            if (other == moving || other.SceneName != interest.CurrentScene) continue;
            var definition = _transport.Tables.GetFactoryNodeDefinition(other.TemplateId);
            if (definition.Kind == FactoryNodeKind.Hub || definition.Building.Range == null) continue;
            if (other.Belt is { } belt)
            {
                if (FactoryConveyor.Cells(belt.Points).Any(p => p.X >= target.Left && p.X < target.Right &&
                    p.Y >= target.Bottom && p.Y < target.Top)) return false;
                continue;
            }
            var occupied = Rect(other.GridX, other.GridY, other.Direction, definition.Building.Range);
            if (target.Left < occupied.Right && occupied.Left < target.Right &&
                target.Bottom < occupied.Top && occupied.Bottom < target.Top) return false;
        }
        return true;

        static (long Left, long Bottom, long Right, long Top) Rect(int x, int y, int dir, FactoryBuildingRangeDef r)
        {
            long left = (long)x + r.X, bottom = (long)y + r.Y;
            return (left, bottom, left + (dir % 2 == 0 ? r.Width : r.Height), bottom + (dir % 2 == 0 ? r.Height : r.Width));
        }
    }
}
