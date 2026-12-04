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
                MainMesh = BuildMainMesh(source.LevelId),
                Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == source.LevelId).Select(BuildSyncConnection).ToList(),
                Bandwidth = BuildFactoryCapacity(interest, source.LevelId, nodes)
            });
        }

        string? activeRegion = GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion;
        var activeNodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == activeRegion).ToList();
        world.Blackboard = BuildFactoryBlackboard(interest.Inventory, activeNodes, activeRegion,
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
                            MainMesh = BuildMainMesh("map01_lv001"),
                            Connections =
                            [
                                .. interest.Inventory.FactoryConnections
                                    .Where(c => string.IsNullOrEmpty(c.SceneName) || string.Equals(c.SceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase))
                                    .Select(BuildSyncConnection)
                            ],
                            Bandwidth = BuildFactoryCapacity(interest, "map01_lv001",
                                interest.Inventory.FactoryNodes.Where(n => n.SceneName == "map01_lv001"))
                        }
                    ]
                }
            ]
        };
    }

    internal ScdFactorySyncSceneBandwidth BuildFactoryCapacity(SceneInterestManager interest, string scene,
        IEnumerable<SavedFactoryNode> nodes)
    {
        var tables = _transport.Tables;
        // The Hub and Valley Pass support construction without a scanner upgrade.
        // Their original starting quotas are unavailable. Use the Research Park's
        // single-area allowance as Alicia's baseline for these two maps.
        var (startingBandwidth, startingSpecialBuildings) = scene switch
        {
            "map01_lv001" or "map01_lv002" => (50, 12),
            _ => (0, 0)
        };
        var capacity = new ScdFactorySyncSceneBandwidth { Max = startingBandwidth, SpMax = startingSpecialBuildings };
        foreach (var area in tables.SceneAreas.Values)
        {
            if (area.SceneId != scene || !interest.UnlockedSceneAreas.Contains(area.AreaId)) continue;
            capacity.Max += area.Bandwidth;
            capacity.SpMax += area.SpecialBuildingCount;
        }

        if (tables.SceneCollectionItems.TryGetValue(scene, out var collection) &&
            _transport.LevelData.GetScene(scene) is { } data)
        {
            foreach (var item in collection.Items.Where(item => item.ExtraBandwidth > 0 || item.ExtraSpecialBuildings > 0))
            {
                int count = Math.Min(item.MaxCount, interest.Collectibles.CountItem(data, item.ItemId));
                capacity.Max += count * item.ExtraBandwidth;
                capacity.SpMax += count * item.ExtraSpecialBuildings;
            }
        }

        var mainMesh = BuildMainMesh(scene);
        foreach (var node in nodes)
        {
            if (!tables.FactoryBuildings.TryGetValue(node.TemplateId, out var building)) continue;
            if (building.Range is { } range && mainMesh.Count > 0)
            {
                var footprint = FactoryGeometry.Footprint(node.GridX, node.GridY, node.Direction, range);
                if (mainMesh.Any(core => footprint.Left >= core.X && footprint.Bottom >= core.Y &&
                    footprint.Right <= (long)core.X + core.W && footprint.Top <= (long)core.Y + core.H))
                    continue;
            }
            capacity.Current += building.Bandwidth;
            // FacMiniPowerContent uses the special quota for FacBuildingType.TravelPole (16).
            if (building.Type == 16) capacity.SpCurrent++;
        }
        return capacity;
    }

    private List<ScdFactoryRectInt> BuildMainMesh(string scene)
    {
        if (_transport.Tables.FactoryMapRegions.TryGetValue(scene, out var map))
            return map.List.Where(area => area.Level == 1).Select(area =>
                new ScdFactoryRectInt { X = area.PosX, Y = area.PosY, W = area.RangeW, H = area.RangeH }).ToList();
        return _transport.LevelData.GetScene(scene)?.FactoryRegions
            .Where(region => region.IsMainRegion)
            .SelectMany(region => region.BuildableRange).Where(area => area.Level <= 1)
            .Select(area => new ScdFactoryRectInt { X = area.X, Y = area.Y, W = area.Width, H = area.Height })
            .ToList() ?? [];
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
            Level = 1,
            Bandwidth = BuildFactoryCapacity(ctx.Interest, scene, nodes)
        });
    }

    private long GetPowerStorageCapacity(List<SavedFactoryNode> nodes, string? region)
    {
        var tables = _transport.Tables;
        if (region == null) return 0;
        if (region == HomeFactoryRegion)
            return nodes.Where(n => n.RepairId.Length == 0)
                .Sum(n => tables.FactoryHubs.GetValueOrDefault(n.TemplateId)?.PowerStorageCapacity ?? 0);

        string scene = tables.FactoryRegions[region].LevelId;
        return _transport.LevelData.GetScene(scene)?.FactoryRegions
            .FirstOrDefault(data => data.RegionId == region)?.PowerStorageCapacity ?? 0;
    }

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(InventoryManager inventory,
        List<SavedFactoryNode> nodes, string? region, FactoryPowerState power)
    {
        long capacity = GetPowerStorageCapacity(nodes, region);
        long stored = FactoryPowerReserve.Clamp(inventory.FactoryPowerReserveFrames.GetValueOrDefault(region ?? ""), capacity);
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
        string wireRegion = ToFactoryWireRegion(region);
        var blackboard = BuildFactoryBlackboard(interest.Inventory, nodes, region, power);
        await ctx.NotifyAsync(CmdId.ScFactoryModifyContext, new ScFactoryModifyContext
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            CurrentRegion = wireRegion,
            Regions = [new() { Name = wireRegion, Blackboard = blackboard }]
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await SyncMiningFeedbackAsync(ctx, blackboard.Power);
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
            long stored = FactoryPowerReserve.Clamp(interest.Inventory.FactoryPowerReserveFrames.GetValueOrDefault(region),
                GetPowerStorageCapacity(nodes, region));
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                tables.FactoryMiners.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId));
                bool active = !node.Disabled && power.PoweredNodes.Contains(node.NodeId) && FactoryPowerReserve.CanRun(stored, power) &&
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

    public async Task SyncMiningFeedbackAsync(SessionContext ctx, ScdFactorySyncBlackboardPower? power = null,
        bool includeMining = true)
    {
        List<uint> ids = includeMining ? ctx.Interest.Inventory.FactoryNodes.Where(n => n.SceneName == ctx.Interest.CurrentScene &&
            _transport.Tables.FactoryMiners.ContainsKey(n.TemplateId)).Select(n => n.NodeId).ToList() : [];
        if (ids.Count == 0 && power == null) return;
        var reply = ids.Count > 0
            ? BuildMiningFeedback(ctx.Interest, new() { NodeIdList = ids })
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

    private readonly record struct SimMachine(SavedFactoryNode Node, bool IsMiner, string ResolvedMinerItem);

    internal bool IsFactoryTickDue(SceneInterestManager interest, long nowMs) =>
        interest.Inventory.FactoryNodes.Count > 0 &&
        (interest.FactoryFrame is not long previous ||
            GetSimulationFrame(nowMs) - previous >= 5 * FactoryPowerReserve.FramesPerSecond) &&
        GetFactoryRegion(interest.CurrentScene) != null;

    private static long GetSimulationFrame(long timestampMs) =>
        timestampMs * FactoryPowerReserve.FramesPerSecond / 1000;

    public async Task<bool> AdvanceFactoryAsync(SessionContext ctx, bool deferPassiveReserve = false)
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
        bool anyBelts = false;
        foreach (var group in interest.Inventory.FactoryNodes.GroupBy(n => GetFactoryRegion(n.SceneName)))
        {
            if (group.Key == null) continue;
            var nodes = group.ToList();
            long capacity = GetPowerStorageCapacity(nodes, group.Key);
            if (capacity == 0 && !nodes.Any(n => n.Machine != null || n.Belt?.Cargo.Length > 0 || tables.FactoryMiners.ContainsKey(n.TemplateId)))
                continue;
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, tables);
            var routes = FactoryConveyor.Resolve(nodes, tables);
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

        var previousStates = new List<(SavedFactoryNode Node, SavedFactoryMachine? Machine, SavedFactoryBelt? Belt)>();
        var factoryDepot = interest.Inventory.FactoryItems;
        var previousDepotCounts = new Dictionary<string, long>(factoryDepot.Comparer);
        var reserve = interest.Inventory.FactoryPowerReserveFrames;
        var previousReserves = new Dictionary<string, long>();
        string? activeRegion = GetFactoryRegion(interest.CurrentScene);
        (string Region, List<SavedFactoryNode> Nodes, FactoryPowerState Power, bool AvailabilityChanged)? powerUpdate = null;
        var changes = new Dictionary<string, List<ScdFactorySyncComponent>>();
        bool powerAvailabilityChanged = false;
        foreach (var (region, nodes, power, routes, capacity) in activeGroups)
        {
            long previousReserve = reserve.GetValueOrDefault(region);
            var (stored, poweredFrames) = FactoryPowerReserve.Advance(previousReserve, capacity, power, targetNow - previous);
            if (stored != previousReserve)
            {
                previousReserves[region] = previousReserve;
                if (stored > 0) reserve[region] = stored; else reserve.Remove(region);
                bool availabilityChanged = FactoryPowerReserve.CanRun(FactoryPowerReserve.Clamp(previousReserve, capacity), power) !=
                    FactoryPowerReserve.CanRun(stored, power);
                powerAvailabilityChanged |= availabilityChanged;
                if (region == activeRegion && (availabilityChanged ||
                    FactoryPowerReserve.Percent(previousReserve, capacity) != FactoryPowerReserve.Percent(stored, capacity)))
                    powerUpdate = (region, nodes, power, availabilityChanged);
            }
            long poweredThrough = previous + poweredFrames;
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
                    !power.PoweredNodes.Contains(node.NodeId) || poweredFrames == 0)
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
                for (int i = 0; i < machines.Count; i++)
                {
                    var m = machines[i];
                    if (AdvanceSimMachine(m, tables, poweredFrames))
                        changed.Add(m.Node);
                }
            }
            else
            {
                var vacant = new HashSet<uint>(routes.Count);
                for (long frame = previous + 1; frame <= targetNow;)
                {
                    var poweredDepot = frame <= poweredThrough ? factoryDepot : null;
                    if (!CanBeltActNow(routes, poweredDepot))
                    {
                        if (frame > poweredThrough) break;
                        long nextOutput = ComputeMinFramesToNextOutput(machines, tables);
                        if (nextOutput == long.MaxValue)
                            break;
                        if (nextOutput > 1)
                        {
                            long skip = Math.Min(poweredThrough - frame + 1, nextOutput - 1);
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
                    for (int i = 0; frame <= poweredThrough && i < machines.Count; i++)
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
                        active |= FactoryConveyor.Step(routes[i], tables, tms, changed, vacant, poweredDepot, previousDepotCounts);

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
        if (changes.Count == 0 && previousReserves.Count == 0) return true;
        // A passive tick may change charge without moving items, changing machine state
        // or switching power availability. Only that cache can be coalesced.
        bool passive = deferPassiveReserve && changes.Count == 0 && previousDepotCounts.Count == 0 &&
            !powerAvailabilityChanged && previousStates.All(state => state.Machine != null || state.Node.Machine == null);
        if (passive)
            PlayerSaveManager.ScheduleFactoryReserve(interest.Uid, reserve,
                message => _transport.Log("WARN", "Save", message));
        else if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave()))
        {
            foreach (var (node, machine, belt) in previousStates) (node.Machine, node.Belt) = (machine, belt);
            foreach (var (region, stored) in previousReserves)
                if (stored > 0) reserve[region] = stored; else reserve.Remove(region);
            foreach (var (item, count) in previousDepotCounts) factoryDepot[item] = count;
            interest.FactoryFrame = previous;
            return false;
        }
        if (previousDepotCounts.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, interest.Inventory.BuildSyncModifyPacket(stackables: new()
            {
                [ItemDepotType.Factory] = previousDepotCounts.Keys.ToDictionary(item => item, item => factoryDepot.GetValueOrDefault(item))
            }));
        if (powerUpdate == null && changes.Values.All(c => c.Count == 0)) return true;
        foreach (var (region, components) in changes.Where(p => p.Value.Count > 0))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
            {
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(region),
                Components = components
            });
        if (changes.Values.Any(components => components.Count > 0))
            await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        if (powerUpdate is { } update)
        {
            var blackboard = BuildFactoryBlackboard(interest.Inventory, update.Nodes, update.Region, update.Power);
            await SyncMiningFeedbackAsync(ctx, blackboard.Power, includeMining: update.AvailabilityChanged);
        }
        return true;
    }

    private static bool AdvanceSimMachine(SimMachine m, TableAssetsLoader tables, long frames)
    {
        if (m.Node.Machine == null) return false;
        return m.IsMiner
            ? FactoryMining.Advance(m.Node, tables, frames, m.ResolvedMinerItem)
            : FactoryProduction.Advance(m.Node.Machine, m.Node.TemplateId, tables, frames);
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

    internal Task SyncWarehouseCircuitAsync(SessionContext ctx) =>
        WarehouseTutorialCircuit.SyncAsync(ctx, _transport.LevelData.GetScene(ctx.Interest.CurrentScene), _events);

    public async Task AdvanceQuestsAfterFactoryOpAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        await SyncWarehouseCircuitAsync(ctx);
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
