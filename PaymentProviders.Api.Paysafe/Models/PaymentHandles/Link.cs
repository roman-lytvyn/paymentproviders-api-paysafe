using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>URL link to redirect customer during transaction flow.</summary>
public class Link
{
    [JsonProperty("rel")]
    public string? Rel { get; set; }

    /// <summary>The url to be used for further actions</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>The corresponding HTTP request method to be invoked on url</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }
}
