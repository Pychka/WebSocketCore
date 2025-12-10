using System.Collections.Concurrent;
using System.Net;
using AdditionalHelpers;

namespace ServerCore.Rooms;

/// <summary>
/// This is the heart of your WS server
/// </summary>
/// <param name="listener"></param>
/// <param name="name">Name of the main room</param>
/// <param name="bufferSize"></param>
/// <param name="LogService"></param>
public partial class Main(HttpListener listener, string name, long bufferSize, ILogService LogService) : Room(name, bufferSize, LogService), IDisposable
{

    private readonly HttpListener _listener = listener;
    public int Port { get; set; }
    public string Ip { get; set; } = null!;

    public CancellationTokenSource Token = new();

    public ConcurrentDictionary<string, Room> Rooms = [];

    /// <summary>
    /// This is the starting point of the server
    /// </summary>
    /// <returns></returns>
    public async Task Start()
    {
        LogService.LogInfo(LogType.Info, "start", "Server");
        _listener.Start();

        try
        {
            while (!Token.Token.IsCancellationRequested)
            {
                var context = await _listener.GetContextAsync();
                if (context.Request.IsWebSocketRequest)
                {
                    var wsContext = await context.AcceptWebSocketAsync(null);
                    _ = HandleWebSocketAsync(new(wsContext.WebSocket), Token.Token);
                }
                else
                {
                    context.Response.StatusCode = 400;
                    context.Response.Close();
                }
            }
        }
        catch (Exception ex)
        {
            LogService.LogInfo(LogType.Error, ex.Message, "Server");
        }
    }

    public void Dispose()
    {
        _listener.Close();
        Token.Dispose();
        GC.SuppressFinalize(this);
        LogService.LogInfo(LogType.Info, "off", "Server");
    }

    public bool TryAddRoom(Room room) => 
        Rooms.TryAdd(room.Name, room);
}
