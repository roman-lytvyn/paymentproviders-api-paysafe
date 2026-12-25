using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Holds network token fields.</summary>
public class NetworkToken
{
    /// <summary>These are the first 6 digits of the network token. Example: 411111</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>These are the last four digits of the network token. Example: 6585</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("expiry")]
    public CardExpiry? Expiry { get; set; }

    /// <summary>Holds network token card art fields.</summary>
    [JsonProperty("cardArt")]
    public NetworkTokenCardArt? CardArt { get; set; }
}
