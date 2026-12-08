using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Link for returning from external payment flows.</summary>
public class ReturnLink
{
    [JsonProperty("rel")]
    public string? Rel { get; set; }

    /// <summary>URL to redirect the user</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
