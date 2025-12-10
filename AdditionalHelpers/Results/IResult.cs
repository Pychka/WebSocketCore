using System.Text.Json.Serialization;

namespace AdditionalHelpers.Results;

[JsonPolymorphic]
[JsonDerivedType(typeof(Result), typeDiscriminator: "result")]
[JsonDerivedType(typeof(EmptyResult), typeDiscriminator: "emptyResult")]
public interface IResult
{
    public string EndPoint { get;set; }
    public RequestCode RequestCode { get; set; }
}
