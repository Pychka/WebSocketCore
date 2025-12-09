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

    public async Task SendAsync(string message)
    {
        if (WebSocket.State != WebSocketState.Open)
            return;

        var buffer = Encoding.UTF8.GetBytes(message);
        var segment = new ArraySegment<byte>(buffer);

        await WebSocket.SendAsync(
            segment,
            WebSocketMessageType.Text,
            true,
            CancellationToken.None);
    }

    public async Task CloseAsync()
    {
        await WebSocket.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            "Закрыто сервером",
            CancellationToken.None);
    }
}
