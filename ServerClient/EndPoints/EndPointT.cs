using AdditionalHelpers;
using AdditionalHelpers.Results;

namespace ServerClient.EndPoints;

public class EndPointT<T, TBody> : IEndPoint<TBody>
{
    public Func<TBody, T?, Task> Action { get; set; } = null!;
    public string Name { get; set; } = null!;

    public async Task Invoke(TBody result)
    {
        try
        {
            if (result is TBody body && result is Result res)
            {

                T? obj = res.Body is null ? default : JsonService.Deserialize<T>(res.Body);
                await Action(body, obj);
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Deserialize error: {ex.Message}");
        }
    }
    public bool TrySet<T1>(Func<T1, T?, Task> func) where T1 : TBody
    {
        bool result = true;
        Action = async (body, f) =>
        {
            if (body is T1 t)
                await func(t, f);
            else
                result = false;
        };
        return result;
    }
}