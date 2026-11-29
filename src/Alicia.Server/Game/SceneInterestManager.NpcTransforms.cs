using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    private readonly Dictionary<string, Dictionary<ulong, NpcTransform>> _npcTransforms = new(StringComparer.OrdinalIgnoreCase);

    public List<MoveObjectMoveInfo> ApplyNpcTransforms(SceneData? scene, IReadOnlyDictionary<ulong, NpcTransform> transforms)
    {
        var moves = new List<MoveObjectMoveInfo>();
        if (scene == null) return moves;
        foreach (var (id, transform) in transforms)
        {
            if (!scene.NpcsById.TryGetValue(id, out var npc)) continue;
            if (!_npcTransforms.TryGetValue(scene.SceneId, out var map)) _npcTransforms[scene.SceneId] = map = [];
            if (map.TryGetValue(id, out var old) && Same(old.Position, transform.Position) && Same(old.Rotation, transform.Rotation)) continue;
            map[id] = transform.Copy();
            if (scene.SceneId.Equals(CurrentScene, StringComparison.OrdinalIgnoreCase) && _visible.ContainsKey(id))
            {
                _visible[id] = (npc.EntityType, GetNpcPosition(npc));
                moves.Add(new() { ObjId = id, MotionInfo = new() { Position = transform.Copy().Position, Rotation = transform.Copy().Rotation } });
            }
        }
        return moves;
    }

    private static bool Same(Vector a, Vector b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;
    public List<MoveObjectMoveInfo> GetStreamedNpcTransformMoves(IEnumerable<ulong> ids) => ids.Distinct()
        .Where(IsEntityVisible).Select(id => (Id: id, Transform: GetNpcTransform(id)))
        .Where(p => p.Transform != null)
        .Select(p => new MoveObjectMoveInfo { ObjId = p.Id, MotionInfo = new()
            { Position = p.Transform!.Copy().Position, Rotation = p.Transform.Copy().Rotation } }).ToList();
    private NpcTransform? GetNpcTransform(ulong id) => _npcTransforms.GetValueOrDefault(CurrentScene)?.GetValueOrDefault(id);
    private LvVector3 GetNpcPosition(LvNpc npc) => GetNpcTransform(npc.LevelLogicId) is { } t
        ? new() { X = t.Position.X, Y = t.Position.Y, Z = t.Position.Z } : npc.Position;

    private void LoadNpcTransforms(WorldSaveState world)
    {
        _npcTransforms.Clear();
        if (world.NpcTransformsByScene == null) return;
        foreach (var (scene, transforms) in world.NpcTransformsByScene)
            _npcTransforms[scene] = transforms.ToDictionary(p => p.Key, p => p.Value.Copy());
    }

    private Dictionary<string, Dictionary<ulong, NpcTransform>>? ExportNpcTransforms() => _npcTransforms.Count == 0 ? null :
        _npcTransforms.ToDictionary(p => p.Key, p => p.Value.ToDictionary(t => t.Key, t => t.Value.Copy()), StringComparer.OrdinalIgnoreCase);
}
