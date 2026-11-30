using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    /// <summary>Invalidate only interactive presentation after native revival resets.
    /// Durable Show/Hide/death/properties and script state are unchanged.</summary>
    public ScObjectLeaveView? InvalidateRevivalInteractives(SceneData? scene)
    {
        if (scene == null || scene.SceneId != CurrentScene) return null;
        var ids = _visible.Keys.Where(id => FindSceneEntity(scene, id) is LvInteractive).ToList();
        var leave = new ScObjectLeaveView { SceneName = CurrentScene, SceneId = CurrentSceneId,
            ObjList = ids.Select(id => new LeaveObjectInfo { ObjId = id, ObjType = _visible[id].EntityType }).ToList() };
        foreach (ulong id in ids) _visible.Remove(id);
        _hasSwept = false; // Reconcile even if the player revives without moving.
        return ids.Count == 0 ? null : leave;
    }
}
