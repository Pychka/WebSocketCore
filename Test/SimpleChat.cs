using System.Collections.Concurrent;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerCore;
using ServerCore.EndPoints;
using ServerCore.Rooms;

namespace Test;

public class SimpleChat
{
    Hall hall;
    int lastId;
    private ConcurrentDictionary<int, SimpleMessage> messages = [];
    public Hall Create(string name, ILogService logService)
    {
        Hall hall = new(name, logService)
        {
            EndPoints = new()
            {
                ["send messsage"] = new EndPointT<SimpleMessage>()
                {
                    Name = "Send Message",
                    Action = SendMessage
                },
                ["delete message"] = new EndPointT<int>()
                {
                    Name = "Delete Message",
                    Action = DeleteMessage
                }
            }
        };
        this.hall = hall;
        return hall;
    }
    private async ValueTask<IResult> SendMessage(Client client, Message message, SimpleMessage simpleMessage)
    {
        simpleMessage.Id = Interlocked.Increment(ref lastId);
        simpleMessage.ClientId = client.Id;

        messages.TryAdd(simpleMessage.Id, simpleMessage);
        string newMessage = JsonService.Serialize(new Result<SimpleMessage>(RequestCode.New, simpleMessage));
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
            return new Result<string>(RequestCode.NotFound, "Message is not found");
        }
        if(client.Id != simpleMessage.ClientId)
        {
            return new Result<string>(RequestCode.Forbidden, "Is not your message");
        }
        messages.TryRemove(messageId, out _);

        string json = new Result<string>(RequestCode.Ok, $"Remove:{messageId}").Serialize();
        foreach (var member in hall.Clients.Values)
        {
            if (member == client)
                continue;
            await member.SendAsync(json);
        }
        return new Result<string>(RequestCode.Ok, $"Remove:{messageId}");
    }
}
