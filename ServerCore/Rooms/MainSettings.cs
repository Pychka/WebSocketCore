using System.Net;
using AdditionalHelpers;

namespace ServerCore.Rooms;

public class MainSettings
{
    public int? Port { get; set; }
    public string? Ip { get; set; }

    public CancellationTokenSource Token = new();

    public ILogService? LogService = null!;

    public MainSettings SetAddress(int port, string ip)
    {
        Port = port;
        Ip = ip;
        return this;
    }

    public MainSettings UseLogging(ILogService logService)
    {
        LogService = logService;
        return this;
    }
    public MainSettings SetToken(CancellationTokenSource cancellationToken)
    {
        Token = cancellationToken;
        return this;
    }
    public Main Build(string name)
    {
        if (Port is null)
            throw new("Port is null");
        if (Ip is null)
            throw new("Ip is null");
        if (LogService is null)
            throw new("LogService is null");

        HttpListener listener = new();
        listener.Prefixes.Add($"http://+:{Port}/");
        LogService.LogInfo(LogType.Info, $"ws://{Ip}:{Port}/", "Server");

        return new(listener, name, LogService);
    }
}
