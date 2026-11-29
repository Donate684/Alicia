namespace Alicia.Server.Data;

/// <summary>Explicit reconstruction of a missing story-travel producer. A map
/// objective alone never authorizes transport; only a reviewed rule can do so.</summary>
public sealed class MissionTravelDefinition
{
    public string MissionId { get; init; } = "";
    public string SourceScene { get; init; } = "";
    public string DestinationScene { get; init; } = "";
    public string PrerequisiteQuestId { get; init; } = "";
    public string WaitingQuestId { get; init; } = "";
    public string Provenance { get; init; } = "";

    public bool IsValidFor(MissionConfigLoader catalog)
    {
        var mission = catalog.Get(MissionId);
        if (mission == null || mission.SceneId != SourceScene || SourceScene == DestinationScene ||
            string.IsNullOrWhiteSpace(DestinationScene) || string.IsNullOrWhiteSpace(Provenance) ||
            catalog.GetQuestOwner(PrerequisiteQuestId) != mission || catalog.GetQuestOwner(WaitingQuestId) != mission)
            return false;
        var sequence = mission.ProgressionQuests.Where(q => !q.Hidden).ToList();
        int previous = sequence.FindIndex(q => q.QuestId == PrerequisiteQuestId);
        int waiting = sequence.FindIndex(q => q.QuestId == WaitingQuestId);
        if (previous < 0 || waiting != previous + 1) return false;
        var objective = sequence[waiting].Objectives;
        return sequence[previous].Objectives.Any(o => o.Condition?.Type == "CheckTalkFinish") &&
            objective.Count == 1 && objective[0].Condition is { Type: "CheckPlayerInMap" } condition &&
            condition.SceneId == DestinationScene;
    }
}
