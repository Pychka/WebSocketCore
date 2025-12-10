using System.Net.WebSockets;
using ServerCore;

namespace TestServer;

public class SimpleChatClient(WebSocket webSocket) : Client(webSocket)
{
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
}
