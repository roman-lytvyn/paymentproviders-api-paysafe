using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Holds network token card art fields.</summary>
public class NetworkTokenCardArt
{
    /// <summary>The url for loading the card art url</summary>
    [JsonProperty("cardArtUrl")]
    public string? CardArtUrl { get; set; }

    /// <summary>Boolean value whether the card is cobranded</summary>
    [JsonProperty("isCobranded")]
    public bool? IsCobranded { get; set; }

    /// <summary>The name of the cobrand</summary>
    [JsonProperty("cobrandName")]
    public string? CobrandName { get; set; }
}
