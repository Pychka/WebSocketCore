using System.Collections.Concurrent;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore;
using ServerCore.EndPoints;
using ServerCore.Rooms;

namespace TestServer;

public class SimpleChat
{
    Room hall = null!;
    int lastId;
    private ConcurrentDictionary<int, SimpleMessage> messages = [];
    public Room Create(string name, ILogService logService)
    {
        Room hall = new(name, 1024 * 4, logService);
        hall.TryAddEndPoint(new EndPointT<SimpleMessage>()
        {
            Name = "Send Message",
            Action = SendMessage
        });
        hall.TryAddEndPoint(new EndPointT<int>()
        {
            Name = "Delete Message",
            Action = DeleteMessage
        });
        this.hall = hall;
        return hall;
    }

    private async ValueTask<IResult> SendMessage(Client client, Message message, SimpleMessage simpleMessage)
    {
        simpleMessage.Id = Interlocked.Increment(ref lastId);
        simpleMessage.ClientId = client.Id;

        messages.TryAdd(simpleMessage.Id, simpleMessage);
        string newMessage = JsonService.Serialize(new Result(RequestCode.New, JsonService.Serialize(simpleMessage)));
        foreach (var member in hall.Clients.Values)
        {
            if (member == client)
                continue;
            await member.SendAsync(newMessage);
        }
        return new EmptyResult(RequestCode.Ok);
    }

    private async ValueTask<IResult> DeleteMessage(Client client, Message message, int messageId)
    {
        if (!messages.TryGetValue(messageId, out SimpleMessage? simpleMessage))
        {
            return new Result(RequestCode.NotFound, "Message is not found");
        }
        if(client.Id != simpleMessage.ClientId)
        {
            return new Result(RequestCode.Forbidden, "Is not your message");
        }
        messages.TryRemove(messageId, out _);

        string json = new Result(RequestCode.Ok, $"Remove:{messageId}").Serialize();
        foreach (var member in hall.Clients.Values)
        {
            if (member == client)
                continue;
            await member.SendAsync(json);
        }
        return new Result(RequestCode.Ok, $"Remove:{messageId}");
    }
}
