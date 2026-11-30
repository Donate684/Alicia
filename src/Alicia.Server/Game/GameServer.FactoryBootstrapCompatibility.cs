using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // TAlpha's native bootstrap was verified with this wire-world identifier.
    // Non-main authored regions share this fallback wire world; logical region IDs stay server-side.
    private const string ClientBootstrapRegionName = "test01";
    private ScFactorySyncContext BuildHomeFactoryCompatibilityContext(SceneInterestManager interest)
    {
        var powered = FactoryPowerGraph.Evaluate(interest.Inventory.FactoryNodes, interest.Inventory.FactoryConnections, _tables).PoweredNodes;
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
                        .. interest.Inventory.FactoryNodes.Where(n => n.NodeId != 1).Select(n => FactoryNodeBuilder.Build(n, _tables, powered.Contains(n.NodeId)))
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

}
