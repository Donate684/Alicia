using System;

namespace Alicia.Core.Network;

public record PacketSniffItem(
    DateTime Timestamp,
    string Direction,
    int CmdId,
    string CmdName,
    ulong SeqId,
    int BodyLength,
    string HexPreview,
    string Summary
);
