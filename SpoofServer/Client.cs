using System.Net.WebSockets;
using System.Text;

namespace SpoofServer;

public abstract class Client(WebSocket webSocket)
{
    public Guid Id{ get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = null!;

    public readonly WebSocket _webSocket = webSocket;
    public bool HasRoom { get; set; } = false;
    public Room? Room { get; set; }
    public bool Ready { get; set; } = false;
    public async Task SendAsync(string message)
    {
        if (_webSocket.State != WebSocketState.Open)
            return;

        var buffer = Encoding.UTF8.GetBytes(message);
        var segment = new ArraySegment<byte>(buffer);

        await _webSocket.SendAsync(
            segment,
            WebSocketMessageType.Text,
            true,
            CancellationToken.None);
    }

    public async Task CloseAsync()
    {
        await _webSocket.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            "Закрыто сервером",
            CancellationToken.None);
    }

    public WebSocketState State => _webSocket.State;
}
