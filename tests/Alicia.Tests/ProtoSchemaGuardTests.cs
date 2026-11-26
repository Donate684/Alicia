using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ProtoSchemaGuardTests
{
    private sealed record ProstField(int Tag, string ProstType, bool IsRepeated, bool? Packed);

    [Fact]
    public void CorePacketTypes_MatchProtoReference_TagsAndWireTypes()
    {
        string protoPath = ResolveRepoFile("docs", "proto_reference.rs");
        var rustStructs = ParseProtoReference(File.ReadAllText(protoPath));
        Assert.True(rustStructs.Count > 100, "proto_reference.rs must parse >100 structs");

        var coreAsm = typeof(CsHead).Assembly;
        var contractTypes = coreAsm.GetTypes()
            .Where(t => t.Namespace == "Alicia.Core.Network.Packets" && t.GetCustomAttribute<ProtoContractAttribute>() != null)
            .ToList();

        Assert.NotEmpty(contractTypes);

        var mismatches = new List<string>();
        int checkedFields = 0;

        foreach (var type in contractTypes)
        {
            if (!rustStructs.TryGetValue(type.Name, out var rustFields))
                continue;

            var byTag = rustFields.ToDictionary(f => f.Tag);
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var pm = prop.GetCustomAttribute<ProtoMemberAttribute>();
                if (pm == null) continue;

                if (!byTag.TryGetValue(pm.Tag, out var rf))
                {
                    mismatches.Add($"{type.Name}.{prop.Name} tag={pm.Tag} does not exist in proto_reference.rs");
                    continue;
                }

                checkedFields++;
                string? wireErr = CheckWireCompatibility(type.Name, prop.Name, prop.PropertyType, rf);
                if (wireErr != null)
                    mismatches.Add(wireErr);
            }
        }

        Assert.True(checkedFields > 150, $"Expected >150 checked fields, got {checkedFields}");
        Assert.True(mismatches.Count == 0, "Proto schema mismatches:\n" + string.Join('\n', mismatches));
    }

    [Fact]
    public void CriticalInvariants_AttrInfoAndUnpackedFields_AreEnforced()
    {
        // AttrInfo tags 2 & 3 MUST be double (64-bit fixed wire type 1), never float (32-bit wire type 5)
        Assert.Equal(typeof(double), typeof(AttrInfo).GetProperty(nameof(AttrInfo.BasicValue))!.PropertyType);
        Assert.Equal(typeof(double), typeof(AttrInfo).GetProperty(nameof(AttrInfo.Value))!.PropertyType);

        // Unpacked repeated fields per AGENTS.md & Endfield client
        Assert.False(typeof(CsItemBagFactoryDepotToBag).GetProperty(nameof(CsItemBagFactoryDepotToBag.InstIdList))!
            .GetCustomAttribute<ProtoMemberAttribute>()!.IsPacked);
        Assert.False(typeof(CsItemBagBagToFactoryDepot).GetProperty(nameof(CsItemBagBagToFactoryDepot.GridList))!
            .GetCustomAttribute<ProtoMemberAttribute>()!.IsPacked);
        Assert.False(typeof(CsFactoryHsFb).GetProperty(nameof(CsFactoryHsFb.NodeIdList))!
            .GetCustomAttribute<ProtoMemberAttribute>()!.IsPacked);

        // CmdIdHelper directional disambiguation
        Assert.Equal("CsSceneSubmitItem", CmdIdHelper.ResolveName("IN", 105));
        Assert.Equal("ScItemBagBagToFactoryDepot", CmdIdHelper.ResolveName("OUT", 107));
        Assert.Equal("ScObjectEnterView", CmdIdHelper.ResolveName("OUT", 21));
        Assert.Equal("ScFactoryHs", CmdIdHelper.ResolveName("OUT", 221));
    }

    private static string? CheckWireCompatibility(string typeName, string propName, Type clrType, ProstField rf)
    {
        Type coreType = Nullable.GetUnderlyingType(clrType) ?? clrType;
        if (coreType.IsGenericType && coreType.GetGenericTypeDefinition() == typeof(List<>))
            coreType = coreType.GetGenericArguments()[0];

        if (rf.ProstType == "double" && coreType == typeof(float))
            return $"{typeName}.{propName} (tag {rf.Tag}): proto is double (f64 wire=1) but C# is float (f32 wire=5)";
        if (rf.ProstType == "float" && coreType == typeof(double))
            return $"{typeName}.{propName} (tag {rf.Tag}): proto is float (f32 wire=5) but C# is double (f64 wire=1)";
        if (rf.ProstType == "string" && coreType != typeof(string))
            return $"{typeName}.{propName} (tag {rf.Tag}): proto is string but C# is {coreType.Name}";
        if (rf.ProstType == "bytes" && coreType != typeof(byte[]))
            return $"{typeName}.{propName} (tag {rf.Tag}): proto is bytes but C# is {coreType.Name}";

        return null;
    }

    private static Dictionary<string, List<ProstField>> ParseProtoReference(string src)
    {
        var result = new Dictionary<string, List<ProstField>>(StringComparer.Ordinal);
        var lines = src.Split('\n');
        string? currentStruct = null;
        ProstField? pendingField = null;

        var structRx = new Regex(@"^pub struct (\w+)\s*\{", RegexOptions.Compiled);
        var attrRx = new Regex(@"#\[prost\((.+)\)\]", RegexOptions.Compiled);
        var tagRx = new Regex(@"\btag\s*=\s*""(\d+)""", RegexOptions.Compiled);
        var tagsRx = new Regex(@"\btags\s*=\s*""([0-9,\s]+)""", RegexOptions.Compiled);
        var packedRx = new Regex(@"packed\s*=\s*""(true|false)""", RegexOptions.Compiled);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            var sm = structRx.Match(line);
            if (sm.Success)
            {
                currentStruct = sm.Groups[1].Value;
                result[currentStruct] = [];
                pendingField = null;
                continue;
            }

            if (line == "}")
            {
                currentStruct = null;
                pendingField = null;
                continue;
            }

            if (currentStruct == null) continue;

            var am = attrRx.Match(line);
            if (am.Success)
            {
                string inner = am.Groups[1].Value;
                string firstToken = inner.Split(',')[0].Trim();
                bool isRepeated = inner.Contains("repeated", StringComparison.Ordinal);
                bool? packed = null;
                var pm = packedRx.Match(inner);
                if (pm.Success) packed = pm.Groups[1].Value == "true";

                var tm = tagRx.Match(inner);
                if (tm.Success)
                {
                    int tag = int.Parse(tm.Groups[1].Value, CultureInfo.InvariantCulture);
                    pendingField = new ProstField(tag, firstToken, isRepeated, packed);
                    result[currentStruct].Add(pendingField);
                    continue;
                }

                var tsm = tagsRx.Match(inner);
                if (tsm.Success)
                {
                    foreach (string rawTag in tsm.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (int.TryParse(rawTag, CultureInfo.InvariantCulture, out int oneofTag))
                            result[currentStruct].Add(new ProstField(oneofTag, "oneof", false, null));
                    }
                }
            }
            else
            {
                var multiTsm = tagsRx.Match(line);
                if (multiTsm.Success)
                {
                    foreach (string rawTag in multiTsm.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (int.TryParse(rawTag, CultureInfo.InvariantCulture, out int oneofTag))
                            result[currentStruct].Add(new ProstField(oneofTag, "oneof", false, null));
                    }
                }
            }
        }

        return result;
    }

    internal static string ResolveRepoFile(params string[] relativeParts)
    {
        string? dir = AppContext.BaseDirectory;
        for (int i = 0; i < 8 && dir != null; i++)
        {
            string direct = Path.Combine([dir, .. relativeParts]);
            if (File.Exists(direct)) return direct;
            string nested = Path.Combine([dir, "Alicia", .. relativeParts]);
            if (File.Exists(nested)) return nested;
            dir = Directory.GetParent(dir)?.FullName;
        }
        throw new FileNotFoundException($"Could not locate {Path.Combine(relativeParts)}");
    }
}
