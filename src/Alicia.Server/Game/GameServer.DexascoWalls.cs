using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    internal const string DexascoScene = "map01_lv002";
    internal const int DexascoScript = 1;
    internal const ulong DexascoBoss = 975;

    [ProtoContract]
    internal sealed class SpawnInteractiveRequest
    {
        [ProtoMember(1)] public int SpawnType { get; set; }
        [ProtoMember(2)] public string Template { get; set; } = "";
        [ProtoMember(3)] public ulong BaseId { get; set; }
        [ProtoMember(4)] public Vector? Position { get; set; }
        [ProtoMember(5)] public Vector? Rotation { get; set; }
        [ProtoMember(6)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
        [ProtoMember(7)] public int SourceScriptId { get; set; }
    }

    internal static bool IsDexascoWall(ulong id) => id is 937 or 935 or 933 or 973;

    private async Task HandleSpawnInteractiveAsync(Stream stream, byte[] body, SceneInterestManager player, CancellationToken ct)
    {
        var request = Serializer.Deserialize<SpawnInteractiveRequest>(new MemoryStream(body));
        if (request.SourceScriptId != DexascoScript || request.SpawnType != 1 ||
            !IsDexascoWall(request.BaseId) || request.Template.Length != 0 || request.Position != null ||
            request.Rotation != null || request.Properties.Count != 0 ||
            GetActiveDexascoArena(player) is not { } scene || !IsDexascoWallSource(scene, request.BaseId)) return;

        // The client's OnScriptStart can send all four requests before its next movement packet.
        if (!scene.ScriptsById[DexascoScript].StartShapeList.Any(shape => LevelScriptManager.ShapeContains(shape, player.Position)))
        {
            player.Visibility.QueueTemporaryInteractive(request.BaseId);
            return;
        }
        await SpawnDexascoWallAsync(stream, player, scene, scene.InteractivesById[request.BaseId], ct);
    }

    private SceneData? GetActiveDexascoArena(SceneInterestManager player)
    {
        if (player.CurrentScene != DexascoScene || !player.IsAuthenticated || player.PendingTeleportOnSceneLoad ||
            player.AwaitingInitialSceneLoad || player.IsEntityDead(DexascoBoss) ||
            player.Missions.GetScriptQuestState("mission_mai_e1m7_q6", _tables.Missions) == 3 ||
            player.LevelScripts.GetScriptState(DexascoScene, DexascoScript) != LevelScriptState.Active ||
            _levelData.GetScene(DexascoScene) is not { } scene ||
            !scene.ScriptsById.ContainsKey(DexascoScript)) return null;
        return scene;
    }

    private static bool IsDexascoWallSource(SceneData scene, ulong id) =>
        scene.InteractivesById.GetValueOrDefault(id) is { DefaultHide: true, EntityDataIdKey: "int_enemy_0017_wall" };

    private async Task FlushDexascoWallsAsync(Stream stream, SceneInterestManager player, CancellationToken ct)
    {
        if (!player.Visibility.HasQueuedTemporaryInteractives || GetActiveDexascoArena(player) is not { } scene ||
            !scene.ScriptsById[DexascoScript].StartShapeList.Any(shape => LevelScriptManager.ShapeContains(shape, player.Position))) return;

        foreach (ulong origin in player.Visibility.TakeQueuedTemporaryInteractives())
            if (IsDexascoWall(origin) && IsDexascoWallSource(scene, origin))
                await SpawnDexascoWallAsync(stream, player, scene, scene.InteractivesById[origin], ct);
    }

    private async Task SpawnDexascoWallAsync(Stream stream, SceneInterestManager player, SceneData scene, LvInteractive wall,
        CancellationToken ct)
    {
        if (!player.Visibility.TryTrackTemporaryInteractive(scene, wall.LevelLogicId, out ulong id)) return;
        var interactive = EntityDemandAndJournalTracker.ToSceneInteractive(wall, LevelScriptManager.ConvertProperties(wall.Properties));
        interactive.CommonInfo!.Id = id;
        interactive.CommonInfo.BelongLevelScriptId = DexascoScript;
        await SendEntityEnterAsync(stream, player, new ScObjectEnterView
        {
            SceneName = DexascoScene, SceneId = player.CurrentSceneId,
            Detail = new() { InteractiveList = [interactive] }
        }, Interlocked.Increment(ref _serverNotifySeqId), ct);
    }

    internal static async Task ClearDexascoWallsAsync(SessionContext ctx)
    {
        if (ctx.Interest.CurrentScene != DexascoScene) return;
        foreach (ulong id in ctx.Interest.Visibility.ClearTemporaryInteractives())
            await ctx.NotifyAsync(CmdId.ScSceneDestroyEntity, new ScSceneDestroyEntity
                { SceneName = DexascoScene, Id = id, Reason = 0 });
    }
}
