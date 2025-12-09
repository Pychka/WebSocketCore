namespace AdditionalHelpers.Results;

public interface IResult
{
    public string EndPoint { get;set; }
    public RequestCode RequestCode { get; set; }
    public string Serialize();
}
