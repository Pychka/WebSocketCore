using System.Net;
using AdditionalHelpers;

namespace ServerCore.Rooms;

public class MainSettings
{
    public int? Port { get; set; }

    public string? Ip { get; set; }

    public CancellationTokenSource Token = new();

    public ILogService? LogService = null!;

    public long BufferSize = 1024 * 4;

    /// <summary>
    /// Set the address (IP:port) that the server will listen on.
    /// </summary>
    /// <param name="port"></param>
    /// <param name="ip"></param>
    /// <returns></returns>
    public MainSettings SetAddress(int port, string ip)
    {
        Port = port;
        Ip = ip;
        return this;
    }

    /// <summary>
    /// On logging errors
    /// </summary>
    /// <param name="logService"></param>
    /// <returns></returns>
    public MainSettings UseLogging(ILogService logService)
    {
        LogService = logService;
        return this;
    }

    /// <summary>
    /// Set client messages size
    /// </summary>
    /// <param name="bufferSize"></param>
    /// <returns></returns>
    public MainSettings SetBufferSize(long bufferSize)
    {
        BufferSize = bufferSize;
        return this;
    }

    /// <summary>
    /// Set cancellation token
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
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

        return new(listener, name, BufferSize, LogService);
    }
}
