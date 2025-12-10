using AdditionalHelpers.Results;

namespace ServerClient.EndPoints;

/// <summary>
/// This is a request handler
/// </summary>
public interface IEndPoint<T>
{
    public string Name { get; set; }
    public Task Invoke(T result);
}
