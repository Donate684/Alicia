using System;
using System.Threading.Tasks;

namespace Alicia.Core.Network;

public interface INetworkModule
{
    string Name { get; }
    string Version { get; }
    Task InitializeAsync();
    Task ShutdownAsync();
}

public interface IPacketHandler
{
    int CommandId { get; }
    Task HandleAsync(byte[] payload, Action<byte[]> reply);
}
