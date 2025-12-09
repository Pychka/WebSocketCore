namespace SpoofServer;

public class Message
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Text { get; set; } = null!;
    public string TypeEndPoint { get; set; } = null!;
}
