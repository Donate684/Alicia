using System.Text.Json;
using Alicia.Core.Server;

namespace Alicia.Server.Data;

/// <summary>
/// Loads and merges *lv_data*.json files from the assets/config/level_data directory.
/// </summary>
public sealed class LevelDataLoader
{
    private readonly Dictionary<string, SceneData> _scenes = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, SceneData> Scenes => _scenes;

    public void LoadFromAssets(string? assetsRoot = null, Action<string, string, string>? log = null)
    {
        string root = assetsRoot ?? ResolveAssetsRoot();
        string levelDataDir = Path.Combine(root, "config", "level_data");

        if (!AssetFs.DirectoryExists(levelDataDir))
        {
            log?.Invoke("WARN", "Assets", $"level_data directory not found at '{levelDataDir}'.");
            return;
        }

        int fileCount = 0;
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        foreach (string filePath in AssetFs.EnumerateFiles(levelDataDir, "*lv_data*.json"))
        {
            try
            {
                string json = AssetFs.ReadAllText(filePath);
                var file = JsonSerializer.Deserialize<LvDataFile>(json, options);
                if (file == null || string.IsNullOrWhiteSpace(file.SceneId))
                    continue;

                if (!_scenes.TryGetValue(file.SceneId, out var scene))
                {
                    scene = new SceneData { SceneId = file.SceneId };
                    _scenes[file.SceneId] = scene;
                }

                string sourceFile = Path.GetFileName(filePath);
                foreach (var enemy in file.Enemies) enemy.SourceFile = sourceFile;
                foreach (var interactive in file.Interactives) interactive.SourceFile = sourceFile;
                foreach (var npc in file.Npcs) npc.SourceFile = sourceFile;

                // Retain defaultHide entities so LevelScript actions (ShowEntity/ShowEntityList) can reveal them dynamically
                scene.Enemies.AddRange(file.Enemies);
                scene.Interactives.AddRange(file.Interactives);
                scene.Npcs.AddRange(file.Npcs);
                scene.LevelScripts.AddRange(file.LevelScripts);
                scene.FactoryRegions.AddRange(file.FactoryRegions);
                scene.RebuildIndexes();
                fileCount++;
            }
            catch (Exception ex)
            {
                log?.Invoke("WARN", "Assets", $"Failed to parse '{Path.GetFileName(filePath)}': {ex.Message}");
            }
        }

        // Ownership may live in a later sub-level file: classify only after merge.
        foreach (var scene in _scenes.Values)
        {
            HubStoryPlacements.MarkRetiredPlacements(scene);
            var excluded = ReconstructedBarriers.Apply(scene);
            if (excluded.Count > 0)
                log?.Invoke("INFO", "EntityLifecycle", $"{ReconstructedBarriers.Reason}: scene={scene.SceneId}, ids=[{string.Join(',', excluded)}]; derived policy, original Show/Reset wins.");
        }
        int totalEnemies = _scenes.Values.Sum(s => s.Enemies.Count);
        int totalInteractives = _scenes.Values.Sum(s => s.Interactives.Count);
        log?.Invoke("SUCCESS", "Assets", $"Loaded {fileCount} level_data file(s) across {_scenes.Count} scene(s): {totalEnemies} enemies, {totalInteractives} interactives.");
    }

    public SceneData? GetScene(string sceneId) =>
        _scenes.TryGetValue(sceneId, out var scene) ? scene : null;

    internal static string ResolveAssetsRoot()
    {
        string?[] startDirs =
        [
            AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
            Directory.GetCurrentDirectory().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        ];

        foreach (string? start in startDirs)
        {
            string? current = start;
            for (int i = 0; i < 8 && current != null; i++)
            {
                string direct = Path.Combine(current, "assets");
                if (Directory.Exists(Path.Combine(direct, "config", "level_data")))
                    return direct;

                string directBundle = Path.Combine(current, AssetArchive.FileName);
                if (File.Exists(directBundle))
                    return directBundle;

                string nested = Path.Combine(current, "Alicia", "assets");
                if (Directory.Exists(Path.Combine(nested, "config", "level_data")))
                    return nested;

                string nestedBundle = Path.Combine(current, "Alicia", AssetArchive.FileName);
                if (File.Exists(nestedBundle))
                    return nestedBundle;

                current = Directory.GetParent(current)?.FullName;
            }
        }

        return Path.Combine(Directory.GetCurrentDirectory(), "Alicia", "assets");
    }
}
