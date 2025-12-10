using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore.EndPoints;

namespace ServerCore.Rooms;

/// <summary>
/// This is an isolated module for implementing and decomposing your servers.
/// </summary>
/// <param name="name"></param>
/// <param name="logService"></param>
public partial class Room(string name, long bufferSize, ILogService logService) : IDisposable
{
    public string Name { get; set; } = name;

    private int countClients;

    public ILogService LogService = logService;

    public long BufferSize = bufferSize;

    public CancellationTokenSource IsOnToken { get; set; } = new();

    private readonly ConcurrentDictionary<string, IEndPoint> EndPoints = [];

    public ConcurrentDictionary<int, Client> Clients { get; set; } = [];

    /// <summary>
    /// Main connection handler
    /// <para>Use for to process the user-server connection</para>
    /// </summary>
    /// <param name="client"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public virtual async Task HandleWebSocketAsync(Client client, CancellationToken token)
    {
        //user connection processing
        await OnConnect(client);
        try
        {
            var buffer = new byte[BufferSize];
            var segment = new ArraySegment<byte>(buffer);

            while (client.WebSocket.State == WebSocketState.Open && client.State == ConnectionState.InRoom && !IsOnToken.IsCancellationRequested)
            {
                var result = await client.WebSocket.ReceiveAsync(segment, token);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                (IResult result, string endPoint) answer = await OnMessage(message, client);

                await SendMessage(client, answer.endPoint, answer.result);
            }

            if (client.WebSocket.State == WebSocketState.Open)
                if (client.State is ConnectionState.Redirect or ConnectionState.Connected)
                {
                    await SendMessage(client, "redirect", await OnRedirect(client));
                    await client.Room!.HandleWebSocketAsync(client, token);
                }
                else
                {
                    await client.CloseAsync(JsonService.Serialize(new EmptyResult(RequestCode.Disconnected)), IsOnToken.Token);
                }
        }
        catch (Exception ex)
        {
            LogService.LogInfo(LogType.Error, $"Server error while processing: {ex.Message}", Name);
        }
    }
    /// <summary>
    /// Client message handler
    /// </summary>
    /// <param name="Message"></param>
    /// <param name="client"></param>
    /// <returns>Typified answer in IResult represintation</returns>
    public virtual async ValueTask<(IResult result, string endPoint)> OnMessage(string Message, Client client)
    {
        Message? message = JsonService.Deserialize<Message>(Message);
        Console.WriteLine(Message);
        if (message is null || string.IsNullOrWhiteSpace(message.EndPoint))
            return (new Result(RequestCode.BadRequest, "Invalid message format"),
                "invalid endpoint");

        LogService.LogInfo(LogType.Info, $"{client.Id}: {message.EndPoint}");

        if (EndPoints.TryGetValue(message.EndPoint, out IEndPoint? endPoint))
            try
            {
                return (await endPoint.Invoke(client, message), message.EndPoint);
            }
            catch (Exception ex)
            {
                LogService.LogInfo(LogType.Error, ex.Message, endPoint.Name);
                return (new Result(RequestCode.ServerError,
                    "Internal server error"),
                    message.EndPoint);
            }
        else
            return (await OnBadEndPoint(client), message.EndPoint);
    }


    /// <summary>
    /// Handling client connection
    /// </summary>
    /// <param name="client"></param>
    /// <returns>Typified answer in IResult represintation</returns>
    public virtual async ValueTask<IResult> OnConnect(Client client)
    {
        client.State = ConnectionState.InRoom;
        if (TryAdd(client))
        {
            LogService.LogInfo(LogType.Info, $"Client {client.Id} was connected", Name);
            return new EmptyResult(RequestCode.Connected);
        }
        LogService.LogInfo(LogType.Warning, $"Client {client.Id} not connected", Name);
        return new Result(RequestCode.BadRequest, "Connection error");
    }


    /// <summary>
    /// Handling invalid endPoint
    /// </summary>
    /// <param name="client"></param>
    /// <returns>Typified answer in IResult represintation</returns>
    public virtual async ValueTask<IResult> OnBadEndPoint(Client client)
    {
        LogService.LogInfo(LogType.Warning, $"Request for invalid endpoint {client.Id}", Name);
        return new Result(RequestCode.BadRequest, "Invalid endpoint");
    }


    /// <summary>
    /// Handling client redirection
    /// </summary>
    /// <param name="client"></param>
    /// <returns>Typified answer in IResult represintation</returns>
    public virtual async ValueTask<IResult> OnRedirect(Client client)
    {
        LogService.LogInfo(LogType.Info, $"Client {client.Id} was disconnected", Name);
        TryRemove(client.Id);
        return new EmptyResult(RequestCode.Redirect);
    }


    /// <summary>
    /// Try to connect the client to the room
    /// </summary>
    /// <param name="client"></param>
    /// <returns>Typified answer in IResult represintation</returns>
    public virtual bool TryAdd(Client client)
    {
        client.Id = Interlocked.Increment(ref countClients);
        return Clients.TryAdd(client.Id, client);
    }


    /// <summary>
    /// The final handler for sending a typed message to the client
    /// </summary>
    /// <param name="client">The client to whom the message needs to be sent</param>
    /// <param name="endPoint">The endpoint name that processed the request</param>
    /// <param name="result">Final response to the client</param>
    /// <returns></returns>
    public virtual async Task SendMessage(Client client, string endPoint, IResult result)
    {
        result.EndPoint = endPoint;
        await client.SendAsync(JsonService.Serialize(result), IsOnToken.Token);
    }

    /// <summary>
    /// Disconnects all connected clients
    /// </summary>
    /// <returns></returns>
    public virtual async Task DicsonnectAll()
    {
        IsOnToken.Cancel();
        foreach (var client in Clients.Values)
            await SendMessage(client, "Break", new EmptyResult(RequestCode.Disconnected));
        Clients.Clear();
        countClients = 0;
    }

    public virtual Task Restart()
    {
        IsOnToken = new();
        Clients = [];
        countClients = 0;
        return Task.CompletedTask;
    }

    public bool TryRemove(int clientId) =>
        Clients.TryRemove(clientId, out _);

    public bool TryAddEndPoint(IEndPoint endPoint) =>
        EndPoints.TryAdd(endPoint.Name.ToLower(), endPoint);

    public async void Dispose()
    {
        await DicsonnectAll();
        EndPoints.Clear();
        GC.SuppressFinalize(this);
    }
}
