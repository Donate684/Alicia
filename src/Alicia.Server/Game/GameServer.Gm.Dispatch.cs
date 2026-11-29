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

        if (op == "help")
            return "Commands: tp <x> <y> <z> | tp <scene> <x> <y> <z> | give <itemId> [count] | level <1..100> | heal | spawn <templateId> [x y z] | pos | dump | diag start/stop/status/export | unlock | prologue | freeroam | quest next | save | backup save [name] | backup load [name] | backup list | backup delete [name] | reload | cls";

        if (_sessions.IsEmpty)
            return "No active player session connected.";

        foreach (var (endpoint, session) in _sessions)
        {
            var interest = session.Interest;
            var ct = _cts?.Token ?? CancellationToken.None;
            if (op == "backup" && parts.Length > 1 && parts[1].ToLowerInvariant() is "load" or "restore")
                return await ExecuteSessionGmCoreAsync(session.Stream, interest, endpoint, command, ct);
            await interest.CommandGate.WaitAsync(ct);
            try
            {
                if (!interest.IsAuthenticated) return "No authenticated player session.";
                if (op == "diag") return HandleDiagnosticCommand(interest, parts);
                if (op == "dump" || op == "pos" || op == "backup")
                    return await ExecuteSessionGmCoreAsync(session.Stream, interest, endpoint, command, ct);
                var step = NewDiagnosticStep("gm"); step.GmCommand = command;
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
                    await SendPacketAsync(stream, CmdId.ScSyncAllUnlock, Interlocked.Increment(ref _serverNotifySeqId),
                        BuildClientUnlocks(), ct);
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

}
