using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class DialogSceneActorsDef
{
    public string SourceBundle { get; set; } = string.Empty;
    public List<string> NpcIds { get; set; } = [];
}

public sealed partial class TableAssetsLoader
{
    public Dictionary<string, DialogSceneActorsDef> DialogSceneActors { get; private set; } = new(StringComparer.Ordinal);
    public ReconstructedPopulation Population { get; private set; } = new();

    private void LoadDialogSceneActors(string root, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        DialogSceneActors = new(StringComparer.Ordinal);
        Population = ReconstructedPopulation.Load(root, log);
        string path = Path.Combine(root, "config", "dialog_scene_actors.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        try
        {
            DialogSceneActors = JsonSerializer.Deserialize<Dictionary<string, DialogSceneActorsDef>>(
                Alicia.Core.Server.AssetFs.ReadAllText(path), options) ?? new(StringComparer.Ordinal);
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load dialog scene actors: {ex.Message}");
        }
    }
}
