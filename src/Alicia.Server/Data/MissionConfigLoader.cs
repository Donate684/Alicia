using System.Text.Json;
namespace Alicia.Server.Data;

public sealed class ConditionDefinition
{
    public string Type { get; init; } = string.Empty;
    public string ConditionId { get; init; } = string.Empty;
    public string? SceneId { get; set; }
    public int? ScriptId { get; init; }
    public string? PropertyKey { get; init; }
    public bool? TargetBool { get; init; }
    public int? TargetInt { get; set; }
    public int? BuildingState { get; init; }
    public FactoryConnectionRequirement? FactoryConnection { get; init; }
    public int? CompareOp { get; set; }
    public string? AreaId { get; set; }
    public string? DialogId { get; init; }
    public string? GuideGroupId { get; init; }
    public string? TargetMissionId { get; init; }
    public string? TargetQuestId { get; init; }
    public string? ItemId { get; init; }
    public string? SubmitId { get; init; }
    public string? RepairId { get; set; }
    public int? TargetId { get; init; }
    public List<int> TargetIds { get; init; } = [];
    internal HashSet<string>? EnemyTemplates { get; set; }
    public List<ConditionDefinition> SubConditions { get; init; } = [];
}

public sealed record FactoryConnectionRequirement(string SourceTemplate, string DestinationTemplate, int Count);

public sealed class QuestObjectiveDef
{
    public List<QuestTrackingDefinition> Tracking { get; init; } = [];
    public int ProgressType { get; init; }
    public string DescriptionKey { get; init; } = string.Empty;
    public ConditionDefinition? Condition { get; init; }
}

public sealed class EpisodeMissionEntry
{
    public string MissionId { get; init; } = string.Empty;
    public int Order { get; init; }
    public bool RequirePrev { get; init; }
    public bool IsLastMission { get; init; }
    public string? SceneId { get; init; }
    public int AcceptMode { get; init; }
}

public sealed class EpisodeDefinition
{
    public string EpisodeId { get; init; } = string.Empty;
    public int Type { get; init; }
    public int SortId { get; init; }
    public int EndMode { get; init; }
    public string? EndMissionId { get; init; }
    public List<EpisodeMissionEntry> Missions { get; } = [];
}

public sealed class QuestDefinition
{
    public string QuestId { get; init; } = string.Empty;
    public string OrdinalKey { get; init; } = string.Empty;
    public uint? NumericOrdinal { get; init; }
    public int TriggerReason { get; init; } = 1;
    public bool AutoSucceed { get; init; }
    public bool Hidden { get; init; }
    public int NextHiddenQuestNum { get; init; }
    public string? EnterMissionAreaId { get; init; }
    public string? MissionAreaLevelId { get; init; }
    public string? LevelId { get; init; }
    public string? RewardId { get; init; }
    public int OrderIndex { get; init; }
    public string? CompletionDialogId { get; init; }
    public List<string> CharacterRewardIds { get; } = [];
    public List<ulong> RequiredEnemyIds { get; init; } = [];
    public bool Optional { get; init; }
    public List<QuestObjectiveDef> Objectives { get; } = [];
    public List<string> ObjectiveKeys { get; } = [];
}

public sealed class MissionDefinition
{
    public MissionRouteDefinition? Route { get; internal set; }
    public List<QuestDefinition> ProgressionQuests => Route == null ? Quests :
        Route.MainQuestIds.Select(id => Quests.Single(q => q.QuestId == id)).ToList();
    public string? CompletionQuestId { get; set; }
    public string MissionId { get; init; } = string.Empty;
    public string? EpisodeId { get; set; }
    public string NameKey { get; init; } = string.Empty;
    public string? DescriptionKey { get; set; }
    public string? SceneId { get; set; }
    public string? RewardId { get; set; }
    public int MissionType { get; set; }
    public bool RequirePrev { get; set; }
    public bool IsLastMission { get; set; }
    public int AcceptMode { get; set; }
    public List<string> PrevMissions { get; } = [];
    public List<string> NextMissions { get; } = [];
    public List<QuestDefinition> Quests { get; } = [];
}

/// <summary>
/// Loads structured episode/mission/quest/condition definitions from missions_catalog.json
/// and merges fallback mission names/descriptions from TextTable.json.
/// </summary>
public sealed partial class MissionConfigLoader
{
    private readonly Dictionary<string, MissionDefinition> _missions = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, EpisodeDefinition> _episodes = new(StringComparer.OrdinalIgnoreCase);
    public List<MissionTravelDefinition> TravelStages { get; } = [];

    public int Count => _missions.Count;
    public int EpisodeCount => _episodes.Count;

    public MissionDefinition? Get(string missionId) =>
        _missions.TryGetValue(missionId, out var def) ? def : null;

    public EpisodeDefinition? GetEpisode(string episodeId) =>
        _episodes.TryGetValue(episodeId, out var ep) ? ep : null;

    public IEnumerable<MissionDefinition> All => _missions.Values;
    public IEnumerable<EpisodeDefinition> AllEpisodes => _episodes.Values;

    /// <summary>
    /// Resolves the canonical next mission after <paramref name="completedMissionId"/> using explicit
    /// NextMissions links first, then episode ordering fallback.
    /// </summary>
    public string? GetNextMissionId(string completedMissionId)
    {
        if (!_missions.TryGetValue(completedMissionId, out var def))
            return null;

        // Reviewed edges precede legacy dictionary adjacency. IDs and export
        // insertion order do not establish the original mission sequence.
        if (def.Route?.NextMissionId is { Length: > 0 } reviewedNext)
            return reviewedNext;

        foreach (string candidate in def.NextMissions)
        {
            if (_missions.ContainsKey(candidate))
                return candidate;
        }

        if (!string.IsNullOrEmpty(def.EpisodeId) &&
            !def.IsLastMission &&
            _episodes.TryGetValue(def.EpisodeId, out var ep))
        {
            int idx = ep.Missions.FindIndex(m => string.Equals(m.MissionId, completedMissionId, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && idx + 1 < ep.Missions.Count)
                return ep.Missions[idx + 1].MissionId;
        }

        return null;
    }

    public void LoadFromAssetsRoot(string assetsRoot, Action<string, string, string>? log = null)
    {
        _missions.Clear();
        _episodes.Clear();
        TravelStages.Clear();

        string catalogPath = Path.Combine(assetsRoot, "config", "missions_catalog.json");
        if (Alicia.Core.Server.AssetFs.FileExists(catalogPath))
        {
            LoadCatalogJson(catalogPath, log);
        }

        string tablesDir = Path.Combine(assetsRoot, "tables");
        if (Alicia.Core.Server.AssetFs.DirectoryExists(tablesDir))
        {
            MergeFallbackTables(tablesDir, log);
        }
        FieldCultivationMission.RestoreVisibleStages(this);
        RebuildQuestOwnership(log);
        EntryEvidence = MissionEntryEvidence.Load(assetsRoot, log);
        DialogEvidence = MissionDialogEvidence.Load(assetsRoot, log);
        KillConditionEvidence.Apply(assetsRoot, this, log);
        RepairConditionEvidence.Apply(assetsRoot, this, log);
        SceneAreaConditionEvidence.Apply(assetsRoot, this, log);
        MissionRouteDefinition.Apply(assetsRoot, this, log);
        TerrellMission.ApplyRoutes(this);
        ScottSideMission.ApplyRoute(this);
        RemainingSideMissions.ApplyRoutes(this);
        ArrivalEvidence = MissionArrivalEvidence.Load(assetsRoot, this, log);
        AcceptanceEvidence = MissionAcceptanceEvidence.Load(assetsRoot, log);
    }

    public void LoadFromTablesDir(string tablesDir, Action<string, string, string>? log = null)
    {
        string? parent = Alicia.Core.Server.AssetFs.GetParentPath(tablesDir);
        if (!string.IsNullOrEmpty(parent))
            LoadFromAssetsRoot(parent, log);
    }

    private void LoadCatalogJson(string path, Action<string, string, string>? log)
    {
        try
        {
            using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("Episodes", out var episodesEl) &&
                episodesEl.ValueKind == JsonValueKind.Object)
            {
                LoadEpisodesJson(episodesEl);
            }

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
                    EpisodeId = GetStringOrNull(mEl, "EpisodeId"),
                    NameKey = GetStringOrNull(mEl, "MissionName") ?? $"{mId}_name",
                    DescriptionKey = $"{mId}_description",
                    SceneId = GetStringOrNull(mEl, "SceneId"),
                    RewardId = GetStringOrNull(mEl, "RewardId"),
                    CompletionQuestId = GetStringOrNull(mEl, "CompletionQuestId"),
                    MissionType = mEl.TryGetProperty("MissionType", out var mt) ? mt.GetInt32() : 0,
                    RequirePrev = mEl.TryGetProperty("RequirePrev", out var rp) && rp.GetBoolean(),
                    IsLastMission = mEl.TryGetProperty("IsLastMission", out var ilm) && ilm.GetBoolean(),
                    AcceptMode = mEl.TryGetProperty("AcceptMode", out var am) ? am.GetInt32() : 0
                };

                ReadStringArray(mEl, "PrevMissions", mDef.PrevMissions);
                ReadStringArray(mEl, "NextMissions", mDef.NextMissions);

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
                            TriggerReason = qEl.TryGetProperty("TriggerReason", out var tr) ? tr.GetInt32() : 1,
                            AutoSucceed = qEl.TryGetProperty("AutoSucceed", out var asuc) && asuc.GetBoolean(),
                            Hidden = qEl.TryGetProperty("Hidden", out var hid) && hid.GetBoolean(),
                            NextHiddenQuestNum = qEl.TryGetProperty("NextHiddenQuestNum", out var nh) ? nh.GetInt32() : 0,
                            EnterMissionAreaId = GetStringOrNull(qEl, "EnterMissionAreaId"),
                            MissionAreaLevelId = GetStringOrNull(qEl, "MissionAreaLevelId"),
                            LevelId = GetStringOrNull(qEl, "LevelId"),
                            RewardId = GetStringOrNull(qEl, "RewardId"),
                            CompletionDialogId = GetStringOrNull(qEl, "CompletionDialogId"),
                            RequiredEnemyIds = qEl.TryGetProperty("RequiredEnemyIds", out var requiredEnemies)
                                ? JsonSerializer.Deserialize<List<ulong>>(requiredEnemies.GetRawText()) ?? [] : [],
                            OrderIndex = qEl.TryGetProperty("OrderIndex", out var oi) ? oi.GetInt32() : mDef.Quests.Count,
                            Optional = qEl.TryGetProperty("Optional", out var opt) && opt.GetBoolean()
                        };

                        ReadStringArray(qEl, "CharacterRewardIds", qDef.CharacterRewardIds);
                        if (qEl.TryGetProperty("Objectives", out var objsEl) && objsEl.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var oEl in objsEl.EnumerateArray())
                            {
                                var cond = oEl.TryGetProperty("Condition", out var cEl) && cEl.ValueKind == JsonValueKind.Object
                                    ? ParseCondition(cEl, qId)
                                    : null;

                                qDef.Objectives.Add(new QuestObjectiveDef
                                {
                                    ProgressType = oEl.TryGetProperty("ProgressType", out var pt) ? pt.GetInt32() : 0,
                                    DescriptionKey = GetStringOrNull(oEl, "DescriptionKey") ?? string.Empty,
                                    Tracking = oEl.TryGetProperty("Tracking", out var tracking)
                                        ? JsonSerializer.Deserialize<List<QuestTrackingDefinition>>(tracking.GetRawText()) ?? [] : [],
                                    Condition = cond
                                });

                                if (cond != null && !string.IsNullOrEmpty(cond.ConditionId))
                                    qDef.ObjectiveKeys.Add(cond.ConditionId);
                            }
                        }

                        if (qDef.Objectives.Count > 0 && qDef.ObjectiveKeys.Count == 0 && !string.IsNullOrEmpty(ord))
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

    private void LoadEpisodesJson(JsonElement episodesEl)
    {
        foreach (var prop in episodesEl.EnumerateObject())
        {
            var eEl = prop.Value;
            var ep = new EpisodeDefinition
            {
                EpisodeId = prop.Name,
                Type = eEl.TryGetProperty("Type", out var t) ? t.GetInt32() : 0,
                SortId = eEl.TryGetProperty("SortId", out var s) ? s.GetInt32() : 0,
                EndMode = eEl.TryGetProperty("EndMode", out var em) ? em.GetInt32() : 0,
                EndMissionId = GetStringOrNull(eEl, "EndMissionId")
            };

            if (eEl.TryGetProperty("Missions", out var mArr) && mArr.ValueKind == JsonValueKind.Array)
            {
                foreach (var entryEl in mArr.EnumerateArray())
                {
                    string mId = GetStringOrNull(entryEl, "MissionId") ?? string.Empty;
                    if (string.IsNullOrEmpty(mId)) continue;
                    ep.Missions.Add(new EpisodeMissionEntry
                    {
                        MissionId = mId,
                        Order = entryEl.TryGetProperty("Order", out var ord) ? ord.GetInt32() : ep.Missions.Count,
                        RequirePrev = entryEl.TryGetProperty("RequirePrev", out var req) && req.GetBoolean(),
                        IsLastMission = entryEl.TryGetProperty("IsLastMission", out var ilm) && ilm.GetBoolean(),
                        SceneId = GetStringOrNull(entryEl, "SceneId"),
                        AcceptMode = entryEl.TryGetProperty("AcceptMode", out var am) ? am.GetInt32() : 0
                    });
                }
            }

            _episodes[prop.Name] = ep;
        }
    }

    private static void ReadStringArray(JsonElement obj, string propName, List<string> target)
    {
        if (!obj.TryGetProperty(propName, out var arr) || arr.ValueKind != JsonValueKind.Array)
            return;
        foreach (var item in arr.EnumerateArray())
        {
            if (item.GetString() is string s && !string.IsNullOrEmpty(s))
                target.Add(s);
        }
    }

    private static ConditionDefinition ParseCondition(JsonElement el, string? questId = null)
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
                if (x.ValueKind == JsonValueKind.Object) subs.Add(ParseCondition(x, questId));
            }
        }

        string type = GetStringOrNull(el, "Type") ?? string.Empty;
        string conditionId = GetStringOrNull(el, "ConditionId") ?? string.Empty;
        string? itemId = GetStringOrNull(el, "ItemId");
        // Both factory outro monitors compare the other course with Processing (2), using NotEqual.
        bool factoryOutroMonitor = (type, questId, conditionId, GetStringOrNull(el, "TargetMissionId")) is
            ("CheckMissionState", "mission_fac_e2m1#160_1", "728362dd", "mission_fac_e2m3") or
            ("CheckMissionState", "mission_fac_e2m3#6_1", "62e2d848", "mission_fac_e2m1");
        if ((type, questId, conditionId, itemId) is
            ("PlayerHasItemInItemBag", "mission_fac_e2m3#4", "22e084a3", "travel_pole_1"))
            itemId = "item_port_travel_pole_1"; // FactoryTable.buildingItemReverseData.
        int? travelPoleState = (type, questId, conditionId) switch
        {
            ("CheckBuildingStateInArea", "mission_fac_e2m3#3", "05f43750") or
            ("CheckBuildingStateInArea", "mission_fac_e2m3#5", "0fdfbbb0") => 1, // Idle, original refs 1013/1015.
            ("CheckBuildingStateInArea", "mission_fac_e2m3#2_1", "4e5234f0" or "94b096e7") => 0, // Normal, refs 1027/1028.
            _ => null
        };
        // Original CheckBuildingConnected records in the e2m1/e2m101 mission tails.
        // The old catalog retained the condition IDs but dropped the three operands.
        FactoryConnectionRequirement? connection = (type, questId, conditionId) switch
        {
            ("CheckBuildingConnected", "mission_fac_e2m1#130" or "mission_fac_e2m1#13", "e33221e2") => new("sp_hub_1", "furnance_1", 1),
            ("CheckBuildingConnected", "mission_fac_e2m1#140" or "mission_fac_e2m1#14", "041d884c") => new("furnance_1", "sp_hub_1", 1),
            ("CheckBuildingConnected", "mission_fac_e2m1#6", "a6c31551") => new("storager_1", "furnance_1", 2),
            ("CheckBuildingConnected", "mission_fac_e2m1#8", "2f2f2777") => new("winder_1", "sp_hub_1", 1),
            _ => null
        };
        // Andrew's crafting objective follows the equipment depot used by the character screen.
        if (questId == "mission_mai_e1m9_q#d0d86f" && type == "PlayerHasItemInItemBag" &&
            conditionId == "9f9af46a" && itemId == "item_unit_t1_suit_03_body_01")
            type = "PlayerHasItem";

        return new ConditionDefinition
        {
            Type = type,
            ConditionId = conditionId,
            SceneId = connection != null ? "map01_lv001" : GetStringOrNull(el, "SceneId"),
            ScriptId = el.TryGetProperty("ScriptId", out var sid) && sid.ValueKind == JsonValueKind.Number ? sid.GetInt32() : null,
            PropertyKey = GetStringOrNull(el, "PropertyKey"),
            TargetBool = el.TryGetProperty("TargetBool", out var tb) && tb.ValueKind is JsonValueKind.True or JsonValueKind.False ? tb.GetBoolean() : null,
            TargetInt = el.TryGetProperty("TargetInt", out var ti) && ti.ValueKind == JsonValueKind.Number ? ti.GetInt32() : null,
            BuildingState = el.TryGetProperty("BuildingState", out var bs) && bs.ValueKind == JsonValueKind.Number ? bs.GetInt32() : travelPoleState,
            FactoryConnection = connection,
            CompareOp = el.TryGetProperty("CompareOp", out var co) && co.ValueKind == JsonValueKind.Number ? co.GetInt32() : factoryOutroMonitor ? 1 : null,
            AreaId = GetStringOrNull(el, "AreaId"),
            DialogId = GetStringOrNull(el, "DialogId"),
            GuideGroupId = GetStringOrNull(el, "GuideGroupId"),
            TargetMissionId = GetStringOrNull(el, "TargetMissionId"),
            TargetQuestId = GetStringOrNull(el, "TargetQuestId"),
            ItemId = itemId,
            SubmitId = GetStringOrNull(el, "SubmitId"),
            TargetId = el.TryGetProperty("TargetId", out var tid) && tid.ValueKind == JsonValueKind.Number ? tid.GetInt32() : null,
            TargetIds = list,
            SubConditions = subs
        };
    }

    private void MergeFallbackTables(string tablesDir, Action<string, string, string>? log)
    {
        string textTablePath = Path.Combine(tablesDir, "TextTable.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(textTablePath)) return;

        try
        {
            using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(textTablePath));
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
