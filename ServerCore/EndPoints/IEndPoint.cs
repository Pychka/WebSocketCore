using AdditionalHelpers;
using AdditionalHelpers.Results;

namespace ServerCore.EndPoints;

/// <summary>
/// This is a request handler
/// </summary>
public interface IEndPoint
{
    public string Name { get; set; }
    public ValueTask<IResult> Invoke(Client client, Message message);
}
