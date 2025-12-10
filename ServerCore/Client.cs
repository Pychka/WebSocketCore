using System.Net.WebSockets;
using System.Text;
using ServerCore.Rooms;

namespace ServerCore;

public class Client(WebSocket webSocket)
{
    public int Id { get; set; }

    public WebSocket WebSocket = webSocket;

    public Room? Room;

    public ConnectionState State { get; set; }

    public async Task SendAsync(string message, CancellationToken cancellationToken = default)
    {
        if (WebSocket.State != WebSocketState.Open)
            return;

        byte[] buffer = Encoding.UTF8.GetBytes(message);
        ArraySegment<byte> segment = new(buffer);

        await WebSocket.SendAsync(
            segment,
            WebSocketMessageType.Text,
            true,
            cancellationToken);
    }

    public async Task CloseAsync(string message, CancellationToken cancellationToken = default)
    {
        await WebSocket.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            message,
            cancellationToken);
    }
}
