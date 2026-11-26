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
            return "Commands: tp <x> <y> <z> | tp <scene> <x> <y> <z> | give <itemId> [count] | level <1..100> | heal | spawn <templateId> [x y z] | pos | dump | unlock | prologue | freeroam | quest next | save | backup save [name] | backup load [name] | backup list | backup delete [name] | reload | cls";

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

                case "dump":
                {
                    string dumpPath = DumpStateToDisk(interest, endpoint);
                    string quests = string.Join(", ", interest.Missions.ActiveQuests.Values.Where(q => q.QuestState == 2).Select(q => q.QuestId));
                    return $"Dumped live state -> {dumpPath} | Scene='{interest.CurrentScene}' ({interest.Position.X:F1},{interest.Position.Y:F1},{interest.Position.Z:F1}) | Quests=[{quests}]";
                }

                case "heal":
                    await GmHealSquadAsync(stream, interest, ct);
                    return $"Healed {interest.OwnedChars.Count} squad operator(s) (HP=1500, SP=1.0) for {endpoint}.";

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

                case "level":
                case "setlevel":
                    return await GmSetLevelAsync(stream, interest, parts, ct);

                case "prologue":
                    return await GmPrologueAsync(stream, interest, ct);

                case "freeroam":
                    return await GmFreeroamAsync(stream, interest, ct);

                case "quest":
                    return await GmQuestAsync(stream, interest, parts, ct);

                case "save":
                    SaveAllPlayerState(interest);
                    return $"Saved world, inventory, mission & script state for UID '{interest.Uid}'.";

                case "backup":
                    return await GmBackupCommandAsync(interest, parts);

                default:
                    return $"Unknown GM command '{op}'. Type 'help' for usage.";
            }
        }

        return "No active session.";
    }

    private static void SaveAllPlayerState(SceneInterestManager interest)
    {
        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        Data.PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        Data.PlayerSaveManager.SaveWallet(interest.Uid, interest.Wallet);
        Data.PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
        Data.PlayerSaveManager.SaveMail(interest.Uid, interest.Mail.ExportSave());
    }

    private async Task GmHealSquadAsync(NetworkStream stream, SceneInterestManager interest, CancellationToken ct)
    {
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            double maxHp = interest.GetCharMaxHp(id, _tables);
            interest.CharStates[id] = (maxHp, 1.0f, false);
            interest.SyncCharStateToProfile(id);
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = maxHp, UltimateSp = 1.0f }
            }, ct);
        }
    }

    private async Task<string> GmPrologueAsync(NetworkStream stream, SceneInterestManager interest, CancellationToken ct)
    {
        interest.ResetToPrologue(_tables);
        SaveAllPlayerState(interest);

        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, Interlocked.Increment(ref _serverNotifySeqId),
            BuildCharBagSyncPacket(interest, now), ct);
        await GmHealSquadAsync(stream, interest, ct);
        await SendPacketAsync(stream, CmdId.ScSyncAllMission, Interlocked.Increment(ref _serverNotifySeqId),
            interest.Missions.BuildSyncMissionPacket(), ct);
        await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId), new ScEnterSceneNotify
        {
            RoleId = 1,
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Position = interest.Position
        }, ct);

        return $"Reset to Prologue: scene='{interest.CurrentScene}' (id={interest.CurrentSceneId}), char='chr_0003_endmin', mission='{interest.Missions.TrackMissionId}'.";
    }

    private async Task<string> GmFreeroamAsync(NetworkStream stream, SceneInterestManager interest, CancellationToken ct)
    {
        interest.ResetToFreeroam(_tables);
        SaveAllPlayerState(interest);

        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, Interlocked.Increment(ref _serverNotifySeqId),
            BuildCharBagSyncPacket(interest, now), ct);
        await GmHealSquadAsync(stream, interest, ct);
        await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId), new ScEnterSceneNotify
        {
            RoleId = 1,
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Position = interest.Position
        }, ct);

        return $"Switched to Free-Roam: scene='{interest.CurrentScene}' (id={interest.CurrentSceneId}), squad=4 operators.";
    }

    private async Task<string> GmQuestAsync(NetworkStream stream, SceneInterestManager interest, string[] parts, CancellationToken ct)
    {
        if (parts.Length < 2 || !string.Equals(parts[1], "next", StringComparison.OrdinalIgnoreCase))
            return "Usage: quest next";

        var roleInfo = BuildRoleBaseInfo(interest);
        var update = interest.Missions.AdvanceTrackedQuestStep(_tables.Missions, roleInfo);
        await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
        Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        return $"Advanced tracked mission '{interest.Missions.TrackMissionId}'.";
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
            ulong resolvedId = _tables.GetSceneId(scene);
            ulong targetSceneId = resolvedId != 0 ? resolvedId : interest.CurrentSceneId;
            interest.InitializeScene(sceneData, scene, targetSceneId, targetPos, interest.Rotation, resetDead: true);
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
                ObjIdList = [.. Enumerable.Range(1, interest.TeamChars.Count).Select(i => (ulong)i)],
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

        if (_tables.Items.Count > 0 && !_tables.Items.ContainsKey(itemId) && !_tables.Weapons.ContainsKey(itemId) && !_tables.Equips.ContainsKey(itemId))
            return $"Unknown itemId '{itemId}' in tables.";

        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.GrantToBagOrDepot(itemId, count, _tables, modStackables, addedInsts, modBagGrids);
        Data.PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScItemBagSync, Interlocked.Increment(ref _serverNotifySeqId),
            interest.Inventory.BuildFullBagSync(_tables), ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);

        return $"Granted {count}x '{itemId}' (total={interest.Inventory.GetTotalCount(itemId)}) and synced ItemBag.";
    }

    private async Task<string> GmSetLevelAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string[] parts,
        CancellationToken ct)
    {
        if (parts.Length < 2 || !int.TryParse(parts[1], out int level) || level < 1 || level > 100)
            return "Usage: level <1..100>";

        interest.RoleLevel = level;
        interest.RoleExp = 0;
        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        await SendPacketAsync(stream, CmdId.ScSyncBaseData, Interlocked.Increment(ref _serverNotifySeqId), new ScSyncBaseData
        {
            RoleId = 1,
            RoleName = "AliciaPlayer",
            Level = (uint)level,
            Exp = 0,
            ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ServerTimeZone = 0
        }, ct);

        return $"Set account role level to {level}.";
    }

    private static bool TryParseFloat(string s, out float value) =>
        float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private async Task<string> GmBackupCommandAsync(SceneInterestManager interest, string[] parts)
    {
        // backup save [name] | backup load [name] | backup delete [name] | backup list
        if (parts.Length < 2)
            return "Usage: backup save [name] | backup load [name] | backup delete [name] | backup list";

        string sub = parts[1].ToLowerInvariant();
        string slotName = parts.Length >= 3
            ? string.Join("_", parts[2..])
            : Alicia.Core.Server.SaveBackupManager.MasterSlotName;

        switch (sub)
        {
            case "save":
                SaveAllPlayerState(interest);
                return Alicia.Core.Server.SaveBackupManager.CreateBackup(interest.Uid, slotName);

            case "load":
            case "restore":
                return await RestoreBackupAndReloadAsync(interest.Uid, slotName);

            case "delete":
                return Alicia.Core.Server.SaveBackupManager.DeleteBackup(interest.Uid, slotName);

            case "list":
                return FormatBackupList(interest.Uid);

            default:
                return $"Unknown backup sub-command '{sub}'. Use: save | load | delete | list";
        }
    }

    private static string FormatBackupList(string uid)
    {
        var list = Alicia.Core.Server.SaveBackupManager.ListBackups(uid);
        if (list.Count == 0)
            return "No backups found. Use 'backup save <name>' to create one.";

        var sb = new System.Text.StringBuilder();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Backups for UID '{uid}' ({list.Count} slot(s)):");
        foreach (var m in list)
            sb.AppendLine(CultureInfo.InvariantCulture, $"  [{m.AgeText}] {m.SlotName}  ({m.SceneHint}, {m.MissionHint})  — {m.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        return sb.ToString().TrimEnd();
    }
}
