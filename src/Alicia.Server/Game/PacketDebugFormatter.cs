using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alicia.Core.Network;

namespace Alicia.Server.Game;

/// <summary>
/// Produces compact, human- and LLM-readable wire/object summaries for non-spam packets.
/// </summary>
internal static class PacketDebugFormatter
{
    private const int MaxDetailChars = 1600;
    private const int MaxWireHexBytes = 128;

    private static readonly JsonSerializerOptions CompactJson = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        WriteIndented = false
    };

    public static string FormatOutgoing<T>(int cmdId, T payload) where T : class
    {
        if (CmdIdHelper.IsNoiseCommand("OUT", cmdId))
            return string.Empty;

        try
        {
            string json = JsonSerializer.Serialize(payload, CompactJson);
            return Truncate(json, MaxDetailChars);
        }
        catch (Exception ex)
        {
            return $"{{serialize_err: \"{ex.Message}\"}}";
        }
    }

    public static string FormatIncoming(int cmdId, byte[] bodyBuf)
    {
        if (CmdIdHelper.IsNoiseCommand("IN", cmdId))
            return string.Empty;

        if (bodyBuf.Length == 0)
            return "{}";

        string fields = FormatWireFields(bodyBuf, depth: 0, maxFields: 20);
        int hexLen = Math.Min(bodyBuf.Length, MaxWireHexBytes);
        string hex = BitConverter.ToString(bodyBuf, 0, hexLen).Replace("-", " ");
        string suffix = bodyBuf.Length > MaxWireHexBytes ? $" ...(+{bodyBuf.Length - MaxWireHexBytes}B)" : string.Empty;
        string combined = $"Fields=[{fields}] FullHex=[{hex}{suffix}]";
        return Truncate(combined, MaxDetailChars);
    }

    public static string FormatWireFields(byte[] buf, int depth = 0, int maxFields = 16)
    {
        var parts = new List<string>();
        int pos = 0;

        while (pos < buf.Length && parts.Count < maxFields)
        {
            if (!TryReadVarint(buf, ref pos, out ulong key)) break;
            int field = (int)(key >> 3);
            int wire = (int)(key & 7);
            if (field <= 0) break;

            switch (wire)
            {
                case 0:
                    if (!TryReadVarint(buf, ref pos, out ulong val)) return Join(parts);
                    parts.Add($"#{field}={val}");
                    break;

                case 1:
                    if (pos + 8 > buf.Length) return Join(parts);
                    double d = BitConverter.ToDouble(buf, pos);
                    pos += 8;
                    parts.Add($"#{field}=f64:{d:0.###}");
                    break;

                case 2:
                    if (!TryReadVarint(buf, ref pos, out ulong lenU) || lenU > (ulong)(buf.Length - pos))
                        return Join(parts);
                    int len = (int)lenU;
                    parts.Add(FormatLengthDelimited(field, buf, pos, len, depth));
                    pos += len;
                    break;

                case 5:
                    if (pos + 4 > buf.Length) return Join(parts);
                    float f = BitConverter.ToSingle(buf, pos);
                    pos += 4;
                    parts.Add($"#{field}=f32:{f:0.###}");
                    break;

                default:
                    return Join(parts);
            }
        }

        return Join(parts);
    }

    private static string FormatLengthDelimited(int field, byte[] buf, int offset, int len, int depth)
    {
        if (len == 0) return $"#{field}=\"\"";

        bool isPrintableAscii = true;
        for (int i = 0; i < len; i++)
        {
            byte b = buf[offset + i];
            if (b < 0x20 || b >= 0x7F)
            {
                isPrintableAscii = false;
                break;
            }
        }

        if (isPrintableAscii)
        {
            string s = Encoding.UTF8.GetString(buf, offset, Math.Min(len, 96));
            return len > 96 ? $"#{field}=\"{s}...({len}B)\"" : $"#{field}=\"{s}\"";
        }

        if (depth == 0 && len <= 256)
        {
            byte[] slice = new byte[len];
            Buffer.BlockCopy(buf, offset, slice, 0, len);
            string nested = FormatWireFields(slice, depth + 1, maxFields: 8);
            if (!string.IsNullOrEmpty(nested) && nested != "unparsed")
                return $"#{field}={{{nested}}}";
        }

        return $"#{field}=bytes[{len}]";
    }

    private static string Join(List<string> parts) =>
        parts.Count > 0 ? string.Join(", ", parts) : "unparsed";

    private static bool TryReadVarint(byte[] buf, ref int pos, out ulong value)
    {
        value = 0;
        int shift = 0;
        while (pos < buf.Length && shift <= 63)
        {
            byte b = buf[pos++];
            value |= (ulong)(b & 0x7F) << shift;
            if ((b & 0x80) == 0) return true;
            shift += 7;
        }
        return false;
    }

    private static string Truncate(string s, int maxChars) =>
        s.Length <= maxChars ? s : string.Concat(s.AsSpan(0, maxChars), "...(truncated)");
}
