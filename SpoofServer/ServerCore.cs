using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using AdditionalHelpers;

namespace SpoofServer;

public class ServerCore : IDisposable
{
    public readonly string _ip;
    public readonly int _port;
    public ConcurrentDictionary<Guid, Room> _rooms = [];
    private HttpListener _listener;
    private CancellationTokenSource _token = new();
    public ConcurrentDictionary<string, Action<Client, Message>> controllers = [];

    public ServerCore(string ip, int port)
    {
        _ip = ip;
        _port = port;
        _listener = new();
        _listener.Prefixes.Add($"https://{ip}:{port}/");
    }

    public async Task Start()
    {
        _listener.Start();

        try
        {
            while (!_token.Token.IsCancellationRequested)
            {
                var context = await _listener.GetContextAsync();
                if (context.Request.IsWebSocketRequest)
                {
                    _ = HandleWebSocketAsync(context);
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
        }
    }
    private async Task HandleWebSocketAsync(HttpListenerContext context)
    {
        var wsContext = await context.AcceptWebSocketAsync(null);
        var session = new Client(wsContext.WebSocket);

        await OnConnect(session);

        try
        {
            var buffer = new byte[1024 * 4];
            var segment = new ArraySegment<byte>(buffer);

            while (wsContext.WebSocket.State == WebSocketState.Open)
            {
                var result = await wsContext.WebSocket.ReceiveAsync(segment, _token.Token);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                await OnMessage(message, session);
            }

            await wsContext.WebSocket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Соединение закрыто",
                CancellationToken.None);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка обработки соединения: {ex.Message}");
        }
    }

    public virtual async Task OnMessage(string Message, Client client)
    {
        Message? message = JsonService.Deserialize<Message>(Message);
        if (message is null)
            return;

        if (!controllers.TryGetValue(message.TypeEndPoint, out Action<Client, Message>? action))
            return;

        if (!client.HasRoom && message.TypeEndPoint == "join room")
        {
            await Task.Run(() => action(client, message));
        }
        else if (client.HasRoom && message.TypeEndPoint != "join room")
            await Task.Run(() => action(client, message));
        else
            await client.SendAsync("Войдите в комнату!");

    }

    public virtual async Task OnConnect(Client client)
    {
        await client.SendAsync(JsonService.Serialize(_rooms));
    }

    public void Stop()
    {
        _token.Cancel();
        _listener.Stop();
    }

    public void Dispose()
    {
        Stop();
        _listener.Close();
        _token.Dispose();
    }
}
