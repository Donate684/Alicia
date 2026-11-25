using System;
using Alicia.Core.Network;
using Alicia.Core.Server;
using Alicia.Server.Config;
using Alicia.Server.Game;

namespace Alicia.Server;

public class ServerHost : IServerHost
{
    private readonly ConfigServer _config = new();
    private readonly GameServer _game = new();

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
    public event Action<PacketSniffItem>? OnPacketSniffed;

    public bool IsRunning { get; private set; }

    public ServerHost()
    {
        _config.OnLog += (level, src, msg) => OnLog?.Invoke(level, src, msg);
        _game.OnLog += (level, src, msg) => OnLog?.Invoke(level, src, msg);
        _game.OnPlayerCountChanged += count => OnPlayerCountChanged?.Invoke(count);
        _game.OnPacketSniffed += item => OnPacketSniffed?.Invoke(item);
    }

    public void Start(int configPort, int gamePort)
    {
        _config.Start(configPort);
        _game.Start(gamePort);
        IsRunning = true;
    }

    public System.Threading.Tasks.Task<string> ExecuteGmCommandAsync(string command) =>
        _game.ExecuteGmCommandAsync(command);

    public void Stop()
    {
        _config.Stop();
        _game.Stop();
        IsRunning = false;
    }

    public void Dispose()
    {
        Stop();
        GC.SuppressFinalize(this);
    }
}
