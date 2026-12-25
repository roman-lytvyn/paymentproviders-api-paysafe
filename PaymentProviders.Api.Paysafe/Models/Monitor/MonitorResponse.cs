using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The response returned by /v1/monitor endpoint.</summary>
public class MonitorResponse
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}
