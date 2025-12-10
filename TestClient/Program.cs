using System.Net.WebSockets;
using System.Threading.Tasks;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerClient;
using ServerClient.EndPoints;
using TestClient;

CancellationTokenSource cancellationToken = new();

Dictionary<string, Room> rooms = [];
ClientWebSocket socket = new();
await socket.ConnectAsync(new(Console.ReadLine()!), cancellationToken.Token);

Client client = new(socket, 1024 * 4);
LogServiceConsole logService = new();

Room main = new("main", client, cancellationToken, logService);
Room chat = new("chat", client, cancellationToken, logService);

rooms.Add(main.Name, main);
rooms.Add(chat.Name, chat);

EndPoint<IResult> result = new() { Name = "to room" };
EndPoint<IResult> onMessage = new() { Name = "send message" };
result.TrySet<Result>(ToRoom);
onMessage.TrySet<Result>(OnMessage);
client.ChangeRoom(main);
main.TryAddResponseEndPoint(result);
chat.TryAddResponseEndPoint(onMessage);

client.CurrentRoom?.HandleMessages();
Message message = new()
{
    EndPoint = "to room",
    Body = "\"Chat\""
};


    int tries = 0;
while (client.CurrentRoom != chat)
{
    if (Console.ReadLine() == "connect")
        await client.CurrentRoom.SendMessage(message);
}
if (client.CurrentRoom == chat)
{
    while (!cancellationToken.Token.IsCancellationRequested)
    {
        string text = Console.ReadLine()!;
        await client.CurrentRoom.SendMessage(new() { EndPoint = "send message", Body = JsonService.Serialize(new SimpleMessage() { Message = text }) });
    }
}


async Task ToRoom(Result result)
{
    if (result.RequestCode == RequestCode.Connected)
    {
        if (!rooms.TryGetValue(result.Body.ToLower() ?? "", out Room? room))
            logService.LogInfo(LogType.Error, "Not exist room");
        else
        {
            client.ChangeRoom(room);

            await room.HandleMessages();
        }

    }
    else
    {
        logService.LogInfo(LogType.Error, result.Body ?? "Invalid endPoint");
    }
}


async Task OnMessage(Result result)
{
    SimpleMessage? message = DeSerialize<SimpleMessage>(result.Body!);
    if (message is null)
    {
        return;
    }

    Console.WriteLine($"[{message.ClientId}-{message.TimeSend}]: {message.Message}");
}

T? DeSerialize<T>(string json)
{
    try
    {
        return JsonService.Deserialize<T>(json) ?? throw new InvalidDataException("Entity is null");
    }
    catch (Exception ex)
    {
        logService.LogInfo(LogType.Error, ex.Message);
        return default;
    }
}