using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    public async Task<string> ExecuteGmCommandAsync(string command)
    {
        if (string.IsNullOrWhiteSpace(command))
            return "Empty command.";

        string[] parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string op = parts[0].ToLowerInvariant();

        if (!_diagnosticsEnabled && op != "newday")
            return "This command is unavailable in the player build.";

        if (op == "help")
            return """
                GM commands:
                  heal / healall / revive — full HP, revive all owned operators, fill SP
                  tp <x> <y> <z> — teleport within the current scene
                  tp <scene> <x> <y> <z> — teleport to another scene
                  give <itemId> [count] — grant an item
                  level <1..100> — set account level (not operator levels)
                  spawn <templateId> [x y z] — spawn an enemy
                  pos — show scene and coordinates
                  dump — export current state
                  diag start / stop / status / export — manage diagnostics
                  newday <request-id> — advance the active profile by one day
                  save — save player state
                  backup save <name> — create a backup
                  backup load <name> — restore a backup
                  backup list — list backups
                  backup delete <name> — delete a backup
                  unlock — unlock systems
                  prologue — reset to prologue
                  freeroam — switch to free roam
                  quest next — force the next objective
                  reload — reload server
                  cls — clear console
                  help — show this list
                """;

        if (_sessions.IsEmpty)
            return "No active player session connected.";

        var sessions = _sessions.ToArray();
        if (op == "newday")
        {
            sessions = sessions.Where(entry => entry.Value.Interest.IsAuthenticated).ToArray();
            if (sessions.Length != 1) return "Для обновления дня нужен один подключённый профиль.";
        }
        foreach (var (endpoint, session) in sessions)
        {
            var interest = session.Interest;
            var ct = _cts?.Token ?? CancellationToken.None;
            if (op == "backup" && parts.Length > 1 && parts[1].ToLowerInvariant() is "load" or "restore")
                return await ExecuteSessionGmCoreAsync(session.Stream, interest, endpoint, command, ct);
            await interest.CommandGate.WaitAsync(ct);
            try
            {
                if (!interest.IsAuthenticated) return "No authenticated player session.";
#if !ALICIA_PUBLIC
                if (op == "diag") return HandleDiagnosticCommand(interest, parts);
#endif
                if (op == "dump" || op == "pos" || op == "backup")
                    return await ExecuteSessionGmCoreAsync(session.Stream, interest, endpoint, command, ct);
                var step = NewDiagnosticStep("gm");
#if !ALICIA_PUBLIC
                step.GmCommand = command;
#endif
                return await ExecuteCapturedAsync(interest, step,
                    async () => await ExecuteSessionGmCoreAsync(session.Stream, interest, endpoint, command, ct)) ?? string.Empty;
            }
            finally { interest.CommandGate.Release(); }
        }

        return "No active session.";
    }

    private async Task<string> ExecuteSessionGmCoreAsync(Stream stream, SceneInterestManager interest,
        string endpoint, string command, CancellationToken ct)
    {
        string[] parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string op = parts[0].ToLowerInvariant();
            switch (op)
            {
                case "pos":
                    return $"[{endpoint}] Scene='{interest.CurrentScene}' Pos=({interest.Position.X:F2}, {interest.Position.Y:F2}, {interest.Position.Z:F2})";

#if !ALICIA_PUBLIC
                case "dump":
                {
                    string dumpPath = DumpStateToDisk(interest, endpoint);
                    string quests = string.Join(", ", interest.Missions.ActiveQuests.Values.Where(q => q.QuestState == 2).Select(q => q.QuestId));
                    return $"Dumped live state -> {dumpPath} | Scene='{interest.CurrentScene}' ({interest.Position.X:F1},{interest.Position.Y:F1},{interest.Position.Z:F1}) | Quests=[{quests}]";
                }

#endif
                case "heal":
                case "healall":
                case "revive":
                    return await GmHealAllOperatorsAsync(stream, interest, ct);

                case "unlock":
                    await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, Interlocked.Increment(ref _serverNotifySeqId),
                        ProgressionArchiveService.BuildClientUnlocks(interest.Inventory, _tables), ct);
                    return $"Pushed current system unlocks to {endpoint}.";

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

                case "newday":
                    return parts.Length == 2 && Guid.TryParse(parts[1], out var id) && id != Guid.Empty
                        ? await GmAdvanceWorldDayAsync(CreateContext(stream, interest, ct, endpoint), id)
                        : "Для нового дня требуется идентификатор подтверждённого запроса.";
                case "save":
                    return SaveAllPlayerState(interest)
                        ? $"Saved world, inventory, mission & script state for UID '{interest.Uid}'."
                        : $"ERROR: Failed to save player state for UID '{interest.Uid}'.";

                case "backup":
                    return await GmBackupCommandAsync(interest, parts);

                default:
                    return $"Unknown GM command '{op}'. Type 'help' for usage.";
            }
    }

}
