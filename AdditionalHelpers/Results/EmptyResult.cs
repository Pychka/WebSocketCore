namespace AdditionalHelpers.Results;

public class EmptyResult(RequestCode requestCode) : IResult
{
    public RequestCode RequestCode { get; set; } = requestCode;
    public string EndPoint { get; set; } = null!;

    public string Serialize()
    {
        return JsonService.Serialize(this);
    }
}
