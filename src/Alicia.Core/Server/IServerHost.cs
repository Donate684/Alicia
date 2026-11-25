using System;
using System.Diagnostics.CodeAnalysis;
using Alicia.Core.Network;

namespace Alicia.Core.Server;

public interface IServerHost : IDisposable
{
    event Action<string, string, string>? OnLog;
    event Action<int>? OnPlayerCountChanged;
    event Action<PacketSniffItem>? OnPacketSniffed;

    bool IsRunning { get; }
    void Start(int configPort, int gamePort);

    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords")]
    void Stop();
}
