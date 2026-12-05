using System.Text.Json;

namespace Alicia.Server.Data;

/// <summary>Server acceptance rules, separate from the client's guide presentation assets.</summary>
public sealed class GuideConfigLoader
{
    public List<QuestGuideTrigger> QuestTriggers { get; init; } = [];
    public List<GuideSceneRequirement> SceneRequirements { get; init; } = [];
    public List<GuideScriptEventTrigger> ScriptEventTriggers { get; init; } = [];

    public static GuideConfigLoader Load(string assetsRoot, Action<string, string, string>? log)
    {
        string path = Path.Combine(assetsRoot, "config", "guides_catalog.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return new();
        try
        {
            return JsonSerializer.Deserialize<GuideConfigLoader>(Alicia.Core.Server.AssetFs.ReadAllText(path)) ?? new();
        }
        catch (JsonException ex)
        {
            log?.Invoke("ERROR", "Assets", $"Invalid guide catalog '{path}': {ex.Message}");
            return new();
        }
    }
}

public sealed class GuideScriptEventTrigger
{
    public string SceneId { get; init; } = "";
    public int ScriptId { get; init; }
    public string EventName { get; init; } = "";
    public string GuideGroupId { get; init; } = "";
    public List<string> ProcessingQuestIds { get; init; } = [];
    public string RecoveryProperty { get; init; } = "";
    public GuideScriptRecoveryArea? RecoveryArea { get; init; }
    public string SourceGraphSha256 { get; init; } = "";
    public string SourceAsset { get; init; } = "";
    public string Provenance { get; init; } = "";
}

public sealed class GuideScriptRecoveryArea
{
    public int PrerequisiteScriptId { get; init; }
    public string PrerequisiteTrueProperty { get; init; } = "";
    public string OwnerFalseProperty { get; init; } = "";
}

public sealed class QuestGuideTrigger
{
    public string QuestId { get; init; } = string.Empty;
    public string GuideGroupId { get; init; } = string.Empty;
    public string SceneId { get; init; } = string.Empty;
    public string SourceAsset { get; init; } = string.Empty;
    public string Provenance { get; init; } = string.Empty;
}

/// <summary>Hidden scene entities referenced by the client's guide actions and conditions.</summary>
public sealed class GuideSceneRequirement
{
    public string GuideGroupId { get; init; } = string.Empty;
    public string SceneId { get; init; } = string.Empty;
    public List<string> MissionAreaIds { get; init; } = [];
    public string SourceAsset { get; init; } = string.Empty;
    public string Provenance { get; init; } = string.Empty;
}
