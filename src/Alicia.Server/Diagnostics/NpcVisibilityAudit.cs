using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public sealed record NpcVisibilityPath(int HeaderId, string Header, string DispatchCoverage,
    string HeaderParameters, List<int> Nodes, List<string> Edges, List<string> Boundaries, List<string> NodeParameters);
public sealed record NpcVisibilityAction(string Scene, string Source, int ScriptId, int NodeId,
    string Action, string TargetResolution, List<ulong> Targets, string Parameters,
    string Getters, List<NpcVisibilityPath> Paths);
public sealed class NpcVisibilityEntry
{
    public string Scene { get; init; } = "";
    public ulong Id { get; init; }
    public string Template { get; init; } = "";
    public bool DefaultHide { get; init; }
    public List<string> PublicDialogs { get; } = [];
    public List<string> ReconstructedMissionCandidates { get; } = [];
    public List<string> DialogHideActors { get; } = [];
    public List<NpcVisibilityAction> ScriptActions { get; } = [];
    public List<string> Findings { get; } = [];
}
public sealed partial class NpcVisibilityAudit
{
    public string Scope { get; init; } = "";
    public string EngineSha256 { get; } = File.Exists(typeof(LevelScriptGraphExecutor).Assembly.Location)
        ? DiagnosticJson.Hash(File.ReadAllBytes(typeof(LevelScriptGraphExecutor).Assembly.Location)) : "in-memory-unavailable";
    public string Meaning { get; } = "Static paths are possible authored paths, not proof that a branch ran. Missing paths are findings, not authority to spawn an NPC.";
    public Dictionary<string, string> SourceSha256 { get; } = new(StringComparer.Ordinal);
    public List<NpcVisibilityEntry> Npcs { get; } = [];
    public List<NpcVisibilityAction> UnresolvedTargets { get; } = [];
    public List<string> Issues { get; } = [];

    public static NpcVisibilityAudit Analyze(string assetsRoot, string sceneFilter = "all")
    {
        var levels = new LevelDataLoader(); levels.LoadFromAssets(assetsRoot);
        var tables = new TableAssetsLoader(); tables.LoadFromAssets(assetsRoot);
        var result = new NpcVisibilityAudit { Scope = sceneFilter };
        string registry = Path.Combine(assetsRoot, "config", "dialog_scene_actors.json");
        if (File.Exists(registry)) result.SourceSha256["config/dialog_scene_actors.json"] = DiagnosticJson.Hash(File.ReadAllBytes(registry));
        foreach (var scene in levels.Scenes.Values.OrderBy(s => s.SceneId, StringComparer.Ordinal))
        {
            if (sceneFilter != "all" && scene.SceneId != sceneFilter) continue;
            foreach (var npc in scene.Npcs.OrderBy(n => n.LevelLogicId))
            {
                var entry = new NpcVisibilityEntry { Scene = scene.SceneId, Id = npc.LevelLogicId,
                    Template = npc.EntityDataIdKey, DefaultHide = npc.DefaultHide };
                entry.PublicDialogs.AddRange(tables.DialogSceneActors.Where(d => d.Value.NpcIds.Contains(entry.Template))
                    .Select(d => d.Key));
                result.Npcs.Add(entry);
            }
        }
        foreach (string path in Directory.EnumerateFiles(Path.Combine(assetsRoot, "config", "level_data"), "*.json").Order(StringComparer.Ordinal))
        {
            var file = JsonSerializer.Deserialize<LvDataFile>(File.ReadAllText(path));
            if (file == null || (sceneFilter != "all" && file.SceneId != sceneFilter)) continue;
            string source = Path.GetRelativePath(assetsRoot, path).Replace('\\', '/');
            result.SourceSha256[source] = DiagnosticJson.Hash(File.ReadAllBytes(path));
            foreach (var script in file.LevelScripts)
            {
                if (string.IsNullOrWhiteSpace(script.EmbeddedActionMap))
                {
                    if (!string.IsNullOrWhiteSpace(script.RefActionMapPath))
                        result.Issues.Add($"{file.SceneId}/{script.ScriptId}: external graph unavailable: {script.RefActionMapPath}");
                    continue;
                }
                try { result.AnalyzeScript(file.SceneId, source, script); }
                catch (JsonException ex) { result.Issues.Add($"{source}/{script.ScriptId}: {ex.Message}"); }
            }
        }
        string dialogs = Path.Combine(assetsRoot, "config", "dialog");
        if (Directory.Exists(dialogs))
            foreach (string path in Directory.EnumerateFiles(dialogs, "*.json"))
            {
                using var json = JsonDocument.Parse(File.ReadAllText(path));
                if (!json.RootElement.TryGetProperty("derivedData", out var derived) ||
                    !derived.TryGetProperty("hideActors", out var hidden)) continue;
                foreach (var actor in hidden.EnumerateArray())
                    if (actor.TryGetProperty("actorId", out var id))
                        foreach (var npc in result.Npcs.Where(n => n.Template == id.GetString()))
                            npc.DialogHideActors.Add(Path.GetFileNameWithoutExtension(path));
                string source = Path.GetRelativePath(assetsRoot, path).Replace('\\', '/');
                result.SourceSha256[source] = DiagnosticJson.Hash(File.ReadAllBytes(path));
            }
        foreach (var npc in result.Npcs)
        {
            if (npc.DefaultHide && !npc.ScriptActions.Any(a => a.Action.StartsWith("Show", StringComparison.Ordinal)))
                npc.Findings.Add("No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.");
            if (npc.ScriptActions.Any(a => a.Paths.Count == 0))
                npc.Findings.Add("At least one visibility action has no bounded structural path from an exported header.");
            if (npc.DialogHideActors.Count > 0 && npc.PublicDialogs.Count == 0)
                npc.Findings.Add("Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.");
        }
        var candidateMissions = new MissionManager();
        candidateMissions.LoadFromSave(new() { Missions = tables.Missions.All.Select(m =>
            new SavedMission { MissionId = m.MissionId, MissionState = 2 }).ToList() }, tables.Missions);
        foreach (var scene in levels.Scenes.Values)
            foreach (var demand in tables.Population.Resolve(scene, candidateMissions, tables.Missions))
                result.Npcs.FirstOrDefault(n => n.Scene == scene.SceneId && n.Id == demand.Id)?
                    .ReconstructedMissionCandidates.Add(demand.Source);
        return result;
    }

    private void AnalyzeScript(string scene, string source, LvLevelScript script)
    {
        using var json = JsonDocument.Parse(script.EmbeddedActionMap!);
        if (!json.RootElement.TryGetProperty("dataMap", out var map)) return;
        var actions = new Dictionary<int, JsonElement>();
        foreach (var action in map.GetProperty("actionList").EnumerateArray())
        {
            int key = Number(action, "_ID");
            if (key < 0) continue;
            if (actions.ContainsKey(key)) Issues.Add($"{source}/{script.ScriptId}: duplicate action ID {key}; runtime uses the last definition.");
            actions[key] = action;
        }
        var headers = map.GetProperty("headerList").EnumerateArray().ToArray();
        string getters = map.TryGetProperty("getterList", out var g) ? g.GetRawText() : "[]";
        var runtime = new ScriptRuntimeState(); LevelScriptGraphExecutor.InitializeBlackboard(script, runtime);
        foreach (var (id, action) in actions)
        {
            string type = Type(action);
            if (type is not ("ShowEntity" or "ShowEntityList" or "HideEntity" or "HideEntityList" or "DestroyEntity")) continue;
            var (targets, resolution) = Targets(action, runtime);
            var paths = new List<NpcVisibilityPath>();
            bool truncated = false;
            foreach (var header in headers)
                Visit(Number(header, "_nextID"), [], [], [], header, new HashSet<int>());
            var binding = new NpcVisibilityAction(scene, source, script.ScriptId, id, type,
                resolution, targets, action.GetRawText(), getters, paths);
            if (truncated) Issues.Add($"{source}/{script.ScriptId}/{id}: structural path search bounded at 64 nodes / 32 paths; absence is inconclusive.");
            if (resolution.StartsWith("unresolved", StringComparison.Ordinal)) UnresolvedTargets.Add(binding);
            foreach (var npc in Npcs.Where(n => n.Scene == scene && targets.Contains(n.Id))) npc.ScriptActions.Add(binding);

            void Visit(int node, List<int> chain, List<string> edges, List<string> boundaries,
                JsonElement header, HashSet<int> visited)
            {
                if (node < 0 || !visited.Add(node)) return;
                if (chain.Count >= 64 || paths.Count >= 32) { truncated = true; return; }
                if (!actions.TryGetValue(node, out var current)) return;
                chain = [.. chain, node];
                string currentType = Type(current);
                if (ScriptGraphCapabilities.Boundaries.Contains(currentType) || currentType == "WaitForSeconds")
                    boundaries = [.. boundaries, $"{node}:{currentType}"];
                if (node == id)
                {
                    paths.Add(new(Number(header, "_ID"), Type(header),
                        Type(header) is "OnScriptStart" or "OnScriptActive" ? "server-lifecycle-gated" :
                            ScriptGraphCapabilities.Describe("header", Type(header)), header.GetRawText(), chain, edges, boundaries,
                        chain.Select(n => actions[n].GetRawText()).ToList()));
                    return;
                }
                foreach (var property in current.EnumerateObject())
                    if (property.Name.EndsWith("ID", StringComparison.Ordinal) && property.Name != "_ID" &&
                        property.Value.TryGetInt32(out int next) && next >= 0)
                        Visit(next, chain, [.. edges, $"{node}.{property.Name}={next}"], boundaries,
                            header, new HashSet<int>(visited));
            }
        }
    }

    private static (List<ulong> Ids, string Resolution) Targets(JsonElement action, ScriptRuntimeState runtime)
    {
        if (action.TryGetProperty("_target", out var target) && Constant(target) && target.TryGetProperty("constValue", out var value) &&
            value.ValueKind == JsonValueKind.Object && value.TryGetProperty("logicId", out var id) && id.TryGetUInt64(out ulong number) && number > 0)
            return ([number], "constant-target");
        if (!action.TryGetProperty("_targetList", out var list)) return ([], "unresolved-target");
        if (Constant(list) && list.TryGetProperty("constValue", out value) && value.ValueKind == JsonValueKind.Array)
        {
            var ids = new List<ulong>();
            foreach (var item in value.EnumerateArray())
                if (item.TryGetProperty("logicId", out id) && id.TryGetUInt64(out number) && number > 0) ids.Add(number);
                else return ([], "unresolved-malformed-constant-list");
            return (ids, "constant-list");
        }
        string key = list.TryGetProperty("path", out var path) ? path.GetString() ?? "" : "";
        if (key.StartsWith("self_bb.", StringComparison.Ordinal)) key = key[8..];
        return runtime.EntityLists.TryGetValue(key, out var found) ? ([.. found], "initial-blackboard-list:" + key) :
            ([], "unresolved-dynamic-list:" + key);
    }
    private static string Type(JsonElement element) => element.GetProperty("$type").GetString()!.Split(',')[0].Split('.').Last();
    private static bool Constant(JsonElement element) => !element.TryGetProperty("paramSource", out var source) || source.GetInt32() == 0;
    private static int Number(JsonElement element, string key) => element.TryGetProperty(key, out var value) && value.TryGetInt32(out int n) ? n : -1;
}
