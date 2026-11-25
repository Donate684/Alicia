using ProtoBuf;
using System;
using System.Buffers.Binary;
using System.IO;
using Alicia.Core.Network.Packets;

namespace Alicia.Core.Network;

public static class FrameCodec
{
    public static byte[] Encode<T>(CmdId cmdId, ulong seqId, T payload) where T : class
    {
        using var bodyStream = new MemoryStream();
        Serializer.Serialize(bodyStream, payload);
        byte[] bodyBytes = bodyStream.ToArray();

        return EncodeRaw((int)cmdId, seqId, bodyBytes);
    }

    public static byte[] EncodeRaw(int cmdId, ulong seqId, byte[] bodyBytes)
    {
        var head = new CsHead
        {
            MsgId = cmdId,
            UpSeqId = seqId,
            DownSeqId = 0
        };

        using var headStream = new MemoryStream();
        Serializer.Serialize(headStream, head);
        byte[] headBytes = headStream.ToArray();

        if (headBytes.Length > 255)
            throw new InvalidOperationException($"Head length {headBytes.Length} exceeds 1 byte capacity.");

        if (bodyBytes.Length > 65535)
            throw new InvalidOperationException($"Body length {bodyBytes.Length} exceeds 2 byte capacity.");

        byte[] frame = new byte[3 + headBytes.Length + bodyBytes.Length];
        frame[0] = (byte)headBytes.Length;
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(1, 2), (ushort)bodyBytes.Length);

        headBytes.CopyTo(frame.AsSpan(3));
        bodyBytes.CopyTo(frame.AsSpan(3 + headBytes.Length));

        return frame;
    }

    public static bool TryDecode(ReadOnlySpan<byte> buffer, out CsHead? head, out byte[] body, out int consumedBytes)
    {
        head = null;
        body = [];
        consumedBytes = 0;

        if (buffer.Length < 3) return false;

        int headLen = buffer[0];
        int bodyLen = BinaryPrimitives.ReadUInt16LittleEndian(buffer.Slice(1, 2));
        int totalExpected = 3 + headLen + bodyLen;

        if (buffer.Length < totalExpected) return false;

        var headSpan = buffer.Slice(3, headLen);
        var bodySpan = buffer.Slice(3 + headLen, bodyLen);

        using var headStream = new MemoryStream(headSpan.ToArray());
        head = Serializer.Deserialize<CsHead>(headStream);
        body = bodySpan.ToArray();
        consumedBytes = totalExpected;

        return true;
    }
}
