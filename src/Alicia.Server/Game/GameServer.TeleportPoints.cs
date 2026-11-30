using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Original MarkState: Invisible=0, Inactive=1, Active=2. MapCtrl shows
    // Teleport only for Active Campfire markers; opening an actor alone is insufficient.
    private bool TryGetTeleportPoint(MapMarkInsDef mark, out LvInteractive? actor)
    {
        actor = null;
        var scene = _levelData.GetScene(mark.LevelId);
        if (scene == null || !scene.InteractivesById.TryGetValue(mark.LogicId, out var candidate) ||
            candidate.EntityDataIdKey != "int_campfire") return false;
        string? originalId = candidate.Properties.FirstOrDefault(p => p.Key == "mark_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (originalId != mark.MarkInsId) return false;
        actor = candidate;
        return true;
    }

    private bool IsTeleportPointOpen(SceneInterestManager interest, MapMarkInsDef mark)
    {
        if (!TryGetTeleportPoint(mark, out var actor)) return false;
        var properties = interest.GetInteractiveProperties(mark.LevelId, mark.LogicId);
        if (properties?.TryGetValue("is_enabled", out var enabled) == true)
            return enabled.ValueBoolList.FirstOrDefault();
        return LevelScriptManager.ConvertProperties(actor!.Properties).GetValueOrDefault("is_enabled")?.ValueBoolList.FirstOrDefault() == true;
    }

    private SceneMapMark BuildTeleportPointMark(SceneInterestManager interest, MapMarkInsDef mark) => new()
    {
        MarkInstId = mark.MarkInsId, IsStatic = true, MarkInfoId = mark.MarkInfoId,
        MarkState = IsTeleportPointOpen(interest, mark) ? 2 : mark.DefaultState,
        SceneName = mark.LevelId, Position = mark.Pos == null ? new() : new(mark.Pos.X, mark.Pos.Y, mark.Pos.Z)
    };

    private async Task SyncActivatedTeleportPointAsync(Stream stream, SceneInterestManager interest,
        LvInteractive actor, CancellationToken ct)
    {
        var marks = _tables.MapMarks.Values.Where(m => m.LevelId == interest.CurrentScene &&
            m.LogicId == actor.LevelLogicId && TryGetTeleportPoint(m, out _))
            .Select(m => BuildTeleportPointMark(interest, m)).ToList();
        if (marks.Count == 0) return;
        await SendPacketAsync(stream, CmdId.ScSceneMapMarkModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSceneMapMarkModify { ChangedList = marks }, ct);
    }
}
