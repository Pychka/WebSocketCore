using AdditionalHelpers;
using AdditionalHelpers.Results;

namespace ServerCore.EndPoints;

public class EndPoint : IEndPoint
{
    public Func<Client, Message, ValueTask<IResult>> Action { get; set; } = null!;
    public string Name { get; set; } = null!;

    public async ValueTask<IResult> Invoke(Client client, Message message)
    {
        return await Action(client, message);
    }
}
