using System.Text.Json;
using System.Text.Json.Nodes;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Diagnostics;

public sealed record ReferencePacket(string Direction, string FrameBase64);
public sealed class ReferenceTrace
{
    public int Version { get; set; } = 1;
    public string Provenance { get; set; } = "";
    public string Scope { get; set; } = "";
    public List<ReferencePacket> Packets { get; set; } = [];
    public void Validate()
    {
        if (Version != 1 || string.IsNullOrWhiteSpace(Provenance) || string.IsNullOrWhiteSpace(Scope))
            throw new InvalidDataException("Reference trace needs version1, provenance and scope. Never label a reconstructed server trace as original behavior.");
        foreach (var packet in Packets)
        {
            if (packet.Direction is not ("IN" or "OUT")) throw new InvalidDataException("Reference direction must be IN/OUT.");
            Decode(packet.FrameBase64);
        }
    }
    public static ReferenceTrace FromRecording(DiagnosticRecording recording, string provenance)
    {
        var trace = new ReferenceTrace { Provenance = provenance, Scope = "Recorded Alicia server episode; this is not evidence of original-server correctness." };
        foreach (var step in recording.Segments.SelectMany(s => s.Steps))
        {
            if (step.Kind == "packet")
            {
                byte[] head = Convert.FromBase64String(step.HeaderBase64), body = Convert.FromBase64String(step.BodyBase64);
                if (head.Length > 255 || body.Length > ushort.MaxValue) throw new InvalidDataException("Frame is too large.");
                byte[] frame = [(byte)head.Length, (byte)body.Length, (byte)(body.Length >> 8), .. head, .. body];
                trace.Packets.Add(new("IN", Convert.ToBase64String(frame)));
            }
            trace.Packets.AddRange(step.OutgoingFramesBase64.Select(f => new ReferencePacket("OUT", f)));
        }
        trace.Validate(); return trace;
    }
    public static List<string> Compare(ReferenceTrace expected, ReferenceTrace actual, bool semantic = false)
    {
        expected.Validate(); actual.Validate(); var issues = new List<string>();
        if (expected.Packets.Count != actual.Packets.Count) issues.Add($"Packet count: expected {expected.Packets.Count}, actual {actual.Packets.Count}.");
        for (int i = 0; i < Math.Min(expected.Packets.Count, actual.Packets.Count); i++)
        {
            var e = expected.Packets[i]; var a = actual.Packets[i];
            if (e.Direction != a.Direction || (semantic ? Semantic(e) != Semantic(a) : e.FrameBase64 != a.FrameBase64))
            {
                issues.Add($"First packet divergence at ordinal {i}: expected {Describe(e)}, actual {Describe(a)}.");
                var differences = DiagnosticStateDiff.Compare(ToComparable(e, semantic), ToComparable(a, semantic), out _, 5);
                foreach (var diff in differences) issues.Add($"  {diff.Path}: expected {diff.BeforeJson ?? "absent"}, actual {diff.AfterJson ?? "absent"}");
                break;
            }
        }
        return issues;
    }
    public static (CsHead Head, byte[] Body) Decode(string base64)
    {
        byte[] bytes = Convert.FromBase64String(base64);
        if (bytes.Length < 3 || bytes[0] == 0 || bytes.Length != 3 + bytes[0] + bytes[1] + (bytes[2] << 8))
            throw new InvalidDataException("Invalid reference frame length.");
        using var head = new MemoryStream(bytes, 3, bytes[0]);
        return (Serializer.Deserialize<CsHead>(head), bytes[(3 + bytes[0])..]);
    }
    private static string Describe(ReferencePacket packet)
    {
        var data = Decode(packet.FrameBase64);
        return packet.Direction + " " + CmdIdHelper.ResolveName(packet.Direction, data.Head.MsgId);
    }
    private static string Semantic(ReferencePacket packet) => DiagnosticJson.Canonical(ToComparable(packet, true));
    private static JsonElement ToComparable(ReferencePacket packet, bool semantic)
    {
        var (head, body) = Decode(packet.FrameBase64);
        string name = CmdIdHelper.ResolveName(packet.Direction, head.MsgId);
        Type? type = typeof(CsHead).Assembly.GetType("Alicia.Core.Network.Packets." + name);
        JsonNode? node = null;
        if (type != null)
        {
            try
            {
                using var stream = new MemoryStream(body);
                object payload = Serializer.NonGeneric.Deserialize(type, stream);
                node = JsonSerializer.SerializeToNode(payload, type, DiagnosticJson.Options);
            }
            catch (ProtoException) { }
        }
        node ??= JsonValue.Create(Convert.ToHexString(body));
        if (semantic) Normalize(node);
        return JsonSerializer.SerializeToElement(new
        {
            packet.Direction, head.MsgId, UpSeqId = semantic ? 0UL : head.UpSeqId,
            DownSeqId = semantic ? 0UL : head.DownSeqId, Body = node
        });
    }
    private static void Normalize(JsonNode? node)
    {
        if (node is JsonObject obj)
        {
            foreach (string key in new[] { "ServerTime", "Tms", "ServerTs" }) obj.Remove(key);
            foreach (var property in obj) Normalize(property.Value);
        }
        else if (node is JsonArray array) foreach (var value in array) Normalize(value);
    }
}
