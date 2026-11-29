using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class LevelScriptManager
{
    private MissionConfigLoader? _dialogCatalog;
    private readonly Dictionary<string, string[]> _dialogOwnerCache = new(StringComparer.Ordinal);
    private readonly HashSet<(string Scene, int Script)> _retiredDialogScripts = [];

    public void BindDialogQuestOwnership(MissionConfigLoader catalog)
    {
        if (ReferenceEquals(catalog, _dialogCatalog)) return;
        _dialogCatalog = catalog;
        _dialogOwnerCache.Clear();
        _retiredDialogScripts.Clear();
    }

    // Only a complete, side-effect-free start graph with a single literal
    // terminal dialogue and optional empty OnActive is classified. Mixed graphs,
    // callback/event subscribers, repeats and ambiguous ownership stay unchanged.
    private string[] GetDialogQuestOwners(string sceneName, LvLevelScript script)
    {
        if (_dialogCatalog == null || string.IsNullOrEmpty(script.EmbeddedActionMap)) return [];
        string cacheKey = sceneName + ":" + script.ScriptId + ":" + script.EmbeddedActionMap;
        if (_dialogOwnerCache.TryGetValue(cacheKey, out var cached)) return cached;
        string[] owners = [];
        try
        {
            using var doc = JsonDocument.Parse(script.EmbeddedActionMap);
            var map = doc.RootElement.GetProperty("dataMap");
            var headers = map.GetProperty("headerList").EnumerateArray().ToList();
            var actions = map.GetProperty("actionList").EnumerateArray().ToList();
            var starts = headers.Where(h => ShortTypeName(h) == "OnScriptStart").ToList();
            if (starts.Count == 1 && actions.Count == 1 &&
                headers.All(h => ShortTypeName(h) == "OnScriptStart" ||
                    ShortTypeName(h) == "OnScriptActive" && h.GetProperty("_nextID").GetInt32() == -1))
            {
                var action = actions[0];
                if (ShortTypeName(action) == "StartDialogAction" &&
                    starts[0].GetProperty("_nextID").GetInt32() == action.GetProperty("_ID").GetInt32() &&
                    action.GetProperty("_nextID").GetInt32() == -1 &&
                    action.TryGetProperty("_dialogId", out var parameter) &&
                    parameter.TryGetProperty("paramSource", out var source) && source.GetInt32() == 0 &&
                    !parameter.TryGetProperty("idRef", out _) &&
                    parameter.TryGetProperty("constValue", out var literal) && literal.ValueKind == JsonValueKind.String)
                {
                    string dialogue = literal.GetString()!;
                    owners = _dialogCatalog.All.Where(m => string.Equals(m.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                        .SelectMany(m => m.Quests).Where(q => !q.Hidden && !q.Optional && q.Objectives.Any(o =>
                            o.Condition is { Type: "CheckTalkFinish" } condition && condition.DialogId == dialogue))
                        .Select(q => q.QuestId).Distinct(StringComparer.Ordinal).ToArray();
                    // One literal objective owner is enough; aliases, OR branches
                    // and multiple legitimate uses of a dialogue are not retired.
                    if (owners.Length != 1 || _dialogCatalog.GetQuestOwner(owners[0]) == null) owners = [];
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException) { }
        _dialogOwnerCache[cacheKey] = owners;
        return owners;
    }

    private bool DialogQuestAllowsActivation(string sceneName, LvLevelScript script)
    {
        var owners = GetDialogQuestOwners(sceneName, script);
        return owners.Length == 0 || StateContext?.QuestState == null || owners.Any(q => StateContext.QuestState(q) == 2);
    }

    private void RetireCompletedDialogScript(string sceneName, LvLevelScript script, ScriptRuntimeState runtime)
    {
        var owners = GetDialogQuestOwners(sceneName, script);
        if (owners.Length > 0 && StateContext?.QuestState is { } state && owners.All(q => state(q) == 3))
        {
            runtime.State = LevelScriptState.Disabled;
            _retiredDialogScripts.Add((sceneName, script.ScriptId));
        }
        else _retiredDialogScripts.Remove((sceneName, script.ScriptId));
    }
}
