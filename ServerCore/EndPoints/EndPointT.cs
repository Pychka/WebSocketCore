using AdditionalHelpers;
using AdditionalHelpers.Results;

namespace ServerCore.EndPoints;

public class EndPointT<T> : IEndPoint
{
    public Func<Client, Message, T, ValueTask<IResult>> Action { get; set; } = null!;
    public string Name { get; set; } = null!;

    public async ValueTask<IResult> Invoke(Client client, Message message)
    {
        try
        {
            if (message.Body is null)
                throw new InvalidDataException("Body is empty");

            T entity = JsonService.Deserialize<T>(message.Body) ?? throw new InvalidDataException("Entity is null");

            return await Action(client, message, entity);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Deserialize error: {ex.Message}");
        }
    }
}