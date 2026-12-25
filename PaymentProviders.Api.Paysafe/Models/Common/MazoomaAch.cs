using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>MazoomaAch.</summary>
public class MazoomaAch
{
    /// <summary>This is a unique identifier for each user bank account which is saved at Mazooma end</summary>
    [JsonProperty("paymentHandleToken")]
    public string? PaymentHandleToken { get; set; }
}
