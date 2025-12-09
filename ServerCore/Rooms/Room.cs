using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore.EndPoints;

namespace ServerCore.Rooms;

public class Room(string name, ILogService logService)
{
    public string Name { get; set; } = name;

    private int countClients;

    public ILogService LogService = logService;

    public ConcurrentDictionary<string, IEndPoint> EndPoints = [];
    public ConcurrentDictionary<int, Client> Clients { get; set; } = [];

    public virtual async Task HandleWebSocketAsync(Client client, CancellationToken token)
    {
        await OnConnect(client);
        try
        {
            var buffer = new byte[1024 * 4];
            var segment = new ArraySegment<byte>(buffer);

            while (client.WebSocket.State == WebSocketState.Open && client.State == ConnectionState.InRoom)
            {
                var result = await client.WebSocket.ReceiveAsync(segment, token);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                (IResult result, string endPoint) answer = await OnMessage(message, client);
                await SendMessage(client, answer.endPoint, answer.result);
            }
            if (client.WebSocket.State == WebSocketState.Open)
                switch (client.State)
                {
                    case ConnectionState.Redirect:
                        await SendMessage(client, "redirect", await OnRedirect(client));
                        await client.Room!.HandleWebSocketAsync(client, token);
                        break;
                    default:
                        await client.WebSocket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Соединение закрыто",
                            CancellationToken.None);
                        break;
                }
        }
        catch (Exception ex)
        {
            LogService.LogInfo(LogType.Error, $"Ошибка обработки соединения: {ex.Message}", Name);
        }
    }

    public virtual async ValueTask<(IResult result, string endPoint)> OnMessage(string Message, Client client)
    {
        Message? message = JsonService.Deserialize<Message>(Message);
        if (message is null || string.IsNullOrWhiteSpace(message.EndPoint))
            return (new Result<string>(RequestCode.BadRequest, "Invalid message format"), "invalid endpoint");

        LogService.LogInfo(LogType.Info, $"{client.Id}: {message.EndPoint}");

        if (EndPoints.TryGetValue(message.EndPoint, out IEndPoint? endPoint))
            try
            {
                return (await endPoint.Invoke(client, message), message.EndPoint);
            }
            catch (Exception ex)
            {
                LogService.LogInfo(LogType.Error, ex.Message, endPoint.Name);
                return (new Result<string>(RequestCode.ServerError, "Internal server error"), message.EndPoint);
            }
        else
            return (await OnBadEndPoint(client), message.EndPoint);
    }

    public virtual async ValueTask<IResult> OnConnect(Client client)
    {
        LogService.LogInfo(LogType.Info, $"Client {client.Id} was connected", Name);
        client.State = ConnectionState.InRoom;
        TryAdd(client);
        return  new Result<string>(RequestCode.Connected, "Connected");
    }

    public virtual async ValueTask<IResult> OnBadEndPoint(Client client)
    {
        LogService.LogInfo(LogType.Warning, $"Request for invalid endpoint {client.Id}", Name);
        return new Result<string>(RequestCode.BadRequest, "Invalid endpoint");
    }

    public virtual async ValueTask<IResult> OnRedirect(Client client)
    {
        LogService.LogInfo(LogType.Info, $"Client {client.Id} was disconnected", Name);
        TryRemove(client.Id);
        return new Result<string>(RequestCode.Redirect, "Redirect");
    }

    public virtual bool TryAdd(Client client)
    {
        client.Id = Interlocked.Increment(ref countClients);
        return Clients.TryAdd(client.Id, client);
    }

    public virtual async Task SendMessage(Client client, string endPoint, IResult result)
    {
        result.EndPoint = endPoint;
        await client.SendAsync(result.Serialize());
    }

    public bool TryRemove(int clientId) => Clients.TryRemove(clientId, out _);

    public bool TryAddEndPoint(IEndPoint endPoint) =>
        EndPoints.TryAdd(endPoint.Name.ToLower(), endPoint);
}
