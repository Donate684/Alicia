using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    internal void CaptureDiagnosticRuntime(DiagnosticCheckpoint checkpoint)
    {
        checkpoint.MissionRuntime = new(_missions);
        checkpoint.QuestRuntime = new(_curQuests);
        checkpoint.CountedKills = _countedEnemyKills.Select(k => new CountedKill(k.QuestId, k.EntityId)).ToList();
    }
    internal void RestoreDiagnosticRuntime(DiagnosticCheckpoint checkpoint)
    {
        _missions.Clear(); foreach (var (id, value) in checkpoint.MissionRuntime) _missions[id] = value;
        _curQuests.Clear(); foreach (var (id, value) in checkpoint.QuestRuntime) _curQuests[id] = value;
        _countedEnemyKills.Clear();
        foreach (var k in checkpoint.CountedKills) _countedEnemyKills.Add((k.QuestId, k.EntityId));
    }
}
