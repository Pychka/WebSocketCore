using System.Net.WebSockets;
using System.Text;
using AdditionalHelpers;
using AdditionalHelpers.Results;

namespace ServerClient;

public class Client(ClientWebSocket webSocket, long bufferSize) : IDisposable
{
    private readonly ClientWebSocket _webSocket = webSocket;
    private readonly long _bufferSize = bufferSize;
    public Room? CurrentRoom;
    public async Task SendAsync(string message, CancellationToken cancellationToken)
    {
        if (_webSocket.State == WebSocketState.Closed) return;

        try
        {
            Console.WriteLine("Send");
            var buffer = Encoding.UTF8.GetBytes(message);
            await _webSocket.SendAsync(
                new ArraySegment<byte>(buffer),
                WebSocketMessageType.Text,
                true,
                cancellationToken);
        }
        catch
        {
            throw new ApplicationException("Error sending message");
        }
    }

    public async ValueTask<IResult?> ReceiveAsync(CancellationTokenSource tokenSource)
    {
        var buffer = new byte[_bufferSize];
        var result = await _webSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer),
                tokenSource.Token);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            await DisconnectAsync(tokenSource);
            return null;
        }

        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
        try
        {
            Console.WriteLine(message);
            return JsonService.Deserialize<IResult>(message);
        }
        catch (Exception ex)
        {
            throw new(ex.Message);
        }
    }
    public async Task DisconnectAsync(CancellationTokenSource? tokenSource)
    {
        try
        {
            await _webSocket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Client disconnect",
                tokenSource?.Token ?? default);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Disconnect", tokenSource.Token);
            tokenSource?.Cancel();
        }
    }


    public void ChangeRoom(Room room)
    {
        CurrentRoom?.Stop();
        CurrentRoom = room;
        room.Restart();
    }

    public async void Dispose()
    {
        await DisconnectAsync(null);
        _webSocket.Dispose();
        GC.SuppressFinalize(this);
    }
}
