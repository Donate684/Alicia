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
    private readonly FactorySceneCapacity _sceneCapacity = new(transport);

    // Index is a reusable UI channel (e.g. CHANNEL_ITEM_TRANSFER), not a transaction ID.
    // Transport sequences restart on reconnect, so receipts belong to this session only.
    private readonly ConditionalWeakTable<SceneInterestManager,
        Dictionary<ulong, SavedFactoryReceipt>> _factoryReplies = new();

    public string? GetFactoryRegion(string sceneName) =>
        _transport.Tables.GetFactoryRegion(sceneName, _transport.LevelData.GetScene(sceneName));

    public string? HomeFactoryRegion => _transport.Tables.FactoryRegions.Values
        .Where(r => _transport.Tables.FactoryMapRegions.ContainsKey(r.LevelId))
        .OrderBy(r => r.RegionId, StringComparer.Ordinal).Select(r => r.RegionId).FirstOrDefault();

    public string ToFactoryWireRegion(string region) => _transport.Tables.FactoryRegions.ContainsKey(region)
        ? ClientBootstrapRegionName : throw new InvalidDataException($"Unknown logical factory region '{region}'.");

    internal SavedFactoryReceipt? GetFactoryReceipt(SceneInterestManager interest, ulong sequence) =>
        sequence != 0 && _factoryReplies.TryGetValue(interest, out var cache) ? cache.GetValueOrDefault(sequence) : null;

    internal void ClearFactoryReceipts(SceneInterestManager interest) => _factoryReplies.Remove(interest);

    internal static string HashFactoryRequest(CsFactoryOp request)
    {
        using var canonicalRequest = new MemoryStream();
        Serializer.Serialize(canonicalRequest, request);
        return Convert.ToHexString(SHA256.HashData(canonicalRequest.GetBuffer().AsSpan(0, (int)canonicalRequest.Length)));
    }

    // ── Context & Power Projection ───────────────────────────────────────────

    public ScFactorySyncContext BuildFactorySyncContext(SceneInterestManager interest)
    {
        var bootstrap = FactoryBootstrap.Ensure(interest.Inventory, _transport.Tables, _transport.LevelData, interest.CurrentScene);
        bool suppliesChanged = FactoryQuestSupplies.Ensure(interest.Inventory, interest.Missions, _transport.Tables, _transport.LevelData);
        if (bootstrap.Changed || suppliesChanged)
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        return BuildClientBootstrapContext(interest);
    }

    internal (ScFactorySyncContext Context, List<ScFactorySyncRegionNodes> RegionNodes) BuildFactorySyncPackets(
        SceneInterestManager interest)
    {
        var context = BuildFactorySyncContext(interest);
        var separateNodes = interest.Inventory.FactoryNodes
            .Where(n => n.RepairId.Length > 0 && _transport.Tables.FactoryHubs.ContainsKey(n.TemplateId) ||
                _transport.Tables.FactorySoils.ContainsKey(n.TemplateId))
            .Select(n => n.NodeId).ToHashSet();
        var regionNodes = new List<ScFactorySyncRegionNodes>();
        foreach (var region in context.Regions)
        {
            var additions = region.Nodes.Where(n => separateNodes.Contains(n.NodeId)).ToList();
            if (additions.Count == 0) continue;
            // Packet 219 registers physical hubs and soil separately. Soil has no
            // connections, and keeping it out of 201 leaves room for large factories.
            region.Nodes.RemoveAll(n => separateNodes.Contains(n.NodeId));
            regionNodes.Add(new() { Name = region.Name, Nodes = additions });
        }
        return (context, regionNodes);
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
        world.Nodes.RemoveAll(n => n.NodeId != 1 && n.NodeType != 2 && !physical.Contains(n.NodeId) &&
            tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub);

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
                MainMesh = _sceneCapacity.BuildMainMesh(interest.Inventory, source.LevelId),
                Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == source.LevelId).Select(BuildSyncConnection).ToList(),
                Bandwidth = _sceneCapacity.BuildCapacity(interest, source.LevelId, nodes)
            });
        }

        string? activeRegion = GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion;
        world.Blackboard = BuildFactoryBlackboard(interest, activeRegion);
        return context;
    }

    private ScFactorySyncContext BuildHomeFactoryCompatibilityContext(SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var powered = FactoryPowerGraph.Evaluate(interest.Inventory.FactoryNodes, interest.Inventory.FactoryConnections, tables).PoweredNodes;
        var staff = FactoryStaffHandler.BuildHubSkillBoards(interest, tables);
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
                        .. interest.Inventory.FactoryNodes.Where(n => n.NodeId != 1).Select(n => FactoryNodeBuilder.Build(n, tables,
                            powered.Contains(n.NodeId), FactoryPowerGraph.Consumption(n, tables, staff))),
                        new ScdFactorySyncNode
                        {
                            NodeId = 900001,
                            NodeType = 2, // FCNodeType.Bus
                            TemplateId = string.Empty,
                            Transform = new()
                            {
                                Position = new(-2, -72),
                                Direction = 0,
                                SceneName = "map01_lv001",
                                Mesh = new() { MeshType = 0, Points = [new(-2, -72), new(69, -71)] }
                            },
                            ComponentPos = new() { [12] = 90000101 }, // FCComponentPos.Bus
                            Components = [new() { ComponentId = 90000101, ComponentType = 3 }] // FCComponentType.Bus
                        },
                        new ScdFactorySyncNode
                        {
                            NodeId = 900002,
                            NodeType = 2, // FCNodeType.Bus
                            TemplateId = string.Empty,
                            Transform = new()
                            {
                                Position = new(-2, -72),
                                Direction = 0,
                                SceneName = "map01_lv001",
                                Mesh = new() { MeshType = 0, Points = [new(-2, -72), new(-1, -1)] }
                            },
                            ComponentPos = new() { [12] = 90000201 }, // FCComponentPos.Bus
                            Components = [new() { ComponentId = 90000201, ComponentType = 3 }] // FCComponentType.Bus
                        }
                    ],
                    Scenes =
                    [
                        new ScdFactorySyncScene
                        {
                            Name = "map01_lv001",
                            Level = FactoryTechnology.RegionLevel(interest.Inventory, tables, "map01_lv001"),
                            MainMesh = _sceneCapacity.BuildMainMesh(interest.Inventory, "map01_lv001"),
                            Connections =
                            [
                                .. interest.Inventory.FactoryConnections
                                    .Where(c => string.IsNullOrEmpty(c.SceneName) || string.Equals(c.SceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase))
                                    .Select(BuildSyncConnection)
                            ],
                            Bandwidth = _sceneCapacity.BuildCapacity(interest, "map01_lv001",
                                interest.Inventory.FactoryNodes.Where(n => n.SceneName == "map01_lv001"))
                        }
                    ]
                }
            ]
        };
    }

    internal Task SyncFactoryCapacityAsync(SessionContext ctx, string region)
    {
        string scene = _transport.Tables.FactoryRegions[region].LevelId;
        var nodes = ctx.Interest.Inventory.FactoryNodes.Where(n => n.SceneName == scene);
        return ctx.NotifyAsync(CmdId.ScFactoryModifyRegionScene, new ScFactoryModifyRegionScene
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = ToFactoryWireRegion(region),
            SceneName = scene,
            Level = FactoryTechnology.RegionLevel(ctx.Interest.Inventory, _transport.Tables, scene),
            MainMesh = _sceneCapacity.BuildMainMesh(ctx.Interest.Inventory, scene),
            Bandwidth = _sceneCapacity.BuildCapacity(ctx.Interest, scene, nodes)
        });
    }

    internal long GetPowerStorageCapacity(List<SavedFactoryNode> nodes, string? region)
    {
        var tables = _transport.Tables;
        if (region == null) return 0;
        if (region == HomeFactoryRegion)
            return nodes.Where(n => n.RepairId.Length == 0)
                .Sum(n => tables.FactoryHubs.GetValueOrDefault(n.TemplateId)?.PowerStorageCapacity ?? 0);

        string scene = tables.FactoryRegions[region].LevelId;
        long configuredCapacity = _transport.LevelData.GetScene(scene)?.FactoryRegions
            .FirstOrDefault(data => data.RegionId == region)?.PowerStorageCapacity ?? 0;
        // Side regions have no physical storage hub. Cap their configured reserve at one Protocol Core.
        long coreCapacity = tables.FactoryHubs.GetValueOrDefault("sp_hub_1")?.PowerStorageCapacity ?? 0;
        return Math.Clamp(configuredCapacity, 0, coreCapacity);
    }

    private long GetGridStorageCapacity(List<SavedFactoryNode> nodes, string region, bool linked) =>
        linked && region != HomeFactoryRegion ? 0 : GetPowerStorageCapacity(nodes, region);

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(SceneInterestManager interest, string? region)
    {
        var tables = _transport.Tables;
        var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, tables, out var linkedRegions,
            FactoryStaffHandler.BuildHubSkillBoards(interest, tables));
        return BuildFactoryBlackboard(interest.Inventory, region, network, linkedRegions);
    }

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(InventoryManager inventory, string? region,
        Dictionary<string, FactoryPowerState> network, Dictionary<string, IReadOnlyList<string>> linkedRegions)
    {
        var (power, stored, capacity) = GetGridSupply(inventory, region, network, linkedRegions);
        return new()
        {
            // The single wire world always uses the virtual inventory root.
            InventoryNodeId = 1,
            Power = new()
            {
                PowerGen = power.Generation,
                PowerCost = power.Consumption,
                PowerSaveMax = capacity,
                PowerSaveCurrent = stored / FactoryPowerReserve.FramesPerSecond,
                IsStopByPower = !FactoryPowerReserve.CanRun(stored, power)
            }
        };
    }

    internal (FactoryPowerState Power, long Stored) GetGridSupply(SceneInterestManager interest, string region)
    {
        var tables = _transport.Tables;
        var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, tables, out var links,
            FactoryStaffHandler.BuildHubSkillBoards(interest, tables));
        var (power, stored, _) = GetGridSupply(interest.Inventory, region, network, links);
        return (power, stored);
    }

    private (FactoryPowerState Power, long Stored, long Capacity) GetGridSupply(
        InventoryManager inventory, string? region, Dictionary<string, FactoryPowerState> network,
        Dictionary<string, IReadOnlyList<string>> links)
    {
        if (region == null) return (FactoryPowerState.Empty, 0, 0);
        var members = links.GetValueOrDefault(region) ?? [region];
        long stored = 0, capacity = 0;
        foreach (string member in members)
        {
            var nodes = inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == member).ToList();
            long localCapacity = GetGridStorageCapacity(nodes, member, members.Count > 1);
            stored += FactoryPowerReserve.Clamp(inventory.FactoryPowerReserveFrames.GetValueOrDefault(member), localCapacity);
            capacity += localCapacity;
        }
        return (FactoryPowerGraph.Combine(members.Select(m => network.GetValueOrDefault(m) ?? FactoryPowerState.Empty)), stored, capacity);
    }

    public async Task SyncFactoryPowerAsync(SessionContext ctx, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
        var staff = FactoryStaffHandler.BuildHubSkillBoards(interest, tables);
        var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, tables, out var linkedRegions, staff);
        var powered = network.Values.SelectMany(state => state.PoweredNodes).ToHashSet();
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = ToFactoryWireRegion(region),
            Components = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region ||
                    tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.PowerGate)
                .SelectMany(n => FactoryNodeBuilder.Build(n, tables,
                    powered.Contains(n.NodeId), FactoryPowerGraph.Consumption(n, tables, staff)).Components).ToList()
        });
        string wireRegion = ToFactoryWireRegion(region);
        var blackboard = BuildFactoryBlackboard(interest.Inventory, region, network, linkedRegions);
        await ctx.NotifyAsync(CmdId.ScFactoryModifyContext, new ScFactoryModifyContext
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            CurrentRegion = wireRegion,
            Regions = [new() { Name = wireRegion, Blackboard = blackboard }]
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModifyStatistic,
            FactoryStatistics.BuildNetwork(interest.Inventory, tables, region, network, linkedRegions));
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await SyncMachineFeedbackAsync(ctx, blackboard.Power);
        if (nodes.Any(n => tables.FactoryPowerStations.ContainsKey(n.TemplateId) && n.RemainingBurnProgress > 0))
            await FactoryCraftAndTechHandler.SyncPowerResearchAsync(ctx, tables.FactoryRegions[region].LevelId);
    }

    internal ScFactoryNetworkStatistics BuildNetworkStatistics(SceneInterestManager interest)
    {
        string? region = GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion;
        var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, _transport.Tables, out var links,
            FactoryStaffHandler.BuildHubSkillBoards(interest, _transport.Tables));
        return FactoryStatistics.BuildNetwork(interest.Inventory, _transport.Tables, region, network, links);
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
        var reply = BuildMachineFeedback(ctx.Interest, request);
        await ctx.SendAsync(CmdId.ScFactoryHs, head.UpSeqId, reply);
        // UI initialization emits the real client guide event; focus alone must never complete it.
    }

    private ScFactoryHs BuildMachineFeedback(SceneInterestManager interest, CsFactoryHsFb request)
    {
        var tables = _transport.Tables;
        var reply = new ScFactoryHs { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() };
        string? region = GetFactoryRegion(interest.CurrentScene);
        if (!request.Undo && region != null && (request.Name.Length == 0 || request.Name == region || request.Name == ClientBootstrapRegionName))
        {
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            var staff = FactoryStaffHandler.BuildHubSkillBoards(interest, tables);
            var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, tables, out var links, staff);
            var (power, stored, _) = GetGridSupply(interest.Inventory, region, network, links);
            bool gridCanRun = FactoryPowerReserve.CanRun(stored, power);
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryMedics.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId));
                reply.FbList.Add(new()
                {
                    ComponentId = wire.ComponentPos[FactoryHealTower.ComponentPosition],
                    HealTower = FactoryHealTower.Feedback(node, tables.FactoryMedics[node.TemplateId],
                        gridCanRun && power.PoweredNodes.Contains(node.NodeId))
                });
            }
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryPowerStations.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, false);
                reply.FbList.Add(new()
                {
                    ComponentId = wire.ComponentPos[FactoryBurnPower.BurnerComponent],
                    BurnPower = FactoryBurnPower.Feedback(node, tables, power.PoweredNodes.Contains(node.NodeId))
                });
            }
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryStoragers.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId));
                reply.FbList.Add(new()
                {
                    ComponentId = wire.ComponentPos[26],
                    CacheTransport = FactoryStashTransport.Feedback(node, tables.FactoryStoragers[node.TemplateId],
                        gridCanRun && power.PoweredNodes.Contains(node.NodeId))
                });
            }
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryMiners.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId));
                bool canRun = !FactoryMining.RequiresPower(node.TemplateId, tables) ||
                    (power.PoweredNodes.Contains(node.NodeId) && gridCanRun);
                bool active = !node.Disabled && canRun && !FactoryMining.Blocked(node, tables);
                reply.FbList.Add(new()
                {
                    ComponentId = wire.ComponentPos[16],
                    Collector = new()
                    {
                        // Reconstructed simulation remains60 frames/s; native UI consumes work per millisecond.
                        ProgressIncrPerMs = active ? FactoryMining.WireRate(FactoryMining.StaffSpeed(node, tables,
                            FactoryMining.ResolveItem(node, tables), staff.GetValueOrDefault(node.TemplateId)), tables) : 0,
                        CurrentProgress = FactoryMining.WireProgress(node.Machine?.Progress ?? 0, tables)
                    }
                });
                reply.FbList.Add(new() { ComponentId = wire.ComponentPos[26],
                    CacheTransport = FactoryMiningTransport.BuildFeedback(node, tables, canRun) });
            }
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId)))
            {
                if (!tables.FactoryNodeDefinitions.TryGetValue(node.TemplateId, out var def)) continue;
                if (def.Kind == FactoryNodeKind.BoxRouterM1)
                {
                    var wire = FactoryNodeBuilder.Build(node, tables, false);
                    reply.FbList.Add(new() { ComponentId = wire.ComponentPos[20], BoxRouterM1 = new() });
                }
                else if (def.Kind == FactoryNodeKind.BoxBridge)
                {
                    var wire = FactoryNodeBuilder.Build(node, tables, false);
                    reply.FbList.Add(new() { ComponentId = wire.ComponentPos[71], BoxBridge = new() });
                }
            }
        }
        return reply;
    }

    public async Task SyncMachineFeedbackAsync(SessionContext ctx, ScdFactorySyncBlackboardPower? power = null,
        bool includeMining = true)
    {
        var tables = _transport.Tables;
        List<uint> ids = ctx.Interest.Inventory.FactoryNodes.Where(n => n.SceneName == ctx.Interest.CurrentScene &&
            (tables.FactoryPowerStations.ContainsKey(n.TemplateId) || tables.FactoryMedics.ContainsKey(n.TemplateId) ||
                tables.FactoryStoragers.ContainsKey(n.TemplateId) || includeMining && tables.FactoryMiners.ContainsKey(n.TemplateId)))
            .Select(n => n.NodeId).ToList();
        if (ids.Count == 0 && power == null) return;
        var reply = ids.Count > 0
            ? BuildMachineFeedback(ctx.Interest, new() { NodeIdList = ids })
            : new ScFactoryHs { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() };
        // TAlpha's ModifyContext path handles topology and region switching. Only
        // the HS blackboard handler updates the power object held by the HUD.
        if (power != null)
            reply.Blackboard = new()
            {
                Power = new()
                {
                    IsStopByPower = power.IsStopByPower,
                    PowerCostSum = power.PowerCost,
                    PowerSaveMax = power.PowerSaveMax,
                    PowerSaveCurrent = power.PowerSaveCurrent,
                    PowerGenLastSec = power.PowerGen
                }
            };
        await ctx.NotifyAsync(CmdId.ScFactoryHs, reply);
    }

    private readonly record struct SimMachine(SavedFactoryNode Node, bool IsMiner, string ResolvedMinerItem, int MineSpeed, long RunThrough);

    internal bool IsFactoryTickDue(SceneInterestManager interest, long nowMs) =>
        interest.Inventory.FactoryNodes.Count > 0 &&
        (interest.FactoryFrame is not long previous ||
            GetSimulationFrame(nowMs) - previous >= 5 * FactoryPowerReserve.FramesPerSecond) &&
        GetFactoryRegion(interest.CurrentScene) != null;

    private static long GetSimulationFrame(long timestampMs) =>
        timestampMs * FactoryPowerReserve.FramesPerSecond / 1000;

    public async Task<bool> AdvanceFactoryAsync(SessionContext ctx, bool deferSave = false)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        // Reconstructed simulation rate; all wire timestamps remain epoch milliseconds.
        long now = GetSimulationFrame(Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds());
        long previous = interest.FactoryFrame ?? now;
        if (now < previous) return true;
        if (previous == now)
        {
            interest.FactoryFrame = now;
            return true;
        }

        var activeGroups = new List<(string Region, List<SavedFactoryNode> Nodes, FactoryPowerState Power,
            List<FactoryConveyor.Route> Routes, long Capacity)>();
        var staff = FactoryStaffHandler.BuildHubSkillBoards(interest, tables);
        var network = FactoryPowerGraph.EvaluateRegions(interest.Inventory, tables, out var linkedRegions, staff);
        bool anyBelts = false;
        foreach (var group in interest.Inventory.FactoryNodes.GroupBy(n => GetFactoryRegion(n.SceneName)))
        {
            if (group.Key == null) continue;
            var nodes = group.ToList();
            long capacity = GetGridStorageCapacity(nodes, group.Key, linkedRegions.ContainsKey(group.Key));
            if (capacity == 0 && !linkedRegions.ContainsKey(group.Key) && !nodes.Any(n => n.Machine != null || n.Belt?.Cargo.Length > 0 || n.StashCooldownFrames > 0 ||
                tables.FactoryMiners.ContainsKey(n.TemplateId) || tables.FactoryMedics.ContainsKey(n.TemplateId)))
                continue;
            var power = network[group.Key];
            var routes = FactoryConveyor.Resolve(nodes, tables, interest.Inventory.FactoryRepairedBuildings);
            if (routes.Count > 0) anyBelts = true;
            activeGroups.Add((group.Key, nodes, power, routes, capacity));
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

        var previousStates = new List<(SavedFactoryNode Node, SavedFactoryMachine? Machine, SavedFactoryBelt? Belt, string Fuel, long Progress)>();
        var previousHealCharges = new Dictionary<SavedFactoryNode, long>();
        var previousStashCooldowns = new Dictionary<SavedFactoryNode, long>();
        var factoryDepot = interest.Inventory.FactoryItems;
        var previousDepotCounts = new Dictionary<string, long?>(factoryDepot.Comparer);
        var reserve = interest.Inventory.FactoryPowerReserveFrames;
        var previousReserves = new Dictionary<string, long>();
        string? activeRegion = GetFactoryRegion(interest.CurrentScene);
        var statisticChanges = new FactoryStatistics.Changes();
        Action<string, long> recordProductivity = statisticChanges.Add;
        FactoryPowerState? statisticPower = null;
        bool powerUpdate = false, availabilityChanged = false;
        var changes = new Dictionary<string, List<ScdFactorySyncComponent>>();
        var powerResearchScenes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var grid in activeGroups.GroupBy(group => linkedRegions.GetValueOrDefault(group.Region)?[0] ?? group.Region))
        {
            var members = grid.OrderByDescending(member => member.Region == HomeFactoryRegion)
                .ThenBy(member => member.Region, StringComparer.Ordinal).ToList();
            var nodes = members.SelectMany(member => member.Nodes).ToList();
            var routes = members.SelectMany(member => member.Routes).ToList();
            var initialPower = FactoryPowerGraph.Combine(members.Select(member => member.Power));
            var power = initialPower;
            long capacity = members.Sum(member => member.Capacity);
            var initialReserves = members.ToDictionary(member => member.Region,
                member => FactoryPowerReserve.Clamp(reserve.GetValueOrDefault(member.Region), member.Capacity));
            long previousReserve = initialReserves.Values.Sum(), stored = previousReserve;
            bool activeGrid = members.Any(member => member.Region == activeRegion);
            var machines = new List<SimMachine>();
            var healTowers = new List<(SavedFactoryNode Node, FactoryMedicDef Definition)>();
            var burners = new HashSet<SavedFactoryNode>();
            var coolingStashes = new List<SavedFactoryNode>();
            var initialBelts = routes.ToDictionary(r => r.Node.NodeId, r => r.Node.Belt!);
            var beltSpacings = routes.Select(r => FactoryConveyor.CargoSpacing(r.Node, tables)).ToArray();
            foreach (var node in nodes)
            {
                bool isMiner = tables.FactoryMiners.ContainsKey(node.TemplateId);
                bool isMachine = !isMiner && tables.FactoryMachines.ContainsKey(node.TemplateId);
                bool isBurner = tables.FactoryPowerStations.ContainsKey(node.TemplateId);
                if (node.Belt != null || isMiner || isMachine || isBurner)
                {
                    previousStates.Add((node, node.Machine, node.Belt, node.CurrentBurnItemId, node.RemainingBurnProgress));
                    node.Machine = node.Machine?.Copy() ?? (isMiner || isBurner ? new() : null);
                    node.Belt = node.Belt?.Copy();
                }
                if (node.Disabled) continue;
                if (node.StashCooldownFrames > 0 && power.PoweredNodes.Contains(node.NodeId) && tables.FactoryStoragers.ContainsKey(node.TemplateId))
                    coolingStashes.Add(node);
                if (isBurner && power.PoweredNodes.Contains(node.NodeId)) burners.Add(node);
                if (power.PoweredNodes.Contains(node.NodeId) && tables.FactoryMedics.TryGetValue(node.TemplateId, out var medic))
                    healTowers.Add((node, medic));
                if (!isMiner && !isMachine) continue;
                string mineral = isMiner ? FactoryMining.ResolveItem(node, tables) : "";
                if (!isMiner || mineral.Length > 0 || FactoryMiningTransport.IsEnabled(node, tables))
                    machines.Add(new SimMachine(node, isMiner, mineral,
                        isMiner ? FactoryMining.StaffSpeed(node, tables, mineral, staff.GetValueOrDefault(node.TemplateId)) : 0, 0));
            }

            var changed = new HashSet<SavedFactoryNode>();
            var fuelRoutes = routes.Where(r => r.To != null && burners.Contains(r.To.Node)).ToArray();
            long baseGeneration = initialPower.Generation - burners.Sum(n => FactoryBurnPower.Generation(n, tables));
            var vacant = new HashSet<uint>(routes.Count);
            for (long segmentStart = previous; segmentStart < targetNow;)
            {
                IgniteBurners();
                power = power with { Generation = baseGeneration + burners.Sum(n => FactoryBurnPower.Generation(n, tables)) };
                long frames = targetNow - segmentStart;
                foreach (var burner in burners)
                    frames = Math.Min(frames, FactoryBurnPower.FramesRemaining(burner, tables));
                foreach (var route in fuelRoutes)
                {
                    if (FactoryBurnPower.Generation(route.To!.Node, tables) > 0) continue;
                    var belt = route.Node.Belt!;
                    // A new load cannot arrive sooner than its travel time.
                    frames = Math.Min(frames, Math.Max(1, belt.Cargo.Length == 0 ? route.Frames : belt.RemainingFrames));
                }

                var advance = FactoryPowerReserve.Advance(stored, capacity, power, frames);
                stored = advance.Stored;
                AdvanceSegment(segmentStart, segmentStart + frames, segmentStart + advance.PoweredFrames);
                foreach (var burner in burners)
                {
                    if (FactoryBurnPower.Generation(burner, tables) <= 0) continue;
                    FactoryBurnPower.Burn(burner, tables, frames);
                    changed.Add(burner);
                }
                segmentStart += frames;
            }
            IgniteBurners();
            power = power with { Generation = baseGeneration + burners.Sum(n => FactoryBurnPower.Generation(n, tables)) };
            // Keep the existing per-region save slots. Apply only the net change
            // to the shared reserve so splitting the grid conserves stored energy.
            long reserveDelta = stored - previousReserve;
            foreach (var member in members)
            {
                // Keep old side-region charge parked while the relay grid uses the core.
                if (member.Capacity == 0 && linkedRegions.ContainsKey(member.Region) && member.Region != HomeFactoryRegion)
                    continue;
                long raw = reserve.GetValueOrDefault(member.Region);
                long local = initialReserves[member.Region];
                long change = reserveDelta >= 0
                    ? Math.Min(reserveDelta, member.Capacity * FactoryPowerReserve.FramesPerSecond - local)
                    : -Math.Min(-reserveDelta, local);
                reserveDelta -= change;
                long updated = local + change;
                if (raw == updated) continue;
                previousReserves[member.Region] = raw;
                if (updated > 0) reserve[member.Region] = updated; else reserve.Remove(member.Region);
            }
            if (activeGrid)
            {
                statisticPower = power;
                availabilityChanged = FactoryPowerReserve.CanRun(previousReserve, initialPower) != FactoryPowerReserve.CanRun(stored, power);
                powerUpdate = availabilityChanged || power.Generation != initialPower.Generation || changed.Overlaps(burners) ||
                    FactoryPowerReserve.Percent(previousReserve, capacity) != FactoryPowerReserve.Percent(stored, capacity);
            }
            foreach (var (region, regionNodes, _, _, _) in members)
            {
                var components = regionNodes.Where(n => changed.Contains(n) && (n.Belt == null ||
                    FactoryConveyor.VisibleCargoChanged(initialBelts[n.NodeId], n.Belt))).OrderBy(n => n.NodeId)
                    .SelectMany(n => FactoryNodeBuilder.Build(n, tables, power.PoweredNodes.Contains(n.NodeId),
                        FactoryPowerGraph.Consumption(n, tables, staff)).Components).ToList();
                if (components.Count > 0) changes[region] = components;
            }

            void IgniteBurners()
            {
                foreach (var burner in burners)
                {
                    if (!FactoryBurnPower.TryIgnite(burner, tables, recordProductivity)) continue;
                    changed.Add(burner);
                    powerResearchScenes.Add(burner.SceneName);
                }
            }

            void AdvanceSegment(long segmentStart, long segmentEnd, long poweredThrough)
            {
                foreach (var stash in coolingStashes)
                {
                    long elapsed = Math.Min(stash.StashCooldownFrames, poweredThrough - segmentStart);
                    if (elapsed <= 0) continue;
                    previousStashCooldowns.TryAdd(stash, stash.StashCooldownFrames);
                    stash.StashCooldownFrames -= elapsed;
                    if (stash.StashCooldownFrames == 0) changed.Add(stash);
                }
                foreach (var (tower, medic) in healTowers)
                {
                    long previousCharge = tower.HealChargeFrames;
                    if (!FactoryHealTower.Advance(tower, medic, poweredThrough - segmentStart)) continue;
                    previousHealCharges.TryAdd(tower, previousCharge);
                    changed.Add(tower);
                }

                for (int i = 0; i < machines.Count; i++)
                {
                    var machine = machines[i];
                    long runThrough = machine.IsMiner && !FactoryMining.RequiresPower(machine.Node.TemplateId, tables)
                        ? segmentEnd : power.PoweredNodes.Contains(machine.Node.NodeId) ? poweredThrough : segmentStart;
                    machines[i] = machine with { RunThrough = runThrough };
                }

                // With no transport events all complete cycles can be settled arithmetically.
                // With belts, production precedes transport on each frame. Sorting routes by
                // stable ID arbitrates competition independently of save dictionary ordering.
                if (routes.Count == 0)
                {
                    for (int i = 0; i < machines.Count; i++)
                    {
                        var m = machines[i];
                        if (AdvanceSimMachine(m, tables, m.RunThrough - segmentStart, recordProductivity, factoryDepot, previousDepotCounts))
                            changed.Add(m.Node);
                    }
                }
                else
                {
                    for (long frame = segmentStart + 1; frame <= segmentEnd;)
                    {
                        var poweredDepot = frame <= poweredThrough ? factoryDepot : null;
                        if (!CanBeltActNow(routes, poweredDepot))
                        {
                            long nextOutput = ComputeMinFramesToNextOutput(machines, tables, frame);
                            if (nextOutput == long.MaxValue)
                                break;
                            if (nextOutput > 1)
                            {
                                long skip = nextOutput - 1;
                                for (int i = 0; i < machines.Count; i++)
                                {
                                    var m = machines[i];
                                    long work = Math.Min(skip, m.RunThrough - frame + 1);
                                    if (work > 0 && AdvanceSimMachine(m, tables, work, recordProductivity, factoryDepot, previousDepotCounts))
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
                            if (frame > m.RunThrough || !AdvanceSimMachine(m, tables, 1, recordProductivity, factoryDepot, previousDepotCounts))
                                continue;
                            changed.Add(m.Node);
                            active = true;
                        }

                        long tms = frame * 1000 / 60;
                        vacant.Clear();
                        for (int i = 0; i < routes.Count; i++)
                        {
                            var route = routes[i];
                            if (FactoryConveyor.CanLoad(route.Node.Belt!, route.Frames, beltSpacings[i], tms))
                                vacant.Add(route.Node.NodeId);
                        }

                        for (int i = 0; i < routes.Count; i++)
                            active |= FactoryConveyor.Step(routes[i], tables, tms, changed, vacant, poweredDepot, previousDepotCounts);

                        if (!active)
                            break;
                        frame++;
                    }
                }
            }
        }
        if (changes.Count == 0 && previousReserves.Count == 0 && previousStashCooldowns.Count == 0)
        {
            interest.FactoryStatistics.Record(targetNow / FactoryPowerReserve.FramesPerSecond, statisticChanges, activeRegion, statisticPower);
            return true;
        }
        // Buffer, belt and depot changes are checkpointed together, so a crash
        // cannot restore one side of a background transport without the other.
        if (deferSave)
            PlayerSaveManager.ScheduleFactoryState(interest.Uid, interest.Inventory);
        else if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            foreach (var (node, machine, belt, fuel, progress) in previousStates)
                (node.Machine, node.Belt, node.CurrentBurnItemId, node.RemainingBurnProgress) = (machine, belt, fuel, progress);
            foreach (var (node, charge) in previousHealCharges)
                node.HealChargeFrames = charge;
            foreach (var (stash, cooldown) in previousStashCooldowns)
                stash.StashCooldownFrames = cooldown;
            foreach (var (region, stored) in previousReserves)
                if (stored > 0) reserve[region] = stored; else reserve.Remove(region);
            foreach (var (item, count) in previousDepotCounts)
                if (count is long storedCount) factoryDepot[item] = storedCount; else factoryDepot.Remove(item);
            interest.FactoryFrame = previous;
            return false;
        }
        interest.FactoryStatistics.Record(targetNow / FactoryPowerReserve.FramesPerSecond, statisticChanges, activeRegion, statisticPower);
        if (previousDepotCounts.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, interest.Inventory.BuildSyncModifyPacket(stackables: new()
            {
                [ItemDepotType.Factory] = previousDepotCounts.Keys.ToDictionary(item => item, item => factoryDepot.GetValueOrDefault(item))
            }));
        if (!powerUpdate && changes.Count == 0) return true;
        foreach (var (region, components) in changes.Where(p => p.Value.Count > 0))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
            {
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(region),
                Components = components
            });
        if (changes.Values.Any(components => components.Count > 0))
            await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        if (powerUpdate)
        {
            var blackboard = BuildFactoryBlackboard(interest, activeRegion);
            await SyncMachineFeedbackAsync(ctx, blackboard.Power, includeMining: availabilityChanged);
        }
        else if (previousHealCharges.Keys.Any(node => node.SceneName == interest.CurrentScene) ||
            previousStashCooldowns.Keys.Any(node => node.SceneName == interest.CurrentScene && node.StashCooldownFrames == 0))
            await SyncMachineFeedbackAsync(ctx, includeMining: false);
        foreach (string scene in powerResearchScenes)
            await FactoryCraftAndTechHandler.SyncPowerResearchAsync(ctx, scene);
        return true;
    }

    private static bool AdvanceSimMachine(SimMachine m, TableAssetsLoader tables, long frames, Action<string, long> record,
        Dictionary<string, long> depot, Dictionary<string, long?> previousDepot)
    {
        if (frames <= 0 || m.Node.Machine == null) return false;
        if (m.IsMiner && FactoryMiningTransport.IsEnabled(m.Node, tables))
        {
            FactoryMiningTransport.Advance(m.Node, tables, frames, m.ResolvedMinerItem, record, depot, previousDepot, m.MineSpeed);
            return true;
        }
        return m.IsMiner
            ? FactoryMining.Advance(m.Node, tables, frames, m.ResolvedMinerItem, record, m.MineSpeed)
            : FactoryProduction.Advance(m.Node.Machine, m.Node.TemplateId, tables, frames, record);
    }

    private static bool CanBeltActNow(List<FactoryConveyor.Route> routes, Dictionary<string, long>? depot)
    {
        for (int i = 0; i < routes.Count; i++)
        {
            var r = routes[i];
            if (r.Node.Belt!.Cargo.Length > 0)
                return true;
            if (r.To != null && r.From is { DepotItem.Length: > 0 } source && depot?.GetValueOrDefault(source.DepotItem) > 0)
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

    private static long ComputeMinFramesToNextOutput(List<SimMachine> machines, TableAssetsLoader tables, long frame)
    {
        long minFrames = long.MaxValue;
        for (int i = 0; i < machines.Count; i++)
        {
            var m = machines[i];
            if (m.Node.Machine == null || frame > m.RunThrough) continue;
            long frames = m.IsMiner
                ? Math.Min(FactoryMining.FramesToNextCycle(m.Node, tables, m.ResolvedMinerItem, m.MineSpeed),
                    FactoryMiningTransport.FramesToTransfer(m.Node, tables))
                : FactoryProduction.FramesToNextCycle(m.Node.Machine, m.Node.TemplateId, tables);
            if (frames != long.MaxValue)
            {
                // Stop at the end of this machine's run even when only partial progress is possible.
                minFrames = Math.Min(minFrames, Math.Min(frames, m.RunThrough - frame + 2));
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
            n.SceneName == interest.CurrentScene && (tables.FactoryMachines.ContainsKey(n.TemplateId) ||
                tables.FactoryMiners.ContainsKey(n.TemplateId) || tables.FactoryPowerStations.ContainsKey(n.TemplateId)));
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
                interest.Inventory.BuildSyncModifyPacket(bagGrids: grids, isNew: true));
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
        string hash = HashFactoryRequest(request);
        var cache = _factoryReplies.GetOrCreateValue(interest);
        if (cache.Count >= 256) cache.Remove(cache.Keys.First());
        cache[head.UpSeqId] = new SavedFactoryReceipt(hash, nodeId, connectionIndex);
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

    internal async Task SyncReceiverCircuitsAsync(SessionContext ctx)
    {
        var scene = _transport.LevelData.GetScene(ctx.Interest.CurrentScene);
        await WarehouseTutorialCircuit.SyncAsync(ctx, scene, _events);
        await FactoryReceiverCircuit.SyncLogisticsAsync(ctx, scene);
        await FactoryReceiverCircuit.SyncQuarryAsync(ctx, scene);
    }

    public async Task AdvanceQuestsAfterFactoryOpAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        await SyncReceiverCircuitsAsync(ctx);
        await FactoryCraftAndTechHandler.SyncFactoryTechnologyAsync(ctx);
        await _progression.SyncOwnedItemDiscoveryAsync(ctx);
        await _progression.SyncOwnedBlueprintFormulasAsync(ctx);
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var aggregate = new MissionUpdateResult();

        aggregate.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory, tables.Missions, _transport.LevelData, roleInfo, tables));
        aggregate.AbsorbChild(interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, roleInfo));
        aggregate.AbsorbChild(interest.Missions.EvaluateRepairConditions(interest.Inventory, tables.Missions, roleInfo));
        aggregate.AbsorbChild(await interest.Missions.SyncEndgameProgressAsync(ctx, roleInfo));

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
        var target = FactoryGeometry.Footprint(grid.X, grid.Y, direction, range);
        if (bounds == null || !bounds.BuildableRange.Any(r => target.Left >= r.X && target.Bottom >= r.Y &&
            target.Right <= (long)r.X + r.Width && target.Top <= (long)r.Y + r.Height)) return false;
        foreach (var other in interest.Inventory.FactoryNodes)
        {
            if (other == moving || other.SceneName != interest.CurrentScene) continue;
            var definition = _transport.Tables.GetFactoryNodeDefinition(other.TemplateId);
            if (definition.Kind == FactoryNodeKind.Hub && other.RepairId.Length == 0 || definition.Building.Range == null) continue;
            if (other.Belt is { } belt)
            {
                if (FactoryConveyor.Cells(belt.Points).Any(p => p.X >= target.Left && p.X < target.Right &&
                    p.Y >= target.Bottom && p.Y < target.Top)) return false;
                continue;
            }
            var occupied = FactoryGeometry.Footprint(other.GridX, other.GridY, other.Direction, definition.Building.Range);
            if (target.Left < occupied.Right && occupied.Left < target.Right &&
                target.Bottom < occupied.Top && occupied.Bottom < target.Top) return false;
        }
        return true;
    }
}
