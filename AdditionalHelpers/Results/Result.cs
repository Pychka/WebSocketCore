namespace AdditionalHelpers.Results;

public class Result<T> : IResult
{
    public T? Body { get; set; }
    public RequestCode RequestCode { get; set; }
    public string EndPoint { get; set; } = null!;

    public Result(RequestCode requestCode, T? body)
    {
        Body = body;
        RequestCode = requestCode;
    }

    public Result(RequestCode requestCode) => 
        RequestCode = requestCode;

    public string Serialize()
    {
        return JsonService.Serialize(this);
    }
}
