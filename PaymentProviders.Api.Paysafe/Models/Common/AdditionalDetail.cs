using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This is an optional field that provides additional data in case of a reject.</summary>
public class AdditionalDetail
{
    /// <summary>This is the type of the additional detail</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>This is the code of the additional detail</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>This is the message of the additional detail</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
