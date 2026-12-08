using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Mazooma details to be used for the transaction.</summary>
public class Mazooma
{
    /// <summary>This is a field identifying the customer</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>MazoomaAch.</summary>
    [JsonProperty("ach")]
    public MazoomaAch? Ach { get; set; }
}
