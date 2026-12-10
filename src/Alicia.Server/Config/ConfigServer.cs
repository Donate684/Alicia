using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Alicia.Server.Config;

public sealed class ConfigServer : IDisposable
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _listenTask;

    public event Action<string, string, string>? OnLog;
    public Func<string>? DebugStateProvider { get; set; }

    public bool IsRunning => _listener != null && _listener.IsListening;

    public void Start(int port = 21041)
    {
        Stop();

        _cts = new CancellationTokenSource();
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://127.0.0.1:{port}/");

        try
        {
            _listener.Start();
            OnLog?.Invoke("SUCCESS", "ConfigServer", $"Listening on http://127.0.0.1:{port}/");
            _listenTask = Task.Run(() => ListenLoopAsync(_listener, _cts.Token));
        }
        catch (Exception ex)
        {
            OnLog?.Invoke("ERROR", "ConfigServer", $"Failed to start on port {port}: {ex.Message}");
            throw;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Close();
        _listener = null;
    }

    private async Task ListenLoopAsync(HttpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && listener.IsListening)
        {
            try
            {
                var context = await listener.GetContextAsync();
                _ = Task.Run(() => HandleRequestAsync(context));
            }
            catch when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke("WARN", "ConfigServer", $"Listener error: {ex.Message}");
            }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext ctx)
    {
        var req = ctx.Request;
        var resp = ctx.Response;
        string path = req.Url?.AbsolutePath ?? "/";

        OnLog?.Invoke("INFO", "HTTP", $"{req.HttpMethod} {path}");

        string responseJson = string.Empty;
        int statusCode = 200;

        try
        {
            if (path.Contains("/network_config"))
            {
                responseJson = JsonSerializer.Serialize(new
                {
                    addr = "127.0.0.1",
                    port = 1337,
                    sdkenv = 2,
                    channel = "prod",
                    asset = "https://beyond.hg-cdn.com/asset/",
                    eventlogid = "event_log_id_xyz",
                    netlogurl = "http://127.0.0.1:3000/log",
                    netlogid = "net_log_id_xyz",
                    hglic = "some_license",
                    hgage = "18+",
                    gatebltin = "127.0.0.1:21041",
                    gamebltin = "127.0.0.1:21041",
                    appver = "0.1.4",
                    srvclose = "",
                    appudt = "",
                    gameclose = ""
                });
            }
            else if (path.Contains("/game_config"))
            {
                responseJson = JsonSerializer.Serialize(new
                {
                    mockLogin = true,
                    selectSrv = false,
                    enableHotUpdate = false,
                    enableEntitySpawnLog = false
                });
            }
            else if (path.Equals("/get_server_list", StringComparison.OrdinalIgnoreCase))
            {
                responseJson = JsonSerializer.Serialize(new
                {
                    servers = new
                    {
                        name = "Alicia-NET11",
                        addr = "127.0.0.1",
                        port = 1337
                    }
                });
            }
            else if (path.Contains("/token_by_email_password"))
            {
                responseJson = JsonSerializer.Serialize(new
                {
                    token = "yrn7R4g6IO0njm7VO96Uazwj"
                });
            }
            else if (path.Contains("/token_by_channel_token"))
            {
                responseJson = SuccessResponse(new
                {
                    token = "yrn7R4g6IO0njm7VO96Uazwj",
                    userId = "1234567890",
                    appId = 3,
                    channelMasterId = 6
                });
            }
            else if (path.Contains("/user/info/v1/basic"))
            {
                responseJson = SuccessResponse(new
                {
                    hgid = "1337",
                    email = "whatever*****@proton.com",
                    realEmail = "whatever50503@proton.com",
                    isLatestUserAgreement = true,
                    nickName = ""
                });
            }
            else if (path.Contains("/u8/user/auth/v2/grant") || path.Contains("/user/oauth2/v2/grant"))
            {
                responseJson = SuccessResponse(new
                {
                    userId = "1234567890",
                    token = "yrn7R4g6IO0njm7VO96Uazwj",
                    channelMasterId = 6,
                    email = "whatever50503@proton.com",
                    hgid = "1337",
                    typeReceived = 1
                });
            }
            else if (path.Contains("/app/v1/config"))
            {
                responseJson = "{\"data\":{\"agreementUrl\":{\"register\":\"https://user.gryphline.com/protocol/plain/terms_of_service\"},\"app\":{\"enableAutoLogin\":true,\"needShowName\":true,\"displayName\":{\"en-us\":\"Arknights: Endfield\"}}},\"msg\":\"OK\",\"status\":0,\"type\":\"A\"}";
            }
            else if (path.Contains("/get_latest"))
            {
                responseJson = SuccessResponse(new
                {
                    action = 0,
                    version = "0.5.28",
                    pkg = new { packs = Array.Empty<string>(), total_size = "0", file_path = "", url = "", md5 = "", package_size = "0", file_id = "0", sub_channel = "" }
                });
            }
            else if (path.Equals("/debug/state", StringComparison.OrdinalIgnoreCase))
            {
                if (DebugStateProvider is { } debugState)
                    responseJson = debugState();
                else
                {
                    statusCode = 404;
                    responseJson = "{\"error\":\"Not found\"}";
                }
            }
            else
            {
                responseJson = "{\"msg\":\"OK\",\"status\":0}";
            }
        }
        catch (Exception ex)
        {
            statusCode = 500;
            responseJson = JsonSerializer.Serialize(new { error = ex.Message });
        }

        resp.StatusCode = statusCode;
        resp.ContentType = "application/json; charset=utf-8";
        byte[] buffer = Encoding.UTF8.GetBytes(responseJson);
        resp.ContentLength64 = buffer.Length;
        await resp.OutputStream.WriteAsync(buffer);
        resp.OutputStream.Close();
    }

    private static string SuccessResponse<T>(T data)
    {
        return JsonSerializer.Serialize(new
        {
            data,
            msg = "OK",
            status = 0,
            type = "A"
        });
    }

    public void Dispose()
    {
        Stop();
    }
}
