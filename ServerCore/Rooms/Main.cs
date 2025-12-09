using System.Collections.Concurrent;
using System.Net;
using AdditionalHelpers;

namespace ServerCore.Rooms;

public partial class Main(HttpListener listener, string name, ILogService LogService) : Room(name, LogService), IDisposable
{

    private readonly HttpListener _listener = listener;
    public int Port { get; set; }
    public string Ip { get; set; } = null!;

    public CancellationTokenSource Token = new();

    public ConcurrentDictionary<string, Room> Rooms = [];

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

    public bool TryAddRoom(Room room) => Rooms.TryAdd(room.Name, room);
}
