namespace AdditionalHelpers.Results;

public class EmptyResult : IResult
{
    public RequestCode RequestCode { get; set; }
    public string EndPoint { get; set; } = null!;

    public EmptyResult(RequestCode requestCode)
    {
        RequestCode = requestCode;
    }
    public EmptyResult() { }
    public string Serialize()
    {
        return JsonService.Serialize(this);
    }
}
