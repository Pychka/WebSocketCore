namespace AdditionalHelpers.Results;

public class Result : IResult
{
    public string? Body { get; set; }
    public RequestCode RequestCode { get; set; }
    public string EndPoint { get; set; } = null!;

    public Result(RequestCode requestCode, string? body)
    {
        Body = body;
        RequestCode = requestCode;
    }

    public Result(RequestCode requestCode) => 
        RequestCode = requestCode;
    public Result() { }

    public string Serialize()
    {
        return JsonService.Serialize(this);
    }
}
