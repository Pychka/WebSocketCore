using System.Collections.Concurrent;

namespace SpoofServer;

public abstract class Room
{
    public ConcurrentDictionary<Guid, Client> Clients { get; set; } = [];
    public RoomType RoomType { get; set; }
    public int maxCount = 10;
    public async void SendAll(Client? sender, string message)
    {
        foreach(var client in Clients.Values)
            if (client == sender)
                await client.SendAsync(message);
    }
}
