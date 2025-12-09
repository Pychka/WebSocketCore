using AdditionalHelpers.Results;

namespace ServerCore.EndPoints;

public interface IEndPoint
{
    public string Name { get; set; }
    public ValueTask<IResult> Invoke(Client client, Message message);
}
