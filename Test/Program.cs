using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore;
using ServerCore.EndPoints;
using ServerCore.Rooms;
using Test;

CancellationTokenSource tokenSource = new();
ILogService logService = new LogServiceConsole();
Main main = new MainSettings().UseLogging(logService).SetAddress(5000, "192.168.1.8").SetToken(tokenSource).Build("Main");

Hall chat = new SimpleChat().Create("Chat", logService);
Hall hall = new("Hall", logService);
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
        return new EmptyResult(RequestCode.Connected);
    else
        return new Result<string>(RequestCode.BadRequest, "invalid endpoint");
}

async ValueTask<IResult> PrintCount(Client client, Message message)
{
    return new Result<int>(RequestCode.Ok, hall.Clients.Count);
}
await main.Start();