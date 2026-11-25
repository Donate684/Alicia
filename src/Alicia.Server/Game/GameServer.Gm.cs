using System;
using System.Globalization;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private ulong _gmSpawnEntityCounter = 900_000;

    public async Task<string> ExecuteGmCommandAsync(string command)
    {
        if (string.IsNullOrWhiteSpace(command))
            return "Empty command.";

        string[] parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string op = parts[0].ToLowerInvariant();

        if (op == "help")
            return "Commands: tp <x> <y> <z> | tp <scene> <x> <y> <z> | give <itemId> [count] | heal | spawn <templateId> [x y z] | pos | unlock | save | reload | cls";

        if (_sessions.IsEmpty)
            return "No active player session connected.";

        foreach (var (endpoint, session) in _sessions)
        {
            var stream = session.Stream;
            var interest = session.Interest;
            var ct = _cts?.Token ?? CancellationToken.None;

            switch (op)
            {
                case "pos":
                    return $"[{endpoint}] Scene='{interest.CurrentScene}' Pos=({interest.Position.X:F2}, {interest.Position.Y:F2}, {interest.Position.Z:F2})";

                case "heal":
                    await GmHealSquadAsync(stream, interest, ct);
                    return $"Healed all 4 squad operators (HP=1500, SP=1.0) for {endpoint}.";

                case "unlock":
                    await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, Interlocked.Increment(ref _serverNotifySeqId), new ScSyncAllUnlock
                    {
                        UnlockSystems =
                        [
                            0, 1, 2, 3, 4, 51, 52, 53, 54, 55, 56, 57, 58, 59,
                            101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114,
                            201, 202, 203, 251, 252, 301, 302, 303
                        ]
                    }, ct);
                    return $"Pushed ScSyncAllUnlock (all systems) to {endpoint}.";

                case "tp":
                    return await GmTeleportAsync(stream, interest, parts, ct);

                case "spawn":
                    return await GmSpawnMonsterAsync(stream, interest, parts, ct);

                case "give":
                    return await GmGiveItemAsync(stream, interest, parts, ct);

                case "save":
                    Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
                    Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
                    return $"Saved world & inventory state for UID '{interest.Uid}'.";

                default:
                    return $"Unknown GM command '{op}'. Type 'help' for usage.";
            }
        }

        return "No active session.";
    }

    private async Task GmHealSquadAsync(NetworkStream stream, SceneInterestManager interest, CancellationToken ct)
    {
        foreach (ulong id in new ulong[] { 1, 2, 3, 4 })
        {
            interest.CharStates[id] = (1500.0, 1.0f, false);
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = 1.0f }
            }, ct);
        }
    }

    private async Task<string> GmTeleportAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string[] parts,
        CancellationToken ct)
    {
        string scene = interest.CurrentScene;
        float x, y, z;

        if (parts.Length == 4 &&
            TryParseFloat(parts[1], out x) &&
            TryParseFloat(parts[2], out y) &&
            TryParseFloat(parts[3], out z))
        {
            // Intra-scene: tp x y z
        }
        else if (parts.Length >= 5 &&
                 TryParseFloat(parts[2], out x) &&
                 TryParseFloat(parts[3], out y) &&
                 TryParseFloat(parts[4], out z))
        {
            scene = parts[1];
        }
        else
        {
            return "Usage: tp <x> <y> <z> OR tp <scene> <x> <y> <z>";
        }

        var targetPos = new Vector(x, y, z);
        bool sceneChanged = !string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase);
        var sceneData = _levelData.GetScene(scene);

        if (sceneChanged)
        {
            interest.InitializeScene(sceneData, scene, interest.CurrentSceneId, targetPos, interest.Rotation, resetDead: true);
            await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId), new ScEnterSceneNotify
            {
                RoleId = 1,
                SceneName = scene,
                SceneId = interest.CurrentSceneId,
                Position = targetPos
            }, ct);
        }
        else
        {
            var (enterView, leaveView) = interest.UpdatePosition(sceneData, targetPos, interest.Rotation);
            if (enterView != null)
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enterView, ct);
            if (leaveView != null)
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leaveView, ct);

            await SendPacketAsync(stream, CmdId.ScSceneTeleport, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneTeleport
            {
                ObjIdList = [1, 2, 3, 4],
                SceneName = scene,
                Position = targetPos,
                Rotation = interest.Rotation,
                ServerTime = (uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
                TeleportReason = 1
            }, ct);
        }

        return $"Teleported player to '{scene}' ({x:F1}, {y:F1}, {z:F1}).";
    }

    private async Task<string> GmSpawnMonsterAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string[] parts,
        CancellationToken ct)
    {
        if (parts.Length < 2)
            return "Usage: spawn <templateId> [x y z] (e.g. spawn eny_0021_agmelee)";

        string templateId = parts[1];
        float x = interest.Position.X + 3.0f;
        float y = interest.Position.Y;
        float z = interest.Position.Z + 3.0f;

        if (parts.Length >= 5 &&
            TryParseFloat(parts[2], out float px) &&
            TryParseFloat(parts[3], out float py) &&
            TryParseFloat(parts[4], out float pz))
        {
            x = px;
            y = py;
            z = pz;
        }

        ulong entityId = Interlocked.Increment(ref _gmSpawnEntityCounter);
        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);

        await SendPacketAsync(stream, CmdId.ScObjectEnterView, seq, new ScObjectEnterView
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer
            {
                MonsterList =
                [
                    new SceneMonster
                    {
                        CommonInfo = new SceneObjectCommonInfo
                        {
                            Id = entityId,
                            TemplateId = templateId,
                            Position = new Vector(x, y, z),
                            Rotation = new Vector(0.0f, 0.0f, 0.0f),
                            Type = 16
                        }
                    }
                ]
            },
            HasExtraObject = false
        }, ct);

        return $"Spawned '{templateId}' (Id={entityId}) at ({x:F1}, {y:F1}, {z:F1}).";
    }

    private async Task<string> GmGiveItemAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string[] parts,
        CancellationToken ct)
    {
        if (parts.Length < 2)
            return "Usage: give <itemId> [count]";

        string itemId = parts[1];
        long count = 1;
        if (parts.Length >= 3 && (!long.TryParse(parts[2], out count) || count <= 0))
            return "Invalid item count.";

        if (_tables.Items.Count > 0 && !_tables.Items.ContainsKey(itemId))
            return $"Unknown itemId '{itemId}' in Item.json.";

        interest.StackableItems[itemId] = interest.StackableItems.GetValueOrDefault(itemId) + count;
        Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScItemBagSync, Interlocked.Increment(ref _serverNotifySeqId), new ScItemBagSync
        {
            Depot = new Dictionary<int, ScdItemDepot>
            {
                [1] = new ScdItemDepot(),
                [2] = new ScdItemDepot(),
                [3] = new ScdItemDepot(),
                [4] = new ScdItemDepot { StackableItems = new Dictionary<string, long>(interest.StackableItems) },
                [5] = new ScdItemDepot()
            },
            Bag = new ScdItemBag { GridLimit = 30 }
        }, ct);

        return $"Granted {count}x '{itemId}' (total={interest.StackableItems[itemId]}) and synced ItemBag.";
    }

    private static bool TryParseFloat(string s, out float value) =>
        float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}
