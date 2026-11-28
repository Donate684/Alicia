using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    // Factory interactive actors belong to this player's inventory, never to shared level data.
    private IEnumerable<LvInteractive> EnumerateSceneInteractives(SceneData scene) =>
        scene.Interactives.Concat(Inventory.FactoryNodes
            .Where(n => string.Equals(n.SceneName, scene.SceneId, StringComparison.OrdinalIgnoreCase))
            .Select(BuildFactoryInteractive).OfType<LvInteractive>());

    private static LvInteractive? BuildFactoryInteractive(SavedFactoryNode node)
    {
        if (node.InteractiveObjectId == 0 || string.IsNullOrEmpty(node.InteractiveTemplateId) || node.WorldPosition == null)
            return null;
        return new LvInteractive
        {
            LevelLogicId = node.InteractiveObjectId,
            EntityType = 32,
            EntityDataIdKey = node.InteractiveTemplateId,
            Position = new() { X = node.WorldPosition.X, Y = node.WorldPosition.Y, Z = node.WorldPosition.Z },
            Rotation = new() { X = node.WorldRotation?.X ?? 0, Y = node.WorldRotation?.Y ?? 0, Z = node.WorldRotation?.Z ?? 0 },
            // Native FactoryBuildingWrapperComponent.OnInit reads this UInt from the
            // actor blackboard before OnFactoryInstSetup. InteractiveObject is not enough.
            Properties = [new() { Key = "factory_inst_id", Value = new() { Type = 17,
                ValueArray = [new() { ValueBit64 = node.NodeId }] } }]
        };
    }

    public ScObjectEnterView? RevealFactoryInteractive(SavedFactoryNode node)
    {
        var actor = BuildFactoryInteractive(node);
        if (actor == null || _visible.ContainsKey(actor.LevelLogicId)) return null;
        MergeDefaultInteractiveProperties(actor);
        _visible[actor.LevelLogicId] = (actor.EntityType, actor.Position);
        return new ScObjectEnterView { SceneName = CurrentScene, SceneId = CurrentSceneId,
            Detail = new() { InteractiveList = [ToSceneInteractive(actor)] } };
    }
}
