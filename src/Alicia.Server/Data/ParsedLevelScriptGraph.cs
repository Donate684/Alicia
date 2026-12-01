using System.Text.Json;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Data;

public sealed record ParsedScriptNode(JsonElement Element, string Type, int Id, int NextId);

public sealed record ParsedBlackboardEntry(string Key, DynamicParameter Value);

public sealed record ParsedEntityListEntry(string Key, IReadOnlyList<ulong> Ids);

/// <summary>
/// Immutable, thread-safe parsed representation of <see cref="LvLevelScript.EmbeddedActionMap"/>.
/// Backed by a cloned <see cref="JsonElement"/> so no <see cref="JsonDocument"/> lifetime is held.
/// </summary>
public sealed class ParsedLevelScriptGraph
{
    public string? ParseError { get; init; }
    public JsonElement Root { get; init; }
    public bool HasDataMap { get; init; }
    public JsonElement DataMap { get; init; }
    public bool IsEmptyActionlessGraph { get; init; }

    public IReadOnlyList<ParsedScriptNode> Headers { get; init; } = [];
    public IReadOnlyList<ParsedScriptNode> Actions { get; init; } = [];
    public IReadOnlyList<ParsedScriptNode> Getters { get; init; } = [];

    /// <summary>Last-wins index by _ID, matching original runtime IndexById semantics.</summary>
    public IReadOnlyDictionary<int, JsonElement> ActionsById { get; init; } = new Dictionary<int, JsonElement>();

    /// <summary>Last-wins index by _id/_ID, matching original runtime IndexById semantics.</summary>
    public IReadOnlyDictionary<int, JsonElement> GettersById { get; init; } = new Dictionary<int, JsonElement>();

    public bool HasDuplicateActionIds { get; init; }
    public bool HasDuplicateGetterIds { get; init; }

    public IReadOnlyList<ParsedBlackboardEntry> BlackboardDefaults { get; init; } = [];
    public IReadOnlyList<ParsedEntityListEntry> EntityListDefaults { get; init; } = [];
    public IReadOnlyList<string> RequiredProcessingQuests { get; init; } = [];
    public IReadOnlySet<ulong> ReferencedLogicIds { get; init; } = new HashSet<ulong>();
    public IReadOnlySet<ulong> BlackboardEntityRefIds { get; init; } = new HashSet<ulong>();

    private readonly HashSet<string> _headerTypes;

    private ParsedLevelScriptGraph(HashSet<string> headerTypes) => _headerTypes = headerTypes;

    public bool HasHeader(string headerType) => _headerTypes.Contains(headerType);

    public bool TryGetFirstHeader(string headerType, out ParsedScriptNode header)
    {
        foreach (var h in Headers)
        {
            if (string.Equals(h.Type, headerType, StringComparison.Ordinal))
            {
                header = h;
                return true;
            }
        }
        header = default!;
        return false;
    }

    public static ParsedLevelScriptGraph Parse(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement.Clone();
            if (root.ValueKind != JsonValueKind.Object)
            {
                return new ParsedLevelScriptGraph(new HashSet<string>(StringComparer.Ordinal)) { Root = root };
            }

            var headerTypes = new HashSet<string>(StringComparer.Ordinal);

            bool hasBb = root.TryGetProperty("paramBlackboard", out var pbb) && pbb.ValueKind == JsonValueKind.Object;
            var bbDefaults = new List<ParsedBlackboardEntry>();
            var listDefaults = new List<ParsedEntityListEntry>();
            var bbEntityRefs = new HashSet<ulong>();
            bool bbArrayEmpty = false;

            if (hasBb && pbb.TryGetProperty("value", out var bbArr) && bbArr.ValueKind == JsonValueKind.Array)
            {
                bbArrayEmpty = bbArr.GetArrayLength() == 0;
                foreach (var entry in bbArr.EnumerateArray())
                {
                    string key = entry.TryGetProperty("key", out var kEl) ? kEl.GetString() ?? string.Empty : string.Empty;
                    if (!entry.TryGetProperty("value", out var vEl) || vEl.ValueKind != JsonValueKind.Object)
                        continue;

                    int realType = vEl.TryGetProperty("type", out var tEl) ? tEl.GetInt32() : 0;
                    if (realType == 13 && vEl.TryGetProperty("valueArray", out var refArr) && refArr.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var element in refArr.EnumerateArray())
                        {
                            if (element.TryGetProperty("valueBit64", out var idEl) && idEl.TryGetUInt64(out ulong num))
                                bbEntityRefs.Add(num);
                        }
                    }

                    if (string.IsNullOrEmpty(key))
                        continue;

                    if (realType == 14 && vEl.TryGetProperty("valueArray", out var vArr) && vArr.ValueKind == JsonValueKind.Array)
                    {
                        var ids = new List<ulong>();
                        foreach (var item in vArr.EnumerateArray())
                        {
                            if (item.TryGetProperty("valueBit64", out var bit) && bit.TryGetInt64(out long raw) && raw > 0)
                                ids.Add((ulong)raw);
                        }
                        listDefaults.Add(new ParsedEntityListEntry(key, ids));
                        continue;
                    }

                    bbDefaults.Add(new ParsedBlackboardEntry(key, ParseBlackboardParam(realType, vEl)));
                }
            }

            var referencedLogic = new HashSet<ulong>();
            CollectLogicIds(root, referencedLogic);

            bool hasDataMap = root.TryGetProperty("dataMap", out var dataMap) && dataMap.ValueKind == JsonValueKind.Object;
            var headers = new List<ParsedScriptNode>();
            var actions = new List<ParsedScriptNode>();
            var getters = new List<ParsedScriptNode>();
            var actionsById = new Dictionary<int, JsonElement>();
            var gettersById = new Dictionary<int, JsonElement>();
            var requiredQuests = new List<string>();
            bool dupActions = false;
            bool dupGetters = false;
            bool hasHeaderArr = false;
            bool hasActionArr = false;
            bool hasGetterArr = false;

            if (hasDataMap)
            {
                if (dataMap.TryGetProperty("headerList", out var hl) && hl.ValueKind == JsonValueKind.Array)
                {
                    hasHeaderArr = true;
                    foreach (var h in hl.EnumerateArray())
                    {
                        string type = ShortTypeName(h);
                        int id = ReadInt(h, "_ID", -1);
                        int nextId = ReadInt(h, "_nextID", -1);
                        headers.Add(new ParsedScriptNode(h, type, id, nextId));
                        if (!string.IsNullOrEmpty(type))
                            headerTypes.Add(type);
                    }
                }

                if (dataMap.TryGetProperty("actionList", out var al) && al.ValueKind == JsonValueKind.Array)
                {
                    hasActionArr = true;
                    foreach (var a in al.EnumerateArray())
                    {
                        string type = ShortTypeName(a);
                        int id = ReadInt(a, "_ID", -1);
                        int nextId = ReadInt(a, "_nextID", -1);
                        actions.Add(new ParsedScriptNode(a, type, id, nextId));
                        if (a.TryGetProperty("_ID", out var idEl) && idEl.ValueKind == JsonValueKind.Number)
                        {
                            int numId = idEl.GetInt32();
                            if (actionsById.ContainsKey(numId)) dupActions = true;
                            actionsById[numId] = a;
                        }
                    }
                }

                if (dataMap.TryGetProperty("getterList", out var gl) && gl.ValueKind == JsonValueKind.Array)
                {
                    hasGetterArr = true;
                    foreach (var g in gl.EnumerateArray())
                    {
                        string type = ShortTypeName(g);
                        int id = ReadGetterId(g);
                        getters.Add(new ParsedScriptNode(g, type, id, -1));
                        if (id >= 0)
                        {
                            if (gettersById.ContainsKey(id)) dupGetters = true;
                            gettersById[id] = g;
                        }
                        if (type == "CheckMissionQuestIdIsProcessing")
                        {
                            string qid = ReadNestedConstString(g, "_missionId");
                            if (!string.IsNullOrEmpty(qid))
                                requiredQuests.Add(qid);
                        }
                    }
                }
            }

            bool emptyActionless = hasDataMap && hasBb && bbArrayEmpty &&
                                    hasHeaderArr && headers.Count == 0 &&
                                    hasActionArr && actions.Count == 0 &&
                                    hasGetterArr && getters.Count == 0;

            return new ParsedLevelScriptGraph(headerTypes)
            {
                Root = root,
                HasDataMap = hasDataMap,
                DataMap = hasDataMap ? dataMap : default,
                IsEmptyActionlessGraph = emptyActionless,
                Headers = headers,
                Actions = actions,
                Getters = getters,
                ActionsById = actionsById,
                GettersById = gettersById,
                HasDuplicateActionIds = dupActions,
                HasDuplicateGetterIds = dupGetters,
                BlackboardDefaults = bbDefaults,
                EntityListDefaults = listDefaults,
                RequiredProcessingQuests = requiredQuests,
                ReferencedLogicIds = referencedLogic,
                BlackboardEntityRefIds = bbEntityRefs
            };
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException)
        {
            return new ParsedLevelScriptGraph(new HashSet<string>(StringComparer.Ordinal)) { ParseError = ex.Message };
        }
    }

    public static DynamicParameter CloneParameter(DynamicParameter source)
    {
        var copy = new DynamicParameter
        {
            ValueType = source.ValueType,
            RealType = source.RealType
        };
        copy.ValueBoolList.AddRange(source.ValueBoolList);
        copy.ValueIntList.AddRange(source.ValueIntList);
        copy.ValueFloatList.AddRange(source.ValueFloatList);
        copy.ValueStringList.AddRange(source.ValueStringList);
        return copy;
    }

    internal static string ShortTypeName(JsonElement elem)
    {
        if (!elem.TryGetProperty("$type", out var tEl) || tEl.ValueKind != JsonValueKind.String)
            return string.Empty;
        string full = tEl.GetString() ?? string.Empty;
        int comma = full.IndexOf(',', StringComparison.Ordinal);
        string typeName = comma >= 0 ? full[..comma] : full;
        int dot = typeName.LastIndexOf('.');
        return dot >= 0 ? typeName[(dot + 1)..] : typeName;
    }

    private static int ReadInt(JsonElement elem, string prop, int fallback) =>
        elem.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out int v)
            ? v
            : fallback;

    private static int ReadGetterId(JsonElement g)
    {
        if (g.TryGetProperty("_id", out var id1) && id1.ValueKind == JsonValueKind.Number && id1.TryGetInt32(out int v1))
            return v1;
        if (g.TryGetProperty("_ID", out var id2) && id2.ValueKind == JsonValueKind.Number && id2.TryGetInt32(out int v2))
            return v2;
        return -1;
    }

    private static string ReadNestedConstString(JsonElement elem, string propName) =>
        elem.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.Object &&
        p.TryGetProperty("constValue", out var cv) && cv.ValueKind == JsonValueKind.String
            ? cv.GetString() ?? string.Empty
            : string.Empty;

    private static void CollectLogicIds(JsonElement element, HashSet<ulong> ids)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var child in element.EnumerateArray())
                CollectLogicIds(child, ids);
        }
        else if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty("logicId", out var id) && id.TryGetUInt64(out ulong number))
                ids.Add(number);
            foreach (var child in element.EnumerateObject())
                CollectLogicIds(child.Value, ids);
        }
    }

    private static DynamicParameter ParseBlackboardParam(int realType, JsonElement vEl)
    {
        var param = new DynamicParameter { RealType = realType };
        if (!vEl.TryGetProperty("valueArray", out var vArr) || vArr.ValueKind != JsonValueKind.Array)
            return param;

        if (realType == 1)
        {
            param.ValueType = 1;
            foreach (var item in vArr.EnumerateArray())
                param.ValueBoolList.Add(item.TryGetProperty("valueBit64", out var b) && b.GetInt64() != 0);
        }
        else if (realType == 5)
        {
            param.ValueType = 5;
            foreach (var item in vArr.EnumerateArray())
                param.ValueFloatList.Add(item.TryGetProperty("valueBit64", out var b)
                    ? BitConverter.Int32BitsToSingle((int)b.GetInt64())
                    : 0f);
        }
        else
        {
            param.ValueType = 3;
            foreach (var item in vArr.EnumerateArray())
                param.ValueIntList.Add(item.TryGetProperty("valueBit64", out var b) ? b.GetInt64() : 0);
        }
        return param;
    }
}
