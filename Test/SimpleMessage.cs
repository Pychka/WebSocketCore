namespace TestServer;

public class SimpleMessage
{
    public string Message { get; set; } = null!;

    public DateTime TimeSend { get; set; } = DateTime.UtcNow;

    public int Id { get; set; }

    public int ClientId { get; set; }
}
