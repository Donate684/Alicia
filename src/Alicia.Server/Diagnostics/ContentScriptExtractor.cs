using System.Globalization;
using System.Text.Json;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

internal sealed record ExtractedScriptFacts(
    string SceneId,
    LvLevelScript Script,
    IReadOnlyList<AuditShapeSummary> StartShapes,
    IReadOnlyList<AuditShapeSummary> ActiveShapes,
    IReadOnlyList<AuditScriptHeaderSummary> Headers,
    IReadOnlyList<ulong> ShowEntities,
    IReadOnlyList<ulong> HideEntities,
    IReadOnlyList<ulong> ResetEntities,
    IReadOnlyList<string> DialogIds,
    IReadOnlyList<string> RadioIds,
    IReadOnlyList<string> CutsceneIds,
    IReadOnlyList<string> FmvPaths,
    IReadOnlyList<string> GuideGroupIds,
    IReadOnlyList<string> PrtsIds,
    IReadOnlyList<string> RaisedEvents,
    IReadOnlyList<string> ReferencedMissions,
    IReadOnlyList<string> ReferencedQuests,
    AuditScriptSupportSummary ServerSupport);

internal static class ContentScriptExtractor
{
    public static Dictionary<(string SceneId, int ScriptId), ExtractedScriptFacts> ExtractAll(LevelDataLoader levels)
    {
        var result = new Dictionary<(string, int), ExtractedScriptFacts>();
        foreach (var scene in levels.Scenes.Values.OrderBy(s => s.SceneId, StringComparer.Ordinal))
        {
            foreach (var script in scene.LevelScripts.OrderBy(s => s.ScriptId))
                result[(scene.SceneId, script.ScriptId)] = Extract(scene.SceneId, script);
        }
        return result;
    }

    private static ExtractedScriptFacts Extract(string sceneId, LvLevelScript script)
    {
        var startShapes = script.StartShapeList.Select(s => ToShape("StartShape", s)).ToList();
        var activeShapes = script.ActiveShapeList.Select(s => ToShape("ActiveShape", s)).ToList();
        var headers = new List<AuditScriptHeaderSummary>();
        var show = new HashSet<ulong>();
        var hide = new HashSet<ulong>();
        var reset = new HashSet<ulong>();
        var dialogs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var radios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cutscenes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var fmvs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var guides = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var prts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var events = new HashSet<string>(StringComparer.Ordinal);
        var missions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var quests = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unsupportedTypes = new HashSet<string>(StringComparer.Ordinal);
        int impl = 0, partial = 0, boundary = 0, notDispatched = 0, unsupported = 0;

        var graph = script.GetParsedGraph();
        if (graph is { HasDataMap: true, ParseError: null })
        {
            var bbLists = graph.EntityListDefaults.ToDictionary(e => e.Key, e => e.Ids, StringComparer.Ordinal);
            foreach (string q in graph.RequiredProcessingQuests) quests.Add(q);

            foreach (var h in graph.Headers)
            {
                string sup = ScriptGraphCapabilities.Describe("header", h.Type);
                CountSupport(sup, h.Type);
                string filter = DescribeHeaderFilter(h.Element, h.Type, missions, quests);
                headers.Add(new(h.Id, h.Type, filter, sup));
            }

            foreach (var a in graph.Actions)
            {
                string sup = ScriptGraphCapabilities.Describe("action", a.Type);
                CountSupport(sup, a.Type);
                ExtractAction(a.Element, a.Type, bbLists, show, hide, reset, dialogs, radios, cutscenes, fmvs, guides, prts, events);
            }

            foreach (var g in graph.Getters)
            {
                string sup = ScriptGraphCapabilities.Describe("getter", g.Type);
                CountSupport(sup, g.Type);
                ExtractGetter(g.Element, g.Type, missions, quests);
            }
        }

        return new ExtractedScriptFacts(
            sceneId, script, startShapes, activeShapes, headers,
            show.Order().ToList(), hide.Order().ToList(), reset.Order().ToList(),
            dialogs.Order(StringComparer.Ordinal).ToList(),
            radios.Order(StringComparer.Ordinal).ToList(),
            cutscenes.Order(StringComparer.Ordinal).ToList(),
            fmvs.Order(StringComparer.Ordinal).ToList(),
            guides.Order(StringComparer.Ordinal).ToList(),
            prts.Order(StringComparer.Ordinal).ToList(),
            events.Order(StringComparer.Ordinal).ToList(),
            missions.Order(StringComparer.Ordinal).ToList(),
            quests.Order(StringComparer.Ordinal).ToList(),
            new AuditScriptSupportSummary(impl, partial, boundary, notDispatched, unsupported,
                unsupportedTypes.Order(StringComparer.Ordinal).ToList()));

        void CountSupport(string sup, string nodeType)
        {
            if (sup == "client-boundary") boundary++;
            else if (sup == "not-dispatched-by-server-interpreter") notDispatched++;
            else if (sup.StartsWith("unsupported", StringComparison.Ordinal)) { unsupported++; unsupportedTypes.Add(nodeType); }
            else if (sup.Contains("partial", StringComparison.Ordinal) || sup.Contains("approximate", StringComparison.Ordinal) ||
                     sup.Contains("constant", StringComparison.Ordinal) || sup.Contains("literal", StringComparison.Ordinal)) partial++;
            else impl++;
        }
    }

    private static AuditShapeSummary ToShape(string kind, LvShape s) => new(
        kind, s.ShapeType, s.Offset.X, s.Offset.Y, s.Offset.Z, s.Radius, s.Size?.X, s.Size?.Y, s.Size?.Z);

    private static string DescribeHeaderFilter(JsonElement h, string type, HashSet<string> missions, HashSet<string> quests)
    {
        switch (type)
        {
            case "OnQuestStateChanged":
            {
                string qid = ReadConstString(h, "_filtedQuestId");
                int? st = ReadConstInt(h, "_filtedNewState");
                if (!string.IsNullOrEmpty(qid)) quests.Add(qid);
                return $"quest={qid} state={st?.ToString(CultureInfo.InvariantCulture) ?? "?"}";
            }
            case "OnMissionStateChanged":
            {
                string mid = ReadConstString(h, "_filtedMissionId");
                int? st = ReadConstInt(h, "_filtedNewState");
                if (!string.IsNullOrEmpty(mid)) missions.Add(mid);
                return $"mission={mid} state={st?.ToString(CultureInfo.InvariantCulture) ?? "?"}";
            }
            case "OnCustomEvent":
                return "eventKey=" + ReadConstString(h, "_eventKey");
            case "OnPropertyChanged":
            {
                string sk = ReadConstString(h, "_propertyKey");
                if (!string.IsNullOrEmpty(sk)) return "scriptProp=" + sk;
                ulong tid = ReadConstLogicId(h, "_targetEntity");
                string pk = h.TryGetProperty("_propertyPath", out var pp) && pp.TryGetProperty("constValue", out var cv) &&
                            cv.TryGetProperty("key0", out var k0) ? k0.GetString() ?? "" : "";
                return $"entity={tid} prop={pk}";
            }
            case "OnLeaderEnterTrigger" or "OnLeaderLeaveTrigger" or "OnEntityDie":
            {
                ulong tid = ReadConstLogicId(h, "_targetEntity");
                return tid > 0 ? $"target={tid}" : ReadPath(h, "_targetEntityList");
            }
            case "OnSpecificEntityDie":
            {
                ulong tid = ReadConstLogicId(h, "_filterEntity");
                if (tid == 0) tid = ReadConstLogicId(h, "_targetEntity");
                return tid > 0 ? $"target={tid}" : "";
            }
            default:
                return "";
        }
    }

    private static void ExtractAction(
        JsonElement a, string type, Dictionary<string, IReadOnlyList<ulong>> bbLists,
        HashSet<ulong> show, HashSet<ulong> hide, HashSet<ulong> reset,
        HashSet<string> dialogs, HashSet<string> radios, HashSet<string> cutscenes,
        HashSet<string> fmvs, HashSet<string> guides, HashSet<string> prts, HashSet<string> events)
    {
        switch (type)
        {
            case "ShowEntity": AddId(show, ReadConstLogicId(a, "_target")); break;
            case "HideEntity": AddId(hide, ReadConstLogicId(a, "_target")); break;
            case "ResetEntity": AddId(reset, ReadConstLogicId(a, "_target")); break;
            case "ShowEntityList": AddIds(show, ReadEntityList(a, bbLists)); break;
            case "HideEntityList": AddIds(hide, ReadEntityList(a, bbLists)); break;
            case "ResetEntityList": AddIds(reset, ReadEntityList(a, bbLists)); break;
            case "StartDialogAction": AddStr(dialogs, ReadConstString(a, "_dialogId")); break;
            case "PlayRadio": AddStr(radios, ReadConstString(a, "_radioId")); break;
            case "PlayCutsceneAction": AddStr(cutscenes, ReadConstString(a, "_cutsceneId")); break;
            case "PlayFmvAction": AddStr(fmvs, ReadConstString(a, "_moviePath")); break;
            case "ManuallyStartGuideGroup": AddStr(guides, ReadConstString(a, "_groupId")); break;
            case "UnlockPrts": AddStr(prts, ReadConstString(a, "_prtsId")); break;
            case "RaiseScriptEvent": AddStr(events, "script:" + ReadConstString(a, "_eventKey")); break;
            case "TriggerServerEvent": AddStr(events, "server:" + ReadConstString(a, "_eventName")); break;
        }
    }

    private static void ExtractGetter(JsonElement g, string type, HashSet<string> missions, HashSet<string> quests)
    {
        if (type is "CheckMissionOrQuestIsProcessing" or "CheckMissionQuestIdIsProcessing" or "CheckMissionOrQuestIsComplete")
        {
            bool isQuest = g.TryGetProperty("_isQuest", out var iq) && iq.TryGetProperty("constValue", out var b) && b.ValueKind == JsonValueKind.True;
            string id = ReadConstString(g, "_missionId");
            if (!string.IsNullOrEmpty(id))
            {
                if (isQuest || id.Contains("_q#", StringComparison.Ordinal)) quests.Add(id);
                else missions.Add(id);
            }
        }
        else if (type == "GetMissionState") AddStr(missions, ReadConstString(g, "_missionId"));
        else if (type == "GetQuestState") AddStr(quests, ReadConstString(g, "_questId"));
    }

    private static IEnumerable<ulong> ReadEntityList(JsonElement a, Dictionary<string, IReadOnlyList<ulong>> bbLists)
    {
        if (!a.TryGetProperty("_targetList", out var list)) return [];
        int src = list.TryGetProperty("paramSource", out var s) && s.TryGetInt32(out int sv) ? sv : 0;
        if (src == 0 && list.TryGetProperty("constValue", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            var ids = new List<ulong>();
            foreach (var item in arr.EnumerateArray())
                if (item.TryGetProperty("logicId", out var lid) && lid.TryGetUInt64(out ulong v) && v > 0) ids.Add(v);
            return ids;
        }
        if (list.TryGetProperty("path", out var p) && p.GetString() is { Length: > 0 } path)
        {
            string key = path.StartsWith("self_bb.", StringComparison.Ordinal) ? path[8..] : path;
            if (bbLists.TryGetValue(key, out var found)) return found;
        }
        return [];
    }

    private static string ReadConstString(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.String
            ? cv.GetString() ?? "" : "";

    private static int? ReadConstInt(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.TryGetInt32(out int v) ? v : null;

    private static ulong ReadConstLogicId(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.Object &&
        cv.TryGetProperty("logicId", out var lid) && lid.TryGetUInt64(out ulong v) ? v : 0;

    private static string ReadPath(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("path", out var path) ? path.GetString() ?? "" : "";

    private static void AddId(HashSet<ulong> set, ulong v) { if (v > 0) set.Add(v); }
    private static void AddIds(HashSet<ulong> set, IEnumerable<ulong> vals) { foreach (ulong v in vals) if (v > 0) set.Add(v); }
    private static void AddStr(HashSet<string> set, string v) { if (!string.IsNullOrEmpty(v)) set.Add(v); }
}
