using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class PoweredDoorState
{
    private const string SwitchTemplate = "int_eswitch_experbase_wpower";
    private const string DoorTemplate = "int_edoor_experbase_v1";

    internal static async Task SyncAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events, ulong? changedSource = null)
    {
        var player = ctx.Interest;
        if (scene == null || scene.SceneId != player.CurrentScene || player.PendingTeleportOnSceneLoad) return;

        var sources = changedSource is { } sourceId
            ? scene.InteractivesById.TryGetValue(sourceId, out var actor) ? [actor] : Enumerable.Empty<LvInteractive>()
            : scene.Interactives;
        var changes = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
        foreach (var source in sources)
        {
            if (source.EntityDataIdKey != SwitchTemplate || player.IsEntityDead(source.LevelLogicId) ||
                source.ComponentProperties.GetValueOrDefault("ElectricNode") is not { } node ||
                node.FirstOrDefault(p => p.Key == "power_generated")?.Value is not { Type: 3, ValueArray: [{ ValueBit64: > 0 }] } ||
                !player.TryGetInteractiveBool(source.LevelLogicId, "is_on", out bool powered)) continue;

            foreach (ulong id in Connections(source))
            {
                if (scene.InteractivesById.GetValueOrDefault(id) is not { EntityDataIdKey: DoorTemplate } door ||
                    player.IsEntityDead(id) || player.IsRetiredStoryEntity(door) ||
                    scene.Interactives.Any(other => other.LevelLogicId != source.LevelLogicId && Connections(other).Contains(id))) continue;
                bool current = player.TryGetInteractiveBool(id, "is_opened", out bool open) && open;
                if (current != powered)
                    changes[id] = new() { ["is_opened"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [powered] } };
            }
        }
        if (changes.Count == 0) return;

        var before = changes.Keys.ToDictionary(id => id, player.SnapshotInteractiveProperties);
        foreach (var (id, delta) in changes)
            player.UpdateInteractiveProperties(id, delta);
        if (!PlayerSaveManager.TrySaveWorld(player.Uid, player.ExportWorldSave()))
        {
            foreach (var (id, previous) in before)
                player.RestoreInteractiveProperties(id, previous);
            return;
        }

        foreach (var (id, delta) in changes)
        {
            if (player.IsEntityVisible(id))
                await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                    { SceneName = scene.SceneId, Id = id, Properties = delta, ClientOperate = false });
            await events.ProcessInteractivePropertyChangedAsync(ctx, scene.SceneId, id, delta);
        }
    }

    private static IEnumerable<ulong> Connections(LvInteractive source) =>
        source.ComponentProperties.GetValueOrDefault("ElectricNode")?.FirstOrDefault(p => p.Key == "connected_node_list")?.Value is { Type: 14 } links
            ? links.ValueArray.Where(entry => entry.ValueBit64 > 0).Select(entry => (ulong)entry.ValueBit64).Distinct()
            : [];
}
