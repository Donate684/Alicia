using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class QuestDefinition
{
    public string QuestId { get; init; } = string.Empty;
    public string OrdinalKey { get; init; } = string.Empty;
    public uint? NumericOrdinal { get; init; }
    public List<string> ObjectiveKeys { get; } = [];
}

public sealed class MissionDefinition
{
    public string MissionId { get; init; } = string.Empty;
    public string NameKey { get; init; } = string.Empty;
    public string? DescriptionKey { get; set; }
    public List<QuestDefinition> Quests { get; } = [];
}

/// <summary>
/// Builds mission and quest catalog definitions from TextTable.json and I18nTextTable_*.json.
/// </summary>
public sealed class MissionConfigLoader
{
    private readonly Dictionary<string, MissionDefinition> _missions = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _missions.Count;

    public MissionDefinition? Get(string missionId) =>
        _missions.TryGetValue(missionId, out var def) ? def : null;

    public IEnumerable<MissionDefinition> All => _missions.Values;

    public void LoadFromTablesDir(string tablesDir, Action<string, string, string>? log = null)
    {
        _missions.Clear();
        var keys = CollectMissionKeys(tablesDir, log);
        if (keys.Count == 0)
            return;

        foreach (string key in keys)
        {
            if (key.EndsWith("_name", StringComparison.Ordinal))
            {
                string missionId = key[..^"_name".Length];
                if (!missionId.StartsWith("mission_", StringComparison.Ordinal))
                    continue;

                GetOrCreate(missionId, key);
                continue;
            }

            if (key.EndsWith("_description", StringComparison.Ordinal) &&
                key.StartsWith("mission_", StringComparison.Ordinal) &&
                !key.Contains("_q#", StringComparison.Ordinal))
            {
                string missionId = key[..^"_description".Length];
                var def = GetOrCreate(missionId, $"{missionId}_name");
                def.DescriptionKey = key;
                continue;
            }

            if (!TryParseQuestKey(key, out string mId, out var qDef))
                continue;

            var mission = GetOrCreate(mId, $"{mId}_name");
            mission.DescriptionKey ??= $"{mId}_description";

            var existing = mission.Quests.Find(q => string.Equals(q.QuestId, qDef.QuestId, StringComparison.Ordinal));
            if (existing != null)
            {
                foreach (string objKey in qDef.ObjectiveKeys)
                {
                    if (!existing.ObjectiveKeys.Contains(objKey))
                        existing.ObjectiveKeys.Add(objKey);
                }
            }
            else
            {
                mission.Quests.Add(qDef);
            }
        }

        foreach (var mission in _missions.Values)
        {
            mission.Quests.Sort((a, b) =>
            {
                int cmp = Nullable.Compare(a.NumericOrdinal, b.NumericOrdinal);
                if (cmp != 0) return cmp;
                cmp = string.CompareOrdinal(a.OrdinalKey, b.OrdinalKey);
                return cmp != 0 ? cmp : string.CompareOrdinal(a.QuestId, b.QuestId);
            });

            foreach (var q in mission.Quests)
                q.ObjectiveKeys.Sort(StringComparer.Ordinal);
        }
    }

    private MissionDefinition GetOrCreate(string missionId, string nameKey)
    {
        if (!_missions.TryGetValue(missionId, out var def))
        {
            def = new MissionDefinition { MissionId = missionId, NameKey = nameKey };
            _missions[missionId] = def;
        }
        return def;
    }

    private static HashSet<string> CollectMissionKeys(string tablesDir, Action<string, string, string>? log)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        string textTablePath = Path.Combine(tablesDir, "TextTable.json");
        if (File.Exists(textTablePath))
        {
            ScanJsonKeys(textTablePath, keys, scanTextIdProp: true, log);
        }

        string enI18n = Path.Combine(tablesDir, "I18nTextTable_EN.json");
        if (File.Exists(enI18n))
        {
            ScanJsonKeys(enI18n, keys, scanTextIdProp: false, log);
        }

        return keys;
    }

    private static void ScanJsonKeys(string path, HashSet<string> keys, bool scanTextIdProp, Action<string, string, string>? log)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return;

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Name.StartsWith("mission_", StringComparison.Ordinal))
                    keys.Add(prop.Name);

                if (scanTextIdProp &&
                    prop.Value.ValueKind == JsonValueKind.Object &&
                    prop.Value.TryGetProperty("text", out var textObj) &&
                    textObj.ValueKind == JsonValueKind.Object &&
                    textObj.TryGetProperty("id", out var idProp) &&
                    idProp.ValueKind == JsonValueKind.String)
                {
                    string? textId = idProp.GetString();
                    if (textId != null && textId.StartsWith("mission_", StringComparison.Ordinal))
                        keys.Add(textId);
                }
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to scan mission keys from '{Path.GetFileName(path)}': {ex.Message}");
        }
    }

    private static bool TryParseQuestKey(string key, out string missionId, out QuestDefinition quest)
    {
        missionId = string.Empty;
        quest = new QuestDefinition();

        if (!key.StartsWith("mission_", StringComparison.Ordinal) ||
            !key.EndsWith("_description", StringComparison.Ordinal) ||
            !key.Contains("_obj_", StringComparison.Ordinal))
            return false;

        int qIdx = key.IndexOf("_q#", StringComparison.Ordinal);
        if (qIdx < 0) return false;

        missionId = key[..qIdx];
        string tail = key[(qIdx + 3)..];
        int objIdx = tail.IndexOf("_obj_", StringComparison.Ordinal);
        if (objIdx < 0) return false;

        string ordinalText = tail[..objIdx];
        quest = new QuestDefinition
        {
            QuestId = $"{missionId}_q#{ordinalText}",
            OrdinalKey = ordinalText,
            NumericOrdinal = uint.TryParse(ordinalText, out uint n) ? n : null
        };
        quest.ObjectiveKeys.Add(ordinalText);
        return true;
    }
}
