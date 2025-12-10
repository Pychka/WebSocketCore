using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore;
using ServerCore.EndPoints;
using ServerCore.Rooms;
using TestServer;

CancellationTokenSource tokenSource = new();
ILogService logService = new LogServiceConsole();
Main main = new MainSettings().UseLogging(logService).SetAddress(5000, "192.168.1.8").SetToken(tokenSource).Build("Main");

Room chat = new SimpleChat().Create("Chat", logService);
Room hall = new("Hall", 1024 * 4, logService);
hall.TryAddEndPoint(new EndPoint()
{
    Name = "count",
    Action = PrintCount
});

main.TryAddEndPoint(new EndPointT<string>()
{
    Name = "to room",
    Action = GoTo
});
main.TryAddRoom(hall);
main.TryAddRoom(chat);

async ValueTask<IResult> GoTo(Client client, Message message, string roomName)
{
    client.State = ConnectionState.Connected;
    if (main.Rooms.TryGetValue(roomName, out client.Room))
        return new Result(RequestCode.Connected, roomName);
    else
        return new Result(RequestCode.BadRequest, "invalid endpoint");
}

async ValueTask<IResult> PrintCount(Client client, Message message)
{
    return new Result(RequestCode.Ok, JsonService.Serialize(hall.Clients.Count));
}
await main.Start();