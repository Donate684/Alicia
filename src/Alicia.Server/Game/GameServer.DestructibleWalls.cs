using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleDestructibleWallAsync(Stream stream, CsHead head, SceneInterestManager interest,
        LvInteractive actor, string eventName, CancellationToken ct)
    {
        // Original template gates default on either bomb-countdown skill. Its
        // OnPropertyChanged/OnEntityStart drives the is_broken animator state.
        // This is a persistent state transition, not removal of the actor.
        if (eventName != "default" || interest.IsEntityDead(actor.LevelLogicId) || !interest.IsEntityVisible(actor.LevelLogicId))
        { await ReplyAsync(); return; }
        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        bool broken = interest.TryGetInteractiveBool(actor.LevelLogicId, "is_broken", out bool value) && value;
        if (!broken)
        {
            // Build a detached candidate first; an IO failure must not publish or
            // retain a runtime break that disappears on reconnect.
            var world = interest.ExportWorldSave();
            if (!world.InteractivePropertiesByScene.TryGetValue(interest.CurrentScene, out var scene))
                world.InteractivePropertiesByScene[interest.CurrentScene] = scene = [];
            if (!scene.TryGetValue(actor.LevelLogicId, out var properties)) scene[actor.LevelLogicId] = properties = [];
            properties["is_broken"] = SavedDynamicParam.FromDynamic(delta["is_broken"]);
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, world))
            {
                OnLog?.Invoke("ERROR", "DestructibleWall", "Could not persist wall state; no break published.");
                await ReplyAsync(); return;
            }
            interest.UpdateInteractiveProperties(actor.LevelLogicId, delta);
        }
        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSceneUpdateInteractiveProperty { SceneName = interest.CurrentScene, Id = actor.LevelLogicId,
                Properties = delta, ClientOperate = false }, ct);
        await ReplyAsync();
        if (!broken)
            await ProcessInteractivePropertyChangedAsync(stream, interest, interest.CurrentScene, actor.LevelLogicId, delta, ct);

        Task ReplyAsync() => SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId,
            new ScSceneInteractiveEventTrigger(), ct);
    }
}
