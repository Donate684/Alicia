using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class ConditionDefinition
{
    public string Type { get; init; } = string.Empty;
    public string ConditionId { get; init; } = string.Empty;
    public string? SceneId { get; init; }
    public int? ScriptId { get; init; }
    public string? PropertyKey { get; init; }
    public bool? TargetBool { get; init; }
    public int? TargetInt { get; init; }
    public int? CompareOp { get; init; }
    public string? AreaId { get; init; }
    public string? DialogId { get; init; }
    public string? GuideGroupId { get; init; }
    public string? TargetMissionId { get; init; }
    public string? TargetQuestId { get; init; }
    public int? TargetId { get; init; }
    public List<int> TargetIds { get; init; } = [];
    public List<ConditionDefinition> SubConditions { get; init; } = [];
}

public sealed class QuestObjectiveDef
{
    public int ProgressType { get; init; }
    public string DescriptionKey { get; init; } = string.Empty;
    public ConditionDefinition? Condition { get; init; }
}

public sealed class QuestDefinition
{
    public string QuestId { get; init; } = string.Empty;
    public string OrdinalKey { get; init; } = string.Empty;
    public uint? NumericOrdinal { get; init; }
    public string? EnterMissionAreaId { get; init; }
    public string? MissionAreaLevelId { get; init; }
    public bool Optional { get; init; }
    public List<QuestObjectiveDef> Objectives { get; } = [];
    public List<string> ObjectiveKeys { get; } = [];
}

public sealed class MissionDefinition
{
    public string MissionId { get; init; } = string.Empty;
    public string NameKey { get; init; } = string.Empty;
    public string? DescriptionKey { get; set; }
    public string? SceneId { get; set; }
    public string? RewardId { get; set; }
    public List<string> NextMissions { get; } = [];
    public List<QuestDefinition> Quests { get; } = [];
}

/// <summary>
/// Loads structured mission/quest/condition definitions from missions_catalog.json
/// and merges fallback mission names/descriptions from TextTable.json.
/// </summary>
public sealed class MissionConfigLoader
{
    private readonly Dictionary<string, MissionDefinition> _missions = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _missions.Count;

    public MissionDefinition? Get(string missionId) =>
        _missions.TryGetValue(missionId, out var def) ? def : null;

    public IEnumerable<MissionDefinition> All => _missions.Values;

    public void LoadFromAssetsRoot(string assetsRoot, Action<string, string, string>? log = null)
    {
        _missions.Clear();

        string catalogPath = Path.Combine(assetsRoot, "config", "missions_catalog.json");
        if (File.Exists(catalogPath))
        {
            LoadCatalogJson(catalogPath, log);
        }

        string tablesDir = Path.Combine(assetsRoot, "tables");
        if (Directory.Exists(tablesDir))
        {
            MergeFallbackTables(tablesDir, log);
        }
    }

    public void LoadFromTablesDir(string tablesDir, Action<string, string, string>? log = null)
    {
        string? parent = Directory.GetParent(tablesDir)?.FullName;
        if (!string.IsNullOrEmpty(parent))
            LoadFromAssetsRoot(parent, log);
    }

    private void LoadCatalogJson(string path, Action<string, string, string>? log)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (!doc.RootElement.TryGetProperty("Missions", out var missionsEl) ||
                missionsEl.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            foreach (var prop in missionsEl.EnumerateObject())
            {
                var mEl = prop.Value;
                string mId = prop.Name;
                var mDef = new MissionDefinition
                {
                    MissionId = mId,
                    NameKey = $"{mId}_name",
                    DescriptionKey = $"{mId}_description",
                    SceneId = GetStringOrNull(mEl, "SceneId"),
                    RewardId = GetStringOrNull(mEl, "RewardId")
                };

                if (mEl.TryGetProperty("NextMissions", out var nextArr) && nextArr.ValueKind == JsonValueKind.Array)
                {
                    foreach (var n in nextArr.EnumerateArray())
                    {
                        if (n.GetString() is string s && !string.IsNullOrEmpty(s))
                            mDef.NextMissions.Add(s);
                    }
                }

                if (mEl.TryGetProperty("Quests", out var qArr) && qArr.ValueKind == JsonValueKind.Array)
                {
                    foreach (var qEl in qArr.EnumerateArray())
                    {
                        string qId = GetStringOrNull(qEl, "QuestId") ?? string.Empty;
                        if (string.IsNullOrEmpty(qId)) continue;

                        int qIdx = qId.IndexOf("_q#", StringComparison.Ordinal);
                        string ord = qIdx >= 0 ? qId[(qIdx + 3)..] : string.Empty;

                        var qDef = new QuestDefinition
                        {
                            QuestId = qId,
                            OrdinalKey = ord,
                            NumericOrdinal = uint.TryParse(ord, out uint num) ? num : null,
                            EnterMissionAreaId = GetStringOrNull(qEl, "EnterMissionAreaId"),
                            MissionAreaLevelId = GetStringOrNull(qEl, "MissionAreaLevelId"),
                            Optional = qEl.TryGetProperty("Optional", out var opt) && opt.GetBoolean()
                        };

                        if (qEl.TryGetProperty("Objectives", out var objsEl) && objsEl.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var oEl in objsEl.EnumerateArray())
                            {
                                var cond = oEl.TryGetProperty("Condition", out var cEl) && cEl.ValueKind == JsonValueKind.Object
                                    ? ParseCondition(cEl)
                                    : null;

                                qDef.Objectives.Add(new QuestObjectiveDef
                                {
                                    ProgressType = oEl.TryGetProperty("ProgressType", out var pt) ? pt.GetInt32() : 0,
                                    DescriptionKey = GetStringOrNull(oEl, "DescriptionKey") ?? string.Empty,
                                    Condition = cond
                                });

                                if (cond != null && !string.IsNullOrEmpty(cond.ConditionId))
                                    qDef.ObjectiveKeys.Add(cond.ConditionId);
                            }
                        }

                        if (qDef.ObjectiveKeys.Count == 0 && !string.IsNullOrEmpty(ord))
                            qDef.ObjectiveKeys.Add(ord);

                        mDef.Quests.Add(qDef);
                    }
                }

                _missions[mId] = mDef;
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load missions_catalog.json: {ex.Message}");
        }
    }

    private static ConditionDefinition ParseCondition(JsonElement el)
    {
        var list = new List<int>();
        if (el.TryGetProperty("TargetIds", out var idsEl) && idsEl.ValueKind == JsonValueKind.Array)
        {
            foreach (var x in idsEl.EnumerateArray()) list.Add(x.GetInt32());
        }

        var subs = new List<ConditionDefinition>();
        if (el.TryGetProperty("SubConditions", out var subEl) && subEl.ValueKind == JsonValueKind.Array)
        {
            foreach (var x in subEl.EnumerateArray())
            {
                if (x.ValueKind == JsonValueKind.Object) subs.Add(ParseCondition(x));
            }
        }

        return new ConditionDefinition
        {
            Type = GetStringOrNull(el, "Type") ?? string.Empty,
            ConditionId = GetStringOrNull(el, "ConditionId") ?? string.Empty,
            SceneId = GetStringOrNull(el, "SceneId"),
            ScriptId = el.TryGetProperty("ScriptId", out var sid) && sid.ValueKind == JsonValueKind.Number ? sid.GetInt32() : null,
            PropertyKey = GetStringOrNull(el, "PropertyKey"),
            TargetBool = el.TryGetProperty("TargetBool", out var tb) && tb.ValueKind is JsonValueKind.True or JsonValueKind.False ? tb.GetBoolean() : null,
            TargetInt = el.TryGetProperty("TargetInt", out var ti) && ti.ValueKind == JsonValueKind.Number ? ti.GetInt32() : null,
            CompareOp = el.TryGetProperty("CompareOp", out var co) && co.ValueKind == JsonValueKind.Number ? co.GetInt32() : null,
            AreaId = GetStringOrNull(el, "AreaId"),
            DialogId = GetStringOrNull(el, "DialogId"),
            GuideGroupId = GetStringOrNull(el, "GuideGroupId"),
            TargetMissionId = GetStringOrNull(el, "TargetMissionId"),
            TargetQuestId = GetStringOrNull(el, "TargetQuestId"),
            TargetId = el.TryGetProperty("TargetId", out var tid) && tid.ValueKind == JsonValueKind.Number ? tid.GetInt32() : null,
            TargetIds = list,
            SubConditions = subs
        };
    }

    private void MergeFallbackTables(string tablesDir, Action<string, string, string>? log)
    {
        string textTablePath = Path.Combine(tablesDir, "TextTable.json");
        if (!File.Exists(textTablePath)) return;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(textTablePath));
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return;

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (!prop.Name.StartsWith("mission_", StringComparison.Ordinal) ||
                    !prop.Name.EndsWith("_name", StringComparison.Ordinal))
                    continue;

                string mId = prop.Name[..^"_name".Length];
                if (!_missions.ContainsKey(mId))
                {
                    _missions[mId] = new MissionDefinition
                    {
                        MissionId = mId,
                        NameKey = prop.Name,
                        DescriptionKey = $"{mId}_description"
                    };
                }
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to merge mission names from TextTable.json: {ex.Message}");
        }
    }

    private static string? GetStringOrNull(JsonElement el, string name) =>
        el.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String ? prop.GetString() : null;
}
