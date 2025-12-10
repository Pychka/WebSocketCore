using AdditionalHelpers.Results;

namespace ServerClient.EndPoints;

public class EndPoint<TBody> : IEndPoint<TBody>
{
    public Func<TBody, Task> Action { get; set; } = null!;
    public string Name { get; set; } = null!;

    public async Task Invoke(TBody result)
    {
        await Action(result);
    }

    public bool TrySet<T>(Func<T, Task> func) where T : TBody
    {
        bool result = true;
        Action = async f =>
        {
            if (f is T t)
                await func(t);
            else
                result = false;
        };
        return result;
    }
}
